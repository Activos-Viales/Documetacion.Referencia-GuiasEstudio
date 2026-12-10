"""ID-3 · El técnico, desde QGIS y con su propia cuenta, dibuja la línea del tramo que la aplicación dio de alta por la
API (sin dibujo), y después intenta llevarla fuera de la provincia. Lo común (arrancar QGIS sin pantalla, la capa de
PostGIS y cómo intentar un cambio) es comun.py de EJ-N9.4, por su ruta (PYTHONPATH).
Uso: TRAMO=RN99990040 python3 dibujar-el-alta.py"""
import os
import sys

from qgis.core import QgsGeometry, QgsProject

import comun

CODIGO = os.environ.get("TRAMO", "RN99990040")
# Las líneas son ILUSTRATIVAS. La provincia de ejemplo (EJ-N9.5) va de -58,6 a -58,2 de longitud.
LINEA = QgsGeometry.fromWkt("LINESTRING(-58.3 -34.65, -58.27 -34.67, -58.25 -34.7)")
FUERA = QgsGeometry.fromWkt("LINESTRING(-58.3 -34.65, -58.22 -34.68, -58.1 -34.72)")  # cruza el límite en -58,2


def mostrar(capa):
    f = comun.tramo(capa, CODIGO)
    dibujo = f.geometry().asWkt(5) if f.hasGeometry() else "(sin dibujo)"
    print(f"  {f['Codigo']} · {dibujo} · alta {f['AutorDelAlta']} · modificación {f['AutorDeLaModificacion']} "
          f"{f['FechaDeModificacion'].toString('yyyy-MM-dd HH:mm:ss t')}")


app = comun.iniciar()
proyecto = QgsProject.instance()
# La tabla del caso, no la capa publicada: el técnico edita "Tramos"; la capa publicada es una vista que no se edita.
capa = comun.capa_postgis("Tramos", "Tramos")
proyecto.addMapLayer(capa)
print("cuenta de la conexión (PGUSER):", os.environ["PGUSER"])
print(comun.describir(capa))
print("lo que QGIS ofrece con esta cuenta:", comun.que_ofrece(capa))
print("antes:")
mostrar(capa)

fid = comun.tramo(capa, CODIGO).id()
print()
dibujo = comun.intentar(capa, f"1 · dibujar la línea de {CODIGO}", lambda: capa.changeGeometry(fid, LINEA))
fuera = comun.intentar(capa, f"2 · falla provocada: llevar {CODIGO} hasta fuera de la provincia",
                       lambda: capa.changeGeometry(fid, FUERA))
print()
print("después:")
mostrar(capa)

esperado = dibujo and not fuera
print("resultado del técnico:", "como se esperaba" if esperado else "DISTINTO de lo esperado")
proyecto.clear()
app.exitQgis()
sys.exit(0 if esperado else 1)
