# Idea Intake: Puntaje de prioridad de reparación por tramo

- **Slug**: prioridad-de-reparacion
- **Created**: 2026-12-10
- **Source**: pasted text
- **Type**: new-capability

## Idea (as captured)

> «Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área
> de los bacheos sin reparar, y ordene qué tramo conviene reparar primero.»

## Restated

Se propone que el Sistema de Activos Viales calcule de forma automática, para cada tramo, un
puntaje de prioridad a partir de la cantidad y el área de sus bacheos sin reparar, y que presente
los tramos ordenados según ese puntaje para indicar cuál conviene reparar primero.

## Origin & Context

- **Raised by**: [NEEDS CLARIFICATION: quién pidió la funcionalidad (área, rol o persona del organismo)]
- **Trigger**: [NEEDS CLARIFICATION: qué la motivó — p. ej. hoy la priorización se hace a mano, reclamos, presupuesto limitado, planificación de cuadrillas]
- **Contexto del repositorio**: el repositorio es el esqueleto con Spec Kit y la constitución
  1.0.0 (capas `Tramos.*`, PostgreSQL con PostGIS). No existe todavía código ni especificación
  sobre bacheos ni sobre prioridades; el concepto de «tramo» aparece sólo como nombre de las capas.
  Los datos del caso son ILUSTRATIVOS.

## First-Glance Unknowns

- [NEEDS CLARIFICATION: ¿existe ya en el sistema (o en otra especificación) el registro de bacheos por tramo, con su área y su estado «reparado / sin reparar»? ¿O hay que incorporarlo antes?]
- [NEEDS CLARIFICATION: ¿cómo se combinan cantidad y área en el puntaje (fórmula, pesos, normalización por longitud del tramo u otro criterio)? ¿Quién define y puede cambiar esa fórmula?]
- [NEEDS CLARIFICATION: ¿intervienen otros factores además de cantidad y área (tránsito, jerarquía de la vía, antigüedad del bache, profundidad)? ¿O deben quedar explícitamente fuera?]
- [NEEDS CLARIFICATION: «calcule solo» — ¿significa automático (sin intervención manual), y cuándo se recalcula: al consultar, al registrar o reparar un bache, periódicamente?]
- [NEEDS CLARIFICATION: ¿cómo se desempatan tramos con igual puntaje?]
- [NEEDS CLARIFICATION: ¿quién consume el orden resultante (panel, API, reporte) y qué hace con él? ¿Es una recomendación o una decisión vinculante?]
- [NEEDS CLARIFICATION: ¿el puntaje se guarda (y entonces su cálculo es una escritura sujeta a trazabilidad de fecha y autor) o se calcula al vuelo?]
- [NEEDS CLARIFICATION: unidades y origen del área de un bache (m², medida en campo, derivada de la geometría PostGIS)?]
