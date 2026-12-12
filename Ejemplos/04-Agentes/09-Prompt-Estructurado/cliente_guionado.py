"""EJ-N11.17 · Cliente guionado para un prompt estructurado.

Hace, sin modelo, lo que hace un agente de código antes de llamar al modelo:
lee el archivo del prompt, reemplaza los argumentos y arma el texto que le
llega al modelo. Las reglas de reemplazo son las que documenta Claude Code
para los archivos de comando (consultada el 2026-12-10):

- $ARGUMENTS: todo lo escrito después del nombre de la orden, tal cual.
- $ARGUMENTS[N] y $N: el argumento N, contando desde 0; si no vino, queda
  el texto literal ($1 sigue diciendo $1).
- $nombre: un argumento declarado en «arguments» del encabezado; si no vino,
  queda vacío.
- Si se pasan argumentos y ningún marcador recibe uno, se agrega al final
  «ARGUMENTS: <lo escrito>».
- Los argumentos se separan como en la consola: "dos palabras" es uno solo.

El control del final (que no falte ningún argumento) es de este ejemplo, no
del agente: según su documentación, Claude Code manda el texto igual.

Uso:
  python cliente_guionado.py <archivo> [--quien persona|modelo] [--argumentos "<texto>"]
Sale con 0 si el texto pasa el control, con 1 si falta un argumento y con 2
si quien invoca no puede invocar el prompt.
"""

import argparse
import re
import shlex
import sys
from pathlib import Path


def leer_encabezado(texto):
    """Separa el encabezado YAML (sólo «clave: valor», una línea por clave) del cuerpo."""
    lineas = texto.splitlines()
    if not lineas or lineas[0].strip() != "---":
        return {}, texto
    fin = next(i for i in range(1, len(lineas)) if lineas[i].strip() == "---")
    campos = {}
    for linea in lineas[1:fin]:
        clave, _, valor = linea.partition(":")
        valor = valor.strip()
        if valor.startswith("[") and valor.endswith("]"):
            valor = [v.strip() for v in valor[1:-1].split(",") if v.strip()]
        elif len(valor) >= 2 and valor[0] == valor[-1] and valor[0] in "\"'":
            valor = valor[1:-1]
        campos[clave.strip()] = valor
    return campos, "\n".join(lineas[fin + 1:]).strip("\n") + "\n"


def expandir(cuerpo, nombres, crudo):
    """Reemplaza los marcadores. Devuelve el texto y lo que pasó con cada uno."""
    args = shlex.split(crudo)
    recibio = False
    faltan = []

    def reemplazar(m):
        nonlocal recibio
        marca = m.group(1)
        if marca == "ARGUMENTS":
            recibio = True
            return crudo
        indice = m.group(2) or m.group(3)
        if indice is not None:
            n = int(indice)
            if n < len(args):
                recibio = True
                return args[n]
            faltan.append(f"${marca} (posición {n}: queda el texto literal)")
            return m.group(0)
        if marca in nombres:
            recibio = True  # un marcador con nombre cuenta aunque quede vacío
            n = nombres.index(marca)
            if n < len(args):
                return args[n]
            faltan.append(f"${marca} (posición {n}: queda vacío)")
            return ""
        return m.group(0)  # un $algo que no es marcador no se toca

    patron = re.compile(r"\$(ARGUMENTS\[(\d+)\]|ARGUMENTS|(\d+)|[A-Za-z_][A-Za-z0-9_]*)")
    texto = patron.sub(reemplazar, cuerpo)
    if crudo.strip() and not recibio:
        texto = texto.rstrip("\n") + f"\n\nARGUMENTS: {crudo}\n"
    return texto, args, faltan


def main():
    p = argparse.ArgumentParser()
    p.add_argument("archivo")
    p.add_argument("--quien", choices=["persona", "modelo"], default="persona")
    p.add_argument("--argumentos", default="")
    a = p.parse_args()

    ruta = Path(a.archivo)
    campos, cuerpo = leer_encabezado(ruta.read_text(encoding="utf-8"))
    orden = "/" + ruta.stem
    nombres = campos.get("arguments", [])
    if isinstance(nombres, str):
        nombres = nombres.split()

    print(f"Archivo: {ruta}")
    print(f"Orden: {orden} {a.argumentos}".rstrip())
    print(f"Quién invoca: {a.quien}")
    for clave in ("description", "argument-hint", "arguments", "disable-model-invocation"):
        print(f"  {clave}: {campos.get(clave, '(no está)')}")

    if a.quien == "modelo" and str(campos.get("disable-model-invocation", "false")).lower() == "true":
        print(f"BLOQUEADO: disable-model-invocation: true. Sólo la persona lo corre, escribiendo {orden}.")
        print("No se armó ningún texto para el modelo.")
        return 2

    texto, args, faltan = expandir(cuerpo, nombres, a.argumentos)
    print(f"Argumentos separados: {args}")
    for i, nombre in enumerate(nombres):
        valor = args[i] if i < len(args) else ""
        print(f"  ${nombre} = «{valor}»" + ("" if i < len(args) else " (no vino)"))
    print("----- texto que le llega al agente -----")
    print(texto, end="")
    print("----- fin del texto -----")
    print(f"Caracteres: {len(texto)}")

    if faltan:
        print("CONTROL DEL EJEMPLO: NO PASA. Falta:")
        for f in faltan:
            print(f"  - {f}")
        print("Según su documentación, Claude Code mandaría este texto igual.")
        return 1
    print("CONTROL DEL EJEMPLO: PASA (todos los argumentos vinieron).")
    return 0


if __name__ == "__main__":
    sys.exit(main())
