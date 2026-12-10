# Plantilla de plan (guía 5)

**Para qué sirve.** Para revisar, o para pedir bien, el plan de una funcionalidad: con qué stack y con qué diseño se construye lo que pide la spec, sin romper la constitución. Cada sección trae la pregunta que la completa.

**De dónde sale.** Es la plantilla de Spec Kit, `templates/plan-template.md`, en la etiqueta `v1.4.9` (commit `37ab63b`): https://github.com/github/spec-kit/blob/v1.4.9/templates/plan-template.md, consultada el 9/12/2026. El bloque de abajo la copia sin cambios, en inglés, como la usa la herramienta. Los comentarios en español son de esta guía. La licencia de Spec Kit va al pie.

**Cómo se usa.** No se llena a mano. El comando `/speckit.plan` (en Claude Code, `/speckit-plan`) copia esta plantilla a `specs/NNN-nombre/plan.md` y la llena con la spec, la constitución y lo que le escribís después del comando: el stack y las restricciones técnicas. Además deja cuatro archivos al lado, que esta plantilla no trae (abajo, «Lo que acompaña al plan»). La plantilla te sirve dos veces:
- **antes,** para escribir la consigna: lo que no le das en «Technical Context», el agente lo elige o lo marca `NEEDS CLARIFICATION`;
- **después,** para revisar el plan que devolvió, sección por sección, con las preguntas de la tabla y la lista de verificación del final.

Se presenta en la guía en T-N8.3.1, parte 7. El modelo terminado es el plan del alta de tramo: el de EJ-N8.8 (`Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/plan.md`) y, con lo que cambió al implementar, el de EJ-N8.9 (`Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/specs/001-alta-tramo/plan.md`).

## La plantilla original

Los marcadores entre corchetes (`[FEATURE]`, `[DATE]`, `[link]`…) los reemplaza el agente. `NEEDS CLARIFICATION` es lo que el agente no pudo decidir: el comando lo resuelve en `research.md` antes de diseñar. `__SPECKIT_COMMAND_PLAN__` y `__SPECKIT_COMMAND_TASKS__` los reemplaza `specify init` con la forma de los comandos del agente elegido: en la copia que dejó en `.specify/templates/plan-template.md` de EJ-N8.8, con Claude Code, dicen `/speckit-plan` y `/speckit-tasks` (comparadas con `diff`, son las únicas líneas que cambian). Los comentarios `<!-- … -->` son instrucciones para el agente.

~~~markdown
# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]

**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `__SPECKIT_COMMAND_PLAN__` command; its definition describes the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., Python 3.11, Swift 5.9, Rust 1.75 or NEEDS CLARIFICATION]

**Primary Dependencies**: [e.g., FastAPI, UIKit, LLVM or NEEDS CLARIFICATION]

**Storage**: [if applicable, e.g., PostgreSQL, CoreData, files or N/A]

**Testing**: [e.g., pytest, XCTest, cargo test or NEEDS CLARIFICATION]

**Target Platform**: [e.g., Linux server, iOS 15+, WASM or NEEDS CLARIFICATION]

**Project Type**: [e.g., library/cli/web-service/mobile-app/compiler/desktop-app or NEEDS CLARIFICATION]

**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]

**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]

**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

[Gates determined based on constitution file]

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (__SPECKIT_COMMAND_PLAN__ command output)
├── research.md          # Phase 0 output (__SPECKIT_COMMAND_PLAN__ command)
├── data-model.md        # Phase 1 output (__SPECKIT_COMMAND_PLAN__ command)
├── quickstart.md        # Phase 1 output (__SPECKIT_COMMAND_PLAN__ command)
├── contracts/           # Phase 1 output (__SPECKIT_COMMAND_PLAN__ command)
└── tasks.md             # Phase 2 output (__SPECKIT_COMMAND_TASKS__ command - NOT created by __SPECKIT_COMMAND_PLAN__)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
├── contract/
├── integration/
└── unit/

# [REMOVE IF UNUSED] Option 2: Web application (when "frontend" + "backend" detected)
backend/
├── src/
│   ├── models/
│   ├── services/
│   └── api/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |
~~~

## Qué pregunta completa cada sección

La última columna muestra cómo quedó cada sección en el plan del alta de tramo (E1), con sus datos ILUSTRATIVOS.

| Sección de la plantilla | ¿Quién la llena? | Pregunta que la completa | En el alta de tramo (EJ-N8.8) |
| --- | --- | --- | --- |
| Encabezado: `Implementation Plan`, `Branch`, `Date`, `Spec`, `Input` | El comando | ¿De qué spec sale este plan, y cuándo se escribió? | «Alta de tramo de ruta», `001-alta-tramo`, 2026-12-09, con el enlace a `spec.md`. `Branch` dice `001-alta-tramo` aunque no se creó ninguna rama (T-N8.2.2, parte 4) |
| `Summary` | El agente, con la spec y lo que investigó | ¿Qué pide la spec, en pocas líneas, y con qué enfoque técnico se aborda? | Dos párrafos: el alta con rechazo en dos pasos (400 la forma, 422 las reglas) y fecha y autor del servidor; y el enfoque, capa por capa, sobre los proyectos del esqueleto, sin agregar ninguno |
| `Technical Context`: `Language/Version`, `Primary Dependencies`, `Storage`, `Target Platform`, `Project Type` | Lo que le das; lo que falta, el agente | ¿Con qué lenguaje, paquetes, base y plataforma se construye? | C# sobre .NET 10, con el SDK de `global.json`; los paquetes por proyecto, todos de `Directory.Packages.props`; PostgreSQL con PostGIS; contenedores Linux |
| `Testing` (dentro de `Technical Context`) | Lo que le das | ¿Qué clases de prueba, con qué herramienta y contra qué? | NUnit; unitarias sin base, e integración contra una base PostGIS ya levantada, por la variable `TRAMOS_PRUEBAS_DB`, sin Testcontainers |
| `Performance Goals`, `Constraints`, `Scale/Scope` | El agente, desde la spec | ¿Qué límites pone la spec, y de qué tamaño es la funcionalidad? | Sin metas de rendimiento; las restricciones salen de los requisitos (400/422, unicidad, fecha y autor del servidor); una entidad nueva, una de referencia, 24 criterios |
| `Constitution Check` (*GATE*) | El agente, contra la constitución | ¿Qué principio toca este diseño, y lo cumple? Se mira antes de investigar y otra vez después de diseñar | Una fila por principio, del I al IX, todas en verde; «PASA, sin violaciones» las dos veces. Analyze encontró después que la CI que el plan agregó chocaba con el principio I (T-N8.3.4): el chequeo es del agente sobre su propio plan |
| `Project Structure` · `Documentation` | El comando | ¿Qué archivos deja el paso en la carpeta de la funcionalidad? | `plan.md`, `research.md`, `data-model.md`, `quickstart.md` y `contracts/openapi.yaml`; `tasks.md` lo deja el paso siguiente |
| `Project Structure` · `Source Code` y `Structure Decision` | El agente | ¿En qué proyectos y carpetas reales va cada pieza? Sin las «Option» de la plantilla | El árbol de los proyectos del esqueleto, con los archivos nuevos de cada capa (por ejemplo, `src/EJ-N1.11.Tramos.Domain/Tramos/CodigoDeTramo.cs`) |
| `Complexity Tracking` | El agente, sólo si hay violaciones | ¿Qué principio se rompe, por qué hace falta y qué alternativa más simple se descartó? | «Sin violaciones de la constitución que justificar» |

El agente sumó dos secciones que la plantilla no trae: «Fases de entrega», con el orden regla → API → pantalla del principio IV, y «Cobertura de criterios», una tabla que da a cada criterio de aceptación su clase de prueba y su archivo. Esa tabla es la base de la matriz criterio → prueba (T-N8.4.1).

## Lo que acompaña al plan

El comando (`templates/commands/plan.md`, líneas 114-159) trabaja en dos fases y deja cuatro archivos más:

| Archivo | Fase | Pregunta que responde | En el alta de tramo |
| --- | --- | --- | --- |
| `research.md` | 0, investigación | ¿Qué decidió el agente que nadie había decidido, por qué y qué descartó? Cada decisión lleva «Decision», «Rationale» y «Alternatives considered» | 23 decisiones, R-01 a R-23. Por ejemplo, R-11: tokens firmados con dos roles, y un punto `POST /desarrollo/tokens` sólo para desarrollo |
| `data-model.md` | 1, diseño | ¿Qué entidades, campos, reglas y tablas salen de la spec? | Tramo y Ruta, con sus reglas y sus columnas |
| `contracts/` | 1, diseño | ¿Qué expone la funcionalidad hacia afuera? | `openapi.yaml`, el contrato esperado de la API |
| `quickstart.md` | 1, diseño | ¿Cómo se comprueba de punta a punta que la funcionalidad anda? | Levantar la base, correr las pruebas y los escenarios por la API y el panel |

## Lo que esta guía pide además (criterio de esta guía)

- **El stack, completo y fijado en la consigna.** Lenguaje y SDK, marco, base con su imagen y etiqueta, herramienta de pruebas, y de dónde salen las versiones de los paquetes. Lo que no se da, el agente lo elige y lo anota en `research.md`.
- **Las restricciones de entorno, dichas.** Cómo corren las pruebas de integración (en EJ-N8.8, contra una base ya levantada, sin Testcontainers) es una decisión del proyecto, no del agente.
- **`research.md` se lee entero.** Ahí están las decisiones que nadie pidió. Cada una se compara con la constitución y con el Plan de Trabajo; lo que no se acepta se corrige antes de las tareas.
- **El `Constitution Check` no se toma como aprobación.** Lo escribe el mismo agente que diseñó. Una constitución que no nombra algo (el sistema de identidad, en el caso) no lo protege.

## Lista de verificación

- [ ] La consigna dio el stack con versiones y las restricciones de entorno.
- [ ] `Summary` dice el requisito de la spec y el enfoque, sin agregar funcionalidad.
- [ ] `Technical Context` no deja `NEEDS CLARIFICATION`: lo abierto está resuelto en `research.md`.
- [ ] Cada paquete y cada imagen nombrados tienen versión fija, de la fuente que fija el proyecto.
- [ ] El `Constitution Check` tiene una fila por principio; cada fila se revisó contra el diseño, no contra la palabra «PASA».
- [ ] `Project Structure` usa los proyectos reales y no conserva las «Option» de la plantilla.
- [ ] Cada decisión de `research.md` que agrega algo (un componente, un punto de la API, un servicio) está aceptada por la persona o devuelta.
- [ ] `Complexity Tracking` está vacío, o justifica cada violación.
- [ ] El plan no repite la spec: los requisitos se enlazan, no se reescriben.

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
