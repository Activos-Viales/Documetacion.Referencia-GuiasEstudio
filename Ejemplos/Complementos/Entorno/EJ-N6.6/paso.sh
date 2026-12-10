#!/bin/bash
# EJ-N6.6 · Lo que corre DENTRO del contenedor de PostGIS.
# Arranca PostgreSQL con el arranque de la propia imagen (docker-entrypoint.sh), espera a que acepte
# conexiones, corre el SQL del paso y lo apaga limpio. Así cada contenedor hace su parte y termina solo.
# Uso (dentro del contenedor): bash /ej/paso.sh <crear|leer>
set -u
PASO=${1:?falta el paso: crear o leer}

echo "== paso $PASO · contenedor $(hostname) · $(date -u +%FT%TZ)"
echo "PGDATA=$PGDATA"
if [ -s "$PGDATA/PG_VERSION" ]; then
  echo "datos previos en PGDATA: sí (PG_VERSION $(cat "$PGDATA/PG_VERSION"))"
else
  echo "datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)"
fi

# El arranque de la imagen, en segundo plano; su registro queda en /tmp y se muestra al final si algo falla.
docker-entrypoint.sh postgres > /tmp/postgres.log 2>&1 &
PID=$!

# Por TCP sólo responde el servidor definitivo (el de la primera inicialización escucha sólo por socket).
# Hasta 10 minutos: con el disco ocupado, la primera inicialización puede pasar de minuto y medio.
for _ in $(seq 1 600); do pg_isready -q -h 127.0.0.1 -U postgres && break; sleep 1; done
pg_isready -h 127.0.0.1 -U postgres
echo "usuario del proceso postgres: $(stat -c '%U (uid %u)' /proc/$PID)"

psql -v ON_ERROR_STOP=1 -U postgres -d viales -f "/ej/$PASO.sql"
RC=$?
echo "rc de psql: $RC"
[ $RC -ne 0 ] && { echo "-- últimas líneas del registro de postgres:"; tail -n 5 /tmp/postgres.log; }

kill -INT $PID
wait $PID
echo "== fin del paso $PASO (postgres apagado)"
