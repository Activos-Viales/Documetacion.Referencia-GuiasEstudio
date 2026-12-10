# Data Model: Alta de bacheo sobre un tramo

**Feature**: `002-alta-bacheo` | **Fecha**: 2026-12-09 | **Decisiones**: [research.md](research.md)

Los datos de ejemplo son ILUSTRATIVOS. Lo que ya existe de la 001 (`Tramo`, `CodigoDeTramo`,
`MotivoDeRechazo`, `IRepositorioDeTramos`, `IUsuarioActual`, tablas `rutas` y `tramos`) está en
[../001-alta-tramo/data-model.md](../001-alta-tramo/data-model.md); acá sólo lo nuevo y lo que
cambia.

## Domain (`Tramos.Domain`, carpeta `Bacheos/`, espacio de nombres `Tramos.Domain`)

### `EstadoDeBacheo` (enum)

| Valor       | Significado                          |
|-------------|--------------------------------------|
| `Detectado` | Estado inicial de todo bacheo        |
| `Reparado`  | Marcado reparado por una persona de carga |

Catálogo cerrado. Se guarda y se muestra como texto.

Transiciones:

```text
(alta) ──► Detectado ──MarcarReparado()──► Reparado
                                              │
                                              └─MarcarReparado()──► rechazo 422 «ya está reparado»
CorregirArea(): Detectado → Detectado, Reparado → Reparado (no cambia el estado)
```

No hay vuelta de `Reparado` a `Detectado` (FR-010).

### `CamposDelBacheo` (constantes)

`CodigoTramo = "codigoTramo"`, `Progresiva = "progresiva"`, `Area = "area"`, `Estado = "estado"`.
Son los nombres de los campos del JSON a los que se refieren los motivos (R-14).

### `Bacheo` (entidad raíz)

| Campo        | Tipo             | Regla / origen                                                      |
|--------------|------------------|---------------------------------------------------------------------|
| `Id`         | `Guid`           | `Guid.CreateVersion7()` al crearlo (FR-001, R-06)                   |
| `Tramo`      | `CodigoDeTramo`  | El código del tramo existente sobre el que está (FR-002, R-05)      |
| `Progresiva` | `decimal` (km)   | `>= tramo.ProgresivaInicial`, `<= tramo.ProgresivaFinal`, hasta 3 decimales (FR-003) |
| `Area`       | `decimal` (m²)   | `> 0`, `<= 9999999.99`, hasta 2 decimales (FR-004)                  |
| `Estado`     | `EstadoDeBacheo` | `Detectado` al crearlo (FR-005); sólo pasa a `Reparado` (FR-010)    |

Constantes: `AreaMaxima = 9999999.99m`.

Operaciones (ninguna lanza por reglas; devuelven **todos** los motivos, CA-2.8):

| Operación | Devuelve | Notas |
|-----------|----------|-------|
| `static CreacionDeBacheo Crear(Tramo tramo, decimal progresiva, decimal area)` | el bacheo **o** los motivos | Toma de `tramo` el código y las progresivas. Estado `Detectado`. |
| `static IReadOnlyList<MotivoDeRechazo> ValidarArea(decimal area)` | motivos del área | La usan `Crear`, `CorregirArea` y Application cuando el tramo no existe (R-04). |
| `static bool AreaTienePrecisionAdmitida(decimal area)` | `area % 0.01m == 0` | La usa la forma (400) de Application (R-03). |
| `IReadOnlyList<MotivoDeRechazo> CorregirArea(decimal area)` | motivos (vacío si se aplicó) | Sólo cambia `Area`; acepta en `Detectado` y en `Reparado` (FR-008, FR-009). |
| `IReadOnlyList<MotivoDeRechazo> MarcarReparado()` | motivos (vacío si se aplicó) | `Detectado → Reparado`; si ya está `Reparado`, motivo y no cambia (FR-010). |

Precondición (R-03): `Crear` y `CorregirArea` lanzan `ArgumentException` si el área tiene más de
dos decimales; la forma lo frena antes con 400, así que sólo ocurre por error de programación.

Motivos (campo → mensaje):

| Regla | Campo | Mensaje | CA |
|-------|-------|---------|----|
| Progresiva fuera del tramo (incluye negativa) | `progresiva` | La progresiva debe estar dentro del tramo RN99990020: entre 0,000 y 12,500 km. | CA-2.3 |
| Progresiva con más de tres decimales | `progresiva` | La progresiva admite hasta tres decimales (precisión de un metro). | CA-2.4 |
| Área no positiva | `area` | El área debe ser mayor que cero. | CA-2.5, CA-4.3 |
| Área mayor que el máximo | `area` | El área no puede superar 9999999,99 m². | CA-2.7, CA-4.3 |
| Ya reparado | `estado` | El bacheo ya está reparado. | CA-5.3, CA-5.4 |

Las progresivas del mensaje de CA-2.3 son las del tramo, con coma decimal y tres decimales (R-14).

`CreacionDeBacheo(Bacheo? Bacheo, IReadOnlyList<MotivoDeRechazo> Motivos)` con `Creado`, como
`CreacionDeTramo`.

**No se controla** que dos bacheos del mismo tramo compartan progresiva o se superpongan (FR-006).

La fecha y el autor del alta y de la modificación **no** son parte del Domain (R-07, R-08).

## Application (`Tramos.Application`, carpeta `Bacheos/`, sólo Domain)

### Pedidos (crudos, todo puede faltar)

- `PedidoDeAltaDeBacheo(string? CodigoTramo, decimal? Progresiva, decimal? Area)`
- `PedidoDeCorreccionDeArea(decimal? Area)`

### Forma (`ValidadorDeFormaDeBacheo`) → 400

| Pedido | Condición | Campo | Mensaje | CA |
|--------|-----------|-------|---------|----|
| Alta | Código nulo, vacío o sólo espacios | `codigoTramo` | El código del tramo es obligatorio. | CA-2.1 |
| Alta | Progresiva nula | `progresiva` | La progresiva es obligatoria. | CA-2.1 |
| Alta y corrección | Área nula | `area` | El área es obligatoria. | CA-2.1, CA-4.4 |
| Alta y corrección | Área con más de dos decimales (`!Bacheo.AreaTienePrecisionAdmitida`) | `area` | El área admite hasta dos decimales (0,01 m²). | CA-2.6, CA-4.3 |

Devuelve todos los motivos de forma juntos; si hay alguno, las reglas no se evalúan (CA-2.9).

### Modelo de lectura `FichaDeBacheo` (R-08)

`FichaDeBacheo(Bacheo Bacheo, DateTimeOffset FechaAlta, string AutorAlta, DateTimeOffset? FechaModificacion, string? AutorModificacion)`.
Los valores de registro los arma el repositorio desde la base; Application no los asigna nunca.

### Casos de uso

| Caso de uso | Entrada | Pasos | Resultado |
|-------------|---------|-------|-----------|
| `DarDeAltaBacheo` | `PedidoDeAltaDeBacheo` | forma → `CodigoDeTramo.TryCrear` → `IRepositorioDeTramos.ObtenerPorCodigoAsync` (sólo con formato válido) → con tramo: `Bacheo.Crear`; sin tramo: motivo «El tramo X no existe.» (`codigoTramo`) + `Bacheo.ValidarArea` → guardar | `ResultadoDeAltaDeBacheo` |
| `CorregirAreaDeBacheo` | `Guid id`, `PedidoDeCorreccionDeArea` | forma → `IRepositorioDeBacheos.ModificarAsync(id, b => b.CorregirArea(area))` | `ResultadoDeModificacionDeBacheo` |
| `MarcarBacheoReparado` | `Guid id` | `IRepositorioDeBacheos.ModificarAsync(id, b => b.MarcarReparado())` | `ResultadoDeModificacionDeBacheo` |
| `ConsultarBacheos.ObtenerAsync` | `Guid id` | repositorio | `FichaDeBacheo?` (nulo → 404) |
| `ConsultarBacheos.ListarDeTramoAsync` | `string? codigo` | `CodigoDeTramo.TryCrear` (inválido → nulo sin consultar) → `IRepositorioDeTramos.ExisteCodigoAsync` (no existe → nulo) → `IRepositorioDeBacheos.ListarDeTramoAsync` | `IReadOnlyList<FichaDeBacheo>?` (nulo → 404, vacía → `[]`) (R-13) |

Resultados (registros cerrados, como `ResultadoDeAlta` de la 001; la WebAPI sólo los traduce):

| Tipo | Variantes → HTTP |
|------|------------------|
| `ResultadoDeAltaDeBacheo` | `Aceptado(FichaDeBacheo)` → 201 · `MalFormado(motivos)` → 400 · `ReglasIncumplidas(motivos)` → 422 |
| `ResultadoDeModificacionDeBacheo` | `Aceptado(FichaDeBacheo)` → 200 · `MalFormado(motivos)` → 400 · `NoEncontrado` → 404 · `ReglasIncumplidas(motivos)` → 422 |

### Puerto `IRepositorioDeBacheos` (lo implementa Infrastructure)

| Operación | Contrato |
|-----------|----------|
| `AgregarAsync(Bacheo) → FichaDeBacheo` | Guarda; la ficha trae la fecha y el autor que puso el interceptor. |
| `ObtenerAsync(Guid) → FichaDeBacheo?` | Sin seguimiento. |
| `ListarDeTramoAsync(CodigoDeTramo) → IReadOnlyList<FichaDeBacheo>` | Orden: `Progresiva`, `FechaAlta`, `Id` (R-12). |
| `ModificarAsync(Guid, Func<Bacheo, IReadOnlyList<MotivoDeRechazo>> cambio) → ResultadoDeModificacion` | En una transacción con la fila bloqueada (`FOR UPDATE`): lee, aplica `cambio`; sin motivos guarda y confirma, con motivos revierte (R-09). Devuelve `NoEncontrado`, `Rechazado(motivos)` o `Modificado(FichaDeBacheo)`. |

Se reutilizan de la 001, sin cambios: `IRepositorioDeTramos.ObtenerPorCodigoAsync`,
`IRepositorioDeTramos.ExisteCodigoAsync`, `IUsuarioActual`, `TimeProvider`.

## Persistencia (migración `Bacheos`)

### Tabla `bacheos` (nueva)

| Columna              | Tipo           | Restricción                                                         |
|----------------------|----------------|---------------------------------------------------------------------|
| `id`                 | `uuid`         | `pk_bacheos` (PK)                                                   |
| `tramo_codigo`       | `varchar(10)`  | `NOT NULL`, **`fk_bacheos_tramos` → `tramos(codigo)`**, `ON DELETE RESTRICT` (FR-002, R-05) |
| `progresiva`         | `numeric(9,3)` | `NOT NULL`                                                          |
| `area`               | `numeric(9,2)` | `NOT NULL`; máximo de la columna 9999999,99 (FR-004)                |
| `estado`             | `varchar(20)`  | `NOT NULL`; texto del enum (`Detectado` / `Reparado`)               |
| `fecha_alta`         | `timestamptz`  | `NOT NULL`; sombra, la asigna el interceptor (FR-012)               |
| `autor_alta`         | `varchar(200)` | `NOT NULL`; sombra, la asigna el interceptor (FR-012)               |
| `fecha_modificacion` | `timestamptz`  | `NULL` hasta la primera modificación aceptada; sombra, interceptor (FR-012) |
| `autor_modificacion` | `varchar(200)` | `NULL` hasta la primera modificación aceptada; sombra, interceptor (FR-012) |

Índice: `ix_bacheos_tramo_progresiva (tramo_codigo, progresiva)` para el inventario (FR-016).
Sin restricciones `CHECK` (R-17).

### Tabla `tramos` (cambio de declaración, sin cambio de efecto)

`ux_tramos_codigo` pasa de índice único a **restricción única** con el mismo nombre (clave
alternativa de EF), para que `fk_bacheos_tramos` pueda referenciar `codigo` (R-05). Las columnas,
los datos y el nombre que ve `RepositorioDeTramos` en el error `23505` no cambian.

### Registro de escritura (constitución VII, R-07)

`RegistroDeEscrituraInterceptor` sigue siendo el único punto. Para `bacheos`:

| Estado de la entrada | Asigna | No toca |
|----------------------|--------|---------|
| `Added` | `fecha_alta = TimeProvider.GetUtcNow()`, `autor_alta = IUsuarioActual.Identificador` | `fecha_modificacion`, `autor_modificacion` (quedan `NULL`) |
| `Modified` | `fecha_modificacion = TimeProvider.GetUtcNow()`, `autor_modificacion = IUsuarioActual.Identificador` | `fecha_alta`, `autor_alta` |

Configuración: `builder.TieneRegistroDeEscritura().TieneRegistroDeModificacion()`. Llama a
`DetectChanges()` antes de recorrer; sin autor lanza; una entrada `Modified` de un tipo sin
registro de modificación lanza.

### Reglas que viven en la base y su prueba de integración (constitución V)

| Regla | Objeto | Prueba |
|-------|--------|--------|
| El tramo del bacheo existe | `fk_bacheos_tramos` | Infrastructure: insertar un bacheo con un código de tramo inexistente salteando el caso de uso falla. |
| Código de tramo único (sin cambio de efecto) | `ux_tramos_codigo` (restricción) | Infrastructure: `UnicidadDelCodigoTests` de la 001, sin cambios. |
| Reparación una sola vez ante pedidos simultáneos | bloqueo `FOR UPDATE` en transacción | Infrastructure: dos contextos marcan reparado a la vez (CA-5.4); WebAPI: dos `POST` en paralelo. |
| Fecha y autor del alta obligatorios; de la modificación, al modificar | `NOT NULL` + interceptor | Infrastructure: `RegistroDeModificacionTests`; WebAPI: CA-1.2, CA-4.2, CA-5.2. |

## Contracts (`Tramos.Contracts`, carpeta `Bacheos/`, sin dependencias)

| Tipo | Campos (JSON camelCase) |
|------|-------------------------|
| `AltaDeBacheoPedido` | `codigoTramo: string?`, `progresiva: decimal?`, `area: decimal?` |
| `CorreccionDeAreaPedido` | `area: decimal?` |
| `BacheoRespuesta` | `id: Guid`, `codigoTramo: string`, `progresiva: decimal`, `area: decimal`, `estado: string`, `fechaAlta: DateTimeOffset`, `autorAlta: string`, `fechaModificacion: DateTimeOffset?`, `autorModificacion: string?` |

Ni los pedidos tienen estado, fecha, autor ni identificador: si el JSON los trae, se descartan
(R-16). Contrato completo en [contracts/openapi.yaml](contracts/openapi.yaml).
