# SALIDA · EJ-N14.1

**Fecha:** 2026-12-09. **Herramientas:** git 2.47.3, GNU bash 5.2.37 y Python 3.13.5 (sólo para leer los dos catálogos JSON). **Sobre qué:** el clon de `https://github.com/github/spec-kit` en la etiqueta `v1.4.9` (commit `37ab63b4bd3040d66dbdabfe212007500bf34b9d`). No hace falta instalar Spec Kit ni un agente: es una búsqueda de texto.

## 1. Qué se cuenta

En cuántos archivos y en cuántas líneas del repositorio de Spec Kit aparecen trece términos de la gestión de un equipo, y qué es cada aparición. La búsqueda no distingue mayúsculas (`-i`) y toma el término al pie de la letra, no como un patrón (`-F`). No lleva `-w`, la opción que pide la palabra entera: por eso «assign» también cuenta «assigned» y «Assignment».

Dos alcances:

- **A:** todos los archivos `.md` del repositorio, menos la carpeta `tests/`.
- **B:** `README.md`, `spec-driven.md`, `docs/`, `templates/`, `extensions/github/` y `extensions/git/`, con todos los tipos de archivo.

`spec-driven` es el término de control: tiene que dar más de cero. Si diera cero, la búsqueda estaría mal armada y los ceros de los otros términos no dirían nada.

## 2. Las órdenes

Como las corre el lector:

```bash
git clone --branch v1.4.9 https://github.com/github/spec-kit.git
./cuenta.sh spec-kit
```

En esta corrida no se volvió a clonar: se usó un clon que ya estaba en esa etiqueta, y las tres primeras órdenes de la salida lo comprueban (la etiqueta y que no hay cambios locales). `cuenta.sh` busca en el árbol de la etiqueta con `git grep`, no en la carpeta de trabajo.

## 3. La salida completa

```text
### fecha: 2026-12-09T23:37:59Z
### $ git -C spec-kit describe --tags
v1.4.9
### $ git -C spec-kit status --porcelain | wc -l
0
### $ ./cuenta.sh spec-kit
### clon
etiqueta: v1.4.9
commit: 37ab63b4bd3040d66dbdabfe212007500bf34b9d
fecha del commit: 2026-12-08T15:09:52Z
archivos en la etiqueta: 1097
alcance A (todos los .md, menos tests/): 235 archivos
alcance B (README.md, spec-driven.md, docs/, templates/, extensions/github/, extensions/git/; todos los tipos): 193 archivos

### cuenta: archivos y líneas con cada término
término         | A: arch/lín | B: arch/lín
sprint           | 0 / 0        | 0 / 0       
scrum            | 0 / 0        | 0 / 0       
product owner    | 0 / 0        | 0 / 0       
backlog          | 2 / 2        | 1 / 1       
assign           | 14 / 22      | 10 / 15     
assignee         | 1 / 1        | 1 / 1       
elicit           | 2 / 3        | 0 / 0       
interview        | 2 / 3        | 0 / 0       
per developer    | 0 / 0        | 0 / 0       
one spec         | 1 / 1        | 1 / 1       
spec per         | 2 / 3        | 0 / 0       
cloud agent      | 0 / 0        | 0 / 0       
coding agent     | 43 / 92      | 31 / 67     
spec-driven      | 39 / 118     | 19 / 39     
(«spec-driven» es el término de control: tiene que dar más de cero; si da cero, la búsqueda está mal armada.)

### cada aparición (unión de A y B), con 70 caracteres a cada lado
--- «sprint»
(ninguna)
--- «scrum»
(ninguna)
--- «product owner»
(ninguna)
--- «backlog»
docs/community/friends.md:30: …ploaded as a zip or a folder, and folds the features into one current backlog: user stories, `FR-`/`SC-` requirements linked to them with statuses …
newsletters/2026-August.md:11: … a `feature-assess` workflow put the project to work triaging its own backlog, and the security campaign hardened every new surface the primitives …
--- «assign»
.github/workflows/bug-assess.md:131: …Assign a severity (`critical`, `high`, `medium`, `low`) with a short rationa…
CHANGELOG.md:1049: …- Remove auto-assign from catalog submission workflow (#4054)…
CHANGELOG.md:2152: …- Add Team Assign extension to community catalog (#2642)…
CHANGELOG.md:2415: …- Add agent-assign extension to community catalog (#2030)…
docs/community/walkthroughs.md:18: …oyage Manifests," plans become "Battle Plans," and tasks become "Crew Assignments" — all generated in full pirate vernacular without changing any …
docs/extensions/api.md:600: …  assignee: string…
docs/overview/core.md:86: … instead of setting this variable. (The PowerShell feature scripts do assign `$env:SPECIFY_FEATURE`, but that only reaches you when the script run…
docs/quickstart.md:92: … a team productivity platform where predefined users create projects, assign tasks, comment, and move tasks across Kanban columns (To Do, In Progr…
docs/quickstart.md:102: …on task card behavior — status changes, comment permissions, and user assignment.…
docs/reference/agentic-sdd.md:66: …he task card behavior: status changes, comment limits, and who can be assigned.…
docs/reference/agentic-sdd.md:89: …ules defined for every column?", "Is behavior specified for a deleted assigned user?").…
extensions/bug/commands/speckit.bug.assess.md:131: …   - Assign a severity (`critical`, `high`, `medium`, `low`) and a short rational…
extensions/git/scripts/powershell/create-new-feature-branch.ps1:587: …$featureAssignment = '$env:SPECIFY_FEATURE = ' + $quotedBranchName…
extensions/git/scripts/powershell/create-new-feature-branch.ps1:605: …        Write-Output "# To persist in your shell: $featureAssignment"…
extensions/github/commands/speckit.github.taskstoissues.md:67: …at least** three digits, e.g. `T001` — `__SPECKIT_COMMAND_CONVERGE__` assigns new IDs with `T{M+1:03d}`, which is a floor rather than a cap, so on…
newsletters/2026-April.md:33: …xecution, merged TESTING.md into CONTRIBUTING.md, and added the Agent Assign and Architect Preview extensions. [\[github.com\]](https://github.com…
newsletters/2026-April.md:75: …n (Fatima367, aaronrsun), Spec Orchestrator (Quratulain-bilal), Agent Assign (xuyang), Status Report (Open-Agent-Tools)…
newsletters/2026-May.md:21: …TF-8 BOM issue (#2280) was resolved. Four new extensions joined (Team Assign, Interactive HTML Preview, Time Machine, Superpowers Implementation B…
newsletters/2026-May.md:44: …- **Project management**: Team Assign (tarunkumarbhati), Changelog (Quratulain-bilal)…
templates/commands/analyze.md:166: …### 5. Severity Assignment…
templates/commands/converge.md:174: …### 5. Assign Severity…
templates/commands/converge.md:211: …e checklist item per actionable finding, ordered CRITICAL/HIGH first, assigning…
templates/spec-template.md:18: …  Assign priorities (P1, P2, P3, etc.) to each story, where P1 is the most cri…
templates/spec-template.md:69: …[Add more user stories as needed, each with an assigned priority]…
--- «assignee»
docs/extensions/api.md:600: …  assignee: string…
--- «elicit»
newsletters/2026-August.md:89: …1 tests), concluding SDD covers "spec→code" but leaves **requirements elicitation outside its scope**. [\[note.com\]](https://note.com/takawano/n/…
newsletters/2026-July.md:108: …of generated documentation — and reframing Spec Kit as a requirements-elicitation tool. [\[note.com\]](https://note.com/takawano/n/ncb552ee37331)…
newsletters/2026-July.md:139: … flexible option, strong on measurable Success Criteria, requirements elicitation, and greenfield decomposition, while its documentation prolifera…
--- «interview»
extensions/assess/commands/speckit.assess.research.md:49: …ally has this problem, and how strong is the signal? Support tickets, interviews, usage data, requests. Distinguish *stated* wants from *observed* be…
newsletters/2026-June.md:101: …of France's national railway — went on the record in a **CIO Online** interview (Reynald Fléchaux, June 30). CTO Emmanuel Cordente reported **2–4× ve…
newsletters/2026-June.md:140: …ing teams." The Microsoft Developer Blog post and the SNCF enterprise interview extended that framing beyond the developer press into institutional a…
--- «per developer»
(ninguna)
--- «one spec»
docs/how-to/evolving-specs.md:31: …alone specifies the feature.…
--- «spec per»
CHANGELOG.md:512: …- docs: clarify delivery versus post-delivery spec persistence (#4945)…
CHANGELOG.md:1955: …- docs: document spec persistence models (#2856)…
newsletters/2026-March.md:45: … tools). Golubev presents a three-level maturity model: *Spec-First* (spec per task, discarded after), *Spec-Anchored* (living document), and *Spec-…
--- «cloud agent»
(ninguna)
--- «coding agent»: sus líneas no se listan acá.

### «assign» en el alcance B, sólo los .md
9 archivos

### fuera de los .md: «sprint», «scrum», «product owner» y «backlog» en todo el clon, todos los tipos de archivo
--- «sprint»: 2 archivos
extensions/catalog.community.json:6014:      "description": "Sprint retrospective analysis with metrics, spec accuracy assessment, and improvement suggestions.",
tests/integrations/test_integration_goose.py:156:        args = integration.build_exec_args("/plan the sprint", output_json=False)
tests/integrations/test_integration_goose.py:158:        assert args[-2:] == ["-t", "/plan the sprint"]
--- «scrum»: 1 archivos
extensions/catalog.community.json:3656:      "description": "Spec Kit ↔ Jira bridge for team-managed and company-managed projects: configurable workflows & hierarchies (Scrum/SAFe), multi-project, idempotent and fail-closed. macOS/Linux/W
--- «product owner»: 0 archivos
--- «backlog»: 2 archivos

### el catálogo de extensiones: entradas que nombran alguno de los términos (nombre, descripción o etiquetas)
--- extensions/catalog.json: 5 extensiones; traen la clave verified: 0; con verified=True: 0
--- extensions/catalog.community.json: 212 extensiones; traen la clave verified: 212; con verified=True: 0
agent-assign | Agent Assign | verified=False | términos: assign | Assign specialized Claude Code agents to spec-kit tasks for targeted execution
grill | SpecKit Grill Me | verified=False | términos: elicit | Exhaustively clarify specifications and optionally sync canonical domain knowledge.
jira-mirror | Jira Mirror | verified=False | términos: scrum | Spec Kit ↔ Jira bridge for team-managed and company-managed projects: configurable workflows & hierarchies (Scrum/SAFe), multi-project, idempotent and fail-closed. macOS/Linux/Windows.
retro | Retro Extension | verified=False | términos: sprint | Sprint retrospective analysis with metrics, spec accuracy assessment, and improvement suggestions.
team-assign | Team Assign | verified=False | términos: assign | Assign tasks.md items to human engineers, split into subtasks, and generate a per-engineer workboard
### (salida: 0)
```

## 4. Qué es cada aparición

Lectura de las líneas de la sección 3, una por una.

| Término | Qué es |
| --- | --- |
| `sprint`, `scrum`, `product owner` | En los `.md` (alcance A), ninguna aparición. En todo el repositorio, «sprint» está en la descripción de una extensión del catálogo comunitario (`retro`) y en una frase de prueba de `tests/` («/plan the sprint»); «scrum», en la descripción de otra extensión comunitaria (`jira-mirror`); «product owner», en ningún archivo. |
| `backlog` | Dos líneas: la descripción de una aplicación de terceros en la lista de la comunidad (`docs/community/friends.md:30`) y un boletín que cuenta que el proyecto ordenó sus propios pendientes (`newsletters/2026-August.md:11`). Ninguna es un comando ni una plantilla. |
| `assign` | 22 líneas en 14 archivos `.md` (alcance A); en el alcance B, 15 líneas en 10 archivos, 9 de ellos `.md`. Juntando los dos alcances son 24 líneas: asignar una **severidad** (4: `analyze`, `converge`, y la extensión `bug` con su copia en `.github/workflows/`); asignar una **prioridad** a una historia (2, en `spec-template.md`); la aplicación de ejemplo Taskify, donde los usuarios se asignan tareas (4, en `quickstart.md` y `agentic-sdd.md`); asignar un **id** de tarea (2, en `taskstoissues` y `converge`); una variable de un guion de PowerShell (2 en el `.ps1` y 1 en `core.md`); un preset de demostración que llama «Crew Assignments» a las tareas (1); el campo `assignee` de una configuración de ejemplo en la documentación de la API de extensiones (1); la asignación automática que se quitó del flujo de envíos al catálogo (1, en `CHANGELOG.md`), y las extensiones comunitarias Team Assign y Agent Assign (2 en `CHANGELOG.md` y 4 en dos boletines). |
| `assignee` | Una línea: el campo de la configuración de ejemplo (`docs/extensions/api.md:600`). |
| `elicit` | Tres líneas en dos boletines, que reseñan artículos de terceros. Una reseña un artículo que concluye que SDD deja «requirements elicitation outside its scope». |
| `interview` | Tres líneas: las entrevistas como una fuente de evidencia en la etapa `research` de la extensión `assess`, y dos menciones de una entrevista de prensa en un boletín. |
| `one spec` | Una línea, y es un falso positivo: «al**one spec**ifies» (`docs/how-to/evolving-specs.md:31`). |
| `spec per` | Tres líneas: dos son «spec persistence» (`CHANGELOG.md`) y una, «spec per task», en un boletín que reseña el modelo de madurez de un tercero. |
| `per developer`, `cloud agent` | Ninguna aparición. |
| `coding agent` | 92 líneas en 43 archivos `.md`. No se listan ni se leyeron una por una. |

**Los catálogos.** `extensions/catalog.json` trae 5 extensiones y ninguna nombra estos términos. `extensions/catalog.community.json` trae 212, todas con `verified: false`, y cinco los nombran: `team-assign` («Assign tasks.md items to human engineers, split into subtasks, and generate a per-engineer workboard»), `agent-assign`, `jira-mirror`, `retro` y `grill` (esta, por una etiqueta). De esas cinco sólo se leyó la entrada del catálogo, no su código.

## 5. Lo que esta corrida no dice

- Cuenta texto en una etiqueta. No dice qué hace una extensión comunitaria ni si funciona.
- No busca sinónimos ni otros idiomas: los términos son los trece de la lista.
- Los ceros valen para el alcance que se indica. Fuera de los `.md`, «sprint» y «scrum» sí aparecen, como muestra la sección 3.
