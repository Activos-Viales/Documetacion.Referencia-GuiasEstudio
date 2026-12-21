#!/usr/bin/env python3
"""LG-01E 1.4 · generador del póster «Mapeos de EF Core» (guía 1).

Lee ../LG-01E.def.json y escribe ../LG-01E.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/lg01e.py            (desde la carpeta LG-01E)
      python3 Generadores/lg01e.py --def otra.def.json --svg otro.svg

Toma de LG-05E y LG-06E la tabla de anchos por carácter (hmtx de DejaVu), el
margen del 3 % y la idea de que el verificador importe este módulo: lo que se
dibuja es lo que se verifica. La maquetación es la de un tablero de señales:
un pórtico con cuatro paneles (lo que se necesita), un carril por panel, y en
cada carril los postes de sus filas, uno por caso del anexo. Cada poste apila,
de arriba abajo: cabeza (escudo con el número, caso, ejemplo vial y dueño),
placa gris (la configuración), calzada, corte del terreno (lo que queda en la
base, con su sello) y notas. Todo crece hasta su alto natural, medido con la
tabla de anchos; los rectángulos de las zonas son el tope y el verificador lo
controla.
"""
import json
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '01-Arquitectura-NET-Clean')
DEF = os.path.join(RAIZ, 'LG-01E.def.json')
SVG = os.path.join(RAIZ, 'LG-01E.svg')

# ---------------------------------------------------------------------------
# Anchos de avance de DejaVu Sans, Condensed y Mono (unidades de 1/2048 em),
# leídos de la tabla hmtx de los TTF instalados (los mismos de LG-06E; el avance
# de la Mono se volvió a leer el 2026-12-17: 1233). Un carácter fuera de la
# tabla cuenta 1300 y el verificador lo marca. MARGEN cubre el redondeo.
# ---------------------------------------------------------------------------
CARS = ' !"#$%&\'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~áéíóúüñÁÉÍÓÚÜÑ¿¡«»·→←↓↑–—…“”‘’ªº×≥≤°✕✓≈\xa0'
ANCHOS = {
    'sans': '28b 335 3ae 6b4 517 79a 63d 233 31f 31f 400 6b4 28b 2e3 28b 2b2 517 517 517 517 517 517 517 517 517 517 2b2 2b2 6b4 6b4 6b4 43f 800 579 57d 596 629 50e 49a 633 604 25c 25c 53f 475 6e7 5fc 64c 4d3 64c 58f 514 4e3 5db 579 7e9 57b 4e3 57b 31f 2b2 31f 6b4 400 400 4e7 514 466 514 4ec 2d1 514 512 239 239 4a2 239 7cb 512 4e5 514 514 34a 42b 323 512 4bc 68b 4bc 4bc 433 517 2b2 517 6b4 4e7 4ec 239 4e5 512 512 512 579 50e 25c 64c 5db 5db 5fc 43f 335 4e5 4e5 28b 6b4 6b4 6b4 6b4 400 800 800 425 425 28b 28b 3c5 3c5 6b4 6b4 6b4 400 6b4 6b4 6b4 28b',
    'sans-b': '2c9 3a6 42b 6b4 591 804 6fa 273 3a8 3a8 42f 6b4 30a 352 30a 2ec 591 591 591 591 591 591 591 591 591 591 333 333 6b4 6b4 6b4 4a4 800 631 619 5df 6a4 577 577 691 6b2 2fa 2fa 633 519 7f6 6b2 6cd 5dd 6cd 629 5c3 575 67f 631 8d3 62b 5cb 5cd 3a8 2ec 3a8 6b4 400 400 566 5ba 4be 5ba 56d 37b 5ba 5b2 2be 2be 552 2be 856 5b2 57f 5ba 5ba 3f2 4c3 3d3 5b2 537 764 529 537 4a8 5b2 2ec 5b2 6b4 566 56d 2be 57f 5b2 5b2 5b2 631 577 2fa 6cd 67f 67f 6b2 4a4 3a6 52b 52b 30a 6b4 6b4 6b4 6b4 400 800 800 542 542 30a 30a 483 483 6b4 6b4 6b4 400 6b4 6b4 6b4 2c9',
    'sans-i': '28b 335 3ae 6b4 517 79a 63d 233 31f 31f 400 6b4 28b 2e3 28b 2b2 517 517 517 517 517 517 517 517 517 517 2b2 2b2 6b4 6b4 6b4 43f 800 579 57d 596 629 50e 49a 633 604 25c 25c 53f 475 6e7 5fc 64c 4d3 64c 58f 514 4e3 5db 579 7e9 57b 4e3 57b 31f 2b2 31f 6b4 400 400 4e7 514 466 514 4ec 2d1 514 512 239 239 4a2 239 7cb 512 4e5 514 514 34a 42b 323 512 4bc 68b 4bc 4bc 433 517 2b2 517 6b4 4e7 4ec 239 4e5 512 512 512 579 50e 25c 64c 5db 5db 5fc 43f 335 4f0 4f0 28b 6b4 6b4 6b4 6b4 400 800 800 425 425 28b 28b 3c5 3c5 6b4 6b4 6b4 400 6b4 6b4 6b4 28b',
    'sans-bi': '2c9 3a6 42b 591 591 804 6fa 273 3a8 3a8 42f 6b4 30a 352 30a 2ec 591 591 591 591 591 591 591 591 591 591 333 333 6b4 6b4 6b4 4a4 800 631 619 5df 6a4 577 577 691 6b2 2fa 2fa 633 519 7f6 6b2 6cd 5dd 6cd 629 5c3 575 67f 631 8d3 62b 5cb 5cd 3a8 2ec 3a8 6b4 400 400 566 5ba 4be 5ba 56d 37b 5ba 5b2 2be 2be 552 2be 856 5b2 57f 5ba 5ba 3f2 4c3 3d3 5b2 537 764 529 537 4a8 5b2 2ec 5b2 6b4 566 56d 2be 57f 5b2 5b2 5b2 631 577 2fa 6cd 67f 67f 6b2 4a4 3a6 533 533 30a 6b4 6b4 6b4 6b4 400 800 800 527 527 30a 30a 483 483 6b4 6b4 6b4 400 6b4 6b4 6b4 2c9',
    'cond': '249 2e2 34f 608 494 6d7 59d 1fa 2cf 2cf 399 608 249 299 249 26d 494 494 494 494 494 494 494 494 494 494 26d 26d 608 608 608 3d2 733 4ec 4f0 507 58b 48c 424 594 56a 21f 21f 4b8 402 636 562 5aa 457 5aa 500 492 465 545 4ec 71e 4ee 465 4ee 2cf 26d 2cf 608 399 399 469 492 3f5 492 46e 288 492 490 200 200 42b 200 703 490 467 492 492 2f5 3c0 2d2 490 442 5e3 442 442 3c7 494 26d 494 608 469 46e 200 467 490 490 490 4ec 48c 21f 5aa 545 545 562 3d2 2e2 467 467 249 608 608 608 608 399 733 733 3ba 3ba 249 249 364 364 608 608 608 399 608 608 608 249',
    'cond-b': '281 348 3c0 608 502 736 647 234 34a 34a 3c3 608 2bc 2fd 2bc 2a1 502 502 502 502 502 502 502 502 502 502 2e1 2e1 608 608 608 42d 733 592 57c 548 5fa 4eb 4eb 5e8 606 2ad 2ad 594 496 72a 606 61e 546 61e 58b 52f 4e9 5d8 592 7f1 58d 536 538 34a 2a1 34a 608 399 399 4db 527 444 527 4e2 321 527 520 277 277 4c9 277 780 520 4f2 527 527 38d 449 371 520 4b1 6a6 4a4 4b1 430 520 2a1 520 608 4db 4e2 277 4f2 520 520 520 592 4eb 2ad 61e 5d8 5d8 606 42d 348 4a6 4a6 2bc 608 608 608 608 399 733 733 4bb 4bb 2bc 2bc 40f 40f 608 608 608 399 608 608 608 281',
    'cond-i': '249 2e2 34f 608 494 6d7 59d 1fa 2cf 2cf 399 608 249 299 249 26d 494 494 494 494 494 494 494 494 494 494 26d 26d 608 608 608 3d2 733 4ec 4f0 507 58b 48c 424 594 56a 21f 21f 4b8 402 636 562 5aa 457 5aa 500 492 465 545 4ec 71e 4ee 465 4ee 2cf 26d 2cf 608 399 399 469 492 3f5 492 46e 288 492 490 200 200 42b 200 703 490 467 492 492 2f5 3c0 2d2 490 442 5e3 442 442 3c7 494 26d 494 608 469 46e 200 467 490 490 490 4ec 48c 21f 5aa 545 545 562 3d2 2e2 471 471 249 608 608 608 608 399 733 733 3ba 3ba 249 249 364 364 608 608 608 399 608 608 608 249',
    'cond-bi': '281 348 3c0 502 502 736 647 234 34a 34a 3c3 608 2bc 2fd 2bc 2a1 502 502 502 502 502 502 502 502 502 502 2e1 2e1 608 608 608 42d 733 592 57c 548 5fa 4eb 4eb 5e8 606 2ad 2ad 594 496 72a 606 61e 546 61e 58b 52f 4e9 5d8 592 7f1 58d 536 538 34a 2a1 34a 608 399 399 4db 527 444 527 4e2 321 527 520 277 277 4c9 277 780 520 4f2 527 527 38d 449 371 520 4b1 6a6 4a4 4b1 430 520 2a1 520 608 4db 4e2 277 4f2 520 520 520 592 4eb 2ad 61e 5d8 5d8 606 42d 348 4ad 4ad 2bc 608 608 608 608 399 733 733 4a3 4a3 2bc 2bc 40f 40f 608 608 608 399 608 608 608 281',
    'mono': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
    'mono-b': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
}
MARGEN = 1.03
ANCHO = {k: dict(zip(CARS, (int(h, 16) for h in v.split()))) for k, v in ANCHOS.items()}
FAMILIA = {'sans': 'DejaVu Sans', 'cond': 'DejaVu Sans Condensed', 'mono': 'DejaVu Sans Mono'}
INTER = 1.3          # alto del renglón, en em
BASE = 1.0           # de la cabeza del renglón a la línea de base, en em
FUERA = set()        # caracteres sin ancho en la tabla


def ancho(t, fam, negrita, px):
    tab = ANCHO[fam + ('-b' if negrita else '')]
    s = 0
    for c in t:
        if c not in tab:
            FUERA.add(c)
        s += tab.get(c, 1300)
    return s * px / 2048.0 * MARGEN


def corridas(md, fam, px, negrita=False, px_mono=None):
    """Texto con `código` y **negrita** -> [(texto, familia, negrita, px)]."""
    out, buf, cod, neg = [], '', False, negrita

    def vaciar():
        if buf:
            out.append((buf, 'mono' if cod else fam, False if cod else neg, (px_mono or px) if cod else px))
    i = 0
    while i < len(md):
        if not cod and md.startswith('**', i):
            vaciar(); buf = ''; neg = not neg; i += 2; continue
        if md[i] == '`':
            vaciar(); buf = ''; cod = not cod; i += 1; continue
        buf += md[i]; i += 1
    vaciar()
    return out


def _unir(linea):
    """Junta corridas contiguas del mismo estilo."""
    out = []
    for r in linea:
        if out and out[-1][1:] == r[1:]:
            out[-1] = (out[-1][0] + r[0],) + r[1:]
        else:
            out.append(r)
    return out


def envolver(cs, w):
    """Parte las corridas en renglones de ancho <= w. Devuelve [(corridas, ancho, partido)]."""
    palabras = [[]]
    for (t, fam, neg, px) in cs:
        for k, p in enumerate(t.split(' ')):
            if k:
                palabras.append([])
            if p:
                palabras[-1].append((p, fam, neg, px))
    palabras = [p for p in palabras if p]
    renglones, cur, cw = [], [], 0.0
    for p in palabras:
        pw = sum(ancho(*r[:3], r[3]) for r in p)
        partido = False
        while pw > w and not cur:
            # una palabra más ancha que el renglón: se parte (el verificador lo marca)
            t = ''.join(r[0] for r in p)
            fam, neg, px = p[0][1:]
            corte = len(t)
            while corte > 1 and ancho(t[:corte], fam, neg, px) > w:
                corte -= 1
            renglones.append((_unir([(t[:corte], fam, neg, px)]), ancho(t[:corte], fam, neg, px), True))
            p = [(t[corte:], fam, neg, px)]
            pw = ancho(*p[0][:3], p[0][3])
            partido = True
        est = p[0][1:]
        if cur and p[0][1] == 'mono' and cur[-1][1] != 'mono':
            est = cur[-1][1:]  # v1.1 (H11): el espacio va con la prosa que lo precede
        sp = ancho(' ', est[0], est[1], est[2])
        if cur and cw + sp + pw > w:
            renglones.append((_unir(cur), cw, False))
            cur, cw = [], 0.0
        if cur:
            cur.append((' ',) + tuple(est))
            cw += sp
        cur.extend(p)
        cw += pw
        del partido
    if cur:
        renglones.append((_unir(cur), cw, False))
    return renglones


class Lamina:
    """Lo maquetado: formas, textos y trazos, en orden de dibujo, con su registro."""

    def __init__(self, d):
        self.d = d
        self.pal = d['paleta']
        self.formas = []      # dict(tipo, id, rol, ... , capa)
        self.textos = []      # dict(id, rol, color, fondo, renglones=[dict(x, base, ancho, px, corridas)], caja, propio)
        self.trazos = []      # obstáculos lineales: dict(id, rol, x0, y0, x1, y1) (rectángulos)
        self.postes = {}      # n -> dict(caja, carril, partes)
        self.obra_postes = {}  # v1.3: n -> dict(caja, partes), filas en obra (forma mínima)
        self.carriles = {}    # letra -> [rect de cada tramo]
        self.celdas = {}      # n -> dict(caja, letra)
        self.paneles = {}     # letra -> rect
        self.figuras = set()  # tipos de figura dibujados (para la leyenda)
        self.leyenda = set()  # tipos con muestra en la leyenda
        self.zonas_usadas = {}

    # -- primitivas -----------------------------------------------------------
    def rect(self, id, x, y, w, h, fill, stroke=None, sw=0, rx=0, rol='', dash=None, obst=False, fig=None):
        f = dict(tipo='rect', id=id, x=x, y=y, w=w, h=h, fill=fill, stroke=stroke, sw=sw, rx=rx, rol=rol, dash=dash)
        self.formas.append(f)
        if obst:
            self.trazos.append(dict(id=id, rol=rol, x0=x, y0=y, x1=x + w, y1=y + h))
        if fig:
            self.figuras.add(fig)
        return f

    def path(self, id, dd, fill, stroke=None, sw=0, rol='', caja=None, obst=False, fig=None, dash=None):
        self.formas.append(dict(tipo='path', id=id, d=dd, fill=fill, stroke=stroke, sw=sw, rol=rol, caja=caja, dash=dash))
        if obst and caja:
            self.trazos.append(dict(id=id, rol=rol, x0=caja[0], y0=caja[1], x1=caja[2], y1=caja[3]))
        if fig:
            self.figuras.add(fig)

    def texto(self, id, md, x, y, w, nivel, color, fondo, rol='', ancla='start', caja=None, propio=None,
              px_mono=None, negrita=None, fam=None, px=None, inter=INTER):
        """Bloque de texto desde (x, y) arriba a la izquierda, ancho w. Devuelve el alto."""
        npx, nfam, nneg = self.d['niveles'][nivel]
        px = px or npx
        fam = fam or nfam
        neg = nneg if negrita is None else negrita
        cs = corridas(md, fam, px, neg, px_mono)
        rens = []
        yy = y
        for (crs, aw, partido) in envolver(cs, w):
            pmax = max(c[3] for c in crs)
            xx = x if ancla == 'start' else (x + (w - aw) / 2.0 if ancla == 'middle' else x + w - aw)
            rens.append(dict(x=xx, base=yy + pmax * BASE, ancho=aw, px=pmax, corridas=crs, partido=partido,
                             top=yy, alto=pmax * inter))
            yy += pmax * inter
        self.textos.append(dict(id=id, rol=rol, md=md, color=color, fondo=fondo, renglones=rens,
                                caja=caja, propio=propio, x=x, y=y, w=w, h=yy - y))
        return yy - y

    def medir(self, md, w, nivel, px_mono=None, negrita=None, inter=INTER, px=None):
        npx, nfam, nneg = self.d['niveles'][nivel]
        cs = corridas(md, nfam, px or npx, nneg if negrita is None else negrita, px_mono)
        rs = envolver(cs, w)
        return sum(max(c[3] for c in r[0]) * inter for r in rs), max([r[1] for r in rs] or [0])

    # -- figuras ----------------------------------------------------------------
    def escudo(self, id, x, y, w, h, numero, px):
        dd = 'M%s %s L%s %s L%s %s Q%s %s %s %s Q%s %s %s %s Z' % tuple(map(f1, (
            x, y, x + w, y, x + w, y + 0.55 * h, x + w, y + 0.88 * h, x + w / 2.0, y + h,
            x, y + 0.88 * h, x, y + 0.55 * h)))
        self.path(id, dd, self.pal['tinta'], rol='escudo', caja=(x, y, x + w, y + h), obst=True, fig='escudo')
        self.texto(id + '-n', str(numero), x, y + h * 0.42 - px * 0.62, w, 'T1', self.pal['blanco'],
                   self.pal['tinta'], rol='numero', ancla='middle', caja=(x, y, x + w, y + h), propio=id, px=px)

    def letra(self, id, x, y, s, letra, px):
        self.rect(id, x, y, s, s, self.pal['blanco'], self.pal['tinta'], 4, 6, rol='letra', obst=True)
        self.texto(id + '-t', letra, x, y + (s - px * INTER) / 2.0, s, 'T1', self.pal['tinta'], self.pal['blanco'],
                   rol='letra', ancla='middle', caja=(x, y, x + s, y + s), propio=id, px=px)

    def triangulo(self, id, cx, y, w, h, color, fig):
        dd = 'M%s %s L%s %s L%s %s Z' % tuple(map(f1, (cx - w / 2.0, y, cx + w / 2.0, y, cx, y + h)))
        self.path(id, dd, color, rol='flecha', caja=(cx - w / 2.0, y, cx + w / 2.0, y + h), obst=True, fig=fig)

    def rayado(self, id, x, y, w, h, rol):
        self.rect(id, x, y, w, h, 'url(#rayado)', rol=rol, fig='rayado')

    def medida_sello(self, sello):
        if sello['forma'] == 'disco':
            return 210
        # rombo: el lado que contiene los renglones (texto T5 en negrita, centrado)
        diag = 330
        while True:
            if self._rombo_entra(sello['t'], diag):
                return diag
            diag += 10

    def _rombo_renglones(self, t, diag):
        npx = self.d['niveles']['T5'][0]
        cs = corridas(t, 'cond', npx, False)
        mejor = None
        for w in range(int(diag * 0.9), 60, -10):
            rs = envolver(cs, w)
            if any(r[2] for r in rs):
                break
            mejor = rs
            if len(rs) >= 3:
                break
            alto = len(rs) * npx * INTER
            if all(r[1] / 2.0 + alto / 2.0 + 14 <= diag / 2.0 for r in rs):
                return rs
        return mejor

    def _rombo_entra(self, t, diag):
        npx = self.d['niveles']['T5'][0]
        rs = self._rombo_renglones(t, diag)
        if not rs:
            return False
        alto = len(rs) * npx * INTER
        for k, r in enumerate(rs):
            top = -alto / 2.0 + k * npx * INTER
            for yy in (top + 0.15 * npx, top + npx * 1.2):
                if r[1] / 2.0 + abs(yy) + 14 > diag / 2.0:
                    return False
        return True

    def sello(self, id, cx, cy, sello):
        npx = self.d['niveles']['T5'][0]
        if sello['forma'] == 'disco':
            r = 105
            self.formas.append(dict(tipo='circle', id=id, cx=cx, cy=cy, r=r - 11, fill=self.pal['blanco'],
                                    stroke=self.pal['orla'], sw=22, rol='disco'))
            self.trazos.append(dict(id=id, rol='disco', x0=cx - r, y0=cy - r, x1=cx + r, y1=cy + r))
            self.figuras.add('disco')
            self.texto(id + '-t', '**%s**' % sello['t'], cx - r, cy - 46 * 0.64, 2 * r, 'T5', self.pal['tinta'],
                       self.pal['blanco'], rol='codigo_base', ancla='middle', caja=(cx - r + 22, cy - r + 22, cx + r - 22, cy + r - 22),
                       propio=id)
            return
        diag = self.medida_sello(sello)
        h = diag / 2.0
        dd = 'M%s %s L%s %s L%s %s L%s %s Z' % tuple(map(f1, (cx, cy - h, cx + h, cy, cx, cy + h, cx - h, cy)))
        self.path(id, dd, self.pal['rombo'], self.pal['tinta'], 8, rol='rombo', caja=(cx - h, cy - h, cx + h, cy + h),
                  obst=True, fig='rombo')
        rs = self._rombo_renglones(sello['t'], diag)
        w = max(r[1] for r in rs) + 2
        alto = len(rs) * npx * INTER
        self.texto(id + '-t', sello['t'], cx - w / 2.0, cy - alto / 2.0, w, 'T5', self.pal['tinta'],
                   self.pal['rombo'], rol='rombo_t', ancla='middle', caja=('rombo', cx, cy, diag), propio=id)

    # -- el poste -----------------------------------------------------------------
    def poste(self, c, x, y, w, dibujar=True, solo_cabeza=False):
        """Dibuja el poste del caso c con su esquina en (x, y) y ancho w. Devuelve el alto."""
        L = self if dibujar else Lamina(self.d)
        P = L.pal
        pre = 'p%02d' % c['n']
        pad = 18
        partes = {}
        # el código va al mayor cuerpo (64 a 60) en que ningún renglón se parte
        pxc = 64
        anchos_cod = [ancho(e['t'], 'mono', False, 1) for e in c.get('config', []) if e['modo'] == 'codigo'] or [0]
        while pxc > self.d['codigo_min'] and max(anchos_cod) * pxc > w - 2 * pad - 40:
            pxc -= 2
        # cabeza
        dtxt = '→ ' + c['duenio']
        dw = L.medir('**%s**' % dtxt, 9999, 'T3', negrita=True)[1] + 36
        dh = 76
        xd = x + w - pad - dw
        tx = x + 176
        tw = xd - 24 - tx
        hc = L.medir(c['caso'], tw, 'T2', inter=1.15)[0]
        hv = L.medir(c['vial'], tw, 'T3', inter=1.15)[0]
        hver = 46 * INTER if c.get('ver') else 0
        hhoja = 46 * INTER if c.get('hoja') else 0  # v1.5: la remisión a la hoja compañera, bajo el dueño
        cab = max(146, 10 + hc + hv + 6, 18 + dh + 6 + hver + hhoja + 4)
        tarjeta = L.rect(pre, x, y, w, 10, P['tarjeta'], P['borde'], 3, 14, rol='poste', fig='poste')
        L.escudo(pre + '-esc', x + 20, y + 13, 130, 120, c['n'], 76)
        yy = y + 10
        yy += L.texto(pre + '-caso', c['caso'], tx, yy, tw, 'T2', P['tinta'], P['tarjeta'], rol='caso', inter=1.15)
        L.texto(pre + '-vial', c['vial'], tx, yy, tw, 'T3', P['tinta'], P['tarjeta'], rol='vial', inter=1.15)
        L.rect(pre + '-due', xd, y + 18, dw, dh, P['tarjeta'], P['tinta'], 4, 10, rol='duenio', obst=True, fig='duenio')
        L.texto(pre + '-due-t', '**%s**' % dtxt, xd, y + 18 + (dh - 52 * INTER) / 2.0, dw, 'T3', P['tinta'], P['tarjeta'],
                rol='duenio', ancla='middle', caja=(xd, y + 18, xd + dw, y + 18 + dh), propio=pre + '-due', negrita=True)
        if c.get('ver'):
            vw = L.medir(c['ver'], 9999, 'T5')[1] + 2
            L.texto(pre + '-ver', c['ver'], x + w - pad - vw, y + 18 + dh + 6, vw, 'T5', P['tinta'], P['tarjeta'],
                    rol='ver')
        if c.get('hoja'):
            hw = L.medir('**%s**' % c['hoja'], 9999, 'T5', negrita=True)[1] + 2
            L.texto(pre + '-hoja', '**%s**' % c['hoja'], x + w - pad - hw, y + 18 + dh + 6 + hver, hw, 'T5', P['tinta'],
                    P['tarjeta'], rol='hoja', negrita=True)
        partes['cabeza'] = (y, y + cab)
        if solo_cabeza:  # v1.3 (H4): la forma mínima de §3.3.4, sólo la cabeza; el detalle, en el dueño
            tarjeta['h'] = cab
            if dibujar:
                self.obra_postes[c['n']] = dict(caja=(x, y, x + w, y + cab), partes=partes)
            return cab
        yy = y + cab
        # placa gris: la configuración
        px0, pw = x + pad, w - 2 * pad
        yp = yy
        yy += 14
        anterior = None
        for k, e in enumerate(c['config']):
            union = e['union'] if k else ''
            cola = union.strip()
            if cola and anterior is not None and c['config'][k - 1]['modo'] != 'codigo':  # v1.1 (H5)
                # la puntuación de la unión cierra el renglón anterior
                L.textos[anterior]['md'] += cola
                r = L.textos[anterior]['renglones'][-1]
                r['corridas'].append((cola, 'cond', False, 52))
                r['ancho'] += ancho(cola, 'cond', False, 52)
            if e['modo'] == 'codigo':
                yy += L.texto('%s-cfg%d' % (pre, k), '`%s`' % e['t'], px0 + 20, yy, pw - 40, 'T2c', P['tinta'], P['codigo'],
                              rol='codigo', caja=(px0, yp, px0 + pw, None), px=pxc)
            else:
                yy += L.texto('%s-cfg%d' % (pre, k), e['t'], px0 + 20, yy, pw - 40, 'T3', P['tinta'], P['codigo'],
                              rol='config_texto', px_mono=e.get('px_mono'), caja=(px0, yp, px0 + pw, None))
            anterior = len(L.textos) - 1
        yy += 14
        placa = L.rect(pre + '-placa', px0, yp, pw, yy - yp, P['codigo'], P['borde'], 2, 8, rol='placa', fig='placa')
        # la placa se dibuja detrás de su texto
        L.formas.remove(placa)
        L.formas.insert(L.formas.index(tarjeta) + 1, placa)
        for t in L.textos:
            if t['caja'] and t['caja'][1] == yp and t['caja'][3] is None:
                t['caja'] = (px0, yp, px0 + pw, yy)
        partes['placa'] = (yp, yy)
        yy += 14
        if not c.get('no_es_mapeo'):
            # calzada y corte del terreno
            L.rect(pre + '-calz', x + 3, yy, w - 6, 36, P['asfalto'], rol='calzada', obst=True, fig='calzada')
            partes['calzada'] = (yy, yy + 36)
            yy += 36
            yc = yy
            sello = c.get('sello')
            sd = L.medida_sello(sello) if sello else 0
            tw2 = w - 2 * pad - (sd + 30 if sello else 0)
            ht = L.medir(c['base'], tw2, 'Tb', px_mono=46)[0]
            hcorte = max(ht + 36, sd + 28)
            L.rect(pre + '-corte', x + 3, yc, w - 6, hcorte, P['corte'], rol='corte', fig='corte')
            L.texto(pre + '-base', c['base'], x + pad, yc + 18, tw2, 'Tb', P['tinta'], P['corte'], rol='base', px_mono=46,
                    caja=(x + 3, yc, x + w - 3 - (sd + 30 if sello else 0), yc + hcorte))
            if sello:
                L.sello(pre + '-sello', x + w - pad - sd / 2.0, yc + hcorte / 2.0, sello)
            partes['corte'] = (yc, yc + hcorte)
            yy = yc + hcorte + 14
        else:
            yb = yy
            yy += L.texto(pre + '-base', c['base'], x + pad, yy, w - 2 * pad, 'Tb', P['tinta'], P['tarjeta'], rol='base',
                          px_mono=46, caja=(x, yb, x + w, None))
            L.textos[-1]['caja'] = (x, yb, x + w, yy)
            partes['sin_base'] = (yb, yy)
            yy += 14
        if c.get('alternativa'):
            # v1.1 (H9): en el anexo va en «Qué queda en la base»; placa propia bajo el corte
            ya = yy
            amd = c['alternativa'].replace('Alternativa:', '**Alternativa:**', 1)
            # con la forma y el cuerpo de la placa de `CASCADE` de la fila 1 (apartamiento A17)
            ha = L.medir(amd, w - 2 * pad - 56, 'T5', px_mono=46)[0]
            L.rect(pre + '-altp', x + pad, ya, w - 2 * pad, ha + 20, P['tarjeta'], P['borde'], 2, 4, rol='nota',
                   fig='nota')
            L.rect(pre + '-altp-b', x + pad, ya, 18, ha + 20, P['rayado'], rol='barra_nota')
            L.texto(pre + '-alt', amd, x + pad + 40, ya + 10, w - 2 * pad - 56, 'T5', P['tinta'], P['tarjeta'],
                    rol='alternativa', px_mono=46, caja=(x + pad + 18, ya, x + w - pad, ya + ha + 20))
            yy = ya + ha + 20 + 14
        # notas
        for k, nt in enumerate(c.get('notas', [])):
            yn = yy
            md = ('**%s** · ' % nt['etiqueta'] if nt['etiqueta'] else '') + nt['t']
            hn = L.medir(md, w - 2 * pad - 56, 'T5', px_mono=46)[0]
            L.rect('%s-nota%d' % (pre, k), x + pad, yn, w - 2 * pad, hn + 20, P['tarjeta'], P['borde'], 2, 4, rol='nota',
                   fig='nota')
            if nt.get('barra') == 'rayada':
                L.rayado('%s-nota%d-b' % (pre, k), x + pad, yn, 18, hn + 20, 'barra_nota')
            else:
                L.rect('%s-nota%d-b' % (pre, k), x + pad, yn, 18, hn + 20, P['rayado'], rol='barra_nota')
            L.texto('%s-nota%d-t' % (pre, k), md, x + pad + 40, yn + 10, w - 2 * pad - 56, 'T5', P['tinta'], P['tarjeta'],
                    rol='nota', px_mono=46, caja=(x + pad + 18, yn, x + w - pad, yn + hn + 20))
            partes.setdefault('notas', []).append((yn, yn + hn + 20))
            yy = yn + hn + 20 + 10
        yy += 6
        tarjeta['h'] = yy - y
        if dibujar:
            self.postes[c['n']] = dict(caja=(x, y, x + w, yy), partes=partes, carril=None)
        return yy - y

    # -- la lámina entera ---------------------------------------------------------
    def maquetar(self):
        d, P, Z = self.d, self.pal, self.d['zonas']
        W, H = d['lienzo']['ancho'], d['lienzo']['alto']
        self.rect('fondo', 0, 0, W, H, d['lienzo']['fondo'], rol='fondo')
        casos = {c['n']: c for c in d['casos']}
        obra = d.get('obra', {})
        enobra = {c['n']: c for c in obra.get('casos', [])}
        # A1: título
        x0, x1, y0, y1 = Z['A1']
        y = y0
        y += self.texto('supra', d['cabecera']['supra'], x0, y, x1 - x0, 'T5', P['rayado'], d['lienzo']['fondo'], rol='supra')
        y += self.texto('titulo', d['titulo'], x0, y - 8, x1 - x0, 'T0', P['tinta'], d['lienzo']['fondo'], rol='titulo') - 26
        y += self.texto('m1', d['cabecera']['m1'], x0, y, x1 - x0, 'T3', P['tinta'], d['lienzo']['fondo'], rol='m1')
        y += 2
        y += self.texto('m3', d['cabecera']['m3'], x0, y, x1 - x0, 'T5', P['tinta'], d['lienzo']['fondo'], rol='m3')
        self.zonas_usadas['A1'] = (x0, y0, x1, y)
        # A2: tablero
        x0, x1, y0, y1 = Z['A2']
        tb = d['tablero']
        self.texto('tab-tit', tb['titulo'], x0, y0 + 4, x1 - x0, 'T3', P['tinta'], d['lienzo']['fondo'], rol='tablero_titulo')
        cw, ch = tb['celda']
        gy = y0 + 70
        letra_de = {}
        for le, ns in d['carriles'].items():
            for n in (sum(ns, []) if ns and isinstance(ns[0], list) else ns):
                letra_de[n] = le
        for n in enobra:  # v1.3 (H1): las filas en obra llevan la letra de su panel
            letra_de[n] = obra['panel']['letra']
        for k in range(tb['columnas'] * tb['filas']):
            fila, col = divmod(k, tb['columnas'])
            cx, cy = x0 + col * (cw + 0.0), gy + fila * (ch + 6)
            n = k + 1
            if n not in casos and n not in enobra:
                self.rect('celda%02d' % n, cx + 4, cy, cw - 8, ch, 'none', P['borde'], 3, 8, rol='celda_libre',
                          dash='18 12', fig='celda_libre')
                continue
            c = casos.get(n) or enobra[n]
            self.rect('celda%02d' % n, cx + 4, cy, cw - 8, ch, P['tarjeta'], P['borde'], 2, 8, rol='celda', fig='celda')
            self.escudo('celda%02d-esc' % n, cx + 16, cy + 18, 70, 94, n, 46)
            le = letra_de.get(n, 'banquina')
            tx, tw = cx + 96, cw - 8 - 96 - 8
            # v1.1 (H1, H3): las filas del panel blanco llevan su marca, no la letra del carril donde cuelgan;
            # la que no es un mapeo lleva sólo el rayado de su marco
            blanco = n in d['portico']['blanco']['filas']
            marca = 'rayado' if le == 'banquina' else (d['portico']['blanco']['t1'] if blanco else le)
            # v1.4: las filas en obra remiten a la hoja compañera que lleva sus postes completos
            remite = obra.get('remite') if n in enobra else None
            if remite:
                marca = '%s %s' % (le, remite['t'])
            mw = 110 if le == 'banquina' else (ancho(marca, 'cond', True, 46) + 40 if blanco or remite else 64)
            ty = cy + 6 + 46 * INTER + 3
            if self.medir('**%s**' % c['vial'], tw, 'T5')[0] <= 46 * INTER:
                h1 = self.texto('celda%02d-v' % n, '**%s**' % c['vial'], tx, cy + 6, tw, 'T5', P['tinta'], P['tarjeta'],
                                rol='celda_vial', caja=(cx + 4, cy, cx + cw - 4, cy + ch))
                # segundo renglón: el caso y la letra del carril
                self.texto('celda%02d-c' % n, c['caso'], tx, cy + 6 + h1, tw - mw - 10, 'T5', P['tinta'], P['tarjeta'],
                           rol='celda_caso', caja=(cx + 4, cy, cx + cw - 4, cy + ch))
            else:
                # el ejemplo vial sigue en el segundo renglón, y el caso detrás
                pal = c['vial'].split(' ')
                k = len(pal)
                while k > 1 and ancho(' '.join(pal[:k]), 'cond', True, 46) > tw:
                    k -= 1
                l2 = '**%s** · %s' % (' '.join(pal[k:]), c['caso'])
                if self.medir(l2, 9999, 'T5')[1] > tw - mw - 10:
                    # v1.3 (H1): si el resto no entra con el caso, el ejemplo se corta con «[…]» (entero en su
                    # cabeza) y el caso va solo en el segundo renglón
                    while k > 1 and ancho(' '.join(pal[:k]) + ' […]', 'cond', True, 46) > tw:
                        k -= 1
                    pal, k, l2 = pal[:k] + ['[…]'], k + 1, c['caso']
                self.texto('celda%02d-v' % n, '**%s**' % ' '.join(pal[:k]), tx, cy + 6, tw, 'T5', P['tinta'],
                           P['tarjeta'], rol='celda_vial', caja=(cx + 4, cy, cx + cw - 4, cy + ch))
                self.texto('celda%02d-c' % n, l2, tx, cy + 6 + 46 * INTER,
                           tw - mw - 10, 'T5', P['tinta'], P['tarjeta'], rol='celda_caso',
                           caja=(cx + 4, cy, cx + cw - 4, cy + ch))
            if le == 'banquina':
                self.rect('celda%02d-l' % n, cx + cw - 4 - 14 - mw, ty, mw, 54, 'url(#rayado)', rol='letra_banq', obst=True)
            elif blanco or remite:
                self.rect('celda%02d-l' % n, cx + cw - 4 - 14 - mw, ty, mw, 54, P['blanco'], P['tinta'], 4, 6, rol='letra',
                          obst=True)
                self.texto('celda%02d-lt' % n, '**%s**' % marca, cx + cw - 4 - 14 - mw, ty + 27 + 0.28 * 46 - 46, mw, 'T5',
                           P['tinta'], P['blanco'], rol='letra', ancla='middle',
                           caja=(cx + cw - 18 - mw, ty, cx + cw - 18, ty + 54), propio='celda%02d-l' % n)
            else:
                self.letra('celda%02d-l' % n, cx + cw - 4 - 14 - 54, ty, 54, le, 46)
            self.celdas[n] = dict(caja=(cx + 4, cy, cx + cw - 4, cy + ch), letra=le, marca=marca,
                                  remite=remite['id'] if remite else None)
        self.zonas_usadas['A2'] = (x0, y0, x1, gy + 3 * ch + 12)
        # P: pórtico
        x0, x1, y0, y1 = Z['P']
        av = d['portico']['alto_viga']
        self.rect('viga', x0, y0, x1 - x0, av, P['rayado'], rol='viga', fig='viga')
        self.texto('viga-t', d['portico']['viga'], x0 + 30, y0 + av / 2.0 + 0.28 * 52 - 52, x1 - x0 - 60, 'T3',
                   P['blanco'], P['rayado'], rol='viga', caja=(x0, y0, x1, y0 + av))
        py0 = y0 + av
        hp = 0
        for pn in d['portico']['paneles']:
            zx0, zx1 = Z[pn['letra']][0], Z[pn['letra']][1]
            hp = max(hp, 16 + self.medir(pn['necesidad'], zx1 - zx0 - 184, 'T1', inter=1.15)[0] + 4
                     + self.medir(pn['filas_txt'], zx1 - zx0 - 184, 'T3')[0] + 14, 166)
        y1 = py0 + hp
        self.portico_fin = y1
        for pn in d['portico']['paneles']:
            le = pn['letra']
            zx0, zx1 = Z[le][0], Z[le][1]
            py0 = y0 + av
            self.rect('panel' + le, zx0, py0, zx1 - zx0, y1 - py0, P['panel'], rol='panel', fig='panel')
            self.paneles[le] = (zx0, py0, zx1, y1)
            self.letra('panel%s-l' % le, zx0 + 24, py0 + 24, 110, le, 76)
            tx, tw = zx0 + 160, zx1 - zx0 - 184
            yy = py0 + 16
            yy += self.texto('panel%s-n' % le, pn['necesidad'], tx, yy, tw, 'T1', P['blanco'], P['panel'], rol='necesidad',
                             caja=(zx0, py0, zx1, y1), inter=1.15)
            self.texto('panel%s-f' % le, pn['filas_txt'], tx, yy + 4, tw, 'T3', P['blanco'], P['panel'], rol='filas',
                       caja=(zx0, py0, zx1, y1))
            self.triangulo('panel%s-v' % le, (zx0 + zx1) / 2.0, y1, 90, 30, P['panel'], 'panel')
        # carriles
        pas = d['pasillo']

        def tramo(le, ns, ytop, zx0, zx1):
            yy = ytop + 16
            for n in ns:
                h = self.poste(casos[n], zx0 + 16, yy, zx1 - zx0 - 32)
                self.postes[n]['carril'] = le
                yy += h + pas
            yfin = yy - pas + 16
            self.rect('carril%s-%d' % (le, ytop), zx0, ytop, zx1 - zx0, yfin + 16 - ytop, P['carril'], rol='carril',
                      fig='carril')
            # el fondo del carril va detrás de sus postes
            f = self.formas.pop()
            primero = min(i for i, q in enumerate(self.formas) if q['id'].startswith('p%02d' % ns[0]))
            self.formas.insert(primero, f)
            self.rect('borde%s-%d-i' % (le, ytop), zx0, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
            self.rect('borde%s-%d-d' % (le, ytop), zx1 - 8, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
            self.rect('fin%s-%d' % (le, ytop), zx0, yfin, zx1 - zx0, 16, P['asfalto'], rol='fin_carril', obst=True)
            self.carriles.setdefault(le, []).append((zx0, ytop, zx1, yfin + 16))
            return yfin + 16

        finA = tramo('A', d['carriles']['A'], y1 + 30, Z['A'][0], Z['A'][1])
        finB = tramo('B', d['carriles']['B'], y1 + 30, Z['B'][0], Z['B'][1])
        finC = tramo('C', d['carriles']['C'], y1 + 30, Z['C'][0], Z['C'][1])
        zx0, zx1 = Z['D'][0], Z['D'][1]
        fD1 = tramo('D', d['carriles']['D'][0], y1 + 30, zx0, zx1)
        # panel blanco: las filas que se buscan por el caso
        pb = d['portico']['blanco']
        yb = fD1 + pas
        h2 = self.medir(pb['t2'], zx1 - zx0 - 60, 'T3')[0]
        hb = 64 * INTER + h2 + 24
        self.rect('panelD2', zx0, yb, zx1 - zx0, hb, P['tarjeta'], P['tinta'], 5, 6, rol='panel_blanco', fig='panel_blanco')
        npx2, nfam2, _ = d['niveles']['T2']
        self.rect('panelD2-m', zx0 + 16, yb + 8, ancho(pb['t1'], nfam2, True, npx2) + 28, npx2 * INTER + 4, P['blanco'],
                  P['tinta'], 4, 6, rol='letra', obst=True)  # v1.1 (H1): la misma marca que en el tablero
        self.texto('panelD2-1', '**%s**' % pb['t1'], zx0 + 30, yb + 10, zx1 - zx0 - 60, 'T2', P['tinta'], P['tarjeta'],
                   rol='panel_blanco', caja=(zx0, yb, zx1, yb + hb), propio='panelD2-m')
        self.texto('panelD2-2', pb['t2'], zx0 + 30, yb + 10 + 64 * INTER, zx1 - zx0 - 60, 'T3', P['tinta'], P['tarjeta'],
                   rol='panel_blanco', caja=(zx0, yb, zx1, yb + hb))
        self.paneles['D2'] = (zx0, yb, zx1, yb + hb)
        self.triangulo('panelD2-v', (zx0 + zx1) / 2.0, yb + hb, 90, 30, P['tinta'], 'panel_blanco')
        fD2 = tramo('D', d['carriles']['D'][1], yb + hb + 30, zx0, zx1)
        # banquina: la fila que no es un mapeo, fuera de todo carril
        zx0, zx1 = Z['A'][0], Z['A'][1]
        yq = finA + 80
        hq = self.poste(casos[13], zx0 + 40, yq + 40, zx1 - zx0 - 80, dibujar=False)
        self.rayado('banquina', zx0, yq, zx1 - zx0, hq + 80, 'banquina')
        self.rect('banquina-in', zx0 + 34, yq + 34, zx1 - zx0 - 68, hq + 12, d['lienzo']['fondo'], rol='banquina')
        rq = d['banquina']['rotulo']  # v1.1 (H3)
        wq = ancho(rq, 'cond', True, 46) + 40
        self.rect('banquina-rot', zx0 + 60, yq - 20, wq, 58, d['lienzo']['fondo'], P['rayado'], 3, 4, rol='rotulo_banq',
                  obst=True)
        self.texto('banquina-rot-t', '**%s**' % rq, zx0 + 60, yq - 20 + 29 + 0.28 * 46 - 46, wq, 'T5', P['tinta'],
                   d['lienzo']['fondo'], rol='rotulo_banq', ancla='middle', caja=(zx0 + 60, yq - 20, zx0 + 60 + wq, yq + 38),
                   propio='banquina-rot')
        self.poste(casos[13], zx0 + 40, yq + 40, zx1 - zx0 - 80)
        self.postes[13]['carril'] = 'banquina'
        finQ = yq + hq + 80
        self.zonas_usadas['banquina'] = (zx0, yq, zx1, finQ)
        # R1: el tramo en obra (reserva)
        r1 = (zx0, finQ + pas, zx1, Z['R1'][3])
        self.rect('R1', r1[0], r1[1], r1[2] - r1[0], r1[3] - r1[1], 'none', P['obra'], 6, 0, rol='reserva', dash='30 20',
                  fig='obra')
        self.rect('R1-franja', r1[0] + 3, r1[1] + 3, r1[2] - r1[0] - 6, 40, 'url(#obra)', rol='reserva')
        self.reserva = r1
        if not enobra:
            self.texto('R1-t', d['reserva']['nombre'], r1[0] + 30, r1[1] + 60, 1200, 'T5', P['tinta'], d['lienzo']['fondo'],
                       rol='reserva')
        else:
            # v1.3 (H1, H4): la necesidad nueva entra en la reserva como obra: su panel, su carril y las
            # cabezas de sus filas lado a lado (forma mínima); lo aprobado no se mueve
            pn, le = obra['panel'], obra['panel']['letra']
            zx0, zx1 = r1[0] + 12, r1[2] - 12
            py0 = r1[1] + 3 + 40 + 8
            # panel en su forma mínima (medido: el de T1 en dos renglones, 205 de alto, no entra con las dos
            # cabezas): la letra a 76 y la necesidad en un renglón a 64; los números van en los escudos de abajo
            npx = d['niveles']['T2'][0]
            hp = 14 + npx * INTER + 14
            self.rect('panel' + le, zx0, py0, zx1 - zx0, hp, P['panel'], rol='panel', fig='panel')
            self.paneles[le] = (zx0, py0, zx1, py0 + hp)
            sl = hp - 28
            self.letra('panel%s-l' % le, zx0 + 20, py0 + 14, sl, le, 56)
            self.texto('panel%s-n' % le, '**%s**' % pn['necesidad'], zx0 + 20 + sl + 24, py0 + 14, zx1 - zx0 - sl - 64, 'T2',
                       P['blanco'], P['panel'], rol='necesidad', caja=(zx0, py0, zx1, py0 + hp))
            self.triangulo('panel%s-v' % le, (zx0 + zx1) / 2.0, py0 + hp, 90, 30, P['panel'], 'panel')
            ytop = py0 + hp + 30
            ns = sorted(enobra)
            # v1.5 (P1 de la revisión de la HC-01E): cada cabeza remite a la hoja, no sólo el tablero
            if obra.get('remite'):
                enobra = {n: dict(c, hoja=obra['remite']['t']) for n, c in enobra.items()}
            wp, gap = zx1 - zx0 - 32, 16
            hs = [self.poste(enobra[n], 0, 0, wp, dibujar=False, solo_cabeza=True) for n in ns]
            yfin = ytop + 16 + sum(hs) + gap * (len(ns) - 1) + 16
            self.rect('carril%s-%d' % (le, ytop), zx0, ytop, zx1 - zx0, yfin + 16 - ytop, P['carril'], rol='carril',
                      fig='carril')
            yy = ytop + 16
            for k, n in enumerate(ns):
                yy += self.poste(enobra[n], zx0 + 16, yy, wp, solo_cabeza=True) + gap
            self.rect('borde%s-%d-i' % (le, ytop), zx0, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
            self.rect('borde%s-%d-d' % (le, ytop), zx1 - 8, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
            self.rect('fin%s-%d' % (le, ytop), zx0, yfin, zx1 - zx0, 16, P['asfalto'], rol='fin_carril', obst=True)
            self.carriles.setdefault(le, []).append((zx0, ytop, zx1, yfin + 16))
            self.obra_fin = yfin + 16
        # S-B: fichas
        zx0, zx1 = Z['SB'][0], Z['SB'][1]
        y = ysb = max(finB + pas, Z['SB'][2])  # v1.1: la zona S-B no sube sobre su borde
        fi = d['fichas']
        for k, clave in enumerate(('m2', 'm7')):
            md = fi[clave]
            h = self.medir(md, zx1 - zx0 - 56, 'T5')[0]
            self.rect('ficha-' + clave, zx0, y, zx1 - zx0, h + 32, P['tarjeta'], P['borde'], 2, 8, rol='ficha')
            self.texto('ficha-%s-t' % clave, md, zx0 + 28, y + 16, zx1 - zx0 - 56, 'T5', P['tinta'], P['tarjeta'],
                       rol='ficha', caja=(zx0, y, zx1, y + h + 32))
            y += h + 32 + 24
        # mojón
        mw = zx1 - zx0 - 200
        mx = zx0 + 100
        hm = sum(self.medir(t, mw - 80, 'T5', negrita=(i == 0))[0] for i, t in enumerate(fi['mojon']))
        top = 110
        mh = top + hm + 40
        dd = 'M%s %s L%s %s Q%s %s %s %s L%s %s Q%s %s %s %s Z' % tuple(map(f1, (
            mx, y + mh, mx, y + top * 0.8, mx, y, mx + mw / 2.0, y, mx + mw, y + top * 0.8,
            mx + mw, y, mx + mw, y + mh)))
        dd = 'M%s %s L%s %s C%s %s %s %s %s %s C%s %s %s %s %s %s L%s %s Z' % tuple(map(f1, (
            mx, y + mh, mx, y + top, mx, y + 10, mx + mw * 0.2, y, mx + mw / 2.0, y,
            mx + mw * 0.8, y, mx + mw, y + 10, mx + mw, y + top, mx + mw, y + mh)))
        self.path('mojon', dd, P['tarjeta'], P['tinta'], 5, rol='mojon', caja=(mx, y, mx + mw, y + mh), fig='mojon')
        self.rect('mojon-banda', mx + 2.5, y + top - 70, mw - 5, 44, P['orla'], rol='mojon_banda', obst=True)
        yy = y + top
        for i, t in enumerate(fi['mojon']):
            yy += self.texto('mojon-%d' % i, ('**%s**' % t) if i == 0 else t, mx + 40, yy, mw - 80, 'T5', P['tinta'],
                             P['tarjeta'], rol='mojon', ancla='middle', caja=(mx, y, mx + mw, y + mh))
        self.zonas_usadas['SB'] = (zx0, ysb, zx1, y + mh)
        # S: cómo leer este póster
        zx0, zx1 = Z['S'][0], Z['S'][1]
        y0 = max(finC, fD2) + pas
        lg = d['leyenda']
        y = ytit = y0
        y += self.texto('ley-tit', '**%s**' % lg['titulo'], zx0, y, zx1 - zx0, 'T3', P['tinta'], d['lienzo']['fondo'],
                        rol='leyenda_titulo') + 8
        ncol = lg.get('columnas', 2)
        sep = 50
        colw = (zx1 - zx0 - sep * (ncol - 1)) / float(ncol)
        mues = lg.get('muestra', 130)
        gap = lg.get('separacion', 10)
        items = [(tipo, t) for tipo, t in lg['items']] + [('m5', lg['m5'])]
        alturas = [self.medir(t, colw - (0 if tipo in ('m5', 'texto') else mues), 'T5')[0] for tipo, t in items]
        alturas = [max(a, 56) for a in alturas]
        # cada columna empieza bajo el carril que tiene encima; el reparto, en orden, busca el pie más alto posible
        inicios = []
        for ci in range(ncol):
            cx = zx0 + ci * (colw + sep)
            fines = [r[3] for le in ('C', 'D') for r in self.carriles[le][-1:] if r[0] < cx + colw and r[2] > cx]
            inicios.append(max(fines) + pas if fines else y)
        # v1.2: un solo título, encima de la leyenda entera; ninguna columna empieza sobre él ni a su altura
        inicios = [max(i, y) for i in inicios]
        inicios[0] = y

        def repartir(pie):
            cols, i = [], 0
            for ci in range(ncol):
                yy, col = inicios[ci], []
                while i < len(items) and yy + alturas[i] <= pie:
                    col.append(i)
                    yy += alturas[i] + gap
                    i += 1
                cols.append(col)
            return cols if i == len(items) else None
        pie = max(inicios)
        while repartir(pie) is None:
            pie += 4
        cols = repartir(pie)
        yfin = y
        for ci, col in enumerate(cols):
            cx = zx0 + ci * (colw + sep)
            yy = inicios[ci]
            for i in col:
                tipo, t = items[i]
                if tipo in ('m5', 'texto'):
                    self.texto('m5' if tipo == 'm5' else 'ley-texto-%d' % i, t, cx, yy, colw, 'T5', P['tinta'],
                               d['lienzo']['fondo'], rol='m5' if tipo == 'm5' else 'leyenda')
                else:
                    self.muestra(tipo, cx, yy + 2, mues - 20, min(alturas[i], 56))
                    self.texto('ley-%s-%d' % (tipo, i), t, cx + mues, yy, colw - mues, 'T5', P['tinta'],
                               d['lienzo']['fondo'], rol='leyenda')
                yy += alturas[i] + gap
            yfin = max(yfin, yy - gap)
        y = yfin
        self.zonas_usadas['S'] = (zx0, y0, zx1, y)
        # pie
        x0, x1, y0, y1 = Z['pie']
        self.rect('pie-l', x0, y0, x1 - x0, 3, P['borde'], rol='pie_linea', obst=True)
        self.texto('rotulo', '  ·  '.join(d['rotulo']), x0, y0 + 20, x1 - x0, 'T5', P['tinta'], d['lienzo']['fondo'],
                   rol='rotulo')
        return self

    def muestra(self, tipo, x, y, w, h):
        """Muestra de la leyenda para cada figura."""
        P = self.pal
        self.leyenda.add(tipo)
        i = 'm-%s-%d' % (tipo, int(y))
        if tipo == 'panel':
            self.rect(i, x, y, w, h, P['panel'], rol='muestra')
            self.leyenda.update(['carril'])
        elif tipo == 'panel_blanco':
            self.rect(i, x, y, w, h - 16, P['tarjeta'], P['tinta'], 5, 6, rol='muestra')
            self.path(i + 'v', 'M%s %s L%s %s L%s %s Z' % tuple(map(f1, (x + w / 2 - 22, y + h - 16, x + w / 2 + 22,
                      y + h - 16, x + w / 2, y + h))), P['tinta'], rol='muestra')  # v1.1 (H6): con su punta
        elif tipo == 'escudo':
            self.path(i, 'M%s %s L%s %s L%s %s Q%s %s %s %s Q%s %s %s %s Z' % tuple(map(f1, (
                x + w / 2 - 25, y, x + w / 2 + 25, y, x + w / 2 + 25, y + 0.55 * h, x + w / 2 + 25, y + 0.88 * h,
                x + w / 2, y + h, x + w / 2 - 25, y + 0.88 * h, x + w / 2 - 25, y + 0.55 * h))), P['tinta'], rol='muestra')
            self.leyenda.update(['poste', 'celda', 'celda_libre'])
        elif tipo == 'placa':
            self.rect(i, x, y, w, h, P['codigo'], P['borde'], 2, 6, rol='muestra')
        elif tipo == 'corte':
            self.rect(i, x, y, w, 14, P['asfalto'], rol='muestra')
            self.rect(i + 'b', x, y + 14, w, h - 14, P['corte'], rol='muestra')
            self.leyenda.add('calzada')
        elif tipo == 'duenio':
            self.rect(i, x, y + 4, w, h - 8, P['tarjeta'], P['tinta'], 4, 8, rol='muestra')
            cy, x1, x2 = y + h / 2.0, x + 18, x + w - 18  # v1.1 (H6): la flecha «→» del dueño
            self.path(i + 'f', 'M%s %s L%s %s L%s %s L%s %s L%s %s L%s %s L%s %s Z' % tuple(map(f1, (
                x1, cy - 4, x2 - 18, cy - 4, x2 - 18, cy - 12, x2, cy, x2 - 18, cy + 12, x2 - 18, cy + 4, x1, cy + 4))),
                P['tinta'], rol='muestra')
        elif tipo == 'disco':
            r = h / 2.0
            self.formas.append(dict(tipo='circle', id=i, cx=x + w / 2.0, cy=y + r, r=r - 5, fill=P['blanco'],
                                    stroke=P['orla'], sw=10, rol='muestra'))
        elif tipo == 'rombo':
            r = h / 2.0
            cx, cy = x + w / 2.0, y + r
            self.path(i, 'M%s %s L%s %s L%s %s L%s %s Z' % tuple(map(f1, (cx, cy - r, cx + r, cy, cx, cy + r, cx - r, cy))),
                      P['rombo'], P['tinta'], 4, rol='muestra')
        elif tipo == 'nota':
            self.rect(i, x, y, w, h, P['tarjeta'], P['borde'], 2, 4, rol='muestra')
            self.rect(i + 'b', x, y, 14, h, P['rayado'], rol='muestra')
            self.leyenda.add('barra_nota')
        elif tipo == 'rayado':
            self.rect(i, x, y, w, h, 'url(#rayado)', rol='muestra')
        elif tipo == 'mojon':
            self.path(i, 'M%s %s L%s %s C%s %s %s %s %s %s C%s %s %s %s %s %s L%s %s Z' % tuple(map(f1, (
                x + w / 2 - 30, y + h, x + w / 2 - 30, y + 16, x + w / 2 - 30, y, x + w / 2 - 10, y, x + w / 2, y,
                x + w / 2 + 10, y, x + w / 2 + 30, y, x + w / 2 + 30, y + 16, x + w / 2 + 30, y + h))),
                P['tarjeta'], P['tinta'], 3, rol='muestra')
            self.rect(i + 'r', x + w / 2 - 28, y + 12, 56, 12, P['orla'], rol='muestra')  # v1.1 (H6): la franja roja
        elif tipo == 'obra':
            self.rect(i, x, y, w, h, 'url(#obra)', P['obra'], 4, 0, rol='muestra', dash='14 8')
            self.leyenda.add('celda_libre')
        elif tipo == 'texto':
            pass


def f1(v):
    s = ('%.1f' % v).rstrip('0').rstrip('.')
    return s if s != '-0' else '0'


def cargar(ruta=DEF):
    return json.load(open(ruta, encoding='utf-8'))


def maquetar(ruta=DEF, d=None):
    FUERA.clear()
    return Lamina(d if d is not None else cargar(ruta)).maquetar()


def svg(lam):
    d, P = lam.d, lam.pal
    W, H = d['lienzo']['ancho'], d['lienzo']['alto']
    o = ['<?xml version="1.0" encoding="UTF-8"?>',
         '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H),
         '<title>%s</title>' % escape('%s · %s · versión %s' % (d['id'], d['titulo'], d['version'])),
         '<defs>',
         '<pattern id="rayado" width="36" height="36" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
         '<rect width="36" height="36" fill="%s"/><rect width="14" height="36" fill="%s"/></pattern>' % (P['tarjeta'], P['rayado']),
         '<pattern id="obra" width="60" height="60" patternUnits="userSpaceOnUse" patternTransform="rotate(-45)">'
         '<rect width="60" height="60" fill="%s"/><rect width="30" height="60" fill="%s"/></pattern>' % (P['tarjeta'], P['obra']),
         '</defs>']
    for f in lam.formas:
        extra = ''
        if f.get('stroke'):
            extra += ' stroke="%s" stroke-width="%s"' % (f['stroke'], f1(f['sw']))
        if f.get('dash'):
            extra += ' stroke-dasharray="%s"' % f['dash']
        if f['tipo'] == 'rect':
            o.append('<rect id="%s" x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"%s/>' % (
                f['id'], f1(f['x']), f1(f['y']), f1(f['w']), f1(f['h']), f1(f['rx']), f['fill'], extra))
        elif f['tipo'] == 'path':
            o.append('<path id="%s" d="%s" fill="%s"%s/>' % (f['id'], f['d'], f['fill'], extra))
        elif f['tipo'] == 'circle':
            o.append('<circle id="%s" cx="%s" cy="%s" r="%s" fill="%s"%s/>' % (
                f['id'], f1(f['cx']), f1(f['cy']), f1(f['r']), f['fill'], extra))
    for t in lam.textos:
        for k, r in enumerate(t['renglones']):
            spans = []
            for (s, fam, neg, px) in r['corridas']:
                spans.append('<tspan font-family="%s" font-size="%s"%s>%s</tspan>' % (
                    FAMILIA[fam], f1(px), ' font-weight="bold"' if neg else '', escape(s)))
            o.append('<text id="%s-%d" x="%s" y="%s" fill="%s" xml:space="preserve">%s</text>' % (
                t['id'], k, f1(r['x']), f1(r['base']), t['color'], ''.join(spans)))
    o.append('</svg>')
    return '\n'.join(o) + '\n'


def main(args):
    ruta_def, ruta_svg = DEF, SVG
    if '--def' in args:
        ruta_def = args[args.index('--def') + 1]
    if '--svg' in args:
        ruta_svg = args[args.index('--svg') + 1]
    lam = maquetar(ruta_def)
    open(ruta_svg, 'w', encoding='utf-8').write(svg(lam))
    print('escrito %s (%d formas, %d textos)' % (os.path.basename(ruta_svg), len(lam.formas), len(lam.textos)))
    if FUERA:
        print('aviso: caracteres sin ancho medido: %s' % ''.join(sorted(FUERA)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
