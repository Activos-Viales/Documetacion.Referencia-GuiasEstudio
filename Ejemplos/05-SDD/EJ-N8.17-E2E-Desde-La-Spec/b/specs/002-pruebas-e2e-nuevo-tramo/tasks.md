---

description: "Lista de tareas de la funcionalidad 002-pruebas-e2e-nuevo-tramo"
---

# Tasks: Pruebas de punta a punta de la pantalla «Nuevo tramo»

**Input**: Documentos de diseño en `specs/002-pruebas-e2e-nuevo-tramo/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md),
[data-model.md](data-model.md), [contracts/pantallas.md](contracts/pantallas.md),
[contracts/entorno.md](contracts/entorno.md), [quickstart.md](quickstart.md)

**Tests**: PEDIDAS; son el entregable. La spec exige una prueba de punta a punta por criterio
`E2E-1.1` a `E2E-5.1` (FR-001, SC-001) y una demostración documentada para `E2E-6.1` y `E2E-6.2`
(FR-002). No hay implementación del sistema: `src/`, `compose.yaml`, `Directory.Packages.props` y
los proyectos de pruebas existentes NO se tocan (FR-009, E-16).

**Convenciones de los casos** (E-06, E-14, E-15):

- Cada método empieza por su criterio (`E2E_3_1_…`) y lleva en `[Description]` los criterios de la
  001 de los que sale (columna «Criterios 001» de la tabla de cobertura del plan).
- Cada clase de casos lleva `[Category("E2E")]`, hereda de `CasoDePuntaAPunta` y NO hereda de
  `PageTest`/`ContextTest`/`BrowserTest` (E-03). Sin `[Parallelizable]`.
- Cada método tiene tres bloques, `// Llegar`, `// Actuar`, `// Verificar`, separados por una
  línea en blanco. `GotoAsync` sólo a la raíz del panel; todo lo demás por el menú.
- El resultado se decide **sólo** por la pantalla (FR-003); las ausencias se verifican después de
  ver una presencia (E-09).
- Cada caso se ve en rojo una vez (por ejemplo, esperando otro código) antes de dejarlo en verde,
  para comprobar que la verificación lee la pantalla (plan, «Fases de entrega» 3). Si queda en rojo
  por un defecto del panel, se entrega así: no se marca pendiente, no se debilita y el panel no se
  corrige (FR-013).

**Organization**: tareas agrupadas por historia. US6 (P1) es por demostración y depende de que
exista al menos un caso; su mecanismo (estado del entorno) es fundacional. Cada historia de casos
vive en su propia clase, así que US1 a US5 pueden escribirse en paralelo una vez terminada la
Fase 2.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: puede correr en paralelo (otro archivo, sin dependencias pendientes)
- **[Story]**: historia a la que pertenece (US1 a US6)
- Las citas `data-model.md` → `Entidad.campo` remiten a la definición canónica del campo y sus
  restricciones; no se repiten acá.

## Path Conventions

Un solo proyecto nuevo: `tests/EJ-N1.11.Tramos.E2E/` (espacio de nombres `Tramos.E2E`), con
carpetas `Entorno/`, `Panel/` y `Casos/` (plan, «Project Structure»). En lo que sigue, `E2E/`
abrevia `tests/EJ-N1.11.Tramos.E2E/`.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: el proyecto de la batería en la solución, sin tocar nada más

- [X] T001 Crear `tests/EJ-N1.11.Tramos.E2E/EJ-N1.11.Tramos.E2E.csproj` con el mismo formato que `tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj` (`net10.0`, `RootNamespace` y `AssemblyName` `Tramos.E2E`, `ImplicitUsings`, `Nullable`, `IsPackable=false`, `IsTestProject=true`, `<Using Include="NUnit.Framework" />`), con `PackageReference` sin versión de `Microsoft.NET.Test.Sdk`, `NUnit`, `NUnit3TestAdapter` y `Microsoft.Playwright.NUnit`, y **sin** `ProjectReference` (E-01)
- [X] T002 Agregar `<Project Path="tests/EJ-N1.11.Tramos.E2E/EJ-N1.11.Tramos.E2E.csproj" />` en la carpeta `/tests/` de `EJ-N1.11-Esqueleto.slnx` (FR-010, E-15)
- [X] T003 Correr `dotnet restore EJ-N1.11-Esqueleto.slnx` y `dotnet build EJ-N1.11-Esqueleto.slnx`; verificar que `Microsoft.Playwright.NUnit` 1.62.0 acepta NUnit 4.3.2 sin NU1605 y que `Directory.Packages.props` no cambió (plan, Constitution Check II). Si hay conflicto, informarlo y detenerse: no subir versiones sin una corrida que lo pruebe

**Checkpoint**: la solución compila con el proyecto vacío; `git diff -- src compose.yaml Directory.Packages.props` está vacío

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: entorno de la corrida (ignorar/fallar/listo), preparación de datos y manejo del panel
en el vocabulario de la persona. Todo caso depende de esto.

**⚠️ CRITICAL**: ningún caso de US1 a US5 se escribe antes de terminar esta fase

### Entorno

- [X] T004 [P] Crear `E2E/Entorno/Configuracion.cs`: lee una sola vez `E2E__Panel`, `E2E__Navegador` y `E2E__Api` con `Environment.GetEnvironmentVariable` (sin `Microsoft.Extensions.Configuration`) según `data-model.md` → `Configuración de la corrida.Panel`, `Configuración de la corrida.Navegador` y `Configuración de la corrida.Api` (obligatoriedad, valor por defecto, URL no interpretable → error que nombra la variable, `/` final agregado) (E-04, contracts/entorno.md «Variables de entorno»)
- [X] T005 [P] Crear `E2E/Entorno/TokensDeDesarrollo.cs`: `POST {Api}desarrollo/tokens` con `{"usuario","rol"}` y lectura de `token` con `System.Text.Json` (sin `Tramos.Contracts`), con límite de espera configurable; construye las dos personas según `data-model.md` → `Persona simulada.Usuario`, `Persona simulada.Rol` y `Persona simulada.Token` (E-11, contracts/entorno.md «API: lo que se usa para preparar»)
- [X] T006 Crear `E2E/Entorno/EstadoDelEntorno.cs`: estados `Ignorar(motivo)`, `Fallar(motivo)` y `Listo(IBrowser, personas)` según `data-model.md` → `Estado del entorno` (tabla de estados y diagrama); comprobación perezosa, única por corrida y segura entre hilos, en el orden de E-05: (1) variables ausentes → Ignorar; URL inválida → Fallar; (2) API no responde en 5 s → Ignorar «La API no responde en …»; (2b) responde sin 200 → Fallar «¿no corre en Development?»; (3) `Playwright.CreateAsync()` + `Chromium.ConnectAsync(Navegador)` con 10 s → Fallar «El sistema está levantado pero el navegador no responde en …»; (4) una página que abre `Panel` → Ignorar «El panel no responde en … (visto desde el navegador)»; los mensajes literales son los de research.md E-05 y quickstart.md pasos 4 y 5 (depende de T004, T005)
- [X] T007 Crear `E2E/Entorno/CierreDeLaCorrida.cs`: `[SetUpFixture]` en el espacio de nombres `Tramos.E2E` cuyo `[OneTimeTearDown]` cierra el `IBrowser` y libera `IPlaywright` si `EstadoDelEntorno` llegó a crearlos; no hace ninguna comprobación ni `Assert.Ignore` en `[OneTimeSetUp]` (E-05, «Por qué no `[SetUpFixture]` con `Assert.Ignore`») (depende de T006)
- [X] T008 Crear `E2E/Entorno/CodigosDeLaCorrida.cs`: ruta constante `RN9999`; en el primer `Siguiente()` lee una vez `GET {Api}rutas/RN9999/tramos` con el token de consulta y reparte códigos `RN9999dddd` libres desde un punto al azar, con `lock`, según `data-model.md` → `Códigos de la corrida.Ruta`, `Códigos de la corrida.Ocupados` y `Códigos de la corrida.Entregados`; sin códigos libres → `Assert.Fail("No quedan códigos libres en RN9999: levantá el sistema desde cero (`docker compose down -v`)")` (E-13; desvío D-3 del plan) (depende de T005, T006)

### Manejo del panel

- [X] T009 [P] Crear `E2E/Panel/PrimerDibujo.cs`: dada una `IPage`, **antes** de `GotoAsync` se suscribe a `page.WebSocket`, y para el socket cuya URL contiene `/_blazor` a `FrameReceived`; devuelve una tarea que se completa con el primer marco cuyo contenido (texto o binario como UTF-8) contiene `JS.RenderBatch` (E-07, contracts/pantallas.md «Primer dibujo del circuito»)
- [X] T010 Crear `E2E/Panel/CasoDePuntaAPunta.cs`: clase base abstracta; `[SetUp]` aplica `EstadoDelEntorno` (`Assert.Ignore`/`Assert.Fail` con el motivo) y, si está `Listo`, abre un `IBrowserContext` y una `IPage` nuevos con `SetDefaultTimeout(20 000)` y `Assertions.SetDefaultExpectTimeout(20 000)` (E-12); expone `Pagina`, `Carga`, `Consulta` (personas) y `Codigos`; `[TearDown]`: si el resultado es fallido, `ScreenshotAsync(FullPage)` en `TestContext.CurrentContext.WorkDirectory/capturas/<prueba>.png` adjuntado con `TestContext.AddTestAttachment`, y después cierra el contexto (FR-011, E-06, E-14; `data-model.md` → `Caso de la batería.Resultado`) (depende de T006, T008)
- [X] T011 Crear `E2E/Panel/Persona.cs`: `AbrirElPanelAsync()` (registra `PrimerDibujo`, `GotoAsync(Panel)` única vez, espera el primer dibujo); `IngresarAsync(persona)` (menú `role=navigation` → enlace «Ingresar» → `GetByLabel("Token")` → botón «Ingresar» → espera `role=status` con «Ingresaste»); `IrANuevoTramoAsync()` e `IrATramosDeRutaAsync()` por enlace del menú; enlaces y botones con `GetByRole(…, new() { Name = …, Exact = true })` (E-06, E-08, contracts/pantallas.md «Menú» e «Ingresar») (depende de T009)
- [X] T012 [P] Crear `E2E/Panel/PantallaNuevoTramo.cs`: `CompletarAsync(codigo, superficie?, inicial, final)` por etiquetas «Código», «Superficie» (`null` = dejar `(elegir)`), «Progresiva inicial (km)» y «Progresiva final (km)», escribiendo los números con `CultureInfo.InvariantCulture`; `GuardarAsync()`; `Confirmacion` (`role=status` con `role=heading` «Tramo creado») y `LeerConfirmacionAsync()` que devuelve los `dd` de «Identificador», «Código», «Superficie», «Progresiva inicial» y «Progresiva final» con las progresivas como `decimal` (sin « km», cultura invariante; E-10); `MotivosDe(etiqueta)` = `GetByLabel(etiqueta).Locator("xpath=..").Locator(".validation-message")`; `MotivosDeProgresivas` = unión de los de las dos progresivas; `Aviso` = `role=alert` (E-08, contracts/pantallas.md «Nuevo tramo»)
- [X] T013 [P] Crear `E2E/Panel/PantallaTramosDeRuta.cs`: `BuscarAsync(ruta)` (etiqueta «Ruta», botón «Buscar»), espera la tabla **o** el texto «no tiene tramos cargados» **o** `role=alert` antes de leer (E-09); `FilasDeAsync(codigo)` devuelve las filas (`role=row`) con una celda de texto exacto igual al código, cada una con Código, Superficie y las dos progresivas como `decimal` (E-10, contracts/pantallas.md «Tramos de una ruta»)

### Verificaciones a registrar (plan, «Fases de entrega» 1)

- [ ] T014 Con el sistema y el navegador levantados según quickstart.md pasos 1 y 2, verificar E-02 (el servidor `playwright@1.62.0` de la imagen `v1.62.1-noble` encuentra Chromium y `ConnectAsync` 1.62.0 conecta) y E-07 (llega un marco de `/_blazor` con `JS.RenderBatch`) con un caso provisional en `E2E/Casos/AltaValidaTests.cs` que sólo abre el panel e ingresa; registrar el resultado en `specs/002-pruebas-e2e-nuevo-tramo/research.md` (E-02 y E-07, «A verificar»). Si E-07 no se cumple, cambiar `E2E/Panel/PrimerDibujo.cs` por la alternativa de E-07 (esperar «Ingresaste» tras un ingreso procesado) y anotarlo en `plan.md`; si E-02 no se cumple, informar sin cambiar versiones (depende de T010, T011)

**Checkpoint**: con el sistema arriba, el caso provisional abre el panel e ingresa; sin variables, queda ignorado con el motivo

---

## Phase 3: User Story 1 - El alta de un tramo válido se confirma y aparece en la ruta (Priority: P1) 🎯 MVP

**Goal**: probar el camino feliz de «Nuevo tramo» y su aparición en «Tramos de una ruta».

**Independent Test**: con `RN9999` cargada y la persona de carga, `dotnet test EJ-N1.11-Esqueleto.slnx --filter "FullyQualifiedName~AltaValidaTests"` ejecuta E2E-1.1 y E2E-1.2 y ambos pasan.

- [X] T015 [US1] En `E2E/Casos/AltaValidaTests.cs` (reemplazando el caso provisional de T014), escribir `E2E_1_1_Alta_valida_se_confirma_y_aparece_en_la_ruta` (`[Description("CA-1.1, SC-003, SC-002 de la 001")]`): Llegar con código libre `C` y persona de carga en «Nuevo tramo»; Actuar con `C`, `Pavimentada`, 12.350, 18.900, tomando la hora antes del primer campo; Verificar «Tramo creado», identificador no vacío, `C`, `Pavimentada`, 12.350 y 18.900 como `decimal`, menos de 60 s hasta ver la confirmación (SC-005, E-12), y en «Tramos de una ruta» → `RN9999` exactamente una fila `C` con los mismos datos (plan, tabla de cobertura)
- [X] T016 [US1] En `E2E/Casos/AltaValidaTests.cs`, escribir `E2E_1_2_Codigo_con_espacios_y_minusculas_se_normaliza` (`[Description("CA-1.3 de la 001")]`): escribir `"  " + C.ToLowerInvariant() + " "`, resto como E2E-1.1; verificar que la confirmación y la fila de la ruta muestran `C` en mayúsculas y sin espacios
- [ ] T017 [US1] Ver en rojo una vez cada caso de `E2E/Casos/AltaValidaTests.cs` (por ejemplo, esperando otro código), comprobar que el informe nombra el criterio, lo esperado y lo leído y que queda la captura en `capturas/` (FR-011), y dejarlos en verde

**Checkpoint**: MVP; la batería prueba el alta válida de punta a punta

---

## Phase 4: User Story 6 - Sin el sistema levantado, la batería queda ignorada (Priority: P1)

**Goal**: demostrar que el comando único sigue sirviendo sin el sistema y falla cuando debe.

**Independent Test**: quickstart.md pasos 3, 4 y 5; la salida registrada muestra los casos `E2E` ignorados con su motivo y `echo $?` → `0` con el sistema apagado, y ejecutados (fallo → código distinto de 0) con el sistema arriba.

- [ ] T018 [US6] Demostrar E2E-6.1 según quickstart.md paso 4 a) (sin variables) y b) (con variables, `api` y `panel` detenidos): cada caso `E2E` omitido con el motivo esperado, el resto en verde, `dotnet test` con salida 0 y la batería agregando menos de 30 s (SC-002, SC-003); registrar comandos y salidas en `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md` (FR-002)
- [ ] T019 [US6] Demostrar los casos a medias de quickstart.md paso 5 (panel apagado → omitidos «El panel no responde…»; navegador apagado → fallidos «El sistema está levantado pero el navegador no responde…» y `dotnet test` con error) y registrarlos en `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md`
- [ ] T020 [US6] Demostrar E2E-6.2 según quickstart.md paso 3: con el sistema arriba ningún caso `E2E` queda ignorado, y con una falla provocada a propósito (y luego revertida) `dotnet test` termina con error (FR-007); registrar en `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md`

**Checkpoint**: la batería se puede integrar sin romper el comando único del equipo

---

## Phase 5: User Story 2 - Un pedido con errores de forma muestra el motivo junto al campo (Priority: P2)

**Goal**: probar los rechazos de forma (400) con el motivo junto al campo y sin alta.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "FullyQualifiedName~ErroresDeFormaTests"` ejecuta E2E-2.1 a E2E-2.3 y pasan.

- [X] T021 [P] [US2] Crear `E2E/Casos/ErroresDeFormaTests.cs` con `E2E_2_1_Sin_superficie_muestra_el_motivo_junto_al_campo` (`[Description("CA-2.3, CA-2.11 de la 001")]`): código libre `C`, superficie sin elegir, 12.350, 18.900; verificar junto a «Superficie» un motivo que contiene «obligatoria», «Pavimentada» y «NoPavimentada»; después, sin «Tramo creado»; en la ruta `RN9999`, cero filas `C` (E-09, contracts/pantallas.md «Textos que verifican los casos»)
- [X] T022 [US2] En `E2E/Casos/ErroresDeFormaTests.cs`, escribir `E2E_2_2_Sin_codigo_muestra_el_motivo_junto_al_campo` (`[Description("CA-2.1, CA-2.11 de la 001")]`): código vacío, `Pavimentada`, 12.350, 18.900; verificar junto a «Código» un motivo con «obligatorio» y, después, sin «Tramo creado»
- [X] T023 [US2] En `E2E/Casos/ErroresDeFormaTests.cs`, escribir `E2E_2_3_Error_de_forma_no_evalua_las_reglas` (`[Description("CA-2.12 de la 001")]`): código libre `C`, superficie sin elegir, -1, 18.900; esperar el motivo junto a «Superficie» y recién después verificar **cero** motivos en `MotivosDeProgresivas` (E-09)
- [ ] T024 [US2] Ver en rojo una vez cada caso de `E2E/Casos/ErroresDeFormaTests.cs` y dejarlos en verde (o en rojo por defecto del panel, FR-013)

**Checkpoint**: US1 y US2 pasan por separado

---

## Phase 6: User Story 3 - Un pedido que viola varias reglas muestra todos los motivos juntos (Priority: P2)

**Goal**: probar que los motivos de varias reglas (422) aparecen juntos en el mismo resultado.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "FullyQualifiedName~VariasReglasTests"` ejecuta E2E-3.1 y E2E-3.2 y pasan.

- [X] T025 [P] [US3] Crear `E2E/Casos/VariasReglasTests.cs` con `E2E_3_1_Varias_reglas_muestran_todos_los_motivos` (`[Description("CA-2.4, CA-2.5, CA-2.6, CA-2.7, CA-2.11 de la 001")]`): código libre `C`, `Pavimentada`, -1, -2.0001; verificar en `MotivosDeProgresivas`, en el mismo resultado, motivos con «no pueden ser negativas», «debe ser mayor que la inicial» y «hasta tres decimales»; después, sin «Tramo creado» y cero filas `C` en la ruta `RN9999`
- [X] T026 [US3] En `E2E/Casos/VariasReglasTests.cs`, escribir `E2E_3_2_Formato_y_regla_se_muestran_a_la_vez` (`[Description("CA-2.2, CA-2.7 de la 001")]`): `RX12`, `Pavimentada`, -1, 5; verificar a la vez junto a «Código» un motivo con «RN, RH o RI, seguido de ocho dígitos» y en `MotivosDeProgresivas` uno con «no pueden ser negativas»
- [ ] T027 [US3] Ver en rojo una vez cada caso de `E2E/Casos/VariasReglasTests.cs` y dejarlos en verde (o en rojo por defecto del panel, FR-013)

**Checkpoint**: US1 a US3 pasan por separado

---

## Phase 7: User Story 4 - Un código que ya existe se rechaza y el tramo existente no cambia (Priority: P2)

**Goal**: probar el rechazo de un código repetido sin tocar el tramo original.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "FullyQualifiedName~CodigoExistenteTests"` ejecuta E2E-4.1 y E2E-4.2 y pasan, cada uno con su propio alta previa.

- [X] T028 [P] [US4] Crear `E2E/Casos/CodigoExistenteTests.cs` con un paso de Llegar compartido que da de alta **por el panel** un código libre `C` (`Pavimentada`, 12.350, 18.900) y espera «Tramo creado» (si no se confirma, el caso falla ahí con captura, no se ignora; FR-004, plan «Cobertura de criterios»), y vuelve a «Nuevo tramo» por el menú; escribir `E2E_4_1_Codigo_existente_se_rechaza_y_no_cambia_el_tramo` (`[Description("CA-2.8 de la 001")]`): `C`, `NoPavimentada`, 20, 25.5; verificar junto a «Código» un motivo con «Ya existe» y `C`; después, sin «Tramo creado»; en la ruta `RN9999`, **una** fila `C` con `Pavimentada`, 12.350 y 18.900
- [X] T029 [US4] En `E2E/Casos/CodigoExistenteTests.cs`, escribir `E2E_4_2_Codigo_existente_en_minusculas_se_rechaza_igual` (`[Description("CA-2.8 de la 001")]`): mismo Llegar con su propio `C`, código escrito `C.ToLowerInvariant()`, resto y verificaciones como E2E-4.1 (motivo con `C` normalizado)
- [ ] T030 [US4] Ver en rojo una vez cada caso de `E2E/Casos/CodigoExistenteTests.cs` y dejarlos en verde (o en rojo por defecto del panel, FR-013)

**Checkpoint**: US1 a US4 pasan por separado

---

## Phase 8: User Story 5 - Un usuario de consulta no puede dar de alta (Priority: P2)

**Goal**: probar que la persona de consulta ve «Sin permiso» y no da de alta.

**Independent Test**: `dotnet test EJ-N1.11-Esqueleto.slnx --filter "FullyQualifiedName~UsuarioDeConsultaTests"` ejecuta E2E-5.1 y pasa.

- [X] T031 [P] [US5] Crear `E2E/Casos/UsuarioDeConsultaTests.cs` con `E2E_5_1_Usuario_de_consulta_no_puede_dar_de_alta` (`[Description("CA-1.4, CA-2.11 de la 001")]`): ingresar con la persona `Consulta` (`data-model.md` → `Persona simulada.Rol`), código libre `C`, `Pavimentada`, 12.350, 18.900; verificar `role=alert` con «Sin permiso»; después, sin «Tramo creado»; en «Tramos de una ruta», consultada por la misma persona, cero filas `C`
- [ ] T032 [US5] Ver en rojo una vez el caso de `E2E/Casos/UsuarioDeConsultaTests.cs` y dejarlo en verde (o en rojo por defecto del panel, FR-013)

**Checkpoint**: los nueve criterios `E2E-1.1` a `E2E-5.1` tienen su prueba

---

## Phase 9: Polish & Cross-Cutting Concerns

**Purpose**: cobertura completa, repetibilidad, tiempos y alcance

- [X] T033 Revisar `E2E/Casos/*.cs`: nueve métodos, uno por criterio `E2E-1.1` a `E2E-5.1`, cada uno con prefijo de criterio, `[Description]` con criterios de la 001, bloques Llegar/Actuar/Verificar, un solo `GotoAsync` (vía `Persona.AbrirElPanelAsync`) y ninguna verificación que use la API o la base (FR-001, FR-003, SC-006)
- [ ] T034 Correr dos veces seguidas `dotnet test EJ-N1.11-Esqueleto.slnx --filter "TestCategory=E2E"` sobre el mismo sistema, sin `docker compose down -v`, según quickstart.md paso 3 «Repetición»: mismo resultado, códigos distintos, batería completa en menos de 5 min (SC-003, SC-004); registrar en `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md`
- [ ] T035 Correr el quickstart.md completo (pasos 1 a 6) y ajustar `specs/002-pruebas-e2e-nuevo-tramo/quickstart.md` si algún comando o salida esperada no coincide con lo observado
- [ ] T036 Verificar que `git status` sólo muestra `tests/EJ-N1.11.Tramos.E2E/`, `EJ-N1.11-Esqueleto.slnx` y archivos de `specs/002-pruebas-e2e-nuevo-tramo/` (FR-009, E-16); si algún caso quedó en rojo por un defecto del panel, anotarlo en `specs/002-pruebas-e2e-nuevo-tramo/demostraciones.md` con el criterio y lo que mostró la pantalla, para el cambio que lo corrija (FR-013)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Fase 1)**: sin dependencias. T001 → T002 → T003.
- **Foundational (Fase 2)**: depende de la Fase 1; BLOQUEA todas las historias. T014 necesita el sistema levantado.
- **US1 (Fase 3)**: depende de la Fase 2 (reemplaza el caso provisional de T014).
- **US6 (Fase 4)**: depende de que exista al menos un caso (US1); conviene repetir T018–T020 al final si se suman casos, pero el mecanismo no cambia.
- **US2 a US5 (Fases 5 a 8)**: dependen sólo de la Fase 2; cada una en su propio archivo, independientes entre sí y de US1.
- **Polish (Fase 9)**: depende de todas las historias.

### Within Phase 2

- T004, T005, T009 en paralelo → T006 → T007, T008 → T010 → T011 (T009) → T014.
- T012 y T013 sólo dependen de la Fase 1; se pueden escribir en paralelo con el entorno.

### User Story Dependencies

- **US1 (P1)**: tras la Fase 2. Sin dependencias de otras historias.
- **US6 (P1)**: tras US1 (necesita casos que ignorar o ejecutar).
- **US2, US3, US4, US5 (P2)**: tras la Fase 2. Independientes entre sí; cada caso prepara sus propios datos (FR-008).

### Within Each User Story

- Casos de la misma clase en orden (mismo archivo).
- La tarea «ver en rojo una vez» cierra cada historia.

### Parallel Opportunities

- Fase 2: T004, T005, T009, T012, T013.
- Tras la Fase 2: T015 (US1), T021 (US2), T025 (US3), T028 (US4), T031 (US5), cada uno en su archivo.
- Las verificaciones contra el sistema (T014, T017, T018–T020, T024, T027, T030, T032, T034) comparten el sistema levantado y la base: correrlas **en serie** (E-13, «Fuera de alcance»: dos corridas simultáneas podrían elegir el mismo código).

---

## Parallel Example: Fase 2 y casos

```bash
# Fase 2, piezas sin dependencias entre sí:
Task: "Crear E2E/Entorno/Configuracion.cs"
Task: "Crear E2E/Entorno/TokensDeDesarrollo.cs"
Task: "Crear E2E/Panel/PrimerDibujo.cs"
Task: "Crear E2E/Panel/PantallaNuevoTramo.cs"
Task: "Crear E2E/Panel/PantallaTramosDeRuta.cs"

# Tras la Fase 2, una clase de casos por historia:
Task: "Crear E2E/Casos/ErroresDeFormaTests.cs (US2)"
Task: "Crear E2E/Casos/VariasReglasTests.cs (US3)"
Task: "Crear E2E/Casos/CodigoExistenteTests.cs (US4)"
Task: "Crear E2E/Casos/UsuarioDeConsultaTests.cs (US5)"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Fase 1: Setup.
2. Fase 2: Foundational, incluidas las verificaciones E-02 y E-07 (T014).
3. Fase 3: US1 (E2E-1.1, E2E-1.2).
4. **STOP and VALIDATE**: US1 pasa con el sistema arriba; queda ignorado sin variables.
5. Fase 4: US6, para poder integrar la batería sin romper el comando único.

### Incremental Delivery

1. Setup + Foundational → la batería sabe ignorar, fallar o correr.
2. US1 + US6 → MVP integrable.
3. US2 → US3 → US4 → US5, cada una probada sola con su filtro.
4. Polish: cobertura, repetición (SC-004), tiempos (SC-003), alcance (FR-009).

### Parallel Team Strategy

1. El equipo completa Setup + Foundational.
2. Después: una persona por clase de casos (US1, US2, US3, US4, US5); las corridas contra el sistema compartido, de a una.

---

## Notes

- [P] = otro archivo, sin dependencias pendientes.
- Ningún caso cambia el panel ni la API: un defecto deja la prueba en rojo y va a otro cambio (FR-013).
- `RN9999` la carga quien levanta el sistema (quickstart.md paso 1; desvío D-1 del plan); si falta, E2E-1.1 falla mostrando «La ruta RN9999 no existe.».
- Sin commits en esta tarea (pedido de quien la encarga).
