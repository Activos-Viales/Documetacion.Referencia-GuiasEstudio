#!/usr/bin/env python3
"""Coteja una clasificación de pedidos contra lo acordado.

Uso:  python3 cotejar.py lo-acordado.md clasificacion.md

Por cada pedido clasificado mira cinco cosas:
  1. que el archivo del pedido exista;
  2. que la clase sea una de las cuatro;
  3. que el camino nombre el de su clase;
  4. que cada cita entre « » de «Lo acordado» esté, literal, en lo-acordado.md,
     y que un defecto traiga por lo menos una;
  5. que diga quién decide que entra.

No dice si la clasificación es la correcta: eso lo juzga una persona.
Sale con 0 si no falta nada y con 1 si falta algo.
"""
import os
import re
import sys

# clase -> palabra que tiene que nombrar su camino
CAMINO = {
    "defecto": "bug",
    "cambio chico": "issue y PR",
    "idea a evaluar": "assess",
    "cambio de intención": "spec",
}


def plano(texto):
    """El texto en una sola línea, para comparar sin que importen los saltos."""
    return re.sub(r"\s+", " ", texto).strip()


def main(ruta_acordado, ruta_clasificacion):
    acordado = plano(open(ruta_acordado, encoding="utf-8").read())
    texto = open(ruta_clasificacion, encoding="utf-8").read()
    carpeta = os.path.dirname(os.path.abspath(ruta_clasificacion))
    faltas = 0
    print(f"lo acordado: {ruta_acordado}   clasificación: {ruta_clasificacion}")
    bloques = re.split(r"^## +", texto, flags=re.M)[1:]
    for bloque in bloques:
        nombre, _, cuerpo = bloque.partition("\n")
        nombre = nombre.strip()
        campos = dict(re.findall(r"^- ([^:\n]+): *(.*)$", cuerpo, flags=re.M))
        clase = campos.get("Clase", "").strip()
        print(f"{nombre} · {clase or 'sin clase'}")
        lineas = []
        if os.path.isfile(os.path.join(carpeta, nombre)):
            lineas.append(("OK", "el pedido está en la carpeta"))
        else:
            lineas.append(("FALTA", "no encuentro el archivo del pedido"))
        if clase in CAMINO:
            lineas.append(("OK", "la clase es una de las cuatro"))
            palabra = CAMINO[clase]
            if palabra in campos.get("Camino", ""):
                lineas.append(("OK", f"el camino nombra «{palabra}»"))
            else:
                lineas.append(("FALTA", f"el camino de «{clase}» tiene que nombrar «{palabra}»"))
        else:
            lineas.append(("FALTA", "la clase no es una de las cuatro: " + ", ".join(CAMINO)))
        citas = re.findall(r"«([^»]+)»", campos.get("Lo acordado", ""))
        ajenas = [c for c in citas if plano(c) not in acordado]
        if ajenas:
            for cita in ajenas:
                lineas.append(("FALTA", f"la cita no está en lo acordado: «{cita}»"))
        elif citas:
            lineas.append(("OK", f"{len(citas)} cita(s) de lo acordado, literal(es)"))
        if clase == "defecto" and not citas:
            lineas.append(("FALTA", "un defecto necesita citar el criterio acordado que no se cumple"))
        if clase != "defecto" and not citas:
            lineas.append(("AVISO", "sin cita de lo acordado"))
        if campos.get("Decide que entra", "").strip():
            lineas.append(("OK", "dice quién decide que entra"))
        else:
            lineas.append(("FALTA", "no dice quién decide que entra"))
        for marca, mensaje in lineas:
            faltas += marca == "FALTA"
            print(f"  {marca:<6} {mensaje}")
    print(f"pedidos: {len(bloques)}   faltas: {faltas}")
    return 1 if faltas else 0


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1], sys.argv[2]))
