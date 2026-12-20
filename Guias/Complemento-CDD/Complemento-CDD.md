---
doc_id: complemento-cdd
doc_type: study-guide
title: "Complemento · CDD: desarrollar con un corpus de requisitos, en contraste con SDD (Spec Kit)"
version: 0.5.0
status: borrador
origin: ai-assisted
confidence: "alta en lo que describe de CDD, escrito por quien mantiene el método; media en la comparación con SDD (Spec Kit) y con SDD ágil (variante), que resume las guías 5 y 8 de este repositorio; el ejemplo vial es ilustrativo, no del sistema del caso"
owner: "<responsable del repo de guías>"
last_review: 2026-12-20
audience: [estudiante de programación que consulta otra manera de especificar con agentes para compararla con SDD (Spec Kit); consulta opcional, fuera de la ruta obligatoria]
prerequisites: ["Guía 5, «SDD (Spec Kit)»: qué son spec.md, plan.md y tasks.md (T-N8.2.2, T-N8.3.1 y T-N8.3.2)", "Guía 8, «SDD en equipo», para la parte de equipo (U-N14.1)"]
traces: [U-N15.1, U-N15.2, U-N15.3,
         T-N15.1.1, T-N15.1.2, T-N15.1.3,
         T-N15.2.1, T-N15.2.2,
         T-N15.3.1, T-N15.3.2, T-N15.3.3, T-N15.3.4]
related: [Guias/05-Desarrollo-Con-SDD/, Guias/08-SDD-En-Equipo/]
laminas: [LG-05E (pizarra «C · SDD (Spec Kit)» de la guía 5), LG-05 (lámina complementaria de la guía 5, «Variante: SDD ágil»)]
guia: complemento-cdd
nucleos: [N15]
---

# Complemento · CDD: desarrollar con un corpus de requisitos, en contraste con SDD (Spec Kit)

<a id="indice"></a>
## Índice

- [U-N15.1 Qué es CDD y qué problema ataca](#u-n15-1)
  - [T-N15.1.1 Para qué sirve este complemento](#t-n15-1-1)
  - [T-N15.1.2 Tres nombres que conviene no mezclar](#t-n15-1-2)
  - [T-N15.1.3 El problema que ataca CDD](#t-n15-1-3)
- [U-N15.2 Cómo trabaja CDD](#u-n15-2)
  - [T-N15.2.1 Las palabras de CDD](#t-n15-2-1)
  - [T-N15.2.2 El ciclo, paso a paso](#t-n15-2-2)
- [U-N15.3 Un mismo pedido, cuatro maneras](#u-n15-3)
  - [T-N15.3.1 Un mismo pedido, cuatro maneras](#t-n15-3-1)
  - [T-N15.3.2 La tabla comparativa](#t-n15-3-2)
  - [T-N15.3.3 Preguntas para conversar](#t-n15-3-3)
  - [T-N15.3.4 Lo que este complemento no cubre](#t-n15-3-4)

<a id="u-n15-1"></a>
## U-N15.1 Qué es CDD y qué problema ataca

Marca PPS: opcional (complemento de consulta, fuera de la ruta obligatoria)

> **Complemento opcional.** No es parte de la ruta obligatoria de la pasantía: el núcleo sigue siendo SDD (Spec Kit), en las guías 5 ([U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0)) y 8 ([U-N14.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1)). Este documento muestra otra manera de especificar con agentes, para comparar y conversar en grupo. Se lee solo: no hace falta ningún otro material.

**Temas.** [T-N15.1.1 Para qué sirve este complemento](#t-n15-1-1) · [T-N15.1.2 Tres nombres que conviene no mezclar](#t-n15-1-2) · [T-N15.1.3 El problema que ataca CDD](#t-n15-1-3)

<a id="t-n15-1-1"></a>
### T-N15.1.1 Para qué sirve este complemento

Marca PPS: opcional

La guía 5 enseña a especificar una funcionalidad con un agente usando Spec Kit: una carpeta por funcionalidad, con su `spec.md` ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)), su `plan.md` ([T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1)) y su `tasks.md` ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)). Este complemento presenta **CDD**, una manera de trabajar que también especifica antes de programar y también usa agentes, pero que organiza la especificación de otra forma.

El objetivo es el contraste. Al ver el mismo pedido especificado de cuatro maneras ([T-N15.3.1](#t-n15-3-1)) y la tabla que las compara ([T-N15.3.2](#t-n15-3-2)), se entiende mejor qué decide cada enfoque y qué deja para después.

<a id="t-n15-1-2"></a>
### T-N15.1.2 Tres nombres que conviene no mezclar

Marca PPS: opcional

En estas guías «SDD» puede querer decir cosas distintas. Para no confundirlas:

| Nombre | Qué es | Dónde se ve |
|---|---|---|
| **SDD (Spec Kit)** | El desarrollo guiado por especificaciones como lo propone Spec Kit, la herramienta que creó y mantiene GitHub. Parte de una funcionalidad y la lleva de la spec al plan y a las tareas. | Guía 5, [T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1); pizarra «C · SDD (Spec Kit)» ([LG-05E](../05-Desarrollo-Con-SDD/LG-05E-pantalla.png)) |
| **SDD ágil** | La variante que diseñó el dueño de producto del caso (*product owner*, en Scrum): un orquestador reparte el pedido entre especialistas, y cada uno escribe en la carpeta de su disciplina (necesidades, especificación funcional, experiencia de usuario). Se llama así porque los agentes que intervienen trabajan con métodos ágiles (Scrum, backlog y sprints), aunque el flujo arma la especificación entera antes de codificar; no quiere decir que Spec Kit no sea ágil. | Guía 5, [T-N8.0.6](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-6); lámina complementaria «Variante: SDD ágil» ([LG-05](../05-Desarrollo-Con-SDD/LG-05-pantalla.png)) |
| **CDD** | La evolución de esa variante, hecha por el mismo equipo. Es el tema de este complemento. | Este documento |

Ninguno de los tres es una norma: son métodos. «SDD (Spec Kit)» es la referencia de la industria que usan las guías.

<a id="t-n15-1-3"></a>
### T-N15.1.3 El problema que ataca CDD

Marca PPS: opcional

CDD quiere decir **desarrollo guiado por corpus** (*Corpus-Driven Development*). Integra el flujo de diseño de Scrum, del problema al backlog del sprint, con el desarrollo guiado por especificaciones. Su lema: **«el corpus gobierna, la parcela ejecuta»**.

Parte de una observación: cuando la especificación se escribe por funcionalidad, cada funcionalidad nueva deja su propia carpeta. Con el tiempo, para saber qué rige hoy sobre un tema hay que leer varias carpetas y reconstruir cuál pisa a cuál. CDD responde con tres decisiones:

1. **Una sola fuente de lo que rige.** Todo lo especificado vive en un mismo lugar, el **corpus**, una pieza por archivo, cada una con su versión: del problema a la visión, el objetivo del producto, las épicas, las historias y las reglas. Lo que rige sobre un tema es la última versión de sus requisitos, no la suma de carpetas.
2. **El cambio entra por un recorte.** El trabajo se hace en **parcelas**: cada parcela declara qué requisitos lee y cuáles modifica, sube sus versiones y deja su evidencia.
3. **Quién decide, escrito.** Cada decisión se clasifica según cuánto cuesta deshacerla ([T-N15.2.1](#t-n15-2-1)). Las de valor o sin retorno (K3) las toma sólo una persona, con su palabra fechada; las demás, el agente o una mesa, según la clase.

Además, CDD empieza antes que el código: tiene una **fase previa** que releva el problema con el cliente y lo deja escrito y aprobado antes de sembrar el corpus.

<a id="u-n15-2"></a>
## U-N15.2 Cómo trabaja CDD

Marca PPS: opcional (complemento de consulta, fuera de la ruta obligatoria)

**Temas.** [T-N15.2.1 Las palabras de CDD](#t-n15-2-1) · [T-N15.2.2 El ciclo, paso a paso](#t-n15-2-2)

<a id="t-n15-2-1"></a>
### T-N15.2.1 Las palabras de CDD

Marca PPS: opcional

Algunas palabras vienen de Scrum o de la ingeniería de requisitos y las usan todos los métodos:

- **Sprint:** un período fijo de trabajo, de una a cuatro semanas, al final del cual se muestra lo hecho. La **revisión del sprint** es esa muestra.
- **Épica e historia:** una historia es una necesidad de un usuario, dicha en su lenguaje («como encargado, quiero…»); una épica agrupa varias historias de un mismo tema.
- **Objetivo del producto** (*Product Goal*): lo que el producto busca lograr en el mediano plazo.
- **Línea base:** la versión de un documento que se aprueba y se congela; un cambio después pide una revisión nueva.
- **Matriz de trazabilidad:** una tabla que une cada requisito con su caso de uso y su caso de prueba.
- **Pruebas primero:** se escribe la prueba que falla antes que el código que la hace pasar.

Las propias de CDD:

| Palabra | Qué quiere decir |
|---|---|
| **Corpus** | Todo lo especificado del producto, una pieza por archivo, con versión: la visión, el objetivo del producto, las épicas, las historias, las reglas y las entidades. Es lo que rige. |
| **Requisito** | Una pieza del corpus con un identificador por tipo: épica, historia, regla, entidad o catálogo. Tiene criterios de aceptación, la prueba que lo verifica, las rutas del código que lo implementan y la fuente de donde salió. |
| **Fuente citada** | La frase del cliente de la que nace un requisito, citada tal cual, con su ubicación. Permite volver del requisito al pedido. |
| **Visión** | La pieza del corpus que dice para qué es el producto. La aprueba una persona antes de escribir los requisitos. |
| **Parcela** | Un recorte del corpus que cabe en un sprint: de una a varias historias de una sola épica. Declara qué lee y qué modifica, y se ejecuta con pruebas primero. |
| **Ola** | Un grupo de parcelas de un mismo sprint que son independientes entre sí y pueden avanzar a la vez. |
| **Compuerta** | Un control automático que bloquea si algo no cumple: un requisito sin prueba, una versión que no subió, una evidencia que falta. |
| **Decisión K0 a K3** | La clase de una decisión según su reversibilidad. **K0**, operativa: reversible y sin cambiar el valor; la toma el agente que ejecuta. **K1**, táctica: reversible, cambia el valor dentro de lo aprobado; la toma una mesa o un revisor distinto de quien produjo, y la persona dueña del producto puede vetarla. **K2**, técnica irreversible (un esquema, un contrato, una dependencia): mesa más un registro de decisión de arquitectura, y la persona las aprueba en lote, hasta cinco, en la revisión del sprint. **K3**, de valor o sin retorno (por ejemplo: la visión, el objetivo del producto, el alcance, la maqueta, publicar, borrar datos o cambiar el método): sólo una persona. |
| **Mesa** | Un grupo de agentes con papeles distintos (autor, revisor, refutador) que decide o revisa algo que no le toca a quien lo produjo. |
| **Lazo** | El registro de una duda o un pedido que surge mientras se ejecuta. Puede ser una aclaración, un requerimiento nuevo, un cambio o una deuda. No se escribe código para él hasta que quede especificado en el corpus. |
| **Maqueta** | Las pantallas navegables, con datos de ejemplo, que ve el cliente antes de programar. Su aprobación es K3. |

<a id="t-n15-2-2"></a>
### T-N15.2.2 El ciclo, paso a paso

Marca PPS: opcional

1. **Fase previa.** Se releva el problema: conversaciones con el cliente, un inventario de fuentes y un **planteo**, que es la idea escrita con sus actores, su alcance y sus preguntas abiertas. De ahí sale un documento normalizado que la persona aprueba. Lo que no está claro queda como pregunta abierta con su dueño, no como supuesto.
2. **Sembrar el corpus.** Con lo aprobado se escriben la visión y los requisitos, cada uno con su fuente citada. Si el producto tiene interfaz, se arma la maqueta y la persona la valida.
3. **Planificar.** Se arma el sprint: qué parcelas entran y en qué olas.
4. **Ejecutar una parcela.** La parcela declara `lee:` y `modifica:`. Se escribe primero la prueba que falla, después el código, y se sube la versión de cada requisito que cambió. Las compuertas controlan que todo cierre: prueba por requisito, código dentro de las rutas declaradas, versiones al día.
5. **Cerrar la parcela.** Un auditor distinto de quien la ejecutó intenta refutar el cierre. Lo que queda abierto se declara como pendiente, con su registro.
6. **Realimentar.** Si al ejecutar surge una duda, un pedido nuevo, un cambio o una deuda, se abre un registro del lazo: primero se especifica en el corpus y recién después se toca el código.

<a id="u-n15-3"></a>
## U-N15.3 Un mismo pedido, cuatro maneras

Marca PPS: opcional (complemento de consulta, fuera de la ruta obligatoria)

**Temas.** [T-N15.3.1 Un mismo pedido, cuatro maneras](#t-n15-3-1) · [T-N15.3.2 La tabla comparativa](#t-n15-3-2) · [T-N15.3.3 Preguntas para conversar](#t-n15-3-3) · [T-N15.3.4 Lo que este complemento no cubre](#t-n15-3-4)

<a id="t-n15-3-1"></a>
### T-N15.3.1 Un mismo pedido, cuatro maneras

Marca PPS: opcional

Un pedido ilustrativo del dominio vial, que no es del sistema del caso:

> «Cuando dos cuadrillas pasan por el mismo tramo, el mismo bache queda cargado dos veces.»

El requisito que se desprende: *no registrar dos veces el mismo bache de un tramo*. Tiene una ambigüedad: «el mismo bache» puede querer decir la misma progresiva (la distancia, en metros, desde el inicio del tramo) o una cercana, a pocos metros.

Los identificadores son ilustrativos. En el tradicional, RF es un requisito funcional, CU un caso de uso y CP un caso de prueba. En Spec Kit, FR es un requisito funcional (*functional requirement*). En la variante, NB es una necesidad de negocio y RN una regla de negocio. En CDD, REQ es un requisito, DEC una decisión, PAR una parcela, y `VIS@v1` quiere decir «la visión, en su versión 1».

#### Ingeniería de requisitos tradicional

Un documento de especificación de requisitos, aprobado y congelado como línea base:

```text
3.2  RF-07  El sistema deberá rechazar el registro de un bache en un tramo si ya existe
            otro a menos de N metros de la misma progresiva.
Anexo C · Matriz de trazabilidad: RF-07 ↔ CU-05 ↔ caso de prueba CP-21
```

La ambigüedad se resuelve al redactar («N metros»). Si cambia, hay una revisión nueva del documento.

#### SDD (Spec Kit)

Una carpeta por funcionalidad:

```text
specs/004-registro-de-baches/
 spec.md   FR-003  System MUST reject a pothole within [NEEDS CLARIFICATION: how many meters?]
           of an existing one on the same section.
 plan.md   ← el cómo: capas, base de datos, pantalla
 tasks.md  ← T001 entidad · T002 regla de duplicado · T003 pantalla · T004 pruebas
```

La ambigüedad queda marcada hasta que alguien la resuelve ([T-N8.2.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-3)). Si la regla cambia más adelante, se crea otra carpeta de funcionalidad, y para saber qué rige hay que leer las dos.

#### SDD ágil

Cada especialista escribe en la carpeta de su disciplina:

```text
01-Necesidades-Negocio/NB-00003-Un-Registro-Por-Bache.md
02-Especificacion-Funcional/Casos-De-Uso/CU-00005-Registrar-Bache.md
02-Especificacion-Funcional/Reglas-De-Negocio/RN-00007-Bache-Unico-Por-Tramo.md
04-UX-UI/Pantallas/Registrar-Bache.md
```

La funcionalidad queda repartida entre varias disciplinas. Si cambia, se retoca cada carpeta afectada.

#### CDD

La regla es un requisito del corpus, con su versión, su fuente y su prueba:

```text
Corpus/Requisitos/REQ-REG-Bache-Unico.md   versión 2
  Enunciado: no hay dos baches del mismo tramo a menos de 5 m de progresiva.
  Fuente: «el mismo bache queda cargado dos veces» (conversación con el cliente, línea 12)
  Criterio: bache en la progresiva 1200 + alta en la progresiva 1203 del mismo tramo → se rechaza.
  Prueba: tests/…/BacheRulesTests.cs · Rutas: src/…/Domain/Rules/BacheRules.cs
Corpus/Decisiones: DEC-04 «5 m» · clase K1 · fuente: la misma cita
Parcelas/PAR-REL-03-Registro-De-Baches: lee VIS@v1 · modifica REQ-REG-Bache-Unico@v1 → v2
```

La ambigüedad («el mismo bache») se resuelve con una decisión registrada y su cita. Si cambia, una parcela nueva sube la versión del mismo requisito, y lo que rige sigue en un solo archivo.

<a id="t-n15-3-2"></a>
### T-N15.3.2 La tabla comparativa

Marca PPS: opcional

| | Tradicional | SDD (Spec Kit) | SDD ágil | CDD |
|---|---|---|---|---|
| **Unidad de especificación** | El documento entero | La funcionalidad | El paquete del producto, por disciplina | El requisito |
| **Dónde vive la regla** | Un requisito numerado dentro del documento | Un `FR-…` dentro de `spec.md` | Una regla de negocio en su carpeta | Un requisito con versión en el corpus |
| **La ambigüedad** | Se resuelve al redactar | Se marca `[NEEDS CLARIFICATION]` hasta resolverla | La resuelve el especialista de la disciplina | Una decisión registrada, con su clase y su cita |
| **Vuelta al pedido del cliente** | Matriz de trazabilidad | En prosa, en la spec | De la necesidad al caso de uso y a la regla | La cita de la fuente en cada requisito |
| **Atado al código** | Por la matriz, a mano | Por `plan.md` y `tasks.md` | No directamente | Por las rutas declaradas en cada requisito, controladas por compuertas |
| **Si cambia** | Una revisión nueva del documento | Una carpeta de funcionalidad nueva | Se retocan varias carpetas | Una parcela que sube la versión del requisito |
| **Cómo se organiza el trabajo** | Lo elige el proyecto | `tasks.md` ([T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)) | Tareas por disciplina | Sprints y parcelas, con las decisiones K3 tomadas por una persona |
| **Quién decide qué** | El proceso del proyecto | La persona con su agente ([T-N14.5.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-1)) | Cada especialista en su disciplina | Según la clase de la decisión (K0 a K3) |

<a id="t-n15-3-3"></a>
### T-N15.3.3 Preguntas para conversar

Marca PPS: opcional

1. En el ejemplo de [T-N15.3.1](#t-n15-3-1), ¿cuál de las cuatro maneras deja más clara la respuesta a «qué rige hoy sobre baches duplicados»? ¿Y cuál es más rápida de escribir?
2. SDD (Spec Kit) marca la ambigüedad y sigue; CDD exige registrar la decisión con su cita. ¿Qué gana y qué pierde cada uno?
3. En el trabajo del caso, ¿qué decisiones serían K3, es decir, que sólo puede tomar una persona? ¿Quién sería esa persona?
4. La guía 8 trata SDD en equipo ([U-N14.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1)). ¿Qué de lo que hace CDD (corpus único, parcelas, olas) resuelve problemas de equipo, y qué agrega trabajo?

<a id="t-n15-3-4"></a>
### T-N15.3.4 Lo que este complemento no cubre

Marca PPS: opcional

- **Cómo se instala o se corre CDD.** Es un método del equipo de desarrollo, con herramientas propias que no forman parte de estas guías.
- **La práctica.** Las guías 5 y 8 son las que se practican con el caso. Este complemento es sólo para leer y comparar.
- **Una evaluación de cuál es mejor.** La tabla de [T-N15.3.2](#t-n15-3-2) compara lo que hace cada método; no lo dice.

**Fuentes.** CDD: el texto de quien mantiene el método. SDD (Spec Kit): guía 5, [T-N8.1.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-1-1) a [T-N8.4.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-2), y guía 8, [U-N14.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-1) a [U-N14.5](../08-SDD-En-Equipo/SDD-En-Equipo.md#u-n14-5). SDD ágil: guía 5, [T-N8.0.6](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-6). El pedido de los baches y sus identificadores son ilustrativos, no del sistema del caso.
