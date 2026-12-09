#!/bin/bash
# integracion.sh · las pruebas de ID-1 que piden PostgreSQL con PostGIS (categoría «Base»): el repositorio y la
# consulta de tramos contra la base (EJ-N4.20), la API entera contra la base (EJ-N4.20), el alta del bacheo por la API
# (EJ-N4.11) y la modificación del bacheo por la API (HC-6, propia). Corre dentro del servicio «integracion» de
# pruebas/integracion.yaml, con el sistema arriba. Cada prueba crea, migra y siembra sus propias bases
# (tramos_pruebas y tramos_pruebas_api) en el mismo servidor; la base del sistema, «tramos», no se toca.
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
# Copia a /tmp lo que usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
set -euo pipefail
ID1=Integracion/ID-1-Compromiso-Desde-Cero
A=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
B=Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$A" "$B" "$ID1/src" "$ID1/tests" "$ID1/Directory.Build.props" \
  "$ID1/ID-1-Compromiso-Desde-Cero.slnx" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base"
dotnet test ID-1-Compromiso-Desde-Cero.slnx -nologo --filter Category=Base
# Las de la porción B con su nombre: el alta (EJ-N4.11) y la modificación (HC-6) del bacheo, contra la base.
echo "\$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter \"Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)\" --logger \"console;verbosity=normal\""
dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build -nologo \
  --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" \
  --logger "console;verbosity=normal" | grep -E '^\s+(Passed|Failed|Skipped) |Passed!|Failed!' || true
