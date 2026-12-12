# EJ-N11.15 · Salida

Las dos skills pasan el verificador de forma de EJ-N11.8, y la CLI `skills` 1.9.1 las instala en el proyecto para Claude Code y Codex: una copia en `.agents/skills/` y un enlace en `.claude/skills/`. La skill de `falla/`, con la `description` sin comillas, pasa el verificador de forma pero la CLI la rechaza por YAML inválido. En el contraste, la skill de EJ-N11.8 y las 26 skills que deja BMad Method 7.2.1 pasan el mismo verificador. No se usó ningún modelo.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:53 y 10:55 (hora de Argentina). El contenedor imprime la hora en UTC.
- **Verificador:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18; sin paquetes. `../07-Skill-Del-Caso/verificar_skill.py`, sin cambios.
- **CLI:** `node:26.14.0-slim`, `node@sha256:0266f6c9d930c7e62881a56f737231ea23fc02b0e96703da0784a09032f71389`; Node 26.14.0; `skills` 1.9.1 (npm, con `npx`). Sin `git`.
- **Las skills de BMad Method:** las de `.claude/skills/` que dejó la instalación de EJ-N11.13, montadas en sólo lectura.
- **Proyecto para la CLI:** una copia de `../00-Comun/` en `/tmp/asistente-inspeccion`.
- **Cómo:** la carpeta `04-Agentes/` montada en sólo lectura en `/ej`, y las órdenes de abajo, una tras otra, dentro de cada contenedor, con `--user` de quien corre y `HOME=/tmp`. Docker 29.10.1. Las órdenes para reproducirlo están en el README, «Cómo se corre».

## Resultado

| Qué | Resultado |
| --- | --- |
| `consultar-bacheos` y `registrar-bacheo`, con el verificador | PASA las dos, 0 errores. `description`: 344 y 385 caracteres de 1.024. Cuerpo: 25 y 30 líneas |
| `falla/consultar-bacheos`, con el verificador | PASA, 0 errores: el verificador no ve el YAML inválido |
| `redactar-historia-de-usuario` (EJ-N11.8), con el verificador | PASA, 0 errores |
| Las 26 skills de BMad Method 7.2.1, con el verificador | Pasan 26, no pasa ninguna; el verificador sale con 0 |
| `skills add … --list` | Encuentra las 2 skills |
| `skills add … --skill '*' --agent claude-code codex -y` | Sale con 0. Copia las dos en `.agents/skills/` («universal: Codex») y crea dos enlaces en `.claude/skills/` («symlinked: Claude Code»). Las copias son iguales a las carpetas de origen (`diff -r`) |
| `skills add` con `falla/` (falla provocada 1) | Sale con 1: «YAML parse error: Nested mappings are not allowed in compact mappings at line 2, column 14», y «No valid skills found» |
| `skills add` con la falla de EJ-N11.8 (falla provocada 2) | Sale con 1: «missing required frontmatter field(s): description» |
| Una válida y una inválida juntas (corrida anterior) | Sale con 0: instala la válida y saltea la otra con un aviso |
| `skills add ../07-Skill-Del-Caso --list` (la skill de EJ-N11.8) | Sale con 0: «Found 1 skill», `redactar-historia-de-usuario`, con su `description` |

## Salida completa: el verificador

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin.

````text
2026-12-09T13:55:06+00:00
$ python --version
Python 3.13.18
[rc=0]

$ ls -R
.:
consultar-bacheos
falla
registrar-bacheo

./consultar-bacheos:
SKILL.md

./falla:
consultar-bacheos

./falla/consultar-bacheos:
SKILL.md

./registrar-bacheo:
SKILL.md
references

./registrar-bacheo/references:
formato-del-registro.md
[rc=0]

$ python ../07-Skill-Del-Caso/verificar_skill.py consultar-bacheos registrar-bacheo
== consultar-bacheos
   name: consultar-bacheos
   description: 344 caracteres (máximo 1024)
   cuerpo: 25 líneas
   archivos: SKILL.md
   PASA (0 errores)
== registrar-bacheo
   name: registrar-bacheo
   description: 385 caracteres (máximo 1024)
   cuerpo: 30 líneas
   archivos: SKILL.md, references/formato-del-registro.md
   PASA (0 errores)
[rc=0]

== La skill de falla/: el verificador de forma la deja pasar
$ python ../07-Skill-Del-Caso/verificar_skill.py falla/consultar-bacheos
== falla/consultar-bacheos
   name: consultar-bacheos
   description: 344 caracteres (máximo 1024)
   cuerpo: 25 líneas
   archivos: SKILL.md
   PASA (0 errores)
[rc=0]

$ diff consultar-bacheos/SKILL.md falla/consultar-bacheos/SKILL.md
3c3
< description: "Responde qué bacheos tiene un tramo del inventario de activos viales, filtrados por estado (Detectado o Reparado), leyendo datos/inventario.json del proyecto. Usala cuando pregunten por los bacheos, baches o daños de pavimento de un tramo, por ejemplo «¿qué bacheos sin reparar tiene el tramo RN99990020?». Sólo lee: nunca cambia el inventario."
---
> description: Responde qué bacheos tiene un tramo del inventario de activos viales, filtrados por estado (Detectado o Reparado), leyendo datos/inventario.json del proyecto. Usala cuando pregunten por los bacheos, baches o daños de pavimento de un tramo, por ejemplo «¿qué bacheos sin reparar tiene el tramo RN99990020?». Sólo lee: nunca cambia el inventario.
[rc=1]

== Contraste: la skill de EJ-N11.8 contra la misma especificación
$ python ../07-Skill-Del-Caso/verificar_skill.py ../07-Skill-Del-Caso/redactar-historia-de-usuario
== ../07-Skill-Del-Caso/redactar-historia-de-usuario
   name: redactar-historia-de-usuario
   description: 379 caracteres (máximo 1024)
   cuerpo: 43 líneas
   archivos: SKILL.md, references/datos-del-caso.md
   PASA (0 errores)
[rc=0]

== Contraste: las 26 skills que dejó BMad Method 7.2.1 (EJ-N11.13) en .claude/skills
$ python /ej/07-Skill-Del-Caso/verificar_skill.py skills/* > /tmp/bmad.txt; echo "rc del verificador: $?"; echo "pasan: $(grep -c "PASA (0 errores)" /tmp/bmad.txt)"; echo "no pasan: $(grep -c "NO PASA" /tmp/bmad.txt)"
rc del verificador: 0
pasan: 26
no pasan: 0
[rc=0]

$ grep -E "^== |description:|PASA" /tmp/bmad.txt
== skills/bmad
   description: 644 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-advanced-elicitation
   description: 268 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-analyst
   description: 362 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-architect
   description: 497 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-dev
   description: 394 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-pm
   description: 213 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-po
   description: 831 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-agent-ux-designer
   description: 379 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-brainstorming
   description: 133 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-build
   description: 461 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-build-auto
   description: 175 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-code-review
   description: 168 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-customize
   description: 572 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-deep-recon
   description: 454 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-facilitate
   description: 172 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-forge-idea
   description: 352 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-ingest
   description: 236 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-party-mode
   description: 294 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-project-context
   description: 201 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-qa-generate-e2e-tests
   description: 316 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-retrospective
   description: 348 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-review
   description: 520 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-shard-pro
   description: 252 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmad-walkthrough
   description: 82 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmod-core-tools
   description: 48 caracteres (máximo 1024)
   PASA (0 errores)
== skills/bmod-method
   description: 48 caracteres (máximo 1024)
   PASA (0 errores)
[rc=0]

2026-12-09T13:55:06+00:00
````

## Salida completa: la CLI `skills`

Con el mismo formato. Se quitaron las secuencias de control de la terminal (colores y cursor), y el logotipo en letras grandes se reemplazó por una línea entre corchetes.

````text
2026-12-09T13:55:10+00:00
$ node --version
v26.14.0
[rc=0]

$ command -v git || echo "git: no está en la imagen"
git: no está en la imagen
[rc=0]

== Proyecto: una copia de 00-Comun en /tmp/asistente-inspeccion
$ npx --yes skills@1.9.1 --version
1.9.1
npm notice
npm notice New major version of npm available! 11.21.3 -> 12.2.3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]

$ npx --yes skills@1.9.1 add /ej/06-Agent-Skills --list

[logotipo en letras grandes, omitido]

┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/06-Agent-Skills
│
◇  Local path validated
│
◇  Found 2 skills

│
◇  Available Skills
│
│    consultar-bacheos
│
│      Responde qué bacheos tiene un tramo del inventario de activos viales, filtrados por estado (Detectado o Reparado), leyendo datos/inventario.json del proyecto. Usala cuando pregunten por los bacheos, baches o daños de pavimento de un tramo, por ejemplo «¿qué bacheos sin reparar tiene el tramo RN99990020?». Sólo lee: nunca cambia el inventario.
│
│    registrar-bacheo
│
│      Registra un bacheo nuevo en el inventario de activos viales (datos/inventario.json), con su tramo, progresiva, área, estado Detectado, fecha de alta y autor, después de validar las reglas del caso y de que la persona confirme. Usala cuando pidan anotar, cargar o registrar un bache o un bacheo sobre un tramo, por ejemplo «anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020».

│
└  Use --skill <name> to install specific skills

[rc=0]

$ npx --yes skills@1.9.1 add /ej/06-Agent-Skills --skill '*' --agent claude-code codex -y

[logotipo en letras grandes, omitido]

┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/06-Agent-Skills
│
◇  Local path validated
│
◇  Found 2 skills
│
●  Installing all 2 skills

│
◇  Installation Summary ────────────────────────────────────╮
│                                                           │
│  ~/asistente-inspeccion/.agents/skills/consultar-bacheos  │
│    universal: Codex                                       │
│    symlink → Claude Code                                  │
│                                                           │
│  ~/asistente-inspeccion/.agents/skills/registrar-bacheo   │
│    universal: Codex                                       │
│    symlink → Claude Code                                  │
│                                                           │
├───────────────────────────────────────────────────────────╯
│
◇  Installation complete

│
◇  Installed 2 skills ────────────────────────────────────────╮
│                                                             │
│  ✓ ~/asistente-inspeccion/.agents/skills/consultar-bacheos  │
│    universal: Codex                                         │
│    symlinked: Claude Code                                   │
│  ✓ ~/asistente-inspeccion/.agents/skills/registrar-bacheo   │
│    universal: Codex                                         │
│    symlinked: Claude Code                                   │
│                                                             │
├─────────────────────────────────────────────────────────────╯

│
└  Done!  Review skills before use; they run with full agent permissions.

[rc=0]

$ find . -path ./datos -prune -o -path ./referencia -prune -o -path ./falla -prune -o -print | sort
.
./.agents
./.agents/skills
./.agents/skills/consultar-bacheos
./.agents/skills/consultar-bacheos/SKILL.md
./.agents/skills/registrar-bacheo
./.agents/skills/registrar-bacheo/SKILL.md
./.agents/skills/registrar-bacheo/references
./.agents/skills/registrar-bacheo/references/formato-del-registro.md
./.claude
./.claude/skills
./.claude/skills/consultar-bacheos
./.claude/skills/registrar-bacheo
./ENUNCIADO.md
./README.md
./SALIDA.md
./skills-lock.json
./verificar.py
[rc=0]

$ ls -la .claude/skills .agents/skills
.agents/skills:
total 16
drwxr-xr-x 4 node node 4096 Dec  9 13:55 .
drwxr-xr-x 3 node node 4096 Dec  9 13:55 ..
drwxr-xr-x 2 node node 4096 Dec  9 13:55 consultar-bacheos
drwxr-xr-x 3 node node 4096 Dec  9 13:55 registrar-bacheo

.claude/skills:
total 8
drwxr-xr-x 2 node node 4096 Dec  9 13:55 .
drwxr-xr-x 3 node node 4096 Dec  9 13:55 ..
lrwxrwxrwx 1 node node   38 Dec  9 13:55 consultar-bacheos -> ../../.agents/skills/consultar-bacheos
lrwxrwxrwx 1 node node   37 Dec  9 13:55 registrar-bacheo -> ../../.agents/skills/registrar-bacheo
[rc=0]

$ cat skills-lock.json
{
  "version": 2,
  "skills": {
    "consultar-bacheos": {
      "source": "../../ej/06-Agent-Skills",
      "sourceType": "local",
      "computedHash": "5921fb84e41ff86c4f6c21c90395575a13fae910053a5f166a00cad20933e84d"
    },
    "registrar-bacheo": {
      "source": "../../ej/06-Agent-Skills",
      "sourceType": "local",
      "computedHash": "3a23ddef2fda968d4f157929dd6e34de16465ad7b99d67b07209559c219d2aaf"
    }
  }
}
[rc=0]

$ npx --yes skills@1.9.1 list
Project Skills

consultar-bacheos ~/asistente-inspeccion/.agents/skills/consultar-bacheos
  Agents: Claude Code  Source: /ej/06-Agent-Skills
registrar-bacheo  ~/asistente-inspeccion/.agents/skills/registrar-bacheo
  Agents: Claude Code  Source: /ej/06-Agent-Skills

[rc=0]

$ diff -r .agents/skills/consultar-bacheos /ej/06-Agent-Skills/consultar-bacheos && diff -r .agents/skills/registrar-bacheo /ej/06-Agent-Skills/registrar-bacheo && echo "iguales a las carpetas de origen"
iguales a las carpetas de origen
[rc=0]

== Falla provocada 1: la descripción sin comillas, con «: » adentro (falla/consultar-bacheos)
$ npx --yes skills@1.9.1 add /ej/06-Agent-Skills/falla --list

[logotipo en letras grandes, omitido]

┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/06-Agent-Skills/falla
│
◇  Local path validated
│
[SKILLS_SKILL_SKIPPED] ⚠ Skipped /ej/06-Agent-Skills/falla/consultar-bacheos/SKILL.md — YAML parse error: Nested mappings are not allowed in compact mappings at line 2, column 14:

description: Responde qué bacheos tiene un tramo del inventario de activos vial…
             ^

◇  No skills found
│
└  [SKILLS_NO_VALID_SKILLS] No valid skills found. Skills require a SKILL.md with name and description.

[rc=1]

== Falla provocada 2: la skill sin descripción de EJ-N11.8
$ npx --yes skills@1.9.1 add /ej/07-Skill-Del-Caso/falla --skill '*' --agent claude-code codex -y

[logotipo en letras grandes, omitido]

┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/07-Skill-Del-Caso/falla
│
◇  Local path validated
│
[SKILLS_SKILL_SKIPPED] ⚠ Skipped /ej/07-Skill-Del-Caso/falla/redactar-historia/SKILL.md — missing required frontmatter field(s): description
◇  No skills found
│
└  [SKILLS_NO_VALID_SKILLS] No valid skills found. Skills require a SKILL.md with name and description.

[rc=1]

$ ls .agents/skills .claude/skills
.agents/skills:
consultar-bacheos
registrar-bacheo

.claude/skills:
consultar-bacheos
registrar-bacheo
[rc=0]

2026-12-09T13:55:14+00:00
````

## Una válida y una inválida juntas

Esta corrida es anterior a la corrección de `consultar-bacheos`: su `description` todavía iba sin comillas (como la de `falla/` ahora) y estaba al lado de `registrar-bacheo`. Mismo contenedor y mismas versiones; empezó a las 13:53:56 UTC. Es el tramo de la orden de instalación y la lista de archivos que quedó; el resto de esa corrida repite lo de arriba. La orden se imprimió sin las comillas de `'*'`: se corrió con `--skill '*'`, como las de arriba.

````text
$ npx --yes skills@1.9.1 add /ej/06-Agent-Skills --skill * --agent claude-code codex -y

[logotipo en letras grandes, omitido]

┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/06-Agent-Skills
│
◇  Local path validated
│
[SKILLS_SKILL_SKIPPED] ⚠ Skipped /ej/06-Agent-Skills/consultar-bacheos/SKILL.md — YAML parse error: Nested mappings are not allowed in compact mappings at line 2, column 14:

description: Responde qué bacheos tiene un tramo del inventario de activos vial…
             ^

◇  Found 1 skill
│
●  Skill: registrar-bacheo
│
│  Registra un bacheo nuevo en el inventario de activos viales (datos/inventario.json), con su tramo, progresiva, área, estado Detectado, fecha de alta y autor, después de validar las reglas del caso y de que la persona confirme. Usala cuando pidan anotar, cargar o registrar un bache o un bacheo sobre un tramo, por ejemplo «anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020».

│
◇  Installation Summary ───────────────────────────────────╮
│                                                          │
│  ~/asistente-inspeccion/.agents/skills/registrar-bacheo  │
│    universal: Codex                                      │
│    symlink → Claude Code                                 │
│                                                          │
├──────────────────────────────────────────────────────────╯
│
◇  Installation complete

│
◇  Installed 1 skill ────────────────────────────────────────╮
│                                                            │
│  ✓ ~/asistente-inspeccion/.agents/skills/registrar-bacheo  │
│    universal: Codex                                        │
│    symlinked: Claude Code                                  │
│                                                            │
├────────────────────────────────────────────────────────────╯

│
└  Done!  Review skills before use; they run with full agent permissions.

[rc=0]

$ find . -path ./datos -prune -o -path ./referencia -prune -o -path ./falla -prune -o -print | sort
.
./.agents
./.agents/skills
./.agents/skills/registrar-bacheo
./.agents/skills/registrar-bacheo/SKILL.md
./.agents/skills/registrar-bacheo/references
./.agents/skills/registrar-bacheo/references/formato-del-registro.md
./.claude
./.claude/skills
./.claude/skills/registrar-bacheo
./ENUNCIADO.md
./README.md
./SALIDA.md
./skills-lock.json
./verificar.py
[rc=0]
````

## La skill de EJ-N11.8 con la CLI

La CLI `skills` 1.9.1 sobre la carpeta de EJ-N11.8, con `--list`, que lista y no instala. Mismo contenedor y mismas versiones que arriba (`node:26.14.0-slim`, `skills` 1.9.1); 2026-12-09, a las 20:27 (hora de Argentina). Desde esta carpeta:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -w /tmp -v "$PWD/..":/ej:ro node:26.14.0-slim \
  npx --yes skills@1.9.1 add /ej/07-Skill-Del-Caso --list
```

Se quitaron las secuencias de control de la terminal y el logotipo en letras grandes.

````text
┌   skills
│
│  Tip: use the --yes (-y) and --global (-g) flags to install without prompts.
│
◇  Source: /ej/07-Skill-Del-Caso
│
◇  Local path validated
│
◇  Found 1 skill
│
◇  Available Skills
│
│    redactar-historia-de-usuario
│
│      Redacta una historia de usuario del caso de activos viales, «Como <actor>, quiero <acción>, para <resultado>», con sus criterios de aceptación en la forma «dado, cuando, entonces», a partir de un pedido escrito en palabras comunes. Usala cuando alguien pida escribir, completar o revisar una historia de usuario o sus criterios de aceptación sobre zonas, rutas, tramos o bacheos.

│
└  Use --skill <name> to install specific skills

npm notice
npm notice New major version of npm available! 11.21.3 -> 12.2.3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
[rc=0]
````

La CLI lee el encabezado de la skill de EJ-N11.8 y la ofrece para instalar. No se instaló: la orden es la de listar.

## Lo que no se comprobó

- Que un agente de código siga las skills y resuelva las dos tareas del ejemplo común: pide un modelo.
- Si la CLI `skills` rechaza un `name` distinto del nombre de la carpeta, o un `name` con mayúsculas: la falla de EJ-N11.8 tiene esos errores, pero la CLI corta antes, por la `description` que falta.
