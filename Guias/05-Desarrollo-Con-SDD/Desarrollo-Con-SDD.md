---
doc_id: guia-05-desarrollo-con-sdd
doc_type: study-guide
title: "SDD (Spec Kit)"
version: 0.5.0
status: borrador
origin: ai-assisted
confidence: "alta en lo citado de Spec Kit v1.4.9 (etiqueta y commit 37ab63b) y en lo capturado en SALIDA.md (EJ-N8.5 a EJ-N8.9 y EJ-N8.17, cada sesión con el agente copiada, no redactada); media en lo rotulado como criterio de esta guía y en las equivalencias entre B y C (EJ-N8.12), que son analogías; los datos del caso y las respuestas del practicante para clarify son ILUSTRATIVOS. Una corrida con un agente no es determinista: otra corrida con la misma consigna puede dar otro texto. SIN VERIFICAR: el ciclo con un modelo local (ningún ejemplo lo corre), la tabla de decisión de niveles de T-N8.1.2, el minuto del video del esquema SDLC ↔ SDD, si la constitución sola alcanza para que aparezcan tareas de prueba, si el gancho de una extensión puede correr pruebas, la versión de Python con que se armó la matriz de EJ-N8.9 y la causa de la corrida anómala anotada en U-N8.4. EJ-N8.10, la comparación de la integración ID-2, se escribió con lo registrado en sus piezas: es un contraste y no mide cuál línea conviene"
owner: "<responsable del repo de guías>"
last_review: 2026-12-20
audience: [practicante que ya construyó la arquitectura de la guía 1, leyó la guía 4 y va a construir una funcionalidad del caso con un agente de código]
prerequisites: ["Guía 1: U-N1.2, U-N1.4 a U-N1.6, U-N3.2", "Guía 2: U-N5.2, U-N5.3; U-N5.5 para la prueba E2E (EJ-N8.17)", "Guía 4: U-N11.1 a U-N11.3", "Complemento de Entorno: U-N6.1", "Para instalar Spec Kit (T-N8.0.5): Python 3.11+, uv, git y la clave de integración del agente", "Recomendadas para U-N8.1, no requisito: guía 3, U-N7.3 a U-N7.5"]
sdk_validado: "Spec Kit (specify-cli) 1.4.9, etiqueta v1.4.9, commit 37ab63b4bd3040d66dbdabfe212007500bf34b9d, instalado con uv 0.13.13 y git 2.47.3 sobre Python 3.13.18 (python:3.13.18-slim, sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7; EJ-N8.5); agente de código: Claude Code 2.1.310 con el modelo claude-opus-5-5, sin interfaz interactiva (claude -p), en todas las sesiones de EJ-N8.5 a EJ-N8.9 y en la parte b de EJ-N8.17; SDK 10.0.403 (global.json; mcr.microsoft.com/dotnet/sdk:10.0.403, sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e; EJ-N8.9, EJ-N8.17); runtime mcr.microsoft.com/dotnet/aspnet:10.0.14 (sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c; EJ-N8.17); base postgis/postgis:18-3.7 (sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269; EJ-N8.9, EJ-N8.17); navegador mcr.microsoft.com/playwright:v1.62.1-noble (sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e) con el servidor playwright@1.62.0 y el cliente Microsoft.Playwright.NUnit 1.62.0 (EJ-N8.17); Docker Engine 29.10.1 y Docker Compose v5.8.1 (EJ-N8.17); todo el 2026-12-09"
traces: [U-N8.0, U-N8.1, U-N8.2, U-N8.3, U-N8.4,
         T-N8.0.1, T-N8.0.5, T-N8.0.6, T-N8.0.4, T-N8.0.3,
         T-N8.1.1, T-N8.1.3, T-N8.1.2,
         T-N8.2.1, T-N8.2.2, T-N8.2.3,
         T-N8.3.1, T-N8.3.2, T-N8.3.4, T-N8.3.3,
         T-N8.4.4, T-N8.4.1, T-N8.4.3, T-N8.4.2,
         EJ-N8.4, EJ-N8.5, EJ-N8.6, EJ-N8.7, EJ-N8.8, EJ-N8.9, EJ-N8.10,
         EJ-N8.12, EJ-N8.16, EJ-N8.17, EJ-N8.18]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Guias/04-Agentes/, Guias/08-SDD-En-Equipo/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Ejemplos/05-SDD/, Ejemplos/01-Clean/EJ-N1.11-Esqueleto/, Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/, 02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md, 03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md, "Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md (EJ-N8.10)", "Spec Kit en v1.4.9 (github/spec-kit, 37ab63b; EJ-N8.16)", "Lab-Documentos en 4510b22 (EJ-N8.4) y 82b2fe1 (T-N8.1.2)"]
guia: 5
nucleos: [N8]
escenarios: [E1, E2]
---

# SDD (Spec Kit)

<a id="indice"></a>
## Índice

- [Cómo leer esta guía](#g5-como-leer)
- [U-N8.0 El mapa de la estructura: de una funcionalidad al código](#u-n8-0)
  - [T-N8.0.1 De una funcionalidad a la spec](#t-n8-0-1)
  - [T-N8.0.5 Las capas de la estructura](#t-n8-0-5)
  - [T-N8.0.6 Quién orquesta: las variantes](#t-n8-0-6)
  - [T-N8.0.4 Quién hace qué en cada paso](#t-n8-0-4)
  - [T-N8.0.3 Ubicarse: qué paso aplico](#t-n8-0-3)
- [U-N8.1 Qué es SDD y por qué existe](#u-n8-1)
  - [T-N8.1.1 SDD y sus vecinos](#t-n8-1-1)
  - [T-N8.1.3 El ciclo de Spec Kit](#t-n8-1-3)
  - [T-N8.1.2 Los tres niveles](#t-n8-1-2)
- [U-N8.2 Constitución y especificación](#u-n8-2)
  - [T-N8.2.1 Constitución](#t-n8-2-1)
  - [T-N8.2.2 Specify](#t-n8-2-2)
  - [T-N8.2.3 Clarify](#t-n8-2-3)
- [U-N8.3 Del plan al código sobre Clean](#u-n8-3)
  - [T-N8.3.1 Plan](#t-n8-3-1)
  - [T-N8.3.2 Tareas](#t-n8-3-2)
  - [T-N8.3.4 Checklist y analyze](#t-n8-3-4)
  - [T-N8.3.3 Implementar con un agente](#t-n8-3-3)
- [U-N8.4 Verificar contra la spec](#u-n8-4)
  - [T-N8.4.4 Converge](#t-n8-4-4)
  - [T-N8.4.1 Verificación de conformidad](#t-n8-4-1)
  - [T-N8.4.3 Revisión humana y firma](#t-n8-4-3)
  - [T-N8.4.2 Deriva: el cambio entra por la spec](#t-n8-4-2)

<a id="lamina"></a>
## La lámina de la guía

![LG-05E](LG-05E-pantalla.png)

Es la pizarra «C · SDD (Spec Kit)»: el ciclo de Spec Kit, de GitHub, desde la funcionalidad («quiero que el sistema haga esto») hasta la implementación y las pruebas, con lo que deja cada paso, y arriba el mapa de la estructura.

Archivos: [LG-05E-pantalla.png](LG-05E-pantalla.png) (pantalla), [LG-05E.png](LG-05E.png) (impresión), [LG-05E.svg](LG-05E.svg) y su definición, [LG-05E.def.json](LG-05E.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

**Lámina complementaria, LG-05.** ![LG-05](LG-05-pantalla.png)

Variante: SDD ágil (origen público: Lab-Documentos). Se llama así porque los agentes que intervienen trabajan con métodos ágiles (Scrum, backlog y sprints), aunque el flujo arma la especificación entera antes de codificar; no quiere decir que Spec Kit no sea ágil. Es la segunda lámina de la serie de contraste: el mismo descenso del producto, pero cada porción se ejecuta con SDD.

Archivos: [LG-05-pantalla.png](LG-05-pantalla.png) (pantalla), [LG-05.png](LG-05.png) (impresión), [LG-05.svg](LG-05.svg) y su definición, [LG-05.def.json](LG-05.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="g5-como-leer"></a>
## Cómo leer esta guía

Sin marca PPS: este apartado no enseña un tema; dice cómo está armada la guía. Se lee antes de U-N8.0.

**Qué es.** La guía 5 enseña a construir una funcionalidad del caso con un agente de código y con Spec Kit, siguiendo el desarrollo guiado por especificaciones (SDD, *spec-driven development*): primero se escribe qué tiene que hacer la funcionalidad, la spec, y de ella salen el plan, las tareas y el código, que al final se contrasta con lo escrito. Spec Kit es la herramienta abierta (MIT) que GitHub publicó el 2/9/2025 y mantiene con su personal y la comunidad; no es una norma de un organismo ni un consenso de la industria ([T-N8.1.1](#t-n8-1-1)). Cómo trabaja un equipo con SDD está en la guía 8, [«SDD en equipo»](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1).

**Para quién.** El practicante de la PPS, de cualquiera de los tres perfiles (perfil A, B o C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), que ya sabe la arquitectura de la guía 1, ya escribió a mano una skill y un agente con la guía 4 y va a construir una funcionalidad del caso con un agente de código. La guía 3 no hace falta: esta guía arranca de una funcionalidad en una frase («quiero que el sistema haga esto»), no de una historia.

**Qué deja.** Al terminar, el lector ubica cada pieza y cada paso, y dice quién orquesta, qué artefacto falta y qué decide la persona ([U-N8.0](#u-n8-0)); explica en qué difiere SDD del pedido suelto, de la cascada y de la documentación generada, nombra los pasos del ciclo y elige el nivel de spec ([U-N8.1](#u-n8-1)); escribe la constitución del proyecto vial, especifica E1 en `spec.md` desde una frase y corre clarify ([U-N8.2](#u-n8-2)); deriva `plan.md` y `tasks.md`, ordena por capa, revisa los artefactos antes de implementar e implementa con un agente ([U-N8.3](#u-n8-3)); pide las pruebas desde la spec, corre converge, arma la matriz criterio → prueba sin filas vacías, distingue un defecto de implementación de un cambio de intención y actualiza la spec cuando E2 cambia el comportamiento ([U-N8.4](#u-n8-4)). Los artefactos que quedan son los de EJ-N8.5 a EJ-N8.9, EJ-N8.17 y EJ-N8.18, sobre la funcionalidad E1.

**Qué hay que saber antes.** De la guía 1, [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2), de [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4) a [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) y [U-N3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2); de la guía 2, [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2) y [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3), y [U-N5.5](../02-Pruebas/Pruebas.md#u-n5-5) para la prueba de punta a punta; de la guía 4, de [U-N11.1](../04-Agentes/Agentes.md#u-n11-1) a [U-N11.3](../04-Agentes/Agentes.md#u-n11-3); del complemento de Entorno, [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1). Cada capítulo dice los suyos.

**Cómo se lee.** La guía tiene dos partes. La parte 1, el diseño, va de U-N8.0 a U-N8.3 y cubre los pasos SK-0 a SK-8; la parte 2, las pruebas, es U-N8.4 y empieza en SK-9, converge. Las secciones van en orden de lectura, no por número, y la apertura de cada capítulo lo avisa. En esta guía, B y C son las líneas del método: la línea B es el desarrollo tradicional de la guía 3 y la línea C es SDD, esta guía ([Marco de referencia, §7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)); los practicantes se nombran «perfil A, B o C».

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan. Entre paréntesis, «ruta C» dice cuánto lo usa la ruta de la PPS (RL-4) cuando toma la línea C ([Marco de referencia, §8](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)).

**La lámina y las plantillas.** La lámina de la guía, «C · SDD (Spec Kit)», dibuja el ciclo de SK-0 a SK-9 y corta las dos partes en el mismo lugar que la guía. La lámina complementaria, «Variante: SDD ágil», dibuja otra variante, que la guía no enseña. Las tres plantillas (spec, plan y tareas) son las de Spec Kit `v1.4.9`, comentadas en español, con el aviso de su licencia MIT al pie.

**Parte 1 · El diseño**

<a id="u-n8-0"></a>
## U-N8.0 El mapa de la estructura: de una funcionalidad al código

Marca PPS: sin fuente en el Plan

**Qué es.** Vas a construir una funcionalidad del caso con un agente de código y con Spec Kit, la herramienta abierta de GitHub para el desarrollo guiado por especificaciones (SDD, *spec-driven development*). Antes del primer comando, este capítulo te da el mapa: qué se escribe antes del código, qué piezas hay entre lo que pedís y el código, quién decide el paso siguiente, qué hace la persona y qué hace el agente en cada paso, y cómo saber en qué paso estás. Qué es SDD y por qué existe se trata en [U-N8.1](#u-n8-1); cada paso del ciclo se enseña en su capítulo, de [U-N8.2](#u-n8-2) a [U-N8.4](#u-n8-4).

**Para quién.** El practicante de cualquiera de los tres perfiles (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que ya leyó la guía 4 y va a construir una funcionalidad con su agente. El escenario es E1, el alta de un tramo de la red vial con su superficie ([Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), y el contexto es C1, el método: la misma arquitectura construida con el desarrollo tradicional (línea B, guía 3) o con SDD (línea C, esta guía) ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Frente a una funcionalidad, ubicás cada pieza y cada paso: decís quién orquesta, qué artefacto falta y qué decide la persona. Se comprueba con el ejercicio de EJ-N8.18: ubicar cinco artefactos de E1 en el mapa (en qué capa están, qué paso los dejó, qué paso sigue y qué decide la persona), y con las preguntas de identificación de las cinco secciones. Este capítulo todavía no ejercita puntos de la definición de terminado.

**Qué hay que saber antes.**
- [U-N11.2](../04-Agentes/Agentes.md#u-n11-2) (guía 4, «Agente, subagente y orquestación») y [U-N11.3](../04-Agentes/Agentes.md#u-n11-3) («Skills y memoria»), con su prerrequisito [U-N11.1](../04-Agentes/Agentes.md#u-n11-1) («Modelo, contexto y herramienta»). Allí escribiste a mano una skill y un agente; acá Spec Kit trae esas piezas hechas, una por paso.
- Para el paso 0 ([T-N8.0.5](#t-n8-0-5)): Python 3.11 o más, `uv`, tu agente de código instalado y un repositorio git con el esqueleto EJ-N1.11 (AC, guía 1; [T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)). Git y las ramas se aprenden en [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno).
- La guía 3 no hace falta: esta guía arranca de una funcionalidad en una frase, no de una historia que baja de un plan de equipo.

**Temas.** Van en orden de lectura, no por número: primero lo que se escribe antes del código; después las piezas, que se leen antes que el ciclo; luego quién hace qué en cada paso, y cierra cómo ubicarse. La cabecera de cada sección dice qué paso del ciclo enseña: SK-0 a SK-9 son los pasos 0 a 9 de Spec Kit, como los numera la lámina de la guía. [T-N8.0.1 De una funcionalidad a la spec](#t-n8-0-1) · [T-N8.0.5 Las capas de la estructura](#t-n8-0-5) · [T-N8.0.6 Quién orquesta: las variantes](#t-n8-0-6) · [T-N8.0.4 Quién hace qué en cada paso](#t-n8-0-4) · [T-N8.0.3 Ubicarse: qué paso aplico](#t-n8-0-3)

<a id="t-n8-0-1"></a>
### T-N8.0.1 De una funcionalidad a la spec

Marca PPS: sin fuente en el Plan (ruta C: esencial) · Escenarios: E1 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué se escribe antes del código cuando una funcionalidad se construye con SDD, en qué orden, y quién lo escribe.

**Qué se necesita.** Saber qué es un agente de código ([T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1)). Nada más: esta sección no corre ningún comando.

Con un agente de código, una frase alcanza para recibir cientos de líneas de código. Lo que no queda es lo que esas líneas tenían que hacer: estaba en tu cabeza y en la frase, y la frase no alcanza para decir si el código cumple. En SDD la frase no va al código: va primero a un documento que dice qué tiene que hacer la funcionalidad y por qué, la especificación. De la especificación sale un plan, del plan las tareas, de las tareas el código, y el código se contrasta con la especificación. Esta sección muestra ese recorrido en grande; cada paso se enseña en su capítulo. La frase que se usa en toda la guía es la de E1, el alta de un tramo.

#### 2. Definición

Cuatro términos de apoyo. Una **funcionalidad** (*feature*, en Spec Kit) es lo que se pide en una frase, «quiero que el sistema haga esto», y recibe su propia carpeta de trabajo. Un **artefacto** es un archivo que deja un paso del trabajo y que usa el paso siguiente: una especificación, un plan, una lista de tareas, el código. Un **agente de código** es un programa que, guiado por un modelo de lenguaje, lee el repositorio, escribe archivos y corre órdenes (Claude Code, GitHub Copilot y otros; [T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1)). La **spec** es la forma corta de especificación, y así la llama esta guía.

**Tengo una funcionalidad en una frase: ¿qué escribo antes del código, y con quién?**

**Respuesta: la especificación de la funcionalidad, la spec (`spec.md`), que el agente redacta desde tu frase y que vos revisás antes de seguir.**

Resuelve que lo que la funcionalidad tiene que hacer quede escrito antes de construirla, y que haya algo contra qué contrastar el código. Spec Kit lo resume en una línea: «Define what to build and why, then turn the specification into a plan, tasks, and working code» (definí qué construir y por qué, y después convertí la especificación en un plan, en tareas y en código que funciona; `README.md`, líneas 102 y 103). La spec dice el qué y el porqué, no el cómo: el paso que la escribe pide «Focus on the **what** and **why** — the user-facing behavior and goals — not the tech stack, which belongs in `/speckit.plan`» (el comportamiento que ve quien usa el sistema y sus objetivos, no las tecnologías, que van en el plan; `docs/reference/agentic-sdd.md`, línea 53). La respuesta tiene una segunda mitad, «con quién»: la persona trae la frase, el agente redacta, y la persona revisa cada resultado antes de seguir, «one at a time, reviewing each result before continuing» (`README.md`, línea 107). Qué revisa la persona en cada paso es [T-N8.0.4](#t-n8-0-4).

En un proyecto que ya tiene código, como el esqueleto de la guía 1 sobre el que corre esta guía, la spec es la del cambio, no la de todo el sistema: «The new `spec.md` defines the change you intend to make, not a retroactive specification of every existing behavior» (`docs/how-to/existing-projects.md`, líneas 75 a 77).

**Qué no es:** elegir qué funcionalidad construir ni priorizar entre funcionalidades. SDD parte de una idea que alguien ya trae: «The workflow begins with an idea—often vague and incomplete» (el trabajo empieza con una idea, muchas veces vaga e incompleta; `spec-driven.md`, línea 21). Qué funcionalidad conviene construir, y en qué orden, se decide antes y con otras herramientas; en la línea tradicional, con las de la guía 3. Dentro de la funcionalidad, en cambio, la spec y el paso de aclarar sí precisan requisitos: «The AI asks clarifying questions, identifies edge cases, and helps define precise acceptance criteria» (el agente hace preguntas, encuentra casos borde y ayuda a definir criterios de aceptación precisos; la misma línea). Tampoco es escribir la spec después del código para documentarlo: se escribe antes, y el código se construye desde ella.

El recorrido entero, con el nombre de cada artefacto:

```mermaid
flowchart LR
  F["La frase<br/>«quiero que el sistema haga esto»"] --> S["spec.md<br/>qué y por qué"]
  S --> P["plan.md<br/>con qué y cómo"]
  P --> T["tasks.md<br/>en qué orden"]
  T --> C["El código"]
  C -.->|se contrasta con| S
  K["constitution.md<br/>una vez por proyecto"] -.-> S
  K -.-> P
```

La constitución, abajo, son los principios que valen para todas las funcionalidades del proyecto: se escribe una sola vez y la usan los pasos de cada funcionalidad ([T-N8.2.1](#t-n8-2-1)). El artefacto que deja esta sección es la frase de la funcionalidad, y es lo que usa la pregunta siguiente: ¿qué piezas hay entre esa frase y el código, y dónde vive cada una? ([T-N8.0.5](#t-n8-0-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La frase de E1 es la entrada de toda la guía: «Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar» (historia HC-2 del [caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)) | C1: con C, la frase va a la spec; C4 (la superficie) entra en la spec de E1, no en esta sección |
| E2 | No aplica en este capítulo: el bacheo entra como un cambio que pasa por la spec, en [U-N8.3](#u-n8-3) y [U-N8.4](#u-n8-4) | — |
| E3 a E7 | No aplica: la guía 5 conduce E1 y E2. E7, del problema a las tareas del equipo, es anterior a la frase: es el descenso que enseña la guía 3 | — |

En C1, con la línea tradicional (B), lo que se escribe antes del código es la historia «dado, cuando, entonces» y sus tareas por capa (guía 3). Las dos líneas se leen lado a lado en la tabla de [T-N8.1.1](#t-n8-1-1).

#### 4. Ejemplos concretos

Esta sección no tiene ejemplo propio: es la vista de conjunto, y cada artefacto del recorrido tiene su ejemplo en el tema que lo enseña. La spec de E1 escrita desde la frase es EJ-N8.6, en [T-N8.2.2](#t-n8-2-2); la constitución, EJ-N8.5, en [T-N8.2.1](#t-n8-2-1); el plan y las tareas, EJ-N8.8, en [U-N8.3](#u-n8-3). La frase de E1 no es un ejemplo construido: es un dato del caso de estudio, y sus datos son ILUSTRATIVOS (inventados para las guías).

#### 5. Preguntas guía

- Escribí la frase de otra funcionalidad del caso: consultar los tramos de una ruta.
  *Pista:* la forma de HC-2 en el caso de estudio y la plantilla de la parte 7.
- Te pasan esta frase: «Hacé un endpoint POST /tramos que guarde en la tabla `tramos` de PostgreSQL». ¿Qué parte no va en la frase, y en qué artefacto va?
  *Pista:* la cita de `agentic-sdd.md` en la parte 2 y la caja `plan.md` del diagrama.
- ¿Qué pasa si el agente sigue al paso siguiente y nadie leyó la spec que escribió?
  *Pista:* la segunda mitad de la respuesta, en la parte 2, y [T-N8.0.4](#t-n8-0-4).
- ¿Cuándo no aplica? Cuando el cambio es chico: un error de tipeo, un texto de la pantalla, una corrección acotada. Spec Kit no pide el ciclo para todo cambio; cuándo conviene y cuándo no se discute en [T-N8.0.3](#t-n8-0-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Hacé el alta de tramos con un endpoint POST y Entity Framework» | «Como persona de carga, quiero registrar un tramo con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar» |
| La frase va directo al agente para que escriba el código | La frase va al paso que escribe la spec, y la spec se revisa antes del plan |
| La spec se escribe al final, mirando el código | La spec se escribe antes, y el código se contrasta con ella |
| Una spec que describe todo el sistema existente | Una spec que describe el cambio que se quiere hacer |

**Antipatrones.** Poner el cómo en la frase (tablas, endpoints, bibliotecas): eso decide el plan. Seguir de un paso a otro sin leer lo que dejó el agente. Tratar la spec como un trámite que se completa para poder programar.

**Puntos clave.**
- Antes del código se escribe la spec: qué hace la funcionalidad y por qué.
- La spec la redacta el agente desde tu frase; la revisás vos antes de seguir.
- De la spec salen el plan, las tareas y el código, y el código se contrasta con ella.
- La frase no dice cómo: eso es del plan.

#### 7. Anexo

Plantilla comentada de la frase de una funcionalidad, la que se le pasa al paso que escribe la spec ([T-N8.2.2](#t-n8-2-2)):

```text
Como <quién usa el sistema>, quiero <lo que el sistema tiene que hacer>, para <por qué le sirve>.
<Opcional: lo que la spec tiene que pedir, por ejemplo las pruebas de cada criterio.>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Como … | ¿Quién usa la funcionalidad? Un actor del caso, no un componente |
| quiero … | ¿Qué tiene que poder hacer, dicho sin tecnologías? |
| para … | ¿Para qué le sirve? Es el porqué que la spec conserva |
| Lo que la spec tiene que pedir | ¿Hay algo que la spec tiene que exigir sí o sí? Las pruebas, por ejemplo, salen de la spec sólo si se piden ([T-N8.2.2](#t-n8-2-2)) |

**Lista de verificación.**
- [ ] La frase nombra a quién la usa, qué hace y para qué.
- [ ] No nombra tablas, endpoints, bibliotecas ni capas.
- [ ] Describe un cambio, no todo el sistema.
- [ ] Hay una persona que va a revisar la spec antes del plan.

**Fuentes.** Spec Kit, etiqueta `v1.4.9` (commit `37ab63b`, 8/12/2026), https://github.com/github/spec-kit/tree/v1.4.9, consultado el 9/12/2026: `README.md` (líneas 102 a 121), `docs/reference/agentic-sdd.md` (línea 53), `docs/how-to/existing-projects.md` (líneas 75 a 77) y `spec-driven.md` (línea 21). Licencia MIT, «Copyright GitHub, Inc.». El caso de estudio de las guías, historia HC-2 (`01-Marco-De-Referencia/Caso-De-Estudio.md`).

<a id="t-n8-0-5"></a>
### T-N8.0.5 Las capas de la estructura

Paso: SK-0 · Marca PPS: sin fuente en el Plan (ruta C: esencial) · Escenarios: E1 · Ejemplos: EJ-N8.5 (AC, el paso 0; la constitución, en [T-N8.2.1](#t-n8-2-1)) · EJ-N8.18 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué seis piezas hay entre lo que pedís y el código, dónde vive cada una en el repositorio y qué hace el paso 0, `specify init`, para dejarlas listas.

**Qué se necesita.** Python 3.11 o más, `uv`, git, tu agente de código instalado y un repositorio git con el esqueleto EJ-N1.11. De la guía 4, qué son un agente, una skill y la memoria ([U-N11.2](../04-Agentes/Agentes.md#u-n11-2) y [U-N11.3](../04-Agentes/Agentes.md#u-n11-3)).

Entre «quiero que el sistema haga esto» y el código no hay sólo un agente: hay alguien que decide el orden de los pasos, una persona que trae la funcionalidad y revisa, el agente que escribe, las instrucciones que el agente sigue en cada paso, los principios del proyecto y los archivos que quedan en el repositorio. Son seis capas, y están todas a la vez: no son pasos. En la guía 4 construiste algunas a mano; con Spec Kit vienen hechas, y las deja en el repositorio un solo comando, que se corre una vez por proyecto. Esta sección presenta las seis y ese comando, con la corrida de EJ-N8.5.

#### 2. Definición

Cuatro términos de apoyo. Una **skill** es un paquete de instrucciones que el agente carga cuando se la pide por su nombre ([T-N11.3.1](../04-Agentes/Agentes.md#t-n11-3-1)). **Orquestar** es decidir qué paso va, en qué orden y cuándo se pasa al siguiente ([T-N11.2.3](../04-Agentes/Agentes.md#t-n11-2-3)). Una **integración** es la adaptación de Spec Kit a un agente de código, y su **clave** es el nombre con que se la elige: `claude` para Claude Code, `copilot` para GitHub Copilot; no es una contraseña. **`uv`** es un instalador de herramientas de Python; con él se instala `specify`, el programa de Spec Kit.

**¿Qué piezas hay entre lo que pido y el código, y dónde vive cada una?**

**Respuesta: las seis capas de la estructura: quién orquesta, la persona, el agente, los prompts estructurados y las skills, la memoria y los artefactos en el repositorio.**

Resuelve saber, frente a cualquier archivo o cualquier decisión, a qué pieza pertenece. Las seis capas son el modelo de esta guía y de su lámina (criterio de esta guía), no rótulos de Spec Kit; la columna «En Spec Kit 1.4.9» dice qué pone la herramienta en cada una. La capa de arriba decide el orden de las demás:

| Capa | En Spec Kit 1.4.9 | Dónde vive | La construye a mano la guía 4 |
| --- | --- | --- | --- |
| **Quién orquesta** | La persona: corre los pasos en el chat del agente, de a uno, «reviewing each result before continuing» (`README.md`, línea 107). Las otras variantes, en [T-N8.0.6](#t-n8-0-6) | En la persona; o en `.specify/workflows/speckit/workflow.yml`, si se usa el flujo automático | [T-N11.2.3](../04-Agentes/Agentes.md#t-n11-2-3), orquestación |
| La persona | Trae la funcionalidad, responde las preguntas y revisa cada artefacto antes de seguir | — | — |
| El agente | Uno solo, el que elegiste al preparar el repositorio | Tu editor o tu terminal | [T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1), agente |
| Prompts estructurados y skills | Cada paso del ciclo es un prompt empaquetado como comando o skill del agente | Con Claude Code, `.claude/skills/speckit-<comando>/SKILL.md` (`docs/integrations/claude.md`, línea 22); con otro agente, su carpeta | [T-N11.3.1](../04-Agentes/Agentes.md#t-n11-3-1), skill; [T-N11.3.4](../04-Agentes/Agentes.md#t-n11-3-4), prompt estructurado |
| Memoria | La constitución: los principios del proyecto, una por proyecto | `.specify/memory/constitution.md` | [T-N11.3.2](../04-Agentes/Agentes.md#t-n11-3-2), memoria |
| Artefactos en el repositorio | Una carpeta por funcionalidad, con la spec, el plan y las tareas; y el código | `specs/NNN-nombre/`; para E1, `specs/001-alta-tramo/` | — |

La memoria no es un adorno: los nueve comandos del ciclo nombran la constitución, y el que planifica la lee antes de diseñar: «Read FEATURE_SPEC and `/memory/constitution.md`» (`templates/commands/plan.md`, línea 64).

**Qué no es:** construir las piezas. Cómo se escribe una skill o un agente es de la guía 4; acá vienen hechos, y lo que se aprende es dónde está cada uno. Tampoco son pasos: las seis capas están presentes en cada paso del ciclo ([T-N8.0.4](#t-n8-0-4)).

```mermaid
flowchart TB
  subgraph E["La estructura: seis capas, todas a la vez"]
    direction TB
    O["Quién orquesta<br/>(con Spec Kit, la persona)"]
    PE["La persona"]
    AG["El agente de código"]
    SK["Prompts estructurados y skills<br/>.claude/skills/speckit-…"]
    ME["Memoria<br/>.specify/memory/constitution.md"]
    AR["Artefactos en el repo<br/>specs/NNN-nombre/ y el código"]
    O ~~~ PE ~~~ AG ~~~ SK ~~~ ME ~~~ AR
  end
```

**¿Qué comando deja un repositorio listo para que el agente reciba cada paso del ciclo como un comando?**

**Respuesta: `specify init`, el paso 0: copia a `.specify/` las plantillas, los guiones y una constitución con marcadores para completar, y le instala al agente un comando o skill por paso.**

Resuelve que el agente sepa hacer cada paso del ciclo sin que se lo expliques: después de `specify init`, `/speckit.specify` ya es una instrucción que tu agente conoce. Se corre una vez por repositorio, desde su raíz. En un proyecto que ya tiene código lleva `--here` (en la carpeta actual) y `--force` (aunque no esté vacía): «`--force` allows initialization in a non-empty directory and may replace files at conflicting managed paths, so use it only after creating a reviewable baseline» (puede reemplazar archivos en las rutas que administra; usalo sólo después de confirmar el estado del repositorio; `docs/how-to/existing-projects.md`, líneas 19 y 20). En la corrida de EJ-N8.5 dejó 21 archivos en `.specify/` y 9 skills, una por paso; la constitución quedó copiada de la plantilla, con marcadores para completar en el paso 1, y no se creó ninguna rama (parte 4).

**Qué no es:** instalar Spec Kit. La instalación pone el programa `specify` en tu computadora, una vez; `specify init` prepara cada repositorio. Y la orden corta de instalación, `uv tool install specify-cli`, no fija la versión: trae la última. La que la fija es la de `docs/installation.md`, línea 31, con la etiqueta de la versión (parte 4).

El artefacto que deja esta sección es la tabla de capas, y de ella sale la pregunta siguiente, sobre la capa de arriba: ¿quién decide el paso siguiente? ([T-N8.0.6](#t-n8-0-6)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El paso 0 prepara el repositorio con el esqueleto de la guía 1, donde se construye el alta del tramo | C1: sólo con C |
| E2 | No aplica en este capítulo: el bacheo usa el mismo repositorio, y el paso 0 no se repite para una funcionalidad nueva | — |
| E3 a E7 | No aplica: la guía 5 conduce E1 y E2, y el paso 0 se corre una vez por proyecto | — |

En C1, la línea tradicional (B) no tiene paso 0 ni capa de prompts: no aplica. La tabla de [T-N8.1.1](#t-n8-1-1) pone las dos lado a lado.

#### 4. Ejemplos concretos

**EJ-N8.5 (AC).** Demuestra el paso 0: Spec Kit, instalado con la versión fijada, prepara un repositorio que ya tiene código y deja en él las capas de prompts y de memoria. La parte del paso 1, la constitución del caso, se ve en [T-N8.2.1](#t-n8-2-1). Precondiciones: Python 3.11 o más, `uv`, git, Claude Code y un repositorio git con el esqueleto EJ-N1.11, con sus cambios confirmados. Resultado esperado: `specify version` informa la 1.4.9; `.specify/` y `.claude/skills/` aparecen en el repositorio; la rama no cambia. Dónde: `Ejemplos/05-SDD/EJ-N8.5-Constitucion/`, con su `README.md` y su `SALIDA.md` (§1). Entorno de la corrida, el mismo para todos los ejemplos de la guía: Python 3.13.18 (imagen `python:3.13.18-slim`), git 2.47.3, `uv` 0.13.13, Spec Kit 1.4.9 (commit `37ab63b`) y Claude Code 2.1.310 con el modelo `claude-opus-5-5`, sin interfaz interactiva; 9/12/2026.

Las órdenes, como las corrés vos, desde la raíz del repositorio:

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9
specify version
specify init --here --force --integration claude --script sh
find .specify -type f | sort
find .claude -type f | sort
git status --short
git branch
```

`--integration claude` elige Claude Code; con otro agente va su clave. `--script sh` elige los guiones de bash en lugar de los de PowerShell. En la corrida, Spec Kit estaba en un contenedor sin Claude Code, y por eso `specify init` llevó además `--ignore-agent-tools`, que saltea el control de que el agente esté instalado; si tenés el agente, no lo necesitás.

El tramo de la salida que usa esta sección (la salida completa, en `SALIDA.md`):

```text
│     CLI Version    1.4.9                                                     │
...
├── ● Install integration (Claude Code)
├── ● Install shared infrastructure (scripts (sh) + templates)
├── ● Constitution setup (copied from template)
├── ● Install bundled workflow (speckit installed)
└── ● Finalize (project ready)
...
### $ find .specify -type f | sort
.specify/.gitignore
.specify/init-options.json
.specify/integration.json
.specify/integrations/claude.manifest.json
.specify/integrations/speckit.manifest.json
.specify/memory/.constitution-template.json
.specify/memory/constitution.md
.specify/scripts/bash/check-prerequisites.sh
.specify/scripts/bash/common.sh
.specify/scripts/bash/create-new-feature.sh
.specify/scripts/bash/markdown_sections.py
.specify/scripts/bash/resolve-template.sh
.specify/scripts/bash/setup-plan.sh
.specify/scripts/bash/setup-tasks.sh
.specify/templates/checklist-template.md
.specify/templates/constitution-template.md
.specify/templates/plan-template.md
.specify/templates/spec-template.md
.specify/templates/tasks-template.md
.specify/workflows/speckit/workflow.yml
.specify/workflows/workflow-registry.json
### $ find .claude -type f | sort
.claude/skills/speckit-analyze/SKILL.md
.claude/skills/speckit-checklist/SKILL.md
.claude/skills/speckit-clarify/SKILL.md
.claude/skills/speckit-constitution/SKILL.md
.claude/skills/speckit-converge/SKILL.md
.claude/skills/speckit-implement/SKILL.md
.claude/skills/speckit-plan/SKILL.md
.claude/skills/speckit-specify/SKILL.md
.claude/skills/speckit-tasks/SKILL.md
### $ git status --short
?? .claude/
?? .specify/
### $ git branch
* main
```

Cómo se lee, capa por capa: las nueve skills son la capa de prompts, una por paso del ciclo, que el agente expone como comandos (`/speckit.specify`; la forma exacta en cada agente, en [T-N8.0.4](#t-n8-0-4)); `constitution.md` es la memoria, todavía con marcadores; `workflow.yml` es el flujo automático de [T-N8.0.6](#t-n8-0-6); `specs/` todavía no existe, porque ninguna funcionalidad pasó por el ciclo. Que no haya rama nueva tiene una explicación en la skill de especificar: «Branch creation is handled by the `before_specify` hook (git extension)» (la rama la crea la extensión `git`, que esta corrida no instaló; `.claude/skills/speckit-specify/SKILL.md`, línea 282). El paso 0 no llama al modelo: copia e instala archivos.

**EJ-N8.18 (AC).** Demuestra el mapa del capítulo en un solo documento, para tenerlo a mano frente a una funcionalidad: la tabla de capas, la de variantes, el ciclo con lo que hace la persona y lo que hace el agente, la tabla para ubicarse y un ejercicio con cinco artefactos de E1, con sus respuestas. No compila ni corre: su `SALIDA.md` es la comprobación de lo que cita. Precondiciones: ninguna para leerlo; para repetir la comprobación, git, `curl` y los clones de Spec Kit `v1.4.9` y BMAD `v7.2.1`. Resultado esperado: las 46 citas, rutas y órdenes que el documento da están, literales, en el archivo y la línea que nombra (46 de 46 el 9/12/2026). Dónde: `02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md` y, al lado, `Mapa-De-La-Estructura-SDD.SALIDA.md`, con el guion de la comprobación. Lo usan también [T-N8.0.6](#t-n8-0-6) y [T-N8.0.3](#t-n8-0-3).

#### 5. Preguntas guía

- Corriste `specify init --here --force` sobre tu repositorio: ¿cómo sabés qué agregó y si pisó algo tuyo?
  *Pista:* la cita de `existing-projects.md` en la parte 2 y las dos últimas órdenes de EJ-N8.5.
- ¿Dónde está la constitución de tu proyecto, y qué paso la lee antes de diseñar?
  *Pista:* la fila «Memoria» de la tabla y el párrafo que la sigue.
- Un compañero dice «instalé Spec Kit con `uv tool install specify-cli`». ¿Qué versión tiene, y cómo lo averiguás?
  *Pista:* el «qué no es» del segundo bloque de la parte 2 y la segunda orden de EJ-N8.5.
- Cambiás Claude Code por otro agente: ¿qué capa cambia, y cuál queda igual?
  *Pista:* las filas «El agente» y «Prompts estructurados y skills»; la clave de integración, en los términos de apoyo.
- ¿Cuándo no aplica? En un repositorio que ya tiene `.specify/`, el paso 0 no se vuelve a correr: para sumar otro agente, Spec Kit da otra orden, `specify integration install <clave>` (`docs/integrations/claude.md`, línea 17). Y sin agente de código no hay capa de prompts que instalar.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `uv tool install specify-cli`, sin versión | `uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9`, y `specify version` para confirmarla |
| `specify init --force` sobre cambios sin confirmar | Primero un commit; después `specify init` y la revisión de lo que agregó: «Review the resulting diff before continuing» (`docs/how-to/existing-projects.md`, línea 24) |
| «Spec Kit es mi agente» | Spec Kit instala comandos y plantillas; el agente es otro programa, el que elegiste con la clave |
| `.claude/` confirmado sin mirarlo | Revisado antes del commit: el propio `specify init` avisa «Some agents may store credentials, auth tokens, or other identifying and private artifacts in the agent folder within your project» |

**Antipatrones.** Volver a instalar sin versión «para actualizar»: si `specify` ya está instalado, esas órdenes «keep the installed version, even when a newer release exists» (conservan la versión instalada aunque haya una nueva; `docs/installation.md`, línea 55). Tomar las capas como una secuencia. Buscar la constitución en el archivo de memoria del agente: la de Spec Kit está en `.specify/memory/`.

**Puntos clave.**
- Seis capas, todas a la vez: quién orquesta, la persona, el agente, prompts y skills, memoria y artefactos.
- Con Spec Kit, la persona orquesta y el agente es uno solo.
- `specify init` es el paso 0: una vez por repositorio, deja `.specify/` y una skill por paso.
- La versión se fija al instalar, con la etiqueta, y se confirma con `specify version`.

#### 7. Anexo

La tabla de capas de la parte 2 es el artefacto de esta sección; EJ-N8.18 la trae resumida (§1). Comentada, columna por columna:

| Columna | Pregunta que la completa |
| --- | --- |
| Capa | ¿Qué pieza es? Una de las seis, siempre las mismas |
| En Spec Kit 1.4.9 | ¿Qué hace esa pieza con esta herramienta y esta versión? |
| Dónde vive | ¿En qué archivo o en qué persona la encuentro? |
| La construye a mano la guía 4 | ¿Dónde aprendo a hacerla yo, sin la herramienta? |

**Lista de verificación** después del paso 0.
- [ ] `specify version` informa la versión que fijaste.
- [ ] `.specify/` tiene `memory/constitution.md`, las plantillas y los guiones.
- [ ] El agente tiene un comando o skill por paso del ciclo.
- [ ] Revisaste lo que agregó `specify init` antes de confirmarlo, también la carpeta del agente.
- [ ] La constitución todavía tiene marcadores: la completa el paso 1 ([T-N8.2.1](#t-n8-2-1)).

**Fuentes.** Spec Kit `v1.4.9` (la de [T-N8.0.1](#t-n8-0-1)): `docs/installation.md` (líneas 9 a 11, 31 y 55), `docs/how-to/existing-projects.md` (líneas 16 a 24), `docs/integrations/claude.md` (líneas 17 y 22), `templates/commands/plan.md` (línea 64); la skill que instala, `.claude/skills/speckit-specify/SKILL.md` (línea 282), en la carpeta de EJ-N8.5. EJ-N8.5: `Ejemplos/05-SDD/EJ-N8.5-Constitucion/SALIDA.md`. EJ-N8.18: `02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md`.

<a id="t-n8-0-6"></a>
### T-N8.0.6 Quién orquesta: las variantes

Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: EJ-N8.18 (ver [T-N8.0.5](#t-n8-0-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer, en una herramienta de SDD, quién decide el paso siguiente, y a comparar cuatro variantes con esa sola pregunta.

**Qué se necesita.** La tabla de capas de [T-N8.0.5](#t-n8-0-5) y qué es orquestar ([T-N11.2.3](../04-Agentes/Agentes.md#t-n11-2-3)).

De las seis capas, la de arriba es la que más cambia de una herramienta a otra. Con Spec Kit, como lo usa esta guía, la persona corre cada paso y decide cuándo pasar al siguiente. El mismo Spec Kit trae un flujo automático que encadena los pasos y se detiene a pedir aprobación. Otras herramientas de SDD ponen esa decisión en el producto o en un agente que aconseja. La guía no enseña a elegir herramienta: enseña a reconocer, en cualquiera, quién orquesta, porque eso dice qué le toca a la persona.

#### 2. Definición

**¿Quién decide el paso siguiente: yo, la herramienta o un agente?**

**Respuesta: quien orquesta, la capa de arriba de la estructura; con Spec Kit, como lo usa esta guía, sos vos.**

Resuelve saber qué parte del trabajo es tuya. Si orquestás vos, nada avanza sin que corras el paso siguiente; si orquesta la herramienta, avanza sola hasta donde ella se detiene, y lo tuyo es lo que pasa en esas paradas. Las cuatro variantes, con una sola pregunta:

| Variante | Quién decide el paso siguiente | Cómo | Fuente |
| --- | --- | --- | --- |
| Spec Kit | La persona, paso a paso | Corre cada paso en el chat del agente, de a uno, y revisa el resultado antes de seguir | `README.md`, línea 107 |
| Spec Kit, con su flujo automático | El programa `specify` | `specify workflow run speckit`: «Full SDD delivery cycle with specification and plan review gates». Corre specify, plan, tasks e implement, y se detiene dos veces a pedir un veredicto, después de la spec y después del plan; converge no está entre sus pasos | `docs/workflows/overview.md`, líneas 27 a 29 y 77; `workflows/speckit/workflow.yml` |
| Kiro | El producto | «All specs follow a three-phase workflow»: requisitos, diseño y tareas. Las tareas las corre Kiro: «Run tasks individually or all at once». En cada fase la persona puede revisar los documentos con el botón «Review» | Kiro, «Specs» |
| BMAD Method 7.2.1 | La persona, con un agente guía | El agente `bmad` aconseja el paso siguiente («ask "What's next?"») y la persona llama a cada especialista: analista, PM, PO, UX, arquitecto y desarrollador | `docs/start/how-bmad-works.md`, línea 45; `docs/agents/` |

Las paradas del flujo automático son compuertas: en el archivo del flujo, la primera dice «Review the generated spec before planning» (revisá la spec antes de planificar), con dos opciones, aprobar o rechazar, y si se rechaza el flujo se corta (`workflow.yml`, líneas 50 a 55). «On an interactive terminal a gate asks for a verdict; otherwise it pauses» (en una terminal interactiva la compuerta pide el veredicto; si no, se pausa; `docs/workflows/overview.md`, líneas 28 y 29). Aun cuando orquesta la herramienta, la aprobación de la spec y la del plan siguen siendo de la persona.

Kiro también tiene un modo sin paradas, «Quick Spec»: «Generate requirements, design, and tasks in one pass without approval gates» (genera requisitos, diseño y tareas de una vez, sin compuertas de aprobación). BMAD no ordena sus actividades en una fila: «The activities are not a sequence» (`docs/start/how-bmad-works.md`, línea 39); BMAD se enseña en la guía 4, [T-N11.5.1](../04-Agentes/Agentes.md#t-n11-5-1).

Un SDD ágil, con su orquestador y sus reglas, es otra variante más: lo dibuja la lámina complementaria de esta guía, «Variante: SDD ágil», y la guía no lo enseña. Se llama así porque los agentes que intervienen trabajan con métodos ágiles (Scrum, backlog y sprints), aunque el flujo arma la especificación entera antes de codificar; no quiere decir que Spec Kit no sea ágil.

**Qué no es:** elegir herramienta. La tabla no dice cuál es mejor: dice quién decide en cada una. Tampoco es un equipo de agentes que decide solo: en los modos de la tabla hay un lugar donde la persona revisa, aunque no siempre aprueba (en Kiro puede revisar cada fase con el botón «Review»), y hay modos sin compuertas, como Quick Spec. Y no es la orquestación que construiste en la guía 4: allí la escribiste vos en código; acá la trae la herramienta, o la hacés vos a mano, paso a paso.

El artefacto que deja esta sección es la tabla de variantes. Con quién orquesta ya ubicado, la pregunta siguiente baja a cada paso: ¿qué decisión no puede delegar la persona? ([T-N8.0.4](#t-n8-0-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La cadena de ejemplos de E1 corre con Spec Kit y la persona orquesta: cada paso se corrió a mano y se revisó antes del siguiente | C1: sólo con C |
| E2 | No aplica en este capítulo: el bacheo se conduce igual, en [U-N8.3](#u-n8-3) y [U-N8.4](#u-n8-4) | — |
| E3 a E7 | No aplica: la guía 5 conduce E1 y E2 | — |

En C1, la línea tradicional (B) no tiene esta capa: no aplica. La tabla de [T-N8.1.1](#t-n8-1-1) pone las dos lado a lado.

#### 4. Ejemplos concretos

**EJ-N8.18 (ver [T-N8.0.5](#t-n8-0-5)).** Su §2 trae resumida la tabla de variantes, con las citas comprobadas contra Spec Kit `v1.4.9`, BMAD `v7.2.1` y la página de Kiro.

El flujo automático no se corre en esta guía: la cadena de E1 se orquesta a mano, porque así se ve lo que decide la persona en cada paso. El archivo del flujo sí está en EJ-N8.5: `specify init` lo copió al repositorio («Install bundled workflow (speckit installed)»), y se puede leer en `Ejemplos/05-SDD/EJ-N8.5-Constitucion/.specify/workflows/speckit/workflow.yml`. Sus pasos, en orden, son `speckit.specify`, la compuerta `review-spec`, `speckit.plan`, la compuerta `review-plan`, `speckit.tasks` y `speckit.implement`; la palabra «converge» no aparece en el archivo (búsqueda sin distinguir mayúsculas: 0, en la comprobación de EJ-N8.18).

#### 5. Preguntas guía

- Corrés `specify workflow run speckit` con la frase de E1: ¿en qué dos momentos se detiene, y qué tenés que decidir en cada uno?
  *Pista:* el párrafo de las compuertas en la parte 2 y los pasos del archivo, en la parte 4.
- Después de que el flujo automático termina, ¿qué paso del ciclo falta todavía?
  *Pista:* la fila del flujo automático en la tabla, y el ciclo completo en [T-N8.0.4](#t-n8-0-4).
- En BMAD, ¿quién llama al arquitecto, y quién le dice a la persona que es el momento?
  *Pista:* la fila de BMAD y la cita de «What's next?».
- ¿Cuándo no aplica? Cuando no hay herramienta de por medio: si construís con un agente a mano, como en la guía 4, la orquestación es tu código o sos vos, y la pregunta ya está respondida.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Kiro es mejor que Spec Kit porque hace todo solo» | «En Kiro orquesta el producto; en Spec Kit, como lo uso, orquesto yo» |
| «Con el flujo automático no reviso nada» | «El flujo se detiene en dos compuertas; ahí apruebo o rechazo la spec y el plan» |
| «BMAD tiene un agente que reparte el trabajo» | «En BMAD el agente `bmad` aconseja; los especialistas los llamo yo» |

**Antipatrones.** Comparar herramientas por cuántos pasos hacen solas. Aprobar una compuerta sin leer el artefacto. Dar por terminado el ciclo cuando termina el flujo automático, que no incluye converge.

**Puntos clave.**
- La pregunta que separa las variantes es una: ¿quién decide el paso siguiente?
- Con Spec Kit a mano, orquesta la persona; con su flujo automático, el programa, con dos compuertas que aprueba la persona.
- Kiro orquesta como producto; BMAD aconseja con un agente guía.
- Un SDD ágil, el de la lámina «Variante: SDD ágil», es otra variante; esta guía no lo enseña.

#### 7. Anexo

La tabla de variantes de la parte 2 es el artefacto de esta sección, y sirve para cualquier herramienta nueva. Comentada:

| Columna | Pregunta que la completa |
| --- | --- |
| Variante | ¿Qué herramienta, y en qué modo? El mismo producto puede tener dos modos (Spec Kit a mano o con su flujo; Kiro con o sin compuertas) |
| Quién decide el paso siguiente | ¿La persona, el programa, el producto o un agente? |
| Cómo | ¿Dónde se detiene para que la persona apruebe, y qué pasos corre solo? |
| Fuente | ¿Qué documento oficial, en qué versión, lo dice? |

**Lista de verificación** frente a una herramienta de SDD nueva.
- [ ] Sé quién decide el paso siguiente.
- [ ] Sé en qué puntos se detiene para que yo apruebe.
- [ ] Sé qué pasos del ciclo no corre.
- [ ] Lo saqué de su documentación, con la versión.

**Fuentes.** Spec Kit `v1.4.9` (la de [T-N8.0.1](#t-n8-0-1)): `docs/workflows/overview.md` (líneas 27 a 29 y 77) y `workflows/speckit/workflow.yml` (líneas 44 a 80). BMAD Method, etiqueta `v7.2.1` (commit `5b9138e`, 6/12/2026), https://github.com/bmad-code-org/BMAD-METHOD/tree/v7.2.1, consultado el 9/12/2026: `docs/start/how-bmad-works.md` (líneas 39 y 45) y `docs/agents/`. Kiro, «Specs», https://kiro.dev/docs/specs/ («Page updated: November 15, 2026»), consultada el 9/12/2026: «Three-Phase Workflow», «Task Execution» y «Quick Spec». EJ-N8.18: `02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md`, §2.

<a id="t-n8-0-4"></a>
### T-N8.0.4 Quién hace qué en cada paso

Paso: SK-1 a SK-9 · Marca PPS: sin fuente en el Plan (ruta C: esencial) · Escenarios: E1 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace el agente y qué decide la persona en cada paso del ciclo de Spec Kit, y por qué esa decisión no se delega.

**Qué se necesita.** Las capas de [T-N8.0.5](#t-n8-0-5) y quién orquesta ([T-N8.0.6](#t-n8-0-6)).

El ciclo de Spec Kit tiene diez pasos, del 0 al 9. Del 1 al 9 trabaja el mismo agente, con la skill del paso (el 0 no usa el modelo), y en todos hay algo que decide la persona. Lo que decide cambia de un paso a otro: los principios del proyecto, qué hace la funcionalidad, el stack, el orden de las tareas, si el ciclo sigue. Esta sección pone los pasos en una sola tabla, con las dos columnas, y muestra con la corrida de E1 qué pasa cuando la persona no decide: el agente decide por ella, y lo dice.

#### 2. Definición

**En este paso, ¿qué decisión no puede delegar la persona?**

**Respuesta: la que cierra el paso: aprobar o corregir el artefacto que dejó el agente antes de pasar al siguiente, porque sólo la persona sabe si dice lo que ella quiere.**

Resuelve dónde está el control del ciclo. Spec Kit lo pone en cada paso: los pasos se corren «one at a time, reviewing each result before continuing» (`README.md`, línea 107); y el flujo automático de [T-N8.0.6](#t-n8-0-6), que encadena los pasos solo, se detiene igual a pedir aprobación de la spec y del plan. Qué decide la persona en cada paso, y qué hace el agente (las columnas «La persona» y «El agente» son criterio de esta guía y de su lámina; los comandos y lo que dejan son de Spec Kit). En clarify, el agente «Asks up to five targeted questions» y se puede correr «as many times as needed» (`docs/reference/agentic-sdd.md`, línea 63):

| Paso | Comando | Lo que deja | La persona | El agente | Tema |
| --- | --- | --- | --- | --- | --- |
| 1 | constitution (constitución) | `.specify/memory/constitution.md` | Fija los principios y los revisa | La redacta desde la plantilla | [T-N8.2.1](#t-n8-2-1) |
| 2 | specify (especificar) | `specs/NNN-nombre/spec.md` | Describe la funcionalidad y revisa la spec | La redacta desde la plantilla | [T-N8.2.2](#t-n8-2-2) |
| 3 | clarify (aclarar), opcional | `spec.md` corregida | Responde y decide | Hace hasta cinco preguntas por vuelta; se puede volver a correr | [T-N8.2.3](#t-n8-2-3) |
| 4 | plan (planificar) | `plan.md` y lo que lo acompaña | Da el stack y revisa el plan | Investiga y diseña | [T-N8.3.1](#t-n8-3-1) |
| 5 | checklist (revisar los requisitos), opcional | `checklists/*.md` | Pide la lista y corrige la spec | Genera la lista | [T-N8.3.4](#t-n8-3-4) |
| 6 | tasks (tareas) | `tasks.md` | Revisa el orden | Las deriva del plan | [T-N8.3.2](#t-n8-3-2) |
| 7 | analyze (analizar), opcional | Un informe; no cambia archivos | Aprueba qué se corrige | Lee los tres artefactos y señala | [T-N8.3.4](#t-n8-3-4) |
| 8 | implement (implementar) | El código, y `tasks.md` marcado | Revisa el resultado | Escribe el código y corre lo que pide cada tarea | [T-N8.3.3](#t-n8-3-3) |
| 9 | converge (contrastar y completar) | «Converged», o tareas nuevas al final de `tasks.md` | Decide si sigue | Compara el código con la spec, el plan y las tareas, y agrega tareas | [T-N8.4.4](#t-n8-4-4) |

El paso 0, preparar el repositorio, es de [T-N8.0.5](#t-n8-0-5): ahí la persona elige el agente. Los pasos 0 y 1 se hacen una vez por proyecto; del 2 al 9, por funcionalidad ([T-N8.1.3](#t-n8-1-3)). Esta guía escribe los comandos con punto, `/speckit.plan`, la notación de la documentación de referencia de Spec Kit: «Dotted slash-command notation used in the references». En el chat se escribe la forma que expone cada agente, «Use the form exposed by your agent» (usá la forma que expone tu agente; `docs/integrations/cli.md`, líneas 21 a 31): en Claude Code y en GitHub Copilot, `/speckit-plan`, con guion; en Codex, `$speckit-plan`. El guion aparece en esta guía sólo en la carpeta de la skill (`.claude/skills/speckit-plan/`) y en las órdenes y salidas copiadas tal cual de los ejemplos. En cada paso actúa la misma pieza de la guía 4, la skill del comando ([T-N11.3.1](../04-Agentes/Agentes.md#t-n11-3-1)), y la memoria, la constitución ([T-N11.3.2](../04-Agentes/Agentes.md#t-n11-3-2)), está presente en todos. Implement y converge se repiten: «Repeat implement and converge until convergence reports `Converged`» (`README.md`, línea 121). Converge no corre pruebas: contrasta el código con lo escrito y agrega lo que falta como tareas; las pruebas son de la parte 2 de la guía ([U-N8.4](#u-n8-4)).

Cómo es un paso, de punta a punta, con el 2 como modelo:

```mermaid
sequenceDiagram
  actor P as Persona
  participant A as Agente (skill speckit-specify)
  participant R as Repositorio
  P->>A: /speckit-specify y la frase de la funcionalidad
  A->>R: escribe specs/NNN-nombre/spec.md
  A-->>P: informe, con lo que decidió por su cuenta
  P->>R: lee spec.md contra lo que quiere
  alt dice lo que quiere
    P->>A: sigue con /speckit-plan (o /speckit-clarify)
  else no lo dice
    P->>A: corrige, o aclara en el paso 3
  end
```

**Qué no es:** delegar la decisión. El agente también revisa su trabajo, y eso no reemplaza a la persona: en la corrida de E1, la spec salió con su lista de control aprobada entera, y con cuatro reglas que el agente decidió por su cuenta y que no coinciden con el caso (parte 4). Tampoco es la firma de la funcionalidad terminada, que es otra decisión y se trata en [T-N8.4.3](#t-n8-4-3). Ni es que la persona escriba los artefactos: los escribe el agente; la persona decide si quedan.

El artefacto que deja esta sección es la tabla del ciclo, con lo que deja cada paso, y es lo que usa la pregunta siguiente: frente a un repositorio, ¿qué artefacto todavía no existe, o no está aprobado? ([T-N8.0.3](#t-n8-0-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La tabla se recorre entera con el alta de un tramo: la persona describe E1, responde las preguntas, da el stack del caso y revisa cada artefacto | C4: la superficie del tramo es una de las decisiones que la persona controla en la spec (parte 4) |
| E2 | No aplica en este capítulo: el bacheo pasa por los mismos pasos, en [U-N8.3](#u-n8-3) y [U-N8.4](#u-n8-4) | — |
| E3 a E7 | No aplica: la guía 5 conduce E1 y E2 | — |

En C1, la línea tradicional (B) no tiene esta tabla: no aplica, porque no hay un agente que escriba cada artefacto. La tabla de [T-N8.1.1](#t-n8-1-1) pone las dos líneas lado a lado.

#### 4. Ejemplos concretos

Esta sección no tiene ejemplo propio: la tabla no se construye, se recorre, y cada paso tiene su ejemplo en el tema que lo enseña (columna «Tema»). Una versión resumida de la tabla está en EJ-N8.18, §3 (ver [T-N8.0.5](#t-n8-0-5)). Para ver qué pasa cuando la persona no decide, sirve la sesión de EJ-N8.6, el paso 2 sobre E1 (ver [T-N8.2.2](#t-n8-2-2)): con las versiones de EJ-N8.5 (Claude Code 2.1.310, modelo `claude-opus-5-5`, 9/12/2026). Una corrida con un agente no es determinista: otra corrida puede decidir otras cosas.

El agente cerró su informe así: «Escribí la especificación del alta de tramo. El checklist de calidad pasa completo en la primera revisión y no quedaron preguntas sin resolver». En el mismo informe, bajo «Decisiones que tomé por mi cuenta», listó, entre otras: el código del tramo «tiene hasta 20 caracteres»; la ruta «se escribe junto con el tramo (por ejemplo, `RN 3`)»; cinco superficies, «asfalto, hormigón, adoquín, ripio y tierra»; y que «dos tramos de la misma ruta no pueden superponerse» (`Ejemplos/05-SDD/EJ-N8.6-Spec-E1/SALIDA.md`, §1). Tres de esas cuatro contradicen la hoja de requisitos del caso, y la cuarta no está en ella: en el [caso de estudio, §4.3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo), el código tiene exactamente 10 caracteres; la ruta son sus seis primeros caracteres, no un texto aparte; y la superficie es un valor del catálogo del caso, que trae dos: `Pavimentada` y `NoPavimentada` ([§5.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-cat-superficie)). Que dos tramos no se superpongan no figura en el caso: esa regla la inventó el agente. Las decide la persona en el paso 3, y EJ-N8.7 las corrige ([T-N8.2.3](#t-n8-2-3)).

#### 5. Preguntas guía

- En el paso 4, el agente propone usar una base de datos que no es la del caso: ¿quién lo decide, y en qué artefacto queda la decisión?
  *Pista:* la fila del paso 4 en la tabla y la capa «Memoria» de [T-N8.0.5](#t-n8-0-5).
- El agente dice que su lista de control de la spec pasó completa. ¿Alcanza para seguir al plan?
  *Pista:* el «qué no es» de la parte 2 y el informe de la parte 4.
- Converge agregó dos tareas a `tasks.md`. ¿Qué decidís vos, y cuál es el paso siguiente?
  *Pista:* la fila del paso 9 y la cita de `README.md`, línea 121.
- ¿Cuándo no aplica? En los pasos opcionales que decidís no correr (3, 5 y 7) no hay decisión que tomar dentro del paso: la decisión fue no correrlo. Y si orquesta una herramienta, la decisión se mueve a sus compuertas ([T-N8.0.6](#t-n8-0-6)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El agente dijo que la lista de control pasó; sigo» | «Leí la spec contra la hoja de requisitos; corregí la superficie y la ruta antes del plan» |
| «Que el agente elija el stack» | «El stack lo doy yo en el paso 4, y respeta la constitución» |
| «Converge agregó tareas; corro implement sin mirarlas» | «Leí las tareas nuevas, decidí que van, y corrí implement» |
| La persona reescribe a mano cada artefacto | El agente escribe; la persona aprueba o pide la corrección |

**Antipatrones.** Pasar de paso porque el agente terminó, no porque el artefacto está bien. Leer sólo el resumen del agente y no el archivo. Usar la lista de control del agente como si fuera la revisión de la persona.

**Puntos clave.**
- En cada paso escribe el agente y decide la persona.
- La decisión de cada paso es aprobar o corregir lo que dejó el agente.
- Lo que el agente decide por su cuenta lo dice; la persona lo lee y lo corrige.
- Converge no corre pruebas; la persona decide si el ciclo sigue.

#### 7. Anexo

Plantilla comentada de la revisión de un paso, la que la persona se hace antes de pasar al siguiente:

```text
Paso: <número y comando>
Artefacto que dejó el agente: <ruta>
¿Dice lo que quiero?            <sí / no: qué corrijo>
¿Qué decidió el agente por su cuenta? <lista, del informe del agente>
¿Lo acepto?                     <sí / no: en qué paso lo corrijo>
Paso siguiente:                 <número y comando>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Artefacto que dejó el agente | ¿Qué archivo nuevo o cambiado hay? Se busca en el repositorio, no en el informe |
| ¿Dice lo que quiero? | ¿Coincide con la frase, con la constitución y con la hoja de requisitos del caso? |
| ¿Qué decidió el agente por su cuenta? | ¿Qué completó sin preguntar? Suele estar en su informe, bajo supuestos o decisiones |
| Paso siguiente | ¿Qué paso sigue, según la tabla de [T-N8.0.3](#t-n8-0-3)? |

**Lista de verificación** antes de pasar de paso.
- [ ] Leí el artefacto, no sólo el informe del agente.
- [ ] Revisé cada decisión que el agente tomó por su cuenta.
- [ ] Lo que no acepto tiene un paso donde se corrige.
- [ ] Sé cuál es el paso siguiente y si es opcional.

**Fuentes.** Spec Kit `v1.4.9` (la de [T-N8.0.1](#t-n8-0-1)): `README.md` (líneas 105 a 121), `docs/integrations/cli.md` (líneas 21 a 31) y `docs/reference/agentic-sdd.md` (línea 63). EJ-N8.6: `Ejemplos/05-SDD/EJ-N8.6-Spec-E1/SALIDA.md`. EJ-N8.18: `02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md`, §3.

<a id="t-n8-0-3"></a>
### T-N8.0.3 Ubicarse: qué paso aplico

Marca PPS: sin fuente en el Plan (ruta C: esencial) · Escenarios: E1 · Ejemplos: EJ-N8.18 (ver [T-N8.0.5](#t-n8-0-5); su ejercicio evalúa el capítulo)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir, frente a un cambio, si pasa por el ciclo, y si pasa, en qué paso estás, mirando sólo los artefactos que hay en el repositorio.

**Qué se necesita.** La tabla del ciclo de [T-N8.0.4](#t-n8-0-4), con lo que deja cada paso.

Llegás a un repositorio con Spec Kit, tuyo o de otro, y hay que seguir. No hace falta recordar qué comando se corrió la última vez: los artefactos lo dicen. Antes de eso hay una pregunta previa, porque no todo cambio necesita el ciclo entero: la guía de Spec Kit admite que un cambio chico quede fuera. Esta sección da las dos preguntas, en orden, y una tabla para responder la segunda. Con ella se resuelve el ejercicio que evalúa el capítulo.

#### 2. Definición

Dos términos de apoyo. Un **issue** es un pedido registrado en el repositorio de GitHub: un error, una mejora, una pregunta. Un **PR** (*pull request*) es una propuesta de cambio que otro revisa antes de integrarla a la rama principal ([U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)).

**Antes de elegir un paso: ¿este cambio necesita pasar por el ciclo entero, o alcanza con un issue y un PR?**

**Respuesta: depende del tamaño del cambio; el trabajo de construcción grande se especifica, y el cambio chico puede quedarse en un issue y un PR.**

Resuelve no gastar el ciclo donde no rinde. La guía de Spec Kit sobre cómo trabaja su propio proyecto lo dice así: «substantial implementation work can use SDD to specify and plan it […] A small change can stay in an issue and PR» (el trabajo de implementación sustancial puede usar SDD para especificarlo y planificarlo; un cambio chico puede quedarse en un issue y un PR; `docs/guides/agentic-sdlc.md`, líneas 282 a 284). Hay una medición publicada, con un rótulo que importa: es **autopublicada**, una consultora que mide su propio trabajo, sin revisión externa. Sobre 50 pedidos reales de proyectos en Python, una spec por pedido: «A spec paid for itself on feature and data-pipeline tickets and did not pay for itself on bug-fix, refactor, or test-writing tickets» (la spec rindió en funcionalidades nuevas y en flujos de datos, y no rindió en correcciones de errores, refactorizaciones ni en escribir pruebas; Uvik Software, 2/12/2026). La misma fuente declara su límite: «One team ran the benchmark» (lo corrió un solo equipo). Es un dato, no una regla.

**Qué no es:** una regla de tamaño. Ninguna de las dos fuentes da un número de líneas o de horas; la decisión la toma la persona, con el cambio delante. En un equipo, cómo se clasifica el pedido (defecto, cambio chico, idea o cambio de intención) es de la guía 8, [T-N14.4.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-4-1).

**¿Qué artefacto de esta funcionalidad todavía no existe, o no está aprobado?**

**Respuesta: el primero que falta en la cadena, buscado de arriba abajo, decide el paso: el paso que aplicás es el que lo produce.**

Resuelve ubicarse sin depender de la memoria de nadie: el estado del ciclo está en el repositorio. Se recorre esta tabla de arriba abajo, y la primera fila que coincide da el paso:

| Lo que hay | Lo que falta, o no está aprobado | Paso |
| --- | --- | --- |
| Nada: el repositorio sin `.specify/` | La preparación | 0, `specify init` |
| `.specify/`, con la constitución todavía con marcadores | La constitución completa | 1, constitution |
| La constitución | La spec de la funcionalidad | 2, specify |
| `spec.md` con decisiones abiertas | Las respuestas a esas decisiones | 3, clarify |
| `spec.md` aprobada | El plan | 4, plan |
| `plan.md` aprobado | Las tareas | 6, tasks (antes, el 5, si se quieren revisar los requisitos) |
| `tasks.md` aprobado | El código | 8, implement (antes, el 7, si se quiere ver que los tres artefactos digan lo mismo) |
| El código | El contraste con la spec | 9, converge |
| `tasks.md` con tareas nuevas de converge | El código de esas tareas | 8, implement, y otra vez el 9 |
| «Converged» | Las pruebas corridas y su matriz | La parte 2 de la guía ([U-N8.4](#u-n8-4)) |

Dos filas piden cuidado. «Aprobado» no es «existe»: lo aprueba la persona ([T-N8.0.4](#t-n8-0-4)), y un archivo que el agente dejó y nadie leyó cuenta como no aprobado. Y «decisiones abiertas» no son sólo las marcas `[NEEDS CLARIFICATION]` que la plantilla de la spec admite: en la corrida de E1, la spec salió sin ninguna marca y con cuatro decisiones que el agente tomó solo ([T-N8.0.4](#t-n8-0-4), parte 4). Si cambia un requisito, la búsqueda vuelve a empezar desde la spec: primero la spec, después lo que sigue ([T-N8.4.2](#t-n8-4-2)).

```mermaid
flowchart TD
  A{"¿El cambio es chico?"} -->|sí| I["Issue y PR, sin el ciclo"]
  A -->|no| B{"¿Hay .specify/?"}
  B -->|no| P0["Paso 0 · specify init"]
  B -->|sí| C{"¿Constitución completa?"}
  C -->|no| P1["Paso 1 · constitution"]
  C -->|sí| D{"¿Spec aprobada?"}
  D -->|no existe o no aprobada| P2["Paso 2 · specify"]
  D -->|con decisiones abiertas| P3["Paso 3 · clarify"]
  D -->|sí| E{"¿Plan aprobado?"}
  E -->|no| P4["Paso 4 · plan"]
  E -->|sí| F{"¿Tareas aprobadas?"}
  F -->|no| P6["Paso 6 · tasks (antes, el 5)"]
  F -->|sí| H{"¿Cada tarea tiene su código?"}
  H -->|no| P8["Paso 8 · implement (antes, el 7)"]
  H -->|sí| G{"¿Converge corrió sobre ese código?"}
  G -->|no| P9["Paso 9 · converge"]
  G -->|sí| N{"¿Dejó tareas nuevas?"}
  N -->|sí| P8b["Paso 8 · implement, y otra vez el 9"]
  N -->|"no: dijo «Converged»"| U4["Parte 2: las pruebas (U-N8.4)"]
```

**Qué no es:** la pregunta identificadora de cada paso. Esa pregunta, por ejemplo «¿qué debe hacer la funcionalidad, y por qué, sin decir con qué?» del paso 2, sirve dentro del paso y la enseña su tema; ésta sirve para elegir el paso. Tampoco es seguir el orden de los comandos de memoria: si un artefacto falta o no está aprobado, el paso es el que lo produce, aunque «ya se haya corrido».

El artefacto que deja esta sección es la tabla para ubicarse, y con ella el mapa queda completo. La pregunta siguiente es la del método: ¿qué artefacto, escrito antes del código, fija qué debe hacer el sistema y por qué? ([U-N8.1](#u-n8-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Ubicar el alta del tramo en el ciclo, mirando `specs/001-alta-tramo/`; es el ejercicio que evalúa el capítulo | C1: sólo con C |
| E2 | No aplica en este capítulo: cuando el bacheo cambia el comportamiento, la búsqueda vuelve a empezar desde la spec, en [U-N8.4](#u-n8-4) | — |
| E3 a E7 | No aplica: la guía 5 conduce E1 y E2 | — |

En C1, la línea tradicional (B) se ubica con otra pregunta, la del mapa de la guía 3: no aplica. La tabla de [T-N8.1.1](#t-n8-1-1) pone las dos líneas lado a lado.

#### 4. Ejemplos concretos

**EJ-N8.18 (ver [T-N8.0.5](#t-n8-0-5)).** Su §4 trae resumida la tabla de esta sección, y su §5, el ejercicio con que se evalúa el capítulo: cinco artefactos de E1 en un repositorio con Spec Kit y Claude Code (una skill, la constitución completa con `specs/` vacía, una spec con dos marcas `[NEEDS CLARIFICATION]`, un plan aprobado sin tareas, y unas tareas marcadas con una sección nueva al final). De cada uno se pregunta en qué capa está, qué paso lo dejó, qué paso sigue y qué decide la persona. Cada pregunta trae su pista, y las respuestas están en su §7. La carpeta del ejercicio es la de la cadena, `specs/001-alta-tramo/`, y el estado de cada artefacto es ILUSTRATIVO.

Un caso real para practicar, de la cadena de E1: después del paso 3, la spec de EJ-N8.7 quedó con decisiones sin resolver, según el informe del agente: el código de respuesta de un código mal formado (400 o 422), qué hacer con un pedido que tiene problemas de las dos clases, y si la consulta por ruta entra en esta funcionalidad (`Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/SALIDA.md`, §2). Es la primera pregunta guía.

#### 5. Preguntas guía

- Con la spec de EJ-N8.7 y sus tres decisiones abiertas, ¿qué paso aplicás: el 3 otra vez o el 4?
  *Pista:* la fila de `spec.md` con decisiones abiertas en la tabla, y el párrafo sobre «aprobado».
- Hay que corregir la palabra «Progresiva» en una etiqueta de la pantalla. ¿Pasa por el ciclo?
  *Pista:* la primera pregunta de la parte 2 y su cita de `agentic-sdlc.md`.
- Encontrás `plan.md` y `tasks.md`, pero nadie revisó el plan. ¿En qué paso estás?
  *Pista:* el primer párrafo después de la tabla.
- Converge dijo «Converged». ¿Terminó la funcionalidad?
  *Pista:* la última fila de la tabla y el diagrama.
- ¿Cuándo no aplica? Cuando el cambio no pasa por el ciclo (la primera pregunta respondió «issue y PR»), y en un repositorio sin Spec Kit, que se ubica con la pregunta de su propio método.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Ya corrí specify, así que estoy en el plan» | «La spec existe pero no la aprobé: estoy en el paso 2, o en el 3 si quedaron decisiones abiertas» |
| «La spec no tiene `[NEEDS CLARIFICATION]`: está aprobada» | «La leí, revisé lo que el agente decidió solo, y la aprobé» |
| «Todo cambio pasa por specify» | «Este cambio es chico: va en un issue y un PR» |
| «Converge dijo Converged: terminé» | «Converge dijo Converged: siguen las pruebas y la matriz (parte 2)» |

**Antipatrones.** Ubicarse por el historial de comandos y no por los artefactos. Tomar «existe» por «aprobado». Correr el ciclo entero para un cambio de una línea, o saltarlo para una funcionalidad nueva.

**Puntos clave.**
- Primero, si el cambio pasa por el ciclo; un cambio chico puede quedarse en un issue y un PR.
- Después, el primer artefacto que falta o no está aprobado decide el paso.
- «Aprobado» lo dice la persona, no el agente ni la falta de marcas.
- «Converged» no termina la funcionalidad: siguen las pruebas.

#### 7. Anexo

La tabla de la parte 2 es el artefacto de esta sección; EJ-N8.18 la trae resumida en su §4. Comentada:

| Columna | Pregunta que la completa |
| --- | --- |
| Lo que hay | ¿Qué artefactos de esta funcionalidad están en el repositorio? Se mira `specs/NNN-nombre/` y `.specify/` |
| Lo que falta, o no está aprobado | ¿Cuál es el primero, de arriba abajo, que no está o que nadie aprobó? |
| Paso | ¿Qué paso produce ese artefacto? Si hay uno opcional antes, ¿lo quiero correr? |

**Lista de verificación** para ubicarse.
- [ ] Decidí si el cambio pasa por el ciclo.
- [ ] Miré los artefactos en el repositorio, no el historial de comandos.
- [ ] Para cada artefacto, sé si alguien lo aprobó.
- [ ] El paso elegido es el que produce el primer artefacto que falta.

**Fuentes.** Spec Kit `v1.4.9` (la de [T-N8.0.1](#t-n8-0-1)): `docs/guides/agentic-sdlc.md` (líneas 282 a 284). Uvik Software, «Spec-Driven Development Benchmark 2026: Spec Kit vs Kiro vs BMAD vs OpenSpec vs No Spec on 50 Production Python Tickets» («Last updated: December 2, 2026»), https://uvik.net/blog/spec-driven-development-benchmark/, consultada el 9/12/2026: el resumen y «Limitations»; autopublicada. EJ-N8.7: `Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/SALIDA.md`. EJ-N8.18: `02-Mapa-Conceptual/Mapa-De-La-Estructura-SDD.md`, §4, §5 y §7.

<a id="u-n8-1"></a>
## U-N8.1 Qué es SDD y por qué existe

Marca PPS: sin fuente en el Plan

**Qué es.** En [U-N8.0](#u-n8-0) viste las piezas que hay entre lo que pedís y el código. Este capítulo dice qué es el método que las ordena, el desarrollo guiado por especificaciones (SDD, *Spec-Driven Development*), por qué apareció y en qué se diferencia de tres cosas con las que se confunde: pedirle código a un agente en una frase suelta, la cascada y la documentación que se escribe mirando el código. Después nombra los pasos del ciclo de Spec Kit y cierra con una decisión que el ciclo deja abierta: cuánto tiene que vivir una spec cuando la funcionalidad ya está hecha.

**Para quién.** El practicante de cualquiera de los tres perfiles (A, B y C, los del [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)) que va a construir una funcionalidad del caso con un agente de código. El escenario es E1 del marco, el alta de un tramo ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), y el contexto, C1: la misma arquitectura construida con el método tradicional (línea B, la guía 3) o con SDD (línea C, esta guía) ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos) y [§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Cómo trabaja un equipo con SDD está en la guía 8, [«SDD en equipo»](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1).

**Qué deja.** Al terminar, explicás con tus palabras en qué difiere SDD del pedido suelto, de la cascada y de la documentación generada desde el código; nombrás en orden los pasos del ciclo y decís cuáles son opcionales; y elegís, para una funcionalidad del caso, qué queda de su spec después de entregarla, con su motivo. Se comprueba con la prueba de identificación: ante la pregunta de [T-N8.1.1](#t-n8-1-1), nombrás «especificación» y su vecino, el «prompt suelto». Este capítulo todavía no ejercita puntos de la definición de terminado.

**Qué hay que saber antes.**
- [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) (guía 1, «Regla de dependencia y Clean»): la arquitectura que el método construye. SDD no la cambia: cambia el camino hasta el código.
- [U-N8.0](#u-n8-0) (esta guía): el mapa de la estructura, que se lee antes.
- Recomendadas, no obligatorias: [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), [U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4) y [U-N7.5](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) (guía 3: historias con criterios, tareas por capa, backlog y terminado). Sin ellas se entiende el capítulo; con ellas, la tabla de [T-N8.1.1](#t-n8-1-1) se lee mejor.

**Temas.** Van en orden de lectura, no por número: primero qué es, después el ciclo y al final cuánto dura la spec. [T-N8.1.1 SDD y sus vecinos](#t-n8-1-1) · [T-N8.1.3 El ciclo de Spec Kit](#t-n8-1-3) · [T-N8.1.2 Los tres niveles](#t-n8-1-2)

<a id="t-n8-1-1"></a>
### T-N8.1.1 SDD y sus vecinos

Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: EJ-N8.12 (AC), EJ-N8.4 (E, contraejemplo), EJ-N8.10 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es una spec y qué es SDD; qué es Spec Kit y qué no es; y por qué SDD no es un pedido suelto, ni la cascada, ni documentación escrita después del código, ni el fin de la revisión. Y cómo se lee, lado a lado, la línea tradicional frente a SDD.

**Qué se necesita.** Saber qué es una historia de usuario con criterios «dado, cuando, entonces» ayuda (guía 3), pero no es obligatorio.

Durante décadas el código fue lo único que mandaba: los documentos de requisitos se escribían para empezar y quedaban atrás en cuanto el código avanzaba. Con un agente de código el problema se agranda, porque una frase alcanza para que el agente escriba cientos de líneas, y nadie dejó escrito qué tenían que hacer. SDD da vuelta el orden: primero se escribe qué debe hacer la funcionalidad y por qué, y el código se construye y se contrasta contra eso. Esta guía sigue el SDD tal como lo plantea Spec Kit, la herramienta de GitHub. Esta sección es la dueña del contraste con la línea tradicional: la tabla que pone las dos lado a lado está en la parte 4.

#### 2. Definición

Los términos de apoyo (artefacto, agente de código y funcionalidad) se definen en [T-N8.0.1](#t-n8-0-1).

**¿Qué artefacto, escrito antes del código, fija qué debe hacer el sistema y por qué?**

**Respuesta: la especificación (spec); el método que la pone en el centro es el desarrollo guiado por especificaciones, SDD.**

Resuelve que el comportamiento quede escrito antes de construirlo, y que haya contra qué contrastar lo que se construyó. La documentación de Spec Kit lo plantea como una inversión: «For decades, code has been king — specifications were just scaffolding we built and discarded once the "real work" of coding began» (durante décadas el código fue el rey y las especificaciones, un andamio que se tiraba al empezar el «trabajo de verdad»; traducción de esta guía), y en SDD «The specification becomes the primary artifact»: la spec pasa a ser el artefacto primario. Pide que la spec diga el qué antes del cómo: «specifications define the "*what*" before the "*how*"». El curso de SDD de Panaversity lo resume así: «In SDD, the spec is the source of truth, and code is a build output» (la spec es la fuente de verdad, y el código, un producto de la construcción). En Spec Kit, la spec de una funcionalidad es el archivo `spec.md`, con historias, escenarios de aceptación, requisitos `FR-###` y criterios de éxito `SC-###`; cómo se escribe es tema de [T-N8.2.2](#t-n8-2-2). El término todavía no tiene una definición única: Birgitta Böckeler, de Thoughtworks, escribió que «the term "spec-driven development" isn't very well defined yet» (15/10/2025). Por eso esta guía toma el de una herramienta concreta, Spec Kit. **Qué no es:**
- **Un pedido suelto.** Pedirle código al agente en una frase y aceptar lo que devuelve, sin nada escrito antes, es lo que el curso llama *vibe coding*. Spec Kit pone a SDD en el lugar opuesto: «Multi-step refinement rather than one-shot code generation from prompts», refinar en varios pasos y no generar el código de una sola vez desde un prompt.
- **La cascada.** La crítica existe y se publicó: «SDD reminds me of the Waterfall model, which required massive documentation before coding» (F. Zaninotto, Marmelab, 12/11/2025). Uno de los dos creadores de Spec Kit había respondido antes, en un artículo sobre la herramienta: «It's also not about waterfall planning or trying to predict the future through extensive planning exercises» (D. Delimarsky, 15/9/2025). La diferencia que sostiene Spec Kit es el tamaño: la spec es de una funcionalidad, no del sistema entero, y el ciclo se repite por funcionalidad («repeat the remaining steps for each feature»). El curso de Panaversity lo dice desde el otro lado: escribir la spec una vez y delegar para siempre «is Waterfall, not SDD». Que SDD se vuelva cascada cuando la spec crece hasta cubrir todo el sistema es inferencia de esta guía.
- **Documentación escrita mirando el código.** Documentar una aplicación que ya existe, con anclas al código, sirve a otro fin: ahí el código manda y el documento lo describe. EJ-N8.4, en la parte 4, es ese caso.
- **El fin de la revisión.** La persona revisa el resultado de cada paso antes de seguir: los comandos se corren «one at a time, reviewing each result before continuing». La revisión por criterios es tema de [T-N8.4.3](#t-n8-4-3).
- **La historia de usuario de la línea B.** También se escribe antes del código y fija qué y por qué, pero es la pieza de otro método, con su backlog y su equipo; la tabla de la parte 4 pone las dos lado a lado, en la fila «Qué fija el comportamiento».
- **Las pruebas.** La spec dice qué se espera; las pruebas comprueban que el código lo cumple. En Spec Kit no salen solas: el comando de tareas genera tareas de prueba sólo si la spec las pide o si se pide TDD, el desarrollo guiado por pruebas ([T-N8.2.2](#t-n8-2-2); [T-N8.4.1](#t-n8-4-1)).

**¿Quién publica la herramienta cuyo ciclo sigue esta guía, y qué autoridad tiene sobre el método?**

**Respuesta: Spec Kit, la herramienta abierta (MIT) que GitHub publicó el 2/9/2025 y mantiene con su personal y la comunidad; no es una norma de un organismo ni un consenso de la industria.**

Resuelve qué se puede afirmar como «lo que dice el método» y qué no. Las tres partes de la frase tienen su fuente. GitHub lo anunció en su blog el 2/9/2025: «Spec Kit, our new open sourced toolkit for spec-driven development». Su licencia, en el archivo `LICENSE` del repositorio, es «MIT License», «Copyright GitHub, Inc.». Y quién lo mantiene lo dice su `SUPPORT.md`: «maintained by GitHub staff and the community». Esta guía fija la versión 1.4.9 (etiqueta `v1.4.9`, del 8/12/2026), porque sale una nueva cada pocos días. **Qué no es:** una norma. En las fuentes buscadas no aparece nadie que la llame así: el 9/12/2026 se buscó en la documentación de GitHub («spec kit», «spec-driven», «speckit» y «specification driven development»: ninguno de los resultados mirados trata de Spec Kit; de la última consulta, que dio 1.482, se miraron los 8 primeros), en la web («"Spec Kit" "de facto standard"»: ninguno usa la frase) y en Hacker News («"spec kit" "de facto standard"» y «"spec kit" "industry standard"»: 0). Es una búsqueda acotada: no dice que nadie lo afirme, sino que en esas tres no apareció. Tampoco es la única herramienta de SDD: Kiro, de AWS, y BMAD organizan el trabajo de otra manera ([T-N8.0.6](#t-n8-0-6)).

El artefacto que deja esta sección es la tabla de contraste de la parte 4: qué fija cada línea, eje por eje. La pregunta siguiente es en qué orden se producen los artefactos de la columna C ([T-N8.1.3](#t-n8-1-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de un tramo es la funcionalidad que la guía lleva de una frase al código. Acá sólo se ve qué la fija: en B, la historia HC-2 con sus criterios ([Caso de estudio, §3](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)); en C, su `spec.md` | C1: es el contexto de este tema (abajo) |
| E2 | No aplica en este tema: el cambio que entra por la spec es de [T-N8.4.2](#t-n8-4-2) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2. E7, del problema a las tareas del equipo, es de la línea B: aparece sólo como columna de la tabla B ↔ C | — |

En C1 hay diferencia, y esta sección es su dueña. La línea B parte de un problema y baja, con Scrum, hasta la historia y sus tareas; la línea C parte de una funcionalidad en una frase y la lleva a una spec. Las dos apuntan a la misma funcionalidad sobre la misma arquitectura; si llegan al mismo resultado es lo que compara EJ-N8.10. La tabla de la parte 4 las pone lado a lado, eje por eje.

#### 4. Ejemplos concretos

**EJ-N8.12 (AC).** Demuestra el contraste entre la línea tradicional (B) y SDD con Spec Kit (C), eje por eje, con el ancla de cada fila. Precondiciones: `git`. Resultado esperado: las anclas de la tabla están donde la tabla dice («Resultado: 0 sin encontrar»). Dónde: `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md`, su `Tradicional-Frente-A-SDD.SALIDA.md` y el guion `ej-n8-12.sh`, en el repositorio de las guías; comprobado el 9/12/2026 contra Spec Kit `v1.4.9` (commit `37ab63b`).

La tabla se lee **lado a lado**: ninguna fila dice que una línea se convierte en la otra ni que una «baja» a la otra. Las equivalencias entre filas son analogías, criterio de esta guía.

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

De dónde sale cada fila de B: [T-N7.2.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-2), [T-N7.2.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-3) y [T-N7.3.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-1) (punto de partida); [T-N7.3.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3) y [T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4) (historia y criterios); [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3) (terminado); [T-N7.5.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2) (refinamiento); [T-N7.4.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-1) y [T-N7.4.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-4-2) (análisis y tareas); [T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1) (backlog). Las de C son archivos de Spec Kit `v1.4.9`, con su línea, en la §2 del documento. Tres filas piden cuidado:
- **«Reglas de siempre»** es una inferencia: la constitución es un conjunto de principios que se escribe una vez por proyecto, y que cumpla el papel de la definición de terminado lo dice esta guía, no Spec Kit. Se escribe en [T-N8.2.1](#t-n8-2-1).
- **«Dudas»** es una analogía: el refinamiento es una actividad continua del equipo, y clarify, un paso del ciclo de una persona con su agente.
- **«Lo que C no trae»** es una ausencia, y lleva su búsqueda. Se buscaron las palabras «backlog», «sprint» y «scrum» (palabra entera, sin distinguir mayúsculas) en todo el repositorio de Spec Kit `v1.4.9`: ninguna en `README.md` ni en `templates/`, y una sola en `docs/`, en la página de un proyecto de la comunidad. No se buscaron sinónimos («iteration», «work item»): la fila dice sólo lo que la búsqueda encontró.

Clarify, converge, `plan.md` y `tasks.md` aparecen en la tabla antes de explicarse: los explica [T-N8.1.3](#t-n8-1-3).

Para comprobar la tabla vos mismo, desde la raíz del repositorio de las guías, con el guion `03-Metodos-Y-Marcos/ej-n8-12.sh`:

```bash
git clone --depth 1 --branch v1.4.9 https://github.com/github/spec-kit.git ../spec-kit
bash 03-Metodos-Y-Marcos/ej-n8-12.sh ../spec-kit
```

El final de la salida registrada:

```text
## C · la ausencia: «backlog», «sprint», «scrum» (palabra entera, sin mayúsculas)
README.md: 0 líneas
templates: 0 líneas
docs: 1 líneas
...
## converge y las pruebas: líneas con «test» en converge.md
0
## Resultado: 0 sin encontrar
```

La salida completa, con las 23 anclas una por una, está en `Tradicional-Frente-A-SDD.SALIDA.md`.

**La otra tabla: el ciclo de vida clásico frente al SDD.** El ciclo de vida del desarrollo de software (SDLC, *Software Development Life Cycle*) es la serie de fases con que se enseña tradicionalmente un proyecto: planificar, analizar, diseñar, construir, probar y mantener. Las dos primeras columnas son los rótulos de un esquema que acompaña el curso «El fin del Vibe Coding: Crea software robusto con este método», del canal MoureDev by Brais Moure (27/8/2026); en qué minuto del video aparece queda SIN VERIFICAR. Las dos últimas son de esta guía, sobre Spec Kit 1.4.9. Se lee igual que la anterior, lado a lado, y **donde el esquema y Spec Kit no coinciden, manda Spec Kit**. La versión dibujada está en la zona «SDLC ↔ SDD» de la lámina de la guía.

| SDLC clásico (esquema) | SDD moderno (esquema) | En Spec Kit 1.4.9 | Diferencia con Spec Kit |
| --- | --- | --- | --- |
| Planificación + Estándares | Constitución del Proyecto | SK-1 · `constitution.md` | Coincide en los estándares: la constitución son principios para todas las funcionalidades. No planifica plazos ni alcance (inferencia de esta guía) |
| Análisis de Requisitos | Especificación - Spec | SK-2 · `spec.md`; SK-3 clarify, opcional | Coincide. En Spec Kit la spec es de una funcionalidad, no del sistema entero |
| Diseño | Plan Técnico | SK-4 · `plan.md` | Coincide |
| Desglose de Trabajo | Tareas | SK-6 · `tasks.md`; SK-5 checklist y SK-7 analyze, opcionales | Coincide. Los dos opcionales revisan lo escrito; no desglosan |
| Implementación | Implementación - IA + Revisión | SK-8 · el código | En Spec Kit la revisión no es un paso: la persona revisa el resultado de cada comando antes de seguir. La revisión por criterios y la firma son criterio de esta guía ([T-N8.4.3](#t-n8-4-3)) |
| Testing / QA | Validación contra Spec | SK-9 converge; las pruebas, en [T-N8.4.1](#t-n8-4-1) | **Choca, y manda Spec Kit.** Entre sus comandos no hay un paso propio de pruebas. Converge contrasta el código con la spec, el plan y las tareas, y agrega a `tasks.md` lo que falta; las pruebas hay que pedirlas (en la spec, o pidiendo TDD) y correrlas |
| Mantenimiento | Cambios iniciados | El cambio entra por la spec ([T-N8.4.2](#t-n8-4-2)) | Coincide en el sentido: si cambia un requisito, primero cambia la spec |

Otra diferencia que la tabla no muestra: el esquema son siete fases en fila, una contra una; el ciclo de Spec Kit tiene diez pasos, del SK-0 al SK-9, y se repite por funcionalidad. Lo cuenta [T-N8.1.3](#t-n8-1-3).

**EJ-N8.4 (E, contraejemplo).** Demuestra el vecino «documentación escrita mirando el código». Es una demo pública de Lab-Documentos que documenta una aplicación que ya existe (MovilidadUrbana, de otro repositorio) sin copiar su código: fija el commit del código en un archivo, `source.lock`, y cada regla de negocio tiene su ficha con anclas de la forma `ruta#Símbolo@SHA`, que una compuerta comprueba contra ese commit. Su `README.md` rotula esas fichas «ficha propia, sin SDD». Precondiciones: `git`. Resultado esperado: diez archivos, ninguno de ellos una spec. Dónde: repositorio [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), carpeta `Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/`, en `4510b22` (el último commit que toca la carpeta, 4/11/2026). La orden y su salida, del 9/12/2026, están en `Ejemplos/05-SDD/EJ-N8.4-Documentacion-Desde-El-Codigo/SALIDA.md`.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos ls-tree -r --name-only 4510b22 -- Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo
```

```text
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/README.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/contracts/openapi.json
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/_requisitos.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/ayuda/alta-de-localidad.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/fichas/RN-LOC-01.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/fichas/RN-LOC-02.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/tecnica/arquitectura.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/docs/tecnica/compilar-y-primer-pedido.md
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/source.lock
Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/verificar.sh
```

Lo que enseña está en su §7, «El caso real: RN-LOC-01 y el 60/80». Al escribir la ayuda apareció que la pantalla promete «Entre 3 y 60 caracteres» y el campo deja escribir 80. La primera ficha copió la promesa de la pantalla y la compuerta dio rojo; la segunda «dice lo que el código hace y deja la decisión a una persona». Ahí está la diferencia con SDD: en la documentación escrita desde el código, el código es la referencia y el documento lo sigue. En SDD la referencia es la spec, escrita antes, y una divergencia como la del 60/80 se resuelve decidiendo qué se quiere y cambiando primero la spec ([T-N8.4.2](#t-n8-4-2)).

**EJ-N8.10 (AC).** La misma funcionalidad, el alta de un tramo, hecha con B y con C, y con C a mano (con las piezas de la guía 4) frente a C con Spec Kit. Es ILUSTRATIVO: muestra el recorrido, no mide cuál conviene, y usa los datos inventados del caso. Dónde: [`Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md`](../../Integracion/ID-2-Misma-Porcion-B-Y-C/Comparacion.md).

#### 5. Preguntas guía

- Un compañero le pide al agente «hacé el alta de tramos con validaciones» y acepta el código que sale. ¿Qué artefacto falta para que dos corridas del agente no den comportamientos distintos, y qué tendría que decir?
  *Pista:* el primer bloque de la parte 2 y la fila «Qué fija el comportamiento» de la tabla B ↔ C.
- Otro compañero dice que SDD «es la cascada con IA». ¿Qué le contestás, con qué fuente, y en qué caso tendría razón?
  *Pista:* el segundo «qué no es» del primer bloque de la parte 2: la crítica, la respuesta y la inferencia rotulada.
- Te piden escribir en el informe que Spec Kit es «la norma» del SDD. ¿Qué podés afirmar de Spec Kit con fuente, y qué no?
  *Pista:* el segundo bloque de la parte 2, con sus tres citas y su búsqueda.
- En EJ-N8.4, ¿por qué la segunda ficha no decide entre 60 y 80? ¿Qué haría SDD con esa misma divergencia?
  *Pista:* el último párrafo de EJ-N8.4 en la parte 4.
- En la tabla SDLC ↔ SDD, ¿qué fila choca con Spec Kit, y qué hace converge en lugar de lo que dice el esquema?
  *Pista:* la fila «Testing / QA» de la segunda tabla de la parte 4.
- ¿Cuándo no aplica? En un cambio chico: corregir un texto o un valor por defecto no necesita spec, plan ni tareas. Cuándo un cambio lleva spec y cuándo alcanza con un issue lo trata [T-N8.0.3](#t-n8-0-3).
  *Pista:* la primera viñeta de la §3 de `Tradicional-Frente-A-SDD.md`.

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «SDD es usar IA para programar» | SDD es escribir antes qué debe hacer la funcionalidad, y construir y contrastar contra eso |
| «Spec Kit es la norma del SDD» | Spec Kit es la herramienta abierta (MIT) que GitHub publicó el 2/9/2025 y mantiene con su personal y la comunidad |
| «La constitución es la definición de terminado de SDD» | La constitución cumple un papel parecido: analogía de esta guía, no de Spec Kit |
| «Converge valida contra la spec» | Converge contrasta el código con la spec, el plan y las tareas y agrega lo que falta; las pruebas se piden y se corren aparte |
| Una spec de todo el sistema antes de escribir una línea | Una spec por funcionalidad, y el ciclo se repite |
| Documentar el código y llamarlo spec | La spec se escribe antes; lo que describe código ya hecho es documentación |

**Antipatrones.** Pedirle código al agente sin nada escrito y llamarlo SDD; leer la tabla B ↔ C como un pasaje de una línea a la otra; presentar una analogía de la tabla como regla de la herramienta; afirmar que «nadie» dice algo sin decir dónde se buscó.

**Puntos clave.**
- La spec es el artefacto primario: dice qué y por qué, antes del código.
- SDD no es un pedido suelto, ni la cascada, ni documentación del código, ni el fin de la revisión.
- Spec Kit es una herramienta de GitHub, no una norma.
- B y C se leen lado a lado; sus equivalencias son analogías.

#### 7. Anexo

El artefacto de este tema es la tabla de contraste. Cada eje responde una pregunta, y se completa igual para comparar SDD con otro método:

| Eje | Pregunta que lo completa |
| --- | --- |
| Punto de partida | ¿De qué parte el trabajo: de un problema o de una funcionalidad ya elegida? |
| Qué fija el comportamiento | ¿Qué artefacto dice qué tiene que pasar, y con qué forma (criterios, escenarios, requisitos)? |
| Reglas de siempre | ¿Qué vale para todas las funcionalidades, y dónde está escrito? |
| Dudas | ¿Quién detecta lo que quedó sin decidir, y dónde se escribe la respuesta? |
| Diseño técnico y tareas | ¿Dónde se decide el cómo, y quién lo parte en tareas? |
| Comprobar que está hecho | ¿Qué prueba que el código cumple, y quién lo comprueba? |
| Un cambio | ¿Por qué artefacto entra un requisito nuevo? |
| Lo que no trae | ¿Qué tiene un método que el otro no nombra? Con su búsqueda |
| Fijo en los dos | ¿Qué no cambia, sea cual sea el método? |

**Lista de verificación.**
- [ ] Cada fila tiene su ancla en las dos columnas.
- [ ] Ninguna fila dice que una línea se convierte en la otra.
- [ ] Las analogías y las inferencias están rotuladas.
- [ ] Toda ausencia dice qué se buscó, dónde y con qué palabras.
- [ ] Ninguna celda dice que converge «valida» o «verifica».

**Fuentes.** Consultadas el 9/12/2026.
- Spec Kit, etiqueta `v1.4.9` (commit `37ab63b`), licencia MIT, Copyright GitHub, Inc.: https://github.com/github/spec-kit/tree/v1.4.9. Archivos citados: `docs/how-to/sdd.md` (líneas 3, 9 y 11), `spec-driven.md` (línea 49), `README.md` (líneas 105 a 107), `LICENSE`, `SUPPORT.md` (línea 14), `docs/overview/history.md` (líneas 31 y 32), `templates/commands/tasks.md` (línea 148) y `templates/commands/converge.md`.
- D. Delimarsky, «Spec-driven development with AI: Get started with a new open source toolkit», GitHub Blog, 2/9/2025: https://github.blog/ai-and-ml/generative-ai/spec-driven-development-with-ai-get-started-with-a-new-open-source-toolkit/
- D. Delimarsky, «Diving Into Spec-Driven Development With GitHub Spec Kit», Microsoft for Developers, 15/9/2025: https://developer.microsoft.com/blog/spec-driven-development-spec-kit/
- F. Zaninotto, «Spec-Driven Development: The Waterfall Strikes Back», Marmelab, 12/11/2025: https://marmelab.com/blog/2025/11/12/spec-driven-development-waterfall-strikes-back.html
- B. Böckeler, «Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl», 15/10/2025: https://martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html
- Panaversity, «Spec-Driven Development Crash Course» («current as of June 2026»): https://agentfactory1.panaversity.org/docs/spec-driven-development-crash-course
- MoureDev by Brais Moure, «El fin del Vibe Coding: Crea software robusto con este método», 27/8/2026: https://www.youtube.com/watch?v=5HaOxAAA5qI (se cita; el esquema no se reproduce).
- Lab-Documentos, mini demo MovilidadUrbana, en `4510b22`: https://github.com/hdcm-dev/Lab-Documentos (EJ-N8.4).
- En este repositorio: `03-Metodos-Y-Marcos/Tradicional-Frente-A-SDD.md` y su `SALIDA.md` (EJ-N8.12); `Ejemplos/03-Tradicional/` (las anclas de B).



<a id="t-n8-1-3"></a>
### T-N8.1.3 El ciclo de Spec Kit

Paso: SK-1 a SK-9 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: EJ-N8.16 (Ext)

#### 1. Resumen ejecutivo

**Qué se aprende.** El orden en que Spec Kit produce los artefactos de una funcionalidad, cuáles de sus pasos son obligatorios y cuáles opcionales, qué se hace una vez por proyecto y qué se repite, y por dónde vuelve el trabajo.

**Qué se necesita.** Lo que es una spec ([T-N8.1.1](#t-n8-1-1)) y el mapa de piezas de [U-N8.0](#u-n8-0).

El ciclo de este tema es el que documenta Spec Kit 1.4.9, la herramienta que sigue esta guía; no es una norma ([T-N8.1.1](#t-n8-1-1)). Ese ciclo es una cadena de comandos que la persona corre en el chat de su agente, de a uno, revisando cada resultado. La constitución se escribe una vez por proyecto; lo demás se repite por cada funcionalidad. Seis pasos forman el mínimo, tres son revisiones opcionales, y hay dos vueltas: la del código, que se repite hasta que converge dice que alcanzó lo escrito, y la del cambio, que empieza por la spec. Cada paso tiene su tema en esta guía; acá se ven todos juntos, para ubicarse.

#### 2. Definición

Un término de apoyo. Un **comando** de Spec Kit es una instrucción que se escribe en el chat del agente, como `/speckit.plan`, y que el agente ejecuta con un prompt preparado por la herramienta. La forma exacta depende del agente; esta guía los escribe con punto ([T-N8.0.4](#t-n8-0-4)).

**¿En qué orden se producen los artefactos, y por dónde vuelve el trabajo?**

**Respuesta: en el ciclo de Spec Kit: la constitución una vez por proyecto, y por cada funcionalidad specify → plan → tasks → implement → converge, con clarify, checklist y analyze como revisiones opcionales.**

Resuelve que cada artefacto llegue cuando el siguiente lo necesita, y que nadie implemente sin spec ni planifique sin saber qué se quiere. El `README.md` de Spec Kit da el mínimo: «Create a constitution once per project and repeat the remaining steps for each feature. Run these skills in your agent's chat, not your terminal, one at a time, reviewing each result before continuing» (la constitución, una vez por proyecto; el resto, por cada funcionalidad; de a uno, en el chat del agente, revisando cada resultado antes de seguir). La referencia de comandos da el orden completo: `/speckit.constitution -> /speckit.specify -> /speckit.clarify -> /speckit.plan -> /speckit.checklist -> /speckit.tasks -> /speckit.analyze -> /speckit.implement -> /speckit.converge`. Y dice qué es obligatorio: «only `/speckit.specify` is strictly required before `/speckit.plan`. The clarify, checklist, and analyze commands are quality gates you add for anything with meaningful ambiguity» (sólo la spec es imprescindible antes del plan; clarify, checklist y analyze son compuertas de calidad que se agregan cuando hay ambigüedad que importa). Antes del primer comando, en la terminal, `specify init` prepara el repositorio para el agente: es el paso SK-0, de [T-N8.0.5](#t-n8-0-5). **Qué no es:**
- **El ciclo de otro marco.** El curso de Panaversity organiza el trabajo en «The constitution, then the four phases: Research → Specify → Clarify → Build». En Spec Kit, investigar no es un paso: es la fase 0 del plan, que escribe `research.md`. Kiro, de AWS, tiene tres fases y tres archivos: «Every spec generates three key files», `requirements.md`, `design.md` y `tasks.md`, y «All specs follow a three-phase workflow». Los nombres no se traducen uno a uno: esta guía sigue el de Spec Kit.
- **Una pasada única para todo el sistema.** El ciclo es por funcionalidad, y vuelve; eso lo separa de la cascada ([T-N8.1.1](#t-n8-1-1)) y de las fases del SDLC clásico, que la tabla SDLC ↔ SDD de ese tema pone en fila, una contra una.

**¿Qué se repite hasta que el código alcanza lo escrito, y qué se toca primero cuando cambia lo que se quiere?**

**Respuesta: dos vueltas: implement y converge se repiten hasta que converge informa «Converged»; y si cambia un requisito, primero cambia la spec y después el plan y las tareas.**

Resuelve que el código no quede a medias sin que nadie lo note, y que un cambio de intención no entre por el código. La primera vuelta está en el `README.md`: «Repeat implement and converge until convergence reports `Converged`». Converge (contrastar y completar) compara el código con la spec, el plan y las tareas, y agrega a `tasks.md` lo que falta construir: «Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md». La segunda vuelta es la de un cambio de requisitos: la guía de Spec Kit para ese caso arranca «when requirements change» y pide decidir, según la convención del equipo, «whether to create a new feature directory or revise retained artifacts», si se abre una funcionalidad nueva o se revisa la spec que ya está. **Qué no es:** una corrida de pruebas. Si abrís el archivo de converge vas a leer «Verify current behavior against the spec, plan, tasks, and constitution» (línea 148), y cinco líneas después, cómo: «inspect the current code in scope» (línea 153). Esa comprobación es leer el código, no correrlo. En ese archivo no aparece la palabra «test» (0 líneas en `v1.4.9`), y «run» (palabra entera, 8 líneas) se usa sólo para otros comandos, los previos o los siguientes, para los ganchos y para una nueva pasada de converge. Si el gancho de alguna extensión puede correr pruebas queda SIN VERIFICAR. Las pruebas se piden (en la spec, o pidiendo TDD) y se corren aparte ([T-N8.4.4](#t-n8-4-4) y [T-N8.4.1](#t-n8-4-1)). Tampoco es la deriva: la deriva es cuando el código y la spec dejan de decir lo mismo; la segunda vuelta es la manera de evitarla ([T-N8.4.2](#t-n8-4-2)).

El artefacto que deja esta sección es el mapa del ciclo de la parte 4: cada paso con su comando, lo que deja y su tema. La pregunta siguiente es cuánto de lo que deja ese ciclo se conserva cuando la funcionalidad ya está entregada ([T-N8.1.2](#t-n8-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de un tramo recorre el ciclo entero: constitución del proyecto vial, spec, aclaración, plan, tareas, código y converge. Los ejemplos de U-N8.2 a U-N8.4 lo hacen paso a paso | C1: es la línea C (abajo) |
| E2 | No aplica en este tema: el alta de un bacheo entra por la segunda vuelta, y lo hace [T-N8.4.2](#t-n8-4-2) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En B, la historia baja a tareas por capa y el equipo las elige para un período; en C, la funcionalidad pasa por spec, plan y tareas con un agente, y vuelve por converge. La comparación fila por fila está en la tabla B ↔ C de [T-N8.1.1](#t-n8-1-1).

#### 4. Ejemplos concretos

**EJ-N8.16 (Ext).** Demuestra el ciclo mínimo tal como lo escribe Spec Kit. Precondiciones: ninguna; se lee. Resultado esperado: el lector ubica los seis comandos del mínimo, en orden, y la vuelta entre implement y converge. Dónde: `README.md` de Spec Kit, líneas 105 a 121, en la etiqueta `v1.4.9`: https://github.com/github/spec-kit/blob/v1.4.9/README.md#L105-L121 (leído el 9/12/2026). El bloque de comandos, literal (la sintaxis con guion es la de GitHub Copilot):

```text
/speckit-constitution Create principles focused on code quality, testing, and maintainability.
/speckit-specify Build a photo organizer with albums grouped by date and a tile preview of each album.
/speckit-plan Use Vite with vanilla JavaScript. Keep images local and store metadata in SQLite.
/speckit-tasks
/speckit-implement
/speckit-converge
```

Tres cosas para mirar. La constitución lleva principios, no una funcionalidad. Specify recibe una frase que dice qué quiere el usuario, sin tecnología; la tecnología («Vite», «SQLite») aparece recién en plan. Y tasks, implement y converge no llevan texto: trabajan sobre lo que ya está escrito. Las corridas sobre el caso son EJ-N8.5 a EJ-N8.9, en los capítulos siguientes.

**El mapa del ciclo.** Los pasos de Spec Kit 1.4.9 con su nombre, su glosa en español y el tema de esta guía que los desarrolla. «SK-n» es el número de paso que usan esta guía y su lámina.

| Paso | Comando · glosa | Cuándo | Lo que deja | Tema |
| --- | --- | --- | --- | --- |
| SK-0 | `specify init` (en la terminal) · preparar el repo | Una vez por proyecto | `.specify/` y los comandos o skills del agente | [T-N8.0.5](#t-n8-0-5) |
| SK-1 | `/speckit.constitution` · constitución | Una vez; se actualiza si cambian los principios | `.specify/memory/constitution.md` | [T-N8.2.1](#t-n8-2-1) |
| SK-2 | `/speckit.specify` · especificar | Por funcionalidad | `specs/NNN-nombre/spec.md` | [T-N8.2.2](#t-n8-2-2) |
| SK-3 | `/speckit.clarify` · aclarar (opcional) | Antes del plan | `spec.md` corregida | [T-N8.2.3](#t-n8-2-3) |
| SK-4 | `/speckit.plan` · planificar | Por funcionalidad | `plan.md` y lo que lo acompaña (`research.md`, `data-model.md`, `contracts/`, `quickstart.md`) | [T-N8.3.1](#t-n8-3-1) |
| SK-5 | `/speckit.checklist` · revisar los requisitos (opcional) | Entre plan y tasks | `checklists/*.md` | [T-N8.3.4](#t-n8-3-4) |
| SK-6 | `/speckit.tasks` · tareas | Por funcionalidad | `tasks.md` | [T-N8.3.2](#t-n8-3-2) |
| SK-7 | `/speckit.analyze` · analizar (opcional) | Después de tasks, antes de implementar | Un informe | [T-N8.3.4](#t-n8-3-4) |
| SK-8 | `/speckit.implement` · implementar | Por funcionalidad | El código | [T-N8.3.3](#t-n8-3-3) |
| SK-9 | `/speckit.converge` · contrastar y completar | Hasta «Converged» | «Converged», o tareas nuevas en `tasks.md` | [T-N8.4.4](#t-n8-4-4) |

```mermaid
flowchart LR
  S0["SK-0 specify init"] --> S1["SK-1 constitución"]
  S1 -.->|una vez por proyecto| S2
  subgraph F["Por cada funcionalidad"]
    S2["SK-2 spec.md"] --> S3["SK-3 clarify<br/>(opcional)"]
    S3 --> S4["SK-4 plan.md"]
    S4 --> S5["SK-5 checklist<br/>(opcional)"]
    S5 --> S6["SK-6 tasks.md"]
    S6 --> S7["SK-7 analyze<br/>(opcional)"]
    S7 --> S8["SK-8 implement"]
    S8 --> S9["SK-9 converge"]
    S9 -->|"V1: faltan tareas"| S8
  end
  S9 -->|Converged| FIN["Funcionalidad hecha"]
  CAMBIO["Cambia un requisito"] -->|"V2: primero la spec"| S2
```

Los pasos opcionales están en el diagrama en su lugar; si no se corren, la flecha pasa de largo. La guía se parte en el mismo lugar que la lámina: la parte 1, el diseño, va de SK-0 a SK-8, y la parte 2, las pruebas, empieza en SK-9.

#### 5. Preguntas guía

- Tenés la spec del alta de un tramo y querés pasar al plan. ¿Qué paso es obligatorio antes, y cuáles podés agregar si la spec tiene ambigüedades?
  *Pista:* la cita de la referencia de comandos en el primer bloque de la parte 2.
- En el bloque de EJ-N8.16, ¿en qué comando aparece la tecnología por primera vez, y por qué no en el de specify?
  *Pista:* el primer párrafo después del bloque de comandos, en la parte 4.
- Converge agregó tres tareas a `tasks.md`. ¿Qué corrés después, y cuándo termina la vuelta?
  *Pista:* el segundo bloque de la parte 2 y la flecha V1 del diagrama.
- Una compañera trae el ciclo de Panaversity y pregunta dónde quedó «Research» en Spec Kit. ¿Qué le contestás?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? El ciclo completo, a un cambio que no cambia el comportamiento (un texto, un estilo, un nombre interno): ahí sobra. Los pasos opcionales, cuando la spec no tiene ambigüedades que importen. Lo primero es criterio de esta guía; lo segundo lo dice Spec Kit.
  *Pista:* «quality gates you add for anything with meaningful ambiguity», en el primer bloque de la parte 2; y [T-N8.0.3](#t-n8-0-3).

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Una constitución por funcionalidad | Una constitución por proyecto; spec, plan y tareas por funcionalidad |
| Pasar de la spec a implement sin plan ni tareas | specify → plan → tasks → implement → converge, como mínimo |
| Correr los nueve comandos seguidos, sin leer lo que dejó cada uno | De a uno, revisando cada resultado antes de seguir |
| Terminar en implement | Repetir implement y converge hasta «Converged» |
| Arreglar en el código lo que cambió el usuario | Cambiar primero la spec, después plan y tareas |
| Contar «Research» como paso de Spec Kit | Investigar es la fase 0 del plan |

**Antipatrones.** Tratar los pasos opcionales como obligatorios para un cambio chico, o saltarlos cuando la spec tiene dudas; decir que converge «prueba» el código; mezclar los nombres de dos marcos en el mismo ciclo.

**Puntos clave.**
- La constitución, una vez; el resto, por funcionalidad.
- El mínimo son seis comandos: constitution, specify, plan, tasks, implement y converge.
- Clarify, checklist y analyze son compuertas de calidad opcionales.
- Dos vueltas: implement y converge hasta «Converged»; un cambio, primero por la spec.

#### 7. Anexo

Este tema no tiene plantilla propia: cada paso tiene la suya, y se comenta en su tema. Las de spec, plan y tareas son las de Spec Kit `v1.4.9`, en `Plantilla-Spec.md` ([T-N8.2.2](#t-n8-2-2)), `Plantilla-Plan.md` ([T-N8.3.1](#t-n8-3-1)) y `Plantilla-Tasks.md` ([T-N8.3.2](#t-n8-3-2)). Para ubicarse en el ciclo, el mapa de la parte 4 se usa como lista, con una pregunta por paso:

| Paso | Pregunta antes de correrlo |
| --- | --- |
| SK-1 | ¿Existe la constitución, y vale todavía? |
| SK-2 | ¿Está escrito qué debe hacer la funcionalidad y por qué, sin tecnología? |
| SK-3 | ¿Quedó algo sin decidir que cambie el plan? |
| SK-4 | ¿Está el stack, y el plan respeta la constitución? |
| SK-5 | ¿Los requisitos están claros, completos y se pueden medir? |
| SK-6 | ¿Está la lista de tareas, en orden de dependencia? |
| SK-7 | ¿La spec, el plan y las tareas dicen lo mismo? |
| SK-8 | ¿Revisé las tareas antes de mandar a implementar? |
| SK-9 | ¿Converge dijo «Converged», o agregó tareas? |

**Lista de verificación.**
- [ ] Sé qué pasos son de una vez y cuáles por funcionalidad.
- [ ] Sé cuáles son opcionales y cuándo conviene correrlos.
- [ ] La vuelta de implement y converge terminó en «Converged».
- [ ] Un cambio de requisito empezó por la spec.

**Fuentes.** Consultadas el 9/12/2026.
- Spec Kit `v1.4.9`: `README.md` (líneas 105 a 121, EJ-N8.16), `docs/reference/agentic-sdd.md` (líneas 5 y 15), `templates/commands/converge.md` (líneas 2, 148 y 153), `templates/commands/plan.md` («Phase 0: Outline & Research») y `docs/how-to/evolving-specs.md` (líneas 3 y 28): https://github.com/github/spec-kit/tree/v1.4.9
- Panaversity, «Spec-Driven Development Crash Course» (ver [T-N8.1.1](#t-n8-1-1)).
- Kiro, documentación, «Specs»: https://kiro.dev/docs/specs/



<a id="t-n8-1-2"></a>
### T-N8.1.2 Los tres niveles

Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Los tres niveles con que se describe cuánto vive una spec (spec-first, spec-anchored y spec-as-source), dónde queda Spec Kit, y cómo decidir qué archivos de una funcionalidad entregada se conservan en el repositorio.

**Qué se necesita.** El ciclo de [T-N8.1.3](#t-n8-1-3): qué artefactos deja una funcionalidad.

Cuando el alta de un tramo está entregada, en su carpeta quedan la spec, el plan, las tareas y lo que los acompaña. ¿Se borran, se dejan como historia o se siguen editando? La pregunta tiene dos caras. Una es de método: cuánto tiene que importar la spec después de la tarea. La otra es de práctica: qué archivos quedan y quién los mantiene. Spec Kit deja la segunda en manos del equipo y no trae ninguna opción por defecto. Conservar todo tiene un riesgo publicado: repositorios llenos de specs largas, viejas y contradictorias. Esta sección da los nombres de los niveles, la decisión que propone Spec Kit y el riesgo.

#### 2. Definición

**¿Cuánto tiene que vivir esta spec después de la tarea?**

**Respuesta: lo dice su nivel: spec-first (se escribe antes y sirve para esa tarea), spec-anchored (se conserva y se usa para los cambios siguientes) o spec-as-source (es lo único que la persona edita).**

Resuelve que el equipo sepa si la spec vieja sigue mandando o no. Los niveles son de Böckeler (15/10/2025), literales:
- **Spec-first:** «A well thought-out spec is written first, and then used in the AI-assisted development workflow for the task at hand» (una spec pensada se escribe primero y se usa en el desarrollo asistido para la tarea del momento);
- **Spec-anchored:** «The spec is kept even after the task is complete, to continue using it for evolution and maintenance of the respective feature» (la spec se conserva después de terminar la tarea, para seguir usándola en la evolución y el mantenimiento de esa funcionalidad);
- **Spec-as-source:** «The spec is the main source file over time, and only the spec is edited by the human, the human never touches the code» (la spec es el archivo fuente principal y la persona nunca toca el código).

Y agrega: «All SDD approaches and definitions I've found are spec-first, but not all strive to be spec-anchored or spec-as-source». De Spec Kit dijo, en esa fecha, que era «spec-first only, not spec-anchored over time». Es una lectura del 15/10/2025, sobre una versión anterior a la 1.0, que según la historia del proyecto salió el 21/8/2026 («released version 1.0.0 on August 21, 2026»). Spec Kit 1.4.9 documenta hoy cómo conservar las specs (el bloque siguiente). Si eso lo vuelve spec-anchored es inferencia y queda abierto: depende del modelo que elija cada equipo. **Qué no es:** la deriva ([T-N8.4.2](#t-n8-4-2)). El nivel dice cuánto tiene que durar la spec; la deriva es lo que pasa cuando la spec y el código dejan de decir lo mismo.

Una guía de Lab-Documentos propone una tabla de decisión: trabajo individual de una sesión, spec-first; equipo de dos o más personas, o sistema con mantenimiento de seis meses o más, spec-anchored; código repetitivo o desechable con pruebas, o un experimento personal con buena cobertura, spec-as-source. Esa tabla es SIN VERIFICAR: su única referencia es una página de Panaversity que no se abrió para este tema, y el curso de Panaversity que sí se leyó trae otra tabla que la contradice en un punto. En su columna «Use it when», spec-first es «Most features. The default.»; spec-anchored, «Anything you will maintain for months»; y spec-as-source, «Mature, high-discipline teams and tooling», no lo desechable ni lo personal. Ninguna otra fuente leída sostiene la tabla de Lab-Documentos. Sirve como punto de partida para discutir, no como regla.

**¿Qué archivos de una funcionalidad entregada quedan en el repositorio, y quién lo decide?**

**Respuesta: los que fija el modelo de persistencia que elige el equipo; Spec Kit describe cuatro y no impone ninguno.**

Resuelve que cada uno no haga lo suyo con las carpetas viejas. Spec Kit lo dice así: «This page describes four models so teams can make that choice explicit. None is the default, and none is required by Spec Kit» (describe cuatro modelos para que el equipo haga explícita su elección; ninguno viene por defecto y ninguno es obligatorio). En los cuatro, la constitución sigue gobernando el proyecto; lo que cambia es qué queda de cada funcionalidad:

| Modelo | Qué se hace después de entregar | Le conviene a | Riesgo |
| --- | --- | --- | --- |
| Flow-back | Lo que se descubre se vuelca en cualquier artefacto y después se reconcilian | Iterar rápido, con colaboración estrecha | Que los artefactos dejen de coincidir sin que nadie lo note |
| Flow-forward | Un requisito nuevo abre una carpeta de funcionalidad nueva; la vieja queda como historia | Quien necesita historial y auditoría | Contexto repetido o partido |
| Living spec | Se edita `spec.md` y se regeneran los demás | Quien usa la spec como contrato | Perder el porqué que estaba en los archivos regenerados |
| Constitution-only | Queda la constitución; las carpetas de funcionalidad se retiran | Quien guarda el conocimiento en otro lugar | Perder requisitos o motivos que no tenían dónde quedar |

(Traducción y resumen de esta guía de la tabla «Choosing a Model» de Spec Kit.) **Qué no es:** una opción de la herramienta. «The model is a team convention, not a CLI setting»: es una convención del equipo, que se escribe en la constitución o en las notas de incorporación del equipo. Tampoco es «conservar todo por las dudas»: el Radar de Thoughtworks marcó en «Caution» (4/11/2026) la técnica «AI-driven documentation sprawl», porque con herramientas como Spec Kit o BMAD «repositories rapidly accumulate verbose, unmaintained and contradictory specs that developers lack the time to clean up» (los repositorios juntan rápido specs largas, sin mantener y contradictorias, que nadie tiene tiempo de limpiar).

La relación entre los dos bloques la escribe Spec Kit: cita los tres niveles de Böckeler y dice que su página responde «a second question», la de qué se conserva. Que «Living spec» se parezca a spec-anchored, y «Constitution-only» a spec-first, es lectura de esta guía.

El artefacto que deja esta sección es la convención de persistencia del proyecto (parte 7), que esta guía propone escribir en la constitución ([T-N8.2.1](#t-n8-2-1)). La pregunta siguiente ya es de otro capítulo: qué reglas valen para todas las funcionalidades ([U-N8.2](#u-n8-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Decide qué queda de la carpeta del alta de un tramo cuando se entrega | C1: en B la historia y sus criterios quedan en el backlog; en C, lo decide la convención de persistencia |
| E2 | No aplica en este tema; pero el modelo elegido decide cómo entra el bacheo: carpeta nueva (flow-forward) o spec del tramo revisada ([T-N8.4.2](#t-n8-4-2)) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

#### 4. Ejemplos concretos

Este tema no tiene ejemplo asignado, y queda declarado como hueco. No hay una corrida que mostrar, porque el nivel no lo produce un comando: lo decide el equipo. En su lugar, un ejercicio para hacer con un compañero (ILUSTRATIVO: los tres pedidos son redacción de esta guía, sobre los datos inventados del caso):

```text
Clasificá cada pedido como pedido suelto, spec-first o spec-anchored, y decí qué
modelo de persistencia de Spec Kit le corresponde.

1. «Agente, agregá validación al alta de tramos.» (sin nada escrito)
2. Se escribe specs/001-alta-tramo/spec.md, se construye el alta y, al entregar,
   la carpeta se borra; queda sólo la constitución.
3. Se escribe la spec del alta; meses después, el alta de un bacheo cambia una regla
   del tramo, y primero se edita esa misma spec.
```

Lo que se espera discutir: el 1 no tiene spec; el 2 usó la spec para la tarea y la retiró; el 3 la conserva y la usa para el cambio. Las respuestas no se dan acá: salen de los dos bloques de la parte 2.

#### 5. Preguntas guía

- ¿La spec cambió alguna vez desde que empezó el desarrollo? Si no, ¿alguien la está usando?
  *Pista:* la definición de spec-anchored en el primer bloque de la parte 2.
- El equipo de la práctica son tres personas y el sistema se va a mantener después de la entrega. ¿Qué modelo de persistencia propondrías, y qué riesgo vigilarías?
  *Pista:* la tabla de modelos del segundo bloque de la parte 2, columnas «Le conviene a» y «Riesgo».
- Un compañero cita a Böckeler para decir que Spec Kit «no sirve para mantener specs». ¿Qué le falta a esa afirmación?
  *Pista:* la fecha de la cita y la frase que sigue en el primer bloque de la parte 2.
- ¿Por qué la tabla de decisión de Lab-Documentos no se toma como regla?
  *Pista:* el último párrafo del primer bloque de la parte 2.
- ¿Cuándo no aplica? En un prototipo que se va a tirar: decidir qué se conserva no tiene objeto. Es criterio de esta guía.
  *Pista:* la fila «Constitution-only» de la tabla de modelos.

#### 6. Criterios de calidad

Los pares que no llevan fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «Spec Kit no conserva las specs» | Spec Kit deja la decisión al equipo y describe cuatro modelos; ninguno viene por defecto |
| Cada uno decide qué hace con su carpeta | La convención está escrita en la constitución o en las notas de incorporación del equipo |
| Conservar todo por las dudas | Conservar lo que alguien va a mantener |
| Citar «spec-first only» sin fecha | «spec-first only» (Böckeler, 15/10/2025) |
| La tabla de decisión como regla | La tabla de decisión como punto de partida, SIN VERIFICAR |

**Antipatrones.** Confundir el nivel con la deriva; editar el código y dejar la spec como estaba, en un proyecto que dice ser spec-anchored; elegir modelo sin escribirlo.

**Puntos clave.**
- Spec-first, spec-anchored y spec-as-source dicen cuánto importa la spec después de la tarea.
- Spec Kit describe cuatro modelos de persistencia; ninguno viene por defecto.
- El modelo es una convención del equipo y se escribe en la constitución o en las notas de incorporación del equipo.
- Conservar todo sin mantenerlo es un riesgo publicado.

#### 7. Anexo

La convención de persistencia del proyecto, comentada. Sus tres campos salen de las tres preguntas que Spec Kit propone para elegir modelo; la forma es criterio de esta guía:

```markdown
## Convención de persistencia de las specs

Modelo: <flow-back | flow-forward | living spec | constitution-only>

1. ¿Las carpetas de funcionalidad entregadas quedan en el repositorio?
   <sí | no; si no, dónde quedan los requisitos y las decisiones que duran>
2. Si quedan, ¿son historia o se siguen editando?
   <historia: un cambio abre una carpeta nueva | se editan>
3. ¿La spec conservada es la única fuente de verdad, o plan.md y tasks.md también?
   <sólo spec.md | los tres>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Modelo | ¿Cuál de los cuatro describe lo que el equipo va a hacer de verdad? |
| 1 | Si se borra la carpeta, ¿dónde va a buscar el próximo practicante por qué el alta rechaza un código repetido? |
| 2 | Cuando llegue el bacheo, ¿se abre una carpeta o se edita la del tramo? |
| 3 | Si el plan y la spec dicen cosas distintas, ¿a cuál se le cree? |

**Lista de verificación.**
- [ ] El modelo está escrito en la constitución o en las notas del equipo.
- [ ] Las tres preguntas tienen respuesta.
- [ ] Alguien es responsable de mantener lo que se conserva.

**Fuentes.** Consultadas el 9/12/2026.
- B. Böckeler (ver [T-N8.1.1](#t-n8-1-1)).
- Spec Kit `v1.4.9`, `docs/how-to/persisting-specs.md` (líneas 7-8, 26-39, 153-176): https://github.com/github/spec-kit/blob/v1.4.9/docs/how-to/persisting-specs.md; y `docs/overview/history.md` (línea 155, la 1.0.0).
- Panaversity, «Spec-Driven Development Crash Course», tabla de niveles con «Use it when» (ver [T-N8.1.1](#t-n8-1-1)).
- Thoughtworks Technology Radar, «AI-driven documentation sprawl», Caution, 4/11/2026: https://www.thoughtworks.com/radar/techniques/ai-driven-documentation-sprawl
- Lab-Documentos, `Guides/IA/SDD-Guide/Spec-Driven Development-SDD.md`, «Marco de Decisión», en `82b2fe1`: https://github.com/hdcm-dev/Lab-Documentos (tabla SIN VERIFICAR).

<a id="u-n8-2"></a>
## U-N8.2 Constitución y especificación

Marca PPS: sin fuente en el Plan

**Qué es.** Con el repositorio ya preparado por `specify init` ([T-N8.0.5](#t-n8-0-5)), empieza el trabajo sobre el caso. Este capítulo escribe los dos primeros artefactos del ciclo: la constitución, con las reglas que valen para todo el proyecto, y la spec de la primera funcionalidad, el alta de un tramo. Cierra con clarify, el paso opcional que encuentra lo que la spec dejó sin decidir, antes de que nadie lo diseñe.

**Para quién.** El practicante de cualquiera de los tres perfiles que va a construir el alta de un tramo con un agente de código. Es el escenario E1 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «alta de un tramo con superficie y consulta de sólo lectura», en la línea C (SDD) del contexto C1, el método. Un segundo contexto cambia la spec: C4, la superficie del tramo ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Escribís la constitución del proyecto vial con `/speckit.constitution`, especificás el alta de un tramo en `spec.md` a partir de una frase con `/speckit.specify`, y corrés `/speckit.clarify` hasta que lo que falta decidir quede a la vista. Se comprueba con la prueba de identificación (la pregunta de cada sección, con el término tapado) y con el punto 1 de la definición de terminado del Plan de Trabajo en su parte escrita: los criterios de aceptación quedan escritos, listos para demostrarse ante un compañero.

**Qué hay que saber antes.**
- [U-N8.1](#u-n8-1) (esta guía): qué es una spec y el ciclo de Spec Kit, cuyos pasos la guía numera de SK-0 a SK-9.
- [T-N8.0.5](#t-n8-0-5) (esta guía): el paso SK-0, que deja el repositorio listo para el agente. Pide Python 3.11 o más, `uv`, git y el agente de código instalado.
- [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) y [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) (guía 1): la regla de dependencia y las carpetas del esqueleto, que la constitución nombra.
- La frase del alta de tramo se da hecha en `Caso-De-Estudio.md`, historia HC-2; escribir historias se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), que no es requisito.

**Temas.** [T-N8.2.1 Constitución](#t-n8-2-1) · [T-N8.2.2 Specify](#t-n8-2-2) · [T-N8.2.3 Clarify](#t-n8-2-3)

```mermaid
flowchart LR
  K0["SK-0 · specify init<br/>(T-N8.0.5)"] --> K1["SK-1 · constitution.md<br/>una vez por proyecto"]
  K1 --> K2["SK-2 · spec.md<br/>por funcionalidad"]
  K2 --> K3["SK-3 · clarify (opcional)<br/>spec.md corregida"]
  K3 -->|otra vuelta si quedó algo| K3
  K3 --> K4["SK-4 · plan<br/>(U-N8.3)"]
```

<a id="t-n8-2-1"></a>
### T-N8.2.1 Constitución

Paso: SK-1 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: EJ-N8.5 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué reglas van en la constitución de un proyecto y cuáles no, cómo se escriben para que otro pueda comprobarlas, y cómo se le pasan al agente con `/speckit.constitution`.

**Qué se necesita.** El repositorio preparado con `specify init` ([T-N8.0.5](#t-n8-0-5)) y las decisiones del proyecto. En el caso vienen del Plan de Trabajo de la PPS.

Si cada vez que le pedís algo al agente tenés que recordarle que el proyecto es C# sobre .NET 10, que las reglas van en el centro de la arquitectura y que las pruebas corren contra una base real, alguna vez te lo vas a olvidar, y el agente va a decidir por su cuenta. La constitución escribe esas reglas una vez, en un archivo del repositorio, y los pasos que siguen la leen. Se escribe una vez por proyecto, antes de la primera funcionalidad, y se enmienda cuando cambia un principio. La persona decide qué entra; el agente la redacta y avisa lo que no le cierra.

#### 2. Definición

En los comandos, esta guía usa el punto (`/speckit.constitution`); la forma de cada agente está en [T-N8.0.4](#t-n8-0-4).

**¿Qué principios valen para todas las funcionalidades y contra cuáles se evalúa cada fase?**

**Respuesta: las de la constitución del proyecto, el archivo `.specify/memory/constitution.md`, que escribe `/speckit.constitution` (constitución) y que leen los pasos siguientes.**

Resuelve que las decisiones del proyecto se escriban una sola vez y que cada paso se pueda contrastar con ellas. La referencia de Spec Kit la define como los principios rectores «that every later phase is evaluated against» (contra los que se evalúa cada fase posterior), y pide correrla «once up front and update it whenever your principles change» (una vez al principio, y de nuevo cuando cambian los principios). Es la regla del ciclo que cita [T-N8.1.3](#t-n8-1-3): la constitución, una vez por proyecto. El plan trae una sección para contrastarse con ella, «Constitution Check», que se ve en [T-N8.3.1](#t-n8-3-1). En los ejemplos del capítulo, specify y clarify abren la constitución antes de escribir: sus sesiones la leen, y la spec del alta de tramo toma de ella quién pone la fecha y el autor. **Qué no es:**
- **La spec de una funcionalidad.** «El código del tramo tiene diez caracteres» vale sólo para el alta de tramo: va en su spec ([T-N8.2.2](#t-n8-2-2)). La pregunta que separa una de otra: ¿esta regla vale para todas las funcionalidades, o sólo para una?
- **El archivo de memoria del agente.** `CLAUDE.md`, en Claude Code, es el mecanismo con que el agente carga instrucciones en cada sesión, y es tema de la guía 4 ([T-N11.3.2](../04-Agentes/Agentes.md#t-n11-3-2)). La constitución es un artefacto del método: la decide la persona, se versiona en el repositorio y la leen los comandos de Spec Kit. Cómo la carga cada agente junto a su archivo de memoria queda SIN VERIFICAR.
- **Una skill.** Una skill empaqueta un procedimiento que el agente usa cuando hace falta ([T-N11.3.1](../04-Agentes/Agentes.md#t-n11-3-1)). En Claude Code, los comandos de Spec Kit se instalan como skills (`.claude/skills/`); la constitución es lo que esas skills leen.

**¿Cómo se escribe una regla para que otro pueda decir, sin preguntarle al autor, si se cumplió?**

**Respuesta: como principio: una afirmación declarativa y comprobable, con DEBE (*MUST*) donde no hay opción, y con su razón.**

Resuelve que la regla se pueda revisar. El comando lo pide al agente: «Principles are declarative, testable, and free of vague language ("should" → replace with MUST/SHOULD rationale where appropriate)» (los principios son declarativos, comprobables y sin lenguaje vago; donde diga «debería», va DEBE con su razón). En EJ-N8.5 cada principio trae viñetas declarativas, con DEBE en los principios I, III, IV y IX, y cierra con una línea «Razón:». **Qué no es:**
- **Una preferencia.** «El código tiene que ser prolijo» no se puede comprobar; «toda regla de Domain y Application tiene pruebas unitarias, sin base ni pantalla» sí.
- **Un criterio de aceptación.** Un escenario «dado, cuando, entonces» también se puede comprobar, pero describe un caso de una funcionalidad y va en su spec ([T-N8.2.2](#t-n8-2-2)); el principio vale para todas.
- **Una decisión de diseño de una funcionalidad.** Qué tabla guarda el tramo lo decide el plan ([T-N8.3.1](#t-n8-3-1)).
- **Un pedido de trabajo.** El comando sólo escribe la constitución. Si la consigna trae algo más, lo aparta: «If the input includes feature implementation, code generation, refactoring, building, or deployment requests, you **MUST NOT** execute them» (no los ejecuta y los deja anotados como pendientes, con el comando que corresponde).

El artefacto que deja esta sección es `constitution.md`. La pregunta siguiente lo usa: qué debe hacer la primera funcionalidad, sin repetir lo que la constitución ya fija ([T-N8.2.2](#t-n8-2-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de tramo hereda los principios sin que nadie los repita: la spec de EJ-N8.6 toma de la constitución que la fecha y el autor los pone el sistema (principio VII) | C1: en B no hay constitución (abajo). C4: la superficie no va en la constitución; su catálogo es un dato del alta de tramo y va en la spec |
| E2 | No aplica en este capítulo: el bacheo entra en [U-N8.3](#u-n8-3) y [U-N8.4](#u-n8-4), con la misma constitución; si pidiera una regla para todo el proyecto, se enmienda y sube la versión | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), las mismas decisiones están en el Plan de Trabajo y en la definición de terminado, que el equipo conoce; no hay un archivo que un agente lea antes de cada paso, y por eso este tema no tiene versión B. La tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) trae la fila «Reglas de siempre», rotulada allí como inferencia.

#### 4. Ejemplos concretos

**EJ-N8.5 (AC).** Demuestra la constitución del proyecto vial, escrita por el agente a partir de diez principios. Precondiciones: el esqueleto EJ-N1.11 (AC, guía 1) en un repositorio git, preparado con Spec Kit (SK-0, [T-N8.0.5](#t-n8-0-5)); Claude Code instalado. Resultado esperado: `.specify/memory/constitution.md` con los principios, sin marcadores de la plantilla. Dónde: `Ejemplos/05-SDD/EJ-N8.5-Constitucion/`; la constitución, en `.specify/memory/constitution.md`, y las dos corridas, en `SALIDA.md`.

**El entorno de los ejemplos del capítulo**, el 9/12/2026: Spec Kit 1.4.9 (`specify-cli`, etiqueta `v1.4.9`, commit `37ab63b`), instalado con `uv` 0.13.13 sobre Python 3.13.18; git 2.47.3; el agente, Claude Code 2.1.310 con el modelo `claude-opus-5-5`, corrido sin interfaz interactiva (`claude -p`). Una corrida con un agente no es determinista: la misma consigna puede dar otro texto. Los datos del caso son ILUSTRATIVOS.

**SK-0, en la terminal** (lo explica [T-N8.0.5](#t-n8-0-5); acá, sólo las órdenes):

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.4.9
specify version
specify init --here --force --integration claude --script sh
```

**SK-1, en el chat del agente.** La consigna es lo que escribe el lector; va entera. Los diez puntos salen del Plan de Trabajo de la PPS: su tabla de decisiones técnicas, la forma de escribir los requisitos y la definición de terminado. Que el orden regla → API → pantalla sea un principio de la constitución es criterio de esta guía; el orden lo da el Plan.

```text
/speckit-constitution Principios del sistema de activos viales del organismo (los datos del caso son ILUSTRATIVOS). Escribí la constitución en español.
1. Código abierto, sin excepciones: lenguaje, marco de trabajo y librerías.
2. Plataforma: C# sobre .NET 10, la versión de soporte extendido.
3. Arquitectura limpia: las reglas de negocio se escriben una vez, en el centro (Domain y Application), se prueban sin base ni pantalla, y las comparten el panel y la API. Las capas son las del esqueleto que ya está en el repositorio.
4. Regla, después API, después pantalla: cada caso de uso se expone en la API (ASP.NET Core Web API documentada con OpenAPI) y se prueba antes de construir su pantalla en el panel (Blazor en modo Interactive Server).
5. Datos en PostgreSQL con PostGIS.
6. Pruebas: unitarias de las reglas, y de integración contra PostgreSQL con PostGIS real, porque parte de las reglas viven en la base.
7. Trazabilidad: fecha y autor en toda escritura, sin depender de que el cliente los informe.
8. Los requisitos se escriben como historias con criterios «dado, cuando, entonces».
9. Definición de terminado: (1) los criterios de aceptación se demuestran ante un compañero; (2) la regla está en la capa de aplicación con pruebas unitarias; (3) está expuesta en la API y, si escribe, tiene su prueba de integración contra PostGIS antes de construir la pantalla; (4) está revisada, integrada, y el sistema levanta desde cero; (5) fecha y autor en toda escritura; (6) la documentación y el registro de avance están al día.
10. Empaquetado: base, API y panel en contenedores Docker, levantados juntos e iguales en cada equipo.
```

Un tramo de lo que escribió el agente (el archivo entero, en la carpeta del ejemplo):

```markdown
### VI. Pruebas unitarias y de integración contra PostGIS real

- Toda regla de Domain y Application tiene pruebas unitarias, sin base ni pantalla.
- Toda operación que escribe, y toda regla que dependa de la base, tiene pruebas de integración
  contra PostgreSQL con PostGIS real (en contenedor), nunca contra una base en memoria ni un
  sustituto, porque parte de las reglas viven en la base.
- La API se prueba como la ve quien la llama (en proceso, sin puerto).
- Una prueba que falla bloquea la integración del cambio.

Razón: una base simulada no ejecuta las restricciones ni las funciones espaciales; sólo la
base real demuestra que la regla se cumple.
```

```markdown
**Version**: 1.0.0 | **Ratified**: 2026-12-09 | **Last Amended**: 2026-12-09
```

**Lo que se ve** (la sesión entera, en `SALIDA.md`, §2):
- Los diez puntos quedaron en nueve principios, I a IX, y en dos secciones: «Pila y capas del esqueleto» y «Flujo de trabajo y definición de terminado», que copia el punto 9 con sus seis condiciones. Cierra «Governance»: cómo se enmienda y cómo se versiona (mayor, menor, parche). Los títulos de la plantilla, como «Core Principles», quedaron en inglés; el texto, en español.
- Antes de escribir, el agente leyó el esqueleto (`grep -H "ProjectReference" src/*/*.csproj`). Por eso el principio III describe la regla de dependencia como está en el código, y el informe pide confirmar una deducción: «en el esqueleto, `Tramos.Panel` solo referencia `Contracts`. Por eso redacté que el panel usa las reglas *a través de la API*». Confirmarla o corregirla es tarea de la persona.
- El informe deja dos dudas más: confirmar la licencia de algunos paquetes fijados en `Directory.Packages.props` frente al principio I, y dónde vive el registro de avance, que el repositorio todavía no tiene.
- El agente dejó un informe de impacto como comentario al principio del archivo, con la nota «se quita antes del commit». En la carpeta del ejemplo sigue adentro: quitarlo antes de incluir el archivo en el commit es tarea de la persona.

#### 5. Preguntas guía

- Querés agregar «la superficie es `Pavimentada` o `NoPavimentada`». ¿Va a la constitución o a la spec del alta de tramo?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2, y la fila E1 de la parte 3.
- Un compañero propone el principio «El código debería ser prolijo». ¿Qué le falta para entrar a la constitución?
  *Pista:* la cita del comando en el segundo bloque de la parte 2.
- Leés la constitución de EJ-N8.5. ¿Qué deducción del agente tenés que confirmar antes de seguir, y contra qué archivos del repositorio la comprobás?
  *Pista:* el segundo punto de «Lo que se ve», en la parte 4.
- A la consigna de SK-1 le agregaste «y creá el proyecto de pruebas de tramos». ¿Qué hace el comando con ese pedido?
  *Pista:* el tercer «qué no es» del segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el proyecto ya tiene su constitución y la funcionalidad nueva no cambia ningún principio: no se vuelve a correr. Spec Kit tampoco la exige para planificar; esta guía la escribe porque el caso ya tiene sus decisiones en el Plan.
  *Pista:* la cita «only `/speckit.specify` is strictly required before `/speckit.plan`», en [T-N8.1.3](#t-n8-1-3), parte 2.

#### 6. Criterios de calidad

Los pares sin fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «Usamos buenas prácticas de pruebas» | «Toda regla de Domain y Application tiene pruebas unitarias, sin base ni pantalla» (principio VI de EJ-N8.5) |
| «El código del tramo tiene diez caracteres», en la constitución | Esa regla en la spec del alta de tramo; en la constitución, sólo lo que vale para todas las funcionalidades |
| Un principio sin su razón | Cada principio con «Razón:» |
| Los principios de ejemplo de otra herramienta o de otro proyecto | Los del propio proyecto, y se sabe de dónde sale cada uno (en el caso, del Plan) |
| Aceptar el archivo sin leer el informe del agente | Leer «Puntos a revisar» y confirmar o corregir cada deducción |
| Cambiar un principio y dejar la misma versión | Enmienda con su motivo, versión nueva y fecha de última enmienda |

**Antipatrones.** Una constitución que es una lista de deseos; meter en ella el stack o los datos de una sola funcionalidad; tratarla como el archivo de memoria del agente; pedirle en la misma consigna que construya algo; incluir el archivo en el commit con el comentario de borrador adentro.

**Puntos clave.**
- La constitución reúne lo que vale para todas las funcionalidades; lo de una sola va a su spec.
- Se escribe una vez por proyecto y se enmienda con versión.
- Cada principio es comprobable, con DEBE y su razón.
- La persona decide qué entra; el agente redacta y avisa lo que dedujo.

#### 7. Anexo

La constitución no tiene plantilla propia en esta guía: `specify init` copia la de Spec Kit a `.specify/templates/constitution-template.md`, y SK-1 la llena en `.specify/memory/constitution.md`. Sus campos, con la pregunta que completa cada uno:

| Campo de la plantilla | Pregunta que lo completa | En EJ-N8.5 |
| --- | --- | --- |
| `# [PROJECT_NAME] Constitution` | ¿De qué proyecto es? | «Constitución del Sistema de Activos Viales» |
| `## Core Principles`, con `### [PRINCIPLE_n_NAME]` y su descripción | ¿Qué vale para todas las funcionalidades, dicho de modo que se pueda comprobar? | Nueve principios, I a IX, cada uno con «Razón:» |
| `## [SECTION_2_NAME]` y `## [SECTION_3_NAME]` | ¿Qué más necesita el proyecto como regla: restricciones, flujo de trabajo? | «Pila y capas del esqueleto»; «Flujo de trabajo y definición de terminado» |
| `## Governance` | ¿Cómo se enmienda, cómo se versiona y quién revisa que se cumpla? | Enmienda escrita y revisada; versión mayor, menor o parche |
| `**Version**`, `**Ratified**`, `**Last Amended**` | ¿Qué versión es, y desde cuándo rige? | 1.0.0, 2026-12-09 |

**Lista de verificación.**
- [ ] Cada principio vale para todas las funcionalidades.
- [ ] Cada principio es comprobable y tiene su razón.
- [ ] Se sabe de dónde sale cada principio.
- [ ] No quedan marcadores `[…]` ni el comentario de borrador del agente.
- [ ] Las deducciones del informe del agente están confirmadas o corregidas.
- [ ] La versión y las fechas están puestas.

**Fuentes.** Consultadas el 9/12/2026.
- Spec Kit (GitHub), etiqueta `v1.4.9`: https://github.com/github/spec-kit/tree/v1.4.9. En esta sección: `README.md` (línea 105), `docs/reference/agentic-sdd.md` (línea 39), `templates/commands/constitution.md` (líneas 28-29 y 125), `templates/constitution-template.md` y `templates/plan-template.md` (línea 39).
- EJ-N8.5: `Ejemplos/05-SDD/EJ-N8.5-Constitucion/SALIDA.md`.



<a id="t-n8-2-2"></a>
### T-N8.2.2 Specify

Paso: SK-2 · Marca PPS: sin fuente en el Plan (ruta C: esencial) · Escenarios: E1 · Ejemplos: EJ-N8.6 (AC), EJ-N8.16 (Ext)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la frase que pide una funcionalidad, a leer la spec que devuelve `/speckit.specify` sección por sección, y a encontrar lo que el agente supuso sin preguntar. También, por qué las pruebas se piden acá.

**Qué se necesita.** La constitución del proyecto ([T-N8.2.1](#t-n8-2-1)) y la frase de la funcionalidad. En el caso, la frase la da la historia HC-2 de `Caso-De-Estudio.md`.

La spec es el centro del método: dice qué debe hacer la funcionalidad y por qué, y todo lo que sigue (el plan, las tareas, el código y las pruebas) se contrasta con ella. Spec Kit la escribe a partir de una frase, con una plantilla de secciones fijas: historias con prioridad, escenarios «dado, cuando, entonces», requisitos, criterios de éxito y supuestos. El agente llena lo que la frase no dice, y ahí está el riesgo: lo supuesto se lee igual que lo decidido. Esta sección muestra la misma funcionalidad pedida de dos maneras, con una frase completa y con un pedido suelto, y lo que el agente supuso en cada caso.

#### 2. Definición

**¿Qué debe hacer el sistema, y por qué, sin decir cómo?**

**Respuesta: lo dice la spec de la funcionalidad, el archivo `specs/NNN-nombre/spec.md`, que escribe `/speckit.specify` (especificar) a partir de una frase.**

Resuelve que el comportamiento quede escrito antes del diseño y en palabras de quien lo pide. La referencia de Spec Kit: «Focus on the **what** and **why** — the user-facing behavior and goals — not the tech stack, which belongs in `/speckit.plan`» (el qué y el porqué, lo que ve el usuario; el stack va en el plan). El comando agrega para quién se escribe: «Written for business stakeholders, not developers». La plantilla tiene cuatro bloques, tres de ellos obligatorios: «User Scenarios & Testing», con historias priorizadas (P1, P2…), cada una con su prueba independiente («Independent Test») y sus escenarios de aceptación, más los casos borde; «Requirements», con los `FR-###` y las entidades; «Success Criteria», con los `SC-###`, medibles; y «Assumptions», los supuestos. Está copiada y comentada en `Plantilla-Spec.md` (parte 7). **Qué no es:**
- **Diseño.** Las tablas, las capas y los paquetes son del plan ([T-N8.3.1](#t-n8-3-1)).
- **El pedido suelto.** «Agregá el alta de tramos» produce una spec, pero el agente inventa casi todo (parte 4).
- **La historia de usuario de la línea tradicional.** En B, la historia con sus criterios la escribe la persona y la refina el equipo (guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3)). Acá el agente escribe la spec desde una frase y la persona la revisa. La equivalencia entre las dos es una analogía, en la tabla B ↔ C de [T-N8.1.1](#t-n8-1-1).
- **Una sección «fuera de alcance».** La plantilla no la trae: lo que queda afuera va en los supuestos.
- **Un requisito suelto.** Un `FR-###` dice una sola capacidad; la spec las reúne con las historias, los escenarios, los criterios de éxito y los supuestos de la funcionalidad.

Dos términos de apoyo. Un **criterio de aceptación** es una condición que la funcionalidad tiene que cumplir para darse por hecha; en la spec se escribe como escenario «dado (*Given*) una situación, cuando (*When*) pasa algo, entonces (*Then*) se ve un resultado». Un **requisito funcional** es una capacidad que el sistema DEBE tener, dicha sin tecnología; en la spec lleva un id, `FR-001`, `FR-002`…

**Si la frase no dice algo, ¿qué hace el agente con ese hueco?**

**Respuesta: lo completa con una suposición, y sólo marca `[NEEDS CLARIFICATION]`, tres veces como máximo, lo que cambia mucho el alcance o la experiencia, admite varias lecturas y no tiene un valor por defecto razonable.**

Resuelve que la spec salga completa aunque la frase sea corta. Las instrucciones del comando dicen: «Make informed guesses based on context and industry standards» (completar con suposiciones razonables, según el contexto y la práctica habitual). Marca sólo si se cumplen las tres condiciones juntas: «The choice significantly impacts feature scope or user experience», «Multiple reasonable interpretations exist with different implications» y «No reasonable default exists» (la decisión cambia mucho el alcance o la experiencia; hay varias lecturas razonables, con consecuencias distintas; no hay un valor por defecto razonable). Y pone un tope: «LIMIT: Maximum 3 [NEEDS CLARIFICATION] markers total». La seguridad entra después, en el orden con que elige qué marcar: «scope > security/privacy > user experience > technical details». El costo es que una suposición queda escrita como si fuera una decisión. En EJ-N8.6, con la frase completa, el agente no marcó nada y supuso cuatro reglas que no salen del caso; la lista de control de la spec las dio por buenas. **Qué no es:**
- **Una pregunta a la persona.** Preguntar es clarify ([T-N8.2.3](#t-n8-2-3)). Specify sólo pregunta si dejó marcas.
- **La lista de control de la spec** (`checklists/requirements.md`). La escribe el mismo comando y revisa la forma (que no haya detalles de implementación, que los criterios se puedan medir), no si los datos coinciden con los del caso.

**Si el ciclo no tiene un paso para las pruebas, ¿dónde se piden?**

**Respuesta: en la frase de la funcionalidad, para que la spec las vuelva requisitos; si no, como TDD al pedir las tareas.**

Resuelve que las pruebas existan después. La plantilla de tareas de Spec Kit avisa: «Tests are OPTIONAL - only include them if explicitly requested in the feature specification» (las pruebas son opcionales: sólo entran si la spec las pide). El comando de tareas suma una sola salida más: «Only generate test tasks if explicitly requested in the feature specification or if user requests TDD approach» (o si la persona pide trabajar con TDD, primero la prueba, al correrlo). Esta guía las pide en la frase, para que queden escritas en la spec, con su criterio. En EJ-N8.6 la frase las pide, y la spec las convierte en cuatro requisitos, `FR-013` a `FR-016`. Con el pedido suelto, sobre el mismo repositorio y con la misma constitución, que tiene un principio de pruebas, la spec no pidió ninguna. Si esa constitución alcanza para que después aparezcan tareas de prueba queda SIN VERIFICAR: haría falta planificar y pedir las tareas (SK-4 a SK-6) sobre la spec del pedido suelto. **Qué no es:**
- **Converge.** No corre pruebas: contrasta el código con la spec, el plan y las tareas ([T-N8.4.4](#t-n8-4-4)).
- **Decir con qué se construye.** Pedir pruebas contra la base real nombra una tecnología. En EJ-N8.6 el agente lo dejó anotado como excepción en la lista de control: «FR-015 nombra PostgreSQL con PostGIS porque quien pidió la funcionalidad lo exige explícitamente para las pruebas de integración y la constitución (principios V y VI) lo fija».

El artefacto que deja esta sección es `spec.md`. La pregunta siguiente lo usa: qué quedó sin decidir en esa spec antes de planificar ([T-N8.2.3](#t-n8-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La spec del alta de tramo: tres historias, veinte criterios con su clase de prueba y dieciséis requisitos, cuatro de ellos de pruebas (EJ-N8.6). Su historia P1 es la que usa la prueba de punta a punta de [U-N8.4](#u-n8-4) | C1: en B, la historia HC-2 con sus criterios (abajo). C4: la superficie entra como requisito y su catálogo sale del caso; el agente supuso cinco valores (asfalto, hormigón, adoquín, ripio y tierra), y el catálogo del caso tiene dos, `Pavimentada` y `NoPavimentada` |
| E2 | No aplica en este capítulo: el bacheo cambia la spec por la vuelta de [T-N8.4.2](#t-n8-4-2) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En B, la historia HC-2 la escribe una persona, con sus criterios, y el equipo la refina antes de elegirla. En C, una frase con esa historia entra a `/speckit.specify`, y la spec que sale trae además requisitos, criterios de éxito y supuestos, que la persona revisa contra la hoja de requisitos del caso.

#### 4. Ejemplos concretos

**EJ-N8.16 (Ext).** Demuestra la forma de la spec. Precondiciones: ninguna; se lee. Resultado esperado: las secciones obligatorias y opcionales de la plantilla. Dónde: `templates/spec-template.md` de Spec Kit, en https://github.com/github/spec-kit/blob/v1.4.9/templates/spec-template.md; copiada y comentada en `Plantilla-Spec.md` de esta guía.

**EJ-N8.6 (AC).** Demuestra la spec del alta de tramo escrita desde una frase que pide las pruebas, y al lado, la misma funcionalidad pedida con un pedido suelto. Precondiciones: el repositorio de EJ-N8.5, con la constitución. Resultado esperado: `specs/001-alta-tramo/spec.md` y su lista de control, `checklists/requirements.md`. Dónde: `Ejemplos/05-SDD/EJ-N8.6-Spec-E1/`; la versión mala, en `version-mala/001-alta-tramos/`; las dos sesiones, en `SALIDA.md`. El entorno es el de EJ-N8.5 ([T-N8.2.1](#t-n8-2-1)).

**La frase**, que escribe el lector, en el chat del agente. Es la historia HC-2 del caso, dicha con otras palabras para la acción, más el pedido de las pruebas:

```text
/speckit-specify Como persona de carga, quiero dar de alta un tramo de una ruta con su código, su superficie y sus progresivas, para que quede en la red y se pueda consultar; cada criterio de aceptación tiene que quedar cubierto por una prueba automatizada que se pueda correr (unitaria para las reglas del tramo, y de integración contra PostgreSQL con PostGIS real para lo que se guarda), y la spec tiene que pedir esas pruebas.
```

**El pedido suelto**, en una copia del mismo repositorio:

```text
/speckit-specify Agregá el alta de tramos.
```

Un tramo de la spec que salió de la frase (entera, en la carpeta del ejemplo):

```markdown
### User Story 1 - Dar de alta un tramo válido (Priority: P1)
...
**Independent Test**: se da de alta un tramo con datos válidos y se verifica que queda guardado
con los mismos datos, con fecha y autor asignados por el sistema.

**Acceptance Scenarios**:

1. **CA-1.1** [U][I] — **Dado** que no existe en la red ningún tramo con el código `RN3-T001`,
   **cuando** la persona de carga da de alta el tramo `RN3-T001` de la ruta `RN 3`, con
   superficie «asfalto», progresiva inicial 12,350 km y progresiva final 18,900 km, **entonces**
   el alta se acepta y el tramo queda guardado en la red con exactamente esos datos.
...
- **FR-013**: Cada criterio de aceptación de esta especificación (`CA-1.1` a `CA-3.4`) DEBE
  quedar cubierto por al menos una prueba automatizada que se pueda ejecutar con un único
  comando, y cada prueba DEBE nombrar el criterio que cubre para poder trazarla.
```

Las dos specs, medidas con `wc -c` y `grep -c` (`SALIDA.md`, §3):

| | Frase con las pruebas | Pedido suelto |
| --- | --- | --- |
| Tamaño | 14.206 bytes | 10.022 bytes |
| Escenarios «dado, cuando, entonces» | 20, de `CA-1.1` a `CA-3.4`, cada uno marcado `[U]` (unitaria) o `[I]` (integración) | 11 |
| Requisitos `FR-…` | 16 | 13 |
| Requisitos de pruebas | `FR-013` a `FR-016` | ninguno |
| `[NEEDS CLARIFICATION]` | 0 | 3 |

**Lo que se ve:**
- Las pruebas están porque la frase las pidió. Con el pedido suelto no hay ningún requisito de pruebas.
- Con el pedido suelto, el agente inventó los datos del tramo (un trazado como línea, una denominación, observaciones) y dejó tres marcas `[NEEDS CLARIFICATION]`, con preguntas de opciones.
- Con la frase, el agente no preguntó nada: listó seis decisiones en su informe como «Decisiones que tomé por mi cuenta». Cuatro son reglas que no salen de la hoja de requisitos del caso: tres la contradicen y la cuarta agrega una regla que el caso no trae:

| Lo que supuso el agente | Lo que dice el caso (HC-2, el diccionario y el catálogo) |
| --- | --- |
| Código de 1 a 20 caracteres: letras, dígitos y guion | Exactamente 10: los 6 de la ruta y 4 dígitos de orden |
| La ruta, un texto que se carga con el tramo (`RN 3`) | Los 6 primeros caracteres del código, y la ruta tiene que existir |
| Cinco superficies | Dos: `Pavimentada` y `NoPavimentada` |
| Tramos de la misma ruta sin superponerse | El caso no trae esa regla; en EJ-N8.7, la respuesta del practicante es que no se controla en esta versión |

- La lista de control de la spec dio 16 de 16 igual, y anotó una sola excepción: PostGIS en `FR-015`.
- La spec dice `Feature Branch: 001-alta-tramo`, pero no se creó ninguna rama: en Spec Kit 1.4.9 la rama la crea una extensión que no se instaló («Branch creation is handled by the `before_specify` hook (git extension)»). La carpeta y `.specify/feature.json`, que apunta a ella, las crea el comando igual.
- Los títulos de la plantilla quedaron en inglés y el contenido, en español, como la frase y la constitución.

#### 5. Preguntas guía

- Vas a especificar la consulta de tramos (HC-3). ¿Qué le agregás a la frase de la historia para que la spec pida las pruebas?
  *Pista:* el tercer bloque de la parte 2, y la frase de EJ-N8.6 en la parte 4.
- Recibiste una spec con cero marcas `[NEEDS CLARIFICATION]` y la lista de control en 16 de 16. ¿Ya la podés planificar? ¿Qué revisás antes?
  *Pista:* el segundo bloque de la parte 2 y la tabla «Lo que supuso el agente», en la parte 4.
- Un compañero escribió en un requisito «el alta se guarda con Entity Framework en la tabla `tramos`». ¿Qué está mal, y a qué paso lo mandás?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2.
- ¿Dónde anotás que el alta desde QGIS queda fuera de esta funcionalidad?
  *Pista:* el último «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? A un cambio chico que no cambia el comportamiento, como un texto o un nombre interno: ahí una spec sobra. Spec Kit dice que un cambio chico puede quedar en un issue y un PR; qué son y cómo decidirlo es tema de [T-N8.0.3](#t-n8-0-3).
  *Pista:* la cita de `agentic-sdlc.md` en [T-N8.0.3](#t-n8-0-3).

#### 6. Criterios de calidad

Los dos primeros pares salen de EJ-N8.6; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «Agregá el alta de tramos.» | Rol, acción, para qué y las pruebas pedidas, en una frase (la de EJ-N8.6) |
| Una spec sin ningún requisito de pruebas | `FR-013` a `FR-016`: cada criterio con su prueba, de qué clase y que falle bloquea la integración |
| «El sistema guarda el tramo en la tabla `tramos` con EF Core» | «El sistema DEBE permitir a una persona de carga autenticada dar de alta un tramo…» |
| Escenarios sin datos («cuando el código es inválido, falla») | Escenario con dato de partida, acción y resultado que se puede ver (`CA-1.1`) |
| Los supuestos del agente aceptados porque la lista de control da verde | Cada dato comparado con la hoja de requisitos; lo que no coincide, a clarify |
| «Fuera de alcance» como sección inventada | Lo que queda afuera, en «Assumptions» |

**Antipatrones.** Pedir la funcionalidad con un verbo y un sustantivo; dejar que la spec nombre tablas, clases o paquetes; olvidar las pruebas y esperar que aparezcan después; tomar la lista de control como aprobación; repetir en la spec lo que ya fija la constitución.

**Puntos clave.**
- La spec dice el qué y el porqué; el cómo va al plan.
- El agente completa lo que la frase no dice: lo supuesto hay que buscarlo.
- Las pruebas se piden en la frase, o como TDD al pedir las tareas; si nadie las pide, no aparecen.
- La lista de control revisa la forma, no los datos del caso.

#### 7. Anexo

La plantilla es un archivo de la guía: `Plantilla-Spec.md` trae `templates/spec-template.md` de Spec Kit `v1.4.9` copiada sin cambios, con la licencia MIT de GitHub al pie, la pregunta que completa cada sección y lo que esa sección dice en la spec del alta de tramo. Lo esencial, para revisar una spec:

| Sección | Pregunta que la completa |
| --- | --- |
| Historia (`User Story n`, con prioridad) | ¿Qué recorrido de un usuario entrega valor por sí solo, y cuál importa más? |
| `Independent Test` | ¿Cómo se prueba esta historia sola? |
| `Acceptance Scenarios` | ¿Qué dato, qué acción y qué resultado se puede ver? Uno por regla |
| `Functional Requirements` | ¿Qué capacidad DEBE tener el sistema, sin tecnología? |
| `Success Criteria` | ¿Cómo se mide que la funcionalidad sirve? |
| `Assumptions` | ¿Qué se dio por supuesto, y qué queda afuera? |

**Lista de verificación.**
- [ ] La frase trae rol, acción, para qué y las pruebas pedidas.
- [ ] Cada historia tiene prioridad, su prueba independiente y sus escenarios.
- [ ] Ningún requisito nombra lenguaje, marco ni estructura de código, salvo una excepción anotada.
- [ ] Están los requisitos de pruebas.
- [ ] Cada dato del caso coincide con la hoja de requisitos, o está anotado para clarify.
- [ ] Lo que queda afuera está en los supuestos.

**Fuentes.** Las de [T-N8.2.1](#t-n8-2-1), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `templates/spec-template.md` (EJ-N8.16), `docs/reference/agentic-sdd.md` (línea 53), `templates/commands/specify.md` (líneas 127-133, 282 y 288), `templates/tasks-template.md` (línea 12) y `templates/commands/tasks.md` (línea 148). EJ-N8.6: `Ejemplos/05-SDD/EJ-N8.6-Spec-E1/SALIDA.md`. La plantilla comentada: `Guias/05-Desarrollo-Con-SDD/Plantilla-Spec.md`. El caso: `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-2.



<a id="t-n8-2-3"></a>
### T-N8.2.3 Clarify

Paso: SK-3 (opcional) · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1 · Ejemplos: EJ-N8.7 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A correr `/speckit.clarify` sobre una spec, a responder sus preguntas con la hoja de requisitos a mano, y a leer su informe: qué cambió, qué quedó pendiente y si hace falta otra vuelta antes del plan.

**Qué se necesita.** La spec de la funcionalidad ([T-N8.2.2](#t-n8-2-2)) y lo que el caso dice de ella: en E1, la historia HC-2, el diccionario del tramo, el catálogo de superficie y la matriz de permisos de `Caso-De-Estudio.md`.

La spec del alta de tramo salió completa y con la lista de control en verde, y aun así tenía cuatro reglas que no salen del caso. Clarify es el paso que cierra lo que quedó sin decidir: el agente relee la spec, elige hasta cinco preguntas sobre lo que encuentra incompleto, te las hace de a una y escribe cada respuesta en la misma spec. Una regla que el agente escribió con firmeza puede no parecerle una duda: la corrección la trae la persona, con la hoja de requisitos. Es opcional, pero conviene correrlo antes del plan: diseñar sobre una regla equivocada obliga a rehacer el diseño. Cinco preguntas no siempre alcanzan, y el informe dice qué quedó afuera.

#### 2. Definición

**¿Qué quedó sin decidir en la spec, y quién lo detecta antes de construir?**

**Respuesta: lo detecta clarify (aclarar), `/speckit.clarify`: el agente revisa la spec, hace hasta cinco preguntas, la persona responde y cada respuesta queda escrita en la spec.**

Resuelve que las dudas se cierren cuando cambiar una regla cuesta una línea de texto y no un diseño. La descripción del comando: «Identify underspecified areas in the current feature spec by asking up to 5 highly targeted clarification questions and encoding answers back into the spec» (encontrar lo que la spec deja sin precisar, con hasta cinco preguntas puntuales, y escribir las respuestas en la spec). Las respuestas quedan en una sección nueva, `## Clarifications`, con una subsección por sesión, `### Session AAAA-MM-DD`, y además corrigen las historias, los requisitos y los supuestos que tocan.

Qué pregunta, lo decide la revisión que hace el comando: clasifica cada categoría (alcance, datos, errores, seguridad…) como «Clear / Partial / Missing», y saca las preguntas sólo de las que quedan «Partial or Missing». Una regla que la spec dice con firmeza, aunque sea un supuesto equivocado, puede quedar como resuelta. En EJ-N8.7 las cuatro reglas supuestas se corrigieron porque la persona trajo las respuestas de la hoja de requisitos y la consigna pedía tratar como pregunta todo supuesto que las contradijera. Si clarify las habría preguntado sin esa consigna queda SIN VERIFICAR. **Qué no es:**
- **Revisar el código.** Todavía no hay código: clarify trabaja sobre la spec.
- **Las marcas de specify.** `[NEEDS CLARIFICATION]` también señala lo que falta decidir, pero lo pone specify mientras escribe, tres veces como máximo, y no pregunta ([T-N8.2.2](#t-n8-2-2)). Clarify revisa la spec ya escrita, haya marcas o no, y pregunta.
- **Checklist ni analyze.** Checklist (SK-5) revisa si los requisitos están bien escritos, y analyze (SK-7), si la spec, el plan y las tareas dicen lo mismo; los dos corren más adelante ([T-N8.3.4](#t-n8-3-4)). La lista de control que deja specify, `checklists/requirements.md`, es otra: viene con la spec y clarify la vuelve a evaluar.
- **Que el agente decida.** El agente elige qué preguntar y propone opciones; la respuesta es de la persona. En EJ-N8.7, lo que las respuestas no contestaban el agente lo dejó pendiente, como le pedía la consigna.

**Se terminaron las preguntas y todavía hay dudas: ¿qué hacés antes de planificar?**

**Respuesta: otra vuelta de clarify, enfocada en lo que quedó pendiente; o llevás la duda al plan sabiendo que sube el riesgo de rehacer.**

Resuelve que el límite de cinco preguntas no deje dudas escondidas. La referencia de Spec Kit lo prevé: «Run it as many times as needed before planning, each time tackling a different area» (correrlo las veces que haga falta antes del plan, cada vez sobre un área distinta), y admite un foco como argumento: `/speckit.clarify Focus on…`. El comando avisa qué pasa si se saltea: «If the user explicitly states they are skipping clarification (e.g., exploratory spike), you may proceed, but must warn that downstream rework risk increases» (se puede seguir, pero con la advertencia de que aumenta el riesgo de rehacer). **Qué no es:** esperar a que la lista de control dé verde. En EJ-N8.7 la lista bajó de 16 a 13 ítems aprobados después de aclarar, y las reglas del caso quedaron corregidas. Los tres ítems que bajaron piden dos decisiones distintas: los pendientes, otra vuelta; los códigos de respuesta que entraron a la spec, una decisión de la persona (parte 4).

El artefacto que deja esta sección es la spec corregida, con su sección `## Clarifications`. La usa el plan, que agrega la tecnología ([T-N8.3.1](#t-n8-3-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Corrige las cuatro reglas que el agente había supuesto en el alta de tramo, y suma los permisos y las respuestas de la API (EJ-N8.7) | C1: en B no aplica (abajo). C4: la superficie queda como el catálogo, `Pavimentada` o `NoPavimentada`, comparada tal como está escrita |
| E2 | No aplica en este capítulo: el cambio del bacheo entra por la spec en [U-N8.4](#u-n8-4) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. Este tema no tiene versión B: en la línea tradicional no hay un agente que interrogue la historia. La tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) pone clarify junto al refinamiento de la guía 3, como analogía: los dos cierran dudas antes de construir, pero en el refinamiento pregunta el equipo.

#### 4. Ejemplos concretos

**EJ-N8.7 (AC).** Demuestra clarify sobre la spec de EJ-N8.6, con las respuestas del practicante escritas antes de la sesión. Precondiciones: el repositorio de EJ-N8.6 y el archivo de respuestas. Resultado esperado: la spec con su sección `## Clarifications`, las historias y los requisitos corregidos, y un informe de lo que quedó pendiente. Dónde: `Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/`; la spec aclarada, en `specs/001-alta-tramo/spec.md`; la sesión, en `SALIDA.md`. El entorno es el de EJ-N8.5 ([T-N8.2.1](#t-n8-2-1)).

**Cómo se corre.** En una sesión interactiva, el lector escribe en el chat del agente:

```text
/speckit-clarify
```

y contesta cada pregunta cuando aparece. La corrida del ejemplo fue sin interfaz interactiva, así que las respuestas se escribieron antes, sin ver las preguntas, a partir de la hoja de requisitos del caso, y se le pasaron al agente. Las respuestas, que son lo que escribe el lector (`respuestas-clarify.md`, ILUSTRATIVO):

```markdown
# Respuestas del practicante para clarify (ILUSTRATIVO)

Escritas antes de correr /speckit-clarify, sin ver sus preguntas. Salen de la hoja de requisitos del caso (la historia del alta del tramo, el diccionario v1, el catálogo de superficie y la matriz de permisos). Los datos son inventados.

1. **Código del tramo.** Exactamente 10 caracteres: los 6 primeros son el código de su ruta y los 4 últimos, dígitos de orden. El código de ruta es `RN`, `RH` o `RI` seguido de cuatro dígitos. Antes de validar se quitan los espacios del principio y del final y se pasa a mayúsculas (`rn99990040` se acepta y se guarda `RN99990040`). Ejemplo válido: `RN99990040`; inválidos: `RX12`, `RN9999004` (9 caracteres).
2. **La ruta.** No se carga aparte: son los 6 primeros caracteres del código, y tiene que existir. Si no existe (por ejemplo, `RN12340010`), el alta se rechaza como una regla más, igual que el código repetido.
3. **Código repetido.** No se puede repetir en todo el sistema. Si ya existe, el alta se rechaza y el mensaje dice que el código ya existe.
4. **Superficie.** Un valor del catálogo: `Pavimentada` o `NoPavimentada`, con esa palabra exacta (sin pasarla a mayúsculas ni recortarla). Otro valor se rechaza sin guardar nada.
5. **Progresivas.** En kilómetros, con hasta tres decimales (resolución de un metro). La de origen no puede ser negativa; la de destino tiene que ser mayor que la de origen (igual o menor se rechaza). La longitud no se carga: es destino menos origen.
6. **Que se superpongan tramos de la misma ruta** no se controla en esta versión.
7. **Quién puede.** Sólo el usuario de carga. Uno de consulta recibe «sin permiso» (403) y uno sin identificar, «no identificado» (401). El panel pasa por la API, así que vale igual para los dos.
8. **Respuestas de la API.** Alta correcta: 201. Pedido mal formado o sin un dato obligatorio: 400. Una regla del alta que no se cumple (código repetido, ruta que no existe, progresivas): 422. En ningún rechazo se guarda nada.
9. **Fecha y autor.** Los pone el servidor al guardar: la fecha y hora, y el nombre de la cuenta que hizo el alta. Nunca salen del cuerpo del pedido.
10. **Qué se ve después del alta.** El tramo se puede consultar con su código, ruta, superficie, progresivas y longitud.
11. **Fuera de alcance.** Geometría, baja, modificación, bacheos y el alta desde QGIS.
12. **Pruebas.** Una o más pruebas por criterio de aceptación: unitarias para las reglas del tramo y del alta, y de integración contra PostgreSQL con PostGIS real para lo que se guarda (código único, ruta que existe). Cada prueba nombra el criterio que cubre.
```

La consigna de la corrida fue el comando, una instrucción para usar ese texto y el texto entre dos líneas `---`. La instrucción, literal: «Sin interfaz interactiva: no puedo contestarte en vivo. Las respuestas del practicante, escritas antes de esta sesión, están abajo, entre las líneas «---». Para cada pregunta que te hagas, tomá la respuesta de ese texto y registrala en la spec como pide el comando. Si un supuesto de la spec contradice esas respuestas, tratalo como una pregunta más y aplicá la respuesta. Si una pregunta no tiene respuesta en el texto, no la contestes vos: dejala como pendiente en el informe final.»

Lo que agregó clarify a la spec, literal:

```markdown
## Clarifications

### Session 2026-12-09

- Q: ¿Qué formato tiene el código del tramo y cómo se relaciona con la ruta a la que pertenece? → A: Exactamente 10 caracteres: los 6 primeros son el código de la ruta (`RN`, `RH` o `RI` seguido de cuatro dígitos) y los 4 últimos, dígitos de orden. Antes de validar se quitan los espacios del principio y del final y se pasa a mayúsculas. La ruta no se carga aparte: se toma del código y tiene que existir; si no existe, el alta se rechaza como una regla más, igual que el código repetido.
- Q: ¿Qué valores de superficie se admiten y cómo se comparan con lo que se carga? → A: Sólo `Pavimentada` o `NoPavimentada`, con esa palabra exacta (sin pasarla a mayúsculas ni recortarla); cualquier otro valor se rechaza sin guardar nada.
- Q: ¿Se controla que dos tramos de la misma ruta superpongan sus progresivas? → A: No, en esta versión no se controla.
- Q: ¿Quién puede dar de alta un tramo y qué recibe quien no puede? → A: Sólo el usuario de carga. Un usuario de consulta recibe «sin permiso» (403) y uno sin identificar, «no identificado» (401). El panel pasa por la API, así que vale igual para los dos.
- Q: ¿Qué respuesta devuelve la API según el resultado del alta? → A: Alta correcta: 201. Pedido mal formado o sin un dato obligatorio: 400. Una regla del alta que no se cumple (código repetido, ruta que no existe, progresivas): 422. En ningún rechazo se guarda nada.
```

Para ver todo lo que cambió, en el repositorio de trabajo del ejemplo, donde la spec de SK-2 y la aclarada quedaron cada una en su commit (las órdenes, en `SALIDA.md`, §3; la salida se comprobó el 9/12/2026 en un repositorio nuevo con los dos árboles):

```bash
git diff --stat HEAD~1 HEAD
```

```text
 specs/001-alta-tramo/checklists/requirements.md |   6 +-
 specs/001-alta-tramo/spec.md                    | 194 +++++++++++++-----------
 2 files changed, 108 insertions(+), 92 deletions(-)
```

Si no hiciste un commit después de cada paso, comparás las dos carpetas de los ejemplos, desde la de EJ-N8.7 (la orden de su `README.md`):

```bash
diff -u ../EJ-N8.6-Spec-E1/specs/001-alta-tramo/spec.md specs/001-alta-tramo/spec.md
```

**Lo que se ve** (el informe entero del agente, en `SALIDA.md`, §2):
- Las cinco preguntas cubren las cuatro reglas que el agente había supuesto en SK-2, más los permisos y las respuestas de la API. Las cuatro reglas cayeron porque las respuestas venían de la hoja y la consigna pedía tratar como pregunta cada supuesto que las contradijera (el párrafo «Qué pregunta, lo decide…», en la parte 2). El agente dijo que las respuestas 3, 9 y 12 ya coincidían con la spec y no hizo falta preguntarlas.
- Además de la sección nueva, cambió requisitos: entre otros, `FR-002` (el código, ahora de diez caracteres), `FR-004` (la ruta sale del código y tiene que existir), `FR-005` (el catálogo) y `FR-007` (la superposición no se controla); y sumó `FR-017` (permisos) y `FR-018` (201, 400 y 422). El cambio llegó a los requisitos de pruebas: `FR-014` y `FR-015` ya no nombran la superposición. Para la lista entera, la comparación de arriba.
- El informe deja tres pendientes que las respuestas no resuelven: si un código mal formado o una superficie fuera del catálogo devuelven 400 o 422; qué se devuelve cuando un pedido tiene problemas de las dos clases; y si la consulta por ruta entra en esta funcionalidad. Señala una diferencia con la respuesta 10 (qué muestra la consulta) y la respuesta 11 sin cargar entera: faltan los bacheos y el alta desde QGIS en lo que queda afuera. Los tres se resuelven según el caso, con la frontera de [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) (guía 2): lo que no cumple la forma del contrato es 400, y lo que viola una regla del alta es 422. En la cadena los resolvió una segunda vuelta de clarify, con respuestas sacadas de la hoja: la superficie fuera del catálogo es 400, porque la valida el contrato; el código con formato inválido es 422, porque su formato es una regla del dominio; con problemas de las dos clases, primero la forma; y la consulta entra (EJ-N8.8, `SALIDA.md`, §1).
- La lista de control pasó de 16 a 13 ítems aprobados, y el agente dijo por qué. Desmarcó dos ítems de detalles de implementación, «No implementation details (languages, frameworks, APIs)» y «No implementation details leak into specification», porque la spec ahora nombra los códigos 201, 400, 401, 403 y 422: «Lo pediste vos, pero la nota de excepción del checklist sólo cubre PostGIS». El tercero, «Requirements are testable and unambiguous», por los pendientes. Los dos primeros piden una decisión de la persona: anotar la excepción, como la de PostGIS, o llevar los códigos al contrato de la API, que es diseño y lo escribe el plan ([T-N8.3.1](#t-n8-3-1); criterio de esta guía, con la referencia: el stack «belongs in `/speckit.plan`»).
- El agente cierra recomendando otra vuelta de clarify antes del plan. Es lo que pide la referencia (segundo bloque de la parte 2).

#### 5. Preguntas guía

- Clarify te pregunta si dos tramos de la misma ruta pueden superponerse. ¿Dónde buscás la respuesta antes de contestar?
  *Pista:* el «Qué se necesita» de la parte 1; en el caso, el diccionario del tramo.
- Después de clarify, la lista de control de la spec bajó de 16 a 13. ¿Qué ítems bajaron, y qué decisión pide cada uno?
  *Pista:* el cuarto punto de «Lo que se ve», en la parte 4, y el «qué no es» del segundo bloque de la parte 2.
- El informe dice que un código mal formado no tiene definido si responde 400 o 422. ¿Dónde está la respuesta, qué corrés y con qué argumento?
  *Pista:* en el caso, el párrafo de estado de HC-2 y la columna «Dónde se valida» del diccionario del tramo (§4.3); para la orden, la cita de la referencia en el segundo bloque de la parte 2.
- ¿En qué se diferencia lo que hace clarify de lo que hará analyze más adelante?
  *Pista:* el segundo «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando la spec no tiene nada sin decidir que cambie el plan; el paso es opcional. Si se saltea con dudas, el propio comando advierte que sube el riesgo de rehacer.
  *Pista:* la cita de `clarify.md` en el segundo bloque de la parte 2.

#### 6. Criterios de calidad

Los pares sin fuente son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Contestar de memoria | Contestar con la hoja de requisitos a mano (en E1, HC-2, el diccionario, el catálogo y la matriz de permisos) |
| Dejar que el agente elija la respuesta que propone | Elegir la opción, o escribir otra, y que quede en `## Clarifications` |
| Pasar al plan con pendientes en el informe | Otra vuelta de clarify enfocada en lo pendiente, o la decisión escrita en la spec |
| Leer sólo la sección `## Clarifications` | Revisar también los requisitos y escenarios que clarify cambió (`git diff`) |
| Tomar la lista de control en verde como fin | Leer el informe: pendientes, diferencias y respuestas sin cargar |

**Antipatrones.** Saltear clarify porque la spec «no tiene marcas»; contestar sin la hoja de requisitos; pedirle al agente que decida él lo que falta; correr el plan con el informe sin leer.

**Puntos clave.**
- Clarify pregunta por lo que encuentra incompleto en la spec; lo que el agente supuso con firmeza lo corrige la persona, con la hoja de requisitos.
- Hasta cinco preguntas por vuelta; se corre las veces que haga falta antes del plan.
- Las respuestas quedan en la spec, con fecha, y corrigen lo que tocan.
- La persona responde; el agente pregunta y escribe.

#### 7. Anexo

Clarify no tiene plantilla propia: escribe en la spec. Lo que deja, con la pregunta que completa cada parte:

| Parte | Pregunta que la completa | En EJ-N8.7 |
| --- | --- | --- |
| `## Clarifications` | ¿Hubo preguntas sobre esta spec? | Una sección, después del encabezado |
| `### Session AAAA-MM-DD` | ¿Cuándo se respondieron? | `Session 2026-12-09` |
| `- Q: … → A: …` | ¿Qué se preguntó y qué se respondió? Una línea por respuesta | Cinco |
| Los cambios en historias, requisitos y supuestos | ¿Qué partes de la spec contradecían la respuesta? | Nueve requisitos cambiados, de `FR-001` a `FR-015`, entre ellos dos de pruebas (`FR-014` y `FR-015`); `FR-017` y `FR-018`, nuevos |

Para una corrida sin interfaz interactiva, como la del ejemplo, la hoja de respuestas se escribe antes, una respuesta por tema del caso, con el formato de `respuestas-clarify.md`: tema en negrita, la regla y un ejemplo válido y uno inválido (criterio de esta guía).

**Lista de verificación.**
- [ ] Cada respuesta salió de la hoja de requisitos, no de lo que propuso el agente.
- [ ] `## Clarifications` tiene una línea por respuesta, con la fecha de la sesión.
- [ ] Los requisitos y escenarios que contradecían una respuesta están corregidos.
- [ ] El informe no deja pendientes, o hay otra vuelta de clarify para ellos.
- [ ] Lo que queda afuera está completo en los supuestos.

**Fuentes.** Las de [T-N8.2.1](#t-n8-2-1), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `templates/commands/clarify.md` (líneas 2, 60, 73, 125, 130, 141 y 185-186) y `docs/reference/agentic-sdd.md` (líneas 53, 55, 63 y 66). EJ-N8.7: `Ejemplos/05-SDD/EJ-N8.7-Clarify-E1/SALIDA.md` y `respuestas-clarify.md`. El caso: `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-2.

<a id="u-n8-3"></a>
## U-N8.3 Del plan al código sobre Clean

Marca PPS: sin fuente en el Plan

**Qué es.** La spec del alta de tramo ya dice qué tiene que hacer el sistema, y clarify dejó a la vista lo que faltaba decidir ([U-N8.2](#u-n8-2)). Este capítulo la lleva hasta el código, en las capas del esqueleto de la guía 1: el plan dice con qué y cómo se construye, las tareas dicen en qué orden, dos revisiones opcionales controlan los artefactos antes de escribir una línea, y el agente implementa. Con implement termina la parte 1 de la guía, el diseño; la parte 2, las pruebas, empieza en converge ([U-N8.4](#u-n8-4)).

**Para quién.** El practicante de cualquiera de los tres perfiles que tiene la spec aclarada del alta de tramo y va a construirla con un agente de código. Es el escenario E1 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «alta de un tramo con superficie y consulta de sólo lectura», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). El escenario E2, el alta de un bacheo sobre un tramo existente, es la funcionalidad siguiente: recorre los mismos pasos sobre el código que deja E1.

**Qué deja.** Derivás `plan.md` y `tasks.md` desde la spec con `/speckit.plan` y `/speckit.tasks`, revisás el orden por capa, revisás los artefactos antes de implementar con `/speckit.checklist` y `/speckit.analyze`, e implementás con `/speckit.implement`. Se comprueba con la prueba de identificación (la pregunta de cada sección, con el término tapado) y con los puntos 2 y 3 de la definición de terminado del Plan de Trabajo: la regla está en la capa de aplicación con pruebas unitarias, y está expuesta en la API, con su prueba de integración contra PostGIS antes de construir la pantalla.

**Qué hay que saber antes.**
- [U-N8.2](#u-n8-2) (esta guía): la constitución del proyecto y la spec del alta de tramo, aclarada con clarify. Los pasos del ciclo van numerados de SK-0 a SK-9, como en [T-N8.1.3](#t-n8-1-3).
- [U-N1.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4), [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) y [U-N1.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-6) (guía 1): las capas Domain y Application, y la estructura física del esqueleto, donde el plan ubica cada pieza.
- [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2) (guía 2): las pruebas unitarias, que las tareas piden antes del código.
- [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno): git y las ramas cortas; cada paso del capítulo deja un commit.

**Cómo se lee.** En el ciclo, checklist (SK-5) corre entre el plan y las tareas, y analyze (SK-7) después de las tareas. El capítulo los junta en una sola sección, [T-N8.3.4](#t-n8-3-4), que se lee después de Tareas, porque analyze necesita la lista de tareas para comparar.

**Temas.** [T-N8.3.1 Plan](#t-n8-3-1) · [T-N8.3.2 Tareas](#t-n8-3-2) · [T-N8.3.4 Checklist y analyze](#t-n8-3-4) · [T-N8.3.3 Implementar con un agente](#t-n8-3-3)

```mermaid
flowchart LR
  K3["SK-3 · clarify<br/>(U-N8.2)"] --> K4["SK-4 · plan.md<br/>T-N8.3.1"]
  K4 --> K5["SK-5 · checklist (opcional)<br/>T-N8.3.4"]
  K5 --> K6["SK-6 · tasks.md<br/>T-N8.3.2"]
  K6 --> K7["SK-7 · analyze (opcional)<br/>T-N8.3.4"]
  K7 --> D{"la persona decide<br/>y corrige en el paso dueño,<br/>primero la spec"}
  D -.->|la spec: specify o clarify| K3
  D -.->|el plan| K4
  D -.->|las tareas| K6
  K7 --> K8["SK-8 · implement<br/>T-N8.3.3"]
  K8 --> K9["SK-9 · converge<br/>(U-N8.4)"]
```

<a id="t-n8-3-1"></a>
### T-N8.3.1 Plan

Paso: SK-4 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.16 (Ext), EJ-N8.8 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué le das al agente para planificar, qué archivos deja `/speckit.plan` y cómo se revisa un plan antes de pasar a las tareas: qué decidió el agente que nadie le pidió y qué comprobó contra la constitución.

**Qué se necesita.** La constitución ([T-N8.2.1](#t-n8-2-1)) y la spec aclarada ([T-N8.2.3](#t-n8-2-3)), y las decisiones técnicas del proyecto: lenguaje, marco, base, herramienta de pruebas y de dónde salen las versiones.

La spec del alta de tramo dice qué tiene que pasar cuando alguien da de alta un tramo, y no nombra ninguna tecnología. Alguien tiene que decidir en qué capa va cada regla, qué tabla guarda el tramo y qué responde la API. Eso es el plan. Se lo pedís al agente con el stack del proyecto, y te devuelve un diseño en cinco archivos. Tu trabajo no termina cuando el plan aparece: empieza ahí, porque el agente completa con decisiones propias todo lo que no le diste, y las deja escritas para que las leas.

#### 2. Definición

**¿Cómo se aborda esta spec con nuestro stack y nuestras capas?**

**Respuesta: con el plan de implementación, el archivo `plan.md` que escribe `/speckit.plan` (planificar) a partir de la spec, la constitución y el stack que le das.**

Resuelve que el «cómo» tenga un lugar propio, separado del «qué». La referencia de Spec Kit lo dice así: «This is where implementation detail belongs — provide your tech stack, architecture, and technical constraints as arguments» (acá va el detalle de implementación: pasale tu stack, tu arquitectura y tus restricciones técnicas). La plantilla del plan trae cuatro secciones: un resumen (`Summary`), el contexto técnico (`Technical Context`, con una línea para las pruebas, `Testing`), el chequeo de la constitución (`Constitution Check`) y la estructura del proyecto (`Project Structure`). El comando trabaja en dos fases: en la fase 0 investiga lo que quedó sin decidir y lo anota en `research.md`; en la fase 1 diseña, y deja `data-model.md` (las entidades y sus reglas), `contracts/` (lo que la funcionalidad expone, por ejemplo el contrato OpenAPI de la API) y `quickstart.md` (cómo se comprueba de punta a punta). **Qué no es:**
- **La spec otra vez.** El plan enlaza los requisitos; no los reescribe ni agrega comportamiento. Si al planificar aparece algo que la spec no decidió («¿qué responde una ruta que no existe?»), es un requisito: vuelve a clarify ([T-N8.2.3](#t-n8-2-3)), no se resuelve en silencio en el diseño.
- **La lista de tareas.** El plan no ordena el trabajo: `tasks.md` lo deja el paso siguiente, y la plantilla lo aclara, «NOT created by» el comando del plan ([T-N8.3.2](#t-n8-3-2)).
- **Un paso de investigación aparte.** En Spec Kit, investigar es la fase 0 del plan, no un comando propio.

**¿Quién comprueba que el diseño respeta las reglas del proyecto, y en qué momento?**

**Respuesta: el chequeo de la constitución (`Constitution Check`), una compuerta dentro del mismo plan que el agente llena antes de investigar y vuelve a mirar después de diseñar.**

Resuelve que un diseño que rompe un principio no siga de largo. La plantilla lo marca así: «GATE: Must pass before Phase 0 research. Re-check after Phase 1 design» (compuerta: tiene que pasar antes de la investigación, y se vuelve a revisar después del diseño), y el comando da error si hay una violación sin justificar. Una violación que el proyecto acepta se justifica en `Complexity Tracking`: qué hace falta, por qué, y qué alternativa más simple se descartó. **Qué no es:**
- **Una revisión independiente.** La escribe el mismo agente que diseñó. En EJ-N8.8 dio «PASA, sin violaciones» antes y después del diseño, y el plan traía una integración continua en un servicio que no es de código abierto, contra el principio I. La encontró analyze, un paso después ([T-N8.3.4](#t-n8-3-4)).
- **Una comparación con todo lo que el proyecto decidió.** El chequeo mira la constitución, y nada más. El Plan de Trabajo de la PPS pide, para los usuarios del panel, «el sistema de identidad de la plataforma»; la constitución de EJ-N8.5 no lo recogió, y el plan eligió tokens firmados y descartó ASP.NET Core Identity, el de la plataforma, por tener «más piezas» (decisión R-11 de `research.md`). El chequeo no tenía con qué verlo. Si una decisión del proyecto importa, va a la constitución ([T-N8.2.1](#t-n8-2-1)).

**¿Dónde quedan escritas las decisiones que tomó el agente porque nadie las había tomado?**

**Respuesta: en `research.md`, la salida de la fase 0, una entrada por decisión con lo que se eligió, por qué y qué se descartó.**

Resuelve que lo que el agente eligió solo quede a la vista. El comando pide para cada una «Decision», «Rationale» y «Alternatives considered». En EJ-N8.8 son 23, de R-01 a R-23, y su informe final las separa en «Decisiones que tomé yo, porque nadie las había fijado». **Qué no es:**
- **Una investigación de fuentes.** Son decisiones de diseño con su razón; no traen bibliografía.
- **Lo que decidió la persona.** Son propuestas del agente: cada una se acepta, o se devuelve antes de las tareas. Lo que decide la persona va en la spec, en la constitución o en la consigna.

El artefacto que deja esta sección es `plan.md`, con los cuatro archivos que lo acompañan. La pregunta siguiente lo usa: en qué orden se construye, y qué cierra cada paso ([T-N8.3.2](#t-n8-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El diseño del alta y de la consulta de tramos, por capa, sobre los proyectos del esqueleto, sin agregar ninguno: reglas en Domain, caso de uso en Application, persistencia en Infrastructure, puntos de la API en WebAPI y pantallas en el panel | C1: en B no hay plan generado (abajo) |
| E2 | El alta de un bacheo es otra funcionalidad, con su propia carpeta `specs/` y su propio plan, sobre la misma constitución. Su modelo de datos se apoya en el tramo que dejó E1. En esta guía no se planificó: el bacheo entra como cambio por la spec en [U-N8.4](#u-n8-4) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), las decisiones técnicas están en el Plan de Trabajo y en el diseño que hace el equipo; no hay un plan por funcionalidad que derive un agente, y por eso este tema no tiene versión B. La comparación completa está en la tabla B ↔ C de [T-N8.1.1](#t-n8-1-1).

#### 4. Ejemplos concretos

**EJ-N8.16 (Ext).** Demuestra las secciones del plan que pide Spec Kit. Precondiciones: ninguna; se lee. Resultado esperado: las cuatro secciones y el árbol de la carpeta de la funcionalidad. Dónde: `templates/plan-template.md` de Spec Kit, etiqueta `v1.4.9` (https://github.com/github/spec-kit/blob/v1.4.9/templates/plan-template.md). La guía la trae copiada y comentada en `Plantilla-Plan.md` (parte 7).

**EJ-N8.8 (AC).** Demuestra el plan, la lista de control de requisitos, las tareas y el análisis del alta de tramo; esta sección usa el plan. Precondiciones: el repositorio de EJ-N8.7, con la constitución y la spec aclarada. Resultado esperado: `plan.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml` y `quickstart.md` en `specs/001-alta-tramo/`, con el chequeo de la constitución lleno. Dónde: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/`; las consignas y los informes del agente, en `SALIDA.md`, y cada sesión pasada a texto, en `sesiones/`.

**El entorno de los ejemplos del capítulo**, el 9/12/2026: Spec Kit 1.4.9 (`specify-cli`, etiqueta `v1.4.9`, commit `37ab63b`), sobre el mismo repositorio de EJ-N8.5 a EJ-N8.7; el agente, Claude Code 2.1.310 con el modelo `claude-opus-5-5`, corrido sin interfaz interactiva (`claude -p`). Para implement ([T-N8.3.3](#t-n8-3-3)), además, el SDK de .NET 10.0.403 (imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`) y la base de pruebas en la imagen `postgis/postgis:18-3.7`. Una corrida con un agente no es determinista: la misma consigna puede dar otro texto y otras decisiones. Los datos del caso son ILUSTRATIVOS.

**Antes del plan, una segunda vuelta de clarify.** La primera vuelta (EJ-N8.7) dejó pendientes y el mismo comando recomendó otra antes de planificar. La segunda contestó cinco preguntas con respuestas escritas antes, desde la hoja de requisitos del caso (`respuestas-clarify-2.md`), y dejó cuatro pendientes del contrato de la API, que pasaron al plan. La spec llegó al plan con 23 criterios: la segunda vuelta sumó `CA-2.12`, `CA-3.5` y `CA-3.6` a los 20 de EJ-N8.6 y EJ-N8.7; el 24.º, `CA-2.13`, lo sumaron las decisiones sobre analyze ([T-N8.3.4](#t-n8-3-4)). Cómo se corre clarify es tema de [T-N8.2.3](#t-n8-2-3).

**SK-4, en el chat del agente.** La consigna es lo que escribe el lector; va entera. Da el stack de la constitución con sus versiones, y una sola restricción de entorno: cómo corren las pruebas de integración.

```text
/speckit-plan Sin interfaz interactiva: no puedo contestarte en vivo. Construimos sobre el esqueleto que ya está en el repositorio (`EJ-N1.11-Esqueleto.slnx`, con sus proyectos en `src/` y `tests/`), con la pila de la constitución: C# sobre .NET 10 (SDK de `global.json`), ASP.NET Core Web API con OpenAPI, EF Core 10 con Npgsql sobre PostgreSQL con PostGIS (imagen `postgis/postgis:18-3.7`), el panel Blazor del esqueleto y NUnit para las pruebas, como los proyectos de prueba que ya existen. Los paquetes salen sólo de `Directory.Packages.props`. Las pruebas de integración no levantan la base: usan una base PostGIS ya levantada, y toman su cadena de conexión de la variable de entorno `TRAMOS_PRUEBAS_DB`. No uses Testcontainers ni una base en memoria. Si te falta una decisión, elegí la más simple que cumpla la constitución y anotala en `research.md`.
```

La primera frase es de esta corrida, que no tenía interfaz interactiva; en una sesión con el agente, el lector la omite y contesta las preguntas cuando aparecen.

Lo que dejó el paso:

```text
$ git diff --stat 8fc4a1b~1 8fc4a1b
 specs/001-alta-tramo/contracts/openapi.yaml | 204 ++++++++++++++++++
 specs/001-alta-tramo/data-model.md          | 174 ++++++++++++++++
 specs/001-alta-tramo/plan.md                | 260 +++++++++++++++++++++++
 specs/001-alta-tramo/quickstart.md          | 116 +++++++++++
 specs/001-alta-tramo/research.md            | 307 ++++++++++++++++++++++++++++
 5 files changed, 1061 insertions(+)
```

Tres filas del chequeo de la constitución, como quedaron en `plan.md` (la tabla entera tiene una fila por principio, del I al IX):

```markdown
| **III. Arquitectura limpia** | Reglas del tramo en Domain (sólo `System.*`); forma y caso de uso en Application (sólo Domain); puertos implementados en Infrastructure (sin WebAPI ni Contracts) y en WebAPI (`IUsuarioActual`); Contracts sin dependencias; Panel sólo Contracts. La API no valida: traduce el resultado del caso de uso (R-03). Las pruebas de referencias del esqueleto no se tocan. | ✅ |
| **IV. Regla → API → pantalla** | Fases de entrega en ese orden (ver abajo). Los cuatro puntos aparecen en OpenAPI con tipos y respuestas de error ([contracts/openapi.yaml](contracts/openapi.yaml)). | ✅ |
| **VII. Trazabilidad** | `RegistroDeEscrituraInterceptor`: único punto que asigna `fecha_alta` (reloj del servidor, `TimeProvider`) y `autor_alta` (identidad autenticada); el cliente no puede informarlos. Prueba de integración CA-1.2 (R-10). | ✅ |
```

Del informe final del agente, el tramo de las decisiones que tomó solo (literal; el informe entero, en `SALIDA.md`, §2):

```markdown
**Decisiones que tomé yo, porque nadie las había fijado** (todas en `research.md`):
- **Validación en Application (R-03):** la forma del pedido (400) y las reglas (422) se validan en Application, no con atributos en los DTO. Así la API no tiene reglas propias y se pueden informar juntos, por ejemplo, «sin código» y «superficie inválida».
- **Autenticación (R-11, R-12):** tokens JWT firmados, con roles `carga` y `consulta`. El autor del alta sale del usuario del token.
  - Agregué `POST /desarrollo/tokens`, que existe sólo en el entorno de desarrollo, para obtener tokens en la demostración. Las pruebas firman sus propios tokens.
- **Ruta inexistente en la consulta (R-16):** devuelve una lista vacía, igual que una ruta sin tramos. La spec no decía qué hacer en ese caso.
```

**Lo que se ve.**
- **El plan decide más de lo que se le dio.** Con un stack y una restricción, dejó cinco archivos y 23 decisiones. Algunas cambian lo que se construye: un punto de la API que la spec no pide (`POST /desarrollo/tokens`) y, en la primera versión, una integración continua en GitHub Actions. Las dos salen de `research.md`, no de la spec.
- **R-16 es un requisito, no un diseño.** Qué responde una ruta que no existe es comportamiento que ve el usuario. Clarify lo había dejado pendiente; el plan lo resolvió con «lo más simple», como le pedía la consigna. La lista de control lo marcó después como hueco de la spec (CHK005, en [T-N8.3.4](#t-n8-3-4)).
- **El chequeo pasó con una violación adentro.** La integración continua chocaba con el principio I, y la tabla dijo ✅ en todas las filas.
- **El plan cambió al implementar.** Los espacios de nombres que fijaba no compilaban con las pruebas del esqueleto, y el agente de implement lo corrigió y lo anotó en `plan.md` ([T-N8.3.3](#t-n8-3-3)). Un plan no es definitivo: se ajusta, y el ajuste queda escrito.

#### 5. Preguntas guía

- Vas a planificar el alta de un bacheo (E2). ¿Qué ponés en la consigna después de `/speckit.plan`, y qué dejás que decida el agente?
  *Pista:* la consigna de EJ-N8.8 en la parte 4, y el primer bloque de la parte 2.
- El plan que te devolvió el agente dice «Constitution Check: PASA». ¿Ya podés pedir las tareas? ¿Qué mirás antes?
  *Pista:* los dos «qué no es» del segundo bloque de la parte 2.
- En `research.md` hay un punto de la API que la spec no pide. ¿Qué hacés con él, y en qué archivo queda tu decisión?
  *Pista:* el tercer bloque de la parte 2 y la decisión R-11 en la parte 4.
- Al leer el plan descubrís que nadie decidió qué responde la consulta de una ruta inexistente. ¿Lo corregís en el plan o en la spec?
  *Pista:* el primer «qué no es» del primer bloque, y «R-16 es un requisito» en «Lo que se ve».
- ¿Cuándo no aplica? Cuando el cambio no necesita diseño: un texto, un nombre o un arreglo que no toca capas ni contratos. Ahí no hace falta el ciclo entero, como se decide en [T-N8.0.3](#t-n8-0-3).
  *Pista:* la cita de `agentic-sdlc.md` en [T-N8.0.3](#t-n8-0-3).

#### 6. Criterios de calidad

Los tres primeros pares salen de EJ-N8.8; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| `/speckit.plan` sin argumentos: el agente elige el stack | El stack de la constitución con versiones, y de dónde salen los paquetes (la consigna de EJ-N8.8) |
| Que el agente decida cómo corren las pruebas de integración | La restricción dicha: base ya levantada, variable `TRAMOS_PRUEBAS_DB`, sin Testcontainers |
| Aceptar `research.md` sin leerlo | Cada decisión leída; las que agregan algo (un punto de la API, un servicio), aceptadas o devueltas |
| «Constitution Check: PASA» como aprobación | Cada fila comparada con el diseño, y lo que el proyecto decidió y la constitución no dice, buscado aparte |
| Un comportamiento nuevo resuelto en el plan | El comportamiento, de vuelta a la spec; el plan sólo decide el cómo |
| `Project Structure` con las «Option» de la plantilla | El árbol de los proyectos reales del esqueleto |

**Antipatrones.** Pedir el plan sin stack; dejar que el plan agregue funcionalidad; leer sólo `plan.md` y no `research.md`; tomar el chequeo de la constitución como una revisión ajena; esconder en el plan un requisito que faltaba en la spec; agregar proyectos que el esqueleto no necesita.

**Puntos clave.**
- El plan es donde va el stack: si no se lo das, lo elige el agente.
- Investigar es la fase 0 del plan; sus decisiones quedan en `research.md`.
- El chequeo de la constitución lo escribe el mismo agente que diseñó, y sólo mira lo que la constitución dice.
- Lo que cambia el comportamiento vuelve a la spec.

#### 7. Anexo

La plantilla es un archivo de la guía: `Plantilla-Plan.md` trae `templates/plan-template.md` de Spec Kit `v1.4.9` copiada sin cambios, con la licencia MIT de GitHub al pie, la pregunta que completa cada sección, cómo quedó cada una en el plan del alta de tramo y los cuatro archivos que acompañan al plan. Lo esencial, para revisar un plan:

| Sección | Pregunta que la completa |
| --- | --- |
| `Summary` | ¿Qué pide la spec, en pocas líneas, y con qué enfoque se aborda? |
| `Technical Context` | ¿Con qué lenguaje, paquetes, base, pruebas y plataforma se construye? |
| `Constitution Check` | ¿Qué principio toca el diseño, y lo cumple? Antes de investigar y después de diseñar |
| `Project Structure` | ¿En qué proyectos y carpetas reales va cada pieza? |
| `Complexity Tracking` | Si se rompe un principio: ¿por qué hace falta, y qué alternativa se descartó? |
| `research.md` | ¿Qué decidió el agente, por qué, y qué descartó? |

**Lista de verificación.**
- [ ] La consigna dio el stack con versiones y las restricciones de entorno.
- [ ] `Technical Context` no deja `NEEDS CLARIFICATION`.
- [ ] Cada fila del chequeo de la constitución se comparó con el diseño.
- [ ] Cada decisión de `research.md` que agrega algo está aceptada o devuelta.
- [ ] Ningún comportamiento nuevo quedó en el plan sin pasar por la spec.
- [ ] `Project Structure` usa los proyectos reales.

**Fuentes.** Consultadas el 9/12/2026.
- Spec Kit (GitHub), etiqueta `v1.4.9`: https://github.com/github/spec-kit/tree/v1.4.9. En esta sección: `templates/plan-template.md` (EJ-N8.16; líneas 41 y 56), `templates/commands/plan.md` (líneas 68-72, 114-159 y 164) y `docs/reference/agentic-sdd.md` (línea 75).
- EJ-N8.8: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/SALIDA.md`, §1 y §2. La plantilla comentada: `Guias/05-Desarrollo-Con-SDD/Plantilla-Plan.md`.



<a id="t-n8-3-2"></a>
### T-N8.3.2 Tareas

Paso: SK-6 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.16 (Ext), EJ-N8.8 (ver [T-N8.3.1](#t-n8-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Cómo convierte `/speckit.tasks` el plan en una lista de tareas, cómo se lee su formato y cómo se revisa antes de implementar: el orden por capa, las tareas que pueden ir a la vez y, sobre todo, si están las pruebas.

**Qué se necesita.** El plan y sus archivos ([T-N8.3.1](#t-n8-3-1)), y la spec con las pruebas pedidas ([T-N8.2.2](#t-n8-2-2)).

Con el plan, el agente sabe qué piezas hay y dónde va cada una. Falta el orden: qué se hace primero, qué espera a qué, y qué demuestra que una parte está terminada. `tasks.md` es esa lista, y es lo que implement va a ejecutar al pie de la letra. Por eso se revisa antes: lo que no está en la lista no se construye, y una lista sin tareas de prueba da código sin pruebas.

#### 2. Definición

**¿En qué orden se construye, y qué criterio cierra cada paso?**

**Respuesta: el que fija la lista de tareas, `tasks.md`, que deriva `/speckit.tasks` (tareas) del plan: tareas numeradas, agrupadas en una fase por historia de la spec, cada fase con su prueba independiente y un punto de control al final.**

Resuelve que el trabajo tenga un orden que se pueda seguir y comprobar por partes. La referencia de Spec Kit describe las fases: «Setup, Foundational (blocking prerequisites), then one phase per user story in priority order, and a final Polish phase» (preparación; lo que bloquea a todas las historias; una fase por historia, en orden de prioridad; y un cierre con lo que toca a varias). Cada tarea lleva el formato `[ID] [P?] [Story] Description`: el número (`T024`), la marca `[P]` si puede ir a la vez que otras porque toca archivos distintos y no depende de ellas, la historia a la que sirve (`[US1]`) y qué hacer, con la ruta del archivo. Cada fase de historia trae su `Independent Test`: cómo se prueba esa historia sola. **Qué no es:**
- **El plan.** El plan dice qué piezas hay y dónde ([T-N8.3.1](#t-n8-3-1)); la lista dice en qué orden se hacen y con qué prueba se cierra cada historia.
- **Un tablero del equipo.** No asigna personas ni estima horas. Spec Kit trae, opcional, la extensión `github`, «bundled, opt-in extension», cuyo comando `speckit.github.taskstoissues` pasa las tareas a issues de GitHub. Trabajar así en equipo es de la guía 8, [T-N14.5.3](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-3).
- **Un orden por capa garantizado.** Dentro de cada historia, la plantilla ordena modelos, después servicios y después puntos de la API. El orden regla → API → pantalla es un principio de la constitución del caso ([T-N8.2.1](#t-n8-2-1)): el agente lo sigue si lo lee, y la persona lo revisa.

**¿Por qué una lista de tareas puede salir sin ninguna prueba, y qué lo evita?**

**Respuesta: porque las tareas de prueba son opcionales en Spec Kit: se generan sólo si la spec las pide o si se pide desarrollo guiado por pruebas (TDD) al correr el comando.**

Resuelve que las pruebas no dependan de la suerte. La plantilla y el comando de tareas sólo generan pruebas si la spec las pide o si se pide TDD ([T-N8.2.2](#t-n8-2-2)). Cuando se piden, cada historia trae primero sus pruebas, con una nota: «Write these tests FIRST, ensure they FAIL before implementation» (escribilas primero y verificá que fallen antes de implementar). En el caso las pidió la frase de E1, la spec las volvió requisitos (`FR-013` a `FR-016`) y la consigna de `/speckit.tasks` lo recordó. **Qué no es:**
- **Algo que la constitución asegura sola.** La constitución del caso pide pruebas unitarias y de integración, pero el comando nombra sólo la spec y el pedido de TDD. Si con la constitución sola aparecen tareas de prueba, el caso no lo probó: queda SIN VERIFICAR.
- **La matriz criterio → prueba.** Que cada criterio tenga una tarea de prueba no dice que la prueba lo cubra ni que pase. Eso se arma y se comprueba en la parte 2 ([T-N8.4.1](#t-n8-4-1)).

El artefacto que deja esta sección es `tasks.md`. La pregunta siguiente lo usa: antes de implementar, si la spec está completa y si la spec, el plan y las tareas dicen lo mismo ([T-N8.3.4](#t-n8-3-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista del alta y la consulta de tramos: tres historias (alta válida, rechazo, consulta), cada criterio con su tarea de prueba y la pantalla después de la API | C1: en B la lista la escribe la persona (abajo) |
| E2 | El bacheo tendría su propia lista, con sus historias. Sus tareas dependen de lo que E1 dejó construido (el tramo y su repositorio), y eso se anota como dependencia. No se derivó en esta guía | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), las tareas por capa las escribe la persona a partir de la historia, y se aprenden en la guía 3, con EJ-N7.9 (AC, guía 3). En C las deriva el agente y la persona las revisa. La tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) pone las dos lado a lado, como analogía.

#### 4. Ejemplos concretos

**EJ-N8.16 (Ext).** Demuestra el formato y las fases de la lista que pide Spec Kit. Dónde: `templates/tasks-template.md`, etiqueta `v1.4.9` (https://github.com/github/spec-kit/blob/v1.4.9/templates/tasks-template.md). La guía la trae copiada y comentada en `Plantilla-Tasks.md` (parte 7).

**EJ-N8.8** (ver [T-N8.3.1](#t-n8-3-1)). Esta sección usa su `tasks.md`. Precondiciones: el plan de EJ-N8.8 y la spec con `FR-013` a `FR-016`. Resultado esperado: una lista agrupada por historia, con una tarea de prueba por criterio, antes del código. Versiones y entorno: los de los ejemplos del capítulo ([T-N8.3.1](#t-n8-3-1), parte 4).

**SK-6, en el chat del agente** (la consigna entera):

```text
/speckit-tasks Sin interfaz interactiva: no puedo contestarte en vivo. La spec pide las pruebas: incluí las tareas de prueba de cada criterio de aceptación.
```

El agente dejó 82 tareas, 38 con `[P]`, y comprobó que todas siguieran el formato. Después de las decisiones sobre analyze ([T-N8.3.4](#t-n8-3-4)) quedaron 80, renumeradas. Así quedan las fases en `tasks.md` de EJ-N8.8:

| Fase | Tareas | Qué tiene |
| --- | --- | --- |
| 1 · Setup | T001-T004 | La herramienta de migraciones, los paquetes y el servicio de la base en `compose.yaml` |
| 2 · Foundational | T005-T023 | Los tipos del dominio, el contexto de datos con fecha y autor, los roles, OpenAPI y las bases de prueba |
| 3 · US1, alta válida (P1) | T024-T043 | Las pruebas de `CA-1.x` primero; después Domain, Application, Infrastructure y la API |
| 4 · US2, rechazo de un tramo inválido (P1) | T044-T066 | Las reglas de rechazo; la pantalla del alta, al final |
| 5 · US3, consulta (P2) | T067-T076 | La consulta por identificador y por ruta, y sus pantallas |
| 6 · Polish | T077-T080 | La prueba del contrato OpenAPI, la trazabilidad y recorrer `quickstart.md` desde cero |

Dos tareas, literales. Una de prueba de la historia 1, que nombra los criterios que cubre:

```markdown
- [ ] T028 [P] [US1] Escribir `AltaTests` `[Category("Integracion")]` en `tests/EJ-N1.11.Tramos.WebAPI.Tests/Tramos/AltaTests.cs`, con la ruta `RN9999` cargada en el `[SetUp]`: `CA_1_1_...` (201, `Location` `/tramos/{id}`, cuerpo `TramoRespuesta`, fila con esos datos y `ruta_codigo = RN9999`); `CA_1_2_...` (pedido con `fechaAlta` y `autor` falsos → `autor_alta` = `sub` del token y `fecha_alta` entre el antes y el después del pedido); `CA_1_3_...` (`"  rn99990040 "` → fila `RN99990040`); `CA_1_4_...` (token de consulta → 403, sin filas); `CA_1_5_...` (sin token → 401, sin filas)
```

Y la que separa la API de la pantalla, en la historia 2:

```markdown
- [ ] T061 [US2] Correr `dotnet test EJ-N1.11-Esqueleto.slnx --filter "Name~CA_1_|Name~CA_2_|FullyQualifiedName~ClaveForaneaDeRutaTests"` y dejar T028 y T051 en verde (201, 400 y 422 probados en la API) antes de construir la pantalla del alta (constitución IV)
```

Para comprobar que cada criterio tiene su tarea de prueba, contá los ids en la lista:

```text
$ grep '^- \[ \] T' specs/001-alta-tramo/tasks.md | grep -oE 'CA_[0-9]_[0-9]+' | sort -u | wc -l
24
```

Son los 24 criterios de la spec, de `CA-1.1` a `CA-3.6`.

**Lo que se ve.**
- **Las pruebas están porque se pidieron.** La línea `Tests` de la lista dice «PEDIDAS. La spec las exige (FR-013 a FR-016, SC-001)», y cada historia abre con sus pruebas.
- **El agente reordenó para que las pruebas fallen primero.** Lo dice en su informe: las clases del alta se crean en la historia 1 «sólo con el camino válido», y la historia 2 les agrega las reglas de rechazo: «Así cada prueba falla antes de que exista el código que la hace pasar». Al implementar no lo sostuvo del todo ([T-N8.3.3](#t-n8-3-3)).
- **El orden regla → API → pantalla falló en la primera versión.** La pantalla del alta estaba en la historia 1, antes de que la API respondiera y probara sus rechazos. No lo vio el agente de tasks: lo vio analyze, y la persona decidió moverla ([T-N8.3.4](#t-n8-3-4)). En la versión final, T062 a T066 esperan a T061.
- **`[P]` y los archivos compartidos.** El informe avisa que la historia 3 puede ir a la vez que la 2, pero que comparten archivos; analyze marcó después dos tareas `[P]` que dependían de otras.

#### 5. Preguntas guía

- Pedís las tareas de una funcionalidad cuya spec no menciona pruebas. ¿Qué vas a encontrar en `tasks.md`, y qué le agregás a la consigna para cambiarlo?
  *Pista:* el segundo bloque de la parte 2.
- Recibiste una lista con la pantalla del alta en la historia 1. ¿Qué principio rompe, y qué tarea tiene que esperar?
  *Pista:* el último «qué no es» del primer bloque, y la tarea T061 en la parte 4.
- ¿Cómo comprobás, sin leer las 80 tareas, que ningún criterio de la spec quedó sin su tarea de prueba?
  *Pista:* la orden con `grep` de la parte 4.
- Dos tareas marcadas `[P]` escriben el mismo archivo. ¿Qué pasa si las implementás a la vez, y cómo lo corregís en la lista?
  *Pista:* el formato en el primer bloque de la parte 2, y la lista de verificación de la parte 7.
- ¿Cuándo no aplica? Cuando la funcionalidad es tan chica que cabe en una o dos tareas obvias; ahí la lista no ordena nada, y el ciclo entero sobra ([T-N8.0.3](#t-n8-0-3)).
  *Pista:* [T-N8.0.3](#t-n8-0-3), si el cambio lleva spec.

#### 6. Criterios de calidad

Los dos primeros pares salen de EJ-N8.8; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| `/speckit.tasks` sobre una spec que no pide pruebas | La spec las pide, y la consigna lo recuerda: «incluí las tareas de prueba de cada criterio» |
| La pantalla del alta en la historia 1, antes de que la API pruebe sus rechazos | T062 a T066 esperan a T061, que corre las pruebas de la API |
| «Implementar el alta» | «Crear el objeto valor `CodigoDeTramo` en `src/…/CodigoDeTramo.cs`, con la normalización de `data-model.md`» |
| Una fase de pruebas al final de todo | Las pruebas de cada historia al principio de su fase, vistas fallar |
| `[P]` en tareas que tocan el mismo archivo | `[P]` sólo con archivos distintos; las demás, con su dependencia escrita |
| Las tareas de muestra de la plantilla, olvidadas en la lista | Ninguna tarea de muestra; rutas del proyecto real |

**Antipatrones.** Pedir las tareas sin haber pedido las pruebas; aceptar la lista sin contar los criterios; dejar las pantallas antes de la API; tareas sin ruta de archivo; confiar en `[P]` sin mirar los archivos; usar la lista como reparto de trabajo entre personas.

**Puntos clave.**
- `tasks.md` es lo que implement ejecuta: lo que no está, no se construye.
- Una fase por historia, cada una con su prueba independiente.
- Las tareas de prueba aparecen sólo si se piden.
- El orden regla → API → pantalla lo pone la constitución, y lo revisa la persona.

#### 7. Anexo

La plantilla es un archivo de la guía: `Plantilla-Tasks.md` trae `templates/tasks-template.md` de Spec Kit `v1.4.9` copiada sin cambios, con la licencia MIT de GitHub al pie, la pregunta que completa cada sección y cómo quedó cada una en la lista del alta de tramo. Lo esencial, para revisar una lista:

| Sección | Pregunta que la completa |
| --- | --- |
| `Tests` | ¿Se pidieron pruebas? |
| `[ID] [P?] [Story] Description` | ¿Qué número, puede ir a la vez, a qué historia sirve, qué archivo toca? |
| `Phase 1: Setup` y `Phase 2: Foundational` | ¿Qué hay que preparar, y qué bloquea a todas las historias? |
| `User Story n`, con `Independent Test` | ¿Qué entrega la historia sola, y cómo se prueba? |
| `Tests for User Story n` | ¿Qué prueba de cada criterio va primero, y tiene que fallar? |
| `Dependencies & Execution Order` | ¿Qué espera a qué? |

**Lista de verificación.**
- [ ] Si se pidieron pruebas, cada criterio de la spec aparece en una tarea de prueba.
- [ ] Una fase por historia, en orden de prioridad, con su prueba independiente.
- [ ] Dentro de cada historia, las pruebas antes del código.
- [ ] La pantalla espera a la tarea que prueba la API del mismo caso de uso.
- [ ] Cada tarea tiene ruta de archivo; ninguna es de muestra.
- [ ] Las tareas `[P]` tocan archivos distintos.

**Fuentes.** Las de [T-N8.3.1](#t-n8-3-1), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `templates/tasks-template.md` (EJ-N8.16; líneas 12, 16 y 85), `templates/commands/tasks.md` (línea 148), `docs/reference/agentic-sdd.md` (línea 107) y `extensions/github/README.md` (línea 3). EJ-N8.8: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/SALIDA.md`, §4. La plantilla comentada: `Guias/05-Desarrollo-Con-SDD/Plantilla-Tasks.md`.



<a id="t-n8-3-4"></a>
### T-N8.3.4 Checklist y analyze

Paso: SK-5 y SK-7 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.8 (ver [T-N8.3.1](#t-n8-3-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Dos revisiones que Spec Kit ofrece antes de implementar, para qué sirve cada una, qué dejan y qué hace la persona con lo que encuentran: contestar una lista de preguntas sobre los requisitos, y decidir sobre los hallazgos de un análisis de consistencia.

**Qué se necesita.** La spec y el plan ([T-N8.3.1](#t-n8-3-1)) para la lista de control; la spec, el plan y las tareas ([T-N8.3.2](#t-n8-3-2)) para el análisis.

Las dos son opcionales y ninguna toca el código. La lista de control pregunta si los requisitos están bien escritos; el análisis lee la spec, el plan, las tareas y la constitución, y avisa dónde no dicen lo mismo. Corrigen barato, mientras todo es texto. No deciden nada: dejan preguntas y hallazgos, y la persona decide qué se corrige y dónde.

#### 2. Definición

**Antes de implementar, ¿la spec está completa y los tres artefactos dicen lo mismo?**

**Respuesta: lo dicen dos revisiones opcionales de Spec Kit: la lista de control de los requisitos, `/speckit.checklist` (revisar los requisitos), y el análisis de consistencia, `/speckit.analyze` (analizar).**

Resuelve que los huecos y las contradicciones aparezcan antes del código. La referencia de Spec Kit las presenta junto con clarify: «The clarify, checklist, and analyze commands are quality gates you add for anything with meaningful ambiguity» (son compuertas de calidad que se suman cuando hay ambigüedad que importa). Checklist corre entre el plan y las tareas (SK-5); analyze, después de las tareas (SK-7). **Qué no es:**
- **Una revisión del código.** Las dos leen documentos. Contrastar el código con la spec es converge, después de implementar ([T-N8.4.4](#t-n8-4-4)).
- **Clarify.** Clarify le pregunta al autor lo que la spec no decidió y escribe la respuesta en la spec ([T-N8.2.3](#t-n8-2-3)). Estas dos revisan y avisan: no le piden la decisión al autor ni escriben en la spec.

Tampoco son gratis: cada una deja más texto para leer. Una analista que probó Spec Kit lo dijo así: «spec-kit created a LOT of markdown files for me to review» (Spec Kit me dejó MUCHOS archivos markdown para revisar; B. Böckeler, 15/10/2025). Por eso son opcionales: se suman cuando la ambigüedad importa.

**¿Cómo se prueba que los requisitos están bien escritos, sin haber escrito código?**

**Respuesta: con una lista de control de los requisitos, un archivo de preguntas sobre la spec que genera `/speckit.checklist` y que contesta y marca la persona.**

Resuelve que la spec se revise con preguntas concretas y no con una lectura general. La referencia la describe como «unit tests for your requirements» (pruebas unitarias de los requisitos), y el comando usa la imagen entera: «If your spec is code written in English, the checklist is its unit test suite» (si la spec fuera código escrito en inglés, la lista de control sería su conjunto de pruebas unitarias). Cada ítem es una pregunta sobre la spec, con una marca de lo que busca (`[Gap]`, un hueco; `[Ambiguity]`, una ambigüedad; `[Conflict]`, una contradicción) y la sección que revisa. El comando deja el archivo en `checklists/`, con un nombre según el foco: en EJ-N8.8 el agente eligió `api.md`. **Qué no es:**
- **`checklists/requirements.md`.** Ésa la crea specify y la reevalúa clarify, y revisa la forma de la spec ([T-N8.2.2](#t-n8-2-2)). La de checklist se pide aparte, con un foco, y la marca un revisor.
- **Una prueba del sistema.** El comando lo aclara: «NOT checking if code/implementation matches the spec» (no comprueba si el código cumple la spec). «¿Devuelve 400?» no va; «¿dice la spec qué devuelve?», sí.
- **Una aprobación automática.** `[x]` lo pone quien revisa. Implement cuenta las marcas y, si hay ítems sin marcar, pregunta antes de seguir ([T-N8.3.3](#t-n8-3-3)).

**¿Cómo se sabe, antes del código, si la spec, el plan y las tareas se contradicen o dejan un requisito sin tarea?**

**Respuesta: con el informe de `/speckit.analyze`: lee los tres artefactos y la constitución, y devuelve hallazgos con severidad y la cobertura de cada requisito por las tareas, sin cambiar ningún archivo.**

Resuelve que las contradicciones entre artefactos aparezcan juntas y ordenadas por gravedad. El comando es de sólo lectura, «STRICTLY READ-ONLY: Do not modify any files», y trata la constitución como no negociable: un choque con ella es siempre CRÍTICO. Busca duplicaciones, ambigüedades, lo que quedó sin especificar, huecos de cobertura e inconsistencias, y deja una tabla de requisito → tareas. Con el informe, la referencia indica volver al paso que es dueño de cada problema: «return to the earlier step that owns them and fix them at the source» (specify o clarify para un requisito, plan para el diseño, tasks para la lista), y correr analyze otra vez «until it comes back clean» (hasta que vuelva limpio). **Qué no es:**
- **Un corrector.** No edita: propone, y la persona aprueba qué se cambia.
- **Una compuerta que se cierra sola.** Cada corrida lee todo de nuevo y no sigue a la anterior. En EJ-N8.8, la segunda corrida no volvió limpia: encontró hallazgos nuevos.
- **La matriz criterio → prueba.** Analyze cruza requisito con tarea; no sabe si la prueba existe ni si pasa. La matriz de la parte 2 parte de esa idea y la lleva a las pruebas corridas ([T-N8.4.1](#t-n8-4-1)).

El artefacto que deja esta sección es la lista de control contestada y las decisiones sobre el informe, aplicadas primero en la spec. La pregunta siguiente los usa: cómo se ejecutan las tareas sin que el agente decida lo que la spec no dice ([T-N8.3.3](#t-n8-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las preguntas sobre los códigos de respuesta, los rechazos y los permisos del alta, y los hallazgos que cambiaron la spec, el plan y las tareas antes de implementar | C1: en B no hay estos pasos (abajo) |
| E2 | Antes de implementar el bacheo, el mismo análisis compara sus artefactos con la constitución, que es la misma de E1. No se corrió en esta guía | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), los huecos de la historia aparecen en el refinamiento, cuando el equipo la discute; no hay un comando que compare documentos. Este tema no tiene versión B, y la tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) trae el refinamiento sólo como analogía de clarify.

#### 4. Ejemplos concretos

**EJ-N8.8** (ver [T-N8.3.1](#t-n8-3-1)). Esta sección usa la lista de control (`specs/001-alta-tramo/checklists/api.md`), los dos informes de analyze (`analyze-1.md` y `analyze-2.md`, en la raíz de la carpeta) y las decisiones de la persona (`decisiones-sobre-analyze.md`). Precondiciones: el plan, para checklist; el plan y las tareas, para analyze. Resultado esperado: una lista de preguntas sin marcar, y dos informes que no cambian archivos. Versiones y entorno: los de los ejemplos del capítulo ([T-N8.3.1](#t-n8-3-1), parte 4).

**SK-5, en el chat del agente** (la consigna entera):

```text
/speckit-checklist Sin interfaz interactiva: no puedo contestarte en vivo. Quiero una lista de control de los requisitos del alta y de la consulta de tramos, con foco en la API: los códigos de respuesta, los motivos de rechazo, los permisos y las pruebas que pide la spec. Es para mí, como autor, antes de pasar a las tareas. Profundidad estándar. Si necesitás elegir algo más, elegí lo más simple y decilo en el informe.
```

Dejó `checklists/api.md`, con 35 preguntas, todas sin marcar. Dos de ellas, literales:

```markdown
- [ ] CHK017 - ¿Define la spec el orden entre la verificación de identidad y permisos (401/403) y la validación del pedido (400/422)? Por ejemplo, un usuario de consulta que manda un pedido mal formado: ¿403 o 400? [Gap, Spec §FR-008, §FR-017]
- [ ] CHK027 - Los criterios CA-2.1 a CA-2.7 fijan un código HTTP (400 o 422) pero están marcados sólo [U], y la prueba unitaria no ve la API. ¿Qué criterio y qué clase de prueba exigen que la API devuelva ese código para cada motivo, más allá de CA-2.12? [Consistency, Coverage, Spec §CA-2.1–§CA-2.7, §FR-013, §FR-014]
```

**SK-7, primera corrida** (la consigna entera; la segunda corrida usó la misma):

```text
/speckit-analyze Sin interfaz interactiva: no puedo contestarte en vivo. Analizá la spec, el plan y las tareas, y dejá el informe completo en tu respuesta. No edites ningún archivo.
```

El informe trajo 23 hallazgos: 1 crítico, 3 altos, 9 medios y 10 bajos. El crítico, en el resumen del propio informe (literal; la fila entera, en `analyze-1.md`):

```markdown
| C1 | Constitución (I) | **CRÍTICO** | constitution.md:L28-34; plan.md:L90; research.md:L293; tasks.md T079 | El principio I prohíbe todo componente privativo, «ni siquiera como dependencia… de desarrollo», y nombra explícitamente los «servicios». GitHub Actions es un servicio privativo. […]
```

**Las decisiones, de la persona.** Después de leer el informe, y antes de implementar, la persona escribió sus decisiones en un archivo, y se las pasó al agente para que las aplicara a los artefactos, primero en la spec. La consigna, en una sesión nueva del agente, con el archivo pegado abajo, entre dos líneas `---` (literal, de `SALIDA.md`, §6):

```text
Sin interfaz interactiva: no puedo contestarte en vivo. Leí el informe de /speckit-analyze que está en tu sesión anterior; no lo tenés, así que guiate por los identificadores y por los archivos. Aplicá las decisiones de abajo, entre las líneas «---», a specs/001-alta-tramo/ (spec.md, plan.md, research.md, data-model.md, contracts/, quickstart.md y tasks.md), en ese orden: primero la spec. No toques la constitución ni el código, y no hagas commit. Al final, listá qué cambiaste en cada archivo.
```

«No lo tenés»: la consigna no le pasó el informe. El archivo de las decisiones va entero, porque es lo que escribe el lector:

```markdown
# Decisiones del practicante sobre el informe de analyze (ILUSTRATIVO)

Escritas después de leer el informe de `/speckit-analyze` y antes de implementar. Si un cambio toca un requisito, primero cambia la spec, y después el plan y las tareas.

1. **C1 (CI en GitHub Actions frente al principio I).** La integración continua queda fuera de esta funcionalidad: se quitan la tarea de CI y lo que el plan dice de ella. Una prueba roja bloquea la integración por la revisión de la definición de terminado («un cambio que no cumple alguna no se integra»), y `dotnet test` sale con error. Ajustá FR-016 para que diga eso.
2. **C2 (pantalla antes de la API completa).** La pantalla del alta se construye al final de la historia 2, después de que el alta responda y pruebe 400 y 422.
3. **I1 e I2.** Aplicá las dos recomendaciones del informe: las fijaciones de integración en un espacio de nombres hijo, y la migración al arrancar sólo desde las variables de `compose.yaml`.
4. **U2 (tope de las progresivas).** El diccionario del caso fija las progresivas en decimal 9,3: el máximo es 999999,999 km. Un valor mayor es una regla del alta que no se cumple (422). Va a la spec (FR-006 y un caso en la historia 2) y a la columna del modelo de datos.
5. **I3.** El usuario del token de desarrollo, de 200 caracteres como máximo.
6. **I4, I5 e I7.** Corregilos como dice el informe.
7. **Lo demás** (U1, A1, U3, C3, U4, U5, U6, I6, T1, D1, A2, U7, C4, F1) queda como está en esta vuelta.
```

El agente aplicó las decisiones 1 a 5 en siete archivos, empezando por la spec: `FR-016` y `FR-006` cambiaron, y entró un criterio nuevo, `CA-2.13`. **La 6 no la aplicó:** «tu nota pide corregirlos "como dice el informe" y yo no tengo el informe». El informe estaba en otra sesión, la consigna no lo pasó, y las decisiones lo nombraban sólo por sus identificadores. Su informe entero, archivo por archivo, está en `SALIDA.md`, §6.

**SK-7, segunda corrida.** Con la misma consigna, 24 hallazgos: 1 crítico, 3 altos, 8 medios y 12 bajos. Los cuatro más graves no estaban así en la primera: tres son nuevos (los `GET` pueden responder 403 y el contrato no lo declara; ninguna prueba ejercita la restricción de fecha y autor obligatorios en la base; las pruebas corren con el SDK instalado fuera de un contenedor), y el cuarto es uno que la persona había dejado como estaba (C3, el registro de avance de la definición de terminado), que subió de medio a alto. La persona decidió implementar con esos cuatro abiertos, y lo dejó registrado. Lo que espera es que, si el código no los cumple, converge los devuelva como tareas. No los devolvió: el resultado está en [T-N8.4.4](#t-n8-4-4), en «Lo que converge no devolvió».

**Lo que se ve.**
- **Checklist encontró huecos de la spec que el plan había tapado.** CHK005 (qué responde una ruta que no existe) y CHK017 (403 o 400) son decisiones de comportamiento que el plan tomó o que nadie tomó.
- **Nadie marcó la lista.** Quedó 0 de 35. Implement la contó; el comando pide frenar y preguntar, y como no había interfaz, siguió y lo dijo ([T-N8.3.3](#t-n8-3-3)).
- **Analyze encontró lo que el chequeo de la constitución del plan dio por bueno** (C1), y la pantalla fuera de orden que tasks no vio (C2).
- **Las decisiones necesitan el informe al lado.** Nombrar un hallazgo por su id no alcanza si quien aplica no lo tiene.
- **Analyze no se agota.** Dos corridas, dos listas distintas. Correrlo «hasta que vuelva limpio» puede no terminar; la persona decide cuándo alcanza, y deja escrito lo que queda abierto.

#### 5. Preguntas guía

- Escribís un ítem de la lista de control: «¿El alta devuelve 201?». ¿Qué está mal, y cómo lo reescribís para que pregunte por la spec?
  *Pista:* el segundo «qué no es» del segundo bloque de la parte 2, y CHK017 en la parte 4.
- El informe de analyze trae un hallazgo crítico que choca con la constitución. ¿Qué opciones tenés, y en qué archivo se corrige cada una?
  *Pista:* el tercer bloque de la parte 2 («volver al paso que es dueño») y la fila C1 en la parte 4.
- Le pasás al agente tus decisiones sobre el informe. ¿Qué tiene que tener a la vista para poder aplicarlas?
  *Pista:* la decisión 6 y lo que contestó el agente, en la parte 4.
- La segunda corrida de analyze trae hallazgos nuevos. ¿Implementás o corrés otra vez? ¿Qué dejás escrito?
  *Pista:* la segunda corrida en la parte 4, y el último punto de «Lo que se ve».
- ¿Cuándo no aplica? Cuando la spec es corta y sin ambigüedad que importe: las dos revisiones son compuertas que se suman «for anything with meaningful ambiguity». En un cambio chico, además, el ciclo entero sobra ([T-N8.0.3](#t-n8-0-3)).
  *Pista:* la cita del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los tres primeros pares salen de EJ-N8.8; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| La consigna «no lo tenés, así que guiate por los identificadores», con decisiones que dicen «I4, I5 e I7: como dice el informe» | La consigna pasa el informe junto con las decisiones (`analyze-1.md` y la orden de leerlo antes de aplicar), o cada decisión copia lo que dice su hallazgo |
| La lista de control generada y nunca contestada (0 de 35) | Cada pregunta contestada: o se marca, o el hueco vuelve a clarify o a specify |
| Un hallazgo crítico resuelto en el plan, sin tocar la spec | La spec primero (`FR-016`), después el plan y las tareas |
| «Verificar que el alta devuelve 201» como ítem de la lista | «¿Dice la spec qué devuelve el 201?» |
| El informe de analyze editado a mano para que dé limpio | Cada hallazgo decidido: corregido en su fuente, o dejado con su motivo |
| Implementar con hallazgos abiertos sin decirlo | Los abiertos, escritos, para volver a mirarlos después de implementar ([T-N8.4.4](#t-n8-4-4)) |

**Antipatrones.** Tomar checklist como una prueba del sistema; marcar la lista sin leerla para que implement no pregunte; aplicar los hallazgos en las tareas y dejar la spec como estaba; correr analyze sin fin esperando que vuelva vacío; pasarle al agente decisiones que dependen de un informe que no tiene.

**Puntos clave.**
- Checklist revisa cómo están escritos los requisitos; analyze, si los tres artefactos dicen lo mismo.
- Ninguna de las dos mira el código, y ninguna decide: la persona contesta y elige.
- Lo que encuentran se corrige en el paso dueño, primero la spec.
- Analyze no se agota; lo que queda abierto se escribe.

#### 7. Anexo

Las dos salidas no tienen plantilla propia en la guía: son archivos de EJ-N8.8. Así se leen:

| Salida | Campo | Pregunta que lo completa |
| --- | --- | --- |
| Lista de control (`checklists/<foco>.md`) | `CHK###` | ¿Qué pregunta sobre la spec revisa este ítem? |
| | Marca (`[Gap]`, `[Ambiguity]`, `[Conflict]`, `[Consistency]`, `[Coverage]`) | ¿Qué clase de problema busca? |
| | `Spec §…` | ¿Qué sección de la spec revisa? |
| | `[ ]` / `[x]` | ¿El revisor lo dio por cumplido? Lo marca la persona, no el agente |
| Informe de analyze | `ID` y `Categoría` | ¿Qué clase de hallazgo es: duplicación, ambigüedad, falta de especificación, constitución, cobertura, inconsistencia? |
| | `Severidad` | ¿Qué tan grave es? Un choque con la constitución es siempre crítico |
| | `Ubicación` | ¿En qué archivo y línea está? |
| | `Recomendación` | ¿Qué propone el agente? La persona decide |
| | Cobertura (requisito → tareas) | ¿Cada requisito tiene al menos una tarea? |
| Decisiones de la persona | Una línea por hallazgo | ¿Se corrige, dónde (spec primero), o queda como está y por qué? |

**Lista de verificación.**
- [ ] La lista de control tiene un foco, y cada ítem pregunta por la spec, no por el código.
- [ ] Cada ítem de la lista está contestado: marcado, o devuelto a clarify o a specify.
- [ ] El informe de analyze se leyó entero, empezando por los críticos.
- [ ] Cada hallazgo tiene una decisión escrita.
- [ ] Las correcciones empiezan por la spec.
- [ ] Quien aplica las decisiones tiene el informe.
- [ ] Lo que queda abierto antes de implementar está escrito.

**Fuentes.** Las de [T-N8.3.1](#t-n8-3-1), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `docs/reference/agentic-sdd.md` (líneas 5, 55, 89, 115 y 121), `templates/commands/checklist.md` (líneas 9-28) y `templates/commands/analyze.md` (líneas 58, 60 y 123-171). B. Böckeler, «Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl», 15/10/2025: https://martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html. EJ-N8.8: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/SALIDA.md`, §3 y §5 a §8.



<a id="t-n8-3-3"></a>
### T-N8.3.3 Implementar con un agente

Paso: SK-8 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.9 (AC: implement; converge, la matriz y el cambio de E2, en la misma carpeta, son de [U-N8.4](#u-n8-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** Cómo ejecuta el agente la lista de tareas con `/speckit.implement`, qué controles trae el comando y cuáles hay que poner, y qué se lee en el informe final antes de dar el paso por terminado.

**Qué se necesita.** La lista de tareas revisada ([T-N8.3.2](#t-n8-3-2)) y las decisiones sobre analyze aplicadas ([T-N8.3.4](#t-n8-3-4)); el SDK de .NET y una base de pruebas levantada, como dice `quickstart.md`.

Hasta acá todo fue texto. Implement es el paso en que el agente escribe el código, corre las pruebas y marca las tareas. El agente no decide qué construir: lo dice `tasks.md`. Pero en el camino aparecen cosas que la lista no previó, como un nombre que no compila o una tarea que el entorno no deja hacer, y ahí el agente decide. La persona no mira cada línea: mira lo que el comando no controla y lee el informe, que tiene que decir qué se desvió del plan y qué quedó sin hacer.

#### 2. Definición

**¿Cómo se ejecuta una tarea sin que el agente decida lo que la spec no dice?**

**Respuesta: con `/speckit.implement` (implementar), que ejecuta `tasks.md` fase por fase, respetando las dependencias, con las pruebas antes del código, y marca cada tarea hecha; lo que la spec no dice se resuelve antes, en clarify, el plan o analyze, no durante.**

Resuelve que el código salga de la lista y no de la iniciativa del agente. El comando lo pide así: «Phase-by-phase execution: Complete each phase before moving to the next», «Respect dependencies», «Follow TDD approach: Execute test tasks before their corresponding implementation tasks» y «For completed tasks, make sure to mark the task off as [X] in the tasks file» (fase por fase; respetar las dependencias; las pruebas antes que su código; marcar cada tarea hecha). Si una tarea que no es `[P]` falla, se detiene. Con una funcionalidad grande, la referencia aconseja ir por partes: «work in stages to avoid overwhelming the agent's context — scope each run with an argument, validate the result, then continue» (trabajá por etapas: acotá cada corrida con un argumento, validá el resultado y seguí). **Qué no es:**
- **Delegar la decisión.** Cuando el agente se aparta de la lista o del plan, lo tiene que decir y dejarlo escrito. En EJ-N8.9 cambió los espacios de nombres que fijaba el plan, porque no compilaban, y pasó el panel a interactividad global: fijó el modo interactivo una sola vez, para todo el panel, y no página por página, para que el token del ingreso no se perdiera al cambiar de página. El modo interactivo del panel (Interactive Server) se ve en [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1). Las dos cosas están en su informe y la primera, también en `plan.md`. Revisarlas es tarea de la persona.
- **Un modo que no escribe.** En la documentación de Spec Kit `v1.4.9` que se leyó (`templates/commands/implement.md` y `docs/reference/agentic-sdd.md`, buscando «dry run», «read-only», «preview» y «without writing»), implement no tiene una forma de mostrar el código sin escribirlo: en lo que toca a implement, «read-only» aparece sólo para las marcas de las listas de control (en `agentic-sdd.md` describe también a analyze, [T-N8.3.4](#t-n8-3-4)). Lo que sí trae es la corrida por etapas, acotada con un argumento.
- **Converge.** Implement no contrasta al final el código con la spec. Eso es converge, el paso que abre la parte 2 ([T-N8.4.4](#t-n8-4-4)).
- **Para todo cambio.** Para lo chico, el ciclo sobra. Un equipo que usó flujos de specs durante tres meses lo resumió así: «For most small, local changes, a conversation or short plan is enough» (para la mayoría de los cambios chicos y locales alcanza con una conversación o un plan corto; Asana, 16/9/2026).

**¿Qué mira la persona mientras el agente implementa, y qué al terminar?**

**Respuesta: lo que el comando no controla solo: antes, las listas de control sin marcar; durante, que cada prueba se vea fallar antes de su código; y al terminar, el informe: las tareas sin marcar, los desvíos del plan y lo que no se pudo probar.**

Resuelve que «terminó» quiera decir algo. El `README.md` de Spec Kit pide correr cada comando «one at a time, reviewing each result before continuing» (de a uno, revisando cada resultado antes de seguir). El comando trae una compuerta propia: antes de empezar cuenta las marcas de las listas de control y, si hay ítems sin marcar, pregunta si seguir. Las pruebas que fallan primero son el control que más se pierde: el agente puede escribir la prueba y el código juntos, y la prueba nace en verde. Por eso la guía 2 pide ver fallar toda prueba generada con IA antes de aceptarla ([T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2)). **Qué no es:**
- **Leer el diff entero.** Ochenta tareas dejan miles de líneas. La revisión de la persona recorre los criterios, no el diff, y es tema de [T-N8.4.3](#t-n8-4-3).
- **Contar las pruebas en verde.** «102 de 102» dice que las pruebas pasan, no que cubran cada criterio ni que hayan fallado antes. Eso lo dice la matriz criterio → prueba ([T-N8.4.1](#t-n8-4-1)).

El artefacto que deja esta sección es el código, con `tasks.md` marcado y el informe del agente. La pregunta siguiente lo usa, en la parte 2: quién dice que el ciclo terminó, y contra qué lo mide ([T-N8.4.4](#t-n8-4-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El código del alta y la consulta de tramos en las capas del esqueleto, con 102 pruebas: unitarias en Domain y Application, de integración contra PostGIS en Infrastructure y en la API | C1: en B el código lo escribe el practicante (abajo) |
| E2 | Implement del bacheo correría sobre el código que deja E1, con su propia lista. No se corrió en esta guía | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), el código lo escribe el practicante, tarea por tarea. En C lo escribe el agente, y la persona revisa. En las dos líneas valen las ramas cortas del Plan de Trabajo, que pide integrar seguido: una corrida de implement de ochenta tareas deja un cambio grande de una vez. Acotar cada corrida a una fase o a una historia, como aconseja la referencia, deja cambios que se pueden revisar e integrar por partes (criterio de esta guía). Git y las ramas se ven en [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1).

#### 4. Ejemplos concretos

**EJ-N8.9 (AC: implement; converge, la matriz y el cambio de E2, en la misma carpeta, son de [U-N8.4](#u-n8-4)).** Demuestra `/speckit.implement` sobre las 80 tareas de EJ-N8.8: el agente escribe el dominio, el caso de uso, la persistencia con su migración, la API, el panel y las pruebas, y corre `dotnet build` y `dotnet test` mientras avanza. Precondiciones: el repositorio de EJ-N8.8; el SDK de .NET 10 y una base PostGIS levantada. Resultado esperado: el código, las pruebas en verde y `tasks.md` marcado. Dónde: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/`; la consigna, el informe y una corrida de comprobación, en `SALIDA.md`; la sesión, en `sesiones/SK-8-implement.txt`. Versiones y entorno: los de los ejemplos del capítulo ([T-N8.3.1](#t-n8-3-1), parte 4).

**Antes de implementar, en la terminal**, la base de pruebas, como dice `quickstart.md`:

```bash
docker compose up -d db
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
```

Los valores de la base son de desarrollo e ILUSTRATIVOS. En la corrida del ejemplo la base fue un contenedor de la misma imagen, `postgis/postgis:18-3.7`, levantado aparte, y cada `dotnet` del agente corrió en un contenedor del SDK.

**SK-8, en el chat del agente** (la consigna entera):

```text
/speckit-implement Sin interfaz interactiva: no puedo contestarte en vivo. La base de pruebas ya está levantada, y `TRAMOS_PRUEBAS_DB` ya está definida en el entorno donde corre `dotnet`: no levantes contenedores ni corras `docker`. Compilá y corré las pruebas con `dotnet`, desde la raíz del repositorio. Si una tarea no se puede hacer en este entorno (por ejemplo, levantar el sistema con `docker compose` o configurar el repositorio remoto), no la marques como hecha: dejala pendiente y decilo en el informe final. No hagas commit.
```

La consigna le prohíbe correr `docker` por el entorno de esta corrida; con Docker a mano, el lector puede dejar que el agente levante el sistema y haga las dos tareas que acá quedaron pendientes.

**Lo que pasó dentro de la sesión.** El agente corrió `dotnet build` cuatro veces (tres sobre la solución y una sobre el panel), y entre una y otra corrió las pruebas y creó la migración inicial. El primer `build` falló:

```text
error CS0234: The type or namespace name 'Application' does not exist in the namespace 'Tramos.Application.Tramos'
```

Estaba en `tests/EJ-N1.11.Tramos.Application.Tests/ReferenciasDeApplicationTests.cs`, una prueba del esqueleto. El plan ponía las clases nuevas en un espacio `Tramos.<Capa>.Tramos`, y ese nombre tapaba a `Tramos` en las pruebas que ya existían. El agente movió las clases al espacio de su capa, lo anotó en `plan.md`, y el segundo `build` compiló.

Ninguna corrida de pruebas tuvo una prueba en rojo, salvo la provocada: crecieron de 11 a 102, siempre en verde. El agente lo dice en su informe:

```markdown
- **Orden de prueba primero:** en US2 escribí las reglas de `CodigoDeTramo` y `Tramo` junto con las de US1, porque están en los mismos archivos. Esas pruebas no se vieron fallar antes de que existiera el código.
```

**La falla provocada.** La spec pide que una prueba que falla bloquee la integración (`FR-016`). El agente corrió las pruebas con la variable de la base vacía, y filtró la salida con `grep`, `sort` y `uniq -c`. Ésta es su orden, sin el filtro del entorno de esta corrida, y la salida, sin dos líneas de ese entorno (como está en `SALIDA.md`, §2):

```text
$ dotnet test EJ-N1.11-Esqueleto.slnx -e TRAMOS_PRUEBAS_DB= 2>&1 | grep -E "Passed!|Failed!|TRAMOS_PRUEBAS_DB" | sort | uniq -c
     36    OneTimeSetUp: Falta la variable de entorno TRAMOS_PRUEBAS_DB con la cadena de conexión a la base PostGIS de pruebas.
      1 Failed!  - Failed:     9, Passed:     1, Skipped:     0, Total:    10, Duration: 86 ms - Tramos.Infrastructure.Tests.dll (net10.0)
      1 Failed!  - Failed:    27, Passed:    12, Skipped:     0, Total:    39, Duration: 612 ms - Tramos.WebAPI.Tests.dll (net10.0)
      2 Falta la variable de entorno TRAMOS_PRUEBAS_DB con la cadena de conexión a la base PostGIS de pruebas.
      1 Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 18 ms - Tramos.Domain.Tests.dll (net10.0)
      1 Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 88 ms - Tramos.Application.Tests.dll (net10.0)
```

Las 36 de integración fallan con un mensaje que nombra la variable; las 66 que no tocan la base siguen en verde, y la corrida termina con error.

**La comprobación, aparte del agente.** Con la base levantada y sin tocar nada, la misma orden que corre el lector:

```bash
dotnet test EJ-N1.11-Esqueleto.slnx
```

Las cuatro líneas de resumen (la salida entera, en `SALIDA.md`, §3):

```text
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 90 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    39, Skipped:     0, Total:    39, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 718 ms - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 33 ms - Tramos.Application.Tests.dll (net10.0)
```

Al terminar, `docker compose down -v` baja la base y borra su volumen.

**Lo que dejó sin hacer, en `tasks.md`.** El agente marcó 78 de 80 tareas. Las dos que quedan, literales:

```markdown
- [ ] T066 [US2] Sumar el servicio `panel` a `compose.yaml` (puerto 8081, `Api__UrlBase=http://api:8080`) y comprobar `docker compose up -d --build` con un alta aceptada y una rechazada desde el panel
- [ ] T080 Validar `specs/001-alta-tramo/quickstart.md` de punta a punta: `docker compose down -v && docker compose up -d --build`, escenarios 1 a 12 por API y pasos 1 a 5 del panel; corregir el quickstart si algo difiere
```

Su informe agrega lo que marcó sin probar: los `Dockerfile` de la API y del panel están escritos y no se construyeron, y el panel no se abrió en un navegador.

**Lo que se ve.**
- **El informe dice lo que importa.** Tareas hechas y pendientes, pruebas por proyecto, desvíos del plan, decisiones propias (el panel con interactividad global, cuatro pruebas que agregó) y lo que no pudo probar. Es lo primero que se lee.
- **Las listas de control no frenaron nada.** Estaban en 13 de 16 y 0 de 35. El comando pide frenar y preguntar; sin interfaz, el agente siguió y lo dijo.
- **El verde no prueba el orden.** 102 pruebas pasan, y casi ninguna se vio fallar antes de su código. Si eso importa, se pide en la consigna o se corre por etapas, con una prueba en rojo como condición para seguir.
- **El plan se corrigió en el camino, y quedó escrito.** El error CS0234 lo mostró una prueba del esqueleto, que estaba ahí para eso.

#### 5. Preguntas guía

- Vas a implementar una funcionalidad de cuatro historias. ¿Corrés `/speckit.implement` una vez o varias, y qué le escribís en cada corrida?
  *Pista:* la cita de la referencia sobre las etapas, en el primer bloque de la parte 2.
- El agente terminó y dice «102 de 102 en verde». ¿Qué mirás del informe antes de aceptar?
  *Pista:* el segundo bloque de la parte 2, y «Lo que dejó sin hacer» en la parte 4.
- ¿Cómo comprobás que una prueba que escribió el agente sirve para algo, si nació en verde?
  *Pista:* la falla provocada de la parte 4, y [T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2).
- El agente cambió los espacios de nombres que fijaba el plan. ¿Lo aceptás? ¿Dónde tiene que quedar escrito?
  *Pista:* el primer «qué no es» del primer bloque, y el error CS0234 en la parte 4.
- ¿Cuándo no aplica? En un cambio chico y local, donde una conversación con el agente o un plan corto alcanzan ([T-N8.0.3](#t-n8-0-3)); y cuando las tareas no están revisadas: implement ejecuta lo que dice la lista, con sus errores.
  *Pista:* la cita de Asana en el primer bloque de la parte 2.

#### 6. Criterios de calidad

Los cuatro primeros pares salen de EJ-N8.9; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Marcar como hechas las tareas que el entorno no dejó hacer | T066 y T080 sin marcar, y dicho en el informe |
| Corregir el plan en silencio cuando algo no compila | El cambio de espacios de nombres, anotado en `plan.md` y en el informe |
| Aceptar «todo en verde» | Correr la falla provocada: sin la base, 36 en rojo con un mensaje que nombra la causa, y la corrida termina con error |
| Contar las pruebas | Comprobar que cada criterio está nombrado en una prueba, y después armar la matriz ([T-N8.4.1](#t-n8-4-1)) |
| Ochenta tareas en una sola corrida, sin mirar nada en el medio | Una corrida por fase o por historia, con el resultado revisado antes de seguir |
| Seguir con listas de control sin contestar | Contestarlas antes, o dejar escrito por qué se sigue |

**Antipatrones.** Implementar sin haber revisado `tasks.md`; dejar que el agente marque lo que no probó; leer el diff en lugar del informe; tomar el verde como prueba de que las pruebas valen; pedir commits al agente sin revisar; correr el ciclo entero para un cambio de una línea.

**Puntos clave.**
- Implement ejecuta la lista: lo que la lista no dice, el agente lo decide, y lo tiene que decir.
- El comando controla las listas de control y el orden de las tareas; que las pruebas fallen primero hay que vigilarlo.
- El informe final se lee entero: pendientes, desvíos y lo que no se probó.
- Con implement termina el diseño; si el código cumple la spec lo dice la parte 2.

#### 7. Anexo

Implement no tiene plantilla: su artefacto es el código, con `tasks.md` marcado. Lo que sí se puede pedir y revisar es el informe final del agente. Esta tabla es criterio de esta guía, armada sobre el informe de EJ-N8.9:

| Parte del informe | Pregunta que la completa | En EJ-N8.9 |
| --- | --- | --- |
| Tareas | ¿Cuántas quedaron hechas, y cuáles no? | 78 de 80; T066 y T080 pendientes |
| Listas de control | ¿Cómo estaban, y qué hizo el agente? | 13 de 16 y 0 de 35; siguió y lo dijo |
| Pruebas | ¿Cuántas pasan, por proyecto y por clase? | 26 y 27 unitarias; 10 y 39 en los proyectos de integración, de las que 36 tocan la base |
| Falla provocada | ¿Qué pasa si falta lo que la prueba necesita? | 36 en rojo, con el nombre de la variable |
| Desvíos del plan | ¿Qué cambió del plan, por qué y dónde quedó escrito? | Espacios de nombres, en `plan.md` |
| Decisiones propias | ¿Qué decidió el agente sin que estuviera en la lista? | Panel con interactividad global; cuatro pruebas más |
| Sin probar | ¿Qué escribió y no pudo comprobar? | Los `Dockerfile`; el panel en un navegador |

**Lista de verificación.**
- [ ] `tasks.md` estaba revisado y las decisiones sobre analyze, aplicadas.
- [ ] Las listas de control estaban contestadas, o se dejó escrito por qué se sigue.
- [ ] La corrida se acotó a una fase o a una historia, o se justificó hacerla entera.
- [ ] Cada tarea marcada se hizo en el entorno; las que no, quedaron sin marcar.
- [ ] Cada desvío del plan está en `plan.md`.
- [ ] La falla provocada que pide la spec se corrió.
- [ ] Las pruebas se corrieron aparte del agente, con la orden del lector.

**Fuentes.** Las de [T-N8.3.1](#t-n8-3-1), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `README.md` (línea 107), `templates/commands/implement.md` (líneas 56-83, 149-154, 162-169) y `docs/reference/agentic-sdd.md` (líneas 125-145). W. Li y R. Batra, «Spec-driven development: The Good Parts - and what we learned after three months», Asana, 16/9/2026: https://asana.com/inside-asana/spec-driven-development. EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`, §1 a §4.

**Parte 2 · Las pruebas**

<a id="u-n8-4"></a>
## U-N8.4 Verificar contra la spec

Marca PPS: sin fuente en el Plan

**Qué es.** Implement dejó el código del alta de tramo, con 102 pruebas en verde y 78 de 80 tareas marcadas ([U-N8.3](#u-n8-3)). Ese verde no dice todavía que el código haga lo que pide la spec: dice que las pruebas que escribió el agente pasan. Este capítulo cierra el ciclo. Converge contrasta el código con la spec, el plan y las tareas, y agrega lo que falta. Después se corren las pruebas que la spec pidió y se arma la matriz criterio → prueba. Con eso, la persona revisa y firma. Y cuando lo que cambia es lo que se quiere, el cambio entra primero por la spec. Es la parte 2 de la guía, las pruebas: las de la guía 2 se aplican aquí, pedidas desde la spec.

**Para quién.** El practicante de cualquiera de los tres perfiles que tiene el código del alta de tramo hecho con un agente y tiene que decir si está terminado. Es el escenario E1 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «alta de un tramo con superficie y consulta de sólo lectura», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). El escenario E2, el alta de un bacheo sobre un tramo existente, entra aquí por un cambio que pide a E1: consultar un tramo por su código.

**Qué deja.** Corrés `/speckit.converge` hasta que informe «Converged», corrés las pruebas que pidió la spec y armás la matriz criterio → prueba sin filas vacías, con cada prueba vista en rojo, pedís desde la spec la prueba de punta a punta de la historia P1, revisás por criterios antes de firmar, y distinguís un defecto de implementación de un cambio de intención, que entra primero por la spec. Se comprueba con la prueba de identificación (la pregunta de cada sección, con el término tapado) y con los puntos 1, 4 y 6 de la definición de terminado del Plan de Trabajo de la PPS: «criterios de aceptación demostrados ante un compañero»; «revisada (…), integrada, y el sistema levanta desde cero»; «documentación y registro de avance al día». Los puntos 1 y 4 piden un compañero: son una exigencia del Plan al pasante, fuera del ciclo de Spec Kit.

**Qué hay que saber antes.**
- [U-N8.3](#u-n8-3) (esta guía): implement, y el repositorio que deja. Los pasos del ciclo van numerados de SK-0 a SK-9, como en [T-N8.1.3](#t-n8-1-3). En los comandos, la guía usa el punto (`/speckit.converge`); la forma de cada agente está en [T-N8.0.4](#t-n8-0-4).
- [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2) y [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) (guía 2): las pruebas unitarias y las de integración de la API en proceso; [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4): qué prueba lleva cada capa.
- [T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2) (guía 2): una prueba generada con IA se acepta después de verla en rojo.
- [U-N3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-2) (guía 1): el contrato OpenAPI de la API.
- [U-N5.5](../02-Pruebas/Pruebas.md#u-n5-5) (guía 2), sólo para la prueba de punta a punta del bloque de la guía 2.

**Cómo se lee.** Converge abre la parte 2 porque es el paso que cierra el ciclo, pero no corre pruebas: las pruebas se corren en [T-N8.4.1](#t-n8-4-1) y en el bloque de la guía 2, que va junto a la matriz. Después viene la revisión y la firma ([T-N8.4.3](#t-n8-4-3)), y al final el cambio que entra por la spec ([T-N8.4.2](#t-n8-4-2)), que devuelve el trabajo al principio del ciclo. El orden es de lectura, no de numeración.

**Ejemplo base: EJ-N8.9, converge y la matriz del alta de tramo.** Atraviesa el capítulo: [T-N8.4.4](#t-n8-4-4) usa sus tres vueltas de converge; [T-N8.4.1](#t-n8-4-1), su corrida y su matriz; [T-N8.4.3](#t-n8-4-3), lo que esas dos dejan abierto; [T-N8.4.2](#t-n8-4-2), el defecto que corrigió converge y el cambio de E2.
- **Estado:** AC, corrido entero el 2026-12-09. Implement, que también es de este ejemplo, está en [T-N8.3.3](#t-n8-3-3).
- **Qué demuestra:** converge hasta «Converged» (una tarea nueva en la primera vuelta, ninguna en la segunda); las pruebas pedidas en la spec, corridas, y la matriz criterio → prueba, con 18 cambios hechos a propósito para ver qué prueba se pone en rojo; y el cambio de E2 que baja desde la spec por el plan, las tareas, analyze, implement y una tercera vuelta de converge.
- **Precondiciones:** el repositorio que dejó implement ([T-N8.3.3](#t-n8-3-3)); Claude Code con los comandos que instala Spec Kit; el SDK de .NET 10 y una base PostGIS levantada, como dice `specs/001-alta-tramo/quickstart.md`; Python 3, para armar la matriz.
- **Resultado esperado:** «Converged» con `tasks.md` sin cambios; 118 pruebas en verde; una matriz de 28 filas sin filas vacías.
- **Dónde:** `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/` del repositorio de guías: `SALIDA.md`, §5 a §11, con las consignas y los informes literales del agente; `sesiones/`, cada sesión pasada a texto; `matriz/`, los guiones de la matriz.
- **Entorno de las salidas de este capítulo,** el 9/12/2026: Spec Kit 1.4.9 (`specify-cli`, etiqueta `v1.4.9`, commit `37ab63b`); el agente, Claude Code 2.1.310 con el modelo `claude-opus-5-5`, corrido sin interfaz interactiva (`claude -p`); el SDK de .NET 10.0.403 (imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); la base, `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Para EJ-N8.17, además, Docker Engine 29.10.1 y Docker Compose v5.8.1, `mcr.microsoft.com/dotnet/aspnet:10.0.14`, `mcr.microsoft.com/playwright:v1.62.1-noble` con el servidor `playwright@1.62.0`, y los paquetes `Microsoft.Playwright.NUnit` 1.62.0 y NUnit 4.3.2. La versión de Python con que se armó la matriz no quedó registrada: SIN VERIFICAR. Una corrida con un agente no es determinista: la misma consigna puede dar otro texto y otras decisiones. Los datos del caso y los valores de desarrollo son ILUSTRATIVOS. Desde aquí se dice «el entorno del capítulo».

**Temas.** [T-N8.4.4 Converge](#t-n8-4-4) · [T-N8.4.1 Verificación de conformidad](#t-n8-4-1) · [Las pruebas de la guía 2, pedidas desde la spec](#g5-pruebas) · [T-N8.4.3 Revisión humana y firma](#t-n8-4-3) · [T-N8.4.2 Deriva: el cambio entra por la spec](#t-n8-4-2)

```mermaid
flowchart LR
  K8["SK-8 · implement<br/>(U-N8.3)"] --> K9["SK-9 · converge<br/>T-N8.4.4"]
  K9 -->|"tareas nuevas en tasks.md"| K8
  K9 -->|"Converged"| P["pruebas corridas y matriz<br/>T-N8.4.1 · bloque de la guía 2"]
  P --> R{"revisión por criterios<br/>T-N8.4.3"}
  R -->|"falta algo"| K8
  R -->|"cambia lo que se quiere"| C
  R -->|"firma"| I["integrar"]
  C["cambia lo que se quiere<br/>T-N8.4.2"] --> S["spec.md, primero"]
  S --> PL["plan · tasks · analyze"]
  PL --> K8
```

<a id="t-n8-4-4"></a>
### T-N8.4.4 Converge

Paso: SK-9 · Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.9 (ver la apertura: las tres vueltas de converge)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace `/speckit.converge` (contrastar y completar), qué deja en el repositorio, cómo se lee su informe, cuándo se repite, y qué no puede ver aunque diga que no falta nada.

**Qué se necesita.** El código que dejó implement sobre el `tasks.md` actual ([T-N8.3.3](#t-n8-3-3)): el comando no corre antes de eso.

Implement marca tareas, y una tarea marcada no prueba nada: la marcó el mismo agente que escribió el código. Converge es el paso que vuelve a mirar el código contra lo que se pidió. El agente lee la spec, el plan, las tareas y la constitución, recorre el código y, si encuentra algo que falta o que contradice lo pedido, lo agrega como tarea nueva al final de `tasks.md`; si no encuentra nada, informa «Converged» y no toca ningún archivo. Implement y converge se repiten hasta ese «Converged». En el alta de tramo, la primera vuelta encontró algo que ninguna de las 102 pruebas había encontrado: el panel repetía una regla del dominio. Lo que converge no hace es correr las pruebas, y eso define lo que su «Converged» quiere decir.

#### 2. Definición

**¿Quién dice que el ciclo terminó, y contra qué lo mide?**

**Respuesta: `/speckit.converge` (contrastar y completar), que dice cuándo terminó el ciclo de Spec Kit (implement ↔ converge), no la funcionalidad: el agente compara el código, tal como está, con la spec, el plan, las tareas y la constitución, y o bien informa «Converged» sin tocar nada, o bien agrega al final de `tasks.md` las tareas que faltan, para que implement las haga; implement y converge se repiten hasta «Converged».**

Resuelve que «terminado» no dependa de las marcas que puso el agente. El comando se describe así: «Assess the current codebase against the feature's spec, plan, and tasks, then append any remaining unbuilt work as new tasks to tasks.md so implement can complete it» (evaluar el código actual frente a la spec, el plan y las tareas, y agregar a `tasks.md`, como tareas nuevas, lo que quede sin construir, para que implement lo complete). Toma la spec, el plan y las tareas como «sole source of intent» (la única fuente de lo que se quiere), con la constitución como regla que manda. Tres reglas del comando ordenan todo lo demás:
- **Las marcas no son prueba.** Revisa cada tarea, esté marcada o no: «completion claims are not evidence» (lo que dice que algo está hecho no es evidencia).
- **Sólo agrega.** «The command's **only** write is appending a new `## Phase N: Convergence` section to `tasks.md`» (lo único que escribe es una sección nueva al final de `tasks.md`). No toca la spec, ni el plan, ni el código, ni las tareas que ya estaban. Si no falta nada, deja `tasks.md` «byte-for-byte unchanged» (igual byte a byte, sin siquiera un encabezado vacío).
- **La constitución manda.** Cada hallazgo se clasifica en uno de cuatro tipos: falta (`missing`), incompleto (`partial`), contradice (`contradicts`) o no pedido (`unrequested`). Lo que viola un principio obligatorio de la constitución es CRITICAL.

El `README.md` de Spec Kit cierra el ciclo mínimo con este paso: «Repeat implement and converge until convergence reports `Converged`» (repetí implement y converge hasta que converge informe «Converged»). La referencia agrega: «Each pass finds fewer items» (cada pasada encuentra menos). **Qué no es:**
- **Correr las pruebas.** El archivo del comando no trae la palabra «test» (`grep -ci test`: 0). Lee el código: el comando no le pide compilarlo ni ejecutarlo. En EJ-N8.9, además, la consigna le prohibía correr `dotnet`, y el informe lo dice: «Ninguna prueba se ejecutó en esta revisión». Las pruebas se corren en [T-N8.4.1](#t-n8-4-1).
- **La revisión de la persona.** Cuando informa «Converged», el comando recomienda el paso siguiente: «recommend proceeding to review / opening a PR» (pasar a la revisión o abrir el PR, el pedido de integrar la rama). La revisión viene después, y es de la persona ([T-N8.4.3](#t-n8-4-3)). «Converged» no dice que la funcionalidad esté terminada: eso lo dice la firma.
- **Analyze.** Analyze compara los documentos entre sí, antes de implementar ([T-N8.3.4](#t-n8-3-4)). Converge compara el código con los documentos, después. Comparar los documentos entre sí es de analyze: converge no vuelve tarea un texto viejo de `tasks.md` ni lo corrige, aunque puede mencionarlo, como en la vuelta 3 de EJ-N8.9 ([T-N8.4.2](#t-n8-4-2)).
- **Un diff.** «This is **not** a diff tool and does **not** track changes» (no compara versiones ni sigue cambios): mira el estado presente del código, sin git y sin historia.

**¿Qué queda afuera cuando el agente informa que no falta nada?**

**Respuesta: lo que ningún artefacto pide, lo que sólo se sabe corriendo el sistema, y lo que ya figura como tarea: «Converged» quiere decir que el agente, leyendo, no encontró brechas dentro del alcance que nombran la spec, el plan y las tareas.**

Resuelve leer bien el resultado. El comando acota su revisión a los archivos que nombran el plan y las tareas, y a lo que describe cada requisito: «Bound the assessment to these — do **not** infer scope beyond what the artifacts define» (limitá la revisión a eso; no amplíes el alcance más allá de lo que definen los artefactos). Lo que pide correr algo, como levantar el sistema, lo lee y no lo comprueba; y lo que ya es una tarea pendiente no lo agrega otra vez. **Qué no es:**
- **Que las pruebas pasen.** Lo dice la corrida, no converge.
- **Que cada criterio esté protegido.** El informe de la segunda vuelta dice que cada criterio «tiene al menos una prueba que lleva su nombre». Que esa prueba falle cuando el criterio se rompe lo dice la matriz ([T-N8.4.1](#t-n8-4-1)), y en EJ-N8.9 hay un criterio con la fila llena que no se protege en su capa.

El artefacto que deja esta sección es el resultado de converge: «Converged» con `tasks.md` sin cambios, o una fase `Convergence` con tareas nuevas, que vuelven a implement. La pregunta siguiente lo usa: con el código «Converged», cómo se sabe que hace lo que la spec pide ([T-N8.4.1](#t-n8-4-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Dos vueltas sobre el alta de tramo: la primera agrega T081 (el panel repetía una regla del dominio), implement la hace y la segunda informa «Converged» | C1: en B no hay este paso (abajo) |
| E2 | La tercera vuelta, después del cambio que pide E2 (consultar un tramo por su código): «Converged» sobre los 28 criterios ([T-N8.4.2](#t-n8-4-2)) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B) no hay un paso que contraste el código con un documento escrito antes: el cierre es la revisión del compañero contra la definición de terminado. La tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) las pone lado a lado.

#### 4. Ejemplos concretos

**EJ-N8.9** (ver la apertura). Esta sección usa sus tres vueltas de converge (`SALIDA.md`, §5, §7 y §8.4) y la vuelta de implement que hay entre las dos primeras (§6). Precondiciones: el repositorio después de implement, con 78 de 80 tareas marcadas. Resultado esperado: una tarea nueva en la primera vuelta y «Converged» en la segunda. Versiones y entorno: los del capítulo (la apertura).

**SK-9, en el chat del agente, desde la raíz del repositorio.** La misma consigna en las tres vueltas:

```text
/speckit-converge Sin interfaz interactiva: no puedo contestarte en vivo. No levantes contenedores ni corras `docker` ni `dotnet`. No hagas commit.
```

La consigna le prohíbe `docker` y `dotnet` por el entorno de esta corrida; el comando, por su cuenta, no pide correr nada.

**Vuelta 1: una tarea nueva.** El informe empieza por la tabla de hallazgos (literal, `SALIDA.md` §5):

```markdown
| ID | Tipo | Severidad | Origen | Evidencia | Qué falta |
|----|------|-----------|--------|-----------|-----------|
| F1 | contradicts | CRITICAL | Constitución III | `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor`: el enlace «Ver los tramos de la ruta» saca la ruta con `tramo.Codigo[..6]`. Así el panel repite la regla de FR-004 (`CodigoDeTramo.Ruta`), que tiene que estar solo en el centro. Además, T075 no pide ese enlace. | Quitar el enlace (T081). La consulta por ruta sigue en el menú. |

Lo marqué CRITICAL porque la regla del skill pone así toda violación de un principio de la constitución. En la práctica pesa poco: es un enlace de navegación y no valida nada. No se puede arreglar agregando la ruta a `TramoRespuesta`, porque FR-019 limita la respuesta a cinco datos. Por eso la solución es quitar el enlace.
```

El principio III de la constitución dice: «Ni la API ni el panel duplican una regla: si la necesitan, la piden al centro». La tarea que agregó, al final de `tasks.md`:

```markdown
## Phase 7: Convergence

- [X] T081 CRITICAL: Quitar de `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` el enlace «Ver los tramos de la ruta» que deriva la ruta en el panel con `tramo.Codigo[..6]` (repite la regla de FR-004 / `CodigoDeTramo.Ruta`, que es del centro, y T075 no lo pide); la página muestra sólo los cinco datos y «no encontrado», y la consulta por ruta sigue disponible desde el menú (`TramosDeRuta.razor`) per Constitution III (contradicts)
```

La `[X]` la puso después implement, en la vuelta 2; converge la escribió sin marcar. Las 102 pruebas estaban en verde: ninguna miraba el panel.

**Implement, otra vez.** Con la misma consigna de [T-N8.3.3](#t-n8-3-3), `/speckit.implement` hizo T081 y nada más: sacó el enlace, y las 102 pruebas siguieron en verde.

**Vuelta 2: «Converged».** Del informe (literal, `SALIDA.md` §7):

```markdown
## Resultado: no hay tareas nuevas (`converged`)

✅ **El código cumple lo que piden la spec, el plan y las tareas.** No encontré ninguna brecha nueva, así que `tasks.md` quedó sin tocar. Tampoco creé ni modifiqué código ni hice commit.
```

Y más abajo: «Todo lo que digo sale de leer el código y las pruebas, no de ejecutarlas. Ninguna prueba se ejecutó en esta revisión». `tasks.md` quedó igual byte a byte. Dos vueltas para E1.

**Vuelta 3, después del cambio de E2** (`SALIDA.md` §8.4): «Converged» otra vez, sobre los 28 criterios. El cambio y su recorrido están en [T-N8.4.2](#t-n8-4-2).

**Lo que converge no devolvió.** Antes de implementar, la segunda corrida de analyze había dejado cuatro hallazgos graves abiertos, y la persona decidió implementar con ellos, esperando que converge los devolviera si el código no los cumplía ([T-N8.3.4](#t-n8-3-4)). Ninguna de las tres vueltas los devolvió como tarea. Uno se puede mirar sin correr nada: los `GET` pueden responder 403 y el contrato no lo declara. En `specs/001-alta-tramo/contracts/openapi.yaml`, los dos `GET` de un tramo declaran 200, 401 y 404, el de los tramos de una ruta declara 200 y 401, y ninguno declara 403; y la prueba `Un_usuario_sin_rol_conocido_recibe_403`, en verde en la corrida de [T-N8.4.1](#t-n8-4-1), pide `GET /rutas/RN9999/tramos` y recibe 403. El código y el contrato no dicen lo mismo, y converge informó «Converged».

**Lo que se ve.**
- **Converge encontró lo que ninguna prueba miraba.** La regla repetida en el panel no rompía ninguna prueba: rompía un principio de la constitución.
- **Sólo escribió en `tasks.md`.** La corrección la hizo implement, en otra vuelta.
- **No repite lo pendiente.** T066 y T080 (levantar el sistema con `docker compose`) siguieron sin marcar, y el informe lo dice: «Como ya existen como tareas, no las dupliqué».
- **«Converged» no es «sin pendientes».** Lo que pide correr algo y lo que el agente no vio al leer quedan para la corrida, la matriz y la revisión.

#### 5. Preguntas guía

- Converge agregó tres tareas. ¿Qué hacés antes de volver a correrlo?
  *Pista:* la cita del `README.md` en el primer bloque de la parte 2, y «Implement, otra vez» en la parte 4.
- El informe dice «Converged». ¿Qué le falta a ese resultado para que la funcionalidad esté terminada?
  *Pista:* el segundo bloque de la parte 2, y «Lo que converge no devolvió» en la parte 4.
- El informe marca un hallazgo CRITICAL que, según el mismo agente, «pesa poco». ¿Cómo decidís si lo corregís?
  *Pista:* la tercera regla del primer bloque de la parte 2, y el principio III citado en la parte 4.
- Analyze te había dejado cuatro hallazgos abiertos. ¿Alcanza con que converge no los devuelva para darlos por resueltos?
  *Pista:* «Lo que converge no devolvió», en la parte 4.
- ¿Cuándo no aplica? Antes de implement (el comando no corre si implement no corrió sobre el `tasks.md` actual), y en un cambio chico que no tiene spec ni tareas ([T-N8.0.3](#t-n8-0-3)): sin artefactos no hay contra qué comparar.
  *Pista:* el «Qué se necesita» de la parte 1.

#### 6. Criterios de calidad

Los tres primeros pares salen de EJ-N8.9; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Dar por terminada la funcionalidad porque implement marcó las tareas | Correr converge, que no se fía de las marcas |
| Corregir a mano lo que converge encontró, sin tarea | Dejar que converge agregue T081, que implement la haga y que las pruebas sigan en verde |
| Leer «Converged» como «las pruebas pasan» | «Converged» y, aparte, la corrida y la matriz ([T-N8.4.1](#t-n8-4-1)) |
| Correr converge una vez y seguir, aunque haya agregado tareas | Repetir implement y converge hasta «Converged» |
| Esperar que converge resuelva lo que dejó abierto analyze | Volver a mirar esos hallazgos en la revisión ([T-N8.4.3](#t-n8-4-3)) |

**Antipatrones.** Correr converge antes de implement; editar a mano la fase `Convergence` que agregó; borrar una tarea de convergencia porque «pesa poco», sin dejar escrito por qué; pedirle a converge que corrija la spec para que coincida con el código; tomar su informe como la revisión de la persona.

**Puntos clave.**
- Converge compara el código con la spec, el plan, las tareas y la constitución; no corre pruebas.
- Sólo escribe en `tasks.md`, al final; si no falta nada, no toca nada.
- Implement y converge se repiten hasta «Converged».
- «Converged» dice lo que el agente no encontró leyendo; lo demás lo dicen la corrida y la revisión.

#### 7. Anexo

Converge no tiene plantilla: su artefacto es la fase `Convergence` de `tasks.md` y su informe. El informe empieza por una tabla de hallazgos, con las columnas que fija el comando («Convergence Findings»). Esta es la tabla comentada (las preguntas son criterio de esta guía):

| Columna | Pregunta que la completa | En la vuelta 1 de EJ-N8.9 |
| --- | --- | --- |
| `ID` | ¿Cómo se nombra el hallazgo en el informe? | F1 |
| `Gap Type` | ¿Falta, está incompleto, contradice lo pedido o no fue pedido? | `contradicts` |
| `Severity` | ¿Viola la constitución, bloquea la historia P1, o es menor? | CRITICAL (constitución) |
| `Source` | ¿De qué requisito, criterio, decisión del plan o principio sale? | Constitución III |
| `Evidence` | ¿En qué archivo, y qué se ve ahí? | `Tramo.razor`, `tramo.Codigo[..6]` |
| `Remaining Work` | ¿Qué hay que hacer? Es la tarea que se agrega | Quitar el enlace (T081) |

Debajo, el comando pide un resumen: cuántos requisitos, decisiones del plan y principios revisó, y cuántos hallazgos de cada tipo y severidad. La tarea que agrega sigue la forma `- [ ] T0nn <qué hacer> per <origen> (<tipo>)`.

**Lista de verificación.**
- [ ] Implement corrió sobre el `tasks.md` actual antes de converge.
- [ ] Cada tarea que agregó converge la hizo implement, en otra vuelta.
- [ ] Se repitió hasta «Converged», y `tasks.md` quedó sin cambios en la última vuelta.
- [ ] Cada hallazgo CRITICAL está corregido, o queda escrito por qué no.
- [ ] Lo que dejó abierto analyze y converge no devolvió está anotado para la revisión.
- [ ] Nadie leyó «Converged» como «las pruebas pasan».

**Fuentes.** Consultadas el 9/12/2026.
- Spec Kit (GitHub), etiqueta `v1.4.9`, commit `37ab63b`: https://github.com/github/spec-kit/tree/v1.4.9. Licencia MIT, «Copyright GitHub, Inc.». En esta sección: `templates/commands/converge.md` (líneas 2, 59-69, 73-83, 142-143, 147-148, 156-163, 176 y 239), `docs/reference/agentic-sdd.md` (líneas 147-158) y `README.md` (línea 121).
- EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`, §5 a §8.4; `specs/001-alta-tramo/tasks.md`, la fase 7; `specs/001-alta-tramo/contracts/openapi.yaml`; `.specify/memory/constitution.md`, principio III.



<a id="t-n8-4-1"></a>
### T-N8.4.1 Verificación de conformidad

Marca PPS: sin fuente en el Plan (ruta C: esencial; el contrato OpenAPI en el pipeline, opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.9 (ver la apertura: la corrida y la matriz)

#### 1. Resumen ejecutivo

**Qué se aprende.** A correr las pruebas que pidió la spec y a armar la matriz criterio → prueba: una fila por criterio, con la prueba que lo cubre, la clase de prueba que pide la spec, cómo terminó la corrida y si la prueba se vio en rojo con el criterio roto a propósito. Y a leer una fila llena que no protege nada.

**Qué se necesita.** Una spec que pida las pruebas ([T-N8.2.2](#t-n8-2-2)), el código después de converge ([T-N8.4.4](#t-n8-4-4)) y la base de pruebas levantada.

Converge dijo «Converged» leyendo. Esta sección corre. La spec del alta de tramo pidió sus pruebas: cada criterio, con su prueba, y cada prueba con el nombre del criterio que cubre. Eso permite armar una tabla que diga, para cada criterio, qué prueba lo cubre y cómo terminó. Pero una prueba con el nombre correcto puede no comprobar nada, así que la matriz de esta guía suma una columna: se rompe el criterio a propósito y se mira si la prueba se pone en rojo. En el alta de tramo, de 28 criterios, 21 se vieron en rojo, 7 no se probaron así, y uno tenía la fila llena y una prueba que no lo protegía en su capa.

#### 2. Definición

**¿Cómo sé que lo que produjo el agente hace lo que la spec pide?**

**Respuesta: corriendo las pruebas que la spec pidió y armando la matriz criterio → prueba: cada criterio de aceptación en una fila, con la prueba que lo cubre, la clase de prueba pedida, el resultado de la corrida y si se la vio en rojo; ninguna fila vacía.**

Resuelve que «hace lo que la spec pide» tenga una respuesta que se pueda mirar fila por fila. La matriz es **criterio de esta guía**. Su ancla en Spec Kit es la tabla de cobertura de analyze, «Coverage Summary Table», que cruza cada requisito con las tareas que lo cubren ([T-N8.3.4](#t-n8-3-4)); la matriz lleva esa idea de las tareas a las pruebas corridas. Para que haya pruebas, la spec las tiene que pedir: Spec Kit genera tareas de prueba sólo si la spec las pide o si se pide TDD ([T-N8.2.2](#t-n8-2-2)). La spec del alta de tramo las pidió así (`FR-013`):

> Cada criterio de aceptación de esta especificación (`CA-1.1` a `CA-3.10`) DEBE quedar cubierto por al menos una prueba automatizada que se pueda ejecutar con un único comando, y cada prueba DEBE nombrar el criterio que cubre para poder trazarla.

Cada criterio lleva, además, la clase de prueba que lo cubre: `[U]`, unitaria, sin base ni pantalla, y `[I]`, de integración contra PostGIS. Es la regla de la guía 2: la prueba depende de la capa ([T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4)). **Qué no es:**
- **Juzgar si el código es bueno.** La matriz dice si el código hace lo que pide la spec. Si está bien escrito, si se lee o si conviene otro diseño son otras preguntas.
- **Converge.** Converge lee el código y no corre nada ([T-N8.4.4](#t-n8-4-4)). La matriz sale de una corrida.
- **Contar pruebas.** «118 de 118 en verde» dice que pasan. Que los 28 criterios aparezcan en algún nombre de prueba dice que están nombrados. Ninguna de las dos cosas dice que cada criterio esté cubierto: eso lo dice la fila.

**¿Qué le falta a una fila llena para que valga?**

**Respuesta: haber visto su prueba en rojo con el criterio roto a propósito, y otra vez en verde al reponerlo.**

Resuelve el falso verde fila por fila: una prueba que pasa aunque el criterio esté roto. `SALIDA.md` lo dice así: «Una fila con una prueba que se llama `CA_x_y` no dice que la prueba proteja el criterio: una prueba sin `Assert` también la llena». Es la regla de [T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2) (toda prueba generada con IA se acepta después de verla en rojo), aplicada a cada fila de la matriz. En EJ-N8.9, cada criterio se rompió con un **mutante**: un cambio de una línea en el código, hecho a propósito para que el criterio deje de cumplirse. Un guion aplica uno por vez, corre la suite entera y anota qué pruebas quedan en rojo. **Qué no es:**
- **Probar todo.** Un mutante prueba un modo de romper el criterio, no todos.
- **Una regla de Spec Kit.** Spec Kit no pide ver las pruebas en rojo. Es la regla de la guía 2, que la guía 5 aplica.

El artefacto que deja esta sección es la matriz criterio → prueba, con su columna de rojo. La usan el bloque de la guía 2, que suma la prueba de punta a punta de la historia P1 ([Las pruebas de la guía 2](#g5-pruebas)), y la revisión, que la recorre antes de firmar ([T-N8.4.3](#t-n8-4-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La matriz del alta y la consulta de tramos: 24 criterios en E1, cada uno con su clase de prueba | C1: abajo |
| E2 | El cambio que pide E2 suma cuatro filas (CA-3.7 a CA-3.10), con sus pruebas y sus mutantes ([T-N8.4.2](#t-n8-4-2)) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2. La suite que corre la CI en la demostración desde cero (E4) es de la guía 2 ([U-N5.8](../02-Pruebas/Pruebas.md#u-n5-8)) | — |

En C1 hay diferencia. En la línea tradicional (B), los criterios de la historia se demuestran ante un compañero, y las pruebas salen de la historia y de la tarea 8 del Plan ([U-N5.6](../02-Pruebas/Pruebas.md#u-n5-6)). En C, los casos salen de la spec y se trazan en la matriz. En las dos se ve cada prueba en rojo antes de darla por buena; en C, además, toda prueba generada con IA, antes de aceptarla.

#### 4. Ejemplos concretos

**EJ-N8.9** (ver la apertura). Esta sección usa la corrida después de la tercera vuelta de converge y la matriz (`SALIDA.md`, §9 y §10), y la carpeta `matriz/`. Precondiciones: el repositorio después del cambio de E2, la base de pruebas levantada y Python 3. Resultado esperado: 118 pruebas en verde y 28 filas sin filas vacías. Versiones y entorno: los del capítulo (la apertura).

**La corrida, desde la raíz del repositorio**, con la base levantada (`docker compose up -d db`, como dice `quickstart.md`) y sin tocar nada. Guarda los resultados en archivos `.trx`, el formato de resultados de `dotnet test`:

```bash
export TRAMOS_PRUEBAS_DB="Host=localhost;Port=5432;Database=tramos_pruebas;Username=tramos;Password=tramos"
dotnet test EJ-N1.11-Esqueleto.slnx --logger trx --results-directory .trx
grep -rhoE 'CA_[0-9]_[0-9]+' tests | sort -u | wc -l
```

Los valores de la base son de desarrollo e ILUSTRATIVOS. La salida (sólo las cuatro líneas de resumen, como en `SALIDA.md` §9):

```text
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 75 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 80 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    48, Skipped:     0, Total:    48, Duration: 6 s - Tramos.WebAPI.Tests.dll (net10.0)

28
```

118 en verde, y los 28 criterios nombrados en alguna prueba.

**La matriz.** Tres órdenes, desde la raíz:

```bash
python3 matriz/trx-a-tsv.py .trx > pruebas.tsv
bash matriz/mutar.sh > mutantes.log
python3 matriz/matriz.py specs/001-alta-tramo/spec.md pruebas.tsv mutantes.log
```

Los tres guiones de apoyo, enteros. `trx-a-tsv.py` pasa los `.trx` a una lista:

```python
# trx-a-tsv.py <carpeta con .trx> > pruebas.tsv: una línea por caso corrido (clase, método, resultado), separada por tabuladores.
import glob,sys,xml.etree.ElementTree as ET
ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
for f in sorted(glob.glob(sys.argv[1]+'/*.trx')):
    r=ET.parse(f).getroot()
    clase={d.get('id'):d.find('t:TestMethod',ns).get('className').split('.')[-1] for d in r.iterfind('.//t:UnitTest',ns)}
    for u in r.iterfind('.//t:UnitTestResult',ns):
        print(clase[u.get('testId')],u.get('testName'),u.get('outcome'),sep='\t')
```

`mutar.sh` aplica cada mutante sobre una copia del repositorio y corre la suite:

```bash
#!/bin/bash
# mutar.sh [mutantes.tsv]: desde la raíz del repositorio, con el SDK de .NET y TRAMOS_PRUEBAS_DB definida.
# Copia el repositorio a /tmp/m, aplica cada mutante (un cambio de una línea, con sed), corre la suite entera,
# anota qué pruebas quedan en rojo y deja el archivo como estaba. El repositorio no se toca.
set -u
LISTA=$(readlink -f "${1:-matriz/mutantes.tsv}")
rm -rf /tmp/m && mkdir -p /tmp/m && tar --exclude=bin --exclude=obj --exclude=.git -cf - . | tar -xf - -C /tmp/m
cd /tmp/m
dotnet build EJ-N1.11-Esqueleto.slnx -v q -nologo 2>&1 | tail -2
while IFS=$'\t' read -r id f expr crit; do
  cp "$f" /tmp/orig.cs; sed -i "$expr" "$f"
  if cmp -s "$f" /tmp/orig.cs; then echo "== $id NO APLICO ($crit)"; continue; fi
  echo "== $id $crit"; diff /tmp/orig.cs "$f" | grep '^[<>]' | sed 's/^/   /'
  dotnet test EJ-N1.11-Esqueleto.slnx -nologo 2>&1 | grep -E '^\s+Failed |^Failed!|^Passed!|error CS' | sed -E 's/ \[[0-9]+ m?s\]//; s/, Duration.*//'
  cp /tmp/orig.cs "$f"
done < "$LISTA"
echo "== fin $(date -Iseconds)"
```

`matriz.py` arma una fila por criterio de la spec:

```python
# matriz.py <spec.md> <pruebas.tsv> <mutantes.log>: una fila por criterio de la spec, con sus pruebas, cómo terminaron y con qué mutante se vieron en rojo.
import re,sys,collections
spec=open(sys.argv[1]).read()
crit=re.findall(r'\*\*(CA-\d+\.\d+)\*\* ((?:\[[UI]\])+)',spec)
tests=collections.defaultdict(list)
for l in open(sys.argv[2]):
    cls,name,out=l.rstrip('\n').split('\t')
    m=re.match(r'CA_(\d+)_(\d+)_',name)
    if m: tests['CA-%s.%s'%m.groups()].append((cls,re.sub(r'\(.*','',name),out))
rojo=collections.defaultdict(set); mut=None
for l in open(sys.argv[3]):
    m=re.match(r'== (M\d+) ',l)
    if m: mut=m.group(1); continue
    m=re.match(r'\s+Failed (CA_(\d+)_(\d+)_\S+)',l)
    if m and mut: rojo['CA-%s.%s'%(m.group(2),m.group(3))].add(mut)
capa={'CodigoDeRutaTests':'U','CodigoDeTramoTests':'U','ConsultarTramosTests':'U','DarDeAltaTramoTests':'U','ReferenciasDeApplicationTests':'U','ReferenciasDelDominioTests':'U','TramoTests':'U','ValidadorDeFormaDelAltaTests':'U',}
print('| Criterio | Clase pedida | Pruebas (clase · método) | Corrida | Vista en rojo |')
print('| --- | --- | --- | --- | --- |')
vacias=0
for c,tag in crit:
    ts=sorted(set(tests.get(c,[])))
    if not ts: vacias+=1
    nom='<br>'.join('%s · `%s` (%s)'%(cl,n,capa.get(cl,'I')) for cl,n,o in ts) or '**VACÍA**'
    res=collections.Counter(o for _,_,o in tests.get(c,[]))
    print('| %s | %s | %s | %s | %s |'%(c,tag,nom,', '.join('%d %s'%(v,k) for k,v in res.items()) or '—',', '.join(sorted(rojo[c])) or '—'))
print('\nfilas: %d; vacías: %d'%(len(crit),vacias),file=sys.stderr)
```

Los mutantes están en `matriz/mutantes.tsv`, uno por línea: id, archivo, el cambio en forma de `sed` y el criterio que rompe. Tres de los 18:

```text
M11	src/EJ-N1.11.Tramos.Application/Tramos/DarDeAltaTramo.cs	s#motivos.Add(RutaInexistente(codigo.Ruta));#{ }#	CA-2.9: no se mira si la ruta existe
M12	src/EJ-N1.11.Tramos.Application/Tramos/DarDeAltaTramo.cs	s#motivos.Add(CodigoExistente(codigo));#{ }#	CA-2.8: no se consulta si el código ya existe
M17	src/EJ-N1.11.Tramos.WebAPI/Tramos/TramosEndpoints.cs	35,36s#.RequireAuthorization(AutenticacionDeTramos.PuedeConsultar)#.AllowAnonymous()#	CA-3.10: se consulta por código sin usuario identificado
```

M11 y M12 borran la línea que agrega el motivo de rechazo; M17 deja entrar sin usuario a la consulta por código.

**El resultado.** 28 filas, ninguna vacía; cada criterio tiene las clases de prueba que pide la spec. Seis de las filas (la tabla entera, en `SALIDA.md` §10):

| Criterio | Clase pedida | Pruebas (clase · método) | Corrida | Vista en rojo |
| --- | --- | --- | --- | --- |
| CA-1.1 | [U][I] | AltaTests · `CA_1_1_Alta_valida_responde_201_y_guarda_el_tramo_de_la_ruta` (I)<br>DarDeAltaTramoTests · `CA_1_1_Pedido_valido_se_acepta_con_identificador_y_los_mismos_datos` (U) | 2 Passed | — |
| CA-2.7 | [U] | DarDeAltaTramoTests · `CA_2_7_Con_codigo_de_formato_invalido_no_se_consultan_los_repositorios` (U)<br>DarDeAltaTramoTests · `CA_2_7_Ruta_inexistente_codigo_repetido_y_progresivas_se_informan_todos_juntos` (U)<br>RechazoDelAltaTests · `CA_2_7_Varias_reglas_incumplidas_responden_422_con_todos_los_motivos` (I)<br>TramoTests · `CA_2_7_Varias_reglas_incumplidas_se_informan_todas_juntas` (U) | 4 Passed | M01, M03, M05, M11, M12 |
| CA-2.8 | [I] | RechazoDelAltaTests · `CA_2_8_Codigo_repetido_se_rechaza_con_422_y_el_existente_no_cambia` (I) | 2 Passed | M01 |
| CA-2.9 | [I] | RechazoDelAltaTests · `CA_2_9_Tramo_de_una_ruta_inexistente_se_rechaza_con_422` (I) | 1 Passed | M11 |
| CA-3.7 | [U][I] | ConsultaTests · `CA_3_7_Por_codigo_devuelve_exactamente_los_cinco_datos_publicos` (I)<br>ConsultarTramosTests · `CA_3_7_Por_codigo_normaliza_y_devuelve_el_tramo` (U) | 4 Passed | M01, M16, M18 |
| CA-3.10 | [I] | ConsultaTests · `CA_3_10_Sin_usuario_identificado_recibe_401_por_codigo` (I) | 1 Passed | M17 |

(U) = proyecto de pruebas de Domain o de Application; (I) = de Infrastructure o de WebAPI, contra la base. «Corrida» cuenta los casos que corrieron: un método con varios casos cuenta cada uno.

**Cómo se lee una fila.** CA-2.9 está bien: M11 deja de mirar si la ruta existe, y su prueba se pone en rojo. CA-1.1 tiene sus dos pruebas en verde y ningún mutante: nadie la vio fallar. Son 7 así: CA-1.1, CA-1.5, CA-2.12, CA-3.1, CA-3.2, CA-3.4 y CA-3.6.

**La fila llena que no protege: CA-2.8.** M12 hace que el caso de uso no consulte si el código ya existe. La prueba de CA-2.8 siguió en verde. El mutante lo encontró una prueba de CA-2.7, la que junta varios motivos de rechazo. Lo que lo explica, por lectura del código y sin medirlo (`SALIDA.md` §10): el índice único de la base rechaza igual el código repetido, y la API lo traduce al mismo 422. La fila está llena y la prueba pasa, pero no protege lo que el criterio pide en la capa de Application. La columna «vista en rojo» de CA-2.8 dice M01, que rompe otra cosa (la normalización del código).

**Lo que la corrida no explica.** Con M01 y con M14, la primera corrida de la solución entera dio 35 pruebas de WebAPI en rojo; corrido solo, con el mismo mutante, el proyecto dio 5 y 1, dos veces. La tabla usa esas. La causa de las 35 no se buscó: SIN VERIFICAR.

**El contrato en la suite.** Las pruebas de contrato de la API (`ContratoOpenApiTests`, en WebAPI.Tests) corren en la misma suite. Llevarlas al pipeline de la CI es opcional y se hace con la guía 2 y el complemento de Entorno ([U-N5.8](../02-Pruebas/Pruebas.md#u-n5-8), [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)).

**Lo que se ve.**
- **Ninguna fila vacía no alcanza.** Con 28 filas llenas, una no protege su criterio en su capa y siete no se vieron fallar.
- **La columna de rojo es la que trabaja.** Sin ella, la matriz es una lista de nombres.
- **Los SC no tienen fila.** La matriz del ejemplo trae una fila por criterio de aceptación. Los `SC-###` de la spec (los resultados medibles) no tienen la suya, y uno, SC-002, es una medida de uso que una prueba automática no mide. Criterio de esta guía: una fila por `SC-###` que se pueda probar, y la marca «demostración» en los que no.

#### 5. Preguntas guía

- Tu spec tiene 30 criterios y `grep` encuentra 30 nombres distintos en las pruebas. ¿Qué te falta para decir que la funcionalidad cumple la spec?
  *Pista:* el tercer «qué no es» del primer bloque de la parte 2, y el segundo bloque.
- ¿Cómo rompés a propósito un criterio sin tocar el repositorio de trabajo?
  *Pista:* el comentario de cabecera de `mutar.sh`, en la parte 4.
- La fila de CA-2.8 está llena y su prueba pasa. ¿Qué harías antes de firmar?
  *Pista:* «La fila llena que no protege», en la parte 4.
- Un criterio dice `[U][I]` y sólo tiene la prueba de integración. ¿Está cubierto?
  *Pista:* la clase pedida, en el primer bloque de la parte 2, y [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4).
- ¿Cuándo no aplica? Cuando la spec no pidió pruebas: no hay tareas de prueba que trazar, y la matriz sale vacía; hay que pedirlas en la spec ([T-N8.2.2](#t-n8-2-2)). Y en un cambio chico sin spec ([T-N8.0.3](#t-n8-0-3)).
  *Pista:* la cita de Spec Kit sobre las tareas de prueba, en el primer bloque de la parte 2.

#### 6. Criterios de calidad

Los cuatro primeros pares salen de EJ-N8.9; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| «118 de 118 en verde» como prueba de que se cumple la spec | Una fila por criterio, con su prueba y su resultado |
| Una fila llena con una prueba que nunca falló | La fila con el mutante que la puso en rojo |
| CA-2.8 dada por cubierta porque la fila está llena | CA-2.8 con una prueba de Application que se ponga en rojo con M12 |
| Una corrida rara (35 en rojo) usada sin decirlo | La corrida repetida, y la rara anotada SIN VERIFICAR |
| Una matriz que sólo nombra criterios de aceptación | Las filas de los `SC-###` que se pueden probar, y los demás marcados «demostración» |
| La matriz hecha a mano, sin la corrida que la sostiene | La matriz armada desde los `.trx` de una corrida con fecha |

**Antipatrones.** Pedir las pruebas después del código, cuando la spec ya no las pide; dejar que el agente arme la matriz sin correr nada; aceptar una fila porque la prueba tiene el nombre del criterio; contar los criterios nombrados y no los vistos en rojo; mezclar en una fila la prueba de otra capa que la que pide la spec.

**Puntos clave.**
- Verificar es correr las pruebas que pidió la spec y llenar la matriz, no leer el código.
- Una fila por criterio, ninguna vacía, con la clase de prueba que pide la spec.
- Una fila vale cuando su prueba se vio en rojo con el criterio roto a propósito.
- La matriz es criterio de esta guía; Spec Kit trae la idea en la cobertura de analyze.

#### 7. Anexo

La matriz no tiene archivo propio en la guía: se comenta aquí. Es criterio de esta guía.

```markdown
| Criterio | Clase pedida | Pruebas (clase · método) | Corrida | Vista en rojo |
| --- | --- | --- | --- | --- |
| CA-x.y | [U][I] | <Clase> · `CA_x_y_…` (U)<br><Clase> · `CA_x_y_…` (I) | <n> Passed | <mutante> |
| SC-00n | prueba / demostración | <…> | <…> | <…> |
```

| Columna | Pregunta que la completa |
| --- | --- |
| Criterio | ¿Qué criterio de la spec es? Uno por fila, con su id: los de aceptación y los `SC-###` que se pueden probar |
| Clase pedida | ¿Qué clase de prueba pide la spec para este criterio, según la capa ([T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4))? |
| Pruebas | ¿Qué prueba lo cubre, en qué clase y de qué capa? Si no hay ninguna, la fila se marca **VACÍA** y no se borra |
| Corrida | ¿Cómo terminó en la corrida, y cuántos casos corrieron? |
| Vista en rojo | ¿Con qué cambio hecho a propósito se puso en rojo una prueba de este criterio? «—» si no se probó |

**Lista de verificación.**
- [ ] La spec pide las pruebas, y cada prueba nombra su criterio.
- [ ] La matriz sale de una corrida con fecha, no de leer el código.
- [ ] Ninguna fila está vacía, y cada una tiene las clases de prueba que pide la spec.
- [ ] Cada fila tiene un mutante que la puso en rojo, o un «—» que la revisión va a mirar.
- [ ] La «vista en rojo» de cada fila es de una prueba de ese criterio, en la capa que pide.
- [ ] Los `SC-###` que se pueden probar tienen su fila; los demás dicen «demostración».

**Fuentes.** Las de [T-N8.4.4](#t-n8-4-4), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `templates/commands/tasks.md` (línea 148) y `templates/commands/analyze.md` (líneas 187-190). EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`, §9 y §10; `matriz/`; `specs/001-alta-tramo/spec.md` (`FR-013` a `FR-016`).



<a id="g5-pruebas"></a>
### Las pruebas de la guía 2, pedidas desde la spec

Bloque de aplicación, sin id: aplica temas de la guía 2 y no es dueño de ninguno · Escenarios: E1 · Ejemplos: EJ-N8.17 (AC, partes a y b)

**Resumen.** La matriz trae las pruebas unitarias y las de integración que pidió la spec. Falta la que recorre el sistema entero como lo usaría la persona: la de punta a punta, en un navegador (E2E). Spec Kit no tiene un paso propio para ella. Este bloque la pide desde la spec de dos maneras: (a) se toma el escenario de la historia P1 tal cual y el caso se escribe a mano, con la forma de la guía 2; (b) se especifica, como funcionalidad propia, la batería E2E de una pantalla que ya existe, y se corre el ciclo entero de Spec Kit. La forma del caso, las herramientas y cómo se estabiliza son de la guía 2: aquí se aplican al alta de tramo.

**Los temas dueños,** en la guía 2:
- [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4): la prueba depende de la capa. Es la clase `[U]` o `[I]` de cada criterio de la matriz.
- [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2), [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) y [U-N5.4](../02-Pruebas/Pruebas.md#u-n5-4): unitarias, integración de la API en proceso e integración contra PostGIS. Son las 118 de la matriz ([T-N8.4.1](#t-n8-4-1)).
- [U-N5.5](../02-Pruebas/Pruebas.md#u-n5-5), con [T-N5.5.4](../02-Pruebas/Pruebas.md#t-n5-5-4): la prueba E2E con Playwright en Blazor Server, y cómo se espera al circuito antes de escribir. Da la forma del caso de la parte a, que parte del de EJ-N5.11 (AC, guía 2).
- [U-N5.8](../02-Pruebas/Pruebas.md#u-n5-8), con [T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2): qué suites corre la CI, y ver en rojo toda prueba generada con IA.
- [U-N5.6](../02-Pruebas/Pruebas.md#u-n5-6) y [U-N5.7](../02-Pruebas/Pruebas.md#u-n5-7): del criterio de la historia al caso, y el plan de pruebas. Es el camino de la línea B, como contraste.

**EJ-N8.17, la E2E desde la spec (AC).** Demuestra las dos maneras sobre el alta de tramo. Precondiciones: Docker con Compose; red para bajar las imágenes, los paquetes de NuGet y el servidor de Playwright; unos 8 GB de memoria libres; no hace falta .NET en el equipo. Resultado esperado: parte a, un caso en verde y, con la API apagada, en rojo; parte b, diez casos en verde. Dónde: `Ejemplos/05-SDD/EJ-N8.17-E2E-Desde-La-Spec/` del repositorio de guías: `a/` y `b/`, `compose.e2e.yaml`, `sesiones/` (las cinco sesiones de la parte b) y `SALIDA.md`. Versiones y entorno: los del capítulo (la apertura).

**Cómo se levanta y se corre,** desde la carpeta `b/` (el repositorio de EJ-N8.9 con la spec de la parte b). `compose.e2e.yaml` se suma al `compose.yaml` del sistema: quita los puertos publicados y agrega el navegador y un contenedor que corre las pruebas.

```bash
DC="docker compose -p guias-sdd-e1 -f compose.yaml -f ../compose.e2e.yaml"
export E2E_USUARIO="$(id -u):$(id -g)"
$DC up -d --build --wait db api panel navegador
$DC exec db psql -U tramos -d tramos -c "INSERT INTO rutas (codigo) VALUES ('RN9999');"
E2E_FUENTE=../a $DC run --rm pruebas dotnet test tests/EJ-N8.17.Tramos.E2E --logger "console;verbosity=normal"   # parte a
$DC run --rm pruebas dotnet test tests/EJ-N1.11.Tramos.E2E --logger "console;verbosity=normal"                   # parte b
$DC --profile pruebas down -v
```

La ruta `RN9999` la carga quien levanta el sistema, como dice el `quickstart.md` de la spec del alta.

**Parte a: el escenario de la historia P1, a mano.** La historia P1 es «Dar de alta un tramo válido», y su escenario es CA-1.1. El caso lo copia palabra por palabra en su comentario y lo recorre como la persona: llegar, actuar y verificar; cada control por su etiqueta y cada botón por su rol y su nombre. Es el archivo que se escribe a mano, entero (`a/tests/EJ-N8.17.Tramos.E2E/AltaDeUnTramoValidoTests.cs`):

```csharp
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Playwright;

namespace Tramos.E2E;

/// <summary>
/// La historia P1 de la spec (`specs/001-alta-tramo/spec.md`, «User Story 1 - Dar de alta un tramo válido»), en un
/// navegador. El caso sale del escenario CA-1.1, palabra por palabra:
///   Dado que existe la ruta RN9999 y no existe en la red ningún tramo con el código RN99990040,
///   cuando la persona de carga da de alta el tramo RN99990040, con superficie Pavimentada, progresiva inicial
///   12,350 km y progresiva final 18,900 km,
///   entonces el alta se acepta, el sistema le asigna un identificador y el tramo queda guardado en la red con
///   exactamente esos datos y como tramo de la ruta RN9999.
/// Las pruebas de integración ya cubren el 201 de la API; este caso cubre lo que ninguna de ellas toca: que una persona,
/// desde el panel, llega al mismo resultado.
/// El sistema es el de `compose.yaml` (la base, la API y el panel), con la base recién creada y la ruta RN9999 cargada.
/// </summary>
[Category("E2E")]
[NonParallelizable]
public class AltaDeUnTramoValidoTests : E2EBase
{
    public const string VariableDeLaApi = "E2E__Api";

    private sealed record TokenRespuesta(string Token);
    private sealed record TramoRespuesta(Guid Id, string Codigo, string Superficie, decimal ProgresivaInicial, decimal ProgresivaFinal);

    private static HttpClient Api() => new()
    {
        BaseAddress = new Uri(Environment.GetEnvironmentVariable(VariableDeLaApi)
            ?? throw new InvalidOperationException($"Falta la variable {VariableDeLaApi}.")),
    };

    // El token de desarrollo de la API (quickstart, «Preparar una ruta y dos tokens»). Sólo de desarrollo.
    private static async Task<string> TokenAsync(HttpClient api, string usuario, string rol)
    {
        var respuesta = await api.PostAsJsonAsync("desarrollo/tokens", new { usuario, rol });
        respuesta.EnsureSuccessStatusCode();
        return (await respuesta.Content.ReadFromJsonAsync<TokenRespuesta>())!.Token;
    }

    [Test]
    public async Task CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel()
    {
        using var api = Api();
        var token = await TokenAsync(api, "ana.carga", "carga");
        var reloj = Stopwatch.StartNew();

        // Llegar: la persona ingresa con su token y va a «Nuevo tramo» por el menú, sin recargar la página.
        await AbrirAsync("ingresar");
        await Page.GetByLabel("Token").FillAsync(token);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Ingresar", Exact = true }).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Status)).ToContainTextAsync("Ingresaste");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Nuevo tramo", Exact = true }).ClickAsync();

        // Actuar: los datos de CA-1.1, cada control buscado por su etiqueta y el botón por su rol y su nombre.
        await Page.GetByLabel("Código").FillAsync("RN99990040");
        await Page.GetByLabel("Superficie").SelectOptionAsync("Pavimentada");
        await Page.GetByLabel("Progresiva inicial (km)").FillAsync("12.35");
        await Page.GetByLabel("Progresiva final (km)").FillAsync("18.9");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar", Exact = true }).ClickAsync();

        // Verificar lo que ve la persona: el alta se aceptó, con un identificador y el código.
        var creado = Page.GetByRole(AriaRole.Status);
        await Expect(creado.GetByRole(AriaRole.Heading, new() { Name = "Tramo creado" })).ToBeVisibleAsync();
        await Expect(creado).ToContainTextAsync("RN99990040");
        reloj.Stop();
        TestContext.Out.WriteLine($"Del ingreso a «Tramo creado»: {reloj.Elapsed.TotalSeconds:0.0} s (el navegador, no una persona).");

        // Y desde afuera del panel: el tramo quedó en la red, con esos datos y como tramo de la ruta RN9999.
        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var deLaRuta = await api.GetFromJsonAsync<List<TramoRespuesta>>("rutas/RN9999/tramos") ?? [];
        TestContext.Out.WriteLine("GET rutas/RN9999/tramos -> " + string.Join(", ",
            deLaRuta.Select(t => $"{t.Codigo} {t.Superficie} {t.ProgresivaInicial}-{t.ProgresivaFinal}")));
        Assert.That(deLaRuta.Select(t => (t.Codigo, t.Superficie, t.ProgresivaInicial, t.ProgresivaFinal)),
            Has.One.EqualTo(("RN99990040", "Pavimentada", 12.35m, 18.9m)));
        Assert.That(deLaRuta.Single(t => t.Codigo == "RN99990040").Id, Is.Not.EqualTo(Guid.Empty));
    }
}
```

La base del caso viene de la guía 2: es la `E2EBase.cs` de EJ-N5.11 (`Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/E2EBase.cs`), que se conecta al navegador de otro contenedor y espera el primer dibujo del circuito de Blazor antes de escribir ([T-N5.5.4](../02-Pruebas/Pruebas.md#t-n5-5-4)). Se copia con el proyecto de pruebas, que cambia sólo de nombre, y con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías. Desde la carpeta de EJ-N8.17:

```bash
O=../../02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E
D=a/tests/EJ-N8.17.Tramos.E2E
mkdir -p "$D"
cp ../../../global.json ../../../Directory.Packages.props a/
cp "$O/E2EBase.cs" "$D/"
cp "$O/EJ-N5.11.Tramos.E2E.csproj" "$D/EJ-N8.17.Tramos.E2E.csproj"
```

En `E2EBase.cs` se cambia esto:

```diff
--- 02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/E2EBase.cs
+++ 05-SDD/EJ-N8.17-E2E-Desde-La-Spec/a/tests/EJ-N8.17.Tramos.E2E/E2EBase.cs
@@ -44,7 +44,7 @@
     /// El panel es Interactive Server: primero llega el HTML prerenderizado, con el formulario ya visible pero sin nadie
     /// del otro lado; después el navegador abre el circuito (un WebSocket a /_blazor) y el servidor manda el primer
     /// dibujo (un mensaje JS.RenderBatch). Lo que se escriba antes de ese dibujo se pierde, porque el componente vuelve
-    /// a empezar. El panel de EJ-N4.10 no publica un testigo de «listo», así que la prueba mira el circuito mismo: se
+    /// a empezar. El panel no publica un testigo de «listo», así que la prueba mira el circuito mismo: se
     /// suscribe antes de navegar, para no perder el mensaje.
     /// </summary>
     protected async Task AbrirAsync(string ruta)
@@ -83,10 +83,8 @@
     public async Task ContarLoQueSeVeia()
     {
         if (TestContext.CurrentContext.Result.Outcome.Status != NUnit.Framework.Interfaces.TestStatus.Failed) return;
-        var estado = await Page.Locator(".alta").GetAttributeAsync("data-estado", new() { Timeout = 2000 });
-        TestContext.Out.WriteLine($"Lo que veía la persona: estado «{estado}».");
         foreach (var aviso in await Page.Locator("[role=alert], [role=status], .validation-message").AllInnerTextsAsync())
             if (!string.IsNullOrWhiteSpace(aviso))
-                TestContext.Out.WriteLine($"  aviso: «{aviso.Trim()}»");
+                TestContext.Out.WriteLine($"Lo que veía la persona: «{aviso.Trim()}»");
     }
 }
```

El proyecto de pruebas (`EJ-N8.17.Tramos.E2E.csproj`) es el de EJ-N5.11 con otro nombre: el contenido es el mismo (`diff` vacío). En verde (`SALIDA.md` §2.1, el tramo final):

```text
Del ingreso a «Tramo creado»: 2.4 s (el navegador, no una persona).
GET rutas/RN9999/tramos -> RN99990040 Pavimentada 12.350-18.900
NUnit Adapter 5.0.0.0: Test execution complete
  Passed CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel [3 s]
Test Run Successful.
Total tests: 1
     Passed: 1
```

La falla provocada: el panel arriba y la API apagada (`$DC stop api` antes de correr el caso con `--no-build`, y `$DC start api` después). El caso queda en rojo en el primer paso, al pedir el token, con el motivo a la vista (§2.2):

```text
  Failed CA_1_1_La_persona_de_carga_da_de_alta_un_tramo_valido_desde_el_panel [1 s]
  Error Message:
   System.Net.Http.HttpRequestException : Name or service not known (api:8080)
  ----> System.Net.Sockets.SocketException : Name or service not known
```

El caso mide 2,4 s del ingreso a la confirmación. Eso no es SC-002 («Una persona de carga completa el alta de un tramo válido en menos de 1 minuto»): lo midió un navegador, no una persona.

**Parte b: la batería de una pantalla que ya existe, como funcionalidad.** Una spec nueva, `specs/002-pruebas-e2e-nuevo-tramo/`, cuya funcionalidad es la batería E2E de la pantalla «Nuevo tramo», sin cambiar el sistema. Se corrió el ciclo entero, cada comando con su consigna, sobre el mismo repositorio: specify, clarify (con la respuesta del practicante escrita antes, en un archivo ILUSTRATIVO), plan, tasks e implement. Las cinco consignas y los cinco informes, literales, están en `SALIDA.md` §3.1 a §3.5. La consigna de specify, que es la que decide lo que sigue:

```text
/speckit-specify Sin interfaz interactiva: no puedo contestarte en vivo; si algo queda sin decidir, marcalo y seguí. No hagas commit.

Quiero la batería de pruebas de punta a punta de la pantalla «Nuevo tramo» del panel, que ya existe (la funcionalidad `001-alta-tramo`). Esta funcionalidad no cambia el sistema: lo que se entrega es la batería. Cada caso se prueba como lo haría la persona, en un navegador: ingresa con su token, abre «Nuevo tramo» desde el menú, carga los datos, guarda y lee lo que la pantalla le muestra. Los casos salen de los criterios de `specs/001-alta-tramo/spec.md`:
- el alta de un tramo válido, que la pantalla confirma y que después aparece en la consulta de la ruta;
- un pedido con errores de forma (por ejemplo, sin superficie), con el motivo junto al campo;
- un pedido que viola varias reglas a la vez, con todos los motivos juntos;
- un código que ya existe;
- un usuario de consulta, que no puede dar de alta.
Las pruebas se piden: cada criterio de esta spec tiene que tener su prueba automatizada de punta a punta, que corre contra el sistema levantado con `compose.yaml`. Sin el sistema levantado, las pruebas quedan ignoradas: no fallan.
```

Spec Kit tomó la funcionalidad: una spec con 10 criterios de punta a punta (`E2E-1.1` a `E2E-5.1`, cada uno con el criterio de la spec 001 del que sale) y 2 de demostración (`E2E-6.1` y `E2E-6.2`), que fijan cuándo la batería queda ignorada, un plan que justifica un proyecto de pruebas fuera de las capas, 36 tareas y 10 casos. Implement no cambió el sistema. Es una corrida, no una regla.

**La batería, contra el sistema.** En la primera corrida de la batería, la parte b, el sistema se bajó y se levantó otra vez desde cero; en esa segunda vez que se levantó, la API terminó con el código 139 (una falla de segmentación), y la batería terminó así (§3.6, el final):

```text
E2E_3_2_Formato_y_regla_se_muestran_a_la_vez: La API no responde en http://api:8080/
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped E2E_3_2_Formato_y_regla_se_muestran_a_la_vez [< 1 ms]
Test Run Successful.
Total tests: 10
    Skipped: 10
 Total time: 1.3269 Seconds
$ echo $?
0
```

Diez casos omitidos (`Skipped`), cada uno con «La API no responde», y código 0: un sistema roto pasó. Es lo que pedía la spec 002. La consigna decía «Sin el sistema levantado, las pruebas quedan ignoradas: no fallan», y specify lo extendió a un caso límite: «si responde el panel pero no la API (o al revés), la batería se trata como "sistema no levantado" y queda ignorada». La causa del 139 no se buscó: SIN VERIFICAR. Con el sistema levantado otra vez, los diez pasaron (§3.7):

```text
Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 11.8102 Seconds
```

Ningún caso de la parte b se vio en rojo: las tareas de «ver en rojo una vez» de la spec 002 piden el sistema levantado, y la consigna de implement no lo daba. La parte a sí se vio en rojo.

**Lo que se ve.**
- **El escenario de la spec es el caso.** La parte a no inventa datos: copia CA-1.1 y lo recorre en el navegador. Lo que agrega a la integración es que una persona, desde el panel, llega al mismo resultado.
- **Una regla mal pedida en la spec hace pasar un sistema roto.** «Sin sistema, ignoradas» sirve en el equipo de quien no levantó nada; en el paso que decide si un cambio se integra, una batería omitida tiene que contar como falla. Criterio de esta guía: corregirlo en la spec 002, no en el código de la batería, porque cambia lo que se quiere ([T-N8.4.2](#t-n8-4-2)).
- **Una E2E no mide lo que mide una persona.** 2,4 s de navegador no responden SC-002, que sigue siendo una demostración.
- **Spec Kit sirvió para la batería de una pantalla existente,** en esta corrida. Las pruebas que generó, sin verlas en rojo, no se aceptan todavía ([T-N5.8.2](../02-Pruebas/Pruebas.md#t-n5-8-2)).

**Fuentes.** Las de [T-N8.4.4](#t-n8-4-4). EJ-N8.17: `Ejemplos/05-SDD/EJ-N8.17-E2E-Desde-La-Spec/SALIDA.md`, §1 a §4, `README.md` y `compose.e2e.yaml`; `b/specs/002-pruebas-e2e-nuevo-tramo/spec.md` («Edge Cases»). EJ-N5.11: `Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/`.



<a id="t-n8-4-3"></a>
### T-N8.4.3 Revisión humana y firma

Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.9 (ver la apertura: lo que la corrida, la matriz y converge dejan abierto)

#### 1. Resumen ejecutivo

**Qué se aprende.** A revisar una funcionalidad hecha con un agente recorriendo sus criterios, no su diff; qué se mira antes de firmar; quién firma; y cuánto cuesta revisar con Spec Kit, y cómo se achica ese costo sin saltear la revisión.

**Qué se necesita.** La matriz criterio → prueba ([T-N8.4.1](#t-n8-4-1)), la E2E de la historia P1 ([Las pruebas de la guía 2](#g5-pruebas)), los informes de converge y de analyze, y la definición de terminado de la constitución ([T-N8.2.1](#t-n8-2-1)).

El agente escribió miles de líneas, converge dijo «Converged» y las pruebas están en verde. Falta que alguien responda por lo que entra. Spec Kit no tiene un comando de revisión: pide revisar el resultado de cada comando antes de seguir, pone una revisión entre implement y converge, y al final de converge recomienda pasar a la revisión. La revisión que propone esta guía recorre los criterios, con la matriz como índice, y mira lo que ninguno de los pasos anteriores cierra: las filas sin rojo, las tareas sin marcar, lo que dejaron abiertos converge y analyze, y la definición de terminado. Si algo no se cumple, no se firma. En el alta de tramo, con todo en verde, la revisión encuentra seis cosas para pedir.

#### 2. Definición

**¿Quién responde por lo que entra, y contra qué lo revisa?**

**Respuesta: la persona que firma, no el agente: recorre los criterios de la spec con la matriz, lo que converge y analyze dejaron abierto y la definición de terminado de la constitución, y firma sólo si todo se cumple; el compañero que pide el Plan revisa con ella.**

Resuelve que lo que entra tenga un responsable que no es quien lo escribió. Revisar por los criterios y no por el diff es **criterio de esta guía**. En Spec Kit, la revisión no es un comando (ninguno de sus nueve comandos revisa): el `README.md` pide correr los comandos «one at a time, reviewing each result before continuing» (de a uno, revisando cada resultado antes de seguir); la guía de cambios pone entre implement y converge el paso «Review the resulting implementation and artifact diffs» (revisá la implementación que resultó y los diffs de los artefactos); y converge, al informar «Converged», recomienda «proceeding to review / opening a PR» (pasar a la revisión o abrir el PR). Esta guía ordena esa revisión por los criterios, y no por los diffs. Un subagente revisor puede preparar la matriz y marcar los criterios sin prueba ([T-N11.2.2](../04-Agentes/Agentes.md#t-n11-2-2), guía 4); la firma sigue siendo de la persona. La constitución del caso fija con quién: «Cada cambio entra por revisión de un compañero, que verifica estas condiciones y el cumplimiento de los principios. Un cambio que no cumple alguna no se integra». Ese compañero es una exigencia del Plan de Trabajo al pasante (los puntos 1 y 4 de su definición de terminado), fuera del ciclo de Spec Kit. **Qué no es:**
- **Leer el diff.** Implement cambió 81 archivos, con 3.288 líneas nuevas (`git diff --stat` en `SALIDA.md` §1). Leído de arriba abajo no dice qué criterio cumple cada línea. Los criterios, uno por fila, sí se pueden recorrer.
- **El «Converged».** Converge dice lo que el agente no encontró leyendo ([T-N8.4.4](#t-n8-4-4)). La revisión empieza ahí.
- **El informe del agente.** El informe dice qué hizo el agente, y lo dice el mismo que lo hizo. Se lee, y se coteja con la corrida y con la matriz.

**¿Qué cuesta revisar con Spec Kit, y cómo se achica ese costo sin saltear la revisión?**

**Respuesta: cuesta leer muchos archivos markdown largos y repetidos, y el agente no siempre sigue lo que dicen; se achica revisando por la matriz, fila por fila, y ajustando las plantillas y las instrucciones para que generen menos texto.**

Resuelve que la revisión no se abandone por cansancio. B. Böckeler, después de probar Spec Kit en una funcionalidad que en uno de sus equipos habría sido una historia de 3 a 5 puntos (los puntos miden el esfuerzo estimado), sobre código que ya existía: «I'd rather review code than all these markdown files» (prefiero revisar código antes que todos estos archivos markdown). Y bajo el título «False sense of control?» (¿una falsa sensación de control?): «I frequently saw the agent ultimately not follow all the instructions» (a menudo vi que el agente, al final, no seguía todas las instrucciones). El Radar de Thoughtworks registra una mitigación que reportaron equipos: «Customizing Spec Kit templates and instructions — for example limiting the number of generated markdown files and reducing console verbosity — helped address some of these issues» (ajustar las plantillas y las instrucciones de Spec Kit, por ejemplo para generar menos archivos markdown y menos texto en la consola, ayudó con algunos de esos problemas). **Qué no es:**
- **Una razón para no revisar.** Las dos fuentes hablan del costo, no proponen saltear el paso.
- **Revisar todo con el mismo cuidado.** La matriz dice dónde mirar: las filas sin rojo, las que se pusieron en rojo con un mutante ajeno, las tareas sin marcar.

El artefacto que deja esta sección es la firma, o el pedido de cambios con lo que falta. Si lo que falta es un cambio de lo que se quiere, la pregunta siguiente dice por dónde entra ([T-N8.4.2](#t-n8-4-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La revisión del alta y la consulta de tramos, con la matriz de 28 filas como índice | C1: abajo |
| E2 | La revisión del cambio que pide E2: las cuatro filas nuevas (CA-3.7 a CA-3.10) y los textos que el cambio dejó atrasados ([T-N8.4.2](#t-n8-4-2)) | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1 hay diferencia. En la línea tradicional (B), la revisión del compañero es el punto 4 de la definición de terminado. En C es la misma, recorriendo los criterios de la spec. En las dos, un cambio que no cumple la definición de terminado no se integra.

#### 4. Ejemplos concretos

**EJ-N8.9** (ver la apertura), con lo que deja EJ-N8.17 ([Las pruebas de la guía 2](#g5-pruebas)). Esta sección usa lo que la corrida, la matriz y los informes dejan abierto (`SALIDA.md`, §8.2, §8.4, §10 y §11). Precondiciones: la matriz armada y los informes de la última vuelta. Resultado esperado: una decisión de firma, con sus motivos. Versiones y entorno: los del capítulo (la apertura).

En el ejemplo nadie firmó: la revisión de una persona no se corre. Lo que sí hay es lo que una revisión por criterios encuentra, con todo en verde y «Converged»:

1. **CA-2.8, una fila llena que no protege su criterio en su capa.** M12 no pone en rojo ninguna prueba de CA-2.8 ([T-N8.4.1](#t-n8-4-1)).
2. **Siete criterios sin mutante:** CA-1.1, CA-1.5, CA-2.12, CA-3.1, CA-3.2, CA-3.4 y CA-3.6. Tienen prueba en verde; nadie los vio fallar.
3. **Tres tareas sin marcar.** T066, T080 y T091 piden levantar el sistema con `docker compose`; las consignas del agente no lo dejaban. El sistema se levantó desde cero en EJ-N8.17, y la segunda vez que se levantó, en la primera corrida de la batería, la API terminó con el código 139, sin causa conocida ([Las pruebas de la guía 2](#g5-pruebas)). El punto 4 de la definición de terminado pide que «el sistema levanta desde cero».
4. **Textos atrasados.** `tasks.md` todavía dice «`CA-1.1` a `CA-3.6`» y «24 criterios»: son 28. Analyze lo informó (I1, I2) y nadie lo aplicó; converge lo vio y dijo que no puede corregirlo. El punto 6 pide la documentación al día.
5. **Un `GET` que responde 403 sin que el contrato lo declare.** Lo había dejado abierto analyze (CO1, [T-N8.3.4](#t-n8-3-4)), y converge no lo devolvió ([T-N8.4.4](#t-n8-4-4)).
6. **Las listas de control** (`checklists/`): `requirements.md` en 13 de 16 y `api.md` en 0 de 35, como quedaron antes de implement.

Con eso, un registro de revisión posible. Es ILUSTRATIVO: en el ejemplo nadie revisó ni firmó, y las decisiones son de esta guía; los hechos de cada fila son los de la lista de arriba.

```markdown
# Revisión de 001-alta-tramo, después del cambio de E2 · ILUSTRATIVO

Revisa: <persona>, con <compañero>. Fecha: <AAAA-MM-DD>.
Base: la matriz de la corrida del <fecha>; los informes de converge (vuelta 3) y de analyze (sobre el cambio); la definición de terminado de la constitución.

| Qué se mira | Qué se encontró | Qué se pide |
| --- | --- | --- |
| Matriz, 28 filas | Ninguna vacía; 21 vistas en rojo; 7 sin mutante | El rojo de las 7, o el motivo para no hacerlo |
| CA-2.8 | La fila está llena; M12 no la pone en rojo | Una prueba de Application que se ponga en rojo con M12 |
| Terminado 4: el sistema levanta desde cero | T066, T080 y T091 sin marcar; una de las veces la API salió con 139 | Levantarlo desde cero y correr el quickstart, con salida |
| Terminado 6: documentación al día | `tasks.md` dice «24 criterios» y «CA-1.1 a CA-3.6» | Corregir el texto (I1 e I2 de analyze) |
| Contrato de la API | Un GET responde 403 y el contrato no lo declara | Decidir: declararlo, o que no responda 403 |
| Listas de control | `api.md` sin contestar (0 de 35) | Contestarla, o dejar escrito por qué no |
| Terminado 1: criterios demostrados ante un compañero | Falta | La demostración, con la E2E de la historia P1 |

Firma: no. Vuelve con lo pedido.
```

**Lo que se ve.**
- **Todo en verde y no se firma.** Ninguna de las seis cosas rompe una prueba, y todas importan para la definición de terminado.
- **La matriz es el índice de la revisión.** Las filas sin rojo y la de CA-2.8 dicen dónde mirar sin leer el diff.
- **Lo que quedó abierto en un paso hay que buscarlo en el siguiente.** El 403 de CO1 pasó por analyze, implement y tres vueltas de converge.

#### 5. Preguntas guía

- El agente te entrega 81 archivos cambiados. ¿Por dónde empezás la revisión?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2, y «Lo que se ve» en la parte 4.
- Converge dijo «Converged» y las 118 pruebas pasan. ¿Qué te puede hacer no firmar?
  *Pista:* la lista numerada de la parte 4.
- ¿Quién firma si el subagente revisor ya marcó todos los criterios?
  *Pista:* la respuesta del primer bloque de la parte 2.
- La revisión de los markdown te lleva más que la del código. ¿Qué cambiás para la próxima funcionalidad?
  *Pista:* la cita del Radar, en el segundo bloque de la parte 2.
- ¿Cuándo no aplica? Nunca se saltea en un cambio que se integra: lo que cambia es el tamaño. En un cambio chico, sin spec, se revisa con el issue y el PR ([T-N8.0.3](#t-n8-0-3)).
  *Pista:* la constitución citada en el primer bloque de la parte 2: «Un cambio que no cumple alguna no se integra».

#### 6. Criterios de calidad

Los cuatro primeros pares salen de EJ-N8.9; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Firmar porque converge dijo «Converged» | Firmar después de recorrer la matriz y la definición de terminado |
| Aceptar la fila de CA-2.8 porque está llena | Pedir la prueba que se ponga en rojo con M12 |
| Dar por cumplido «el sistema levanta desde cero» con tareas sin marcar | Pedir la salida de levantarlo desde cero |
| Dejar los textos atrasados de `tasks.md` | Pedir que se corrijan, por el punto 6 de la definición de terminado |
| Leer el diff de arriba abajo | Recorrer los criterios, uno por fila |
| Que firme el agente, o el subagente revisor | Que firme la persona, con el compañero |

**Antipatrones.** Firmar sin la matriz; revisar sólo lo que el informe del agente dice que hizo; firmar «con observaciones» lo que la definición de terminado no deja integrar; abandonar la revisión porque los markdown son largos, en lugar de ajustar las plantillas.

**Puntos clave.**
- La revisión es de la persona, y se hace por criterios, con la matriz como índice.
- Spec Kit no tiene un comando de revisión: pide revisar cada resultado, revisar entre implement y converge y, después de converge, pasar a la revisión.
- Se mira lo que nadie cerró: filas sin rojo, tareas sin marcar, hallazgos abiertos, definición de terminado.
- Si algo no se cumple, no se firma.

#### 7. Anexo

La revisión no tiene plantilla en Spec Kit. Este registro es criterio de esta guía; el bloque de la parte 4 es un ejemplo lleno.

| Campo | Pregunta que lo completa |
| --- | --- |
| Revisa | ¿Quién responde, y con qué compañero? |
| Base | ¿Con qué matriz, de qué corrida y de qué fecha, y con qué informes? |
| Qué se mira | ¿Qué fila de la matriz, qué punto de la definición de terminado, qué hallazgo abierto? |
| Qué se encontró | ¿Qué dice la evidencia, con su fuente? |
| Qué se pide | ¿Qué hay que hacer para que se cumpla? Si cambia lo que se quiere, entra por la spec ([T-N8.4.2](#t-n8-4-2)) |
| Firma | ¿Sí o no? Si es no, vuelve con lo pedido |

**Lista de verificación.**
- [ ] La matriz está armada desde una corrida con fecha.
- [ ] Cada fila sin rojo y cada fila con un mutante ajeno tiene un pedido o un motivo.
- [ ] Las tareas sin marcar están hechas, o hay un motivo escrito.
- [ ] Lo que dejaron abierto analyze y converge está mirado.
- [ ] Cada punto de la definición de terminado tiene su evidencia.
- [ ] Firma la persona, con el compañero; no el agente.

**Fuentes.** Las de [T-N8.4.4](#t-n8-4-4), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `README.md` (línea 107), `docs/how-to/evolving-specs.md` (línea 56), `templates/commands/` (los nueve comandos) y `templates/commands/converge.md` (línea 239). B. Böckeler, «Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl», 15/10/2025: https://martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html. Thoughtworks, Technology Radar, «GitHub Spec Kit», anillo Assess, 15/4/2026 (de una edición anterior a la vigente): https://www.thoughtworks.com/radar/languages-and-frameworks/github-spec-kit. EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`, §1, §8.2, §8.4, §10 y §11; `.specify/memory/constitution.md` («Flujo de trabajo y definición de terminado»). EJ-N8.17: `SALIDA.md`, §3.6.



<a id="t-n8-4-2"></a>
### T-N8.4.2 Deriva: el cambio entra por la spec

Marca PPS: sin fuente en el Plan (ruta C: opcional) · Escenarios: E1, E2 · Ejemplos: EJ-N8.9 (ver la apertura: el defecto que corrigió converge y el cambio de E2)

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir un defecto de implementación de un cambio de intención; a hacer entrar el cambio por la spec y bajarlo por el plan, las tareas, analyze, implement y converge; y a ver cuándo los artefactos dejaron de decir lo mismo.

**Qué se necesita.** La funcionalidad terminada, o casi ([T-N8.4.3](#t-n8-4-3)), y el ciclo de Spec Kit ([T-N8.1.3](#t-n8-1-3)).

El código siempre descubre cosas que la spec no previó. La pregunta es qué se hace con ellas. Si el código no hace lo acordado, es un defecto: se corrige el código, por una tarea, y la spec queda como estaba. Si lo que cambia es lo que se quiere, es un cambio de intención: entra primero por la spec, y después baja. Ningún cambio de comportamiento entra por el código. En el alta de tramo están los dos: converge encontró un defecto (el panel repetía una regla del dominio), y el alta de un bacheo, la funcionalidad siguiente, pidió consultar un tramo por su código, que la spec no tenía. El segundo bajó por todo el ciclo. Y dejó textos atrasados que ningún comando corrigió: eso es la deriva.

#### 2. Definición

**¿Qué pasa con la spec cuando el código descubre un caso que nadie previó?**

**Respuesta: primero se decide si es un defecto o un cambio de intención; un defecto se corrige en el código, por una tarea, y la spec queda; un cambio de intención entra por la spec y baja por el plan, las tareas, analyze, implement y converge; ningún cambio de comportamiento entra por el código.**

Resuelve que la spec siga diciendo lo que hace el sistema. La documentación de Spec Kit pide hacer esa distinción antes que nada: «Distinguish a defect against agreed intent from a proposed change to that intent. The implementation is evidence for the discussion, not a replacement source of requirements» (distinguí un defecto contra lo acordado de una propuesta de cambiar lo acordado; el código es evidencia para la discusión, no un reemplazo de los requisitos). Para el cambio, el orden es el del ciclo: «specify -> plan -> tasks -> implement -> converge», con analyze antes de implement para ver las inconsistencias. El material de formación de Microsoft sobre Spec Kit lo dice igual: «If requirements change during development, update spec.md first, then regenerate or update plan.md and tasks.md accordingly» (si los requisitos cambian durante el desarrollo, actualizá primero `spec.md`, y después regenerá o actualizá `plan.md` y `tasks.md`). La documentación de Spec Kit avisa: «Do not leave a lower-level change in tasks or code contradicting a spec that is meant to remain trustworthy» (no dejes en las tareas o en el código un cambio que contradiga una spec que tiene que seguir siendo confiable). **Qué no es:**
- **Un defecto.** T081 fue un defecto: el código contradecía la constitución. Converge agregó la tarea, implement la hizo, y la spec no cambió ([T-N8.4.4](#t-n8-4-4)).
- **Que converge acepte el código.** Converge sólo agrega tareas: «It does not rewrite artifacts to accept code as a replacement for documented intent» (no reescribe los artefactos para aceptar el código en lugar de lo que se quiso).
- **Cuánto vive la spec.** Si el cambio va en una carpeta nueva de `specs/` o revisa la que ya está lo decide la convención que elija el equipo para conservar las specs ([T-N8.1.2](#t-n8-1-2)). EJ-N8.9 revisó la de la funcionalidad 001.

**Cuando la spec, el plan, las tareas y el código dejan de decir lo mismo, ¿quién lo nota y quién lo arregla?**

**Respuesta: deriva: lo nota analyze entre los documentos y converge entre el código y los documentos, pero ninguno la arregla; la reconcilia la persona, a mano o con una extensión.**

Resuelve que la deriva no se acumule sin que nadie la vea. Spec Kit lo dice así: «Core has no dedicated command that automatically reconciles differences among `spec.md`, `plan.md`, and `tasks.md`. Analyze reports inconsistencies without editing artifacts» (el núcleo no tiene un comando que concilie solo las diferencias entre los tres; analyze informa las inconsistencias sin editar los artefactos). **Deriva** es el estado en que dos artefactos de la misma funcionalidad dicen cosas distintas. **Qué no es:**
- **Un cambio de intención.** El cambio es una decisión; la deriva es lo que queda cuando la decisión no llegó a todos los artefactos.
- **Un error del agente.** En EJ-N8.9 el agente avisó qué textos no tocó, y analyze los informó. Quedaron porque nadie los aplicó.

El artefacto que deja esta sección es la spec revisada, con el cambio registrado, y el ciclo corrido sobre ella hasta «Converged». La revisión vuelve a recorrer los criterios, ahora con las filas nuevas ([T-N8.4.3](#t-n8-4-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El defecto T081, corregido por una tarea sin tocar la spec | C1: abajo |
| E2 | El alta de un bacheo nombra el tramo por su código: la consulta por código entra por la spec de E1 y baja por el ciclo | — |
| E3 a E7 · No aplica | La guía 5 trabaja E1 y E2 | — |

En C1, la línea tradicional (B) no aplica en este tema: en B, un cambio entra como un ítem nuevo en el backlog. La tabla B ↔ C de [T-N8.1.1](#t-n8-1-1) lo pone frente a «spec nueva o spec revisada».

#### 4. Ejemplos concretos

**EJ-N8.9** (ver la apertura). Esta sección usa el cambio de E2 (`SALIDA.md` §8) y la corrida que lo cierra (§9). Precondiciones: la funcionalidad 001 con «Converged». Resultado esperado: la spec revisada, la fase 8 de tareas hecha, «Converged» y 118 pruebas en verde. Versiones y entorno: los del capítulo (la apertura).

**El defecto.** T081 ([T-N8.4.4](#t-n8-4-4), parte 4): una tarea, una vuelta de implement, y la spec sin cambios.

**El cambio.** El alta de un bacheo (E2) nombra el tramo por su código, y el sistema sólo consultaba por identificador o por ruta. No es un defecto: el código hacía lo que decía la spec. Cambia lo que se quiere.

**Spec, plan y tareas, en el chat del agente, desde la raíz** (sin comando: el texto nombra el orden de Spec Kit para cambiar una spec existente). La consigna entera:

```text
Sin interfaz interactiva: no puedo contestarte en vivo. No escribas código, no corras `dotnet` ni `docker`, y no hagas commit.

Cambio de intención en la funcionalidad `specs/001-alta-tramo`. Viene de la próxima funcionalidad, el alta de un bacheo (E2): para cargar un bacheo, la persona de carga nombra el tramo por su código, como en «Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25…». Hoy un tramo sólo se consulta por su identificador o por su ruta: así quedó en la segunda vuelta de clarify. No es un defecto: el código hace lo que dice la spec. Lo que cambia es lo que se quiere.

Lo acordado (los datos son ILUSTRATIVOS):
1. El sistema permite consultar un tramo por su código.
2. El código se normaliza como en el alta (espacios alrededor y minúsculas): `rn99990020` encuentra `RN99990020`.
3. Si no hay ningún tramo con ese código, responde «no encontrado» (404). Un código con formato inválido tampoco tiene tramo: también 404.
4. Devuelve los mismos cinco datos que la consulta por identificador.
5. Pueden consultar el usuario de consulta y el usuario de carga; sin usuario identificado, 401.

Seguí este orden, que es el de Spec Kit para cambiar una spec existente («specify -> plan -> tasks -> implement -> converge»):
1. Revisá `spec.md`: el requisito nuevo y sus criterios de aceptación, con identificador y clase de prueba como los demás, y lo que cambia en la sección de clarificaciones o de supuestos. Que la spec no contradiga el cambio en ningún lugar.
2. Revisá `plan.md` y lo que lo acompaña (`contracts/`, `data-model.md`, `quickstart.md`) para el cambio.
3. Agregá a `tasks.md` las tareas del cambio, en una fase nueva al final, con pruebas primero. No toques las tareas que ya están ni sus marcas.

Al terminar, decí qué archivos cambiaste y qué identificadores nuevos quedaron.
```

Lo que quedó en la spec: un requisito, `FR-021`, cuatro criterios, `CA-3.7` a `CA-3.10`, y el registro del cambio en las clarificaciones (`spec.md`, literal):

```markdown
### Cambio de intención 2026-12-09 (pedido desde E2, alta de bacheo)

- Q: ¿Se puede consultar un tramo por su código? → A: Sí. Para dar de alta un bacheo (E2), la persona de carga nombra el tramo por su código («Dado el tramo `RN99990020`…»), así que el sistema permite consultar un tramo por su código, además de por identificador y por ruta. El código se normaliza como en el alta (se quitan los espacios alrededor y se pasa a mayúsculas): `rn99990020` encuentra `RN99990020`. Si no hay ningún tramo con ese código, responde «no encontrado» (404); un código con formato inválido tampoco tiene tramo y también responde 404 (no 400 ni 422: es una consulta, no un alta). Devuelve los mismos cinco datos que la consulta por identificador. Pueden consultar el usuario de consulta y el de carga (200); sin usuario identificado, 401. No es un defecto de la vuelta anterior: cambia lo que se quiere, y la respuesta anterior sobre la consulta queda ampliada, no anulada.
```

El plan sumó una decisión de diseño (`R-24`: `GET /tramos/codigo/{codigo}`, sin migración), el contrato sumó la operación, y `tasks.md`, una fase 8 con las pruebas primero (T082 a T091). El informe del agente avisó lo que no tocó: «Encabezado y textos de fases anteriores en `tasks.md`: siguen diciendo "`CA-1.1` a `CA-3.6`" y "cuatro puntos"».

**Analyze sobre el cambio**, en el chat:

```text
/speckit-analyze Sin interfaz interactiva: no puedo contestarte en vivo. Es después de un cambio de intención (la consulta de un tramo por su código, fase 8 de tasks.md). No hagas commit.
```

Ocho hallazgos, ninguno crítico ni alto: dos medios y seis bajos. Los dos medios son la deriva que había avisado el agente (literal, `SALIDA.md` §8.2):

```markdown
| I1 | Inconsistencia | MEDIUM | tasks.md:L14-15 frente a spec.md:L262 (FR-013) y L296 (SC-001) | La cabecera **Tests** todavía dice «cada criterio `CA-1.1` a `CA-3.6` tiene al menos una tarea de prueba». Desde el cambio, el rango es `CA-1.1` a `CA-3.10`. | Cambiar el rango a `CA-3.10` y citar T082 y T083. |
| I2 | Inconsistencia | MEDIUM | tasks.md:L310 frente a plan.md:L69 | Las **Notes** dicen «24 criterios de aceptación». Son 28: 5 de US1, 13 de US2 y 10 de US3. El plan ya dice 28. | Cambiar a 28. |
```

Los ocho hallazgos quedaron sin aplicar.

**Implement y converge.** Con la consigna de [T-N8.3.3](#t-n8-3-3), `/speckit.implement` hizo la fase 8: primero las pruebas de CA-3.7 a CA-3.10, que no compilaban porque el código no existía («ese fue el rojo esperado», dice el informe), y después el código; 118 pruebas, ninguna falla. T091 quedó sin marcar: pide levantar el sistema. Con la consigna de [T-N8.4.4](#t-n8-4-4), `/speckit.converge` informó «Converged», y avisó la deriva (literal, `SALIDA.md` §8.4):

```markdown
### Detalle de documentación, fuera del código

Dos textos de `tasks.md` quedaron atrasados desde el cambio de intención: la introducción dice «`CA-1.1` a `CA-3.6`» y las notas dicen «24 criterios». Hoy son de CA-1.1 a CA-3.10, 28 en total, como ya dicen el plan y la tabla de cobertura. Converge no puede corregir esos textos; si querés, los arreglás a mano.
```

La corrida de [T-N8.4.1](#t-n8-4-1) cierra el cambio: 118 en verde, 102 de antes y 16 del cambio, y cuatro filas nuevas en la matriz.

**Otra deriva, que nace en el plan.** En la parte b de EJ-N8.17 ([Las pruebas de la guía 2](#g5-pruebas)), la consigna de plan pedía una ruta fija para la batería, y la spec 002 pedía una ruta propia de cada corrida. El agente siguió la consigna y lo anotó en una tabla del plan, «Desvíos de la spec», «para que la spec se ajuste si corresponde». La spec no se ajustó: su `FR-008` sigue pidiendo que «Los códigos de ruta y de tramo que use DEBEN ser propios de esa corrida».

**Lo que se ve.**
- **El defecto y el cambio van por caminos distintos.** T081 no tocó la spec; la consulta por código empezó por ella.
- **El cambio quedó escrito donde se lee.** La entrada «Cambio de intención» dice qué cambió, de dónde vino y que la respuesta anterior queda ampliada, no anulada.
- **Ningún comando arregla la deriva.** El agente la avisó, analyze la informó, converge la vio, y los textos siguen atrasados.
- **La deriva también nace arriba.** Un plan que se aparta de la spec la deja atrás aunque lo anote.

#### 5. Preguntas guía

- La persona de carga dice que el sistema «debería» aceptar el código en minúsculas al consultar. ¿Es un defecto o un cambio de intención? ¿Cómo lo decidís?
  *Pista:* la cita de Spec Kit en el primer bloque de la parte 2, y el criterio de la spec sobre la consulta.
- ¿En qué orden cambiás los artefactos cuando cambia lo que se quiere, y qué corrés después?
  *Pista:* la consigna de la parte 4, y la cita de Microsoft en el primer bloque de la parte 2.
- Analyze te informa dos textos atrasados en `tasks.md` y converge dice «Converged». ¿Quién los corrige?
  *Pista:* el segundo bloque de la parte 2.
- El plan anotó tres «desvíos de la spec». ¿Qué hacés con la spec?
  *Pista:* «Otra deriva, que nace en el plan», en la parte 4, y el aviso de Spec Kit en el primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el código no hace lo acordado: es un defecto y se corrige por una tarea, sin tocar la spec. Y en un cambio chico sin spec, que vive en un issue y un PR ([T-N8.0.3](#t-n8-0-3)).
  *Pista:* el primer «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los cuatro primeros pares salen de EJ-N8.9 y de EJ-N8.17; los demás son redacción de esta guía.

| Malo | Bueno |
| --- | --- |
| Cambiar la spec para que coincida con el código porque «el código ya lo hace» | Decidir primero si es un defecto o un cambio de intención |
| Agregar la consulta por código directamente en la API | La consulta por código, primero en `spec.md`, con su requisito y sus criterios |
| Dejar los textos de `tasks.md` que analyze marcó | Aplicar I1 e I2 a mano, porque ningún comando lo hace |
| Anotar un desvío en el plan y seguir | Ajustar la spec, o volver el plan a lo que la spec pide |
| Sobrescribir la respuesta anterior de clarify | Registrar el cambio con fecha y decir que la anterior queda ampliada |
| Un cambio sin analyze antes de implementar | Analyze después de tocar spec, plan y tareas |

**Antipatrones.** Corregir un defecto cambiando la spec; meter un cambio de comportamiento por una tarea de convergencia; esperar que converge concilie los documentos; cambiar la spec sin volver a correr el ciclo («Revising artifacts does not by itself deliver changed behavior»: revisar los artefactos no entrega por sí solo el comportamiento nuevo); dejar en el plan un desvío de la spec sin resolver.

**Puntos clave.**
- Antes de tocar nada: ¿defecto o cambio de intención?
- El defecto va por una tarea; el cambio, primero por la spec.
- El cambio baja por plan, tareas, analyze, implement y converge.
- Ningún comando concilia los artefactos: la deriva la arregla la persona.

#### 7. Anexo

El cambio de intención no tiene plantilla propia: queda en `spec.md`, en la sección de clarificaciones, como en EJ-N8.9. Esta es su forma comentada (las preguntas son criterio de esta guía):

```markdown
### Cambio de intención <AAAA-MM-DD> (pedido desde <funcionalidad o escenario>)

- Q: <la pregunta que el cambio responde> → A: <lo acordado, con los datos del caso>. <Qué respuesta anterior amplía o reemplaza.>
```

| Parte | Pregunta que la completa |
| --- | --- |
| Fecha y origen | ¿Cuándo se decidió, y qué funcionalidad o escenario lo pidió? |
| La pregunta | ¿Qué no respondía la spec, o qué respondía de otro modo? |
| Lo acordado | ¿Qué hace ahora el sistema, con qué datos y qué respuestas? |
| La respuesta anterior | ¿Queda ampliada o reemplazada? |
| Por qué no es un defecto | ¿El código hacía lo que decía la spec? |

Después del registro: el requisito nuevo (`FR-###`) y sus criterios, con id y clase de prueba; el plan y lo que lo acompaña; una fase nueva al final de `tasks.md`, con las pruebas primero; analyze; implement; converge; y la matriz con las filas nuevas.

**Lista de verificación.**
- [ ] Se decidió si es un defecto o un cambio de intención, y quedó escrito por qué.
- [ ] El cambio está registrado en la spec, con fecha y origen.
- [ ] El requisito y los criterios nuevos tienen id y clase de prueba.
- [ ] El plan, el contrato y las tareas bajan el cambio; las tareas, con las pruebas primero.
- [ ] Analyze corrió, y sus hallazgos se aplicaron o tienen motivo.
- [ ] Implement y converge llegaron a «Converged», y la matriz tiene las filas nuevas.
- [ ] Ningún texto de los artefactos contradice el cambio.

**Fuentes.** Las de [T-N8.4.4](#t-n8-4-4), con la misma fecha. En esta sección, de Spec Kit `v1.4.9`: `docs/how-to/evolving-specs.md` (líneas 15-17, 40-48, 52-53, 62-64 y 68-69). Microsoft Learn, «Scale spec-driven development for team collaboration», unidad 10 del módulo sobre Spec Kit (material de formación del proveedor; actualizada el 3/7/2026): https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration. EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`, §8 y §9; `specs/001-alta-tramo/spec.md`. EJ-N8.17: `b/specs/002-pruebas-e2e-nuevo-tramo/plan.md` («Desvíos de la spec») y `spec.md` (`FR-008`).
