# Idea Research: Puntaje de prioridad de reparación por tramo

- **Slug**: prioridad-de-reparacion
- **Created**: 2026-12-10
- **Evidence confidence (overall)**: low

> Alcance de la evidencia: en esta sesión no se consultó ninguna fuente web. La evidencia interna
> proviene sólo del repositorio. La evidencia externa (prácticas de gestión de pavimentos) es
> conocimiento general del dominio, **no verificado en esta sesión**: se cita por nombre de norma o
> herramienta y queda marcada como tal. Los datos del caso son ILUSTRATIVOS.

## Users & Demand

- No hay ninguna señal de demanda registrada: ni tickets, ni entrevistas, ni datos de uso, ni
  pedido con autor. La intake deja «Raised by» y «Trigger» como `NEEDS CLARIFICATION` —
  [source: `.specify/assessments/prioridad-de-reparacion/intake.md`, líneas 21–22] (confidence: high,
  cited — lo que es seguro es que la evidencia *falta*)
- Los usuarios probables son quienes planifican la conservación vial (jefatura de mantenimiento,
  programación de cuadrillas) y deciden en qué tramos gastar un presupuesto limitado —
  [ASSUMPTION] (confidence: low)
- La necesidad que se *dice* («ordenar qué tramo conviene reparar primero») está; no hay ningún
  *comportamiento observado* (por ejemplo, una planilla manual de priorización que hoy se use)
  que la respalde — [ASSUMPTION: no se encontró ningún artefacto así en el repositorio] (confidence: medium)

## Prior Art

- **Interna — nada que reutilizar.** El repositorio es el esqueleto de seis capas `Tramos.*`.
  Cada capa tiene sólo una clase marcadora `Capa` («No es lógica del caso»), y la WebAPI expone
  sólo `GET /capas`. No hay entidad Tramo, ni Bache, ni geometría persistida, ni migraciones —
  [source: `src/EJ-N1.11.Tramos.*/Capa.cs`, `src/EJ-N1.11.Tramos.WebAPI/Program.cs`] (confidence: high, cited)
- **Interna — no hay specs ni decisiones anteriores.** `.specify/` sólo tiene la constitución, las
  plantillas y esta evaluación; no existe `specs/`. El README anuncia que la próxima spec
  (EJ-N8.6) será el **alta de tramo**, de modo que hoy ni siquiera existe el tramo como dato —
  [source: `README.md` línea 26; listado de `.specify/`] (confidence: high, cited)
- **Externa — índice de condición del pavimento (PCI, norma ASTM D6433).** Es la práctica estándar
  para puntuar un tramo (0–100). Combina el **tipo** de falla, su **severidad** (baja, media, alta) y
  su **densidad** (cantidad o área de la falla dividida por el área de la muestra) con curvas de
  valores deducibles. El bache es una de unas veinte fallas; el puntaje no sale del bache solo —
  [source: conocimiento del dominio, ASTM D6433 — NO VERIFICADO en esta sesión] (confidence: medium)
- **Externa — sistemas de gestión de pavimentos (PAVER del USACE; HDM-4 del Banco Mundial).**
  Priorizan con condición + tránsito + jerarquía de la vía + costo y beneficio de la
  intervención, no con condición sola. HDM-4 es un análisis económico del ciclo de vida —
  [source: conocimiento del dominio — NO VERIFICADO] (confidence: medium)
- **Externa — la atención de baches suele ser mantenimiento de rutina o de emergencia.** Muchas
  administraciones atienden los baches por criterios de **seguridad** (profundidad, ubicación en
  la huella de rodamiento, velocidad de la vía) y tiempos de respuesta, y no los agregan por tramo
  para priorizar obras — [source: conocimiento del dominio — NO VERIFICADO] (confidence: low)
- **Lección del antecedente:** las fórmulas de «cantidad × área» sin normalizar se dejaron de lado
  en la práctica a favor de la densidad y la severidad, porque premian a los tramos largos y
  ocultan los baches pocos pero peligrosos — [ASSUMPTION, inferida de los antecedentes anteriores] (confidence: low)

## Market & Context

- **La alternativa de hoy** (probable): priorizar a mano, con el criterio de la jefatura,
  recorridas, reclamos de vecinos o planillas — [ASSUMPTION; NEEDS CLARIFICATION abajo] (confidence: low)
- **Costo de no hacer nada:** los baches crecen con el agua y el tránsito, así que la reparación
  tardía cuesta más; además hay riesgo de siniestros y reclamos por daños — [source: conocimiento
  del dominio — NO VERIFICADO] (confidence: medium). En este organismo no hay cifras que lo
  cuantifiquen — [NEEDS CLARIFICATION]
- Existen herramientas abiertas de gestión de pavimentos y extensiones de QGIS que podrían
  cubrir parte de la necesidad sin desarrollo propio — [ASSUMPTION — no relevado] (confidence: low)

## Data & Constraints

- **Falta el dato de entrada.** No hay registro de baches por tramo, ni área, ni estado
  «reparado / sin reparar». Esta funcionalidad depende de al menos dos capacidades anteriores
  (alta de tramo y registro de bacheos) — [source: repositorio; `intake.md` línea 30] (confidence: high, cited)
- **Volúmenes:** cantidad de tramos, de baches por tramo y frecuencia de relevamiento:
  desconocidos — [NEEDS CLARIFICATION]
- **Constitución — la regla va en el centro:** el cálculo del puntaje y el orden son reglas de
  negocio. Deben vivir en `Tramos.Application`/`Domain`, probarse sin base ni pantalla y exponerse
  primero en la API (con OpenAPI) y después en el panel — [source: `.specify/memory/constitution.md`,
  principios III y IV] (confidence: high, cited)
- **Constitución — trazabilidad:** si el puntaje se *guarda*, cada recálculo es una escritura con
  fecha y autor asignados por el servidor. Si se calcula al vuelo, no hay escritura — [source:
  constitución, principio VII] (confidence: high, cited)
- **Constitución — PostGIS:** si el área sale de la geometría (`ST_Area` sobre un polígono del
  bache), la regla depende de la base y requiere pruebas de integración contra PostGIS real. Las
  áreas en grados (SRID 4326) no sirven sin proyección o `geography` — [source: constitución,
  principios V y VI; comportamiento de PostGIS — NO VERIFICADO en esta sesión] (confidence: medium)
- **Constitución — requisitos:** la regla de priorización tendrá que escribirse como historia
  «dado, cuando, entonces» verificable, incluido el desempate — [source: constitución, principio VIII]
  (confidence: high, cited)
- **Pila disponible:** NetTopologySuite 2.6.0 ya está fijado para la geometría del Domain, así que
  no hace falta una librería nueva para calcular áreas en memoria — [source: `Directory.Packages.props`,
  grupo «Guia 1 - geometria»] (confidence: high, cited)

## Evidence Against the Idea

- **No hay demanda documentada.** No consta quién la pide ni por qué, así que no se puede
  distinguir una necesidad real de una ocurrencia — [source: `intake.md` líneas 21–22] (confidence: high)
- **No es construible todavía.** Faltan el tramo, el bache, su área y su estado. Antes que el
  puntaje hay que construir y poblar el registro de bacheos; sin datos relevados, el ranking ordena
  nada — [source: repositorio, `README.md`] (confidence: high)
- **El criterio propuesto es un indicador débil.** Cantidad y área de baches sin normalizar por
  longitud o superficie del tramo favorecen a los tramos largos; sin severidad ni profundidad,
  pueden poner por delante tramos con muchos baches superficiales y dejar atrás uno con pocos
  baches peligrosos. La práctica estándar (PCI, HDM-4) usa densidad, severidad, tránsito y
  jerarquía — [source: conocimiento del dominio — NO VERIFICADO] (confidence: medium)
- **Riesgo de dar falsa precisión.** Un orden automático y único puede leerse como decisión cuando
  sólo es una recomendación. Si la jefatura sigue priorizando por otros factores (reclamos,
  política, cuadrillas disponibles), el ranking no se usa — [ASSUMPTION] (confidence: low)
- **El bache quizás no es la unidad de priorización correcta.** Si los baches se atienden como
  bacheo de rutina por seguridad, priorizar *tramos* por baches mezcla mantenimiento rutinario con
  planificación de obras — [ASSUMPTION] (confidence: low)

## Gaps & Open Questions

- [NEEDS CLARIFICATION: quién pidió la funcionalidad y qué problema concreto la motivó; si hay hoy una planilla o un procedimiento manual de priorización que se pueda observar]
- [NEEDS CLARIFICATION: si el registro de bacheos (con área, estado y vínculo al tramo) está planificado como especificación aparte y en qué orden respecto del alta de tramo (EJ-N8.6)]
- [NEEDS CLARIFICATION: cuántos tramos y baches se esperan, y con qué frecuencia se relevan]
- [NEEDS CLARIFICATION: si el organismo ya usa un índice de condición (PCI u otro) o una norma provincial/nacional de priorización que la funcionalidad deba respetar]
- [NEEDS CLARIFICATION: si la severidad o la profundidad del bache se relevan; si no, el puntaje sólo puede usar cantidad y área]
- [NEEDS CLARIFICATION: el costo actual de no priorizar (reclamos, siniestros, sobrecostos), para dimensionar el beneficio]
- [NEEDS CLARIFICATION: las preguntas abiertas de la intake sobre fórmula, recálculo, desempate, consumidor, persistencia y unidades del área siguen vigentes; esta investigación no las resuelve]

## Sources

- `.specify/assessments/prioridad-de-reparacion/intake.md` (host: repositorio local, policy: n/a — archivo interno, leído como dato)
- `.specify/memory/constitution.md` v1.0.0 (host: repositorio local, policy: n/a)
- `README.md` (host: repositorio local, policy: n/a)
- `src/EJ-N1.11.Tramos.*/Capa.cs`, `src/EJ-N1.11.Tramos.WebAPI/Program.cs` (host: repositorio local, policy: n/a)
- `Directory.Packages.props` (host: repositorio local, policy: n/a)
- ASTM D6433 (PCI), PAVER (USACE), HDM-4 (Banco Mundial): citadas por nombre desde el conocimiento del dominio; **no se consultó ninguna URL** (policy: n/a — no se hizo ningún fetch; tratar como no verificadas)
