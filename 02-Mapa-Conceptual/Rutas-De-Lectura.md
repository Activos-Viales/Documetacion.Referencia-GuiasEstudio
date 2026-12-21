# Rutas de lectura

Este documento **resume y remite**: no enseña ningún tema. Las guías se ordenan por tema, de la 1 a la 8, y cada una se apoya en las anteriores. Pero nadie tiene que leerlas todas, ni de corrido: una **ruta de lectura** dice qué leer y en qué orden, según para qué venís. Hay ocho, de RL-1 a RL-8. Si no sabés cuál te toca, empezá por la §2.

## Índice

1. [Cómo se lee este documento](#1-cómo-se-lee-este-documento)
2. [¿Qué ruta me toca?](#2-qué-ruta-me-toca)
3. [RL-1 · Empiezo de cero](#3-rl-1--empiezo-de-cero)
4. [RL-2 · Del ciclo tradicional a SDD](#4-rl-2--del-ciclo-tradicional-a-sdd)
5. [RL-3 · IA dentro de la aplicación](#5-rl-3--ia-dentro-de-la-aplicación)
6. [RL-4 · La ruta de la PPS](#6-rl-4--la-ruta-de-la-pps)
7. [RL-5 · Tengo una pregunta puntual](#7-rl-5--tengo-una-pregunta-puntual)
8. [RL-6 · La aplicación de captura](#8-rl-6--la-aplicación-de-captura)
9. [RL-7 · Entity Framework y Clean](#9-rl-7--entity-framework-y-clean)
10. [RL-8 · Recibo un sistema hecho](#10-rl-8--recibo-un-sistema-hecho)
11. [Fuentes](#11-fuentes)

## 1. Cómo se lee este documento

**Las guías.** Son ocho, más tres complementos: los de Entorno y de Mapas, que varias guías usan, y el de CDD, una consulta opcional para comparar maneras de especificar con agentes:

| Guía | Título | De qué trata |
| --- | --- | --- |
| 1 | Arquitectura .NET Clean | La aplicación del caso por capas: dominio, casos de uso, base de datos, API y panel |
| 2 | Pruebas: unitarias, de integración y E2E | Qué prueba lleva cada capa, hasta la prueba de punta a punta (E2E) |
| 3 | Desarrollo tradicional | Del problema del organismo a las historias, las tareas técnicas y el Sprint |
| 4 | Agentes, orquestación, skills y memoria | Qué hay adentro de un agente de IA; es la base de la 5 y la 6 |
| 5 | SDD (Spec Kit) | Desarrollo guiado por especificaciones (SDD, *spec-driven development*) con un agente de código |
| 6 | Capa de IA y aplicaciones conversacionales | Un modelo de IA dentro de la aplicación de la guía 1 |
| 7 | Aplicaciones móviles con UICascaron | La aplicación de captura en campo, que funciona sin señal |
| 8 | SDD en equipo | El ciclo de la guía 5 llevado a varias personas sobre el mismo repositorio |
| Complemento | Entorno, contenedores, Git y CI | Git, contenedores, el entorno fijado, el sistema completo con Compose y la integración continua (CI) |
| Complemento | Mapas y GIS | Mapas, geometría, PostGIS, QGIS y el mapa del panel |
| Complemento | CDD | Consulta opcional: un mismo pedido especificado de cuatro maneras (tradicional, SDD con Spec Kit, SDD ágil y CDD), con su tabla comparativa |

**Los ids.** Cada guía se parte en capítulos, y cada capítulo en secciones. «U-N1.2» es un capítulo; «T-N1.2.1», una sección de ese capítulo. Los enlaces de este documento llevan al capítulo o a la sección. El número que sigue a la N dice de qué guía es:

| Ids | Guía |
| --- | --- |
| U-N1 a U-N4 | Guía 1 |
| U-N5 | Guía 2 |
| U-N7 | Guía 3 |
| U-N11 | Guía 4 |
| U-N8 | Guía 5 |
| U-N12 | Guía 6 |
| U-N13 | Guía 7 |
| U-N14 | Guía 8 |
| U-N6 | Complemento de Entorno |
| U-N9 | Complemento de Mapas |
| U-N15 | Complemento de CDD |

No hay N10: es el método con que se escriben todas las guías, no una guía.

**Tres reglas que valen para todas las rutas:**
- **Dentro de cada guía, el orden lo da su apertura.** Algunas guías no se leen en el orden de los números, y la apertura lo avisa. Por ejemplo, la guía 1 empieza por la apertura del comparativo, [T-N1.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-1) y [T-N1.9.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2), antes de [U-N1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1).
- **Los complementos se leen en el paso de la ruta que los usa,** no enteros al principio.
- **El caso de estudio es el hilo.** Todas las guías trabajan sobre el mismo sistema de inventario vial. Sus siglas (los escenarios E1 a E7, los contextos C1 a C5 y las etapas I0 a I7) están en el [marco de referencia](../01-Marco-De-Referencia/Marco-De-Referencia.md), y el caso, en [`Caso-De-Estudio.md`](../01-Marco-De-Referencia/Caso-De-Estudio.md).

## 2. ¿Qué ruta me toca?

```mermaid
flowchart TD
  P["¿Para qué venís a las guías?"]
  P --> A["Empiezo de cero"] --> RL1["RL-1"]
  P --> B["Conozco el ciclo tradicional<br/>y quiero trabajar con SDD"] --> RL2["RL-2"]
  P --> C["Quiero meter IA<br/>dentro de la aplicación"] --> RL3["RL-3"]
  P --> D["Hago la PPS"] --> RL4["RL-4"]
  P --> E["Tengo una pregunta puntual"] --> RL5["RL-5"]
  P --> F["Voy a construir<br/>la app de captura"] --> RL6["RL-6"]
  P --> G["Quiero ver<br/>Entity Framework y Clean"] --> RL7["RL-7"]
  P --> H["Recibo un sistema<br/>que hizo otro grupo"] --> RL8["RL-8"]
```

| Ruta | Para quién | Recorrido, en orden |
| --- | --- | --- |
| RL-1 | Quien empieza | El caso → guías 1, 2 y 3; después, 4 y 5 si va a trabajar con SDD, y 8 si trabaja en equipo con SDD |
| RL-2 | Quien conoce el ciclo tradicional y pasa a SDD | Guías 1, 2, 4 y 5; y 8, si trabaja en equipo con SDD |
| RL-3 | Quien integra IA en la aplicación | Guías 1, 2, 4 y 6, más [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) de la guía 3 antes de [U-N12.2](../Guias/06-Capa-IA/Capa-IA.md#u-n12-2) |
| RL-4 | El practicante de la PPS | La que fija su Plan de Trabajo, por tramos de horas (§6) |
| RL-5 | Quien consulta un tema suelto | Por pregunta, desde [`Preguntas-De-Consulta.md`](Preguntas-De-Consulta.md), hasta la sección dueña del tema |
| RL-6 | Quien construye la app de captura | Guías 1 y 2, los complementos de Entorno y de Mapas, y la guía 7 |
| RL-7 | Quien quiere ver Entity Framework y Clean, sin el recorrido entero | El problema del caso → Clean (partes de la guía 1, parte 1) → EF Core (partes de la guía 1, parte 2, y su anexo de mapeos) (§9) |
| RL-8 | Quien recibe un sistema que hizo otro grupo | El traspaso y lo pendiente → levantar desde la última etiqueta y leer sin tocar → los ADR heredados → una pieza del incremento siguiente → el traspaso propio (§10) |

## 3. RL-1 · Empiezo de cero

**Para quién.** Quien empieza con C# básico y no conoce todavía la arquitectura por capas ni la inyección de dependencias.

**Por qué entra por el caso.** Sin esa entrada, empezarías por las capas de Clean sin saber qué problema resuelven. El caso da las preguntas que te vas a hacer, y las guías las responden.

1. **El caso y su problema.** [`Caso-De-Estudio.md`](../01-Marco-De-Referencia/Caso-De-Estudio.md) y [`Estoy-Aca-Que-Aplico.md`](Estoy-Aca-Que-Aplico.md), que dice qué guía aplicar desde cada escenario, contexto o artefacto.
2. **Complemento de Entorno, primera parte:** [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (Git y ramas cortas), [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (contenedores, imágenes y volúmenes) y [U-N6.3](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (entorno fijado). La guía 1 los usa desde su primer ejemplo.
3. **Guía 1, entera,** en el orden de su apertura.
4. **Complemento de Entorno, segunda parte:** [U-N6.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-4) (la imagen de la aplicación) y [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) (el sistema desde cero con Compose).
5. **Guía 2, entera.** Dentro de ella, [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) (integración continua) va entre [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4) y [U-N5.8](../Guias/02-Pruebas/Pruebas.md#u-n5-8).
6. **Guía 3, entera.** Antes de [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), leé [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) y [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) del complemento de Mapas, porque [T-N7.3.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2) los usa. El resto de ese complemento no lo necesitás en esta ruta: si la guía 1 te manda a una sección de Mapas, seguí el enlace como una consulta, como en RL-5 (§7).
7. **Si vas a trabajar con SDD:** la guía 4 y después la 5. La guía 4 corre sus ejemplos con un servidor Ollama local y remite, para montarlo, a [T-N12.3.5](../Guias/06-Capa-IA/Capa-IA.md#t-n12-3-5) de la guía 6. Esa sección se lee sola: sólo pide [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2).

## 4. RL-2 · Del ciclo tradicional a SDD

**Para quién.** Quien ya sabe escribir historias, partirlas en tareas y trabajar por Sprint, y quiere construir con un agente de código siguiendo una especificación.

1. **Complemento de Entorno y guías 1 y 2,** como en los pasos 2 a 5 de RL-1. La guía 5 vuelve a pedir [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) en [U-N8.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3).
2. **Guía 4,** con la misma remisión a [T-N12.3.5](../Guias/06-Capa-IA/Capa-IA.md#t-n12-3-5) que en RL-1. La guía 5 pide [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2) y [U-N11.3](../Guias/04-Agentes/Agentes.md#u-n11-3) antes de su primer capítulo, [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0).
3. **Guía 5, entera.**
4. **Si querés comparar otra manera de especificar con agentes:** el [complemento de CDD](../Guias/Complemento-CDD/Complemento-CDD.md) es una consulta opcional, que contrasta SDD (Spec Kit) con el tradicional, con SDD ágil y con CDD sobre un mismo pedido. No es parte de esta ruta ni la reemplaza.

**Lo que salta.** La guía 3: la guía 5 arranca de una funcionalidad escrita en una frase, no de una historia que baja de un Sprint. Para [U-N8.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1) se recomiendan [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), [U-N7.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) y [U-N7.5](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5), pero no son requisito. Tampoco usa el complemento de Mapas: ningún capítulo de la guía 5 lo pide.

## 5. RL-3 · IA dentro de la aplicación

**Para quién.** El grupo que va a sumar un asistente con un modelo de IA a la aplicación del caso.

1. **Complemento de Entorno y guías 1 y 2,** como en los pasos 2 a 5 de RL-1.
2. **Guía 4, entera.**
3. **De la guía 3, sólo [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3)** (épicas, descubrimiento e historias), antes de [U-N12.2](../Guias/06-Capa-IA/Capa-IA.md#u-n12-2), que la pide: de sus historias «dado, cuando, entonces» sale el inventario de tareas del asistente.
4. **Guía 6, entera.** [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9) (la consola conversacional en el panel) se lee después de [U-N12.2](../Guias/06-Capa-IA/Capa-IA.md#u-n12-2). La guía vuelve sobre dos capítulos del complemento de Entorno: [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), en [T-N12.3.5](../Guias/06-Capa-IA/Capa-IA.md#t-n12-3-5), y [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5), en [U-N12.7](../Guias/06-Capa-IA/Capa-IA.md#u-n12-7).

No usa el complemento de Mapas.

## 6. RL-4 · La ruta de la PPS

### 6.1 Qué es y sobre qué plan se arma

La PPS es la práctica profesional supervisada que el Plan de Trabajo preveía para los primeros lectores de estas guías. Su Plan de Trabajo fija un compromiso mínimo de 60 horas por practicante, un techo de 200 horas, cuatro fases y diez tareas, con cuatro encuentros obligatorios a las 16, 32, 51 y 60 horas acumuladas.

Esta ruta es una ruta de lectura, no el orden de las guías:
- **Sigue el corte T-22 del Plan,** la versión que da horas por tarea. Después hubo una versión T-24, con seis fases y doce tareas y sin horas por tarea, y más tarde la vía de la PPS se cayó en favor de una nota *ad honorem* (un trabajo sin remuneración). Si la práctica se arma sobre T-24 o sobre lo que siga a la nota *ad honorem*, se rehace esta ruta y las guías no cambian.
- **Fija el orden y el tramo, no la duración.** El Plan da horas por tarea, no por capítulo: esta ruta dice en qué tramo se lee cada capítulo, no cuánto lleva.
- **«Tramo», en esta sección, es un tramo de horas del Plan,** no el tramo de la red vial del caso.

Los tramos siguen las tareas del Plan:

| Tarea | Qué entrega (resumen) | Horas del compromiso |
| --- | --- | --- |
| T1 y T2 | Entrevistas, proceso actual, glosario; dominio, fuentes de datos, catálogo e historias | 1 a 16; cierra con el encuentro 1 |
| T5, primera parte | Instalación y esqueleto | 17 a 24 |
| T3 y T4 | Arquitectura y sus registros de decisión (ADR), diccionario, convenciones; lista priorizada, plan de integración, riesgos, métricas y matriz de permisos | 25 a 32; cierra con el encuentro 2 |
| T5, segunda parte | Primera integración aprobada | 33 a 36 |
| T6, T7 y T8 | Las porciones A, B y C; la base, los datos iniciales y el alta de usuarios; pruebas, aceptación y usabilidad breve | 37 a 49 |
| Reserva | — | 50 y 51; cierra con el encuentro 3 |
| T9 | Manual, guía, diccionario final y traspaso | 52 a 57 |
| T10 | Demostración, exposición y defensa | 58 a 60; cierra con el encuentro 4 |



### 6.2 La marca PPS

Cada capítulo y cada sección de las guías lleva, debajo del título, una «Marca PPS» con uno de cuatro valores:
- **esencial:** está en el recorrido de las 60 horas (§6.3);
- **complementario:** va por encima del mínimo, hasta las 136 horas (§6.7);
- **opcional:** puede entrar hasta las 200 horas (§6.7);
- **sin fuente en el Plan:** el Plan de Trabajo no lo nombra.

La marca dice qué usa la PPS, no cuánto se desarrolla el tema: toda guía va completa. Como la ruta, las marcas son provisionales: si rige otra versión del Plan, se revisan. Las guías 4, 5 y 6 van enteras «sin fuente en el Plan», porque el Plan de Trabajo no nombra SDD, agentes ni IA.

### 6.3 El recorrido esencial, dentro de las 60 horas

La flecha indica orden; el punto y coma separa líneas que avanzan en paralelo.

| Tramo de horas (corte T-22) | Capítulos y secciones, en orden |
| --- | --- |
| Base, en paralelo desde el inicio | [U-N1.0](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0) (el C# que el proyecto exige); [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (Git) |
| T1–T2, hasta las 16 h | [U-N7.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1) (parte esencial) → [U-N7.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-2) → [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3); [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) → [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2) (sin [T-N9.2.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-5)) |
| T3, hasta las 32 h | Cuatro líneas en paralelo: la lista T3, debajo de la tabla |
| T4 | [U-N7.5](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) → [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6) esencial (Sprint Goal, Daily Scrum y Review); [U-N7.7](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-7); [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1) → [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6); la forma de las métricas de [T-N5.7.3](../Guias/02-Pruebas/Pruebas.md#t-n5-7-3); la matriz de [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) como documento (nivel × operación) |
| T5, primera integración a las 36 h | [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) → [U-N6.3](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3); [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) con [U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2) → [T-N1.9.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3) → [T-N1.9.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-4) (cierre del comparativo) → [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) sobre la entidad de ejemplo (una entidad provisoria, antes del tramo) → [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) (el ingreso al panel); [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) → [U-N4.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9) → [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3); [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) con la prueba de arquitectura; [T-N1.7.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3) (la ficha de paquete, con versiones fijadas); [U-N3.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-5) en su parte esencial (la cadena de conexión) |
| T6–T7, hasta las 51 h | Cinco líneas en paralelo: la lista T6–T7, debajo de la tabla |
| T8, validada a las 51 h | [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7) (usabilidad del alta) → [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7) |
| T9–T10, horas 52 a 60 | [T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1) (el informe de traspaso, esencial para la tarea 9; se copia de `Plantilla-Traspaso.md`, guía 3); [T-N6.5.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-4) (la guía de instalación); las fichas de hueco [H-1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#h-1) (guía de usuario por nivel) y [H-2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#h-2) (manual técnico): dos entregables del Plan que las guías plantean al final de su capítulo dueño, sin ser un capítulo |

**La lista T3** (hasta las 32 h). Cada número es una línea, y las líneas avanzan en paralelo:

1. Una línea, en este orden:
   - [T-N1.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-1)
   - [T-N1.9.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-2) (apertura del comparativo)
   - [U-N1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1)
   - [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (núcleo)
   - [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)
   - [U-N1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)
   - [T-N1.10.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-4) y [T-N1.10.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-7) (cierre de [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10))
   - [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), con [U-N7.4](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) en paralelo
2. [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) en su parte de ADR ([T-N1.7.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-1), [T-N1.7.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), después de [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)
3. [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) (del diccionario al esquema), con la apertura de [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) ([T-N2.7.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-1), [T-N2.7.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-2)) antes de [T-N2.1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3)
4. [T-N9.3.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-5) y [T-N9.4.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-5), con su base [T-N9.3.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-1), [T-N9.3.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-2), [T-N9.4.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-1) y [T-N9.4.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-3), sólo en su parte conceptual

**La lista T6–T7** (hasta las 51 h), con la misma forma:

1. Una línea, en este orden:
   - [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2)
   - cierre de [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) (sin TPT ni TPC, dos formas de mapear la herencia)
   - [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) con [T-N2.8.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-1)
   - [U-N2.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4)
2. Una línea, en este orden:
   - [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) sobre el tramo, con [T-N3.1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-5), y al cerrarla, después del cierre de [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), EJ-N1.20, el ejemplo del arranque de [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)
   - [U-N3.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2)
   - [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) (niveles 1 y 2), que completa [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) con el 403 (la respuesta HTTP «sin permiso»)
   - [U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3)
3. Una línea, en este orden:
   - [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) (columnas de fecha y autor)
   - [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6)
   - la prueba de autor de [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5)
4. Una línea, en este orden:
   - [U-N4.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-2)
   - [U-N4.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3) (después de [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1))
   - [U-N4.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-5) (después de [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4))
5. Una línea, en este orden:
   - [U-N6.4](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-4)
   - [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)
   - [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4)

**La fila T5 junta las dos partes de la tarea 5** (§6.1): la instalación y el esqueleto, de las horas 17 a 24, y la primera integración, de las 33 a 36. Si instalás en las horas 17 a 24, leé ahí [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) → [U-N6.3](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3): sólo piden [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1), de la base, y están pensados para leerse antes de la guía 1. Lo demás de la fila se lee después de T3 y T4, en el orden de la tabla.

Que todo lo que la lista T3 pone en ese tramo entre en las 32 horas es SIN VERIFICAR: la apertura del comparativo y [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) se sumaron a T3 después de fijar el tope, y la carga no se volvió a medir con un practicante. [U-N2.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9), que es opcional, no entra en la ruta.

### 6.4 Los capítulos que se parten entre tramos

Algunos capítulos piden algo que, por el orden del Plan, llega en un tramo posterior. Así se resuelve cada caso:

| Capítulo | Qué pide | Cómo se lee |
| --- | --- | --- |
| [U-N1.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) | [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6), que va en T5 | Se parte: el ADR en T3, después de [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2); la ficha de paquete ([T-N1.7.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3)) en T5, después de [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) |
| [U-N5.6](../Guias/02-Pruebas/Pruebas.md#u-n5-6) | [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1) | [U-N5.1](../Guias/02-Pruebas/Pruebas.md#u-n5-1) va en T4, antes: sólo pide [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), que es de T3 |
| [U-N3.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-5) | [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3), por la clave de firma | En T5 se lee sólo la parte esencial: la cadena de conexión, con las contraseñas fuera del repositorio. La clave de firma, después de [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) → [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) |
| [T-N9.3.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-1), [T-N9.3.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-3-2), [T-N9.4.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-1), [T-N9.4.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-3) | La práctica pide [T-N2.2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1), [U-N4.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6) y [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10) | En T3 se lee sólo la parte conceptual, la que pide la tarea 3; construir el mapa es complementario |
| [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) | [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3), que va en T5 | En T4 se escribe la matriz nivel × operación como documento de la tarea 4; las políticas que la aplican, en T6–T7 |
| [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) y [U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) | Uno pide al otro | Se corta en tres pasos: las columnas de fecha y autor ([U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5)) → la identidad del autor ([U-N3.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6)) → la prueba de autor ([U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5)) |
| [U-N5.4](../Guias/02-Pruebas/Pruebas.md#u-n5-4) | [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5), en el mismo tramo | [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) va antes |
| [U-N5.7](../Guias/02-Pruebas/Pruebas.md#u-n5-7) | [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7), en el mismo tramo | [U-N4.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-7) va antes |
| [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) | [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5), para su evaluación | Se estudia en T5; su evaluación, que el esqueleto «levanta desde cero» en otra computadora, se cierra en T6–T7, con [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) |
| [U-N3.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) | [U-N3.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) y, para el ingreso al panel, [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) | El ingreso va en T5, con [U-N4.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) antes; el 403 (sin permiso), en T6–T7, con [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) |

### 6.5 Si la PPS toma la línea C, la de SDD

Las guías 4 y 5 no están en el recorrido esencial, porque llevan la marca «sin fuente en el Plan». Si la PPS igual trabaja con SDD:
- **Primero, la guía 4:** [U-N11.1](../Guias/04-Agentes/Agentes.md#u-n11-1) → [U-N11.2](../Guias/04-Agentes/Agentes.md#u-n11-2) → [U-N11.3](../Guias/04-Agentes/Agentes.md#u-n11-3), antes de [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0), que las pide.
- **De la guía 5, como mínimo:** [U-N8.0](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0), [T-N8.2.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2) (Specify) y [T-N8.4.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1) (la verificación de conformidad), con lo que cada uno pide antes: el «Qué hay que saber antes» de su capítulo lo dice.
- **El orden respeta lo que pide cada capítulo:** [U-N8.1](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1) puede ir desde T3, porque pide [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2); [U-N8.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) y [U-N8.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3), después de T5, porque piden [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) y [U-N5.2](../Guias/02-Pruebas/Pruebas.md#u-n5-2), y [U-N8.3](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3) también [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1); [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4), en T6–T7, después de [U-N3.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2), [U-N5.3](../Guias/02-Pruebas/Pruebas.md#u-n5-3) y [T-N5.8.2](../Guias/02-Pruebas/Pruebas.md#t-n5-8-2) (las pruebas generadas con IA, de la guía 2), que el recorrido esencial no lleva y en esta línea hay que sumar.

Las horas de la guía 4 y de la guía 5 dentro de las 60 son SIN VERIFICAR: el Plan no las prevé, porque no nombra agentes ni SDD.

### 6.6 Las etapas del caso y sus hitos

El caso crece por etapas, de I0 a I7, que el [marco de referencia](../01-Marco-De-Referencia/Marco-De-Referencia.md) describe sin horas. Las porciones A, B y C son las partes del sistema que lleva cada practicante, de punta a punta, y los Bloques 1 y 2, la ampliación por encima de las 60 horas. Las horas son de esta ruta, en el corte T-22:

| Etapa | Qué demuestra | Hito |
| --- | --- | --- |
| I0 | Del problema a la lista, sin código | Tareas 1 a 4: 16 y 32 h |
| I1 | El esqueleto de punta a punta, sin geometría | 36 h |
| I2 | Porción A: el tramo con su superficie | 39 h |
| I3 | Porción B: el bacheo con su catálogo | 45 h |
| I4 | Porción C: los niveles 1 y 2, y el autor sin suplantación | 46 a 49 h |
| I5 | El cierre desde cero, en otra computadora | 51 a 60 h |
| IC | La línea C (SDD) sobre el alta de un tramo | Según la ruta de la PPS (§6.5) |
| I6 | Bloque 1: geometría, mapa y QGIS con autor | 92 h |
| I7 | Bloque 2: el tramo incompleto y el KMZ (KML comprimido) en QGIS | 128 h; aceptación a las 136 h (para el practicante C, 132 y 140 h) |
| X | Lo opcional | — |



### 6.7 Lo que va hasta las 200 horas

- **Complementario (hasta las 136 h):** [U-N2.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-6); [U-N2.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) desde QGIS; las cuentas de técnico y de consulta de [U-N3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4); [U-N4.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-4); [U-N4.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6); [U-N4.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-10); la práctica de [U-N9.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3) y [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4); [T-N9.2.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-2-5); la restauración de [U-N6.5](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5).
- **Opcional:** [U-N1.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-8); [U-N2.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9); [T-N2.8.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-2) y [T-N2.8.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-3); TPT y TPC de [T-N2.7.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-4); [U-N3.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-7); [U-N4.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-8); [U-N5.5](../Guias/02-Pruebas/Pruebas.md#u-n5-5) (completa en la guía 2); [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) (condicionado: la CI, si se provee); [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5); Sprint Planning, Sprint Backlog y Retrospective de [U-N7.6](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6); la guía 7 entera, que tiene su ruta propia (RL-6).
- **Consulta opcional, fuera de la ruta:** el [complemento de CDD](../Guias/Complemento-CDD/Complemento-CDD.md), para comparar maneras de especificar con agentes; ninguna etapa lo pide.
- **Sin fuente en el Plan:** las guías 4, 5 y 6 enteras, con [U-N12.9](../Guias/06-Capa-IA/Capa-IA.md#u-n12-9); [T-N4.3.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-3-4) y el tema oscuro de [T-N4.9.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-9-1).
- **[U-N5.8](../Guias/02-Pruebas/Pruebas.md#u-n5-8) se parte:** su parte de CI lleva la marca de [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6), opcional condicionado; su parte de verificación de la spec, la de la guía 5, sin fuente en el Plan.

## 7. RL-5 · Tengo una pregunta puntual

**Para quién.** Quien no viene a estudiar una guía, sino a resolver una duda concreta.

1. **Buscá tu pregunta en [`Preguntas-De-Consulta.md`](Preguntas-De-Consulta.md).** Cada pregunta trae su recorrido: las secciones que la responden, en orden.
2. **Si no está,** entrá por [`Estoy-Aca-Que-Aplico.md`](Estoy-Aca-Que-Aplico.md), desde tu escenario, tu contexto o el artefacto que tenés que producir, o por el [glosario](../Anexos/Glosario.md), que lleva cada término a la sección que lo define.
3. **En la sección dueña,** mirá su «Qué se necesita»: dice qué leer antes, si te falta.

## 8. RL-6 · La aplicación de captura

**Para quién.** Quien sigue la PPS con su extensión móvil: una aplicación de captura en campo que funciona sin señal.

1. **Complemento de Entorno, primera parte, y guía 1,** como en los pasos 2 y 3 de RL-1.
2. **Complemento de Entorno, segunda parte, y guía 2,** como en los pasos 4 y 5 de RL-1. Acá el complemento de Entorno va entero, de [U-N6.1](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) a [U-N6.6](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6), porque [U-N13.5](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-5) y [U-N13.7](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-7) lo piden.
3. **Complemento de Mapas:** [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5) (el mapa en el campo y la proximidad), con lo que pide antes: [U-N9.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-1) → [U-N9.2](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-2), y de [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) sólo lo conceptual ([T-N9.4.1](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-1), [T-N9.4.3](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-3) y [T-N9.4.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-5)). Construir el mapa de [U-N9.4](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) no hace falta para leer [U-N9.5](../Guias/Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5).
4. **Guía 7, entera.** Su capítulo de integración, [U-N13.8](../Guias/07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8), se apoya en otras guías según cómo trabaje el equipo: con la línea tradicional, en [U-N7.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) y [U-N7.5](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) de la guía 3; con SDD, en [U-N8.2](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) a [U-N8.4](../Guias/05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4) de la guía 5. Allí cada una va con un resumen de una o dos líneas y su enlace: la seguís si trabajás de esa manera.

En la PPS, la guía 7 es opcional: la captura sin señal queda fuera del compromiso de 60 horas (§6.7).

## 9. RL-7 · Entity Framework y Clean

**Para quién.** Quien viene a ver la arquitectura Clean en .NET y la persistencia con Entity Framework Core (EF Core), y no hace el recorrido entero. Cada paso dice qué pregunta responde.

1. **El problema del caso, en una página:** [`Caso-De-Estudio.md`, §1](../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema). ¿De qué tratan los tramos y los activos de los ejemplos? Sin esto, los ejemplos no se entienden.
2. **Si te falta C#:** [U-N1.0](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0). ¿Qué C# necesito para leer el código del caso?
3. **Si venís del esquema vista, servicio y DAL:** la apertura de [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9). ¿Qué problemas trae ese esquema y cómo se pasa a Clean?
4. **Clean, en el orden de la guía 1:** [U-N1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1) (¿cómo se arma una solución con proyectos y referencias?), [U-N1.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) (¿qué capa puede depender de cuál?), [U-N1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (¿cómo recibe una capa lo que necesita sin crearlo?), [U-N1.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) (¿qué es verdad del tramo, sin base ni API?), [U-N1.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (¿dónde vive el caso de uso y cómo se prueba?) y [U-N1.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) (¿cómo quedan las carpetas y los proyectos?). [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10), el arranque (¿dónde se registran los servicios?), va como consulta: la guía lo intercala entre [U-N1.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1) y [U-N1.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3).
5. **Para correr los ejemplos:** [U-N6.2](../Guias/Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) del complemento de Entorno (¿cómo levanto la base en un contenedor?).
6. **EF Core, en el orden de la guía 1:** [U-N2.1](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) (¿cómo se mapea el modelo a tablas y se confirma un cambio?), [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) (¿qué hacen el `DbContext` y el seguimiento?), [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2) (¿cómo me conecto a PostgreSQL desde .NET?), el cierre de [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), [U-N2.3](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) (¿cómo evoluciona el esquema con migraciones?) y [U-N2.8](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8) (¿qué herramientas trae EF Core?), con [T-N2.8.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-4) (¿qué estrategia elijo para el esquema?) y [T-N2.8.5](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-8-5) (¿cómo paso una base existente a migraciones?).
7. **Si venís de procedimientos almacenados:** [T-N2.7.6](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6). ¿Cómo llamo mi SQL, mis funciones y mis procedimientos desde EF Core?
8. **Como contraste, opcional:** [U-N2.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-9). ¿Qué cambia frente a un DAO tradicional que propaga la transacción?
9. **El [anexo de mapeos](../Guias/01-Arquitectura-NET-Clean/Anexo-Mapeos-EF-Core.md),** con su póster LG-01E. ¿Cómo se ve cada mapeo en el código y en la base? No enseña: remite a la sección dueña de cada fila.

**Lo que salta.** La API y el panel (partes 3 y 4 de la guía 1), las guías 2 a 8 y la PPS. Si un capítulo te manda a una de ellas, seguí el enlace como una consulta, como en RL-5 (§7).

**El orden.** Donde esta ruta y la apertura de la guía 1 difieren, manda la apertura: [U-N2.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2) va antes del cierre de [U-N2.7](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), y [U-N1.10](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) se intercala en Clean.

## 10. RL-8 · Recibo un sistema hecho

**Para quién.** Quien continúa un sistema que construyó otro grupo: entra por un incremento ya avanzado (por ejemplo, I5) y recibe lo anterior hecho, con su traspaso. Tiene dos tareas que esta ruta ordena: leer el traspaso ajeno y llevarlo a la práctica (levantar el sistema, verificarlo y decidir qué tocar), y al final escribir el propio para el grupo que siga.

1. **El traspaso, el caso y lo que quedó sin decidir.** El `TRASPASO.md` recibido, leído con [T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1) (qué lleva cada una de sus siete partes); el problema del caso en [`Caso-De-Estudio.md`, §1](../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-problema); y lo pendiente como lista de trabajo heredada, con [T-N7.8.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3). ¿Qué recibo y qué falta?
2. **Levantar el sistema desde la última etiqueta, y leer código ajeno sin tocarlo.** [T-N7.8.2](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-2) (levantar desde la etiqueta y verificar antes de cambiar) y [U-N1.9](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-9) (leer un sistema existente antes de cambiarlo). ¿Levanta como dice el traspaso, y pasan sus pruebas?
3. **Los ADR heredados y la prioridad de lo pendiente.** [T-N1.7.4](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-4) (¿sigo cada decisión o la reemplazo?), con la plantilla de [T-N1.7.2](../Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2); y la lista de [T-N7.8.3](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-3), ordenada. ¿Qué se toca primero?
4. **Una pieza del incremento siguiente, no el incremento entero.** Con la guía de la línea que siga el grupo, como en RL-4 (§6). ¿Qué pieza cabe y cómo se integra sin romper lo recibido?
5. **El traspaso propio y la defensa.** [T-N7.8.1](../Guias/03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-8-1), con la plantilla `Plantilla-Traspaso.md` de la guía 3 y su ejemplo lleno, EJ-N7.11, sobre `id1-i5`. ¿Qué le dejo al grupo que sigue?

**En la PPS.** Sobre los mismos tramos de horas que RL-4 (§6.3), como guía y no como horario fijo:

| Horas | Qué se hace | Paso |
| --- | --- | --- |
| 1 a 16 | El traspaso, el caso y lo que quedó sin decidir | 1 |
| 17 a 24 | Levantar el sistema desde la última etiqueta y leer código ajeno sin tocarlo | 2 |
| 25 a 32 | Revisar los ADR heredados y priorizar lo pendiente | 3 |
| 33 a 51 | Una pieza del incremento siguiente | 4 |
| 52 a 60 | El traspaso propio y la defensa | 5 |

**Lo que salta.** Las guías que enseñan a construir desde cero lo que ya está hecho: se consultan cuando el código recibido lo pide, como en RL-5 (§7).

## 11. Fuentes

- **Plan de Trabajo de la PPS,** corte T-22: las tareas, sus horas y los encuentros (§6.1), y las horas de los Bloques 1 y 2 (§6.6). Es un documento de la práctica y no está publicado en este repositorio.
- **Las guías de este repositorio:** cada ruta remite a sus capítulos y secciones por id.
