#!/bin/bash
# desde-cero.sh · PdC-1, desde cero: el sistema de ID-1 levantado en un equipo que nunca lo tuvo, sólo con
# contenedores, desde un clon limpio, y comprobado con las tres cláusulas de HC-9 (caso de estudio, sección 3.2).
# Uso:
#   bash pruebas/desde-cero.sh <repositorio> <rama o etiqueta> <directorio nuevo> <archivo de variables> [-f <override>]
#   p. ej.: bash pruebas/desde-cero.sh https://…/repo.git id1-i5 ../../../cero ../../../cero.env
# El archivo de variables es una copia de .env.example con las claves completas, fuera del clon. El proyecto de
# Compose se llama «guias-id1-cero», y las imágenes llevan la etiqueta ETIQUETA_ID1 de ese archivo: tienen que ser
# nombres que este equipo no tenga, porque la prueba exige que no haya ni imagen ni volumen previos.
# Qué la pasaría sin validar: un compose que encuentra la imagen o el volumen ya cargados (marco, sección 6). Por eso,
# antes de empezar, la prueba se detiene si existe el directorio, el volumen o la imagen; construye sin caché; y, al
# final, muestra la falla: la misma prueba de HC-9, sobre el volumen que quedó cargado, da rojo.
# Al terminar baja todo, borra los volúmenes y las dos imágenes: el equipo queda como estaba.
# Código de salida: 0 si todo dio lo esperado; 3 si se detuvo («ALTO»); 1 si un paso falló y el guion siguió: una
# consulta del paso 4, probar.sh (paso 5), las pruebas de integración (paso 6), un «up» o un volumen que falta, un
# paso 7 que no da rojo, o lo que el paso 8 no deja limpio. Cada paso guarda su falla en «fallas» (con pipefail, la
# tubería da el código de la orden, no el del grep que la filtra): el guion muestra lo mismo y sale con 1 al final.
set -uo pipefail
fallas=0
# Los registros de la construcción y de probar.sh van en una carpeta temporal propia, que se borra al salir.
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
REPO=$1 REF=$2 DIR=$3 VARIABLES=$(readlink -f "$4"); shift 4
EXTRA=("$@")                                   # -f <override>, si el equipo pide límites (opcional)
P=guias-id1-cero
ETIQUETA=$(grep '^ETIQUETA_ID1=' "$VARIABLES" | cut -d= -f2-)
API_PUERTO=$(grep '^API_PUERTO=' "$VARIABLES" | cut -d= -f2-); PANEL_PUERTO=$(grep '^PANEL_PUERTO=' "$VARIABLES" | cut -d= -f2-)
paso() { echo; echo "===== $1 · $(date '+%H:%M:%S')"; }
alto() { echo "ALTO: $1"; exit 3; }

paso "0. el equipo, antes: sin directorio, sin volumen y sin imagen"
date '+%F %T %z'; INICIO=$(date -u +%s)
echo "\$ ls -d $DIR"; ls -d "$DIR" 2>&1 && alto "el directorio ya existe"
echo "\$ docker volume ls --filter name=$P"; docker volume ls --filter name=$P
[ -z "$(docker volume ls -q --filter name=$P)" ] || alto "hay un volumen previo"
echo "\$ docker image ls tramos-api:$ETIQUETA tramos-panel:$ETIQUETA"
for i in tramos-api tramos-panel; do docker image inspect "$i:$ETIQUETA" >/dev/null 2>&1 && alto "la imagen $i:$ETIQUETA ya existe"; done
echo "(ninguna)"

paso "1. el clon limpio"
echo "\$ git clone --branch $REF <repositorio> $DIR"; git clone -q --branch "$REF" "$REPO" "$DIR" 2>&1 || alto "no se pudo clonar"
cd "$DIR/Integracion/ID-1-Compromiso-Desde-Cero" || alto "el clon no trae la carpeta de ID-1"
echo "\$ git status --short --ignored"; git status --short --ignored; echo "(fin)"
echo "\$ git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero"; git rev-parse HEAD HEAD:Integracion/ID-1-Compromiso-Desde-Cero
echo "\$ find . -name bin -o -name obj -o -name '*.env'"; find . -name bin -o -name obj -o -name '*.env'; echo "(fin)"
C=(-p $P --env-file "$VARIABLES" -f compose.yaml -f pruebas/cuentas-de-prueba.yaml "${EXTRA[@]}")

paso "2. las imágenes, sin caché"
echo "\$ docker compose -p $P --env-file <variables> -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache"
docker compose "${C[@]}" build --no-cache > "$T/build.log" 2>&1; rc=$?; tail -n 12 "$T/build.log"; echo "rc=$rc"
[ $rc = 0 ] || alto "no construyó"
for i in tramos-api tramos-panel; do
  creada=$(docker image inspect -f '{{.Created}}' "$i:$ETIQUETA"); echo "$i:$ETIQUETA creada $creada"
  [ "$(date -u -d "$creada" +%s)" -ge "$INICIO" ] || alto "la imagen $i es de antes de la prueba"
done

paso "3. el sistema, desde cero: up"
echo "\$ docker compose ... up -d --wait"; docker compose "${C[@]}" up -d --wait 2>&1; rc=$?; echo "rc=$rc"
[ $rc = 0 ] || alto "no levantó"
docker volume inspect -f '{{.Name}} creado {{.CreatedAt}}' ${P}_datos ${P}_claves || fallas=1

paso "4. HC-9, primera cláusula: la base se creó, se migró y se sembró sola"
sql() { echo "\$ psql -U tramos_app -d tramos -c '$1'"; echo "$1" | docker compose "${C[@]}" exec -T db sh -c \
  'PGPASSWORD="$TRAMOS_APP_CLAVE" psql -h 127.0.0.1 -U tramos_app -d tramos -X -A -t -v ON_ERROR_STOP=1' || fallas=1; }
sql 'select "MigrationId" from "__EFMigrationsHistory" order by 1'
sql 'select count(*) as zonas, (select count(*) from "Rutas") as rutas, (select count(*) from "Tramos") as tramos, (select count(*) from "Bacheos") as bacheos from "Zonas"'
sql 'select "Codigo", "Nombre" from "Superficies" union all select "Codigo", "Nombre" from "EstadosDeBacheo" order by 1, 2'
sql 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'

paso "5. HC-9, segunda cláusula: las pruebas del sistema (zonas y rutas, tramo, bacheo, niveles y autor)"
echo "\$ bash pruebas/probar.sh $API_PUERTO $PANEL_PUERTO <variables>"
COMPOSE_PROJECT_NAME=$P bash pruebas/probar.sh "$API_PUERTO" "$PANEL_PUERTO" "$VARIABLES" > "$T/probar.log" 2>&1; rc=$?
grep -E '^=== |^  (bien|MAL): ' "$T/probar.log" | grep -E '^=== |MAL' ; tail -n 1 "$T/probar.log"; echo "rc=$rc"
[ $rc = 0 ] || fallas=1

paso "6. HC-9, tercera cláusula: las pruebas de integración contra el PostGIS del sistema, sobre una base nueva"
# probar.sh escribió en la base (cambia un tramo y un bacheo), y la prueba DesdeCero compara la base con la semilla:
# cada una va sobre su base, recién levantada (SALIDA-I5.md de ID-1, sección 2).
echo "\$ docker compose ... down -v      (probar.sh escribió en esta base)"; docker compose "${C[@]}" down -v 2>&1 | grep -E 'Volume .* Removed'
echo "\$ docker compose ... up -d --wait"; docker compose "${C[@]}" up -d --wait > /dev/null 2>&1; rc=$?; echo "rc=$rc"
[ $rc = 0 ] || alto "no levantó sobre la base nueva"
docker volume inspect -f '{{.Name}} creado {{.CreatedAt}}' ${P}_datos ${P}_claves || fallas=1
echo "\$ docker compose ... -f pruebas/integracion.yaml run --rm integracion"
UID_GID="$(id -u):$(id -g)" docker compose "${C[@]}" -f pruebas/integracion.yaml ${INTEGRACION_EXTRA:-} run --rm integracion 2>&1 \
  | grep -vE '^\s*$|^ Container |^ Network |^ Volume ' ; rc=${PIPESTATUS[0]}; echo "rc=$rc"
[ $rc = 0 ] || fallas=1

paso "7. la falla provocada: la misma prueba de HC-9 sobre el volumen ya cargado"
echo "\$ docker compose ... down        (sin -v: el volumen queda, con lo que escribió el paso 6)"
docker compose "${C[@]}" down 2>&1 | grep -c Removed
echo "\$ docker compose ... up -d --wait"; docker compose "${C[@]}" up -d --wait > /dev/null 2>&1; rc=$?; echo "rc=$rc"
[ $rc = 0 ] || fallas=1
docker volume inspect -f '{{.Name}} creado {{.CreatedAt}}' ${P}_datos || fallas=1
echo "\$ docker compose ... run --rm integracion dotnet test … --filter Category=DesdeCero"
UID_GID="$(id -u):$(id -g)" docker compose "${C[@]}" -f pruebas/integracion.yaml ${INTEGRACION_EXTRA:-} run --rm integracion bash -c \
  'mkdir -p /tmp/repo && cd /repo && cp global.json Directory.Packages.props /tmp/repo/ && tar -cf - --exclude=bin --exclude=obj Ejemplos/01-Clean Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion Integracion/ID-1-Compromiso-Desde-Cero | tar -C /tmp/repo -xf - && cd /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero && dotnet test tests/ID-1.Tramos.PostGIS.Tests -nologo --filter Category=DesdeCero --logger "console;verbosity=normal"' 2>&1 \
  | grep -E '^\s+(Passed|Failed) |Expected|But was|< 4|Failed!|Passed!' ; rc=${PIPESTATUS[0]}; echo "rc=$rc (se espera distinto de 0)"
[ $rc != 0 ] || fallas=1                       # la falla provocada que no da rojo también es una falla

paso "8. al terminar"
echo "\$ docker compose ... down -v"; docker compose "${C[@]}" down -v 2>&1 | grep -E 'Volume .* Removed'
echo "\$ docker image rm tramos-api:$ETIQUETA tramos-panel:$ETIQUETA"; docker image rm "tramos-api:$ETIQUETA" "tramos-panel:$ETIQUETA" | grep -c Untagged
echo "\$ docker ps -a --filter name=$P"; docker ps -a --filter name=$P --format '{{.Names}}'
echo "\$ docker volume ls --filter name=$P"; docker volume ls -q --filter name=$P
[ -z "$(docker ps -aq --filter name=$P)$(docker volume ls -q --filter name=$P)" ] || fallas=1
for i in tramos-api tramos-panel; do docker image inspect "$i:$ETIQUETA" >/dev/null 2>&1 && fallas=1; done
date '+%H:%M:%S'
exit "$fallas"
