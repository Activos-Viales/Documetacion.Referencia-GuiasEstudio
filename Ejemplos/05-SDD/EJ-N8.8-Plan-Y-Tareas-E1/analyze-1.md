# Informe de análisis de la especificación: `001-alta-tramo`

Lo más importante: hay **1 hallazgo crítico** (CI en GitHub Actions frente al principio I de la constitución) y **3 altos** que conviene resolver antes de `/speckit-implement`. Todos los requisitos tienen al menos una tarea. No modifiqué ningún archivo. No existe `.specify/extensions.yml`, así que no había hooks que ejecutar.

## Hallazgos

| ID | Categoría | Severidad | Ubicación | Resumen | Recomendación |
|----|-----------|-----------|-----------|---------|---------------|
| C1 | Constitución (I) | **CRÍTICO** | constitution.md:L28-34; plan.md:L90; research.md:L293; tasks.md T079 | El principio I prohíbe todo componente privativo, «ni siquiera como dependencia… de desarrollo», y nombra explícitamente los «servicios». GitHub Actions es un servicio privativo. El chequeo del principio I en el plan (L73) declara licencias de paquetes e imágenes pero no la de la CI. El propio `Directory.Packages.props` la anota como «SIN VERIFICAR». | Hay tres salidas. (a) Justificar por escrito en el plan por qué la CI no es «servicio del que depende el sistema». (b) Cambiar a una CI de código abierto (Forgejo/Gitea Actions, Woodpecker) o a un runner propio. (c) Enmendar la constitución por separado. No se resuelve dentro de este análisis. |
| C2 | Constitución (IV) / Inconsistencia | ALTO | constitution.md:L73-76; spec.md:L72; tasks.md T044–T048 frente a T064/T066 | La pantalla `NuevoTramo.razor` del caso de uso «alta» se construye en US1. En ese momento el alta todavía no responde 400/422: eso recién se expone y se prueba en T064 y T066. El principio IV dice «no se construye una pantalla para un caso de uso que no esté expuesto y probado». La spec, por su parte, dice que las reglas «no pueden entregarse después». | Mover T044–T048 después de T066 (panel del alta al final de US2), o justificar en el plan que el principio IV se aplica por historia. |
| I1 | Inconsistencia | ALTO | tasks.md T021, T023, T081; tests/…Infrastructure.Tests/ReferenciasDeInfrastructureTests.cs:L1 | `BaseDePruebas` es un `[SetUpFixture]` que hace `Assert.Fail` sin `TRAMOS_PRUEBAS_DB`. Si queda en el espacio de nombres raíz `Tramos.Infrastructure.Tests`, también hace fallar `ReferenciasDeInfrastructureTests`. Eso contradice T023 («referencias del esqueleto en verde sin la variable») y el principio III (estas pruebas «NO se debilitan»). | En T021, ubicar la fijación en un espacio de nombres hijo (por ejemplo, `Tramos.Infrastructure.Tests.Persistencia`) junto a las pruebas de integración. Hacer lo mismo con `FabricaDeLaApi` (T022). |
| I2 | Inconsistencia | ALTO | tasks.md T014, T019, T020, T023; tests/…WebAPI.Tests/SuperficieTests.cs | `WebApplicationFactory` corre por defecto en el entorno `Development`. Así, `SuperficieTests` carga `appsettings.Development.json`, que trae `ConnectionStrings:Tramos=localhost` y `AplicarMigraciones: true` (T020), e intenta migrar la base al arrancar. Sin base, falla. Con la base de compose levantada, migra la base de desarrollo durante las pruebas. T014 y T023 esperan que arranque sin base. | En T019/T020, sacar `AplicarMigraciones: true` de `appsettings.Development.json` y ponerlo sólo en las variables de `compose.yaml`. Otra opción: que la migración al arrancar sólo ocurra cuando no corre bajo pruebas. |
| U1 | Subespecificación (campo) | MEDIO | tasks.md T017; data-model.md:L165; contracts/openapi.yaml:L175-180 | T017 valida «si se incumple `data-model.md` → `TokenDeDesarrolloPedido.usuario` / `.rol`». El data-model no fija ninguna restricción para esos campos. Las restricciones (requeridos, `rol ∈ {carga, consulta}`, usuario no vacío) están sólo en openapi.yaml. | Copiar esas restricciones a data-model.md o hacer que T017 cite el contrato. |
| I3 | Inconsistencia (campo) | MEDIO | data-model.md:L138 (`tramos.autor_alta varchar(200)`) frente a L165 (`usuario: string` sin límite) | El `sub` del token no tiene largo máximo. Un usuario de más de 200 caracteres produce un error de base (22001) al dar de alta, es decir, una respuesta 500. | Limitar `usuario` a 200 o menos en el token de desarrollo, o usar `text` para `autor_alta`. |
| U2 | Subespecificación | MEDIO | spec.md FR-006; data-model.md:L135-136 (`numeric(12,3)`) | La spec no fija una progresiva máxima. Un valor de 10⁹ km o más cumple las reglas del dominio pero desborda la columna, y la respuesta es 500 en lugar de 422. | Agregar un tope (regla del dominio, 422) o documentarlo en la spec. Sumar un caso en T050. |
| A1 | Ambigüedad | MEDIO | spec.md:L228 (FR-013), L234 (FR-015), L259 (SC-001); quickstart.md:L31-39; plan.md:L48 | FR-013 pide correr las pruebas «con un único comando», pero el quickstart usa tres: `compose up db`, `export` de la variable y `dotnet test`. FR-015 dice base «levantada para la prueba» y el plan dice «ya levantada». | Precisar en la spec qué cuenta como entorno previo, o agregar un script `pruebas.sh` que haga los tres pasos. |
| U3 | Subespecificación | MEDIO | spec.md:L198 (FR-008); research.md:L76-78; tasks.md T064 | Un JSON que se enlaza mal (por ejemplo `progresivaInicial: "abc"`) da 400 sólo con el error de deserialización. No informa los demás motivos de forma (como «sin código»), mientras FR-008 exige «todos los motivos de forma». | Aceptar la excepción en la spec (edge case) o recibir las progresivas como `JsonElement`/`string` y validarlas en el validador de forma. |
| C3 | Constitución (DoD) | MEDIO | constitution.md:L155-163; tasks.md Phase 6 | Ninguna tarea cubre la condición 6 de la definición de terminado («registro de avance al día») ni la 1 (demostración ante un compañero). T082 valida el quickstart pero no registra la demostración. | Agregar una tarea final que actualice el registro de avance y deje constancia de la demostración. |
| U4 | Constitución (III) / Ambigüedad | MEDIO | constitution.md:L62; tasks.md T039 (`MapeoDeTramos` usa `Tramo`), T065 (`Enum.GetNames<Superficie>()`) | La regla dice que WebAPI «compone Application, Infrastructure y Contracts». Estas tareas hacen que WebAPI nombre tipos del Domain directamente. Ninguna prueba lo impide, pero el plan no lo justifica. | Justificarlo en el plan, o exponer desde Application un modelo de lectura y la lista del catálogo. |
| U5 | Subespecificación | MEDIO | spec.md:L80-99 (CA-2.1 a CA-2.7, marcados [U]) | Los criterios afirman códigos HTTP (400/422), pero sólo tienen prueba unitaria, que no ve HTTP. La traducción se prueba de forma genérica (CA-2.11, CA-2.12), no por criterio. | Aclarar en la spec que [U] verifica el resultado del caso de uso, o sumar casos a `RechazoDelAltaTests`. |
| U6 | Subespecificación | MEDIO | tasks.md T033, T039; «Incremental Delivery» punto 2 | En el checkpoint de US1 no está definido qué pasa con un pedido inválido: el validador aún no tiene motivos y sólo se traduce `Aceptado`. Puede guardar datos inválidos o devolver 500, y sin embargo se declara «demostrable». | Definir el comportamiento intermedio (por ejemplo, 500 explícito) o no presentar US1 sola como entregable. |
| I4 | Inconsistencia | BAJO | tasks.md T032 | Dice «las demás operaciones se suman en T060 y T069», pero es T070. T069 es `ConsultaTests`. | Corregir la referencia. |
| I5 | Inconsistencia | BAJO | plan.md:L224-228 frente a tasks.md T056 | El plan asigna CA-2.8 a CA-2.12 a `AltaTests`; las tareas usan `RechazoDelAltaTests`. El desvío está reconocido y T080 lo corrige. | Actualizar el plan ahora, para no depender de T080. |
| I6 | Inconsistencia | BAJO | tasks.md «Within Each User Story» frente a «Parallel Team Strategy» | Se dice que las tareas sobre archivos compartidos van en serie, y también que US2 y US3 corren en paralelo sobre esos mismos archivos (T060/T063 frente a T070/T072). | Explicitar el orden entre T060 y T070, y entre T063 y T072. |
| I7 | Inconsistencia | BAJO | tasks.md T021, T022 | Están marcadas [P], pero T021 necesita T011–T014 y la migración. T022 depende de T015 y T019. | Quitar [P] o completar «Dependencias puntuales». |
| T1 | Terminología | BAJO | spec.md:L218, L139 («progresiva de origen») frente a «progresiva inicial»; `SuperficieTests` (la API) frente al enum `Superficie` (la calzada) | Hay dos nombres para un mismo concepto y un mismo nombre para dos conceptos distintos. | Unificar en «progresiva inicial». Aclarar en tasks.md que `SuperficieTests` no se relaciona con el enum. |
| D1 | Duplicación | BAJO | spec.md FR-002, FR-005, FR-008 y FR-018 | La división 400/422 y «no se guarda nada» se repiten en cuatro requisitos. | Dejar FR-018 como fuente única y que los demás lo referencien. |
| A2 | Ambigüedad | BAJO | spec.md:L265 (SC-004), L268 (SC-005) | «Ninguna combinación de entradas» y «sin ayuda externa en el 100 %» no son medibles tal como están escritos. Ninguna tarea verifica SC-005. | Reformular contra los motivos del data-model y verificarlos en T082. |
| U7 | Subespecificación | BAJO | data-model.md:L102-103; spec.md FR-012 | Que una ruta inexistente o mal formada devuelva una lista vacía (y no 404/400) lo decide R-16; la spec no lo dice. | Llevarlo a la spec como edge case. |
| C4 | Constitución (VII) | BAJO | data-model.md:L152; tasks.md T012 | El interceptor sólo cubre las entradas `Added`. Basta para esta funcionalidad, pero el principio VII abarca también modificación y baja. | Anotarlo como pendiente para cuando lleguen la baja y la modificación. |
| F1 | Cobertura (campo) | BAJO | tasks.md T005 | El enum `Superficie` se cita como entidad, sin `Entidad.campo` (no tiene campos). Sus valores sí quedan cubiertos por `Tramo.Superficie` (T030) y `tramos.superficie` (T035). | Ninguna; sólo se registra. |

## Cobertura de requisitos

| Requisito | ¿Tiene tarea? | Tareas | Notas |
|-----------|---------------|--------|-------|
| FR-001 alta con identificador | Sí | T026, T028, T030, T034, T039 | |
| FR-002 formato y normalización del código | Sí | T024, T029, T049, T051, T057, T059 | |
| FR-003 código único | Sí | T053, T054, T056, T061, T063 | |
| FR-004 la ruta existe | Sí | T055, T056, T060, T061, T062 | |
| FR-005 superficie del catálogo | Sí | T033, T051, T059, T065 | |
| FR-006 progresivas | Sí | T050, T058 | Sin tope máximo (U2) |
| FR-007 sin control de superposición | Sí (implícito) | T058 | No hay prueba negativa explícita |
| FR-008 validación en dos pasos | Sí | T051, T053, T056, T061, T064 | Ver U3 |
| FR-009 unicidad ante concurrencia | Sí | T054, T056, T063 | |
| FR-010 fecha y autor | Sí | T012, T027, T028 | |
| FR-011 consulta por id / 404 | Sí | T068, T069, T071, T073 | |
| FR-012 consulta por ruta, ordenada | Sí | T068, T069, T072, T073 | |
| FR-013 trazabilidad, un solo comando | Sí | T080, T081 | Ver A1 |
| FR-014 pruebas unitarias | Sí | T024, T026, T049–T053, T068 | |
| FR-015 integración contra PostGIS | Sí | T021, T022, T027, T028, T054–T056, T069 | |
| FR-016 una prueba roja bloquea | Sí | T079 | Ver C1 |
| FR-017 permisos 401/403 | Sí | T015, T028, T039 | |
| FR-018 códigos 201/400/422 | Sí | T039, T064 | |
| FR-019 sólo cinco datos en la consulta | Sí | T038, T069, T073 | |
| FR-020 permisos de consulta | Sí | T069, T073 | |
| SC-001 todos los CA probados | Sí | T080, T081 | |
| SC-003 consultable al instante | Sí | T069 | Las pruebas cargan por la API |
| SC-004 cero tramos inválidos | Sí | T050, T054, T056 | Ver A2 |
| SC-005 mensajes comprensibles | Parcial | T067 | No hay verificación (A2) |

SC-002 (alta en menos de 1 minuto) quedó fuera: es una medida de usabilidad, no trabajo construible.

## Cobertura de campos con restricciones

| Campo | Ubicación canónica (data-model.md) | Tareas que lo implementan | Notas |
|-------|------------------------------------|---------------------------|-------|
| `CodigoDeRuta.Valor` | L22 | T008, T071 | OK |
| `CodigoDeTramo.Valor` / `.Ruta` | L31-36 | T029, T057 | OK |
| `Tramo.Id`, `.Codigo`, `.Ruta`, `.Superficie`, `.ProgresivaInicial`, `.ProgresivaFinal` | L44-49 | T030, T058 | OK; sin tope máximo (U2) |
| `MotivoDeRechazo.Campo` / `.Mensaje` | L69 | T006 | OK |
| `PedidoDeAlta.*` (cuatro campos) | L76-85 | T031, T033, T059 | OK |
| `IUsuarioActual.Identificador` | L111 | T009, T016 | OK |
| `rutas.codigo` | L123 | T011 | OK |
| `tramos.id`, `.codigo`, `.ruta_codigo`, `.superficie`, `.progresiva_*` | L131-136 | T035, T037 | OK |
| `tramos.fecha_alta` / `.autor_alta` | L137-138 | T012, T035 | `varchar(200)` sin límite equivalente en `usuario` (I3) |
| `AltaDeTramoPedido.*` / `TramoRespuesta.*` | L162-163 | T038, T065, T073 | OK |
| `CatalogoDeSuperficies.Valores` | L164 | T043 | OK |
| `TokenDeDesarrolloPedido.usuario` / `.rol` | L165 | T010, T017 | T017 cita restricciones que el data-model no define (U1) |
| `TokenDeDesarrolloRespuesta.token` | L166 | T010 | OK |

## Constitución

- **C1 (principio I, crítico):** GitHub Actions como servicio privativo de desarrollo.
- **C2 (principio IV):** pantalla del alta construida antes de que la API del alta esté completa.
- **I1 / I2 (principio III):** las pruebas de referencias del esqueleto quedan en riesgo de debilitarse.
- **U4 (principio III):** WebAPI usa tipos del Domain sin justificarlo en el plan.
- **C3 (definición de terminado):** no hay tareas para el registro de avance ni para la demostración ante un compañero.

**Tareas sin requisito asociado:** ninguna. T001–T004, T013, T018, T041, T047, T048 y T078 son de infraestructura y responden a los principios IV y IX de la constitución.

## Métricas

- Requisitos: 24 (20 FR y 4 SC construibles)
- Tareas: 82
- Cobertura: 100 % (24 de 24); SC-005 parcial
- Ambigüedades: 3 (A1, A2, U4)
- Duplicaciones: 1
- Críticos: 1

## Próximos pasos

- **Antes de `/speckit-implement`:** resolver C1. Hay que justificar en `plan.md` el uso de la CI o cambiarla; si se prefiere enmendar la constitución, eso va por fuera de este flujo.
- **Editar `tasks.md` a mano** para corregir:
  - C2: mover T044–T048 después de T066.
  - I1: espacio de nombres de las fijaciones en T021/T022.
  - I2: `AplicarMigraciones` en T019/T020.
  - C3: agregar la tarea del registro de avance y la demostración.
  - I4 e I7: referencias y marcas [P].
- **Volver a correr `/speckit-plan`** para U1, I3, U2 y U4: el data-model y la justificación de capas.
- **Correr `/speckit-specify` con un refinamiento** para A1, U3, U5, U7 y A2.

Como no podés responder en vivo: en otra corrida puedo sugerir las ediciones concretas para los 6 primeros hallazgos (C1, C2, I1, I2, U1 e I3). No voy a aplicar nada sin tu aprobación explícita.