# Data Model: Alta de tramo de ruta

**Feature**: `001-alta-tramo` | **Fecha**: 2026-12-09 | **Decisiones**: [research.md](research.md)

Los datos de ejemplo son ILUSTRATIVOS.

## Domain (`Tramos.Domain`, sólo `System.*`)

### `Superficie` (enum)

| Valor           | Significado              |
|-----------------|--------------------------|
| `Pavimentada`   | Calzada pavimentada      |
| `NoPavimentada` | Calzada no pavimentada   |

Catálogo cerrado. Se compara por nombre exacto, ordinal (R-04). Se guarda como texto.

### `CodigoDeRuta` (objeto valor)

| Campo   | Tipo     | Regla                                            |
|---------|----------|--------------------------------------------------|
| `Valor` | `string` | `^(RN\|RH\|RI)[0-9]{4}$`, ya normalizado         |

Se obtiene de un `CodigoDeTramo` (sus 6 primeros caracteres) o, en la consulta por ruta,
normalizando lo que llega en la URL (R-16).

Lo mismo vale para `CodigoDeTramo` en la consulta por código: lo que llega en la URL se
normaliza y valida con `CodigoDeTramo.TryCrear`, igual que en el alta (FR-021, R-24).

### `CodigoDeTramo` (objeto valor)

| Campo   | Tipo           | Regla                                                         |
|---------|----------------|---------------------------------------------------------------|
| `Valor` | `string`       | Normalizado: `Trim()` + `ToUpperInvariant()` (FR-002, R-05)   |
| `Ruta`  | `CodigoDeRuta` | Los 6 primeros caracteres de `Valor` (FR-004)                 |

- Formato: `^(RN|RH|RI)[0-9]{8}$` sobre el valor normalizado (10 caracteres). Si no cumple:
  motivo **`codigo`**: «El código debe tener 10 caracteres: RN, RH o RI, seguido de ocho dígitos
  (por ejemplo, RN99990040).» → 422.
- Que falte o quede vacío **no** es una regla del objeto valor: lo frena antes la validación de
  forma (400).

### `Tramo` (entidad raíz)

| Campo               | Tipo            | Regla / origen                                                |
|---------------------|-----------------|---------------------------------------------------------------|
| `Id`                | `Guid`          | `Guid.CreateVersion7()` al crearlo (FR-001, R-09)             |
| `Codigo`            | `CodigoDeTramo` | Ver arriba. Único en el sistema (FR-003, lo garantiza la base) |
| `Ruta`              | `CodigoDeRuta`  | Derivada de `Codigo`; no se carga aparte (FR-004)             |
| `Superficie`        | `Superficie`    | Del catálogo (FR-005)                                         |
| `ProgresivaInicial` | `decimal` (km)  | `>= 0`; `<= 999999.999`; hasta 3 decimales significativos (FR-006) |
| `ProgresivaFinal`   | `decimal` (km)  | `>= 0`; `<= 999999.999`; `> ProgresivaInicial`; hasta 3 decimales (FR-006) |

Creación: `Tramo.Crear(string codigo, Superficie superficie, decimal inicial, decimal final)`
devuelve **o** un `Tramo` **o** la lista completa de motivos incumplidos, nunca sólo el primero
(CA-2.7). No lanza excepciones por reglas. Motivos (campo → mensaje):

| Regla                          | Campo               | Mensaje                                                              | CA     |
|--------------------------------|---------------------|----------------------------------------------------------------------|--------|
| Formato del código             | `codigo`            | El código debe tener 10 caracteres: RN, RH o RI, seguido de ocho dígitos (por ejemplo, RN99990040). | CA-2.2 |
| Progresiva negativa            | `progresivaInicial` / `progresivaFinal` | Las progresivas no pueden ser negativas.         | CA-2.4 |
| Final no mayor que la inicial  | `progresivaFinal`   | La progresiva final debe ser mayor que la inicial.                   | CA-2.5 |
| Más de tres decimales          | `progresivaInicial` / `progresivaFinal` | Las progresivas admiten hasta tres decimales (precisión de un metro). | CA-2.6 |
| Mayor que el máximo            | `progresivaInicial` / `progresivaFinal` | Las progresivas no pueden superar 999999,999 km.                 | CA-2.13 |

**No se controla** la superposición de progresivas entre tramos de la misma ruta (FR-007).

La fecha y el autor del alta **no** son propiedades del Domain: los asigna la persistencia (ver
abajo y R-10).

### `MotivoDeRechazo` (registro)

`(string Campo, string Mensaje)`. Lo usan Domain y Application para juntar todos los motivos; la
WebAPI los agrupa por `Campo` en `errors` del `ValidationProblemDetails` (R-14).

## Application (`Tramos.Application`, sólo Domain)

### Caso de uso `DarDeAltaTramo`

Entrada: `PedidoDeAlta(string? Codigo, string? Superficie, decimal? ProgresivaInicial, decimal? ProgresivaFinal)`.

Paso 1, **forma** (`ValidadorDeFormaDelAlta`) → si falla: `MalFormado(motivos)` → 400 (FR-008):

| Condición                                              | Campo               | Mensaje                                                           | CA     |
|--------------------------------------------------------|---------------------|-------------------------------------------------------------------|--------|
| Código nulo, vacío o sólo espacios                     | `codigo`            | El código es obligatorio.                                         | CA-2.1 |
| Superficie nula o no exactamente del catálogo          | `superficie`        | La superficie es obligatoria y debe ser una de: Pavimentada, NoPavimentada. | CA-2.3 |
| Progresiva inicial nula                                | `progresivaInicial` | La progresiva inicial es obligatoria.                             | —      |
| Progresiva final nula                                  | `progresivaFinal`   | La progresiva final es obligatoria.                               | —      |

Paso 2, **reglas** (sólo si la forma está bien): `Tramo.Crear(...)` + puertos. Se juntan todos:

| Regla                       | Campo    | Mensaje                                  | CA     |
|-----------------------------|----------|------------------------------------------|--------|
| La ruta no existe           | `codigo` | La ruta RN1234 no existe.                | CA-2.9 |
| El código ya existe         | `codigo` | Ya existe un tramo con el código RN99990040. | CA-2.8 |

Las reglas de base se consultan sólo si el código tiene formato válido. Si hay algún motivo →
`ReglasIncumplidas(motivos)` → 422. Si no, se guarda; si al guardar la base informa código
duplicado (concurrencia, R-07) → `ReglasIncumplidas([código ya existe])` → 422. Si se guarda →
`Aceptado(tramo)` → 201.

### Consultas

- `ConsultarTramo(Guid id)` → `Tramo?` (nulo → 404, FR-011).
- `ConsultarTramoPorCodigo(string codigo)` → `Tramo?` (FR-021, R-24): se normaliza y valida con
  `CodigoDeTramo.TryCrear`; formato inválido → nulo sin consultar el repositorio; formato válido →
  `IRepositorioDeTramos.ObtenerPorCodigoAsync`. Nulo → 404 (CA-3.8). En `ConsultarTramos` es el
  método `ObtenerPorCodigoAsync(string?)`.
- `ConsultarTramosDeRuta(string codigoRuta)` → lista ordenada por `ProgresivaInicial`, `Codigo`
  (FR-012, R-16). Código de ruta inválido o inexistente → lista vacía.

### Puertos (los implementa Infrastructure o WebAPI)

| Puerto                 | Operaciones                                                                                   | Implementa     |
|------------------------|-----------------------------------------------------------------------------------------------|----------------|
| `IRepositorioDeTramos` | `ExisteCodigoAsync(CodigoDeTramo)`, `AgregarAsync(Tramo) → Guardado \| CodigoDuplicado`, `ObtenerAsync(Guid)`, `ObtenerPorCodigoAsync(CodigoDeTramo)`, `ListarDeRutaAsync(CodigoDeRuta)` | Infrastructure |
| `IRepositorioDeRutas`  | `ExisteAsync(CodigoDeRuta)`                                                                   | Infrastructure |
| `IUsuarioActual`       | `Identificador` (el `sub` del token)                                                          | WebAPI         |

El reloj es `System.TimeProvider` (biblioteca base), no un puerto propio.

## Persistencia (PostgreSQL + PostGIS, migración inicial)

Extensión: `postgis` (declarada en la migración, R-17). Nombres en minúsculas con guiones bajos.

### Tabla `rutas`

| Columna  | Tipo         | Restricción           |
|----------|--------------|-----------------------|
| `codigo` | `varchar(6)` | `pk_rutas` (PK)       |

Sin alta en esta funcionalidad: las pruebas y el quickstart insertan las filas (R-08).

### Tabla `tramos`

| Columna              | Tipo            | Restricción                                              |
|----------------------|-----------------|----------------------------------------------------------|
| `id`                 | `uuid`          | `pk_tramos` (PK)                                         |
| `codigo`             | `varchar(10)`   | `NOT NULL`, **`ux_tramos_codigo` (único)** (FR-003, FR-009) |
| `ruta_codigo`        | `varchar(6)`    | `NOT NULL`, **`fk_tramos_rutas` → `rutas(codigo)`** (FR-004) |
| `superficie`         | `varchar(20)`   | `NOT NULL`; texto del enum (`Pavimentada` / `NoPavimentada`) |
| `progresiva_inicial` | `numeric(9,3)`  | `NOT NULL`; máximo 999999,999 (FR-006, R-06)             |
| `progresiva_final`   | `numeric(9,3)`  | `NOT NULL`; máximo 999999,999 (FR-006, R-06)             |
| `fecha_alta`         | `timestamptz`   | `NOT NULL`; propiedad sombra, la asigna el interceptor (FR-010) |
| `autor_alta`         | `varchar(200)`  | `NOT NULL`; propiedad sombra, la asigna el interceptor (FR-010) |

Índices: `ux_tramos_codigo (codigo)`, `ix_tramos_ruta_progresiva (ruta_codigo, progresiva_inicial)`.
La consulta por código (FR-021) busca por `codigo` ya normalizado y usa `ux_tramos_codigo`: no
hace falta migración nueva.

Reglas que viven en la base y su prueba de integración (constitución V):

| Regla                      | Objeto            | Prueba                                                       |
|----------------------------|-------------------|--------------------------------------------------------------|
| Código único               | `ux_tramos_codigo`| Infrastructure: dos contextos agregan el mismo código; el segundo recibe `CodigoDuplicado` (CA-2.10). |
| Ruta existente             | `fk_tramos_rutas` | Infrastructure: insertar un tramo de ruta inexistente salteando el caso de uso falla. |
| Fecha y autor obligatorios | `NOT NULL` + interceptor | WebAPI: CA-1.2.                                       |

### Registro de escritura (constitución VII)

`RegistroDeEscrituraInterceptor` (Infrastructure) recorre las entradas en estado `Added` de los
tipos configurados con `TieneRegistroDeEscritura()` y asigna `fecha_alta = TimeProvider.GetUtcNow()`
y `autor_alta = IUsuarioActual.Identificador`. Es el único lugar donde se asignan. Sin usuario
identificado no hay escritura posible (la API corta antes con 401); si aun así llegara vacío, el
interceptor lanza una excepción en vez de guardar un autor vacío.

## Contracts (`Tramos.Contracts`, sin dependencias)

| Tipo                     | Campos (JSON camelCase)                                                                 |
|--------------------------|-----------------------------------------------------------------------------------------|
| `AltaDeTramoPedido`      | `codigo: string?`, `superficie: string?`, `progresivaInicial: decimal?`, `progresivaFinal: decimal?` |
| `TramoRespuesta`         | `id: Guid`, `codigo: string`, `superficie: string`, `progresivaInicial: decimal`, `progresivaFinal: decimal` |
| `CatalogoDeSuperficies`  | `Valores: IReadOnlyList<string>` = `Pavimentada`, `NoPavimentada` (R-13)                |
| `TokenDeDesarrolloPedido`| `usuario: string` (obligatorio, 200 caracteres como máximo, el largo de `tramos.autor_alta`), `rol: string` (`carga` o `consulta`) (sólo `Development`, R-11) |
| `TokenDeDesarrolloRespuesta` | `token: string`                                                                     |

`TramoRespuesta` **no** tiene fecha, autor ni longitud (FR-019). Campos extra que mande el cliente
en el alta (`fechaAlta`, `autor`, `ruta`, `id`) se ignoran.

## Estados

El tramo no tiene transiciones en esta funcionalidad: existe desde que el alta se acepta. Baja y
modificación están fuera de alcance.
