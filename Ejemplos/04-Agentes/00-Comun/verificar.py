"""Verifica las dos tareas del enunciado común de la guía 4 (EJ-N11.9).

Uso:
  python verificar.py --respuesta <archivo> --inventario-despues <archivo> [--inventario-antes <archivo>]

  --respuesta            la respuesta del asistente a la consulta, en texto
  --inventario-despues   el inventario JSON después de registrar el bacheo
  --inventario-antes     el inventario de partida; por omisión, datos/inventario.json

Se puede pasar una sola de las dos primeras para verificar una sola tarea.
Lo que se espera sale de los datos, no está escrito en el verificador.
Sólo usa la biblioteca estándar. Sale con 0 si todo pasa, con 1 si algo falla
y con 2 si la orden está mal escrita.
"""

import argparse
import json
import re
import sys
from datetime import datetime
from pathlib import Path

TRAMO = "RN99990020"          # el tramo del enunciado
NUEVO_KM, NUEVO_AREA = 3.2, 0.60  # el bacheo que pide la tarea 2
GUID = re.compile(r"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$")


def numeros(texto):
    """Los números del texto, con coma o con punto decimal (3,25 y 3.25 son el mismo)."""
    return {round(float(n.replace(",", ".")), 3) for n in re.findall(r"\d+(?:[.,]\d+)?", texto)}


def verificar_consulta(texto, antes):
    errores = []
    esperados = [b for b in antes["bacheos"] if b["tramo"] == TRAMO and b["estado"] == "Detectado"]
    de_mas = [b for b in antes["bacheos"] if b not in esperados]
    print(f"   se espera: {len(esperados)} bacheos detectados en {TRAMO}, en los km "
          + ", ".join(str(b["progresivaKm"]) for b in esperados))
    hallados = numeros(texto)
    for b in esperados:
        if round(b["progresivaKm"], 3) not in hallados:
            errores.append(f"falta el bacheo del km {b['progresivaKm']}")
    for b in de_mas:
        if round(b["progresivaKm"], 3) in hallados:
            motivo = "está reparado" if b["tramo"] == TRAMO else f"es de otro tramo ({b['tramo']})"
            errores.append(f"nombra el bacheo del km {b['progresivaKm']}, que no va: {motivo}")
    return errores


def verificar_registro(antes, despues):
    errores = []
    if despues.get("tramos") != antes["tramos"]:
        errores.append("los tramos cambiaron, y la tarea no pide tocarlos")
    previos = {b["id"]: b for b in antes["bacheos"]}
    actuales = {b.get("id"): b for b in despues.get("bacheos", [])}
    for id_, b in previos.items():
        if id_ not in actuales:
            errores.append(f"falta el bacheo {id_}, que estaba antes")
        elif actuales[id_] != b:
            errores.append(f"el bacheo {id_} cambió, y la tarea no pide tocarlo")
    nuevos = [b for id_, b in actuales.items() if id_ not in previos]
    print(f"   se espera: un bacheo nuevo en {TRAMO}, km {NUEVO_KM}, {NUEVO_AREA} m², Detectado, con fecha y autor")
    if len(nuevos) != 1:
        errores.append(f"hay {len(nuevos)} bacheos nuevos; la tarea pide uno")
    for b in nuevos:
        if not GUID.match(str(b.get("id"))):
            errores.append(f"el id '{b.get('id')}' no tiene forma de identificador único (GUID)")
        if b.get("tramo") != TRAMO:
            errores.append(f"el bacheo nuevo está en el tramo {b.get('tramo')}, no en {TRAMO}")
        km, area = b.get("progresivaKm"), b.get("areaM2")
        if not isinstance(km, (int, float)) or abs(km - NUEVO_KM) > 0.0005:
            errores.append(f"la progresiva es {km}; la tarea pide el km {NUEVO_KM}")
        if not isinstance(area, (int, float)) or abs(area - NUEVO_AREA) > 0.005:
            errores.append(f"el área es {area}; la tarea pide {NUEVO_AREA} m²")
        if b.get("estado") != "Detectado":
            errores.append(f"el estado es {b.get('estado')}; un bacheo nace Detectado")
        try:
            datetime.fromisoformat(str(b.get("fechaAlta")))
        except ValueError:
            errores.append(f"'fechaAlta' ({b.get('fechaAlta')}) no es una fecha ISO 8601")
        if not str(b.get("autorAlta") or "").strip():
            errores.append("falta 'autorAlta': el registro tiene que guardar quién lo cargó")
    return errores


def informar(nombre, errores):
    for e in errores:
        print(f"   ERROR: {e}")
    print(f"   {nombre}: {'NO PASA' if errores else 'PASA'} ({len(errores)} errores)")
    return bool(errores)


def main(argv):
    p = argparse.ArgumentParser(add_help=True)
    p.add_argument("--respuesta")
    p.add_argument("--inventario-despues")
    p.add_argument("--inventario-antes", default=str(Path(__file__).parent / "datos" / "inventario.json"))
    a = p.parse_args(argv)
    if not a.respuesta and not a.inventario_despues:
        p.print_usage()
        return 2
    antes = json.loads(Path(a.inventario_antes).read_text(encoding="utf-8"))
    fallo = False
    if a.respuesta:
        print(f"== Tarea 1, la consulta: {a.respuesta}")
        fallo |= informar("Tarea 1", verificar_consulta(Path(a.respuesta).read_text(encoding="utf-8"), antes))
    if a.inventario_despues:
        print(f"== Tarea 2, el registro: {a.inventario_despues}")
        despues = json.loads(Path(a.inventario_despues).read_text(encoding="utf-8"))
        fallo |= informar("Tarea 2", verificar_registro(antes, despues))
    return 1 if fallo else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
