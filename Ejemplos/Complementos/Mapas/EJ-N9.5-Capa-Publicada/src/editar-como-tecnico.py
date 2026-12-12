"""EJ-N9.5 · Con la cuenta del técnico: la base frena una línea fuera de la provincia, y dos ediciones del mismo
tramo a la vez (prevalece la última que guarda)."""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

app = comun.iniciar()
proyecto = QgsProject.instance()
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print("proyecto abierto:", proyecto.read("/ej/src/capa-publicada.qgs"))
tabla = proyecto.mapLayersByName("Tramos (tabla, con bajas)")[0]
print(comun.describir(tabla))
fid = lambda capa, codigo: comun.tramo(capa, codigo).id()

# La línea sale del límite de la provincia (ILUSTRATIVO: oeste en -58,6): el último punto queda en -58,65.
AFUERA = QgsGeometry.fromWkt("LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)")
print()
afuera = comun.intentar(tabla, "1 · falla provocada: llevar la línea de RN99990030 fuera de la provincia",
                        lambda: tabla.changeGeometry(fid(tabla, "RN99990030"), AFUERA))

# Dos técnicos con la misma capa abierta: dos capas de QGIS sobre la misma tabla, cada una con su edición.
print()
print("2 · edición simultánea de RN99990020: A y B abren la capa, cambian la línea y guardan, primero A y después B")
a = comun.capa_postgis("Tramos", "Tramos (A)")
b = comun.capa_postgis("Tramos", "Tramos (B)")
LINEA_A = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.37 -34.605, -58.35 -34.62)")
LINEA_B = QgsGeometry.fromWkt("LINESTRING(-58.4 -34.6, -58.38 -34.62, -58.35 -34.62)")
a.startEditing(); b.startEditing()
print("   A cambia:", a.changeGeometry(fid(a, "RN99990020"), LINEA_A), "· B cambia:",
      b.changeGeometry(fid(b, "RN99990020"), LINEA_B))
guarda_a = a.commitChanges(); print("   A guarda:", guarda_a, list(a.commitErrors()) if not guarda_a else "")
guarda_b = b.commitChanges(); print("   B guarda:", guarda_b, list(b.commitErrors()) if not guarda_b else "")
tabla.reload()
final = comun.tramo(tabla, "RN99990020").geometry()
print("   la línea que quedó:", final.asWkt(5), "· es la de B:", final.equals(LINEA_B))
print()
print("después:")
comun.listar(tabla)
esperado = (not afuera) and guarda_a and guarda_b and final.equals(LINEA_B)
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
