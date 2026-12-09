"""EJ-N9.I · El técnico, desde QGIS y con su cuenta, dibuja la línea de los dos tramos que la aplicación dio de alta
sin dibujo, y prueba una línea que sale de la provincia. Lo común (arrancar QGIS sin pantalla, la capa de PostGIS y
cómo intentar un cambio) es comun.py de EJ-N9.4, por su ruta (PYTHONPATH). Uso: python3 dibujar-tramos.py"""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
# La tabla del caso, no la capa publicada: el técnico edita "Tramos"; la capa publicada es una vista que no se edita.
capa = comun.capa_postgis("Tramos", "Tramos")
proyecto.addMapLayer(capa)
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("antes:")
comun.listar(capa)

# Las líneas son ILUSTRATIVAS, las mismas de EJ-N9.4 y EJ-N9.5.
LINEA_20 = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.35 -34.62)")
LINEA_30 = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)")
FUERA = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)")  # cruza el límite en -58.6
fid = lambda codigo: comun.tramo(capa, codigo).id()

print()
dibujo = comun.intentar(capa, "1 · dibujar la línea de RN99990020 y de RN99990030",
                        lambda: capa.changeGeometry(fid("RN99990020"), LINEA_20)
                        and capa.changeGeometry(fid("RN99990030"), LINEA_30))
fuera = comun.intentar(capa, "2 · falla provocada: llevar RN99990030 hasta fuera de la provincia",
                       lambda: capa.changeGeometry(fid("RN99990030"), FUERA))
print()
print("después:")
comun.listar(capa)

esperado = dibujo and not fuera
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
