# EJ-N8.12 · Salida: la comprobación de `Tradicional-Frente-A-SDD.md`

EJ-N8.12 es un documento: no compila ni corre. Su salida es una comprobación de sus anclas: que cada archivo y cada línea que cita su §2 dicen lo que la tabla les atribuye, en este repositorio (columna B) y en Spec Kit `v1.4.9` (columna C), y que la ausencia de la fila «Lo que C no trae» es la que da la búsqueda. No comprueba que las analogías sean buenas: eso lo enseña la guía 5, en T-N8.1.1.

## Qué se corrió

- **Fecha:** 2026-12-09, 15:38 (hora de Argentina).
- **Revisión de este repo comprobada:** `b71537c`. **Spec Kit:** etiqueta `v1.4.9`, commit `37ab63b`.
- **Herramienta:** `git version 2.47.3`, sin contenedor (sólo lee archivos).
- **Cómo se corre** (desde la raíz de este repo, con el guion de abajo guardado como `ej-n8-12.sh`):

```bash
git clone --depth 1 --branch v1.4.9 https://github.com/github/spec-kit.git ../spec-kit
bash ej-n8-12.sh ../spec-kit            # sobre HEAD
bash ej-n8-12.sh ../spec-kit b71537c    # sobre otra revisión
```

- Cada ancla con línea se busca en esa línea exacta, con `git show <rev>:<archivo> | sed -n '<n>p' | grep -F`; las de B, sin línea, en el archivo entero. Si no encuentra el texto, escribe «NO ESTÁ».
- **La ausencia** se mide con `git grep -i -w -e backlog -e sprint -e scrum` sobre la etiqueta: palabra entera y sin distinguir mayúsculas. No mide sinónimos («iteration», «work item»): la búsqueda es estrecha, y la tabla dice sólo lo que encontró.

## Resultado

Las 23 anclas están donde la tabla dice: ninguna «NO ESTÁ». La ausencia: 0 líneas en `README.md` y en `templates/`, 1 en `docs/` (un proyecto de la comunidad). `converge.md` no trae la palabra «test» (0 líneas).

## La salida completa

```text
## B · este repo, b71537c
sí        Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md:14  «Paso 2 · Visión»
sí        Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md:15  «Paso 3 · Product Goal»
sí        Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md:16  «Paso 4 · Épicas»
sí        Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md:24  «dado, cuando, entonces»
sí        Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md:3  «tareas por capa»
sí        Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/Backlog-Priorizado.md:1  «Product Backlog»
## C · Spec Kit v1.4.9, 37ab63b
sí        LICENSE:1  «MIT License»
sí        LICENSE:3  «Copyright GitHub, Inc.»
sí        templates/commands/specify.md:2  «from a natural language feature description»
sí        templates/spec-template.md:11  «User Scenarios & Testing»
sí        templates/spec-template.md:36  «**Given**»
sí        templates/spec-template.md:90  «FR-001»
sí        templates/spec-template.md:115  «SC-001»
sí        templates/constitution-template.md:4  «Core Principles»
sí        README.md:105  «Create a constitution once per project»
sí        README.md:106  «repeat the remaining steps for each feature»
sí        templates/commands/clarify.md:2  «encoding answers back into the spec»
sí        templates/commands/plan.md:2  «implementation planning workflow»
sí        templates/commands/tasks.md:2  «dependency-ordered tasks.md»
sí        templates/commands/converge.md:2  «Assess the current codebase against the feature's spec, plan, and tasks»
sí        docs/how-to/evolving-specs.md:3  «when requirements change»
sí        docs/how-to/evolving-specs.md:28  «new feature directory or revise retained artifacts»
sí        templates/tasks-template.md:231  «Parallel Team Strategy»
## C · la ausencia: «backlog», «sprint», «scrum» (palabra entera, sin mayúsculas)
README.md: 0 líneas
templates: 0 líneas
docs: 1 líneas
todo el repositorio, por archivo:
  v1.4.9:docs/community/friends.md:1
  v1.4.9:extensions/catalog.community.json:2
  v1.4.9:newsletters/2026-August.md:1
  v1.4.9:tests/integrations/test_integration_goose.py:2
## converge y las pruebas: líneas con «test» en converge.md
0
## Resultado: 0 sin encontrar
```

## El guion

```bash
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
```
