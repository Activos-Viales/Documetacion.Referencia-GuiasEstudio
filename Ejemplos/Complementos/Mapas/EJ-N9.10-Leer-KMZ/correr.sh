#!/bin/bash
# EJ-N9.10 · Prueba exploratoria: leer el KMZ desde código y cargar su línea en un tramo de prueba.
# Dos contenedores: la base de prueba (PostGIS) y el SDK de .NET en su red. Sin puertos publicados.
# Uso: bash correr.sh   (sólo necesita Docker Engine y las dos imágenes fijadas abajo; el SDK baja los
# paquetes de NuGet). LANZAR (opcional): otro lanzador; recibe los argumentos de docker run sin
# «docker run» y agrega --rm; para la base lo llamamos en segundo plano.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
REPO=$(cd "$DIR/../../../.." && pwd)    # la raíz del repo: global.json y Directory.Packages.props
BASE_IMG=postgis/postgis:18-3.7         # etiquetas fijas, nunca latest
SDK_IMG=mcr.microsoft.com/dotnet/sdk:10.0.403
BASE=guias-ej-n9-10-pg

aleatoria() { head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n'; }
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD:-$(aleatoria)}
export IMPORTADOR_PASSWORD=${IMPORTADOR_PASSWORD:-$(aleatoria)}
export APP_PASSWORD=${APP_PASSWORD:-$(aleatoria)}

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · la base de prueba, en segundo plano"
ARGS=(--name "$BASE" -v "$DIR":/ej:ro -e POSTGRES_PASSWORD -e POSTGRES_DB=viales
      -e IMPORTADOR_PASSWORD -e APP_PASSWORD "$BASE_IMG" bash /ej/paso-base.sh)
if [ -n "${LANZAR:-}" ]; then "$LANZAR" "${ARGS[@]}" > "${LANZAR_LOG:-/dev/null}" 2>&1 &
else docker run -d --rm "${ARGS[@]}"; fi
for _ in $(seq 1 120); do docker exec "$BASE" test -f /tmp/lista 2>/dev/null && break; sleep 10; done
docker exec "$BASE" test -f /tmp/lista || { echo "la base no quedó lista"; docker logs "$BASE" 2>&1 | tail; exit 1; }
docker logs "$BASE" 2>&1 | grep -v '^$'

echo; echo "### 2 · el SDK, en la red de la base"
ARGS=(--name guias-ej-n9-10-sdk --network container:"$BASE" -v "$REPO":/repo
      --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1
      -e POSTGRES_PASSWORD -e IMPORTADOR_PASSWORD -e APP_PASSWORD
      "$SDK_IMG" bash /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ/paso-dotnet.sh)
if [ -n "${LANZAR:-}" ]; then "$LANZAR" "${ARGS[@]}"; else docker run --rm "${ARGS[@]}"; fi
RC=$?
echo "rc del contenedor del SDK: $RC"

echo; echo "### 3 · cierre: se para la base y no queda nada"
docker stop "$BASE" > /dev/null; sleep 2
echo "contenedores guias-ej-n9-10 que quedan: $(docker ps -aq --filter name=guias-ej-n9-10 | wc -l)"
docker image inspect "$BASE_IMG" "$SDK_IMG" --format '{{json .RepoDigests}}'
exit $RC
