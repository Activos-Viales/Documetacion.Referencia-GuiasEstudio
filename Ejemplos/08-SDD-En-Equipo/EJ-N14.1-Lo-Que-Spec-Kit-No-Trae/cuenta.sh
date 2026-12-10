#!/bin/bash
# EJ-N14.1 · Lo que Spec Kit no trae: cuenta de términos de gestión de equipo en el clon de Spec Kit.
# Uso: ./cuenta.sh <ruta al clon de github/spec-kit> [etiqueta]
# Busca en el árbol de la etiqueta (git grep), no en la carpeta de trabajo: no depende de cambios locales.
# -i no distingue mayúsculas; -F toma el término al pie de la letra. Sin -w: «assign» también cuenta «assigned» o «Assignment».
set -u
export LC_ALL=C.UTF-8   # los recortes de contexto cuentan caracteres, no bytes
SK=${1:?falta la ruta al clon}; TAG=${2:-v1.4.9}
g(){ git -C "$SK" "$@"; }
TERMINOS=("sprint" "scrum" "product owner" "backlog" "assign" "assignee" "elicit" "interview" "per developer" "one spec" "spec per" "cloud agent" "coding agent")
CONTROL="spec-driven"
A=('*.md' ':(exclude)tests/')
B=(README.md spec-driven.md docs templates extensions/github extensions/git)

echo "### clon"
echo "etiqueta: $TAG"; echo "commit: $(g rev-parse "$TAG^{commit}")"; echo "fecha del commit: $(g log -1 --format=%cI "$TAG")"
echo "archivos en la etiqueta: $(g ls-tree -r --name-only "$TAG" | wc -l)"
echo "alcance A (todos los .md, menos tests/): $(g ls-tree -r --name-only "$TAG" -- | grep '\.md$' | grep -v '^tests/' | wc -l) archivos"
echo "alcance B (README.md, spec-driven.md, docs/, templates/, extensions/github/, extensions/git/; todos los tipos): $(g ls-tree -r --name-only "$TAG" -- "${B[@]}" | wc -l) archivos"
echo
echo "### cuenta: archivos y líneas con cada término"
printf '%-16s | %-12s | %-12s\n' "término" "A: arch/lín" "B: arch/lín"
for t in "${TERMINOS[@]}" "$CONTROL"; do
  fa=$(g grep -i -l -F -e "$t" "$TAG" -- "${A[@]}" | wc -l); la=$(g grep -i -n -F -e "$t" "$TAG" -- "${A[@]}" | wc -l)
  fb=$(g grep -i -l -F -e "$t" "$TAG" -- "${B[@]}" | wc -l); lb=$(g grep -i -n -F -e "$t" "$TAG" -- "${B[@]}" | wc -l)
  printf '%-16s | %-12s | %-12s\n' "$t" "$fa / $la" "$fb / $lb"
done
echo "(«$CONTROL» es el término de control: tiene que dar más de cero; si da cero, la búsqueda está mal armada.)"
echo
echo "### cada aparición (unión de A y B), con 70 caracteres a cada lado"
for t in "${TERMINOS[@]}"; do
  [ "$t" = "coding agent" ] && continue
  echo "--- «$t»"
  { g grep -i -n -F -e "$t" "$TAG" -- "${A[@]}"; g grep -i -n -F -e "$t" "$TAG" -- "${B[@]}"; } | sed "s/^$TAG://" | sort -u -t: -k1,1 -k2,2n \
   | while IFS= read -r l; do f=${l%%:*}; r=${l#*:}; n=${r%%:*}; x=${r#*:}; printf '%s:%s: …%s…\n' "$f" "$n" "$(printf '%s\n' "$x" | grep -o -i -E ".{0,70}$t.{0,70}" | head -1)"; done
  [ "$(g grep -i -l -F -e "$t" "$TAG" -- "${A[@]}" "${B[@]}" | wc -l)" = 0 ] && echo "(ninguna)"
done
echo "--- «coding agent»: sus líneas no se listan acá."
echo
echo "### «assign» en el alcance B, sólo los .md"
echo "$(g grep -i -l -F -e assign "$TAG" -- "${B[@]}" | grep -c '\.md$') archivos"
echo
echo "### fuera de los .md: «sprint», «scrum», «product owner» y «backlog» en todo el clon, todos los tipos de archivo"
for t in "sprint" "scrum" "product owner" "backlog"; do
  echo "--- «$t»: $(g grep -i -l -F -e "$t" "$TAG" | wc -l) archivos"
  g grep -i -n -F -e "$t" "$TAG" -- ':(exclude)*.md' | sed "s/^$TAG://" | cut -c1-240
done
echo
echo "### el catálogo de extensiones: entradas que nombran alguno de los términos (nombre, descripción o etiquetas)"
AQUI="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
for c in extensions/catalog.json extensions/catalog.community.json; do
  g show "$TAG:$c" | python3 -I "$AQUI/catalogo.py" "$c"
done
