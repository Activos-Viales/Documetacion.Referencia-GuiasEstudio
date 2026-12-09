#!/bin/bash
# EJ-N9.4 · Dentro del contenedor de QGIS, sin pantalla. Uso: paso-qgis.sh tecnico | consulta
set -u
cd /ej/src
RC=0
paso() { echo; echo "######## $*"; "$@"; local r=$?; echo "rc: $r"; [ $r -eq 0 ] || RC=1; }
case "$1" in
  tecnico)  paso qgis_process --version
            paso python3 armar-proyecto.py
            paso python3 editar-como-tecnico.py /ej/capturas/tramos-en-qgis.png ;;
  consulta) paso python3 intentar-como-consulta.py ;;
esac
exit $RC
