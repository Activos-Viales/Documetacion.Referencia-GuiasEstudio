# Problem Definition: Decidir qué tramo reparar primero sin un criterio común y verificable

- **Slug**: prioridad-de-reparacion
- **Created**: 2026-12-10
- **Inputs used**: intake.md, research.md

> Nota de encuadre: la idea llegó formulada como solución («que el sistema calcule un puntaje por
> cantidad y área de bacheos y ordene los tramos»). Este documento reconstruye el problema que esa
> solución pretende resolver y deja la forma de resolverlo (puntaje, fórmula, ranking u otra) para
> `/speckit-assess-shape`. La evidencia de la investigación tiene confianza **baja** en conjunto y
> los datos del caso son ILUSTRATIVOS.

## Problem Statement

Quienes planifican la conservación vial deben decidir en qué tramo invertir primero recursos de
reparación limitados, pero hoy —por lo que se supone— lo deciden sin un criterio común, explícito y
basado en el estado relevado de los tramos, de modo que la elección es difícil de justificar, de
repetir y de comparar entre tramos. Importa porque la reparación tardía de baches cuesta más y
aumenta el riesgo de siniestros y reclamos [research: conocimiento del dominio — NO VERIFICADO];
el disparador concreto de que importe *ahora* no está documentado
[NEEDS CLARIFICATION: trigger de la intake].

## Affected Users & Stakeholders

- **Users**: responsables de planificar la conservación vial (jefatura de mantenimiento,
  programación de cuadrillas) — deben elegir el orden de reparación de los tramos y justificarlo
  [research: ASSUMPTION, confianza baja; NEEDS CLARIFICATION: confirmar rol y persona que lo pidió].
- **Users (indirectos)**: usuarios de la vía y vecinos — sufren las consecuencias de los baches no
  reparados (daños, riesgo de siniestros) y hoy canalizan su presión mediante reclamos
  [research: ASSUMPTION / conocimiento del dominio — NO VERIFICADO].
- **Stakeholders**: autoridad del organismo que asigna el presupuesto de conservación — decide
  cuánto se gasta y necesita poder justificar dónde [NEEDS CLARIFICATION: quién es y si participa].
- **Stakeholders**: equipo que releva y registra los baches — su trabajo es la fuente de cualquier
  criterio basado en el estado del tramo; hoy ese registro no existe en el sistema
  [research: repositorio, confianza alta].
- **Stakeholders**: equipo de desarrollo del Sistema de Activos Viales — sujeto a la constitución
  1.0.0 (reglas de negocio en el centro, trazabilidad, requisitos verificables «dado, cuando,
  entonces») [research: constitución, confianza alta].

## Goals

- Que la decisión de qué tramo reparar primero se apoye en el estado relevado de los tramos y no
  sólo en el criterio personal, la recorrida o el reclamo más reciente.
- Que el criterio de prioridad sea explícito, conocido por quienes deciden y aplicado igual a
  todos los tramos, de modo que dos personas con los mismos datos lleguen al mismo orden.
- Que cada prioridad pueda explicarse (por qué este tramo va antes que aquel) ante la autoridad,
  los vecinos o una auditoría.
- Que la prioridad refleje el estado actual: que no quede desactualizada cuando cambia el estado
  de los baches de un tramo.

## Non-Goals

- Construir el alta de tramo o el registro de bacheos (con área, estado y vínculo al tramo): son
  precondiciones de este problema y se tratan como capacidades aparte (EJ-N8.6 y otra por definir)
  [research: confianza alta].
- Reemplazar la decisión humana: lo que se busque aquí informa la decisión; no la toma ni la
  vuelve vinculante [NEEDS CLARIFICATION: confirmar que es recomendación y no decisión].
- La atención de baches de emergencia o por seguridad inmediata (bacheo de rutina con tiempos de
  respuesta), que sigue sus propios criterios [research: ASSUMPTION, confianza baja].
- La programación de cuadrillas, el presupuesto y el análisis económico de ciclo de vida de las
  intervenciones (al estilo HDM-4).
- Un índice de condición completo del pavimento con todas las fallas (al estilo PCI, ASTM D6433),
  salvo que el organismo ya lo exija [NEEDS CLARIFICATION: norma vigente].

## Success Metrics

- Proporción de decisiones de reparación de tramos que se toman con un criterio documentado y
  basado en datos relevados (baseline: desconocido; se presume cercano a 0 %
  [NEEDS CLARIFICATION: procedimiento actual]).
- Tiempo que lleva preparar el orden de prioridad de los tramos para un período de planificación
  (baseline: desconocido [NEEDS CLARIFICATION]).
- Coincidencia entre el orden que surge del criterio y el que la jefatura termina ejecutando, y
  motivos de las desviaciones (baseline: no aplica todavía; métrica de adopción y de validez del
  criterio).
- Reproducibilidad: con los mismos datos, el mismo orden, siempre (baseline: no medible hoy; meta
  binaria, verificable por pruebas).
- Reclamos y siniestros atribuidos a baches en tramos de alta prioridad no atendidos
  (baseline: desconocido [NEEDS CLARIFICATION]; señal de resultado de largo plazo, influida por
  muchos otros factores).
- Confianza de quienes deciden en que el orden es razonable y explicable — **cualitativa**,
  por entrevista o encuesta tras un período de uso (baseline: desconocido).

## Cost of Inaction

Si no se hace nada, la priorización sigue como esté hoy —probablemente manual, por criterio de la
jefatura, recorridas, reclamos o planillas [research: ASSUMPTION, confianza baja]—: decisiones
difíciles de justificar y repetir, y riesgo de que tramos deteriorados esperen mientras se
atienden otros por presión del momento; los baches crecen con el agua y el tránsito, lo que
encarece la reparación tardía y aumenta el riesgo de siniestros y reclamos por daños
[research: conocimiento del dominio — NO VERIFICADO]. No hay cifras del organismo que cuantifiquen
ese costo [NEEDS CLARIFICATION]. A la vez, como hoy no existen el tramo ni el registro de bacheos
en el sistema, la inacción sobre *esta* capacidad no tiene costo inmediato adicional: el cuello de
botella real está en los datos de entrada [research: confianza alta]. Tampoco hay demanda
documentada, por lo que el costo de no hacerla podría ser bajo [research: confianza alta en que la
evidencia falta].

## Open Questions

- [NEEDS CLARIFICATION: quién pidió la funcionalidad (área, rol o persona) y qué la motivó ahora]
- [NEEDS CLARIFICATION: cómo se prioriza hoy (planilla, criterio de la jefatura, reclamos) y si ese procedimiento puede observarse]
- [NEEDS CLARIFICATION: si el registro de bacheos (área, estado, vínculo al tramo) está planificado como especificación aparte y en qué orden respecto del alta de tramo (EJ-N8.6)]
- [NEEDS CLARIFICATION: si el organismo usa ya un índice de condición (PCI u otro) o una norma provincial/nacional de priorización que deba respetarse]
- [NEEDS CLARIFICATION: qué factores debe considerar la prioridad además de cantidad y área (severidad, profundidad, tránsito, jerarquía de la vía, antigüedad) y cuáles se relevan efectivamente]
- [NEEDS CLARIFICATION: si la prioridad es una recomendación o una decisión vinculante, y quién la consume y para qué]
- [NEEDS CLARIFICATION: quién define y puede cambiar el criterio de prioridad]
- [NEEDS CLARIFICATION: cuándo debe reflejar la prioridad un cambio en el estado de los baches]
- [NEEDS CLARIFICATION: cómo se resuelven los empates entre tramos]
- [NEEDS CLARIFICATION: cuántos tramos y baches se esperan y con qué frecuencia se relevan]
- [NEEDS CLARIFICATION: unidades y origen del área de un bache (medida en campo o derivada de la geometría)]
- [NEEDS CLARIFICATION: costo actual de no priorizar (reclamos, siniestros, sobrecostos) para dimensionar el beneficio]
