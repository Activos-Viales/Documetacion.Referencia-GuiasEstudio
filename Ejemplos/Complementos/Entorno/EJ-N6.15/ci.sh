#!/usr/bin/env bash
# EJ-N6.15 · ci.sh — los pasos de la integración continua, los mismos en tu equipo y en GitHub Actions (ci.yml).
#
# Qué hace, en orden:
#   0. muestra las versiones de Docker y de Compose;
#   1. levanta una base nueva: PostgreSQL con PostGIS, con cuentas, esquema y datos (el Compose de EJ-N5.8);
#   2. restaura los paquetes  (dotnet restore);
#   3. compila                (dotnet build --no-restore);
#   4. corre las pruebas      (dotnet test --no-build), con la cuenta de la aplicación, contra esa base;
#   5. baja todo, también el volumen (down -v), salga bien o mal.
# Los pasos 2 a 4 corren en el contenedor del SDK (mcr.microsoft.com/dotnet/sdk:10.0.403): no hace falta .NET en el equipo,
# sólo Docker con Compose.
#
# Termina con 0 si todo salió en verde y con otro número si algún paso falló: eso es lo que la CI mira para poner el
# cambio en verde o en rojo.
#
# Uso, desde cualquier carpeta:   bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
#
# Las claves de la base son de un solo uso: se generan al empezar, en un archivo temporal FUERA del repositorio, y se
# borran al terminar. No se imprimen. La base no se publica en el equipo (sin «ports»).
#
# Variables opcionales:
#   COMPOSE_PROJECT_NAME  nombre del proyecto de Compose (por defecto, guias-ci).
#   COMPOSE_FILE          archivos de Compose separados por «:», relativos a la carpeta de EJ-N5.8 (por defecto,
#                         compose.yaml). Sirve para sumar un archivo propio, por ejemplo con límites de CPU y memoria.
set -uo pipefail

AQUI=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
RAIZ=$(cd "$AQUI/../../../.." && pwd)
PRUEBAS="$RAIZ/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App"
SOLUCION=EJ-N5.8-PostGIS-Cuenta-App.slnx
ARTEFACTOS=/tmp/artefactos   # dentro del contenedor: bin/ y obj/ no tocan el repositorio, que se monta en sólo lectura

export COMPOSE_PROJECT_NAME=${COMPOSE_PROJECT_NAME:-guias-ci}
export COMPOSE_FILE=${COMPOSE_FILE:-compose.yaml}

paso() { printf '\n==> %s\n' "$*"; }

# Claves de un solo uso, en un archivo que sólo puede leer quien corre el guion.
clave() { head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n'; }
VARIABLES=$(umask 077; mktemp "${RUNNER_TEMP:-${TMPDIR:-/tmp}}/ci-variables.XXXXXX")
{
  echo "POSTGRES_PASSWORD=$(clave)"
  echo "TRAMOS_DUENIO_CLAVE=$(clave)"
  echo "TRAMOS_APP_CLAVE=$(clave)"
  echo "PRUEBAS_USUARIO=$(id -u):$(id -g)"
} > "$VARIABLES"

dc() { docker compose --env-file "$VARIABLES" "$@"; }

abajo() {
  paso "5. Bajar todo, también el volumen"
  dc down -v --remove-orphans
  rm -f "$VARIABLES"
}

cd "$PRUEBAS" || { echo "ci.sh: no encuentro $PRUEBAS" >&2; rm -f "$VARIABLES"; exit 66; }   # 66: falta la entrada (sysexits.h)
trap abajo EXIT

paso "0. Versiones"
docker version --format 'Docker Engine {{.Server.Version}}' || exit $?
docker compose version || exit $?

paso "1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos"
dc up -d --wait db
rc=$?
if [ $rc -ne 0 ]; then
  dc logs --no-color --tail 40 db
  echo "CI: ROJO en el paso 1 (la base no quedó lista), código $rc"
  exit $rc
fi

# Los pasos 2 a 4 van en un solo contenedor del SDK, para que la compilación del paso 3 llegue al paso 4.
# El contenedor sale con el código del primer paso que falle (set -e) y dice cuál fue.
dc run --rm -T pruebas sh -ec "
  echo; echo '==> 2. Restaurar los paquetes'
  dotnet restore $SOLUCION -p:ArtifactsPath=$ARTEFACTOS || { echo 'CI: ROJO en el paso 2 (restaurar)'; exit 2; }
  echo; echo '==> 3. Compilar'
  dotnet build $SOLUCION --no-restore -p:ArtifactsPath=$ARTEFACTOS || { echo 'CI: ROJO en el paso 3 (compilar)'; exit 3; }
  echo; echo '==> 4. Correr las pruebas contra la base'
  dotnet test $SOLUCION --no-build -p:ArtifactsPath=$ARTEFACTOS --logger 'console;verbosity=normal' \
    || { echo 'CI: ROJO en el paso 4 (pruebas)'; exit 4; }
"
rc=$?
[ $rc -eq 0 ] && echo "CI: VERDE"
exit $rc
