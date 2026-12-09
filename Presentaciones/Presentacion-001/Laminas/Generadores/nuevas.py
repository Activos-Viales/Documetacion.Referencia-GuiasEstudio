#!/usr/bin/env python3
"""Compositor de las láminas nuevas de la Presentación 001 (1920 × 1080).

Lee fuentes/<ID>.def.json y escribe fuentes/<ID>.svg, fuentes/<ID>.mapa.json
(cada renglón con su contenedor, para el verificador) y el PNG de proyección
en Laminas/<archivo>. El SVG nunca se edita a mano: se cambia el .def.json y se
vuelve a correr.

El estilo es el de las pizarras de las guías: fondo blanco, tinta casi negra,
cajas grises, líneas finas, DejaVu Sans. Ningún texto baja de 40 px de cuerpo
(la compuerta de legibilidad de comun.py pide 39,3).

Bloques del .def.json (cada uno con x, y, w; los que fluyen, uno debajo del otro):
- "texto": un párrafo que se parte en renglones;
- "columna": una lista de bloques que fluyen hacia abajo, con "sep" entre ellos;
- "caja": un rectángulo con relleno y borde y su contenido (bloques "texto");
- "lista": viñetas;
- "descenso": paradas con rótulo a la izquierda, texto a la derecha y flecha
  entre paradas (el descenso del mapa-simple);
- "tabla": columnas y filas; una celda con "pendiente": true se dibuja a trazos
  y en gris (lo completa otra fase);
- "regla": una línea horizontal.

Uso:  python3 Generadores/nuevas.py [ID ...]     (sin ID: todas las de nuevas.json)
"""
import json
import os
import sys
from xml.sax.saxutils import escape

from PIL import ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import comun  # noqa: E402

P = comun.PALETA
FAM = {'n': ('sans', 'normal', 'normal'), 'b': ('sans', 'bold', 'normal'),
       'i': ('sans', 'normal', 'italic'), 'm': ('mono', 'normal', 'normal'),
       'mb': ('mono', 'bold', 'normal')}
TTF = {'n': ('sans', 'n'), 'b': ('sans', 'b'), 'i': ('sans', 'i'), 'm': ('mono', 'n'), 'mb': ('mono', 'b')}
HOLGURA = 1.03       # el ancho medido con PIL, más un 3 % (Inkscape aplica el interletrado)
INTERLINEA = 1.18
_fuentes = {}


def fuente(peso, cuerpo):
    k = (peso, cuerpo)
    if k not in _fuentes:
        _fuentes[k] = ImageFont.truetype(comun.FUENTES[TTF[peso]], cuerpo)
    return _fuentes[k]


def ancho(t, peso, cuerpo):
    return fuente(peso, cuerpo).getlength(t) * HOLGURA


def partir(texto, peso, cuerpo, w):
    renglones = []
    for parrafo in texto.split('\n'):
        actual = ''
        for palabra in parrafo.split(' '):
            prueba = (actual + ' ' + palabra) if actual else palabra
            if actual and ancho(prueba, peso, cuerpo) > w:
                renglones.append(actual)
                actual = palabra
            else:
                actual = prueba
        renglones.append(actual)
    return renglones


class Lamina:
    def __init__(self, d):
        self.d = d
        self.svg = []
        self.mapa = []          # renglones: id, texto, cuerpo, contenedor
        self.fallas = []
        self.n = 0
        self.cont = [(0, 0, comun.ANCHO, comun.ALTO)]

    # --- primitivas -------------------------------------------------------
    def renglon(self, x, y_base, t, peso, cuerpo, color, anclaje='start'):
        if not t.strip():
            return
        self.n += 1
        fam, w8, st = FAM[peso]
        familia = 'DejaVu Sans Mono' if fam == 'mono' else 'DejaVu Sans'
        tid = 'r%03d' % self.n
        self.svg.append(
            '<text id="%s" x="%.1f" y="%.1f" font-family="%s" font-size="%d" font-weight="%s" '
            'font-style="%s" fill="%s" text-anchor="%s" xml:space="preserve">%s</text>' % (
                tid, x, y_base, familia, cuerpo, w8, st, color, anclaje, escape(t)))
        self.mapa.append({'id': tid, 'texto': t, 'cuerpo': cuerpo, 'contenedor': self.cont[-1]})

    def rect(self, x, y, w, h, relleno, borde=None, trazos=False, grosor=2, radio=6):
        extra = ' stroke-dasharray="14 10"' if trazos else ''
        self.svg.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" rx="%d" fill="%s" '
                        'stroke="%s" stroke-width="%d"%s/>' % (
                            x, y, w, h, radio, P.get(relleno, relleno) if relleno else 'none',
                            P.get(borde, borde) if borde else 'none', grosor, extra))

    def linea(self, x1, y1, x2, y2, color='tinta', grosor=2, flecha=False):
        m = ' marker-end="url(#punta)"' if flecha else ''
        self.svg.append('<line x1="%.1f" y1="%.1f" x2="%.1f" y2="%.1f" stroke="%s" stroke-width="%d"%s/>' % (
            x1, y1, x2, y2, P.get(color, color), grosor, m))

    # --- bloques ----------------------------------------------------------
    def texto(self, b, x, y, w, dibujar=True):
        cuerpo = b.get('cuerpo', 40)
        peso = b.get('peso', 'n')
        if cuerpo < 40:
            self.fallas.append('cuerpo %d < 40: «%s»' % (cuerpo, b['texto'][:40]))
        color = P.get(b.get('color', 'tinta'), b.get('color', 'tinta'))
        rs = partir(b['texto'], peso, cuerpo, w)
        paso = cuerpo * INTERLINEA
        if dibujar:
            for i, r in enumerate(rs):
                base = y + cuerpo * 0.93 + i * paso
                if b.get('alinear') == 'centro':
                    self.renglon(x + w / 2, base, r, peso, cuerpo, color, 'middle')
                else:
                    self.renglon(x, base, r, peso, cuerpo, color)
        return len(rs) * paso - (paso - cuerpo * 1.17)

    def bloque(self, b, x, y, w, dibujar=True):
        t = b['tipo']
        f = getattr(self, 'b_' + t)
        return f(b, x + b.get('dx', 0), y, b.get('w', w), dibujar)

    def b_texto(self, b, x, y, w, dibujar=True):
        return self.texto(b, x, y, w, dibujar)

    def b_regla(self, b, x, y, w, dibujar=True):
        if dibujar:
            self.linea(x, y + 2, x + w, y + 2, b.get('color', 'barra'), 3)
        return 4

    def b_columna(self, b, x, y, w, dibujar=True):
        sep = b.get('sep', 16)
        h = 0
        for i, hijo in enumerate(b['bloques']):
            h += (sep if i else 0)
            h += self.bloque(hijo, x, y + h, w, dibujar)
        return h

    def b_caja(self, b, x, y, w, dibujar=True):
        pad = b.get('pad', 18)
        interior = dict(b, tipo='columna', bloques=b['contenido'])
        hc = self.b_columna(interior, x + pad, y + pad, w - 2 * pad, False)
        h = max(b.get('h', 0), hc + 2 * pad)
        if dibujar:
            pend = b.get('pendiente')
            self.rect(x, y, w, h, b.get('relleno', 'gris') if not pend else 'fondo',
                      b.get('borde', 'linea-suave') if not pend else 'pendiente', trazos=pend)
            self.cont.append((x, y, w, h))
            self.b_columna(interior, x + pad, y + pad, w - 2 * pad, True)
            self.cont.pop()
        return h

    def b_lista(self, b, x, y, w, dibujar=True):
        sep = b.get('sep', 10)
        sangria = b.get('sangria', 40)
        h = 0
        for i, it in enumerate(b['items']):
            h += (sep if i else 0)
            item = {'texto': it, 'cuerpo': b.get('cuerpo', 40), 'peso': b.get('peso', 'n')}
            if dibujar:
                self.renglon(x, y + h + item['cuerpo'] * 0.93, b.get('vineta', '·'), 'b', item['cuerpo'], P['tinta'])
            h += self.texto(item, x + sangria, y + h, w - sangria, dibujar)
        return h

    def b_descenso(self, b, x, y, w, dibujar=True):
        wr = b.get('ancho_rotulo', 260)
        sep = b.get('sep', 22)
        cuerpo = b.get('cuerpo', 40)
        pad = 10
        h = 0
        centros = []
        for i, p in enumerate(b['paradas']):
            h += (sep if i else 0)
            rot = {'texto': p['rotulo'], 'cuerpo': cuerpo, 'peso': 'b'}
            txt = {'texto': p['texto'], 'cuerpo': cuerpo}
            hr = self.texto(rot, 0, 0, wr - 2 * pad, False) + 2 * pad
            ht = self.texto(txt, 0, 0, w - wr - 24, False)
            hp = max(hr, ht + 2 * pad)
            if dibujar:
                self.rect(x, y + h, wr, hp, 'gris', 'linea-suave')
                self.cont.append((x, y + h, wr, hp))
                self.texto(rot, x + pad, y + h + (hp - hr) / 2 + pad, wr - 2 * pad)
                self.cont.pop()
                self.cont.append((x + wr + 24, y + h, w - wr - 24, hp))
                self.texto(txt, x + wr + 24, y + h + pad, w - wr - 24)
                self.cont.pop()
            centros.append((y + h, y + h + hp))
            h += hp
        if dibujar:
            for (a0, a1), (b0, b1) in zip(centros, centros[1:]):
                self.linea(x + wr / 2, a1, x + wr / 2, b0 - 2, 'tinta', 2, True)
        return h

    def b_tabla(self, b, x, y, w, dibujar=True):
        anchos = b['anchos']
        pad = b.get('pad', 12)
        cuerpo = b.get('cuerpo', 40)
        sep = b.get('sep', 8)
        h = 0
        for fi, fila in enumerate(b['filas']):
            enc = fila.get('encabezado', False)
            celdas = fila['celdas']
            alturas = []
            for ci, c in enumerate(celdas):
                c = c if isinstance(c, dict) else {'texto': c}
                cb = {'texto': c['texto'], 'cuerpo': c.get('cuerpo', cuerpo),
                      'peso': 'b' if (enc or ci == 0) else c.get('peso', 'i' if c.get('pendiente') else 'n'),
                      'color': 'pendiente' if c.get('pendiente') else 'tinta'}
                alturas.append(self.texto(cb, 0, 0, anchos[ci] - 2 * pad, False) + 2 * pad)
            hf = max(alturas)
            if dibujar:
                cx = x
                for ci, c in enumerate(celdas):
                    c = c if isinstance(c, dict) else {'texto': c}
                    pend = c.get('pendiente')
                    relleno = 'fondo' if pend else ('gris' if (enc or ci == 0) else 'nota')
                    self.rect(cx, y + h, anchos[ci] - 6, hf, relleno,
                              'pendiente' if pend else 'linea-suave', trazos=bool(pend))
                    cb = {'texto': c['texto'], 'cuerpo': c.get('cuerpo', cuerpo),
                          'peso': 'b' if (enc or ci == 0) else c.get('peso', 'i' if pend else 'n'),
                          'color': 'pendiente' if pend else 'tinta'}
                    self.cont.append((cx, y + h, anchos[ci] - 6, hf))
                    self.texto(cb, cx + pad, y + h + pad, anchos[ci] - 2 * pad - 6)
                    self.cont.pop()
                    cx += anchos[ci]
            h += hf + (sep if fi < len(b['filas']) - 1 else 0)
        return h

    # --- lámina -----------------------------------------------------------
    def componer(self):
        for b in self.d['bloques']:
            h = self.bloque(b, b['x'], b['y'], b['w'])
            fondo = b['y'] + h
            limite = b.get('hasta', comun.ALTO - 36)
            if fondo > limite:
                self.fallas.append('el bloque «%s» termina en %.0f y su límite es %d' % (
                    b.get('nombre', b['tipo']), fondo, limite))
        cab = ('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">\n'
               '<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" '
               'markerHeight="7" orient="auto"><path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>\n'
               '<rect width="%d" height="%d" fill="%s"/>\n') % (
                   comun.ANCHO, comun.ALTO, comun.ANCHO, comun.ALTO, P['tinta'],
                   comun.ANCHO, comun.ALTO, P['fondo'])
        return cab + '\n'.join(self.svg) + '\n</svg>\n'


def construir(ident):
    ruta = os.path.join(comun.FUENTES_DIR, ident + '.def.json')
    d = json.load(open(ruta, encoding='utf-8'))
    lam = Lamina(d)
    svg = lam.componer()
    s_svg = os.path.join(comun.FUENTES_DIR, ident + '.svg')
    with open(s_svg, 'w', encoding='utf-8') as f:
        f.write(svg)
    json.dump(lam.mapa, open(os.path.join(comun.FUENTES_DIR, ident + '.mapa.json'), 'w', encoding='utf-8'),
              ensure_ascii=False, indent=0)
    comun.render(s_svg, os.path.join(comun.RAIZ, d['meta']['archivo']))
    return d['meta']['archivo'], lam.fallas


def main():
    lista = json.load(open(os.path.join(comun.FUENTES_DIR, 'nuevas.json'), encoding='utf-8'))
    ids = sys.argv[1:] or lista
    malas = 0
    for i in ids:
        archivo, fallas = construir(i)
        malas += bool(fallas)
        print('%-5s %-34s %s' % ('FALLA' if fallas else 'ok', archivo, ' | '.join(fallas)))
    sys.exit(1 if malas else 0)


if __name__ == '__main__':
    main()
