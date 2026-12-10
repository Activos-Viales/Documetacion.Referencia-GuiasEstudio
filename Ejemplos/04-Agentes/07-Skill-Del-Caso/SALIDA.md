# EJ-N11.8 · Salida

La skill `redactar-historia-de-usuario` pasa el verificador de forma, y la skill de `falla/` no pasa, con cuatro errores. No se usó ningún modelo: se verificó la forma, no lo que la skill hace.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:43 (hora de Argentina). El contenedor imprime la hora en UTC (13:43).
- **Imagen:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18. Docker 29.10.1.
- **Paquetes:** ninguno; sólo la biblioteca estándar.
- **La especificación** contra la que se verifica: https://agentskills.io/specification, consultada el 2026-12-09. La página no trae número de versión.
- **Cómo:** esta carpeta montada en sólo lectura en `/ej`, y las órdenes de abajo corridas una tras otra dentro del contenedor, con `--user` de quien corre y `HOME=/tmp`:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar_skill.py redactar-historia-de-usuario
```

## Resultado

| Qué | Resultado |
| --- | --- |
| `redactar-historia-de-usuario` | PASA, 0 errores, sale con 0. `description`: 379 caracteres de 1.024. Cuerpo: 43 líneas de las 500 recomendadas. Archivos: `SKILL.md` y `references/datos-del-caso.md` |
| `falla/redactar-historia` (falla provocada) | NO PASA, 4 errores, sale con 1: `version` no es un campo de la especificación; `name` tiene mayúsculas; `name` no es igual a la carpeta; `description` está vacía |
| Las dos juntas | Sale con 1: basta una skill que no pasa |

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin.

````text
2026-12-09T13:43:21+00:00
$ python --version
Python 3.13.18
[rc=0]

$ ls -R redactar-historia-de-usuario falla
falla:
redactar-historia

falla/redactar-historia:
SKILL.md

redactar-historia-de-usuario:
SKILL.md
references

redactar-historia-de-usuario/references:
datos-del-caso.md
[rc=0]

$ python verificar_skill.py redactar-historia-de-usuario
== redactar-historia-de-usuario
   name: redactar-historia-de-usuario
   description: 379 caracteres (máximo 1024)
   cuerpo: 43 líneas
   archivos: SKILL.md, references/datos-del-caso.md
   PASA (0 errores)
[rc=0]

$ python verificar_skill.py falla/redactar-historia
== falla/redactar-historia
   name: Redactar-Historia
   description: 0 caracteres (máximo 1024)
   cuerpo: 3 líneas
   archivos: SKILL.md
   ERROR: 'version' no es un campo de la especificación (lo propio va dentro de 'metadata')
   ERROR: 'name' (Redactar-Historia) tiene mayúsculas; sólo se admiten minúsculas
   ERROR: 'name' (Redactar-Historia) no es igual al nombre de la carpeta (redactar-historia)
   ERROR: 'description' está vacía; la especificación pide de 1 a 1024 caracteres
   NO PASA (4 errores)
[rc=1]

$ python verificar_skill.py redactar-historia-de-usuario falla/redactar-historia
== redactar-historia-de-usuario
   name: redactar-historia-de-usuario
   description: 379 caracteres (máximo 1024)
   cuerpo: 43 líneas
   archivos: SKILL.md, references/datos-del-caso.md
   PASA (0 errores)
== falla/redactar-historia
   name: Redactar-Historia
   description: 0 caracteres (máximo 1024)
   cuerpo: 3 líneas
   archivos: SKILL.md
   ERROR: 'version' no es un campo de la especificación (lo propio va dentro de 'metadata')
   ERROR: 'name' (Redactar-Historia) tiene mayúsculas; sólo se admiten minúsculas
   ERROR: 'name' (Redactar-Historia) no es igual al nombre de la carpeta (redactar-historia)
   ERROR: 'description' está vacía; la especificación pide de 1 a 1024 caracteres
   NO PASA (4 errores)
[rc=1]

2026-12-09T13:43:21+00:00
````

## La segunda falla

Un valor con «: » sin comillas. `falla/yaml-sin-comillas/SKILL.md` lleva `description: Redacta una historia de usuario del caso: rol, objetivo y criterios.` El verificador parte la línea en el primer «:», lee el resto como texto y la aprueba: la falla **no la detecta**. Es el límite que dice «Lo que no se comprobó».

- **Fecha:** 2026-12-09, a las 20:51 (hora de Argentina; el contenedor imprime UTC, 23:51). El contenedor, con 2 CPU y 4 GB.
- **Imagen y paquetes:** los de arriba (`python@sha256:168d3a5d…82a7`, Python 3.13.18, sin paquetes).
- **Cómo:** la orden de arriba, con la carpeta montada en sólo lectura, y estas órdenes dentro del contenedor:

````text
2026-12-09T23:51:00+00:00
$ python --version
Python 3.13.18
[rc=0]

$ python verificar_skill.py falla/yaml-sin-comillas
== falla/yaml-sin-comillas
   name: yaml-sin-comillas
   description: 68 caracteres (máximo 1024)
   cuerpo: 4 líneas
   archivos: SKILL.md
   PASA (0 errores)
[rc=0]

$ python verificar_skill.py redactar-historia-de-usuario falla/yaml-sin-comillas
== redactar-historia-de-usuario
   name: redactar-historia-de-usuario
   description: 379 caracteres (máximo 1024)
   cuerpo: 43 líneas
   archivos: SKILL.md, references/datos-del-caso.md
   PASA (0 errores)
== falla/yaml-sin-comillas
   name: yaml-sin-comillas
   description: 68 caracteres (máximo 1024)
   cuerpo: 4 líneas
   archivos: SKILL.md
   PASA (0 errores)
[rc=0]

2026-12-09T23:51:01+00:00
````

| Qué | Resultado |
| --- | --- |
| `falla/yaml-sin-comillas` | PASA, 0 errores, sale con 0. `description`: 68 caracteres, el valor entero después del primer «:» |
| Con la skill del caso | Sale con 0: las dos pasan |

## Lo que no se comprobó

- Que un agente con un modelo siga la skill y escriba una historia como la del ejemplo de `SKILL.md`. Esa corrida no está aquí.
- El verificador no es `skills-ref`, la herramienta de referencia que nombra la especificación: compara con las reglas de la página, leídas el 2026-12-09.
