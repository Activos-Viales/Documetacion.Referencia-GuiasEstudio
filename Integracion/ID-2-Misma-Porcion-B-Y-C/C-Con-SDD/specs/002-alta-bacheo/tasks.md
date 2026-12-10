---

description: "Lista de tareas de la funcionalidad 002-alta-bacheo"
---

# Tasks: Alta de bacheo sobre un tramo

**Input**: Documentos de diseño en `specs/002-alta-bacheo/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/openapi.yaml](contracts/openapi.yaml),
[quickstart.md](quickstart.md)

**Tests**: PEDIDAS. La spec las exige (FR-020 a FR-023, SC-001) y quien pide la funcionalidad lo
repite: cada criterio de aceptación `CA-1.1` a `CA-5.6` tiene al menos una tarea de prueba, con la
clase ([U]/[I]) que fija la spec y la tabla «Cobertura de criterios» de [plan.md](plan.md). Las
pruebas se escriben ANTES de la implementación de su historia y deben fallar primero (una prueba
que no compila porque todavía falta el tipo cuenta como roja).

**Convenciones de las pruebas** (R-01, R-18, R-19; las mismas de la 001):

- Cada método que cubre un criterio empieza con su identificador: `CA_5_4_Dos_reparaciones_simultaneas_dejan_un_200_y_un_422`.
- Categoría NUnit `[Category("Unitaria")]` (sin base ni pantalla) o `[Category("Integracion")]`
  (contra PostGIS real de `TRAMOS_PRUEBAS_DB`). Nunca base en memoria, SQLite ni Testcontainers.
- Sin `TRAMOS_PRUEBAS_DB`, las pruebas de integración FALLAN (no se ignoran).
- Espacios de nombres: los de la capa, aunque el archivo esté en `Bacheos/` (`Tramos.Domain.Tests`,
  `Tramos.Application.Tests`, `Tramos.Application.Tests.Dobles`); las de integración van en los
  espacios que ya tienen la fijación: `Tramos.Infrastructure.Tests.Persistencia` y
  `Tramos.WebAPI.Tests.Integracion` (nunca uno que termine en `.Bacheos`).
- Las pruebas de WebAPI.Tests preparan sus datos en el `[SetUp]` como `ConsultaTests` de la 001:
  `FabricaDeLaApi.VaciarAsync()`, `FabricaDeLaApi.AgregarRutasAsync("RN9999")` y `POST /tramos`
  del tramo `RN99990020` (0,000 a 12,500 km) con `Tokens.Carga(...)`.
- Las pruebas de la 001 y las de referencias del esqueleto no se tocan, salvo los cambios de
  fijación y de contrato que nombran las tareas.

**Organization**: Tareas agrupadas por historia de usuario. Dentro de cada historia se respeta la
constitución IV: regla (Domain/Application con unitarias) → persistencia y API (con integración).
No hay pantalla en esta funcionalidad (FR-013, R-21).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: puede correr en paralelo (otro archivo, sin dependencias pendientes)
- **[Story]**: historia a la que pertenece (US1 a US5)
- Las citas `data-model.md` → `Entidad.campo` remiten a la definición canónica del campo y sus
  restricciones; no se repiten acá.

## Path Conventions

Proyectos existentes del esqueleto (no se agregan proyectos ni paquetes):
`src/EJ-N1.11.Tramos.{Domain,Application,Infrastructure,Contracts,WebAPI}/` y
`tests/EJ-N1.11.Tramos.{Domain,Application,Infrastructure,WebAPI}.Tests/`. Dentro de cada proyecto,
carpeta `Bacheos/` por agregado (Infrastructure usa `Persistencia/`). El panel no cambia.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: solución y línea base de pruebas

- [X] T001 Sumar a `ID-2C-Con-SDD.slnx` la carpeta `/specs/002-alta-bacheo/` con los archivos de esta spec, como la de la 001 (R-24); `EJ-N1.11-Esqueleto.slnx` no cambia
- [ ] T002 Tomar la línea base: `dotnet tool restore`, `docker compose up -d db`, exportar `TRAMOS_PRUEBAS_DB` como en el paso 2 de `specs/002-alta-bacheo/quickstart.md` y correr `dotnet test EJ-N1.11-Esqueleto.slnx`; todo en verde antes de tocar código (anotar cuántas pruebas corren, para comprobar en T078 que no se perdió ninguna de la 001)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: tipos compartidos por las cinco historias y el registro de escritura extendido a las
modificaciones, sin cambios de esquema

**⚠️ CRITICAL**: ninguna historia empieza antes de terminar esta fase

- [X] T003 [P] Crear el enum `EstadoDeBacheo` en `src/EJ-N1.11.Tramos.Domain/Bacheos/EstadoDeBacheo.cs` (espacio `Tramos.Domain`) con los valores de `data-model.md` → `EstadoDeBacheo`
- [X] T004 [P] Crear las constantes `CamposDelBacheo` en `src/EJ-N1.11.Tramos.Domain/Bacheos/CamposDelBacheo.cs` (`data-model.md` → `CamposDelBacheo.CodigoTramo`, `CamposDelBacheo.Progresiva`, `CamposDelBacheo.Area`, `CamposDelBacheo.Estado`) (R-14)
- [X] T005 [P] Pasar `Rechazo` de `private` a `internal` en `src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs` para reutilizarlo desde los puntos del bacheo, sin cambio de comportamiento (R-23)
- [X] T006 Extender `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RegistroDeEscrituraInterceptor.cs` (R-07): nueva marca `TieneRegistroDeModificacion()` junto a `TieneRegistroDeEscritura()`, que agrega las propiedades sombra `data-model.md` → `bacheos.fecha_modificacion` y `bacheos.autor_modificacion`; el interceptor llama a `ChangeTracker.DetectChanges()` antes de recorrer; en entradas `Added` asigna sólo el alta (la modificación queda nula); en entradas `Modified` de tipos con la marca asigna sólo la modificación (`TimeProvider.GetUtcNow()`, `IUsuarioActual.Identificador`) sin tocar el alta; una entrada `Modified` de un tipo con registro de escritura y sin la marca (hoy `Tramo`) lanza; sin autor, lanza como hoy
- [X] T007 Correr `dotnet test EJ-N1.11-Esqueleto.slnx` y confirmar que las pruebas de la 001 (en especial `RegistroDeEscrituraTests` y `UnicidadDelCodigoTests`) siguen en verde tras T003–T006

**Checkpoint**: base lista; las historias pueden empezar

---

## Phase 3: User Story 1 - Dar de alta un bacheo sobre un tramo existente (Priority: P1) 🎯 MVP

**Goal**: una persona de carga da de alta un bacheo válido sobre un tramo existente por la API;
queda guardado `Detectado`, en el tramo normalizado, con identificador, fecha y autor del alta del
servidor y sin modificación; consulta y no identificado no pueden. Crea la tabla `bacheos`.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_1_"`: alta válida →
201 con `Location` y fila con `tramo_codigo = RN99990020`, 4,250, 3,75, `Detectado`, autor del
token y modificación `NULL`; 403 y 401 sin filas.

### Tests for User Story 1 ⚠️

> Escribirlas primero y verlas fallar.

- [X] T008 [P] [US1] Escribir `BacheoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Domain.Tests/Bacheos/BacheoTests.cs`: `CA_1_1` (`Bacheo.Crear` sobre un `Tramo` `RN99990020` de 0,000 a 12,500 con 4,250 y 3,75 → `Creado`, `Id` distinto de `Guid.Empty`, tramo `RN99990020`, misma progresiva y área, `Detectado`), `CA_1_4` (todo bacheo creado está `Detectado`), `CA_1_5` (progresivas 0,000 y 12,500 se aceptan), y que `Crear` con área 3,755 lanza `ArgumentException` (R-03)
- [X] T009 [P] [US1] Crear el doble `RepositorioDeBacheosFalso` en `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeBacheosFalso.cs` (espacio `Tramos.Application.Tests.Dobles`, junto a los de la 001): `AgregarAsync` guarda en una lista y devuelve una `FichaDeBacheo` con fecha y autor fijos de prueba; expone los bacheos recibidos (R-19)
- [X] T010 [US1] Escribir `DarDeAltaBacheoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/DarDeAltaBacheoTests.cs` con `RepositorioDeTramosFalso` y `RepositorioDeBacheosFalso`: `CA_1_1` (`Aceptado` y el doble recibió el bacheo), `CA_1_3` (`"  rn99990020 "` → el doble de tramos recibe `RN99990020` y el bacheo queda en ese tramo), `CA_1_4` (el bacheo guardado está `Detectado`; el pedido no tiene estado) (depende de T009)
- [X] T011 [P] [US1] Sumar `LeerBacheosAsync()` a `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/FabricaDeLaApi.cs`: lee de `bacheos` todas las columnas de `data-model.md` → tabla `bacheos` (orden `progresiva`, `fecha_alta`) para afirmar sobre lo guardado (R-01); el `TRUNCATE` se cambia en T027
- [X] T012 [US1] Escribir `AltaDeBacheoTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/AltaDeBacheoTests.cs` (espacio `Tramos.WebAPI.Tests.Integracion`): `CA_1_1` (201, `Location: /bacheos/{id}`, fila con `RN99990020`, 4,250, 3,75, `Detectado`), `CA_1_2` (token `carga.demo`, cuerpo con `fechaAlta`, `autorAlta`, `fechaModificacion` y `autorModificacion` falsos → `autor_alta = carga.demo`, `fecha_alta` entre antes y después del pedido, `fecha_modificacion` y `autor_modificacion` `NULL`), `CA_1_3` (la fila guarda `RN99990020` para `"  rn99990020 "`), `CA_1_4` (cuerpo con `"estado":"Reparado"` → fila `Detectado`), `CA_1_5` (POST en 0 y en 12.5 → 201 los dos), `CA_1_6` (dos POST en 4.25 → 201 los dos y dos filas), `CA_1_7` (token de consulta → 403, `bacheos` sin filas), `CA_1_8` (sin token → 401, `bacheos` sin filas) (depende de T011)
- [X] T013 [P] [US1] Escribir `RegistroDeModificacionTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/RegistroDeModificacionTests.cs` (espacio `Tramos.Infrastructure.Tests.Persistencia`, con los dobles de `Dobles.cs`): `RepositorioDeBacheos.AgregarAsync` deja `fecha_alta` del `TimeProvider` fijo, `autor_alta` del `IUsuarioActual` doble y `fecha_modificacion`/`autor_modificacion` `NULL`; la `FichaDeBacheo` devuelta trae esos mismos valores (los casos de modificación se suman en T053)
- [X] T014 [P] [US1] Sumar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs` el caso de `POST /bacheos` según `specs/002-alta-bacheo/contracts/openapi.yaml`: `operationId` `DarDeAltaBacheo`, respuestas 201/400/401/403/422, 400 y 422 como `application/problem+json`, esquema `BacheoRespuesta` con exactamente las nueve propiedades y `estado` con `enum` `[Detectado, Reparado]` (R-11, R-20)

### Implementation for User Story 1

- [X] T015 [US1] Crear la entidad `Bacheo` y el registro `CreacionDeBacheo` (con `Creado`, como `CreacionDeTramo`) en `src/EJ-N1.11.Tramos.Domain/Bacheos/Bacheo.cs`: `data-model.md` → `Bacheo.Id` (Guid v7, R-06), `Bacheo.Tramo`, `Bacheo.Progresiva`, `Bacheo.Area`, `Bacheo.Estado` (`Detectado` al crear), la constante `Bacheo.AreaMaxima`, `AreaTienePrecisionAdmitida(decimal)` y `Crear(Tramo, decimal, decimal)` con la precondición de R-03 (lanza con más de dos decimales); constructor sin parámetros privado para EF; los motivos de las reglas se suman en T038; dejar T008 en verde
- [X] T016 [P] [US1] Crear `PedidoDeAltaDeBacheo` en `src/EJ-N1.11.Tramos.Application/Bacheos/PedidoDeAltaDeBacheo.cs` (`data-model.md` → `PedidoDeAltaDeBacheo.CodigoTramo`, `PedidoDeAltaDeBacheo.Progresiva`, `PedidoDeAltaDeBacheo.Area`)
- [X] T017 [P] [US1] Crear el modelo de lectura `FichaDeBacheo` en `src/EJ-N1.11.Tramos.Application/Bacheos/FichaDeBacheo.cs` (`data-model.md` → `FichaDeBacheo.Bacheo`, `FichaDeBacheo.FechaAlta`, `FichaDeBacheo.AutorAlta`, `FichaDeBacheo.FechaModificacion`, `FichaDeBacheo.AutorModificacion`) (R-08)
- [X] T018 [P] [US1] Crear `ResultadoDeAltaDeBacheo` (`Aceptado(FichaDeBacheo)`, `MalFormado(motivos)`, `ReglasIncumplidas(motivos)`, registros cerrados como `ResultadoDeAlta` de la 001) en `src/EJ-N1.11.Tramos.Application/Bacheos/ResultadosDeBacheo.cs`
- [X] T019 [US1] Crear el puerto `IRepositorioDeBacheos` con `AgregarAsync(Bacheo) → FichaDeBacheo` en `src/EJ-N1.11.Tramos.Application/Bacheos/IRepositorioDeBacheos.cs` (las demás operaciones se suman en T047 y T060)
- [X] T020 [US1] Crear `ValidadorDeFormaDeBacheo` con la validación del alta en `src/EJ-N1.11.Tramos.Application/Bacheos/ValidadorDeFormaDeBacheo.cs`: los tres datos obligatorios de la tabla «Forma» de `data-model.md` (`PedidoDeAltaDeBacheo.CodigoTramo` nulo, vacío o sólo espacios; `PedidoDeAltaDeBacheo.Progresiva` y `PedidoDeAltaDeBacheo.Area` nulos), todos los motivos juntos; los decimales del área se suman en T039
- [X] T021 [US1] Crear el caso de uso `DarDeAltaBacheo` en `src/EJ-N1.11.Tramos.Application/Bacheos/DarDeAltaBacheo.cs`: forma → `CodigoDeTramo.TryCrear` → `IRepositorioDeTramos.ObtenerPorCodigoAsync` → `Bacheo.Crear` → `IRepositorioDeBacheos.AgregarAsync` → `Aceptado(ficha)`; con motivos del Domain, `ReglasIncumplidas` sin guardar; la rama del tramo inexistente o del código inválido se completa en T040; dejar T010 en verde
- [X] T022 [P] [US1] Crear `AltaDeBacheoPedido` y `BacheoRespuesta` en `src/EJ-N1.11.Tramos.Contracts/Bacheos/AltaDeBacheoPedido.cs` y `src/EJ-N1.11.Tramos.Contracts/Bacheos/BacheoRespuesta.cs` (espacio `Tramos.Contracts`): `data-model.md` → `AltaDeBacheoPedido.codigoTramo`, `AltaDeBacheoPedido.progresiva`, `AltaDeBacheoPedido.area` (sin estado, fecha, autor ni id, R-16) y `BacheoRespuesta.id`, `BacheoRespuesta.codigoTramo`, `BacheoRespuesta.progresiva`, `BacheoRespuesta.area`, `BacheoRespuesta.estado`, `BacheoRespuesta.fechaAlta`, `BacheoRespuesta.autorAlta`, `BacheoRespuesta.fechaModificacion`, `BacheoRespuesta.autorModificacion` (los nulos se serializan como `null`, no se omiten, R-11)
- [X] T023 [US1] Crear `BacheoConfiguracion` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Configuraciones/BacheoConfiguracion.cs` y aplicarla en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/TramosDbContext.cs`: `data-model.md` → `bacheos.id` (`pk_bacheos`), `bacheos.tramo_codigo` (conversión de `CodigoDeTramo`; `fk_bacheos_tramos` → `tramos(codigo)` por clave principal `Codigo`, `ON DELETE RESTRICT`), `bacheos.progresiva`, `bacheos.area`, `bacheos.estado` (texto del enum), `bacheos.fecha_alta`, `bacheos.autor_alta`, `bacheos.fecha_modificacion`, `bacheos.autor_modificacion` vía `TieneRegistroDeEscritura().TieneRegistroDeModificacion()`; índice `ix_bacheos_tramo_progresiva`; sin `CHECK` (R-17)
- [X] T024 [US1] Cambiar en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Configuraciones/TramoConfiguracion.cs` el índice único del código por `HasAlternateKey(t => t.Codigo).HasName("ux_tramos_codigo")` (R-05; `data-model.md` → tabla `tramos`, `ux_tramos_codigo`)
- [X] T025 [US1] Generar la migración con `dotnet ef migrations add Bacheos --project src/EJ-N1.11.Tramos.Infrastructure --output-dir Persistencia/Migraciones` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/Migraciones/` (+ snapshot) y revisarla: crea `bacheos` con PK, FK, índice y columnas de modificación nulas; cambia `ux_tramos_codigo` con `DropIndex` + `AddUniqueConstraint` del mismo nombre (si `dotnet-ef` genera otro nombre, corregirlo y anotarlo en R-05); sin `CHECK`
- [X] T026 [US1] Crear `RepositorioDeBacheos` con `AgregarAsync` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeBacheos.cs` (arma la `FichaDeBacheo` con las propiedades sombra de la entrada tras `SaveChanges`, R-08) y registrarlo como `IRepositorioDeBacheos` en `src/EJ-N1.11.Tramos.Infrastructure/DependencyInjection.cs`
- [X] T027 [US1] Cambiar `VaciarAsync` a `TRUNCATE bacheos, tramos, rutas` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/BaseDePruebas.cs` y en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/FabricaDeLaApi.cs` (R-01; requiere T025)
- [X] T028 [P] [US1] Crear `MapeoDeBacheos` (`FichaDeBacheo → BacheoRespuesta`, estado como texto del enum) en `src/EJ-N1.11.Tramos.WebAPI/Bacheos/MapeoDeBacheos.cs` (R-23)
- [X] T029 [P] [US1] Crear `EstadoDeBacheoEnumTransformer` en `src/EJ-N1.11.Tramos.WebAPI/OpenApi/EstadoDeBacheoEnumTransformer.cs`, como `SuperficieEnumTransformer`: declara el `enum` de `BacheoRespuesta.estado` con los valores de `EstadoDeBacheo` del Domain (R-11)
- [X] T030 [US1] Crear `BacheosEndpoints.MapBacheos()` con `POST /bacheos` en `src/EJ-N1.11.Tramos.WebAPI/Bacheos/BacheosEndpoints.cs`: política `PuedeCargar`, `operationId` `DarDeAltaBacheo`, 201 con `Location: /bacheos/{id}` y `BacheoRespuesta`, 400 «El pedido está mal formado.» y 422 «El bacheo no cumple las reglas.» como `ValidationProblemDetails` por campo con el `Rechazo` de T005; respuestas 201/400/401/403/422 declaradas para OpenAPI (R-10, R-15, R-23)
- [X] T031 [US1] Registrar en `src/EJ-N1.11.Tramos.WebAPI/Program.cs` `DarDeAltaBacheo`, el transformador de T029 y `MapBacheos()`
- [X] T032 [US1] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_1_|FullyQualifiedName~RegistroDeModificacionTests|FullyQualifiedName~ContratoOpenApiTests"` y dejar T008, T010, T012, T013 y T014 en verde; correr la suite completa y confirmar que la 001 sigue en verde (en especial `UnicidadDelCodigoTests` tras T024)

**Checkpoint**: alta válida funcionando por la API y probada (CA-1.1 a CA-1.8)

---

## Phase 4: User Story 2 - Rechazar un bacheo inválido (Priority: P1)

**Goal**: toda alta inválida se rechaza en dos pasos (forma → 400, reglas → 422) con todos los
motivos de su paso y sin guardar nada.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_2_|FullyQualifiedName~ClaveForaneaDeTramoTests"`:
cada regla violada devuelve su código y motivo, y la tabla `bacheos` no gana filas.

### Tests for User Story 2 ⚠️

- [X] T033 [P] [US2] Sumar a `tests/EJ-N1.11.Tramos.Domain.Tests/Bacheos/BacheoTests.cs`: `CA_2_3` (12,501 y -0,001 → motivo `progresiva` con «0,000» y «12,500» en el mensaje), `CA_2_4` (4,2501 → motivo de precisión de la progresiva; 4,2500 se acepta), `CA_2_5` (área 0 y -1 → motivo `area`; 0,01 se acepta), `CA_2_6` (`Crear` con 3,755 lanza: la precisión del área no es motivo del Domain, R-03), `CA_2_7` (10000000,00 → motivo del máximo; 9999999,99 se acepta), `CA_2_8` (progresiva fuera + área negativa → los dos motivos)
- [X] T034 [P] [US2] Escribir `ValidadorDeFormaDeBacheoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/ValidadorDeFormaDeBacheoTests.cs`: `CA_2_1` (código nulo, `""` y `"   "`; progresiva nula; área nula; los tres a la vez → un motivo por campo, con los mensajes de la tabla «Forma» de `data-model.md`), `CA_2_6` (área 3,755 → mal formado `area` «admite hasta dos decimales»; 3,750 bien formado)
- [X] T035 [US2] Sumar a `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/DarDeAltaBacheoTests.cs`: `CA_2_2` (`RX12` → `ReglasIncumplidas` con `codigoTramo` «El tramo RX12 no existe.» sin consultar el repositorio de tramos; `RN99990099` sin tramo → mismo motivo), `CA_2_8` (tramo inexistente + área negativa → los dos motivos juntos), `CA_2_9` (sin área + progresiva fuera → `MalFormado` sólo con `area`; el repositorio de tramos no se consultó); en todos, el doble de bacheos no recibió nada
- [X] T036 [P] [US2] Escribir `ClaveForaneaDeTramoTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/ClaveForaneaDeTramoTests.cs`: insertar en `bacheos` por SQL (salteando el caso de uso) una fila con un `tramo_codigo` inexistente falla con `PostgresException` 23503 sobre `fk_bacheos_tramos` (constitución V)
- [X] T037 [P] [US2] Escribir `RechazoDelAltaDeBacheoTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/RechazoDelAltaDeBacheoTests.cs`: `CA_2_2` (`RN99990099` y `RX12` → 422 con `errors.codigoTramo` «no existe»), `CA_2_3` (12.501 → 422 con las progresivas del tramo guardado en el mensaje), `CA_2_8` (12.501 y área -1 → 422 con `progresiva` y `area` juntos), `CA_2_9` (sin área + progresiva 99 → 400 con `area` y sin `progresiva`), `CA_2_10` (tras un 400, un 401, un 403 y un 422, `LeerBacheosAsync` vacío; la afirmación sobre el inventario se suma en T044)

### Implementation for User Story 2

- [X] T038 [US2] Sumar a `src/EJ-N1.11.Tramos.Domain/Bacheos/Bacheo.cs` las reglas con motivos (ninguna lanza; todos los motivos juntos) de `data-model.md` → `Bacheo.Progresiva` (dentro del tramo; precisión con `valor % 0.001m`) y `Bacheo.Area` (`ValidarArea`: mayor que cero y hasta `Bacheo.AreaMaxima`), usadas por `Crear`; mensajes de la tabla «Motivos» con las progresivas en formato `0.000` y un `NumberFormatInfo` propio con coma decimal (R-14); dejar T033 en verde
- [X] T039 [US2] Sumar a `src/EJ-N1.11.Tramos.Application/Bacheos/ValidadorDeFormaDeBacheo.cs` el motivo de decimales del área con `Bacheo.AreaTienePrecisionAdmitida` (R-03), junto con los obligatorios; dejar T034 en verde
- [X] T040 [US2] Completar `src/EJ-N1.11.Tramos.Application/Bacheos/DarDeAltaBacheo.cs` (R-04): formato inválido → no consulta el repositorio; sin tramo → motivo `codigoTramo` «El tramo X no existe.» (X normalizado) más `Bacheo.ValidarArea`; dejar T035 en verde
- [X] T041 [US2] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_2_|FullyQualifiedName~ClaveForaneaDeTramoTests"` y dejar T033–T037 en verde; T012 sigue en verde

**Checkpoint**: US1 + US2 = alta completa (MVP); CA-1.1 a CA-2.10 en verde

---

## Phase 5: User Story 3 - Consultar un bacheo y el inventario de un tramo (Priority: P2)

**Goal**: consultar un bacheo por identificador y el inventario de un tramo por código, ordenado y
con los nueve datos, para carga y consulta.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_3_"`: con bacheos
cargados, las consultas devuelven exactamente esos datos, en orden, con 200/401/404.

### Tests for User Story 3 ⚠️

- [X] T042 [P] [US3] Escribir `ConsultarBacheosTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/ConsultarBacheosTests.cs`: `CA_3_5` (`RX12` → nulo sin consultar repositorios; `RN99990099` sin tramo → nulo; `"  rn99990020 "` → la lista del tramo `RN99990020`, vacía si no tiene bacheos); `ObtenerAsync` de un id inexistente → nulo
- [X] T043 [P] [US3] Escribir `ConsultaDeBacheosTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/ConsultaDeBacheosTests.cs`: `CA_3_1` (200 con exactamente las nueve propiedades de `BacheoRespuesta`; `fechaModificacion` y `autorModificacion` presentes y `null`), `CA_3_2` (guid inexistente → 404), `CA_3_3` (tres bacheos cargados en desorden, dos en la misma progresiva y uno pasado a `Reparado` con un `UPDATE` directo en la base para no depender de US5 → orden por progresiva y alta, cada uno con su estado), `CA_3_4` (tramo sin bacheos → 200 `[]`), `CA_3_5` (`RN99990099` y `RX12` → 404; `%20%20rn99990020%20` → 200), `CA_3_6` (token de consulta y de carga → 200 en los dos puntos), `CA_3_7` (sin token → 401 en los dos puntos)
- [X] T044 [US3] Sumar a `CA_2_10` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/RechazoDelAltaDeBacheoTests.cs` la afirmación de que `GET /tramos/codigo/RN99990020/bacheos` devuelve `[]` tras los rechazos (depende de T037)
- [X] T045 [P] [US3] Sumar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs` los casos de `GET /bacheos/{id}` (`ConsultarBacheo`) y `GET /tramos/codigo/{codigo}/bacheos` (`ConsultarBacheosDeTramo`, arreglo de `BacheoRespuesta`) con 200/401/404

### Implementation for User Story 3

- [X] T046 [US3] Sumar `ObtenerAsync(Guid) → FichaDeBacheo?` y `ListarDeTramoAsync(CodigoDeTramo) → IReadOnlyList<FichaDeBacheo>` al puerto `src/EJ-N1.11.Tramos.Application/Bacheos/IRepositorioDeBacheos.cs`, al doble `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeBacheosFalso.cs` (en memoria) y a `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeBacheos.cs` (sin seguimiento; la ficha con `EF.Property` de `data-model.md` → `bacheos.fecha_alta`, `bacheos.autor_alta`, `bacheos.fecha_modificacion`, `bacheos.autor_modificacion`; orden `progresiva`, `fecha_alta`, `id`, R-12)
- [X] T047 [US3] Crear `ConsultarBacheos` (`ObtenerAsync` y `ListarDeTramoAsync(string?)`) en `src/EJ-N1.11.Tramos.Application/Bacheos/ConsultarBacheos.cs`: `CodigoDeTramo.TryCrear` (inválido → nulo sin consultar), `IRepositorioDeTramos.ExisteCodigoAsync` (no existe → nulo), luego la lista (R-13); dejar T042 en verde
- [X] T048 [US3] Sumar `GET /bacheos/{id:guid}` (`ConsultarBacheo`) y `GET /tramos/codigo/{codigo}/bacheos` (`ConsultarBacheosDeTramo`) con política `PuedeConsultar`, `MapeoDeBacheos` y 404 `ProblemDetails` en `src/EJ-N1.11.Tramos.WebAPI/Bacheos/BacheosEndpoints.cs`; respuestas 200/401/404 declaradas; registrar `ConsultarBacheos` en `src/EJ-N1.11.Tramos.WebAPI/Program.cs` (R-10)
- [X] T049 [US3] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_3_|Name~CA_2_10|FullyQualifiedName~ConsultarBacheosTests|FullyQualifiedName~ContratoOpenApiTests"` y dejar T042–T045 en verde

**Checkpoint**: alta y consulta (US1–US3) funcionan y se prueban por separado

---

## Phase 6: User Story 4 - Corregir el área de un bacheo (Priority: P2)

**Goal**: corregir el área de un bacheo existente con las reglas del alta, con fecha y autor de la
última modificación del servidor, sin tocar nada más.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_4_|FullyQualifiedName~RegistroDeModificacionTests"`:
la corrección válida cambia sólo el área y llena la modificación; las inválidas no cambian la fila.
(CA-4.5 necesita un bacheo `Reparado` y se prueba en la Phase 7, T068–T069.)

### Tests for User Story 4 ⚠️

- [X] T050 [P] [US4] Sumar a `tests/EJ-N1.11.Tramos.Domain.Tests/Bacheos/BacheoTests.cs`: `CA_4_1` (`CorregirArea(4.10)` sobre 3,75 → sin motivos, área 4,10; id, tramo, progresiva y estado iguales), `CA_4_3` (0, -1 y 10000000 → motivos y área sin cambio; 3,755 lanza)
- [X] T051 [P] [US4] Sumar a `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/ValidadorDeFormaDeBacheoTests.cs`: `CA_4_3` (corrección con 3,755 → mal formado `area`), `CA_4_4` (corrección sin área → mal formado «El área es obligatoria.»)
- [X] T052 [P] [US4] Escribir `CorregirAreaDeBacheoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/CorregirAreaDeBacheoTests.cs`: `CA_4_1` (`Aceptado` con la ficha en 4,10), `CA_4_3` (0, -1, 10000000 → `ReglasIncumplidas` y el doble no guardó; 3,755 → `MalFormado` sin llegar al repositorio), id inexistente → `NoEncontrado`; con forma inválida e id inexistente gana `MalFormado` (R-02)
- [X] T053 [P] [US4] Sumar a `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/RegistroDeModificacionTests.cs`: `ModificarAsync` con `CorregirArea` y otro `IUsuarioActual` llena `fecha_modificacion` (del `TimeProvider`) y `autor_modificacion` sin cambiar `fecha_alta` ni `autor_alta`; un cambio con motivos devuelve `Rechazado` y la fila no cambia; guardar un `Tramo` modificado lanza (R-07)
- [X] T054 [P] [US4] Escribir `CorreccionDelAreaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/CorreccionDelAreaTests.cs`: `CA_4_1` (`PUT /bacheos/{id}/area` con 4.10 → 200; fila con 4,10 y lo demás igual), `CA_4_2` (token `carga.demo2` y cuerpo con `fechaModificacion` y `autorModificacion` falsos → `autor_modificacion = carga.demo2`, fecha entre antes y después, alta sin cambios), `CA_4_3` (0 y 10000000 → 422, 3.755 → 400; fila sin cambios), `CA_4_6` (guid inexistente → 404), `CA_4_7` (consulta → 403, sin token → 401; fila sin cambios)
- [X] T055 [P] [US4] Sumar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs` el caso de `PUT /bacheos/{id}/area` (`CorregirAreaDeBacheo`, cuerpo `CorreccionDeAreaPedido`, 200/400/401/403/404/422, 400 y 422 `application/problem+json`)

### Implementation for User Story 4

- [X] T056 [US4] Sumar `CorregirArea(decimal)` a `src/EJ-N1.11.Tramos.Domain/Bacheos/Bacheo.cs`: precondición de R-03, `ValidarArea`, cambia sólo `data-model.md` → `Bacheo.Area` y acepta en los dos estados (FR-008, FR-009); dejar T050 en verde
- [X] T057 [US4] Crear `PedidoDeCorreccionDeArea` en `src/EJ-N1.11.Tramos.Application/Bacheos/PedidoDeAltaDeBacheo.cs` (`data-model.md` → `PedidoDeCorreccionDeArea.Area`) y sumar su validación de forma (obligatoria y dos decimales) a `src/EJ-N1.11.Tramos.Application/Bacheos/ValidadorDeFormaDeBacheo.cs`; dejar T051 en verde
- [X] T058 [US4] Crear `ResultadoDeModificacionDeBacheo` (`Aceptado(FichaDeBacheo)`, `MalFormado`, `NoEncontrado`, `ReglasIncumplidas`) en `src/EJ-N1.11.Tramos.Application/Bacheos/ResultadosDeBacheo.cs`
- [X] T059 [US4] Sumar `ResultadoDeModificacion` (`NoEncontrado`, `Rechazado(motivos)`, `Modificado(FichaDeBacheo)`) y `ModificarAsync(Guid, Func<Bacheo, IReadOnlyList<MotivoDeRechazo>>)` a `src/EJ-N1.11.Tramos.Application/Bacheos/IRepositorioDeBacheos.cs`, y al doble `tests/EJ-N1.11.Tramos.Application.Tests/Tramos/Dobles/RepositorioDeBacheosFalso.cs` (aplica el cambio del Domain en memoria y guarda sólo sin motivos, R-19)
- [X] T060 [US4] Implementar `ModificarAsync` en `src/EJ-N1.11.Tramos.Infrastructure/Persistencia/RepositorioDeBacheos.cs` (R-09): transacción de EF, `SELECT id FROM bacheos WHERE id = @id FOR UPDATE`, lectura con seguimiento, aplica el cambio; sin motivos `SaveChanges` (el interceptor pone la modificación) y confirma; con motivos revierte; dejar T053 en verde (comprobar que el interceptor ve la entrada `Modified`, punto «a verificar» de R-07)
- [X] T061 [US4] Crear el caso de uso `CorregirAreaDeBacheo` en `src/EJ-N1.11.Tramos.Application/Bacheos/CorregirAreaDeBacheo.cs`: forma → `ModificarAsync(id, b => b.CorregirArea(area))` → traducción a `ResultadoDeModificacionDeBacheo`; dejar T052 en verde
- [X] T062 [P] [US4] Crear `CorreccionDeAreaPedido` en `src/EJ-N1.11.Tramos.Contracts/Bacheos/CorreccionDeAreaPedido.cs` (`data-model.md` → `CorreccionDeAreaPedido.area`; sin fecha ni autor, R-16)
- [X] T063 [US4] Sumar `PUT /bacheos/{id:guid}/area` (`CorregirAreaDeBacheo`, política `PuedeCargar`, 200 con `BacheoRespuesta`, 400/422 con `Rechazo`, 404 `ProblemDetails`; respuestas declaradas) en `src/EJ-N1.11.Tramos.WebAPI/Bacheos/BacheosEndpoints.cs` y registrar el caso de uso en `src/EJ-N1.11.Tramos.WebAPI/Program.cs`
- [X] T064 [US4] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_4_|FullyQualifiedName~RegistroDeModificacionTests|FullyQualifiedName~CorregirAreaDeBacheoTests|FullyQualifiedName~ContratoOpenApiTests"` y dejar T050–T055 en verde

**Checkpoint**: corrección del área funcionando y probada (CA-4.1 a CA-4.4, CA-4.6, CA-4.7)

---

## Phase 7: User Story 5 - Marcar un bacheo como reparado (Priority: P2)

**Goal**: marcar reparado un bacheo `Detectado` una sola vez, también ante pedidos simultáneos, con
fecha y autor de la última modificación del servidor. Cierra CA-4.5, que necesita un bacheo
`Reparado`.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_5_|Name~CA_4_5"`:
el primer marcado da 200 y `Reparado`; el segundo, 422; dos simultáneos dan un 200 y un 422.

### Tests for User Story 5 ⚠️

- [X] T065 [P] [US5] Sumar a `tests/EJ-N1.11.Tramos.Domain.Tests/Bacheos/BacheoTests.cs`: `CA_5_1` (`MarcarReparado` sobre `Detectado` → sin motivos, `Reparado`; lo demás igual), `CA_5_3` (segundo `MarcarReparado` → motivo `estado` «El bacheo ya está reparado.»; nada cambia), `CA_4_5` (bacheo `Reparado` → `CorregirArea` válido sin motivos y sigue `Reparado`)
- [X] T066 [P] [US5] Escribir `MarcarBacheoReparadoTests` `[Category("Unitaria")]` en `tests/EJ-N1.11.Tramos.Application.Tests/Bacheos/MarcarBacheoReparadoTests.cs`: `CA_5_1` (`Aceptado` con la ficha `Reparado`), `CA_5_3` (segundo → `ReglasIncumplidas` con `estado`; el doble no guardó), id inexistente → `NoEncontrado`
- [X] T067 [P] [US5] Escribir `ReparacionSimultaneaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.Infrastructure.Tests/Persistencia/ReparacionSimultaneaTests.cs`: `CA_5_4` (dos `TramosDbContext` distintos llaman a la vez a `ModificarAsync(id, b => b.MarcarReparado())` → exactamente un `Modificado` y un `Rechazado` con `estado`; la fila queda `Reparado` con un solo autor de modificación) (R-09)
- [X] T068 [P] [US5] Escribir `ReparacionTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/ReparacionTests.cs`: `CA_5_1` (`POST /bacheos/{id}/reparacion` → 200, fila `Reparado` y el inventario lo muestra `Reparado`), `CA_5_2` (token `carga.demo2` → modificación con `carga.demo2` y fecha del servidor; alta sin cambios; un cuerpo con una fecha de reparación se ignora), `CA_5_3` (segundo POST → 422; `fecha_modificacion` y `autor_modificacion` sin cambio), `CA_5_4` (dos POST en paralelo con dos tokens de carga → un 200 y un 422), `CA_5_5` (guid inexistente → 404), `CA_5_6` (consulta → 403; sin token → 401; fila sin cambios)
- [X] T069 [US5] Sumar `CA_4_5` a `tests/EJ-N1.11.Tramos.WebAPI.Tests/Bacheos/CorreccionDelAreaTests.cs`: sobre un bacheo marcado reparado por `POST /bacheos/{id}/reparacion`, `PUT .../area` con 5 → 200, área 5 y sigue `Reparado` (depende de T054)
- [X] T070 [P] [US5] Sumar a `tests/EJ-N1.11.Tramos.WebAPI.Tests/ContratoOpenApiTests.cs` el caso de `POST /bacheos/{id}/reparacion` (`MarcarBacheoReparado`, sin cuerpo, 200/401/403/404/422, 422 `application/problem+json`)

### Implementation for User Story 5

- [X] T071 [US5] Sumar `MarcarReparado()` a `src/EJ-N1.11.Tramos.Domain/Bacheos/Bacheo.cs`: `data-model.md` → `Bacheo.Estado` (sólo `Detectado → Reparado`; ya `Reparado` → motivo `estado` sin cambios) (FR-010); dejar T065 en verde
- [X] T072 [US5] Crear el caso de uso `MarcarBacheoReparado` en `src/EJ-N1.11.Tramos.Application/Bacheos/MarcarBacheoReparado.cs`: `ModificarAsync(id, b => b.MarcarReparado())` → `ResultadoDeModificacionDeBacheo` (sin paso de forma, R-02); dejar T066 en verde
- [X] T073 [US5] Sumar `POST /bacheos/{id:guid}/reparacion` (`MarcarBacheoReparado`, política `PuedeCargar`, no lee cuerpo, 200 con `BacheoRespuesta`, 422 con `Rechazo`, 404 `ProblemDetails`; respuestas declaradas) en `src/EJ-N1.11.Tramos.WebAPI/Bacheos/BacheosEndpoints.cs` y registrar el caso de uso en `src/EJ-N1.11.Tramos.WebAPI/Program.cs` (R-10, R-16)
- [X] T074 [US5] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_5_|Name~CA_4_5|FullyQualifiedName~MarcarBacheoReparadoTests|FullyQualifiedName~ContratoOpenApiTests"` y dejar T065–T070 en verde; repetir `Name~CA_5_4` varias veces para descartar que pase por azar

**Checkpoint**: las cinco historias funcionan; CA-1.1 a CA-5.6 cubiertos

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: trazabilidad, verificación de lo pendiente y arranque desde cero

- [X] T075 [P] Verificar la trazabilidad con el bucle del paso 2 de `specs/002-alta-bacheo/quickstart.md` (no debe imprimir nada) y que la tabla «Cobertura de criterios» de `specs/002-alta-bacheo/plan.md` nombre los archivos reales; corregir la tabla si algo difiere (por ejemplo, `CA-2.8` y `CA-4.3` también en integración, `CA-4.5` en Phase 7)
- [X] T076 [P] Anotar en `specs/002-alta-bacheo/research.md` el resultado de los tres puntos «a verificar al implementar» (R-05 nombre de `ux_tramos_codigo` en la migración, R-07 `DetectChanges` y entradas `Modified`, R-09 `FOR UPDATE` dentro de la transacción de EF)
- [X] T077 [P] Revisar las capas (constitución III): `src/EJ-N1.11.Tramos.Domain/Bacheos/` sólo usa `System.*`; Application no referencia Infrastructure; los DTO de `src/EJ-N1.11.Tramos.Contracts/Bacheos/` no tienen estado, fecha, autor ni id de entrada; la WebAPI no valida; sin `PackageReference` nuevos
- [X] T078 Correr la suite completa del paso 2 de `specs/002-alta-bacheo/quickstart.md` (todo en verde, con las pruebas de la 001 y las de referencias del esqueleto, al menos tantas como en T002) y la comprobación negativa sin `TRAMOS_PRUEBAS_DB` (las de integración fallan, `dotnet test` termina con error, FR-023)
- [ ] T079 Validar `specs/002-alta-bacheo/quickstart.md` de punta a punta: `docker compose down -v && docker compose up -d --build`, `\d bacheos`, escenarios 1 a 20, los pedidos simultáneos y la consulta directa a la base; corregir el quickstart si algo difiere
- [ ] T080 Confirmar que el panel de la 001 sigue andando sin cambios (paso 4 de `specs/002-alta-bacheo/quickstart.md`) y que `git diff` no toca `src/EJ-N1.11.Tramos.Panel/`, `compose.yaml` ni los `Dockerfile`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: sin dependencias
- **Foundational (Phase 2)**: depende de Setup; BLOQUEA todas las historias
- **US1 (Phase 3)**: depende de Foundational; crea la entidad, la tabla, el puerto y `POST /bacheos` que usan todas las demás
- **US2 (Phase 4)**: depende de US1 (extiende `Bacheo.Crear`, `ValidadorDeFormaDeBacheo`, `DarDeAltaBacheo`)
- **US3 (Phase 5)**: depende de US1 (las pruebas cargan bacheos por `POST /bacheos`); NO depende de US2 y puede ir en paralelo con ella, salvo T044, que espera a T037
- **US4 (Phase 6)**: depende de US1; sus pruebas de integración leen la fila con `LeerBacheosAsync`, no con la consulta, así que no dependen de US3
- **US5 (Phase 7)**: depende de US4 (`ModificarAsync`, `ResultadoDeModificacionDeBacheo`) y de US3 (CA-5.1 mira el inventario); cierra CA-4.5 de US4
- **Polish (Phase 8)**: depende de las cinco historias

### Within Each User Story

- Pruebas primero, en rojo → Domain → Application → Infrastructure → Contracts/WebAPI → corrida de pruebas en verde (constitución IV)
- `Bacheo.cs`, `BacheoTests.cs`, `ValidadorDeFormaDeBacheo.cs`, `IRepositorioDeBacheos.cs`, `RepositorioDeBacheosFalso.cs`, `RepositorioDeBacheos.cs`, `BacheosEndpoints.cs`, `Program.cs` y `ContratoOpenApiTests.cs` se tocan en varias historias: esas tareas van en serie entre fases

### Dependencias puntuales

- T007 ← T003–T006
- T010 ← T009; T012 ← T011; T015 ← T003, T004; T019 ← T017; T021 ← T015–T020; T023 ← T006, T015; T025 ← T023, T024; T026 ← T019, T025; T027 ← T025; T030 ← T005, T022, T028; T031 ← T021, T026, T029, T030; T032 ← T031, T027
- T038 ← T015; T039 ← T038; T040 ← T038; T041 ← T038–T040
- T044 ← T037; T046 ← T019, T026; T047 ← T046; T048 ← T047; T049 ← T048
- T056 ← T038; T057 ← T039; T059 ← T058; T060 ← T059, T006; T061 ← T056, T057, T059; T063 ← T061, T062; T064 ← T060, T063
- T069 ← T054; T071 ← T056; T072 ← T059, T071; T073 ← T072; T074 ← T060, T073
- T078 ← T075–T077; T079 ← T078

---

## Parallel Example: User Story 1

```bash
# Pruebas de US1 juntas (archivos distintos):
Task: "T008 BacheoTests.cs (CA_1_1, CA_1_4, CA_1_5)"
Task: "T009 RepositorioDeBacheosFalso.cs"
Task: "T011 LeerBacheosAsync en FabricaDeLaApi.cs"
Task: "T013 RegistroDeModificacionTests.cs (alta)"
Task: "T014 ContratoOpenApiTests.cs (POST /bacheos)"

# Tipos de Application y Contracts juntos (tras T015):
Task: "T016 PedidoDeAltaDeBacheo.cs"
Task: "T017 FichaDeBacheo.cs"
Task: "T018 ResultadosDeBacheo.cs"
Task: "T022 AltaDeBacheoPedido.cs y BacheoRespuesta.cs"

# WebAPI (tras T022):
Task: "T028 MapeoDeBacheos.cs"
Task: "T029 EstadoDeBacheoEnumTransformer.cs"
```

## Parallel Example: User Story 2

```bash
Task: "T033 BacheoTests.cs (CA_2_3 a CA_2_8)"
Task: "T034 ValidadorDeFormaDeBacheoTests.cs (CA_2_1, CA_2_6)"
Task: "T036 ClaveForaneaDeTramoTests.cs"
Task: "T037 RechazoDelAltaDeBacheoTests.cs (CA_2_2, CA_2_3, CA_2_8 a CA_2_10)"
```

## Parallel Example: User Story 3

```bash
Task: "T042 ConsultarBacheosTests.cs"
Task: "T043 ConsultaDeBacheosTests.cs (CA_3_1 a CA_3_7)"
Task: "T045 ContratoOpenApiTests.cs (dos GET)"
```

## Parallel Example: User Story 4

```bash
Task: "T050 BacheoTests.cs (CA_4_1, CA_4_3)"
Task: "T051 ValidadorDeFormaDeBacheoTests.cs (CA_4_3, CA_4_4)"
Task: "T052 CorregirAreaDeBacheoTests.cs"
Task: "T053 RegistroDeModificacionTests.cs (modificación)"
Task: "T054 CorreccionDelAreaTests.cs"
Task: "T055 ContratoOpenApiTests.cs (PUT)"
```

## Parallel Example: User Story 5

```bash
Task: "T065 BacheoTests.cs (CA_5_1, CA_5_3, CA_4_5)"
Task: "T066 MarcarBacheoReparadoTests.cs"
Task: "T067 ReparacionSimultaneaTests.cs (CA_5_4)"
Task: "T068 ReparacionTests.cs (CA_5_1 a CA_5_6)"
Task: "T070 ContratoOpenApiTests.cs (POST reparacion)"
```

---

## Implementation Strategy

### MVP First (US1 + US2)

1. Phase 1 y Phase 2
2. Phase 3 (US1): alta válida por la API, con la tabla `bacheos`
3. Phase 4 (US2): rechazos 400/422 con todos los motivos
4. **STOP and VALIDATE**: `--filter "Name~CA_1_|Name~CA_2_"` en verde y escenarios 1 y 3 a 9 del quickstart

El MVP son las dos historias P1 juntas: un alta que acepta lo inválido no es entregable.

### Incremental Delivery

1. Setup + Foundational → base lista
2. US1 + US2 → alta completa (MVP)
3. US3 → consulta e inventario
4. US4 → corrección del área
5. US5 → reparación (y CA-4.5)
6. Polish → trazabilidad, quickstart desde cero

Cada paso deja la suite completa (con la 001) en verde.

### Parallel Team Strategy

1. Todos: Setup + Foundational + US1
2. Después de US1: una persona en US2, otra en US3, otra en US4 (archivos compartidos en serie, ver arriba)
3. US5 cuando US3 y US4 estén en verde

---

## Notes

- [P] = otro archivo, sin dependencias pendientes
- Cada CA tiene al menos una prueba con su identificador en el nombre (FR-020); el paso 2 del quickstart lo comprueba
- Ver fallar las pruebas antes de implementar; una prueba roja bloquea (FR-023, R-22)
- Commit al terminar cada tarea o grupo lógico; parar en cada checkpoint para validar la historia
