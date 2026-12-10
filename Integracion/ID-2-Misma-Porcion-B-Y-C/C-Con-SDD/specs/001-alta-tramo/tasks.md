---

description: "Lista de tareas de la funcionalidad 001-alta-tramo"
---

# Tasks: Alta de tramo de ruta

**Input**: Documentos de diseño en `specs/001-alta-tramo/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/openapi.yaml](contracts/openapi.yaml),
[quickstart.md](quickstart.md)

**Tests**: PEDIDAS. La spec las exige (FR-013 a FR-016, SC-001) y quien pide la funcionalidad lo
repite: cada criterio de aceptación `CA-1.1` a `CA-3.6` tiene al menos una tarea de prueba. Las
pruebas se escriben ANTES de la implementación de su historia y deben fallar primero.

**Convenciones de las pruebas** (R-19, R-01, R-02):

- Cada método que cubre un criterio empieza con su identificador: `CA_2_8_Codigo_repetido_se_rechaza_con_422`.
- Categoría NUnit `[Category("Unitaria")]` (sin base ni pantalla) o `[Category("Integracion")]`
  (contra PostGIS real de `TRAMOS_PRUEBAS_DB`). Nunca base en memoria, SQLite ni Testcontainers.
- Sin `TRAMOS_PRUEBAS_DB`, las pruebas de integración FALLAN (no se ignoran).
- Las fijaciones de integración (`[SetUpFixture]`) van en un espacio de nombres hijo
  (`Tramos.Infrastructure.Tests.Persistencia`, `Tramos.WebAPI.Tests.Tramos`), nunca en el raíz del
  proyecto de pruebas, para que no alcancen a las pruebas que no usan la base (R-01).
- Las pruebas de referencias del esqueleto (`*ReferenciasDe*Tests`, `SuperficieTests`) no se tocan.

**Organization**: Tareas agrupadas por historia de usuario. Dentro de cada historia se respeta la
constitución IV: regla (Domain/Application con unitarias) → persistencia y API (con integración)
→ pantalla del panel. La pantalla del alta va al final de US2, cuando `POST /tramos` ya responde y
prueba 201, 400 y 422.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: puede correr en paralelo (otro archivo, sin dependencias pendientes)
- **[Story]**: historia a la que pertenece (US1, US2, US3)
- Las citas `data-model.md` → `Entidad.campo` remiten a la definición canónica del campo y sus
  restricciones; no se repiten acá.

## Path Conventions

Proyectos existentes del esqueleto (no se agregan proyectos):
`src/EJ-N1.11.Tramos.{Domain,Application,Infrastructure,Contracts,WebAPI,Panel}/` y
`tests/EJ-N1.11.Tramos.{Domain,Application,Infrastructure,WebAPI}.Tests/`. Dentro de cada proyecto,
carpeta `Tramos/` por agregado (Infrastructure usa `Persistencia/`).

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: herramientas, paquetes y base de datos de desarrollo

- [X] T001 Crear `.config/dotnet-tools.json` con la herramienta local `dotnet-ef` 10.0.12 (R-17) y comprobar `dotnet tool restore` desde la raíz
- [X] T002 [P] Agregar a `src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` los `PackageReference` sin versión de `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Relational` y `Microsoft.EntityFrameworkCore.Design` (este último con `PrivateAssets="all"`); no tocar `Directory.Packages.props`
- [X] T003 [P] Agregar a `src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj` los `PackageReference` sin versión de `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore` y `Microsoft.AspNetCore.Authentication.JwtBearer`
- [X] T004 [P] Crear `compose.yaml` en la raíz con el servicio `db` (`postgis/postgis:18-3.7`, usuario/clave/base `tramos` rotulados como de desarrollo, puerto 5432, volumen con nombre, `healthcheck` con `pg_isready`) (R-18; `api` y `panel` se suman en T041 y T066)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: tipos base del Domain, contexto de persistencia con registro de escritura,
autenticación por rol, OpenAPI y fijaciones de prueba contra PostGIS

**⚠️ CRITICAL**: ninguna historia empieza antes de terminar esta fase

- [X] T005 [P] Crear el enum `Superficie` en `src/EJ-N1.11.Tramos.Domain/Tramos/Superficie.cs` con los valores de `data-model.md` → `Superficie`
- [X] T006 [P] Crear el registro `MotivoDeRechazo` en `src/EJ-N1.11.Tramos.Domain/Tramos/MotivoDeRechazo.cs` (`data-model.md` → `MotivoDeRechazo.Campo`, `MotivoDeRechazo.Mensaje`)
- [X] T007 [P] Escribir `CodigoDeRutaTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Domain.Tests/Tramos/CodigoDeRutaTests.cs`: `" rn9999 "` se crea como `RN9999`; `RX1234`, `RN999`, `RN99990`, `""` no se crean
- [X] T008 Crear el objeto valor `CodigoDeRuta` en `src/EJ-N1.11.Tramos.Domain/Tramos/CodigoDeRuta.cs` con un `TryCrear` que normaliza con `Trim()` + `ToUpperInvariant()` (R-16) y valida `data-model.md` → `CodigoDeRuta.Valor` usando `[0-9]`, no `\d` (R-05); dejar T007 en verde
- [X] T009 [P] Crear el puerto `IUsuarioActual` en `src/EJ-N1.11.Tramos.Application/Tramos/IUsuarioActual.cs` (`data-model.md` → puerto `IUsuarioActual.Identificador`)
- [X] T010 [P] Crear `TokenDeDesarrolloPedido` y `TokenDeDesarrolloRespuesta` en `src/EJ-N1.11.Tramos.Contracts/Tramos/TokensDeDesarrollo.cs` (`data-model.md` → `TokenDeDesarrolloPedido.usuario`, `TokenDeDesarrolloPedido.rol`, `TokenDeDesarrolloRespuesta.token`)
- [X] T011 Crear `TramosDbContext` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/TramosDbContext.cs` (declara la extensión `postgis` con `HasPostgresExtension`, R-17) y `RutaConfiguracion` con su tipo de persistencia en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Configuraciones/RutaConfiguracion.cs` (`data-model.md` → `rutas.codigo`, clave `pk_rutas`)
- [X] T012 Crear `RegistroDeEscrituraInterceptor` y la extensión `TieneRegistroDeEscritura()` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RegistroDeEscrituraInterceptor.cs`: propiedades sombra `data-model.md` → `tramos.fecha_alta` (de `TimeProvider.GetUtcNow()`) y `tramos.autor_alta` (de `IUsuarioActual.Identificador`) asignadas a las entradas `Added`; lanza excepción si el autor llega vacío (R-10, constitución VII)
- [X] T013 Crear `TramosDbContextFactory` (`IDesignTimeDbContextFactory`) en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/TramosDbContextFactory.cs` con una cadena de desarrollo para `dotnet-ef` (R-17)
- [X] T014 Crear `AddInfrastructure(string? cadena)` y un `AplicarMigracionesAsync(IServiceProvider)` en `src/EJ-N1.11.Tramos.Infrastructure/DependencyInjection.cs`: registra `TramosDbContext` con Npgsql y el interceptor, sin abrir conexión al registrar (la API debe arrancar sin cadena para que `SuperficieTests` siga en verde)
- [X] T015 Crear la autenticación en `src/EJ-N1.11.Tramos.WebAPI/Autenticacion/AutenticacionDeTramos.cs`: JWT Bearer HS256 con `Autenticacion:Emisor`, `Autenticacion:Audiencia`, `Autenticacion:ClaveDeFirma`, `MapInboundClaims = false`, claims `sub` y `role`; políticas `PuedeCargar` (rol `carga`) y `PuedeConsultar` (`carga` o `consulta`) (R-11)
- [X] T016 [P] Implementar `IUsuarioActual` como `UsuarioActualDesdeHttp` (claim `sub`) en `src/EJ-N1.11.Tramos.WebAPI/Autenticacion/UsuarioActualDesdeHttp.cs`
- [X] T017 Crear el punto `POST /desarrollo/tokens`, mapeado sólo en `Development`, en `src/EJ-N1.11.Tramos.WebAPI/Autenticacion/TokensDeDesarrolloEndpoints.cs`: firma con la clave de configuración; responde 400 `ValidationProblemDetails` si se incumple `data-model.md` → `TokenDeDesarrolloPedido.usuario` (vacío o de más de 200 caracteres) o `TokenDeDesarrolloPedido.rol` (contrato `EmitirTokenDeDesarrollo`)
- [X] T018 [P] Crear el transformador de documento con el esquema de seguridad `Bearer` en `src/EJ-N1.11.Tramos.WebAPI/OpenApi/EsquemaBearerTransformer.cs` (R-15, `components.securitySchemes.Bearer` del contrato)
- [X] T019 Componer `src/EJ-N1.11.Tramos.WebAPI/Program.cs`: `AddProblemDetails`, `AddInfrastructure(GetConnectionString("Tramos"))`, `TimeProvider.System`, `IUsuarioActual` con alcance de pedido, autenticación y políticas, `AddOpenApi` + `MapOpenApi`, Scalar sólo en `Development`, `UseAuthentication`/`UseAuthorization`, migraciones al arrancar sólo si `BaseDeDatos:AplicarMigraciones` es `true` (por defecto `false`; lo activa únicamente `compose.yaml`, R-17); mantener `/capas` sin cambios
- [X] T020 [P] Configurar `src/EJ-N1.11.Tramos.WebAPI/appsettings.json` (emisor y audiencia, sin clave) y `src/EJ-N1.11.Tramos.WebAPI/appsettings.Development.json` (`ConnectionStrings:Tramos` a `localhost`, clave de firma rotulada «sólo desarrollo»); ninguno de los dos define `BaseDeDatos:AplicarMigraciones` (R-11, R-17)
- [X] T021 [P] Crear la fijación `BaseDePruebas` (`[SetUpFixture]`, espacio de nombres `Tramos.Infrastructure.Tests.Persistencia`) en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/BaseDePruebas.cs`: lee `TRAMOS_PRUEBAS_DB` (si falta, `Assert.Fail` nombrando la variable), usa la base `<db>_infrastructure`, la borra, la crea y le aplica las migraciones; expone `CrearContexto(autor, reloj)`, `VaciarAsync()` (`TRUNCATE tramos, rutas`) y `AgregarRutasAsync(...)`; dobles a mano de `IUsuarioActual` y de `TimeProvider` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/Dobles.cs` (R-01, R-02)
- [X] T022 [P] Crear `FabricaDeLaApi` (`WebApplicationFactory<Program>`) en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/FabricaDeLaApi.cs`, espacio de nombres `Tramos.WebAPI.Tests.Tramos`, con un `[SetUpFixture]` en ese mismo espacio de nombres que en `[OneTimeSetUp]` toma la base `<db>_webapi` desde `TRAMOS_PRUEBAS_DB` (`Assert.Fail` si falta) y la borra, la crea y la migra; la fábrica usa la clave de firma de prueba y ofrece las ayudas `VaciarAsync`, `AgregarRutasAsync` y `LeerTramosAsync` (lee todas las columnas de `tramos` con Npgsql); y `Tokens` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tokens.cs` (firma con `JsonWebTokenHandler` tokens `Carga(sub)` y `Consulta(sub)`) (R-01, R-02, R-11)
- [X] T023 Correr `dotnet test EJ-N1.11-Esqueleto.slnx` sin `TRAMOS_PRUEBAS_DB` y comprobar que compila, que `CodigoDeRutaTests` y las pruebas de referencias del esqueleto (incluida `SuperficieTests`) quedan en verde

**Checkpoint**: base lista; las historias pueden empezar

---

## Phase 3: User Story 1 - Dar de alta un tramo válido (Priority: P1) 🎯 MVP

**Goal**: una persona de carga da de alta un tramo válido por la API; queda guardado normalizado,
con identificador, fecha y autor asignados por el servidor; consulta y no identificado no pueden.
La pantalla del alta se construye al final de US2.

**Independent Test**: `dotnet test --filter "Name~CA_1_"`: alta válida → 201 y fila con los mismos
datos, `ruta_codigo = RN9999`, fecha del reloj y autor del token; 403 y 401 sin filas.

### Tests for User Story 1 ⚠️

> Escribirlas primero y verlas fallar.

- [X] T024 [P] [US1] Escribir en `tests/EJ-N1.11.Tramos.Domain.Tests/Tramos/CodigoDeTramoTests.cs` `[Category("Unitaria")]` la prueba `CA_1_3_...`: `"  rn99990040 "` → `Valor` `RN99990040` y `Ruta` `RN9999`
- [X] T025 [P] [US1] Crear dobles escritos a mano de `IRepositorioDeTramos` (registra lo agregado, resultado de guardado configurable) en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeTramosFalso.cs` (R-20; no es una base en memoria)
- [X] T026 [US1] Escribir en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/DarDeAltaTramoTests.cs` `[Category("Unitaria")]` la prueba `CA_1_1_...`: pedido `RN99990040`, `Pavimentada`, 12.350, 18.900 → `Aceptado` con id no vacío, los mismos datos y ruta `RN9999`; el doble recibió un único tramo
- [X] T027 [P] [US1] Escribir `RegistroDeEscrituraTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/RegistroDeEscrituraTests.cs`: al guardar un tramo, `fecha_alta` es la del reloj de prueba y `autor_alta` la del usuario de prueba; con autor vacío se lanza excepción y no queda fila (constitución VII)
- [X] T028 [P] [US1] Escribir `AltaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/AltaTests.cs`, con la ruta `RN9999` cargada en el `[SetUp]`: `CA_1_1_...` (201, `Location` `/tramos/{id}`, cuerpo `TramoRespuesta`, fila con esos datos y `ruta_codigo = RN9999`); `CA_1_2_...` (pedido con `fechaAlta` y `autor` falsos → `autor_alta` = `sub` del token y `fecha_alta` entre el antes y el después del pedido); `CA_1_3_...` (`"  rn99990040 "` → fila `RN99990040`); `CA_1_4_...` (token de consulta → 403, sin filas); `CA_1_5_...` (sin token → 401, sin filas)

### Implementation for User Story 1

- [X] T029 [P] [US1] Crear el objeto valor `CodigoDeTramo` en `src/EJ-N1.11.Tramos.Domain/Tramos/CodigoDeTramo.cs` con la normalización de `data-model.md` → `CodigoDeTramo.Valor` y la derivación de `data-model.md` → `CodigoDeTramo.Ruta`; la regla de formato se agrega en T052 (US2)
- [X] T030 [US1] Crear la entidad `Tramo` y `Tramo.Crear(string, Superficie, decimal, decimal)` en `src/EJ-N1.11.Tramos.Domain/Tramos/Tramo.cs`, que devuelve un `Tramo` o la lista de `MotivoDeRechazo` (sin excepciones por reglas), con `data-model.md` → `Tramo.Id`, `Tramo.Codigo`, `Tramo.Ruta`, `Tramo.Superficie`, `Tramo.ProgresivaInicial`, `Tramo.ProgresivaFinal`; constructor utilizable por EF Core; las reglas de progresivas se agregan en T053 (US2)
- [X] T031 [P] [US1] Crear `PedidoDeAlta` y `ResultadoDeAlta` (`Aceptado` | `MalFormado` | `ReglasIncumplidas`) en `src/EJ-N1.11.Tramos.Application/Tramos/PedidoDeAlta.cs` y `src/EJ-N1.11.Tramos.Application/Tramos/ResultadoDeAlta.cs` (`data-model.md` → `PedidoDeAlta.Codigo`, `PedidoDeAlta.Superficie`, `PedidoDeAlta.ProgresivaInicial`, `PedidoDeAlta.ProgresivaFinal`)
- [X] T032 [P] [US1] Crear el puerto `IRepositorioDeTramos` con `AgregarAsync(Tramo)` → `Guardado` | `CodigoDuplicado` en `src/EJ-N1.11.Tramos.Application/Tramos/IRepositorioDeTramos.cs` (las demás operaciones se suman en T055 y T069)
- [X] T033 [US1] Crear `ValidadorDeFormaDelAlta` en `src/EJ-N1.11.Tramos.Application/Tramos/ValidadorDeFormaDelAlta.cs` que convierte un `PedidoDeAlta` completo en valores tipados; la superficie se compara ordinalmente contra `Enum.GetNames<Superficie>()`, nunca con `Enum.TryParse` (R-04, `data-model.md` → `PedidoDeAlta.Superficie`); los motivos de forma se agregan en T054 (US2)
- [X] T034 [US1] Crear el caso de uso `DarDeAltaTramo` en `src/EJ-N1.11.Tramos.Application/Tramos/DarDeAltaTramo.cs`: forma → `Tramo.Crear` → `AgregarAsync` → `Aceptado(tramo)`; dejar T024 y T026 en verde
- [X] T035 [US1] Crear `TramoConfiguracion` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Configuraciones/TramoConfiguracion.cs` y registrarla en `TramosDbContext`: tabla y columnas de `data-model.md` → `tramos.id`, `tramos.codigo`, `tramos.ruta_codigo`, `tramos.superficie`, `tramos.progresiva_inicial`, `tramos.progresiva_final` (con los nombres de restricción `pk_tramos`, `ux_tramos_codigo`, `fk_tramos_rutas`), índice `ix_tramos_ruta_progresiva`, conversión de los objetos valor y del enum a texto, y `TieneRegistroDeEscritura()`
- [X] T036 [US1] Crear `RepositorioDeTramos.AgregarAsync` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeTramos.cs` y registrarlo en `src/EJ-N1.11.Tramos.Infrastructure/DependencyInjection.cs`
- [X] T037 [US1] Generar la migración inicial con `dotnet tool run dotnet-ef migrations add Inicial --project src/EJ-N1.11.Tramos.Infrastructure --output-dir Persistencia/Migraciones` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Migraciones/` y revisar que crea la extensión `postgis`, `rutas`, `tramos`, `ux_tramos_codigo`, `fk_tramos_rutas` e `ix_tramos_ruta_progresiva`, sin sembrar rutas (R-08, R-17)
- [X] T038 [P] [US1] Crear `AltaDeTramoPedido` y `TramoRespuesta` en `src/EJ-N1.11.Tramos.Contracts/Tramos/AltaDeTramoPedido.cs` y `src/EJ-N1.11.Tramos.Contracts/Tramos/TramoRespuesta.cs` (`data-model.md` → `AltaDeTramoPedido.codigo`, `AltaDeTramoPedido.superficie`, `AltaDeTramoPedido.progresivaInicial`, `AltaDeTramoPedido.progresivaFinal`; `TramoRespuesta.id`, `TramoRespuesta.codigo`, `TramoRespuesta.superficie`, `TramoRespuesta.progresivaInicial`, `TramoRespuesta.progresivaFinal`); sin fecha, autor ni longitud
- [X] T039 [US1] Crear `POST /tramos` (política `PuedeCargar`) en `src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs` y el mapeo a mano `Tramo` → `TramoRespuesta` en `src/EJ-N1.11.Tramos.WebAPI/Tramos/MapeoDeTramos.cs` (R-23): `Aceptado` → `TypedResults.Created("/tramos/{id}", ...)`; declarar 201/401/403 para OpenAPI (operación `DarDeAltaTramo`); registrar el caso de uso y mapear los puntos en `src/EJ-N1.11.Tramos.WebAPI/Program.cs`
- [X] T040 [US1] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_1_|FullyQualifiedName~RegistroDeEscrituraTests"` con `TRAMOS_PRUEBAS_DB` contra el `db` de `compose.yaml` y dejar T027 y T028 en verde
- [X] T041 [P] [US1] Crear `src/EJ-N1.11.Tramos.WebAPI/Dockerfile` multietapa (`mcr.microsoft.com/dotnet/sdk` y `mcr.microsoft.com/dotnet/aspnet` con etiqueta fija de la línea 10.0 del SDK de `global.json`, a verificar) y sumar el servicio `api` a `compose.yaml` (espera `db` sana, puerto 8080, `ASPNETCORE_ENVIRONMENT=Development`, `ConnectionStrings__Tramos`, clave de desarrollo, `BaseDeDatos__AplicarMigraciones=true`, el único lugar que activa las migraciones al arrancar) (R-17, R-18)
- [X] T042 [P] [US1] Escribir `CatalogoDeSuperficiesTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/CatalogoDeSuperficiesTests.cs`: `CatalogoDeSuperficies.Valores` es igual a `Enum.GetNames<Superficie>()` (R-13)
- [X] T043 [US1] Crear `CatalogoDeSuperficies` en `src/EJ-N1.11.Tramos.Contracts/Tramos/CatalogoDeSuperficies.cs` (`data-model.md` → `CatalogoDeSuperficies.Valores`); dejar T042 en verde

**Checkpoint**: alta válida funcionando por la API y probada (CA-1.1 a CA-1.5); sin pantalla todavía

---

## Phase 4: User Story 2 - Rechazar un tramo inválido (Priority: P1)

**Goal**: todo alta inválida se rechaza en dos pasos (forma → 400, reglas → 422) con todos los
motivos de su paso, sin guardar nada, también ante altas simultáneas. Con el alta completa y
probada en la API, se construye la pantalla del alta.

**Independent Test**: `dotnet test --filter "Name~CA_2_"`: cada regla violada devuelve su código y
motivo, y la tabla `tramos` no gana filas.

### Tests for User Story 2 ⚠️

- [X] T044 [P] [US2] Agregar a `tests/EJ-N1.11.Tramos.Domain.Tests/Tramos/CodigoDeTramoTests.cs` la prueba `CA_2_2_...`: `RX12`, `RN9999004`, `RN99990O40` y un código con dígitos no ASCII → motivo `codigo` con el mensaje de formato esperado
- [X] T045 [P] [US2] Escribir `TramoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Domain.Tests/Tramos/TramoTests.cs`: `CA_2_4_...` (inicial negativa → motivo de negativas; inicial `0` se acepta), `CA_2_5_...` (final igual y final menor que la inicial → motivo), `CA_2_6_...` (`12.3501` → motivo de precisión; `12.3500` se acepta), `CA_2_7_...` (código inválido + negativa + final menor + cuatro decimales → todos los motivos juntos), `CA_2_13_...` (final `1000000.000` → motivo del máximo; `999999.999` se acepta)
- [X] T046 [P] [US2] Escribir `ValidadorDeFormaDelAltaTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/ValidadorDeFormaDelAltaTests.cs`: `CA_2_1_...` (código nulo, `""`, `"   "` → motivo `codigo` obligatorio), `CA_2_3_...` (superficie nula, `pavimentada`, `" Pavimentada"`, `Asfalto`, `"0"` → motivo `superficie` con las admitidas), progresivas nulas → sus motivos, y varios errores de forma → todos juntos
- [X] T047 [P] [US2] Crear el doble `RepositorioDeRutasFalso` en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeRutasFalso.cs` y extender `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeTramosFalso.cs` con códigos existentes configurables y registro de si fue consultado
- [X] T048 [US2] Agregar a `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/DarDeAltaTramoTests.cs`: `CA_2_7_...` (ruta inexistente + código repetido + progresivas → `ReglasIncumplidas` con todos; con código de formato inválido los repositorios no se consultan), `CA_2_12_...` (sin código + `Asfalto` + inicial negativa → `MalFormado` sólo con `codigo` y `superficie`, sin consultar repositorios ni agregar), y `CodigoDuplicado` al guardar → `ReglasIncumplidas` con el motivo de código existente (depende de T047)
- [X] T049 [P] [US2] Escribir `UnicidadDelCodigoTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/UnicidadDelCodigoTests.cs`: `CA_2_10_...` dos contextos agregan el mismo código → uno `Guardado`, otro `CodigoDuplicado`, una sola fila
- [X] T050 [P] [US2] Escribir `ClaveForaneaDeRutaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/ClaveForaneaDeRutaTests.cs`: insertar un tramo de ruta inexistente salteando el caso de uso falla por `fk_tramos_rutas`; `RepositorioDeRutas.ExisteAsync` devuelve `true`/`false` según la tabla (constitución V)
- [X] T051 [P] [US2] Escribir `RechazoDelAltaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/RechazoDelAltaTests.cs`: `CA_2_8_...` (`RN99990040` y `rn99990040` repetidos → 422 con `errors.codigo`; la fila existente no cambia), `CA_2_9_...` (`RN12340010` sin ruta → 422), `CA_2_10_...` (dos `POST` en paralelo con el mismo código → un 201 y un 422, una fila), `CA_2_11_...` (tras cada rechazo 400, 401, 403 y 422 no hay filas de ese código), `CA_2_12_...` (400 `application/problem+json` cuyo `errors` tiene exactamente `codigo` y `superficie`)

### Implementation for User Story 2

- [X] T052 [US2] Agregar a `src/EJ-N1.11.Tramos.Domain/Tramos/CodigoDeTramo.cs` la regla de formato de `data-model.md` → `CodigoDeTramo.Valor` con el motivo `codigo` de la tabla de motivos de `Tramo`; dejar T044 en verde
- [X] T053 [US2] Agregar a `Tramo.Crear` en `src/EJ-N1.11.Tramos.Domain/Tramos/Tramo.cs` las reglas de `data-model.md` → `Tramo.ProgresivaInicial` y `Tramo.ProgresivaFinal` (precisión por valor y no por `decimal.Scale`, R-06; máximo `999999.999`) y el motivo de formato de `Tramo.Codigo`, juntando todos los motivos; dejar T045 en verde
- [X] T054 [US2] Agregar a `src/EJ-N1.11.Tramos.Application/Tramos/ValidadorDeFormaDelAlta.cs` los motivos de forma de `data-model.md` → `PedidoDeAlta.Codigo`, `PedidoDeAlta.Superficie`, `PedidoDeAlta.ProgresivaInicial`, `PedidoDeAlta.ProgresivaFinal`, juntando todos; dejar T046 en verde
- [X] T055 [P] [US2] Crear el puerto `IRepositorioDeRutas.ExisteAsync(CodigoDeRuta)` en `src/EJ-N1.11.Tramos.Application/Tramos/IRepositorioDeRutas.cs` y sumar `ExisteCodigoAsync(CodigoDeTramo)` a `src/EJ-N1.11.Tramos.Application/Tramos/IRepositorioDeTramos.cs`
- [X] T056 [US2] Completar `src/EJ-N1.11.Tramos.Application/Tramos/DarDeAltaTramo.cs`: `MalFormado` corta sin evaluar reglas; si la forma está bien, junta los motivos de `Tramo.Crear`, la ruta inexistente y el código existente (estos dos sólo con formato válido) con los mensajes de la tabla de reglas de `data-model.md`; `CodigoDuplicado` al guardar → `ReglasIncumplidas`; dejar T048 en verde
- [X] T057 [US2] Crear `RepositorioDeRutas` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeRutas.cs` y registrarlo en `src/EJ-N1.11.Tramos.Infrastructure/DependencyInjection.cs`
- [X] T058 [US2] Completar `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeTramos.cs`: `ExisteCodigoAsync`; en `AgregarAsync`, traducir `DbUpdateException` con `PostgresException` `SqlState` `23505` y restricción `ux_tramos_codigo` a `CodigoDuplicado`, dejando el contexto sin la entrada fallida (R-07); dejar T049 y T050 en verde
- [X] T059 [US2] Completar `POST /tramos` en `src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs`: `MalFormado` → 400 y `ReglasIncumplidas` → 422, ambos `ValidationProblemDetails` con `errors` agrupados por `MotivoDeRechazo.Campo` y los títulos del contrato; declarar 400/422 para OpenAPI; el JSON mal formado sigue respondiendo 400 sin llegar al caso de uso (R-03, R-14)
- [X] T060 [US2] Crear el transformador de esquema que declara el `enum` de `superficie` desde `Enum.GetNames<Superficie>()` en `src/EJ-N1.11.Tramos.WebAPI/OpenApi/SuperficieEnumTransformer.cs` y registrarlo en `src/EJ-N1.11.Tramos.WebAPI/Program.cs` (R-13; `data-model.md` → `AltaDeTramoPedido.superficie`, `TramoRespuesta.superficie`)
- [X] T061 [US2] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_1_|Name~CA_2_|FullyQualifiedName~ClaveForaneaDeRutaTests"` y dejar T028 y T051 en verde (201, 400 y 422 probados en la API) antes de construir la pantalla del alta (constitución IV)

### Pantalla del alta (después de T061)

- [X] T062 [US2] Crear `SesionDelPanel` (token por circuito) en `src/EJ-N1.11.Tramos.Panel/Servicios/SesionDelPanel.cs` y `ClienteDeTramos.DarDeAltaAsync` en `src/EJ-N1.11.Tramos.Panel/Servicios/ClienteDeTramos.cs` (`HttpClient` con `Api:UrlBase`, `Authorization: Bearer` del token de la sesión), que devuelve el tramo creado, el `ValidationProblemDetails` de un 400 o 422, o el estado 401/403; registrarlos en `src/EJ-N1.11.Tramos.Panel/Program.cs` y `Api:UrlBase` en `src/EJ-N1.11.Tramos.Panel/appsettings.Development.json` (R-12)
- [X] T063 [US2] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/Ingresar.razor` donde la persona pega su token y queda en `SesionDelPanel`
- [X] T064 [US2] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/NuevoTramo.razor` (código, desplegable con `CatalogoDeSuperficies.Valores`, dos progresivas) que llama a `ClienteDeTramos.DarDeAltaAsync`, muestra el tramo creado, cada motivo de rechazo junto a su campo y «no identificado» / «sin permiso» (SC-005); sumar enlaces a Ingresar y Nuevo tramo en `src/EJ-N1.11.Tramos.Panel/Components/Layout/MainLayout.razor`; el panel no valida nada ni decide permisos
- [X] T065 [US2] Crear `src/EJ-N1.11.Tramos.Panel/Dockerfile` multietapa con las mismas imágenes que T041
- [ ] T066 [US2] Sumar el servicio `panel` a `compose.yaml` (puerto 8081, `Api__UrlBase=http://api:8080`) y comprobar `docker compose up -d --build` con un alta aceptada y una rechazada desde el panel

**Checkpoint**: US1 + US2 = alta completa (MVP), en la API y en el panel; CA-2.1 a CA-2.13 en verde

---

## Phase 5: User Story 3 - Consultar los tramos de la red (Priority: P2)

**Goal**: consultar un tramo por identificador y los tramos de una ruta por progresiva de origen,
mostrando sólo los cinco datos públicos, para carga y consulta.

**Independent Test**: `dotnet test --filter "Name~CA_3_"`: con tramos dados de alta, las
consultas devuelven exactamente esos datos, en orden, con 200/401/404 según corresponda.

### Tests for User Story 3 ⚠️

- [X] T067 [P] [US3] Escribir `ConsultarTramosTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/ConsultarTramosTests.cs`: por id existente devuelve el tramo y por id inexistente `null`; por ruta normaliza `" rn9999 "`; un código de ruta inválido devuelve lista vacía sin consultar el repositorio (R-16)
- [X] T068 [P] [US3] Escribir `ConsultaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/ConsultaTests.cs`, cargando los tramos con `POST /tramos` y token de carga: `CA_3_1_...` (200 con exactamente las cinco propiedades JSON de `TramoRespuesta` y `superficie` `Pavimentada`), `CA_3_2_...` (Guid nuevo → 404), `CA_3_3_...` (tres tramos de `RN9999` cargados en desorden → orden por `progresivaInicial`), `CA_3_4_...` (ruta existente sin tramos → `[]`), `CA_3_5_...` (tokens de consulta y de carga → 200 en los dos puntos), `CA_3_6_...` (sin token → 401 en los dos puntos)

### Implementation for User Story 3

- [X] T069 [US3] Sumar `ObtenerAsync(Guid)` y `ListarDeRutaAsync(CodigoDeRuta)` a `src/EJ-N1.11.Tramos.Application/Tramos/IRepositorioDeTramos.cs` y a `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeTramosFalso.cs`
- [X] T070 [US3] Crear `ConsultarTramos` (por id y por ruta) en `src/EJ-N1.11.Tramos.Application/Tramos/ConsultarTramos.cs` usando `CodigoDeRuta.TryCrear` (`data-model.md` → `CodigoDeRuta.Valor`); dejar T067 en verde
- [X] T071 [US3] Implementar `ObtenerAsync` y `ListarDeRutaAsync` (sin seguimiento, orden `progresiva_inicial` y luego `codigo`, R-16) en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeTramos.cs`
- [X] T072 [US3] Crear `GET /tramos/{id:guid}` y `GET /rutas/{codigoRuta}/tramos` (política `PuedeConsultar`) en `src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs`, reutilizando `MapeoDeTramos` (sólo `data-model.md` → `TramoRespuesta.id`, `TramoRespuesta.codigo`, `TramoRespuesta.superficie`, `TramoRespuesta.progresivaInicial`, `TramoRespuesta.progresivaFinal`); 404 `ProblemDetails`; declarar 200/401/404 para OpenAPI (operaciones `ConsultarTramo` y `ConsultarTramosDeRuta`); registrar el caso de uso
- [X] T073 [US3] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_3_|FullyQualifiedName~ConsultarTramosTests"` y dejar T068 en verde antes del panel
- [X] T074 [US3] Sumar `ObtenerAsync` y `ListarDeRutaAsync` a `src/EJ-N1.11.Tramos.Panel/Servicios/ClienteDeTramos.cs`
- [X] T075 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` (`/tramos/{id:guid}`) con los cinco datos, «no encontrado» para 404, y enlazarla desde el tramo creado en `NuevoTramo.razor`
- [X] T076 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/TramosDeRuta.razor` (`/rutas/{codigo?}`) con buscador de ruta y la lista en el orden que devuelve la API; sumar el enlace en `src/EJ-N1.11.Tramos.Panel/Components/Layout/MainLayout.razor`

**Checkpoint**: las tres historias funcionan y cada una se prueba por separado

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: contrato, trazabilidad y arranque desde cero

- [X] T077 [P] Escribir `ContratoOpenApiTests` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs`: con la API en `Development`, `/openapi/v1.json` tiene los cuatro puntos de `specs/001-alta-tramo/contracts/openapi.yaml` con sus respuestas (201/400/401/403/422, 200/401/404, 200/401, 200/400), el esquema `Bearer` y el `enum` de `superficie` (constitución IV)
- [X] T078 [P] Verificar la trazabilidad: cada criterio `CA-1.1` a `CA-3.6` tiene al menos un método `CA_x_y_...` en `tests/` y la tabla «Cobertura de criterios» de `specs/001-alta-tramo/plan.md` nombra los archivos reales (incluida la separación `AltaTests` / `RechazoDelAltaTests`)
- [X] T079 Correr la suite completa del paso 2 de `specs/001-alta-tramo/quickstart.md` (todo en verde, incluidas las referencias del esqueleto) y la comprobación negativa sin `TRAMOS_PRUEBAS_DB` (las de integración fallan nombrando la variable, las demás siguen en verde y `dotnet test` termina con error, FR-016)
- [ ] T080 Validar `specs/001-alta-tramo/quickstart.md` de punta a punta: `docker compose down -v && docker compose up -d --build`, escenarios 1 a 12 por API y pasos 1 a 5 del panel; corregir el quickstart si algo difiere

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: sin dependencias
- **Foundational (Phase 2)**: depende de Setup; BLOQUEA todas las historias
- **US1 (Phase 3)**: depende de Foundational
- **US2 (Phase 4)**: depende de US1 (extiende `CodigoDeTramo`, `Tramo.Crear`, `ValidadorDeFormaDelAlta`, `DarDeAltaTramo`, `RepositorioDeTramos` y `POST /tramos`); su pantalla del alta (T062–T066) espera a T061
- **US3 (Phase 5)**: depende de Foundational y de `Tramo`, `TramoRespuesta`, `MapeoDeTramos` y `POST /tramos` de US1 (las pruebas cargan tramos por la API); sus pruebas, Application, Infrastructure y API (T067–T073) NO dependen de US2 y pueden ir en paralelo con ella; sus pantallas (T074–T076) esperan a `ClienteDeTramos` y `NuevoTramo.razor` de US2 (T062, T064)
- **Polish (Phase 6)**: depende de las tres historias

### Within Each User Story

- Pruebas primero, en rojo → Domain → Application → Infrastructure → WebAPI → corrida de pruebas en verde → panel (constitución IV)
- `Program.cs`, `DependencyInjection.cs`, `TramosEndpoints.cs`, `RepositorioDeTramos.cs` y `compose.yaml` se tocan en varias tareas: esas tareas van en serie

### Dependencias puntuales

- T008 ← T007; T012 ← T011; T014 ← T011, T012; T019 ← T014–T018; T022 ← T015, T019
- T026 ← T025; T030 ← T029; T034 ← T030–T033; T035 ← T030; T037 ← T035; T039 ← T034, T036–T038
- T048 ← T047; T056 ← T052–T055; T058 ← T055; T059 ← T056; T062–T066 ← T061, T043
- T070 ← T069; T072 ← T070, T071; T074–T076 ← T073, T062, T064

---

## Parallel Example: User Story 1

```bash
# Pruebas de US1 juntas (archivos distintos):
Task: "T024 CA_1_3 en tests/EJ-N1.11.Tramos.Domain.Tests/Tramos/CodigoDeTramoTests.cs"
Task: "T025 dobles en tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeTramosFalso.cs"
Task: "T027 RegistroDeEscrituraTests en tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/"
Task: "T028 AltaTests en tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/AltaTests.cs"

# Tipos de Application y Contracts juntos:
Task: "T031 PedidoDeAlta y ResultadoDeAlta"
Task: "T032 IRepositorioDeTramos"
Task: "T038 AltaDeTramoPedido y TramoRespuesta"
```

## Parallel Example: User Story 2

```bash
Task: "T044 CA_2_2 en CodigoDeTramoTests.cs"
Task: "T045 TramoTests.cs (CA_2_4 a CA_2_7, CA_2_13)"
Task: "T046 ValidadorDeFormaDelAltaTests.cs (CA_2_1, CA_2_3)"
Task: "T049 UnicidadDelCodigoTests.cs (CA_2_10)"
Task: "T050 ClaveForaneaDeRutaTests.cs"
Task: "T051 RechazoDelAltaTests.cs (CA_2_8 a CA_2_12)"
```

## Parallel Example: User Story 3

```bash
Task: "T067 ConsultarTramosTests.cs"
Task: "T068 ConsultaTests.cs (CA_3_1 a CA_3_6)"
# Tras T074:
Task: "T075 Tramo.razor"
Task: "T076 TramosDeRuta.razor"
```

---

## Implementation Strategy

### MVP First (US1 + US2)

1. Phase 1 y Phase 2.
2. Phase 3 (US1): alta válida por la API.
3. Phase 4 (US2): la spec dice que las reglas «no pueden entregarse después»; ambas son P1 y el
   MVP es US1 + US2. La pantalla del alta cierra US2.
4. **STOP and VALIDATE**: `dotnet test --filter "Name~CA_1_|Name~CA_2_"` en verde y demostración
   de los escenarios 1 a 8 del quickstart y de los pasos 1 a 3 del panel.

### Incremental Delivery

1. Setup + Foundational → base lista.
2. US1 → alta válida probada en la API (demostrable por API, todavía sin reglas de rechazo ni
   pantalla).
3. US2 → reglas de rechazo y pantalla del alta: MVP entregable.
4. US3 → consulta.
5. Polish → contrato, trazabilidad, quickstart desde cero.

### Parallel Team Strategy

Tras US1: una persona toma US2 y otra US3 (comparten `RepositorioDeTramos.cs`,
`IRepositorioDeTramos.cs`, `TramosEndpoints.cs` y `ClienteDeTramos.cs`: coordinar esas tareas);
las pantallas de US3 esperan a la pantalla del alta de US2.

---

## Notes

- 24 criterios de aceptación, todos con prueba: U en Domain.Tests/Application.Tests, I en
  Infrastructure.Tests/WebAPI.Tests contra PostGIS real.
- Sin integración continua en esta funcionalidad (FR-016, R-22): una prueba roja bloquea porque
  `dotnet test` termina con error y el cambio no pasa la revisión de la definición de terminado.
- Desvío menor del plan: las pruebas de integración del alta se separan en `AltaTests` (US1) y
  `RechazoDelAltaTests` (US2) para que cada historia tenga su archivo; T078 actualiza la tabla.
- Hacer commit tras cada tarea o grupo lógico; detenerse en cada checkpoint para validar.

---

## Phase 7: Convergence

- [X] T081 CRITICAL: Quitar de `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` el enlace «Ver los tramos de la ruta» que deriva la ruta en el panel con `tramo.Codigo[..6]` (repite la regla de FR-004 / `CodigoDeTramo.Ruta`, que es del centro, y T075 no lo pide); la página muestra sólo los cinco datos y «no encontrado», y la consulta por ruta sigue disponible desde el menú (`TramosDeRuta.razor`) per Constitution III (contradicts)

---

## Phase 8: Consulta de un tramo por su código (cambio de intención, desde E2)

**Purpose**: FR-021 y CA-3.7 a CA-3.10. El pedido viene del alta de un bacheo (E2), donde la
persona de carga nombra el tramo por su código. Diseño en `research.md` → R-24: `GET
/tramos/codigo/{codigo}`, normalizado y validado con `CodigoDeTramo.TryCrear`; formato inválido o
código sin tramo → 404. Sólo API: sin pantalla nueva y sin migración nueva (usa
`ux_tramos_codigo`). Esta fase completa la cobertura de `CA-1.1` a `CA-3.10` que piden FR-013 y
SC-001; las tareas anteriores no cambian.

**Independent Test**: `dotnet test --filter "Name~CA_3_7|Name~CA_3_8|Name~CA_3_9|Name~CA_3_10"`:
con un tramo `RN99990020` dado de alta, la consulta por código devuelve sus cinco datos con el
código escrito de las dos formas, 404 para un código sin tramo y para uno inválido, 200 para
carga y consulta, 401 sin token.

### Tests for the change ⚠️

> Escribirlas primero y verlas fallar (no compilan hasta T085: también cuenta como rojo).

- [X] T082 [P] [US3] Agregar a `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/ConsultarTramosTests.cs` `[Category("Unitaria")]`: `CA_3_7_...` (con `RN99990020` en el doble, `ObtenerPorCodigoAsync("RN99990020")` y `ObtenerPorCodigoAsync("  rn99990020 ")` devuelven ese tramo, y el doble recibió `RN99990020`), `CA_3_8_...` (código `RN99990099` sin tramo → `null`; `RX12`, `RN9999002`, `""` y `null` → `null` sin consultar el repositorio)
- [X] T083 [P] [US3] Agregar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/ConsultaTests.cs` `[Category("Integracion")]`, cargando `RN99990020` (`Pavimentada`, 0 y 12.5) con `POST /tramos` y token de carga: `CA_3_7_...` (`GET /tramos/codigo/RN99990020` y con el código `"  rn99990020 "` escapado en la URL → 200 con exactamente las cinco propiedades JSON de `TramoRespuesta`, el mismo `id` que devolvió el alta y `codigo` `RN99990020`), `CA_3_8_...` (`RN99990099` → 404 `application/problem+json`; `RX12` y `RN9999002` → 404, ni 400 ni 422), `CA_3_9_...` (tokens de consulta y de carga → 200), `CA_3_10_...` (sin token → 401)
- [X] T084 [P] [US3] Agregar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs` el caso `/tramos/codigo/{codigo}`, `get`, `ConsultarTramoPorCodigo`, respuestas `200`, `401`, `404` (`specs/001-alta-tramo/contracts/openapi.yaml`, constitución IV)

### Implementation for the change

- [X] T085 [US3] Sumar `ObtenerPorCodigoAsync(CodigoDeTramo)` a `src/EJ-N1.11.Tramos.Application/Tramos/IRepositorioDeTramos.cs` y a `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeTramosFalso.cs` (el doble registra el código recibido y si fue consultado) (`data-model.md` → puerto `IRepositorioDeTramos`)
- [X] T086 [US3] Sumar `ObtenerPorCodigoAsync(string?)` a `src/EJ-N1.11.Tramos.Application/Tramos/ConsultarTramos.cs`: `CodigoDeTramo.TryCrear` (la normalización y el formato del alta, sin repetirlos); formato inválido → `null` sin consultar el repositorio; formato válido → `IRepositorioDeTramos.ObtenerPorCodigoAsync` (`data-model.md` → `ConsultarTramoPorCodigo`, R-24); dejar T082 en verde
- [X] T087 [US3] Implementar `ObtenerPorCodigoAsync` (sin seguimiento, por `codigo` normalizado, sobre `ux_tramos_codigo`; sin migración) en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeTramos.cs`
- [X] T088 [US3] Crear `GET /tramos/codigo/{codigo}` (política `PuedeConsultar`, operación `ConsultarTramoPorCodigo`) en `src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs`, reutilizando `MapeoDeTramos` (sólo `data-model.md` → `TramoRespuesta.id`, `TramoRespuesta.codigo`, `TramoRespuesta.superficie`, `TramoRespuesta.progresivaInicial`, `TramoRespuesta.progresivaFinal`); nulo → 404 `ProblemDetails` con el título «No existe un tramo con ese código.»; declarar 200/401/404 para OpenAPI; la API no valida el código (constitución III)
- [X] T089 [US3] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_3_|FullyQualifiedName~ConsultarTramosTests|FullyQualifiedName~ContratoOpenApiTests"` con `TRAMOS_PRUEBAS_DB` y dejar T082, T083 y T084 en verde; después, la suite completa del paso 2 de `specs/001-alta-tramo/quickstart.md` en verde (incluidas las referencias del esqueleto)

### Cierre del cambio

- [X] T090 [P] Verificar la trazabilidad de los criterios nuevos: `CA-3.7` a `CA-3.10` tienen al menos un método `CA_3_7_...` a `CA_3_10_...` en `tests/` y las filas de la tabla «Cobertura de criterios» de `specs/001-alta-tramo/plan.md` nombran los archivos reales
- [ ] T091 Validar los escenarios 13 a 15 de `specs/001-alta-tramo/quickstart.md` por API con `docker compose up -d --build`; corregir el quickstart si algo difiere

### Dependencias de la fase 8

- Depende de US3 (T067–T073: `ConsultarTramos`, `ConsultaTests`, `MapeoDeTramos`, `TramosEndpoints.cs`) y de T077 (`ContratoOpenApiTests`). No depende del panel ni de T066/T080.
- T082, T083 y T084 en paralelo y antes de T085–T088.
- T086 ← T085; T087 ← T085; T088 ← T086, T087; T089 ← T088; T090 ← T089; T091 ← T089.
- `IRepositorioDeTramos.cs`, `RepositorioDeTramos.cs` y `TramosEndpoints.cs` se tocan en serie.
