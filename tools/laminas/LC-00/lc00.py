#!/usr/bin/env python3
"""LC-00 · compositor de la lámina del conjunto.

Lee ../LC-00.def.json y escribe ../LC-00.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/lc00.py            (desde la carpeta LC-00-Conjunto)

El verificador (verificar_lc00.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
"""
import json
import math
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), '02-Mapa-Conceptual')
DEF = os.path.join(RAIZ, 'LC-00.def.json')
SVG = os.path.join(RAIZ, 'LC-00.svg')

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
# Definición, paleta y tipos
# ---------------------------------------------------------------------------
class Lamina:
    def __init__(self, d):
        self.d = d
        self.paleta = d['paleta']
        self.niveles = d['niveles']
        self.tipos = d['tipos']
        self.ids = {}
        self.textos = []      # cada renglón dibujado, con su caja y su fondo
        self.formas = []      # cajas dibujadas: id, rect, padre, sobre
        self.trazos = []      # conexiones resueltas
        self.decos = []       # decoraciones internas dibujadas: (id del nodo, rect); las llena Dibujo

    def color(self, c):
        if c is None:
            return None
        return self.paleta.get(c, c)

    def prop(self, n, k, defecto=None):
        if k in n:
            return n[k]
        t = self.tipos.get(n.get('tipo', 'grupo'), {})
        return t.get(k, defecto)

    def estilo_texto(self, n):
        base = {'n': 'T5', 'peso': 'r', 'fam': 'sans', 'color': 'tinta', 'align': 'start'}
        base.update(self.tipos.get(n.get('tipo', 'grupo'), {}).get('txt', {}))
        base.update(n.get('txt', {}))
        return base

    # ---------------------------------------------------------------- texto
    def runs(self, parrafo, est):
        """Un párrafo es un str (con `código` y **negrita**), un dict con 't'
        y estilo propio, o una lista de corridas."""
        if isinstance(parrafo, dict):
            e = dict(est)
            e.update({k: v for k, v in parrafo.items() if k != 't'})
            return self.runs(parrafo['t'], e)
        if isinstance(parrafo, list):
            out = []
            for r in parrafo:
                out += self.runs(r, est)
            return out
        out = []
        for i, trozo in enumerate(re.split(r'(`[^`]*`|\*\*[^*]*\*\*)', parrafo)):
            if not trozo:
                continue
            e = dict(est)
            if trozo.startswith('`'):
                e['fam'] = 'mono'
                trozo = trozo[1:-1]
            elif trozo.startswith('**'):
                e['peso'] = 'b'
                trozo = trozo[2:-2]
            out.append((trozo, e))
        return out

    def partir(self, parrafo, est, ancho):
        """Devuelve renglones: [(segmentos, ancho, alto_px)]."""
        fichas = []
        for t, e in self.runs(parrafo, est):
            for f in re.findall(r'\n|[^\S\n]+|[^\s]+', t):
                fichas.append((f, e))
        renglones, seg, w, pend = [], [], 0.0, []

        def px(e):
            return self.niveles[e['n']]

        def cerrar():
            nonlocal seg, w
            if seg:
                alto = max(px(e) for _, e in seg)
            else:
                alto = px(est)
            renglones.append((seg, w, alto))
            seg, w = [], 0.0

        for f, e in fichas:
            if f == '\n':
                cerrar()
                pend = []
                continue
            if f.isspace():
                pend.append((' ', e))
                continue
            wf = ancho_texto(f, e['fam'], e['peso'], px(e))
            wp = sum(ancho_texto(s, ee['fam'], ee['peso'], px(ee)) for s, ee in pend)
            if seg and w + wp + wf > ancho:
                cerrar()
                pend = []
                wp = 0
            seg += (pend if seg else []) + [(f, e)]
            w += (wp if len(seg) > 1 else 0) + wf
            pend = []
        cerrar()
        # unir segmentos contiguos del mismo estilo
        out = []
        for seg, w, alto in renglones:
            u = []
            for t, e in seg:
                if u and u[-1][1] == e:
                    u[-1] = (u[-1][0] + t, e)
                else:
                    u.append((t, e))
            out.append((u, w, alto))
        return out

    def bloque(self, n, ancho):
        """Renglones del texto propio del nodo, con el espacio entre párrafos."""
        est = self.estilo_texto(n)
        filas = []
        sep = self.prop(n, 'sep', 10)
        for i, p in enumerate(n.get('texto', [])):
            e = dict(est)
            if isinstance(p, dict):
                e.update({k: v for k, v in p.items() if k not in ('t',)})
            rr = self.partir(p, est, ancho)
            for j, (seg, w, alto) in enumerate(rr):
                filas.append({'seg': seg, 'w': w, 'alto': alto, 'align': e.get('align', 'start'),
                              'sep': sep if (i > 0 and j == 0) else 0})
        return filas

    def alto_bloque(self, filas):
        return sum(f['alto'] * INTERLINEA + f['sep'] for f in filas)

    # ------------------------------------------------------------- medidas
    def caja_interior(self, n, r):
        pad = self.prop(n, 'pad', 0)
        x0, y0, x1, y1 = r
        return (x0 + pad + self.prop(n, 'sangria', 0), y0 + pad + self.prop(n, 'cabeza', 0),
                x1 - pad - self.prop(n, 'sangria_der', 0), y1 - pad - self.prop(n, 'pie', 0))

    def medir(self, n, W):
        if 'alto' in n:
            return n['alto']
        pad = self.prop(n, 'pad', 0)
        iw = W - 2 * pad - self.prop(n, 'sangria', 0) - self.prop(n, 'sangria_der', 0)
        ht = self.alto_bloque(self.bloque(n, iw)) if n.get('texto') else 0
        hc = self.alto_hijos(n, W - 2 * pad - self.prop(n, 'sangria_hijos', 0))
        gap = self.prop(n, 'gap', 12)
        h = 2 * pad + self.prop(n, 'cabeza', 0) + self.prop(n, 'pie', 0) + ht + (gap if ht and hc else 0) + hc
        return max(h, self.prop(n, 'min_alto', 0))

    def flujo(self, n):
        return [h for h in n.get('hijos', []) if 'rect' not in h and 'rel' not in h]

    def rect_fijo(self, n, h):
        if 'rect' in h:
            return tuple(self.valor(v) for v in h['rect'])
        q = h['rel']
        x0, y0, x1, y1 = n['_r']
        bx = x1 if q['esquina'][1] == 'd' else x0
        by = y0 if q['esquina'][0] == 's' else y1
        return (bx + q['dx'], by + q['dy'], bx + q['dx'] + q['w'], by + q['dy'] + q['h'])

    def anchos_fila(self, n, W, hijos):
        gap = self.prop(n, 'gap', 12)
        fijos = sum(h['ancho'] for h in hijos if 'ancho' in h)
        pesos = sum(h.get('peso', 1) for h in hijos if 'ancho' not in h) or 1
        resto = W - fijos - gap * (len(hijos) - 1)
        return [h['ancho'] if 'ancho' in h else resto * h.get('peso', 1) / pesos for h in hijos]

    def alto_hijos(self, n, W):
        hijos = self.flujo(n)
        if not hijos:
            return 0
        disp = self.prop(n, 'disp', 'pila')
        gap = self.prop(n, 'gap', 12)
        if disp == 'fila':
            return max(self.medir(h, w) for h, w in zip(hijos, self.anchos_fila(n, W, hijos)))
        if disp == 'grilla':
            k = self.prop(n, 'cols', 2)
            w = (W - gap * (k - 1)) / k
            filas = [hijos[i:i + k] for i in range(0, len(hijos), k)]
            return sum(max(self.medir(h, w) for h in f) for f in filas) + gap * (len(filas) - 1)
        # en una pila, un hijo puede pedir otra separación arriba de él (`gap_antes`)
        return sum(self.medir(h, W) for h in hijos) + sum(h.get('gap_antes', gap) for h in hijos[1:])

    # ---------------------------------------------------------- colocación
    def fondo(self, n, heredado):
        f = self.color(self.prop(n, 'fill'))
        return f if f and f != 'none' else heredado

    def colocar(self, n, r, padre=None, fondo_padre=None):
        n['_r'] = [round(v, 1) for v in r]
        if n.get('id'):
            if n['id'] in self.ids:
                raise SystemExit('id repetido: ' + n['id'])
            self.ids[n['id']] = n
        fondo = self.fondo(n, fondo_padre)
        n['_fondo'] = fondo
        self.formas.append(n)
        n['_padre'] = padre
        x0, y0, x1, y1 = self.caja_interior(n, r)
        filas = self.bloque(n, x1 - x0) if n.get('texto') else []
        ht = self.alto_bloque(filas)
        hijos = self.flujo(n)
        gap = self.prop(n, 'gap', 12)
        y = y0
        if filas and not hijos and self.prop(n, 'valign', 'top') == 'middle':
            y = y0 + max(0, (y1 - y0 - ht) / 2)
        caja_txt = (x0, y0, x1, y1)
        for f in filas:
            y += f['sep']
            alto = f['alto'] * INTERLINEA
            if f['align'] == 'middle':
                xa = (x0 + x1) / 2
                xi = xa - f['w'] / 2
            elif f['align'] == 'end':
                xa = x1
                xi = x1 - f['w']
            else:
                xa = xi = x0
            self.textos.append({'nodo': n.get('id') or n.get('_ruta', '?'), 'seg': f['seg'], 'x': xa,
                                'base': y + (alto - f['alto'] * 1.164) / 2 + f['alto'] * 0.928,
                                'anchor': f['align'], 'caja_txt': [xi, y, xi + f['w'], y + alto],
                                'limite': caja_txt, 'fondo': fondo, 'rot': 0})
            y += alto
        # decoraciones con texto propio (insignias, códigos, rombos)
        self.texto_deco(n, fondo)
        if not hijos:
            for h in n.get('hijos', []):
                self.colocar(h, self.rect_fijo(n, h), n, fondo)
            return
        pad = self.prop(n, 'pad', 0)
        ax0 = r[0] + pad + self.prop(n, 'sangria_hijos', 0)
        ax1 = r[2] - pad
        ay0 = (y + gap) if filas else y0
        ay1 = r[3] - pad - self.prop(n, 'pie', 0)
        disp = self.prop(n, 'disp', 'pila')
        W = ax1 - ax0
        if disp == 'fila':
            xs = ax0
            for h, w in zip(hijos, self.anchos_fila(n, W, hijos)):
                hh = (ay1 - ay0) if self.prop(n, 'igualar', True) else self.medir(h, w)
                dy = (ay1 - ay0 - hh) / 2 if self.prop(n, 'centrar', False) else 0
                self.colocar(h, (xs, ay0 + dy, xs + w, ay0 + dy + hh), n, fondo)
                xs += w + gap
        elif disp == 'grilla':
            k = self.prop(n, 'cols', 2)
            w = (W - gap * (k - 1)) / k
            yy = ay0
            for i in range(0, len(hijos), k):
                fila = hijos[i:i + k]
                hh = max(self.medir(h, w) for h in fila)
                for j, h in enumerate(fila):
                    self.colocar(h, (ax0 + j * (w + gap), yy, ax0 + j * (w + gap) + w, yy + hh), n, fondo)
                yy += hh + gap
        else:
            altos = [self.medir(h, W) for h in hijos]
            libre = (ay1 - ay0) - sum(a for a, h in zip(altos, hijos) if not h.get('estirar')) \
                - sum(h.get('gap_antes', gap) for h in hijos[1:])
            yy = ay0
            for i, (h, a) in enumerate(zip(hijos, altos)):
                if h.get('estirar'):
                    a = libre
                if i:
                    yy += h.get('gap_antes', gap)
                self.colocar(h, (ax0, yy, ax1, yy + a), n, fondo)
                yy += a
        for h in n.get('hijos', []):
            if 'rect' in h or 'rel' in h:
                self.colocar(h, self.rect_fijo(n, h), n, fondo)

    def nuevo_texto(self, n, t, x, ymid, nivel, peso, fam, color, limite, fondo, anchor='middle', rot=0,
                    solo_cifras=False):
        px = self.niveles[nivel]
        e = {'n': nivel, 'peso': peso, 'fam': fam, 'color': color}
        w = ancho_texto(t, fam, peso, px)
        alto = px * INTERLINEA
        caja_alto = px * 0.73 if solo_cifras else alto   # cifras y mayúsculas: altura de versal
        xi = x - w / 2 if anchor == 'middle' else x
        self.textos.append({'nodo': n.get('id', '?'), 'seg': [(t, e)], 'x': x,
                            'base': (ymid + px * 0.365) if solo_cifras else (ymid - alto / 2 + (alto - px * 1.164) / 2 + px * 0.928),
                            'anchor': anchor, 'caja_txt': [xi, ymid - caja_alto / 2, xi + w, ymid + caja_alto / 2],
                            'limite': limite, 'fondo': fondo, 'rot': rot, 'cx': x, 'cy': ymid, 'deco': True})

    def texto_deco(self, n, fondo):
        tipo = n.get('tipo')
        x0, y0, x1, y1 = n['_r']
        if tipo == 'cabecera' and 'numero' in n:
            r = 80
            cx, cy = x0 + r, y0 + r
            lim = (cx - r * 0.75, cy - r * 0.75, cx + r * 0.75, cy + r * 0.75)
            self.nuevo_texto(n, str(n['numero']), cx, cy, 'TN', 'b', 'sans', 'blanco', lim, self.color('tinta'),
                             solo_cifras=True)
        if tipo == 'etiqueta21':
            cx, cy, rw, rh = self.rombo(n)
            # rectángulo inscripto en el rombo a la altura de la cifra (0,73 em)
            hc = self.niveles['T5'] * 0.73 / 2
            mw = rw / 2 * (1 - hc / (rh / 2)) - 3
            lim = (cx - mw, cy - hc - 1, cx + mw, cy + hc + 1)
            self.nuevo_texto(n, '2.1', cx, cy, 'T5', 'b', 'cond', 'tinta', lim, self.color('amarillo'),
                             solo_cifras=True)
        if tipo == 'icono' and n.get('icono') == 'servicio':
            cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
            self.nuevo_texto(n, n.get('rotulo', 'N6'), cx, cy, 'T5', 'b', 'cond', 'blanco',
                             (x0, y0, x1, y1), self.color('parador'), solo_cifras=True)
        if tipo == 'senal':
            d = self.prop(n, 'diametro', 130)
            cx, cy = x0 + self.prop(n, 'pad', 0) + d / 2, y0 + self.prop(n, 'pad', 0) + d / 2
            lim = (cx - d * 0.42, cy - d * 0.3, cx + d * 0.42, cy + d * 0.3)
            self.nuevo_texto(n, n['codigo'], cx, cy, 'T4', 'b', 'cond', 'tinta', lim, '#FFFFFF')
        if tipo == 'foco':
            cx, cy = x0 + 12 + 37, (y0 + y1) / 2
            self.nuevo_texto(n, n['letra'], cx, cy, 'T3', 'b', 'sans', 'blanco', (cx - 34, cy - 36, cx + 34, cy + 36),
                             self.color('tinta'), solo_cifras=True)
        if tipo == 'vertical':
            t = n['rotulo']
            cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
            self.nuevo_texto(n, t, cx, cy, n.get('nivel', 'T5'), n.get('peso', 'r'), n.get('fam', 'sans'),
                             n.get('color', 'tinta'), (x0, y0, x1, y1), fondo, rot=-90)

    def rombo(self, n):
        """Centro y tamaño del rombo «2.1» de una etiqueta (lo usan el texto y el dibujo)."""
        x0, y0, x1, y1 = n['_r']
        rw, rh = self.prop(n, 'rombo_w', 130), self.prop(n, 'rombo_h', 90)
        cx = x0 + self.prop(n, 'pad', 0) + self.prop(n, 'rombo_dx', 65)
        cy = y0 + min((y1 - y0) / 2, 60)
        return cx, cy, rw, rh

    def puertos(self, c):
        """Puertos de una conexión: [(x, y, radio exterior)] en sus dos extremos."""
        est = self.d['trazos'][c['estilo']]
        if not est.get('puertos'):
            return []
        r = est.get('puerto_r', 18) + est.get('puerto_sw', 5) / 2
        return [(x, y, r) for x, y in (c['_p'][0], c['_p'][-1])]

    # ------------------------------------------------------------ expresión
    def valor(self, v):
        if isinstance(v, (int, float)):
            return float(v)
        m = re.fullmatch(r'\s*([A-Za-z0-9_\-]+)\.(x0|y0|x1|y1|cx|cy)\s*(?:([+\-])\s*([0-9.]+))?\s*', v)
        if not m:
            raise SystemExit('expresión no válida: ' + v)
        nid, attr, sig, num = m.groups()
        if nid not in self.ids:
            raise SystemExit('expresión a un id que no existe: ' + v)
        x0, y0, x1, y1 = self.ids[nid]['_r']
        base = {'x0': x0, 'y0': y0, 'x1': x1, 'y1': y1, 'cx': (x0 + x1) / 2, 'cy': (y0 + y1) / 2}[attr]
        if sig:
            base += float(num) * (1 if sig == '+' else -1)
        return base

    def resolver_conexiones(self):
        for c in self.d.get('conexiones', []):
            c['_p'] = [(self.valor(x), self.valor(y)) for x, y in c['puntos']]
            self.trazos.append(c)
        for cad in self.d.get('cadenas', []):
            ids = cad['ids']
            for a, b in zip(ids, ids[1:]):
                ra, rb = self.ids[a]['_r'], self.ids[b]['_r']
                x = (ra[0] + ra[2]) / 2
                self.trazos.append({'id': '%s>%s' % (a, b), 'de': a, 'a': b, 'estilo': cad['estilo'],
                                    '_p': [(x, ra[3]), (x, rb[1])]})

    def componer(self):
        for z in self.d['zonas']:
            self.colocar(z, z['rect'], None, self.color(self.d['lienzo']['fondo']))
        self.resolver_conexiones()
        return self


# ---------------------------------------------------------------------------
# Dibujo
# ---------------------------------------------------------------------------
def f2(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


class Dibujo:
    def __init__(self, L):
        self.L = L
        self.o = []

    def c(self, k):
        return self.L.color(k)

    def deco(self, n, r):
        """Anota una decoración interna (no debe cruzar el texto de su nodo)."""
        self.L.decos.append((n.get('id', '?'), tuple(r)))

    def rect(self, r, fill, stroke=None, sw=0, rx=0, dash=None, extra=''):
        x0, y0, x1, y1 = r
        s = '<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"' % (
            f2(x0), f2(y0), f2(x1 - x0), f2(y1 - y0), f2(rx), fill or 'none')
        if stroke and sw:
            s += ' stroke="%s" stroke-width="%s"' % (stroke, f2(sw))
        if dash:
            s += ' stroke-dasharray="%s"' % dash
        self.o.append(s + extra + '/>')

    def nodo(self, n):
        L = self.L
        tipo = n.get('tipo', 'grupo')
        r = n['_r']
        x0, y0, x1, y1 = r
        fill = self.c(L.prop(n, 'fill'))
        stroke = self.c(L.prop(n, 'stroke'))
        sw = L.prop(n, 'sw', 0)
        rx = L.prop(n, 'rx', 0)
        dash = L.prop(n, 'dash')
        g = getattr(self, 'd_' + tipo.replace('-', '_'), None)
        if g:
            g(n, r, fill, stroke, sw, rx, dash)
        elif fill or (stroke and sw):
            self.rect(r, fill, stroke, sw, rx, dash)
        for h in n.get('hijos', []):
            self.nodo(h)

    # ---------------------------------------------------- formas por tipo
    def d_ciudad(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, None, 0, rx)
        carril = n.get('carril')
        if carril:
            pat = 'url(#rayaB)' if carril == 'B' else 'url(#puntosC)'
            self.o.append('<path d="M%s %s h24 v%s h-24 a%s %s 0 0 1 0 0 Z" fill="%s"/>' % (
                f2(x0 + sw / 2), f2(y0 + rx), f2(y1 - y0 - 2 * rx), 0, 0, pat))
            self.rect((x0 + sw / 2, y0 + rx * 0.6, x0 + sw / 2 + 24, y1 - rx * 0.6), pat)
        if n.get('obra'):
            self.rect((x0 + 6, y0 + 6, x1 - 6, y0 + 46), 'url(#obra)', None, 0, 0,
                      extra=' clip-path="none"')
        self.rect(r, 'none', stroke, sw, rx, '36 20' if n.get('obra') else dash)

    def d_cabecera(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        if 'numero' in n:
            self.o.append('<circle cx="%s" cy="%s" r="80" fill="%s"/>' % (f2(x0 + 80), f2(y0 + 80), self.c('tinta')))
            self.deco(n, (x0, y0, x0 + 160, y0 + 160))

    def d_cartel(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        poste = self.L.prop(n, 'pie', 0)
        if poste:
            self.rect((x0 + 50, y1 - poste - 4, x0 + 70, y1), self.c('poste'))
            self.deco(n, (x0 + 50, y1 - poste, x0 + 70, y1))
        self.rect((x0, y0, x1, y1 - poste), fill, stroke, sw, rx)
        self.rect((x0 + 8, y0 + 8, x1 - 8, y1 - poste - 8), 'none', '#FFFFFF', 3, max(rx - 6, 2))

    def d_etiqueta21(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        cx, cy, rw, rh = self.L.rombo(n)
        self.o.append('<path d="M%s %s L%s %s L%s %s L%s %s Z" fill="%s" stroke="%s" stroke-width="3"/>' % (
            f2(cx - rw / 2), f2(cy), f2(cx), f2(cy - rh / 2), f2(cx + rw / 2), f2(cy), f2(cx), f2(cy + rh / 2),
            self.c('amarillo'), self.c('tinta')))
        self.deco(n, (cx - rw / 2, cy - rh / 2, cx + rw / 2, cy + rh / 2))

    def d_monumento(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        bx, by = x0 + p + 4, y0 + p
        self.o.append('<path d="M%s %s l14 -96 h12 l14 96 Z M%s %s h52 v12 h-52 Z" fill="%s"/>' % (
            f2(bx + 6), f2(by + 104), f2(bx), f2(by + 104), self.c('ia')))

    def d_puerta(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        bx, by = x0 + p, y0 + (y1 - y0) / 2 - 36
        t = self.c('tinta')
        self.o.append('<rect x="%s" y="%s" width="12" height="72" fill="%s"/>' % (f2(bx), f2(by), t))
        self.o.append('<rect x="%s" y="%s" width="12" height="72" fill="%s"/>' % (f2(bx + 58), f2(by), t))
        self.o.append('<rect x="%s" y="%s" width="70" height="14" fill="url(#barrera)" stroke="%s" stroke-width="2"/>' % (
            f2(bx), f2(by + 14), t))

    def d_placa_id(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        bx, by = x0 + p, (y0 + y1) / 2 + 30
        self.o.append('<path d="M%s %s a50 50 0 0 1 100 0" fill="none" stroke="%s" stroke-width="8"/>' % (
            f2(bx), f2(by), self.c('secundario')))
        self.o.append('<path d="M%s %s h110" stroke="%s" stroke-width="8"/>' % (f2(bx - 5), f2(by - 50), self.c('secundario')))
        for i, col in enumerate(('carrilB', 'carrilC')):
            self.o.append('<rect x="%s" y="%s" width="100" height="10" fill="%s"/>' % (
                f2(bx), f2(by + 6 + i * 14), self.c(col)))

    def d_senal(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        d = self.L.prop(n, 'diametro', 130)
        p = self.L.prop(n, 'pad', 0)
        cx, cy = x0 + p + d / 2, y0 + p + d / 2
        self.rect((cx - 8, cy, cx + 8, y1 - 6), self.c('poste'))
        self.o.append('<circle cx="%s" cy="%s" r="%s" fill="#FFFFFF" stroke="%s" stroke-width="6"/>' % (
            f2(cx), f2(cy), f2(d / 2 - 3), self.c('senalE')))
        self.deco(n, (cx - d / 2, cy - d / 2, cx + d / 2, y1 - 6))

    def d_peaje(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        cab = self.L.prop(n, 'cabeza', 0)
        self.rect((x0, y0 + cab - 10, x1, y1), fill, stroke, sw, rx)
        # casilla y barrera
        bx = x0 + 30
        t = self.c('tinta')
        self.o.append('<path d="M%s %s h110 v-70 l-55 -26 l-55 26 Z" fill="%s" stroke="%s" stroke-width="4"/>' % (
            f2(bx), f2(y0 + cab - 10), self.c('ciudad'), t))
        self.o.append('<rect x="%s" y="%s" width="40" height="30" fill="#FFFFFF" stroke="%s" stroke-width="3"/>' % (
            f2(bx + 35), f2(y0 + cab - 70), t))
        self.o.append('<rect x="%s" y="%s" width="%s" height="18" fill="url(#barrera)" stroke="%s" stroke-width="2"/>' % (
            f2(bx + 110), f2(y0 + cab - 60), f2(min(200, x1 - bx - 130)), t))

    def d_mojon(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        w = x1 - x0
        self.o.append('<path d="M%s %s V%s A%s %s 0 0 1 %s %s V%s Z" fill="#FFFFFF" stroke="%s" stroke-width="5"/>' % (
            f2(x0), f2(y1), f2(y0 + w / 2), f2(w / 2), f2(w / 2), f2(x1), f2(y0 + w / 2), f2(y1), self.c('tinta')))
        # franja de la base: gris secundario, debajo del texto (el rojo sugería la RL-1)
        fr = self.L.prop(n, 'franja', [14, 5])
        self.rect((x0 + 10, y1 - fr[0], x1 - 10, y1 - fr[1]), self.c(self.L.prop(n, 'franja_color', 'secundario')))
        self.deco(n, (x0 + 10, y1 - fr[0], x1 - 10, y1 - fr[1]))

    def d_calzada(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, self.c('asfalto'), None, 0, 10)
        cy = (y0 + y1) / 2
        self.o.append('<path d="M%s %s H%s" stroke="#FFFFFF" stroke-width="10" stroke-dasharray="60 40"/>' % (
            f2(x0 + 20), f2(cy), f2(x1 - 20)))
        self.o.append('<path d="M%s %s H%s M%s %s H%s" stroke="#FFFFFF" stroke-width="5"/>' % (
            f2(x0 + 10), f2(y0 + 12), f2(x1 - 10), f2(x0 + 10), f2(y1 - 12), f2(x1 - 10)))

    def d_arco(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        ybase = y1 - 6
        self.o.append('<path d="M%s %s V%s H%s V%s" fill="none" stroke="%s" stroke-width="6"/>' % (
            f2(x0 + 70), f2(ybase), f2(y0 + 30), f2(x1 - 70), f2(ybase), self.c('secundario')))

    def d_puente(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        yb = y1 - 30
        s = self.c('secundario')
        self.o.append('<path d="M%s %s Q%s %s %s %s" fill="none" stroke="%s" stroke-width="8"/>' % (
            f2(x0 + 10), f2(yb), f2((x0 + x1) / 2), f2(y1 - 190), f2(x1 - 10), f2(yb), s))
        self.o.append('<path d="M%s %s H%s" stroke="%s" stroke-width="10"/>' % (f2(x0), f2(yb), f2(x1), s))
        for i in range(1, 6):
            x = x0 + (x1 - x0) * i / 6
            t = (x - x0) / (x1 - x0)
            yq = (1 - t) ** 2 * yb + 2 * t * (1 - t) * (y1 - 190) + t ** 2 * yb
            self.o.append('<path d="M%s %s V%s" stroke="%s" stroke-width="5"/>' % (f2(x), f2(yq), f2(yb), s))

    def d_nodo(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.o.append('<circle cx="%s" cy="%s" r="%s" fill="%s" stroke="%s" stroke-width="6"/>' % (
            f2((x0 + x1) / 2), f2((y0 + y1) / 2), f2((x1 - x0) / 2 - 3), fill, stroke))

    def d_rotonda(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        cx, cy, rr = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2
        s = self.c('preg')
        self.o.append('<circle cx="%s" cy="%s" r="%s" fill="%s"/>' % (f2(cx), f2(cy), f2(rr), s))
        self.o.append('<circle cx="%s" cy="%s" r="%s" fill="none" stroke="#FFFFFF" stroke-width="10"/>' % (
            f2(cx), f2(cy), f2(rr * 0.55)))
        for a in (0, 120, 240):
            ang = math.radians(a)
            px_, py_ = cx + rr * 0.55 * math.cos(ang), cy + rr * 0.55 * math.sin(ang)
            self.o.append('<path d="M%s %s l%s %s" stroke="#FFFFFF" stroke-width="10" stroke-linecap="round"/>' % (
                f2(px_), f2(py_), f2(-24 * math.sin(ang)), f2(24 * math.cos(ang))))

    def d_num(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.o.append('<circle cx="%s" cy="%s" r="%s" fill="%s"/>' % (
            f2((x0 + x1) / 2), f2((y0 + y1) / 2), f2(min(x1 - x0, y1 - y0) / 2), fill))

    def d_info(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        cx, cy = x0 + p + 40, y0 + p + 40
        self.o.append('<circle cx="%s" cy="%s" r="40" fill="%s"/>' % (f2(cx), f2(cy), self.c('rl3')))
        self.o.append('<rect x="%s" y="%s" width="12" height="36" fill="#FFFFFF"/><circle cx="%s" cy="%s" r="7" fill="#FFFFFF"/>' % (
            f2(cx - 6), f2(cy - 8), f2(cx), f2(cy - 22)))

    def d_obrador(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        bx, by = x1 - p - 150, y0 + p
        t = self.c('tinta')
        self.o.append('<path d="M%s %s l75 -50 l75 50 v70 h-150 Z" fill="%s" stroke="%s" stroke-width="5"/>' % (
            f2(bx), f2(by + 60), self.c('amarillo'), t))
        self.o.append('<rect x="%s" y="%s" width="40" height="44" fill="#FFFFFF" stroke="%s" stroke-width="3"/>' % (
            f2(bx + 55), f2(by + 86), t))

    def d_bundle(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        cx, cy = x0 + p + 20, (y0 + y1) / 2 - 8
        self.o.append('<path d="M%s %s L%s %s L%s %s Z" fill="%s"/>' % (
            f2(cx - 14), f2(cy + 6), f2(cx), f2(cy + 28), f2(cx + 14), f2(cy + 6), self.c('rl1')))
        self.o.append('<circle cx="%s" cy="%s" r="17" fill="%s"/>' % (f2(cx), f2(cy), self.c('rl1')))
        self.o.append('<circle cx="%s" cy="%s" r="7" fill="#FFFFFF"/>' % (f2(cx), f2(cy)))

    def d_grilla(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        top = y0 + p + self.L.alto_bloque(self.L.bloque(n, x1 - x0 - 2 * p)) + 6
        hf = (y1 - 14 - top) / 6
        for i in range(6):
            yy = top + i * hf
            self.rect((x0 + 14, yy + 4, x1 - 14, yy + hf - 4), '#F1EFEA' if i % 2 else '#FFFFFF', '#BDB8AE', 2, 4)
            for k in range(3):
                xx = x0 + 34 + k * (x1 - x0 - 60) / 3
                self.rect((xx, yy + hf / 2 - 5, xx + (x1 - x0) / 5, yy + hf / 2 + 5), '#BDB8AE', None, 0, 5)

    def d_burbujas(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        a = x1 - self.L.prop(n, 'sangria_der', 0)
        h = (y1 - y0 - 18) / 2
        self.rect((a, y0 + 6, a + 250, y0 + 6 + h), '#E7E4DD', None, 0, h / 2)
        self.rect((x1 - 260, y0 + 12 + h, x1 - 12, y1 - 6), self.c('iaFondo'), self.c('ia'), 3, h / 2)

    def d_pildoras(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        a = x1 - self.L.prop(n, 'sangria_der', 0)
        w = 120
        for i in range(3):
            xx = a + i * (w + 14)
            self.rect((xx, y0 + 12, xx + w, y1 - 12), '#FFFFFF', self.c('ia'), 3, (y1 - y0 - 24) / 2)

    def d_miniaturas(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        p = self.L.prop(n, 'pad', 0)
        t, ia = self.c('tinta'), self.c('ia')
        for i in range(3):
            bx, by, bw, bh = x0 + p + i * 110, y0 + (y1 - y0) / 2 - 36, 92, 72
            self.rect((bx, by, bx + bw, by + bh), '#FFFFFF', t, 3, 6)
            if i == 0:
                self.rect((bx + 58, by + 4, bx + bw - 4, by + bh - 4), ia)
            elif i == 1:
                self.rect((bx + 4, by + 44, bx + bw - 4, by + bh - 4), ia)
            else:
                self.rect((bx + 4, by + 4, bx + bw - 4, by + bh - 4), ia)

    def d_marco(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        for i, c in enumerate(('#B03A2E', '#E3A33B', '#2D6A4F')):
            self.o.append('<circle cx="%s" cy="%s" r="9" fill="%s"/>' % (f2(x1 - 30 - i * 28), f2(y0 + 22), c))

    def d_pestana(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.o.append(('<path d="M%s %s V%s Q%s %s %s %s H%s L%s %s H%s Q%s %s %s %s V%s Z" fill="%s" '
                       'stroke="%s" stroke-width="%s"/>') % (
            f2(x0), f2(y1), f2(y0 + 34), f2(x0), f2(y0 + 20), f2(x0 + 14), f2(y0 + 20),
            f2(x0 + 30), f2(x0 + 50), f2(y0), f2(min(x0 + 170, x1 - 30)), f2(min(x0 + 190, x1 - 10)),
            f2(y0), f2(min(x0 + 190, x1 - 10)), f2(y0 + 20), f2(y1), fill, stroke, f2(sw)))
        self.o.append('<path d="M%s %s H%s V%s H%s Z" fill="%s" stroke="%s" stroke-width="%s"/>' % (
            f2(x0), f2(y0 + 20), f2(x1), f2(y1), f2(x0), fill, stroke, f2(sw)))

    def d_etapa(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx, dash)
        self.rect((x0, y1 - 22, x1, y1), self.c('asfalto'))
        self.o.append('<path d="M%s %s H%s" stroke="#FFFFFF" stroke-width="5" stroke-dasharray="24 16"/>' % (
            f2(x0 + 8), f2(y1 - 11), f2(x1 - 8)))

    def d_foco(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect(r, fill, stroke, sw, rx)
        self.o.append('<circle cx="%s" cy="%s" r="37" fill="%s"/>' % (f2(x0 + 49), f2((y0 + y1) / 2), self.c('tinta')))

    def d_tema(self, n, r, fill, stroke, sw, rx, dash):
        x0, y0, x1, y1 = r
        self.rect((x0 + 2, y0 + 22, x0 + 14, y0 + 34), self.c('secundario'))

    def d_icono(self, n, r, fill, stroke, sw, rx, dash):
        """Muestra de la leyenda: dibuja el símbolo nombrado en 'icono'."""
        x0, y0, x1, y1 = r
        cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
        k = n['icono']
        c = self.c
        if k == 'ciudad':
            self.rect((x0 + 4, cy - 24, x1 - 4, cy + 24), c('ciudad'), c('ciudadBorde'), 5, 14)
        elif k == 'satelite':
            # la ciudad, a la izquierda, y su satélite, chica, unida por un camino corto
            self.rect((x0 + 2, cy - 24, x0 + 38, cy + 24), c('ciudad'), c('ciudadBorde'), 4, 10)
            self.o.append('<path d="M%s %s H%s" stroke="%s" stroke-width="6"/>' % (
                f2(x0 + 38), f2(cy), f2(x0 + 50), c('ciudadBorde')))
            self.rect((x0 + 50, cy - 13, x1 - 2, cy + 13), c('ciudad'), c('ciudadBorde'), 3, 6)
        elif k == 'parador':
            self.rect((x0 + 4, cy - 24, x1 - 4, cy + 24), c('parador'), None, 0, 8)
        elif k == 'servicio':
            # la insignia como en la red: placa chica con el número del complemento adentro
            self.rect((x0 + 1, y0 + 1, x1 - 1, y1 - 1), c('parador'), c('tinta'), 2, 6)
        elif k == 'cartel':
            self.rect((x0 + 4, cy - 22, x1 - 4, cy + 22), c('preg'), None, 0, 6)
            self.rect((x0 + 9, cy - 17, x1 - 9, cy + 17), 'none', '#FFFFFF', 3, 3)
        elif k == 'etiqueta21':
            self.o.append('<path d="M%s %s L%s %s L%s %s L%s %s Z" fill="%s" stroke="%s" stroke-width="3"/>' % (
                f2(x0 + 4), f2(cy), f2(cx), f2(cy - 26), f2(x1 - 4), f2(cy), f2(cx), f2(cy + 26), c('amarillo'), c('tinta')))
        elif k == 'obra':
            self.rect((x0 + 4, cy - 24, x1 - 4, cy + 24), 'url(#obra)', c('tinta'), 3, 0, '12 6')
        elif k == 'mojon':
            w = 40
            self.o.append('<path d="M%s %s V%s A20 20 0 0 1 %s %s V%s Z" fill="#FFFFFF" stroke="%s" stroke-width="4"/>' % (
                f2(cx - w / 2), f2(cy + 26), f2(cy - 6), f2(cx + w / 2), f2(cy - 6), f2(cy + 26), c('tinta')))
        elif k == 'senal':
            self.o.append('<circle cx="%s" cy="%s" r="25" fill="#FFFFFF" stroke="%s" stroke-width="5"/>' % (
                f2(cx), f2(cy), c('senalE')))
        elif k == 'peaje':
            self.rect((x0 + 6, cy - 22, x0 + 36, cy + 24), c('ciudad'), c('tinta'), 3)
            self.rect((x0 + 36, cy - 10, x1 - 4, cy + 2), 'url(#barrera)', c('tinta'), 2)
        elif k == 'puente':
            self.o.append('<path d="M%s %s Q%s %s %s %s M%s %s H%s" fill="none" stroke="%s" stroke-width="6"/>' % (
                f2(x0 + 4), f2(cy + 18), f2(cx), f2(cy - 40), f2(x1 - 4), f2(cy + 18), f2(x0), f2(cy + 18), f2(x1),
                c('secundario')))
        elif k == 'mismo':
            for dy in (-8, 8):
                self.o.append('<path d="M%s %s H%s" stroke="%s" stroke-width="5"/>' % (f2(x0 + 4), f2(cy + dy), f2(x1 - 4), c('ia')))
        elif k == 'pps':
            self.rect((x0 + 4, cy - 22, x1 - 4, cy + 22), '#FFFFFF', c('rl1'), 3, 22, '8 6')
        elif k == 'info':
            self.o.append('<circle cx="%s" cy="%s" r="24" fill="%s"/>' % (f2(cx), f2(cy), c('rl3')))
            self.o.append('<rect x="%s" y="%s" width="8" height="22" fill="#FFFFFF"/><circle cx="%s" cy="%s" r="5" fill="#FFFFFF"/>' % (
                f2(cx - 4), f2(cy - 4), f2(cx), f2(cy - 13)))
        elif k in ('carrilB', 'carrilC'):
            self.rect(r, 'url(#rayaB)' if k == 'carrilB' else 'url(#puntosC)')
        elif k.startswith('RL-'):
            est = self.L.d['trazos'][k]
            self.o.append('<path d="M%s %s H%s" stroke="%s" stroke-width="14"%s/>' % (
                f2(x0 + 2), f2(cy), f2(x1 - 2), c(est['color']),
                ' stroke-dasharray="%s"' % est['dash'] if est.get('dash') else ''))

    # --------------------------------------------------------------- texto
    def textos(self):
        L = self.L
        for t in L.textos:
            partes = []
            for s, e in t['seg']:
                attrs = 'font-family="%s" font-size="%s" fill="%s"' % (
                    FAMILIA[e['fam']], f2(L.niveles[e['n']]), L.color(e['color']))
                if e['peso'] == 'b':
                    attrs += ' font-weight="bold"'
                if e['fam'] == 'cond':
                    attrs += ' font-stretch="condensed"'
                partes.append('<tspan %s>%s</tspan>' % (attrs, escape(s)))
            anchor = {'middle': 'middle', 'end': 'end'}.get(t['anchor'], 'start')
            tr = ''
            if t['rot']:
                tr = ' transform="rotate(%s %s %s)"' % (t['rot'], f2(t['cx']), f2(t['cy']))
            self.o.append('<text x="%s" y="%s" text-anchor="%s" xml:space="preserve"%s>%s</text>' % (
                f2(t['x']), f2(t['base']), anchor, tr, ''.join(partes)))

    # ----------------------------------------------------------- conexiones
    def conexiones(self, capa):
        L = self.L
        for c in L.trazos:
            est = L.d['trazos'][c['estilo']]
            if est.get('capa', 'abajo') != capa:
                continue
            pts = c['_p']
            d = 'M' + ' L'.join('%s %s' % (f2(x), f2(y)) for x, y in pts)
            col = L.color(est['color'])
            w = est['ancho']
            if est.get('doble'):
                self.o.append('<path d="%s" fill="none" stroke="%s" stroke-width="%s" stroke-linejoin="round"/>' % (
                    d, col, f2(w * 2 + est['doble'])))
                self.o.append('<path d="%s" fill="none" stroke="%s" stroke-width="%s" stroke-linejoin="round"/>' % (
                    d, L.color(est.get('relleno', 'fondo')), f2(est['doble'])))
            else:
                extra = ''
                if est.get('dash'):
                    extra += ' stroke-dasharray="%s"' % est['dash']
                if est.get('cap'):
                    extra += ' stroke-linecap="%s"' % est['cap']
                if est.get('flecha'):
                    extra += ' marker-end="url(#flecha)"'
                if est.get('fondo_blanco'):
                    self.o.append('<path d="%s" fill="none" stroke="#FFFFFF" stroke-width="%s" stroke-linejoin="round"/>' % (
                        d, f2(w + 8)))
                self.o.append('<path d="%s" fill="none" stroke="%s" stroke-width="%s" stroke-linejoin="round"%s/>' % (
                    d, col, f2(w), extra))
            if est.get('sentido'):
                self.sentido(c, est)
            if est.get('puertos'):
                for (x, y) in (pts[0], pts[-1]):
                    self.o.append('<circle cx="%s" cy="%s" r="%s" fill="#FFFFFF" stroke="%s" stroke-width="%s"/>' % (
                        f2(x), f2(y), f2(est.get('puerto_r', 18)), L.color('tinta'), f2(est.get('puerto_sw', 5))))

    def sentido(self, c, est):
        """Punta de flecha en la mitad del segmento más largo, en el sentido de la ruta (de → a)."""
        L = self.L
        segs = list(zip(c['_p'], c['_p'][1:]))
        (ax, ay), (bx, by) = max(segs, key=lambda s: math.hypot(s[1][0] - s[0][0], s[1][1] - s[0][1]))
        lg = math.hypot(bx - ax, by - ay)
        if lg == 0:
            return
        ux, uy = (bx - ax) / lg, (by - ay) / lg
        mx, my = (ax + bx) / 2, (ay + by) / 2
        largo, medio = est.get('flecha_largo', 26), est.get('flecha_ancho', 26) / 2
        px, py = mx + ux * largo / 2, my + uy * largo / 2          # punta
        qx, qy = mx - ux * largo / 2, my - uy * largo / 2          # base
        self.o.append('<path d="M%s %s L%s %s L%s %s Z" fill="%s" stroke="#FFFFFF" stroke-width="3" '
                      'stroke-linejoin="round" paint-order="stroke"/>' % (
                          f2(px), f2(py), f2(qx - uy * medio), f2(qy + ux * medio), f2(qx + uy * medio),
                          f2(qy - ux * medio), L.color(est.get('flecha_color', 'tinta'))))

    def defs(self):
        c = self.c
        return ''.join([
            '<defs>',
            '<pattern id="rayaB" width="24" height="24" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
            '<rect width="24" height="24" fill="#F3E6D0"/><rect width="12" height="24" fill="%s"/></pattern>' % c('carrilB'),
            '<pattern id="puntosC" width="24" height="24" patternUnits="userSpaceOnUse">'
            '<rect width="24" height="24" fill="#DCEBF6"/><circle cx="12" cy="12" r="7" fill="%s"/></pattern>' % c('carrilC'),
            '<pattern id="obra" width="56" height="56" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
            '<rect width="56" height="56" fill="%s"/><rect width="28" height="56" fill="%s"/></pattern>' % (
                c('amarillo'), c('tinta')),
            '<pattern id="barrera" width="40" height="40" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
            '<rect width="40" height="40" fill="#FFFFFF"/><rect width="20" height="40" fill="%s"/></pattern>' % c('rl1'),
            '<marker id="flecha" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="4" markerHeight="4" orient="auto">'
            '<path d="M0 0 L10 5 L0 10 Z" fill="%s"/></marker>' % c('tinta'),
            '</defs>'])

    def svg(self):
        L = self.L
        W, H = L.d['lienzo']['ancho'], L.d['lienzo']['alto']
        self.o = []
        self.rect((0, 0, W, H), self.c(L.d['lienzo']['fondo']))
        m = L.d['lienzo'].get('marco')
        if m:
            self.rect((m, m, W - m, H - m), 'none', self.c('tinta'), 4, 0)
        for z in L.d['zonas']:
            self.nodo(z)
        self.conexiones('abajo')
        self.textos()
        self.conexiones('arriba')
        for z in L.d.get('sobre', []):
            pass
        cab = ('<?xml version="1.0" encoding="UTF-8"?>\n'
               '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">\n'
               '<!-- LC-00 · generado por Generadores/lc00.py desde LC-00.def.json; no editar a mano -->\n') % (W, H, W, H)
        return cab + self.defs() + '\n' + '\n'.join(self.o) + '\n</svg>\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    return Lamina(cargar(ruta)).componer()


def main():
    L = maquetar()
    s = Dibujo(L).svg()
    with open(SVG, 'w', encoding='utf-8') as f:
        f.write(s)
    print('LC-00.svg: %d formas, %d renglones, %d trazos' % (len(L.formas), len(L.textos), len(L.trazos)))


if __name__ == '__main__':
    main()
