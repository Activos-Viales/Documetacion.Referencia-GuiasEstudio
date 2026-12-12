#!/bin/bash
# integracion.sh · las pruebas de ID-1 que piden PostgreSQL con PostGIS (categorías «Base» y, desde I4, «CuentaDeLaApp»): el repositorio y la
# consulta de tramos contra la base (EJ-N4.20), la API entera contra la base (EJ-N4.20), el alta del bacheo por la API
# (EJ-N4.11) y la modificación del bacheo por la API (HC-6, propia). Corre dentro del servicio «integracion» de
# pruebas/integracion.yaml, con el sistema arriba. Cada prueba crea, migra y siembra sus propias bases
# (tramos_pruebas y tramos_pruebas_api) en el mismo servidor; la base del sistema, «tramos», no se toca.
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
# Copia a /tmp lo que usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca.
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
echo "\$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base"
dotnet test ID-1-Compromiso-Desde-Cero.slnx -nologo --filter Category=Base
# Las de la porción B con su nombre: el alta (EJ-N4.11) y la modificación (HC-6) del bacheo, contra la base.
echo "\$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter \"Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)\" --logger \"console;verbosity=normal\""
dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build -nologo \
  --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" \
  --logger "console;verbosity=normal" | { grep -E '^\s+(Passed|Failed|Skipped) |Passed!|Failed!' || true; } || fallas=1
# Desde I4, la porción C con su nombre: el ingreso, la matriz nivel × operación y el autor de la sesión (EJ-N3.15 y
# propias), contra la base de pruebas, con la cuenta de administración.
echo "\$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter \"Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)\" --logger \"console;verbosity=normal\""
dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build -nologo \
  --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador|FullyQualifiedName~ZonasYRutas)" \
  --logger "console;verbosity=normal" | { grep -E '^\s+(Passed|Failed|Skipped) |Passed!|Failed!' || true; } || fallas=1
# Y las escrituras con la cuenta de la aplicación (EJ-N5.8), contra la base del sistema. Escriben y no pueden borrar:
# se corren una vez por base nueva (después, «down -v»).
echo "\$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger \"console;verbosity=normal\""
dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build -nologo --filter Category=CuentaDeLaApp \
  --logger "console;verbosity=normal" | { grep -vE '^\s*$|^(Test run for|VSTest|Starting test|A total of)' || true; } || fallas=1
# Desde I5 (HC-9), el sistema recién levantado: la base con todas sus migraciones y su semilla, PostGIS de verdad y el
# recorrido por la API (las rutas de la zona 1, el alta, la modificación y la consulta de un tramo) con la cuenta
# «carga». No escriben en la base, salvo el recorrido, que da de alta RN99989000: también una vez por base nueva.
echo "\$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=DesdeCero --logger \"console;verbosity=normal\""
dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build -nologo --filter Category=DesdeCero \
  --logger "console;verbosity=normal" | { grep -vE '^\s*$|^(Test run for|VSTest|Starting test|A total of)' || true; } || fallas=1
exit "$fallas"
