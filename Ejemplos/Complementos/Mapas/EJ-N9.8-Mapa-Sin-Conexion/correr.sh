#!/bin/bash
# EJ-N9.8 · El mapa del tramo sin conexión: genera las teselas propias, arma el bundle con Leaflet 1.9.4 y abre el
# mapa en un navegador SIN RED, con el fondo propio y con el «de la oficina».
# Uso: bash correr.sh   (desde cualquier carpeta; sólo necesita Docker Engine y las tres imágenes fijadas abajo)
# PW (opcional): carpeta FUERA del repo donde se instala playwright-core (por defecto, /tmp/pw-ej-n9-8).
# LANZAR (opcional): otro lanzador de cada contenedor. Recibe los argumentos de docker run sin «docker run»
# y tiene que agregar --rm.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
PW=${PW:-/tmp/pw-ej-n9-8}
QGIS=qgis/qgis:3.44.16-noble                       # trae GDAL con Python y gdal2tiles
NODE=node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a   # node:22-alpine, Node 22.23.5
NAVEGADOR=mcr.microsoft.com/playwright:v1.62.1-noble
YO=(--user "$(id -u):$(id -g)" -e HOME=/tmp)
mkdir -p "$PW"

lanzar() { if [ -n "${LANZAR:-}" ]; then "$LANZAR" "$@"; else docker run --rm "$@"; fi; }
RC=0

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · las teselas propias: un ráster ILUSTRATIVO y gdal2tiles (imagen de QGIS, sin red)"
lanzar --name guias-ej-n9-8-teselas --network none "${YO[@]}" --ulimit core=0 -e PYTHONDONTWRITEBYTECODE=1 \
  -e GDAL_PAM_ENABLED=NO \
  -v "$DIR":/ej -w /ej "$QGIS" bash -c '
    G=$(command -v gdal2tiles.py || command -v gdal2tiles)
    echo "\$ gdalinfo --version"; gdalinfo --version
    echo "\$ python3 src/teselas/generar.py /tmp/fondo.tif"; python3 src/teselas/generar.py /tmp/fondo.tif || exit 1
    rm -rf dist/teselas
    echo "\$ $(basename "$G") --xyz -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas"
    "$G" --xyz -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas || exit 1
    echo; echo "teselas por nivel de acercamiento:"
    for z in dist/teselas/*/; do echo "  $(basename "$z"): $(find "$z" -name "*.png" | wc -l)"; done
    echo "total: $(find dist/teselas -name "*.png" | wc -l) teselas, $(du -sb dist/teselas | cut -f1) bytes"
    echo "otros archivos que dejó gdal2tiles: $(find dist/teselas -type f ! -name "*.png" | sed "s|dist/teselas/||" | tr "\n" " ")"' \
  || RC=1
echo "rc: $RC"

echo; echo "### 2 · el bundle: npm con versiones exactas y esbuild (Node 22, con red sólo para npm)"
lanzar --name guias-ej-n9-8-npm "${YO[@]}" -v "$DIR":/ej -v "$PW":/pw -w /ej "$NODE" sh -c '
    echo "\$ node --version"; node --version
    if [ -f package-lock.json ]; then echo "\$ npm ci"; npm ci --no-audit --no-fund || exit 1
    else echo "\$ npm install (crea package-lock.json)"; npm install --no-audit --no-fund || exit 1; fi
    echo "\$ npm ls --depth=0"; npm ls --depth=0
    echo "\$ npm run build"; npm run build || exit 1
    ls -l dist/mapa.js dist/leaflet.css
    echo "\$ npm install --prefix /pw --no-save playwright-core@1.62.1   (fuera del repo, sólo para la captura)"
    npm install --prefix /pw --no-save --no-audit --no-fund playwright-core@1.62.1 || exit 1' \
  || RC=1
echo "rc: $RC"

echo; echo "### 3 · el navegador, SIN RED: el anfitrión y Chromium en el mismo contenedor"
lanzar --name guias-ej-n9-8-navegador --network none "${YO[@]}" -v "$DIR":/ej -v "$PW":/pw:ro -w /ej "$NAVEGADOR" bash -c '
    node src/anfitrion/servir.mjs > /tmp/anfitrion.log 2>&1 &
    for _ in $(seq 1 20); do grep -q "anfitrión en" /tmp/anfitrion.log && break; sleep 0.5; done
    echo "\$ node tests/captura.cjs"
    NODE_PATH=/pw/node_modules node tests/captura.cjs; r=$?
    echo; echo "== lo que registró el anfitrión, contado por ruta y estado"
    sed -E "s|/teselas/([0-9]+)/[0-9]+/[0-9]+\.png|/teselas/\1/x/y.png|" /tmp/anfitrion.log | sort | uniq -c
    exit $r' \
  || RC=1
echo "rc: $RC"

echo; echo "### 4 · la compuerta del fondo, en los archivos: ¿quién nombra el servidor de teselas de OpenStreetMap?"
grep -rl "tile.openstreetmap.org" "$DIR/src" "$DIR/dist" | sed "s|$DIR/||"
echo "(se espera sólo src/contenido/index.html, que lo usa para la falla provocada)"

echo; echo "### 5 · las imágenes usadas"
for i in "$QGIS" "$NODE" "$NAVEGADOR"; do docker image inspect "$i" --format "$i → {{json .RepoDigests}}"; done
echo "contenedores guias-ej-n9-8 que quedan: $(docker ps -aq --filter name=guias-ej-n9-8 | wc -l)"
exit $RC
