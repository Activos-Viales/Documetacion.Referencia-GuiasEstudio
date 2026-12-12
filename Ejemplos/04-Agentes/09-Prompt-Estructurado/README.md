# EJ-N11.17 · El prompt estructurado: un archivo con rol, contexto, tarea, formato y argumentos

**Qué demuestra.** Un prompt que se escribe una vez con forma y se reusa: un solo archivo Markdown con un encabezado y cinco partes (rol, contexto, tarea, formato de la salida y los argumentos que recibe). Muestra el archivo, cómo se le pasan los argumentos y qué texto le llega al agente. Corre sin modelo, con un cliente guionado. Todos los datos son ILUSTRATIVOS.

**Tema.** T-N11.3.4 (El prompt estructurado), en el capítulo U-N11.3. No es la skill (T-N11.3.1, EJ-N11.8): no tiene la carpeta con `SKILL.md` ni archivos de apoyo; es un archivo suelto que la persona invoca por su nombre. Tampoco es el pedido suelto que se escribe en el chat: tiene forma fija y se guarda para volver a usarlo.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `prompts/resumir-inspeccion.md` | El prompt estructurado: el encabezado (`description`, `argument-hint`, `arguments` y `disable-model-invocation`) y el cuerpo con el rol, el contexto, la tarea y el formato de la salida. La tarea usa los argumentos `$tramo` y `$fecha` |
| `cliente_guionado.py` | El cliente guionado: lee el archivo, separa los argumentos, los reemplaza y muestra el texto que le llegaría al agente. Sólo usa la biblioteca estándar de Python |
| `corrida.sh` | Las tres corridas, una tras otra |
| `SALIDA.md` | Las órdenes y lo que imprimieron |

En un proyecto con Claude Code, el archivo va en `.claude/commands/resumir-inspeccion.md` y se invoca con `/resumir-inspeccion "Ruta 12 km 30" 2026-11-30`. Con otro agente cambian la carpeta y la forma de los marcadores (ver «Cómo lo invoca cada agente»).

## Cómo se corre

Desde esta carpeta, con Docker:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  sh corrida.sh
```

Una sola corrida, con Python 3.13 instalado:

```bash
python cliente_guionado.py prompts/resumir-inspeccion.md --argumentos '"Ruta 12 km 30" 2026-11-30'
```

`--argumentos` es lo que la persona escribe después del nombre de la orden, tal cual. `--quien modelo` simula que lo invoca el modelo. El cliente sale con 0 si el texto pasa el control, con 1 si falta un argumento (la falla provocada) y con 2 si quien invoca no puede.

## Qué reglas sigue el cliente

Las de los archivos de comando de Claude Code, según su documentación (https://code.claude.com/docs/en/skills, consultada el 2026-12-10):

- `$ARGUMENTS` es todo lo escrito, tal cual; `$ARGUMENTS[N]` y `$N`, el argumento N contando desde 0; `$nombre`, el argumento declarado en `arguments`, en orden.
- Los argumentos se separan como en la consola: «wrap multi-word values in quotes to pass them as a single argument».
- Si falta un argumento: «An indexed placeholder with no corresponding argument, such as `$2` when only one argument was passed, stays in the content unchanged. A named placeholder from the `arguments` frontmatter with no matching argument expands to an empty string.»
- Si se pasan argumentos y ningún marcador recibe uno, se agregan al final como `ARGUMENTS: <lo escrito>`.
- `disable-model-invocation: true`: «Claude can't invoke the skill on its own».

El control final (que no falte ningún argumento) es de este ejemplo. Claude Code no lo hace: según su documentación, manda el texto igual.

## Cómo lo invoca cada agente

Consultado el 2026-12-10 en la documentación oficial de cada uno:

| Agente | Dónde va el archivo | Quién lo invoca | Argumentos | Fuente |
| --- | --- | --- | --- | --- |
| Claude Code | `.claude/commands/<nombre>.md` → `/<nombre>` | La persona; también el modelo, salvo con `disable-model-invocation: true` | `$ARGUMENTS`, `$N`, `$nombre`; el indexado que falta queda literal y el nombrado, vacío | https://code.claude.com/docs/en/skills: «Custom commands have been merged into skills. Your existing `.claude/commands/` files keep working.» |
| Codex | `~/.codex/prompts/<nombre>.md` → `/prompts:<nombre>` | Sólo la persona: «Custom prompts require explicit invocation» | `$1` a `$9`, `$ARGUMENTS`, `$NOMBRE` con `NOMBRE=valor`; la página no dice qué pasa con uno que falta | https://learn.chatgpt.com/docs/custom-prompts (antes developers.openai.com/codex/custom-prompts): «Custom prompts are deprecated», recomienda skills |
| GitHub Copilot en VS Code | `.github/prompts/<nombre>.prompt.md` → `/<nombre>` | La persona: «you invoke prompt files manually in chat» | `${input:nombre}` o `${input:nombre:texto de ayuda}`; «Most language models understand this syntax and will prompt for these inputs» | https://code.visualstudio.com/docs/copilot/customization/prompt-files |

En los tres, el prompt estructurado se está acercando a la skill: Claude Code los fusionó, Codex los da por obsoletos y VS Code anuncia que su «Local harness», donde corren los prompt files, «is deprecated and will be removed in February 2027».

## Lo que no se comprobó

- **Que Claude Code arme el mismo texto.** El cliente sigue la documentación; no se corrió Claude Code. En especial, que al modelo le llegue sólo el cuerpo, sin el encabezado, y qué vale `$ARGUMENTS` cuando no se escribe nada, quedan SIN VERIFICAR.
- **Qué hace el agente con el texto.** Con la fecha vacía (la falla provocada), si el modelo pregunta, supone o resume todo queda SIN VERIFICAR: esa corrida necesita un modelo y no está en esta carpeta.
- **Que el formato de la salida se cumpla.** El prompt lo pide; sólo una corrida con modelo lo muestra.
- **El YAML completo.** El cliente lee `clave: valor` en una línea, una lista `[a, b]` y un texto entre comillas: lo que usa este archivo. `argument-hint` va entre comillas porque `[tramo] [fecha …]` sin comillas no es YAML válido.
- **La barra invertida** (`\$1`), que la documentación de Claude Code describe para escribir un `$` literal: el cliente no la implementa y el archivo no la usa.
