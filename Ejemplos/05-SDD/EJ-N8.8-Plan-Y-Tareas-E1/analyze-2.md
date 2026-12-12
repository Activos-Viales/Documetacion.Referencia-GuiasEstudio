# Informe de análisis de especificación: `001-alta-tramo`

Analicé `spec.md`, `plan.md`, `tasks.md`, `data-model.md`, `research.md`, `quickstart.md`, `contracts/openapi.yaml` y la constitución, y los contrasté con el código del esqueleto. No modifiqué ningún archivo. Como no existe `.specify/extensions.yml`, no hubo hooks que ejecutar.

**Veredicto:** los artefactos son sólidos. Los 24 criterios de aceptación tienen al menos una prueba, y todos los campos con restricciones del modelo de datos están citados en alguna tarea. Hay **1 hallazgo CRITICAL**, de arreglo chico, que conviene resolver antes de `/speckit-implement`. Los 3 HIGH tocan el cumplimiento de la constitución.

## Hallazgos

| ID | Categoría | Severidad | Ubicación | Resumen | Recomendación |
|----|-----------|-----------|-----------|---------|---------------|
| CO1 | Constitución (IV) | CRITICAL | contracts/openapi.yaml:72-110; plan.md:258-259; tasks.md T072 (L196), T077 (L210) | Los dos `GET` usan la política `PuedeConsultar` (rol `carga` o `consulta`). Un token válido con otro rol, o sin rol, recibe **403**, pero el contrato sólo declara 200/401/404 y 200/401. La constitución IV exige que todo punto documente sus respuestas de error. Además, el plan afirma que el contrato documenta «400/401/403/404/422 de cada punto», y eso es falso para los `GET`. T077 pasaría igual porque compara contra el contrato incompleto. | Agregar `403: SinPermiso` a los dos `GET` en el contrato, en T072 y en T077, y una prueba en `ConsultaTests` con un token sin rol válido. La alternativa es que la spec (FR-020) diga qué recibe un usuario identificado sin rol reconocido. |
| CO2 | Constitución (V) | HIGH | data-model.md:143-149; plan.md:260; tasks.md T027 | La regla de base «fecha y autor obligatorios» (`NOT NULL`) figura cubierta por CA-1.2, pero CA-1.2 sólo prueba el camino feliz. T027 prueba que el interceptor lanza una excepción **antes** de llegar a la base, así que nada ejercita la restricción. El plan habla de «las dos reglas que viven en la base» y el modelo de datos lista tres. | Agregar a Infrastructure.Tests un INSERT directo con `fecha_alta`/`autor_alta` nulos que falle por `NOT NULL`, o leer `information_schema`. Unificar el conteo de reglas. |
| CO3 | Constitución (IX) | HIGH | quickstart.md:10-12, 34-40; plan.md:81; constitución:129-131 | Las pruebas y `dotnet-ef` corren con el SDK instalado a mano en el equipo, no en contenedor. Encima, `rollForward: latestPatch` admite parches distintos en cada equipo. Con eso se tensiona «sin dependencias instaladas a mano fuera de los contenedores», y el plan no lo justifica (Gobierno: «toda desviación se justifica por escrito»). | Justificarlo en el plan (que IX alcanza al sistema en ejecución y no al entorno de pruebas) o agregar un servicio de pruebas con la imagen del SDK en `compose.yaml`. |
| CO4 | Constitución (DoD) | HIGH | tasks.md Phase 6 (L206-213); constitución:155-166 | La condición 6 de terminado («la documentación y el registro de avance están al día») no tiene tarea, y en el repositorio no existe ningún registro de avance. La demostración ante un compañero por historia (condición 1) tampoco figura en los checkpoints. | Definir qué es el registro de avance (por ejemplo, las casillas de `tasks.md`) y agregar en cada checkpoint una tarea de «demostrar ante un compañero y actualizar el registro». |
| CO5 | Constitución (IV) | MEDIUM | tasks.md T077 (L210) contra T062-T066 y T074-T076 | La prueba de que los puntos aparecen en OpenAPI llega en Polish, después de construir las pantallas. T077 tampoco lleva `[Category]`, aunque la convención lo exige. | Partir T077: la parte de `POST /tramos` antes de T061 y la de los `GET` antes de T073. Asignarle `[Category("Unitaria")]`, porque no usa la base. |
| CV1 | Cobertura | MEDIUM | spec.md:202-203 (FR-007), :158-159 | FR-007 (la superposición no se controla) no tiene ninguna tarea ni prueba. R-16 se apoya en ese requisito para el desempate del orden. | Agregar `Superposicion_no_rechaza_el_alta` en `DarDeAltaTramoTests` o `RechazoDelAltaTests`. |
| CV2 | Cobertura | MEDIUM | tasks.md T017 (L80); contrato `/desarrollo/tokens` | `POST /desarrollo/tokens` valida usuario y rol dentro de la WebAPI y no tiene ninguna prueba de comportamiento (200, 400 con rol inválido, 400 con usuario de más de 200 caracteres). | Agregar una prueba en WebAPI.Tests, o dejar escrito en el plan que es un punto sólo de desarrollo y queda fuera de la regla III. |
| I1 | Inconsistencia | MEDIUM | plan.md:235-239; tasks.md L314-315, T078 | La tabla de cobertura del plan, que R-19 y FR-013 toman como fuente de trazabilidad, ubica CA-2.8 a CA-2.12 en `AltaTests`, pero las tareas los ponen en `RechazoDelAltaTests`. La corrección queda postergada a T078. | Corregir la tabla ahora, antes de implementar. |
| I2 | Inconsistencia | MEDIUM | research.md:216-217 (R-14); openapi.yaml:156-160; tasks.md T019 | R-14 dice que 401 y 403 responden `ProblemDetails`, pero `AddProblemDetails()` no escribe cuerpo en el desafío ni en la prohibición de JwtBearer, y el contrato los declara sin cuerpo. | Quedarse con una sola versión: sin cuerpo (corregir R-14) o con `UseStatusCodePages()` en T019 y el esquema en el contrato. |
| U1 | Subespecificación | MEDIUM | tasks.md T021 (L84), T022 (L85); quickstart.md:37 | `TRAMOS_PRUEBAS_DB` apunta a `Database=tramos_pruebas`, una base que nadie crea. No queda dicho a qué base de mantenimiento se conectan las fijaciones para hacer DROP y CREATE de `<db>_infrastructure` y `<db>_webapi`. Tampoco se ve cómo se manejan las conexiones que quedan abiertas de una corrida abortada. | Indicar en T021 y T022 que se conectan a `postgres` y usan `DROP DATABASE … WITH (FORCE)`. |
| U2 | Subespecificación | MEDIUM | spec.md:204-208 (FR-008); research.md:81-83 (R-03) | FR-008 pide un 400 «con todos los motivos de forma». Un error de tipo JSON (por ejemplo, `"progresivaInicial":"abc"` y además sin código) corta en el enlace de parámetros y devuelve un solo motivo, distinto de los demás. La spec no recoge esta excepción. | Agregar a la spec un caso borde: «un cuerpo que no es JSON válido o con tipos incorrectos se rechaza con 400 sin evaluar los demás motivos». |
| A1 | Ambigüedad | MEDIUM | spec.md:277-278 (SC-005), :204 | «Puede identificar qué corregir sin ayuda externa» y «de forma comprensible» no tienen un criterio que se pueda verificar. | Volverlo medible: cada motivo nombra su campo y el valor o formato esperado, y una prueba recorre la tabla de motivos del modelo de datos. |
| CV3 | Cobertura | LOW | spec.md CA-2.1 a CA-2.6 y CA-2.13 | Estos criterios son sólo [U] y fijan un código HTTP. El 400 o 422 se verifica por la API únicamente para algunos valores; por ejemplo, superficie ausente o `pavimentada` nunca pasan por la API. | Opcional: casos parametrizados en `RechazoDelAltaTests`. |
| CV4 | Cobertura | LOW | research.md:232-240 (R-16); data-model.md:103-104 | La consulta de una ruta inexistente devuelve `[]`. Eso lo decidió research, no está en la spec y no tiene prueba de integración. | Agregarlo a FR-012 y a `ConsultaTests`. |
| CV5 | Cobertura | LOW | spec.md:170-172; quickstart.md:105-112 | El caso borde dice que el 401 vale también desde el panel, pero el quickstart sólo demuestra el 403. | Agregar un paso: «Nuevo tramo» sin haber ingresado muestra «no identificado». |
| I3 | Inconsistencia | LOW | plan.md:62-63, :166-182 | El plan habla de «tres pantallas», pero hay cuatro (Ingresar, NuevoTramo, Tramo, TramosDeRuta). El árbol de archivos no lista `CodigoDeRutaTests`, `ConsultarTramosTests`, `RegistroDeEscrituraTests`, `UnicidadDelCodigoTests`, `ClaveForaneaDeRutaTests`, `ContratoOpenApiTests` ni `MapeoDeTramos.cs`. | Actualizar el plan. |
| I4 | Inconsistencia | LOW | data-model.md:102-104 contra plan.md:133 y T070 | El modelo de datos nombra `ConsultarTramo` y `ConsultarTramosDeRuta`; el plan y las tareas usan una sola clase, `ConsultarTramos`. | Unificar el nombre. |
| I5 | Inconsistencia | LOW | spec.md:198-201 (FR-006), CA-2.4 | La spec exige `>= 0` sólo para la progresiva inicial; el modelo de datos y el quickstart (escenario 7) también emiten el motivo de negativas para la final. | Alinear FR-006 con R-06. |
| I6 | Inconsistencia | LOW | spec.md CA-3.3, FR-012 | «Progresiva de origen» y «progresiva inicial» nombran el mismo concepto. | Usar un solo término. |
| I7 | Inconsistencia | LOW | tasks.md T021, T022, L235, L302-303 | T022 lleva [P] aunque depende de T015 y T019. Falta la dependencia T012 ← T009. `RepositorioDeTramosFalso.cs` se toca en T047 (US2) y T069 (US3), y no figura entre los archivos a coordinar. | Ajustar los marcadores y las dependencias. |
| U3 | Subespecificación | LOW | tasks.md T011, T029/T052, T056 | El tipo de persistencia de `rutas` no está definido. Tampoco cómo obtiene el caso de uso un `CodigoDeTramo` válido cuando `Tramo.Crear` falla por otras reglas, para poder consultar ruta y duplicado. | Nombrarlos en el modelo de datos (por ejemplo, `CodigoDeTramo.TryCrear`). |
| U4 | Subespecificación | LOW | spec.md:274-276 (SC-004); data-model.md:128-141 | Las progresivas coherentes se garantizan sólo en el Domain; la base no tiene `CHECK`. | Opcional: agregar `CHECK` en la migración, con su prueba. |
| A2 | Ambigüedad | LOW | spec.md:26, :199 | Hay referencias que no apuntan a nada: «Reemplaza la respuesta 10 de la primera vuelta» y «el decimal 9,3 del diccionario del caso». | Quitarlas o explicarlas. |
| D1 | Duplicación | LOW | spec.md FR-018 contra FR-002, FR-005 y FR-008; FR-013 contra SC-001 | FR-018 repite la asignación 400/422 que ya fijan FR-002, FR-005 y FR-008, y FR-013 casi coincide con SC-001. | Dejar FR-018 como resumen que remite a los demás, o consolidar. |

## Cobertura de requisitos

| Requisito | ¿Tiene tarea? | Tareas | Notas |
|-----------|---------------|--------|-------|
| FR-001 | Sí | T026, T028, T030, T034, T039 | |
| FR-002 | Sí | T024, T029, T044, T046, T052, T054 | |
| FR-003 | Sí | T035, T037, T051, T056, T058 | |
| FR-004 | Sí | T011, T035, T050, T051, T055-T057 | |
| FR-005 | Sí | T005, T033, T043, T046, T054, T060 | |
| FR-006 | Sí | T045, T053 | |
| FR-007 | **No** | — | CV1 |
| FR-008 | Sí | T046, T048, T051, T056, T059 | U2 |
| FR-009 | Sí | T049, T051, T058 | |
| FR-010 | Sí | T012, T027, T028 | CO2 |
| FR-011 | Sí | T068-T072 | |
| FR-012 | Sí | T068, T071, T072 | CV4 |
| FR-013 | Sí | todas las pruebas, T078 | I1 |
| FR-014 | Sí | T024, T044-T048 | |
| FR-015 | Sí | T027, T028, T049-T051, T068 | |
| FR-016 | Sí | T079 | |
| FR-017 | Sí | T015, T028, T039, T062-T064 | |
| FR-018 | Sí | T039, T051, T059 | |
| FR-019 | Sí | T038, T068, T072 | |
| FR-020 | Sí | T015, T068, T072 | CO1 |
| SC-001 | Sí | T078, T079 | |
| SC-002 | Sí (demostración) | T066, T080 | Métrica de usabilidad |
| SC-003 | Sí | T068 | |
| SC-004 | Sí | T049-T051, T053 | U4 |
| SC-005 | Sí | T059, T064, T080 | A1 |

Los 24 criterios de aceptación (CA-1.1 a CA-3.6) tienen al menos una tarea de prueba con el prefijo `CA_x_y_`.

## Cobertura de campos con restricciones (data-model.md)

| Campo | Ubicación canónica | Tareas | Notas |
|-------|--------------------|--------|-------|
| `CodigoDeRuta.Valor` | data-model.md:22 | T008, T070 | Coherente |
| `CodigoDeTramo.Valor` / `.Ruta` | data-model.md:31-36 | T029, T052 | Coherente |
| `Tramo.Id`, `.Codigo`, `.Ruta`, `.Superficie` | data-model.md:44-47 | T030, T053 | Coherente |
| `Tramo.ProgresivaInicial` / `.ProgresivaFinal` | data-model.md:48-49 | T030, T053 | Coherente (máximo 999999.999 y precisión calculada sobre el valor) |
| `MotivoDeRechazo.Campo` / `.Mensaje` | data-model.md:70 | T006 | |
| `PedidoDeAlta.*` (4 campos) | data-model.md:77-86 | T031, T033, T054 | Coherente |
| `IUsuarioActual.Identificador` | data-model.md:112 | T009 | |
| `rutas.codigo` | data-model.md:124 | T011 | |
| `tramos.id`, `codigo`, `ruta_codigo`, `superficie`, `progresiva_inicial`, `progresiva_final` | data-model.md:132-137 | T035 | Coherente |
| `tramos.fecha_alta` / `autor_alta` | data-model.md:138-139 | T012 | El `NOT NULL` no tiene prueba directa (CO2) |
| `AltaDeTramoPedido.*`, `TramoRespuesta.*` | data-model.md:163-164 | T038, T060, T072 | Coherente |
| `CatalogoDeSuperficies.Valores` | data-model.md:165 | T043 | |
| `TokenDeDesarrolloPedido.usuario` / `.rol`, `TokenDeDesarrolloRespuesta.token` | data-model.md:166-167 | T010, T017 | Coherente (obligatorio, como máximo 200 caracteres, `carga`/`consulta`) |

No encontré citas sin resolver ni tareas que contradigan una restricción del modelo de datos.

## Constitución

- **IV (CRITICAL, CO1):** los `GET` tienen una respuesta 403 alcanzable que no está documentada.
- **V, IX y DoD (HIGH, CO2 a CO4):** no son violaciones claras, pero el plan no justifica estos desvíos, como exige la sección de Gobierno.
- Los demás principios (I, II, III, VI, VII, VIII) se cumplen. Las pruebas de referencias del esqueleto (`Referencias*Tests`, `SuperficieTests`) quedan protegidas por las fijaciones en espacios de nombres hijos.

**Tareas sin requisito asociado:** ninguna. T001-T004, T013 y T041 son de infraestructura y están justificadas por la constitución IX y por R-17/R-18.

## Métricas

| Métrica | Valor |
|---------|-------|
| Requisitos totales | 25 (20 FR y 5 SC) |
| Tareas totales | 80 |
| Cobertura | 96 % (24 de 25; falta FR-007) |
| Ambigüedades | 2 |
| Duplicaciones | 1 |
| Hallazgos CRITICAL | 1 |
| HIGH / MEDIUM / LOW | 3 / 9 / 11 |

## Próximos pasos

1. **Antes de `/speckit-implement`**, resolver CO1: agregar el 403 de los `GET` al contrato, a T072, a T077 y a `ConsultaTests`, y corregir la frase de la verificación posterior al diseño en el plan. La otra opción es fijar el comportamiento en FR-020 con `/speckit-specify`.
2. Para los HIGH:
   - CO2: agregar una tarea de integración para el `NOT NULL`.
   - CO3: justificar el uso del SDK local en la tabla de la constitución del plan, con `/speckit-plan`.
   - CO4: definir el registro de avance y sumar la demostración en cada checkpoint, editando `tasks.md`.
3. Para los MEDIUM: CV1 (una prueba de superposición), I1 (corregir ya la tabla de cobertura), U1 (base de mantenimiento de las fijaciones), I2 (elegir entre R-14 y el contrato), U2 y A1 (precisar la spec). Los LOW pueden resolverse al implementar.

¿Querés que proponga ediciones concretas para los 7 hallazgos principales (CO1 a CO5, CV1 e I1)? No aplico nada sin tu aprobación explícita. Como no podés contestar en vivo, podés pedirlo en el próximo mensaje.