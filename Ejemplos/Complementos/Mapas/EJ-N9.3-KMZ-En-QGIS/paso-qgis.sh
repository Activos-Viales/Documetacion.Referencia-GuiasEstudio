#!/bin/bash
# EJ-N9.3 · Dentro del contenedor de QGIS, sin pantalla: la versión, el KMZ, el proyecto y la edición.
set -u
cd /ej/src
RC=0
paso() { echo; echo "######## $*"; "$@"; local r=$?; echo "rc: $r"; [ $r -eq 0 ] || RC=1; }
paso qgis_process --version
paso python3 armar-kmz.py doc.kml red-sintetica.kmz
paso python3 abrir-kmz.py
paso python3 armar-proyecto.py
paso python3 pegar-linea.py /ej/capturas/red-en-qgis.png
exit $RC
