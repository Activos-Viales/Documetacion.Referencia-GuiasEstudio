#!/bin/bash
# EJ-N6.12 · Respaldo y restauración sobre el servicio «db» y el volumen del sistema de ID-1 (EJ-N6.11).
# Uso, desde la raíz del repositorio, con el sistema levantado y el tramo RN99990040 dado de alta (pruebas/probar.sh):
#   bash Ejemplos/Complementos/Entorno/EJ-N6.12/restaurar.sh <archivo-de-variables> <carpeta-del-respaldo>
# <archivo-de-variables>: la copia de .env.example de ID-1, fuera del repositorio. No se imprime.
# <carpeta-del-respaldo>: fuera del repositorio; ahí quedan el volcado y los permisos de antes.
# Lo que este ejemplo suma a EJ-N2.12 es Compose: el volcado sale del servicio, el volumen se pierde con
# «down -v», y la base nueva ya trae las cuentas, porque las crean los guiones de inicio del servicio.
set -u
ENVF=$(readlink -f "${1:?falta el archivo de variables}")
RESP=$(readlink -f "${2:?falta la carpeta del respaldo}")
cd "$(dirname "$0")/../../../../Integracion/ID-1-Compromiso-Desde-Cero" || exit 1
PUERTO=$(grep -E '^API_PUERTO=' "$ENVF" | cut -d= -f2); API=http://127.0.0.1:${PUERTO:-8080}
mkdir -p "$RESP"

paso() { printf '\n### %s\n' "$*"; }
orden() { local o=$1; printf '$ %s\n' "${o//dc /docker compose --env-file \"\$ENVF\" }"; bash -c "$1" 2>&1; local rc=$?; echo "[rc=$rc]"; return $rc; }
dc() { docker compose --env-file "$ENVF" "$@"; }      # el archivo de variables va en cada orden de Compose
export -f dc; export ENVF RESP API
# La API no tiene healthcheck: después de «up» o «start» puede tardar unos segundos en atender (hasta 30 s).
esperar_api() { for _ in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && return 0; sleep 1; done; echo "la API no contestó en 30 s"; }
consulta() { printf '$ curl -s "%s"\n' "$API/api/tramos?ruta=RN9999"; curl -sS -w '\nHTTP %{http_code}\n' "$API/api/tramos?ruta=RN9999"; }

paso "0. Antes: el tramo dado de alta por la API está en la base"
consulta

paso "1. El respaldo: pg_dump dentro del servicio db, el archivo afuera, en la carpeta del respaldo"
orden 'dc exec -T db pg_dump -U postgres -Fc tramos > "$RESP/tramos.dump"; ls -l "$RESP/tramos.dump" | awk "{print \$5, \"bytes\"}"'
orden 'dc exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-antes.txt"; wc -l < "$RESP/permisos-antes.txt"'

paso "2. ¿Sirve? Se prueba antes de necesitarlo: se restaura en una base de prueba del mismo servicio"
orden 'dc exec -T db createdb -U postgres -O tramos_duenio tramos_prueba'
orden 'dc exec -T db pg_restore -U postgres --exit-on-error -d tramos_prueba < "$RESP/tramos.dump"'
orden 'dc exec -T db psql -X -U postgres -d tramos_prueba -c "SELECT \"Codigo\", \"RutaCodigo\" FROM \"Tramos\" ORDER BY \"Codigo\""'
orden 'dc exec -T db dropdb -U postgres tramos_prueba'

paso "3. Se pierde el volumen: down -v borra los contenedores, la red y el volumen del proyecto"
orden 'dc down -v'
orden 'docker volume ls --filter name=guias-id1 --format "{{.Name}}"; echo "volúmenes guias-id1*: $(docker volume ls -q --filter name=guias-id1 | wc -l)"'

paso "4. El sistema otra vez desde cero: base nueva, con cuentas, esquema, zonas y rutas; sin el tramo de ayer"
orden 'dc up -d --wait'
esperar_api
consulta

paso "5. Falla provocada: restaurar encima de la base que crearon los guiones de inicio"
orden 'dc exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump" 2>&1 | head -n 3; exit ${PIPESTATUS[0]}'

paso "6. La restauración: la API se detiene, la base se recrea vacía con su dueña y se restaura el volcado"
orden 'dc stop api'
orden 'dc exec -T db dropdb -U postgres tramos'
orden 'dc exec -T db createdb -U postgres -O tramos_duenio tramos'
orden 'dc exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump"'
orden 'dc start api'

paso "7. Dueños y permisos: los de antes. Las cuentas no vienen en el volcado; las creó el servicio al iniciar"
orden 'dc exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-despues.txt"; diff "$RESP/permisos-antes.txt" "$RESP/permisos-despues.txt" && echo "dueños y permisos: iguales"'
orden 'dc exec -T db psql -X -U postgres -d tramos -c "\du tramos_*"'

paso "8. La API, con su cuenta, sobre la base restaurada: el tramo de ayer está, y el alta sigue permitida"
esperar_api
consulta
printf '$ curl -s -X POST %s/api/tramos (RN99990050)\n' "$API"
curl -sS -o /dev/null -w 'HTTP %{http_code}\n' -X POST "$API/api/tramos" -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}'
consulta
