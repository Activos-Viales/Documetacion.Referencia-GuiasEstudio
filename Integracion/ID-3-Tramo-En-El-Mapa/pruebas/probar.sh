#!/bin/bash
# EJ-N9.I · El tramo de punta a punta, con el sistema arriba («docker compose … up -d --build --wait»):
# la aplicación dio de alta dos tramos sin dibujo → el técnico los dibuja desde QGIS, con su cuenta → la base firma el
# cambio y frena la línea que sale de la provincia → la capa publicada → la API la entrega como GeoJSON → el mapa la
# dibuja en un navegador sin salida a internet. Al final, la aplicación da de baja un tramo y el mapa deja de mostrarlo.
# Uso, desde la carpeta de ID-3:  bash pruebas/probar.sh <archivo de variables, fuera del repositorio>
set -u
cd "$(dirname "$0")/.."
ENV=${1:?uso: bash pruebas/probar.sh <archivo de variables>}
set -a; . "$ENV"; set +a
API=http://127.0.0.1:${ID3_PUERTO_API:-8090}
MAPA=http://127.0.0.1:${ID3_PUERTO_MAPA:-8091}
dc() { docker compose --env-file "$ENV" "$@"; }
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
RC=0
fallo() { echo "!! $*"; RC=1; }

# Una orden SQL con una cuenta, por TCP y con su clave, dentro de la base.
como() {  # $1 = cuenta, $2 = orden SQL o -f <archivo>
  local cuenta=$1 clave; shift
  case "$cuenta" in tramos_app) clave=$TRAMOS_APP_CLAVE;; tramos_consulta) clave=$TRAMOS_CONSULTA_CLAVE;; esac
  dc exec -T -e PGPASSWORD="$clave" base psql -h 127.0.0.1 -U "$cuenta" -d tramos "$@" 2>&1
}
# La capa que entrega la API: encabezados, el GeoJSON y cuántos tramos trae. $1 = los tramos esperados.
capa() {
  echo "\$ curl -i $API/api/capa"
  curl -sS -i "$API/api/capa" | tr -d '\r' | tee "$T/capa.txt" | grep -iE '^(HTTP|content-type|x-tramos-sin-dibujo)'
  sed '1,/^$/d' "$T/capa.txt"
  local n; n=$(grep -c '"tipo": "tramo"' "$T/capa.txt")
  echo "tramos en la capa: $n (se esperaban $1)"; [ "$n" = "$1" ] || fallo "la capa no trae los tramos esperados"
}
firmas() {
  echo "\$ (consulta) quién firmó cada tramo"
  como tramos_consulta -c "SELECT \"Codigo\", \"AutorDelAlta\", \"AutorDeLaModificacion\", \"DadoDeBaja\", ST_AsText(\"Geometria\", 5) AS \"Geometria\" FROM \"Tramos\" ORDER BY 1"
}
mapa() {  # $1 = nombre de la captura, $2 = fondo (opcional); $3 = los tramos que tiene que dibujar
  echo "\$ docker compose run --rm navegador $1 $2"
  dc run --rm -T navegador "$1" $2 2>&1 | tee "$T/mapa.txt"
  grep -q "tramos dibujados: $3 " "$T/mapa.txt" || fallo "el mapa no dibujó $3 tramos"
  grep -q "cortados antes de salir: 0 " "$T/mapa.txt" || [ -n "$2" ] || fallo "sin fondo, el mapa pidió algo a otro servidor"
}

echo "### 1 · la API y el mapa contestan (hasta 60 s)"
for i in $(seq 1 60); do curl -sf -o /dev/null "$API/api/capa" && curl -sf -o /dev/null "$MAPA/" && break; sleep 1; done
echo "contestaron al intento $i"
dc ps --format '{{.Service}} {{.State}} {{.Ports}}'

echo; echo "### 2 · antes del técnico: dos tramos dados de alta por la aplicación, sin dibujo"
firmas
capa 0
[ -f "${ID3_MODULOS_NAVEGADOR:-../../../modulos-navegador}/node_modules/playwright-core/package.json" ] || {
  echo "\$ docker compose run --rm navegador-modulos"; dc run --rm -T navegador-modulos 2>&1 | tail -n 3; }
mapa 1-antes-del-tecnico "" 0

echo; echo "### 3 · el técnico, desde QGIS y con su cuenta: dibuja las dos líneas y prueba una que sale de la provincia"
echo "\$ docker compose run --rm qgis"
dc run --rm -T qgis 2>&1 | grep -v '^$'; r=${PIPESTATUS[0]}
echo "rc del contenedor de QGIS: $r"; [ "$r" = 0 ] || fallo "QGIS no hizo lo esperado"

echo; echo "### 4 · después del técnico: la base firmó el cambio, y la línea de afuera no entró"
firmas
capa 2
echo "\$ (consulta) el largo de cada tramo publicado, de dos formas"
como tramos_consulta -f /id3/pruebas/medir.sql

echo; echo "### 5 · el mapa, sin fondo y con el fondo de OpenStreetMap cortado"
mapa 2-despues-del-tecnico "" 2
mapa 3-fondo-cortado osm 2

echo; echo "### 6 · la aplicación da de baja RN99990030: la capa publicada no muestra bajas"
como tramos_app -c "UPDATE \"Tramos\" SET \"DadoDeBaja\" = true, \"AutorDeLaModificacion\" = 'beto.carga' WHERE \"Codigo\" = 'RN99990030'"
capa 1
mapa 4-con-una-baja "" 1

echo; echo "### 7 · las imágenes"
docker image inspect postgis/postgis:18-3.7 qgis/qgis:3.44.16-noble mcr.microsoft.com/dotnet/sdk:10.0.403 \
  mcr.microsoft.com/playwright:v1.62.1-noble --format '{{index .RepoTags 0}} {{json .RepoDigests}}'
echo "rc final: $RC"
exit $RC
