"""EJ-N9.5 · Con la cuenta de consulta: la capa publicada frente a la tabla, y el mapa de la capa publicada en PNG.
Uso: python3 ver-como-consulta.py <captura.png>"""
import os
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsMapRendererSequentialJob, QgsMapSettings, QgsProject)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read("/ej/src/capa-publicada.qgs"))
publicada = proyecto.mapLayersByName("Capa publicada")[0]
tabla = proyecto.mapLayersByName("Tramos (tabla, con bajas)")[0]
for capa in (publicada, tabla):
    print(comun.describir(capa))
    print("  lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("capa publicada:")
for f in sorted(publicada.getFeatures(), key=lambda f: str(f["Codigo"])):
    print(f"  {f['Codigo']} · ruta {f['RutaCodigo']} ({f['Ruta']}, {f['Zona']}) · km {f['ProgresivaOrigenKm']} a "
          f"{f['ProgresivaDestinoKm']} · {f['Superficie']} · incompleto {f['Incompleto']} · "
          f"{f['LargoDelDibujoM']} m de dibujo")
print("tabla (falla provocada: abrir la tabla en lugar de la capa):")
for f in sorted(tabla.getFeatures(), key=lambda f: str(f["Codigo"])):
    print(f"  {f['Codigo']} · dado de baja {f['DadoDeBaja']}")

ajustes = QgsMapSettings()
ajustes.setLayers([publicada])
ajustes.setDestinationCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
extension = tabla.extent()
extension.grow(0.01)
ajustes.setExtent(extension)
ajustes.setOutputSize(QSize(900, 600))
ajustes.setBackgroundColor(QColor(255, 255, 255))
trabajo = QgsMapRendererSequentialJob(ajustes)
trabajo.start()
trabajo.waitForFinished()
imagen = trabajo.renderedImage()
guardada = imagen.save(CAPTURA, "PNG")
colores = {imagen.pixel(x, y) for x in range(0, imagen.width(), 2) for y in range(0, imagen.height(), 2)}
print(f"captura: {CAPTURA} · guardada {guardada} · {imagen.width()}×{imagen.height()} · "
      f"colores distintos (un píxel de cada 2×2): {len(colores)}")
esperado = publicada.featureCount() == tabla.featureCount() - 1 and guardada and len(colores) > 1
print("resultado de consulta:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
