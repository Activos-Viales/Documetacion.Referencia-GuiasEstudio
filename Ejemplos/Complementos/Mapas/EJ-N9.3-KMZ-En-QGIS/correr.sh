#!/bin/bash
# EJ-N9.3 · El KMZ en QGIS: QGIS sin pantalla abre el KMZ, arma el proyecto con la capa de PostGIS,
# pega la línea como técnico y exporta el mapa a PNG. Dos contenedores, sin salida a internet.
# Uso: bash correr.sh   (sólo necesita Docker Engine y las dos imágenes fijadas abajo)
# LANZAR (opcional): otro lanzador. Recibe los argumentos de docker run sin «docker run» y agrega --rm;
# para la base lo llamamos en segundo plano.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
QGIS_IMG=qgis/qgis:3.44.16-noble
BASE=guias-ej-n9-3-pg

# Contraseñas sólo para esta corrida, generadas al azar; docker run las toma del entorno, sin valor.
aleatoria() { head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n'; }
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD:-$(aleatoria)}
export TECNICO_PASSWORD=${TECNICO_PASSWORD:-$(aleatoria)}

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · la base, sin red, en segundo plano"
ARGS=(--name "$BASE" --network none -v "$DIR":/ej:ro
      -e POSTGRES_PASSWORD -e POSTGRES_DB=viales -e TECNICO_PASSWORD "$BASE_IMG" bash /ej/paso-base.sh)
if [ -n "${LANZAR:-}" ]; then "$LANZAR" "${ARGS[@]}" > "${LANZAR_LOG:-/dev/null}" 2>&1 &
else docker run -d --rm "${ARGS[@]}"; fi
for _ in $(seq 1 120); do docker exec "$BASE" test -f /tmp/lista 2>/dev/null && break; sleep 10; done
docker exec "$BASE" test -f /tmp/lista || { echo "la base no quedó lista"; docker logs "$BASE" 2>&1 | tail; exit 1; }
docker logs "$BASE" 2>&1 | grep -v '^$'

echo; echo "### 2 · QGIS, en la red de la base (sólo ve su 127.0.0.1), con la cuenta del técnico"
export PGPASSWORD=$TECNICO_PASSWORD
ARGS=(--name guias-ej-n9-3-qgis --network container:"$BASE" -v "$DIR":/ej
      --ulimit core=0 --user "$(id -u):$(id -g)" -e HOME=/tmp -e QT_QPA_PLATFORM=offscreen -e PYTHONDONTWRITEBYTECODE=1
      -e PGHOST=127.0.0.1 -e PGPORT=5432 -e PGDATABASE=viales -e PGUSER=tecnico -e PGPASSWORD
      "$QGIS_IMG" bash /ej/paso-qgis.sh)
if [ -n "${LANZAR:-}" ]; then "$LANZAR" "${ARGS[@]}"; else docker run --rm "${ARGS[@]}"; fi
RC=$?
echo "rc del contenedor de QGIS: $RC"

echo; echo "### 3 · la consulta: capa, autor y fecha"
docker exec "$BASE" psql -U postgres -d viales -f /ej/tests/comprobar.sql || RC=1

echo; echo "### 4 · el proyecto no guarda credenciales"
grep -o "datasource>[^<]*tramo[^<]*<" "$DIR/src/red.qgs"
grep -ciE "password|user=" "$DIR/src/red.qgs"

echo; echo "### 5 · cierre: se para la base y no queda nada"
docker stop "$BASE" > /dev/null; sleep 2
echo "contenedores guias-ej-n9-3 que quedan: $(docker ps -aq --filter name=guias-ej-n9-3 | wc -l)"
docker image inspect "$BASE_IMG" "$QGIS_IMG" --format '{{json .RepoDigests}}'
exit $RC
