#!/usr/bin/env python3
"""Láminas nuevas de la Presentación 002, con el generador y el verificador de la 001.

No copia código: importa los de ../../Presentacion-001/Laminas/Generadores y les
cambia la carpeta (Laminas/ y fuentes/ de la 002). Los de la 001 no cambian.

Uso, desde Presentacion-002/Laminas:
  python3 Generadores/laminas.py generar [ID ...]          (sin ID: las de fuentes/nuevas.json)
  python3 Generadores/laminas.py verificar --prohibidos <archivo>

El control 6 del verificador (las celdas pendientes de la lámina de los dos
planes) es de la 001: en la 002 no hay esa lámina y el control no aplica.
"""
import io
import os
import sys

sys.dont_write_bytecode = True
AQUI = os.path.dirname(os.path.abspath(__file__))
GEN_001 = os.path.normpath(os.path.join(AQUI, '..', '..', '..', 'Presentacion-001', 'Laminas', 'Generadores'))
sys.path.insert(0, GEN_001)
import comun  # noqa: E402

comun.RAIZ = os.path.dirname(AQUI)
comun.FUENTES_DIR = os.path.join(comun.RAIZ, 'fuentes')


def generar(args):
    import nuevas
    sys.argv = [sys.argv[0]] + args
    nuevas.main()


def verificar(args):
    import builtins
    import verificar as v
    planes = os.path.join(comun.FUENTES_DIR, 'LP-dos-planes.def.json')

    def abrir(ruta, *a, **k):
        if ruta == planes and not os.path.exists(ruta):
            print('6. no aplica a la 002 (no tiene la lámina de los dos planes)')
            return io.StringIO('{}')
        return builtins.open(ruta, *a, **k)

    v.open = abrir
    sys.argv = [sys.argv[0]] + args
    v.main()


if __name__ == '__main__':
    orden = sys.argv[1] if len(sys.argv) > 1 else ''
    if orden not in ('generar', 'verificar'):
        sys.exit(__doc__)
    (generar if orden == 'generar' else verificar)(sys.argv[2:])
