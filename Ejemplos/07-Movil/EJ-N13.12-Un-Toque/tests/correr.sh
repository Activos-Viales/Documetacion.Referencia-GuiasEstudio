#!/usr/bin/env bash
# EJ-N13.12 · Un toque crea el hallazgo: el contenido en Chromium con el puente simulado y el cuerpo contra EJ-N13.14.
#
#   tests/correr.sh <clon de UICascaron en v0.5.3> <carpeta de la app generada> [raíz de este repositorio]
#
# Sólo Docker. FC_DOCKER (opcional) son opciones extra para cada docker run; FC_PREFIJO, el prefijo de los nombres.
set -euo pipefail
AQUI="$(cd "$(dirname "$0")/.." && pwd)"
UIC="$(cd "$1" && pwd)"; APP="$(cd "$2" && pwd)"; REPO="$(cd "${3:-$AQUI/../../..}" && pwd)"
N="$(basename "$APP")"; P="${FC_PREFIJO:-fc-demo}"; NPM="${FC_NPM:-fc-npm}"
SALIDA="$APP/salida-navegador/resultado"; mkdir -p "$SALIDA"
PLAYWRIGHT="mcr.microsoft.com/playwright:v1.62.1-noble"; SDK="mcr.microsoft.com/dotnet/sdk:10.0.403"

echo "== 1. La pantalla y la acción, en la app"
cp "$AQUI/src/Hallazgo.razor" "$APP/src/$N.Content/Pages/Hallazgo.razor"
cp "$AQUI/src/AccionesDeLaApp.cs" "$APP/src/$N.Shell/Hosting/AccionesDeLaApp.cs"

echo "== 2. Publicar el contenido"
(cd "$APP" && scripts/contenedor.sh dotnet publish "src/$N.Content" -c Release -o salida-navegador/publicado 2>&1 \
  | grep -E 'Advertencia|Errores|error|->' || true)
[ -f "$APP/salida-navegador/publicado/wwwroot/index.html" ] || { echo "no se publicó el contenido" >&2; exit 1; }

echo "== 3. El recorrido en Chromium, con el puente simulado"
docker volume inspect "$NPM" >/dev/null 2>&1 || { docker volume create "$NPM" >/dev/null
  docker run --rm ${FC_DOCKER:-} -v "$NPM":/npm "$PLAYWRIGHT" chown "$(id -u):$(id -g)" /npm; }
docker run --rm ${FC_DOCKER:-} --name "$P-navegador" --ipc=host -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -e PLAYWRIGHT_BROWSERS_PATH=/ms-playwright -e PLAYWRIGHT_CORE=/npm/node_modules/playwright-core \
  -e SIM=/sim/puente-simulado.js -e RAIZ=/app/publicado/wwwroot -e SALIDA=/salida \
  -v "$NPM":/npm -v "$UIC/Demo/src/UICascaron.Content/Testing":/sim:ro -v "$AQUI/tests":/pruebas:ro \
  -v "$APP/salida-navegador":/app:ro -v "$SALIDA":/salida "$PLAYWRIGHT" bash -c '
    [ -d /npm/node_modules/playwright-core ] || npm install --silent --ignore-scripts --prefix /npm playwright-core@1.62.1
    node /pruebas/recorrido.mjs'

echo "== 4. El cuerpo contra el receptor de EJ-N13.14"
cat "$SALIDA/cuerpo.json"
docker run --rm ${FC_DOCKER:-} --name "$P-receptor" -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -v "$REPO":/repo -v "$SALIDA":/salida:ro -w /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor \
  "$SDK" bash -c '
    TOKEN=$(dotnet user-jwts create --name agente.norte --output token 2>/dev/null)
    dotnet run --launch-profile http > /tmp/receptor.log 2>&1 &
    for i in $(seq 1 90); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done
    CLAVE=$(sed -n "s/.*\"claveIdempotencia\": \"\([^\"]*\)\".*/\1/p" /salida/cuerpo.json)
    for vez in primera segunda; do
      echo "-- POST /acciones/hallazgos.alta ($vez)"
      curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $TOKEN" \
        -H "Content-Type: application/json" -H "Idempotency-Key: $CLAVE" -d @/salida/cuerpo.json | sed -n "1p;\$p"; echo
    done
    echo "-- GET /envios"; curl -s http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"; echo'
