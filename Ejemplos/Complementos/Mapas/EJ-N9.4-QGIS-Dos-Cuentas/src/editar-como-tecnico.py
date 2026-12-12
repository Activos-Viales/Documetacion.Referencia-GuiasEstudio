"""EJ-N9.4 · Con la cuenta del técnico: completa la línea de los dos tramos y prueba tres cambios que no le
corresponden. Exporta el mapa a PNG. Uso: python3 editar-como-tecnico.py <captura.png>"""
import os
import sys

from qgis.core import (QgsCoordinateReferenceSystem, QgsGeometry, QgsMapRendererSequentialJob, QgsMapSettings,
                       QgsProject)
from qgis.PyQt.QtCore import QSize
from qgis.PyQt.QtGui import QColor

import comun

CAPTURA = sys.argv[1]
app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
capa = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("antes:")
comun.listar(capa)

# Las líneas son ILUSTRATIVAS: la de RN99990020 es la del tramo sintético del complemento de Entorno (EJ-N6.6, donde se llama RN99990040).
LINEA_20 = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.35 -34.62)")
LINEA_30 = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)")
fid = lambda codigo: comun.tramo(capa, codigo).id()
campo = lambda nombre: capa.fields().indexOf(nombre)

print()
edicion = comun.intentar(capa, "1 · completar la línea de los dos tramos",
                         lambda: capa.changeGeometry(fid("RN99990020"), LINEA_20)
                         and capa.changeGeometry(fid("RN99990030"), LINEA_30))
borrar = comun.intentar(capa, "2 · falla provocada: borrar RN99990030",
                        lambda: capa.deleteFeature(fid("RN99990030")))
progresiva = comun.intentar(capa, "3 · falla provocada: cambiar la progresiva de origen de RN99990030 (de 12,5 a 13)",
                            lambda: capa.changeAttributeValue(fid("RN99990030"), campo("ProgresivaOrigenKm"), 13))
firma = comun.intentar(capa, "4 · falla provocada: firmar la modificación de RN99990020 como ana.carga",
                       lambda: capa.changeAttributeValue(fid("RN99990020"), campo("AutorDeLaModificacion"),
                                                         "ana.carga"))
print()
print("después:")
comun.listar(capa)

# La captura: la capa de la base, sin fondo de calles (ninguna tesela de internet).
capa.updateExtents()
ajustes = QgsMapSettings()
ajustes.setLayers([capa])
ajustes.setDestinationCrs(QgsCoordinateReferenceSystem("EPSG:4326"))
extension = capa.extent()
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

esperado = edicion and not (borrar or progresiva or firma) and guardada and len(colores) > 1
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
