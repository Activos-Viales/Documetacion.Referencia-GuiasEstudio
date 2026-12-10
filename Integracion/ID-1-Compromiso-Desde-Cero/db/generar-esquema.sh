#!/bin/bash
# generar-esquema.sh · vuelve a generar db/esquema.sql y db/cuentas.sql desde la solución de ID-1 (desde I4: las
# migraciones del caso, Inicial, Bacheos, Trazabilidad y TrazabilidadDelBacheo, y la de las cuentas, Cuentas; desde
# I5, también CatalogoV1, con las filas del catálogo v1 de EJ-N2.I).
# Corre dentro del contenedor del SDK, con el repositorio en /repo (sólo lectura) y esta carpeta en /salida. Desde la
# raíz del clon:
#   docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro \
#     -v "$PWD/Integracion/ID-1-Compromiso-Desde-Cero/db":/salida mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/db/generar-esquema.sh
# Copia lo que necesita a /tmp, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
set -euo pipefail
ID1=Integracion/ID-1-Compromiso-Desde-Cero
mkdir -p /tmp/repo
cd /repo
cp -r global.json Directory.Packages.props .config /tmp/repo/
tar -cf - --exclude=bin --exclude=obj Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo \
  Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar "$ID1/src" "$ID1/Directory.Build.props" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet tool restore"; dotnet tool restore
echo "\$ dotnet build src/ID-1.Tramos.WebAPI"; dotnet build src/ID-1.Tramos.WebAPI -v q -nologo
# dotnet ef arma el contexto con el arranque de la API, que pide la cadena de conexión; no se conecta.
export ConnectionStrings__Tramos="Host=sin-base;Database=sin-base"
for contexto in TramosDbContext:esquema CuentasDbContext:cuentas; do
  echo "\$ dotnet ef migrations script --idempotent --context ${contexto%%:*} ... -o /salida/${contexto##*:}.sql"
  dotnet ef migrations script --idempotent --context "${contexto%%:*}" --project src/ID-1.Tramos.Infrastructure \
    --startup-project src/ID-1.Tramos.WebAPI --no-build -o "/salida/${contexto##*:}.sql"
done
wc -l /salida/esquema.sql /salida/cuentas.sql
