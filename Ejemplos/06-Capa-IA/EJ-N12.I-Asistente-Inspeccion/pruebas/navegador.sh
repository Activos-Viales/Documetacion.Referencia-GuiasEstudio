#!/bin/bash
# La corrida en navegador de EJ-N12.I, dentro de mcr.microsoft.com/playwright:v1.62.1-noble, en la red del equipo
# (--network host) para llegar al panel y a la API publicados en 127.0.0.1. /trabajo = la carpeta del ejemplo.
# Uso: bash /trabajo/pruebas/navegador.sh [puerto-api] [puerto-panel]
set -u
mkdir -p /trabajo/capturas
exec > /trabajo/capturas/navegador.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ node --version"; node --version
echo "\$ ls /ms-playwright"; ls /ms-playwright
mkdir -p /tmp/pw && cd /tmp/pw
echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"
npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3
cp /trabajo/pruebas/navegador.mjs /tmp/pw/
echo "\$ node navegador.mjs"
API=http://127.0.0.1:${1:-8080} PANEL=http://127.0.0.1:${2:-8081} OUT=/trabajo node /tmp/pw/navegador.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
