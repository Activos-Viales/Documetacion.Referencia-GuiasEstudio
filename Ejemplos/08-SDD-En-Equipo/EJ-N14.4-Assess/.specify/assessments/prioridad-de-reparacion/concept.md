# Concept: Orden de reparación de tramos explicable y basado en el estado relevado

- **Slug**: prioridad-de-reparacion
- **Created**: 2026-12-10
- **Recommended option**: Option B — Orden explicable por densidad de baches sin reparar (condicionada: no antes de que existan el tramo y el registro de bacheos, y de confirmar la demanda)

> Encuadre: la evidencia de `research.md` tiene confianza **baja** en conjunto y los datos del caso
> son ILUSTRATIVOS. Los apetitos de abajo son presupuestos, no estimaciones, y suponen que las
> precondiciones (alta de tramo EJ-N8.6 y registro de bacheos con área, estado y vínculo al tramo)
> ya están construidas y pobladas; ninguna opción las incluye.

## Options

### Option A — No construir todavía: validar la necesidad con lo que ya existe
- **Sketch**: No se agrega ninguna capacidad de priorización al Sistema de Activos Viales por
  ahora. Se identifica a quien pidió la funcionalidad, se observa cómo se prioriza hoy (planilla,
  recorridas, reclamos) y, si hace falta un orden apoyado en datos antes de que existan el tramo y
  el bache en el sistema, se lo arma fuera del sistema (planilla compartida con un criterio escrito,
  o una herramienta abierta de gestión de pavimentos / extensión de QGIS, si se confirma que cubre
  la necesidad). Lo que se aprenda —factores que realmente se usan, quién decide, si el orden es
  recomendación o decisión— alimenta la especificación posterior.
- **Appetite**: small (días de entrevistas y observación; sin desarrollo)
- **Trade-offs**:
  - *Gana*: no invierte en una capacidad sin demanda documentada ni datos de entrada
    [research: confianza alta]; responde la mayoría de las `NEEDS CLARIFICATION` de `problem.md`
    antes de fijar un criterio; deja libre el orden natural de trabajo (tramo → bache → prioridad).
  - *Sacrifica*: no cumple por sí sola los objetivos de reproducibilidad ni de prioridad
    siempre actualizada dentro del sistema; una planilla puede divergir del registro oficial.
  - *Riesgos/incógnitas*: que no haya a quién preguntar (la demanda era una ocurrencia —también
    es un resultado útil); que la herramienta externa no exista o no encaje
    [research: ASSUMPTION — no relevado].
- **Rabbit holes**: convertir la validación en una evaluación formal de herramientas de gestión de
  pavimentos (PAVER, HDM-4) o en un relevamiento de normas; acotarlo a «cómo se decide hoy y qué
  haría falta para confiar en un orden».

### Option B — Orden explicable por densidad de baches sin reparar (lo mínimo que podría funcionar)
- **Sketch**: Quien planifica pide la lista de tramos y la recibe ordenada de mayor a menor
  necesidad de reparación según sus baches **sin reparar**, con el criterio aplicado igual a todos
  los tramos y normalizado por el tamaño del tramo (densidad, no cantidad o área crudas, para no
  premiar a los tramos largos [research: confianza media, NO VERIFICADO]). Cada tramo muestra *por
  qué* está donde está (cuántos baches, cuánta área, en relación con su tamaño) y el desempate es
  explícito. El orden se obtiene siempre del estado actual del registro, de modo que reparar o
  registrar un bache cambia el orden la próxima vez que se consulta. Se presenta como
  **recomendación**: no asigna cuadrillas ni bloquea decisiones. Primero disponible por la API y
  después en el panel, como pide la constitución.
- **Appetite**: small (días a una o dos semanas), **sólo una vez que existan las precondiciones**;
  sin ellas no es construible [research: confianza alta].
- **Trade-offs**:
  - *Gana*: cumple los cuatro objetivos de `problem.md` (basado en datos, explícito y
    reproducible, explicable, actualizado) con el menor alcance; criterio fácil de escribir como
    historias «dado, cuando, entonces» y de probar sin base ni pantalla; no introduce escrituras
    nuevas si no se guarda nada (evita el costo de trazabilidad del principio VII).
  - *Sacrifica*: ignora severidad, profundidad, tránsito y jerarquía de la vía; puede poner por
    delante un tramo con muchos baches superficiales y dejar atrás uno con pocos baches peligrosos
    [research: confianza media, NO VERIFICADO]; no guarda historia de prioridades.
  - *Riesgos/incógnitas*: falsa precisión (un orden único leído como decisión)
    [research: ASSUMPTION]; que la jefatura no lo use si prioriza por otros factores; que el área
    del bache no se releve o venga en unidades inconsistentes; que el organismo ya esté obligado a
    usar un índice como PCI [NEEDS CLARIFICATION].
- **Rabbit holes**:
  - Discutir la «fórmula correcta» y sus pesos: fijar un criterio simple, explícito y
    reemplazable; no hacerlo configurable por usuarios en esta versión.
  - Derivar el área del bache de la geometría en PostGIS (proyecciones, SRID 4326 en grados,
    pruebas de integración contra PostGIS real) en lugar de tomar el área relevada
    [research: confianza media].
  - Persistir el puntaje y su historia (trazabilidad de cada recálculo, invalidación).
  - Deslizarse hacia la Opción C agregando «sólo un factor más».

### Option C — Índice de condición multicriterio al estilo de los sistemas de gestión de pavimentos
- **Sketch**: El sistema calcula para cada tramo un índice de condición que combina tipo de falla,
  severidad y densidad (al estilo PCI, ASTM D6433), y lo cruza con tránsito y jerarquía de la vía
  para producir la prioridad; el criterio y sus pesos los administra el organismo. Quien planifica
  ve un índice comparable con la práctica del sector y un orden que considera más que los baches.
- **Appetite**: large (meses), más el costo —fuera del sistema— de relevar severidad, otras fallas,
  tránsito y jerarquía, que hoy no consta que se releven [NEEDS CLARIFICATION].
- **Trade-offs**:
  - *Gana*: criterio más defendible técnicamente ante una auditoría; evita el sesgo de «muchos
    baches superficiales»; alineado con la práctica estándar [research: confianza media, NO
    VERIFICADO].
  - *Sacrifica*: viola los non-goals de `problem.md` (índice completo tipo PCI, análisis de ciclo
    de vida tipo HDM-4) salvo que el organismo ya lo exija; depende de datos que no existen;
    mucho más difícil de explicar a vecinos y a la propia jefatura.
  - *Riesgos/incógnitas*: sin demanda documentada, es la opción con más riesgo de construir algo
    que nadie use; el relevamiento necesario puede costar más que el sistema.
- **Rabbit holes**: curvas de valores deducibles y su licencia/norma; administración de pesos y
  versiones del criterio; integración de tránsito; terminar reimplementando un sistema de gestión
  de pavimentos que podría adquirirse.

## Recommendation

**Opción B, condicionada, precedida por el trabajo de la Opción A.** La Opción B es la única que
cumple los cuatro objetivos de `problem.md` —decisión apoyada en datos relevados, criterio explícito
y reproducible, prioridad explicable, siempre actualizada— dentro de un apetito pequeño, y su métrica
de reproducibilidad se verifica por pruebas. La Opción C excede los non-goals y depende de datos que
no constan; la Opción A, sola, no cumple los objetivos dentro del sistema.

Pero la evidencia no alcanza para construir B **ahora**: no hay demanda documentada, y el tramo y el
registro de bacheos no existen todavía [research: confianza alta]. Por eso la recomendación es:

1. Hacer ya el trabajo de la Opción A (quién lo pide, cómo se prioriza hoy, si rige una norma o un
   índice, qué factores se relevan de verdad). Es barato y resuelve las preguntas que más cambian
   el concepto.
2. Construir B sólo si esa validación confirma la necesidad y después de que existan el alta de
   tramo (EJ-N8.6) y el registro de bacheos. Si la validación muestra que el organismo exige PCI
   u otro índice, reevaluar con la Opción C; si muestra que nadie lo necesita, no proceder.

Para `/speckit-assess-decide`, esto apunta más a **needs-clarification** que a un *go* inmediato.

## Out of Scope (for the recommended option)

- Alta de tramo y registro de bacheos (área, estado, vínculo al tramo): precondiciones, se tratan
  aparte (EJ-N8.6 y otra por definir).
- Tomar la decisión o volverla vinculante: el orden es una recomendación.
- Atención de baches de emergencia o por seguridad inmediata.
- Programación de cuadrillas, presupuesto y análisis económico de ciclo de vida (HDM-4).
- Índice de condición completo con todas las fallas (PCI, ASTM D6433).
- Severidad, profundidad, tránsito, jerarquía de la vía y antigüedad del bache como factores.
- Criterio configurable por usuarios (pesos, fórmulas editables) — *nuevo en este concepto*.
- Guardar el puntaje o la historia de prioridades — *nuevo en este concepto*.
- Calcular el área del bache a partir de la geometría en PostGIS; se usa el área relevada —
  *nuevo en este concepto*.

## Assumptions to Validate

- Hay alguien en el organismo que necesita este orden y lo usaría para planificar (hoy no hay
  demanda documentada).
- El organismo no está obligado a priorizar con PCI u otro índice o norma vigente.
- Un orden basado sólo en baches sin reparar, normalizado por el tamaño del tramo, es un criterio
  que la jefatura consideraría razonable como primera aproximación.
- El tramo tiene un tamaño conocido (longitud o superficie) con el cual normalizar.
- El registro de bacheos incluirá área con unidades consistentes (m²) y estado «reparado / sin
  reparar», y se relevará con una frecuencia que haga útil el orden.
- La cantidad de tramos y baches permite calcular el orden al consultar, sin guardarlo.
- La prioridad es una recomendación, no una decisión vinculante.
- Los baches se planifican por tramo (y no sólo como bacheo de rutina por seguridad), de modo que
  el tramo es la unidad correcta de priorización.
