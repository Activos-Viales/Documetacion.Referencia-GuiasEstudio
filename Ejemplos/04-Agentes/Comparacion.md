# EJ-N11.16 · La tabla de contraste: el mismo enunciado en seis marcos

**Qué es.** Una fila por marco, con el mismo enunciado para todos: el asistente de inspección de [`00-Comun/`](00-Comun/ENUNCIADO.md) (EJ-N11.9), que consulta los bacheos sin reparar de un tramo y anota uno nuevo. Cada celda dice dónde pone ese marco cada pieza, tal como salió de su ejemplo. No es un ranking: ninguna fila «gana». Sirve para ver qué hace cada marco y qué deja a otro.

**De dónde sale.** De las seis `SALIDA.md` de la carpeta, todas del 2026-12-09:

| Familia | Marco | Ejemplo | Carpeta |
| --- | --- | --- | --- |
| Construir (el agente es tu programa) | LangChain, con LangGraph | EJ-N11.10 | [`01-LangChain/`](01-LangChain/SALIDA.md) |
| Construir | OpenAI Agents SDK | EJ-N11.11 | [`02-Agents-SDK/`](02-Agents-SDK/SALIDA.md) |
| Construir | Microsoft Agent Framework (MAF), con la forma de Semantic Kernel (SK) al lado | EJ-N11.12 | [`03-Agent-Framework/`](03-Agent-Framework/SALIDA.md) |
| Organizar (el agente es un agente de código que ya existe) | BMad Method | EJ-N11.13 | [`04-BMAD/`](04-BMAD/SALIDA.md) |
| Organizar | Agent OS | EJ-N11.14 | [`05-Agent-OS/`](05-Agent-OS/SALIDA.md) |
| Organizar | Agent Skills (especificación abierta) | EJ-N11.15 | [`06-Agent-Skills/`](06-Agent-Skills/SALIDA.md) |

No hay nada que correr aquí: en lugar de una `SALIDA.md`, la tabla trae su cotejo al final, en «Cotejo». Si una celda no sale de una corrida, lo dice. Una raya (—) es una celda vacía; por qué está vacía se explica más abajo, en «Las celdas vacías».

## La tabla, primera parte: dónde va cada pieza

| Marco | Agente | Herramienta | Orquestación | Memoria | Skill |
| --- | --- | --- | --- | --- | --- |
| **LangChain** | Uno: `create_agent(modelo, tools=[…], system_prompt=…, checkpointer=…)` en `asistente.py` | Funciones de Python con `@tool` (`consultar_defectos`, `registrar_bacheo`) que llaman a `inventario.py` | — (un solo agente). El bucle (pedir herramienta, ejecutarla, volver al modelo) lo corre el grafo de LangGraph que arma `create_agent` | `InMemorySaver()` (el *checkpointer*) con un `thread_id`. Sin él, la tarea 2 falla | — |
| **Agents SDK** | Dos `Agent`: `recepcion` (consulta) y `registrador` (registra) | Funciones con `@function_tool`; la descripción sale del *docstring* | El *handoff*: `recepcion` ve una herramienta más, `transfer_to_registrador`, y al pedirla la conversación sigue con `registrador`. Con el filtro `handoff_filters.remove_all_tools` | `SQLiteSession("inspeccion-1")`: la sesión pasa de 4 a 8 elementos entre la tarea 1 y la 2 | — |
| **MAF** | Uno: `cliente.AsAIAgent(instructions, name, tools)`. Las instrucciones viajan aparte de los mensajes, en las opciones de cada llamada | Métodos de C# con `[Description]`, convertidos con `AIFunctionFactory.Create` (`HerramientasMaf.cs`) | — (un solo agente). Las herramientas las ejecuta el eslabón de invocación que agrega `AsAIAgent` | `AgentSession` (`CreateSessionAsync()`), que se pasa en cada `RunAsync`: la tarea 2 empieza con 5 mensajes | — |
| *SK, al lado de MAF* | No hay un objeto agente: un `Kernel` con el servicio de chat, el plugin y `FunctionChoiceBehavior.Auto()` | Los mismos métodos con `[KernelFunction]`, en un plugin: el modelo los ve como `Inspeccion_consultar_defectos` | — (un solo bucle). Las funciones las ejecuta el eslabón `UseKernelFunctionInvocation()`; sin él, nadie las ejecuta | `ChatHistory`, que el programa completa en cada tarea (termina con 9 mensajes) | — |
| **BMad Method** | Roles, escritos como skills de agente: `bmad-agent-analyst` («Mary, the Business Analyst»), `-pm`, `-architect`, `-po`, `-ux-designer`, `-dev`. El que trabaja es el agente de código donde se instalan | — (usa las del agente de código) | La persona llama cada rol o flujo; la skill `bmad` es el asesor de la instalación. Sin sesión corrida | Los documentos que escriben los roles en el repositorio. Dónde y con qué nombre: SIN VERIFICAR (no se corrió una sesión) | Todo es skill: 24 skills de trabajo y 2 registros de módulo, con el formato de Agent Skills |
| **Agent OS** | — (no trae agentes ni roles: trabaja el agente de código) | — | — (la deja al agente de código) | Los **estándares** del proyecto, en `agent-os/standards/` con un índice, que se inyectan cuando la tarea los pide. Los escribe el equipo (según el script y el README, leído, no corrido: la corrida no llega a crearlos) | — (trae **comandos**, no skills: cinco archivos en `commands/agent-os/`) |
| **Agent Skills** | — (cualquier agente de código que lea el formato; el ejemplo instala para Claude Code y Codex) | — (no son funciones: son instrucciones) | — | — (una skill guarda un procedimiento, no lo que pasó en una sesión) | Dos: `consultar-bacheos/SKILL.md` y `registrar-bacheo/SKILL.md`, esta con `references/formato-del-registro.md` |

## La tabla, segunda parte: qué deja, en qué se apoya, con qué versión y cuándo conviene

| Marco | Archivos que deja | Se apoya en | Versión (corrida del 2026-12-09) | Cuándo conviene |
| --- | --- | --- | --- | --- |
| **LangChain** | Sólo tu código (`asistente.py`, `inventario.py`, `requirements.txt`). La corrida escribe la respuesta y el inventario en `corrida/` | LangGraph (el grafo y el estado); `langchain-ollama`, que habla con la API nativa del servidor Ollama local | `langchain` 1.5.2, `langgraph` 1.2.25, `langchain-ollama` 1.2.0; Python 3.13.18 | Para armar el agente en Python con piezas que se cambian (modelo, herramientas, memoria) y, si el proceso es largo y con estado, orquestarlo con LangGraph (T-N11.4.1) |
| **Agents SDK** | Sólo tu código (`asistente.py`, `inventario.py`, `requirements.txt`); la corrida, en `corrida/` | El paquete `openai` (3.66.0) y la API de *Chat Completions*, aquí la `/v1` del servidor Ollama local, sin clave (`OpenAIChatCompletionsModel`); la traza, apagada con `set_tracing_disabled(True)` | `openai-agents` 0.26.2; Python 3.13.18 | Para escribir tu propio bucle con pocas piezas, y cuando un agente le tiene que pasar el trabajo a otro (T-N11.4.2) |
| **MAF** | Sólo tu código: el proyecto `src/EJ-N11.12.Asistente/`; la corrida, en `corrida-maf/` | `Microsoft.Extensions.AI` (`IChatClient`) con `OllamaSharp`, que habla con la API nativa del servidor Ollama local | `Microsoft.Agents.AI` 1.26.0, `Microsoft.Extensions.AI` 10.11.0, `OllamaSharp` 5.5.0; .NET SDK 10.0.403 | Para armar el agente en .NET (T-N11.4.3) |
| *SK, al lado de MAF* | El mismo proyecto; la corrida, en `corrida-sk/` | El mismo `IChatClient`, convertido con `AsChatCompletionService()` | `Microsoft.SemanticKernel` 1.81.0 | Cuando el proyecto ya lo usa; para empezar uno nuevo, MAF, su sucesor (T-N11.4.3) |
| **BMad Method** | `.claude/skills/` con 26 carpetas de skill y `skills-lock.json` (repositorio, etiqueta, commit y hash de cada skill) | La CLI `skills` (1.9.1), que copia los módulos con el formato de Agent Skills, y `git` para clonarlos; un agente de código para usarlos | `bmad-method` 7.2.1; módulos en la etiqueta `v7.2.1`, commit `5b9138e`; Node 26.14.0 | Para repartir el desarrollo entre roles, como un equipo, con el reparto escrito y versionado (T-N11.5.1) |
| **Agent OS** | En la corrida con `v3.0.0`, ninguno: la instalación en el proyecto se detiene después de «Configuration:» y sale con 1 (los dos motivos, en su `SALIDA.md`; están corregidos en la rama `main`, sin etiqueta nueva). Según el script (leído, no corrido), una instalación que termina crea `agent-os/standards/` con su `index.yml` y los comandos en `.claude/commands/agent-os/`. **Estándares no copia ninguno:** los busca en `profiles/<perfil>/standards/`, y el perfil `default` no trae esa carpeta. Los escribe el equipo, con `/discover-standards` | Un agente de código que lee comandos; `bash` y `git` para instalar | Etiqueta `v3.0.0`, commit `809fb4e` (2026-01-20) | En un proyecto que ya tiene código y convenciones, para que el agente escriba como el equipo; en un proyecto vacío no hay estándares que descubrir (T-N11.5.2) |
| **Agent Skills** | `.agents/skills/<skill>/` (la copia), `.claude/skills/<skill>` (un enlace a la copia) y `skills-lock.json` | Un agente de código que lea el formato; la CLI `skills` para instalar | Especificación consultada el 2026-12-09 (número de versión: SIN VERIFICAR); CLI `skills` 1.9.1; Node 26.14.0 | Para escribir una capacidad una vez y que la usen varios agentes de código (T-N11.5.3). No conviene si el comportamiento tiene que valer siempre: eso no lo garantiza una skill (T-N11.3.3) |

**Lo que dice la columna «Cuándo conviene».** Es el criterio de esta guía, sacado de la pregunta de la sección de cada marco, no lo que promete el fabricante. Las corridas no lo prueban: un mismo enunciado chico no mide un proceso largo ni un equipo.

**El perfil de Agent OS, en la fuente.** El script de instalación arma la carpeta de origen así: `local profile_standards="$BASE_DIR/profiles/$profile_name/standards"`, y si no encuentra nada imprime «No standards to install (profile is empty)». En la etiqueta `v3.0.0` el perfil `default` trae sólo `profiles/default/global/tech-stack.md` (lista de la `SALIDA.md`), y en `main` (commit `e892e61`) también. Consultados el 2026-12-09: [el script en `v3.0.0`](https://github.com/buildermethods/agent-os/blob/v3.0.0/scripts/project-install.sh), [el script en `e892e61`](https://github.com/buildermethods/agent-os/blob/e892e61d322759165e7d9173e92c1010406c9f4d/scripts/project-install.sh) y [el árbol de `main`](https://github.com/buildermethods/agent-os/tree/e892e61d322759165e7d9173e92c1010406c9f4d/profiles/default). Que la instalación saque `tech-stack.md` de otro lado no se probó: la corrida con `v3.0.0` no llega a ese paso.

## Lo que verificó cada uno

El verificador común (`00-Comun/verificar.py`) mira la respuesta de la tarea 1 y el inventario después de la tarea 2.

| Marco | Tarea 1 | Tarea 2 | La falla provocada |
| --- | --- | --- | --- |
| LangChain | PASA | PASA | Sin memoria: el modelo pide `registrar_bacheo` con `tramo='el mismo tramo'`, la herramienta lo rechaza, tarea 2 NO PASA |
| Agents SDK | PASA | PASA en la corrida 3; NO PASA en las corridas 1 y 2 («Anoté…» sin llamar a la herramienta) | El km 32: la herramienta lo rechaza por fuera del tramo, tarea 2 NO PASA |
| MAF | PASA | PASA | El tramo `T-12`, que no existe: la herramienta lo rechaza con los tramos válidos, NO PASA las dos |
| SK | PASA | PASA | La primera corrida, sin `UseKernelFunctionInvocation()`: el modelo pide la función, nadie la ejecuta y la respuesta llega vacía (sin verificador) |
| BMad Method | Sin corrida: pide una sesión con un agente de código y un modelo | Ídem | Sin `git`: «spawn git ENOENT», sale con 1 y no instala nada |
| Agent OS | Ídem | Ídem | Sin `--profile`: «Profile not found: test-profile», sale con 1 |
| Agent Skills | Ídem | Ídem | La `description` sin comillas: la CLI la rechaza («YAML parse error»), aunque el verificador de forma la deja pasar |

La familia de construir se verificó con las dos tareas; la de organizar, sólo con lo que deja en el proyecto. Las dos filas no dicen lo mismo, y esta tabla no las suma.

## Las celdas vacías

- **Herramienta, en las tres de organizar.** No definen herramientas: usan las del agente de código donde se instalan. Es la señal de familia: quien construye escribe sus herramientas; quien organiza le escribe instrucciones a un agente que ya las tiene.
- **Orquestación, en LangChain, MAF y SK.** El enunciado se resuelve con un solo agente, así que no hay a quién pasarle el trabajo. El Agents SDK la llena porque su ejemplo parte el trabajo en dos a propósito, para mostrar el *handoff*.
- **Skill, en las tres de construir.** El asistente es un programa: lo que haría una skill lo hacen las instrucciones del agente y el código de las herramientas.
- **Memoria, en Agent Skills.** Una skill es un procedimiento, no un registro de la conversación; «el mismo tramo» lo resuelve el agente con su propia conversación, como pide el paso 1 de `registrar-bacheo`.
- **Agente, en Agent OS y Agent Skills.** El agente es el de código; BMad Method, en cambio, llama «agente» a un rol escrito como skill.

## Registrar: una función o unas instrucciones

La tarea 2 es la misma; quién hace cada parte cambia.

| Qué | En la familia de construir (`registrar_bacheo`) | En Agent Skills (`registrar-bacheo/SKILL.md`) |
| --- | --- | --- |
| Qué decide el modelo | Tres argumentos: tramo, progresiva y área | Todo: lee el archivo, valida, pide confirmación, escribe |
| Quién valida las reglas | El código: rechazó `'el mismo tramo'`, el km 32 y `T-12` en las corridas | El agente, siguiendo el paso 2 y `references/formato-del-registro.md` |
| Quién pone `id`, `fechaAlta` y `autorAlta` | El código; el autor sale de la variable `INSPECTOR` y el modelo no lo ve | El agente, que pregunta quién pidió si no lo sabe (paso 4) |
| Quién escribe `inventario.json` | El código | El agente, con sus propias herramientas |
| Qué se probó | Las dos tareas, con el verificador | La forma de la skill y su instalación; que un agente la siga: SIN VERIFICAR |

En la función, la regla se cumple aunque el modelo se equivoque: el código la hace cumplir. En la skill, la regla es una instrucción, y se cumple si el agente la sigue. Por eso, en las dos, la prueba es el inventario después de la tarea, no lo que el asistente dice que hizo: la corrida 1 del Agents SDK contestó «Anoté un bacheo…» sin haber anotado nada.

## Lo que mostraron las corridas, de un marco a otro

- **El texto no prueba la acción.** En el Agents SDK, el registrador dijo que anotó sin llamar a la herramienta, dos corridas seguidas. El verificador lo vio porque mira el inventario.
- **La descripción de una herramienta es contexto.** En LangChain, con «por ejemplo RN99990020» en la descripción del parámetro, la falla sin memoria pasó: el modelo tomó el tramo del ejemplo. Se sacó y se volvió a correr.
- **Pedir no es ejecutar.** En SK, el modelo pidió la función y, sin el eslabón de invocación, nadie la ejecutó. En los tres marcos de construir, la línea `[código]` de la corrida es la que muestra que algo se ejecutó.
- **Sin memoria, «el mismo tramo» no existe.** La falla de LangChain lo muestra con la misma pregunta que en las otras corridas pasa.

## Tu fila

Para un marco que no estudiaste, a partir de su ejemplo. Cada celda, con la ruta del archivo o la línea de la salida de donde la sacaste; si no sale de una corrida, «SIN VERIFICAR».

| Marco | Agente | Herramienta | Orquestación | Memoria | Skill | Archivos que deja | Se apoya en | Versión | Cuándo conviene |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | ¿Qué objeto o archivo es el agente? | ¿Cómo se declara una herramienta? | ¿Quién le pasa el trabajo a quién? | ¿Dónde queda la conversación entre una tarea y otra? | ¿Qué empaqueta instrucciones? | ¿Qué queda en el repositorio? | ¿Qué capa de abajo usa? | ¿Etiqueta o versión con la que se repite? | Una frase, con su motivo |

## Lo que no se comparó

- **La velocidad.** Los tiempos de cada `SALIDA.md` son de un modelo chico en CPU, en una máquina compartida, y cada marco hace un número distinto de llamadas: no se comparan entre filas.
- **La calidad con otro modelo.** Todas las corridas usan `qwen3.5:4b` en el servidor Ollama local, con el razonamiento apagado y un tope de 256 tokens. Con otro modelo, las fallas pueden ser otras.
- **El Claude Agent SDK.** Se menciona en T-N11.4.2, sin ejemplo ni fila.
- **El prompt estructurado.** No es un marco: es un archivo que se escribe una vez y se reusa, en [`09-Prompt-Estructurado/`](09-Prompt-Estructurado/README.md) (EJ-N11.17, T-N11.3.4), sin fila.
- **Los marcos de organizar, resolviendo las tareas.** Piden una sesión con un agente de código y un modelo; no se corrió ninguna.

## Cotejo

Una revisión de un compañero contra la lista de verificación de la plantilla de la fila (T-N11.6.2, parte 7), hecha el 2026-12-09 sobre este archivo y las carpetas `00-Comun/` a `07-Skill-Del-Caso/`.

**Qué se cotejó.** Las siete filas de las dos partes de la tabla y las listas de abajo, celda por celda, contra la `SALIDA.md` de su carpeta y, donde la celda nombra código, contra el archivo (`asistente.py`, `inventario.py`, `requirements.txt`, los `.cs` de `03-Agent-Framework/src/`, los `SKILL.md`). Por ejemplo: los 4 y 8 elementos de `SQLiteSession` (`02-Agents-SDK/SALIDA.md`), los 5 mensajes con que empieza la tarea 2 de MAF y los 9 del `ChatHistory` de SK (`03-Agent-Framework/SALIDA.md`), las 24 skills y los 2 registros de módulo de BMad Method (`04-BMAD/SALIDA.md`), la etiqueta `v3.0.0` y el commit `809fb4e` de Agent OS (`05-Agent-OS/SALIDA.md`), las versiones de cada paquete y el modelo de «Lo que no se comparó».

**Resultado.** Las celdas coinciden con su fuente. Lo que sale de leer un script y no de una corrida lo dice en la celda: los archivos y los estándares de Agent OS. Lo que no se corrió dice SIN VERIFICAR: dónde escribe sus documentos BMad Method y el número de versión de la especificación de Agent Skills.

**La lista de verificación de la plantilla:**
- [x] Cada celda remite a un archivo o a una línea de la `SALIDA.md`, o dice SIN VERIFICAR: la fuente de cada fila es la `SALIDA.md` de su carpeta («De dónde sale»), y las celdas que salen de leer un script lo dicen.
- [x] Cada «—» tiene su motivo: en la misma celda o en «Las celdas vacías».
- [x] La versión es fija y tiene fecha: la de la corrida del 2026-12-09; la especificación de Agent Skills, con su fecha de consulta.
- [x] «Cuándo conviene» va rotulada como criterio, debajo de la segunda parte.
- [x] Las dos partes de la tabla no dicen «PASA» ni «NO PASA»: eso va en «Lo que verificó cada uno», separado por familia.

**La orden que repite una verificación sin modelo.** Desde esta carpeta, con la carpeta montada en sólo lectura y la imagen de EJ-N11.10, `python:3.13.18-slim` (`python@sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7`); 2026-12-09, a las 20:27 (hora de Argentina):

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej/01-LangChain python:3.13.18-slim \
  python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md \
    --inventario-despues corrida/inventario-despues.json
```

```text
== Tarea 1, la consulta: corrida/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]
```

Es la misma salida que registra `01-LangChain/SALIDA.md`: el verificador lee los dos archivos de la corrida y no usa el modelo.
