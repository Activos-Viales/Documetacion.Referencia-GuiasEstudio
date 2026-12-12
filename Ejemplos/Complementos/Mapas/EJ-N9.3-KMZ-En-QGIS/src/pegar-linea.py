"""EJ-N9.3 · Abre red.qgs, pega la línea del KMZ en el tramo que no tiene dibujo (como el técnico,
con su cuenta) y exporta el mapa a PNG. Uso: python3 pegar-linea.py <captura.png>"""
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsFeatureRequest, QgsGeometry,
                       QgsMapRendererSequentialJob, QgsMapSettings, QgsProject, QgsWkbTypes)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
for capa in proyecto.mapLayers().values():
    print("  ", comun.describir(capa))

linea = proyecto.mapLayersByName(comun.CAPA_KMZ_LINEA)[0]
tramos = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]

origen = next(linea.getFeatures())
g = QgsGeometry(origen.geometry())
print("línea del KMZ:", QgsWkbTypes.displayString(g.wkbType()), g.asWkt(5))

pedido = QgsFeatureRequest().setFilterExpression("\"codigo\" = 'RN99990030'")
destino = next(tramos.getFeatures(pedido))
print("tramo de destino:", destino["codigo"], "· tiene dibujo:", destino.hasGeometry())

# Intento 1: la línea tal como viene del KMZ, con altura.
tramos.startEditing()
print("intento 1 · changeGeometry con altura:", tramos.changeGeometry(destino.id(), g))
ok1 = tramos.commitChanges()
print("intento 1 · commitChanges:", ok1)
for e in tramos.commitErrors():
    print("   ", e)
ok = ok1
if not ok1:
    tramos.rollBack()
    # Intento 2: sin la altura, que la capa de destino no tiene.
    g2 = QgsGeometry(g)
    g2.get().dropZValue()
    print("intento 2 · la línea sin altura:", QgsWkbTypes.displayString(g2.wkbType()), g2.asWkt(5))
    tramos.startEditing()
    print("intento 2 · changeGeometry:", tramos.changeGeometry(destino.id(), g2))
    ok = tramos.commitChanges()
    print("intento 2 · commitChanges:", ok)
    for e in tramos.commitErrors():
        print("   ", e)

tramos.reload()
tramos.updateExtents()
for f in tramos.getFeatures():
    print(f"  {f['codigo']} · {f.geometry().asWkt(5) if f.hasGeometry() else '(sin dibujo)'} · "
          f"autor {f['modificado_por']} · {f['modificado_el'].toString('yyyy-MM-dd HH:mm:ss t')}")

# La captura: el mapa del proyecto, sin fondo de calles (ninguna tesela de internet).
ajustes = QgsMapSettings()
ajustes.setLayers([proyecto.mapLayersByName(comun.CAPA_KMZ_PUNTO)[0], linea, tramos])
ajustes.setDestinationCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
extension = tramos.extent()
extension.combineExtentWith(linea.extent())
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

proyecto.clear()
app.exitQgis()
sys.exit(0 if ok and guardada and len(colores) > 1 else 1)
