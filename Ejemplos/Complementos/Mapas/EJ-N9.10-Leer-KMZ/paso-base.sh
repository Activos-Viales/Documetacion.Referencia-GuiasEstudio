#!/bin/bash
# EJ-N9.10 · Dentro del contenedor de PostGIS: arranca la base, carga src/base-de-prueba.sql y queda sirviendo
# hasta que lo paren (docker stop) o hasta VIDA segundos, lo que pase primero. Después apaga limpio.
set -u
docker-entrypoint.sh postgres > /tmp/postgres.log 2>&1 &
PID=$!
apagar() { kill -INT $PID 2>/dev/null; wait $PID; echo "== base apagada"; exit 0; }
trap apagar TERM INT
( sleep "${VIDA:-900}"; kill -TERM $$ ) &
for _ in $(seq 1 90); do pg_isready -q -h 127.0.0.1 -U postgres && break; sleep 1; done
pg_isready -h 127.0.0.1 -U postgres
psql -U postgres -d viales -Atc "select 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version()"
if psql -U postgres -d viales -f /ej/src/base-de-prueba.sql; then touch /tmp/lista; else echo "base-de-prueba.sql falló"; tail -n 5 /tmp/postgres.log; fi
wait $PID
