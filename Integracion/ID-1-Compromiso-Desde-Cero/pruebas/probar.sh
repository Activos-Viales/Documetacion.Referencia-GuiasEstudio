#!/bin/bash
# probar.sh · las pruebas del sistema levantado en I1, el esqueleto: la API, el panel y la base.
# Uso (desde esta carpeta, con el sistema arriba):
#   bash pruebas/probar.sh [puerto-api] [puerto-panel] [archivo-de-variables]
# El archivo de variables es el mismo que se pasó a Compose con --env-file (por defecto, ../../../viales.env).
API=http://127.0.0.1:${1:-8080}
PANEL=http://127.0.0.1:${2:-8081}
VARIABLES=${3:-../../../viales.env}
pedir() { echo; echo "\$ curl $*"; curl -sS -w '\nHTTP %{http_code}\n' "$@"; }

# «up --wait» espera a que la base esté sana y a que la API y el panel corran, pero la API no tiene healthcheck:
# puede tardar unos segundos más en atender. Se la espera hasta 30 s.
echo "\$ curl $API/capas   (hasta que conteste, como máximo 30 s)"
for i in $(seq 1 30); do curl -s -o /dev/null "$API/capas" && break; sleep 1; done
echo "la API contestó al intento $i"

# 1. La API responde las capas que alcanza por sus referencias.
pedir "$API/capas"

# 2. El panel es otra aplicación, en otro contenedor y otro puerto.
echo; echo "\$ curl -s $PANEL/ | grep -o '<title>[^<]*</title>'"
curl -sS -o /tmp/panel.html -w 'HTTP %{http_code}\n' "$PANEL/"; grep -o '<title>[^<]*</title>' /tmp/panel.html

# 3. La base: la cuenta de la aplicación entra con su clave (que está en el entorno del servicio, no en el
#    repositorio) y ve PostGIS. psql corre dentro del contenedor de la base: la base no se publica en el equipo.
db() { docker compose --env-file "$VARIABLES" exec -T db sh -c "PGPASSWORD=\"\$TRAMOS_APP_CLAVE\" psql -h 127.0.0.1 -U tramos_app -d tramos -X -v ON_ERROR_STOP=1 $1"; }
echo; echo "\$ psql -U tramos_app -d tramos -c 'select current_user, postgis_lib_version()'"
db "-c 'select current_user, postgis_lib_version()'"

# 4. Las dos cuentas: la base es de tramos_duenio, y tramos_app no puede crear tablas.
echo; echo "\$ psql -U tramos_app -d tramos -c 'select datname, pg_get_userbyid(datdba) ...'"
db "-c \"select datname, pg_get_userbyid(datdba) as duenio from pg_database where datname = 'tramos'\""
echo; echo "\$ psql -U tramos_app -d tramos -c 'create table prueba (id int)'   (se espera que falle)"
db "-c 'create table prueba (id int)'"; echo "psql salió con $?"
