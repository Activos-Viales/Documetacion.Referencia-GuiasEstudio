---
doc_id: guia-08-sdd-en-equipo
doc_type: study-guide
title: "SDD en equipo"
version: 0.1.0
status: borrador
origin: ai-assisted
confidence: "alta en lo citado de fuentes oficiales (GitHub Docs y el repositorio de Spec Kit en v1.4.9, commit 37ab63b, cada cita con su página y su fecha) y en lo capturado en SALIDA.md (EJ-N14.1, EJ-N14.3, EJ-N14.5 y la parte (a) de EJ-N14.6); media en lo rotulado «Inf.» y «convención de la guía» (el reparto de una spec, un issue y un dueño con su agente es convención, no prescripción de Spec Kit ni de GitHub), en T-N14.1.3, que es una hipótesis con una sola fuente, y en lo que lleva los rótulos «autopublicado», «proveedor», «parte interesada» o «sólo el resumen»; los datos del caso son ILUSTRATIVOS. Las ausencias valen para las fuentes leídas, con su búsqueda: no son un «no existe». Lo de GitHub en vista previa lleva su fecha y puede cambiar. NO SE CORRIÓ para esta guía, y ningún capítulo muestra su salida: EJ-N14.4 (assess con el agente, A CONSTRUIR), la parte (b) de EJ-N14.6 (la numeración de dos specs en dos clones, A CONSTRUIR) y EJ-N14.7 (lo que pide un repositorio en GitHub: se captura con la publicación del repositorio de guías). Las cuatro plantillas (requerimiento.yml, pull_request_template.md, CODEOWNERS y ruleset-rama-principal.json) se escribieron con las páginas leídas y no se probaron en un repositorio. SIN VERIFICAR: lo que cada sección marca así, entre otras cosas si GitHub acepta el formulario y si importa el ruleset tal como están, si pone sola la plantilla de PR cuando se abre con una orden, qué columnas trae un tablero nuevo, la palabra de cierre de un PR apilado al reapuntarlo, qué se hace cumplir en un repositorio privado gratuito más allá de lo que dicen las páginas citadas, si la numeración por fecha y hora evita el choque de números, qué pasa con las tareas hechas al regenerar tasks.md, y la cuenta de EJ-N14.1 en Windows"
owner: "<responsable del repo de guías>"
last_review: 2026-12-09
audience: [practicante que ya usó la guía 5 y ahora trabaja con otros sobre el mismo repositorio, quien coordina a ese grupo]
prerequisites: ["Guía 5: U-N8.0 a U-N8.3; U-N8.4, para U-N14.6", "Complemento de Entorno: U-N6.1; U-N6.6, para T-N14.6.4", "Guía 4: U-N11.2, por la guía 5", "Recomendada, no requisito: guía 3, U-N7.3 para U-N14.3, y U-N7.5 y U-N7.6 para T-N14.1.3, que se puede saltear sin perder el hilo"]
sdk_validado: "Spec Kit: el clon de github/spec-kit en la etiqueta v1.4.9 (commit 37ab63b4bd3040d66dbdabfe212007500bf34b9d), leído con git 2.47.3, GNU bash 5.2.37 y Python 3.13.5, sin instalar Spec Kit (EJ-N14.1, 2026-12-09); Python 3.13.5 y PyYAML 6.0.2, en Linux (EJ-N14.3 y EJ-N14.5, 2026-12-09); Python 3.13.5 y PyYAML 6.0.2, en Linux (EJ-N14.5, vuelta a correr el 2026-12-10); Python 3.13.5, sin paquetes, en Linux (EJ-N14.6, parte (a), 2026-12-10); specify-cli 1.4.9 (commit 37ab63b), con las extensiones assess 1.0.3 y git 1.0.11, instalado en python:3.13.18-slim con uv 0.13.13 y git 2.47.3, y Claude Code 2.1.310 con el modelo claude-opus-5-5, sin interfaz interactiva y sin acceso a la web (EJ-N14.4 y EJ-N14.6, parte (b), 2026-12-10). Ninguna salida capturada salió de GitHub: sus versiones se anotan cuando se capture EJ-N14.7; GitHub, a la fecha de cada página citada (2026-12-09)"
# traces: los ejemplos que existen al 2026-12-10. EJ-N14.2 es externo (se cita con URL y etiqueta); EJ-N14.6 tiene sus dos partes.
# No se traza, hasta que exista: EJ-N14.7 (se captura con la publicación).
traces: [U-N14.1, U-N14.2, U-N14.3, U-N14.4, U-N14.5, U-N14.6, U-N14.7,
         T-N14.1.1, T-N14.1.2, T-N14.1.3,
         T-N14.2.1, T-N14.2.2, T-N14.2.3, T-N14.2.4,
         T-N14.3.1, T-N14.3.2, T-N14.3.3, T-N14.3.4,
         T-N14.4.1, T-N14.4.2, T-N14.4.3,
         T-N14.5.1, T-N14.5.2, T-N14.5.3,
         T-N14.6.1, T-N14.6.2, T-N14.6.3, T-N14.6.4,
         T-N14.7.1, T-N14.7.2,
         EJ-N14.1, EJ-N14.2, EJ-N14.3, EJ-N14.4, EJ-N14.5, EJ-N14.6]
related: [Guias/05-Desarrollo-Con-SDD/, Guias/Complemento-Entorno-Contenedores-Git-CI/, Ejemplos/08-SDD-En-Equipo/, "Ejemplos/05-SDD/ (el repositorio de EJ-N8.5, del que parte EJ-N14.4)", "Spec Kit en v1.4.9 (github/spec-kit, 37ab63b; EJ-N14.1 y EJ-N14.2)"]
guia: 8
nucleos: [N14]
escenarios: [E7, E1, E2]
---

# SDD en equipo

<a id="indice"></a>
## Índice

- [U-N14.1 Qué deja Spec Kit al equipo y qué no](#u-n14-1)
  - [T-N14.1.1 Artefactos, no gestión](#t-n14-1-1)
  - [T-N14.1.2 Los tres niveles de reparto](#t-n14-1-2)
  - [T-N14.1.3 SDD y Scrum: una hipótesis a contrastar](#t-n14-1-3)
- [U-N14.2 Issues y Projects: con qué se gestiona](#u-n14-2)
  - [T-N14.2.1 El issue: formulario, tipo y etiquetas](#t-n14-2-1)
  - [T-N14.2.2 Sub-issues, dependencias y asignación](#t-n14-2-2)
  - [T-N14.2.3 Estados y tablero](#t-n14-2-3)
  - [T-N14.2.4 Cómo se llevan: del *triage* al cierre](#t-n14-2-4)
- [U-N14.3 Relevar: del pedido al issue](#u-n14-3)
  - [T-N14.3.1 Relevar es de personas](#t-n14-3-1)
  - [T-N14.3.2 El issue de entrada](#t-n14-3-2)
  - [T-N14.3.3 Evaluar antes de especificar: assess](#t-n14-3-3)
  - [T-N14.3.4 Quién escribe y quién valida la spec](#t-n14-3-4)
- [U-N14.4 El requerimiento nuevo](#u-n14-4)
  - [T-N14.4.1 Clasificar: defecto, cambio chico, idea o cambio de intención](#t-n14-4-1)
  - [T-N14.4.2 El defecto y el cambio chico: sin spec](#t-n14-4-2)
  - [T-N14.4.3 Spec nueva o spec revisada](#t-n14-4-3)
- [U-N14.5 Repartir: una spec, un issue, un dueño con su agente](#u-n14-5)
  - [T-N14.5.1 La convención de la guía](#t-n14-5-1)
  - [T-N14.5.2 Matices y contras](#t-n14-5-2)
  - [T-N14.5.3 De las tareas a los issues, y cómo se sigue](#t-n14-5-3)
- [U-N14.6 El PR: de la rama de la spec a la fusión](#u-n14-6)
  - [T-N14.6.1 Un PR, un propósito](#t-n14-6-1)
  - [T-N14.6.2 La plantilla y el vínculo con el issue](#t-n14-6-2)
  - [T-N14.6.3 Revisar y aprobar](#t-n14-6-3)
  - [T-N14.6.4 Reglas de rama: ruleset y CODEOWNERS](#t-n14-6-4)
- [U-N14.7 Lo que cuesta y lo que no se sabe](#u-n14-7)
  - [T-N14.7.1 Costos y datos, con su peso](#t-n14-7-1)
  - [T-N14.7.2 Lo que no se sabe](#t-n14-7-2)

<a id="lamina"></a>
## La lámina de la guía

![LG-08](LG-08-pantalla.png)

Es la pizarra «SDD en equipo: el recorrido de un requerimiento»: cómo un pedido que llega a un equipo se vuelve un issue, el issue una spec con su dueño, y la spec un cambio revisado y fusionado. Son ocho pasos (EQ-1 a EQ-8), con lo que deja cada uno y quién lo hace: la persona, su agente o GitHub. Una zona marca lo que es convención de la guía (★) y otra, lo que no se sabe.

Archivos: [LG-08-pantalla.png](LG-08-pantalla.png) (pantalla), [LG-08.png](LG-08.png) (impresión), [LG-08.svg](LG-08.svg) y su definición, [LG-08.def.json](LG-08.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n14-1"></a>
## U-N14.1 Qué deja Spec Kit al equipo y qué no

Marca PPS: sin fuente en el Plan

**Qué es.** Con la guía 5 llevaste una funcionalidad del caso de punta a punta, vos con tu agente. Ahora son varias personas sobre el mismo repositorio, y aparecen preguntas que el ciclo de Spec Kit no contesta: quién toma cada trabajo, dónde se anota un pedido y cómo se ve el avance sin preguntarle a cada uno. Este capítulo separa tres cosas: lo que pone Spec Kit, que son archivos que el equipo revisa; lo que pone GitHub, que es el lugar donde se gestiona; y lo que decide el equipo, porque ninguna herramienta lo decide por él. Después muestra qué unidad de trabajo puede recibir cada persona, y cierra con una pregunta que queda abierta: cómo se lleva SDD con Scrum. Lo que Spec Kit no trae no se afirma de memoria: se mide con una búsqueda sobre su repositorio (EJ-N14.1).

**Para quién.** El practicante que ya usó la guía 5 y ahora comparte el repositorio con otros, y quien coordina a ese grupo. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Armás una tabla de tres columnas que dice, para cada necesidad del equipo, qué pone Spec Kit, qué pone GitHub y qué tiene que decidir el equipo, con la fuente de cada fila. Nombrás las tres unidades de trabajo que una persona puede recibir. Y decís, de la relación entre SDD y Scrum, qué afirma una fuente y qué es una lectura de esta guía. Se comprueba con la prueba de identificación: la pregunta de cada sección, con el término tapado. Este capítulo todavía no ejercita puntos de la definición de terminado.

**Qué hay que saber antes.**
- [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1) (guía 5, «Qué es SDD y por qué existe»): el ciclo de Spec Kit y los archivos que deja cada paso ([T-N8.1.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3)). Acá no se vuelve a explicar.
- [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno): el repositorio, la rama corta y el PR (*pull request*, la solicitud de integración que otro revisa antes de fusionar).
- Recomendada, no obligatoria: la guía 3, en [U-N7.5](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) y [U-N7.6](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6) (backlog, «terminado» y Sprint). Sólo la usa [T-N14.1.3](#t-n14-1-3), que glosa cada término en una línea. Si no leíste la guía 3, podés saltear esa sección sin perder el hilo de la guía.

**Cómo se lee.**
Vale para toda la guía: los capítulos siguientes remiten acá y suman sólo lo propio.
- **Los rótulos que se repiten en toda la guía.** «Inf.» marca una inferencia: una conclusión que esta guía saca juntando fuentes, y que ninguna de ellas dice con esas palabras. «Convención de la guía» marca una regla que la guía elige para ordenar el trabajo y que ni Spec Kit ni GitHub prescriben. Una de ellas tiene nombre propio, «la convención de reparto»: una spec con su issue padre, su rama, su PR y un dueño con su agente, que se enseña en [T-N14.5.1](#t-n14-5-1). «En las fuentes leídas no aparece» marca una ausencia: dice dónde se buscó, y no quiere decir «no existe». «Vista previa», con su fecha, marca una función que GitHub ofrece pero avisa que puede cambiar. «Sólo el resumen» dice que de un texto se leyó nada más que su resumen. SIN VERIFICAR marca lo que no se pudo comprobar. Lo que no lleva rótulo sale de una fuente, que se nombra al lado.
- **El peso de cada fuente.** No todas valen lo mismo, y el texto lo dice cada vez: «oficial» es lo que el proyecto Spec Kit publica de sí mismo, en su etiqueta `v1.4.9`, y lo que dice GitHub Docs; «proveedor» es quien publica o vende una herramienta y cuenta lo suyo: Microsoft, con un curso sobre Spec Kit con ejemplos hipotéticos («material de formación del proveedor») y con su blog (Spec Kit lo publica GitHub, y GitHub es de Microsoft desde 2018), o SmartBear, que vende una herramienta de revisión; «experiencia de una empresa» es lo que una empresa publica de su propio trabajo, con sus números o sin ellos; «analista» es la opinión firmada de una persona que observa equipos, sin datos; «parte interesada» es una empresa que opina sobre un tema en el que vende otra cosa; un estudio va «revisado por pares» o como *preprint*, que todavía no pasó esa revisión. «Autopublicado» es una marca: el texto lo publica su autor, sin revisión de otros. La lista ordenada de las clases, y cuánto pesa cada una, está en [T-N14.7.1](#t-n14-7-1).
- **Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.
- **«Dueño de la spec».** Es la persona que responde por que una spec diga lo que hay que construir y siga al día. El término sale del curso de Microsoft («One developer owns the spec») y la guía lo adopta como convención en [T-N14.5.1](#t-n14-5-1).
- **«Agente».** En esta guía es siempre el agente de código local de cada persona, el de la guía 4 ([T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1)).
- **Spec Kit, la versión.** Todo lo que el capítulo dice de Spec Kit sale de su repositorio público, `github/spec-kit`, en la etiqueta `v1.4.9`. Una etiqueta (*tag*) es el nombre fijo que git le pone a una versión. Qué es Spec Kit y quién lo mantiene está en la guía 5 ([T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1)). Las citas van en inglés, como están en la fuente, con su traducción cuando hace falta.

**Temas.** [T-N14.1.1 Artefactos, no gestión](#t-n14-1-1) · [T-N14.1.2 Los tres niveles de reparto](#t-n14-1-2) · [T-N14.1.3 SDD y Scrum: una hipótesis a contrastar](#t-n14-1-3)

```mermaid
flowchart LR
  SK["Spec Kit<br/>archivos que el equipo revisa<br/>T-N14.1.1"] --> R["Qué recibe cada persona<br/>la spec, una historia o una tarea<br/>T-N14.1.2"]
  GH["GitHub<br/>el pedido, quién lo tiene y el avance<br/>U-N14.2"] --> R
  EQ["El equipo<br/>lo que ninguna herramienta decide"] --> R
  R -.-> H["Y con Scrum<br/>una hipótesis a contrastar<br/>T-N14.1.3"]
```

<a id="t-n14-1-1"></a>
### T-N14.1.1 Artefactos, no gestión

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.1 (AC, construido y corrido)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué parte del trabajo de un equipo cubre Spec Kit y qué parte no; cómo se comprueba una ausencia con una búsqueda que se puede repetir; y cómo se escribe esa ausencia sin decir más de lo que la búsqueda muestra.

**Qué se necesita.** El ciclo de Spec Kit ([T-N8.1.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-3)). Para repetir el ejemplo, `git`, una terminal con `bash` y Python 3 (se corrió en Linux; para Windows, ver el entorno, en la parte 4); para leerlo, nada.

Spec Kit ordena el camino de una idea al código y deja ese camino escrito en archivos: la spec, el plan y las tareas. Esos archivos viven en el repositorio, en una rama, y otra persona los puede leer y revisar. Eso es lo que le sirve a un equipo. Dentro de una funcionalidad, además, ordena: la spec les pone prioridad a las historias y `tasks.md` trae las tareas en orden. Lo que Spec Kit no hace es llevar la cuenta del trabajo del equipo: no dice quién toma cada cosa, ni qué pedido o qué funcionalidad va antes que otra, ni cuándo, ni muestra cómo viene el conjunto. Esa parte se llama acá «gestión», y la ponen el gestor del repositorio (en esta guía, GitHub) y los acuerdos del equipo. La sección muestra las dos mitades con sus fuentes, mide la segunda con una búsqueda sobre el repositorio de Spec Kit y termina con la tabla de tres columnas que vas a usar en el resto de la guía.

#### 2. Definición

**¿Qué parte del trabajo en equipo resuelve Spec Kit, y cuál queda afuera?**

**Respuesta: resuelve los artefactos, los archivos versionados que dicen qué se construye, cómo y en qué pasos, y que el equipo revisa; queda afuera la gestión.**

Resuelve que varias personas trabajen sobre el mismo texto y no sobre lo que cada una recuerda de una reunión. Un artefacto, acá, es un archivo que deja un paso del ciclo: `spec.md`, `plan.md` y `tasks.md`, más la constitución, que es común a todas las funcionalidades (guía 5: [T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1), [T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2), [T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1) y [T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)). El documento de método de Spec Kit lo dice en una frase (oficial): trabajar así «is supportive of a **team process**, where team-reviewed specifications are expressed and versioned, created in branches, and merged». Es decir: favorece un proceso de equipo en el que las especificaciones se revisan entre todos, se versionan, se crean en ramas y se fusionan.

El curso de Microsoft sobre Spec Kit (material de formación del proveedor, con un ejemplo hipotético de tres personas) describe el efecto: con los artefactos, las tres «reference the same specification for requirements, the same plan for architecture, and coordinated tasks for their specific responsibilities». Todas miran la misma spec para los requisitos, el mismo plan para la arquitectura y las mismas tareas para repartirse. Y quien revisa ve todo junto, porque la rama de la funcionalidad lleva «the spec.md, plan.md, tasks.md, and all implementation code for that feature».

**Qué no es:** no es un gestor de trabajo. Un gestor es la herramienta donde se anotan los pedidos, se asignan y se sigue su estado; en GitHub son los issues, que son las entradas donde se anota un pedido o un trabajo, y el tablero de Projects ([U-N14.2](#u-n14-2)). `tasks.md` se le parece, porque es una lista con casillas, pero dice en qué pasos se construye una funcionalidad y en qué orden, no quién hace cada paso ni cuándo. El formato de cada tarea, en la plantilla de Spec Kit, es «`[ID] [P?] [Story] Description`»: un número, una marca `[P]` si puede hacerse en paralelo, la historia a la que pertenece y la descripción. No tiene un lugar para el nombre de una persona. El orden sí está: la plantilla de la spec pide una prioridad para cada historia («Assign priorities (P1, P2, P3, etc.) to each story»), y la de tareas arma una fase por historia, en ese orden, y anota qué tarea espera a cuál («depends on T012, T013»). Es el orden dentro de una funcionalidad, no entre funcionalidades ni entre pedidos.

**¿Qué parte del trabajo dice quién toma cada cosa, qué pedido va primero y dónde se ve cómo viene el conjunto, y quién la pone?**

**Respuesta: la gestión del trabajo, que Spec Kit deja afuera de su ciclo. La pone el gestor del repositorio, y lo que el gestor no fija lo acuerda el equipo.**

Resuelve lo que los artefactos no dicen. Hay tres apoyos, de distinto peso.

- **Spec Kit lo dice de sí mismo (oficial).** Spec Kit trae una extensión incluida y opcional, `github`, con un solo comando, que pasa las tareas a issues ([T-N14.2.1](#t-n14-2-1)). Una extensión es un agregado que le suma comandos. El archivo que presenta la extensión explica por qué no está en el núcleo: «Creating GitHub issues is provider-specific project management, not part of the provider-neutral Spec-Driven Development lifecycle». Crear issues es gestión de proyecto, propia de un proveedor, y no forma parte del ciclo de SDD, que no depende de ninguno. Ese comando se ve en [T-N14.5.3](#t-n14-5-3).
- **El curso de Microsoft manda la asignación afuera (material de formación del proveedor).** «Document task assignments explicitly in tasks.md or your project management system». Quién tiene cada tarea se anota en `tasks.md` o en el sistema de gestión del equipo. La forma de anotarlo en `tasks.md` que propone el curso, «[Assigned: Alex]», es del curso: la plantilla de Spec Kit no la trae.
- **El proyecto Spec Kit se gestiona con issues (oficial).** La guía que cuenta cómo se desarrolla Spec Kit dice que un pedido entra por un formulario de issue. Y aclara que no todo issue pasa por el ciclo: para un cambio acotado, lo que el issue registra «may be enough; it does not have to become an SDD `spec.md`», y «A separate SDD plan is not required for every issue». O sea que, en el propio proyecto, la lista de pedidos es una cosa y las specs son otra.

A esto se suma una medición, que es el ejemplo de la parte 4: en los archivos de documentación de Spec Kit, las palabras de la gestión de un equipo casi no aparecen.

**Qué no es:**
- **No es «Spec Kit no sirve para equipos».** Le deja al equipo los artefactos, y su plantilla de tareas sugiere una forma de repartirse, por historia ([T-N14.1.2](#t-n14-1-2)). Lo que no trae es dónde anotar y seguir ese reparto.
- **No es «no existe».** La medición vale para una versión y para un conjunto de archivos. Fuera de la documentación, el catálogo comunitario sí nombra algunas de esas palabras. Ese catálogo es un archivo del repositorio que lista extensiones hechas por terceros. De ellas, el archivo que las presenta dice que los mantenedores de Spec Kit «do **not review, audit, endorse, or support the extension code itself**»: no las revisan, no las auditan, no las avalan y no les dan soporte. En el catálogo, las 212 llevan `verified: false`, y de las que nombran esas palabras se leyó, para esta guía, la entrada del catálogo y no el código.
- **No es el método.** Cómo se ordena la lista de pedidos, con Scrum o sin él, es de la guía 3. Acá sólo se dice dónde vive.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E7 | Antes de repartir el trabajo del caso, el equipo sabe qué va a encontrar en el repositorio (los artefactos) y qué tiene que armar aparte (dónde se anota, quién toma qué y cómo se sigue) | C1: ver el párrafo de abajo. C2 a C5 y CTX-EXISTENTE no cambian nada |
| E1, E2 | No aplica como escenario propio: son las dos funcionalidades que el equipo va a repartirse. Sus artefactos son los de la guía 5, y el reparto está en [U-N14.5](#u-n14-5) | — |
| E3 a E6 | No aplica: el tema trata cómo se organiza el equipo, no una función del sistema | — |

En C1 hay una diferencia. Con el método tradicional (línea B, guía 3), el equipo también anota y reparte el trabajo en el gestor del repositorio, y eso no cambia: el Plan de Trabajo de la PPS (la práctica profesional supervisada de los primeros lectores de estas guías) pide que la coordinación se haga «por el gestor de incidencias del repositorio». Lo que cambia con SDD (línea C) es que en el repositorio hay, además, una spec, un plan y una lista de tareas por funcionalidad, que se revisan como se revisa el código.

#### 4. Ejemplos concretos

**EJ-N14.1 (AC, construido y corrido).** Demuestra cuántas veces aparecen, en el repositorio de Spec Kit, trece términos de la gestión de un equipo, y qué es cada aparición. Precondiciones: `git`, `bash` y Python 3, y conexión para clonar; no hace falta instalar Spec Kit ni un agente, porque es una búsqueda de texto. Resultado esperado: una tabla con la cantidad de archivos y de líneas por término, en dos alcances, y un término de control que tiene que dar más de cero. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/`, con `cuenta.sh`, `catalogo.py` y `SALIDA.md`.

**Entorno de la corrida.** 9/12/2026, en Linux; git 2.47.3, GNU bash 5.2.37 y Python 3.13.5; el clon de `https://github.com/github/spec-kit` en la etiqueta `v1.4.9`, commit `37ab63b4bd3040d66dbdabfe212007500bf34b9d`. Un clon es la copia local de un repositorio. El resultado no depende de un modelo ni de un agente: con la misma etiqueta, da lo mismo cada vez. En Windows hace falta una terminal con `bash`, como Git Bash o WSL (el subsistema de Windows para Linux). Ahí no se corrió (SIN VERIFICAR): el guion llama a `python3` y fija `LC_ALL=C.UTF-8`, y eso puede cambiar.

**Las órdenes.** Desde la carpeta del ejemplo:

```bash
git clone --branch v1.4.9 https://github.com/github/spec-kit.git
./cuenta.sh spec-kit
```

En la corrida registrada no se volvió a clonar: se usó un clon que ya estaba en esa etiqueta, y la salida lo muestra, con la etiqueta y el commit.

**Cómo cuenta.** `cuenta.sh` usa `git grep`, que busca un texto en los archivos que git tiene guardados para una versión. Busca en la etiqueta y no en la carpeta de trabajo, así que un cambio local no altera la cuenta. Lleva tres opciones: `-i`, que no distingue mayúsculas; `-F`, que toma el término al pie de la letra, y no como un patrón de búsqueda, donde un punto o un corchete valen otra cosa; y `-l` o `-n`, que listan archivos o líneas. No lleva `-w`, la opción que pide la palabra entera: por eso «assign» cuenta también «assigned» y «Assignment». Cuenta en dos alcances:

- **A:** todos los archivos `.md` del repositorio, menos la carpeta `tests/`. Es la documentación entera.
- **B:** `README.md`, `spec-driven.md`, `docs/`, `templates/`, `extensions/github/` y `extensions/git/`, con todos los tipos de archivo. Es lo que una persona lee y usa para trabajar.

No hace falta entender cada línea del guion para usarlo: lo que importa son los términos, los dos alcances y el control, que están en sus primeras líneas. El último término, `spec-driven`, es de control. Tiene que dar más de cero: si diera cero, la búsqueda estaría mal armada y los ceros de los demás no dirían nada.

Los dos archivos del ejemplo están enteros en su carpeta, `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/`. Acá va lo que enseña `cuenta.sh`: sus primeras líneas, con los términos, el control y los dos alcances.

```bash
#!/bin/bash
# EJ-N14.1 · Lo que Spec Kit no trae: cuenta de términos de gestión de equipo en el clon de Spec Kit.
# Uso: ./cuenta.sh <ruta al clon de github/spec-kit> [etiqueta]
# Busca en el árbol de la etiqueta (git grep), no en la carpeta de trabajo: no depende de cambios locales.
# -i no distingue mayúsculas; -F toma el término al pie de la letra. Sin -w: «assign» también cuenta «assigned» o «Assignment».
set -u
export LC_ALL=C.UTF-8   # los recortes de contexto cuentan caracteres, no bytes
SK=${1:?falta la ruta al clon}; TAG=${2:-v1.4.9}
g(){ git -C "$SK" "$@"; }
TERMINOS=("sprint" "scrum" "product owner" "backlog" "assign" "assignee" "elicit" "interview" "per developer" "one spec" "spec per" "cloud agent" "coding agent")
CONTROL="spec-driven"
A=('*.md' ':(exclude)tests/')
B=(README.md spec-driven.md docs templates extensions/github extensions/git)
```

El resto del guion cuenta archivos y líneas de cada término en los dos alcances, lista cada aparición (menos las de «coding agent») con 70 caracteres a cada lado, busca «sprint», «scrum», «product owner» y «backlog» fuera de los `.md` y pasa los dos catálogos de extensiones por `catalogo.py`. Ese programa lista las entradas del catálogo que nombran, en su nombre, su descripción o sus etiquetas, alguno de siete de los trece términos (`sprint`, `scrum`, `product owner`, `backlog`, `assign`, `elicit` e `interview`), y cuenta cuántas traen `verified=True`.

**La salida: la cuenta.** Cada celda es «archivos / líneas».

```text
### clon
etiqueta: v1.4.9
commit: 37ab63b4bd3040d66dbdabfe212007500bf34b9d
fecha del commit: 2026-12-08T15:09:52Z
archivos en la etiqueta: 1097
alcance A (todos los .md, menos tests/): 235 archivos
alcance B (README.md, spec-driven.md, docs/, templates/, extensions/github/, extensions/git/; todos los tipos): 193 archivos

### cuenta: archivos y líneas con cada término
término         | A: arch/lín | B: arch/lín
sprint           | 0 / 0        | 0 / 0       
scrum            | 0 / 0        | 0 / 0       
product owner    | 0 / 0        | 0 / 0       
backlog          | 2 / 2        | 1 / 1       
assign           | 14 / 22      | 10 / 15     
assignee         | 1 / 1        | 1 / 1       
elicit           | 2 / 3        | 0 / 0       
interview        | 2 / 3        | 0 / 0       
per developer    | 0 / 0        | 0 / 0       
one spec         | 1 / 1        | 1 / 1       
spec per         | 2 / 3        | 0 / 0       
cloud agent      | 0 / 0        | 0 / 0       
coding agent     | 43 / 92      | 31 / 67     
spec-driven      | 39 / 118     | 19 / 39     
(«spec-driven» es el término de control: tiene que dar más de cero; si da cero, la búsqueda está mal armada.)
```

**La salida: los catálogos de extensiones.** Es el tramo final de la salida. Las dos entradas que se omiten, marcadas con `[…]`, están en `SALIDA.md`: una coincide sólo por una etiqueta, y la otra conecta Spec Kit con el gestor de otra empresa, que esta guía no trata.

```text
### el catálogo de extensiones: entradas que nombran alguno de los términos (nombre, descripción o etiquetas)
--- extensions/catalog.json: 5 extensiones; traen la clave verified: 0; con verified=True: 0
--- extensions/catalog.community.json: 212 extensiones; traen la clave verified: 212; con verified=True: 0
agent-assign | Agent Assign | verified=False | términos: assign | Assign specialized Claude Code agents to spec-kit tasks for targeted execution
[…]
retro | Retro Extension | verified=False | términos: sprint | Sprint retrospective analysis with metrics, spec accuracy assessment, and improvement suggestions.
team-assign | Team Assign | verified=False | términos: assign | Assign tasks.md items to human engineers, split into subtasks, and generate a per-engineer workboard
```

**Fuera de los `.md`.** La salida trae también la búsqueda de «sprint», «scrum», «product owner» y «backlog» en todos los tipos de archivo. «Sprint» da 2 archivos: el catálogo comunitario y una prueba de `tests/`. «Scrum» da 1: el catálogo comunitario. «Product owner» da 0. «Backlog» da 2, los mismos dos `.md` de la cuenta.

La salida completa, con cada línea encontrada y 70 caracteres de contexto a cada lado, está en `SALIDA.md`.

**Qué es cada aparición.** La cuenta sola no alcanza: hay que leer las líneas. Leídas una por una, dan esto:

| Término | Qué se encontró |
| --- | --- |
| `sprint`, `scrum`, `product owner` | En los 235 archivos `.md`, ninguna aparición. En todo el repositorio, «sprint» está en la descripción de una extensión comunitaria (`retro`) y en una frase de prueba de `tests/`; «scrum», en la descripción de otra extensión comunitaria, la que conecta Spec Kit con el gestor de otra empresa; «product owner», en ningún archivo |
| `backlog` | Dos líneas: la descripción de una aplicación de terceros, en la lista de la comunidad, y un boletín del proyecto. Ninguna es un comando ni una plantilla |
| `assign` | 22 líneas en 14 archivos `.md`; en el alcance B, 15 líneas en 10 archivos, 9 de ellos `.md`. Los dos alcances se solapan: juntos, sin repetir, son 24 líneas. Asignan una severidad (4), una prioridad a una historia (2) o un número de tarea (2); describen la aplicación de ejemplo Taskify, donde los usuarios se asignan tareas (4); son una variable de un guion (3), un nombre de fantasía para las tareas (1), el campo `assignee` de un ejemplo de configuración (1) o una asignación automática que se quitó de un flujo del proyecto (1); y seis nombran dos extensiones comunitarias, Team Assign y Agent Assign. Ninguna asigna una spec, un issue o una tarea a una persona como función de Spec Kit |
| `elicit`, `interview` | Tres líneas cada uno. «Elicit», en dos boletines que reseñan artículos de terceros. «Interview», una vez en la etapa `research` de `assess`, que nombra las entrevistas como fuente de evidencia, y dos en un boletín. `assess` es una extensión incluida y opcional de Spec Kit, que evalúa una idea antes de que se escriba su spec ([T-N14.3.3](#t-n14-3-3)) |
| `one spec`, `spec per` | Ninguna aparición pertinente. La de «one spec» es un falso positivo, una coincidencia que no es lo que se buscaba: «al**one spec**ifies». De las tres de «spec per», dos son «spec persistence» y una, «spec per task», está en un boletín que reseña un artículo ajeno |
| `per developer`, `cloud agent` | Ninguna aparición |
| `coding agent` | 92 líneas en 43 archivos `.md`. No se leyeron una por una |

De los catálogos: el de las extensiones incluidas trae 5, y ninguna nombra estos términos. El comunitario trae 212, y cinco nombran alguno de los siete términos que busca `catalogo.py`; con los otros seis no se buscó en los catálogos. Una de ellas, `team-assign`, dice hacer justo lo que falta: «Assign tasks.md items to human engineers, split into subtasks, and generate a per-engineer workboard». Es de un tercero, lleva `verified: false`, y de ella se leyó sólo esa línea.

**Lo que esta corrida no dice.**
- Cuenta texto en una etiqueta. No dice qué hace una extensión comunitaria, ni si funciona.
- No busca sinónimos ni otros idiomas: los términos son los trece de la lista. «Developer» no está entre ellos, y la plantilla de tareas sí habla de «Developer A» ([T-N14.1.2](#t-n14-1-2)).
- Los ceros valen para el alcance que se indica. Por eso la ausencia se escribe con su alcance, como en la parte 6.

#### 5. Preguntas guía

- Un compañero dice: «Spec Kit ya trae las tareas, así que no hace falta un tablero». ¿Qué dice `tasks.md` y qué no dice? *Pista: el formato de una tarea, en el «qué no es» del primer bloque de la parte 2.*
- ¿Por qué la cuenta lleva un término que tiene que dar más de cero? ¿Qué concluirías si diera cero? *Pista: «Cómo cuenta», en la parte 4.*
- Tenés que escribir, en un informe, que Spec Kit no trae asignación de personas. ¿Qué tres datos le ponés a la frase para que otro la pueda comprobar? *Pista: el par malo y bueno de la parte 6, y la lista de verificación de la parte 7.*
- En el catálogo comunitario hay una extensión que dice asignar tareas a personas. ¿Alcanza con eso para decir que Spec Kit lo resuelve? *Pista: el segundo «qué no es» de la parte 2.*
- ¿Cuándo no aplica? Cuando trabaja una sola persona con su agente: no hay nada que repartir, y los artefactos de la guía 5 alcanzan. Tampoco aplica tal cual a otra versión de Spec Kit: la cuenta es de `v1.4.9` y hay que repetirla.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Spec Kit no tiene nada de equipos» | «En los 235 archivos `.md` de Spec Kit `v1.4.9` (todos, menos `tests/`), "sprint", "scrum" y "product owner" no aparecen. Fuera de los `.md`, "sprint" y "scrum" están en descripciones del catálogo comunitario» |
| «No existe una forma de asignar tareas con Spec Kit» | «En las 24 líneas con "assign" que se leyeron, ninguna asigna un trabajo a una persona como función de Spec Kit. Hay una extensión comunitaria que dice hacerlo; no se leyó su código» |
| «Como tenemos `tasks.md`, la gestión ya está» | «`tasks.md` dice los pasos de una funcionalidad. Quién toma cada una, y cómo se sigue, lo anotamos en los issues» |
| Una cuenta sin término de control | La misma cuenta con un término que tiene que aparecer, para saber que la búsqueda funciona |

**Antipatrones.**
- **Leer el número y no las líneas.** «Assign» da 22 líneas, y ninguna es lo que se buscaba. Sin leerlas, el número engaña para un lado o para el otro.
- **Pasar de «no aparece» a «no existe».** La búsqueda tiene una versión, un alcance y una lista de términos. Lo que queda fuera de los tres no se sabe.
- **Instalar una extensión porque está en el catálogo.** Estar en el catálogo comunitario no es un aval: el propio proyecto dice que no revisa ese código.
- **Esperar que la herramienta reparta.** Spec Kit no asigna. Si nadie lo decide, dos personas terminan trabajando sobre lo mismo.

**Puntos clave.**
- Spec Kit le deja al equipo artefactos versionados que se revisan: la constitución, la spec, el plan y las tareas.
- La gestión (dónde se anota un pedido, quién lo toma, qué pedido va primero y cómo viene el conjunto) queda fuera de su ciclo. Lo dice el propio proyecto de su extensión de issues.
- Dentro de una funcionalidad sí ordena: la prioridad de las historias y el orden de las tareas.
- En esta guía, la gestión la pone GitHub, y lo que GitHub no fija lo decide el equipo.
- Una ausencia se escribe con su versión, su alcance y sus términos, y se comprueba leyendo las líneas, no sólo contándolas.

#### 7. Anexo

**La tabla de tres columnas.** Es el artefacto de la sección, y no tiene archivo propio: se arma una vez, al empezar a trabajar en equipo, y se revisa cuando cambia la herramienta. Cada fila es una necesidad, con la pregunta que la completa. La tabla de abajo es la del caso. Las columnas «Spec Kit» y «GitHub» remiten a la sección que presenta cada pieza. La última columna es convención de la guía: son las decisiones que, en las fuentes leídas, ninguna de las dos herramientas toma.

| Necesidad (pregunta que la completa) | Spec Kit | GitHub | Lo decide el equipo |
| --- | --- | --- | --- |
| ¿Qué reglas valen para todas las funcionalidades? | La constitución ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)) | — | Quién la mantiene |
| ¿Qué tiene que hacer el sistema, y con qué criterios? | `spec.md` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) | — | Quién la escribe y quién la valida ([T-N14.3.4](#t-n14-3-4)) |
| ¿Cómo se construye, y en qué pasos? | `plan.md` y `tasks.md` ([T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1), [T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)) | — | Quién revisa el plan antes del código |
| ¿Dónde se anota un pedido? | No lo trae | El issue ([T-N14.2.1](#t-n14-2-1)) | Qué datos mínimos lleva ([T-N14.3.2](#t-n14-3-2)) |
| ¿Quién toma cada trabajo? | No lo trae. La plantilla de tareas sugiere repartir por historia, sin anotar quién | La asignación del issue ([T-N14.2.2](#t-n14-2-2)) | Qué unidad recibe cada persona ([T-N14.1.2](#t-n14-1-2)) y con qué regla ([T-N14.5.1](#t-n14-5-1)) |
| ¿En qué orden y cuándo? | Dentro de una funcionalidad: la prioridad de cada historia (P1, P2, P3), en `spec.md`, y el orden de las tareas, en `tasks.md`. Entre pedidos o entre funcionalidades, y cuándo: no lo trae | Los campos y la iteración del tablero ([T-N14.2.3](#t-n14-2-3)) | La prioridad entre pedidos. Con Scrum, lo ordena la guía 3 ([U-N7.5](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5)) |
| ¿Dónde se ve el avance? | Las casillas de `tasks.md`, dentro de una funcionalidad | Los estados y el tablero ([T-N14.2.3](#t-n14-2-3)) | Cuál de los dos se mira ([T-N14.5.3](#t-n14-5-3)) |
| ¿Quién aprueba un cambio? | — | El PR y su revisión ([U-N14.6](#u-n14-6)) | Quién revisa y cuántas aprobaciones hacen falta |

**Qué quiere decir «No lo trae».** Vale para lo que se leyó: Spec Kit `v1.4.9`, los archivos de «Fuentes» y las líneas de EJ-N14.1, con sus trece términos. Para la fila del orden se buscó, además, «priorit» en esos archivos y en la carpeta `templates/`: son 32 líneas, y las que ordenan trabajo lo hacen dentro de una funcionalidad. No quiere decir que no exista en otra versión ni en una extensión comunitaria. Dos extensiones incluidas, `assess` y `bug`, trabajan sobre una idea o sobre un defecto que ya llegó ([T-N14.3.3](#t-n14-3-3), [T-N14.4.2](#t-n14-4-2)). Y el proyecto Spec Kit ordena sus propios pedidos en GitHub, con issues ([T-N14.2.4](#t-n14-2-4)): es su gestión, no una pieza del ciclo.

**Lista de verificación** de una afirmación de ausencia:
- [ ] Dice la versión: la etiqueta y, si hace falta, el commit.
- [ ] Dice el alcance: qué archivos se miraron y cuáles no.
- [ ] Dice los términos, y si se buscaron como palabra entera o como parte de una palabra.
- [ ] Tiene un término de control que dio más de cero.
- [ ] Las líneas encontradas se leyeron, y dice qué es cada una.
- [ ] Está escrita como «en (…) no aparece», no como «no existe».

**Fuentes.** Consultadas el 9/12/2026, como todas las del capítulo.
- Spec Kit `v1.4.9`, oficial: `spec-driven.md`, `templates/spec-template.md`, `templates/tasks-template.md`, `extensions/github/README.md`, `extensions/README.md` y `docs/guides/agentic-sdlc.md`, en `https://github.com/github/spec-kit/tree/v1.4.9`. En adelante, «Spec Kit `v1.4.9`».
- Microsoft Learn, «Scale spec-driven development for team collaboration», unidad 10 del curso de Spec Kit (material de formación del proveedor; fechada el 28/1/2026 y actualizada el 3/7/2026): `https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration`. En adelante, «el curso de Microsoft».
- EJ-N14.1: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`.

<a id="t-n14-1-2"></a>
### T-N14.1.2 Los tres niveles de reparto

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Las tres unidades de trabajo que una persona puede recibir cuando el equipo usa Spec Kit (la spec entera, una historia o una tarea), de qué fuente sale cada una y qué hay que acordar en cada caso.

**Qué se necesita.** [T-N14.1.1](#t-n14-1-1), y de la guía 5, qué es una spec ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) y qué es `tasks.md` ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)).

«Repartir el trabajo» no dice todavía qué se reparte. Una funcionalidad hecha con Spec Kit tiene tres tamaños a mano: la spec completa, cada historia de usuario que la spec trae adentro y cada tarea de `tasks.md`. Una historia de usuario dice qué quiere poder hacer una persona y para qué ([T-N7.3.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3)); la spec trae varias, con su prioridad. Las fuentes leídas muestran los tres (una plantilla que propone uno, un curso con un ejemplo hipotético y, fuera de Spec Kit, un equipo que cuenta su experiencia), y ninguna dice cuál conviene: que sean tres niveles, y que nadie elija, es una inferencia de esta guía (Inf.). La sección presenta cada nivel con su fuente y su peso, dice qué cambia al elegir uno y deja planteada la elección, que la guía hace más adelante, como convención, en [U-N14.5](#u-n14-5).

#### 2. Definición

**¿Qué unidad de trabajo recibe cada persona?**

**Respuesta: una de tres, que son los niveles de reparto: la spec entera, una historia de usuario dentro de la spec o una tarea de `tasks.md`; las fuentes leídas muestran las tres y no eligen una (Inf.).**

Resuelve una confusión que aparece el primer día: dos personas dicen «yo hago el alta de tramo» y una habla de toda la funcionalidad y la otra, de una pantalla. Nombrar el nivel evita eso.

| Nivel | Qué recibe la persona | Quién lo muestra | Peso de la fuente |
| --- | --- | --- | --- |
| La spec | Una funcionalidad entera, con su spec, su plan y sus tareas. Responde por la spec | El curso de Microsoft: «One developer owns the spec and is responsible for keeping it accurate» | Material de formación del proveedor; ejemplo hipotético |
| La historia | Una historia de usuario de la spec, con las tareas que la implementan | La plantilla de tareas de Spec Kit: «Developer A: User Story 1», «Developer B: User Story 2» | Oficial |
| La tarea | Una o varias tareas de `tasks.md` | El curso de Microsoft: «Mark each task with the assigned developer's name». La extensión `github` de Spec Kit, que pasa cada tarea a un issue | Material de formación del proveedor; oficial y opcional, la extensión |

**La spec.** El curso de Microsoft pide que cada funcionalidad tenga un responsable: «Assign clear ownership for each feature's specification and implementation. One developer owns the spec and is responsible for keeping it accurate. Multiple developers might implement different aspects, but ownership prevents diffusion of responsibility». Una persona es dueña de la spec y responde por mantenerla exacta; varias pueden implementar partes distintas, y tener un dueño evita que la responsabilidad se diluya. El mismo curso le da a cada spec su rama: «Create a dedicated feature branch for each specification». Fijate que lo que tiene un solo dueño es la spec, no el trabajo: el curso no dice que la implemente una sola persona.

**La historia.** La plantilla con la que Spec Kit genera `tasks.md` agrupa las tareas por historia de usuario: «Tasks are grouped by user story to enable independent implementation and testing of each story». Así cada historia se puede implementar y probar por separado. Y trae una sección, «Parallel Team Strategy», para cuando hay varias personas: primero el equipo completa junto la preparación y la base; después, «Developer A: User Story 1», «Developer B: User Story 2», «Developer C: User Story 3»; y al final, «Stories complete and integrate independently». Es el único de los tres niveles que sale de un archivo de Spec Kit. La plantilla dice cómo partir, y no dónde se anota quién es «Developer A».

**La tarea.** El curso de Microsoft reparte dentro de una funcionalidad por especialidad: «When multiple developers work on the same feature, use the task list to distribute work efficiently». Quien sabe de la API toma las tareas de la API, y así. Por el lado de Spec Kit, la extensión `github`, incluida y opcional, «turns a feature's `tasks.md` into dependency-ordered GitHub issues»: convierte las tareas en issues ordenados por dependencia. Lo que Spec Kit pasa a issues, entonces, son las tareas, no la spec ([T-N14.5.3](#t-n14-5-3)).

**Un contraste, en una línea.** Con Kiro, otra herramienta de SDD, una empresa cuenta que su equipo repartió por tarea: «distributed ownership so that each developer took responsibility for specific tasks» (experiencia de una empresa, publicada en el blog del proveedor, 15/10/2026). No es Spec Kit, y vale sólo para ver que el nivel de la tarea también aparece fuera de él.

**Qué no es:**
- **No es una regla de la herramienta.** El único nivel que sale de un archivo de Spec Kit, el de la historia, está en una plantilla que lo propone y no lo impone: «Parallel Team Strategy» es una de tres estrategias que la plantilla ofrece, para cuando hay varias personas («With multiple developers»). Y una frase que prescriba un nivel no aparece en lo que se buscó: tres cadenas («per developer», «one spec» y «spec per») en los archivos `.md` de `v1.4.9`, sin ninguna aparición pertinente (EJ-N14.1, en [T-N14.1.1](#t-n14-1-1)). Es una búsqueda estrecha: con otras palabras, o fuera de esos archivos, no se buscó.
- **No son niveles que se excluyen.** Se pueden combinar: un dueño por spec y, adentro, historias o tareas repartidas. Es lo que describe el curso de Microsoft.
- **No son «los tres niveles» de la guía 5.** Allá, [T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2) llama así a cuánto vive una spec después de entregada. Acá son tamaños de trabajo. Coincide el nombre y nada más.
- **No son roles.** BMAD, un marco que la guía 4 presenta, reparte el trabajo entre roles con nombre, pero esos roles son instrucciones que adopta un agente, no personas ([T-N11.5.1](../04-Agentes/Agentes.md#t-n11-5-1)). Acá se reparte entre personas.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E7 | Antes de asignar, el equipo dice en qué nivel reparte. Con eso, «tomar el alta de tramo» significa lo mismo para todos | C1: ver el párrafo de abajo. Lo demás no cambia |
| E1, E2 | No aplica como escenario propio: son las dos funcionalidades sobre las que la parte 4 muestra los tres niveles, y las que reparte [U-N14.5](#u-n14-5) | — |
| E3 a E6 | No aplica: el tema trata cómo se organiza el equipo, no una función del sistema | — |

En C1 hay una diferencia, que es una inferencia de esta guía (Inf.). Con el método tradicional (línea B), lo que hay para repartir es la historia o las tareas por capa en que se la parte ([U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)). Con SDD (línea C) aparece un nivel más, la spec, porque hay un archivo que alguien tiene que mantener exacto.

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio. Lo que muestra es una clasificación, y una clasificación no se ejecuta. El reparto del caso, con sus ramas y sus issues, es EJ-N14.6, en [U-N14.5](#u-n14-5).

**EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1)).** De ese ejemplo, esta sección usa un solo dato: en los archivos `.md` de Spec Kit `v1.4.9`, «per developer» no aparece, y «one spec» y «spec per» no dan ninguna aparición pertinente. Sirve para el primer «qué no es» de la parte 2, con el alcance que ahí se dice.

**Los tres niveles sobre el caso (ILUSTRATIVO).** No sale de un repositorio ni de una corrida: es un esquema para ver la diferencia, con personas inventadas, las mismas de los otros capítulos. Las historias son las del caso de estudio ([Caso de estudio, §3.2](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-historias)): HC-1 a HC-4 son del alta de tramo (E1), y HC-5 y HC-6, del bacheo (E2).

| Nivel | Cómo quedaría el reparto | Qué hay que acordar |
| --- | --- | --- |
| La spec | Ana recibe la spec del alta de tramo (E1), entera. Bruno, la del bacheo (E2) | Quién revisa la spec de cada uno, y qué hace Bruno mientras E1 no entregue la fila que E2 necesita |
| La historia | Hay una sola spec para E1. Ana toma HC-2 (el alta); Carla, HC-3 (la consulta) | Quién mantiene la spec, que ahora es de las dos, y quién hace la base común antes de separarse |
| La tarea | Hay una spec y un `tasks.md`. Ana toma las tareas del dominio y de la API; Carla, las de la pantalla | Dónde se anota quién tiene cada tarea, y qué tarea espera a cuál |

Lo que el esquema deja ver es que cuanto más chica es la unidad, más cosas comparten las personas (la spec, el plan, la rama) y más hay que coordinar. Es una inferencia de esta guía (Inf.), no un dato.

#### 5. Preguntas guía

- En tu equipo, hoy, ¿qué recibe cada persona: una spec, una historia o una tarea? ¿Todos contestan lo mismo? *Pista: la tabla de la parte 2; probá la respuesta con el esquema de la parte 4.*
- De los tres niveles, ¿cuál está escrito en un archivo de Spec Kit, y cuáles vienen de un curso? ¿Cambia eso cuánto confiás en cada uno? *Pista: la columna «Peso de la fuente» de la parte 2, y «Cómo se lee», en la apertura del capítulo.*
- Si una spec tiene un dueño y tres personas que implementan, ¿quién corrige la spec cuando el código descubre un caso nuevo? *Pista: la cita del párrafo «La spec», en la parte 2.*
- ¿Cuándo no aplica? Cuando la funcionalidad es tan chica que la hace una persona en una sentada: no hay nivel que elegir. Y cuando el pedido no lleva spec, como un defecto o un cambio chico ([T-N14.4.2](#t-n14-4-2)): ahí la unidad es el issue.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Spec Kit dice que cada desarrollador toma una spec» | «Un curso de Microsoft propone un dueño por spec; la plantilla de Spec Kit sugiere repartir por historia. Ninguna de las dos fuentes dice que sea la única forma» |
| «Ana hace tramos» | «Ana es dueña de la spec del alta de tramo; Carla toma, dentro de esa spec, la historia HC-3» |
| Repartir por tarea sin anotar quién tiene cada una | Repartir por tarea y anotar el reparto donde todos lo ven |

**Antipatrones.**
- **Mezclar niveles sin decirlo.** Una persona cree que tiene la spec y otra, que tiene una historia de esa spec. Las dos editan `spec.md`.
- **Tomar el ejemplo de un curso como norma.** El curso de Microsoft arma su caso con «imagine three developers»: es un ejemplo para enseñar, no la experiencia de un equipo.
- **Repartir por tarea lo que tiene dependencias fuertes.** La plantilla marca con `[P]` sólo las tareas que pueden ir en paralelo; las demás tienen orden.
- **Creer que dueño es único autor.** Que la spec tenga un dueño no quiere decir que nadie más la lea ni la corrija: quiere decir que alguien responde por ella.

**Puntos clave.**
- Con Spec Kit, una persona puede recibir la spec entera, una historia o una tarea.
- El nivel de la historia sale de la plantilla de Spec Kit; el de la spec y el de la tarea, de un curso del proveedor. Que sean tres niveles y que las fuentes no elijan es una inferencia de esta guía.
- Los niveles se combinan: un dueño por spec y, adentro, historias o tareas repartidas.
- Antes de asignar, el equipo dice en qué nivel reparte. La guía elige uno, como convención, en [T-N14.5.1](#t-n14-5-1).

#### 7. Anexo

**La ficha de reparto.** No tiene archivo propio: es una fila por cada trabajo que se reparte, y se anota donde el equipo lleve su gestión. Acá se comenta campo por campo; cómo queda en los issues del caso está en [T-N14.5.1](#t-n14-5-1).

| Campo | Pregunta que lo completa |
| --- | --- |
| Trabajo | ¿Qué funcionalidad del caso es? |
| Nivel | ¿Se entrega la spec entera, una historia o una tarea? |
| Quién lo recibe | ¿Qué persona responde por terminarlo? |
| Dueño de la spec | Si el nivel es la historia o la tarea, ¿quién responde por la spec que las contiene? |
| Qué comparte | ¿Con quién comparte la spec, el plan o la rama? |
| Qué espera | ¿Hay otro trabajo que tiene que estar antes? |

**Lista de verificación.**
- [ ] Cada trabajo repartido dice su nivel.
- [ ] Toda spec tiene un dueño, aunque la implementen varias personas.
- [ ] Ninguna persona recibió «una parte» sin que esté dicho de qué.
- [ ] Lo que se comparte y lo que se espera está escrito, no sobreentendido.

**Fuentes.** Las de [T-N14.1.1](#t-n14-1-1): Spec Kit `v1.4.9` (`templates/tasks-template.md` y `extensions/github/README.md`) y el curso de Microsoft. Además:
- AWS Architecture Blog, «How Dynata scaled AI across the development lifecycle with AI-DLC and Kiro IDE», 15/10/2026 (experiencia de una empresa, publicada en el blog del proveedor; leída en parte): `https://aws.amazon.com/blogs/architecture/how-dynata-scaled-ai-across-the-development-lifecycle-with-ai-dlc-and-kiro-ide/`.
- EJ-N14.1: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`.

<a id="t-n14-1-3"></a>
### T-N14.1.3 SDD y Scrum: una hipótesis a contrastar

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué dice la única fuente leída que trata SDD dentro de Scrum; qué lectura hace esta guía, y por qué es una inferencia; y cómo se pone una al lado de la otra para no confundirlas.

**Qué se necesita.** [T-N14.1.1](#t-n14-1-1). Ayuda haber leído la guía 3 ([U-N7.5](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) y [U-N7.6](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6)), pero no es requisito: cada término de Scrum lleva su glosa. **Esta es la única sección de la guía que se apoya en el backlog, el Sprint y «terminado», los de Scrum. Si no leíste la guía 3, podés saltearla: ninguna otra depende de ella.**

Quien trabaja con Scrum y empieza con SDD se pregunta dónde entra una cosa en la otra: si la spec va en el backlog, si las tareas de `tasks.md` son las del Sprint, si verificar contra la spec es lo mismo que cumplir la definición de terminado. Esta guía tiene una lectura, que se resume así: Scrum decide qué se hace y cuándo; SDD, cómo se construye. Es una inferencia (Inf.): no la dice Spec Kit, que no nombra a Scrum, y sólo se leyó un autor que trata el tema. La sección muestra primero qué dice ese autor, después la lectura de la guía, fila por fila al lado de sus citas, y al final qué falta para tomarla por cierta.

#### 2. Definición

**Los términos de Scrum, en una línea cada uno.** El *Product Backlog* es la lista ordenada de lo que falta hacer en el producto ([T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1)). El refinamiento es la conversación en que el equipo aclara y achica los elementos de esa lista ([T-N7.5.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2)). El *Sprint* es un período corto y fijo con un objetivo; empieza con una planificación (*Sprint Planning*), lleva su propia lista (*Sprint Backlog*) y termina con una revisión (*Sprint Review*) ([U-N7.6](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6)). La definición de terminado es la lista de condiciones que algo tiene que cumplir para contar como hecho (la explica la guía 2, en [T-N5.6.3](../02-Pruebas/Pruebas.md#t-n5-6-3)). El *Product Owner* es quien ordena el backlog.

**¿Qué dice la única fuente leída sobre SDD dentro de Scrum, y qué falta para darlo por cierto?**

**Respuesta: dice que el backlog lleva la intención y el contexto, que la spec detallada la escribe quien toma el trabajo, durante el Sprint, y que Scrum es el contenedor; es la opinión de un analista, sin datos de un equipo, y para darlo por cierto faltan otra fuente independiente y una prueba con un equipo. Por eso es una hipótesis a contrastar.**

Resuelve no tomar por sabido algo que sólo se leyó una vez. La fuente es un artículo de Yuval Yeret, «Is Spec-Driven Development a Step Forward or Back for Product Development?», del 9/6/2026, en el blog de Scrum.org, que lo toma del sitio del autor («Originally published on yuvalyeret.com»). Es, entonces, un texto autopublicado en origen: salió primero en el sitio de quien lo escribe. Y es de un analista: escribe lo que ve y lo que opina, sin medir a un equipo. Habla de SDD en general, y no nombra a Spec Kit ni a GitHub. Para esta guía se leyó entero. Dice cuatro cosas que importan acá.

- **El backlog no lleva la spec.** «A Product Backlog does not need to contain detailed specs». Para refinar y para planificar alcanza con lo que ya se buscaba antes de la IA: la meta, unos criterios de aceptación aproximados y el contexto. Su fórmula: «The Product Backlog should carry intent and context. The spec-driven loop should elaborate the work at the moment the work is being developed. These are different altitudes». El backlog lleva intención y contexto, y el ciclo de la spec desarrolla el trabajo cuando se lo está haciendo: son alturas distintas.
- **La spec se escribe al tomar el trabajo.** «The detailed spec belongs closer to execution. Once the work starts, a human team member, or a pair, or a small swarm, pulls a goal (e.g. from the Sprint Backlog or a kanban ready queue) and specifies, plans, and builds in collaboration with AI». Una persona, un par o un grupo chico toma una meta de la lista del Sprint y especifica, planifica y construye con la IA. Cuántos son, lo decide el equipo en cada caso: «It may involve one person and one agent», o dos personas con un agente, o todo el equipo sobre un elemento grande.
- **Scrum es el contenedor.** «Scrum gives the container. It does not need to micromanage the spec cycle inside the container». Scrum pone el marco y no tiene por qué meterse en el ciclo de la spec. La planificación del Sprint no es para partir las specs en tareas y estimarlas («NO», escribe), y el Sprint sigue sirviendo «as a focus mechanism», para decidir en qué se pone la atención.
- **El riesgo es la cascada en chico.** La cascada (*waterfall*) es trabajar por etapas que se entregan enteras: primero se escribe todo y después se construye. Si la spec se piensa como un documento que va de la gente del negocio a la que desarrolla, el autor avisa que eso «invites mini-waterfall behavior: write a lot, hand it off, let the builders build, and review the mess later»: escribir mucho, pasarlo, dejar que construyan y revisar el lío al final. La discusión de SDD y la cascada es de la guía 5 ([T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1)).

El artículo opina también sobre quién escribe la spec (el equipo, y no la persona de producto). Eso se trata, con otra fuente que dice lo contrario, en [T-N14.3.4](#t-n14-3-4).

**Qué no es:**
- **No es la Guía de Scrum.** Es un artículo de opinión que se publica en el blog de Scrum.org; la definición oficial de Scrum es otro documento.
- **No es un dato.** No hay un equipo medido ni una comparación.
- **No es sobre Spec Kit.** Lo que dice vale para SDD en general. Que valga para el ciclo de Spec Kit es parte de lo que falta contrastar.

**¿Cómo separo lo que una fuente dice de lo que yo concluyo al leerla?**

**Respuesta: escribiendo la conclusión como inferencia (Inf.), con su rótulo, y poniéndole al lado, fila por fila, la cita que la sostiene, o «no lo trata».**

Resuelve el error más común al leer: salir de un artículo con una idea propia y atribuírsela al autor. La tabla que sigue lo hace con la lectura de esta guía.

**De dónde viene la lectura.** «Scrum decide qué se hace y cuándo; SDD, cómo se construye» es una lectura de quienes armaron estas guías. Estuvo en una versión anterior de la guía 5, con una tabla de equivalencias, y se retiró de ahí porque no tenía una fuente que la sostuviera. Vuelve acá, reducida, como lo que es: una inferencia (Inf.) puesta al lado de lo que dice el único analista leído. «El mapa-simple» de la primera columna es el dibujo del recorrido del problema al incremento que usa la guía 3 (EJ-N7.1 (E, guía 3), en [U-N7.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-1)).

| Lectura de esta guía (Inf.) | Qué dice el analista leído |
| --- | --- |
| **Producto.** Del problema a las historias se trabaja igual con SDD que sin SDD: son los pasos 1 a 7 del mapa-simple, y los hace la persona | Coincide en parte. El backlog no cambia de nivel: «A Product Backlog does not need to contain detailed specs». La visión y el objetivo del producto ([T-N7.2.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-2), [T-N7.2.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-2-3)) y las épicas, que son historias grandes que después se parten en otras más chicas ([T-N7.3.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-1)), no los trata. Y agrega algo que la lectura no dice: las historias son una práctica opcional («User stories? Optional») |
| **Sprint.** Qué entra en el período se decide igual, con el objetivo y la lista del Sprint: los pasos 8 a 10 del mapa-simple | Coincide en que el Sprint sigue: «A Sprint can still be very useful as a focus mechanism». Precisa que planificar no es desarmar las specs en tareas |
| **Verificar** contra la spec equivale a la definición de terminado y a la revisión del compañero, no a la revisión del Sprint | No lo trata. En el artículo no aparece «Definition of Done». De la revisión del Sprint dice que mira metas y resultados, «not details of the work done» |
| **`tasks.md`** equivale a las tareas de la historia, no a la lista del Sprint | No lo trata: no nombra `tasks.md`. Lo más cercano es lo que dice del desglose en tareas. Al planificar es una práctica opcional («Detailed task breakdown in Sprint Planning? Optional»), y de un desglose largo que se revisa en el refinamiento dice que «Most of that detail can be figured out at code-writing time». Que eso vaya en la misma dirección que la lectura lo concluye esta guía (Inf.), no el autor |
| **La spec** no reemplaza a la historia: la vuelve verificable | No lo trata. Dice dónde va cada cosa (la intención, en el backlog; la spec, al hacer el trabajo), no qué relación hay entre la historia y la spec |



**Qué muestra la tabla.** En dos filas, el analista coincide en lo grueso. En las otras tres no trata la equivalencia: las citas que llevan son lo más cercano que dice, y acercarlas a la lectura es cosa de quien lee, no del autor. Y hay un punto en que la frase de la guía queda corta. Dice «Scrum decide qué», pero la spec también dice un «qué»: qué tiene que hacer el sistema, y por qué, sin decir cómo ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). Para el analista, ese «qué» detallado se escribe dentro del Sprint y lo escribe el equipo. Así que la frase vale, a lo sumo, con esta precisión: Scrum decide qué elemento se toma y cuándo; el detalle de lo que ese elemento tiene que hacer ya es trabajo de la spec.

**Qué falta para darla por cierta.**
- **Otra fuente independiente.** Sobre SDD dentro de Scrum se abrió una sola. Se buscó en la web con dos consultas, una en castellano (`spec-driven development equipo Scrum backlog quién escribe la spec product owner experiencia empresa`, 19 resultados) y otra en inglés, sobre el backlog y quién escribe la spec (14 resultados). De ahí se abrió este artículo y, de la segunda, una guía de un proveedor de gestores de trabajo, que es parte interesada. La búsqueda fue estrecha: alcanza para decir «en lo leído, lo trata un solo analista», y no para decir que no hay más.
- **Lo que dice otro analista, que no lo resuelve.** Un artículo de InfoQ del 19/2/2026 (analista; leído en parte) plantea la misma duda como pregunta sin respuesta: por dónde empieza un equipo: «A specific feature pulled from an existing backlog?». Avisa que las empresas ya tienen sus backlogs en herramientas de gestión y que «current SDD tools don't integrate with these systems», y concluye que «The lack of clear integration patterns is a hurdle for teams that want to adopt SDD». Para ese autor, el puente entre el backlog y las specs no está resuelto por las herramientas.
- **La herramienta no lo dice.** En los archivos `.md` de Spec Kit `v1.4.9`, «sprint», «scrum» y «product owner» no aparecen (EJ-N14.1, en [T-N14.1.1](#t-n14-1-1)). Spec Kit no dice cómo se combina con Scrum, ni que haya que combinarlo.
- **Un equipo.** Ni la lectura de la guía ni la opinión del analista se probaron con un equipo para estas guías. Qué estudios hay, y cuáles no aparecen, está en [T-N14.7.2](#t-n14-7-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E7 | El equipo que usa Scrum sabe que la relación con SDD no está prescrita, y decide a conciencia dónde escribe la spec: no en el backlog, según el analista leído | C1: ver el párrafo de abajo. Lo demás no cambia |
| E1 a E6 | No aplica: el tema trata cómo se combinan dos formas de trabajar, no una función del sistema | — |

En C1, la diferencia es el tema mismo. En la línea tradicional (B), del backlog se pasa a las tareas por capa y al código ([U-N7.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-4)). En la línea C, entre el elemento del backlog y el código aparecen la spec, el plan y las tareas. Dónde se escribe la spec, si antes del Sprint o adentro, es lo que la hipótesis deja abierto.

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio. Una hipótesis sobre cómo trabaja un equipo no se comprueba con una corrida, sino con un equipo, y eso no se hizo para estas guías. No se arma tampoco un mapa suelto de equivalencias: un dibujo le daría a la lectura el peso de algo establecido.

**EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1)).** De ese ejemplo, esta sección usa un solo dato: en los 235 archivos `.md` de Spec Kit `v1.4.9`, menos `tests/`, «sprint», «scrum» y «product owner» dan 0 archivos. Fuera de los `.md`, «sprint» y «scrum» aparecen en la descripción de dos extensiones comunitarias. Sirve para una sola cosa: mostrar que la relación con Scrum no viene escrita en la herramienta.

#### 5. Preguntas guía

- Alguien del equipo propone: «Antes de planificar el Sprint, que cada historia tenga su spec completa». ¿Qué diría el analista leído, y con qué frase? *Pista: los dos primeros puntos de la lista, en la parte 2.*
- De las cinco filas de la tabla, ¿cuáles tienen una cita que coincide y cuáles dicen «no lo trata»? ¿Qué podés afirmar de cada grupo? *Pista: «Qué muestra la tabla», en la parte 2.*
- La frase «Scrum decide qué; SDD, cómo» usa «qué» en un sentido. ¿En qué otro sentido lo usa la spec? *Pista: el mismo párrafo, y [T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2).*
- ¿Qué tendría que pasar para que esta hipótesis dejara de serlo? *Pista: «Qué falta para darla por cierta», en la parte 2.*
- ¿Cuándo no aplica? Cuando el equipo no usa Scrum: el resto de la guía no lo supone. Y cuando sólo querés saber cómo se reparte el trabajo con SDD: eso está en [U-N14.5](#u-n14-5), sin esta sección.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «SDD va debajo de Scrum» | «Una lectura de esta guía (Inf.) dice que Scrum decide qué elemento se toma y cuándo, y SDD cómo se construye. El único analista leído coincide en que el backlog no lleva la spec; las equivalencias no las trata» |
| «Según Scrum.org, verificar es la definición de terminado» | «El artículo leído no nombra la definición de terminado. Esa equivalencia es una inferencia de esta guía» |
| «No hay nada escrito sobre SDD y Scrum» | «Con dos consultas web se abrió una fuente que lo trata. La búsqueda fue estrecha» |

**Antipatrones.**
- **Hacerle decir al autor lo que uno concluyó.** La tabla existe para evitarlo: cada fila tiene su cita o su «no lo trata».
- **Tomar una opinión por una norma.** El artículo es de un analista y habla de lo que ve en equipos; no es la definición de Scrum ni una medición.
- **Meter la spec en el elemento del backlog.** Es justo lo que el analista desaconseja: «If every backlog item is turning into a giant spec, change that».
- **Dibujar las equivalencias como si fueran un mapa.** Mientras sea una hipótesis, va en una tabla con su rótulo.

**Puntos clave.**
- En lo leído, un solo analista trata SDD dentro de Scrum. Dice que el backlog lleva intención y contexto, y que la spec se escribe al tomar el trabajo, dentro del Sprint.
- «Scrum decide qué y cuándo; SDD, cómo» es una inferencia de esta guía. El analista coincide en parte y no trata las equivalencias.
- Spec Kit no nombra a Scrum en su documentación.
- Falta otra fuente independiente y falta un equipo que lo pruebe. Hasta entonces es una hipótesis, y así se la nombra.

#### 7. Anexo

**La ficha para contrastar una hipótesis.** No tiene archivo propio. Sirve cada vez que leés algo sobre cómo conviene trabajar y querés saber cuánto creerle; [U-N14.7](#u-n14-7) la usa con los datos y las ausencias de toda la guía.

| Campo | Pregunta que lo completa | En esta sección |
| --- | --- | --- |
| La afirmación | ¿Qué se dice, en una frase? | Scrum decide qué elemento se toma y cuándo; SDD, cómo se construye |
| De quién es | ¿La dice una fuente, o la concluyo yo (Inf.)? | Inf. de esta guía |
| Qué fuente se acerca | ¿Quién dice algo parecido, y con qué frase? | Un analista: «Scrum gives the container» |
| Cuánto pesa | ¿Es oficial, un estudio, un analista, un proveedor? | Analista; opinión, sin datos; autopublicado en origen |
| Cuánto se leyó | ¿Entera, o en parte? | Entera |
| Qué no dice | ¿Qué parte de la afirmación queda sin cita? | Las tres equivalencias |
| Qué la contradice o la matiza | ¿Hay algo en contra? | La spec también dice un «qué»; otro analista deja el puente con el backlog como pregunta abierta |
| Dónde se buscó | ¿Con qué consultas, y qué se abrió? | Dos consultas web; una fuente que lo trata |
| Qué haría falta | ¿Qué la volvería un hecho? | Otra fuente independiente y un equipo que lo pruebe |

**Lista de verificación.**
- [ ] La afirmación lleva su rótulo: fuente o «Inf.».
- [ ] Cada cita es literal y dice de quién es y cuánto pesa.
- [ ] Lo que la fuente no trata está dicho con «no lo trata», no completado de memoria.
- [ ] La búsqueda está descripta, y si fue estrecha, lo dice.
- [ ] El texto no usa la hipótesis como si fuera una regla.

**Fuentes.** Las de [T-N14.1.1](#t-n14-1-1), para EJ-N14.1. Además:
- Yuval Yeret, «Is Spec-Driven Development a Step Forward or Back for Product Development?», Scrum.org, 9/6/2026 (analista; autopublicado en origen, en el sitio del autor; leída entera): `https://www.scrum.org/resources/blog/spec-driven-development-step-forward-or-back-product-development`.
- Hari Krishnan, «Spec-Driven Development – Adoption at Enterprise Scale», InfoQ, 19/2/2026 (analista; leída en parte): `https://www.infoq.com/articles/enterprise-spec-driven-development`.

<a id="u-n14-2"></a>
## U-N14.2 Issues y Projects: con qué se gestiona

Marca PPS: complementario ([T-N14.2.1](#t-n14-2-1) y [T-N14.2.4](#t-n14-2-4)) · sin fuente en el Plan ([T-N14.2.2](#t-n14-2-2) y [T-N14.2.3](#t-n14-2-3))

**Qué es.** Spec Kit deja archivos que el equipo revisa, y no dice quién toma cada trabajo ni dónde se anota un pedido ([U-N14.1](#u-n14-1)). Esa parte la pone GitHub, con cuatro piezas: el issue, donde se anota el pedido; los sub-issues, las dependencias y la asignación, que dicen cómo se parte, qué espera a qué y quién lo tiene; los estados y el tablero de Projects, donde se ve el avance; y el recorrido de cada pedido desde que entra hasta que se cierra. Este capítulo presenta las piezas, una por una, antes de que los capítulos siguientes las usen. No enseña un método: GitHub da las piezas y no las ordena, y así lo dice la sección que busca uno ([T-N14.2.4](#t-n14-2-4)).

**Para quién.** El practicante que ya llevó una funcionalidad con la guía 5 y ahora comparte el repositorio con otros, y quien coordina a ese grupo. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Armás un issue con sus datos mínimos, lo partís, lo asignás y lo seguís en un tablero, y llevás la lista de issues desde la primera mirada hasta el cierre con su motivo. Se comprueba con la prueba de identificación: la pregunta de cada sección, con el término tapado. Lo que pide un repositorio en GitHub (EJ-N14.7) no se corrió para esta guía: se captura con la publicación del repositorio de guías, y hasta entonces ninguna sección muestra una pantalla ni una salida.

**Qué hay que saber antes.**
- [U-N14.1](#u-n14-1) (esta guía): qué pone Spec Kit, qué pone GitHub y qué decide el equipo.
- La guía 5, por dos archivos que acá aparecen como vecinos del issue: `spec.md` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) y `tasks.md` ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)).
- [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno): el repositorio, la rama corta y el PR (*pull request*, la solicitud de integración que otro revisa antes de fusionar), en [T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2).
- Tener una cuenta de GitHub y entrar al repositorio del equipo por el navegador: se da por sabido, porque ninguna unidad del temario lo enseña.

**Cómo se lee.**
- **Las palabras del Plan.** El Plan de Trabajo de la PPS no dice «issue»: dice «incidencia», y pide que la coordinación del equipo se haga «por el gestor de incidencias del repositorio». En GitHub, ese gestor son los issues de este capítulo. La guía usa «issue», que es la palabra que el lector va a ver en la pantalla.
- **La vista previa.** Tres piezas del capítulo están en vista previa pública (*public preview*): GitHub las ofrece, pero avisa que pueden cambiar. Son los formularios de issue, los estados del issue y la asignación de un issue a Copilot. Cada mención lleva su fecha: 9/12/2026.
- **Copilot.** «Agente» es el de toda la guía ([U-N14.1](#u-n14-1)). A Copilot, el agente en la nube de GitHub al que se le puede asignar un issue, se lo nombra entero.
- **Las fuentes.** Todo lo que el capítulo dice de GitHub sale de GitHub Docs (`https://docs.github.com/en`, versión para las cuentas Free, Pro y Team), consultada el 9/12/2026. Las citas van en inglés, como están en la página, con su traducción cuando hace falta.
- **Los rótulos, el peso de cada fuente y las marcas de los ejemplos.** Son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1). Acá, «convención de la guía», entre paréntesis, marca también una tabla, un recorrido o un par de malo y bueno que la guía propone por su cuenta.
- **Lo que depende de la cuenta.** Dónde se definen los tipos y los campos, y quién puede clasificar sin escribir código, cambia según el repositorio esté en una organización o en una cuenta personal. Cada sección lo dice en su lugar, con su página.

**Temas.** [T-N14.2.1 El issue: formulario, tipo y etiquetas](#t-n14-2-1) · [T-N14.2.2 Sub-issues, dependencias y asignación](#t-n14-2-2) · [T-N14.2.3 Estados y tablero](#t-n14-2-3) · [T-N14.2.4 Cómo se llevan: del *triage* al cierre](#t-n14-2-4)

```mermaid
flowchart LR
  P["Un pedido"] --> I["El issue<br/>formulario, tipo y etiquetas<br/>T-N14.2.1"]
  I --> S["Partir, ordenar y asignar<br/>sub-issues, dependencias, asignación<br/>T-N14.2.2"]
  S --> T["Ver el avance<br/>estados y tablero<br/>T-N14.2.3"]
  I -.-> L["Llevar la lista<br/>primera mirada, clasificación y cierre<br/>T-N14.2.4"]
  T -.-> L
```

<a id="t-n14-2-1"></a>
### T-N14.2.1 El issue: formulario, tipo y etiquetas

Marca PPS: complementario · Escenarios: E7 · Ejemplos: EJ-N14.2 (Ext), EJ-N14.7 (AC: se captura con la publicación)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es un issue y qué partes tiene; cómo un formulario hace que todos los pedidos lleguen con los mismos datos; y con qué se clasifica: el tipo, las etiquetas y, cerca de ellos, los campos y el hito.

**Qué se necesita.** Un repositorio en GitHub y haber leído qué deja Spec Kit y qué no ([U-N14.1](#u-n14-1)).

Cuando trabaja una sola persona, un pedido puede vivir en su cabeza o en una nota. Cuando son varias, tiene que estar en un lugar que todos vean, con un número para nombrarlo y con datos suficientes para decidir qué se hace con él. En GitHub ese lugar es el issue. Esta sección lo presenta como pieza: qué lleva, cómo se le dan campos fijos y cómo se lo clasifica. Qué tiene que decir un pedido para poder especificarse es el tema de [T-N14.3.2](#t-n14-3-2), que escribe el formulario de la guía; acá se aprende a leerlo.

#### 2. Definición

**¿Dónde se anota un pedido, y con qué datos mínimos?**

**Respuesta: en un issue, la unidad de trabajo de GitHub: una entrada del repositorio con un número, un título, una descripción y una conversación, a la que se le suman el tipo, las etiquetas y quién la tiene.**

Resuelve que el pedido tenga un lugar único y a la vista. GitHub Docs lo define por su uso: «You can create issues in your repository to plan, discuss, and track work» (se crean en el repositorio para planificar, discutir y seguir el trabajo), y sirven para «bug reports, new features and ideas, and anything else you need to write down or discuss with your team». Cada issue recibe un número dentro del repositorio, y con `#` y ese número se lo nombra desde otro issue, desde un PR o desde un mensaje: `#15`. Para esta guía, los datos mínimos son dos (convención de la guía): un título que diga el pedido y una descripción que diga el problema. Lo demás (tipo, etiquetas, hito, quién lo tiene) es lo que GitHub Docs llama *metadata*, datos sobre el issue que sirven para ordenar y filtrar.

El Plan de Trabajo de la PPS le da al issue dos usos. Es el canal de coordinación del equipo, y es el registro de avance: al cerrar cada sesión, el practicante «deja escrito en la incidencia correspondiente del repositorio qué hizo, qué quedó pendiente y qué necesita de otro». Ese registro va como comentario en el issue.

**Qué no es:**
- **La spec.** El issue dice qué se pide; `spec.md` dice qué tiene que hacer el sistema, con sus criterios, y vive en el repositorio, versionado con el código (guía 5, [T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). Un issue tampoco tiene que volverse una spec. Del proyecto Spec Kit, su propia guía dice que, para un cambio acotado, lo que el issue registra «may be enough; it does not have to become an SDD `spec.md`». Cuándo un pedido lleva spec se decide en [T-N14.4.1](#t-n14-4-1).
- **El PR.** El issue no trae código. El PR propone un cambio y puede cerrar el issue al fusionarse ([T-N14.6.2](#t-n14-6-2)).
- **Una discusión.** GitHub tiene otra pieza, Discussions, para la conversación abierta: «Some conversations are more suitable for GitHub Discussions». El issue es para algo sobre lo que se va a actuar.

**¿Cómo se consigue que todos los pedidos lleguen con los mismos datos, sin depender de quién los escribe?**

**Respuesta: con un formulario de issue: un archivo YAML en la carpeta `.github/ISSUE_TEMPLATE/` del repositorio, que le muestra a quien abre el issue campos fijos para completar y le pone al issue el título inicial, las etiquetas y el tipo.**

Resuelve el pedido que llega en una línea y obliga a preguntar todo de nuevo. YAML es un formato de texto para escribir datos con sangría, el mismo de los flujos de integración continua (CI), que corren las pruebas en cada PR ([T-N6.6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-2)). El formulario empieza con tres claves obligatorias: «All issue form configuration files must begin with `name`, `description`, and `body` key-value pairs». `name` y `description` son lo que se ve al elegir el formulario, y `body` es la lista de campos. Hay cinco claves opcionales: `title` (un título inicial), `labels`, `type`, `assignees` (a quién se asigna) y `projects` (a qué tablero se suma). Cuando alguien lo completa, GitHub arma el issue: «their responses for each input are converted to markdown and added to the body of an issue». El resultado es un issue común, que se puede editar y comentar.

Tres avisos que salen de la misma página y de las que enlaza:
- **Vista previa, al 9/12/2026.** «Issue forms are currently in public preview and subject to change.»
- **Vale desde la rama por defecto.** GitHub llama rama por defecto (*default branch*) a la que el complemento de Entorno llama rama principal: `main`, en el caso ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). «Issue templates are stored on the repository's default branch […]. If you create a template in another branch, it will not be available for collaborators to use.»
- **La etiqueta tiene que existir.** Si el formulario nombra una etiqueta que el repositorio no tiene, GitHub no la crea: «it will not be automatically added to the issue».

Si el repositorio tiene formularios, se puede sacar la opción de abrir un issue en blanco, con un archivo `config.yml` en la misma carpeta y la línea `blank_issues_enabled: false`. Quien tiene permiso de escritura la sigue viendo, rotulada «Maintainers only».

**Qué no es:**
- **La plantilla de issue en Markdown.** Markdown es el formato de texto de los README. La plantilla es un archivo `.md` en la misma carpeta, que deja un texto de guía en la descripción; quien escribe puede borrarlo entero. GitHub Docs separa los dos: las plantillas sirven para orientar «while allowing contributors to specify the content of their issues»; los formularios, cuando se quiere «specific, structured information».
- **Algo que valga para un PR.** «Issue forms are not supported for pull requests.» El PR tiene su plantilla, que es un archivo Markdown ([T-N14.6.2](#t-n14-6-2)).
- **La spec ni su plantilla.** El formulario ordena el pedido; `spec-template.md` ordena la spec (guía 5).

**¿Cómo se dice qué clase de trabajo es un pedido, igual en todos los repositorios de la cuenta?**

**Respuesta: con el tipo del issue (*issue type*), una clasificación que se define una vez para la organización o para la cuenta y que trae tres valores de fábrica: `task` (tarea), `bug` (defecto) y `feature` (funcionalidad).**

Resuelve que «defecto» quiera decir lo mismo en todos los repositorios del equipo, y que se pueda filtrar por esa palabra. GitHub Docs: «You can use issue types to classify and manage different types of issues across your organization and user-owned repositories»; se pueden crear hasta 25, y «The default types are task, bug, and feature». El tipo se ve en las listas de issues y sirve para filtrar y para armar vistas en un tablero. Los administra quien es dueño de la organización o de la cuenta: «Organization owners and user account owners can modify issue types».

Las dos páginas leídas no dicen lo mismo sobre las cuentas personales. La de los tipos nombra «every organization and user account»; la de los formularios todavía dice «Issue types are defined at the organization level». Si un formulario puede fijar el tipo en un repositorio de cuenta personal: SIN VERIFICAR; se comprueba al capturar EJ-N14.7.

**Qué no es:**
- **Una etiqueta.** La etiqueta `bug` y el tipo `bug` existen los dos de fábrica. El tipo es de la cuenta y la etiqueta es de cada repositorio (el bloque que sigue).
- **La clase del pedido que decide su camino.** Si un pedido es un defecto contra lo acordado, un cambio chico, una idea a evaluar o un cambio de intención es otra clasificación, que se enseña en [T-N14.4.1](#t-n14-4-1); ese tema dice también cómo se anota.

**¿Cómo se marca en un pedido lo que es propio de este repositorio: el área que toca, o que nadie lo miró todavía?**

**Respuesta: con etiquetas (*labels*): palabras con color que se crean en cada repositorio y se aplican a los issues, a los PR y a las discusiones, tantas como hagan falta.**

Resuelve el filtro fino: «todos los pedidos de bacheos que nadie miró». GitHub Docs: «You can manage your work on GitHub by creating labels to categorize issues, pull requests, and discussions», y la etiqueta vale sólo donde se creó: lo que se cambia en un repositorio «has no effect on labels belonging to other repositories». Todo repositorio nuevo trae diez: `accessibility`, `bug`, `documentation`, `duplicate`, `enhancement`, `good first issue`, `help wanted`, `invalid`, `question` y `wontfix`, que se pueden editar o borrar. Crear una etiqueta pide permiso de escritura: «Anyone with write access to a repository can create a label».

Dos páginas de GitHub Docs no dicen lo mismo sobre ese permiso. La de los roles de una organización da «Create and edit issue labels» desde el rol Moderate, que ella misma describe «without write access» ([T-N14.2.4](#t-n14-2-4)). Cuál de las dos vale en una organización: SIN VERIFICAR; se comprueba al capturar EJ-N14.7.

**Qué no es:**
- **Un tipo.** Arriba.
- **Un campo del issue (*issue field*).** Es un dato con forma: una opción de una lista, un texto, un número o una fecha. GitHub Docs lo propone en lugar de la etiqueta cuando el dato tiene valores fijos: «Instead of relying on labels or free-text workarounds, you can create fields like priority, effort, impact». Al habilitarlos se crean cuatro: Priority (Urgent, High, Medium, Low), Effort (High, Medium, Low), Start date y Target date. Se definen para la organización o la cuenta, como los tipos.
- **Un hito (*milestone*).** Agrupa issues y PR del repositorio hacia una fecha, y muestra cuánto falta: «The milestone's completion percentage». La etiqueta no tiene fecha ni avance.

El artefacto que deja esta sección es un issue con sus datos mínimos, su tipo y sus etiquetas. La pregunta siguiente lo usa: cuando hay varios, cómo se parte uno grande, qué espera a qué y quién tiene cada uno ([T-N14.2.2](#t-n14-2-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada pedido del caso, desde el problema del organismo hasta una tarea, tiene un lugar con número, datos mínimos y clasificación, que todo el equipo ve | C1: abajo |
| E1, E2 · No aplica como escenario propio | El alta del tramo y el alta del bacheo aparecen acá sólo como dato de los ejemplos; cómo se reparten es de [U-N14.5](#u-n14-5) | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.), no algo que digan las fuentes. En la línea tradicional (B), el issue puede ser la unidad de trabajo entera: la historia o la tarea de la guía 3, con sus criterios escritos en la descripción. En la línea C, el issue es la entrada y el lugar de la conversación, y lo que se va a construir queda en `spec.md`, en el repositorio. El formulario, el tipo y las etiquetas son los mismos en las dos.

#### 4. Ejemplos concretos

Ninguno de los ejemplos de esta sección se corrió para la guía: uno es un repositorio ajeno, que se lee, y el otro espera a la publicación.

**EJ-N14.2 (Ext).** Demuestra cómo un proyecto real usa formularios de issue con etiquetas fijadas de entrada. Precondiciones: ninguna; se lee en el navegador. Qué mirar: el encabezado de cada formulario y los campos que pide. Dónde: el repositorio de Spec Kit, etiqueta `v1.4.9`, carpeta `.github/ISSUE_TEMPLATE/` (https://github.com/github/spec-kit/tree/v1.4.9/.github/ISSUE_TEMPLATE). Tiene siete formularios y un `config.yml`.

El encabezado de `feature_request.yml`, literal:

```yaml
name: Feature Request
description: Suggest a new feature or enhancement for Specify CLI or Spec Kit
title: "[Feature]: "
labels: ["enhancement", "needs-triage"]
```

**Lo que se ve.**
- **Las tres claves obligatorias** (`name`, `description` y, más abajo, `body`) y dos opcionales: `title`, que deja escrito el comienzo del título, y `labels`.
- **Dos etiquetas de entrada.** `enhancement` es una de las diez de fábrica. `needs-triage` la creó el proyecto, y dice que nadie miró el pedido todavía ([T-N14.2.4](#t-n14-2-4)). El formulario de defectos, `bug_report.yml`, hace lo mismo con `["bug", "needs-triage"]`.
- **No usa la clave `type`.** Clasifica con etiquetas.
- **Los campos de `body`.** Entre otros: «Problem Statement» (obligatorio), «Proposed Solution» (obligatorio), «Use Cases» y «Acceptance Criteria». Son el problema, los casos de uso y los criterios de aceptación que retoma el formulario de esta guía ([T-N14.3.2](#t-n14-3-2)).
- **Sin issues en blanco.** Su `config.yml` empieza con `blank_issues_enabled: false`.

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** Demuestra el recorrido en un repositorio de GitHub; de esta sección, el issue hecho con el formulario, con su tipo y sus etiquetas. Precondiciones: un repositorio en GitHub con el formulario en la rama por defecto y las etiquetas creadas. Qué se va a capturar: la pantalla del issue recién abierto. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.7-Recorrido-En-GitHub/`, A CONSTRUIR. Esta guía no escribe cómo se ve hasta tener la captura.

**Las partes de un issue, sobre el caso (ILUSTRATIVO).** No sale de un repositorio: es un esquema para nombrar las partes, con los datos del caso de estudio. El número y las personas son inventados. El contenido, con sus tres apartados, es el del issue de entrada de [T-N14.3.2](#t-n14-3-2). El esquema lo muestra ya mirado y sin asignar: cuando entró tenía sólo la etiqueta `needs-triage`, y la primera mirada se la sacó y le puso el tipo y el área ([T-N14.2.4](#t-n14-2-4)).

```text
#15  Alta de un bacheo sobre un tramo que ya existe        ← número y título
Tipo: feature        Etiquetas: bacheos                     ← clasificación
Asignado a: nadie todavía                                   ← quién lo tiene (T-N14.2.2)

Problema                                                    ← descripción
La persona de carga no puede registrar un bacheo sobre un tramo que ya existe.

Casos de uso
Dar de alta un bacheo con su progresiva y su área.

Criterios de aceptación
- En el tramo RN99990020, un bacheo en el km 3,25 con 1,80 m² queda registrado como detectado.
- Una progresiva fuera del tramo se rechaza.

(debajo: los comentarios, entre ellos el avance de cada sesión de trabajo)
```

**Las etiquetas y los tipos del caso (convención de la guía).** No los fija GitHub ni Spec Kit: son una propuesta mínima para el repositorio del caso, que el equipo puede cambiar.

| Pieza | Valor | Qué dice | De dónde sale |
| --- | --- | --- | --- |
| Tipo | `feature`, `bug`, `task` | Funcionalidad, defecto o tarea | Los tres de fábrica de GitHub |
| Etiqueta | `needs-triage` | Nadie lo miró todavía; la pone el formulario | Se crea; el modelo es el de Spec Kit (EJ-N14.2) |
| Etiqueta | `tramos`, `bacheos` | La parte del caso que toca: E1 o E2 | Se crean |
| Etiqueta | `question` | Falta información para poder actuar | De fábrica: «needs more information» |
| Etiqueta | `duplicate` | Ya hay otro issue por lo mismo | De fábrica |

Si en la cuenta del equipo el formulario no puede fijar el tipo (arriba, SIN VERIFICAR), la clase de trabajo va como etiqueta, con las de fábrica `bug` y `enhancement`, como hace Spec Kit.

**Para crear una etiqueta,** GitHub Docs da los pasos por la pantalla: en la página del repositorio, entrar a «Issues» o a «Pull requests»; arriba de la lista, «Labels»; a la derecha del buscador, «New label»; escribir el nombre y una descripción que ayude a otros a usarla. Hay que crearla antes de nombrarla en el formulario.

#### 5. Preguntas guía

- Tu equipo recibe pedidos por mensajes sueltos. ¿Qué tres claves tiene que tener el archivo que los ordena, en qué carpeta va y desde qué rama empieza a valer?
  *Pista:* el segundo bloque de la parte 2 y sus tres avisos.
- Un compañero propone clasificar todo con etiquetas: `bug`, `prioridad-alta`, `sprint-3`. ¿Qué pieza de GitHub responde mejor a cada una de las tres, y por qué?
  *Pista:* los «qué no es» del cuarto bloque de la parte 2: el tipo, el campo y el hito.
- Mirá el encabezado de `feature_request.yml` de Spec Kit. ¿Qué le pasa al issue si en el repositorio alguien borró la etiqueta `needs-triage`?
  *Pista:* el tercer aviso del segundo bloque de la parte 2.
- Te muestran un issue cuya descripción ocupa cuatro pantallas, con el diseño de las tablas y el contrato de la API. ¿Qué pieza está haciendo el trabajo de otra?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el pedido es una conversación abierta, sin nada todavía sobre lo que actuar; y cuando trabaja una sola persona en un repositorio propio, donde el formulario y la clasificación ordenan poco.
  *Pista:* el tercer «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía), salvo el segundo, que sale de EJ-N14.2.

| Malo | Bueno |
| --- | --- |
| Un issue titulado «Bacheos», con la descripción vacía | «Alta de un bacheo sobre un tramo que ya existe», con el problema, los casos de uso y los criterios |
| Issues en blanco, cada uno con su forma | Un formulario con campos fijos y `blank_issues_enabled: false` |
| La etiqueta `needs-triage` nombrada en el formulario y sin crear en el repositorio | La etiqueta creada antes de subir el formulario a la rama por defecto |
| La etiqueta `bug` y el tipo `bug` usados a la vez, sin regla | Una sola forma de decir la clase de trabajo, escrita en el README |
| Treinta etiquetas que nadie recuerda | Las pocas que alguien usa para filtrar |
| El diseño de la solución en la descripción del issue | El pedido en el issue; la solución, en `spec.md` y `plan.md` |

**Antipatrones.** Usar el issue como spec; pegar en el issue datos reales del organismo o un secreto; un formulario con veinte campos obligatorios, que nadie completa; etiquetas para lo que tiene fecha o valores fijos; cambiar el formulario en una rama y esperar que valga antes de fusionarla.

**Puntos clave.**
- El issue es el lugar del pedido: número, título, descripción y conversación.
- El formulario le da campos fijos y le pone las etiquetas de entrada; está en vista previa al 9/12/2026 y vale desde la rama por defecto.
- El tipo es de la cuenta; la etiqueta, del repositorio.
- El issue no es la spec ni tiene que volverse una.

#### 7. Anexo

El issue no tiene un archivo propio en esta guía: el formulario, `requerimiento.yml`, se presenta y se comenta en [T-N14.3.2](#t-n14-3-2). Acá va la tabla de sus partes, con la pregunta que completa cada una, y la tabla de etiquetas y tipos de la parte 4.

| Parte del issue | Pregunta que la completa |
| --- | --- |
| Título | ¿Qué se pide, en una línea que se entienda sin abrir el issue? |
| Descripción | ¿Qué problema hay, para quién, y cómo se sabrá que está resuelto? ([T-N14.3.2](#t-n14-3-2)) |
| Tipo | ¿Es una funcionalidad, un defecto o una tarea? |
| Etiquetas | ¿Qué parte del sistema toca? ¿Alguien lo miró? |
| Hito (opcional) | ¿Hacia qué fecha o entrega va? |
| Asignado a | ¿Quién lo tiene? ([T-N14.2.2](#t-n14-2-2)) |
| Comentarios | ¿Qué se hizo, qué quedó pendiente y qué se necesita de otro? |

**Lista de verificación.**
- [ ] El título dice el pedido, no el área.
- [ ] La descripción tiene el problema y cómo se sabrá que está resuelto.
- [ ] Tiene un tipo, o la etiqueta que hace sus veces.
- [ ] Las etiquetas que nombra el formulario existen en el repositorio.
- [ ] El formulario está en `.github/ISSUE_TEMPLATE/`, en la rama por defecto.
- [ ] No hay datos reales ni secretos en el título, la descripción ni los comentarios.
- [ ] La solución no está en el issue: está en la spec.

**Fuentes.** Consultadas el 9/12/2026; la fecha vale para todo el capítulo. De GitHub Docs (`D` = `https://docs.github.com/en`):
- «About issues»: `D`/issues/tracking-your-work-with-issues/learning-about-issues/about-issues
- «About issue and pull request templates»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/about-issue-and-pull-request-templates
- «Syntax for issue forms»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/syntax-for-issue-forms
- «Configuring issue templates for your repository», sección «Configuring the template chooser»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/configuring-issue-templates-for-your-repository
- «Managing issue types»: `D`/issues/tracking-your-work-with-issues/using-issues/managing-issue-types
- «Managing labels»: `D`/issues/using-labels-and-milestones-to-track-work/managing-labels
- «Managing issue fields»: `D`/issues/tracking-your-work-with-issues/using-issues/managing-issue-fields
- «About milestones»: `D`/issues/using-labels-and-milestones-to-track-work/about-milestones

De Spec Kit, etiqueta `v1.4.9` (https://github.com/github/spec-kit/tree/v1.4.9): `.github/ISSUE_TEMPLATE/feature_request.yml`, `bug_report.yml` (líneas 1 a 40) y `config.yml` (EJ-N14.2); `docs/guides/agentic-sdlc.md`, líneas 80 a 83. El Plan de Trabajo de la PPS, por lo que pide del gestor de incidencias.

<a id="t-n14-2-2"></a>
### T-N14.2.2 Sub-issues, dependencias y asignación

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Tres relaciones que se le agregan a un issue: de qué issue más grande es parte, a qué otro espera y quién lo tiene. Y qué cambia cuando el issue se le asigna a Copilot, el agente en la nube de GitHub, en vez de a una persona.

**Qué se necesita.** El issue con su tipo y sus etiquetas ([T-N14.2.1](#t-n14-2-1)).

Un issue suelto dice qué se pide. En un equipo hace falta saber, además, cómo se relaciona con los demás: si es un pedazo de algo más grande, si puede empezar ya o espera a otro, y quién responde por él. GitHub tiene una pieza para cada cosa, y las tres se ven en la lista de issues y en el tablero, sin abrir cada uno. Esta sección las presenta; cómo las usa la convención de reparto para repartir dos specs se enseña en [T-N14.5.1](#t-n14-5-1).

#### 2. Definición

**¿Cómo se ve quién tiene qué, y qué espera a qué?**

**Respuesta: con tres piezas de GitHub, cada una con su pregunta abajo: los sub-issues, que parten un pedido grande; las dependencias, que dicen qué espera a qué; y la asignación, que dice quién tiene cada pedido.**

**¿Cómo se parte un pedido grande en pedazos que se siguen por separado, sin perder de vista el todo?**

**Respuesta: con sub-issues: issues que cuelgan de otro, el issue padre, que muestra el avance de sus hijos.**

Resuelve el pedido que es demasiado grande para que lo tome una sola persona de una vez. GitHub Docs: «You can add sub-issues to an issue to break down larger pieces of work into tasks», y el sub-issue muestra su relación con el issue padre (*parent issue*). Un sub-issue es un issue completo, con su número, su tipo y su asignado, y puede tener sus propios hijos: «up to 100 sub-issues per parent issue and […] up to eight levels of nested sub-issues». El avance del padre se ve también en el tablero, donde se puede agrupar y filtrar por issue padre. Los agrega quien tiene, por lo menos, el permiso de *triage* sobre el repositorio: el que deja clasificar issues sin escribir código ([T-N14.2.4](#t-n14-2-4)).

Partir sirve también a lo que viene después. De las buenas prácticas de Projects: «Breaking a large issue into smaller issues makes the work more manageable and enables team members to work in parallel. It also leads to smaller pull requests, which are easier to review» (el trabajo se maneja mejor, varios pueden avanzar a la vez y los PR salen más chicos y más fáciles de revisar).

**Qué no es:**
- **La lista de tareas de la spec.** `tasks.md` es un archivo del repositorio, que deriva el agente y ejecuta `/speckit.implement` (guía 5, [T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)). Los sub-issues viven en GitHub. Pasar unas a otros es opcional, y se enseña en [T-N14.5.3](#t-n14-5-3).
- **Una lista de casillas en la descripción.** Una lista de tareas (*tasklist*) es texto con casillas para tildar. De los bloques de lista de tareas, GitHub Docs dice que se retiraron y que los sub-issues los reemplazan: «You can use sub-issues as the replacement for tasklist blocks».
- **Una dependencia.** El hijo es parte del padre; no dice que tenga que esperar a nadie (el bloque que sigue).

**¿Cómo queda dicho que un trabajo no puede terminar hasta que termine otro?**

**Respuesta: con una dependencia entre issues: uno se marca «bloqueado por» otro (*blocked by*), o «bloqueando» a otro (*blocking*).**

Resuelve el cuello de botella que nadie ve hasta que alguien se queda esperando. GitHub Docs: «Issue dependencies let you define issues that are blocked by, or blocking, other work». El issue bloqueado lleva un ícono en la lista de issues y en el tablero, «so you can easily identify bottlenecks» (para ver los cuellos de botella). Se marca desde el issue, en la barra de la derecha, en «Relationships». La crea quien tiene, por lo menos, el permiso de *triage*. El recuadro de la página dice además en qué planes está, y el gratuito figura: «Issue dependencies are available for users on GitHub Free, GitHub Pro, GitHub Team, and GitHub Enterprise Cloud plans».

**Qué no es:**
- **La relación de padre e hijo.** Un sub-issue puede no bloquear a nadie, y dos issues sin padre común pueden bloquearse.
- **Una regla que GitHub haga cumplir.** En la página leída, la dependencia se muestra; no aparece que impida cerrar el issue bloqueado ni fusionar su PR. Lo que sí impide fusionar son las reglas de la rama ([T-N14.6.4](#t-n14-6-4)).

**¿Cómo se ve quién tiene cada pedido?**

**Respuesta: con la asignación: la persona, o las personas, que figuran en el issue como responsables (*assignees*).**

Resuelve la pregunta que más se repite en un equipo: «¿esto quién lo está haciendo?». GitHub Docs: «Assignees clarify who is working on specific issues and pull requests». Se puede asignar a uno mismo, a quien comentó en el issue, a quien tiene permiso de escritura y, en una organización, a los miembros con permiso de lectura. El máximo es diez: «Both issues and pull requests support up to 10 assignees». Asignar también mueve el estado del issue, por ejemplo de Backlog a Todo ([T-N14.2.3](#t-n14-2-3)). Se hace desde el issue, en la barra de la derecha, en «Assignees».

**Qué no es:**
- **Un límite de uno por issue.** GitHub admite hasta diez. Que cada spec tenga un solo dueño es la convención de esta guía, no una regla de la herramienta ([T-N14.5.1](#t-n14-5-1)).
- **Un permiso.** Que alguien figure en un issue no le da acceso de escritura al repositorio: la misma página deja asignar a quien sólo comentó. Es una inferencia de esta guía (Inf.).
- **El pedido de revisión de un PR.** Quien revisa un PR no es su asignado; la revisión se pide aparte ([T-N14.6.3](#t-n14-6-3)).

**¿Qué cambia si el pedido se le da a un programa de GitHub en vez de a una persona?**

**Respuesta: que lo toma Copilot, el agente en la nube de GitHub: trabaja solo sobre el issue, en los servidores de GitHub, abre un PR y pide que se lo revisen. Vista previa, al 9/12/2026.**

Resuelve, para quien lo tiene contratado, delegar un issue bien descripto sin abrir el editor. GitHub Docs: «If you assign an issue to Copilot, Copilot will work autonomously on the issue, creating a pull request and, when it has finished, requesting that you review the pull request». La página lo rotula: «This feature is in public preview and subject to change». Y pide un plan pago de Copilot: «Copilot in the cloud is enabled by default for all paid Copilot plans».

Cuatro límites, de las mismas páginas:
- **Lee el issue una sola vez.** Recibe «the issue title, description, any comments that currently exist, and any additional instructions you provide»; después, «Copilot will not be aware of, and therefore won't react to, any further comments that are added to the issue». Lo que cambie se le dice en el PR.
- **Un PR por tarea.** «In GitHub Actions-based sessions and cloud sandbox sessions, Copilot can only work on one branch at a time and can open one pull request per task.»
- **Las reglas de la rama lo pueden frenar.** «A ruleset or branch protection rule can prevent Copilot from creating or updating pull requests.»
- **Quien lo asigna no aprueba.** «You will also not be able to approve a pull request that was raised by GitHub Copilot if it was you who assigned Copilot to the issue»: hace falta otra persona ([T-N14.6.3](#t-n14-6-3)).

Las páginas leídas lo llaman «Copilot in the cloud» y, en la experiencia anterior, «Copilot cloud agent».

**Qué no es:**
- **El agente de esta guía.** «Agente», acá, es el agente de código local de cada persona, el que corre Spec Kit en su máquina ([T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1)). Copilot corre en la nube de GitHub: edita y prueba «in a cloud development environment, rather than your local IDE». La convención de reparto, «un dueño con su agente», habla del agente local.
- **Un dueño.** Copilot no responde por el resultado: alguien tiene que revisar su PR, y no puede ser quien se lo asignó.
- **Parte de Spec Kit.** Asignar un issue a Copilot no corre el ciclo de la guía 5.

El artefacto que deja esta sección es un conjunto de issues con sus relaciones: padre e hijos, quién espera a quién y quién tiene cada uno. La pregunta siguiente lo usa: dónde se ve todo eso junto, y en qué punto está cada issue ([T-N14.2.3](#t-n14-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Las tareas del equipo quedan a la vista con su estructura: qué es parte de qué, qué espera a qué y quién lo tiene | C1: abajo |
| E1, E2 · No aplica como escenario propio | Aparecen como dato del ejemplo: el issue de E2 espera al de E1. Su reparto es de [U-N14.5](#u-n14-5) | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), los sub-issues son el lugar natural de las tareas por capa en que la persona parte una historia (guía 3). En la línea C, las tareas ya están en `tasks.md`: un sub-issue por tarea las duplica, y por eso la convención de reparto los crea sólo para las tareas que se le dan a otra persona ([T-N14.5.1](#t-n14-5-1)). Las dependencias y la asignación sirven igual en las dos.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido: lo que pide un repositorio en GitHub es EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1)), que se captura con la publicación. De él, esta sección usa el issue padre con sus sub-issues, la dependencia y la asignación. EJ-N14.2 no sirve acá: en lo leído del repositorio de Spec Kit no aparecen sub-issues.

**Las relaciones, sobre el caso (ILUSTRATIVO).** No sale de un repositorio: es un esquema, con personas y números inventados. Ana lleva la spec del alta de tramo (E1) y Bruno la del alta de bacheo (E2), como en la tabla de reparto de [U-N14.5](#u-n14-5).

```text
#12  Alta y consulta de un tramo con su superficie        asignado: Ana
  ├─ #18  Pantalla de consulta de tramos                  asignado: Carla
  └─ #19  Datos de ejemplo de rutas y tramos              sin asignar
#15  Alta de un bacheo sobre un tramo que ya existe       asignado: Bruno     bloqueado por #12
```

**Lo que se ve.**
- **Ana partió sólo lo que reparte.** `#18` y `#19` son tareas que le da a otra persona; las demás siguen en su `tasks.md`. Bruno no partió `#15`: lleva todas sus tareas con su agente.
- **`#19` no tiene quién.** Es un issue que quien coordina tiene que encontrar. Cómo se ve en la lista de issues se captura con EJ-N14.7.
- **`#15` espera a `#12`.** El alta del bacheo usa el tramo que deja el alta del tramo: es el hilo E1 → E2 del caso. Marcado, el ícono de bloqueado avisa antes de que Bruno se quede esperando. Cómo se reparten E1 y E2 con esa espera a la vista es de [U-N14.5](#u-n14-5).

**Cómo se hace, por la pantalla** (pasos de GitHub Docs; no se corrieron para esta guía):
1. **Un sub-issue nuevo.** En el issue padre, al pie de la descripción, «Create sub-issue»; escribir el título y, si se quiere, la descripción, el tipo, el asignado y las etiquetas; «Create».
2. **Un issue que ya existe, como sub-issue.** En el mismo lugar, el menú que está junto a «Create sub-issue» y «Add existing issue».
3. **Una dependencia.** En el issue, barra de la derecha, «Relationships»; elegir «Mark as blocked by» o «Mark as blocking», y buscar el otro issue.
4. **Una asignación.** En el issue, barra de la derecha, «Assignees»; escribir el nombre de usuario y elegirlo.

**Cómo se hace, por la terminal.** Las mismas páginas dan las órdenes de `gh`, el cliente de línea de órdenes de GitHub. Van con los números del esquema; no se corrieron para esta guía, y qué versión de `gh` trae estas opciones no lo dicen las páginas: SIN VERIFICAR. Piden tener `gh` instalado y con la sesión iniciada, que esta guía no enseña.

```shell
gh issue create --title "Pantalla de consulta de tramos" --body "Tarea de la spec del alta de tramo." --parent 12
gh issue edit 12 --add-sub-issue 19
gh issue edit 15 --add-blocked-by 12
gh issue view 15 --json blockedBy,blocking
```


#### 5. Preguntas guía

- Tenés un issue con ocho tareas en `tasks.md` y vas a darle dos a una compañera. ¿Cuántos sub-issues creás, y por qué no ocho?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2, y el párrafo de C1 en la parte 3.
- En el esquema de la parte 4, ¿qué relación une a `#18` con `#12`, y cuál a `#15` con `#12`? ¿Qué pasaría en la pantalla si las confundieras?
  *Pista:* los «qué no es» del primer y del segundo bloque de la parte 2.
- Un issue tiene cuatro asignados y nadie lo mueve. ¿Lo permite GitHub? ¿Qué pieza de la convención de reparto lo evita?
  *Pista:* el primer «qué no es» del tercer bloque de la parte 2.
- Asignaste un issue a Copilot y, al día siguiente, alguien corrigió un criterio en un comentario del issue. ¿Copilot lo va a tener en cuenta? ¿Dónde hay que decírselo, y quién puede aprobar su PR?
  *Pista:* los cuatro límites del cuarto bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el pedido cabe en un issue que una persona termina en un PR: partirlo en sub-issues suma issues para mover y no ordena nada. Y cuando el equipo no tiene Copilot contratado, el cuarto bloque no aplica.
  *Pista:* el segundo párrafo del primer bloque de la parte 2, leído al revés: qué se gana al partir, y cuándo no hay nada que ganar.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| Un sub-issue por cada línea de `tasks.md` | Sub-issues sólo para las tareas que toma otra persona |
| «Esto depende de lo de Ana», dicho en un comentario | `#15` marcado «blocked by» `#12` |
| Un issue en curso sin asignado | Cada issue en curso con una persona que responde |
| Cuatro asignados «para que todos estén al tanto» | Un asignado; los demás, mencionados con `@` o suscriptos |
| Asignar a Copilot y seguir aclarando en el issue | Las aclaraciones posteriores, como comentario en el PR de Copilot |
| Un issue padre que se cierra con hijos abiertos, sin mirar | El padre se cierra cuando sus hijos están cerrados o descartados con su motivo |

**Antipatrones.** Usar sub-issues y dependencias como si fueran lo mismo; árboles de cinco niveles para un trabajo de una semana; asignar para avisar; dejar bloqueos marcados que ya no existen; darle a Copilot un issue de una línea; llamar «el agente» a Copilot en una conversación sobre Spec Kit.

**Puntos clave.**
- Sub-issue: es parte de. Dependencia: espera a. Asignación: quién lo tiene.
- GitHub admite hasta diez asignados; un dueño por spec es convención de la guía.
- Partir deja PR más chicos, según GitHub Docs, pero duplica lo que ya está en `tasks.md`: se parte lo que se reparte.
- Copilot, asignado a un issue, no es el agente local: lee el issue una vez, abre un PR por tarea y está en vista previa al 9/12/2026.

#### 7. Anexo

Las relaciones no tienen un archivo propio: se cargan en la pantalla del issue. Va la tabla, con la pregunta que completa cada una.

| Relación | Dónde se carga | Pregunta que la completa |
| --- | --- | --- |
| Issue padre | «Create sub-issue», al pie de la descripción del padre | ¿De qué trabajo más grande es parte? |
| Sub-issues | Ídem | ¿Qué pedazos toma otra persona? |
| Bloqueado por | «Relationships», en la barra de la derecha | ¿Qué tiene que estar terminado antes? |
| Bloqueando a | Ídem | ¿Quién espera a que esto termine? |
| Asignado a | «Assignees», en la barra de la derecha | ¿Quién responde por esto? |

**Lista de verificación.**
- [ ] Cada sub-issue es una tarea que tomó, o va a tomar, otra persona.
- [ ] Ningún issue en curso está sin asignado.
- [ ] Cada espera real está marcada como dependencia, y ninguna dependencia marcada está vencida.
- [ ] El issue padre no se cierra con hijos abiertos.
- [ ] Si un issue se asignó a Copilot: la descripción alcanza para trabajar sin preguntar, y hay otra persona para aprobar el PR.

**Fuentes.** De GitHub Docs (`D`, como en [T-N14.2.1](#t-n14-2-1), con la misma fecha):
- «Adding sub-issues»: `D`/issues/tracking-your-work-with-issues/using-issues/adding-sub-issues
- «Creating issue dependencies»: `D`/issues/tracking-your-work-with-issues/using-issues/creating-issue-dependencies
- «Assigning issues and pull requests to other GitHub users»: `D`/issues/tracking-your-work-with-issues/using-issues/assigning-issues-and-pull-requests-to-other-github-users
- «Best practices for Projects»: `D`/issues/planning-and-tracking-with-projects/learning-about-projects/best-practices-for-projects
- «About tasklists»: `D`/get-started/writing-on-github/working-with-advanced-formatting/about-tasklists
- «Using Copilot in the cloud on GitHub», sección «Assigning an issue to Copilot»: `D`/copilot/how-tos/use-copilot-agents/cloud-agent/use-cloud-agent-on-github
- «GitHub Copilot on GitHub.com and GitHub Mobile»: `D`/copilot/concepts/copilot-surfaces/copilot-on-github
- «Approving a pull request with required reviews»: `D`/pull-requests/how-tos/review-pull-requests/approving-a-pull-request-with-required-reviews

<a id="t-n14-2-3"></a>
### T-N14.2.3 Estados y tablero

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Cómo dice GitHub en qué punto está un issue, y dónde se ven todos juntos: el estado del issue, el tablero de Projects con sus vistas y sus campos, el campo de iteración y las automatizaciones que mueven las tarjetas solas.

**Qué se necesita.** Issues con asignado y con sus relaciones ([T-N14.2.2](#t-n14-2-2)).

Con diez issues abiertos, saber cómo va el trabajo obliga a abrir cada uno o a preguntarle a cada persona. Las dos cosas se evitan con dos piezas. El estado le pone a cada issue una palabra (pendiente, en curso, en revisión, terminado) que GitHub actualiza en parte solo. El tablero junta los issues y los PR en una tabla que se filtra y se agrupa. Ninguna de las dos impone una forma de trabajar: muestran lo que el equipo ya hace.

#### 2. Definición

**¿Qué dato del propio issue dice en qué punto está, sin abrirlo ni preguntar?**

**Respuesta: por el estado del issue (*issue status*), un valor de una lista fija que va de Backlog a Done y que GitHub cambia solo cuando alguien asigna el issue o le vincula un PR. Vista previa, al 9/12/2026.**

Resuelve que «abierto» diga demasiado poco: un issue abierto puede estar sin mirar o a un paso de terminarse. GitHub Docs: «Issue statuses show where each issue is in your work, from Backlog to Done, and GitHub updates them as people assign issues and link pull requests». Y avisa: «Issue statuses are in public preview and subject to change». Los estados son siete:

| Estado | El issue está | Qué quiere decir |
| --- | --- | --- |
| Backlog | Abierto | Entró y todavía no se planificó. Es el estado de un issue nuevo |
| Todo | Abierto | Planificado, sin empezar |
| In progress | Abierto | En curso |
| In review | Abierto | Tiene un PR listo para revisar |
| Done | Cerrado, completado | Terminado |
| Not planned | Cerrado, no planificado | No se va a hacer |
| Duplicate | Cerrado, duplicado | Ya había otro issue por lo mismo |

La segunda columna es de la página; la tercera es la lectura de esta guía, por el nombre de cada estado y su categoría (`backlog`, `planned`, `started`, `completed`, `not_planned`, `duplicate`). «Backlog» es acá el nombre de un estado de GitHub. No es el Product Backlog de Scrum, la lista ordenada del producto, que enseña la guía 3 ([T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1)).

Los cambios automáticos, de la misma página:

| Qué pasa | Desde | Pasa a |
| --- | --- | --- |
| Se asigna a una persona | Sin estado o Backlog | Todo |
| Se le vincula un PR en borrador, o se reabre uno ya vinculado | Sin estado, Backlog o Todo | In progress |
| Se le vincula un PR listo para revisar, se reabre uno ya vinculado, o un PR en borrador vinculado se marca listo para revisar | Sin estado, Backlog, Todo o In progress | In review |
| El último PR listo para revisar vuelve a borrador, se cierra sin fusionar o se desvincula | In review | In progress |
| Se asigna a un agente, «such as Copilot» | Sin estado, Backlog o Todo | In progress |
| Se asigna a una persona o a un agente cuando ya hay un PR vinculado y listo para revisar | Sin estado, Backlog, Todo o In progress | In review |

Estos cambios sólo llevan el issue hacia adelante, con esa única vuelta atrás, y nunca lo cierran ni lo reabren. Un PR queda vinculado cuando nombra al issue con una palabra clave de cierre o cuando se lo enlaza desde la sección «Development» del issue ([T-N14.6.2](#t-n14-6-2)). Elegir el estado a mano pide, por lo menos, el permiso de *triage* ([T-N14.2.4](#t-n14-2-4)).

«Sin estado» es el caso de los issues que ya estaban cuando el repositorio empezó a usar los estados: «Issues created before their repository used issue statuses don't have a status until someone or GitHub sets one». Un issue nuevo nace en Backlog. Desde que un issue tiene estado, se lo puede cambiar, pero no quitar.

**Qué no es:**
- **Abierto o cerrado.** Eso es lo que la página llama *issue state*: abierto, o cerrado con su motivo («Open», «Closed as completed», «Closed as not planned» y «Closed as a duplicate»). El estado de esta sección lo detalla: tres de los siete estados son formas de estar cerrado, y cerrar un issue le pone el que corresponde a su motivo ([T-N14.2.4](#t-n14-2-4)).
- **Una etiqueta de estado.** Una etiqueta `en-curso` hay que ponerla y sacarla a mano. El estado es uno solo por issue y cambia con la asignación y con el PR.
- **El avance de las tareas.** Que un issue esté «In progress» no dice cuántas tareas de `tasks.md` están hechas ([T-N14.5.3](#t-n14-5-3)).

**¿Dónde se ve el avance de todos los pedidos a la vez, sin preguntarle a cada uno?**

**Respuesta: en un proyecto de Projects, la herramienta de GitHub que junta issues y PR en una tabla, un tablero o una hoja de ruta, y que se mantiene al día con ellos.**

Resuelve la reunión que sólo sirve para preguntar «¿cómo vas?». GitHub Docs: «A project is an adaptable table, board, and roadmap that integrates with your issues and pull requests on GitHub to help you plan and track your work effectively at the user or organization level». Tres datos de esa definición importan:
- **Tres formas de ver lo mismo.** La tabla, con una fila por issue; el tablero, con una columna por estado y una tarjeta por issue («a kanban board»); y la hoja de ruta, sobre una línea de tiempo. Cada forma guardada es una vista, y un proyecto puede tener varias, con sus filtros y sus grupos.
- **Va y viene.** Lo que cambia en el issue se ve en el proyecto, y al revés: «when you change information about a pull request or issue in your project, the pull request or issue reflects that information».
- **Es de la cuenta, no del repositorio.** Se crea en una organización o en un usuario. El de una organización sigue los issues y los PR de sus repositorios; el de un usuario, los de los repositorios de su cuenta personal.

Al proyecto se le agregan campos propios, además de los que ya traen los issues: una fecha, un número, una opción de una lista, un texto o una iteración. El tope es «up to 50 fields in a project». Las buenas prácticas de Projects dan ejemplos de vistas: filtrar por estado para ver lo que no empezó, y cortar por asignado «to view team capacity» (para ver la carga de cada uno).

**Qué no es:**
- **Un método.** La página lo dice de sí misma: «Rather than enforcing a specific methodology, a project provides flexible features you can customize to your team's needs and processes». Llama «a kanban board» a la vista en columnas, y no dice qué método seguir: las columnas las nombra el equipo.
- **Otro lugar donde cargar lo mismo.** El proyecto lee los issues. Las buenas prácticas piden «a single source of truth»: cada dato, en un solo lugar.
- **`tasks.md`.** La lista de tareas de una spec está en el repositorio y la sigue su dueño; el tablero muestra los issues del equipo ([T-N14.5.3](#t-n14-5-3)).

Del plan de la cuenta: de las piezas de este capítulo, la página de las dependencias es la que nombra sus planes, y el gratuito está entre ellos ([T-N14.2.2](#t-n14-2-2)). En las páginas leídas de Projects, de los estados y de los sub-issues no aparece un recuadro que pida un plan pago. Es una ausencia acotada a esas páginas, no una afirmación sobre los precios de GitHub.

**¿Cómo se agrupan los pedidos por períodos de trabajo?**

**Respuesta: con un campo de iteración (*iteration field*) del proyecto: bloques de tiempo que se repiten, a los que se asigna cada issue.**

Resuelve planificar por semanas o por quincenas sin anotar fechas a mano en cada issue. GitHub Docs: «You can create an iteration field to associate items with specific repeating blocks of time. Iterations can be set to any length of time, can include breaks». Al crearlo aparecen tres iteraciones, y después se suman más. En el proyecto se agrupa por iteración, para ver si el trabajo quedó parejo, o se filtra con `@current`, la iteración en curso.

**Qué no es:**
- **Un hito.** El hito es del repositorio y junta issues hacia una entrega ([T-N14.2.1](#t-n14-2-1)); la iteración es un campo del proyecto y junta lo que se hace en un período.
- **Un Sprint.** El campo da el bloque de tiempo y nada más. El Sprint de Scrum es otra cosa, con su objetivo y sus eventos, y se enseña en la guía 3 ([U-N7.6](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6)). Qué relación tiene SDD con Scrum es, en esta guía, una hipótesis ([T-N14.1.3](#t-n14-1-3)).

**¿Quién actualiza esa vista cuando un pedido se cierra o un PR se fusiona?**

**Respuesta: las automatizaciones de fábrica del proyecto (*built-in workflows*): reglas que cambian el campo Status de una tarjeta cuando pasa algo con su issue o su PR.**

Resuelve el tablero que miente porque nadie movió la tarjeta. GitHub Docs: «Projects includes built-in workflows that you can use to update the **Status** of items based on certain events». Dos vienen prendidas: «When issues or pull requests in your project are closed, their status is set to **Done**, and when pull requests in your project are merged, their status is set to **Done**». Otras se pueden prender, como la que suma sola al proyecto los issues de un repositorio que cumplen un filtro.

El proyecto tiene su propio campo Status, que no es el estado del issue. Para que digan lo mismo hay que prender la sincronización: «Issue status sync is off by default for existing and new projects that don't have a saved setting». Prendida, mover una tarjeta a una columna que se llama igual que un estado cambia el estado del issue, y puede cerrarlo o reabrirlo. Apagada, la columna del tablero y el estado del issue pueden decir cosas distintas.

**Qué no es:**
- **GitHub Actions.** Los flujos de CI corren pruebas en cada PR y son del complemento de Entorno ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)). Las automatizaciones de fábrica sólo mueven tarjetas.
- **Una regla de fusión.** Que una tarjeta esté en «In review» no impide fusionar. Eso lo hacen las reglas de la rama ([T-N14.6.4](#t-n14-6-4)).

El artefacto que deja esta sección es un tablero donde cada issue tiene su estado. La pregunta siguiente lo usa: quién mira lo que entra a la columna Backlog, y cómo llega cada issue a un cierre con su motivo ([T-N14.2.4](#t-n14-2-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | El avance de las tareas del equipo se ve en un solo lugar, sin reunión: qué entró, qué está en curso, qué espera revisión y qué terminó | C1: abajo |
| E1, E2 · No aplica como escenario propio | Sus issues aparecen como tarjetas del ejemplo | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), el tablero puede ser el único lugar del avance: cada tarea es un issue y cada issue una tarjeta. En la línea C, el avance fino de una spec está en su `tasks.md`, y el tablero muestra un escalón más arriba: en qué punto está cada spec, por su issue padre. Dónde se mira cada cosa lo fija [T-N14.5.3](#t-n14-5-3).

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido: los estados y el tablero piden un repositorio en GitHub, y eso es EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1)), que se captura con la publicación. EJ-N14.2 tampoco sirve acá: en lo leído del repositorio de Spec Kit no aparece su tablero.

**El tablero del caso, leído con las reglas de GitHub Docs (ILUSTRATIVO).** No sale de un proyecto real. Toma los issues del esquema de [T-N14.2.2](#t-n14-2-2) y les aplica la tabla de cambios automáticos de la parte 2, para mostrar cómo se lee. Supone que el equipo no eligió ningún estado a mano. Los números, las personas y los dos PR son inventados; el estado real de cada issue lo va a mostrar la captura.

| Issue | Qué le pasó | Estado que le corresponde, por la tabla |
| --- | --- | --- |
| `#19` Datos de ejemplo de rutas y tramos | Se creó; nadie lo tiene | Backlog |
| `#15` Alta de un bacheo | Se asignó a Bruno; no tiene PR | Todo |
| `#18` Pantalla de consulta de tramos | Se asignó a Carla, que abrió un PR en borrador vinculado al issue | In progress |
| `#12` Alta y consulta de un tramo | Se asignó a Ana, que tiene un PR vinculado y listo para revisar | In review |

**Lo que se ve.**
- **`#19` está en Backlog porque nadie lo tomó,** no porque alguien lo haya puesto ahí. Asignarlo lo pasa a Todo.
- **`#15` está en Todo y además bloqueado por `#12`.** El estado no lo dice: lo dice el ícono de la dependencia. Son dos datos distintos.
- **`#12` llegó a In review sin que Ana tocara el tablero.** Lo movió el PR.
- **Ninguno llega a Done por estas reglas:** no cierran issues. A Done se llega cerrando el issue, a mano o al fusionar el PR que lo cierra.

**Cómo se arma, por la pantalla** (pasos de GitHub Docs; no se corrieron para esta guía):
1. **Crear el proyecto.** En una organización: «Organizations», el nombre de la organización, «Projects», «New project». En una cuenta personal: «Your profile», «Projects», «New project». Elegir «Board» (tablero), ponerle nombre y «Create project». En una organización, la pantalla ofrece además «Import items from repository», que suma los issues del repositorio elegido.
2. **Prender la sincronización de estados.** En el proyecto, el menú de arriba a la derecha, «Workflows»; en la barra de la izquierda, bajo «Statuses», «Sync with issue status»; y prender el interruptor. Lo hace quien tiene permiso de escritura sobre el proyecto.
3. **Revisar las automatizaciones.** En el mismo «Workflows», bajo «Default workflows», abrir cada una, «Edit», y guardar con «Save and turn on workflow».


Si una de las columnas del tablero se llama distinto que el estado, la sincronización no la une: los nombres tienen que coincidir, y se comparan sin mirar mayúsculas, espacios de más ni emojis. Y si a un estado no le corresponde ninguna opción del campo Status, la tarjeta se queda donde estaba: «If no option matches, the item's **Status** doesn't change». El tablero necesita, entonces, una columna por cada estado que el equipo use. De un tablero recién creado, «About issue statuses» nombra una sola opción, «In Progress», y «Creating a project» no lista ninguna. Qué columnas trae: SIN VERIFICAR; se comprueba al capturar EJ-N14.7.

#### 5. Preguntas guía

- Un compañero dice «lo puse en curso» y el issue sigue en Todo. Nombrá dos motivos posibles, con las piezas de esta sección.
  *Pista:* el segundo párrafo del cuarto bloque de la parte 2, y la tabla de cambios automáticos del primero.
- Armá, para el caso, la vista que responde «¿qué tiene cada uno?» y la que responde «¿qué no empezó?». ¿Qué agrupa o filtra cada una?
  *Pista:* el último párrafo del segundo bloque de la parte 2.
- Te muestran un tablero con las columnas «Pendiente», «Haciendo» y «Listo», y un issue cerrado que sigue en «Haciendo». ¿Qué falta para que el tablero se actualice solo?
  *Pista:* la parte 4, después de los pasos, y el cuarto bloque de la parte 2.
- ¿Qué dato del esquema de [T-N14.2.2](#t-n14-2-2) no aparece en la columna de estado, y dónde se ve?
  *Pista:* «Lo que se ve», en la parte 4.
- ¿Cuándo no aplica? Cuando el equipo es de dos personas con tres issues: la lista de issues del repositorio alcanza, y un tablero suma algo más para mantener. Y mientras los estados estén en vista previa, lo que esta sección dice de ellos puede cambiar.
  *Pista:* el aviso del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| Etiquetas `en-curso` y `en-revision`, puestas a mano | El estado del issue, que cambia con la asignación y con el PR |
| Un tablero con columnas propias y la sincronización apagada | Columnas con los nombres de los estados y la sincronización prendida |
| La fecha de entrega en el título, en una etiqueta y en un campo | La fecha en un solo campo |
| Una tarjeta por cada tarea de `tasks.md` | Una tarjeta por issue; las tareas, en `tasks.md` |
| «¿Cómo vas?», preguntado a cada uno | Una vista agrupada por asignado |
| El tablero como prueba de que algo está terminado | El issue cerrado por el PR fusionado, con su revisión |

**Antipatrones.** Mover tarjetas a mano en vez de asignar y vincular el PR; un tablero por persona; quince columnas; confundir Backlog con el Product Backlog de Scrum; decir que el equipo «hace Scrum» porque creó un campo de iteración; tomar una tarjeta en Done como revisión hecha.

**Puntos clave.**
- El estado del issue va de Backlog a Done; lo mueven la asignación y el PR. Vista previa, al 9/12/2026.
- Projects es tabla, tablero y hoja de ruta sobre los mismos issues, y es de la cuenta, no del repositorio.
- GitHub no impone un método: da columnas, campos e iteraciones.
- La sincronización entre el tablero y el estado del issue viene apagada.

#### 7. Anexo

El tablero no tiene un archivo en el repositorio: se configura en GitHub. Va la tabla de lo que hay que decidir al armarlo, con la pregunta de cada cosa.

| Decisión | Pregunta que la completa |
| --- | --- |
| Dónde se crea | ¿El repositorio es de una organización o de una cuenta personal? El proyecto va en la misma |
| Qué issues entran | ¿Todos los del repositorio, o sólo los que cumplen un filtro? |
| Columnas | ¿Se llaman igual que los estados del issue? |
| Sincronización de estados | ¿Está prendida? |
| Vistas | ¿Qué pregunta responde cada una: quién tiene qué, qué no empezó, qué espera revisión? |
| Campos propios | ¿Qué dato falta en los issues, y lo usa alguien para decidir? |
| Iteración | ¿El equipo planifica por períodos? Si no, no hace falta |

**Lista de verificación.**
- [ ] Cada issue en curso tiene estado, y nadie lo puso con una etiqueta.
- [ ] Las columnas del tablero coinciden con los estados, y la sincronización está prendida.
- [ ] Cerrar un issue lo lleva a Done sin tocar el tablero.
- [ ] Hay una vista por asignado.
- [ ] Ningún dato está cargado en dos lugares.
- [ ] El README del proyecto dice para qué es cada vista.

**Fuentes.** De GitHub Docs (`D`, como en [T-N14.2.1](#t-n14-2-1), con la misma fecha):
- «About issue statuses»: `D`/issues/tracking-your-work-with-issues/learning-about-issues/about-issue-statuses
- «About Projects»: `D`/issues/planning-and-tracking-with-projects/learning-about-projects/about-projects
- «Best practices for Projects»: en [T-N14.2.2](#t-n14-2-2)
- «Creating a project»: `D`/issues/planning-and-tracking-with-projects/creating-projects/creating-a-project
- «About iteration fields»: `D`/issues/planning-and-tracking-with-projects/understanding-fields/about-iteration-fields
- «Using the built-in automations»: `D`/issues/planning-and-tracking-with-projects/automating-your-project/using-the-built-in-automations

<a id="t-n14-2-4"></a>
### T-N14.2.4 Cómo se llevan: del *triage* al cierre

Marca PPS: complementario · Escenarios: E7 · Ejemplos: EJ-N14.2 (ver [T-N14.2.1](#t-n14-2-1)), EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué le pasa a un issue desde que entra hasta que se cierra: quién lo mira primero y qué decide, quién tiene permiso para clasificarlo según dónde esté el repositorio, y cómo se cierra dejando dicho por qué.

**Qué se necesita.** Las piezas de las tres secciones anteriores: el issue con su formulario y sus etiquetas ([T-N14.2.1](#t-n14-2-1)), la asignación ([T-N14.2.2](#t-n14-2-2)) y los estados ([T-N14.2.3](#t-n14-2-3)).

Las piezas no se usan solas. Un formulario prolijo no sirve si los issues que entran quedan semanas sin que nadie los mire, y un tablero no sirve si los issues que ya no van siguen abiertos. Esta sección ordena las piezas en un recorrido. El recorrido es una convención de la guía: GitHub Docs da cada pieza y no dice en qué orden usarlas, y lo que se buscó para afirmarlo está en la parte 2.

#### 2. Definición

**¿Quién mira los pedidos nuevos, y qué les pasa hasta que se cierran?**

**Respuesta: alguien del equipo hace el *triage*: la primera mirada a cada issue nuevo, que decide si se puede actuar sobre él o si falta información. Después el issue se clasifica, se asigna, se trabaja y se cierra con su motivo.**

Resuelve la lista que crece sin que nadie la lea. *Triage* nombra esa primera clasificación de lo que llega: mirar rápido cada pedido para decidir qué atención le toca. GitHub Docs usa la palabra así, en la página de una herramienta con IA que esta guía no usa (abajo, el cuarto «qué no es»): el *triage* de los issues nuevos determina «whether the issue is actionable or needs more information» (si se puede actuar o si falta información), y explica por qué hace falta: quienes mantienen un proyecto reciben issues «many of which may lack necessary information, or are not actionable».

El proyecto Spec Kit muestra la mecánica. Su guía dice que el issue que entra por un formulario «starts with `needs-triage`», y que de los informes de defectos se ocupan los mantenedores, las personas que mantienen el proyecto: «Maintainers triage the report».

Con esas piezas, el recorrido de un issue en esta guía es el del diagrama (convención de la guía):

```mermaid
flowchart TD
  A["Entra por el formulario<br/>etiqueta needs-triage · estado Backlog"] --> B{"Primera mirada:<br/>¿se puede actuar?"}
  B -->|"falta información"| C["Etiqueta question<br/>y un comentario que pide el dato"]
  C --> B
  B -->|"ya hay otro igual"| D["Se cierra: Duplicate<br/>con el issue que duplica"]
  B -->|"fuera del alcance ya acordado"| E["Se cierra: Not planned<br/>con un comentario que dice por qué"]
  B -->|"sí"| F["Se clasifica: tipo, área<br/>y clase del pedido (T-N14.4.1)"]
  F --> G["Se asigna · estado Todo"]
  G --> H["Se trabaja y se abre el PR<br/>(U-N14.5 y U-N14.6)"]
  H --> I["Se cierra: Done"]
```

En las cuatro salidas de la primera mirada se saca `needs-triage`: la etiqueta quiere decir «nadie lo miró», y deja de ser cierto. La salida «fuera del alcance ya acordado» no decide nada nuevo: aplica una decisión que el equipo ya tomó y dejó escrita. Si hay duda de si el pedido entra, la primera mirada no lo cierra: el issue sigue por «sí», se clasifica, y lo resuelve quien decide. Con qué criterio se decide la clase del pedido, y quién decide que entra, se enseña en [T-N14.4.1](#t-n14-4-1). Cada cuánto se hace la primera mirada lo fija el equipo: en las fuentes leídas no aparece una regla.

**Qué no es:**
- **Un método con nombre.** Se buscó uno en GitHub Docs, con su buscador, en inglés, el 9/12/2026. Fueron seis consultas: `triage issues`, `managing issues`, `best practices for projects`, `triage role`, `planning and tracking work for your team` y `close issue as not planned`. De cada una se miraron los diez primeros títulos, y se leyeron enteras cinco páginas: «Planning and tracking work for your team or project», «Repository roles for an organization», «Closing an issue», «Triaging an issue with AI» y «About issues». En eso están las piezas (formularios, etiquetas, sub-issues, tipos, Projects, cierre con motivo y el rol Triage) y no aparece un método con nombre que las ordene. La búsqueda fue estrecha: sólo GitHub Docs, porque la guía se basa sólo en GitHub. No es «no existe».
- **Decidir si el pedido entra al producto.** La primera mirada decide si el issue está en condiciones de tratarse. Si el equipo lo va a hacer es otra decisión, con otro responsable ([T-N14.4.1](#t-n14-4-1)). Cuando la primera mirada cierra un pedido como «Not planned», aplica un alcance que ya estaba acordado; no lo fija.
- **El refinamiento del backlog.** Es una práctica de Scrum, que enseña la guía 3 ([T-N7.5.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2)); esta sección no la supone.
- **Una acción con IA.** La página de GitHub Docs que habla de *triage* describe una acción de GitHub Actions que se instala desde el Marketplace de GitHub, «AI assessment comment labeler», y que sugiere qué hacer con cada issue. Esta guía no la leyó ni la probó: SIN VERIFICAR, y no la usa.

**¿Cómo se le da a alguien esa primera mirada sin darle permiso sobre el código?**

**Respuesta: en un repositorio de una organización, con el rol Triage, que deja etiquetar, asignar y cerrar issues sin poder escribir en el repositorio ni fusionar. En un repositorio de una cuenta personal ese rol no existe: todo colaborador tiene permiso de escritura.**

Resuelve que clasificar pedidos no obligue a dar acceso al código: sirve para quien coordina sin programar. En una organización hay seis roles, de menos a más: Read, Triage, Moderate, Write, Maintain y Admin. GitHub Docs recomienda Triage «for contributors who need to proactively manage issues, discussions, and pull requests without write access». De la tabla de permisos de esa página, lo que puede y lo que no puede:

| Con el rol Triage | Sí o no |
| --- | --- |
| «Apply/dismiss labels» (poner y sacar etiquetas) | Sí |
| «Close, reopen, and assign all issues and pull requests» | Sí |
| «Apply milestones» | Sí |
| «Mark duplicate issues and pull requests» | Sí |
| «Create and edit issue labels» (crear etiquetas) | No: desde Moderate, según esta tabla; «Managing labels» pide escritura ([T-N14.2.1](#t-n14-2-1)) |
| «Push to (write)» (escribir en el repositorio) | No: desde Write |
| «Merge a pull request» | No: desde Write |

Con Triage se pueden agregar sub-issues y dependencias, y elegir el estado ([T-N14.2.2](#t-n14-2-2), [T-N14.2.3](#t-n14-2-3)). Con Read, el rol más bajo, cualquiera puede abrir un issue y cerrar los que abrió.

En una cuenta personal no hay esa escala: «A repository owned by a personal account has two permission levels: the repository owner and collaborators». Los colaboradores pueden «Create, assign, close, and re-open issues», manejar las etiquetas y los hitos y marcar duplicados; y también escribir en el repositorio y fusionar PR. En un repositorio privado no se puede dar menos: «Collaborators can't have read-only access to repositories owned by a personal account». La misma página sugiere qué hacer si hace falta más detalle: pasar el repositorio a una organización.

El Plan de Trabajo de la PPS propone que el repositorio «se cree en una cuenta u organización del organismo, con los practicantes como colaboradores». Las dos opciones dan resultados distintos para este tema, y es una inferencia de esta guía (Inf.): en una organización, un tutor o alguien de planeamiento puede llevar los issues con el rol Triage, sin tocar el código; en una cuenta, quien lleva los issues tiene también permiso para escribir y fusionar, y lo que no debe hacer queda por acuerdo del equipo.

**Qué no es:**
- **El permiso para decidir qué entra.** El rol dice qué botones puede apretar una persona, no qué decisiones le tocan.
- **El rol Maintain.** GitHub Docs lo recomienda «for project managers who need to manage the repository without access to sensitive or destructive actions»: incluye escribir en el repositorio y fusionar.
- **Algo que se pueda dar por disponible en cualquier plan.** La página de los roles avisa, sobre su tabla, que «Some of the features listed below are limited to organizations using GitHub Enterprise Cloud», y no marca cuáles; los roles a medida sí los nombra como de ese plan. Que el rol Triage esté en una organización con el plan gratuito: SIN VERIFICAR en lo leído; se comprueba al capturar EJ-N14.7.

**¿Cómo queda dicho por qué un pedido dejó de estar abierto?**

**Respuesta: con el cierre con motivo: al cerrar un issue se elige si se completó, si no se va a hacer o si es un duplicado, y el issue queda en el estado que corresponde: Done, Not planned o Duplicate.**

Resuelve que «cerrado» no se lea siempre como «hecho». GitHub Docs: «You can close an issue when bugs are fixed, feedback is acted on, or to show that work is not planned», y «Closing an issue also sets its status to Done, Not planned, or Duplicate, depending on the reason you choose». Para cerrar como duplicado hay que indicar cuál es el issue original. El issue también se cierra solo cuando se fusiona un PR que lo nombra con una palabra clave ([T-N14.6.2](#t-n14-6-2)).

El motivo que GitHub guarda es una palabra de tres. El porqué lo escribe una persona, en un comentario. Es la regla que sigue el proyecto Spec Kit con lo que cierra sin integrar: «A close always comes with a comment explaining why and, where relevant, where to go instead».

**Qué no es:**
- **Borrar.** Un issue cerrado sigue en el repositorio, con su conversación, y se puede reabrir. Borrarlo es otra acción, que en una organización sólo puede hacer quien tiene el rol Admin.
- **Una prueba de que el cambio está bien.** Done dice que el issue se cerró como completado. Que el cambio se revisó lo dicen el PR y su aprobación ([T-N14.6.3](#t-n14-6-3)).
- **Sacarle la etiqueta.** Un issue sin `needs-triage` y sin asignado sigue abierto, y alguien lo tiene que tomar o cerrar.

El artefacto que deja esta sección es una lista de issues en la que cada uno fue mirado, tiene quién lo lleve o se cerró con su motivo. El capítulo siguiente la usa desde el otro lado: qué tiene que decir un pedido para pasar esa primera mirada ([U-N14.3](#u-n14-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada pedido que llega al equipo tiene un recorrido conocido, y la lista no acumula issues sin mirar ni issues que ya no van | C1: abajo. C3, el alcance (cuánto del sistema se construye; [§3 del Marco](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): lo que queda fuera del compromiso, el alcance acordado de la práctica, se cierra como «Not planned», con el motivo (convención de la guía) |
| E1, E2 · No aplica como escenario propio | Sus issues aparecen como dato del ejemplo | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7; un pedido de E5 aparece en el ejemplo sólo para mostrar un cierre | — |

En C1 no hay diferencia en el recorrido: la primera mirada, la clasificación y el cierre son los mismos con el método tradicional y con SDD. Cambia lo que pasa entre la asignación y el PR, que en la línea C es el ciclo de la guía 5, y eso es de [U-N14.5](#u-n14-5).

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido. Usa dos que ya se presentaron en [T-N14.2.1](#t-n14-2-1).

**EJ-N14.2 (ver [T-N14.2.1](#t-n14-2-1)).** De él, esta sección usa cómo lleva sus issues el proyecto Spec Kit, según sus propios documentos en la etiqueta `v1.4.9`: la guía «How Spec Kit Develops Spec Kit» (`docs/guides/agentic-sdlc.md`) y `CONTRIBUTING.md`.

Tres de sus siete formularios, los de pedido y el de defecto, ponen `needs-triage` de entrada; los otros cuatro, que proponen piezas para sus catálogos, entran ya con `triage-must-have`. En la primera mirada, cada pedido recibe una etiqueta de veredicto, una sola, y si hace falta otra que le dice a quien lo abrió qué tiene que traer. Las cuatro de veredicto, con su texto literal:

| Etiqueta | Texto de `CONTRIBUTING.md` |
| --- | --- |
| `triage-must-have` | «Verdict: high-value, important work for Spec Kit — do first» |
| `triage-nice-to-have` | «Verdict: evidence-backed fix or greenlit feature — land after review» |
| `triage-can-wait` | «Verdict: valid and in-scope but deprioritized; held behind the evidence gate» |
| `triage-out-of-scope` | «Verdict: won't land in core — invalid, duplicate, off-mission, or redirected to an extension» |

Entre las de pedido al autor, `author-needs-info`: «Missing detail needed to assess — supply requested info».

**Lo que se ve.**
- **Es el mismo recorrido, con otras palabras:** entra sin mirar, alguien lo mira, recibe un veredicto y, si falta algo, se le pide al autor.
- **Las etiquetas hacen de estado.** El proyecto lleva la primera mirada con etiquetas propias. Si además usa los estados del issue, en lo leído no aparece.
- **Es la práctica de un proyecto abierto, que recibe pedidos de desconocidos.** Un equipo de cinco personas que se conocen no necesita cuatro veredictos ni una rúbrica, la tabla de criterios con puntaje con que ese proyecto pesa cada pedido. Lo que sí se puede llevar es la regla del cierre: siempre con un comentario que diga por qué. Es la opinión de esta guía (convención de la guía).

**EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1)).** De él, esta sección usa el issue que se cierra al fusionar su PR. Se captura con la publicación.

**Cuatro pedidos del caso, en la primera mirada (ILUSTRATIVO).** No salen de un repositorio: muestran las cuatro salidas del diagrama, con números y textos inventados. El criterio para clasificar un pedido que sí entra es de [T-N14.4.1](#t-n14-4-1).

| Issue que entró | Primera mirada | Qué se hace | Cómo queda |
| --- | --- | --- | --- |
| `#15` «Alta de un bacheo sobre un tramo que ya existe», con problema, casos de uso y criterios | Se puede actuar | Se saca `needs-triage`, se le pone `bacheos` y el tipo `feature`, y se asigna a Bruno | Abierto, Todo |
| `#21` «No anda el alta», sin descripción | Falta información: qué alta, con qué datos, qué respondió el sistema | Se saca `needs-triage`, se pone `question` y se comenta qué falta | Abierto, Backlog, hasta que respondan |
| `#22` «Registrar bacheos en un tramo» | Pide lo mismo que `#15` | Se cierra como duplicado de `#15`, con un comentario que lo enlaza | Cerrado, Duplicate |
| `#23` «Cargar bacheos desde el teléfono, sin señal» | Se entiende, pero es el relevamiento sin señal (E5), que ya quedó fuera del compromiso: la primera mirada no lo decide, aplica lo acordado | Se cierra como no planificado, con un comentario: «fuera del compromiso; queda para la extensión opcional» | Cerrado, Not planned |

**Lo que se ve.**
- **Ninguno quedó con `needs-triage`.** Los cuatro fueron mirados.
- **`#21` no se cerró.** Un pedido incompleto no es un pedido inválido: se le pregunta a quien lo abrió. Cómo evitar que llegue así es el formulario ([T-N14.3.2](#t-n14-3-2)).
- **`#22` y `#23` están cerrados, y ninguno está «hecho».** Sin el motivo, en la lista de cerrados se verían igual que un issue terminado.

**Cómo se cierra con motivo, por la pantalla** (pasos de GitHub Docs; no se corrieron para esta guía): en la lista de issues del repositorio, abrir el issue; junto al botón «Close issue», abrir el menú y elegir el motivo; «Close issue». Antes, escribir el comentario que dice por qué.

#### 5. Preguntas guía

- Entran tres issues el lunes y el viernes siguen con `needs-triage`. ¿Qué paso del recorrido no tiene responsable? Escribí la línea que le agregarías al README del equipo.
  *Pista:* el diagrama del primer bloque de la parte 2, y el párrafo modelo de la parte 7.
- El repositorio del equipo está en la cuenta de un tutor, y vos sos colaborador. ¿Podés etiquetar y cerrar issues? ¿Podés fusionar un PR? ¿Qué cambiaría si el repositorio estuviera en una organización y tu rol fuera Triage?
  *Pista:* el segundo bloque de la parte 2: los dos párrafos que comparan la organización con la cuenta personal.
- Te muestran una lista de cuarenta issues cerrados. ¿Cómo distinguís, sin abrirlos, los que se hicieron de los que se descartaron?
  *Pista:* el tercer bloque de la parte 2 y la última columna de la tabla ILUSTRATIVO de la parte 4.
- Alguien afirma: «GitHub recomienda este flujo de *triage*». ¿Qué le respondés, y con qué evidencia?
  *Pista:* el primer «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando los pedidos los escribe el mismo equipo que los va a hacer, de a pocos y ya completos: la primera mirada se reduce a asignar. El cierre con motivo aplica siempre.
  *Pista:* el tercer punto de «Lo que se ve», después de la tabla de Spec Kit, en la parte 4.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía), salvo el cuarto, que sale de EJ-N14.2.

| Malo | Bueno |
| --- | --- |
| Issues nuevos que nadie mira hasta que alguien los necesita | Una persona, o un turno, que hace la primera mirada, escrito en el README |
| Cerrar `#21` porque «no se entiende» | Ponerle `question` y preguntar qué falta |
| `#23` abierto «por las dudas» durante meses | Cerrado como «Not planned», con el motivo y adónde va |
| Cerrar sin decir nada | «A close always comes with a comment explaining why» |
| Darle permiso de escritura a quien sólo clasifica, en una organización | El rol Triage |
| Decir «el flujo de GitHub» | «La convención de esta guía, con piezas de GitHub» |

**Antipatrones.** Usar `needs-triage` como estado permanente; clasificar y decidir que el pedido entra en el mismo gesto, sin que lo sepa quien responde por el producto; cerrar duplicados sin enlazar el original; reabrir un issue cerrado para pedir otra cosa, en vez de abrir uno nuevo; copiar todas las etiquetas de un proyecto abierto en un equipo de cinco.

**Puntos clave.**
- *Triage* es la primera mirada: ¿se puede actuar, o falta información?
- El recorrido de esta sección es convención de la guía: en GitHub Docs están las piezas y no aparece un método con nombre.
- En una organización, el rol Triage deja llevar los issues sin tocar el código; en una cuenta personal, todo colaborador escribe.
- Cerrar es elegir un motivo (Done, Not planned o Duplicate) y escribir por qué.

#### 7. Anexo

El recorrido no tiene un archivo propio en esta guía. Va la ficha de la primera mirada, con la pregunta de cada paso y con los que le siguen hasta el cierre, y un párrafo modelo para el README o el `CONTRIBUTING.md` del repositorio, el archivo donde GitHub Docs propone dejar escrito cómo se abre un pedido.

| Paso | Pregunta que lo completa |
| --- | --- |
| Leer | ¿Se entiende qué se pide y para quién? |
| Buscar | ¿Hay otro issue, abierto o cerrado, por lo mismo? |
| Completar | ¿Qué dato falta para poder actuar, y a quién se le pide? |
| Clasificar | ¿Qué tipo de trabajo es, y qué parte del sistema toca? ¿Qué clase de pedido es? ([T-N14.4.1](#t-n14-4-1)) |
| Decidir (no es de la primera mirada) | ¿Entra, se evalúa antes o no se va a hacer? ¿Quién lo decide? ([T-N14.4.1](#t-n14-4-1)) |
| Asignar | ¿Quién lo lleva? |
| Cerrar | ¿Con qué motivo, y qué dice el comentario? |

El párrafo modelo (convención de la guía; los corchetes los completa el equipo):

```markdown
**Cómo llevamos los issues**

- Los pedidos entran por el formulario y nacen con la etiqueta `needs-triage`.
- [Quién] mira los issues nuevos [cada cuánto]: si falta información, pone `question` y pregunta; si se puede actuar, le pone el tipo y el área, y le saca `needs-triage`.
- Qué entra lo decide [quién].
- Ningún issue en curso queda sin asignado.
- Todo issue se cierra con su motivo (completado, no planificado o duplicado) y con un comentario que dice por qué.
```

**Lista de verificación.**
- [ ] Ningún issue tiene `needs-triage` desde hace más de lo que el equipo acordó.
- [ ] Todo issue con `question` tiene un comentario que dice qué falta.
- [ ] Todo duplicado cerrado enlaza el original.
- [ ] Todo issue cerrado como no planificado tiene un comentario con el motivo.
- [ ] Quien clasifica tiene el permiso que necesita y, si el repositorio está en una organización, no más.
- [ ] El README o `CONTRIBUTING.md` dice quién hace la primera mirada.

**Fuentes.** De GitHub Docs (`D`, como en [T-N14.2.1](#t-n14-2-1), con la misma fecha):
- «Triaging an issue with AI»: `D`/issues/tracking-your-work-with-issues/administering-issues/triaging-an-issue-with-ai
- «Planning and tracking work for your team or project»: `D`/issues/tracking-your-work-with-issues/learning-about-issues/planning-and-tracking-work-for-your-team-or-project
- «Repository roles for an organization»: `D`/organizations/managing-user-access-to-your-organizations-repositories/managing-repository-roles/repository-roles-for-an-organization
- «Permission levels for a personal account repository»: `D`/repositories/managing-your-repositorys-settings-and-features/repository-access-and-collaboration/permission-levels-for-a-personal-account-repository
- «Closing an issue»: `D`/issues/tracking-your-work-with-issues/administering-issues/closing-an-issue
- «About issue statuses» y «About issues»: en [T-N14.2.3](#t-n14-2-3) y [T-N14.2.1](#t-n14-2-1)

De Spec Kit, etiqueta `v1.4.9` (EJ-N14.2): `docs/guides/agentic-sdlc.md`, líneas 62 a 63, 74 a 75 y 202 (https://github.com/github/spec-kit/blob/v1.4.9/docs/guides/agentic-sdlc.md); `CONTRIBUTING.md`, líneas 83 a 144 (https://github.com/github/spec-kit/blob/v1.4.9/CONTRIBUTING.md). El Plan de Trabajo de la PPS, por dónde propone crear el repositorio.

<a id="u-n14-3"></a>
## U-N14.3 Relevar: del pedido al issue

Marca PPS: sin fuente en el Plan

**Qué es.** El ciclo de Spec Kit empieza cuando alguien ya tiene una idea escrita en una frase. Este capítulo trata lo que pasa antes: quién averigua qué necesita la persona que va a usar el sistema, cómo se escribe ese pedido para que el equipo pueda decidir qué hace con él, cómo se evalúa una idea dudosa antes de gastar una spec en ella, y quién escribe y quién valida la spec cuando por fin se escribe. Dos de esas cuatro cosas las resuelve una pieza que ya existe (el formulario de issue, de GitHub, y la extensión `assess`, de Spec Kit). Las otras dos las decide el equipo, y el capítulo dice qué cuentan las fuentes y qué no dicen.

**Para quién.** El practicante que ya llevó una funcionalidad con la guía 5 y ahora recibe pedidos de otros, y quien coordina al grupo. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). El pedido que recorre el capítulo es el alta de un bacheo, el escenario E2.

**Qué deja.** Escribís un pedido como issue de entrada, con el problema, los casos de uso y los criterios de aceptación, y decidís si conviene evaluarlo antes de especificarlo. Se comprueba de dos maneras: con la prueba de identificación (la pregunta de cada sección, con el término tapado) y comparando tu pedido con el de EJ-N14.3, campo por campo, con la lista de verificación de [T-N14.3.2](#t-n14-3-2).

**Qué hay que saber antes.**
- [U-N14.1](#u-n14-1) (esta guía): qué pone Spec Kit, qué pone GitHub y qué decide el equipo.
- [T-N14.2.1](#t-n14-2-1) (esta guía): qué es un issue y qué es un formulario de issue. Del capítulo anterior se usa sólo eso.
- [T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2) (guía 5): la orden `/speckit.specify`, que convierte una frase en `spec.md`.
- Recomendado, no requisito: [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) (guía 3), la historia de usuario y el criterio de aceptación. Quien no la leyó puede seguir: cada sección glosa lo que usa.

**Cómo se lee.**
- **Los rótulos, «agente», el peso de cada fuente y las marcas de los ejemplos.** Son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1).
- **El proveedor, en este capítulo.** Es Microsoft: Spec Kit lo publica GitHub, y GitHub es de Microsoft desde 2018 («Microsoft has completed its acquisition of GitHub», en el blog oficial de Microsoft, 26/10/2018).
- **Las fuentes.** `SK` es el repositorio de Spec Kit en la etiqueta `v1.4.9` (`https://github.com/github/spec-kit/tree/v1.4.9`); las citas dan el archivo y la línea. `D` es GitHub Docs (`https://docs.github.com/en`). Todo se consultó el 9/12/2026. Las citas van en inglés, como están, con su traducción cuando hace falta.
- **Las órdenes.** Como en la guía 5, el texto las escribe con punto (`/speckit.specify`), que es la forma de la referencia de Spec Kit. La guía de `assess` las escribe con guion (`/speckit-assess-intake`), y así van en los bloques de órdenes.
- **Los pasos de la lámina.** [T-N14.3.2](#t-n14-3-2) es el paso EQ-1 de la lámina de la guía (el pedido entra como issue) y [T-N14.3.3](#t-n14-3-3), el EQ-3 (evaluar, opcional). El paso del medio, clasificar, es del capítulo siguiente ([T-N14.4.1](#t-n14-4-1)).
- **Lo que se corrió.** El ejemplo de `assess` (EJ-N14.4) corrió una vez, con un agente y sin acceso a la web: [T-N14.3.3](#t-n14-3-3) muestra su veredicto y dice qué no prueba esa corrida.

**Temas.** [T-N14.3.1 Relevar es de personas](#t-n14-3-1) · [T-N14.3.2 El issue de entrada](#t-n14-3-2) · [T-N14.3.3 Evaluar antes de especificar: assess](#t-n14-3-3) · [T-N14.3.4 Quién escribe y quién valida la spec](#t-n14-3-4)

```mermaid
flowchart LR
  N["Alguien necesita algo"] --> R["Relevar<br/>una persona habla con quien lo necesita<br/>T-N14.3.1"]
  R --> I["El issue de entrada<br/>problema, casos de uso, criterios<br/>T-N14.3.2"]
  I --> C["Clasificar<br/>T-N14.4.1"]
  C -.->|"idea dudosa"| A["Evaluar: assess (opcional)<br/>go, needs-clarification o kill<br/>T-N14.3.3"]
  C --> S["La spec<br/>quién la escribe y quién la valida<br/>T-N14.3.4"]
  A -.->|"go"| S
```

<a id="t-n14-3-1"></a>
### T-N14.3.1 Relevar es de personas

Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: ninguno propio; EJ-N14.1 (AC, corrido; ver [T-N14.1.1](#t-n14-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Que el trabajo de averiguar qué necesita quien va a usar el sistema no lo hace ninguna orden del núcleo de Spec Kit ni de sus extensiones incluidas; a quién le pregunta el agente cuando le falta un dato, y cuántas veces; y qué tiene que traer una persona del equipo antes de escribir la primera frase para `/speckit.specify`.

**Qué se necesita.** Haber corrido una vez `/speckit.specify` y `/speckit.clarify` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2) y [T-N8.2.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-3), guía 5).

Con la guía 5, el practicante escribió una frase, el agente la volvió una spec y le hizo algunas preguntas. Eso puede dejar la impresión de que el agente «releva»: pregunta lo que falta y completa el resto. Esta sección muestra, con las órdenes de Spec Kit a la vista, que no es así. El agente le pregunta a quien está en el teclado, pocas veces, y lo que esa persona no sabe lo completa con una suposición. Lo que necesita la persona de carga del organismo lo tiene que haber averiguado antes alguien del equipo, hablando con ella. La persona de carga es quien registra los datos en el sistema, y en el caso trabaja en planeamiento, la oficina del organismo que planifica el mantenimiento de los caminos ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). Es una inferencia de esta guía, y la sección dice sobre qué se apoya y qué búsquedas no encontraron lo contrario.

#### 2. Definición

**¿Quién habla con quien necesita el sistema, y cuándo?**

**Respuesta: una persona del equipo, antes de la primera orden del ciclo. Relevar, que es averiguar qué necesita quien va a usar el sistema, es trabajo de personas y es anterior a `/speckit.specify` (Inf.).**

Resuelve una confusión que sale cara: creer que la spec «sale del agente». Es una inferencia de esta guía, y se apoya en tres cosas que sí dicen las fuentes.

- **El ciclo parte de una idea que alguien ya trae.** `/speckit.specify` recibe una descripción escrita por quien corre la orden ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). Su plantilla le manda al agente completar lo que falte por su cuenta: «Make informed guesses based on context and industry standards» (hacer suposiciones informadas, según el contexto y lo habitual en la industria), y anotarlas en un apartado de supuestos.
- **El propio proyecto Spec Kit dice quién trae los requerimientos.** En la guía donde cuenta cómo se desarrolla a sí mismo: «agentic does not mean human-free: contributors still bring problems, requirements, and changes» (trabajar con agentes no quiere decir sin personas: los problemas, los requerimientos y los cambios los siguen trayendo quienes contribuyen).
- **Un estudio con entrevistas apunta en la misma dirección.** Entrevistó a 18 practicantes de 14 empresas sobre cómo usan los requerimientos al generar código con un LLM (*large language model*: un modelo de lenguaje, como los que mueven a los agentes de la guía 4). Concluye que los requerimientos, como se documentan habitualmente, «are too abstract for direct input into LLMs» (son demasiado abstractos para dárselos directamente a un modelo): «they must first be manually decomposed into programming tasks» (primero hay que descomponerlos a mano en tareas de programación). Y que «fundamental RE work is still necessary when LLMs are used to generate code» (el trabajo básico de ingeniería de requerimientos sigue haciendo falta). Tres límites: habla de bajar los requerimientos a tareas, no de relevarlos con usuarios; de ese artículo se leyó sólo el resumen; y no trata de SDD ni de Spec Kit, sino de requerimientos y modelos de lenguaje en general.

En inglés, relevar se dice *requirements elicitation*. Cómo se hace (la entrevista preparada, las preguntas por rol, los pedidos sueltos tratados como preguntas) no es de esta guía: lo enseña la guía 3, en [T-N7.3.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2). Acá importa dónde cae ese trabajo cuando el equipo usa Spec Kit: antes del ciclo, y a cargo de una persona.

**La ausencia, con su búsqueda.** Un relevamiento con usuarios hecho con Spec Kit, contado por quien lo hizo, en las fuentes leídas no aparece. Se buscó el 9/12/2026 de dos maneras:
- **En la web,** con cuatro consultas, dos en inglés y dos en castellano, que juntaron las palabras Spec Kit, *requirements elicitation*, *stakeholders*, *discovery*, «relevamiento de requerimientos» y «quién escribe la spec». Devolvieron entre 10 y 19 resultados cada una. Se miraron los títulos y se abrieron algunos: ninguno cuenta un relevamiento con usuarios hecho con la herramienta.
- **En el repositorio de Spec Kit,** contando las palabras «interview» (entrevista) y «elicit» (relevar): la cuenta está en la parte 4.

Es una búsqueda corta. No se consultaron de forma directa los buscadores académicos, y de los resultados sólo se abrió una parte. Por eso la frase es «en las fuentes leídas no aparece», y no «nadie lo hizo».

**Qué no es:**
- **Especificar.** Relevar averigua la necesidad; especificar la escribe con la forma de `spec.md` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). La primera es una conversación con quien necesita el sistema; la segunda, una sesión con el agente.
- **La etapa `research` de `assess`.** Esa etapa junta evidencia que ya existe: «Support tickets, interviews, usage data, requests» (pedidos de soporte, entrevistas, datos de uso). Usa las entrevistas que alguien hizo; no las hace ([T-N14.3.3](#t-n14-3-3)).
- **Algo que Spec Kit prohíba hacer con un agente.** Ninguna fuente leída dice que un agente no pueda ayudar a preparar una entrevista o a ordenar sus notas. Lo que no aparece, en el núcleo ni en las extensiones incluidas, es una orden que hable con el usuario final.

**¿A quién le hace preguntas el agente cuando a la descripción le falta un dato?**

**Respuesta: a quien conduce la sesión, la persona que escribió la orden; y pocas: hasta tres marcas en `specify` y hasta cinco preguntas en `clarify`.**

Resuelve qué se puede esperar de las dos órdenes que preguntan. «Quien conduce» es, en esta guía, la persona del equipo que está en el teclado con su agente. En las plantillas de Spec Kit es «the user»: el bloque «User Input» de cada orden es el texto que esa persona escribió al invocarla.

- **`specify` pregunta lo mínimo.** Su plantilla fija un tope: «LIMIT: Maximum 3 [NEEDS CLARIFICATION] markers total». Una marca `[NEEDS CLARIFICATION]` es un lugar de la spec donde el agente deja escrita una pregunta en vez de suponer. Son tres como máximo, y sólo si no hay un valor razonable por defecto; lo demás lo supone.
- **`clarify` pregunta un poco más.** Se describe como una orden que busca lo que quedó sin precisar «by asking up to 5 highly targeted clarification questions». Las hace de a una («Present EXACTLY ONE question at a time») y sigue «After the user answers».
- **La spec se escribe para el negocio, no por el negocio.** La plantilla pide una spec «Written for business stakeholders, not developers» (escrita para los interesados del negocio, no para desarrolladores). Dice para quién se escribe; no dice que esas personas estén en la sesión.

Si quien conduce no sabe la respuesta, hay dos salidas: inventarla o ir a preguntarla. La segunda es relevar, hecho tarde. Ocho preguntas como mucho, entre las dos órdenes, no reemplazan una conversación con la persona de carga.

**Qué no es:**
- **Una entrevista del agente al usuario.** Las preguntas van a quien conduce, que es del equipo. La persona de carga del organismo no está en esa sesión.
- **Un relevamiento.** `clarify` precisa una spec que ya está escrita ([T-N8.2.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-3)). Si la necesidad está mal entendida, afina la spec equivocada.
- **Una garantía.** Lo que el agente supone queda en el apartado de supuestos. Es una lista de cosas que nadie preguntó; leerla es parte de revisar la spec ([T-N14.3.4](#t-n14-3-4)).

El artefacto que deja esta sección son las notas de un relevamiento: qué necesita quién, con sus datos de ejemplo. La pregunta siguiente las usa: cómo se escriben para que todo el equipo pueda decidir qué se hace con el pedido ([T-N14.3.2](#t-n14-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Ubica el relevamiento en el recorrido del problema a las tareas: antes de la primera orden del ciclo, y a cargo de una persona | C1: abajo |
| E2 | El alta del bacheo se releva con la persona de carga: qué es un bacheo para ella, qué datos anota y qué casos tienen que rechazarse | — |
| E1 · No aplica como escenario propio | El alta del tramo se releva igual; el capítulo sigue el bacheo, que es el pedido que entra con el trabajo ya en marcha | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), lo relevado termina en historias de usuario dentro de la lista priorizada, y de ahí baja a tareas (guía 3, [T-N7.3.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3)). En la línea C termina en un issue de entrada, y de ahí pasa a ser la frase de `/speckit.specify`. El trabajo de relevar es el mismo en las dos: cambia el recipiente.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo propio corrido: relevar es una conversación, y no se captura. Usa la cuenta de otro capítulo y un esquema ILUSTRATIVO.

**EJ-N14.1 (AC, corrido; ver [T-N14.1.1](#t-n14-1-1)).** De él se usan dos filas, y un renglón de su cuenta de los catálogos: cuántas veces aparecen «elicit» e «interview» en los archivos `.md` del repositorio de Spec Kit, y qué es cada aparición. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`. La orden, como está ahí (git 2.47.3 y bash 5.2.37; la cuenta es una búsqueda de texto y no pide instalar Spec Kit):

```bash
git clone --branch v1.4.9 https://github.com/github/spec-kit.git
./cuenta.sh spec-kit
```

El tramo que interesa. Las columnas son «archivos / líneas» en dos alcances: A, todos los archivos `.md` del repositorio menos `tests/`; B, el núcleo (`README.md`, `spec-driven.md`, `docs/`, `templates/` y las extensiones `github` y `git`).

```text
elicit           | 2 / 3        | 0 / 0       
interview        | 2 / 3        | 0 / 0       
```

**Lo que se ve.**
- **En el núcleo, cero.** Ni las plantillas ni la carpeta `docs/` nombran una entrevista ni un relevamiento.
- **En todos los archivos `.md`, tres líneas de cada palabra, y ninguna describe una entrevista del agente a un usuario.** «interview» está una vez en la etapa `research` de `assess`, como fuente de evidencia (la cita de la parte 2), y dos veces en un boletín, por una entrevista de prensa. «elicit» está en dos boletines del proyecto, que reseñan artículos de terceros.
- **Fuera de los `.md`, una extensión comunitaria.** La misma `SALIDA.md` cuenta los catálogos de extensiones. El comunitario (`extensions/catalog.community.json`) trae `grill`, «SpecKit Grill Me», que aparece por el término «elicit» y se describe así: «Exhaustively clarify specifications and optionally sync canonical domain knowledge» (aclarar las specs a fondo). Es comunitaria, con `verified: false`, y de ella se leyó sólo la entrada del catálogo, no su código: a quién le pregunta, esta guía no lo sabe.
- **Esas reseñas no coinciden entre sí.** Una resume un artículo que concluye que SDD deja «requirements elicitation outside its scope» (el relevamiento, fuera de su alcance); otra, uno que presenta a Spec Kit como herramienta de relevamiento. Son reseñas de un boletín, y esta guía no leyó los artículos: no se toman como fuente de ninguna de las dos cosas.

**Las notas de un relevamiento del bacheo (ILUSTRATIVO).** No salen de una reunión real: son un esquema, armado con los datos de la historia HC-5 del caso de estudio, para mostrar qué se lleva una persona del equipo de una conversación con la persona de carga, y a qué campo del issue va cada cosa. Carla es inventada.

| Lo que preguntó Carla | Lo que anotó | A qué campo del issue va |
| --- | --- | --- |
| ¿Qué es un bacheo para ustedes? | Un daño de pavimento que se registra sobre un tramo. No es una tarea de reparación | Problema |
| ¿Qué anotan de cada uno? | En qué tramo está, en qué kilómetro (la progresiva) y qué área tiene, en metros cuadrados | Casos de uso |
| ¿Me dan un caso real, con números inventados? | Tramo `RN99990020`, de 0 a 12,5 km: un bacheo en el km 3,25, de 1,80 m² | Criterios de aceptación |
| ¿Qué carga tendría que rechazar el sistema? | Un kilómetro fuera del tramo, como el 13; un área de cero; un tramo que no existe | Casos de uso y criterios |
| ¿Cómo queda un bacheo recién cargado? | Detectado. Marcarlo reparado es otra cosa, que se hace después | Criterios; lo de «reparado», a otro pedido |
| ¿Quién más lo mira? | Quien consulta lo ve y no lo cambia | Problema |

Ninguna de las seis respuestas la puede dar el agente, ni quien conduce si no habló antes con la persona de carga. La cuarta fila es la que más se pierde: los casos que tienen que fallar casi nunca vienen en el pedido, y hay que preguntarlos.

#### 5. Preguntas guía

- Vas a correr `/speckit.specify` con la frase «registrar bacheos». ¿Qué tres cosas de la tabla ILUSTRATIVO no podría saber el agente, y qué haría con cada una según su plantilla?
  *Pista:* el primer punto del primer bloque de la parte 2, y el primero del segundo bloque.
- Un compañero dice: «no hace falta reunirse con planeamiento; después corro `clarify` y listo». ¿A quién le va a preguntar `clarify`, cuántas veces, y sobre qué documento?
  *Pista:* el segundo bloque de la parte 2 y su segundo «qué no es».
- Te muestran una spec cuyo apartado de supuestos tiene doce renglones. ¿Qué te dice eso de cómo se relevó el pedido?
  *Pista:* el tercer «qué no es» del segundo bloque de la parte 2.
- ¿Por qué esta guía escribe «en las fuentes leídas no aparece» y no «nadie relevó con Spec Kit»?
  *Pista:* «La ausencia, con su búsqueda», en la parte 2.
- ¿Cuándo no aplica? Cuando quien pide y quien conduce son la misma persona y el pedido es suyo: un defecto que encontró quien desarrolla, o un cambio interno del código. Ahí no hay a quién ir a preguntarle.
  *Pista:* la definición de «quien conduce», en el segundo bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «El agente ya me preguntó todo lo que hacía falta» | «El agente me hizo cinco preguntas a mí; lo que yo no sabía lo fui a preguntar a planeamiento» |
| La frase para `specify` escrita de memoria, sin haber hablado con nadie | La frase escrita con las notas del relevamiento a la vista |
| Un pedido sin ningún caso que tenga que fallar | Los rechazos preguntados uno por uno: fuera del tramo, área de cero, tramo que no existe |
| «Nadie releva con Spec Kit» | «En lo que se leyó para esta guía no aparece; se buscó en la web y en el repositorio» |
| Aceptar el apartado de supuestos sin leerlo | Cada supuesto, confirmado con quien hizo el pedido o vuelto una pregunta |

**Antipatrones.** Usar `clarify` como si fuera la entrevista; contestarle al agente lo que «seguro» quiere el usuario; relevar con datos reales del organismo y pegarlos después en un issue; tomar la reseña de un boletín como si fuera el artículo.

**Puntos clave.**
- Spec Kit parte de una idea que alguien ya trae: relevar es anterior al ciclo y es de personas (Inf.).
- El agente pregunta a quien conduce: hasta tres marcas en `specify` y hasta cinco preguntas en `clarify`. Lo demás lo supone, y lo deja anotado.
- Un relevamiento con usuarios hecho con Spec Kit no aparece en las fuentes leídas. La búsqueda fue corta, y así se dice.
- Cómo se entrevista lo enseña la guía 3; esta sección dice dónde cae ese trabajo.

#### 7. Anexo

El relevamiento no tiene un archivo propio en esta guía. Lo que sigue es una guía de preguntas mínima (convención de la guía), con el campo del issue de entrada que completa cada una; la entrevista entera es de [T-N7.3.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2).

| Pregunta para quien necesita el sistema | Qué completa en el issue ([T-N14.3.2](#t-n14-3-2)) |
| --- | --- |
| ¿Qué no podés hacer hoy, o qué te sale mal? | Problema |
| ¿A quién más le pasa, y quién sólo lo mira? | Problema |
| Contame una vez concreta en que lo necesitaste | Casos de uso |
| ¿Qué datos anotás, y en qué unidad? | Casos de uso y criterios |
| Dame un ejemplo con números (inventados, si los reales no se pueden mostrar) | Criterios de aceptación |
| ¿Qué carga tendría que rechazar el sistema? | Casos de uso y criterios |
| ¿Qué no estás pidiendo? | Contexto |

**Lista de verificación.**
- [ ] Alguien del equipo habló con quien necesita el sistema antes de escribir el pedido.
- [ ] Las notas traen por lo menos un ejemplo con datos, y por lo menos un caso que tiene que fallar.
- [ ] Los datos de las notas son inventados o están autorizados: nada real del organismo pasa al issue.
- [ ] Quien va a conducir la sesión con el agente tiene las notas, o es quien relevó.
- [ ] Lo que nadie preguntó está anotado como pregunta, no como respuesta.

**Fuentes.** Consultadas el 9/12/2026; la fecha vale para todo el capítulo.
- Spec Kit, etiqueta `v1.4.9` (`SK`: https://github.com/github/spec-kit/tree/v1.4.9): `templates/commands/specify.md` (líneas 127 a 138, 163, 203 a 205 y 288), `templates/commands/clarify.md` (líneas 2, 141 y 170), `docs/guides/agentic-sdlc.md` (líneas 304 a 309) y `extensions/assess/commands/speckit.assess.research.md` (línea 49).
- J. Ullrich, M. Koch y A. Vogelsang, «From Requirements to Code: Understanding Developer Practices in LLM-Assisted Software Engineering», aceptado en la 33.ª IEEE RE (2025): https://arxiv.org/abs/2507.07548. Sólo el resumen.
- `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`: la cuenta de «elicit» e «interview», y la de los catálogos de extensiones.

<a id="t-n14-3-2"></a>
### T-N14.3.2 El issue de entrada

Paso: EQ-1 · Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: EJ-N14.3 (AC, texto: escrito y comprobado), EJ-N14.2 (Ext; ver [T-N14.2.1](#t-n14-2-1)), EJ-N14.7 (AC: se captura con la publicación)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué tres cosas tiene que decir un pedido para que el equipo pueda decidir qué hace con él; cómo un formulario consigue que lleguen siempre, y qué parte de eso GitHub hace cumplir y qué parte no; y cómo se marca que el pedido todavía no fue clasificado.

**Qué se necesita.** Saber qué es un issue y qué es un formulario de issue ([T-N14.2.1](#t-n14-2-1)), y traer las notas de un relevamiento ([T-N14.3.1](#t-n14-3-1)).

Un pedido que llega como «hay que poder cargar los bacheos» obliga a preguntar todo de nuevo, y cada persona del equipo entiende algo distinto. Esta sección le da forma al pedido: tres apartados, que son los mismos que usa el proyecto Spec Kit para recibir los suyos, escritos en un issue que nace sin clasificar. Es el primer paso del recorrido de la lámina, EQ-1, y su pregunta es: ¿qué problema hay, para quién, y cómo sabremos que está resuelto? El formulario de la guía, `requerimiento.yml`, se presenta entero en la parte 7. El pedido del alta de bacheo, bien escrito y mal escrito, está en la parte 4.

#### 2. Definición

**¿Qué tiene que decir un pedido para decidir qué se hace con él?**

**Respuesta: tres cosas: el problema y quién lo tiene, los casos de uso y los criterios de aceptación. Escritas en un issue, forman el issue de entrada.**

Resuelve que el equipo pueda decidir sin volver a preguntar. Con el problema se sabe si vale la pena; con los casos de uso, qué tamaño tiene; con los criterios, cuándo está terminado. El nombre «issue de entrada» es de esta guía (convención de la guía); los tres apartados salen de cómo el proyecto Spec Kit recibe sus propios pedidos. Su guía lo cuenta así: «Contributors can record early requirements in the same feature issue through its problem statement, use cases, and acceptance criteria, then clarify or revise the intent during discussion» (quienes contribuyen pueden dejar los primeros requerimientos en el mismo issue, con el planteo del problema, los casos de uso y los criterios de aceptación, y después aclarar o corregir la intención en la discusión).

Qué va en cada uno:
- **El problema.** Qué no se puede hacer hoy o qué sale mal, y a quién le pasa, por su rol.
- **Los casos de uso.** Las situaciones concretas: quién hace qué. También las que tienen que fallar.
- **Los criterios de aceptación.** Cómo se sabrá que está resuelto, con datos de ejemplo. Quien leyó la guía 3 los conoce con la forma «dado, cuando, entonces» ([T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)).

**Qué no es:**
- **La spec.** El issue de entrada dice qué se pide. La spec dice qué tiene que hacer el sistema, con la forma de `spec.md`, y vive en el repositorio ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). Tampoco tiene que volverse una: para un cambio acotado, la misma guía de Spec Kit dice que el issue puede alcanzar (la cita está en [T-N14.4.2](#t-n14-4-2)). Si un pedido lleva spec se decide al clasificarlo ([T-N14.4.1](#t-n14-4-1)).
- **La historia de usuario.** La historia es una frase con rol, acción y motivo ([T-N7.3.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3)). Si el equipo ya la tiene escrita, entra en el issue: la frase, en los casos de uso; sus criterios, en los criterios. El issue le suma el problema y el lugar donde se discute.
- **La solución.** El formulario de Spec Kit pide además «Proposed Solution», y la exige. El de esta guía no la tiene como campo (convención de la guía): cómo se resuelve se decide en el plan ([T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1)), y quien pide muchas veces no es quien diseña. Una idea de solución se puede anotar en «Contexto», como idea.

**¿Cómo se consigue que todo pedido llegue con esos tres apartados, lo escriba quien lo escriba?**

**Respuesta: con un formulario de issue propio del repositorio. El de esta guía es `requerimiento.yml`: tres áreas de texto, un desplegable y dos campos opcionales.**

Resuelve que la forma del pedido no dependa de la memoria de cada uno. Qué es un formulario de issue (un archivo de texto en formato YAML), dónde va y desde qué rama vale está en [T-N14.2.1](#t-n14-2-1); acá importa qué lleva adentro. Cada campo es un elemento de la lista `body`, y GitHub Docs lo define así: «Each form element is a set of key-value pairs that determine the type of the element, the properties of the element, and the constraints you want to apply to the element» (cada elemento es un conjunto de pares de clave y valor, que fijan su tipo, sus propiedades y las restricciones que se le quieren poner). Son cuatro claves por elemento; `type` y `attributes` son obligatorias, e `id` y `validations`, opcionales:

| Clave | Qué dice | En `requerimiento.yml` |
| --- | --- | --- |
| `type` | Qué clase de elemento es. Hay seis: `markdown`, `textarea`, `input`, `dropdown`, `checkboxes` y `upload` | Usa tres: `markdown` (un texto que se muestra y no se guarda), `textarea` (un área de varias líneas) y `dropdown` (un desplegable) |
| `id` | El nombre interno del campo: letras, números, `-` y `_`, sin repetir | `problema`, `casos-de-uso`, `criterios`, `clase`, `origen` y `contexto` |
| `attributes` | Lo que se ve: el rótulo (`label`), la ayuda (`description`), el texto de muestra (`placeholder`) y, en el desplegable, las opciones (`options`) | Cada ayuda es la pregunta que el campo responde |
| `validations` | Las restricciones. `required: true` impide enviar el formulario con el campo vacío | Los tres apartados y el desplegable |

Dos avisos, que cambian lo que se puede esperar del formulario:
- **`required` no vale en todos los repositorios.** GitHub Docs lo dice en la tabla de validaciones de los cuatro tipos leídos (`textarea`, `input`, `dropdown` y `checkboxes`): «Prevents form submission until element is completed. Only for public repositories» (impide enviar el formulario hasta completar el elemento; sólo en repositorios públicos). El Plan de Trabajo de la PPS propone que el repositorio «sea privado durante la práctica». Ahí el formulario muestra los campos y no impide enviarlos vacíos: que el pedido esté completo lo mira una persona, en la primera mirada ([T-N14.2.4](#t-n14-2-4)).
- **Está en vista previa, al 9/12/2026.** Vista previa (*public preview*) quiere decir que GitHub lo ofrece y avisa que puede cambiar. La página del esquema lo dice igual que la de los formularios: «GitHub's form schema is currently in public preview and subject to change». Las claves de esta sección son las de esa fecha.

**Qué no es:**
- **Una garantía de que el pedido sea bueno.** Un formulario completo puede no decir nada que se pueda comprobar. La parte 4 trae uno así.
- **La plantilla de la spec.** `spec-template.md` le da forma a `spec.md` y la completa el agente (guía 5). El formulario le da forma al pedido y lo completa una persona.
- **Un contrato con GitHub.** El formulario de esta guía no se probó en un repositorio: se escribió con las reglas de las dos páginas leídas. Si GitHub lo acepta tal cual: SIN VERIFICAR; se comprueba con la publicación (EJ-N14.7).

**¿Cómo se ve, en la lista de issues, que nadie decidió todavía qué es un pedido?**

**Respuesta: por la etiqueta con que nace: `needs-triage`. El issue de entrada nace sin clasificar, y lo que quien pide cree que es va aparte, como propuesta.**

Resuelve que escribir un pedido no sea decidir qué se hace con él. *Triage* es la primera mirada que alguien del equipo le da a cada issue nuevo ([T-N14.2.4](#t-n14-2-4)). El formulario le pone la etiqueta `needs-triage` (falta la primera mirada). La toma del de Spec Kit, que pone dos, `enhancement` y `needs-triage`, y cuya guía avisa lo que eso no dispara: «The resulting issue starts with `needs-triage`; filing it does not automatically launch an agent» (abrirlo no lanza ningún agente).

El campo «Clase de pedido (propuesta)» es convención de la guía. Ofrece las cuatro clases de [T-N14.4.1](#t-n14-4-1) (defecto, cambio chico, idea a evaluar y cambio de intención) y, primera, «No lo sé». Sirve para que quien clasifica sepa qué creía quien hizo el pedido, y nada más.

Para un pedido, este formulario es la única entrada de la guía (convención de la guía): no hay otro para los defectos. Quien cree que encontró un defecto elige esa clase y escribe en «Problema» qué pasó, qué esperaba y cómo se reproduce.

**Qué no es:**
- **La clasificación.** Qué clase de pedido es, y qué camino sigue, lo decide el equipo en el paso siguiente ([T-N14.4.1](#t-n14-4-1)).
- **El tipo del issue.** `feature`, `bug` y `task` son los tipos de GitHub ([T-N14.2.1](#t-n14-2-1)). El formulario de esta guía no fija ninguno: el tipo lo pone quien hace la primera mirada.
- **Una orden de trabajo.** Un issue con `needs-triage` no está aceptado ni asignado.

El artefacto que deja esta sección es un issue de entrada completo y sin clasificar. La pregunta siguiente lo usa cuando la idea es dudosa: si vale la pena especificarla ([T-N14.3.3](#t-n14-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Es el primer artefacto del recorrido: el problema del organismo, escrito de modo que el equipo pueda decidir | C1: abajo |
| E2 | El alta del bacheo entra como issue de entrada, con los cuatro criterios de su historia | — |
| E1 · No aplica como escenario propio | El alta del tramo entra igual; el capítulo muestra el bacheo | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), el issue puede ser toda la unidad de trabajo: la historia con sus criterios, que baja a tareas. En la línea C, el issue de entrada es lo que alguien va a leer antes de escribir la frase de `/speckit.specify`: sus criterios pasan a la spec, y desde ahí mandan.

#### 4. Ejemplos concretos

**EJ-N14.3 (AC, texto: escrito y comprobado).** Demuestra cómo queda el pedido del alta de bacheo con los campos de `requerimiento.yml`, y cómo llega el mismo pedido cuando nadie lo ordena. Precondiciones: Python 3 con PyYAML, sólo para la comprobación (la salida se obtuvo con Python 3.13.5 y PyYAML 6.0.2, el 9/12/2026); no hace falta una cuenta de GitHub. Resultado esperado: el pedido completo no tiene faltas, y al de una línea le faltan los cuatro campos obligatorios. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.3-Issue-De-Entrada/`, con su `SALIDA.md`. Los datos son ILUSTRATIVO: el tramo, la progresiva y el área son los del caso de estudio (historia HC-5); Carla y el número `#12` son inventados.

No es una captura de GitHub. Los apartados `### Rótulo` son la forma que eligió el ejemplo para escribir un pedido campo por campo. GitHub Docs dice que las respuestas del formulario «are converted to markdown and added to the body of an issue» (se convierten a Markdown y se agregan al cuerpo del issue), y no muestra cómo queda: eso se captura con la publicación.

El pedido completo, `issue-de-entrada.md`:

```markdown
# Alta de un bacheo sobre un tramo que ya existe

<!-- El pedido, escrito con los campos de requerimiento.yml: un apartado por campo, con su rótulo.
     Los datos son ILUSTRATIVOS: el conjunto de ejemplo del caso de estudio. Las personas son inventadas. -->

### Problema

La persona de carga tiene que registrar en el inventario los bacheos (daños de pavimento) de cada tramo. Hoy el sistema guarda los tramos, pero no tiene dónde anotar un bacheo: no queda registrado en qué tramo está, en qué progresiva ni qué área tiene. Quien consulta tampoco puede saber qué bacheos tiene un tramo.

### Casos de uso

1. La persona de carga registra un bacheo sobre un tramo que ya existe, con su progresiva (en km) y su área (en m²).
2. La persona de carga intenta registrar un bacheo con una progresiva que cae fuera del tramo, y el sistema lo rechaza.
3. La persona de carga intenta registrar un bacheo con un área de cero o negativa, y el sistema lo rechaza.
4. La persona de carga intenta registrar un bacheo sobre un tramo que no existe, y el sistema lo rechaza.

### Criterios de aceptación

- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

### Clase de pedido (propuesta)

Cambio de intención: algo nuevo, o un cambio de lo acordado

### De dónde sale

Lo necesita la persona de carga de planeamiento. Lo relevó Carla, del equipo, en la reunión de relevamiento con planeamiento. Es la historia HC-5 del caso de estudio.

### Contexto

Depende del alta de tramo (`#12`): el bacheo se cuelga de un tramo que ya existe. Queda afuera de este pedido corregir el área de un bacheo y marcarlo reparado: es otro pedido (la historia HC-6).
```

Los cuatro criterios son los de la historia HC-5 del caso, palabra por palabra. Es el issue `#15` de los esquemas de [U-N14.2](#u-n14-2).

La versión mala, `pedido-en-una-linea.md`:

```markdown
# Bacheos

Hay que poder cargar los bacheos.
```

Y un tercero, `pedido-vago.md`, que tiene todos los apartados:

```markdown
# Mejorar lo de los bacheos

<!-- Tiene todos los apartados y no dice nada que se pueda comprobar. -->

### Problema

Los bacheos no se manejan bien.

### Casos de uso

Cargar bacheos de manera cómoda.

### Criterios de aceptación

Que ande bien y sea rápido.

### Clase de pedido (propuesta)

No lo sé
```

La comprobación la hace `comprobar.py`, que mira dos cosas: el formulario, contra las reglas de las dos páginas de GitHub Docs, y el pedido, contra el formulario. Las órdenes, desde la carpeta del ejemplo:

```bash
python3 comprobar.py requerimiento.yml issue-de-entrada.md
python3 comprobar.py requerimiento.yml pedido-en-una-linea.md
python3 comprobar.py requerimiento.yml pedido-vago.md
```

El tramo de la salida que interesa, en su orden: la primera corrida entera y, de las otras dos, todo menos la parte A, que se repite igual y acá va como «[…]». Las líneas que empiezan con `###` no las escribe `comprobar.py`: son de la captura, que anota cada orden y su código de salida. La salida completa está en `SALIDA.md`.

```text
### $ python3 comprobar.py requerimiento.yml issue-de-entrada.md
formulario: requerimiento.yml   pedido: issue-de-entrada.md
A. El formulario
  OK     tiene la clave obligatoria «name»
  OK     tiene la clave obligatoria «description»
  OK     tiene la clave obligatoria «body»
  OK     todas sus claves son las ocho que nombra la página
  OK     7 elementos, 6 campos, 6 id distintos
  OK     campos obligatorios (4): Problema · Casos de uso · Criterios de aceptación · Clase de pedido (propuesta)
  AVISO  etiquetas que nombra: needs-triage. Que existan en el repositorio se mira a mano.
  AVISO  «required» sólo se hace cumplir en repositorios públicos (GitHub Docs).
B. El pedido, contra el formulario
  OK     título: «Alta de un bacheo sobre un tramo que ya existe» (10 palabras)
  OK     «Problema» (obligatorio): 55 palabras
  OK     «Casos de uso» (obligatorio): 87 palabras
  OK     «Criterios de aceptación» (obligatorio): 94 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 11 palabras
  OK     «De dónde sale» (opcional): 28 palabras
  OK     «Contexto» (opcional): 36 palabras
faltas: 0
### (salida: 0)
### $ python3 comprobar.py requerimiento.yml pedido-en-una-linea.md
formulario: requerimiento.yml   pedido: pedido-en-una-linea.md
[…]
B. El pedido, contra el formulario
  OK     título: «Bacheos» (1 palabras)
  FALTA  «Problema» (obligatorio): sin apartado o vacío
  FALTA  «Casos de uso» (obligatorio): sin apartado o vacío
  FALTA  «Criterios de aceptación» (obligatorio): sin apartado o vacío
  FALTA  «Clase de pedido (propuesta)» (obligatorio): sin apartado o vacío
  AVISO  «De dónde sale» (opcional): sin completar
  AVISO  «Contexto» (opcional): sin completar
faltas: 4
### (salida: 1)
### $ python3 comprobar.py requerimiento.yml pedido-vago.md
formulario: requerimiento.yml   pedido: pedido-vago.md
[…]
B. El pedido, contra el formulario
  OK     título: «Mejorar lo de los bacheos» (5 palabras)
  OK     «Problema» (obligatorio): 6 palabras
  OK     «Casos de uso» (obligatorio): 5 palabras
  OK     «Criterios de aceptación» (obligatorio): 6 palabras
  OK     «Clase de pedido (propuesta)» (obligatorio): 3 palabras
  AVISO  «De dónde sale» (opcional): sin completar
  AVISO  «Contexto» (opcional): sin completar
faltas: 0
### (salida: 0)
```

**Lo que se ve.**
- **La falla provocada.** El pedido de una línea da cuatro faltas, y la orden termina con código de salida 1. Es lo que el formulario evita en un repositorio público y lo que, en uno privado, tiene que ver quien hace la primera mirada.
- **El pedido vago pasa.** Tiene los cuatro apartados, con entre tres y seis palabras cada uno: «Que ande bien y sea rápido». La orden cuenta apartados y no lee lo que dicen. Que un criterio describa un caso que otra persona pueda mostrar lo juzga una persona, con la lista de la parte 7.
- **Lo que la orden no dice.** Que GitHub acepte el formulario, ni que la etiqueta exista en el repositorio. Las dos cosas quedan para la publicación.

**El archivo de apoyo.** `comprobar.py` no es parte de lo que el tema enseña: de él sale la salida de arriba, y está entero en la carpeta del ejemplo, `Ejemplos/08-SDD-En-Equipo/EJ-N14.3-Issue-De-Entrada/comprobar.py`. Su cabecera dice qué mira y qué no:

```python
#!/usr/bin/env python3
"""Comprueba un formulario de issue y un pedido escrito con sus campos.

Uso:  python3 comprobar.py requerimiento.yml pedido.md

Parte A: el formulario, contra las reglas que GitHub Docs da para los formularios de issue
         («Syntax for issue forms» y «Syntax for GitHub's form schema», consultadas el 2026-12-09).
Parte B: el pedido, contra el formulario: que cada campo obligatorio tenga su apartado, con texto.

No habla con GitHub: no dice si GitHub acepta el formulario ni cómo muestra el issue.
Sale con 0 si no falta nada y con 1 si falta algo.
"""
```

**EJ-N14.2 (Ext; ver [T-N14.2.1](#t-n14-2-1)).** De él se usa el cuerpo de `feature_request.yml`, el formulario con que Spec Kit recibe pedidos de funcionalidad. Dónde: https://github.com/github/spec-kit/blob/v1.4.9/.github/ISSUE_TEMPLATE/feature_request.yml (140 líneas). Tiene nueve campos, cuatro obligatorios:

| Campo de Spec Kit | Obligatorio | En `requerimiento.yml` |
| --- | --- | --- |
| Problem Statement | Sí | Problema |
| Proposed Solution | Sí | No es campo; va en «Contexto», como idea |
| Alternatives Considered | No | No está |
| Component (desplegable) | Sí | No está: el área se marca con una etiqueta, en la primera mirada |
| AI Agent (desplegable) | No | No está |
| Use Cases | No | Casos de uso, obligatorio |
| Acceptance Criteria | No | Criterios de aceptación, obligatorio |
| Additional Context | No | Contexto |
| AI Disclosure | Sí | No está |

La guía de Spec Kit resume su formulario en cinco cosas («the problem, proposed solution, alternatives, component, and use cases») y, al hablar de los requerimientos, nombra tres: el problema, los casos de uso y los criterios de aceptación. El formulario de esta guía se queda con esas tres y las hace obligatorias (convención de la guía).

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** De esta sección, la pantalla del formulario y el issue que resulta, con su etiqueta. Precondiciones: un repositorio en GitHub con `requerimiento.yml` en la rama por defecto y la etiqueta `needs-triage` creada. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.7-Recorrido-En-GitHub/`, A CONSTRUIR. Esta guía no escribe cómo se ve hasta tener la captura.

#### 5. Preguntas guía

- Te llega «Bacheos: hay que poder cargarlos». ¿Qué tres apartados le faltan, y con qué pregunta de un relevamiento se completa cada uno?
  *Pista:* el primer bloque de la parte 2, y el anexo de [T-N14.3.1](#t-n14-3-1).
- El repositorio del equipo es privado. Alguien abre un issue con el formulario y deja vacíos los criterios. ¿Lo impide GitHub? ¿Quién lo ve, y cuándo?
  *Pista:* el primer aviso del segundo bloque de la parte 2.
- Compará `pedido-vago.md` con `issue-de-entrada.md`. La orden da cero faltas en los dos. ¿Qué tiene cada criterio del segundo que no tiene ninguno del primero?
  *Pista:* «Lo que se ve», en la parte 4, y la lista de la parte 7.
- En el desplegable, quien hizo el pedido eligió «Defecto». ¿Queda decidido que es un defecto?
  *Pista:* el primer «qué no es» del tercer bloque de la parte 2.
- ¿Por qué el formulario de esta guía no tiene un campo «Solución propuesta», si el de Spec Kit lo exige?
  *Pista:* el tercer «qué no es» del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando todavía no hay nada que pedir, sólo una conversación abierta ([T-N14.2.1](#t-n14-2-1)). Un defecto sí entra por acá, porque el formulario es la única entrada para un pedido. Quien lo informa elige «Defecto» y pone en «Problema» lo que Spec Kit les pide a quienes informan uno, «observed and expected behavior and reproduction steps»: qué pasó, qué se esperaba y cómo se reproduce. Lo que cambia para un defecto es el camino que sigue después ([T-N14.4.2](#t-n14-4-2)).
  *Pista:* el desplegable de `requerimiento.yml`, en la parte 7.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía); los tres primeros salen de EJ-N14.3.

| Malo | Bueno |
| --- | --- |
| «Hay que poder cargar los bacheos» | El problema, con quién lo tiene: la persona de carga no tiene dónde anotar un bacheo |
| «Que ande bien y sea rápido» | «Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza» |
| Sólo el caso que anda | También los tres que tienen que fallar |
| «Agregar una tabla `bacheos` con una clave al tramo» en el problema | La idea de solución, si la hay, en «Contexto», como idea |
| El nombre y el teléfono de quien hizo el pedido | El rol: «la persona de carga de planeamiento» |
| El formulario copiado de Spec Kit, con sus nueve campos | Los campos que este equipo va a leer |
| Sacarle `needs-triage` al abrirlo, «porque es obvio» | Dejar que lo mire quien hace la primera mirada |

**Antipatrones.** Usar el issue de entrada como spec; pegar datos reales del organismo o un secreto; confiar en `required` en un repositorio privado; tomar la clase propuesta por la clasificación; sumar campos obligatorios hasta que nadie complete el formulario.

**Puntos clave.**
- Un pedido se puede decidir cuando dice el problema, los casos de uso y los criterios de aceptación.
- El formulario le da esa forma; en un repositorio privado no la hace cumplir, y la mira una persona.
- El issue de entrada nace sin clasificar, con `needs-triage`. Lo que cree quien pide es una propuesta.
- No es la spec ni tiene que volverse una.

#### 7. Anexo

La plantilla es un archivo de la guía: `Guias/08-SDD-En-Equipo/Plantillas/requerimiento.yml`, que en el repositorio del equipo va en `.github/ISSUE_TEMPLATE/`. Va entera, con un comentario sobre cada campo que dice la pregunta que responde.

```yaml
# requerimiento.yml · formulario de issue para un pedido nuevo
#
# Dónde va: .github/ISSUE_TEMPLATE/requerimiento.yml, en la rama por defecto del repositorio.
# Qué hace: le muestra a quien abre un issue los campos de abajo y le pone la etiqueta de entrada.
#
# Tres avisos (GitHub Docs, consultada el 2026-12-09):
#   1. Los formularios de issue están en vista previa pública y pueden cambiar.
#   2. La etiqueta needs-triage tiene que existir en el repositorio: si no existe, GitHub no la pone.
#   3. «required: true» sólo se hace cumplir en repositorios públicos. En uno privado, que el pedido
#      esté completo lo mira quien hace la primera mirada.
#
# Qué viene de dónde: las tres claves obligatorias (name, description, body) y la forma de cada
# campo son de GitHub; el contenido (problema, casos de uso, criterios) sigue al formulario con que
# el proyecto Spec Kit recibe sus pedidos; «Clase de pedido» y «De dónde sale» son convención de
# esta guía.

name: Requerimiento
description: "Un pedido nuevo: qué problema hay, para quién, y cómo sabremos que está resuelto."
labels: ["needs-triage"]
body:
  # Texto que se ve en el formulario y no se guarda en el issue.
  - type: markdown
    attributes:
      value: |
        Contá el **problema**, no la solución: cómo se resuelve se decide después, en la spec y en el plan.
        No pegues datos reales del organismo, datos personales ni contraseñas.

  # ¿Qué problema hay, y quién lo tiene?
  - type: textarea
    id: problema
    attributes:
      label: Problema
      description: "¿Qué no se puede hacer hoy, o qué sale mal? ¿A quién le pasa (por su rol, sin nombres)?"
      placeholder: "La persona de carga no puede…"
    validations:
      required: true

  # ¿En qué situaciones concretas se usaría?
  - type: textarea
    id: casos-de-uso
    attributes:
      label: Casos de uso
      description: "Una situación por línea: quién hace qué. Sumá las que tienen que fallar."
      placeholder: |
        1. La persona de carga registra…
        2. La persona de carga intenta… y el sistema lo rechaza.
    validations:
      required: true

  # ¿Cómo sabremos que está resuelto?
  - type: textarea
    id: criterios
    attributes:
      label: Criterios de aceptación
      description: "Con datos de ejemplo, de modo que otra persona pueda mostrarlos: dado…, cuando…, entonces…"
      placeholder: |
        - Dado…, cuando…, entonces…
    validations:
      required: true

  # ¿Qué clase de pedido cree que es quien lo escribe? No es la clasificación: esa la hace el equipo.
  - type: dropdown
    id: clase
    attributes:
      label: Clase de pedido (propuesta)
      description: "Lo que te parece a vos. El equipo lo clasifica después; si dudás, elegí la primera."
      options:
        - "No lo sé"
        - "Defecto: el sistema no hace lo que se acordó"
        - "Cambio chico: se entiende y se revisa sin más"
        - "Idea a evaluar: no está claro que valga la pena"
        - "Cambio de intención: algo nuevo, o un cambio de lo acordado"
    validations:
      required: true

  # ¿Quién lo pidió, y cómo se relevó?
  - type: textarea
    id: origen
    attributes:
      label: De dónde sale
      description: "Quién lo necesita (por su rol), quién habló con esa persona y cuándo. Si sale de una historia ya escrita, su id."

  # ¿Qué más ayuda a entenderlo?
  - type: textarea
    id: contexto
    attributes:
      label: Contexto
      description: "De qué depende, qué queda afuera del pedido, enlaces. Si tenés una idea de solución, va acá, como idea."
```

| Clave o campo | Pregunta que lo completa | De dónde sale |
| --- | --- | --- |
| `name`, `description`, `body` | ¿Cómo se llama el formulario, qué se lee al elegirlo y qué campos tiene? | Las tres claves obligatorias de GitHub ([T-N14.2.1](#t-n14-2-1)) |
| `labels` | ¿Con qué etiqueta nace? | Opcional de GitHub; el valor `needs-triage` sigue a Spec Kit |
| `title`, `type`, `assignees`, `projects` | — | Opcionales de GitHub que este formulario no usa: el título lo escribe quien pide; el tipo, quién lo tiene y el tablero se deciden después |
| «Problema» | ¿Qué no se puede hacer hoy, y a quién le pasa? | El contenido, de Spec Kit |
| «Casos de uso» | ¿En qué situaciones concretas se usaría, y cuáles tienen que fallar? | El contenido, de Spec Kit |
| «Criterios de aceptación» | ¿Cómo sabremos que está resuelto? | El contenido, de Spec Kit |
| «Clase de pedido (propuesta)» | ¿Qué cree quien pide que es? | Convención de la guía; las clases, de [T-N14.4.1](#t-n14-4-1) |
| «De dónde sale» | ¿Quién lo necesita, y quién habló con esa persona? | Convención de la guía ([T-N14.3.1](#t-n14-3-1)) |
| «Contexto» | ¿De qué depende y qué queda afuera? | El contenido, de Spec Kit («Additional Context») |

Del desplegable, GitHub Docs fija tres cosas que el archivo respeta: `label` y `options` son obligatorias; las opciones no pueden estar vacías ni repetirse («Cannot be empty and all choices must be distinct»); y, si se fija una opción por defecto con `default`, no puede haber una opción «None» ni «n/a». El archivo no fija ninguna por defecto.

**Lista de verificación** del issue de entrada. La usa quien lo escribe, y otra vez quien hace la primera mirada:
- [ ] El título dice el pedido en una línea que se entiende sin abrir el issue.
- [ ] El problema dice qué no se puede hacer y a quién le pasa, por su rol.
- [ ] Hay por lo menos un caso de uso que tiene que fallar.
- [ ] Cada criterio describe un caso que otra persona puede mostrar: con un dato, o con una situación sin dudas («un tramo que no existe»).
- [ ] No hay datos reales del organismo, datos personales ni secretos.
- [ ] La solución no está en el problema ni en los criterios.
- [ ] Tiene la etiqueta `needs-triage`, y nadie se la sacó antes de la primera mirada.
- [ ] «De dónde sale» dice quién relevó, o que el pedido es de quien lo escribe.

Antes de subir el formulario: la etiqueta `needs-triage` existe en el repositorio, y el archivo está en la rama por defecto, que es la rama principal del repositorio: `main`, en el caso ([T-N14.2.1](#t-n14-2-1)).

**Fuentes.**
- GitHub Docs (`D`: https://docs.github.com/en): «Syntax for issue forms», `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/syntax-for-issue-forms; «Syntax for GitHub's form schema», `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/syntax-for-githubs-form-schema (de `upload`, sólo el título).
- `SK`: `.github/ISSUE_TEMPLATE/feature_request.yml` (EJ-N14.2) y `docs/guides/agentic-sdlc.md`, líneas 61 a 83 y 199 a 201.
- `Ejemplos/08-SDD-En-Equipo/EJ-N14.3-Issue-De-Entrada/SALIDA.md`.
- El Plan de Trabajo de la PPS, por la propuesta de un repositorio privado durante la práctica.

<a id="t-n14-3-3"></a>
### T-N14.3.3 Evaluar antes de especificar: assess

Paso: EQ-3 (opcional) · Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: EJ-N14.4 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace la extensión `assess` de Spec Kit con una idea dudosa: sus cinco etapas, el archivo que deja cada una, los tres veredictos posibles y qué se hace con cada uno. Y qué no hace: no implementa, no arranca el ciclo y no decide por el equipo.

**Qué se necesita.** Un issue de entrada ([T-N14.3.2](#t-n14-3-2)) y un repositorio preparado con Spec Kit (guía 5, [T-N8.0.5](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-5)).

No todo pedido merece una spec. Algunos son ideas: suenan bien, y nadie sabe todavía si resuelven un problema real ni cuánto costaría no hacerlas. Escribirles una spec es gastar el trabajo de especificar, planificar y revisar en algo que quizá se descarte. Para ese caso Spec Kit trae `assess`, una extensión incluida y opcional que investiga la idea antes y termina en una palabra: `go`, `needs-clarification` o `kill`. Es el paso EQ-3 de la lámina, y es opcional: se usa cuando la clasificación dice «idea a evaluar» ([T-N14.4.1](#t-n14-4-1)). Esta sección la explica con su documentación, y la parte 4 muestra una corrida (EJ-N14.4).

#### 2. Definición

**¿Vale la pena escribir la spec de esta idea?**

**Respuesta: eso lo responde `assess`, la extensión incluida y opcional de Spec Kit que investiga una idea en cinco etapas (`intake`, `research`, `define`, `shape` y `decide`) y termina en un veredicto.**

Resuelve el costo de especificar lo que no se va a hacer. Su guía la presenta así: «Use this process to decide whether an idea deserves investment before committing to a solution» (para decidir si una idea merece inversión antes de comprometerse con una solución). Y la separa del ciclo de la guía 5 con dos preguntas: la evaluación responde «is this worth building?» (¿vale la pena construirlo?), y el ciclo, «how do we build it?» (¿cómo lo construimos?).

«Incluida» (*bundled*) quiere decir que viene con Spec Kit; «opcional» (*opt-in*), que no está activa hasta que alguien la instala en el repositorio, con una orden de terminal. Las cinco etapas no son órdenes de terminal: son órdenes del agente, que se dan de a una en su sesión, mirando lo que dejó la anterior. La guía lo dice así: «Invoke each `/speckit-assess-*` skill separately in your agent's chat, reviewing the artifact before moving on». En Spec Kit `v1.4.9`, la extensión es la versión 1.0.3.

Cada etapa deja un archivo en la carpeta de la idea, `.specify/assessments/<slug>/`. El *slug* es el nombre corto de la idea, en minúsculas y con guiones, que comparten las cinco órdenes. La tabla sale de la documentación de la extensión; las cinco etapas se corrieron una vez para esta guía, en EJ-N14.4 (parte 4).

| Etapa | Qué hace | Archivo |
| --- | --- | --- |
| `intake` | Recibe la idea como llega: un texto, una URL, un ticket o un puntero al código | `intake.md` |
| `research` | Junta evidencia a favor y en contra, con su fuente y su grado de confianza | `research.md` |
| `define` | Define el problema: a quién le pasa, metas, lo que no es meta, cómo se mide el éxito y cuánto cuesta no hacer nada | `problem.md` |
| `shape` | Compara dos o tres opciones a nivel de concepto, con su «apetito» (cuánto se está dispuesto a invertir) y sus contras, y recomienda una, o ninguna | `concept.md` |
| `decide` | Puntúa la idea contra criterios fijos y da el veredicto | `decision.md` |

El orden es el de la tabla, y no es rígido: `define` es la etapa mínima y puede correr sola; `shape` y `decide` piden que exista `problem.md`. La extensión se piensa como un embudo: «most ideas should be killed or parked before `shape`» (la mayoría de las ideas debería descartarse o quedar en espera antes de `shape`).

**Qué no es:**
- **Implementar.** «None of the assessment commands modify source code» (ninguna de sus órdenes toca el código). Tampoco diseña: la arquitectura y las tareas quedan «deliberately outside this process».
- **Un paso del ciclo.** No se mete en `/speckit.specify` ni arranca nada después: «Assessment is standalone: it does not automatically invoke SDD». Se entra a propósito.
- **`clarify`.** `clarify` precisa una spec que ya se decidió escribir ([T-N8.2.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-3)). `assess` pregunta si conviene escribirla.
- **Relevar.** La etapa `research` usa la evidencia que hay; no habla con quien necesita el sistema ([T-N14.3.1](#t-n14-3-1)).

**¿Con qué palabra termina una evaluación, y qué se hace con cada una?**

**Respuesta: con un veredicto, que es una de tres: `go` (adelante), `needs-clarification` (falta saber algo) o `kill` (no ahora).**

Resuelve que la evaluación termine en algo sobre lo que se puede actuar. La tabla es la de la guía de `assess`, adaptada. Las dos primeras columnas van traducidas. La tercera suma lo que dice la referencia de la extensión: en la fila `go`, la guía dice sólo «Decide whether to act; optionally hand a software idea to SDD» (decidir si se hace; si se quiere, pasarle la idea al ciclo), y la referencia agrega que el `go` trae un resumen que se le puede pasar a `/speckit.specify`; en la de `needs-clarification`, que después de repetir la etapa se corre `decide` otra vez.

| Veredicto | Qué quiere decir | Qué se hace |
| --- | --- | --- |
| `go` | El problema y la evidencia alcanzan, y hay un concepto recomendado | Decidir si se hace; si se hace, pasarle a `/speckit.specify` el resumen que deja `decision.md` |
| `needs-clarification` | Hay incógnitas puntuales que impiden una decisión defendible | Responder las preguntas que bloquean y repetir la etapa que `decision.md` nombra; después, `decide` otra vez |
| `kill` | No vale la pena seguir ahora | Conservar el motivo escrito |

Tres reglas de la etapa `decide`, que conviene conocer antes de leer un veredicto:
- **Puntúa seis criterios,** cada uno como `strong`, `adequate`, `weak` o `unknown` (fuerte, suficiente, débil o desconocido): si el problema es válido, qué tan fuerte es la evidencia, si el valor supera al costo de no hacer nada, si hay una opción factible, si encaja con las metas del proyecto y si los riesgos están entendidos.
- **Un `go` tiene piso.** Pide el problema y la evidencia en `adequate` o más, y un concepto recomendado: «If evidence is `weak`/`unknown`, the verdict is `needs-clarification`, not `go`».
- **Un `kill` no es un fracaso.** La documentación lo dice dos veces: «stopping is a successful outcome», y descartar una idea con su motivo escrito es «a successful outcome, not a failure».

**Dónde queda el veredicto, en un equipo (convención de la guía).** Los cinco archivos quedan en el repositorio de quien corrió la evaluación. Para que lo vea el equipo, el veredicto y su motivo se copian como comentario en el issue de entrada. El proyecto Spec Kit hace llegar el veredicto al mismo lugar, por otro medio: ahí la evaluación la corre un flujo automático de GitHub, no el agente local de una persona, y «The agent posts its evidence and a `go`, `needs-clarification`, or `kill` verdict to the issue» (el agente publica en el issue su evidencia y el veredicto). Copiarlo a mano es lo que esta guía pone por convención. Con `kill`, el issue se cierra como no planificado, con ese comentario ([T-N14.2.4](#t-n14-2-4)). Con `needs-clarification`, las preguntas que bloquean van al issue, para quien pueda responderlas. Si la carpeta `.specify/assessments/` se versiona es una decisión del equipo que las fuentes leídas no tratan.

**Qué no es:**
- **La decisión.** El veredicto lo da el agente; qué se hace con él lo decide una persona. En el proyecto Spec Kit: «maintainers decide whether to initiate assessment and how to act on its verdict. A `go` finding informs that planning decision; it does not automatically open a feature PR or start SDD» (los mantenedores deciden si se evalúa y qué se hace con el veredicto; un `go` informa esa decisión y no abre un PR ni arranca el ciclo). El PR (*pull request*) es la solicitud de integración que otro revisa antes de fusionar ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). Quién ocupa ese lugar en un equipo es de [T-N14.4.1](#t-n14-4-1).
- **Una nota para quien hizo el pedido.** Evalúa la idea, no a la persona ni la redacción del issue.
- **Definitivo.** Con `needs-clarification` se vuelve a la etapa nombrada y se decide de nuevo. Un `kill` dice «ahora», y su motivo queda para revisarlo después.

**¿Cómo se distingue, en una evaluación, lo que se sabe de lo que se supone?**

**Respuesta: por la marca de cada afirmación: en `research`, cada una lleva su fuente o queda rotulada como supuesto (`ASSUMPTION`), y siempre hay un apartado con la evidencia en contra.**

Resuelve el riesgo de una evaluación hecha por un agente: que arme un buen alegato a favor de lo que le pidieron. La orden lo ataja con tres reglas:
- **Cada afirmación, con su fuente.** «Every claim must carry a citation or be flagged as an assumption». Y para quien lee: «uncited assumptions are not established facts» (un supuesto sin cita no es un hecho).
- **La etapa discute la idea.** «This stage should challenge the idea, not just build a case for it». `research.md` trae siempre un apartado *Evidence Against the Idea* (evidencia en contra).
- **Lo que viene de la web no se obedece.** Se trata como dato no confiable. Sin una persona que autorice, una página de un sitio que no está en su lista no se abre, y queda anotado como `[UNVERIFIED — fetch skipped]`.

De ahí sale una consecuencia para leer cualquier evaluación. Si la sesión no tuvo acceso a la web y quien conduce no aportó datos, lo que queda en `research.md` son supuestos (Inf.). Lo que sigue ya no es inferencia: lo dice la referencia de la extensión. Saltearse la investigación no exime del piso, «skipping research does not waive the evidence requirement», y con evidencia débil o desconocida, o sin un concepto, no hay `go`: «weak or unknown evidence, or a missing concept, cannot justify `go`». Por eso la salida de una evaluación tiene que decir qué etapas se corrieron y con qué acceso a la web. Cómo se portó la extensión en ese caso lo muestra la corrida de la parte 4.

**Qué no es:**
- **Una investigación de mercado.** Es lo que un agente junta en una sesión, con las fuentes que tiene a mano.
- **Un lugar para datos reales.** Lo que se le da como evidencia queda escrito en `research.md`: valen las mismas reglas que para un issue.
- **Prueba de nada por sí sola.** Un `research.md` lleno de `ASSUMPTION` es una lista de preguntas, y así se lee.

El artefacto que deja esta sección es un veredicto con su motivo, anotado en el issue de entrada. La pregunta siguiente lo usa cuando es `go`, o cuando el pedido nunca fue dudoso: quién escribe la spec, y quién dice que dice lo que se pidió ([T-N14.3.4](#t-n14-3-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Pone una compuerta opcional entre el pedido y la spec: lo dudoso se investiga antes de entrar al ciclo | C1: abajo. C3: la idea del ejemplo cae fuera del compromiso (el alcance acordado de la práctica), y es parte de lo que la hace dudosa |
| E2 | La idea del ejemplo nace de los bacheos ya cargados: ordenar los tramos por los que tienen sin reparar | — |
| E1 · No aplica | El alta del tramo es parte del compromiso: no hay nada que evaluar | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1, `assess` existe sólo en la línea C: es una extensión de Spec Kit. En la línea tradicional (B), la misma pregunta se responde sin herramienta, al descubrir funcionalidades y al ordenar la lista (guía 3, [T-N7.3.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-2)). Que las dos respondan la misma pregunta es una inferencia de esta guía (Inf.).

#### 4. Ejemplos concretos

**EJ-N14.4 (AC, construido y corrido).** Demuestra la evaluación de una idea dudosa del caso, con sus cinco etapas y su veredicto. Precondiciones: una copia del repositorio de EJ-N8.5 (AC, guía 5), que ya está preparado con Spec Kit `v1.4.9`; el agente de código; la extensión instalada. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.4-Assess/`, con los cinco archivos, cada sesión del agente pasada a texto y `SALIDA.md`. **Entorno de la corrida:** 10/12/2026; Spec Kit `v1.4.9` con la extensión `assess` 1.0.3; Claude Code 2.1.310, modelo `claude-opus-5-5`, sin interfaz interactiva, una sesión por etapa; **sin acceso a la web**, porque la búsqueda y la descarga de páginas no estaban permitidas. Una corrida con un agente no es determinista: la misma consigna puede dar otro texto y otro veredicto.

**La idea (ILUSTRATIVO).** No sale de un pedido real: se inventó para el ejemplo.

> Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área de los bacheos sin reparar, y ordene qué tramo conviene reparar primero.

Es dudosa por dos motivos, que salen del Marco de referencia. Priorizar queda fuera de lo que el caso construye: el proyecto se acota a la red vial y el inventario ([Marco, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)). Y el usuario que la usaría, el analista de priorización, está previsto «sin funciones propias», y el compromiso no lo construye ([§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). No es un defecto ni un cambio chico, y nadie del organismo la pidió: es el tipo de pedido para el que existe `assess`.

**Las órdenes.** Son las de la guía de `assess`, con la idea del caso, y son las que se corrieron. La guía las escribe como las recibe GitHub Copilot en su modo por defecto, y avisa que con otro agente el prefijo puede cambiar: «other integrations may use a different prefix». La primera va en la terminal, en la raíz del repositorio, y lo único que hace es instalar la extensión:

```bash
specify extension add assess
```

Las otras cinco van en la sesión del agente, de a una, leyendo lo que dejó la anterior:

```text
/speckit-assess-intake "Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área de los bacheos sin reparar, y ordene qué tramo conviene reparar primero." slug=prioridad-de-reparacion
/speckit-assess-research slug=prioridad-de-reparacion
/speckit-assess-define slug=prioridad-de-reparacion
/speckit-assess-shape slug=prioridad-de-reparacion
/speckit-assess-decide slug=prioridad-de-reparacion
```

Según la documentación, al terminar hay cinco archivos en `.specify/assessments/prioridad-de-reparacion/`, y las órdenes no escriben fuera de esa carpeta: «Assessment commands write only within `.specify/assessments/<slug>/`; they do not edit source code». La corrida lo confirma: quedaron `intake.md`, `research.md`, `problem.md`, `concept.md` y `decision.md`, y `git status --short` muestra sólo `?? .specify/assessments/`.

**Qué dio la corrida.** Las tres cosas que conviene mirar salen de las reglas de la parte 2:
- **En `research.md`,** la confianza general es baja: 7 afirmaciones marcadas `ASSUMPTION`, 11 preguntas `NEEDS CLARIFICATION` y un apartado «Evidence Against the Idea». Lo que cita de fuera del repositorio (el índice PCI, la norma ASTM D6433, PAVER y HDM-4) lo nombra de memoria, y el agente lo dice: «no busqué ni abrí ninguna página web en esta sesión». Esas referencias no están comprobadas.
- **En `decision.md`,** «Evidence strength» está en `weak` y el veredicto es `needs-clarification`. Respeta el piso del `go`: «La idea no puede ser *go*: la evidencia es **débil** (regla dura del gate)». Tampoco da `kill`, porque nada muestra que la necesidad no exista.
- **La etapa que manda repetir** es `research`: hablar con quien lo pidió y observar cómo se prioriza hoy, y después actualizar `problem.md` y, si hace falta, `concept.md`.

Lo que esta corrida no prueba: que otra corrida dé lo mismo, ni qué traería `research` con acceso a la web. Las cinco salidas, enteras, están en la carpeta del ejemplo.

#### 5. Preguntas guía

- Llega la idea del puntaje de prioridad. Antes de correr nada: ¿qué evidencia tendría que existir para que la etapa `research` no quede hecha de supuestos, y quién del caso la podría dar?
  *Pista:* el tercer bloque de la parte 2, y la tabla de notas de [T-N14.3.1](#t-n14-3-1).
- Te pasan un `decision.md` con veredicto `go` y la fila «Evidence strength» en `weak`. ¿Qué regla de la extensión no se cumplió, y cuál era el veredicto que correspondía?
  *Pista:* la segunda de las tres reglas del segundo bloque de la parte 2.
- La evaluación dio `kill`. ¿Qué dos cosas se hacen en el issue de entrada, y por qué no alcanza con cerrarlo?
  *Pista:* «Dónde queda el veredicto, en un equipo», en la parte 2.
- La evaluación dio `go`. ¿Empieza sola la spec? ¿Quién decide que se escribe?
  *Pista:* el segundo «qué no es» del primer bloque y el primero del segundo.
- ¿Cuándo no aplica? Cuando el pedido no es dudoso. Un defecto y un cambio chico no pasan por acá ([T-N14.4.2](#t-n14-4-2)); una funcionalidad que el equipo ya se comprometió a hacer, como el alta del bacheo, tampoco. Evaluar todo es otra forma de no decidir.
  *Pista:* la fila E1 de la parte 3.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía), sobre las reglas de la extensión.

| Malo | Bueno |
| --- | --- |
| «`assess` dijo `go`: arranco la spec» | «Dio `go`; lo comenté en el issue, y quien decide dijo que entra» |
| Un `go` sobre un `research.md` sin una sola fuente | `needs-clarification`, con las preguntas que faltan y la etapa a repetir |
| Cerrar el issue sin decir por qué | `kill`, con su motivo copiado en el issue, cerrado como no planificado |
| Correr las cinco etapas de corrido, sin leer nada en el medio | Leer cada archivo antes de la etapa siguiente |
| Evaluar el alta del bacheo «por las dudas» | Evaluar sólo lo que la clasificación marcó como idea |
| «La evaluación investigó el mercado» | «Juntó lo que encontró en una sesión, sin acceso a la web; lo demás son supuestos» |

**Antipatrones.** Tomar el veredicto por la decisión; usar `assess` para no decirle que no a alguien; pegar datos reales del organismo como evidencia; volver a correr `decide` hasta que dé `go`; contar un `kill` como tiempo perdido.

**Puntos clave.**
- `assess` es incluida y opcional: se instala, se entra a propósito y no toca el código.
- Cinco etapas, un archivo cada una, y un veredicto: `go`, `needs-clarification` o `kill`.
- Un `go` pide evidencia suficiente; con evidencia débil corresponde `needs-clarification`.
- El veredicto lo da el agente; qué se hace con él lo decide una persona.

#### 7. Anexo

El artefacto de esta sección es `decision.md`. No es una plantilla de la guía: es la forma que la orden `decide` le manda escribir al agente. Se copia de la orden, en `v1.4.9`; `__SPECKIT_COMMAND_SPECIFY__` es el lugar donde Spec Kit pone el nombre de la orden según el agente.

```markdown
# Decision: <short title>

- **Slug**: <ASSESS_SLUG>
- **Decided**: <ISO 8601 date>
- **Verdict**: go | needs-clarification | kill
- **Artifacts reviewed**: intake.md? | research.md? | problem.md | concept.md?

## Scorecard

| Criterion | Rating | Justification |
|-----------|--------|---------------|
| Problem validity | strong/adequate/weak/unknown | … |
| Evidence strength | … | … |
| Value vs. inaction | … | … |
| Feasibility / appetite | … | … |
| Strategic fit | … | … |
| Risk posture | … | … |

## Verdict & Rationale

<The call and why, in a short paragraph. Reference the scorecard.>

## If needs-clarification

- **Blocking questions**: [NEEDS CLARIFICATION: …]
- **Revisit stage**: intake | research | define | shape

## If go — Handoff to `__SPECKIT_COMMAND_SPECIFY__`

- **Problem**: <one-line problem statement>
- **Chosen approach**: <recommended concept option>
- **In scope / out of scope**: <summary>
- **Success metrics**: <summary>
- **Carried-forward open questions**: <list>
```

| Parte de `decision.md` | Pregunta que la completa |
| --- | --- |
| Verdict | ¿Se sigue, falta saber algo o no se hace ahora? |
| Artifacts reviewed | ¿Qué etapas se corrieron de verdad? |
| Scorecard | ¿Qué tan firme es cada uno de los seis criterios, y por qué? |
| Verdict & Rationale | ¿Por qué ese veredicto, dicho de modo que se entienda dentro de unos meses? |
| If needs-clarification | ¿Qué preguntas bloquean, y qué etapa hay que repetir? |
| If go — Handoff | ¿Qué se le pasa a `/speckit.specify`: el problema, la opción elegida, lo que entra y lo que no, cómo se mide, y lo que sigue abierto? |

**Lista de verificación** para leer una evaluación ajena:
- [ ] `decision.md` dice qué archivos se revisaron, y están en la carpeta.
- [ ] En `research.md`, cada afirmación tiene fuente o dice `ASSUMPTION`, y hay evidencia en contra.
- [ ] Ningún puntaje `unknown` quedó sin explicar.
- [ ] Si el veredicto es `go`, la evidencia está en `adequate` o más y hay una opción recomendada.
- [ ] Si es `needs-clarification`, nombra las preguntas y la etapa a repetir.
- [ ] Si es `kill`, el motivo se entiende sin haber estado en la sesión.
- [ ] El veredicto y su motivo están comentados en el issue de entrada.
- [ ] Una persona, y no el veredicto, decidió qué se hace.

**Fuentes.**
- `SK`: `docs/guides/assessment.md` (entera); `docs/reference/agentic-assessment.md` (entera); `extensions/assess/README.md` (entero), `extension.yml` y, de sus órdenes, `speckit.assess.decide.md` (líneas 28 a 97) y `speckit.assess.research.md` (líneas 1 a 20 y 35 a 75); `docs/guides/agentic-sdlc.md` (líneas 66 a 78).
- [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores), por el alcance del caso.

<a id="t-n14-3-4"></a>
### T-N14.3.4 Quién escribe y quién valida la spec

Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Que en lo leído de Spec Kit `v1.4.9` no aparece quién escribe la spec ni quién la da por buena; qué tres arreglos cuentan las fuentes leídas, con el peso de cada una, y qué opinión hay en contra de uno; y qué tiene que mirar quien valida una spec que escribió otro con su agente.

**Qué se necesita.** Haber escrito una spec con `/speckit.specify` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) y tener un issue de entrada ([T-N14.3.2](#t-n14-3-2)).

Cuando trabaja una sola persona, quien hizo el pedido, quien escribió la spec y quien la aprobó son la misma. En un equipo se separan, y aparece una pregunta que la guía 5 no tenía que hacerse: quién dice que la spec dice lo que se pidió. En lo leído de Spec Kit `v1.4.9`, la respuesta no aparece. Las fuentes leídas cuentan tres maneras de resolverlo, y ninguna las compara ni mide cuál anda mejor. Esta sección las pone lado a lado, dice de dónde sale cada una y cuánto pesa, y separa dos trabajos que se suelen mezclar: escribir la spec y validarla.

#### 2. Definición

**¿Quién firma que la spec dice lo que se pidió?**

**Respuesta: en lo leído de Spec Kit `v1.4.9` no aparece. Validar la spec, que es comprobar que dice lo que se pidió antes de planificar, lo hace una persona que el equipo tiene que nombrar; las fuentes leídas cuentan tres arreglos y no eligen uno.**

Resuelve un hueco que no se ve hasta que hay dos personas. Lo que Spec Kit sí trae, alrededor de esa pregunta, son cuatro cosas:
- **Para quién se escribe.** La spec va «Written for business stakeholders, not developers». No dice que esas personas la escriban ni que la aprueben.
- **Una validación que hace el agente.** Después de escribir la spec, la orden `specify` le manda revisarla contra una lista («Specification Quality Validation»), corregirla y volver a revisar, hasta tres veces. Es el agente revisando su propio texto: mira que no queden marcas, que los requisitos se puedan probar y que no haya detalles de implementación. No puede mirar si eso era lo que se pidió.
- **Roles sueltos, sin reparto.** En el núcleo de `v1.4.9`, «product owner» no aparece, y «product manager» aparece dos veces: en un pedido de ejemplo, y en una frase del texto de presentación, «When a product manager updates acceptance criteria, implementation plans automatically flag affected technical decisions», que da por hecho que alguien de producto toca los criterios y no dice quién escribe ni quién firma. De `assess`, su documentación dice que la puede usar cualquiera: «a founder, PM, BA, engineer, or designer» (quien funda el proyecto, una persona de producto, un analista de negocio, que es lo que abrevia BA, alguien de ingeniería o de diseño).
- **Una compuerta, sin el nombre de quien la pasa.** El flujo automático incluido, `speckit`, se detiene después de escribir la spec: corre «with review gates after specification and planning» (con compuertas de revisión después de la spec y del plan). El mensaje de la primera es «Review the generated spec before planning», y el veredicto se lo pide a quien tiene la terminal, o queda en pausa hasta que alguien lo dé. Qué persona del equipo tiene que ser, no lo dice. El flujo es de la guía 5 ([T-N8.0.6](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-6)).

**La ausencia, con su búsqueda.** Se buscó el 9/12/2026 en el núcleo de Spec Kit `v1.4.9` (`README.md`, `spec-driven.md`, `templates/`, `docs/quickstart.md` y `docs/overview/`), sin distinguir mayúsculas, con los términos «product manager», «product owner», «business analyst», «who writes», «sign-off» y «approve». Además de las dos líneas de «product manager», dio doce líneas con «approve», en seis archivos, y ninguna trata de aprobar una spec: son de catálogos de componentes, de pruebas y de un plan de correcciones que aprueba quien usa la herramienta, y de un ajuste del editor. Los otros cuatro términos dieron cero. La búsqueda se amplió después a toda la carpeta `docs/`, con esos seis términos y dos más, «owner» y «review the spec». «Owner» dio 48 líneas: hablan del dueño de un archivo, de un repositorio o de un contrato entre componentes («One side owns the authoritative contract; the other consumes it»), y ninguna, del dueño de una spec. «Approve» dio 59. La mayoría trata de catálogos y publicaciones, de permisos de las herramientas y de contratos. Las que tocan la spec son dos grupos: las compuertas del flujo automático, que son las del punto de arriba, y una línea de la orden `/speckit.checklist`, que deja sus listas a cargo de quien revisa («reviewer-owned») y no dice quién es. «Review the spec» dio una, el mensaje de una compuerta de ejemplo. En los dos alcances no aparece quién escribe la spec ni quién la aprueba. No se buscó en las extensiones, incluidas o comunitarias, ni fuera del repositorio.

**Qué no es:**
- **La lista que el agente se revisa a sí mismo.** Arriba. Sirve, y no reemplaza a una persona que sepa qué se pidió.
- **La revisión del PR.** Esa mira el cambio entero antes de fusionar, y la hace quien no lo escribió ([T-N14.6.3](#t-n14-6-3)). Validar la spec es anterior: se hace antes de planificar, cuando corregir todavía es barato.
- **La revisión y la firma del final del ciclo.** Esas miran lo construido contra la spec (guía 5, [T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)). Si la spec ya estaba mal, el código puede cumplirla y no servir.

**¿Quién responde por que la spec exista, y por que siga diciendo la verdad?**

**Respuesta: el dueño de la spec. Quién ocupa ese lugar cambia según la fuente: alguien de producto, un desarrollador, o varios roles que la escriben juntos.**

Resuelve que cada spec tenga a quién preguntarle. «Dueño de la spec» es el término de esta guía para esa persona (lo presenta [U-N14.1](#u-n14-1), en «Cómo se lee», y [T-N14.5.1](#t-n14-5-1) lo usa para repartir). Los tres arreglos, con lo que dice cada fuente y cuánto pesa:

| Arreglo | Quién escribe | Quién valida | La fuente, y su límite |
| --- | --- | --- | --- |
| **Producto es dueño** | Desarrollo y producto, juntos, desde el comienzo | Producto, que queda como dueño de la spec («owners of the spec»); la fuente no separa un paso de validación | Una empresa contando su experiencia. Es además el proveedor, no da cifras, y se leyó en parte |
| **Un desarrollador es dueño** | Ese desarrollador, que también mantiene `spec.md` | El equipo, en una reunión de revisión de la spec o por comentarios escritos | Material de formación del proveedor; sus ejemplos son hipotéticos |
| **Entre varios** | Según el patrón: una persona de desarrollo como escriba, cada rol por turno, o todos en una misma sesión | Cada rol, sobre su parte | Un libro de practicante en edición anticipada; se leyó sólo el resumen de su capítulo |

- **Producto es dueño.** Microsoft cuenta que en su área interna de tecnología «our developers and PMs begin by creating specifications that capture business goals, user requirements, edge cases, and acceptance tests» (PM es *product manager*, la persona responsable del producto), y que «PMs become the owners of the spec» (pasan a ser los dueños de la spec). La spec es ahí «co-authored by various stakeholders» (la escriben entre varios interesados). El artículo nombra la herramienta: «Our teams use GitHub Spec Kit to support the process». Rótulo: proveedor.
- **Un desarrollador es dueño.** El curso de Microsoft Learn sobre Spec Kit propone: «One developer owns the spec and is responsible for keeping it accurate. Multiple developers might implement different aspects, but ownership prevents diffusion of responsibility» (un desarrollador es dueño de la spec y responde por que sea exacta; otros pueden implementar partes, y que haya un dueño evita que la responsabilidad se diluya). Para validar, propone una reunión: «Host a specification review meeting where team members discuss requirements, ask clarifying questions, and identify potential issues» (armar una reunión de revisión de la spec, donde el equipo discute los requerimientos, pregunta lo que no está claro y detecta problemas posibles). Si lo que choca son requerimientos, dice que eso lo decide producto. Rótulo: proveedor.
- **Entre varios.** El resumen del capítulo nombra cuatro patrones que sus autores observaron: «engineer as scribe, passing the baton from one role to the next, mob authoring the specification», y un cuarto, en el que cada rol deja escrito su contexto permanente para que el agente lo use cuando esa persona no está. De los tres primeros dice el costo: el escriba puede torcer la intención y volverse un cuello de botella; pasar la spec de rol en rol arma colas y «miniature waterfall cycles» (cascadas en miniatura); escribirla todos juntos pide que todos estén a la vez. Rótulo: sólo el resumen.

**Una opinión en contra del primer arreglo.** Un analista que escribe sobre Scrum sostiene lo contrario de la primera fila: «Team members should be responsible for specifying, planning, and building with their AI. I've seen teams that expect their product managers/owners to write specs, but to me that makes very little sense» (quienes construyen deberían especificar, planificar y construir con su IA; esperar que la spec la escriba producto le parece que tiene muy poco sentido). Para él, producto da la dirección y el contexto, y no escribe specs. Es una opinión, sin datos de un equipo, y el artículo no nombra Spec Kit. Lo que el mismo artículo dice sobre Scrum está en [T-N14.1.3](#t-n14-1-3).

Ninguna de las fuentes compara su arreglo con los otros, ni mide nada. Elegir uno es una decisión del equipo. Lo que las tres tienen en común es poco, y útil: la spec tiene a alguien que responde por ella, y quien hizo el pedido, o quien habla por quien hizo el pedido, la ve antes de que se construya.

**Qué no es:**
- **El dueño del código.** Quién tiene que revisar los cambios de cada carpeta lo dice otro archivo, `CODEOWNERS` ([T-N14.6.4](#t-n14-6-4)).
- **El único que escribe.** En los tres arreglos escribe más de una persona, o una persona con su agente.
- **Una regla de Spec Kit.** Los tres arreglos salen de una empresa, de un curso y de un libro.

**¿Qué mira quien da por buena una spec que escribió otro con su agente?**

**Respuesta: la spec contra el pedido: que cada criterio del issue de entrada esté en la spec, que la spec no pida nada que nadie pidió, y que cada supuesto del agente esté confirmado o vuelto pregunta (convención de la guía).**

Resuelve qué quiere decir «validar» cuando el texto es largo y lo escribió un agente. Sale de juntar dos cosas que ya están en este capítulo: el issue de entrada trae los criterios con datos ([T-N14.3.2](#t-n14-3-2)), y `specify` completa con suposiciones lo que no le dijeron y las deja anotadas ([T-N14.3.1](#t-n14-3-1)). Quien valida no relee la spec entera buscando errores de redacción; cruza tres listas:
- los criterios del issue, uno por uno, contra los de la spec;
- lo que la spec agregó y el issue no pedía;
- el apartado de supuestos y las marcas `[NEEDS CLARIFICATION]` que queden.

Dónde queda escrito (convención de la guía): en un comentario en el issue de entrada, de quien hizo el pedido o de quien relevó, que dice que la spec dice lo pedido o qué le falta. Cómo viaja la spec en su rama y en su PR es de [U-N14.5](#u-n14-5) y [U-N14.6](#u-n14-6).

**Qué no es:**
- **Aprobar el plan.** El plan dice cómo se construye; lo revisa quien conoce la arquitectura ([T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1)).
- **Corregir la spec a mano en el momento.** Si falta algo, vuelve a quien la escribió, que la corrige con su agente y deja el cambio a la vista.
- **Un trámite.** Si quien valida es quien escribió, no hay validación: en la sesión de `specify` ya contestó lo que sabía.

El artefacto que deja esta sección es una spec con dueño y con la conformidad escrita de quien hizo el pedido. La pregunta siguiente lo usa cuando el pedido llega con el trabajo en marcha: qué clase de pedido es, y qué camino le toca ([T-N14.4.1](#t-n14-4-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Nombra dos lugares que el recorrido necesita y que ninguna herramienta llena: el dueño de la spec y quien la valida | C1: abajo |
| E2 | La spec del alta del bacheo la escribe su dueño con su agente; la valida quien relevó el pedido con la persona de carga | — |
| E1 · No aplica como escenario propio | Vale igual para el alta del tramo; el capítulo sigue el bacheo | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), lo que se acuerda con quien hizo el pedido es la historia con sus criterios, que son pocas líneas escritas por personas ([T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)). En la línea C se valida `spec.md`, que es más larga y la escribió un agente: hay más para leer, y una parte son supuestos que nadie dijo.

En el caso, los roles de un equipo de producto no están todos. Los practicantes son quienes desarrollan, y no hay una persona de producto: lo más cercano son los tutores, que aprueban la lista de lo que se construye ([Marco, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). De los tres arreglos, el que se puede armar con esas personas es el segundo: un practicante es dueño de cada spec. Quién valida, en ese equipo, es una inferencia de esta guía (Inf.): el compañero que relevó el pedido, y los tutores cuando lo que cambia es el alcance.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido: lo que enseña es un reparto de trabajo entre personas, y las fuentes que lo cuentan no publican sus specs ni sus revisiones. Lo que sigue es un esquema.

**Los tres arreglos, sobre el alta del bacheo (ILUSTRATIVO).** No sale de un equipo real: aplica la tabla de la parte 2 al issue `#15` de [T-N14.3.2](#t-n14-3-2), con las personas inventadas del capítulo anterior, para ver qué cambia. «Producto» no existe en el equipo del caso: la primera fila muestra cómo sería si existiera.

| Arreglo | Quién corre `/speckit.specify` | Quién valida, y cómo | Qué puede salir mal |
| --- | --- | --- | --- |
| Producto es dueño | La persona de producto, con Bruno al lado | La misma persona de producto, que habló con planeamiento | Que nadie de desarrollo lea la spec hasta el plan |
| Un desarrollador es dueño | Bruno, con su agente y las notas de Carla | Carla, que relevó: cruza los cuatro criterios de `#15` con la spec y comenta en el issue | Que Bruno responda de memoria las preguntas del agente y Carla no mire los supuestos |
| Entre varios | Bruno, como escriba, con Carla presente | Carla, en la misma sesión | Que la sesión no se pueda armar, o que salga una sola spec por reunión |

**Lo que se ve.**
- **En los tres, quien valida habló con quien necesita el sistema,** o habla por esa persona. Es lo que los vuelve una validación y no una segunda lectura.
- **La segunda fila es la que usa el resto de la guía.** Coincide con la convención de [T-N14.5.1](#t-n14-5-1), una spec con un dueño y su agente, y con lo que se puede armar en el caso.
- **La última columna no está medida.** Son los costos que nombran las fuentes, puestos sobre el caso.

**Qué cruza Carla (ILUSTRATIVO).** Los cuatro criterios del issue `#15`, contra lo que tendría que encontrar en la spec. La spec del bacheo no se escribió para esta guía: la columna de la derecha dice qué buscar, no qué hay.

| Criterio del issue | Qué busca en la spec |
| --- | --- |
| Un bacheo en el km 3,25 con 1,80 m², en `RN99990020`, queda detectado | Un escenario de aceptación con esos mismos datos |
| Una progresiva fuera del tramo, como el km 13, se rechaza y dice entre cuáles tiene que estar | El rechazo y el mensaje; que no se haya vuelto «se ajusta al borde del tramo» |
| Un área de cero o negativa se rechaza | Que el límite sea «mayor que cero», y no un mínimo que nadie pidió |
| Un tramo que no existe se rechaza | El rechazo |
| (nada) | Lo que la spec agregó: por ejemplo, editar o borrar un bacheo, que `#15` deja afuera |

#### 5. Preguntas guía

- En tu equipo, ¿quién habló con la persona que pidió el alta del bacheo? ¿Es la misma persona que va a correr `/speckit.specify`? Si no lo es, ¿cómo le llegan las notas?
  *Pista:* el tercer bloque de la parte 2 y la segunda fila del esquema de la parte 4.
- Te dicen: «la spec ya está validada, el agente le pasó la lista de calidad y dio todo bien». ¿Qué comprobó esa lista y qué no pudo comprobar?
  *Pista:* el segundo punto del primer bloque de la parte 2.
- De las tres fuentes de la tabla de arreglos, ¿cuál mide algo? ¿Qué rótulo lleva cada una, y qué te dice eso sobre cuánto apoyarte en ella?
  *Pista:* la última columna de la tabla del segundo bloque, y el párrafo que la sigue.
- Carla encuentra en la spec un requisito para borrar bacheos, que el issue dejaba afuera. ¿Lo saca ella? ¿Qué hace?
  *Pista:* el segundo «qué no es» del tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando no hay spec: un defecto o un cambio chico van de su issue a su PR ([T-N14.4.2](#t-n14-4-2)), y lo que se revisa es el cambio. Y cuando quien pide, quien escribe y quien valida son la misma persona: ahí lo que queda es la revisión del PR por otro.
  *Pista:* el tercer «qué no es» del tercer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «La spec la aprobó el agente» | «La lista del agente pasó; Carla la cruzó con el issue y comentó que está conforme» |
| «En Spec Kit la spec la escribe producto» | «En lo leído de Spec Kit no aparece quién; una empresa cuenta que en un equipo suyo es producto» |
| Una spec sin nombre de dueño | El dueño, a la vista en el issue |
| Validar leyendo si «está bien escrita» | Cruzar los criterios, lo agregado y los supuestos |
| Quien valida es quien escribió | Quien valida habló con quien hizo el pedido, o habla por esa persona |
| Corregir la spec en silencio | Devolverla con un comentario, y que la corrija su dueño |

**Antipatrones.** Dar por validada una spec porque pasó la lista del agente; presentar como regla de la herramienta lo que cuenta un proveedor; nombrar dueño «al equipo»; validar después de que el código esté escrito; dejar sin leer el apartado de supuestos.

**Puntos clave.**
- En lo leído de Spec Kit `v1.4.9` no aparece quién escribe la spec ni quién la valida: lo nombra el equipo.
- Las fuentes leídas cuentan tres arreglos (producto como dueño, un desarrollador como dueño, la escritura entre varios), sin compararlos ni medirlos. Dos son del proveedor, que es Microsoft, y de la tercera se leyó sólo el resumen. Un analista opina en contra del primero.
- Escribir y validar son dos trabajos. Valida quien habló con quien hizo el pedido.
- Validar es cruzar la spec con el issue de entrada: criterios, agregados y supuestos (convención de la guía).

#### 7. Anexo

La validación no tiene un archivo propio en esta guía. Va como tabla, con la pregunta de cada renglón (convención de la guía); es lo que quien valida deja escrito en el issue de entrada.

| Renglón del comentario | Pregunta que lo completa |
| --- | --- |
| Spec | ¿Qué carpeta de `specs/` se validó, y en qué rama? |
| Dueño | ¿Quién responde por esa spec? |
| Criterios del issue | ¿Está cada uno en la spec, con sus datos? ¿Cuál falta o cambió? |
| Agregados | ¿Qué pide la spec que el issue no pedía? ¿Se queda o se saca? |
| Supuestos | ¿Cuáles se confirmaron con quien hizo el pedido, y cuáles quedan como pregunta? |
| Marcas | ¿Queda alguna `[NEEDS CLARIFICATION]`? |
| Conformidad | ¿Dice lo que se pidió: sí, o qué falta? |
| Quién valida | ¿Quién firma, y con quién habló? |

**Lista de verificación.**
- [ ] La spec tiene un dueño con nombre, y el issue lo dice.
- [ ] Quien valida no es quien corrió `/speckit.specify`.
- [ ] Quien valida habló con quien hizo el pedido, o tiene las notas del relevamiento.
- [ ] Cada criterio del issue de entrada está en la spec, con los mismos datos.
- [ ] Lo que la spec agregó está aceptado por escrito o sacado.
- [ ] Cada supuesto del agente está confirmado o vuelto pregunta.
- [ ] La conformidad está en el issue antes de correr `/speckit.plan`.

**Fuentes.**
- `SK`: `templates/commands/specify.md` (líneas 150 a 200 y 288), `spec-driven.md` (línea 23), `docs/quickstart.md` (línea 92) y `extensions/assess/README.md` (línea 128). Por la compuerta y la búsqueda ampliada: `docs/workflows/overview.md` (líneas 27 a 29), `workflows/speckit/workflow.yml` (líneas 50 a 55), `docs/workflow-steps/types.md` (líneas 469 a 472), `docs/how-to/contract-driven-development.md` (líneas 53 a 58) y `docs/reference/agentic-sdd.md` (línea 91).
- The Official Microsoft Blog, «Microsoft completes GitHub acquisition», 26/10/2018, por el rótulo «proveedor»: https://blogs.microsoft.com/blog/2018/10/26/microsoft-completes-github-acquisition/
- Microsoft Learn, «Scale spec-driven development for team collaboration», unidad 10 del curso de Spec Kit (proveedor): https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration
- Microsoft Inside Track, «Engineering the Frontier Firm: Sharing our AI-native approach to software development», 3/9/2026 (proveedor; leída en parte): https://www.microsoft.com/insidetrack/blog/engineering-the-frontier-firm-sharing-our-ai-native-approach-to-software-development
- H. Krishnan, *Spec-Driven Development*, Manning, edición anticipada, capítulo 4, vista previa (sólo el resumen): https://www.manning.com/preview/spec-driven-development/chapter-4
- Y. Yeret, «Is Spec-Driven Development a Step Forward or Back for Product Development?», Scrum.org, 9/6/2026 (analista; opinión): https://www.scrum.org/resources/blog/spec-driven-development-step-forward-or-back-product-development
- [Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores), por los roles del caso.

<a id="u-n14-4"></a>
## U-N14.4 El requerimiento nuevo

Marca PPS: sin fuente en el Plan

**Qué es.** El trabajo ya está repartido y en marcha, y llega un pedido más. Antes de abrirle una spec (la especificación de una funcionalidad, el archivo `spec.md` de la guía 5) hay que decir qué clase de pedido es, porque no todos siguen el mismo camino. Un defecto se repara sin pasar por el ciclo de Spec Kit, el recorrido de la spec al plan, las tareas y el código. Un cambio chico va de su issue a su PR. Una idea dudosa se evalúa antes. Sólo el cambio de intención va a una spec. Este capítulo enseña a hacer esa clasificación, a seguir los dos caminos que no llevan spec y a decidir, cuando sí la lleva, si el cambio abre una spec nueva o corrige la que ya está. Los cuatro caminos están en la documentación de Spec Kit; convertirlos en un paso del equipo, con sus preguntas en orden, es una decisión de esta guía, y el capítulo lo dice donde corresponde.

**Para quién.** El practicante que ya llevó una funcionalidad con la guía 5 y ahora recibe pedidos mientras trabaja con otros, y quien coordina al grupo. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Los pedidos del capítulo tocan el alta de tramo (E1), ya entregada, y el alta de bacheo (E2), en curso.

**Qué deja.** Clasificás un requerimiento nuevo y elegís su camino, y lo dejás escrito en el issue con un comentario de clasificación: la clase, lo acordado que toca, el camino y quién decide que entra. Se comprueba de dos maneras: con la prueba de identificación (la pregunta de cada sección, con el término tapado) y clasificando los tres pedidos de EJ-N14.5 sin mirar la respuesta, para compararla después con `clasificacion.md`, campo por campo.

**Qué hay que saber antes.**
- [T-N14.3.2](#t-n14-3-2) (esta guía): el issue de entrada, el pedido escrito con su problema, sus casos de uso y sus criterios de aceptación. Un issue es un pedido registrado en el repositorio de GitHub.
- [T-N14.2.4](#t-n14-2-4) (esta guía): la primera mirada (*triage*), que dice si un issue nuevo está en condiciones de tratarse.
- [T-N14.3.3](#t-n14-3-3) (esta guía): `assess`, la extensión de Spec Kit que evalúa una idea antes de especificarla.
- [T-N8.0.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3) y [T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2) (guía 5): cuándo un cambio pasa por el ciclo, y la diferencia entre un defecto y un cambio de intención dentro de una funcionalidad propia.
- [T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2) (guía 5): los cuatro modelos para conservar las specs. Lo usa sólo [T-N14.4.3](#t-n14-4-3).
- [T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2) (complemento de Entorno): la rama corta y el PR (*pull request*), la solicitud de integración que otro revisa antes de fusionar.
- Recomendado, no requisito: [T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1) (guía 3), el Product Backlog. [T-N14.4.1](#t-n14-4-1) glosa lo que usa.

**Cómo se lee.**
- **Los rótulos, «agente», el peso de cada fuente y las marcas de los ejemplos.** Son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1).
- **Las fuentes.** `SK` es el repositorio de Spec Kit en la etiqueta `v1.4.9` (`https://github.com/github/spec-kit/tree/v1.4.9`); las citas dan el archivo y la línea. `D` es GitHub Docs (`https://docs.github.com/en`). Las citas van en inglés, como están, con su traducción cuando hace falta.
- **Las órdenes.** En el texto van con punto (`/speckit.specify`): es la notación de la documentación de referencia de Spec Kit, no lo que se escribe en el agente ([T-N8.0.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-4), guía 5). En los bloques de órdenes van con guion (`/speckit-specify`, `/speckit-bug-assess`): es la forma que expone GitHub Copilot en su modo por defecto, y la que usan los bloques de la guía 5. Con otro agente pueden escribirse distinto, y la regla de Spec Kit es «Use the form exposed by your agent» (usá la forma que expone tu agente).
- **Los pasos de la lámina.** [T-N14.4.1](#t-n14-4-1) es el paso EQ-2 de la lámina de la guía (clasificar). [T-N14.4.2](#t-n14-4-2) y [T-N14.4.3](#t-n14-4-3) son las ramas que salen de él, y la vuelta que la lámina marca con ↺: si cambia un requisito con el trabajo en curso, primero la spec.
- **Lo que se corrió y lo que no.** La evaluación de la idea (EJ-N14.4) corrió una vez, con un agente y sin acceso a la web, y su veredicto está en [T-N14.3.3](#t-n14-3-3). La reparación del defecto con la extensión `bug` no se corrió: el capítulo la explica con su documentación y no muestra ninguna salida de ella. En este capítulo, lo corrido es la comprobación de EJ-N14.5.

**Ejemplo base.** Las tres secciones usan el mismo ejemplo, y cada una lo nombra por su id.

**EJ-N14.5 (AC, texto: escrito y comprobado).** Demuestra cómo se clasifican tres pedidos del caso que llegan con el trabajo en marcha (un defecto, una idea a evaluar y un cambio de intención) y qué camino sigue cada uno. Precondiciones: la carpeta de EJ-N14.3, que trae el formulario; Python 3 con PyYAML, sólo para la comprobación (la salida se obtuvo con Python 3.13.5 y PyYAML 6.0.2, el 10/12/2026); no hace falta una cuenta de GitHub ni un agente. Resultado esperado: los tres pedidos pasan el formulario, la clasificación del ejemplo no tiene faltas y la clasificación hecha de apuro tiene una. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.5-Clasificacion/`, con su `SALIDA.md`. Los datos son ILUSTRATIVO: los criterios son los de las historias HC-2, HC-5 y HC-6 del caso de estudio; los pedidos, las personas, los números de issue y el estado del trabajo son inventados.

El punto de partida es el mismo para los tres pedidos. Es el archivo `lo-acordado.md`: qué está entregado, qué está en curso y qué criterios aceptó el equipo. Ana y Bruno son los dueños de las dos specs del caso, como en [T-N14.2.2](#t-n14-2-2): el dueño de una spec es la persona que responde por ella, y el reparto se enseña en [U-N14.5](#u-n14-5). El compromiso es el alcance acordado de la práctica ([Marco de referencia, §1](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-caso)).

```markdown
# Lo acordado, el día en que llegan los tres pedidos

<!-- ILUSTRATIVO. Las historias y sus criterios son los del caso de estudio (su sección 3.2), copiados como están, sin sus enlaces.
     El estado del trabajo, las personas y los números de issue son inventados. -->

## Estado del trabajo

- `#12` · Alta y consulta de un tramo con su superficie (historias HC-2 y HC-3) · dueña: Ana · **entregado:** su PR se fusionó y el issue está cerrado.
- `#15` · Alta de un bacheo sobre un tramo que ya existe (historia HC-5) · dueño: Bruno · **en curso:** la spec está escrita y validada; el PR todavía no se abrió.
- En la lista aprobada, sin issue todavía: HC-6, modificar un bacheo.

## HC-2 · Dar de alta un tramo con su superficie (entregado, `#12`)

- Dado que la ruta `RN9999` existe y el código `RN99990040` no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.
- Dado que `RN99990040` ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.
- Dado un código que no respeta el formato, como `RX12`, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.
- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.
- Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.
- Dado un código cuya ruta no existe, como `RN12340010`, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

## HC-5 · Dar de alta un bacheo sobre un tramo (en curso, `#15`)

- Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

## Alcance

- El caso construye la red (zonas, rutas y tramos) y el inventario, que empieza por el bacheo, con dos niveles de usuario: consulta y carga.
- Priorizar queda como contexto de dominio, porque «el Plan acota el proyecto a la red vial y el inventario» (Marco de referencia, sección 2).
- El analista de priorización está previsto «sin funciones propias»; el compromiso no lo construye (Marco de referencia, sección 4).
```

**Temas.** [T-N14.4.1 Clasificar: defecto, cambio chico, idea o cambio de intención](#t-n14-4-1) · [T-N14.4.2 El defecto y el cambio chico: sin spec](#t-n14-4-2) · [T-N14.4.3 Spec nueva o spec revisada](#t-n14-4-3)

```mermaid
flowchart TD
  P["Issue de entrada, ya mirado<br/>T-N14.3.2 y T-N14.2.4"] --> Q1{"¿El sistema no cumple<br/>algo acordado?"}
  Q1 -->|sí| D["Defecto<br/>extensión bug, sin el ciclo<br/>T-N14.4.2"]
  Q1 -->|no| Q2{"¿Cambia lo que el sistema<br/>tiene que hacer?"}
  Q2 -->|"no: sólo código o documentación"| C["Cambio chico<br/>issue y PR<br/>T-N14.4.2"]
  Q2 -->|sí| Q3{"¿Está claro que vale la pena<br/>y que entra en el alcance?"}
  Q3 -->|no| I["Idea a evaluar<br/>assess · T-N14.3.3"]
  Q3 -->|sí| S["Cambio de intención<br/>spec nueva o revisada<br/>T-N14.4.3"]
  I -.->|"go, y quien decide dice que entra"| S
```

<a id="t-n14-4-1"></a>
### T-N14.4.1 Clasificar: defecto, cambio chico, idea o cambio de intención

Paso: EQ-2 · Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: EJ-N14.5 (AC, texto; ver la apertura); EJ-N14.4 (AC; ver [T-N14.3.3](#t-n14-3-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir, frente a un pedido que llega con el trabajo en marcha, cuál de cuatro clases es y qué camino le toca; contra qué se lo compara para saberlo; quién decide que entra, según cómo trabaje el equipo; y cómo se deja escrita la decisión en el issue.

**Qué se necesita.** Un issue de entrada que ya pasó la primera mirada ([T-N14.3.2](#t-n14-3-2) y [T-N14.2.4](#t-n14-2-4)), y a mano dos cosas: lo que el equipo ya acordó (las specs validadas, con sus criterios) y la lista de lo aprobado.

Con la guía 5, toda funcionalidad empezaba igual: una frase para `/speckit.specify`. En un equipo, con dos specs repartidas y una entregada, los pedidos que llegan son de otra madera: «esto no anda», «falta tal cosa», «estaría bueno que». Tratarlos a todos como una funcionalidad nueva gasta el ciclo donde no rinde; tratarlos a todos como un arreglo rápido cambia lo que el sistema hace sin que nadie lo haya acordado. Esta sección da las tres preguntas que separan las cuatro clases, dice qué es «lo acordado», contra lo que se mide cada pedido, y quién decide que un pedido entra. Es el paso EQ-2 de la lámina, y lo hace una persona.

#### 2. Definición

**¿Qué clase de pedido es, y qué camino le toca?**

**Respuesta: una de cuatro (defecto, cambio chico, idea a evaluar o cambio de intención), y cada una tiene su camino; responder eso antes de especificar es clasificar el pedido.**

Resuelve que no todo pase por el ciclo y que nada lo esquive sin motivo. Los cuatro caminos están en la documentación de Spec Kit. El proyecto los nombra juntos cuando cuenta cómo se desarrolla a sí mismo: «For features, `assess` can inform a human decision about a request; substantial implementation work can use SDD to specify and plan it […] A small change can stay in an issue and PR, while a bug can move through human-gated assessment, repair, and verification» (para una funcionalidad, `assess` puede informar la decisión de una persona; el trabajo sustancial puede especificarse y planificarse con SDD; un cambio chico puede quedarse en un issue y un PR, y un defecto puede pasar por una evaluación, una reparación y una verificación, cada una con una persona que da el paso). Y la guía para cambiar una spec pide la distinción central antes que nada: «Distinguish a defect against agreed intent from a proposed change to that intent» (distinguí un defecto contra lo acordado de una propuesta de cambiar lo acordado).

| Clase | Cómo se reconoce | Camino | Dónde se enseña |
| --- | --- | --- | --- |
| Defecto | Hay un criterio acordado, y el sistema no lo cumple | La extensión `bug`, sin el ciclo | [T-N14.4.2](#t-n14-4-2) |
| Cambio chico | No cambia nada de lo acordado sobre lo que el sistema hace, ni el plan o las tareas de una spec: la documentación, un arreglo interno del código | Su issue y su PR | [T-N14.4.2](#t-n14-4-2) |
| Idea a evaluar | Cambiaría lo que el sistema hace, y no está claro que valga la pena ni que entre en el alcance | `assess`, y después lo que decida una persona | [T-N14.3.3](#t-n14-3-3) |
| Cambio de intención | Cambia lo que se quiere que el sistema haga, o le agrega algo, y está decidido hacerlo | Una spec, nueva o revisada | [T-N14.4.3](#t-n14-4-3) |

Lo que agrega esta guía es el paso y el orden (Inf.). Spec Kit presenta esos caminos como opciones de un proyecto, no como una receta: «Spec Kit's production mix is not a prescribed recipe» (la mezcla que usa Spec Kit no es una receta prescrita). Fuera del núcleo, el catálogo comunitario de Spec Kit lista una extensión que clasifica issues, «GitHub Issue Triage» (`gh-triage`; comunitaria, `verified: false`, código sin leer). Su descripción dice: «classify each as bug, feature, or chore, route it to the bug, chore, or specify workflow» (clasifica cada uno como defecto, funcionalidad o tarea menor, y lo manda al flujo que le toca). Esta guía no la instaló ni la leyó: se nombra para que se sepa que existe. Acá los caminos se vuelven tres preguntas, que se hacen en este orden:

1. **¿El sistema no cumple algo acordado?** Si hay un criterio escrito y aceptado, y el sistema hace otra cosa, es un defecto. Si nadie encuentra ese criterio, se sigue.
2. **¿Cambia lo que el sistema tiene que hacer?** La guía de Spec Kit separa cuatro alcances para un hallazgo: si cambia «intended behavior, implementation strategy, task breakdown, or only code» (el comportamiento que se quiere, la estrategia de implementación, el desglose en tareas o sólo el código). Si toca sólo el código, o la documentación, es un cambio chico. Si toca el comportamiento que se quiere, se sigue. Quedan los dos alcances del medio: si cambia la estrategia de implementación o el desglose en tareas de una spec, lo acordado no cambia, pero tampoco es un cambio suelto. Para esos, la misma guía manda al plan y a las tareas: «Run `/speckit.plan` or revise `plan.md`» y «Run `/speckit.tasks` or revise `tasks.md`». Que ese cambio lo lleve el dueño de la spec, en su rama y sin tocar `spec.md`, es una inferencia de esta guía (Inf.): no abre un camino nuevo, vuelve al trabajo de esa spec.
3. **¿Está claro que vale la pena y que entra en el alcance?** Si no, es una idea a evaluar. Si sí, es un cambio de intención.

**Qué no es:**
- **La primera mirada.** Esa dice si el issue se entiende, si es un duplicado o si cae fuera de un alcance ya acordado ([T-N14.2.4](#t-n14-2-4)). Clasificar viene después, y trabaja sobre un pedido que ya se puede tratar.
- **El tipo del issue.** `bug`, `feature` y `task` son una pieza de GitHub para filtrar listas ([T-N14.2.1](#t-n14-2-1)). La clase del pedido decide un camino; el tipo se pone después, según la clase (el último bloque de esta parte).
- **Lo que propuso quien hizo el pedido.** El campo «Clase de pedido (propuesta)» del formulario dice qué creía esa persona ([T-N14.3.2](#t-n14-3-2)). Es un dato para clasificar, no la clasificación.
- **Una medida de tamaño.** «Chico» no se cuenta en líneas ni en horas: ninguna fuente leída da una cifra ([T-N8.0.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3)). Un cambio de dos líneas que altera una regla acordada es un cambio de intención.

**¿Contra qué se compara un pedido para saber si el sistema está fallando o si se está pidiendo otra cosa?**

**Respuesta: contra lo acordado: lo que el equipo y quien hizo el pedido aceptaron por escrito que el sistema tiene que hacer. No contra lo que el código hace hoy.**

Resuelve la discusión más común frente a un pedido: «eso es un error» contra «eso nunca se pidió». Sin una vara común, gana quien insiste más. Lo acordado (*agreed intent*, en la documentación de Spec Kit) es esa vara. En un repositorio con Spec Kit está en los criterios de aceptación de cada `spec.md`, que alguien validó ([T-N14.3.4](#t-n14-3-4)). En el caso de estudio hay, además, una lista aprobada de historias, y conviene no mezclar las dos cosas (convención de la guía). **Lo aprobado en la lista** dice qué va a entrar: sirve para la tercera pregunta. **Lo acordado** es la vara del defecto: los criterios que ya están en una spec validada, más el diccionario de datos. En el ejemplo son los criterios de HC-2 y de HC-5, los que trae `lo-acordado.md`. Una historia aprobada que todavía no tiene spec, como HC-6, está decidida y no está acordada en este sentido: nadie se comprometió todavía a que el sistema la haga, y que falte no es una falla. La guía de Spec Kit dice qué lugar ocupa el código en esa discusión: «The implementation is evidence for the discussion, not a replacement source of requirements» (la implementación es evidencia para la discusión, no una fuente de requisitos que reemplace a la otra). Y que no importa dónde apareció el problema: «Its origin does not determine which artifact is authoritative» (su origen no decide qué artefacto manda).

De ahí sale una regla práctica (Inf.): quien dice «es un defecto» tiene que poder señalar la frase acordada que el sistema no cumple. Si la frase no existe, el pedido puede ser muy razonable, pero no es un defecto: es un cambio de intención o una idea. Que algo falte no lo vuelve una falla.

Si el equipo retira las specs después de entregar (uno de los modelos de [T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)), lo acordado se busca donde haya quedado: la misma guía manda usar «the maintained requirements and decision records» (los requisitos y los registros de decisiones que se mantienen), y no suponer que la constitución, el archivo con los principios del proyecto ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)), especifica sola la funcionalidad.

**Qué no es:**
- **Lo que el código hace hoy.** El código puede estar cumpliendo o no; por eso no sirve de vara.
- **Lo que esperaba quien hizo el pedido.** «Yo esperaba que se pudiera corregir» es un pedido, no un acuerdo.
- **Un acuerdo de palabra.** Lo que se dijo en una reunión y nadie escribió no se puede señalar. Si importa, se escribe en la spec y se valida.

**¿Quién dice que un pedido se va a hacer, y no sólo que está bien escrito y bien clasificado?**

**Respuesta: quien decide que entra, y depende de cómo trabaja el equipo: en el proyecto Spec Kit, los mantenedores; en un equipo con Scrum, el Product Owner; para un equipo de producto que no usa Scrum, en las fuentes leídas no aparece una regla.**

Resuelve que clasificar no se confunda con aprobar. Un pedido puede estar bien escrito, ser claramente un cambio de intención y, aun así, no hacerse. Lo que dicen las fuentes, de más a menos cercano:

- **El proyecto Spec Kit.** Decide un mantenedor, la persona con permiso para aceptar cambios en un proyecto abierto: «Contributors frame the request; maintainers decide whether to initiate assessment and how to act on its verdict» (quienes contribuyen plantean el pedido; los mantenedores deciden si se evalúa y qué se hace con el veredicto). Y un issue nuevo no pone nada en marcha por sí solo: «a new issue is untrusted input, not permission to run an agent» (un issue nuevo es una entrada no confiable, no un permiso para correr un agente).
- **Un equipo con Scrum.** El Product Backlog es la lista ordenada de lo que falta hacer en el producto, y el Product Owner, la persona que responde por ella ([T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1), guía 3). La guía de Scrum lo dice así: «Those wanting to change the Product Backlog can do so by trying to convince the Product Owner» (quien quiera cambiar la lista tiene que convencer al Product Owner). Puede delegar el trabajo, y sigue respondiendo: «Regardless, the Product Owner remains accountable». Y es una sola persona: «The Product Owner is one person, not a committee». Un consultor y autor sobre Scrum, cuya empresa vende cursos, lo separa en dos, en un texto autopublicado y de opinión: cualquiera del equipo puede sumar un ítem, y «it is the product owner who prioritizes what the team works on» (quien ordena en qué trabaja el equipo es el Product Owner).
- **GitHub.** En la página de GitHub Docs leída para esto («Planning and tracking work for your team or project», entera) no aparece un rol que decida. Dice dónde se decide: «You can use issues and discussions to communicate and make decisions as a team on planned improvements or priorities for your project» (los issues y las discusiones sirven para comunicarse y decidir en equipo las mejoras y las prioridades). Los roles de un repositorio fijan quién puede etiquetar, asignar o cerrar un issue ([T-N14.2.4](#t-n14-2-4)); que eso no alcanza para decir quién decide qué se construye es una inferencia de esta guía (Inf.).
- **Un proyecto abierto, según las guías de código abierto que publica GitHub** (Open Source Guides; no son GitHub Docs, y hablan de mantenedores de proyectos abiertos). Se leyeron dos, enteras. La de buenas prácticas da una condición para poder decir que no: «Writing things down makes it easier to say no when something doesn’t fit into your scope» (dejar las cosas escritas hace más fácil decir que no cuando algo no entra en el alcance). La de gobierno, «Leadership and Governance», describe tres maneras de decidir en un proyecto abierto; en la primera, «one person (usually the initial author of the project) has final say on all major project decisions» (una persona, por lo general quien inició el proyecto, tiene la última palabra en las decisiones importantes), y en las otras dos se decide por votación o buscando consenso. Para un proyecto chico, alcanza con poner los nombres en el README: «designating leaders can be as simple as adding their names to your README or a CONTRIBUTORS text file». Las dos hablan de proyectos abiertos y de sus comunidades: en lo leído, ninguna dice quién decide en un equipo de producto.

**La ausencia, con su búsqueda.** Para un equipo de producto que no usa Scrum, una regla sobre quién decide que un pedido entra, en las fuentes leídas no aparece. Se buscó el 9/12/2026 de tres maneras:
- **En el repositorio de Spec Kit,** con seis frases («maintainers decide», «who decides», «product owner», «product manager», «tech lead» y «triage»). Primero, en los `.md` de `README.md`, `spec-driven.md`, `docs/`, `templates/` y `extensions/`: 1, 0, 0, 2, 0 y 11 archivos. Después, en todo el clon: cinco no cambian, y «triage» pasa de 11 a 41 archivos: se suman, entre otros, los formularios y los flujos de `.github/`, los boletines, las pruebas, los catálogos y la guía de contribución. En los 41 se leyó cada línea que trae la palabra; enteros, sólo los dos flujos de evaluación y las tres órdenes de la extensión `bug`, y de la guía de contribución, la rúbrica y las etiquetas de veredicto. La única frase que dice quién decide es la de los mantenedores, citada arriba. La guía de contribución suma con qué pesan ellos cada pedido, una rúbrica y cuatro etiquetas de veredicto ([T-N14.2.4](#t-n14-2-4)): es la práctica de ese proyecto abierto, y no habla de un equipo de producto.
- **En la web, con palabras de Scrum,** dos consultas: dieron la guía de Scrum y el texto autopublicado.
- **En la web, sin palabras de Scrum,** otras dos consultas, una sobre equipos de producto y otra sobre proyectos abiertos. La primera devolvió 15 resultados; por sus títulos y sus sitios, en su mayoría páginas de empresas que venden herramientas de gestión. Se intentó abrir uno, el manual interno de una empresa, y la página respondió que ya no existe (404); los demás no se abrieron, y por eso no se citan. La segunda devolvió 19: guías de proyectos abiertos sobre cómo miran sus issues, y las guías de código abierto de GitHub, de las que se abrieron dos: la de buenas prácticas y la de gobierno, a la que la primera enlaza.

Es una búsqueda corta: cuatro consultas, pocas páginas abiertas, nada de libros ni de buscadores académicos. Y tiene un hueco, que conviene decir: del ángulo que más importa, el equipo de producto sin Scrum, no quedó ninguna página leída. Lo leído es de Scrum o de proyectos abiertos. La frase es «en las fuentes leídas no aparece», y no «nadie lo dice».

**Lo que propone esta guía (convención de la guía).** El equipo escribe, en el README o en sus notas de incorporación, quién decide que un pedido entra: una persona, o un rol con un responsable, y quién la reemplaza. En el caso de estudio no hay Product Owner. Tiene un análogo parcial en los tutores que aprueban la lista priorizada ([Marco de referencia, §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)): a ellos se les lleva lo que no está en la lista. Por eso el ejemplo responde «los tutores», un rol. Como son más de una persona, la convención pide un paso más, y el ejemplo lo da: responde por ellos el tutor responsable que anotó el equipo.

**Qué no es:**
- **Quien hace la primera mirada.** Esa persona puede cerrar un pedido que cae fuera de un alcance ya acordado; aplica una decisión, no la toma ([T-N14.2.4](#t-n14-2-4)).
- **El agente.** El veredicto de `assess` informa; no decide ([T-N14.3.3](#t-n14-3-3)).
- **Quien hizo el pedido, ni quien se entusiasmó con la idea.** Proponer no es admitir.
- **El dueño de la spec.** Decide cómo se especifica y se construye lo que entró; que entre lo decide otro ([T-N14.5.1](#t-n14-5-1)).

**¿Dónde queda escrito qué se resolvió con un pedido, para quien abra el issue un mes después?**

**Respuesta: en el mismo issue, con el comentario de clasificación y el tipo del issue (convención de la guía).**

Resuelve que la clasificación no quede en la cabeza de quien la hizo. El proyecto Spec Kit lo anota con formularios y etiquetas: tres de sus siete formularios, los de pedido y el de defecto, ya les ponen `bug` o `enhancement` además de `needs-triage`; la primera mirada deja una etiqueta de veredicto, una de cuatro ([T-N14.2.4](#t-n14-2-4)); y un mantenedor arranca la evaluación con una etiqueta más, `feature-assess` para una funcionalidad y `bug-assess` para un defecto. Ese es un proyecto abierto, que recibe pedidos de desconocidos y arranca sus agentes desde el propio repositorio, con flujos automáticos. El caso usa un solo formulario ([T-N14.3.2](#t-n14-3-2)) y agentes locales, así que la clase se anota después de mirar el pedido, de dos maneras:

- **El comentario de clasificación.** Cinco líneas, siempre las mismas: la clase, lo acordado que toca, por qué, el camino y quién decide que entra. Su forma está en la parte 7.
- **El tipo del issue y, si hace falta, una etiqueta.** Sirven para filtrar las listas:

| Clase | Tipo | Etiqueta | Asignación |
| --- | --- | --- | --- |
| Defecto | `bug` | La de la parte del caso: `tramos` o `bacheos` | Quien lo repara |
| Cambio chico | `task` | La de la parte del caso | Quien lo hace |
| Idea a evaluar | `feature` | `idea`, hasta que haya un veredicto y una decisión | Nadie todavía |
| Cambio de intención | `feature` | La de la parte del caso | El dueño de la spec ([T-N14.5.1](#t-n14-5-1)) |

Los tipos y las etiquetas `tramos` y `bacheos` son los de [T-N14.2.1](#t-n14-2-1). La etiqueta `idea` es nueva: se crea, como las otras. Si la cuenta del equipo no tiene tipos de issue, vale lo que dice ese tema: la clase de trabajo va como etiqueta.

**Qué no es:**
- **La etiqueta `needs-triage`.** Esa dice «nadie lo miró», y ya se sacó en la primera mirada.
- **Un estado del tablero.** El estado dice por dónde va el trabajo ([T-N14.2.3](#t-n14-2-3)); la clase, qué camino tomó.
- **Una regla de GitHub o de Spec Kit.** En las páginas leídas de los dos (las de la parte 7) no aparece un pedido de este comentario. Es una propuesta mínima, que el equipo puede cambiar por otra mientras quede escrita.

El artefacto que deja esta sección es el comentario de clasificación en el issue. La pregunta siguiente lo usa cuando la clase es defecto o cambio chico: por dónde va lo que no lleva spec ([T-N14.4.2](#t-n14-4-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Pone un paso entre el pedido y el ciclo: cada pedido sale con su clase, su camino y el nombre de quien decide que entra | C1: abajo. C3: el alcance (el compromiso o los bloques siguientes) es parte de lo acordado; lo que cae fuera no es un cambio de intención sin más: primero es una idea a evaluar |
| E2 | Los pedidos 2 y 3 del ejemplo nacen del alta de bacheo: una idea que usaría los bacheos cargados, y la corrección del bacheo, que la spec en curso no trae | — |
| E1 · No aplica como escenario propio | El alta de tramo aparece sólo como lo ya entregado, contra lo que se mide el defecto del pedido 1 | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), el pedido nuevo entra como un elemento más de la lista priorizada, y allí se ordena con los demás (guía 3, [T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1)). En la línea C hay una decisión más: si el pedido abre el ciclo de Spec Kit o va por otro camino. La pregunta por lo acordado es la misma en las dos; en la C, lo acordado está en un archivo que se puede citar.

#### 4. Ejemplos concretos

**EJ-N14.5 (ver la apertura).** De él, esta sección usa los tres pedidos y su clasificación. El pedido 1 se lee entero en [T-N14.4.2](#t-n14-4-2), y el 3, en [T-N14.4.3](#t-n14-4-3). Acá va el 2, `pedido-2-idea.md`, con los campos del formulario de [T-N14.3.2](#t-n14-3-2):

```markdown
# Puntaje de prioridad de reparación por tramo

<!-- Issue #32. ILUSTRATIVO: la idea es inventada. Es la misma que evalúa EJ-N14.4. -->

### Problema

Que el sistema calcule solo un puntaje de prioridad para cada tramo, según la cantidad y el área de los bacheos sin reparar, y ordene qué tramo conviene reparar primero.

### Casos de uso

1. Alguien de planeamiento abre la lista de tramos y la ve ordenada por ese puntaje.

### Criterios de aceptación

No los tengo. No sé cómo tendría que calcularse el puntaje ni quién lo usaría.

### Clase de pedido (propuesta)

Idea a evaluar: no está claro que valga la pena

### De dónde sale

Se le ocurrió a Bruno, del equipo, mientras escribía la spec del alta de bacheo. Nadie del organismo lo pidió.

### Contexto

Usaría los bacheos que carga el alta de bacheo (`#15`, en curso). Priorizar no está entre lo que el caso construye.
```

Los otros dos, en una línea cada uno: el pedido 1 (`#31`) cuenta que el alta de tramo aceptó un tramo de 20 a 20 km; el pedido 3 (`#33`) pide poder corregir el área de un bacheo y marcarlo reparado, y quien lo pidió lo propuso como «Defecto».

**La clasificación, `clasificacion.md`.** Es el archivo que escribe quien clasifica: un bloque por pedido, con los campos del comentario de clasificación y uno más, «Se anota». En «Lo acordado», lo que va entre comillas es una cita literal de `lo-acordado.md`.

```markdown
# Clasificación de los tres pedidos

<!-- ILUSTRATIVO. Un bloque por pedido, con los campos del comentario de clasificación (T-N14.4.1, parte 7).
     En «Lo acordado», lo que va entre « » es una cita literal de lo-acordado.md. -->

## pedido-1-defecto.md

- Issue: #31
- Clase: defecto
- Lo acordado: HC-2 · «Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.»
- Por qué: hay un criterio aceptado y el sistema hizo lo contrario. Lo que se quiere no cambió.
- Camino: extensión bug, sin el ciclo, con su issue y su PR
- Decide que entra: no hay nada nuevo que decidir: el criterio ya estaba aprobado. Quien coordina dice cuándo se repara.
- Se anota: tipo `bug`, etiqueta `tramos` y el comentario de clasificación

## pedido-2-idea.md

- Issue: #32
- Clase: idea a evaluar
- Lo acordado: ninguno. Del alcance: «el Plan acota el proyecto a la red vial y el inventario»
- Por qué: cambiaría lo que hace el sistema, pero nadie del organismo lo pidió, no trae criterios y cae fuera del alcance.
- Camino: assess (EJ-N14.4), si quien decide resuelve evaluarla; después, lo que diga el veredicto
- Decide que entra: los tutores que aprueban la lista (un rol); responde por ellos el tutor responsable que anotó el equipo, con el veredicto a la vista
- Se anota: tipo `feature`, etiqueta `idea` y el comentario de clasificación; sin asignar

## pedido-3-cambio-de-intencion.md

- Issue: #33
- Clase: cambio de intención
- Lo acordado: HC-5 · «Dado el tramo `RN99990020`, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.»
- Por qué: ninguna spec validada dice que un bacheo se corrige o cambia de estado. HC-6 está aprobada en la lista y todavía no tiene spec. Es comportamiento nuevo, con tres criterios propios. Que falte no lo vuelve un defecto.
- Camino: spec, nueva o revisada (T-N14.4.3)
- Decide que entra: ya entró: es la historia HC-6 de la lista aprobada. Falta decir cuándo y quién la lleva.
- Se anota: tipo `feature`, etiqueta `bacheos` y el comentario de clasificación
```

**Las tres preguntas, sobre cada pedido.**
- **Pedido 1.** ¿El sistema no cumple algo acordado? Sí: el cuarto criterio de HC-2. Es un defecto, y no hace falta seguir.
- **Pedido 2.** ¿No cumple algo acordado? No: ningún criterio habla de prioridades. ¿Cambia lo que el sistema tiene que hacer? Sí: una lista ordenada por un puntaje. ¿Está claro que vale la pena y que entra en el alcance? No: nadie lo pidió, no trae criterios y priorizar queda fuera de lo que el caso construye. Es una idea a evaluar.
- **Pedido 3.** ¿No cumple algo acordado? No: lo acordado para el bacheo es su alta, y la cumple o la va a cumplir la spec en curso. ¿Cambia lo que el sistema tiene que hacer? Sí: dos operaciones nuevas y una regla. ¿Está claro que vale la pena y que entra? Sí: es la historia HC-6, de la lista aprobada. Es un cambio de intención, aunque quien lo pidió lo viva como una falla. Las dos respuestas no se contradicen: HC-6 está aprobada y todavía no tiene spec. Cuando la clasificación dice «ningún criterio aceptado», habla de lo acordado, los criterios de `lo-acordado.md`, que ya están en una spec validada; los tres de HC-6 están en la lista y todavía en ninguna spec.

**EJ-N14.4 (ver [T-N14.3.3](#t-n14-3-3)).** De él, esta sección usa una sola cosa: es el camino del pedido 2. En su corrida, el veredicto fue `needs-clarification`, con la evidencia en `weak`, y la etapa que manda repetir es `research`: el pedido 2 no entra todavía, y vuelve a evaluarse cuando se sepa quién lo pidió y cómo se prioriza hoy. Es el veredicto de una corrida con un agente, sin acceso a la web: otra corrida puede dar otro. Lo que pasa con cada veredicto posible está en ese tema: con `go`, quien decide resuelve si entra, y recién entonces el pedido se vuelve a clasificar como cambio de intención.

**La comprobación.** Dos órdenes, desde la carpeta del ejemplo. La primera es la de EJ-N14.3 y mira que cada pedido tenga los campos del formulario; la segunda, `cotejar.py`, mira la clasificación contra lo acordado:

```bash
python3 ../EJ-N14.3-Issue-De-Entrada/comprobar.py ../EJ-N14.3-Issue-De-Entrada/requerimiento.yml pedido-2-idea.md
python3 cotejar.py lo-acordado.md clasificacion.md
python3 cotejar.py lo-acordado.md clasificacion-apurada.md
```

La salida de las dos últimas (la completa, con los tres pedidos contra el formulario, está en `SALIDA.md`):

```text
### $ python3 cotejar.py lo-acordado.md clasificacion.md
lo acordado: lo-acordado.md   clasificación: clasificacion.md
pedido-1-defecto.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-2-idea.md · idea a evaluar
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «assess»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-3-cambio-de-intencion.md · cambio de intención
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «spec»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedidos: 3   faltas: 0
### sale con 0
### $ python3 cotejar.py lo-acordado.md clasificacion-apurada.md
lo acordado: lo-acordado.md   clasificación: clasificacion-apurada.md
pedido-1-defecto.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  OK     1 cita(s) de lo acordado, literal(es)
  OK     dice quién decide que entra
pedido-2-idea.md · cambio de intención
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «spec»
  AVISO  sin cita de lo acordado
  OK     dice quién decide que entra
pedido-3-cambio-de-intencion.md · defecto
  OK     el pedido está en la carpeta
  OK     la clase es una de las cuatro
  OK     el camino nombra «bug»
  FALTA  la cita no está en lo acordado: «El sistema tiene que dejar corregir un bacheo.»
  OK     dice quién decide que entra
pedidos: 3   faltas: 1
### sale con 1
```

`clasificacion-apurada.md` es la versión mala. Su primer bloque es igual al de arriba; los otros dos cambian así:

```markdown
## pedido-2-idea.md

- Issue: #32
- Clase: cambio de intención
- Lo acordado: ninguno
- Por qué: es una funcionalidad nueva.
- Camino: spec nueva
- Decide que entra: Bruno, que la propuso.
- Se anota: tipo `feature`

## pedido-3-cambio-de-intencion.md

- Issue: #33
- Clase: defecto
- Lo acordado: «El sistema tiene que dejar corregir un bacheo.»
- Por qué: lo dice quien lo pidió: es una falla.
- Camino: extensión bug
- Decide que entra: no hay nada que decidir.
- Se anota: tipo `bug`, etiqueta `bacheos`
```

**Lo que se ve.**
- **La falla provocada.** La clasificación apurada llama «defecto» al pedido 3, como propuso quien lo pidió, y la frase que cita no está en lo acordado: nadie aceptó nunca ese criterio. La orden sale con 1.
- **El error que la orden no ve.** En la misma clasificación, la idea del puntaje va derecho a una spec nueva, sin evaluarse y con quien la propuso decidiendo que entra. La orden la deja pasar, con un aviso: la clase es una de las cuatro y el camino es el de esa clase. Ese error lo ve una persona, con la tercera pregunta.
- **Lo que la orden no dice.** Si la clasificación es la correcta. Mira que la cita exista, no que el pedido cuente lo que la cita dice. Tampoco habla con GitHub: el tipo, la etiqueta y el comentario de cada issue se capturan con la publicación.

**El archivo de apoyo, entero.** `cotejar.py` no es parte de lo que el tema enseña: va completo porque de él sale la salida de arriba.

```python
#!/usr/bin/env python3
"""Coteja una clasificación de pedidos contra lo acordado.

Uso:  python3 cotejar.py lo-acordado.md clasificacion.md

Por cada pedido clasificado mira cinco cosas:
  1. que el archivo del pedido exista;
  2. que la clase sea una de las cuatro;
  3. que el camino nombre el de su clase;
  4. que cada cita entre « » de «Lo acordado» esté, literal, en lo-acordado.md,
     y que un defecto traiga por lo menos una;
  5. que diga quién decide que entra.

No dice si la clasificación es la correcta: eso lo juzga una persona.
Sale con 0 si no falta nada y con 1 si falta algo.
"""
import os
import re
import sys

# clase -> palabra que tiene que nombrar su camino
CAMINO = {
    "defecto": "bug",
    "cambio chico": "issue y PR",
    "idea a evaluar": "assess",
    "cambio de intención": "spec",
}


def plano(texto):
    """El texto en una sola línea, para comparar sin que importen los saltos."""
    return re.sub(r"\s+", " ", texto).strip()


def main(ruta_acordado, ruta_clasificacion):
    acordado = plano(open(ruta_acordado, encoding="utf-8").read())
    texto = open(ruta_clasificacion, encoding="utf-8").read()
    carpeta = os.path.dirname(os.path.abspath(ruta_clasificacion))
    faltas = 0
    print(f"lo acordado: {ruta_acordado}   clasificación: {ruta_clasificacion}")
    bloques = re.split(r"^## +", texto, flags=re.M)[1:]
    for bloque in bloques:
        nombre, _, cuerpo = bloque.partition("\n")
        nombre = nombre.strip()
        campos = dict(re.findall(r"^- ([^:\n]+): *(.*)$", cuerpo, flags=re.M))
        clase = campos.get("Clase", "").strip()
        print(f"{nombre} · {clase or 'sin clase'}")
        lineas = []
        if os.path.isfile(os.path.join(carpeta, nombre)):
            lineas.append(("OK", "el pedido está en la carpeta"))
        else:
            lineas.append(("FALTA", "no encuentro el archivo del pedido"))
        if clase in CAMINO:
            lineas.append(("OK", "la clase es una de las cuatro"))
            palabra = CAMINO[clase]
            if palabra in campos.get("Camino", ""):
                lineas.append(("OK", f"el camino nombra «{palabra}»"))
            else:
                lineas.append(("FALTA", f"el camino de «{clase}» tiene que nombrar «{palabra}»"))
        else:
            lineas.append(("FALTA", "la clase no es una de las cuatro: " + ", ".join(CAMINO)))
        citas = re.findall(r"«([^»]+)»", campos.get("Lo acordado", ""))
        ajenas = [c for c in citas if plano(c) not in acordado]
        if ajenas:
            for cita in ajenas:
                lineas.append(("FALTA", f"la cita no está en lo acordado: «{cita}»"))
        elif citas:
            lineas.append(("OK", f"{len(citas)} cita(s) de lo acordado, literal(es)"))
        if clase == "defecto" and not citas:
            lineas.append(("FALTA", "un defecto necesita citar el criterio acordado que no se cumple"))
        if clase != "defecto" and not citas:
            lineas.append(("AVISO", "sin cita de lo acordado"))
        if campos.get("Decide que entra", "").strip():
            lineas.append(("OK", "dice quién decide que entra"))
        else:
            lineas.append(("FALTA", "no dice quién decide que entra"))
        for marca, mensaje in lineas:
            faltas += marca == "FALTA"
            print(f"  {marca:<6} {mensaje}")
    print(f"pedidos: {len(bloques)}   faltas: {faltas}")
    return 1 if faltas else 0


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    sys.exit(main(sys.argv[1], sys.argv[2]))
```

#### 5. Preguntas guía

- Llega este pedido: «El alta de bacheo tendría que avisar cuando ya hay otro bacheo en el mismo kilómetro». Con `lo-acordado.md` a la vista, ¿qué clase es? Escribí el comentario de clasificación.
  *Pista:* las tres preguntas en orden, del primer bloque de la parte 2. Buscá si algún criterio de HC-5 habla de bacheos repetidos.
- Un compañero clasifica un pedido como defecto y, en «Lo acordado», escribe «debería validar mejor». ¿Qué le falta, y qué puede ser el pedido si eso no aparece?
  *Pista:* la regla práctica del segundo bloque de la parte 2.
- En tu equipo, sin Scrum, llega un pedido que no está en ninguna lista. ¿Quién decide que entra? Si la respuesta es «depende» o «el que esté», ¿qué línea falta en el README?
  *Pista:* «Lo que propone esta guía», en el tercer bloque de la parte 2.
- Te pasan la clasificación apurada del ejemplo. ¿Cuál de sus dos errores encuentra la orden, cuál no, y con qué pregunta lo encontrás vos?
  *Pista:* «Lo que se ve», en la parte 4.
- ¿Cuándo no aplica? Cuando el pedido todavía no se puede tratar: si no se entiende, primero se le pregunta a quien lo abrió ([T-N14.2.4](#t-n14-2-4)). Y cuando el pedido es la funcionalidad que el equipo ya tenía repartida, como el alta de bacheo: ahí no hay nada que clasificar, se sigue con su spec.
  *Pista:* el primer «qué no es» de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Es un bug: no me deja corregir el bacheo» | «Ninguna spec validada lo pide: es un cambio de intención, la historia HC-6, aprobada y sin spec» |
| Clasificar con la clase que propuso quien hizo el pedido | Clasificar contra lo acordado, y anotar si no coincide con lo propuesto |
| «Defecto», sin decir contra qué | «Defecto: HC-2, cuarto criterio», con la cita |
| «Es una funcionalidad nueva: le abro una spec» | «Nadie la pidió y cae fuera del alcance: idea a evaluar, y decide quien aprueba la lista» |
| La clase, dicha en una reunión | La clase, el camino y quién decide, en un comentario del issue |
| «Lo decidimos entre todos» | Una persona, o un rol con un responsable, decide que entra, y queda escrito quién es |

**Antipatrones.** Llamar defecto a todo lo que molesta; mandar todo a una spec «para hacerlo bien»; arreglar «de paso» un cambio de intención dentro de un defecto; que decida que entra quien propuso la idea; clasificar sin abrir las specs; discutir la clase mirando el código en vez de lo acordado.

**Puntos clave.**
- Cuatro clases, cuatro caminos: defecto, a `bug`; cambio chico, a su issue y su PR; idea, a `assess`; cambio de intención, a una spec.
- Tres preguntas, en orden: ¿no cumple algo acordado?, ¿cambia lo que el sistema tiene que hacer?, ¿está claro que vale la pena y que entra?
- Quien dice «es un defecto» tiene que poder señalar la frase acordada que no se cumple. Si la frase no existe, no es un defecto.
- Clasificar no es admitir: que el pedido entra lo decide una persona, y el equipo deja escrito quién.
- Los caminos son de Spec Kit; el paso, su orden y el comentario son convención de esta guía.

#### 7. Anexo

El artefacto de esta sección es el comentario de clasificación. No tiene archivo propio: es un comentario en el issue de entrada, con esta forma (convención de la guía).

```markdown
**Clasificación:** <defecto | cambio chico | idea a evaluar | cambio de intención>
**Lo acordado:** <la historia o la spec, con el criterio citado entre comillas; o «ninguno»>
**Por qué:** <una o dos líneas>
**Camino:** <extensión bug | issue y PR | assess | spec nueva | spec revisada>
**Decide que entra:** <quién, y si ya lo decidió>
```

| Línea | Pregunta que la completa |
| --- | --- |
| Clasificación | ¿Cuál de las cuatro clases es, después de las tres preguntas? |
| Lo acordado | ¿Qué criterio aceptado toca el pedido, con sus palabras? Si es un defecto, ¿cuál no se cumple? |
| Por qué | ¿Qué respuesta a las tres preguntas lo puso en esa clase? Si no coincide con lo que propuso quien hizo el pedido, ¿por qué? |
| Camino | ¿Por dónde sigue? Si es una spec, ¿nueva o revisada? ([T-N14.4.3](#t-n14-4-3)) |
| Decide que entra | ¿Quién lo decide en este equipo, y lo decidió ya? |

**Lista de verificación.**
- [ ] El pedido pasó la primera mirada antes de clasificarse.
- [ ] La clase es una de las cuatro, y salió de las tres preguntas, en orden.
- [ ] Si es un defecto, el comentario cita el criterio acordado que no se cumple.
- [ ] Si lo propuesto por quien hizo el pedido no coincide con la clase, el comentario dice por qué.
- [ ] El camino es el de la clase.
- [ ] Dice quién decide que entra, con nombre o con rol, y si ya lo decidió.
- [ ] El tipo del issue y su etiqueta siguen a la clase.
- [ ] Nadie decidió que entra su propia idea.

**Fuentes.** Consultadas el 9/12/2026; la fecha vale para todo el capítulo.
- `SK`: `docs/how-to/evolving-specs.md` (entera); `docs/guides/agentic-sdlc.md` (líneas 50 a 125 y 274 a 309); `.github/ISSUE_TEMPLATE/` (las etiquetas de sus formularios); `.github/workflows/feature-assess.md` y `bug-assess.md` (enteras); `CONTRIBUTING.md` (la rúbrica y las etiquetas de veredicto); `docs/integrations/cli.md` (líneas 21 a 31); `extensions/catalog.community.json` (la entrada `gh-triage`, comunitaria).
- Ken Schwaber y Jeff Sutherland, *The Scrum Guide*, noviembre de 2020: `https://scrumguides.org/scrum-guide.html`.
- Mike Cohn, «Who Can Add Items to the Product Backlog?» (autopublicado): `https://www.mountaingoatsoftware.com/agile/who-can-add-items-to-the-product-backlog`.
- GitHub Docs, «Planning and tracking work for your team or project»: `D`/issues/tracking-your-work-with-issues/learning-about-issues/planning-and-tracking-work-for-your-team-or-project.
- Open Source Guides, «Best Practices for Maintainers» y «Leadership and Governance» (las publica GitHub; enteras): `https://opensource.guide/best-practices/` y `https://opensource.guide/leadership-and-governance/`.
- `Ejemplos/08-SDD-En-Equipo/EJ-N14.5-Clasificacion/SALIDA.md`.
- [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores), por el alcance del caso y por quién aprueba la lista.

<a id="t-n14-4-2"></a>
### T-N14.4.2 El defecto y el cambio chico: sin spec

Paso: EQ-2, las ramas «defecto» y «cambio chico» · Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: EJ-N14.5 (ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** Por dónde va un pedido que no lleva spec: el defecto, por la extensión `bug` de Spec Kit, con sus tres etapas y sus tres informes; el cambio chico, de su issue a su PR. Y qué se hace cuando, a mitad de camino, resulta que el pedido era otra cosa.

**Qué se necesita.** Un pedido ya clasificado como defecto o como cambio chico ([T-N14.4.1](#t-n14-4-1)), y saber abrir una rama y un PR ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)).

Dos de las cuatro clases no abren el ciclo de la guía 5. Eso no quiere decir que vayan sin cuidado. El defecto tiene un camino propio en Spec Kit, la extensión `bug`, que separa diagnosticar, reparar y verificar, y deja cada cosa escrita. El cambio chico no tiene herramienta: tiene el issue, el PR y la revisión de otra persona, que ya son del equipo. En los dos casos la spec no se toca, porque lo que se quiere no cambió. Esta sección sigue esos dos caminos y marca el punto donde hay que salir de ellos: cuando el arreglo empieza a cambiar lo acordado.

#### 2. Definición

**¿Por dónde va un defecto, y por dónde un cambio chico?**

**Respuesta: por fuera del ciclo de Spec Kit, y los dos con revisión: el defecto, por la extensión `bug`, que lo evalúa, lo repara y lo verifica; el cambio chico, de su issue a su PR.**

Resuelve dos gastos opuestos: abrir una spec para arreglar lo que ya estaba especificado, y arreglar sin dejar rastro. Para el defecto, la guía de Spec Kit lo dice en su primera línea: «Use this process when existing behavior is broken and you need an evidence-based diagnosis, a scoped repair, and verification against the original report. You do not need to run the SDD feature workflow first» (usá este proceso cuando un comportamiento que existe está roto y hace falta un diagnóstico con evidencia, una reparación acotada y una verificación contra el informe original; no hace falta correr antes el ciclo de una funcionalidad). Para el cambio chico, la guía de contribución del proyecto: «Small fixes can use the normal issue, pull request, review, and test process» (los arreglos chicos pueden usar el proceso normal de issue, PR, revisión y pruebas).

En el cambio chico, el issue hace de requisito. El proyecto Spec Kit lo cuenta de sus propios pedidos: lo que se necesita se anota en el issue, con su problema, sus casos de uso y sus criterios, y «For a bounded change, that may be enough; it does not have to become an SDD `spec.md`» (para un cambio acotado, eso puede alcanzar; no tiene que volverse una spec). Por eso el issue de un cambio chico se escribe igual de completo que cualquier otro ([T-N14.3.2](#t-n14-3-2)): es lo único que va a leer quien revise.

Qué cambio es chico no lo fija ninguna fuente leída con un número; lo trata [T-N8.0.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3), en la guía 5, con su cita y un dato publicado. En un equipo se suma una condición, que sale de la clasificación: el cambio chico no toca nada de lo acordado, ni el plan o las tareas de una spec, que son de su dueño ([T-N14.4.1](#t-n14-4-1)).

**Qué no es:**
- **Saltearse la revisión.** Los dos caminos terminan en un PR que otra persona revisa. Del proyecto Spec Kit: «Code changes still face conventional checks and maintainer review» (los cambios de código siguen pasando por las comprobaciones habituales y por la revisión de un mantenedor). Qué se mira en esa revisión es de [T-N14.6.3](#t-n14-6-3).
- **Un atajo para un cambio de intención.** «Es una línea» no lo vuelve chico. Si cambia un criterio acordado, va por la spec ([T-N14.4.3](#t-n14-4-3)).
- **Trabajar sin lo acordado.** Sin spec nueva no quiere decir sin spec: el defecto se mide contra la que ya existe, y esa spec no cambia ([T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2)).

**¿Qué deja escrito la reparación de un defecto, para que otra persona pueda seguirla del síntoma a la prueba?**

**Respuesta: tres informes, uno por etapa de la extensión `bug`: el diagnóstico (`assessment.md`), el registro del cambio (`fix.md`) y el resultado de la verificación (`test.md`), en la carpeta del defecto, `.specify/bugs/<slug>/`.**

Resuelve el arreglo que nadie puede revisar: un cambio en el código, sin saber qué se diagnosticó ni si el caso original se volvió a probar. La extensión es incluida y opcional, como `assess`: viene con Spec Kit y no está activa hasta que alguien la instala en el repositorio. En Spec Kit `v1.4.9` es la versión 1.0.2. Sus tres etapas son órdenes del agente, que se dan de a una en su sesión; el *slug* es el nombre corto del defecto, en minúsculas y con guiones, que comparten las tres. La tabla sale de la documentación.

| Etapa | Qué hace | ¿Toca el código? | Archivo |
| --- | --- | --- | --- |
| `assess` | Lee el informe, busca en el código dónde puede estar la causa, dice si es un defecto real y qué gravedad tiene, y propone una reparación | No | `assessment.md` |
| `fix` | Aplica la reparación propuesta, agrega o actualiza las pruebas que nombró el diagnóstico y anota qué cambió | Sí: es la única | `fix.md` |
| `test` | Repite los pasos que mostraban la falla, corre las pruebas (las que sumó `fix` y las que ya estaban) y anota el resultado | No | `test.md` |

Entre etapa y etapa hay una persona. Cuatro reglas de la extensión lo sostienen:
- **El diagnóstico se lee antes de reparar.** «Review the diagnosis and proposed remediation before asking for a fix; do not proceed with an unsupported diagnosis or a report that is not a bug» (revisá el diagnóstico y la reparación propuesta antes de pedir el arreglo; no sigas con un diagnóstico sin sustento ni con un informe que no es un defecto).
- **El diagnóstico trae un veredicto.** Uno de tres: `valid` (es un defecto), `likely valid, needs reproduction` (parece, y falta reproducirlo) o `invalid` (no lo es). Y una gravedad, de `critical` a `low`.
- **La verificación no arregla.** «This stage records evidence; it does not edit source code to make a failing test pass» (esta etapa registra evidencia; no edita el código para hacer pasar una prueba que falla). Termina en `verified` (verificado), `partial` (no se pudo verificar todo) o `failed` (queda un problema).
- **Que pasen las pruebas no alcanza.** «A passing test suite alone is not enough if the original reproduction was never exercised» (un conjunto de pruebas que pasa no alcanza si el caso original nunca se volvió a ejercitar). Lo que no se reprodujo de verdad se informa como `partial` o `not-run`, nunca como `verified`.

**Dónde queda, en un equipo (convención de la guía).** Los tres informes quedan en el repositorio de quien corrió las órdenes. La guía de la extensión pide que viajen juntos: «Keep the assessment, fix record, and test report together so a reviewer can trace the repair from symptom to evidence» (mantené juntos el diagnóstico, el registro del arreglo y el informe de pruebas, para que quien revisa pueda seguir la reparación del síntoma a la evidencia). Para que los vea el equipo, esta guía propone: el veredicto del diagnóstico, como comentario en el issue del defecto; y los tres informes, en el PR que lo repara, que es donde los lee quien revisa. Si la carpeta `.specify/bugs/` se versiona es una decisión del equipo. El proyecto Spec Kit no la versiona (deja `.specify/` fuera de git) y publica el diagnóstico como un comentario del issue; qué conviene en un equipo cerrado, en las fuentes leídas no se trata.

**Qué no es:**
- **`assess`, la extensión que evalúa ideas.** Comparten una palabra y nada más. `/speckit.bug.assess` mira si un informe describe un defecto real; las cinco órdenes de `assess` miran si una idea merece una spec ([T-N14.3.3](#t-n14-3-3)).
- **Las pruebas del proyecto.** La etapa `test` no escribe pruebas: vuelve a correr la reproducción y «any added tests», las que se agregaron. Quien las agrega es `fix`: «Add or update the tests called out in the assessment so the bug cannot regress silently» (agregá o actualizá las pruebas que nombró el diagnóstico, para que el defecto no vuelva sin que nadie lo note). Ninguna de las dos reemplaza a las pruebas que ya protegen el caso.
- **`converge`.** Esa orden contrasta el código con la spec dentro del ciclo de una funcionalidad ([T-N8.4.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-4)). La extensión `bug` trabaja fuera del ciclo, sobre un informe.

**¿Qué pasa cuando, al mirar un defecto o un cambio chico, resulta que el pedido era otra cosa?**

**Respuesta: se vuelve a clasificar: el pedido sale del camino corto y va al que le toca, con un comentario de clasificación nuevo.**

Resuelve el riesgo propio de los caminos cortos: que un cambio de intención entre al sistema disfrazado de arreglo. Las fuentes marcan tres puntos de salida:
- **En el diagnóstico.** El veredicto `invalid` cubre cuatro casos: «misuse, expected behavior, duplicate, or out of scope» (mal uso, comportamiento esperado, duplicado o fuera de alcance). Si el sistema hace lo que se acordó y quien hizo el pedido quiere otra cosa, no hay nada que reparar: hay un pedido que clasificar de nuevo.
- **En la reparación.** «If new evidence requires work outside the assessed scope, the agent must record that deviation rather than silently expanding the repair» (si aparece evidencia que pide trabajo fuera de lo diagnosticado, el agente tiene que registrar ese desvío, y no ampliar la reparación en silencio). El desvío lo lee una persona, que decide si es otro issue.
- **En el proyecto.** De cómo trabaja el propio Spec Kit con sus defectos: «a newly discovered need can feed the next planning cycle instead of being folded into a repair» (una necesidad que se descubre puede alimentar el próximo ciclo de planificación, en vez de meterse dentro de una reparación).

Para el cambio chico vale lo mismo, y es una inferencia de esta guía (Inf.), sobre una regla de Spec Kit: «Do not leave a lower-level change in tasks or code contradicting a spec that is meant to remain trustworthy» (no dejes un cambio de nivel más bajo, en las tareas o en el código, contradiciendo una spec en la que se tiene que poder confiar). Si quien revisa el PR de un cambio chico encuentra que cambia un criterio acordado, el PR se frena y el pedido se clasifica de nuevo.

**Qué no es:**
- **Un error de quien clasificó.** La primera clasificación se hace con lo que el pedido cuenta; el diagnóstico sabe más. Corregirla es parte del camino.
- **«Ya que estamos».** Ampliar el arreglo para meter lo nuevo es lo que la regla del desvío busca impedir.
- **Cerrar el issue y abrir otro sin enlazarlos.** El comentario nuevo dice de dónde viene el cambio de clase.

El artefacto que deja esta sección es un PR que repara o cambia sin tocar la spec, con su issue y, si era un defecto, con sus tres informes. La pregunta siguiente trata la clase que sí toca la spec: si el cambio abre una carpeta nueva o corrige la que ya está ([T-N14.4.3](#t-n14-4-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Da dos caminos cortos, con su punto de salida: lo que no cambia lo acordado no espera una spec | C1: abajo |
| E2 | Un defecto del alta de bacheo, cuando esté entregada, sigue el mismo camino que el del ejemplo; el caso de «cambio que parece chico» de la parte 4 es del bacheo | — |
| E1 · No aplica como escenario propio | El alta de tramo aparece como lo entregado: el defecto del ejemplo es contra su cuarto criterio | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia. La extensión `bug` existe sólo en la línea C: es de Spec Kit. En la línea tradicional (B), el defecto se repara con lo que ya da el entorno, el issue, la rama corta y el PR revisado ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)), y nada obliga a dejar el diagnóstico y la verificación escritos. El cambio chico va igual en las dos.

#### 4. Ejemplos concretos

**EJ-N14.5 (ver la apertura).** De él, esta sección usa el pedido 1, `pedido-1-defecto.md`, que [T-N14.4.1](#t-n14-4-1) clasificó como defecto:

```markdown
# El alta acepta un tramo que termina donde empieza

<!-- Issue #31. ILUSTRATIVO: el pedido es inventado, para tener un defecto que clasificar.
     No describe el comportamiento de ningún ejemplo de las guías: nadie corrió esta carga. -->

### Problema

Al dar de alta un tramo, el sistema aceptó uno con la progresiva de destino igual a la de origen. El tramo quedó registrado con 0 km de largo y aparece en la lista de tramos de su ruta. La persona de carga se había equivocado al escribir el destino, y esperaba que el sistema se lo rechazara.

### Casos de uso

1. La persona de carga da de alta el tramo `RN99990040`, pavimentado, de 20 a 20 km. Hoy queda registrado. Tendría que rechazarse.

### Criterios de aceptación

- Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.

### Clase de pedido (propuesta)

Defecto: el sistema no hace lo que se acordó

### De dónde sale

Lo encontró la persona de carga de planeamiento, al probar el alta de tramo ya entregada. Lo anotó Carla, del equipo, con los datos que ella le dio.

### Contexto

El criterio es el cuarto de la historia HC-2 del caso de estudio, la del alta de tramo (`#12`, entregado). Para reproducirlo: entrar con un usuario de carga y dar de alta el tramo `RN99990040`, con superficie pavimentada, origen 20 y destino 20.
```

Tiene lo que la primera etapa de la extensión pide: «Provide the symptom, reproduction steps, and expected behavior» (el síntoma, los pasos para reproducirlo y el comportamiento esperado). El comportamiento esperado no lo inventa quien informa: es el criterio acordado, citado.

**Las órdenes.** Son las de la guía de la extensión, con el pedido del caso. La primera va en la terminal, en la raíz del repositorio, y lo único que hace es instalar la extensión:

```bash
specify extension add bug
```

Las otras tres van en la sesión del agente, de a una, leyendo lo que dejó la anterior:

```text
/speckit-bug-assess "El alta de tramo acepta un tramo con la progresiva de destino igual a la de origen: RN99990040, pavimentado, de 20 a 20 km, queda registrado. Tendría que rechazarse: es el cuarto criterio del alta de tramo." slug=alta-tramo-destino-igual-origen
/speckit-bug-fix slug=alta-tramo-destino-igual-origen
/speckit-bug-test slug=alta-tramo-destino-igual-origen
```

Según la documentación, al terminar hay tres archivos en `.specify/bugs/alta-tramo-destino-igual-origen/`. El pedido es inventado, y ninguna orden lo comprobó contra el código de los ejemplos: qué veredicto daría la primera etapa sobre ese código es SIN VERIFICAR.

**Qué mirar cuando se corra.** Tres cosas, que salen de las reglas de la parte 2 y no anticipan el resultado:
- en `assessment.md`, el veredicto, y si los pasos para reproducir se encontraron o quedaron marcados como pregunta;
- en `fix.md`, si hay un desvío anotado respecto del diagnóstico;
- en `test.md`, el veredicto, y si el caso original, el tramo de 20 a 20 km, se volvió a probar.

**El recorrido del issue `#31` (ILUSTRATIVO).** No sale de un repositorio: es un esquema, con personas inventadas, para ver quién hace qué. Se captura con la publicación, en EJ-N14.7.

| Paso | Quién | Qué queda |
| --- | --- | --- |
| Entra por el formulario | Carla | El issue, con `needs-triage` |
| Primera mirada y clasificación | Quien coordina | Sin `needs-triage`; tipo `bug`, etiqueta `tramos` y el comentario de clasificación, con el criterio de HC-2 citado |
| Asignación | Quien coordina | Asignado a Carla. Ana, dueña de la spec del alta de tramo, va a revisar |
| Diagnóstico | Carla, con su agente | `assessment.md`; el veredicto, comentado en el issue |
| Reparación y verificación | Carla, con su agente | `fix.md` y `test.md`, en una rama corta |
| PR | Carla lo abre; Ana lo revisa | El PR, con los tres informes y la palabra que cierra el issue al fusionar ([T-N14.6.2](#t-n14-6-2)) |
| Fusión | Ana aprueba; Carla fusiona | El cambio en la rama por defecto, que es la rama principal del repositorio, y `#31` cerrado |

En ningún paso cambia la spec del alta de tramo: el criterio ya decía lo que el sistema tenía que hacer. Que revise la dueña de esa spec es una propuesta de esta guía (convención de la guía): es quien mejor conoce lo acordado.

**Un cambio chico y uno que lo parece (ILUSTRATIVO).** Dos pedidos inventados, para ver la diferencia:

| Pedido | ¿Toca lo acordado? | Clase | Camino |
| --- | --- | --- | --- |
| `#34` «El README no dice cómo levantar la base de pruebas» | No: ningún criterio habla del README | Cambio chico | Issue, rama corta y PR que otra persona revisa; tipo `task` |
| «Que el área de un bacheo admita cero, para los que todavía no se midieron» | Sí: HC-5 dice «Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza» | Cambio de intención, aunque en el código sea una comparación | La spec ([T-N14.4.3](#t-n14-4-3)) |

#### 5. Preguntas guía

- Te asignan el issue `#31`. Antes de correr `/speckit.bug.fix`, ¿qué tenés que haber leído, y qué veredicto te frena?
  *Pista:* las dos primeras reglas del segundo bloque de la parte 2.
- En `test.md` el veredicto es `verified`, y el informe cuenta que corrieron todas las pruebas del proyecto. No dice nada del tramo de 20 a 20 km. ¿Alcanza para aprobar el PR? ¿Qué regla lo dice?
  *Pista:* la cuarta regla del segundo bloque de la parte 2.
- Reparando `#31`, el agente anota un desvío: «el panel tampoco valida que el origen sea menor que el largo de la ruta». Ningún criterio lo pide. ¿Qué hacés con eso, y dónde lo dejás escrito?
  *Pista:* el tercer bloque de la parte 2, y la primera pregunta de la clasificación ([T-N14.4.1](#t-n14-4-1)).
- Un compañero abre un PR «chico»: cambia el mensaje de rechazo del alta. ¿Qué mirás en lo acordado antes de aprobarlo como cambio chico?
  *Pista:* la tabla «un cambio chico y uno que lo parece», en la parte 4, y los criterios de HC-2 en `lo-acordado.md`.
- ¿Cuándo no aplica? Cuando el pedido cambia lo que se quiere, por poco que sea: va a la spec ([T-N14.4.3](#t-n14-4-3)). Y cuando no está claro que valga la pena: es una idea, y se evalúa antes ([T-N14.3.3](#t-n14-3-3)).
  *Pista:* las tres preguntas de [T-N14.4.1](#t-n14-4-1).

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía), sobre las reglas de la extensión.

| Malo | Bueno |
| --- | --- |
| Un PR «arreglo del alta», sin issue ni diagnóstico | El issue con el criterio citado, y el PR con los tres informes |
| Correr `fix` sin leer `assessment.md` | Leer el diagnóstico y su veredicto antes de pedir la reparación |
| «Pasan todas las pruebas», y el caso original sin probar | `test.md` muestra el caso original vuelto a ejercitar |
| Arreglar el defecto y, de paso, agregar una validación que nadie pidió | Anotar el desvío y abrir otro issue, que se clasifica aparte |
| «Es chico, lo fusiono yo» | El cambio chico con su issue y la revisión de otra persona |
| Tocar la spec «para que coincida con el arreglo» | La spec queda como estaba: el arreglo vuelve el código a lo acordado |

**Antipatrones.** Reparar sin reproducir; tomar el veredicto del agente por una aprobación; usar el camino del defecto para lo que el sistema nunca prometió; abrir una spec para corregir una errata; dejar los informes en una máquina donde quien revisa no los ve; dar por chico un cambio sin mirar lo acordado.

**Puntos clave.**
- El defecto y el cambio chico no abren el ciclo, y los dos terminan en un PR que otro revisa.
- La extensión `bug` tiene tres etapas y deja tres informes; sólo `fix` toca el código.
- Entre etapa y etapa lee una persona. Un diagnóstico `invalid` no se repara.
- Verificar es volver a probar el caso original, no sólo correr las pruebas.
- Si el arreglo empieza a cambiar lo acordado, el pedido se clasifica de nuevo.

#### 7. Anexo

El artefacto de esta sección es la carpeta del defecto, con sus tres informes. No es una plantilla de la guía: es la forma que cada orden le manda escribir al agente. Acá se comenta el primero, `assessment.md`, que es el que se lee antes de reparar. Se copia de la orden, en `v1.4.9`, sin su sangría.

```markdown
# Bug Assessment: <short title>

- **Slug**: <BUG_SLUG>
- **Created**: <ISO 8601 date>
- **Source**: <URL or "pasted text">
- **Verdict**: valid | likely valid, needs reproduction | invalid
- **Severity**: critical | high | medium | low

## Report (verbatim or summarized)

<Quoted/condensed report content. If a URL was fetched, include the title and a short excerpt; link the URL.>

## Symptom

<One or two sentences describing the observed behavior and the expected behavior.>

## Reproduction

1. <step>
2. <step>
3. <step>

<Mark unknowns as [NEEDS CLARIFICATION: …].>

## Suspected Code Paths

- `path/to/file.py:42` — <why>
- `path/to/other.ts:func()` — <why>

## Root Cause Hypothesis

<One paragraph. State confidence: high / medium / low.>

## Proposed Remediation

**Preferred**: <one or two paragraphs describing the change.>

**Alternatives** (optional):
- <alternative + trade-off>

**Files likely to change**:
- `path/to/file.py`
- `path/to/test_file.py`

**Tests to add or update**:
- <test description>

## Risks & Considerations

- <risk>
- <risk>

## Open Questions

- [NEEDS CLARIFICATION: …]
```

| Parte de `assessment.md` | Pregunta que la completa |
| --- | --- |
| Verdict | ¿Es un defecto, parece serlo y falta reproducirlo, o no lo es? |
| Severity | ¿Qué tan grave es, por a quién afecta y cuánto? |
| Symptom | ¿Qué hace el sistema, y qué tenía que hacer según lo acordado? |
| Reproduction | ¿Con qué pasos se ve la falla? ¿Qué quedó sin saber? |
| Suspected Code Paths | ¿En qué archivos puede estar la causa, y por qué? |
| Root Cause Hypothesis | ¿Cuál se cree que es la causa, y con cuánta confianza? |
| Proposed Remediation | ¿Qué cambio se propone, en qué archivos y con qué pruebas? |
| Risks & Considerations | ¿Qué puede romper la reparación? |
| Open Questions | ¿Qué hay que preguntarle a una persona antes de reparar? |

**Lista de verificación** para revisar una reparación ajena:
- [ ] El issue cita el criterio acordado que no se cumplía.
- [ ] `assessment.md` tiene veredicto `valid`, o se reprodujo el caso antes de reparar.
- [ ] Alguien leyó el diagnóstico antes de la reparación.
- [ ] `fix.md` no anota desvíos, o cada desvío tiene su issue.
- [ ] `test.md` muestra el caso original vuelto a probar, y su veredicto es `verified`.
- [ ] El PR trae los tres informes y cierra el issue.
- [ ] La spec no cambió.
- [ ] Quien aprobó el PR no es quien lo abrió.

**Fuentes.**
- `SK`: `docs/guides/bugfix.md` (entera); `docs/reference/agentic-bugfix.md` (entera); `extensions/bug/README.md` (entero), `extension.yml` y sus tres órdenes, `speckit.bug.assess.md`, `speckit.bug.fix.md` y `speckit.bug.test.md` (enteras); `docs/guides/agentic-sdlc.md` (líneas 50 a 125, 196 a 205 y 274 a 309); `docs/how-to/evolving-specs.md` (entera); `CONTRIBUTING.md` (líneas 204 a 216); `.github/workflows/bug-assess.md` (entera).
- `Ejemplos/08-SDD-En-Equipo/EJ-N14.5-Clasificacion/`, por el pedido 1.

<a id="t-n14-4-3"></a>
### T-N14.4.3 Spec nueva o spec revisada

Paso: EQ-2, la rama «cambio de intención», hacia EQ-4 (la spec, con su dueño y su rama: [T-N14.5.1](#t-n14-5-1)); y la vuelta ↺ · Marca PPS: sin fuente en el Plan · Escenarios: E7, E2 · Ejemplos: EJ-N14.5 (ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir, frente a un cambio de intención, si abre una carpeta nueva en `specs/` o corrige la spec que ya existe; a distinguir el caso de la spec en curso del de la spec entregada; y a decir quién lleva el cambio, con qué issue, qué rama y qué PR.

**Qué se necesita.** Un pedido clasificado como cambio de intención ([T-N14.4.1](#t-n14-4-1)), y los cuatro modelos para conservar las specs ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2), guía 5).

Un cambio de intención va a una spec. Falta decir a cuál. La guía 5 lo resolvió para una sola persona, que revisó su spec y siguió ([T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2)). En un equipo la pregunta pesa más, porque la respuesta decide quién trabaja: una spec nueva es una unidad más para repartir, y una spec revisada vuelve a su dueño. Spec Kit admite las dos salidas y deja la regla en manos del equipo. Esta sección dice de qué depende la decisión, qué cambia si la spec todavía no se entregó, y qué propone esta guía para el reparto.

#### 2. Definición

**¿El cambio abre una carpeta nueva o corrige la spec que ya está?**

**Respuesta: lo decide la convención de persistencia del equipo: la regla, elegida y escrita por el equipo, que dice qué se hace con una spec después de entregarla. Spec Kit admite las dos salidas y no trae ninguna por defecto.**

Resuelve que cada persona no haga lo suyo con las specs viejas. La guía de Spec Kit para cambiar una spec lo deja en esa regla: «Follow the team's chosen persistence convention when deciding whether to create a new feature directory or revise retained artifacts» (seguí la convención de persistencia que eligió el equipo para decidir si se crea una carpeta de funcionalidad nueva o se revisan los artefactos conservados). Y da las dos salidas en la misma frase: «Use `/speckit.specify` to create a new feature directory under `specs/`, or revise an existing spec».

Los cuatro modelos de persistencia los enseña la guía 5 ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)); de la página que los describe: «None is the default, and none is required by Spec Kit» (ninguno viene por defecto y ninguno es obligatorio). Acá importa una sola columna: adónde manda cada uno un cambio de intención sobre algo ya entregado.

| Si el equipo eligió | El cambio va a | Con palabras de Spec Kit |
| --- | --- | --- |
| *Flow-forward* | Una carpeta nueva. La anterior queda como historia y no se toca | «the team creates a new feature directory instead of mutating the existing `spec.md`, `plan.md`, or `tasks.md`» |
| *Living spec* | La spec que existe: primero `spec.md`, y después se regeneran (se vuelven a generar) el plan y las tareas | «updating it first when intended behavior changes, then regenerating or revising `plan.md` and `tasks.md` from that source» |
| *Flow-back* | La spec que existe, o cualquiera de sus artefactos, que después se reconcilian: se vuelven a poner de acuerdo entre sí | «accepted discoveries can inform maintenance edits to any artifact» |
| *Constitution-only* | Una carpeta nueva (Inf.): la anterior ya se retiró del repositorio, y el contexto sale de los requisitos que el equipo mantiene en otro lugar | «the team retires them from the repository's maintained content» |

Con *flow-forward*, la carpeta nueva tiene que decir de cuál viene: «Use clear feature names or cross-links when a new directory supersedes or extends earlier work» (usá nombres claros o enlaces cruzados cuando una carpeta nueva reemplaza o amplía un trabajo anterior).

**Qué no es:**
- **Una opción de la herramienta.** «The model is a team convention, not a CLI setting»: no hay nada que configurar en Spec Kit. Se escribe en la constitución o en las notas de incorporación del equipo.
- **Una decisión de cada pedido.** El equipo elige una vez, y el pedido la aplica. La misma página admite modelos distintos en áreas distintas, «as long as contributors know which one applies» (mientras quienes contribuyen sepan cuál rige).
- **La deriva.** La deriva es lo que queda cuando un cambio no llegó a todos los artefactos ([T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2)). La convención dice por dónde entra el cambio, antes de que haya deriva.

**Cambia un requisito cuando la spec todavía no se entregó: ¿por dónde entra el cambio?**

**Respuesta: por la spec en curso, antes que por el código: primero `spec.md`, y después el plan y las tareas. Es la vuelta ↺ de la lámina. La convención de persistencia todavía no se aplica, porque rige después de entregar.**

Resuelve el caso más frecuente en un equipo: el pedido llega mientras alguien está construyendo. «Entregada» quiere decir, en este capítulo, que el PR de la spec se fusionó. Antes de eso, la página de los modelos lo separa con claridad: la persistencia es qué se conserva y se mantiene «**after delivery**», y «Discoveries and artifact reconciliation can occur during delivery under any model; their timing does not define the persistence strategy» (los hallazgos y la reconciliación de artefactos pueden darse durante la entrega con cualquier modelo; cuándo ocurren no define la estrategia de persistencia). Que de ahí se siga «la convención no se aplica todavía» es una inferencia de esta guía (Inf.).

El orden lo da el material de formación de Microsoft sobre Spec Kit (proveedor): «If requirements change during development, update spec.md first, then regenerate or update plan.md and tasks.md accordingly. Commit the updated artifacts separately from code changes to maintain clarity about what changed and why» (si los requisitos cambian durante el desarrollo, actualizá primero `spec.md`, y después regenerá o actualizá `plan.md` y `tasks.md`; hacé el commit de esos artefactos aparte del commit del código, para que se vea qué cambió y por qué). Cómo baja el cambio por el plan, las tareas y `analyze` es de la guía 5 ([T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2)). En un equipo se suman tres cosas:

- **Lo lleva el dueño de la spec,** en la rama de esa spec ([T-N14.5.1](#t-n14-5-1)). Nadie más edita una spec en curso.
- **Un comentario en el issue no alcanza.** El agente local trabaja con lo que está en el repositorio: la spec, el plan y las tareas ([T-N8.3.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-3)). Un requisito que quedó sólo en un comentario no existe para él; es una inferencia de esta guía (Inf.). Para Copilot, el agente en la nube al que GitHub deja asignar un issue (que no es el agente local de esta guía), lo dice GitHub Docs: «After assigning the issue, Copilot will not be aware of, and therefore won't react to, any further comments that are added to the issue. If you have more information, or changes to the original requirement, add this as a comment in the pull request that Copilot raises» (después de asignarle el issue, Copilot no se entera de los comentarios nuevos; un cambio del requisito va como comentario en el PR que Copilot abre). Esa función está en vista previa al 9/12/2026: «This feature is in public preview and subject to change».
- **La spec cambiada se valida de nuevo.** Quien validó la primera versión mira lo que cambió ([T-N14.3.4](#t-n14-3-4)). Es una propuesta de esta guía (convención de la guía).

**Qué no es:**
- **Un defecto.** Si el código en curso no cumple la spec, se corrige el código. Acá cambia lo que se quiere.
- **Permiso para cambiar el código primero.** La regla de Spec Kit lo prohíbe: un cambio en las tareas o en el código no puede contradecir una spec en la que se tiene que poder confiar (la cita, en [T-N14.4.2](#t-n14-4-2)).
- **Una razón para meter todo pedido nuevo en la spec que esté abierta.** Lo que amplía, y no corrige, puede ir aparte (el bloque que sigue).

**¿Quién lleva el cambio, y con qué issue, qué rama y qué PR?**

**Respuesta: depende de la salida: una spec nueva es una unidad nueva de reparto, con su issue padre, su rama, su PR y su dueño; una spec revisada vuelve a su dueño (convención de la guía).**

Resuelve lo que no tratan las dos páginas leídas de Spec Kit, la de cambiar una spec y la de conservarlas: dicen qué archivo cambia, no quién lo cambia (en ninguna de las dos aparecen «who», «owner» ni «assign»). La convención de esta guía para repartir («una spec, un issue padre, una rama, un PR y un dueño con su agente») se enseña en [T-N14.5.1](#t-n14-5-1), con sus matices y lo que tiene en contra. El issue padre es el issue que representa a la spec entera. Aplicada al cambio de intención, da esto:

| Salida | Issue | Rama y PR | Quién lo lleva |
| --- | --- | --- | --- |
| Spec nueva | El issue del pedido pasa a ser el issue padre de la spec nueva | Propios | A quien se le asigne; puede ser otra persona |
| Spec revisada, en curso | El issue del pedido se enlaza al issue padre de esa spec | Los de esa spec | Su dueño |
| Spec revisada, ya entregada | El issue del pedido | Nuevos, sobre la carpeta que ya existe | A quien se le asigne; el dueño original revisa |

Con una spec en curso hay que elegir entre las dos primeras filas, y ninguna fuente leída da el criterio. Esta guía propone uno (convención de la guía):
- **Si el pedido corrige un criterio ya escrito en esa spec,** o no se puede entregar sin ella, se revisa la spec en curso.
- **Si el pedido agrega comportamiento con criterios propios,** que se puede entregar y revisar después, va a una spec nueva, que espera a la primera. Así el PR en curso no crece, y sigue teniendo un solo propósito ([T-N14.6.1](#t-n14-6-1)).

**Qué no es:**
- **Pasar las tareas a issues.** Eso es `taskstoissues`, y trabaja dentro de una spec ([T-N14.5.3](#t-n14-5-3)).
- **Una regla de Spec Kit o de GitHub.** La tabla y el criterio son de esta guía, y no están probados con un equipo.
- **Un cambio de dueño por la puerta de atrás.** Que el cambio lo lleve otra persona se decide al asignar, a la vista, no editando la spec de otro.

El artefacto que deja esta sección es la decisión, anotada en el comentario de clasificación: «spec nueva» o «spec revisada», y cuál. El capítulo siguiente la usa para repartir: quién toma la spec, y cómo queda a la vista ([U-N14.5](#u-n14-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Dice adónde va un cambio de intención y quién lo lleva, antes de volver al ciclo | C1: abajo |
| E2 | El pedido 3 del ejemplo, modificar un bacheo, llega con la spec del alta de bacheo en curso: es el caso de la segunda pregunta | — |
| E1 · No aplica como escenario propio | El alta de tramo, ya entregada, sirve para el caso contrario: un cambio sobre ella sí pasa por la convención de persistencia | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia. La convención de persistencia existe sólo en la línea C, porque sólo ahí hay specs que conservar. En la línea tradicional (B), el cambio de intención es una historia nueva o una historia corregida en la lista priorizada (guía 3, [T-N7.5.2](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-2)); que las dos líneas resuelvan lo mismo con otro recipiente es una inferencia de esta guía (Inf.).

#### 4. Ejemplos concretos

**EJ-N14.5 (ver la apertura).** De él, esta sección usa el pedido 3, `pedido-3-cambio-de-intencion.md`, que [T-N14.4.1](#t-n14-4-1) clasificó como cambio de intención:

```markdown
# Falta poder corregir un bacheo y marcarlo reparado

<!-- Issue #33. ILUSTRATIVO: el pedido es inventado. Sus criterios son los de la historia HC-6 del caso de estudio. -->

### Problema

Al leer la spec del alta de bacheo para validarla, la persona de carga preguntó cómo corrige un área que cargó mal y cómo anota que un bacheo ya se reparó. La spec no lo dice: con lo que está escrito, un bacheo queda para siempre como se cargó, y en el inventario todos figuran como detectados.

### Casos de uso

1. La persona de carga corrige el área de un bacheo ya cargado.
2. La persona de carga marca reparado un bacheo detectado.
3. La persona de carga intenta marcar reparado un bacheo que ya lo está, y el sistema lo rechaza.

### Criterios de aceptación

- Dado el bacheo del conjunto de ejemplo, cuando corrijo su área a 2,10 m², entonces la consulta muestra el área nueva.
- Dado un bacheo detectado, cuando lo marco reparado, entonces su estado pasa a reparado.
- Dado un bacheo ya reparado, cuando intento marcarlo reparado otra vez, entonces el sistema lo rechaza.

### Clase de pedido (propuesta)

Defecto: el sistema no hace lo que se acordó

### De dónde sale

Lo necesita la persona de carga de planeamiento, que lo ve como una falla: «si cargo mal el área, no la puedo corregir». Lo relevó Carla, del equipo, en la reunión donde se validó la spec del alta de bacheo. Es la historia HC-6 del caso de estudio.

### Contexto

El alta de bacheo (`#15`) está en curso: su spec está validada y su PR no se abrió. Este pedido usa el bacheo que esa spec crea.
```

**La decisión, hoy.** La spec del alta de bacheo está en curso: la convención de persistencia no se aplica todavía, y hay que elegir entre revisar esa spec o abrir otra. Las dos salidas, lado a lado (ILUSTRATIVO: es un análisis de esta guía, no una corrida):

| | Revisar la spec en curso | Abrir una spec nueva |
| --- | --- | --- |
| Qué se hace | Bruno agrega la historia a su `spec.md`, y después rehace el plan y las tareas | `#33` pasa a ser el issue padre de «modificar un bacheo», con su rama y su PR |
| Quién | Bruno | A quien se le asigne |
| Qué espera a qué | Nada nuevo: todo va en el PR de `#15` | `#33` queda bloqueado por `#15`: no hay bacheo que modificar hasta que exista el alta |
| Qué cuesta | El PR de `#15` crece y se demora; la spec ya validada se valida otra vez | Una spec más para escribir, validar y revisar |

Con el criterio de la parte 2, el pedido va a una spec nueva: no corrige ningún criterio del alta, trae tres criterios propios y se puede entregar después. Si en esa misma reunión la persona de carga hubiera dicho «un bacheo no nace detectado: nace sin confirmar», el pedido tocaría el primer criterio de HC-5, y la salida sería la otra: revisar la spec en curso, primero `spec.md`.

La decisión cierra el comentario de clasificación de `#33`. En el archivo del ejemplo, la línea del camino dice «spec, nueva o revisada», porque esa pregunta es de esta sección; en el issue queda así (ILUSTRATIVO):

```markdown
**Camino:** spec nueva; bloqueada por `#15`
```

**Las órdenes de cada salida.** Son las del ciclo de la guía 5.

- **Spec nueva.** Quien la lleva corre `/speckit.specify` con el pedido ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). El nombre y el número de la carpeta nueva los pone Spec Kit, y con dos personas trabajando a la vez pueden chocar (Inf.): se trata en [T-N14.5.2](#t-n14-5-2).

```text
/speckit-specify Modificar un bacheo: la persona de carga corrige el área de un bacheo ya cargado y lo marca reparado. Un bacheo reparado no se puede marcar reparado otra vez. Usa el bacheo que crea el alta de bacheo.
```

- **Spec revisada, en curso.** El dueño edita su `spec.md` y hace el commit de ese cambio solo. Después baja por el ciclo, en el orden de la guía de Spec Kit, que en dos pasos da a elegir entre correr la orden o revisar el archivo a mano, para el plan y para las tareas (la cita, en [T-N14.4.1](#t-n14-4-1)); el último es `/speckit.analyze`. Con una spec a medio construir, la elección pesa, y la misma guía lo avisa: «Preserve important implementation rationale before replacing derived artifacts» (conservá las razones de implementación que importan antes de reemplazar los artefactos derivados). Qué pasa con las tareas ya marcadas como hechas cuando `tasks.md` se vuelve a generar es SIN VERIFICAR. Si el dueño elige regenerar, las órdenes son:

```text
/speckit-plan
/speckit-tasks
/speckit-analyze
```

**Más adelante, con el alta de bacheo entregada (ILUSTRATIVO).** Un pedido inventado, para ver la convención de persistencia en acción: «Que el área de un bacheo admita cero, para los que todavía no se midieron». Es el cambio «que parece chico» de [T-N14.4.2](#t-n14-4-2): contradice el tercer criterio de HC-5. Ahora sí decide la convención del equipo:

| Si el equipo eligió | Qué se hace con el pedido |
| --- | --- |
| *Flow-forward* | Una carpeta nueva en `specs/`, que nombra a la del alta de bacheo y dice qué criterio reemplaza. La carpeta vieja no se toca |
| *Living spec* | Se edita el tercer criterio en el `spec.md` del alta de bacheo, y se regeneran el plan y las tareas |

En la guía 5 hay un caso corrido en el que el cambio entró revisando la spec que existía: el alta de bacheo pidió consultar un tramo por su código, y eso se resolvió en la spec del alta de tramo ([T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2), con EJ-N8.9 (AC, guía 5)). La guía 5 no le pone a ese camino el nombre de un modelo.

#### 5. Preguntas guía

- Tu equipo no escribió ninguna convención de persistencia, y llega un cambio sobre una funcionalidad entregada hace un mes. ¿Qué se decide primero, el pedido o la convención? ¿Qué tres preguntas hay que responder?
  *Pista:* la plantilla de la parte 7.
- Bruno está a mitad de las tareas del alta de bacheo y le llega este pedido: «la progresiva del bacheo se carga en metros, no en kilómetros». ¿Spec nueva o spec revisada? ¿Qué archivo toca primero?
  *Pista:* el criterio del tercer bloque de la parte 2, y la respuesta del segundo.
- Para ganar tiempo, alguien deja el cambio de un requisito como comentario en el issue y sigue con `/speckit.implement`. ¿Qué va a leer el agente, y qué no?
  *Pista:* «Un comentario en el issue no alcanza», en el segundo bloque de la parte 2.
- Con *flow-forward*, abrís una carpeta nueva que cambia un criterio de otra. ¿Qué tiene que decir la nueva para que, en seis meses, alguien sepa cuál manda?
  *Pista:* la cita que sigue a la tabla del primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el pedido no es un cambio de intención: el defecto y el cambio chico no tocan ninguna spec ([T-N14.4.2](#t-n14-4-2)). Y cuando es la primera spec de una funcionalidad que nadie especificó: ahí no hay nada que revisar.
  *Pista:* la clasificación de [T-N14.4.1](#t-n14-4-1).

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Lo agrego a la spec de Bruno, total está abierta» | «No corrige nada del alta y tiene criterios propios: spec nueva, bloqueada por `#15`» |
| Cambiar el código y después «emprolijar» la spec | Primero `spec.md`, con su commit; después el plan, las tareas y el código |
| El cambio de requisito, en un comentario del issue | El cambio, en la spec; el issue lo enlaza |
| Una carpeta nueva que no dice de cuál viene | La carpeta nueva nombra a la anterior y el criterio que reemplaza |
| Cada persona decide si edita o abre carpeta | La convención está escrita, y el comentario de clasificación la aplica |
| Editar la spec en curso de otra persona | El cambio lo lleva su dueño, o se asigna a la vista |

**Antipatrones.** Decidir la convención de persistencia en medio de un pedido urgente; revisar una spec entregada cuando el equipo eligió *flow-forward*; agrandar una spec en curso hasta que su PR no se puede revisar; abrir una spec nueva para corregir una palabra de otra; dar por validada una spec que cambió después de validarse.

**Puntos clave.**
- Spec nueva o spec revisada lo decide la convención de persistencia del equipo; Spec Kit no trae una por defecto.
- Esa convención rige después de entregar. Con la spec en curso, el cambio entra por su `spec.md`, primero, y lo lleva su dueño.
- Un requisito que quedó en un comentario no llega al agente: tiene que estar en la spec.
- Spec nueva, unidad nueva de reparto; spec revisada, vuelve a su dueño. Es convención de esta guía.
- Lo que corrige un criterio escrito revisa la spec; lo que agrega criterios propios puede ir aparte.

#### 7. Anexo

El artefacto de esta sección es la convención de persistencia del equipo. No tiene archivo propio en esta guía: es un párrafo en la constitución del proyecto o en las notas de incorporación del equipo, que es donde Spec Kit dice que se escriba. Este es un párrafo modelo (convención de la guía); lo que va entre `< >` lo elige el equipo.

```markdown
## Cómo se conservan y se cambian las specs

- **Después de entregar, queda en el repositorio:** <las carpetas de `specs/` | sólo la constitución; los requisitos que duran quedan en …>.
- **Una carpeta de spec entregada es:** <un registro que no se toca: un cambio de intención abre una carpeta nueva, que nombra a la anterior | un área de trabajo: el cambio se hace sobre su `spec.md`>.
- **Si los artefactos de una spec no coinciden, manda:** <`spec.md`, y el plan y las tareas se regeneran | ninguno: se reconcilian entre los tres>.
- **Modelo, con el nombre de Spec Kit:** <flow-forward | living spec | flow-back | constitution-only>.
- **Un cambio de intención sobre una spec en curso:** entra primero por su `spec.md`, y lo lleva su dueño. Si agrega criterios propios que se pueden entregar después, va a una spec nueva.
- **Quién cambia esta convención:** <el equipo, con un PR sobre este archivo>.
```

Las tres primeras líneas responden, en orden, las tres preguntas con que Spec Kit propone elegir el modelo; la cuarta le pone nombre a lo que salió.

| Línea | Pregunta que la completa |
| --- | --- |
| Después de entregar, queda en el repositorio | De Spec Kit, traducida: ¿los artefactos de una funcionalidad terminada se quedan en el repositorio? Si no, ¿dónde viven los requisitos y las decisiones que duran, y los artefactos se archivan o se descartan? |
| Una carpeta de spec entregada es | De Spec Kit: si se quedan, ¿las carpetas terminadas son registros históricos o áreas de trabajo editables? |
| Si los artefactos no coinciden, manda | De Spec Kit: ¿un `spec.md` conservado es la única fuente de verdad, o `plan.md` y `tasks.md` pueden valer lo mismo? |
| Modelo | ¿Cuál de los cuatro de [T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2) describe esas tres respuestas? |
| Un cambio sobre una spec en curso | De esta guía: ¿quién edita una spec que todavía no se entregó, y cuándo conviene una spec aparte? |
| Quién cambia esta convención | De esta guía: ¿cómo se cambia la regla sin que cada uno la cambie por su cuenta? |

**Lista de verificación.**
- [ ] La convención de persistencia está escrita, y el comentario de clasificación dice cuál se aplicó.
- [ ] Se miró si la spec que toca el pedido está en curso o entregada.
- [ ] Si está en curso, el cambio entró por `spec.md`, con su commit aparte, antes que por el código.
- [ ] Si es una carpeta nueva, nombra a la anterior y dice qué amplía o qué reemplaza.
- [ ] El cambio del requisito está en la spec, no sólo en un comentario.
- [ ] La spec que cambió se validó de nuevo.
- [ ] El issue del pedido quedó enlazado al issue padre que corresponde.
- [ ] Nadie editó la spec en curso de otra persona.

**Fuentes.**
- `SK`: `docs/how-to/evolving-specs.md` y `docs/how-to/persisting-specs.md` (enteras).
- Microsoft Learn, «Scale spec-driven development for team collaboration» (proveedor: material de formación): `https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration`.
- GitHub Docs, «Using Copilot in the cloud on GitHub» (vista previa): `D`/copilot/how-tos/use-copilot-agents/cloud-agent/use-cloud-agent-on-github.
- `Ejemplos/08-SDD-En-Equipo/EJ-N14.5-Clasificacion/`, por el pedido 3.

<a id="u-n14-5"></a>
## U-N14.5 Repartir: una spec, un issue, un dueño con su agente

Marca PPS: sin fuente en el Plan

**Qué es.** Hay dos funcionalidades para construir, el alta de tramo y el alta de bacheo, y dos personas, cada una con su agente. Spec Kit no dice quién toma cada una ([U-N14.1](#u-n14-1)), y GitHub da las piezas para anotarlo sin ordenarlas ([U-N14.2](#u-n14-2)). Este capítulo propone una manera de repartir: cada spec tiene un issue padre, una rama, un PR y un dueño con su agente. Es una convención de esta guía. Está armada con piezas que sí salen de fuentes, pero ninguna fuente leída la enuncia así, y no está probada con un equipo. Por eso el capítulo la enseña en tres pasos: qué dice, qué tiene en contra, y cómo se llevan las tareas cuando en una spec trabaja más de una persona.

**Para quién.** El practicante que tiene una spec a su cargo o está por recibir una, y quien coordina al grupo y decide quién toma qué. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», con E1 y E2 como las dos funcionalidades que se reparten, en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Repartís dos specs con la convención de reparto, dejás el reparto a la vista en una tabla y en los issues, y decís qué tiene en contra y cuándo no conviene. Se comprueba de dos maneras: con la prueba de identificación (la pregunta de cada sección, con el término tapado) y con la tabla de reparto de EJ-N14.6, que trae una orden para comprobarla. Lo que pide un repositorio en GitHub (EJ-N14.7) no se corrió para esta guía, y el capítulo no muestra ninguna salida de eso: se captura con la publicación del repositorio de guías. La numeración sí se midió: la parte (b) de EJ-N14.6 abre dos specs a la vez, en dos clones, con Spec Kit y un agente, y en modo secuencial las dos reciben el mismo número.

**Qué hay que saber antes.**
- [U-N14.2](#u-n14-2) (esta guía): el issue padre y los sub-issues, la dependencia y la asignación ([T-N14.2.2](#t-n14-2-2)), y el tablero ([T-N14.2.3](#t-n14-2-3)).
- [U-N14.4](#u-n14-4) (esta guía): qué clase de pedido es cada uno. Sólo el cambio de intención llega a una spec ([T-N14.4.1](#t-n14-4-1)), y esa spec puede ser nueva o una que ya existe ([T-N14.4.3](#t-n14-4-3)).
- La guía 5, [U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3): el plan y las tareas. El capítulo usa `tasks.md` ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)) y el paso que abre una spec ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) sin volver a explicarlos.
- El complemento de Entorno, [T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2): la rama corta y el PR que otro revisa.
- La guía 4, [T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1): el agente.

**Cómo se lee.**
- **Los rótulos, «agente», el peso de cada fuente y las marcas de los ejemplos.** Son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1). La de este capítulo es la convención de reparto.
- **El peso de cada fuente, en este capítulo.** «Oficial» es Spec Kit, en su etiqueta `v1.4.9`, y GitHub Docs. El «material de formación del proveedor» es un curso de Microsoft sobre Spec Kit, con un caso hipotético. La «experiencia de una empresa» es lo que cuenta Asana de tres meses con un flujo propio, que no es Spec Kit, y con comparaciones sin control, según ella misma. «Testimonio» es lo que escribió un usuario en el foro del repositorio de Spec Kit.
- **Tres palabras de git.** Un *clon* es la copia completa de un repositorio que cada persona tiene en su máquina. El *remoto* es el repositorio compartido, en GitHub, del que salen los clones y al que cada uno sube sus ramas con `git push`. Un *worktree* es otra carpeta de trabajo del mismo clon: comparte sus ramas.
- **Las personas y los números.** Ana, Bruno y Carla, los issues `#12`, `#15`, `#18` y `#19` y el PR `#24` son inventados (ILUSTRATIVO), y son los mismos de [T-N14.2.2](#t-n14-2-2).
- **Las fuentes.** Las citas van en inglés, como están en la fuente, con su traducción cuando hace falta. La fecha de consulta está en «Fuentes», al final de la primera sección.

**Temas.** [T-N14.5.1 La convención de la guía](#t-n14-5-1) · [T-N14.5.2 Matices y contras](#t-n14-5-2) · [T-N14.5.3 De las tareas a los issues, y cómo se sigue](#t-n14-5-3)

```mermaid
flowchart LR
  P["Dos pedidos clasificados<br/>cambio de intención<br/>U-N14.4"] --> C["Repartir<br/>una spec, un issue padre, una rama,<br/>un PR y un dueño con su agente<br/>T-N14.5.1"]
  C --> M["Mirar los contras<br/>antes de adoptarla<br/>T-N14.5.2"]
  C --> T["Repartir tareas y seguir el avance<br/>tasks.md, issues de tarea y tablero<br/>T-N14.5.3"]
  T --> R["El PR de la spec<br/>U-N14.6"]
```

<a id="t-n14-5-1"></a>
### T-N14.5.1 La convención de la guía

Marca PPS: sin fuente en el Plan · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.6 (AC: (a) la tabla, con su comprobación; (b) la corrida de la numeración, corrida), EJ-N14.7 (AC: se captura con la publicación; ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** La regla con que esta guía reparte el trabajo: una spec, un issue padre, una rama, un PR y un dueño con su agente. De dónde sale cada pieza, qué issues hay y qué los cierra.

**Qué se necesita.** El issue padre, la dependencia y la asignación ([T-N14.2.2](#t-n14-2-2)), y dos pedidos ya clasificados como cambio de intención ([T-N14.4.1](#t-n14-4-1)).

Dos personas que trabajan sobre el mismo repositorio se pisan de tres maneras: toman lo mismo sin saberlo, tocan los mismos archivos en la misma rama, o dan por hecho que el otro revisa. La convención de reparto ataca las tres con una sola regla, que ata cada spec a una persona y a cuatro cosas que se pueden ver: un issue, una rama, un PR y una fila en una tabla. No es lo que Spec Kit o GitHub mandan hacer: es una elección de esta guía, con sus fuentes a la vista y sus contras en la sección que sigue. Le sirve a quien reparte y a quien recibe: al terminar, cualquiera del equipo puede decir quién lleva cada spec sin preguntarlo.

#### 2. Definición

**¿Cómo se reparten dos funcionalidades entre dos personas sin pisarse?**

**Respuesta: con la convención de reparto: cada spec tiene un issue padre, una rama, un PR y un dueño con su agente.**

Resuelve que cada funcionalidad tenga una persona que responde por ella y un lugar propio para trabajarla. Son cinco piezas, y cada una tiene detrás algo distinto:

- **Un dueño.** Una persona responde por que la spec diga lo que hay que construir y siga al día. Sale del curso de Microsoft sobre Spec Kit: «Assign clear ownership for each feature's specification and implementation. One developer owns the spec and is responsible for keeping it accurate. Multiple developers might implement different aspects, but ownership prevents diffusion of responsibility» (un desarrollador es dueño de la spec y responde por que sea exacta; otros pueden implementar partes, y que haya un dueño evita que la responsabilidad se diluya). Es material de formación del proveedor, y su caso es hipotético: «imagine three developers working together».
- **Su agente.** El dueño lleva el ciclo de la guía 5 con su agente local ([T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1)): especificar, aclarar, planificar, derivar las tareas e implementar. Que sea «uno con su agente» es la hipótesis de la que parte esta guía (convención de la guía).
- **Una rama.** El mismo curso: «Create a dedicated feature branch for each specification. This branch contains the spec.md, plan.md, tasks.md, and all implementation code for that feature» (una rama por spec, con sus tres archivos y todo su código). Spec Kit tiene con qué hacerla. Una extensión es un agregado que le suma comandos, y la extensión `git`, incluida y opcional, crea la rama antes de abrir la spec, con un número adelante: «sequential (`001-feature-name`) or timestamp (`20260319-143022-feature-name`) numbering». Hay que instalarla: en la corrida de la guía 5 no estaba, y la spec quedó sin rama ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)).
- **Un PR.** El curso cierra su recorrido así: «Create pull request when feature is complete», y dice para qué sirve que todo vaya junto: «Reviewers can see the complete feature implementation including its specification, plan, tasks, and code all together» (quien revisa ve la funcionalidad entera, con su spec, su plan, sus tareas y su código). Cómo se arma y se revisa ese PR es de [U-N14.6](#u-n14-6).
- **Un issue padre.** Es una pieza de GitHub ([T-N14.2.2](#t-n14-2-2)). Que cada spec tenga el suyo es lo más propio de la convención: el único comando oficial de Spec Kit que crea issues los crea por tarea, no por spec ([T-N14.5.3](#t-n14-5-3)).

Una precisión sobre la rama y la carpeta. Spec Kit las nombra por separado: «the branch name does **not** dictate the spec directory name» (el nombre de la rama no fija el de la carpeta de la spec). La convención de reparto pide que se llamen igual, para llegar de una a la otra sin buscar.

**Nadie la prescribe, en las fuentes leídas.** La regla completa, con esas cinco piezas, no aparece en las fuentes leídas, y la búsqueda fue estrecha:
- **En Spec Kit `v1.4.9`.** Se buscaron tres frases en inglés, «one spec», «per developer» y «spec per», en todos sus archivos Markdown (EJ-N14.1, con su salida). «Per developer» no aparece. «One spec» aparece una vez, dentro de otras palabras («al*one spec*ifies»). «Spec per» aparece tres veces, y ninguna habla de repartir.
- **En la web.** Una consulta, con 19 resultados: la frase «one spec per» no está en ningún título, y cinco resultados no se abrieron.
- **En GitHub Docs.** Cuatro consultas en su buscador. «spec kit» y «spec-driven» no devolvieron nada. «speckit» devolvió seis resultados, de otros temas. «specification driven development» devolvió 1.482, y de ellos se miraron los ocho primeros, también de otros temas. En lo buscado no aparece que GitHub Docs hable de specs.

Lo más cercano es una extensión de la comunidad, `project`. Spec Kit lleva un catálogo de esas extensiones, que es una lista de agregados hechos por terceros, y según la descripción que trae ahí hace algo parecido: «create a parent feature issue […] create one native sub-issue per task». Va rotulada: el catálogo la marca `verified: false`, y para esta guía se leyó su descripción, no su código ([T-N14.5.3](#t-n14-5-3)). Tampoco está probada: esta guía no la usó con un equipo, y ninguna fuente leída mide un equipo que reparta así.

**Qué no es:**
- **Una regla de Spec Kit ni de GitHub.** Las dos herramientas funcionan igual si el equipo reparte de otra manera: por historia o por tarea ([T-N14.1.2](#t-n14-1-2)).
- **Un desarrollador solo.** Dueño no quiere decir único autor: la cita del curso dice que otros pueden implementar partes. Lo que no se reparte es quién responde.
- **Un issue por tarea.** El issue padre es uno por spec. Los issues de tarea existen sólo para las tareas que el dueño le da a otra persona ([T-N14.5.3](#t-n14-5-3)).
- **El camino de todo pedido.** Un defecto o un cambio chico no llevan spec, y entonces no hay nada que repartir con esta regla: van de su issue a su PR ([T-N14.4.2](#t-n14-4-2)).

**¿Qué pedido de GitHub acompaña a una spec desde que entra hasta que se fusiona?**

**Respuesta: el issue padre de la spec, que es el mismo issue de entrada: pasa a ser el padre cuando se le asigna el dueño.**

Resuelve que haya un solo número para seguir cada funcionalidad. El pedido entró como issue, con su problema, sus casos de uso y sus criterios ([T-N14.3.2](#t-n14-3-2)), y alguien lo clasificó como cambio de intención ([T-N14.4.1](#t-n14-4-1)). La convención no crea otro issue para la spec: usa ese. Cuando quien coordina le asigna una persona, el issue de entrada queda como issue padre de la spec, y esa persona, como su dueña. Desde ahí, el issue junta lo que el equipo necesita ver: quién la lleva (el asignado), a qué espera (la dependencia), dónde está (la rama y la carpeta, anotadas en un comentario) y, si hay tareas repartidas, sus sub-issues. Todo este párrafo es convención de la guía: GitHub da las piezas y no dice cómo usarlas con una spec.

Un caso aparte: si de un pedido salen dos specs, cada spec lleva su propio issue, y los dos nombran al issue de entrada con su número (`#n`) para que se vea de dónde vienen.

**Qué no es:**
- **La spec.** El issue es el pedido y la conversación; la spec es un archivo del repositorio, `spec.md`, que se revisa con el código. Hay quien propone lo contrario, y está en [T-N14.5.2](#t-n14-5-2).
- **Un issue de tarea.** El padre dura lo que dura la spec; el de tarea, lo que dura una tarea que tomó otra persona.
- **Una orden de trabajo completa.** El issue padre no reemplaza a `plan.md` ni a `tasks.md`: apunta a ellos.

**¿Qué deja cerrado cada pedido cuando el trabajo se fusiona?**

**Respuesta: una línea `Closes #n` en la descripción del PR de la spec, que cierra el issue padre al fusionar. Los issues de tarea se cierran con su propia línea en ese PR, o a mano.**

Resuelve que ningún issue quede abierto cuando su trabajo ya está en la rama principal. La palabra de cierre, cómo se cierran varios issues con un PR, su límite y lo que no es se enseñan en [T-N14.6.2](#t-n14-6-2); acá alcanza con dos cosas. `Closes #n` vale sólo si el PR apunta a la rama por defecto, la rama principal del repositorio. Por eso, si Carla abre un PR contra la rama de la spec de Ana, su `Closes #18` no cierra nada, y el issue de tarea se cierra con una línea en el PR de la spec, que sí apunta a la rama por defecto, o a mano, con su motivo ([T-N14.2.4](#t-n14-2-4)).

El artefacto que deja esta sección es la tabla de reparto: una fila por spec, con su dueño, su issue padre, su rama y su PR. La pregunta siguiente la pone a prueba: qué puede salir mal con ella ([T-N14.5.2](#t-n14-5-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Las tareas del equipo quedan repartidas por spec: quién responde por cada una y dónde se trabaja | C1: abajo |
| E1 | Es la primera spec que se reparte: el alta de tramo, con Ana como dueña | — |
| E2 | Es la segunda: el alta de bacheo, con Bruno. Espera a E1, porque el bacheo se cuelga de un tramo que ya existe | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia, y es una inferencia de esta guía (Inf.). En la línea tradicional (B), la unidad que recibe una persona suele ser la historia: una historia, una rama corta y un PR ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). En la línea C, la convención sube un escalón: la unidad es la spec, que trae varias historias adentro. La rama vive más y el PR es más grande. Qué se hace con eso está en [T-N14.5.2](#t-n14-5-2) y en [T-N14.6.1](#t-n14-6-1).

#### 4. Ejemplos concretos

**EJ-N14.6 (AC).** Demuestra cómo quedan repartidas E1 y E2 con la convención, y cómo se ve el mismo trabajo repartido «de palabra». Precondiciones: haber leído [T-N14.2.2](#t-n14-2-2); para la comprobación, Python 3, sin paquetes (la salida registrada es de Python 3.13.18, en Linux, `SALIDA.md` §6; en Windows no se probó). Resultado esperado: la tabla buena no tiene faltas; la mala tiene nueve. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.6-Reparto-E1-E2/`, con `README.md`, `reparto.md`, `reparto-malo.md`, `comprobar.py` y `SALIDA.md`. Tiene dos partes:
- **(a) La tabla de reparto,** que es la de esta sección. Está escrita y comprobada.
- **(b) La corrida de la numeración,** que es de [T-N14.5.2](#t-n14-5-2). Corrió el 10/12/2026, y su salida está en el mismo `SALIDA.md`, §5.

No es una captura de GitHub: es un documento. Los datos son ILUSTRATIVO: las personas, los números de issue y de PR y la carpeta de E2 son inventados. La carpeta de E1, `specs/001-alta-tramo`, es la que dejó la guía 5.

**El archivo, entero** (`reparto.md`; acá va sin el comentario de su cabecera, que dice que los datos son inventados):

```markdown
# Reparto · alta de tramo (E1) y alta de bacheo (E2)

Estado: las dos specs repartidas. El PR de E1 está abierto; E2 espera a #12 y todavía no tiene PR.

## Las specs

| Spec | Carpeta | Dueño | Issue padre | Rama | PR | Revisa | Espera a |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Alta y consulta de un tramo con su superficie (E1) | `specs/001-alta-tramo` | Ana | #12 | `001-alta-tramo` | #24 | Bruno y Carla | — |
| Alta de un bacheo sobre un tramo que ya existe (E2) | `specs/002-alta-bacheo` | Bruno | #15 | `002-alta-bacheo` | — | Ana | #12 |

## Los issues de tarea

Sólo las tareas que el dueño le da a otra persona. Las demás siguen en el `tasks.md` de su spec.

| Issue | Tareas | Issue padre | Lo toma | Se cierra |
| --- | --- | --- | --- | --- |
| #18 | T075, T076 | #12 | Carla | Con su línea en el PR #24 |
| #19 | — | #12 | sin asignar | Con su línea en el PR #24 |
```

**Cómo se lee.**
- **Una fila, una spec.** Ana lleva la del alta de tramo y Bruno la del bacheo. Cada una tiene su issue y su rama, y la de E1 ya tiene su PR; ninguna de esas cosas se repite en la otra fila.
- **La rama se llama como la carpeta.** `001-alta-tramo` en los dos lugares.
- **Cada uno revisa al otro.** GitHub no deja que el autor apruebe su propio PR: «Pull request authors cannot approve their own pull requests». Con dos personas, la revisión cruzada es la única que hay ([T-N14.6.3](#t-n14-6-3)). Eso no quiere decir que GitHub impida fusionar sin revisión: que la exija depende de las reglas de la rama y del plan que tenga la cuenta ([T-N14.6.4](#t-n14-6-4)). Donde no la exige, que nadie fusione lo suyo sin que el otro lo revise es convención de la guía.
- **E1 lleva dos personas que revisan.** El alta de tramo toca el esquema de tramos, y con la regla del Plan de Trabajo de la PPS un cambio así lo revisan dos personas, una de ellas el referente del tema ([T-N14.6.3](#t-n14-6-3)). Por eso su fila dice «Bruno y Carla». La comprobación mira cada nombre: «OK     specs/001-alta-tramo: revisan Bruno y Carla, que no son quien la lleva» (`SALIDA.md` §6).
- **E2 espera a E1.** El bacheo se cuelga de un tramo que ya existe. Mientras espera, Bruno puede abrir su spec, aclararla y planificar, que no piden el código de Ana; implementar sí pide la tabla de tramos que deja E1 (Inf., sobre el caso de estudio). En GitHub, esa espera es la dependencia «bloqueado por» de [T-N14.2.2](#t-n14-2-2).
- **Los números `001` y `002` no salen solos.** Si Bruno abre su spec antes de que la de Ana esté fusionada, y ninguno subió su rama, recibe también el `001`: es lo que dio la parte (b) de EJ-N14.6, con la numeración secuencial ([T-N14.5.2](#t-n14-5-2)). En el caso, la carpeta y la rama de cada spec se fijan en esta tabla, al repartir.
- **La columna «PR» se llena al final.** Mientras la spec está en curso, lleva una raya, como la de E2. La comprobación lo avisa: «AVISO  specs/002-alta-bacheo: todavía no tiene PR» (`SALIDA.md`).

**La comprobación.** Desde la carpeta del ejemplo:

```bash
python3 comprobar.py reparto.md
```

La orden lee las dos tablas y mira siete reglas de la convención, de la A a la G. El final de su salida:

```text
F. Los issues de tarea
  OK     #18: T075, T076, de #12; lo toma Carla
  AVISO  #19: no dice qué tarea de tasks.md es
  AVISO  #19: no lo tomó nadie
G. Los números
  OK     5 números, y ninguno nombra dos cosas distintas
resultado: 0 faltas, 3 avisos
```

El aviso de E2, que todavía no tiene PR, está más arriba en la salida (regla D). Los otros dos son del issue `#19`: nadie lo tomó, y no nombra una tarea de `tasks.md`. No rompen la convención; son lo que quien coordina tiene que mirar.

**La versión mala** (`reparto-malo.md`). El mismo trabajo, como queda cuando se arregla en una reunión y nadie lo escribe. El archivo, entero, también sin el comentario de su cabecera:

```markdown
# Reparto · alta de tramo (E1) y alta de bacheo (E2)

Estado: «ya lo hablamos en la reunión».

## Las specs

| Spec | Carpeta | Dueño | Issue padre | Rama | PR | Revisa | Espera a |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Alta y consulta de un tramo con su superficie (E1) | `specs/001-alta-tramo` | Ana y Carla | #12 | `desarrollo` | #24 | Ana | — |
| Alta de un bacheo sobre un tramo que ya existe (E2) | `specs/002-alta-bacheo` | el equipo | — | `desarrollo` | #24 | Bruno | #40 |

## Los issues de tarea

| Issue | Tareas | Issue padre | Lo toma | Se cierra |
| --- | --- | --- | --- | --- |
| #18 | T075, T076 | #12 | Ana | Con su línea en el PR #24 |
| #24 | — | #31 | sin asignar | — |
```

```bash
python3 comprobar.py reparto-malo.md
```

El principio de su salida: las reglas A, B y C, con cuatro de las nueve faltas. La corrida termina con el código 1:

```text
A. Una spec, un dueño
  FALTA  specs/001-alta-tramo: el dueño es «Ana y Carla», y tiene que ser una sola persona
  FALTA  specs/002-alta-bacheo: el dueño es «el equipo», y tiene que ser una sola persona
B. Una spec, un issue padre
  OK     specs/001-alta-tramo: issue padre #12
  FALTA  specs/002-alta-bacheo: no tiene issue padre («—»)
C. Una spec, una rama
  AVISO  specs/001-alta-tramo: la rama «desarrollo» no se llama como la carpeta «001-alta-tramo»
  AVISO  specs/002-alta-bacheo: la rama «desarrollo» no se llama como la carpeta «002-alta-bacheo»
  FALTA  la rama «desarrollo» está en más de una spec
```

Las otras cinco faltas salen de las reglas D a G. Tres son de la primera tabla: Ana revisa una spec que figura como suya, el PR `#24` está en las dos specs, y E2 espera a `#40`, que no es el issue padre de ninguna spec de la tabla. Dos son de la segunda: el issue `#24` cuelga de `#31`, que tampoco lo es, y lleva el mismo número que el PR `#24` (de dónde sale que eso es una falta, en «Un problema de los issues», [T-N14.5.2](#t-n14-5-2)). La salida completa de las dos corridas está en `SALIDA.md`.

**Lo que la orden no dice.** Mira que la tabla sea coherente; no consulta GitHub ni el repositorio. Una tabla con dos specs que tocan los mismos archivos pasa las siete reglas igual. Que el reparto sea bueno lo juzga una persona.

**Cómo se lleva a GitHub** (convención de la guía, con las piezas de [T-N14.2.2](#t-n14-2-2), que trae los pasos por la pantalla y las órdenes; no se corrió para esta guía):
1. Quien coordina asigna `#12` a Ana y `#15` a Bruno. Desde ese momento son los issues padre de sus specs.
2. Marca `#15` como bloqueado por `#12`.
3. Cada dueño abre su spec con su agente, con la carpeta y la rama de la tabla ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)), y las anota en su issue padre.
4. Si le da tareas a otra persona, las pasa a issues de tarea ([T-N14.5.3](#t-n14-5-3)).
5. Al terminar, abre el PR de la spec con `Closes #n` y pide la revisión a la otra persona ([U-N14.6](#u-n14-6)).

#### 5. Preguntas guía

- Tu equipo tiene tres specs por empezar y cuatro personas. Armá la tabla de reparto: ¿qué columna no podés llenar todavía, y cuál es un error dejar vacía?
  *Pista:* «Cómo se lee», en la parte 4, y la regla A de la salida de la versión mala.
- En la tabla de la parte 4, ¿por qué Bruno revisa el PR de Ana y no lo revisa Ana, que es quien mejor conoce esa spec?
  *Pista:* la cita de GitHub Docs en «Cómo se lee», parte 4.
- Carla terminó las dos pantallas y abrió un PR contra la rama `001-alta-tramo`, con `Closes #18`. El PR se fusionó y `#18` sigue abierto. ¿Qué pasó, y cómo se cierra?
  *Pista:* el segundo párrafo del tercer bloque de la parte 2.
- Alguien del equipo dice: «Spec Kit pide una spec por desarrollador». ¿Qué le contestás, y con qué fuente?
  *Pista:* «Nadie la prescribe, en lo que se leyó», en el primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el pedido no lleva spec: un defecto o un cambio chico van de su issue a su PR ([T-N14.4.2](#t-n14-4-2)). Cuando trabaja una sola persona: no hay con quién repartir ni quién revise. Y cuando el equipo ya reparte por historia o por tarea y le funciona ([T-N14.1.2](#t-n14-1-2)): la convención es una opción, no una corrección.
  *Pista:* los «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Lo de tramos lo ven Ana y Carla» | «Ana es dueña de la spec del alta de tramo (`#12`); Carla toma las tareas T075 y T076 (`#18`)» |
| Las dos specs en la rama `desarrollo` | Una rama por spec, con el nombre de su carpeta |
| Un issue nuevo para «hacer la spec» y otro para «implementar» | El issue de entrada pasa a ser el issue padre, y es el único que sigue a la spec |
| «Spec Kit dice que cada uno toma una spec» | «Es la convención de esta guía; un curso de Microsoft propone un dueño por spec, y ninguna fuente leída mide un equipo que reparta así» |
| El PR de la spec sin `Closes #n` | `Closes #12` en la descripción, y una línea más por cada issue de tarea |
| El reparto, sólo en la cabeza de quien coordina | La tabla de reparto en el repositorio, y el asignado en cada issue padre |

**Antipatrones.**
- **El dueño colectivo.** «El equipo», o dos nombres. Si todos responden, no responde nadie: es lo que la cita del curso llama «diffusion of responsibility».
- **La convención como dogma.** Presentarla como lo que mandan Spec Kit o GitHub, o aplicarla a un defecto.
- **La spec fantasma.** Un issue asignado que nunca tuvo rama ni carpeta: en el tablero parece que alguien la lleva.
- **El dueño que se aprueba.** Con dos personas, cada una revisa a la otra; nadie fusiona lo suyo sin esa revisión, aunque el plan de la cuenta lo deje ([T-N14.6.4](#t-n14-6-4)).
- **Esconder la espera.** Repartir E2 sin marcar que espera a E1.

**Puntos clave.**
- La convención de reparto: una spec = un issue padre, una rama, un PR y un dueño con su agente.
- El dueño y la rama por spec salen de un curso del proveedor, con un caso hipotético; el issue padre es una pieza de GitHub; juntarlos así es de esta guía.
- En lo que se leyó, nadie la prescribe, y no está probada con un equipo.
- El issue de entrada pasa a ser el issue padre cuando se le asigna el dueño.
- `Closes #n` sólo vale en un PR que apunta a la rama por defecto: los issues de tarea se cierran en el PR de la spec, o a mano.

#### 7. Anexo

**La tabla de reparto, comentada.** El archivo es `reparto.md`, en la carpeta de EJ-N14.6: se copia y se cambian las filas. Cada columna, con la pregunta que la completa:

| Columna | Pregunta que la completa | Cuándo se llena |
| --- | --- | --- |
| Spec | ¿Qué funcionalidad es, dicha como la diría quien la pidió? | Al repartir |
| Carpeta | ¿En qué carpeta de `specs/` vive? | Cuando el dueño abre la spec; al repartir, si el equipo fija los nombres ([T-N14.5.2](#t-n14-5-2)) |
| Dueño | ¿Qué persona, una sola, responde por que la spec sea exacta y llegue a fusionarse? | Al repartir |
| Issue padre | ¿Con qué número la sigue el equipo? | Al repartir: es el issue de entrada |
| Rama | ¿En qué rama se trabaja? | Como la carpeta: cuando el dueño abre la spec, o al repartir si el equipo fija los nombres |
| PR | ¿Qué PR la lleva a la rama por defecto? | Al abrir el PR |
| Revisa | ¿Quién, que no sea el dueño, va a revisar la spec y el PR? | Al repartir |
| Espera a | ¿Hay otra spec que tiene que estar fusionada antes? | Al repartir |

Y la de los issues de tarea, que completa [T-N14.5.3](#t-n14-5-3): «Issue», «Tareas», «Issue padre», «Lo toma» y «Se cierra».

**Lista de verificación.**
- [ ] Cada spec tiene un dueño, y es una sola persona.
- [ ] Cada spec tiene su issue padre, que es el issue de entrada, asignado a su dueño.
- [ ] Cada spec tiene su rama, y ninguna rama lleva dos specs.
- [ ] Quien revisa no es el dueño, y lo sabe desde el reparto. Si el plan de la cuenta no exige la revisión, el equipo la sostiene por convención ([T-N14.6.4](#t-n14-6-4)).
- [ ] Toda espera entre specs está en la tabla y marcada como dependencia en GitHub.
- [ ] La descripción del PR de la spec trae `Closes #n` para el issue padre y para cada issue de tarea.
- [ ] Nadie del equipo presenta la convención como una regla de Spec Kit o de GitHub.

**Fuentes.** Consultadas el 9/12/2026. `SK` es el repositorio de Spec Kit en su etiqueta `v1.4.9`, `https://github.com/github/spec-kit/blob/v1.4.9`; `D`, GitHub Docs, `https://docs.github.com/en`.
- Microsoft Learn, «Scale spec-driven development for team collaboration» (unidad 10 del curso de Spec Kit; material de formación del proveedor): https://learn.microsoft.com/en-us/training/modules/spec-driven-development-github-spec-kit-enterprise-developers/10-scale-spec-driven-development-team-collaboration
- Spec Kit, la extensión `git`: `SK`/extensions/git/README.md
- Spec Kit, el comando que abre una spec: `SK`/templates/commands/specify.md
- Spec Kit, el catálogo de extensiones de la comunidad: `SK`/extensions/catalog.community.json
- «Linking a pull request to an issue»: `D`/issues/tracking-your-work-with-issues/using-issues/linking-a-pull-request-to-an-issue
- «Approving a pull request with required reviews»: `D`/pull-requests/how-tos/review-pull-requests/approving-a-pull-request-with-required-reviews
- EJ-N14.6: `Ejemplos/08-SDD-En-Equipo/EJ-N14.6-Reparto-E1-E2/SALIDA.md`
- EJ-N14.1: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`

<a id="t-n14-5-2"></a>
### T-N14.5.2 Matices y contras

Marca PPS: sin fuente en el Plan · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.6 (ver [T-N14.5.1](#t-n14-5-1); acá, su parte (b), corrida)

#### 1. Resumen ejecutivo

**Qué se aprende.** En qué puntos las fuentes no coinciden con la convención de reparto, qué tiene en contra, y por qué dos personas que abren una spec a la vez pueden recibir el mismo número.

**Qué se necesita.** La convención y su tabla de reparto ([T-N14.5.1](#t-n14-5-1)).

Una regla que nadie probó con un equipo se adopta mirando primero dónde puede fallar. Esta sección junta lo que las fuentes leídas dicen en contra, o al costado, de repartir una spec por persona: lo que el propio Spec Kit hace distinto, lo que contó una empresa que trabajó tres meses con specs, lo que opinan dos analistas y una parte interesada, y un límite de Copilot. Ninguna de esas fuentes habla de la convención, porque la convención es de esta guía: hablan de las piezas con que está armada. Le sirve a quien tiene que decidir si la adopta, y a quien ya la usa y quiere saber qué vigilar.

#### 2. Definición

**¿En qué puntos lo que muestran las fuentes no coincide con la regla de este capítulo?**

**Respuesta: en cuatro matices: Spec Kit pasa a issues las tareas y no la spec; en una spec pueden trabajar varios; partir en más specs es su último recurso; y las specs independientes que cuenta una empresa fueron para adoptar el método, no para asignar.**

Resuelve no leer en las fuentes más de lo que dicen. Uno por uno:

- **Lo oficial va de la tarea al issue.** La extensión `github` de Spec Kit, incluida y opcional, trae un solo comando: «Today it provides one command, `speckit.github.taskstoissues`, which turns a feature's `tasks.md` into dependency-ordered GitHub issues» (convierte el `tasks.md` de una funcionalidad en issues de GitHub, ordenados por dependencia). Un comando oficial que cree un issue por spec no aparece en la `v1.4.9`: se listaron los comandos del núcleo y los de las siete extensiones incluidas, y un solo archivo crea issues, por tarea. El issue padre de la convención lo pone el equipo ([T-N14.5.3](#t-n14-5-3)).
- **En una spec pueden trabajar varios.** La plantilla de tareas de Spec Kit trae una «Parallel Team Strategy» que reparte por historia: «Developer A: User Story 1», «Developer B: User Story 2». Y el curso de Microsoft, en la misma frase del dueño: «Multiple developers might implement different aspects». La convención lo admite: un dueño por spec y, adentro, tareas que toma otra persona.
- **Partir en más specs es el último recurso de Spec Kit, y por otro motivo.** Su guía para funcionalidades grandes dice de esa salida: «It adds the most overhead, so reserve it for features that are too large to handle any other way» (es la que más trabajo agrega; se reserva para lo que no se puede manejar de otro modo). El motivo es cuánto puede tener presente el modelo de una vez, no cuántas personas hay: «When even a single phase overwhelms the context, break the feature into independently specified sub-features». De ahí no sale que convenga cortar una funcionalidad en más specs para tener más dueños.
- **Las specs independientes de Asana fueron adopción.** Asana cuenta que sus ingenieros «wrote independent specs for parts of a larger effort, so one person could use the workflow without asking the whole team to adopt it» (escribieron specs independientes para partes de un trabajo mayor, de modo que una persona pudiera usar el flujo sin pedirle al equipo entero que lo adoptara). Es una manera de empezar sin que todos cambien; no es una regla de asignación. Es la experiencia de una empresa, con un flujo propio que no es Spec Kit.

Hay además una medición que parece hablar de esto y no lo hace: la de una consultora que comparó tickets hechos con una spec cada uno. Mide un ingeniero con su agente, ticket por ticket; no mide cómo se reparten specs entre personas. Va con sus cifras y sus límites en [T-N14.7.1](#t-n14-7-1).

**Qué no es:**
- **Una refutación.** Un matiz dice que la fuente apoya menos de lo que parece, no que apoya lo contrario.
- **Un contra.** Los contras son cosas que pueden salir mal; están en el bloque que sigue.

**¿Qué puede salir mal con esta convención?**

**Respuesta: seis cosas, según las fuentes leídas: que una persona sola no alcance para todo el proceso, que la revisión frene, que un error de la spec llegue intacto al código, que Copilot abra un PR por tarea, que la rama deje de ser corta y que la spec quede lejos de donde se sigue el trabajo. Y una séptima, que va aparte: que los números de dos specs choquen.**

Resuelve adoptar la convención sabiendo qué vigilar. Cada contra, con quién lo dice y cuánto pesa:

1. **Una persona sola no alcanza.** Un analista, en un artículo sobre SDD en empresas, escribe sobre redactar las specs con IA: «it does not make sense for a single developer to go through the entire process alone» (no tiene sentido que un solo desarrollador recorra todo el proceso por su cuenta). Es una opinión, sin datos. Lo que la convención responde: dueño no es solo. La spec la valida quien hizo el pedido ([T-N14.3.4](#t-n14-3-4)) y el PR lo revisa otra persona.
2. **La revisión frena.** Asana: «On one infrastructure team, spec review became a new blocker before implementation» (en un equipo de infraestructura, revisar la spec se volvió un nuevo freno antes de implementar). Con dos personas que se revisan entre sí, cada una depende del tiempo de la otra (Inf.).
3. **El error que uno solo arrastra.** Asana, sobre un proyecto que salió mal: «one agent could carry the same mistaken assumption from the spec into the code and tests. The spec, code, and tests agreed with one another, but that didn’t mean the underlying assumption was right» (un agente pudo llevar la misma suposición equivocada de la spec al código y a las pruebas; los tres coincidían, y eso no quería decir que la suposición fuera cierta). Y lo que hizo falta: «For riskier decisions, someone else still needed to return to the original goal and look for ways the implementation could violate it» (para las decisiones de más riesgo, otra persona tuvo que volver al objetivo original). Un dueño con su agente es exactamente esa situación.
4. **Copilot abre un PR por tarea.** Si el dueño le da tareas de su spec a Copilot, el agente en la nube de GitHub ([T-N14.2.2](#t-n14-2-2)), GitHub Docs avisa: «In GitHub Actions-based sessions and cloud sandbox sessions, Copilot can only work on one branch at a time and can open one pull request per task» (en las sesiones que corren sobre GitHub Actions y en las de un entorno aislado en la nube, Copilot trabaja en una rama por vez y abre un PR por tarea). Eso choca con «un PR por spec». La misma documentación aconseja no darle lo grande ni lo ambiguo: entre lo que conviene quedarse están «Complex and broadly scoped tasks» (las tareas complejas y de alcance amplio) y «Ambiguous tasks» (las ambiguas), y pide pensar el issue como una instrucción: «it's useful to think of the issue you assign to Copilot as a prompt». A Copilot, entonces, tareas acotadas, y sus PR contra la rama de la spec (Inf.). Asignarle un issue a Copilot está en vista previa al 9/12/2026: «This feature is in public preview and subject to change» (está en vista previa pública y puede cambiar).
5. **La rama deja de ser corta.** El Plan de Trabajo de la PPS pide «ramas de vida corta que se integran mediante solicitudes revisadas por un compañero». Una rama por spec vive lo que dura la spec, y la de E1 tiene 80 tareas en su `tasks.md` (EJ-N8.8 (AC, guía 5)). Es una inferencia de esta guía (Inf.). La acompaña una analista, que ve la misma tensión desde el otro lado: «small work packages almost seem counter to the idea of SDD» (los paquetes de trabajo chicos casi parecen ir contra la idea de SDD). Qué entra en un PR y qué va en otro es de [T-N14.6.1](#t-n14-6-1).
6. **La spec queda lejos de donde se sigue el trabajo.** Atlassian, que vende un gestor de tareas y es parte interesada, sostiene que la spec tiene que vivir en el elemento de trabajo y no en el repositorio: «A repo file, by contrast, sits apart from where work is tracked, reviewed, and closed, so it goes stale the moment the plan changes» (un archivo del repositorio queda aparte de donde el trabajo se sigue, se revisa y se cierra, y envejece en cuanto cambia el plan). La convención hace lo contrario: la spec en el repositorio y el issue padre apuntando a ella. El riesgo de que la spec envejezca es real con cualquiera de las dos, y es de la guía 5 ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)).

**Qué no es:**
- **Un motivo para descartarla.** Ninguno de los seis mide un equipo que haya repartido así y le haya ido mal. Son avisos de qué mirar.
- **Una lista cerrada.** Sale de lo que se leyó. Un estudio controlado de equipos no aparece en lo buscado ([T-N14.7.2](#t-n14-7-2)).
- **Las críticas a SDD en general.** La cascada, el costo de revisar y las specs que envejecen son de la guía 5; acá van sólo los contras de repartir.

**¿De dónde saca su número la carpeta de una spec, y por qué dos personas pueden recibir el mismo?**

**Respuesta: de las carpetas que ya hay en el `specs/` de cada clon, en el modo secuencial. La rama lleva otro número, que se calcula aparte, con las ramas que ese clon conoce y con `specs/`. Para la carpeta no cuenta la spec de otra persona hasta que está fusionada, aunque su rama ya esté subida; para la rama no cuenta lo que todavía no se subió. Está leído en el código, y medido sin `push` en EJ-N14.6 (b).**

Resuelve entender el contra que más se parece a un problema técnico. Hay un testimonio, una lectura del código y una medición.

- **El testimonio.** En el foro del repositorio de Spec Kit, un usuario preguntó el 23/9/2025: «when you are working in a team and everyone branches off a common branch to develop different features, their number will naturally conflict. Is this the intended way that spec-kit is designed to work?» (cuando se trabaja en equipo y todos parten de una rama común, sus números van a chocar). Es anterior a la `v1.4.9`, y de la discusión se leyeron la pregunta y la primera respuesta.
- **Lo que dice el código de la `v1.4.9`** (leído, no corrido). Son dos números, y cada uno se calcula por su lado. El de la carpeta lo pone el comando que abre la spec: en modo secuencial, «prefix is `NNN` (next available 3-digit number after scanning existing directories in `specs/`)» (el número de tres cifras que sigue, después de mirar las carpetas que hay en `specs/`). El de la rama lo pone la extensión `git`: su guion de órdenes (*script*) trae lo que hay en el remoto (`git fetch --all --prune`), busca el número más alto entre las ramas (`git branch -a`) y las carpetas de `specs/`, y le suma uno.
- **La inferencia.** Si Ana y Bruno parten de la misma rama principal, ninguno tiene en su `specs/` la carpeta del otro hasta que esa spec se fusiona: el número de la carpeta da igual en los dos. El de la rama también, si ninguno subió todavía la suya (Inf.). **La medición lo confirma** (la parte (b) de EJ-N14.6): en dos clones sin `push`, la spec de Ana quedó en `001-registrar-tramo` y la de Bruno en `001-registrar-bacheo-tramo`, en la carpeta y en la rama. La rama la creó el guion de la extensión; la carpeta, el agente, con el número que dedujo de `specs/`. Qué pasa después, al fusionar dos carpetas con el mismo número, no se midió.
- **Lo que Spec Kit ofrece.** La numeración por fecha y hora. La carpeta la toma de `feature_numbering`, en `.specify/init-options.json`: «If `"timestamp"`: prefix is `YYYYMMDD-HHMMSS` (current timestamp)». La rama, de `branch_numbering`, en `.specify/extensions/git/git-config.yml`: «Branch numbering strategy: "sequential" or "timestamp"». La misma corrida lo midió. Con `timestamp` sólo en la rama, las ramas dejaron de compartir número y las carpetas no: las dos siguieron en `001`, y la rama ya no se llama como la carpeta. Con `timestamp` en los dos lugares, carpeta y rama llevan el mismo número, y el de Ana es distinto del de Bruno. La hora sale del reloj de la máquina de cada uno. Las dos specs se abrieron con más de un minuto de diferencia: si dos abiertas en el mismo segundo chocan, no se midió.

**Qué no es:**
- **Un conflicto de git comprobado.** Dos carpetas con el mismo número y distinto nombre son dos carpetas distintas. Si eso rompe algo en Spec Kit al fusionar, la corrida no lo muestra: no fusionó nada.
- **Lo que resuelven los *worktrees*.** Spec Kit los recomienda para avanzar en paralelo: «To build independent slices in parallel, use separate worktrees so each run has isolated active-feature state». Pero un *worktree* es otra carpeta del mismo clon y comparte sus ramas. El caso del equipo es otro: dos personas, dos clones.
- **Un problema de los issues.** Los números de issue y de PR los pone GitHub, no cada clon, así que dos personas no reciben el mismo. Que issues y PR salgan de una sola cuenta por repositorio, de modo que un número no nombre a la vez un issue y un PR, es una inferencia de esta guía (Inf.). Dos páginas de GitHub Docs lo sugieren y ninguna lo dice con esas palabras: la referencia `#26` se escribe igual para los dos, «`#` and issue or pull request number», y «GitHub's REST API considers every pull request an issue, but not every issue is a pull request» (para esa interfaz, todo PR es un issue, y no todo issue es un PR). El choque de este bloque es entre carpetas y ramas.

El artefacto que deja esta sección es la lista de lo que el equipo acuerda antes de adoptar la convención. La pregunta siguiente baja un escalón: qué se hace con las tareas de una spec cuando el dueño no las lleva todas ([T-N14.5.3](#t-n14-5-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Dice qué vigilar cuando las tareas del equipo se reparten por spec | C1: abajo |
| E1 | Es la spec grande del caso: 80 tareas en una rama. Ahí pesan el contra de la rama y el de la revisión | — |
| E2 | Espera a E1 y la abre otra persona: ahí pesa la numeración | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia (Inf.). En la línea tradicional (B) no hay carpeta de spec, así que no hay número que pueda chocar, y la rama corta es la regla. Los contras 2, 3 y 6 son propios de la línea C: aparecen porque hay una spec que revisar, que un agente sigue al pie de la letra y que vive en un archivo.

#### 4. Ejemplos concretos

Su ejemplo es la parte (b) de EJ-N14.6 (ver [T-N14.5.1](#t-n14-5-1)), corrida el 10/12/2026. La salida completa, con las seis sesiones del agente, está en su `SALIDA.md`, §5.

**Qué mide.** Dos clones de un mismo remoto local, sin `git push` entre ellos. En cada uno se abre una spec con Spec Kit `v1.4.9` y la extensión `git`, y se anota qué número recibe cada carpeta y cada rama. Después se repite con la numeración por fecha y hora, primero sólo en la rama y después en los dos lugares. No sirve hacerlo con dos *worktrees*: comparten las ramas, y el número sale de ellas.

**Lo que dio.** Spec Kit `v1.4.9` con la extensión `git` 1.0.11; Claude Code 2.1.310, con el modelo `claude-opus-5-5` y sin interfaz interactiva; 10/12/2026. Ana abrió primero el alta de tramo y Bruno, después, el alta de bacheo:

| Numeración | Carpeta de Ana | Carpeta de Bruno | Rama de Ana | Rama de Bruno |
| --- | --- | --- | --- | --- |
| Secuencial | `001-registrar-tramo` | `001-registrar-bacheo-tramo` | `001-registrar-tramo` | `001-registrar-bacheo-tramo` |
| `timestamp` sólo en la rama | `001-registro-tramo` | `001-registrar-bacheo` | `20261210-010324-registro-tramo` | `20261210-010449-registrar-bacheo` |
| `timestamp` en los dos lugares | `20261210-010322-registro-tramo` | `20261210-010430-registrar-bacheo-tramo` | `20261210-010322-registro-tramo` | `20261210-010430-registrar-bacheo-tramo` |

La parte corta del nombre la eligió el agente en cada sesión, y la carpeta también la numeró él: con otro agente u otro modelo puede salir otra cosa.

**Los contras, sobre el reparto del caso (ILUSTRATIVO).** No sale de una corrida ni de un equipo: es la tabla de [T-N14.5.1](#t-n14-5-1), mirada con los contras de la parte 2. La columna de la derecha es convención de la guía, y está sin probar.

| Contra | Dónde aparece en el caso | Qué acuerdan Ana y Bruno |
| --- | --- | --- |
| 1. Una persona sola no alcanza | Ana escribe la spec de E1 con su agente | La spec la valida quien hizo el pedido, en el issue `#12`, antes de planificar |
| 2. La revisión frena | Bruno no puede implementar hasta que E1 se fusione, y a E1 la revisa él | Un plazo para revisar, dicho al repartir |
| 3. El error que uno solo arrastra | La spec, el código y las pruebas de E1 salen de la misma persona y el mismo agente | Bruno revisa contra el pedido original, no sólo contra la spec |
| 4. Copilot abre un PR por tarea | No aparece: nadie le asignó tareas a Copilot | Si se usa, sus PR van contra la rama de la spec |
| 5. La rama deja de ser corta | La rama `001-alta-tramo` lleva 80 tareas | Qué entra en el PR lo decide [T-N14.6.1](#t-n14-6-1) |
| 6. La spec, lejos del trabajo | El issue `#12` y `specs/001-alta-tramo/spec.md` son dos lugares | El issue padre nombra la carpeta; si cambia un requisito, primero la spec ([T-N14.4.3](#t-n14-4-3)) |
| La numeración | Bruno abre su spec antes de que la de Ana esté fusionada | El tercero del anexo: la carpeta y la rama se fijan en la tabla de reparto |

#### 5. Preguntas guía

- Tu equipo va a adoptar la convención. De los seis contras, ¿cuáles dos pesan más en tu caso, y qué acuerdo escribirías para cada uno?
  *Pista:* la tabla de la parte 4; cambiá la columna del medio por tu caso.
- Leés: «Asana demostró que conviene una spec por persona». ¿Qué dice la fuente, y qué palabra de la frase sobra?
  *Pista:* el cuarto matiz del primer bloque de la parte 2, y «El peso de cada fuente», en la apertura del capítulo.
- Ana y Bruno abrieron sus specs el mismo día, y las dos carpetas empiezan con `002`. ¿Qué tiene que haber pasado para que ocurra? ¿Podés afirmar que va a ocurrir siempre?
  *Pista:* «Lo que dice el código» y «La inferencia», en el tercer bloque de la parte 2.
- Un compañero propone usar dos *worktrees* para probar si los números chocan. ¿Por qué esa prueba no mide lo que quiere medir?
  *Pista:* el segundo «qué no es» del tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el equipo no reparte por spec: los contras 1 a 3 son de tener un dueño con su agente. La numeración sí aplica siempre que dos personas abran specs en clones distintos, repartan como repartan (Inf.).
  *Pista:* el párrafo de C1, en la parte 3.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «La convención no tiene contras: la usa Microsoft» | «Un curso de Microsoft propone un dueño por spec; Asana cuenta que la revisión de la spec frenó a un equipo» |
| «Está demostrado que los números chocan siempre» | «En una corrida con dos clones, sin `push` y con la numeración secuencial, las dos specs recibieron el `001`» |
| «Atlassian dice que la spec en el repositorio envejece», sin más | La misma cita, con su rótulo: lo dice quien vende el lugar donde propone guardarla |
| Darle a Copilot la spec entera | Darle tareas acotadas, con el issue escrito como una instrucción |
| Revisar el PR de la otra persona sólo contra su spec | Revisarlo también contra el pedido original |
| Adoptar la convención sin escribir ningún acuerdo | Los acuerdos del anexo, escritos antes de repartir |

**Antipatrones.**
- **Subirle el verbo a una fuente.** Convertir un testimonio en una demostración, o una opinión en un dato.
- **Esconder el rótulo.** Citar a una parte interesada, o a un proveedor, sin decir que lo es.
- **Descartar por un contra.** Ninguno mide un equipo que repartió así.
- **Dar por resuelto más de lo que se corrió.** «Con `timestamp` no chocan» vale con `timestamp` en los dos lugares: con la rama sola, las carpetas siguieron en `001`. Y no se midió qué pasa si dos specs se abren en el mismo segundo.
- **Cortar una funcionalidad en specs para tener más dueños.** Spec Kit reserva esa salida para lo que no entra de otra manera.

**Puntos clave.**
- Las fuentes apoyan las piezas de la convención, no la convención: lo oficial es de la tarea al issue, y en una spec pueden trabajar varios.
- Seis contras, de fuentes de peso distinto: la persona sola, la revisión que frena, el error que se arrastra, Copilot con un PR por tarea, la rama larga y la spec lejos del trabajo.
- Una spec lleva dos números, y los dos salen de lo que ve cada clon: el de la carpeta, de `specs/`; el de la rama, de las ramas conocidas y de `specs/` (leído en el código y medido en EJ-N14.6 (b)). Que dos personas reciban el mismo, si ninguna subió su rama, lo midió EJ-N14.6 (b); qué pasa al fusionar dos carpetas con el mismo número no se midió.
- Ningún contra es motivo para descartarla: son lo que el equipo acuerda antes de adoptarla.

#### 7. Anexo

**Los acuerdos antes de adoptar la convención.** No tienen archivo propio: son una lista que el equipo escribe una vez, donde lleve sus reglas. Cada acuerdo, con la pregunta que lo completa. Todos son convención de la guía.

| Acuerdo | Pregunta que lo completa | Contra que atiende |
| --- | --- | --- |
| Quién valida cada spec | ¿Quién, además del dueño, dice que la spec dice lo que se pidió? | 1 |
| Plazo de revisión | ¿En cuánto tiempo se revisa una spec o un PR ajenos? | 2 |
| Contra qué se revisa | ¿Quien revisa vuelve al issue de entrada, o mira sólo la spec? | 3 |
| Copilot | ¿Se le asignan tareas? ¿Contra qué rama van sus PR? | 4 |
| Tamaño del PR | ¿Qué entra en el PR de la spec, y qué se saca a otro? | 5 |
| El enlace | ¿Dónde anota el dueño la carpeta y la rama de su spec? | 6 |
| La numeración | ¿Cómo evitamos dos specs con el mismo número? | La numeración |

**Tres acuerdos posibles para la numeración.** Salen de leer la `v1.4.9`. El segundo se corrió (la parte (b) de EJ-N14.6); el primero y el tercero, no.
1. **Subir la rama apenas se crea,** antes de escribir la spec. El guion de la extensión `git` trae las ramas del remoto antes de calcular el número: si la rama del otro ya está arriba, la cuenta. Atiende sólo el número de la rama: el de la carpeta sale de mirar `specs/`, y la carpeta del otro no está ahí hasta que su spec se fusiona (Inf.).
2. **Numerar por fecha y hora,** en los dos lugares: `feature_numbering` y `branch_numbering`. En la corrida, con los dos, las specs de Ana y de Bruno salieron con números distintos; con `branch_numbering` solo, las carpetas siguieron en `001`.
3. **Fijar los nombres al repartir,** en la tabla. Es lo que hace el caso. Spec Kit acepta un nombre dado para la rama, con la variable `GIT_BRANCH_NAME`: «The script uses the exact value as the branch name, bypassing all prefix/suffix generation» (usa ese valor tal cual, sin generar el número). Y para la carpeta: «If the user explicitly provided `SPECIFY_FEATURE_DIRECTORY` […] use it as-is» (si se le da la carpeta, la usa como viene).

**Lista de verificación.**
- [ ] Cada contra de la parte 2 tiene un acuerdo escrito, o la decisión de no atenderlo, con su motivo.
- [ ] Cada cita que el equipo usa para defender la convención lleva el peso de su fuente.
- [ ] Nadie afirma que los números chocan, ni que no chocan, sin una corrida.
- [ ] Hay un acuerdo para la numeración antes de que dos personas abran una spec.
- [ ] Quien revisa sabe contra qué revisa.

**Fuentes.** `SK` y `D`, como en [T-N14.5.1](#t-n14-5-1), con la misma fecha.
- Spec Kit, la extensión `github`: `SK`/extensions/github/README.md
- Spec Kit, la plantilla de tareas: `SK`/templates/tasks-template.md
- Spec Kit, «How to implement complex features in bounded runs»: `SK`/docs/how-to/complex-features.md
- Spec Kit, «How to break a large feature into smaller specifications»: `SK`/docs/how-to/spec-of-specs.md
- Spec Kit, el comando que abre una spec: `SK`/templates/commands/specify.md
- Spec Kit, la extensión `git`: `SK`/extensions/git/README.md, `SK`/extensions/git/commands/speckit.git.feature.md y `SK`/extensions/git/scripts/bash/create-new-feature-branch.sh
- Spec Kit, discusión 497 del repositorio (testimonio de un usuario): https://github.com/github/spec-kit/discussions/497
- Microsoft Learn, «Scale spec-driven development for team collaboration» (material de formación del proveedor): la dirección está en [T-N14.5.1](#t-n14-5-1)
- Asana, «Spec-driven development: The Good Parts - and what we learned after three months» (experiencia de una empresa; flujo propio; comparaciones sin control): https://asana.com/inside-asana/spec-driven-development
- H. Krishnan, «Spec-Driven Development – Adoption at Enterprise Scale», InfoQ, 19/2/2026 (analista): https://www.infoq.com/articles/enterprise-spec-driven-development
- B. Böckeler, «Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl», 15/10/2025 (analista): https://martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html
- Atlassian, «Spec-driven development in Jira» (parte interesada): https://www.atlassian.com/software/jira/guides/agentic-engineering/spec-driven-development-jira
- «GitHub Copilot on GitHub.com and GitHub Mobile»: `D`/copilot/concepts/copilot-surfaces/copilot-on-github
- «Best practices for using GitHub Copilot to work on tasks»: `D`/copilot/tutorials/cloud-agent/get-the-best-results
- «Using Copilot in the cloud on GitHub», sección «Assigning an issue to Copilot»: `D`/copilot/how-tos/use-copilot-agents/cloud-agent/use-cloud-agent-on-github
- «Autolinked references and URLs»: `D`/get-started/writing-on-github/working-with-advanced-formatting/autolinked-references-and-urls
- «REST API endpoints for issues»: `D`/rest/issues/issues
- EJ-N8.8 (AC, guía 5), el `tasks.md` de E1: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md`

<a id="t-n14-5-3"></a>
### T-N14.5.3 De las tareas a los issues, y cómo se sigue

Marca PPS: sin fuente en el Plan · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.6 (ver [T-N14.5.1](#t-n14-5-1)), EJ-N8.8 (AC, guía 5: ver [T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1)), EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace `taskstoissues`, el comando de Spec Kit que pasa las tareas a issues, y qué no hace; cuándo conviene usarlo, según la convención de reparto; y en qué dos lugares se mira el avance de una spec.

**Qué se necesita.** La convención y su issue padre ([T-N14.5.1](#t-n14-5-1)), los sub-issues ([T-N14.2.2](#t-n14-2-2)) y `tasks.md`, de la guía 5 ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)).

Una spec tiene un dueño, pero su lista de tareas puede ser larga, y a veces conviene que otra persona tome una parte. En ese momento las tareas, que hasta ahí vivían en un archivo del repositorio, necesitan algo que GitHub pueda asignar y mostrar: un issue. Spec Kit trae un comando para ese paso, opcional. Esta sección lo presenta con lo que dicen sus archivos, propone cuándo usarlo y dice dónde se mira después cuánto falta. Le sirve al dueño que reparte tareas, a quien las recibe y a quien coordina. Nada de lo que pide GitHub se corrió para esta guía: se captura con EJ-N14.7.

#### 2. Definición

**¿Con qué se convierten las tareas de una spec en pedidos que GitHub puede asignar y mostrar?**

**Respuesta: con `taskstoissues`, el comando de la extensión `github` de Spec Kit, oficial y opcional: lee `tasks.md` y crea un issue por cada tarea que todavía no tiene uno.**

Resuelve el salto del archivo al gestor sin copiar a mano. El archivo que presenta la extensión dice qué hace, en cuatro pasos: ubica la funcionalidad activa y carga su `tasks.md`; lee el remoto de git y «**stops unless it points at GitHub**» (se detiene si no apunta a GitHub); lista los issues del repositorio, abiertos y cerrados, y busca en sus títulos los identificadores de tarea; y crea los que faltan: «Creates issues titled `T001: <description>` only for task IDs that do not already have one». Por eso se puede volver a correr sin duplicar.

Tres cosas más, del mismo archivo:
- **No es parte del ciclo.** «Creating GitHub issues is provider-specific project management, not part of the provider-neutral Spec-Driven Development lifecycle» (crear issues es gestión de proyecto propia de un proveedor, no parte del ciclo de SDD). Estuvo en el núcleo y salió: el registro de cambios lo anota como «feat!: remove taskstoissues from core (#5053)».
- **Hay que instalarla.** «`specify init` does **not** install it»: se agrega con `specify extension add github`.
- **Pide un servidor MCP.** MCP (*Model Context Protocol*) es el protocolo con que un agente usa herramientas de afuera ([T-N11.3.3](../04-Agentes/Agentes.md#t-n11-3-3)). El comando necesita «The **GitHub MCP server** available to your coding agent, providing the `list_issues` and `issue_write` tools» (el servidor MCP de GitHub, que le da al agente una herramienta para listar issues y otra para escribirlos), y avisa: «Agents without MCP support […] cannot run this command as intended». Ese servidor entra a GitHub en nombre de una cuenta; cómo se instala y con qué credencial no está en los archivos leídos, y se captura con EJ-N14.7.

**Lo que el comando no hace, en los archivos leídos.** Se leyeron enteros los tres archivos de la extensión que lo definen: el que la presenta, el texto del comando y su manifiesto, que es el archivo donde la extensión declara qué trae y qué necesita. En ellos:
- **No cuelga los issues de un padre.** «Sub-issue» y «parent issue» no aparecen en la carpeta de la extensión. Los issues nacen sueltos: colgarlos del issue padre de la spec se hace a mano ([T-N14.2.2](#t-n14-2-2)).
- **No asigna.** La única línea con «assign» habla de asignar identificadores a las tareas, no personas.
- **No aparece cómo ordena.** La descripción dice «dependency-ordered GitHub issues» (issues ordenados por dependencia), pero en los pasos del comando no hay uno que marque dependencias entre los issues ni que les ponga etiquetas.
- **No cierra.** Tampoco aparece un paso que cierre el issue cuando la tarea se tilda en `tasks.md`.

**Qué no es:**
- **Un paso de la spec al issue.** En la `v1.4.9` no aparece un comando oficial que cree un issue por spec ([T-N14.5.2](#t-n14-5-2)). El issue padre lo pone el equipo.
- **Una sincronización.** Crea lo que falta; no actualiza ni cierra, en lo leído.
- **Los sub-issues de GitHub.** Son issues comunes, con el título `T001: …`.

**¿Qué tareas de una spec conviene pasar a issues?**

**Respuesta: según la convención de reparto, sólo las que el dueño le da a otra persona. Las que lleva él con su agente se quedan en `tasks.md`.**

Resuelve no duplicar la lista. El `tasks.md` de E1, el de la guía 5, tiene 80 tareas. El texto del comando no elige: «For each task in the list, use the GitHub MCP server to create a new issue» (por cada tarea de la lista, crea un issue), salvo las que ya tienen uno. Corrido así sobre E1, el equipo tendría un issue por tarea para repartir dos. Y lo que está en dos lugares se desactualiza en uno (Inf.).

Hay tres maneras de pasar sólo lo que se reparte, y ninguna se corrió para esta guía:
- **A mano.** Para dos o tres tareas, el dueño crea el issue de tarea como sub-issue del issue padre, con los pasos de [T-N14.2.2](#t-n14-2-2), y anota en él qué tareas de `tasks.md` cubre. Es lo que hace el caso.
- **Con el comando, acotado.** El comando empieza por lo que se le escribe al invocarlo: «You **MUST** consider the user input before proceeding (if not empty)» (tiene que considerar lo que escribió el usuario antes de seguir). Se le puede pedir que pase sólo algunas tareas. Que lo cumpla es SIN VERIFICAR: es una corrida con agente, que no da siempre lo mismo, y no se hizo.
- **En el archivo.** El curso de Microsoft propone anotar el reparto sin salir de `tasks.md`: «Document task assignments explicitly in tasks.md or your project management system. Mark each task with the assigned developer's name: "Task: Implement upload endpoint [Assigned: Alex]"». Ese formato es del curso, no de la plantilla de Spec Kit, y con él GitHub no muestra nada: sirve a un equipo que no usa el tablero.

GitHub Docs empuja para el otro lado, y hay que saberlo: partir un issue grande en chicos deja PR más chicos y permite avanzar en paralelo ([T-N14.2.2](#t-n14-2-2)). La convención no lo niega: dice que, con una spec, el corte fino ya está hecho en `tasks.md`, y que al gestor sube sólo lo que cambia de manos.

**Qué no es:**
- **Una regla de Spec Kit.** El archivo de la extensión dice que el comando es opcional y no dice cuándo usarlo.
- **Una prohibición.** Un equipo que quiere cada tarea en el tablero puede correr el comando entero; paga con una lista duplicada.
- **Repartir la spec.** La tarea que toma otra persona sigue siendo de la spec de su dueño: va en su rama y entra en su PR.

**¿Dónde se mira cuánto le falta a una spec, sin preguntarle a su dueño?**

**Respuesta: en dos lugares, uno por escalón. El tablero muestra en qué punto está cada spec, por su issue padre; `tasks.md`, en la rama de la spec, muestra cuántas tareas faltan.**

Resuelve que el seguimiento no dependa de reuniones. El curso de Microsoft nombra los dos lugares, sin elegir: las asignaciones van «in tasks.md or your project management system». La convención de reparto reparte así:
- **El tablero, para el equipo.** Cada spec es una tarjeta: su issue padre, con su estado, su asignado y lo que espera ([T-N14.2.3](#t-n14-2-3)). Los issues de tarea, si los hay, se pueden agrupar bajo la suya.
- **`tasks.md`, para el dueño y para quien revisa.** Es la lista con casillas que el agente va tildando al implementar: «For completed tasks, make sure to mark the task off as [X] in the tasks file» ([T-N8.3.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-3)). Dice el avance fino: cuántas tareas de cuántas.

Un límite, que es una inferencia de esta guía (Inf.): `tasks.md` vive en la rama de la spec. Hasta que esa rama se sube al remoto, nadie más lo ve; una vez arriba, se mira en GitHub eligiendo la rama. El estado del issue padre no se mueve solo cuando se tilda una tarea: lo mueve su dueño, o lo mueven las reglas de [T-N14.2.3](#t-n14-2-3).

**Las extensiones de la comunidad.** El catálogo de Spec Kit lista extensiones de terceros que prometen más: `project`, que según su descripción crea un issue padre por funcionalidad y un sub-issue por tarea; `team-assign`, que dice asignar las tareas de `tasks.md` a personas (su descripción, citada, está en [T-N14.1.1](#t-n14-1-1)); y `agent-assign`, que asigna tareas a agentes. Van rotuladas, las tres: el catálogo las marca `verified: false`, y el proyecto avisa que sus mantenedores «do **not review, audit, endorse, or support the extension code itself**» (no revisan, auditan, avalan ni dan soporte al código de la extensión). Para esta guía se leyó su descripción en el catálogo, no su código, y no se probaron.

**Qué no es:**
- **El estado del issue.** «In progress» no dice cuántas tareas van ([T-N14.2.3](#t-n14-2-3)).
- **Un informe.** Nadie lo escribe aparte: sale de las casillas y de las tarjetas.
- **La prueba de que está terminado.** Todas las casillas tildadas no reemplazan la verificación ni la revisión ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1), [T-N14.6.3](#t-n14-6-3)).

El artefacto que deja esta sección es la tabla de issues de tarea y la regla de dónde se mira cada cosa. La pregunta siguiente es del capítulo que viene: qué lleva el PR de la spec para que otro lo revise ([U-N14.6](#u-n14-6)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Las tareas que cambian de manos quedan en GitHub, y el avance se mira en dos escalones | C1: abajo |
| E1 | Ana reparte dos tareas de 80: las dos pantallas de la consulta, que toma Carla | — |
| E2 | Bruno lleva todas sus tareas con su agente: no hay issues de tarea, y su avance está en su `tasks.md` | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia (Inf.). En la línea tradicional (B) no hay `tasks.md`: las tareas en que la persona parte una historia nacen en el gestor, y el tablero es el único lugar del avance. En la línea C nacen en un archivo, y la pregunta de esta sección, cuáles suben al gestor, sólo existe ahí.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido propio. Usa dos que ya están, y uno que espera:
- **EJ-N14.6** (ver [T-N14.5.1](#t-n14-5-1)): de su tabla, la parte «Los issues de tarea».
- **EJ-N8.8** (AC, guía 5): el `tasks.md` de E1, en `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md`. De él se usan la cantidad de tareas y dos líneas.
- **EJ-N14.7** (ver [T-N14.2.1](#t-n14-2-1)): los issues que crea `taskstoissues` y cómo se cuelgan a mano del padre. Se captura con la publicación.

**Las dos tareas que cambian de manos.** Están en el `tasks.md` de E1, en la fase de la historia de consulta. Las líneas, como están en el archivo, cortadas a lo ancho:

```text
199:- [ ] T075 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/Tramo.razor` (`/tramos/{id:guid}`) con los cinco datos, «no enc
200:- [ ] T076 [P] [US3] Crear la página `src/EJ-N1.11.Tramos.Panel/Components/Pages/TramosDeRuta.razor` (`/rutas/{codigo?}`) con buscador de ruta y
```

Las dos llevan `[P]`, que en la plantilla de Spec Kit marca lo que puede ir en paralelo, y `[US3]`, su historia ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)). La orden que las muestra, y la que cuenta las 80 tareas, están en el `SALIDA.md` de EJ-N14.6:

```bash
grep -c "^- \[ \] T[0-9]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md
grep -n "^- \[ \] T07[56]" ../../05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md | cut -c1-150
```

**El issue de tarea (ILUSTRATIVO).** No sale de un repositorio: es un esquema de cómo queda `#18`, con el número y las personas inventados.

```text
#18  Pantalla de consulta de tramos           issue padre: #12      asignado: Carla
     Tareas de specs/001-alta-tramo/tasks.md: T075 y T076
     Rama: 001-alta-tramo (la de la spec; el dueño de la spec es Ana)
     Se cierra con su línea en el PR #24
```

**Lo que se ve.**
- **Un issue, dos tareas.** No hace falta un issue por tarea: `#18` junta las dos pantallas, que toma la misma persona.
- **El issue nombra las tareas, y no las copia.** El detalle sigue en `tasks.md`: si cambia ahí, el issue no queda viejo.
- **Carla trabaja en la rama de Ana.** La tarea es de la spec de E1, y entra en su PR. Cómo entrega Carla es convención de la guía: con commits en la rama `001-alta-tramo`, o con un PR contra esa rama, que revisa Ana, la dueña. Ese PR no apunta a la rama por defecto, y su `Closes #18` no vale ([T-N14.5.1](#t-n14-5-1)): por eso `#18` se cierra con su línea en el PR `#24`. La página de GitHub Docs que da esa regla, «Linking a pull request to an issue», trae otra vía, que no se corrió para esta guía: «You can also use closing keywords in a commit message. The issue will be closed when you merge the commit into the default branch» (la palabra clave también vale en el mensaje de un commit, y el issue se cierra cuando ese commit llega a la rama por defecto).
- **`#19` es el que hay que mirar.** En la tabla de EJ-N14.6 no tiene quién ni dice qué tarea es, y la comprobación lo avisa. Si ese trabajo no está en `tasks.md`, primero entra ahí, por la spec y el plan ([T-N14.4.3](#t-n14-4-3)), y después se reparte.

**Cómo se hace** (pasos de los archivos de Spec Kit y de GitHub Docs; no se corrieron para esta guía):
1. **A mano, que es lo que hace el caso.** En el issue `#12`, «Create sub-issue»; el título, el asignado y, en la descripción, las tareas que cubre. Los pasos y las órdenes de `gh` están en [T-N14.2.2](#t-n14-2-2).
2. **Con el comando.** Una vez, `specify extension add github`. Después, en el agente, `/speckit.github.taskstoissues`; en las integraciones que escriben los comandos con guion medio, como la de la guía 5, `/speckit-github-taskstoissues`. Hace falta el servidor MCP de GitHub. Los issues que crea se cuelgan del padre a mano.

#### 5. Preguntas guía

- Sos dueño de una spec con 40 tareas y vas a darle cinco a un compañero. ¿Cuántos issues creás, con qué, y qué anotás en cada uno?
  *Pista:* el segundo bloque de la parte 2, y «Lo que se ve», en la parte 4.
- Corriste `taskstoissues` y aparecieron los issues, sueltos y sin asignar. ¿Es un error del comando? ¿Qué te falta hacer a mano?
  *Pista:* «Lo que el comando no hace, en los archivos leídos», en el primer bloque de la parte 2.
- Quien coordina quiere saber si E1 llega al viernes. ¿Qué mira en el tablero, qué mira en `tasks.md`, y qué no le dice ninguno de los dos?
  *Pista:* el tercer bloque de la parte 2, con sus «qué no es».
- Alguien propone instalar una extensión de la comunidad que «hace todo esto sola». ¿Qué tres cosas le decís antes?
  *Pista:* «Las extensiones de la comunidad», en el tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el dueño lleva todas sus tareas, como Bruno: no hay nada que pasar a issues. Cuando el repositorio no está en GitHub: el comando se detiene. Y cuando el agente no tiene MCP: el comando no puede correr como está pensado.
  *Pista:* la fila E2 de la parte 3, y los pasos y requisitos del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| Ochenta issues, uno por tarea, para repartir dos | Un issue de tarea por lo que cambia de manos, colgado del issue padre |
| El issue de tarea copia el texto entero de la tarea | El issue nombra las tareas (`T075 y T076`) y la carpeta de la spec |
| «El comando ordena los issues por dependencia y los asigna» | «Crea un issue por tarea que no tenga uno; colgarlos, asignarlos y ordenarlos, en lo leído, es a mano» |
| Seguir el avance preguntando en el chat | El tablero para el punto de cada spec, y `tasks.md` para las tareas |
| Instalar una extensión comunitaria porque está en el catálogo | Leer su código antes, y decir que el catálogo la marca `verified: false` |
| Un trabajo nuevo que entra directo como issue de tarea | Primero a `tasks.md`, por la spec y el plan; después, el issue |

**Antipatrones.**
- **La lista doble.** Las mismas tareas en `tasks.md` y en issues, y nadie sabe cuál manda.
- **El issue huérfano.** Un issue de tarea sin padre: no se ve a qué spec pertenece.
- **La tarea sin tarea.** Un issue «de tarea» que no nombra ninguna de `tasks.md`.
- **El PR de la tarea contra la rama por defecto.** Saca la tarea de su spec, y el PR de la spec queda incompleto.
- **Creerle al tablero.** Dar una spec por avanzada porque su tarjeta dice «In progress».

**Puntos clave.**
- `taskstoissues` es oficial y opcional: crea un issue por cada tarea que no tiene uno, y pide el servidor MCP de GitHub.
- En sus archivos no aparece que cuelgue los issues de un padre, que los asigne ni que los cierre: eso es a mano.
- Convención de la guía: sube a issues sólo lo que cambia de manos.
- El avance se mira en dos escalones: el tablero, por el issue padre; `tasks.md`, por las tareas.
- Las extensiones de la comunidad van rotuladas: `verified: false`, código sin leer.

#### 7. Anexo

**La ficha del issue de tarea.** No tiene archivo propio: es lo que el dueño escribe en la descripción del issue, y la segunda tabla de `reparto.md` (EJ-N14.6). Cada campo, con la pregunta que lo completa:

| Campo | Pregunta que lo completa |
| --- | --- |
| Issue | ¿Con qué número lo sigue quien lo toma? |
| Tareas | ¿Qué identificadores de `tasks.md` cubre? |
| Issue padre | ¿De qué spec es? |
| Lo toma | ¿Qué persona, que no es el dueño, responde por estas tareas? |
| Rama | ¿En qué rama se trabaja? (La de la spec) |
| Se cierra | ¿Con qué línea, en qué PR? |

**Lista de verificación.**
- [ ] Cada issue de tarea cuelga del issue padre de su spec.
- [ ] Cada issue de tarea nombra tareas que están en `tasks.md`.
- [ ] Ningún issue de tarea está asignado al dueño de la spec.
- [ ] El PR de la spec trae una línea de cierre por cada issue de tarea.
- [ ] El equipo sabe qué se mira en el tablero y qué en `tasks.md`.
- [ ] Si se usa una extensión de la comunidad: alguien leyó su código.

**Fuentes.** `SK` y `D`, como en [T-N14.5.1](#t-n14-5-1), con la misma fecha.
- Spec Kit, la extensión `github`: `SK`/extensions/github/README.md, `SK`/extensions/github/commands/speckit.github.taskstoissues.md y `SK`/extensions/github/extension.yml
- Spec Kit, el registro de cambios: `SK`/CHANGELOG.md
- Spec Kit, el aviso sobre las extensiones de la comunidad y su catálogo: `SK`/extensions/README.md y `SK`/extensions/catalog.community.json
- Microsoft Learn, «Scale spec-driven development for team collaboration» (material de formación del proveedor): la dirección está en [T-N14.5.1](#t-n14-5-1)
- «Linking a pull request to an issue»: la dirección está en [T-N14.5.1](#t-n14-5-1)
- EJ-N8.8 (AC, guía 5), el `tasks.md` de E1: `Ejemplos/05-SDD/EJ-N8.8-Plan-Y-Tareas-E1/specs/001-alta-tramo/tasks.md`
- EJ-N14.6: `Ejemplos/08-SDD-En-Equipo/EJ-N14.6-Reparto-E1-E2/SALIDA.md`

<a id="u-n14-6"></a>
## U-N14.6 El PR: de la rama de la spec a la fusión

Marca PPS: complementario ([T-N14.6.1](#t-n14-6-1) a [T-N14.6.3](#t-n14-6-3)) · sin fuente en el Plan ([T-N14.6.4](#t-n14-6-4))

**Qué es.** La spec ya tiene dueño, rama e issue padre ([U-N14.5](#u-n14-5)). Falta el último tramo: que el trabajo de esa rama llegue a la rama principal del repositorio con otra persona que lo haya mirado. Ese tramo pasa por un pull request (PR): el pedido de integrar una rama, que otros revisan en GitHub. Este capítulo recorre las cuatro decisiones del PR en un equipo que trabaja con specs: qué entra en él y qué va en otro, qué lleva su descripción y cómo queda atado a su issue, qué mira quien lo revisa, y qué hace GitHub para que nadie fusione lo que no se revisó. La última depende del plan que tenga la cuenta de GitHub donde está el repositorio, y el capítulo dice qué se hace cumplir en cada caso. Qué es una rama corta y cómo se abre un PR no se vuelve a explicar: es del complemento de Entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)).

**Para quién.** El practicante que abre el PR de su spec o revisa el de un compañero, y quien administra el repositorio y decide qué reglas lleva la rama principal. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», con E1 y E2 como las dos funcionalidades cuyos PR se siguen, en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Abrís un PR de un solo propósito, lo describís con la plantilla del repositorio, lo atás a su issue, revisás el de otra persona con una lista de qué mirar, y configurás quién tiene que aprobar, sabiendo qué parte de esa configuración hace cumplir GitHub con el plan de tu cuenta y qué parte queda por acuerdo del equipo. Se comprueba con la prueba de identificación (la pregunta de cada sección, con el término tapado) y con los tres archivos que el capítulo deja: la plantilla del PR; `CODEOWNERS`, que dice a quién se le pide la revisión de cada carpeta; y el ruleset, que son las reglas de la rama principal. Ninguno se probó contra GitHub para esta guía: lo que pide un repositorio en GitHub (EJ-N14.7) se captura con la publicación del repositorio de guías, y hasta entonces ninguna sección muestra una pantalla ni una salida.

**Qué hay que saber antes.**
- [U-N14.5](#u-n14-5) (esta guía): la convención de reparto, con su tabla de reparto ([T-N14.5.1](#t-n14-5-1)), sus contras ([T-N14.5.2](#t-n14-5-2)) y los issues de tarea ([T-N14.5.3](#t-n14-5-3)).
- [U-N14.2](#u-n14-2) (esta guía): la asignación ([T-N14.2.2](#t-n14-2-2)), los estados ([T-N14.2.3](#t-n14-2-3)) y el cierre de un issue ([T-N14.2.4](#t-n14-2-4)).
- El complemento de Entorno: la rama corta y el PR que otro revisa ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)), y la integración continua, que compila y prueba cada PR ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)).
- La guía 5, [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4): la revisión de una funcionalidad por sus criterios ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)) y la matriz criterio → prueba ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1)).
- La guía 4, [T-N11.2.1](../04-Agentes/Agentes.md#t-n11-2-1): el agente.

**Cómo se lee.**
- **Los rótulos, «agente», el peso de cada fuente y las marcas de los ejemplos.** Son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1).
- **El peso de cada fuente, en este capítulo.** «Oficial» es GitHub Docs, la documentación de GitHub, y lo que el proyecto Spec Kit publica de sí mismo en su etiqueta `v1.4.9`. «Experiencia de una empresa» es la guía de revisión de código que Google publica para sus ingenieros: es práctica de una empresa, sin datos propios. De cada estudio, el texto dice si está revisado por pares o es un *preprint*, y si se leyó entero o sólo su resumen. «Proveedor» es una empresa que cuenta un estudio propio y vende una herramienta de revisión.
- **Cinco palabras.** El *diff* de un cambio es la lista de sus líneas agregadas y quitadas, archivo por archivo: es lo que GitHub muestra en la pestaña «Files changed» del PR. La *rama por defecto* (*default branch*) es la rama principal del repositorio, a la que apuntan los PR si nadie dice otra cosa; en el caso se llama `main`. La *rama base* de un PR es la rama que el PR va a modificar cuando se fusione. *Fusionar* (*merge*) es integrar la rama del PR en su rama base. *Aprobar* es una de las tres decisiones de una revisión ([T-N14.6.3](#t-n14-6-3)): no fusiona nada.
- **El plan de la cuenta.** GitHub tiene planes gratuitos y pagos, y algunas piezas de este capítulo sólo funcionan en un repositorio privado si el plan es pago. La guía no supone ninguno: [T-N14.6.4](#t-n14-6-4) dice qué vale en cada caso, con su página.
- **Las personas y los números.** Ana, Bruno y Carla, los issues `#12`, `#15`, `#18` y `#19` y los PR `#24` y `#25` son inventados (ILUSTRATIVO), y son los mismos de la tabla de reparto de [T-N14.5.1](#t-n14-5-1).
- **Las fuentes.** Las citas van en inglés, como están en la fuente, con su traducción cuando hace falta. La fecha de consulta está en «Fuentes», al final de la primera sección.

**Temas.** [T-N14.6.1 Un PR, un propósito](#t-n14-6-1) · [T-N14.6.2 La plantilla y el vínculo con el issue](#t-n14-6-2) · [T-N14.6.3 Revisar y aprobar](#t-n14-6-3) · [T-N14.6.4 Reglas de rama: ruleset y CODEOWNERS](#t-n14-6-4)

```mermaid
flowchart LR
  R["La rama de la spec<br/>con su dueño y su issue padre<br/>U-N14.5"] --> A["Decidir el alcance<br/>un PR, un propósito<br/>T-N14.6.1"]
  A --> D["Describirlo y atarlo al issue<br/>plantilla y Closes #n<br/>T-N14.6.2"]
  D --> V["Revisarlo<br/>otra persona, nunca el autor<br/>T-N14.6.3"]
  V --> F["Fusionar<br/>con las reglas de la rama,<br/>si el plan las hace cumplir<br/>T-N14.6.4"]
```

<a id="t-n14-6-1"></a>
### T-N14.6.1 Un PR, un propósito

Marca PPS: complementario · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.2 (Ext; ver [T-N14.2.1](#t-n14-2-1)), EJ-N14.7 (AC: se captura con la publicación; ver [T-N14.2.1](#t-n14-2-1)), EJ-N8.9 (AC, guía 5: ver [T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué entra en un PR y qué va en otro, midiendo por propósito y no por líneas; qué dicen y qué no dicen los estudios sobre el tamaño; y qué se hace cuando el PR de una spec queda demasiado grande para revisarlo de una vez.

**Qué se necesita.** La tabla de reparto, con una rama y un PR por spec ([T-N14.5.1](#t-n14-5-1)), y la rama corta con su PR ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)).

Un PR que mezcla la funcionalidad, un arreglo que apareció de paso y un cambio de formato obliga a quien revisa a separar con la cabeza lo que el autor juntó. Lo más probable es que mire por arriba y apruebe. Esta sección da el criterio para armar el PR antes de abrirlo: un solo propósito, que otra persona pueda revisar. Es el paso EQ-6 de la lámina de la guía. Sirve a quien abre el PR y también a quien lo recibe, que puede pedir que se parta. La convención de reparto pone un PR por spec, y una spec puede ser grande: la del alta de tramo cambió 81 archivos. La sección dice qué salidas hay para eso, qué cuesta cada una y cuál choca con una regla del Plan de Trabajo de la PPS.

#### 2. Definición

**¿Qué entra en este PR y qué va en otro?**

**Respuesta: entra lo que sirve a un solo propósito, que otra persona pueda revisar entero; lo demás va en otro PR. Es un PR de un propósito.**

Resuelve que quien revisa pueda decir, al terminar de leer, qué cambió y para qué. Tres fuentes lo piden, con distinto peso:

- **GitHub Docs (oficial).** «Small, focused pull requests are easier to review and safer to merge» (los PR chicos y enfocados son más fáciles de revisar y más seguros de fusionar). Y cuando el cambio crece: «consider splitting it into smaller pull requests that each serve one purpose» (conviene partirlo en PR más chicos, cada uno con un propósito). La página mide por propósito: no da una cantidad de líneas ni de archivos.
- **El proyecto Spec Kit (oficial, para sus propias contribuciones).** Su guía para contribuir pide lo mismo dos veces: «Keep your change as focused as possible. If there are multiple changes you would like to make that are not dependent upon each other, consider submitting them as separate pull requests» (si los cambios no dependen entre sí, van en PR separados), y, entre lo que cuenta como evidencia de un buen aporte, «one concern per pull request» (un asunto por PR). Son las reglas de un proyecto abierto para quienes le mandan cambios, no una recomendación general (EJ-N14.2).
- **La guía de revisión de Google (guía de una empresa).** Llama CL (*changelist*) a lo que acá es un PR, y dice: «the right size for a CL is **one self-contained change**» (el tamaño justo es un cambio que se sostiene solo). Lo abre en condiciones: el cambio trata «**just one thing**»; trae sus pruebas («The CL should include related test code»); deja el sistema andando; y no es tan chico que no se entienda para qué sirve.

**El propósito, con la convención de reparto.** La convención pone un PR por spec ([T-N14.5.1](#t-n14-5-1)). El propósito de ese PR es la funcionalidad de la spec, y entra todo lo que la spec pide: los documentos de la carpeta de la spec (`spec.md`, `plan.md`, `tasks.md` y los que los acompañan), el código y las pruebas. El curso de Microsoft sobre Spec Kit dice por qué conviene que viajen juntos: quien revisa ve la funcionalidad entera, con su spec, su plan, sus tareas y su código (la cita está en [T-N14.5.1](#t-n14-5-1)). Lo que no entra, aunque se haya hecho en la misma rama (convención de la guía):
- **El defecto que apareció de paso.** Tiene su issue y su PR ([T-N14.4.2](#t-n14-4-2)).
- **El cambio de formato o de estilo** en archivos que la spec no toca. La guía de Google pide mandarlo aparte: mezclado, «makes it hard to see what is being changed» (cuesta ver qué se cambia).
- **Lo de la otra spec.** Si el bacheo necesita algo del alta de tramo que todavía no está, espera a que se fusione: es la dependencia de la tabla de reparto.
- **El pedido nuevo que llegó a mitad de camino.** Primero se clasifica ([T-N14.4.1](#t-n14-4-1)); si agrega comportamiento, va a su propia spec ([T-N14.4.3](#t-n14-4-3)).

**Qué no es:**
- **Un PR chico.** Chico y de un propósito no son lo mismo: un PR de diez líneas que toca dos asuntos tiene dos propósitos.
- **Un PR por tarea.** En la convención, las tareas de `tasks.md` no son la unidad del PR. Sólo las que toma otra persona viajan en un PR propio, contra la rama de la spec ([T-N14.5.3](#t-n14-5-3)).
- **Un commit.** El PR junta los commits de la rama; la plantilla de tareas de Spec Kit pide «Commit after each task or logical group» (un commit por tarea o por grupo lógico), y eso es más fino que el PR.
- **La rama.** La rama es dónde se trabaja; el PR, lo que se propone fusionar de ella. Si en la rama quedó algo que no es del propósito, se saca antes de abrir el PR.

**¿Cuánto cambio puede mirar bien una persona en una revisión?**

**Respuesta: no hay una cifra que salga de GitHub ni de un estudio que la fije. Lo que se sostiene con datos es que, cuanto más grande el cambio, menos atención recibe cada parte. No se sostiene que lo chico se fusione antes ni que haga encontrar más defectos. Es el tamaño del PR, y esta guía no lo usa como regla.**

Resuelve no repetir un número de memoria. Cada dato, con su peso y su límite:

| Fuente y peso | Qué dice | Límite |
| --- | --- | --- |
| GitHub Docs (oficial) | «Review quality also degrades as pull request size increases. Reviewers may skim the result, miss issues, or procrastinate» (la calidad de la revisión baja con el tamaño: quien revisa lee por arriba, se le pasan cosas o lo posterga) | No da cifra ni cita un estudio |
| Estudio en Google, revisado por pares, sobre 9 millones de cambios (2018); leído en parte | «about 90% modify fewer than 10 files»; «the median number of lines modified is 24» (el 90 % toca menos de 10 archivos; la mediana es de 24 líneas). Concluye que sus datos apoyan «the value of reviewing small changes» | Describe lo que hace una empresa; no compara resultados por tamaño |
| Estudio de 330.343 PR de GitHub (*preprint*, 2026); sólo el resumen | La atención se diluye: «each additional modified file reduces the odds of receiving any review comment by about 8.7%». El riesgo no es lineal: «pull requests of about ten files have the lowest risk, while very small and very large ones have elevated rates» | Sin revisión por pares; asociaciones «modest», según el mismo resumen |
| Estudio de 845.316 PR (revisado por pares, 2022); sólo el resumen | «pull request size and composition do not relate to time-to-merge»: lo chico no se fusiona antes | Mide tiempo hasta fusionar, no calidad |
| Experimento con 28 personas (revisado por pares; en arXiv desde 2018); sólo el resumen | Partir el cambio da «fewer wrongly reported issues» (menos problemas mal señalados), pero «impacts neither understanding the change rationale nor the number of found defects» (no cambia cuánto se entiende ni cuántos defectos se encuentran) | Una muestra chica |
| Guía de Google (guía de una empresa) | «100 lines is usually a reasonable size for a CL, and 1000 lines is usually too large, but it's up to the judgment of your reviewer» (100 líneas suele ser razonable y 1.000 suele ser demasiado, pero lo decide quien revisa). Y la primera frase del párrafo: «There are no hard and fast rules» | Una práctica, sin datos |
| Un proveedor de herramientas de revisión, sobre un estudio propio en Cisco | «developers should review no more than 200 to 400 lines of code (LOC) at a time» | Lo cuenta quien vende la herramienta; el estudio original, de 2006, no se leyó |



**En GitHub Docs no aparece un máximo.** Se buscó en su buscador «pull request size» y «"pull request" size lines», y se miraron los ocho primeros resultados de cada consulta. Las tres páginas que hablan del tamaño no dan una cantidad de líneas ni de archivos. Los únicos números que aparecieron son técnicos: lo que la pantalla puede mostrar de un diff, no lo que conviene revisar. La búsqueda fue estrecha, en inglés y sólo en GitHub Docs: vale «en las páginas leídas no aparece», no «GitHub no lo dice en ningún lado».

**Qué no es:**
- **Un umbral.** Ninguna de las cifras de la tabla sirve para rechazar un PR por tener una línea de más.
- **Un motivo para partir lo que tiene un solo propósito.** La guía de Google lo dice del otro lado: un cambio no debe ser tan chico que no se entienda para qué sirve.
- **Una promesa de velocidad.** Con lo leído, partir ayuda a que se mire mejor, no a que se fusione antes.

**¿Qué se hace cuando el cambio de una spec no entra en una sola revisión?**

**Respuesta: se reparte la revisión antes de tocar el propósito. Hay cuatro salidas, de la que menos cambia la convención a la que más: revisar por fases un PR abierto desde el principio, llevar PR chicos contra la rama de la spec, apilar PR, o entregar por historia contra la rama por defecto.**

Resuelve el contra que quedó abierto en [T-N14.5.2](#t-n14-5-2): con un PR por spec, la rama vive más y el PR es más grande. El caso lo muestra con una medida de la guía 5: implementar el alta de tramo (E1) cambió 81 archivos, con 3.288 líneas nuevas (EJ-N8.9, AC, guía 5; la orden y su salida están en la parte 4). Es más de tres veces lo que la guía de Google llama «demasiado», y ocho veces los diez archivos del *preprint*. Las cuatro salidas, con lo que tiene detrás cada una:

1. **Revisar por fases un PR abierto desde el principio** (convención de la guía). El dueño abre el PR como borrador (*draft*) cuando termina la primera fase de su `tasks.md`. GitHub Docs: «Draft pull requests cannot be merged, and code owners are not automatically requested to review them» (un PR en borrador no se puede fusionar, y a los dueños del código no se les pide la revisión todavía). Quien revisa mira cada fase cuando se cierra, y al final recorre los criterios de la spec, no el diff entero ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)). No cambia la convención. Contra: al fusionar, el PR sigue siendo uno y grande.
2. **PR chicos contra la rama de la spec** (convención de la guía). Lo que toma otra persona entra a la rama de la spec por su propio PR, revisado; es el caso de Carla, con las tareas T075 y T076 ([T-N14.5.3](#t-n14-5-3)). El dueño puede hacer lo mismo con sus fases. El PR de la spec llega al final con partes que ya tuvieron una mirada. Contra: en esos PR la palabra de cierre no vale, porque no apuntan a la rama por defecto ([T-N14.6.2](#t-n14-6-2)), y alguien tiene que mirar igual el conjunto (Inf.). Tampoco los alcanzan las reglas de rama de esta guía, que apuntan sólo a la rama por defecto: su revisión queda por acuerdo del equipo, también con un plan pago ([T-N14.6.4](#t-n14-6-4); Inf.).
3. **Apilar PR.** Es lo que GitHub Docs propone para los cambios grandes: «A stack is a series of pull requests in the same repository where each pull request targets the branch of the pull request below it» (una pila es una serie de PR en la que cada uno apunta a la rama del que tiene debajo), y pide que cada capa sea «a single, coherent change that can be reviewed on its own». Su tutorial usa una extensión de la línea de órdenes de GitHub, `gh stack`, que hay que instalar. Esta guía no la instaló ni la probó. Qué pasa con la palabra de cierre de una capa alta cuando GitHub la reapunta a la rama por defecto: SIN VERIFICAR.
4. **Entregar por historia, contra la rama por defecto.** La plantilla de tareas de Spec Kit ordena las tareas por historia de usuario y propone entregar de a una: «Add User Story 1 → Test independently → Deploy/Demo (MVP!)», con la condición «Each story adds value without breaking previous stories» (cada historia suma valor sin romper las anteriores). MVP es la sigla de *Minimum Viable Product*, el producto mínimo viable: lo más chico que ya le da valor a quien lo usa; la plantilla de la spec de Spec Kit la escribe entera. La plantilla no nombra el PR: que cada historia sea un PR es una inferencia de esta guía (Inf.). Con esta salida la spec tiene varios PR: sólo el último lleva la palabra que cierra el issue padre, y la tabla de reparto los anota todos. Es la que más cambia la convención, que pasa de «un PR» a «una serie de PR» por spec.

**Lo que dice el Plan de Trabajo de la PPS.** Quien hace la práctica tiene una regla más: «ninguna rama queda abierta más de ocho horas de trabajo de su autor ni más de siete días corridos». Una rama que lleva la spec entera del alta de tramo, con sus 80 tareas, no la cumple (Inf.). Las salidas 1 y 2 no lo arreglan: la rama de la spec sigue abierta. La 4 es la que más se acerca, porque cada historia llega a la rama por defecto por su cuenta. La regla es del Plan y la explica el complemento de Entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)); cómo se combina con una spec grande lo acuerda el equipo con quien lo tutela, antes de repartir. Esta guía no lo probó con un equipo.

**Qué no es:**
- **Partir la spec en dos.** Spec Kit reserva esa salida para lo que no se puede manejar de otro modo, y por otro motivo ([T-N14.5.2](#t-n14-5-2)). Acá se reparte la revisión o la entrega; la spec sigue siendo una.
- **Fusionar sin revisar porque es grande.** Si no se puede revisar, no está listo para fusionarse.
- **Una elección por PR.** El equipo elige una salida al repartir y la anota; cambiarla en cada spec confunde a quien revisa.

El artefacto que deja esta sección es el alcance del PR: una frase que dice qué entra, y la lista de lo que quedó afuera con el issue de cada cosa. La pregunta siguiente lo usa: cómo se escribe ese alcance para que quien revisa lo vea, y cómo se ata al pedido ([T-N14.6.2](#t-n14-6-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada trabajo repartido llega a la rama por defecto en un PR que otra persona puede revisar | C1: abajo |
| E1 | Es la spec grande del caso: 81 archivos cambiados. Ahí hay que elegir una de las cuatro salidas | — |
| E2 | Es la spec chica: un PR alcanza. Lo que hay que cuidar es que no arrastre cambios del alta de tramo | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia (Inf.). En la línea tradicional (B), el propósito del PR es una historia o una tarea, y la rama dura horas ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). En la línea C, con la convención de reparto, el propósito es la spec, que trae varias historias: el PR nace más grande, y las cuatro salidas de la parte 2 existen por eso.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido en GitHub. Tiene una medida tomada de la guía 5, un ejemplo externo y una tabla del caso.

**EJ-N8.9 (AC, guía 5).** Demuestra cuánto cambia el repositorio al implementar una spec entera. Precondiciones: ninguna para leerlo; para repetirlo, las dos carpetas de ejemplo de la guía 5. Resultado registrado, en su `SALIDA.md` §1:

```text
$ git diff --stat <EJ-N8.8> <EJ-N8.9> | tail -1
 81 files changed, 3288 insertions(+), 110 deletions(-)
```

`<EJ-N8.8>` y `<EJ-N8.9>` son las carpetas del alta de tramo antes y después de implementar. Dónde: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`. No es la salida de un PR: es la diferencia entre dos carpetas, y da el orden de magnitud de lo que traería el PR `#24` si llevara toda la spec.

**EJ-N14.2 (Ext).** Demuestra cómo un proyecto real pide un asunto por PR. Qué mirar: en `CONTRIBUTING.md`, la sección «Submitting a pull request» y, dentro de «Evidence gate», el punto «Scope discipline». Dónde: el repositorio de Spec Kit, etiqueta `v1.4.9` (https://github.com/github/spec-kit/blob/v1.4.9/CONTRIBUTING.md).

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** De esta sección, el PR de E2 abierto en GitHub, con sus archivos. Dónde: `Ejemplos/08-SDD-En-Equipo/EJ-N14.7-Recorrido-En-GitHub/`, A CONSTRUIR.

**El alcance del PR `#25`, sobre el caso (ILUSTRATIVO).** No sale de un repositorio: es un esquema, con cambios inventados, para practicar la decisión. Bruno terminó el alta de bacheo (E2) y repasa lo que hay en su rama `002-alta-bacheo`:

| Lo que hay en la rama | ¿Entra en el PR `#25`? | Adónde va, si no |
| --- | --- | --- |
| La carpeta `specs/002-alta-bacheo/`, con la spec, el plan y las tareas | Sí: es lo que el PR implementa | — |
| El caso de uso, el endpoint y la pantalla del alta de bacheo, con sus pruebas | Sí: es el propósito | — |
| Un arreglo en la validación del código de tramo, que Bruno encontró probando | No: es un defecto del alta de tramo | A su issue y a su PR ([T-N14.4.2](#t-n14-4-2)) |
| El archivo de tramos pasado por el formateador | No: cambio de formato en algo que la spec no toca | A un PR aparte, o se descarta |
| «Marcar un bacheo como reparado», que el pedido original no traía | No: es comportamiento nuevo | Se clasifica ([T-N14.4.1](#t-n14-4-1)) |
| La corrección de un nombre en `plan.md`, que salió al implementar | Sí: el plan es parte de la spec y se mantiene con el código | — |

El alcance, en una frase: «Alta de un bacheo sobre un tramo que ya existe, con su spec; no incluye la modificación ni el arreglo de la validación del código de tramo (`#31`)». El `#31` también es inventado.

#### 5. Preguntas guía

- Tu rama tiene la funcionalidad de tu spec, un arreglo de otra pantalla y el archivo de configuración reordenado. ¿Cuántos PR abrís, y qué hacés con cada cosa antes de abrir el primero?
  *Pista:* «Lo que no entra», en el primer bloque de la parte 2, y la tabla de la parte 4.
- Un compañero te dice: «GitHub recomienda que un PR no pase de 400 líneas». ¿Qué le contestás, y de dónde sale ese número?
  *Pista:* la tabla del segundo bloque de la parte 2 y el párrafo «En GitHub Docs no aparece un máximo».
- Te toca revisar un PR de 81 archivos. ¿Qué le pedís al autor antes de empezar, y por dónde empezás?
  *Pista:* las salidas 1 y 2 del tercer bloque de la parte 2.
- Tu equipo trabaja con el Plan de Trabajo de la PPS y reparte por spec. ¿Qué regla del Plan choca con eso, y qué salida se le acerca más?
  *Pista:* «Lo que dice el Plan de Trabajo de la PPS», en el tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el cambio es un defecto o un cambio chico: su PR ya es de un propósito y no hay spec que repartir ([T-N14.4.2](#t-n14-4-2)). Y cuando el equipo reparte por historia o por tarea ([T-N14.1.2](#t-n14-1-2)): ahí el PR es el de la rama corta de [T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2).
  *Pista:* los «qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Alta de bacheo y arreglos varios» | «Alta de un bacheo sobre un tramo que ya existe»; el arreglo, en su PR |
| «No pases de 400 líneas» | «Un propósito; si no se puede revisar de una vez, se reparte la revisión» |
| Un PR de 81 archivos que aparece el último día | El PR abierto como borrador desde la primera fase, revisado por fases |
| Partir la spec en dos para que los PR sean chicos | La spec entera, con la revisión o la entrega repartidas |
| «Los PR chicos se fusionan más rápido» | «Con el tamaño cae la atención de quien revisa; que se fusionen antes no se sostiene» |
| El formateo de todo el proyecto dentro del PR de la funcionalidad | El formateo, en un PR aparte |

**Antipatrones.**
- **El PR bolsa.** Todo lo que se hizo desde el último PR, sin un propósito que lo junte.
- **La cifra mágica.** Rechazar o aprobar por cantidad de líneas.
- **El PR sorpresa.** Semanas de trabajo que nadie vio, puestas a revisar de un día para el otro.
- **El arreglo de contrabando.** Un defecto reparado dentro del PR de otra cosa, sin issue: no queda rastro de que existió.
- **Cambiar de salida en cada spec.** Quien revisa no sabe qué esperar.

**Puntos clave.**
- Un PR se mide por su propósito, no por sus líneas: lo dicen GitHub Docs, la guía de Spec Kit para sus contribuciones y la guía de una empresa.
- En las páginas leídas de GitHub Docs no aparece un máximo de líneas ni de archivos.
- Con el tamaño cae la atención de quien revisa. No se sostiene que lo chico se fusione antes ni que haga encontrar más defectos.
- Con la convención de reparto, el propósito del PR es la spec; lo que apareció de paso va en otro PR, con su issue.
- Si el PR de la spec no entra en una revisión, hay cuatro salidas. El equipo elige una al repartir.
- La regla del Plan de Trabajo de la PPS sobre el tiempo de una rama choca con la rama por spec, y se acuerda antes.

#### 7. Anexo

**La ficha del alcance.** No tiene archivo propio: es lo que el autor decide antes de abrir el PR y después escribe en el primer apartado de la plantilla ([T-N14.6.2](#t-n14-6-2)). Cada campo, con la pregunta que lo completa:

| Campo | Pregunta que lo completa |
| --- | --- |
| Propósito | ¿Qué cambia para quien usa el sistema, en una frase? |
| Issue | ¿Qué pedido cumple? Si es el PR de una spec, su issue padre |
| Qué entra | ¿Qué carpetas y qué pruebas trae, y de qué spec son? |
| Qué quedó afuera | ¿Qué apareció de paso, y en qué issue quedó anotado? |
| Cómo se revisa | ¿De una vez, por fases o por partes ya revisadas? ¿Por dónde conviene empezar? |

**Lista de verificación.**
- [ ] El propósito del PR se dice en una frase, sin «y además».
- [ ] Todo lo que trae el PR sirve a ese propósito.
- [ ] Lo que apareció de paso tiene su issue y no está en el PR.
- [ ] Las pruebas del cambio vienen en el mismo PR.
- [ ] Si el PR es grande, el equipo sabe con qué salida se revisa, y el autor la nombra.
- [ ] Nadie del equipo usa una cantidad de líneas como regla.

**Fuentes.** Consultadas el 9/12/2026. `SK` es el repositorio de Spec Kit en su etiqueta `v1.4.9`, `https://github.com/github/spec-kit/blob/v1.4.9`; `D`, GitHub Docs, `https://docs.github.com/en`; `G`, la guía de prácticas de ingeniería de Google, `https://github.com/google/eng-practices/blob/master/review`; `master` es una rama y se mueve: lo citado se leyó en el commit `3bb3ec2`.
- «Helping others review your changes»: `D`/pull-requests/collaborating-with-pull-requests/getting-started/helping-others-review-your-changes
- «Stack code changes in pull requests»: `D`/pull-requests/tutorials/stack-code-changes-in-pull-requests
- «About pull requests», sección «Draft pull requests»: `D`/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests
- Spec Kit, la guía para contribuir: `SK`/CONTRIBUTING.md
- Spec Kit, la plantilla de tareas: `SK`/templates/tasks-template.md
- Google, «Small CLs»: `G`/developer/small-cls.md; «What to look for in a code review»: `G`/reviewer/looking-for.md
- Sadowski y otros, «Modern Code Review: A Case Study at Google», ICSE-SEIP 2018: https://sback.it/publications/icse2018seip.pdf (copia del autor)
- Rahman, Codabux y Roy, «Does Order Matter? An Empirical Investigation into the Impact of File Ordering on Code Review Effectiveness», 2026 (*preprint*): https://arxiv.org/abs/2609.22610
- Kudrjavets, Nagappan y Rastogi, «Do Small Code Changes Merge Faster? A Multi-Language Empirical Investigation», MSR 2022: https://arxiv.org/abs/2203.05045
- di Biase y otros, «The effects of change decomposition on code review — a controlled experiment», PeerJ Computer Science: https://arxiv.org/abs/1805.10978
- SmartBear, «Best Practices for Code Review» (proveedor): https://smartbear.com/learn/code-review/best-practices-for-peer-code-review/
- El Plan de Trabajo de la PPS, «Integración frecuente».
- EJ-N8.9: `Ejemplos/05-SDD/EJ-N8.9-Converge-Y-Matriz-E1/SALIDA.md`

<a id="t-n14-6-2"></a>
### T-N14.6.2 La plantilla y el vínculo con el issue

Marca PPS: complementario · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.2 (ver [T-N14.2.1](#t-n14-2-1)), EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A dejar en el repositorio una plantilla que arma la descripción de cada PR, a llenarla para el PR de una spec, y a atar el PR a su issue con una palabra de cierre, sabiendo cuándo esa palabra no hace nada.

**Qué se necesita.** El alcance del PR ([T-N14.6.1](#t-n14-6-1)), el issue padre de la spec ([T-N14.5.1](#t-n14-5-1)) y permiso de escritura en el repositorio.

Quien revisa abre el PR sin haber estado en la cabeza del autor. Si la descripción dice «cambios del alta de bacheo», tiene que reconstruir solo qué pedido se cumple, qué criterios cubre y cómo se probó. Esta sección deja eso escrito de una vez para todos los PR: un archivo del repositorio que GitHub copia en la descripción de cada PR nuevo, con los apartados que el equipo quiere ver siempre. Y suma el vínculo: una línea que, al fusionar, cierra el issue. Le sirve al autor, que no se olvida de nada, y a quien revisa, que encuentra cada cosa en el mismo lugar. La plantilla de esta guía es un archivo, `pull_request_template.md`. No se probó contra GitHub.

#### 2. Definición

**¿Cómo sabe quien revisa qué cambia, por qué y qué pedido cierra?**

**Respuesta: por la descripción del PR, que una plantilla del repositorio deja armada con los apartados que el equipo quiere ver siempre.**

Resuelve que cada PR llegue con el mismo contexto, sin depender de la memoria del autor. GitHub Docs dice qué hace: «When you add a pull request template to your repository, project contributors will automatically see the template's contents in the pull request body» (quien abre un PR ve el contenido de la plantilla en el cuerpo del PR). Lo demás, punto por punto:

- **Dónde va.** La página admite tres lugares: la raíz del repositorio, la carpeta `docs/` o la carpeta `.github/`. Para el último: «To store your file in a hidden directory, name the pull request template `.github/pull_request_template.md`». Esta guía usa ése, junto al formulario de issue ([T-N14.3.2](#t-n14-3-2)).
- **Desde cuándo vale.** «Templates are available to collaborators when they are merged into the repository's default branch» (las plantillas están disponibles cuando están fusionadas en la rama por defecto). El archivo en una rama sin fusionar no hace nada.
- **Qué sugiere pedir.** La página nombra tres cosas: «A reference to a related issue», «A description of the changes proposed in the pull request» y «@mentions of the person or team responsible for reviewing proposed changes» (la referencia a un issue, la descripción de los cambios y la mención de quien revisa).
- **Es Markdown, no un formulario.** Los formularios con campos son de los issues: «Issue forms are not supported for pull requests». La plantilla del PR es texto que el autor edita.
- **Las instrucciones van en comentarios.** Lo que se escribe entre `<!--` y `-->` no se ve en la descripción publicada: «You can tell GitHub to hide content from the rendered Markdown by placing the content in an HTML comment». La plantilla de Spec Kit los usa así, y la de esta guía también.



**Qué suma esta guía (convención de la guía).** A lo que sugiere GitHub, la plantilla le agrega lo que necesita quien revisa una spec:
- **La spec.** La carpeta, los criterios que el PR cubre y las tareas que quedaron sin marcar. Quien revisa recorre los criterios, no el diff ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)).
- **Qué quedó afuera.** El alcance de [T-N14.6.1](#t-n14-6-1), a la vista.
- **Cómo se probó y qué mirar primero.** GitHub Docs lo pide en prosa: «Good context often explains why the change is needed, what changed, and where reviewers should pay special attention» (por qué hace falta, qué cambió y dónde conviene que quien revisa preste atención). Y pide que el autor se revise antes: «A self-review can include reading the diff, checking for accidental changes, and making sure relevant builds or tests have run».
- **El uso de IA.** El modelo es la plantilla del proyecto Spec Kit, que tiene tres apartados: «Description», «Testing» y «AI Disclosure». Su guía para contribuir dice qué tiene que nombrar esa declaración: «The agent/tool», «The model(s)», «The settings/mode» y «The extent» (el agente o la herramienta, el modelo, el modo y cuánto hizo). Y aclara para qué no sirve: «this disclosure does not change the level of scrutiny a contribution receives» (declararlo no cambia cuánto se examina el aporte). Es la regla de un proyecto para sus contribuciones; esta guía la toma porque en el equipo cada dueño trabaja con su agente, y quien revisa tiene que saberlo.



**Si el PR lo abre el agente.** El agente puede escribir la descripción, y entonces la llena con la misma plantilla: se le pide que lea el archivo y complete cada apartado (convención de la guía). Si GitHub pone la plantilla sola cuando el PR se abre con una orden y no desde la página, la página leída no lo dice: SIN VERIFICAR; se comprueba al capturar EJ-N14.7. El proyecto Spec Kit, para sus contribuciones, pide además que la declaración sea continua: «the PR body, each agent-authored commit, and each AI-generated PR comment or reply must independently identify the agent's involvement» (el cuerpo del PR, cada commit del agente y cada comentario generado tienen que decir, cada uno, que intervino el agente).

**Qué no es:**
- **Un formulario.** No hay campos obligatorios: el autor puede borrar un apartado. Que esté completo lo mira quien revisa.
- **La spec.** La descripción apunta a la carpeta de la spec; no la copia.
- **Una lista para tildar sin leer.** Un apartado con «ok» no le dice nada a quien revisa.
- **Lo mismo que el formulario de issue.** El formulario ordena el pedido ([T-N14.3.2](#t-n14-3-2)); la plantilla, el cambio que lo cumple.

**¿Qué hace que el pedido se cierre solo cuando el cambio entra a la rama principal?**

**Respuesta: una palabra clave de cierre delante del número del issue, en la descripción del PR: `Closes #15`. Vale sólo si el PR apunta a la rama por defecto.**

Resuelve que el issue y el cambio no queden desconectados: el equipo ve desde el issue quién lo está resolviendo, y nadie tiene que acordarse de cerrarlo. GitHub Docs: «You can link a pull request or branch to an issue to show that a fix is in progress and to automatically close the issue when the pull request or branch is merged» (el vínculo muestra que hay un arreglo en curso y cierra el issue al fusionar). Lo que hay que saber:

- **Las palabras.** Son nueve: `close`, `closes`, `closed`, `fix`, `fixes`, `fixed`, `resolve`, `resolves` y `resolved`. Se pueden escribir con dos puntos o en mayúsculas: «`Closes: #10`, `CLOSES #10`, or `CLOSES: #10`». Esta guía usa siempre `Closes`.
- **Dónde se escriben.** En la descripción del PR. También valen en el mensaje de un commit, con una diferencia: el issue se cierra, pero «the pull request that contains the commit will not be listed as a linked pull request» (el PR no queda en la lista de vinculados). Por eso van en la descripción.
- **Varios issues.** Cada uno con su palabra: «Use full syntax for each issue», con el ejemplo `Resolves #10, resolves #123`. Un PR admite hasta diez issues vinculados. Así se cierran, en el PR de la spec, el issue padre y los issues de tarea ([T-N14.5.1](#t-n14-5-1)).
- **A mano.** Quien tiene permiso de escritura puede vincular sin palabra clave, desde la barra lateral del PR o del issue, en «Development».
- **Lo que mueve.** «Linking a pull request can also move the issue's status to In progress or In review» (vincular puede pasar el issue a «In progress» o «In review»). Los estados están en vista previa al 9/12/2026 ([T-N14.2.3](#t-n14-2-3)).
- **Para deshacerlo.** Si el vínculo se hizo con una palabra clave, hay que editar la descripción y sacarla.



**El límite.** «The special keywords in a pull request description are interpreted only when the pull request targets the repository's *default* branch. If the pull request targets *any other branch*, then these keywords are ignored, no links are created, and merging the PR has no effect on the issues» (las palabras clave sólo se interpretan si el PR apunta a la rama por defecto; si apunta a otra, se ignoran, no se crea el vínculo y fusionar no hace nada con los issues). En un equipo que trabaja con una rama por spec, eso pasa cada vez que alguien abre un PR contra la rama de la spec de otro: el de Carla, con las tareas T075 y T076, no cierra `#18`. La línea que lo cierra va en el PR de la spec, el `#24`, que sí apunta a la rama por defecto.

**Qué no es:**
- **Una mención.** `#15` solo, sin la palabra adelante, no cierra nada.
- **Un cierre al aprobar.** El issue se cierra cuando el PR se fusiona, no cuando alguien lo aprueba ([T-N14.6.3](#t-n14-6-3)).
- **Una prueba de que el pedido se cumplió.** `Closes #15` cierra el issue aunque el PR no cubra sus criterios: eso lo mira quien revisa.
- **El único cierre.** Un issue también se cierra a mano, con su motivo ([T-N14.2.4](#t-n14-2-4)).

El artefacto que deja esta sección es un PR descripto y vinculado: quien lo abre sabe qué pedido cumple y qué mirar. La pregunta siguiente es la de esa persona: qué mira antes de aprobar, y si puede aprobarlo ([T-N14.6.3](#t-n14-6-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada PR del equipo llega con el mismo contexto y atado a su issue: el avance se ve desde el issue y desde el tablero | C1: abajo |
| E1 | El PR `#24` cierra el issue padre `#12` y los issues de tarea `#18` y `#19`, una línea cada uno | — |
| E2 | El PR `#25` cierra `#15`. Es el ejemplo de la parte 4 | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 hay diferencia. La plantilla del complemento de Entorno, pensada para la línea tradicional (B), tiene cuatro apartados: qué cambia, cómo se prueba, avisos de terceros y revisores ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). La de esta guía los conserva, tres con el título ajustado («Qué cambia y por qué», «Cómo se probó» y «Quién revisa»), y suma los de la línea C: la spec, lo que quedó afuera y el uso de IA. «Quién revisa» mantiene la regla del Plan de Trabajo de la PPS, entera: dos personas, una de ellas el referente del tema, si el cambio toca el esquema, la seguridad o las capas, o es del primer incremento ([T-N14.6.3](#t-n14-6-3)). Un equipo que usa las dos líneas en el mismo repositorio deja la de esta guía: en un cambio sin spec, el apartado «Spec» se llena con «sin spec».

#### 4. Ejemplos concretos

**EJ-N14.2 (Ext).** De esta sección, la plantilla de PR del proyecto Spec Kit. Qué mirar: sus tres apartados y cómo usa los comentarios para dar instrucciones. Dónde: `.github/PULL_REQUEST_TEMPLATE.md`, en la etiqueta `v1.4.9` (https://github.com/github/spec-kit/blob/v1.4.9/.github/PULL_REQUEST_TEMPLATE.md). Tiene 25 líneas.

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** De esta sección, el PR abierto con la plantilla, el issue vinculado y el issue cerrado al fusionar. Esta guía no escribe cómo se ve hasta tener la captura.

**La descripción del PR `#25`, con la plantilla (ILUSTRATIVO).** No sale de GitHub: es la descripción que Bruno escribiría para el PR del alta de bacheo (E2), con datos inventados. Los criterios son los de la historia HC-5 del caso de estudio; la spec de E2 no se escribió para esta guía, y por eso los números de criterio no figuran. Donde iría el resultado de una corrida, el ejemplo lo dice y no lo inventa.

```markdown
## Qué cambia y por qué
Se puede dar de alta un bacheo sobre un tramo que ya existe, con su progresiva y su área,
por la API y desde el panel. Hasta ahora el inventario sólo tenía tramos.

## Issue
Closes #15

## Spec
- Carpeta: `specs/002-alta-bacheo/`
- Criterios que cubre: los del alta de un bacheo (HC-5). La modificación (HC-6) no está en esta spec.
- Tareas de `tasks.md` que quedan sin marcar, y por qué: ninguna.

## Qué quedó afuera
- Un defecto en la validación del código de tramo, que apareció probando: está en #31.
- «Marcar un bacheo como reparado»: es comportamiento nuevo; está pedido aparte.

## Cómo se probó
(Acá va la orden que corrió Bruno y el resumen de su salida, copiado de la terminal.)
Para verlo andar: levantar el sistema, dar de alta un bacheo sobre el tramo de ejemplo
y consultarlo.

## Qué mirar primero
La regla que rechaza un bacheo fuera de la longitud del tramo: es la única que cruza
datos del tramo con datos del bacheo.

## Uso de IA
Sí. Un agente de código, supervisado: revisé cada paso antes de seguir.
Hizo el plan, las tareas, el código y las pruebas; la spec la escribí con quien hizo el pedido.
(Acá van el nombre del agente y el modelo que usó Bruno.)

## Avisos de terceros
No agrega componentes.

## Quién revisa
Ana. No toca el esquema de tramos ni la seguridad: alcanza con una persona.
```

**Cómo se lee.**
- **El primer apartado es el alcance.** Una frase para quien usa el sistema, no una lista de archivos.
- **`Closes #15` va solo en su renglón.** Es el issue padre de la spec. Bruno no repartió tareas, así que no hay más líneas.
- **«Qué quedó afuera» nombra issues.** Lo que apareció de paso no se pierde y no entra.
- **«Cómo se probó» no se escribe de memoria.** Va la orden y lo que dio.
- **«Quién revisa» sale de la tabla de reparto.** Ana, que es la otra dueña; el dueño no aprueba su propio PR ([T-N14.6.3](#t-n14-6-3)).

**La versión mala.** El mismo PR, como llega cuando no hay plantilla:

```markdown
Alta de bacheo. Ya anda, falta que lo miren.
```

No dice qué pedido cumple, así que al fusionar el issue `#15` queda abierto. No dice qué spec implementa, cómo se probó ni qué quedó afuera: quien revisa tiene que preguntarlo todo, o aprobar sin saberlo.

**Cómo se pone la plantilla en el repositorio** (pasos de la página de GitHub Docs; no se corrieron para esta guía):
1. Copiar `pull_request_template.md` a la carpeta `.github/` del repositorio, en una rama nueva.
2. Abrir un PR con ese archivo, y fusionarlo en la rama por defecto.
3. Desde ahí, cada PR nuevo trae la plantilla en su descripción.

#### 5. Preguntas guía

- Abrís el PR de tu spec, que tiene un issue padre y dos issues de tarea. Escribí el apartado «Issue»: ¿cuántos renglones lleva, y qué palabra va en cada uno?
  *Pista:* «Varios issues», en el segundo bloque de la parte 2.
- Un compañero abrió un PR contra la rama de tu spec, con `Closes #18`. Se fusionó y `#18` sigue abierto. ¿Qué pasó, y dónde tiene que ir esa línea?
  *Pista:* «El límite», en el segundo bloque de la parte 2.
- Te llega un PR cuya descripción dice «Uso de IA: sí». ¿Qué le falta a ese apartado para que te sirva?
  *Pista:* «El uso de IA», en el primer bloque de la parte 2.
- Agregaste la plantilla al repositorio en una rama, y los PR nuevos siguen saliendo vacíos. ¿Por qué?
  *Pista:* «Desde cuándo vale», en el primer bloque de la parte 2.
- ¿Cuándo no aplica? La palabra de cierre no aplica en un PR que no apunta a la rama por defecto. La plantilla entera no aplica, tal como está, si el equipo no trabaja con specs: alcanza con la de [T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2).
  *Pista:* «El límite», y el párrafo de C1 en la parte 3.

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Alta de bacheo. Ya anda» | Qué cambia para quien usa el sistema, y por qué |
| `#15` suelto en el texto | `Closes #15`, en su renglón |
| `Closes #12, #18` | `Closes #12` y `Closes #18`, cada uno con su palabra |
| «Probado» | La orden que se corrió y lo que dio |
| «Uso de IA: sí» | El agente, el modelo, si trabajó solo o supervisado, y qué hizo |
| La plantilla copiada sin tocar, con los comentarios y nada más | Cada apartado lleno, o con «no» y el motivo |

**Antipatrones.**
- **La plantilla de adorno.** El archivo está, y los PR llegan con los apartados vacíos.
- **El cierre que no cierra.** La palabra clave en un PR que apunta a la rama de una spec.
- **La descripción que repite el diff.** Una lista de archivos cambiados: eso ya lo muestra GitHub.
- **Esconder al agente.** Presentar como escrito a mano lo que hizo el agente, o al revés.
- **El resultado inventado.** «Todas las pruebas pasan», sin haberlas corrido.

**Puntos clave.**
- La plantilla es un archivo Markdown, `.github/pull_request_template.md`, y vale desde que está en la rama por defecto.
- GitHub sugiere pedir el issue, la descripción del cambio y quién revisa; la spec, lo que quedó afuera y el uso de IA los suma esta guía.
- `Closes #n` en la descripción cierra el issue al fusionar; para varios issues, una palabra por cada uno.
- La palabra de cierre se ignora si el PR no apunta a la rama por defecto.
- La plantilla no obliga: que la descripción esté completa lo mira quien revisa.

#### 7. Anexo

**La plantilla, comentada.** El archivo es `pull_request_template.md`, en `Plantillas/` de esta guía; se copia a `.github/` del repositorio. Va entero, sin el comentario de su cabecera, que dice dónde va y de dónde sale cada apartado. La pregunta de cada apartado está en su comentario:

```markdown
## Qué cambia y por qué
<!-- ¿Qué cambia para quien usa el sistema, en una o dos frases? ¿Por qué hace falta? -->

## Issue
<!-- ¿Qué pedido cumple? La palabra de cierre sólo vale si este PR apunta a la rama por defecto.
     Un renglón por issue, cada uno con su palabra: «Closes #12», «Closes #18». -->
Closes #

## Spec
<!-- ¿De qué spec es? Si el cambio no lleva spec (un defecto o un cambio chico), escribí «sin spec» y por qué. -->
- Carpeta: `specs/NNN-nombre/`
- Criterios que cubre:
- Tareas de `tasks.md` que quedan sin marcar, y por qué:

## Qué quedó afuera
<!-- ¿Qué apareció de paso y no entra en este PR? ¿En qué issue quedó anotado? -->

## Cómo se probó
<!-- ¿Qué orden corriste y qué dio? ¿Qué tiene que hacer quien revisa para verlo andar? -->

## Qué mirar primero
<!-- ¿Por dónde conviene empezar la revisión? ¿Hay algo de lo que no estés seguro? -->

## Uso de IA
<!-- ¿Con qué agente y qué modelo? ¿Trabajó solo o lo fuiste revisando paso a paso?
     ¿Qué hizo: documentos, código, pruebas? Si no usaste, escribí «no». -->

## Avisos de terceros
<!-- ¿Agrega un componente de otro? ¿Está su fila en el archivo de avisos de terceros? Si no agrega, escribí «no». -->

## Quién revisa
<!-- ¿Quién, que no sea el autor? Si el equipo sigue el Plan de Trabajo de la PPS y el cambio toca
     el esquema de datos, la seguridad o las capas, o es del primer incremento: dos personas,
     una de ellas el referente del tema. -->
```

De dónde sale cada apartado:

| Apartado | De dónde sale |
| --- | --- |
| Qué cambia y por qué | GitHub Docs: la descripción de los cambios |
| Issue | GitHub Docs: la referencia a un issue, y la palabra de cierre |
| Spec | Convención de la guía |
| Qué quedó afuera | Convención de la guía ([T-N14.6.1](#t-n14-6-1)) |
| Cómo se probó | Convención de la guía; el modelo es «Testing», de la plantilla de Spec Kit |
| Qué mirar primero | GitHub Docs lo pide en prosa; como apartado, convención de la guía |
| Uso de IA | Convención de la guía; el modelo es «AI Disclosure», de Spec Kit |
| Avisos de terceros | La plantilla del complemento de Entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)) |
| Quién revisa | GitHub Docs: la mención de quien revisa. La segunda persona es del Plan de Trabajo de la PPS ([T-N14.6.3](#t-n14-6-3)) |

**Lista de verificación.**
- [ ] El archivo está en `.github/pull_request_template.md`, fusionado en la rama por defecto.
- [ ] El primer apartado dice qué cambia para quien usa el sistema.
- [ ] Hay una palabra de cierre por cada issue que el PR cumple, y el PR apunta a la rama por defecto.
- [ ] El apartado «Spec» nombra la carpeta y los criterios, o dice «sin spec» y por qué.
- [ ] «Cómo se probó» trae la orden y su resultado, copiados y no recordados.
- [ ] «Uso de IA» dice agente, modelo, modo y alcance, o «no».
- [ ] Quien revisa no es el autor.

**Fuentes.** `SK` y `D`, como en [T-N14.6.1](#t-n14-6-1), con la misma fecha.
- «Creating a pull request template for your repository»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/creating-a-pull-request-template-for-your-repository
- «About issue and pull request templates»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/about-issue-and-pull-request-templates
- «Syntax for issue forms»: `D`/communities/using-templates-to-encourage-useful-issues-and-pull-requests/syntax-for-issue-forms
- «Basic writing and formatting syntax», sección «Hiding content with comments»: `D`/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax
- «Linking a pull request to an issue»: `D`/issues/tracking-your-work-with-issues/using-issues/linking-a-pull-request-to-an-issue
- «Helping others review your changes»: `D`/pull-requests/collaborating-with-pull-requests/getting-started/helping-others-review-your-changes
- Spec Kit, la plantilla de PR: `SK`/.github/PULL_REQUEST_TEMPLATE.md
- Spec Kit, la guía para contribuir, sección «AI contributions in Spec Kit»: `SK`/CONTRIBUTING.md
- La plantilla de esta guía: `Guias/08-SDD-En-Equipo/Plantillas/pull_request_template.md`

<a id="t-n14-6-3"></a>
### T-N14.6.3 Revisar y aprobar

Marca PPS: complementario · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué mirar en el PR de otra persona antes de dar el visto bueno, con qué decisión se cierra una revisión en GitHub, y quién puede aprobar: nunca el autor.

**Qué se necesita.** Un PR descripto y vinculado a su issue ([T-N14.6.2](#t-n14-6-2)), y la revisión por criterios de la guía 5 ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)).

Revisar es el momento en que el trabajo de una persona con su agente pasa por los ojos de otra. Es el paso EQ-7 de la lámina, y su pregunta es si otra persona entiende el cambio y lo aprueba. GitHub da el mecanismo completo: comentarios en las líneas, sugerencias, y tres decisiones para cerrar la revisión. De qué mirar dice poco: contexto y seguridad. Lo demás, que es diseño, pruebas y legibilidad, esta guía lo toma de la guía de revisión de una empresa, y lo rotula así. La sección sirve a quien revisa, que necesita una lista, y a quien coordina, que necesita saber con cuánta gente una revisión es posible: con dos personas, cada una revisa a la otra y no hay otra opción.

#### 2. Definición

**¿Qué miro en un cambio que no escribí, antes de dar el visto bueno?**

**Respuesta: primero el contexto y la seguridad, que es lo que pide GitHub; después el diseño, lo que hace, la complejidad, las pruebas, los nombres y la documentación, que es lo que pide la guía de una empresa. Si el PR es de una spec, el orden lo dan sus criterios. Son los criterios de la revisión.**

Resuelve que la revisión no dependa del humor de quien revisa ni se quede en el estilo. Cada parte, con su fuente:

- **El contexto (GitHub Docs, oficial).** El primer paso del inicio rápido de revisión: «Read through the pull request summary and any relevant comments or issues to build context for reviewing» (leer el resumen del PR y los comentarios e issues que vengan al caso, para tener contexto). Por eso la descripción y el vínculo de [T-N14.6.2](#t-n14-6-2) van antes.
- **La seguridad (GitHub Docs, oficial).** «Assess security and dependencies» (evaluar la seguridad y las dependencias). Y dice cuándo importa más: cuando el PR cambia «dependencies, authentication, permissions, workflows, or code that handles sensitive data» (dependencias, autenticación, permisos, flujos de trabajo o código que maneja datos sensibles).
- **Ir más allá del diff (GitHub Docs, oficial).** «Thorough reviews go beyond reading the diff top to bottom» (una revisión a fondo no es leer el diff de arriba abajo). Propone revisar un archivo por vez y marcarlo como visto.



**De diseño, pruebas o legibilidad, en las páginas leídas de GitHub Docs no aparece una lista.** Se buscó en su buscador «what to look for when reviewing a pull request» y «code review checklist», y se miraron los ocho primeros resultados de cada consulta; en la página que explica cómo se revisa se buscaron los términos «criteria», «look for», «checklist» y «quality», sin aciertos. Es una ausencia acotada a esas páginas y a esas palabras, en inglés.

- **La lista de Google (guía de una empresa, sin datos propios).** Es práctica de una empresa para sus ingenieros; se leyó entera. Lo primero es el diseño: «The most important thing to cover in a review is the overall design of the CL» (lo más importante es el diseño general del cambio). Sigue con lo que hace («Does this CL do what the developer intended?»), la complejidad («Is the CL more complex than it should be?»), las pruebas («tests should be added in the same CL as the production code»), los nombres, los comentarios y la documentación. Y pide entender todo lo que se aprueba: «you should at least be sure that you *understand* what all the code is doing».
- **Cuándo alcanza para aprobar (la misma guía).** «Reviewers should favor approving a CL once it is in a state where it definitely improves the overall code health of the system being worked on, even if the CL isn't perfect» (conviene aprobar cuando el cambio mejora con claridad la salud del código, aunque no sea perfecto). Lo que es gusto se marca como tal: un comentario que no es obligatorio lleva «Nit:» adelante.
- **Las pruebas del propio autor no reemplazan a quien revisa.** La misma guía: «Tests do not test themselves» (las pruebas no se prueban solas); pide mirar si fallarían con el código roto.



**Si el PR es de una spec.** La revisión se ordena por los criterios de la spec, con la matriz criterio → prueba como índice: es de la guía 5 y no se repite acá ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)). La lista de esta sección se aplica adentro de ese recorrido. Dos cosas se suman cuando el cambio lo escribió un agente:
- **Volver al pedido, no sólo a la spec.** Si la spec partió de una suposición equivocada, el código y las pruebas la repiten y coinciden entre sí ([T-N14.5.2](#t-n14-5-2), el tercer contra). Quien revisa abre el issue y mira si el cambio resuelve lo que se pidió.
- **Pedir evidencia.** El proyecto Spec Kit, para sus contribuciones: «A contribution is evaluated on the evidence it carries, not on how plausible its reasoning sounds» (un aporte se evalúa por la evidencia que trae, no por lo convincente que suena su razonamiento). Un agente escribe descripciones que suenan bien; lo que cuenta es la corrida.



**Qué no es:**
- **Leer el diff de arriba abajo.** Con 81 archivos, eso no dice qué criterio cumple cada línea ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)).
- **Reescribir el cambio al gusto de quien revisa.** Lo que es preferencia se marca, y no frena.
- **La integración continua.** Que compile y que las pruebas pasen lo dice la máquina ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)); quien revisa mira lo que la máquina no ve.
- **Validar la spec.** Si la spec dice lo que quien hizo el pedido quería se resolvió antes ([T-N14.3.4](#t-n14-3-4)).

**¿Con qué queda dicho, en GitHub, lo que la revisión decidió?**

**Respuesta: con una de tres decisiones al enviar la revisión: Comment, Approve o Request changes.**

Resuelve que el autor sepa qué tiene que hacer sin interpretar el tono de los comentarios. La tabla de GitHub Docs:

| Decisión | Qué significa, según la página |
| --- | --- |
| Comment | «Leaves general feedback without explicitly approving or requesting changes» (deja comentarios sin aprobar ni pedir cambios) |
| Approve | «Signals that the changes are ready to merge» (dice que los cambios están listos para fusionarse) |
| Request changes | «Flags feedback that the author should address before merging» (marca lo que el autor debería atender antes de fusionar) |

Antes de la decisión está el trabajo. Quien revisa comenta líneas, o sugiere el cambio exacto, que el autor aplica con un clic. Los comentarios quedan pendientes, visibles sólo para quien los escribió, hasta que envía la revisión con su decisión. Comentar puede cualquiera que tenga acceso de lectura al repositorio.

**Lo que la decisión no hace por sí sola.** La misma documentación lo avisa: «The **Request changes** option is purely informational and will not prevent merging unless a ruleset or classic branch protection rule is configured with the "require a pull request" option» (pedir cambios es sólo informativo y no impide fusionar, salvo que haya una regla que exija el PR). Sin una regla de rama, un PR con cambios pedidos se puede fusionar igual. Las reglas, y en qué planes de GitHub existen, son de [T-N14.6.4](#t-n14-6-4).

**Qué no es:**
- **Approve no fusiona.** Aprobar dice «listo»; fusionar es otro acto, de quien tiene permiso.
- **Comment no aprueba.** Una revisión con comentarios y sin decisión de aprobar no cuenta como aprobación.
- **Request changes no es un rechazo del pedido.** Pide corregir el cambio; el issue sigue abierto y en curso.

**¿Quién puede dar el visto bueno a un cambio?**

**Respuesta: otra persona con permiso en el repositorio, nunca el autor del PR. Es la aprobación.**

Resuelve que ningún cambio entre con una sola mirada. GitHub lo impone sin configurar nada: «Pull request authors cannot approve their own pull requests» (el autor de un PR no puede aprobarlo). Lo que sigue de ahí:

- **Con dos personas, la revisión es cruzada.** Ana revisa el PR de Bruno y Bruno el de Ana: es la columna «Revisa» de la tabla de reparto ([T-N14.5.1](#t-n14-5-1)). Si una falta, el PR de la otra espera.
- **Pedir la revisión.** «To request a review, you need write access to the repository» (para pedir una revisión hace falta permiso de escritura). La puede pedir el autor, o hacerlo GitHub solo, con `CODEOWNERS` ([T-N14.6.4](#t-n14-6-4)).
- **Qué aprobaciones cuentan.** Cuando una regla exige aprobaciones, cuentan las de quienes tienen permiso de escritura: el PR tiene que estar «approved by the required number of reviewers with write permissions».
- **El agente no aprueba por su dueño.** El agente local trabaja con la cuenta de su persona: una aprobación hecha desde esa cuenta es del autor, y GitHub no la admite (Inf.). Con Copilot, el agente en la nube de GitHub ([T-N14.2.2](#t-n14-2-2)), hay tres avisos en la documentación. Sus revisiones no cuentan para lo que una regla exige: «GitHub Copilot reviews do not count toward those requirements». Quien le asignó el issue no puede aprobar el PR que Copilot abrió: «You will also not be able to approve a pull request that was raised by GitHub Copilot if it was you who assigned Copilot to the issue». Y un ruleset que exige aprobaciones pide una más cuando Copilot abre un PR que no está atribuido a una persona: «**Require an additional approval for unattributed Copilot pull requests** is enabled by default, for both new and existing rulesets» (viene activado, en los rulesets nuevos y en los que ya existían). La asignación a Copilot y esa aprobación adicional están en vista previa al 9/12/2026.
- **Si el cambio sigue después de aprobado.** Quien aprobó puede retirar su revisión: «If a pull request you approved has changed significantly, you can dismiss your review» (si el PR cambió mucho, podés descartar tu revisión). Una regla puede hacerlo sola ([T-N14.6.4](#t-n14-6-4)).



**Lo que pide el Plan de Trabajo de la PPS.** «Toda integración a la rama principal del repositorio la revisa un compañero. Las que modifican el esquema de datos, la seguridad o la estructura de capas, y todas las del primer incremento, las revisan los dos compañeros, uno de ellos el referente del tema». Y dice cuándo: «Las revisiones se hacen entre sesiones, de modo que el practicante encuentre la respuesta al retomar». Con tres practicantes, el PR de una spec que toca el esquema lleva dos aprobaciones. La regla es del Plan, y su dueño en estas guías es el complemento de Entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)).

**Qué no es:**
- **Quien fusiona.** Aprobar y fusionar pueden ser de personas distintas; en el caso, fusiona el dueño de la spec cuando tiene la aprobación. El Plan de Trabajo de la PPS tiene una regla aparte para un tipo de cambio: «por turno, un practicante integra los cambios de estructura de la base, para evitar conflictos entre ramas». Un equipo que sigue el Plan acuerda quién fusiona el PR `#24`, que toca el esquema de tramos: el dueño de la spec o quien tiene el turno (Inf.: el Plan no nombra las specs).
- **El asignado.** El asignado de un PR o de un issue es quien lo lleva; quien revisa se pide aparte ([T-N14.2.2](#t-n14-2-2)).
- **Una firma de que no hay defectos.** Quien aprueba dice que entendió el cambio y que mejora lo que hay; no garantiza que esté libre de errores.

El artefacto que deja esta sección es una revisión enviada, con su decisión. La pregunta siguiente es qué pasa si alguien fusiona sin ella: qué lo impide, y con qué plan de GitHub ([T-N14.6.4](#t-n14-6-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Cada trabajo repartido tiene una segunda mirada antes de entrar, y el equipo sabe quién se la da | C1: abajo |
| E1 | Bruno y Carla revisan el PR `#24`. Toca el esquema de tramos: con la regla del Plan, lleva una segunda persona, Carla, que figura en la fila de E1 de la tabla de reparto ([T-N14.5.1](#t-n14-5-1)) | — |
| E2 | Ana revisa el PR `#25`. Es el ejemplo de la parte 4 | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

**Cuando quien revisa tiene tareas en el PR (convención de la guía).** Con tres personas, la regla del Plan puede hacer que alguien revise un PR que lleva tareas suyas: en la salida de EJ-N14.6, Carla revisa el `#24`, que trae T075 y T076, que tomó ella. La convención de la guía: un PR lleva las tareas de una sola persona (una spec, un issue, un dueño, [U-N14.5](#u-n14-5)), y lo revisan las otras dos. Un PR que mezcla tareas de dos personas se parte antes de pedir revisión. Del lado de GitHub, `require_last_push_approval` está en `false` en la configuración de esta guía ([T-N14.6.4](#t-n14-6-4) explica por qué), y aun activada no detectaría tareas mezcladas: mira quién subió lo último, no de quién es cada tarea. Eso lo cuida la convención. Los datos del ejemplo quedan como están, porque muestran el caso.

En C1 hay diferencia (Inf.). En la línea tradicional (B), quien revisa tiene el diff de una rama corta y los criterios de la historia. En la línea C tiene además la spec, el plan y las tareas en el mismo PR, y un cambio más grande, escrito en buena parte por un agente: por eso la revisión se ordena por criterios, y suma volver al pedido y pedir evidencia.

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido: una revisión pide un repositorio en GitHub y dos cuentas.

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** De esta sección, una revisión con comentarios en líneas, la decisión «Request changes», la corrección y la aprobación. Esta guía no escribe cómo se ve hasta tener la captura.

**La revisión del PR `#25`, sobre el caso (ILUSTRATIVO).** No sale de GitHub: es un recorrido inventado, para ver la lista en uso. Ana revisa el PR del alta de bacheo que abrió Bruno, con la descripción de [T-N14.6.2](#t-n14-6-2):

| Qué mira Ana | Qué encuentra | Qué hace |
| --- | --- | --- |
| El contexto: la descripción, el issue `#15` y la spec | El PR dice qué cumple y qué dejó afuera | Sigue |
| El pedido, detrás de la spec | El issue pide que el bacheo quede «colgado de ese tramo»; la spec lo recoge | Sigue |
| Los criterios, uno por uno, con su prueba | El criterio del bacheo fuera de la longitud del tramo no tiene una prueba que falle si se saca la regla | Comenta la línea: pide la prueba |
| La seguridad | El alta pide permiso de carga, como el alta de tramo | Sigue |
| El diseño | La regla que cruza tramo y bacheo está en la pantalla, y no en el dominio | Comenta: pide moverla, y dice por qué |
| Los nombres | Una variable se llama `b2` | Comenta con «Nit:»: no frena |
| Lo que no entiende | Un método que no sabe para qué está | Pregunta, antes de decidir |

Con dos comentarios que hay que atender, Ana envía la revisión con «Request changes». Bruno corrige con su agente, contesta cada comentario y vuelve a pedir la revisión. Ana mira sólo lo que cambió, y aprueba. Bruno fusiona, y el issue `#15` se cierra por la línea `Closes #15`.

**Lo que el ejemplo no muestra.** Si `main` no tiene reglas, Bruno podía haber fusionado con los cambios pedidos y sin la aprobación. Que no lo haya hecho fue acuerdo del equipo, no una barrera de GitHub ([T-N14.6.4](#t-n14-6-4)).

#### 5. Preguntas guía

- Te piden revisar un PR de un compañero que hizo su agente. La descripción es clara y las pruebas pasan. ¿Qué tres cosas mirás igual, y por qué?
  *Pista:* «Si el PR es de una spec», y la cita «Tests do not test themselves», en el primer bloque de la parte 2.
- Encontraste un problema serio y dos detalles de estilo. ¿Qué decisión elegís al enviar la revisión, y cómo marcás los detalles?
  *Pista:* la tabla de decisiones del segundo bloque de la parte 2, y «Nit:», en el primero.
- Sos el dueño de la spec y el único que la conoce a fondo. ¿Podés aprobar tu PR? ¿Y si la aprobación la hace tu agente?
  *Pista:* el tercer bloque de la parte 2.
- Pediste cambios en un PR, y al día siguiente lo ves fusionado sin que nadie los hiciera. ¿Falló GitHub?
  *Pista:* «Lo que la decisión no hace por sí sola», en el segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando se trabaja solo: no hay quien revise, y la revisión es la firma de la guía 5 ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)). La lista de diseño y complejidad pesa poco en un PR que sólo cambia documentos.
  *Pista:* el tercer bloque de la parte 2, «Con dos personas».

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «Aprobado» a los dos minutos, en un PR de 40 archivos | La revisión recorre los criterios, y dice qué miró |
| «Esto no me gusta» | «Esta regla está en la pantalla; en el dominio la cubren las pruebas unitarias» |
| Diez comentarios de estilo y ninguno sobre lo que hace el código | Primero el diseño y lo que hace; el estilo, con «Nit:» |
| Aprobar para no frenar al compañero | «Request changes», con lo que falta, y una respuesta rápida cuando lo corrige |
| El autor aprueba desde otra cuenta, o le pide a su agente que apruebe | Aprueba otra persona, que leyó el cambio |
| Pedir cambios y no volver a mirar | Revisar de nuevo cuando el autor avisa, sólo lo que cambió |

**Antipatrones.**
- **El sello.** Aprobar sin leer, porque «las pruebas pasan».
- **La revisión de estilo.** Todo el esfuerzo en los nombres y el formato, y nada en el diseño ni en las pruebas.
- **El perfeccionista.** Frenar días un cambio que mejora lo que hay, porque podría ser mejor.
- **El comentario sin decisión.** Dejar comentarios y no enviar la revisión: el autor no sabe si puede fusionar.
- **Creerle a la descripción.** Dar por probado lo que el PR dice que se probó, cuando lo escribió un agente y nadie pegó la corrida.

**Puntos clave.**
- GitHub pide contexto y seguridad; diseño, pruebas y legibilidad salen de la guía de una empresa, y así se rotulan.
- En el PR de una spec, la revisión se ordena por los criterios, vuelve al pedido y pide evidencia.
- Tres decisiones: Comment, Approve y Request changes.
- «Request changes» no impide fusionar si no hay una regla de rama.
- El autor no aprueba su propio PR: con dos personas, la revisión es cruzada.
- El Plan de Trabajo de la PPS pide un compañero, y dos si el cambio toca el esquema, la seguridad o las capas, o es del primer incremento.

#### 7. Anexo

**La lista de revisión del PR de una spec.** No tiene archivo propio: es lo que quien revisa recorre, en este orden. Cada punto, con su pregunta y de dónde sale:

| Punto | Pregunta que lo completa | De dónde sale |
| --- | --- | --- |
| Contexto | ¿Leí la descripción, el issue y la spec antes de abrir el diff? | GitHub Docs |
| Pedido | ¿El cambio resuelve lo que pide el issue, y no sólo lo que dice la spec? | Convención de la guía |
| Criterios | ¿Cada criterio de la spec tiene su prueba, y la vi fallar o sé que fallaría? | Guía 5; la guía de una empresa |
| Evidencia | ¿«Cómo se probó» trae una corrida, o sólo una afirmación? | Spec Kit, para sus contribuciones |
| Seguridad | ¿Toca dependencias, permisos, autenticación o datos sensibles? | GitHub Docs |
| Diseño | ¿Cada cosa está en la capa que le toca? | La guía de una empresa |
| Complejidad | ¿Hay algo más complicado de lo que hace falta, o hecho «por las dudas»? | La guía de una empresa |
| Nombres y documentación | ¿Se entiende sin preguntarle al autor? ¿Cambió lo que había que cambiar en los documentos? | La guía de una empresa |
| Alcance | ¿Todo lo que trae sirve al propósito del PR? | [T-N14.6.1](#t-n14-6-1) |
| Decisión | ¿Comment, Approve o Request changes? ¿Marqué lo que es gusto? | GitHub Docs |

**Lista de verificación.**
- [ ] Quien revisa no es el autor, y no aprueba con la cuenta de otro.
- [ ] La revisión empezó por la descripción, el issue y la spec.
- [ ] Cada comentario que frena dice qué falta; los de gusto llevan «Nit:».
- [ ] La revisión se envió con una decisión.
- [ ] Si se pidieron cambios, hubo una segunda mirada antes de aprobar.
- [ ] Si el equipo sigue el Plan de la PPS y el cambio toca el esquema, la seguridad o las capas, o es del primer incremento, revisaron dos, y uno es el referente del tema.

**Fuentes.** `SK`, `D` y `G`, como en [T-N14.6.1](#t-n14-6-1), con la misma fecha.
- «Quickstart for reviewing pull requests»: `D`/pull-requests/get-started/reviewing-pull-requests-quickstart
- «Giving reviews»: `D`/pull-requests/concepts/giving-reviews
- «Pull request reviews»: `D`/pull-requests/collaborating-with-pull-requests/reviewing-changes-in-pull-requests/about-pull-request-reviews
- «Approving a pull request with required reviews»: `D`/pull-requests/how-tos/review-pull-requests/approving-a-pull-request-with-required-reviews
- «Available rules for rulesets»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets
- «Helping others review your changes»: `D`/pull-requests/collaborating-with-pull-requests/getting-started/helping-others-review-your-changes
- Google, «What to look for in a code review»: `G`/reviewer/looking-for.md; «The Standard of Code Review»: `G`/reviewer/standard.md
- Spec Kit, la guía para contribuir, sección «Evidence gate»: `SK`/CONTRIBUTING.md
- El Plan de Trabajo de la PPS, «Revisiones» y «Herramientas de trabajo y licencias».

<a id="t-n14-6-4"></a>
### T-N14.6.4 Reglas de rama: ruleset y CODEOWNERS

Marca PPS: sin fuente en el Plan · Escenarios: E7, E1, E2 · Ejemplos: EJ-N14.2 (ver [T-N14.2.1](#t-n14-2-1)), EJ-N14.7 (ver [T-N14.2.1](#t-n14-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace GitHub para que nadie fusione lo que no se revisó, con dos piezas: el ruleset, que pone condiciones a la rama principal, y `CODEOWNERS`, que le pide la revisión a quien corresponde. Y de qué depende que esas piezas funcionen en tu repositorio: del plan de la cuenta.

**Qué se necesita.** Las tres decisiones de una revisión ([T-N14.6.3](#t-n14-6-3)), la tabla de reparto ([T-N14.5.1](#t-n14-5-1)) y permiso de administración en el repositorio, para crear las reglas.

Hasta acá, que un PR espere su revisión es un acuerdo: «Request changes» no frena nada, y cualquiera con permiso de escritura puede fusionar. Esta sección muestra cómo se vuelve una condición que GitHub hace cumplir. Es el paso EQ-8 de la lámina, y su pregunta es si se cumplen las reglas de la rama. Hay un aviso que va antes que todo lo demás: en un repositorio privado, las dos piezas piden un plan pago de GitHub. La guía no supone qué plan tenés: enseña las piezas, dice con su página qué vale en un repositorio privado gratuito, en uno de pago y en uno con beneficio educativo, y deja escrito qué acordar cuando el plan no las hace cumplir. Los dos archivos de esta sección, `CODEOWNERS` y `ruleset-rama-principal.json`, no se probaron contra GitHub.

#### 2. Definición

**¿Qué impide fusionar lo que nadie revisó?**

**Respuesta: una regla sobre la rama por defecto, que GitHub hace cumplir. Hoy se arma con un ruleset: una lista de reglas con nombre, que dice a qué ramas se aplica y qué exige. Sin una regla, nada lo impide.**

Resuelve que la revisión deje de depender de que todos se acuerden. GitHub Docs: «A ruleset is a named list of rules that applies to a repository». Lo que hay que saber de un ruleset de rama:

- **A qué ramas se aplica.** Se le dice con un patrón, o con «la rama por defecto». El de esta guía apunta sólo a la rama por defecto. Los PR contra la rama de una spec quedan afuera: el de Carla y los de la salida 2 de [T-N14.6.1](#t-n14-6-1) entran a `001-alta-tramo` sin regla que pida PR ni aprobación, también con plan pago. Ahí la revisión es por acuerdo (Inf.).
- **Qué puede exigir.** Las reglas que usa esta guía, con el nombre que les da la página:
  - **«Require a pull request before merging».** Todo cambio a la rama llega por un PR. Sola, no pide aprobación: «The pull request doesn't necessarily have to be approved, but it must be opened».
  - **Aprobaciones.** Una cantidad de revisiones que aprueban, de personas con permiso de escritura. Con esta regla, «Request changes» deja de ser informativo: «If someone chooses the **Request changes** option in a review, then that person must approve the pull request before the pull request can be merged». Si esa persona no está, hay una salida: «If a reviewer who requests changes on a pull request isn't available, anyone with write permissions for the repository can dismiss the blocking review» (cualquiera con permiso de escritura puede descartar la revisión que bloquea). Inf.: en un equipo de dos, ese alguien es el autor; y descartar no es aprobar: la aprobación sigue haciendo falta.
  - **Descartar las aprobaciones viejas.** Si el autor sube cambios después de la aprobación, la aprobación cae: «the approving review is dismissed as stale, and the pull request cannot be merged until someone approves the work again». No cae sólo por un commit: la página nombra tres causas, «because a contributor pushes new changes to the pull request branch or clicks **Update branch**, or because a related pull request is merged into the target branch» (alguien sube cambios, alguien pone la rama al día con «Update branch», o se fusiona en la rama base un PR relacionado). Si Bruno pone al día el `#25` después de fusionado el `#24`, la aprobación de Ana cae y hay que pedirla otra vez (Inf., sin correr).
  - **La revisión de los dueños del código.** «any pull request that modifies content with a code owner must be approved by that code owner before the pull request can be merged» (un PR que toca algo con dueño tiene que estar aprobado por ese dueño). Es la regla que usa `CODEOWNERS`, el bloque que sigue.
  - **Las conversaciones resueltas.** «require all comments on the pull request to be resolved before it can be merged».
  - **Las comprobaciones de estado.** Que la integración continua haya pasado: «all required status checks must pass before collaborators can merge changes». Tiene una trampa, que está en la parte 4.
  - **No borrar la rama y no forzar la subida.** «Restrict deletions» y «Block force pushes». La página dice de las dos que vienen activadas.
- **Los estados.** Un ruleset está «Active», y se hace cumplir, o «Disabled». Se puede apagar sin borrarlo.
- **Quién se lo saltea.** Quien figure en su lista de excepciones (*bypass list*): pueden ir ahí los administradores, roles, equipos o aplicaciones. El de esta guía no pone a nadie. Si aun así quien administra el repositorio puede fusionar sin aprobación, no quedó claro en lo leído: la página de las aprobaciones dice «Repository owners and administrators can merge a pull request even if it hasn't received an approving review», sin decir si vale también con un ruleset. SIN VERIFICAR; se comprueba al capturar EJ-N14.7.
- **Quién lo ve y quién lo crea.** «Anyone with read access to a repository can view the repository's rulesets. People with admin access to a repository, or a custom role with the "edit repository rules" permission, can create, edit, and delete rulesets for a repository» (lo ve cualquiera con acceso de lectura; lo crea quien administra).



**Las ramas protegidas.** Antes de los rulesets, lo mismo se hacía con una «branch protection rule», y la documentación las mantiene; el complemento de Entorno las nombra ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2)). Conviven: «Rulesets and branch protection rules can both protect branches in a repository», y si las dos piden cosas distintas, «the most restrictive version of the rule applies» (vale la más estricta). Esta guía usa el ruleset porque se puede guardar en un archivo y porque lo ve todo el equipo.

**Se guarda en un archivo.** «You can import an existing ruleset using a JSON file» (se puede importar un ruleset desde un archivo JSON, que es un formato de texto para datos), desde la página de rulesets del repositorio, en «New ruleset», «Import a ruleset». GitHub publica rulesets ya armados para importar, en un repositorio propio, `github/ruleset-recipes`. Los nombres de las claves del archivo de esta guía salen de dos lugares oficiales, que coinciden: la referencia de la API de GitHub para crear un ruleset y esos rulesets ya armados. Que GitHub importe el archivo de esta guía tal como está no se probó: se comprueba al capturar EJ-N14.7.

**Qué no es:**
- **La revisión.** La regla exige que haya una aprobación; qué tan buena fue la revisión no lo sabe.
- **La integración continua.** El ruleset puede exigir que una comprobación haya pasado; la comprobación la corre el flujo de trabajo (*workflow*) de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6).
- **Un permiso.** Quién puede escribir en el repositorio lo dicen los roles ([T-N14.2.4](#t-n14-2-4)). El ruleset pone condiciones a quienes ya pueden.
- **Algo que existe en cualquier repositorio.** Depende del plan: es el tercer bloque.

**¿Cómo llega el pedido de revisión a quien conoce esa parte del repositorio, sin que el autor tenga que acordarse?**

**Respuesta: con `CODEOWNERS`, un archivo que dice, por patrón de ruta, quiénes son los dueños de cada parte. GitHub les pide la revisión cuando un PR toca lo suyo.**

Resuelve que el PR de una spec le llegue solo a quien tiene que mirarlo. GitHub Docs: «Code owners are automatically requested for review when someone opens a pull request that modifies code that they own» (a los dueños del código se les pide la revisión automáticamente cuando alguien abre un PR que modifica lo que es suyo). Las reglas del archivo:

- **Dónde va.** En `.github/`, en la raíz o en `docs/`; GitHub usa el primero que encuentra, en ese orden. Esta guía usa `.github/CODEOWNERS`.
- **Qué rama manda.** «For code owners to receive review requests, the CODEOWNERS file must be on the base branch of the pull request» (el archivo tiene que estar en la rama base del PR). Para los PR de las specs, la rama por defecto.
- **Cómo se escribe.** Una línea por patrón, con la forma de los patrones de `.gitignore`, seguida de uno o más dueños: «using the standard `@username` or `@org/team-name` format» (un usuario o, en una organización, un equipo).
- **Quién puede ser dueño.** «The people you choose as code owners must have write permissions for the repository» (tienen que tener permiso de escritura).
- **Qué línea vale.** La última que coincide: «Order is important; the last matching pattern takes the most precedence». Lo general va arriba y lo particular, abajo.
- **Con varios dueños alcanza uno.** «an approval from *any* of the owners is sufficient to meet this requirement».
- **En borrador no pide.** «Code owners are not automatically requested to review draft pull requests»: el pedido sale cuando el PR se marca listo. Sirve para el PR abierto desde la primera fase ([T-N14.6.1](#t-n14-6-1)).
- **Si una línea está mal.** «If any line in your CODEOWNERS file contains invalid syntax, that line will be skipped» (la línea se saltea), y GitHub marca los errores al abrir el archivo en el repositorio.
- **Pedir no es exigir.** Solo, el archivo hace que se pida la revisión. Que la aprobación de un dueño sea obligatoria lo decide la regla del ruleset. Y la página recomienda ponerle dueño al propio archivo, para que nadie lo cambie sin revisión.



**Con specs (convención de la guía).** El archivo de esta guía tiene una línea por carpeta de spec, con dos nombres: el dueño de la spec y quien la revisa. La razón sale de juntar dos reglas de GitHub (Inf.). El dueño de la spec es el autor del PR de su spec, y el autor no puede aprobar su propio PR ([T-N14.6.3](#t-n14-6-3)). Si en la línea de su carpeta figurara solo, y el ruleset exigiera la aprobación de un dueño del código, nadie podría darla. Con dos nombres, aprueba el otro, y alcanza. La línea sirve también al revés: si alguien que no es el dueño toca la carpeta de una spec, GitHub le pide la revisión al dueño.

**A quién le llega el pedido en el PR de una spec (Inf., sin correr).** Ese PR trae también código y pruebas, que no tienen línea propia y caen en la línea `*`, con los tres nombres. Por la regla citada arriba, el pedido sale para los dueños de todo lo que el PR modifica: en el `#25`, de Bruno, le llega a Ana, por la carpeta de la spec, y a Carla, por el código. Con el ruleset, la aprobación que destraba es la de Ana, porque en la carpeta de la spec el otro dueño es el autor; la de Carla sola no alcanza. Se comprueba al capturar EJ-N14.7.

**Qué no es:**
- **El dueño de la spec.** «Dueño del código» (*code owner*) es una pieza de GitHub: quien figura en una línea del archivo. «Dueño de la spec» es una idea de esta guía: la persona que responde por la spec ([T-N14.5.1](#t-n14-5-1)). En la línea de una carpeta de spec figuran dos dueños del código, y uno solo es el dueño de la spec.
- **Un permiso para escribir.** No impide que otro cambie esos archivos; hace que el cambio le llegue a quien corresponde.
- **Una asignación.** No dice quién trabaja en qué: eso es el asignado del issue ([T-N14.2.2](#t-n14-2-2)).

**¿De qué depende que GitHub haga cumplir estas reglas en mi repositorio?**

**Respuesta: de si el repositorio es público o privado, y del plan de la cuenta que es su dueña. En un repositorio privado, los rulesets y `CODEOWNERS` piden un plan pago; en uno público funcionan con el plan gratuito.**

Resuelve no armar reglas que en tu repositorio no existen. Cada página de GitHub Docs trae un recuadro, «Who can use this feature?», y los de estas dos piezas dicen casi lo mismo:

- **`CODEOWNERS`.** «You can define code owners in public repositories with GitHub Free and GitHub Free for organizations, and in public and private repositories with GitHub Pro, GitHub Team, GitHub Enterprise Cloud, and GitHub Enterprise Server».
- **Rulesets.** «Rulesets are available in public repositories with GitHub Free and GitHub Free for organizations, and in public and private repositories with GitHub Pro, GitHub Team, and GitHub Enterprise Cloud».
- **Ramas protegidas.** Lo mismo: públicos con los planes gratuitos; públicos y privados con los pagos.



Qué plan es cada uno lo dice la página de planes de GitHub. Separa dos clases de cuenta, cada una con sus planes: la personal, y la *organización*, que es la cuenta de un grupo (un equipo, un organismo), con sus dueños y sus repositorios. Los que importan acá, caso por caso:

| El repositorio | Qué plan es | `CODEOWNERS` y ruleset | Cómo queda la revisión |
| --- | --- | --- | --- |
| Privado, con plan gratuito | GitHub Free, de una cuenta personal o de una organización. La página lo describe: «unlimited private repositories with a limited feature set» (repositorios privados sin límite, con un conjunto limitado de funciones) | No están | Por convención del equipo: abajo |
| Privado, con plan pago | GitHub Pro, para una cuenta personal; GitHub Team o Enterprise, para una organización. Pro y Team suman, «in private repositories», entre otras cosas: «Required pull request reviewers», «Multiple pull request reviewers», «Protected branches» y «Code owners»; Team, además, «Team pull request reviewers» | Están | La hace cumplir GitHub |
| Privado, con beneficio educativo | Un docente verificado puede pedir GitHub Team gratis para su organización: «Apply for free GitHub Team, which allows unlimited users and private repositories». Un estudiante verificado tiene GitHub Pro en su cuenta personal: «Free GitHub Pro while you are a student» | Están, en los repositorios de la cuenta que tiene el beneficio | La hace cumplir GitHub, si el repositorio está en esa cuenta |
| Público | Cualquiera, también el gratuito | Están | La hace cumplir GitHub |



**El plan que cuenta es el de la cuenta dueña del repositorio.** GitHub Docs lo dice donde explica cómo se cambia de plan: «Upgrading your personal account does not affect any organizations you may manage or repositories owned by those organizations» (mejorar el plan de tu cuenta personal no cambia nada en las organizaciones que administrás ni en sus repositorios). El Plan de Trabajo de la PPS propone que el repositorio «se cree en una cuenta u organización del organismo, no en la cuenta personal de un practicante, y que sea privado durante la práctica». Entonces el GitHub Pro de un estudiante no alcanza: lo que decide es el plan de la cuenta del organismo. Si es gratuito, vale la primera fila. El beneficio de un docente es para una organización, y hay que pedirlo y esperar la verificación; sus condiciones las pone GitHub y pueden cambiar. Los precios no se copian acá: están en la página de precios de GitHub, que esta guía no leyó.

**Cuando el plan no las hace cumplir (convención de la guía).** Siguen estando el PR, la plantilla, la palabra de cierre, las tres decisiones y el tope de que el autor no aprueba su PR: en las páginas de esas piezas no aparece un recuadro que pida un plan pago. Una salvedad: pedirle la revisión a más de una persona figura entre lo que suman los planes pagos («Multiple pull request reviewers»), y la página que explica cómo se pide una revisión, leída entera, no dice qué límite hay. Si un privado gratuito deja pedírsela a una segunda persona: SIN VERIFICAR; se comprueba al capturar EJ-N14.7. Lo que falta es la barrera. El equipo la reemplaza con cuatro acuerdos escritos, que van en el repositorio:
1. Nadie fusiona un PR sin la aprobación de otra persona.
2. Nadie fusiona con un «Request changes» sin resolver.
3. Quién revisa cada spec está en la tabla de reparto, y el autor le pide la revisión a mano. Si el cambio pide una segunda persona ([T-N14.6.3](#t-n14-6-3)) y GitHub no deja pedírsela, el autor le avisa, y esa persona revisa igual.
4. Si el autor sube cambios después de la aprobación, avisa y espera otra mirada.

Los dos archivos se pueden dejar en el repositorio igual, como documento de lo acordado; qué hace GitHub con un `CODEOWNERS` en un repositorio privado gratuito, las páginas leídas no lo dicen. Un acuerdo no es una barrera: alguien puede romperlo, y sólo se nota mirando el historial.

**Qué no es:**
- **El plan de quien abre el PR.** Cuenta el de la cuenta dueña del repositorio.
- **Un motivo para hacer público el repositorio.** Que sea público o privado se decide por lo que contiene, no por las reglas de rama.
- **Algo fijo.** Qué trae cada plan lo decide GitHub; lo citado es lo que decían sus páginas el 9/12/2026.

El artefacto que deja esta sección son dos archivos y una frase: `CODEOWNERS`, el ruleset, y qué hace cumplir GitHub en tu repositorio. Con ellos se cierra el recorrido del pedido: del issue a la fusión. La pregunta que sigue es de otro orden: qué cuesta trabajar así y qué no se sabe ([U-N14.7](#u-n14-7)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E7 | Lo repartido no entra a la rama por defecto sin que otra persona lo apruebe, por regla o por acuerdo | C1: abajo |
| E1 | El PR `#24` toca `specs/001-alta-tramo/` y código: GitHub le pide la revisión a Bruno, por la línea de la spec, y a Carla, por la línea `*` (Inf., sin correr). Destraba la aprobación de Bruno; Ana, que es la autora, no puede aprobarlo | — |
| E2 | El PR `#25` toca `specs/002-alta-bacheo/` y código: se la pide a Ana y a Carla (Inf., sin correr). Destraba la de Ana | — |
| E3 a E6 · No aplica | La guía 8 trabaja E7, con E1 y E2 como las dos funcionalidades que se reparten | — |

En C1 la diferencia es chica. El ruleset es el mismo en la línea tradicional (B) y en la C. Lo propio de la línea C es la línea de `CODEOWNERS` por carpeta de spec, que en la línea B no existe porque no hay carpeta de spec (Inf.).

#### 4. Ejemplos concretos

Esta sección no tiene un ejemplo corrido: las dos piezas piden un repositorio en GitHub, permiso de administración y, si es privado, un plan pago.

**EJ-N14.2 (Ext).** De esta sección, el `CODEOWNERS` del proyecto Spec Kit. Qué mirar: tiene un dueño global para todo el repositorio, con una línea `*`, y tres líneas más para tres archivos de catálogo, con el mismo dueño. Es el caso de un proyecto abierto que mantiene una persona; el de un equipo que reparte specs es otro. Dónde: `.github/CODEOWNERS`, en la etiqueta `v1.4.9` (https://github.com/github/spec-kit/blob/v1.4.9/.github/CODEOWNERS).

**EJ-N14.7 (A CONSTRUIR: se captura con la publicación).** De esta sección, el ruleset importado y un intento de fusión que el ruleset frena. Esta guía no escribe qué mensaje da GitHub hasta tener la captura.

**El PR `#25` según el plan de la cuenta (ILUSTRATIVO).** No sale de GitHub: es lo que dicen las páginas citadas, puesto sobre el caso. Bruno abrió el PR del alta de bacheo, y Ana pidió cambios:

| Si el repositorio del caso es | ¿A quién se le pide la revisión? | ¿Puede Bruno fusionar con los cambios pedidos? |
| --- | --- | --- |
| Privado, en una cuenta con plan gratuito | A quien Bruno se la pida a mano | Sí: nada lo impide. Lo frena el acuerdo del equipo |
| Privado, en una organización con GitHub Team, con los dos archivos puestos | A Ana, por la línea de `specs/002-alta-bacheo/`, y a Carla, por el código, que cae en la línea `*` (Inf.) | No, hasta que Ana apruebe |
| Público, con los dos archivos puestos | A Ana y a Carla, igual (Inf.) | No, hasta que Ana apruebe |

**La trampa de las comprobaciones de estado.** El ruleset de esta guía no exige una comprobación de la integración continua, y es a propósito. GitHub Docs avisa qué pasa si se exige una comprobación de un flujo de trabajo que no siempre corre: si el flujo se saltea por un filtro de rutas, «Associated checks stay in a "Pending" state and block merging» (sus comprobaciones quedan pendientes y bloquean la fusión), y recomienda: «Avoid requiring workflows that can be skipped» (no exigir flujos que se pueden saltear). El flujo de trabajo del complemento de Entorno tiene un filtro de rutas: corre sólo si el PR toca ciertas carpetas ([T-N6.6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-2)). Un PR que cambiara sólo documentos de una spec quedaría esperando una comprobación que no va a llegar (Inf., sobre esas dos fuentes; no se corrió). Para exigirla hace falta primero un flujo que corra en todos los PR. El fragmento para agregarla está en la parte 7.

**Cómo se ponen en el repositorio** (pasos de las páginas de GitHub Docs; no se corrieron para esta guía):
1. Confirmar qué plan tiene la cuenta dueña del repositorio y si el repositorio es público o privado. El plan figura junto a «Current plan»: en una cuenta personal, en «Settings», «Billing & Licensing», «Licensing»; en una organización, en su «Settings», «Billing and licensing». Ahí no entra cualquiera: «Organization owners and billing managers can access or change billing settings for an organization» (los dueños de la organización y quienes administran su facturación). Quien no lo ve, se lo pregunta a quien administra. Con plan gratuito y repositorio privado, seguir en «Cuando el plan no las hace cumplir».
2. Copiar `CODEOWNERS` a `.github/`, reemplazar cada marcador por un usuario con permiso de escritura, y fusionarlo en la rama por defecto por un PR.
3. Abrir el archivo en GitHub y mirar que no marque errores.
4. Quien administra el repositorio: «Settings», «Rules», «Rulesets», «New ruleset», «Import a ruleset», y elegir `ruleset-rama-principal.json`.
5. Revisar lo importado en la pantalla, y crear.
6. Probarlo con un PR de prueba: que no deje fusionar sin aprobación.

#### 5. Preguntas guía

- Tu equipo tiene el repositorio privado en una organización con el plan gratuito. ¿Qué hace GitHub si alguien fusiona un PR con cambios pedidos? ¿Qué escribirían, y dónde, para suplirlo?
  *Pista:* la primera fila de la tabla del tercer bloque de la parte 2, y «Cuando el plan no las hace cumplir».
- Sos dueña de la spec `003-consulta-bacheos`. Escribí su línea de `CODEOWNERS`. ¿Por qué no alcanza con tu nombre?
  *Pista:* «Con specs», en el segundo bloque de la parte 2.
- Importaste el ruleset, y el PR de un compañero, que sólo corrige un documento, quedó «esperando» para siempre. ¿Qué regla tiene de más el ruleset, y qué dice la documentación?
  *Pista:* «La trampa de las comprobaciones de estado», en la parte 4.
- Un compañero aprobó tu PR; después subiste un commit más. ¿Podés fusionar? ¿De qué clave del archivo depende?
  *Pista:* «Descartar las aprobaciones viejas», en el primer bloque de la parte 2, y la tabla de claves de la parte 7.
- ¿Cuándo no aplica? En un repositorio privado con plan gratuito, las dos piezas no están: queda el acuerdo. Y en un repositorio de una sola persona, exigir una aprobación deja todo sin poder fusionarse, porque el autor no aprueba su PR.
  *Pista:* el tercer bloque de la parte 2, y el tercero de [T-N14.6.3](#t-n14-6-3).

#### 6. Criterios de calidad

Los pares son redacción de esta guía (convención de la guía).

| Malo | Bueno |
| --- | --- |
| «`main` está protegida», sin haber mirado el plan | «El repositorio es privado y la cuenta tiene GitHub Team: el ruleset está activo» |
| «GitHub no deja fusionar sin revisión» | «Sin una regla, "Request changes" es informativo; la regla depende del plan» |
| La línea de la spec con un solo nombre, el del dueño | El dueño y quien revisa: el autor no aprueba su PR |
| Lo particular arriba y `*` abajo | `*` arriba y las carpetas de spec abajo: manda la última que coincide |
| Exigir una comprobación de un flujo con filtro de rutas | Exigir sólo comprobaciones que corren en todos los PR |
| Con plan gratuito, no acordar nada «porque igual no se puede» | Los cuatro acuerdos, escritos en el repositorio |

**Antipatrones.**
- **La regla imaginaria.** Dar por hecho que la rama está protegida porque el archivo está en el repositorio.
- **El dueño que no puede.** Un dueño del código sin permiso de escritura: GitHub no le asigna la revisión.
- **La excepción para todos.** Una lista de excepciones con todo el equipo: el ruleset no frena a nadie.
- **El ruleset apagado.** Quedó «Disabled» después de una prueba, y nadie lo volvió a activar.
- **Confundir los dos dueños.** Leer `CODEOWNERS` como la lista de quién lleva cada spec.

**Puntos clave.**
- Sin una regla de rama, nada impide fusionar un PR sin aprobación o con cambios pedidos.
- El ruleset exige el PR, las aprobaciones, la aprobación de los dueños del código y las conversaciones resueltas; se guarda como un archivo JSON y se importa.
- `CODEOWNERS` le pide la revisión a quien figura en la línea que coincide; manda la última, y con varios dueños alcanza uno.
- Convención de la guía: una línea por carpeta de spec, con el dueño de la spec y quien la revisa.
- En un repositorio privado, las dos piezas piden un plan pago: GitHub Pro, Team o Enterprise. Un docente verificado puede pedir Team gratis para su organización.
- Con plan gratuito y repositorio privado, la revisión queda por acuerdo del equipo, y hay que escribirlo.

#### 7. Anexo

**`CODEOWNERS`, comentado.** El archivo está en `Plantillas/` de esta guía; se copia a `.github/` del repositorio. Va entero, sin el comentario de su cabecera, que repite los avisos de esta sección:

```text
# Todo lo que no tenga una línea más abajo: cualquiera del equipo.
*                           @<usuario-de-ana> @<usuario-de-bruno> @<usuario-de-carla>

# Una línea por spec: su dueño y quien la revisa.
/specs/001-alta-tramo/      @<usuario-de-ana> @<usuario-de-bruno>
/specs/002-alta-bacheo/     @<usuario-de-bruno> @<usuario-de-ana>

# Las reglas del repositorio, este archivo incluido: quien administra el repositorio y otra persona,
# que no sea la misma.
/.github/                   @<usuario-de-quien-administra> @<usuario-de-otra-persona>
```

| Línea | Pregunta que la completa |
| --- | --- |
| `*` | ¿Quién revisa lo que no tiene dueño propio? |
| `/specs/NNN-nombre/` | ¿Quién es el dueño de esta spec, y quién la revisa? Los dos, en la misma línea |
| `/.github/` | ¿Quién responde por las reglas del repositorio? Con otra persona, por la misma razón que en las specs: dos usuarios distintos. Si quien administra figura dos veces, la línea tiene un solo dueño y nadie aprueba sus cambios |
| `@<…>` | ¿Cuál es el usuario de GitHub de esa persona, y tiene permiso de escritura? Los nombres entre `<` y `>` son marcadores: se reemplazan enteros, con sus signos |

**`ruleset-rama-principal.json`, comentado.** También en `Plantillas/`. No va a ninguna carpeta del repositorio: se importa desde la página de rulesets. Entero:

```json
{
  "name": "rama-principal",
  "target": "branch",
  "enforcement": "active",
  "conditions": {
    "ref_name": {
      "include": [
        "~DEFAULT_BRANCH"
      ],
      "exclude": []
    }
  },
  "rules": [
    {
      "type": "deletion"
    },
    {
      "type": "non_fast_forward"
    },
    {
      "type": "pull_request",
      "parameters": {
        "required_approving_review_count": 1,
        "dismiss_stale_reviews_on_push": true,
        "require_code_owner_review": true,
        "require_last_push_approval": false,
        "required_review_thread_resolution": true
      }
    }
  ]
}
```

Un archivo JSON no admite comentarios; cada clave, con la pregunta que la completa y lo que dice de ella la referencia de la API:

| Clave | Pregunta que la completa | Valor en esta guía |
| --- | --- | --- |
| `name` | ¿Cómo se llama el ruleset en la lista? | `rama-principal` |
| `target` | ¿Ramas o etiquetas? | `branch` |
| `enforcement` | ¿Se hace cumplir desde que se crea? «Can be one of: `disabled`, `active`, `evaluate`»; `evaluate` es sólo de GitHub Enterprise | `active` |
| `conditions.ref_name.include` | ¿A qué ramas se aplica? Admite «~DEFAULT_BRANCH to include the default branch» | La rama por defecto |
| `deletion` | ¿Se puede borrar la rama? | No |
| `non_fast_forward` | ¿Se puede forzar la subida y reescribir la historia de la rama? | No |
| `pull_request` | ¿Todo cambio llega por un PR? | Sí |
| `required_approving_review_count` | ¿Cuántas aprobaciones? | 1: «un compañero», como pide el Plan de Trabajo de la PPS. Para los cambios que piden dos, se acuerda aparte ([T-N14.6.3](#t-n14-6-3)) |
| `dismiss_stale_reviews_on_push` | ¿Cae la aprobación si el autor sube cambios después? | Sí |
| `require_code_owner_review` | ¿Tiene que aprobar un dueño del código? | Sí: es la que usa `CODEOWNERS` |
| `require_last_push_approval` | ¿Tiene que aprobar alguien distinto de quien subió lo último? | No. La clave es obligatoria en el archivo. Contra el cambio que entra después de aprobar, la documentación prefiere `dismiss_stale_reviews_on_push`: «it is safer to dismiss stale reviews». Y con dos personas, en `true` trabaría: si quien revisa sube un commit, sólo queda el autor para aprobarlo, y no puede (Inf.) |
| `required_review_thread_resolution` | ¿Tienen que estar resueltas las conversaciones? | Sí |



Convención de la guía: los valores. Las claves son de GitHub.

**Para exigir una comprobación de la integración continua.** Se agrega este bloque a la lista `rules`, sólo cuando el repositorio tiene un flujo que corre en todos los PR (parte 4):

```json
{
  "type": "required_status_checks",
  "parameters": {
    "required_status_checks": [
      { "context": "<nombre-de-la-comprobación>" }
    ],
    "strict_required_status_checks_policy": true
  }
}
```

`context` es el nombre de la comprobación. Para una que sale de un flujo de trabajo, la documentación dice: «**Workflow**: The name format is `<job name>`» (el nombre del trabajo). `strict_required_status_checks_policy` en `true` pide además que la rama esté al día con la rama base antes de fusionar; la página dice que es el comportamiento por defecto. Qué nombre lleva en la pantalla la comprobación del flujo de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6): SIN VERIFICAR; se comprueba al capturar EJ-N14.7.

**Lista de verificación.**
- [ ] Alguien miró qué plan tiene la cuenta dueña del repositorio, y si el repositorio es público o privado.
- [ ] `CODEOWNERS` está en `.github/`, en la rama por defecto, sin marcadores y sin errores.
- [ ] Cada carpeta de spec tiene su línea, con el dueño de la spec y otra persona.
- [ ] Todos los que figuran tienen permiso de escritura.
- [ ] El ruleset está importado y «Active», y un PR de prueba mostró que frena.
- [ ] El ruleset no exige una comprobación que puede no correr.
- [ ] Si el plan no hace cumplir las reglas: los cuatro acuerdos están escritos en el repositorio.

**Fuentes.** `SK` y `D`, como en [T-N14.6.1](#t-n14-6-1), con la misma fecha.
- «About rulesets»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets
- «Available rules for rulesets»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets
- «Creating rulesets for a repository»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/creating-rulesets-for-a-repository
- «Managing rulesets for a repository»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/managing-rulesets-for-a-repository
- «Troubleshooting rules»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/troubleshooting-rules
- «REST API endpoints for rules»: `D`/rest/repos/rules
- Los rulesets ya armados de GitHub: https://github.com/github/ruleset-recipes (commit `82adf89`)
- «About protected branches»: `D`/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches
- «About code owners»: `D`/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-code-owners
- «Troubleshooting required status checks»: `D`/pull-requests/how-tos/merge-and-close-pull-requests/troubleshooting-required-status-checks
- «GitHub's plans»: `D`/get-started/learning-about-github/githubs-plans
- «Upgrading your account's plan»: `D`/billing/how-tos/manage-plan-and-licenses/upgrade-plan
- «Requesting a pull request review»: `D`/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/requesting-a-pull-request-review
- «Pull request reviews»: `D`/pull-requests/collaborating-with-pull-requests/reviewing-changes-in-pull-requests/about-pull-request-reviews
- «About GitHub Education for teachers»: `D`/education/about-github-education/github-education-for-teachers/about-github-education-for-teachers
- «About GitHub Education for students»: `D`/education/about-github-education/github-education-for-students/about-github-education-for-students
- GitHub Education, «Student Developer Pack»: https://education.github.com/pack
- Spec Kit, su `CODEOWNERS`: `SK`/.github/CODEOWNERS
- El Plan de Trabajo de la PPS, «Herramientas de trabajo y licencias» y «Revisiones».
- Las plantillas de esta guía: `Guias/08-SDD-En-Equipo/Plantillas/CODEOWNERS` y `Guias/08-SDD-En-Equipo/Plantillas/ruleset-rama-principal.json`

<a id="u-n14-7"></a>
## U-N14.7 Lo que cuesta y lo que no se sabe

Marca PPS: sin fuente en el Plan

**Qué es.** Los seis capítulos anteriores armaron una manera de trabajar: el pedido entra como issue (la unidad de trabajo de GitHub), se clasifica, pasa a una spec con su dueño y termina en un PR (*pull request*, la solicitud de integración que otro revisa) fusionado. Este capítulo no agrega un paso. Hace la cuenta de lo que eso cuesta en un equipo, según quién lo cuenta, y pone en un solo lugar lo que la guía no sabe: qué se buscó y no apareció, y qué se leyó y no se probó. Sirve para que nadie en el equipo del caso repita «está demostrado que conviene» o «nadie lo hizo» sin saber de dónde sale la frase. Las críticas a SDD en general (la cascada, el costo de revisar y las specs que envejecen) no se vuelven a explicar: son de la guía 5.

**Para quién.** El practicante que ya recorrió la guía y tiene que decidir, con su grupo, cuánto de todo esto adopta; y quien coordina a ese grupo y va a tener que defender la decisión ante los tutores. Es el escenario E7 del [Marco de referencia, §2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), «del problema a las tareas del equipo», en la línea C (SDD) del contexto C1, el método ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Llenás dos fichas. La ficha de un dato dice, de un número que leíste, qué se midió, contra qué se comparó, quién lo publica y hasta dónde vale. La ficha de una ausencia dice, de algo que buscaste y no encontraste, dónde buscaste, con qué palabras, qué abriste y qué quedó afuera. Con las dos podés separar un dato medido de un testimonio, y un «no aparece» de un «no existe». Se comprueba con la prueba de identificación: la pregunta de cada sección, con el término tapado. Este capítulo no ejercita puntos de la definición de terminado.

**Qué hay que saber antes.**
- [U-N14.1](#u-n14-1) a [U-N14.6](#u-n14-6), de esta guía. Si llegás acá por un tema suelto, alcanza con [T-N14.5.1](#t-n14-5-1), que presenta la convención de reparto, y [T-N14.1.3](#t-n14-1-3), que trae la ficha para contrastar una hipótesis.
- De la guía 5: si un cambio lleva spec ([T-N8.0.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3)); la crítica de la cascada ([T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1)); qué specs se conservan y cómo envejecen ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)); y el costo de revisar ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)).
- Se da por sabido: leer un porcentaje. «Mediana», «grupo de control» y «revisión por pares» se explican acá, en una línea cada uno.

**Cómo se lee.**
- **Los rótulos, el peso de cada fuente y las marcas de los ejemplos** son los de toda la guía, en «Cómo se lee» de [U-N14.1](#u-n14-1).
- **Cada fuente va con su clase.** Este capítulo es el que explica las clases ([T-N14.7.1](#t-n14-7-1)): oficial, estudio revisado por pares, *preprint*, experiencia de una empresa, analista, proveedor y parte interesada. Y dice de cada fuente cuánto se leyó: entera, en parte o sólo el resumen.
- **Las citas van en inglés,** como están en la fuente, con su traducción al lado.
- **La lámina de la guía** tiene una zona que se llama «Lo que no se sabe». [T-N14.7.2](#t-n14-7-2) es su desarrollo.

**Temas.** [T-N14.7.1 Costos y datos, con su peso](#t-n14-7-1) · [T-N14.7.2 Lo que no se sabe](#t-n14-7-2)

```mermaid
flowchart TD
  A["Una afirmación sobre<br/>cómo conviene trabajar"] --> B{"¿De dónde sale?"}
  B -->|"alguien midió"| C["Dato medido<br/>con su límite<br/>T-N14.7.1"]
  B -->|"alguien lo cuenta"| D["Testimonio<br/>con su peso<br/>T-N14.7.1"]
  B -->|"lo concluye la guía"| E["Inf. o convención de la guía<br/>U-N14.5"]
  B -->|"se buscó y no se encontró"| F["Ausencia<br/>con su búsqueda<br/>T-N14.7.2"]
```

<a id="t-n14-7-1"></a>
### T-N14.7.1 Costos y datos, con su peso

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué se paga por trabajar con specs en un equipo, y quién lo dice; a separar, entre los números publicados, el que sale de una medición del que es un relato; y a leer el límite de un dato antes de repetirlo.

**Qué se necesita.** La convención de reparto ([T-N14.5.1](#t-n14-5-1)) y sus contras ([T-N14.5.2](#t-n14-5-2)). Ayuda haber leído, en la guía 5, si un cambio lleva spec ([T-N8.0.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-3)).

Tarde o temprano alguien del equipo trae un número: «una empresa subió 38 % sus PR con specs», o «un estudio probó que las specs no bajan los defectos». Los dos números existen, y ninguno dice lo que la frase le hace decir. En lo que se leyó para esta guía, los datos sobre SDD en equipos son pocos, y casi todos vienen de quien cuenta lo propio. Esta sección junta los cinco que se leyeron más allá del resumen, con lo que midió cada uno y con el límite que cada fuente declara; los que se conocen sólo por su resumen están en [T-N14.7.2](#t-n14-7-2). Antes dice qué cuesta trabajar así, según esas mismas fuentes. Le sirve a quien tiene que decidir cuánto adopta, y a quien tiene que explicar por qué.

#### 2. Definición

**Seis palabras de apoyo, en una línea cada una.** Una *medición* es un número que alguien obtuvo contando algo, con un procedimiento que se puede leer. Un *testimonio* es lo que alguien cuenta que le pasó, sin ese procedimiento. Un *grupo de control* es el grupo que hace el mismo trabajo sin lo que se quiere probar: comparar contra él es lo que permite atribuirle un efecto a la novedad. La *revisión por pares* es la lectura crítica que otros investigadores hacen de un estudio antes de que una revista o un congreso lo publique. Un *preprint* es un estudio publicado por sus autores antes de esa revisión. La *mediana* es el valor del medio: la mitad de los casos queda por debajo y la otra mitad por encima.

**¿Qué está medido, y qué es sólo un relato?**

**Respuesta: medido hay poco, y con límites: un estudio revisado por pares que no encontró el efecto, pero midió otra cosa; una empresa que contó sus números y avisó que no los controló; y una consultora que comparó contra un grupo de control y lo publicó ella misma. Lo demás son relatos: lo que cuentan practicantes entrevistados y lo que cuenta el proveedor. Es el peso de la evidencia: cuánto sostiene una afirmación, según cómo se obtuvo y quién la publica.**

Resuelve no darle a todas las fuentes el mismo crédito. A lo largo de la guía, cada fuente llevó una clase al lado. Esta es la lista completa, ordenada de la que más sostiene a la que menos. El orden es una convención de la guía: sirve para leer, y no es una norma de nadie.

| Clase | Qué es | Dónde aparece en esta guía |
| --- | --- | --- |
| Oficial | Lo que Spec Kit y GitHub publican de sí mismos: el repositorio de la herramienta y GitHub Docs | En todos los capítulos |
| Estudio revisado por pares | Un estudio que otros investigadores leyeron antes de publicarse | El tamaño del PR ([T-N14.6.1](#t-n14-6-1)); acá, el de los 88.052 PR |
| *Preprint* | Un estudio que todavía no pasó esa revisión | [T-N14.6.1](#t-n14-6-1); acá, el de las entrevistas |
| Experiencia de una empresa | Lo que una empresa publica de su propio trabajo, con sus números o sin ellos | Los contras de repartir ([T-N14.5.2](#t-n14-5-2)); quién escribe la spec ([T-N14.3.4](#t-n14-3-4)); acá, Asana y la consultora |
| Analista | La opinión firmada de alguien que observa equipos, sin datos | SDD y Scrum ([T-N14.1.3](#t-n14-1-3)); [T-N14.5.2](#t-n14-5-2) |
| Proveedor | Quien publica o vende una herramienta, contando lo suyo: un curso, un blog, un estudio propio | El dueño de la spec ([T-N14.5.1](#t-n14-5-1)); la cifra de las 200 a 400 líneas ([T-N14.6.1](#t-n14-6-1)); acá, el blog de Microsoft |
| Parte interesada | Una empresa que opina sobre un tema en el que vende otra cosa | Dónde tiene que vivir la spec ([T-N14.5.2](#t-n14-5-2)) |

Dos marcas cruzan la lista. «Autopublicado» dice que el texto lo publica su autor, sin que nadie de afuera lo revise: puede ser una medición cuidada, y sigue siendo de parte. «Entera», «en parte» y «sólo el resumen» dicen cuánto se leyó: de un estudio del que se leyó el resumen se puede citar el resumen, y nada más.

**El peso depende de la pregunta (Inf.).** Una fuente oficial es la mejor para saber qué trae la herramienta y cómo se usa. No alcanza para saber si trabajar así da mejor resultado: ahí quien publica la herramienta es parte. Por eso la lista de arriba ordena bien las preguntas de «qué hay», y para las de «qué conviene» pesan más los estudios y las mediciones con control.

**Los datos publicados, uno por uno.** Son los cinco que se leyeron más allá del resumen, para esta sección, sobre equipos que trabajan con specs. Los que trajo después la búsqueda de las ausencias, entre ellos una tesis con cifras de un equipo, conocida sólo por su resumen, y dos estudios con estudiantes, leídos enteros, están en [T-N14.7.2](#t-n14-7-2). Los del tamaño del PR tienen su propia tabla, en [T-N14.6.1](#t-n14-6-1).

| Quién, y qué clase | Qué midió o contó | Qué encontró | El límite |
| --- | --- | --- | --- |
| Un investigador independiente, en un congreso de ingeniería de software empírica (revisado por pares, 2026). Leído en parte: la portada, el resumen y el comienzo de la introducción | 88.052 PR de 119 repositorios abiertos. Compara los PR que traen un artefacto de especificación con los que no | «None of the five hypotheses are supported» (ninguna de las cinco hipótesis se sostiene). Los PR con especificación no traen menos defectos ni menos retrabajo (volver sobre lo ya hecho), y la asociación que aparece se explica por la dificultad: «developers spec their hardest work» (lo que se especifica es el trabajo más difícil) | No mide la salida de una herramienta de SDD. Lo que cuenta como especificación son, «overwhelmingly» (en su enorme mayoría), referencias a issues y a tickets, que es como se llama a un pedido de trabajo anotado. Lo dice el propio resumen: «SDD tool adoption itself remains untested» (la adopción de herramientas de SDD sigue sin ponerse a prueba) |
| Cinco investigadores, en un *preprint* de arXiv (versión 5, 16/11/2026). Leído en parte: el resumen, los hallazgos 2, 6, 8, 9, 11 y 12, la sección sobre individuos y equipos y el comienzo de las amenazas a la validez | Entrevistas a 21 practicantes, discusiones de un foro y 266 repositorios | «team benefits may depend on SDD becoming a shared process» (los beneficios para el equipo pueden depender de que SDD sea un proceso compartido). Dónde sí los hubo: «Collaboration benefits came from the few organizations where specs pass between developers and team members employed in roles besides software development» (los beneficios de colaboración vinieron de las pocas organizaciones donde las specs pasan entre los desarrolladores y gente del equipo con otros roles). En los equipos de sólo desarrolladores, «the benefit was modest» (el beneficio fue modesto) | Son relatos: «Reddit discussions and interviews capture reported experiences, which may differ from actual practice» (lo que se cuenta puede no coincidir con lo que se hace). Y no prueba causas: «We identify associations, not causal effects» (asociaciones, no efectos causales). Sin revisión por pares |
| Asana, sobre su propio trabajo (experiencia de una empresa; 16/9/2026). Leída entera | Unos tres meses de uso interno de un flujo propio. La velocidad se midió en otra ventana: siete ingenieros y 524 PR fusionados en cuatro meses, antes y después del primer uso de cada uno | «Pull requests per week rose 38%» (los PR por semana subieron 38 %). Los PR que hubo que deshacer, 1,2 % con el flujo contra 1,66 % en los demás. En unas 150 migraciones (el mismo cambio, repetido sobre muchas partes del código) repartidas a agentes, «91% of the migrations needed no revision after review» (el 91 % no necesitó correcciones después de la revisión) | No es Spec Kit: algunos de sus ingenieros lo habían probado, junto con otra herramienta, y «neither became part of their regular workflow» (ninguna pasó a ser parte de su trabajo habitual). Y no hay control: «These comparisons weren’t controlled, and we couldn’t separate the effect of /spec-driven from project mix or broader improvements in agent tooling» (no pudieron separar el efecto del flujo de la mezcla de proyectos ni de la mejora de las herramientas) |
| Una consultora, sobre un experimento propio (autopublicado; 2/12/2026). Leído en parte: el resumen, el protocolo, la tabla general y las limitaciones | Los mismos 50 pedidos de código Python, hechos con Spec Kit, con otras tres herramientas de SDD y sin spec, que es el grupo de control. Una spec por pedido, un ingeniero con su agente, y un revisor que no sabe con qué se hizo cada uno | **Aceptación:** con Spec Kit se aceptaron 40 de 50; sin spec, 36. La diferencia entra en el ruido que la fuente declara, que es cuánto cambia el resultado al repetir el mismo pedido con otra persona: «The noise band on merge rate is plus or minus 10 percentage points» (el margen de ruido de la tasa de aceptación es de más o menos 10 puntos). **Costo y tiempo:** USD 3,33 por pedido aceptado contra USD 2,43, y 44 minutos de mediana contra 29. **Defectos** por pedido aceptado: 0,57 contra 0,86. En el texto bajado, el margen de ruido está dado sólo para la aceptación: el costo, el tiempo y los defectos van sin margen, y no se puede decir cuánto de esas diferencias es ruido. **Por clase de pedido:** «A spec paid for itself on feature and data-pipeline tickets and did not pay for itself on bug-fix, refactor, or test-writing tickets» (la spec se pagó en funcionalidades nuevas y en flujos de datos, y no en correcciones, en refactorizaciones, que son cambios que reordenan el código sin cambiar lo que hace, ni en pruebas) | Lo publica quien vende servicios con eso, y lo avisa: «Uvik Software publishes this research and provides related Python, AI and staff augmentation services» (publica el estudio y vende servicios relacionados). «One team ran the benchmark» (lo corrió un solo equipo); «One ticket at a time» (un pedido por vez). Sólo Python y un solo modelo. El código de los pedidos es privado |
| Microsoft, en su blog para desarrolladores (proveedor; 10/6/2026). Leído entero | Tres ejemplos de proyectos, bajo el título «What we learned in practice» (lo que aprendimos en la práctica), sin decir de quién son ni cómo se midió | En uno, pasar a un modelo por configuración «reduced onboarding time from 2–3 weeks to a few days» (bajó el tiempo de incorporación de 2 o 3 semanas a unos días) | No trae método ni comparación. Y el número no habla de personas: es el tiempo de «onboarding new asset types», de sumar un tipo nuevo de activo a un sistema |



**Qué muestra la tabla.** Ninguno de los cinco mide lo que esta guía propone: un equipo que reparte specs entre personas, cada una con su agente, comparado con otro que no lo hace. El estudio revisado por pares mide referencias a issues. El *preprint* junta relatos. Asana mide un flujo propio y avisa que no controló. La consultora sí controla, pero mide pedidos sueltos de a uno, no un reparto ([T-N14.5.2](#t-n14-5-2) ya lo avisaba). Y el proveedor cuenta un caso. Lo que falta está en [T-N14.7.2](#t-n14-7-2).

**Qué no es:**
- **No es la opinión de un analista.** Un analista dice lo que ve y lo que piensa; acá van sólo los números y los relatos de quien hizo el trabajo. Las opiniones están en su tema ([T-N14.1.3](#t-n14-1-3), [T-N14.5.2](#t-n14-5-2)).
- **No es un ranking de herramientas.** La consultora compara cinco maneras de trabajar; esta guía toma sólo Spec Kit contra el control.
- **No es una prueba de la convención de reparto.** Ningún dato de la tabla la mide.

**¿Qué se paga por repartir el trabajo con specs, y quién lo dice?**

**Respuesta: tiempo de personas antes del código (escribir la spec, revisarla y tenerla al día), la espera de quien revisa, y el esfuerzo de que todo el equipo cambie su forma de trabajar. Lo dicen una empresa y un grupo de entrevistados, como relato; una sola medición le pone precio, y es por pedido, no por equipo. Es el costo de trabajar con specs en equipo.**

Resuelve adoptar sabiendo qué se va a pagar. Cada costo, con quién lo dice:

- **Escribir la spec, y sobre todo leerla.** Asana: «Creating a spec took anywhere from 30 minutes to several days» (escribir una spec llevó de 30 minutos a varios días). Un agente la redacta rápido, pero alguien la tiene que leer, y eso duplica la lectura: «Most reviewers didn’t want to read a long spec and then review the code too» (la mayoría de quienes revisan no quería leer una spec larga y además revisar el código). Que esa revisión llegó a frenar a un equipo ya está en [T-N14.5.2](#t-n14-5-2). El costo de revisar en general es de la guía 5 ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)).
- **Tenerla al día.** Asana: «Updating the spec with what they learned took effort» (actualizar la spec con lo que iban aprendiendo costó trabajo). Y las specs terminadas, dejadas en el repositorio, quedaron como «documents no one owns» (documentos sin dueño). Qué specs se conservan, y cómo envejecen, es de la guía 5 ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)).
- **El costo se corre hacia el principio.** El *preprint* lo resume en un hallazgo: «SDD shifts token cost, time, and cognitive load from implementation to planning» (SDD pasa el costo en *tokens*, que son las unidades en que se cobra el uso de un modelo, el tiempo y el esfuerzo mental de la implementación a la planificación). Cita a un equipo que lo comparó y lo contó en un foro: «the spec-driven runs typically consume two to three times as many tokens and take about twice as long» (las corridas con spec consumen de dos a tres veces más tokens y tardan más o menos el doble). Es un testimonio que el estudio recoge, no una medición suya.
- **Que cambie todo el equipo.** Quien adopta SDD por su cuenta dentro de un equipo suele toparse con la inercia, que el *preprint* define como la resistencia a cambiar la forma de trabajar. Un entrevistado: «you need the whole team to switch» (hace falta que cambie todo el equipo). El mismo estudio avisa que la inercia apareció también donde la organización lo adoptó como proceso. Y en los equipos de sólo desarrolladores, lo que quedó fue más lectura: «specs became one more artifact to read during review» (las specs pasaron a ser un artefacto más para leer en la revisión).
- **El precio por pedido.** La consultora es la única fuente leída que le pone un número: 18 minutos de mediana para escribir la spec con Spec Kit, antes de que exista código; 44 minutos contra 29 hasta tener el cambio aceptado; USD 3,33 contra USD 2,43. Esas cifras van sin margen de ruido en el texto bajado: el que la fuente declara es sólo para la aceptación. Su conclusión es que la spec se paga en funcionalidades y no en correcciones. Va en la misma dirección que el camino corto de esta guía para el defecto y el cambio chico ([T-N14.4.2](#t-n14-4-2)); que apunte para el mismo lado no lo prueba (Inf.).
- **Lo que suma la convención de esta guía (Inf.).** Además de la spec, la convención pide pasos que hace una persona: el issue de entrada y su primera mirada ([T-N14.2.4](#t-n14-2-4)), alguien que valide la spec sin haberla escrito ([T-N14.3.4](#t-n14-3-4)), el issue padre y colgarle a mano los issues de tarea ([T-N14.5.3](#t-n14-5-3)), y otra persona que revise el PR ([T-N14.6.3](#t-n14-6-3)). Cuánto tiempo lleva cada uno no lo mide ninguna fuente leída, y esta guía no lo probó con un equipo.

**Qué no es:**
- **No son las críticas a SDD en general.** La cascada ([T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1)), el costo de revisar ([T-N8.4.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-3)) y las specs que envejecen ([T-N8.1.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-2)) valen también para quien trabaja solo, y son de la guía 5.
- **No son los contras de repartir.** Qué puede salir mal con «una spec, un dueño» está en [T-N14.5.2](#t-n14-5-2). Acá va lo que se paga aunque salga bien.
- **No es un presupuesto.** Los minutos y los dólares son de 50 pedidos de una consultora, en Python y con un modelo. No se trasladan al caso de estudio.

**¿Hasta dónde vale un número que leí?**

**Respuesta: hasta donde llega lo que se midió: qué se contó, contra qué se comparó, a cuántos y quién lo publica. Es el límite de un dato, y una fuente cuidada lo declara ella misma.**

Resuelve el error de estirar un número. Cuatro preguntas alcanzan, y los cinco datos de la tabla muestran una cada uno:

1. **¿Qué se contó, exactamente?** El título del estudio revisado por pares dice que los artefactos de especificación no reducen defectos. El resumen aclara que esos artefactos son, sobre todo, referencias a issues: no specs hechas con una herramienta. Y el «onboarding» del proveedor no es el de una persona nueva en el equipo.
2. **¿Contra qué se comparó?** Asana compara el antes con el después de los mismos ingenieros, y en esos meses también mejoraron las herramientas: por eso avisa que no pudo separar los efectos. La consultora compara contra un grupo de control, con los mismos pedidos y el mismo modelo.
3. **¿A cuántos, y a quiénes?** Siete ingenieros en un caso; cinco, de un solo equipo, en el otro («Five engineers ran the benchmark»). Ninguno es un equipo de practicantes.
4. **¿Quién lo publica, y qué gana?** El proveedor muestra su herramienta. La consultora vende ese trabajo. Asana cuenta un experimento interno, y dice también lo que salió mal.

Y una quinta, que es sobre vos: **¿cuánto leíste?** Si fue el resumen, citás el resumen.

**Qué no es:** el límite no es un defecto del estudio. Un estudio con límites declarados vale más que uno que no los dice. Tampoco es un motivo para descartar el dato: es lo que hay que decir junto con él.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E7 | El equipo decide cuánto adopta sabiendo qué se paga y qué respaldo tiene cada número que oye | C1: ver el párrafo de abajo. C3, el alcance (cuánto del sistema se construye; [§3 del Marco](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): el compromiso, que es el alcance acordado de la práctica, tiene las horas contadas, y ahí el tiempo de escribir y leer specs pesa más (Inf.) |
| E1 a E6 | No aplica: el tema trata cuánto creerle a una fuente, no una función del sistema. E1 y E2 aparecen sólo como ejemplo de «funcionalidad», la clase de pedido en que, según la consultora, la spec se paga | — |

En C1, lo que cambia es qué se suma. Las piezas de GitHub cuestan lo mismo en la línea B, que es la tradicional, con Scrum (guía 3), y en la C, la de SDD ([§7 del Marco](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)): el issue, el tablero y el PR revisado se usan con o sin specs. La línea C suma la spec, que hay que escribir, validar y tener al día. Los costos de esta sección son los de esa suma (Inf.).

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo corrido. Lo que enseña es a leer datos ajenos, y un dato propio pediría un equipo trabajando de las dos maneras, cosa que no se hizo para estas guías.

**Una frase, pasada por las cuatro preguntas (ILUSTRATIVO).** No sale de una reunión real: es un esquema, con las personas inventadas de los otros capítulos, para mostrar cómo se usa la sección.

> Bruno: «Hagamos spec para todo, también para los defectos. Asana subió 38 % los PR con specs.»
>
> Ana: «¿Qué contaron? PR fusionados por semana, de siete ingenieros, antes y después. ¿Contra qué? Contra ellos mismos, y avisan que no lo controlaron. ¿Con qué? Con un flujo propio, no con Spec Kit. ¿Y para los defectos? La misma Asana dice que para lo chico alcanza con una conversación o un plan corto.»
>
> Carla: «Entonces, lo que podemos decir es: una empresa cuenta que le fue bien con un flujo propio, sin control. Para el defecto de HC-2, la historia del alta de tramo, seguimos el camino corto.»

La última línea de Ana tiene su cita: «For most small, local changes, a conversation or short plan is enough». El camino corto del defecto es el de [T-N14.4.2](#t-n14-4-2).

#### 5. Preguntas guía

- De los cinco datos de la tabla, ¿cuál tiene grupo de control, y por qué eso solo no alcanza para decir «está probado»? *Pista: la fila de la consultora, columna «El límite», y la marca «autopublicado», en la parte 2.*
- Leés el título «Los artefactos de especificación no reducen defectos». ¿Qué te falta saber antes de decir «las specs no sirven»? *Pista: la primera de las cuatro preguntas del tercer bloque, en la parte 2.*
- Tu equipo va a adoptar la convención de reparto. Nombrá tres costos que alguien contó y uno que nadie midió. *Pista: la lista del segundo bloque, en la parte 2; el último punto es el que nadie midió.*
- ¿Por qué una fuente oficial pesa mucho para «qué trae Spec Kit» y poco para «conviene usarlo»? *Pista: el párrafo «El peso depende de la pregunta».*
- ¿Cuándo no aplica? Cuando la afirmación es sobre qué hace una herramienta: ahí se abre la documentación oficial y se cita, sin fichas. Y cuando el número es tuyo: lo que mediste en tu repositorio se informa con su orden y su salida, como en los ejemplos de la guía.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Está demostrado que SDD mejora la velocidad del equipo» | «Asana cuenta que, con un flujo propio, los PR por semana de siete ingenieros subieron 38 %; avisa que la comparación no fue controlada» |
| «Un estudio probó que las specs no sirven» | «Un estudio revisado por pares no encontró menos defectos en los PR con artefactos de especificación; midió referencias a issues, y dice que las herramientas de SDD quedaron sin probar» |
| «Con Spec Kit se fusiona más» | «En el experimento de una consultora, autopublicado, se aceptaron 40 de 50 pedidos con Spec Kit y 36 sin spec: la diferencia entra en el ruido que ella misma declara» |
| «Microsoft bajó la incorporación de gente de semanas a días» | «El proveedor cuenta, sin método, que sumar un tipo nuevo de activo a un sistema pasó de 2 o 3 semanas a unos días» |

**Antipatrones.**
- **Citar el título.** El título resume lo que el autor quiere que se recuerde; el límite está en el resumen o en las limitaciones.
- **Borrar el «sin control».** Una frase como la de Asana pierde su sentido si se le quita el aviso que trae la misma fuente.
- **Trasladar la cifra.** Los minutos y los dólares de 50 pedidos en Python no son los del caso de estudio.
- **Contar testimonios como si se sumaran.** Tres relatos de proveedores no hacen una medición.
- **Descartar lo que no gusta por su clase.** Que algo sea autopublicado obliga a decirlo, no a ignorarlo.

**Puntos clave.**
- Sobre equipos con SDD se leyeron cinco datos más allá del resumen: uno revisado por pares, que midió otra cosa; un *preprint* de relatos; una empresa sin control; una consultora con control, autopublicada; y un proveedor. Los que trajo la búsqueda de las ausencias están en [T-N14.7.2](#t-n14-7-2).
- Ninguno mide un equipo que reparta specs entre personas.
- Lo que se paga es tiempo de personas antes del código, la espera de quien revisa y el cambio de todo el equipo. Sólo una fuente le pone precio, y por pedido.
- Un dato se repite con su límite: qué se contó, contra qué, a cuántos y quién lo publica.
- El peso de una fuente depende de la pregunta: lo oficial dice qué hay; para saber qué conviene hacen falta mediciones.

#### 7. Anexo

**La ficha de un dato.** No tiene archivo propio. Es la ficha para contrastar una hipótesis de [T-N14.1.3](#t-n14-1-3), con los campos que pide un número. Está llena con el dato de Asana.

| Campo | Pregunta que lo completa | El 38 % de Asana |
| --- | --- | --- |
| El dato | ¿Qué número es, con su unidad? | PR fusionados por semana: +38 % |
| Quién lo publica | ¿Qué clase de fuente es, y qué gana con el dato? | Una empresa, sobre su trabajo; cuenta un experimento interno, con lo que salió bien y lo que no |
| Qué se contó | ¿Qué es exactamente lo que se midió? | PR e incorporaciones de código, que la misma fuente llama medidas imperfectas |
| Contra qué | ¿Hay grupo de control, o un antes y un después? | Antes y después, por ingeniero; sin control |
| A cuántos | ¿Cuántas personas, pedidos o repositorios? | Siete ingenieros y 524 PR, en una ventana de cuatro meses; el uso, unos tres |
| Con qué | ¿Qué herramienta y qué forma de trabajo? | Un flujo propio; no Spec Kit |
| El límite declarado | ¿Qué dice la fuente que no se puede concluir? | Que no pudo separar el efecto del flujo de la mezcla de proyectos ni de la mejora de las herramientas |
| Cuánto se leyó | ¿Entera, en parte o sólo el resumen? | Entera |
| Qué puedo decir | ¿Cuál es la frase más fuerte que el dato sostiene? | «Una empresa cuenta que le fue bien, sin control» |

**Lista de verificación.**
- [ ] El dato va con su unidad y con quién lo publica.
- [ ] Dice qué se contó, con las palabras de la fuente.
- [ ] Dice si hubo grupo de control.
- [ ] Trae el límite que la fuente declara, citado.
- [ ] Dice cuánto se leyó.
- [ ] La frase final no afirma más que el dato.

**Fuentes.** Consultadas el 9/12/2026, como todas las del capítulo.
- B. Hill, «Specification Artifacts in Open-Source Pull Request Workflows Do Not Reduce Defects: An Empirical Test of Spec-Driven Development Claims», ESEM 2026 (revisado por pares; leído en parte): `https://doi.org/10.4230/LIPIcs.ESEM.2026.84`.
- S. Agarwal, A. Singhal, A. Macvean, B. Vasilescu y T. Breaux, «Spec-Driven Development as Prescribed and as Practiced», arXiv 2608.25202, versión 5 (*preprint*; leído en parte): `https://arxiv.org/abs/2608.25202`. En adelante, «el *preprint* de las entrevistas».
- Asana, W. Li y R. Batra, «Spec-driven development: The Good Parts - and what we learned after three months», 16/9/2026 (experiencia de una empresa; flujo propio; comparaciones sin control; leída entera): `https://asana.com/inside-asana/spec-driven-development`.
- Uvik Software, «Spec-Driven Development Benchmark 2026», actualizado el 2/12/2026 (experiencia de una empresa; autopublicado; leído en parte): `https://uvik.net/blog/spec-driven-development-benchmark/`. En adelante, «la consultora».
- Microsoft for Developers, A. Gupta, «Spec-Driven Development: A Spec-First Approach to AI-Native Engineering», 10/6/2026 (blog del proveedor; leído entero): `https://developer.microsoft.com/blog/spec-driven-development-ai-native-engineering/`.

<a id="t-n14-7-2"></a>
### T-N14.7.2 Lo que no se sabe

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué tres preguntas de esta guía siguen sin respuesta, y dónde se buscó cada una; qué se puede afirmar después de buscar y no encontrar; y qué otras cosas la guía leyó o concluyó y no probó.

**Qué se necesita.** [T-N14.7.1](#t-n14-7-1), para las clases de fuente. La lista de verificación de una afirmación de ausencia, en [T-N14.1.1](#t-n14-1-1), parte 7.

Una guía honesta termina diciendo qué no sabe. Esta guía afirmó varias veces que algo «no aparece»: un método con nombre para llevar los issues, quien prescriba una spec por persona, un máximo de líneas por PR. Cada una de esas frases se escribió con su búsqueda al lado, en su sección. Acá están todas juntas, con las tres que más importan desarrolladas, para que se vea qué tan ancha o qué tan estrecha fue cada búsqueda. Y se suma lo que no es una ausencia y tampoco se sabe: lo que se leyó y no se corrió, lo que sólo se ve en un repositorio de GitHub, y lo que GitHub puede cambiar.

#### 2. Definición

**¿Qué sigue sin respuesta, y dónde se buscó?**

**Respuesta: tres cosas que importan para esta guía: un estudio controlado de equipos que trabajen con SDD, un relevamiento con usuarios hecho con Spec Kit y contado por quien lo hizo, y una regla sobre quién decide que un pedido entra en un equipo de producto que no usa Scrum. Las tres se buscaron el 9/12/2026, en los lugares y con las palabras que siguen, y en las fuentes leídas no aparecen. Cada una es una ausencia con su búsqueda.**

Resuelve que quien lea la guía sepa sobre qué piso está parado. Las tres, de la más importante a la más acotada.

**1. Un estudio controlado de equipos.** Sería un estudio que compare equipos que trabajan con SDD contra equipos que no, con un grupo de control ([T-N14.7.1](#t-n14-7-1)). Es lo que haría falta para decir que repartir el trabajo con specs conviene. Se buscó en cuatro catálogos de publicaciones académicas, con la frase «spec-driven development» en inglés. Tres respondieron:

- **arXiv,** el depósito de *preprints*, con la frase en cualquier campo: 17 resultados, ordenados por fecha. Se leyeron los 17 títulos.
- **Crossref,** el registro de identificadores de publicaciones, con la frase en el título: se miraron los 60 primeros resultados desde junio de 2025. De ellos, 27 traen «spec-driven» en el título; cinco son de ACM y tres de IEEE, dos asociaciones profesionales que publican investigación en computación. Se miraron los títulos, y se leyó un solo resumen: por su título, ninguno anuncia un estudio de equipos con grupo de control.
- **OpenAlex,** un catálogo abierto. El primer intento falló, porque el servicio lo rechazó por exceso de consultas. Se repitió para este capítulo: 53 trabajos con la frase en el título. Se leyeron los 53 títulos. El catálogo trae el resumen de 42: en ellos se buscaron con un script las palabras de equipo, control, experimento, participantes y estudiantes, y se leyeron enteros los 16 que las traían o cuyo título lo sugería. Ninguno compara equipos contra un grupo de control.
- **DBLP,** el índice de publicaciones de computación: dos intentos, y las dos veces respondió con una pantalla contra programas automáticos. No se pudo consultar.

**Un segundo ángulo.** Buscar una sola frase en el título deja afuera lo que se titula de otra manera. Por eso se volvió a OpenAlex con dos consultas sobre el título o el resumen. La frase junto con «control group», «controlled experiment» o «randomized»: 6 resultados. Y «spec-driven development» o «specification-driven development» junto con «team» o «teams», desde junio de 2025: 20. Se leyeron los 26 títulos y 10 resúmenes, cuatro de ellos en parte. Ninguno compara equipos de personas contra un grupo de control.

No se consultaron de forma directa Google Scholar ni las bibliotecas de ACM y de IEEE, y no se abrió nada de pago. Todo fue en inglés, con esa frase y una variante: un estudio que no use esas palabras, o cuyo resumen no esté en el catálogo, queda afuera.

Lo más cercano que apareció, con lo que le falta a cada uno:

- **Una tesis de una universidad (sólo el resumen).** Es un estudio de caso de antes y después: el mismo equipo, en una empresa de seguros, un semestre sin especificaciones y otro con ellas, usando otra herramienta de SDD junto con pruebas escritas primero. El resumen informa que los errores en producción bajaron de 101 a 82, y el retrabajo, de 15,66 % a 9,26 % en una muestra de cuatro proyectos. Es un equipo, y no tiene grupo de control: compara dos períodos, como Asana. Tampoco es Spec Kit.
- **Un equipo de cinco personas en una maratón de programación (sólo el resumen del paquete de datos que acompaña a su artículo).** Trabajó con specs y agentes, con un conjunto de órdenes propio, y evaluó su forma de trabajo unas dos semanas después, con un cuestionario y una conversación en grupo. Es la opinión de un equipo sobre sí mismo.
- **Un curso universitario (*preprint*; sólo el resumen).** Estudiantes de tercer año, en equipos: «while AI agent utilization increased implementation throughput, it also tended to encourage students to proceed with development without fully understanding the code» (el uso de agentes subió lo que se implementaba, y también empujó a los estudiantes a seguir sin entender del todo el código). Es un informe de una cursada, sin control.
- **Un equipo de ocho estudiantes, con Spec Kit (artículo del 8/12/2026, subido a un depósito abierto, que es un sitio donde cualquiera puede publicar un trabajo; leído entero).** Es un estudio de caso cualitativo, «qualitative single-case study», de un proyecto de 13 semanas, con cinco entrevistas; quien lo escribe era líder técnico de una parte de ese equipo, y no se entrevistó a sí mismo. Es un equipo y es Spec Kit; no mide, y no tiene grupo de control. Su título dice «Specification-Driven»: la búsqueda por título no lo traía, y apareció con el segundo ángulo.
- **Dieciocho parejas de estudiantes (*preprint*, 16/11/2026; leído entero).** «18 pairs of students built applications with agents under Spec-Driven Development» (18 parejas de estudiantes construyeron aplicaciones con agentes, con SDD). Junta el historial de sus repositorios, lo que le pidieron al agente y una encuesta a 33 estudiantes. No tiene grupo de control, y pregunta otra cosa: cuánto de lo entregado es de los estudiantes. Estaba entre los 17 resultados de arXiv, y su título no lo anuncia.
- **Un experimento con control y sin personas (paquete de datos de un artículo enviado a una revista; sólo el resumen del paquete).** Se presenta como «a preregistered controlled experiment» (un experimento controlado, con el plan registrado de antemano): 90 corridas de un agente, en tres formas de trabajo, una de ellas con spec, «with no human input during runs» (sin intervención de personas durante las corridas). Tiene control, y no tiene equipo: compara agentes.
- **La consultora de [T-N14.7.1](#t-n14-7-1).** Tiene control, pero sobre pedidos sueltos: «One ticket at a time».

Tres de las fuentes leídas hablan de la evidencia sobre SDD en general; ninguna habla de equipos con grupo de control. El estudio revisado por pares, sobre lo que prometen las herramientas (menos defectos, menos retrabajo y mejor código): «No vendor has published empirical evidence for these claims» (ningún proveedor publicó evidencia empírica de esas promesas). El *preprint* de las entrevistas, sobre el uso de SDD: «evidence on its use comes largely from tool vendors» (la evidencia sobre su uso viene, en gran parte, de quienes hacen las herramientas). Y otro *preprint*, conceptual y del que se leyó sólo el resumen, explica que se apoyó sobre todo en informes de practicantes, charlas y herramientas porque «peer-reviewed evidence and a shared academic-industrial vocabulary are not yet established» (la evidencia revisada por pares y un vocabulario común todavía no están establecidos). Que la evidencia sobre SDD sea poca, o de parte, va en la misma dirección que la ausencia de arriba. Que esos autores hayan buscado un estudio de equipos y no lo hayan encontrado no lo dice ninguno: es una inferencia de esta guía (Inf.), y no convierte la ausencia en un hecho.

**2. Un relevamiento con usuarios hecho con Spec Kit.** Relevar es averiguar qué necesita quien va a usar el sistema. Se buscó un caso contado por quien lo hizo: cuatro consultas en la web, dos en inglés y dos en castellano, que devolvieron entre 10 y 19 resultados cada una, y las palabras «interview» y «elicit» en el repositorio de Spec Kit. No apareció. La búsqueda fue corta, y sin buscadores académicos. El desarrollo, con lo que sí dicen las fuentes, está en [T-N14.3.1](#t-n14-3-1).

**3. Quién decide que un pedido entra, en un equipo de producto sin Scrum.** Con Scrum la respuesta está en su guía oficial: el Product Owner. En el proyecto Spec Kit deciden los mantenedores. Para un equipo de producto que no usa Scrum se buscó en el repositorio de Spec Kit, con seis frases, y en la web, con cuatro consultas. No apareció una regla, y la búsqueda tiene un hueco declarado: de ese tipo de equipo no quedó ninguna página leída. El desarrollo está en [T-N14.4.1](#t-n14-4-1), que además propone qué hacer mientras tanto: escribir quién decide.

**Qué no es:**
- **No es «nadie lo hizo».** Las tres frases dicen dónde se miró. Fuera de ahí no se sabe.
- **No es un contra de la convención.** Que falte el estudio no dice que repartir con specs ande mal: dice que no está medido, ni a favor ni en contra.
- **No es lo que la guía no probó.** Eso es otra cosa, y va en el tercer bloque.

**¿Qué puedo afirmar después de buscar y no encontrar?**

**Respuesta: que en lo que busqué y leí no aparece, diciendo dónde busqué, con qué palabras, qué abrí y qué quedó afuera. Nunca que no existe. Es la diferencia entre «no aparece» y «no existe».**

Resuelve el error simétrico al de estirar un dato: estirar un silencio. «No existe» es una afirmación sobre todo lo publicado; «no aparece» es una afirmación sobre una búsqueda, y por eso se puede comprobar. Lleva cuatro cosas:

1. **Dónde:** el buscador, el catálogo o el repositorio, con su versión o su fecha.
2. **Con qué palabras:** las consultas, tal como se escribieron.
3. **Qué se abrió:** un título en una lista de resultados no es una lectura.
4. **Qué quedó afuera:** otros idiomas, otros buscadores, lo de pago, lo que no se abrió.

Si la búsqueda fue estrecha, la frase lo dice. Esta guía tiene un caso propio de por qué importa.

**Un caso de esta guía.** [T-N14.1.3](#t-n14-1-3) buscó quién trata SDD dentro de Scrum con dos consultas en la web, abrió un artículo de un analista y escribió que la búsqueda fue estrecha: alcanzaba para decir «en lo leído, lo trata un solo analista», y no para decir que no hay más. La búsqueda de este capítulo, hecha para otra pregunta y en otro lugar, trajo un texto que se llama «From Scrum to Spec-Driven Development». Es un *preprint* de un solo autor, del 29/10/2026, publicado por él mismo en un depósito abierto, sin revisión por pares. Se leyó sólo su resumen, que promete explicar «how each Scrum ceremony is converted» (cómo se convierte cada reunión de Scrum). Entonces hay más. Si la sección hubiera dicho «nadie más lo trata», hoy estaría equivocada; como dijo «en lo leído», sigue siendo cierta. Y la hipótesis de esa sección no cambia de estado: un resumen de un texto autopublicado no es la segunda fuente independiente que hace falta, ni un equipo que lo pruebe.

**Otro caso, del lado de la medición.** La cuenta de palabras de [T-N14.1.1](#t-n14-1-1) (EJ-N14.1) muestra lo mismo sobre un repositorio. «Sprint» y «scrum» no están en los archivos de documentación de Spec Kit `v1.4.9`, y sí están en su catálogo de extensiones de la comunidad. Quien hubiera escrito «Spec Kit no nombra a Scrum» estaría equivocado; «en los archivos `.md` de `v1.4.9` no aparece» es cierto, porque dice su alcance.

**Qué no es:**
- **No es una disculpa.** «No aparece» es el resultado de un trabajo, y se escribe con la misma firmeza que un dato.
- **No es SIN VERIFICAR.** Esa marca es para lo que se leyó o se dedujo y falta comprobar, corriéndolo o capturándolo en GitHub. Acá no hay nada leído: hay una búsqueda sin resultado.

**¿Qué otras cosas no sabe esta guía, sin que sean ausencias?**

**Respuesta: cuatro clases: lo que se leyó o se dedujo y no se corrió, que va SIN VERIFICAR; dentro de eso, lo que sólo se ve en un repositorio de GitHub, que se comprueba al capturar EJ-N14.7, con la publicación; lo que GitHub tiene en vista previa, que puede cambiar; y, la de fondo, que la convención de reparto no se probó con un equipo. Es lo que la guía no probó.**

Resuelve no confundir «no lo encontré» con «no lo comprobé». La segunda clase es un caso de la primera: los capítulos la escriben «SIN VERIFICAR; se comprueba al capturar EJ-N14.7». Cada clase, con ejemplos y su sección:

| Clase | Qué quiere decir | Ejemplos, en su sección |
| --- | --- | --- |
| SIN VERIFICAR | Se leyó en una fuente, o se dedujo, y no se corrió | Qué pasa con las tareas ya hechas cuando `tasks.md` se vuelve a generar ([T-N14.4.3](#t-n14-4-3)). Qué pasa con la palabra de cierre de un PR apilado cuando GitHub lo reapunta ([T-N14.6.1](#t-n14-6-1)). Las extensiones de la comunidad: se leyó su descripción en el catálogo, que las marca `verified: false`, y no su código ([T-N14.5.3](#t-n14-5-3)). La extensión `bug`: se explica con su documentación, y la guía no muestra ninguna salida de ella ([T-N14.4.2](#t-n14-4-2)). De la numeración, lo que no se midió: qué pasa al fusionar dos carpetas con el mismo número, y si dos specs abiertas en el mismo segundo chocan con `timestamp` ([T-N14.5.2](#t-n14-5-2)). `assess` y la numeración se corrieron una vez, con un agente: otra corrida puede dar otra cosa ([T-N14.3.3](#t-n14-3-3), [T-N14.5.2](#t-n14-5-2)) |
| SIN VERIFICAR, y se comprueba al capturar EJ-N14.7 | Un caso de la fila de arriba: pide un repositorio en GitHub, y esta guía no corrió nada contra GitHub. Se captura con la publicación | Si GitHub acepta el formulario tal como está ([T-N14.3.2](#t-n14-3-2)). Qué columnas trae un tablero nuevo ([T-N14.2.3](#t-n14-2-3)). Si un repositorio privado con plan gratuito deja pedirle la revisión a una segunda persona, y si quien administra el repositorio puede fusionar sin aprobación aunque haya un ruleset ([T-N14.6.4](#t-n14-6-4)). Qué hace cumplir GitHub según el plan no espera a la publicación: esa sección lo responde con GitHub Docs |
| Vista previa, al 9/12/2026 | GitHub lo ofrece y avisa que puede cambiar | Los formularios de issue ([T-N14.2.1](#t-n14-2-1)), los estados del issue ([T-N14.2.3](#t-n14-2-3)), la asignación de un issue a Copilot, el agente en la nube de GitHub ([T-N14.2.2](#t-n14-2-2)), y la aprobación adicional que un ruleset pide para un PR de Copilot que no está atribuido a una persona ([T-N14.6.3](#t-n14-6-3)) |
| Sin probar con un equipo | Es una convención de la guía o una inferencia (Inf.), armada con piezas oficiales | «Una spec, un issue, un dueño con su agente» ([T-N14.5.1](#t-n14-5-1)). La lectura de SDD con Scrum ([T-N14.1.3](#t-n14-1-3)) |

La última fila es la que más pesa. La guía enseña una manera de repartir el trabajo que ni Spec Kit ni GitHub prescriben, y que no se usó con un equipo para escribirla. Tiene a favor que cada pieza es oficial y que las fuentes leídas muestran partes de ella; tiene en contra lo que dice [T-N14.5.2](#t-n14-5-2). Quien la adopte es, en ese sentido, quien la prueba.

**Las ausencias de la guía, juntas.** Una fila por cada «no aparece» que importa, con su alcance. El detalle de cada búsqueda está en la sección que la hizo.

| Qué no aparece | Dónde se buscó | Hasta dónde alcanza | Sección |
| --- | --- | --- | --- |
| Las palabras de la gestión de un equipo («sprint», «scrum», «product owner») en Spec Kit | Los archivos `.md` de `v1.4.9`, menos `tests/` (EJ-N14.1) | Esa versión y esos archivos. En el catálogo de la comunidad, «sprint» y «scrum» sí están | [T-N14.1.1](#t-n14-1-1) |
| Una frase que prescriba qué unidad recibe cada persona | Tres cadenas, en esos mismos archivos | Estrecha | [T-N14.1.2](#t-n14-1-2) |
| Otra fuente sobre SDD dentro de Scrum | Dos consultas web; dos páginas abiertas, y una sola sobre el tema | Estrecha, y ya superada: el caso de arriba | [T-N14.1.3](#t-n14-1-3) |
| Que una dependencia entre issues impida cerrar o fusionar | La página de GitHub Docs sobre dependencias, entera | Esa página | [T-N14.2.2](#t-n14-2-2) |
| Un método con nombre para llevar los issues | Seis consultas en GitHub Docs; cinco páginas enteras | Sólo GitHub Docs, en inglés | [T-N14.2.4](#t-n14-2-4) |
| Un relevamiento con usuarios hecho con Spec Kit | Cuatro consultas web; dos palabras en el repositorio | Corta; sin buscadores académicos | [T-N14.3.1](#t-n14-3-1) |
| Quién escribe y quién valida la spec, en Spec Kit | El núcleo y la documentación de `v1.4.9` | No se buscó en las extensiones ni fuera del repositorio | [T-N14.3.4](#t-n14-3-4) |
| Quién decide que un pedido entra, sin Scrum | Seis frases en el repositorio; cuatro consultas web | Corta; ninguna página leída de ese tipo de equipo | [T-N14.4.1](#t-n14-4-1) |
| Quien prescriba «una spec, un issue, un dueño» | Tres frases en Spec Kit; una consulta web, con cinco resultados sin abrir; cuatro consultas en GitHub Docs | Estrecha | [T-N14.5.1](#t-n14-5-1) |
| Un comando oficial que cree un issue por spec | Los comandos del núcleo y de las siete extensiones incluidas de `v1.4.9` | Esa versión. Lo más cercano es `project`, una extensión de la comunidad: según su descripción, crea un issue padre por funcionalidad. Va `verified: false`, y su código no se leyó | [T-N14.5.2](#t-n14-5-2); la extensión, en [T-N14.5.1](#t-n14-5-1) y [T-N14.5.3](#t-n14-5-3) |
| Que `taskstoissues` cuelgue los issues de un issue padre, o los asigne a una persona | Los tres archivos de la extensión `github` que definen el comando, enteros, en `v1.4.9` | Esos archivos. El comando no se corrió: pide un repositorio en GitHub | [T-N14.5.3](#t-n14-5-3) |
| El aviso de GitHub Docs que dice qué plan hace falta, fuera del ruleset y de `CODEOWNERS` | Las páginas leídas de GitHub Docs: las de Projects, los estados y los sub-issues; y las del PR, su plantilla y la palabra de cierre | Esas páginas. No es una afirmación sobre los precios de GitHub | [T-N14.2.3](#t-n14-2-3) y [T-N14.6.4](#t-n14-6-4) |
| Un máximo de líneas o de archivos por PR, en GitHub Docs | Dos consultas, los ocho primeros resultados de cada una | Sólo GitHub Docs, en inglés | [T-N14.6.1](#t-n14-6-1) |
| Una lista de qué mirar en diseño, pruebas o legibilidad, en GitHub Docs | Dos consultas, los ocho primeros resultados de cada una | Sólo GitHub Docs, en inglés | [T-N14.6.3](#t-n14-6-3) |
| Un estudio controlado de equipos con SDD | arXiv, en cualquier campo; Crossref, por título; OpenAlex, por título y, con un segundo ángulo, por título o resumen | En inglés, con la frase y una variante; DBLP no respondió; sin Google Scholar ni las bibliotecas de ACM e IEEE | Esta |

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E7 | El equipo sabe qué partes de su forma de trabajar tienen respaldo, cuáles son convención y cuáles nadie midió; y escribe sus propias ausencias con su búsqueda | C1: ver el párrafo de abajo. Lo demás no cambia |
| E1 a E6 | No aplica: el tema trata lo que no se sabe sobre cómo trabaja un equipo, no una función del sistema | — |

En C1, lo que no se sabe es de la línea C. Las piezas de GitHub se usan igual en la línea B, y de ellas esta sección trae sólo lo que espera a la publicación y lo que está en vista previa. La línea C, en equipo, es reciente: Spec Kit se publicó en septiembre de 2025 ([T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1)), y lo que se leyó sobre SDD en equipos es de 2025 y 2026. Que la lista de lo que no se sabe sea larga por eso es una inferencia de esta guía (Inf.).

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio corrido. Una ausencia de este tipo se muestra con su búsqueda, y las búsquedas están descritas en la parte 2 y en la sección de cada una.

**EJ-N14.1 (ver [T-N14.1.1](#t-n14-1-1)).** De ese ejemplo, esta sección usa una sola cosa: es el modelo de una ausencia medida. Tiene una versión fija, un alcance, una lista de términos, un término de control que da más de cero, y la lectura de cada línea encontrada. Las ausencias de la web no llegan a eso: no se puede fijar la versión de un buscador ni repetir la consulta y esperar los mismos resultados. Por eso llevan la fecha, y por eso casi todas dicen «estrecha».

**El caso del texto sobre Scrum,** en la parte 2, no es ILUSTRATIVO: es lo que pasó al escribir este capítulo, y su búsqueda quedó registrada.

#### 5. Preguntas guía

- Tu compañero escribe en el README: «No hay estudios sobre SDD en equipos». Reescribí la frase para que se pueda comprobar. *Pista: las cuatro cosas que lleva una ausencia, en el segundo bloque de la parte 2, y la primera de las tres ausencias.*
- De la tabla «Las ausencias de la guía, juntas», elegí la que te parezca más estrecha y decí qué búsqueda harías para ensancharla. *Pista: la columna «Hasta dónde alcanza».*
- ¿En qué se diferencia «SIN VERIFICAR» de «en las fuentes leídas no aparece»? Dá un ejemplo de cada una. *Pista: la tabla de las cuatro clases y el segundo «qué no es» del segundo bloque.*
- Apareció un texto que trata SDD y Scrum. ¿Por qué la hipótesis de [T-N14.1.3](#t-n14-1-3) no cambia de estado? *Pista: el final de «Un caso de esta guía».*
- Tu equipo adoptó la convención y le fue bien durante un mes. ¿Qué podés afirmar, y qué clase de fuente serías? *Pista: la tabla de clases de [T-N14.7.1](#t-n14-7-1) y la fila de Asana.*
- ¿Cuándo no aplica? Cuando la pregunta se contesta abriendo un archivo: si querés saber si Spec Kit trae un comando, se lista la carpeta y se dice la versión. Y cuando lo que falta es una decisión del equipo: eso no se busca, se escribe.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «No hay estudios controlados de equipos con SDD» | «En arXiv, Crossref y OpenAlex, buscando "spec-driven development" el 9/12/2026 (en arXiv, en cualquier campo; en Crossref y OpenAlex, por título, y en OpenAlex también por resumen, junto con las palabras de control y de equipo), no aparece un estudio de equipos de personas con grupo de control. No se consultaron Google Scholar ni las bibliotecas de ACM e IEEE» |
| «Nadie relevó requerimientos con Spec Kit» | «Con cuatro consultas web y dos palabras en el repositorio, no apareció un caso contado por quien lo hizo. La búsqueda fue corta» |
| «GitHub no dice cuánto debe medir un PR» | «En las páginas leídas de GitHub Docs no aparece un máximo; se miraron los ocho primeros resultados de dos consultas» |
| «La convención funciona: está armada con piezas oficiales» | «Cada pieza es oficial; el conjunto es una convención de la guía, y no se probó con un equipo» |

**Antipatrones.**
- **Pasar de «no aparece» a «no existe».** El caso del texto sobre Scrum muestra lo que cuesta.
- **Callar la búsqueda fallida.** Un catálogo que no respondió se nombra: es parte de lo que quedó afuera.
- **Contar títulos como lecturas.** Diecisiete títulos leídos son diecisiete títulos: entre los de arXiv estaba el estudio de las 18 parejas de estudiantes, y su título no lo decía.
- **Usar la ausencia como argumento.** Que no haya un estudio no prueba que algo ande ni que no ande.
- **Mezclar las clases.** Lo que no se corrió va SIN VERIFICAR, y si pide GitHub, dice además que se comprueba al capturar EJ-N14.7; lo que no se encontró va como «no aparece».

**Puntos clave.**
- Tres preguntas siguen sin respuesta en lo leído: un estudio controlado de equipos, un relevamiento con usuarios hecho con Spec Kit, y quién decide que un pedido entra en un equipo de producto sin Scrum.
- Una ausencia se escribe con dónde, con qué palabras, qué se abrió y qué quedó afuera.
- «No aparece» habla de una búsqueda; «no existe», de todo lo publicado. La guía ya tuvo un caso en que la diferencia importó.
- Aparte de las ausencias, hay cosas sin correr, cosas que esperan a la publicación y cosas en vista previa.
- La convención de reparto no se probó con un equipo. Quien la adopta, la prueba.

#### 7. Anexo

**La ficha de una ausencia.** No tiene archivo propio. Para una ausencia medida sobre un repositorio vale la lista de [T-N14.1.1](#t-n14-1-1). Esta es la de una búsqueda en la web o en un catálogo, llena con el estudio controlado de equipos.

| Campo | Pregunta que lo completa | El estudio controlado de equipos |
| --- | --- | --- |
| Qué se buscó | ¿Qué tendría que existir, dicho en una frase? | Un estudio que compare equipos con SDD y sin SDD, con grupo de control |
| Dónde | ¿En qué buscador, catálogo o repositorio, y en qué fecha? | arXiv, Crossref y OpenAlex; 9/12/2026 |
| Con qué palabras | ¿Cuál fue la consulta, tal como se escribió? | «spec-driven development»: en arXiv, en cualquier campo; en Crossref y OpenAlex, en el título. Después, en OpenAlex, en el título o el resumen: la frase con «control group», «controlled experiment» o «randomized»; y la frase o «specification-driven development» con «team» o «teams» |
| Cuánto devolvió | ¿Cuántos resultados, y cuántos se miraron? | 17, 60 mirados y 53; con el segundo ángulo, 6 y 20 |
| Qué se abrió | ¿Títulos, resúmenes o textos enteros? | Los títulos; en OpenAlex, además, 16 resúmenes enteros, y otros 26 revisados con un script. Con el segundo ángulo, los 26 títulos y 10 resúmenes, cuatro en parte |
| Lo más cercano | ¿Qué apareció que se le parece, y qué le falta? | Una tesis de antes y después y un estudio de caso de un equipo de estudiantes con Spec Kit, sin control; un experimento con control sobre pedidos sueltos, y otro con control y sin personas |
| Qué falló | ¿Algún lugar no respondió? | DBLP, dos veces |
| Qué quedó afuera | ¿Qué no se consultó? | Google Scholar, las bibliotecas de ACM y de IEEE, lo de pago, otros idiomas, y los estudios que no usan esas palabras en el título ni en el resumen |
| La frase | ¿Cómo queda escrita? | «En (…) no aparece» |

**Lista de verificación.**
- [ ] La frase dice «no aparece», con el lugar entre paréntesis.
- [ ] Están las consultas, como se escribieron, y la fecha.
- [ ] Dice cuántos resultados se miraron y qué se abrió de ellos.
- [ ] Nombra lo que falló y lo que no se consultó.
- [ ] Si la búsqueda fue estrecha, lo dice.
- [ ] Lo más cercano que apareció está nombrado, con lo que le falta.

**Fuentes.** Las de [T-N14.7.1](#t-n14-7-1). Además:
- H. Tanaka y otros, «Practical Implementation Report on Introducing Spec-Driven Development Using AI Agents in Software Development PBL», arXiv 2608.30572, 31/8/2026 (*preprint*; un curso universitario; sólo el resumen): `https://arxiv.org/abs/2608.30572`.
- J. Diaz, J. Gayoso, A. Cimminio y J. Perez, «Spec-Driven Development for Agentic Software Engineering: Harnessing Human-Agent Teamwork», arXiv 2609.00252, 31/8/2026 (*preprint* conceptual; sólo el resumen): `https://arxiv.org/abs/2609.00252`.
- E. A. Arredondo Velásquez, «Evaluación de un enfoque de desarrollo de software asistido por IA basado en Spec-Driven Development (SDD) e integrado con Test-Driven Development (TDD)», tesis, Universidad Técnica Federico Santa María, 2026 (estudio de caso de un equipo, sin grupo de control; sólo el resumen): `https://doi.org/10.71959/hgpv-4v44`.
- J. Roberts, «From Scrum to Spec-Driven Development», 29/10/2026 (*preprint* autopublicado en un depósito abierto; sólo el resumen): `https://doi.org/10.5281/zenodo.24848184`.
- «Artifacts - Hacking To The Gate: Lessons from Applying Spec-Driven Development in a Hackathon», 2026 (paquete de réplica de un artículo enviado a un taller, en un depósito abierto; sólo su resumen): `https://doi.org/10.5281/zenodo.24409191`.
- S. A. A. Lacson, «Perceived Usability and Feasibility of a Specification-Driven Development Workflow Using GitHub Spec Kit in a Student Software Development Team», 8/12/2026 (artículo en un depósito abierto; estudio de caso cualitativo de un equipo, sin grupo de control; leído entero): `https://doi.org/10.5281/zenodo.24963569`.
- G. Pinto, E. R. Silva de Freitas y D. Monteiro Ribeiro, «Is This Code Mine? Student Ownership When AI Agents Write the Spec and the Code», arXiv 2611.21501, 16/11/2026 (*preprint*; leído entero): `https://arxiv.org/abs/2611.21501`.
- M. Mohammad, «Spec-driven vs. prompt-only coding agents: study package», versión 2.0, 1/12/2026 (paquete de réplica de un artículo enviado a una revista, en un depósito abierto; sólo su resumen): `https://doi.org/10.5281/zenodo.24148876`.
- Los catálogos consultados: arXiv (`https://arxiv.org`), Crossref (`https://www.crossref.org`) y OpenAlex (`https://openalex.org`).
- EJ-N14.1: `Ejemplos/08-SDD-En-Equipo/EJ-N14.1-Lo-Que-Spec-Kit-No-Trae/SALIDA.md`.
