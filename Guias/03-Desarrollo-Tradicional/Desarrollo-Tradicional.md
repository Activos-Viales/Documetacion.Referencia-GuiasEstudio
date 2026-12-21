---
doc_id: guia-03-desarrollo-tradicional
doc_type: study-guide
title: "Guía 3 · Desarrollo tradicional: disciplinas, Scrum y del problema a la tarea"
version: 0.7.0
status: borrador
origin: ai-assisted
confidence: "alta en lo citado del Plan de Trabajo y de la Scrum Guide (November 2020) y en lo verificado en cada SALIDA.md contra su plantilla; media en lo rotulado como criterio de esta guía; el render del gantt de EJ-N7.10 queda SIN VERIFICAR hasta su captura"
owner: "<responsable del repo de guías>"
last_review: 2026-12-21
audience: [practicante que tiene que pasar del problema del organismo a las tareas del equipo antes de escribir código]
prerequisites: ["Marco de referencia (01-Marco-De-Referencia: el caso, E7, E1, E2, C1, C3, los actores, I0 e I3)", "Guía 1: las capas (U-N1.2), para U-N7.4", "Guía 2: T-N5.1.4, U-N5.6 y U-N5.7, para el capítulo de pruebas", "Complemento de Entorno: U-N6.1 (la rama corta y su revisión), por remisión", "Complemento de Mapas y GIS: U-N9.1 y U-N9.2, por T-N7.3.2", "No pide C#"]
sdk_validado: "no aplica: la guía no tiene ejemplos con código"
traces: [U-N7.1, U-N7.2, U-N7.3, U-N7.4, U-N7.5, U-N7.6, U-N7.7, U-N7.8,
         T-N7.1.1, T-N7.1.2, T-N7.1.3, T-N7.1.4,
         T-N7.2.1, T-N7.2.2, T-N7.2.3,
         T-N7.3.1, T-N7.3.2, T-N7.3.3, T-N7.3.4,
         T-N7.4.1, T-N7.4.2, T-N7.4.3,
         T-N7.5.1, T-N7.5.2, T-N7.5.3,
         T-N7.6.1, T-N7.6.2, T-N7.6.3, T-N7.6.4, T-N7.6.5, T-N7.6.6,
         T-N7.7.1, T-N7.7.2, T-N7.7.3,
         T-N7.8.1, T-N7.8.2, T-N7.8.3,
         EJ-N7.1, EJ-N7.2, EJ-N7.3, EJ-N7.4, EJ-N7.5, EJ-N7.6, EJ-N7.7, EJ-N7.8, EJ-N7.9, EJ-N7.10, EJ-N7.11, EJ-N7.14]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Guias/05-Desarrollo-Con-SDD/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Guias/Complemento-Mapas-Y-GIS/, Ejemplos/03-Tradicional/, Integracion/ID-2-Misma-Porcion-B-Y-C/B-Tradicional/]
guia: 3
nucleos: [N7]
escenarios: [E7, E1, E2]
---

# Guía 3 · Desarrollo tradicional: disciplinas, Scrum y del problema a la tarea

<a id="indice"></a>
## Índice

- [Cómo leer esta guía](#g3-como-leer)
- [U-N7.1 Disciplinas, marcos y «tradicional»](#u-n7-1)
  - [T-N7.1.1 Seis disciplinas](#t-n7-1-1)
  - [T-N7.1.2 Disciplina no es marco](#t-n7-1-2)
  - [T-N7.1.3 Tradicional frente a Scrum](#t-n7-1-3)
  - [T-N7.1.4 Seis etapas del recorrido](#t-n7-1-4)
- [U-N7.2 Del problema al Product Goal](#u-n7-2)
  - [T-N7.2.1 Problema](#t-n7-2-1)
  - [T-N7.2.2 Visión](#t-n7-2-2)
  - [T-N7.2.3 Product Goal](#t-n7-2-3)
- [U-N7.3 Épicas, descubrimiento e historias](#u-n7-3)
  - [T-N7.3.1 Épica](#t-n7-3-1)
  - [T-N7.3.2 Descubrir funcionalidades](#t-n7-3-2)
  - [T-N7.3.3 Historia de usuario](#t-n7-3-3)
  - [T-N7.3.4 Criterio de aceptación](#t-n7-3-4)
- [U-N7.4 De la historia a la tarea técnica](#u-n7-4)
  - [T-N7.4.1 Análisis funcional y técnico](#t-n7-4-1)
  - [T-N7.4.2 Tarea técnica](#t-n7-4-2)
  - [T-N7.4.3 Porción vertical](#t-n7-4-3)
- [U-N7.5 Backlog, priorización e incrementos](#u-n7-5)
  - [T-N7.5.1 Product Backlog](#t-n7-5-1)
  - [T-N7.5.2 Refinamiento](#t-n7-5-2)
  - [T-N7.5.3 Incremento y terminado](#t-n7-5-3)
- [U-N7.7 Hitos, dependencias y riesgos por horas](#u-n7-7)
  - [T-N7.7.1 Hito](#t-n7-7-1)
  - [T-N7.7.2 Plan por horas](#t-n7-7-2)
  - [T-N7.7.3 Dependencias y riesgos](#t-n7-7-3)
- [U-N7.6 El Sprint](#u-n7-6)
  - [T-N7.6.1 Sprint Planning (opcional)](#t-n7-6-1)
  - [T-N7.6.2 Sprint Goal](#t-n7-6-2)
  - [T-N7.6.3 Sprint Backlog (opcional)](#t-n7-6-3)
  - [T-N7.6.4 Daily Scrum](#t-n7-6-4)
  - [T-N7.6.5 Sprint Review](#t-n7-6-5)
  - [T-N7.6.6 Retrospective (opcional)](#t-n7-6-6)
- [Las pruebas en la línea tradicional](#g3-pruebas)
- [U-N7.8 El traspaso: entregar y recibir un sistema](#u-n7-8)
  - [T-N7.8.1 Qué lleva el informe de traspaso y cómo se llena](#t-n7-8-1)
  - [T-N7.8.2 Recibir: levantar desde la etiqueta y verificar antes de cambiar](#t-n7-8-2)
  - [T-N7.8.3 Lo pendiente del caso como lista de trabajo heredada](#t-n7-8-3)

<a id="g3-como-leer"></a>
## Cómo leer esta guía

Sin marca PPS: este capítulo no es una unidad del temario ni es dueño de ningún tema. Se lee antes del capítulo 1, en cualquier ruta.

**Qué es.** La guía 3 enseña la línea B del proyecto, el desarrollo tradicional: cómo se baja de un problema del organismo vial a las tareas que implementa el equipo, antes de escribir código, con las disciplinas del desarrollo y con Scrum, un marco de trabajo para equipos que entregan por períodos cortos. Este capítulo no enseña un tema: dice cómo está armada la guía. Explica cómo se lee su lámina, qué caso sigue de punta a punta, cómo se usan sus ejemplos y sus plantillas, qué marca lleva cada tema para la PPS y qué quieren decir cuatro palabras del Plan de Trabajo que aparecen en todos los capítulos.

**Para quién.** El practicante de la práctica profesional supervisada (PPS) que todavía no escribió código, de cualquiera de los tres perfiles del Plan de Trabajo (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores); esas letras no son la línea B de esta guía: lo aclara «Atención con A, B y C», en la misma sección). Sirve en el escenario E7 del marco, «Del problema a las tareas del equipo»: qué hay que construir, en qué orden y con qué criterio de terminado ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). Los escenarios (E1 a E7) son situaciones típicas del caso y los contextos (C1 a C5), variantes que cambian la respuesta. Los define el marco una sola vez, y la guía los nombra por su id. También le sirve a quien entra sólo a [U-N7.3](#u-n7-3), por la ruta RL-3, la del grupo que integra IA en la aplicación ([0.4](#g3-como-leer-4)), antes de la guía 6. La guía no pide C#.

**Qué deja.** La guía entera deja el descenso de la línea B sobre la porción E1 → E2, que es el alta de un tramo con su superficie (E1) y el alta de un bacheo sobre ese tramo (E2):
- el problema, la visión y el Product Goal, que es el objetivo del producto en esta etapa;
- las épicas, y las historias con sus criterios «dado, cuando, entonces»;
- las tareas por capa que forman una porción vertical, una funcionalidad que atraviesa todas las capas;
- el Product Backlog ordenado en compromiso (el alcance de 60 h de la PPS), Bloques (sus ampliaciones) y horizonte (lo que queda para otros planes);
- el plan por horas de la porción, con sus Encuentros;
- el Sprint Goal del período que termina en el Encuentro 3;
- las pruebas que demuestran que la porción cumple;
- el traspaso del sistema, para el grupo que lo continúa.

Este capítulo deja algo más chico: saber ubicar cada uno de esos artefactos en la lámina y en el capítulo que lo enseña. Se comprueba con las tres preguntas del final de [0.1](#g3-como-leer-1).

**Qué hay que saber antes.**
- Del [Marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-resumen): el caso ([§1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)), los escenarios E1, E2 y E7 ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), el contexto C1 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), los actores ([§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) y las tres líneas A, B y C ([§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Del caso de estudio dado, las historias HC-1 a HC-9 ([§3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)).
- De la guía 1, sólo las capas, [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), que usa el capítulo 4. Se puede leer en paralelo.
- De la guía 2, [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4), [U-N5.6](../02-Pruebas/Pruebas.md#u-n5-6) y [U-N5.7](../02-Pruebas/Pruebas.md#u-n5-7), que aplica el capítulo 8.
- Del complemento de Mapas, [U-N9.1](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) y [U-N9.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2), antes de [T-N7.3.2](#t-n7-3-2), que usa su vocabulario de la geometría.

**Secciones.** [0.1 La lámina](#g3-como-leer-1) · [0.2 El caso, los ejemplos y la plantilla](#g3-como-leer-2) · [0.3 Cómo está armado cada capítulo](#g3-como-leer-3) · [0.4 La marca PPS y la ruta de la PPS](#g3-como-leer-4) · [0.5 Cuatro palabras del Plan de Trabajo](#g3-como-leer-5)

<a id="g3-como-leer-1"></a>
### 0.1 La lámina

![Guía 3 · Desarrollo tradicional: del problema a las tareas del equipo](LG-03-pantalla.png)

La lámina es una pizarra de la guía entera. Abre con la pregunta del primer paso, «¿Qué problema queremos resolver?», y baja de arriba abajo por **ocho pasos, uno por capítulo**. Cada paso tiene tres columnas:
- **Izquierda:** el paso, su pregunta y todos sus temas, cada uno con una línea de «qué es · qué no es».
- **Centro, en caja gris:** el artefacto que deja el paso. Las cajas están numeradas del 1 al 15, y la flecha lleva de cada una a la siguiente.
- **Derecha:** un ejemplo del caso vial. Lleva la marca ILUSTRATIVO cuando no sale de una fuente.

Lo dibujado **a trazos** es opcional para la PPS: el Sprint Planning con el Sprint Backlog (caja 11) y la Retrospective. La Retrospective cierra un lazo, también a trazos, que vuelve al Product Backlog (caja 8): «se realimenta». «→ guía n» quiere decir que eso se explica en esa guía y aquí sólo se nombra.

Las quince cajas son las quince preguntas del descenso. EJ-N7.6 las recorre una por una sobre el caso ([0.2](#g3-como-leer-2)):

| Capítulo | Pregunta del paso | Cajas | Ejemplo propio |
| --- | --- | --- | --- |
| 1 · [U-N7.1](#u-n7-1) | ¿Quién estudia cada parte del problema, y qué es un marco de trabajo? | Disciplinas (sin número) | — |
| 2 · [U-N7.2](#u-n7-2) | ¿Qué problema resolvemos y qué objetivo tiene esta etapa? | 1 Problema · 2 Visión · 3 Product Goal | EJ-N7.5, EJ-N7.6 |
| 3 · [U-N7.3](#u-n7-3) | ¿Qué necesita cada rol, y cómo sabemos que está cumplido? | 4 Épicas · 5 Funcionalidades descubiertas · 6 Historia con criterios | EJ-N7.7 |
| 4 · [U-N7.4](#u-n7-4) | ¿Qué trabajo de implementación pide una historia, capa por capa? | 7 Tareas por capa: una porción vertical | EJ-N7.9 |
| 5 · [U-N7.5](#u-n7-5) | ¿En qué orden se hace, y qué versión demostrable sale? | 8 Product Backlog · refinamiento continuo | EJ-N7.8 |
| 6 · [U-N7.7](#u-n7-7) | ¿Dónde cae mi porción en los Encuentros, y qué la puede frenar? | Plan por horas (sin número) | EJ-N7.10 |
| 7 · [U-N7.6](#u-n7-6) | ¿Qué se entrega en este período, y cómo se sigue y se revisa? | 9 Período (Sprint) · 10 Sprint Goal · 11 Planning → Sprint Backlog · 12 Incidencia al día · 13 Casos y plan de pruebas · 14 Incremento · 15 Compromiso validado | — |
| 8 · [Pruebas](#g3-pruebas) | ¿Cómo se demuestra que la porción cumple? | Plan de pruebas de la línea (sin número) | — |
| 9 · [U-N7.8](#u-n7-8) | ¿Qué le dejo al grupo que sigue, y cómo empiezo con un sistema que no hice? | Fuera del eje de la lámina: el traspaso | EJ-N7.14 |

**Dos cosas que sorprenden al principio.** El capítulo 6, U-N7.7, va antes que el 7, U-N7.6, aunque sus números estén al revés. El Sprint del capítulo 7 usa los Encuentros que fija el capítulo 6: la Review del período que va de las 33 a las 51 h es el Encuentro 3, que lo cierra. La segunda: la caja 13 («Casos y plan de pruebas») está en el paso del Sprint, pero se enseña en el capítulo 8, que aplica la guía 2.

**El «malo» del Sprint Goal.** En el paso 7, la lámina compara dos objetivos de período. El malo es «Login, API, Base de datos.»: una lista de piezas, que no dice qué va a poder hacer nadie cuando el período termine. Se puede cumplir entera, con las tres piezas hechas, sin que ninguna historia funcione. El bueno es «El inspector podrá dar de alta un tramo y consultarlo.»: un resultado que se ve en la Review. La lámina dice «el inspector», un nombre ILUSTRATIVO; en el caso, quien da de alta un tramo es la persona de carga de HC-2. Cómo se escribe un Sprint Goal lo enseña [T-N7.6.2](#t-n7-6-2).

**Un capítulo fuera del eje de la lámina.** El capítulo 9, [U-N7.8](#u-n7-8), «El traspaso: entregar y recibir un sistema», no está en el eje de la lámina (la lámina lo muestra aparte, como paso 9): no baja del problema a las tareas, sino que cierra el recorrido. Enseña qué le deja un grupo al que continúa su sistema, con `Plantilla-Traspaso.md`, y cómo empieza quien recibe un sistema que no hizo. Se lee después de [U-N7.7](#u-n7-7), en el tramo de la tarea 9 del Plan.

**La caja «Con C (guía 5)».** Al lado del paso 7, una caja dice: «Con C (guía 5): otra línea, como contraste». La línea C, el desarrollo guiado por especificaciones (SDD), es otra forma de trabajar: parte de una funcionalidad, con un desarrollador y su agente, y no sigue este recorrido. Por eso cada capítulo trae una línea «Con C» que contrasta las dos líneas. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1), en su tema [T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1), el que nombra la lámina. La guía 3 se lee entera sin la 5.

**De dónde sale el recorrido.** La lámina sigue el recorrido del mapa simple del proyecto, que está en `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1), y lo corrige en dos puntos donde el mapa se aparta de la Scrum Guide. El primero: el mapa pone el Sprint Goal en un paso aparte y llama Sprint Backlog sólo al plan de trabajo; la lámina define el **Sprint Backlog** como el objetivo, los ítems y el plan, juntos (caja 11). La Scrum Guide lo dice así: «The Sprint Backlog is composed of the Sprint Goal (why), the set of Product Backlog items selected for the Sprint (what), as well as an actionable plan for delivering the Increment (how).» Es decir: el Sprint Backlog reúne el porqué, el qué y el cómo del período (traducción de esta guía). El segundo: el mapa pone el refinamiento como un paso posterior a la Retrospective, y la lámina lo deja continuo, en el Product Backlog (caja 8). Los dos desvíos se ven con el mapa a la vista en [U-N7.6](#u-n7-6) y [T-N7.5.2](#t-n7-5-2).

**La lámina del conjunto.** El mapa de todas las guías, la lámina del conjunto, tiene ocho de estas cajas con las mismas preguntas, y cinco de ellas con otros nombres. Esta guía usa los nombres de su propia lámina. La equivalencia, en una línea: «Problema / Necesidad» es la caja 1; «Visión del negocio», la 2; «Product Goal», la 3; «Épicas», la 4; «Historias de usuario», la 6; «Tareas técnicas», la 7; «Product Backlog», la 8; y su «Sprint Backlog», que allí es el subconjunto elegido, es aquí la caja 9, «Período (Sprint)».

**Para comprobar la lectura.** Con la lámina a la vista, sin abrir los capítulos:
- ¿En qué caja queda escrito qué va a poder hacer un usuario concreto, y con qué se comprueba que lo hace?
  *Pista:* la columna del centro del paso 3; el capítulo que la enseña está en la tabla de arriba.
- ¿Por qué el Sprint Planning y la Retrospective se dibujan distinto que el Daily Scrum?
  *Pista:* el subtítulo de la lámina, y [0.4](#g3-como-leer-4).
- ¿A qué caja vuelve lo aprendido al cerrar un período?
  *Pista:* el lazo a trazos que sale del paso 7.

<a id="g3-como-leer-2"></a>
### 0.2 El caso, los ejemplos y la plantilla

**El caso.** El problema es el del [Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso): un organismo vial que tiene que conocer el estado de sus caminos para planificar su mantenimiento. La guía no lo redefine. Sigue la columna E1 → E2 y usa las historias que ya da el caso de estudio, HC-1 a HC-9, siempre por su id ([Caso de estudio, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)). La que atraviesa todos los capítulos es **HC-2, «Dar de alta un tramo con su superficie»**: el capítulo 3 la escribe con sus criterios, el 4 la parte en tareas, el 5 la ubica en la lista, el 7 la elige para un período y el 8 demuestra que cumple. HC-5, el alta del bacheo, sirve de segunda historia en los ejercicios. Los datos del caso son inventados y van ILUSTRATIVO.

**Los ejemplos son documentos.** Esta guía no tiene código. Sus ejemplos propios están en `Ejemplos/03-Tradicional/`, cada uno en su carpeta, con estos archivos:
- `README.md`, que dice qué demuestra el ejemplo;
- el documento mismo: un descenso, una lista de historias, una lista de tareas, un backlog o un plan por horas, y su contraejemplo, si la sección lo pide;
- `SALIDA.md`, que no es la salida de una corrida, porque no hay nada que correr. Registra la verificación del documento: cada campo contra la lista de su plantilla, las remisiones por id y las órdenes (`grep`, `wc`) que lo muestran, con la fecha y quién la hizo.

El hilo es **EJ-N7.6**, `EJ-N7.6-Descenso-Vial/`: las quince preguntas de la lámina, respondidas sobre el caso, cada una con su respuesta, lo que no es, su artefacto y el paso siguiente. Los demás ejemplos propios amplían un paso cada uno (la tabla de [0.1](#g3-como-leer-1)). Los existentes (E) no son de esta guía: son la guía de estudio de Scrum del repositorio público Lab-Documentos, la Scrum Guide y el mapa simple. Cada sección los cita con su ruta y su revisión. El render del diagrama de EJ-N7.10, un `gantt` en mermaid, queda SIN VERIFICAR hasta que el repositorio se publique.

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**La plantilla que crece.** `Plantilla-Historia-De-Usuario.md` es un archivo de esta guía: el texto de una historia y, debajo, una ficha de doce campos. No se llena de una vez. Cada capítulo completa los campos que enseña, y los demás dicen «se completa en el capítulo n»:

| Campos | Se completan en |
| --- | --- |
| Id y título, épica, escenario, rol, acción, beneficio y criterios | Capítulo 3 |
| Tareas por capa | Capítulo 4 |
| Lugar en el backlog y refinamiento | Capítulo 5 |
| Casos que demuestran cada criterio y estado frente al terminado | Capítulo 8 |

**La plantilla del traspaso.** `Plantilla-Traspaso.md` es la otra plantilla de esta guía. No crece por capítulos: se llena de una vez, al entregar el sistema, con siete partes (el estado de cada incremento, las decisiones con su ADR, lo que queda por construir, cómo se levanta desde cero, los issues con sus dueños, quién toma cada perfil y dónde están las claves, sin escribirlas). La llena el grupo que se va, la revisa el tutor del organismo y la firma de recibido el que llega, después de levantar el sistema. La enseña [T-N7.8.1](#t-n7-8-1), y su modelo lleno es EJ-N7.14.

El plan de pruebas tiene su propia plantilla, `Plantilla-Plan-De-Pruebas.md`, que es de la guía 2: el capítulo 8 la aplica y remite a ella.

<a id="g3-como-leer-3"></a>
### 0.3 Cómo está armado cada capítulo

Cada capítulo del 1 al 7, y el 9, abre con su marca PPS ([0.4](#g3-como-leer-4)) y cinco bloques: **qué es**, **para quién**, **qué deja** (con la forma de comprobarlo), **qué hay que saber antes** y la lista de sus temas. A veces suma un ejemplo base, el que usan todas sus secciones. Cada tema es una sección con siete partes, siempre en el mismo orden:
1. **Resumen ejecutivo:** qué se aprende y qué se necesita.
2. **Definición:** una pregunta que nombra la necesidad sin decir el término, la respuesta en negrita y, siempre, **qué no es**, con el concepto vecino con que se confunde.
3. **Aplicación por escenario:** una tabla de E1 a E7. La fila que no aplica se conserva con su motivo, y debajo va lo que cambia con la línea C, si cambia algo.
4. **Ejemplos concretos:** el paso del caso, con el ejemplo, su estado y dónde está.
5. **Preguntas guía:** para producir el artefacto o para juzgar uno ajeno. Cada una trae su *pista*, que dice dónde está la respuesta sin darla. La última siempre es «¿cuándo no aplica?».
6. **Criterios de calidad:** un par malo frente a bueno, los errores comunes y los puntos clave.
7. **Anexo:** el artefacto comentado campo por campo, su lista de verificación y las fuentes.

El capítulo 8 es distinto: aplica temas de la guía 2, que es su dueña. Cada una de sus secciones trae un resumen, la aplicación a HC-2 y la remisión al tema dueño.

**Las marcas del texto.** ILUSTRATIVO es un dato inventado: no sale de una fuente ni de una corrida. SIN VERIFICAR es algo que no se pudo comprobar, y dice qué faltó. A CONSTRUIR es algo que todavía no existe. «Criterio de esta guía» separa una recomendación propia de lo que dice una fuente.

<a id="g3-como-leer-4"></a>
### 0.4 La marca PPS y la ruta de la PPS

Cada capítulo y cada tema llevan una **marca PPS**, con uno de cuatro valores: esencial, complementario, opcional o sin fuente en el Plan. La marca dice qué usa la PPS, no cuánto se desarrolla el tema: toda la guía va completa ([Marco de referencia, §8](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)). En esta guía, el Sprint Planning, el Sprint Backlog y la Retrospective son opcionales, y por eso van a trazos en la lámina. Algunos temas llevan dos marcas, una por parte: T-N7.1.1, por ejemplo, es esencial en tres disciplinas y opcional en otras dos.

**La ruta de la PPS** (RL-4) lee la guía en el orden de las tareas del Plan de Trabajo, no de corrido:
- con las tareas 1 y 2, hasta el Encuentro 1 (16 h): lo esencial de U-N7.1, U-N7.2 y U-N7.3, con U-N9.1 y U-N9.2 del complemento de Mapas antes de T-N7.3.2;
- con las tareas 3 y 4, de las 25 a las 32 h, hasta el Encuentro 2: U-N7.4, en paralelo con las capas de la guía 1, y después U-N7.5, U-N7.7 y lo esencial de U-N7.6 (Sprint Goal, Daily Scrum y Review);
- con la tarea 9, de las 52 a las 57 h, después de U-N7.7: lo esencial de U-N7.8, el informe de traspaso ([T-N7.8.1](#t-n7-8-1));
- lo opcional, con las horas que cada practicante haga por encima del mínimo.

La ruta está armada sobre una versión del Plan. Si rige otra, se rehace la ruta, y la guía no cambia ([Marco de referencia, §8](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)). Las otras rutas: **RL-1**, la del novato, lee la guía entera después de las guías 1 y 2. **RL-3** lee sólo U-N7.3, antes de la guía 6. **RL-8**, «Recibo un sistema hecho», es la de quien continúa un sistema que construyó otro grupo: empieza por U-N7.8, con el traspaso que recibe.

<a id="g3-como-leer-5"></a>
### 0.5 Cuatro palabras del Plan de Trabajo

Las cuatro aparecen en casi todos los capítulos. Tres de las cuatro, todas menos el terminado, están también en el glosario del caso ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).
- **Encuentro:** un punto de control del Plan de Trabajo de la PPS, fijado por horas acumuladas y no por fecha. Son cuatro, a las 16, 32, 51 y 60 horas, y se hacen «cuando los tres practicantes completaron las horas indicadas, sin días fijos» (Plan de Trabajo, §2.5). Cada Encuentro es un hito del Plan: no es trabajo ni tiene duración ([T-N7.7.1](#t-n7-7-1)). Los enseña [U-N7.7](#u-n7-7). Después del compromiso, el Plan suma dos Encuentros de ampliación, a las 92 y a las 128 horas, uno por Bloque ([T-N7.5.3](#t-n7-5-3)).
- **Período (Sprint):** el tramo de trabajo hasta el próximo Encuentro. La Scrum Guide (*The Scrum Guide*, de Ken Schwaber y Jeff Sutherland, versión de noviembre de 2020; toda la guía la nombra así) define los Sprints como «fixed length events of one month or less», o sea, eventos de largo fijo, de un mes o menos. El Plan cuenta en horas y sin días fijos, así que el Sprint de la Scrum Guide no aplica tal cual: la guía dice «período (Sprint)» y lo enseña en [U-N7.6](#u-n7-6).
- **Terminado** (la definición de terminado): la lista de condiciones comunes que toda historia cumple para darse por terminada. En este proyecto son los seis puntos del Plan de Trabajo (Anexo B). Los capítulos 2 a 4 los nombran antes de enseñarlos. La tabla con los seis está en [T-N7.5.3](#t-n7-5-3), y quien los enseña es la guía 2, [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3).
- **Tarea n del Plan:** «la tarea 4» es siempre la tarea 4 de las diez del Plan de Trabajo (T1 a T10), no una tarea técnica de una historia. Las tareas técnicas, las que parten una historia por capa, se enseñan en [U-N7.4](#u-n7-4).

Una palabra más, del Anexo I del Plan, se usa desde el capítulo 2: el **registro de avance**, la nota que cada practicante deja al cerrar una sesión de trabajo «con lo hecho, lo pendiente y lo que necesita de otro» (Plan de Trabajo, Anexo I). Lo enseñan [T-N7.6.4](#t-n7-6-4) y [T-N7.7.1](#t-n7-7-1).

**Fuentes.**
- *The Scrum Guide*, Ken Schwaber y Jeff Sutherland, noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09 (secciones «The Sprint» y «Sprint Backlog»).
- La guía de estudio de Scrum: repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/`, en `82b2fe1`, consultado el 2026-12-09.
- El Plan de Trabajo de la PPS: §2.5, «Puntos de encuentro»; §7, la tabla de horas acumuladas; Anexo B, la definición de terminado; y su glosario.
- En este repositorio: `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1); `01-Marco-De-Referencia/Marco-De-Referencia.md` (§1 a §4 y §7 a §9) y `01-Marco-De-Referencia/Caso-De-Estudio.md` (§3); `Ejemplos/03-Tradicional/`; la lámina de esta guía, `Lamina-Workflow.png`, `Plantilla-Historia-De-Usuario.md` y `Plantilla-Traspaso.md`.

<a id="u-n7-1"></a>
## U-N7.1 Disciplinas, marcos y «tradicional»

Marca PPS: esencial (Análisis de Negocio, Gestión de Producto y Dirección de Proyectos, en [T-N7.1.1](#t-n7-1-1)) · opcional (Ingeniería de Sistemas e Ingeniería de Procesos) · complementario ([T-N7.1.2](#t-n7-1-2) a [T-N7.1.4](#t-n7-1-4))

**Qué es.** Antes de escribir la primera historia o la primera tarea, el equipo tiene que saber quién mira cada parte del problema del organismo y qué cosa le ordena el trabajo. Esta unidad da ese mapa: seis disciplinas que estudian dimensiones distintas del mismo problema; los marcos de trabajo, como Scrum, que organizan el trabajo pero no dicen cómo investigar; el contraste entre la forma de trabajo «tradicional» y la de Scrum; y las seis etapas del recorrido que va del problema a la mejora continua. La palabra «tradicional» tiene dos sentidos en esta guía, y [T-N7.1.3](#t-n7-1-3) los separa.

**Para quién.** El practicante que empieza la práctica profesional supervisada (PPS), de cualquiera de los tres perfiles del Plan de Trabajo (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), y que todavía no escribió código. Sirve en el escenario E7 del marco, «Del problema a las tareas del equipo» ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): qué hay que construir, en qué orden y con qué criterio, antes de programar. Es la primera unidad de la guía, y la ruta de la PPS la lee, en su parte esencial, al principio de las primeras 16 horas.

**Qué deja.** Clasificar los entregables de las tareas 1 a 4 del Plan de Trabajo por la disciplina que los estudia, y decir de cada pieza del trabajo si la fija el marco o la aporta una disciplina. Se comprueba con la prueba de identificación sobre cinco entregables del Plan: dada la pregunta, nombrar el concepto y su vecino. Esta unidad no ejercita ningún punto de la definición de terminado.

**Qué hay que saber antes.** Ninguna unidad. Del marco de referencia, el caso de estudio ([§1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)), el escenario E7 ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), el contexto C1, que es el método, tradicional (B) o SDD (C) ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), y las tres líneas A, B y C ([§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)).

**Temas.** [T-N7.1.1 Seis disciplinas](#t-n7-1-1) · [T-N7.1.2 Disciplina no es marco](#t-n7-1-2) · [T-N7.1.3 Tradicional frente a Scrum](#t-n7-1-3) · [T-N7.1.4 Seis etapas del recorrido](#t-n7-1-4)

<a id="t-n7-1-1"></a>
### T-N7.1.1 Seis disciplinas

Marca PPS: esencial (Análisis de Negocio, Gestión de Producto, Dirección de Proyectos) · opcional (Ingeniería de Sistemas, Ingeniería de Procesos); Ingeniería de Software se marca en las guías que enseñan sus prácticas · Escenarios: E7 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A nombrar las seis disciplinas que estudian un problema de desarrollo de software, y a decir cuál de ellas produce cada entregable del caso.

**Qué se necesita.** El caso de estudio del marco y la lista de entregables de las tareas 1 a 4 del Plan de Trabajo, que se cita en la parte 4.

El problema del caso —registrar la red vial y lo que cuelga de cada tramo, sabiendo quién cargó qué y cuándo— no se resuelve con una sola mirada. Hay que entender qué necesita la oficina que carga y la que consulta, decidir qué producto lo resuelve y en qué orden crece, repartir horas y vigilar riesgos, partir el sistema en piezas, construirlo y probarlo. Cada una de esas miradas es una disciplina, con sus preguntas y sus técnicas. Las seis trabajan sobre el mismo problema y al mismo tiempo; no son pasos. Esta sección da la lista, un criterio para reconocer qué disciplina habla en cada entregable, y la marca: tres sostienen el compromiso de la PPS y dos son opcionales.

#### 2. Definición

Un término de apoyo: un **entregable** es lo que una tarea del Plan de Trabajo tiene que producir y alguien verifica (una minuta, un catálogo, una lista priorizada). Las tareas del Plan se numeran del 1 al 10 y se llaman «tarea n del Plan» ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

**¿Quién estudia cómo convertir las necesidades de una organización en soluciones?**

**Respuesta: el análisis de negocio, la disciplina que define las necesidades de la organización y recomienda soluciones que le den valor.**

Resuelve que el equipo no empiece por la pantalla. El IIBA, la asociación internacional de analistas de negocio, la define en su guía de conocimiento (*BABOK Guide*) como «The practice of enabling change in the context of an enterprise by defining needs and recommending solutions that deliver value to stakeholders»: la práctica de habilitar un cambio en una organización definiendo sus necesidades y recomendando soluciones que den valor a los interesados. En el caso, lo hace la tarea 1 del Plan, cuyo entregable es «Minuta, guion y entrevistas, proceso actual con geometría y consulta rápida, glosario». **Qué no es:** un marco de trabajo; el análisis de negocio dice cómo averiguar la necesidad, no en qué reuniones ni en qué períodos se trabaja ([T-N7.1.2](#t-n7-1-2)). Tampoco es la gestión de producto: el análisis define la necesidad y recomienda soluciones; la gestión de producto decide qué producto se hace con eso y en qué orden crece.

**¿Cómo se llama cada campo de estudio que mira una sola dimensión de un problema, con sus propias preguntas y técnicas?**

**Respuesta: una disciplina; esta guía trabaja con seis.**

Resuelve que todo lo que no es código no quede metido en una sola bolsa («lo de análisis»). Cada disciplina responde una pregunta distinta sobre el mismo problema. **Qué no es:** un orden de trabajo. Las disciplinas no se suceden: el orden lo dan las etapas del recorrido, que se ven en [T-N7.1.4](#t-n7-1-4) (es un tema vecino, no un prerrequisito). Tampoco es un marco de trabajo, como Scrum, que organiza el trabajo sin decir cómo estudiar cada parte ([T-N7.1.2](#t-n7-1-2)).

La lista de las seis y lo que estudia cada una es criterio de esta guía: sale de un temario de estudio que no está publicado, y entre las fuentes públicas abiertas para esta guía, la única con una definición oficial es la del análisis de negocio, citada arriba.

| Disciplina | Qué estudia | En el caso | Marca PPS |
| --- | --- | --- | --- |
| Ingeniería de Sistemas | Cómo descomponer un problema complejo en subsistemas, requisitos, componentes e interfaces, con trazabilidad y verificación | Ninguna tarea del compromiso la pide como entregable propio | opcional |
| Ingeniería de Software | Los procesos, técnicas y modelos para construir software de manera sistemática: requisitos, diseño, implementación, pruebas y gestión de la configuración | La arquitectura y el código (guía 1), las pruebas (guía 2), el entorno y el control de versiones (complemento de Entorno) | se marca en esas guías |
| Análisis de Negocio | Las necesidades de una organización y cómo convertirlas en soluciones: el problema, los interesados, el relevamiento, las historias de usuario y las reglas de negocio | Las entrevistas y el proceso actual de la tarea 1; las historias de la tarea 2 ([U-N7.3](#u-n7-3)) | esencial |
| Gestión de Producto | Cómo definir, orientar y hacer evolucionar un producto: la visión, el objetivo del producto, la priorización y el valor entregado | La visión y el objetivo de la etapa ([U-N7.2](#u-n7-2)); la lista priorizada de la tarea 4 ([U-N7.5](#u-n7-5)) | esencial |
| Dirección de Proyectos | Cómo organizar y controlar un proyecto para alcanzar sus objetivos: hitos, planificación, dependencias, riesgos, recursos y cronogramas | Los Encuentros, que son los puntos de control del Plan fijados por horas, y los riesgos de la tarea 4 ([U-N7.7](#u-n7-7)) | esencial |
| Ingeniería de Procesos | Cómo modelar, analizar, mejorar y automatizar procesos | El compromiso releva el proceso actual (tarea 1), pero no lo rediseña | opcional |

Otras disciplinas cercanas —la ingeniería de requisitos, el diseño de la experiencia del usuario, la ingeniería de calidad, la gestión de riesgos— no tienen unidad propia en esta guía, porque el Plan no las nombra como disciplinas: algunas de sus prácticas aparecen como entregables de la tarea 4 (los riesgos; las métricas de rendimiento, usabilidad y mantenibilidad). Se buscaron esos cuatro nombres en el cuerpo y los anexos del Plan, sin distinguir mayúsculas, y ninguno aparece; como control, *riesgo* aparece 14 veces y *usabilidad*, 9. La búsqueda dice qué no nombra el Plan, no qué no se practica.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Leer el problema del organismo por disciplina antes de escribir la primera historia: quién pregunta qué, y qué entregable sale de cada pregunta | C3, el alcance: el compromiso descansa en tres disciplinas esenciales; Sistemas y Procesos no sostienen ninguna tarea del compromiso |
| E1, E2 | El alta del tramo y la del bacheo son el producto de varias miradas a la vez: la historia (análisis de negocio), su lugar en la lista (producto), su hora en el plan (proyectos) y su código (software). La sección no agrega una práctica propia en estos escenarios | — |
| E3 a E6 | No aplica: la edición de la geometría desde QGIS, la demostración en otra computadora y la extensión opcional usan las mismas disciplinas, y esta sección no tiene una práctica propia en ellos | — |

E1 a E7 son los escenarios del marco y C1 a C5, sus contextos ([Marco de referencia, §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)).

En C1, las disciplinas son las mismas con el método tradicional (línea B) y con SDD (línea C). Cambia dónde arranca cada línea: la B parte de un problema y lo releva y prioriza; el ciclo de SDD (Spec Kit) parte de una funcionalidad que alguien ya trae, y no releva ni prioriza. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1); aquí no se explica.

#### 4. Ejemplos concretos

**Ejemplos: ninguno.** El temario no le asigna un ejemplo a esta sección. Su material son los entregables del Plan de Trabajo de la PPS, que se citan textuales:

| Tarea del Plan | Entregable |
| --- | --- |
| 1 | «Minuta, guion y entrevistas, proceso actual con geometría y consulta rápida, glosario» |
| 2 | «Dominio, fuentes de datos, catálogo v1, historias» |
| 3 | «Arquitectura y ADR, diccionario v1, convenciones; informe preliminar del estudio» |
| 4 | «Lista priorizada, plan con orden de integración, riesgos, métricas, matriz de permisos» |

(ADR es el registro de una decisión de arquitectura; lo enseña la guía 1.)

**Dos filas resueltas**, como modelo; las demás se clasifican en las preguntas guía. La clasificación es criterio de esta guía.

| Entregable | Disciplina que lo estudia | Pregunta que responde | Quién lo usa después |
| --- | --- | --- | --- |
| Entrevistas (tarea 1) | Análisis de Negocio | ¿Qué necesita quien carga, quien consulta y quien corrige la geometría? | Las historias de la tarea 2 ([U-N7.3](#u-n7-3)) |
| Riesgos (tarea 4) | Dirección de Proyectos | ¿Qué puede impedir que la porción llegue al Encuentro? | El plan por horas ([U-N7.7](#u-n7-7)) |

Un entregable puede tener más de una disciplina: la lista priorizada la ordena la gestión de producto, pero el «plan con orden de integración» que la acompaña es de la dirección de proyectos. Si una fila admite dos, se anotan las dos con la parte que mira cada una.

#### 5. Preguntas guía

- ¿Qué disciplina produce el «catálogo v1» de la tarea 2, y cuál lo usa después para escribir código?
  *Pista:* la columna «Qué estudia» de Análisis de Negocio («el relevamiento») y la de Ingeniería de Software («implementación»), en la tabla de la parte 2.
- La tarea 4 junta cinco entregables. ¿Qué disciplina estudia cada uno? Alguno no es de producto ni de proyectos.
  *Pista:* toda la columna «Qué estudia» de la tabla de la parte 2, y el párrafo que sigue a las filas resueltas de la parte 4.
- Un compañero propone: «primero hacemos análisis de negocio, después producto y al final proyectos». ¿Qué le contestás?
  *Pista:* el «qué no es» del segundo bloque de la parte 2.
- ¿Por qué Ingeniería de Procesos es opcional si la tarea 1 releva el «proceso actual»?
  *Pista:* la fila de Ingeniería de Procesos en la tabla de la parte 2: compará «Qué estudia» con «En el caso».
- ¿Cuándo no aplica? Cuando el trabajo es tan chico que una sola persona lo entiende, lo decide y lo construye en una tarde, como un guion que renombra archivos: las miradas siguen ahí, pero nombrarlas no cambia ninguna decisión (criterio de esta guía).
  *Pista:* el problema que resuelve el segundo bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Las entrevistas son de análisis, y lo demás también» | «Entrevistas: análisis de negocio. Lista priorizada: gestión de producto. Riesgos: dirección de proyectos» |
| «Las disciplinas son las fases del proyecto» | «Las disciplinas son miradas simultáneas sobre el mismo problema; el orden lo dan las etapas» |
| «Scrum es nuestra disciplina» | «Scrum es el marco con que nos organizamos; las disciplinas son otra cosa» ([T-N7.1.2](#t-n7-1-2)) |

**Antipatrones.**
- **Todo es programación.** Tratar las entrevistas, la lista priorizada o los riesgos como trámites previos al código, y no como trabajo con su propio método.
- **Una disciplina, una persona.** Repartir las disciplinas como cargos. En la PPS, las tareas 1 a 4 tienen como responsables a «Los tres»: cada practicante trabaja con varias disciplinas.
- **Confundir la disciplina con su técnica.** La historia de usuario es una técnica que usa el análisis de negocio; no es la disciplina (criterio de esta guía).

**Puntos clave.**
- Seis disciplinas miran el mismo problema desde seis lados, al mismo tiempo.
- El análisis de negocio define la necesidad y recomienda soluciones; la gestión de producto decide qué producto y en qué orden; la dirección de proyectos organiza y vigila el camino.
- Tres son esenciales para el compromiso de la PPS: Análisis de Negocio, Gestión de Producto y Dirección de Proyectos.

#### 7. Anexo

El artefacto de esta sección es la tabla de clasificación de entregables. No tiene archivo propio; se comenta aquí.

| Columna | Pregunta que la completa |
| --- | --- |
| Entregable | ¿Qué produce la tarea, con las palabras del Plan, sin resumirlas? |
| Disciplina que lo estudia | ¿Qué disciplina tiene la pregunta a la que este entregable responde? Si son dos, ¿qué parte mira cada una? |
| Pregunta que responde | ¿Qué no se sabría sin este entregable? |
| Quién lo usa después | ¿Qué unidad o qué tarea toma este entregable como entrada? |

**Lista de verificación.**
- [ ] Cada entregable está copiado del Plan sin cambiar las palabras.
- [ ] Cada fila nombra al menos una disciplina, y la pregunta que responde no nombra una tecnología.
- [ ] Ninguna fila pone a Scrum como disciplina.
- [ ] Cada fila dice quién usa el entregable después.

**Fuentes.**
- IIBA, *Business Analysis Global Standards of Practice*, cita del *BABOK Guide*: <https://www.iiba.org/career-resources/a-business-analysis-professionals-foundation-for-success/babok/>, consultada el 2026-12-09.
- En este repositorio: `01-Marco-De-Referencia/Marco-De-Referencia.md`, §1 a §4, §7 y §9.

<a id="t-n7-1-2"></a>
### T-N7.1.2 Disciplina no es marco

Marca PPS: complementario · Escenarios: E7 · Ejemplos: EJ-N7.11 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir un marco de trabajo, que ordena quién responde por qué, cuándo se revisa y qué se mira, de una disciplina, que dice cómo se estudia una parte del problema; y a reconocer lo que Scrum deja sin decir a propósito.

**Qué se necesita.** Las seis disciplinas de [T-N7.1.1](#t-n7-1-1). Leer inglés técnico básico, o un traductor, para la fuente.

Un error común al empezar es creer que adoptar Scrum alcanza: que con Sprints, reuniones diarias y una lista ordenada el problema queda estudiado. Scrum no promete eso. Sus autores lo describen como un marco liviano e incompleto a propósito: fija responsabilidades, eventos y artefactos, y deja afuera las técnicas con que se entrevista, se escribe un requisito, se diseña o se prueba. Ese hueco lo llenan las disciplinas. Esta sección muestra la frontera con el texto de la fuente, para que el lector sepa, frente a cada pieza del trabajo, si viene del marco o de una disciplina.

#### 2. Definición

**¿Qué dice cómo organizar el trabajo, pero no cómo investigar el problema?**

**Respuesta: un marco de trabajo, como Scrum, que fija responsabilidades, eventos y artefactos, y deja afuera las técnicas.**

Resuelve cómo se coordina un equipo que trabaja sobre un problema que no se conoce entero. La Scrum Guide, la guía oficial de Scrum de Ken Schwaber y Jeff Sutherland en su versión de noviembre de 2020, lo define así: «Scrum is a lightweight framework that helps people, teams and organizations generate value through adaptive solutions for complex problems» (un marco liviano que ayuda a generar valor con soluciones adaptativas para problemas complejos), y agrega: «The Scrum framework is purposefully incomplete, only defining the parts required to implement Scrum theory» (es incompleto a propósito: define sólo las partes que hacen falta para aplicar su teoría). Las dos frases están en la sección «Scrum Definition». **Qué no es:** una disciplina. En el texto completo de la Scrum Guide no aparecen las palabras *requirement*, *user story*, *discipline*, *business analysis*, *interview* ni *test*: se comprobó con una búsqueda de esas cadenas en la página web entera (la evidencia de esta búsqueda está en la parte 4). Scrum no trae cómo entrevistar, cómo escribir un requisito ni cómo probar.

**¿Qué ocupa el lugar que el marco deja vacío a propósito?**

**Respuesta: las prácticas y técnicas de las disciplinas —la entrevista, la historia de usuario, el hito, el diagrama de Gantt—, que se usan dentro del marco sin ser parte de él.**

Resuelve de dónde salen las técnicas que el marco no da. La Scrum Guide lo prevé en la misma sección: «Various processes, techniques and methods can be employed within the framework» (dentro del marco se pueden usar distintos procesos, técnicas y métodos). **Qué no es:** parte de Scrum. El mapa del recorrido de esta guía (EJ-N7.1, ver [T-N7.1.3](#t-n7-1-3)) lo dice del hito: «El hito (Milestone) no pertenece específicamente a Scrum. Es un concepto de gestión de proyectos». La épica, la historia de usuario y el hito se enseñan en esta guía como prácticas de las disciplinas, en [U-N7.3](#u-n7-3) y [U-N7.7](#u-n7-7), y se usan dentro de Scrum.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Al leer el Plan de Trabajo y las guías, separar lo que viene del marco (período, revisión del resultado, lista ordenada) de lo que viene de una disciplina (entrevistas, catálogo, riesgos, diagrama de Gantt) | C3: el compromiso usa los análogos de Scrum que el Plan tiene; lo demás de Scrum es opcional ([U-N7.6](#u-n7-6)) |
| E1 a E6 | No aplica: la frontera entre marco y disciplina se decide una vez, al organizar el trabajo (E7); los demás escenarios la heredan | — |

#### 4. Ejemplos concretos

**EJ-N7.11 (E).** La Scrum Guide de noviembre de 2020, en PDF. Demuestra qué fija Scrum y qué deja afuera, con el texto de sus autores. Precondiciones: ninguna. Resultado esperado: el lector encuentra las tres frases citadas en la parte 2 en la sección «Scrum Definition», y arma la lista de lo que el marco fija, que la guía da por sus títulos de sección:

| Lo que fija la Scrum Guide | Títulos de sección |
| --- | --- |
| Responsabilidades dentro del equipo | «Developers», «Product Owner», «Scrum Master» |
| Eventos | «The Sprint», «Sprint Planning», «Daily Scrum», «Sprint Review», «Sprint Retrospective» |
| Artefactos | «Product Backlog», «Sprint Backlog», «Increment» |

El PDF y la página web tienen el mismo texto: se cotejaron palabra por palabra y difieren sólo en el índice, la nota de licencia, los números de página y «one-month», que el PDF corta en el guion al pasar de línea y la extracción de texto lee «onemonth». Dónde: repositorio público Lab-Documentos, `Guides/Metodologia-Agiles/Scrum-Guide/2020-Scrum-Guide-US.pdf`, en la revisión `82b2fe1`; la misma versión, en la página de la Scrum Guide.

**La búsqueda de las palabras que faltan.** Se buscaron, sin distinguir mayúsculas, las cadenas *waterfall*, *traditional*, *discipline*, *business analy*, *requirement*, *user stor*, *milestone*, *interview* y *test* en el texto completo de la página web de la Scrum Guide: ninguna aparece. Como control, *Product Owner* aparece 23 veces y *Sprint Review*, 10. La búsqueda se limita a ese texto: dice qué no nombra la Scrum Guide, no qué no existe en la práctica de Scrum.

#### 5. Preguntas guía

- Esta guía enseña historias de usuario en [U-N7.3](#u-n7-3). ¿Son parte de Scrum? ¿Cómo lo comprobás sin preguntarle a nadie?
  *Pista:* el «qué no es» del segundo bloque de la parte 2, y la búsqueda del final de la parte 4.
- ¿Qué disciplina de [T-N7.1.1](#t-n7-1-1) responde «cómo investigar el problema», que Scrum deja afuera?
  *Pista:* el primer bloque de la parte 2 de [T-N7.1.1](#t-n7-1-1).
- Un compañero dice: «Scrum no sirve, porque no dice cómo hacer las entrevistas». ¿Qué está pidiendo del marco que el marco no promete?
  *Pista:* la segunda frase de la Scrum Guide citada en el primer bloque de la parte 2.
- En el Plan de Trabajo, la tarea 2 se verifica con el «acta de Fase 1», en el Encuentro 1. ¿Esa acta viene del marco o de una disciplina?
  *Pista:* la tabla de lo que fija la Scrum Guide, en la parte 4: ¿está entre sus eventos o sus artefactos?
- ¿Cuándo no aplica? Cuando la pregunta es técnica y la responde una sola disciplina sin coordinar a nadie, como escribir una consulta a la base: el marco no tiene nada que decir sobre eso (criterio de esta guía).
  *Pista:* qué fija la Scrum Guide, en la tabla de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos Scrum, así que el problema ya está analizado» | «Usamos Scrum para organizarnos; el problema lo estudian las entrevistas y el relevamiento de la tarea 1» |
| «La historia de usuario es un artefacto de Scrum» | «La historia de usuario se usa dentro de Scrum, pero la Scrum Guide no la nombra: viene de una disciplina» |
| «Scrum es incompleto: le falta cómo probar» | «Scrum es incompleto a propósito; cómo probar lo dice la guía 2» |

**Antipatrones.**
- **El marco como receta.** Esperar que Scrum diga cómo hacer cada cosa, y concluir que «no sirve» cuando no lo dice.
- **Atribuir a Scrum lo que no dice.** Presentar la épica, la historia o el hito como piezas de Scrum. Se usan dentro del marco, pero vienen de otras disciplinas.
- **Una cita sin su fuente primaria.** Citar «lo que dice Scrum» desde un resumen o un mapa, sin abrir la Scrum Guide.

**Puntos clave.**
- Un marco organiza; una disciplina estudia.
- La Scrum Guide es incompleta a propósito y deja lugar para procesos, técnicas y métodos de afuera.
- Antes de decir «esto es de Scrum», se busca en la Scrum Guide.

#### 7. Anexo

El artefacto de esta sección es una tabla que separa, para cada pieza del trabajo, el marco de la disciplina. Se comenta aquí; no tiene archivo propio.

| Columna | Pregunta que la completa |
| --- | --- |
| Pieza del trabajo | ¿Qué nombre le da el Plan o la guía (período, entrevista, lista priorizada, Encuentro)? |
| ¿La fija la Scrum Guide? | ¿Aparece entre las responsabilidades, los eventos o los artefactos de la Scrum Guide, por su título de sección? |
| Si no, ¿de qué disciplina viene? | ¿Qué disciplina de [T-N7.1.1](#t-n7-1-1) tiene la técnica? |
| Dónde se enseña | ¿Qué unidad de esta guía, o de otra, la trata? |

**Lista de verificación.**
- [ ] Cada pieza marcada «la fija la Scrum Guide» tiene su título de sección.
- [ ] Ninguna pieza queda como «de Scrum» sin haber buscado su nombre en la Scrum Guide.
- [ ] Las piezas que no fija la Scrum Guide tienen su disciplina.

**Fuentes.**
- La Scrum Guide: Ken Schwaber y Jeff Sutherland, *The 2020 Scrum Guide*, versión de noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09.
- EJ-N7.11: repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/2020-Scrum-Guide-US.pdf`, en `82b2fe1`, consultado el 2026-12-09.
- En este repositorio: `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1), revisión `7cbcc15`.

<a id="t-n7-1-3"></a>
### T-N7.1.3 Tradicional frente a Scrum

Marca PPS: complementario · Escenarios: E7 · Ejemplos: EJ-N7.1 (E), EJ-N7.4 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer la forma de trabajo que intenta definir todo al inicio, a contrastarla con la de Scrum, y a no confundir ese sentido de «tradicional» con la línea B de esta guía.

**Qué se necesita.** [T-N7.1.2](#t-n7-1-2): qué es un marco y qué es la Scrum Guide.

Hay proyectos en los que, antes de empezar, se escribe todo: los requisitos completos, las etapas y el cronograma. Hay otros en los que se sabe hacia dónde se va, pero el camino se ajusta período a período con lo que se aprende. El mapa del recorrido que acompaña esta guía pone las dos formas lado a lado, y una guía de Lab-Documentos las compara en una tabla. Esta sección las presenta como contraste, no como juicio: cada una sirve según cuánto se sabe al empezar. Y aclara un cruce de nombres: en esta guía, «tradicional» es también el nombre de la línea B, que usa Scrum.

#### 2. Definición

Dos términos de apoyo. Un **requisito** es una condición que el sistema tiene que cumplir. Un **cronograma** es el calendario de las tareas de un proyecto.

**¿Qué forma de trabajo intenta definir al inicio todos los requisitos, las etapas y el cronograma?**

**Respuesta: la que el mapa del recorrido llama «metodologías tradicionales», y una guía de Lab-Documentos, cascada (*waterfall*): planifica completo y en detalle antes de construir, y avanza por fases que no se superponen.**

Resuelve la previsibilidad cuando lo que hay que construir se conoce de antemano y no va a cambiar. El mapa (EJ-N7.1) la resume con una frase: «En metodologías tradicionales se intentaba definir al inicio: "Estos son todos los requisitos, estas son todas las etapas, este es el cronograma."». La guía *Metodologías Ágiles y Gestión de Tareas con Jira*, de Lab-Documentos (en adelante, `JG`), la ubica en su historia, «Antes del manifiesto ágil, el modelo dominante era Waterfall (cascada)», y la describe así: «Cada fase debe completarse antes de iniciar la siguiente» (`JG` §2.3), y en su tabla comparativa (EJ-N7.4) le asigna una planificación «Completa y detallada al inicio (Big Design Up Front)» (`JG` §2.4): todo el diseño, por adelantado. **Qué no es:** Scrum, que se ve en el bloque siguiente. Y no es la **línea B** de esta guía: en el marco, «tradicional» es el nombre de la línea B: «Las disciplinas del desarrollo y Scrum, con el descenso del problema a la tarea»; la otra manera de construir es la línea C, con SDD ([Marco de referencia, §7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). La guía 3 es «tradicional» en ese segundo sentido, y usa Scrum.

**¿Qué forma de trabajo da por sentado que el conocimiento aparece mientras se trabaja, y por eso revisa el plan en cada período?**

**Respuesta: el enfoque empírico de Scrum: se decide con lo que ya se observó, y el trabajo de cada período se planifica al empezarlo, hacia un objetivo de largo plazo.**

Resuelve trabajar sobre un problema que no se conoce entero al empezar. La Scrum Guide, en su sección «Scrum Theory», dice: «Scrum is founded on empiricism and lean thinking. Empiricism asserts that knowledge comes from experience and making decisions based on what is observed»: Scrum se funda en el empirismo y en el pensamiento *lean*, que busca reducir el desperdicio, y el empirismo sostiene que el conocimiento viene de la experiencia y de decidir con lo observado. El mapa lo dice con otras palabras: «En Scrum se asume que el conocimiento aparece progresivamente: "Sabemos hacia dónde vamos, pero vamos refinando el camino mientras aprendemos."». **Qué no es:** trabajar sin plan. Se sabe hacia dónde se va: «The Product Goal is the long-term objective for the Scrum Team» (el objetivo del producto es el objetivo de largo plazo del equipo; [U-N7.2](#u-n7-2)). Y cada período arranca con un plan: «Sprint Planning initiates the Sprint by laying out the work to be performed for the Sprint» (la planificación abre el período y presenta el trabajo que se va a hacer en él). Que el detalle se planifique «solo para el sprint actual» lo dice `JG` en su tabla (EJ-N7.4, parte 4), no la Scrum Guide. La Scrum Guide busca también la previsibilidad: «Scrum employs an iterative, incremental approach to optimize predictability and to control risk» (un enfoque iterativo e incremental para mejorar la previsibilidad y controlar el riesgo).

Es un contraste, no un juicio de valor. La guía *El Manifiesto Ágil y la documentación*, de Lab-Documentos (en adelante, `MD`), lo dice sobre la documentación: el Manifiesto ágil respondía al «ciclo en cascada con fases documentales estancas», y «La crítica es al momento y al volumen, no al acto de escribir» (`MD`, «Qué problema resuelve»).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Leer el Plan de Trabajo con las dos miradas: qué fija de antemano y qué deja crecer (parte 4) | C3: el compromiso es fijo; los Bloques 1 y 2 son los incrementos que vienen después, y se entregan si se alcanzan |
| E1 a E6 | No aplica: la forma de trabajo se elige una vez, para todo el proyecto (E7); los demás escenarios la heredan | — |

#### 4. Ejemplos concretos

**EJ-N7.1 (E).** El mapa del recorrido «cómo se desciende desde una necesidad del negocio hasta las tareas que implementa el equipo». Demuestra las dos formas de trabajo lado a lado, en el recuadro del paso 5. Precondiciones: ninguna. Resultado esperado: el lector encuentra, debajo de «Paso 5: Se convierten funcionalidades en elementos del backlog», las dos columnas citadas en la parte 2, y las nombra con los términos de esta sección. El mapa usa como dominio los reclamos de un municipio; esta guía toma de él sólo la forma del recorrido, no su dominio. Sus defectos frente a la Scrum Guide se corrigen en [U-N7.6](#u-n7-6) y [T-N7.5.2](#t-n7-5-2). Dónde: en este repositorio, `02-Mapa-Conceptual/mapa-simple.png`.

**EJ-N7.4 (E).** La tabla «Waterfall vs. Ágil» de `JG`. Demuestra el contraste aspecto por aspecto. Precondiciones: ninguna. Resultado esperado: el lector ubica cada aspecto del caso en una de las dos columnas. Cuatro de sus nueve filas, textuales:

| Aspecto | Waterfall | Ágil |
| --- | --- | --- |
| **Planificación** | Completa y detallada al inicio (Big Design Up Front) | Progresiva: planificación detallada solo para el sprint actual |
| **Entrega** | Una sola entrega al final del proyecto | Entregas incrementales cada 1-4 semanas |
| **Gestión de cambios** | Resistidos; requieren proceso formal de change request | Bienvenidos; el backlog se reprioriza continuamente |
| **Éxito se mide por** | Cumplimiento del plan original | Valor entregado al cliente |

En la tabla, *change request* es un pedido formal de cambio; *sprint*, el período de trabajo de Scrum ([U-N7.6](#u-n7-6)), y *backlog*, la lista ordenada del trabajo ([U-N7.5](#u-n7-5)). La tabla está en una guía de métodos ágiles y describe la cascada desde ese lado: en la fila de los roles, la llama «Rígidos y jerárquicos». Se lee como contraste, no como veredicto (criterio de esta guía). Dónde: repositorio público Lab-Documentos, `Guides/Metodologia-Agiles/Scrum-Guide/ Metodologias-Agiles-Jira-Guide.md` (el nombre del archivo empieza con un espacio), §2.4, en la revisión `82b2fe1`.

**El caso con las dos miradas.** El Plan de Trabajo de la PPS no es una cascada ni un Scrum puro. Esta lectura es criterio de esta guía; las citas son del Plan:

| Lo que el Plan fija de antemano | Lo que el Plan deja crecer |
| --- | --- |
| La plataforma: «La que propone el organismo: .NET con Blazor Interactive Server, PostgreSQL con PostGIS, Leaflet con OpenStreetMap, QGIS y Docker» | El producto, en «tres incrementos (1.º sin datos espaciales = compromiso; 2.º y 3.º = Bloques 1 y 2)» |
| Los puntos de control, por horas acumuladas: los Encuentros a las 16, 32, 51 y 60 horas | Una «Lista priorizada (compromiso, Bloques 1–3, horizonte)» |
| Las «Fases del ciclo de vida (análisis y relevamiento, diseño y planificación, desarrollo y pruebas, entrega y cierre) en diez tareas»; en ese orden, son las Fases 1 a 4 del Plan | Los Bloques, ampliaciones del compromiso: «lo de ampliación se entrega al alcanzarlo» |

Un Encuentro es un punto de control del Plan, fijado por horas acumuladas ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)). Las horas y los Encuentros se ven en [U-N7.7](#u-n7-7); la lista priorizada, en [U-N7.5](#u-n7-5).

#### 5. Preguntas guía

- En el Plan, ¿qué está decidido de antemano y qué se va a decidir con lo que deje el primer incremento?
  *Pista:* la tabla «El caso con las dos miradas», al final de la parte 4.
- Alguien dice: «la guía 3 es la de desarrollo tradicional, así que enseña cascada». ¿Qué confunde?
  *Pista:* el «qué no es» del primer bloque de la parte 2: los dos sentidos de «tradicional».
- ¿Por qué trabajar con Scrum no es trabajar sin plan?
  *Pista:* el «qué no es» del segundo bloque de la parte 2, con la frase de la Scrum Guide sobre la previsibilidad.
- En la tabla de EJ-N7.4, ¿qué fila describe mejor lo que pasa en el Plan con los Bloques 1 y 2?
  *Pista:* las filas «Entrega» y «Gestión de cambios», frente a la columna derecha de «El caso con las dos miradas».
- ¿Cuándo no aplica? Cuando lo decidido de antemano es fijo de verdad, como la plataforma que propone el organismo: no hay nada que descubrir período a período, y se decide una vez.
  *Pista:* la primera fila de «El caso con las dos miradas».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Lo tradicional es malo y lo ágil es bueno» | «Definir todo al inicio sirve cuando se sabe todo al inicio; si no, conviene ajustar período a período» |
| «La guía 3 es tradicional, entonces es cascada» | «La guía 3 es la línea B: disciplinas y Scrum; cascada es el otro sentido de "tradicional"» |
| «En Scrum no se planifica» | «En Scrum cada período empieza planificando su trabajo, hacia un objetivo de largo plazo conocido» |

**Antipatrones.**
- **El contraste como veredicto.** Leer la tabla de EJ-N7.4 como prueba de que una forma gana, sin mirar cuánto se sabía al empezar.
- **Un solo sentido de «tradicional».** Usar la palabra sin decir si se habla de la línea B o de la cascada.
- **El Plan como cascada.** Leer las cuatro fases del Plan como etapas que no se superponen, sin ver los tres incrementos.

**Puntos clave.**
- La forma tradicional del mapa define al inicio requisitos, etapas y cronograma; Scrum asume que el conocimiento aparece mientras se trabaja.
- «Tradicional» tiene dos sentidos: cascada, y la línea B de esta guía, que usa Scrum.
- El Plan de la PPS fija la plataforma y los puntos de control, y deja crecer el producto.

#### 7. Anexo

El artefacto de esta sección es la tabla de contraste de un proyecto real. Se comenta aquí; no tiene archivo propio.

| Columna | Pregunta que la completa |
| --- | --- |
| Aspecto | ¿Qué decisión del proyecto se mira (plataforma, alcance, puntos de control, orden del trabajo)? |
| Fijado de antemano | ¿Qué quedó decidido antes de empezar, y con qué palabras lo dice la fuente? |
| Ajustado en el camino | ¿Qué se decide con lo que deja cada período o incremento? |
| Por qué | ¿Cuánto se sabía de este aspecto al empezar? |

**Lista de verificación.**
- [ ] Cada fila cita la fuente con sus palabras.
- [ ] Ninguna fila juzga: dice qué se fijó y por qué.
- [ ] El texto dice en qué sentido usa «tradicional».

**Fuentes.**
- La Scrum Guide, secciones «Scrum Theory», «Sprint Planning» y «Commitment: Product Goal» (ver [T-N7.1.2](#t-n7-1-2)).
- EJ-N7.4: `JG`, *Metodologías Ágiles y Gestión de Tareas con Jira*, §2.3 y §2.4; `MD`, *El Manifiesto Ágil y la documentación*, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/80-Metodos-Agiles/Manifiesto-y-Documentacion.md`, «Qué problema resuelve». Repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), en `82b2fe1` (ver [T-N7.1.2](#t-n7-1-2)).
- En este repositorio: `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1), paso 5; `01-Marco-De-Referencia/Marco-De-Referencia.md`, §7 y §9.

<a id="t-n7-1-4"></a>
### T-N7.1.4 Seis etapas del recorrido

Marca PPS: complementario · Escenarios: E7 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A ubicar cualquier paso del descenso de esta guía —problema, visión, historia, tarea, lista, período, incremento— en una de seis etapas, y a saber que las etapas se superponen y se devuelven trabajo.

**Qué se necesita.** [T-N7.1.1](#t-n7-1-1), para ver qué disciplinas trabajan en cada etapa.

Las disciplinas dicen quién mira cada parte del problema; no dicen en qué momento del recorrido está el equipo. Para eso sirven las etapas: comprender el problema, formular la solución, planificar, construir, verificar y evolucionar. Saber en qué etapa se está dice qué pregunta toca y qué artefacto falta. Esta sección da las seis, muestra que no forman una cascada y ubica en ellas los pasos que enseña el resto de la guía. Es la columna de proceso de la línea B.

#### 2. Definición

**¿En qué tramo del recorrido estamos, del problema a la mejora continua?**

Aquí «tramo» es un trecho del recorrido, no el tramo de ruta del caso.

**Respuesta: en una de las seis etapas del recorrido: comprender el problema, formular la solución, planificar y organizar, construir e implementar, verificar y evaluar, y evolucionar y mejorar.**

Resuelve saber qué pregunta toca ahora, y qué artefacto falta antes de pasar a la siguiente. **Qué no es:** una disciplina. Una disciplina trabaja en varias etapas: la gestión de producto formula la solución (etapa 2) y decide cómo evoluciona el producto (etapa 6). Las seis etapas y las disciplinas de cada una son criterio de esta guía, que sale del mismo temario no publicado que la lista de [T-N7.1.1](#t-n7-1-1). El Plan de Trabajo usa un corte más grueso del mismo recorrido: «Fases del ciclo de vida (análisis y relevamiento, diseño y planificación, desarrollo y pruebas, entrega y cierre)».

| Etapa | Pregunta que la identifica (criterio de esta guía) | Disciplinas que la trabajan |
| --- | --- | --- |
| 1 · Comprender el problema | ¿Qué pasa hoy, y a quién le pasa? | Análisis de negocio, con ingeniería de requisitos y pensamiento sistémico (mirar el problema como un todo cuyas partes se influyen) |
| 2 · Formular la solución | ¿Qué producto lo resuelve? | Gestión de producto, ingeniería de sistemas, diseño de la experiencia del usuario |
| 3 · Planificar y organizar | ¿En qué orden, con qué horas y con quién? | Dirección de proyectos, investigación operativa (métodos cuantitativos para repartir tiempo y recursos), Lean (el pensamiento que busca reducir el desperdicio); Scrum, como marco |
| 4 · Construir e implementar | ¿Cómo se hace? | Ingeniería de software, arquitectura, DevOps (la práctica que une el desarrollo con la operación) |
| 5 · Verificar y evaluar | ¿Cumple lo pedido? | Ingeniería de calidad, pruebas, validación de sistemas (comprobar que el sistema sirve para el uso real, además de cumplir lo especificado) |
| 6 · Evolucionar y mejorar | ¿Qué cambiamos para el período que viene? | Gestión de producto, Lean, gestión del conocimiento (guardar y compartir lo que el equipo aprendió) |

**¿Qué relación tienen las etapas entre sí en el tiempo?**

**Respuesta: se superponen y se retroalimentan; el recorrido es un mapa para ubicarse, no una secuencia obligatoria.**

Resuelve que el equipo no espere a «terminar el análisis» para empezar a planificar, ni dé por cerrada una etapa que la verificación vuelve a abrir. El mapa del recorrido (EJ-N7.1, ver [T-N7.1.3](#t-n7-1-3)) lo muestra en dos lugares: dice que «el análisis funcional y técnico ocurren en paralelo», y cierra el ciclo con una línea de vuelta, desde el último paso hasta arriba, rotulada «se realimenta». **Qué no es:** una cascada, en la que «Cada fase debe completarse antes de iniciar la siguiente» (`JG` §2.3, citada en [T-N7.1.3](#t-n7-1-3)).

```mermaid
flowchart LR
  S1["1 · Comprender<br/>el problema"] --> S2["2 · Formular<br/>la solución"]
  S2 --> S3["3 · Planificar<br/>y organizar"]
  S3 --> S4["4 · Construir<br/>e implementar"]
  S4 --> S5["5 · Verificar<br/>y evaluar"]
  S5 --> S6["6 · Evolucionar<br/>y mejorar"]
  S5 -.->|lo que falla| S1
  S6 -.->|el período que viene| S2
```

Las flechas llenas dan el sentido general; las de trazos, la vuelta.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Ubicar cada paso del descenso en su etapa, y saber qué artefacto falta antes de bajar al código (parte 4) | C3: el compromiso es el primero de tres incrementos; cada incremento que se alcance vuelve a pasar por las etapas (criterio de esta guía) |
| E1, E2 | El alta del tramo y la del bacheo pasan por las etapas 4 y 5, que enseñan las guías 1 y 2; esta guía llega hasta la tarea | — |
| E4 | La demostración en otra computadora es la verificación (etapa 5) del compromiso entero | — |
| E3, E5, E6 | No aplica: la edición desde QGIS y la extensión opcional recorren las mismas etapas, y esta sección no agrega nada propio en ellos | — |

#### 4. Ejemplos concretos

**Ejemplos: ninguno.** El temario no le asigna un ejemplo propio: la sección ubica los pasos que construyen las demás unidades, y el descenso completo de la línea B lo arma EJ-N7.6, en [U-N7.2](#u-n7-2). Lo que sigue es esa ubicación, paso por paso. Asignar cada paso a una etapa es criterio de esta guía, por las disciplinas que trabajan en cada una.

| Paso del descenso | Etapa | Dónde se enseña |
| --- | --- | --- |
| Problema | 1 | [T-N7.2.1](#t-n7-2-1) |
| Visión y objetivo del producto | 2 | [T-N7.2.2](#t-n7-2-2), [T-N7.2.3](#t-n7-2-3) |
| Épica | 2 | [T-N7.3.1](#t-n7-3-1) |
| Historia de usuario | 1 | [T-N7.3.3](#t-n7-3-3) |
| Tarea técnica | 3 | [T-N7.4.2](#t-n7-4-2) |
| Lista ordenada (Product Backlog) | 3 | [T-N7.5.1](#t-n7-5-1) |
| Período, su objetivo y su seguimiento | 3 | [U-N7.6](#u-n7-6) |
| Hito | 3 | [T-N7.7.1](#t-n7-7-1) |
| Incremento | 4 y 5 | [T-N7.5.3](#t-n7-5-3) |
| Revisión del resultado del período | 5 | [T-N7.6.5](#t-n7-6-5) |
| Retrospectiva y refinamiento | 6 | [T-N7.6.6](#t-n7-6-6), [T-N7.5.2](#t-n7-5-2) |

La historia queda en la etapa 1 aunque se escriba después de la visión: describe una necesidad de quien usa el sistema, que es lo que estudia la primera etapa. Es un ejemplo de por qué las etapas no son un orden.

#### 5. Preguntas guía

- El equipo está escribiendo los criterios «dado, cuando, entonces» de una historia. ¿En qué etapa está, y qué disciplina habla?
  *Pista:* la fila «Historia de usuario» de la tabla de la parte 4, y el párrafo que la sigue.
- Durante la verificación de un incremento aparece una necesidad que nadie había relevado. ¿A qué etapa vuelve el trabajo?
  *Pista:* las flechas de trazos del diagrama de la parte 2.
- ¿Por qué la gestión de producto aparece en dos etapas?
  *Pista:* el «qué no es» del primer bloque de la parte 2.
- ¿Cuál de las cuatro fases del Plan corresponde a las etapas 2 y 3?
  *Pista:* la cita del Plan al final del primer bloque de la parte 2, frente a la tabla de las seis etapas.
- ¿Cuándo no aplica? Cuando se usa para frenar el trabajo («no se diseña hasta terminar el análisis»): las etapas sirven para ubicarse, no para ordenar (criterio de esta guía).
  *Pista:* la respuesta del segundo bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Estamos en análisis, todavía no se puede planificar» | «Estamos sobre todo en la etapa 1; la planificación del primer período ya puede empezar» |
| «La etapa 4 es la de Ingeniería de Software» | «En la etapa 4 trabaja sobre todo la ingeniería de software; las disciplinas y las etapas son ejes distintos» |
| «Verificamos, falló, y lo anotamos para el final» | «Falló la verificación: el trabajo vuelve a la etapa que corresponde» |

**Antipatrones.**
- **Las etapas como cascada.** Exigir que una etapa termine para empezar la siguiente.
- **Etapa y disciplina, la misma cosa.** Llamar «etapa de análisis» a todo lo que hace el analista.
- **Saltar la etapa 6.** Cerrar el período sin preguntar qué se cambia para el siguiente.

**Puntos clave.**
- Seis etapas, del problema a la mejora continua.
- Se superponen y se devuelven trabajo: ubican, no ordenan.
- Cada paso del descenso de esta guía tiene su etapa, y una disciplina puede trabajar en varias.

#### 7. Anexo

El artefacto de esta sección es la tabla que ubica un paso en su etapa. Se comenta aquí; no tiene archivo propio.

| Columna | Pregunta que la completa |
| --- | --- |
| Paso | ¿Qué artefacto se está produciendo? |
| Etapa | ¿Qué pregunta de la tabla de las seis etapas responde ese artefacto? |
| Disciplina | ¿Quién tiene el método para producirlo ([T-N7.1.1](#t-n7-1-1))? |
| Vuelta posible | Si falla más adelante, ¿a qué etapa vuelve? |

**Lista de verificación.**
- [ ] Cada paso tiene una etapa, y la etapa se justifica por la pregunta que responde, no por el orden en que se hizo.
- [ ] Ningún paso queda bloqueado porque otra etapa «no terminó».
- [ ] La etapa 6 aparece al cerrar cada período.

**Fuentes.**
- `JG` §2.3 y el mapa del recorrido (EJ-N7.1): ver [T-N7.1.3](#t-n7-1-3).
- En este repositorio: `02-Mapa-Conceptual/mapa-simple.png`.

<a id="u-n7-2"></a>
## U-N7.2 Del problema al Product Goal

Marca PPS: esencial (tarea 1 del Plan de Trabajo)

**Qué es.** Antes de escribir la primera historia de usuario, el equipo tiene que poder decir tres cosas en pocas líneas: qué le pasa al organismo, qué producto imagina para resolverlo y qué parte de ese producto se construye ahora. Son los tres primeros pasos del descenso que recorre esta guía, del problema a las tareas del equipo: el **problema**, la **visión** y el **Product Goal** (el objetivo del producto en esta etapa). En el caso de estudio, el Plan de Trabajo de la PPS (la práctica profesional supervisada para la que se escriben estas guías) ya trae las tres piezas, con palabras del organismo y con otros nombres. Este capítulo enseña a reconocerlas en el Plan, a redactarlas para el caso y a separar cada una de la pieza vecina con la que se confunde.

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), en el escenario E7 del marco, «Del problema a las tareas del equipo» ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): el que va a la reunión de arranque de la tarea 1 del Plan, que se hace «para conocer el problema», y tiene que dejar por escrito lo que entendió. En la ruta de lectura de la PPS, el capítulo va en el primer tramo de horas, hasta las 16 h.

**Qué deja.** Tres piezas escritas para el caso: el enunciado del problema, en una o dos oraciones; la frase de visión, con la plantilla de cinco huecos; y el Product Goal de la etapa base, con la tabla de lo que entra y lo que no entra en las 60 horas del compromiso. Se comprueba de dos maneras. Con la prueba de identificación: dada una frase del caso, decir si es un problema, una visión, un Product Goal o uno de sus vecinos (una solución, un eslogan, una lista de funcionalidades). Y con el punto 6 de la definición de terminado del Plan, que el Plan pone para cada historia de usuario: «Su documentación y el registro de avance están actualizados» (Anexo B). Por analogía (criterio de esta guía), vale también para las tres piezas, que abren la documentación del proyecto.

**Qué hay que saber antes.**
- [U-N7.1](#u-n7-1) (esta guía, «Disciplinas, marcos y "tradicional"»): sobre todo qué estudian el análisis de negocio y la gestión de producto ([T-N7.1.1](#t-n7-1-1)), y las dos primeras etapas del recorrido, comprender el problema y formular la solución ([T-N7.1.4](#t-n7-1-4)).
- El caso de estudio, en el [Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso). No hace falta saber programar.

**Una palabra con tres sentidos.** En este capítulo, «etapa» es una etapa de la hoja de ruta del sistema: el Plan ordena el sistema completo en seis, y la práctica empieza la primera, la **etapa base** (Plan de Trabajo, §2.3). No son las seis etapas del recorrido de [T-N7.1.4](#t-n7-1-4) ni las etapas I0 a I7 del caso ([Marco de referencia, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Ejemplo base: EJ-N7.6 (AC, con `SALIDA.md`).** Las tres secciones usan el mismo ejemplo, cada una un paso. Demuestra el descenso entero de la línea B (el desarrollo tradicional con Scrum, [Marco de referencia, §7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)) sobre la porción conducida del caso, E1 → E2: el alta de un tramo con su superficie y el alta de un bacheo sobre ese tramo, en quince pasos, del problema al compromiso validado en el Encuentro 3. Cada paso trae seis campos: la pregunta, la respuesta en el caso, el «qué no es», el artefacto, el tema que lo enseña y el paso siguiente. Este capítulo usa los pasos 1 a 3. Precondiciones: el marco (§2 y §7) y las historias HC-1 a HC-9 del [caso de estudio dado, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias); un visor de Markdown. Resultado esperado: en cada uno de los tres pasos, decir qué pregunta responde, qué artefacto deja y qué paso lo usa; distinguir el problema de la solución, la visión del Product Goal, y el Product Goal de una lista de funcionalidades. Dónde: `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md`, en este repositorio. Es un documento y no tiene ejecución: su `SALIDA.md` registra la verificación del documento contra su lista (la estructura, los seis campos de cada paso, las historias, las remisiones y las citas), con el `sha256` del documento verificado, `9ba8b9d2…`.

**Temas.** [T-N7.2.1 Problema](#t-n7-2-1) · [T-N7.2.2 Visión](#t-n7-2-2) · [T-N7.2.3 Product Goal](#t-n7-2-3)

Los tres pasos del capítulo, con su pregunta y el vecino que no responde la pregunta. El paso 4, las épicas, ya es del capítulo siguiente.

```mermaid
flowchart TD
  P["1 · Problema<br/>¿Qué problema queremos resolver?<br/>no es la solución"] --> V["2 · Visión<br/>¿Qué producto imaginamos para resolverlo?<br/>no es un eslogan ni el objetivo de la etapa"]
  V --> G["3 · Product Goal<br/>¿Cuál es el gran objetivo del producto en esta etapa?<br/>no es toda la visión ni una lista de funcionalidades"]
  G -.-> E["4 · Épicas<br/>(U-N7.3)"]
```

<a id="t-n7-2-1"></a>
### T-N7.2.1 Problema

Marca PPS: esencial (tarea 1) · Escenarios: E7 · Ejemplos: EJ-N7.6 (AC, paso 1; ver la [apertura](#u-n7-2)) · EJ-N7.5 (AC, con `SALIDA.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir en una o dos oraciones la necesidad que justifica el proyecto, sin nombrar todavía pantallas, tablas ni tecnología, y a distinguirla de la solución y de la queja.

**Qué se necesita.** El caso de estudio ([Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)) y la etapa 1 del recorrido, comprender el problema ([T-N7.1.4](#t-n7-1-4)).

Todo descenso empieza por una pregunta que parece obvia y que casi nunca se responde por escrito: qué le pasa hoy a quien va a usar el sistema. La respuesta es el problema, el primer artefacto de esta guía. Se escribe antes que nada porque todo lo que viene después se juzga contra él: una visión que no lo resuelve, una historia que no lo acerca o una tarea que no sirve a ninguna historia son trabajo que sobra. Es trabajo del análisis de negocio, la disciplina que estudia cómo convertir las necesidades de una organización en soluciones ([T-N7.1.1](#t-n7-1-1)). En el caso, el organismo ya lo dijo en el Plan de Trabajo; esta sección enseña a leerlo, a bajarlo a la porción del caso y a escribir el propio sin colar la solución.

#### 2. Definición

**¿Qué le pasa hoy al organismo que justifica construir algo, dicho antes de decidir qué se va a construir?**

**Respuesta: el problema: la necesidad de alguien, escrita en una o dos oraciones que todavía no nombran la solución.**

Resuelve tener un punto fijo contra el que se mide todo lo demás. El Plan de Trabajo lo dice así: «El organismo necesita reemplazar su sistema vigente, el SAER, por un sistema web propio, de código abierto y documentado, que pueda mantener sin depender de un proveedor» (Plan de Trabajo, §1). El SAER es el sistema que el organismo usa hoy, y el Plan lo nombra así. En la porción del caso, la misma necesidad se vuelve concreta: el organismo «necesita registrar su red (zonas, rutas y tramos) y los elementos que cuelgan de cada tramo, empezando por el bacheo, con dos tipos de usuario, uno que consulta y otro que carga, y sabiendo siempre quién cargó qué y cuándo» ([caso de estudio dado, §1](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema)).

El enunciado del Plan nombra un tipo de sistema («web propio, de código abierto y documentado») y, aun así, es un problema y no una solución: esas palabras son condiciones que pone quien pide, no decisiones del equipo. Ningún diseño las cambia. Lo que el enunciado no nombra es lo que el equipo todavía tiene que decidir: pantallas, tablas, mapas, tecnología. Separar las condiciones de quien pide de las decisiones del equipo es criterio de esta guía.

**Qué no es:** la solución. «Necesitamos una pantalla de alta de tramos con un mapa» ya eligió la pantalla y el mapa; el problema dice qué necesita el organismo, no cómo se lo va a dar. Tampoco es la queja: el organismo describe su sistema como «viejo, sin actualización, riesgo de obsolescencia», pero el Plan registra cuál es la falla de fondo, porque el organismo «identifica esa dependencia», la de un proveedor, «como la falla que dejó a su sistema vigente en riesgo» (Plan de Trabajo, §2.1). Un sistema nuevo que siguiera dependiendo de un proveedor resolvería la queja y no el problema. Y no es el producto imaginado: eso es la visión ([T-N7.2.2](#t-n7-2-2)).

El enunciado del problema es lo que usa la pregunta siguiente: ¿qué producto imaginamos para resolverlo? ([T-N7.2.2](#t-n7-2-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Abre el descenso: el enunciado es el primer artefacto de I0, la etapa del caso que va del problema a la lista sin escribir código | C3: el problema es el mismo para el compromiso y para los Bloques; lo que cambia es cuánto se resuelve en cada uno ([T-N7.2.3](#t-n7-2-3)) |
| E1, E2 | Bajan el problema a la porción: registrar tramos con su superficie y bacheos sobre cada tramo, con quien consulta y quien carga, y con fecha y autor | C4: la superficie entra en el enunciado de E1 porque el alta del tramo la exige |
| E3 | La corrección de la geometría desde QGIS, el sistema de información geográfica que usan los técnicos, es parte del mismo problema, pero no del compromiso | C3: Bloques 1 y 2 |
| E4 | «Que pueda mantener sin depender de un proveedor» se comprueba, en parte, levantando el sistema desde cero en otra computadora (criterio de esta guía) | C3: compromiso (HC-9, que se demuestra en el Encuentro 4) |
| E5, E6 · No aplica | Son la extensión opcional `X` (el relevamiento sin señal y la revisión en oficina), que el Plan no incluye | — |

E1 a E7 son los escenarios del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), y C1 a C5, sus contextos ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); I0 es la primera etapa del caso ([§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)), y HC-1 a HC-9, las historias del caso ([caso de estudio dado, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)).

En C1 hay diferencia. La línea B, la de esta guía, baja desde el problema del organismo hasta las tareas. La línea C, el desarrollo guiado por especificaciones (SDD, *Spec-Driven Development*) que enseña la guía 5, arranca de una funcionalidad ya elegida: algo concreto que se quiere que el sistema haga (criterio de esta guía). Contraste con C: [T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1).

#### 4. Ejemplos concretos

**EJ-N7.6, paso 1 (AC; ver la [apertura](#u-n7-2)).** Lo que usa esta sección es el paso 1, «Problema». Su respuesta en el caso trae la cita del Plan de la parte 2 y la baja a la porción E1 → E2: registrar tramos y bacheos, con un usuario que consulta y otro que carga, y saber quién cargó cada dato y cuándo. Su «qué no es» trae este par, que es redacción del ejemplo:

| Malo (es una solución) | Bueno (es una necesidad) |
| --- | --- |
| «Necesitamos una pantalla de alta de tramos con un mapa.» | «El organismo necesita registrar sus tramos y saber quién cargó cada uno.» |

El artefacto del paso es el enunciado del problema, en una o dos oraciones, y el paso siguiente es la visión.

**EJ-N7.5 (AC, con `SALIDA.md`).** La idea inicial del caso. Demuestra cómo luce una idea antes de que existan historias: el problema, quiénes participan, el producto que se imagina y los pedidos sueltos de cada usuario («Quiero…»). Esta sección usa sus secciones 2 a 4, quiénes participan, el producto y los pedidos, para escribir el problema, y su sección 1, el problema, para compararlo; [T-N7.3.2](#t-n7-3-2) usa las secciones 4 a 6, los pedidos y adónde llegó cada uno. Precondiciones: haber leído el [Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso). Resultado esperado: escribir con tus palabras, desde pedidos que ya traen la solución puesta («en un mapa», «rápido»), el problema en una oración que no nombre pantallas ni tecnología, y recién después compararla con la sección 1 del documento. Dónde: `Ejemplos/03-Tradicional/EJ-N7.5-Idea-Y-Descubrimiento/Idea-Inicial.md`, en este repositorio. Es un documento redactado desde el caso de estudio dado, con datos ILUSTRATIVOS, y no tiene ejecución: su `SALIDA.md` registra la verificación del documento (sus seis secciones, los doce pedidos con su destino y las historias del caso), con el `sha256` del documento verificado, `cbfc0f9e…`. Una de sus casillas es justamente que el problema «no nombra pantallas ni tecnología», comprobada por lectura.

**Para reproducirlo** (una variante del paso 1 de «Cómo se usa», en el `README.md` de EJ-N7.5: aquí la sección 1 se lee al final, para que el ejercicio no se resuelva copiándola):
1. Abrí `Idea-Inicial.md` y leé sólo las secciones 2 a 4: quiénes participan, el producto que se imagina y los pedidos. Varios pedidos traen la solución puesta, como «Quiero ver los tramos dibujados en un mapa» o «Quiero que el sistema sea rápido».
2. Escribí, desde esos pedidos, el problema en una oración que no nombre pantallas ni tecnología: qué necesidad hay detrás de cada «Quiero…».
3. Pasale a tu oración la lista de verificación de la parte 7.
4. Recién entonces comparala con la sección 1 de `Idea-Inicial.md`, que va abajo, y con el paso 1 de `Descenso-Vial.md` (EJ-N7.6).

Para el paso 4, su sección 1, entera:

> Un organismo vial tiene que registrar su red, es decir, sus zonas, sus rutas y los tramos de cada ruta, y también los elementos que cuelgan de cada tramo, empezando por los bacheos. Unas personas sólo consultan esos datos y otras los cargan. El organismo necesita saber siempre quién cargó cada dato y cuándo.
>
> Hoy el organismo trabaja con un sistema que quiere reemplazar por uno propio, que pueda mantener sin depender de un proveedor.

El primer párrafo es el problema de la porción; el segundo, el del Plan, sin la queja.

#### 5. Preguntas guía

- Un compañero escribe: «El problema es que necesitamos una API para cargar tramos». ¿Qué parte es solución, y cómo lo reescribís como necesidad?
  *Pista:* el primer «qué no es» de la parte 2 y el par malo y bueno del paso 1, en la parte 4.
- El organismo dice que su sistema es «viejo, sin actualización». ¿Es ese el problema? ¿Qué le preguntarías para llegar a la falla de fondo?
  *Pista:* la cita del Plan, §2.1, en el segundo «qué no es» de la parte 2.
- En el enunciado del Plan aparece «sistema web propio, de código abierto». ¿Es una solución colada en el problema? ¿Por qué?
  *Pista:* el segundo párrafo de la parte 2, sobre las condiciones de quien pide.
- ¿Qué cambia en el enunciado cuando lo bajás a la porción E1 → E2?
  *Pista:* la fila E1, E2 de la parte 3 y el primer párrafo de la sección 1 de EJ-N7.5.
- ¿Cuándo no aplica? Cuando no hay una necesidad nueva: una corrección puntual sobre algo que ya existe parte del problema de la historia que corrige, y no se escribe otro. En la PPS siempre aplica: la tarea 1 arranca «para conocer el problema».
  *Pista:* la fila E7 de la parte 3 y el bloque «Para quién» de la apertura.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Necesitamos un sistema con mapa y usuarios» (nombra la solución) | «El organismo necesita registrar sus tramos y los bacheos de cada tramo, y saber quién cargó cada dato y cuándo» |
| «El SAER es viejo» (la queja) | «El organismo depende de un proveedor para mantener su sistema, y esa dependencia lo dejó en riesgo» (redacción de esta guía sobre el Plan, §2.1) |
| «Mejorar la gestión vial» (sirve para cualquier organismo y no dice a quién le pasa qué) | «Quien carga necesita registrar los tramos y sus bacheos; quien consulta, verlos sin poder cambiarlos» |

Las frases de la tabla son redacción de esta guía, salvo las que dicen de dónde salen.

**Antipatrones.** Escribir el problema después de la solución, para justificarla; un enunciado de una página, que nadie relee; inventar cifras del organismo («se pierden el 40 % de los datos») y presentarlas como dichas por él; copiar la queja tal como llegó; meter en el problema las decisiones del equipo (Blazor, PostgreSQL, un mapa).

**Puntos clave.**
- El problema es una necesidad de alguien, en una o dos oraciones, sin pantallas ni tecnología.
- Las condiciones que pone quien pide (propio, abierto, sin proveedor) pueden estar en el enunciado; las decisiones del equipo, no.
- La queja no es el problema: hay que llegar a la falla de fondo.
- Todo lo que sigue en el descenso se juzga contra este enunciado.

#### 7. Anexo

El enunciado no tiene archivo propio en la guía: se comenta aquí. Va al principio de la documentación de la tarea 1, junto a la minuta de arranque (criterio de esta guía: el Plan pide la minuta, no un documento con este nombre).

| Campo | Pregunta que lo completa |
| --- | --- |
| A quién le pasa | ¿Qué actor del marco tiene la necesidad? Un rol o una organización, nunca un componente |
| Qué le pasa hoy | ¿Qué no puede hacer, o qué hace mal, con lo que tiene? |
| Por qué importa | ¿Qué riesgo o qué costo trae no resolverlo? Si la respuesta es una queja, preguntá una vez más «¿y por qué eso es un problema?» |
| Condiciones de quien pide | ¿Qué exigió quien pide, que el equipo no puede cambiar? |
| De dónde sale | ¿Dónde lo dijo quien pide: la minuta de arranque, una entrevista, el Plan? |

**Lista de verificación.**
- [ ] Cabe en una o dos oraciones.
- [ ] Dice a quién le pasa.
- [ ] No nombra pantallas, tablas, mapas ni tecnología, salvo como condición de quien pide.
- [ ] Llega a la falla de fondo, no se queda en la queja.
- [ ] Dice de dónde sale.

**Fuentes.**
- En este repositorio: `01-Marco-De-Referencia/Marco-De-Referencia.md`, §1, §2, §3, §4, §5 y §7; `01-Marco-De-Referencia/Caso-De-Estudio.md` (versión 0.2.0), §1 y §3; `Ejemplos/03-Tradicional/EJ-N7.5-Idea-Y-Descubrimiento/` y `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/`.

<a id="t-n7-2-2"></a>
### T-N7.2.2 Visión

Marca PPS: esencial (tarea 1) · Escenarios: E7 · Ejemplos: EJ-N7.6 (AC, paso 2; ver la [apertura](#u-n7-2)) · EJ-N7.2 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la visión del producto en una sola frase, con una plantilla de cinco huecos, y a probar si es específica o si serviría para cualquier otro producto.

**Qué se necesita.** El enunciado del problema de [T-N7.2.1](#t-n7-2-1).

Con el problema escrito, la pregunta siguiente es qué producto lo resolvería. La respuesta es la visión: una frase que dice para quién es el producto, qué necesita esa persona u organización, qué es el producto, qué le da y en qué se distingue de lo que se usa hoy. Sirve para decidir: cuando dos pedidos compiten, gana el que acerca la visión. Es trabajo de la gestión de producto ([T-N7.1.1](#t-n7-1-1)), en la etapa 2 del recorrido, formular la solución ([T-N7.1.4](#t-n7-1-4)). Scrum no la pide: la plantilla sale de la guía de estudio de Scrum de Lab-Documentos (EJ-N7.2), que la pone como primer paso, antes de armar el Product Backlog.

#### 2. Definición

**¿Qué producto imaginamos para resolverlo?**

**Respuesta: la visión: una frase que dice para quién es el producto, qué necesita, qué es el producto, qué beneficio le da y frente a qué alternativa.**

Resuelve priorizar. La guía de estudio de EJ-N7.2 lo dice así: «La visión es una frase única que ancla todas las decisiones de priorización. Sin ella, cualquier feature parece igual de importante.» (*feature* es una funcionalidad). En el caso, el Plan de Trabajo da el producto con palabras del organismo, como «objetivo del sistema»: un «sistema web propio, accesible desde cualquier máquina, de código abierto y documentado, que releve la red, evalúe su estado, la priorice con un motor propio y arme un plan anual básico» (Plan de Trabajo, §2.2). El Plan no usa la palabra «visión» para esto, ni para nada: la palabra no aparece en su texto completo (búsqueda de «visión» como palabra entera, 2026-12-09). Leer su «objetivo del sistema» como la visión del producto es criterio de esta guía. Al objetivo del Plan le faltan, para ser una visión completa, para quién es y frente a qué alternativa: los huecos que agrega la plantilla (parte 4).

**Qué no es:** el objetivo de esta etapa. La visión abarca el sistema entero, que el Plan reparte en seis etapas; la práctica empieza sólo la primera, y su objetivo es el Product Goal ([T-N7.2.3](#t-n7-2-3)). Tampoco es un eslogan: «si la visión se puede aplicar a cualquier producto, es demasiado vaga» (EJ-N7.2, paso 1). No es el problema, que todavía no imagina ningún producto ([T-N7.2.1](#t-n7-2-1)). Y no es un artefacto de Scrum: *The Scrum Guide*, la fuente que define Scrum, no la nombra; la palabra *vision* no aparece en su texto (búsqueda en la versión web, 2026-12-09). Sus tres artefactos son el Product Backlog, el Sprint Backlog y el Incremento.

La frase de visión es lo que usa la pregunta siguiente: ¿cuál es el gran objetivo del producto en esta etapa? ([T-N7.2.3](#t-n7-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La frase ancla las decisiones del descenso: una épica o una historia que no acerca la visión se discute antes de entrar al backlog | C3: la visión es la misma para el compromiso, los Bloques y las etapas siguientes; lo que cambia con el alcance es el Product Goal |
| E1, E2 | El tramo y el bacheo son parte de «releve la red»: la porción no cambia la frase | — |
| E3, E4 · No cambian la visión | La edición desde QGIS (E3) y la demostración en contenedores (E4) son maneras de usar y de entregar el mismo producto; entran en el Product Goal ([T-N7.2.3](#t-n7-2-3)), no en esta frase | C3: E3, Bloques 1 y 2; E4, compromiso |
| E5, E6 · No aplica | Son la extensión opcional `X`, fuera del Plan | — |

En C1, la misma diferencia que en [T-N7.2.1](#t-n7-2-1).

#### 4. Ejemplos concretos

**EJ-N7.2 (E).** La guía de estudio «Cómo arrancar un proyecto con Scrum», de Lab-Documentos, en su «Paso 1 — Formalizar la Visión del producto». Demuestra la plantilla de visión de cinco huecos y su criterio de calidad, y tres visiones completas en dominios ajenos al caso: un sistema de turnos para una clínica, uno de inventario para una ferretería y una plataforma de cursos en línea. Precondiciones: ninguna; un visor de Markdown. Resultado esperado: encontrar la plantilla y el criterio en el paso 1, y en cada uno de los ejemplos A, B y C, su visión con los cinco huecos llenos. Dónde: repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, en `82b2fe1`. Lo usan también [T-N7.5.1](#t-n7-5-1) y [T-N7.5.2](#t-n7-5-2).

La plantilla, tal como la da el paso 1:

```text
"Para [quién], que [necesita],
el sistema [nombre del producto] es [qué tipo de sistema]
que [beneficio clave],
a diferencia de [alternativa actual que el cliente usa hoy]."
```

La plantilla tiene seis corchetes y esta guía cuenta cinco huecos: el nombre y el tipo de sistema forman uno solo, qué es el producto, porque se llenan juntos (criterio de esta guía). Las tablas de esta parte y del anexo cuentan así.

Y la visión de su ejemplo A, la clínica: «Para pacientes que necesitan sacar turno médico sin llamar por teléfono, el sistema TurnoYa es una aplicación web que permite reservar, cancelar y reprogramar turnos en tiempo real, a diferencia de llamar al consultorio en horario de atención y esperar en línea.»

**EJ-N7.6, paso 2 (AC; ver la [apertura](#u-n7-2)).** Lo que usa esta sección es el paso 2, «Visión»: la plantilla de EJ-N7.2 llena con el caso. La frase es redacción del ejemplo:

> Para el organismo vial, que necesita conocer su red y su inventario y saber quién cargó cada dato, el Sistema de Gestión de la Conservación Vial es un sistema web propio, de código abierto y documentado, que registra la red, evalúa su estado, la prioriza y arma un plan anual básico, a diferencia del sistema vigente, que el organismo quiere reemplazar por uno que pueda mantener sin depender de un proveedor.

De dónde sale cada hueco:

| Hueco | En el caso | De dónde sale |
| --- | --- | --- |
| Para [quién] | El organismo vial | El problema ([T-N7.2.1](#t-n7-2-1)) |
| que [necesita] | Conocer su red y su inventario, y saber quién cargó cada dato | El problema de la porción ([caso de estudio dado, §1](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema)) |
| el sistema [nombre] es [tipo] | Sistema de Gestión de la Conservación Vial; un sistema web propio, de código abierto y documentado | El título del Plan y su objetivo del sistema (§2.2) |
| que [beneficio clave] | Registra la red, evalúa su estado, la prioriza y arma un plan anual básico | El objetivo del sistema (§2.2) |
| a diferencia de [alternativa] | El sistema vigente, que no puede mantener sin un proveedor | El problema del Plan (§1) |

El «qué no es» del paso trae el par: la frase vaga «Un sistema moderno y eficiente para el organismo.», redacción del ejemplo, frente a la visión de arriba, que nombra quién, qué necesita y qué la distingue de lo que se usa hoy.

**Para reproducirlo:**
1. Copiá la plantilla de EJ-N7.2.
2. Llená cada hueco con tu enunciado del problema ([T-N7.2.1](#t-n7-2-1)) y con el objetivo del sistema del Plan (§2.2).
3. Hacé la prueba del cambio de nombre de la parte 6.
4. Compará tu frase con el paso 2 de `Descenso-Vial.md` (EJ-N7.6) y anotá qué hueco llenaste distinto.

#### 5. Preguntas guía

- Cambiá en tu visión sólo el nombre del producto por el de un sistema de turnos, y dejá todo lo demás igual. ¿Sigue siendo verdadera? Si es así, resiste el cambio de nombre y es vaga: ¿qué hueco quedó vago?
  *Pista:* la cita «si la visión se puede aplicar a cualquier producto…», en el «qué no es» de la parte 2, y la prueba de la parte 6.
- ¿Qué huecos de la plantilla se llenan con el problema de [T-N7.2.1](#t-n7-2-1), y cuál dice en qué se distingue el producto de lo que se usa hoy?
  *Pista:* la tabla «De dónde sale cada hueco», en la parte 4.
- Un compañero propone como visión «Iniciar el módulo de red vial e inventario». ¿Qué escribió, en realidad?
  *Pista:* el primer «qué no es» de la parte 2 y la parte 2 de [T-N7.2.3](#t-n7-2-3).
- ¿Por qué la plantilla no sale de la Scrum Guide, y de dónde sale?
  *Pista:* el último «qué no es» de la parte 2 y EJ-N7.2, en la parte 4.
- ¿Cuándo no aplica? Cuando el producto ya tiene una visión escrita y vigente: se usa y no se reescribe en cada período. En la PPS aplica una vez, al arrancar: el Plan da el objetivo del sistema, pero no para quién es ni frente a qué alternativa.
  *Pista:* el final del primer párrafo de la parte 2 y la fila E7 de la parte 3.

#### 6. Criterios de calidad

**La prueba del cambio de nombre** (criterio de esta guía, que pone en práctica el de EJ-N7.2): se reemplaza sólo el nombre del producto por el de otro, de otro rubro, y se relee la frase. Si sigue siendo verdadera, resiste el cambio de nombre, y eso quiere decir que es vaga. La buena visión no lo resiste.

| Malo | Bueno |
| --- | --- |
| «Un sistema moderno y eficiente para el organismo» (resiste el cambio de nombre: sirve para cualquiera, es vaga) | La visión del paso 2 de EJ-N7.6: dice quién, qué necesita y frente a qué alternativa |
| «Un sistema en .NET con Blazor y PostgreSQL» (nombra la tecnología, no el beneficio) | «… que registra la red, evalúa su estado, la prioriza y arma un plan anual básico» |
| «Alta de tramos, alta de bacheos, consulta y usuarios» (es una lista de funcionalidades) | Una sola frase con los cinco huecos; las funcionalidades llegan después, como épicas e historias ([U-N7.3](#u-n7-3)) |

Las frases de la tabla son redacción de esta guía, salvo las que dicen de dónde salen.

**Antipatrones.** Escribir la visión con la tecnología elegida; una visión de un párrafo, que ya no ancla nada; cambiar la visión en cada período; olvidar el hueco «a diferencia de», que es el que obliga a decir por qué el producto vale la pena; confundir la visión con el objetivo de la etapa.

**Puntos clave.**
- La visión es una sola frase con cinco huecos: para quién, qué necesita, qué es, qué le da y frente a qué.
- Si sirve para cualquier producto, es vaga.
- Abarca el sistema entero; el objetivo de la etapa es el Product Goal.
- Scrum no la pide: es una práctica de la gestión de producto.

#### 7. Anexo

La visión no tiene archivo propio en la guía: se comenta aquí la plantilla de EJ-N7.2.

| Hueco | Pregunta que lo completa |
| --- | --- |
| Para [quién] | ¿Quién recibe el producto? La organización o el rol que tiene el problema |
| que [necesita] | ¿Qué necesidad del enunciado del problema resuelve? |
| el sistema [nombre del producto] es [qué tipo de sistema] | ¿Cómo se llama el producto, y qué clase de cosa es, con las condiciones de quien pide? |
| que [beneficio clave] | ¿Qué podrá hacer quien lo recibe que hoy no puede? |
| a diferencia de [alternativa actual] | ¿Qué usa hoy, y en qué falla? |

**Lista de verificación.**
- [ ] Es una sola frase.
- [ ] Tiene los cinco huecos llenos.
- [ ] No resiste el cambio de nombre: con el nombre de otro producto deja de ser verdadera.
- [ ] No nombra tecnología, salvo las condiciones de quien pide.
- [ ] Abarca el sistema, no sólo la etapa que se empieza.

**Fuentes.**
- Guía de estudio «Cómo arrancar un proyecto con Scrum», repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, en `82b2fe1` (2026-09-28), consultado el 2026-12-09, «Paso 1 — Formalizar la Visión del producto» y «Ejemplo A» (EJ-N7.2).
- *The Scrum Guide*, Ken Schwaber y Jeff Sutherland, noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09 (en adelante, la Scrum Guide).
- En este repositorio: `01-Marco-De-Referencia/Caso-De-Estudio.md`, §1; `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/`.

<a id="t-n7-2-3"></a>
### T-N7.2.3 Product Goal

Marca PPS: esencial (tarea 1) · Escenarios: E7 · Ejemplos: EJ-N7.6 (AC, paso 3; ver la [apertura](#u-n7-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir en una frase el objetivo del producto para la etapa que se empieza, a ubicarlo dentro de la visión, y a separar la parte que se compromete con las horas mínimas de la que queda para después.

**Qué se necesita.** La visión de [T-N7.2.2](#t-n7-2-2).

La visión describe el sistema entero, y nadie lo construye de una vez. El Product Goal recorta de ella el estado del producto que el equipo persigue ahora, y todo lo que se planifique en la etapa se mide contra él. Es la pieza que une la visión con el Product Backlog: la Scrum Guide lo pone adentro del backlog, como su compromiso. En el caso, el Plan de Trabajo lo da como «objetivo general de la práctica»: iniciar el módulo de red vial e inventario, la etapa base. Como estado del producto, es ese módulo completo. Y como las horas de cada practicante tienen un mínimo, el Plan separa dentro de ese objetivo la parte que se compromete con 60 horas; esa tabla responde qué queda afuera.

#### 2. Definición

**¿Hacia qué estado del producto apunta el equipo durante toda esta etapa, de modo que todo lo que planifique se mida contra él?**

**Respuesta: el Product Goal: el estado futuro del producto que el equipo persigue en esta etapa; en el caso, el módulo de red vial e inventario completo, que es la etapa base.**

Resuelve que el equipo sepa qué entra y qué no entra en lo que planifica. La Scrum Guide lo define así: «The Product Goal describes a future state of the product which can serve as a target for the Scrum Team to plan against.» (el Product Goal describe un estado futuro del producto que le sirve al equipo de blanco para planificar). Y lo ubica: «The Product Goal is in the Product Backlog.» Es el compromiso de ese artefacto: «For the Product Backlog it is the Product Goal.» Hay uno por vez: «The Product Goal is the long-term objective for the Scrum Team. They must fulfill (or abandon) one objective before taking on the next.» Lo desarrolla y lo comunica el Product Owner, que responde por «Developing and explicitly communicating the Product Goal». En la versión web de la Scrum Guide no aparece que el Product Owner lo apruebe (búsqueda de *approv-* en su texto, 2026-12-09: ninguna coincidencia). En el caso, el Product Owner tiene un análogo parcial en los tutores que aprueban la lista ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)): el tutor de la entidad aprueba «el catálogo, las historias, el diccionario de datos, el plan de incrementos y cada demostración» (Plan de Trabajo, §2.5). El objetivo general, en cambio, está escrito en el Plan, que aprueba la facultad (§1).

El Plan de Trabajo lo da como «objetivo general de la práctica»: «Iniciar […] el desarrollo del módulo de red vial e inventario del Sistema de Gestión de la Conservación Vial, que constituye la etapa base de su hoja de ruta» (Plan de Trabajo, §2.2). El Plan lo escribe como objetivo de la práctica: «Iniciar…» es algo que hacen los practicantes, no un estado del producto. Como estado del producto, es el módulo de red vial e inventario de la etapa base, completo. El Plan no usa la expresión «Product Goal» (búsqueda en su texto completo, 2026-12-09): leer ese objetivo así, como el Product Goal, es criterio de esta guía. La hoja de ruta tiene seis etapas, y la regla de la Scrum Guide de un objetivo por vez encaja con ella: cada etapa sería un Product Goal, y el de la práctica es el primero.

**Qué no es:** toda la visión. La visión habla del sistema completo, que también evalúa la red y la prioriza; el Product Goal es sólo la etapa base. Tampoco es una lista de funcionalidades: es un estado del producto. No son los «objetivos de producto» del Plan, aunque se llamen casi igual: son siete metas de la etapa base (la red vial e inventario, la fecha y el autor de toda escritura, el trabajo desde QGIS, el mapa web, los contenedores y el traspaso, el acceso de sólo lectura desde QGIS y el estudio de factibilidad), y las que describen una capacidad funcional se vuelven épicas en el paso siguiente ([T-N7.3.1](#t-n7-3-1)). Y no es el Sprint Goal, el objetivo de un solo período ([T-N7.6.2](#t-n7-6-2)).

**¿Qué parte de ese estado se promete con las horas mínimas de cada practicante, y qué queda para las horas que las superen?**

**Respuesta: el compromiso: la parte del Product Goal que el Plan se compromete a entregar con 60 horas por practicante; el resto es el alcance de ampliación, en los Bloques 1 a 3.**

Resuelve que el equipo sepa qué se evalúa como cumplimiento. El Plan lo dice así: «Los objetivos de producto describen la etapa base completa. Con el mínimo de sesenta horas, la práctica compromete la parte de ellos que cabe en su primer incremento» (Plan de Trabajo, §2.2). Lo que sigue se hace con las horas que sobren, y «El cumplimiento del plan no depende de que un practicante supere el mínimo» (§2.3). Los Bloques 1 y 2 completan la etapa base, y el Bloque 3 la excede (§2.3); los términos están en el [Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario). **Qué no es:** un segundo Product Goal. Es un corte del mismo objetivo, que se entrega primero (criterio de esta guía); el objetivo sigue siendo la etapa base completa. Tampoco es una fecha: el Plan fija sus puntos de control en horas acumuladas ([T-N7.7.2](#t-n7-7-2)).

```mermaid
flowchart TD
  VI["Visión: el sistema completo<br/>(hoja de ruta de seis etapas)"] --> EB["Product Goal: la etapa base<br/>el módulo de red vial e inventario, completo"]
  VI --> EH["Etapas del horizonte<br/>(propuestas para planes siguientes)"]
  EB --> CO["Compromiso: 60 h por practicante<br/>(primer incremento)"]
  EB --> BL["Alcance de ampliación<br/>Bloques 1 y 2 completan la etapa;<br/>Bloque 3 la excede"]
```

El Product Goal, con la tabla de lo comprometido, es lo que usa la pregunta siguiente: ¿qué grandes capacidades necesita el producto? ([T-N7.3.1](#t-n7-3-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Fija qué se descompone en épicas ([T-N7.3.1](#t-n7-3-1)) y qué se ordena en el Product Backlog ([T-N7.5.1](#t-n7-5-1)) | C3: el compromiso, los Bloques 1 y 2 (completan la etapa base) y el Bloque 3 (la excede) |
| E1, E2 | Caen enteros en la parte comprometida del objetivo de producto 1: zonas y rutas, el tramo con su superficie y el bacheo | C3: compromiso; C4: la superficie del tramo está en el objetivo |
| E3 | Es el objetivo de producto 3, alta y corrección desde QGIS: nada en el compromiso | C3: Bloques 1 y 2 |
| E4 | Es la parte comprometida del objetivo de producto 5: contenedores, documentación e informe de traspaso, sin el respaldo | C3: compromiso (HC-9, que se demuestra en el Encuentro 4) |
| E5, E6 · No aplica | Son la extensión opcional `X`, fuera de la etapa base | — |

En C1, la misma diferencia que en [T-N7.2.1](#t-n7-2-1).

#### 4. Ejemplos concretos

**EJ-N7.6, paso 3 (AC; ver la [apertura](#u-n7-2)).** Lo que usa esta sección es el paso 3, «Product Goal». Su respuesta en el caso trae el objetivo general del Plan, dice que el Plan lo escribe como objetivo de la práctica y lo lee como estado del producto, en una forma corta que es redacción del ejemplo: «el módulo de red vial e inventario de la etapa base, completo» (parte 2). Trae también las dos citas de la Scrum Guide de la parte 2 y esta tabla, que arma con el Plan (§2.2, último párrafo):

| Objetivo de producto (Plan, §2.2) | Parte comprometida con 60 h |
| --- | --- |
| 1 · Red vial e inventario | Zonas y rutas como datos iniciales, el tramo con su superficie y el primer tipo de elemento, el bacheo |
| 2 · Fecha y autor de toda escritura | Sólo por la vía de la aplicación |
| 3 · Alta y corrección desde QGIS | Nada |
| 4 · Mapa web de consulta | Nada |
| 5 · Contenedores, respaldo, documentación y traspaso | Contenedores, documentación técnica e informe de traspaso, sin respaldo |
| 6 · Acceso de sólo lectura desde QGIS | Nada |
| 7 · Estudio de factibilidad | El estudio, sin la prueba exploratoria |

La porción E1 → E2 está entera dentro del objetivo 1 comprometido. El «qué no es» del paso separa el Product Goal de toda la visión y de una lista de funcionalidades, y su paso siguiente, el 4, parte el Product Goal en épicas.

El último párrafo de §2.2 del Plan, del que sale la segunda columna, dice:

> Los objetivos de producto describen la etapa base completa. Con el mínimo de sesenta horas, la práctica compromete la parte de ellos que cabe en su primer incremento: del objetivo 1, las zonas y rutas cargadas como datos iniciales, el tramo con su tipo de superficie y el primer tipo de elemento, el bacheo o daño de pavimento; del objetivo 2, el registro de la fecha y el autor por la vía de la aplicación; del objetivo 5, el sistema en contenedores, la documentación técnica y el informe de traspaso; y el objetivo 7, sin la prueba exploratoria. […]

**Para reproducirlo:**
1. Leé el objetivo general de la práctica, citado en la parte 2, y escribí el Product Goal en una frase que nombre un estado del producto: ni una lista ni una actividad.
2. Armá la tabla: una fila por cada uno de los siete objetivos de producto (el tercer «qué no es» de la parte 2), y en la segunda columna la parte que compromete el párrafo citado arriba.
3. Marcá en qué fila cae la porción E1 → E2, y qué filas quedan en «Nada».
4. Compará tu frase y tu tabla con el paso 3 de `Descenso-Vial.md` (EJ-N7.6).

#### 5. Preguntas guía

- ¿Qué del Product Goal queda fuera de las 60 horas del compromiso?
  *Pista:* la tabla del paso 3, en la parte 4, y el segundo bloque de la parte 2.
- Tu equipo escribe como Product Goal «Alta de tramos, alta de bacheos, inicio de sesión». ¿Qué es eso, y cómo lo reescribís?
  *Pista:* el «qué no es» del primer bloque de la parte 2, sobre la lista de funcionalidades.
- ¿Por qué los siete «objetivos de producto» del Plan no son el Product Goal, si se llaman casi igual? ¿En qué se convierten?
  *Pista:* el tercer «qué no es» del primer bloque de la parte 2, y el paso 4 de `Descenso-Vial.md`.
- Si en el Encuentro 1 el organismo pidiera pasar a otra etapa de la hoja de ruta, ¿qué dice la Scrum Guide que tiene que pasar con el objetivo de ahora?
  *Pista:* la cita «fulfill (or abandon)», en el primer bloque de la parte 2.
- ¿Quién cumple en el caso parte de la función del Product Owner, y qué aprueba?
  *Pista:* el final del primer párrafo de la parte 2 y el [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores).
- ¿Cuándo no aplica? En Scrum siempre hay uno, porque es el compromiso del Product Backlog. En un producto chico puede coincidir con la visión, pero se escribe igual (criterio de esta guía). En la PPS no coinciden: la visión abarca seis etapas y la práctica empieza la primera.
  *Pista:* la cita «For the Product Backlog it is the Product Goal», en el primer bloque de la parte 2, y el diagrama del segundo bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «ABM de tramos y bacheos» (una lista; ABM es alta, baja y modificación) | «El módulo de red vial e inventario de la etapa base, completo» (un estado del producto) |
| «Un sistema que releve, evalúe y priorice la red» (es la visión entera) | El Product Goal de la etapa base, con la tabla de lo comprometido |
| «Terminar todo en 60 horas» (confunde el objetivo con el compromiso) | El objetivo es la etapa base completa; el compromiso es la parte de él que se entrega con 60 horas |

Las frases de la tabla son redacción de esta guía, salvo las que dicen de dónde salen.

**Antipatrones.** Tener dos Product Goal a la vez; escribirlo como lista de pantallas; no separar lo comprometido de lo que queda para las horas que sobren, y después no saber qué se evalúa; fijarlo en fechas; confundirlo con el Sprint Goal de un período.

**Puntos clave.**
- El Product Goal es un estado futuro del producto: el blanco contra el que se planifica.
- Uno por vez: se cumple o se abandona antes de tomar el siguiente.
- En el caso, es el módulo de red vial e inventario de la etapa base, completo; el compromiso de 60 horas es la parte que se entrega primero.
- Los «objetivos de producto» del Plan no son el Product Goal: los funcionales se vuelven épicas.

#### 7. Anexo

El Product Goal no tiene archivo propio en la guía: se comenta aquí. Va al principio del Product Backlog, que es donde lo pone la Scrum Guide ([T-N7.5.1](#t-n7-5-1)).

| Campo | Pregunta que lo completa |
| --- | --- |
| Product Goal | ¿Qué estado del producto se persigue en esta etapa? Una frase, sin lista |
| Etapa | ¿Qué etapa de la hoja de ruta es? |
| Lo comprometido | ¿Qué parte de cada objetivo de producto se entrega con las horas mínimas? |
| Lo que queda afuera | ¿Qué va a los Bloques, y qué a las etapas siguientes? |
| Quién lo desarrolla y lo comunica | ¿Quién cumple en el caso esa parte de la función del Product Owner? |
| Cómo se sabe que se cumplió | ¿Contra qué criterio se valida? El criterio de cierre del Plan (Anexo B) y el incremento ([T-N7.5.3](#t-n7-5-3)) |

**Lista de verificación.**
- [ ] Es una sola frase que describe un estado del producto.
- [ ] Es más chico que la visión y cabe en una etapa.
- [ ] Hay uno solo.
- [ ] La tabla dice qué se compromete de cada objetivo de producto y qué queda afuera.
- [ ] Dice quién lo desarrolla y lo comunica.

**Fuentes.**
- La Scrum Guide (ver [T-N7.2.2](#t-n7-2-2)): «Product Owner», «Scrum Artifacts» y «Commitment: Product Goal».
- En este repositorio: `01-Marco-De-Referencia/Marco-De-Referencia.md`, §4 y §9; `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/`.

<a id="u-n7-3"></a>
## U-N7.3 Épicas, descubrimiento e historias

Marca PPS: esencial (tarea 2 del Plan de Trabajo)

**Qué es.** El capítulo anterior, [U-N7.2](#u-n7-2), dejó tres frases: el problema del organismo, la visión del producto y el objetivo de la etapa (Product Goal). Con eso todavía no se puede programar, porque nadie dijo qué tiene que poder hacer cada persona que use el sistema ni cómo se comprueba que lo hace. Este capítulo baja del objetivo a las historias de usuario en cuatro pasos: parte el objetivo en capacidades grandes (las épicas), descubre con los usuarios qué necesita cada rol, escribe cada necesidad como una historia y le pone los criterios con que un compañero comprueba que está cumplida. Es la tarea 2 del Plan de Trabajo de la práctica profesional supervisada (PPS), que pide redactar «las historias de usuario de cada porción con criterios de aceptación en la forma «dado, cuando, entonces»».

**Para quién.** El practicante que va a escribir las historias de su porción del compromiso (el compromiso, la porción, los Bloques y los Encuentros están en el [glosario del marco, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)), en el escenario E7 del marco, «Del problema a las tareas del equipo», y con las historias de E1 (el alta del tramo con su superficie) y de E2 (el alta del bacheo) ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). E1 a E7 son los escenarios del marco; C1 a C5, sus contextos ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); I0 a I7, las etapas del caso ([§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Sirve también a quien integra IA en la aplicación: su ruta de lectura (RL-3) lee sólo este capítulo de la guía 3, antes de [U-N12.2](../06-Capa-IA/Capa-IA.md#u-n12-2). Quien entra por esa ruta sin leer [U-N7.2](#u-n7-2) encuentra el Product Goal y los siete objetivos de producto del Plan en el paso 3 de EJ-N7.6.

**Qué deja.** Descomponer una épica en historias con rol, acción y beneficio, escribir sus criterios «dado, cuando, entonces» y corregir una historia mal escrita. El artefacto son las historias de la porción, cada una con la ficha de `Plantilla-Historia-De-Usuario.md`. Se comprueba con el punto 1 de la definición de terminado del Plan: «criterios de aceptación demostrados ante un compañero».

**Qué hay que saber antes.**
- [U-N7.2](#u-n7-2) (guía 3, «Del problema al Product Goal»): el problema, la visión y el Product Goal de la etapa.
- [U-N9.1](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) y [U-N9.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) (complemento de Mapas): sólo para la parte de la entrevista que releva la geometría ([T-N7.3.2](#t-n7-3-2)). La ruta del novato los lee antes de este capítulo.
- La definición de terminado aparece como vecina del criterio de aceptación. El capítulo 0 de esta guía la da en una línea; la enseña [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) (guía 2).

Las historias del caso, HC-1 a HC-9, están dadas en el [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias): la guía 1 y la guía 2 ya las usaron como dato. Este capítulo enseña a producirlas, y las del caso son el modelo terminado contra el que el lector compara las suyas.

**Temas.** [T-N7.3.1 Épica](#t-n7-3-1) · [T-N7.3.2 Descubrir funcionalidades](#t-n7-3-2) · [T-N7.3.3 Historia de usuario](#t-n7-3-3) · [T-N7.3.4 Criterio de aceptación](#t-n7-3-4)

<a id="t-n7-3-1"></a>
### T-N7.3.1 Épica

Marca PPS: esencial (tarea 2) · Escenarios: E7 · Ejemplos: EJ-N7.6 (AC, paso 4, «Épicas»)

#### 1. Resumen ejecutivo

**Qué se aprende.** A dividir el objetivo de la etapa en pocas capacidades grandes del producto, y a reconocer lo que no es una de ellas: una regla que vale para todas, un entregable de operación o un estudio.

**Qué se necesita.** El Product Goal de [T-N7.2.3](#t-n7-2-3) y la tabla de los siete objetivos de producto del Plan, que trae EJ-N7.6 en su paso 3.

El Product Goal del caso, el módulo de red vial e inventario de la etapa base, completo, es demasiado grande para escribirlo como una sola historia y demasiado vago para repartirlo entre tres practicantes. El paso intermedio es nombrar las capacidades grandes que el producto tiene que tener: registrar la red y su inventario, corregir la geometría desde QGIS (el programa de mapas de escritorio que usa el organismo), mostrar un mapa de consulta. Cada una es una épica, y de cada épica van a salir varias historias. La sección enseña a armar esa lista desde los objetivos del Plan y a dejar afuera lo que, aunque el Plan lo pida, no es una capacidad que alguien use.

#### 2. Definición

Dos términos de apoyo. Una **capacidad** es algo que el producto le permite hacer a alguien como unidad de valor completa: registrar un tramo es una; guardar la fecha de cada escritura, no. El **período** (Sprint) es el de [Cómo leer esta guía, 0.5](#g3-como-leer-5).

**¿Qué grandes capacidades necesita el producto?**

**Respuesta: las épicas: las capacidades del producto tan grandes que no se terminan en un período, y que se parten en varias historias de usuario.**

Resuelve el salto entre un objetivo que abarca la etapa entera y las historias, que caben en un período. El glosario de Agile Alliance, la asociación que mantiene un glosario público de prácticas ágiles (en adelante, `AA`), la define así: «An epic is a large user story that cannot be delivered as defined within a single iteration or is large enough that it can be split into smaller user stories» (una épica es una historia grande que no se puede entregar tal como está en una sola iteración, es decir, en un período, o que es lo bastante grande para partirse en historias más chicas), y agrega: «There is no standard form to represent epics» (no hay una forma estándar de escribirlas). La *Guía de Estudio — Cómo arrancar un proyecto con Scrum*, de Lab-Documentos (en adelante, `EG`), dice lo mismo con el vocabulario del producto: «una capacidad funcional completa del sistema que es demasiado grande para completarse en un solo sprint» (`EG`, «Paso 2 — Identificar las Épicas»). **Qué no es:** una historia, que sí cabe en un período y la usa una persona concreta ([T-N7.3.3](#t-n7-3-3)). Tampoco es el Product Goal: el objetivo describe el estado del producto al final de la etapa; las épicas son las capacidades que lo componen.

La épica no es una pieza de Scrum. *The Scrum Guide*, de Ken Schwaber y Jeff Sutherland, en su versión de noviembre de 2020 (en adelante, la Scrum Guide), es la fuente que define Scrum. En su texto completo, bajado de su página el 2026-12-09, las palabras «epic» y «user story» no aparecen ni una vez (se buscaron sin distinguir mayúsculas, sobre la página entera). La guía se declara «purposefully incomplete» (incompleta a propósito) y dice: «Various processes, techniques and methods can be employed within the framework». La épica es una de esas técnicas: una práctica que se suma a Scrum.

**¿Cómo se llama una necesidad que vale para todas las capacidades del producto, pero que nadie usa por sí sola?**

**Respuesta: un requisito transversal: no se vuelve épica; se escribe como una historia propia o como una condición que cumplen todas.**

Resuelve qué hacer con lo que el Plan pide y no es una capacidad. El Plan de Trabajo describe la etapa base con siete objetivos de producto. Cuatro son capacidades: el 1 (red vial e inventario), el 3 (alta y corrección desde QGIS), el 4 (mapa web de consulta) y el 6 (acceso de sólo lectura desde QGIS). Los otros tres no lo son. El 2, «Fecha y autor automáticos de toda escritura, desde la aplicación o QGIS, sin suplantación», vale para cualquier alta o modificación: en el caso se escribe como la historia HC-8 y, además, como el punto 5 de la definición de terminado, «fecha y autor en toda escritura». El 5, «Contenedores, respaldo y restauración probados, documentación técnica, informe de traspaso con propuesta para la Etapa 1», es un entregable de operación, y su parte de contenedores entra en HC-9. El 7 es un estudio de factibilidad: un informe, no algo que el sistema hace. Llamar «requisito transversal», «entregable de operación» y «estudio» a estos tres es criterio de esta guía. **Qué no es:** una épica sin historias, ni una épica que se reparte entre todas. Si el autor y la fecha fueran una épica, habría que terminarla antes o después de las demás, y en realidad tiene que estar en cada una.

El artefacto de esta sección es la lista de épicas, cada una con su objetivo de producto y la parte que entra en el compromiso. La pregunta siguiente la usa: ¿qué necesita, dentro de cada épica, cada rol del sistema? ([T-N7.3.2](#t-n7-3-2)).

```mermaid
flowchart LR
  PG["Product Goal de la etapa"] --> EP1["ÉP-1 · Red vial e inventario"]
  PG --> EP2["ÉP-2 · Alta y corrección de tramos desde QGIS (Bloques)"]
  PG --> EP3["ÉP-3 · Mapa web de consulta (Bloques)"]
  PG --> EP4["ÉP-4 · Consulta de toda la información desde QGIS (Bloques)"]
  EP1 --> A["HC-1 a HC-4 (E1)"]
  EP1 --> B["HC-5 y HC-6 (E2)"]
  TR["Sin épica: valen para toda escritura"] --> C["HC-7 y HC-8"]
  OP["Sin épica: operación"] --> D["HC-9"]
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Partir el Product Goal en épicas antes de escribir historias | C3: ÉP-1 entra en parte en el compromiso; ÉP-2 a ÉP-4 son de los Bloques |
| E1 | Sus historias (HC-1 a HC-4, zonas, rutas y tramo) cuelgan de ÉP-1, red vial e inventario | — |
| E2 | Sus historias (HC-5 y HC-6, el bacheo) cuelgan también de ÉP-1 | — |
| E4 | HC-9 no cuelga de ninguna épica: es un entregable de operación | — |
| E3 | No aplica: la corrección desde QGIS es ÉP-2, fuera del compromiso; esta guía no usa E3 | — |
| E5, E6 | No aplica: son la extensión opcional (`X`), fuera del compromiso | — |

En C1 no hay épicas del mismo modo. La línea C, el desarrollo guiado por especificaciones (SDD), parte de una funcionalidad que alguien ya trae, no de un objetivo que se descompone. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.6 (AC), paso 4.** El descenso vial de la línea B, del problema al compromiso validado. Su paso 4 demuestra cómo salen las épicas de los objetivos de producto del Plan. Estado: construido, con `SALIDA.md`; es un documento, sin código ni ejecución. Precondiciones: haber leído los pasos 1 a 3 del mismo documento (problema, visión y Product Goal). Resultado esperado: cuatro épicas, una por objetivo funcional, y los tres objetivos que no son capacidad con su destino. Los nombres cortos son redacción del ejemplo. La tabla, como está en el documento:

| Épica | Objetivo de producto | ¿En el compromiso? |
| --- | --- | --- |
| ÉP-1 · Red vial e inventario | 1 | En parte: zonas y rutas, el tramo con su superficie (E1) y el bacheo (E2) |
| ÉP-2 · Alta y corrección de tramos desde QGIS | 3 | No: Bloques |
| ÉP-3 · Mapa web de consulta | 4 | No: Bloques |
| ÉP-4 · Consulta de toda la información desde QGIS | 6 | No: Bloques |

ÉP-1 no se termina en un período: pide zonas y rutas, el tramo, el bacheo y, después, los otros cinco tipos de elemento que prioriza el organismo. Cuatro épicas para una etapa base está dentro de lo que `EG` llama «Cantidad típica al inicio: entre 4 y 8 épicas para un MVP», es decir, para el producto mínimo viable (MVP), la primera versión que ya resuelve el problema; es una regla práctica de esa guía, no un límite. Dónde: en este repositorio, `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md`, «Paso 4 · Épicas».

**Cómo se usa.** Antes de mirar la tabla, tomá los siete objetivos del paso 3 de EJ-N7.6 y marcá, para cada uno, si es una capacidad que alguien usa. Después compará tu lista con la del paso 4. Para terminar, abrí la tabla «Las épicas y sus historias» de EJ-N7.7 ([T-N7.3.3](#t-n7-3-3)) y comprobá que dice lo mismo: HC-1 a HC-6 bajo red vial e inventario, y HC-7, HC-8 y HC-9 sin épica.

#### 5. Preguntas guía

- Te dan un objetivo de producto nuevo, «Exportar el inventario a una planilla para la oficina de planeamiento». ¿Es una épica, una historia o un requisito transversal? (ILUSTRATIVO: el objetivo es inventado.)
  *Pista:* las definiciones de capacidad y de período, al comienzo de la parte 2, y el «qué no es» de sus dos bloques.
- ¿Por qué el objetivo 2 del Plan aparece dos veces en el caso, como historia y como punto del terminado?
  *Pista:* el segundo bloque de la parte 2, y el punto 5 de la definición de terminado que cita.
- ÉP-1 está «en parte» en el compromiso. ¿Qué parte queda para después, y en qué historias la vas a escribir?
  *Pista:* la columna «¿En el compromiso?» de la tabla de la parte 4, y el párrafo que la sigue.
- ¿Cuándo no aplica? Cuando la necesidad cabe entera en un período: si una historia ya alcanza, no hace falta una épica que la contenga. Tampoco aplica a lo que vale para todas las historias.
  *Pista:* el «qué no es» de los dos bloques de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Épica: Base de datos» | «ÉP-1 · Red vial e inventario»: una capacidad que alguien usa, con su objetivo del Plan |
| «Épica: Auditoría», con una historia por pantalla para guardar el autor | La fecha y el autor como historia propia (HC-8) y como punto del terminado |
| Diez épicas para cuatro objetivos funcionales | Una épica por objetivo funcional, y los objetivos que no son capacidad con su destino dicho |

**Antipatrones.**
- **La épica por capa.** «Base de datos», «API» y «Pantallas» son partes de la arquitectura, no capacidades: ningún usuario usa una capa.
- **Todo objetivo es una épica.** Copiar la lista de objetivos del Plan sin preguntar cuál es una capacidad.
- **La épica eterna.** Una épica sin historias escritas ni parte comprometida no ordena nada.

**Puntos clave.**
- Una épica es una capacidad grande que no cabe en un período y se parte en historias.
- No es una pieza de Scrum: es una práctica que se le suma.
- Lo que vale para todas las capacidades no es una épica: va como historia propia o como condición de todas.

#### 7. Anexo

El artefacto es la lista de épicas. No tiene archivo propio en la guía: se comenta aquí.

| Columna | Pregunta que la completa |
| --- | --- |
| Épica | ¿Qué capacidad del producto nombra, sin nombrar una tecnología ni una capa? |
| Objetivo de producto | ¿De qué objetivo del Plan sale? |
| ¿En el compromiso? | ¿Qué parte entra en las 60 h del compromiso, y qué parte queda para los Bloques? |
| Historias | ¿Qué historias cuelgan de ella? (se completa en [T-N7.3.3](#t-n7-3-3)) |

**Lista de verificación.**
- [ ] Cada épica nombra una capacidad que alguien usa.
- [ ] Cada objetivo de producto del Plan tiene destino: una épica, una historia, un punto del terminado o un estudio.
- [ ] Ninguna épica es una capa de la arquitectura.

**Fuentes.**
- `AA`: Agile Alliance, *Agile Glossary*, «Epic»: <https://agilealliance.org/glossary/epic/>, consultada el 2026-12-09.
- La Scrum Guide: Ken Schwaber y Jeff Sutherland, *The 2020 Scrum Guide*, versión de noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09.
- `EG`: *Guía de Estudio — Cómo arrancar un proyecto con Scrum*, «Paso 2 — Identificar las Épicas», `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, en el repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `82b2fe1`, consultado el 2026-12-09.
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/` (pasos 3 y 4); `01-Marco-De-Referencia/Marco-De-Referencia.md`, §2, §3 y §9.

<a id="t-n7-3-2"></a>
### T-N7.3.2 Descubrir funcionalidades

Marca PPS: esencial (tarea 2) · Escenarios: E7 · Ejemplos: EJ-N7.5 (AC); EJ-N7.6 (AC, pasos 5 y 6; ver [T-N7.3.1](#t-n7-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A averiguar con los usuarios qué necesita cada rol, con una entrevista preparada, y a tratar los pedidos sueltos de una idea inicial como preguntas para esa entrevista y no como historias ya escritas.

**Qué se necesita.** Las épicas de [T-N7.3.1](#t-n7-3-1) y un compañero que haga de usuario.

Las épicas dicen qué capacidades grandes tiene el producto; no dicen qué quiere hacer, dentro de cada una, la persona que carga tramos o la que sólo consulta. Eso no se deduce en un escritorio: se pregunta. Una idea inicial suele traer frases como «Quiero ver los tramos de una ruta», y es tentador copiarlas como historias. Pero a esas frases les falta casi todo: qué datos, con qué límites, qué pasa cuando algo sale mal. Esta sección enseña a llevarlas a una entrevista y a salir de ella con funcionalidades descubiertas por rol, que son la materia prima de las historias.

#### 2. Definición

Cuatro términos de apoyo. Una **entrevista** es una conversación preparada con una persona que va a usar el sistema. El **guion** es la lista de preguntas que se lleva a la entrevista. Un **perfil** es un tipo de usuario del sistema: en el caso, quien carga datos, quien sólo consulta y el técnico que usa QGIS. Una **funcionalidad** es algo que el sistema hace para alguien, dicho todavía sin la forma de una historia.

**¿Cómo sabemos qué necesita cada rol del sistema?**

**Respuesta: descubriéndolo con quienes lo van a usar: una entrevista por perfil, con un guion, que deja las funcionalidades descubiertas de cada rol.**

Resuelve que el equipo construya lo que el organismo necesita y no lo que imagina. Es lo que pide la tarea 1 del Plan de Trabajo: «Entrevistar a usuarios clave, al menos uno por perfil (carga de datos, técnico que usa QGIS, consulta), con un guion revisado por el tutor de la facultad, y registrar los casos de uso actuales». La misma tarea pide relevar «el trabajo actual con la geometría», y su entregable es «Minuta, guion y entrevistas, proceso actual con geometría y consulta rápida, glosario». Las palabras de esa parte de la entrevista (geometría, progresiva, sistema de referencia de coordenadas, KMZ) son del complemento de Mapas: qué es un servicio de mapas y qué es un sistema de información geográfica, en [U-N9.1](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1); la geometría, la progresiva y los formatos, en [U-N9.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2). **Qué no es:** copiar los pedidos de la idea inicial (el bloque siguiente). Tampoco es escribir la historia: el descubrimiento deja la materia prima, y la historia la ordena ([T-N7.3.3](#t-n7-3-3)).

Para practicar sin un organismo real, esta guía propone una entrevista simulada: un compañero actúa uno de los perfiles del caso, con los datos de la idea inicial (EJ-N7.5), y el otro lo entrevista con un guion. Después contrastan lo que descubrieron con las historias del caso. Es criterio de esta guía: la simulación entrena el guion y la escucha, y no reemplaza las entrevistas con usuarios reales que pide el Plan.

**¿Qué es un enunciado suelto del tipo «Quiero ver los tramos dibujados en un mapa», tal como aparece en una primera charla con el organismo?**

**Respuesta: un pedido: un insumo del descubrimiento, todavía sin rol preciso, sin límites y sin criterio.**

Resuelve qué hacer con lo que el organismo dice antes de la entrevista. El pedido se escucha y se anota, pero se lleva a la entrevista como pregunta: ¿quién lo necesita?, ¿qué datos?, ¿qué pasa si un dato falta? **Qué no es:** una historia, porque no dice cómo se comprueba. Tampoco es un requisito aceptado: un pedido puede quedar para un bloque posterior o no ser una funcionalidad. En EJ-N7.5, «Quiero ver los tramos dibujados en un mapa» queda para el Bloque 1, y «Quiero que el sistema sea rápido» no es una historia sino una métrica de calidad.

El artefacto de esta sección es la lista de funcionalidades descubiertas, por rol, con lo que se acordó en la entrevista. La pregunta siguiente la usa: ¿qué puede hacer, concretamente, cada uno de esos usuarios? ([T-N7.3.3](#t-n7-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La entrevista por perfil, antes de escribir historias | C3: el Plan pide historias completas para el compromiso y listadas para los Bloques; la entrevista pregunta por los dos |
| E1 | Lo que se descubre con quien carga y quien consulta sobre zonas, rutas y tramos termina en HC-1 a HC-4 | C4: la superficie del tramo aparece en la entrevista como pregunta (¿qué tipos existen?) |
| E2 | Lo que se descubre con quien carga sobre el bacheo termina en HC-5 y HC-6 | — |
| E4 | Lo que pide quien evalúa, ver el sistema en otra computadora, termina en HC-9 | — |
| E3 | No aplica: la entrevista con el técnico de QGIS releva la geometría, pero su escenario es de los Bloques y esta guía no lo usa | — |
| E5, E6 | No aplica: extensión opcional (`X`), fuera del compromiso | — |

En C1 hay diferencia. El ciclo de SDD (Spec Kit) arranca de una funcionalidad que alguien ya trae y no releva requerimientos. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.5 (AC).** La idea inicial del caso y su descubrimiento. Demuestra que un «Quiero…» no es todavía una historia: le faltan el rol preciso, los límites y los criterios. Estado: construido, con `SALIDA.md`; es un documento, sin código ni ejecución. Los datos son ILUSTRATIVO: la idea la redacta el ejemplo desde el caso de estudio y no es un documento del organismo. Precondiciones: haber leído el problema del caso ([Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)). Resultado esperado: para cada pedido, saber si llegó a una historia, si quedó para un bloque o si no es una historia, y qué tuvo que agregar el equipo.

El documento trae doce pedidos en su sección 4, agrupados por quién los hace, cinco preguntas para la primera entrevista en la sección 5 y, en la sección 6, adónde llegó cada pedido. Tres filas de esa tabla, textuales:

| Pedido | Adónde llegó | Qué le faltaba al pedido |
| --- | --- | --- |
| Cargar los tramos de cada ruta | HC-2 · Dar de alta un tramo con su superficie | La superficie, las progresivas, el formato del código y los rechazos |
| Que quien consulta no cambie nada | HC-7 · Quien consulta ve todo y no modifica | Que la negativa vale también llamando a la API, no sólo en el panel |
| Ver los tramos en un mapa | Ninguna historia en esta versión | La geometría y el mapa son del Bloque 1 |

**Cómo se usa** (el orden de su `README.md`, con la variante de [T-N7.2.1](#t-n7-2-1): la sección 1 se lee al final):
1. Leé las secciones 2 y 3 de `Idea-Inicial.md` y escribí el problema en una oración que no nombre pantallas ni tecnología; después comparala con la sección 1.
2. Leé la sección 4 y anotá, para cada pedido, qué le preguntarías al usuario en la entrevista.
3. Compará tus preguntas con las de la sección 5.
4. Recién entonces leé la sección 6 y compará cada pedido con la historia a la que llegó.

Para contar los pedidos, desde la carpeta del ejemplo, la orden de su `SALIDA.md`:

```bash
grep -c '^- Quiero' Idea-Inicial.md
```

Salida registrada: `12`. La tabla de la sección 6 tiene una fila por pedido: doce. Dónde: en este repositorio, `Ejemplos/03-Tradicional/EJ-N7.5-Idea-Y-Descubrimiento/`, con `Idea-Inicial.md` y `SALIDA.md`.

**EJ-N7.6 (AC), pasos 5 y 6** (ver [T-N7.3.1](#t-n7-3-1)). De él se usa una frase: los pedidos de la idea se llevan a la entrevista del relevamiento, y de ahí salen las historias. Su qué no es dice lo mismo que esta sección: el paso 5 no es copiar los «Quiero…» de la idea.

#### 5. Preguntas guía

- Vas a entrevistar a la persona de carga. ¿Qué tres preguntas de tu guion salen directamente de los pedidos de EJ-N7.5?
  *Pista:* las secciones 4 y 5 de `Idea-Inicial.md`, y la columna «Qué le faltaba al pedido» de la sección 6.
- Un compañero trae la lista de historias copiada de los «Quiero…» de la idea. ¿Qué le falta, y cómo lo mostrás?
  *Pista:* el «qué no es» del segundo bloque de la parte 2 y las tres filas citadas en la parte 4.
- ¿Por qué el Plan pide al menos una entrevista por perfil, y no una sola con el organismo?
  *Pista:* la cita de la tarea 1 en el primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando la necesidad ya está acordada y escrita con sus límites, como las historias del caso dadas: no se vuelve a entrevistar para lo que ya se sabe. Sí aplica cada vez que entra un pedido nuevo.
  *Pista:* el párrafo final de la sección 6 de `Idea-Inicial.md`, sobre las preguntas que ya responde el caso.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Historia 1: Quiero cargar los tramos» | «Pedido: cargar los tramos. Preguntar: qué datos, qué formato de código, qué se rechaza» |
| Una sola entrevista con el jefe del área | Una por perfil: carga, consulta y técnico de QGIS |
| Guion improvisado en la reunión | Guion escrito antes, con las preguntas de la idea y revisado por el tutor |

**Antipatrones.**
- **La idea como requisito.** Tomar los pedidos de la idea inicial como historias listas.
- **La entrevista sin guion.** Volver con anécdotas y sin las respuestas que hacían falta.
- **El pedido que nadie descarta.** Llevar al backlog lo que es una métrica («que sea rápido») o lo que es de otro bloque.

**Puntos clave.**
- Lo que necesita cada rol se pregunta: una entrevista por perfil, con guion.
- Un pedido suelto es una pregunta para la entrevista, no una historia.
- Del descubrimiento sale la lista de funcionalidades por rol, que alimenta las historias.

#### 7. Anexo

Dos artefactos sin archivo propio, que se comentan aquí: el guion de la entrevista y el registro de lo descubierto.

**El guion,** una hoja por perfil:

| Campo | Pregunta que lo completa |
| --- | --- |
| Perfil | ¿Qué tipo de usuario es: carga, consulta o técnico de QGIS? |
| Lo que hace hoy | ¿Cómo hace hoy este trabajo, con qué planillas o sistemas? |
| Los datos | ¿Qué datos usa y cuáles consulta todo el tiempo? |
| Lo que cuesta | ¿Qué le cuesta o le sale mal hoy? |
| Los pedidos de la idea | ¿Qué pedido de la idea es suyo, y qué le falta (quién, qué datos, qué límites)? |
| Lo que no puede faltar | ¿Qué tendría que rechazar el sistema? |
| La geometría (técnico de QGIS) | ¿Quién dibuja, con qué fuente y con qué precisión? (vocabulario: [U-N9.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2)) |

**El registro de lo descubierto:**

| Columna | Pregunta que la completa |
| --- | --- |
| Rol | ¿Quién lo necesita? |
| Funcionalidad | ¿Qué tiene que poder hacer, en una frase? |
| De qué pedido sale | ¿Qué pedido de la idea lo originó, si alguno? |
| Límite acordado | ¿Qué se acordó en la entrevista que no estaba en el pedido? |
| Pendiente | ¿Qué pregunta quedó sin respuesta, y para quién? |

**Lista de verificación.**
- [ ] Hay al menos una entrevista por perfil.
- [ ] Cada pedido de la idea tiene destino: una funcionalidad, un bloque posterior o «no es una funcionalidad», con el motivo.
- [ ] Cada funcionalidad nombra un rol, no un componente.

**Fuentes.**
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.5-Idea-Y-Descubrimiento/` (secciones 4 a 6 de `Idea-Inicial.md`); `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/` (pasos 5 y 6); `01-Marco-De-Referencia/Marco-De-Referencia.md`, §1 y §4.

<a id="t-n7-3-3"></a>
### T-N7.3.3 Historia de usuario

Marca PPS: esencial (tarea 2) · Escenarios: E7, E1, E2 · Ejemplos: EJ-N7.3 (E), EJ-N7.7 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir una necesidad como historia de usuario, «Como [rol], quiero [acción], para [beneficio]», y a corregir una mal escrita: la que pone un componente como rol o una tecnología como acción.

**Qué se necesita.** La lista de funcionalidades descubiertas de [T-N7.3.2](#t-n7-3-2), la plantilla de historia de usuario de esta guía (anexo) y una terminal con `bash`, `awk`, `sed`, `grep` y `diff` para la verificación de EJ-N7.7. La orden se corrió en Linux con GNU bash 5.2.37, GNU Awk 5.2.1, GNU sed 4.9, GNU grep 3.11 y GNU diffutils 3.10. En Windows se usa Git Bash, como en el complemento de Entorno ([U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)), o WSL; en Windows queda SIN VERIFICAR.

Una funcionalidad descubierta dice qué necesita alguien; la historia la escribe de modo que cualquiera del equipo la entienda igual: quién la usa, qué quiere hacer y para qué. La forma es corta a propósito: obliga a nombrar a una persona y no a una pieza del sistema, y a decir el beneficio, que es lo que permite discutir si vale la pena. Esta sección muestra historias mal escritas de otro proyecto y su corrección, y después las nueve historias del caso, que son el modelo contra el que el lector compara las suyas. Los criterios que completan cada historia se ven en [T-N7.3.4](#t-n7-3-4).

#### 2. Definición

Dos términos de apoyo. Un **requisito** es una condición que el sistema tiene que cumplir. El **beneficio** es lo que gana quien usa el sistema cuando la historia está hecha: la parte «para…».

**¿Qué puede hacer un usuario concreto?**

**Respuesta: lo que dice una historia de usuario: un requisito escrito desde quien usa el sistema, con la forma «Como [rol], quiero [acción], para [beneficio]» y sus criterios de aceptación.**

Resuelve que el requisito se lea desde la persona y no desde el sistema. El glosario del Plan de Trabajo la define como «Requisito expresado desde la perspectiva de quien usa el sistema, con sus criterios de aceptación». La forma de la frase está en `EG`, «Paso 3 — Construir el Product Backlog»: «Como [rol/actor], quiero [acción concreta], para [beneficio o razón]». En `AA`, el equipo, junto con el cliente o el dueño del producto, «divides up the work to be done into functional increments called “user stories”» (divide el trabajo en incrementos funcionales llamados historias de usuario), y una historia «is not a document; the term encompasses all of the knowledge required to transform version V of the product into version V’ which is more valuable» (no es un documento: abarca todo lo que hace falta saber para pasar de una versión del producto a otra más valiosa). Como la épica, no está en la Scrum Guide: la búsqueda de «user story» sobre su texto completo da cero apariciones ([T-N7.3.1](#t-n7-3-1)).

**Qué no es:** una tarea técnica. La tarea es el trabajo de implementación que pide una historia, capa por capa, y se enseña en [T-N7.4.2](#t-n7-4-2); una historia pide varias. Tampoco es una tecnología: `AA` dice que una historia «does not in general correspond to a technical or user interface component» (en general no corresponde a un componente técnico ni de interfaz). Y no es un caso de uso: `AA` lo dice con esas palabras, «a user story is not a Use Case», y el glosario del Plan lo define aparte, como «Interacción completa entre usuario y sistema para lograr un objetivo». La diferencia está en esas dos definiciones: el caso de uso narra la interacción entera, paso por paso y con sus alternativas; la historia dice la necesidad en una línea, desde quien la tiene, y deja la comprobación a sus criterios (criterio de esta guía). `AA` agrega que las dos ideas «are not equivalent and do not admit a one-to-one mapping» (no son equivalentes y no se traducen una a una). Por eso los casos de uso actuales que registra la entrevista ([T-N7.3.2](#t-n7-3-2)) son insumo, no historias.

**¿Quién tiene que estar del otro lado de la palabra «Como…» para que la frase cuente una necesidad?**

**Respuesta: un rol: una persona, o un grupo de personas, que usa el sistema o que necesita lo que la historia pide; nunca un componente.**

Resuelve el defecto más común de una historia escrita por desarrolladores. El caso de estudio de Lab-Documentos sobre impresión de tickets (en adelante, `CE1`) lo explica así: «El actor debe ser **quien usa la aplicación**: un cajero, un operador, un vendedor, un empleado. La pregunta correcta es: *¿quién está parado frente a la pantalla queriendo imprimir un ticket?*» (`CE1`, §3, «Problema 1»). **Qué no es:** un componente técnico, como «cliente MAUI», «API» o «sistema». Con un componente en el rol, la acción suele volverse técnica y el beneficio desaparece.

En el caso hay un borde. HC-7 y HC-8 empiezan con «Como organismo»: quien escribe no usa el sistema, sino quien pide la regla. Esta guía lo acepta cuando la necesidad es una regla que ningún usuario pide para sí, como los permisos o el autor de cada escritura (criterio de esta guía). Es una decisión que se discute, no una forma más: la parte 5 la pregunta.

El artefacto de esta sección es la historia con su ficha. La pregunta siguiente la usa: ¿cómo sabe un compañero que está cumplida? ([T-N7.3.4](#t-n7-3-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Escribir las historias del compromiso completas y las de los Bloques listadas | C3: completas en el compromiso; en los Bloques, título y criterio principal |
| E1 | HC-1 a HC-4: las consultas de zonas, rutas y tramos, y el alta y la modificación del tramo | C4: HC-2 lleva la superficie, el contexto que cambia el cálculo |
| E2 | HC-5 y HC-6: el alta y la modificación del bacheo sobre un tramo que ya existe | — |
| E4 | HC-9: el tutor quiere ver el sistema levantado en otra computadora | — |
| E3 | No aplica: sus historias son de los Bloques 1 y 2, que el caso no da en esta versión | — |
| E5, E6 | No aplica: extensión opcional (`X`) | — |

En C1 hay diferencia. En la línea B, la historia es el artefacto que fija el comportamiento; en la línea C, ese papel lo cumple la especificación de la funcionalidad, que trae sus propias historias y escenarios. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1); aquí no se explica.

#### 4. Ejemplos concretos

**EJ-N7.3 (E).** Historias malas y su corrección, en otro proyecto (una aplicación que imprime tickets). Demuestra los dos defectos de esta sección: el componente como rol y la tecnología como acción. Precondiciones: ninguna. Resultado esperado: el lector reconoce los defectos de las tres historias originales antes de leer su análisis. La historia original y su corrección, textuales:

| | Historia |
| --- | --- |
| Original (§2) | «Como cliente MAUI, quiero usar el queryparam Print=UrlEndpoint para conseguir por restapi consultando al urlendpoint el json con el documento para invocar a la impresora» |
| Corregida (§4) | «Como operador, quiero que al navegar con el parámetro de impresión el sistema obtenga el documento a imprimir, para no tener que cargar datos manualmente» |

`CE1` resume el segundo defecto con un par: «❌ "quiero usar el queryparam Print=UrlEndpoint para conseguir por restapi..."» frente a «✅ "quiero seleccionar un documento para imprimirlo como ticket"», y aclara: «Los detalles técnicos (query params, REST API, JSON) van en los **criterios de aceptación** o en notas técnicas de la US, no en el enunciado» (`CE1`, §3, «Problema 2»). MAUI es el marco de .NET para aplicaciones de teléfono y escritorio ([Marco de referencia, §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Dónde: repositorio público Lab-Documentos, `Guides/Metodologia-Agiles/Scrum-Guide/Caso-De-Estudio-1-Guide.md`, §2 a §4, en la revisión `82b2fe1`.

**EJ-N7.7 (AC).** Las historias del tramo y del bacheo: HC-1 a HC-9, copiadas palabra por palabra del caso, cada una con su ficha. Demuestra cómo queda escrito el compromiso de un proyecto chico: nueve historias y 31 criterios. Estado: construido, con `SALIDA.md`; es un documento, sin código ni ejecución. Los datos (zonas, rutas, códigos, progresivas, áreas) son ILUSTRATIVO: son el conjunto de ejemplo del caso. Precondiciones: [U-N7.2](#u-n7-2) leído y `Caso-De-Estudio.md` a mano. Resultado esperado: el `diff` contra el caso vacío, una historia sin «para…» (HC-8) y palabras técnicas en las líneas de HC-7 y HC-9.

Lo que el lector escribe a mano es una historia con su ficha. Una entera, HC-2, como está en el ejemplo:

```markdown
**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.
- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

| Campo de la plantilla | HC-2 |
| --- | --- |
| Id y título | HC-2 · Dar de alta un tramo con su superficie |
| Épica | Red vial e inventario (objetivo de producto 1 del Plan de Trabajo) |
| Escenario, contexto y etapa | E1, C4; etapa I2 |
| Rol | persona de carga |
| Acción («quiero…») | registrar un tramo con su código, su superficie y sus progresivas |
| Beneficio («para…») | que quede en la red y se pueda consultar |
| Criterios «dado, cuando, entonces» | HC-2.1, HC-2.2, HC-2.3, HC-2.4, HC-2.5, HC-2.6, en el orden del texto de arriba (6 criterios) |
| Tareas por capa | se completa en el capítulo 4 |
| Lugar en el backlog | se completa en el capítulo 5 |
| Refinamiento | se completa en el capítulo 5 |
| Casos que demuestran cada criterio | se completa en el capítulo 8 |
| Estado frente al terminado | se completa en el capítulo 8 |
```

**La verificación.** El ejemplo se revisa con un guion de `bash` que no está en el repositorio como archivo: va dentro de su `SALIDA.md`, sección «La orden». Se copia a un archivo `verificar.sh` fuera del repositorio; el guion entero está en `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/SALIDA.md`, «La orden». Revisa, en este orden: 1, la estructura (secciones y fichas); 2, la copia palabra por palabra del caso; 3, los criterios por historia; 4, la forma «Como…, quiero…, para…»; 5, el rol de cada historia; 6 y 7, la tecnología en la línea de la historia y en los criterios; 8, las remisiones por id.

Se corre desde la raíz del repositorio, con la ruta del caso y la del documento:

```bash
bash verificar.sh 01-Marco-De-Referencia/Caso-De-Estudio.md Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md
```

El tramo de la salida registrada que usa esta sección, pasos 4 a 6:

```text
== 4. Forma «Como…, quiero…, para…» (las que no tienen «, para»)
HC-8 · Fecha y autor sin suplantación
== 5. Rol de cada historia
HC-1: persona de consulta
HC-2: persona de carga
HC-3: persona de consulta
HC-4: persona de carga
HC-5: persona de carga
HC-6: persona de carga
HC-7: organismo
HC-8: organismo
HC-9: tutor
== 6. Tecnología en la línea de la historia (rol, acción, beneficio)
HC-7: panel,API
HC-9: contenedores
```

Ningún rol es un componente. HC-8 no tiene «para…»: lo que sigue a «quiero…» es una condición, y la ficha lo dice. Las palabras técnicas de HC-7 («ni desde el panel ni llamando a la API») y de HC-9 («sólo con contenedores») se dejan, porque nombran la necesidad: que no haya una puerta trasera, y que el sistema no dependa de una máquina. El texto del caso no se corrige en el ejemplo: el código de las guías 1 y 2 está escrito contra él.

La orden marca, pero no juzga. Busca formas y palabras: una historia vaga, con rol, «quiero» y «para», como «Como usuario, quiero gestionar tramos, para gestionar tramos.», pasa los pasos 4 y 6 sin marca, y el paso 5 muestra su rol sin decir si es un rol del caso (`SALIDA.md`, sección «Una historia vaga»). Con las historias propias del lector, además, el paso 2 no tiene contra qué comparar, porque compara con el caso. Un paso limpio no hace buena la historia: eso lo decide la revisión del compañero ([T-N7.3.4](#t-n7-3-4), parte 4).

**La falla provocada B.** Sobre una copia del documento, fuera del repositorio, la línea de HC-2 se reemplaza por «Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL.», con las órdenes de `SALIDA.md`:

```bash
cp Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md /tmp/historia-mal-escrita.md
sed -i 's/^\*\*HC-2 · Dar de alta un tramo con su superficie\*\* (E1, C4; etapa I2)\. Como persona de carga, .*/**HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL./' /tmp/historia-mal-escrita.md
bash verificar.sh 01-Marco-De-Referencia/Caso-De-Estudio.md /tmp/historia-mal-escrita.md
```

La salida registrada suma HC-2 a las historias sin «para…», muestra `HC-2: sistema` como rol y `HC-2: endpoint,PostgreSQL` en la línea de la historia, además del `diff` contra el caso. Son los tres defectos de esta sección, marcados por la orden. En una copia fuera del repositorio, el paso 8 da «0 carpeta(s)» para cada id, porque busca las carpetas de los ejemplos junto al documento: no es un defecto de la historia, y pasa igual en la falla provocada A. Dónde: en este repositorio, `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/`, con `Historias-Tramo-Bacheo.md` y `SALIDA.md` (secciones «La salida» y «Falla provocada B»). En macOS, `grep` y `sed` son los de BSD: la orden se corrió con las herramientas GNU y en macOS queda SIN VERIFICAR.

#### 5. Preguntas guía

- Escribí la historia de la persona de carga que quiere dar de alta un bacheo, sin mirar HC-5. ¿En qué se diferencia la tuya?
  *Pista:* la ficha de HC-5 en EJ-N7.7 y los campos «Rol», «Acción» y «Beneficio» del anexo.
- Te pasan «Como API, quiero una tabla de tramos». ¿Qué tiene mal, y cómo la reescribís?
  *Pista:* el segundo bloque de la parte 2 y el par de EJ-N7.3 en la parte 4.
- HC-8 no tiene «para…». ¿Qué gana el organismo con saber quién cargó qué y cuándo? Escribí tu versión, y dejá la del caso como está.
  *Pista:* la nota de HC-8 en EJ-N7.7 y el paso 4 de la salida de la verificación.
- «Como organismo» en HC-7: ¿es un rol que usa el sistema? ¿Por qué esta guía lo acepta?
  *Pista:* el párrafo sobre el borde del caso, al final de la parte 2.
- ¿Cuándo no aplica? Con el trabajo técnico que no tiene una persona detrás, como configurar el entorno o la integración continua: no se fuerza como historia. Se anota como trabajo técnico sin historia ([T-N7.4.2](#t-n7-4-2)).
  *Pista:* el «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Como sistema, quiero un endpoint POST que guarde el tramo en PostgreSQL» | «Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar» (HC-2) |
| «Como usuario, quiero gestionar tramos» | Un rol del caso (consulta o carga) y una acción que se puede mostrar: consultar, dar de alta, modificar |
| «Como persona de carga, quiero dar de alta un tramo» | La misma historia con su «para…», que permite decidir si vale la pena |

**Antipatrones.**
- **El componente como rol.** «Como API», «Como sistema», «Como cliente MAUI».
- **La tecnología en la acción.** Endpoints, tablas, parámetros: van en los criterios o en las tareas, no en la frase.
- **El usuario genérico.** «Como usuario» oculta que consulta y carga tienen permisos distintos (HC-7).
- **La historia que es una tarea.** «Crear la tabla de tramos» no es una historia: es una tarea de una ([T-N7.4.2](#t-n7-4-2)).

**Puntos clave.**
- La historia dice quién usa, qué quiere hacer y para qué, sin nombrar tecnología.
- El rol es una persona o un grupo, nunca un componente.
- La historia no es una tarea ni un caso de uso, y no está en la Scrum Guide: es una práctica que se suma.

#### 7. Anexo

La plantilla es un archivo de esta guía, `Plantilla-Historia-De-Usuario.md`: una ficha de doce campos debajo del texto de la historia. Aquí se comentan los seis campos de este tema; los criterios, en [T-N7.3.4](#t-n7-3-4), y los demás, en el capítulo que los completa.

| Campo | Pregunta que lo completa | Se completa en |
| --- | --- | --- |
| Id y título | ¿Cómo la nombro sin nombrar tecnología? | Este tema |
| Épica | ¿Qué capacidad grande la contiene, o por qué no tiene? | Este tema ([T-N7.3.1](#t-n7-3-1)) |
| Escenario, contexto y etapa | ¿En qué escenario del marco vive, con qué contexto y en qué etapa se cierra? | Este tema |
| Rol | ¿Quién la usa o la necesita: un rol, no un componente? | Este tema |
| Acción («quiero…») | ¿Qué quiere hacer, dicho sin tecnología? | Este tema |
| Beneficio («para…») | ¿Qué gana cuando está hecha? | Este tema |
| Criterios «dado, cuando, entonces» | ¿Cómo sabe un compañero que está cumplida? | [T-N7.3.4](#t-n7-3-4) |
| Tareas por capa · Lugar en el backlog · Refinamiento · Casos · Estado frente al terminado | — | Capítulos 4, 5 y 8 |

**Lista de verificación.**
- [ ] El rol es una persona o un grupo del caso, no un componente.
- [ ] La acción no nombra tecnología, salvo cuando la palabra técnica nombra la necesidad misma, como en HC-7 y HC-9 (parte 4).
- [ ] La historia tiene su «para…», o la ficha dice por qué no.
- [ ] La épica está dicha, o el motivo de que no tenga.

**Fuentes.**
- `AA`: Agile Alliance, *Agile Glossary*, «User Stories»: <https://agilealliance.org/glossary/user-stories/>, consultada el 2026-12-09.
- La Scrum Guide (ver [T-N7.3.1](#t-n7-3-1)).
- `EG`, «Paso 3 — Construir el Product Backlog (User Stories + MoSCoW)», y `CE1`: *Caso de Estudio 1 — Impresión de tickets desde aplicación MAUI híbrida*, `Guides/Metodologia-Agiles/Scrum-Guide/Caso-De-Estudio-1-Guide.md`, §2 a §4 (EJ-N7.3). Repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `82b2fe1`, consultados el 2026-12-09.
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.

<a id="t-n7-3-4"></a>
### T-N7.3.4 Criterio de aceptación

Marca PPS: esencial (tarea 2) · Escenarios: E7, E1, E2 · Ejemplos: EJ-N7.7 (AC; ver [T-N7.3.3](#t-n7-3-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir los criterios de una historia con la forma «dado, cuando, entonces», uno por regla, de modo que un compañero pueda comprobarlos sin preguntarle al autor.

**Qué se necesita.** Una historia escrita con [T-N7.3.3](#t-n7-3-3) y el conjunto de datos de ejemplo del caso ([Caso de estudio, §3.1](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-datos-ejemplo)).

Una historia dice qué quiere alguien; no dice cuándo está hecha. «Quiero registrar un tramo» puede darse por cumplida con un formulario que guarda cualquier cosa. Los criterios cierran esa puerta: cada uno parte de una situación concreta, hace una acción y dice qué se tiene que ver. Son también la entrada de la guía 2, que convierte cada criterio en un caso de prueba. Esta sección enseña a escribirlos, a cubrir con ellos lo que el sistema tiene que rechazar y a no confundirlos con la definición de terminado, que vale para todas las historias.

#### 2. Definición

**¿Cómo sabe un compañero que la historia está cumplida?**

**Respuesta: con los criterios de aceptación de la historia: condiciones verificables, escritas como «dado, cuando, entonces», que tienen que cumplirse para aceptarla.**

Resuelve que «hecha» signifique lo mismo para quien la escribió y para quien la revisa. El glosario del Plan de Trabajo lo define como «Condición verificable, redactada como «dado, cuando, entonces», que debe cumplirse para dar por aceptada una historia de usuario». La forma viene de una plantilla conocida; `AA` la describe así: «The Given-When-Then formula is a template intended to guide the writing of acceptance tests for a User Story: (Given) some context, (When) some action is carried out, (Then) a particular set of observable consequences should obtain». Es decir: *dado* un contexto, *cuando* se hace una acción, *entonces* se observa un resultado. La palabra que importa es «observable»: el «entonces» tiene que poder verse. **Qué no es:** la definición de terminado. El criterio es de una historia; el terminado es común a todas. La Scrum Guide lo define como «a formal description of the state of the Increment when it meets the quality measures required for the product» (la descripción formal del estado del incremento cuando cumple las medidas de calidad del producto), y el Plan fija seis puntos, el primero de los cuales usa los criterios: «1. Cumple sus criterios de aceptación, lo que se demuestra ante un compañero» (Plan de Trabajo, Anexo B). Lo enseña [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) (guía 2). Tampoco es el caso de prueba: el criterio pertenece a la historia y el caso, a la prueba que lo demuestra ([T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1)).

El caso tiene una excepción, y la ficha la dice. Cuando un objetivo de producto del Plan pide su propia demostración, el caso lo escribe como historia aunque coincida con un punto del terminado. El objetivo 2, «Fecha y autor automáticos de toda escritura», es HC-8 y es también el punto 5. El objetivo 5, «Contenedores, respaldo y restauración probados», es HC-9: su criterio HC-9.1 pide lo mismo que el punto 4 («el sistema levanta desde cero»), y HC-9.3, lo mismo que el punto 3 («integración contra PostGIS»). En la ficha de las dos, el campo «Épica» nombra el objetivo del que salen. Fuera de esos casos, lo que vale para todas las historias va al terminado y no se repite como criterio (criterio de esta guía).

**¿Qué parte de una historia dice lo que el sistema tiene que negarse a hacer?**

**Respuesta: los criterios de rechazo: uno por cada regla que el dato tiene que respetar, con el dato concreto que la rompe.**

Resuelve que la historia cubra las reglas y no sólo el camino feliz. En HC-2, un criterio dice qué pasa cuando todo está bien (HC-2.1) y cinco dicen qué se rechaza: el código repetido, el formato, las progresivas, el dato que falta o fuera del catálogo, y la ruta que no existe. El Plan pide que las historias, entre todas, cubran el criterio de cierre del compromiso, el que dice cuándo está cumplido: se redactan «de modo que cada cláusula del criterio de cierre quede cubierta (Anexo B)». Que cada regla tenga su rechazo es criterio de esta guía. `EG` y `CE1` dan una regla práctica distinta, «al menos 3 escenarios por US (happy path + edge cases)» (`CE1`, §3, «Problema 3»). Esta guía no fija un número: HC-1 y HC-4 tienen dos criterios, el caso feliz y un rechazo, y HC-2 tiene seis, el caso feliz y cinco rechazos (criterio de esta guía). **Qué no es:** el mensaje de error exacto. El criterio dice que el sistema rechaza y, si hace falta, qué tiene que decir («dice cuál es el formato esperado»); las palabras del mensaje las fija el código, y se capturan al correrlo.

Un término de apoyo: un **caso borde** es una situación en el límite de una regla, como una progresiva de destino igual a la de origen.

El artefacto de esta sección es la historia completa, con sus criterios numerados. La pregunta siguiente la usa: ¿qué trabajo de implementación pide, capa por capa? ([T-N7.4.1](#t-n7-4-1)). Y la guía 2 la usa para escribir un caso por criterio.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada historia del compromiso sale con sus criterios; las de los Bloques, con su criterio principal | C3: completas en el compromiso, uno principal en los Bloques |
| E1 | HC-2.1 a HC-2.6 cubren el alta del tramo: el caso feliz y cinco rechazos | C4: HC-2.5 rechaza una superficie que no está en el catálogo |
| E2 | HC-5.2 a HC-5.4 rechazan la progresiva fuera del tramo, el área no positiva y el tramo inexistente | — |
| E4 | HC-9.1 a HC-9.3: el sistema se levanta desde un clon limpio, sin pasos a mano | — |
| E3 | No aplica: sus historias son de los Bloques, que el caso no da en esta versión | — |
| E5, E6 | No aplica: extensión opcional (`X`) | — |

En C1 hay diferencia. En la línea B, el criterio «dado, cuando, entonces» vive en la historia; en la línea C, la especificación trae sus propios escenarios con la misma forma: en la plantilla de Spec Kit, la herramienta de SDD de la guía 5, los «Acceptance Scenarios» se escriben «**Given** [initial state], **When** [action], **Then** [expected outcome]» (`templates/spec-template.md`). Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.7 (AC)** (ver [T-N7.3.3](#t-n7-3-3)). De él se usan los criterios. Cada uno se numera por su lugar en la historia: HC-2.3 es el tercer «dado, cuando, entonces» de HC-2, y es el `CA-3` de la plantilla. La guía 2 usa la misma numeración: EJ-N5.9 convierte los criterios de HC-2 y HC-5 en casos de prueba ([U-N5.6](../02-Pruebas/Pruebas.md#u-n5-6)). La ficha cuenta los mismos criterios que el texto, 31 en total; lo muestra el paso 3 de la orden de [T-N7.3.3](#t-n7-3-3).

**La falla provocada A.** Una palabra cambiada en un criterio. En HC-2.4, «igual o menor» pasa a «menor»: la historia sigue pareciendo correcta, pero deja de pedir que se rechace un tramo de largo cero. Con las órdenes de `SALIDA.md`, desde la raíz del repositorio:

```bash
cp Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/Historias-Tramo-Bacheo.md /tmp/criterio-tocado.md
sed -i 's/^- Dada una progresiva de destino igual o menor que la de origen,/- Dada una progresiva de destino menor que la de origen,/' /tmp/criterio-tocado.md
bash verificar.sh 01-Marco-De-Referencia/Caso-De-Estudio.md /tmp/criterio-tocado.md
```

Lo que mostró, en el paso 2 (y no aparece la línea «diff: sin diferencias»):

```text
== 2. Copia palabra por palabra (diff vacío = igual)
8c8
< - Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
---
> - Dada una progresiva de destino menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
```

Un criterio no se cambia para que algo pase. Si el código no cumple HC-2.4, se corrige el código; si el criterio está mal, se discute con quien lo pidió y se cambia en el caso, no en la copia. Dónde: `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/SALIDA.md`, «Falla provocada A».

**Cómo se demuestra ante un compañero.** En la etapa I0 todavía no hay sistema que correr: la demostración del punto 1 del terminado llega con el código, y el capítulo 8 la planifica. Lo que se hace ahora es la revisión del criterio. El compañero lee cada criterio y dice qué dato usaría, qué acción haría y qué esperaría ver. Si no puede decirlo sin preguntar, el criterio no es verificable todavía. Es criterio de esta guía.

#### 5. Preguntas guía

- Escribí tres criterios para HC-6, «Modificar un bacheo», antes de mirar los del caso. ¿Cuál de los tuyos no podría comprobar un compañero?
  *Pista:* los criterios de HC-6 en EJ-N7.7 y la palabra «observable» del primer bloque de la parte 2.
- ¿Por qué HC-2.4 dice «igual o menor» y no sólo «menor»? ¿Qué tramo entraría con la segunda versión?
  *Pista:* la falla provocada A de la parte 4.
- Un compañero pone en los criterios de HC-2 «el código tiene pruebas unitarias». ¿Es un criterio de esa historia?
  *Pista:* el «qué no es» del primer bloque de la parte 2: el punto 2 del terminado.
- HC-1 tiene dos criterios. ¿Le falta uno, según la regla de `CE1`?
  *Pista:* el segundo bloque de la parte 2, sobre el número de criterios.
- ¿Cuándo no aplica? A lo que vale para todas las historias: eso va a la definición de terminado y no se repite como criterio en cada una. Tampoco a una historia de los Bloques, que se lista con su criterio principal y se completa al empezar el bloque.
  *Pista:* la fila E7 de la tabla de la parte 3 y el «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El alta funciona correctamente» | «Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo» (HC-2.1) |
| «Se validan los datos» | Un criterio por regla, con el dato que la rompe: `RX12` para el formato, `RN12340010` para la ruta inexistente |
| «Entonces devuelve 400 con el mensaje "Código inválido"» | «Entonces el sistema lo rechaza y dice cuál es el formato esperado»: el código y las palabras salen de la corrida |

**Antipatrones.**
- **El criterio sin dato.** «Cuando ingreso un código inválido»: ¿cuál? Sin el dato, cada uno prueba otra cosa.
- **El terminado como criterio.** Repetir en cada historia «tiene pruebas», «está documentada». HC-8 y HC-9 no caen en él: salen de un objetivo del Plan (parte 2).
- **El criterio ajustado al código.** Cambiar el texto del criterio para que pase lo que ya está hecho.
- **Sólo el camino feliz.** Una historia de alta sin un solo rechazo.

**Puntos clave.**
- El criterio es una condición verificable de una historia: dado, cuando, entonces, con un resultado observable.
- Uno por regla, con el dato concreto; el número sale de las reglas, no de una cuota.
- El terminado es común a todas las historias; el criterio, de una. El caso de prueba demuestra el criterio, en la guía 2.

#### 7. Anexo

El campo «Criterios «dado, cuando, entonces»» de `Plantilla-Historia-De-Usuario.md`, comentado:

| Parte del criterio | Pregunta que la completa |
| --- | --- |
| Número (HC-n.k) | ¿En qué lugar de la historia está? Es el `CA-k` de la plantilla |
| Dado | ¿Qué situación de partida, con qué dato del conjunto de ejemplo? |
| Cuando | ¿Qué hace la persona, en una acción? |
| Entonces | ¿Qué se ve, y cómo lo comprueba un compañero sin preguntar? |
| La ficha | ¿Cuántos criterios tiene la historia, en el orden del texto? |

Los casos que demuestran cada criterio se completan en el capítulo 8, y el estado de la historia frente a los seis puntos del terminado, también.

**Lista de verificación.**
- [ ] Cada criterio tiene dato, acción y resultado observable.
- [ ] Hay un criterio por regla que el dato tiene que respetar.
- [ ] Ningún criterio repite un punto del terminado, salvo en una historia que sale de un objetivo del Plan con su propia demostración, y la ficha lo dice (HC-8 y HC-9; parte 2).
- [ ] Ningún criterio fija un mensaje o un código de error que no salió de una corrida.
- [ ] La ficha cuenta los mismos criterios que el texto.

**Fuentes.**
- `AA`: Agile Alliance, *Agile Glossary*, «Given-When-Then»: <https://agilealliance.org/glossary/given-when-then/>, consultada el 2026-12-09.
- La Scrum Guide, sección «Commitment: Definition of Done» (ver [T-N7.3.1](#t-n7-3-1)).
- `CE1`, §3, «Problema 3» (ver [T-N7.3.3](#t-n7-3-3)).
- Spec Kit, `templates/spec-template.md`, «Acceptance Scenarios», en el repositorio público [github/spec-kit](https://github.com/github/spec-kit), versión `v1.4.9`, consultado el 2026-12-09.
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/` (`SALIDA.md`, «Falla provocada A»); `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/`; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.1 y §3.2.

<a id="u-n7-4"></a>
## U-N7.4 De la historia a la tarea técnica

Marca PPS: esencial (tarea 6 del Plan de Trabajo de la PPS)

**Qué es.** Una historia dice qué quiere hacer un usuario y cómo se sabe que lo logró, pero no dice qué hay que construir. Este capítulo enseña el paso que falta antes de escribir código: partir una historia del caso en tareas técnicas, una por capa, que una sola persona hace en el orden que pide la definición de terminado, y que juntas forman una porción vertical, una funcionalidad que atraviesa todas las capas y termina en algo que se puede mostrar. Es lo que pide la tarea 6 del Plan de Trabajo de la PPS: «Implementar cada caso de uso en todas las capas», con la operación «expuesta y probada antes de construir la pantalla». Qué va dentro de cada capa no se enseña aquí: es de la guía 1, [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2).

**Para quién.** El practicante (perfiles A, B y C del Plan, [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que tiene una historia aprobada y tiene que decir qué trabajo pide antes de abrir el editor. Sirve en dos escenarios del marco ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): E7, del problema a las tareas del equipo, y E1, el alta de un tramo con su superficie, que es la historia del ejemplo. Es también la entrada de una consulta frecuente, «¿Cómo traduzco el backlog funcional en clases C#? ¿En qué capa van?»: la primera mitad de la respuesta, qué tareas pide la historia, está aquí; la segunda, qué clases, en la guía 1, [T-N1.9.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3) y [T-N1.9.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4).

**Qué deja.** Partir una historia del caso en su lista de tareas por capa: cada tarea cuelga de la historia, dice qué criterio sirve y cuándo está hecha; la pantalla va después de la API probada, y el trabajo técnico sin historia va aparte. Se comprueba con los puntos 2 y 3 de la definición de terminado del Plan: cada tarea dice qué prueba la cierra, y el orden de la lista es el que esos dos puntos piden. La lista se revisa ante un compañero con la lista de verificación V1 a V8 de EJ-N7.9.

**Qué hay que saber antes.**
- [U-N7.3](#u-n7-3) (esta guía, «Épicas, descubrimiento e historias»): qué es una historia y un criterio «dado, cuando, entonces». Aquí la historia ya está escrita: es HC-2, del caso de estudio.
- Las capas, de la guía 1, [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)). Se puede leer en paralelo: este capítulo sólo usa sus nombres y no pide C#.
- La definición de terminado la enseña la guía 2, [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3). Quien sigue la ruta de la PPS lee este capítulo antes que la guía 2: le alcanzan los puntos 2 y 3, que aquí van citados textuales, y la línea del capítulo 0, «Cómo leer esta guía».
- Del marco de referencia: los contextos C1 a C5 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); las etapas del caso I0 a I7, de las que este capítulo nombra I2 e I4 ([§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)); y «tarea n del Plan», «período», «porción» y los Bloques 1 y 2, como los define el glosario del caso ([§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

**Ejemplo base: EJ-N7.9 (AC).** Lo usan las tres secciones, cada una con una parte de su documento.
- *Qué demuestra:* la historia HC-2 bajada a tareas por capa, con el análisis funcional y técnico en paralelo, cinco tareas por capa (dominio, aplicación, infraestructura, API y panel), tres tareas de cierre, el trabajo técnico sin historia aparte y el contraejemplo de repartir las capas entre personas.
- *Precondiciones:* el caso de estudio, `01-Marco-De-Referencia/Caso-De-Estudio.md` (HC-2 en §3.2, el diccionario del tramo en §4.3), y [U-N7.3](#u-n7-3). Los datos son los del conjunto de ejemplo del caso, ILUSTRATIVO.
- *Resultado esperado:* una lista de tareas revisada con V1 a V8: cada criterio de HC-2 servido por una tarea por lo menos, la pantalla después de la API probada y el trabajo técnico sin historia aparte.
- *Dónde:* `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/`, con `README.md`, `TAREAS-HC-2.md` (el documento) y `SALIDA.md`. Es un documento, no código: `SALIDA.md` no registra una ejecución, sino la verificación del documento contra su lista, con órdenes de texto (`grep`, `cut`, `awk`), con fecha y con quién la hizo.

**Temas.** [T-N7.4.1 Análisis funcional y técnico](#t-n7-4-1) · [T-N7.4.2 Tarea técnica](#t-n7-4-2) · [T-N7.4.3 Porción vertical](#t-n7-4-3)

<a id="t-n7-4-1"></a>
### T-N7.4.1 Análisis funcional y técnico

Marca PPS: esencial · Escenarios: E7, E1 · Ejemplos: EJ-N7.9 (AC, ver la apertura: secciones 1 y 2 de `TAREAS-HC-2.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer una historia con dos preguntas a la vez: qué tiene que pasar y qué hace falta para que pase. Y a separar el trabajo que ninguna historia pide pero todas necesitan.

**Qué se necesita.** Una historia con sus criterios (HC-2) y el diccionario de datos del caso.

Mientras alguien escribe una historia con el usuario, otra mirada ya pregunta cómo se va a construir. El mapa-simple de esta guía (EJ-N7.1) lo dice en un recuadro: «Porque el análisis funcional y técnico ocurren **en paralelo**», y pone al arquitecto pensando, mientras el analista habla con el usuario: «¿Necesitamos autenticación? ¿Necesitamos una API? ¿Hace falta una cola? ¿Hace falta cache? ¿Hay requisitos de seguridad?». Las dos miradas producen trabajo. La funcional produce historias y criterios; la técnica, respuestas que cambian las tareas de cada historia y trabajo que no es de ninguna historia. Esta sección enseña a dejar escritas las dos, para que la siguiente, [T-N7.4.2](#t-n7-4-2), parta la historia en tareas sin descubrir a mitad de camino que faltaba algo.

#### 2. Definición

Dos términos de apoyo. El **análisis funcional** mira lo que el usuario ve y pide: los criterios de la historia, los datos y sus reglas, y qué responde el sistema ante un error. El **análisis técnico** mira lo que hace falta para que eso pase: dónde se comprueba cada dato, qué hay que preguntar afuera y qué tiene que existir antes.

**¿Qué análisis corre mientras se escriben las historias?**

**Respuesta: el análisis técnico, que corre en paralelo con el funcional y pregunta qué hace falta construir para que la historia se cumpla.**

Resuelve dos problemas: escribir historias que después no se pueden construir como están, y descubrir en la pantalla una pregunta que había que responder en la base. Una respuesta técnica puede volver a la historia: si la ruta de un tramo tiene que existir, alguien tiene que decir qué pasa cuando no existe, y eso es un criterio más (HC-2.6 en el ejemplo). El mapa-simple pone las dos miradas lado a lado, unidas por la frase «ocurren en paralelo» (EJ-N7.1). **Qué no es:** una fase posterior. No se espera a tener todas las historias aprobadas para empezar a pensar cómo construirlas: ese orden, todo el análisis primero y todo el diseño después, es el de la forma de trabajo que intenta definir todo al inicio, la que contrasta [T-N7.1.3](#t-n7-1-3). Tampoco es elegir tecnologías: «usar .NET y PostgreSQL» no responde ninguna pregunta de la historia; la plataforma la fija el Plan, y la guía 1 la justifica.

**¿De dónde sale el trabajo que el sistema necesita y que ningún usuario pide?**

**Respuesta: del análisis técnico, como trabajo técnico sin historia: trabajo sin valor directo para el usuario, pero necesario para el proyecto.**

Resuelve dónde anotar lo que todas las historias necesitan y ninguna nombra: el esqueleto con sus capas, la base en contenedor. Va al backlog por su cuenta, y las historias que lo necesitan declaran que dependen de él. El mapa-simple lo dibuja como «Trabajo Técnico» que sale del «Análisis Técnico», y cierra el recuadro con «Los dos generan trabajo que termina en el Product Backlog» (EJ-N7.1). Jira, una herramienta para seguir el trabajo de un equipo, lo llama *Task*: «Trabajo que no tiene valor directo para el usuario final pero es necesario para el proyecto — infraestructura, configuración, spikes técnicos» (guía de organización de proyecto en Jira de Lab-Documentos, en adelante `OJ`, línea 70). `OJ` la rotula «Task (Tarea técnica)»; en esta guía, «tarea técnica» es otra cosa: la parte de una historia, la *Sub-task* de `OJ` ([T-N7.4.2](#t-n7-4-2)). **Qué no es:** una tarea de una historia. Si el esqueleto entra como primera tarea de HC-2, HC-2 carga con trabajo que también necesitan las demás historias, y su tamaño miente. La diferencia entre las dos clases de tarea es el centro de [T-N7.4.2](#t-n7-4-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las preguntas técnicas de HC-2: dónde se valida cada dato del tramo y cómo sabe el alta que la ruta existe | C4: la superficie es un valor del catálogo; el análisis técnico dice dónde se comprueba: en el contrato de la API, en el dominio y en la base |
| E2 | El mismo análisis para HC-5, el alta de un bacheo: el paso 4 del `README.md` de EJ-N7.9 lo propone como ejercicio | El bacheo necesita un tramo que exista: es una dependencia, no una tarea ([T-N7.7.3](#t-n7-7-3)) |
| E3, E5, E6 | No aplica: la guía 3 no usa E3 ([Marco de referencia, §8](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)), y E5 y E6 son de la extensión opcional, fuera del compromiso | — |
| E4 | Levantar el sistema desde cero aparece dos veces: como trabajo técnico sin historia (la base en contenedor, TT-2) y como tarea de cierre de cada historia ([T-N7.4.2](#t-n7-4-2)) | — |
| E7 | Es el escenario propio: del problema a las tareas, antes de escribir código | C3: en el compromiso, el Plan reparte el esqueleto por referente en su tarea 5; es trabajo técnico sin historia |

En C1 hay diferencia. En la línea B (este método), el análisis técnico queda escrito en la lista de tareas de cada historia y en los ítems de trabajo técnico sin historia; en la línea C, sus preguntas se responden dentro del ciclo de especificación. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.9 (AC, ver la apertura): la historia y el análisis.** Usa las secciones 1 y 2 de `TAREAS-HC-2.md`. Precondiciones: HC-2 y el diccionario del tramo, en el caso de estudio. Resultado esperado: los seis criterios numerados, las preguntas técnicas con su respuesta y el trabajo técnico sin historia en su propia tabla. El paso a reproducir es el 1 del `README.md` del ejemplo: «Leé HC-2 y sus seis criterios en `TAREAS-HC-2.md`, sección 1». Antes de leer la sección 2, escribí vos las preguntas técnicas que te hace HC-2 y comparalas después.

Las dos secciones, como están en `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md`, sin el texto de HC-2, que es el del [Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias) sin cambios:

~~~markdown
## 1. La historia

[…]

Sus seis criterios, numerados en el orden del caso (la numeración es de este ejemplo):

| Id | Criterio (resumido; el texto completo está en el caso) |
| --- | --- |
| HC-2.1 | La ruta `RN9999` existe y `RN99990040` no está usado: el alta, pavimentado, de 20 a 31,5 km, queda registrada y se puede consultar |
| HC-2.2 | `RN99990040` ya existe: el alta se rechaza y dice que el código ya existe |
| HC-2.3 | Un código que no respeta el formato, como `RX12`: se rechaza y dice cuál es el formato esperado |
| HC-2.4 | Una progresiva de destino igual o menor que la de origen: se rechaza |
| HC-2.5 | Un pedido al que le falta un dato, o con una superficie fuera del catálogo: se rechaza sin guardar nada |
| HC-2.6 | Un código cuya ruta no existe, como `RN12340010`: se rechaza como una regla más del alta, igual que el código repetido |

Los datos son los del conjunto de ejemplo del caso (ILUSTRATIVO).

## 2. El análisis que corre en paralelo

Mientras se escribe la historia, dos análisis la miran a la vez (T-N7.4.1). Ninguno espera al otro.

**Análisis funcional: qué tiene que pasar.** Sale de la historia y de las piezas del caso:
- los seis criterios de arriba;
- el diccionario del tramo (código de 10 caracteres, cuya ruta son los 6 primeros; superficie del catálogo; progresivas con precisión 9,3; destino mayor que origen) y su columna «Dónde se valida»;
- la regla del caso para las respuestas: una regla del alta responde 422, y la forma del pedido, 400.

**Análisis técnico: qué hace falta para que pase.** Preguntas que responde el equipo, con lo que ya fija el caso:

| Pregunta técnica | Respuesta (del caso o de la guía 1) |
| --- | --- |
| ¿Dónde se comprueba cada dato? | En la columna «Dónde se valida» del diccionario: el formato del código, en el dominio; que no se repita y que la ruta exista, en el caso de uso; la base repite las dos como segunda defensa |
| ¿Cómo sabe el caso de uso que la ruta existe sin nombrar la base? | Pregunta por un puerto de la capa de aplicación (U-N1.5, T-N1.5.1; EJ-N1.13) |
| ¿Hay algo que construir antes y que no pide ninguna historia? | Sí: el esqueleto con sus capas y sus proyectos de prueba, y la base en contenedor. Es **trabajo técnico sin historia** (abajo) |

**Trabajo técnico sin historia** (en Jira, una «Task»: trabajo sin valor directo para el usuario, pero necesario para el proyecto). No son tareas de HC-2: van al backlog por su cuenta, y HC-2 depende de ellas.

| Id | Trabajo | Por qué no es de HC-2 | Dónde lo enseña la guía |
| --- | --- | --- | --- |
| TT-1 | El esqueleto: un proyecto por capa, sus proyectos de prueba y la regla de dependencia | Lo usan todas las historias. El Plan lo reparte por referente en la tarea 5 | Guía 1, T-N1.2.1 (EJ-N1.11) |
| TT-2 | La base PostgreSQL con PostGIS en contenedor, con su preparación versionada | Igual: es de todo el sistema | Complemento de entorno, U-N6.2; la primera migración del caso, guía 1, U-N2.1 (EJ-N2.7, segunda parte) |

HC-2 también depende de que las zonas y las rutas estén cargadas como datos iniciales: es lo que lee HC-1. Cómo se declara una dependencia es de U-N7.7.
~~~

Qué muestra. Las tres preguntas técnicas tienen una respuesta que cambia una tarea: la primera reparte las reglas entre el dominio, el caso de uso y la base; la segunda pide un puerto (una interfaz que el caso de uso usa para preguntar afuera sin conocer la base, [T-N1.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)); la tercera saca dos ítems del backlog que no son de HC-2. Las respuestas 400 y 422 son códigos de respuesta HTTP (pedido mal formado y regla del alta rechazada); PostGIS es la extensión geográfica de PostgreSQL. Las dos piezas de TT-1 y TT-2 las enseñan la guía 1 ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)) y el complemento de entorno ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)).

#### 5. Preguntas guía

- Para HC-2, ¿qué respuesta técnica cambia la tarea de la base, y qué cambiaría si fuera otra?
  *Pista:* la primera fila de la tabla «Análisis técnico» y la columna «Dónde se valida» del diccionario del tramo, en la parte 4.
- HC-2 no se puede construir sin el esqueleto. ¿Por qué el esqueleto no es una tarea de HC-2?
  *Pista:* el segundo bloque de la parte 2 y la columna «Por qué no es de HC-2», en la parte 4.
- Un compañero escribió las nueve historias del caso y recién ahora pregunta cómo se sabe que una ruta existe. ¿Qué se perdió por esperar?
  *Pista:* el problema que resuelve el primer bloque de la parte 2, y el criterio HC-2.6.
- Un ítem del backlog dice «Configurar la base en contenedor». ¿Es una historia, una tarea de una historia o trabajo técnico sin historia?
  *Pista:* la regla práctica de `OJ`, en la parte 6.
- ¿Cuándo no aplica? Cuando una historia no abre ninguna pregunta técnica nueva porque usa piezas que ya se construyeron: el análisis se reduce a confirmar que nada cambió (criterio de esta guía). Tampoco se le aplica al trabajo técnico sin historia, que ya es un resultado del análisis.
  *Pista:* compará las preguntas de la parte 4 con los criterios de HC-4, la modificación de un tramo, en el caso (§3.2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Análisis técnico: .NET 10 y PostgreSQL» | Preguntas con una respuesta que cambia una tarea: «¿Cómo sabe el caso de uso que la ruta existe? Por un puerto; la base, como segunda defensa» |
| El esqueleto como primera tarea de HC-2 | TT-1 aparte, en el backlog, y HC-2 declara que depende de él |
| Las preguntas técnicas empiezan cuando todas las historias están aprobadas | Se escriben junto con la historia, y vuelven a quien la escribe cuando cambian un criterio |
| «Como sistema, quiero una base de datos» | Trabajo técnico sin historia, con su motivo: «lo usan todas las historias» |

`OJ` da una regla práctica para separar: «si se puede demostrar al Product Owner en la Sprint Review y cabe en un sprint, es una Story. Si se puede demostrar pero no cabe en un sprint, es una Épica. Si no se puede demostrar porque no tiene valor visible, es una Tarea técnica» (`OJ`, línea 76). El Product Owner y la Sprint Review son de Scrum ([U-N7.6](#u-n7-6)); la pregunta que sirve aquí es la última: ¿se puede demostrar a un usuario? Ojo con el nombre: la «Tarea técnica» de `OJ` es su *Task*, que en esta guía es trabajo técnico sin historia; la tarea técnica de esta guía es la *Sub-task* de `OJ` ([T-N7.4.2](#t-n7-4-2)).

**Antipatrones.**
- **La tecnología como análisis.** Nombrar herramientas no responde qué hace falta para que se cumpla un criterio.
- **El análisis como fase.** Esperar a tener todas las historias y descubrir después que una no se puede construir como está escrita.
- **La historia disfrazada.** Escribir como historia lo que no tiene usuario («Como desarrollador, quiero…»), para que el trabajo técnico entre en la lista con forma de historia.

**Puntos clave.**
- El análisis funcional y el técnico ocurren a la vez, sobre la misma historia.
- Una buena pregunta técnica tiene una respuesta que cambia una tarea o un criterio.
- Lo que todas las historias necesitan y ningún usuario pide es trabajo técnico sin historia: va aparte, y las historias dependen de él.

#### 7. Anexo

La sección 2 del documento de tareas es la plantilla. Sus partes, con la pregunta que completa cada una:

| Parte | Campo | Pregunta que lo completa |
| --- | --- | --- |
| Análisis funcional | Criterios, datos y respuestas | ¿Qué tiene que pasar, con qué datos, y qué responde el sistema cuando algo está mal? |
| Análisis técnico | Pregunta técnica | ¿Qué hay que decidir para que un criterio se pueda cumplir? |
| Análisis técnico | Respuesta | ¿Qué fija ya el caso o la guía 1, y qué decide el equipo? |
| Trabajo técnico sin historia | Id y trabajo | ¿Qué hay que construir que ningún usuario pide? |
| Trabajo técnico sin historia | Por qué no es de la historia | ¿Cuántas historias lo necesitan? |
| Trabajo técnico sin historia | Dónde lo enseña la guía | ¿Qué tema y qué ejemplo muestran cómo se hace? |

**Lista de verificación.**
- [ ] Cada criterio de la historia está en el análisis funcional, con su número.
- [ ] Cada pregunta técnica tiene respuesta, y la respuesta dice de dónde sale.
- [ ] Lo que necesitan todas las historias está en la tabla de trabajo técnico sin historia, no entre las tareas de una.
- [ ] Las dependencias de la historia (datos iniciales, otro ítem) quedan nombradas.

**Fuentes.**
- El mapa-simple de esta guía (EJ-N7.1): `02-Mapa-Conceptual/mapa-simple.png`, en este repositorio, recuadros «Porque el análisis funcional y técnico ocurren en paralelo», «El arquitecto ya está pensando» y «Los dos generan trabajo que termina en el Product Backlog».
- `OJ`: Lab-Documentos, `Guides/Metodologia-Agiles/Scrum-Guide/guia-organizacion-proyecto-jira.md`, líneas 70 y 76, en la revisión `82b2fe1` de <https://github.com/hdcm-dev/Lab-Documentos>. Consultada el 2026-12-09.
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md`, secciones 1 y 2; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2 y §4.3.

<a id="t-n7-4-2"></a>
### T-N7.4.2 Tarea técnica

Marca PPS: esencial · Escenarios: E7, E1 · Ejemplos: EJ-N7.9 (AC, ver la apertura: sección 3 de `TAREAS-HC-2.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A partir una historia en tareas técnicas, una por capa, cada una con el criterio que sirve, la prueba que la cierra y el punto de terminado que cumple, en el orden que pide la definición de terminado.

**Qué se necesita.** HC-2 con su análisis ([T-N7.4.1](#t-n7-4-1)) y los nombres de las capas, de la guía 1 ([U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)).

El mapa-simple hace la pregunta y advierte: «¿Qué trabajo de implementación hace falta? una historia no necesariamente genera una única tarea técnica» (EJ-N7.1). La Scrum Guide dice cuándo se hace: en la planificación del período ([Cómo leer esta guía, 0.5](#g3-como-leer-5)), para cada ítem elegido, las personas que construyen (los *Developers*) «plan the work necessary to create an Increment that meets the Definition of Done. This is often done by decomposing Product Backlog items into smaller work items of one day or less» (la Scrum Guide, «Topic Three: How will the chosen work get done?»). La Scrum Guide no dice cómo partir: «How this is done is at the sole discretion of the Developers». El Plan de Trabajo de la PPS sí lo dice para este proyecto: por capas y en el orden de su definición de terminado. Esta sección enseña esa partición con HC-2.

#### 2. Definición

Un término de apoyo: una **capa** es una parte del sistema con una responsabilidad propia y una regla sobre a qué otras partes puede conocer. El Plan nombra cinco: «dominio, aplicación, infraestructura de datos, interfaz de programación y panel web». La interfaz de programación es la API, por donde el panel y otros programas le piden cosas al sistema. Qué contiene cada capa y quién puede conocer a quién lo enseña la guía 1 ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)).

**¿Qué trabajo de implementación hace falta?**

**Respuesta: las tareas técnicas de la historia: partes de ella, cada una en una capa, que una persona termina y comprueba con una prueba que pasa o con una demostración.**

Resuelve el salto entre «registrar un tramo» y lo que hay que escribir: cada tarea es lo bastante chica para hacerla y cerrarla sin perder de vista para qué sirve. Jira la llama *Sub-task*: «Descomposición técnica de una Story o Task. Representa trabajo implementable asignable a una sola persona» (`OJ`, línea 72). Cada tarea nombra la historia de la que cuelga, el criterio que sirve y cuándo está hecha. **Qué no es:** el trabajo técnico sin historia, la *Task* de `OJ` ([T-N7.4.1](#t-n7-4-1)), aunque `OJ` la rotule «Tarea técnica»: el mismo nombre, otro sentido. La tarea de una historia existe porque la historia existe, y sirve a uno de sus criterios. Tampoco es la historia: «Crear la API» no es algo que un usuario pueda hacer ([T-N7.3.3](#t-n7-3-3)). Ni una tarea del Plan, como la tarea 6, que es un bloque del trabajo de toda la práctica.

**¿Qué decide en qué orden se hacen las partes de una historia?**

**Respuesta: la definición de terminado del Plan: primero la regla con sus pruebas unitarias, después la API con su prueba de integración contra la base, y recién entonces la pantalla.**

Son los puntos 2 y 3 de la definición de terminado del Plan de Trabajo de la PPS: «2. Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias» y «3. Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla». Una prueba unitaria comprueba una pieza sola, sin base; una prueba de integración, la pieza con la base real (guía 2, [T-N5.1.2](../02-Pruebas/Pruebas.md#t-n5-1-2)). El orden resuelve un problema concreto: una pantalla hecha primero esconde reglas que nadie probó, y cuando la regla cambia, hay que rehacerla. El punto 2 habla de la capa de aplicación, y la tarea 6 del Plan reparte «la regla de negocio y sus validaciones en el dominio y la aplicación»: por eso, en el ejemplo, la tarea del dominio y la de la aplicación cumplen las dos el punto 2. **Qué no es:** el orden en que el usuario ve la aplicación, ni la regla de dependencia entre capas de la guía 1. La regla de dependencia dice qué capa puede conocer a cuál cuando se compila ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)); el orden de terminado dice qué se hace y se prueba primero.

**El tamaño.** La Scrum Guide habla de partes «of one day or less». El Plan limita la rama, la copia de trabajo en que se hace un cambio antes de integrarlo, a «≤ 8 h de trabajo del autor y ≤ 7 días corridos», y la enseña el complemento de entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). Criterio de esta guía: una tarea que no cabe en una rama de 8 horas se parte.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | HC-2 en cinco tareas por capa y tres de cierre | C4: la superficie aparece en tres tareas: en el contrato de la API (400), en el dominio y en la restricción de la base |
| E2 | HC-5, el alta del bacheo, da una lista con la misma forma; su tarea de aplicación lee un tramo que ya existe | — |
| E3, E5, E6 | No aplica: la guía 3 no usa E3, y E5 y E6 son de la extensión opcional | — |
| E4 | La tarea de cierre HC-2-t7 comprueba que el sistema levanta desde cero con la historia adentro (punto 4 de terminado) | — |
| E7 | La lista de tareas es el último artefacto antes del código: con ella se ordena el backlog ([T-N7.5.1](#t-n7-5-1)) y se arma el plan del período ([T-N7.6.3](#t-n7-6-3)) | C3: en el compromiso, las historias HC-1 a HC-9; las de los Bloques 1 y 2, las ampliaciones del compromiso, no se dan en esta versión del caso |

En C1 hay diferencia. En la línea B, la lista de tareas de cada historia la escribe el practicante, con esta forma. En la línea C, la lista de tareas es un artefacto del ciclo de especificación (`tasks.md`). Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.9 (AC, ver la apertura): las tareas por capa de HC-2.** Usa la sección 3 de `TAREAS-HC-2.md`. Precondiciones: las secciones 1 y 2 ([T-N7.4.1](#t-n7-4-1), parte 4). Resultado esperado: cinco tareas por capa y tres de cierre, revisadas con V1 a V8.

Los pasos a reproducir son el 2 y el 3 del `README.md` del ejemplo: «Antes de mirar la sección 3, escribí vos las tareas de HC-2, una por capa, cada una con el criterio que sirve y cómo se sabe que está hecha», y «Revisá tu lista con la de la sección 5 (V1 a V8) y después comparala con la sección 3». La sección 3, como está en el documento:

~~~markdown
## 3. Las tareas por capa

Las capas son las cinco del Plan de Trabajo de la PPS: dominio, aplicación, infraestructura, interfaz de programación (API) y panel. La guía 1 parte la API en dos proyectos, `WebAPI` y `Contracts` (T-N1.2.1, T-N1.6.3); aquí cuentan como una capa.

[…]

| Id | Capa | Tarea | Criterios que sirve | Está hecha cuando | Punto de terminado | Dónde lo enseña la guía |
| --- | --- | --- | --- | --- | --- | --- |
| HC-2-t1 | Dominio | Escribir las reglas del tramo: el formato del código, la superficie del catálogo, las progresivas no negativas y el destino mayor que el origen | HC-2.3, HC-2.4, HC-2.5 (superficie) | Las pruebas unitarias del dominio pasan sin base, y una regla quitada pone en rojo su prueba | 2 | Guía 1, T-N1.4.1 a T-N1.4.4 (EJ-N1.12); guía 2, T-N5.2.1 (EJ-N5.7) |
| HC-2-t2 | Aplicación | Escribir el caso de uso del alta: rechaza el código repetido y la ruta que no existe antes de guardar, y confirma una sola vez | HC-2.1, HC-2.2, HC-2.6 | Las pruebas unitarias del caso de uso pasan con dobles de los puertos, sin base | 2 | Guía 1, T-N1.5.1 a T-N1.5.3 (EJ-N1.13) |
| HC-2-t3 | Infraestructura | Guardar el tramo y responder si la ruta existe en PostgreSQL con PostGIS: el mapeo, la migración, el código único, la superficie dentro del catálogo y la clave foránea de la ruta | HC-2.1, HC-2.2, HC-2.5, HC-2.6 (segunda defensa) | La prueba de integración contra la base real pasa | 3 | Guía 1, T-N2.1.1 a T-N2.1.5 (EJ-N2.7); guía 2, T-N5.4.1 a T-N5.4.3 (EJ-N5.8) |
| HC-2-t4 | API | Publicar el alta y la consulta por id: el contrato de entrada, 201 al alta válida, 400 a la forma del pedido y 422 a una regla | Los seis | Las pruebas de la API contra la base pasan, una por criterio por lo menos | 3 | Guía 1, T-N3.1.2, T-N3.1.3 (EJ-N3.3) y T-N3.1.5 (EJ-N3.16) |
| HC-2-t5 | Panel | Construir la pantalla del alta: llama a la API sólo con el contrato, muestra cada rechazo debajo de su campo y no pierde lo cargado. Empieza cuando t4 está hecha | Los seis, vistos por la persona de carga | Las pruebas del panel pasan, y el recorrido del alta funciona contra la API | 3 (el «recién entonces») | Guía 1, T-N4.2.1 a T-N4.2.3 (EJ-N4.10) |

**El cierre de la porción** no es de una capa, pero sin él la historia no está terminada:

| Id | Tarea | Está hecha cuando | Punto de terminado | Dónde lo enseña la guía |
| --- | --- | --- | --- | --- |
| HC-2-t6 | Demostrar los seis criterios ante un compañero, con la matriz criterio → caso | El compañero vio la demostración de los seis criterios, y cada uno tiene en la matriz un caso que pasa | 1 | Guía 2, T-N5.6.1 y T-N5.6.3 (EJ-N5.9) |
| HC-2-t7 | Comprobar que el sistema levanta desde cero con el alta integrada. Cada tarea de t1 a t5 entró por su propia rama corta, con su revisión | Las cinco tareas están en la rama principal con su revisión aprobada, y el sistema levanta desde cero con el alta adentro | 4 | Complemento de entorno, U-N6.1 (T-N6.1.2: la rama corta y su revisión) y U-N6.5 (desde cero); en el caso, el arranque desde cero es HC-9 |
| HC-2-t8 | Dejar al día el `README.md`, la documentación del alta y el registro de avance | El `README.md` y la documentación dicen cómo se da de alta un tramo, y el registro de avance anota HC-2 | 6 | Guía 3, T-N7.7.2 (EJ-N7.10: el registro de avance) |

El punto 5, «Toda escritura que produce queda con fecha y autor», no tiene tarea aquí: lo pide otra historia del caso, HC-8 (etapa I4). Por eso, en la etapa I2, HC-2 puede quedar aceptada y todavía no terminada (guía 2, EJ-N5.9).
~~~

Qué muestra. Cada tarea dice qué hace para la historia, no sólo en qué tecnología: t3 no es «crear la tabla», sino guardar el tramo y responder si la ruta existe. Los criterios se reparten: HC-2.6, la ruta que no existe, pasa por t2 (el caso de uso la rechaza), t3 (la base la rechaza como segunda defensa) y t4 (la API responde 422). Los dobles de t2 son piezas falsas que reemplazan a los puertos en una prueba para no necesitar la base ([T-N1.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)). «Confirma una sola vez», en t2, quiere decir que el caso de uso guarda el alta de una vez, al final y después de todas las reglas, para que un alta rechazada no deje nada a medias ([T-N1.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-2)). En t3, el mapeo es la configuración que dice en qué tabla y en qué columnas se guarda la clase ([T-N2.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-1)); la migración, el archivo que lleva el esquema de la base de una versión a la siguiente ([T-N2.3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-3-1)); y la clave foránea, la columna que guarda la clave de otra tabla, que la base no deja apuntar a una fila que no existe ([T-N2.1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4)). En t6, la matriz criterio → caso es la tabla que va de cada criterio a las pruebas que lo verifican ([T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1)). La columna «Dónde lo enseña la guía» lleva cada tarea al tema que la construye: ese es el camino de la consulta «¿En qué capa van?» hacia [T-N1.9.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4).

**La verificación.** `SALIDA.md` aplica V1 a V8 con órdenes de texto. Para repetirla, desde la raíz del repositorio, se guarda su guion como `verificar.sh` fuera del repositorio (`SALIDA.md`, «Cómo se repite») y se corre, con `CASO` y `TEMARIO` apuntando al caso de estudio y al temario de las guías:

```bash
bash verificar.sh "$PWD" "$CASO" "$TEMARIO"
```

Casi todos los pasos leen sólo la carpeta del ejemplo; el 9 busca además, en `Ejemplos/`, las carpetas de los ejemplos citados y su fila del catálogo, `Ejemplos/README.md`. Dos pasos usan los otros archivos: el 10 compara HC-2 con el caso de estudio (`CASO`, `01-Marco-De-Referencia/Caso-De-Estudio.md`), y el 10b busca las unidades remitidas en el temario de las guías (`TEMARIO`), que no está en este repositorio. El 10b es un control de quien construyó el ejemplo: el lector no puede repetirlo, y su resultado no cuenta en una repetición sin el temario.

El tramo que toca a esta sección, el de V3 (cada criterio servido por una tarea) y V4 (el orden), tal como salió el 2026-12-09:

```text
### 4. Cada criterio servido por al menos una tarea (V3)
$ for k in 1 2 3 4 5 6; do printf 'HC-2.%s: ' $k; grep '^| HC-2-t[1-5] ' TAREAS-HC-2.md | cut -d'|' -f5 | grep -c -e "HC-2.$k\b" -e 'Los seis'; done
HC-2.1: 4
HC-2.2: 4
HC-2.3: 3
HC-2.4: 3
HC-2.5: 4
HC-2.6: 4
[rc=0]
### 5. Orden y punto de terminado (V4)
$ grep '^| HC-2-t[1-8] ' TAREAS-HC-2.md | awk -F'|' '{n=(NF>8)?7:5; gsub(/^ +| +$/,"",$2); gsub(/^ +| +$/,"",$n); print $2" -> punto "$n}'
HC-2-t1 -> punto 2
HC-2-t2 -> punto 2
HC-2-t3 -> punto 3
HC-2-t4 -> punto 3
HC-2-t5 -> punto 3 (el «recién entonces»)
HC-2-t6 -> punto 1
HC-2-t7 -> punto 4
HC-2-t8 -> punto 6
[rc=0]
```

Las comprobaciones son de texto: dicen que cada tarea nombra su capa, su criterio y su prueba, no que la partición sea la mejor. Eso lo juzga el compañero que revisa la lista. Un ejemplo en el tramo de V3: t4 y t5 cuentan en los seis criterios porque dicen «Los seis», y al conteo le alcanza esa palabra. Si cada una sirve de verdad a cada criterio lo decide la lectura del compañero.

#### 5. Preguntas guía

- Si alguien borra la regla «destino mayor que origen», ¿qué tarea se pone en rojo, y por qué antes que ninguna otra?
  *Pista:* la columna «Está hecha cuando» de HC-2-t1, en la parte 4.
- La pantalla del alta se puede dibujar sin la API. ¿Por qué HC-2-t5 no empieza antes de que HC-2-t4 esté hecha?
  *Pista:* el punto 3, citado en el segundo bloque de la parte 2.
- Un compañero te pasa su lista: «t1 Base de datos, t2 Backend, t3 Frontend». ¿Qué comprobaciones de la lista no pasa?
  *Pista:* la lista de verificación del anexo, V1 a V8.
- HC-2.6 aparece en tres tareas. ¿Qué parte del criterio cubre cada una?
  *Pista:* la columna «Criterios que sirve» y el párrafo «Qué muestra», en la parte 4.
- ¿Por qué el punto 5 de terminado no tiene tarea en HC-2, y qué consecuencia tiene?
  *Pista:* el último párrafo del documento, en la parte 4, y [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3).
- ¿Cuándo no aplica? Al trabajo técnico sin historia: no tiene criterios que servir, y el esqueleto toca todas las capas sin entregar ninguna funcionalidad. Se escribe como un ítem propio del backlog, con su propio cierre.
  *Pista:* el segundo bloque de la parte 2 de [T-N7.4.1](#t-n7-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Hacer la API» | «Publicar el alta y la consulta por id: 201 al alta válida, 400 a la forma del pedido y 422 a una regla» |
| «Programar el caso de uso», sin cierre | «… está hecha cuando las pruebas unitarias del caso de uso pasan con dobles de los puertos, sin base» |
| La pantalla primero, «para que el tutor vea algo» | La pantalla después de la API probada, como pide el punto 3 |
| Una sola tarea, «Implementar HC-2», de 30 horas | Cinco tareas por capa y tres de cierre, cada una en una rama corta |

**Antipatrones.**
- **La tarea tecnología.** «Crear tabla SQL», «Crear endpoint»: el mapa-simple las dibuja así debajo de una historia, como esquema (EJ-N7.1); en la lista de un equipo, cada una dice qué hace para la historia y qué criterio sirve.
- **La tarea suelta.** Una tarea que no nombra su historia, y entonces nadie sabe cuándo deja de hacer falta.
- **La tarea sin cierre.** Si no dice qué prueba la termina, «casi terminada» dura para siempre.
- **El orden por comodidad.** Empezar por la pantalla porque se ve, y descubrir las reglas cuando el panel ya está hecho.

**Puntos clave.**
- Una historia pide varias tareas: una por capa, por lo menos, y las de cierre.
- Cada tarea cuelga de su historia, sirve a un criterio y dice qué prueba la termina.
- El orden lo pone la definición de terminado: la regla probada, la API probada, y recién entonces la pantalla.

#### 7. Anexo

La plantilla de historia de usuario de esta guía, `Plantilla-Historia-De-Usuario.md`, se presenta en [T-N7.3.3](#t-n7-3-3); su campo «Tareas por capa» se completa en este capítulo, y responde a la pregunta «¿Qué trabajo de implementación pide, capa por capa?». El campo es la tabla de la sección 3 del documento. Sus columnas, con la pregunta que completa cada una:

| Columna | Pregunta que la completa |
| --- | --- |
| Id | ¿De qué historia cuelga? (`HC-2-t1`: historia y número de tarea) |
| Capa | ¿En cuál de las cinco capas se hace? |
| Tarea | ¿Qué hace para la historia, dicho sin nombrar sólo una tecnología? |
| Criterios que sirve | ¿Qué criterios de la historia se cumplen, total o en parte, gracias a ella? |
| Está hecha cuando | ¿Qué prueba que pasa, o qué demostración, la cierra? |
| Punto de terminado | ¿Qué punto de la definición de terminado ayuda a cumplir? |
| Dónde lo enseña la guía | ¿Qué tema y qué ejemplo muestran cómo se hace? |

**Lista de verificación** (la sección 5 del documento, que usa quien revisa la lista de tareas de una historia):

| # | Qué se comprueba |
| --- | --- |
| V1 | Cada tarea nombra la historia de la que cuelga, o va aparte como trabajo técnico sin historia |
| V2 | Cada una de las cinco capas tiene al menos una tarea |
| V3 | Cada criterio de la historia lo sirve al menos una tarea |
| V4 | El orden: la regla con sus pruebas unitarias antes que la API; la API con su prueba de integración antes que la pantalla |
| V5 | Cada tarea dice cuándo está hecha: una prueba que pasa o una demostración |
| V6 | Ninguna tarea es sólo una tecnología («hacer la API»): dice qué hace para la historia |
| V7 | Una sola persona es responsable de toda la porción |
| V8 | Cada tarea remite, por id, al tema o al ejemplo que enseña cómo se hace |

**Fuentes.**
- La Scrum Guide: Ken Schwaber y Jeff Sutherland, *The Scrum Guide*, noviembre de 2020, <https://scrumguides.org/scrum-guide.html>, «Sprint Planning», «Topic Three: How will the chosen work get done?». Consultada el 2026-12-09.
- `OJ`, línea 72 (ver [T-N7.4.1](#t-n7-4-1)).
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md` (secciones 3 y 5) y `SALIDA.md` (pasos 4 y 5); el mapa-simple, `02-Mapa-Conceptual/mapa-simple.png`.

<a id="t-n7-4-3"></a>
### T-N7.4.3 Porción vertical

Marca PPS: esencial · Escenarios: E7, E1 · Ejemplos: EJ-N7.9 (AC, ver la apertura: sección 4 de `TAREAS-HC-2.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer la unidad de trabajo que una persona lleva de punta a punta, a decir qué se muestra cuando termina, y a distinguirla del reparto del trabajo por capas.

**Qué se necesita.** La lista de tareas de una historia ([T-N7.4.2](#t-n7-4-2)).

El Plan de Trabajo de la PPS reparte el trabajo del equipo así: «El trabajo se reparte por porciones verticales: cada practicante es responsable de una funcionalidad que atraviesa todas las capas del sistema, recorre así el ciclo completo del desarrollo y tiene un producto propio que mostrar». El Plan llama «porción vertical» a la parte de cada practicante, y la porción A, la red, junta varios casos de uso (tarea 6 del Plan). Esta guía, como el glosario del caso ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)), llama porción vertical a una sola funcionalidad de punta a punta, y porción A, B o C a la parte de cada practicante, que junta varias. Las tareas por capa de una historia, a cargo de una sola persona, forman una porción vertical en ese sentido. Esta sección dice por qué ese reparto y no el otro, el que parece más eficiente: que cada uno haga la capa que mejor conoce.

#### 2. Definición

**¿Qué unidad de trabajo atraviesa todas las capas y entrega una funcionalidad?**

**Respuesta: la porción vertical: una funcionalidad, con todas sus tareas por capa, a cargo de una sola persona, que termina en algo que se puede mostrar.**

Resuelve dos problemas del reparto por capas: nadie responde por un criterio entero, y nada se puede demostrar hasta que terminan todos. Con la porción vertical, cada criterio tiene un responsable y se demuestra apenas la porción termina. En HC-2, eso es un tramo dado de alta desde el panel, con sus seis criterios demostrados ante un compañero. **Qué no es:**
- **Repartir las capas entre personas.** «Uno hace las tablas, otro la API, otro las pantallas» corta el trabajo en horizontal: cada persona toca todas las historias y ninguna la termina.
- **La porción A, B o C del compromiso.** En el caso, la porción es la parte del compromiso que demuestra un incremento, y junta varias funcionalidades de un mismo practicante ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)). HC-2 es una porción vertical dentro de la porción A, la red. El Plan llama también «porción vertical» a la porción A, y es cierto que atraviesa las capas; esta guía reserva el nombre para cada funcionalidad, que es lo que una lista de tareas parte y lo que se demuestra apenas termina.
- **«Vertical Slice Architecture».** Quien busque *vertical slice* va a encontrar un estilo de arquitectura que organiza el código por pedido: «my architecture is built around distinct requests, encapsulating and grouping all concerns from front-end to back» (Jimmy Bogard, *Vertical Slice Architecture*, 2018). Es una forma de ordenar el código. La porción vertical de esta guía es una forma de repartir el trabajo sobre las capas de Clean, que la guía 1 mantiene ([U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)).

```mermaid
flowchart LR
  subgraph V["Porción vertical: una persona, HC-2"]
    direction TB
    v1["t1 · Dominio"] --> v2["t2 · Aplicación"] --> v3["t3 · Infraestructura"] --> v4["t4 · API"] --> v5["t5 · Panel"]
  end
  subgraph H["Reparto por capas: tres personas (ILUSTRATIVO)"]
    direction TB
    h1["Persona 1: las tablas de todo"]
    h2["Persona 2: la API de todo"]
    h3["Persona 3: las pantallas de todo"]
  end
  v5 --> R1["HC-2 se puede mostrar"]
  h1 & h2 & h3 --> R2["ningún criterio se demuestra<br/>hasta que terminan los tres"]
```

A la izquierda, una columna: la de una historia, de arriba abajo, en manos de una persona. A la derecha, tres filas: cada persona tiene una capa de todas las historias.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | HC-2 es una porción vertical dentro de la porción A, la red | C3: en el compromiso, la etapa I2 demuestra la porción A |
| E2 | HC-5, el alta del bacheo, es otra porción vertical, de la porción B (el inventario), y usa el tramo que dejó E1 | Una porción que depende de otra lo declara ([T-N7.7.3](#t-n7-7-3)) |
| E3, E5, E6 | No aplica: la guía 3 no usa E3, y E5 y E6 son de la extensión opcional | — |
| E4 | La porción no termina hasta que el sistema levanta desde cero con ella adentro (HC-2-t7, punto 4 de terminado) | — |
| E7 | El reparto del equipo se decide antes de escribir código: una porción por persona | El esqueleto de la tarea 5 del Plan se reparte de otro modo: ver «¿Cuándo no aplica?» en la parte 5 |

En C1 hay diferencia en cómo se arma la lista de tareas de cada funcionalidad. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.9 (AC, ver la apertura): la porción de HC-2 y su contraejemplo.** Usa la sección 4 de `TAREAS-HC-2.md`. Precondiciones: la sección 3 ([T-N7.4.2](#t-n7-4-2), parte 4). Resultado esperado: las ocho tareas en manos de una persona, el orden dibujado, el contraejemplo ILUSTRATIVO y el caso en que no aplica.

La sección 4, como está en `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md`:

~~~markdown
## 4. La porción vertical

Las ocho tareas son de **una sola persona**, la responsable de la porción A del caso (la red). Atraviesan todas las capas y terminan en algo que se puede mostrar: un tramo dado de alta desde el panel (T-N7.4.3).

```mermaid
flowchart LR
  H["HC-2<br/>alta del tramo"] --> t1["t1 · Dominio<br/>reglas + unitarias"]
  t1 --> t2["t2 · Aplicación<br/>caso de uso + unitarias"]
  t2 --> t3["t3 · Infraestructura<br/>integración con PostGIS"]
  t3 --> t4["t4 · API<br/>pruebas contra la base"]
  t4 --> t5["t5 · Panel<br/>la pantalla, recién ahora"]
  t5 --> C["t6 a t8 · cierre<br/>demostrar, revisar, documentar"]
  TT1["TT-1 esqueleto"] -.antes.-> t1
  TT2["TT-2 base en contenedor"] -.antes.-> t3
```

Las flechas llenas son el orden de terminado; las punteadas, trabajo técnico sin historia que tiene que estar antes.

**Lo que no es: repartir las capas entre personas** (ILUSTRATIVO):

| Persona | Tareas, repartidas por capa |
| --- | --- |
| 1 | «Crear las tablas» de tramos, bacheos y rutas |
| 2 | «Hacer la API» de todo |
| 3 | «Hacer las pantallas» de todo |

Con este reparto, ningún criterio de HC-2 se puede demostrar hasta que terminan las tres personas; nadie responde por un criterio entero (HC-2.6 pasa por el caso de uso, la base y la API), y las tareas nombran una tecnología, no lo que la historia necesita. El Plan pide lo contrario: «cada practicante es responsable de una funcionalidad que atraviesa todas las capas del sistema».

**Cuándo no aplica.** El esqueleto de la tarea 5 del Plan sí se reparte por referente (los contenedores y la base; las capas y la entidad de ejemplo; el ingreso). Es trabajo técnico sin historia (TT-1, TT-2), no una porción.
~~~

El paso a reproducir es el 4 del `README.md` del ejemplo: «Repetí con otra historia del caso, por ejemplo HC-5 (el alta de un bacheo, escenario E2)». Escribí su porción: qué persona, qué tareas, qué se muestra al final y de qué trabajo técnico sin historia depende.

La verificación (`SALIDA.md`, pasos 7b y 8) prueba V7 y también que el contraejemplo no pasa la prueba de V6: sus tres tareas no nombran ninguna operación ni regla de la historia.

```text
### 7b. Control: las tareas del contraejemplo (repartir capas entre personas) no pasan la misma prueba
$ grep -E '^\| [123] \|' TAREAS-HC-2.md | cut -d'|' -f3
 «Crear las tablas» de tramos, bacheos y rutas 
 «Hacer la API» de todo 
 «Hacer las pantallas» de todo 
[rc=0]
$ grep -E '^\| [123] \|' TAREAS-HC-2.md | cut -d'|' -f3 | grep -c -i -E 'regla|alta|código|progresiva|rechaz|criterio|ruta existe'
0
[rc=1]
### 8. Una persona por porción (V7)
$ grep -o 'una sola persona' TAREAS-HC-2.md
una sola persona
[rc=0]
```

`grep -c` termina con código 1 cuando cuenta 0: en el paso 7b es lo esperado. Que el documento diga «una sola persona» no prueba que el equipo trabaje así: eso se ve en quién hace cada tarea.

#### 5. Preguntas guía

- En la porción de HC-2, ¿quién responde si la API acepta un tramo cuya ruta no existe?
  *Pista:* el primer párrafo de la sección 4 del documento, en la parte 4.
- Con el reparto por capas del contraejemplo, ¿cuándo se puede demostrar el primer criterio de HC-2, y quién lo demuestra?
  *Pista:* el párrafo debajo de la tabla del contraejemplo, en la parte 4.
- ¿En qué se diferencia la porción A del compromiso de la porción vertical de HC-2?
  *Pista:* el segundo «qué no es» de la parte 2.
- Buscaste *vertical slice* y encontraste un artículo que propone organizar el código por pedido y no por capas. ¿Contradice lo que enseña la guía 1?
  *Pista:* el tercer «qué no es» de la parte 2.
- ¿Cuándo no aplica? Al esqueleto de la tarea 5 del Plan, que se reparte por referente: «A, los contenedores y la preparación versionada de la base; B, las capas con sus proyectos de prueba y la entidad de ejemplo de punta a punta; C, el ingreso con los niveles 1 y 2, la separación de cuentas y el primer registro de fecha y autor». Es trabajo técnico sin historia: no entrega una funcionalidad de un usuario.
  *Pista:* «Cuándo no aplica», en la sección 4 del documento (parte 4), y el segundo bloque de la parte 2 de [T-N7.4.1](#t-n7-4-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Juan hace la base; Ana, la API; Pedro, las pantallas» (ILUSTRATIVO) | «Ana tiene HC-2 de punta a punta: t1 a t8» (ILUSTRATIVO) |
| La porción «termina» cuando la API responde | Termina en algo que se muestra: un tramo dado de alta desde el panel, con sus seis criterios demostrados (t6) |
| Dos personas en la misma porción, sin decir quién responde | Una responsable; los demás revisan (t7) |

**Antipatrones.**
- **El especialista por capa.** Parece eficiente, pero deja los criterios sin dueño y la demostración para el final.
- **La porción sin cierre.** Termina en la API o en la pantalla, sin demostración, revisión ni arranque desde cero.
- **La porción gigante.** Tratar como una sola porción vertical la parte entera de un practicante, que el Plan también llama así: su lista de tareas no cabe en ramas cortas y nada se demuestra hasta el final. Se parte en funcionalidades, una lista de tareas por historia; varias forman la porción de un practicante.

**Puntos clave.**
- Una porción vertical es una funcionalidad de punta a punta, en manos de una persona.
- Termina en algo que se puede mostrar, con sus criterios demostrados.
- Repartir capas entre personas es lo que no es: nadie responde por un criterio entero.
- El esqueleto se reparte por referente, porque es trabajo técnico sin historia, no una porción.

#### 7. Anexo

La porción no tiene un archivo propio: queda escrita en la sección 4 del documento de tareas de cada historia. Sus campos, con la pregunta que completa cada uno:

| Campo | Pregunta que lo completa |
| --- | --- |
| Responsable | ¿Qué persona lleva la historia de punta a punta? |
| Tareas, en orden | ¿Qué tareas por capa y de cierre la forman, y en qué orden de terminado? |
| Qué se muestra al final | ¿Qué puede ver funcionando un compañero cuando la porción termina? |
| Trabajo técnico sin historia del que depende | ¿Qué tiene que existir antes, y en qué ítem del backlog está? |
| Lo que no es | ¿Cómo quedaría el mismo trabajo repartido por capas, y qué criterio quedaría sin dueño? |
| Cuándo no aplica | ¿Hay en esta lista trabajo que se reparte por referente y no por funcionalidad? |

**Lista de verificación.**
- [ ] Una sola persona es responsable de toda la porción (V7).
- [ ] La porción atraviesa las cinco capas y termina en algo que se muestra.
- [ ] El trabajo técnico sin historia del que depende está nombrado y va antes.
- [ ] Ningún criterio de la historia depende de que termine otra persona.

**Fuentes.**
- Jimmy Bogard, *Vertical Slice Architecture*, 19 de abril de 2018, <https://www.jimmybogard.com/vertical-slice-architecture/>. Consultada el 2026-12-09.
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md` (sección 4), su `README.md` (paso 4) y `SALIDA.md` (pasos 7b y 8).

<a id="u-n7-5"></a>
## U-N7.5 Backlog, priorización e incrementos

Marca PPS: esencial (tarea 4 del Plan de Trabajo) · opcional (la definición de listo, dentro de [T-N7.5.2](#t-n7-5-2))

**Qué es.** De los capítulos 3 y 4 salieron las historias con sus criterios ([U-N7.3](#u-n7-3)) y las tareas por capa que pide cada una ([U-N7.4](#u-n7-4)). Falta decidir en qué orden se hacen, qué le falta a cada una para poder empezarla y qué versión del sistema se puede mostrar cuando un grupo de ellas está hecho. El Plan de Trabajo de la PPS (la práctica profesional supervisada para la que se escriben estas guías) lo pide en su tarea 4: «una lista priorizada de historias separada en compromiso, Bloques 1 a 3 del alcance de ampliación y etapas del horizonte, y su reparto en tres incrementos». Scrum le da nombre a cada pieza: la lista es el Product Backlog; el trabajo continuo de detallarla, el refinamiento; y la versión que se muestra, el incremento. La priorización no tiene tema propio: es ordenar la lista, y se trata en [T-N7.5.1](#t-n7-5-1).

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), en el escenario E7 del marco, «Del problema a las tareas del equipo» ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). La tarea 4 es de los tres, y la aprueban los tutores: el de la entidad, con el de la facultad. También le sirve a quien lee la guía 1 y quiere saber de dónde sale el orden en que el caso cierra sus historias.

**Qué deja.** El Product Backlog del caso ordenado en cinco lugares (compromiso, Bloque 1, Bloque 2, Bloque 3 y horizonte), con lo que le falta a cada ítem, de qué depende y en cuál de los tres incrementos entra; y, para una historia, la lista de los seis puntos del terminado que dice si ya entra al incremento. Se comprueba con la lista de la tarea 4 del Plan y con los seis puntos de la definición de terminado aplicados a un ítem.

**Qué hay que saber antes.**
- [U-N7.3](#u-n7-3) (esta guía, «Épicas, descubrimiento e historias»): qué es una historia con criterios «dado, cuando, entonces». Las nueve del caso, de HC-1 a HC-9, están dadas en el [Caso de estudio, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias).
- [U-N7.4](#u-n7-4) (esta guía, «De la historia a la tarea técnica»): las tareas por capa, que explican por qué un ítem depende de otro.
- [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) (guía 2, «Definición de terminado»): los seis puntos del terminado. Quien sigue la ruta de la PPS puede llegar aquí antes: [T-N7.5.3](#t-n7-5-3) los da en una tabla y remite.
- Del [Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario): compromiso, Bloques 1, 2 y 3, Encuentro y período.

**Temas.** [T-N7.5.1 Product Backlog](#t-n7-5-1) · [T-N7.5.2 Refinamiento](#t-n7-5-2) · [T-N7.5.3 Incremento y terminado](#t-n7-5-3)

La lista del caso, de arriba abajo, con sus tres incrementos (EJ-N7.8). Arriba, el detalle; abajo, la idea:

```mermaid
flowchart TB
  C["Compromiso · HC-1 a HC-9<br/>con criterios completos"] --> B1["Bloque 1 · 8 ítems<br/>sólo listados"]
  B1 --> B2["Bloque 2 · 8 ítems<br/>sólo listados"]
  B2 --> B3["Bloque 3 · 7 objetivos<br/>si quedan horas"]
  B3 --> H["Horizonte · Etapas 1 a 5<br/>propuestas para otros planes"]
  C -.-> I1["1.º incremento<br/>Encuentro 3, 51 h"]
  B1 -.-> I2["2.º incremento<br/>Encuentro de ampliación 1, 92 h"]
  B2 -.-> I3["3.º incremento<br/>Encuentro de ampliación 2, 128 h"]
```

<a id="t-n7-5-1"></a>
### T-N7.5.1 Product Backlog

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.8 (AC), EJ-N7.2 (E), EJ-N7.1 (E, ver [T-N7.1.3](#t-n7-1-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es el Product Backlog, cómo se ordena el del caso en los cinco lugares que pide el Plan y cuándo una dependencia le gana al valor.

**Qué se necesita.** Las historias HC-1 a HC-9 ([U-N7.3](#u-n7-3)) y saber qué tareas por capa pide una historia ([U-N7.4](#u-n7-4)).

Con las historias escritas aparece la tentación de hacer un plan cerrado: todas las historias, su orden y sus fechas, decididos al principio. Scrum propone otra cosa: una sola lista, ordenada de arriba abajo, que cambia a medida que el equipo aprende. Arriba van los ítems que se van a hacer pronto, con todo su detalle; abajo, ideas apenas nombradas. En el caso, el Plan de Trabajo reparte esa lista en cinco lugares, del compromiso de 60 horas a las etapas que quedan para otros planes. Esta sección muestra la lista completa del caso, cómo se lee y cómo se comprueba que su orden no se contradice.

#### 2. Definición

Dos términos de apoyo. Un **ítem** del backlog es cada renglón de la lista: una historia, un objetivo que todavía no es historia, una investigación. Una **dependencia**, aquí, es un ítem que tiene que estar hecho antes que otro; cómo se declara y se vigila lo enseña [T-N7.7.3](#t-n7-7-3).

**¿Qué trabajo conocido existe para hacer evolucionar el producto?**

**Respuesta: el Product Backlog, una lista ordenada y emergente de lo que el producto necesita.**

Resuelve dónde está el trabajo: hay una sola lista, y lo que no está en ella no se hace. *The Scrum Guide* (Ken Schwaber y Jeff Sutherland, versión de noviembre de 2020; en adelante, la Scrum Guide) la define así: «The Product Backlog is an emergent, ordered list of what is needed to improve the product. It is the single source of work undertaken by the Scrum Team.» Es decir: una lista emergente y ordenada de lo que hace falta para mejorar el producto, y la única fuente del trabajo del equipo (traducción de esta guía). «Emergente» quiere decir que la lista crece y cambia con lo que se aprende; «ordenada», que cada ítem tiene un lugar, uno arriba de otro. Quién la ordena: la Scrum Guide se lo asigna al Product Owner, que responde, entre otras cosas, por «Ordering Product Backlog items». En el caso, la lista la arman los tres practicantes y la aprueban los tutores, que son el análogo parcial del Product Owner ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). **Qué no es:** un plan completo del proyecto. El mapa del recorrido lo dice en su paso 5, «el Product Backlog no es un plan completo del proyecto.», y resume la idea de Scrum con una frase: «Sabemos hacia dónde vamos, pero vamos refinando el camino mientras aprendemos.» (EJ-N7.1). Tampoco es el cronograma, que ubica el trabajo en horas ([U-N7.7](#u-n7-7)). Ni el Sprint Backlog, que reúne los ítems elegidos para un período con su objetivo y el plan para entregarlos ([T-N7.6.3](#t-n7-6-3)): sale de esta lista, pero es otra. Y no es, sin aclararlo, la «hoja de ruta»: la tarea 4 del Plan llama así a esta lista («Proponer la hoja de ruta de la práctica: una lista priorizada de historias…»), pero el glosario del Plan da a «hoja de ruta» otro sentido, el «Ordenamiento del sistema completo en una etapa base y cinco etapas del horizonte, con sus dependencias», que ordena etapas y no ítems.

**¿Qué parte del trabajo se promete con las horas mínimas de la práctica, qué parte se hace si sobran horas y qué parte queda para otros planes?**

**Respuesta: los cinco lugares de la lista del caso, en este orden: compromiso, Bloque 1, Bloque 2, Bloque 3 y horizonte.**

Resuelve que la lista diga, además del orden, qué se promete. El Plan la pide «separada en compromiso, Bloques 1 a 3 del alcance de ampliación y etapas del horizonte» (tarea 4). El compromiso es lo que se entrega y se evalúa con 60 h ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)). Los tres Bloques forman el alcance de ampliación, que «se aborda con las horas que cada practicante cumpla por encima del mínimo, hasta las doscientas que prevé el organismo» (Plan, §2.3): los Bloques 1 y 2 completan la etapa base, y el Bloque 3 la excede; de él, «Lo que se logre se reconoce y lo que no, queda para la Etapa 1» (§2.3). El horizonte son cinco etapas que el Plan deja como propuesta: cada una «no es un compromiso de esta práctica» (Anexo A.5). Dentro de cada lugar también hay un orden. **Qué no es:** una clasificación por importancia. La guía de estudio de Scrum de Lab-Documentos (EJ-N7.2) agrupa las historias con MoSCoW, en cuatro grupos (Must Have, Should Have, Could Have y Won't Have v1), y advierte: «si todo es Must Have, no hay priorización real.» Un grupo dice cuánto importa un ítem, pero no cuál va primero dentro del grupo; la lista del caso dice las dos cosas. Tampoco son los incrementos: hay cinco lugares y tres incrementos, porque el Bloque 3 y el horizonte no tienen incremento propio ([T-N7.5.3](#t-n7-5-3)).

**El orden y sus excepciones.** El orden sigue el valor para el organismo, salvo donde una dependencia obliga: un ítem que necesita otro va después, aunque valga más. En la lista del caso, la geometría de los tramos va primera en el Bloque 1 porque el mapa, la corrección desde QGIS (un programa de mapas de escritorio) y las capas la necesitan, y el Plan la pone como hito a las 68 h. Que ningún ítem dependa de uno de más abajo se comprueba con una orden (parte 4).

El artefacto que deja esta sección, la lista ordenada en cinco lugares, es lo que usa la pregunta siguiente: ¿qué actividad continua le agrega detalle, orden y tamaño a cada ítem hasta que se puede elegir? ([T-N7.5.2](#t-n7-5-2)).

#### 3. Aplicación por escenario

E1 a E7 son los escenarios del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), y C1 a C5, sus contextos ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La lista del caso, 37 ítems en cinco lugares: el entregable de la tarea 4 del Plan | C3: el lugar del ítem es su alcance (compromiso, Bloques 1 y 2, o Bloque 3) |
| E1, E2 | El tramo y el bacheo, de HC-1 a HC-6, son los seis primeros ítems del compromiso | C4: la superficie va dentro de HC-2 y no cambia el orden |
| E3 | La corrección de la geometría desde QGIS y su fecha y autor son los ítems 11 y 12 del Bloque 1, después de la geometría (10) | C3: Bloque 1 |
| E4 | HC-9, levantar el sistema desde cero, va última en el compromiso: sólo prueba algo cuando existe lo que hay que levantar | — |
| E5, E6 · No aplica | Son la extensión opcional `X` del caso; la lista sólo la roza en el horizonte, con la Etapa 5, «Inventario móvil», que es propuesta para otro plan | — |

En C1 hay diferencia. La línea B (este método) ordena todo el trabajo en un Product Backlog. El desarrollo guiado por especificaciones de la línea C, SDD (Spec Kit), parte de una funcionalidad y no trae backlog: un cambio es una spec nueva o revisada, no un ítem nuevo en la lista. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1). Con SDD, cómo se reparte el trabajo está en la guía 8 ([T-N14.1.2](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-1-2)); su relación con Scrum es allí una hipótesis ([T-N14.1.3](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-1-3)).

#### 4. Ejemplos concretos

**EJ-N7.8 (AC).** El Product Backlog del caso: compromiso, Bloques y horizonte. Demuestra la lista que pide la tarea 4 del Plan, ordenada en cinco lugares, con el incremento de cada ítem, lo que le falta y de qué depende. Precondiciones: las historias HC-1 a HC-9 del caso de estudio; para leer «Depende de», las tareas por capa de [U-N7.4](#u-n7-4); para la verificación, una terminal con `awk` y `grep` (Linux, macOS o Git Bash en Windows). Resultado esperado: 37 ítems (9 en el compromiso, 8 en el Bloque 1, 8 en el Bloque 2, 7 en el Bloque 3 y 5 en el horizonte), en orden de lugar y sin ninguna dependencia hacia abajo. Dónde: `Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/`, en este repositorio, con `README.md`, `Backlog-Priorizado.md` y `SALIDA.md`. Es un documento: no se ejecuta, y su `SALIDA.md` registra la verificación del documento contra su lista, con la fecha.

La lista, entera, como está en `Backlog-Priorizado.md`. «Lugar en el backlog» toma uno de cinco valores; «Refinamiento» dice qué le falta al ítem para poder elegirlo en un período ([T-N7.5.2](#t-n7-5-2)). Dos nombres que aparecen en ella: OpenStreetMap, un mapa del mundo libre y abierto, que el mapa web del caso usa de fondo; y KMZ, un archivo comprimido de capas geográficas ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)):

| Orden | Ítem | Lugar en el backlog | Incremento | Refinamiento | Depende de |
| --- | --- | --- | --- | --- | --- |
| 1 | HC-1 · Consultar zonas y rutas | Compromiso | 1.º | Con criterios en el caso | — |
| 2 | HC-2 · Dar de alta un tramo con su superficie | Compromiso | 1.º | Con criterios en el caso | — |
| 3 | HC-3 · Consultar un tramo y los tramos de una ruta | Compromiso | 1.º | Con criterios en el caso | 2 |
| 4 | HC-4 · Modificar un tramo | Compromiso | 1.º | Con criterios en el caso | 2, 3 |
| 5 | HC-5 · Dar de alta un bacheo sobre un tramo | Compromiso | 1.º | Con criterios en el caso | 2 |
| 6 | HC-6 · Modificar un bacheo | Compromiso | 1.º | Con criterios en el caso | 5 |
| 7 | HC-7 · Quien consulta ve todo y no modifica | Compromiso | 1.º | Con criterios en el caso | 2, 5 |
| 8 | HC-8 · Fecha y autor sin suplantación | Compromiso | 1.º | Con criterios en el caso | 2, 4, 5, 6 |
| 9 | HC-9 · Levantar el sistema desde cero en otra computadora | Compromiso | 1.º | Con criterios en el caso | 1 a 8 |
| 10 | Geometría de los tramos | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 2 |
| 11 | Corrección de la geometría desde QGIS, con cuentas individuales | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 12 | Fecha y autor por la vía de QGIS | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 8, 11 |
| 13 | Segundo tipo de elemento: señal horizontal | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 5 |
| 14 | Bajas lógicas | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 2, 5 |
| 15 | Mapa web de consulta sobre OpenStreetMap | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 16 | Sólo lectura desde QGIS y capas publicadas, con la cuenta de consulta | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 10 |
| 17 | Respaldo probado | Bloque 1 | 2.º | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) | 9 |
| 18 | Alta de tramos desde QGIS con ruta y código, su completado y la corrección del código | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 11 |
| 19 | Estado de tramo incompleto | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 18 |
| 20 | Tercer tipo de elemento: señal vertical | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 21 | Cuarto tipo de elemento: banquina | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 22 | Quinto tipo de elemento: alcantarilla | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 23 | Sexto tipo de elemento: defensa | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 13 |
| 24 | Control de tipos del mapa y capas publicadas de los elementos | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 15, 20 |
| 25 | Capa de cruce y archivo KMZ en QGIS, y prueba exploratoria del costo de importar KMZ, en una rama que no se integra, de 4 h como máximo | Bloque 2 | 3.º | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) | 10 |
| 26 | Ficha del tramo en el visualizador | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 15 |
| 27 | Importación de archivos KMZ al sistema (opcional) | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 25 |
| 28 | Alta, modificación y baja de zonas y rutas desde el panel | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 1 |
| 29 | Proyecto de QGIS guardado en la base | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 16 |
| 30 | Pantalla de alta de usuarios | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 7 |
| 31 | Listado de inventario exportable | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 5 |
| 32 | Análisis preliminar de la Etapa 2 | Bloque 3 | — | Objetivo: se vuelve historia si quedan horas | 1 a 25 |
| 33 | Etapa 1 · Inventario web completo | Horizonte | — | Propuesta: la estima el plan siguiente | 10 a 32 |
| 34 | Etapa 2 · Evaluación y priorización | Horizonte | — | Propuesta: la estima el plan siguiente | 33 |
| 35 | Etapa 3 · Planificación anual | Horizonte | — | Propuesta: la estima el plan siguiente | 34 |
| 36 | Etapa 4 · Tipos restantes y consolidación | Horizonte | — | Propuesta: la estima el plan siguiente | 33 |
| 37 | Etapa 5 · Inventario móvil | Horizonte | — | Propuesta: la estima el plan siguiente | 13, 20 a 23, 33 |

Cómo se lee:
- **Arriba, el detalle; abajo, la idea.** Las historias del compromiso traen criterios «dado, cuando, entonces» en el caso. Las de los Bloques 1 y 2 sólo están listadas: el Plan dice que «se listan priorizadas y se completan al empezar cada bloque» (Anexo D.2). La tarea 2 del Plan pide algo más: listarlas «con su título y su criterio principal». EJ-N7.8 trae sólo el título, porque el caso todavía no da esas historias; el criterio principal se completa en el ejercicio de [T-N7.5.2](#t-n7-5-2), parte 4. El Bloque 3 es una lista de objetivos, y el horizonte, una lista de propuestas.
- **Cinco lugares, tres incrementos.** Las columnas «Lugar» e «Incremento» no son la misma: el Bloque 3 y el horizonte van con «—» ([T-N7.5.3](#t-n7-5-3)).
- **Dónde el orden no es por valor.** El documento lo dice ítem por ítem: la geometría (10) va primera en el Bloque 1, porque la necesitan el mapa (15), la corrección desde QGIS (11) y las capas (16); HC-9 (9) va última en el compromiso, porque «Levantar el sistema desde cero sólo prueba algo cuando existe lo que hay que levantar»; la matriz de permisos de la cuenta de consulta se define al empezar el Bloque 1, antes de 16; y el control de tipos del mapa (24) necesita el mapa (15) y más de un tipo cargado (20).
- **Si las horas no alcanzan.** Los tipos de elemento van en el orden del organismo (13 y 20 a 23), y si no se llega, quedan sin abordar «siempre los últimos de la lista —la defensa y después la alcantarilla—, por acta y con aviso al organismo» (Plan, §2.3). En la lista son los ítems 23 y 22: el recorte se lee de abajo hacia arriba.

**Para comprobar la lista.** Desde la raíz de este repositorio, se entra a la carpeta del ejemplo y se corren las cuatro órdenes de su `README.md`:

```bash
cd Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado
```

```bash
# 1. Cada fila de la lista tiene uno de los cinco lugares
awk -F'|' '$2 ~ /^ [0-9]+ $/ {print $4}' Backlog-Priorizado.md | sort | uniq -c
# 2. Los lugares van en orden: ningún ítem queda arriba de uno de un lugar anterior
awk -F'|' '$2 ~ /^ [0-9]+ $/ {gsub(/^ | $/,"",$4); r["Compromiso"]=1; r["Bloque 1"]=2; r["Bloque 2"]=3; r["Bloque 3"]=4; r["Horizonte"]=5; if (!($4 in r)) {print "lugar desconocido en", $2; m=1} else if (r[$4]<u) {print "fuera de orden:", $2, $4; m=1}; u=r[$4]} END {exit m}' Backlog-Priorizado.md && echo "orden: bien"
# 3. Las nueve historias del caso están en la lista, cada una una sola vez
awk -F'|' '$2 ~ /^ [0-9]+ $/' Backlog-Priorizado.md | grep -o 'HC-[0-9]' | sort | uniq -c
# 4. Ninguna dependencia apunta a un ítem de más abajo
awk -F'|' '$2 ~ /^ [0-9]+ $/ {n=$2+0; s=$7; while (match(s, /[0-9]+/)) {d=substr(s,RSTART,RLENGTH)+0; if (d>=n) {print "depende de uno posterior:", n, "->", d; m=1}; s=substr(s,RSTART+RLENGTH)}} END {exit m}' Backlog-Priorizado.md && echo "dependencias: bien"
```

La salida capturada (`SALIDA.md`, 2026-12-09, con GNU Awk 5.2.1 y GNU grep 3.11 en Linux) es ésta, con código de salida 0:

```text
      8  Bloque 1 
      8  Bloque 2 
      7  Bloque 3 
      9  Compromiso 
      5  Horizonte 
orden: bien
      1 HC-1
      1 HC-2
      1 HC-3
      1 HC-4
      1 HC-5
      1 HC-6
      1 HC-7
      1 HC-8
      1 HC-9
dependencias: bien
```

La primera orden cuenta los ítems por lugar; la segunda dice si los lugares van en orden; la tercera, que cada historia del caso está una sola vez; la cuarta, que ninguna dependencia apunta hacia abajo. Con el `awk` de macOS no se corrieron: SIN VERIFICAR.

Lo que la orden 4 no ve: toma como número de ítem cualquier número de la columna «Depende de», también el que está dentro de un texto. Una dependencia escrita «Bloque 3» en la fila 20 pasa como el ítem 3, sin aviso (`SALIDA.md`, falla C), y una escrita sólo con palabras («la geometría») no se controla. Por eso la columna lleva sólo números de fila, y lo que no es un ítem, como los datos iniciales de HC-1 y HC-2, va en el párrafo que el documento pone antes de la lista.

**La falla provocada.** En una copia, fuera del repositorio, la fila 28 (Bloque 3) se movió arriba de la fila 10. La orden 2 dio esto y terminó con código 1:

```text
fuera de orden:  10  Bloque 1
```

En otra copia, HC-5 (fila 5) pasó a depender de «2, 9». La orden 4 dio esto, también con código 1:

```text
depende de uno posterior: 5 -> 9
```

Un ítem que depende de uno de más abajo no se puede hacer en el orden de la lista: la orden lo marca antes de que lo descubra el equipo.

**EJ-N7.2 (E).** La guía de estudio de Scrum de Lab-Documentos. Demuestra un Product Backlog de un dominio ajeno al caso, un sistema de turnos para una clínica, con las historias agrupadas por MoSCoW. Precondiciones: ninguna; se lee. Resultado esperado: en «Paso 3 — Construir el Product Backlog (User Stories + MoSCoW)», la tabla de los cuatro grupos y su regla práctica; en «Ejemplo A — Sistema de turnos para una clínica», un backlog de diez historias (US, de *User Story*, historia de usuario), de US-01 a US-10: cinco Must Have, dos Should Have, dos Could Have y una Won't Have v1. Lo que conviene mirar: la columna «Prioridad» agrupa, y el ejemplo no dice qué decide el orden dentro de un grupo. Dónde: repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, en `82b2fe1`.

**EJ-N7.1 (E, ver [T-N7.1.3](#t-n7-1-3)).** El mapa del recorrido. Esta sección usa tres cosas de él. En el tercio medio, a la derecha, el paso 5, «Se convierten funcionalidades en elementos del backlog», con la frase «el Product Backlog no es un plan completo del proyecto.» y los tipos de ítem que puede tener la lista: Funcional, Técnico, Calidad, Seguridad, Investigación y Bugs (errores). En el tercio inferior, a la derecha, el recuadro que empieza «el Product Backlog está "vivo".», sigue con «después de cada Sprint se incorpora el aprendizaje, aparecen nuevas necesidades, se corrigen prioridades y se refinan historias existentes.» y termina con «el plan queda definido al inicio del proyecto.». Esa última línea contradice todo lo anterior del mismo recuadro, y es la versión mala de la parte 6. Dónde: `02-Mapa-Conceptual/mapa-simple.png`, en este repositorio, revisión `7cbcc15`. Los ejemplos del mapa son de un dominio ajeno al caso, que esta guía no copia.

#### 5. Preguntas guía

- ¿Qué entra al compromiso, y por qué HC-9 va última?
  *Pista:* las filas 1 a 9 de la lista y la viñeta «Dónde el orden no es por valor» de la parte 4.
- El tutor de la entidad quiere ver el mapa cuanto antes y propone subir «Mapa web de consulta sobre OpenStreetMap» (15) arriba de «Geometría de los tramos» (10). ¿Qué le respondés, y cómo lo mostrás sin discutir?
  *Pista:* la columna «Depende de» de la fila 15, el párrafo «El orden y sus excepciones» de la parte 2 y la orden 4 de la parte 4.
- Te pasan un backlog de treinta historias, todas Must Have. ¿Qué le falta para ser una lista ordenada, y qué le pedirías al equipo?
  *Pista:* el «qué no es» del segundo bloque de la parte 2 y la regla práctica de EJ-N7.2.
- Si al cerrar el Bloque 2 sobran horas, ¿de dónde sale el trabajo siguiente, y qué pasa con lo que no se llegue a hacer?
  *Pista:* la cita del Plan, §2.3, en el segundo bloque de la parte 2, y las filas 26 a 33.
- ¿Cuándo no aplica? Cuando el trabajo es uno solo, de alcance cerrado, y nada de lo que se aprenda lo va a cambiar: no hay nada que ordenar ni que emerja. Es criterio de esta guía.
  *Pista:* qué quiere decir «emergente» en el primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «el plan queda definido al inicio del proyecto.» (la última línea del recuadro del mapa, EJ-N7.1) | «an emergent, ordered list of what is needed to improve the product»: un ítem del Bloque 3 que no se alcanza baja a la Etapa 1 |
| Treinta historias marcadas Must Have | Los mismos ítems numerados del 1 al 30, cada uno en uno de los cinco lugares |
| Ítems que son capas: «Base de datos», «API», «Pantallas» | Ítems que son historias, cada una una porción vertical ([T-N7.4.3](#t-n7-4-3)): «HC-2 · Dar de alta un tramo con su superficie» |
| HC-5 depende de un ítem que está más abajo | Ninguna dependencia apunta hacia abajo, y una orden lo comprueba |
| Todos los ítems con el mismo detalle, o ninguno con detalle | Arriba, criterios completos; en los Bloques 1 y 2, título y criterio principal (tarea 2 del Plan); en el horizonte, una propuesta |

**Antipatrones.** Escribir el backlog una vez y no volver a tocarlo; no marcar dónde termina el compromiso y mezclar lo prometido con lo deseable; ordenar sólo por valor sin mirar lo que cada ítem necesita; detallar ítems del horizonte que quizás nunca se hagan; tener dos listas, una en una planilla y otra en el tablero de incidencias, que se contradicen.

**Puntos clave.**
- El Product Backlog es una sola lista, ordenada y emergente.
- En el caso tiene cinco lugares: compromiso, Bloques 1, 2 y 3, y horizonte.
- El orden sigue el valor, salvo cuando una dependencia obliga.
- No es el plan completo del proyecto: cambia con lo que se aprende.

#### 7. Anexo

Cada ítem de la lista que es una historia se escribe con la plantilla de la guía, `Plantilla-Historia-De-Usuario.md`, que se presenta en [T-N7.3.3](#t-n7-3-3). Este tema completa su campo «Lugar en el backlog». Las columnas de la lista, comentadas:

| Columna | Pregunta que la completa |
| --- | --- |
| Orden | ¿Qué ítem va inmediatamente arriba de éste, y por qué ése? |
| Ítem | ¿Qué historia es, con su id, o qué objetivo que todavía no es historia? |
| Lugar en el backlog | ¿Compromiso, Bloque 1, 2 o 3, u horizonte? (el campo de la plantilla) |
| Incremento | ¿En qué versión demostrable entra? ([T-N7.5.3](#t-n7-5-3)) |
| Refinamiento | ¿Qué falta para poder elegirlo en un período? ([T-N7.5.2](#t-n7-5-2)) |
| Depende de | ¿Qué ítem de más arriba tiene que estar hecho antes? |

**Lista de verificación.**
- [ ] Cada ítem tiene orden, lugar, incremento, refinamiento y dependencias.
- [ ] Los lugares son cinco y van en orden: compromiso, Bloque 1, Bloque 2, Bloque 3 y horizonte (orden 2).
- [ ] El compromiso es el 1.º incremento; los Bloques 1 y 2, el 2.º y el 3.º; el Bloque 3 y el horizonte no tienen incremento.
- [ ] Las historias del compromiso traen sus criterios; las de los Bloques 1 y 2, al menos título y criterio principal (tarea 2 del Plan).
- [ ] Ninguna dependencia apunta hacia abajo (orden 4).
- [ ] Los tipos de elemento siguen el orden del organismo, y el recorte se lee de abajo hacia arriba.

**Fuentes.**
- *The Scrum Guide*, Ken Schwaber y Jeff Sutherland, noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09.
- La guía de estudio de Scrum del repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, en `82b2fe1` (EJ-N7.2).
- En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/` (EJ-N7.8); `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1); `01-Marco-De-Referencia/Marco-De-Referencia.md`, §2, §3, §4 y §9; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2.

<a id="t-n7-5-2"></a>
### T-N7.5.2 Refinamiento

Marca PPS: esencial (el refinamiento) · opcional (la definición de listo) · Escenarios: E7 · Ejemplos: EJ-N7.2 (E, ver [T-N7.5.1](#t-n7-5-1)), EJ-N7.8 (AC, ver [T-N7.5.1](#t-n7-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es refinar un ítem, por qué es una actividad continua y no un paso al final del período, y cuándo un ítem está en condiciones de elegirse.

**Qué se necesita.** La lista ordenada de [T-N7.5.1](#t-n7-5-1).

En la lista del caso, nueve ítems traen criterios completos y veintiocho no: de los Bloques para abajo hay títulos, objetivos y propuestas. Eso no es un descuido. Detallar hoy un ítem que se va a hacer dentro de ochenta horas es trabajo que puede tirarse, porque para entonces se habrá aprendido algo que lo cambia. Lo que lleva un ítem de «sólo listado» a «se puede elegir» es el refinamiento: el equipo lo parte, le escribe criterios y lo estima, poco antes de necesitarlo. El Plan de Trabajo le pone horas: la preparación de cada Bloque. Esta sección muestra cómo se refina un ítem del caso y qué lugar tiene la definición de listo, que muchos equipos usan y la Scrum Guide no nombra.

#### 2. Definición

Un término de apoyo. El **tamaño** de un ítem es cuánto trabajo pide. En este proyecto se expresa en horas, porque el Plan cuenta en horas acumuladas ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)); expresarlo así y no en puntos es criterio de esta guía.

**¿Qué actividad continua agrega detalle, orden y tamaño a los ítems hasta que se pueden elegir?**

**Respuesta: el refinamiento del Product Backlog.**

Resuelve que los ítems de arriba estén listos cuando se los necesita, sin detallar de antemano los de abajo. La Scrum Guide lo define así: «Product Backlog refinement is the act of breaking down and further defining Product Backlog items into smaller more precise items. This is an ongoing activity to add details, such as a description, order, and size.» Es decir: partir los ítems y definirlos mejor, en ítems más chicos y precisos, como una actividad continua que les agrega descripción, orden y tamaño (traducción de esta guía). Y aclara quién estima: «The Developers who will be doing the work are responsible for the sizing.», los que van a hacer el trabajo. En el Plan, el refinamiento tiene horas propias. La tarea 2 dice: «Las historias del compromiso se redactan completas; las de los bloques de ampliación se listan priorizadas, con su título y su criterio principal, y se completan al empezar cada bloque». Cada bloque empieza con cuatro horas de preparación, para «completar sus historias, ajustar el diseño» (§7). El Plan lo justifica con la Scrum Guide, que cita en su bibliografía: es lo que «corresponde a un plan incremental» (Anexo D.2). **Qué no es:** un evento al final del período. El mapa del recorrido pone «Backlog Refinement» como el último paso, después de «Sprint Retrospective» (EJ-N7.1); la Scrum Guide dice que es «an ongoing activity», y no lo cuenta entre sus eventos, que son cinco: el Sprint, el Sprint Planning, el Daily Scrum, la Sprint Review y la Sprint Retrospective. Tampoco es reescribir toda la lista: se refina lo que se va a elegir pronto.

**¿Cuándo está un ítem en condiciones de entrar a un período?**

**Respuesta: cuando el equipo puede terminarlo dentro de un período; la Scrum Guide dice que entonces está «ready for selection», listo para elegirse.**

Resuelve que el período no empiece con trabajo que nadie entiende. La Scrum Guide lo dice así: «Product Backlog items that can be Done by the Scrum Team within one Sprint are deemed ready for selection in a Sprint Planning event. They usually acquire this degree of transparency after refining activities.» Es decir: un ítem que el equipo puede terminar dentro de un Sprint se considera listo para elegirse en el Sprint Planning, y suele llegar a ese punto después del refinamiento (traducción de esta guía). Algunos equipos escriben esa condición como una lista de control, la **definición de listo** (*Definition of Ready*, DoR). La Scrum Guide no la nombra: en su versión web, el texto exacto «Definition of Ready» aparece 0 veces, y «ready for selection», 1 (búsqueda en el código HTML de esa página; no se revisaron traducciones ni otras ediciones). Para la PPS es opcional: así la marca la ficha de esta unidad en el temario. EJ-N7.2 trae una, con la regla «Si una historia no cumple el DoR, no entra al Sprint Planning.». **Qué no es:** la definición de terminado. La misma guía de Lab-Documentos lo resume: «DoR = condiciones para *empezar* a construir. DoD = condiciones para *terminar* de construir.» La de terminado es obligatoria y la enseña [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3); la de listo, si se usa, es un acuerdo del equipo.

El artefacto que deja esta sección, un ítem refinado (con su descripción, sus criterios, su tamaño y sus dependencias), es lo que se elige para un período ([U-N7.6](#u-n7-6)) y lo que, una vez hecho, entra o no al incremento, que es la pregunta siguiente: ¿qué versión demostrable sale de este período? ([T-N7.5.3](#t-n7-5-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La columna «Refinamiento» de la lista del caso dice qué le falta a cada ítem y cuándo se completa | C3: el compromiso se refina en la tarea 2; el Bloque 1, en su preparación (61 a 64 h); el Bloque 2, en la suya (93 a 96 h); el Bloque 3 se vuelve historia si quedan horas; el horizonte no se estima: sus etapas no llevan «dotación ni duración» (Anexo A.5) |
| E1, E2 | HC-1 a HC-6 ya están refinadas: el caso trae sus criterios | C4: los valores del catálogo de superficie que usa HC-2 están en el caso, §5.2 |
| E3 | La corrección de la geometría desde QGIS (11) se refina en la preparación del Bloque 1, junto con la matriz de permisos de la cuenta de técnico | C3: Bloque 1 |
| E4 | HC-9 ya está refinada: su criterio pide levantar el sistema en otra computadora y repetir HC-1 a HC-4 | — |
| E5, E6 · No aplica | Son la extensión opcional `X`: no hay ítem que refinar en la lista de la tarea 4 | — |

En C1 hay diferencia. La línea B aclara las dudas de un ítem refinándolo, antes de elegirlo para un período. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1), que pone el refinamiento junto al paso de SDD (Spec Kit) que aclara las dudas de una spec, como analogía y no como equivalencia.

#### 4. Ejemplos concretos

**EJ-N7.8 (AC, ver [T-N7.5.1](#t-n7-5-1)).** Lo que usa esta sección es su columna «Refinamiento». Tiene un valor por lugar, y se lee de arriba abajo como una escalera de detalle:

| Filas | Lugar | «Refinamiento», literal |
| --- | --- | --- |
| 1 a 9 | Compromiso | Con criterios en el caso |
| 10 a 17 | Bloque 1 | Sólo listado: se completa en la preparación del Bloque 1 (61 a 64 h) |
| 18 a 25 | Bloque 2 | Sólo listado: se completa en la preparación del Bloque 2 (93 a 96 h) |
| 26 a 32 | Bloque 3 | Objetivo: se vuelve historia si quedan horas |
| 33 a 37 | Horizonte | Propuesta: la estima el plan siguiente |

El documento avisa algo más: la tarea 2 pide listar las historias de los Bloques «con su título y su criterio principal», y el ejemplo da sólo el título, porque el caso de estudio todavía no trae esas historias. Escribir el criterio principal de cada una queda como ejercicio.

**El paso del caso: refinar el ítem 15** (ILUSTRATIVO: la historia y su criterio son redacción de esta guía; el caso no da las historias de los Bloques). Así queda el ítem «Mapa web de consulta sobre OpenStreetMap» después de llevarlo al punto que pide la tarea 2, título y criterio principal:

```markdown
Ítem 15 · Bloque 1 · 2.º incremento · Depende de: 10

Título: Ver los tramos de una ruta sobre el mapa
Como persona de consulta, quiero ver los tramos de una ruta dibujados
sobre un mapa de OpenStreetMap, para ubicarlos en el camino.

Criterio principal:
- Dado un tramo de la ruta RN9999 con su geometría integrada,
  cuando abro el mapa de esa ruta,
  entonces veo el tramo dibujado sobre el mapa base.

Falta, para elegirlo en un período: los demás criterios y el tamaño en horas.
Se completa en la preparación del Bloque 1 (61 a 64 h).
```

Qué cambió: el ítem ya dice quién lo usa, para qué y cómo se comprueba lo principal, y su dependencia (10, la geometría) queda a la vista en el criterio. Qué le falta: el resto de los criterios y el tamaño, que estiman en la preparación del Bloque 1 quienes lo van a hacer. El tramo `RN9999` es un dato del [Caso de estudio, §3.1](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-datos-ejemplo), ILUSTRATIVO como todos los del caso.

**EJ-N7.2 (E, ver [T-N7.5.1](#t-n7-5-1)).** Lo que usa esta sección: el «Paso 4 — Definir el DoR y el DoD», con sus dos listas y la «Diferencia clave»; y, en el «Ejemplo A — Sistema de turnos para una clínica», la nota que dice cuándo se escriben los criterios: «Los criterios de aceptación se elaboran durante el refinamiento, antes de que la US entre al sprint.». La lista de DoR del ejemplo pide, entre otros puntos, que la historia tenga criterios escritos, que esté «estimada en Story Points por el equipo» (los Story Points son una unidad relativa de esfuerzo) y que sus dependencias técnicas estén identificadas.

#### 5. Preguntas guía

- ¿Qué le falta al ítem 11 para poder elegirlo en un período, y cuándo se completa según el Plan?
  *Pista:* la columna «Refinamiento» de la fila 11 y la cita de la tarea 2 en el primer bloque de la parte 2.
- Un compañero propone una reunión de refinamiento después de la Retrospective, como en el mapa. ¿Qué le contestás con la Scrum Guide?
  *Pista:* el «qué no es» del primer bloque de la parte 2.
- ¿Conviene usar en el caso la DoR de EJ-N7.2 tal como está? ¿Qué punto no encaja con un plan que cuenta en horas?
  *Pista:* el término de apoyo «tamaño» de la parte 2, la lista de EJ-N7.2 en la parte 4 y la DoR comentada de la parte 7.
- Refiná el ítem 10, «Geometría de los tramos», hasta el punto que pide la tarea 2. ¿De qué historia del compromiso tomás la forma?
  *Pista:* el ítem 15 refinado de la parte 4 y la fila 2 de la lista de [T-N7.5.1](#t-n7-5-1).
- ¿Cuándo no aplica? El refinamiento, a un ítem que nadie va a elegir pronto, como los del horizonte: detallarlo hoy es trabajo que puede tirarse. La definición de listo, cuando el equipo es chico y refina el ítem con quien lo va a hacer: la conversación alcanza. Las dos cosas son criterio de esta guía.
  *Pista:* la fila E7 de la parte 3, para el horizonte; y la marca opcional del segundo bloque de la parte 2.

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «Backlog Refinement» como el último paso, después de la Retrospective (EJ-N7.1) | El ítem se refina cuando hace falta, y siempre antes de elegirlo para un período |
| Las 37 filas con criterios completos desde el primer día | Criterios completos arriba; título y criterio principal en los Bloques; nada más abajo |
| «Mapa» como ítem del Bloque 1 al empezar el bloque | «Ver los tramos de una ruta sobre el mapa», con rol, para qué y criterio principal |
| El tamaño lo pone quien ordena la lista | El tamaño lo estiman quienes van a hacer el trabajo |
| La DoR como trámite que frena todo ítem | La DoR, si se usa, como una lista corta que el equipo acordó |

**Antipatrones.** Esperar al Planning para leer por primera vez un ítem; refinar todo de una vez y no volver a tocarlo; confundir la definición de listo con la de terminado; estimar en puntos cuando el proyecto se planifica en horas, sin decir cómo se pasa de una medida a la otra.

**Puntos clave.**
- Refinar es partir un ítem, darle criterios y estimarlo, poco antes de necesitarlo.
- Es una actividad continua, no un evento: la Scrum Guide no lo cuenta entre sus cinco eventos.
- En el Plan, cada Bloque empieza con cuatro horas para completar sus historias.
- La definición de listo es opcional; la de terminado, no.

#### 7. Anexo

Este tema completa el campo «Refinamiento» de `Plantilla-Historia-De-Usuario.md` (se presenta en [T-N7.3.3](#t-n7-3-3)), con su pregunta: «¿Qué falta para poder elegirla en un período?». Y comenta una definición de listo para el caso, opcional, que es criterio de esta guía (sale de la DoR de EJ-N7.2, sin los puntos que no encajan con un plan por horas):

| Punto de la definición de listo | Pregunta que lo completa |
| --- | --- |
| Criterios escritos | ¿Tiene sus criterios «dado, cuando, entonces», y un compañero podría comprobarlos? |
| Tamaño en horas | ¿Lo estimaron quienes lo van a hacer, y cabe en el período? |
| Dependencias | ¿Está hecho todo lo de más arriba que necesita? |
| Lugar | ¿Está en el lugar del backlog que se está haciendo (compromiso o el Bloque en curso)? |

De la DoR de EJ-N7.2 quedan afuera los Story Points, porque el Plan cuenta en horas, y los wireframes (bocetos de pantalla). Lo segundo es criterio de esta guía, con una razón propia: en el caso, una historia se empieza por la regla de negocio y la interfaz de programación, y la pantalla llega al final (punto 3 del terminado, [T-N7.5.3](#t-n7-5-3)), así que el boceto no hace falta para empezar. Un equipo que diseñe la pantalla antes puede sumar el punto «wireframe, si el ítem tiene pantalla».

**Lista de verificación.**
- [ ] Cada ítem del compromiso tiene sus criterios antes de elegirse.
- [ ] Cada ítem de los Bloques 1 y 2 tiene, al menos, título y criterio principal.
- [ ] El tamaño lo estimó quien va a hacer el trabajo.
- [ ] El refinamiento de cada Bloque está en su preparación, no al final del período anterior.

**Fuentes.** Las de [T-N7.5.1](#t-n7-5-1): la Scrum Guide; la guía de estudio de Scrum de [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), en `82b2fe1` (EJ-N7.2); `Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/` (EJ-N7.8) y `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1), en este repositorio; y el `Caso-De-Estudio.md`, §3.1 y §5.2.

<a id="t-n7-5-3"></a>
### T-N7.5.3 Incremento y terminado

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.6 (AC, paso «Incremento»), EJ-N7.8 (AC, ver [T-N7.5.1](#t-n7-5-1)), EJ-N5.9 (AC, guía 2: ver [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es un incremento, cuándo una historia entra en él, y cuáles son los tres incrementos del caso y qué se muestra en cada uno.

**Qué se necesita.** La lista de [T-N7.5.1](#t-n7-5-1). Los seis puntos de la definición de terminado los enseña la guía 2 ([T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)); aquí van en una tabla, para usarlos.

Al final de un período hay que mostrar algo. La tentación es mostrar lo que se avanzó: tareas hechas, pantallas a medio conectar, una base que «ya casi» anda. Scrum pide otra cosa: mostrar una versión del producto que se pueda usar, hecha sólo con lo que cumple la definición de terminado. Eso es el incremento. El Plan de Trabajo reparte la lista del caso en tres incrementos, y cada uno se muestra en un Encuentro. Esta sección enseña a decir qué entra y qué no, con la regla que lo decide.

#### 2. Definición

**¿Qué versión demostrable sale de este período?**

**Respuesta: el incremento: lo hecho que cumple la definición de terminado, sumado a todo lo anterior y en condiciones de usarse.**

Resuelve qué se muestra y qué se puede entregar. La Scrum Guide lo define así: «An Increment is a concrete stepping stone toward the Product Goal. Each Increment is additive to all prior Increments and thoroughly verified, ensuring that all Increments work together. In order to provide value, the Increment must be usable.» Es decir: un paso concreto hacia el Product Goal, que se suma a todos los anteriores, verificado a fondo para que todos funcionen juntos, y que tiene que poder usarse (traducción de esta guía). El Plan de Trabajo lo define con la misma fuente: «Versión del sistema demostrable al cierre de un período de desarrollo» (glosario del Plan). **Qué no es:** la suma de las tareas hechas. La Scrum Guide lo dice sin rodeos: «Work cannot be considered part of an Increment unless it meets the Definition of Done.» Una historia con todas sus tareas por capa terminadas, pero sin revisar ni integrar, no es parte del incremento. Tampoco son las etapas I0 a I7 del caso: los tres incrementos del Plan «no son I0 a I7: el compromiso abarca I0 a I5, y los Bloques 1 y 2 son I6 e I7» ([Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)). Y tampoco es un hito: a las 68 h el Plan pone uno, «geometría de tramos y elementos integrada», que se comprueba pero no es una versión que se muestre; el incremento de ese Bloque se demuestra a las 92 h ([T-N7.7.1](#t-n7-7-1)).

**El terminado, en pocas líneas.** La definición de terminado es la de [Cómo leer esta guía, 0.5](#g3-como-leer-5): en este proyecto, los seis puntos del Plan (Anexo B), que están en la parte 4 y que enseña [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3). La Scrum Guide la ata al incremento: «The moment a Product Backlog item meets the Definition of Done, an Increment is born.» Y dice qué pasa con lo que no la cumple: «it cannot be released or even presented at the Sprint Review. Instead, it returns to the Product Backlog for future consideration.» Es decir, no se entrega ni se presenta en la revisión del período, y vuelve al Product Backlog (traducción de esta guía).

**¿Cuántas versiones demostrables promete el Plan para el caso, y qué trae cada una?**

**Respuesta: tres: la del compromiso, sin datos espaciales; la del Bloque 1; y la del Bloque 2.**

Resuelve qué se muestra en cada Encuentro. El Plan reparte la lista en «tres incrementos —el primero, sin datos espaciales, es el del compromiso; el segundo y el tercero son los Bloques 1 y 2—» (tarea 4). El primero se muestra en el Encuentro 3, a las 51 h; el segundo, en el Encuentro de ampliación 1, a las 92 h; el tercero, en el de ampliación 2, a las 128 h (parte 4). **Qué no es:** los cinco lugares de la lista. El Bloque 3 y el horizonte no tienen incremento propio: lo que se logre del Bloque 3 «se reconoce y lo que no, queda para la Etapa 1» (§2.3), y el horizonte es de otros planes ([T-N7.5.1](#t-n7-5-1)). Leer cada incremento del Plan como un *Increment* de la Scrum Guide es una analogía parcial, y es criterio de esta guía: para la Scrum Guide, cada ítem que cumple el terminado ya hace nacer un incremento, y puede haber varios en un mismo Sprint; lo que el Plan llama «1.º incremento» es la suma que se muestra en el Encuentro 3, al cabo de varios períodos.

El artefacto que deja esta sección, la lista de qué historias entran al incremento y cuáles vuelven al backlog, es lo que se revisa en el Encuentro, que es la pregunta de [T-N7.6.5](#t-n7-6-5): ¿qué resultado dio el período y qué se adapta?

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La tabla de los tres incrementos: qué se muestra, en qué Encuentro y a cuántas horas | C3: el compromiso es el 1.º incremento; los Bloques 1 y 2, el 2.º y el 3.º; el Bloque 3, ninguno |
| E1, E2 | El tramo y el bacheo entran al 1.º incremento sólo cuando cada historia cumple los seis puntos; el Plan los integra a las 39 h y a las 45 h, antes del Encuentro 3 | C4: el tramo se muestra con su superficie |
| E3 | La edición desde QGIS con fecha y autor entra al 2.º incremento | C3: Bloque 1. El punto 5 del terminado vale también para lo que se escribe desde QGIS |
| E4 | El punto 4 del terminado pide que el sistema completo levante con contenedores desde cero: cada historia lo cumple, y HC-9 lo demuestra en otra computadora | — |
| E5, E6 · No aplica | Son la extensión opcional `X`: no entran en ninguno de los tres incrementos | — |

En C1 no cambia el terminado: es uno de los ejes que quedan fijos en las dos líneas, junto con el esqueleto, el entorno, el contrato de la API y los datos sintéticos ([Marco de referencia, §7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Lo que cambia es el camino hasta él. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.6 (AC, paso «Incremento»).** El descenso vial de la línea B, del problema al compromiso validado, que se describe entero en [T-N7.2.1](#t-n7-2-1). Lo que usa esta sección es su paso 14. Demuestra la regla del incremento sobre la porción E1 → E2: una historia entra sólo cuando cumple los seis puntos del terminado. Precondiciones: el marco y las historias HC-1 a HC-9 del caso. Resultado esperado: saber, para cada historia, qué puntos hay que revisar antes de contarla dentro del incremento. Dónde: `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/Descenso-Vial.md`, «Paso 14 · Incremento», en este repositorio, con su `SALIDA.md`. La tabla del paso, con los seis puntos del Plan (Anexo B) por su nombre corto; el texto entero lo cita [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3):

| Punto del terminado (Plan, Anexo B) | ¿Se cumple? |
| --- | --- |
| 1. Criterios, demostrados ante un compañero | Se completa al demostrarla |
| 2. Regla en aplicación, con unitarias | Se completa al construirla |
| 3. API con prueba de integración; después, la pantalla | Se completa al construirla |
| 4. Revisada, integrada y levantada desde cero | Se completa al integrarla |
| 5. Fecha y autor en toda escritura | Se completa al construirla |
| 6. Documentación y registro de avance | Se completa al cerrarla |

En el punto 3, PostgreSQL es la base de datos del caso, y PostGIS, su extensión para datos geográficos. La columna de la derecha la llena el equipo, historia por historia. El ejemplo no la llena, porque la llenaría una porción construida: no se predice el estado de una historia que no se construyó.

**EJ-N7.8 (AC, ver [T-N7.5.1](#t-n7-5-1)).** Lo que usa esta sección es su tabla «Qué demuestra cada incremento». Las horas son acumuladas por practicante (Plan, §7):

| Incremento | Ítems | Se demuestra en | Qué se ve |
| --- | --- | --- | --- |
| 1.º | 1 a 9 (compromiso) | Encuentro 3, a las 51 h; HC-9, en el Encuentro 4, a las 60 h ([T-N7.6.1](#t-n7-6-1)) | «compromiso demostrado y validado por el tutor de la entidad (consulta de zonas y rutas; alta, modificación y consulta del tramo y del bacheo o daño de pavimento, sin geometría; un usuario de consulta no puede modificar; fecha y autor registrados desde la aplicación)» |
| 2.º | 10 a 17 (Bloque 1) | Encuentro de ampliación 1, a las 92 h | Bajas lógicas, señal horizontal, mapa, respaldo, edición desde QGIS con fecha y autor, y la cuenta de consulta con su prueba de acceso |
| 3.º | 18 a 25 (Bloque 2) | Encuentro de ampliación 2, a las 128 h (porción C: 132 h) | Los tipos tercero a sexto, el control de tipos del mapa, las capas publicadas de los elementos, el alta de tramos desde QGIS con ruta y código, su completado y la corrección del código, la capa de cruce y el archivo KMZ en QGIS, y el informe de la prueba exploratoria |

La fila del 1.º cita el Plan; las del 2.º y el 3.º lo siguen casi palabra por palabra. El Plan, §7, da el 3.º así: «tercer incremento demostrado (tipos tercero a sexto —señal vertical, banquina, alcantarilla y defensa—; control de tipos del mapa; capas publicadas de los elementos; alta de tramos desde QGIS con ruta y código, su completado y la corrección de código desde QGIS; capa de cruce y archivo KMZ en QGIS; informe de la prueba exploratoria)».

En la fila del 3.º, «C» es el practicante del perfil C (acceso y trazabilidad; [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), que en el Plan tiene horas propias en ese bloque; no es la línea C. Con el 2.º y el 3.º incremento y su aceptación, a las 136 h (C: 140 h), la etapa base queda completa.

**EJ-N5.9 (AC, guía 2: ver [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)).** Los seis puntos aplicados a dos historias, con la evidencia que hay en el repositorio. Demuestra la evaluación de esta unidad, «los seis puntos sobre un ítem», hecha de verdad sobre HC-2 (el alta del tramo) y HC-5 (el alta del bacheo). Precondiciones: la matriz criterio → caso y la corrida de aceptación de la guía 2. Resultado: su `Definicion-De-Terminado.md` concluye que «Las dos historias quedan **aceptadas** y **no terminadas**»: qué falta, punto por punto, está en [8.4](#g3-pruebas-4). Por la regla de la parte 2, en ese paso del ejemplo ninguna de las dos entra todavía al incremento. Dónde: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Definicion-De-Terminado.md`, en este repositorio, en `00047e9`.

#### 5. Preguntas guía

- Una historia tiene sus tareas por capa hechas y sus pruebas unitarias en verde, pero nadie la revisó ni la integró a la rama principal. ¿Entra al incremento?
  *Pista:* el «qué no es» del primer bloque de la parte 2 y el punto 4 de la tabla de EJ-N7.6.
- ¿Qué se muestra en el Encuentro 3, y qué no?
  *Pista:* la fila del 1.º incremento en la tabla de EJ-N7.8 y el segundo bloque de la parte 2.
- En el Encuentro 3, una historia cumple todo salvo el punto 5. ¿Qué pasa con ella, y dónde queda?
  *Pista:* la segunda cita de la Scrum Guide en «El terminado, en pocas líneas».
- ¿Por qué el Bloque 3 no tiene incremento propio?
  *Pista:* el «qué no es» del segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el período no termina en una versión del sistema. En el Plan, los Encuentros 1 y 2 cierran con documentos, el catálogo validado y el diseño, y no con un incremento: el primero se muestra en el Encuentro 3.
  *Pista:* las columnas «Se demuestra en» de la tabla de EJ-N7.8 y el cronograma de [T-N7.7.2](#t-n7-7-2).

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «El 1.º incremento está: hicimos todas las tareas» | «Entran al 1.º incremento las historias que cumplen los seis puntos; las demás vuelven al backlog» |
| Mostrar en el Encuentro una pantalla sin su prueba de integración | Mostrar sólo lo que cumple el terminado: la pantalla, recién después de la prueba (punto 3) |
| «El 2.º incremento es I2» | «El 2.º incremento del Plan es el Bloque 1; I2 es la porción A del caso, el tramo» |
| Una tabla de terminado con «sí» en cada punto, sin evidencia | Cada punto con la evidencia que lo muestra, o «No se puede mostrar desde el repo», como en EJ-N5.9 |

**Antipatrones.** Contar como hecho lo que está «casi»; bajar el terminado para llegar al Encuentro; mostrar trabajo sin integrar «para que se vea el avance»; confundir los tres incrementos del Plan con las etapas I0 a I7 del caso.

**Puntos clave.**
- El incremento es lo hecho que cumple el terminado, sumado a lo anterior y usable.
- Una historia que no cumple el terminado no se presenta: vuelve al Product Backlog.
- El caso tiene tres incrementos: el compromiso (51 h), el Bloque 1 (92 h) y el Bloque 2 (128 h).
- La definición de terminado es de la guía 2 ([T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)); aquí se usa.

#### 7. Anexo

El artefacto es la tabla del paso 14 de EJ-N7.6, con una columna de evidencia: una fila por punto del terminado, para cada historia. Se comenta aquí:

| Campo | Pregunta que lo completa |
| --- | --- |
| Historia | ¿Qué historia, con su id, se está por contar dentro del incremento? |
| Punto 1 a 6 | ¿Lo cumple? Sí, no o parcial |
| Evidencia | ¿Qué se puede mostrar desde el repositorio para sostenerlo: una salida, un archivo, una revisión? Si no hay, se dice |
| Incremento | ¿Entra al incremento? Sólo si cumple los seis |
| Si no entra | ¿Qué le falta, y en qué lugar del backlog queda? |

El campo «Estado frente al terminado» de `Plantilla-Historia-De-Usuario.md` se completa en el capítulo 8 de esta guía ([Las pruebas en la línea tradicional, 8.4](#g3-pruebas-4)).

**Lista de verificación.**
- [ ] Cada historia que se cuenta dentro del incremento tiene los seis puntos revisados, con su evidencia.
- [ ] Lo que no cumple algún punto está de vuelta en el Product Backlog, con lo que le falta.
- [ ] El incremento que se muestra se nombra por su número del Plan (1.º, 2.º o 3.º), no por una etapa I0 a I7.
- [ ] El Bloque 3 y el horizonte no figuran como incremento.

**Fuentes.** Las de [T-N7.5.1](#t-n7-5-1) (la Scrum Guide y EJ-N7.8), más: `Ejemplos/03-Tradicional/EJ-N7.6-Descenso-Vial/` (EJ-N7.6) y `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/` (EJ-N5.9), en este repositorio; y `01-Marco-De-Referencia/Marco-De-Referencia.md`, §1, §4 y §7.

<a id="u-n7-7"></a>
## U-N7.7 Hitos, dependencias y riesgos por horas

Marca PPS: esencial

**Qué es.** El compromiso de la práctica no tiene calendario. El Plan de Trabajo de la PPS (la práctica profesional supervisada) fija sus puntos de control en horas trabajadas por cada practicante, y los tres pueden ir a ritmos distintos. Esta unidad enseña tres cosas: ubicar la propia porción en esas horas, separar los puntos de control (los hitos) del trabajo, y escribir qué tiene que pasar antes para avanzar y qué lo puede impedir. El hito no es un concepto de Scrum: viene de la dirección de proyectos ([T-N7.1.1](#t-n7-1-1)), y la parte 2 de [T-N7.7.1](#t-n7-7-1) muestra que la Scrum Guide no lo nombra.

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan (A, B o C; [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que arma el plan de su porción en la tarea 4 del Plan, «Plan de desarrollo incremental». El entregable de esa tarea incluye el «plan de tres incrementos con el orden de integración» y la «tabla de riesgos» (Plan de Trabajo, §4, tarea 4). También le sirve a quien después lo sigue, sesión por sesión. La unidad trabaja en el escenario E7, del problema a las tareas del equipo, sobre la porción del bacheo (E2), que depende de la del tramo (E1). E1 a E7 son los escenarios del marco, y C1 a C5, sus contextos ([Marco de referencia, §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)).

**Qué deja.** El plan por horas de una porción, dibujado como un `gantt` (un diagrama de barras sobre un eje de tiempo) en mermaid (un lenguaje que escribe diagramas como texto; los dos se explican en la parte 2 de [T-N7.7.2](#t-n7-7-2)): los cuatro Encuentros y los contrastes como hitos sin duración, las dependencias escritas con `after` y una tabla de riesgos con el hito donde se mira cada uno. Y el mismo plan redibujado al cierre de una sesión, con su registro de avance. Se comprueba con el punto 6 de la definición de terminado del Plan, «Su documentación y el registro de avance están actualizados» (Plan de Trabajo, Anexo B), y con la pregunta de identificación de [T-N7.7.1](#t-n7-7-1): ¿qué de este plan es un hito y qué es una tarea?

**Qué hay que saber antes.**
- [U-N7.5](#u-n7-5) (esta guía, «Backlog, priorización e incrementos»): el compromiso, el incremento y la definición de terminado ([T-N7.5.3](#t-n7-5-3)).
- «Encuentro», «período», «porción» y «tarea n del Plan», como los define el glosario del caso ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).
- Abrir un archivo Markdown en un visor que dibuje diagramas mermaid, como la vista de archivos de GitHub: se da por sabido. Lo que hace falta de mermaid se explica aquí.

**Ejemplo base: EJ-N7.10 (AC).** Lo usan las tres secciones, y cada una lo nombra por su id.
- *Qué demuestra:* el plan de la porción B, el alta del bacheo (la historia HC-5 del [Caso de estudio, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)), dentro del compromiso de 60 horas. Trae un `gantt` en horas acumuladas, los hitos, las dependencias y los riesgos en tablas, y un seguimiento a las 41 horas con el plan redibujado y el registro de avance. Un contraejemplo repite el plan con tres errores.
- *Precondiciones:* [U-N7.5](#u-n7-5); las porciones y los escenarios E1, E2 y E7 del marco.
- *Resultado esperado:* el documento tiene siete secciones y dos `gantt`. Las órdenes de su `SALIDA.md` encuentran los tres errores del contraejemplo y ninguno en el plan. Es un documento: no se compila ni se corre. Su `SALIDA.md` registra la verificación del documento, con `grep` y un programa de Python que recalcula la hora de inicio y de fin de cada barra, con fecha 2026-12-09. **El dibujo de los dos `gantt` no se capturó en un visor: SIN VERIFICAR.**
- *Datos:* salen del Plan de Trabajo en su corte T-22, cuyas horas valen sólo en ese corte ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)) (§2.5, §7 y su Figura 2, y Anexos B, D.1, D.2, D.4 y F). El reparto de las horas 37 a 49 de la porción B se deduce del orden de integración del Anexo D.2. Son ILUSTRATIVO el seguimiento a las 41 horas y las fechas del contraejemplo.
- *Dónde:* `Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/`, con `README.md`, `Plan-Por-Horas-Porcion-B.md`, `Contraejemplo.md` y `SALIDA.md`.

**Temas.** [T-N7.7.1 Hito](#t-n7-7-1) · [T-N7.7.2 Plan por horas](#t-n7-7-2) · [T-N7.7.3 Dependencias y riesgos](#t-n7-7-3)

<a id="t-n7-7-1"></a>
### T-N7.7.1 Hito

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.10 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer un hito: el instante del plan en que se comprueba un resultado. A escribirlo sin duración y con lo que se comprueba en él, y a distinguirlo de la tarea que lo produce.

**Qué se necesita.** [U-N7.5](#u-n7-5): el incremento y la definición de terminado.

Un plan mezcla dos cosas que se parecen y no son lo mismo: el trabajo, que lleva horas, y los momentos en que alguien comprueba que ese trabajo dio lo que se esperaba. El compromiso de la PPS tiene seis de esos momentos: los cuatro Encuentros (16, 32, 51 y 60 horas) y dos contrastes más de la estimación (36 y 45 horas); el primer contraste cae en el Encuentro 2. Confundir trabajo y punto de control produce los errores más comunes de un plan: un Encuentro que «dura un día» y un hito en el que no hay nada que comprobar. Esta sección deja la lista de hitos de la porción, con lo que se comprueba en cada uno. La sección siguiente, [T-N7.7.2](#t-n7-7-2), los ubica sobre las horas.

#### 2. Definición

**¿Qué punto de control indica que se alcanzó un objetivo significativo?**

**Respuesta: el hito, un instante del plan en que se comprueba un resultado; no es trabajo y no tiene duración.**

Sirve para saber, sin preguntarle al autor, si el plan va bien: en el hito se mira un resultado que otra persona puede comprobar, como un catálogo validado o el bacheo integrado. El mapa conceptual de esta guía lo define así: «Un hito es un punto de control importante que indica que se alcanzó un objetivo significativo», y agrega: «No es trabajo.», «No tiene duración.», «Es simplemente un evento.» (`02-Mapa-Conceptual/mapa-simple.png`). SEBoK (*Systems Engineering Body of Knowledge*, el cuerpo de conocimiento de la ingeniería de sistemas) da en su glosario dos definiciones de otras fuentes: «A significant point or event in the project.» (PMI, 2008) y «A scheduled event used to measure progress.» (IEEE, 1998) ([SEBoK, *Milestone (glossary)*](https://www.sebokwiki.org/wiki/Milestone_(glossary))). **Qué no es:** una tarea. La tarea es trabajo, dura horas y alguien la ejecuta; el hito sólo comprueba lo que la tarea dejó. Tampoco es la fecha en que se llega: en este proyecto la fecha queda en el registro de avance ([T-N7.7.2](#t-n7-7-2)).

El mismo mapa dice que el hito «no pertenece específicamente a Scrum» y que «Es un concepto de gestión de proyectos PMBOK, PRINCE2, metodologías tradicionales»: la disciplina que [T-N7.1.1](#t-n7-1-1) llama Dirección de Proyectos. En el texto de la Scrum Guide 2020 la palabra «milestone» no aparece (búsqueda de la palabra en su versión HTML). Por eso esta guía lo enseña como una práctica que se suma a Scrum, no como parte de Scrum.

**¿Qué punto de control sirve para enterarse, a tiempo, de que las horas estimadas no alcanzan?**

**Respuesta: el contraste de la estimación, un hito en que se compara lo hecho con lo previsto; el Plan pone tres, a las 32, 36 y 45 horas.**

Sirve para descubrir el atraso cuando todavía se puede hacer algo. El Plan explica por qué los pone: la construcción del incremento «Es la estimación más frágil del plan, y por eso se contrasta tres veces antes de que el compromiso esté en riesgo» (Plan de Trabajo, §2.5). Si un contraste no se sostiene, los tutores aplican primero la **reserva** de la porción atrasada, las «Horas de la Fase 3 sin tarea asignada de antemano, dos por practicante en el compromiso» (Plan de Trabajo, Anexo I) (la Fase 3 es la de desarrollo y pruebas: [T-N7.1.3](#t-n7-1-3)), y después un orden de traslado pactado de antemano (Anexo D.4); eso se ve en [T-N7.7.3](#t-n7-7-3). **Qué no es:** un Encuentro. El Encuentro reúne a los tres practicantes con los tutores para cerrar un trabajo común (Plan de Trabajo, §2.5). Un contraste puede caer en un Encuentro, como el de las 32 horas, o no, como los de las 36 y las 45, en los que el Plan no fija participantes.

Un término de apoyo: el **registro de avance** es la nota que cada practicante deja al cerrar una sesión de trabajo «con lo hecho, lo pendiente y lo que necesita de otro» (Plan de Trabajo, Anexo I).

Esta sección deja la lista de hitos de la porción, cada uno con lo que se comprueba. La pregunta siguiente es en qué unidad se cuentan las horas que esos hitos marcan ([T-N7.7.2](#t-n7-7-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Separar en el plan de la porción los hitos de las tareas, y escribir en cada hito qué se comprueba | C3: en el compromiso, cuatro Encuentros y tres contrastes; en los Bloques, otros (fila E3). C1: igual con B y con C, porque los hitos son del Plan, no del método |
| E1 | El hito de la porción A, «A integra el tramo en el modelo y en la base, sin pantalla», a sus 39 horas: lo esperan las otras dos porciones | — |
| E2 | El tercer contraste: a las 45 horas la porción B tiene que haber integrado el bacheo (Anexo D.4) | — |
| E3 | Fuera del compromiso: «68 h: geometría de tramos y elementos integrada» y el Encuentro de ampliación 1, a las 92 horas (Plan de Trabajo, §7) | C3: sólo para quien sigue después de las 60 horas |
| E4 | El sistema levantado con contenedores desde cero es parte de lo que «sostienen el criterio de cierre del compromiso» (Anexo D.4), que se valida en el Encuentro 3, a las 51 horas; la demostración en otra computadora (HC-9) es del Encuentro 4, a las 60 horas ([T-N7.6.1](#t-n7-6-1)) | — |
| E5, E6 | No aplica: son la extensión opcional, fuera del Plan, que no les fija hitos | — |

#### 4. Ejemplos concretos

**EJ-N7.10 (AC; ver la apertura).** Esta sección usa la tabla de hitos (sección 4 del documento) y el error 2 del contraejemplo.

La tabla de hitos de la porción B. Las filas salen de la tabla de Encuentros del Plan (§2.5) y de los contrastes del Anexo D.4:

| Hito | Hora | Qué se comprueba | Participan, además de los practicantes |
| --- | --- | --- | --- |
| Encuentro 1 | 16 | Fase 1 cerrada: historias del compromiso, catálogo y apartado de la geometría validados | Tutor de la entidad y tutor de la facultad |
| Encuentro 2 · primer contraste | 32 | Diseño, diccionario y plan de incrementos aprobados; la estimación del incremento se confirma con el diseño | Ídem |
| Primera integración aprobada · segundo contraste | 36 | El esqueleto completo, integrado: el sistema de punta a punta, sin geometría, de la etapa I1 ([Marco de referencia, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) | No es un Encuentro: en §7 y en el Anexo D.4 el Plan no le fija participantes |
| B integra el bacheo · tercer contraste | 45 | El bacheo integrado por la porción B | Ídem |
| Encuentro 3 | 51 | El compromiso demostrado y validado contra el criterio de cierre; cada practicante declara sus horas previstas | Tutor de la entidad y tutor de la facultad |
| Encuentro 4 | 60 | Documentación entregada; demostración, exposición y defensa | Tutor de la entidad, con el organismo, y tutor de la facultad |

La reserva de las horas 50 y 51 no está en la tabla: es trabajo sin tarea asignada, dura dos horas, y por eso en el `gantt` es una barra.

En el `gantt`, cada hito es una línea así (las dos primeras del documento; el `gantt` entero está en [T-N7.7.2](#t-n7-7-2)):

```text
    Encuentro 1 · catálogo validado · 16 h                    :milestone, m1, after f1, 0s
    B integra el bacheo · tercer contraste · 45 h             :milestone, mb, after b1, 0s
```

Se lee de izquierda a derecha: el rótulo, con el resultado y su hora; la marca `milestone`; un nombre corto (`m1`) para que otra línea lo pueda nombrar; dónde empieza (`after f1`: cuando termina la barra `f1`); y la duración, `0s`. La documentación de mermaid lo explica así: «Milestones differ from tasks as they represent a single instant in time and are identified by the keyword `milestone`» ([mermaid, *Gantt diagrams*](https://mermaid.js.org/syntax/gantt.html)).

**La falla provocada.** El contraejemplo (`Contraejemplo.md`) escribe los Encuentros con un día de duración. Desde la carpeta del ejemplo, esta orden lista las líneas `milestone` que no terminan en `0s`:

```bash
grep -n 'milestone' Contraejemplo.md | grep -v ', 0s$'
```

Salida registrada en `SALIDA.md` (verificación 3, 2026-12-09):

```text
11:    Encuentro 1                                   :milestone, m1, after f1, 1d
13:    Encuentro 2                                   :milestone, m2, after f2, 1d
16:    Encuentro 3                                   :milestone, m3, after b1, 1d
```

Sobre el plan bueno, la misma orden imprime sólo la línea 77, la del texto que explica la regla: ningún hito del `gantt` dura algo.

#### 5. Preguntas guía

- La reserva de las horas 50 y 51 termina justo antes del Encuentro 3. ¿Por qué es una barra y no un hito?
  *Pista:* el primer bloque de la parte 2 («No es trabajo») y el párrafo debajo de la tabla de la parte 4.
- Un compañero escribe un hito «Encuentro 2: diseño». ¿Qué le falta para que, a las 32 horas, alguien pueda decir si se alcanzó?
  *Pista:* la columna «Qué se comprueba» de la tabla de la parte 4, fila de las 32 horas.
- ¿Qué contraste es propio de la porción B, y qué pasa si no se sostiene?
  *Pista:* el segundo bloque de la parte 2 y la fila E2 de la parte 3.
- ¿Cuándo no aplica? Cuando en ese punto no hay nada que comprobar. El fin de cada tarea no es un hito: marcarlo así llena el plan de puntos de control que nadie revisa. Tampoco dentro de una sesión: el seguimiento de la sesión es el registro de avance, que [T-N7.6.4](#t-n7-6-4) lee como Daily Scrum.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Encuentro 1 :milestone, m1, after f1, 1d` | `Encuentro 1 · catálogo validado · 16 h :milestone, m1, after f1, 0s` |
| «Hito: terminar el bacheo» | «45 h: B integra el bacheo (tercer contraste)»: un resultado que alguien comprueba |
| Un hito al final de cada tarea | Sólo los puntos en que alguien comprueba algo: los del Plan y, si hace falta, el hito ajeno del que depende la porción ([T-N7.7.3](#t-n7-7-3)) |

**Antipatrones.** Darle duración a un hito; un hito sin resultado comprobable («revisión», «avance»); usar el hito como sinónimo de Encuentro y perder de vista los contrastes de las 36 y las 45 horas; correr el hito cuando el trabajo se atrasa, que borra justo lo que el contraste existe para mostrar (criterio de esta guía).

**Puntos clave.**
- El hito es un instante: no es trabajo y dura `0s`.
- Cada hito dice qué se comprueba en él y a qué hora acumulada.
- Encuentro y contraste son dos clases de hito: el Encuentro cierra un trabajo común con los tutores; el contraste compara lo hecho con lo estimado.
- El hito viene de la dirección de proyectos, no de la Scrum Guide.

#### 7. Anexo

Plantilla comentada de un hito: una línea del `gantt` y una fila de la tabla de hitos. La línea:

```text
    <resultado · hora> h :milestone, <nombre>, after <barra que lo produce>, 0s
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Rótulo | ¿Qué resultado se comprueba, y a qué hora acumulada? |
| `milestone` | ¿Es un instante en que se mira algo, y no trabajo? Si es trabajo, es una barra ([T-N7.7.2](#t-n7-7-2)) |
| Nombre | ¿Cómo lo nombra la línea que depende de él? |
| Inicio (`after …` o una hora) | ¿Qué trabajo tiene que terminar para que se pueda comprobar? |
| Duración | Siempre `0s` |
| «Qué se comprueba» (tabla) | ¿Qué ve otra persona, sin preguntarle al autor, para decir que se alcanzó? |
| «Participan» (tabla) | ¿Quién comprueba, según el Plan? Si el Plan no lo fija, se dice |

**Lista de verificación.**
- [ ] Cada Encuentro y cada contraste del Plan está como hito, con su hora en el rótulo.
- [ ] `grep -n 'milestone' <plan>.md | grep -v ', 0s$'` no lista ninguna línea del `gantt`.
- [ ] Cada hito tiene en la tabla lo que se comprueba.
- [ ] La reserva y las tareas son barras, no hitos.

**Fuentes.** Mapa conceptual, `02-Mapa-Conceptual/mapa-simple.png`, en este repositorio. [SEBoK, *Milestone (glossary)*](https://www.sebokwiki.org/wiki/Milestone_(glossary)), versión 2.15, consultada el 2026-12-09. [mermaid, *Gantt diagrams*](https://mermaid.js.org/syntax/gantt.html), página de la versión 12.4.1, consultada el 2026-12-09. [The Scrum Guide](https://scrumguides.org/scrum-guide.html), November 2020, CC BY-SA 4.0, consultada el 2026-12-09. `Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/` (`Plan-Por-Horas-Porcion-B.md`, `Contraejemplo.md` y `SALIDA.md`), en este repositorio.

<a id="t-n7-7-2"></a>
### T-N7.7.2 Plan por horas

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.10 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A ubicar el trabajo de la porción y sus hitos en horas acumuladas, de 0 a 60, y a dibujarlo como un `gantt` en mermaid, que cualquiera lee en el repositorio.

**Qué se necesita.** [T-N7.7.1](#t-n7-7-1): la lista de hitos de la porción.

Con un calendario, «el Encuentro 2 es el martes» sirve para todos. En esta práctica no: cada practicante organiza sus horas, y el martes uno puede llevar 30 y otro 34. Por eso el Plan no cuenta días, sino horas trabajadas por cada persona, y pone sus Encuentros cuando los tres llegan a la misma cuenta. Esta sección enseña a leer esa unidad, a dibujar con ella el plan de una porción y a comprobar que cada hito cae en su hora. Lo que deja, el `gantt` de la porción, es la base donde [T-N7.7.3](#t-n7-7-3) cuelga las dependencias y los riesgos.

#### 2. Definición

**¿En qué unidad fija el proyecto sus puntos de control?**

**Respuesta: en horas acumuladas, las que lleva trabajadas cada practicante desde su inicio, de 0 a 60 en el compromiso.**

Sirve para que tres personas con ritmos distintos compartan un mismo plan. El Plan lo dice así: «El cronograma se expresa en horas acumuladas de cada practicante, contadas desde su inicio [...]. No tiene fechas: cada practicante organiza sus horas y termina al completar las suyas, sesenta como mínimo; las fechas en que alcanza cada hito quedan en su registro de avance.» Y los Encuentros «se hacen cuando los tres alcanzaron las horas indicadas» (Plan de Trabajo, §7). **Qué no es:** un calendario por fechas. «La hora 45 de B» es el momento en que B lleva 45 horas trabajadas, caiga el día que caiga. Tampoco es la duración de la práctica en semanas, que depende del ritmo de cada uno.

**¿Qué dibujo muestra, sobre esas horas, qué trabajo va antes de cuál y en qué hora cae cada punto de control?**

**Respuesta: el diagrama de Gantt: una barra por tramo de trabajo y un hito por punto de control, sobre un eje de horas.**

Sirve para ver de un vistazo dónde cae la porción y qué la precede. En este proyecto se escribe como texto, en mermaid, y el visor de Markdown lo dibuja. El Plan dibuja así su propio cronograma: es su Figura 2, en el §7. **Qué no es:** el Product Backlog, que ordena por valor lo que se va a hacer ([T-N7.5.1](#t-n7-5-1)); el `gantt` ubica en el tiempo lo que ya se eligió. Tampoco es una promesa. La Scrum Guide nombra varias formas de pronosticar el avance y advierte: «While proven useful, these do not replace the importance of empiricism.». El `gantt` es un pronóstico, y los hitos ([T-N7.7.1](#t-n7-7-1)) lo comparan con lo que de verdad pasó.

Un término de apoyo: **mermaid** es un lenguaje para escribir diagramas como texto dentro de un archivo Markdown; el visor lee el bloque y lo dibuja. El tramo entre un Encuentro y el siguiente es el **período**, que esta guía lee como Sprint en [U-N7.6](#u-n7-6).

Esta sección deja el `gantt` de la porción, con los hitos en su hora. La pregunta siguiente es qué tiene que pasar antes para que cada barra pueda empezar ([T-N7.7.3](#t-n7-7-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El plan de la propia porción, que se arma en la tarea 4, dentro de las horas 25 a 32, y se aprueba en el Encuentro 2 | C1: igual con B y con C; el cronograma es del Plan. C3: de 0 a 60 en el compromiso |
| E1 | La porción A sigue el mismo cronograma: «dentro del incremento varía solo el reparto entre las tareas 6 y 7» (Plan de Trabajo, §7, Figura 2) | — |
| E2 | El ejemplo: la porción B, con lo propio entre las horas 37 y 49 | — |
| E3 | Las horas de 61 a 200, para quien sigue: los Bloques 1 y 2, con sus propios hitos (Plan de Trabajo, §7) | C3: alcance de ampliación |
| E4 | La demostración del compromiso tiene su lugar en las horas: Encuentro 3 (51) y Fase 4 (52 a 60) | — |
| E5, E6 | No aplica: la extensión opcional no está en el cronograma del Plan | — |

#### 4. Ejemplos concretos

**EJ-N7.10 (AC; ver la apertura).** Esta sección usa las secciones 1 a 3 y 7 del documento y el error 1 del contraejemplo.

Las horas del compromiso, tal como las fija el Plan (§7, tabla de la Figura 2), iguales para las tres porciones:

| Horas acumuladas | Horas | Tareas del Plan | Hito al cierre |
| --- | --- | --- | --- |
| 1–16 | 16 | 1 y 2: relevamiento, modelado y catálogo | **Encuentro 1** (16 h) |
| 17–24 | 8 | 5: entorno y armado del esqueleto | — |
| 25–32 | 8 | 3 y 4: arquitectura, informe preliminar y plan | **Encuentro 2** (32 h); primer contraste |
| 33–36 | 4 | 5: presentaciones y primer cambio en pares | 36 h: primera integración aprobada; segundo contraste |
| 37–49 | 13 | 6, 7 y 8: el incremento | 39 h: A integra el tramo; 45 h: B integra el bacheo (tercer contraste); 46–49 h: aceptación y usabilidad breve |
| 50–51 | 2 | Reserva | **Encuentro 3** (51 h) |
| 52–57 | 6 | 9: documentación, estudio e informe de traspaso | — |
| 58–60 | 3 | 10: demostración, exposición y defensa | **Encuentro 4** (60 h) |

El plan de la porción B, entero, como está en `Plan-Por-Horas-Porcion-B.md` (sección 3). Es el archivo que el lector escribe para su propia porción:

```mermaid
gantt
    dateFormat X
    axisFormat %s
    tickInterval 10second
    todayMarker off
    section Fase 1
    Tareas 1 y 2 · relevamiento, modelado y catálogo          :f1, 0, 16s
    Encuentro 1 · catálogo validado · 16 h                    :milestone, m1, after f1, 0s
    section Fase 2
    Tareas 3 y 4 · arquitectura, informe preliminar y plan    :f2, after t5a, 8s
    Encuentro 2 · diseño aprobado · primer contraste · 32 h   :milestone, m2, after f2, 0s
    section Fase 3 · común
    Tarea 5 · entorno y armado del esqueleto                  :t5a, after f1, 8s
    Tarea 5 · presentaciones y primer cambio en pares         :t5b, after f2, 4s
    Primera integración aprobada · segundo contraste · 36 h   :milestone, m25, after t5b, 0s
    section Otra porción
    A integra el tramo · 39 h de A                            :milestone, ma, 39, 0s
    section Fase 3 · porción B
    Patrón común contra la entidad de ejemplo                 :b0, after t5b, 3s
    Bacheo por capas · tareas 6 y 7                           :crit, b1, after ma, 6s
    B integra el bacheo · tercer contraste · 45 h             :milestone, mb, after b1, 0s
    Aceptación y usabilidad breve · tarea 8                   :b2, after b1, 4s
    Reserva                                                   :rs, after b2, 2s
    Encuentro 3 · compromiso demostrado · 51 h                :milestone, m3, after rs, 0s
    section Fase 4
    Tarea 9 · documentación, estudio y traspaso               :t9, after rs, 6s
    Tarea 10 · demostración, exposición y defensa             :t10, after t9, 3s
    Encuentro 4 · cierre del compromiso · 60 h                :milestone, m4, after t10, 0s
```

Las cuatro decisiones de forma, que se copian en el plan propio:
- `dateFormat X` y `axisFormat %s`. mermaid no tiene una unidad «hora acumulada»: cada hora se escribe como un segundo contado desde 0, y el eje muestra ese número. Una duración `8s` se lee «8 horas». Es la misma forma que usa la Figura 2 del Plan.
- Cada hito lleva `milestone` y dura `0s` ([T-N7.7.1](#t-n7-7-1)).
- `after` fija el inicio: la barra empieza donde termina lo que nombra. El bacheo empieza `after ma`, el hito de A; la dependencia se ve por la posición de la barra, no por una flecha, y se escribe en la tabla de dependencias ([T-N7.7.3](#t-n7-7-3)).
- `crit` marca la barra que decide el tercer contraste. La documentación de mermaid enumera las marcas válidas: «Valid tags are `active`, `done`, `crit`, and `milestone`».

La tarea 5 aparece partida en dos barras, y las tareas 3 y 4 van entre las dos: así lo dibuja el Plan, que explica que la preparación del entorno y el armado del esqueleto (la tarea 5) «comienzan antes del diseño y se completan después de él» (Figura 2).

**La comprobación de las horas.** `SALIDA.md` trae un programa de Python que lee el primer `gantt`, sigue cada `after` y cada duración y escribe la hora de inicio y de fin de cada línea. No es mermaid: repite la cuenta, no el dibujo. Se copia el programa de `SALIDA.md` a un archivo, `simular.py`, y se corre desde la carpeta del ejemplo:

```bash
python3 -I - Plan-Por-Horas-Porcion-B.md < simular.py
```

El tramo de la porción B y las últimas líneas de la salida registrada (`SALIDA.md`, verificación 5, 2026-12-09, con Python 3.13.5):

```text
 36-39  barra b0   Patrón común contra la entidad de ejemplo
 39-39  hito  ma   A integra el tramo · 39 h de A
 39-45  barra b1   Bacheo por capas · tareas 6 y 7
 45-45  hito  mb   B integra el bacheo · tercer contraste · 45 h
 45-49  barra b2   Aceptación y usabilidad breve · tarea 8
 49-51  barra rs   Reserva
 51-51  hito  m3   Encuentro 3 · compromiso demostrado · 51 h
…
  mb   cae a las 45, el rótulo dice 45: bien
  m3   cae a las 51, el rótulo dice 51: bien
  m4   cae a las 60, el rótulo dice 60: bien
hitos fuera de su hora: 0; m4 a las 60: sí
suma de las barras que no son de otra porción ni se solapan (f1,t5a,f2,t5b,b0,b1,b2,rs,t9,t10): 60
```

Los hitos caen donde el Plan los pone (45 y 51), cada uno en la hora de su rótulo, y las barras suman 60 horas. Con el bacheo mal encadenado (`after t5b`, barras solapadas), la suma sigue dando 60, pero el programa marca tres hitos fuera de su hora (`SALIDA.md`, verificación 5b).

**La falla provocada.** El contraejemplo arma el mismo plan con fechas. Esta orden muestra la unidad de cada archivo:

```bash
grep -n 'dateFormat\|axisFormat' Plan-Por-Horas-Porcion-B.md Contraejemplo.md
```

En la salida registrada (`SALIDA.md`, verificación 2), el plan dice `dateFormat X` y `axisFormat %s` en sus dos `gantt`, y el contraejemplo, en su línea 7, `dateFormat YYYY-MM-DD`: un calendario. Es el error 1 del contraejemplo.

**Cómo se arma el de otra porción** (sección 7 del documento; cada paso dice qué parte del documento se toca):
1. Copiar entero el `gantt` de la sección 3: las fases comunes y los Encuentros son iguales para las tres porciones.
2. Cambiar la sección «Porción B» por la propia, sólo entre las horas 37 y 49 (13 horas), según el orden de integración del Plan (Anexo D.2).
3. En «Otra porción», poner el hito ajeno del que depende la porción, con su hora, y hacer que la barra que lo espera empiece `after` ese hito.
4. Escribir sus dependencias y sus riesgos en las dos tablas de la sección 5 ([T-N7.7.3](#t-n7-7-3)).
5. Al cerrar cada sesión, redibujar con `done` y `active`, sin mover los hitos, y escribir el registro de avance ([T-N7.7.3](#t-n7-7-3)).

Al terminar, en la salida de la comprobación de las horas, cada hito tiene que quedar en la hora de su rótulo («· NN h») y el Encuentro 4, `m4`, en la 60. El programa lo dice en la línea «hitos fuera de su hora». La última línea, la suma, está hecha para los nombres de la porción B (`f1` … `t10`): en el plan de otra porción no sirve de prueba, y con otros nombres el programa no la calcula.

#### 5. Preguntas guía

- B lleva 32 horas y A lleva 28. ¿Ya se puede hacer el Encuentro 2?
  *Pista:* la segunda cita del Plan en el primer bloque de la parte 2.
- ¿Qué se pierde si el plan se pasa a fechas?
  *Pista:* el «qué no es» del primer bloque de la parte 2 y el error 1 del contraejemplo, en la parte 4.
- En el `gantt`, las tareas 3 y 4 aparecen en la Fase 2 pero después del primer tramo de la tarea 5, que es de la Fase 3. ¿Qué línea del bloque lo ordena así, y por qué?
  *Pista:* el inicio de la línea `f2` y el párrafo sobre la tarea 5 debajo de las cuatro decisiones de forma.
- ¿Cuándo no aplica? Cuando el trabajo es de una sola persona y no tiene puntos de control con otras: el plan de una sesión es el registro de avance. Tampoco reemplaza la lista priorizada: si cambia el orden de valor, primero se cambia el backlog ([T-N7.5.1](#t-n7-5-1)) y después se redibuja.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `dateFormat YYYY-MM-DD` y barras de `4d` | `dateFormat X`, barras en `s` que se leen como horas, eje de 0 a 60 |
| Se olvidó la reserva, y el Encuentro 3 queda a las 49 | En la comprobación de la parte 4, cada hito queda en la hora de su rótulo y `m4` en la 60 |
| La porción propia dibujada sola, sin las fases comunes | Las fases comunes y los cuatro Encuentros, más lo propio entre las horas 37 y 49 |

**Antipatrones.** Poner fechas «para que se entienda»; inventar horas que el Plan no da en lugar de deducirlas del orden de integración; dibujar en el `gantt` cosas que no son trabajo ni hitos (un riesgo, una espera: [T-N7.7.3](#t-n7-7-3)); tomar el dibujo como compromiso y no como pronóstico.

**Puntos clave.**
- La unidad del plan es la hora acumulada de cada practicante, no la fecha.
- Los Encuentros se hacen cuando los tres alcanzaron las horas.
- El `gantt` en mermaid: barras con duración en `s`, hitos de `0s`, inicios con `after`.
- Las fases comunes son iguales para las tres porciones; lo propio está entre las horas 37 y 49.

#### 7. Anexo

Plantilla comentada de la cabecera y de una barra del `gantt`:

```text
gantt
    dateFormat X
    axisFormat %s
    tickInterval 10second
    todayMarker off
    section <fase o porción>
    <trabajo · tarea n del Plan> :<nombre>, <hora de inicio o after <nombre>>, <horas>s
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `dateFormat X` | ¿La unidad es la hora acumulada? Cada hora se escribe como un segundo desde 0 |
| `axisFormat %s` | ¿El eje muestra el número de hora, de 0 a 60? |
| `tickInterval 10second` | ¿Cada cuántas horas va una marca del eje? (10) |
| `todayMarker off` | ¿Se apaga la línea de «hoy», que no tiene sentido sin fechas? La documentación de mermaid: «To hide the marker, set `todayMarker` to `off`» |
| `section` | ¿A qué fase del Plan o a qué porción pertenece la barra? |
| Rótulo | ¿Qué trabajo es y de qué tarea del Plan? |
| Nombre | ¿Cómo lo nombra la barra que viene después? |
| Inicio | ¿Empieza en una hora fija o cuando termina otra cosa (`after`)? |
| Duración | ¿Cuántas horas, según el Plan o deducidas de él? |

**Lista de verificación.**
- [ ] `dateFormat X` y `axisFormat %s`; ninguna fecha en el bloque.
- [ ] Los cuatro Encuentros en 16, 32, 51 y 60, con la hora en el rótulo.
- [ ] En la comprobación de las horas de la parte 4, cada hito queda en la hora de su rótulo y el Encuentro 4 en la 60.
- [ ] Lo propio de la porción ocupa las horas 37 a 49.
- [ ] El visor dibuja el eje de 0 a 60. La tabla de formatos del eje de la documentación de mermaid no lista `%s`, aunque uno de sus ejemplos lo usa: si el eje no muestra esos números, se anota la versión de mermaid del visor.

**Fuentes.** mermaid, *Gantt diagrams*: ver las fuentes de [T-N7.7.1](#t-n7-7-1). [The Scrum Guide](https://scrumguides.org/scrum-guide.html), November 2020, CC BY-SA 4.0, consultada el 2026-12-09. `Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/` (`Plan-Por-Horas-Porcion-B.md`, secciones 1 a 3 y 7; `Contraejemplo.md`; `SALIDA.md`, verificaciones 2, 5 y 5b), en este repositorio.

<a id="t-n7-7-3"></a>
### T-N7.7.3 Dependencias y riesgos

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.10 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir lo que tu porción necesita de otra antes de avanzar (las dependencias) y lo que podría impedirle cumplir (los riesgos), cada riesgo con su mitigación y el hito donde se mira. Y a seguir el plan sesión por sesión, con el registro de avance.

**Qué se necesita.** [T-N7.7.1](#t-n7-7-1) y [T-N7.7.2](#t-n7-7-2): el `gantt` de la porción, con sus hitos.

La pregunta de esta sección, «¿Qué tiene que pasar antes para que mi porción avance, y qué podría impedirlo?», tiene dos respuestas distintas. Lo que tiene que pasar antes es una dependencia: un resultado de otro que una barra espera. Lo que podría impedirlo es un riesgo: algo que puede pasar o no. Ninguna de las dos cosas se ejecuta: se declaran al armar el plan y se vigilan en los hitos. La tarea 4 del Plan las pide por escrito: fijar «el orden de integración entre porciones» e «Identificar los riesgos técnicos y operativos y su mitigación» (Plan de Trabajo, §4). Esta sección deja las dos tablas y el plan redibujado con lo que pasó.

#### 2. Definición

**¿Qué tiene que pasar antes, fuera de mi propio trabajo, para que una barra de mi porción pueda empezar?**

**Respuesta: una dependencia, el resultado de otro que una barra espera; en el `gantt`, la barra empieza `after` el hito de quien lo entrega.**

Sirve para que la espera se vea antes de que ocurra. El Plan las resuelve con un orden: «Entre porciones hay dependencias, que el plan resuelve por orden de integración» (Plan de Trabajo, Anexo D.2). En mermaid, una barra con `after` empieza cuando termina lo que nombra: «the start date of the task will be set according to the latest end date of any referenced task» (mermaid, *Gantt diagrams*; ver [T-N7.7.1](#t-n7-7-1)). Si el tramo de A se atrasa, la barra del bacheo se corre sola. **Qué no es:** una barra de espera. Esperar no es trabajo: mientras tanto se hace «trabajo sin dependencia» (Plan de Trabajo, Anexo F), que para la porción B es «el patrón común contra la entidad de ejemplo del esqueleto» (Anexo D.2). El patrón común es la base de los elementos del inventario, «que permite sumar los demás tipos sin rediseñar» (Plan de Trabajo, §2.3), y la entidad de ejemplo es la que usa el esqueleto mientras no existe el tramo ([Marco de referencia, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). Tampoco es la regla de dependencia entre capas de la guía 1 ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)), que dice qué código puede usar a cuál: aquí se habla de qué resultado espera a cuál.

**¿Qué puede pasar, sin que sea seguro, que deje a la porción sin cumplir su plan?**

**Respuesta: un riesgo, un evento posible con su probabilidad y su consecuencia, que se declara con su mitigación y se vigila en un hito.**

Sirve para decidir de antemano qué se hace si ocurre, en vez de improvisarlo. El glosario de SEBoK, en la definición que toma de la *Risk Management Guide for DoD Acquisition* (DAU, 2003), dice: «Risk is a measure of the potential inability to achieve overall program objectives», y la arma con dos componentes: la probabilidad de no alcanzar un resultado y «The consequences (or impact) of failing to achieve that outcome» ([SEBoK, *Risk (glossary)*](https://www.sebokwiki.org/wiki/Risk_(glossary))). El Plan escribe cada riesgo con tres columnas, «Riesgo», «Efecto» y «Mitigación» (Anexo F). La **mitigación** es lo que se hace antes para que el riesgo sea menos probable o cueste menos si ocurre; es un término de apoyo. **Qué no es:** un problema que ya pasó. Cuando ocurre, el riesgo pasa a ser un atraso: se anota en el registro de avance y se trata en el contraste ([T-N7.7.1](#t-n7-7-1)). Tampoco es una tarea: no se ejecuta, y por eso no tiene barra.

Esta sección deja dos tablas, las dependencias y los riesgos, y el plan redibujado al cierre de una sesión. Las usa el seguimiento de cada sesión, que [T-N7.6.4](#t-n7-6-4) lee como Daily Scrum.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Declarar las dependencias y los riesgos de la propia porción en la tarea 4, y vigilarlos en los hitos | C1: igual con B y con C; el orden de integración y los riesgos son del Plan |
| E1 | La porción A es de la que dependen las otras dos: el tramo integrado a sus 39 horas. Si A deja la práctica antes de integrarlo, los tutores «asignan a B o a C la entidad tramo con alta y consulta mínimas» (Anexo F) | — |
| E2 | La porción B espera el tramo de A, y la C espera el bacheo de B para extender el registro de autor | — |
| E3 | En el Bloque 1, «las porciones A y B integran la geometría del tramo y de los elementos», y después C trabaja con QGIS sobre esa geometría (Anexo D.2) | C3: alcance de ampliación |
| E4 | Aunque un contraste no se sostenga, el levantado del sistema con contenedores desde cero no se traslada al Bloque 1 (Anexo D.4) | — |
| E5, E6 | No aplica: la extensión opcional no tiene orden de integración ni riesgos en el Plan | — |

#### 4. Ejemplos concretos

**EJ-N7.10 (AC; ver la apertura).** Esta sección usa las secciones 5 y 6 del documento y el error 3 del contraejemplo.

**Lo que tiene que pasar antes para que la porción B avance:**

| Id | Qué tiene que pasar antes | De quién | Hora | Qué hace B mientras tanto |
| --- | --- | --- | --- | --- |
| D-1 | El catálogo validado, con los valores de tipo y de estado del bacheo | Los tres, con el tutor de la entidad | Encuentro 1, 16 h | Nada: es el cierre de una fase común |
| D-2 | El diseño y el diccionario aprobados, con los campos del bacheo | Los tres | Encuentro 2, 32 h | Nada: ídem |
| D-3 | El esqueleto integrado, sobre el que se construye todo caso de uso | Los tres, cada uno su parte | 36 h | Nada: ídem |
| D-4 | El tramo integrado en el modelo y en la base: un bacheo se registra sobre un tramo que ya existe (E2 usa la fila que deja E1) | Porción A | 39 h de A | El patrón común contra la entidad de ejemplo del esqueleto (Plan, Anexo D.2) |

**Quién espera a la porción B:** la porción C, que aplica el registro de autor sobre la entidad de ejemplo y el tramo, «y lo extiende al elemento cuando B lo integra» (Plan de Trabajo, Anexo D.2); y los tres en el Encuentro 3, que demuestra el compromiso entero. Un atraso de B frena a C y puede demorar el Encuentro 3.

**Lo que podría impedirlo.** Los riesgos del Anexo F que tocan a la porción B, cada uno con el hito donde se mira:

| Id | Riesgo (Plan, Anexo F) | Efecto en la porción B | Se mira en | Mitigación (Plan, Anexos F y D.4) |
| --- | --- | --- | --- | --- |
| R-1 | «Ritmos distintos entre practicantes, sin calendario ni fecha de cierre» | El tramo de A llega después de las 39 h de B y el bacheo espera | 39 h (D-4) | Orden de integración anunciado en el canal del equipo; «trabajo sin dependencia para quien llega antes» |
| R-2 | «El avance real es menor que el estimado» | El bacheo no está integrado a las 45 h | 32, 36 y 45 h | Primero la reserva de la porción atrasada; si no alcanza, pasa al Bloque 1, en este orden: la modificación del bacheo (B), la modificación del tramo (A) y la prueba de usabilidad |
| R-3 | «Conflictos al integrar el trabajo de tres personas» | Horas perdidas al integrar el bacheo | 45 h | Ramas cortas, revisión por pares, un integrador por turno para los cambios de estructura de la base |
| R-4 | «El bacheo o daño de pavimento arrastra trabajo de la evaluación del estado» | Horas del compromiso gastadas en lo que es de una etapa posterior | 45 h | El bacheo se registra como elemento de inventario, sin calcular el índice de estado |
| R-5 | «Falta de tiempo para el cierre» | Documentación incompleta en el Encuentro 4 | 51 h | Fase 4 en las horas 52 a 60 para todos; documentación continua, que pide la definición de terminado |

Las ramas cortas de R-3 son las del complemento de entorno ([U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)).

**El seguimiento a las 41 horas (ILUSTRATIVO: inventado para mostrar cómo se vigila el plan).** B lleva 41 horas. El tramo de A no estaba integrado a las 39 horas de B (R-1 ocurrió), y B siguió una hora más con el patrón común; A lo integró y lo anunció en el canal, y B empezó el bacheo a su hora 40. El plan se redibuja con lo hecho (`done`) y lo que está en curso (`active`). Los hitos no se mueven: el tercer contraste sigue a las 45 horas, y ahora la barra del bacheo termina después de él.

```mermaid
gantt
    dateFormat X
    axisFormat %s
    tickInterval 10second
    todayMarker off
    section Hecho
    Tareas 1 a 5 · hasta la primera integración               :done, h1, 0, 36s
    Primera integración aprobada · 36 h                       :milestone, m25, 36, 0s
    Patrón común contra la entidad de ejemplo                 :done, b0, 36, 4s
    section Otra porción
    A integra el tramo · llegó a la hora 40 de B              :milestone, ma, 40, 0s
    section Porción B
    Bacheo por capas · tareas 6 y 7                           :crit, active, b1, 40, 6s
    Tercer contraste · 45 h                                   :milestone, mb, 45, 0s
    Aceptación y usabilidad breve · tarea 8                   :b2, after b1, 4s
    Reserva · queda 1 h                                       :rs, after b2, 1s
    Encuentro 3 · 51 h                                        :milestone, m3, 51, 0s
```

El registro de avance al cierre de la sesión, con la forma que pide el Plan para el cierre de cada sesión, «qué hizo, qué quedó pendiente y qué necesita de otro» (Anexo D.1):

> **Hora 41 · porción B.** Hecho: el patrón común contra la entidad de ejemplo (horas 37 a 40, una más que lo previsto, porque el tramo de A llegó a mi hora 40); el bacheo en el dominio y en la aplicación, con sus pruebas unitarias en verde. Pendiente: la persistencia y la prueba de integración contra la base; después, la API. Riesgo R-1 ocurrido: 1 hora. Si el contraste de las 45 h no se sostiene, propongo usar 1 hora de la reserva. Necesito de otro: que A confirme el nombre de la clave del tramo que usa el bacheo; a C le aviso que el bacheo se integra a mi hora 46, no a la 45.

El hito de A está en el eje de B. El Plan fija ese hito en las horas de A: «Al empezar el incremento del compromiso (sus horas 37 a 39), la porción A integra el tramo» (Anexo D.2); ponerlo en la hora 39 de B supone que los dos van al mismo ritmo, y R-1 es justo el riesgo de que no. Por eso el seguimiento lo vuelve a ubicar con lo que pasó.

**La falla provocada.** El contraejemplo dibuja el riesgo como una barra de dos días en la que el bacheo espera. Esta orden busca barras cuyo rótulo empiece con «Riesgo» o «Dependencia»:

```bash
grep -nE '^ +(Riesgo|Dependencia)[^:]*:' Plan-Por-Horas-Porcion-B.md
grep -nE '^ +(Riesgo|Dependencia)[^:]*:' Contraejemplo.md
```

Salida registrada (`SALIDA.md`, verificación 4, 2026-12-09): la primera no encuentra nada y sale con código 1; la segunda imprime

```text
14:    Riesgo · el tramo de A llega tarde            :r1, after m2, 2d
```

#### 5. Preguntas guía

- Sos B y llevás 41 horas. ¿Qué hora acumulada fija tu próximo contraste?
  *Pista:* la tabla de hitos de [T-N7.7.1](#t-n7-7-1), parte 4, y el `gantt` del seguimiento.
- ¿A quién frena tu atraso, y dónde se lo decís?
  *Pista:* «Quién espera a la porción B» y la última frase del registro de avance, en la parte 4.
- El tramo de A llegó a tu hora 40. ¿Eso es una dependencia, un riesgo, o las dos cosas? ¿Dónde queda escrito cada una?
  *Pista:* los dos bloques de la parte 2, la fila D-4 y la fila R-1.
- ¿Por qué el contraejemplo está mal si «la espera por el tramo» es real?
  *Pista:* el «qué no es» del primer bloque de la parte 2, y la línea de `b1` en el `gantt` de [T-N7.7.2](#t-n7-7-2).
- ¿Cuándo no aplica? A lo que no espera a nadie ni puede fallar por algo de afuera: una barra que sólo sigue a otra de la misma porción no lleva fila de dependencia. Las filas D-1 a D-3 sí se escriben, porque cierran fases comunes, aunque B no pueda hacer otra cosa mientras tanto.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una barra «Riesgo · el tramo llega tarde», de `2d` | R-1 en la tabla, con efecto, mitigación y «se mira a las 39 h»; en el `gantt`, sólo el `after ma` |
| «Riesgo: no llegar» | «El avance real es menor que el estimado»: efecto, hito donde se mira y qué se hace |
| «Dependemos de A» | D-4: qué entrega A, a qué hora, y qué hace B mientras tanto |
| Al atrasarse, se corre el contraste de las 45 a las 46 | El contraste queda a las 45; el registro de avance dice el atraso y avisa a C |

**Antipatrones.** Dibujar la espera o el riesgo como trabajo; una tabla de riesgos sin el hito donde se mira cada uno; riesgos genéricos que sirven para cualquier proyecto; declarar una dependencia sin decir qué se hace mientras tanto; no avisarle a quien espera.

**Puntos clave.**
- Dependencia: lo que otro entrega antes; en el `gantt`, la barra que la espera empieza `after` el hito ajeno, y se escribe en una tabla.
- Riesgo: lo que puede pasar; se declara con su efecto y su mitigación, y se mira en un hito.
- Ninguna de las dos tiene barra: no son trabajo.
- Al cerrar cada sesión se redibuja con `done` y `active`, sin mover los hitos, y se escribe el registro de avance.

#### 7. Anexo

Plantilla comentada de las dos tablas.

**Dependencias:** `| Id | Qué tiene que pasar antes | De quién | Hora | Qué hace la porción mientras tanto |`

| Campo | Pregunta que lo completa |
| --- | --- |
| Qué tiene que pasar antes | ¿Qué resultado necesita mi barra, dicho como algo que se comprueba? |
| De quién | ¿Qué porción, o quiénes, lo entregan? |
| Hora | ¿En qué hito, y en las horas de quién? |
| Qué hace la porción mientras tanto | ¿Qué trabajo sin dependencia hago si llega tarde? |

**Riesgos:** `| Id | Riesgo | Efecto en la porción | Se mira en | Mitigación |`

| Campo | Pregunta que lo completa |
| --- | --- |
| Riesgo | ¿Qué puede pasar, que hoy no es seguro? Si ya pasó, no es un riesgo: va al registro |
| Efecto en la porción | ¿Qué le pasa a mi plan si ocurre? |
| Se mira en | ¿En qué hito me entero a tiempo? |
| Mitigación | ¿Qué se hace antes, o qué se hace si ocurre, según el Plan? |

**Lista de verificación.**
- [ ] Cada `after` hacia otra porción tiene su fila en la tabla de dependencias.
- [ ] Cada riesgo tiene efecto, mitigación y un hito donde se mira.
- [ ] `grep -nE '^ +(Riesgo|Dependencia)[^:]*:' <plan>.md` no encuentra nada.
- [ ] Al cerrar la sesión, el plan está redibujado con `done` y `active`, los hitos en su hora, y el registro de avance dice lo hecho, lo pendiente y lo que necesita de otro (punto 6 de la definición de terminado, [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)).

**Fuentes.** mermaid, *Gantt diagrams*: ver las fuentes de [T-N7.7.1](#t-n7-7-1). [SEBoK, *Risk (glossary)*](https://www.sebokwiki.org/wiki/Risk_(glossary)), versión 2.15, consultada el 2026-12-09. `Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/` (`Plan-Por-Horas-Porcion-B.md`, secciones 5 y 6; `Contraejemplo.md`; `SALIDA.md`, verificación 4), en este repositorio.

<a id="u-n7-6"></a>
## U-N7.6 El Sprint

Marca PPS: esencial (Sprint Goal, Daily Scrum y Sprint Review) · opcional (Sprint Planning, Sprint Backlog y Retrospective)

**Qué es.** El Product Backlog ya está ordenado ([U-N7.5](#u-n7-5)) y los Encuentros ya están ubicados en horas ([U-N7.7](#u-n7-7)). Falta decidir qué se entrega en el tramo de trabajo que termina en el próximo Encuentro, cómo se sigue ese trabajo día a día y cómo se revisa lo que salió. Scrum resuelve eso con un contenedor, el Sprint, y seis piezas dentro de él: cuatro eventos, que planifican, siguen, revisan y mejoran la forma de trabajar, un objetivo y un plan. Este capítulo las presenta en el orden de *The Scrum Guide*, la fuente que define Scrum, y dice, para cada una, si el Plan de Trabajo de la PPS (la práctica profesional supervisada para la que se escriben estas guías) tiene algo que cumpla su función. El Sprint mismo, el contenedor, no tiene tema propio en el temario: se define en el primer bloque de [T-N7.6.1](#t-n7-6-1), y en esta guía se llama «período (Sprint)», porque el Plan cuenta en horas y no en semanas.

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), en el escenario E7 del marco, «Del problema a las tareas del equipo» ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): el que tiene que decir qué entrega su equipo en el período, dejar su avance al día y llegar al Encuentro con algo que se pueda mostrar.

**Qué deja.** Un Sprint Goal del período que termina en el Encuentro 3, escrito como resultado y no como lista; ese objetivo con sus historias y su plan, que juntos forman el Sprint Backlog; un registro de avance de sesión que dice qué se hizo, qué falta y qué se necesita; y la agenda de una revisión que mira el resultado del período. Se comprueba de dos maneras: con la prueba de identificación (dado un artefacto o una reunión del caso, decir si es el objetivo, los ítems o el plan, y si es seguimiento o revisión), y con el punto 6 de la definición de terminado del Plan, «Su documentación y el registro de avance están actualizados» (Plan de Trabajo, Anexo B).

**Qué hay que saber antes.**
- [U-N7.5](#u-n7-5) (esta guía, «Backlog, priorización e incrementos»): el Product Backlog ordenado, el refinamiento y el incremento con su terminado.
- [T-N7.7.2](#t-n7-7-2) (esta guía, «Plan por horas»): los cuatro Encuentros a las 16, 32, 51 y 60 h, y qué es un período.
- Los roles de Scrum en el caso, en el [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores): los Developers son los practicantes; el Product Owner tiene un análogo parcial en los tutores que aprueban la lista; el Scrum Master no tiene análogo. Este capítulo los usa sin tema propio.

**Temas.** [T-N7.6.1 Sprint Planning (opcional)](#t-n7-6-1) · [T-N7.6.2 Sprint Goal](#t-n7-6-2) · [T-N7.6.3 Sprint Backlog (opcional)](#t-n7-6-3) · [T-N7.6.4 Daily Scrum](#t-n7-6-4) · [T-N7.6.5 Sprint Review](#t-n7-6-5) · [T-N7.6.6 Retrospective (opcional)](#t-n7-6-6)

El período y lo que pasa dentro de él, con lo que en el Plan cumple cada función. Lo dibujado a trazos es opcional para la PPS: no tiene análogo en el Plan.

```mermaid
flowchart LR
  PB["Product Backlog ordenado<br/>(U-N7.5)"] -.-> SP["Sprint Planning<br/>(opcional)"]
  SP -.-> SB["Sprint Backlog: Goal + ítems + plan<br/>(opcional como artefacto)"]
  SG["Sprint Goal<br/>esencial"] --> SB
  SB --> DS["Daily Scrum, esencial<br/>Plan: apertura y cierre de sesión<br/>y seguimiento cada 8 h"]
  DS --> SR["Sprint Review, esencial<br/>Plan: Encuentro 3,<br/>compromiso validado"]
  SR -.-> RE["Retrospective<br/>(opcional)"]
  RE -.-> PB
  classDef opcional stroke-dasharray: 5 5;
  class SP,SB,RE opcional;
```

<a id="t-n7-6-1"></a>
### T-N7.6.1 Sprint Planning (opcional)

Marca PPS: opcional · Escenarios: E7 · Ejemplos: EJ-N7.1 (E), EJ-N7.11 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es un Sprint, qué tres preguntas responde la reunión que lo abre y en qué orden, y por qué elegir trabajo sin decir para qué no alcanza.

**Qué se necesita.** El Product Backlog ordenado de [T-N7.5.1](#t-n7-5-1) y los Encuentros de [T-N7.7.2](#t-n7-7-2).

*The Scrum Guide*, de Ken Schwaber y Jeff Sutherland, en su versión de noviembre de 2020 (en adelante, la Scrum Guide), define el Sprint como un período de largo fijo que contiene todo el trabajo, y el Sprint Planning como el evento que lo abre. El Sprint Planning responde tres preguntas: por qué este período vale la pena, qué se puede terminar y cómo se va a hacer. La primera es la que más se olvida, y el mapa del recorrido que usa esta guía (EJ-N7.1) la pone, pero en la pregunta de su paso la deja afuera. El Plan de Trabajo de la PPS no nombra este evento: por eso es opcional para la PPS. Igual conviene conocerlo, porque es donde nacen el Sprint Goal ([T-N7.6.2](#t-n7-6-2)) y el Sprint Backlog ([T-N7.6.3](#t-n7-6-3)), y porque un equipo que sigue el Plan puede hacerlo al empezar cada período.

#### 2. Definición

Dos términos de apoyo. Un **evento**, en Scrum, es una reunión con propósito y duración máxima fijados por la Scrum Guide; la duración máxima se llama *timebox*. Un **período**, en esta guía, es el tramo de trabajo que termina en el próximo Encuentro del Plan ([Marco de referencia, §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

**¿Qué tramo de trabajo, de largo fijo y de un mes o menos, contiene todo lo que el equipo hace para acercarse al objetivo del producto, reuniones incluidas?**

**Respuesta: el Sprint, que en esta guía se llama «período (Sprint)».**

Resuelve el ritmo: cada tantas semanas el equipo para, mira lo que salió y ajusta. La Scrum Guide lo dice así: «Sprints are the heartbeat of Scrum, where ideas are turned into value. They are fixed length events of one month or less to create consistency.» Y agrega que todo pasa adentro: «All the work necessary to achieve the Product Goal, including Sprint Planning, Daily Scrums, Sprint Review, and Sprint Retrospective, happen within Sprints.» **Qué no es:** una fecha en el calendario. El Plan de Trabajo no fija semanas ni fechas: «hitos y encuentros se fijan en horas, no en fechas», y los Encuentros son «Sin días fijos». Por eso, en este proyecto, el período va de un Encuentro al siguiente, y sus largos no son iguales: 16, 16, 19 y 9 h para los cuatro Encuentros del compromiso, a las 16, 32, 51 y 60 h ([T-N7.7.2](#t-n7-7-2)). Leer ese tramo como un Sprint es criterio de esta guía, y es una analogía parcial: la Scrum Guide pide largo fijo, y el Plan no lo tiene.

**¿Por qué es valioso este Sprint, qué se hará y cómo?**

**Respuesta: el Sprint Planning, el evento que abre el período respondiendo esas tres preguntas, en ese orden.**

Resuelve arrancar el período con un acuerdo y no con una lista de pendientes. La Scrum Guide lo llama así: «Sprint Planning initiates the Sprint by laying out the work to be performed for the Sprint.» Sus tres temas son, literales, «Topic One: Why is this Sprint valuable?», «Topic Two: What can be Done this Sprint?» y «Topic Three: How will the chosen work get done?». Del primero sale el Sprint Goal, que tiene que quedar fijado antes de terminar la reunión; del segundo, los ítems elegidos del Product Backlog; del tercero, el plan para convertirlos en un incremento que cumpla el terminado. Las tres cosas juntas son el Sprint Backlog. El *timebox* es de ocho horas como máximo para un Sprint de un mes, y menos para uno más corto. **Qué no es:** sólo seleccionar trabajo. La pregunta del paso 8 del mapa, «¿Qué trabajo vamos a realizar en este Sprint y cómo vamos a hacerlo?», seguida de «Aquí ocurre la selección.», cubre el qué y el cómo y omite el porqué, que la Scrum Guide pone primero (EJ-N7.1, parte 4). Tampoco es refinar el backlog: el refinamiento es continuo ([T-N7.5.2](#t-n7-5-2)), y en la reunión se puede refinar algo, pero no es su propósito.

El artefacto que deja esta sección, la agenda con las tres preguntas respondidas, es lo que usa la pregunta siguiente: ¿qué valor concreto queremos entregar al final del período? ([T-N7.6.2](#t-n7-6-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Abre cada período del compromiso con su porqué, sus historias y su plan | C3: en el compromiso, cuatro períodos de 16, 16, 19 y 9 h; en los Bloques 1 y 2, los tramos hasta los Encuentros de ampliación 1 y 2 |
| E1, E2 | Las historias del tramo y del bacheo (HC-1 a HC-6) son los ítems que se eligen para el período que termina en el Encuentro 3 | Ninguno: el evento es el mismo para las dos |
| E3 | Fuera del compromiso: la edición desde QGIS entra en un período del Bloque 1 | C3: Bloque 1 |
| E4 | El período que termina en el Encuentro 4 elige HC-9, levantar el sistema desde cero en otra computadora | — |
| E5, E6 · No aplica | Son la extensión opcional `X`, que no tiene períodos en el Plan | — |

E1 a E7 son los escenarios del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), y C1 a C5 sus contextos ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); HC-1 a HC-9 son las historias del caso ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)).

En C1 hay diferencia. La línea B (este método) planifica por períodos; la línea C, el desarrollo guiado por especificaciones (SDD), parte de una funcionalidad y no trae eventos de equipo. Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1). Con SDD, cómo se reparte el trabajo está en la guía 8 ([T-N14.1.2](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-1-2)); su relación con Scrum es allí una hipótesis ([T-N14.1.3](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-1-3)).

#### 4. Ejemplos concretos

**EJ-N7.1 (E).** El mapa del recorrido del problema a la tarea, en una imagen. Demuestra la secuencia de preguntas que sigue esta guía y, en sus pasos 8 («Sprint Planning»), 9 («Sprint Goal») y 10 («Sprint Backlog»), decisiones que la Scrum Guide no comparte y que esta guía corrige: la pregunta del paso 8 omite el porqué, el Sprint Goal va separado del Sprint Backlog y la pregunta del paso 10 deja el objetivo afuera. Precondiciones: ninguna; se lee con un visor de imágenes. Resultado esperado: ubicar el paso 8, en el tercio medio del mapa, con su pregunta y su frase «Aquí ocurre la selección.»; y, en el tercio inferior, el recuadro que lista las tres preguntas del Sprint Planning («¿Por qué es valioso este Sprint?», «¿Qué se hará?», «¿Cómo se hará?»), los pasos 9 y 10, y el recorrido «Desarrollo del Sprint → Incremento del Producto → Sprint Review → Sprint Retrospective → Backlog Refinement». Los ejemplos del mapa usan un dominio ajeno al caso, que esta guía no copia. Dónde: `02-Mapa-Conceptual/mapa-simple.png`, en este repositorio (la copia en PNG del original, de 2732 × 3068 píxeles).

Lo que el mapa hace bien: el recuadro pone las tres preguntas en el orden de la Scrum Guide, con el porqué primero, y dice que el objetivo y el plan «se definen durante la misma reunión»; el bloque «Dependencia mutua entre Sprint Goals y Sprint Backlog» dice que los dos se ajustan juntos; y el ejemplo del paso 10 ya pone un Sprint Goal a la cabeza del Sprint Backlog. Lo que esta guía corrige, porque contradice a la Scrum Guide: la pregunta del paso 8, «¿Qué trabajo vamos a realizar en este Sprint y cómo vamos a hacerlo?», pide el qué y el cómo sin el porqué, aunque el recuadro del mismo mapa lo pone primero; el objetivo aparece como un paso separado del Sprint Backlog (que en la Scrum Guide lo contiene, [T-N7.6.3](#t-n7-6-3)), y el defecto más claro está en el recuadro mismo, que llama Sprint Backlog sólo al cómo: «¿Cómo se hará? → Plan de trabajo (Sprint Backlog)»; y el refinamiento aparece como un paso posterior a la Retrospective, cuando es continuo ([T-N7.5.2](#t-n7-5-2)). El mapa tampoco dibuja el Daily Scrum ([T-N7.6.4](#t-n7-6-4)).

**EJ-N7.11 (E).** La Scrum Guide de noviembre de 2020, en PDF. Demuestra el texto fuente de cada evento de este capítulo. Precondiciones: un lector de PDF. Resultado esperado: encontrar el Sprint en la página 8, el Sprint Planning en la 9, el Daily Scrum y la Sprint Review en la 10, la Retrospective en la 11, y el Sprint Backlog y el Sprint Goal en la 12. Las citas de este capítulo están en el PDF y en la versión web con el mismo texto. Dónde: repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/2020-Scrum-Guide-US.pdf`, en `82b2fe1`. El mismo PDF se usa en [T-N7.1.2](#t-n7-1-2).

**El paso del caso: la agenda del Planning que abre el período del Encuentro 3** (ILUSTRATIVO: la agenda es redacción de esta guía; las historias y las horas salen de las fuentes citadas). El período va de las 33 a las 51 h, y el Plan pone en él el incremento: «39 h: A integra el tramo en modelo y base, sin pantalla; 45 h: B integra el bacheo (tercer contraste); C aplica el autor en la entidad de ejemplo y el tramo y lo extiende al bacheo; 46–49 h: aceptación y usabilidad breve». Una agenda de Planning para ese período, en el orden de la Scrum Guide:

```markdown
# Sprint Planning · período 33–51 h (cierra en el Encuentro 3)

1. ¿Por qué vale la pena este período?
   Porque en el Encuentro 3 los tutores validan el compromiso: si llegamos
   con el tramo, el bacheo, la consulta y el autor andando, el compromiso
   queda validado.
   → Sprint Goal (T-N7.6.2).
2. ¿Qué se puede terminar?
   Del Product Backlog, el compromiso: HC-1 a HC-8 (HC-9, levantar el sistema en otra
   computadora, va al período del Encuentro 4).
   → ítems elegidos.
3. ¿Cómo se va a hacer?
   Cada historia, en sus tareas por capa (U-N7.4), con los puntos del
   cronograma: 39 h tramo, 45 h bacheo, autor de C, 46–49 h aceptación.
   → plan.
Las tres respuestas juntas: el Sprint Backlog (T-N7.6.3).
```

Que HC-9 quede para el período siguiente sale del Plan, y conviene no confundir dos cosas. Que el sistema levante desde cero lo pide el terminado en cada historia, también en las de este período: «revisada (…), integrada, y el sistema levanta desde cero». Lo que pasa al Encuentro 4 es la demostración ante el organismo «desde otra computadora y con el sistema levantado con contenedores», que es la tarea 10 del Plan y la historia HC-9.

#### 5. Preguntas guía

- Tu equipo abre el período con «¿qué historias entran?» y pasa directo a repartirlas. ¿Qué pregunta se salteó, y qué artefacto queda sin hacer?
  *Pista:* el orden de los tres temas en el segundo bloque de la parte 2, y de cuál de ellos sale el Sprint Goal.
- El período del Encuentro 3 dura 19 h y el del Encuentro 4, 9 h. ¿Es un Sprint en el sentido de la Scrum Guide? ¿Qué le falta?
  *Pista:* la cita «fixed length» del primer bloque de la parte 2 y su «qué no es».
- Te muestran el paso 8 del mapa (EJ-N7.1). ¿Qué le agregarías a su pregunta, y por qué?
  *Pista:* el «qué no es» del segundo bloque de la parte 2 y el segundo párrafo de EJ-N7.1 en la parte 4.
- ¿Cuándo no aplica? Cuando no hay períodos: si el equipo no tiene un punto fijo donde mostrar lo hecho, no hay qué abrir. En el Plan sí los hay, los Encuentros; lo que no hay es largo fijo, y por eso el evento es opcional y la analogía, parcial.
  *Pista:* el primer bloque de la parte 2 y la fila E5, E6 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Planning: entran HC-1 a HC-8, A hace el tramo, B el bacheo, C el autor» | La misma lista, después de una frase que dice por qué vale la pena el período: lo que los tutores validan en el Encuentro 3 |
| «El período termina el viernes 12» | «El período termina en el Encuentro 3, a las 51 h de cada practicante» |
| Se eligen más historias de las que caben «para ver si llegamos» | Se eligen las que el cronograma del período sostiene; lo demás queda ordenado en el Product Backlog |

**Antipatrones.** Abrir el período sin objetivo; confundir la reunión con el refinamiento y pasarla ordenando todo el backlog; fijar el período en fechas cuando el Plan lo fija en horas; elegir trabajo sin mirar el terminado, que es lo que dice qué cuenta como hecho ([T-N7.5.3](#t-n7-5-3)).

**Puntos clave.**
- El Sprint, en esta guía «período», va de un Encuentro al siguiente; en el Plan no tiene largo fijo.
- El Sprint Planning responde tres preguntas, y la primera es el porqué.
- De esa reunión salen el Sprint Goal y el Sprint Backlog.
- Para la PPS es opcional: el Plan no lo nombra.

#### 7. Anexo

El artefacto no tiene archivo propio en la guía: se comenta aquí la agenda de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Período | ¿Entre qué Encuentros va, y a cuántas horas cierra? |
| 1. Porqué | ¿Qué cambia para quien recibe el trabajo si el período sale bien? Se escribe en una frase y se vuelve el Sprint Goal |
| 2. Qué | ¿Qué ítems del Product Backlog, en su orden, se pueden terminar en el período? |
| 3. Cómo | ¿Qué tareas por capa pide cada ítem, y en qué hora del cronograma se integra? |
| Lo que queda afuera | ¿Qué ítem se dejó para el período siguiente, y por qué? |

**Lista de verificación.**
- [ ] El porqué está escrito antes que la lista de ítems.
- [ ] Cada ítem elegido es una historia del Product Backlog, con su id.
- [ ] El plan nombra tareas por capa y no sólo personas.
- [ ] El período se nombra por su Encuentro y sus horas, no por una fecha.

**Fuentes.**
- *The Scrum Guide*, Ken Schwaber y Jeff Sutherland, noviembre de 2020, licencia CC BY-SA 4.0: <https://scrumguides.org/scrum-guide.html>, consultada el 2026-12-09; y su PDF en el repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), `Guides/Metodologia-Agiles/Scrum-Guide/2020-Scrum-Guide-US.pdf`, en `82b2fe1` (EJ-N7.11).
- En este repositorio: `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1); `01-Marco-De-Referencia/Marco-De-Referencia.md`, §2, §3, §4 y §9; `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2.

<a id="t-n7-6-2"></a>
### T-N7.6.2 Sprint Goal

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.1 (E, ver [T-N7.6.1](#t-n7-6-1)), EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el objetivo de un período como un resultado que alguien puede comprobar, y a distinguirlo de una lista de tareas.

**Qué se necesita.** El Product Goal de [T-N7.2.3](#t-n7-2-3), las historias del Product Backlog ([T-N7.5.1](#t-n7-5-1)) y los Encuentros de [T-N7.7.2](#t-n7-7-2).

El Sprint Goal es una frase, y es la pieza que más sostiene a las demás: el Daily Scrum mide el avance contra ella, el Sprint Backlog la contiene y la Sprint Review pregunta si se cumplió. El error común es escribir en su lugar lo que hay que hacer («Login, API, Base de datos»), que no dice qué va a poder hacer nadie al final. En el Plan de Trabajo, el Encuentro 3 valida un resultado, el compromiso, y no una lista de tareas: por eso esta pieza es esencial para la PPS. La sección reescribe el objetivo del primer incremento del Plan como el Sprint Goal del período que termina en ese Encuentro.

#### 2. Definición

**¿Qué valor concreto queremos entregar al finalizar este Sprint?**

**Respuesta: el Sprint Goal, el único objetivo del período, escrito como un resultado.**

Resuelve que el equipo tire para el mismo lado aunque el trabajo cambie. La Scrum Guide: «The Sprint Goal is the single objective for the Sprint. Although the Sprint Goal is a commitment by the Developers, it provides flexibility in terms of the exact work needed to achieve it.» Nace en el Sprint Planning y se suma al Sprint Backlog: «The Sprint Goal is created during the Sprint Planning event and then added to the Sprint Backlog.» Si el trabajo resulta distinto de lo previsto, se renegocia el alcance del Sprint Backlog «without affecting the Sprint Goal». **Qué no es:** una lista de tareas. El mapa del recorrido (EJ-N7.1) lo dice con tres frases que esta guía adopta: «Ese objetivo guía todo el Sprint. No es una lista de tareas. Es un resultado.», y da el par malo: «Login, API, Base de datos». Tampoco es el Product Goal ([T-N7.2.3](#t-n7-2-3)): el Product Goal es el objetivo de largo plazo del producto en esta etapa («Iniciar el módulo de red vial e inventario»); el Sprint Goal es un paso de ese camino, el de un solo período.

Un término de apoyo. Un **resultado**, en esta guía, es algo que una persona que no hizo el trabajo puede comprobar mirando el sistema o el documento: «el tutor da de alta un tramo y lo consulta». Una **tarea** es trabajo que hace el equipo para llegar ahí: «crear la tabla de tramos» ([T-N7.4.2](#t-n7-4-2)).

El artefacto que deja esta sección, el Sprint Goal del período, es lo que usa la pregunta siguiente: ¿qué plan reúne ese objetivo con los ítems y el cómo? ([T-N7.6.3](#t-n7-6-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El objetivo de cada período del compromiso, en una frase comprobable | C3: en el compromiso, lo que valida el Encuentro 3; en los Bloques 1 y 2, lo que confirma cada Encuentro de ampliación |
| E1, E2 | El Goal del período del Encuentro 3 nombra el tramo y el bacheo como algo que el tutor hace, no como tablas o pantallas | C4: la superficie del tramo entra en el Goal sólo si el tutor tiene que verla |
| E3 | Fuera del compromiso: el Goal de un período del Bloque 1 («la geometría corregida desde QGIS queda con su autor») | C3: Bloque 1 |
| E4 | El Goal del período del Encuentro 4: el sistema levanta en una computadora que nunca lo tuvo | — |
| E5, E6 · No aplica | Son la extensión opcional `X`, sin períodos en el Plan | — |

En C1 hay diferencia: en la línea C no hay período ni objetivo de período; contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.1 (E, ver [T-N7.6.1](#t-n7-6-1)).** De este ejemplo se usa el paso 9, «Sprint Goal»: su pregunta, «¿Qué valor concreto queremos entregar al finalizar este Sprint?», que el temario toma tal cual, y su par malo, «Login, API, Base de datos». Su par bueno es de un dominio ajeno y no se copia: el de esta guía está abajo.

**EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1)).** El Sprint Goal está en la página 12 del PDF, bajo «Commitment: Sprint Goal».

**El paso del caso: el objetivo del primer incremento, reescrito como Sprint Goal** (ILUSTRATIVO: la redacción del Goal es de esta guía; lo que valida el Encuentro 3 sale del Plan). El Plan de Trabajo dice qué valida el Encuentro 3: «compromiso validado (consulta de zonas y rutas; tramo y bacheo sin geometría; consulta no modifica; fecha y autor desde la aplicación)», y que el primer incremento es el compromiso, «sin datos espaciales». Tres versiones del Goal del período 33–51 h:

```markdown
Malo:    Login, API, base de datos, pantalla del tramo, pantalla del bacheo.
Regular: Terminar HC-1 a HC-8.
Bueno:   En el Encuentro 3, un tutor consulta zonas y rutas, da de alta y
         modifica un tramo y un bacheo sin geometría, comprueba que la cuenta
         de consulta no puede cambiar nada y ve la fecha y el autor de cada
         escritura.
```

El malo es una lista de tareas. El regular nombra historias pero no dice qué se va a poder comprobar, y si a mitad del período una historia cambia, el Goal deja de servir. El bueno es un resultado que el tutor puede comprobar en el Encuentro, y sostiene un cambio de alcance: si la pantalla de modificación del bacheo se atrasa, el equipo puede renegociar cómo se muestra sin tocar el objetivo. Cada parte del bueno remite a una historia del caso ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)): consulta, HC-1 y HC-3; tramo, HC-2 y HC-4; bacheo, HC-5 y HC-6; consulta que no modifica, HC-7; fecha y autor, HC-8.

#### 5. Preguntas guía

- Tu compañero propone como Goal «Terminar las tareas de las tres porciones». ¿Qué le falta para ser un Sprint Goal, y cómo lo reescribirías para el período del Encuentro 3?
  *Pista:* el «qué no es» del primer bloque de la parte 2, y la versión «Bueno» de la parte 4.
- A las 45 h, la modificación del bacheo (HC-6) se complica. ¿Hay que cambiar el Sprint Goal? ¿Qué se puede cambiar sin tocarlo?
  *Pista:* la cita «without affecting the Sprint Goal» del primer bloque de la parte 2 y el párrafo que sigue al ejemplo de la parte 4.
- ¿Qué diferencia hay entre el Product Goal de la etapa y el Sprint Goal de un período?
  *Pista:* el último «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando no hay un período con un punto donde se comprueba lo hecho. En el Plan sí lo hay en cada Encuentro, y el Goal es esencial; no aplica a la extensión opcional `X`, que no tiene Encuentros.
  *Pista:* la fila E5, E6 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Login, API, Base de datos» | «En el Encuentro 3, un tutor da de alta un tramo y lo consulta» |
| Tres objetivos para un período, uno por perfil | Un solo objetivo, al que aportan los tres perfiles |
| «Avanzar con el bacheo» | «El tutor da de alta un bacheo sobre un tramo que ya existe» |

**Antipatrones.** Escribir el Goal después de repartir las tareas, como resumen de ellas; un Goal por persona; un Goal que nadie fuera del equipo puede comprobar; cambiar el Goal cada vez que una tarea se atrasa.

**Puntos clave.**
- El Sprint Goal es uno solo por período, y es un resultado.
- Se comprueba mirando el sistema, no la lista de tareas.
- El trabajo puede cambiar sin que cambie el Goal.
- En el Plan, el Goal del período del Encuentro 3 es el compromiso validado.

#### 7. Anexo

El artefacto no tiene archivo propio: se comenta aquí la frase del Goal.

| Campo | Pregunta que lo completa |
| --- | --- |
| Quién lo comprueba | ¿Quién, fuera del equipo, va a mirar el resultado? (en el Plan, el tutor en el Encuentro) |
| Qué puede hacer | ¿Qué acción va a poder hacer esa persona que hoy no puede? Un verbo observable |
| Sobre qué | ¿Sobre qué datos del caso? (tramo, bacheo, zonas y rutas) |
| Límite | ¿Qué queda explícitamente afuera? («sin geometría») |
| Historias | ¿Qué historias del período sostienen cada parte del Goal? |

**Lista de verificación.**
- [ ] Es una sola frase y un solo objetivo.
- [ ] Nombra a quien lo comprueba y lo que va a poder hacer.
- [ ] No nombra tecnologías ni capas.
- [ ] Cada parte remite a una historia del período.

**Fuentes.** La Scrum Guide (ver [T-N7.6.1](#t-n7-6-1)), «Commitment: Sprint Goal»; en este repositorio, `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1) y `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2.

<a id="t-n7-6-3"></a>
### T-N7.6.3 Sprint Backlog (opcional)

Marca PPS: opcional · Escenarios: E7 · Ejemplos: EJ-N7.1 (E, ver [T-N7.6.1](#t-n7-6-1)), EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué tres cosas forman el plan del período, por qué el objetivo va adentro y no al lado, y quién es dueño de ese plan.

**Qué se necesita.** El Sprint Goal de [T-N7.6.2](#t-n7-6-2), las historias elegidas ([T-N7.6.1](#t-n7-6-1)) y las tareas por capa de [U-N7.4](#u-n7-4).

El Sprint Backlog no es «la lista de cosas del Sprint»: es el objetivo, los ítems y el plan, juntos. El mapa del recorrido los dibuja en dos pasos separados, y su pregunta del paso 10 deja el objetivo afuera; la Scrum Guide los pone en un mismo artefacto, y esta guía sigue a la Scrum Guide. El Plan de Trabajo no nombra el Sprint Backlog, así que es opcional para la PPS; pero el cronograma del Plan ya trae, en horas, el cómo de cada período, y juntarlo con el Goal y las historias da un Sprint Backlog sin inventar nada.

#### 2. Definición

**¿Qué plan reúne el porqué, el qué y el cómo de este Sprint?**

**Respuesta: el Sprint Backlog, que reúne el Sprint Goal, los ítems elegidos y el plan para entregarlos.**

Resuelve tener a la vista, en un solo lugar, para qué se trabaja, qué se trabaja y cómo, de modo que el avance se pueda mirar cada día. La Scrum Guide: «The Sprint Backlog is composed of the Sprint Goal (why), the set of Product Backlog items selected for the Sprint (what), as well as an actionable plan for delivering the Increment (how).» Y de quién es: «The Sprint Backlog is a plan by and for the Developers.» Se actualiza durante todo el período y tiene que tener el detalle suficiente para inspeccionar el avance en el Daily Scrum ([T-N7.6.4](#t-n7-6-4)). **Qué no es:** una lista de trabajo separada del objetivo. El paso 10 del mapa (EJ-N7.1) pregunta «¿Cuál es el trabajo comprometido para cumplir el Sprint Goal?», y así el Goal queda afuera del artefacto; en la Scrum Guide es su primera parte. Tampoco es el Product Backlog ([T-N7.5.1](#t-n7-5-1)): el Product Backlog es todo el trabajo conocido del producto y lo ordena quien responde por él; el Sprint Backlog es la porción de un período, y es de los Developers.

En este proyecto, los Developers son los practicantes, y el análogo más cercano del Product Owner son los tutores que aprueban la lista priorizada ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). El Plan dice quién aprueba esa lista: «Tutor de la entidad con el de la facultad».

El artefacto que deja esta sección, el Sprint Backlog del período, es lo que usa la pregunta siguiente: ¿cómo vamos hacia el objetivo, y qué hay que ajustar? ([T-N7.6.4](#t-n7-6-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El plan visible del período: objetivo, historias y tareas por capa, con las horas del cronograma | C3: compromiso o Bloque; el cronograma de cada uno trae sus horas |
| E1, E2 | Las tareas por capa del tramo y del bacheo son el «cómo» del período del Encuentro 3 ([U-N7.4](#u-n7-4)) | C4: la superficie agrega tareas al alta del tramo |
| E3 | Fuera del compromiso: el plan de un período del Bloque 1 | C3: Bloque 1 |
| E4 | El plan del período del Encuentro 4 tiene a HC-9 y a la documentación | — |
| E5, E6 · No aplica | Extensión opcional `X`, sin períodos | — |

En C1 hay diferencia: la línea C tiene su propio plan y sus tareas por funcionalidad, que no son un Sprint Backlog; contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.1 (E, ver [T-N7.6.1](#t-n7-6-1)).** De este ejemplo se usa el paso 10, «Sprint Backlog», y el recuadro que lo une con el paso 9. El recuadro dice que el objetivo y el trabajo «se definen durante la misma reunión», y eso esta guía lo conserva; lo que corrige es la separación en dos pasos y la pregunta del paso 10, que deja el Goal afuera. La pregunta que lo reemplaza es la del temario, en la parte 2.

**EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1)).** El Sprint Backlog está en la página 12 del PDF.

**El paso del caso: el Sprint Backlog del período 33–51 h** (ILUSTRATIVO: la tabla es de esta guía; las historias son las del caso, y las horas, las del cronograma del Plan). Las tareas se nombran por capa, como las enseña [U-N7.4](#u-n7-4); su detalle es de EJ-N7.9.

```markdown
# Sprint Backlog · período 33–51 h (cierra en el Encuentro 3)

## Porqué: Sprint Goal
En el Encuentro 3, un tutor consulta zonas y rutas, da de alta y modifica un
tramo y un bacheo sin geometría, comprueba que la cuenta de consulta no puede
cambiar nada y ve la fecha y el autor de cada escritura.

## Qué: ítems elegidos del Product Backlog
| Historia | Perfil que la conduce |
| --- | --- |
| HC-1 Consultar zonas y rutas | A |
| HC-2 Dar de alta un tramo con su superficie | A |
| HC-3 Consultar un tramo y los tramos de una ruta | A |
| HC-4 Modificar un tramo | A |
| HC-5 Dar de alta un bacheo sobre un tramo | B |
| HC-6 Modificar un bacheo | B |
| HC-7 Quien consulta ve todo y no modifica | C |
| HC-8 Fecha y autor sin suplantación | C |

## Cómo: plan
| Hora | Qué se integra | Historias |
| --- | --- | --- |
| 39 h | Tramo en modelo y base, sin pantalla | HC-2 |
| 45 h | Bacheo integrado | HC-5 |
| 37–49 h | Autor en la entidad de ejemplo, el tramo y el bacheo | HC-8 |
| 46–49 h | Aceptación y usabilidad breve | HC-1 a HC-8 |
Cada historia, partida en tareas por capa (dominio, aplicación,
infraestructura, API y panel), en el orden del terminado.
```

Los perfiles son los del Plan (A, red, mapa y respaldo; B, inventario; C, acceso y trazabilidad); asignar cada historia a un perfil es criterio de esta guía. El cronograma del Plan no asigna una hora propia a HC-1, HC-3, HC-4, HC-6 ni HC-7: entran dentro de las horas 37–49 del cronograma, y el plan lo deja así, sin inventar una hora.

#### 5. Preguntas guía

- Te muestran un tablero con las tareas del período y ningún objetivo escrito. ¿Es un Sprint Backlog? ¿Qué le falta, y qué evento lo va a notar primero?
  *Pista:* la cita «(why) … (what) … (how)» del bloque de la parte 2 y su relación con el Daily Scrum.
- ¿Quién puede cambiar el plan del período a mitad de camino, y quién no?
  *Pista:* la cita «a plan by and for the Developers» y el párrafo de los roles, en la parte 2.
- El cronograma del Plan no dice a qué hora se integra HC-6. ¿Lo inventás para completar la tabla?
  *Pista:* el último párrafo de la parte 4.
- ¿Cuándo no aplica? Como artefacto con ese nombre, para la PPS es opcional: el Plan no lo pide. Su contenido sí se usa: el Goal es esencial y el cronograma del Plan ya trae el cómo. No aplica a la extensión `X`.
  *Pista:* el resumen ejecutivo, parte 1, y la fila E5, E6 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una lista de tareas sin objetivo arriba | El Goal arriba, las historias en el medio y el plan abajo |
| «Crear tabla SQL, crear API, crear pantalla», sin historia | Cada tarea colgada de su historia ([T-N7.4.2](#t-n7-4-2)) |
| El plan lo escribe el tutor y el equipo lo ejecuta | El plan lo escriben los practicantes, que son los Developers |

**Antipatrones.** Separar el objetivo del plan y perderlo de vista; cargar en el Sprint Backlog todo el Product Backlog; escribir el plan una vez y no actualizarlo; inventar horas que el cronograma no da.

**Puntos clave.**
- El Sprint Backlog son tres cosas: el Goal (porqué), los ítems (qué) y el plan (cómo).
- Es de los Developers, y cambia durante el período.
- En el Plan no tiene nombre, pero el cronograma ya da el cómo en horas.

#### 7. Anexo

El artefacto no tiene archivo propio: se comenta aquí la tabla de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Porqué | ¿Cuál es el Sprint Goal del período? (se copia de [T-N7.6.2](#t-n7-6-2)) |
| Qué | ¿Qué historias del Product Backlog se eligieron, en su orden? |
| Perfil | ¿Quién conduce cada historia? |
| Cómo · hora | ¿A qué hora del cronograma se integra cada parte? Sólo las horas que da el Plan |
| Cómo · tareas | ¿Qué tareas por capa pide cada historia? (remite a [U-N7.4](#u-n7-4)) |

**Lista de verificación.**
- [ ] El Goal está dentro del artefacto, en su primera parte.
- [ ] Cada ítem es una historia con su id.
- [ ] Cada tarea cuelga de una historia.
- [ ] Ninguna hora es inventada.
- [ ] Tiene detalle suficiente para mirar el avance cada día.

**Fuentes.** La Scrum Guide (ver [T-N7.6.1](#t-n7-6-1)), «Sprint Backlog»; en este repositorio, `02-Mapa-Conceptual/mapa-simple.png` (EJ-N7.1) y `01-Marco-De-Referencia/Caso-De-Estudio.md`, §3.2.

<a id="t-n7-6-4"></a>
### T-N7.6.4 Daily Scrum

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué mira el Daily Scrum, qué produce, y qué hace la misma función en el Plan de Trabajo: la apertura y el cierre de cada sesión y la reunión de seguimiento.

**Qué se necesita.** El Sprint Goal ([T-N7.6.2](#t-n7-6-2)) y el plan del período ([T-N7.6.3](#t-n7-6-3)).

La Scrum Guide pide una reunión de quince minutos por día de trabajo para mirar cómo se avanza hacia el objetivo y ajustar el plan. El Plan de Trabajo no tiene esa reunión diaria, porque el equipo trabaja por sesiones y de forma asincrónica; tiene, en cambio, una rutina que cumple la misma función: al abrir y al cerrar cada sesión, cada practicante lee lo que dejaron los otros y deja en la incidencia qué hizo, qué falta y qué necesita, y cada 8 h trabajadas hay una reunión de seguimiento corta. Esa rutina es parte del compromiso, y por eso el tema es esencial para la PPS. El mapa del recorrido (EJ-N7.1) no dibuja este evento: esta guía lo suma porque el Plan usa su análogo.

#### 2. Definición

**¿Cómo vamos hacia el objetivo del período y qué hay que ajustar?**

**Respuesta: el Daily Scrum, el evento corto en que los Developers miran el avance hacia el Sprint Goal y ajustan el plan.**

Resuelve que un problema aparezca el día en que nace y no en el Encuentro. La Scrum Guide: «The purpose of the Daily Scrum is to inspect progress toward the Sprint Goal and adapt the Sprint Backlog as necessary, adjusting the upcoming planned work.» Y su forma: «The Daily Scrum is a 15-minute event for the Developers of the Scrum Team.» La estructura la eligen los Developers, siempre que se centre en el avance hacia el Goal y deje un plan para el día siguiente; y no es el único momento para ajustar: «The Daily Scrum is not the only time Developers are allowed to adjust their plan.» **Qué no es:** la Sprint Review ([T-N7.6.5](#t-n7-6-5)). El Daily Scrum mira el avance, entre los Developers, todos los días; la Review mira el resultado del período entero, con quienes lo reciben, una vez al final. Tampoco es un informe al tutor: es de los Developers y para ellos.

**¿Qué hace, en el Plan de Trabajo, lo que el Daily Scrum hace en Scrum?**

**Respuesta: la apertura y el cierre de cada sesión, con la incidencia al día, y la reunión de seguimiento cada 8 h trabajadas.**

El Plan de Trabajo fija esta rutina en una tabla. La apertura y el cierre de sesión: «≤ 10 min cada una: leer el registro propio y de los otros; dejar en la incidencia qué hizo, qué falta, qué necesita». La reunión de seguimiento: «≤ 30 min cada 8 h trabajadas; costo de continuidad ~15 %: ~9 h de 60, ~29 de 200»; el **costo de continuidad** es el tiempo que se va en abrir y cerrar sesiones y en el seguimiento, y no en construir. El Plan agrega cómo puede ser esa reunión: «presencial, por videollamada o por escrito en el repositorio, con el tutor de la facultad cuando la facultad lo disponga». Y dónde queda registrado: «Incidencias + canal», con la herramienta todavía «a completar». Una **incidencia** es la ficha de un trabajo en la herramienta de seguimiento que elija el equipo (término de apoyo). Que esta rutina cumpla la función del Daily Scrum es criterio de esta guía, y la analogía es parcial: el Plan no la hace diaria ni le fija una modalidad; puede sumar al tutor de la facultad, cuando en la Scrum Guide el evento es sólo de los Developers; y reparte en dos lo que la Scrum Guide junta en uno, la nota de cada sesión y la reunión cada 8 h. **Qué no es:** un registro de horas. Una nota que sólo dice cuánto se trabajó («4 h en HC-5») no deja nada para ajustar: si no dice qué falta ni qué se necesita, el siguiente que abre sesión no puede seguir.

El artefacto que deja esta sección, la incidencia al día, es lo que usa la pregunta siguiente: ¿qué resultado dio el período, y qué se adapta? ([T-N7.6.5](#t-n7-6-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La rutina que mantiene el avance a la vista durante todo el período | C3: en el compromiso, unas 9 h de 60 se van en continuidad (abrir, cerrar y seguimiento); en las 200 h, unas 29 |
| E1, E2 | El registro de avance dice en qué capa quedó el tramo o el bacheo y qué falta para integrarlo | — |
| E3 | Fuera del compromiso: la misma rutina en el Bloque 1 | C3: Bloque 1 |
| E4 | El registro de avance de la última sesión antes del Encuentro 4 dice si el sistema levantó desde cero en otra computadora | — |
| E5, E6 · No aplica | Extensión opcional `X`, fuera del cronograma del Plan | — |

En C1 hay diferencia: la línea C no trae eventos de equipo; contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1)).** El Daily Scrum está en la página 10 del PDF. Se usa el párrafo de su propósito y el que dice que la estructura la eligen los Developers.

**El paso del caso: el registro de avance de una sesión y el seguimiento de las 40 h** (ILUSTRATIVO: el registro y la reunión son de esta guía; la forma «qué hizo, qué falta, qué necesita» y las horas salen del Plan). El practicante del perfil B, a las 41 h de su cuenta, cierra una sesión de trabajo sobre el bacheo. Escribe en la incidencia de HC-5:

```markdown
Cierre de sesión · perfil B · 41 h acumuladas · HC-5 Dar de alta un bacheo

Qué hice: el bacheo en el dominio y en la aplicación, con la regla «el tramo tiene que existir»
y sus pruebas unitarias en verde.
Qué falta: la persistencia y la prueba de integración contra la base; después,
la API. A las 45 h tiene que estar integrado (plan del período).
Qué necesito: que A confirme el nombre de la clave del tramo que usa el
bacheo; sin eso no cierro la persistencia.
Contra el Goal: «el tutor da de alta un bacheo» sigue en camino; la
modificación (HC-6) todavía no empezó.
```

La sesión siguiente del perfil A abre leyendo esa nota, y es ahí donde el plan se ajusta: A contesta la clave en la incidencia y B puede seguir. Si el atraso de HC-6 se sostiene, se trata en la reunión de seguimiento. Con unas 40 h acumuladas, los tres practicantes llegan a una de esas reuniones (una cada 8 h trabajadas); un orden posible, en no más de 30 minutos:

```markdown
Seguimiento · ~40 h · ≤ 30 min
1. ¿Cómo vamos hacia el Goal del Encuentro 3? Una línea por perfil.
2. ¿Qué bloquea? (la clave del tramo, ya resuelta en la incidencia)
3. ¿Qué cambia del plan? HC-6 pasa detrás de HC-8; el Goal no cambia.
```

El registro de avance es de los practicantes y para ellos. Al seguimiento puede sumarse el tutor de la facultad, cuando la facultad lo disponga, y eso también es parte de la analogía parcial: en la Scrum Guide, el Daily Scrum es de los Developers. Aun así, ninguna de las dos piezas es un informe de avance al tutor: sirven para ajustar el plan, y el resultado el tutor lo mira en el Encuentro ([T-N7.6.5](#t-n7-6-5)).

#### 5. Preguntas guía

- ¿Qué dejaste en la incidencia al cerrar tu última sesión? ¿Alguien que abre sesión después de vos puede ajustar su trabajo con eso?
  *Pista:* el segundo bloque de la parte 2, la cita del Plan y su «qué no es»; la nota de la parte 4.
- ¿Por qué la reunión de seguimiento no es la Sprint Review, aunque las dos miren cómo va el trabajo?
  *Pista:* el «qué no es» del primer bloque de la parte 2.
- Al seguimiento de las 40 h llega la noticia de que HC-6 se atrasa. ¿Qué cambia: el Goal o el plan?
  *Pista:* la cita del propósito en el primer bloque de la parte 2 y el punto 3 del seguimiento en la parte 4.
- ¿Cuándo no aplica? El evento de quince minutos diarios no aplica tal cual a un equipo que trabaja por sesiones sin días fijos; su función sí, y el Plan la cumple con la rutina de sesión y el seguimiento.
  *Pista:* la analogía parcial, al final del segundo bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Trabajé en el bacheo» | «Qué hice, qué falta, qué necesito», con la historia y las horas |
| El seguimiento repasa todo lo hecho, persona por persona, durante una hora | En 30 minutos como máximo: avance contra el Goal, bloqueos y cambios al plan |
| La nota se escribe para el tutor | La nota se escribe para quien abre la próxima sesión |

**Antipatrones.** Saltearse el registro de avance «porque mañana sigo yo»; usar el seguimiento para resolver el problema técnico en lugar de decidir quién lo resuelve; convertir la rutina en un informe de horas; esperar al Encuentro para decir que algo se atrasó.

**Puntos clave.**
- El Daily Scrum mira el avance hacia el Goal y ajusta el plan.
- En el Plan cumplen esa función el registro de avance de cada sesión, con qué hizo, qué falta y qué necesita, y el seguimiento cada 8 h.
- No es la Review: el avance no es el resultado.
- La incidencia al día es el punto 6 del terminado del Plan.

#### 7. Anexo

El artefacto no tiene archivo propio: se comenta aquí el registro de avance de una sesión.

| Campo | Pregunta que lo completa |
| --- | --- |
| Encabezado | ¿Qué perfil, cuántas horas acumuladas y qué historia? |
| Qué hice | ¿Qué quedó hecho en esta sesión, y en qué capa? |
| Qué falta | ¿Qué falta para integrar la historia, y para qué hora del plan? |
| Qué necesito | ¿Qué me bloquea, y de quién depende? |
| Contra el Goal | ¿Esto acerca o aleja el Sprint Goal? |

**Lista de verificación.**
- [ ] La nota tiene los tres campos del Plan: qué hizo, qué falta, qué necesita.
- [ ] Nombra la historia por su id.
- [ ] Lo que necesita dice de quién depende.
- [ ] El seguimiento no pasa de 30 minutos y termina con los cambios al plan.

**Fuentes.** La Scrum Guide (ver [T-N7.6.1](#t-n7-6-1)), «Daily Scrum».

<a id="t-n7-6-5"></a>
### T-N7.6.5 Sprint Review

Marca PPS: esencial · Escenarios: E7 · Ejemplos: EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué inspecciona la Sprint Review, con quién, qué decide, y por qué en el Plan de Trabajo su función la cumple el Encuentro 3.

**Qué se necesita.** El Sprint Goal ([T-N7.6.2](#t-n7-6-2)), el incremento con su terminado ([T-N7.5.3](#t-n7-5-3)) y el hito del Encuentro ([T-N7.7.1](#t-n7-7-1)).

Al final del período, el equipo muestra lo que salió a quienes lo reciben y, juntos, deciden qué sigue. Eso es la Sprint Review. No es una presentación ni una aprobación formal: es una sesión de trabajo donde lo que se mostró puede cambiar el Product Backlog. En el Plan de Trabajo, el Encuentro 3 cumple esa función: los tutores validan el compromiso y los practicantes declaran las horas previstas para lo que sigue. Por eso el tema es esencial para la PPS. El hito y la revisión van juntos, pero no son lo mismo: el hito es el punto en las horas; la revisión, lo que se hace en él.

#### 2. Definición

**¿Qué resultado dio el período y qué se adapta?**

**Respuesta: la Sprint Review, el evento en que el equipo y quienes reciben el trabajo inspeccionan el resultado del período y deciden qué cambia.**

Resuelve que lo que se aprendió al construir llegue al Product Backlog. La Scrum Guide: «The purpose of the Sprint Review is to inspect the outcome of the Sprint and determine future adaptations.» El equipo presenta los resultados, se habla del avance hacia el Product Goal, y el Product Backlog puede ajustarse. Y advierte: «The Sprint Review is a working session and the Scrum Team should avoid limiting it to a presentation.» Es el penúltimo evento del período, con un *timebox* de cuatro horas para un Sprint de un mes. Sólo se presenta lo que cumple el terminado: lo que no lo cumple vuelve al Product Backlog ([T-N7.5.3](#t-n7-5-3)). **Qué no es:** el Daily Scrum ([T-N7.6.4](#t-n7-6-4)), que mira el avance durante el período y entre los Developers; ni la Retrospective ([T-N7.6.6](#t-n7-6-6)), que mira la forma de trabajar y no el producto. Tampoco es una compuerta para entregar: la Scrum Guide dice que la Review «should never be considered a gate to releasing value».

**¿Qué hace, en el Plan de Trabajo, lo que la Sprint Review hace en Scrum?**

**Respuesta: el Encuentro 3, a las 51 h, donde se valida el compromiso.**

El cronograma del Plan dice qué pasa en él: «Encuentro 3: compromiso validado (consulta de zonas y rutas; tramo y bacheo sin geometría; consulta no modifica; fecha y autor desde la aplicación); declaración de horas previstas». Y la tarea 8, la de pruebas y aceptación, se aprueba con el «Criterio del compromiso validado en el encuentro 3». Las dos partes de la Review están: se inspecciona el resultado (el compromiso, contra lo que valida el Encuentro) y se adapta lo que sigue (las horas previstas para la ampliación). Que el Encuentro 3 cumpla la función de la Review es criterio de esta guía; la analogía es parcial, porque los otros tres Encuentros tienen otro propósito: el 1 deja el acta de la Fase 1 con el catálogo validado, el 2 confirma la estimación con el diseño y el 4 es la demostración final y la defensa. **Qué no es:** el hito. El Encuentro, como hito, no es trabajo ni tiene duración ([T-N7.7.1](#t-n7-7-1)); la revisión es la reunión que ocurre en ese hito.

El artefacto que deja esta sección, el compromiso validado con sus ajustes, es lo que usa la pregunta siguiente: ¿cómo trabajamos mejor el próximo período? ([T-N7.6.6](#t-n7-6-6)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La revisión que cierra el período del compromiso y decide qué sigue | C3: en el compromiso, el Encuentro 3; en los Bloques 1 y 2, los Encuentros de ampliación 1 y 2 |
| E1, E2 | El tutor da de alta y modifica un tramo y un bacheo sin geometría, en vivo | C4: el tramo se muestra con su superficie |
| E3 | Fuera del compromiso: el Encuentro de ampliación 1 revisa la edición desde QGIS con autor | C3: Bloque 1 |
| E4 | No es este Encuentro: levantar el sistema en otra computadora se demuestra en el período siguiente | — |
| E5, E6 · No aplica | Extensión opcional `X`, sin Encuentro propio | — |

En C1 hay diferencia: la línea C no trae este evento; contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1)).** La Sprint Review está en la página 10 del PDF. El incremento está en las 12 y 13: el párrafo que dice qué se presenta en la Review, y la frase «gate», están en la 13.

**El paso del caso: la agenda del Encuentro 3 como Sprint Review** (ILUSTRATIVO: la agenda es de esta guía; lo que se valida y la declaración de horas salen del Plan).

```markdown
# Encuentro 3 · 51 h · revisión del período 33–51 h

1. El Goal del período, leído en voz alta (T-N7.6.2).
2. Lo que cumple el terminado, en vivo, con el tutor a cargo de las manos:
   - consulta de zonas y rutas, y de un tramo y los tramos de una ruta
     (HC-1, HC-3);
   - alta y modificación de un tramo, sin geometría (HC-2, HC-4);
   - alta y modificación de un bacheo (HC-5, HC-6);
   - la cuenta de consulta intenta cambiar algo y no puede (HC-7);
   - fecha y autor de cada escritura (HC-8).
3. Lo que no cumple el terminado: no se muestra; vuelve al Product Backlog,
   con el motivo.
4. ¿Qué cambió alrededor? Lo que el tutor aprendió al usarlo.
5. ¿Qué se adapta? Orden del Product Backlog para los Bloques; declaración
   de horas previstas.
```

El punto 3 es el que más cuesta: si HC-6 quedó sin la prueba de integración, no se muestra «casi terminada». Vuelve al Product Backlog y el compromiso se valida con lo que sí cumple, o no se valida. El punto 4 es lo que hace de la reunión una sesión de trabajo y no una presentación.

#### 5. Preguntas guía

- En el Encuentro 3, el equipo muestra diapositivas con lo que hizo y el tutor dice «muy bien». ¿Hubo Sprint Review? ¿Qué faltó?
  *Pista:* la cita «working session» del primer bloque de la parte 2 y los puntos 2 y 4 de la agenda de la parte 4.
- HC-6 anda pero no tiene su prueba de integración. ¿Se muestra en la revisión?
  *Pista:* la frase sobre el terminado del primer bloque de la parte 2 y el párrafo que sigue a la agenda.
- ¿Por qué el Encuentro 2 no es la Review del período 17–32 h, si también es un Encuentro?
  *Pista:* la analogía parcial del segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando no hay quien reciba el trabajo ni un resultado del período que mirar. En el Plan, el Encuentro 3 sí lo tiene; el período del Encuentro 1, que termina con el acta de la Fase 1 y el catálogo validado, no entrega un incremento de software.
  *Pista:* lo que hace cada Encuentro, en el segundo bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una presentación con capturas y un «muy bien» | El tutor usa el sistema y lo que aprende cambia el Product Backlog |
| Se muestra HC-6 «casi lista» | HC-6 vuelve al Product Backlog con su motivo |
| La reunión termina sin decisiones | Termina con el orden de lo que sigue y las horas previstas |

**Antipatrones.** Confundir la Review con el seguimiento y llegar al Encuentro con el detalle de cada tarea; mostrar lo que no cumple el terminado; tratarla como un examen que se aprueba o se desaprueba, sin adaptar nada; confundir el hito (el Encuentro) con la reunión.

**Puntos clave.**
- La Review inspecciona el resultado del período y decide qué se adapta.
- Es una sesión de trabajo con quien recibe el producto, no una presentación.
- En el Plan, la cumple el Encuentro 3: compromiso validado y horas previstas.
- Sólo se muestra lo que cumple el terminado.

#### 7. Anexo

El artefacto no tiene archivo propio: se comenta aquí la agenda de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Goal | ¿Qué resultado prometió el período? |
| Lo que cumple | ¿Qué historias cumplen el terminado, y cómo las usa quien las recibe? |
| Lo que no cumple | ¿Qué historias vuelven al Product Backlog, y por qué? |
| Lo que cambió | ¿Qué aprendió quien recibe el trabajo, o qué cambió en su entorno? |
| Adaptación | ¿Qué cambia en el orden del Product Backlog y en las horas previstas? |

**Lista de verificación.**
- [ ] Cada historia mostrada cumple el terminado ([T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3), en la guía 2).
- [ ] Quien recibe el trabajo lo usa, no sólo lo mira.
- [ ] Lo que no cumple quedó anotado con su motivo.
- [ ] La reunión deja al menos una decisión sobre el Product Backlog.

**Fuentes.** La Scrum Guide (ver [T-N7.6.1](#t-n7-6-1)), «Sprint Review» e «Increment».

<a id="t-n7-6-6"></a>
### T-N7.6.6 Retrospective (opcional)

Marca PPS: opcional · Escenarios: E7 · Ejemplos: EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué mira la Retrospective, qué deja, y por qué no es la Review.

**Qué se necesita.** La Review del período ([T-N7.6.5](#t-n7-6-5)).

La Review pregunta por el producto; la Retrospective, por la forma de trabajar. Cierra el período: el equipo mira cómo trabajó, qué salió bien, qué problemas tuvo y cómo los resolvió, y elige una o dos mejoras que puede llevar al período siguiente. En el texto del Plan de Trabajo no aparece la palabra, y su tabla de rutinas no trae una reunión con ese propósito; lo más cercano, las lecciones aprendidas que se exponen al final del trabajo, no cumple esa función (parte 2). Por eso es opcional para la PPS. Un equipo que la hace al cerrar un Encuentro puede mejorar justo lo que el Plan le pide sostener: la rama corta y el registro de avance al día.

#### 2. Definición

**¿Cómo trabajamos mejor el próximo período?**

**Respuesta: la Sprint Retrospective, el evento que cierra el período y planifica cómo mejorar la calidad y la efectividad del trabajo.**

Resuelve que el equipo no repita los mismos tropiezos en cada período. La Scrum Guide: «The purpose of the Sprint Retrospective is to plan ways to increase quality and effectiveness.» El equipo revisa cómo fue el período en personas, interacciones, procesos, herramientas y definición de terminado, y elige las mejoras más útiles; las de más impacto se atacan cuanto antes y pueden sumarse al Sprint Backlog del período siguiente. «The Sprint Retrospective concludes the Sprint.» Su *timebox* es de tres horas para un Sprint de un mes. **Qué no es:** la Review ([T-N7.6.5](#t-n7-6-5)). La Review inspecciona el resultado, el producto; la Retrospective inspecciona la forma de trabajar. Tampoco es el refinamiento del backlog ([T-N7.5.2](#t-n7-5-2)), que el mapa del recorrido (EJ-N7.1) pone como un paso después de ella: el refinamiento es continuo y trata de los ítems, no del equipo.

**Sin análogo en el Plan.** Se buscó en el texto completo del Plan de Trabajo, sin distinguir mayúsculas, «retrospec», «sprint», «daily», «planning», «scrum master», «product owner» y «mejora continua»: ninguno aparece (2026-12-09). Lo más cercano es la tarea 10, que pide exponer ante el equipo técnico del organismo y la facultad «los logros, las dificultades y las lecciones aprendidas». No es un análogo: es una exposición final ante terceros, cuando el trabajo ya terminó, y no una mejora que el equipo se lleva al período siguiente. Lo que se puede afirmar es eso: en el texto del Plan no aparece una reunión con este propósito.

El artefacto que deja esta sección, una o dos mejoras con su dueño, entra al plan del período siguiente: el recorrido vuelve al Product Backlog y al Sprint Planning ([T-N7.6.1](#t-n7-6-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Una mejora concreta al cerrar cada período | C3: en el compromiso, al cerrar los Encuentros 1 a 3; en los Bloques, al cerrar cada Encuentro de ampliación |
| E1, E2 | Si el tramo o el bacheo se integraron tarde, se mira por qué (por ejemplo, ramas que pasaron de 8 h) | — |
| E3 | Fuera del compromiso: lo mismo en el Bloque 1 | C3: Bloque 1 |
| E4 | Después del Encuentro 4 no hay otro período en el compromiso: la Retrospective sólo sirve si sigue la ampliación | C3: sólo con los Bloques 1 y 2 de la ampliación |
| E5, E6 · No aplica | Extensión opcional `X` | — |

En C1 hay diferencia: la línea C no trae este evento; contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1).

#### 4. Ejemplos concretos

**EJ-N7.11 (E, ver [T-N7.6.1](#t-n7-6-1)).** La Retrospective está en la página 11 del PDF.

**El paso del caso: una Retrospective al cerrar el Encuentro 3** (ILUSTRATIVO: la Retrospective y sus hallazgos son de esta guía; la regla de la rama corta sale del Plan). En el período 33–51 h, el bacheo se integró a las 47 h y no a las 45; el registro de avance de dos sesiones quedó sin el «qué necesito».

```markdown
# Retrospective · período 33–51 h · ≤ 1 h

¿Qué salió bien?
- El tramo se integró a las 39 h, como decía el plan.
¿Qué problemas tuvimos?
- La rama del bacheo duró 11 h de trabajo: pasó el tope del Plan
  («Rama ≤ 8 h de trabajo del autor y ≤ 7 días corridos»).
- Dos notas de cierre sin «qué necesito»: la clave del tramo se pidió tarde.
¿Qué cambiamos en el próximo período? (una o dos mejoras, con dueño)
1. Partir cada historia en ramas de ≤ 8 h antes de empezar. Dueño: B.
2. La apertura de sesión empieza por leer los «qué necesito» de los otros.
   Dueño: cada uno.
→ Las dos van al Sprint Backlog del período 52–60 h.
```

La regla de la rama corta es del Plan: «Rama ≤ 8 h de trabajo del autor y ≤ 7 días corridos»; se enseña en el complemento de Entorno ([U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)). Que la reunión dure una hora es criterio de esta guía, no una cuenta: la Scrum Guide da tres horas como máximo para un Sprint de un mes y dice que en períodos más cortos el evento suele ser más corto. Lo que cuesta: una hora es cerca del 5 % de un período de 19 h, y se suma al ~15 % que ya se va en continuidad ([T-N7.6.4](#t-n7-6-4)).

#### 5. Preguntas guía

- Al cerrar el Encuentro 3, alguien propone «hacer una Retrospective» y empieza a repasar qué historias faltaron. ¿Es una Retrospective? ¿De qué reunión es ese repaso?
  *Pista:* el «qué no es» del primer bloque de la parte 2.
- ¿Por qué la Retrospective termina con una o dos mejoras con dueño y no con una lista larga de problemas?
  *Pista:* la frase sobre las mejoras de más impacto, en el primer bloque de la parte 2, y el último punto del ejemplo de la parte 4.
- ¿Podés afirmar que el Plan de Trabajo nunca menciona una Retrospective?
  *Pista:* el párrafo «Sin análogo en el Plan», al final de la parte 2.
- ¿Cuándo no aplica? Cuando no hay un período siguiente donde aplicar la mejora: después del Encuentro 4, si no sigue la ampliación. Para la PPS es opcional en todos los casos.
  *Pista:* la fila E4 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Nos fue bien, hay que comunicarse más» | «La rama del bacheo duró 11 h: partir cada historia en ramas de ≤ 8 h. Dueño: B» |
| Diez problemas y ninguna decisión | Una o dos mejoras, con dueño, que entran al plan siguiente |
| Se repasa qué historias faltaron | Se repasa cómo se trabajó: ramas, notas, herramientas, terminado |

**Antipatrones.** Convertirla en una segunda Review; buscar culpables en lugar de cambios; anotar mejoras sin dueño; no llevar la mejora al plan del período siguiente.

**Puntos clave.**
- La Retrospective mira la forma de trabajar, no el producto.
- Cierra el período y deja una o dos mejoras con dueño.
- Para la PPS es opcional: en el texto del Plan no tiene análogo.

#### 7. Anexo

El artefacto no tiene archivo propio: se comenta aquí el acta de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Período | ¿Qué período se mira, entre qué Encuentros? |
| Qué salió bien | ¿Qué conviene repetir? |
| Problemas | ¿Qué costó, con un dato (horas, ramas, notas) y no con una impresión? |
| Mejoras | ¿Qué una o dos cosas cambiamos, y quién se hace cargo? |
| Destino | ¿En qué plan entran? (el Sprint Backlog del período siguiente) |

**Lista de verificación.**
- [ ] Habla de la forma de trabajar, no de las historias.
- [ ] Cada problema tiene un dato.
- [ ] Cada mejora tiene dueño.
- [ ] Las mejoras entran al plan del período siguiente.

**Fuentes.** La Scrum Guide (ver [T-N7.6.1](#t-n7-6-1)), «Sprint Retrospective».

<a id="g3-pruebas"></a>
## Las pruebas en la línea tradicional

Marca PPS: esencial (T-N5.6.2, complementario)

**Qué es.** Los capítulos anteriores bajaron el problema del organismo hasta las historias con sus criterios ([U-N7.3](#u-n7-3)), las tareas por capa ([U-N7.4](#u-n7-4)) y el backlog con su terminado ([U-N7.5](#u-n7-5)). Falta demostrar que la porción cumple. Este capítulo no enseña a probar: eso lo enseña la guía 2, que es la dueña de cada tema que aquí se usa. Lo que hace es **aplicar** esos temas a la línea B, el desarrollo tradicional, sobre la misma historia que siguió toda la guía: HC-2, el alta de un tramo con su superficie, del [caso de estudio](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias). Cada sección resume lo que toma, lo aplica a HC-2 y remite al tema dueño.

**Para quién.** El practicante de cualquiera de los tres perfiles del Plan de Trabajo de la PPS (la práctica profesional supervisada para la que se escriben estas guías), en tres escenarios del [marco](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios): E7, del problema a las tareas del equipo, que pregunta «con qué criterio de terminado» se construye; E1, el alta de un tramo; y E2, el alta de un bacheo.

**Qué deja.** Los dos campos de la plantilla de historia que quedaron para este capítulo, «Casos que demuestran cada criterio» y «Estado frente al terminado», completos para HC-2; la prueba que lleva cada tarea por capa; y de dónde sale cada campo del plan de pruebas de la porción. Se comprueba completando los mismos dos campos para HC-5, el alta del bacheo, con el informe de aceptación de la guía 2, y con el punto 1 de la definición de terminado: la demostración ante un compañero.

**Qué hay que saber antes.**
- De esta guía: [T-N7.3.4](#t-n7-3-4) (el criterio «dado, cuando, entonces»), [U-N7.4](#u-n7-4) (las tareas por capa) y [T-N7.5.3](#t-n7-5-3) (el incremento y el terminado).
- De la guía 2: [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4) («La prueba depende de la capa»), [U-N5.6](../02-Pruebas/Pruebas.md#u-n5-6) («Del criterio al caso; terminado») y [U-N5.7](../02-Pruebas/Pruebas.md#u-n5-7) («Plan, usabilidad y defectos»). No hace falta haber corrido sus ejemplos: este capítulo lee sus salidas.

**Secciones.** [8.1 De la historia al caso](#g3-pruebas-1) · [8.2 Qué prueba lleva cada tarea](#g3-pruebas-2) · [8.3 El plan de pruebas de la línea](#g3-pruebas-3) · [8.4 Ver fallar la prueba antes de aceptarla, y cerrar con el terminado](#g3-pruebas-4)

En C1, el método, hay diferencia: en la línea C, el desarrollo guiado por especificaciones (SDD), los casos no salen de la historia sino de la especificación, y toda prueba generada con IA se ve en rojo antes de aceptarla ([T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2)). Contraste con C: [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1); las pruebas de la línea C, en [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4): se leen como contraste, no como continuación de esta guía.

<a id="g3-pruebas-1"></a>
### 8.1 De la historia al caso

Marca PPS: esencial (la de T-N5.6.1) · complementario (la de T-N5.6.2) · Escenarios: E7, E1, E2 · Ejemplos: EJ-N7.7 (AC, ver [T-N7.3.4](#t-n7-3-4)) · EJ-N5.9 (AC, guía 2: ver [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1)) · EJ-N5.6 (E, guía 2: ver [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1))

**Resumen.** En la línea B, el caso de prueba sale de dos lugares: de los criterios de la historia y de la tarea 8 del Plan de Trabajo, que pide «Ejecutar las pruebas de aceptación del criterio de cierre del compromiso, con cada prueba vinculada a su historia». La regla que separa los dos papeles es de la guía 2: el criterio pertenece a la historia; el caso, a la prueba. Un **caso de prueba** es la verificación instrumentada de un criterio: con qué datos, desde qué estado y qué resultado observable decide si pasó; se nombra `TC-` y un número que no cambia. La **matriz criterio → caso** es la tabla que va de cada criterio a las pruebas que lo verifican, y dice si cada una mira todo su «entonces» o sólo una parte. Las dos se definen en [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1).

**Aplicación a la porción.** EJ-N7.7 dejó HC-2 con sus seis criterios numerados HC-2.1 a HC-2.6 y su campo «Casos que demuestran cada criterio» en blanco, «se completa en el capítulo 8». La guía 2 ya armó la matriz de HC-2 y la corrió contra la base (EJ-N5.9). El campo se llena leyendo su informe de aceptación, no adivinando. Los niveles nombran las capas de la guía 1 (Domain, Application, la API) y PostGIS, la extensión geográfica de PostgreSQL, la base del caso:

| Criterio | Caso que cubre todo el «entonces» | Nivel | Resultado en el informe | Vista en rojo |
| --- | --- | --- | --- | --- |
| HC-2.1 | TC-201, con una prueba nueva de EJ-N5.9 | integración: API y PostGIS | pasó | no; la de la guía 1 (EJ-N3.3) sí, pero cubre una parte |
| HC-2.2 | TC-202 | integración: API y PostGIS; unitaria de Application | pasó | sí, en la guía 1 (EJ-N1.13 y EJ-N3.3) |
| HC-2.3 | TC-203, con una prueba nueva de EJ-N5.9 | integración: API y PostGIS | pasó | sí, en la guía 2 (EJ-N5.9, falla D1) |
| HC-2.4 | TC-205, el destino igual al origen | unitaria: Domain | pasó | sí, en la guía 2 (EJ-N5.9, falla D2) |
| HC-2.5 | TC-206 y TC-207, con pruebas nuevas de EJ-N5.9 | integración: API y PostGIS | pasó | sí, en la guía 2 (EJ-N5.9, fallas D3 y D4) |
| HC-2.6 | TC-208 | integración: API y PostGIS; unitaria de Application | pasó | sí, en la guía 1 (EJ-N1.17 y EJ-N3.3) |

La última columna dice si la prueba que cubre todo se vio fallar alguna vez en las `SALIDA.md` de los ejemplos; por qué importa está en [8.4](#g3-pruebas-4).

La fila de HC-2.4 muestra por qué el criterio no se toca. Las pruebas de TC-204 rechazan un destino *menor* que el origen y no prueban el *igual*; lo cubre TC-205. La falla provocada A de EJ-N7.7 cambia «igual o menor» por «menor» en una copia del criterio: la historia sigue pareciendo correcta, pero «deja de pedir que se rechace el tramo de largo cero», y TC-205 se queda sin criterio que demostrar. La verificación de EJ-N7.7 lo detecta porque compara el texto con el del caso palabra por palabra.

Cuando el pedido llega sin historia escrita, los criterios hay que deducirlos antes de escribir casos: es la lectura complementaria [T-N5.6.2](../02-Pruebas/Pruebas.md#t-n5-6-2). En el caso no hace falta, porque las nueve historias llegan dadas.

**Dónde se aprende.** [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1): el caso, la matriz y la prueba que cubre todo el criterio. [T-N5.6.2](../02-Pruebas/Pruebas.md#t-n5-6-2): del pedido contado en desorden a los criterios.

**Para comprobarlo.** Completá el campo «Casos que demuestran cada criterio» de HC-5 (cuatro criterios). *Pista:* `Informe-De-Aceptacion.md` de EJ-N5.9, sección 3, los bloques HC-5.1 a HC-5.4; tomá sólo las filas que dicen «todo».

**Fuentes.** En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.7-Historias-Tramo-Bacheo/` (`Historias-Tramo-Bacheo.md`; `SALIDA.md`, «Falla provocada A»); `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/` (`Informe-De-Aceptacion.md`, corrida del 2026-12-10, en `00047e9`). *Test Cases* de Lab-Documentos, en el repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Cases.md`, en `82b2fe1`, consultado el 2026-12-09, por [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1).

<a id="g3-pruebas-2"></a>
### 8.2 Qué prueba lleva cada tarea

Marca PPS: esencial (la de T-N5.1.4) · Escenarios: E7, E1 · Ejemplos: EJ-N7.9 (AC, ver [T-N7.4.2](#t-n7-4-2))

**Resumen.** En [U-N7.4](#u-n7-4), cada tarea de una historia dice «está hecha cuando» pasa una prueba. Qué clase de prueba es la decide la capa donde vive lo que la tarea construye: la guía 2 lo vuelve regla en [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4), «la pregunta de cada prueba se contesta en la capa más adentro donde vive lo que pregunta». Una **unitaria** prueba una pieza sola, sin base ni red; una prueba de **integración** junta piezas reales, en el mismo proceso o contra la base. En la línea B, la prueba se escribe junto con el código de la tarea, y no al final de la historia.

**Aplicación a la porción.** Las cinco tareas por capa de HC-2 que dejó EJ-N7.9 (la tabla entera, en [T-N7.4.2](#t-n7-4-2)), con la prueba que les da la tabla de [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4):

| Tarea de EJ-N7.9 | Capa | Prueba que lleva | Dónde se aprende |
| --- | --- | --- | --- |
| HC-2-t1, las reglas del tramo | Dominio | Unitaria pura: entrada y salida, sin dobles | [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2) (EJ-N5.7) |
| HC-2-t2, el caso de uso del alta | Aplicación | Unitaria con dobles de los puertos: objetos de prueba que ocupan el lugar de lo que el caso de uso pregunta afuera, como la base | [T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2) |
| HC-2-t3, guardar y preguntar por la ruta | Infraestructura y base | Integración contra PostgreSQL con PostGIS real | [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4) (EJ-N5.8) |
| HC-2-t4, publicar el alta | API | Integración en proceso, contra la base en contenedor: la aplicación arrancada dentro de la prueba | [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) |
| HC-2-t5, la pantalla del alta | Panel | bUnit, que prueba el componente sin navegador, o de punta a punta (E2E) | [U-N5.5](../02-Pruebas/Pruebas.md#u-n5-5) |

El orden de la tabla es el del terminado del Plan, puntos 2 y 3, que cita [T-N7.4.2](#t-n7-4-2): la regla con sus unitarias, después la API con su prueba de integración, y por último la pantalla. Las tareas de cierre (t6 a t8) no llevan una prueba de capa: t6 es la aceptación ([8.4](#g3-pruebas-4)).

La tabla de 8.1 lo confirma desde el otro lado: los seis criterios de HC-2 quedaron demostrados con pruebas de Domain, de Application y de la API contra la base, y el informe de EJ-N5.9 no leyó ninguna suite del panel. Las pruebas de t5 miran los mismos criterios desde la pantalla (EJ-N7.9: «Los seis, vistos por la persona de carga»), pero la aceptación no las necesitó: ningún criterio pidió la pantalla. La prueba que cubre todo quedó en Domain (HC-2.4), en Application (HC-2.2 y HC-2.6) o en la API con la base (HC-2.1, HC-2.3 y HC-2.5).

**Dónde se aprende.** [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4): la tabla capa → prueba, y por qué en el esquema clásico la misma regla sólo se prueba con base.

**Para comprobarlo.** ¿Qué prueba lleva la tarea de HC-5 que comprueba que el bacheo cae dentro del tramo, y en qué capa vive esa regla? *Pista:* la fila E2 de la parte 3 de [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4).

**Fuentes.** En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md`, secciones 3 y 4; `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Informe-De-Aceptacion.md`, «Suites leídas», en `00047e9`.

<a id="g3-pruebas-3"></a>
### 8.3 El plan de pruebas de la línea

Marca PPS: esencial (la de T-N5.7.1 y T-N5.7.2) · Escenarios: E7, E1, E2 · Ejemplos: EJ-N7.8 (AC, ver [T-N7.5.1](#t-n7-5-1)) · EJ-N7.10 (AC, ver [T-N7.7.2](#t-n7-7-2)) · EJ-N5.6 (E, guía 2: ver [T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1); aquí, *Test Plan*) · el plan modelo de [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1) (ILUSTRATIVO)

**Resumen.** El plan de pruebas contesta, antes de probar, qué se prueba en cada nivel, qué se decidió no probar y quién lo aceptó, y cuándo se puede decir que la prueba terminó. Se escribe en una página con `Plantilla-Plan-De-Pruebas.md`, que es de la guía 2 y se comenta en [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1). En la línea B, el plan se escribe con las historias del compromiso y se ejecuta al cierre del compromiso. La tarea 8 del Plan de Trabajo reparte el trabajo entre «los tres, cada uno sobre su porción; B, como referente de pruebas»: esa B es el perfil B del practicante, no la línea B ([marco, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)).

**Aplicación a la porción.** Cada campo de la plantilla sale de algún lugar. Cuatro, y la usabilidad que cruza dos, salen de lo que ya dejó esta guía:

| Campo del plan | De dónde sale en la línea B |
| --- | --- |
| 1. Alcance y porción | Las historias que el Product Backlog pone en el compromiso (EJ-N7.8, ver [T-N7.5.1](#t-n7-5-1)), por id y sin copiar sus criterios |
| 2. Niveles | La tabla de [8.2](#g3-pruebas-2), más la aceptación y la usabilidad |
| 4. Entrada y salida | La salida es el informe de aceptación con todas las historias «aceptada»; el terminado se mira aparte ([8.4](#g3-pruebas-4)) |
| 5. Casos por criterio | La matriz de [8.1](#g3-pruebas-1): el plan remite a ella y no lista casos |
| Usabilidad, en 2 y 4 | La que pide la tarea 8: «una prueba de usabilidad guiada breve —una tarea: dar de alta un tramo y un bacheo— con un usuario de carga del organismo», conducida como en [T-N5.7.2](../02-Pruebas/Pruebas.md#t-n5-7-2) |

Otros tres salen del Plan y de la guía 2. El entorno (campo 6) es el del informe de EJ-N5.9: el SDK que fija `global.json` (10.0.403 en esa corrida) y la imagen `postgis/postgis:18-3.7`. Los defectos (campo 7) van donde los pide la tarea 8: «registrar en el gestor de incidencias los defectos encontrados y su solución», con el registro de EJ-N5.10 ([T-N5.7.2](../02-Pruebas/Pruebas.md#t-n5-7-2)). Las métricas (campo 8) son las que define la tarea 4 del Plan, verificadas como en [T-N5.7.3](../02-Pruebas/Pruebas.md#t-n5-7-3).

Las exclusiones (campo 3) y las firmas (campo 9) no salen de esta guía: las decide el equipo y las acepta el tutor de la entidad, por criterio de la guía 2. La usabilidad no es una exclusión del equipo. Si un contraste no se sostiene, los dos tutores pueden trasladar al Bloque 1 «la prueba de usabilidad, que se reemplaza por una revisión guiada de las pantallas con el tutor de la entidad»: es un traslado que pacta el Plan, y es el riesgo R-2 de EJ-N7.10. El plan lleno de las porciones del tramo y del bacheo está en la parte 4 de [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1). Es ILUSTRATIVO, y no se copia aquí.

El plan tiene fecha. En el plan por horas de la porción B (EJ-N7.10, ver [T-N7.7.2](#t-n7-7-2)), la aceptación y la usabilidad breve caen entre las 46 y las 49 h, antes del Encuentro 3, a las 51 h, donde se valida el compromiso. El plan se firma antes de la primera corrida de la porción, así que llega mucho antes de las 46 h.

**Dónde se aprende.** [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1): el plan de una página y sus campos. [T-N5.7.2](../02-Pruebas/Pruebas.md#t-n5-7-2): la usabilidad breve y el registro de defectos (EJ-N5.10, AC, guía 2).

**Para comprobarlo.** En el plan de tu porción, ¿qué fila de la sección 4 deja de cumplirse si queda abierto un defecto mayor, y quién puede firmar la excepción? *Pista:* «Leído contra los informes que ya corrieron», en la parte 4 de [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1).

**Fuentes.** `Plantilla-Plan-De-Pruebas.md`, de la guía 2 ([T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1)). *Test Plan* de Lab-Documentos, en el repositorio público `hdcm-dev/Lab-Documentos`, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/60-Desarrollo/Test-Plan.md`, en `82b2fe1`, consultado el 2026-12-09. En este repositorio: `Ejemplos/03-Tradicional/EJ-N7.8-Backlog-Priorizado/` y `Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/Plan-Por-Horas-Porcion-B.md`, sección 2.

<a id="g3-pruebas-4"></a>
### 8.4 Ver fallar la prueba antes de aceptarla, y cerrar con el terminado

Marca PPS: esencial (la de T-N5.2.1, T-N5.6.3 y T-N5.6.4) · Escenarios: E7, E1, E2 · Ejemplos: EJ-N5.9 (AC, guía 2: ver [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)) · EJ-N7.9 (AC, ver [T-N7.4.2](#t-n7-4-2))

**Resumen.** Dos controles cierran la historia. El primero: una prueba en verde no demuestra nada hasta que se la vio fallar, rompiendo a propósito lo que verifica; la plantilla del caso de prueba ([T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1), anexo) lo pide en su campo «Vista en rojo», que enseña [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2). El segundo: una historia **aceptada** cumple sus criterios; una historia **terminada** cumple, además, los seis puntos de la definición de terminado del Plan, que [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) cita enteros. Sólo el punto 1 habla de los criterios.

**Aplicación a la porción.** *Ver fallar.* En la corrida de EJ-N5.9, la prueba que se vio fallar es la de HC-5: sin la regla del rango del bacheo, la API acepta el km 13 y fallan los casos de TC-502 (falla provocada C). En HC-2, las pruebas que cubren HC-2.2 y HC-2.6 se vieron fallar en la guía 1 (la última columna de [8.1](#g3-pruebas-1)); la prueba nueva de TC-201, la que cubre todo HC-2.1, todavía no. Las de HC-2.3, HC-2.4 y HC-2.5 (TC-203, TC-205, TC-206 y TC-207) se vieron fallar en la falla provocada D de EJ-N5.9, un cambio de una línea por caso en una copia (`SALIDA.md`, corrida del 2026-12-10). Sin «RN, RH o RI» en el mensaje, TC-203 falla y las dos pruebas de la cadena que cubren una parte siguen en verde, porque no miran el mensaje; con `<` en lugar de `<=`, falla TC-205 y TC-204 sigue en verde; sin `[Required]` en la progresiva de destino, o sin el catálogo de superficies, TC-206 y TC-207 fallan con un 500 en lugar del 400. Así se cumple, para cinco de los seis criterios, el de la guía 2: «Cada prueba que cubre todo se vio fallar alguna vez» ([T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1), lista de control). La parte «sin guardar nada» de TC-206 y TC-207 no se vio fallar sola: el 500 corta el caso antes. TC-203 es el ejercicio de abajo: la falla D1 es una respuesta.

*Cerrar.* El campo «Estado frente al terminado» de HC-2, leído de `Definicion-De-Terminado.md` de EJ-N5.9 y cruzado con las tareas de cierre de EJ-N7.9:

| Punto | Estado de HC-2 | Tarea que lo cierra (EJ-N7.9) |
| --- | --- | --- |
| 1. Criterios, demostrados ante un compañero | Los seis cumplen; la demostración, pendiente | HC-2-t6 |
| 2. Regla en aplicación, con unitarias | Cumple | HC-2-t1, HC-2-t2 |
| 3. API con prueba de integración; después, la pantalla | Cumple | HC-2-t3 a HC-2-t5 |
| 4. Revisada, integrada y levantada desde cero | No se puede mostrar desde el repositorio | HC-2-t7 (el arranque es HC-9) |
| 5. Fecha y autor en toda escritura | No cumple en este paso | Ninguna: lo pide HC-8, en la etapa I4 del caso ([marco, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| 6. Documentación y registro de avance | Parcial | HC-2-t8 |

HC-2 queda **aceptada y no terminada**. Lo que falta coincide con las tareas de cierre de EJ-N7.9 y con otra historia, HC-8: la tabla de tareas ya lo anticipaba. «No se puede mostrar desde el repositorio» no quiere decir que no se haya hecho: quiere decir que la lista no lo demuestra.

La demostración del punto 1 no es la del Encuentro 3. La del punto 1 es de una historia, ante un compañero (HC-2-t6). La del Encuentro 3, a las 51 h, muestra el compromiso entero a los dos tutores, que lo validan contra el criterio de cierre (EJ-N7.10; [T-N7.6.5](#t-n7-6-5)).

**Dónde se aprende.** [T-N5.2.1](../02-Pruebas/Pruebas.md#t-n5-2-1): ver una unitaria en rojo y volverla a verde (EJ-N5.7). [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3): los seis puntos con su evidencia. [T-N5.6.4](../02-Pruebas/Pruebas.md#t-n5-6-4): el informe de aceptación. En esta guía, [T-N7.5.3](#t-n7-5-3) usa el mismo terminado para el incremento.

**Para comprobarlo.** ¿Qué cambio de una línea pondría en rojo TC-203, y qué tendría que decir la prueba al fallar? *Pista:* el campo «Vista en rojo» de `Plantilla-Caso-De-Prueba.md` ([T-N5.6.1](../02-Pruebas/Pruebas.md#t-n5-6-1)), y la falla C de [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) como modelo. ¿Cuándo no aplica la lista de terminado? *Pista:* a qué se aplica, según la primera línea de la definición en [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3), y qué es TT-1, el esqueleto ([T-N7.4.1](#t-n7-4-1)).

**Fuentes.** En este repositorio: `Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/` (`Definicion-De-Terminado.md`; `SALIDA.md`, paso 5), en `00047e9`; `Ejemplos/03-Tradicional/EJ-N7.9-Tareas-Por-Capa/TAREAS-HC-2.md`, sección 3.

<a id="u-n7-8"></a>
## U-N7.8 El traspaso: entregar y recibir un sistema

Marca PPS: esencial (T-N7.8.1); complementario (T-N7.8.2 y T-N7.8.3)

**Qué es.** Un sistema hecho por un grupo lo sigue construyendo otro. El que se va no va a estar para contestar preguntas, y el que llega no puede adivinar qué quedó a medias. Esta unidad enseña las dos puntas de ese momento: **escribir el traspaso**, el documento que deja el sistema en condiciones de seguir sin sus autores, y **leer un traspaso ajeno y llevarlo a la práctica**: levantar el sistema, verificar lo que el documento dice y decidir qué tocar primero. El traspaso no es un tema de Scrum: la Scrum Guide no lo nombra. Viene del Plan de Trabajo, que lo pide como entregable, y de la práctica de cualquier equipo que hereda código.

**Para quién.** Dos lectores, con dos preguntas:
- quien pregunta «¿qué le dejo al grupo que sigue?»: el practicante de cualquiera de los tres perfiles (A, B o C; [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que cierra su trabajo. En la PPS (la práctica profesional supervisada) es la tarea 9 del Plan de Trabajo, «documentación, estudio e informe de traspaso», de las 52 a las 57 horas, y la parte final del objetivo de producto 5, «contenedores, documentación técnica e informe de traspaso» ([T-N7.2.3](#t-n7-2-3));
- quien pregunta «¿cómo empiezo con un sistema que no hice yo?»: el estudiante, o el grupo, que recibe un sistema hecho y tiene que continuarlo. Para ese lector hay una ruta propia, la RL-8, «Recibo un sistema hecho», en las rutas de lectura.

La unidad trabaja en el escenario E7, del problema a las tareas del equipo, y en el E4, «Desde cero en otra computadora» ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), sobre el sistema del caso en su etapa I5, el cierre del compromiso ([Marco de referencia, §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Un `TRASPASO.md` lleno, en la raíz del repositorio y dentro de la etiqueta que se entrega, con sus siete partes, hecho con `Plantilla-Traspaso.md` (en esta guía, junto a la plantilla de historia). Y, del lado del que recibe, el sistema levantado desde esa etiqueta, cada afirmación del traspaso marcada como verificada o no, y lo pendiente convertido en una lista de trabajo con su orden. Se comprueba con una pregunta: alguien que no construyó el sistema, con el traspaso como única ayuda, ¿lo levanta, corre sus pruebas y sabe qué hacer primero, sin preguntarle nada a los autores? Cada pregunta que el documento no responde es una falla del traspaso.

**Qué hay que saber antes.**
- [U-N7.5](#u-n7-5): el incremento, el compromiso y la definición de terminado ([T-N7.5.3](#t-n7-5-3)).
- [U-N7.7](#u-n7-7): los hitos y el plan por horas. Esta unidad se lee **después de U-N7.7**, en el tramo de la tarea 9 (52 a 57 h): es el último paso del recorrido de la guía.
- De la guía 1, el ADR, el registro de una decisión de arquitectura y su porqué ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), y cómo se lee uno heredado ([T-N1.7.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4)).
- De la guía 8, el issue con su asignación ([T-N14.2.2](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-2)) y los dueños del repositorio, `CODEOWNERS` ([T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4)).
- Del complemento de Entorno, levantar el sistema con contenedores desde cero ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)).
- Qué es una etiqueta de git: la marca que congela el código de un incremento (en el caso, `id1-i1` a `id1-i5`). Se da por sabido; cómo se trabaja con ramas, en el complemento de Entorno.

**Ejemplo base: EJ-N7.14 (AC).** Lo usan las tres secciones, y cada una lo nombra por su id.
- *Qué demuestra:* el traspaso del sistema del caso en la etiqueta `id1-i5`, lleno con la plantilla, como lo dejaría un grupo que cierra el compromiso para otro que entra por I5. Declara sus defectos en lugar de esconderlos: la aceptación de HC-9 falló en la primera corrida de I5, se declaró y se arregló después, y el informe de aceptación todavía sale con 1 porque cuatro criterios están cubiertos sólo en parte; y en las etiquetas `id1-i3` e `id1-i4` el `README.md` de la integración describe I2, y en `id1-i5` quedan dos frases viejas.
- *Precondiciones:* esta unidad y [U-N7.5](#u-n7-5).
- *Resultado esperado:* un `TRASPASO.md` con las siete partes de la plantilla, cada afirmación con la salida o el archivo que la respalda, y su `SALIDA.md` con la verificación del documento contra la plantilla.
- *Datos:* los de la integración ID-1 (`Integracion/ID-1-Compromiso-Desde-Cero/`, su `README.md` y sus salidas `SALIDA-I1.md` a `SALIDA-I5.md`), de la prueba PdC-1 y de ID-3, que ya construyó I6 sobre `id1-i5`. Los nombres de quienes entregan y reciben son ILUSTRATIVO.
- *Dónde:* `Ejemplos/03-Tradicional/EJ-N7.14-Traspaso-Desde-I5/`.

**Temas.** [T-N7.8.1 Qué lleva el informe de traspaso y cómo se llena](#t-n7-8-1) · [T-N7.8.2 Recibir: levantar desde la etiqueta y verificar antes de cambiar](#t-n7-8-2) · [T-N7.8.3 Lo pendiente del caso como lista de trabajo heredada](#t-n7-8-3)

<a id="t-n7-8-1"></a>
### T-N7.8.1 Qué lleva el informe de traspaso y cómo se llena

Marca PPS: esencial · Escenarios: E7, E4 · Ejemplos: EJ-N7.14 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el traspaso de un sistema: qué siete cosas tiene que decir, de dónde sale cada una y cómo se dice lo que no funciona sin esconderlo.

**Qué se necesita.** [U-N7.5](#u-n7-5): el incremento y la definición de terminado; haber corrido las pruebas de la última etiqueta.

El último trabajo de un grupo no es la última funcionalidad: es dejar el sistema en condiciones de que otro lo siga. Lo que el grupo sabe y no escribió se va con él: qué etiqueta es la buena, qué prueba falla y por qué, dónde está el archivo de variables, quién revisaba qué carpeta. El traspaso junta eso en un documento con una forma fija, para que el que llega lo encuentre siempre en el mismo lugar. Esta sección deja el `TRASPASO.md` lleno. Las dos que siguen son la otra punta: leerlo y trabajar con él.

#### 2. Definición

**¿Qué le deja un grupo al que sigue para que continúe el sistema sin tener que preguntarle?**

**Respuesta: el informe de traspaso, un documento en la raíz del repositorio, dentro de la etiqueta que se entrega, que dice en qué estado queda cada incremento, qué se decidió, qué falta, cómo se levanta, quién es dueño de qué y dónde están las claves.**

Sirve para que el estado del sistema se pueda comprobar sin los autores. El Plan de Trabajo lo nombra como entregable de la tarea 9, «documentación, estudio e informe de traspaso», y no le da forma: la forma de siete partes es **criterio de esta guía**. Las siete partes, en este orden:

1. **El estado de cada incremento**, con su etiqueta y el resultado de sus pruebas: lo que la última corrida dio, no lo que debería dar.
2. **Las decisiones con su ADR**: cada decisión de arquitectura que el que llega tiene que respetar o reemplazar, con el registro que la explica ([T-N1.7.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)).
3. **Lo que queda por construir**: los incrementos siguientes, los criterios sin caso y los entregables que faltan.
4. **Cómo se levanta desde cero**: las órdenes, en un equipo que nunca tuvo el sistema, y cómo se sabe que levantó.
5. **Los issues abiertos**, cada uno con su dueño saliente y su dueño entrante ([T-N14.2.2](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-2-2)).
6. **Quién toma cada perfil** (A, B y C del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) **y los dueños del repositorio**, los que revisan cada carpeta según `CODEOWNERS` ([T-N14.6.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-6-4)).
7. **Dónde están las claves, sin escribirlas**: qué archivo hace falta, quién lo entrega y qué variables lleva, nunca sus valores.

**Quién hace qué.** Lo **llena** el grupo que se va. Lo **revisa** el tutor del organismo, que es quien sigue estando cuando el grupo se fue. Y el que llega lo **firma de recibido después de levantar el sistema**, no antes: la firma dice «lo levanté y lo que dice es verdad», no «lo leí».

**Qué no es:** el manual técnico ni la guía de instalación. El manual describe el sistema entero y la guía de instalación enseña a instalarlo ([T-N6.5.4](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-4)); el traspaso describe un **momento**: en qué estado queda el sistema cuando cambia de manos, y remite a esos documentos en lugar de copiarlos. Tampoco es el informe de aceptación: el traspaso lo cita en la parte 1, pero suma lo que la aceptación no dice (lo que falta, los dueños, las claves).

**¿Cómo se escribe en el traspaso algo que no funciona?**

**Respuesta: como un defecto declarado: qué falla, desde qué corrida, qué se sabe de la causa y en qué estado está, con la salida que lo muestra.**

Un traspaso que dice «todo en verde» cuando no lo está obliga al que llega a descubrir el defecto solo, y desconfiar después de todo lo demás. El ejemplo EJ-N7.14 declara tres: la aceptación de HC-9 en I5, el `README.md` de `id1-i3` e `id1-i4`, que describe I2, y dos frases viejas en el de `id1-i5` (parte 4). **Qué no es:** una disculpa ni una lista de tareas sin dueño; cada defecto declarado pasa a la parte 3 o a un issue de la parte 5.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El traspaso cierra el recorrido del problema a las tareas: deja la lista de lo que falta para el grupo siguiente | C3: en el compromiso, en la tarea 9; quien sigue hasta los Bloques lo escribe al cerrar el suyo |
| E4 | La parte 4, cómo se levanta desde cero, es la misma prueba que pide HC-9; el traspaso la apunta, no la reemplaza | — |
| E1, E2 | Entran en la parte 1: el estado de las porciones A y B en sus etiquetas (`id1-i2`, `id1-i3`) | — |
| E3 | Entra en la parte 3 si el grupo no llegó a I6; si llegó, en la parte 1 | C3: sólo fuera del compromiso |
| E5, E6 | No aplica como escenario propio: si el grupo hizo la extensión opcional, entra como un incremento más en la parte 1 | — |

**Con C.** Con la línea C, la de SDD, el traspaso suma, en la parte 2, las especificaciones vigentes junto a los ADR, y en la parte 3, las especificaciones sin implementar ([U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1)). Las siete partes no cambian.

#### 4. Ejemplos concretos

**EJ-N7.14 (AC; ver la apertura).** Esta sección usa el `TRASPASO.md` entero. Tres renglones muestran cómo se llena cada clase de dato:

| Parte | Renglón del ejemplo | De dónde sale |
| --- | --- | --- |
| 1 · Estado | I5 · `id1-i5` · `probar.sh` 96 de 96; aceptación con todas sus pruebas en verde y el informe en 1: HC-7.3 sin caso; HC-8.3, HC-9.1 y RNF-M.1 parciales | `SALIDA-I5.md` de ID-1, corrida del 2026-12-10 |
| 1 · Defecto declarado | La primera corrida de I5 dejó en rojo la prueba del recorrido de HC-9: leía el id del tramo del cuerpo de la respuesta, y la API lo manda en `Location`. Se declaró y se corrigió después, en la misma etiqueta | `SALIDA-I5.md`, su registro de corridas |
| 4 · Cómo se levanta | Las órdenes están en la rama, no en las etiquetas: en `id1-i3` e `id1-i4` el `README.md` todavía describe I2, y en `id1-i5` quedan dos frases viejas. Se leen en la rama y se corren con la carpeta en la etiqueta | `README.md` de ID-1, «Los estados de la carpeta» |

El ejemplo es de una integración construida para estas guías: la etiqueta existe en este repositorio, y cualquiera puede comprobar cada renglón contra su salida.

#### 5. Preguntas guía

- Tu última corrida dio una prueba en rojo que «no es importante». ¿Va en el traspaso?
  *Pista:* la segunda pregunta de la parte 2 y el renglón «Defecto declarado» de la parte 4.
- ¿Por qué el que llega firma después de levantar el sistema y no al recibir el documento?
  *Pista:* el bloque «Quién hace qué» de la parte 2.
- El archivo de variables tiene la contraseña de la base. ¿Qué escribís en la parte 7?
  *Pista:* la parte 7 de la lista de la parte 2, y la tabla del anexo.
- ¿Qué parte del traspaso no podés llenar sin haber corrido nada?
  *Pista:* las partes 1 y 4: la columna «De dónde sale» de la parte 4.
- ¿Cuándo no aplica? Cuando nadie va a continuar el sistema: un ejercicio que se descarta al terminar no necesita traspaso. Tampoco reemplaza el día a día de un equipo que sigue junto: ahí alcanza el registro de avance ([T-N7.6.4](#t-n7-6-4)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «I5: terminado.» | «I5 · `id1-i5` · `probar.sh` 96 de 96; informe de aceptación en 1 por cuatro criterios parciales (`SALIDA-I5.md`).» |
| «La base se levanta con Docker.» | Las órdenes, desde un clon limpio, y qué se ve cuando levantó (parte 4) |
| «Clave de la base: `<valor>`.» | «La contraseña de la base va en `viales.env`, fuera del repositorio; la entrega el tutor del organismo; las variables están en `.env.example`.» |
| Un issue «revisar mapa» sin dueño | El issue con su número, su dueño saliente (el que sabe del tema) y su dueño entrante (el que lo toma) |

**Antipatrones.** Escribir el estado que se esperaba en lugar del que dio la corrida; poner el traspaso fuera de la etiqueta que se entrega, donde el que llega no lo encuentra con el código; copiar el manual técnico en lugar de remitir; escribir una clave «sólo por esta vez»; dejar issues abiertos sin dueño entrante, que nadie va a tomar (criterio de esta guía).

**Puntos clave.**
- El traspaso describe un momento: el estado del sistema cuando cambia de manos.
- Siete partes, siempre en el mismo orden, cada afirmación con su salida o su archivo.
- Lo que no funciona se declara, con su corrida, y pasa a lo pendiente.
- Lo llena el que se va, lo revisa el tutor del organismo y lo firma el que llega después de levantar el sistema.
- Las claves se ubican, nunca se escriben.

#### 7. Anexo

La plantilla es `Plantilla-Traspaso.md`, en esta guía. Cada parte, con la pregunta que la completa:

| Parte | Pregunta que la completa |
| --- | --- |
| 1 · Estado de cada incremento | ¿Qué etiqueta tiene, qué pruebas se corrieron, cuándo y qué dieron? ¿Qué defecto se conoce? |
| 2 · Decisiones y ADR | ¿Qué decisión tiene que respetar el que llega, y en qué ADR está su porqué? |
| 3 · Lo que queda por construir | ¿Qué incremento sigue, qué criterio no tiene caso, qué entregable falta? |
| 4 · Cómo se levanta desde cero | ¿Con qué órdenes, en un equipo sin nada previo, y cómo se ve que levantó? |
| 5 · Issues | ¿Qué issue sigue abierto, quién sabía de él y quién lo toma? |
| 6 · Perfiles y dueños | ¿Quién toma el perfil A, el B y el C? ¿Quién revisa cada carpeta? |
| 7 · Claves | ¿Qué archivo de claves hace falta, dónde vive, quién lo entrega y qué variables lleva, sin sus valores? |

**Lista de verificación.**
- [ ] El `TRASPASO.md` está en la raíz y dentro de la etiqueta que se entrega.
- [ ] Cada incremento de la parte 1 tiene su etiqueta y el resultado de una corrida con fecha.
- [ ] Cada defecto conocido está declarado y pasa a la parte 3 o a un issue de la parte 5.
- [ ] Cada issue abierto tiene dueño saliente y dueño entrante.
- [ ] `grep -niE 'password|contraseña|secret|token' TRASPASO.md` sólo muestra nombres de variables, nunca valores.
- [ ] Tiene la revisión del tutor del organismo y, después de levantar el sistema, la firma de recibido.

**Fuentes.** El Plan de Trabajo de la PPS, en su corte T-22: la tarea 9 y su tramo de 52 a 57 horas, como las cita EJ-N7.10 (`Ejemplos/03-Tradicional/EJ-N7.10-Gantt-Encuentros/Plan-Por-Horas-Porcion-B.md`), y el objetivo de producto 5 ([T-N7.2.3](#t-n7-2-3)). En este repositorio: `Integracion/ID-1-Compromiso-Desde-Cero/README.md` y `SALIDA-I5.md`, en la etiqueta `id1-i5`. La forma de siete partes es criterio de esta guía.

<a id="t-n7-8-2"></a>
### T-N7.8.2 Recibir: levantar desde la etiqueta y verificar antes de cambiar

Marca PPS: complementario · Escenarios: E4, E7 · Ejemplos: EJ-N7.14 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A recibir un sistema hecho: levantarlo desde la etiqueta que dice el traspaso, comprobar cada afirmación del documento y no cambiar nada hasta saber en qué estado está.

**Qué se necesita.** [T-N7.8.1](#t-n7-8-1): las siete partes del traspaso; [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5): levantar con contenedores desde cero.

Quien recibe un sistema tiene la tentación de empezar por lo que le pidieron: la funcionalidad nueva. Si cambia algo antes de haber levantado lo que recibió, ya no puede saber si una falla venía del sistema o la trajo él. Esta sección pone un orden: primero levantar, después verificar, y recién entonces decidir qué tocar. Recibir excede la PPS, que empieza de cero: por eso el tema es complementario. Para quien recibe, en cambio, es el recorrido: la ruta RL-8 lo pone de las 17 a las 24 horas.

#### 2. Definición

**¿Qué hace primero quien recibe un sistema que no construyó, antes de cambiar una sola línea?**

**Respuesta: lo levanta desde la etiqueta que dice el traspaso, en un equipo que nunca lo tuvo, corre sus pruebas y compara cada resultado con lo que el documento afirma.**

Sirve para tener un punto de partida comprobado: el estado del sistema **como lo recibió**, con sus fallas, separado de lo que vaya a hacer después. Cada afirmación del traspaso queda marcada con uno de tres valores: *verificada* (la corrida dio lo mismo), *distinta* (dio otra cosa, y se anota qué) o *no verificable* (falta algo para comprobarla, y se anota qué). Lo distinto y lo no verificable vuelven al grupo que se fue, o al tutor del organismo si el grupo ya no está, antes de firmar. Leer el código sin tocarlo es parte del mismo paso: el capítulo de la guía 1 que recorre una arquitectura que no es la propia, [U-N1.9](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9), enseña qué preguntas hacerle. **Qué no es:** revisar el código para mejorarlo. Verificar es comprobar lo que el traspaso dice; mejorar viene después, con un issue y una rama propia.

**¿Qué hace quien recibe con una decisión del grupo anterior con la que no está de acuerdo?**

**Respuesta: la acepta o la reemplaza con un ADR nuevo que la sustituye; no edita el ADR viejo.**

Sirve para que el porqué de la decisión original no se pierda. Martin Fowler lo resume así: «Once an ADR is accepted, it should never be reopened or changed - instead it should be superseded.», es decir, un ADR aceptado no se reabre ni se cambia: se reemplaza; y el reemplazado queda marcado, «with a link to the superseding ADR», con un vínculo al que lo sustituye ([Architecture Decision Record](https://www.martinfowler.com/bliki/ArchitectureDecisionRecord.html)). La guía del Servicio Digital del gobierno del Reino Unido pide lo mismo: «If a decision has been superseded by another decision, the old ADR must be clearly marked as “superseded”.» ([GDS Way, *Architecture decisions*](https://gds-way.digital.cabinet-office.gov.uk/standards/architecture-decisions.html)). Cómo se lee un ADR heredado para decidir, en [T-N1.7.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4). **Qué no es:** reemplazar una decisión porque no se entiende. Primero se lee su contexto y sus consecuencias; si después de leerlo sigue sin convencer, se escribe el ADR nuevo.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E4 | Es el escenario mismo: «desde cero en otra computadora», hecho por alguien que no construyó el sistema | — |
| E7 | El punto de partida comprobado es la primera fila de la lista heredada ([T-N7.8.3](#t-n7-8-3)) | — |
| E1, E2 | Verificar las porciones A y B en la etiqueta recibida: el alta del tramo y la del bacheo, con sus pruebas | — |
| E3 | Si el sistema recibido ya tiene I6, se verifica con su propia prueba (en el caso, ID-3); si no, no aplica | C3: fuera del compromiso |
| E5, E6 | No aplica: la extensión opcional no está en el sistema que se entrega al cerrar el compromiso | — |

**Con C.** Con la línea C se verifica, además, que cada especificación vigente coincida con lo que el sistema hace; la que no coincide se anota como *distinta*, igual que una prueba.

#### 4. Ejemplos concretos

**EJ-N7.14 (AC; ver la apertura).** Esta sección usa la parte 4 del traspaso y su `SALIDA.md`. El traspaso avisa que en `id1-i5` el `README.md` conserva dos frases viejas, y que en `id1-i3` e `id1-i4` describe I2: quien recibe lo sabe antes de abrirlo, lee las órdenes en la rama y las corre con la carpeta en la etiqueta. Sin ese aviso, seguiría las instrucciones de I2 sobre el código de I5.

**PdC-1 (AC).** La prueba de concepto «Desde cero» (`Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/`) es la forma automática de este paso: parte de un clon limpio de `id1-i5`, se detiene si encuentra un volumen o una imagen de antes, y da `DesdeCero` 5 de 5. Su límite está declarado: las imágenes base ya estaban en el equipo. Quien recibe la corre tal cual, y compara su resultado con el de la parte 1 del traspaso.

**ID-3 (AC), como referencia.** ID-3 (`Integracion/ID-3-Tramo-En-El-Mapa/sistema/`) construyó I6 sobre `id1-i5`, con HC-10 a HC-14, y corrió desde cero el 2026-12-10. Lo hicieron los mismos autores: sirve para comparar, no prueba que el traspaso alcance. Esa prueba es otra, «continuar sin los autores», y la hace alguien que no construyó el sistema.

#### 5. Preguntas guía

- Levantaste el sistema y una prueba que el traspaso daba en verde sale en rojo. ¿Qué hacés antes de corregirla?
  *Pista:* los tres valores del primer bloque de la parte 2.
- ¿Por qué no alcanza con levantar el sistema en el equipo del grupo que se fue?
  *Pista:* la tabla «Qué la pasaría sin validar» del `README.md` de PdC-1.
- Un ADR heredado elige una tecnología que no conocés. ¿Lo reemplazás?
  *Pista:* el segundo bloque de la parte 2, y el «qué no es».
- ¿Cuándo firmás de recibido?
  *Pista:* el bloque «Quién hace qué» de [T-N7.8.1](#t-n7-8-1).
- ¿Cuándo no aplica? Cuando el que recibe es el mismo grupo que construyó, y sigue: no hay cambio de manos. Tampoco sobre una rama sin etiqueta: sin etiqueta no hay estado fijo que verificar, y lo primero es pedirla.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Empezar por la funcionalidad nueva y levantar «cuando haga falta» | Levantar desde la etiqueta, correr las pruebas y anotar el resultado antes del primer cambio |
| «Lo levanté en la máquina del grupo anterior.» | Un clon limpio, sin volúmenes ni imágenes previas, como PdC-1 |
| Editar el ADR heredado para que diga otra cosa | Un ADR nuevo que lo reemplaza, y el viejo marcado como reemplazado, con el vínculo |

**Antipatrones.** Firmar de recibido sin levantar; corregir en silencio una diferencia con el traspaso, que borra la evidencia de que el documento estaba mal; leer las instrucciones de la rama sobre el código de otra etiqueta sin saber que difieren (criterio de esta guía).

**Puntos clave.**
- Primero levantar, después verificar, recién entonces cambiar.
- Cada afirmación del traspaso queda verificada, distinta o no verificable.
- Las decisiones heredadas se aceptan o se reemplazan con un ADR nuevo; no se editan.

#### 7. Anexo

La planilla de verificación del que recibe, un renglón por afirmación del traspaso:

```markdown
| Parte | Afirmación del traspaso | Orden o archivo con que se comprobó | Resultado | Valor |
| --- | --- | --- | --- | --- |
| 1 | I5 · `id1-i5` · `probar.sh` 96 de 96 | `bash pruebas/probar.sh …` sobre una base nueva | 96 de 96 | verificada |
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Parte | ¿De qué parte del traspaso sale? |
| Afirmación | ¿Qué dice el documento, copiado sin cambiar? |
| Orden o archivo | ¿Con qué lo comprobé, en mi equipo y desde la etiqueta? |
| Resultado | ¿Qué dio? |
| Valor | ¿Verificada, distinta o no verificable? Si no es verificada, ¿qué faltó o qué cambió? |

**Lista de verificación.**
- [ ] El sistema se levantó desde la etiqueta del traspaso, en un clon limpio.
- [ ] Cada afirmación de las partes 1 y 4 tiene su renglón en la planilla.
- [ ] Lo distinto y lo no verificable se devolvió antes de firmar.
- [ ] Ningún cambio de código es anterior a la planilla.

**Fuentes.** Martin Fowler, [*Architecture Decision Record*](https://www.martinfowler.com/bliki/ArchitectureDecisionRecord.html), página del 24 de marzo de 2026, consultada el 2026-12-21. Government Digital Service, [*The GDS Way: Architecture decisions*](https://gds-way.digital.cabinet-office.gov.uk/standards/architecture-decisions.html), consultada el 2026-12-21. En este repositorio: `Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/README.md` y `Integracion/ID-3-Tramo-En-El-Mapa/sistema/README.md`.

<a id="t-n7-8-3"></a>
### T-N7.8.3 Lo pendiente del caso como lista de trabajo heredada

Marca PPS: complementario · Escenarios: E7 · Ejemplos: EJ-N7.14 (AC; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A convertir lo que el traspaso deja pendiente en una lista de trabajo ordenada, con lo que se arregla antes de construir y la pieza del incremento siguiente que entra en las horas que hay.

**Qué se necesita.** [T-N7.8.2](#t-n7-8-2): la planilla de verificación; [U-N7.5](#u-n7-5): el Product Backlog y su orden.

La parte 3 del traspaso dice qué falta, pero no en qué orden lo va a hacer el que llega: eso depende de sus horas, de lo que encontró al verificar y de lo que el organismo necesita hoy. Esta sección toma tres fuentes, la parte 3, la parte 5 y la planilla de verificación, y las junta en el Product Backlog del grupo nuevo.

#### 2. Definición

**¿Cómo se convierte lo que dejó otro grupo en el trabajo propio, sin heredar su orden sin pensarlo?**

**Respuesta: en una lista de trabajo heredada: lo pendiente del traspaso y lo que dio distinto al verificar, como ítems del Product Backlog, ordenados primero por lo que impide confiar en el sistema y después por lo que el organismo necesita.**

Sirve para que el primer trabajo del grupo nuevo sea el que más vale. El orden, como **criterio de esta guía**, tiene tres escalones: primero, lo que dio *distinto* al verificar (el sistema no hace lo que el traspaso dice); después, los criterios sin caso o cubiertos en parte (en el caso, HC-7.3, HC-8.3, HC-9.1 y RNF-M.1); y recién entonces el incremento siguiente, del que se toma **una pieza**, no el incremento entero. Cada ítem conserva su origen («parte 3 del traspaso», «issue 12», «planilla, renglón 4») para que se pueda rastrear. El orden de la lista lo enseña [T-N7.5.2](#t-n7-5-2). **Qué no es:** la parte 3 copiada tal cual. El grupo anterior ordenó con sus horas y su contexto; el nuevo vuelve a ordenar con los suyos, y lo dice.

**¿Cuánto del incremento siguiente entra en una práctica de 60 horas que empieza con un sistema hecho?**

**Respuesta: una pieza: una historia o una parte de ella, que se integra sin romper lo anterior; el incremento entero no entra.**

La ruta de la PPS pone I6, el Bloque 1, a las 92 horas acumuladas: es la primera ampliación, por encima del compromiso. Quien recibe gasta las primeras horas en recibir (en la ruta RL-8, el traspaso, levantar y revisar los ADR ocupan de la hora 1 a la 32), y le quedan de la 33 a la 51 para construir. Por eso la ruta pide una pieza. **Qué no es:** un incremento a medias. La pieza se termina con la definición de terminado ([T-N7.5.3](#t-n7-5-3)) y se entrega en una etiqueta propia, con su traspaso.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | La lista heredada es el Product Backlog del grupo nuevo, con su origen en cada ítem | C3: en el compromiso, una pieza; con Bloques, más |
| E3 | La pieza típica de quien entra por I5: una historia de I6, como HC-10 (el tramo nace sin línea y la capa no lo trae) | C3: fuera del compromiso del grupo anterior |
| E4 | Lo distinto al levantar desde cero va primero en la lista | — |
| E1, E2 | Sólo si la verificación encontró algo distinto en sus porciones | — |
| E5, E6 | No aplica: la extensión opcional no está en la lista heredada salvo que el traspaso la nombre | — |

**Con C.** Con la línea C, cada ítem de construcción nace como una especificación nueva o revisada; los defectos y los cambios chicos van sin especificación ([U-N14.4](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-4)).

#### 4. Ejemplos concretos

**EJ-N7.14 (AC; ver la apertura).** Esta sección usa las partes 3 y 5 del traspaso. La lista heredada de quien recibe `id1-i5`, en sus primeros renglones:

| Orden | Ítem | Origen |
| --- | --- | --- |
| 1 | Las instrucciones de las etiquetas: en `id1-i3` e `id1-i4` el `README.md` describe I2; en `id1-i5` quedan dos frases viejas | Parte 1 del traspaso, defecto declarado |
| 2 | HC-7.3, el panel con el nivel 1, sin caso que lo pruebe | Parte 3; informe de aceptación |
| 3 | HC-9.1 cubierto en parte por la matriz; hoy lo completa PdC-1 | Parte 3; informe de aceptación |
| 4 | Una pieza de I6: HC-10, con ID-3 como referencia de comparación | Parte 3 |
| 5 | La guía de usuario por nivel (H-1) y el manual técnico (H-2), A CONSTRUIR | Parte 3 |

El orden de los renglones 2 a 5 es ILUSTRATIVO: otro grupo, con otras horas, puede ordenarlos distinto, y lo dice.

#### 5. Preguntas guía

- El traspaso pone I7 como lo siguiente, y tu verificación encontró una prueba distinta. ¿Qué va primero?
  *Pista:* los tres escalones del primer bloque de la parte 2.
- ¿Por qué cada ítem conserva su origen?
  *Pista:* el primer bloque de la parte 2, la última oración antes del «qué no es».
- ¿Qué parte de I6 elegirías para 19 horas de construcción, y por qué esa?
  *Pista:* el segundo bloque de la parte 2 y la fila E3 de la parte 3.
- ¿Cuándo no aplica? Cuando el traspaso no deja nada pendiente, cosa rara; o cuando el organismo cambió el objetivo, y lo pendiente se vuelve a relevar desde el problema ([U-N7.2](#u-n7-2)) en lugar de heredarse.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Hacer I6.» | «HC-10 (I6): el tramo nace sin línea y la capa no lo trae; origen: parte 3 del traspaso.» |
| La parte 3 copiada en el mismo orden | La lista reordenada con lo distinto de la verificación primero, y el motivo del orden |
| Ítems sin origen | Cada ítem con la parte, el issue o el renglón de la planilla de donde sale |

**Antipatrones.** Heredar el orden sin preguntarse por qué; empezar por el incremento siguiente con defectos declarados abiertos; comprometer un incremento entero en las horas de una pieza (criterio de esta guía).

**Puntos clave.**
- La lista heredada junta la parte 3, la parte 5 y la planilla de verificación.
- Primero lo distinto, después lo cubierto en parte, después una pieza del incremento siguiente.
- Cada ítem dice de dónde sale.

#### 7. Anexo

Un ítem de la lista heredada:

```markdown
| Orden | Ítem | Origen | Escalón | Motivo del orden |
| --- | --- | --- | --- | --- |
| <n> | <historia, criterio o defecto, por su id> | <parte del traspaso, issue o renglón de la planilla> | <distinto · parcial · siguiente> | <por qué va aquí> |
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Ítem | ¿Qué es, por su id del caso? |
| Origen | ¿De qué parte del traspaso, issue o renglón de la planilla sale? |
| Escalón | ¿Es algo distinto a lo declarado, algo cubierto en parte o del incremento siguiente? |
| Motivo del orden | ¿Por qué va antes que el siguiente? |

**Lista de verificación.**
- [ ] Todo lo *distinto* de la planilla está en la lista, antes de lo nuevo.
- [ ] Cada ítem tiene origen y escalón.
- [ ] Del incremento siguiente entra una pieza que cabe en las horas, con su definición de terminado.

**Fuentes.** En este repositorio: `Integracion/ID-1-Compromiso-Desde-Cero/SALIDA-I5.md` (los cuatro criterios parciales) y `Integracion/ID-3-Tramo-En-El-Mapa/sistema/README.md` (HC-10 a HC-14). La ruta de la PPS y sus hitos, en las rutas de lectura (§6.6). El orden en tres escalones es criterio de esta guía.
