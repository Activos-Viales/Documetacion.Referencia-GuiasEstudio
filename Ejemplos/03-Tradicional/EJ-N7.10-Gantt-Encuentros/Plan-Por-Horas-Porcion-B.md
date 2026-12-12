# Plan por horas de la porción B: el bacheo, con sus hitos, dependencias y riesgos

Ejemplo EJ-N7.10 de la guía 3. Es el plan de una porción, la B (el alta del bacheo, escenario E2), ubicado en los cuatro Encuentros del compromiso de 60 horas. Los temas que lo usan son T-N7.7.1 (el hito), T-N7.7.2 (el plan por horas) y T-N7.7.3 (las dependencias y los riesgos).

**De dónde salen los datos.** Las horas, las tareas, los hitos, el orden de integración y los riesgos son los del Plan de Trabajo de la PPS (versión final del 2026-11-19): §7 «Cronograma» y su Figura 2; Anexo D.1 «Trabajo asincrónico y puntos de encuentro»; Anexo D.2, «Orden de integración»; Anexo D.4, «Contrastes»; Anexo F «Riesgos y mitigación», y la definición de terminado del Anexo B. El reparto de las horas 37 a 49 de la porción B se deduce del orden de integración (Anexo D.2). Lo que no sale del Plan está marcado ILUSTRATIVO: el seguimiento de la sección 6.

## Índice

1. [La unidad del plan: horas acumuladas](#1-la-unidad-del-plan-horas-acumuladas)
2. [Las horas del compromiso](#2-las-horas-del-compromiso)
3. [El gantt de la porción B](#3-el-gantt-de-la-porción-b)
4. [Los hitos](#4-los-hitos)
5. [Las dependencias y los riesgos](#5-las-dependencias-y-los-riesgos)
6. [El seguimiento a las 41 horas (ILUSTRATIVO)](#6-el-seguimiento-a-las-41-horas-ilustrativo)
7. [Cómo se arma el de otra porción](#7-cómo-se-arma-el-de-otra-porción)

## 1. La unidad del plan: horas acumuladas

El Plan no pone fechas. Lo dice así (§7): «El cronograma se expresa en horas acumuladas de cada practicante, contadas desde su inicio […]. No tiene fechas: cada practicante organiza sus horas y termina al completar las suyas, sesenta como mínimo; las fechas en que alcanza cada hito quedan en su registro de avance.»

Por eso el eje del gantt va de 0 a 60 y cuenta horas trabajadas por la persona, no días del calendario. «La hora 45 de B» es el momento en que B lleva 45 horas trabajadas, caiga el día que caiga. Los tres practicantes pueden ir a ritmos distintos: los Encuentros se hacen «cuando los tres alcanzaron las horas indicadas» (§7).

## 2. Las horas del compromiso

Tal como las fija el Plan (§7, tabla de la Figura 2), las mismas para las tres porciones:

| Horas acumuladas | Horas | Tareas del Plan | Hito al cierre |
| --- | --- | --- | --- |
| 1–16 | 16 | 1 y 2: relevamiento, modelado y catálogo | **Encuentro 1** (16 h): Fase 1 cerrada, catálogo validado |
| 17–24 | 8 | 5: entorno y armado del esqueleto | — |
| 25–32 | 8 | 3 y 4: arquitectura, informe preliminar y plan | **Encuentro 2** (32 h): diseño e informe preliminar; primer contraste |
| 33–36 | 4 | 5: presentaciones y primer cambio en pares | 36 h: primera integración aprobada; segundo contraste |
| 37–49 | 13 | 6, 7 y 8: el incremento | 39 h: A integra el tramo; 45 h: B integra el bacheo (tercer contraste); 46–49 h: aceptación y usabilidad breve |
| 50–51 | 2 | Reserva | **Encuentro 3** (51 h): compromiso demostrado y validado |
| 52–57 | 6 | 9: documentación, estudio e informe de traspaso | — |
| 58–60 | 3 | 10: demostración, exposición y defensa | **Encuentro 4** (60 h): cierre del compromiso |

«Las tres porciones siguen el mismo cronograma; dentro del incremento varía solo el reparto entre las tareas 6 y 7» (Plan, epígrafe de la Figura 2). Lo propio de la porción B está, entonces, entre las horas 37 y 49.

## 3. El gantt de la porción B

Cómo se lee: cada barra es trabajo y dura horas; cada rombo es un hito y no dura nada (sección 4). Las fases son las del Plan (16, 8, 27 y 9 horas): la tarea 5 es de la Fase 3, aunque empieza antes que la Fase 2, como en la Figura 2. La sección «Otra porción» no es trabajo de B: es el hito de A del que B depende (sección 5). El reparto de las horas 37 a 49 sale del orden de integración del Plan (Anexo D.2): hasta que A integra el tramo, «la porción B trabaja el patrón común contra la entidad de ejemplo del esqueleto», y B integra el bacheo «a más tardar a sus 45 horas».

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

Cuatro decisiones de forma, para copiarlas en el plan propio:
- `dateFormat X` y `axisFormat %s`: mermaid no tiene una unidad «hora acumulada», así que cada hora se escribe como un segundo contado desde 0 y el eje muestra ese número. Es la misma forma que usa la Figura 2 del Plan. Una duración `8s` se lee «8 horas».
- Cada hito lleva `milestone` y dura `0s`: es un instante, no un tramo de trabajo.
- `after` fija el inicio: la barra empieza donde termina lo que nombra. El bacheo empieza `after ma`, el hito de A; la dependencia se ve por la posición de la barra, no por una flecha, y se escribe en la tabla de dependencias (sección 5). Si el tramo llega tarde, la barra se corre sola.
- `crit` marca la barra que decide el tercer contraste.

## 4. Los hitos

Un hito marca un punto de control; no es trabajo y no tiene duración. Lo que se ve en cada uno es un resultado que alguien puede comprobar.

| Hito | Hora | Qué se comprueba | Participan, además de los practicantes |
| --- | --- | --- | --- |
| Encuentro 1 | 16 | Fase 1 cerrada: historias del compromiso, catálogo y apartado de la geometría validados | Tutor de la entidad y tutor de la facultad |
| Encuentro 2 · primer contraste | 32 | Diseño, diccionario y plan de incrementos aprobados; la estimación del incremento se confirma con el diseño | Ídem |
| Primera integración aprobada · segundo contraste | 36 | El esqueleto completo, integrado | No es un Encuentro: en §7 y en el Anexo D.4 el Plan no le fija participantes |
| B integra el bacheo · tercer contraste | 45 | El bacheo integrado por la porción B | Ídem |
| Encuentro 3 | 51 | El compromiso demostrado y validado contra el criterio de cierre; cada practicante declara sus horas previstas | Tutor de la entidad y tutor de la facultad |
| Encuentro 4 | 60 | Documentación entregada; demostración, exposición y defensa | Tutor de la entidad, con el organismo, y tutor de la facultad |

Las filas salen de la tabla de Encuentros del Plan (§2.5) y de los contrastes del Anexo D.4 («La estimación del compromiso se contrasta tres veces antes de que esté en riesgo»). La reserva (horas 50 y 51) es trabajo sin tarea asignada: dura dos horas y por eso es una barra, no un hito.

## 5. Las dependencias y los riesgos

Ninguna de las dos cosas se ejecuta: se declaran al armar el plan y se vigilan en los hitos. Por eso no tienen barra propia en el gantt. Una dependencia aparece en él sólo como el `after` de la barra que espera: la barra empieza donde termina el hito ajeno, y la dependencia se ve por su posición, no por una flecha.

**Lo que tiene que pasar antes para que la porción B avance:**

| Id | Qué tiene que pasar antes | De quién | Hora | Qué hace B mientras tanto |
| --- | --- | --- | --- | --- |
| D-1 | El catálogo validado, con los valores de tipo y de estado del bacheo | Los tres, con el tutor de la entidad | Encuentro 1, 16 h | Nada: es el cierre de una fase común |
| D-2 | El diseño y el diccionario aprobados, con los campos del bacheo | Los tres | Encuentro 2, 32 h | Nada: ídem |
| D-3 | El esqueleto integrado, sobre el que se construye todo caso de uso | Los tres, cada uno su parte | 36 h | Nada: ídem |
| D-4 | El tramo integrado en el modelo y en la base: un bacheo se registra sobre un tramo que ya existe (E2 usa la fila que deja E1) | Porción A | 39 h de A | El patrón común contra la entidad de ejemplo del esqueleto (Plan, Anexo D.2) |

**Quién espera a la porción B:** la porción C, que aplica el registro de autor sobre la entidad de ejemplo y el tramo, «y lo extiende al elemento cuando B lo integra» (Plan, Anexo D.2); y los tres en el Encuentro 3, que demuestra el compromiso entero. Un atraso de B frena a C y puede demorar el Encuentro 3.

**Lo que podría impedirlo.** Riesgos del Anexo F del Plan que tocan a la porción B, con el hito donde se mira cada uno:

| Id | Riesgo (Plan, Anexo F) | Efecto en la porción B | Se mira en | Mitigación (Plan, Anexo F y D.4) |
| --- | --- | --- | --- | --- |
| R-1 | «Ritmos distintos entre practicantes, sin calendario ni fecha de cierre» | El tramo de A llega después de las 39 h de B y el bacheo espera | 39 h (D-4) | Orden de integración anunciado en el canal del equipo; «trabajo sin dependencia para quien llega antes» |
| R-2 | «El avance real es menor que el estimado» | El bacheo no está integrado a las 45 h | 32, 36 y 45 h | Primero la reserva de la porción atrasada; si no alcanza, pasa al Bloque 1, en este orden: la modificación del bacheo (B), la modificación del tramo (A) y la prueba de usabilidad |
| R-3 | «Conflictos al integrar el trabajo de tres personas» | Horas perdidas al integrar el bacheo | 45 h | Ramas cortas, revisión por pares, un integrador por turno para los cambios de estructura de la base |
| R-4 | «El bacheo o daño de pavimento arrastra trabajo de la evaluación del estado» | Horas del compromiso gastadas en lo que es de una etapa posterior | 45 h | El bacheo se registra como elemento de inventario, sin calcular el índice de estado |
| R-5 | «Falta de tiempo para el cierre» | Documentación incompleta en el Encuentro 4 | 51 h | Fase 4 en las horas 52 a 60 para todos; documentación continua, que pide la definición de terminado |

## 6. El seguimiento a las 41 horas (ILUSTRATIVO)

Esta sección es inventada: muestra cómo se vigila el plan, no lo que pasó en una práctica. B lleva 41 horas. El tramo de A no estaba integrado a las 39 h de B (R-1), y B siguió una hora más con el patrón común. A lo integró y lo anunció en el canal; B empezó el bacheo a su hora 40.

El plan se redibuja con lo hecho (`done`) y lo que está en curso (`active`). Los hitos no se mueven: el tercer contraste sigue a las 45 h, y ahora la barra del bacheo termina después de él.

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

**El registro de avance al cierre de la sesión** (la forma del Plan, Anexo D.1: «qué hizo, qué quedó pendiente y qué necesita de otro»):

> **Hora 41 · porción B.** Hecho: el patrón común contra la entidad de ejemplo (horas 37 a 40, una más que lo previsto, porque el tramo de A llegó a mi hora 40); empecé el bacheo por la capa de dominio. Pendiente: aplicación, API y prueba de integración del alta del bacheo. Riesgo R-1 ocurrido: 1 hora. Si el contraste de las 45 h no se sostiene, propongo usar 1 hora de la reserva. Necesito de otro: a C le aviso que el bacheo se integra a mi hora 46, no a la 45.

Cómo responde este seguimiento a las dos preguntas de la unidad:
- **¿Qué hora acumulada fija el próximo contraste?** La 45: es un hito y no se corre aunque el trabajo se atrase.
- **¿A quién frena el atraso?** A C, que extiende el autor al bacheo cuando B lo integra. Por eso el registro se lo dice.

El registro al día es el punto 6 de la definición de terminado: «Su documentación y el registro de avance están actualizados» (Plan, Anexo B).

## 7. Cómo se arma el de otra porción

1. Copiar el gantt de la sección 3 entero: las fases comunes y los Encuentros son iguales para las tres porciones.
2. Cambiar la sección «Porción B» por la propia, sólo entre las horas 37 y 49 (13 horas en total), según el orden de integración (Plan, Anexo D.2).
3. En «Otra porción», poner el hito ajeno del que depende la porción, con su hora, y hacer que la tarea que lo espera empiece `after` ese hito.
4. Escribir sus dependencias y sus riesgos en las dos tablas de la sección 5, cada riesgo con el hito donde se mira.
5. Al cerrar cada sesión, redibujar con `done` y `active`, sin mover los hitos, y escribir el registro de avance.
