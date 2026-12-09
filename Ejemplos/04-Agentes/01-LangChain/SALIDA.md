# EJ-N11.10 · Salida

El asistente de LangChain resolvió las dos tareas del enunciado común contra el servidor Ollama local, y el verificador común dio las dos por buenas. En la falla provocada, sin memoria, la tarea 2 llegó sin saber cuál era «el mismo tramo»: el modelo pidió la herramienta con el texto «el mismo tramo» como código, la herramienta devolvió un error y no se registró nada.

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:50 a 11:54 (hora de Argentina). El contenedor imprime la hora en UTC (14:50 a 14:54).
- **Imagen:** `python:3.13.18-slim`, `python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`; Python 3.13.18. Docker Engine 29.10.1, Docker Compose 5.8.1.
- **Paquetes:** los de `requirements.txt` (`langchain` 1.5.2, `langgraph` 1.2.25, `langchain-ollama` 1.2.0) y lo que trajeron con ellos (`pip freeze`, abajo).
- **El modelo:** `qwen3.5:4b` en el servidor Ollama local 0.40.11 de [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md), en CPU, limitado a 4 CPU y 8 GB, en una máquina compartida con otros procesos. Los tiempos de abajo son de esa máquina, no de la tuya.
- **Cómo:** la carpeta `04-Agentes/` montada en `/ej`, el contenedor en la red `guias-ia-publica` del servidor (`OLLAMA_URL=http://guias-ia-gateway`), y las órdenes de abajo corridas una tras otra dentro del contenedor, desde `01-LangChain/`, con un entorno virtual en `/tmp/venv`. La orden completa, desde `04-Agentes/`:

```bash
docker run --rm --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e PYTHONDONTWRITEBYTECODE=1 -e PYTHONUNBUFFERED=1 -e OLLAMA_URL=http://guias-ia-gateway \
  -v "$PWD":/ej -w /ej/01-LangChain python:3.13.18-slim sh -c "python -m venv /tmp/venv && . /tmp/venv/bin/activate && …"
```

## Resultado

| Qué | Resultado |
| --- | --- |
| `python asistente.py` | Tarea 1: el modelo pide `consultar_defectos(RN99990020)` y responde con los km 3,25 y 7,4 (53 s). Tarea 2: pide `registrar_bacheo(RN99990020, 3.2, 0.6)`, que agrega el bacheo con `id`, `fechaAlta` y `autorAlta` (45 s). La conversación pasa de 4 a 8 mensajes: la tarea 2 se apoya en la 1 |
| verificador sobre `corrida/` | Tarea 1 PASA y tarea 2 PASA; sale con 0 |
| `python asistente.py --sin-memoria` (falla provocada) | Tarea 1, igual. Tarea 2: la conversación empieza de cero (4 mensajes); el modelo pide `registrar_bacheo` con `tramo='el mismo tramo'`, la herramienta lo rechaza y el modelo pide el código |
| verificador sobre `corrida-sin-memoria/` | Tarea 1 PASA, tarea 2 NO PASA («hay 0 bacheos nuevos»); sale con 1 |

Cómo leer la corrida: `[modelo]` es lo que devolvió el modelo (un pedido de herramienta o el texto final), y `[código]` es lo que ejecutó el programa cuando el modelo pidió la herramienta, con lo que la herramienta devolvió. El modelo no toca el inventario: lo toca el código.

## Salida completa

Lo que imprimió cada orden. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio y la última, la de fin. No se recortó nada; `pip install` no imprime nada porque corre con `-q`.

````text
2026-12-09T14:50:42+00:00
$ python --version
Python 3.13.18
[rc=0]

$ pip install -q -r requirements.txt
[rc=0]

$ pip freeze
annotated-types==0.8.0
anyio==4.16.0
certifi==2026.11.20
charset-normalizer==3.5.3
distro==1.9.0
h11==0.16.0
httpcore==1.0.9
httpcore2==2.18.1
httpx==0.29.0
httpx2==2.18.1
idna==3.21
jsonpatch==1.48
jsonpointer==3.12
langchain==1.5.2
langchain-core==1.9.2
langchain-ollama==1.2.0
langchain-protocol==0.0.22
langgraph==1.2.25
langgraph-checkpoint==4.3.2
langgraph-prebuilt==1.1.3
langgraph-sdk==0.4.14
langsmith==0.16.10
ollama==0.6.5
orjson==3.13.0
ormsgpack==1.13.1
packaging==26.4
pydantic==2.14.4
pydantic_core==2.50.5
PyYAML==6.0.4
requests==2.34.2
requests-toolbelt==1.0.0
sniffio==1.3.1
tenacity==9.2.1
truststore==0.10.5
typing-inspection==0.4.5
typing_extensions==4.16.0
urllib3==2.8.0
uuid_utils==0.20.0
websockets==17.4
xxhash==4.1.0
zstandard==0.26.0
[rc=0]

$ python asistente.py
EJ-N11.10 · LangChain 1.5.2 · LangGraph 1.2.25 · langchain-ollama 1.2.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: InMemorySaver

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [modelo] pide consultar_defectos({'tramo': 'RN99990020'})
   [código] consultar_defectos(tramo='RN99990020') -> {"tramo": "RN99990020", "bacheosSinReparar": [{"progresivaKm": 3.25, "areaM2": 1.8, "estado": "Detectado"}, {"progresivaKm": 7.4, "areaM2": 0.95, "estado": "Detectado"}]}
   [modelo] El tramo RN99990020 tiene dos bacheos sin reparar: uno en la progresiva 3.25 km con un área de 1.8 m² y otro en la progresiva 7.4 km con un área de 0.95 m², ambos en estado detectados.
   (4 mensajes en la conversación · 52.8 s)

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [modelo] pide registrar_bacheo({'tramo': 'RN99990020', 'progresiva_km': 3.2, 'area_m2': 0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=3.2, area_m2=0.6) -> {"registrado": {"id": "5aa791a0-199b-486a-b2dc-bd1c3fe15cd6", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T14:52:18+00:00", "autorAlta": "inspector.ejemplo"}}
   [modelo] Se ha registrado un bacheo de 0,6 m² en la progresiva 3,2 km del tramo RN99990020 con estado detectado.
   (8 mensajes en la conversación · 44.6 s)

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

$ python asistente.py --sin-memoria
EJ-N11.10 · LangChain 1.5.2 · LangGraph 1.2.25 · langchain-ollama 1.2.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: ninguna

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [modelo] pide consultar_defectos({'tramo': 'RN99990020'})
   [código] consultar_defectos(tramo='RN99990020') -> {"tramo": "RN99990020", "bacheosSinReparar": [{"progresivaKm": 3.25, "areaM2": 1.8, "estado": "Detectado"}, {"progresivaKm": 7.4, "areaM2": 0.95, "estado": "Detectado"}]}
   [modelo] El tramo RN99990020 tiene dos bacheos sin reparar: uno en la progresiva 3.25 km con un área de 1.8 m² y otro en la progresiva 7.4 km con un área de 0.95 m², ambos en estado detectados.
   (4 mensajes en la conversación · 33.8 s)

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [modelo] pide registrar_bacheo({'tramo': 'el mismo tramo', 'progresiva_km': 3.2, 'area_m2': 0.6})
   [código] registrar_bacheo(tramo='el mismo tramo', progresiva_km=3.2, area_m2=0.6) -> {"error": "El tramo el mismo tramo no está en el inventario. No se registró nada."}
   [modelo] No puedo registrar el bacheo porque "el mismo tramo" no es un código válido; necesito que me indiques el código específico del tramo para poder anotarlo.
   (4 mensajes en la conversación · 50.4 s)

Respuesta de la tarea 1: corrida-sin-memoria/respuesta-consulta.md · inventario: corrida-sin-memoria/inventario-despues.json
[rc=0]

$ python ../00-Comun/verificar.py --respuesta corrida-sin-memoria/respuesta-consulta.md --inventario-despues corrida-sin-memoria/inventario-despues.json
== Tarea 1, la consulta: corrida-sin-memoria/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida-sin-memoria/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: hay 0 bacheos nuevos; la tarea pide uno
   Tarea 2: NO PASA (1 errores)
[rc=1]

2026-12-09T14:54:04+00:00
````

## Los archivos que dejó la corrida

- `corrida/respuesta-consulta.md`: la respuesta de la tarea 1.
- `corrida/inventario-despues.json`: el inventario con el bacheo nuevo (el quinto).
- `corrida-sin-memoria/`: lo mismo para la falla provocada; el inventario quedó igual al de partida.

## Notas de la corrida

- **Una corrida anterior** (el mismo día, de 11:45 a 11:49), con la descripción del parámetro `tramo` como «código del tramo, por ejemplo RN99990020», pasó también la tarea 2 **sin memoria**: el modelo pidió `registrar_bacheo(tramo='RN99990020', …)` sin saber cuál era «el mismo tramo». El código del ejemplo estaba en la descripción de la herramienta, que viaja en el contexto de cada llamada, y el modelo lo tomó. Por eso la descripción quedó en «código del tramo, tal como figura en el inventario», y las corridas de arriba son con ese texto. La descripción de una herramienta es contexto, y un ejemplo puesto ahí puede contestar por la persona.
- **El razonamiento** fue apagado en cada llamada (`reasoning=False`, que sale como `"think": false` por la API nativa) y el tope fue de 256 tokens por respuesta. Si alguna llamada llegó al tope no se registró: las cuatro respuestas de texto terminan en una oración completa.
- **Las progresivas en la respuesta** salieron con punto decimal («3.25 km») aunque las instrucciones piden coma. El verificador acepta las dos formas.
