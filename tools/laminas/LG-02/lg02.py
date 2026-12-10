#!/usr/bin/env python3
"""LG-02 2.0 · compositor de la pizarra de la guía 2 (Pruebas).

Método de LC-00: la definición va en ../LG-02.def.json, este
compositor escribe ../LG-02.svg con la biblioteca estándar y el SVG se renderiza a PNG.
El SVG nunca se edita a mano: toda corrección va en la definición.

Versión 2.0: la lámina pasa de esquema a pizarra con el molde del
mapa-simple: un descenso vertical por pasos (uno por unidad), con la pregunta a la
izquierda, el artefacto en el centro (caja gris, monoespaciada, con la flecha al paso
siguiente) y el ejemplo del caso a la derecha; todos los temas dentro de su paso; ramas,
notas al costado, malo frente a bueno, ciclos que se realimentan y remisiones.

De la 1.1 se conserva la tabla de anchos por carácter de DejaVu (leída de los TTF el
2026-12-08) y el criterio de partir renglones con ella más un margen del 3 %.

Uso, desde la carpeta LG-02-Pruebas:  python3 Generadores/lg02.py
El verificador (verificar_lg02.py) importa este módulo: lo que se dibuja es lo que se verifica.
"""
import json
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '02-Pruebas')
DEF = os.path.join(RAIZ, 'LG-02.def.json')
SVG = os.path.join(RAIZ, 'LG-02.svg')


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
FAMILIA = {'sans': 'DejaVu Sans', 'mono': 'DejaVu Sans Mono'}
INTERLINEA = 1.25
ASC = 0.76   # alto de la mayúscula sobre la línea base (em), para la caja del renglón
DESC = 0.24  # descendente (em)


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fam + ('-b' if peso == 'b' else '')]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


def partir(texto, fam, peso, px, ancho):
    """Parte en renglones que entren en `ancho`. Una palabra más larga que el ancho queda
    sola en su renglón (el verificador la marca)."""
    lineas = []
    for parrafo in texto.split('\n'):
        actual = ''
        for p in parrafo.split(' '):
            prueba = p if not actual else actual + ' ' + p
            if not actual or ancho_texto(prueba, fam, peso, px) <= ancho:
                actual = prueba
            else:
                lineas.append(actual)
                actual = p
        lineas.append(actual)
    return lineas


class Dibujo:
    def __init__(self, d):
        self.d = d
        self.P = d['paleta']
        self.L = d['letra']
        self.cajas = []     # id, x0, y0, x1, y1, relleno, borde, punteada, padre, pad, visible, tipo
        self.textos = []    # t, x, y (base), px, fam, peso, color, caja, fondo, w
        self.trazos = []    # id, puntos, flecha, punteada, color, grosor, desde, hacia
        self.barras = []    # decoraciones: x0, y0, x1, y1, color
        self.ids = {}
        self.n = 0
        self.bloques = []   # (tipo, id, paso) de lo que se dibujó, para el verificador

    # --- primitivas -------------------------------------------------------
    def caja(self, id_, x0, y0, x1, y1, relleno=None, borde=None, punteada=False, padre=None,
             pad=0, visible=True, tipo='caja', grosor=1.5):
        if id_ is None:
            self.n += 1
            id_ = '_c%d' % self.n
        c = dict(id=id_, x0=x0, y0=y0, x1=x1, y1=y1, relleno=relleno, borde=borde,
                 punteada=punteada, padre=padre, pad=pad, visible=visible, tipo=tipo, grosor=grosor)
        self.cajas.append(c)
        self.ids[id_] = c
        return c

    def renglones(self, lineas, x, y, px, fam='sans', peso='r', color=None, caja=None, fondo=None):
        """Escribe renglones desde y (borde superior). Devuelve el y del borde inferior."""
        color = color or self.P['tinta']
        fondo = fondo or self.P['fondo']
        lh = px * INTERLINEA
        for i, t in enumerate(lineas):
            base = y + i * lh + px * 0.95
            self.textos.append(dict(t=t, x=x, y=base, px=px, fam=fam, peso=peso, color=color,
                                    caja=caja, fondo=fondo, w=ancho_texto(t, fam, peso, px)))
        return y + len(lineas) * lh

    def parrafo(self, texto, x, y, ancho, px, fam='sans', peso='r', color=None, caja=None,
                fondo=None, sangria=0):
        lineas = partir(texto, fam, peso, px, ancho)
        if sangria and len(lineas) > 1:
            fin = self.renglones(lineas[:1], x, y, px, fam, peso, color, caja, fondo)
            resto = partir(' '.join(lineas[1:]), fam, peso, px, ancho - sangria)
            return self.renglones(resto, x + sangria, fin, px, fam, peso, color, caja, fondo)
        return self.renglones(lineas, x, y, px, fam, peso, color, caja, fondo)

    def trazo(self, puntos, flecha=True, punteada=False, color=None, grosor=2.5, desde=None,
              hacia=None, id_=None):
        self.n += 1
        self.trazos.append(dict(id=id_ or '_t%d' % self.n, puntos=puntos, flecha=flecha,
                                punteada=punteada, color=color or self.P['linea'],
                                grosor=grosor, desde=desde, hacia=hacia))

    def barra(self, x0, y0, x1, y1, color=None):
        self.barras.append(dict(x0=x0, y0=y0, x1=x1, y1=y1, color=color or self.P['borde']))

    # --- bloques ----------------------------------------------------------
    def bloque(self, blk, x0, x1, y, padre, paso):
        f = getattr(self, 'b_' + blk['tipo'])
        id_ = blk.get('id') or '%s-%s-%d' % (paso, blk['tipo'], len(self.bloques))
        envoltura = self.caja(id_ + '#b', x0, y, x1, y, padre=padre, visible=False, tipo='bloque')
        fin = f(blk, x0, x1, y, id_ + '#b')
        envoltura['y1'] = fin
        self.bloques.append((blk['tipo'], id_, paso))
        return fin

    def b_cabeza(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo('Paso %d: %s' % (b['n'], b['nombre']), x0, y, x1 - x0, L['paso'], peso='b', caja=caja)
        y = self.parrafo('%s · %s' % (b['unidad'], b['marca']), x0, y + 2, x1 - x0, L['chico'], color=P['gris'], caja=caja)
        y = self.parrafo(b['pregunta'], x0, y + 8, x1 - x0, L['cuerpo'] + 2, caja=caja)
        return y

    def b_tema(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        sx = x0 + 26
        self.renglones(['•'], x0 + 4, y, L['cuerpo'], peso='b', caja=caja)
        lineas = partir(b['titulo'], 'sans', 'b', L['cuerpo'], x1 - sx)
        fin = self.renglones(lineas, sx, y, L['cuerpo'], peso='b', caja=caja)
        ult = ancho_texto(lineas[-1], 'sans', 'b', L['cuerpo'])
        wid = ancho_texto(b['id'], 'sans', 'r', L['chico'])
        if sx + ult + 12 + wid <= x1:
            # el id va en chico a continuación del título, sobre la misma línea base
            base_y = fin - L['cuerpo'] * INTERLINEA
            self.renglones([b['id']], sx + ult + 12, base_y + (L['cuerpo'] - L['chico']) * 0.95,
                           L['chico'], color=P['gris'], caja=caja)
        else:
            fin = self.renglones([b['id']], sx, fin, L['chico'], color=P['gris'], caja=caja)
        fin = self.parrafo(b['linea'], sx, fin + 2, x1 - sx, L['cuerpo'], caja=caja)
        if b.get('pregunta'):
            fin = self.parrafo('Pregunta: ' + b['pregunta'], sx, fin + 2, x1 - sx, L['chico'],
                               color=P['gris'], caja=caja)
        return fin

    def b_rama(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo(b['texto'], x0, y, x1 - x0, L['chico'], color=P['gris'], caja=caja)
        pad = 12
        rw = ancho_texto(b['raiz'], 'mono', 'b', L['mono']) + 2 * pad
        cx = (x0 + x1) / 2
        rz = self.caja(b['id'] + '.raiz', cx - rw / 2, y + 10, cx + rw / 2, 0, relleno=P['caja'],
                       padre=caja, pad=pad)
        rz['y1'] = self.renglones([b['raiz']], rz['x0'] + pad, rz['y0'] + 8, L['mono'], 'mono', 'b',
                                  caja=rz['id'], fondo=P['caja']) + 8
        n = len(b['hojas'])
        gap = 16
        hw = (x1 - x0 - (n - 1) * gap) / n
        barra_y = rz['y1'] + 22
        top = barra_y + 22
        hojas = []
        fin = top
        for i, h in enumerate(b['hojas']):
            hx = x0 + i * (hw + gap)
            c = self.caja('%s.%d' % (b['id'], i), hx, top, hx + hw, 0, relleno=P['caja'], padre=caja, pad=pad)
            yy = self.parrafo(h['t'], hx + pad, top + 8, hw - 2 * pad, L['mono'], 'mono', 'b', caja=c['id'], fondo=P['caja'])
            yy = self.parrafo(h['d'], hx + pad, yy + 2, hw - 2 * pad, L['chico'], caja=c['id'], fondo=P['caja'])
            hojas.append(c)
            fin = max(fin, yy + 10)
        for c in hojas:
            c['y1'] = fin
        centros = [(c['x0'] + c['x1']) / 2 for c in hojas]
        self.trazo([(cx, rz['y1']), (cx, barra_y)], flecha=False, desde=rz['id'])
        self.trazo([(centros[0], barra_y), (centros[-1], barra_y)], flecha=False)
        for c, hx in zip(hojas, centros):
            self.trazo([(hx, barra_y), (hx, c['y0'])], hacia=c['id'], grosor=2)
        return fin

    def b_estratos(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo(b['titulo'], x0, y, x1 - x0, L['cuerpo'], peso='b', caja=caja)
        pad = 12
        gap = 12
        n = len(b['externas'])
        ew = (x1 - x0 - (n - 1) * gap) / n
        top = y + 10
        ext = []
        fin = top
        claro = '#F6F6F6'
        for i, e in enumerate(b['externas']):
            ex = x0 + i * (ew + gap)
            c = self.caja('%s.e%d' % (b['id'], i), ex, top, ex + ew, 0, relleno=claro, borde=P['borde'], padre=caja, pad=pad)
            yy = self.parrafo(e['t'], ex + pad, top + 8, ew - 2 * pad, L['mono'], 'mono', 'b', caja=c['id'], fondo=claro)
            yy = self.parrafo(e['d'], ex + pad, yy + 2, ew - 2 * pad, L['chico'], caja=c['id'], fondo=claro)
            ext.append(c)
            fin = max(fin, yy + 10)
        for c in ext:
            c['y1'] = fin
        y = fin + 40
        nuc = []
        for i, e in enumerate(b['nucleo']):
            c = self.caja('%s.n%d' % (b['id'], i), x0, y, x1, 0, relleno=P['caja'], borde=P['borde'], padre=caja, pad=pad)
            yy = self.parrafo(e['t'], x0 + pad, y + 8, x1 - x0 - 2 * pad, L['mono'], 'mono', 'b', caja=c['id'], fondo=P['caja'])
            yy = self.parrafo(e['d'], x0 + pad, yy + 2, x1 - x0 - 2 * pad, L['chico'], caja=c['id'], fondo=P['caja'])
            c['y1'] = yy + 10
            nuc.append(c)
            y = c['y1'] + 40
        app = nuc[0]
        for c in ext:
            cx = (c['x0'] + c['x1']) / 2
            self.trazo([(cx, c['y1']), (cx, app['y0'])], desde=c['id'], hacia=app['id'], grosor=2)
        for a, bb in zip(nuc, nuc[1:]):
            self.trazo([(x0 + 60, a['y1']), (x0 + 60, bb['y0'])], desde=a['id'], hacia=bb['id'], grosor=2)
        return self.parrafo(b['pie'], x0, y - 40 + 8, x1 - x0, L['chico'], color=P['gris'], caja=caja)

    def b_ciclo(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo(b['titulo'], x0, y, x1 - x0, L['cuerpo'], peso='b', caja=caja)
        pad = 14
        gap = 70
        top = y + 10
        x = x0 + 20
        cs = []
        for i, t in enumerate(b['pasos']):
            w = ancho_texto(t, 'mono', 'b', L['mono']) + 2 * pad
            c = self.caja('%s.%d' % (b['id'], i), x, top, x + w, 0, relleno=P['caja'], padre=caja, pad=pad)
            c['y1'] = self.renglones([t], x + pad, top + 8, L['mono'], 'mono', 'b', caja=c['id'], fondo=P['caja']) + 8
            cs.append(c)
            x += w + gap
        for a, bb in zip(cs, cs[1:]):
            my = (a['y0'] + a['y1']) / 2
            self.trazo([(a['x1'], my), (bb['x0'], my)], desde=a['id'], hacia=bb['id'], grosor=2)
        fondo_u = cs[0]['y1'] + 28
        ca = (cs[-1]['x0'] + cs[-1]['x1']) / 2
        c0 = (cs[0]['x0'] + cs[0]['x1']) / 2
        self.trazo([(ca, cs[-1]['y1']), (ca, fondo_u), (c0, fondo_u), (c0, cs[0]['y1'])],
                   desde=cs[-1]['id'], hacia=cs[0]['id'], grosor=2)
        return self.parrafo(b['vuelta'], x0 + 20, fondo_u + 10, x1 - x0 - 20, L['chico'], peso='b', caja=caja)

    def b_artefacto(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        pad = 18
        c = self.caja(b['id'], x0, y, x1, 0, relleno=P['caja'], borde=P['borde'],
                      punteada=bool(b.get('opcional')), padre=caja, pad=pad, tipo='artefacto')
        w = x1 - x0 - 2 * pad
        yy = self.parrafo(b['titulo'], x0 + pad, y + 14, w, L['mono_titulo'], 'mono', 'b', caja=b['id'], fondo=P['caja'])
        yy += 6
        for it in b['items']:
            yy = self.parrafo('- ' + it, x0 + pad, yy, w, L['mono'], 'mono', caja=b['id'],
                              fondo=P['caja'], sangria=ancho_texto('- ', 'mono', 'r', L['mono']))
        c['y1'] = yy + 14
        return c['y1']

    def b_vuelta(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        pad = 16
        c = self.caja(b['id'], x0, y, x1, 0, relleno=P['fondo'], borde=P['linea'], padre=caja,
                      pad=pad, tipo='vuelta', grosor=2.5)
        yy = self.parrafo(b['titulo'], x0 + pad, y + 12, x1 - x0 - 2 * pad, L['cuerpo'] + 2, peso='b', caja=b['id'])
        yy = self.parrafo(b['texto'], x0 + pad, yy + 2, x1 - x0 - 2 * pad, L['chico'], caja=b['id'])
        c['y1'] = yy + 12
        return c['y1']

    def b_ejemplo(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo(b['rotulo'], x0, y, x1 - x0, L['chico'], peso='b', color=P['gris'], caja=caja)
        top = y + 6
        yy = self.parrafo(b['texto'], x0 + 22, top, x1 - x0 - 22, L['cuerpo'], caja=caja)
        self.barra(x0 + 2, top + 4, x0 + 7, yy)
        return self.parrafo(b['marca'], x0 + 22, yy + 4, x1 - x0 - 22, L['chico'], color=P['gris'], caja=caja)

    def b_cita(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        top = y
        yy = self.parrafo(b['texto'], x0 + 22, top, x1 - x0 - 22, L['cuerpo'], caja=caja)
        self.barra(x0 + 2, top + 4, x0 + 7, yy)
        return self.parrafo('— ' + b['fuente'], x0 + 22, yy + 2, x1 - x0 - 22, L['chico'], color=P['gris'], caja=caja)

    def b_malobueno(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        y = self.parrafo('Malo frente a bueno · ' + b['titulo'], x0, y, x1 - x0, L['cuerpo'], peso='b', caja=caja)
        mitad = (x1 - x0 - 24) / 2
        fin = y
        for i, (rot, items) in enumerate((('Malo:', b['malo']), ('Bueno:', b['bueno']))):
            cx = x0 + i * (mitad + 24)
            yy = self.renglones([rot], cx, y + 6, L['chico'], peso='b', color=P['gris'], caja=caja)
            top = yy + 2
            # con más de un ítem, cada uno lleva su viñeta y una separación (revisión 2.0, H7)
            varios = len(items) > 1
            for k, it in enumerate(items):
                texto = ('• ' + it) if varios else it
                sang = ancho_texto('• ', 'sans', 'r', L['cuerpo']) if varios else 0
                yy = self.parrafo(texto, cx + 20, yy + 2 + (8 if varios and k else 0), mitad - 20,
                                  L['cuerpo'], caja=caja, sangria=sang)
            self.barra(cx + 2, top + 4, cx + 6, yy)
            fin = max(fin, yy)
        return self.parrafo(b['marca'], x0, fin + 4, x1 - x0, L['chico'], color=P['gris'], caja=caja)

    def b_nota(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        pad = 16
        c = self.caja(b['id'], x0, y, x1, 0, relleno=P['fondo'], borde=P['borde'], padre=caja, pad=pad, tipo='nota')
        yy = self.parrafo(b['titulo'], x0 + pad, y + 12, x1 - x0 - 2 * pad, L['cuerpo'], peso='b', caja=b['id'])
        yy = self.parrafo(b['texto'], x0 + pad, yy + 2, x1 - x0 - 2 * pad, L['cuerpo'], caja=b['id'])
        c['y1'] = yy + 12
        return c['y1']

    def b_remisiones(self, b, x0, x1, y, caja):
        L, P = self.L, self.P
        px = L['chico']
        pad = 10
        h = px * INTERLINEA + 10
        x, fila = x0, y
        for i, t in enumerate(b['items']):
            w = ancho_texto(t, 'sans', 'r', px) + 2 * pad
            if x + w > x1 and x > x0:
                x, fila = x0, fila + h + 10
            c = self.caja('%s.%d' % (b['id'], i), x, fila, x + w, fila + h, relleno=P['fondo'],
                          borde=P['separador'], padre=caja, pad=pad, tipo='remision', grosor=1.2)
            self.renglones([t], x + pad, fila + 5, px, color=P['gris'], caja=c['id'])
            x += w + 10
        return fila + h

    # --- composición -------------------------------------------------------
    def componer(self):
        d, L, P = self.d, self.L, self.P
        W = d['lienzo']['ancho']
        m = d['lienzo']['margen']
        col = d['columnas']
        cab = d['cabecera']
        y = m
        self.caja('Z0', m, m, W - m, 0, visible=False, tipo='zona')
        y = self.parrafo(cab['sobretitulo'], m, y, W - 2 * m, L['sobretitulo'], color=P['gris'], caja='Z0')
        y = self.parrafo(cab['titulo'], m, y + 4, W - 2 * m, L['titulo'], peso='b', caja='Z0')
        y = self.parrafo(cab['arco'], m, y + 10, W - 2 * m, L['arco'], caja='Z0')
        ap = cab['apertura']
        c = self.caja('APERTURA', m, y + 22, W - m, 0, relleno=P['caja'], borde=P['borde'], padre='Z0', pad=20)
        yy = self.parrafo(ap['rotulo'], m + 20, y + 36, W - 2 * m - 40, L['chico'], color=P['gris'], caja='APERTURA', fondo=P['caja'])
        yy = self.parrafo(ap['texto'], m + 20, yy + 4, W - 2 * m - 40, L['apertura'], peso='b', caja='APERTURA', fondo=P['caja'])
        c['y1'] = yy + 16
        self.ids['Z0']['y1'] = c['y1']
        y = c['y1'] + 34
        # encabezados de las columnas
        self.caja('ENC', m, y, W - m, 0, visible=False, tipo='zona')
        fin = y
        for (k, t) in zip(('izq', 'cen', 'der'), d['encabezados']):
            a, b = col[k]
            fin = max(fin, self.parrafo(t.upper(), a, y, b - a, L['encabezado'], peso='b', color=P['gris'], caja='ENC'))
        self.ids['ENC']['y1'] = fin + 10
        self.trazo([(m, fin + 10), (W - m, fin + 10)], flecha=False, color=P['separador'], grosor=1.5)
        y = fin + 10
        cadena = []
        for paso in d['pasos']:
            pz = self.caja(paso['id'], m, y, W - m, 0, visible=False, tipo='paso')
            finales = []
            for k in ('izq', 'cen', 'der'):
                a, b = col[k]
                zc = self.caja('%s.%s' % (paso['id'], k), a, y, b, 0, visible=False, padre=paso['id'], tipo='columna')
                yy = y + 30
                for blk in paso[k]:
                    if k == 'cen' and cadena and blk['tipo'] in ('artefacto', 'vuelta'):
                        yy = max(yy, yy)  # la flecha la pone la cadena
                    yy = self.bloque(blk, a, b, yy, zc['id'], paso['id']) + (54 if k == 'cen' else 26)
                    if blk['tipo'] in ('artefacto', 'vuelta'):
                        cadena.append(blk['id'])
                zc['y1'] = yy
                finales.append(yy)
            fin = max(finales) + 4
            for k in ('izq', 'cen', 'der'):
                self.ids['%s.%s' % (paso['id'], k)]['y1'] = fin
            pz['y1'] = fin
            self.trazo([(m, fin), (W - m, fin)], flecha=False, color=P['separador'], grosor=1.5)
            y = fin
        # la columna vertebral: cada artefacto apunta al siguiente
        cx = (col['cen'][0] + col['cen'][1]) / 2
        for a, b in zip(cadena, cadena[1:]):
            ca, cb = self.ids[a], self.ids[b]
            self.trazo([(cx, ca['y1']), (cx, cb['y0'])], desde=a, hacia=b, grosor=3, id_='spine:%s>%s' % (a, b))
        # la vuelta que se realimenta, por el carril entre el centro y la derecha
        r = d['realimenta']
        v, h = self.ids[r['desde']], self.ids[r['hacia']]
        xc = col['carril_vuelta']
        vy = (v['y0'] + v['y1']) / 2
        hy = (h['y0'] + h['y1']) / 2
        self.trazo([(v['x1'], vy), (xc, vy), (xc, hy), (h['x1'], hy)], desde=r['desde'],
                   hacia=r['hacia'], grosor=3, id_='vuelta:%s>%s' % (r['desde'], r['hacia']))
        y = self.pie(y + 40)
        self.alto = y + m
        return self

    def pie(self, y):
        d, L, P = self.d, self.L, self.P
        W = d['lienzo']['ancho']
        m = d['lienzo']['margen']
        t = d['pie']['tabla']
        self.caja('PIE', m, y, W - m, 0, visible=False, tipo='zona')
        y = self.parrafo(t['titulo'], m, y, W - 2 * m, L['cuerpo'] + 2, peso='b', caja='PIE')
        anchos = [520, (W - 2 * m - 520) / 2, (W - 2 * m - 520) / 2]
        y += 12
        pad = 12
        for i, fila in enumerate([t['columnas']] + t['filas']):
            x = m
            celdas = []
            fin = y
            for j, txt in enumerate(fila):
                rel = P['caja'] if (i == 0 or j == 0) else P['fondo']
                c = self.caja('TAB.%d.%d' % (i, j), x, y, x + anchos[j], 0, relleno=rel, borde=P['separador'],
                              padre='PIE', pad=pad, tipo='celda', grosor=1.2)
                yy = self.parrafo(txt, x + pad, y + 8, anchos[j] - 2 * pad, L['chico'],
                                  peso='b' if (i == 0 or j == 0) else 'r', caja=c['id'], fondo=rel) if txt else y + 8
                celdas.append(c)
                fin = max(fin, yy + 8)
                x += anchos[j]
            for c in celdas:
                c['y1'] = fin
            y = fin
        y += 30
        ley = self.caja('LEYENDA', m, y, 1540, 0, relleno=P['fondo'], borde=P['borde'], padre='PIE', pad=16, tipo='nota')
        yy = self.renglones(['Leyenda'], m + 16, y + 12, L['cuerpo'], peso='b', caja='LEYENDA')
        for t2 in d['pie']['leyenda']:
            yy = self.parrafo(t2, m + 16, yy + 2, 1540 - m - 32, L['chico'], caja='LEYENDA')
        ley['y1'] = yy + 12
        rot = self.caja('ROTULO', d['columnas']['der'][0], y, W - m, 0, relleno=P['caja'], borde=P['borde'],
                        padre='PIE', pad=16, tipo='rotulo')
        yy = self.parrafo(d['pie']['rotulo'], rot['x0'] + 16, y + 14, rot['x1'] - rot['x0'] - 32, L['chico'],
                          peso='b', caja='ROTULO', fondo=P['caja'])
        rot['y1'] = max(yy + 14, ley['y1'])
        ley['y1'] = rot['y1']
        self.ids['PIE']['y1'] = rot['y1']
        return rot['y1']

    # --- SVG --------------------------------------------------------------
    def svg(self):
        d, P = self.d, self.P
        W = d['lienzo']['ancho']
        H = round(self.alto)
        o = ['<?xml version="1.0" encoding="UTF-8"?>',
             '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H),
             '<title>%s %s · %s</title>' % (d['lamina'], d['version'], escape(d['cabecera']['titulo'])),
             '<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="5" markerHeight="5" '
             'orient="auto-start-reverse"><path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>' % P['linea'],
             '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, H, d['lienzo']['fondo'])]
        for c in self.cajas:
            if not c['visible'] or (c['relleno'] is None and c['borde'] is None):
                continue
            a = 'x="%.1f" y="%.1f" width="%.1f" height="%.1f"' % (c['x0'], c['y0'], c['x1'] - c['x0'], c['y1'] - c['y0'])
            a += ' fill="%s"' % (c['relleno'] or 'none')
            if c['borde']:
                a += ' stroke="%s" stroke-width="%.1f"' % (c['borde'], c['grosor'])
                if c['punteada']:
                    a += ' stroke-dasharray="12 8"'
            o.append('<rect %s/>' % a)
        for b in self.barras:
            o.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="%s"/>' % (
                b['x0'], b['y0'], b['x1'] - b['x0'], b['y1'] - b['y0'], b['color']))
        for t in self.trazos:
            pts = ' '.join('%.1f,%.1f' % p for p in t['puntos'])
            a = 'points="%s" fill="none" stroke="%s" stroke-width="%.1f"' % (pts, t['color'], t['grosor'])
            if t['punteada']:
                a += ' stroke-dasharray="10 8"'
            if t['flecha']:
                a += ' marker-end="url(#punta)"'
            o.append('<polyline %s/>' % a)
        for t in self.textos:
            a = 'x="%.1f" y="%.1f" font-family="%s" font-size="%d" fill="%s"' % (
                t['x'], t['y'], FAMILIA[t['fam']], t['px'], t['color'])
            if t['peso'] == 'b':
                a += ' font-weight="bold"'
            o.append('<text %s>%s</text>' % (a, escape(t['t'])))
        o.append('</svg>')
        return '\n'.join(o) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    return Dibujo(cargar(ruta)).componer()


def main():
    dib = maquetar()
    with open(SVG, 'w', encoding='utf-8') as f:
        f.write(dib.svg())
    print('LG-02.svg: %d × %d px · %d cajas · %d renglones · %d trazos' % (
        dib.d['lienzo']['ancho'], round(dib.alto), sum(1 for c in dib.cajas if c['visible']),
        len(dib.textos), len(dib.trazos)))


if __name__ == '__main__':
    sys.exit(main())
