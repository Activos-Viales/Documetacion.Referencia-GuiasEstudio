#!/usr/bin/env bash
# EJ-N6.3 · Arma el repositorio del caso en una carpeta nueva y le da su primera historia:
# el commit inicial (Ana), una rama corta que agrega una dependencia con su aviso de terceros (Bruno)
# y la integración de esa rama (Carla). Pide git y el SDK de .NET que fija global.json.
# Uso, desde la raíz del repo de guías: bash Ejemplos/Complementos/Entorno/EJ-N6.3/demostrar.sh [carpeta-destino]
set -uo pipefail
EJ=$(cd "$(dirname "$0")" && pwd)
RAIZ=$(cd "$EJ/../../../.." && pwd)
DEST=${1:-/tmp/caso-ej-n6-3}
RAMA=feature/2-acceso-postgresql

paso() { printf '\n### %s\n\n' "$*"; }
corre() { printf '$ %s\n' "$*"; "$@"; printf '[rc=%s]\n' "$?"; }
como() {  # como <nombre> <correo> <orden de git...>: la orden queda a nombre de esa persona
  local n=$1 c=$2; shift 2
  printf '$ git %s   # como %s\n' "$*" "$n"
  git -c user.name="$n" -c user.email="$c" "$@"; printf '[rc=%s]\n' "$?"
}
ANA=("Ana Gómez" ana.gomez@example.com)
BRUNO=("Bruno Díaz" bruno.diaz@example.com)
CARLA=("Carla Ruiz" carla.ruiz@example.com)

paso "Herramientas"
corre git --version
rm -rf "$DEST" && mkdir -p "$DEST"
cp -r "$EJ/repo/." "$DEST/"
cp "$RAIZ/global.json" "$RAIZ/Directory.Packages.props" "$DEST/"
cd "$DEST" || exit 1
corre dotnet --version

paso "1. El repositorio y el commit inicial (Ana)"
corre git init -b main
corre git add .
corre git status --short
como "${ANA[@]}" commit -q -m "Repositorio del caso: licencia, autores, avisos de terceros, .gitignore y .env.example"

paso "2. El .env local y lo que no entra"
corre cp .env.example .env
corre sed -i 's/^POSTGRES_PASSWORD=$/POSTGRES_PASSWORD=clave-local-de-prueba/' .env
corre dotnet build src/Viales.Consola -nologo -v q
echo '$ dotnet run --project src/Viales.Consola --no-build   # sin cargar .env'
dotnet run --project src/Viales.Consola --no-build; echo "[rc=$?]"
echo '$ (set -a; . ./.env; set +a; dotnet run --project src/Viales.Consola --no-build)   # con .env cargado'
(set -a; . ./.env; set +a; dotnet run --project src/Viales.Consola --no-build); echo "[rc=$?]"
corre git status --short --ignored
corre git check-ignore -v .env src/Viales.Consola/bin src/Viales.Consola/obj
echo "# Falla provocada: intentar versionar el .env"
corre git add .env
corre git status --short

paso "3. La rama corta (Bruno): agrega el proveedor de PostgreSQL y su aviso"
corre git switch -c "$RAMA"
corre git apply "$EJ/cambios/0001-acceso-postgresql.patch"
corre git diff --stat
corre dotnet build src/Viales.Consola -nologo -v q
corre dotnet list src/Viales.Consola package --include-transitive
echo "# La licencia que declara cada paquete (su .nuspec, en la caché de NuGet)"
dotnet list src/Viales.Consola package --include-transitive 2>/dev/null | awk '$1==">"{print $2, $NF}' |
while read -r id ver; do
  nuspec=$(ls "$HOME/.nuget/packages/${id,,}/$ver/"*.nuspec 2>/dev/null | head -1)
  printf '%s %s  ' "$id" "$ver"; grep -o '<license[^>]*>[^<]*</license>' "$nuspec" || echo "(sin <license>)"
done
corre git add -A
como "${BRUNO[@]}" commit -q -m "Agrega el proveedor de PostgreSQL y su aviso de terceros"
corre git log --oneline main.."$RAMA"

paso "4. La integración (Carla revisa e integra)"
echo "# En GitHub, este paso es el pull request revisado y su merge: se captura con la publicación."
corre git switch main
como "${CARLA[@]}" merge --no-ff "$RAMA" -m "Integra $RAMA (revisó Carla Ruiz)"
corre git branch -d "$RAMA"

paso "5. La historia: quién cambió qué"
corre git log --graph --format='%h %an  %s'
corre git log --format='%h %an <%ae>  %s' -- THIRD-PARTY-NOTICES.md
corre git blame --date=short THIRD-PARTY-NOTICES.md
corre git status --short --ignored
