# EJ-N11.11 · El asistente de inspección con el Agents SDK de OpenAI

**Qué es.** El asistente del ejemplo común ([`00-Comun/`](../00-Comun/README.md), EJ-N11.9) armado con el Agents SDK de OpenAI (`openai-agents`), en Python, y repartido entre dos agentes: `recepcion` consulta y, cuando le piden anotar, le pasa el trabajo a `registrador` (un *handoff*). Corre contra la API compatible con OpenAI (`/v1`) del servidor Ollama local, **sin clave de OpenAI**. Todos los datos son ILUSTRATIVOS. La corrida completa está en [`SALIDA.md`](SALIDA.md).

## Dónde está cada pieza

| Pieza | Dónde, en `asistente.py` |
| --- | --- |
| El modelo | `OpenAIChatCompletionsModel(model=…, openai_client=AsyncOpenAI(base_url=…/v1, api_key="sin-clave"))` |
| Las herramientas | `consultar_defectos` y `registrar_bacheo`: funciones con `@function_tool`, que llaman a `inventario.py`; la descripción y la de cada parámetro salen del *docstring* |
| Los agentes | `Agent(name="recepcion", tools=[consultar_defectos], handoffs=[handoff(registrador, …)])` y `Agent(name="registrador", tools=[registrar_bacheo])`, este con `tool_choice="required"` |
| La orquestación | el *handoff*: el modelo de `recepcion` ve una herramienta más, `transfer_to_registrador`, y al pedirla la conversación sigue con `registrador`. El filtro `handoff_filters.remove_all_tools` le pasa a `registrador` la conversación sin los pedidos ni los resultados de herramientas anteriores |
| La memoria | `SQLiteSession("inspeccion-1")`: guarda la conversación entre `Runner.run` y `Runner.run`; sin archivo, vive en memoria |

`inventario.py` no usa ningún marco: es el mismo archivo que en `01-LangChain/`. La identidad (`autorAlta`) la pone el código, con la variable `INSPECTOR`.

## Por qué el filtro en el *handoff*

Sin el filtro, el registrador contestó «Anoté un bacheo…» sin llamar a `registrar_bacheo`, y el verificador lo marcó: no había ningún bacheo nuevo. Con `tool_choice="required"` solo, tampoco la llamó. Con el filtro, la llamó. Las tres corridas están en `SALIDA.md` («Las corridas 1 y 2»). Si `tool_choice="required"` hace falta junto con el filtro no se separó: el código tiene los dos.

## Por qué no hace falta una clave

El SDK habla por omisión con la plataforma de OpenAI. Aquí se le da otro modelo: `OpenAIChatCompletionsModel`, que usa la API de *Chat Completions*, la que el servidor Ollama local ofrece en `/v1`, con un cliente que apunta a ese servidor. La clave (`api_key="sin-clave"`) no se valida. La traza, que el SDK manda por omisión a la plataforma de OpenAI, se apaga con `set_tracing_disabled(True)`.

## Versiones

Python 3.13.18; `openai-agents` 0.26.2 (`requirements.txt`, fijada con `==`). El paquete `openai` y los demás llegan con él: quedan en `SALIDA.md` (`pip freeze`). Servidor Ollama local 0.40.11, modelo `qwen3.5:4b`.

## El razonamiento, limitado

`qwen3.5:4b` piensa antes de responder, y sin límite gasta todos los tokens en pensar y devuelve el contenido vacío. Por `/v1`, el ejemplo manda `"reasoning_effort": "none"` (en `ModelSettings(extra_body=…)`) y un tope de 256 tokens (`max_tokens`).

## Cómo se corre

Primero, el servidor Ollama local encendido y con el modelo: [`servidor-local/`](../../06-Capa-IA/EJ-N12.25-Tres-Proveedores/servidor-local/README.md).

**Con Docker**, desde la carpeta `04-Agentes/`:

```bash
docker run --rm -it --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e OLLAMA_URL=http://guias-ia-gateway -v "$PWD":/ej -w /ej/02-Agents-SDK python:3.13.18-slim \
  sh -c "python -m venv /tmp/venv && . /tmp/venv/bin/activate && pip install -r requirements.txt && python asistente.py"
```

**Con Python 3.13 instalado**, desde esta carpeta:

```bash
python -m venv .venv && . .venv/bin/activate      # en Windows: .venv\Scripts\activate
pip install -r requirements.txt
python asistente.py                                # toma OLLAMA_URL=http://localhost:11435
python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
```

## La falla provocada: un bacheo fuera del tramo

```bash
python asistente.py --falla
python ../00-Comun/verificar.py --respuesta corrida-falla/respuesta-consulta.md --inventario-despues corrida-falla/inventario-despues.json
```

La tarea 2 pide el km 32, fuera del tramo (km 0 a km 12,5): el mismo error de tipeo que trae `00-Comun/falla/`. La herramienta no registra nada y devuelve el error con su motivo; el inventario queda igual, y el verificador marca la tarea 2.

## El Claude Agent SDK

Es otra cosa: el motor de un agente de código, como biblioteca. No tiene variante en este ejemplo.

## Lo que no comprueba

- Que el modelo acierte siempre: es una corrida, con un modelo chico en CPU.
- El verificador común juzga la respuesta por los números que aparecen y el inventario por sus campos ([`00-Comun/README.md`](../00-Comun/README.md), «Lo que no comprueba»).
