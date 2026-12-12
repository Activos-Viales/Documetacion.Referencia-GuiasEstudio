# EJ-N11.8 · Una skill propia del caso: redactar una historia de usuario

**Qué demuestra.** Cómo se escribe una vez un procedimiento que el agente sigue cada vez que la tarea lo pide: una carpeta con un `SKILL.md` que cumple la especificación pública de Agent Skills (https://agentskills.io/specification, consultada el 2026-12-09). La skill convierte un pedido en palabras comunes en una historia de usuario del caso, «Como…, quiero…, para…», con sus criterios «dado, cuando, entonces». Todos los datos son ILUSTRATIVOS.

**Tema.** T-N11.3.1 (Skill), en el capítulo U-N11.3. T-N11.5.3 lo vuelve a usar para contrastarlo con la especificación. EJ-N11.15 aplica la misma idea al ejemplo común, con una skill para consultar y otra para registrar.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `redactar-historia-de-usuario/SKILL.md` | La skill: el encabezado YAML (`name`, `description` y `metadata`) y el cuerpo con los pasos, el formato de la salida, un ejemplo y los casos borde |
| `redactar-historia-de-usuario/references/datos-del-caso.md` | Los actores, el conjunto de ejemplo y las reglas que pueden rechazar un pedido. El agente lo lee sólo cuando usa la skill |
| `verificar_skill.py` | Un verificador de la forma, escrito para este ejemplo, sólo con la biblioteca estándar de Python |
| `falla/redactar-historia/SKILL.md` | Una skill con cuatro errores a propósito, para la falla provocada |
| `falla/yaml-sin-comillas/SKILL.md` | La segunda falla: un valor de `description` con «: » sin comillas, que el verificador no detecta |
| `SALIDA.md` | Las órdenes y lo que imprimieron |

En un proyecto, la carpeta de la skill va en `.claude/skills/redactar-historia-de-usuario/` (para Claude Code) o donde la busque el agente que se use. El nombre de la carpeta tiene que ser igual al `name`.

## Cómo se corre

Desde esta carpeta, con Docker:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar_skill.py redactar-historia-de-usuario
```

La falla provocada, con la misma orden y otra carpeta:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar_skill.py falla/redactar-historia
```

La segunda falla, igual, con `falla/yaml-sin-comillas`: el verificador la da por buena (ver «Lo que no se comprobó»).

Con Python 3.13 instalado, alcanza con `python verificar_skill.py redactar-historia-de-usuario`. El verificador sale con 0 si la skill pasa y con 1 si no.

## Qué comprueba el verificador

Las reglas del encabezado de la especificación: que estén `name` y `description`; que no haya campos fuera de `name`, `description`, `license`, `compatibility`, `metadata` y `allowed-tools`; que `name` tenga de 1 a 64 caracteres, sólo minúsculas, dígitos y guiones, sin guion al principio ni al final, sin dos guiones seguidos, y que sea igual al nombre de la carpeta; que `description` tenga de 1 a 1.024 caracteres. Además, que existan los archivos que enlaza el cuerpo, y cuenta las líneas del cuerpo, porque la especificación recomienda menos de 500.

La especificación remite a su herramienta de referencia, `skills-ref` (https://github.com/agentskills/agentskills/tree/main/skills-ref), con `skills-ref validate ./my-skill`. Este ejemplo no la usa.

## Lo que no se comprobó

- **Que la skill sirva.** El verificador mira la forma: del cuerpo sólo lee los enlaces y cuenta las líneas. Un cuerpo que pidiera historias sin criterios no lo detectaría. Lo que hace la skill sólo se ve cuando un agente con un modelo la usa, y esa corrida no está en esta carpeta.
- **El YAML completo.** El verificador lee sólo `clave: valor` y un mapa de un nivel, que es lo que usan estas skills. Parte cada línea en el primer «:», así que un valor con «: » sin comillas lo lee como texto y lo aprueba, aunque en YAML ese valor va entre comillas: `falla/yaml-sin-comillas` pasa con 0 errores (`SALIDA.md`, «La segunda falla»). Un bloque de varias líneas (`|`, `>`) no lo lee y lo da por error, aunque sea YAML válido (SIN VERIFICAR: sale de leer el código, no de una corrida).
