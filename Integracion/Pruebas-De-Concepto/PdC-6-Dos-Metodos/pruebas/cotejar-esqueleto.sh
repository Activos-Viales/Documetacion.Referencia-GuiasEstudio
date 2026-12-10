#!/bin/bash
# cotejar-esqueleto.sh · ¿C arrancó del mismo esqueleto? Compara la carpeta de C en id2c-i1 con EJ-N1.11.
# Uso: bash cotejar-esqueleto.sh <carpeta-del-esqueleto> <carpeta-de-C>
# Mira lo que fija el eje: los proyectos (por su ruta), la referencia entre proyectos de cada uno, el marco de destino y
# los paquetes que pide cada proyecto. El resto de los archivos se lista con diff -rq, como información, y no cuenta:
# C suma .specify/, la constitución y los archivos del agente, y eso es lo esperado.
# Sale con 0 si el eje es el mismo y con 1 si no.
set -u
ESQ=${1:?falta la carpeta del esqueleto}; C=${2:?falta la carpeta de C}
R=$(mktemp -d); trap 'rm -rf "$R"' EXIT
hechos() { # hechos <carpeta>: una línea por proyecto, referencia, marco y paquete; las rutas, relativas a la carpeta
  (cd "$1" && find src tests -name '*.csproj' 2>/dev/null | sort | while read -r p; do
    echo "proyecto $p"
    grep -o 'ProjectReference Include="[^"]*"' "$p" | sed 's/.*Include="//; s/"$//; s|\\|/|g' | sort |
      sed "s|^|referencia $p -> |"
    grep -o '<TargetFramework>[^<]*' "$p" | sed "s|<TargetFramework>|marco $p: |"
    grep -o 'PackageReference Include="[^"]*"' "$p" | sed 's/.*Include="//; s/"$//' | sort | sed "s|^|paquete $p: |"
  done)
}
hechos "$ESQ" > "$R/esqueleto"; hechos "$C" > "$R/c"
echo "\$ diff <(hechos $(basename "$ESQ")) <(hechos $(basename "$C"))"
echo "esqueleto: $(grep -c '^proyecto' "$R/esqueleto") proyectos, $(grep -c '^referencia' "$R/esqueleto") referencias"
echo "C:         $(grep -c '^proyecto' "$R/c") proyectos, $(grep -c '^referencia' "$R/c") referencias"
diff "$R/esqueleto" "$R/c"; DIF=$?
echo; echo "\$ diff -rq (información: no cuenta)"
diff -rq "$ESQ" "$C" | sed "s|$ESQ|<esqueleto>|g; s|$C|<C>|g"
echo
if [ $DIF -eq 0 ]; then echo "el eje del esqueleto es el mismo"; else echo "el eje del esqueleto CAMBIÓ"; fi
exit $DIF
