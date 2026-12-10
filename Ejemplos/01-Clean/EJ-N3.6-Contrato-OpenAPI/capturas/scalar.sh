#!/bin/bash
# Scalar de EJ-N3.6 en Chromium. Dentro de mcr.microsoft.com/playwright:v1.62.1-noble; /g7 = carpeta de trabajo.
set -u
exec > /g7/out/nav.txt 2>&1
echo "inicio: $(date -u +%FT%TZ)"
echo "\$ /g7/out/pub/dotnet/dotnet --list-runtimes"; /g7/out/pub/dotnet/dotnet --list-runtimes
mkdir -p /tmp/pw && cd /tmp/pw
echo "\$ npm install --no-audit --no-fund playwright-core@1.62.1"; npm install --no-audit --no-fund --loglevel=error playwright-core@1.62.1 2>&1 | tail -3
cp /g7/scalar.mjs /tmp/pw/ && mkdir -p /g7/out/capturas
echo "\$ node scalar.mjs"
DOTNET=/g7/out/pub/dotnet/dotnet OUT=/g7/out node /tmp/pw/scalar.mjs; rc=$?
echo "[código de salida: $rc]"
echo "fin: $(date -u +%FT%TZ)"
exit $rc
