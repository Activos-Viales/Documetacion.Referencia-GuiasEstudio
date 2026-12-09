#!/bin/bash
# generar-esquema.sh · vuelve a generar db/esquema.sql desde las migraciones de EJ-N3.16.
# Corre dentro del contenedor del SDK, con el repositorio en /repo (sólo lectura) y esta carpeta en /salida
# (la orden está en el README.md de ID-1). Copia lo que necesita a /tmp, sin bin/ ni obj/, y compila ahí:
# el repositorio no se toca.
set -euo pipefail
EJ=Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo
mkdir -p /tmp/repo
cd /repo
cp -r global.json Directory.Packages.props .config /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$EJ"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet tool restore"; dotnet tool restore
echo "\$ dotnet build src/EJ-N3.16.Tramos.WebAPI"; dotnet build src/EJ-N3.16.Tramos.WebAPI -v q -nologo
echo "\$ dotnet ef migrations script --idempotent ..."
dotnet ef migrations script --idempotent --project src/EJ-N3.16.Tramos.Infrastructure \
  --startup-project src/EJ-N3.16.Tramos.WebAPI --no-build -o /salida/esquema.sql
wc -l /salida/esquema.sql
