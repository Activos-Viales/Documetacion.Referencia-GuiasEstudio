#!/usr/bin/env python3
"""LG-06 2.1 · compositor de la pizarra de la guía 6.

Lee ../LG-06.def.json y escribe ../LG-06.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/lg06.py            (desde la carpeta LG-06-Capa-IA)

Método de LC-00 (definición -> compositor -> SVG -> render), con el molde del
mapa-simple: un descenso vertical por pasos; a la izquierda el paso, su
pregunta y sus temas; al centro el artefacto (caja gris, monoespaciado) con la
flecha al paso siguiente; a la derecha el ejemplo, las notas, malo frente a
bueno y las remisiones. El verificador (verificar_lg06.py) importa este
módulo: lo que se dibuja es lo que se verifica.
"""
import json
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '06-Capa-IA')
DEF = os.path.join(RAIZ, 'LG-06.def.json')
SVG = os.path.join(RAIZ, 'LG-06.svg')

# ---------------------------------------------------------------------------
# Anchos de avance de DejaVu Sans y DejaVu Sans Mono (1/2048 em), copiados de
# LC-00 (Generadores/lc00.py), que los leyó de los TTF instalados el
# 2026-12-08. Un carácter fuera de la tabla cuenta 1300. MARGEN cubre el
# redondeo.
# ---------------------------------------------------------------------------
CARS = ' !"#$%&\'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~áéíóúüñÁÉÍÓÚÜÑ¿¡«»·→←↓↑–—…“”‘’ªº×≥≤°'
ANCHOS = {
    'sans': '28b 335 3ae 6b4 517 79a 63d 233 31f 31f 400 6b4 28b 2e3 28b 2b2 517 517 517 517 517 517 517 517 517 517 2b2 2b2 6b4 6b4 6b4 43f 800 579 57d 596 629 50e 49a 633 604 25c 25c 53f 475 6e7 5fc 64c 4d3 64c 58f 514 4e3 5db 579 7e9 57b 4e3 57b 31f 2b2 31f 6b4 400 400 4e7 514 466 514 4ec 2d1 514 512 239 239 4a2 239 7cb 512 4e5 514 514 34a 42b 323 512 4bc 68b 4bc 4bc 433 517 2b2 517 6b4 4e7 4ec 239 4e5 512 512 512 579 50e 25c 64c 5db 5db 5fc 43f 335 4e5 4e5 28b 6b4 6b4 6b4 6b4 400 800 800 425 425 28b 28b 3c5 3c5 6b4 6b4 6b4 400',
    'sans-b': '2c9 3a6 42b 6b4 591 804 6fa 273 3a8 3a8 42f 6b4 30a 352 30a 2ec 591 591 591 591 591 591 591 591 591 591 333 333 6b4 6b4 6b4 4a4 800 631 619 5df 6a4 577 577 691 6b2 2fa 2fa 633 519 7f6 6b2 6cd 5dd 6cd 629 5c3 575 67f 631 8d3 62b 5cb 5cd 3a8 2ec 3a8 6b4 400 400 566 5ba 4be 5ba 56d 37b 5ba 5b2 2be 2be 552 2be 856 5b2 57f 5ba 5ba 3f2 4c3 3d3 5b2 537 764 529 537 4a8 5b2 2ec 5b2 6b4 566 56d 2be 57f 5b2 5b2 5b2 631 577 2fa 6cd 67f 67f 6b2 4a4 3a6 52b 52b 30a 6b4 6b4 6b4 6b4 400 800 800 542 542 30a 30a 483 483 6b4 6b4 6b4 400',
    'mono': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
    'mono-b': '4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1 4d1',
}
MARGEN = 1.03
ANCHO = {k: dict(zip(CARS, (int(h, 16) for h in v.split()))) for k, v in ANCHOS.items()}
FAMILIA = {'sans': 'DejaVu Sans', 'mono': 'DejaVu Sans Mono'}
INTERLINEA = 1.32


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fam + ('-b' if peso == 'b' else '')]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


# ---------------------------------------------------------------------------
# Maquetación
# ---------------------------------------------------------------------------
class Pizarra:
    def __init__(self, d):
        self.d = d
        self.est = d['estilos']
        self.cajas = d['cajas']
        self.col = d['columnas']
        self.rects = []      # {id, x, y, w, h, fill, stroke, dash, rx, padre, visible, pad, tipo}
        self.textos = []     # {x, y, top, bot, ancho, runs, caja, px_min, fondo}
        self.lineas = []     # {pts, flecha, dash, de, a, color, grosor}
        self.cuenta = 0
        self.pasos = []      # ids de paso en orden
        self.temas = {}      # tema -> paso
        self.temas_zona = {}  # tema -> zona aparte (2.1)
        self.ids_def = set()

    # ---- utilidades -------------------------------------------------------
    def nuevo_id(self, base):
        self.cuenta += 1
        return '%s#%d' % (base, self.cuenta)

    def estilo(self, nombre):
        e = self.est[nombre]
        return e['fam'], e.get('peso', 'n'), e['px'], e['color']

    def partir(self, runs, ancho):
        """runs: [(estilo, texto)] -> renglones: [[(estilo, texto, ancho)]]"""
        fichas = []  # (estilo, palabra, con_espacio_antes)
        espacio = ''
        for est, txt in runs:
            for parte in re.split('( +)', txt):
                if parte == '':
                    continue
                if parte.strip() == '':
                    espacio = parte if self.est[est]['fam'] == 'mono' else ' '
                    continue
                fichas.append([est, parte, espacio if (espacio and (fichas or self.est[est]['fam'] == 'mono')) else ''])
                espacio = '' 
        renglones, actual, ancho_act = [], [], 0.0
        for est, pal, esp in fichas:
            fam, peso, px, _ = self.estilo(est)
            t = (esp if (esp and (actual or esp != ' ')) else '') + pal
            a = ancho_texto(t, fam, peso, px)
            if actual and ancho_act + a > ancho:
                renglones.append(actual)
                actual, ancho_act = [], 0.0
                t = pal
                a = ancho_texto(t, fam, peso, px)
            # palabra más ancha que el renglón: se corta por caracteres
            while a > ancho and len(t) > 1:
                k = len(t)
                while k > 1 and ancho_texto(t[:k], fam, peso, px) > ancho:
                    k -= 1
                renglones.append(actual + [(est, t[:k], ancho_texto(t[:k], fam, peso, px))])
                actual, t = [], t[k:]
                a = ancho_texto(t, fam, peso, px)
            if actual and actual[-1][0] == est:
                e0, t0, a0 = actual[-1]
                actual[-1] = (est, t0 + t, a0 + a)
            else:
                actual.append((est, t, a))
            ancho_act += a
        if actual:
            renglones.append(actual)
        return renglones

    def runs(self, p, estilo_base):
        """Un párrafo es un texto o una lista de [estilo, texto]."""
        if isinstance(p, str):
            return [(estilo_base, p)]
        return [(r[0], r[1]) for r in p]

    def parrafos(self, pars, x, y, ancho, estilo_base, caja, fondo, sep=8, dibujar=True):
        """Escribe párrafos desde y (borde superior). Devuelve el alto."""
        y0 = y
        for i, p in enumerate(pars):
            if i:
                y += sep
            if all(t.strip() == '' for _, t in self.runs(p, estilo_base)):
                y += 12
                continue
            for ren in self.partir(self.runs(p, estilo_base), ancho):
                pxs = [self.estilo(e)[2] for e, _, _ in ren]
                alto = max(pxs) * INTERLINEA
                base = y + max(pxs) * 1.0
                if dibujar:
                    self.textos.append({
                        'x': x, 'y': base, 'top': y + max(pxs) * 0.05,
                        'bot': y + max(pxs) * 1.22, 'ancho': sum(a for _, _, a in ren),
                        'runs': [(e, t) for e, t, _ in ren], 'caja': caja, 'fondo': fondo,
                        'px_min': min(pxs)})
                y += alto
        return y - y0

    # ---- bloques ----------------------------------------------------------
    def bloque(self, b, x, y, w, padre, dibujar=True, alto_forzado=None):
        """Coloca un bloque en (x, y) con ancho w. Devuelve (alto, rect)."""
        tipo = b.get('tipo', 'texto')
        bid = b.get('id') or self.nuevo_id(tipo)
        if dibujar and b.get('id'):
            self.ids_def.add(b['id'])
        f = getattr(self, 'b_' + tipo.replace('-', '_'))
        return f(b, bid, x, y, w, padre, dibujar, alto_forzado)

    def caja_rect(self, bid, x, y, w, h, caja, padre, tipo, dibujar):
        c = self.cajas[caja]
        r = {'id': bid, 'x': x, 'y': y, 'w': w, 'h': h, 'fill': c.get('fill', 'none'),
             'stroke': c.get('stroke', 'none'), 'dash': c.get('dash'), 'rx': c.get('rx', 0),
             'barra': c.get('barra'), 'padre': padre, 'tipo': tipo,
             'visible': c.get('fill', 'none') != 'none' or c.get('stroke', 'none') != 'none' or bool(c.get('barra'))}
        if dibujar:
            self.rects.append(r)
        return r

    def fondo_de(self, caja):
        f = self.cajas[caja].get('fill', 'none')
        return '#FFFFFF' if f == 'none' else f

    def b_texto(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        caja = b.get('caja', 'ninguna')
        c = self.cajas[caja]
        pad = c.get('pad', 0)
        padx = pad + (c.get('barra_ancho', 0) if c.get('barra') else 0)
        h = self.parrafos(b['p'], x + padx, y + pad, w - padx - pad, b.get('estilo', 'n'),
                          bid, self.fondo_de(caja), b.get('sep', 8), dibujar) + 2 * pad
        if alto_forzado:
            h = max(h, alto_forzado)
        r = self.caja_rect(bid, x, y, w, h, caja, padre, b.get('clase', 'texto'), dibujar)
        return h, r

    def b_artefacto(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        pars = [[['monob', b['titulo']]]] + [[['mono', it]] for it in b.get('lista', [])]
        bb = {'tipo': 'texto', 'id': bid, 'caja': 'artefacto', 'p': pars, 'estilo': 'mono',
              'sep': 2, 'clase': 'artefacto'}
        return self.b_texto(bb, bid, x, y, w, padre, dibujar, alto_forzado)

    def b_tema(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        pars = [[['tema', b['titulo']], ['id', '  ' + b['id']]], b['linea']]
        bb = {'tipo': 'texto', 'id': bid, 'caja': 'ninguna', 'p': pars, 'estilo': 'n',
              'sep': 2, 'clase': 'tema'}
        return self.b_texto(bb, bid, x, y, w, padre, dibujar, alto_forzado)

    def b_nota(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        pars = [[['b', b['titulo']]]] + b.get('p', [])
        bb = {'tipo': 'texto', 'id': bid, 'caja': b.get('caja', 'nota'), 'p': pars,
              'estilo': 'n', 'sep': 6, 'clase': 'nota'}
        return self.b_texto(bb, bid, x, y, w, padre, dibujar, alto_forzado)

    def b_ejemplo(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        pars = list(b['p']) + [[['chico', b.get('marca', 'ILUSTRATIVO')]]]
        bb = {'tipo': 'texto', 'id': bid, 'caja': 'ejemplo', 'p': pars, 'estilo': 'ej',
              'sep': 8, 'clase': 'ejemplo'}
        return self.b_texto(bb, bid, x, y, w, padre, dibujar, alto_forzado)

    def b_malobueno(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        hcab = self.parrafos([[['chico', 'Malo frente a bueno · ' + b['tema']]]], x, y, w, 'chico',
                             bid, '#FFFFFF', 0, dibujar)
        gap = 24
        wc = (w - gap) / 2
        y1 = y + hcab + 6
        hm, _ = self.b_texto({'caja': 'barra', 'p': [[['b', 'Malo: ']] + [['n', b['malo']]]]},
                             bid + '.malo', x, y1, wc, bid, False, None)
        hb, _ = self.b_texto({'caja': 'barra', 'p': [[['b', 'Bueno: ']] + [['n', b['bueno']]]]},
                             bid + '.bueno', x + wc + gap, y1, wc, bid, False, None)
        hh = max(hm, hb)
        if dibujar:
            self.b_texto({'caja': 'barra', 'p': [[['b', 'Malo: ']] + [['n', b['malo']]]]},
                         bid + '.malo', x, y1, wc, bid, True, hh)
            self.b_texto({'caja': 'barra', 'p': [[['b', 'Bueno: ']] + [['n', b['bueno']]]]},
                         bid + '.bueno', x + wc + gap, y1, wc, bid, True, hh)
        h = hcab + 6 + hh
        r = self.caja_rect(bid, x, y, w, h, 'ninguna', padre, 'malobueno', dibujar)
        return h, r

    def b_etiquetas(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        c = self.cajas['etiqueta']
        fam, peso, px, _ = self.estilo('chico')
        padx, pady, gap = c['padx'], c['pady'], 12
        alto = px * INTERLINEA + 2 * pady
        cx, cy = x, y
        hijos = []
        for i, t in enumerate(b['items']):
            a = ancho_texto(t, fam, peso, px) + 2 * padx
            if cx > x and cx + a > x + w:
                cx, cy = x, cy + alto + gap
            hijos.append((t, cx, cy, a))
            cx += a + gap
        h = cy + alto - y
        r = self.caja_rect(bid, x, y, w, h, 'ninguna', padre, 'etiquetas', dibujar)
        if dibujar:
            for i, (t, ex, ey, a) in enumerate(hijos):
                eid = '%s.%d' % (bid, i)
                self.caja_rect(eid, ex, ey, a, alto, 'etiqueta', bid, 'etiqueta', True)
                self.parrafos([[['chico', t]]], ex + padx, ey + pady, a - 2 * padx + 1, 'chico', eid,
                              '#FFFFFF', 0, True)
        return h, r

    def b_fila(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        """Rama: la línea llega de arriba y se abre a cada hijo; los que siguen
        se juntan abajo. Los hijos con "termina" cortan ahí (caja a trazos)."""
        n = len(b['hijos'])
        gap = 18
        arriba, abajo = 44, (44 if any(not h.get('termina') for h in b['hijos']) else 0)
        wc = (w - gap * (n - 1)) / n
        alturas = [self.bloque(h, 0, 0, wc, bid, False)[0] for h in b['hijos']]
        hh = max(alturas)
        pie = b.get('pie')
        hpie = 0
        if pie:
            hpie = 10 + self.parrafos([[['chico', pie]]], 0, 0, w / 2 - 16, 'chico', bid, '#FFFFFF', 0, False)
        h = arriba + hh + abajo + hpie
        r = self.caja_rect(bid, x, y, w, h, 'ninguna', padre, 'fila', dibujar)
        if dibujar:
            cxm = x + w / 2
            ymid = y + arriba / 2
            centros = []
            for i, hj in enumerate(b['hijos']):
                hx = x + i * (wc + gap)
                _, rr = self.bloque(hj, hx, y + arriba, wc, bid, True, hh)
                centros.append((hx + wc / 2, hj))
            xs = [c for c, _ in centros]
            self.lineas.append({'pts': [(cxm, y), (cxm, ymid)], 'flecha': False, 'de': bid, 'a': bid})
            self.lineas.append({'pts': [(min(xs), ymid), (max(xs), ymid)], 'flecha': False, 'de': bid, 'a': bid})
            for cxh, hj in centros:
                self.lineas.append({'pts': [(cxh, ymid), (cxh, y + arriba)], 'flecha': True,
                                    'de': bid, 'a': hj.get('id', bid), 'dash': hj.get('termina') and '8 6'})
            sig = [c for c, hj in centros if not hj.get('termina')]
            if sig:
                yj = y + arriba + hh + abajo / 2
                for cxh in sig:
                    self.lineas.append({'pts': [(cxh, y + arriba + hh), (cxh, yj)], 'flecha': False, 'de': bid, 'a': bid})
                xa, xb = min(sig + [cxm]), max(sig + [cxm])
                if xb > xa:
                    self.lineas.append({'pts': [(xa, yj), (xb, yj)], 'flecha': False, 'de': bid, 'a': bid})
                self.lineas.append({'pts': [(cxm, yj), (cxm, y + arriba + hh + abajo)], 'flecha': False, 'de': bid, 'a': bid})
            if pie:
                # el pie va a la derecha de la línea, que sigue hasta el borde inferior
                self.parrafos([[['chico', pie]]], cxm + 16, y + arriba + hh + abajo + 10, w / 2 - 16, 'chico', bid,
                              '#FFFFFF', 0, True)
                if sig:
                    self.lineas.append({'pts': [(cxm, y + arriba + hh + abajo), (cxm, y + h)], 'flecha': False,
                                        'de': bid, 'a': bid})
        r['sigue'] = any(not hj.get('termina') for hj in b['hijos'])
        r['pasante'] = True
        return h, r

    def b_anidado(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        """Anillos concéntricos: cada nivel es una caja dentro de la anterior."""
        pad = 14
        niveles = b['niveles']
        # alto: se mide de adentro hacia afuera
        n = len(niveles)
        anchos = [w - 2 * pad * i for i in range(n)]
        altos_t = [self.parrafos([niveles[i]], 0, 0, anchos[i] - 2 * pad, 'n', bid, '#FFFFFF', 0, False)
                   for i in range(n)]
        h = sum(altos_t) + pad * (2 * n) + 6 * n
        r = self.caja_rect(bid, x, y, w, h, 'ninguna', padre, 'anidado', dibujar)
        if dibujar:
            cy = y
            prev = bid
            for i in range(n):
                xi = x + pad * i
                hi = h - (cy - y) * 2 if False else None
                rid = '%s.%d' % (bid, i)
                # el alto de cada anillo: lo que queda hasta el pie simétrico
                top = y + sum(altos_t[:i]) + i * (pad + 6)
                bot = y + h - i * pad
                rr = self.caja_rect(rid, xi, top, anchos[i], bot - top,
                                    'anillo' if i < n - 1 else 'anillo-centro', prev, 'anillo', True)
                self.parrafos([niveles[i]], xi + pad, top + pad * 0.6, anchos[i] - 2 * pad, 'n', rid,
                              self.fondo_de('anillo' if i < n - 1 else 'anillo-centro'), 0, True)
                prev = rid
        r['pasante'] = True
        return h, r

    def b_recuadro(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        """Recuadro (2.1.3): una caja con su rótulo arriba que contiene bloques
        encadenados con flecha: el gateway va dentro de «Tu máquina», como en el
        boceto del concepto."""
        pad, sep = 14, 44
        caja = b.get('caja', 'anillo')
        wi = w - 2 * pad
        hr = self.parrafos([b['rotulo']], 0, 0, wi, 'n', bid, '#FFFFFF', 0, False)
        alts = [self.bloque(hj, 0, 0, wi, bid, False)[0] for hj in b['hijos']]
        h = pad * 0.6 + hr + pad + sum(alts) + sep * (len(alts) - 1) + pad
        r = self.caja_rect(bid, x, y, w, h, caja, padre, 'recuadro', dibujar)
        if dibujar:
            self.parrafos([b['rotulo']], x + pad, y + pad * 0.6, wi, 'n', bid, self.fondo_de(caja), 0, True)
            cy = y + pad * 0.6 + hr + pad
            rs = []
            for hj in b['hijos']:
                hh, rr = self.bloque(hj, x + pad, cy, wi, bid, True)
                rs.append(rr)
                cy += hh + sep
            cx = x + w / 2
            for a, c in zip(rs, rs[1:]):
                self.lineas.append({'pts': [(cx, a['y'] + a['h']), (cx, c['y'])], 'flecha': True,
                                    'de': a['id'], 'a': c['id']})
        r['pasante'] = True
        return h, r

    def b_escalera(self, b, bid, x, y, w, padre, dibujar, alto_forzado):
        """Escalones: cada uno corrido a la derecha, con flecha al siguiente."""
        sang, gap = b.get('sangria', 44), 30
        n = len(b['items'])
        wc = w - sang * (n - 1)
        hs = [self.b_texto({'caja': 'rama', 'p': [it]}, bid, 0, 0, wc, bid, False, None)[0]
              for it in b['items']]
        h = sum(hs) + gap * (n - 1)
        r = self.caja_rect(bid, x, y, w, h, 'ninguna', padre, 'escalera', dibujar)
        if dibujar:
            cy = y
            prev = None
            for i, it in enumerate(b['items']):
                rid = '%s.%d' % (bid, i)
                xi = x + sang * i
                self.b_texto({'caja': 'rama', 'p': [it]}, rid, xi, cy, wc, bid, True, hs[i])
                if prev:
                    px_, py_ = prev
                    xa = xi + 22
                    self.lineas.append({'pts': [(xa, py_), (xa, cy)], 'flecha': True, 'de': rid, 'a': rid})
                prev = (xi + wc / 2, cy + hs[i])
                cy += hs[i] + gap
        r['pasante'] = True
        return h, r

    # ---- columnas y filas -------------------------------------------------
    def columna(self, bloques, x0, x1, y, padre, sep=26):
        cy = y
        rs = []
        for b in bloques:
            h, r = self.bloque(b, x0, cy, x1 - x0, padre)
            rs.append(r)
            cy += h + sep
        return (cy - sep - y) if bloques else 0, rs

    def fila_de_paso(self, p, y, idx):
        pid = p['id']
        self.pasos.append(pid)
        self.ids_def.add(pid)
        x0, x1 = self.col['izq']
        cab = [
            [['paso', 'Paso %d: ' % p['n']], ['paso', p['nombre']]],
            [['id', pid + ' · capítulo %d de la guía' % p['n']]],
            [['preg', p['pregunta']]],
        ]
        hc = self.parrafos(cab, x0, y, x1 - x0, 'n', 'cab-' + pid, '#FFFFFF', 6)
        self.caja_rect('cab-' + pid, x0, y, x1 - x0, hc, 'ninguna', 'fila-' + pid, 'cabecera', True)
        for b in p['izq']:
            if b.get('tipo') == 'tema':
                self.temas[b['id']] = pid
        hi, _ = self.columna(p['izq'], x0, x1, y + hc + 26, 'fila-' + pid)
        hi += hc + 26
        hcen, rcen = self.columna(p['centro'], self.col['centro'][0], self.col['centro'][1], y,
                                  'fila-' + pid, sep=44)
        hder, _ = self.columna(p['der'], self.col['der'][0], self.col['der'][1], y, 'fila-' + pid)
        h = max(hi, hcen, hder)
        self.encadenar(rcen)
        return h, rcen

    def fila_de_zona(self, z, y):
        """Una zona aparte: cabecera (título, id y pregunta que abre) y las tres
        columnas de un paso. No entra en self.pasos ni en el descenso."""
        zid = z['id']
        self.ids_def.add(zid)
        x0, x1 = self.col['izq']
        cab = [
            [['paso', z['titulo']]],
            [['id', z['sub']]],
            [['preg', z['pregunta']]],
        ]
        hc = self.parrafos(cab, x0, y, x1 - x0, 'n', 'cab-' + zid, '#FFFFFF', 6)
        self.caja_rect('cab-' + zid, x0, y, x1 - x0, hc, 'ninguna', 'fila-' + zid, 'cabecera', True)
        for b in z['izq']:
            if b.get('tipo') == 'tema':
                self.temas_zona[b['id']] = zid
        hi, _ = self.columna(z['izq'], x0, x1, y + hc + 26, 'fila-' + zid)
        hi += hc + 26
        hcen, rcen = self.columna(z['centro'], self.col['centro'][0], self.col['centro'][1], y,
                                  'fila-' + zid, sep=44)
        hder, _ = self.columna(z['der'], self.col['der'][0], self.col['der'][1], y, 'fila-' + zid)
        self.encadenar(rcen)
        return max(hi, hcen, hder)

    def encadenar(self, rs):
        for a, b in zip(rs, rs[1:]):
            if a.get('pasante') and a['tipo'] == 'fila' and not a.get('sigue'):
                continue
            self.flecha_vertical(a, b)

    def flecha_vertical(self, a, b):
        cx = self.col['centro'][0] + (self.col['centro'][1] - self.col['centro'][0]) / 2
        y0 = a['y'] + a['h']
        y1 = b['y']
        self.lineas.append({'pts': [(cx, y0), (cx, y1)], 'flecha': b['tipo'] != 'fila',
                            'de': a['id'], 'a': b['id']})

    def maquetar(self):
        d = self.d
        W = d['lienzo']['ancho']
        m = d['lienzo']['margen']
        y = m
        # título y arco
        y += self.parrafos([[['titulo', d['titulo']]]], m, y, W - 2 * m, 'titulo', 'cabecera', '#FFFFFF')
        y += 10
        y += self.parrafos([[['arco', d['arco']]]], m, y, W - 2 * m, 'arco', 'cabecera', '#FFFFFF')
        self.caja_rect('cabecera', m, m, W - 2 * m, y - m, 'ninguna', 'lienzo', 'cabecera', True)
        y += 40
        # banda de entrada: notas de lectura
        hs = []
        for clave in ('izq', 'centro', 'der'):
            x0, x1 = self.col[clave]
            hs.append(self.columna(d['entrada'][clave], x0, x1, y, 'entrada')[0])
        y += max(hs) + 50
        filas = []
        rgap = d['lienzo'].get('entre_pasos', 110)
        for i, p in enumerate(d['pasos']):
            # filete que separa los pasos
            self.lineas.append({'pts': [(m, y), (W - m, y)], 'flecha': False, 'filete': True,
                                'de': 'lienzo', 'a': 'lienzo', 'color': '#9E9E9E', 'grosor': 1.5})
            ytop = y + rgap / 2
            h, rcen = self.fila_de_paso(p, ytop, i)
            self.caja_rect('fila-' + p['id'], m, ytop, W - 2 * m, h, 'ninguna', 'lienzo', 'fila', True)
            filas.append((p['id'], ytop, h, rcen))
            y = ytop + h + rgap / 2
        # unión entre pasos (la columna del centro baja de un paso al siguiente)
        for (pa, ya, ha, ra), (pb, yb, hb, rb) in zip(filas, filas[1:]):
            self.flecha_vertical(ra[-1], rb[0])
        # el ciclo que se realimenta
        bu = d['bucle']
        self.lineas.append({'pts': [(m, y), (W - m, y)], 'flecha': False, 'filete': True,
                            'de': 'lienzo', 'a': 'lienzo', 'color': '#9E9E9E', 'grosor': 1.5})
        y += 60
        cx0, cx1 = self.col['centro']
        hm, rm = self.bloque(bu['caja'], cx0, y, cx1 - cx0, 'bucle')
        self.flecha_vertical(filas[-1][3][-1], rm)
        ym = y + min(hm / 2, 46)
        xb = d['lienzo']['bucle_x']
        # entra al paso destino por la columna del centro, en el hueco de arriba de su fila
        destino = [f for f in filas if f[0] == bu['vuelve_a']][0]
        yent = destino[1] - 22
        cx = cx0 + (cx1 - cx0) / 2
        self.lineas.append({'pts': [(cx1, ym), (xb, ym), (xb, yent), (cx + 3, yent)], 'flecha': True,
                            'de': rm['id'], 'a': destino[3][0]['id'], 'bucle': True, 'grosor': 2.5})
        dx0, dx1 = self.col['der']
        ht, _ = self.columna(bu['texto'], dx0, dx1, ym + 26, 'bucle')
        hz, _ = self.columna(bu.get('izq', []), self.col['izq'][0], self.col['izq'][1], y, 'bucle')
        hb = max(hm, ym + 26 + ht - y, hz)
        self.caja_rect('bucle', m, y, W - 2 * m, hb, 'ninguna', 'lienzo', 'bucle', True)
        y += hb + 50
        # 2.1: zonas aparte, con la forma de un paso pero sin número
        # ni lugar en el descenso (la del ecosistema de IA local, T-N12.3.5 y .6)
        for z in d.get('zonas', []):
            self.lineas.append({'pts': [(m, y), (W - m, y)], 'flecha': False, 'filete': True,
                                'de': 'lienzo', 'a': 'lienzo', 'color': '#9E9E9E', 'grosor': 1.5})
            ytop = y + rgap / 2
            h = self.fila_de_zona(z, ytop)
            self.caja_rect('fila-' + z['id'], m, ytop, W - 2 * m, h, 'ninguna', 'lienzo', 'fila', True)
            y = ytop + h + rgap / 2
        self.lineas.append({'pts': [(m, y), (W - m, y)], 'flecha': False, 'filete': True,
                            'de': 'lienzo', 'a': 'lienzo', 'color': '#9E9E9E', 'grosor': 1.5})
        y += 50
        hs = []
        for clave in ('izq', 'centro', 'der'):
            x0, x1 = self.col[clave]
            hs.append(self.columna(d['cierre'][clave], x0, x1, y, 'cierre')[0])
        y += max(hs) + m
        self.alto = int(y)
        self.ancho = W
        return self


# ---------------------------------------------------------------------------
# Dibujo
# ---------------------------------------------------------------------------
def f2(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


def svg(pz):
    o = []
    W, H = pz.ancho, pz.alto
    o.append('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H))
    o.append('<title>%s</title>' % escape(pz.d['titulo']))
    o.append('<defs><marker id="pf" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" '
             'orient="auto-start-reverse" markerUnits="strokeWidth"><path d="M0,0 L10,5 L0,10 z" fill="#333333"/></marker></defs>')
    o.append('<rect x="0" y="0" width="%d" height="%d" fill="#FFFFFF"/>' % (W, H))
    for r in pz.rects:
        if not r['visible']:
            continue
        c = pz.cajas
        if r.get('barra'):
            o.append('<rect x="%s" y="%s" width="5" height="%s" fill="%s"/>' % (
                f2(r['x']), f2(r['y']), f2(r['h']), r['barra']))
            if r['fill'] == 'none' and r['stroke'] == 'none':
                continue
        attrs = 'x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"' % (
            f2(r['x']), f2(r['y']), f2(r['w']), f2(r['h']), r['rx'], r['fill'])
        if r['stroke'] != 'none':
            attrs += ' stroke="%s" stroke-width="1.6"' % r['stroke']
            if r.get('dash'):
                attrs += ' stroke-dasharray="%s"' % r['dash']
        o.append('<rect %s/>' % attrs)
    for l in pz.lineas:
        pts = ' '.join('%s,%s' % (f2(a), f2(b)) for a, b in l['pts'])
        col = l.get('color', '#333333')
        g = l.get('grosor', 2)
        extra = ''
        if l.get('dash'):
            extra += ' stroke-dasharray="%s"' % l['dash']
        if l.get('flecha'):
            extra += ' marker-end="url(#pf)"'
        o.append('<polyline points="%s" fill="none" stroke="%s" stroke-width="%s"%s/>' % (pts, col, g, extra))
    for t in pz.textos:
        partes = []
        for est, txt in t['runs']:
            fam, peso, px, color = pz.estilo(est)
            partes.append('<tspan font-family="%s" font-size="%s" fill="%s"%s>%s</tspan>' % (
                FAMILIA[fam], px, color, ' font-weight="bold"' if peso == 'b' else '', escape(txt)))
        o.append('<text x="%s" y="%s" xml:space="preserve">%s</text>' % (f2(t['x']), f2(t['y']), ''.join(partes)))
    o.append('</svg>')
    return '\n'.join(o) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as fh:
        return json.load(fh)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).maquetar()


def main():
    pz = maquetar()
    with open(SVG, 'w', encoding='utf-8') as fh:
        fh.write(svg(pz))
    print('LG-06.svg: %d x %d px · %d cajas · %d renglones · %d trazos' % (
        pz.ancho, pz.alto, sum(1 for r in pz.rects if r['visible']), len(pz.textos), len(pz.lineas)))


if __name__ == '__main__':
    sys.exit(main())
