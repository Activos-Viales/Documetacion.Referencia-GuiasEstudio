#!/usr/bin/env python3
"""HC-01E 1.1 · generador de la hoja compañera «Lo que se mapea fuera de las tablas» (guía 1).

Lee ../HC-01E.def.json y escribe ../HC-01E.svg. Usa sólo la biblioteca estándar.
El SVG nunca se edita a mano: toda corrección va en la definición.

Uso:  python3 Generadores/hc01e.py            (desde la carpeta HC-01E)
      python3 Generadores/hc01e.py --def otra.def.json --svg otro.svg

Es la extensión en A3 del póster LG-01E «Mapeos de EF Core»: las celdas 14 y 15
de su tablero remiten aquí. Importa el generador de la LG-01E (lg01e.py) y toma de
él la tabla de anchos, las primitivas y el poste, para que el estilo sea el mismo.
Lo propio de la hoja: el pórtico con un solo panel (E), un carril con los dos
postes lado a lado, la tarjeta de la consulta que usa cada fila, la leyenda y el
rótulo.
"""
import os
import sys

AQUI = os.path.dirname(os.path.abspath(__file__))
# En el repo de las guías: la definición y el SVG viven en la carpeta de la lámina.
RAIZ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(AQUI))), 'Guias', '01-Arquitectura-NET-Clean')
DEF = os.path.join(RAIZ, 'HC-01E.def.json')
SVG = os.path.join(RAIZ, 'HC-01E.svg')
# lg01e.py: junto a la carpeta de la LG-01E, en el árbol de trabajo o en el publicado
for cand in (os.path.join(RAIZ, '..', 'LG-01E', 'Generadores'), os.path.join(RAIZ, '..', 'LG-01E'),
             os.path.join(AQUI, '..', 'LG-01E'), AQUI):  # el último par: tools/laminas/ publicado
    if os.path.exists(os.path.join(cand, 'lg01e.py')):
        sys.path.insert(0, os.path.abspath(cand))
        break
import lg01e  # noqa: E402
from lg01e import INTER, ancho, f1  # noqa: E402


class Hoja(lg01e.Lamina):
    """La hoja: lo maquetado, con el registro de la LG-01E (formas, textos, trazos, postes)."""

    def uso(self, c, x, y, w):
        """Tarjeta de la consulta que usa la fila, dentro de su poste. Devuelve el alto."""
        P, u, pad = self.pal, c['uso'], 18
        pre = 'p%02d-uso' % c['n']
        pxc = self.d['codigo_min']
        tx, tw = x + pad + 40, w - 2 * pad - 56
        ht = self.medir('**%s**' % u['etiqueta'], tw, 'T5')[0]
        hc = len(u['codigo']) * pxc * INTER
        # 1.1 (H3): antes de la consulta, los bloques de código del ejemplo que la explican (el método, el registro)
        previos = u.get('previos', [])
        hpv = sum(self.medir('**%s**' % b['etiqueta'], tw, 'T5')[0] + 6 + len(b['codigo']) * pxc * INTER + 10
                  for b in previos)
        hs = (self.medir('**%s**' % u['sql_etiqueta'], tw, 'T5')[0] + 6 + len(u['sql']) * pxc * INTER + 10) if u.get('sql') else 0
        h = 10 + hpv + ht + 6 + hc + 14 + hs
        self.rect(pre, x + pad, y, w - 2 * pad, h, P['tarjeta'], P['borde'], 2, 4, rol='uso', fig='uso')
        self.rect(pre + '-b', x + pad, y, 18, h, P['panel'], rol='barra_uso')
        yy = y + 10
        for j, b in enumerate(previos):
            yy += self.texto('%s-p%d-t' % (pre, j), '**%s**' % b['etiqueta'], tx, yy, tw, 'T5', P['tinta'], P['tarjeta'],
                             rol='uso_t', caja=(x + pad + 18, y, x + w - pad, y + h)) + 6
            for k, s in enumerate(b['codigo']):
                yy += self.texto('%s-p%d-c%d' % (pre, j, k), '`%s`' % s, tx, yy, tw, 'T2c', P['tinta'], P['tarjeta'],
                                 rol='uso_codigo', caja=(x + pad + 18, y, x + w - pad, y + h), px=pxc)
            yy += 10
        self.texto(pre + '-t', '**%s**' % u['etiqueta'], tx, yy, tw, 'T5', P['tinta'], P['tarjeta'], rol='uso_t',
                   caja=(x + pad + 18, y, x + w - pad, y + h))
        yy += ht + 6
        for k, s in enumerate(u['codigo']):
            yy += self.texto('%s-c%d' % (pre, k), '`%s`' % s, tx, yy, tw, 'T2c', P['tinta'], P['tarjeta'], rol='uso_codigo',
                             caja=(x + pad + 18, y, x + w - pad, y + h), px=pxc)
        if u.get('sql'):
            # el SQL que EF Core escribe con esa consulta, tal como lo muestra el ejemplo
            yy += 10
            yy += self.texto(pre + '-st', '**%s**' % u['sql_etiqueta'], tx, yy, tw, 'T5', P['tinta'], P['tarjeta'],
                             rol='uso_t', caja=(x + pad + 18, y, x + w - pad, y + h)) + 6
            for k, s in enumerate(u['sql']):
                yy += self.texto('%s-s%d' % (pre, k), '`%s`' % s, tx, yy, tw, 'T2c', P['tinta'], P['tarjeta'],
                                 rol='uso_sql', caja=(x + pad + 18, y, x + w - pad, y + h), px=pxc)
        return h

    def maquetar(self):
        d, P = self.d, self.pal
        W, H, M = d['lienzo']['ancho'], d['lienzo']['alto'], d['lienzo']['margen']
        fondo = d['lienzo']['fondo']
        x0, x1 = M, W - M
        self.rect('fondo', 0, 0, W, H, fondo, rol='fondo')
        # título y la línea que ata la hoja a la LG-01E
        y = M
        y += self.texto('supra', d['cabecera']['supra'], x0, y, x1 - x0, 'T5', P['rayado'], fondo, rol='supra')
        y += self.texto('titulo', d['titulo'], x0, y - 8, x1 - x0, 'T0', P['tinta'], fondo, rol='titulo') - 6
        y += self.texto('ata', d['cabecera']['ata'], x0, y, x1 - x0, 'T3', P['tinta'], fondo, rol='ata')
        self.zonas_usadas['A1'] = (x0, M, x1, y)
        # pórtico: la viga y el panel E, como los de la LG-01E
        y0 = y + 30
        av = d['portico']['alto_viga']
        self.rect('viga', x0, y0, x1 - x0, av, P['rayado'], rol='viga', fig='viga')
        self.texto('viga-t', d['portico']['viga'], x0 + 30, y0 + av / 2.0 + 0.28 * 52 - 52, x1 - x0 - 60, 'T3',
                   P['blanco'], P['rayado'], rol='viga', caja=(x0, y0, x1, y0 + av))
        pn, le = d['portico']['panel'], d['portico']['panel']['letra']
        py0 = y0 + av
        tx, tw = x0 + 160, x1 - x0 - 184
        hp = max(16 + self.medir(pn['necesidad'], tw, 'T1', inter=1.15)[0] + 4 + self.medir(pn['filas_txt'], tw, 'T3')[0]
                 + 14, 166)
        py1 = py0 + hp
        self.rect('panel' + le, x0, py0, x1 - x0, hp, P['panel'], rol='panel', fig='panel')
        self.paneles[le] = (x0, py0, x1, py1)
        self.letra('panel%s-l' % le, x0 + 24, py0 + 24, 110, le, 76)
        yy = py0 + 16
        yy += self.texto('panel%s-n' % le, pn['necesidad'], tx, yy, tw, 'T1', P['blanco'], P['panel'], rol='necesidad',
                         caja=(x0, py0, x1, py1), inter=1.15)
        self.texto('panel%s-f' % le, pn['filas_txt'], tx, yy + 4, tw, 'T3', P['blanco'], P['panel'], rol='filas',
                   caja=(x0, py0, x1, py1))
        self.zonas_usadas['P'] = (x0, y0, x1, py1)
        # el carril E con los dos postes lado a lado; bajo cada uno, la consulta que lo usa
        ns = [c['n'] for c in d['casos']]
        casos = {c['n']: c for c in d['casos']}
        ytop = py1 + 30
        gap = d['pasillo']
        wp = (x1 - x0 - 32 - gap * (len(ns) - 1)) / float(len(ns))
        for k, n in enumerate(ns):
            self.triangulo('panel%s-v%d' % (le, k), x0 + 16 + k * (wp + gap) + wp / 2.0, py1, 90, 30, P['panel'], 'panel')
        alto = {}
        for k, n in enumerate(ns):
            xp = x0 + 16 + k * (wp + gap)
            hpost = self.poste(casos[n], xp, ytop + 16, wp)
            hu = self.uso(casos[n], xp, ytop + 16 + hpost - 6, wp) if casos[n].get('uso') else 0
            tarjeta = next(f for f in self.formas if f['id'] == 'p%02d' % n)
            tarjeta['h'] = hpost - 6 + hu + 20
            x_, y_, _, _ = self.postes[n]['caja']
            self.postes[n]['caja'] = (x_, y_, x_ + wp, y_ + tarjeta['h'])
            self.postes[n]['partes']['uso'] = (ytop + 16 + hpost - 6, ytop + 16 + hpost - 6 + hu)
            self.postes[n]['carril'] = le
            alto[n] = tarjeta['h']
        yfin = ytop + 16 + max(alto.values()) + 16
        carril = self.rect('carril%s' % le, x0, ytop, x1 - x0, yfin + 16 - ytop, P['carril'], rol='carril', fig='carril')
        self.formas.remove(carril)
        self.formas.insert(self.formas.index(next(f for f in self.formas if f['id'] == 'p%02d' % ns[0])), carril)
        self.rect('borde%s-i' % le, x0, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
        self.rect('borde%s-d' % le, x1 - 8, ytop, 8, yfin - ytop, P['asfalto'], rol='borde_carril', obst=True)
        self.rect('fin%s' % le, x0, yfin, x1 - x0, 16, P['asfalto'], rol='fin_carril', obst=True)
        self.carriles[le] = [(x0, ytop, x1, yfin + 16)]
        self.zonas_usadas['E'] = (x0, ytop, x1, yfin + 16)
        # leyenda, en columnas, sobre el rótulo
        self.leyenda_hoja(x0, x1, yfin + 16 + 50)
        # rótulo
        yr = H - M - 150
        self.rect('rotulo-l', x0, yr, x1 - x0, 3, P['borde'], rol='rotulo_linea')
        rt = d['rotulo']
        self.texto('rotulo-0', '**%s**' % rt[0], x0, yr + 20, (x1 - x0) / 2.0, 'T5', P['tinta'], fondo, rol='rotulo')
        self.texto('rotulo-1', rt[1], x0 + (x1 - x0) / 2.0, yr + 20, (x1 - x0) / 2.0, 'T5', P['tinta'], fondo,
                   rol='rotulo', ancla='end')
        self.texto('rotulo-2', rt[2], x0, yr + 20 + 46 * INTER, x1 - x0, 'T5', P['tinta'], fondo, rol='rotulo',
                   ancla='end')
        self.zonas_usadas['pie'] = (x0, yr, x1, yr + 150)
        return self

    def leyenda_hoja(self, x0, x1, y):
        d, P, fondo = self.d, self.pal, self.d['lienzo']['fondo']
        lg = d['leyenda']
        ya = y
        y += self.texto('ley-tit', '**%s**' % lg['titulo'], x0, y, x1 - x0, 'T3', P['tinta'], fondo, rol='leyenda_titulo')
        y += 10
        cols, mues, colgap = 3, 160, 60
        colw = (x1 - x0 - colgap * (cols - 1)) / float(cols)
        items = lg['items']
        por = -(-len(items) // cols)
        fin = y
        for ci in range(cols):
            yy = y
            cx = x0 + ci * (colw + colgap)
            for i in range(ci * por, min(len(items), (ci + 1) * por)):
                tipo, t = items[i]
                if tipo == 'texto':
                    yy += self.texto('ley-texto-%d' % i, t, cx, yy, colw, 'T5', P['tinta'], fondo, rol='leyenda',
                                     px_mono=46) + 6
                    continue
                h = max(self.medir(t, colw - mues, 'T5', px_mono=46)[0], 56)
                if tipo == 'uso':
                    self.leyenda.add('uso')
                    self.rect('m-uso', cx, yy + 2, mues - 20, 56, P['tarjeta'], P['borde'], 2, 4, rol='muestra')
                    self.rect('m-uso-b', cx, yy + 2, 14, 56, P['panel'], rol='muestra')
                    self.leyenda.add('barra_uso')
                else:
                    self.muestra(tipo, cx, yy + 2, mues - 20, 56)
                self.texto('ley-%s-%d' % (tipo, i), t, cx + mues, yy, colw - mues, 'T5', P['tinta'], fondo, rol='leyenda',
                           px_mono=46)
                yy += h + 10
            fin = max(fin, yy)
        self.zonas_usadas['S'] = (x0, ya, x1, fin)


def cargar(ruta=DEF):
    return lg01e.cargar(ruta)


def maquetar(ruta=DEF, d=None):
    lg01e.FUERA.clear()
    return Hoja(d if d is not None else cargar(ruta)).maquetar()


def main(args):
    ruta_def, ruta_svg = DEF, SVG
    if '--def' in args:
        ruta_def = args[args.index('--def') + 1]
    if '--svg' in args:
        ruta_svg = args[args.index('--svg') + 1]
    lam = maquetar(ruta_def)
    open(ruta_svg, 'w', encoding='utf-8').write(lg01e.svg(lam))
    print('escrito %s (%d formas, %d textos)' % (os.path.basename(ruta_svg), len(lam.formas), len(lam.textos)))
    if lg01e.FUERA:
        print('aviso: caracteres sin ancho medido: %s' % ''.join(sorted(lg01e.FUERA)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
