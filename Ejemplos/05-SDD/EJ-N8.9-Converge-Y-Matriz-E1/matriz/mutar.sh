#!/bin/bash
# mutar.sh [mutantes.tsv]: desde la raíz del repositorio, con el SDK de .NET y TRAMOS_PRUEBAS_DB definida.
# Copia el repositorio a /tmp/m, aplica cada mutante (un cambio de una línea, con sed), corre la suite entera,
# anota qué pruebas quedan en rojo y deja el archivo como estaba. El repositorio no se toca.
set -u
LISTA=$(readlink -f "${1:-matriz/mutantes.tsv}")
rm -rf /tmp/m && mkdir -p /tmp/m && tar --exclude=bin --exclude=obj --exclude=.git -cf - . | tar -xf - -C /tmp/m
cd /tmp/m
dotnet build EJ-N1.11-Esqueleto.slnx -v q -nologo 2>&1 | tail -2
while IFS=$'\t' read -r id f expr crit; do
  cp "$f" /tmp/orig.cs; sed -i "$expr" "$f"
  if cmp -s "$f" /tmp/orig.cs; then echo "== $id NO APLICO ($crit)"; continue; fi
  echo "== $id $crit"; diff /tmp/orig.cs "$f" | grep '^[<>]' | sed 's/^/   /'
  dotnet test EJ-N1.11-Esqueleto.slnx -nologo 2>&1 | grep -E '^\s+Failed |^Failed!|^Passed!|error CS' | sed -E 's/ \[[0-9]+ m?s\]//; s/, Duration.*//'
  cp /tmp/orig.cs "$f"
done < "$LISTA"
echo "== fin $(date -Iseconds)"
