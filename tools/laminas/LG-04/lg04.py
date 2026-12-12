#!/usr/bin/env python3
"""LG-04 2.0 · compositor de la pizarra de la guía 4 (agentes, orquestación, skills y memoria).

Método de LC-00 (LC-00-Conjunto/LEEME.md): la lámina se define en ../LG-04.def.json,
este programa (sólo biblioteca estándar) escribe ../LG-04.svg y el SVG se renderiza
con Inkscape. El SVG nunca se edita a mano: toda corrección va en la definición.
La tabla de anchos de DejaVu y el estimador son los de lc00.py (LC-00 1.1).
El molde es el mapa-simple: descenso vertical por pasos, con la
pregunta a la izquierda, el artefacto en una caja gris monoespaciada en el centro
y el ejemplo del caso a la derecha.

Uso:  python3 Generadores/lg04.py            (desde la carpeta LG-04-Agentes)

El verificador (verificar_lg04.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
"""
import json
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '04-Agentes')
DEF = os.path.join(RAIZ, 'LG-04.def.json')
SVG = os.path.join(RAIZ, 'LG-04.svg')

# --- tabla de anchos (copiada de lc00.py) ---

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
INTERLINEA = 1.28


def fuente(fam, peso):
    return fam + ('-b' if peso == 'b' else '')


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fuente(fam, peso)]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


def partir_runs(texto):
    """'a **b** c' -> [('a ', False), ('b', True), (' c', False)]"""
    return [(t, i % 2 == 1) for i, t in enumerate(texto.split('**')) if t]


class Pizarra:
    def __init__(self, d):
        self.d = d
        self.c = d['colores']
        self.e = d['estilos']
        lz = d['lienzo']
        self.W = lz['ancho']
        self.M = lz['margen']
        self.col = lz['col']
        self.rects = []      # {id, x, y, w, h, padre, fill, stroke, sw, dash, visible}
        self.idx = {}
        self.textos = []     # {x, y, w, h, base, runs, est, caja, ancla}
        self.trazos = []     # {id, pts, flecha, desde, hasta, color, sw, dash, decor}
        self.ciclos = []
        self.pend_flechas = []

    # ------------------------------------------------------------ primitivas
    def est(self, n):
        return self.e[n]

    def medir(self, t, est, neg=None):
        s = self.est(est)
        peso = 'b' if (neg if neg is not None else s['peso'] == 'b') else 'r'
        return ancho_texto(t, s['fam'], peso, s['px'])

    def alto_linea(self, est):
        return self.est(est)['px'] * INTERLINEA

    def escribir(self, texto, est, x, y, maxw, caja, sangria=0.0, ancla='start'):
        """Escribe el texto partido desde (x, y) (y = borde superior). Devuelve el nuevo y."""
        s = self.est(est)
        lh = self.alto_linea(est)
        for parrafo in texto.split('\n'):
            rs = partir_parrafo(self, parrafo, est, maxw, sangria)
            for k, renglon in enumerate(rs):
                dx = sangria if k > 0 else 0.0
                w = sum(ancho_texto(t, s['fam'], 'b' if n else 'r', s['px']) for t, n in renglon)
                xx = x + dx
                if ancla == 'middle':
                    xx = x + (maxw - w) / 2.0
                self.textos.append({'x': xx, 'y': y, 'w': w, 'h': lh, 'base': y + s['px'] * 1.0,
                                    'runs': renglon, 'est': est, 'caja': caja})
                y += lh
        return y

    def rect(self, id_, x, y, w, h, padre, fill='none', stroke='none', sw=0, dash=None, visible=True, rx=0):
        r = {'id': id_, 'x': x, 'y': y, 'w': w, 'h': h, 'padre': padre, 'fill': fill,
             'stroke': stroke, 'sw': sw, 'dash': dash, 'visible': visible, 'rx': rx}
        self.rects.append(r)
        self.idx[id_] = r
        return r

    def trazo(self, id_, pts, flecha=True, desde=None, hasta=None, color=None, sw=2, dash=None, decor=False):
        self.trazos.append({'id': id_, 'pts': pts, 'flecha': flecha, 'desde': desde, 'hasta': hasta,
                            'color': color or self.c['linea'], 'sw': sw, 'dash': dash, 'decor': decor})

    # ------------------------------------------------------------ bloques
    def chips(self, textos, x, y, w, padre, pref):
        """Etiquetas chicas con borde fino, en renglones; una etiqueta larga se parte."""
        lh = self.alto_linea('chico')
        cx, cy, fila = x, y, 0.0
        for k, t in enumerate(textos):
            tw = min(self.medir(t, 'chico') + 20, w)
            n = len(partir_parrafo(self, t, 'chico', tw - 20, 0))
            alto = n * lh + 8
            if cx > x and cx + tw > x + w:
                cx, cy, fila = x, cy + fila + 8, 0.0
            cid = '%s-chip%d' % (pref, k)
            self.rect(cid, cx, cy, tw, alto, padre, fill='#ffffff', stroke=self.c['borde'], sw=1.5, rx=6)
            self.escribir(t, 'chico', cx + 10, cy + 4, tw - 20, cid)
            cx += tw + 10
            fila = max(fila, alto)
        return cy + fila

    def bloque_tema(self, t, x, y, w, padre):
        r = self.rect(t['id'], x, y, w, 0, padre)
        ix = x + 22
        iw = w - 22
        yy = y
        # título + id en chico
        wt = self.medir(t['titulo'], 'tema')
        wid = self.medir(t['id'], 'id')
        if wt + 14 + wid <= iw:
            self.escribir(t['titulo'], 'tema', ix, yy, iw, t['id'])
            dif = self.est('tema')['px'] - self.est('id')['px']
            self.escribir(t['id'], 'id', ix + wt + 14, yy + dif * 1.0, wid + 1, t['id'])
            yy += self.alto_linea('tema')
        else:
            yy = self.escribir(t['titulo'], 'tema', ix, yy, iw, t['id'])
            yy = self.escribir(t['id'], 'id', ix, yy, iw, t['id'])
        yy += 2
        yy = self.escribir(t['es'], 'cuerpo', ix, yy, iw, t['id'])
        if t.get('noes'):
            yy += 2
            yy = self.escribir(t['noes'], 'noes', ix, yy, iw, t['id'])
        if t.get('flecha'):
            yy += 4
            yy = self.escribir('↓ ' + t['flecha']['t'] + ' (' + t['flecha']['a'] + ')', 'marca', ix, yy, iw, t['id'])
        if t.get('remisiones'):
            yy += 8
            yy = self.chips(t['remisiones'], ix, yy, iw, t['id'], t['id'])
        r['h'] = yy - y + 6
        self.trazo(t['id'] + '-barra', [(x + 5, y + 4), (x + 5, y + r['h'] - 4)], flecha=False,
                   color=self.c['regla'], sw=5, decor=True)
        if t.get('flecha'):
            self.pend_flechas.append((t['id'], t['flecha']))
        return y + r['h']

    def caja_mono(self, id_, titulo, contenido, x, y, w, padre, pregunta=None, p=None):
        pad = 16
        r = self.rect(id_, x, y, w, 0, padre, fill=self.c['relleno'], stroke=self.c['borde'], sw=1.5)
        yy = y + pad
        yy = self.escribir(titulo, 'art-tit', x + pad, yy, w - 2 * pad, id_)
        if pregunta:
            yy += 2
            txt = ('P%d · ' % p if p else '') + pregunta
            yy = self.escribir(txt, 'pq', x + pad, yy, w - 2 * pad, id_)
        if contenido:
            yy += 8
            sang = self.medir('- ', 'art')
            for item in contenido:
                if item.endswith(':'):
                    yy = self.escribir(item, 'art', x + pad, yy, w - 2 * pad, id_)
                else:
                    yy = self.escribir('- ' + item, 'art', x + pad, yy, w - 2 * pad, id_, sangria=sang)
        r['h'] = yy - y + pad
        return y + r['h']

    def bloque_der(self, b, x, y, w, padre):
        tipo = b['tipo']
        if tipo == 'ejemplo':
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = self.escribir(b['titulo'], 'bloque-tit', x, y, w, b['id'])
            for c in b['citas']:
                yy += 6
                yy = self.escribir(c['rotulo'], 'chico', x, yy, w, b['id'])
                if c.get('mono'):
                    cid = c['id']
                    rc = self.rect(cid, x + 18, yy + 4, w - 18, 0, b['id'], fill=self.c['relleno2'], stroke=self.c['borde'], sw=1)
                    y2 = self.escribir(c['t'], 'art', x + 30, yy + 12, w - 42, cid)
                    rc['h'] = y2 - (yy + 4) + 8
                    yy = yy + 4 + rc['h']
                else:
                    y0 = yy + 2
                    y2 = self.escribir(c['t'], 'cita', x + 22, y0, w - 22, b['id'])
                    self.trazo(c['id'] + '-barra', [(x + 6, y0 + 2), (x + 6, y2 - 2)], flecha=False,
                               color=self.c['regla'], sw=5, decor=True)
                    yy = y2
            if b.get('pie'):
                yy += 6
                yy = self.escribir(b['pie'], 'chico', x, yy, w, b['id'])
            if b.get('marca'):
                yy += 6
                yy = self.escribir(b['marca'], 'marca', x, yy, w, b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'guia':
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = self.escribir(b['t'], 'noes', x, y, w, b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'texto':
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = self.escribir(b['t'], b.get('est', 'cuerpo'), x, y, w, b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'malobueno' and w < 600:
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = y
            for m in b['malo']:
                yy = self.escribir('**Malo:** ' + m, 'cuerpo', x, yy, w, b['id'])
            yy += 4
            for m in b['bueno']:
                yy = self.escribir('**Bueno:** ' + m, 'cuerpo', x, yy, w, b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'malobueno':
            r = self.rect(b['id'], x, y, w, 0, padre)
            mitad = (w - 30) / 2.0
            ya = self.escribir('Malo:', 'bloque-tit', x, y, mitad, b['id'])
            for m in b['malo']:
                ya = self.escribir(m, 'cuerpo', x, ya, mitad, b['id'])
            xb = x + mitad + 30
            yb = self.escribir('Bueno:', 'bloque-tit', xb, y, mitad, b['id'])
            for m in b['bueno']:
                yb = self.escribir(m, 'cuerpo', xb, yb, mitad, b['id'])
            yy = max(ya, yb)
            self.trazo(b['id'] + '-sep', [(x + mitad + 15, y + 4), (x + mitad + 15, yy - 4)], flecha=False,
                       color=self.c['regla'], sw=3, decor=True)
            r['h'] = yy - y
            return yy
        if tipo == 'nota':
            pad = 16
            r = self.rect(b['id'], x, y, w, 0, padre, fill='#ffffff', stroke=self.c['borde'], sw=1.5)
            yy = self.escribir(b['titulo'], 'bloque-tit', x + pad, y + pad, w - 2 * pad, b['id'])
            for l in b['lineas']:
                yy += 2
                yy = self.escribir(l, 'cuerpo', x + pad, yy, w - 2 * pad, b['id'])
            r['h'] = yy - y + pad
            return y + r['h']
        if tipo == 'leyenda':
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = y
            for l in b['lineas']:
                yy = self.escribir(l, 'chico', x, yy, w, b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'remision':
            r = self.rect(b['id'], x, y, w, 0, padre)
            yy = self.chips(b['lineas'], x, y, w, b['id'], b['id'])
            r['h'] = yy - y
            return yy
        if tipo == 'carpeta':
            return self.caja_mono(b['id'], b['titulo'], b['contenido'], x, y, w, padre)
        raise ValueError('tipo desconocido: %s' % tipo)

    def columna(self, id_, x, y, w, padre):
        return self.rect(id_, x, y, w, 0, padre, visible=False)

    def cerrar(self, r, yfin):
        r['h'] = yfin - r['y']

    # ------------------------------------------------------------ zonas
    def cabecera(self, y):
        cab = self.d['cabecera']
        M, W = self.M, self.W
        z = self.rect('CAB', M, y, W - 2 * M, 0, 'LAMINA', visible=False)
        yy = self.escribir(cab['sup'], 'sup', M, y, W - 2 * M, 'CAB')
        yy += 10
        yy = self.escribir(cab['titulo']['t'], 'titulo', M, yy, W - 2 * M, 'CAB')
        yy += 6
        yy = self.escribir(cab['arco']['t'], 'arco', M, yy, W - 2 * M, 'CAB')
        yy += 14
        yy = self.escribir(cab['pregunta']['t'], 'apertura', M, yy, W - 2 * M, 'CAB')
        yy += 28
        wi = 1080
        xi, xd = M, M + wi + 80
        wd = W - M - xd
        ci = self.columna('CAB-I', xi, yy, wi, 'CAB')
        cd = self.columna('CAB-D', xd, yy, wd, 'CAB')
        y1 = yy
        for b in cab['izq']:
            y1 = self.bloque_der(b, xi, y1, wi, 'CAB-I') + 18
        y2 = yy
        for b in cab['der']:
            y2 = self.bloque_der(b, xd, y2, wd, 'CAB-D') + 18
        self.cerrar(ci, y1 - 18)
        self.cerrar(cd, y2 - 18)
        yfin = max(y1, y2)
        self.cerrar(z, yfin)
        return yfin

    def encabezado_paso(self, n, nombre, id_, pregunta, x, y, w, caja):
        # 2.0 (H9 de la revisión): el id de la unidad va siempre debajo del título, en los seis pasos
        t = 'Paso %d: %s' % (n, nombre)
        yy = self.escribir(t, 'paso', x, y, w, caja)
        yy = self.escribir(id_, 'id', x, yy, w, caja)
        yy += 4
        yy = self.escribir(pregunta, 'preg', x, yy, w, caja)
        return yy

    def regla(self, id_, y):
        self.trazo(id_, [(self.M, y), (self.W - self.M, y)], flecha=False, color=self.c['regla'], sw=2, decor=True)

    def banda_paso(self, b, y):
        M, W = self.M, self.W
        sep = self.d['lienzo']['sep_banda']
        self.regla('REGLA-' + b['id'], y)
        y += sep / 2.0
        bid = 'BANDA-' + b['id']
        z = self.rect(bid, M, y, W - 2 * M, 0, 'LAMINA', visible=False)
        (lx, lw), (cx, cw), (rx_, rw) = self.col['L'], self.col['C'], self.col['R']
        cl = self.columna(b['id'], lx, y, lw, bid)
        yl = self.encabezado_paso(b['n'], b['nombre'], b['id'], b['pregunta'], lx, y, lw, b['id'])
        yl += 22
        for t in b['temas']:
            yl = self.bloque_tema(t, lx, yl, lw, b['id']) + 20
        yl = self.escribir(b['ejemplos'], 'chico', lx + 22, yl, lw - 22, b['id'])
        if b.get('remisiones'):
            yl += 10
            yl = self.chips(b['remisiones'], lx + 22, yl, lw - 22, b['id'], b['id'] + '-rem')
        self.cerrar(cl, yl)
        cc = self.columna('C-' + b['id'], cx, y, cw, bid)
        yc = y
        for a in b['artefactos']:
            self.pend_cadena.append(a['id'])
            yc = self.caja_mono(a['id'], a['titulo'], a['contenido'], cx, yc, cw, 'C-' + b['id'],
                                pregunta=a['pregunta'], p=a['p'])
            if a.get('ciclo'):
                c = a['ciclo']
                yc += 8
                cid = c['id']
                xh = cx + cw / 2.0 + 16
                rc = self.rect(cid, xh, yc, cx + cw - xh, 0, 'C-' + b['id'])
                y2 = self.escribir(c['t'], 'chico', xh, yc, cx + cw - xh, cid)
                rc['h'] = y2 - yc
                yc = y2
                self.ciclos.append((cid, a['id'], c['a']))
            yc += 64
        yc -= 64
        self.cerrar(cc, yc)
        cr = self.columna('R-' + b['id'], rx_, y, rw, bid)
        yr = y
        for d in b['derecha']:
            yr = self.bloque_der(d, rx_, yr, rw, 'R-' + b['id']) + 26
        yr -= 26
        self.cerrar(cr, yr)
        yfin = max(yl, yc, yr)
        if b.get('grilla'):
            yfin = self.grilla(b['grilla'], M, yfin + 40, W - 2 * M, bid)
        self.cerrar(z, yfin)
        return yfin + sep / 2.0

    def grilla(self, g, x, y, w, padre):
        gid = g['id']
        z = self.rect(gid, x, y, w, 0, padre, visible=False)
        yy = self.escribir(g['titulo'], 'art-tit', x, y, w, gid)
        yy += 14
        anchos = g['anchos']
        k = w / float(sum(anchos))
        anchos = [a * k for a in anchos]
        # encabezado
        pad = 10
        alt = 0
        tmp = []
        for a, c in zip(anchos, g['columnas']):
            tmp.append(len(partir_parrafo(self, c, 'art-tit', a - 2 * pad, 0)))
        hcab = max(tmp) * self.alto_linea('art-tit') + 2 * pad
        xx = x
        for i, (a, c) in enumerate(zip(anchos, g['columnas'])):
            cid = '%s-c%d' % (gid, i)
            self.rect(cid, xx, yy, a, hcab, gid, fill=self.c['relleno'], stroke=self.c['borde'], sw=1.5)
            self.escribir(c, 'art-tit', xx + pad, yy + pad, a - 2 * pad, cid)
            xx += a
        yy += hcab
        # 2.0 (H2 de la revisión): las celdas que ya fija el temario se escriben; las demás quedan punteadas
        celdas = g.get('celdas', {})
        lh = self.alto_linea('art')
        for j, (f, fam) in enumerate(zip(g['filas'], g['familias'])):
            xx = x
            fill = '#ffffff' if fam == 'construir' else self.c['relleno']
            fila = celdas.get(f, {})
            textos = [f] + [fila.get(c, '') for c in g['columnas'][1:]]
            nl = max(len(partir_parrafo(self, t, 'art', a - 2 * pad, 0)) for t, a in zip(textos, anchos) if t)
            hf = nl * lh + 2 * pad + 4
            for i, a in enumerate(anchos):
                cid = '%s-f%d-%d' % (gid, j, i)
                self.rect(cid, xx, yy, a, hf, gid, fill=fill, stroke=self.c['borde'], sw=1)
                if textos[i]:
                    self.escribir(textos[i], 'art', xx + pad, yy + pad + 2, a - 2 * pad, cid)
                else:
                    self.trazo(cid + '-vacia', [(xx + pad + 4, yy + hf - pad - 2), (xx + a - pad - 4, yy + hf - pad - 2)],
                               flecha=False, color=self.c['regla'], sw=1.5, dash='4,6', decor=True)
                xx += a
            yy += hf
        yy += 12
        yy = self.escribir(g['nota'], 'chico', x, yy, w, gid)
        self.cerrar(z, yy)
        return yy

    def banda_bif(self, b, y):
        M, W = self.M, self.W
        sep = self.d['lienzo']['sep_banda']
        self.regla('REGLA-BIF', y)
        y += sep / 2.0
        bid = b['id']
        z = self.rect(bid, M, y, W - 2 * M, 0, 'LAMINA', visible=False)
        (lx, lw), (cx, cw), (rx_, rw) = self.col['L'], self.col['C'], self.col['R']
        # arriba: pregunta (izq), P9 (centro), seis preguntas (der)
        ci = self.columna('BIF-I', lx, y, lw, bid)
        yl = self.escribir('Pasos 4 y 5 · la pregunta que abre las dos familias', 'chico', lx, y, lw, 'BIF-I')
        yl += 6
        rq = self.rect(b['pregunta']['id'], lx, yl, lw, 0, 'BIF-I')
        y2 = self.escribir(b['pregunta']['t'], 'apertura', lx, yl, lw, b['pregunta']['id'])
        rq['h'] = y2 - yl
        self.cerrar(ci, y2)
        cc = self.columna('C-BIF', cx, y, cw, bid)
        a = b['artefacto']
        self.pend_cadena.append(a['id'])
        yc = self.caja_mono(a['id'], a['titulo'], a['contenido'], cx, y, cw, 'C-BIF', pregunta=a['pregunta'], p=a['p'])
        self.cerrar(cc, yc)
        cr = self.columna('R-BIF', rx_, y, rw, bid)
        pie = b['pie']
        yr = self.bloque_der({'tipo': 'nota', 'id': pie['id'], 'titulo': pie['titulo'], 'lineas': pie['lineas']}, rx_, y, rw, 'R-BIF')
        self.cerrar(cr, yr)
        ytop = max(y2, yc, yr) + 110
        self.y_split = ytop - 55
        ramas = []
        alturas = []
        lz = self.d['lienzo']['rama']
        for r in b['ramas']:
            x0, w0 = lz[r['lado']]
            rr = self.rect(r['id'], x0, ytop, w0, 0, bid, stroke=self.c['regla'], sw=2)
            pad = 24
            xi, wi = x0 + pad, w0 - 2 * pad
            yy = self.encabezado_paso(r['n'], r['nombre'], r['id'], r['pregunta'], xi, ytop + pad, wi, r['id'])
            yy += 8
            rid = r['rama']['id']
            rrm = self.rect(rid, xi, yy, wi, 0, r['id'])
            y3 = self.escribir(r['rama']['t'], 'rama', xi, yy, wi, rid)
            y3 = self.escribir(r['explica'], 'noes', xi, y3 + 2, wi, rid)
            rrm['h'] = y3 - yy
            yy = y3 + 24
            wt = lz['sub_temas']
            hue = lz['hueco']
            ct = self.columna(r['id'] + '-T', xi, yy, wt, r['id'])
            yt = yy
            for t in r['temas']:
                yt = self.bloque_tema(t, xi, yt, wt, r['id'] + '-T') + 20
            yt = self.escribir(r['ejemplos'], 'chico', xi + 22, yt, wt - 22, r['id'] + '-T')
            self.cerrar(ct, yt)
            xd, wd = xi + wt + hue, wi - wt - hue
            cd = self.columna(r['id'] + '-D', xd, yy, wd, r['id'])
            ar = r['artefacto']
            yd = self.caja_mono(ar['id'], ar['titulo'], ar['contenido'], xd, yy, wd, r['id'] + '-D')
            for d in r['derecha']:
                yd = self.bloque_der(d, xd, yd + 24, wd, r['id'] + '-D')
            self.cerrar(cd, yd)
            alturas.append(max(yt, yd) + pad - ytop)
            ramas.append(rr)
        hmax = max(alturas)
        for rr in ramas:
            rr['h'] = hmax
        # bifurcación: P9 -> ramas
        p9 = self.idx['P9']
        xs = p9['x'] + p9['w'] / 2.0
        ysp = self.y_split
        for rr in ramas:
            xm = rr['x'] + rr['w'] / 2.0
            self.trazo('BIF-' + rr['id'], [(xs, p9['y'] + p9['h']), (xs, ysp), (xm, ysp), (xm, rr['y'])],
                       desde='P9', hasta=rr['id'])
        yfin = ytop + hmax
        self.cerrar(z, yfin)
        self.ramas = ramas
        return yfin + sep / 2.0 + 60

    def pie(self, y):
        M, W = self.M, self.W
        z = self.rect('PIE', M, y, W - 2 * M, 0, 'LAMINA', visible=False)
        xx = M
        hmax = 0
        for s in self.d['salidas']:
            w = self.medir(s['t'], 'bloque-tit') + 48
            r = self.rect(s['id'], xx, y, w, 0, 'PIE', fill=self.c['relleno'], stroke=self.c['linea'], sw=2)
            y2 = self.escribir(s['t'], 'bloque-tit', xx + 24, y + 16, w - 48, s['id'])
            r['h'] = y2 - y + 16
            hmax = max(hmax, r['h'])
            xx += w + 40
        yr = y + hmax + 30
        wr = self.medir(self.d['rotulo'], 'rotulo') + 2
        rr = self.rect('ROTULO', W - M - wr, yr, wr, 0, 'PIE')
        y3 = self.escribir(self.d['rotulo'], 'rotulo', W - M - wr, yr, wr, 'ROTULO')
        rr['h'] = y3 - yr
        self.cerrar(z, y3)
        return y3

    # ------------------------------------------------------------ todo
    def maquetar(self):
        self.pend_cadena = []
        self.rect('LAMINA', 0, 0, self.W, 0, None, visible=False)
        y = self.M
        y = self.cabecera(y) + 20
        bandas = self.d['bandas']
        for b in bandas:
            if b['tipo'] == 'paso':
                if b['id'] == 'U-N11.6':
                    # convergencia de las ramas sobre P10: se dibuja después de maquetar la banda
                    y_ini6 = y
                y = self.banda_paso(b, y) if b['tipo'] == 'paso' else y
            else:
                y = self.banda_bif(b, y)
        y = self.pie(y + 30)
        self.H = int(y + self.M)
        self.idx['LAMINA']['h'] = self.H
        self.conexiones()
        return self

    def conexiones(self):
        cad = self.pend_cadena
        # cadena del centro: P1 -> ... -> P9 (P9 -> ramas -> P10 aparte)
        for a, b in zip(cad, cad[1:]):
            if a == 'P9':
                continue
            ra, rb = self.idx[a], self.idx[b]
            x = ra['x'] + ra['w'] / 2.0
            if b == 'P10':
                continue
            # sale debajo del ciclo si lo hay
            self.trazo('CAD-%s-%s' % (a, b), [(x, ra['y'] + ra['h']), (x, rb['y'])], desde=a, hasta=b)
        # ramas -> P10
        p10 = self.idx['P10']
        xc = p10['x'] + p10['w'] / 2.0
        ram = self.ramas
        ym = ram[0]['y'] + ram[0]['h'] + 40
        for k, rr in enumerate(ram):
            xm = rr['x'] + rr['w'] / 2.0
            if k == 0:
                self.trazo('CONV-' + rr['id'], [(xm, rr['y'] + rr['h']), (xm, ym), (xc, ym), (xc, p10['y'])],
                           desde=rr['id'], hasta='P10')
            else:
                self.trazo('CONV-' + rr['id'], [(xm, rr['y'] + rr['h']), (xm, ym), (xc, ym)],
                           flecha=False, desde=rr['id'], hasta=None)
        # ciclos (se realimenta): por los carriles entre el centro y la derecha
        carril = self.col['carril']
        for k, (cid, src, dst) in enumerate(self.ciclos):
            rs, rd = self.idx[src], self.idx[dst]
            xl = carril[0] + k * (carril[1] - carril[0])
            ys = rs['y'] + rs['h'] / 2.0
            yd = rd['y'] + rd['h'] / 2.0 - 14 + 28 * k
            xr = rs['x'] + rs['w']
            self.trazo(cid + '-flecha', [(xr, ys), (xl, ys), (xl, yd), (rd['x'] + rd['w'], yd)],
                       desde=src, hasta=dst, dash='10,6')
        # flecha BMAD 7 -> Agent Skills: por la izquierda del tema, sobre la barra
        for src, f in self.pend_flechas:
            rs, rd = self.idx[src], self.idx[f['a']]
            xl = rs['x'] - 14
            self.trazo(f['id'], [(rs['x'], rs['y'] + 18), (xl, rs['y'] + 18), (xl, rd['y'] + 18), (rd['x'], rd['y'] + 18)],
                       desde=src, hasta=f['a'])

    # ------------------------------------------------------------ SVG
    def svg(self):
        o = []
        o.append('<?xml version="1.0" encoding="UTF-8"?>')
        o.append('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (self.W, self.H, self.W, self.H))
        o.append('<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">'
                 '<path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>' % self.c['linea'])
        o.append('<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (self.W, self.H, self.d['lienzo']['fondo']))
        for r in self.rects:
            if not r['visible'] or (r['fill'] == 'none' and r['stroke'] == 'none'):
                continue
            o.append('<rect id="%s" x="%.1f" y="%.1f" width="%.1f" height="%.1f" rx="%d" fill="%s" stroke="%s" stroke-width="%.1f"/>'
                     % (escape(r['id']), r['x'], r['y'], r['w'], r['h'], r['rx'], r['fill'], r['stroke'], r['sw']))
        for t in self.trazos:
            pts = ' '.join('%.1f,%.1f' % p for p in t['pts'])
            extra = ''
            if t['dash']:
                extra += ' stroke-dasharray="%s"' % t['dash']
            if t['flecha']:
                extra += ' marker-end="url(#punta)"'
            o.append('<polyline id="%s" points="%s" fill="none" stroke="%s" stroke-width="%.1f"%s/>'
                     % (escape(t['id']), pts, t['color'], t['sw'], extra))
        for t in self.textos:
            s = self.est(t['est'])
            fam = FAMILIA[s['fam']]
            attrs = 'font-family="%s" font-size="%d" fill="%s"' % (fam, s['px'], self.c[s['color']])
            if s.get('it'):
                attrs += ' font-style="italic"'
            tsp = []
            for txt, neg in t['runs']:
                tsp.append('<tspan font-weight="%s">%s</tspan>' % ('bold' if neg else 'normal', escape(txt)))
            o.append('<text x="%.1f" y="%.1f" %s xml:space="preserve">%s</text>' % (t['x'], t['base'], attrs, ''.join(tsp)))
        o.append('</svg>')
        return '\n'.join(o) + '\n'


def partir_parrafo(p, parrafo, est, maxw, sangria):
    """Parte un párrafo; los renglones de continuación llevan la sangría."""
    s = p.est(est)
    base_neg = s['peso'] == 'b'
    palabras = []
    for trozo, neg in partir_runs(parrafo):
        partes = trozo.split(' ')
        for k, w in enumerate(partes):
            if w == '':
                continue
            palabras.append((w, neg or base_neg))
    if not palabras:
        return [[]]
    rs, ren, ancho = [], [], 0.0
    for w, neg in palabras:
        peso = 'b' if neg else 'r'
        wp = ancho_texto(w, s['fam'], peso, s['px'])
        we = ancho_texto(' ', s['fam'], peso, s['px'])
        lim = maxw - (sangria if rs else 0.0)
        if ren and ancho + we + wp > lim:
            rs.append(ren)
            ren, ancho = [], 0.0
        if ren:
            ren.append((' ' + w, neg))
            ancho += we + wp
        else:
            ren.append((w, neg))
            ancho = wp
    rs.append(ren)
    # fusionar corridas del mismo peso
    out = []
    for ren in rs:
        m = []
        for t, n in ren:
            if m and m[-1][1] == n:
                m[-1] = (m[-1][0] + t, n)
            else:
                m.append((t, n))
        out.append(m)
    return out


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).maquetar()


def main():
    p = maquetar()
    with open(SVG, 'w', encoding='utf-8') as f:
        f.write(p.svg())
    print('LG-04.svg: %d x %d, %d cajas, %d renglones, %d trazos' % (p.W, p.H, len(p.rects), len(p.textos), len(p.trazos)))


if __name__ == '__main__':
    main()
