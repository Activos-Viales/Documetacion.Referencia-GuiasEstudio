#!/bin/bash
# probar.sh · las pruebas del sistema levantado en I3: la porción A (el tramo con su superficie, HC-1 a HC-4, que
# siguen como en I2) y la porción B (el bacheo sobre el tramo, HC-5 y HC-6).
# Uso (desde esta carpeta, con el sistema recién levantado, desde cero):
#   bash pruebas/probar.sh [puerto-api] [puerto-panel] [archivo-de-variables]
# El archivo de variables es el mismo que se pasó a Compose con --env-file (por defecto, ../../../viales.env).
# Primero la API y después la pantalla, en ese orden. Escribe en la base: da de alta RN99990040, cambia la superficie
# de RN99990030, da de alta un bacheo en el km 3,75 de RN99990020, y al bacheo del km 3,25 le corrige el área y lo
# marca reparado. Para repetirlo, se baja el sistema con «down -v» y se levanta otra vez.
# Cada comprobación imprime «bien» o «MAL»; al final, la cuenta. Sale con 1 si alguna dio MAL.
API=http://127.0.0.1:${1:-8080}
PANEL=http://127.0.0.1:${2:-8081}
VARIABLES=${3:-../../../viales.env}
BIEN=0; MAL=0
pedir() { echo; echo "\$ curl $*"; curl -sS -w '\nHTTP %{http_code}\n' "$@" | tee /tmp/respuesta.txt; }
codigo() { tail -n 1 /tmp/respuesta.txt | cut -d' ' -f2; }
mirar() { # mirar «qué se espera» <condición…>
  local que=$1; shift
  if "$@"; then BIEN=$((BIEN + 1)); echo "  bien: $que"; else MAL=$((MAL + 1)); echo "  MAL: $que"; fi
}
tiene() { grep -q -- "$1" /tmp/respuesta.txt; }
no_tiene() { ! grep -q -- "$1" /tmp/respuesta.txt; }
es() { [ "$(codigo)" = "$1" ]; }
# psql corre dentro del contenedor de la base, con la cuenta de la API: la base no se publica en el equipo.
# La consulta entra por la entrada estándar, así puede llevar comillas de los dos tipos.
db() { echo; echo "\$ psql -U tramos_app -d tramos -A -t -c '$1'";
       echo "$1" | docker compose --env-file "$VARIABLES" exec -T db sh -c \
         'PGPASSWORD="$TRAMOS_APP_CLAVE" psql -h 127.0.0.1 -U tramos_app -d tramos -X -A -t -v ON_ERROR_STOP=1' \
         | tee /tmp/respuesta.txt; }
TRAMO_20=8f1c2a3e-0000-4000-8000-000000000020   # RN99990020, del conjunto de ejemplo (sembrar.sql de EJ-N4.20)
TRAMO_30=8f1c2a3e-0000-4000-8000-000000000030   # RN99990030
BACHEO=0b1c2d3e-0000-4000-8000-000000000325     # el bacheo del km 3,25 de RN99990020, del conjunto de ejemplo
NINGUNO=00000000-0000-4000-8000-000000000001    # un Id que no existe
JSON='Content-Type: application/json'

# «up --wait» espera a que la base esté sana y a que la API y el panel corran, pero la API no tiene healthcheck:
# puede tardar unos segundos más en atender. Se la espera hasta 30 s.
echo "\$ curl $API/capas   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API contestó al intento $i"

echo; echo "=== 1. HC-1 · zonas y rutas"
db 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
mirar "las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)" \
  test "$(tr '\n' ' ' < /tmp/respuesta.txt)" = "RN9998 RN9999 "
pedir "$API/api/rutas"
mirar "la API no publica la consulta de rutas en este incremento (404)" es 404
pedir -X POST "$API/api/zonas" -H "$JSON" -d '{"id":3,"nombre":"Zona Oeste"}'
mirar "la API no publica el alta de una zona (404)" es 404
db 'select count(*) from "Zonas"'
mirar "siguen siendo 2 zonas" test "$(cat /tmp/respuesta.txt)" = 2

echo; echo "=== 2. HC-2 · el alta de un tramo con su superficie"
db 'select count(*) from "Tramos"'; ANTES=$(cat /tmp/respuesta.txt)
pedir -i -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
mirar "el alta de RN99990040 responde 201" es 201
UBICACION=$(grep -i '^location:' /tmp/respuesta.txt | tr -d '\r' | cut -d' ' -f2)
mirar "y trae la ubicación del tramo nuevo" test -n "$UBICACION"
pedir "$UBICACION"
mirar "el tramo nuevo se puede consultar" tiene '"codigo":"RN99990040"'
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
mirar "el mismo código otra vez: 422" es 422
mirar "y dice que el código ya existe" tiene 'Ya existe un tramo con el código RN99990040'
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}'
mirar "un código fuera de formato: 422" es 422
mirar "y dice cuál es el formato esperado" tiene 'formato esperado'
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}'
mirar "destino igual al origen: 422" es 422
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}'
mirar "sin superficie: 400" es 400
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}'
mirar "una superficie que no está en el catálogo: 400" es 400
pedir -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}'
mirar "una ruta que no existe: 422, como el código repetido" es 422
db 'select count(*) from "Tramos"'
mirar "los rechazos no guardaron nada: un tramo más que al principio ($ANTES + 1)" \
  test "$(cat /tmp/respuesta.txt)" = "$((ANTES + 1))"

echo; echo "=== 3. HC-3 · un tramo y los tramos de una ruta"
pedir "$API/api/tramos/$TRAMO_20"
mirar "RN99990020: 200" es 200
mirar "con id, código, superficie como palabra y sus dos progresivas, y nada más" \
  tiene "{\"id\":\"$TRAMO_20\",\"codigo\":\"RN99990020\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":0.000,\"progresivaDestinoKm\":12.500}"
pedir "$API/api/tramos/$NINGUNO"
mirar "un Id que no existe: 404" es 404
pedir "$API/api/tramos?ruta=RN9999"
mirar "los tramos de RN9999 traen RN99990020" tiene '"codigo":"RN99990020"'
mirar "y RN99990030" tiene '"codigo":"RN99990030"'
mirar "y ninguno de RN9998" no_tiene '"codigo":"RN9998'

echo; echo "=== 4. HC-4 · modificar un tramo"
pedir -X PUT "$API/api/tramos/$TRAMO_30" -H "$JSON" \
  -d '{"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}'
mirar "RN99990030 a pavimentada: 204" es 204
pedir "$API/api/tramos/$TRAMO_30"
mirar "la consulta muestra la superficie nueva" tiene '"superficie":"Pavimentada"'
pedir -X PUT "$API/api/tramos/$TRAMO_30" -H "$JSON" \
  -d '{"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}'
mirar "un destino menor que el origen: 422" es 422
pedir "$API/api/tramos/$TRAMO_30"
mirar "y el tramo quedó como estaba" \
  tiene '"superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000'

echo; echo "=== 5. HC-5 · el alta de un bacheo sobre un tramo"
db 'select count(*) from "Bacheos"'; ANTES=$(cat /tmp/respuesta.txt)
pedir -i -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.75,"areaM2":2.40}'
mirar "el alta de un bacheo en el km 3,75 de RN99990020 responde 201" es 201
UBICACION=$(grep -i '^location:' /tmp/respuesta.txt | tr -d '\r' | cut -d' ' -f2)
mirar "y trae la ubicación del bacheo nuevo" test -n "$UBICACION"
pedir "$UBICACION"
mirar "el bacheo nuevo queda colgado de RN99990020" tiene '"tramo":"RN99990020"'
mirar "y registrado como detectado" tiene '"estado":"Detectado"'
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}'
mirar "una progresiva fuera del tramo (km 13): 422" es 422
mirar "y dice entre qué progresivas tiene que estar" tiene 'El bacheo tiene que estar dentro del tramo: entre'
mirar "y nombra el dato: progresivaKm" tiene '"dato":"progresivaKm"'
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":0}'
mirar "un área de cero: 422, con el dato areaM2" tiene '"dato":"areaM2"'
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":-1}'
mirar "un área negativa: 422" es 422
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.234}'
mirar "un área con tres decimales (el diccionario dice 7,2): 422" es 422
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990099","progresivaKm":3.25,"areaM2":1.80}'
mirar "un tramo que no existe: 422" es 422
mirar "y dice cuál" tiene 'No existe el tramo RN99990099.'
pedir -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.25}'
mirar "sin área: 400, lo rechaza el contrato" es 400
db 'select count(*) from "Bacheos"'
mirar "los rechazos no guardaron nada: un bacheo más que al principio ($ANTES + 1)" \
  test "$(cat /tmp/respuesta.txt)" = "$((ANTES + 1))"

echo; echo "=== 6. HC-6 · modificar un bacheo"
pedir "$API/api/bacheos/$BACHEO"
mirar "el bacheo del conjunto de ejemplo: 1,80 m², detectado" tiene '"areaM2":1.80,"estado":"Detectado"'
pedir -X PUT "$API/api/bacheos/$BACHEO/area" -H "$JSON" -d '{"areaM2":2.10}'
mirar "corregir su área a 2,10 m²: 204" es 204
pedir "$API/api/bacheos/$BACHEO"
mirar "la consulta muestra el área nueva" tiene '"areaM2":2.10'
pedir -X POST "$API/api/bacheos/$BACHEO/reparacion"
mirar "marcarlo reparado: 204" es 204
pedir "$API/api/bacheos/$BACHEO"
mirar "su estado pasa a reparado" tiene '"estado":"Reparado"'
pedir -X POST "$API/api/bacheos/$BACHEO/reparacion"
mirar "marcarlo reparado otra vez: 422" es 422
mirar "y dice que ya está reparado" tiene '"detail":"El bacheo ya está reparado."'
mirar "y nombra el dato: estado" tiene '"dato":"estado"'
pedir -X PUT "$API/api/bacheos/$BACHEO/area" -H "$JSON" -d '{"areaM2":0}'
mirar "corregir el área a cero: 422" es 422
db "select \"AreaM2\", \"Estado\" from \"Bacheos\" where \"Id\" = '$BACHEO'"
mirar "en la base quedó 2,10 m² y el estado 2 (reparado, catálogo de estado)" test "$(cat /tmp/respuesta.txt)" = "2.10|2"
pedir -X POST "$API/api/bacheos/$NINGUNO/reparacion"
mirar "un bacheo que no existe: 404" es 404

echo; echo "=== 7. La cuenta de la API en la base"
db "select has_table_privilege('tramos_app', '\"Tramos\"', 'INSERT'), has_table_privilege('tramos_app', '\"Tramos\"', 'UPDATE'), has_table_privilege('tramos_app', '\"Tramos\"', 'DELETE')"
mirar "tramos_app da de alta y modifica tramos, y no borra" test "$(cat /tmp/respuesta.txt)" = "t|t|f"
db "select has_table_privilege('tramos_app', '\"Bacheos\"', 'INSERT'), has_table_privilege('tramos_app', '\"Bacheos\"', 'UPDATE'), has_table_privilege('tramos_app', '\"Bacheos\"', 'DELETE')"
mirar "y también bacheos: alta y modificación, sin borrar" test "$(cat /tmp/respuesta.txt)" = "t|t|f"

echo; echo "=== 8. La pantalla, que lee de la API"
echo; echo "\$ curl -s $PANEL/tramos"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos"
grep -o '[0-9]* tramos · página [0-9]* de [0-9]*' /tmp/respuesta.txt
mirar "la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas" tiene '24 tramos · página 1 de 3'
# La lista va ordenada por código: los 21 tramos de RN9998 llenan las páginas 1 y 2, y RN9999… queda en la 3.
echo; echo "\$ curl -s '$PANEL/tramos?page=3&size=10&orden=codigo'"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos?page=3&size=10&orden=codigo"
grep -o '[0-9]* tramos · página [0-9]* de [0-9]*' /tmp/respuesta.txt
grep -o 'RN9999[0-9]\{4\}' /tmp/respuesta.txt | sort -u
mirar "la página 3 muestra RN99990040" tiene 'RN99990040'
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'Superficie</div><div class="field__value">[^<]*' /tmp/respuesta.txt
mirar "el detalle de RN99990030 muestra la superficie que se cambió por la API" \
  tiene 'Superficie</div><div class="field__value">Pavimentada'
echo; echo "\$ curl -s $PANEL/zonas"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/zonas"
grep -o '[0-9]* zonas · <span class="badge">[^<]*' /tmp/respuesta.txt
mirar "las zonas del panel son datos de ejemplo del propio panel, no de la API" tiene 'datos de ejemplo'
echo; echo "\$ curl -s $PANEL/bacheos"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/bacheos"
grep -o '[0-9][0-9]* bacheos' /tmp/respuesta.txt | head -1
mirar "la lista del panel trae los dos bacheos, el del caso y el nuevo" tiene '2 bacheos'
mirar "y cada fila lleva al detalle del bacheo" tiene "href=\"bacheos/$BACHEO\""
echo; echo "\$ curl -s $PANEL/bacheos/$BACHEO"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/bacheos/$BACHEO"
grep -o 'data-area>[^<]*\|data-estado>[^<]*' /tmp/respuesta.txt
# El panel escribe «m²» como referencia de carácter (m&#xB2;): se mira el número y la unidad hasta la «m».
mirar "el detalle muestra el área que se corrigió por la API" tiene 'data-area>2,10 m'
mirar "y el estado reparado" tiene 'data-estado>Reparado'
echo; echo "\$ curl -s $PANEL/bacheos/nuevo"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/bacheos/nuevo"
mirar "el alta del bacheo tiene su formulario: tramo, progresiva y área" \
  bash -c "grep -q 'id=\"tramo\"' /tmp/respuesta.txt && grep -q 'id=\"progresiva\"' /tmp/respuesta.txt && grep -q 'id=\"area\"' /tmp/respuesta.txt"

echo; echo "=== 9. Sin la API, el panel no lee"
echo; echo "\$ docker compose stop api"
docker compose --env-file "$VARIABLES" stop api 2>&1
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'No se pudo leer el tramo[^<]*' /tmp/respuesta.txt
mirar "con la API detenida, el detalle dice que no pudo leer el tramo" tiene 'No se pudo leer el tramo'
echo; echo "\$ curl -s $PANEL/tramos"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos"
grep -o 'No se pudo leer la lista[^<]*' /tmp/respuesta.txt
mirar "y la lista, tampoco" tiene 'No se pudo leer la lista de tramos'
echo; echo "\$ docker compose start api"
docker compose --env-file "$VARIABLES" start api 2>&1
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API volvió a contestar al intento $i"
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -o /tmp/respuesta.txt -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'Superficie</div><div class="field__value">[^<]*' /tmp/respuesta.txt
mirar "con la API de vuelta, el panel lee otra vez" tiene 'Superficie</div><div class="field__value">Pavimentada'

echo; echo "comprobaciones: $BIEN bien, $MAL mal"
[ "$MAL" = 0 ]
