#!/bin/bash
# EJ-N6.6 · PostGIS en un contenedor con volumen nombrado, que sobrevive a borrar y recrear el contenedor.
# Uso: bash correr.sh   (desde cualquier carpeta; sólo necesita Docker Engine y la imagen fijada abajo)
#
# Cada contenedor se lanza con «docker run --rm»: al terminar, Docker lo borra. Por eso «borrar el
# contenedor» es, acá, que el contenedor A termine. El volumen nombrado no se borra con él.
# LANZAR (opcional): otro lanzador para cada contenedor. Recibe la etapa y los argumentos de docker run
# sin «docker run», y tiene que agregar --rm.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
IMAGEN=postgis/postgis:18-3.7          # etiqueta fija, nunca latest
VOL=guias-ej-n6-6                       # el volumen nombrado del ejemplo

lanzar() {
  local etapa=$1; shift
  echo; echo "### $etapa"
  if [ -n "${LANZAR:-}" ]; then "$LANZAR" "$etapa" "$@"; else docker run --rm "$@"; fi
  echo "rc del contenedor: $?"
}

# La contraseña no se escribe en ningún archivo ni en la línea de órdenes: se genera para esta corrida
# y docker run la toma del entorno con «-e POSTGRES_PASSWORD» (sin valor).
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD:-$(head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n')}

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'
docker compose version

echo; echo "### 1 · crear el volumen nombrado"
docker volume create "$VOL"

lanzar "2 · contenedor A: crea la base en el volumen y guarda un tramo" \
  --name guias-ej-n6-6-a --network none \
  -v "$VOL":/var/lib/postgresql -v "$DIR":/ej:ro \
  -e POSTGRES_PASSWORD -e POSTGRES_DB=viales \
  "$IMAGEN" bash /ej/paso.sh crear

echo; echo "### 3 · el contenedor A ya no existe; el volumen sí"
echo "contenedores guias-ej-n6-6-*: $(docker ps -aq --filter name=guias-ej-n6-6 | wc -l)"
docker volume ls --filter name="$VOL"

lanzar "4 · contenedor B, nuevo, con el mismo volumen (sin contraseña ni base: ya existen)" \
  --name guias-ej-n6-6-b --network none \
  -v "$VOL":/var/lib/postgresql -v "$DIR":/ej:ro \
  "$IMAGEN" bash /ej/paso.sh leer

lanzar "5 · contraste: contenedor C, sin volumen nombrado, guarda el mismo tramo" \
  --name guias-ej-n6-6-c --network none \
  -v "$DIR":/ej:ro \
  -e POSTGRES_PASSWORD -e POSTGRES_DB=viales \
  "$IMAGEN" bash /ej/paso.sh crear

lanzar "6 · contraste: contenedor D, sin volumen nombrado, busca el tramo (falla provocada)" \
  --name guias-ej-n6-6-d --network none \
  -v "$DIR":/ej:ro \
  -e POSTGRES_PASSWORD -e POSTGRES_DB=viales \
  "$IMAGEN" bash /ej/paso.sh leer

echo; echo "### 7 · la imagen usada"
docker image inspect "$IMAGEN" --format 'RepoDigests: {{json .RepoDigests}}
Id: {{.Id}}
Creada: {{.Created}}
Volúmenes que declara: {{json .Config.Volumes}}'
docker image inspect "$IMAGEN" --format '{{range .Config.Env}}{{println .}}{{end}}' \
  | grep -E '^(PG_MAJOR|PG_VERSION|PGDATA|POSTGIS_MAJOR|POSTGIS_VERSION)='

echo; echo "### 8 · limpieza: borrar el volumen"
docker volume rm "$VOL"
