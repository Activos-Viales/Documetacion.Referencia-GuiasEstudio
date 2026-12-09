#!/bin/bash
# EJ-N5.11 · El sistema bajo prueba, dentro del contenedor «sistema» (mcr.microsoft.com/dotnet/sdk:10.0.403).
# El repositorio llega en /repo, de sólo lectura; se compila sobre una copia en /tmp/w, con la raíz (global.json y
# Directory.Packages.props), EJ-N4.10 y esta carpeta, sin bin/ ni obj/.
#   bash sistema.sh arrancar     compila, siembra la base, levanta la API (127.0.0.1:5071) y el panel (0.0.0.0:5081)
#   bash sistema.sh probar       corre los casos E2E contra el panel y el navegador del compose
#   bash sistema.sh apagar-api   para la API: el panel queda solo (la falla provocada)
set -euo pipefail
W=/tmp/w
EJ=$W/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo
N410=$W/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo

copiar() {
  mkdir -p "$W"
  (cd /repo && tar -c --exclude=bin --exclude=obj global.json Directory.Packages.props \
     Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo) | tar -x -C "$W"
}

# La semilla borra la base «tramos», la migra y la siembra: corre antes de levantar la API.
sembrar() {
  ConnectionStrings__Tramos="$BASE;Database=tramos" \
    dotnet "$N410/tests/EJ-N4.10.Tramos.Semilla/bin/Debug/net10.0/Tramos.Semilla.dll" 2>&1 | grep -v '^warn\|^info\|^      '
}

# Cada servicio corre su dll, desde la carpeta de su proyecto (la raíz del contenido) y como Development, igual que
# «dotnet run»; así el número de proceso que queda anotado es el del servicio, y se lo puede parar.
servicio() {  # $1 = carpeta del proyecto, $2 = dll, $3 = dirección, $4 = registro
  cd "$1"
  ASPNETCORE_ENVIRONMENT=Development ConnectionStrings__Tramos="$BASE;Database=tramos" \
    nohup dotnet "bin/Debug/net10.0/$2" --urls "$3" > "$4" 2>&1 &
  echo $! > "$4.pid"
  cd - > /dev/null
}

case "${1:-arrancar}" in
  arrancar)
    echo "\$ dotnet --version"; dotnet --version
    copiar
    cd "$EJ"
    echo "\$ dotnet build EJ-N5.11-E2E-Alta-Tramo.slnx"
    dotnet build EJ-N5.11-E2E-Alta-Tramo.slnx -v q -nologo -clp:NoSummary
    echo "\$ (semilla)"; sembrar
    servicio "$N410/src/EJ-N4.10.Tramos.WebAPI" Tramos.WebAPI.dll http://127.0.0.1:5071 /tmp/api.log
    servicio "$N410/src/EJ-N4.10.Tramos.Panel" Tramos.Panel.dll http://0.0.0.0:5081 /tmp/panel.log
    until curl -sf -o /dev/null http://127.0.0.1:5071/capas && curl -sf -o /dev/null http://127.0.0.1:5081/tramos/nuevo; do sleep 1; done
    echo "listo: la API en 127.0.0.1:5071 y el panel en 0.0.0.0:5081 ($(date -u +%FT%TZ))"
    # El contenedor queda vivo mientras viva el panel.
    wait_pid=$(cat /tmp/panel.log.pid); while kill -0 "$wait_pid" 2>/dev/null; do sleep 5; done
    ;;
  probar)
    cd "$EJ"
    dotnet test tests/EJ-N5.11.Tramos.E2E --no-build --filter "Category=E2E" --logger "console;verbosity=normal"
    ;;
  apagar-api)
    api=$(cat /tmp/api.log.pid); kill "$api"
    while kill -0 "$api" 2>/dev/null; do sleep 1; done          # espera a que termine de cerrarse
    curl -s -o /dev/null -w "la API responde: %{http_code}\n" http://127.0.0.1:5071/capas || true
    ;;
  *) echo "uso: bash sistema.sh arrancar|probar|apagar-api" >&2; exit 2 ;;
esac
