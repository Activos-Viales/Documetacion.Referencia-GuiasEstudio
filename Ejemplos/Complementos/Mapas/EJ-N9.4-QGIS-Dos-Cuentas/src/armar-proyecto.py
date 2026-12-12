"""EJ-N9.4 · Arma el proyecto tramos.qgs con la capa de tramos de PostGIS, sin credenciales."""
import sys

from qgis.core import QgsCoordinateReferenceSystem, QgsProject
from qgis.PyQt.QtGui import QColor

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
proyecto.setCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
tramos = comun.capa_postgis("Tramos", comun.CAPA_TRAMOS)
tramos.renderer().symbol().setColor(QColor("#1f78b4"))
tramos.renderer().symbol().setWidth(1.4)
print(comun.describir(tramos))
proyecto.addMapLayer(tramos)
guardado = proyecto.write(comun.PROYECTO)
print("proyecto guardado:", guardado, comun.PROYECTO)
ok = tramos.isValid() and guardado
proyecto.clear()
app.exitQgis()
sys.exit(0 if ok else 1)
