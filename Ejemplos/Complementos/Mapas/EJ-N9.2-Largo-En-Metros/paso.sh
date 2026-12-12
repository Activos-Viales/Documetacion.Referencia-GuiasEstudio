#!/bin/bash
# EJ-N9.2 · Lo que corre DENTRO del contenedor de PostGIS: arranca PostgreSQL con el arranque de la
# propia imagen, corre los cuatro archivos SQL y lo apaga. El contenedor termina solo.
set -u
echo "== contenedor $(hostname) · $(date -u +%FT%TZ)"
docker-entrypoint.sh postgres > /tmp/postgres.log 2>&1 &
PID=$!
for _ in $(seq 1 90); do pg_isready -q -h 127.0.0.1 -U postgres && break; sleep 1; done
pg_isready -h 127.0.0.1 -U postgres
psql -U postgres -d viales -Atc "select 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version() || ' · PROJ ' || postgis_proj_version()"

RC=0
correr() {  # correr <archivo> [opciones de psql]
  local f=$1; shift
  echo; echo "######## $f"
  psql -U postgres -d viales "$@" -f "/ej/$f"; local r=$?
  echo "rc de psql ($f): $r"
  return $r
}
correr src/capas.sql   -v ON_ERROR_STOP=1 || RC=1
correr src/medir.sql   -v ON_ERROR_STOP=1 || RC=1
correr src/fallas.sql                       # sin ON_ERROR_STOP: las fallas son a propósito
correr tests/comprobar.sql -v ON_ERROR_STOP=1 || RC=1
[ $RC -ne 0 ] && { echo "-- últimas líneas del registro de postgres:"; tail -n 5 /tmp/postgres.log; }

kill -INT $PID; wait $PID
echo "== fin (postgres apagado) · rc $RC"
exit $RC
