"""EJ-N9.3 · Arma el proyecto red.qgs: las dos subcapas del KMZ y la capa de tramos de PostGIS."""
import sys

from qgis.core import Qgis, QgsCoordinateReferenceSystem, QgsProject
from qgis.PyQt.QtGui import QColor

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
proyecto.setCrs(QgsCoordinateReferenceSystem("EPSG:4326"))

tramos = comun.capa_tramos()
linea = comun.capa_del_kmz(Qgis.GeometryType.Line, comun.CAPA_KMZ_LINEA)
punto = comun.capa_del_kmz(Qgis.GeometryType.Point, comun.CAPA_KMZ_PUNTO)

# Las capas del KMZ conservan el estilo que trae el archivo (QGIS lo lee como estilo embebido).
print("estilo de la línea del KMZ:", type(linea.renderer()).__name__)
# Los tramos, en azul.
tramos.renderer().symbol().setColor(QColor("#1f78b4"))
tramos.renderer().symbol().setWidth(1.4)

ok = True
for capa in (punto, linea, tramos):
    print(comun.describir(capa))
    ok = ok and capa.isValid()
    proyecto.addMapLayer(capa)

guardado = proyecto.write(comun.PROYECTO)
print("proyecto guardado:", guardado, comun.PROYECTO)
proyecto.clear()
app.exitQgis()
sys.exit(0 if ok and guardado else 1)
