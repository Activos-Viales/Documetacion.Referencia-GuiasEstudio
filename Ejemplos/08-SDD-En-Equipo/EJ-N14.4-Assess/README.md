# EJ-N14.4 · Una idea dudosa, evaluada con `assess`

**Qué demuestra.** Cómo la extensión `assess` de Spec Kit evalúa una idea antes de escribirle una spec: sus cinco etapas (`intake`, `research`, `define`, `shape` y `decide`), el archivo que deja cada una y el veredicto. La idea es la del pedido 2 de EJ-N14.5: un puntaje automático de prioridad de reparación por tramo.

**Tema.** T-N14.3.3, del capítulo U-N14.3 de la guía 8, «SDD en equipo». Lo usa T-N14.4.1 como el camino de una «idea a evaluar».

**Los datos son ILUSTRATIVO.** La idea se inventó para el ejemplo; nadie del organismo la pidió.

**Es una corrida con un agente.** No es determinista: la misma consigna, con el mismo modelo, puede dar otro texto y otro veredicto. `SALIDA.md` dice con qué agente, qué modelo y qué acceso a la web se corrió. **`research` corrió sin acceso a la web:** lo que cita de fuera del repositorio, lo cita de memoria, y el agente lo dice.

## Qué hay en la carpeta

El repositorio de EJ-N8.5 (guía 5) después de la última etapa, sin `.git`:

| Archivo o carpeta | Qué es |
| --- | --- |
| `.specify/assessments/prioridad-de-reparacion/` | Los cinco archivos que dejó `assess`: `intake.md`, `research.md`, `problem.md`, `concept.md` y `decision.md` |
| `.specify/extensions/assess/`, `.specify/extensions.yml` y `.claude/skills/speckit-assess-*` | Lo que instaló `specify extension add assess` |
| `src/`, `tests/`, `.specify/memory/constitution.md` y lo demás | El repositorio de EJ-N8.5, sin cambios (su `README.md` es el de esta carpeta) |
| `sesiones/` | Cada sesión del agente, entera, pasada a texto |
| `SALIDA.md` | Las órdenes, la salida de la instalación, el informe final de cada etapa y lo que la corrida no dice |

## Precondiciones

- Haber leído T-N14.3.3 y la guía 5, «SDD (Spec Kit)», hasta la constitución (EJ-N8.5).
- Spec Kit `v1.4.9` (`specify-cli`), git y un agente de código. La corrida registrada usó Claude Code.

## Cómo se usa

En la terminal, en la raíz de una copia del repositorio de EJ-N8.5:

```bash
specify extension add assess
```

Después, en la sesión del agente, de a una:

```text
/speckit-assess-intake "Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área de los bacheos sin reparar, y ordene qué tramo conviene reparar primero." slug=prioridad-de-reparacion
/speckit-assess-research slug=prioridad-de-reparacion
/speckit-assess-define slug=prioridad-de-reparacion
/speckit-assess-shape slug=prioridad-de-reparacion
/speckit-assess-decide slug=prioridad-de-reparacion
```

## Resultado esperado

Cinco archivos en `.specify/assessments/prioridad-de-reparacion/` y ningún cambio fuera de esa carpeta. El veredicto de la corrida registrada fue `needs-clarification`; con otra corrida puede ser otro.

## Lo que este ejemplo no muestra

Una investigación con fuentes: `research` no tuvo acceso a la web. Tampoco muestra qué hace el equipo con el veredicto, que es de T-N14.3.3, ni una corrida con otro agente o en Windows.
