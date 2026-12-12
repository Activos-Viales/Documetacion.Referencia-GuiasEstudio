#!/bin/bash
# EJ-N9.8 · Falla provocada del orden de las filas: las teselas del fondo propio cortadas en orden TMS (gdal2tiles sin
# --xyz) y servidas donde el mapa busca las suyas. El mapa no cambia: Leaflet las pide en orden XYZ, el de por defecto.
# Uso: bash orden-tms.sh   (después de correr.sh, que deja dist/mapa.js y playwright-core en $PW)
# PW y LANZAR (opcionales): los mismos de correr.sh.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
PW=${PW:-/tmp/pw-ej-n9-8}
QGIS=qgis/qgis:3.44.16-noble
NAVEGADOR=mcr.microsoft.com/playwright:v1.62.1-noble
YO=(--user "$(id -u):$(id -g)" -e HOME=/tmp)
lanzar() { if [ -n "${LANZAR:-}" ]; then "$LANZAR" "$@"; else docker run --rm "$@"; fi; }
[ -f "$DIR/dist/mapa.js" ] && [ -d "$DIR/dist/teselas" ] && [ -d "$PW/node_modules/playwright-core" ] \
  || { echo "falta correr antes correr.sh (dist/ y playwright-core en $PW)"; exit 2; }
RC=0

echo "### 1 · las mismas teselas, en orden TMS: gdal2tiles sin --xyz, en dist/teselas-tms (sin red)"
lanzar --name guias-ej-n9-8-tms-teselas --network none "${YO[@]}" --ulimit core=0 -e PYTHONDONTWRITEBYTECODE=1 \
  -e GDAL_PAM_ENABLED=NO \
  -v "$DIR":/ej -w /ej "$QGIS" bash -c '
    G=$(command -v gdal2tiles.py || command -v gdal2tiles)
    python3 src/teselas/generar.py /tmp/fondo.tif > /dev/null || exit 1
    rm -rf dist/teselas-tms
    echo "\$ $(basename "$G") -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas-tms"
    "$G" -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas-tms > /dev/null || exit 1
    echo "total: $(find dist/teselas-tms -name "*.png" | wc -l) teselas"
    filas() { find "$1/14" -name "*.png" | sed -E "s|.*/([0-9]+)\.png|\1|" | sort -n | uniq | tr "\n" " "; }
    echo "filas del nivel 14 en dist/teselas (XYZ):     $(filas dist/teselas)"
    echo "filas del nivel 14 en dist/teselas-tms (TMS): $(filas dist/teselas-tms)"
    echo "2^14 - 1 - fila XYZ:                          $(for y in $(filas dist/teselas); do echo -n "$((16383 - y)) "; done)"' \
  || RC=1
echo "rc: $RC"

echo; echo "### 2 · el navegador, SIN RED, con las teselas TMS en la carpeta de las teselas"
lanzar --name guias-ej-n9-8-tms-navegador --network none "${YO[@]}" -v "$DIR":/ej -v "$PW":/pw:ro \
  -v "$DIR/dist/teselas-tms":/ej/dist/teselas:ro -w /ej "$NAVEGADOR" bash -c '
    node src/anfitrion/servir.mjs > /tmp/anfitrion.log 2>&1 &
    for _ in $(seq 1 20); do grep -q "anfitrión en" /tmp/anfitrion.log && break; sleep 0.5; done
    echo "\$ node tests/orden-tms.cjs"
    NODE_PATH=/pw/node_modules node tests/orden-tms.cjs; r=$?
    echo; echo "== lo que registró el anfitrión, contado por ruta y estado"
    sed -E "s|/teselas/([0-9]+)/[0-9]+/[0-9]+\.png|/teselas/\1/x/y.png|" /tmp/anfitrion.log | sort | uniq -c
    exit $r' \
  || RC=1
echo "rc: $RC"
exit $RC
