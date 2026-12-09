"""EJ-N9.3 · Arma el KMZ: un ZIP con el KML adentro, llamado doc.kml, como lo deja Google Earth.
La fecha de la entrada va fija para que el archivo salga igual en cada corrida.
Uso: python3 armar-kmz.py <doc.kml> <salida.kmz>"""
import sys
import zipfile

kml, kmz = sys.argv[1], sys.argv[2]
with open(kml, "rb") as f:
    datos = f.read()
entrada = zipfile.ZipInfo("doc.kml", date_time=(2026, 12, 9, 0, 0, 0))
entrada.compress_type = zipfile.ZIP_DEFLATED
with zipfile.ZipFile(kmz, "w") as z:
    z.writestr(entrada, datos)
with zipfile.ZipFile(kmz) as z:
    for i in z.infolist():
        print(f"{kmz}: contiene {i.filename} ({i.file_size} bytes; comprimido, {i.compress_size})")
