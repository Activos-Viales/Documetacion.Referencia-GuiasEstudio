#!/usr/bin/env bash
# Verifica un mapa conversacional contra los criterios de terminado de su plantilla
# y contra las páginas del panel. No corrige nada: marca.
# Uso: bash verificar.sh <Mapa-Conversacional.md> <carpeta con las páginas .razor del panel>
# Sale con 0 si no hay fallas y con 1 si hay alguna.
set -u
MAPA="$1"; PAGINAS="$2"
REG=$(mktemp); trap 'rm -f "$REG"' EXIT
# Las fallas se anotan en un archivo, porque las de un «while» en una tubería corren en otra subshell.
falla() { echo "FALLA: $*"; echo "$*" >> "$REG"; }

# Las filas de cada tabla, con las celdas separadas por «|» y sin espacios en los bordes.
filas() { grep -E "^\| $1-[0-9]+ \|" "$MAPA" | sed -E 's/^\| //; s/ \|$//; s/ \| /|/g'; }
celda() { cut -d'|' -f"$1"; }
ids() { grep -oE "$1-[0-9]+" | sort -u; }

echo "== 1. Estructura"
for p in T I G D H B; do echo "filas $p: $(filas $p | wc -l)"; done

echo "== 2. Toda tarea que se hace tiene al menos una intención"
filas T | while IFS='|' read -r id _ _ _ _ _ estado; do
  [ "$estado" = "No se hará" ] && { echo "$id: no se hará (va a no promesas)"; continue; }
  n=$(filas I | celda 8 | grep -cw "$id")
  echo "$id: $n intención(es)"; [ "$n" -gt 0 ] || falla "$id sin intención"
done

echo "== 3. Toda intención del anillo 1 tiene destino o herramienta"
filas I | awk -F'|' '$3=="1"{print $1"|"$7}' | while IFS='|' read -r id dest; do
  n=$(printf '%s' "$dest" | grep -oE '[DH]-[0-9]+' | wc -l)
  echo "$id: $dest"; [ "$n" -gt 0 ] || falla "$id (anillo 1) sin destino ni herramienta"
done

echo "== 4. Referencias que existen"
catalogo=$( { filas D; filas H; } | celda 1 | sort -u)
intenciones=$(filas I | celda 1 | sort -u)
for r in $(filas I | celda 7 | ids '[DH]') $(filas B | celda 6 | ids '[DH]'); do
  grep -qx "$r" <<<"$catalogo" || falla "$r se usa y no está en el catálogo"
done
for r in $( { filas D; filas H; } | celda 2 | ids I) $(filas B | celda 5 | ids I); do
  grep -qx "$r" <<<"$intenciones" || falla "$r se usa y no está en el mapa de anillos"
done
echo "catálogo: $(echo $catalogo | wc -w) ids; intenciones: $(echo $intenciones | wc -w) ids"

echo "== 5. Ningún destino pendiente en una respuesta"
pendientes=$(filas D | awk -F'|' '$8 ~ /^pendiente/{print $1}')
echo "destinos pendientes: $(echo $pendientes)"
for d in $pendientes; do
  filas I | awk -F'|' -v d="$d" '$7 ~ "(^|[ ,])"d"($|[ ,])"{print $1}' | while read -r i; do falla "$i ofrece $d, que está pendiente"; done
  filas B | awk -F'|' -v d="$d" '$6==d{print $1}' | while read -r b; do falla "$b espera $d, que está pendiente"; done
done

echo "== 6. Batería: una sola fila por pregunta, y la fila tiene su destino"
total=$(filas B | wc -l); sin_unica=0
while IFS='|' read -r id _ rol clase fila dest; do
  n=$(printf '%s' "$fila" | grep -oE 'I-[0-9]+' | wc -l)
  if [ "$n" -ne 1 ]; then falla "$id apunta a $n filas ($fila)"; sin_unica=$((sin_unica + 1)); continue; fi
  roles=$(filas I | awk -F'|' -v f="$fila" '$1==f{print $5}')
  grep -qw "$rol" <<<"$roles" || falla "$id: el rol $rol no está en los roles de $fila ($roles)"
  if [ "$dest" != "—" ]; then
    dfila=$(filas I | awk -F'|' -v f="$fila" '$1==f{print $7}')
    grep -qw "$dest" <<<"$dfila" || falla "$id espera $dest, que $fila no ofrece ($dfila)"
  fi
done < <(filas B)
echo "preguntas: $total; sin fila única: $sin_unica ($((100 * sin_unica / total)) %; el criterio pide menos del 20 %)"
[ $((100 * sin_unica)) -lt $((20 * total)) ] || falla "el 20 % o más de la batería no tiene fila única"
filas B | celda 4 | sort | uniq -c | sed 's/^ */clase: /'
for c in "no sé" afuera; do filas B | celda 4 | grep -qx "$c" || falla "la batería no tiene preguntas de «$c»"; done
echo "anillos que cubre la batería:"
filas B | celda 5 | while read -r f; do filas I | awk -F'|' -v f="$f" '$1==f{print $3}'; done | sort | uniq -c | sed 's/^ */  /'

echo "== 7. Glosario: clase y fuente de cada sinónimo; aclaración de los falsos amigos"
filas G | while IFS='|' read -r id _ _ _ _ _ sin _ acl; do
  partes=$(printf '%s' "$sin" | grep -oE '\([^)]*\)' | wc -l)
  conclase=$(printf '%s' "$sin" | grep -oE '\((equivalente|cercano|falso amigo) · [^)]+\)' | wc -l)
  [ "$partes" -eq "$conclase" ] || falla "$id: $((partes - conclase)) sinónimo(s) sin clase o sin fuente"
  if grep -q 'falso amigo' <<<"$sin" && [ "$acl" = "—" ]; then falla "$id tiene un falso amigo y no tiene aclaración"; fi
done
total_sin=$(filas G | celda 7 | grep -oE '\((equivalente|cercano|falso amigo) · [^)]+\)' | wc -l)
a_confirmar=$(filas G | celda 7 | grep -oE '· diseño, a confirmar' | wc -l)
echo "sinónimos: $total_sin; con fuente «diseño, a confirmar»: $a_confirmar (no cumplen todavía el terminado)"

echo "== 8. Las pantallas publicadas existen en el panel"
paginas=$(grep -rhoE '@page "[^"]+"' "$PAGINAS" | sed -E 's/@page "//; s/"$//; s/\{[^}]*\}/{}/g' | sort -u)
echo "páginas del panel: $(echo $paginas)"
filas D | awk -F'|' '$8=="publicado"{print $1"|"$3}' | while IFS='|' read -r id pant; do
  ruta=$(printf '%s' "$pant" | grep -oE '`/[^`]*`' | head -1 | tr -d '`' | sed -E 's/\?.*//; s/\{[^}]*\}/{}/g')
  if [ -z "$ruta" ]; then echo "$id: derivación, sin pantalla"; continue; fi
  if grep -qx "$ruta" <<<"$paginas"; then echo "$id: $ruta existe"; else falla "$id: $ruta no es una página del panel"; fi
done

echo "== Resultado"
n=$(wc -l < "$REG")
if [ "$n" -eq 0 ]; then echo "sin fallas"; exit 0; else echo "$n falla(s)"; exit 1; fi
