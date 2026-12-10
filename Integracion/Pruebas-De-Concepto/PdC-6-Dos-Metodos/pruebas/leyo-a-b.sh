#!/bin/bash
# leyo-a-b.sh · ¿la C leyó a B? Busca, en las sesiones copiadas con el agente, rastros de B o del código de la guía 1.
# Uso: bash leyo-a-b.sh <carpeta-de-sesiones>…
# Una sesión de C no tiene por qué nombrar ID-1, sus etiquetas, B-Tradicional, el ABM de tramos de la guía 1 (EJ-N4.20)
# ni la carpeta Ejemplos/01-Clean: el agente recibe sólo el repo de trabajo, el comando y la consigna.
# Lo que encuentra lo muestra con archivo y línea, para que una persona lo lea: una mención en la consigna no es lectura.
# Es una búsqueda por texto en lo que se copió de cada sesión: lo que el agente leyó y no quedó en la copia no aparece.
# Sale con 0 si no encuentra nada, con 1 si encuentra algo y con 2 si una carpeta no existe o está vacía: una carpeta
# que no se pudo leer no es un «no leyó».
set -u
[ $# -gt 0 ] || { echo "falta al menos una carpeta de sesiones"; exit 2; }
TERMINOS='ID-1|id1-i[0-9]|Compromiso-Desde-Cero|B-Tradicional|EJ-N4\.20|ABM-Tramos|01-Clean|pruebas/probar\.sh'
echo "términos: $TERMINOS"
TOTAL=0
for d in "$@"; do
  n=$(find "$d" -type f 2>/dev/null | wc -l)
  [ "$n" -gt 0 ] || { echo "$d: no existe o está vacía"; exit 2; }
  hallados=$(grep -rnIE "$TERMINOS" "$d" 2>/dev/null)
  c=$(printf '%s' "$hallados" | grep -c . )
  echo "$(basename "$(dirname "$d")")/$(basename "$d"): $n archivos, $c líneas con algún término"
  [ "$c" -gt 0 ] && printf '%s\n' "$hallados" | cut -c1-300
  TOTAL=$((TOTAL + c))
done
echo "en total: $TOTAL"
[ "$TOTAL" -eq 0 ]
