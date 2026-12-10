# El descenso vial de la línea B: del problema al compromiso validado (E1 → E2)

Este documento recorre una vez, de punta a punta, el descenso de la guía 3 sobre la porción conducida del caso: el alta de un tramo con su superficie (E1) y el alta de un bacheo sobre ese tramo (E2). Cada paso responde una pregunta y deja un artefacto, y el artefacto de un paso es la entrada del siguiente.

- **Línea B:** el desarrollo tradicional con Scrum, sobre la arquitectura de la guía 1 (marco de referencia, sección 7).
- **E1, E2 y E7:** los escenarios del marco de referencia (sección 2). E7 es «del problema a las tareas del equipo», y abre el caso.
- **Las citas del Plan de Trabajo de la práctica profesional supervisada (PPS)** van entre comillas, con su sección. Lo que no sale de una fuente dice «redacción de este ejemplo», y lo son también todos los ejemplos «malos» y «buenos» entre comillas que no llevan fuente. Los datos del caso son ILUSTRATIVOS (caso de estudio dado, sección 3.1).

## Índice

- [Cómo se lee cada paso](#cómo-se-lee-cada-paso)
- [El recorrido en una tabla](#el-recorrido-en-una-tabla)
- [Paso 1 · Problema](#paso-1--problema)
- [Paso 2 · Visión](#paso-2--visión)
- [Paso 3 · Product Goal](#paso-3--product-goal)
- [Paso 4 · Épicas](#paso-4--épicas)
- [Pasos 5 y 6 · Funcionalidades descubiertas e historias con criterios](#pasos-5-y-6--funcionalidades-descubiertas-e-historias-con-criterios)
- [Paso 7 · Tareas por capa](#paso-7--tareas-por-capa)
- [Paso 8 · Product Backlog](#paso-8--product-backlog)
- [Pasos 9 a 12 · El período](#pasos-9-a-12--el-período)
- [Paso 13 · Casos y plan de pruebas](#paso-13--casos-y-plan-de-pruebas)
- [Paso 14 · Incremento](#paso-14--incremento)
- [Paso 15 · Compromiso validado](#paso-15--compromiso-validado)
- [Fuentes](#fuentes)

## Cómo se lee cada paso

Cada paso trae seis campos, siempre en este orden:

| Campo | Qué dice |
| --- | --- |
| Pregunta | La que identifica el paso |
| Respuesta en el caso | La respuesta para la porción E1 → E2 |
| Qué no es | El vecino con el que se confunde |
| Artefacto | Lo que deja el paso |
| Tema | El tema de la guía 3, o de otra guía, que lo enseña |
| Siguiente | El paso que usa el artefacto |

## El recorrido en una tabla

| # | Pregunta | Artefacto | Tema |
| --- | --- | --- | --- |
| 1 | ¿Qué problema queremos resolver? | Problema | T-N7.2.1 |
| 2 | ¿Qué producto imaginamos para resolverlo? | Visión | T-N7.2.2 |
| 3 | ¿Cuál es el gran objetivo del producto en esta etapa? | Product Goal | T-N7.2.3 |
| 4 | ¿Qué grandes capacidades necesita el producto? | Épicas | T-N7.3.1 |
| 5 | ¿Cómo sabemos qué necesita cada rol del sistema? | Funcionalidades descubiertas | T-N7.3.2 |
| 6 | ¿Qué puede hacer un usuario concreto? | Historia con criterios | T-N7.3.3, T-N7.3.4 |
| 7 | ¿Qué trabajo de implementación hace falta? | Tareas por capa: una porción vertical | U-N7.4 |
| 8 | ¿Qué trabajo conocido existe para hacer evolucionar el producto? | Product Backlog · refinamiento continuo | T-N7.5.1, T-N7.5.2 |
| 9 | ¿Qué subconjunto de ese trabajo vamos a completar ahora? | Período (Sprint): hasta el próximo Encuentro | U-N7.6 |
| 10 | ¿Qué valor concreto queremos entregar al finalizar este período (Sprint)? | Sprint Goal: un resultado, no una lista de tareas | T-N7.6.2 |
| 11 | ¿Qué plan reúne el porqué, el qué y el cómo de este período (Sprint)? | Planning → Sprint Backlog (opcionales) | T-N7.6.1, T-N7.6.3 |
| 12 | ¿Cómo vamos hacia el objetivo del período y qué hay que ajustar? | Incidencia al día | T-N7.6.4 |
| 13 | ¿Cómo demuestro que la historia cumple sus criterios? | Casos y plan de pruebas | Capítulo 8 de la guía 3; guía 2 |
| 14 | ¿Qué versión demostrable sale de este período? | Incremento: sólo lo que cumple el terminado | T-N7.5.3 |
| 15 | ¿Qué resultado dio el período y qué se adapta? | Compromiso validado | T-N7.6.5; los hitos, U-N7.7 |

## Paso 1 · Problema

- **Pregunta:** ¿Qué problema queremos resolver?
- **Respuesta en el caso:** el Plan de Trabajo lo dice así: «El organismo necesita reemplazar su sistema vigente, el SAER, por un sistema web propio, de código abierto y documentado, que pueda mantener sin depender de un proveedor» (§1). En la porción E1 → E2, el problema se vuelve concreto: el organismo necesita registrar sus tramos y los bacheos de cada tramo, con dos tipos de usuario, uno que consulta y otro que carga, y saber quién cargó cada dato y cuándo (caso de estudio dado, sección 1).
- **Qué no es:** la solución. El problema todavía no nombra pantallas, tablas ni tecnología.

  | Malo (es una solución) | Bueno (es una necesidad) |
  | --- | --- |
  | «Necesitamos una pantalla de alta de tramos con un mapa.» | «El organismo necesita registrar sus tramos y saber quién cargó cada uno.» |

  Las dos frases son redacción de este ejemplo.
- **Artefacto:** el enunciado del problema, en una o dos oraciones.
- **Tema:** T-N7.2.1. La idea inicial del caso (EJ-N7.5, sección 1) abre con esta misma pregunta.
- **Siguiente:** el paso 2 imagina un producto para ese problema.

## Paso 2 · Visión

- **Pregunta:** ¿Qué producto imaginamos para resolverlo?
- **Respuesta en el caso:** el Plan de Trabajo da el objetivo del sistema con palabras del organismo: un «sistema web propio, accesible desde cualquier máquina, de código abierto y documentado, que releve la red, evalúe su estado, la priorice con un motor propio y arme un plan anual básico» (§2.2). Con la plantilla de visión de EJ-N7.2 («Para [quién], que [necesita], el sistema [nombre del producto] es [qué tipo de sistema] que [beneficio clave], a diferencia de [alternativa actual que el cliente usa hoy]»), queda así (redacción de este ejemplo):

  > Para el organismo vial, que necesita conocer su red y su inventario y saber quién cargó cada dato, el Sistema de Gestión de la Conservación Vial es un sistema web propio, de código abierto y documentado, que registra la red, evalúa su estado, la prioriza y arma un plan anual básico, a diferencia del sistema vigente, que el organismo quiere reemplazar por uno que pueda mantener sin depender de un proveedor.

- **Qué no es:** el objetivo de esta etapa. La visión abarca todo el sistema; la práctica empieza sólo su primera etapa (paso 3). Tampoco es una frase que sirva para cualquier producto: «si la visión se puede aplicar a cualquier producto, es demasiado vaga» (EJ-N7.2, paso 1).

  | Malo (vaga) | Bueno (específica) |
  | --- | --- |
  | «Un sistema moderno y eficiente para el organismo.» | La visión de arriba: nombra quién, qué necesita y qué lo distingue de lo que usa hoy. |

  La frase mala es redacción de este ejemplo.
- **Artefacto:** la frase de visión.
- **Tema:** T-N7.2.2.
- **Siguiente:** el paso 3 recorta de la visión el objetivo de esta etapa.

## Paso 3 · Product Goal

- **Pregunta:** ¿Cuál es el gran objetivo del producto en esta etapa?
- **Respuesta en el caso:** el objetivo general de la práctica: «Iniciar … el desarrollo del módulo de red vial e inventario del Sistema de Gestión de la Conservación Vial, que constituye la etapa base de su hoja de ruta» (Plan de Trabajo, §2.2). El Plan lo escribe como objetivo de la práctica: iniciar es algo que hacen los practicantes, no un estado del producto. Leído como estado del producto, que es lo que pide la Scrum Guide, en forma corta (redacción de este ejemplo): el módulo de red vial e inventario de la etapa base, completo.

  La Scrum Guide lo define así: «The Product Goal describes a future state of the product which can serve as a target for the Scrum Team to plan against.» Y agrega: «They must fulfill (or abandon) one objective before taking on the next.»

  **Qué entra en las 60 h del compromiso.** El Plan describe la etapa base con siete objetivos de producto, y con el mínimo de sesenta horas compromete sólo una parte (§2.2, último párrafo):

  | Objetivo de producto (Plan, §2.2) | Parte comprometida con 60 h |
  | --- | --- |
  | 1 · Red vial e inventario | Zonas y rutas como datos iniciales, el tramo con su superficie y el primer tipo de elemento, el bacheo |
  | 2 · Fecha y autor de toda escritura | Sólo por la vía de la aplicación |
  | 3 · Alta y corrección desde QGIS | Nada |
  | 4 · Mapa web de consulta | Nada |
  | 5 · Contenedores, respaldo, documentación y traspaso | Contenedores, documentación técnica e informe de traspaso, sin respaldo |
  | 6 · Acceso de sólo lectura desde QGIS | Nada |
  | 7 · Estudio de factibilidad | El estudio, sin la prueba exploratoria |

  La porción E1 → E2 está entera dentro del objetivo 1 comprometido.
- **Qué no es:** toda la visión. La visión habla del sistema completo, que evalúa y prioriza; el Product Goal es sólo la etapa base. Tampoco es una lista de funcionalidades: es un estado futuro del producto.
- **Artefacto:** el Product Goal de la etapa.
- **Tema:** T-N7.2.3.
- **Siguiente:** el paso 4 parte el Product Goal en capacidades grandes.

## Paso 4 · Épicas

- **Pregunta:** ¿Qué grandes capacidades necesita el producto?
- **Respuesta en el caso:** las épicas salen de los objetivos de producto del Plan (§2.2) que describen una capacidad funcional: una épica por objetivo. Los nombres cortos son redacción de este ejemplo, y son los mismos que usa EJ-N7.7.

  | Épica | Objetivo de producto | ¿En el compromiso? |
  | --- | --- | --- |
  | ÉP-1 · Red vial e inventario | 1 | En parte: zonas y rutas, el tramo con su superficie (E1) y el bacheo (E2) |
  | ÉP-2 · Alta y corrección de tramos desde QGIS | 3 | No: Bloques |
  | ÉP-3 · Mapa web de consulta | 4 | No: Bloques |
  | ÉP-4 · Consulta de toda la información desde QGIS | 6 | No: Bloques |

  Los otros tres objetivos no son una capacidad del producto, y sus historias no cuelgan de una épica. El 2, la fecha y el autor de toda escritura, es un requisito que vale para todas: entra en HC-8. El 5 es un entregable de operación y traspaso; su parte de contenedores entra en HC-9. El 7 es un estudio.
- **Qué no es:** una historia que cabe en un período. ÉP-1 no se termina en un período: pide zonas y rutas, el tramo con su superficie, el bacheo y, después, los otros cinco tipos de elemento que prioriza el organismo. Tampoco es una práctica de la Scrum Guide: «épica» no aparece en ella; es una práctica que se suma.
- **Artefacto:** la lista de épicas, cada una con su objetivo de producto.
- **Tema:** T-N7.3.1.
- **Siguiente:** el paso 5 descubre, rol por rol, qué pide cada épica.

## Pasos 5 y 6 · Funcionalidades descubiertas e historias con criterios

- **Preguntas:** ¿Cómo sabemos qué necesita cada rol del sistema? (paso 5). ¿Qué puede hacer un usuario concreto? (paso 6).
- **Respuesta en el caso:** los pedidos sueltos de la idea inicial (EJ-N7.5, sección 4) se llevan a la entrevista del relevamiento, donde el Plan pide entrevistar «al menos uno por perfil (carga de datos, técnico que usa QGIS, consulta)» (Tarea 1). De ahí salen las historias. Las del caso ya están escritas en el caso de estudio dado (sección 3), y la porción E1 → E2 usa éstas:

  | Épica | Historia | Escenario |
  | --- | --- | --- |
  | ÉP-1 | HC-1 · Consultar zonas y rutas | E1 |
  | ÉP-1 | HC-2 · Dar de alta un tramo con su superficie | E1 |
  | ÉP-1 | HC-3 · Consultar un tramo y los tramos de una ruta | E1 |
  | ÉP-1 | HC-4 · Modificar un tramo | E1 |
  | ÉP-1 | HC-5 · Dar de alta un bacheo sobre un tramo | E2 |
  | ÉP-1 | HC-6 · Modificar un bacheo | E2 |
  | Ninguna: valen para toda escritura | HC-7 · Quien consulta ve todo y no modifica; HC-8 · Fecha y autor sin suplantación | E1, E2 |

  Cada historia dice quién la pide, qué quiere y para qué, y trae sus criterios «dado, cuando, entonces». Las historias completas, copiadas palabra por palabra del caso, están en EJ-N7.7.
- **Qué no es:** el paso 5 no es copiar los «Quiero…» de la idea: EJ-N7.5, sección 6, muestra qué le faltaba a cada pedido. El paso 6 no es una tarea ni una tecnología: «Como API, quiero una tabla de tramos» no es una historia, porque el actor es un componente y no un rol.
- **Artefactos:** las funcionalidades descubiertas, por rol (paso 5), y las historias con sus criterios (paso 6).
- **Temas:** T-N7.3.2 (paso 5); T-N7.3.3 y T-N7.3.4 (paso 6).
- **Siguiente:** el paso 7 baja cada historia a tareas.

## Paso 7 · Tareas por capa

- **Pregunta:** ¿Qué trabajo de implementación hace falta?
- **Respuesta en el caso:** cada historia pide trabajo en las capas de la arquitectura que fija el Plan: «dominio, aplicación, infraestructura de datos, interfaz de programación y panel web» (Tarea 3). Las tareas de HC-2, el alta del tramo, capa por capa, están en EJ-N7.9. Juntas forman una porción vertical: atraviesan todas las capas y entregan una funcionalidad.
- **Qué no es:** una sola tarea por historia, ni el reparto de capas entre personas («uno hace la base, otro la API y otro el panel»).
- **Artefacto:** las tareas por capa de cada historia.
- **Tema:** U-N7.4. El contenido de cada capa lo enseña la guía 1.
- **Siguiente:** el paso 8 ordena todas las historias en una lista.

## Paso 8 · Product Backlog

- **Pregunta:** ¿Qué trabajo conocido existe para hacer evolucionar el producto?
- **Respuesta en el caso:** el Plan pide una «lista priorizada de historias separada en compromiso, Bloques 1 a 3 del alcance de ampliación y etapas del horizonte» (Tarea 4). La porción E1 → E2 va entera en el compromiso; ÉP-2 a ÉP-4, en los Bloques. La lista ordenada del caso está en EJ-N7.8.
- **Qué no es:** un plan completo del proyecto. La Scrum Guide lo define como «an emergent, ordered list of what is needed to improve the product»: crece y se reordena con lo que se aprende (el refinamiento).
- **Artefacto:** el Product Backlog ordenado.
- **Temas:** T-N7.5.1 y T-N7.5.2.
- **Siguiente:** el paso 9 elige qué parte de la lista se completa ahora.

## Pasos 9 a 12 · El período

El Plan no cuenta en Sprints de fechas fijas: cuenta en horas, con cuatro Encuentros obligatorios, a las 16, 32, 51 y 60 horas acumuladas (Plan de Trabajo, §2.5, tabla de los puntos de encuentro). En esta guía, el período (Sprint) es el tramo hasta el próximo Encuentro.

| # | Pregunta | Respuesta en el caso | Qué no es | Artefacto | Tema |
| --- | --- | --- | --- | --- | --- |
| 9 | ¿Qué subconjunto de ese trabajo vamos a completar ahora? | El período que termina en el Encuentro 3 (51 h), donde el Plan cierra el «Compromiso demostrado y validado contra su criterio de cierre (Anexo B)» (§2.5). Para la porción: HC-1 a HC-6 | Una fecha: el Plan «fija sus hitos y puntos de encuentro en horas acumuladas y no en fechas» (Anexo I, «Horas acumuladas») | Período (Sprint): hasta el próximo Encuentro | U-N7.6 |
| 10 | ¿Qué valor concreto queremos entregar al finalizar este período (Sprint)? | «Quien carga da de alta un tramo con su superficie y un bacheo sobre él, y quien consulta los ve sin poder cambiarlos» (redacción de este ejemplo) | Una lista de tareas: «Login, API, Base de datos» sería el Goal malo | Sprint Goal: un resultado | T-N7.6.2 |
| 11 | ¿Qué plan reúne el porqué, el qué y el cómo de este período (Sprint)? | El Sprint Goal (porqué), las historias elegidas (qué) y sus tareas por capa del paso 7 (cómo). Opcional para la PPS | Sólo elegir historias: sin el porqué, falta el Sprint Goal | Planning → Sprint Backlog | T-N7.6.1, T-N7.6.3 |
| 12 | ¿Cómo vamos hacia el objetivo del período y qué hay que ajustar? | La reunión de seguimiento, que el Plan fija en «hasta treinta minutos cada ocho horas trabajadas por el practicante» (Anexo D.1), y el registro de avance de cada sesión | El resultado del período, que se mira en el paso 15 | Incidencia al día | T-N7.6.4 |

Cada paso lleva al siguiente: 9 → 10 → 11 → 12 → 13.

La Scrum Guide describe el Sprint Backlog como «composed of the Sprint Goal (why), the set of Product Backlog items selected for the Sprint (what), as well as an actionable plan for delivering the Increment (how)».

## Paso 13 · Casos y plan de pruebas

- **Pregunta:** ¿Cómo demuestro que la historia cumple sus criterios?
- **Respuesta en el caso:** cada criterio de HC-1 a HC-6 se vuelve, por lo menos, un caso de prueba. La matriz criterio → caso de HC-2 y HC-5 ya está construida en EJ-N5.9 (guía 2).
- **Qué no es:** el criterio mismo. El criterio pertenece a la historia, y el caso, a la prueba.
- **Artefacto:** los casos y el plan de pruebas de la porción.
- **Tema:** el capítulo 8 de la guía 3, que aplica la guía 2 (U-N5.6 y U-N5.7).
- **Siguiente:** el paso 14 cuenta sólo lo que está demostrado.

## Paso 14 · Incremento

- **Pregunta:** ¿Qué versión demostrable sale de este período?
- **Respuesta en el caso:** el Plan reparte el trabajo en «tres incrementos —el primero, sin datos espaciales, es el del compromiso; el segundo y el tercero son los Bloques 1 y 2—» (Tarea 4). La porción E1 → E2 pertenece al primero. Una historia de la porción entra al incremento sólo cuando cumple la definición de terminado del Plan (Anexo B). Para cada historia se revisan los seis puntos:

  | Punto del terminado (Plan, Anexo B) | ¿Se cumple? |
  | --- | --- |
  | 1. Cumple sus criterios de aceptación, lo que se demuestra ante un compañero | Se completa al demostrarla |
  | 2. Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias | Se completa al construirla |
  | 3. Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla | Se completa al construirla |
  | 4. Fue revisada por un compañero —por los dos, cuando corresponde (Anexo D.3)— e integrada a la rama principal, y el sistema completo levanta con contenedores desde cero | Se completa al integrarla |
  | 5. Toda escritura que produce queda con fecha y autor | Se completa al construirla |
  | 6. Su documentación y el registro de avance están actualizados | Se completa al cerrarla |

  La columna de la derecha la llena el equipo, historia por historia. Este ejemplo no la llena: la llenaría una porción construida.
- **Qué no es:** la suma de las tareas hechas. La Scrum Guide lo dice así: «Work cannot be considered part of an Increment unless it meets the Definition of Done.» Y también: «The moment a Product Backlog item meets the Definition of Done, an Increment is born.»
- **Artefacto:** el incremento, una versión demostrable.
- **Tema:** T-N7.5.3. La definición de terminado como tema la enseña la guía 2 (T-N5.6.3).
- **Siguiente:** el paso 15 lo revisa en el Encuentro.

## Paso 15 · Compromiso validado

- **Pregunta:** ¿Qué resultado dio el período y qué se adapta?
- **Respuesta en el caso:** el Encuentro 3, a las 51 horas acumuladas, donde el compromiso se demuestra y se valida «contra su criterio de cierre (Anexo B)», y cada practicante declara cuántas horas prevé completar (Plan de Trabajo, §2.5). Lo que se aprende vuelve al Product Backlog del paso 8.
- **Qué no es:** el seguimiento del paso 12, que mira el avance; aquí se mira el resultado. Tampoco es un hito vacío: el Encuentro es el punto de control, y el trabajo es lo que se demuestra en él.
- **Artefacto:** el compromiso validado.
- **Temas:** T-N7.6.5. Los Encuentros como hitos, y la porción en un `gantt`, son de U-N7.7 (EJ-N7.10).
- **Siguiente:** el próximo período vuelve al paso 9 con la lista ya realimentada.

## Fuentes

- Marco de referencia (`01-Marco-De-Referencia/Marco-De-Referencia.md`), secciones 2 y 7, y caso de estudio dado (`01-Marco-De-Referencia/Caso-De-Estudio.md`, versión 0.2.0), secciones 1 y 3.
- Plan de Trabajo de la PPS: §1, §2.2, §2.5, Tarea 1, Tarea 3, Tarea 4, Anexo B, Anexo D.1 y Anexo I (glosario).
- The Scrum Guide, versión «November 2020», https://scrumguides.org/scrum-guide.html (consultada el 2026-12-09; licencia CC BY-SA 4.0).
- EJ-N7.2: la guía de estudio de Scrum del repositorio público hdcm-dev/Lab-Documentos, revisión `82b2fe1`, `Guides/Metodologia-Agiles/Scrum-Guide/Estudio-Guide.md`, «Paso 1 — Formalizar la Visión del producto».
- Los ejemplos de la guía 3 EJ-N7.5, EJ-N7.7, EJ-N7.8, EJ-N7.9 y EJ-N7.10, y de la guía 2, EJ-N5.9, en `Ejemplos/`.
