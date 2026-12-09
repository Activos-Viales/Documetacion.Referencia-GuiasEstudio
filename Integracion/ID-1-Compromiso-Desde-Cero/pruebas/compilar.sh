#!/bin/bash
# compilar.sh · compila la solución de ID-1 y corre las pruebas que no piden base ni API, dentro del contenedor del SDK.
# Son las de la regla en el dominio y en la aplicación (pruebas unitarias), las del modelo sin base y las del panel
# con una API falsa. Las que piden PostGIS corren con el sistema arriba: pruebas/integracion.sh.
# El repositorio va en /repo, de sólo lectura. Desde la raíz del clon:
#   docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
# Copia a /tmp lo que la solución usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
set -euo pipefail
ID1=Integracion/ID-1-Compromiso-Desde-Cero
EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" "$ID1/ID-1-Compromiso-Desde-Cero.slnx" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list"; dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
echo "\$ dotnet build ID-1-Compromiso-Desde-Cero.slnx"; dotnet build ID-1-Compromiso-Desde-Cero.slnx -nologo -v q
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter \"Category!=Base&Category!=Api\""
dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo --filter "Category!=Base&Category!=Api"
echo "\$ dotnet list ../../$EJ/src/EJ-N4.20.Tramos.Panel reference"; dotnet list "../../$EJ/src/EJ-N4.20.Tramos.Panel" reference
