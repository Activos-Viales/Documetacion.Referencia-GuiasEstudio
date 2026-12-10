#!/usr/bin/env python3
"""LG-01 2.0 · compositor de la pizarra de la guía 1 (Arquitectura .NET Clean).

Lee ../LG-01.def.json y escribe ../LG-01.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Método de LC-00 (definición JSON -> compositor -> SVG -> render con Inkscape),
con el molde del mapa-simple: un descenso vertical por pasos,
el paso y su pregunta a la izquierda, el artefacto en caja gris monoespaciada
al centro con la flecha al paso siguiente, y el ejemplo a la derecha.

Uso:  python3 Generadores/lg01.py            (desde la carpeta LG-01-Arquitectura-NET-Clean)

El verificador (verificar_lg01.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
"""
import json
import math
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '01-Arquitectura-NET-Clean')
DEF = os.path.join(RAIZ, 'LG-01.def.json')
SVG = os.path.join(RAIZ, 'LG-01.svg')

# ---------------------------------------------------------------------------
# Tabla de anchos de DejaVu Sans copiada de LC-00 (Generadores/lc00.py).
# Anchos de avance leídos de los TTF instalados (hmtx) el 2026-12-08. Un carácter fuera de la tabla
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


def fuente(fam, peso):
    return fam + ('-b' if peso == 'b' else '')


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fuente(fam, peso)]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


INTERLINEA = 1.28     # alto de renglón = px * INTERLINEA
ASCENSO = 0.93        # de la parte de arriba del renglón a la línea base, en em
ALTO_TINTA = 1.18     # alto de la caja de un renglón para el control de superposición


# ---------------------------------------------------------------------------
# Maquetación
# ---------------------------------------------------------------------------
class Pizarra:
    """Arma la lista de formas a partir de la definición.

    textos: dict(id, x, y (arriba), w, h, px, fam, peso, color, txt, ancho_max, fondo)
    rects:  dict(id, x0, y0, x1, y1, fill, stroke, sw, rol)
    lineas: dict(id, pts, color, sw, flecha, rol)
    """

    def __init__(self, d):
        self.d = d
        self.T = d['tipos']
        self.C = d['colores']
        self.col = d['columnas']
        self.textos, self.rects, self.lineas = [], [], []
        self.pasos = {}          # n -> dict con las cajas del paso
        self.ids_presentes = []  # ids de unidad y tema dibujados

    # -- utilidades de texto ------------------------------------------------
    def ancho(self, txt, tipo):
        t = self.T[tipo]
        return ancho_texto(txt, t['fam'], t['peso'], t['px'])

    def partir(self, txt, tipo, ancho, primera=None):
        """Parte en renglones que caben en `ancho` (el primero, en `primera`)."""
        sangria = txt[:len(txt) - len(txt.lstrip(' '))]   # se respeta en el monoespaciado
        palabras = txt.lstrip(' ').split(' ')
        if sangria:
            palabras[0] = sangria + palabras[0]
        renglones, actual = [], ''
        lim = primera if primera is not None else ancho
        for p in palabras:
            prueba = p if not actual else actual + ' ' + p
            if self.ancho(prueba, tipo) <= lim or not actual:
                actual = prueba
            else:
                renglones.append(actual)
                actual = p
                lim = ancho
        if actual:
            renglones.append(actual)
        return renglones

    def texto(self, id_, x, y, txt, tipo, ancho, fondo='#FFFFFF', primera=None, x_resto=None):
        """Escribe un párrafo; devuelve la y de abajo."""
        t = self.T[tipo]
        lh = t['px'] * INTERLINEA
        rs = self.partir(txt, tipo, ancho if x_resto is None else ancho, primera)
        for i, r in enumerate(rs):
            xx = x if (i == 0 or x_resto is None) else x_resto
            lim = (primera if (i == 0 and primera is not None) else ancho)
            self.textos.append(dict(id='%s.%d' % (id_, i), x=xx, y=y, w=self.ancho(r, tipo),
                                    h=t['px'] * ALTO_TINTA, px=t['px'], fam=t['fam'], peso=t['peso'],
                                    color=t['color'], txt=r, ancho_max=lim, fondo=fondo))
            y += lh
        return y

    def rect(self, id_, x0, y0, x1, y1, fill='none', stroke=None, sw=1.5, rol='caja'):
        self.rects.append(dict(id=id_, x0=x0, y0=y0, x1=x1, y1=y1, fill=fill,
                               stroke=stroke, sw=sw, rol=rol))

    def linea(self, id_, pts, color=None, sw=2, flecha=False, rol='linea'):
        self.lineas.append(dict(id=id_, pts=pts, color=color or self.C['linea'], sw=sw,
                                flecha=flecha, rol=rol))

    # -- zonas -----------------------------------------------------------------
    def cabecera(self, y):
        c = self.d['cabecera']
        x0 = 40
        y = self.texto('cab.supra', x0, y, c['suprarrotulo'], 'suprarrotulo', 1240) + 4
        y = self.texto('cab.titulo', x0, y, c['titulo'], 'titulo', 1240) + 10
        y = self.texto('cab.arco', x0, y, c['arco'], 'arco', 1240) + 14
        y = self.texto('cab.pregunta', x0, y, c['pregunta'], 'pregunta_guia', 1240) + 10
        y_izq = self.texto('cab.cuentas', x0, y, c['cuentas'], 'marca', 1240)
        # cómo leer, a la derecha
        xr, w = 1360, 1000
        yr = 52
        yr = self.texto('cab.leer.t', xr + 20, yr + 14, 'Cómo leer esta pizarra', 'rotulo_der', w - 40) + 6
        for i, l in enumerate(c['como_leer']):
            yr = self.texto('cab.leer.%d' % i, xr + 20, yr, l, 'texto_der', w - 40) + 4
        self.rect('cab.leer', xr, 52, xr + w, yr + 14, fill='#FFFFFF', stroke=self.C['borde'])
        return max(y_izq, yr + 14) + 30

    def estratos(self, y):
        e = self.d['estratos']
        y = self.texto('est.t', 40, y, e['titulo'], 'seccion', 2320) + 16
        top = y
        bq_w = 300
        cx0, cx1 = 40 + bq_w + 40, 2360 - bq_w - 40
        # capas externas, lado a lado
        n = len(e['externas'])
        gap = 40
        w = (cx1 - cx0 - gap * (n - 1)) / n
        alto_ext = 0
        cajas = []
        for i, c in enumerate(e['externas']):
            x = cx0 + i * (w + gap)
            yy = self.texto(c['id'] + '.n', x + 18, y + 14, c['nombre'], 'capa_nombre', w - 36, fondo=self.C['caja'])
            yy = self.texto(c['id'] + '.r', x + 18, yy, c['rotulo'], 'capa_rotulo', w - 36, fondo=self.C['caja'])
            if c.get('pasos'):
                yy = self.texto(c['id'] + '.p', x + 18, yy + 4, c['pasos'], 'marca', w - 36, fondo=self.C['caja'])
            alto_ext = max(alto_ext, yy + 14 - y)
            cajas.append((c['id'], x))
        for cid, x in cajas:
            self.rect(cid, x, y, x + w, y + alto_ext, fill=self.C['caja'], stroke=self.C['borde'], rol='capa')
        y_ext_b = y + alto_ext
        y_app = y_ext_b + 70
        a = e['app']
        # 2.1: Contracts va en la segunda fila, debajo de la primera capa
        # externa (el Panel), y Application corre a su derecha. Sin «contracts» en la
        # definición, la fila es la de la 2.0: Application a todo el ancho.
        k = e.get('contracts')
        ax0 = cx0
        if k:
            kx0, kx1 = cajas[0][1], cajas[0][1] + w
            ax0 = cajas[1][1]
        def caja_capa(c, x0_, x1_):
            yy_ = self.texto(c['id'] + '.n', x0_ + 18, y_app + 14, c['nombre'], 'capa_nombre', x1_ - x0_ - 36, fondo=self.C['caja'])
            yy_ = self.texto(c['id'] + '.r', x0_ + 18, yy_, c['rotulo'], 'capa_rotulo', x1_ - x0_ - 36, fondo=self.C['caja'])
            if c.get('pasos'):
                yy_ = self.texto(c['id'] + '.p', x0_ + 18, yy_ + 4, c['pasos'], 'marca', x1_ - x0_ - 36, fondo=self.C['caja'])
            return yy_ + 14
        y_app_b = caja_capa(a, ax0, cx1)
        if k:
            y_app_b = max(y_app_b, caja_capa(k, kx0, kx1))
            self.rect(k['id'], kx0, y_app, kx1, y_app_b, fill=self.C['caja'], stroke=self.C['borde'], rol='capa')
        self.rect(a['id'], ax0, y_app, cx1, y_app_b, fill=self.C['caja'], stroke=self.C['linea'], sw=2.5, rol='capa')
        dm = e['dom']
        dx0, dx1 = ax0 + (cx1 - ax0) * 0.25, cx1 - (cx1 - ax0) * 0.25
        if k:
            dx0, dx1 = ax0 + (cx1 - ax0) * 0.12, cx1 - (cx1 - ax0) * 0.12
        y_dom = y_app_b + 70
        yy = self.texto(dm['id'] + '.n', dx0 + 18, y_dom + 14, dm['nombre'], 'capa_nombre', dx1 - dx0 - 36, fondo=self.C['caja'])
        yy = self.texto(dm['id'] + '.r', dx0 + 18, yy, dm['rotulo'], 'capa_rotulo', dx1 - dx0 - 36, fondo=self.C['caja'])
        if dm.get('pasos'):
            yy = self.texto(dm['id'] + '.p', dx0 + 18, yy + 4, dm['pasos'], 'marca', dx1 - dx0 - 36, fondo=self.C['caja'])
        y_dom_b = yy + 14
        self.rect(dm['id'], dx0, y_dom, dx1, y_dom_b, fill=self.C['caja'], stroke=self.C['linea'], sw=2.5, rol='capa')
        # flechas de dependencia: todas hacia el núcleo. Cada capa externa dice
        # «hacia» (ids de capa); sin el campo, va a Application, como en la 2.0.
        self.dependencias = []   # (nombre de origen, nombre de destino), para el verificador
        nombre = {c['id']: c['nombre'] for c in e['externas']}
        nombre[a['id']] = a['nombre']
        nombre[dm['id']] = dm['nombre']
        if k:
            nombre[k['id']] = k['nombre']
        x_ext = {cid: x for cid, x in cajas}
        for (cid, x), c in zip(cajas, e['externas']):
            xm = x + w / 2
            for dest in c.get('hacia', [a['id']]):
                if dest in x_ext:
                    # entre dos capas externas (la WebAPI y la Infrastructure, para el
                    # arranque): por debajo de las cajas, y entra a la de destino desde abajo
                    xs, xd, ym = x + w - 50, x_ext[dest] + 50, y_ext_b + 35
                    self.linea('D-%s-%s' % (cid, dest), [(xs, y_ext_b), (xs, ym), (xd, ym), (xd, y_ext_b)],
                               flecha=True, rol='dependencia')
                    rot = c.get('hacia_rotulo', {}).get(dest)
                    if rot:
                        self.texto('D-%s-%s.r' % (cid, dest), xd + 14, ym + 2, rot, 'marca', 200)
                elif k and dest == k['id'] and not (kx0 <= xm <= kx1):
                    # en codo, por el hueco entre las dos filas, hasta el borde derecho de Contracts
                    xs, xd, ym = x + 50, kx1 - 50, y_ext_b + 35
                    self.linea('D-%s-%s' % (cid, dest), [(xs, y_ext_b), (xs, ym), (xd, ym), (xd, y_app)],
                               flecha=True, rol='dependencia')
                else:
                    self.linea('D-%s-%s' % (cid, dest), [(xm, y_ext_b), (xm, y_app)], flecha=True, rol='dependencia')
                self.dependencias.append((c['nombre'], nombre[dest]))
        xm = (dx0 + dx1) / 2
        self.linea('D-E13', [(xm, y_app_b), (xm, y_dom)], flecha=True, rol='dependencia')
        self.dependencias.append((a['nombre'], dm['nombre']))
        y_pie = y_dom_b + 14
        y_fin = self.texto('E17', cx0, y_pie, e['pie'], 'capa_nombre', cx1 - cx0)
        # banquinas
        self.rect('E18', 40, top, 40 + bq_w, y_fin, fill='#FFFFFF', stroke=self.C['borde'], rol='banquina')
        self.texto('E18.t', 58, top + 16, e['banquina_izq'], 'texto_der', bq_w - 36)
        self.rect('E19', 2360 - bq_w, top, 2360, y_fin, fill='#FFFFFF', stroke=self.C['borde'], rol='banquina')
        self.texto('E19.t', 2360 - bq_w + 18, top + 16, e['banquina_der'], 'texto_der', bq_w - 36)
        y = y_fin + 18
        y = self.texto('E20', 40, y, e['nota'], 'marca', 2320)
        return y + 30

    def banda(self, b, y):
        self.linea(b['id'] + '.regla', [(40, y), (2360, y)], sw=4, rol='regla')
        y0 = y + 20
        yl = self.texto(b['id'] + '.t', 40, y0, b['titulo'], 'banda', 840)
        yr = self.texto(b['id'] + '.sub', self.col['der'][0], y0 + 8, b['sub'], 'banda_sub',
                        self.col['der'][1] - self.col['der'][0])
        return max(yl, yr) + 16

    def paso(self, p, y):
        n = p['n']
        L0, L1 = self.col['izq']
        C0, C1 = self.col['centro']
        R0, R1 = self.col['der']
        info = dict(n=n, u=p['u'], top=y)
        if p.get('seccion'):
            y = self.texto('P%d.sec' % n, L0, y, p['seccion'], 'seccion', L1 - L0) + 12
        top = y
        info['top'] = top
        # ---- izquierda: paso, pregunta, capa, temas
        idl = p['u'] + (' · ' + p['parte_de'] if p.get('parte_de') else '') + ' · capítulo %d' % n
        yl = self.texto('P%d.id' % n, L0, top, idl, 'paso_id', L1 - L0) + 2
        yl = self.texto('P%d.paso' % n, L0, yl, 'Paso %d: %s' % (n, p['nombre']), 'paso', L1 - L0) + 6
        yl = self.texto('P%d.preg' % n, L0, yl, p['preg'], 'pregunta', L1 - L0) + 4
        yl = self.texto('P%d.capa' % n, L0, yl, 'Capa: ' + p['capa'], 'capa', L1 - L0) + 16
        if p.get('hilo'):
            # mojón del hilo de nueve preguntas (trazado §6), en el paso de su artefacto
            ph = 12
            yh = self.texto('P%d.hilo.t' % n, L0 + ph, yl + ph, 'Hilo de la guía · ' + p['hilo'], 'rotulo_der',
                            L1 - L0 - 2 * ph) + ph
            self.rect('P%d.hilo' % n, L0, yl, L1, yh, fill='#FFFFFF', stroke=self.C['linea'], sw=1.5, rol='nota')
            yl = yh + 16
        self.ids_presentes.append(p['u'])
        info['temas'] = []
        ind = 20
        if not p['temas']:
            yl = self.texto('P%d.sintemas' % n, L0 + ind, yl, '(sin temas: la unidad es una tabla de reconocimiento)', 'capa', L1 - L0 - ind) + 8
        for tid, tt, tl in p['temas']:
            self.ids_presentes.append(tid)
            info['temas'].append(tid)
            x = L0 + ind
            wid = self.ancho(tid, 'tema_id')
            self.textos.append(dict(id='P%d.%s.id' % (n, tid), x=x, y=yl + 2, w=wid, h=22 * ALTO_TINTA,
                                    px=22, fam='mono', peso='n', color=self.T['tema_id']['color'],
                                    txt=tid, ancho_max=wid + 1, fondo='#FFFFFF'))
            primera = (L1 - x) - wid - 12
            yl = self.texto('P%d.%s.t' % (n, tid), x + wid + 12, yl, tt, 'tema_titulo', L1 - x,
                            primera=primera, x_resto=x)
            yl = self.texto('P%d.%s.l' % (n, tid), x + 18, yl, tl, 'tema_linea', L1 - x - 18) + 12
        # barra fina a la izquierda de los temas
        # ---- centro: el artefacto
        a = p['art']
        pad = 16
        ya = top + 6
        yc = ya + pad
        wint = C1 - C0 - 2 * pad
        yc = self.texto('P%d.art.t' % n, C0 + pad, yc, a['t'], 'art_titulo', wint, fondo=self.C['caja'])
        yc = self.texto('P%d.art.ej' % n, C0 + pad, yc, a['ej'], 'marca', wint, fondo=self.C['caja']) + 6
        sep_y = yc
        yc += 10
        for i, l in enumerate(a['l']):
            yc = self.texto('P%d.art.l%d' % (n, i), C0 + pad, yc, l, 'art_linea', wint, fondo=self.C['caja'],
                            x_resto=C0 + pad + 26)
        ya_b = yc + pad
        self.rect('P%d.art' % n, C0, ya, C1, ya_b, fill=self.C['caja'], stroke=self.C['borde'], rol='artefacto')
        self.linea('P%d.art.sep' % n, [(C0 + pad, sep_y), (C1 - pad, sep_y)], color=self.C['borde'], sw=1, rol='deco')
        info['art'] = (C0, ya, C1, ya_b)
        yc_fin = ya_b
        # ---- derecha: ejemplo, ramas, notas, malo/bueno, remisiones
        yr = top + 6
        e = p['ejemplo']
        y_e0 = yr
        yr = self.texto('P%d.ej' % n, R0 + 20, yr, '«' + e['t'] + '»', 'ejemplo', R1 - R0 - 20)
        self.linea('P%d.ej.barra' % n, [(R0 + 3, y_e0 + 2), (R0 + 3, yr - 4)], color=self.C['barra'], sw=5, rol='deco')
        marca = 'ILUSTRATIVO' if e.get('ilus') else ('fuente: ' + e['fuente'] if e.get('fuente') else 'SIN MARCA')
        yr = self.texto('P%d.ej.marca' % n, R0 + 20, yr + 2, marca, 'marca', R1 - R0 - 20) + 18
        info['ejemplo'] = True
        if p.get('ramas'):
            yr = self.ramas(n, p['ramas'], R0, R1, yr) + 18
        for k, nota in enumerate(p.get('notas', [])):
            yr = self.nota('P%d.nota%d' % (n, k), nota, R0, R1, yr) + 18
        if p.get('mb'):
            yr = self.malo_bueno(n, p['mb'], R0, R1, yr) + 18
        if p.get('rem'):
            yr = self.remisiones(n, p['rem'], R0, R1, yr) + 10
        info['bottom_cols'] = (yl, yc_fin, yr)
        info['center_free'] = yc_fin
        self.pasos[n] = info
        return max(yl, yc_fin, yr)

    def ramas(self, n, r, R0, R1, y):
        y = self.texto('P%d.ramas.t' % n, R0, y, r['t'], 'rotulo_der', R1 - R0) + 4
        h = r['h']
        k = len(h) if len(h) <= 4 else 3
        gap = 14
        w = (R1 - R0 - gap * (k - 1)) / k
        filas = [h[i:i + k] for i in range(0, len(h), k)]
        for fi, fila in enumerate(filas):
            # horquilla
            y_h = y + 12
            xs = [R0 + i * (w + gap) + w / 2 for i in range(len(fila))]
            if fi == 0:
                self.linea('P%d.ramas.h%d' % (n, fi), [(xs[0], y_h), (xs[-1], y_h)], sw=1.5, rol='deco')
                y_h0, x_h0 = y_h, xs[0]
            else:
                # la segunda fila cuelga de la misma horquilla, por un costado
                xg = R0 - 14
                self.linea('P%d.ramas.h%d' % (n, fi), [(x_h0, y_h0), (xg, y_h0), (xg, y_h), (xs[-1], y_h)],
                           sw=1.5, rol='deco')
            for i, x in enumerate(xs):
                self.linea('P%d.ramas.b%d.%d' % (n, fi, i), [(x, y_h), (x, y_h + 18)], sw=1.5, rol='deco')
            yb = y_h + 18
            alto = 0
            for i, (nom, exp) in enumerate(fila):
                x = R0 + i * (w + gap)
                yy = self.texto('P%d.rama%d.%d.n' % (n, fi, i), x + 10, yb + 8, nom, 'rotulo_der', w - 20, fondo=self.C['caja'])
                yy = self.texto('P%d.rama%d.%d.e' % (n, fi, i), x + 10, yy, exp, 'texto_der', w - 20, fondo=self.C['caja'])
                alto = max(alto, yy + 8 - yb)
            for i in range(len(fila)):
                x = R0 + i * (w + gap)
                self.rect('P%d.rama%d.%d' % (n, fi, i), x, yb, x + w, yb + alto, fill=self.C['caja'], stroke=None, rol='rama')
            y = yb + alto + 6
        return y

    def nota(self, id_, nota, R0, R1, y):
        pad = 14
        yy = self.texto(id_ + '.t', R0 + pad, y + pad, nota['t'], 'rotulo_der', R1 - R0 - 2 * pad) + 4
        for i, it in enumerate(nota['items']):
            yy = self.texto(id_ + '.i%d' % i, R0 + pad, yy, it, 'texto_der', R1 - R0 - 2 * pad) + 2
        yb = yy + pad
        self.rect(id_, R0, y, R1, yb, fill='#FFFFFF', stroke=self.C['borde'], rol='nota')
        return yb

    def malo_bueno(self, n, mb, R0, R1, y):
        w2 = (R1 - R0 - 30) / 2
        bottoms = []
        for j, (clave, rot) in enumerate((('malo', 'Malo:'), ('bueno', 'Bueno:'))):
            x = R0 + j * (w2 + 30)
            yy = self.texto('P%d.%s.t' % (n, clave), x, y, rot, 'rotulo_der', w2) + 2
            y0 = yy
            yy = self.texto('P%d.%s.0' % (n, clave), x + 16, yy, ' '.join(mb[clave]), 'texto_der', w2 - 16)
            self.linea('P%d.%s.barra' % (n, clave), [(x + 3, y0 + 2), (x + 3, yy - 4)], color=self.C['barra'], sw=4, rol='deco')
            bottoms.append(yy)
        return max(bottoms)

    def remisiones(self, n, rems, R0, R1, y):
        x = R0
        alto = 22 * INTERLINEA + 12
        for i, r in enumerate(rems):
            w = self.ancho(r, 'remision') + 24
            if x + w > R1:
                x = R0
                y += alto + 10
            self.rect('P%d.rem%d' % (n, i), x, y, x + w, y + alto, fill='#FFFFFF', stroke=self.C['borde'], sw=1.2, rol='remision')
            self.texto('P%d.rem%d.t' % (n, i), x + 12, y + 6, r, 'remision', w - 24 + 1)
            x += w + 12
        return y + alto

    def cierre(self, b, y):
        c = b['cierre']
        L0 = self.col['izq'][0]
        L1 = self.col['izq'][1]
        pad = 16
        yy = self.texto(b['id'] + '.cierre.t', L0 + pad, y + pad, c['t'], 'rotulo_der', L1 - L0 - 2 * pad) + 4
        for i, it in enumerate(c['items']):
            yy = self.texto(b['id'] + '.cierre.i%d' % i, L0 + pad, yy, it, 'texto_der', L1 - L0 - 2 * pad) + 2
        yb = yy + pad
        self.rect(b['id'] + '.cierre', L0, y, L1, yb, fill='#FFFFFF', stroke=self.C['borde'], rol='nota')
        return yb

    def pie(self, y):
        self.linea('pie.regla', [(40, y), (2360, y)], sw=4, rol='regla')
        y += 24
        y = self.texto('pie.ley.t', 40, y, 'Leyenda', 'pie_b', 1000) + 6
        y0 = y
        for i, (k, v) in enumerate(self.d['leyenda']):
            col = i % 2
            fila = i // 2
            x = 40 + col * 1180
            yy = y0 + fila * 34
            wk = self.ancho(k, 'pie_b')
            self.texto('pie.ley.%d.k' % i, x, yy, k, 'pie_b', wk + 1)
            self.texto('pie.ley.%d.v' % i, x + 200, yy, v, 'pie', 960)
        y = y0 + ((len(self.d['leyenda']) + 1) // 2) * 34 + 14
        y = self.texto('pie.siglas', 40, y, 'Siglas: ' + self.d['siglas'], 'pie', 2320) + 20
        rot = self.d['rotulo']
        w = self.ancho(rot, 'pie_b') + 40
        self.rect('rotulo', 2360 - w, y, 2360, y + 22 * INTERLINEA + 24, fill='#FFFFFF', stroke=self.C['linea'], sw=2, rol='rotulo')
        self.texto('rotulo.t', 2360 - w + 20, y + 12, rot, 'pie_b', w - 40 + 1)
        return y + 22 * INTERLINEA + 24 + 40

    # -- conexiones --------------------------------------------------------------
    def conexiones(self):
        ns = sorted(self.pasos)
        xm = (self.col['centro'][0] + self.col['centro'][1]) / 2
        self.espina_x = xm
        for a, b in zip(ns, ns[1:]):
            _, _, _, ya_b = self.pasos[a]['art']
            _, yb, _, _ = self.pasos[b]['art']
            self.linea('S%d-%d' % (a, b), [(xm, ya_b), (xm, yb)], sw=2.5, flecha=True, rol='espina')
        for v in self.d['vueltas']:
            pa, pb = self.pasos[v['desde']], self.pasos[v['hasta']]
            lane = v['carril']
            izq = lane < self.col['centro'][0]
            xa = pa['art'][0] if izq else pa['art'][2]
            ya = (pa['art'][1] + pa['art'][3]) / 2
            yb = (pb['art'][1] + pb['art'][3]) / 2
            self.linea(v['id'], [(xa, ya), (lane, ya), (lane, yb), (xa, yb)], sw=2.5, flecha=True, rol='vuelta')

    def rotulos_vueltas(self):
        """Pone la palabra de cada vuelta bajo el artefacto de origen, a la derecha de la espina."""
        C0, C1 = self.col['centro']
        for v in self.d['vueltas']:
            pa = self.pasos[v['desde']]
            x = self.espina_x + 16
            y = pa['art'][3] + 12
            y = self.texto(v['id'] + '.p', x, y, v['palabra'], 'vuelta', C1 - x)
            y = self.texto(v['id'] + '.t', x, y, '→ paso %d · %s' % (v['hasta'], v['texto']), 'vuelta_txt', C1 - x)
            pa['center_free'] = y
            pa['vuelta_fin'] = y
        return

    def maquetar(self):
        y = 40
        y = self.cabecera(y)
        y = self.estratos(y)
        for b in self.d['bandas']:
            y = self.banda(b, y)
            for p in b['pasos']:
                y_fin = self.paso(p, y)
                # lugar para el rótulo de una vuelta que nace acá
                for v in self.d['vueltas']:
                    if v['desde'] == p['n']:
                        x = (self.col['centro'][0] + self.col['centro'][1]) / 2 + 16
                        w = self.col['centro'][1] - x
                        t1 = len(self.partir(v['palabra'], 'vuelta', w))
                        t2 = len(self.partir('→ paso %d · %s' % (v['hasta'], v['texto']), 'vuelta_txt', w))
                        y_fin = max(y_fin, self.pasos[p['n']]['art'][3] + 12 + (t1 + t2) * 22 * INTERLINEA + 8)
                y = y_fin + 26
                self.linea('P%d.regla' % p['n'], [(40, y), (2360, y)], color=self.C['regla'], sw=1, rol='regla')
                y += 22
            if b.get('cierre'):
                y = self.cierre(b, y) + 30
        self.conexiones()
        self.rotulos_vueltas()
        y = self.pie(y + 10)
        self.alto = int(math.ceil(y))
        return self


# ---------------------------------------------------------------------------
# SVG
# ---------------------------------------------------------------------------
FAM_SVG = {'sans': 'DejaVu Sans', 'mono': 'DejaVu Sans Mono', 'cond': 'DejaVu Sans Condensed'}


def f2(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


def svg(pz):
    d = pz.d
    W = d['lienzo']['ancho']
    H = pz.alto
    o = []
    o.append('<?xml version="1.0" encoding="UTF-8"?>')
    o.append('<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H))
    o.append('<title>%s</title>' % escape(d['cabecera']['titulo'] + ' · ' + d['rotulo']))
    o.append('<defs><marker id="punta" viewBox="0 0 12 12" refX="11" refY="6" markerWidth="12" markerHeight="12" '
             'markerUnits="userSpaceOnUse" orient="auto"><path d="M0,0 L12,6 L0,12 z" fill="#333333"/></marker></defs>')
    o.append('<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, H, d['lienzo']['fondo']))
    for r in pz.rects:
        st = ' stroke="%s" stroke-width="%s"' % (r['stroke'], f2(r['sw'])) if r['stroke'] else ''
        o.append('<rect id="%s" x="%s" y="%s" width="%s" height="%s" fill="%s"%s/>' % (
            escape(r['id']), f2(r['x0']), f2(r['y0']), f2(r['x1'] - r['x0']), f2(r['y1'] - r['y0']), r['fill'], st))
    for l in pz.lineas:
        pts = ' '.join('%s,%s' % (f2(x), f2(y)) for x, y in l['pts'])
        m = ' marker-end="url(#punta)"' if l['flecha'] else ''
        o.append('<polyline id="%s" points="%s" fill="none" stroke="%s" stroke-width="%s"%s/>' % (
            escape(l['id']), pts, l['color'], f2(l['sw']), m))
    for t in pz.textos:
        peso = ' font-weight="bold"' if t['peso'] == 'b' else ''
        o.append('<text x="%s" y="%s" font-family="%s" font-size="%d"%s fill="%s" xml:space="preserve">%s</text>' % (
            f2(t['x']), f2(t['y'] + t['px'] * ASCENSO), FAM_SVG[t['fam']], t['px'], peso, t['color'], escape(t['txt'])))
    o.append('</svg>')
    return '\n'.join(o) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).maquetar()


def main():
    pz = maquetar()
    with open(SVG, 'w', encoding='utf-8') as f:
        f.write(svg(pz))
    print('LG-01.svg: %d x %d px · %d textos · %d cajas · %d trazos' % (
        pz.d['lienzo']['ancho'], pz.alto, len(pz.textos), len(pz.rects), len(pz.lineas)))


if __name__ == '__main__':
    main()
