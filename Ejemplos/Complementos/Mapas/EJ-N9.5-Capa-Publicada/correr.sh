#!/bin/bash
# EJ-N9.5 · La capa publicada y la regla de la provincia en la base. Sobre la base de EJ-N9.4 (por su ruta), suma
# src/capa-y-reglas.sql; prepara los datos con la cuenta de cada vía; muestra la regla y la capa por SQL y en QGIS.
# Uso (desde cualquier carpeta):  CLAVES=<archivo fuera del repositorio> bash correr.sh
#   El archivo es una copia de ../EJ-N9.4-QGIS-Dos-Cuentas/.env.example. Si falta, se inventan claves para la corrida.
# LANZAR (opcional): otro lanzador; recibe los argumentos de docker run sin «docker run» y agrega --rm.
set -u
DIR=$(cd "$(dirname "$0")" && pwd)
BASE_IMG=postgis/postgis:18-3.7        # etiquetas fijas, nunca latest
QGIS_IMG=qgis/qgis:3.44.16-noble
BASE=guias-ej-n9-5-pg
N94=$(cd "$DIR/../EJ-N9.4-QGIS-Dos-Cuentas" && pwd)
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
# Una orden SQL con la cuenta de una vía, por TCP y con su clave; muestra el error y el SQLSTATE (00000: sin error).
como() {  # $1 = cuenta, $2 = orden SQL
  local clave; case "$1" in tramos_app) clave=$TRAMOS_APP_CLAVE;; tramos_tecnico) clave=$TRAMOS_TECNICO_CLAVE;;
    tramos_consulta) clave=$TRAMOS_CONSULTA_CLAVE;; esac
  echo "--- $1: $2"
  printf '%s\n' "$2;" '\echo SQLSTATE: :SQLSTATE' |
    docker exec -i -e PGPASSWORD="$clave" "$BASE" sh -c "psql -h 127.0.0.1 -U $1 -d tramos -q 2>&1"
}
admin() { docker exec "$BASE" psql -U postgres -d tramos "$@"; }

echo "### 0 · el motor"
docker version --format 'Docker Engine {{.Server.Version}} (cliente {{.Client.Version}})'

echo; echo "### 1 · la base de EJ-N9.4 desde cero, más la capa publicada y la regla (70-capa-y-reglas.sh)"
ARGS=(--name "$BASE" --network none --tmpfs /var/lib/postgresql
      -e POSTGRES_PASSWORD -e POSTGRES_DB=tramos -e TRAMOS_DUENIO_CLAVE -e TRAMOS_APP_CLAVE
      -e TRAMOS_TECNICO_CLAVE -e TRAMOS_CONSULTA_CLAVE
      -v "$N58/20-cuentas.sh":/docker-entrypoint-initdb.d/20-cuentas.sh:ro
      -v "$N58/30-esquema.sh":/docker-entrypoint-initdb.d/30-esquema.sh:ro
      -v "$N58/esquema.sql":/esquema/esquema.sql:ro
      -v "$N94/db/40-cuentas-qgis.sh":/docker-entrypoint-initdb.d/40-cuentas-qgis.sh:ro
      -v "$N94/db/geometria-y-permisos.sql":/ej/db/geometria-y-permisos.sql:ro
      -v "$DATOS":/docker-entrypoint-initdb.d/50-datos.sql:ro
      -v "$N94/db/60-tramos.sql":/docker-entrypoint-initdb.d/60-tramos.sql:ro
      -v "$DIR/db/70-capa-y-reglas.sh":/docker-entrypoint-initdb.d/70-capa-y-reglas.sh:ro
      -v "$DIR":/ej95:ro
      "$BASE_IMG")
lanzar "${ARGS[@]}" > "${LANZAR_LOG:-/dev/null}" 2>&1 &
for _ in $(seq 1 180); do docker exec "$BASE" pg_isready -q -h 127.0.0.1 -U postgres -d tramos 2>/dev/null && break; sleep 2; done
docker exec "$BASE" pg_isready -h 127.0.0.1 -U postgres -d tramos || { echo "la base no quedó lista"; exit 1; }
admin -Atc "select 'PostgreSQL ' || current_setting('server_version') || ' · PostGIS ' || postgis_lib_version()"
docker logs "$BASE" 2>&1 | grep -E 'initdb.d|ERROR' | grep -v '^$'

echo; echo "### 2 · los datos, cada uno con la cuenta de su vía (lo que haría QGIS, por SQL)"
L20="ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326)"
L30="ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)', 4326)"
L40="ST_GeomFromText('LINESTRING(-58.45 -34.5, -58.42 -34.55)', 4326)"
L00="ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.27 -34.67)', 4326)"
como tramos_tecnico "UPDATE \"Tramos\" SET \"Geometria\" = $L20 WHERE \"Codigo\" = 'RN99990020'"
como tramos_tecnico "UPDATE \"Tramos\" SET \"Geometria\" = $L30 WHERE \"Codigo\" = 'RN99990030'"
como tramos_app     "INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\", \"AutorDelAlta\", \"AutorDeLaModificacion\") VALUES ('3f1c2a10-0000-4000-8000-000000000040', 'RN99980010', 1, 0, 8, 'RN9998', 'ana.carga', 'ana.carga')"
como tramos_tecnico "UPDATE \"Tramos\" SET \"Geometria\" = $L40 WHERE \"Codigo\" = 'RN99980010'"
como tramos_app     "UPDATE \"Tramos\" SET \"DadoDeBaja\" = true, \"AutorDeLaModificacion\" = 'beto.carga' WHERE \"Codigo\" = 'RN99980010'"
como tramos_tecnico "INSERT INTO \"Tramos\" (\"Id\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"Geometria\") VALUES ('3f1c2a10-0000-4000-8000-000000000050', 2, 20, 23, $L00)"

echo; echo "### 3 · la regla de la provincia: una línea que sale del límite no entra, venga de donde venga"
FUERA="ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)"
como tramos_tecnico "UPDATE \"Tramos\" SET \"Geometria\" = $FUERA WHERE \"Codigo\" = 'RN99990030'"
como tramos_tecnico "INSERT INTO \"Tramos\" (\"Id\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"Geometria\") VALUES ('3f1c2a10-0000-4000-8000-000000000060', 2, 0, 3, ST_GeomFromText('LINESTRING(-59.0 -34.6, -58.9 -34.6)', 4326))"
como tramos_app     "INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\", \"AutorDelAlta\", \"AutorDeLaModificacion\", \"Geometria\") VALUES ('3f1c2a10-0000-4000-8000-000000000070', 'RH00010010', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', $FUERA)"
echo "--- la cuenta de administración tampoco la saltea, salvo que apague la regla (falla provocada, con ROLLBACK):"
admin -c "UPDATE \"Tramos\" SET \"Geometria\" = $FUERA WHERE \"Codigo\" = 'RN99990030'" 2>&1
admin -f /ej95/tests/sin-la-regla.sql 2>&1

echo; echo "### 4 · la cuenta de consulta: la capa publicada y la tabla"
docker exec -i -e PGPASSWORD="$TRAMOS_CONSULTA_CLAVE" "$BASE" psql -h 127.0.0.1 -U tramos_consulta -d tramos \
  -f /ej95/tests/capa-frente-a-tabla.sql 2>&1
como tramos_consulta "UPDATE \"Tramos\" SET \"DadoDeBaja\" = false WHERE \"Codigo\" = 'RN99980010'"
como tramos_consulta "UPDATE capa_tramos SET \"Codigo\" = 'RN99990099' WHERE \"Codigo\" = 'RN99990030'"

qgis() {  # $1 = cuenta, $2 = clave, $3 = paso
  PGPASSWORD=$2 lanzar --name "guias-ej-n9-5-qgis-$3" --network container:"$BASE" -v "$DIR":/ej -v "$N94":/ej94:ro \
    --ulimit core=0 --user "$(id -u):$(id -g)" -e HOME=/tmp -e QT_QPA_PLATFORM=offscreen -e PYTHONDONTWRITEBYTECODE=1 \
    -e PGHOST=127.0.0.1 -e PGPORT=5432 -e PGDATABASE=tramos -e PGUSER="$1" -e PGPASSWORD \
    "$QGIS_IMG" bash /ej/paso-qgis.sh "$3"
}
RC=0
echo; echo "### 5 · QGIS con la cuenta de consulta: arma el proyecto, compara la capa con la tabla y exporta el mapa"
qgis tramos_consulta "$TRAMOS_CONSULTA_CLAVE" consulta; r=$?; echo "rc del contenedor de QGIS: $r"; [ $r -eq 0 ] || RC=1

echo; echo "### 6 · QGIS con la cuenta del técnico: la regla frena el guardado; dos ediciones a la vez"
qgis tramos_tecnico "$TRAMOS_TECNICO_CLAVE" tecnico; r=$?; echo "rc del contenedor de QGIS: $r"; [ $r -eq 0 ] || RC=1

echo; echo "### 7 · las comprobaciones"
admin -f /ej95/tests/comprobar.sql || RC=1

echo; echo "### 8 · el proyecto no guarda credenciales"
grep -o 'datasource>[^<]*' "$DIR/src/capa-publicada.qgs"
echo "datos de conexión con password= o user=: $(grep -cE "password=|[[:space:]']user=" "$DIR/src/capa-publicada.qgs")"

echo; echo "### 9 · cierre: se para la base y no queda nada"
parar; sleep 3
echo "contenedores guias-ej-n9-5 que quedan: $(docker ps -aq --filter name=guias-ej-n9-5 | wc -l)"
docker image inspect "$BASE_IMG" "$QGIS_IMG" --format '{{json .RepoDigests}}'
echo "rc final: $RC"
exit $RC
