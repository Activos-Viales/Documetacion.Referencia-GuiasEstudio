# EJ-N11.17 · Salida

El prompt estructurado `prompts/resumir-inspeccion.md` se armó tres veces con el cliente guionado, sin modelo: con los dos argumentos, pasa; sin la fecha (la falla provocada), el control del ejemplo lo rechaza; invocado por el modelo, queda bloqueado. Lo que muestra es el texto que le llegaría al agente, no lo que el agente respondería.

## Qué se corrió

- **Fecha:** 2026-12-10, a las 05:48 (hora de Argentina). El contenedor imprime la hora en UTC (08:48).
- **Imagen:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18. Docker 29.10.1.
- **Paquetes:** ninguno; sólo la biblioteca estándar.
- **Modelo:** ninguno. El cliente guionado hace el reemplazo de argumentos que documenta Claude Code para los archivos de comando (https://code.claude.com/docs/en/skills, consultada el 2026-12-10) y no llama a ningún modelo.
- **Cómo:** esta carpeta montada en sólo lectura en `/ej`, con `--user` de quien corre y `HOME=/tmp`, y `corrida.sh`, que corre las tres órdenes una tras otra:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  sh corrida.sh
```

## Resultado

| Corrida | Qué pasó |
| --- | --- |
| 1. La persona, con `"Ruta 12 km 30" 2026-11-30` | `$tramo` = «Ruta 12 km 30» (las comillas lo hacen un solo argumento) y `$fecha` = «2026-11-30». Al agente le llega el cuerpo, sin el encabezado, con 815 caracteres. El control pasa; sale con 0 |
| 2. Falla provocada: la persona, sin la fecha | `$fecha` queda vacío y la tarea dice «hechas el .». El control del ejemplo no pasa; sale con 1. Según la documentación, Claude Code mandaría ese texto igual |
| 3. El modelo, con `disable-model-invocation: true` | Bloqueado: no se arma ningún texto; sale con 2 |

## Salida completa

Lo que imprimió `corrida.sh`, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin.

```text
inicio: 2026-12-10 08:48:26 UTC
Python 3.13.18

$ python cliente_guionado.py prompts/resumir-inspeccion.md --argumentos '"Ruta 12 km 30" 2026-11-30'
Archivo: prompts/resumir-inspeccion.md
Orden: /resumir-inspeccion "Ruta 12 km 30" 2026-11-30
Quién invoca: persona
  description: Resume las inspecciones de un tramo en una fecha y separa los baches que piden obra de los que piden seguimiento.
  argument-hint: [tramo] [fecha AAAA-MM-DD]
  arguments: ['tramo', 'fecha']
  disable-model-invocation: true
Argumentos separados: ['Ruta 12 km 30', '2026-11-30']
  $tramo = «Ruta 12 km 30»
  $fecha = «2026-11-30»
----- texto que le llega al agente -----
## Rol

Sos un inspector vial con experiencia en el mantenimiento de calzadas. Respondés en español, con frases cortas, y no inventás datos.

## Contexto

Trabajás sobre el inventario vial del caso de estudio; los datos son ILUSTRATIVOS. Cada inspección tiene un tramo, una fecha, los baches que se vieron, con su severidad (leve, media o grave), y quién inspeccionó. Si un dato no está en el inventario, escribís «sin dato».

## Tarea

Resumí las inspecciones del tramo Ruta 12 km 30 hechas el 2026-11-30. Los baches graves piden obra; los medios, seguimiento; los leves no se listan.

## Formato de la salida

1. Una línea de título: «Tramo <tramo> · <fecha>».
2. Una tabla con las columnas Bache, Severidad y Qué pide.
3. Una línea final con la cantidad de baches graves.

Nada más fuera de esos tres elementos.
----- fin del texto -----
Caracteres: 815
CONTROL DEL EJEMPLO: PASA (todos los argumentos vinieron).
[rc=0]

$ python cliente_guionado.py prompts/resumir-inspeccion.md --argumentos '"Ruta 12 km 30"'
Archivo: prompts/resumir-inspeccion.md
Orden: /resumir-inspeccion "Ruta 12 km 30"
Quién invoca: persona
  description: Resume las inspecciones de un tramo en una fecha y separa los baches que piden obra de los que piden seguimiento.
  argument-hint: [tramo] [fecha AAAA-MM-DD]
  arguments: ['tramo', 'fecha']
  disable-model-invocation: true
Argumentos separados: ['Ruta 12 km 30']
  $tramo = «Ruta 12 km 30»
  $fecha = «» (no vino)
----- texto que le llega al agente -----
## Rol

Sos un inspector vial con experiencia en el mantenimiento de calzadas. Respondés en español, con frases cortas, y no inventás datos.

## Contexto

Trabajás sobre el inventario vial del caso de estudio; los datos son ILUSTRATIVOS. Cada inspección tiene un tramo, una fecha, los baches que se vieron, con su severidad (leve, media o grave), y quién inspeccionó. Si un dato no está en el inventario, escribís «sin dato».

## Tarea

Resumí las inspecciones del tramo Ruta 12 km 30 hechas el . Los baches graves piden obra; los medios, seguimiento; los leves no se listan.

## Formato de la salida

1. Una línea de título: «Tramo <tramo> · <fecha>».
2. Una tabla con las columnas Bache, Severidad y Qué pide.
3. Una línea final con la cantidad de baches graves.

Nada más fuera de esos tres elementos.
----- fin del texto -----
Caracteres: 805
CONTROL DEL EJEMPLO: NO PASA. Falta:
  - $fecha (posición 1: queda vacío)
Según su documentación, Claude Code mandaría este texto igual.
[rc=1]

$ python cliente_guionado.py prompts/resumir-inspeccion.md --quien modelo --argumentos '"Ruta 12 km 30" 2026-11-30'
Archivo: prompts/resumir-inspeccion.md
Orden: /resumir-inspeccion "Ruta 12 km 30" 2026-11-30
Quién invoca: modelo
  description: Resume las inspecciones de un tramo en una fecha y separa los baches que piden obra de los que piden seguimiento.
  argument-hint: [tramo] [fecha AAAA-MM-DD]
  arguments: ['tramo', 'fecha']
  disable-model-invocation: true
BLOQUEADO: disable-model-invocation: true. Sólo la persona lo corre, escribiendo /resumir-inspeccion.
No se armó ningún texto para el modelo.
[rc=2]

fin: 2026-12-10 08:48:27 UTC
```

## La falla provocada

La corrida 2 deja afuera la fecha. El archivo declara `arguments: [tramo, fecha]`, y la documentación de Claude Code dice que un marcador con nombre sin argumento «expands to an empty string»: el cliente lo reemplaza por nada, y la tarea queda «Resumí las inspecciones del tramo Ruta 12 km 30 hechas el .». El rechazo (`CONTROL DEL EJEMPLO: NO PASA`, código 1) es un control de este ejemplo, no del agente. Qué haría el agente real con ese texto (preguntar la fecha, suponer una o resumir todas) queda SIN VERIFICAR: esa corrida necesita un modelo y no está en esta carpeta.
