# EJ-N11.15 · Agent Skills: el asistente de inspección como dos skills

**Qué demuestra.** Cómo se empaqueta una capacidad para que la usen distintos agentes de código: las dos tareas del ejemplo común (`../00-Comun/ENUNCIADO.md`) escritas como dos skills con el formato de la especificación abierta de Agent Skills (https://agentskills.io/specification, consultada el 2026-12-09). Una skill es una carpeta con un `SKILL.md`; aquí hay una por tarea. Consultar y registrar son **instrucciones que el agente lee**, no funciones que el agente llama. Todos los datos son ILUSTRATIVOS.

**Tema.** T-N11.5.3 (Agent Skills), en el capítulo U-N11.5. EJ-N11.8 (`../07-Skill-Del-Caso/`) es la primera skill del caso; aquí se contrasta con la misma especificación, junto con las 26 skills que deja BMad Method (EJ-N11.13).

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `consultar-bacheos/SKILL.md` | La tarea 1: responder qué bacheos tiene un tramo, filtrados por estado. Sólo lee |
| `registrar-bacheo/SKILL.md` | La tarea 2: validar, pedir confirmación y agregar un bacheo al inventario |
| `registrar-bacheo/references/formato-del-registro.md` | El formato del registro y las reglas. El agente lo lee sólo cuando usa la skill |
| `falla/consultar-bacheos/SKILL.md` | La skill de consultar con un solo cambio: la `description` sin comillas. Es YAML inválido |
| `SALIDA.md` | Las órdenes y lo que imprimieron |

## Cómo se corre

**1. La forma, con el verificador de EJ-N11.8.** Desde esta carpeta, con Docker:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD/..":/ej:ro -w /ej/06-Agent-Skills python:3.13.18-slim \
  python ../07-Skill-Del-Caso/verificar_skill.py consultar-bacheos registrar-bacheo
```

**2. La instalación para dos agentes de código, con la CLI `skills`.** Es la 1.9.1, la misma que usa por dentro `bmad-method` 7.2.1 (EJ-N11.13). En un proyecto propio, con Node 22.20 o más:

```bash
npx skills@1.9.1 add <ruta>/06-Agent-Skills --skill '*' --agent claude-code codex -y
```

Con Docker, sobre una copia de `../00-Comun/`, desde esta carpeta:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -v "$PWD/..":/ej:ro node:26.14.0-slim bash -c '
  mkdir /tmp/asistente-inspeccion && cp -r /ej/00-Comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes skills@1.9.1 add /ej/06-Agent-Skills --skill "*" --agent claude-code codex -y &&
  ls -la .claude/skills .agents/skills && cat skills-lock.json'
```

Desde una carpeta local, la CLI no usa `git` ni avisa la instalación a `skills.sh`.

## Qué deja en el proyecto

- **`.agents/skills/consultar-bacheos/`** y **`.agents/skills/registrar-bacheo/`**: las skills, copiadas. Es la carpeta que lee Codex, y la que comparten varios agentes («universal»).
- **`.claude/skills/consultar-bacheos`** y **`.claude/skills/registrar-bacheo`**: enlaces simbólicos a las de `.agents/skills/`. Es la carpeta que lee Claude Code.
- **`skills-lock.json`**: de dónde salió cada skill y un hash de su contenido.

La misma carpeta de skill sirve a los dos agentes sin cambiar una letra: esa es la idea del estándar.

## Las dos fallas provocadas

- **`falla/consultar-bacheos/`.** Su `description` tiene «: » adentro («Sólo lee: nunca cambia…») y va sin comillas. En YAML, eso abre un mapa dentro del valor, y el encabezado deja de ser válido. El verificador de EJ-N11.8 la deja pasar, porque lee el encabezado línea por línea y no es un lector de YAML; la CLI `skills` la rechaza con «YAML parse error». La corrección es poner la `description` entre comillas, como en `consultar-bacheos/SKILL.md`.
- **`../07-Skill-Del-Caso/falla/redactar-historia/`**, la skill sin `description` de EJ-N11.8: la CLI la rechaza con «missing required frontmatter field(s): description».

Si en la misma carpeta hay una skill válida y una inválida, la CLI instala la válida, avisa que saltea la otra y sale con 0: un código de salida 0 no quiere decir que se instalaron todas (la `SALIDA.md` lo muestra).

## Lo que no se comprobó

- **Que un agente siga las skills** y resuelva las dos tareas: pide un agente de código con un modelo. Cuando se corra, la respuesta y el inventario pasan por `../00-Comun/verificar.py`.
- **Todas las reglas de la especificación:** el verificador de EJ-N11.8 mira la forma y no es la herramienta de referencia que nombra la especificación (`skills-ref`); la CLI `skills` valida el YAML y los campos obligatorios, pero no se probó si rechaza un `name` distinto del nombre de la carpeta.
