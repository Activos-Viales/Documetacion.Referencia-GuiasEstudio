#!/usr/bin/env bash
# Verifica una ficha de riesgo y los ADR de una carpeta contra los criterios de terminado
# de Plantilla-Ficha-De-Riesgo.md y Plantilla-ADR.md, y contra el código y las salidas de los ejemplos.
#
# Uso: bash verificar.sh <ficha.md> <carpeta de ADR> <carpeta de los ejemplos>
# Ejemplo, desde esta carpeta:
#   bash verificar.sh Ficha-De-Riesgo-Anotar-Bacheo.md adr ..
#
# Sale con 0 si no hay fallas y con 1 si hay alguna. Necesita bash, GNU awk, GNU sed y GNU grep.
set -u

FICHA=${1:?falta la ficha}
ADRS=${2:?falta la carpeta de ADR}
BASE=${3:?falta la carpeta de los ejemplos}
FALLAS=0

falla() { echo "FALLA: $*"; FALLAS=$((FALLAS + 1)); }

# La celda de la fila «| <campo> | … |» de la tabla de la ficha.
celda() {
  awk -v c="$1" 'index($0, "| " c " | ") == 1 { s = substr($0, length(c) + 6); sub(/ \|[[:space:]]*$/, "", s); print s; exit }' "$FICHA"
}

# El cuerpo de la sección «## <título>» de un archivo, hasta la próxima «## ».
seccion() {
  awk -v t="## $2" '$0 == t { dentro = 1; next } /^## / { dentro = 0 } dentro' "$1"
}

# Un campo de la cabecera «---» del archivo.
cabecera() {
  awk -v k="$2" 'NR == 1 && $0 != "---" { exit } NR > 1 && $0 == "---" { exit } index($0, k ": ") == 1 { print substr($0, length(k) + 3); exit }' "$1"
}

# Los nombres entre comillas invertidas de un texto, uno por línea.
fichas_de_codigo() { grep -o '`[^`]*`' | tr -d '`'; }

# Recorre los nombres: una carpeta EJ-… fija el ejemplo; un nombre con «_» es una prueba de ese ejemplo,
# que tiene que existir en tests/ y figurar como «Passed» en su SALIDA.md.
revisar_pruebas() {
  local origen=$1 texto=$2 ejemplo="" n=0 t
  while IFS= read -r t; do
    if [[ $t =~ ^EJ-[A-Za-z0-9.]+-[A-Za-z] ]]; then
      ejemplo=$t
      [[ -d $BASE/$ejemplo ]] || falla "$origen: la carpeta $ejemplo no existe en $BASE"
    elif [[ $t =~ ^[A-Z][A-Za-z0-9]*_[A-Za-z0-9_]+$ ]]; then
      n=$((n + 1))
      if [[ -z $ejemplo ]]; then falla "$origen: $t no dice de qué ejemplo es"; continue; fi
      grep -rqE "(void|Task)[[:space:]]+$t[[:space:]]*\(" "$BASE/$ejemplo/tests" 2>/dev/null \
        || { falla "$origen: la prueba $t no está en $ejemplo/tests"; continue; }
      grep -qE "^[[:space:]]*Passed $t( |$)" "$BASE/$ejemplo/SALIDA.md" 2>/dev/null \
        || falla "$origen: $t no figura como Passed en $ejemplo/SALIDA.md"
    fi
  done < <(printf '%s\n' "$texto" | fichas_de_codigo)
  echo "$origen: $n prueba(s)"
  [[ $n -ge 1 ]] || falla "$origen: no nombra ninguna prueba"
}

echo "== 1. La cabecera de la ficha"
for k in ficha capacidad ejemplo fecha owasp; do
  v=$(cabecera "$FICHA" "$k")
  if [[ -z $v ]]; then falla "la ficha no tiene «$k» en la cabecera"; else echo "$k: $v"; fi
done
EJEMPLO=$(cabecera "$FICHA" ejemplo)
[[ -n $EJEMPLO && -d $BASE/$EJEMPLO/src ]] || falla "el ejemplo de la ficha no tiene src/ en $BASE"

echo "== 2. Los nueve campos, en orden y con respuesta"
CAMPOS=("Escenario y capacidad" "Riesgo OWASP" "Entrada no confiable" "Efecto" "Control en código"
        "Prueba sin modelo" "Medición" "Lo que no cubre" "Quién decide")
anterior=0
for c in "${CAMPOS[@]}"; do
  linea=$(grep -n -F "| $c | " "$FICHA" | head -n 1 | cut -d: -f1)
  veces=$(grep -c -F "| $c | " "$FICHA")
  if [[ -z $linea ]]; then falla "falta el campo «$c»"; continue; fi
  [[ $veces -eq 1 ]] || falla "el campo «$c» aparece $veces veces"
  [[ $linea -gt $anterior ]] || falla "el campo «$c» está fuera de orden"
  anterior=$linea
  texto=$(celda "$c")
  [[ -n ${texto// /} ]] || falla "el campo «$c» está vacío"
  echo "$c: ${#texto} caracteres"
done

echo "== 3. Riesgo OWASP: ids de la lista 2025"
ids=$(celda "Riesgo OWASP" | grep -oE 'LLM[0-9]+:[0-9]{4}' | sort -u)
[[ -n $ids ]] || falla "«Riesgo OWASP» no tiene ningún id (LLM01:2025)"
for id in $ids; do
  if [[ $id =~ ^LLM(0[1-9]|10):2025$ ]]; then echo "$id: en la lista"; else falla "$id no está en la lista 2025 (LLM01:2025 a LLM10:2025)"; fi
done

echo "== 4. Control en código: cada pieza existe en src/"
n=0
while IFS= read -r t; do
  [[ $t =~ ^[A-Z][A-Za-z0-9]+$ ]] || continue
  n=$((n + 1))
  if grep -rqw --include='*.cs' "$t" "$BASE/$EJEMPLO/src" 2>/dev/null; then echo "$t: está"; else falla "«Control en código» nombra $t, que no está en $EJEMPLO/src"; fi
done < <(celda "Control en código" | fichas_de_codigo)
[[ $n -ge 1 ]] || falla "«Control en código» no nombra ninguna pieza de código"

echo "== 5. Prueba sin modelo: cada prueba existe y pasa"
revisar_pruebas "ficha" "$(celda "Prueba sin modelo")"

echo "== 6. Medición, lo que no cubre y quién decide"
med=$(celda "Medición")
if grep -q 'SIN VERIFICAR' <<<"$med"; then echo "medición: SIN VERIFICAR (declarado)"
elif grep -qE '20[0-9]{2}-[0-9]{2}-[0-9]{2}' <<<"$med"; then echo "medición: con fecha"
else falla "«Medición» no tiene fecha ni dice SIN VERIFICAR"; fi
nc=$(celda "Lo que no cubre")
grep -qiE '^[[:space:]]*(nada|ninguno|—|-)[[:space:].]*$' <<<"$nc" && falla "«Lo que no cubre» no deja nada afuera"
echo "lo que no cubre: $(grep -oE '(^|[[:space:]])[0-9]+\. ' <<<"$nc" | wc -l) punto(s) numerados"
grep -qiE '^[[:space:]]*(el )?(modelo|prompt)' <<<"$(celda "Quién decide")" && falla "«Quién decide» no puede ser el modelo ni el prompt"

echo "== 7. Los ADR"
declare -A NUMEROS=()
shopt -s nullglob
archivos=("$ADRS"/*.md)
[[ ${#archivos[@]} -ge 1 ]] || falla "no hay ADR en $ADRS"
for f in "${archivos[@]}"; do
  nombre=$(basename "$f")
  num=$(cabecera "$f" adr); estado=$(cabecera "$f" estado)
  echo "-- $nombre: adr $num, $estado"
  [[ $num =~ ^[0-9]{4}$ ]] || falla "$nombre: «adr» tiene que ser un número de cuatro cifras"
  [[ $nombre == "$num-"* ]] || falla "$nombre: el archivo no empieza con su número ($num)"
  [[ -z ${NUMEROS[$num]:-} ]] || falla "$nombre: el número $num ya lo usa ${NUMEROS[$num]}"
  NUMEROS[$num]=$nombre
  for k in titulo fecha; do [[ -n $(cabecera "$f" "$k") ]] || falla "$nombre: falta «$k» en la cabecera"; done
  if [[ $estado == abierta* ]]; then
    [[ -n $(cabecera "$f" vence) ]] || falla "$nombre: abierta sin «vence»"
    secciones=("Contexto" "Pregunta" "Opciones" "Lo que falta para decidir" "Consecuencias de dejarla abierta"
               "Consecuencias" "Deja de valer si" "Pruebas que la sostienen" "Fuentes")
  elif [[ $estado == aceptada* || $estado == "reemplazada por el ADR"* ]]; then
    secciones=("Contexto" "Decisión" "Alternativas" "Consecuencias" "Deja de valer si" "Pruebas que la sostienen" "Fuentes")
  else
    falla "$nombre: el estado tiene que ser abierta, aceptada o reemplazada por el ADR n"; continue
  fi
  anterior=0
  for s in "${secciones[@]}"; do
    linea=$(grep -n -x -F "## $s" "$f" | head -n 1 | cut -d: -f1)
    if [[ -z $linea ]]; then falla "$nombre: falta la sección «$s»"; continue; fi
    [[ $linea -gt $anterior ]] || falla "$nombre: la sección «$s» está fuera de orden"
    anterior=$linea
    [[ -n $(seccion "$f" "$s" | tr -d '[:space:]') ]] || falla "$nombre: la sección «$s» está vacía"
  done
  if [[ $estado != abierta* ]]; then
    alt=$(seccion "$f" "Alternativas")
    na=$(grep -cE '^\*\*[A-Z]\. ' <<<"$alt"); nd=$(grep -c '\*\*Descartada' <<<"$alt")
    echo "$nombre: $na alternativa(s), $nd con su motivo de descarte"
    [[ $na -ge 1 ]] || falla "$nombre: no tiene ninguna alternativa"
    [[ $na -eq $nd ]] || falla "$nombre: $na alternativa(s) y $nd «Descartada»"
  fi
  revisar_pruebas "$nombre" "$(seccion "$f" "Pruebas que la sostienen")"
  while IFS= read -r l; do
    grep -qE '20[0-9]{2}-[0-9]{2}-[0-9]{2}' <<<"$l" || falla "$nombre: una fuente con enlace no tiene fecha de consulta: ${l:0:80}"
  done < <(seccion "$f" "Fuentes" | grep 'http')
done

echo "== 8. Nada de la infraestructura en los documentos"
for f in "$FICHA" "${archivos[@]}"; do
  ips=$(grep -oE '\b([0-9]{1,3}\.){3}[0-9]{1,3}\b' "$f" | grep -vxE '127\.0\.0\.1|0\.0\.0\.0' | sort -u)
  [[ -z $ips ]] || falla "$(basename "$f") tiene direcciones IP: $ips"
done
echo "documentos revisados: $((1 + ${#archivos[@]}))"

echo "== Resultado"
if [[ $FALLAS -eq 0 ]]; then echo "sin fallas"; exit 0; else echo "$FALLAS falla(s)"; exit 1; fi
