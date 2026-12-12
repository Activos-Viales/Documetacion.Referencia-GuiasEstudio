#!/usr/bin/env python3
"""LG-ENT 2.0 · compositor de la pizarra del complemento de entorno.

Lee ../LG-ENT.def.json y escribe ../LG-ENT.svg. Sólo biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Molde: el mapa-simple (LC-00-Conjunto/insumos/mapa-simple-referencia.png):
un descenso vertical por pasos; a la izquierda el paso, su pregunta y sus
temas; en el centro el artefacto (caja gris, monoespaciado) con la flecha al
siguiente; a la derecha el ejemplo del caso, las notas y las remisiones.

Uso:  python3 Generadores/lgent.py      (desde la carpeta LG-ENT-Entorno)

El verificador (verificar_lgent.py) importa este módulo y usa la misma
maquetación: lo que se dibuja es lo que se verifica.
La tabla de anchos es la de LC-00 (Generadores/lc00.py), copiada sin cambios.
"""
import json
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', 'Complemento-Entorno-Contenedores-Git-CI')
DEF = os.environ.get('LGENT_DEF') or os.path.join(RAIZ, 'LG-ENT.def.json')
SVG = os.path.join(RAIZ, 'LG-ENT.svg')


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


def fuente(fam, peso):
    return fam + ('-b' if peso == 'b' else '')


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fuente(fam, peso)]
    return sum(tabla.get(c, 1300) for c in t) / 2048.0 * px * MARGEN


def limpiar(t):
    """Los capítulos escriben el código entre comillas invertidas; la pizarra no."""
    return t.replace('`', '')


def partir(t, fam, peso, px, ancho, sangria_cont=''):
    """Parte un texto en renglones que entran en `ancho` px."""
    t = limpiar(t)
    if ancho_texto(t, fam, peso, px) <= ancho:
        return [t]
    lineas, cur = [], ''
    for w in t.split(' '):
        cand = w if not cur else cur + ' ' + w
        if ancho_texto(cand, fam, peso, px) <= ancho or not cur.strip():
            cur = cand
        else:
            lineas.append(cur)
            cur = sangria_cont + w
    if cur:
        lineas.append(cur)
    return lineas


# ---------------------------------------------------------------------------
# Geometría (px de la versión de pantalla: 2400 de ancho)
# ---------------------------------------------------------------------------
W = 2400
LX0, LX1 = 40, 960          # izquierda: paso, pregunta, temas, ramas
CX0, CX1 = 1000, 1480       # centro: artefactos y flechas
RX0, RX1 = 1540, 2330       # derecha: ejemplo, notas, remisiones
CXM = (CX0 + CX1) // 2
VUELTAX = 2368              # carril de la vuelta «se realimenta»
ASC, ALTO, INTER = 0.93, 1.17, 1.32   # ascendente, alto de renglón y avance, en em

# Tamaños: el cuerpo nunca baja de 22 px
T_ARCO, T_TITULO, T_SUB = 32, 50, 24
T_PARTE, T_PASO, T_FICHA, T_PREG = 32, 36, 22, 27
T_TEMA, T_ID, T_CUERPO, T_MONO, T_MONO_T = 26, 22, 23, 22, 24


class Pizarra:
    def __init__(self, d):
        self.d = d
        self.P = d['paleta']
        self.cajas = []    # dict(id, x0, y0, x1, y1, fill, stroke, sw, dash, tipo, padre)
        self.textos = []   # dict(x, y, t, px, fam, peso, color, caja, anchor, x0, y0, x1, y1)
        self.trazos = []   # dict(id, puntos, sw, color, dash, flecha, de, a, tipo)
        self.ids = {}
        self.alto = 0

    # --- primitivas --------------------------------------------------------
    def caja(self, id, x0, y0, x1, y1, fill='none', stroke='none', sw=1.5, dash=None,
             tipo='caja', padre=None, rx=0):
        c = dict(id=id, x0=x0, y0=y0, x1=x1, y1=y1, fill=fill, stroke=stroke, sw=sw,
                 dash=dash, tipo=tipo, padre=padre, rx=rx)
        self.cajas.append(c)
        if id:
            self.ids[id] = c
        return c

    def texto(self, x, y, t, px, fam='sans', peso='n', color=None, caja=None, anchor='start'):
        t = limpiar(t)
        w = ancho_texto(t, fam, peso, px)
        x0 = x - w / 2 if anchor == 'middle' else x
        r = dict(x=x, y=y, t=t, px=px, fam=fam, peso=peso, color=color or self.P['tinta'],
                 caja=caja, anchor=anchor, x0=x0, y0=y, x1=x0 + w, y1=y + px * ALTO)
        self.textos.append(r)
        return r

    def parrafo(self, x, y, ancho, t, px, fam='sans', peso='n', color=None, caja=None,
                sangria_cont=''):
        for ln in partir(t, fam, peso, px, ancho, sangria_cont):
            self.texto(x, y, ln, px, fam, peso, color, caja)
            y += px * INTER
        return y

    def trazo(self, puntos, sw=1.6, color=None, dash=None, flecha=False, de=None, a=None,
              tipo='flecha', id=None):
        self.trazos.append(dict(id=id, puntos=puntos, sw=sw, color=color or self.P['linea'],
                                dash=dash, flecha=flecha, de=de, a=a, tipo=tipo))

    def cita(self, x, y, ancho, t, px, caja, color=None):
        """Texto con la barra gris a la izquierda, como las citas del mapa-simple."""
        y0 = y
        y = self.parrafo(x + 22, y, ancho - 22, t, px, color=color, caja=caja)
        self.caja(None, x, y0 + 2, x + 6, y - px * (INTER - ALTO) - 2, fill=self.P['barra'],
                  tipo='barra', padre=caja)
        return y

    # --- piezas --------------------------------------------------------------
    def nota(self, id, x0, y, x1, titulo, lineas, padre):
        pad = 18
        c = self.caja(id, x0, y, x1, y, fill=self.P['nota'], stroke=self.P['notaBorde'],
                      sw=1.5, tipo='nota', padre=padre)
        yy = self.parrafo(x0 + pad, y + pad, x1 - x0 - 2 * pad, titulo, T_CUERPO, peso='b', caja=id)
        for ln in lineas:
            yy = self.parrafo(x0 + pad, yy + 2, x1 - x0 - 2 * pad, ln, T_ID, caja=id)
        c['y1'] = yy + pad - T_ID * (INTER - ALTO)
        return c['y1']

    def artefacto(self, a, y, padre):
        pad = 18
        ancho = CX1 - CX0 - 2 * pad
        c = self.caja(a['id'], CX0, y, CX1, y, fill=self.P['caja'], stroke=self.P['cajaBorde'],
                      sw=1.4, dash='8 6' if a.get('punteado') else None, tipo='artefacto',
                      padre=padre)
        yy = y + pad
        for ln in partir(a['titulo'], 'mono', 'b', T_MONO_T, ancho):
            self.texto(CXM, yy, ln, T_MONO_T, 'mono', 'b', caja=a['id'], anchor='middle')
            yy += T_MONO_T * INTER
        yy += 8
        for ln in a['lineas']:
            sang = ' ' * (len(ln) - len(ln.lstrip(' '))) + '  '
            yy = self.parrafo(CX0 + pad, yy, ancho, ln, T_MONO, 'mono', caja=a['id'],
                              sangria_cont=sang) if ln else yy + T_MONO * 0.6
        c['y1'] = yy + pad - T_MONO * (INTER - ALTO)
        return c

    def malo_bueno(self, x0, y, x1, malo, bueno, padre, id):
        medio = (x0 + x1) / 2
        ya = self.caja(id + '-malo', x0, y, medio - 12, y, tipo='mb', padre=padre)
        yb = self.caja(id + '-bueno', medio + 12, y, x1, y, tipo='mb', padre=padre)
        y1 = self.texto(x0, y, 'Malo:', T_ID, peso='b', caja=ya['id'])['y1']
        y1 = self.parrafo(x0, y + T_ID * INTER, medio - 12 - x0, malo, T_ID, caja=ya['id'])
        y2 = self.texto(medio + 12, y, 'Bueno:', T_ID, peso='b', caja=yb['id'])['y1']
        y2 = self.parrafo(medio + 12, y + T_ID * INTER, x1 - medio - 12, bueno, T_ID, caja=yb['id'])
        fin = max(y1, y2) - T_ID * (INTER - ALTO)
        ya['y1'] = yb['y1'] = fin
        self.trazo([(medio, y + 2), (medio, fin)], sw=1.2, color=self.P['separador'], tipo='filete')
        return fin

    def ramas(self, r, y, padre):
        x0, x1 = LX0 + 24, LX1
        cab = self.caja(r['id'], x0, y, x1, y, tipo='rama', padre=padre)
        y = self.parrafo(x0, y, x1 - x0, r['de'], T_CUERPO, peso='b', caja=r['id'])
        cab['y1'] = y - T_CUERPO * (INTER - ALTO)
        n = len(r['items'])
        hueco = 30
        aw = (x1 - x0 - hueco * (n - 1)) / n
        yb = cab['y1'] + 44
        centros = [x0 + i * (aw + hueco) + aw / 2 for i in range(n)]
        xm = (centros[0] + centros[-1]) / 2
        fin = yb
        for i, it in enumerate(r['items']):
            ix0 = x0 + i * (aw + hueco)
            iid = '%s-%d' % (r['id'], i + 1)
            self.trazo([(xm, cab['y1']), (xm, cab['y1'] + 20), (centros[i], cab['y1'] + 20),
                        (centros[i], yb)], sw=1.4, flecha=True, de=r['id'], a=iid, tipo='rama')
            c = self.caja(iid, ix0, yb, ix0 + aw, yb, fill=self.P['caja'], stroke='none',
                          tipo='ramita', padre=padre)
            yy = self.parrafo(ix0 + 14, yb + 12, aw - 28, '• ' + it['titulo'], T_CUERPO, peso='b',
                              caja=iid)
            yy = self.parrafo(ix0 + 14, yy, aw - 28, it['texto'], T_ID, caja=iid)
            c['y1'] = yy + 12 - T_ID * (INTER - ALTO)
            fin = max(fin, c['y1'])
        for i in range(n):
            self.ids['%s-%d' % (r['id'], i + 1)]['y1'] = fin
        return fin

    def remision(self, t, y, padre, n):
        pad = 10
        id = '%s-rem%d' % (padre, n)
        c = self.caja(id, RX0, y, RX1, y, fill='#FFFFFF', stroke=self.P['cajaBorde'], sw=1.2,
                      tipo='remision', padre=padre, rx=6)
        yy = self.parrafo(RX0 + pad, y + pad, RX1 - RX0 - 2 * pad, t, T_ID, color=self.P['secundario'],
                          caja=id, sangria_cont='   ')
        c['y1'] = yy + pad - T_ID * (INTER - ALTO)
        # la caja se ajusta al texto si es de un solo renglón
        mis = [x for x in self.textos if x['caja'] == id]
        if len(mis) == 1:
            c['x1'] = mis[0]['x1'] + pad
        return c['y1']

    # --- composición -----------------------------------------------------------
    def componer(self):
        d, P = self.d, self.P
        m = d['meta']
        y = 44
        # Cabecera: el arco arriba, como el mapa-simple
        cab = self.caja('CABECERA', LX0, y, RX1, y, tipo='zona')
        izq = self.caja('CAB-IZQ', LX0, y, CX1, y, tipo='zona', padre='CABECERA')
        yy = self.parrafo(LX0, y, CX1 - LX0, m['arco'][0].upper() + m['arco'][1:], T_ARCO,
                          color=P['secundario'], caja='CAB-IZQ')
        yy = self.parrafo(LX0, yy + 18, CX1 - LX0, m['titulo'], T_TITULO, peso='b', caja='CAB-IZQ')
        yy = self.parrafo(LX0, yy + 4, CX1 - LX0, m['subtitulo'], T_SUB, color=P['secundario'],
                          caja='CAB-IZQ')
        yy = self.parrafo(LX0, yy + 22, CX1 - LX0, 'La pregunta que abre:', T_CUERPO, peso='b',
                          caja='CAB-IZQ')
        yy = self.cita(LX0, yy + 4, CX1 - LX0, m['pregunta'], 30, 'CAB-IZQ')
        yy = self.parrafo(LX0, yy + 18, CX1 - LX0, 'La tesis:', T_CUERPO, peso='b', caja='CAB-IZQ')
        yy = self.cita(LX0, yy + 4, CX1 - LX0, m['tesis'], 25, 'CAB-IZQ')
        izq['y1'] = yy
        der = self.caja('CAB-DER', RX0, y, RX1, y, tipo='zona', padre='CABECERA')
        yd = y
        for n in d['notas_cabecera']:
            yd = self.nota(n['id'], RX0, yd, RX1, n['titulo'], n['lineas'], 'CAB-DER') + 20
        der['y1'] = yd
        y = max(yy, yd) + 30
        cab['y1'] = y

        vuelta_y = None
        ultimo_art = None
        for parte in d['partes']:
            self.trazo([(LX0, y), (RX1, y)], sw=3, color=P['tinta'], tipo='separador')
            y = self.parrafo(LX0, y + 18, LX1 - LX0, parte['titulo'], T_PARTE, peso='b',
                             caja=self.caja(parte['id'], LX0, y + 18, LX1, y + 18, tipo='zona')['id'])
            self.ids[parte['id']]['y1'] = y
            y += 6
            for i, paso in enumerate(parte['pasos']):
                if i > 0:
                    self.trazo([(LX0, y), (RX1, y)], sw=1.2, color=P['separador'], tipo='separador')
                recibe = d['ciclo']['a'] in [a['id'] for a in paso['artefactos']]
                y, ultimo_art, vy = self.paso(paso, y, recibe, ultimo_art)
                if vy:
                    vuelta_y = vy
            if parte.get('destino'):
                self.trazo([(LX0, y), (RX1, y)], sw=1.2, color=P['separador'], tipo='separador')
                y = self.destino(parte['destino'], y, ultimo_art)
                ultimo_art = None   # la guía 2 empieza otra cadena
            # la vuelta del ciclo sale del paso 6 (después del último)
        self.vuelta(vuelta_y)
        y = self.pie(y)
        self.alto = int(y + 40)

    def paso(self, p, y, recibe, anterior):
        P = self.P
        top = y
        reserva = 64 if recibe else 0
        y0 = top + 30 + reserva
        band = self.caja('BANDA-' + p['id'], LX0, top, RX1, top, tipo='zona')
        L = self.caja('L-' + p['id'], LX0, y0, LX1, y0, tipo='zona', padre=band['id'])
        C = self.caja('C-' + p['id'], CX0, y0, CX1, y0, tipo='zona', padre=band['id'])
        R = self.caja('R-' + p['id'], RX0, y0, RX1, y0, tipo='zona', padre=band['id'])
        # izquierda
        yl = self.parrafo(LX0, y0, LX1 - LX0, 'Paso %d: %s' % (p['n'], p['nombre']), T_PASO,
                          peso='b', caja=L['id'])
        yl = self.parrafo(LX0, yl + 2, LX1 - LX0, p['ficha'], T_FICHA, color=P['secundario'],
                          caja=L['id'])
        yl = self.cita(LX0, yl + 10, LX1 - LX0, p['pregunta'], T_PREG, L['id'])
        yl += 14
        for t in p['temas']:
            tid = 'TEMA-' + t['id']
            c = self.caja(tid, LX0 + 24, yl, LX1, yl, tipo='tema', padre=L['id'])
            yy = self.texto(LX0 + 24, yl, t['id'], T_ID, color=P['secundario'], caja=tid)['y1'] + 2
            yy = self.parrafo(LX0 + 24, yy, LX1 - LX0 - 24, t['titulo'], T_TEMA, peso='b', caja=tid)
            yy = self.parrafo(LX0 + 24, yy, LX1 - LX0 - 24, t['es'], T_CUERPO, caja=tid)
            if t.get('malo'):
                yy = self.malo_bueno(LX0 + 48, yy + 8, LX1, t['malo'], t['bueno'], tid,
                                     'MB-' + t['id']) + 6
            c['y1'] = yy - T_CUERPO * (INTER - ALTO)
            # viñeta del tema: un cuadradito como los conceptos del mapa-simple
            self.caja(None, LX0 + 4, c['y0'] + 6, LX0 + 14, c['y0'] + 16, fill=P['tinta'],
                      tipo='vineta', padre=L['id'])
            yl = c['y1'] + 18
        if p['guias']:
            g = self.caja('GUIAS-' + p['id'], LX0 + 24, yl, LX1, yl, tipo='zona', padre=L['id'])
            for t in p['guias']:
                yl = self.cita(LX0 + 24, yl, LX1 - LX0 - 24, t, T_CUERPO, g['id'],
                               color=P['secundario']) + 4
            g['y1'] = yl
            yl += 14
        if p.get('ramas'):
            yl = self.ramas(p['ramas'], yl + 6, L['id']) + 10
        L['y1'] = yl
        # centro: artefactos encadenados
        yc = y0
        prev = anterior
        for a in p['artefactos']:
            c = self.artefacto(a, yc, C['id'])
            if prev is not None:
                self.trazo([(CXM, prev['y1']), (CXM, c['y0'])], sw=1.8, flecha=True,
                           de=prev['id'], a=c['id'],
                           dash='8 6' if a.get('punteado') else None)
            prev = c
            yc = c['y1'] + 70
        C['y1'] = yc - 70
        # derecha
        yr = y0
        e = p['ejemplo']
        yr = self.parrafo(RX0, yr, RX1 - RX0, 'Ejemplo del caso:', T_CUERPO, peso='b', caja=R['id'])
        yr = self.cita(RX0, yr + 4, RX1 - RX0, e['texto'], 24, R['id'])
        yr = self.parrafo(RX0 + 22, yr, RX1 - RX0 - 22, '— ' + e['marca'], T_ID,
                          color=P['secundario'], caja=R['id']) + 16
        for n in p['notas']:
            yr = self.nota(n['id'], RX0, yr, RX1, n['titulo'], n['lineas'], R['id']) + 18
        if p['remisiones']:
            yr = self.parrafo(RX0, yr, RX1 - RX0, 'Remisiones:', T_CUERPO, peso='b', caja=R['id'])
            for k, t in enumerate(p['remisiones']):
                yr = self.remision(t, yr + 2, R['id'], k + 1) + 8
        vuelta_y = None
        if p['id'] == self.paso_de_vuelta():
            ci = self.d['ciclo']
            yr = self.parrafo(RX0, yr + 10, RX1 - RX0, '↺ ' + ci['texto'], 26, peso='b',
                              caja=R['id'])
            yr = self.parrafo(RX0, yr, RX1 - RX0, ci['explicacion'], T_CUERPO, caja=R['id'])
        R['y1'] = yr
        fondo = max(yl, yc - 70, yr) + 50
        for z in (L, C, R):
            z['y1'] = max(z['y1'], z['y0'])
        band['y1'] = fondo
        if p['id'] == self.paso_de_vuelta():
            vuelta_y = fondo - 22
        if recibe:
            self.recibe_y = top + 44
            self.texto(RX0, top + 14, '↓ ' + self.d['ciclo']['texto'] + ': vuelve desde el paso 6 (CI)',
                       T_ID, peso='b', color=P['secundario'],
                       caja=self.caja('VUELTA-ROT', RX0, top + 10, RX1, top + 42, tipo='zona',
                                      padre=band['id'])['id'])
        return fondo, prev, vuelta_y

    def paso_de_vuelta(self):
        de = self.d['ciclo']['de']
        for parte in self.d['partes']:
            for p in parte['pasos']:
                if de in [a['id'] for a in p['artefactos']]:
                    return p['id']

    def destino(self, ds, y, anterior):
        P = self.P
        y0 = y + 40
        L = self.caja('L-DESTINO', LX0, y0, LX1, y0, tipo='zona')
        yl = self.parrafo(LX0, y0, LX1 - LX0, 'Llegada', T_PASO, peso='b', caja=L['id'])
        for ln in ds['lineas']:
            yl = self.cita(LX0, yl + 8, LX1 - LX0, ln, T_CUERPO, L['id'])
        L['y1'] = yl
        pad = 30
        c = self.caja(ds['id'], CX0, y0, RX1, y0, fill=P['destino'], stroke=P['tinta'], sw=3.5,
                      tipo='destino')
        yy = self.parrafo(CX0 + pad, y0 + pad, RX1 - CX0 - 2 * pad, ds['titulo'], 44, peso='b',
                          caja=ds['id'])
        yy = self.parrafo(CX0 + pad, yy + 10, RX1 - CX0 - 2 * pad, ds['lista_titulo'], 25,
                          peso='b', caja=ds['id'])
        for it in ds['lista']:
            yy = self.parrafo(CX0 + pad, yy + 2, RX1 - CX0 - 2 * pad, '• ' + it, 25, caja=ds['id'],
                              sangria_cont='   ')
        c['y1'] = yy + pad
        if anterior is not None:
            self.trazo([(CXM, anterior['y1']), (CXM, c['y0'])], sw=2.2, flecha=True,
                       de=anterior['id'], a=ds['id'])
        return max(c['y1'], yl) + 50

    def vuelta(self, yv):
        ci = self.d['ciclo']
        de, a = self.ids[ci['de']], self.ids[ci['a']]
        pts = [(CXM, de['y1']), (CXM, yv), (VUELTAX, yv), (VUELTAX, self.recibe_y),
               (CXM, self.recibe_y), (CXM, a['y0'])]
        self.trazo(pts, sw=2.2, flecha=True, de=de['id'], a=a['id'], tipo='vuelta', id=ci['id'],
                   dash='12 7')

    def pie(self, y):
        P, d = self.P, self.d
        self.trazo([(LX0, y), (RX1, y)], sw=3, color=P['tinta'], tipo='separador')
        y += 30
        en = d['entrantes']
        z = self.caja(en['id'], LX0, y, RX1, y, tipo='zona')
        yy = self.parrafo(LX0, y, RX1 - LX0, en['titulo'], 28, peso='b', caja=en['id'])
        for ln in en['lineas']:
            yy = self.parrafo(LX0 + 24, yy + 4, RX1 - LX0 - 24, '• ' + ln, T_CUERPO, caja=en['id'],
                              sangria_cont='   ')
        z['y1'] = yy
        y = yy + 30
        # leyenda en dos columnas, a la izquierda; rótulo a la derecha
        ley = self.caja('LEYENDA', LX0, y, CX1, y, tipo='zona')
        yy = self.parrafo(LX0, y, CX1 - LX0, 'Cómo se lee', 28, peso='b', caja='LEYENDA')
        col_w = (CX1 - LX0) / 2
        filas = (len(d['leyenda']) + 1) // 2
        y_ini = yy + 10
        yfin = y_ini
        for k, it in enumerate(d['leyenda']):
            col, fila = k // filas, k % filas
            x = LX0 + col * col_w
            yk = y_ini + fila * 62
            self.simbolo(it['simbolo'], x, yk + 4)
            fin = self.parrafo(x + 104, yk, col_w - 124, it['texto'], T_ID, caja='LEYENDA')
            yfin = max(yfin, fin, yk + 44)
        ley['y1'] = yfin
        rot = self.caja('ROTULO', RX0, y + 40, RX1, y + 40, fill='#FFFFFF', stroke=P['tinta'],
                        sw=2, tipo='rotulo')
        yr = self.parrafo(RX0 + 20, y + 60, RX1 - RX0 - 40, d['meta']['rotulo'], 25, peso='b',
                          caja='ROTULO')
        yr = self.parrafo(RX0 + 20, yr + 6, RX1 - RX0 - 40, 'Fuentes: ' + d['meta']['pie_fuentes'], T_ID,
                          color=P['secundario'], caja='ROTULO')
        rot['y1'] = yr + 16
        return max(yfin, rot['y1'])

    def simbolo(self, s, x, y):
        P = self.P
        x1, y1 = x + 84, y + 34
        if s == 'paso':
            self.texto(x, y + 4, 'Paso n', T_ID, peso='b', caja=self.caja('SIM-paso', x, y, x1, y1,
                       tipo='simbolo', padre='LEYENDA')['id'])
        elif s in ('caja', 'punteada'):
            self.caja('SIM-' + s, x, y, x1, y1, fill=P['caja'], stroke=P['cajaBorde'], sw=1.4,
                      dash='8 6' if s == 'punteada' else None, tipo='simbolo', padre='LEYENDA')
        elif s == 'nota':
            self.caja('SIM-nota', x, y, x1, y1, fill='#FFFFFF', stroke=P['notaBorde'], sw=1.5,
                      tipo='simbolo', padre='LEYENDA')
        elif s == 'remision':
            c = self.caja('SIM-remision', x, y, x1, y1, fill='#FFFFFF', stroke=P['cajaBorde'], sw=1.2,
                          tipo='simbolo', padre='LEYENDA', rx=6)
            self.texto(x + 8, y + 5, '→ g. n', T_ID, color=P['secundario'], caja=c['id'])
        elif s == 'flecha':
            self.trazo([(x, y + 17), (x1, y + 17)], sw=1.8, flecha=True, tipo='simbolo')
        elif s == 'vuelta':
            self.trazo([(x, y + 30), (x1, y + 30), (x1, y + 4), (x + 10, y + 4)], sw=2.2,
                       flecha=True, dash='12 7', tipo='simbolo')
        elif s == 'ficha':
            self.texto(x, y + 4, 'E4 · C1', T_ID, color=P['secundario'],
                       caja=self.caja('SIM-ficha', x, y, x1, y1, tipo='simbolo',
                                      padre='LEYENDA')['id'])
        elif s == 'cita':
            c = self.caja('SIM-cita', x, y, x1, y1, tipo='simbolo', padre='LEYENDA')
            self.caja(None, x, y, x + 6, y1, fill=P['barra'], tipo='barra', padre=c['id'])
            self.texto(x + 20, y + 4, '«…»', T_ID, caja=c['id'])


# ---------------------------------------------------------------------------
# SVG
# ---------------------------------------------------------------------------
def f2(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


FAMILIA = {'sans': 'DejaVu Sans', 'mono': 'DejaVu Sans Mono'}


def svg(pz):
    P = pz.P
    out = ['<?xml version="1.0" encoding="UTF-8"?>',
           '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">'
           % (W, pz.alto, W, pz.alto),
           '<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="9" '
           'markerHeight="9" orient="auto-start-reverse" markerUnits="userSpaceOnUse">'
           '<path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker>'
           '<marker id="puntag" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="16" '
           'markerHeight="16" orient="auto-start-reverse" markerUnits="userSpaceOnUse">'
           '<path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>' % (P['linea'], P['linea']),
           '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, pz.alto, P['fondo'])]
    for c in pz.cajas:
        if c['fill'] == 'none' and c['stroke'] == 'none':
            continue
        a = '<rect x="%s" y="%s" width="%s" height="%s" fill="%s"' % (
            f2(c['x0']), f2(c['y0']), f2(c['x1'] - c['x0']), f2(c['y1'] - c['y0']), c['fill'])
        if c['stroke'] != 'none':
            a += ' stroke="%s" stroke-width="%s"' % (c['stroke'], f2(c['sw']))
        if c['dash']:
            a += ' stroke-dasharray="%s"' % c['dash']
        if c['rx']:
            a += ' rx="%s"' % c['rx']
        out.append(a + '/>')
    for t in pz.trazos:
        pts = ' '.join('%s,%s' % (f2(x), f2(y)) for x, y in t['puntos'])
        a = '<polyline points="%s" fill="none" stroke="%s" stroke-width="%s"' % (pts, t['color'],
                                                                                  f2(t['sw']))
        if t['dash']:
            a += ' stroke-dasharray="%s"' % t['dash']
        if t['flecha']:
            a += ' marker-end="url(#%s)"' % ('puntag' if t['sw'] >= 2 else 'punta')
        out.append(a + '/>')
    for t in pz.textos:
        a = '<text x="%s" y="%s" font-family="%s" font-size="%d" fill="%s"' % (
            f2(t['x']), f2(t['y'] + t['px'] * ASC), FAMILIA[t['fam']], t['px'], t['color'])
        if t['peso'] == 'b':
            a += ' font-weight="bold"'
        if t['anchor'] != 'start':
            a += ' text-anchor="%s"' % t['anchor']
        out.append(a + ' xml:space="preserve">%s</text>' % escape(t['t']))
    out.append('</svg>')
    return '\n'.join(out) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as f:
        return json.load(f)


def maquetar(ruta=DEF):
    pz = Pizarra(cargar(ruta))
    pz.componer()
    return pz


def main():
    pz = maquetar()
    with open(SVG, 'w', encoding='utf-8') as f:
        f.write(svg(pz))
    print('LG-ENT.svg: %d x %d px, %d formas, %d renglones, %d trazos'
          % (W, pz.alto, len(pz.cajas), len(pz.textos), len(pz.trazos)))


if __name__ == '__main__':
    sys.exit(main())
