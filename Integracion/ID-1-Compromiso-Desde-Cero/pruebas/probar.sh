#!/bin/bash
# probar.sh · las pruebas del sistema levantado en I5: la porción A (el tramo con su superficie, HC-1 a HC-4), la
# porción B (el bacheo sobre el tramo, HC-5 y HC-6) y, desde I4, la porción C (los niveles y el autor, HC-7 y HC-8).
# Desde I5, la sección 1 consulta zonas y rutas por la API (HC-1), que antes sólo se miraban en la base.
# Desde I4 la API y el panel piden sesión: las secciones 1 a 9 son las de I3 y corren con la sesión de la cuenta de
# carga (nivel 2); la 10 prueba la porción C. Las cuentas de prueba las crea pruebas/cuentas-de-prueba.yaml.
# Uso (desde esta carpeta, con el sistema recién levantado, desde cero):
#   bash pruebas/probar.sh [puerto-api] [puerto-panel] [archivo-de-variables]
# El archivo de variables es el mismo que se pasó a Compose con --env-file (por defecto, ../../../viales.env).
# Primero la API y después la pantalla, en ese orden. Escribe en la base: da de alta RN99990040, cambia la superficie
# de RN99990030, da de alta un bacheo en el km 3,75 de RN99990020, y al bacheo del km 3,25 le corrige el área y lo
# marca reparado; en la sección 10, da de alta RN99990050 y un bacheo en el km 5,5 de RN99990020. Para repetirlo, se
# baja el sistema con «down -v» y se levanta otra vez.
# Cada comprobación imprime «bien» o «MAL»; al final, la cuenta. Sale con 1 si alguna dio MAL.
API=http://127.0.0.1:${1:-8080}
PANEL=http://127.0.0.1:${2:-8081}
VARIABLES=${3:-../../../viales.env}
BIEN=0; MAL=0
# Desde I4, cada pedido lleva la cookie de la sesión de carga (SESION), salvo que se diga otra con -b.
# Las respuestas, las cookies de las sesiones y la página de ingreso van en una carpeta temporal propia, que se
# borra al salir: dos corridas a la vez en el mismo equipo no se pisan los archivos.
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
SESION=$T/sesion-carga.txt
pedir() { echo; echo "\$ curl $*"; curl -sS -b "$SESION" -w '\nHTTP %{http_code}\n' "$@" | tee "$T/respuesta.txt"; }
pedir_como() { local jarra=$1; shift; echo; echo "\$ curl -b <$(basename "$jarra")> $*";
               curl -sS -b "$jarra" -w '\nHTTP %{http_code}\n' "$@" | tee "$T/respuesta.txt"; }
codigo() { tail -n 1 "$T/respuesta.txt" | cut -d' ' -f2; }
mirar() { # mirar «qué se espera» <condición…>
  local que=$1; shift
  if "$@"; then BIEN=$((BIEN + 1)); echo "  bien: $que"; else MAL=$((MAL + 1)); echo "  MAL: $que"; fi
}
tiene() { grep -q -- "$1" "$T/respuesta.txt"; }
no_tiene() { ! grep -q -- "$1" "$T/respuesta.txt"; }
es() { [ "$(codigo)" = "$1" ]; }
# psql corre dentro del contenedor de la base, con la cuenta de la API: la base no se publica en el equipo.
# La consulta entra por la entrada estándar, así puede llevar comillas de los dos tipos.
db() { echo; echo "\$ psql -U tramos_app -d tramos -A -t -c '$1'";
       echo "$1" | docker compose --env-file "$VARIABLES" exec -T db sh -c \
         'PGPASSWORD="$TRAMOS_APP_CLAVE" psql -h 127.0.0.1 -U tramos_app -d tramos -X -A -t -v ON_ERROR_STOP=1' \
         | tee "$T/respuesta.txt"; }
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

echo; echo "=== 0. I4 · el ingreso con las cuentas de prueba (nivel 1, consulta; nivel 2, carga)"
CLAVE=$(grep '^CUENTAS_DE_PRUEBA_CLAVE=' "$VARIABLES" | cut -d= -f2-)   # no se imprime
for cuenta in carga consulta; do
  echo; echo "\$ curl -c <sesion-$cuenta.txt> -X POST $API/api/cuentas/ingreso -d '{\"usuario\":\"$cuenta\",\"clave\":\"…\"}'"
  curl -sS -c "$T/sesion-$cuenta.txt" -o /dev/null -w 'HTTP %{http_code}\n' -X POST "$API/api/cuentas/ingreso" \
    -H 'Content-Type: application/json' -d "{\"usuario\":\"$cuenta\",\"clave\":\"$CLAVE\"}" | tee "$T/respuesta.txt"
  mirar "la cuenta $cuenta ingresa (204) y recibe la cookie de la sesión" \
    bash -c "grep -q 'HTTP 204' '$T/respuesta.txt' && grep -q '.Tramos.Sesion' '$T/sesion-$cuenta.txt'"
done

echo; echo "=== 1. HC-1 · zonas y rutas"
db 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
mirar "las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)" \
  test "$(tr '\n' ' ' < "$T/respuesta.txt")" = "RN9998 RN9999 "
# Desde I5, la API publica la consulta de zonas y rutas, con sesión (antes daba 404).
pedir_como "$T/sesion-consulta.txt" "$API/api/zonas/1/rutas"
mirar "por la API, con la sesión de consulta, las rutas de la zona 1 son RN9998 y RN9999 (200)" \
  bash -c "grep -q 'HTTP 200' '$T/respuesta.txt' && grep -q '\"codigo\":\"RN9998\"' '$T/respuesta.txt' && grep -q '\"codigo\":\"RN9999\"' '$T/respuesta.txt'"
mirar "y RH0001 no está" no_tiene 'RH0001'
pedir_como "$T/sesion-consulta.txt" "$API/api/zonas"
mirar "las zonas, con su número y su nombre (200)" \
  grep -qF '[{"numero":1,"nombre":"Zona Norte"},{"numero":2,"nombre":"Zona Sur"}]' "$T/respuesta.txt"
pedir_como /dev/null "$API/api/zonas"
mirar "sin sesión, la consulta de zonas pide identificarse (401)" es 401
pedir -X POST "$API/api/zonas" -H "$JSON" -d '{"numero":3,"nombre":"Zona Oeste"}'
mirar "el alta de una zona no existe: 405, también para la cuenta de carga" es 405
pedir -X DELETE "$API/api/rutas/RH0001"
mirar "la baja de una ruta no existe: 405" es 405
db 'select count(*) from "Zonas"'
mirar "siguen siendo 2 zonas" test "$(cat "$T/respuesta.txt")" = 2

echo; echo "=== 2. HC-2 · el alta de un tramo con su superficie"
db 'select count(*) from "Tramos"'; ANTES=$(cat "$T/respuesta.txt")
pedir -i -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
mirar "el alta de RN99990040 responde 201" es 201
UBICACION=$(grep -i '^location:' "$T/respuesta.txt" | tr -d '\r' | cut -d' ' -f2)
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
  test "$(cat "$T/respuesta.txt")" = "$((ANTES + 1))"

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
db 'select count(*) from "Bacheos"'; ANTES=$(cat "$T/respuesta.txt")
pedir -i -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":3.75,"areaM2":2.40}'
mirar "el alta de un bacheo en el km 3,75 de RN99990020 responde 201" es 201
UBICACION=$(grep -i '^location:' "$T/respuesta.txt" | tr -d '\r' | cut -d' ' -f2)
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
  test "$(cat "$T/respuesta.txt")" = "$((ANTES + 1))"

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
mirar "en la base quedó 2,10 m² y el estado 2 (reparado, catálogo de estado)" test "$(cat "$T/respuesta.txt")" = "2.10|2"
pedir -X POST "$API/api/bacheos/$NINGUNO/reparacion"
mirar "un bacheo que no existe: 404" es 404

echo; echo "=== 7. La cuenta de la API en la base"
db "select has_table_privilege('tramos_app', '\"Tramos\"', 'INSERT'), has_table_privilege('tramos_app', '\"Tramos\"', 'UPDATE'), has_table_privilege('tramos_app', '\"Tramos\"', 'DELETE')"
mirar "tramos_app da de alta y modifica tramos, y no borra" test "$(cat "$T/respuesta.txt")" = "t|t|f"
db "select has_table_privilege('tramos_app', '\"Bacheos\"', 'INSERT'), has_table_privilege('tramos_app', '\"Bacheos\"', 'UPDATE'), has_table_privilege('tramos_app', '\"Bacheos\"', 'DELETE')"
mirar "y también bacheos: alta y modificación, sin borrar" test "$(cat "$T/respuesta.txt")" = "t|t|f"

echo; echo "=== 8. La pantalla, que lee de la API"
echo; echo "\$ curl -s $PANEL/tramos"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos"
grep -o '[0-9]* tramos · página [0-9]* de [0-9]*' "$T/respuesta.txt"
mirar "la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas" tiene '24 tramos · página 1 de 3'
# La lista va ordenada por código: los 21 tramos de RN9998 llenan las páginas 1 y 2, y RN9999… queda en la 3.
echo; echo "\$ curl -s '$PANEL/tramos?page=3&size=10&orden=codigo'"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos?page=3&size=10&orden=codigo"
grep -o '[0-9]* tramos · página [0-9]* de [0-9]*' "$T/respuesta.txt"
grep -o 'RN9999[0-9]\{4\}' "$T/respuesta.txt" | sort -u
mirar "la página 3 muestra RN99990040" tiene 'RN99990040'
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'Superficie</div><div class="field__value">[^<]*' "$T/respuesta.txt"
mirar "el detalle de RN99990030 muestra la superficie que se cambió por la API" \
  tiene 'Superficie</div><div class="field__value">Pavimentada'
echo; echo "\$ curl -s $PANEL/zonas"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/zonas"
grep -o '[0-9]* zonas · <span class="badge">[^<]*' "$T/respuesta.txt"
mirar "las zonas del panel son datos de ejemplo del propio panel, no de la API" tiene 'datos de ejemplo'
echo; echo "\$ curl -s $PANEL/bacheos"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/bacheos"
grep -o '[0-9][0-9]* bacheos' "$T/respuesta.txt" | head -1
mirar "la lista del panel trae los dos bacheos, el del caso y el nuevo" tiene '2 bacheos'
mirar "y cada fila lleva al detalle del bacheo" tiene "href=\"bacheos/$BACHEO\""
echo; echo "\$ curl -s $PANEL/bacheos/$BACHEO"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/bacheos/$BACHEO"
grep -o 'data-area>[^<]*\|data-estado>[^<]*' "$T/respuesta.txt"
# El panel escribe «m²» como referencia de carácter (m&#xB2;): se mira el número y la unidad hasta la «m».
mirar "el detalle muestra el área que se corrigió por la API" tiene 'data-area>2,10 m'
mirar "y el estado reparado" tiene 'data-estado>Reparado'
echo; echo "\$ curl -s $PANEL/bacheos/nuevo"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/bacheos/nuevo"
mirar "el alta del bacheo tiene su formulario: tramo, progresiva y área" \
  bash -c "grep -q 'id=\"tramo\"' '$T/respuesta.txt' && grep -q 'id=\"progresiva\"' '$T/respuesta.txt' && grep -q 'id=\"area\"' '$T/respuesta.txt'"

echo; echo "=== 9. Sin la API, el panel no lee"
echo; echo "\$ docker compose stop api"
docker compose --env-file "$VARIABLES" stop api 2>&1
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'No se pudo leer el tramo[^<]*' "$T/respuesta.txt"
mirar "con la API detenida, el detalle dice que no pudo leer el tramo" tiene 'No se pudo leer el tramo'
echo; echo "\$ curl -s $PANEL/tramos"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos"
grep -o 'No se pudo leer la lista[^<]*' "$T/respuesta.txt"
mirar "y la lista, tampoco" tiene 'No se pudo leer la lista de tramos'
echo; echo "\$ docker compose start api"
docker compose --env-file "$VARIABLES" start api 2>&1
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API volvió a contestar al intento $i"
echo; echo "\$ curl -s $PANEL/tramos/$TRAMO_30"
curl -sS -b "$SESION" -o "$T/respuesta.txt" -w 'HTTP %{http_code}\n' "$PANEL/tramos/$TRAMO_30"
grep -o 'Superficie</div><div class="field__value">[^<]*' "$T/respuesta.txt"
mirar "con la API de vuelta, el panel lee otra vez" tiene 'Superficie</div><div class="field__value">Pavimentada'
pedir "$API/api/tramos/$TRAMO_30"
mirar "la API reiniciada acepta la cookie de antes: las claves quedaron en el volumen" es 200

echo; echo "=== 10. I4 · la porción C: los niveles en el servidor y el autor de la sesión (HC-7 y HC-8)"
pedir_como /dev/null "$API/api/tramos/$TRAMO_20"
mirar "sin sesión, consultar un tramo pide identificarse (401)" es 401
pedir_como /dev/null -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}'
mirar "sin sesión, dar de alta un tramo pide identificarse (401)" es 401
pedir_como "$T/sesion-consulta.txt" "$API/api/tramos/$TRAMO_20"
mirar "el nivel 1 consulta un tramo (200)" es 200
pedir_como "$T/sesion-consulta.txt" "$API/api/bacheos/$BACHEO"
mirar "y un bacheo (200)" es 200
db 'select count(*) from "Tramos"'; T_ANTES=$(cat "$T/respuesta.txt")
db 'select count(*) from "Bacheos"'; B_ANTES=$(cat "$T/respuesta.txt")
pedir_como "$T/sesion-consulta.txt" -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40,"autor":"carga"}'
mirar "el nivel 1 no da de alta un tramo, aunque el cuerpo diga que el autor es otro (403)" es 403
pedir_como "$T/sesion-consulta.txt" -X PUT "$API/api/tramos/$TRAMO_30" -H "$JSON" \
  -d '{"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}'
mirar "el nivel 1 no modifica un tramo (403)" es 403
pedir_como "$T/sesion-consulta.txt" -X POST "$API/api/bacheos" -H "$JSON" -d '{"tramo":"RN99990020","progresivaKm":5.5,"areaM2":0.75}'
mirar "el nivel 1 no da de alta un bacheo (403)" es 403
pedir_como "$T/sesion-consulta.txt" -X PUT "$API/api/bacheos/$BACHEO/area" -H "$JSON" -d '{"areaM2":9}'
mirar "el nivel 1 no modifica un bacheo (403)" es 403
db 'select count(*) from "Tramos"'
mirar "los 403 no escribieron tramos" test "$(cat "$T/respuesta.txt")" = "$T_ANTES"
db 'select count(*) from "Bacheos"'
mirar "ni bacheos" test "$(cat "$T/respuesta.txt")" = "$B_ANTES"

pedir -i -X POST "$API/api/tramos" -H "$JSON" \
  -d '{"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40,"autor":"otra.persona","autorDelAlta":"otra.persona"}'
mirar "el nivel 2 da de alta RN99990050 con un autor falso en el cuerpo (201)" es 201
T50=$(grep -i '^location:' "$T/respuesta.txt" | tr -d '\r' | sed 's|.*/||')
pedir "$API/api/tramos/$T50/trazabilidad"
mirar "con sesión, la trazabilidad del tramo dice que lo dio de alta «carga», no «otra.persona»" tiene '"autorDelAlta":"carga"'
db "select \"AutorDelAlta\" || '|' || \"AutorDeLaModificacion\" from \"Tramos\" where \"Codigo\" = 'RN99990050'"
mirar "y en la base, el autor del alta y de la modificación es carga" test "$(cat "$T/respuesta.txt")" = "carga|carga"
pedir -i -X POST "$API/api/bacheos" -H "$JSON" \
  -d '{"tramo":"RN99990020","progresivaKm":5.5,"areaM2":0.75,"autor":"otra.persona"}'
mirar "el nivel 2 da de alta un bacheo con un autor falso en el cuerpo (201)" es 201
B55=$(grep -i '^location:' "$T/respuesta.txt" | tr -d '\r' | sed 's|.*/||')
pedir "$API/api/bacheos/$B55/trazabilidad"
mirar "la trazabilidad del bacheo nuevo dice «carga»" tiene '"autorDelAlta":"carga"'
db "select \"AutorDelAlta\" || '|' || \"AutorDeLaModificacion\" from \"Bacheos\" where \"Id\" = '$BACHEO'"
mirar "el bacheo del km 3,25, sembrado por la dueña y modificado en la sección 6 por carga, guarda los dos" \
  test "$(cat "$T/respuesta.txt")" = "tramos_duenio|carga"
pedir_como /dev/null "$API/api/bacheos/$BACHEO/trazabilidad"
mirar "sin sesión, la trazabilidad no se lee (401): el autor es un dato personal" es 401

db "select pg_has_role('tramos_app', 'tramos_aplicacion', 'MEMBER'), (select count(*) from pg_trigger where tgname in ('TR_Tramos_Trazabilidad', 'TR_Bacheos_Trazabilidad'))"
mirar "tramos_app está en el rol de la aplicación, y el tramo y el bacheo tienen su disparador" test "$(cat "$T/respuesta.txt")" = "t|2"

echo; echo "--- el panel: el ingreso y la cookie compartida"
echo; echo "\$ curl -s -o /dev/null -w '%{http_code} %{redirect_url}' $PANEL/tramos   (sin cookie)"
curl -sS -o /dev/null -w 'HTTP %{http_code} %{redirect_url}\n' "$PANEL/tramos" | tee "$T/respuesta.txt"
mirar "sin sesión, el panel manda a ingresar (302 a /ingreso)" bash -c "grep -q 'HTTP 302' '$T/respuesta.txt' && grep -q '/ingreso' '$T/respuesta.txt'"
rm -f "$T/sesion-panel.txt"
echo; echo "\$ curl -c <sesion-panel> $PANEL/ingreso"
curl -sS -c "$T/sesion-panel.txt" -o "$T/ingreso.html" -w 'HTTP %{http_code}\n' "$PANEL/ingreso" | tee "$T/respuesta.txt"
mirar "la página de ingreso es pública (200)" es 200
TOKEN=$(grep -o 'name="__RequestVerificationToken"[^>]*value="[^"]*"' "$T/ingreso.html" | sed 's/.*value="//; s/"$//')
echo; echo "\$ curl -b <sesion-panel> -c <sesion-panel> -X POST $PANEL/cuenta/ingreso -d usuario=consulta -d clave=… -d returnUrl=/tramos"
curl -sS -b "$T/sesion-panel.txt" -c "$T/sesion-panel.txt" -o /dev/null -w 'HTTP %{http_code} %{redirect_url}\n' \
  -X POST "$PANEL/cuenta/ingreso" --data-urlencode "usuario=consulta" --data-urlencode "clave=$CLAVE" \
  --data-urlencode "returnUrl=/tramos" --data-urlencode "__RequestVerificationToken=$TOKEN" | tee "$T/respuesta.txt"
mirar "el panel pasa el ingreso a la API y vuelve a /tramos con la cookie (302)" \
  bash -c "grep -q 'HTTP 302' '$T/respuesta.txt' && grep -q '/tramos' '$T/respuesta.txt' && grep -q '.Tramos.Sesion' '$T/sesion-panel.txt'"
pedir_como "$T/sesion-panel.txt" "$PANEL/tramos"
mirar "con esa cookie, el panel abre la lista de tramos, que leyó de la API" tiene 'tramos · página 1 de'
pedir_como "$T/sesion-panel.txt" "$API/api/tramos/$TRAMO_20/trazabilidad"
mirar "la misma cookie, emitida a través del panel, vale en la API (un solo anillo de claves)" es 200

echo; echo "\$ docker compose exec api ls /claves; docker compose exec panel ls /claves"
docker compose --env-file "$VARIABLES" exec -T api ls /claves | tee "$T/claves-api.txt"
docker compose --env-file "$VARIABLES" exec -T panel ls /claves | tee "$T/claves-panel.txt"
mirar "la API y el panel ven el mismo anillo de claves, en el volumen compartido" \
  bash -c "grep -q '^key-' '$T/claves-api.txt' && diff -q '$T/claves-api.txt' '$T/claves-panel.txt'"

echo; echo "comprobaciones: $BIEN bien, $MAL mal"
[ "$MAL" = 0 ]
