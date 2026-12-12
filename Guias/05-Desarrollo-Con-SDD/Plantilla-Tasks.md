# Plantilla de tareas (guía 5)

**Para qué sirve.** Para revisar la lista de tareas de una funcionalidad: en qué orden se construye, qué tareas pueden ir a la vez y qué prueba cierra cada historia. Cada sección trae la pregunta que la completa.

**De dónde sale.** Es la plantilla de Spec Kit, `templates/tasks-template.md`, en la etiqueta `v1.4.9` (commit `37ab63b`): https://github.com/github/spec-kit/blob/v1.4.9/templates/tasks-template.md, consultada el 9/12/2026. El bloque de abajo la copia sin cambios, en inglés, como la usa la herramienta. Los comentarios en español son de esta guía. La licencia de Spec Kit va al pie.

**Cómo se usa.** No se llena a mano. El comando `/speckit.tasks` (en Claude Code, `/speckit-tasks`) copia esta plantilla a `specs/NNN-nombre/tasks.md` y reemplaza las tareas de muestra por las de la funcionalidad, a partir de la spec, el plan, el modelo de datos y los contratos. La plantilla te sirve dos veces:
- **antes,** para saber qué no va a salir solo: las tareas de prueba aparecen sólo si la spec las pide, o si pedís TDD al correr el comando;
- **después,** para revisar `tasks.md` con las preguntas de la tabla y la lista de verificación del final, antes de implementar.

Se presenta en la guía en T-N8.3.2, parte 7. El modelo terminado es la lista del alta de tramo: la de EJ-N8.8 (`Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md`, 80 tareas sin marcar) y, después de implementar, la de EJ-N8.9 (`Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/specs/001-alta-tramo/tasks.md`, 78 marcadas).

## La plantilla original

Las tareas del bloque son de muestra: el comando las reemplaza todas («DO NOT keep these sample tasks»). Los marcadores entre corchetes (`[FEATURE NAME]`, `[Title]`, `[endpoint]`…) los llena el agente. `__SPECKIT_COMMAND_TASKS__` lo reemplaza `specify init` con la forma de los comandos del agente elegido: en la copia de `.specify/templates/tasks-template.md` de EJ-N8.8, con Claude Code, dice `/speckit-tasks` (comparadas con `diff`, es la única línea que cambia). Las rutas de muestra (`src/models/…py`) son de un proyecto Python: en el caso son las de los proyectos del esqueleto.

~~~markdown
---

description: "Task list template for feature implementation"
---

# Tasks: [FEATURE NAME]

**Input**: Design documents from `/specs/[###-feature-name]/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: The examples below include test tasks. Tests are OPTIONAL - only include them if explicitly requested in the feature specification.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Single project**: `src/`, `tests/` at repository root
- **Web app**: `backend/src/`, `frontend/src/`
- **Mobile**: `api/src/`, `ios/src/` or `android/src/`
- Paths shown below assume single project - adjust based on plan.md structure

<!--
  ============================================================================
  IMPORTANT: The tasks below are SAMPLE TASKS for illustration purposes only.

  The __SPECKIT_COMMAND_TASKS__ command MUST replace these with actual tasks based on:
  - User stories from spec.md (with their priorities P1, P2, P3...)
  - Feature requirements from plan.md
  - Entities from data-model.md
  - Endpoints from contracts/

  Tasks MUST be organized by user story so each story can be:
  - Implemented independently
  - Tested independently
  - Delivered as an MVP increment

  DO NOT keep these sample tasks in the generated tasks.md file.
  ============================================================================
-->

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create project structure per implementation plan
- [ ] T002 Initialize [language] project with [framework] dependencies
- [ ] T003 [P] Configure linting and formatting tools

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

Examples of foundational tasks (adjust based on your project):

- [ ] T004 Setup database schema and migrations framework
- [ ] T005 [P] Implement authentication/authorization framework
- [ ] T006 [P] Setup API routing and middleware structure
- [ ] T007 Create base models/entities that all stories depend on
- [ ] T008 Configure error handling and logging infrastructure
- [ ] T009 Setup environment configuration management

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - [Title] (Priority: P1) 🎯 MVP

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 1 (OPTIONAL - only if tests requested) ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T010 [P] [US1] Contract test for [endpoint] in tests/contract/test_[name].py
- [ ] T011 [P] [US1] Integration test for [user journey] in tests/integration/test_[name].py

### Implementation for User Story 1

- [ ] T012 [P] [US1] Create [Entity1] model in src/models/[entity1].py
- [ ] T013 [P] [US1] Create [Entity2] model in src/models/[entity2].py
- [ ] T014 [US1] Implement [Service] in src/services/[service].py (depends on T012, T013)
- [ ] T015 [US1] Implement [endpoint/feature] in src/[location]/[file].py
- [ ] T016 [US1] Add validation and error handling
- [ ] T017 [US1] Add logging for user story 1 operations

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - [Title] (Priority: P2)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 2 (OPTIONAL - only if tests requested) ⚠️

- [ ] T018 [P] [US2] Contract test for [endpoint] in tests/contract/test_[name].py
- [ ] T019 [P] [US2] Integration test for [user journey] in tests/integration/test_[name].py

### Implementation for User Story 2

- [ ] T020 [P] [US2] Create [Entity] model in src/models/[entity].py
- [ ] T021 [US2] Implement [Service] in src/services/[service].py
- [ ] T022 [US2] Implement [endpoint/feature] in src/[location]/[file].py
- [ ] T023 [US2] Integrate with User Story 1 components (if needed)

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - [Title] (Priority: P3)

**Goal**: [Brief description of what this story delivers]

**Independent Test**: [How to verify this story works on its own]

### Tests for User Story 3 (OPTIONAL - only if tests requested) ⚠️

- [ ] T024 [P] [US3] Contract test for [endpoint] in tests/contract/test_[name].py
- [ ] T025 [P] [US3] Integration test for [user journey] in tests/integration/test_[name].py

### Implementation for User Story 3

- [ ] T026 [P] [US3] Create [Entity] model in src/models/[entity].py
- [ ] T027 [US3] Implement [Service] in src/services/[service].py
- [ ] T028 [US3] Implement [endpoint/feature] in src/[location]/[file].py

**Checkpoint**: All user stories should now be independently functional

---

[Add more user story phases as needed, following the same pattern]

---

## Phase N: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] TXXX [P] Documentation updates in docs/
- [ ] TXXX Code cleanup and refactoring
- [ ] TXXX Performance optimization across all stories
- [ ] TXXX [P] Additional unit tests (if requested) in tests/unit/
- [ ] TXXX Security hardening
- [ ] TXXX Run quickstart.md validation

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel (if staffed)
  - Or sequentially in priority order (P1 → P2 → P3)
- **Polish (Final Phase)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2)**: Can start after Foundational (Phase 2) - May integrate with US1 but should be independently testable
- **User Story 3 (P3)**: Can start after Foundational (Phase 2) - May integrate with US1/US2 but should be independently testable

### Within Each User Story

- Tests (if included) MUST be written and FAIL before implementation
- Models before services
- Services before endpoints
- Core implementation before integration
- Story complete before moving to next priority

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel (within Phase 2)
- Once Foundational phase completes, all user stories can start in parallel (if team capacity allows)
- All tests for a user story marked [P] can run in parallel
- Models within a story marked [P] can run in parallel
- Different user stories can be worked on in parallel by different team members

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together (if tests requested):
Task: "Contract test for [endpoint] in tests/contract/test_[name].py"
Task: "Integration test for [user journey] in tests/integration/test_[name].py"

# Launch all models for User Story 1 together:
Task: "Create [Entity1] model in src/models/[entity1].py"
Task: "Create [Entity2] model in src/models/[entity2].py"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test User Story 1 independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Deploy/Demo (MVP!)
3. Add User Story 2 → Test independently → Deploy/Demo
4. Add User Story 3 → Test independently → Deploy/Demo
5. Each story adds value without breaking previous stories

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
3. Stories complete and integrate independently

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- Verify tests fail before implementing
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- Avoid: vague tasks, same file conflicts, cross-story dependencies that break independence
~~~

## Qué pregunta completa cada sección

La última columna muestra cómo quedó cada sección en las tareas del alta de tramo (E1), con sus datos ILUSTRATIVOS.

| Sección de la plantilla | Pregunta que la completa | En el alta de tramo (EJ-N8.8) |
| --- | --- | --- |
| Encabezado: `Tasks`, `Input`, `Prerequisites` | ¿De qué funcionalidad son, y de qué documentos salen? | «Alta de tramo de ruta», desde `specs/001-alta-tramo/`, con los enlaces al plan, la spec, `research.md`, `data-model.md`, el contrato y `quickstart.md` |
| `Tests` | ¿Se pidieron pruebas? Si nadie las pidió, no hay tareas de prueba | «PEDIDAS»: la spec las exige (`FR-013` a `FR-016`), cada criterio con al menos una tarea de prueba, escrita antes del código y vista fallar primero |
| `Format: [ID] [P?] [Story] Description` | ¿Qué número tiene la tarea, puede ir a la vez que otras, a qué historia sirve y qué archivo toca? | `T024 [P] [US1] Escribir en tests/…/CodigoDeTramoTests.cs la prueba CA_1_3_…` |
| `Path Conventions` | ¿Dónde viven el código y las pruebas en este proyecto? | Los proyectos del esqueleto (`src/EJ-N1.11.Tramos.*`, `tests/…`), no los de la muestra |
| `Phase 1: Setup` | ¿Qué hay que preparar antes de todo? | T001-T004: la herramienta de migraciones, los paquetes y el servicio `db` en `compose.yaml` |
| `Phase 2: Foundational` | ¿Qué tiene que existir antes de cualquier historia? Bloquea a todas | T005-T023: los tipos del dominio, el contexto de datos con fecha y autor, los roles, OpenAPI y las bases de prueba |
| `Phase 3+: User Story n (Priority: Pn)`, con `Goal` e `Independent Test` | ¿Qué entrega esta historia sola, y cómo se prueba sin las demás? Una fase por historia, en orden de prioridad | US1 alta válida (P1), US2 rechazo de un tramo inválido (P1), US3 consulta (P2) |
| `Tests for User Story n` | ¿Qué prueba, de cada criterio, se escribe primero y tiene que fallar? | Las pruebas de cada historia, con el id del criterio en el nombre del método (`CA_2_8_…`) |
| `Implementation for User Story n` | ¿Qué código hace pasar esas pruebas, y en qué orden? | Dentro de cada historia, regla → persistencia → API; la pantalla del alta, al final de US2, después de la tarea que corre las pruebas de la API |
| `Checkpoint` | ¿Qué se puede demostrar al terminar la fase? | Al cerrar cada historia |
| `Phase N: Polish & Cross-Cutting Concerns` | ¿Qué toca a varias historias? | La prueba del contrato OpenAPI, la trazabilidad y recorrer `quickstart.md` desde cero |
| `Dependencies & Execution Order`, `Parallel Example` | ¿Qué espera a qué, y qué puede ir a la vez? | Las fases y una lista de «dependencias puntuales» entre tareas (`T062–T066 ← T061`) |
| `Implementation Strategy` | ¿Cuál es la primera entrega que sirve, y cómo se suman las demás? | MVP con US1 y US2, porque las dos son P1 y la spec no deja entregar el alta sin las reglas |

## Lo que esta guía pide además (criterio de esta guía)

- **Las pruebas, pedidas antes.** La línea `Tests` de la plantilla dice que son opcionales, y el comando las genera sólo «if explicitly requested in the feature specification or if user requests TDD approach» (`templates/commands/tasks.md:148`). En el caso las pide la spec, desde la frase de E1 (T-N8.2.2), y la consigna de `/speckit-tasks` lo repite.
- **El orden regla → API → pantalla, revisado a mano.** Es un principio de la constitución del caso, no de la plantilla: la plantilla ordena modelos → servicios → puntos dentro de cada historia. En la primera versión de EJ-N8.8, la pantalla del alta estaba en US1, antes de que la API probara sus rechazos; lo encontró analyze (T-N8.3.4) y se movió.
- **Cada criterio, con su tarea de prueba.** Contá los ids: en EJ-N8.8, los 24 criterios (`CA-1.1` a `CA-3.6`) aparecen en alguna tarea de prueba.
- **`[P]` quiere decir archivos distintos.** Dos tareas `[P]` que tocan el mismo archivo no pueden ir a la vez; si las hay, se corrige la marca o se anota la dependencia.
- **Las tareas a issues, no acá.** Pasar `tasks.md` a issues de GitHub es una extensión opcional de Spec Kit, `github`, y queda para la guía de trabajo en equipo, A CONSTRUIR.

## Lista de verificación

- [ ] La línea `Tests` dice si se pidieron pruebas, y si se pidieron, hay tareas de prueba en cada historia.
- [ ] Cada criterio de aceptación de la spec aparece en al menos una tarea de prueba.
- [ ] Cada tarea tiene casilla, número correlativo, `[US n]` si es de una historia, y la ruta del archivo.
- [ ] Ninguna tarea de muestra quedó en la lista.
- [ ] Las rutas son las de los proyectos reales.
- [ ] Hay una fase por historia, en orden de prioridad, cada una con su prueba independiente.
- [ ] Dentro de cada historia, las pruebas van antes del código que las hace pasar.
- [ ] La pantalla espera a la tarea que prueba la API del mismo caso de uso.
- [ ] Las tareas `[P]` tocan archivos distintos; las que no, tienen su dependencia escrita.
- [ ] Hay una tarea que corre todas las pruebas, y otra que recorre `quickstart.md` desde cero.

## Aviso de licencia

La plantilla original de este archivo (el bloque de «La plantilla original») es parte de Spec Kit, de GitHub, etiqueta `v1.4.9`, y se distribuye con esta licencia (`LICENSE`, https://github.com/github/spec-kit/blob/v1.4.9/LICENSE). Los comentarios en español no son parte de Spec Kit.

```text
MIT License

Copyright GitHub, Inc.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
