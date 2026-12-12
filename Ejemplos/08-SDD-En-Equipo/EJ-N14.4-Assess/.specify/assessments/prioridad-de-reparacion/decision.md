# Decision: Orden de reparación de tramos por densidad de baches sin reparar

- **Slug**: prioridad-de-reparacion
- **Decided**: 2026-12-10
- **Verdict**: needs-clarification
- **Artifacts reviewed**: intake.md | research.md | problem.md | concept.md (y `.specify/memory/constitution.md` v1.0.0 como referencia de encaje estratégico)

> Los datos del caso son ILUSTRATIVOS. La evidencia externa citada en `research.md` (PCI / ASTM
> D6433, PAVER, HDM-4) es conocimiento del dominio **no verificado** en esta evaluación.

## Scorecard

| Criterion | Rating | Justification |
|-----------|--------|---------------|
| Problem validity | adequate | El problema reconstruido (decidir qué tramo reparar sin un criterio común, explícito y verificable) es plausible y coherente con la práctica del sector, pero no hay quién lo haya pedido ni un disparador documentado (`problem.md`, `intake.md` líneas 21–22). |
| Evidence strength | weak | `research.md` declara confianza global **baja**: cero señales de demanda (ni tickets, ni entrevistas, ni procedimiento manual observado); la evidencia externa no está verificada; lo único con confianza alta es que la evidencia *falta* y que los datos de entrada no existen. |
| Value vs. inaction | unknown | El costo de no priorizar (sobrecostos, siniestros, reclamos) no está cuantificado para el organismo; además, mientras no existan el tramo ni el registro de bacheos, no hacer *esta* capacidad no tiene costo inmediato adicional (`problem.md`, «Cost of Inaction»). No se puede afirmar que resolverlo supere a no hacer nada. |
| Feasibility / appetite | adequate | La Opción B cabe en un apetito pequeño (días a dos semanas), se prueba sin base ni pantalla y no agrega escrituras; pero **no es construible hoy**: dependen de ella el alta de tramo (EJ-N8.6) y un registro de bacheos aún sin especificar (`concept.md`). |
| Strategic fit | adequate | Encaja con la constitución: regla en Application/Domain (III), API antes que panel (IV), cálculo al consultar sin persistir para evitar trazabilidad de escrituras (VII), criterio y desempate expresables como «dado, cuando, entonces» (VIII). No hay en el repositorio una hoja de ruta que la ubique; el README sólo anuncia el alta de tramo como próxima spec. |
| Risk posture | weak | Los riesgos están identificados pero no mitigados: construir algo sin demanda; criterio débil (ignora severidad y profundidad, puede postergar baches peligrosos); falsa precisión de un orden único; posible obligación de usar PCI u otra norma; área del bache con unidades u origen inconsistentes. La mitigación propuesta (Opción A) todavía no se hizo. |

## Verdict & Rationale

**needs-clarification.** La idea no puede ser *go*: la evidencia es **débil** (regla dura del gate) y el
valor frente a la inacción es **desconocido**. Tampoco corresponde *kill*: el problema es plausible
(validez *adequate*), el concepto recomendado es pequeño, explicable y encaja con la constitución, y
ninguna evidencia muestra que la necesidad no exista o que haya una alternativa mejor — sólo muestra
que nadie la ha confirmado todavía. El propio `concept.md` recomienda la Opción B **condicionada y
precedida por la Opción A** (validar la necesidad sin desarrollo), y esta decisión la adopta: lo que
bloquea es la falta de demanda documentada y de definición del criterio, no la viabilidad técnica.

Hay además una dependencia dura de orden: aun con demanda confirmada, la capacidad no se puede
especificar con criterios verificables mientras no estén definidos el tramo (EJ-N8.6) y el registro
de bacheos (área, estado «reparado / sin reparar», vínculo al tramo). Si la validación muestra que
nadie necesita este orden, la siguiente decisión debería ser **kill**; si muestra que el organismo
está obligado a usar PCI u otro índice, debe reevaluarse con la Opción C en `/speckit-assess-shape`.

Las calificaciones `unknown` (valor frente a inacción) y `weak` (evidencia, riesgos) se reconocen
explícitamente y son la razón de no avanzar.

## If needs-clarification

- **Blocking questions**:
  - [NEEDS CLARIFICATION: ¿quién pidió la funcionalidad (área, rol o persona) y qué la motivó ahora?]
  - [NEEDS CLARIFICATION: ¿cómo se prioriza hoy la reparación de tramos (planilla, criterio de la jefatura, recorridas, reclamos) y puede observarse ese procedimiento?]
  - [NEEDS CLARIFICATION: ¿rige alguna norma o índice obligatorio (PCI u otro, provincial o nacional) para priorizar?]
  - [NEEDS CLARIFICATION: ¿qué factores se relevan efectivamente por bache (área en m², severidad, profundidad) y cuáles considera relevantes quien decide?]
  - [NEEDS CLARIFICATION: ¿el orden es una recomendación o una decisión vinculante, y quién lo consume y para qué?]
  - [NEEDS CLARIFICATION: ¿el tramo es la unidad correcta de priorización, o los baches se atienden como bacheo de rutina por seguridad?]
  - [NEEDS CLARIFICATION: ¿está planificado el registro de bacheos como especificación propia, y en qué orden respecto del alta de tramo (EJ-N8.6)?]
  - [NEEDS CLARIFICATION: ¿hay alguna cifra del costo actual de no priorizar (reclamos, siniestros, sobrecostos) para dimensionar el valor?]
- **Revisit stage**: research — hacer el trabajo de la Opción A (entrevistar a quien lo pidió y observar la priorización actual), registrar la evidencia en `research.md`, y luego actualizar `problem.md` (define) y, si cambian los factores o rige una norma, `concept.md` (shape) antes de volver a decidir. Volver a decidir sólo después de que existan, al menos como especificaciones, el alta de tramo y el registro de bacheos.

## If go — Handoff to `/speckit-specify`

No aplica: el veredicto no es *go*. No se entrega nada a `/speckit-specify` para esta idea por ahora.
