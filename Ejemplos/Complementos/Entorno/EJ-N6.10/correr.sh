#!/usr/bin/env bash
# EJ-N6.10: construye las imágenes de la API y del panel, las mira por dentro y las prueba sin SDK.
# Se corre desde la raíz del repositorio:  bash Ejemplos/Complementos/Entorno/EJ-N6.10/correr.sh <archivo-de-variables>
# <archivo-de-variables>: tu copia de .env.example, FUERA del repositorio. No se imprime.
# DOCKER_RUN_OPTS (opcional): opciones extra para cada «docker run» (por ejemplo, --cpus 2 --memory 4g).
set -uo pipefail
ENV_FILE=${1:?Falta el archivo de variables (tu copia de .env.example)}
EJ=Ejemplos/Complementos/Entorno/EJ-N6.10
OPTS=${DOCKER_RUN_OPTS:-}
paso(){ echo; echo "### $*"; }
esperar(){ # $1 = contenedor: espera hasta 60 s la línea «Now listening» de su registro
  for i in $(seq 60); do docker logs "$1" 2>&1 | grep -q 'Now listening' && break; sleep 1; done
  echo "\$ docker logs $1 2>&1 | grep -A1 'Now listening'"; docker logs "$1" 2>&1 | grep -A1 'Now listening'; echo "[rc $?]"; }
orden(){ echo "\$ $*"; "$@"; echo "[rc $?]"; }

paso "0. El motor"
orden docker version --format 'Engine {{.Server.Version}}'
orden docker compose version

paso "1. La imagen de la API (contexto: la raíz del repositorio)"
orden docker build --progress=plain -f $EJ/api/Dockerfile -t tramos-api:0.1.0 .
paso "2. La imagen del panel"
orden docker build --progress=plain -f $EJ/panel/Dockerfile -t tramos-panel:0.1.0 .

paso "3. Tamaños: las dos imágenes, la base de ejecución y el SDK que quedó afuera"
orden docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' tramos-api:0.1.0
orden docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' tramos-panel:0.1.0
orden docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' mcr.microsoft.com/dotnet/aspnet:10.0.14
orden docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' mcr.microsoft.com/dotnet/sdk:10.0.403

paso "4. Qué trae la imagen de la API: usuario, puerto, variables y capas"
orden docker image inspect --format 'User={{.Config.User}} Puertos={{json .Config.ExposedPorts}} Entrypoint={{json .Config.Entrypoint}}' tramos-api:0.1.0
orden docker image inspect --format '{{range .Config.Env}}{{println .}}{{end}}' tramos-api:0.1.0
echo '$ docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings'
docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings; echo "[rc $?]"
orden docker history --format '{{.Size}}\t{{.CreatedBy}}' --no-trunc tramos-api:0.1.0

paso "5. Falla provocada (T-N6.4.1): en la imagen final no hay SDK"
orden docker run --rm $OPTS --entrypoint dotnet tramos-api:0.1.0 --list-sdks
orden docker run --rm $OPTS --entrypoint dotnet tramos-api:0.1.0 --list-runtimes
orden docker run --rm $OPTS --entrypoint dotnet tramos-api:0.1.0 build
orden docker run --rm $OPTS --entrypoint id tramos-api:0.1.0

paso "6. Falla provocada (T-N6.4.2): la API sin la variable de la cadena de conexión"
orden docker run -d $OPTS --name guias-ej-n6-10-api -p 127.0.0.1:18080:8080 tramos-api:0.1.0
esperar guias-ej-n6-10-api
orden curl -sS -w '\nHTTP %{http_code}\n' http://127.0.0.1:18080/capas
orden curl -sS -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:18080/api/tramos?ruta=RN9999'
echo '$ docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -A1 "InvalidOperationException"'
docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -A1 'InvalidOperationException'; echo "[rc $?]"
orden docker rm -f guias-ej-n6-10-api

paso "7. La misma imagen, con la variable desde el archivo (fuera del repositorio)"
orden docker run -d $OPTS --name guias-ej-n6-10-api --env-file "$ENV_FILE" -p 127.0.0.1:18080:8080 tramos-api:0.1.0
esperar guias-ej-n6-10-api
orden curl -sS -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:18080/api/tramos?ruta=RN9999'
echo '$ docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -E "SocketException|NpgsqlException|Name or service"'
docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -E 'SocketException|NpgsqlException|Name or service'; echo "[rc $?]"
echo '$ docker container inspect --format ... guias-ej-n6-10-api   (¿la variable está en el contenedor?)'
docker container inspect --format '{{range .Config.Env}}{{println .}}{{end}}' guias-ej-n6-10-api | grep -c '^ConnectionStrings__Tramos='; echo "[rc $?]"
echo '$ docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings   (¿y en la imagen?)'
docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings; echo "[rc $?]"
orden docker rm -f guias-ej-n6-10-api

paso "8. El panel, sin SDK"
orden docker run -d $OPTS --name guias-ej-n6-10-panel -p 127.0.0.1:18081:8080 tramos-panel:0.1.0
esperar guias-ej-n6-10-panel
echo '$ curl -sS -o /tmp/ej-n6-10-panel.html -w "HTTP %{http_code}\n" http://127.0.0.1:18081/'
curl -sS -o /tmp/ej-n6-10-panel.html -w 'HTTP %{http_code}\n' http://127.0.0.1:18081/; echo "[rc $?]"
echo '$ grep -o "<title>[^<]*</title>\|<h1>[^<]*</h1>" /tmp/ej-n6-10-panel.html'
grep -o '<title>[^<]*</title>\|<h1>[^<]*</h1>' /tmp/ej-n6-10-panel.html; echo "[rc $?]"
rm -f /tmp/ej-n6-10-panel.html
orden docker logs guias-ej-n6-10-panel
orden docker rm -f guias-ej-n6-10-panel

paso "9. Nada queda corriendo"
orden docker ps --filter name=guias-ej-n6-10- --format '{{.Names}}'
