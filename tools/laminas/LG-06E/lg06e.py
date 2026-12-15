#!/usr/bin/env python3
"""LG-06E 1.1 · compositor del póster «Embeddings y búsqueda vectorial en .NET».

Lee ../LG-06E.def.json y escribe ../LG-06E.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/lg06e.py            (desde la carpeta LG-06E)
      python3 Generadores/lg06e.py --def otra.def.json --svg otro.svg

Toma de LG-05E (Generadores/lg05e.py) la tabla de anchos por carácter, el margen
del 3 % y la idea de que el verificador importe este módulo y use la misma
maquetación: lo que se dibuja es lo que se verifica. La maquetación es otra: la
de un póster, una red de zonas con nodos en rectángulos fijos. Cada nodo apila
renglones de un flujo (texto, placas de código, escudos, sellos, casillas,
glifos) y crece hacia abajo hasta su alto natural, salvo que la definición fije
el alto. Las posiciones y los puntos de las conexiones son expresiones sobre las
cajas de los nodos ya maquetados («n27.b+40», «g-azul.cy»).

Desde la 1.1, una conexión puede declarar «encima» (se dibuja después de las
cajas, para cruzar la tabla y la barra: el encuentro) y «ancla_desde» o
«ancla_hasta» (la marca de la que sale o a la que llega, dentro de su nodo).
"""
import json
import os
import re
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '06-Capa-IA')
DEF = os.path.join(RAIZ, 'LG-06E.def.json')
SVG = os.path.join(RAIZ, 'LG-06E.svg')

# ---------------------------------------------------------------------------
# Anchos de avance de DejaVu Sans, Condensed y Mono (unidades de 1/2048 em),
# leídos de la tabla hmtx de los TTF instalados el 2026-12-15, con sus variantes
# negrita (-b), oblicua (-i) y negrita oblicua (-bi). Un carácter fuera de la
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


def clave_fuente(fam, peso='n', ital=False):
    if fam == 'mono':
        return 'mono-b' if peso == 'b' else 'mono'
    return fam + {(False, False): '', (True, False): '-b', (False, True): '-i', (True, True): '-bi'}[(peso == 'b', bool(ital))]


def ancho_texto(t, fam, peso, ital, px):
    tabla = ANCHO[clave_fuente(fam, peso, ital)]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


def fuera_de_tabla(t):
    return sorted({c for c in t if c not in ANCHO['sans']})


def f1(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


# ---------------------------------------------------------------------------
# Expresiones de posición
# ---------------------------------------------------------------------------
REF = re.compile(r'([A-Za-z][\w-]*)\.(x|y|r|b|cx|cy|w|h)\b')
SEGURO = re.compile(r'^[\d\s.+\-*/(),]*$')


class Poster:
    def __init__(self, d):
        self.d = d
        L = d['lienzo']
        self.W, self.H, self.M = L['ancho'], L['alto'], L['margen']
        self.niv = d['niveles']
        self.pal = d['paleta']
        self.est = d['estilos']
        self.fig = d['figuras']
        self.formas = []     # figuras: dicts con 't' (tipo) y 'caja'
        self.textos = []     # renglones
        self.trazos = []     # conexiones
        self.cajas = {}      # id -> (x0, y0, x1, y1): nodos y átomos con id
        self.nodos = {}      # id -> dict del nodo maquetado
        self.zonas = {z['id']: z for z in d['zonas']}
        self.n_txt = 0

    # -- utilidades --------------------------------------------------------
    def color(self, k):
        return self.pal.get(k, k)

    def estilo(self, nombre):
        e = self.est[nombre]
        return {'px': self.niv[e['n']], 'fam': e.get('fam', 'sans'), 'peso': e.get('peso', 'n'),
                'ital': bool(e.get('ital')), 'color': e.get('color', 'tinta'), 'nombre': nombre}

    def ev(self, v):
        if isinstance(v, (int, float)):
            return float(v)

        def campo(m):
            c = self.cajas[m.group(1)]
            x0, y0, x1, y1 = c
            return repr({'x': x0, 'y': y0, 'r': x1, 'b': y1, 'cx': (x0 + x1) / 2, 'cy': (y0 + y1) / 2,
                         'w': x1 - x0, 'h': y1 - y0}[m.group(2)])
        s = REF.sub(campo, v)
        s2 = s.replace('max', '').replace('min', '')
        if not SEGURO.match(s2):
            raise ValueError('expresión no válida: %r' % v)
        return float(eval(s, {'__builtins__': {}}, {'max': max, 'min': min}))

    # -- átomos ------------------------------------------------------------
    def fichas(self, t, est):
        """Del texto de un renglón (cadena o lista de piezas) a fichas: (átomo, espacio antes)."""
        piezas = t if isinstance(t, list) else [t]
        out = []
        pend = [False]

        def texto(s, nombre):
            partes = s.split(' ')
            for i, p in enumerate(partes):
                if i > 0:
                    pend[0] = True
                if p:
                    out.append(({'k': 'txt', 't': p, 'e': nombre}, pend[0]))
                    pend[0] = False

        def otro(a):
            out.append((a, pend[0]))
            pend[0] = False

        for pz in piezas:
            if isinstance(pz, str):
                for i, seg in enumerate(pz.split('`')):
                    if i % 2:
                        otro({'k': 'chip', 't': seg})
                    elif seg:
                        texto(seg, est)
            elif 'e' in pz:
                texto(pz['t'], pz['e'])
            else:
                (k, v), = [(k, v) for k, v in pz.items() if k != 'id']
                a = {'k': k, 'v': v}
                if k == 'chipt':          # placa a trazos: lo que existe sólo con ciertos conectores
                    a = {'k': 'chip', 't': v, 'clase': 'trazos'}
                if 'id' in pz:
                    a['id'] = pz['id']
                otro(a)
        return out

    def medir(self, a):
        """Ancho y alto de un átomo."""
        k = a['k']
        if k == 'txt':
            e = self.estilo(a['e'])
            return ancho_texto(a['t'], e['fam'], e['peso'], e['ital'], e['px']), e['px'] * INTER
        if k == 'chip':
            f = self.fig['chip']
            e = self.estilo(f['estilo'])
            return (ancho_texto(a['t'], e['fam'], e['peso'], e['ital'], e['px']) + 2 * f['pad_h'],
                    e['px'] * INTER + 2 * f['pad_v'])
        if k in ('escudo', 'sello', 'rayado'):
            f = self.fig[k]
            e = self.estilo(f['estilo'])
            return (ancho_texto(a['v'], e['fam'], e['peso'], e['ital'], e['px']) + 2 * f['pad_h'],
                    e['px'] * INTER + 2 * f['pad_v'])
        if k == 'glifo':
            f = self.fig['glifo']
            return f['celdas'] * f['w'] + (f['celdas'] - 1) * f['sep'] + 2 * f['borde'], f['h'] + 2 * f['borde']
        if k == 'casilla':
            f = self.fig['casilla']
            return f['lado'], f['lado']
        if k == 'muestra':
            f = self.fig['muestra']
            return (40 if a['v'] == 'barra' else f['w']), f['h']
        if k == 'hueco':
            return float(a['v']), 1.0
        raise ValueError('átomo desconocido: %s' % k)

    # -- flujo -------------------------------------------------------------
    def flujo(self, t, est, x, y, ancho, ctx, al='start'):
        """Reparte las fichas en renglones de `ancho` y devuelve (productos, y de abajo)."""
        fs = self.fichas(t, est)
        sp = ancho_texto(' ', *[self.estilo(est)[k] for k in ('fam', 'peso', 'ital', 'px')])
        lineas, cur, cx = [], [], 0.0
        for a, pend in fs:
            w, h = self.medir(a)
            esp = sp if (pend and cur) else 0.0
            if cur and cx + esp + w > ancho + 0.01:
                lineas.append(cur)
                cur, cx, esp = [], 0.0, 0.0
            cur.append([a, w, h, cx + esp])
            cx += esp + w
        if cur:
            lineas.append(cur)
        prods = []
        for li in lineas:
            lh = max(h for _, _, h, _ in li)
            total = li[-1][3] + li[-1][1]
            dx = 0.0 if al == 'start' else (ancho - total) / 2 if al == 'middle' else ancho - total
            # se juntan los textos seguidos del mismo estilo en un solo renglón
            grupos = []
            for a, w, h, ox in li:
                if a['k'] == 'txt' and grupos and grupos[-1][0]['k'] == 'txt' and grupos[-1][0]['e'] == a['e']:
                    g = grupos[-1]
                    g[0] = dict(g[0], t=g[0]['t'] + ' ' + a['t'])
                    g[1] = ox + w - g[3]
                else:
                    grupos.append([dict(a), w, h, ox])
            for a, w, h, ox in grupos:
                x0 = x + dx + ox
                y0 = y + (lh - h) / 2
                prods.extend(self.atomo(a, x0, y0, w, h, ctx))
            y += lh
        return prods, y

    def atomo(self, a, x0, y0, w, h, ctx):
        k = a['k']
        out = []
        caja = [x0, y0, x0 + w, y0 + h]
        if 'id' in a:
            out.append({'t': 'marca', 'id': a['id'], 'caja': caja})
        if k == 'txt':
            e = self.estilo(a['e'])
            col = e['color']
            if ctx.get('tinta') and col in ('tinta', 'secundario'):
                col = ctx['tinta']
            out.append(self.renglon(x0, y0, a['t'], e, col, ctx['fondo'], ctx))
            return out
        f = self.fig.get(k, {})
        if k in ('chip', 'escudo', 'sello', 'rayado'):
            e = self.estilo(f['estilo'])
            texto = a['t'] if k == 'chip' else a['v']
            fondo = {'chip': f.get('fondo'), 'escudo': f.get('fondo'), 'sello': f.get('fondo'),
                     'rayado': f.get('interior')}[k]
            out.append({'t': k, 'caja': caja, 'f': f, 'dueno': ctx['dueno'], 'clase': a.get('clase', '')})
            ty = y0 + f['pad_v']
            out.append(self.renglon(x0 + f['pad_h'], ty, texto, e, e['color'], self.color(fondo), ctx))
            return out
        if k == 'glifo':
            out.append({'t': 'glifo', 'caja': caja, 'f': f, 'clase': a['v'], 'dueno': ctx['dueno']})
            return out
        if k == 'casilla':
            out.append({'t': 'casilla', 'caja': caja, 'f': f, 'on': bool(a['v']), 'dueno': ctx['dueno']})
            return out
        if k == 'muestra':
            out.append({'t': 'muestra', 'caja': caja, 'f': f, 'clase': a['v'], 'dueno': ctx['dueno']})
            return out
        return out

    def renglon(self, x0, y0, texto, e, col, fondo, ctx):
        w = ancho_texto(texto, e['fam'], e['peso'], e['ital'], e['px'])
        self.n_txt += 1
        return {'t': 'texto', 'id': 't%d' % self.n_txt, 'x': x0, 'base': y0 + e['px'] * BASE,
                'texto': texto, 'fam': e['fam'], 'peso': e['peso'], 'ital': e['ital'], 'px': e['px'],
                'color': self.color(col), 'fondo': fondo, 'estilo': e['nombre'],
                'caja': [x0, y0, x0 + w, y0 + e['px'] * INTER], 'dueno': ctx['dueno'],
                'limite': ctx.get('limite')}

    # -- renglones de un nodo ----------------------------------------------
    def item(self, it, x, y, ancho, ctx):
        k = it.get('k', 'flujo')
        al = it.get('al', ctx.get('al', 'start'))
        x += it.get('sangria', 0)
        ancho -= it.get('sangria', 0)
        if k == 'flujo':
            return self.flujo(it['t'], it['e'], x, y, ancho, ctx, al)
        if k == 'preg':
            return self.flujo([{'e': 'preg', 't': '-- ' + it['t']}], 'preg', x, y, ancho, ctx, al)
        if k == 'noes':
            return self.flujo([{'e': it['e'], 't': '✕ ' + it['t']}], it['e'], x, y, ancho, ctx, al)
        if k == 'ilu':
            f = self.fig['ilu']
            ctx2 = dict(ctx, fondo=self.color(f['fondo']), tinta=None)
            piezas = [{'e': it['e'], 't': it['t']}, {'e': f['estilo_marca'], 't': ' ILUSTRATIVO'}]
            prods, y1 = self.flujo(piezas, it['e'], x + f['pad_h'], y + f['pad_v'], ancho - 2 * f['pad_h'], ctx2, al)
            ancho_ilu = ancho if it.get('lleno', True) else max(p['caja'][2] for p in prods) - x + f['pad_h']
            caja = [x, y, x + ancho_ilu, y1 + f['pad_v']]
            return [{'t': 'ilu', 'caja': caja, 'f': f, 'dueno': ctx['dueno']}] + prods, caja[3]
        if k == 'casilla':
            return self.flujo([{'casilla': bool(it.get('on'))}, it['t']] if isinstance(it['t'], str)
                              else [{'casilla': bool(it.get('on'))}] + it['t'], it['e'], x, y, ancho, ctx, al)
        if k == 'regla':
            return self.flujo([{'escudo': it['n']}, it['t']], it['e'], x, y, ancho, ctx, al)
        if k == 'esp':
            return [], y + it['h']
        if k == 'fila':
            return self.fila(it, x, y, ancho, ctx)
        raise ValueError('renglón desconocido: %s' % k)

    def fila(self, it, x, y, ancho, ctx):
        cols = ctx['columnas']
        pad = it.get('pad', [16, 10])
        prods, alto = [], it.get('h', 0)
        celdas, ci = [], 0
        for c in it['celdas']:
            span = c.get('span', 1)
            cx0 = x + sum(cols[:ci])
            cw = sum(cols[ci:ci + span])
            celdas.append((c, cx0, cw))
            ci += span
        subs = []
        for c, cx0, cw in celdas:
            if 't' not in c:
                subs.append(([], 0))
                continue
            p, y1 = self.flujo(c['t'], c.get('e', it.get('e')), cx0 + pad[0], y + pad[1], cw - 2 * pad[0],
                               dict(ctx, fondo=self.color(it.get('fondo', ctx['fondo_nodo']))), c.get('al', 'start'))
            subs.append((p, y1 - y + pad[1]))
            alto = max(alto, y1 - y + pad[1])
        # centrado vertical de cada celda en la fila
        for (c, cx0, cw), (p, h) in zip(celdas, subs):
            dy = (alto - h) / 2 if it.get('centrar', True) else 0
            for q in p:
                mover(q, 0, dy)
            prods.extend(p)
        if not it.get('borde', True):
            return prods, y + alto
        rect = {'t': 'fila', 'caja': [x, y, x + ancho, y + alto], 'fondo': it.get('fondo'),
                'cortes': [cx0 for _, cx0, _ in celdas[1:]], 'dueno': ctx['dueno'],
                'borde': self.color(ctx['borde_fila'])}
        return [rect] + prods, y + alto

    # -- nodos -------------------------------------------------------------
    def nodo(self, nd):
        x = self.ev(nd['x'])
        w = self.ev(nd['w'])
        y = self.ev(nd.get('y', 0)) if 'y' in nd else 0.0
        forma = self.d['formas'][nd['forma']]
        ph, pv = nd.get('pad', forma.get('pad', [0, 0]))
        sep = nd.get('sep', forma.get('sep', 12))
        fondo_nodo = nd.get('fondo', forma.get('fondo'))
        ctx = {'dueno': nd['id'], 'fondo': self.color(fondo_nodo) if fondo_nodo else self.fondo_en(x, y),
               'fondo_nodo': fondo_nodo or 'fondo', 'tinta': nd.get('tinta', forma.get('tinta')),
               'al': nd.get('al', forma.get('al', 'start')), 'columnas': nd.get('columnas'),
               'borde_fila': forma.get('borde', 'tinta'),
               'limite': None}
        prods = []
        cy = y + pv + nd.get('arriba', 0)
        for i, it in enumerate(nd.get('c', [])):
            if i:
                cy += it.get('antes', sep)
            p, cy = self.item(it, x + ph, cy, w - 2 * ph, ctx)
            prods.extend(p)
        natural = cy + pv - y
        h = self.ev(nd['h']) if 'h' in nd else natural
        if nd.get('valign') == 'middle' and h > natural:
            for q in prods:
                mover(q, 0, (h - natural) / 2)
        caja = [x, y, x + w, y + h]
        cuerpo = {'t': 'nodo', 'id': nd['id'], 'forma': nd['forma'], 'caja': caja, 'f': forma,
                  'fondo': self.color(fondo_nodo) if fondo_nodo else None, 'natural': natural,
                  'clase': nd.get('clase', ''), 'zona': nd.get('zona'), 'dueno': nd['id']}
        prods = [cuerpo] + prods
        # alinear: mueve el nodo entero para que un átomo suyo quede a la altura de otro ya dibujado
        if 'alinear' in nd:
            propio, ajeno = nd['alinear']
            mio = [q for q in prods if q['t'] == 'marca' and q['id'] == propio][0]['caja']
            dy = self.ev(ajeno + '.cy') - (mio[1] + mio[3]) / 2
            for q in prods:
                mover(q, 0, dy)
        for q in prods:
            if q['t'] == 'texto':
                if not q.get('limite'):
                    q['limite'] = None
                self.textos.append(q)
            elif q['t'] == 'marca':
                self.cajas[q['id']] = tuple(q['caja'])
            else:
                self.formas.append(q)
        self.cajas[nd['id']] = tuple(cuerpo['caja'])
        self.nodos[nd['id']] = cuerpo
        # el fondo de los textos sueltos se corrige ahora que el nodo tiene caja final
        return cuerpo

    def fondo_en(self, x, y):
        f = self.color('fondo')
        for z in self.d['zonas']:
            if z.get('fondo'):
                x0, y0, x1, y1 = z['rect']
                if x0 <= x <= x1 and y0 <= y <= y1:
                    f = self.color(z['fondo'])
        return f

    # -- conexiones --------------------------------------------------------
    def conexion(self, cn):
        clase = self.d['trazos'][cn['clase']]
        pts = [(self.ev(px), self.ev(py)) for px, py in cn['p']]
        self.trazos.append({'id': cn['id'], 'grupo': cn.get('grupo', cn['id']), 'clase': cn['clase'],
                            'pts': pts, 'ancho': clase['ancho'], 'color': self.color(clase['color']),
                            'dash': clase.get('dash'), 'punta': cn.get('punta', True),
                            'desde': cn.get('desde'), 'hasta': cn.get('hasta'),
                            'encima': bool(cn.get('encima')),
                            'ancla_desde': cn.get('ancla_desde'), 'ancla_hasta': cn.get('ancla_hasta')})

    # -- maquetación -------------------------------------------------------
    def maquetar(self):
        for z in self.d['zonas']:
            self.cajas[z['id']] = tuple(z['rect'])
        for nd in self.d['nodos']:
            self.nodo(nd)
        for r in self.d.get('reservas', []):
            self.cajas[r['id']] = tuple(self.ev(v) for v in r['rect'])
        for cn in self.d['conexiones']:
            self.conexion(cn)
        return self

    # -- SVG ---------------------------------------------------------------
    def punta(self, tr):
        """Triángulo de la flecha y punto donde termina la línea."""
        (ax, ay), (bx, by) = tr['pts'][-2], tr['pts'][-1]
        lg = tr['ancho'] * self.fig['flecha']['largo']
        an = tr['ancho'] * self.fig['flecha']['ancho'] / 2
        dx, dy = bx - ax, by - ay
        n = (dx * dx + dy * dy) ** 0.5 or 1
        ux, uy = dx / n, dy / n
        cx, cy = bx - ux * lg, by - uy * lg
        tri = [(bx, by), (cx - uy * an, cy + ux * an), (cx + uy * an, cy - ux * an)]
        return tri, (cx + ux * 2, cy + uy * 2)

    def svg_forma(self, q, out):
        t = q['t']
        x0, y0, x1, y1 = q['caja']
        w, h = x1 - x0, y1 - y0
        f = q.get('f', {})
        if t == 'nodo':
            if q['forma'] == 'libre':
                return
            fill = q['fondo'] or 'none'
            st = self.color(f.get('borde', 'none'))
            sw = f.get('grosor', 0)
            if q['clase']:
                st = self.color(self.d['trazos'][q['clase']]['color'])
            dash = f.get('dash')
            rx = f.get('radio', 0)
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"%s%s/>' % (
                f1(x0), f1(y0), f1(w), f1(h), f1(rx), fill,
                (' stroke="%s" stroke-width="%s"' % (st, f1(sw))) if sw else '',
                (' stroke-dasharray="%s"' % dash) if dash else ''))
            if f.get('enchufe'):
                e = f['enchufe']
                cx = x0 + w / 2
                for dxp in (-e['sep'] / 2, e['sep'] / 2):
                    out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="4" fill="%s"/>' % (
                        f1(cx + dxp - e['ancho'] / 2), f1(y0 - e['alto']), f1(e['ancho']), f1(e['alto'] + 2),
                        self.color(fill if fill != 'none' else 'tinta')))
            if f.get('pestana'):
                pass
            return
        if t == 'fila':
            if q.get('fondo'):
                out.append('<rect x="%s" y="%s" width="%s" height="%s" fill="%s"/>' % (
                    f1(x0), f1(y0), f1(w), f1(h), self.color(q['fondo'])))
            out.append('<rect x="%s" y="%s" width="%s" height="%s" fill="none" stroke="%s" stroke-width="3"/>' % (
                f1(x0), f1(y0), f1(w), f1(h), q['borde']))
            for cxx in q['cortes']:
                out.append('<line x1="%s" y1="%s" x2="%s" y2="%s" stroke="%s" stroke-width="3"/>' % (
                    f1(cxx), f1(y0), f1(cxx), f1(y1), q['borde']))
            return
        if t == 'chip':
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"%s%s/>' % (
                f1(x0), f1(y0), f1(w), f1(h), f1(f['radio']), self.color(f['fondo']),
                (' stroke="%s" stroke-width="%s"' % (self.color(f['borde']), f1(f['grosor']))) if f.get('grosor') else '',
                ' stroke-dasharray="14 10"' if q.get('clase') == 'trazos' else ''))
            return
        if t == 'escudo':
            d = 'M%s,%s H%s V%s Q%s,%s %s,%s Q%s,%s %s,%s Z' % (
                f1(x0), f1(y0), f1(x1), f1(y0 + h * 0.58), f1(x1), f1(y0 + h * 0.86), f1(x0 + w / 2), f1(y1),
                f1(x0), f1(y0 + h * 0.86), f1(x0), f1(y0 + h * 0.58))
            out.append('<path d="%s" fill="%s" stroke="%s" stroke-width="%s"/>' % (
                d, self.color(f['fondo']), self.color(f['contorno']), f1(f['grosor'])))
            return
        if t == 'sello':
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s" stroke="%s" stroke-width="%s"/>' % (
                f1(x0), f1(y0), f1(w), f1(h), f1(h / 2), self.color(f['fondo']), self.color(f['contorno']), f1(f['grosor'])))
            return
        if t == 'rayado':
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="url(#rayas)" stroke="%s" '
                       'stroke-width="%s" stroke-dasharray="12 8"/>' % (
                           f1(x0), f1(y0), f1(w), f1(h), f1(h / 2), self.color(f['borde']), f1(f['grosor'])))
            i = f['inset']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"/>' % (
                f1(x0 + f['pad_h'] - i), f1(y0 + i), f1(w - 2 * f['pad_h'] + 2 * i), f1(h - 2 * i), f1(8),
                self.color(f['interior'])))
            return
        if t == 'ilu':
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="10" fill="%s" stroke="%s" stroke-width="%s"/>' % (
                f1(x0), f1(y0), f1(w), f1(h), self.color(f['fondo']), self.color(f['borde']), f1(f['grosor'])))
            return
        if t == 'glifo':
            col = self.color(self.d['trazos'][q['clase']]['color'])
            b = f['borde']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" fill="#FFFFFF" stroke="%s" stroke-width="%s"/>' % (
                f1(x0 + b / 2), f1(y0 + b / 2), f1(w - b), f1(h - b), col, f1(b)))
            for i in range(f['celdas']):
                op = f['opacidades'][i % len(f['opacidades'])]
                out.append('<rect x="%s" y="%s" width="%s" height="%s" fill="%s" fill-opacity="%s"/>' % (
                    f1(x0 + b + i * (f['w'] + f['sep'])), f1(y0 + b), f1(f['w']), f1(f['h']), col, op))
            return
        if t == 'casilla':
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="6" fill="#FFFFFF" stroke="%s" stroke-width="%s"/>' % (
                f1(x0), f1(y0), f1(w), f1(h), self.color(f['borde']), f1(f['grosor'])))
            if q['on']:
                out.append('<path d="M%s,%s L%s,%s L%s,%s" fill="none" stroke="%s" stroke-width="%s" '
                           'stroke-linecap="round" stroke-linejoin="round"/>' % (
                               f1(x0 + w * .2), f1(y0 + h * .52), f1(x0 + w * .42), f1(y0 + h * .76),
                               f1(x0 + w * .82), f1(y0 + h * .26), self.color(f['tilde']), f1(f['grosor'] * 1.6)))
            return
        if t == 'muestra':
            self.svg_muestra(q, out)
            return

    def svg_muestra(self, q, out):
        x0, y0, x1, y1 = q['caja']
        w, h = x1 - x0, y1 - y0
        c = q['clase']
        cy = (y0 + y1) / 2
        if c in self.d['trazos']:
            tr = self.d['trazos'][c]
            sw = min(tr['ancho'], 14)
            out.append('<line x1="%s" y1="%s" x2="%s" y2="%s" stroke="%s" stroke-width="%s"%s/>' % (
                f1(x0), f1(cy), f1(x1 - 24), f1(cy), self.color(tr['color']), f1(sw),
                (' stroke-dasharray="%s"' % tr['dash']) if tr.get('dash') else ''))
            out.append('<path d="M%s,%s L%s,%s L%s,%s Z" fill="%s"/>' % (
                f1(x1), f1(cy), f1(x1 - 30), f1(cy - 16), f1(x1 - 30), f1(cy + 16), self.color(tr['color'])))
            return
        if c == 'barra':
            fm = self.d['formas']['barra']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"/>' % (
                f1(x0 + w / 2 - 16), f1(y0), f1(32), f1(h), f1(min(fm.get('radio', 0), 8)),
                self.color(fm.get('fondo'))))
            return
        if c == 'placa':
            f = self.fig['chip']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s" stroke="%s" stroke-width="%s"/>' % (
                f1(x0 + 4), f1(y0 + 6), f1(w - 8), f1(h - 12), f1(f['radio']), self.color(f['fondo']),
                self.color(f['borde']), f1(f['grosor'])))
            return
        if c == 'ilu':
            f = self.fig['ilu']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="10" fill="%s" stroke="%s" stroke-width="%s"/>' % (
                f1(x0 + 4), f1(y0 + 6), f1(w - 8), f1(h - 12), self.color(f['fondo']), self.color(f['borde']),
                f1(f['grosor'])))
            return
        if c == 'rayado':
            f = self.fig['rayado']
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="url(#rayas)" stroke="%s" '
                       'stroke-width="%s" stroke-dasharray="12 8"/>' % (
                           f1(x0 + 4), f1(y0 + 4), f1(w - 8), f1(h - 8), f1((h - 8) / 2), self.color(f['borde']),
                           f1(f['grosor'])))
            return
        fm = self.d['formas'].get(c)
        if fm:
            out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s" stroke="%s" stroke-width="%s"%s/>' % (
                f1(x0 + 4), f1(y0 + 4), f1(w - 8), f1(h - 8), f1(min(fm.get('radio', 0), 14)),
                self.color(fm.get('fondo') or 'fondo'), self.color(fm.get('borde', 'tinta')),
                f1(min(fm.get('grosor', 3), 6) or 3), (' stroke-dasharray="%s"' % fm['dash']) if fm.get('dash') else ''))
            return
        raise ValueError('muestra desconocida: %s' % c)

    def svg_trazo(self, tr, out, puntas):
        pts = list(tr['pts'])
        if tr['punta'] and len(pts) >= 2:
            tri, fin = self.punta(tr)
            pts[-1] = fin
            puntas.append('<path d="M%s Z" fill="%s"/>' % (' L'.join('%s,%s' % (f1(a), f1(b)) for a, b in tri), tr['color']))
        out.append('<polyline points="%s" fill="none" stroke="%s" stroke-width="%s" stroke-linejoin="round"%s/>' % (
            ' '.join('%s,%s' % (f1(a), f1(b)) for a, b in pts), tr['color'], f1(tr['ancho']),
            (' stroke-dasharray="%s"' % tr['dash']) if tr.get('dash') else ''))

    def svg_texto(self, t):
        attrs = 'font-family="%s" font-size="%s" fill="%s"' % (FAMILIA[t['fam']], f1(t['px']), t['color'])
        if t['peso'] == 'b':
            attrs += ' font-weight="bold"'
        if t['ital']:
            attrs += ' font-style="italic"'
        return '<text id="%s" x="%s" y="%s" %s>%s</text>' % (
            t['id'], f1(t['x']), f1(t['base']), attrs, escape(t['texto']))

    def svg(self):
        L = self.d['lienzo']
        r = self.fig['rayado']
        out = ['<?xml version="1.0" encoding="UTF-8"?>',
               '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (
                   self.W, self.H, self.W, self.H),
               '<title>%s</title>' % escape(self.d['meta']['titulo']),
               '<defs><pattern id="rayas" width="%s" height="%s" patternUnits="userSpaceOnUse" '
               'patternTransform="rotate(45)"><rect width="%s" height="%s" fill="#FFFFFF"/>'
               '<rect width="%s" height="%s" fill="%s"/></pattern></defs>' % (
                   r['paso'], r['paso'], r['paso'], r['paso'], r['paso'] / 2, r['paso'], self.color(r['raya'])),
               '<rect width="%d" height="%d" fill="%s"/>' % (self.W, self.H, self.color(L['fondo']))]
        for z in self.d['zonas']:
            if z.get('fondo'):
                x0, y0, x1, y1 = z['rect']
                out.append('<rect x="%s" y="%s" width="%s" height="%s" rx="24" fill="%s"/>' % (
                    f1(x0), f1(y0), f1(x1 - x0), f1(y1 - y0), self.color(z['fondo'])))
        puntas = []
        for tr in self.trazos:
            if not tr.get('encima'):
                self.svg_trazo(tr, out, puntas)
        nodos = [q for q in self.formas if q['t'] == 'nodo']
        resto = [q for q in self.formas if q['t'] != 'nodo']
        for q in nodos:
            self.svg_forma(q, out)
        for q in resto:
            self.svg_forma(q, out)
        out.extend(puntas)
        # las conexiones «encima» cruzan cajas: van después de ellas y antes del texto
        for tr in self.trazos:
            if tr.get('encima'):
                arriba = []
                self.svg_trazo(tr, out, arriba)
                out.extend(arriba)
        for t in self.textos:
            out.append(self.svg_texto(t))
        out.append('</svg>')
        return '\n'.join(out) + '\n'


def mover(q, dx, dy):
    if 'caja' in q:
        c = q['caja']
        q['caja'] = [c[0] + dx, c[1] + dy, c[2] + dx, c[3] + dy]
    if q.get('t') == 'texto':
        q['x'] += dx
        q['base'] += dy


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as fh:
        return json.load(fh)


def maquetar(ruta=DEF):
    return Poster(cargar(ruta)).maquetar()


def main(args):
    ruta, salida = DEF, SVG
    if '--def' in args:
        ruta = args[args.index('--def') + 1]
    if '--svg' in args:
        salida = args[args.index('--svg') + 1]
    p = maquetar(ruta)
    with open(salida, 'w', encoding='utf-8') as fh:
        fh.write(p.svg())
    print('%s: %d x %d px · %d nodos · %d formas · %d renglones · %d trazos' % (
        os.path.basename(salida), p.W, p.H, len(p.nodos), len(p.formas), len(p.textos), len(p.trazos)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
