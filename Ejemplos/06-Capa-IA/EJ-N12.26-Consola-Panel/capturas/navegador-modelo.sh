#!/bin/bash
# La corrida con modelo de EJ-N12.26 en el navegador, dentro de mcr.microsoft.com/playwright:v1.62.1-noble, en la red
# del servidor Ollama local. /trabajo = el panel publicado (pub/panel), el runtime (pub/dotnet), este guion,
# navegador-modelo.mjs y la salida. IA__Endpoint e IA__Modelo llegan por variable de entorno.
set -u
exec > /trabajo/navegador-modelo.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ node --version"; node --version
echo "IA__Endpoint=$IA__Endpoint IA__Modelo=$IA__Modelo"
mkdir -p /tmp/pw && cd /tmp/pw
echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"; npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3
cp /trabajo/navegador-modelo.mjs /tmp/pw/
mkdir -p /trabajo/capturas
echo "\$ node navegador-modelo.mjs"
DOTNET=/trabajo/pub/dotnet/dotnet PUB=/trabajo/pub/panel OUT=/trabajo node /tmp/pw/navegador-modelo.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
