#!/usr/bin/env bash
# Comprueba las anclas de 03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md (EJ-N8.12).
# Uso: bash ej-n8-12.sh <clon de spec-kit> [revisión de este repo]
# Se corre desde la raíz del repo de las guías. Sólo necesita git.
set -u
SK="$1"; REV="${2:-HEAD}"; TAG=v1.4.9
falta=0
linea() { # <repo> <rev> <archivo> <línea> <texto>
  if git -C "$1" show "$2:$3" 2>/dev/null | sed -n "$4p" | grep -qF -- "$5"; then
    echo "sí        $3:$4  «$5»"
  else
    echo "NO ESTÁ   $3:$4  «$5»"; falta=$((falta+1))
  fi
}
archivo() { # <repo> <rev> <archivo> <texto>
  n=$(git -C "$1" show "$2:$3" 2>/dev/null | grep -nF -- "$4" | head -1 | cut -d: -f1)
  if [ -n "$n" ]; then echo "sí        $3:$n  «$4»"; else echo "NO ESTÁ   $3  «$4»"; falta=$((falta+1)); fi
}
echo "## B · este repo, $(git rev-parse --short "$REV")"
E=Ejemplos/03-Tradicional
archivo . "$REV" $E/EJ-N7.6-Descenso-Vial/Descenso-Vial.md "Paso 2 · Visión"
archivo . "$REV" $E/EJ-N7.6-Descenso-Vial/Descenso-Vial.md "Paso 3 · Product Goal"
archivo . "$REV" $E/EJ-N7.6-Descenso-Vial/Descenso-Vial.md "Paso 4 · Épicas"
linea   . "$REV" $E/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md 24 "dado, cuando, entonces"
archivo . "$REV" $E/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md "tareas por capa"
archivo . "$REV" $E/EJ-N7.8-Backlog-Priorizado/Backlog-Priorizado.md "Product Backlog"
echo "## C · Spec Kit $TAG, $(git -C "$SK" rev-parse --short "$TAG^{commit}")"
linea "$SK" $TAG LICENSE 1 "MIT License"
linea "$SK" $TAG LICENSE 3 "Copyright GitHub, Inc."
linea "$SK" $TAG templates/commands/specify.md 2 "from a natural language feature description"
linea "$SK" $TAG templates/spec-template.md 11 "User Scenarios & Testing"
linea "$SK" $TAG templates/spec-template.md 36 "**Given**"
linea "$SK" $TAG templates/spec-template.md 90 "FR-001"
linea "$SK" $TAG templates/spec-template.md 115 "SC-001"
linea "$SK" $TAG templates/constitution-template.md 4 "Core Principles"
linea "$SK" $TAG README.md 105 "Create a constitution once per project"
linea "$SK" $TAG README.md 106 "repeat the remaining steps for each feature"
linea "$SK" $TAG templates/commands/clarify.md 2 "encoding answers back into the spec"
linea "$SK" $TAG templates/commands/plan.md 2 "implementation planning workflow"
linea "$SK" $TAG templates/commands/tasks.md 2 "dependency-ordered tasks.md"
linea "$SK" $TAG templates/commands/converge.md 2 "Assess the current codebase against the feature's spec, plan, and tasks"
linea "$SK" $TAG docs/how-to/evolving-specs.md 3 "when requirements change"
linea "$SK" $TAG docs/how-to/evolving-specs.md 28 "new feature directory or revise retained artifacts"
linea "$SK" $TAG templates/tasks-template.md 231 "Parallel Team Strategy"
echo "## C · la ausencia: «backlog», «sprint», «scrum» (palabra entera, sin mayúsculas)"
for d in README.md templates docs; do
  echo "$d: $(git -C "$SK" grep -i -w -e backlog -e sprint -e scrum "$TAG" -- "$d" | wc -l) líneas"
done
echo "todo el repositorio, por archivo:"
git -C "$SK" grep -c -i -w -e backlog -e sprint -e scrum "$TAG" | sed 's/^/  /'
echo "## converge y las pruebas: líneas con «test» en converge.md"
git -C "$SK" show "$TAG:templates/commands/converge.md" | grep -ci test
echo "## Resultado: $falta sin encontrar"
