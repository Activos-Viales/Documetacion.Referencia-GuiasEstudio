#!/bin/bash
# La corrida en navegador de EJ-N12.26, dentro de mcr.microsoft.com/playwright:v1.62.1-noble.
# /trabajo = la carpeta de trabajo: el panel publicado (pub/panel), el runtime copiado del SDK (pub/dotnet),
# estos dos guiones y la salida.
set -u
exec > /trabajo/navegador.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ node --version"; node --version
echo "\$ ls /ms-playwright"; ls /ms-playwright
echo "\$ head -2 /etc/os-release"; head -2 /etc/os-release
echo "\$ /trabajo/pub/dotnet/dotnet --list-runtimes"; /trabajo/pub/dotnet/dotnet --list-runtimes
mkdir -p /tmp/pw && cd /tmp/pw
if node -e "require.resolve('playwright-core')" 2>/dev/null; then echo "playwright-core ya está en la imagen"; else
  echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"; npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3; fi
cp /trabajo/navegador.mjs /tmp/pw/
mkdir -p /trabajo/capturas
echo "\$ node navegador.mjs"
DOTNET=/trabajo/pub/dotnet/dotnet PUB=/trabajo/pub/panel OUT=/trabajo node /tmp/pw/navegador.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
