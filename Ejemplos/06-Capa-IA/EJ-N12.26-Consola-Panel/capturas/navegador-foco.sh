#!/bin/bash
# El foco de EJ-N12.26 cuando el control que lo tenía sale de la página, dentro de
# mcr.microsoft.com/playwright:v1.62.1-noble. /trabajo = el panel publicado (pub/panel), el runtime copiado del SDK
# (pub/dotnet), este guion, navegador-foco.mjs y la salida.
set -u
exec > /trabajo/navegador-foco.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ node --version"; node --version
mkdir -p /tmp/pw && cd /tmp/pw
echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"; npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3
cp /trabajo/navegador-foco.mjs /tmp/pw/
echo "\$ node navegador-foco.mjs"
DOTNET=/trabajo/pub/dotnet/dotnet PUB=/trabajo/pub/panel OUT=/trabajo node /tmp/pw/navegador-foco.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
