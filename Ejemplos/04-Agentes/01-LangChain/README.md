# EJ-N11.10 · El asistente de inspección con LangChain

**Qué es.** El asistente del ejemplo común ([`00-Comun/`](../00-Comun/README.md), EJ-N11.9) armado con LangChain, en Python: consulta los bacheos sin reparar de un tramo y anota uno nuevo, sobre una copia del inventario, y el resultado se pasa por el verificador común. Corre contra el servidor Ollama local, sin claves. Todos los datos son ILUSTRATIVOS. La corrida completa está en [`SALIDA.md`](SALIDA.md).

## Dónde está cada pieza

| Pieza | Dónde, en `asistente.py` |
| --- | --- |
| El modelo | `ChatOllama(model=…, base_url=…, reasoning=False, num_predict=256)` |
| Las herramientas | `consultar_defectos` y `registrar_bacheo`: funciones con `@tool`, que llaman a `inventario.py` |
| El agente | `create_agent(modelo, tools=[…], system_prompt=INSTRUCCIONES, checkpointer=…)` |
| La memoria | `InMemorySaver()`, el *checkpointer*, más el `thread_id` de la configuración: así la tarea 2 sabe cuál es «el mismo tramo» |

`create_agent` arma un grafo de LangGraph: LangGraph es la capa de abajo, la que guarda el estado (el *checkpointer*) y corre el bucle. `inventario.py` no usa ningún marco: es el mismo archivo que en `02-Agents-SDK/`. La identidad (`autorAlta`) la pone el código, con la variable `INSPECTOR`, y no es un parámetro de ninguna herramienta.

## Versiones

Python 3.13.18; `langchain` 1.5.2, `langgraph` 1.2.25 y `langchain-ollama` 1.2.0 (`requirements.txt`, fijadas con `==`). Los paquetes que llegan con ellos quedan en `SALIDA.md` (`pip freeze`). Servidor Ollama local 0.40.11, modelo `qwen3.5:4b`.

## El razonamiento, limitado

`qwen3.5:4b` piensa antes de responder, y sin límite gasta todos los tokens en pensar y devuelve el contenido vacío. Por eso el ejemplo manda `reasoning=False` (por la API nativa de Ollama sale como `"think": false`) y un tope de 256 tokens por respuesta (`num_predict`). Si tu servidor usa otro modelo, revisá las dos cosas.

## Cómo se corre

Primero, el servidor Ollama local encendido y con el modelo: [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md).

**Con Docker**, desde la carpeta `04-Agentes/` (el contenedor entra a la red del servidor y llega al gateway por su nombre):

```bash
docker run --rm -it --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e OLLAMA_URL=http://guias-ia-gateway -v "$PWD":/ej -w /ej/01-LangChain python:3.13.18-slim \
  sh -c "python -m venv /tmp/venv && . /tmp/venv/bin/activate && pip install -r requirements.txt && python asistente.py"
```

**Con Python 3.13 instalado**, desde esta carpeta:

```bash
python -m venv .venv && . .venv/bin/activate      # en Windows: .venv\Scripts\activate
pip install -r requirements.txt
python asistente.py                                # toma OLLAMA_URL=http://localhost:11435
python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
```

La corrida escribe en `corrida/` la respuesta de la tarea 1 y el inventario después de la tarea 2. El verificador sale con 0 si las dos tareas pasan.

## La falla provocada: sin memoria

```bash
python asistente.py --sin-memoria
python ../00-Comun/verificar.py --respuesta corrida-sin-memoria/respuesta-consulta.md --inventario-despues corrida-sin-memoria/inventario-despues.json
```

El mismo agente, sin *checkpointer*: cada tarea empieza de cero, y la tarea 2 («del mismo tramo») llega sin la conversación anterior. Lo que hizo el modelo, en `SALIDA.md`.

## Lo que no comprueba

- Que el modelo acierte siempre: es una corrida, con un modelo chico en CPU. Otra corrida puede pedir otras herramientas.
- El verificador común juzga la respuesta por los números que aparecen y el inventario por sus campos ([`00-Comun/README.md`](../00-Comun/README.md), «Lo que no comprueba»).
