# Implementation Plan: Alta de tramo de ruta

**Branch**: `001-alta-tramo` | **Date**: 2026-12-09 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-alta-tramo/spec.md`

**Note**: plan generado sin interfaz interactiva. Las decisiones que no fijaban la spec, la
constitución ni el pedido se tomaron eligiendo la más simple que cumple la constitución y están
en [research.md](research.md) (R-01 a R-24).

**Cambio de intención (2026-12-09)**: se suma la consulta de un tramo por su código (FR-021,
CA-3.7 a CA-3.10), pedida desde el alta de un bacheo (E2). Decisión de diseño en R-24; tareas en
la fase 8 de [tasks.md](tasks.md).

## Summary

Alta de un tramo (código, superficie, progresivas) por la persona de carga, con rechazo en dos
pasos (forma → 400, reglas → 422, con todos los motivos de cada paso), unicidad del código
garantizada por la base también ante altas simultáneas, fecha y autor asignados por el servidor
en un único punto, y consulta por identificador, por código (normalizado como en el alta) y por
ruta para carga y consulta.

Enfoque técnico, sobre el esqueleto `EJ-N1.11-Esqueleto.slnx` sin agregar proyectos: las reglas
del tramo en `Tramos.Domain` (objetos valor `CodigoDeTramo` y `CodigoDeRuta`, entidad `Tramo`), la
validación de forma y el caso de uso en `Tramos.Application`, la persistencia con EF Core + Npgsql
sobre PostGIS en `Tramos.Infrastructure` (índice único, clave foránea, interceptor de registro de
escritura), cuatro puntos Minimal API con OpenAPI y JWT Bearer por rol en `Tramos.WebAPI`, los DTO
en `Tramos.Contracts` y las pantallas en `Tramos.Panel`, que sólo habla con la API. Pruebas NUnit:
unitarias sin base en Domain.Tests y Application.Tests; integración contra una base PostGIS ya
levantada (`TRAMOS_PRUEBAS_DB`) en Infrastructure.Tests y WebAPI.Tests (API en proceso).

## Technical Context

**Language/Version**: C# sobre .NET 10 (`net10.0`), SDK `10.0.403` fijado en `global.json` (`rollForward: latestPatch`).

**Primary Dependencies** (todas ya fijadas en `Directory.Packages.props`; no se agregan filas):

| Proyecto | Paquetes |
|----------|----------|
| `Tramos.Domain`, `Tramos.Application`, `Tramos.Contracts` | ninguno |
| `Tramos.Infrastructure` | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, `Microsoft.EntityFrameworkCore.Relational` 10.0.12, `Microsoft.EntityFrameworkCore.Design` 10.0.12 (`PrivateAssets="all"`) |
| `Tramos.WebAPI` | `Microsoft.AspNetCore.OpenApi` 10.0.16, `Scalar.AspNetCore` 3.4.4, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 |
| `Tramos.Panel` | ninguno (`HttpClient` y `System.Net.Http.Json` del framework) |
| Pruebas | los que ya tienen: `NUnit` 4.3.2, `NUnit3TestAdapter` 5.0.0, `Microsoft.NET.Test.Sdk` 17.14.0, `Microsoft.AspNetCore.Mvc.Testing` 10.0.11 (WebAPI.Tests) |
| Herramienta | `dotnet-ef` 10.0.12, local en `.config/dotnet-tools.json` (no es un `PackageVersion`) |

**Storage**: PostgreSQL con PostGIS, imagen `postgis/postgis:18-3.7`; esquema por migraciones de
EF Core en Infrastructure. Tablas `rutas` y `tramos` (ver [data-model.md](data-model.md)).

**Testing**: NUnit. Unitarias sin base ni pantalla (categoría `Unitaria`); integración contra una
base PostGIS **ya levantada**, cadena de conexión en `TRAMOS_PRUEBAS_DB` (categoría `Integracion`).
Sin Testcontainers y sin base en memoria (R-01, R-02). API en proceso con `WebApplicationFactory`.
Un único comando: `dotnet test EJ-N1.11-Esqueleto.slnx`.

**Target Platform**: contenedores Linux (`compose.yaml`: `db`, `api`, `panel`).

**Project Type**: servicio web (Web API) + panel web Blazor Interactive Server, en capas limpias.

**Performance Goals**: sin metas de rendimiento en la spec. SC-002 (alta en menos de 1 minuto) es
de usabilidad; SC-003 (consultable de inmediato) se cumple porque el alta es una escritura
confirmada antes de responder 201.

**Constraints**: validación en dos pasos 400/422 con todos los motivos (FR-008); unicidad ante
concurrencia (FR-009); fecha y autor del servidor (FR-010); ningún rechazo guarda datos (FR-018);
sólo componentes de código abierto (constitución I).

**Scale/Scope**: una entidad nueva (`Tramo`) y una de referencia (`Ruta`), cuatro puntos de API
más uno de desarrollo, tres pantallas del panel (la consulta por código es sólo de la API, R-24).
28 criterios de aceptación (`CA-1.1` a `CA-3.10`).

**NEEDS CLARIFICATION**: ninguno. Todo lo abierto se resolvió en [research.md](research.md).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principio | Cómo lo cumple el plan | Estado |
|-----------|------------------------|--------|
| **I. Código abierto** | Paquetes MIT/Apache/PostgreSQL License (EF Core, Npgsql, ASP.NET Core, Scalar, NUnit); imágenes .NET (MIT), PostgreSQL, PostGIS (GPL-2.0). Ningún componente nuevo fuera de `Directory.Packages.props`. | ✅ |
| **II. C# / .NET 10** | Todos los proyectos `net10.0`; SDK de `global.json`; versiones sólo en `Directory.Packages.props`, `PackageReference` sin versión. Sin saltos de versión mayor. | ✅ |
| **III. Arquitectura limpia** | Reglas del tramo en Domain (sólo `System.*`); forma y caso de uso en Application (sólo Domain); puertos implementados en Infrastructure (sin WebAPI ni Contracts) y en WebAPI (`IUsuarioActual`); Contracts sin dependencias; Panel sólo Contracts. La API no valida: traduce el resultado del caso de uso (R-03). Las pruebas de referencias del esqueleto no se tocan. | ✅ |
| **IV. Regla → API → pantalla** | Fases de entrega en ese orden (ver abajo). Los cinco puntos aparecen en OpenAPI con tipos y respuestas de error ([contracts/openapi.yaml](contracts/openapi.yaml)). | ✅ |
| **V. PostgreSQL con PostGIS** | Extensión `postgis`, tablas, índice único y clave foránea declarados en la migración inicial; nada a mano. Reglas de base con prueba de integración ([data-model.md](data-model.md)). Sin geometría: fuera de alcance de la spec. | ✅ |
| **VI. Pruebas unitarias e integración contra PostGIS real** | Unitarias para todas las reglas de Domain y Application; integración contra PostGIS real en contenedor para toda escritura y regla de base; API en proceso, sin puerto. La base la levanta `docker compose` antes de las pruebas, no Testcontainers (pedido explícito; sigue siendo la base real en contenedor, R-01). Una prueba roja bloquea: `dotnet test` sale con error y la revisión de la definición de terminado no integra el cambio; sin CI en esta funcionalidad (FR-016, R-22). | ✅ |
| **VII. Trazabilidad** | `RegistroDeEscrituraInterceptor`: único punto que asigna `fecha_alta` (reloj del servidor, `TimeProvider`) y `autor_alta` (identidad autenticada); el cliente no puede informarlos. Prueba de integración CA-1.2 (R-10). | ✅ |
| **VIII. Historias dado/cuando/entonces** | La spec cumple; cada CA tiene prueba (tabla de cobertura). | ✅ |
| **IX. Contenedores** | `compose.yaml` con `db`, `api` y `panel`; `Dockerfile` para API y panel; imágenes con etiqueta fija; `docker compose up` levanta desde cero y la API aplica las migraciones al arrancar, activadas sólo por la variable `BaseDeDatos__AplicarMigraciones` de `compose.yaml` (R-17, R-18). | ✅ |

**Componentes que se suman a la pila** (la constitución pide justificarlos; todos ya están
fijados en `Directory.Packages.props`):

- **JWT Bearer** (`Microsoft.AspNetCore.Authentication.JwtBearer`): FR-017 y FR-020 exigen
  distinguir 401/403 por rol y FR-010 un autor por persona; es lo mínimo que lo da (R-11).
- **Scalar** (`Scalar.AspNetCore`): interfaz para leer el documento OpenAPI en desarrollo; no
  agrega puntos al contrato (R-15).

**Resultado de la verificación previa**: PASA, sin violaciones.

## Project Structure

### Documentation (this feature)

```text
specs/001-alta-tramo/
├── plan.md              # Este archivo
├── research.md          # Fase 0: decisiones R-01 a R-24
├── data-model.md        # Fase 1: entidades, reglas, tablas
├── quickstart.md        # Fase 1: guía de validación de punta a punta
├── contracts/
│   └── openapi.yaml     # Fase 1: contrato esperado de la API
├── checklists/
│   └── requirements.md  # (de /speckit-specify)
└── tasks.md             # Fase 2 (/speckit-tasks; no lo crea este comando)
```

### Source Code (repository root)

Se construye sobre los proyectos existentes; **no se agregan proyectos**. Los archivos `Capa.cs`
y las pruebas de referencias quedan como están.

```text
.config/dotnet-tools.json                     # NUEVO: dotnet-ef 10.0.12 (herramienta local)
compose.yaml                                  # NUEVO: db, api, panel (R-18)

src/
├── EJ-N1.11.Tramos.Domain/
│   └── Tramos/
│       ├── Superficie.cs                     # enum del catálogo
│       ├── CodigoDeRuta.cs                   # objeto valor
│       ├── CodigoDeTramo.cs                  # objeto valor: normaliza y valida formato
│       ├── Tramo.cs                          # entidad: Crear → Tramo | motivos
│       └── MotivoDeRechazo.cs
├── EJ-N1.11.Tramos.Application/
│   └── Tramos/
│       ├── PedidoDeAlta.cs
│       ├── ValidadorDeFormaDelAlta.cs        # paso 1 (400)
│       ├── DarDeAltaTramo.cs                 # paso 2 (422) y guardado
│       ├── ResultadoDeAlta.cs                # Aceptado | MalFormado | ReglasIncumplidas
│       ├── ConsultarTramos.cs                # por id, por código (R-24) y por ruta
│       ├── IRepositorioDeTramos.cs
│       ├── IRepositorioDeRutas.cs
│       └── IUsuarioActual.cs
├── EJ-N1.11.Tramos.Infrastructure/
│   ├── DependencyInjection.cs                # AddInfrastructure(cadena)
│   └── Persistencia/
│       ├── TramosDbContext.cs
│       ├── TramosDbContextFactory.cs         # IDesignTimeDbContextFactory (dotnet-ef)
│       ├── Configuraciones/                  # TramoConfiguracion, RutaConfiguracion
│       ├── RegistroDeEscrituraInterceptor.cs # fecha y autor (VII)
│       ├── RepositorioDeTramos.cs            # traduce 23505 → CodigoDuplicado
│       ├── RepositorioDeRutas.cs
│       └── Migraciones/                      # migración inicial
├── EJ-N1.11.Tramos.Contracts/
│   └── Tramos/                               # AltaDeTramoPedido, TramoRespuesta, CatalogoDeSuperficies,
│                                             # TokenDeDesarrolloPedido/Respuesta
├── EJ-N1.11.Tramos.WebAPI/
│   ├── Program.cs                            # se mantiene /capas; se agregan servicios y puntos
│   ├── Dockerfile                            # NUEVO
│   ├── Autenticacion/                        # JWT, políticas PuedeCargar/PuedeConsultar,
│   │                                         # UsuarioActualDesdeHttp, punto /desarrollo/tokens
│   ├── OpenApi/                              # transformadores: esquema Bearer, enum de superficie
│   └── Tramos/TramosEndpoints.cs             # POST /tramos, GET /tramos/{id}, GET /tramos/codigo/{c},
│                                             # GET /rutas/{c}/tramos
└── EJ-N1.11.Tramos.Panel/
    ├── Dockerfile                            # NUEVO
    ├── Servicios/                            # SesionDelPanel (token por circuito), ClienteDeTramos
    └── Components/Pages/
        ├── Ingresar.razor
        ├── NuevoTramo.razor
        ├── Tramo.razor                       # /tramos/{id}
        └── TramosDeRuta.razor                # /rutas/{codigo}

tests/
├── EJ-N1.11.Tramos.Domain.Tests/
│   └── Tramos/                               # CodigoDeTramoTests, TramoTests   [Unitaria]
├── EJ-N1.11.Tramos.Application.Tests/
│   └── Tramos/                               # ValidadorDeFormaDelAltaTests, DarDeAltaTramoTests
│                                             # (dobles de puertos escritos a mano, R-20)  [Unitaria]
├── EJ-N1.11.Tramos.Infrastructure.Tests/
│   └── Persistencia/                         # espacio de nombres Tramos.Infrastructure.Tests.Persistencia
│       ├── BaseDePruebas.cs                  # [SetUpFixture]: lee TRAMOS_PRUEBAS_DB, crea <db>_infrastructure, migra
│       └── ...                               # índice único, clave foránea  [Integracion]
└── EJ-N1.11.Tramos.WebAPI.Tests/
    ├── Tokens.cs                             # firma tokens de carga/consulta
    ├── CatalogoDeSuperficiesTests.cs         # Contracts == Domain (R-13)  [Unitaria]
    └── Tramos/                               # espacio de nombres Tramos.WebAPI.Tests.Tramos
        ├── FabricaDeLaApi.cs                 # WebApplicationFactory con <db>_webapi y clave de prueba;
        │                                     # [SetUpFixture] que crea y migra <db>_webapi
        └── ...                               # AltaTests, ConsultaTests  [Integracion]
```

Cambios a proyectos existentes: `Tramos.Infrastructure.Tests` y `Tramos.WebAPI.Tests` no suman
paquetes (Npgsql y JwtBearer llegan por la referencia al proyecto de producción).

Las fijaciones de integración (`[SetUpFixture]`) van en un espacio de nombres hijo del proyecto
de pruebas, no en el raíz: NUnit aplica una `[SetUpFixture]` a su espacio de nombres y a los
hijos, y en el raíz su `Assert.Fail` por falta de `TRAMOS_PRUEBAS_DB` haría fallar también
`ReferenciasDeInfrastructureTests`, `SuperficieTests` y `CatalogoDeSuperficiesTests`, que no
usan la base (R-01).

**Structure Decision**: la del esqueleto, una capa por proyecto en `src/` y un proyecto de pruebas
por capa en `tests/`, tal como fija la constitución («Pila y capas del esqueleto»). Dentro de cada
proyecto, una carpeta por agregado (`Tramos/`).

## Fases de entrega (constitución IV)

1. **Regla**: Domain (`CodigoDeTramo`, `Tramo`) y Application (forma, caso de uso, consultas, puertos)
   con sus pruebas unitarias en verde.
2. **Persistencia**: Infrastructure (contexto, configuración, interceptor, repositorios,
   migración) con sus pruebas de integración contra PostGIS.
3. **API**: puntos, autenticación, OpenAPI y `ProblemDetails`, con las pruebas de integración de
   WebAPI.Tests en verde. `compose.yaml` y `Dockerfile` de la API.
4. **Pantalla**: panel (ingresar, nuevo tramo, consulta) sólo después de 3; `Dockerfile` del panel
   y servicio en `compose.yaml`. La pantalla del alta se construye al final de la historia 2,
   cuando `POST /tramos` ya responde y prueba 201, 400 y 422; la de consulta, al final de la
   historia 3. Demostración del [quickstart](quickstart.md).

Sin integración continua en esta funcionalidad: una prueba roja bloquea porque `dotnet test` sale
con error y el cambio no pasa la revisión de la definición de terminado (FR-016, R-22).

## Cobertura de criterios

Cada prueba lleva el criterio al principio del nombre (`CA_x_y_...`) (R-19). U = unitaria,
I = integración contra PostGIS.

| CA | Clase | Dónde | Qué verifica |
|----|-------|-------|--------------|
| CA-1.1 | U | Application.Tests `DarDeAltaTramoTests` | Pedido válido → `Aceptado` con id y los mismos datos; ruta `RN9999` |
| CA-1.1 | I | WebAPI.Tests `AltaTests` | 201, `Location`, fila guardada con esos datos y `ruta_codigo = RN9999` |
| CA-1.2 | I | WebAPI.Tests `AltaTests` | Pedido con `fechaAlta`/`autor` falsos → fila con `sub` del token y fecha entre antes/después |
| CA-1.3 | U | Domain.Tests `CodigoDeTramoTests` | `"  rn99990040 "` → `RN99990040` |
| CA-1.3 | I | WebAPI.Tests `AltaTests` | La fila guarda `RN99990040` |
| CA-1.4 | I | WebAPI.Tests `AltaTests` | Token de consulta → 403, tabla sin filas |
| CA-1.5 | I | WebAPI.Tests `AltaTests` | Sin token → 401, tabla sin filas |
| CA-2.1 | U | Application.Tests `ValidadorDeFormaDelAltaTests` | Código nulo, `""`, `"   "` → mal formado, motivo `codigo` |
| CA-2.2 | U | Domain.Tests `CodigoDeTramoTests` | `RX12`, `RN9999004`, `RN99990O40` → motivo con el formato esperado |
| CA-2.3 | U | Application.Tests `ValidadorDeFormaDelAltaTests` | Nula, `pavimentada`, `" Pavimentada"`, `Asfalto`, `"0"` → mal formado con las admitidas |
| CA-2.4 | U | Domain.Tests `TramoTests` | Inicial negativa → motivo de negativas; inicial `0` se acepta |
| CA-2.5 | U | Domain.Tests `TramoTests` | Final igual y menor que inicial → motivo |
| CA-2.6 | U | Domain.Tests `TramoTests` | `12.3501` → motivo; `12.3500` se acepta |
| CA-2.7 | U | Domain.Tests `TramoTests` y Application.Tests `DarDeAltaTramoTests` | Varias reglas a la vez (incluida ruta inexistente y código repetido por dobles) → todos los motivos |
| CA-2.7 | I | WebAPI.Tests `RechazoDelAltaTests` | Negativas + final no mayor + decimales → 422 con todos los motivos juntos |
| CA-2.8 | I | WebAPI.Tests `RechazoDelAltaTests` | `RN99990040` y `rn99990040` repetidos → 422; el existente no cambia |
| CA-2.9 | I | WebAPI.Tests `RechazoDelAltaTests` | `RN12340010` sin ruta → 422 |
| CA-2.10 | U | Application.Tests `DarDeAltaTramoTests` | `CodigoDuplicado` al guardar → 422 con el motivo de código existente |
| CA-2.10 | I | Infrastructure.Tests `UnicidadDelCodigoTests` y WebAPI.Tests `RechazoDelAltaTests` | Dos contextos guardan el mismo código: uno `Guardado`, otro `CodigoDuplicado`; dos POST en paralelo: un 201 y un 422 |
| CA-2.11 | I | WebAPI.Tests `RechazoDelAltaTests` | Tras cada rechazo (400, 401, 403, 422) la tabla `tramos` no tiene filas de ese código |
| CA-2.12 | I | WebAPI.Tests `RechazoDelAltaTests` (y U en `DarDeAltaTramoTests`) | Sin código + `Asfalto` + inicial negativa → 400 sólo con `codigo` y `superficie` |
| CA-2.13 | U | Domain.Tests `TramoTests` | Final `1000000.000` → motivo del máximo; `999999.999` se acepta |
| CA-3.1 | I | WebAPI.Tests `ConsultaTests` | 200 con exactamente cinco propiedades JSON |
| CA-3.2 | I | WebAPI.Tests `ConsultaTests` | Guid inexistente → 404 |
| CA-3.3 | I | WebAPI.Tests `ConsultaTests` | Tres tramos cargados en desorden → orden por progresiva inicial |
| CA-3.4 | I | WebAPI.Tests `ConsultaTests` | Ruta existente sin tramos → `[]` |
| CA-3.5 | I | WebAPI.Tests `ConsultaTests` | Token de consulta y de carga → 200 en ambos puntos |
| CA-3.6 | I | WebAPI.Tests `ConsultaTests` | Sin token → 401 en ambos puntos |
| CA-3.7 | U | Application.Tests `ConsultarTramosTests` | `RN99990020` y `"  rn99990020 "` → el tramo; el repositorio recibe `RN99990020` |
| CA-3.7 | I | WebAPI.Tests `ConsultaTests` | `GET /tramos/codigo/RN99990020` y con el código en minúsculas y espacios → 200 con exactamente las cinco propiedades |
| CA-3.8 | U | Application.Tests `ConsultarTramosTests` | Código sin tramo → nulo; `RX12`, `RN9999002` → nulo sin consultar el repositorio |
| CA-3.8 | I | WebAPI.Tests `ConsultaTests` | `RN99990099` sin tramo → 404; `RX12` → 404 (ni 400 ni 422) |
| CA-3.9 | I | WebAPI.Tests `ConsultaTests` | Token de consulta y de carga → 200 en la consulta por código |
| CA-3.10 | I | WebAPI.Tests `ConsultaTests` | Sin token → 401 en la consulta por código |

Además (reglas de base, constitución V): `fk_tramos_rutas` en Infrastructure.Tests
(`ClaveForaneaDeRutaTests`); el registro de escritura en Infrastructure.Tests
(`RegistroDeEscrituraTests`); el contrato OpenAPI en WebAPI.Tests (`ContratoOpenApiTests`).

**Espacios de nombres (desvío al implementar)**: las carpetas `Tramos/` no generan un espacio de
nombres `<capa>.Tramos`. Un espacio `Tramos.Domain.Tramos` (o `Tramos.WebAPI.Tests.Tramos`) tapa al
raíz `Tramos` dentro de `Tramos.Domain.*` y rompe `typeof(Tramos.Domain.Capa)` en las pruebas de
referencias del esqueleto, que no se tocan. Los tipos de cada carpeta `Tramos/` usan el espacio de
la capa (`Tramos.Domain`, `Tramos.Application`, `Tramos.Contracts`, `Tramos.WebAPI`), y la
fijación de integración de WebAPI.Tests vive en `Tramos.WebAPI.Tests.Integracion` (sigue siendo un
espacio hijo, como pide R-01).

## Constitution Check (después del diseño de la Fase 1)

Re-evaluado con [data-model.md](data-model.md), [contracts/openapi.yaml](contracts/openapi.yaml)
y [quickstart.md](quickstart.md):

- **III**: el diseño final no deja reglas en la API ni en el panel; la única lista fuera del
  centro (`CatalogoDeSuperficies` en Contracts, para el desplegable) no valida nada y una prueba la
  ata al enum del Domain (R-13). ✅
- **IV**: el contrato documenta las respuestas 400/401/403/404/422 de cada punto, incluido el de
  desarrollo y el de consulta por código (200/401/404). ✅
- **III** (consulta por código, R-24): la normalización y el formato del código se resuelven con
  `CodigoDeTramo` del Domain; la API sólo traduce nulo a 404. ✅
- **V**: las dos reglas que viven en la base tienen prueba de integración. ✅
- **VI**: ninguna prueba de integración usa un sustituto; los dobles de puertos sólo aparecen en
  unitarias (R-20). Sin la variable `TRAMOS_PRUEBAS_DB` las pruebas de integración fallan, no se
  saltean, y las que no usan la base siguen en verde (fijaciones en un espacio de nombres hijo). ✅
- **VII**: un solo interceptor; el DTO de alta no tiene fecha ni autor. ✅
- **IX**: `docker compose down -v && docker compose up -d --build` es el arranque desde cero del
  quickstart. ✅

**Resultado**: PASA. Pendientes a verificar al implementar (no son violaciones): etiquetas exactas
de las imágenes de .NET (R-18).

## Complexity Tracking

Sin violaciones de la constitución que justificar.
