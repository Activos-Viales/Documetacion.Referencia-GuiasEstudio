#!/bin/bash
# EJ-N9.9 · Agrupar observaciones por radio y avisar por cercanía, en un solo contenedor de PostGIS, sin red.
# Uso: bash correr.sh   (desde cualquier carpeta; sólo necesita Docker Engine y la imagen fijada abajo)
# LANZAR (opcional): otro lanzador del contenedor. Recibe los argumentos de docker run sin «docker run»
# y tiene que agregar --rm.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest

# Contraseña sólo para esta corrida: docker run la toma del entorno con «-e POSTGRES_PASSWORD», sin valor.
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD:-$(head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n')}

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · un contenedor: crea las capas, agrupa, avisa, provoca las fallas y comprueba"
ARGS=(--name guias-ej-n9-9 --network none -v "$DIR":/ej:ro
      -e POSTGRES_PASSWORD -e POSTGRES_DB=viales "$IMAGEN" bash /ej/paso.sh)
if [ -n "${LANZAR:-}" ]; then "$LANZAR" "${ARGS[@]}"; else docker run --rm "${ARGS[@]}"; fi
RC=$?
echo "rc del contenedor: $RC"

echo; echo "### 2 · la imagen usada"
docker image inspect "$IMAGEN" --format 'RepoDigests: {{json .RepoDigests}}'
echo "contenedores guias-ej-n9-9 que quedan: $(docker ps -aq --filter name=guias-ej-n9-9 | wc -l)"
exit $RC
