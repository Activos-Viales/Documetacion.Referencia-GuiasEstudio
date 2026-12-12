#!/bin/bash
# La corrida en navegador de EJ-N4.19 y EJ-N4.4.
# Dentro de mcr.microsoft.com/playwright:v1.62.1-noble; /g7 = scripts, paneles publicados y salida.
set -u
exec > /g7/out/nav.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ node --version"; node --version
echo "\$ ls /ms-playwright"; ls /ms-playwright
echo "\$ head -2 /etc/os-release"; head -2 /etc/os-release
# ICU: el panel formatea con es-AR. Si la imagen no trae libicu, se usa la copiada del SDK.
if ls /usr/lib/x86_64-linux-gnu/libicuuc.so.* >/dev/null 2>&1; then
  echo "ICU del sistema: $(ls /usr/lib/x86_64-linux-gnu/libicuuc.so.* | head -1)"
else
  echo "ICU: sin libicu en la imagen; se usa la del SDK"; export LD_LIBRARY_PATH=/g7/out/pub/icu
fi
echo "\$ /g7/out/pub/dotnet/dotnet --list-runtimes"; /g7/out/pub/dotnet/dotnet --list-runtimes
mkdir -p /tmp/pw && cd /tmp/pw
if node -e "require.resolve('playwright-core')" 2>/dev/null; then echo "playwright-core ya está en la imagen"; else
  echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"; npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3; fi
cp /g7/navegador.mjs /tmp/pw/
mkdir -p /g7/out/capturas
echo "\$ node navegador.mjs"
DOTNET=/g7/out/pub/dotnet/dotnet OUT=/g7/out node /tmp/pw/navegador.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
