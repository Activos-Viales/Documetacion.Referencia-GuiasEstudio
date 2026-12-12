#!/usr/bin/env python3
"""Verificador de las láminas de la Presentación 001. Sale con 1 si algo falla.

Controles:
 1. Cada lámina del orden de proyección (fuentes/orden.json) existe y mide 1920 × 1080.
 2. Láminas nuevas, con las cajas reales de Inkscape sobre su SVG:
    - todo renglón queda dentro de su contenedor y a 24 px o más del borde;
    - ningún renglón se pisa con otro;
    - todo renglón cumple la legibilidad (x ≥ 2 % del alto).
 3. Recortes (con --pizarras): ningún texto cortado y todos legibles, salvo las vistas.
 4. Calibración: la altura de la x medida en un render de 40 px de cuerpo
    alcanza el mínimo (21,6 px).
 5. Con --prohibidos <archivo>: ningún texto visible ni archivo de la carpeta
    nombra un término de la lista (infraestructura propia y jerga de las notas de
    trabajo). La lista vive fuera de este repo; sin ella, el control avisa y no corre.
 6. Con --final: no queda ninguna celda pendiente en la lámina de los dos planes.

Uso:  python3 Generadores/verificar.py [--pizarras <carpeta>] [--prohibidos <archivo>] [--final]
"""
import argparse
import glob
import json
import os
import re
import sys
import tempfile

from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import comun  # noqa: E402
import medir  # noqa: E402


def cargar_terminos(ruta):
    """Lee el archivo de términos: un JSON con dos listas de expresiones regulares.

    - "prohibidos": infraestructura y fuentes privadas; en ningún texto, ni siquiera en una vista.
    - "jerga": la de las notas de trabajo; en los archivos de esta carpeta y en lo que se lee al
      proyectar. Las vistas no se leen: su rótulo queda como está (el recorte no cambia contenido).

    El archivo vive fuera de este repo, porque la lista misma nombraría lo que se quiere ocultar.
    """
    d = json.load(open(ruta, encoding='utf-8'))
    return d.get('prohibidos', []), d.get('jerga', [])


def solapa(a, b, tol=1.0):
    return not (a[0] + a[2] <= b[0] + tol or b[0] + b[2] <= a[0] + tol or
                a[1] + a[3] <= b[1] + tol or b[1] + b[3] <= a[1] + tol)


def calibrar():
    with tempfile.TemporaryDirectory() as d:
        svg = os.path.join(d, 'x.svg')
        png = os.path.join(d, 'x.png')
        open(svg, 'w').write('<svg xmlns="http://www.w3.org/2000/svg" width="400" height="200" viewBox="0 0 400 200">'
                             '<rect width="400" height="200" fill="#fff"/><text x="20" y="120" font-family="DejaVu Sans" '
                             'font-size="40" fill="#000">xxxxxx</text></svg>')
        comun.render(svg, png, ancho=400)
        im = Image.open(png).convert('L')
        filas = [y for y in range(im.size[1]) if any(im.getpixel((x, y)) < 128 for x in range(im.size[0]))]
        return filas[-1] - filas[0] + 1


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--pizarras', default=os.environ.get('PIZARRAS'))
    ap.add_argument('--final', action='store_true')
    ap.add_argument('--prohibidos', default=os.environ.get('PROHIBIDOS'),
                    help='JSON con las listas "prohibidos" y "jerga" (control 5)')
    a = ap.parse_args()
    fallas, textos_visibles = [], []
    if a.prohibidos and not os.path.isfile(a.prohibidos):
        fallas.append('no existe el archivo de términos %s' % a.prohibidos)
        PROHIBIDOS, JERGA = [], []
    elif a.prohibidos:
        PROHIBIDOS, JERGA = cargar_terminos(a.prohibidos)
    else:
        PROHIBIDOS, JERGA = [], []

    orden = json.load(open(os.path.join(comun.FUENTES_DIR, 'orden.json'), encoding='utf-8'))
    for item in orden['laminas']:
        f = os.path.join(comun.RAIZ, item['archivo'])
        if not os.path.exists(f):
            if not item.get('pendiente'):
                fallas.append('falta %s' % item['archivo'])
            continue
        tam = Image.open(f).size
        if tam != (comun.ANCHO, comun.ALTO):
            fallas.append('%s mide %s' % (item['archivo'], tam))
    print('1. orden: %d láminas' % len(orden['laminas']))

    for ident in json.load(open(os.path.join(comun.FUENTES_DIR, 'nuevas.json'))):
        svg = os.path.join(comun.FUENTES_DIR, ident + '.svg')
        mapa = {m['id']: m for m in json.load(open(os.path.join(comun.FUENTES_DIR, ident + '.mapa.json')))}
        reales = []
        # medir.textos renombra los <text> en orden de documento; los ids r001… del mapa siguen ese orden
        ts = medir.textos(svg)
        ids = sorted(mapa)
        if len(ts) != len(ids):
            fallas.append('%s: %d renglones en el SVG y %d en el mapa' % (ident, len(ts), len(ids)))
        peor = 1.0
        for t, tid in zip(ts, ids):
            m = mapa[tid]
            if t['texto'] != m['texto'].strip():
                fallas.append('%s: el renglón %s no coincide con el mapa' % (ident, tid))
            c = m['contenedor']
            caja = (t['x'], t['y'], t['w'], t['h'])
            dentro = (caja[0] >= c[0] - 1 and caja[1] >= c[1] - 1 and
                      caja[0] + caja[2] <= c[0] + c[2] + 1 and caja[1] + caja[3] <= c[1] + c[3] + 1)
            if not dentro:
                fallas.append('%s: «%s» se sale de su contenedor' % (ident, m['texto'][:40]))
            if (caja[0] < 24 or caja[1] < 24 or caja[0] + caja[2] > comun.ANCHO - 24 or
                    caja[1] + caja[3] > comun.ALTO - 24):
                fallas.append('%s: «%s» a menos de 24 px del borde' % (ident, m['texto'][:40]))
            peor = min(peor, comun.eh(m['cuerpo']))
            reales.append((caja, m['texto']))
            textos_visibles.append((m['texto'], True))
        for i in range(len(reales)):
            for j in range(i + 1, len(reales)):
                if solapa(reales[i][0], reales[j][0]):
                    fallas.append('%s: se pisan «%s» y «%s»' % (ident, reales[i][1][:30], reales[j][1][:30]))
        if peor < comun.EH_MIN:
            fallas.append('%s: %%EH mínimo %.2f %%' % (ident, peor * 100))
        print('2. %-14s %3d renglones, %%EH mínimo %.2f %% (espectador más lejano: %.1f × alto de la imagen)' % (
            ident, len(ts), peor * 100, 2 * peor * 100))

    if a.pizarras:
        import recortes
        d = json.load(open(recortes.DEF, encoding='utf-8'))
        cache = {}
        for rec in d['recortes']:
            svg = os.path.join(a.pizarras, rec['pizarra'])
            if svg not in cache:
                cache[svg] = (medir.textos(svg), medir.lienzo(svg))
            r, esc, vis, cortados, ilegibles = recortes.controlar(rec, *cache[svg])
            textos_visibles.extend((t['texto'], not rec.get('vista')) for t in vis)
            if cortados:
                fallas.append('%s: %d textos cortados' % (rec['id'], len(cortados)))
            if ilegibles:
                fallas.append('%s: %d textos bajo el 2 %%' % (rec['id'], len(ilegibles)))
            mins = [t['cuerpo'] * esc for t in vis if t['cuerpo']]
            print('3. %-12s escala %.3f, %%EH mínimo %.2f %%%s' % (
                rec['id'], esc, comun.eh(min(mins)) * 100 if mins else 0, ' (vista)' if rec.get('vista') else ''))
    else:
        print('3. recortes: sin --pizarras, no se controlan')

    xh = calibrar()
    if xh < comun.X_MIN_PX:
        fallas.append('calibración: la x de 40 px mide %d px' % xh)
    print('4. calibración: la x de un cuerpo de 40 px mide %d px (mínimo %.1f)' % (xh, comun.X_MIN_PX))

    archivos = [f for f in glob.glob(os.path.join(comun.RAIZ, '**', '*'), recursive=True)
                if os.path.isfile(f) and f.endswith(('.md', '.json', '.py', '.svg'))]
    if not a.prohibidos:
        print('AVISO 5. sin --prohibidos <archivo>: los términos prohibidos y la jerga NO se controlan')
    for f in archivos:
        s = open(f, encoding='utf-8', errors='replace').read()
        for p in PROHIBIDOS + JERGA:
            if re.search(p, s):
                fallas.append('%s nombra «%s»' % (os.path.relpath(f, comun.RAIZ), p))
    for t, legible in textos_visibles:
        for p in PROHIBIDOS + (JERGA if legible else []):
            if re.search(p, t):
                fallas.append('texto visible «%s» nombra «%s»' % (t[:40], p))
    print('5. términos prohibidos: %d archivos y %d textos visibles revisados' % (len(archivos), len(textos_visibles)))

    dp = json.load(open(os.path.join(comun.FUENTES_DIR, 'LP-dos-planes.def.json'), encoding='utf-8'))
    pend = json.dumps(dp, ensure_ascii=False).count('"pendiente": true')
    print('6. celdas pendientes en los dos planes: %d%s' % (pend, ' (falla con --final)' if pend and a.final else ''))
    if a.final and pend:
        fallas.append('quedan %d celdas pendientes en LP-dos-planes' % pend)

    for f in fallas:
        print('FALLA', f)
    print('RESULTADO:', 'FALLA (%d)' % len(fallas) if fallas else 'ok')
    sys.exit(1 if fallas else 0)


if __name__ == '__main__':
    main()
