# Plan de ejecución con SDD

Para quien expone y para los pasantes. Es el mismo proyecto y el mismo alcance que `Plan-Ejecucion-Tradicional.md`, llevado con desarrollo guiado por especificaciones (SDD) y Spec Kit, y cargado en Jira con `Plan-Ejecucion-SDD.csv`. Los pasos para cargarlo están en `Instructivo-Jira.md`.

El plan de trabajo de la práctica no pide SDD: es una de las dos formas de llegar al mismo sistema. Cambia el camino, no el resultado.

## Índice

1. En dos minutos
2. Las palabras de este plan
3. Qué hace Spec Kit y qué no
4. Cómo se lleva SDD a Jira
5. Antes de la primera spec: Spec Kit y la constitución
6. Las cuatro specs del compromiso
7. Las specs futuras
8. Los sprints
9. Cómo se reparte entre los tres
10. Cuando algo cambia
11. El archivo para Jira
12. Lo que no está verificado
13. Fuentes
14. Qué cambia y qué no frente al plan tradicional

## 1. En dos minutos

- **El alcance** es el del plan de la práctica. Primero, el compromiso de 60 horas por pasante, que es lo único que se evalúa: la red vial (zonas, rutas y tramos con superficie), el bacheo, los niveles de acceso con fecha y autor, y el sistema que levanta desde cero con contenedores. Después, si hay tiempo, los bloques 1, 2 y 3.
- **Cada funcionalidad es una spec**, en su carpeta del repositorio (`specs/001-red-vial/`, etc.), con su plan y sus tareas. Son cuatro specs para el compromiso, una por porción, más la de levantar desde cero.
- **En Jira**, cada spec es una épica. Cada historia de la spec es una historia de Jira con sus criterios «dado, cuando, entonces». Los pasos del ciclo (especificar, planificar, implementar, verificar) son subtareas.
- **Hay cuatro sprints**, uno entre cada par de encuentros con el organismo.
- **Lo que SDD no cubre** se hace igual que en el plan tradicional: relevar, armar el catálogo, diseñar, priorizar, documentar y defender.

Para ver el ciclo en una sola imagen: `Laminas/28-LG-05E-arbol-del-proyecto.png` (lo que queda en el repositorio por cada funcionalidad) y `Laminas/17-LG-05E-especificar.png`. El detalle está en la guía 5, capítulos U-N8.2 (constitución y especificación), U-N8.3 (del plan al código) y U-N8.4 (verificar contra la spec).

## 2. Las palabras de este plan

| Palabra | Qué es |
| --- | --- |
| Spec | La especificación de una funcionalidad: qué tiene que hacer el sistema y por qué, sin decir con qué tecnología. Es el archivo `spec.md`. |
| Constitución | Las reglas que valen para todo el proyecto: la arquitectura, las pruebas, la seguridad. Se escribe una sola vez y la usan todas las specs. |
| Plan y tareas | `plan.md` dice cómo se construye con el stack del proyecto; `tasks.md` lo parte en tareas, agrupadas por historia. |
| Converge | El último paso: compara el código con la spec, el plan y las tareas, y agrega tareas si falta algo. Se repite hasta que responde «Converged». |
| Épica | En Jira, un trabajo grande que agrupa historias. Acá, una spec. |
| Historia | En Jira, algo que el sistema tiene que hacer para alguien, con sus criterios de aceptación. |
| Tarea y subtarea | Trabajo concreto. La subtarea cuelga de una historia o de una tarea. |
| Sprint | Un tramo corto de trabajo con un objetivo; al final se muestra lo hecho. |
| Backlog | La lista ordenada de todo lo que falta. |

## 3. Qué hace Spec Kit y qué no

**Lo que hace.** Spec Kit lleva una funcionalidad desde una frase hasta el código: constitución, specify, clarify, plan, checklist, tasks, analyze, implement y converge. La constitución se escribe una vez y el resto se repite por cada funcionalidad: «Create a constitution once per project and repeat the remaining steps for each feature». Lo conduce una persona con su agente, paso por paso: «Run these skills in your agent's chat, not your terminal, one at a time, reviewing each result before continuing» (README de Spec Kit 1.4.9).

**Lo que no hace, y por eso queda en Scrum y en Jira:**
- **No releva requerimientos.** Parte de una idea que alguien ya trae: «The workflow begins with an idea—often vague and incomplete» (`spec-driven.md`). Una lectura crítica lo dice así: «it's presented as a given that a developer would do all this analysis» (Böckeler). El relevamiento, el catálogo y las historias de la práctica se hacen como en el plan tradicional.
- **No trae backlog, sprints ni asignación.** Buscamos «backlog», «sprint», «scrum» y «assign» en `README.md`, `spec-driven.md` y `templates/tasks-template.md` de Spec Kit 1.4.9, el 9/12/2026: ninguna aparece. La búsqueda fue sobre esos tres archivos; puede haber menciones en otras páginas de la documentación.
- **La gestión de tareas queda afuera del ciclo.** Spec Kit lo dice de su propia extensión para GitHub: «Creating GitHub issues is provider-specific project management, not part of the provider-neutral Spec-Driven Development lifecycle» (`extensions/github/README.md`).

Entonces, el reparto es éste: **el backlog, el orden y los sprints se llevan en Jira con Scrum; cada funcionalidad se construye con el ciclo de Spec Kit.** Que Scrum decida qué y cuándo y SDD decida cómo es una lectura nuestra; la fuente que más se acerca dice que «A Product Backlog does not need to contain detailed specs» y que cada miembro del equipo especifica, planifica y construye con su IA (Yeret, Scrum.org).

## 4. Cómo se lleva SDD a Jira

**La spec vive en el repositorio; Jira lleva el seguimiento.** La spec, el plan y las tareas se versionan con el código y se revisan en el pedido de integración. La épica de Jira dice dónde está la carpeta y resume la intención en una o dos frases. Atlassian sostiene lo contrario, que la spec vaya en el elemento de Jira, porque «A repo file […] goes stale the moment the plan changes». Elegimos el repositorio porque Spec Kit trabaja sobre esos archivos.

| En Spec Kit | En Jira | Por qué |
| --- | --- | --- |
| Una funcionalidad, `specs/NNN-nombre/` | **Épica** «Spec NNN-nombre» | Es la unidad del ciclo: una spec, un plan, unas tareas. |
| Una historia de `spec.md` (P1, P2…), con sus escenarios «Given / When / Then» | **Historia**, con los criterios en la descripción y sus puntos | La plantilla de la spec trae historias con prioridad, cada una con «Independent Test», y las tareas salen agrupadas por historia. |
| Los pasos de diseño: specify, clarify, plan, checklist y analyze, tasks, y la revisión del equipo | **Tarea** «NNN · Spec, plan y tareas», con una **subtarea** por paso | Se hacen una vez por spec, antes de implementar. |
| Lo que se hace por historia: implement, las pruebas y converge | Tres **subtareas** de cada historia | Así el tablero muestra en qué paso está cada historia. |
| Las tareas de `tasks.md` (T001, T002…) | **Quedan en `tasks.md`**; no se copian a Jira una por una | Las genera el agente recién en el paso tasks, y converge puede sumar más. Para el equipo, la indicación es «Document task assignments explicitly in tasks.md or your project management system» (Microsoft Learn). |
| Lo que no es una funcionalidad: relevamiento, diseño, entorno, aceptación, documentos finales, estudio, documentación, defensa | **Tareas** sueltas en épicas de base y de cierre | Spec Kit no las cubre (§3). |
| Un entregable del compromiso que sale de una spec: la carga inicial y la base con datos y usuarios | **Tarea** en la épica de su spec (la 004), con sus puntos | Se evalúan por separado, así que se siguen en Jira aunque su detalle quede en `tasks.md`. |

**Otras formas de conectar Spec Kit con Jira.** El catálogo de la comunidad de Spec Kit 1.4.9 trae extensiones para Jira, por ejemplo «Jira Integration» («Create Jira Epics, Stories, and Issues from spec-kit specifications and task breakdowns») y «Jira Integration (Sync Engine)» («Epic per repo, Story per spec, Subtask per phase»). Cada una reparte distinto, así que no hay un único modo estándar. No las probamos, y Spec Kit avisa que no las revisa: «they do **not review, audit, endorse, or support the extension code itself**». Este plan usa el CSV, que no instala nada.

## 5. Antes de la primera spec: Spec Kit y la constitución

1. **Preparar Spec Kit en el repositorio**, con la versión fija (1.4.9 a la fecha de este plan; sale una versión cada pocos días). Pide Python 3.11 o más y `uv`. Se instala con `uv tool install specify-cli` y se prepara con `specify init` y la integración del agente que use el equipo. La versión queda anotada en el README.
2. **El agente.** Spec Kit no elige el modelo: lo pone el agente. Que el ciclo entero cierre con un modelo local chico, en máquinas como las de ustedes (Ryzen 5 con 16 GB), no está comprobado. Antes de contar con eso, hay que probarlo con la spec 001.
3. **La constitución** (`/speckit.constitution`), una sola para el proyecto y revisada por los tres. Hay algo que no se puede olvidar: la plantilla de tareas dice «Tests are OPTIONAL - only include them if explicitly requested in the feature specification». Por eso la constitución pide las pruebas para todas las specs. Propuesta de principios, tomados de la definición de terminado del plan de la práctica:
   - la arquitectura limpia de la guía 1: cada capa depende sólo de las de adentro;
   - toda regla del dominio va en la capa de aplicación, con pruebas unitarias;
   - todo lo que escribe está en la API y se prueba contra PostgreSQL con PostGIS real antes de hacer la pantalla;
   - toda escritura deja la fecha del servidor y el autor de la identidad, nunca uno que venga en el pedido;
   - la API publica sus propios contratos, no las entidades;
   - el sistema levanta desde cero con contenedores, sin pasos a mano;
   - el stack es fijo: C# sobre .NET 10, ASP.NET Core Web API con OpenAPI, panel Blazor Interactive Server, PostgreSQL con PostGIS, Leaflet sobre OpenStreetMap, QGIS conectado a la base y Docker.

## 6. Las cuatro specs del compromiso

Cada spec empieza con una **frase de entrada** para `/speckit.specify`: qué y para quién, sin tecnología. Las historias son las del caso de estudio de las guías (HC-1 a HC-9). Sus datos (códigos de ruta y de tramo) son de ejemplo y se cambian por los del catálogo real. Los criterios completos van en la descripción de cada historia del CSV.

### 001-red-vial · Zonas, rutas y tramos (porción A)

**Frase de entrada:** «Quiero que una persona de carga pueda registrar los tramos de una ruta, con su código, su superficie y sus progresivas, y corregirlos; y que cualquier persona pueda consultar las zonas, las rutas de cada zona y los tramos de cada ruta. Las zonas y las rutas son de sólo lectura.»

| Prioridad | Historia | Puntos |
| --- | --- | --- |
| P1 | HC-1 · Consultar zonas y rutas | 2 |
| P2 | HC-2 · Dar de alta un tramo con su superficie | 5 |
| P3 | HC-3 · Consultar un tramo y los tramos de una ruta | 2 |
| P4 | HC-4 · Modificar un tramo | 3 |

Al plan (`/speckit.plan`) se le da el stack y se le pasan como insumo el diccionario v1 y los ADR del diseño. Sin geometría: el mapa es del bloque 1.

### 002-bacheo · Bacheo sobre un tramo (porción B)

**Frase de entrada:** «Quiero que una persona de carga registre un bacheo sobre un tramo que ya existe, con su progresiva y su área, lo corrija y lo marque reparado, y que el sistema rechace lo que no tiene sentido: un bacheo fuera del tramo, un área de cero o un tramo que no existe.»

| Prioridad | Historia | Puntos |
| --- | --- | --- |
| P1 | HC-5 · Dar de alta un bacheo sobre un tramo | 5 |
| P2 | HC-6 · Modificar un bacheo | 3 |

El bacheo es el primero de seis tipos de elemento. La porción B conduce el catálogo y el **patrón común** que van a usar los demás tipos: eso se pide en la spec como requisito y se resuelve en el plan. Depende de 001, porque el tramo tiene que existir.

### 003-acceso-y-autor · Niveles de acceso, fecha y autor (porción C)

**Frase de entrada:** «Quiero que haya dos niveles de usuario: uno de consulta, que ve todo y no puede cambiar nada, ni desde el panel ni llamando a la API, y uno de carga; y que cada tramo y cada bacheo guarde quién lo dio de alta, quién lo modificó por última vez y cuándo, sin que nadie pueda registrar a nombre de otro.»

| Prioridad | Historia | Puntos |
| --- | --- | --- |
| P1 | HC-7 · Quien consulta ve todo y no modifica | 5 |
| P2 | HC-8 · Fecha y autor sin suplantación | 5 |

Esta spec cambia lo que ya hicieron 001 y 002. Spec Kit lo trata como un cambio sobre un proyecto existente: «The new `spec.md` defines the change you intend to make, not a retroactive specification of every existing behavior». La matriz de permisos del diseño es su insumo.

### 004-desde-cero · Levantar el sistema desde cero (porción A, con los tres)

**Frase de entrada:** «Quiero que el tutor pueda levantar el sistema en una computadora que nunca lo tuvo, sólo con contenedores y los pasos del README, con la base creada, migrada y cargada con los datos iniciales, y correr las pruebas de integración contra una base real.»

| Prioridad | Historia | Puntos |
| --- | --- | --- |
| P1 | HC-9 · Levantar el sistema desde cero en otra computadora | 5 |

La conduce la porción A, que es la referente de contenedores e incluye la carga inicial. Cada porción aporta las pruebas de sus escrituras contra PostGIS real: el cierre del compromiso las pide a los tres. En Jira, la épica de la 004 suma dos tareas del compromiso: la carga inicial de la red (A, 3 puntos) y la base versionada con datos iniciales y usuarios (C, con A y B, 3 puntos).

**Definición de terminado de cada historia.** Converge en «Converged» no alcanza. Además: los criterios se demuestran ante un compañero; la regla está en la capa de aplicación con sus pruebas; si escribe, está en la API y probada contra PostGIS real; está revisada e integrada, y el sistema levanta desde cero; deja fecha y autor; la documentación y el registro de avance están al día. Demostrar ante un compañero y revisar son pasos de personas, fuera del ciclo de Spec Kit.

## 7. Las specs futuras

Fuera del compromiso, cada funcionalidad de los bloques es una épica «Spec futura» con una o dos frases de intención y la etiqueta `bloque-1`, `bloque-2` o `bloque-3`. **La spec se escribe recién cuando se toma, no antes:** el backlog no necesita specs detalladas.
- **Bloque 1:** geometría del tramo y mapa; señal horizontal; bajas lógicas; cuentas de técnico y de consulta; corrección de geometría y autor desde QGIS; capas publicadas; respaldo.
- **Bloque 2:** los tipos 3.º a 6.º (señal vertical, banquina, alcantarilla y defensa); control de tipos; alta de tramos desde QGIS con ruta y código; tramo incompleto; prueba exploratoria de KMZ.
- **Bloque 3:** una épica que los agrupa (ficha del tramo, importación KMZ opcional, ABM de zonas y rutas).

Los tipos van en el orden del organismo. Si no entran todos, salen los últimos.

## 8. Los sprints

El plan de la práctica no da fechas: da horas por pasante, con un tope de 20 por semana. Cada sprint va de un encuentro con el organismo al siguiente. Los puntos son una propuesta para que el equipo los ajuste en la primera planificación.

| Sprint | Horas | Qué entra | Termina en | Puntos |
| --- | --- | --- | --- | --- |
| `sprint-1` | 1 a 16 | Relevamiento y glosario; dominio, catálogo v1 e historias | Encuentro 1: el catálogo validado | 10 |
| `sprint-2` | 17 a 32 | Entorno y esqueleto; Spec Kit y la constitución; arquitectura, ADR, diccionario e informe preliminar; lista priorizada, riesgos y matriz de permisos; **spec, plan y tareas de 001 a 004**, revisados por el equipo | Encuentro 2: diseño y plan | 28 |
| `sprint-3` | 33 a 51 | Primera integración (33 a 36); **implement, pruebas y converge de las nueve historias** (el tramo hacia la hora 39, el bacheo hacia la 45); carga inicial; base con datos y usuarios; aceptación, usabilidad breve y defectos; reserva (50 y 51) | Encuentro 3: el compromiso validado | 47 |
| `sprint-4` | 52 a 60 | Manual, guía de usuario y traspaso; diccionario, ADR y catálogo finales; versión final del estudio; demostración y defensa | Encuentro 4: la defensa | 12 |

**Lo que cambia frente al tradicional.** En el sprint 2 no se parten las historias en tareas por capa a mano: se escriben las cuatro specs con sus planes, y las tareas las propone el agente en `tasks.md`. El riesgo conocido es que la revisión de las specs frene el trabajo; un equipo que lo probó lo cuenta así: «spec review became a new blocker before implementation» (Asana). Si pasa, se achica la spec. Para lo chico no hace falta el ciclo entero.

**Rutina de cada sesión**, la misma que pide el plan: al abrir y al cerrar, diez minutos como máximo, dejan en la historia o en la subtarea de Jira qué hicieron y qué falta.

## 9. Cómo se reparte entre los tres

Lo que dicen las fuentes:
- **Primero lo común, después una historia por persona.** La plantilla de tareas de Spec Kit trae una estrategia para equipos: «Team completes Setup + Foundational together», y después «Developer A: User Story 1», «Developer B: User Story 2», «Developer C: User Story 3».
- **Las specs se revisan en equipo y se versionan.** «team-reviewed specifications are expressed and versioned, created in branches, and merged» (`spec-driven.md`). Microsoft Learn propone revisar después de `spec.md` y de `plan.md`, antes de implementar.

Cómo lo aplica este plan:
- **El esqueleto, la constitución y la primera integración son del equipo** (sprint 2 y comienzo del 3).
- **Cada pasante conduce la spec de su porción, con su agente:** A, la 001 y la 004; B, la 002; C, la 003. Es el reparto en porciones verticales que ya fija el plan de la práctica. En Jira se filtra por la etiqueta `porcion-a`, `porcion-b` o `porcion-c` y cada uno se asigna sus elementos a mano.
- **Los otros dos revisan** la spec y el plan de cada porción antes de implementar (la subtarea «Revisión del equipo»), y en la defensa cada uno explica su porción y la de otro.

**Varias specs que tocan el mismo código.** La 003 cambia las entidades de la 001 y la 002. En las fuentes leídas de Spec Kit no está: lo trae la guía 8, SDD en equipo, con una spec, un issue y un dueño ([T-N14.5.1](../../Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-1)), la dependencia entre issues ([T-N14.2.2](../../Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-2)) y el PR revisado antes de fusionar ([U-N14.6](../../Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-6)). Ni siquiera dentro de una spec hay conciliación automática: «Core has no dedicated command that automatically reconciles differences among `spec.md`, `plan.md`, and `tasks.md`» (`how-to/evolving-specs`). Entre dos specs, en las fuentes leídas (el README, `spec-driven.md`, la plantilla de tareas y las guías `existing-projects` y `evolving-specs`) no encontramos nada. Este plan lo resuelve con el orden del backlog (001 → 002 → 003, y la 004 a lo largo del sprint 3) y con la revisión cruzada.

## 10. Cuando algo cambia

- **Si el código no hace lo que la spec dice**, es un defecto: se corrige el código y se vuelve a correr converge. La spec no cambia.
- **Si lo que se quiere cambió** (el organismo pide otra cosa), primero se cambia la spec y después el plan y las tareas: «update spec.md first, then regenerate or update plan.md and tasks.md accordingly» (Microsoft Learn). En Jira, la historia se edita o se crea una nueva en la épica de esa spec.
- **Si es algo nuevo**, es una spec nueva: una épica nueva en Jira.

## 11. El archivo para Jira

`Plan-Ejecucion-SDD.csv` tiene 99 filas: 20 épicas, 19 tareas, 9 historias y 51 subtareas. Sigue el formato documentado por Atlassian:

| Columna | Qué lleva |
| --- | --- |
| `Work item ID` | Un número único por fila, en orden. |
| `Work type` | `Epic`, `Story`, `Task` o `Sub-task`. |
| `Summary` | El título; es la única columna obligatoria. |
| `Parent` | El `Work item ID` del padre: la épica de una historia o de una tarea, o la historia o la tarea de una subtarea. Las épicas no llevan padre. |
| `Description` | Qué es, de qué spec sale y, en las historias, los criterios «dado, cuando, entonces». En una sola línea. |
| `Labels` (cinco columnas con el mismo nombre) | `sdd`; el sprint (`sprint-1` a `sprint-4`, o `sin-sprint`); `compromiso` o el bloque; la porción (`porcion-a`, `porcion-b`, `porcion-c` o `equipo`); y la spec (`spec-001` a `spec-004`). Las épicas no llevan sprint: las del compromiso llevan `sdd`, `compromiso`, la porción y, si son de una spec, la spec; las «Spec futura», `sdd`, `sin-sprint` y el bloque. |
| `Story points` | En las tareas y las historias. Las épicas y las subtareas no llevan. |

- **El orden del archivo:** primero las épicas, después las tareas y las historias, y al final las subtareas, porque «the parent work items must appear before their subtasks or child work items in the file».
- **El sprint va como etiqueta.** Los sprints no se crean con el CSV. En las páginas de Atlassian sobre el importador se buscó «sprint» y ninguna explica cómo crearlos; la columna Sprint pide el ID de un sprint que ya existe. Por eso se crean a mano en Jira (Sprint 1 a Sprint 4), se filtra el backlog por la etiqueta y se arrastran.
- **Hace falta el importador de administrador** (Settings › System › External System Import › CSV), porque el simple «can't map work items with a parent-child hierarchy relationship». Primero se prueba con `Prueba-Jira.csv`. El paso a paso está en `Instructivo-Jira.md`.

## 12. Lo que no está verificado

- [SIN VERIFICAR] Que el ciclo de Spec Kit cierre con un modelo local chico en las máquinas del equipo (§5).
- [SIN VERIFICAR] El nombre del campo de puntos al mapear: Atlassian nombra «Story point estimate» en un lugar y «Story Points» en otro. Se elige el que ofrezca el espacio.
- [SIN PROBAR] La importación de este CSV en un sitio de Jira real. El formato sigue la documentación; la prueba la hace el equipo con `Prueba-Jira.csv`.
- [PROPUESTA] Los puntos, la constitución y el reparto de §9 son propuestas para que el equipo las ajuste.

## 13. Fuentes

Consultadas el 9/12/2026.
- Spec Kit 1.4.9 (8/12/2026), https://github.com/github/spec-kit: `README.md`, `spec-driven.md`, `templates/tasks-template.md`, `extensions/README.md`, `extensions/github/README.md`, `extensions/catalog.community.json`; documentación en https://github.github.io/spec-kit/ (`how-to/existing-projects`, `how-to/evolving-specs`).
- Microsoft Learn, curso de Spec Kit, unidad 10 (3/7/2026): https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration
- B. Böckeler (15/10/2025): https://martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html
- Y. Yeret, Scrum.org (9/6/2026): https://www.scrum.org/resources/blog/spec-driven-development-step-forward-or-back-product-development
- Asana: https://asana.com/inside-asana/spec-driven-development
- Atlassian, SDD en Jira: https://www.atlassian.com/software/jira/guides/agentic-engineering/spec-driven-development-jira
- Atlassian, importar CSV: https://support.atlassian.com/jira-software-cloud/docs/create-issues-using-the-csv-importer/, https://support.atlassian.com/jira-cloud-administration/docs/import-data-from-a-csv-file/, https://support.atlassian.com/jira/kb/keep-issue-parent-child-mapping-during-csv-import-to-jira-cloud/ y https://support.atlassian.com/jira/kb/add-a-jira-work-item-to-a-future-sprint-without-losing-closed-sprints/

## 14. Qué cambia y qué no frente al plan tradicional

Los dos planes salen del mismo plan de la práctica y del mismo caso de estudio. Esta comparación está igual al final de los dos documentos, y la lámina `Laminas/32-Dos-planes.png` la resume.

**Lo que no cambia**

| Tema | En los dos planes |
| --- | --- |
| Lo que se evalúa | El compromiso de 60 horas: la red (A), el bacheo (B), el acceso con fecha y autor (C) y el sistema que levanta desde cero. |
| Las historias | HC-1 a HC-9, con los mismos criterios «dado, cuando, entonces» y los mismos datos de ejemplo, que son inventados. |
| Quién lleva qué | Cada pasante, una porción que atraviesa todas las capas (A, B o C); lo común es del equipo. En Jira se filtra por `porcion-a`, `porcion-b`, `porcion-c` y `equipo`. Una diferencia de etiqueta: HC-9 lleva `equipo` en el tradicional y `porcion-a` en el SDD, porque A conduce la spec 004; en los dos la hacen los tres. |
| Los sprints | Cuatro, uno entre cada par de encuentros: horas 1 a 16, 17 a 32, 33 a 51 y 52 a 60. Cada uno cierra con un encuentro. |
| El trabajo que no es código | Relevamiento, catálogo, diseño, lista priorizada, documentación, traspaso y defensa se hacen igual. |
| La definición de terminado | Los mismos seis puntos del plan de la práctica. |
| La arquitectura | Las mismas capas (aplicación, infraestructura, API y panel en Blazor) sobre PostgreSQL con PostGIS, y las escrituras probadas contra esa base real. |
| La rutina | Al abrir y al cerrar cada sesión, diez minutos como máximo, el avance queda anotado en Jira. |
| Cómo se carga en Jira | Las columnas del instructivo; el padre antes que el hijo; el sprint como etiqueta; los sprints se crean a mano y las historias se arrastran. |

**Lo que cambia**

| Tema | Tradicional (Scrum) | SDD (Spec Kit) |
| --- | --- | --- |
| Cómo se agrupa el trabajo | Siete épicas por capacidad (E1 a E7). | Una épica por spec (001 a 004), más dos de base (la 1 y la 2) y una de cierre. |
| Cómo se parte una historia | Cinco subtareas por capa, en el orden de terminado: aplicación, infraestructura, API, panel y terminado. | Tres subtareas: implementar, pruebas y converge. Antes, por cada spec, una tarea «Spec, plan y tareas» con seis subtareas, una por paso. |
| Quién propone las tareas técnicas | El equipo, a mano, al partir la historia. | El agente, en `tasks.md`. Esas tareas quedan en el repositorio y no se copian a Jira. |
| Dónde está el detalle | En Jira: la historia y sus subtareas. | En el repositorio: `spec.md`, `plan.md` y `tasks.md`. Jira lleva el seguimiento. |
| El sprint 2 | Entorno, esqueleto, diseño y plan. | Lo mismo, más Spec Kit, la constitución y las cuatro specs con su plan y sus tareas. |
| La revisión entre compañeros | Al terminar cada historia, en la subtarea «Terminado». | También antes de implementar: los otros dos revisan la spec y el plan de cada porción. |
| Herramientas de más | Ninguna. | Spec Kit 1.4.9 (con Python 3.11 o más y `uv`) y un agente. Que funcione con un modelo local en sus máquinas está sin verificar. |
| Si cambia lo que se pide | Se edita la historia o se suma una al backlog. | Primero se cambia la spec, después el plan y las tareas, y recién ahí la historia de Jira. |
| El horizonte (no se evalúa) | Bloques 1, 2 y 3: tres épicas sin desglosar (E8, E9 y E10). | Bloques 1, 2 y 3: trece épicas «Spec futura», una por funcionalidad; la del Bloque 3 agrupa las suyas. |
| Los puntos propuestos | 101 en total: 19, 20, 50 y 12 por sprint. | 97 en total: 10, 28, 47 y 12 por sprint. |
| El archivo para Jira | 89 filas: 10 épicas, 9 historias, 22 tareas y 48 subtareas. Dos columnas `Labels`. | 99 filas: 20 épicas, 9 historias, 19 tareas y 51 subtareas. Cinco columnas `Labels`: suma `sdd`, el bloque y la spec. |
| El riesgo propio | Partir mal una historia a mano; en el sprint 3, la porción A carga más. | Que la revisión de las specs frene el trabajo. Cómo se integran dos specs que tocan el mismo código lo trae la guía 8 ([T-N14.5.1](../../Guias/08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-1)); Spec Kit no. |

**Sobre los puntos.** Son una propuesta de cada plan y sólo comparan tareas dentro del mismo plan: no dicen cuál de los dos lleva menos trabajo. Lo que manda son las horas. La misma historia puede venir estimada distinto: HC-3 vale 3 puntos en el tradicional y 2 en el SDD. El equipo los ajusta en la primera planificación.
