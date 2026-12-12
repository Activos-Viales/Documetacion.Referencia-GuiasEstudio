"""EJ-N9.5 · Arma capa-publicada.qgs: la capa publicada (la vista capa_tramos) y la tabla "Tramos", sin credenciales.
Usa comun.py de EJ-N9.4 por su ruta (PYTHONPATH)."""
import sys

from qgis.core import QgsCoordinateReferenceSystem, QgsProject
from qgis.PyQt.QtGui import QColor

import comun

PROYECTO = "/ej/src/capa-publicada.qgs"
app = comun.iniciar()
proyecto = QgsProject.instance()
proyecto.setCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
publicada = comun.capa_postgis("capa_tramos", "Capa publicada", clave="Id")   # una vista: la clave se declara
tabla = comun.capa_postgis("Tramos", "Tramos (tabla, con bajas)")
publicada.renderer().symbol().setColor(QColor("#1f78b4"))
publicada.renderer().symbol().setWidth(1.6)
tabla.renderer().symbol().setColor(QColor("#e31a1c"))
tabla.renderer().symbol().setWidth(0.6)
ok = True
for capa in (tabla, publicada):
    print(comun.describir(capa))
    ok = ok and capa.isValid()
    proyecto.addMapLayer(capa)
guardado = proyecto.write(PROYECTO)
print("proyecto guardado:", guardado, PROYECTO)
proyecto.clear()
app.exitQgis()
sys.exit(0 if ok and guardado else 1)
