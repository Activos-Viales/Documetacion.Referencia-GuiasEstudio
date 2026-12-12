"""EJ-N11.11 · El asistente de inspección con el Agents SDK de OpenAI, contra el servidor Ollama local.

Dónde está cada pieza:
  - el modelo:        OpenAIChatCompletionsModel sobre la API compatible (/v1) del servidor Ollama local;
  - las herramientas: las dos funciones de inventario.py, envueltas con @function_tool;
  - los agentes:      «recepcion», que consulta, y «registrador», que anota: recepcion le pasa el
                      trabajo a registrador con un handoff;
  - la memoria:       una SQLiteSession, que guarda la conversación entre una tarea y la siguiente.

No hace falta ninguna clave: el servidor Ollama local no la valida. La traza, que por omisión se
manda a la plataforma de OpenAI, se apaga con set_tracing_disabled.

Uso:
  python asistente.py           las dos tareas del enunciado común
  python asistente.py --falla   la falla provocada: un bacheo en el km 32, fuera del tramo
"""
import argparse
import asyncio
import os
import sys
import time
from importlib.metadata import version
from pathlib import Path

from agents import (Agent, ModelSettings, OpenAIChatCompletionsModel, Runner, SQLiteSession,
                    function_tool, handoff, set_tracing_disabled)
from agents.extensions import handoff_filters
from openai import AsyncOpenAI

from inventario import Inventario

OLLAMA_URL = os.environ.get("OLLAMA_URL", "http://localhost:11435")
MODELO = os.environ.get("MODELO", "qwen3.5:4b")

TAREAS = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.",
]
TAREAS_FALLA = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 32 del mismo tramo.",
]


def armar_agentes(inventario: Inventario) -> Agent:
    @function_tool
    def consultar_defectos(tramo: str) -> str:
        """Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado.
        No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
        """
        return inventario.consultar_defectos(tramo)

    @function_tool
    def registrar_bacheo(tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
            progresiva_km: dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).
            area_m2: el área en m² (número con punto decimal, por ejemplo 0.6).
        """
        return inventario.registrar_bacheo(tramo, progresiva_km, area_m2)

    cliente = AsyncOpenAI(base_url=f"{OLLAMA_URL}/v1", api_key="sin-clave")
    modelo = OpenAIChatCompletionsModel(model=MODELO, openai_client=cliente)
    # reasoning_effort "none": sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío.
    ajustes = ModelSettings(temperature=0, max_tokens=256, extra_body={"reasoning_effort": "none"})

    # tool_choice="required": el registrador tiene que llamar a registrar_bacheo antes de contestar. Solo no
    # alcanzó (SALIDA.md, corrida 2): llamó con el filtro del handoff (corrida 3). Si hace falta junto al filtro,
    # no se separó. Después de una llamada, el SDK vuelve el tool_choice a "auto" (reset_tool_choice).
    registrador = Agent(
        name="registrador",
        instructions=("Anotás bacheos. Para anotar, siempre llamás a registrar_bacheo: nunca digas que anotaste "
                      "sin haberla llamado. Si la herramienta devuelve un error, lo decís tal cual. "
                      "Respondé en español, en una oración."),
        tools=[registrar_bacheo], model=modelo, model_settings=ajustes.resolve(ModelSettings(tool_choice="required")))
    recepcion = Agent(
        name="recepcion",
        instructions=("Sos el asistente de inspección de tramos. Para consultar bacheos usás consultar_defectos y "
                      "respondés en una o dos oraciones, sólo con sus datos, con las progresivas en km y coma decimal. "
                      "Si te piden anotar o registrar un bacheo, pasale el trabajo a registrador."),
        tools=[consultar_defectos], model=modelo, model_settings=ajustes,
        # El filtro saca de lo que recibe registrador los pedidos y resultados de herramientas anteriores
        # (consultar_defectos, que él no tiene, y el propio handoff): le llega la conversación en texto.
        handoffs=[handoff(registrador, input_filter=handoff_filters.remove_all_tools)])
    return recepcion


def mostrar(item) -> None:
    """Una línea por paso de la corrida: qué agente hizo qué."""
    agente = item.agent.name
    if item.type == "tool_call_item":
        crudo = item.raw_item
        print(f"   [{agente}] pide {crudo.name}({crudo.arguments})")
    elif item.type == "handoff_call_item":
        print(f"   [{agente}] pasa el trabajo: {item.raw_item.name}")
    elif item.type == "handoff_output_item":
        print(f"   [handoff] de {item.source_agent.name} a {item.target_agent.name}")
    elif item.type == "message_output_item":
        texto = "".join(c.text for c in item.raw_item.content if getattr(c, "text", None))
        print(f"   [{agente}] {texto}")


async def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("--falla", action="store_true", help="falla provocada: el km 32, fuera del tramo")
    args = p.parse_args()
    carpeta = Path("corrida-falla" if args.falla else "corrida")
    tareas = TAREAS_FALLA if args.falla else TAREAS

    set_tracing_disabled(True)
    print(f"EJ-N11.11 · openai-agents {version('openai-agents')} · openai {version('openai')}")
    print(f"modelo {MODELO} en {OLLAMA_URL}/v1 · memoria: SQLiteSession")
    inventario = Inventario(carpeta / "inventario-despues.json")
    recepcion = armar_agentes(inventario)
    sesion = SQLiteSession("inspeccion-1")  # sin archivo: la conversación vive en memoria

    for numero, tarea in enumerate(tareas, start=1):
        print(f"\n> Tarea {numero}: {tarea}")
        inicio = time.monotonic()
        # run_streamed: cada paso (pedido de herramienta, handoff, mensaje) se muestra cuando ocurre.
        resultado = Runner.run_streamed(recepcion, tarea, session=sesion, max_turns=6)
        async for evento in resultado.stream_events():
            if evento.type == "run_item_stream_event":
                mostrar(evento.item)
        guardados = len(await sesion.get_items())
        print(f"   (terminó {resultado.last_agent.name} · {guardados} elementos en la sesión · "
              f"{time.monotonic() - inicio:.1f} s)")
        if numero == 1:
            (carpeta / "respuesta-consulta.md").write_text(str(resultado.final_output) + "\n", encoding="utf-8")

    print(f"\nRespuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json")
    return 0


if __name__ == "__main__":
    sys.exit(asyncio.run(main()))
