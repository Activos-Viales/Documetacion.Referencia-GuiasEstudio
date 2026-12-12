#!/usr/bin/env bash
# La corrida de aceptación: las suites que nombra matriz.psv, un .trx por suite, y después la matriz y el informe.
# Se corre dentro del SDK, con la base de las pruebas a mano (ver compose.yaml). Sale con lo que diga el informe:
# 0 si todas las historias quedan aceptadas, 1 si no.
set -uo pipefail

AQUI=$(cd "$(dirname "$0")" && pwd)
CADENA="$AQUI/../../01-Clean/EJ-N4.11-Alta-Bacheo"
RESULTADOS="${RESULTADOS:-$AQUI/resultados}"
: "${ConnectionStrings__TramosPruebas:?falta la variable ConnectionStrings__TramosPruebas: la base de las pruebas}"

rm -rf "$RESULTADOS" && mkdir -p "$RESULTADOS"

suite() {   # suite <nombre> <proyecto> [argumentos de dotnet test]
  local nombre=$1 proyecto=$2; shift 2
  echo "== $nombre"
  dotnet test "$proyecto" --logger "trx;LogFileName=$nombre.trx" --results-directory "$RESULTADOS" "$@"
  echo "== $nombre: rc=$?"
}

suite N4.11-Domain      "$CADENA/tests/EJ-N4.11.Tramos.Domain.Tests"
suite N4.11-Application "$CADENA/tests/EJ-N4.11.Tramos.Application.Tests"
suite N4.11-WebAPI      "$CADENA/tests/EJ-N4.11.Tramos.WebAPI.Tests" --filter "Category=Base"
suite N5.9-Aceptacion   "$AQUI/tests/EJ-N5.9.Aceptacion.Tests" --logger "console;verbosity=detailed"

echo "== informe"
dotnet run --project "$AQUI/src/EJ-N5.9.Informe" -- \
  --criterios "$AQUI/criterios.psv" --matriz "${MATRIZ:-$AQUI/matriz.psv}" \
  --resultados "$RESULTADOS" --salida "${SALIDA:-$AQUI}" \
  --compromiso "HC-2 y HC-5 del caso de estudio (ILUSTRATIVO)" \
  --version "${VERSION_DEL_CODIGO:-sin dato}" --entorno "SDK $(dotnet --version); base: ${IMAGEN_DE_LA_BASE:-sin dato}"
