#!/bin/bash
# La corrida con modelo de EJ-N12.26, parte 1, dentro de mcr.microsoft.com/dotnet/sdk:10.0.403: compila con el
# adaptador de EJ-N12.25, repite las pruebas de componente y publica el panel para el navegador. No llama al modelo.
# /repo = el repo, en sólo lectura; /trabajo = la salida. Se trabaja sobre una copia en /tmp/repo.
set -u
exec > /trabajo/sdk-modelo.txt 2>&1
export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 HOME=/tmp
paso(){ echo; echo "################ $*"; }
copiar(){ mkdir -p "/tmp/repo/$1"; tar -C "/repo/$1" --exclude=bin --exclude=obj -cf - . | tar -C "/tmp/repo/$1" -xf -; }
echo "inicio: $(date -u +%FT%TZ)"
mkdir -p /tmp/repo && cp /repo/global.json /repo/Directory.Packages.props /tmp/repo/
copiar Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos
copiar Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor
copiar Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores
copiar Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel
E=/tmp/repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel
cd $E

paso "1. dotnet --version"
dotnet --version

paso "2. Lo que se suma para la corrida con modelo (Program.cs y el csproj del panel)"
grep -n 'Proveedores\|redaccion == "modelo"\|RaizDeIA' src/EJ-N12.26.Tramos.Panel/Program.cs src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj

paso "3. dotnet build EJ-N12.26-Consola-Panel.slnx"
dotnet build EJ-N12.26-Consola-Panel.slnx 2>&1 | grep -v '^\s*$' | tail -n 40; echo "[rc=${PIPESTATUS[0]}]"

paso "4. dotnet test EJ-N12.26-Consola-Panel.slnx (las pruebas sin modelo, otra vez)"
dotnet test EJ-N12.26-Consola-Panel.slnx --no-build 2>&1 | grep -E 'Passed!|Failed!|error|warn'; echo "[rc=${PIPESTATUS[0]}]"

paso "5. dotnet publish del panel y el runtime para el navegador"
dotnet publish src/EJ-N12.26.Tramos.Panel -c Release -o /trabajo/pub/panel 2>&1 | tail -n 3; echo "[rc=${PIPESTATUS[0]}]"
ls /trabajo/pub/panel | grep -E '^(Tramos|Consola|OllamaSharp|Microsoft.Extensions.AI)[^/]*\.dll$'
mkdir -p /trabajo/pub/dotnet && cp -r /usr/share/dotnet/dotnet /usr/share/dotnet/host /usr/share/dotnet/shared /trabajo/pub/dotnet/
/trabajo/pub/dotnet/dotnet --list-runtimes

paso "6. La copia de trabajo y el original, iguales (salvo bin y obj)"
diff -r -x bin -x obj /repo/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel $E; echo "[rc=$?]"
echo "fin: $(date -u +%FT%TZ)"
