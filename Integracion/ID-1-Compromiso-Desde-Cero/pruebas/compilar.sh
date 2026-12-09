#!/bin/bash
# compilar.sh · compila la solución de ID-1 y corre sus pruebas, dentro del contenedor del SDK.
# El repositorio va en /repo, de sólo lectura. Desde la raíz del clon:
#   docker run --rm -v "$PWD":/repo:ro -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
# Copia a /tmp lo que la solución usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
set -euo pipefail
ID1=Integracion/ID-1-Compromiso-Desde-Cero
EJ=Ejemplos/01-Clean/EJ-N1.11-Esqueleto
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" "$ID1/ID-1-Compromiso-Desde-Cero.slnx" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list"; dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
echo "\$ dotnet build ID-1-Compromiso-Desde-Cero.slnx"; dotnet build ID-1-Compromiso-Desde-Cero.slnx -nologo -v q
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build"; dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo
echo "\$ dotnet list ../../$EJ/src/EJ-N1.11.Tramos.Panel reference"; dotnet list "../../$EJ/src/EJ-N1.11.Tramos.Panel" reference
