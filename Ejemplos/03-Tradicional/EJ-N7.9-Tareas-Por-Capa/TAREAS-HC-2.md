# Tareas por capa de HC-2 · Dar de alta un tramo con su superficie

Del caso de estudio (escenario E1, etapa I2): la historia HC-2 bajada a tareas por capa que forman una porción vertical, en el orden de la definición de terminado del Plan de Trabajo de la PPS. Qué va dentro de cada capa no se explica aquí: lo enseña la guía 1 (U-N1.2, T-N1.2.1), y cada tarea remite al tema y al ejemplo que la construyen.

## Índice

1. [La historia](#1-la-historia)
2. [El análisis que corre en paralelo](#2-el-análisis-que-corre-en-paralelo)
3. [Las tareas por capa](#3-las-tareas-por-capa)
4. [La porción vertical](#4-la-porción-vertical)
5. [Lista de verificación](#5-lista-de-verificación)

## 1. La historia

Texto del caso de estudio (`01-Marco-De-Referencia/Caso-De-Estudio.md`, «Las historias»), sin cambios:

> **HC-2 · Dar de alta un tramo con su superficie** (E1, C4; etapa I2). Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar.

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

## 3. Las tareas por capa

Las capas son las cinco del Plan de Trabajo de la PPS: dominio, aplicación, infraestructura, interfaz de programación (API) y panel. La guía 1 parte la API en dos proyectos, `WebAPI` y `Contracts` (T-N1.2.1, T-N1.6.3); aquí cuentan como una capa.

El orden lo pone la definición de terminado del Plan, puntos 2 y 3: «Su regla de negocio está implementada en la capa de aplicación, con pruebas unitarias» y «Está expuesta en la interfaz de programación y, si es una escritura, tiene una prueba de integración contra PostgreSQL + PostGIS que pasa; recién entonces se construye su pantalla».

En la plantilla de historia de usuario de la guía 3, esta tabla llena el campo «Tareas por capa», que responde a la pregunta «¿Qué trabajo de implementación pide, capa por capa?».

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

## 5. Lista de verificación

La usa quien revisa la lista de tareas de una historia. `SALIDA.md` la aplica a este documento.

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

## Fuentes

- El caso de estudio de las guías (`01-Marco-De-Referencia/Caso-De-Estudio.md`, versión 0.2.0): HC-2, el diccionario del tramo y el conjunto de ejemplo.
- Plan de Trabajo de la PPS: la definición de terminado (puntos 1 a 6), la tarea 3 (las capas), la tarea 5 (el esqueleto por referente y «ramas cortas y solicitudes de integración revisadas»), la tarea 6 («Implementar cada caso de uso en todas las capas») y el reparto por porciones verticales.
- Task y Sub-task: https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`, `Guides/Metodologia-Agiles/Scrum-Guide/guia-organizacion-proyecto-jira.md`, líneas 70 y 72 (consultado el 2026-12-09).
