# SALIDA · EJ-N14.6

**Parte (a): la tabla de reparto.** La comprobación de `reparto.md` y de `reparto-malo.md` contra la convención de la guía 8 (T-N14.5.1). **No hay ejecución contra GitHub:** el ejemplo es un documento. Lo que se corrió es `comprobar.py`, y su salida se pega entera.

**La parte (a) con los archivos como están es la de §6:** la fila de E1 lleva dos personas en «Revisa», y `comprobar.py` mira cada una. Las §3 y §4 son la corrida anterior, con una sola.

**Parte (b): la corrida de la numeración.** Dos clones de un remoto local abren cada uno su spec con Spec Kit y un agente, sin `push` entre ellos, en tres modos de numeración (§5).

**Fecha:** 2026-12-10 (la parte (a) se volvió a correr después de poner una raya en el PR de E2, que todavía espera a `#12`). **Herramientas de (a):** Python 3.13.5, sin paquetes, en Linux. **Quién:** quien escribió el capítulo, con asistencia de IA. La revisión de un compañero, con la misma orden, queda para la revisión del capítulo.

## 1. Qué se comprueba

Una tabla de reparto, contra las siete reglas de la convención. Las reglas son **convención de la guía**: no las prescriben Spec Kit ni GitHub.

| Regla | Qué mira la orden |
| --- | --- |
| A. Una spec, un dueño | Que el dueño sea una sola persona: no vacío, no «el equipo», no dos nombres |
| B. Una spec, un issue padre | Que cada spec tenga un número de issue, y que no se repita |
| C. Una spec, una rama | Que cada spec tenga su rama y que no se repita; avisa si no se llama como la carpeta |
| D. Una spec, un PR, que revisa otra persona | Que el PR no se repita y que quien revisa no sea el dueño; avisa si todavía no hay PR |
| E. Lo que espera a otra spec | Que «Espera a» nombre el issue padre de otra spec de la tabla |
| F. Los issues de tarea | Que cuelguen de un issue padre de la tabla; avisa si no nombran una tarea, si nadie los tomó o si los toma el propio dueño |
| G. Los números | Que un mismo número no nombre dos cosas: en GitHub, issues y PR comparten la numeración |

Las dos tablas:

| Archivo | Qué es |
| --- | --- |
| `reparto.md` | El alta de tramo (E1) y el alta de bacheo (E2), repartidas con la convención |
| `reparto-malo.md` | El mismo trabajo, repartido «de palabra». Es la falla provocada |

## 2. Las órdenes

Desde la carpeta del ejemplo:

```bash
python3 comprobar.py reparto.md
python3 comprobar.py reparto-malo.md
```

Las dos últimas órdenes de la salida cuentan las tareas del `tasks.md` de E1, que es el de la guía 5, y muestran las dos que nombra el issue `#18`.

## 3. La salida completa

```text
### fecha: 2026-12-10T04:04:34Z
### $ python3 --version
Python 3.13.5
### $ sha256sum reparto.md reparto-malo.md comprobar.py
450b957438755cb3a0ee82526a63b7a19270f0d04e83f3ac630b1faafe518de8  reparto.md
33247654a2b4586025206d17d02f9ceef9fa97ec15e26cdef951987bd7c73f01  reparto-malo.md
967586562ce866ac24f20eb5572b84d77fee8c33c92accabd9fbe6e2a01391ed  comprobar.py
### $ python3 comprobar.py reparto.md
reparto: reparto.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  OK     specs/001-alta-tramo: la lleva Ana
  OK     specs/002-alta-bacheo: la lleva Bruno
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  OK     specs/002-alta-bacheo: issue padre #15
C. Una spec, una rama
  OK     specs/001-alta-tramo: rama 001-alta-tramo, con el nombre de su carpeta
  OK     specs/002-alta-bacheo: rama 002-alta-bacheo, con el nombre de su carpeta
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  OK     specs/001-alta-tramo: revisa Bruno, que no es quien la lleva
  AVISO  specs/002-alta-bacheo: todavía no tiene PR
  OK     specs/002-alta-bacheo: revisa Ana, que no es quien la lleva
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  OK     specs/002-alta-bacheo: espera a #12, que está en la tabla
F. Los issues de tarea
  OK     #18: T075, T076, de #12; lo toma Carla
  AVISO  #19: no dice qué tarea de tasks.md es
  AVISO  #19: no lo tomó nadie
G. Los números
  OK     5 números, y ninguno nombra dos cosas distintas
resultado: 0 faltas, 3 avisos
### código de salida: 0
### $ python3 comprobar.py reparto-malo.md
reparto: reparto-malo.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  FALTA  specs/001-alta-tramo: el dueño es «Ana y Carla», y tiene que ser una sola persona
  FALTA  specs/002-alta-bacheo: el dueño es «el equipo», y tiene que ser una sola persona
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  FALTA  specs/002-alta-bacheo: no tiene issue padre («—»)
C. Una spec, una rama
  AVISO  specs/001-alta-tramo: la rama «desarrollo» no se llama como la carpeta «001-alta-tramo»
  AVISO  specs/002-alta-bacheo: la rama «desarrollo» no se llama como la carpeta «002-alta-bacheo»
  FALTA  la rama «desarrollo» está en más de una spec
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  FALTA  specs/001-alta-tramo: revisa Ana, que figura como quien la lleva
  OK     specs/002-alta-bacheo: PR #24
  OK     specs/002-alta-bacheo: revisa Bruno, que no es quien la lleva
  FALTA  el PR #24 está en más de una spec
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  FALTA  specs/002-alta-bacheo: espera a #40, que no es el issue padre de ninguna spec de la tabla
F. Los issues de tarea
  AVISO  #18: lo toma Ana, que ya lleva la spec: esa tarea no necesita un issue
  FALTA  #24: cuelga de #31, que no es el issue padre de ninguna spec de la tabla
G. Los números
  FALTA  #24 es a la vez PR e issue de tarea: en GitHub, issues y PR comparten la numeración
resultado: 9 faltas, 3 avisos
### código de salida: 1
### $ grep -c "^- \[ \] T[0-9]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md
80
### $ grep -n "^- \[ \] T07[56]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md | cut -c1-150
199:- [ ] T075 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` (`/tramos/{id:guid}`) con los cinco datos, «no enc
200:- [ ] T076 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/TramosDeRuta.razor` (`/rutas/{codigo?}`) con buscador de ruta y 
```

## 4. Qué dice y qué no dice

**Qué dice.**
- `reparto.md` cumple las siete reglas. Tiene tres avisos. Uno es de E2, que todavía no tiene PR: espera a `#12`, y la columna «PR» se llena cuando Bruno lo abre. Los otros dos son del issue `#19`: nadie lo tomó y no dice qué tarea de `tasks.md` es. No rompen la convención; son lo que quien coordina tiene que mirar.
- `reparto-malo.md` tiene nueve faltas. Las que más pesan: ninguna spec tiene una persona que responda por ella, las dos comparten la rama y el PR, y Ana revisaría un PR que es suyo.
- El `tasks.md` de E1 tiene 80 tareas. El issue `#18` nombra dos, T075 y T076, que son las dos pantallas de la consulta.

**Qué no dice.**
- **No mira GitHub.** Que el issue `#12` exista, que esté asignado a Ana o que el PR `#24` lleve su línea `Closes #12` no lo comprueba esta orden: se captura con la publicación (EJ-N14.7).
- **No mira el repositorio.** Que la rama `002-alta-bacheo` exista, o que T075 esté en el `tasks.md`, se mira a mano.
- **No dice si el reparto es bueno.** Una tabla con dos specs que tocan los mismos archivos pasa las siete reglas igual. Tampoco dice si un solo dueño por spec le conviene al equipo: eso es de T-N14.5.2.
- **Los números de las carpetas, `001` y `002`, no salen de una corrida.** En la tabla, la carpeta y la rama de cada spec las fija el equipo al repartir. Si las numera Spec Kit, la parte (b) muestra que en modo secuencial dos specs abiertas a la vez reciben las dos el `001` (§5).

## 5. Parte (b) · la corrida de la numeración

**Fecha:** 2026-12-10 (las salidas traen la hora en UTC; las ramas por fecha y hora, la hora local del equipo donde corrió el agente, UTC−3). **Spec Kit:** `specify-cli` 1.4.9 (commit `37ab63b4bd3040d66dbdabfe212007500bf34b9d`), con la extensión `git` 1.0.11. **La preparación** corrió en un contenedor `python:3.13.18-slim` (Python 3.13.18, git 2.47.3 instalado dentro, `uv` 0.13.13). **El agente:** Claude Code 2.1.310, modelo `claude-opus-5-5`, sin interfaz interactiva (`claude -p`, con las mismas opciones y permisos que EJ-N14.4, `../EJ-N14.4-Assess/SALIDA.md` §2), sin acceso a la web. **Las mediciones** (`git` 2.47.3), en el host, sobre las mismas carpetas.

### 5.1 Qué se mide

Qué número reciben la carpeta de la spec y la rama cuando dos personas abren cada una su spec en su clon, a la vez, sin `push` entre ellas. Tres modos, cada uno con su remoto local (`git init --bare`), una semilla que le hace el único `push` (el repositorio de EJ-N8.5 con la extensión `git`) y dos clones:
- **secuencial:** como viene;
- **timestamp:** `branch_numbering: timestamp` en `.specify/extensions/git/git-config.yml` (la rama);
- **timestamp-ambos:** además, `"feature_numbering": "timestamp"` en `.specify/init-options.json` (la carpeta).

En cada clon, una sesión del agente con `/speckit-specify`: en `clon-a`, Ana abre el alta de tramo (E1); en `clon-b`, Bruno, el alta de bacheo (E2). Primero `clon-a` y después `clon-b`, sin que ninguno suba nada. Las consignas, literales:

```text
/speckit-specify Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
/speckit-specify Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
```

### 5.2 La preparación, completa

`$W` es la carpeta de trabajo. Cada clon calcula primero el nombre de su rama en seco (`--dry-run`, que no la crea); esos números salen con la hora del contenedor, en UTC.

```text
### fecha: 2026-12-10T04:01:26Z
### $ python --version
Python 3.13.18
### $ git --version
(git no está en la imagen: se instala en el contenedor efímero)
git version 2.47.3
git	1:2.47.3-0+deb13u1
### $ pip install uv==0.13.13

[notice] A new release of pip is available: 26.2.2 -> 26.3
[notice] To update, run: pip install --upgrade pip
### $ uv --version
uv 0.13.13 (x86_64-unknown-linux-gnu)
### $ uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9
Resolved 42 packages in 752ms
   Building specify-cli @ git+https://github.com/github/spec-kit.git@37ab63b4bd3040d66dbdabfe212007500bf34b9d
      Built specify-cli @ git+https://github.com/github/spec-kit.git@37ab63b4bd3040d66dbdabfe212007500bf34b9d
Prepared 42 packages in 1.04s
Installed 42 packages in 24ms
Installed 1 executable: specify
warning: `/root/.local/bin` is not on your PATH. To use installed tools, run `export PATH="/root/.local/bin:$PATH"` or `uv tool update-shell`.
### $ specify version
(… las líneas 23 a 148 del mismo registro son la ayuda de `specify extension` y la parte de EJ-N14.4: están en `../EJ-N14.4-Assess/SALIDA.md` §3 …)

################ EJ-N14.6 (b), modo «secuencial»

### $ git init -q --bare -b main remoto.git
### (salida: 0)
edadc63 El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución

### $ specify extension add git

✓ Extension installed successfully!

Git Branching Workflow (v1.0.11)
  Feature branch creation, numbering (sequential/timestamp), templating, validation, and Git remote detection

Provided commands:
  • speckit-git-feature - Create a feature branch with sequential or timestamp numbering and optional templates
  • speckit-git-validate - Validate current branch follows feature branch naming conventions
  • speckit-git-remote - Detect Git remote URL for GitHub integration
  • speckit-git-initialize - Initialize a Git repository with an initial commit
  • speckit-git-commit - Auto-commit changes after a Spec Kit command completes

Config files already exist (preserved): git-config.yml
### (salida: 0)
### archivos nuevos (comm -13 antes después)
.claude/skills/speckit-git-commit/SKILL.md
.claude/skills/speckit-git-feature/SKILL.md
.claude/skills/speckit-git-initialize/SKILL.md
.claude/skills/speckit-git-remote/SKILL.md
.claude/skills/speckit-git-validate/SKILL.md
.specify/extensions.yml
.specify/extensions/.registry
.specify/extensions/git/README.md
.specify/extensions/git/commands/speckit.git.commit.md
.specify/extensions/git/commands/speckit.git.feature.md
.specify/extensions/git/commands/speckit.git.initialize.md
.specify/extensions/git/commands/speckit.git.remote.md
.specify/extensions/git/commands/speckit.git.validate.md
.specify/extensions/git/config-template.yml
.specify/extensions/git/extension.yml
.specify/extensions/git/git-config.yml
.specify/extensions/git/scripts/bash/auto-commit.sh
.specify/extensions/git/scripts/bash/create-new-feature-branch.sh
.specify/extensions/git/scripts/bash/git-common.sh
.specify/extensions/git/scripts/bash/initialize-repo.sh
.specify/extensions/git/scripts/powershell/auto-commit.ps1
.specify/extensions/git/scripts/powershell/create-new-feature-branch.ps1
.specify/extensions/git/scripts/powershell/git-common.ps1
.specify/extensions/git/scripts/powershell/initialize-repo.ps1
.specify/extensions/git/scripts/python/auto_commit.py
.specify/extensions/git/scripts/python/create_new_feature_branch.py
.specify/extensions/git/scripts/python/git_common.py
.specify/extensions/git/scripts/python/initialize_repo.py

### $ grep -n ^branch_numbering .specify/extensions/git/git-config.yml
5:branch_numbering: sequential
### (salida: 0)

### $ grep -n numbering .specify/init-options.json
5:  "feature_numbering": "sequential",
### (salida: 0)
### $ cat .specify/extensions.yml (hasta before_clarify)
installed:
- git
settings:
  auto_execute_hooks: true
hooks:
  before_constitution:
  - extension: git
    command: speckit.git.initialize
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.initialize?
    description: Initialize Git repository before constitution setup
    condition: null
  before_specify:
  - extension: git
    command: speckit.git.feature
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.feature?
    description: Create feature branch before specification
    condition: null
  before_clarify:

### $ git log --oneline
cb729fd specify extension add git (secuencial)
edadc63 El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución
### (salida: 0)

### $ git clone -q $W/reparto/secuencial/remoto.git clon-a
### (salida: 0)

### $ git clone -q $W/reparto/secuencial/remoto.git clon-b
### (salida: 0)

### clon-a $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run  --short-name alta-tramo "Dar de alta un tramo con su superficie"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"001-alta-tramo","FEATURE_NUM":"001","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

### clon-b $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run  --short-name alta-bacheo "Dar de alta un bacheo sobre un tramo"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"001-alta-bacheo","FEATURE_NUM":"001","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

################ EJ-N14.6 (b), modo «timestamp»

### $ git init -q --bare -b main remoto.git
### (salida: 0)
cbb0ddd El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución

### $ specify extension add git

✓ Extension installed successfully!

Git Branching Workflow (v1.0.11)
  Feature branch creation, numbering (sequential/timestamp), templating, validation, and Git remote detection

Provided commands:
  • speckit-git-feature - Create a feature branch with sequential or timestamp numbering and optional templates
  • speckit-git-validate - Validate current branch follows feature branch naming conventions
  • speckit-git-remote - Detect Git remote URL for GitHub integration
  • speckit-git-initialize - Initialize a Git repository with an initial commit
  • speckit-git-commit - Auto-commit changes after a Spec Kit command completes

Config files already exist (preserved): git-config.yml
### (salida: 0)
### archivos nuevos (comm -13 antes después)
.claude/skills/speckit-git-commit/SKILL.md
.claude/skills/speckit-git-feature/SKILL.md
.claude/skills/speckit-git-initialize/SKILL.md
.claude/skills/speckit-git-remote/SKILL.md
.claude/skills/speckit-git-validate/SKILL.md
.specify/extensions.yml
.specify/extensions/.registry
.specify/extensions/git/README.md
.specify/extensions/git/commands/speckit.git.commit.md
.specify/extensions/git/commands/speckit.git.feature.md
.specify/extensions/git/commands/speckit.git.initialize.md
.specify/extensions/git/commands/speckit.git.remote.md
.specify/extensions/git/commands/speckit.git.validate.md
.specify/extensions/git/config-template.yml
.specify/extensions/git/extension.yml
.specify/extensions/git/git-config.yml
.specify/extensions/git/scripts/bash/auto-commit.sh
.specify/extensions/git/scripts/bash/create-new-feature-branch.sh
.specify/extensions/git/scripts/bash/git-common.sh
.specify/extensions/git/scripts/bash/initialize-repo.sh
.specify/extensions/git/scripts/powershell/auto-commit.ps1
.specify/extensions/git/scripts/powershell/create-new-feature-branch.ps1
.specify/extensions/git/scripts/powershell/git-common.ps1
.specify/extensions/git/scripts/powershell/initialize-repo.ps1
.specify/extensions/git/scripts/python/auto_commit.py
.specify/extensions/git/scripts/python/create_new_feature_branch.py
.specify/extensions/git/scripts/python/git_common.py
.specify/extensions/git/scripts/python/initialize_repo.py
### $ sed -i 's/^branch_numbering: sequential/branch_numbering: timestamp/' .specify/extensions/git/git-config.yml

### $ grep -n ^branch_numbering .specify/extensions/git/git-config.yml
5:branch_numbering: timestamp
### (salida: 0)

### $ grep -n numbering .specify/init-options.json
5:  "feature_numbering": "sequential",
### (salida: 0)
### $ cat .specify/extensions.yml (hasta before_clarify)
installed:
- git
settings:
  auto_execute_hooks: true
hooks:
  before_constitution:
  - extension: git
    command: speckit.git.initialize
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.initialize?
    description: Initialize Git repository before constitution setup
    condition: null
  before_specify:
  - extension: git
    command: speckit.git.feature
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.feature?
    description: Create feature branch before specification
    condition: null
  before_clarify:

### $ git log --oneline
7ae6835 specify extension add git (timestamp)
cbb0ddd El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución
### (salida: 0)

### $ git clone -q $W/reparto/timestamp/remoto.git clon-a
### (salida: 0)

### $ git clone -q $W/reparto/timestamp/remoto.git clon-b
### (salida: 0)

### clon-a $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run --timestamp --short-name alta-tramo "Dar de alta un tramo con su superficie"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"20261210-040156-alta-tramo","FEATURE_NUM":"20261210-040156","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

### clon-b $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run --timestamp --short-name alta-bacheo "Dar de alta un bacheo sobre un tramo"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"20261210-040158-alta-bacheo","FEATURE_NUM":"20261210-040158","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

################ EJ-N14.6 (b), modo «timestamp-ambos»

### $ git init -q --bare -b main remoto.git
### (salida: 0)
2e10c07 El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución

### $ specify extension add git

✓ Extension installed successfully!

Git Branching Workflow (v1.0.11)
  Feature branch creation, numbering (sequential/timestamp), templating, validation, and Git remote detection

Provided commands:
  • speckit-git-feature - Create a feature branch with sequential or timestamp numbering and optional templates
  • speckit-git-validate - Validate current branch follows feature branch naming conventions
  • speckit-git-remote - Detect Git remote URL for GitHub integration
  • speckit-git-initialize - Initialize a Git repository with an initial commit
  • speckit-git-commit - Auto-commit changes after a Spec Kit command completes

Config files already exist (preserved): git-config.yml
### (salida: 0)
### archivos nuevos (comm -13 antes después)
.claude/skills/speckit-git-commit/SKILL.md
.claude/skills/speckit-git-feature/SKILL.md
.claude/skills/speckit-git-initialize/SKILL.md
.claude/skills/speckit-git-remote/SKILL.md
.claude/skills/speckit-git-validate/SKILL.md
.specify/extensions.yml
.specify/extensions/.registry
.specify/extensions/git/README.md
.specify/extensions/git/commands/speckit.git.commit.md
.specify/extensions/git/commands/speckit.git.feature.md
.specify/extensions/git/commands/speckit.git.initialize.md
.specify/extensions/git/commands/speckit.git.remote.md
.specify/extensions/git/commands/speckit.git.validate.md
.specify/extensions/git/config-template.yml
.specify/extensions/git/extension.yml
.specify/extensions/git/git-config.yml
.specify/extensions/git/scripts/bash/auto-commit.sh
.specify/extensions/git/scripts/bash/create-new-feature-branch.sh
.specify/extensions/git/scripts/bash/git-common.sh
.specify/extensions/git/scripts/bash/initialize-repo.sh
.specify/extensions/git/scripts/powershell/auto-commit.ps1
.specify/extensions/git/scripts/powershell/create-new-feature-branch.ps1
.specify/extensions/git/scripts/powershell/git-common.ps1
.specify/extensions/git/scripts/powershell/initialize-repo.ps1
.specify/extensions/git/scripts/python/auto_commit.py
.specify/extensions/git/scripts/python/create_new_feature_branch.py
.specify/extensions/git/scripts/python/git_common.py
.specify/extensions/git/scripts/python/initialize_repo.py
### $ sed -i 's/^branch_numbering: sequential/branch_numbering: timestamp/' .specify/extensions/git/git-config.yml
### $ sed -i 's/"feature_numbering": "sequential"/"feature_numbering": "timestamp"/' .specify/init-options.json

### $ grep -n ^branch_numbering .specify/extensions/git/git-config.yml
5:branch_numbering: timestamp
### (salida: 0)

### $ grep -n numbering .specify/init-options.json
5:  "feature_numbering": "timestamp",
### (salida: 0)
### $ cat .specify/extensions.yml (hasta before_clarify)
installed:
- git
settings:
  auto_execute_hooks: true
hooks:
  before_constitution:
  - extension: git
    command: speckit.git.initialize
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.initialize?
    description: Initialize Git repository before constitution setup
    condition: null
  before_specify:
  - extension: git
    command: speckit.git.feature
    enabled: true
    optional: false
    priority: 10
    prompt: Execute speckit.git.feature?
    description: Create feature branch before specification
    condition: null
  before_clarify:

### $ git log --oneline
267168e specify extension add git (timestamp-ambos)
2e10c07 El repositorio de EJ-N8.5: el esqueleto con Spec Kit y la constitución
### (salida: 0)

### $ git clone -q $W/reparto/timestamp-ambos/remoto.git clon-a
### (salida: 0)

### $ git clone -q $W/reparto/timestamp-ambos/remoto.git clon-b
### (salida: 0)

### clon-a $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run --timestamp --short-name alta-tramo "Dar de alta un tramo con su superficie"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"20261210-040203-alta-tramo","FEATURE_NUM":"20261210-040203","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

### clon-b $ .specify/extensions/git/scripts/bash/create-new-feature-branch.sh --json --dry-run --timestamp --short-name alta-bacheo "Dar de alta un bacheo sobre un tramo"   (ensayo en seco: calcula el nombre y no crea la rama)
{"BRANCH_NAME":"20261210-040205-alta-bacheo","FEATURE_NUM":"20261210-040205","DRY_RUN":true}
### (salida: 0)

### $ git branch -a
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
### (salida: 0)

### fecha de cierre: 2026-12-10T04:02:05Z
### salida del guion: 0
```

### 5.3 Las seis sesiones

| Modo | Clon | Salida | Duración | Vueltas del agente | Órdenes negadas | Sesión, entera |
| --- | --- | --- | --- | --- | --- | --- |
| secuencial | clon-a | 0 | 65 s | 12 | 1 | `numeracion/sesiones/secuencial-clon-a.txt` |
| secuencial | clon-b | 0 | 68 s | 11 | 1 | `numeracion/sesiones/secuencial-clon-b.txt` |
| timestamp | clon-a | 0 | 82 s | 14 | 1 | `numeracion/sesiones/timestamp-clon-a.txt` |
| timestamp | clon-b | 0 | 71 s | 12 | 1 | `numeracion/sesiones/timestamp-clon-b.txt` |
| timestamp-ambos | clon-a | 0 | 65 s | 10 | 0 | `numeracion/sesiones/timestamp-ambos-clon-a.txt` |
| timestamp-ambos | clon-b | 0 | 76 s | 11 | 0 | `numeracion/sesiones/timestamp-ambos-clon-b.txt` |

Las sesiones se pasaron a texto como las de EJ-N14.4: la raíz del clon se escribe relativa y cada entrada y resultado de herramienta se corta a 400 caracteres. En `numeracion/sesiones/secuencial-clon-b.txt`, la carpeta temporal del sistema donde el agente dejó un archivo intermedio se escribe `<tmp>`. La carpeta de la spec de cada clon, como la dejó el agente, está en `numeracion/<modo>/clon-<a|b>/specs/`.

### 5.4 La medición, completa

```text
### fecha: 2026-12-10T04:09:00Z
### $ git --version
git version 2.47.3

################ secuencial/clon-a
### $ git -C secuencial/clon-a branch --format='%(refname:short)'
001-registrar-tramo
main
### $ git -C secuencial/clon-a branch --show-current
001-registrar-tramo
### $ ls secuencial/clon-a/specs
001-registrar-tramo
### $ cat secuencial/clon-a/.specify/feature.json
{
  "feature_directory": "specs/001-registrar-tramo"
}

### $ grep -n 'Feature Branch' secuencial/clon-a/specs/*/spec.md
3:**Feature Branch**: `001-registrar-tramo`
### $ git -C secuencial/clon-a status --short
?? specs/
### $ git -C secuencial/clon-a ls-remote origin
cb729fde2173febe3d55d7c56562747918e3fd78	HEAD
cb729fde2173febe3d55d7c56562747918e3fd78	refs/heads/main

################ secuencial/clon-b
### $ git -C secuencial/clon-b branch --format='%(refname:short)'
001-registrar-bacheo-tramo
main
### $ git -C secuencial/clon-b branch --show-current
001-registrar-bacheo-tramo
### $ ls secuencial/clon-b/specs
001-registrar-bacheo-tramo
### $ cat secuencial/clon-b/.specify/feature.json
{
  "feature_directory": "specs/001-registrar-bacheo-tramo"
}

### $ grep -n 'Feature Branch' secuencial/clon-b/specs/*/spec.md
3:**Feature Branch**: `001-registrar-bacheo-tramo`
### $ git -C secuencial/clon-b status --short
?? specs/
### $ git -C secuencial/clon-b ls-remote origin
cb729fde2173febe3d55d7c56562747918e3fd78	HEAD
cb729fde2173febe3d55d7c56562747918e3fd78	refs/heads/main

################ timestamp/clon-a
### $ git -C timestamp/clon-a branch --format='%(refname:short)'
20261210-010324-registro-tramo
main
### $ git -C timestamp/clon-a branch --show-current
20261210-010324-registro-tramo
### $ ls timestamp/clon-a/specs
001-registro-tramo
### $ cat timestamp/clon-a/.specify/feature.json
{
  "feature_directory": "specs/001-registro-tramo"
}

### $ grep -n 'Feature Branch' timestamp/clon-a/specs/*/spec.md
3:**Feature Branch**: `20261210-010324-registro-tramo`
### $ git -C timestamp/clon-a status --short
?? specs/
### $ git -C timestamp/clon-a ls-remote origin
7ae683517814c83f7406d45d301d096e4c82511f	HEAD
7ae683517814c83f7406d45d301d096e4c82511f	refs/heads/main

################ timestamp/clon-b
### $ git -C timestamp/clon-b branch --format='%(refname:short)'
20261210-010449-registrar-bacheo
main
### $ git -C timestamp/clon-b branch --show-current
20261210-010449-registrar-bacheo
### $ ls timestamp/clon-b/specs
001-registrar-bacheo
### $ cat timestamp/clon-b/.specify/feature.json
{
  "feature_directory": "specs/001-registrar-bacheo"
}

### $ grep -n 'Feature Branch' timestamp/clon-b/specs/*/spec.md
3:**Feature Branch**: `20261210-010449-registrar-bacheo`
### $ git -C timestamp/clon-b status --short
?? specs/
### $ git -C timestamp/clon-b ls-remote origin
7ae683517814c83f7406d45d301d096e4c82511f	HEAD
7ae683517814c83f7406d45d301d096e4c82511f	refs/heads/main

################ timestamp-ambos/clon-a
### $ git -C timestamp-ambos/clon-a branch --format='%(refname:short)'
20261210-010322-registro-tramo
main
### $ git -C timestamp-ambos/clon-a branch --show-current
20261210-010322-registro-tramo
### $ ls timestamp-ambos/clon-a/specs
20261210-010322-registro-tramo
### $ cat timestamp-ambos/clon-a/.specify/feature.json
{
  "feature_directory": "specs/20261210-010322-registro-tramo"
}

### $ grep -n 'Feature Branch' timestamp-ambos/clon-a/specs/*/spec.md
3:**Feature Branch**: `20261210-010322-registro-tramo`
### $ git -C timestamp-ambos/clon-a status --short
?? specs/
### $ git -C timestamp-ambos/clon-a ls-remote origin
267168e9f48006b87d1e012a5e92e395cf405100	HEAD
267168e9f48006b87d1e012a5e92e395cf405100	refs/heads/main

################ timestamp-ambos/clon-b
### $ git -C timestamp-ambos/clon-b branch --format='%(refname:short)'
20261210-010430-registrar-bacheo-tramo
main
### $ git -C timestamp-ambos/clon-b branch --show-current
20261210-010430-registrar-bacheo-tramo
### $ ls timestamp-ambos/clon-b/specs
20261210-010430-registrar-bacheo-tramo
### $ cat timestamp-ambos/clon-b/.specify/feature.json
{
  "feature_directory": "specs/20261210-010430-registrar-bacheo-tramo"
}

### $ grep -n 'Feature Branch' timestamp-ambos/clon-b/specs/*/spec.md
3:**Feature Branch**: `20261210-010430-registrar-bacheo-tramo`
### $ git -C timestamp-ambos/clon-b status --short
?? specs/
### $ git -C timestamp-ambos/clon-b ls-remote origin
267168e9f48006b87d1e012a5e92e395cf405100	HEAD
267168e9f48006b87d1e012a5e92e395cf405100	refs/heads/main
```

### 5.5 Lo que se ve

| Modo | Carpeta en clon-a | Carpeta en clon-b | Rama en clon-a | Rama en clon-b |
| --- | --- | --- | --- | --- |
| secuencial | `001-registrar-tramo` | `001-registrar-bacheo-tramo` | `001-registrar-tramo` | `001-registrar-bacheo-tramo` |
| timestamp | `001-registro-tramo` | `001-registrar-bacheo` | `20261210-010324-registro-tramo` | `20261210-010449-registrar-bacheo` |
| timestamp-ambos | `20261210-010322-registro-tramo` | `20261210-010430-registrar-bacheo-tramo` | `20261210-010322-registro-tramo` | `20261210-010430-registrar-bacheo-tramo` |

- **Secuencial: los dos reciben el `001`,** en la carpeta y en la rama. Los nombres completos difieren por la parte corta, que eligió el agente.
- **Con `timestamp` sólo en la rama, las ramas dejan de compartir número y las carpetas no:** las dos siguen en `001`. Además, en cada clon la rama ya no se llama como la carpeta (`.specify/feature.json` apunta a `specs/001-…`, y la línea «Feature Branch» de `spec.md` nombra la rama por fecha y hora).
- **Con `timestamp` en los dos lugares, carpeta y rama llevan el mismo número, y los dos clones, números distintos.**
- **La rama la crea el guion de la extensión `git`; la carpeta, el agente.** En las seis sesiones el agente corre `create-new-feature-branch.sh --json [--timestamp] --short-name …` y recibe el nombre de la rama; la carpeta la crea él mismo (`mkdir -p specs/…` o escribiendo `spec.md`), con el número que deduce de `specs/` y de `feature_numbering`.
- **La hora de la rama es la del reloj de la máquina:** en seco, dentro del contenedor (UTC), dio `20261210-0401…`; en las sesiones, en el host (UTC−3), `20261210-0103…`.
- **Nadie subió nada:** en los seis clones el remoto tiene sólo `main` (`git ls-remote origin`).

### 5.6 Lo que esta corrida no dice

- **Qué pasa al fusionar dos carpetas con el mismo número.** No se fusionó nada.
- **Si dos specs abiertas en el mismo segundo chocan con `timestamp`.** Las de esta corrida se abrieron con más de un minuto de diferencia.
- **Si otro agente u otro modelo numera igual la carpeta.** La numera el agente: otra corrida puede dar otra cosa.
- **El caso con `push` de la rama antes de abrir la otra spec** (el acuerdo 1 de T-N14.5.2): no se corrió.

## 6. Parte (a), otra vez: E1 con dos personas que revisan

**Qué cambió.** El alta de tramo (E1) toca el esquema de tramos. Con la regla de T-N14.6.3 (un cambio de esquema lo revisan dos personas, una de ellas el referente del tema), la fila de E1 en `reparto.md` dice ahora «Revisa: Bruno y Carla». `comprobar.py` miraba la celda entera contra el dueño: con dos nombres, una tabla con «Revisa: Ana y Bruno» en la spec de Ana pasaba la regla D. Ahora mira cada persona de la celda. `reparto-malo.md` no cambió.

**Herramientas:** Python 3.13.18 (imagen `python:3.13.18-slim`), sin paquetes, en un contenedor sin red, con la carpeta `Ejemplos/` montada sólo para lectura. **Fecha:** 2026-12-10.

**Las órdenes,** desde la carpeta del ejemplo: las dos de §2, una falla provocada (la fila de E1 con «Revisa: Ana y Bruno», en una copia fuera de la carpeta) y la cuenta de las tareas de E1.

```text
### fecha: 2026-12-10T09:01:38Z
### $ python3 --version
Python 3.13.18
### $ sha256sum reparto.md reparto-malo.md comprobar.py
2745ca6db0153dd7affbc5a605d43c03513613012a4c32d915a6a36026eaaebd  reparto.md
33247654a2b4586025206d17d02f9ceef9fa97ec15e26cdef951987bd7c73f01  reparto-malo.md
79d7bc03c1fe15e164c30f586d7150d005ecbf56e55661d8711cbda73c05c73f  comprobar.py
### $ python3 comprobar.py reparto.md
reparto: reparto.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  OK     specs/001-alta-tramo: la lleva Ana
  OK     specs/002-alta-bacheo: la lleva Bruno
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  OK     specs/002-alta-bacheo: issue padre #15
C. Una spec, una rama
  OK     specs/001-alta-tramo: rama 001-alta-tramo, con el nombre de su carpeta
  OK     specs/002-alta-bacheo: rama 002-alta-bacheo, con el nombre de su carpeta
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  OK     specs/001-alta-tramo: revisan Bruno y Carla, que no son quien la lleva
  AVISO  specs/002-alta-bacheo: todavía no tiene PR
  OK     specs/002-alta-bacheo: revisa Ana, que no es quien la lleva
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  OK     specs/002-alta-bacheo: espera a #12, que está en la tabla
F. Los issues de tarea
  OK     #18: T075, T076, de #12; lo toma Carla
  AVISO  #19: no dice qué tarea de tasks.md es
  AVISO  #19: no lo tomó nadie
G. Los números
  OK     5 números, y ninguno nombra dos cosas distintas
resultado: 0 faltas, 3 avisos
### código de salida: 0
### $ python3 comprobar.py reparto-malo.md
reparto: reparto-malo.md
  specs: 2   issues de tarea: 2
A. Una spec, un dueño
  FALTA  specs/001-alta-tramo: el dueño es «Ana y Carla», y tiene que ser una sola persona
  FALTA  specs/002-alta-bacheo: el dueño es «el equipo», y tiene que ser una sola persona
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  FALTA  specs/002-alta-bacheo: no tiene issue padre («—»)
C. Una spec, una rama
  AVISO  specs/001-alta-tramo: la rama «desarrollo» no se llama como la carpeta «001-alta-tramo»
  AVISO  specs/002-alta-bacheo: la rama «desarrollo» no se llama como la carpeta «002-alta-bacheo»
  FALTA  la rama «desarrollo» está en más de una spec
D. Una spec, un PR, que revisa otra persona
  OK     specs/001-alta-tramo: PR #24
  FALTA  specs/001-alta-tramo: revisa Ana, que figura como quien la lleva
  OK     specs/002-alta-bacheo: PR #24
  OK     specs/002-alta-bacheo: revisa Bruno, que no es quien la lleva
  FALTA  el PR #24 está en más de una spec
E. Lo que espera a otra spec
  OK     specs/001-alta-tramo: no espera a ninguna
  FALTA  specs/002-alta-bacheo: espera a #40, que no es el issue padre de ninguna spec de la tabla
F. Los issues de tarea
  AVISO  #18: lo toma Ana, que ya lleva la spec: esa tarea no necesita un issue
  FALTA  #24: cuelga de #31, que no es el issue padre de ninguna spec de la tabla
G. Los números
  FALTA  #24 es a la vez PR e issue de tarea: en GitHub, issues y PR comparten la numeración
resultado: 9 faltas, 3 avisos
### código de salida: 1
### falla provocada: la fila de E1 con «Revisa: Ana y Bruno» (la dueña entre quienes revisan)
### $ sed "s/| #24 | Bruno y Carla |/| #24 | Ana y Bruno |/" reparto.md > /tmp/reparto-dueña-revisa.md
### $ python3 comprobar.py /tmp/reparto-dueña-revisa.md | grep -E "^D\.|001-alta-tramo: (revisa|revisan)|^resultado"
D. Una spec, un PR, que revisa otra persona
  FALTA  specs/001-alta-tramo: revisan Ana y Bruno, y Ana figura como quien la lleva
resultado: 1 faltas, 3 avisos
### código de salida: 1
### $ grep -c "^- \[ \] T[0-9]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md
80
```

**Qué dice.**
- `reparto.md` sigue sin faltas y con los tres avisos de §4. La regla D dice ahora «revisan Bruno y Carla, que no son quien la lleva».
- `reparto-malo.md` da lo mismo que en §3: nueve faltas y tres avisos, salida 1.
- **La falla provocada:** con la dueña entre quienes revisan, la regla D da una falta y la orden sale con 1. La versión anterior comparaba la celda entera contra el dueño, y «Ana y Bruno» no es «Ana»: esa fila pasaba como «OK».
- **Lo que no dice:** si la segunda persona es el referente del tema, ni si el cambio toca de verdad el esquema. La tabla no tiene esas columnas; las dos cosas se miran al repartir (T-N14.6.3). Tampoco avisa que Carla revisa un PR que lleva dos tareas suyas (el issue `#18`).
