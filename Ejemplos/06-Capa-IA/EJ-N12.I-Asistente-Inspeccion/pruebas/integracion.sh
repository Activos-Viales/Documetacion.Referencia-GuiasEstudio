#!/bin/bash
# integracion.sh · lo que suma EJ-N12.I, probado sobre el sistema levantado: la API del ABM contra la base de ID-1,
# el panel que ahora la lee, y la baja con y sin su permiso (la falla provocada).
# Uso (desde la carpeta del ejemplo, con el sistema arriba):
#   bash pruebas/integracion.sh <archivo-de-claves> [puerto-api] [puerto-panel]
# Escribe en la base: corre una vez, después de la prueba del navegador (que da de alta RN99990040).
# Datos ILUSTRATIVOS.
set -u
CLAVES=$1
API=http://127.0.0.1:${2:-8080}
PANEL=http://127.0.0.1:${3:-8081}
dc() { docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml --env-file "$CLAVES" "$@"; }
pedir() { echo; echo "\$ curl $*"; curl -sS -w '\nHTTP %{http_code}\n' "$@"; }
sql() { echo; echo "\$ docker compose … exec -T db psql -U postgres -d tramos -c '$1'"; dc exec -T db psql -U postgres -d tramos -c "$1"; }

echo "\$ curl $API/capas   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API contestó al intento $i"

# 1. La API es la del ABM: tiene la página (EJ-N4.20). La de ID-1 (EJ-N3.16) no la tenía.
pedir "$API/api/tramos/pagina?page=1&size=10"

# 2. El panel lee la lista de la API por la red del proyecto (Api__BaseUrl=http://api:8080/).
echo; echo "\$ curl -s $PANEL/tramos | grep -o 'RN9999[0-9]*' | sort -u"
curl -sS "$PANEL/tramos" | grep -o 'RN9999[0-9]*' | sort -u

# 3. Un tramo para modificar y dar de baja, sin bacheos.
pedir -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":32,"progresivaDestinoKm":40}'
ID=$(curl -sS "$API/api/tramos/pagina?q=RN99990050" | grep -o '"id":"[^"]*"' | head -1 | cut -d'"' -f4)
echo "id de RN99990050: $ID"
pedir -X PUT "$API/api/tramos/$ID" -H 'Content-Type: application/json' \
  -d '{"superficie":"NoPavimentada","progresivaOrigenKm":32,"progresivaDestinoKm":41}'
pedir "$API/api/tramos/$ID"

# 4. Falla provocada: sin el permiso de baja (el que suma db/31-permiso-de-baja.sh), la base rechaza el DELETE.
sql 'REVOKE DELETE ON "Tramos" FROM tramos_app'
pedir -X DELETE "$API/api/tramos/$ID"
echo; echo '$ docker compose … logs api | grep -m1 -o "permission denied[^\"]*"'
dc logs api 2>&1 | grep -m1 -o 'permission denied[^"]*'

# 5. Con el permiso, la baja responde 204 y el tramo ya no está.
sql 'GRANT DELETE ON "Tramos" TO tramos_app'
pedir -X DELETE "$API/api/tramos/$ID"
pedir "$API/api/tramos/$ID"

# 6. Lo que quedó en la base: el tramo que dio de alta la persona desde la consola sigue ahí.
sql 'SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo"'
sql 'SELECT grantee, string_agg(privilege_type, '"', '"' ORDER BY privilege_type) FROM information_schema.role_table_grants WHERE table_name = '"'Tramos'"' AND grantee = '"'tramos_app'"' GROUP BY grantee'
