#!/bin/bash
# EJ-N9.4 · QGIS con dos cuentas: la base del caso con las cuentas del técnico y de consulta; QGIS sin pantalla edita
# como técnico e intenta como consulta; la consulta de autor y fecha; las mismas fallas por SQL, sin QGIS de por medio.
# Uso (desde cualquier carpeta):  CLAVES=<archivo fuera del repositorio> bash correr.sh
#   El archivo es una copia de .env.example. Si falta, correr.sh inventa claves sólo para esta corrida.
# LANZAR (opcional): otro lanzador; recibe los argumentos de docker run sin «docker run» y agrega --rm.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
QGIS_IMG=qgis/qgis:3.44.16-noble
BASE=guias-ej-n9-4-pg
# La base del sistema, por su ruta y sin copiarla: cuentas y esquema de EJ-N5.8 (guía 2), zonas y rutas de EJ-N2.12.
N58=$(cd "$DIR/../../../02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db" && pwd)
DATOS=$(cd "$DIR/../../../01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql" && pwd)/datos.sql

aleatoria() { head -c 16 /dev/urandom | od -An -tx1 | tr -d ' \n'; }
[ -n "${CLAVES:-}" ] && [ -f "$CLAVES" ] && { set -a; . "$CLAVES"; set +a; }
for v in POSTGRES_PASSWORD TRAMOS_DUENIO_CLAVE TRAMOS_APP_CLAVE TRAMOS_TECNICO_CLAVE TRAMOS_CONSULTA_CLAVE; do
  [ -n "${!v:-}" ] || export "$v=$(aleatoria)"; export "${v?}"
done
lanzar() { if [ -n "${LANZAR:-}" ]; then "$LANZAR" "$@"; else docker run --rm "$@"; fi; }
parar() { docker stop "$BASE" > /dev/null 2>&1; }
trap parar EXIT

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · la base desde cero, sin red y sin puertos, en segundo plano"
ARGS=(--name "$BASE" --network none --tmpfs /var/lib/postgresql
      -e POSTGRES_PASSWORD -e POSTGRES_DB=tramos -e TRAMOS_DUENIO_CLAVE -e TRAMOS_APP_CLAVE
      -e TRAMOS_TECNICO_CLAVE -e TRAMOS_CONSULTA_CLAVE
      -v "$N58/20-cuentas.sh":/docker-entrypoint-initdb.d/20-cuentas.sh:ro
      -v "$N58/30-esquema.sh":/docker-entrypoint-initdb.d/30-esquema.sh:ro
      -v "$N58/esquema.sql":/esquema/esquema.sql:ro
      -v "$DIR/db/40-cuentas-qgis.sh":/docker-entrypoint-initdb.d/40-cuentas-qgis.sh:ro
      -v "$DIR/db/geometria-y-permisos.sql":/ej/db/geometria-y-permisos.sql:ro
      -v "$DATOS":/docker-entrypoint-initdb.d/50-datos.sql:ro
      -v "$DIR/db/60-tramos.sql":/docker-entrypoint-initdb.d/60-tramos.sql:ro
      -v "$DIR/tests":/ej/tests:ro
      "$BASE_IMG")
lanzar "${ARGS[@]}" > "${LANZAR_LOG:-/dev/null}" 2>&1 &
# «Lista», no «corriendo»: por TCP sólo contesta el servidor definitivo, no el temporal de la inicialización.
for _ in $(seq 1 180); do docker exec "$BASE" pg_isready -q -h 127.0.0.1 -U postgres -d tramos 2>/dev/null && break; sleep 2; done
docker exec "$BASE" pg_isready -h 127.0.0.1 -U postgres -d tramos || { echo "la base no quedó lista"; exit 1; }
docker exec "$BASE" psql -U postgres -d tramos -Atc "select 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version()"
docker logs "$BASE" 2>&1 | grep -E 'initdb.d|CREATE|GRANT|REVOKE|ALTER|INSERT|ERROR' | grep -v '^$'

echo; echo "### 2 · qué puede cada cuenta, según la base"
docker exec "$BASE" psql -U postgres -d tramos -f /ej/tests/que-puede-cada-una.sql

qgis() {  # $1 = cuenta, $2 = clave, $3 = paso
  PGPASSWORD=$2 lanzar --name "guias-ej-n9-4-qgis-$3" --network container:"$BASE" -v "$DIR":/ej \
    --ulimit core=0 --user "$(id -u):$(id -g)" -e HOME=/tmp -e QT_QPA_PLATFORM=offscreen -e PYTHONDONTWRITEBYTECODE=1 \
    -e PGHOST=127.0.0.1 -e PGPORT=5432 -e PGDATABASE=tramos -e PGUSER="$1" -e PGPASSWORD \
    "$QGIS_IMG" bash /ej/paso-qgis.sh "$3"
}
RC=0
echo; echo "### 3 · QGIS con la cuenta del técnico: arma el proyecto, completa las líneas y prueba tres cambios ajenos"
qgis tramos_tecnico "$TRAMOS_TECNICO_CLAVE" tecnico; r=$?; echo "rc del contenedor de QGIS: $r"; [ $r -eq 0 ] || RC=1

echo; echo "### 4 · QGIS con la cuenta de consulta: el mismo proyecto"
qgis tramos_consulta "$TRAMOS_CONSULTA_CLAVE" consulta; r=$?; echo "rc del contenedor de QGIS: $r"; [ $r -eq 0 ] || RC=1

echo; echo "### 5 · la consulta: capa, autor y fecha"
docker exec "$BASE" psql -U postgres -d tramos -f /ej/tests/comprobar.sql || RC=1

echo; echo "### 6 · las mismas fallas por SQL, con cada cuenta (sin QGIS de por medio)"
como() {  # $1 = cuenta, $2 = clave, $3 = orden SQL
  echo "--- $1: $3"
  printf '%s\n' "$3;" '\echo SQLSTATE: :SQLSTATE' |
    docker exec -i -e PGPASSWORD="$2" "$BASE" sh -c "psql -h 127.0.0.1 -U $1 -d tramos -q 2>&1"
}
como tramos_app      "$TRAMOS_APP_CLAVE"      "UPDATE \"Tramos\" SET \"Geometria\" = ST_GeomFromText('LINESTRING(-58.41 -34.6, -58.35 -34.62)', 4326) WHERE \"Codigo\" = 'RN99990020'"
como tramos_app      "$TRAMOS_APP_CLAVE"      "UPDATE \"Tramos\" SET \"ProgresivaDestinoKm\" = 12.5, \"AutorDeLaModificacion\" = 'ana.carga' WHERE \"Codigo\" = 'RN99990020'"
como tramos_tecnico  "$TRAMOS_TECNICO_CLAVE"  "DELETE FROM \"Tramos\" WHERE \"Codigo\" = 'RN99990030'"
como tramos_tecnico  "$TRAMOS_TECNICO_CLAVE"  "UPDATE \"Tramos\" SET \"AutorDeLaModificacion\" = 'ana.carga' WHERE \"Codigo\" = 'RN99990020'"
como tramos_consulta "$TRAMOS_CONSULTA_CLAVE" "UPDATE \"Tramos\" SET \"Codigo\" = 'RN99990099' WHERE \"Codigo\" = 'RN99990030'"
echo "--- tras la modificación de la aplicación (sin la línea): quién firmó cada tramo"
docker exec "$BASE" psql -U postgres -d tramos -c "SELECT \"Codigo\", \"AutorDelAlta\", \"AutorDeLaModificacion\", ST_AsText(\"Geometria\", 5) AS geometria FROM \"Tramos\" ORDER BY 1"

echo; echo "### 7 · el proyecto no guarda credenciales"
grep -o 'datasource>[^<]*' "$DIR/src/tramos.qgs"
echo "datos de conexión con password= o user=: $(grep -cE "password=|[[:space:]']user=" "$DIR/src/tramos.qgs")"

echo; echo "### 8 · cierre: se para la base y no queda nada"
parar; sleep 3
echo "contenedores guias-ej-n9-4 que quedan: $(docker ps -aq --filter name=guias-ej-n9-4 | wc -l)"
docker image inspect "$BASE_IMG" "$QGIS_IMG" --format '{{json .RepoDigests}}'
echo "rc final: $RC"
exit $RC
