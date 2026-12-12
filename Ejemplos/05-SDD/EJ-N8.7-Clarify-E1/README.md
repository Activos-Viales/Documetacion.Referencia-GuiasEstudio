# EJ-N8.7 · Clarify sobre la spec del alta de tramo (E1)

**Tema:** T-N8.2.3 (aclarar, SK-3, opcional). Guía 5, «SDD (Spec Kit)».

**Qué muestra.** `/speckit-clarify` revisa la spec de EJ-N8.6, se hace hasta cinco preguntas y escribe cada respuesta en la spec: una sección `## Clarifications` con la fecha, y los cambios en las historias, los requisitos y los supuestos. Antes de planificar, corrige lo que el agente había completado por su cuenta en SK-2 (el formato del código, la ruta, las superficies y la superposición).

**Las respuestas del practicante,** en `respuestas-clarify.md`, son ILUSTRATIVAS y se escribieron **antes** de correr clarify, sin ver sus preguntas, a partir de la hoja de requisitos del caso. Como la sesión corrió sin interfaz interactiva, se le pasaron en la consigna. Con una sesión interactiva, el lector contesta cada pregunta cuando aparece.

**Qué hay en la carpeta.** El repositorio de trabajo después de SK-3, sin `.git`, más `respuestas-clarify.md`. La spec aclarada es `specs/001-alta-tramo/spec.md`. Para ver qué cambió, compará con la de EJ-N8.6:

```bash
diff -u ../EJ-N8.6-Spec-E1/specs/001-alta-tramo/spec.md specs/001-alta-tramo/spec.md
```

**Lo que quedó abierto:** clarify contesta cinco preguntas como máximo, y dejó tres pendientes y una diferencia con las respuestas, que lista en su informe (en `SALIDA.md`). El propio comando recomienda otra vuelta antes de `/speckit-plan`.

**Cómo se reproduce:** sobre el repo de EJ-N8.6, en Claude Code: `/speckit-clarify`, y contestar cada pregunta.
