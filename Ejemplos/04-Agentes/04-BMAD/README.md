# EJ-N11.13 · BMad Method: lo que deja la instalación en un proyecto

**Qué demuestra.** Qué archivos deja BMad Method en un repositorio cuando se instala, con versión fija. El instalador `bmad-method` 7.2.1 (npm) no copia nada por su cuenta: llama a la CLI `skills` 1.9.1, que trae como dependencia, y esa CLI clona el repositorio del método en la etiqueta pedida y copia sus módulos como skills con el formato de Agent Skills. El proyecto es una copia de `../00-Comun/`, el asistente de inspección. No se abre ninguna sesión con un agente: la conversación con los roles pide un modelo y queda fuera de esta carpeta.

**Tema.** T-N11.5.1 (BMAD Method), en el capítulo U-N11.5. EJ-N11.15 vuelve a usar las skills que deja esta instalación para contrastarlas con la especificación de Agent Skills.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `README.md` | Este archivo |
| `SALIDA.md` | Las órdenes, lo que imprimieron y el `skills-lock.json` que quedó |

Los archivos instalados no se copian aquí: son del repositorio de BMad Method (licencia MIT) y se obtienen con la orden de abajo.

## Versiones

| Pieza | Versión | De dónde |
| --- | --- | --- |
| Instalador | `bmad-method` 7.2.1 | https://registry.npmjs.org/bmad-method, publicada el 2026-12-07; repositorio `bmad-code-org/bmad-installer` |
| CLI `skills` | 1.9.1 | La fija `bmad-method` 7.2.1 en sus dependencias |
| Módulos | `core-tools` y `method`, en la etiqueta `v7.2.1` de https://github.com/bmad-code-org/BMAD-METHOD, commit `5b9138e610fb5f9d16e302b4be3f5f031f440864` | `skills-lock.json` de la corrida |
| Node | 26.14.0 | Imagen `node:26.14.0-slim`; el instalador pide Node 22 o más |
| git | 2.47.3 | La CLI `skills` clona con `git`; la imagen no lo trae |

## Cómo se corre

En un proyecto propio, con Node 22 o más y `git` instalados:

```bash
npx bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry
```

- `-m core-tools#v7.2.1,method#v7.2.1`: los módulos, cada uno fijado en la etiqueta. Sin `#v7.2.1`, el instalador los toma de la rama por omisión del repositorio, que cambia.
- `-t claude-code`: el agente de código que recibe las skills; `npx bmad-method@7.2.1 --list-tools` da la lista.
- `-y`: sin preguntas. `--no-telemetry`: la CLI `skills` no avisa la instalación a `skills.sh`.

Con Docker, sobre una copia de `../00-Comun/`, desde esta carpeta (el contenedor corre como root porque instala `git` con `apt-get`; todo queda dentro del contenedor y se borra al salir):

```bash
docker run --rm -e HOME=/tmp -v "$PWD/../00-Comun":/comun:ro node:26.14.0-slim bash -c '
  apt-get update &&
  apt-get install -y --no-install-recommends git=1:2.47.3-0+deb13u1 ca-certificates &&
  mkdir /tmp/asistente-inspeccion && cp -r /comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry &&
  ls .claude/skills && cat skills-lock.json'
```

## Qué deja en el proyecto

- **`.claude/skills/`**, con 26 carpetas de skill: 24 skills de trabajo y dos «registros» de módulo, `bmod-core-tools` y `bmod-method`, que no se invocan («Required bmod metadata. Never invoke this skill.»). Con un solo agente, la CLI copia las skills en la carpeta de ese agente.
- **`skills-lock.json`**, en la raíz: por cada skill, el repositorio, la etiqueta, el commit, la ruta de su `SKILL.md` y un hash del contenido. Es lo que permite reinstalar lo mismo.

Los roles del método son skills de agente. Según el encabezado de cada `SKILL.md` instalado (commit `5b9138e`):

| Skill | Rol que declara su `description` |
| --- | --- |
| `bmad-agent-analyst` | «Mary, the Business Analyst» |
| `bmad-agent-pm` | «John, the Product Manager» |
| `bmad-agent-architect` | «Winston, the System Architect» |
| `bmad-agent-po` | «Sofia, the Product Owner» |
| `bmad-agent-ux-designer` | «Sally, the UX Designer» |
| `bmad-agent-dev` | «Amelia, the developer» |

Las demás son flujos (`bmad-build`, `bmad-code-review`, `bmad-retrospective`, `bmad-brainstorming`…) y la skill `bmad`, que según su encabezado es el asesor y el administrador de la instalación. El paso siguiente que propone el instalador, «Start your coding agent and say 'bmad setup'», es una sesión con un agente y no está aquí.

## Lo que no se comprobó

- **La conversación con los roles** y los documentos que producen (PRD, arquitectura, historias): piden un agente de código con un modelo.
- **`bmad setup` y `status` completos:** piden `uv`, que no está en la imagen. `status` hace un control limitado y sale con 1.
- **Que las skills sirvan:** el contraste de EJ-N11.15 mira su forma contra la especificación, no lo que hacen.
