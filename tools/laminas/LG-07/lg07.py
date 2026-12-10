#!/usr/bin/env python3
"""LG-07 2.0 · compositor de la pizarra de la guía 7.

Lee ../LG-07.def.json y escribe ../LG-07.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Método de LC-00: definición en JSON, compositor
que escribe el SVG, render con Inkscape y verificador. La tabla de anchos de
DejaVu y la medida de texto se copian de LC-00/Generadores/lc00.py; la
maquetación es propia de la pizarra (molde: el mapa-simple), un descenso
vertical por pasos con tres columnas: paso y temas, artefacto, caso y notas.

Uso:  python3 Generadores/lg07.py            (desde la carpeta de LG-07)

El verificador (verificar_lg07.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
"""
import json
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '07-Aplicaciones-Moviles-UICascaron')
DEF = os.path.join(RAIZ, 'LG-07.def.json')
SVG = os.path.join(RAIZ, 'LG-07.svg')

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


def fuente(fam, peso):
    return fam + ('-b' if peso == 'b' else '')


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fuente(fam, peso)]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


# ---------------------------------------------------------------------------
# Medida y partición de renglones
# ---------------------------------------------------------------------------
def envolver(texto, fam, peso, px, ancho):
    """Parte el texto en renglones que entran en `ancho` (palabra por palabra)."""
    renglones = []
    for parrafo in texto.split('\n'):
        actual = ''
        for palabra in parrafo.split(' '):
            prueba = palabra if not actual else actual + ' ' + palabra
            if actual and ancho_texto(prueba, fam, peso, px) > ancho:
                renglones.append(actual)
                actual = palabra
            else:
                actual = prueba
        renglones.append(actual)
    return renglones


def f(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


# ---------------------------------------------------------------------------
# El lienzo: dibuja y registra (el verificador lee el registro)
# ---------------------------------------------------------------------------
class Pizarra:
    def __init__(self, d):
        self.d = d
        self.t = d['tipografia']
        self.p = d['paleta']
        self.il = self.t['interlinea']
        self.svg = []
        self.cajas = []        # hojas: {id, rect, renglones:[{t, x, w, px, rol}], borde}
        self.conexiones = []   # {de, a, tipo}
        self.ids = set()

    # -- registro ---------------------------------------------------------
    def registrar(self, cid, rect, renglones, limite=None, tipo='texto'):
        if cid in self.ids:
            raise ValueError('id repetido: ' + cid)
        self.ids.add(cid)
        self.cajas.append({'id': cid, 'rect': rect, 'renglones': renglones,
                           'limite': limite or rect, 'tipo': tipo})

    def conectar(self, de, a, tipo='flecha'):
        self.conexiones.append({'de': de, 'a': a, 'tipo': tipo})

    # -- primitivas SVG ---------------------------------------------------
    def rect(self, x0, y0, x1, y1, relleno, borde=None, grosor=1.2, radio=4, punteado=False):
        extra = ' stroke-dasharray="8 6"' if punteado else ''
        b = ('stroke="%s" stroke-width="%s"' % (borde, f(grosor))) if borde else 'stroke="none"'
        self.svg.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s" %s%s/>'
                        % (f(x0), f(y0), f(x1 - x0), f(y1 - y0), f(radio), relleno, b, extra))

    def linea(self, pts, color=None, grosor=1.6, flecha=False, punteado=False):
        color = color or self.p['linea']
        d = 'M' + ' L'.join('%s %s' % (f(x), f(y)) for x, y in pts)
        extra = ' marker-end="url(#fl)"' if flecha else ''
        if punteado:
            extra += ' stroke-dasharray="7 5"'
        self.svg.append('<path d="%s" fill="none" stroke="%s" stroke-width="%s"%s/>'
                        % (d, color, f(grosor), extra))

    def _text(self, x, base, partes):
        """partes: [(texto, fam, peso, px, color)] en un mismo renglón."""
        spans = []
        for t, fam, peso, px, color in partes:
            spans.append('<tspan font-family="%s" font-weight="%s" font-size="%s" fill="%s">%s</tspan>'
                         % (FAMILIA[fam], 'bold' if peso == 'b' else 'normal', f(px), color,
                            escape(t)))
        self.svg.append('<text x="%s" y="%s" xml:space="preserve">%s</text>' % (f(x), f(base), ''.join(spans)))

    def bloque(self, cid, x, y, ancho, texto, fam='sans', peso='', px=None, color=None,
               rol='cuerpo', registrar=True, limite=None, partir=True):
        """Texto partido en renglones; devuelve (alto, renglones registrables)."""
        px = px or self.t['cuerpo']
        color = color or self.p['texto']
        lineas = envolver(texto, fam, peso, px, ancho) if partir else texto.split('\n')
        lh = px * self.il
        regs = []
        for i, l in enumerate(lineas):
            base = y + i * lh + px * 0.93
            if l:
                self._text(x, base, [(l, fam, peso, px, color)])
            regs.append({'t': l, 'x': x, 'w': ancho_texto(l, fam, peso, px), 'px': px, 'rol': rol})
        alto = len(lineas) * lh
        if registrar:
            w = max((r['w'] for r in regs), default=0)
            self.registrar(cid, (x, y, x + w, y + alto), regs, limite or (x, y, x + ancho, y + alto))
        return alto, regs

    def renglon_mixto(self, cid, x, y, ancho, partes, rol='cuerpo'):
        """Un renglón con partes de distinta letra (p. ej. título y su id en chico)."""
        w = sum(ancho_texto(t, fam, peso, px) for t, fam, peso, px, _ in partes)
        px = max(p[3] for p in partes)
        self._text(x, y + px * 0.93, partes)
        regs = []
        xx = x
        for k, (tt, fam, peso, ppx, _) in enumerate(partes):
            ww = ancho_texto(tt, fam, peso, ppx)
            regs.append({'t': tt, 'x': xx, 'w': ww, 'px': ppx, 'rol': rol if k == 0 else 'id'})
            xx += ww
        alto = px * self.il
        self.registrar(cid, (x, y, x + w, y + alto), regs, (x, y, x + ancho, y + alto))
        return alto

    def caja_texto(self, cid, x0, y0, x1, piezas, relleno, borde, pad=16, punteado=False, tipo='caja'):
        """Caja con piezas apiladas: [(texto, fam, peso, px, color, partir, rol)]. Devuelve y1."""
        ancho = x1 - x0 - 2 * pad
        y = y0 + pad
        regs = []
        textos = []
        for texto, fam, peso, px, color, partir, rol in piezas:
            lineas = envolver(texto, fam, peso, px, ancho) if partir else texto.split('\n')
            lh = px * self.il
            for i, l in enumerate(lineas):
                textos.append((x0 + pad, y + i * lh + px * 0.93, l, fam, peso, px, color))
                regs.append({'t': l, 'x': x0 + pad, 'w': ancho_texto(l, fam, peso, px), 'px': px, 'rol': rol})
            y += len(lineas) * lh + 4
        y1 = y + pad - 4
        self.rect(x0, y0, x1, y1, relleno, borde, punteado=punteado)
        for x, base, l, fam, peso, px, color in textos:
            if l:
                self._text(x, base, [(l, fam, peso, px, color)])
        self.registrar(cid, (x0, y0, x1, y1), regs, (x0, y0, x1 - pad + 0.5, y1), tipo=tipo)
        return y1

    def etiquetas(self, cid, x0, y, x1, textos):
        """Remisiones como etiquetas chicas que fluyen; devuelve el alto."""
        px = self.t['chico']
        h = px * 1.6
        x = x0
        fila_y = y
        for i, t in enumerate(textos):
            w = ancho_texto(t, 'sans', '', px) + 18
            if x > x0 and x + w > x1:
                x = x0
                fila_y += h + 8
            self.rect(x, fila_y, x + w, fila_y + h, '#FFFFFF', self.p['borde'], grosor=1, radio=h / 2)
            self._text(x + 9, fila_y + h / 2 + px * 0.35, [(t, 'sans', '', px, self.p['secundario'])])
            self.registrar('%s-%d' % (cid, i), (x, fila_y, x + w, fila_y + h),
                           [{'t': t, 'x': x + 9, 'w': w - 18, 'px': px, 'rol': 'etiqueta'}], tipo='etiqueta')
            x += w + 10
        return fila_y + h - y if textos else 0


# ---------------------------------------------------------------------------
# Maquetación
# ---------------------------------------------------------------------------
def componer(d):
    P = Pizarra(d)
    t, p = P.t, P.p
    W = d['lienzo']['ancho']
    M = d['lienzo']['margen']
    IZ, CE, DE = d['columnas']['izq'], d['columnas']['centro'], d['columnas']['der']

    # ---- cabecera: el arco de la guía (izquierda) y el teléfono (derecha) ----
    a = d['arco']
    y = M
    h = P.renglon_mixto('titulo', M, y, CE[1] - M,
                        [(a['titulo'], 'sans', 'b', t['titulo'], p['texto'])], rol='titulo')
    y += h + 10
    h, _ = P.bloque('arco', M, y, CE[1] - M, a['frase'], px=t['arco'], rol='arco')
    y += h + 18
    h, _ = P.bloque('arco-pregunta', M, y, CE[1] - M, a['lineas'][0], peso='b', px=t['pregunta'] + 2, rol='cuerpo')
    y += h + 10
    for i, l in enumerate(a['lineas'][1:]):
        h, _ = P.bloque('arco-%d' % i, M, y, CE[1] - M, l)
        y += h + 8
    y += 6
    h, _ = P.bloque('antes-rotulo', M, y, CE[1] - M, 'Antes de esta guía:', peso='b', px=t['cuerpo'])
    y += h + 6
    y += P.etiquetas('antes', M, y, CE[1], a['antes']) + 10
    if a.get('siglas'):
        y += 12
        h, _ = P.bloque('siglas-rotulo', M, y, CE[1] - M, 'Las siglas de la pizarra:', peso='b')
        y += h + 4
        for i, l in enumerate(a['siglas']):
            h, _ = P.bloque('siglas-%d' % i, M, y, CE[1] - M, l)
            y += h + 4
    y_arco = y
    y_vista = vista(P, DE[0] - 40, M, W - M)
    y = max(y_arco, y_vista) + 30

    # ---- el descenso por pasos ----
    cajas_art = {}
    for paso in d['pasos']:
        P.linea([(M, y), (W - M, y)], color=p['separador'], grosor=1.2)
        y0 = y + 26
        # izquierda: paso, pregunta, temas
        yi = y0
        h = P.renglon_mixto('paso-%d' % paso['n'], IZ[0], yi, IZ[1] - IZ[0],
                            [('Paso %d: %s' % (paso['n'], paso['nombre']), 'sans', 'b', t['paso'], p['texto']),
                             ('  ' + paso['id'], 'sans', '', t['chico'], p['secundario'])], rol='paso')
        if P.cajas[-1]['renglones'][0]['w'] > IZ[1] - IZ[0]:
            # nombre largo: el id va en su propio renglón
            P.cajas.pop(); P.svg.pop(); P.ids.discard('paso-%d' % paso['n'])
            h, _ = P.bloque('paso-%d' % paso['n'], IZ[0], yi, IZ[1] - IZ[0],
                            'Paso %d: %s' % (paso['n'], paso['nombre']), peso='b', px=t['paso'], rol='paso')
            yi += h
            h, _ = P.bloque('paso-%d-id' % paso['n'], IZ[0], yi, IZ[1] - IZ[0], paso['id'],
                            px=t['chico'], color=p['secundario'], rol='id')
        yi += h + 6
        h, _ = P.bloque('pregunta-%d' % paso['n'], IZ[0] + 24, yi, IZ[1] - IZ[0] - 24, paso['pregunta'],
                        px=t['pregunta'], color=p['secundario'], rol='pregunta')
        P.rect(IZ[0] + 4, yi + 2, IZ[0] + 9, yi + h - 2, p['borde'], radio=1)
        yi += h + 16
        for tema in paso['temas']:
            xt = IZ[0] + 28
            ancho = IZ[1] - xt
            P._text(IZ[0] + 6, yi + t['tema'] * 0.93, [('•', 'sans', 'b', t['tema'], p['texto'])])
            tit = envolver(tema['titulo'], 'sans', 'b', t['tema'], ancho)
            for j, l in enumerate(tit[:-1]):
                h, _ = P.bloque('tema-%s-t%d' % (tema['id'], j), xt, yi, ancho, l, peso='b', px=t['tema'],
                                rol='tema', partir=False)
                yi += h
            ultimo = tit[-1]
            ident = '  ' + tema['id']
            if ancho_texto(ultimo, 'sans', 'b', t['tema']) + ancho_texto(ident, 'sans', '', t['chico']) <= ancho:
                h = P.renglon_mixto('tema-%s' % tema['id'], xt, yi, ancho,
                                    [(ultimo, 'sans', 'b', t['tema'], p['texto']),
                                     (ident, 'sans', '', t['chico'], p['secundario'])], rol='tema')
                yi += h
            else:
                h, _ = P.bloque('tema-%s-tf' % tema['id'], xt, yi, ancho, ultimo, peso='b', px=t['tema'], rol='tema')
                yi += h
                h, _ = P.bloque('tema-%s' % tema['id'], xt, yi, ancho, tema['id'], px=t['chico'],
                                color=p['secundario'], rol='id')
                yi += h
            h, _ = P.bloque('tema-%s-linea' % tema['id'], xt, yi + 2, ancho, tema['linea'])
            yi += h + 14
        y_izq = yi

        # centro: el artefacto
        art = paso['artefacto']
        piezas = [(art['titulo'], 'mono', 'b', t['mono'], p['texto'], True, 'artefacto')]
        if art.get('lema'):
            piezas.append((art['lema'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo'))
        piezas.append(('\n'.join(art['lineas']), 'mono', '', t['mono'], p['texto'], False, 'mono'))
        if art.get('lema_pie'):
            piezas.append(('→ ' + art['lema_pie'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo'))
        cid = 'art-%d' % paso['n']
        y1 = P.caja_texto(cid, CE[0], y0, CE[1], piezas, p['caja'], p['borde'], tipo='artefacto')
        cajas_art[paso['id']] = (CE[0], y0, CE[1], y1)
        yc = y1 + 12
        # lo que cuelga del artefacto, en el orden de la definición (por defecto:
        # rama, pie del artefacto, vuelta, realimentación y API)
        for parte in paso.get('orden_centro', ['rama', 'pie', 'vuelta', 'realimenta', 'api']):
            if parte == 'rama' and paso.get('rama'):
                yc = rama(P, paso, CE, y1, yc)
            elif parte == 'pie' and paso.get('pie_artefacto'):
                h, _ = P.bloque('pie-art-%d' % paso['n'], CE[0], yc, CE[1] - CE[0], paso['pie_artefacto'])
                yc += h + 8
            elif parte == 'vuelta' and paso.get('vuelta'):
                yc = vuelta(P, paso, CE, y0, yc)
            elif parte == 'realimenta' and paso.get('realimenta'):
                h, _ = P.bloque('realimenta-%d' % paso['n'], CE[0], yc, CE[1] - CE[0],
                                '↑ ' + paso['realimenta']['texto'], peso='b', rol='cuerpo')
                yc += h + 8
                P.conectar(cid, 'art-%d' % [q['n'] for q in d['pasos'] if q['id'] == paso['realimenta']['a']][0],
                           'realimenta')
            elif parte == 'api' and paso.get('api'):
                yc = api(P, CE, yc + 6, cid)
        y_cen = yc

        # derecha: el caso, malo y bueno, notas y remisiones
        yd = y0
        yd = ejemplo(P, 'ej-%d' % paso['n'], DE, yd, paso['ejemplo'])
        if paso.get('malo_bueno'):
            yd = malo_bueno(P, 'mb-%d' % paso['n'], DE, yd + 10, paso['malo_bueno'])
        for k, nota in enumerate(paso.get('notas', [])):
            piezas = [(nota['titulo'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo')]
            piezas += [(l, 'sans', '', t['cuerpo'], p['texto'], True, 'cuerpo') for l in nota['lineas']]
            yd = P.caja_texto('nota-%d-%d' % (paso['n'], k), DE[0], yd + 12, DE[1], piezas, p['nota'],
                              p['borde'], pad=14, punteado=True, tipo='nota')
        if paso.get('remisiones'):
            yd += 14
            yd += P.etiquetas('rem-%d' % paso['n'], DE[0], yd, DE[1], paso['remisiones'])
        y_der = yd

        y = max(y_izq, y_cen, y_der) + 26

    # el descenso: flechas de artefacto a artefacto
    ids = [q['id'] for q in d['pasos']]
    xc = (CE[0] + CE[1]) / 2
    bajos = {c['id']: c['rect'][3] for c in P.cajas}
    for i in range(len(ids) - 1):
        a0 = cajas_art[ids[i]]
        b0 = cajas_art[ids[i + 1]]
        # sale por debajo de todo lo que cuelga del artefacto en el centro
        desde = max(r['rect'][3] for r in P.cajas
                    if CE[0] - 1 <= r['rect'][0] and r['rect'][2] <= CE[1] + 1
                    and a0[1] <= r['rect'][1] < b0[1] - 30)
        P.linea([(xc, desde + 6), (xc, b0[1] - 2)], flecha=True, grosor=1.8)
        P.conectar('art-%d' % (i + 1), 'art-%d' % (i + 2))
    # la vuelta que se realimenta: por el borde izquierdo del centro
    for paso in d['pasos']:
        if paso.get('realimenta'):
            o = cajas_art[paso['id']]
            dst = cajas_art[paso['realimenta']['a']]
            xr = CE[0] - 24
            P.linea([(CE[0], (o[1] + o[3]) / 2), (xr, (o[1] + o[3]) / 2), (xr, (dst[1] + dst[3]) / 2),
                     (CE[0] - 2, (dst[1] + dst[3]) / 2)], flecha=True, grosor=1.8, punteado=True)

    # ---- pie: metodología, leyenda y rótulo ----
    P.linea([(M, y), (W - M, y)], color=p['separador'], grosor=1.2)
    y += 24
    h1, _ = P.bloque('metodologia', M, y, CE[1] - M, d['pie']['metodologia'])
    h2, _ = P.bloque('leyenda', M, y + h1 + 10, CE[1] - M, d['pie']['leyenda'], color=p['secundario'])
    yr = P.caja_texto('rotulo', DE[0], y, DE[1],
                      [(d['rotulo'], 'sans', 'b', t['rotulo'], p['texto'], True, 'rotulo')],
                      '#FFFFFF', p['linea'], pad=16, tipo='rotulo')
    alto = max(y + h1 + 10 + h2, yr) + M
    return P, alto


def vista(P, x0, y0, x1):
    """El teléfono partido en dos capas, con la API de la guía 1 a la derecha."""
    v = P.d['vista']
    t, p = P.t, P.p
    y = y0
    h, _ = P.bloque('vista-titulo', x0, y, x1 - x0, v['titulo'], peso='b', px=t['pregunta'])
    y += h + 8
    tx0, tx1 = x0, x0 + 520          # el teléfono
    ax0, ax1 = tx1 + 70, x1          # la API
    xm = (tx0 + tx1) / 2
    # canal firmado, entra por arriba al contenido
    h, _ = P.bloque('vista-canal', xm + 14, y, tx1 - xm, v['canal'], peso='b')
    yt = y + h + 30
    P.linea([(xm, y), (xm, yt + 18)], flecha=True, grosor=1.8)
    P.conectar('vista-canal', 'vista-contenido')
    # el cuerpo del teléfono
    cuerpo_y0 = yt
    yy = yt + 22
    yc1 = P.caja_texto('vista-contenido', tx0 + 18, yy, tx1 - 18,
                       [(v['contenido'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo'),
                        (v['webview'], 'mono', '', t['mono'], p['texto'], False, 'mono')],
                       '#FFFFFF', p['borde'], pad=12)
    yp1 = P.caja_texto('vista-puente', tx0 + 18, yc1 + 10, tx1 - 18,
                       [(v['puente'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo')],
                       p['caja'], p['borde'], pad=12)
    # contenedor: título y sus dos cajas (base y outbox)
    ycn0 = yp1 + 10
    yy = ycn0 + 12
    h, _ = P.bloque('vista-contenedor', tx0 + 30, yy, tx1 - tx0 - 60, v['contenedor'], peso='b')
    yy += h + 8
    yb1 = P.caja_texto('vista-base', tx0 + 30, yy, tx0 + 250, [(v['base'], 'mono', '', t['mono'], p['texto'], True, 'mono')],
                       p['caja'], p['borde'], pad=10)
    yo1 = P.caja_texto('vista-outbox', tx0 + 280, yy, tx1 - 30,
                       [(v['outbox'], 'mono', '', t['mono'], p['texto'], True, 'mono')], p['caja'], p['borde'], pad=10)
    P.linea([(tx0 + 250, yy + 22), (tx0 + 278, yy + 22)], flecha=True)
    ycn1 = max(yb1, yo1) + 14
    P.rect(tx0 + 18, ycn0, tx1 - 18, ycn1, 'none', p['linea'], grosor=1.2)
    cuerpo_y1 = ycn1 + 22
    P.rect(tx0, cuerpo_y0, tx1, cuerpo_y1, 'none', p['linea'], grosor=2.4, radio=26)
    # tienda, entra por abajo al contenedor
    yt2 = cuerpo_y1 + 30
    P.linea([(xm, yt2 + 4), (xm, ycn1 + 2)], flecha=True, grosor=1.8)
    h, _ = P.bloque('vista-tienda', xm + 14, yt2 - 12, tx1 - xm, v['tienda'], peso='b')
    P.conectar('vista-tienda', 'vista-contenedor')
    # la API a la derecha, a la altura del outbox
    # el rótulo del envío va sobre la flecha, entre el teléfono y el borde derecho
    ya0 = yy + 40
    le = envolver(v['envio'], 'sans', '', t['cuerpo'], x1 - tx1 - 50)
    ye = ya0 - 8 - len(le) * t['cuerpo'] * P.il
    h, _ = P.bloque('vista-envio', tx1 + 44, ye, x1 - tx1 - 50, v['envio'], rol='cuerpo')
    ya1 = P.caja_texto('vista-api', ax0, ya0, ax1,
                       [(v['api'], 'sans', 'b', t['pregunta'], p['texto'], True, 'cuerpo'),
                        (v['api_sub'], 'sans', '', t['cuerpo'], p['texto'], True, 'cuerpo')],
                       p['api'], p['linea'], pad=12, tipo='api')
    P.linea([(tx1, yy + 22), (tx1 + 30, yy + 22), (tx1 + 30, ya0 + 24), (ax0 - 2, ya0 + 24)], flecha=True, grosor=1.8)
    P.conectar('vista-outbox', 'vista-api')
    return max(yt2 + 20, ya1)


def vuelta(P, paso, CE, y0, yc):
    """El rótulo de la vuelta, con su flecha al lado: sale del rótulo, sube por la
    derecha de la columna y entra al artefacto por arriba."""
    t = P.t
    px = t['cuerpo']
    h, regs = P.bloque('vuelta-%d' % paso['n'], CE[0], yc, CE[1] - CE[0] - 20, '↺ ' + paso['vuelta'],
                       peso='b', rol='cuerpo')
    ym = yc + px * P.il / 2
    xv = CE[1] + 26
    P.linea([(CE[0] + regs[0]['w'] + 8, ym), (xv, ym), (xv, y0 + 24), (CE[1] + 2, y0 + 24)], flecha=True)
    return yc + h + 8


def rama(P, paso, CE, y_art, yc):
    """Donde el concepto se abre (como Análisis funcional y técnico en el mapa-simple).

    disposicion «columnas»: una barra con una flecha a cada opción (2 opciones);
    disposicion «lista»: un tronco a la izquierda y las opciones apiladas.
    La línea sale de lo que está arriba y el rótulo va a su lado, sin cortarla."""
    t, p = P.t, P.p
    r = paso['rama']
    ops = r['opciones']
    n = paso['n']

    def piezas(o):
        pz = [(o['titulo'], 'sans', 'b', t['cuerpo'], p['texto'], True, 'cuerpo')]
        if o.get('texto'):
            pz.append((o['texto'], 'sans', '', t['cuerpo'], p['texto'], True, 'cuerpo'))
        if o.get('a'):
            pz.append(('→ ' + o['a'], 'sans', '', t['chico'], p['secundario'], True, 'id'))
        return pz

    ytop = yc - 12
    if r.get('disposicion', 'columnas') == 'lista':
        xt = CE[0] + 18
        h, _ = P.bloque('rama-%d-texto' % n, xt + 18, yc, CE[1] - xt - 18, r['texto'], peso='b')
        y = yc + h + 12
        ultimo = y
        for k, o in enumerate(ops):
            y1 = P.caja_texto('rama-%d-%d' % (n, k), CE[0] + 60, y, CE[1], piezas(o), '#FFFFFF', p['borde'], pad=12)
            ym = y + 12 + t['cuerpo'] * P.il / 2
            P.linea([(xt, ym), (CE[0] + 58, ym)], flecha=True)
            P.conectar('art-%d' % n, 'rama-%d-%d' % (n, k))
            ultimo = ym
            y = y1 + 12
        P.linea([(xt, ytop), (xt, ultimo)])
        return y
    xm = (CE[0] + CE[1]) / 2
    # el rótulo, a la izquierda de la línea que baja del artefacto
    h, _ = P.bloque('rama-%d-texto' % n, CE[0], yc, xm - CE[0] - 14, r['texto'], peso='b')
    ybar = yc + max(h, 24) + 8
    yb0 = ybar + 70
    k = len(ops)
    w2 = (CE[1] - CE[0] - 20 * (k - 1)) / k
    xs = [CE[0] + i * (w2 + 20) + w2 / 2 for i in range(k)]
    P.linea([(xm, ytop), (xm, ybar)])
    P.linea([(xs[0], ybar), (xs[-1], ybar)])
    ys = []
    for i, o in enumerate(ops):
        x = xs[i]
        P.linea([(x, ybar), (x, yb0 - 2)], flecha=True)
        if o.get('flecha'):
            # el rótulo de la flecha va a su izquierda; si no entra, a su derecha
            w = ancho_texto(o['flecha'], 'sans', 'b', t['cuerpo'])
            izq = CE[0] if i == 0 else xs[i - 1] + 4
            if x - 10 - w >= izq:
                xr, lim = x - 10 - w, (izq, ybar, x - 4, yb0)
            else:
                xr, lim = x + 10, (x + 4, ybar, xs[i + 1] - 4 if i + 1 < k else CE[1], yb0)
            P.bloque('rama-%d-%d-flecha' % (n, i), xr, ybar + 14, w + 1, o['flecha'], peso='b',
                     px=t['cuerpo'], limite=lim)
        x0 = CE[0] + i * (w2 + 20)
        ys.append(P.caja_texto('rama-%d-%d' % (n, i), x0, yb0, x0 + w2, piezas(o), '#FFFFFF', p['borde'], pad=12))
        P.conectar('art-%d' % n, 'rama-%d-%d' % (n, i))
    return max(ys) + 12


def api(P, CE, y, de):
    """El final del descenso: la API de la guía 1 y su base."""
    t, p = P.t, P.p
    v = P.d['vista']
    xm = (CE[0] + CE[1]) / 2
    P.linea([(xm, y - 8), (xm, y + 34)], flecha=True, grosor=1.8)
    y1 = P.caja_texto('api-8', CE[0] + 40, y + 36, CE[1] - 40,
                      [(v['api'], 'sans', 'b', t['pregunta'], p['texto'], True, 'cuerpo'),
                       (v['api_sub'], 'sans', '', t['cuerpo'], p['texto'], True, 'cuerpo')],
                      p['api'], p['linea'], pad=14, tipo='api')
    P.conectar(de, 'api-8')
    P.linea([(xm, y1), (xm, y1 + 34)], flecha=True, grosor=1.8)
    y2 = P.caja_texto('base-8', CE[0] + 120, y1 + 36, CE[1] - 120,
                      [('base de la guía 1', 'mono', '', t['mono'], p['texto'], False, 'mono')],
                      p['caja'], p['borde'], pad=12, tipo='artefacto')
    P.conectar('api-8', 'base-8')
    return y2 + 12


def ejemplo(P, cid, DE, y, ej):
    t, p = P.t, P.p
    h, _ = P.bloque(cid + '-intro', DE[0], y, DE[1] - DE[0], ej['intro'], color=p['secundario'])
    y += h + 6
    casos = [ej] + ([ej['segundo']] if ej.get('segundo') else [])
    for k, c in enumerate(casos):
        h, regs = P.bloque('%s-texto%d' % (cid, k), DE[0] + 22, y, DE[1] - DE[0] - 22, c['texto'],
                           px=t['cuerpo'] + 1, rol='cuerpo')
        P.rect(DE[0] + 4, y + 2, DE[0] + 9, y + h - 2, p['borde'], radio=1)
        y += h + 2
        marca = 'ILUSTRATIVO' if c.get('ilustrativo') else 'de la fuente'
        h, _ = P.bloque('%s-marca%d' % (cid, k), DE[0] + 22, y, DE[1] - DE[0] - 22, marca, peso='b',
                        px=t['chico'], color=p['secundario'], rol='marca')
        y += h + 8
    return y


def malo_bueno(P, cid, DE, y, mb):
    t, p = P.t, P.p
    w2 = (DE[1] - DE[0] - 30) / 2
    ys = []
    for i, (clave, rot, color) in enumerate((('malo', 'Malo:', p['malo']), ('bueno', 'Bueno:', p['bueno']))):
        x0 = DE[0] + i * (w2 + 30)
        h, _ = P.bloque('%s-%s-rot' % (cid, clave), x0, y, w2, rot, peso='b', color=color)
        h2, _ = P.bloque('%s-%s' % (cid, clave), x0 + 18, y + h + 2, w2 - 18, mb[clave])
        P.rect(x0 + 2, y + h + 4, x0 + 6, y + h + h2, color, radio=1)
        ys.append(y + h + 2 + h2)
    P.linea([(DE[0] + w2 + 15, y + 4), (DE[0] + w2 + 15, max(ys))], color=p['separador'], grosor=1.2)
    return max(ys) + 4


def svg(P, d, alto):
    W = d['lienzo']['ancho']
    cab = ['<?xml version="1.0" encoding="UTF-8"?>',
           '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, alto, W, alto),
           '<title>%s</title>' % escape(d['rotulo']),
           '<defs><marker id="fl" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="9" markerHeight="9" '
           'markerUnits="userSpaceOnUse" orient="auto"><path d="M0 0 L10 5 L0 10 z" fill="%s"/></marker></defs>'
           % d['paleta']['linea'],
           '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, alto, d['lienzo']['fondo'])]
    return '\n'.join(cab + P.svg + ['</svg>']) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as fh:
        return json.load(fh)


def maquetar(ruta=DEF):
    d = cargar(ruta)
    P, alto = componer(d)
    return d, P, alto


def main():
    d, P, alto = maquetar()
    with open(SVG, 'w', encoding='utf-8') as fh:
        fh.write(svg(P, d, alto))
    print('LG-07.svg: %d x %d px, %d cajas, %d conexiones' % (d['lienzo']['ancho'], alto, len(P.cajas),
                                                            len(P.conexiones)))


if __name__ == '__main__':
    sys.exit(main())
