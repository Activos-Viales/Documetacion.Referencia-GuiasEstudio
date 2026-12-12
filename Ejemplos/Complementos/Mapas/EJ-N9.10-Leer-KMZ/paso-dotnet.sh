#!/bin/bash
# EJ-N9.10 · Dentro del contenedor del SDK, en la red de la base: compila, prueba y corre la importación.
set -u
cd /repo/Ejemplos/Complementos/Mapas/EJ-N9.10-Leer-KMZ
cs() { echo "Host=127.0.0.1;Port=5432;Database=viales;Username=$1;Password=$2"; }
export ConnectionStrings__Admin=$(cs postgres "$POSTGRES_PASSWORD")
export ConnectionStrings__Importador=$(cs importador_kmz "$IMPORTADOR_PASSWORD")
export ConnectionStrings__App=$(cs app_tramos "$APP_PASSWORD")
KMZ=../EJ-N9.3-KMZ-En-QGIS/src/red-sintetica.kmz
RC=0
# paso <rc esperado> <orden…>: muestra la orden y su rc, y marca la corrida en rojo si no es el esperado.
paso() { local esperado=$1; shift; echo; echo "\$ $*"; "$@"; local r=$?
         echo "rc: $r (esperado: $esperado)"; [ $r -eq $esperado ] || RC=1; }
paso 0 dotnet --version
paso 0 dotnet build EJ-N9.10-Leer-KMZ.slnx
paso 0 dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --filter "Category!=Base" --logger "console;verbosity=normal"
echo; echo "== la importación, con la cuenta importador_kmz"
ConnectionStrings__Tramos=$ConnectionStrings__Importador paso 0 dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
echo; echo "== otra vez, el mismo tramo: ya tiene geometría y no se reemplaza"
ConnectionStrings__Tramos=$ConnectionStrings__Importador paso 3 dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
echo; echo "== falla provocada: la misma importación con la cuenta de la aplicación"
ConnectionStrings__Tramos=$ConnectionStrings__App paso 4 dotnet run --no-build --project src/EJ-N9.10.LeerKmz -- $KMZ RN99990030
echo; echo "== todas las pruebas, también las de la base"
paso 0 dotnet test EJ-N9.10-Leer-KMZ.slnx --no-build --logger "console;verbosity=normal"
echo; echo "== rc final: $RC"
exit $RC
