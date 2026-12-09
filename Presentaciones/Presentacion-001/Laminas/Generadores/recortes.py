#!/usr/bin/env python3
"""Recortes para proyectar de las pizarras de las guías (Presentación 001).

Lee fuentes/recortes.def.json y escribe, por recorte, un PNG de 1920 × 1080 en
Laminas/: una franja de rótulo arriba (80 px) y debajo el área de la pizarra,
renderizada por Inkscape desde su SVG. El recorte no cambia el contenido: es
el mismo dibujo, ampliado. Con "aislar", lo que queda fuera de la zona se pinta
de blanco, para que no aparezcan pedazos de la pieza vecina.

Cada recorte pasa dos controles antes de escribirse:
- ningún texto queda cortado por el borde de la zona visible;
- todo texto visible cumple la legibilidad de comun.py (x ≥ 2 % del alto),
  salvo las «vistas», que muestran una pizarra entera para señalarla, no para leerla.

Uso:  python3 Generadores/recortes.py --pizarras <carpeta de las pizarras> [id ...]
      (la carpeta tiene una subcarpeta por pizarra, con su .svg; ver el LEEME)
"""
import argparse
import json
import os
import sys
import tempfile

from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import comun  # noqa: E402
import medir  # noqa: E402

DEF = os.path.join(comun.FUENTES_DIR, 'recortes.def.json')
FRANJA = 80                       # alto de la franja de rótulo
AREA_ALTO = comun.ALTO - FRANJA   # 1000
RAZON = comun.ANCHO / AREA_ALTO   # 1,92
TOL = 1.5                         # tolerancia de borde, en unidades del SVG


def region(zona, margen, lienzo):
    """Rectángulo de razón 1,92 que contiene la zona con su margen, dentro del lienzo."""
    x, y, w, h = zona
    zw, zh = w + 2 * margen, h + 2 * margen
    if zw / zh < RAZON:
        rw, rh = zh * RAZON, zh
    else:
        rw, rh = zw, zw / RAZON
    cx, cy = x + w / 2, y + h / 2
    x0 = min(max(cx - rw / 2, 0), max(lienzo[0] - rw, 0))
    y0 = min(max(cy - rh / 2, 0), max(lienzo[1] - rh, 0))
    return (x0, y0, rw, rh)


def dentro(t, r):
    return (t['x'] >= r[0] - TOL and t['y'] >= r[1] - TOL and
            t['x'] + t['w'] <= r[0] + r[2] + TOL and t['y'] + t['h'] <= r[1] + r[3] + TOL)


def toca(t, r):
    return not (t['x'] + t['w'] <= r[0] + TOL or t['x'] >= r[0] + r[2] - TOL or
                t['y'] + t['h'] <= r[1] + TOL or t['y'] >= r[1] + r[3] - TOL)


def zonas(rec):
    """La zona es un rectángulo [x, y, w, h] o una lista de rectángulos (una escalera)."""
    z = rec['zona']
    return [tuple(z)] if isinstance(z[0], (int, float)) else [tuple(r) for r in z]


def envolvente(rs):
    x0 = min(r[0] for r in rs)
    y0 = min(r[1] for r in rs)
    return (x0, y0, max(r[0] + r[2] for r in rs) - x0, max(r[1] + r[3] for r in rs) - y0)


def controlar(rec, textos, lienzo):
    """Devuelve (region, escala, visibles, cortados, ilegibles)."""
    if rec.get('vista'):
        z = (0, 0, lienzo[0], lienzo[1])
        r = region(z, 0, (1e9, 1e9))
        r = (z[0] - (r[2] - z[2]) / 2, z[1] - (r[3] - z[3]) / 2, r[2], r[3])
        vis = [r]
    else:
        zs = zonas(rec)
        r = region(envolvente(zs), rec.get('margen', 24), lienzo)
        vis = zs if rec.get('aislar') else [r]
    escala = comun.ANCHO / r[2]
    visibles = [t for t in textos if any(dentro(t, v) for v in vis)]
    cortados = [t for t in textos if any(toca(t, v) for v in vis) and t not in visibles]
    ilegibles = []
    if not rec.get('vista'):
        ilegibles = [t for t in visibles if (t['cuerpo'] or 0) * escala < comun.CUERPO_MIN_PX]
    return r, escala, visibles, cortados, ilegibles


def franja(img, izq, der):
    d = ImageDraw.Draw(img)
    fb = ImageFont.truetype(comun.FUENTES[('sans', 'b')], 40)
    fn = ImageFont.truetype(comun.FUENTES[('sans', 'n')], 40)
    d.rectangle((0, 0, comun.ANCHO, FRANJA - 1), fill=comun.PALETA['fondo'])
    d.text((40, FRANJA / 2), izq, font=fb, fill=comun.PALETA['tinta'], anchor='lm')
    d.text((comun.ANCHO - 40, FRANJA / 2), der, font=fn, fill=comun.PALETA['gris-texto'], anchor='rm')
    d.line((0, FRANJA - 2, comun.ANCHO, FRANJA - 2), fill=comun.PALETA['barra'], width=3)
    wi = d.textlength(izq, font=fb)
    wd = d.textlength(der, font=fn)
    return wi + wd + 40 * 3 <= comun.ANCHO


def construir(rec, pizarras, cache):
    svg = os.path.join(pizarras, rec['pizarra'])
    if svg not in cache:
        cache[svg] = (medir.textos(svg), medir.lienzo(svg))
    textos, lienzo = cache[svg]
    r, escala, visibles, cortados, ilegibles = controlar(rec, textos, lienzo)
    fallas = []
    if cortados:
        fallas.append('texto cortado: ' + '; '.join('«%s» (%.0f,%.0f,%.0f,%.0f)' % (
            t['texto'][:40], t['x'], t['y'], t['w'], t['h']) for t in cortados[:6]))
    if ilegibles:
        peor = min(ilegibles, key=lambda t: t['cuerpo'])
        fallas.append('%d textos bajo el 2 %% (el peor: cuerpo %g × %.3f = %.1f px)' % (
            len(ilegibles), peor['cuerpo'], escala, peor['cuerpo'] * escala))
    with tempfile.TemporaryDirectory() as d:
        png = os.path.join(d, 'area.png')
        x0, y0, w, h = r
        comun.render(svg, png, (x0, y0, x0 + w, y0 + h), ancho=comun.ANCHO)
        area = Image.open(png).convert('RGB')
    if area.size != (comun.ANCHO, AREA_ALTO):
        area = area.resize((comun.ANCHO, AREA_ALTO), Image.LANCZOS)
    if rec.get('aislar'):
        px = lambda v, o: (v - o) * escala  # noqa: E731
        m = Image.new('RGB', area.size, comun.PALETA['fondo'])
        for zx, zy, zw, zh in zonas(rec):
            caja = (int(px(zx, x0)), int(px(zy, y0)), int(px(zx + zw, x0) + 1), int(px(zy + zh, y0) + 1))
            m.paste(area.crop(caja), caja[:2])
        area = m
    img = Image.new('RGB', (comun.ANCHO, comun.ALTO), comun.PALETA['fondo'])
    img.paste(area, (0, FRANJA))
    if not franja(img, rec['rotulo'], rec['origen']):
        fallas.append('el rótulo no entra en la franja')
    salida = os.path.join(comun.RAIZ, rec['archivo'])
    img.save(salida, optimize=True)
    cuerpos = [t['cuerpo'] for t in visibles if t['cuerpo']]
    minimo = min(cuerpos) * escala if cuerpos else 0
    return {'id': rec['id'], 'archivo': rec['archivo'], 'escala': round(escala, 3),
            'region': [round(v, 1) for v in r], 'textos': len(visibles),
            'cuerpo_min_px': round(minimo, 1), 'eh_min': round(comun.eh(minimo), 4),
            'vista': bool(rec.get('vista')), 'fallas': fallas}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--pizarras', default=os.environ.get('PIZARRAS'), required=False)
    ap.add_argument('ids', nargs='*')
    a = ap.parse_args()
    if not a.pizarras:
        sys.exit('Falta --pizarras <carpeta> (o la variable PIZARRAS).')
    d = json.load(open(DEF, encoding='utf-8'))
    cache, informe, malas = {}, [], 0
    for rec in d['recortes']:
        if a.ids and rec['id'] not in a.ids:
            continue
        res = construir(rec, a.pizarras, cache)
        informe.append(res)
        estado = 'FALLA' if res['fallas'] else 'ok'
        malas += bool(res['fallas'])
        print('%-5s %-36s esc %.3f  min %5.1f px  %%EH %.2f %%  %s%s' % (
            estado, res['archivo'], res['escala'], res['cuerpo_min_px'], res['eh_min'] * 100,
            '(vista) ' if res['vista'] else '', ' | '.join(res['fallas'])))
    if not a.ids:
        json.dump(informe, open(os.path.join(comun.FUENTES_DIR, 'recortes.medicion.json'), 'w',
                               encoding='utf-8'), ensure_ascii=False, indent=1)
    sys.exit(1 if malas else 0)


if __name__ == '__main__':
    main()
