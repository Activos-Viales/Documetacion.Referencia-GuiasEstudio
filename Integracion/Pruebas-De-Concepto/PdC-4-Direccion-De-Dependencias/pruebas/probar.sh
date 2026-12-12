#!/bin/bash
# probar.sh · la prueba de concepto de la dirección de dependencias, dentro del contenedor del SDK.
# El repositorio va en /repo, de sólo lectura. Desde la raíz del clon:
#   docker run --rm -v "$PWD":/repo:ro --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 \
#     bash /repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/pruebas/probar.sh
# Copia a /tmp lo que usa, sin bin/ ni obj/: las referencias prohibidas se agregan en la copia, nunca en el repositorio.
# Sale con 0 sólo si cada paso dio lo esperado: verde, rojo donde tiene que ser rojo, y verde otra vez.
# El caso es el del incremento I2 (EJ-N4.20). Las pruebas que piden la base o la API (categorías Base y Api) no corren:
# esta prueba de concepto no levanta ninguna de las dos.
set -uo pipefail
PDC=Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias
EJ=Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
SLN=PdC-4-Direccion-De-Dependencias.slnx
mkdir -p /tmp/repo
cd /repo
cp global.json Directory.Packages.props /tmp/repo/
tar -cf - --exclude=bin --exclude=obj "$EJ" "$PDC" | tar -C /tmp/repo -xf -
cd "/tmp/repo/$PDC"
SRC=../../../$EJ/src
PANEL=$SRC/EJ-N4.20.Tramos.Panel
CONTRACTS=$SRC/EJ-N4.20.Tramos.Contracts
APP=$SRC/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
UTILES=$SRC/Utiles
NO_ESPERADOS=0

# orden <rc esperado> <comando…>: muestra la orden, la corre, muestra su código de salida y lo compara.
orden() {
  local esperado=$1; shift
  echo; echo "\$ $*"
  "$@"; local rc=$?
  if [ "$rc" = "$esperado" ]; then echo "[rc $rc, el esperado]"; else echo "[rc $rc; se esperaba $esperado]"; NO_ESPERADOS=$((NO_ESPERADOS + 1)); fi
}
probar() { orden "$1" dotnet test "$SLN" --no-build -nologo --filter "Category!=Base&Category!=Api" --logger "console;verbosity=normal"; }
paso() { echo; echo "=== $* ==="; }

paso "0. El SDK"
orden 0 dotnet --version

paso "1. Verde: las pruebas de cada capa y la del panel"
orden 0 dotnet build "$SLN" -nologo -v q
probar 0
orden 0 dotnet list "$PANEL" reference

paso "2. Rojo: el panel referencia Application y la usa"
orden 0 dotnet add "$PANEL" reference "$APP"
cat > "$PANEL/Atajo.cs" <<'CS'
namespace Tramos.Panel;

// Falla provocada: el panel llama a Application en su propio proceso, salteando la API.
public static class Atajo
{
    public static Type Capa => typeof(Tramos.Application.Capa);
}
CS
orden 0 cat "$PANEL/Atajo.cs"
orden 0 dotnet build "$SLN" -nologo -v q
probar 1

paso "3. Rojo: la misma referencia, sin usarla todavía"
orden 0 rm "$PANEL/Atajo.cs"
orden 0 dotnet list "$PANEL" reference
orden 0 dotnet build "$SLN" -nologo -v q
probar 1

paso "4. Rojo: el panel no referencia Application, pero Contracts sí"
orden 0 dotnet remove "$PANEL" reference "$APP"
orden 0 dotnet add "$CONTRACTS" reference "$APP"
orden 0 dotnet list "$PANEL" reference
orden 0 dotnet build "$SLN" -nologo -v q
probar 1

paso "5. Rojo: el panel referencia y usa un proyecto nuevo, que no es una capa ni empieza con Tramos."
orden 0 dotnet remove "$CONTRACTS" reference "$APP"
mkdir -p "$UTILES"
cat > "$UTILES/Utiles.csproj" <<'XML'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
XML
cat > "$UTILES/Atajos.cs" <<'CS'
namespace Utiles;

// Falla provocada: un proyecto que nadie sumó a la lista de lo permitido. Hoy no hace nada; mañana puede leer la base.
public static class Atajos
{
    public static string Nombre() => "Utiles";
}
CS
orden 0 dotnet add "$PANEL" reference "$UTILES/Utiles.csproj"
cat > "$PANEL/Atajo.cs" <<'CS'
namespace Tramos.Panel;

// Falla provocada: el panel usa el proyecto nuevo.
public static class Atajo
{
    public static Type Proyecto => typeof(Utiles.Atajos);
}
CS
orden 0 cat "$PANEL/Atajo.cs"
orden 0 dotnet list "$PANEL" reference
orden 0 dotnet build "$SLN" -nologo -v q
probar 1

paso "6. De vuelta al original: verde"
orden 0 rm "$PANEL/Atajo.cs"
orden 0 dotnet remove "$PANEL" reference "$UTILES/Utiles.csproj"
orden 0 dotnet list "$PANEL" reference
orden 0 dotnet build "$SLN" -nologo -v q
probar 0

echo
if [ "$NO_ESPERADOS" = 0 ]; then echo "Todos los pasos dieron lo esperado."; exit 0
else echo "$NO_ESPERADOS pasos no dieron lo esperado."; exit 1; fi
