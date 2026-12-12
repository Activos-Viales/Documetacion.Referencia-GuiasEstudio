#!/bin/bash
# La corrida de EJ-N12.26 dentro de mcr.microsoft.com/dotnet/sdk:10.0.403.
# /repo = el repo, en sólo lectura; /trabajo = la salida. Se trabaja sobre una copia en /tmp/repo: la raíz
# (global.json y Directory.Packages.props), EJ-N4.20 (Contracts y la biblioteca de componentes), EJ-N12.20, EJ-N12.25 y este ejemplo.
set -u
exec > /trabajo/sdk.txt 2>&1
export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 HOME=/tmp
paso(){ echo; echo "################ $*"; }
copiar(){ mkdir -p "/tmp/repo/$1"; tar -C "/repo/$1" --exclude=bin --exclude=obj -cf - . | tar -C "/tmp/repo/$1" -xf -; }
echo "inicio: $(date -u +%FT%TZ)"
mkdir -p /tmp/repo && cp /repo/global.json /repo/Directory.Packages.props /tmp/repo/
copiar Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
copiar Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor   # el csproj del panel referencia la raíz de IA de EJ-N12.25
copiar Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores   # (Consola:Redaccion=modelo); sin modelo no se usa, pero se compila
copiar Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel
E=/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel
cd $E

paso "1. dotnet --version"
dotnet --version

paso "2. dotnet build EJ-N12.26-Consola-Panel.slnx"
dotnet build EJ-N12.26-Consola-Panel.slnx 2>&1 | grep -v '^\s*$' | tail -n 40; echo "[rc=${PIPESTATUS[0]}]"

paso "3. dotnet test EJ-N12.26-Consola-Panel.slnx (con la salida de cada prueba)"
dotnet test EJ-N12.26-Consola-Panel.slnx --no-build --logger "console;verbosity=detailed" 2>&1 | grep -v '^\s*$'; echo "[rc=${PIPESTATUS[0]}]"

paso "4. Lo que cambió en el panel: diff -ru contra el de EJ-N4.20"
diff -ru /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel src/EJ-N12.26.Tramos.Panel; echo "[rc=$?]"

paso "5. Lo que la consola no tiene: almacenamiento del navegador, HTML crudo, formularios"
grep -rnE 'localStorage|sessionStorage|MarkupString|<form|EditForm' src/EJ-N12.26.Consola; echo "[rc=$? (1 = no hay)]"
echo "\$ grep -c 'z-index' src/EJ-N12.26.Consola/wwwroot/consola.css; grep -n 'z-index' …"
grep -n 'z-index' src/EJ-N12.26.Consola/wwwroot/consola.css

paso "6. Falla provocada 1: el texto de la respuesta como HTML crudo (MarkupString)"
cp src/EJ-N12.26.Consola/TarjetaDeRespuesta.razor /tmp/tarjeta.bak
sed -i 's|data-texto>@Turno.Texto</p>|data-texto>@((MarkupString)Turno.Texto)</p>|' src/EJ-N12.26.Consola/TarjetaDeRespuesta.razor
grep -n 'MarkupString' src/EJ-N12.26.Consola/TarjetaDeRespuesta.razor
dotnet test tests/EJ-N12.26.Consola.Tests 2>&1 | grep -E 'Failed |Passed!|Failed!|Expected|But was|error' | head -n 20; echo "[rc=${PIPESTATUS[0]}]"
cp /tmp/tarjeta.bak src/EJ-N12.26.Consola/TarjetaDeRespuesta.razor

paso "7. Falla provocada 2: al detener, queda lo provisional en lugar de la respuesta fija"
cp src/EJ-N12.26.Consola/ConversacionDeLaConsola.cs /tmp/conversacion.bak
perl -0pi -e 's/turno\.Texto = respuesta\.Texto;\n(\s*)turno\.Origen = Origen\.RespuestaFija;/turno.Texto = texto.ToString();\n$1turno.Origen = Origen.RespuestaFija;/' src/EJ-N12.26.Consola/ConversacionDeLaConsola.cs
grep -n 'turno.Texto = texto.ToString();' src/EJ-N12.26.Consola/ConversacionDeLaConsola.cs
dotnet test tests/EJ-N12.26.Consola.Tests 2>&1 | grep -E 'Failed |Passed!|Failed!|Expected|But was|error' | head -n 20; echo "[rc=${PIPESTATUS[0]}]"
cp /tmp/conversacion.bak src/EJ-N12.26.Consola/ConversacionDeLaConsola.cs

paso "8. Estado final: build y pruebas"
dotnet test EJ-N12.26-Consola-Panel.slnx 2>&1 | grep -E 'Passed!|Failed!|error|warn' ; echo "[rc=${PIPESTATUS[0]}]"

paso "9. dotnet publish del panel y el runtime para el navegador"
dotnet publish src/EJ-N12.26.Tramos.Panel -c Release -o /trabajo/pub/panel 2>&1 | tail -n 3; echo "[rc=${PIPESTATUS[0]}]"
mkdir -p /trabajo/pub/dotnet && cp -r /usr/share/dotnet/dotnet /usr/share/dotnet/host /usr/share/dotnet/shared /trabajo/pub/dotnet/
/trabajo/pub/dotnet/dotnet --list-runtimes

paso "10. La copia de trabajo y el original, iguales (salvo bin y obj)"
diff -r -x bin -x obj /repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel $E; echo "[rc=$?]"
echo "fin: $(date -u +%FT%TZ)"
