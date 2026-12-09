# EJ-N8.8 · Plan, checklist, tareas y analyze del alta de tramo (E1)

**Temas:** T-N8.3.1 (planificar, SK-4), T-N8.3.2 (tareas, SK-6) y T-N8.3.4 (checklist, SK-5, y analyze, SK-7, los dos opcionales). Guía 5, «SDD (Spec Kit)».

**Qué muestra.** Sobre la spec aclarada de EJ-N8.7, el recorrido del diseño hasta antes de escribir código:
- una segunda vuelta de `/speckit-clarify`, que recomendó la primera;
- `/speckit-plan`, que deja `plan.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml` y `quickstart.md`;
- `/speckit-checklist`, que deja `checklists/api.md`: preguntas sobre los requisitos, no sobre el código;
- `/speckit-tasks`, que deja `tasks.md`;
- `/speckit-analyze`, que no escribe nada e informa si la spec, el plan y las tareas dicen lo mismo, dos veces, antes y después de que la persona decidiera sobre el primer informe.

**Qué hay en la carpeta.**
- El repositorio después del último paso, sin `.git`. Lo nuevo está en `specs/001-alta-tramo/`.
- `respuestas-clarify-2.md` y `decisiones-sobre-analyze.md`: lo que escribió la persona. Son ILUSTRATIVOS.
- `analyze-1.md` y `analyze-2.md`: los dos informes de analyze, completos.
- `sesiones/`: cada sesión con el agente, pasada a texto.
- `SALIDA.md`: las consignas literales, los informes del agente y lo que cambió en cada paso.

**Para comparar** con la spec de EJ-N8.7:

```bash
diff -u ../EJ-N8.7-Clarify-E1/specs/001-alta-tramo/spec.md specs/001-alta-tramo/spec.md
```

**Cómo se reproduce.** Sobre el repo de EJ-N8.7, en Claude Code, se corren en orden `/speckit-clarify`, `/speckit-plan`, `/speckit-checklist`, `/speckit-tasks` y `/speckit-analyze`, con los textos de `SALIDA.md`. El agente no da dos veces el mismo resultado: lo tuyo va a diferir en el detalle.

**Lo que sigue:** `/speckit-implement`, en EJ-N8.9.
