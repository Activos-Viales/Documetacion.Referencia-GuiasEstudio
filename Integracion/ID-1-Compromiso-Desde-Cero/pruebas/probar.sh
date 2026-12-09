#!/bin/bash
# probar.sh · las pruebas del sistema levantado: la API contra la base, y el panel.
# Uso (desde esta carpeta, con el sistema arriba):  bash pruebas/probar.sh [puerto-api] [puerto-panel]
# Da de alta el tramo RN99990040 (ILUSTRATIVO). Si ya existe, el alta responde 422, como en EJ-N3.3, y las consultas siguen.
API=http://127.0.0.1:${1:-8080}
PANEL=http://127.0.0.1:${2:-8081}
pedir() { echo; echo "\$ curl $*"; curl -sS -w '\nHTTP %{http_code}\n' "$@"; }

# «up --wait» espera a que la base esté sana y a que la API y el panel corran, pero la API no tiene healthcheck:
# puede tardar unos segundos más en atender. Se la espera hasta 30 s.
echo "\$ curl $API/capas   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API contestó al intento $i"

pedir "$API/capas"
pedir "$API/api/tramos?ruta=RN9999"
pedir -i -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
pedir "$API/api/tramos?ruta=RN9999"
pedir "$API/api/tramos?ruta=RN9998"
echo; echo "\$ curl -s $PANEL/ | grep -o '<title>[^<]*</title>'"
curl -sS -o /tmp/panel.html -w 'HTTP %{http_code}\n' "$PANEL/"; grep -o '<title>[^<]*</title>' /tmp/panel.html
