#!/bin/bash
# PdC-5 · El tramo en el mapa. Levanta el sistema de ID-3 desde cero en un proyecto propio (guias-pdc5, puertos 8092 y
# 8093), y sigue UN tramo que nace en la prueba: la persona de carga lo da de alta por la API → el técnico lo dibuja
# desde QGIS → la persona de carga lo da de baja. En tres momentos mira la capa de la API y lo que dibuja Leaflet en el
# navegador, en el panel del sistema y en el mismo panel apuntado a una capa cargada a mano (la falla provocada).
# Después corre las pruebas de base de EJ-N5.13 contra la misma base, y al salir baja todo (también volúmenes e imágenes).
# Uso, desde la carpeta de PdC-5:  bash pruebas/probar.sh <archivo de variables, fuera del repositorio>
# El archivo de variables es el de ID-3 (copia de su .env.example, con las claves); los puertos los fija esta prueba.
# Cada «$ …» es la orden como la correría el lector. «COMPRUEBA ✓/✗» compara lo obtenido con lo esperado; al final, el
# recuento. Sale con 0 sólo si el sistema pasa todo y la capa a mano da rojo donde tiene que darlo.
set -u
cd "$(dirname "$0")/.."
ENV=$(readlink -f "${1:?uso: bash pruebas/probar.sh <archivo de variables>}")
set -a; . "$ENV"; set +a
export ID3_PUERTO_API=${PDC5_PUERTO_API:-8092} ID3_PUERTO_PANEL=${PDC5_PUERTO_PANEL:-8093}   # ID-3 usa 8090 y 8091
PROYECTO=guias-pdc5
ID3=../../ID-3-Tramo-En-El-Mapa/sistema
API=http://127.0.0.1:$ID3_PUERTO_API
PANEL=http://127.0.0.1:$ID3_PUERTO_PANEL
CODIGO=RN99990050                          # ILUSTRATIVO; no está en el conjunto de ejemplo: nace en esta prueba
PERFILES=(--profile qgis --profile captura --profile falla --profile pdc5 --profile bloques)
dc() { docker compose -p "$PROYECTO" --env-file "$ENV" -f "$ID3/compose.yaml" -f "$ID3/pruebas/cuentas-de-prueba.yaml" \
         -f compose.pdc5.yaml "$@"; }
T=$(mktemp -d)                             # las cookies y las respuestas: fuera del repositorio
BIEN=0 MAL=0 ROJO=0

bajar() {
  echo; echo "### 8 · todo abajo: contenedores, red, volúmenes e imágenes del proyecto"
  echo "\$ docker compose -p $PROYECTO … down -v --rmi local"
  dc "${PERFILES[@]}" down -v --rmi local 2>&1 | grep -E 'Removed|Error' | sed 's/^ *//'
  echo "quedan: $(docker ps -aq --filter label=com.docker.compose.project=$PROYECTO | wc -l) contenedores," \
       "$(docker volume ls -q --filter label=com.docker.compose.project=$PROYECTO | wc -l) volúmenes," \
       "$(docker image ls -q "$PROYECTO-*" | wc -l) imágenes"
  rm -rf "$T"
}

comprueba() {  # <qué> <obtenido> <esperado>
  if [ "$2" = "$3" ]; then BIEN=$((BIEN+1)); echo "COMPRUEBA ✓ $1: «$2»"
  else MAL=$((MAL+1)); echo "COMPRUEBA ✗ $1: obtuve «$2», esperaba «$3»"; fi; }
api() { local quien=$1; shift; echo "\$ curl -b <sesión de $quien> $*"
        curl -sS -b "$T/$quien.txt" -w '\nHTTP %{http_code}\n' "$@" | tr -d '\r' | tee "$T/r.txt"; }
codigo_http() { sed -n 's/^HTTP \([0-9]*\)$/\1/p' "$T/r.txt" | tail -n 1; }
como() {  # <cuenta> <consulta>: SQL con una cuenta de la base, por TCP y con su clave, dentro del servicio db
  local cuenta=$1 clave; case "$cuenta" in tramos_consulta) clave=$TRAMOS_CONSULTA_CLAVE;; tramos_app) clave=$TRAMOS_APP_CLAVE;; esac
  echo "\$ ($cuenta) psql -c '$2'" >&2
  dc exec -T -e PGPASSWORD="$clave" db psql -X -h 127.0.0.1 -U "$cuenta" -d tramos -A -F' | ' -c "$2" 2>&1; }
fila() { como tramos_consulta "SELECT \"Codigo\", \"DadoDeBaja\", \"AutorDelAlta\", \"AutorDeLaModificacion\", \"FechaDeModificacion\", ST_AsText(\"Geometria\", 5) AS \"Geometria\" FROM \"Tramos\" WHERE \"Codigo\" = '$CODIGO'" | tee "$T/fila.txt"; }
campo() { sed -n 2p "$T/fila.txt" | awk -F' [|] ' -v c="$1" '{print $c}'; }
codigos_de_la_capa() {  # los códigos de los tramos del GeoJSON de la API, ordenados y separados por comas («-» si no hay)
  local c; c=$(grep -o '"codigo": *"[^"]*"' "$T/r.txt" | sed 's/.*"\([^"]*\)"$/\1/' | sort | paste -sd, -); echo "${c:--}"; }

momento() {  # <nombre> <lo que se espera en la capa y en el mapa: códigos, o «-»> [captura]
  echo; echo "#### $1 · la capa de la API y lo que dibuja Leaflet (se espera: $2)"
  api consulta "$API/api/capa"
  comprueba "$1 · los tramos de la capa publicada (GET /api/capa)" "$(codigos_de_la_capa)" "$2"
  echo "\$ docker compose run --rm navegador-pdc5 $1 ${3:-}"
  dc run --rm -T navegador-pdc5 "$1" ${3:-} 2>&1 | grep -v -E '^ *Container ' | tee "$T/mapa.txt"
  local s m; s=$(awk '$1=="RESULTADO" && $2=="sistema" {print $4}' "$T/mapa.txt")
  m=$(awk '$1=="RESULTADO" && $2=="capa-a-mano" {print ($3=="ERROR" ? "ERROR" : $4)}' "$T/mapa.txt")
  comprueba "$1 · el mapa del sistema dibuja" "${s:-(sin resultado)}" "$2"
  comprueba "$1 · el mapa del sistema no pidió nada a otro servidor" \
    "$(awk '$1=="RESULTADO" && $2=="sistema" {print $5}' "$T/mapa.txt")" "0"
  if [ -z "$m" ] || [ "$m" = ERROR ]; then
    MAL=$((MAL+1)); echo "COMPRUEBA ✗ $1 · el panel con la capa a mano no se pudo mirar: la falla provocada no corrió"
  elif [ "$m" = "$2" ]; then
    echo "FALLA PROVOCADA · $1 · el mapa con la capa a mano dibuja «$m»: coincide con lo esperado; en este momento, solo, no se distingue"
  else
    ROJO=$((ROJO+1)); echo "FALLA PROVOCADA · $1 · el mapa con la capa a mano dibuja «$m», y se esperaba «$2»: ROJO"
  fi
}

echo "### 0 · antes de empezar: el proyecto $PROYECTO no existe"
echo "\$ docker compose version"; docker compose version
n=$(( $(docker ps -aq --filter label=com.docker.compose.project=$PROYECTO | wc -l) + $(docker volume ls -q --filter label=com.docker.compose.project=$PROYECTO | wc -l) ))
echo "contenedores y volúmenes de $PROYECTO: $n"
[ "$n" = 0 ] || { echo "!! ya hay algo de $PROYECTO: no es desde cero. Bajalo con «down -v» y volvé a correr."; exit 2; }
trap bajar EXIT
date -u +%Y-%m-%dT%H:%M:%SZ

echo; echo "### 1 · el sistema de ID-3 desde cero, más el panel con la capa a mano"
echo "\$ docker compose -p $PROYECTO --env-file <archivo> -f $ID3/compose.yaml -f $ID3/pruebas/cuentas-de-prueba.yaml -f compose.pdc5.yaml --profile falla up -d --build --wait"
dc --profile falla up -d --build --wait > "$T/up.txt" 2>&1; r=$?
echo "(los pasos de las imágenes, de la salida de la construcción; los repetidos de panel-a-mano, que es la misma imagen, se omiten)"
sed -nE 's/^#[0-9]+ (\[(api|panel) [a-z0-9-]+ +[0-9]+\/[0-9]+\] .*)/\1/p' "$T/up.txt" | sort -u
sed 's/ *$//' "$T/up.txt" | grep -E '^ *(Volume|Network|Container) .* (Created|Healthy)$' | sed 's/^ *//'
echo "rc=$r"; [ "$r" = 0 ] || { tail -n 30 "$T/up.txt"; echo "!! el sistema no se levantó"; exit 1; }
for i in $(seq 1 60); do curl -sf -o /dev/null "$API/capas" && curl -s -o /dev/null "$PANEL/ingreso" && break; sleep 1; done
echo "la API y el panel contestaron al intento $i"
dc --profile falla ps --format '{{.Service}} {{.State}} {{.Ports}}'
for cuenta in carga consulta; do
  echo "\$ curl -c <sesión de $cuenta> -X POST $API/api/cuentas/ingreso -d '{\"usuario\":\"$cuenta\",\"clave\":\"…\"}'"
  r=$(curl -sS -c "$T/$cuenta.txt" -o /dev/null -w '%{http_code}' -X POST "$API/api/cuentas/ingreso" \
      -H 'Content-Type: application/json' -d "{\"usuario\":\"$cuenta\",\"clave\":\"$CUENTAS_DE_PRUEBA_CLAVE\"}")
  comprueba "la cuenta $cuenta ingresa" "$r" "204"
done
MODULOS=${ID3_MODULOS_NAVEGADOR:-../../../../modulos-navegador}   # fuera del repositorio; misma profundidad que ID-3
mkdir -p "$MODULOS"        # que la cree tu usuario: si la crea Docker al montarla, queda de root y npm no puede escribir
[ -f "$MODULOS/node_modules/playwright-core/package.json" ] || {
  echo "\$ docker compose run --rm navegador-modulos"; dc run --rm -T navegador-modulos 2>&1 | grep -v -E '^ *Container ' | tail -n 3; }
mkdir -p capturas

echo; echo "### 2 · E1 · la persona de carga da de alta $CODIGO por la API: nace sin dibujo"
api carga -i -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d "{\"codigo\":\"$CODIGO\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":80,\"progresivaDestinoKm\":91.5}"
comprueba "el alta por la API" "$(codigo_http)" "201"
ID=$(grep -i '^location:' "$T/r.txt" | sed 's#.*/##')
echo "id del tramo, el que dio la base: $ID"
fila
comprueba "en la base, sin dibujo y a nombre de la persona de carga" "$(campo 3) $(campo 6)" "carga "
momento M1-alta "-"

echo; echo "### 3 · E3 · el técnico lo dibuja desde QGIS, con su cuenta"
echo "\$ docker compose run --rm -e TRAMO=$CODIGO qgis"
dc run --rm -T -e TRAMO="$CODIGO" qgis 2>&1 | grep -v -E '^$|^ *Container '; r=${PIPESTATUS[0]}
comprueba "QGIS hizo lo esperado (rc del contenedor)" "$r" "0"
fila
F1=$(campo 5)
comprueba "en la base, el dibujo firmado por el técnico" "$(campo 4) $(campo 6)" "tramos_tecnico LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)"
api consulta "$API/api/capa"
comprueba "la capa trae el tramo con el id que dio la base en el alta" "$(grep -c "\"id\": *\"$ID\"" "$T/r.txt")" "1"
momento M2-dibujo "$CODIGO" captura
echo; echo "#### M2-dibujo · la línea de la capa publicada, contra la de la base"
# Una capa con el código bueno y una línea vieja o escrita a mano pasaría la comparación de códigos: se comparan también
# las coordenadas del GeoJSON que publicó la API (la respuesta de GET /api/capa de recién) con las que da la base.
EN_LA_CAPA=$(sed '/^HTTP [0-9]*$/d' "$T/r.txt" | jq -c --arg c "$CODIGO" \
  '[.features[] | select(.properties.codigo == $c) | .geometry.coordinates] | first // "-"' 2>&1)
como tramos_consulta "SELECT ST_AsGeoJSON(\"Geometria\") AS \"Geometria\" FROM \"Tramos\" WHERE \"Codigo\" = '$CODIGO'" | tee "$T/g.txt"
EN_LA_BASE=$(sed -n 2p "$T/g.txt" | jq -c '.coordinates' 2>/dev/null)
echo "las coordenadas, en la capa: $EN_LA_CAPA"
echo "las coordenadas, en la base: ${EN_LA_BASE:-(sin línea)}"
comprueba "M2-dibujo · la línea de la capa publicada es la de la base (ST_AsGeoJSON)" "$EN_LA_CAPA" "${EN_LA_BASE:-(sin línea en la base)}"

echo; echo "### 4 · la baja lógica: la cuenta de consulta no puede; la persona de carga sí"
api consulta -X DELETE "$API/api/tramos/$ID"; comprueba "la cuenta de consulta da de baja" "$(codigo_http)" "403"
api carga -X DELETE "$API/api/tramos/$ID";    comprueba "la persona de carga da de baja" "$(codigo_http)" "204"
api consulta "$API/api/tramos/$ID";           comprueba "el tramo dado de baja, en las consultas" "$(codigo_http)" "404"
momento M3-baja "-" captura

echo; echo "### 5 · …y sigue en la base, con quién lo dio de baja y cuándo"
fila
F2=$(campo 5)
comprueba "la fila sigue: baja, autor de la baja y el dibujo" "$(campo 2) $(campo 4) $(campo 6)" \
  "t carga LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)"
echo "fecha de la modificación: tras el dibujo $F1 · tras la baja $F2"
como tramos_consulta "SELECT '$F2'::timestamptz > '$F1'::timestamptz AS \"la baja es posterior al dibujo\"" | tee "$T/r.txt"
comprueba "la fecha de la baja es posterior a la del dibujo" "$(sed -n 2p "$T/r.txt")" "t"
echo "la cuenta de consulta lee la tabla entera, pero no escribe: intenta deshacer la baja"
como tramos_consulta "UPDATE \"Tramos\" SET \"DadoDeBaja\" = false WHERE \"Codigo\" = '$CODIGO'" | tee "$T/r.txt"
comprueba "la cuenta de consulta no deshace la baja en la base (UPDATE)" \
  "$(grep -o 'permission denied for table Tramos' "$T/r.txt")" "permission denied for table Tramos"
fila
comprueba "después del intento, la fila sigue dada de baja" "$(campo 2)" "t"

echo; echo "### 6 · las pruebas de base de EJ-N5.13, contra la base de $PROYECTO"
echo "\$ docker compose run --rm pruebas-bloques    # dotnet test EJ-N5.13-Casos-Bloques.slnx --filter TestCategory=Base"
dc run --rm -T pruebas-bloques > "$T/bloques.txt" 2>&1; r=$?
echo "(sin los renglones de la pila de llamadas: «at …»)"
grep -v -E '^ *Container |^$|^ +at |^ *Stack ?Trace:' "$T/bloques.txt"
echo "rc de dotnet test: $r"
# Las 19 tienen que pasar: una sola en rojo deja el recuento con un ✗ y el rc final en 1.
pasan=$(grep -cE '^  Passed ' "$T/bloques.txt"); fallan=$(grep -cE '^  Failed ' "$T/bloques.txt")
comprueba "EJ-N5.13: rc de dotnet test" "$r" "0"
comprueba "EJ-N5.13: las que pasan y las que fallan" "$pasan $fallan" "19 0"

echo; echo "### 7 · el recuento"
echo "el sistema: $BIEN ✓ y $MAL ✗"
echo "la falla provocada (el panel con la capa a mano): ROJO en $ROJO de 3 momentos (se espera en 2: M1-alta y M3-baja)"
echo "\$ docker image inspect … (las imágenes que usó la prueba)"
docker image inspect postgis/postgis:18-3.7 qgis/qgis:3.44.16-noble mcr.microsoft.com/dotnet/sdk:10.0.403 \
  mcr.microsoft.com/dotnet/aspnet:10.0.14 mcr.microsoft.com/playwright:v1.62.1-noble node:22-alpine \
  --format '{{index .RepoTags 0}} {{json .RepoDigests}}' 2>&1
RC=0; [ "$MAL" = 0 ] && [ "$ROJO" = 2 ] || RC=1
echo "rc final: $RC"
exit $RC
