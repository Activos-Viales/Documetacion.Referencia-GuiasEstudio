#!/usr/bin/env python3
"""Lo común a los recortes y a las láminas nuevas de la Presentación 001.

- El formato de proyección: 1920 × 1080 px.
- La compuerta de legibilidad: la altura de la x de cada texto, en px de la
  lámina proyectada, tiene que ser al menos el 2 % del alto de la imagen
  (21,6 px). Es el criterio de «decisión básica» (BDM) de la norma DISCAS de
  AVIXA: el espectador más lejano puede estar, como mucho, a 2 × %EH veces el
  alto de la imagen; con el 2 %, a 4 veces (una imagen de 1,5 m de alto se lee
  hasta a 6 m). Las fuentes y la medición están en el LEEME, «Legibilidad».
- La altura de la x de DejaVu Sans: 0,55 em, medida en un render de Inkscape 1.4.
- La paleta y la letra de la casa: las de las pizarras de las guías (fondo
  blanco, tinta casi negra, grises, DejaVu Sans).
"""
import os
import subprocess

ANCHO, ALTO = 1920, 1080
EH_MIN = 0.02                    # %EH mínimo (BDM): 2 % del alto de la imagen
ALTURA_X = 0.55                  # em, DejaVu Sans (medido)
X_MIN_PX = EH_MIN * ALTO         # 21,6 px
CUERPO_MIN_PX = X_MIN_PX / ALTURA_X   # ≈ 39,3 px de cuerpo en la lámina proyectada

PALETA = {
    'tinta': '#111111',
    'fondo': '#FFFFFF',
    'gris': '#EBEBEB',
    'nota': '#F2F2F2',
    'barra': '#9A9A9A',
    'linea-suave': '#AFAFAF',
    'gris-texto': '#4A4A4A',
    'pendiente': '#7A7A7A',
}

FUENTES = {
    ('sans', 'n'): '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',
    ('sans', 'b'): '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',
    ('sans', 'i'): '/usr/share/fonts/truetype/dejavu/DejaVuSans-Oblique.ttf',
    ('mono', 'n'): '/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf',
    ('mono', 'b'): '/usr/share/fonts/truetype/dejavu/DejaVuSansMono-Bold.ttf',
}

AQUI = os.path.dirname(os.path.abspath(__file__))
RAIZ = os.path.dirname(AQUI)          # Laminas/
FUENTES_DIR = os.path.join(RAIZ, 'fuentes')


def eh(cuerpo_px):
    """%EH (fracción del alto de la imagen) de un texto de ese cuerpo, en px proyectados."""
    return cuerpo_px * ALTURA_X / ALTO


def render(svg, png, area=None, ancho=ANCHO, tiempo=180):
    """Inkscape: SVG -> PNG, entero o un área x0:y0:x1:y1 en unidades del SVG."""
    cmd = ['inkscape', svg, '--export-type=png', '--export-filename=' + png,
           '--export-width=%d' % ancho, '--export-background=#FFFFFF',
           '--export-background-opacity=1']
    if area:
        cmd.append('--export-area=%g:%g:%g:%g' % area)
    # LC_ALL=C: con la configuración regional en castellano, Inkscape no lee «1254.4» en --export-area
    env = dict(os.environ, LC_ALL='C')
    r = subprocess.run(cmd, check=True, capture_output=True, text=True, timeout=tiempo, env=env)
    if not os.path.exists(png):
        raise RuntimeError('Inkscape no exportó %s: %s' % (png, r.stderr[-300:]))
