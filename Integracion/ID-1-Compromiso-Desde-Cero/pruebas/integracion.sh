#!/bin/bash
# integracion.sh · las pruebas de EJ-N4.20 que piden PostgreSQL con PostGIS (categoría «Base»): el repositorio y la
# consulta de tramos contra la base, y la API entera contra la base. Corre dentro del servicio «integracion» de
# pruebas/integracion.yaml, con el sistema arriba. Cada prueba crea, migra y siembra sus propias bases
# (tramos_pruebas y tramos_pruebas_api) en el mismo servidor; la base del sistema, «tramos», no se toca.
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
# Copia a /tmp lo que usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
set -euo pipefail
EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$EJ"
echo "\$ dotnet test EJ-N4.20-ABM-Tramos.slnx --filter Category=Base"
dotnet test EJ-N4.20-ABM-Tramos.slnx -nologo --filter Category=Base
