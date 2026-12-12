#!/bin/bash
# EJ-N3.6: la base con el conjunto de ejemplo y la API publicada, para abrir Scalar en un navegador.
# /rg = el repo de guías, sólo lectura; /g7 = carpeta de trabajo. Comparte la red de la base (localhost:5432).
set -u
exec > /g7/out/sdk.txt 2>&1
E=Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI
paso(){ echo; echo "### $*"; }
o(){ echo "\$ $*"; bash -o pipefail -c "$*"; local rc=$?; echo "[código de salida: $rc]"; echo; return 0; }
echo "inicio: $(date -u +%FT%TZ)"
mkdir -p /tmp/f/Ejemplos/01-Clean && cp /rg/global.json /rg/Directory.Packages.props /tmp/f/ && cp -r /rg/$E /tmp/f/$E
find /tmp/f -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
cd /tmp/f/$E
paso "1. El SDK y la base"; o "dotnet --version"
for i in $(seq 1 60); do (echo > /dev/tcp/127.0.0.1/5432) 2>/dev/null && break; sleep 1; done
paso "2. Compila"; o "dotnet build EJ-N3.6-Contrato-OpenAPI.slnx 2>&1 | tail -3"
paso "3. La base «tramos» con el conjunto de ejemplo: la prueba con base de la consulta la migra y la carga (ConnectionStrings__TramosPruebas apunta a «tramos»; la prueba le suma «_api»: la base queda en «tramos_api»)"
o "dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~ConYSinToken 2>&1 | tail -1"
paso "4. Se publica la API para la corrida en navegador"
o "dotnet publish src/EJ-N3.6.Tramos.WebAPI -o /g7/out/pub/ej-n3.6 2>&1 | tail -1"
mkdir -p /g7/out/pub/dotnet && cp -r /usr/share/dotnet/dotnet /usr/share/dotnet/host /usr/share/dotnet/shared /g7/out/pub/dotnet/
echo "fin: $(date -u +%FT%TZ)"
