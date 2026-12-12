#!/usr/bin/env python3
"""LG-05E 1.3 · compositor de la pizarra «C · SDD (Spec Kit)».

Lee ../LG-05E.def.json y escribe ../LG-05E.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/lg05e.py           (desde la carpeta LG-05E-SDD-Estandar)

Copia adaptada de LG-05-Desarrollo-Con-SDD/Generadores/lg05.py: la misma maquetación por pasos, la misma caja de artefacto y el mismo
estilo, para poner las dos láminas lado a lado. Cambia: la banda de producto se
reemplaza por el mapa de la estructura (zona de dos columnas con un tipo nuevo,
«capas»); la bajada es sólo texto, porque la cadena arranca en la funcionalidad;
el id del tema es opcional, y el rótulo «Asistente:» de la caja se fija en la
definición (meta.rotulo_agente). Se suma la opción de poner id a cada renglón
para medir el ancho estimado contra Inkscape (R4).

1.2: una columna a la derecha del ciclo con el árbol completo del
proyecto («arbol» en la definición): carpetas, archivos y sus partes, cada uno
con la etiqueta del paso que lo produce (SK-n). El lienzo se ensancha; el ciclo
conserva su ancho (lienzo.ancho_ciclo) y la cabecera y el pie van a lo ancho.

Hereda de LC-00 (Generadores/lc00.py), por LG-05,: la tabla de anchos por carácter de
DejaVu Sans, copiada sin cambios, el margen del 3 % y la idea de que el
verificador importe este módulo y use la misma maquetación. La maquetación es
otra: la de la pizarra, un descenso vertical por pasos con tres
columnas (paso y temas · artefacto · ejemplo, notas y remisiones).
"""
import json
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '05-Desarrollo-Con-SDD')
DEF = os.path.join(RAIZ, 'LG-05E.def.json')
SVG = os.path.join(RAIZ, 'LG-05E.svg')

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




INTER = 1.3          # alto del renglón, en em
BASE = 1.0           # de la cabeza del renglón a la línea de base, en em


# ---------------------------------------------------------------------------
# La pizarra
# ---------------------------------------------------------------------------
class Pizarra:
    def __init__(self, d):
        self.d = d
        self.W = d['lienzo']['ancho']
        # 1.2: el ciclo conserva su ancho; a la derecha, la columna del árbol
        self.Wc = d['lienzo'].get('ancho_ciclo', self.W)
        self.M = d['lienzo']['margen']
        self.col = d['columnas']
        self.est = d['estilos']
        self.pal = d['paleta']
        self.gap = d['lienzo']['separacion_items']
        self.formas = []      # rectángulos
        self.textos = []      # renglones
        self.trazos = []      # líneas y flechas
        self.elementos = []   # bloques de primer nivel (items), para el verificador
        self.artefactos = {}  # id -> caja
        self.orden_art = []   # orden de aparición en la columna central
        self.banda = {}       # id -> caja de las cajas de la banda
        self.H = 0

    # -- utilidades --------------------------------------------------------
    def color(self, k):
        return self.pal.get(k, k)

    def envolver(self, texto, fam, peso, px, ancho):
        lineas = []
        for parrafo in texto.split('\n'):
            # LG-05E: la sangría de un renglón (espacios al principio) se conserva
            # como espacios duros, que el SVG no colapsa; fuera de la tabla
            # cuentan 1300, por encima del ancho real.
            sangria = len(parrafo) - len(parrafo.lstrip(' '))
            if sangria:
                parrafo = '\u00a0' * sangria + parrafo[sangria:]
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

    def escribir(self, x, y, ancho, texto, estilo, fondo='blanco', dueno=None,
                 ancla='start', limite=None):
        """Escribe un párrafo con cabeza en y. Devuelve el y de abajo."""
        e = self.est[estilo]
        px, fam, peso = e['px'], e['fam'], e.get('peso', 'n')
        lh = px * INTER
        lineas = self.envolver(texto, fam, peso, px, ancho)
        for li in lineas:
            w = ancho_texto(li, fam, peso, px)
            x0 = x if ancla == 'start' else x - w / 2
            self.textos.append({
                'x': x, 'base': y + px * BASE, 'texto': li, 'fam': fam, 'peso': peso,
                'px': px, 'color': self.color(e.get('color', 'tinta')), 'ancla': ancla,
                'caja': (x0, y, x0 + w, y + lh), 'fondo': self.color(fondo),
                'dueno': dueno, 'estilo': estilo,
                'limite': limite or ((x, x + ancho) if ancla == 'start' else (x - ancho / 2, x + ancho / 2)),
            })
            y += lh
        return y

    def rect(self, caja, relleno='blanco', borde=None, grosor=1.5, rx=0, id=None, clase='caja'):
        self.formas.append({'caja': caja, 'relleno': self.color(relleno),
                            'borde': self.color(borde) if borde else None,
                            'grosor': grosor, 'rx': rx, 'id': id, 'clase': clase})

    def trazo(self, puntos, flecha=False, color='tinta', grosor=2, guiones=False, id=None, clase='trazo'):
        self.trazos.append({'puntos': puntos, 'flecha': flecha, 'color': self.color(color),
                            'grosor': grosor, 'guiones': guiones, 'id': id, 'clase': clase})

    def registrar(self, it, caja, columna):
        self.elementos.append({'t': it['t'], 'id': it.get('id'), 'caja': caja,
                               'columna': columna, 'item': it})

    # -- elementos ---------------------------------------------------------
    def item(self, it, x0, x1, y, columna):
        w = x1 - x0
        t = it['t']
        top = y
        f = getattr(self, 'i_' + t)
        y = f(it, x0, x1, w, y)
        self.registrar(it, (x0, top, x1, y), columna)
        return y

    def i_paso(self, it, x0, x1, w, y):
        y = self.escribir(x0, y, w, 'Paso %d: %s' % (it['n'], it['nombre']), 'paso', dueno=it['id'])
        y = self.escribir(x0, y + 2, w, '%s · %s' % (it['id'], it['parte']), 'id', dueno=it['id'])
        y += 12
        top = y
        y = self.escribir(x0 + 22, y + 4, w - 22, 'Pregunta que responde:', 'rotulo', dueno=it['id'])
        y = self.escribir(x0 + 22, y, w - 22, it['pregunta'], 'pregunta', dueno=it['id'])
        self.rect((x0, top, x0 + 6, y + 4), relleno='barra', clase='decoracion')
        return y + 4

    def i_tema(self, it, x0, x1, w, y):
        e = self.est['tema']
        lineas = self.envolver(it['titulo'], e['fam'], e.get('peso', 'n'), e['px'], w)
        tid = it.get('id')
        idw = ancho_texto(tid, self.est['id']['fam'], 'n', self.est['id']['px']) if tid else 0
        ultima = ancho_texto(lineas[-1], e['fam'], e.get('peso', 'n'), e['px'])
        y0 = y
        y = self.escribir(x0, y, w, it['titulo'], 'tema', dueno=tid)
        if not tid:
            pass
        elif ultima + 14 + idw <= w:
            # el id va en chico, en el mismo renglón que el final del título
            yb = y0 + (len(lineas) - 1) * e['px'] * INTER + (e['px'] - self.est['id']['px']) * BASE
            self.escribir(x0 + ultima + 14, yb, idw + 2, it['id'], 'id', dueno=it['id'])
        else:
            y = self.escribir(x0, y, w, it['id'], 'id', dueno=it['id'])
        y = self.escribir(x0, y + 4, w, it['es'], 'cuerpo', dueno=tid)
        if it.get('no_es'):
            top = y + 6
            y = self.escribir(x0 + 20, top, w - 20, 'No es: ' + it['no_es'], 'noes', dueno=tid)
            self.rect((x0 + 2, top + 2, x0 + 6, y - 2), relleno='barra-suave', clase='decoracion')
        return y

    def i_texto(self, it, x0, x1, w, y):
        return self.escribir(x0, y, w, it['texto'], it.get('estilo', 'cuerpo'))

    def i_nota(self, it, x0, x1, w, y):
        p = 18
        top = y
        idx = len(self.formas)
        y += p
        if it.get('titulo'):
            y = self.escribir(x0 + p, y, w - 2 * p, it['titulo'], 'nota-titulo', fondo='nota')
            y += 4
        for li in it['lineas']:
            y = self.escribir(x0 + p, y + 2, w - 2 * p, li, 'cuerpo', fondo='nota')
        y += p
        self.formas.insert(idx, {'caja': (x0, top, x1, y), 'relleno': self.color('nota'),
                                 'borde': None, 'grosor': 0, 'rx': 4, 'id': it.get('id'), 'clase': 'nota'})
        return y

    def i_rama(self, it, x0, x1, w, y):
        if it.get('raiz'):
            y = self.escribir(x0, y, w, it['raiz'], 'rama-raiz')
        ramas = it['ramas']
        n = len(ramas)
        g = 20
        cw = (w - g * (n - 1)) / n
        yh = y + 16
        centros = [x0 + i * (cw + g) + cw / 2 for i in range(n)]
        self.trazo([(x0 + w / 2, y + 2), (x0 + w / 2, yh)], grosor=1.5, clase='rama')
        self.trazo([(centros[0], yh), (centros[-1], yh)], grosor=1.5, clase='rama')
        ytop = yh + 18
        for c in centros:
            self.trazo([(c, yh), (c, ytop)], flecha=True, grosor=1.5, clase='rama')
        # primero se mide el alto de cada rama, después se dibuja igual
        altos = []
        marca_t = len(self.textos)
        for i, r in enumerate(ramas):
            bx = x0 + i * (cw + g)
            yy = self.escribir(bx + 12, ytop + 10, cw - 24, r['titulo'], 'rama-titulo')
            yy = self.escribir(bx + 12, yy + 2, cw - 24, r['texto'], 'cuerpo')
            altos.append(yy + 10)
        yb = max(altos)
        idx = len(self.formas)
        for i, r in enumerate(ramas):
            bx = x0 + i * (cw + g)
            self.formas.insert(idx, {'caja': (bx, ytop, bx + cw, yb), 'relleno': self.color('blanco'),
                                     'borde': self.color('linea-suave'), 'grosor': 1.5, 'rx': 4,
                                     'id': None, 'clase': 'rama-caja'})
        return yb

    def i_malobueno(self, it, x0, x1, w, y):
        g = 24
        lado = w >= 700
        cw = (w - g) / 2 if lado else w
        def mitad(bx, yy, rot, txt):
            yy = self.escribir(bx, yy, cw, rot, 'rotulo')
            top = yy + 2
            yy = self.escribir(bx + 18, top, cw - 18, txt, 'cuerpo')
            self.rect((bx, top + 2, bx + 4, yy - 2), relleno='barra-suave', clase='decoracion')
            return yy
        if it.get('titulo'):
            y = self.escribir(x0, y, w, it['titulo'], 'rotulo')
            y += 4
        if lado:
            ya = mitad(x0, y, 'Malo:', it['malo'])
            yb = mitad(x0 + cw + g, y, 'Bueno:', it['bueno'])
            y = max(ya, yb)
        else:
            y = mitad(x0, y, 'Malo:', it['malo'])
            y = mitad(x0, y + 6, 'Bueno:', it['bueno'])
        if it.get('marca'):
            y = self.escribir(x0, y + 4, w, it['marca'], 'marca')
        if it.get('fuente'):
            y = self.escribir(x0, y + 2, w, 'Fuente: ' + it['fuente'], 'fuente')
        return y

    def i_ejemplo(self, it, x0, x1, w, y):
        if it.get('rotulo'):
            y = self.escribir(x0, y, w, it['rotulo'], 'rotulo')
        top = y + 2
        y = self.escribir(x0 + 20, top, w - 20, it['cita'], it.get('estilo', 'cita'))
        self.rect((x0 + 2, top + 2, x0 + 6, y - 2), relleno='barra', clase='decoracion')
        if it.get('marca'):
            y = self.escribir(x0 + 20, y + 4, w - 20, it['marca'], 'marca')
        if it.get('fuente'):
            y = self.escribir(x0 + 20, y + 2, w - 20, 'Fuente: ' + it['fuente'], 'fuente')
        return y

    def i_artefacto(self, it, x0, x1, w, y):
        p = 16
        top = y
        idx = len(self.formas)
        y = self.escribir(x0 + p, y + p, w - 2 * p, it['titulo'], 'art-titulo', fondo='gris', dueno=it['id'])
        if it.get('lineas'):
            y += 4
            for li in it['lineas']:
                y = self.escribir(x0 + p, y, w - 2 * p, li, 'art-linea', fondo='gris', dueno=it['id'])
        if it.get('persona') or it.get('asistente'):
            y += 8
            self.trazo([(x0 + p, y), (x1 - p, y)], color='linea-suave', grosor=1, clase='separador')
            y += 8
            if it.get('persona'):
                y = self.escribir(x0 + p, y, w - 2 * p, 'Persona: ' + it['persona'], 'quien', fondo='gris', dueno=it['id'])
            if it.get('asistente'):
                y = self.escribir(x0 + p, y + 2, w - 2 * p,
                                  self.d['meta'].get('rotulo_agente', 'Asistente') + ': ' + it['asistente'], 'quien', fondo='gris', dueno=it['id'])
        y += p
        caja = (x0, top, x1, y)
        self.formas.insert(idx, {'caja': caja, 'relleno': self.color('gris'), 'borde': None,
                                 'grosor': 0, 'rx': 3, 'id': it['id'], 'clase': 'artefacto'})
        self.artefactos[it['id']] = caja
        if it.get('cadena', True):
            self.orden_art.append(it['id'])
        return y

    def i_remisiones(self, it, x0, x1, w, y):
        e = self.est['remision']
        px = e['px']
        h = px * INTER + 10
        cx, cy = x0, y
        if it.get('rotulo'):
            er = self.est['remision-rot']
            rw = ancho_texto(it['rotulo'], er['fam'], er.get('peso', 'n'), er['px'])
            if rw > w * 0.3:
                # un rótulo largo va en su renglón, y las pastillas debajo
                cy = self.escribir(x0, cy, w, it['rotulo'], 'remision-rot') + 6
            else:
                self.escribir(cx, cy + 5, rw + 2, it['rotulo'], 'remision-rot')
                cx += rw + 14
        for r in it['items']:
            tw = ancho_texto(r, e['fam'], e.get('peso', 'n'), px)
            bw = tw + 24
            if cx + bw > x1 and cx > x0:
                cx = x0
                cy += h + 8
            self.rect((cx, cy, cx + bw, cy + h), relleno='blanco', borde='remision-borde', grosor=1.2,
                      rx=h / 2, clase='remision')
            self.escribir(cx + 12, cy + 5, tw + 2, r, 'remision', limite=(cx + 12, cx + bw - 12))
            cx += bw + 10
        return cy + h

    def i_tabla(self, it, x0, x1, w, y):
        anchos = [a * w for a in it['anchos']]
        filas = ([it['encabezado']] if it.get('encabezado') else []) + it['filas']
        if it.get('titulo'):
            y = self.escribir(x0, y, w, it['titulo'], 'rotulo')
            y += 4
        for k, fila in enumerate(filas):
            est = 'tabla-enc' if (k == 0 and it.get('encabezado')) else 'tabla'
            cx = x0
            fin = y
            for j, celda in enumerate(fila):
                fin = max(fin, self.escribir(cx + 6, y + 4, anchos[j] - 12, celda, est))
                cx += anchos[j]
            y = fin + 4
            self.trazo([(x0, y), (x1, y)], color='linea-suave', grosor=1, clase='separador')
        return y

    # -- regiones ----------------------------------------------------------
    def cabecera(self, y):
        x0, x1 = self.M, self.Wc - self.M   # 1.2: la cabecera es la del ciclo
        for it in self.d['cabecera']:
            y = self.item(it, x0, x1, y, 'cabecera') + self.gap
        return y

    def i_capas(self, it, x0, x1, w, y):
        """LG-05E: el mapa de la estructura como estratos, de arriba (quién
        orquesta) abajo (los artefactos en el repo). Cada capa es una caja gris
        con el nombre en monoespaciada a la izquierda y el texto a la derecha.
        Sin flechas: una capa no produce la siguiente."""
        if it.get('titulo'):
            y = self.escribir(x0, y, w, it['titulo'], 'banda-titulo')
            y += 10
        p = 12
        g = 10
        nw = it.get('ancho_nombre', 300)
        for c in it['capas']:
            top = y
            idx = len(self.formas)
            ya = self.escribir(x0 + p, top + p, nw - p, c['nombre'], 'banda-art', fondo='gris', dueno=c['id'])
            yb = self.escribir(x0 + nw + 12, top + p, w - nw - 12 - p, c['texto'], 'banda-preg', fondo='gris',
                               dueno=c['id'])
            yb = max(ya, yb) + p
            caja = (x0, top, x1, yb)
            self.formas.insert(idx, {'caja': caja, 'relleno': self.color('gris'),
                                     'borde': self.color('tinta') if c.get('destacada') else None,
                                     'grosor': 2, 'rx': 3, 'id': c['id'], 'clase': 'capa'})
            self.banda[c['id']] = caja
            y = yb + g
        return y - g

    def zona_mapa(self, z, y, zona='mapa'):
        """LG-05E: zona del mapa de la estructura, en dos columnas propias.
        1.1: la usa también la zona de contraste SDLC ↔ SDD (zona='contraste')."""
        x0, x1 = self.M, self.Wc - self.M
        top = y
        y = self.escribir(x0, y, x1 - x0, z['titulo'], 'banda-titulo')
        self.registrar({'t': 'texto', 'id': z.get('id_titulo', 'MAPA-TITULO')}, (x0, top, x1, y), zona)
        y += 14
        fondos = []
        for nombre in ('a', 'b'):
            cx0, cx1 = z['columnas'][nombre]
            yy = y
            for it in z[nombre]:
                yy = self.item(it, cx0, cx1, yy, zona + '-' + nombre) + self.gap
            fondos.append(yy)
        return max(fondos)

    def i_banda(self, it, x0, x1, w, y):
        y = self.escribir(x0, y, w, it['titulo'], 'banda-titulo')
        y += 10
        cajas = it['cajas']
        n = len(cajas)
        g = 34
        cw = (w - g * (n - 1)) / n
        p = 12
        ytop = y
        alt = []
        idx = len(self.formas)
        for i, c in enumerate(cajas):
            bx = x0 + i * (cw + g)
            yy = self.escribir(bx + p, ytop + p, cw - 2 * p, c['artefacto'], 'banda-art', fondo=c.get('fondo', 'gris'))
            yy = self.escribir(bx + p, yy + 4, cw - 2 * p, c['pregunta'], 'banda-preg', fondo=c.get('fondo', 'gris'))
            alt.append(yy + p)
        yb = max(alt)
        for i, c in enumerate(cajas):
            bx = x0 + i * (cw + g)
            caja = (bx, ytop, bx + cw, yb)
            self.formas.insert(idx, {'caja': caja, 'relleno': self.color(c.get('fondo', 'gris')),
                                     'borde': self.color('tinta') if c.get('destacada') else None,
                                     'grosor': 2, 'rx': 3, 'id': c['id'], 'clase': 'banda-caja'})
            self.banda[c['id']] = caja
            if i + 1 < n:
                ya = ytop + 26
                self.trazo([(bx + cw + 2, ya), (bx + cw + g - 2, ya)], flecha=True, grosor=1.8,
                           id='%s>%s' % (c['id'], cajas[i + 1]['id']), clase='cadena-banda')
        y = yb + 10
        if it.get('remisiones'):
            y = self.i_remisiones({'items': it['remisiones'], 'rotulo': it.get('remisiones_rotulo')},
                                  x0, x1, w, y + 4)
        return y

    def fila(self, fila, y):
        fondos = []
        for nombre in ('izq', 'cen', 'der'):
            x0, x1 = self.col[nombre]
            yy = y
            previo = None
            for it in fila.get(nombre, []):
                if previo == 'artefacto' and it['t'] == 'artefacto':
                    yy += self.d['lienzo']['separacion_artefactos']   # lugar para ver la flecha
                yy = self.item(it, x0, x1, yy, nombre) + self.gap
                previo = it['t']
            fondos.append(yy)
        return max(fondos)

    def maquetar(self):
        d = self.d
        y = self.M
        y = self.cabecera(y)
        xc1 = self.Wc - self.M
        # LG-05E: el mapa de la estructura ocupa el lugar de la banda de producto
        self.trazo([(self.M, y), (xc1, y)], grosor=1.5, clase='division')
        y += 24
        # 1.2: la columna del árbol arranca arriba, a la altura del título
        y_arbol = self.M
        y = self.zona_mapa(d['mapa'], y) + 10
        # LG-05E 1.1: la zona chica de contraste SDLC ↔ SDD, si está
        if d.get('contraste'):
            self.trazo([(self.M, y), (xc1, y)], grosor=1.5, clase='division')
            y += 24
            y = self.zona_mapa(d['contraste'], y, zona='contraste') + 10
        # bajada: sólo texto, a lo ancho del ciclo; la cadena arranca en la funcionalidad (paso 2)
        baj = d['bajada']
        y0 = y
        yb = self.escribir(self.M, y0 + 8, self.Wc - 2 * self.M, baj['texto'], 'bajada')
        self.registrar({'t': 'bajada', 'id': 'BAJADA'}, (self.M, y0, xc1, yb), 'bajada')
        y = yb + 24
        # pasos
        for paso in d['pasos']:
            self.trazo([(self.M, y), (xc1, y)], grosor=1.5, clase='division')
            y += 30
            for f in paso['filas']:
                y = self.fila(f, y) + d['lienzo']['separacion_filas']
        # cadena de artefactos: desde la funcionalidad, en el orden del ciclo
        cx = (self.col['cen'][0] + self.col['cen'][1]) / 2
        if self.orden_art[0] != baj['entrada']:
            raise SystemExit('la cadena tiene que arrancar en la funcionalidad (%s)' % baj['entrada'])
        for a, b in zip(self.orden_art, self.orden_art[1:]):
            ca, cb = self.artefactos[a], self.artefactos[b]
            self.trazo([(cx, ca[3] + 2), (cx, cb[1] - 2)], flecha=True, grosor=2.2,
                       id='%s>%s' % (a, b), clase='cadena')
        # vueltas que se realimentan
        for v in d['vueltas']:
            s, t = self.artefactos[v['desde']], self.artefactos[v['hasta']]
            xc = self.col['carriles'][v['carril']]
            ys = s[1] + (s[3] - s[1]) * v['desde_y']
            yt = t[1] + (t[3] - t[1]) * v['hasta_y']
            self.trazo([(s[2] + 2, ys), (xc, ys), (xc, yt), (t[2] + 2, yt)], flecha=True,
                       grosor=2.2, guiones=True, id=v['id'], clase='vuelta')
        # 1.2: la columna del árbol del proyecto, a la derecha del ciclo
        if d.get('arbol'):
            ya = self.zona_arbol(d['arbol'], y_arbol)
            y = max(y, ya + 30)
            xd = d['arbol']['division_x']
            self.trazo([(xd, y_arbol), (xd, y - 10)], grosor=1.5, clase='division')
        # pie y rótulo
        self.trazo([(self.M, y), (self.W - self.M, y)], grosor=1.5, clase='division')
        y += 24
        pie = d['pie']
        rx0 = self.W - self.M - pie['rotulo_ancho']
        yp = self.escribir(self.M, y, rx0 - self.M - 40, pie['texto'], 'fuente')
        self.registrar({'t': 'pie', 'id': 'PIE'}, (self.M, y, rx0 - 40, yp), 'pie')
        idx = len(self.formas)
        yr = self.escribir(rx0 + 18, y + 14, pie['rotulo_ancho'] - 36, pie['rotulo'], 'rotulo-lamina')
        yr += 14
        self.formas.insert(idx, {'caja': (rx0, y, self.W - self.M, yr), 'relleno': self.color('blanco'),
                                 'borde': self.color('tinta'), 'grosor': 2, 'rx': 0, 'id': 'ROTULO',
                                 'clase': 'rotulo'})
        self.registrar({'t': 'rotulo', 'id': 'ROTULO'}, (rx0, y, self.W - self.M, yr), 'pie')
        self.H = int(max(yp, yr) + self.M)
        return self

    # -- 1.2: el árbol del proyecto -----------------------------------------
    def etiqueta_sk(self, sk, x1, y, dueno):
        """Pastilla chica con el paso (o los pasos) que producen la pieza,
        pegada al borde derecho x1. Devuelve (x izquierdo, y de abajo)."""
        e = self.est['etiqueta']
        texto = ' · '.join(sk)
        tw = ancho_texto(texto, e['fam'], e.get('peso', 'n'), e['px'])
        h = e['px'] * INTER + 6
        x0 = x1 - tw - 20
        self.rect((x0, y, x1, y + h), relleno='blanco', borde='remision-borde', grosor=1.2, rx=h / 2,
                  id=None, clase='etiqueta')
        self.escribir(x0 + 10, y + 3, tw + 2, texto, 'etiqueta', dueno=dueno, limite=(x0 + 10, x1 - 10))
        return x0, y + h

    def nodo_arbol(self, n, x0, x1, y, nid):
        """Una carpeta (renglón en negrita, sin caja) o un archivo (caja gris
        con sus partes adentro). Devuelve (y de abajo, y del medio del primer
        renglón, para la rama que le llega)."""
        archivo = n['tipo'] == 'archivo'
        p = self.d['arbol'].get('relleno', 10) if archivo else 0
        top = y
        idx = len(self.formas)
        fondo = 'gris' if archivo else 'blanco'
        e = self.est['arbol-nombre']
        hn = e['px'] * INTER
        # renglón de cabeza: nombre (y la marca, si la lleva) a la izquierda, etiqueta a la derecha
        xe, ye = self.etiqueta_sk(n['sk'], x1 - p, top + p + (hn - (self.est['etiqueta']['px'] * INTER + 6)) / 2,
                                  nid)
        wn = xe - 14 - (x0 + p)
        nombre = n['nombre']
        wnom = ancho_texto(nombre, e['fam'], e.get('peso', 'n'), e['px'])
        yy = self.escribir(x0 + p, top + p, wn, nombre, 'arbol-nombre', fondo=fondo, dueno=nid)
        ymid = top + p + hn / 2
        if n.get('marca'):
            em = self.est['marca']
            wm = ancho_texto(n['marca'], em['fam'], em.get('peso', 'n'), em['px'])
            if yy - (top + p) < hn * 1.5 and wnom + 16 + wm <= wn:
                self.escribir(x0 + p + wnom + 16, top + p + (e['px'] - em['px']) * BASE, wm + 2, n['marca'],
                              'marca', fondo=fondo, dueno=nid)
            else:
                yy = self.escribir(x0 + p, yy, wn, n['marca'], 'marca', fondo=fondo, dueno=nid)
        yy = max(yy, ye)
        if n.get('glosa'):
            yy = self.escribir(x0 + p, yy + 2, x1 - x0 - 2 * p, n['glosa'], 'arbol-glosa', fondo=fondo, dueno=nid)
        partes = n.get('partes', [])
        if partes:
            es = self.est['etiqueta']
            wsk = max(ancho_texto(' · '.join(q['sk']), es['fam'], es.get('peso', 'n'), es['px']) for q in partes)
            xt1 = x1 - p - wsk - 16
            yy += 6
            for k, q in enumerate(partes):
                if k:
                    self.trazo([(x0 + p, yy + 3), (x1 - p, yy + 3)], color='linea-suave', grosor=1,
                               clase='separador')
                    yy += 6
                ytop = yy
                yy = self.escribir(x0 + p, yy, xt1 - x0 - p, q['texto'], 'arbol-parte', fondo=fondo, dueno=nid)
                if q.get('detalle'):
                    yy = self.escribir(x0 + p + 18, yy, xt1 - x0 - p - 18, q['detalle'], 'arbol-glosa',
                                       fondo=fondo, dueno=nid)
                tsk = ' · '.join(q['sk'])
                w = ancho_texto(tsk, es['fam'], es.get('peso', 'n'), es['px'])
                self.escribir(x1 - p - w - 2, ytop, w + 2, tsk, 'etiqueta', fondo=fondo, dueno=nid)
        yy += p
        if archivo:
            self.formas.insert(idx, {'caja': (x0, top, x1, yy), 'relleno': self.color('gris'), 'borde': None,
                                     'grosor': 0, 'rx': 3, 'id': nid, 'clase': 'arbol-archivo'})
        self.registrar(dict(n, t='nodo', id=nid), (x0, top, x1, yy), 'arbol')
        return yy, ymid

    def zona_arbol(self, z, y):
        """1.2: el árbol completo de un proyecto con Spec Kit, en
        una columna a la derecha del ciclo. Los nodos vienen en orden, con su
        nivel; las ramas son líneas finas: una vertical por carpeta y un tramo
        horizontal hasta cada hijo. Ninguna rama lleva flecha: el árbol dice
        «está adentro de», no «produce»."""
        x0, x1 = z['columna']
        ind = z.get('sangria', 40)
        top = y
        y = self.escribir(x0, y, x1 - x0, z['titulo'], z.get('estilo_titulo', 'banda-titulo'))
        self.registrar({'t': 'texto', 'id': 'ARBOL-TITULO'}, (x0, top, x1, y), 'arbol')
        if z.get('lectura'):
            t2 = y + 8
            y = self.escribir(x0, t2, x1 - x0, z['lectura'], z.get('estilo_lectura', 'lectura'))
            self.registrar({'t': 'texto', 'id': 'ARBOL-LECTURA'}, (x0, t2, x1, y), 'arbol')
        y += 20
        pila = []   # (nivel, x de la rama, y de arranque, y del último hijo)
        self.arbol = []

        def cerrar(hasta):
            while pila and pila[-1][0] >= hasta:
                nv, gx, ya, yu = pila.pop()
                if yu is not None:
                    self.trazo([(gx, ya), (gx, yu)], color='linea-suave', grosor=1.5, clase='rama-arbol')

        for k, n in enumerate(z['nodos']):
            nid = n.get('id') or 'AR-%02d' % (k + 1)
            nv = n['nivel']
            cerrar(nv)
            if nv and (not pila or pila[-1][0] != nv - 1):
                raise SystemExit('árbol: el nodo %s (nivel %d) no tiene padre' % (n['nombre'], nv))
            xn = x0 + nv * ind
            gap = z.get('separacion', {}).get(n['tipo'], 8)
            y += gap
            yb, ymid = self.nodo_arbol(n, xn, x1, y, nid)
            if pila:
                gx = pila[-1][1]
                self.trazo([(gx, ymid), (xn - 4, ymid)], color='linea-suave', grosor=1.5, clase='rama-arbol')
                pila[-1] = pila[-1][:3] + (ymid,)
            self.arbol.append({'id': nid, 'nodo': n, 'caja': (xn, y, x1, yb)})
            if n['tipo'] == 'carpeta':
                pila.append((nv, xn + 14, yb + 2, None))
            y = yb
        cerrar(0)
        y += 24
        for it in z.get('notas', []):
            y = self.item(it, x0, x1, y, 'arbol') + self.gap
        return y

    # -- SVG ---------------------------------------------------------------
    def svg(self, ids_texto=False):
        def f2(v):
            return ('%.1f' % v).rstrip('0').rstrip('.')
        out = ['<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">'
               % (self.W, self.H, self.W, self.H),
               '<defs><marker id="flecha" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="5" '
               'markerHeight="5" orient="auto"><path d="M0 0 L10 5 L0 10 Z" fill="%s"/></marker></defs>'
               % self.color('tinta'),
               '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (self.W, self.H, self.color('fondo'))]
        for r in self.formas:
            x0, y0, x1, y1 = r['caja']
            a = '<rect x="%s" y="%s" width="%s" height="%s" rx="%s" fill="%s"' % (
                f2(x0), f2(y0), f2(x1 - x0), f2(y1 - y0), f2(r['rx']), r['relleno'])
            if r['borde']:
                a += ' stroke="%s" stroke-width="%s"' % (r['borde'], f2(r['grosor']))
            if r['id']:
                a += ' id="%s"' % escape(r['id'])
            out.append(a + '/>')
        for t in self.trazos:
            pts = ' '.join('%s,%s' % (f2(x), f2(y)) for x, y in t['puntos'])
            a = '<polyline points="%s" fill="none" stroke="%s" stroke-width="%s"' % (pts, t['color'], f2(t['grosor']))
            if t['guiones']:
                a += ' stroke-dasharray="10 7"'
            if t['flecha']:
                a += ' marker-end="url(#flecha)"'
            out.append(a + '/>')
        for k, t in enumerate(self.textos):
            a = '<text x="%s" y="%s" font-family="%s" font-size="%s" fill="%s"' % (
                f2(t['x']), f2(t['base']), FAMILIA[t['fam']], f2(t['px']), t['color'])
            if ids_texto:
                a += ' id="r%d"' % k
            if t['peso'] == 'b':
                a += ' font-weight="bold"'
            if t['ancla'] != 'start':
                a += ' text-anchor="%s"' % t['ancla']
            out.append(a + '>%s</text>' % escape(t['texto']))
        out.append('</svg>')
        return '\n'.join(out) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as fh:
        return json.load(fh)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).maquetar()


def main():
    p = maquetar()
    with open(SVG, 'w', encoding='utf-8') as fh:
        fh.write(p.svg())
    print('LG-05E.svg: %d x %d px · %d formas · %d renglones · %d trazos · %d artefactos'
          % (p.W, p.H, len(p.formas), len(p.textos), len(p.trazos), len(p.artefactos)))


if __name__ == '__main__':
    sys.exit(main())
