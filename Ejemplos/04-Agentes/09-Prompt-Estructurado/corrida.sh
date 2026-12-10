#!/bin/sh
# EJ-N11.17 · Las tres corridas, una tras otra. Cada orden se imprime con «$»
# y termina con su código de salida. Ninguna usa un modelo.
cd "$(dirname "$0")"
date -u +"inicio: %Y-%m-%d %H:%M:%S UTC"
python --version

correr() {
  echo
  linea="\$"
  for a in "$@"; do
    case "$a" in *" "*) linea="$linea '$a'" ;; *) linea="$linea $a" ;; esac
  done
  echo "$linea"
  "$@"
  echo "[rc=$?]"
}

# 1. La persona lo invoca con los dos argumentos; el tramo lleva espacios, va entre comillas.
correr python cliente_guionado.py prompts/resumir-inspeccion.md \
  --argumentos '"Ruta 12 km 30" 2026-11-30'

# 2. Falla provocada: falta la fecha.
correr python cliente_guionado.py prompts/resumir-inspeccion.md \
  --argumentos '"Ruta 12 km 30"'

# 3. Quién puede invocarlo: el modelo, con disable-model-invocation: true.
correr python cliente_guionado.py prompts/resumir-inspeccion.md --quien modelo \
  --argumentos '"Ruta 12 km 30" 2026-11-30'

echo
date -u +"fin: %Y-%m-%d %H:%M:%S UTC"
