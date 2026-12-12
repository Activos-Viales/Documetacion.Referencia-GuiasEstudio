# comun.sh: lo cargan los guiones 1, 2 y 3, que corren dentro de un contenedor del SDK
# (mcr.microsoft.com/dotnet/sdk:10.0.403) en la red del contenedor de su base: la ven en localhost:5432.
# El repositorio llega montado en /repo, en sólo lectura.
set -uo pipefail
export DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
EJ=Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar
P="--project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI"
API=http://127.0.0.1:5080

paso() { printf '\n### %s\n' "$*"; }

# orden '<línea de shell>': la muestra como se escribe, la corre y muestra su código de salida.
orden() { local rc; printf '$ %s\n' "$1"; bash -c "$1" 2>&1; rc=$?; echo "[rc=$rc]"; return 0; }

# La «otra computadora» recibe el repositorio como lo traería un clon: sin bin/, sin obj/ y sin paquetes
# descargados (HOME=/tmp está vacío). Se copia a /tmp/maquina y se trabaja ahí.
clonar() {
  rm -rf /tmp/maquina; mkdir -p /tmp/maquina/Ejemplos/01-Clean
  cp /repo/global.json /repo/Directory.Packages.props /tmp/maquina/
  cp -r /repo/.config /tmp/maquina/
  cp -r "/repo/$EJ" /tmp/maquina/Ejemplos/01-Clean/
  find /tmp/maquina -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
  cd "/tmp/maquina/$EJ"
}

# Levanta la API en segundo plano y espera a que responda (hasta 60 s); si el proceso muere antes, lo dice.
levantar_api() {
  printf '$ dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls %s &\n' "$API"
  dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls "$API" > /tmp/api.log 2>&1 &
  APIPID=$!
  for _ in $(seq 60); do
    curl -s -o /dev/null "$API/capas" && { echo "(la API responde en $API)"; return 0; }
    kill -0 "$APIPID" 2>/dev/null || { echo "(la API terminó al arrancar)"; cat /tmp/api.log; return 1; }
    sleep 1
  done
  echo "(la API no respondió en 60 s)"; return 1
}
parar_api() { kill "$APIPID" 2>/dev/null; wait "$APIPID" 2>/dev/null; echo "(API parada)"; }

# pedido '<curl …>': muestra la orden y la respuesta con su código HTTP.
pedido() { printf '$ %s\n' "$1"; bash -c "$1 -s -w '\n(HTTP %{http_code})\n'" 2>&1; }
