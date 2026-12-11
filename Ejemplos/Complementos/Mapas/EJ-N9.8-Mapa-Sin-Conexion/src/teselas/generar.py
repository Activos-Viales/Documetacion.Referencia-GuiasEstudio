"""EJ-N9.8 · El fondo propio: un ráster chico, ILUSTRATIVO, que después gdal2tiles corta en teselas.

No es un mapa real: es un fondo dibujado con GDAL (una cuadrícula cada 0,01 grados, una laguna y dos caminos,
uno sobre el tramo sintético de EJ-N6.6), para que las teselas tengan algo que ver y se distingan del gris.
En un proyecto de verdad este ráster sería una ortofoto o un mapa con licencia que permita el uso sin conexión.

Uso (dentro de la imagen de QGIS, que trae GDAL con Python):  python3 generar.py <salida.tif>
"""
import sys
from osgeo import gdal, ogr, osr

gdal.UseExceptions()

# El área que se empaqueta, en grados (EPSG:4326): alrededor del tramo RN99990020, con la línea de EJ-N6.6 (allí, RN99990040).
OESTE, ESTE, SUR, NORTE = -58.42, -58.33, -34.64, -34.58
ANCHO, ALTO = 1350, 900  # unos 6 m por píxel
FONDO = (240, 236, 226)


def capa_con(geometrias):
    """Una capa en memoria con las geometrías dadas, para quemarlas en el ráster."""
    fuente = ogr.GetDriverByName("Memory").CreateDataSource("")
    srs = osr.SpatialReference()
    srs.ImportFromEPSG(4326)
    srs.SetAxisMappingStrategy(osr.OAMS_TRADITIONAL_GIS_ORDER)  # x = longitud, y = latitud
    capa = fuente.CreateLayer("c", srs)
    for g in geometrias:
        f = ogr.Feature(capa.GetLayerDefn())
        f.SetGeometry(g)
        capa.CreateFeature(f)
    return fuente, capa


def main(salida):
    srs = osr.SpatialReference()
    srs.ImportFromEPSG(4326)
    destino = gdal.GetDriverByName("GTiff").Create(salida, ANCHO, ALTO, 3, gdal.GDT_Byte)
    destino.SetGeoTransform((OESTE, (ESTE - OESTE) / ANCHO, 0, NORTE, 0, -(NORTE - SUR) / ALTO))
    destino.SetProjection(srs.ExportToWkt())
    for banda, valor in enumerate(FONDO, start=1):
        destino.GetRasterBand(banda).Fill(valor)

    cuadricula = []
    for i in range(1, 9):
        x = OESTE + i * 0.01
        cuadricula.append(ogr.CreateGeometryFromWkt(f"LINESTRING({x} {SUR}, {x} {NORTE})").Buffer(0.00005))
    for i in range(1, 6):
        y = SUR + i * 0.01
        cuadricula.append(ogr.CreateGeometryFromWkt(f"LINESTRING({OESTE} {y}, {ESTE} {y})").Buffer(0.00005))
    laguna = ogr.CreateGeometryFromWkt("POINT(-58.385 -34.592)").Buffer(0.007)
    camino_del_tramo = ogr.CreateGeometryFromWkt("LINESTRING(-58.4 -34.6, -58.35 -34.62)").Buffer(0.0003)
    camino_cruzado = ogr.CreateGeometryFromWkt("LINESTRING(-58.37 -34.64, -58.372 -34.58)").Buffer(0.0002)

    # Se queman en orden: lo último queda arriba.
    for geometrias, color in (
        (cuadricula, (215, 210, 198)),
        ([laguna], (170, 205, 230)),
        ([camino_cruzado], (175, 175, 175)),
        ([camino_del_tramo], (120, 120, 120)),
    ):
        fuente, capa = capa_con(geometrias)
        gdal.RasterizeLayer(destino, [1, 2, 3], capa, burn_values=list(color))
        fuente = None
    destino.FlushCache()
    destino = None

    info = gdal.Info(salida, format="json")
    print(f"ráster: {salida} · {info['size'][0]}×{info['size'][1]} px · {info['driverShortName']} · "
          f"EPSG:{osr.SpatialReference(wkt=info['coordinateSystem']['wkt']).GetAuthorityCode(None)}")
    print(f"esquinas: {info['cornerCoordinates']['upperLeft']} a {info['cornerCoordinates']['lowerRight']}")


if __name__ == "__main__":
    main(sys.argv[1])
