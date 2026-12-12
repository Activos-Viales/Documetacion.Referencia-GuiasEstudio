#!/usr/bin/env python3
"""LG-MAP 2.0 · compositor de la pizarra del complemento de Mapas y GIS.

Método de LC-00 (Generadores/lc00.py): la definición en JSON es la fuente
única, este programa escribe el SVG con la biblioteca estándar y el SVG se
renderiza a PNG con Inkscape. El SVG nunca se edita a mano.

De LC-00 (vía LG-MAP 1.1) se conserva la tabla de anchos de DejaVu Sans y la
forma de medir el texto. La maquetación es nueva: la de la pizarra que pide la
el molde, con el molde del mapa-simple. Un descenso vertical por pasos;
cada paso es una banda con tres columnas: a la izquierda el paso, su pregunta
y sus temas; en el centro las cajas grises del artefacto, con la flecha al
siguiente; a la derecha el ejemplo, las notas, malo frente a bueno y las
remisiones.

Lee ../LG-MAP.def.json y escribe ../LG-MAP.svg.
Uso:  python3 Generadores/lgmap.py      (desde la carpeta LG-MAP-Mapas-Y-GIS)

El verificador (verificar_lgmap.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
"""
import json
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', 'Complemento-Mapas-Y-GIS')
DEF = os.path.join(RAIZ, 'LG-MAP.def.json')
SVG = os.path.join(RAIZ, 'LG-MAP.svg')


# ---------------------------------------------------------------------------
# Anchos de avance de DejaVu Sans (unidades de 1/2048 em), leídos una vez de
# los TTF instalados (hmtx) el 2026-12-08. Un carácter fuera de la tabla
# cuenta 1300 (0,63 em, por encima de casi todos). MARGEN cubre el redondeo.
# ---------------------------------------------------------------------------
CARS = ' !"#$%&\'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~áéíóúüñÁÉÍÓÚÜÑ¿¡«»·→←↓↑–—…“”‘’ªº×≥≤°'
ANCHOS = {
    'sans': '28b 335 3ae 6b4 517 79a 63d 233 31f 31f 400 6b4 28b 2e3 28b 2b2 517 517 517 517 517 517 517 517 517 517 2b2 2b2 6b4 6b4 6b4 43f 800 579 57d 596 629 50e 49a 633 604 25c 25c 53f 475 6e7 5fc 64c 4d3 64c 58f 514 4e3 5db 579 7e9 57b 4e3 57b 31f 2b2 31f 6b4 400 400 4e7 514 466 514 4ec 2d1 514 512 239 239 4a2 239 7cb 512 4e5 514 514 34a 42b 323 512 4bc 68b 4bc 4bc 433 517 2b2 517 6b4 4e7 4ec 239 4e5 512 512 512 579 50e 25c 64c 5db 5db 5fc 43f 335 4e5 4e5 28b 6b4 6b4 6b4 6b4 400 800 800 425 425 28b 28b 3c5 3c5 6b4 6b4 6b4 400',
    'sans-b': '2c9 3a6 42b 6b4 591 804 6fa 273 3a8 3a8 42f 6b4 30a 352 30a 2ec 591 591 591 591 591 591 591 591 591 591 333 333 6b4 6b4 6b4 4a4 800 631 619 5df 6a4 577 577 691 6b2 2fa 2fa 633 519 7f6 6b2 6cd 5dd 6cd 629 5c3 575 67f 631 8d3 62b 5cb 5cd 3a8 2ec 3a8 6b4 400 400 566 5ba 4be 5ba 56d 37b 5ba 5b2 2be 2be 552 2be 856 5b2 57f 5ba 5ba 3f2 4c3 3d3 5b2 537 764 529 537 4a8 5b2 2ec 5b2 6b4 566 56d 2be 57f 5b2 5b2 5b2 631 577 2fa 6cd 67f 67f 6b2 4a4 3a6 52b 52b 30a 6b4 6b4 6b4 6b4 400 800 800 542 542 30a 30a 483 483 6b4 6b4 6b4 400',
    'cond': '249 2e2 34f 608 494 6d7 59d 1fa 2cf 2cf 399 608 249 299 249 26d 494 494 494 494 494 494 494 494 494 494 26d 26d 608 608 608 3d2 733 4ec 4f0 507 58b 48c 424 594 56a 21f 21f 4b8 402 636 562 5aa 457 5aa 500 492 465 545 4ec 71e 4ee 465 4ee 2cf 26d 2cf 608 399 399 469 492 3f5 492 46e 288 492 490 200 200 42b 200 703 490 467 492 492 2f5 3c0 2d2 490 442 5e3 442 442 3c7 494 26d 494 608 469 46e 200 467 490 490 490 4ec 48c 21f 5aa 545 545 562 3d2 2e2 467 467 249 608 608 608 608 399 733 733 3ba 3ba 249 249 364 364 608 608 608 399',
    'cond-b': '281 348 3c0 608 502 736 647 234 34a 34a 3c3 608 2bc 2fd 2bc 2a1 502 502 502 502 502 502 502 502 502 502 2e1 2e1 608 608 608 42d 733 592 57c 548 5fa 4eb 4eb 5e8 606 2ad 2ad 594 496 72a 606 61e 546 61e 58b 52f 4e9 5d8 592 7f1 58d 536 538 34a 2a1 34a 608 399 399 4db 527 444 527 4e2 321 527 520 277 277 4c9 277 780 520 4f2 527 527 38d 449 371 520 4b1 6a6 4a4 4b1 430 520 2a1 520 608 4db 4e2 277 4f2 520 520 520 592 4eb 2ad 61e 5d8 5d8 606 42d 348 4a6 4a6 2bc 608 608 608 608 399 733 733 4bb 4bb 2bc 2bc 40f 40f 608 608 608 399',
    'mono': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
    'mono-b': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
}
MARGEN = 1.03
ANCHO = {k: dict(zip(CARS, (int(h, 16) for h in v.split()))) for k, v in ANCHOS.items()}
FAMILIA = {'sans': 'DejaVu Sans', 'cond': 'DejaVu Sans Condensed', 'mono': 'DejaVu Sans Mono'}
INTERLINEA = 1.2


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fam + ('-b' if peso == 'b' else '')]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


ASC = 0.93   # ascenso de DejaVu Sans en em: línea base = arriba + ASC·px


# ---------------------------------------------------------------------------
# Corridas: un texto con **negrita**, `mono` y [[id en gris]]
# ---------------------------------------------------------------------------
def corridas(texto, base):
    out = []
    for trozo in re.split(r'(\*\*[^*]+\*\*|`[^`]+`|\[\[[^\]]+\]\])', texto):
        if not trozo:
            continue
        e = dict(base)
        if trozo.startswith('**'):
            e['peso'] = 'b'
            trozo = trozo[2:-2]
        elif trozo.startswith('`'):
            e['fam'] = 'mono'
            trozo = trozo[1:-1]
        elif trozo.startswith('[['):
            e['color'] = 'id'
            e['peso'] = 'r'
            trozo = trozo[2:-2]
        e['t'] = trozo
        out.append(e)
    return out


def partir(runs, ancho_max):
    """Parte una lista de corridas en renglones que no pasan de ancho_max."""
    fichas = []
    for r in runs:
        for p in re.split(r'(\s+)', r['t']):
            if p:
                fichas.append((' ' if p.isspace() else p, r))
    lineas, w = [[]], 0.0
    for p, r in fichas:
        pw = ancho_texto(p, r['fam'], r['peso'], r['px'])
        if p == ' ':
            if lineas[-1]:
                lineas[-1].append((p, r))
                w += pw
            continue
        if w + pw > ancho_max and lineas[-1]:
            while lineas[-1] and lineas[-1][-1][0] == ' ':
                lineas[-1].pop()
            lineas.append([])
            w = 0.0
        if pw > ancho_max:   # palabra más larga que el renglón: se corta por carácter
            trozo = ''
            for c in p:
                if ancho_texto(trozo + c, r['fam'], r['peso'], r['px']) > ancho_max and trozo:
                    lineas[-1].append((trozo, r))
                    lineas.append([])
                    trozo = ''
                trozo += c
            p = trozo
            pw = ancho_texto(p, r['fam'], r['peso'], r['px'])
            w = 0.0
        lineas[-1].append((p, r))
        w += pw
    while lineas[-1] and lineas[-1][-1][0] == ' ':
        lineas[-1].pop()
    return [l for l in lineas if l]


def ancho_linea(linea):
    return sum(ancho_texto(p, r['fam'], r['peso'], r['px']) for p, r in linea)


class Pizarra:
    def __init__(self, d):
        self.d = d
        self.pal = d['paleta']
        self.px = d['px']
        self.lz = d['lienzo']
        self.svg = []          # elementos SVG en orden
        self.textos = []       # renglones: dict(t, x0, y0, x1, y1, px, fam, peso, color, fondo, caja)
        self.formas = []       # cajas: dict(id, x0, y0, x1, y1, padre, clase, relleno)
        self.trazos = []       # líneas: dict(id, de, a, puntos, clase)
        self.ids = set()
        self.juntas = {}       # puntos donde se juntan las ramas: id -> (x, y)
        self.horquillas = {}   # altura donde se abre cada rama: id del artefacto madre -> y
        self.alto = 0

    def c(self, nombre):
        return self.pal.get(nombre, nombre)

    # ------------------------------------------------------------ primitivas
    def forma(self, id_, x0, y0, x1, y1, padre=None, clase='caja', relleno='#FFFFFF',
              borde=None, ancho_borde=1.5, punteado=False, radio=0):
        self.formas.append(dict(id=id_, x0=x0, y0=y0, x1=x1, y1=y1, padre=padre,
                                clase=clase, relleno=relleno))
        if id_:
            self.ids.add(id_)
        att = 'x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="%s"' % (
            x0, y0, x1 - x0, y1 - y0, relleno if relleno else 'none')
        if radio:
            att += ' rx="%d"' % radio
        if borde:
            att += ' stroke="%s" stroke-width="%.1f"' % (self.c(borde), ancho_borde)
            if punteado:
                att += ' stroke-dasharray="10 7"'
        self.svg.append('<rect %s/>' % att)

    def linea(self, puntos, id_=None, de=None, a=None, flecha=False, punteado=False,
              color='linea', grosor=2.2, clase='trazo'):
        self.trazos.append(dict(id=id_, de=de, a=a, puntos=puntos, clase=clase))
        d = ' '.join('%.1f,%.1f' % p for p in puntos)
        att = 'points="%s" fill="none" stroke="%s" stroke-width="%.1f"' % (d, self.c(color), grosor)
        if punteado:
            att += ' stroke-dasharray="10 7"'
        if flecha:
            att += ' marker-end="url(#punta)"'
        self.svg.append('<polyline %s/>' % att)

    def parrafo(self, texto, x, y, ancho, base, caja=None, fondo='#FFFFFF', alinear='start'):
        """Dibuja un párrafo partido en renglones; devuelve el y de abajo."""
        runs = corridas(texto, base) if isinstance(texto, str) else texto
        for linea in partir(runs, ancho):
            px = max(r['px'] for _, r in linea)
            alto = px * INTERLINEA
            w = ancho_linea(linea)
            x0 = x + (ancho - w) / 2 if alinear == 'middle' else x
            base_y = y + ASC * px + (alto - px) / 2
            tsp = []
            # se juntan las fichas seguidas con el mismo estilo
            grupos = []
            for p, r in linea:
                if grupos and grupos[-1][1] is r:
                    grupos[-1][0] += p
                else:
                    grupos.append([p, r])
            for p, r in grupos:
                tsp.append('<tspan font-family="%s" font-weight="%s" font-size="%d" fill="%s">%s</tspan>' % (
                    FAMILIA[r['fam']], 'bold' if r['peso'] == 'b' else 'normal', r['px'],
                    self.c(r['color']), escape(p)))
            self.svg.append('<text x="%.1f" y="%.1f" xml:space="preserve">%s</text>' % (x0, base_y, ''.join(tsp)))
            self.textos.append(dict(t=''.join(p for p, _ in linea), x0=x0, y0=y, x1=x0 + w, y1=y + alto,
                                    px=min(r['px'] for _, r in linea),
                                    colores=sorted(set(self.c(r['color']) for _, r in linea)),
                                    fondo=fondo, caja=caja))
            y += alto
        return y

    def medir(self, texto, ancho, base):
        runs = corridas(texto, base) if isinstance(texto, str) else texto
        return sum(max(r['px'] for _, r in l) * INTERLINEA for l in partir(runs, ancho))

    def est(self, n='cuerpo', peso='r', fam='sans', color='tinta'):
        return dict(px=self.px[n], peso=peso, fam=fam, color=color)

    # ------------------------------------------------------------ cabecera
    def cabecera(self, y):
        cab = self.d['cabecera']
        m = self.lz['margen']
        W = self.lz['ancho'] - 2 * m
        y = self.parrafo(cab['titulo'], m, y, W, self.est('titulo', 'b'), caja='LIENZO')
        y = self.parrafo(cab['sub'], m, y + 6, W, self.est('sub', color='gris'), caja='LIENZO')
        # el arco de la guía, en una frase, como arriba del mapa-simple
        y = self.parrafo(cab['arco'], m, y + 16, W, self.est('arco'), caja='LIENZO') + 24
        # la pregunta que abre el recorrido, en un recuadro
        h = 24 + self.medir(cab['apertura_rotulo'], W - 40, self.est('cuerpo', 'b', color='gris')) + \
            self.medir(cab['apertura'], W - 40, self.est('arco', 'b')) + 20
        self.forma('APERTURA', m, y, m + W, y + h, padre='LIENZO', relleno=self.c('caja'), borde='caja_borde')
        yy = self.parrafo(cab['apertura_rotulo'], m + 20, y + 14, W - 40, self.est('cuerpo', 'b', color='gris'),
                          caja='APERTURA', fondo=self.c('caja'))
        self.parrafo(cab['apertura'], m + 20, yy + 4, W - 40, self.est('arco', 'b'), caja='APERTURA', fondo=self.c('caja'))
        y += h + 18
        for l in cab['lineas']:
            y = self.parrafo(l, m, y, W, self.est(), caja='LIENZO') + 4
        y += 14
        self.linea([(m, y), (m + W, y)], clase='regla', color='regla', grosor=1.5)
        y += 14
        cols = self.lz['columnas']
        yc = y
        for nombre, (x0, x1) in zip(cab['columnas'], (cols['izq'], cols['eje'], cols['der'])):
            yc = max(yc, self.parrafo(nombre.upper(), x0, y, x1 - x0, self.est('col', 'b', color='id'), caja='LIENZO'))
        return yc + 10

    # ------------------------------------------------------------ columna izquierda
    def columna_izq(self, p, y):
        x0, x1 = self.lz['columnas']['izq']
        W = x1 - x0
        y = self.parrafo('Paso %d: %s' % (p['n'], p['nombre']), x0, y, W, self.est('paso', 'b'), caja='BANDA-' + p['id'])
        self.ids.add(p['id'])
        y = self.parrafo(p['meta'], x0, y + 4, W, self.est(color='id'), caja='BANDA-' + p['id'])
        # la pregunta identificadora, con la barra gris a la izquierda como en el mapa-simple
        yq0 = y + 12
        yq = self.parrafo(p['pregunta'], x0 + 22, yq0, W - 22, self.est('pregunta', 'b'), caja='BANDA-' + p['id'])
        yq = self.parrafo(p['glosa'], x0 + 22, yq + 4, W - 22, self.est(color='gris'), caja='BANDA-' + p['id'])
        self.forma(None, x0, yq0, x0 + 6, yq, padre='BANDA-' + p['id'], clase='deco', relleno=self.c('barra'))
        y = yq + 18
        y = self.parrafo('Temas del capítulo', x0, y, W, self.est(peso='b', color='gris'), caja='BANDA-' + p['id']) + 4
        for t in p['temas']:
            self.ids.add(t['id'])
            y = self.parrafo('• **%s**  [[%s]]' % (t['titulo'], t['id']), x0 + 10, y + 4, W - 10, self.est(),
                             caja='BANDA-' + p['id'])
            y = self.parrafo(t['linea'], x0 + 34, y, W - 34, self.est(color='gris'), caja='BANDA-' + p['id'])
        if p.get('orden'):
            y = self.parrafo(p['orden'], x0, y + 12, W, self.est(color='id'), caja='BANDA-' + p['id'])
        return y

    # ------------------------------------------------------------ eje central
    def caja_artefacto(self, it, x0, x1, y, padre, punteado=False):
        """Caja gris: arriba la pregunta en sans; abajo el artefacto en mono y su lista."""
        W = x1 - x0
        pad = 14
        fondo = self.c('caja')
        h = pad
        if it.get('q'):
            h += self.medir(it['q'], W - 2 * pad, self.est(color='gris')) + 10
        h += self.medir('`' + it['a'] + '`', W - 2 * pad, self.est(peso='b'))
        if it.get('detalle'):
            h += self.medir('`' + it['detalle'] + '`', W - 2 * pad, self.est())
        for l in it.get('lista', []):
            h += self.medir('`- ' + l + '`', W - 2 * pad - 10, self.est())
        if it.get('nota'):
            h += 8 + self.medir(it['nota'], W - 2 * pad, self.est(color='gris'))
        h += pad
        self.forma(it['id'], x0, y, x1, y + h, padre=padre, relleno=fondo, borde='caja_borde', punteado=punteado)
        yy = y + pad
        if it.get('q'):
            yy = self.parrafo(it['q'], x0 + pad, yy, W - 2 * pad, self.est(color='gris'), caja=it['id'], fondo=fondo)
            self.linea([(x0 + pad, yy + 4), (x1 - pad, yy + 4)], clase='deco', color='caja_borde', grosor=1)
            yy += 10
        yy = self.parrafo([dict(self.est(peso='b', fam='mono'), t=it['a'])], x0 + pad, yy, W - 2 * pad,
                          None, caja=it['id'], fondo=fondo)
        if it.get('detalle'):
            yy = self.parrafo([dict(self.est(fam='mono'), t=it['detalle'])], x0 + pad, yy, W - 2 * pad,
                              None, caja=it['id'], fondo=fondo)
        for l in it.get('lista', []):
            yy = self.parrafo([dict(self.est(fam='mono'), t='- ' + l)], x0 + pad + 10, yy, W - 2 * pad - 10,
                              None, caja=it['id'], fondo=fondo)
        if it.get('nota'):
            yy = self.parrafo(it['nota'], x0 + pad, yy + 8, W - 2 * pad, self.est(color='gris'), caja=it['id'],
                              fondo=fondo)
        return y + h

    def columna_eje(self, p, y, opcional):
        x0, x1 = self.lz['columnas']['eje']
        cx = (x0 + x1) / 2
        padre = 'BANDA-' + p['id']
        entradas = []   # (id, x, y) donde llega la flecha del anterior
        salidas = []    # (id, x, y) de donde sale la flecha al siguiente
        primero = None
        for i, it in enumerate(p['eje']):
            if i:
                y += 46
            yb = self.caja_artefacto(it, x0, x1, y, padre, punteado=opcional)
            if primero is None:
                primero = (it['id'], cx, y)
            for sid, sx, sy in salidas:
                self.linea([(sx, sy), (sx, y)], de=sid, a=it['id'], flecha=True, punteado=opcional)
            salidas = [(it['id'], cx, yb)]
            y = yb
            if it.get('rama'):
                n = len(it['rama'])
                gap = 30
                wr = (x1 - x0 - gap * (n - 1)) / n
                yr = y + 56
                # alto común de las hijas
                hijos = []
                for k, h in enumerate(it['rama']):
                    hx0 = x0 + k * (wr + gap)
                    hijos.append((h, hx0, hx0 + wr))
                fin = []
                ytope = yr
                for h, hx0, hx1 in hijos:
                    fin.append(self.caja_artefacto(h, hx0, hx1, yr, padre, punteado=opcional))
                yfork = y + 26
                self.horquillas[it['id']] = yfork
                self.linea([(cx, y), (cx, yfork)], de=it['id'], clase='trazo', punteado=opcional)
                xs = [(hx0 + hx1) / 2 for _, hx0, hx1 in hijos]
                self.linea([(xs[0], yfork), (xs[-1], yfork)], clase='trazo', punteado=opcional)
                for (h, hx0, hx1), xm in zip(hijos, xs):
                    self.linea([(xm, yfork), (xm, ytope)], de=it['id'], a=h['id'], flecha=True, punteado=opcional)
                ybaja = max(fin)
                salidas = [(h['id'], xm, f) for (h, _, _), xm, f in zip(hijos, xs, fin)]
                y = ybaja
                # se juntan las ramas en el eje antes del siguiente artefacto
                if True:   # las ramas se juntan en el eje antes de seguir
                    yjunta = y + 24
                    for sid, sx, sy in salidas:
                        self.linea([(sx, sy), (sx, yjunta)], de=sid, clase='trazo', punteado=opcional)
                    self.linea([(xs[0], yjunta), (xs[-1], yjunta)], clase='trazo', punteado=opcional)
                    salidas = [('JUNTA-' + it['id'], cx, yjunta)]
                    self.ids.add('JUNTA-' + it['id'])
                    self.juntas['JUNTA-' + it['id']] = (cx, yjunta)
                    y = yjunta
        return y, primero, salidas

    # ------------------------------------------------------------ columna derecha
    def columna_der(self, p, y):
        x0, x1 = self.lz['columnas']['der']
        W = x1 - x0
        padre = 'BANDA-' + p['id']
        y0 = y
        y = self.parrafo('Ejemplo del caso', x0, y, W, self.est(peso='b', color='gris'), caja=padre) + 4
        for k, e in enumerate(p.get('ejemplos', [])):
            ye0 = y + 4
            ye = self.parrafo(e['t'], x0 + 22, ye0, W - 22, self.est(), caja=padre)
            marca = 'ILUSTRATIVO' if e.get('ilustrativo') else 'fuente: ' + e['fuente']
            ye = self.parrafo(marca, x0 + 22, ye + 2, W - 22, self.est(color='id', peso='b' if e.get('ilustrativo') else 'r'),
                              caja=padre)
            self.forma('EJ-%s-%d' % (p['id'], k), x0, ye0, x0 + 6, ye, padre=padre, clase='deco', relleno=self.c('barra'))
            y = ye + 8
        if p.get('boceto'):
            y = self.boceto(p['boceto'], x0, x1, y + 10, padre)
        for mb in p.get('malobueno', []):
            y = self.malo_bueno(mb, x0, x1, y + 16, padre)
        return y

    def notas_y_remisiones(self, p, yi, yd):
        """Las notas al costado van a la columna más corta (izquierda o derecha),
        como el recuadro del hito del mapa-simple; las remisiones cierran la derecha."""
        padre = 'BANDA-' + p['id']
        li0, li1 = self.lz['columnas']['izq']
        ld0, ld1 = self.lz['columnas']['der']
        primera_izq = True
        for nota in p.get('notas', []):
            alto_d = yd + 16
            if yi + 40 < yd:
                if primera_izq:
                    yi = self.parrafo('Notas al costado', li0, yi + 22, li1 - li0, self.est(peso='b', color='gris'),
                                      caja=padre)
                    primera_izq = False
                yi = self.nota(nota, li0, li1, yi + 10, padre)
            else:
                yd = self.nota(nota, ld0, ld1, alto_d, padre)
        if p.get('remisiones'):
            yd = self.remisiones(p['remisiones'], ld0, ld1, yd + 16, padre)
        return yi, yd

    def nota(self, n, x0, x1, y, padre):
        pad = 14
        W = x1 - x0
        h = pad + self.medir(n['titulo'], W - 2 * pad, self.est(peso='b'))
        for l in n['lineas']:
            h += 4 + self.medir(l, W - 2 * pad, self.est())
        h += pad
        self.forma(n['id'], x0, y, x1, y + h, padre=padre, relleno='#FFFFFF', borde='nota_borde', ancho_borde=1.2)
        yy = self.parrafo(n['titulo'], x0 + pad, y + pad, W - 2 * pad, self.est(peso='b'), caja=n['id'])
        for l in n['lineas']:
            yy = self.parrafo(l, x0 + pad, yy + 4, W - 2 * pad, self.est(), caja=n['id'])
        return y + h

    def malo_bueno(self, mb, x0, x1, y, padre):
        W = x1 - x0
        y = self.parrafo(mb['criterio'], x0, y, W, self.est(peso='b', color='gris'), caja=padre) + 6
        mitad = (W - 30) / 2
        alto = 0
        for k, (rot, lineas) in enumerate((('Malo:', mb['malo']), ('Bueno:', mb['bueno']))):
            cx0 = x0 + k * (mitad + 30)
            idc = '%s-%s' % (mb['id'], 'MALO' if k == 0 else 'BUENO')
            h = 12 + self.medir(rot, mitad - 24, self.est(peso='b'))
            h += self.medir([dict(self.est(fam='mono'), t=' '.join(lineas))], mitad - 24, None)
            h += 12
            alto = max(alto, h)
        for k, (rot, lineas) in enumerate((('Malo:', mb['malo']), ('Bueno:', mb['bueno']))):
            cx0 = x0 + k * (mitad + 30)
            idc = '%s-%s' % (mb['id'], 'MALO' if k == 0 else 'BUENO')
            self.forma(idc, cx0, y, cx0 + mitad, y + alto, padre=padre, relleno='#FFFFFF', borde='nota_borde',
                       ancho_borde=1.2)
            self.forma(None, cx0, y, cx0 + 6, y + alto, padre=idc, clase='deco', relleno=self.c('barra'))
            yy = self.parrafo(rot, cx0 + 18, y + 12, mitad - 24, self.est(peso='b'), caja=idc)
            # la frase entera, partida por ancho (las piezas de la definición se juntan)
            yy = self.parrafo([dict(self.est(fam='mono'), t=' '.join(lineas))], cx0 + 18, yy, mitad - 24, None,
                              caja=idc)
        y += alto
        if mb.get('nota'):
            y = self.parrafo(mb['nota'], x0, y + 4, W, self.est(color='id'), caja=padre)
        return y

    def remisiones(self, rems, x0, x1, y, padre):
        """Etiquetas chicas en filas, sin explicar."""
        x = x0
        alto = self.px['chico'] * INTERLINEA + 12
        for k, r in enumerate(rems):
            w = ancho_texto(r, 'sans', 'r', self.px['chico']) + 30
            if x + w > x1 and x > x0:
                x = x0
                y += alto + 10
            if w > x1 - x0:
                w = x1 - x0
            idr = 'REM-%s-%d' % (padre, k)
            self.forma(idr, x, y, x + w, y + alto, padre=padre, relleno='#FFFFFF', borde='nota_borde',
                       ancho_borde=1, radio=8)
            self.parrafo(r, x + 12, y + 6, w - 22, self.est('chico', color='gris'), caja=idr)
            x += w + 12
        return y + alto

    def boceto(self, b, x0, x1, y, padre):
        """El tramo sobre un fondo de calles: la misma línea con sus dos datos."""
        W = x1 - x0
        y = self.parrafo(b['titulo'], x0, y, W, self.est(peso='b'), caja=padre) + 6
        h = 210
        self.forma('BOCETO', x0, y, x1, y + h, padre=padre, relleno='#FFFFFF', borde='nota_borde', ancho_borde=1.2)
        # calles de fondo (decoración, gris claro)
        for k in range(1, 6):
            xx = x0 + k * W / 6
            self.linea([(xx, y + 8), (xx - 30, y + 150)], clase='deco', color='calle', grosor=3)
        for yy in (y + 40, y + 110):
            self.linea([(x0 + 10, yy), (x1 - 10, yy + 12)], clase='deco', color='calle', grosor=3)
        # el tramo
        pts = [(x0 + 60, y + 120), (x0 + 210, y + 70), (x0 + 380, y + 92), (x0 + 540, y + 48), (x0 + W - 60, y + 66)]
        self.linea(pts, clase='deco', color='linea', grosor=6)
        for (px_, py_) in pts:
            self.forma(None, px_ - 6, py_ - 6, px_ + 6, py_ + 6, padre='BOCETO', clase='deco', relleno=self.c('linea'))
        # los mojones de la progresiva en los extremos
        for (px_, py_), lab in ((pts[0], 'km 12,3'), (pts[-1], 'km 18,7')):
            self.linea([(px_, py_ - 22), (px_, py_ + 22)], clase='deco', color='linea', grosor=2.5)
        ytx = y + 150
        self.parrafo('km 12,3', x0 + 20, ytx, 160, self.est(peso='b'), caja='BOCETO')
        self.parrafo('km 18,7', x1 - 130, ytx, 120, self.est(peso='b'), caja='BOCETO')
        y += h
        y = self.parrafo(b['progresiva'], x0, y + 8, W, self.est(), caja=padre)
        y = self.parrafo(b['geometria'], x0, y + 2, W, self.est(), caja=padre)
        return y

    # ------------------------------------------------------------ todo
    def componer(self):
        m = self.lz['margen']
        W = self.lz['ancho']
        y = self.cabecera(m)
        anterior = None
        for p in self.d['pasos']:
            opcional = p.get('opcional', False)
            y0 = y + self.lz['relleno_banda']
            yi = self.columna_izq(p, y0)
            ye, primero, salidas = self.columna_eje(p, y0, opcional)
            yd = self.columna_der(p, y0)
            yi, yd = self.notas_y_remisiones(p, yi, yd)
            # la flecha del paso anterior al primer artefacto de éste
            if anterior:
                for sid, sx, sy in anterior:
                    self.linea([(sx, sy), (sx, primero[2])], de=sid, a=primero[0], flecha=True, punteado=opcional)
            anterior = salidas
            yfin = max(yi, ye, yd) + self.lz['relleno_banda']
            self.formas.append(dict(id='BANDA-' + p['id'], x0=m, y0=y, x1=W - m, y1=yfin, padre='LIENZO',
                                    clase='banda', relleno='#FFFFFF'))
            self.ids.add('BANDA-' + p['id'])
            if p is not self.d['pasos'][-1]:
                # la regla que separa los pasos: se corta donde pasa el eje
                cx0, cx1 = self.lz['columnas']['eje']
                self.linea([(m, yfin), (cx0 - 10, yfin)], clase='regla', color='regla', grosor=1.5)
                self.linea([(cx1 + 10, yfin), (W - m, yfin)], clase='regla', color='regla', grosor=1.5)
            y = yfin
        # el último paso termina en el eje
        y = self.pie(y + 10)
        self.alto = y + m
        self.formas.insert(0, dict(id='LIENZO', x0=0, y0=0, x1=W, y1=self.alto, padre=None, clase='lienzo',
                                   relleno=self.lz['fondo']))
        self.ids.add('LIENZO')
        return self

    def pie(self, y):
        m = self.lz['margen']
        W = self.lz['ancho'] - 2 * m
        self.linea([(m, y), (m + W, y)], clase='regla', color='regla', grosor=1.5)
        y += 18
        yr = y
        for l in self.d['pie']['leyenda']:
            y = self.parrafo(l, m, y, W - 760, self.est(), caja='LIENZO') + 8
        # rótulo, a la derecha de la leyenda
        rot = self.d['pie']['rotulo']
        wr = 700
        h = self.medir(rot, wr - 30, self.est(peso='b')) + 30
        self.forma('ROTULO', m + W - wr, yr, m + W, yr + h, padre='LIENZO', relleno=self.c('caja'), borde='linea')
        self.parrafo(rot, m + W - wr + 15, yr + 15, wr - 30, self.est(peso='b'), caja='ROTULO', fondo=self.c('caja'))
        return max(y, yr + h)

    def escribir(self, ruta=SVG):
        W, H = self.lz['ancho'], self.alto
        cab = ['<?xml version="1.0" encoding="UTF-8"?>',
               '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H),
               '<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" '
               'orient="auto" markerUnits="strokeWidth"><path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>'
               % self.c('linea'),
               '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, H, self.lz['fondo'])]
        with open(ruta, 'w', encoding='utf-8') as f:
            f.write('\n'.join(cab + self.svg + ['</svg>']) + '\n')


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).componer()


def main():
    pz = maquetar()
    pz.escribir()
    print('LG-MAP.svg: %d x %d, %d formas, %d renglones, %d trazos' % (
        pz.lz['ancho'], pz.alto, len(pz.formas), len(pz.textos), len(pz.trazos)))


if __name__ == '__main__':
    sys.exit(main())
