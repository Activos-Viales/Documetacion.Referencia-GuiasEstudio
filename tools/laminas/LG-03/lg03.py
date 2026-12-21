#!/usr/bin/env python3
"""LG-03 2.1 · compositor de la pizarra de la guía 3 (desarrollo tradicional).

Molde: el mapa-simple (LC-00/insumos/mapa-simple-referencia.png). Un descenso
vertical por pasos, un paso por capítulo de la guía: a la izquierda el paso, su
pregunta y todos sus temas; en el centro el artefacto en caja gris y
monoespaciada, con flecha al siguiente; a la derecha ejemplos, ramas, notas,
malo frente a bueno y remisiones. Fondo blanco, líneas finas, casi sin color.

Método de LC-00: lee ../LG-03.def.json y escribe ../LG-03.svg con la biblioteca
estándar. El SVG nunca se edita a mano. La tabla de anchos de DejaVu es la de
LC-00 (lc00.py, medida contra Inkscape). La maquetación es nueva (2.0): la 1.1
quedó en ../version-1.1/.

Uso:  python3 Generadores/lg03.py      (desde la carpeta LG-03-Desarrollo-Tradicional)
El verificador importa este módulo y usa la misma maquetación.
"""
import json
import os
import sys
from xml.sax.saxutils import escape

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '03-Desarrollo-Tradicional')
DEF = os.path.join(RAIZ, 'LG-03.def.json')
SVG = os.path.join(RAIZ, 'LG-03.svg')

# --- Anchos de avance de DejaVu (1/2048 em), copiados de LC-00 / LG-03 1.1 ---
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
ASC, DESC, INTERLINEA = 0.93, 0.24, 1.2   # ascenso y descenso de DejaVu (em); renglón = 1,2 em


def ancho_texto(t, fam, peso, px):
    tabla = ANCHO[fam + ('-b' if peso == 'b' else '')]
    otro = 1233 if fam == 'mono' else 1300   # fuera de la tabla: mono es de paso fijo
    return sum(tabla.get(c, otro) for c in t) / 2048.0 * px * MARGEN


def partir(texto, fam, peso, px, maxw):
    """Parte en renglones por palabras para que cada uno mida <= maxw."""
    renglones, actual = [], ''
    for palabra in texto.split(' '):
        prueba = (actual + ' ' + palabra) if actual else palabra
        if actual and ancho_texto(prueba, fam, peso, px) > maxw:
            renglones.append(actual)
            actual = palabra
        else:
            actual = prueba
    if actual:
        renglones.append(actual)
    return renglones


class Pizarra:
    """Maqueta la pizarra. Deja tres listas que el SVG y el verificador comparten:
    textos (con su rectángulo y su contenedor), cajas y líneas."""

    def __init__(self, d):
        self.d = d
        self.L = d['lienzo']
        self.T = d['tipos']
        self.C = d['colores']
        self.textos, self.cajas, self.lineas = [], [], []
        self.nodos = {}          # id del artefacto -> rectángulo de su caja
        self.cadena = []         # artefactos del eje, en orden
        self.costados = []       # artefactos de costado (fuera del eje)
        self.alto = 0

    # --- primitivas -------------------------------------------------------
    def texto(self, renglones, x, y, px, fam='sans', peso='n', estilo='normal',
              color=None, cont=None, fondo=None, rol='cuerpo', ancla='start'):
        color = color or self.C['tinta']
        fondo = fondo or self.C['fondo']
        for i, r in enumerate(renglones):
            base = y + ASC * px + i * INTERLINEA * px
            w = ancho_texto(r, fam, peso, px)
            x0 = x - w if ancla == 'end' else x
            self.textos.append({'t': r, 'x': x, 'base': base, 'px': px, 'fam': fam, 'peso': peso,
                                'estilo': estilo, 'color': color, 'fondo': fondo, 'cont': cont,
                                'rol': rol, 'ancla': ancla,
                                'rect': (x0, base - ASC * px, x0 + w, base + DESC * px)})
        return y + len(renglones) * INTERLINEA * px

    def caja(self, cid, rect, fill, stroke, ancho=1.2, trazos=False, padre=None, rx=4):
        self.cajas.append({'id': cid, 'rect': rect, 'fill': fill, 'stroke': stroke,
                           'ancho': ancho, 'trazos': trazos, 'padre': padre, 'rx': rx})

    def linea(self, lid, pts, flecha=True, trazos=False, de=None, a=None, color=None, ancho=1.6):
        self.lineas.append({'id': lid, 'pts': pts, 'flecha': flecha, 'trazos': trazos,
                            'de': de, 'a': a, 'color': color or self.C['linea'], 'ancho': ancho})

    def etiqueta(self, eid, texto, x, y, maxw, padre=None):
        """Remisión: etiqueta chica con borde fino."""
        px = self.T['cuerpo']
        ren = partir(texto, 'sans', 'n', px, maxw - 16)
        h = len(ren) * INTERLINEA * px + 8
        w = max(ancho_texto(r, 'sans', 'n', px) for r in ren) + 16
        self.caja(eid, (x, y, x + w, y + h), self.C['fondo'], self.C['separador'], 1.0, padre=padre, rx=3)
        self.texto(ren, x + 8, y + 4, px, color=self.C['gris_texto'], cont=eid, rol='remision')
        return y + h

    # --- cabecera ---------------------------------------------------------
    def cabecera(self, y):
        cab, L, T, C = self.d['cabecera'], self.L, self.T, self.C
        xl, xr = L['col_izq'][0], L['col_centro'][1]
        y = self.texto(partir(cab['titulo'], 'sans', 'b', T['titulo'], xr - xl), xl, y, T['titulo'], peso='b', rol='titulo')
        y = self.texto(partir(cab['subtitulo'], 'sans', 'n', T['pregunta'], xr - xl), xl, y + 6, T['pregunta'],
                       estilo='italic', color=C['gris_texto'], rol='subtitulo')
        y = self.texto(partir(cab['arco'], 'sans', 'n', T['arco'], xr - xl), xl, y + 24, T['arco'], rol='arco')
        # cómo leer (capítulo 0): nota a la derecha
        cl = cab['como_leer']
        x0, x1 = L['col_der']
        yy = L['margen']
        px = T['cuerpo']
        ty = self.texto(partir(cl['titulo'], 'sans', 'b', px, x1 - x0 - 32), x0 + 16, yy + 14, px, peso='b', cont='COMO-LEER', rol='nota')
        for ln in cl['lineas']:
            ty = self.texto(partir(ln, 'sans', 'n', px, x1 - x0 - 32), x0 + 16, ty + 4, px, cont='COMO-LEER', rol='nota')
        self.caja('COMO-LEER', (x0, yy, x1, ty + 14), C['fondo'], C['separador'], 1.2)
        return max(y, ty + 14)

    # --- columna izquierda: paso, pregunta y temas --------------------------
    def izquierda(self, p, y):
        L, T, C = self.L, self.T, self.C
        x0, x1 = L['col_izq']
        w = x1 - x0
        y = self.texto(partir('Paso %d: %s' % (p['capitulo'], p['nombre']), 'sans', 'b', T['paso'], w),
                       x0, y, T['paso'], peso='b', rol='paso')
        ident = ('%s · capítulo %d' % (p['unidad'], p['capitulo'])) if p['unidad'] else 'capítulo %d · sin id propio' % p['capitulo']
        y = self.texto([ident], x0, y + 2, T['id'], color=C['gris_texto'], rol='id')
        y = self.texto(partir(p['pregunta'], 'sans', 'n', T['pregunta'], w), x0, y + 10, T['pregunta'],
                       estilo='italic', rol='pregunta')
        if p.get('glosa'):
            y = self.texto(partir(p['glosa'], 'sans', 'n', T['cuerpo'], w), x0, y + 2, T['cuerpo'],
                           estilo='italic', color=C['gris_texto'], rol='glosa')
        y += 22
        sang = 24
        for t in p['temas']:
            ren = partir(t['titulo'], 'sans', 'b', T['tema'], w)
            ult = ren[-1]
            hueco = ancho_texto(ult + '  ', 'sans', 'b', T['tema'])
            idw = ancho_texto(t['id'], 'sans', 'n', T['id'])
            base_y = y
            y = self.texto(ren, x0, y, T['tema'], peso='b', rol='tema')
            if hueco + idw <= w:
                # id en chico, a la derecha del título, sobre su misma línea de base
                fila = y - INTERLINEA * T['tema']
                base = fila + ASC * T['tema']
                self.texto([t['id']], x0 + hueco, base - ASC * T['id'], T['id'], color=C['gris_texto'], rol='id-tema')
            else:
                y = self.texto([t['id']], x0, y, T['id'], color=C['gris_texto'], rol='id-tema')
            y = self.texto(partir(t['linea'], 'sans', 'n', T['cuerpo'], w - sang), x0 + sang, y + 2, T['cuerpo'], rol='linea-tema')
            if t.get('extra'):
                y = self.texto(partir(t['extra'], 'sans', 'n', T['cuerpo'], w - sang), x0 + sang, y + 2, T['cuerpo'],
                               estilo='italic', color=C['gris_texto'], rol='extra')
            if t.get('remite'):
                y = self.etiqueta('REM-' + t['id'], t['remite'], x0 + sang, y + 6, w - sang)
            y += 18
        return y

    # --- centro: artefactos ------------------------------------------------
    def caja_artefacto(self, a, x0, x1, y):
        T, C = self.T, self.C
        px = T['mono']
        pad = 14
        if a.get('placa'):
            ren = partir(a['texto'], 'sans', 'n', px, x1 - x0 - 2 * pad)
            h = len(ren) * INTERLINEA * px + 2 * pad
            self.caja(a['id'], (x0, y, x1, y + h), C['fondo'], C['gris_texto'], 1.4, trazos=True)
            self.texto(ren, x0 + pad, y + pad, px, estilo='italic', cont=a['id'], fondo=C['fondo'], rol='placa')
            return h
        ren = partir(a['texto'], 'mono', 'b', px, x1 - x0 - 2 * pad)
        lista = a.get('lista', [])
        # 2.0 aplicación H1: la pregunta de la pastilla, bajo el artefacto, en gris
        preg = partir(a['pregunta'], 'sans', 'n', T['cuerpo'], x1 - x0 - 2 * pad) if a.get('pregunta') else []
        h = ((len(ren) + len(lista)) * INTERLINEA * px + len(preg) * INTERLINEA * T['cuerpo'] + 2 * pad
             + (6 if lista else 0) + (4 if preg else 0))
        opc = a.get('opcional', False)
        self.caja(a['id'], (x0, y, x1, y + h), C['caja'], C['gris_texto'] if opc else C['borde_caja'],
                  1.6 if opc else 1.2, trazos=opc)
        ty = self.texto(ren, x0 + pad, y + pad, px, fam='mono', peso='b', cont=a['id'], fondo=C['caja'], rol='artefacto')
        if preg:
            ty = self.texto(preg, x0 + pad, ty + 4, T['cuerpo'], estilo='italic', color=C['gris_texto'],
                            cont=a['id'], fondo=C['caja'], rol='pregunta-pastilla')
        if lista:
            self.texto(lista, x0 + pad, ty + 6, px, fam='mono', cont=a['id'], fondo=C['caja'], rol='lista')
        return h

    def centro(self, p, y):
        L = self.L
        cx = (L['col_centro'][0] + L['col_centro'][1]) / 2.0
        bw = L['caja_ancho']
        bx0, bx1 = cx - bw / 2.0, cx + bw / 2.0
        for k, a in enumerate(p['centro']):
            if k:
                y += 56
            if 'rama' in a:
                hijos = a['rama']
                gap = 20
                wh = (bw - gap * (len(hijos) - 1)) / len(hijos)
                hs = []
                for i, h in enumerate(hijos):
                    hx0 = bx0 + i * (wh + gap)
                    hs.append(self.caja_artefacto(h, hx0, hx0 + wh, y))
                hmax = max(hs)
                # igualar altos
                for i, h in enumerate(hijos):
                    for c in self.cajas:
                        if c['id'] == h['id']:
                            r = c['rect']
                            c['rect'] = (r[0], r[1], r[2], r[1] + hmax)
                            self.nodos[h['id']] = c['rect']
                self.cadena.append({'id': a['id'], 'hijos': [h['id'] for h in hijos], 'paso': p['id']})
                y += hmax
            elif a.get('costado'):
                # 2.0 aplicación H6: fuera del eje, a la derecha; el eje pasa a su izquierda
                sx0, sx1 = cx + L['costado'][0], cx + L['costado'][1]
                h = self.caja_artefacto(a, sx0, sx1, y)
                self.nodos[a['id']] = (sx0, y, sx1, y + h)
                self.costados.append({'id': a['id'], 'desde': a['costado']})
                y += h
            else:
                h = self.caja_artefacto(a, bx0, bx1, y)
                self.nodos[a['id']] = (bx0, y, bx1, y + h)
                self.cadena.append({'id': a['id'], 'hijos': [a['id']], 'paso': p['id'], 'pastilla': a.get('pastilla'),
                                    'placa': a.get('placa', False), 'opcional': a.get('opcional', False)})
                y += h
        return y

    # --- derecha: ejemplos, ramas, notas, malo/bueno, remisiones ---------------
    def ilustrativo(self, x, y):
        return self.texto(['ILUSTRATIVO'], x, y, self.T['cuerpo'], peso='b', color=self.C['gris_texto'], rol='ilustrativo')

    def derecha(self, p, y):
        L, T, C = self.L, self.T, self.C
        x0, x1 = L['col_der']
        w = x1 - x0
        px = T['cuerpo']
        primero = True
        for b in p['derecha']:
            if not primero:
                y += 28
            primero = False
            tipo = b['tipo']
            if tipo == 'ejemplo':
                y = self.texto(partir(b['rotulo'], 'sans', 'n', px, w), x0, y, px, rol='rotulo-ejemplo')
                y0 = y + 6
                y = self.texto(partir(b['texto'], 'sans', 'n', px, w - 30), x0 + 26, y0, px, rol='ejemplo')
                self.linea('BARRA-' + b['id'], [(x0 + 10, y0 + 2), (x0 + 10, y - 2)], flecha=False,
                           color=C['barra_cita'], ancho=4)
                if b.get('ilustrativo'):
                    y = self.ilustrativo(x0 + 26, y + 4)
            elif tipo == 'nota':
                pad = 16
                ty = self.texto(partir(b['titulo'], 'sans', 'b', px, w - 2 * pad), x0 + pad, y + pad, px, peso='b', cont=b['id'], rol='nota')
                for ln in b['lineas']:
                    ty = self.texto(partir(ln, 'sans', 'n', px, w - 2 * pad), x0 + pad, ty + 2, px, cont=b['id'], rol='nota')
                self.caja(b['id'], (x0, y, x1, ty + pad), C['fondo'], C['separador'], 1.2)
                y = ty + pad
            elif tipo == 'malo_bueno':
                y = self.texto(partir(b['titulo'], 'sans', 'b', px, w), x0, y, px, peso='b', rol='titulo-mb')
                y += 8
                mitad = x0 + w / 2.0
                cw = w / 2.0 - 20
                ym = self.texto(['Malo:'], x0, y, px, peso='b', rol='malo')
                ym = self.texto(partir(b['malo'], 'sans', 'n', px, cw), x0, ym + 2, px, rol='malo')
                yb = self.texto(['Bueno:'], mitad + 20, y, px, peso='b', rol='bueno')
                yb = self.texto(partir(b['bueno'], 'sans', 'n', px, cw), mitad + 20, yb + 2, px, rol='bueno')
                yy = max(ym, yb)
                self.linea('DIV-' + b['id'], [(mitad, y + 2), (mitad, yy - 2)], flecha=False, color=C['barra_cita'], ancho=2)
                y = yy
                if b.get('ilustrativo'):
                    y = self.ilustrativo(x0, y + 4)
            elif tipo == 'rama':
                y = self.texto(partir(b['titulo'], 'sans', 'b', px, w), x0, y, px, peso='b', rol='titulo-rama')
                n = len(b['ramas'])
                gap = 20
                bw = (w - gap * (n - 1)) / n
                yt = y + 34
                centros = [x0 + i * (bw + gap) + bw / 2.0 for i in range(n)]
                xm = (centros[0] + centros[-1]) / 2.0
                self.linea('HORQ-' + b['id'], [(xm, y + 4), (xm, y + 18)], flecha=False, ancho=1.2)
                self.linea('HORQ2-' + b['id'], [(centros[0], y + 18), (centros[-1], y + 18)], flecha=False, ancho=1.2)
                for i, c in enumerate(centros):
                    self.linea('HORQ3-%s-%d' % (b['id'], i), [(c, y + 18), (c, yt)], flecha=True, ancho=1.2)
                fondos = []
                for i, r in enumerate(b['ramas']):
                    bx0 = x0 + i * (bw + gap)
                    cid = '%s-%d' % (b['id'], i)
                    ty = self.texto(partir(r['caja'], 'mono', 'b', T['mono'], bw - 24), bx0 + 12, yt + 12, T['mono'],
                                    fam='mono', peso='b', cont=cid, fondo=C['caja'], rol='rama')
                    ty = self.texto(partir(r['texto'], 'sans', 'n', px, bw - 24), bx0 + 12, ty + 4, px,
                                    cont=cid, fondo=C['caja'], rol='rama')
                    fondos.append((cid, bx0, ty + 12))
                yb = max(f[2] for f in fondos)
                for cid, bx0, _ in fondos:
                    self.caja(cid, (bx0, yt, bx0 + bw, yb), C['caja'], C['borde_caja'], 1.2)
                y = yb
                if b.get('pie'):
                    y = self.texto(partir(b['pie'], 'sans', 'n', px, w), x0, y + 8, px, rol='pie-rama')
                if b.get('ilustrativo'):
                    y = self.ilustrativo(x0, y + 4)
            elif tipo == 'sdd':
                ref = self.nodos.get(b.get('alinear_con'), (0, y, L['col_centro'][1], y))
                y = max(y, ref[1])
                pad = 16
                ty = self.texto([b['titulo']], x0 + pad, y + pad, px, peso='b', cont=b['id'], rol='sdd')
                ty = self.texto(partir(b['texto'], 'sans', 'n', px, w - 2 * pad), x0 + pad, ty + 2, px, cont=b['id'], rol='sdd')
                ty = self.etiqueta('REM-' + b['id'], b['remite'], x0 + pad, ty + 8, w - 2 * pad, padre=b['id'])
                # 2.1: sin «alinear_con» la caja es una nota de contraste,
                # con borde lleno y sin la bajada desde la pastilla
                puente = bool(b.get('alinear_con'))
                self.caja(b['id'], (x0, y, x1, ty + pad), C['fondo'], C['gris_texto'], 1.4, trazos=puente)
                if puente:
                    ym = (ref[1] + ref[3]) / 2.0
                    yd = y + (ty + pad - y) / 2.0
                    xg = (L['col_centro'][1] + x0) / 2.0
                    self.linea('BAJA-SDD', [(ref[2], ym), (xg, ym), (xg, yd), (x0, yd)], flecha=True, trazos=True,
                               de=b['alinear_con'], a=b['id'])
                self.nodos[b['id']] = (x0, y, x1, ty + pad)
                y = ty + pad
            elif tipo == 'remisiones':
                for i, ln in enumerate(b['lineas']):
                    y = self.etiqueta('%s-%d' % (b['id'], i), ln, x0, y + (6 if i else 0), w)
        return y

    # --- conexiones del eje ------------------------------------------------
    def conectar(self):
        C = self.C
        # 2.3: el paso 9 (U-N7.8, el traspaso) cierra la guía fuera del eje, como el 8
        fuera = {p['id'] for p in self.d['pasos'] if p['id'] == 'P8' or p.get('fuera_del_eje')}
        cadena = [c for c in self.cadena if c['paso'] not in fuera]
        for a, b in zip(cadena, cadena[1:]):
            dash = b.get('placa', False) or b.get('opcional', False) or a.get('opcional', False)
            for ha in a['hijos']:
                for hb in b['hijos']:
                    ra, rb = self.nodos[ha], self.nodos[hb]
                    xa, xb = (ra[0] + ra[2]) / 2.0, (rb[0] + rb[2]) / 2.0
                    if abs(xa - xb) < 0.5:
                        pts = [(xa, ra[3]), (xb, rb[1])]
                    elif len(b['hijos']) > 1:
                        yf = rb[1] - 28
                        pts = [(xa, ra[3]), (xa, yf), (xb, yf), (xb, rb[1])]
                    else:
                        yf = ra[3] + 28
                        pts = [(xa, ra[3]), (xa, yf), (xb, yf), (xb, rb[1])]
                    self.linea('EJE-%s>%s' % (ha, hb), pts, flecha=True, trazos=dash, de=ha, a=hb)
        # de costado: a trazos, del eje a la caja (no es un paso de la cadena)
        cx = (self.L['col_centro'][0] + self.L['col_centro'][1]) / 2.0
        for s in self.costados:
            r = self.nodos[s['id']]
            ym = (r[1] + r[3]) / 2.0
            self.linea('COSTADO-%s' % s['id'], [(cx, ym), (r[0], ym)], flecha=True, trazos=True,
                       de=s['desde'], a=s['id'])
        lz = self.d['lazo']
        if lz['desde'] not in self.nodos or lz['hasta'] not in self.nodos:
            # extremo inexistente: no se dibuja; el verificador lo marca en «conexiones»
            self.linea('LAZO', [], de=lz['desde'], a=lz['hasta'])
            return
        rd, rh = self.nodos[lz['desde']], self.nodos[lz['hasta']]
        xl = self.L['x_lazo']
        yd, yh = (rd[1] + rd[3]) / 2.0, (rh[1] + rh[3]) / 2.0
        self.linea('LAZO', [(rd[0], yd), (xl, yd), (xl, yh), (rh[0], yh)], flecha=True,
                   trazos=lz.get('a_trazos', False), de=lz['desde'], a=lz['hasta'])
        # rótulo del lazo, vertical y pegado a su izquierda (se lee de abajo arriba)
        px = self.T['cuerpo']
        t = lz['rotulo'] + ' ↑'
        w = ancho_texto(t, 'sans', 'b', px)
        xb = xl - 8 - DESC * px
        yb = (yd + yh) / 2.0 + w / 2.0 + lz.get('desplazar', 0)
        self.textos.append({'t': t, 'x': xb, 'base': yb, 'px': px, 'fam': 'sans', 'peso': 'b', 'estilo': 'italic',
                            'color': C['tinta'], 'fondo': C['fondo'], 'cont': None, 'rol': 'rotulo-lazo',
                            'ancla': 'start', 'rot': -90,
                            'rect': (xb - ASC * px, yb - w, xb + DESC * px, yb)})

    # --- todo --------------------------------------------------------------
    def maquetar(self):
        L, C = self.L, self.C
        y = self.cabecera(L['margen'])
        y += 30
        self.separadores = [y]
        for p in self.d['pasos']:
            top = y + 36
            yi = self.izquierda(p, top)
            yc = self.centro(p, top)
            yd = self.derecha(p, top)
            y = max(yi, yc, yd) + 30
            self.separadores.append(y)
        self.conectar()
        # rótulo
        px = self.T['cuerpo']
        t = self.d['rotulo']
        w = ancho_texto(t, 'sans', 'n', px) + 32
        x1 = L['col_der'][1]
        self.caja('ROTULO', (x1 - w, y + 30, x1, y + 30 + INTERLINEA * px + 24), C['fondo'], C['linea'], 1.2)
        self.texto([t], x1 - w + 16, y + 42, px, cont='ROTULO', rol='rotulo')
        self.alto = int(y + 30 + INTERLINEA * px + 24 + L['margen'])
        for i, ys in enumerate(self.separadores):
            self.linea('SEP-%d' % i, [(L['margen'], ys), (L['ancho'] - L['margen'], ys)], flecha=False,
                       color=C['separador'], ancho=1.0)
        return self


def f(v):
    return ('%.1f' % v).rstrip('0').rstrip('.')


def svg(pz):
    L, C = pz.L, pz.C
    W, H = L['ancho'], pz.alto
    o = ['<?xml version="1.0" encoding="UTF-8"?>',
         '<svg xmlns="http://www.w3.org/2000/svg" width="%d" height="%d" viewBox="0 0 %d %d">' % (W, H, W, H),
         '<title>%s</title>' % escape(pz.d['cabecera']['titulo']),
         '<defs><marker id="punta" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="11" markerHeight="11" '
         'markerUnits="userSpaceOnUse" orient="auto" style="overflow:visible">'
         '<path d="M0,0 L10,5 L0,10 z" fill="%s"/></marker></defs>' % C['linea'],
         '<rect x="0" y="0" width="%d" height="%d" fill="%s"/>' % (W, H, C['fondo'])]
    for c in pz.cajas:
        r = c['rect']
        o.append('<rect id="%s" x="%s" y="%s" width="%s" height="%s" rx="%d" fill="%s" stroke="%s" stroke-width="%s"%s/>' % (
            escape(c['id']), f(r[0]), f(r[1]), f(r[2] - r[0]), f(r[3] - r[1]), c['rx'], c['fill'], c['stroke'],
            f(c['ancho']), ' stroke-dasharray="9 6"' if c['trazos'] else ''))
    for ln in pz.lineas:
        if len(ln['pts']) < 2:
            continue
        pts = ' '.join('%s,%s' % (f(x), f(y)) for x, y in ln['pts'])
        o.append('<polyline id="%s" points="%s" fill="none" stroke="%s" stroke-width="%s"%s%s/>' % (
            escape(ln['id']), pts, ln['color'], f(ln['ancho']),
            ' stroke-dasharray="9 6"' if ln['trazos'] else '',
            ' marker-end="url(#punta)"' if ln['flecha'] else ''))
    for t in pz.textos:
        rot = (' transform="rotate(%d %s %s)"' % (t['rot'], f(t['x']), f(t['base']))) if t.get('rot') else ''
        o.append('<text%s x="%s" y="%s" font-family="%s" font-size="%s" font-weight="%s" font-style="%s" fill="%s"%s xml:space="preserve">%s</text>' % (
            rot, f(t['x']), f(t['base']), FAMILIA[t['fam']], f(t['px']), 'bold' if t['peso'] == 'b' else 'normal',
            t['estilo'], t['color'], ' text-anchor="end"' if t['ancla'] == 'end' else '', escape(t['t'])))
    o.append('</svg>')
    return '\n'.join(o) + '\n'


def cargar(ruta=DEF):
    with open(ruta, encoding='utf-8') as fh:
        return json.load(fh)


def maquetar(ruta=DEF):
    return Pizarra(cargar(ruta)).maquetar()


def main():
    ruta = sys.argv[1] if len(sys.argv) > 1 else DEF
    salida = sys.argv[2] if len(sys.argv) > 2 else SVG
    pz = maquetar(ruta)
    with open(salida, 'w', encoding='utf-8') as fh:
        fh.write(svg(pz))
    print('LG-03 2.3: %d textos, %d cajas, %d líneas, lienzo %d x %d -> %s' % (
        len(pz.textos), len(pz.cajas), len(pz.lineas), pz.L['ancho'], pz.alto, os.path.basename(salida)))


if __name__ == '__main__':
    main()
