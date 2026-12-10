#!/bin/bash
# ID-3 · El tramo en el mapa, de punta a punta, sobre el sistema del caso. Con el sistema arriba y desde cero:
#   docker compose --env-file <archivo> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --build --wait
# recorre E1 → E3: la persona de carga da de alta un tramo por la API (sin dibujo) → el técnico lo dibuja desde QGIS,
# con su cuenta, y la base frena la línea que sale de la provincia → la consulta muestra autor y fecha → la capa
# publicada y el mapa del panel lo muestran → la persona de carga lo da de baja por la API: sale de las consultas, de la
# capa y del mapa, y queda en la base con autor y fecha → respaldo, pérdida del volumen y restauración.
# Uso, desde la carpeta de ID-3 (sistema/):  bash pruebas/probar.sh <archivo de variables, fuera del repositorio>
# Otro proyecto u otros puertos: COMPOSE_PROJECT_NAME y los puertos del archivo de variables (ID3_PUERTO_API…).
set -u
cd "$(dirname "$0")/.."
ENV=$(readlink -f "${1:?uso: bash pruebas/probar.sh <archivo de variables>}")
set -a; . "$ENV"; set +a
API=http://127.0.0.1:${ID3_PUERTO_API:-8090}
PANEL=http://127.0.0.1:${ID3_PUERTO_PANEL:-8091}
CODIGO=RN99990040
dc() { docker compose --env-file "$ENV" -f compose.yaml -f pruebas/cuentas-de-prueba.yaml "$@"; }
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT      # las cookies y el respaldo: fuera del repositorio, se borran al salir
RC=0
fallo() { echo "!! $*"; RC=1; }
mirar() { if eval "$2"; then echo "ok: $1"; else fallo "$1"; fi; }

# Un pedido a la API con la sesión de una cuenta ($1 = carga | consulta). Deja la respuesta en $T/r.txt.
api() { local quien=$1; shift; echo; echo "\$ curl -b <sesión de $quien> $*";
        curl -sS -b "$T/$quien.txt" -w '\nHTTP %{http_code}\n' "$@" | tr -d '\r' | tee "$T/r.txt"; }
es() { grep -q "^HTTP $1\$" "$T/r.txt"; }
ingresar() {
  for cuenta in carga consulta; do
    echo "\$ curl -c <sesión de $cuenta> -X POST $API/api/cuentas/ingreso -d '{\"usuario\":\"$cuenta\",\"clave\":\"…\"}'"
    curl -sS -c "$T/$cuenta.txt" -o /dev/null -w 'HTTP %{http_code}\n' -X POST "$API/api/cuentas/ingreso" \
      -H 'Content-Type: application/json' -d "{\"usuario\":\"$cuenta\",\"clave\":\"$CUENTAS_DE_PRUEBA_CLAVE\"}" | tee "$T/r.txt"
    mirar "la cuenta $cuenta ingresa (204)" 'es 204'
  done
}
# Una orden SQL con una cuenta de la base, por TCP y con su clave, dentro del servicio db.
como() {  # $1 = cuenta, $2… = argumentos de psql
  local cuenta=$1 clave; shift
  case "$cuenta" in tramos_app) clave=$TRAMOS_APP_CLAVE;; tramos_consulta) clave=$TRAMOS_CONSULTA_CLAVE;; esac
  echo "\$ ($cuenta) psql $*"
  dc exec -T -e PGPASSWORD="$clave" db psql -X -h 127.0.0.1 -U "$cuenta" -d tramos "$@" 2>&1
}
fila() { como tramos_consulta -c "SELECT \"Codigo\", \"DadoDeBaja\", \"AutorDelAlta\", \"AutorDeLaModificacion\", \"FechaDeModificacion\", ST_AsText(\"Geometria\", 5) AS \"Geometria\" FROM \"Tramos\" WHERE \"Codigo\" = '$CODIGO'"; }
capa() {  # $1 = los tramos que tiene que traer
  api consulta -i "$API/api/capa" > "$T/capa.txt"
  grep -iE '^(HTTP/|content-type|x-tramos-sin-dibujo)' "$T/capa.txt"; sed '1,/^$/d' "$T/capa.txt" | head -c 900; echo
  local n; n=$(grep -o '"tipo": *"tramo"' "$T/capa.txt" | wc -l)
  echo "tramos en la capa: $n (se esperaban $1)"; [ "$n" = "$1" ] || fallo "la capa no trae $1 tramos"
}
mapa() {  # $1 = nombre de la captura, $2 = los tramos que tiene que dibujar
  echo; echo "\$ docker compose run --rm navegador $1"
  mkdir -p capturas      # que la cree tu usuario: si la crea Docker al montarla, queda de root
  dc run --rm -T navegador "$1" 2>&1 | tee "$T/mapa.txt"; [ "${PIPESTATUS[0]}" = 0 ] || fallo "el navegador terminó con error"
  grep -q "tramos dibujados: $2 " "$T/mapa.txt" || fallo "el mapa no dibujó $2 tramos"
  grep -q "cortados antes de salir: 0 " "$T/mapa.txt" || [ -n "${ID3_FONDO_URL:-}" ] || fallo "sin fondo, el mapa pidió algo a otro servidor"
}
esperar() {
  for i in $(seq 1 60); do curl -sf -o /dev/null "$API/capas" && curl -s -o /dev/null "$PANEL/ingreso" && break; sleep 1; done
  echo "la API y el panel contestaron al intento $i"
}

echo "### 1 · el sistema arriba: la base, la API y el panel"
esperar
dc ps --format '{{.Service}} {{.State}} {{.Ports}}'
ingresar

echo; echo "### 2 · E1 · la persona de carga da de alta $CODIGO por la API: sin dibujo"
api carga -i -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d "{\"codigo\":\"$CODIGO\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}"
mirar "el alta responde 201" 'es 201'
ID=$(grep -i '^location:' "$T/r.txt" | sed 's#.*/##')
echo "id del tramo: $ID"
api carga -X PUT "$API/api/tramos/$ID" -H 'Content-Type: application/json' \
  -d '{"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":32}'
mirar "la aplicación todavía modifica los datos del tramo (204)" 'es 204'
fila
capa 0
echo; echo "La aplicación no mueve la línea: su cuenta no tiene ese permiso (falla provocada)"
como tramos_app -c "UPDATE \"Tramos\" SET \"Geometria\" = ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.25 -34.7)', 4326) WHERE \"Codigo\" = '$CODIGO'" | tee "$T/r.txt"
mirar "la base rechaza que la aplicación dibuje" 'grep -q "permission denied" "$T/r.txt"'

echo; echo "### 3 · E3 · el técnico, desde QGIS y con su cuenta: dibuja la línea y prueba una que sale de la provincia"
echo "\$ docker compose run --rm qgis"
dc run --rm -T qgis 2>&1 | grep -v '^$'; r=${PIPESTATUS[0]}
echo "rc del contenedor de QGIS: $r"; [ "$r" = 0 ] || fallo "QGIS no hizo lo esperado"

echo; echo "### 4 · la consulta: el dibujo con su autor y su fecha"
fila
api consulta "$API/api/tramos/$ID/trazabilidad"
mirar "la API muestra al técnico como autor de la modificación" 'grep -q tramos_tecnico "$T/r.txt"'

echo; echo "### 5 · la capa publicada y el mapa del panel"
capa 1
[ -f "${ID3_MODULOS_NAVEGADOR:-../../../../modulos-navegador}/node_modules/playwright-core/package.json" ] || {
  echo "\$ docker compose run --rm navegador-modulos"; dc run --rm -T navegador-modulos 2>&1 | tail -n 3; }
mapa 1-con-el-dibujo 1

echo; echo "### 6 · la baja lógica: la consulta no puede; la persona de carga sí"
api consulta -X DELETE "$API/api/tramos/$ID"
mirar "la cuenta de consulta no da de baja (403)" 'es 403'
api carga -X DELETE "$API/api/tramos/$ID"
mirar "la persona de carga da de baja (204)" 'es 204'
api consulta "$API/api/tramos/$ID"
mirar "el tramo dado de baja sale de las consultas (404)" 'es 404'
capa 0
mapa 2-con-la-baja 0
echo; echo "…y sigue en la base, con quién lo dio de baja y cuándo:"
fila | tee "$T/r.txt"
mirar "la fila sigue, con la baja firmada por la persona de carga" 'grep -E "^ *$CODIGO *\| *t *\|.*\| *carga *\|" "$T/r.txt" >/dev/null'

echo; echo "### 7 · respaldo y restauración (U-N6.5, como EJ-N6.12): se pierde el volumen y se recupera el tramo"
echo "\$ docker compose exec -T db pg_dump -U postgres -Fc tramos > <respaldo>/tramos.dump"
dc exec -T db pg_dump -U postgres -Fc tramos > "$T/tramos.dump"; echo "rc=$? · $(stat -c %s "$T/tramos.dump") bytes"
echo "\$ docker compose down -v"; dc down -v 2>&1 | tail -n 4
echo "\$ docker compose up -d --wait"; dc up -d --wait 2>&1 | tail -n 4
esperar
echo "\$ docker compose stop api"; dc stop api 2>&1 | tail -n 1
for orden in "dropdb -U postgres tramos" "createdb -U postgres -O tramos_duenio tramos"; do
  echo "\$ docker compose exec -T db $orden"; dc exec -T db $orden; echo "rc=$?"; done
echo "\$ docker compose exec -T db pg_restore -U postgres --exit-on-error -d tramos < <respaldo>/tramos.dump"
dc exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$T/tramos.dump"; r=$?
echo "rc=$r"; [ "$r" = 0 ] || fallo "la restauración falló"
echo "\$ docker compose start api"; dc start api 2>&1 | tail -n 1
esperar
fila | tee "$T/r.txt"
mirar "tras restaurar, el tramo dado de baja sigue en la base, con su dibujo" 'grep -q "LINESTRING" "$T/r.txt"'
ingresar
capa 0

echo; echo "### 8 · las imágenes"
docker image inspect postgis/postgis:18-3.7 qgis/qgis:3.44.16-noble mcr.microsoft.com/dotnet/sdk:10.0.403 \
  mcr.microsoft.com/dotnet/aspnet:10.0.14 mcr.microsoft.com/playwright:v1.62.1-noble \
  --format '{{index .RepoTags 0}} {{json .RepoDigests}}'
echo "rc final: $RC"
exit $RC
