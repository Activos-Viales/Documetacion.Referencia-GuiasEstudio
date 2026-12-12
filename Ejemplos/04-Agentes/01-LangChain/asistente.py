"""EJ-N11.10 · El asistente de inspección con LangChain (y LangGraph debajo).

Dónde está cada pieza:
  - el modelo:       ChatOllama, contra el servidor Ollama local (OLLAMA_URL);
  - las herramientas: las dos funciones de inventario.py, envueltas con @tool;
  - el agente:       create_agent(modelo, herramientas, system_prompt=…);
  - la memoria:      el checkpointer InMemorySaver y el thread_id de la conversación.

Uso:
  python asistente.py                 las dos tareas del enunciado común, con memoria
  python asistente.py --sin-memoria   la falla provocada: el mismo agente, sin checkpointer
"""
import argparse
import os
import sys
import time
from importlib.metadata import version
from pathlib import Path

from langchain.agents import create_agent
from langchain.tools import tool
from langchain_ollama import ChatOllama
from langgraph.checkpoint.memory import InMemorySaver

from inventario import Inventario

OLLAMA_URL = os.environ.get("OLLAMA_URL", "http://localhost:11435")
MODELO = os.environ.get("MODELO", "qwen3.5:4b")

INSTRUCCIONES = (
    "Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, "
    "sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal."
)
TAREAS = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.",
]


def armar_agente(inventario: Inventario, con_memoria: bool):
    @tool
    def consultar_defectos(tramo: str) -> str:
        """Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado.
        No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
        """
        return inventario.consultar_defectos(tramo)

    @tool
    def registrar_bacheo(tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
            progresiva_km: dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).
            area_m2: el área en m² (número con punto decimal, por ejemplo 0.6).
        """
        return inventario.registrar_bacheo(tramo, progresiva_km, area_m2)

    # reasoning=False manda "think": false: sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío.
    modelo = ChatOllama(model=MODELO, base_url=OLLAMA_URL, temperature=0, num_predict=256, reasoning=False)
    return create_agent(
        modelo,
        tools=[consultar_defectos, registrar_bacheo],
        system_prompt=INSTRUCCIONES,
        checkpointer=InMemorySaver() if con_memoria else None,
    )


def mostrar(mensaje) -> None:
    """Una línea por mensaje nuevo de la conversación: quién lo puso y qué dice."""
    tipo = mensaje.type
    if tipo == "ai" and mensaje.tool_calls:
        for llamada in mensaje.tool_calls:
            print(f"   [modelo] pide {llamada['name']}({llamada['args']})")
    elif tipo == "ai":
        print(f"   [modelo] {mensaje.content}")
    elif tipo == "tool":
        pass  # el resultado ya lo imprimió el código de la herramienta, al ejecutarla


def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("--sin-memoria", action="store_true", help="falla provocada: sin checkpointer")
    args = p.parse_args()
    con_memoria = not args.sin_memoria
    carpeta = Path("corrida" if con_memoria else "corrida-sin-memoria")

    print(f"EJ-N11.10 · LangChain {version('langchain')} · LangGraph {version('langgraph')} · "
          f"langchain-ollama {version('langchain-ollama')}")
    print(f"modelo {MODELO} en {OLLAMA_URL} · memoria: {'InMemorySaver' if con_memoria else 'ninguna'}")
    inventario = Inventario(carpeta / "inventario-despues.json")
    agente = armar_agente(inventario, con_memoria)
    config = {"configurable": {"thread_id": "inspeccion-1"}, "recursion_limit": 8}

    for numero, tarea in enumerate(TAREAS, start=1):
        print(f"\n> Tarea {numero}: {tarea}")
        inicio = time.monotonic()
        ultimo = None
        nuevos = 1  # el mensaje de la persona
        # stream_mode="updates": cada paso del grafo (el modelo, las herramientas) entrega sus mensajes al terminar.
        for paso in agente.stream({"messages": [{"role": "user", "content": tarea}]}, config=config,
                                  stream_mode="updates"):
            for actualizacion in paso.values():
                for m in (actualizacion or {}).get("messages", []):
                    mostrar(m)
                    ultimo = m
                    nuevos += 1
        total = len(agente.get_state(config).values["messages"]) if con_memoria else nuevos
        print(f"   ({total} mensajes en la conversación · {time.monotonic() - inicio:.1f} s)")
        if numero == 1:
            (carpeta / "respuesta-consulta.md").write_text(ultimo.content + "\n", encoding="utf-8")

    print(f"\nRespuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json")
    return 0


if __name__ == "__main__":
    sys.exit(main())
