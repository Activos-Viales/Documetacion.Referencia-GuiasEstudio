# Tradicional frente a SDD: la tabla B ↔ C (EJ-N8.12)

Este documento **resume y remite**. El contraste entre la línea tradicional (B, la guía 3) y el desarrollo guiado por specs con Spec Kit (C, la guía 5, «SDD (Spec Kit)») lo enseña la guía 5 en T-N8.1.1, «SDD y sus vecinos», que es su tema dueño. Aquí queda sólo la tabla, para tenerla a mano, con el ancla de cada fila.

**Cómo se lee.** Lado a lado. Ninguna fila dice que una línea se convierte en la otra ni que una «baja» a la otra: son dos formas de llegar a la misma funcionalidad. Las equivalencias entre filas son analogías, criterio de esta guía.

**Las fuentes.** B, los temas de la guía 3 (y dos de la guía 2) y sus ejemplos en `Ejemplos/03-Tradicional/`. C, Spec Kit en la etiqueta `v1.4.9` (https://github.com/github/spec-kit/tree/v1.4.9), licencia MIT, «Copyright GitHub, Inc.» (`LICENSE`). Las rutas de C son de ese repositorio, con su línea.

## Índice

1. [La tabla](#1-la-tabla)
2. [Las anclas de cada fila](#2-las-anclas-de-cada-fila)
3. [Lo que la tabla no dice](#3-lo-que-la-tabla-no-dice)

## 1. La tabla

| Eje | B · tradicional (guía 3) | C · SDD con Spec Kit 1.4.9 (guía 5) |
| --- | --- | --- |
| Punto de partida | Un problema: visión, Product Goal y épicas | Una funcionalidad descrita en una frase |
| Qué fija el comportamiento | La historia de usuario y sus criterios «dado, cuando, entonces» | `spec.md`: historias, escenarios de aceptación, requisitos `FR-###` y criterios de éxito `SC-###` |
| Reglas de siempre | La definición de terminado | La constitución (analogía: inferencia de esta guía) |
| Dudas | El refinamiento | Clarify (`/speckit.clarify`, opcional), que escribe las respuestas en la spec |
| Diseño técnico y tareas | El análisis técnico y las tareas por capa | `plan.md` y `tasks.md` |
| Comprobar que está hecho | Los criterios demostrados ante un compañero | Las pruebas, pedidas en la spec y corridas, y la matriz criterio → prueba (criterio de esta guía). Converge contrasta el código con la spec, el plan y las tareas, y no corre pruebas |
| Un cambio | Un ítem nuevo en el backlog | Una spec nueva o una spec revisada |
| Lo que C no trae | Product Backlog, Sprint, asignación y eventos | Ni su `README.md` ni sus plantillas los nombran; `tasks-template.md` esboza sólo un reparto de historias entre desarrolladores («Parallel Team Strategy») |
| Fijo en los dos | El esqueleto de la solución, el entorno, el contrato de la API, el terminado y los datos inventados del caso | ídem |

## 2. Las anclas de cada fila

| Eje | Ancla de B | Ancla de C (`v1.4.9`) |
| --- | --- | --- |
| Punto de partida | T-N7.2.2, T-N7.2.3 y T-N7.3.1; `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md`, pasos 2 a 4 | `templates/commands/specify.md:2`: «Create or update the feature specification from a natural language feature description» |
| Qué fija el comportamiento | T-N7.3.3 y T-N7.3.4; `EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md:24` | `templates/spec-template.md:11` («User Scenarios & Testing *(mandatory)*»), `:36` (Given/When/Then), `:90` (`FR-001`) y `:115` (`SC-001`) |
| Reglas de siempre | T-N5.6.3 (guía 2) | `templates/constitution-template.md:4` («Core Principles»); `README.md:105-106`: «Create a constitution once per project and repeat the remaining steps for each feature». Que cumpla el papel de la definición de terminado es inferencia de esta guía |
| Dudas | T-N7.5.2 | `templates/commands/clarify.md:2`: «asking up to 5 highly targeted clarification questions and encoding answers back into the spec». Es una analogía: el refinamiento es una actividad continua del equipo, y clarify, un paso del ciclo |
| Diseño técnico y tareas | T-N7.4.1 y T-N7.4.2; `EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md` | `templates/commands/plan.md:2` y `templates/commands/tasks.md:2` |
| Comprobar que está hecho | T-N7.3.4 («¿Cómo sabe un compañero que la historia está cumplida?») y T-N5.6.4 (guía 2) | `templates/spec-template.md:11`; `templates/commands/converge.md:2`: «Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md». La matriz es de T-N8.4.1 |
| Un cambio | T-N7.5.1; `EJ-N7.8-Backlog-Priorizado/Backlog-Priorizado.md` | `docs/how-to/evolving-specs.md:3` («when requirements change») y `:28` («whether to create a new feature directory or revise retained artifacts»); en la guía 5, T-N8.4.2 |
| Lo que C no trae | U-N7.5 y U-N7.6 | `templates/tasks-template.md:231`. Búsqueda de «backlog», «sprint» y «scrum» (palabra entera, sin mayúsculas) en todo el repositorio: ninguna en `README.md` ni en `templates/`; en `docs/`, una sola, la de un proyecto de la comunidad (`docs/community/friends.md:30`). Las demás no hablan del ciclo: dos extensiones de terceros del catálogo de la comunidad (`extensions/catalog.community.json`), el backlog del propio proyecto en un boletín (`newsletters/2026-August.md:11`) y el texto de una prueba («/plan the sprint», `tests/integrations/test_integration_goose.py:156`) |
| Fijo en los dos | Criterio de esta guía: lo enseña T-N8.1.1 | ídem |

## 3. Lo que la tabla no dice

- **No dice cuál conviene.** Cuándo una funcionalidad lleva spec y cuándo alcanza con un issue lo trata la guía 5 en T-N8.0.3.
- **No dice que converge compruebe el comportamiento.** Contrasta lo escrito con el código y agrega las tareas que faltan; comprobar es correr las pruebas y llenar la matriz (T-N8.4.1).
- **No compara la misma funcionalidad hecha de las dos formas.** Esa comparación, sobre el alta de un tramo del caso, es `Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md` (EJ-N8.10), A CONSTRUIR.
- **No trae el esquema del ciclo de vida clásico frente al SDD** que vive junto a esta tabla en T-N8.1.1: esa otra tabla va en el texto de la guía.
