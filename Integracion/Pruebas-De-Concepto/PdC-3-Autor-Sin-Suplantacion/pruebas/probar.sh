#!/bin/bash
# probar.sh · PdC-3, autor sin suplantación. Corre dentro del servicio «integracion» de ID-1 (el SDK, con la base del
# sistema de ID-1 al lado y la variable ConnectionStrings__TramosPruebas, de la cuenta de administración), con el
# sistema de ID-1 en I4 levantado. Desde Integracion/ID-1-Compromiso-Desde-Cero:
#   docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion \
#     bash /repo/Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/pruebas/probar.sh
# Tres corridas de la misma solución:
#   1. el modelo malo (la API toma el autor del cuerpo) con las cuatro pruebas del autor de ID-1: tienen que fallar;
#   2. la prueba débil («el autor no está vacío») contra el mismo modelo malo: pasa, y por eso no alcanza;
#   3. la API de ID-1 tal cual, con las cuatro pruebas del autor y el nivel 1 con un autor falso: tienen que pasar.
# Copia a /tmp lo que usa, sin bin/ ni obj/, y compila ahí: el repositorio no se toca. Sale con 0 sólo si la 1 falla
# en sus cuatro pruebas y la 2 y la 3 pasan.
set -uo pipefail
PDC=Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion
ID1=Integracion/ID-1-Compromiso-Desde-Cero
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo \
  Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion "$ID1/src" "$ID1/tests/ID-1.Tramos.WebAPI.Tests/Api" \
  "$ID1/Directory.Build.props" "$PDC" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$PDC"
echo "\$ dotnet build PdC-3-Autor-Sin-Suplantacion.slnx"
dotnet build PdC-3-Autor-Sin-Suplantacion.slnx -nologo -v q || exit 1
correr() { # correr <filtro>
  echo; echo "\$ dotnet test PdC-3-Autor-Sin-Suplantacion.slnx --no-build --filter \"$1\" --logger \"console;verbosity=normal\""
  dotnet test PdC-3-Autor-Sin-Suplantacion.slnx --no-build -nologo --filter "$1" --logger "console;verbosity=normal" \
    > /tmp/corrida.txt 2>&1
  local rc=$?
  grep -E '^\s+(Passed|Failed) |^\s+(Expected|But was|autor|pidió|Tramos |Bacheos )|Assert\.That|Passed!|Failed!|^\s+Error Message' /tmp/corrida.txt \
    | grep -v '^\s*at ' || true
  return $rc
}
echo; echo "=== 1. El modelo malo: la API toma el autor del cuerpo (se espera rojo)"
correr "FullyQualifiedName~ElModeloMalo"; R1=$?
ROJAS=$(grep -cE '^\s+Failed ' /tmp/corrida.txt)
echo "pruebas en rojo: $ROJAS de 4"
echo; echo "=== 2. La prueba débil, «el autor no está vacío», contra el mismo modelo malo (pasa: no alcanza)"
correr "FullyQualifiedName~LaPruebaDebilContraElModeloMalo"; R2=$?
echo; echo "=== 3. La API de ID-1 tal cual, y el nivel 1 con un autor falso (se espera verde)"
correr "FullyQualifiedName~ElModeloBueno|FullyQualifiedName~ElNivel1ConAutorFalso"; R3=$?
echo
echo "resultado: 1 → código $R1 y $ROJAS en rojo (se esperan 4); 2 → código $R2 (se espera 0); 3 → código $R3 (se espera 0)"
[ "$R1" != 0 ] && [ "$ROJAS" = 4 ] && [ "$R2" = 0 ] && [ "$R3" = 0 ]
