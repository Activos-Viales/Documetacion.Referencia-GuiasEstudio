#!/bin/bash
# caja-negra.sh · las pruebas del contrato del tramo (EJ-N3.6) contra una API levantada, sólo por HTTP.
# Uso: bash caja-negra.sh <url-de-la-api> [token]
#   Sin token, sólo corre la parte 1. Con token, también la 2. Una API que no pide credencial recibe el token y no lo mira.
# Lo que se espera sale del contrato escrito, contrato/tramos-v1.openapi.json de EJ-N3.6, no del código de la API:
#   1. cada operación del contrato declara el esquema Bearer y el 401: sin token, responde 401;
#   2. con token, las operaciones del tramo (HC-2 y HC-3) responden lo que el contrato declara, con los campos y tipos
#      de TramoResponse. El bacheo (HC-5) no es de la porción E1: sólo entra en la parte 1.
# Precondición: existe la ruta RN9999 (el conjunto de datos de ejemplo). Escribe en la base: da de alta RN99990070, y
# también RN99990061 o RN99990083 si la API acepta un alta sin token o con una progresiva como texto. Cada alta usa un
# código propio, para que un alta aceptada no cambie el resultado de la siguiente comprobación.
# Cada comprobación imprime «bien» o «MAL»; al final, la cuenta. Sale con 1 si alguna dio MAL.
# Necesita curl y jq.
set -u
API=${1:?falta la url de la API}
TOKEN=${2:-}
AQUI=$(cd "$(dirname "$0")" && pwd)
CONTRATO=${CONTRATO:-$AQUI/../../../../Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/contrato/tramos-v1.openapi.json}
R=$(mktemp -d)
trap 'rm -rf "$R"' EXIT
BIEN=0; MAL=0
JSON='Content-Type: application/json'
NINGUNO=00000000-0000-4000-8000-000000000001   # un Id que no existe

mirar() { # mirar «qué se espera» <condición…>
  local que=$1; shift
  if "$@"; then BIEN=$((BIEN + 1)); echo "  bien: $que"; else MAL=$((MAL + 1)); echo "  MAL: $que"; fi
}
# pedir <con|sin> <curl…>: la respuesta queda en $R/cuerpo y el código en $R/codigo.
pedir() {
  local credencial=$1; shift
  local h=()
  [ "$credencial" = con ] && [ -n "$TOKEN" ] && h=(-H "Authorization: Bearer $TOKEN")
  echo; echo "\$ curl $* ${h:+(con token)}"
  curl -sS -o "$R/cuerpo" -w '%{http_code}' "${h[@]}" "$@" > "$R/codigo" 2>"$R/error" || cat "$R/error"
  echo "HTTP $(cat "$R/codigo")"; head -c 400 "$R/cuerpo"; echo
}
es() { [ "$(cat "$R/codigo")" = "$1" ]; }
declarado() { # declarado <método> <ruta del contrato>: el código recibido está entre las respuestas del contrato
  jq -e --arg m "$1" --arg p "$2" --arg c "$(cat "$R/codigo")" '.paths[$p][$m].responses | has($c)' "$CONTRATO" >/dev/null
}
# campos_de <archivo> <filtro jq que da el objeto>: cada campo de TramoResponse está, con el tipo JSON del contrato.
campos_de() {
  local archivo=$1 filtro=$2 nombre tipo_contrato tipo_real ok=0
  for nombre in $(jq -r '.components.schemas.TramoResponse.properties | keys[]' "$CONTRATO"); do
    tipo_contrato=$(jq -r --arg n "$nombre" '.components.schemas.TramoResponse.properties[$n].type
      | if type == "array" then map(select(. != "null"))[0] else . end' "$CONTRATO")
    tipo_real=$(jq -r --arg n "$nombre" "$filtro | .[\$n] | type" "$archivo" 2>/dev/null)
    if [ "$tipo_real" != "$tipo_contrato" ]; then
      echo "    el campo «$nombre»: el contrato dice $tipo_contrato y llegó ${tipo_real:-nada}"; ok=1
    fi
  done
  return $ok
}

echo "contrato: $(basename "$CONTRATO") · operaciones: $(jq -r '[.paths[] | keys[]] | length' "$CONTRATO")"
echo "\$ curl $API/api/tramos?ruta=RN9999   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/api/tramos?ruta=RN9999" && break; sleep 1; done
echo "la API contestó al intento $i"

echo; echo "=== 1. Sin token: cada operación del contrato responde 401"
CUERPO_TRAMO='{"codigo":"RN99990070","superficie":"Pavimentada","progresivaOrigenKm":40,"progresivaDestinoKm":45}'
CUERPO_SIN_TOKEN='{"codigo":"RN99990061","superficie":"Pavimentada","progresivaOrigenKm":60,"progresivaDestinoKm":61}'
CUERPO_BACHEO='{"fecha":"2026-03-01","areaM2":12.5}'
pedir sin "$API/api/tramos?ruta=RN9999"
mirar "GET /api/tramos sin token: 401" es 401
pedir sin -X POST "$API/api/tramos" -H "$JSON" -d "$CUERPO_SIN_TOKEN"
mirar "POST /api/tramos sin token: 401" es 401
pedir sin "$API/api/tramos/$NINGUNO"
mirar "GET /api/tramos/{id} sin token: 401" es 401
pedir sin -X POST "$API/api/tramos/$NINGUNO/bacheos" -H "$JSON" -d "$CUERPO_BACHEO"
mirar "POST /api/tramos/{tramoId}/bacheos sin token: 401" es 401
pedir sin "$API/api/bacheos/$NINGUNO"
mirar "GET /api/bacheos/{id} sin token: 401" es 401

if [ -z "$TOKEN" ]; then
  echo; echo "sin token: la parte 2 no corre"
else
  echo; echo "=== 2. Con token: el tramo (HC-2 y HC-3), como dice el contrato"
  pedir con -X POST "$API/api/tramos" -H "$JSON" -d "$CUERPO_TRAMO" -D "$R/cabeceras"
  mirar "POST /api/tramos válido: 201" es 201
  ID=$(jq -r '.id // empty' "$R/cuerpo" 2>/dev/null)
  UBICACION=$(grep -i '^location:' "$R/cabeceras" 2>/dev/null | tr -d '\r' | cut -d' ' -f2)
  mirar "y trae Location (el contrato: «Location apunta a la consulta del tramo»)" test -n "$UBICACION"
  [ -z "$ID" ] && ID=${UBICACION##*/}
  pedir con "$API/api/tramos/${ID:-$NINGUNO}"
  mirar "GET /api/tramos/{id} del tramo nuevo: 200" es 200
  mirar "con los campos de TramoResponse y sus tipos" campos_de "$R/cuerpo" '.'
  mirar "y el código que se dio de alta" test "$(jq -r '.codigo' "$R/cuerpo" 2>/dev/null)" = RN99990070
  pedir con "$API/api/tramos/$NINGUNO"
  mirar "GET /api/tramos/{id} que no existe: 404" es 404
  pedir con "$API/api/tramos?ruta=RN9999"
  mirar "GET /api/tramos?ruta=RN9999: 200" es 200
  mirar "una lista con los campos de TramoResponse" campos_de "$R/cuerpo" '.[0]'
  mirar "que trae RN99990070" grep -q '"RN99990070"' "$R/cuerpo"
  pedir con "$API/api/tramos"
  mirar "GET /api/tramos sin «ruta», que es obligatorio: un código declarado" declarado get /api/tramos
  mirar "y es 400" es 400
  pedir con -X POST "$API/api/tramos" -H "$JSON" -d '{"codigo":"RN99990081","progresivaOrigenKm":50,"progresivaDestinoKm":55}'
  mirar "sin «superficie», que es obligatoria: 400" es 400
  pedir con -X POST "$API/api/tramos" -H "$JSON" \
    -d '{"codigo":"RN99990082","superficie":"Ripio","progresivaOrigenKm":50,"progresivaDestinoKm":55}'
  mirar "una superficie fuera del enum: 400" es 400
  pedir con -X POST "$API/api/tramos" -H "$JSON" \
    -d '{"codigo":"RN99990083","superficie":"Pavimentada","progresivaOrigenKm":"50","progresivaDestinoKm":55}'
  mirar "una progresiva como texto, cuando el contrato dice number: 400" es 400
  pedir con -X POST "$API/api/tramos" -H "$JSON" \
    -d '{"codigo":"RN99990084","superficie":"Pavimentada","progresivaOrigenKm":55,"progresivaDestinoKm":50}'
  mirar "un destino menor que el origen: un código declarado (400 o 422)" declarado post /api/tramos
  mirar "y no es 201" test "$(cat "$R/codigo")" != 201
  mirar "y no es por el código: el motivo no es «ya existe»" sh -c '! grep -qi "ya existe" "$1"' _ "$R/cuerpo"
fi

echo; echo "=== la cuenta: $BIEN bien, $MAL MAL"
[ "$MAL" -eq 0 ]
