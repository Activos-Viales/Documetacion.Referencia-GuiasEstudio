# EJ-N8.6 · La spec del alta de tramo (E1), desde una frase

**Tema:** T-N8.2.2 (especificar, SK-2). Guía 5, «SDD (Spec Kit)».

**Qué muestra.** `/speckit-specify` convierte una frase en `specs/001-alta-tramo/spec.md`: historias con prioridad, criterios «dado, cuando, entonces», requisitos `FR-…`, entidades, criterios de éxito y supuestos, más una lista de control de la calidad de la spec. La frase es la historia del alta de tramo del caso (HC-2), y **pide las pruebas**: cada criterio de aceptación tiene que quedar cubierto por una prueba automatizada, unitaria para las reglas e integración contra PostgreSQL con PostGIS real para lo que se guarda. Spec Kit no trae un paso de pruebas: si no se piden en la spec, no aparecen después.

**La versión mala.** El mismo comando con un pedido suelto, «Agregá el alta de tramos.», sobre una copia del mismo repositorio. Está en `version-mala/001-alta-tramos/`. Las dos corridas están en `SALIDA.md`, lado a lado.

**Qué hay en la carpeta.** El repositorio de trabajo después de SK-2, sin `.git`:
- lo de EJ-N8.5 (el esqueleto, `.specify/` con la constitución y `.claude/skills/`);
- `specs/001-alta-tramo/spec.md` y `specs/001-alta-tramo/checklists/requirements.md`;
- `.specify/feature.json`, que apunta a la carpeta de la funcionalidad;
- `version-mala/001-alta-tramos/`: la spec y la lista de control del pedido suelto.

**Cómo se reproduce:** sobre el repo de EJ-N8.5, en Claude Code:

```text
/speckit-specify <la frase de SALIDA.md>
```

**Ojo con la spec de esta carpeta:** el agente completó por su cuenta datos que el caso define de otro modo (el formato del código, las superficies, la superposición). Es lo que corrige EJ-N8.7 con clarify. Los datos del caso son ILUSTRATIVOS.

**Lo que sigue:** EJ-N8.7 (clarify) y, en la guía, el plan (EJ-N8.8). La historia P1 de esta spec es la que usa el ejemplo E2E desde la spec (EJ-N8.17).
