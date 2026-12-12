#!/usr/bin/env python3
"""Mide los textos de un SVG: caja real (Inkscape --query-all) y cuerpo de letra.

Lo usan recortes.py, nuevas.py y verificar.py. Cada <text> recibe un id propio
en una copia temporal (el SVG de origen no se toca), Inkscape da su caja y el
cuerpo sale del atributo font-size del <text> o de su primer <tspan>.

Uso suelto:  python3 medir.py archivo.svg [y0 y1]   (lista los textos de esa franja)
"""
import os
import re
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

NS = '{http://www.w3.org/2000/svg}'
ALTURA_X = 0.55   # altura de la x de DejaVu Sans en em, medida en un render de Inkscape 1.4 (55 px a 100 px)


def _cuerpo(el, heredado):
    v = el.get('font-size')
    if v is None:
        m = re.search(r'font-size:\s*([\d.]+)', el.get('style', ''))
        v = m.group(1) if m else None
    return float(v) if v is not None else heredado


def textos(svg):
    """Devuelve [{'id','texto','cuerpo','x','y','w','h'}] en unidades del SVG."""
    ET.register_namespace('', 'http://www.w3.org/2000/svg')
    ET.register_namespace('xlink', 'http://www.w3.org/1999/xlink')
    arbol = ET.parse(svg)
    raiz = arbol.getroot()
    filas = []
    padres = {c: p for p in raiz.iter() for c in p}

    def heredado(el):
        cad, p = [], padres.get(el)
        while p is not None:
            cad.append(p)
            p = padres.get(p)
        c = None
        for q in reversed(cad):
            c = _cuerpo(q, c)
        return c

    n = 0
    for el in raiz.iter(NS + 'text'):
        n += 1
        tid = 'medir_t%05d' % n
        el.set('id', tid)
        c = _cuerpo(el, heredado(el))
        cuerpos = [c] if c else []
        for ts in el.iter(NS + 'tspan'):
            ct = _cuerpo(ts, c)
            if ct and ''.join(ts.itertext()).strip():
                cuerpos.append(ct)
        texto = ''.join(el.itertext()).strip()
        if not texto:
            continue
        filas.append({'id': tid, 'texto': texto, 'cuerpo': min(cuerpos) if cuerpos else None})
    with tempfile.TemporaryDirectory() as d:
        tmp = os.path.join(d, 'medir.svg')
        arbol.write(tmp, encoding='utf-8', xml_declaration=True)
        sal = subprocess.run(['inkscape', '--query-all', tmp], capture_output=True,
                             text=True, timeout=300).stdout
    cajas = {}
    for linea in sal.splitlines():
        p = linea.split(',')
        if len(p) == 5 and p[0].startswith('medir_t'):
            cajas[p[0]] = tuple(float(v) for v in p[1:])
    for f in filas:
        f['x'], f['y'], f['w'], f['h'] = cajas.get(f['id'], (0, 0, 0, 0))
    # el viewBox, para pasar de unidades del SVG a px del documento si difieren
    vb = raiz.get('viewBox')
    ancho_doc = float(re.match(r'[\d.]+', raiz.get('width', '0')).group(0) or 0)
    if vb and ancho_doc:
        esc = float(vb.split()[2]) / ancho_doc
        if abs(esc - 1) > 1e-6:
            for f in filas:
                for k in 'xywh':
                    f[k] *= esc
    return filas


def lienzo(svg):
    raiz = ET.parse(svg).getroot()
    vb = [float(v) for v in raiz.get('viewBox').split()]
    return vb[2], vb[3]


if __name__ == '__main__':
    fs = textos(sys.argv[1])
    y0 = float(sys.argv[2]) if len(sys.argv) > 2 else 0
    y1 = float(sys.argv[3]) if len(sys.argv) > 3 else 1e9
    for f in sorted(fs, key=lambda f: (round(f['y']), f['x'])):
        if y0 <= f['y'] <= y1:
            print('%6.0f %6.0f %5.0f %5.0f c%-4s %s' % (f['x'], f['y'], f['w'], f['h'],
                  ('%g' % f['cuerpo']) if f['cuerpo'] else '?', f['texto'][:70]))
