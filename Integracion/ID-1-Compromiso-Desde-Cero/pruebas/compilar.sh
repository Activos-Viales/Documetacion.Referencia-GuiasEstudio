#!/bin/bash
# compilar.sh · compila la solución de ID-1 y corre las pruebas que no piden base ni API, dentro del contenedor del SDK.
# Son las de la regla en el dominio y en la aplicación (pruebas unitarias), las del modelo sin base y las del panel
# con una API falsa. Las que piden PostGIS corren con el sistema arriba: pruebas/integracion.sh.
# El repositorio va en /repo, de sólo lectura. Desde la raíz del clon:
#   docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
# Copia a /tmp lo que la solución usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
# Desde I3, la solución compila los archivos de dos ejemplos por su ruta: EJ-N4.20 (el tramo) y EJ-N4.11 (el bacheo);
# desde I4, también los de EJ-N3.15 (el ingreso, los niveles y el autor) y EJ-N4.12 (el panel con sesión); desde I5,
# el catálogo v1 de EJ-N2.I.
set -euo pipefail
# Cada «dotnet test» que se filtra con grep guarda su falla en «fallas» (con pipefail, la tubería da el código de
# dotnet test; el grep sin coincidencias no cuenta): el guion sigue mostrando lo mismo y sale con 1 si alguna falló.
fallas=0
ID1=Integracion/ID-1-Compromiso-Desde-Cero
A=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
B=Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo
C=Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion   # desde I4: el ingreso, los niveles y el autor
D=Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso      # desde I4: el panel con sesión
E=Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar    # desde I5: el catálogo v1 con sus filas
F=Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion      # desde I5: los casos de aceptación de HC-2 y HC-5
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$A" "$B" "$C" "$D" "$E" "$F" "$ID1/src" "$ID1/tests" "$ID1/Directory.Build.props" \
  "$ID1/ID-1-Compromiso-Desde-Cero.slnx" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$ID1"
echo "\$ dotnet --version"; dotnet --version
echo "\$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list"; dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
echo "\$ dotnet build ID-1-Compromiso-Desde-Cero.slnx"; dotnet build ID-1-Compromiso-Desde-Cero.slnx -nologo -v q
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter \"Category!=Base&Category!=Api&Category!=CuentaDeLaApp&Category!=DesdeCero\""
dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo --filter "Category!=Base&Category!=Api&Category!=CuentaDeLaApp&Category!=DesdeCero"
# Las pruebas de I4 e I5 que no piden base, con el nombre de cada una: las migraciones y el modelo (la trazabilidad
# del tramo y del bacheo; desde I5, el catálogo v1 y sus claves foráneas), el autor de la sesión (EJ-N3.15) y el seguro por defecto de la API.
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter \"(FullyQualifiedName~MigracionesDeI5|FullyQualifiedName~ModeloDeI5|FullyQualifiedName~AutorDeLaSesion|FullyQualifiedName~SeguroPorDefecto|FullyQualifiedName~DocumentoDeLaSesion)&Category!=Base\" --logger \"console;verbosity=normal\""
dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build -nologo \
  --filter "(FullyQualifiedName~MigracionesDeI5|FullyQualifiedName~ModeloDeI5|FullyQualifiedName~AutorDeLaSesion|FullyQualifiedName~SeguroPorDefecto|FullyQualifiedName~DocumentoDeLaSesion)&Category!=Base" \
  --logger "console;verbosity=normal" | { grep -E '^\s+(Passed|Failed|Skipped) |Total|Passed!|Failed!' || true; } || fallas=1
# El panel sigue referenciando sólo Contracts y la biblioteca de componentes: no ve Application ni Domain.
echo "\$ dotnet list src/ID-1.Tramos.Panel reference"; dotnet list src/ID-1.Tramos.Panel reference
exit "$fallas"
