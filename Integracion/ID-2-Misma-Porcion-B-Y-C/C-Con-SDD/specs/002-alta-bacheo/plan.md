# Implementation Plan: Alta de bacheo sobre un tramo

**Branch**: `002-alta-bacheo` | **Date**: 2026-12-09 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/002-alta-bacheo/spec.md`

**Note**: plan generado sin interfaz interactiva. Las decisiones que no fijaban la spec, la
constitución ni el pedido se tomaron eligiendo la más simple que cumple la constitución y están
en [research.md](research.md) (R-01 a R-24). Se construye sobre el esqueleto
(`EJ-N1.11-Esqueleto.slnx`) y sobre `001-alta-tramo`, cuyas decisiones siguen valiendo (citadas
como «001 R-xx»).

## Summary

Alta de un bacheo sobre un tramo existente (código del tramo, progresiva, área), consulta por
identificador, inventario de bacheos de un tramo, corrección del área y marcado reparado, todo
por la API. Rechazo en dos pasos (forma → 400, reglas → 422, con todos los motivos de cada
paso), estado inicial `Detectado` con una sola transición a `Reparado` garantizada también ante
pedidos simultáneos, y fecha y autor del alta y de la última modificación asignados por el
servidor en el único punto que ya existe.

Enfoque técnico, sin proyectos ni paquetes nuevos: la entidad `Bacheo` y el enum
`EstadoDeBacheo` en `Tramos.Domain` (reglas de progresiva, área y estado); forma, casos de uso,
modelo de lectura `FichaDeBacheo` y el puerto `IRepositorioDeBacheos` en `Tramos.Application`;
la tabla `bacheos` con clave foránea por código a `tramos`, el bloqueo de fila `FOR UPDATE` para
las modificaciones y el interceptor de registro extendido a las modificaciones en
`Tramos.Infrastructure`; cinco puntos Minimal API con OpenAPI y las políticas JWT de la 001 en
`Tramos.WebAPI`; los DTO en `Tramos.Contracts`. El panel no cambia. Pruebas NUnit: unitarias sin
base en Domain.Tests y Application.Tests; integración contra la base PostGIS ya levantada
(`TRAMOS_PRUEBAS_DB`) en Infrastructure.Tests y WebAPI.Tests (API en proceso).

## Technical Context

**Language/Version**: C# sobre .NET 10 (`net10.0`), SDK `10.0.403` fijado en `global.json` (`rollForward: latestPatch`).

**Primary Dependencies**: las mismas de la 001, todas ya en `Directory.Packages.props` y ya
referenciadas por los proyectos; **no se agregan filas ni `PackageReference`**:

| Proyecto | Paquetes (sin cambios) |
|----------|------------------------|
| `Tramos.Domain`, `Tramos.Application`, `Tramos.Contracts` | ninguno |
| `Tramos.Infrastructure` | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, `Microsoft.EntityFrameworkCore.Relational` 10.0.12, `Microsoft.EntityFrameworkCore.Design` 10.0.12 (`PrivateAssets="all"`) |
| `Tramos.WebAPI` | `Microsoft.AspNetCore.OpenApi` 10.0.16, `Scalar.AspNetCore` 3.4.4, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 |
| Pruebas | `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0, `Microsoft.NET.Test.Sdk` 17.14.0, `Microsoft.AspNetCore.Mvc.Testing` 10.0.11 (WebAPI.Tests) |
| Herramienta | `dotnet-ef` 10.0.12, local en `.config/dotnet-tools.json` (para la migración `Bacheos`) |

**Storage**: PostgreSQL con PostGIS (`postgis/postgis:18-3.7`); esquema por migraciones de EF
Core. Nueva tabla `bacheos`; `ux_tramos_codigo` pasa de índice único a restricción única con el
mismo nombre (ver [data-model.md](data-model.md), R-05, R-17).

**Testing**: NUnit. Unitarias sin base ni pantalla (categoría `Unitaria`); integración contra una
base PostGIS **ya levantada**, con la cadena de `TRAMOS_PRUEBAS_DB` (categoría `Integracion`),
en las fijaciones que ya existen. Sin Testcontainers y sin base en memoria (R-01). API en proceso
con `WebApplicationFactory`. Un único comando: `dotnet test EJ-N1.11-Esqueleto.slnx`, que corre
también las pruebas de la 001.

**Target Platform**: contenedores Linux (`compose.yaml`: `db`, `api`, `panel`), sin cambios en
`compose.yaml` ni en los `Dockerfile`.

**Project Type**: servicio web (Web API) en capas limpias; el panel Blazor no cambia.

**Performance Goals**: sin metas de rendimiento en la spec (SC-002 se retiró). SC-003 se cumple
porque cada escritura se confirma antes de responder y la consulta lee de la misma base.

**Constraints**: validación en dos pasos 400/422 con todos los motivos (FR-007); una sola
reparación ante pedidos simultáneos (FR-011); fecha y autor del servidor, en un único punto, sin
valores anteriores (FR-012); ningún rechazo guarda datos (FR-007, FR-014); sólo componentes de
código abierto (constitución I).

**Scale/Scope**: una entidad nueva (`Bacheo`) con un catálogo de dos estados, cinco puntos de API,
ninguna pantalla. 38 criterios de aceptación (`CA-1.1` a `CA-5.6`).

**NEEDS CLARIFICATION**: ninguno. Todo lo abierto se resolvió en [research.md](research.md).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Cómo lo cumple el plan | Estado |
|-----------|------------------------|--------|
| **I. Código abierto** | Sin componentes nuevos: los mismos paquetes MIT/Apache/PostgreSQL License e imágenes de la 001. | ✅ |
| **II. C# / .NET 10** | Proyectos `net10.0` existentes; SDK de `global.json`; ninguna versión nueva, ningún `PackageReference` nuevo. | ✅ |
| **III. Arquitectura limpia** | Reglas del bacheo en Domain (sólo `System.*`); forma, casos de uso y puerto en Application (sólo Domain); persistencia en Infrastructure (sin WebAPI ni Contracts); DTO en Contracts sin dependencias; la WebAPI sólo traduce resultados. La precisión del área se escribe una vez en el Domain y la usa la forma (R-03). Las pruebas de referencias del esqueleto no se tocan. | ✅ |
| **IV. Regla → API → pantalla** | Fases en ese orden (abajo). Los cinco puntos aparecen en OpenAPI con tipos y errores ([contracts/openapi.yaml](contracts/openapi.yaml)) y `ContratoOpenApiTests` lo verifica. Sin pantalla: la spec la deja para después, lo que respeta el orden. | ✅ |
| **V. PostgreSQL con PostGIS** | Migración `Bacheos` versionada; `fk_bacheos_tramos` y el bloqueo de fila son reglas de base con prueba de integración ([data-model.md](data-model.md)). Sin geometría (fuera de alcance de la spec). | ✅ |
| **VI. Pruebas unitarias e integración contra PostGIS real** | Unitarias para todas las reglas de Domain y Application (dobles de puertos sólo ahí, R-19); integración contra PostGIS real en contenedor para toda escritura, la concurrencia y las reglas de base; API en proceso. La base la levanta `docker compose`, no Testcontainers (pedido explícito, 001 R-01). Una prueba roja bloquea (R-22). | ✅ |
| **VII. Trazabilidad** | El mismo `RegistroDeEscrituraInterceptor` asigna también la fecha y el autor de la modificación (R-07): sigue siendo un único punto, el cliente no puede informarlos y la modificación por `ExecuteUpdate` se descartó justamente porque lo saltea (R-09). Pruebas de integración CA-1.2, CA-4.2, CA-5.2 y `RegistroDeModificacionTests`. | ✅ |
| **VIII. Historias dado/cuando/entonces** | La spec cumple; cada CA tiene al menos una prueba (tabla de cobertura). | ✅ |
| **IX. Contenedores** | Sin cambios en `compose.yaml`: la API aplica la migración nueva al arrancar (001 R-17); `docker compose down -v && docker compose up -d --build` levanta desde cero. | ✅ |

**Componentes que se suman a la pila**: ninguno.

**Resultado de la verificación previa**: PASA, sin violaciones.

## Project Structure

### Documentation (this feature)

```text
specs/002-alta-bacheo/
├── plan.md              # Este archivo
├── research.md          # Fase 0: decisiones R-01 a R-24
├── data-model.md        # Fase 1: entidad, estados, reglas, tabla
├── quickstart.md        # Fase 1: guía de validación de punta a punta
├── contracts/
│   └── openapi.yaml     # Fase 1: contrato esperado de los puntos nuevos
├── checklists/
│   └── requirements.md  # (de /speckit-specify)
└── tasks.md             # Fase 2 (/speckit-tasks; no lo crea este comando)
```

### Source Code (repository root)

Se construye sobre los proyectos existentes; **no se agregan proyectos**. `NUEVO` = archivo
nuevo; `CAMBIA` = archivo de la 001 que se modifica. Dentro de cada proyecto, una carpeta por
agregado (`Bacheos/`) con el espacio de nombres de la capa, como hizo la 001 con `Tramos/`.

```text
ID-2C-Con-SDD.slnx                            # CAMBIA: carpeta /specs/002-alta-bacheo/ (R-24)

src/
├── EJ-N1.11.Tramos.Domain/
│   └── Bacheos/
│       ├── EstadoDeBacheo.cs                 # NUEVO: Detectado | Reparado
│       ├── CamposDelBacheo.cs                # NUEVO: codigoTramo, progresiva, area, estado
│       └── Bacheo.cs                         # NUEVO: Crear, ValidarArea, AreaTienePrecisionAdmitida,
│                                             #        CorregirArea, MarcarReparado; CreacionDeBacheo
├── EJ-N1.11.Tramos.Application/
│   └── Bacheos/
│       ├── PedidoDeAltaDeBacheo.cs           # NUEVO (y PedidoDeCorreccionDeArea)
│       ├── ValidadorDeFormaDeBacheo.cs       # NUEVO: paso 1 (400) del alta y de la corrección
│       ├── FichaDeBacheo.cs                  # NUEVO: modelo de lectura con fecha y autor (R-08)
│       ├── DarDeAltaBacheo.cs                # NUEVO
│       ├── CorregirAreaDeBacheo.cs           # NUEVO
│       ├── MarcarBacheoReparado.cs           # NUEVO
│       ├── ConsultarBacheos.cs               # NUEVO: por id y de un tramo
│       ├── ResultadosDeBacheo.cs             # NUEVO: ResultadoDeAltaDeBacheo, ResultadoDeModificacionDeBacheo
│       └── IRepositorioDeBacheos.cs          # NUEVO (y ResultadoDeModificacion)
├── EJ-N1.11.Tramos.Infrastructure/
│   ├── DependencyInjection.cs                # CAMBIA: registra IRepositorioDeBacheos
│   └── Persistencia/
│       ├── TramosDbContext.cs                # CAMBIA: aplica BacheoConfiguracion
│       ├── RegistroDeEscrituraInterceptor.cs # CAMBIA: Modified, TieneRegistroDeModificacion, DetectChanges (R-07)
│       ├── RepositorioDeBacheos.cs           # NUEVO: fichas, orden, ModificarAsync con FOR UPDATE (R-09)
│       ├── Configuraciones/
│       │   ├── BacheoConfiguracion.cs        # NUEVO
│       │   └── TramoConfiguracion.cs         # CAMBIA: ux_tramos_codigo como clave alternativa (R-05)
│       └── Migraciones/                      # NUEVO: migración Bacheos (+ snapshot actualizado)
├── EJ-N1.11.Tramos.Contracts/
│   └── Bacheos/                              # NUEVO: AltaDeBacheoPedido, CorreccionDeAreaPedido, BacheoRespuesta
└── EJ-N1.11.Tramos.WebAPI/
    ├── Program.cs                            # CAMBIA: casos de uso, transformador, MapBacheos()
    ├── OpenApi/EstadoDeBacheoEnumTransformer.cs # NUEVO: enum de estado desde el Domain (R-11)
    ├── Tramos/TramosEndpoints.cs             # CAMBIA: Rechazo pasa a internal para reutilizarlo (R-23)
    └── Bacheos/
        ├── BacheosEndpoints.cs               # NUEVO: los cinco puntos (R-10)
        └── MapeoDeBacheos.cs                 # NUEVO: FichaDeBacheo → BacheoRespuesta

tests/
├── EJ-N1.11.Tramos.Domain.Tests/
│   └── Bacheos/BacheoTests.cs                # NUEVO  [Unitaria]
├── EJ-N1.11.Tramos.Application.Tests/
│   ├── Tramos/Dobles/RepositorioDeBacheosFalso.cs # NUEVO, junto a los dobles de la 001
│   └── Bacheos/                              # NUEVO  [Unitaria]
│       ├── ValidadorDeFormaDeBacheoTests.cs
│       ├── DarDeAltaBacheoTests.cs
│       ├── CorregirAreaDeBacheoTests.cs
│       ├── MarcarBacheoReparadoTests.cs
│       └── ConsultarBacheosTests.cs
├── EJ-N1.11.Tramos.Infrastructure.Tests/
│   └── Persistencia/                         # espacio Tramos.Infrastructure.Tests.Persistencia  [Integracion]
│       ├── BaseDePruebas.cs                  # CAMBIA: TRUNCATE bacheos, tramos, rutas (R-01)
│       ├── ClaveForaneaDeTramoTests.cs       # NUEVO: fk_bacheos_tramos
│       ├── RegistroDeModificacionTests.cs    # NUEVO: alta deja la modificación nula; modificar la llena
│       └── ReparacionSimultaneaTests.cs      # NUEVO: CA-5.4 con dos contextos
└── EJ-N1.11.Tramos.WebAPI.Tests/
    ├── ContratoOpenApiTests.cs               # CAMBIA: los cinco puntos, BacheoRespuesta, enum de estado
    ├── Tramos/FabricaDeLaApi.cs              # CAMBIA: TRUNCATE con bacheos; LeerBacheosAsync (R-01)
    └── Bacheos/                              # NUEVO, espacio Tramos.WebAPI.Tests.Integracion  [Integracion]
        ├── AltaDeBacheoTests.cs
        ├── RechazoDelAltaDeBacheoTests.cs
        ├── ConsultaDeBacheosTests.cs
        ├── CorreccionDelAreaTests.cs
        └── ReparacionTests.cs
```

Las pruebas de integración nuevas de WebAPI.Tests usan el espacio de nombres
`Tramos.WebAPI.Tests.Integracion` (el de la fijación `BaseDeLaApi`), no uno que termine en
`.Bacheos`: así quedan bajo la fijación y no repiten el problema de espacios de nombres que la
001 anotó al implementar. Lo mismo vale para Domain, Application y Contracts: los tipos de
`Bacheos/` usan el espacio de la capa.

Sus datos de partida (la ruta `RN9999` y el tramo `RN99990020`, de 0,000 a 12,500 km) se cargan
por la API de la 001 (`POST /tramos` con token de carga) en el `[SetUp]`, después de vaciar.

**Structure Decision**: la del esqueleto, una capa por proyecto en `src/` y un proyecto de pruebas
por capa en `tests/` («Pila y capas del esqueleto» de la constitución), con una carpeta por
agregado.

## Fases de entrega (constitución IV)

1. **Regla**: Domain (`EstadoDeBacheo`, `Bacheo`) y Application (forma, casos de uso, consultas,
   `FichaDeBacheo`, puerto) con sus pruebas unitarias en verde.
2. **Persistencia**: Infrastructure (configuración, clave alternativa del tramo, interceptor
   extendido, repositorio con bloqueo, migración `Bacheos`) con sus pruebas de integración; las
   de la 001 (`UnicidadDelCodigoTests`, `RegistroDeEscrituraTests`) siguen en verde.
3. **API**: cinco puntos, OpenAPI y `ProblemDetails`, con las pruebas de integración de
   WebAPI.Tests y `ContratoOpenApiTests` en verde. Demostración del [quickstart](quickstart.md).
4. **Pantalla**: no corresponde en esta funcionalidad (FR-013).

Dentro de cada fase, el orden de las historias es el de la spec: US1 y US2 (alta y rechazo, P1),
después US3, US4 y US5 (P2).

## Cobertura de criterios

Cada prueba lleva el criterio al principio del nombre (`CA_x_y_...`) (R-18). U = unitaria,
I = integración contra PostGIS. Clases de Domain.Tests y Application.Tests en `Bacheos/`;
de Infrastructure.Tests en `Persistencia/`; de WebAPI.Tests en `Bacheos/`.

| CA | Clase | Dónde | Qué verifica |
|----|-------|-------|--------------|
| CA-1.1 | U | Domain `BacheoTests`, Application `DarDeAltaBacheoTests` | 4,250 / 3,75 sobre `RN99990020` → bacheo con id, misma progresiva y área, `Detectado`; `Aceptado` y el doble recibió el bacheo |
| CA-1.1 | I | WebAPI `AltaDeBacheoTests` | 201, `Location`, fila con `tramo_codigo = RN99990020`, 4,250, 3,75, `Detectado` |
| CA-1.2 | I | WebAPI `AltaDeBacheoTests` | Token `carga.demo`, cuerpo con fecha y autores falsos → `autor_alta = carga.demo`, fecha entre antes y después; modificación `NULL` |
| CA-1.3 | U | Application `DarDeAltaBacheoTests` | `"  rn99990020 "` → el doble de tramos recibe `RN99990020`; el bacheo queda en ese tramo |
| CA-1.3 | I | WebAPI `AltaDeBacheoTests` | La fila guarda `RN99990020` |
| CA-1.4 | U | Domain `BacheoTests`, Application `DarDeAltaBacheoTests` | Todo bacheo creado está `Detectado` (el pedido no tiene estado) |
| CA-1.4 | I | WebAPI `AltaDeBacheoTests` | Cuerpo con `"estado":"Reparado"` → fila `Detectado` |
| CA-1.5 | U | Domain `BacheoTests` | Progresivas 0,000 y 12,500 se aceptan |
| CA-1.5 | I | WebAPI `AltaDeBacheoTests` | Dos POST en los extremos → 201 los dos |
| CA-1.6 | I | WebAPI `AltaDeBacheoTests` | Dos POST en 4,250 → 201 los dos, dos filas |
| CA-1.7 | I | WebAPI `AltaDeBacheoTests` | Token de consulta → 403, `bacheos` sin filas |
| CA-1.8 | I | WebAPI `AltaDeBacheoTests` | Sin token → 401, `bacheos` sin filas |
| CA-2.1 | U | Application `ValidadorDeFormaDeBacheoTests` | Código nulo, `""`, `"   "`; progresiva nula; área nula → mal formado con cada campo |
| CA-2.2 | U | Application `DarDeAltaBacheoTests` | `RX12` → motivo sin consultar el repositorio; `RN99990099` sin tramo → motivo |
| CA-2.2 | I | WebAPI `RechazoDelAltaDeBacheoTests` | `RN99990099` y `RX12` → 422 `codigoTramo` «no existe» |
| CA-2.3 | U | Domain `BacheoTests` | 12,501 y -0,001 → motivo `progresiva` con 0,000 y 12,500 en el mensaje |
| CA-2.3 | I | WebAPI `RechazoDelAltaDeBacheoTests` | 12,501 → 422 con las progresivas del tramo guardado |
| CA-2.4 | U | Domain `BacheoTests` | 4,2501 → motivo de precisión (regla, no forma); 4,2500 se acepta |
| CA-2.5 | U | Domain `BacheoTests` | Área 0 y -1 → motivo; 0,01 se acepta |
| CA-2.6 | U | Application `ValidadorDeFormaDeBacheoTests` | 3,755 → mal formado `area`; 3,750 bien formado; Domain: `Crear` con 3,755 lanza (R-03) |
| CA-2.7 | U | Domain `BacheoTests` | 10000000,00 → motivo del máximo; 9999999,99 se acepta |
| CA-2.8 | U | Domain `BacheoTests`, Application `DarDeAltaBacheoTests` | Progresiva fuera + área negativa → los dos motivos; tramo inexistente + área negativa → los dos |
| CA-2.8 | I | WebAPI `RechazoDelAltaDeBacheoTests` | 12,501 y área -1 → 422 con `progresiva` y `area` juntos |
| CA-2.9 | U | Application `DarDeAltaBacheoTests` | Sin área + progresiva fuera → `MalFormado` sólo con `area`; el repositorio de tramos no se consultó |
| CA-2.9 | I | WebAPI `RechazoDelAltaDeBacheoTests` | Mismo pedido → 400 con `area` y sin `progresiva` |
| CA-2.10 | I | WebAPI `RechazoDelAltaDeBacheoTests` | Tras cada rechazo (400, 401, 403, 422) `bacheos` sin filas y el inventario vacío |
| CA-3.1 | I | WebAPI `ConsultaDeBacheosTests` | 200 con exactamente nueve propiedades; `fechaModificacion` y `autorModificacion` `null` |
| CA-3.2 | I | WebAPI `ConsultaDeBacheosTests` | Guid inexistente → 404 |
| CA-3.3 | I | WebAPI `ConsultaDeBacheosTests` | Tres bacheos cargados en desorden (uno reparado, dos en la misma progresiva) → orden por progresiva y alta, estado actual |
| CA-3.4 | I | WebAPI `ConsultaDeBacheosTests` | Tramo sin bacheos → `[]` |
| CA-3.5 | U | Application `ConsultarBacheosTests` | `RX12` → nulo sin consultar; `RN99990099` → nulo; `"  rn99990020 "` → lista del tramo normalizado |
| CA-3.5 | I | WebAPI `ConsultaDeBacheosTests` | `RN99990099` y `RX12` → 404; `%20%20rn99990020%20` → 200 |
| CA-3.6 | I | WebAPI `ConsultaDeBacheosTests` | Token de consulta y de carga → 200 en los dos puntos |
| CA-3.7 | I | WebAPI `ConsultaDeBacheosTests` | Sin token → 401 en los dos puntos |
| CA-4.1 | U | Domain `BacheoTests`, Application `CorregirAreaDeBacheoTests` | 3,75 → 4,10; id, tramo, progresiva y estado iguales |
| CA-4.1 | I | WebAPI `CorreccionDelAreaTests` | 200, fila con 4,10 y lo demás igual |
| CA-4.2 | I | WebAPI `CorreccionDelAreaTests` | Token `carga.demo2`, cuerpo con fecha y autor falsos → modificación con `carga.demo2` y fecha del servidor; alta sin cambios |
| CA-4.3 | U | Domain `BacheoTests`, Application `ValidadorDeFormaDeBacheoTests` y `CorregirAreaDeBacheoTests` | 0, -1, 10000000 → motivos y área sin cambio (422); 3,755 → mal formado (400); el doble no guarda |
| CA-4.3 | I | WebAPI `CorreccionDelAreaTests` | 0 y 10000000 → 422, 3,755 → 400; la fila no cambia |
| CA-4.4 | U | Application `ValidadorDeFormaDeBacheoTests` | Área nula → mal formado «obligatoria» |
| CA-4.4 | I | WebAPI `CorreccionDelAreaTests` | Cuerpo sin área → 400; la fila no cambia |
| CA-4.5 | U | Domain `BacheoTests` | Bacheo `Reparado` → `CorregirArea` sin motivos, sigue `Reparado` |
| CA-4.5 | I | WebAPI `CorreccionDelAreaTests` | Corregir uno reparado (por `POST .../reparacion`, Phase 7) → 200, sigue `Reparado` |
| CA-4.6 | I | WebAPI `CorreccionDelAreaTests` | Guid inexistente → 404 |
| CA-4.7 | I | WebAPI `CorreccionDelAreaTests` | Consulta → 403; sin token → 401; fila sin cambios |
| CA-5.1 | U | Domain `BacheoTests`, Application `MarcarBacheoReparadoTests` | `Detectado` → `Reparado`; lo demás igual |
| CA-5.1 | I | WebAPI `ReparacionTests` | 200, fila `Reparado`, el inventario lo muestra `Reparado` |
| CA-5.2 | I | WebAPI `ReparacionTests` | Token `carga.demo2` → modificación con `carga.demo2` y fecha del servidor; alta sin cambios; un cuerpo con fecha de reparación se ignora |
| CA-5.3 | U | Domain `BacheoTests`, Application `MarcarBacheoReparadoTests` | Segundo `MarcarReparado` → motivo `estado`; nada cambia |
| CA-5.3 | I | WebAPI `ReparacionTests` | Segundo POST → 422; `fecha_modificacion` y `autor_modificacion` sin cambio |
| CA-5.4 | I | Infrastructure `ReparacionSimultaneaTests`, WebAPI `ReparacionTests` | Dos contextos a la vez → un `Modificado` y un `Rechazado`; dos POST en paralelo → un 200 y un 422 |
| CA-5.5 | I | WebAPI `ReparacionTests` | Guid inexistente → 404 |
| CA-5.6 | I | WebAPI `ReparacionTests` | Consulta → 403; sin token → 401; fila sin cambios |

Además (reglas de base y contrato): `fk_bacheos_tramos` en Infrastructure
(`ClaveForaneaDeTramoTests`); el registro de alta y de modificación en Infrastructure
(`RegistroDeModificacionTests`, junto a `RegistroDeEscrituraTests` de la 001); el contrato en
WebAPI.Tests (`ContratoOpenApiTests`). Todas las pruebas de la 001 siguen corriendo en el mismo
comando (FR-023).

## Constitution Check (después del diseño de la Fase 1)

Re-evaluado con [data-model.md](data-model.md), [contracts/openapi.yaml](contracts/openapi.yaml)
y [quickstart.md](quickstart.md):

- **III**: el Domain no conoce fecha ni autor (`FichaDeBacheo` es de Application y sólo los lee);
  el repositorio no decide reglas (aplica el cambio que le pasa Application, que es un método del
  Domain); la API no valida. La única lista fuera del centro es el `enum` de estado del documento
  OpenAPI, que se toma del Domain con un transformador. ✅
- **IV**: el contrato documenta 400/401/403/404/422 en cada punto que los puede dar. ✅
- **V**: las reglas que viven en la base (`fk_bacheos_tramos`, el bloqueo de fila) tienen prueba
  de integración; el cambio de `ux_tramos_codigo` a restricción conserva nombre y efecto y lo
  sigue cubriendo `UnicidadDelCodigoTests`. ✅
- **VI**: ningún sustituto de la base en integración; las fijaciones existentes sólo cambian el
  `TRUNCATE`. ✅
- **VII**: un solo interceptor para alta y modificación; los DTO no tienen fecha ni autor; un
  rechazo no llega a `SaveChanges`. ✅
- **IX**: sin cambios en contenedores; la migración nueva se aplica al arrancar. ✅

**Resultado**: PASA. Pendientes a verificar al implementar (no son violaciones): que el
interceptor vea las entradas `Modified` (R-07, `DetectChanges`); que `dotnet-ef` genere el cambio
de `ux_tramos_codigo` con el mismo nombre (R-05); el bloqueo `FOR UPDATE` dentro de la
transacción de EF (R-09).

## Complexity Tracking

Sin violaciones de la constitución que justificar. Un desvío menor, justificado en R-05: la spec
dice que esta funcionalidad no modifica el tramo; la entidad `Tramo` no cambia, pero la unicidad
de su código pasa de índice a restricción (mismo nombre, mismo efecto) para poder referenciarla
con la clave foránea del bacheo.
