#!/bin/bash
# preparar-base.sh · trae ID-1 tal como quedó en una revisión del repositorio, sin copiarla al repositorio.
# Uso (desde esta carpeta):  bash preparar-base.sh [revisión]
#
# EJ-N12.I no reescribe la aplicación: parte de ID-1 en una revisión fija y le suma lo de esta carpeta.
# La revisión sale de git (git archive), no de la carpeta Integracion/ del clon, que puede estar cambiando.
# Lo que se extrae queda en base/, que no se versiona (.gitignore): se vuelve a armar con este guion.
#
# Se extraen la carpeta de ID-1 y el único archivo de otro ejemplo que su compose.yaml monta por ruta relativa
# (las zonas y rutas de EJ-N2.12). Así, dentro de base/, las rutas de ID-1 valen igual que en el repositorio.
set -euo pipefail
REV=${1:-95c5fdd}
AQUI=$(cd "$(dirname "$0")" && pwd)
RAIZ=$(git -C "$AQUI" rev-parse --show-toplevel)

rm -rf "$AQUI/base"
mkdir -p "$AQUI/base"
git -C "$RAIZ" archive "$REV" \
    Integracion/ID-1-Compromiso-Desde-Cero \
    Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql \
  | tar -x -C "$AQUI/base"

echo "ID-1 en $(git -C "$RAIZ" rev-parse --short "$REV"), extraída en base/:"
(cd "$AQUI/base" && find . -type f | sort)
