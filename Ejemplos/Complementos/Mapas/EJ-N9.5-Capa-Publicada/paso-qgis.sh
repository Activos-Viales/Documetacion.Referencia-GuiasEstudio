#!/bin/bash
# EJ-N9.5 · Dentro del contenedor de QGIS, sin pantalla. Uso: paso-qgis.sh consulta | tecnico
# Los guiones importan comun.py de EJ-N9.4, montado en /ej94 (PYTHONPATH).
set -u
cd /ej/src
export PYTHONPATH=/ej94/src
RC=0
paso() { echo; echo "######## $*"; "$@"; local r=$?; echo "rc: $r"; [ $r -eq 0 ] || RC=1; }
case "$1" in
  consulta) paso python3 armar-proyecto.py
            paso python3 ver-como-consulta.py /ej/capturas/capa-publicada.png ;;
  tecnico)  paso python3 editar-como-tecnico.py ;;
esac
exit $RC
