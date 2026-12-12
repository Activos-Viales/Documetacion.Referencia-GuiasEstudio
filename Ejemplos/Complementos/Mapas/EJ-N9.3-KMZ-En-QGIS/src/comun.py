"""EJ-N9.3 · Lo común a los tres guiones de PyQGIS: arrancar QGIS sin pantalla y armar las capas."""
import os

from qgis.core import (Qgis, QgsApplication, QgsDataSourceUri, QgsProviderRegistry,
                       QgsVectorLayer, QgsWkbTypes)

KMZ = "/ej/src/red-sintetica.kmz"
PROYECTO = "/ej/src/red.qgs"
CAPA_KMZ_LINEA = "KMZ: línea"
CAPA_KMZ_PUNTO = "KMZ: punto"
CAPA_TRAMOS = "tramo"


def iniciar():
    """QGIS sin ventana: QT_QPA_PLATFORM=offscreen va en el entorno del contenedor."""
    app = QgsApplication([], True)
    app.initQgis()
    return app


def subcapas_kmz(ruta=KMZ):
    """Lo que QGIS ve adentro del KMZ, separado por tipo de geometría."""
    flags = Qgis.SublayerQueryFlags(Qgis.SublayerQueryFlag.ResolveGeometryType | Qgis.SublayerQueryFlag.CountFeatures)
    return QgsProviderRegistry.instance().querySublayers(ruta, flags)


def capa_del_kmz(tipo, nombre, ruta=KMZ):
    """La subcapa del KMZ de un tipo (Qgis.GeometryType.Line o .Point), como capa de QGIS."""
    for d in subcapas_kmz(ruta):
        if QgsWkbTypes.geometryType(d.wkbType()) == tipo:
            return QgsVectorLayer(d.uri(), nombre, d.providerKey())
    raise RuntimeError(f"el KMZ no trae una subcapa de tipo {tipo}")


def capa_tramos():
    """La capa de tramos en PostGIS. Usuario y contraseña NO van en la capa: libpq los toma del
    entorno (PGUSER, PGPASSWORD), así que el proyecto .qgs no guarda ninguna credencial."""
    uri = QgsDataSourceUri()
    uri.setConnection(os.environ["PGHOST"], os.environ.get("PGPORT", "5432"),
                      os.environ["PGDATABASE"], "", "")
    uri.setDataSource("public", "tramo", "geometria", "", "id")
    uri.setSrid("4326")
    uri.setWkbType(Qgis.WkbType.LineString)
    return QgsVectorLayer(uri.uri(False), CAPA_TRAMOS, "postgres")


def describir(capa):
    return (f"{capa.name()} · proveedor {capa.providerType()} · válida {capa.isValid()} · "
            f"SRC {capa.crs().authid()} · tipo {QgsWkbTypes.displayString(capa.wkbType())} · "
            f"{capa.featureCount()} elementos")
