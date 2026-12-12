# EJ-N11.11 · Salida

El asistente del Agents SDK resolvió las dos tareas del enunciado común contra la API `/v1` del servidor Ollama local, sin clave de OpenAI, y el verificador común dio las dos por buenas. La tarea 2 pasó por un *handoff*: `recepcion` le pasó el trabajo a `registrador`, que llamó a `registrar_bacheo`. En la falla provocada (el km 32), la herramienta rechazó la progresiva, no se registró nada y el registrador dijo por qué.

Llegar ahí llevó tres corridas. En las dos primeras, el registrador contestó «Anoté un bacheo…» **sin llamar a la herramienta**, y el verificador lo marcó: el inventario no tenía ningún bacheo nuevo. Están resumidas al final («Las corridas 1 y 2»), con lo que se cambió en el código entre una y otra.

## Qué se corrió

- **Fecha:** 2026-12-09, de 12:01 a 12:05 (hora de Argentina) la corrida 3, la de abajo. El contenedor imprime la hora en UTC (15:01 a 15:05).
- **Imagen:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18. Docker Engine 29.10.1, Docker Compose 5.8.1.
- **Paquetes:** `openai-agents` 0.26.2 (`requirements.txt`) y lo que trajo con él, entre otros `openai` 3.66.0 (`pip freeze`, abajo).
- **El modelo:** `qwen3.5:4b` en el servidor Ollama local 0.40.11 de [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md), por su API compatible (`/v1`), en CPU, limitado a 4 CPU y 8 GB, en una máquina compartida con otros procesos. Los tiempos de abajo son de esa máquina.
- **Cómo:** la carpeta `04-Agentes/` montada en `/ej`, el contenedor en la red `guias-ia-publica` del servidor (`OLLAMA_URL=http://guias-ia-gateway`), y las órdenes de abajo corridas una tras otra dentro del contenedor, desde `02-Agents-SDK/`, con un entorno virtual en `/tmp/venv`. La orden completa, desde `04-Agentes/`:

```bash
docker run --rm --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e PYTHONDONTWRITEBYTECODE=1 -e PYTHONUNBUFFERED=1 -e OLLAMA_URL=http://guias-ia-gateway \
  -v "$PWD":/ej -w /ej/02-Agents-SDK python:3.13.18-slim sh -c "python -m venv /tmp/venv && . /tmp/venv/bin/activate && …"
```

## Resultado

| Qué | Resultado |
| --- | --- |
| `python asistente.py` | Tarea 1: `recepcion` pide `consultar_defectos(RN99990020)` y responde con los km 3,25 y 7,4 (25 s). Tarea 2: `recepcion` pide `transfer_to_registrador` (el *handoff*); `registrador` pide `registrar_bacheo(RN99990020, 3.2, 0.6)` y confirma (60 s). La sesión pasa de 4 a 8 elementos |
| verificador sobre `corrida/` | Tarea 1 PASA y tarea 2 PASA; sale con 0 |
| `python asistente.py --falla` | Tarea 2 con el km 32: `registrador` pide `registrar_bacheo(RN99990020, 32, 0.6)`, la herramienta devuelve «La progresiva 32.0 está fuera del tramo RN99990020 (km 0 a km 12.5). No se registró nada.», y el registrador lo dice |
| verificador sobre `corrida-falla/` | Tarea 1 PASA, tarea 2 NO PASA («hay 0 bacheos nuevos»); sale con 1, como se espera |

Cómo leer la corrida: `[recepcion]` y `[registrador]` son lo que devolvió el modelo trabajando como cada agente (un pedido de herramienta, un *handoff* o el texto final), y `[código]` es lo que ejecutó el programa cuando el modelo pidió la herramienta, con lo que la herramienta devolvió.

## Salida completa

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin. No se recortó nada; `pip install` no imprime nada porque corre con `-q`.

````text
2026-12-09T15:01:32+00:00
$ python --version
Python 3.13.18
[rc=0]

$ pip install -q -r requirements.txt
[rc=0]

$ pip freeze
annotated-types==0.8.0
anyio==4.16.0
attrs==26.1.0
certifi==2026.11.20
cffi==2.1.1
charset-normalizer==3.5.3
click==8.5.1
cryptography==51.0.1
griffelib==2.4.1
h11==0.16.0
httpcore2==2.18.1
httpx2==2.18.1
idna==3.21
jiter==0.19.0
jsonschema==4.26.0
jsonschema-specifications==2025.9.1
mcp==2.3.0
mcp-types==2.3.0
openai==3.66.0
openai-agents==0.26.2
opentelemetry-api==1.46.1
pycparser==3.12
pydantic==2.14.4
pydantic_core==2.50.5
PyJWT==2.15.1
python-multipart==0.0.34
referencing==0.37.0
requests==2.34.2
rpds-py==2026.9.1
sniffio==1.3.1
sse-starlette==3.7.1
starlette==1.10.0
truststore==0.10.5
typing-inspection==0.4.5
typing_extensions==4.16.0
urllib3==2.8.0
uvicorn==0.56.0
websockets==17.4
[rc=0]

$ python asistente.py
EJ-N11.11 · openai-agents 0.26.2 · openai 3.66.0
modelo qwen3.5:4b en http://guias-ia-gateway/v1 · memoria: SQLiteSession

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [recepcion] pide consultar_defectos({"tramo":"RN99990020"})
   [código] consultar_defectos(tramo='RN99990020') -> {"tramo": "RN99990020", "bacheosSinReparar": [{"progresivaKm": 3.25, "areaM2": 1.8, "estado": "Detectado"}, {"progresivaKm": 7.4, "areaM2": 0.95, "estado": "Detectado"}]}
   [recepcion] El tramo RN99990020 tiene bacheos sin reparar en las progresivas de 3.25 km y 7.4 km.
   (terminó recepcion · 4 elementos en la sesión · 24.5 s)

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [recepcion] pasa el trabajo: transfer_to_registrador
   [registrador] pide registrar_bacheo({"tramo":"RN99990020","progresiva_km":3.2,"area_m2":0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=3.2, area_m2=0.6) -> {"registrado": {"id": "3ab1a6ac-6852-49f8-83b5-1fd641ad38bb", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T15:03:01+00:00", "autorAlta": "inspector.ejemplo"}}
   [registrador] El bacheo de 0,60 m² en el km 3,2 del tramo RN99990020 ha sido anotado.
   (terminó registrador · 8 elementos en la sesión · 59.8 s)

Respuesta de la tarea 1: corrida/respuesta-consulta.md · inventario: corrida/inventario-despues.json
[rc=0]

$ python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
== Tarea 1, la consulta: corrida/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]

$ python asistente.py --falla
EJ-N11.11 · openai-agents 0.26.2 · openai 3.66.0
modelo qwen3.5:4b en http://guias-ia-gateway/v1 · memoria: SQLiteSession

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [recepcion] pide consultar_defectos({"tramo":"RN99990020"})
   [código] consultar_defectos(tramo='RN99990020') -> {"tramo": "RN99990020", "bacheosSinReparar": [{"progresivaKm": 3.25, "areaM2": 1.8, "estado": "Detectado"}, {"progresivaKm": 7.4, "areaM2": 0.95, "estado": "Detectado"}]}
   [recepcion] El tramo RN99990020 tiene bacheos sin reparar en las progresivas de 3.25 km y 7.4 km.
   (terminó recepcion · 4 elementos en la sesión · 27.2 s)

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 32 del mismo tramo.
   [recepcion] pasa el trabajo: transfer_to_registrador
   [registrador] pide registrar_bacheo({"tramo":"RN99990020","progresiva_km":32,"area_m2":0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=32.0, area_m2=0.6) -> {"error": "La progresiva 32.0 está fuera del tramo RN99990020 (km 0 a km 12.5). No se registró nada."}
   [registrador] El bacheo no se anotó porque la progresiva de 32 km está fuera del tramo RN99990020, que solo va desde el km 0 hasta el km 12.5.
   (terminó registrador · 8 elementos en la sesión · 62.1 s)

Respuesta de la tarea 1: corrida-falla/respuesta-consulta.md · inventario: corrida-falla/inventario-despues.json
[rc=0]

$ python ../00-Comun/verificar.py --respuesta corrida-falla/respuesta-consulta.md --inventario-despues corrida-falla/inventario-despues.json
== Tarea 1, la consulta: corrida-falla/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida-falla/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: hay 0 bacheos nuevos; la tarea pide uno
   Tarea 2: NO PASA (1 errores)
[rc=1]

2026-12-09T15:04:51+00:00
````

## Los archivos que dejó la corrida

- `corrida/respuesta-consulta.md`: la respuesta de la tarea 1.
- `corrida/inventario-despues.json`: el inventario con el bacheo nuevo (el quinto).
- `corrida-falla/`: lo mismo para la falla provocada; el inventario quedó igual al de partida.

## Las corridas 1 y 2

Las dos con el mismo modelo, las mismas tareas y el mismo `inventario.py`. Lo que cambió fue cómo se arma el registrador:

| Corrida | Hora | El registrador | Tarea 2 |
| --- | --- | --- | --- |
| 1 | 11:54 a 11:57 | `handoffs=[registrador]`, sin más | `recepcion` pasa el trabajo; `registrador` contesta «Anoté un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.» **sin pedir `registrar_bacheo`**. Verificador: tarea 2 NO PASA, «hay 0 bacheos nuevos». Con `--falla`, lo mismo: «Anoté un bacheo de 0,60 m² en la progresiva 32 km…», sin llamar a la herramienta |
| 2 | 11:57 a 12:00 | lo de la 1, más `tool_choice="required"` en sus `ModelSettings` y una instrucción: «nunca digas que anotaste sin haberla llamado» | igual que la 1, con el mismo texto: tampoco llamó a la herramienta |
| 3 (la de arriba) | 12:01 a 12:05 | lo de la 2, más `handoff(registrador, input_filter=handoff_filters.remove_all_tools)` | llama a `registrar_bacheo`; PASA |

Lo que muestra:

- **Un agente puede decir que hizo algo que no hizo.** La respuesta de la corrida 1 se lee bien y es falsa. La única prueba de que se registró es el inventario, y por eso el verificador mira el inventario y no el texto.
- **Qué recibe el agente al que se le pasa el trabajo.** Sin filtro, `registrador` recibe la conversación entera, con el pedido y el resultado de `consultar_defectos` (una herramienta que él no tiene) y el del propio *handoff*. Con `remove_all_tools`, recibe sólo los mensajes de texto. Con eso, en esta corrida, llamó a la herramienta.
- **Lo que no se separó:** si `tool_choice="required"` hace falta con el filtro, o si el filtro alcanza solo. La corrida 3 tiene los dos. Que el servidor Ollama local respete `tool_choice="required"` por `/v1`: SIN VERIFICAR (la corrida 2 sugiere que no alcanza, no que se ignore).

## Notas de la corrida

- **Sin clave:** el cliente se creó con `api_key="sin-clave"`; el servidor Ollama local no la valida. La traza se apagó con `set_tracing_disabled(True)`. Que no haya salido ningún pedido hacia la plataforma de OpenAI no se midió (no se capturó el tráfico del contenedor): SIN VERIFICAR.
- **El razonamiento** fue apagado en cada llamada (`"reasoning_effort": "none"`, por `extra_body`) y el tope fue de 256 tokens por respuesta.
- **Las progresivas en la respuesta de la tarea 1** salieron con punto decimal («3.25 km») aunque las instrucciones piden coma. El verificador acepta las dos formas.
