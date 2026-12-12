# EJ-N4.9 · Un flujo de usuario documentado que ya existe: FLU-03, el alta de una reserva

**Qué demuestra.** Cómo se escribe un flujo de usuario con sus ramas de error: un diagrama `mermaid` con los pasos, las decisiones (rombos) y un estado en cada caja, seguido de lo que el diagrama fija y un mockup no. Es de otro dominio (la reserva de salas): se copia el patrón, no el contenido. EJ-N4.10 escribe con ese patrón el flujo del alta de un tramo.

**Tema.** T-N4.2.1 (flujo de usuario), en el capítulo de U-N4.2. La guía de UX define también los seis estados mínimos que usa T-N4.2.2.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-Documentos
- Revisión: `19fa5b9b4edd788e3c94485f5fa160e2df16af5d` (`HEAD` de `main` el 2026-12-09). El último commit que tocó el archivo es `82b2fe1fdf1b067ce22261d7643d4b548c912e75` (2026-09-28).
- Archivo: `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md`, líneas 197 a 232 (el flujo `FLU-03` y lo que fija); además, la línea 38 (qué es un flujo de usuario), la 103 (los seis estados mínimos) y las 236 a 258 (el diagrama de estados de la misma pantalla).

**Cómo se corre.** Es un documento: no hay nada que compilar. `SALIDA.md` muestra el fragmento en la revisión fijada y lo mide con `sed`, `grep` y `sort` (cuántas transiciones, qué decisiones, qué ramas y qué estados nombra).

**Lo que no se comprobó** (SIN VERIFICAR): que el `mermaid` se dibuje sin errores; no hay un intérprete de `mermaid` en las imágenes de este ejemplo.
