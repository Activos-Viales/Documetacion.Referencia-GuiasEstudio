# EJ-N11.14 · Agent OS: la instalación en un proyecto, con versión fija

**Estado:** la instalación con la etiqueta `v3.0.0` se corrió y falla; los archivos que deja Agent OS en un proyecto quedan A CONSTRUIR, con una versión que instale.

**Qué demuestra.** Cómo se instala Agent OS en un repositorio con una versión fija, y qué pasa cuando esa versión tiene un error. Agent OS se instala en dos pasos: una «instalación base», que es el repositorio en una carpeta propia (`~/agent-os`), y la instalación en cada proyecto, con el script `scripts/project-install.sh` de esa base. El proyecto es una copia de `../00-Comun/`, el asistente de inspección. No se abre ninguna sesión con un agente: los comandos de Agent OS (`/discover-standards`, `/shape-spec`…) se usan dentro de un agente de código con un modelo.

**Tema.** T-N11.5.2 (Agent OS), en el capítulo U-N11.5.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `README.md` | Este archivo |
| `SALIDA.md` | Las órdenes y lo que imprimieron: la instalación y el diagnóstico de la falla |

## Versiones

| Pieza | Versión | De dónde |
| --- | --- | --- |
| Agent OS | etiqueta `v3.0.0`, commit `809fb4e3e20451e3dd9ad9b253111776db373518` (2026-01-20) | https://github.com/buildermethods/agent-os; es la última etiqueta del repositorio (`git ls-remote --tags`, 2026-12-09) |
| bash | 5.2.37 | El de la imagen `node:26.14.0-slim` (Debian 13.8) |
| git | 2.47.3 | Para clonar; la imagen no lo trae |

## Cómo se corre

En la máquina, con `git` y `bash`:

```bash
# La instalación base: el repositorio, en la etiqueta fija
git clone --depth 1 --branch v3.0.0 https://github.com/buildermethods/agent-os.git ~/agent-os

# La instalación en el proyecto, desde la carpeta del proyecto
cd <carpeta-del-proyecto>
~/agent-os/scripts/project-install.sh --profile default
```

Con Docker, sobre una copia de `../00-Comun/`, desde esta carpeta (como root, porque instala `git` con `apt-get` dentro del contenedor):

```bash
docker run --rm -e HOME=/tmp -v "$PWD/../00-Comun":/comun:ro node:26.14.0-slim bash -c '
  apt-get update &&
  apt-get install -y --no-install-recommends git=1:2.47.3-0+deb13u1 ca-certificates &&
  git clone --depth 1 --branch v3.0.0 https://github.com/buildermethods/agent-os.git ~/agent-os &&
  mkdir /tmp/asistente-inspeccion && cp -r /comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  ~/agent-os/scripts/project-install.sh --profile default; echo "rc=$?"; ls -a'
```

## Qué pasa con `v3.0.0`

Dos errores del script de la etiqueta, los dos en la `SALIDA.md`:

1. **Sin `--profile`, no encuentra el perfil.** El `config.yml` de la etiqueta dice `default_profile: test-profile`, y la etiqueta sólo trae `profiles/default/`. El script dice «Profile not found: test-profile» y sale con 1.
2. **Con `--profile default`, corta en silencio.** Imprime «Configuration:» y sale con 1, sin ningún mensaje y sin crear nada. El script corre con `set -e`, y la línea `((chain_depth++))` vale 0 la primera vez: en bash, `(( ))` devuelve 1 cuando la expresión vale 0, y `set -e` corta el script. La `SALIDA.md` muestra la última línea que ejecutó (con `bash -x`) y la regla de bash, aislada.

El repositorio corrigió los dos después de la etiqueta, en la rama `main`, sin etiqueta nueva:
- `e3398ea` (2026-01-20), «fixed default config.yml»: el perfil por omisión pasa a `default`.
- `b6f23b6` (2026-05-05), «Fix silent script failure from ((var++)) with set -e (#328)»: cada `((x++))` pasa a `(( x++ )) || true`.

## Lo que dejaría en el proyecto

Según el script de `v3.0.0`, leído y no corrido (SIN VERIFICAR hasta una instalación que termine):
- `agent-os/standards/`, con los estándares del perfil copiados (en `default`, `global/tech-stack.md`) y un índice, `agent-os/standards/index.yml`;
- `.claude/commands/agent-os/`, con cinco comandos: `discover-standards.md`, `index-standards.md`, `inject-standards.md`, `plan-product.md` y `shape-spec.md`.

Los documentos del producto (`agent-os/product/mission.md` y los demás) y las specs no los crea la instalación: los escriben esos comandos, dentro de una sesión con un agente.

## Lo que no se comprobó

- **La instalación completa** y los archivos que deja: la etiqueta fija no termina.
- **Los comandos de Agent OS** (`/discover-standards`, `/inject-standards`, `/plan-product`, `/shape-spec`): piden un agente de código con un modelo.
- **La página de instalación oficial** (https://buildermethods.com/agent-os/installation) pide un correo para mostrar las instrucciones. La carpeta `~/agent-os` sale del `CHANGELOG.md` del repositorio («your base ~/agent-os/config.yml»); que la página indique la misma orden de clonado: SIN VERIFICAR.
