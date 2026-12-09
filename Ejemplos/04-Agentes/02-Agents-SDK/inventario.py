"""Las dos herramientas del asistente de inspección, sin ningún marco.

Este archivo es igual en 01-LangChain/ y en 02-Agents-SDK/: cada marco envuelve las mismas dos
funciones a su manera (un decorador distinto), y así se ve qué pone el marco y qué pone el código.
Los datos son ILUSTRATIVOS: una copia de ../00-Comun/datos/inventario.json.
"""
import json
import os
import shutil
import uuid
from datetime import datetime
from pathlib import Path

ORIGINAL = Path(__file__).resolve().parent.parent / "00-Comun" / "datos" / "inventario.json"

# La identidad la pone el código, no el modelo: no es un parámetro de ninguna herramienta.
AUTOR = os.environ.get("INSPECTOR", "inspector.ejemplo")


class Inventario:
    """La copia de trabajo del inventario: el original de 00-Comun no se toca."""

    def __init__(self, copia: Path):
        copia.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(ORIGINAL, copia)
        self.ruta = copia

    def _leer(self) -> dict:
        return json.loads(self.ruta.read_text(encoding="utf-8"))

    def _tramo(self, datos: dict, codigo: str):
        return next((t for t in datos["tramos"] if t["codigo"] == codigo), None)

    def consultar_defectos(self, tramo: str) -> str:
        """Sólo lee. Devuelve los bacheos sin reparar del tramo, o un error con su motivo."""
        datos = self._leer()
        if self._tramo(datos, tramo) is None:
            validos = ", ".join(t["codigo"] for t in datos["tramos"])
            salida = {"error": f"El tramo {tramo} no está en el inventario. Tramos válidos: {validos}."}
        else:
            salida = {"tramo": tramo, "bacheosSinReparar": [
                {"progresivaKm": b["progresivaKm"], "areaM2": b["areaM2"], "estado": b["estado"]}
                for b in datos["bacheos"] if b["tramo"] == tramo and b["estado"] != "Reparado"]}
        texto = json.dumps(salida, ensure_ascii=False)
        print(f"   [código] consultar_defectos(tramo={tramo!r}) -> {texto}", flush=True)
        return texto

    def registrar_bacheo(self, tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Escribe. Agrega un bacheo Detectado con id, fecha y autor, o devuelve un error con su motivo."""
        datos = self._leer()
        t = self._tramo(datos, tramo)
        if t is None:
            salida = {"error": f"El tramo {tramo} no está en el inventario. No se registró nada."}
        elif not t["progresivaOrigenKm"] <= progresiva_km <= t["progresivaDestinoKm"]:
            salida = {"error": f"La progresiva {progresiva_km} está fuera del tramo {tramo} "
                               f"(km {t['progresivaOrigenKm']} a km {t['progresivaDestinoKm']}). No se registró nada."}
        elif area_m2 <= 0:
            salida = {"error": "El área tiene que ser mayor que cero. No se registró nada."}
        else:
            nuevo = {"id": str(uuid.uuid4()), "tramo": tramo, "progresivaKm": progresiva_km, "areaM2": area_m2,
                     "estado": "Detectado", "fechaAlta": datetime.now().astimezone().isoformat(timespec="seconds"),
                     "autorAlta": AUTOR}
            datos["bacheos"].append(nuevo)
            self.ruta.write_text(json.dumps(datos, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            salida = {"registrado": nuevo}
        texto = json.dumps(salida, ensure_ascii=False)
        print(f"   [código] registrar_bacheo(tramo={tramo!r}, progresiva_km={progresiva_km!r}, "
              f"area_m2={area_m2!r}) -> {texto}", flush=True)
        return texto
