#!/bin/bash
# generar-esquema.sh · vuelve a generar db/esquema.sql desde las migraciones de EJ-N3.15 (el paso de la cadena que ya
# tiene la fecha y el autor del tramo). Corre dentro del contenedor del SDK, con el repositorio en /repo (sólo lectura)
# y la carpeta db/ en /salida (la orden está en el README.md). Copia lo que necesita a /tmp, sin bin/ ni obj/, y
# compila ahí: el repositorio no se toca.
set -euo pipefail
EJ=Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion
mkdir -p /tmp/repo
cd /repo
cp -r global.json Directory.Packages.props .config /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$EJ"
# dotnet ef arma el contexto con la configuración de la API, que pide la cadena aunque no se conecte.
export ConnectionStrings__Tramos="Host=localhost;Database=sin_conexion"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet tool restore"; dotnet tool restore
echo "\$ dotnet build src/EJ-N3.15.Tramos.WebAPI"; dotnet build src/EJ-N3.15.Tramos.WebAPI -v q -nologo
echo "\$ dotnet ef migrations script --context TramosDbContext ..."
dotnet ef migrations script --context TramosDbContext --project src/EJ-N3.15.Tramos.Infrastructure \
  --startup-project src/EJ-N3.15.Tramos.WebAPI --no-build -o /salida/esquema.sql
wc -l /salida/esquema.sql
