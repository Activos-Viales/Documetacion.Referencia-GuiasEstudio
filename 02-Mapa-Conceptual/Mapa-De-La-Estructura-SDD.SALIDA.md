# EJ-N8.18 · Salida: la comprobación de `Mapa-De-La-Estructura-SDD.md`

EJ-N8.18 es un documento: no compila ni corre. Su salida es una comprobación de lo que cita: que cada frase entre comillas, cada ruta y cada orden de Spec Kit que nombra está, literal, en el archivo y la línea que da su §8, en la etiqueta fijada; lo mismo para BMAD y para la página de Kiro. No comprueba que el mapa enseñe bien: eso lo hace la guía 5, en U-N8.0, y el ejercicio de §5 del mapa.

## Qué se corrió

- **Fecha:** 2026-12-09, 15:39 (hora de Argentina).
- **Versiones comprobadas:** Spec Kit `v1.4.9` (commit `37ab63b`) y BMAD Method `v7.2.1` (commit `5b9138e`), en clones locales; la página de Kiro, en línea, ese día.
- **Herramientas:** `git` (2.47.3) y `curl`. No levanta contenedores ni instala nada.
- **Cómo se corre** (con el guion de abajo guardado como `ej-n8-18.sh`, desde la raíz de este repo):

```bash
git clone --depth 1 --branch v1.4.9 https://github.com/github/spec-kit.git /tmp/spec-kit
git clone --depth 1 --branch v7.2.1 https://github.com/bmad-code-org/BMAD-METHOD.git /tmp/bmad
bash ej-n8-18.sh /tmp/spec-kit /tmp/bmad .
```

- Cada comprobación busca el texto literal (`grep -F`) en el archivo de la etiqueta (`git show <etiqueta>:<archivo>`), y si el documento da una línea, que esté en esa línea. Si no lo encuentra, escribe «NO ESTÁ»; si está en otra línea, «OTRA LÍNEA».
- **Prueba de que el guion falla cuando debe:** con una copia que cambia una cita («reviewing each result» por «verifying each result») y una línea (105 por 99), escribe `NO ESTÁ` y `OTRA LÍNEA (106 )` en esas dos y deja las demás igual.

## Resultado

Las 38 comprobaciones encuentran lo que buscan: ninguna dice «NO ESTÁ» ni «OTRA LÍNEA». La única ausencia que el documento afirma, que el workflow `speckit` no trae converge, es la búsqueda de `converge` en `workflows/speckit/workflow.yml`, sin distinguir mayúsculas: 0 apariciones.

Los ejemplos de §6 del mapa (EJ-N8.5 a EJ-N8.9) todavía no estaban en `Ejemplos/05-SDD/` a la hora de la corrida: los arma la guía 5, en cadena. El guion los vuelve a buscar en cada corrida y dice, de cada uno, si ya tiene su `SALIDA.md`.

## La salida completa

```text
está     v1.4.9 README.md:105: Create a constitution once per project and
está     v1.4.9 README.md:106: repeat the remaining steps for each feature
está     v1.4.9 README.md:107: one at a time, reviewing each result before continuing
está     v1.4.9 README.md:110: use its [equivalent invocation syntax]
está     v1.4.9 README.md:121: Repeat implement and converge until convergence reports `Converged`
está     v1.4.9 docs/installation.md:10: Python 3.11+
está     v1.4.9 docs/installation.md:31: uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@vX.Y.Z
está     v1.4.9 docs/how-to/existing-projects.md:16: specify init --here --force --integration <key>
está     v1.4.9 docs/how-to/existing-projects.md:19: `--here` targets the current directory. `--force` allows initialization in a
está     v1.4.9 docs/workflows/overview.md:77: Full SDD delivery cycle with specification and plan review gates
está     v1.4.9 workflows/speckit/workflow.yml:45 : command: speckit.specify
está     v1.4.9 workflows/speckit/workflow.yml:50 : id: review-spec
está     v1.4.9 workflows/speckit/workflow.yml:58 : command: speckit.plan
está     v1.4.9 workflows/speckit/workflow.yml:63 : id: review-plan
está     v1.4.9 workflows/speckit/workflow.yml:71 : command: speckit.tasks
está     v1.4.9 workflows/speckit/workflow.yml:77 : command: speckit.implement
converge en workflows/speckit/workflow.yml: 0 apariciones (se espera 0)
está     v1.4.9 docs/integrations/claude.md:22: .claude/skills/speckit-<command>/SKILL.md
está     v1.4.9 templates/commands/constitution.md:77: .specify/memory/constitution.md
está     v1.4.9 templates/commands/specify.md:86: Specs live under the default `specs/` directory
está     v1.4.9 templates/commands/specify.md:93: prefix is `NNN` (next available 3-digit number
está     v1.4.9 templates/commands/converge.md:2: Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md so implement can complete it.
está     v1.4.9 docs/guides/agentic-sdlc.md:284: A small change can stay in an issue and PR
está     v1.4.9 docs/reference/agentic-sdd.md:63: Asks up to five targeted questions
está     v1.4.9 docs/reference/agentic-sdd.md:115: Performs a **read-only** cross-artifact consistency
está     v1.4.9 docs/reference/agentic-sdd.md:149: It is **append-only**
está     v1.4.9 src/specify_cli/command_init.py:231: memory_constitution = project_path / ".specify" / "memory" / "constitution.md"
está     v1.4.9 src/specify_cli/command_init.py:878: project_path / ".specify" / "workflows" / "speckit"
está     v1.4.9 templates/commands/implement.md:169: mark the task off as [X] in the tasks file
está     v1.4.9 LICENSE:3 : Copyright GitHub, Inc.
está     v7.2.1 docs/start/how-bmad-works.md:45: ask "What's next?"
está     v7.2.1 docs/agents/mary-analyst.md
está     v7.2.1 docs/agents/john-pm.md
está     v7.2.1 docs/agents/sofia-po.md
está     v7.2.1 docs/agents/sally-ux-designer.md
está     v7.2.1 docs/agents/winston-architect.md
está     v7.2.1 docs/agents/amelia-dev.md
Kiro, https://kiro.dev/docs/specs/: «All specs follow a three-phase workflow» aparece 2 vez/veces
--- ejemplos de la guía 5 que el mapa nombra (§6)
todavía no está EJ-N8.5-Constitucion
todavía no está EJ-N8.6-Spec-E1
todavía no está EJ-N8.7-Clarify-E1
todavía no está EJ-N8.8-Plan-Y-Tareas-E1
todavía no está EJ-N8.9-Converge-Y-Matriz-E1
--- resultado: 38 encontradas, 0 no encontradas
```

## El guion

```bash
#!/usr/bin/env bash
# Comprueba lo que cita Mapa-De-La-Estructura-SDD.md (EJ-N8.18).
# Uso: bash ej-n8-18.sh <clon de spec-kit> <clon de BMAD-METHOD> [<raíz del repo de guías>]
# Sólo necesita git (y curl para la página de Kiro).
set -u
SK="$1"; BM="$2"; RG="${3:-.}"
ok=0; falla=0
ver() { # ver <repo> <etiqueta> <archivo> <línea o -> <texto literal>
  local repo="$1" tag="$2" f="$3" l="$4" t="$5" n
  n=$(git -C "$repo" show "$tag:$f" 2>/dev/null | grep -nF -- "$t" | cut -d: -f1 | tr '\n' ' ')
  if [ -z "$n" ]; then echo "NO ESTÁ  $tag $f: $t"; falla=$((falla+1)); return; fi
  if [ "$l" != "-" ] && ! grep -qw -- "$l" <<<"$n"; then echo "OTRA LÍNEA ($n) $tag $f:$l: $t"; falla=$((falla+1)); return; fi
  echo "está     $tag $f:${l/-/$n}: $t"; ok=$((ok+1))
}
S=v1.4.9
ver "$SK" $S README.md 105 "Create a constitution once per project and"
ver "$SK" $S README.md 106 "repeat the remaining steps for each feature"
ver "$SK" $S README.md 107 "one at a time, reviewing each result before continuing"
ver "$SK" $S README.md 110 "use its [equivalent invocation syntax]"
ver "$SK" $S README.md 121 'Repeat implement and converge until convergence reports `Converged`'
ver "$SK" $S docs/installation.md 10 "Python 3.11+"
ver "$SK" $S docs/installation.md 31 "uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@vX.Y.Z"
ver "$SK" $S docs/how-to/existing-projects.md 16 "specify init --here --force --integration <key>"
ver "$SK" $S docs/how-to/existing-projects.md 19 '`--here` targets the current directory. `--force` allows initialization in a'
ver "$SK" $S docs/workflows/overview.md 77 "Full SDD delivery cycle with specification and plan review gates"
ver "$SK" $S workflows/speckit/workflow.yml - "command: speckit.specify"
ver "$SK" $S workflows/speckit/workflow.yml - "id: review-spec"
ver "$SK" $S workflows/speckit/workflow.yml - "command: speckit.plan"
ver "$SK" $S workflows/speckit/workflow.yml - "id: review-plan"
ver "$SK" $S workflows/speckit/workflow.yml - "command: speckit.tasks"
ver "$SK" $S workflows/speckit/workflow.yml - "command: speckit.implement"
c=$(git -C "$SK" show $S:workflows/speckit/workflow.yml | grep -ci converge)
echo "converge en workflows/speckit/workflow.yml: $c apariciones (se espera 0)"; [ "$c" = 0 ] && ok=$((ok+1)) || falla=$((falla+1))
ver "$SK" $S docs/integrations/claude.md 22 '.claude/skills/speckit-<command>/SKILL.md'
ver "$SK" $S templates/commands/constitution.md 77 '.specify/memory/constitution.md'
ver "$SK" $S templates/commands/specify.md 86 'Specs live under the default `specs/` directory'
ver "$SK" $S templates/commands/specify.md 93 'prefix is `NNN` (next available 3-digit number'
ver "$SK" $S templates/commands/converge.md 2 "Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md so implement can complete it."
ver "$SK" $S docs/guides/agentic-sdlc.md 284 "A small change can stay in an issue and PR"
ver "$SK" $S docs/reference/agentic-sdd.md 63 "Asks up to five targeted questions"
ver "$SK" $S docs/reference/agentic-sdd.md 115 'Performs a **read-only** cross-artifact consistency'
ver "$SK" $S docs/reference/agentic-sdd.md 149 'It is **append-only**'
ver "$SK" $S src/specify_cli/command_init.py 231 'memory_constitution = project_path / ".specify" / "memory" / "constitution.md"'
ver "$SK" $S src/specify_cli/command_init.py 878 'project_path / ".specify" / "workflows" / "speckit"'
ver "$SK" $S templates/commands/implement.md 169 "mark the task off as [X] in the tasks file"
ver "$SK" $S LICENSE - "Copyright GitHub, Inc."
B=v7.2.1
ver "$BM" $B docs/start/how-bmad-works.md 45 'ask "What'"'"'s next?"'
for a in mary-analyst john-pm sofia-po sally-ux-designer winston-architect amelia-dev; do
  if git -C "$BM" cat-file -e "$B:docs/agents/$a.md" 2>/dev/null; then echo "está     $B docs/agents/$a.md"; ok=$((ok+1)); else echo "NO ESTÁ  $B docs/agents/$a.md"; falla=$((falla+1)); fi
done
k=$(curl -sL --max-time 30 https://kiro.dev/docs/specs/ | grep -c "All specs follow a three-phase workflow")
echo "Kiro, https://kiro.dev/docs/specs/: «All specs follow a three-phase workflow» aparece $k vez/veces"; [ "${k:-0}" -ge 1 ] && ok=$((ok+1)) || falla=$((falla+1))
echo "--- ejemplos de la guía 5 que el mapa nombra (§6)"
for e in EJ-N8.5-Constitucion EJ-N8.6-Spec-E1 EJ-N8.7-Clarify-E1 EJ-N8.8-Plan-Y-Tareas-E1 EJ-N8.9-Converge-Y-Matriz-E1; do
  d="$RG/Ejemplos/05-SDD/$e"
  if [ -f "$d/SALIDA.md" ]; then echo "con SALIDA.md   $e"; elif [ -d "$d" ]; then echo "sin SALIDA.md   $e"; else echo "todavía no está $e"; fi
done
echo "--- resultado: $ok encontradas, $falla no encontradas"
```
