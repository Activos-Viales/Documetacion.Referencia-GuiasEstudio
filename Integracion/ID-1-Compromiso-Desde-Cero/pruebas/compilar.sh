#!/bin/bash
# compilar.sh · compila la solución de ID-1 y corre las pruebas que no piden base ni API, dentro del contenedor del SDK.
# Son las de la regla en el dominio y en la aplicación (pruebas unitarias), las del modelo sin base y las del panel
# con una API falsa. Las que piden PostGIS corren con el sistema arriba: pruebas/integracion.sh.
# El repositorio va en /repo, de sólo lectura. Desde la raíz del clon:
#   docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
# Copia a /tmp lo que la solución usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
# Desde I3, la solución compila los archivos de dos ejemplos por su ruta: EJ-N4.20 (el tramo) y EJ-N4.11 (el bacheo).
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
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list"; dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
echo "\$ dotnet build ID-1-Compromiso-Desde-Cero.slnx"; dotnet build ID-1-Compromiso-Desde-Cero.slnx -nologo -v q
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter \"Category!=Base&Category!=Api\""
dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo --filter "Category!=Base&Category!=Api"
# Las pruebas nuevas de I3 (la modificación del bacheo, HC-6), con el nombre de cada una.
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter \"(FullyQualifiedName~ModificarBacheo|FullyQualifiedName~ModificacionDelBacheo)&Category!=Base\" --logger \"console;verbosity=normal\""
dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo \
  --filter "(FullyQualifiedName~ModificarBacheo|FullyQualifiedName~ModificacionDelBacheo)&Category!=Base" \
  --logger "console;verbosity=normal" | grep -E '^\s+(Passed|Failed|Skipped) |Total|Passed!|Failed!' || true
# El panel sigue referenciando sólo Contracts y la biblioteca de componentes: no ve Application ni Domain.
echo "\$ dotnet list src/ID-1.Tramos.Panel reference"; dotnet list src/ID-1.Tramos.Panel reference
