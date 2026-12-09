"""EJ-N9.4 · Lo común a los guiones de PyQGIS: arrancar QGIS sin pantalla, la capa de tramos y cómo intentar un cambio."""
import os

from qgis.core import (Qgis, QgsApplication, QgsDataSourceUri, QgsFeatureRequest, QgsVectorLayer, QgsWkbTypes)

PROYECTO = "/ej/src/tramos.qgs"
CAPA_TRAMOS = "Tramos"


def iniciar():
    """QGIS sin ventana: QT_QPA_PLATFORM=offscreen va en el entorno del contenedor."""
    app = QgsApplication([], True)
    app.initQgis()
    return app


def capa_postgis(tabla, nombre, clave="Id"):
    """Una tabla o vista de PostGIS como capa. Usuario y contraseña NO van en la capa: libpq los toma del entorno
    (PGUSER, PGPASSWORD). El mismo proyecto .qgs sirve para las dos cuentas y no guarda ninguna credencial."""
    uri = QgsDataSourceUri()
    uri.setConnection(os.environ["PGHOST"], os.environ.get("PGPORT", "5432"), os.environ["PGDATABASE"], "", "")
    uri.setDataSource("public", tabla, "Geometria", "", clave)
    uri.setSrid("4326")
    uri.setWkbType(Qgis.WkbType.LineString)
    return QgsVectorLayer(uri.uri(False), nombre, "postgres")


def describir(capa):
    return (f"{capa.name()} · proveedor {capa.providerType()} · válida {capa.isValid()} · "
            f"SRC {capa.crs().authid()} · tipo {QgsWkbTypes.displayString(capa.wkbType())} · "
            f"{capa.featureCount()} elementos")


def que_ofrece(capa):
    """Lo que QGIS habilita con la cuenta de la conexión: lo calcula al abrir la capa, preguntándole a la base."""
    return capa.dataProvider().capabilitiesString()


def tramo(capa, codigo):
    pedido = QgsFeatureRequest().setFilterExpression(f"\"Codigo\" = '{codigo}'")
    return next(capa.getFeatures(pedido))


def listar(capa):
    nombres = capa.fields().names()
    for f in sorted(capa.getFeatures(), key=lambda f: str(f["Codigo"])):
        dibujo = f.geometry().asWkt(5) if f.hasGeometry() else "(sin dibujo)"
        linea = f"  {f['Codigo']} · {dibujo}"
        if "AutorDelAlta" in nombres:
            linea += (f" · alta {f['AutorDelAlta']} · modificación {f['AutorDeLaModificacion']} "
                      f"{f['FechaDeModificacion'].toString('yyyy-MM-dd HH:mm:ss t')}")
        print(linea)


def intentar(capa, titulo, cambio):
    """Abre la edición, hace el cambio en la capa y guarda (commitChanges). Devuelve True sólo si el cambio entró
    en la capa y la base lo guardó. Si QGIS no acepta el cambio (la cuenta no tiene ese permiso, y QGIS no lo ofrece)
    o la base lo rechaza al guardar, lo deshace."""
    capa.startEditing()
    hecho = cambio()
    guardado = capa.commitChanges()
    print(f"{titulo}\n    QGIS acepta el cambio en la capa: {hecho} · commitChanges: {guardado}")
    for e in capa.commitErrors():
        print("    ", e)
    if not guardado:
        capa.rollBack()
    capa.reload()
    return hecho and guardado
