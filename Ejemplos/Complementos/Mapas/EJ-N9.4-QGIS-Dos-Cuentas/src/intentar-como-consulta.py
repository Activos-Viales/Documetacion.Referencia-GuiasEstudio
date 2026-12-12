"""EJ-N9.4 · Con la cuenta de consulta: abre el mismo proyecto, ve lo que dibujó el técnico e intenta cambiar
y borrar."""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read(comun.PROYECTO), proyecto.fileName())
capa = proyecto.mapLayersByName(comun.CAPA_TRAMOS)[0]
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
comun.listar(capa)
print()
fid = lambda codigo: comun.tramo(capa, codigo).id()
mover = comun.intentar(capa, "5 · falla provocada: mover la línea de RN99990020",
                       lambda: capa.changeGeometry(fid("RN99990020"),
                                                   QgsGeometry.fromWkt("LINESTRING(-58.41 -34.6, -58.35 -34.62)")))
borrar = comun.intentar(capa, "6 · falla provocada: borrar RN99990020",
                        lambda: capa.deleteFeature(fid("RN99990020")))
print("después:")
comun.listar(capa)
esperado = capa.isValid() and capa.featureCount() == 2 and not (mover or borrar)
print("resultado de consulta:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
