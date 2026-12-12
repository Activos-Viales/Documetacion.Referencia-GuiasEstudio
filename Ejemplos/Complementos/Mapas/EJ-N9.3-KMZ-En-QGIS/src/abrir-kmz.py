"""EJ-N9.3 · Abrir el KMZ en QGIS, sin convertirlo, y anotar qué trae: SRC, tipos, altura y atributos."""
import sys

from qgis.core import Qgis, QgsVectorLayer, QgsWkbTypes

import comun

app = comun.iniciar()
print("QGIS", Qgis.version())

try:
    from osgeo import gdal, ogr
    ogr.UseExceptions()
    print("GDAL", gdal.__version__)
    ds = ogr.Open(comun.KMZ)
    print("controlador de GDAL que abre el KMZ:", ds.GetDriver().GetName())
    for i in range(ds.GetLayerCount()):
        capa = ds.GetLayer(i)
        srs = capa.GetSpatialRef()
        src = f"{srs.GetName()} ({srs.GetAuthorityName(None)}:{srs.GetAuthorityCode(None)})" if srs else "sin SRC"
        print(f"capa del archivo: «{capa.GetName()}» · tipo declarado {ogr.GeometryTypeToName(capa.GetGeomType())} · "
              f"{capa.GetFeatureCount()} elementos · SRC {src}")
        definicion = capa.GetLayerDefn()
        print("  campos:", [definicion.GetFieldDefn(j).GetName() for j in range(definicion.GetFieldCount())])
    capa = definicion = ds = None  # cerrar el archivo antes de apagar QGIS
except ImportError as e:
    print("sin los enlaces de GDAL para Python:", e)

print()
print("subcapas que ve QGIS, una por tipo de geometría:")
for d in comun.subcapas_kmz():
    print(f"  - «{d.name()}» · {QgsWkbTypes.displayString(d.wkbType())} · {d.featureCount()} elementos · uri {d.uri()}")

for tipo, nombre in ((Qgis.GeometryType.Line, comun.CAPA_KMZ_LINEA), (Qgis.GeometryType.Point, comun.CAPA_KMZ_PUNTO)):
    capa = comun.capa_del_kmz(tipo, nombre)
    print()
    print(comun.describir(capa))
    for f in capa.getFeatures():
        g = f.geometry()
        alturas = [round(v.z(), 3) for v in g.vertices()]
        nombre_f = f["Name"] if "Name" in f.fields().names() else f[0]
        print(f"  «{nombre_f}» · {QgsWkbTypes.displayString(g.wkbType())} · {g.asWkt(5)}")
        print(f"    altura de cada vértice: {alturas}")
        print("    atributos:", {k: f[k] for k in f.fields().names() if f[k] not in (None, "")})

del capa  # las capas sueltas se borran antes de apagar QGIS
app.exitQgis()
sys.exit(0)
