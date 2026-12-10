#!/bin/bash
# aceptacion.sh · desde I5 (U-N5.6): la aceptación del compromiso. Corre todas las pruebas de ID-1, un .trx por suite,
# y con la herramienta de EJ-N5.9 (por su ruta, sin copiarla) arma, desde aceptacion/criterios.psv y
# aceptacion/matriz.psv, la matriz criterio → caso y el informe de aceptación, con cada criterio de HC-1 a HC-9 y su
# veredicto. Corre dentro del servicio «integracion», con el sistema arriba y las cuentas de prueba:
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml \
#     -f pruebas/integracion.yaml run --rm -v "$PWD/../../../informe":/salida integracion \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh
# Los dos documentos quedan en /salida (fuera del repositorio) y se muestran al final. Como integracion.sh, escribe en
# la base del sistema: se corre una vez por base nueva. Sale con lo que dice el informe: 0 si todas las historias
# quedan aceptadas; si no, 1.
set -uo pipefail
ID1=Integracion/ID-1-Compromiso-Desde-Cero
A=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
B=Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo
C=Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion
D=Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso
E=Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar
F=Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion          # sus casos de HC-2 y HC-5, y la herramienta del informe
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$A" "$B" "$C" "$D" "$E" "$F" "$ID1/src" "$ID1/tests" "$ID1/aceptacion" \
  "$ID1/Directory.Build.props" "$ID1/ID-1-Compromiso-Desde-Cero.slnx" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
RESULTADOS=/tmp/resultados
SALIDA=/tmp/informe; [ -d /salida ] && [ -w /salida ] && SALIDA=/salida
mkdir -p "$RESULTADOS" "$SALIDA"
echo "\$ dotnet build ID-1-Compromiso-Desde-Cero.slnx"; dotnet build ID-1-Compromiso-Desde-Cero.slnx -nologo -v q || exit 2

suite() {   # suite <nombre del .trx> <proyecto>
  echo "\$ dotnet test $2 --no-build --logger \"trx;LogFileName=$1.trx\""
  dotnet test "$2" --no-build -nologo --logger "trx;LogFileName=$1.trx" --results-directory "$RESULTADOS" \
    | grep -E '^(Passed!|Failed!|  Failed )' ; echo "== $1: rc=${PIPESTATUS[0]}"
}
suite ID1-Domain         tests/ID-1.Tramos.Domain.Tests
suite ID1-Application    tests/ID-1.Tramos.Application.Tests
suite ID1-Infrastructure tests/ID-1.Tramos.Infrastructure.Tests
suite ID1-WebAPI         tests/ID-1.Tramos.WebAPI.Tests
suite ID1-Panel          tests/ID-1.Tramos.Panel.Tests
suite ID1-PostGIS        tests/ID-1.Tramos.PostGIS.Tests

echo "\$ dotnet run --project $F/src/EJ-N5.9.Informe -- --criterios aceptacion/criterios.psv --matriz aceptacion/matriz.psv --resultados $RESULTADOS --salida $SALIDA …"
dotnet run --project "/tmp/repo/$F/src/EJ-N5.9.Informe" -- \
  --criterios aceptacion/criterios.psv --matriz aceptacion/matriz.psv --resultados "$RESULTADOS" --salida "$SALIDA" \
  --compromiso "HC-1 a HC-9 del caso de estudio y RNF-M, sobre ID-1 (ILUSTRATIVO)" \
  --version "${VERSION_DEL_CODIGO:-sin dato}" --entorno "SDK $(dotnet --version); base: postgis/postgis:18-3.7"
rc=$?
echo "== informe: rc=$rc"
for f in Matriz-Criterio-Caso.md Informe-De-Aceptacion.md; do echo; echo "----- $f -----"; cat "$SALIDA/$f"; done
exit $rc
