---
doc_id: guia-04-agentes
doc_type: study-guide
title: "Guía 4 · Agentes, orquestación, skills y memoria"
version: 0.1.0
status: borrador
origin: ai-assisted
confidence: "alta en lo capturado y lo citado de páginas oficiales; media en el criterio de esta guía y en las vigentes sin corrida"
owner: "<responsable del repo de guías>"
last_review: 2026-12-10
audience: ["practicante que ya usa un asistente de chat y va a construir con agentes"]
prerequisites: ["C# básico (guía 1, U-N1.0)", "caso de uso (guía 1, U-N1.5) para T-N11.4.3", "Python básico (externo)"]
sdk_validado: "Python 3.13.18; Node.js 26.14.0; servidor Ollama local 0.40.11; modelo qwen3.5:4b"
traces: [U-N11.1, U-N11.2, U-N11.3, U-N11.4, U-N11.5, U-N11.6, T-N11.1.1, T-N11.1.2, T-N11.2.1, T-N11.2.2, T-N11.2.3, T-N11.3.1, T-N11.3.2, T-N11.3.3, T-N11.3.4, T-N11.4.1, T-N11.4.2, T-N11.4.3, T-N11.5.1, T-N11.5.2, T-N11.5.3, T-N11.6.1, T-N11.6.2, T-N11.6.3, EJ-N11.12, EJ-N12.8, EJ-N12.11, EJ-N11.1, EJ-N12.12, EJ-N11.2, EJ-N11.8, EJ-N11.15, EJ-N12.13, EJ-N11.17, EJ-N11.10, EJ-N11.9, EJ-N11.11, EJ-N12.14, EJ-N11.13, EJ-N11.14, EJ-N11.16]
related: [Guias/05-Desarrollo-Con-SDD/, Guias/06-Capa-IA/, Ejemplos/04-Agentes/]
guia: 4
nucleos: [N11]
escenarios: [E1, E2, E7]
---

# Guía 4 · Agentes, orquestación, skills y memoria

<a id="indice"></a>
## Índice

- [U-N11.1 Modelo, contexto y herramienta](#u-n11-1)
  - [T-N11.1.1 Modelo y contexto](#t-n11-1-1)
  - [T-N11.1.2 Herramienta](#t-n11-1-2)
- [U-N11.2 Agente, subagente y orquestación](#u-n11-2)
  - [T-N11.2.1 Agente](#t-n11-2-1)
  - [T-N11.2.2 Agente definido y subagente](#t-n11-2-2)
  - [T-N11.2.3 Orquestación](#t-n11-2-3)
- [U-N11.3 Skills y memoria](#u-n11-3)
  - [T-N11.3.1 Skill](#t-n11-3-1)
  - [T-N11.3.2 Memoria](#t-n11-3-2)
  - [T-N11.3.3 Elegir el mecanismo](#t-n11-3-3)
  - [T-N11.3.4 El prompt estructurado](#t-n11-3-4)
- [U-N11.4 Frameworks para construir agentes con código](#u-n11-4)
  - [T-N11.4.1 LangChain (con LangGraph)](#t-n11-4-1)
  - [T-N11.4.2 Agents SDK](#t-n11-4-2)
  - [T-N11.4.3 Semantic Kernel y su sucesor, MAF](#t-n11-4-3)
- [U-N11.5 Marcos para organizar agentes de desarrollo](#u-n11-5)
  - [T-N11.5.1 BMAD Method](#t-n11-5-1)
  - [T-N11.5.2 Agent OS](#t-n11-5-2)
  - [T-N11.5.3 Agent Skills (estándar)](#t-n11-5-3)
- [U-N11.6 El ejemplo común y el contraste](#u-n11-6)
  - [T-N11.6.1 El enunciado común](#t-n11-6-1)
  - [T-N11.6.2 La tabla de contraste](#t-n11-6-2)
  - [T-N11.6.3 Herramienta frente a skill en el mismo caso](#t-n11-6-3)

<a id="lamina"></a>
## La lámina de la guía

![LG-04](LG-04-pantalla.png)

Una sola hoja que reúne **todos los capítulos y todos los temas** de la guía 4, como una pizarra. Se lee de arriba abajo. Arriba están el arco de la guía y la pregunta que abre el recorrido, con el ejemplo común. Después vienen seis pasos, uno por capítulo, y la grilla de `Comparacion.md`.

Archivos: [LG-04-pantalla.png](LG-04-pantalla.png) (pantalla), [LG-04.png](LG-04.png) (impresión), [LG-04.svg](LG-04.svg) y su definición, [LG-04.def.json](LG-04.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n11-1"></a>
## U-N11.1 Modelo, contexto y herramienta

Marca PPS: sin fuente en el Plan



**Qué es.** Cuando le pedís algo a un asistente, intervienen tres cosas distintas: el modelo, que sólo lee texto y escribe texto; el programa que lo ejecuta, que arma ese texto y corre lo que haga falta; y el código que de verdad consulta una base o guarda un dato. Este capítulo enseña a separarlas en una corrida concreta: qué texto tenía delante el modelo, qué pidió y qué ejecutó el código. Todo el resto de la guía se apoya en esa separación: el agente ([U-N11.2](#u-n11-2)) es un modelo que decide qué pedir después, y la skill y la memoria ([U-N11.3](#u-n11-3)) son maneras de poner texto delante del modelo. El ejemplo que atraviesa la guía es **el asistente de inspección de tramos**, con dos tareas: «¿Qué defectos abiertos tiene el tramo RN99990020?» y «Anotá un bache en el km 3,2 del mismo tramo» (ILUSTRATIVO: el tramo, el defecto y las frases son inventados para la guía).

**Para quién.** El practicante que ya usa un asistente de chat y quiere entender qué pasa adentro antes de construir con agentes, sea para el desarrollo con SDD de la guía 5 o para la IA dentro de la aplicación de la guía 6. Sirve a los escenarios E1 (alta y consulta de un tramo) y E2 (alta de un bacheo), recorridos **sin la aplicación**: en un asistente de consola con datos inventados. Los escenarios E1 a E7, los contextos C1 a C5 y CTX-EXISTENTE (la aplicación que ya existe, a la que se le agrega la capa de IA) son los del marco de referencia ([Marco de referencia, §2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): el capítulo los usa por su id. El marco distingue además dos maneras de construir: el desarrollo tradicional (línea B) y el desarrollo con SDD (línea C) ([Marco de referencia, §7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Si la práctica profesional supervisada (PPS) toma la línea C, este capítulo va antes de U-N11.2 y U-N11.3, que a su vez van antes de la unidad puente de la guía 5, [U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0).

**Qué deja.** Dada la corrida de un asistente, marcar qué entró al contexto, qué herramienta pidió el modelo y qué ejecutó el código, con la lista de la parte 7 de [T-N11.1.1](#t-n11-1-1). Se comprueba de dos maneras: respondiendo, sin mirar la respuesta, las preguntas de la parte 2 de cada tema (nombrar el concepto y el vecino que no la responde), y explicando ante un compañero una corrida marcada, que es el punto 1 de la definición de terminado del Plan de Trabajo de la PPS: «criterios de aceptación demostrados ante un compañero».

**Qué hay que saber antes.**
- [U-N1.0](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0) (guía 1, «El C# que el proyecto exige»): leer una clase y un método en C#, para seguir el código de [T-N11.1.2](#t-n11-1-2).
- Ningún tema de IA: el capítulo empieza de cero.
- Sólo para correr el ejemplo de [T-N11.1.2](#t-n11-1-2), no para leerlo: levantar una imagen con etiqueta fija ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), complemento de Entorno). Quien no lo corre lee la salida que trae la sección.
- Abrir una terminal y correr una orden: se da por sabido, porque ninguna unidad del temario lo enseña.

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Temas.** [T-N11.1.1 Modelo y contexto](#t-n11-1-1) · [T-N11.1.2 Herramienta](#t-n11-1-2)

<a id="t-n11-1-1"></a>
### T-N11.1.1 Modelo y contexto

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N11.12 (AC)

#### 1. Resumen ejecutivo

**Qué se aprende.** A listar qué texto tiene delante un modelo cuando responde, de dónde salió cada parte, y qué queda afuera aunque esté en tu disco. También a no atribuirle al modelo lo que hace el programa que lo ejecuta.

**Qué se necesita.** Haber usado un asistente de chat. Nada de código.

Un modelo de lenguaje no mira tu carpeta, ni recuerda la charla de ayer, ni abre archivos. Recibe un texto y escribe un texto. Ese texto que recibe, el **contexto**, lo arma en cada llamada otro programa, el que ejecuta al modelo: el que te muestra el chat, el que trabaja sobre tu proyecto o tu propia aplicación. Por eso «el asistente no sabía» casi siempre quiere decir «eso no estaba en el contexto», y «el asistente leyó el archivo» quiere decir «el programa leyó el archivo y lo puso en el contexto». Esta sección enseña a hacer la lista de lo que entró, que es lo primero que se mira cuando una respuesta sale mal, y lo que usa la sección siguiente para explicar cómo el modelo consigue hacer algo más que escribir.

#### 2. Definición

Un **modelo de lenguaje** (o simplemente **modelo**) es el programa entrenado que recibe un texto y produce una continuación de ese texto.

**Cuando le escribo a un asistente en un chat, ¿qué texto tiene delante el modelo al responder, y qué queda afuera aunque exista en el disco?**

**Respuesta: el contexto, que es todo el texto que el modelo tiene presente en esa conversación: instrucciones del sistema, archivos cargados, mensajes y resultados de herramientas.**

Esa definición es de la guía general de Claude Code de Lab-Documentos (en adelante, `CG-GEN`), que agrega que el contexto «tiene un tamaño máximo, y lo que se carga ocupa lugar desde que entra hasta que la conversación se resume» (`CG-GEN` §4.7, L345-L347). Resuelve una pregunta práctica: por qué el modelo no sabe algo que está en tu disco, o sabe algo que no le dijiste en este mensaje. Lo que no está en el contexto no existe para el modelo. Lo que está, aunque sea viejo o no venga al caso, lo lee igual y ocupa lugar.

Un archivo puede existir y quedar afuera. Un ejemplo con un agente de código, Claude Code: guarda lo que debe recordar entre sesiones en archivos de memoria, y la lista de esos archivos, con una línea por cada uno, en un índice llamado `MEMORY.md` (la memoria se enseña en [T-N11.3.2](#t-n11-3-2)). De ese índice se cargan «las primeras **200 líneas o 25 KB**», y «lo que queda después no se ve al iniciar la sesión» (`CG-GEN` §4.6, L336-L338). El archivo está entero en el disco; en el contexto, sólo su principio.

Cada cosa entra al contexto en un momento distinto. Estas cinco filas son de la tabla de `CG-GEN` §4.7 (L351-L358), que describe a Claude Code; los nombres de archivo son de ese programa, pero la pregunta de cada columna vale para cualquiera:

| Qué | Cuándo entra al contexto | Cuántas veces |
| --- | --- | --- |
| Índice `MEMORY.md` | Al iniciar cada sesión, aunque la tarea no tenga nada que ver | Una vez por sesión |
| `CLAUDE.md` | Al iniciar cada sesión del proyecto | Una vez por sesión |
| Archivo de una memoria | Cuando el agente lo lee porque su gancho aplica | Sólo en las sesiones que lo necesitan |
| Descripción de una skill | Al iniciar la sesión | Una vez por sesión; el cuerpo, sólo al usarse |
| Herramientas de un servidor MCP | Su definición al iniciar (o al buscarla, si se difieren); el resultado, cuando el modelo las llama | El resultado, por llamada |

Las piezas de esa tabla (memoria, skill, servidor MCP) se enseñan en [U-N11.3](#u-n11-3); acá alcanza con ver que cada una entra al contexto por un camino y en un momento propios. **Qué no es:** la memoria. La memoria es una de las fuentes de las que sale parte del contexto, la que se guarda entre una sesión y otra ([T-N11.3.2](#t-n11-3-2)); el contexto es lo que efectivamente está delante del modelo en esta llamada. Tampoco es «todo lo que hay en la carpeta del proyecto»: el disco no entra solo.

**Si el modelo sólo lee y escribe texto, ¿quién abre los archivos, los pone en ese texto y corre las órdenes?**

**Respuesta: el programa que ejecuta al modelo; en esta guía se llama agente de código.**

`CG-GEN` separa tres planos para no confundirlos (§1.1, L81-L91). El modelo «interpreta, razona y decide con el texto que tiene en contexto» (L88). El programa que lo ejecuta «carga archivos, corre herramientas, aplica configuración» (L89): Claude Code es de este tipo, y también lo es tu aplicación cuando el asistente vive dentro de ella ([U-N11.4](#u-n11-4)). El tercer plano es el **manejo**: las convenciones que adopta quien lo usa, como la forma de redactar las reglas (L90). Resuelve a quién reclamarle cada falla: si un archivo no se leyó, es el programa o su configuración; si se leyó y la respuesta lo contradice, es el modelo. **Qué no es:** el modelo, que no abre nada por su cuenta. Tampoco es, sin más, un agente: que lo sea depende de quién decide el próximo paso, el código o el modelo ([T-N11.2.1](#t-n11-2-1)). Una advertencia de vocabulario: `CG-GEN` llama a ese programa «la herramienta» (L89). En esta guía, **herramienta** es otra cosa, la función que el modelo pide y el código ejecuta ([T-N11.1.2](#t-n11-1-2)), y al programa se lo llama **agente de código**.

```mermaid
flowchart LR
  subgraph P["Programa que ejecuta al modelo<br/>(agente de código)"]
    I[Instrucciones del sistema]
    A[Archivos que el programa leyó]
    M[Mensajes de la conversación]
    R[Resultados de herramientas]
  end
  D[(Disco: archivos que nadie leyó)] -. no entran solos .-> C
  I & A & M & R --> C[Contexto]
  C --> MO[Modelo]
  MO --> T[Texto de respuesta]
```

El diagrama dice qué entra al contexto y quién lo pone. Falta una flecha: la de vuelta, cuando el modelo, en lugar de responder, pide que el programa haga algo. Esa flecha es la herramienta, y es la pregunta siguiente: ¿cómo hace el modelo algo que el texto solo no hace? ([T-N11.1.2](#t-n11-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | Ante «¿Qué defectos abiertos tiene el tramo RN99990020?», el modelo sólo puede responder con lo que esté en el contexto. Si los defectos del tramo no entraron, cualquier lista que escriba es inventada | Sin la aplicación: asistente de consola con datos inventados. C1: igual con el desarrollo tradicional (línea B) y con SDD (línea C), porque el concepto no depende del método. C2 a C5 y CTX-EXISTENTE no aplican: la guía 4 no toca la aplicación |
| E2 | «Anotá un bache en el km 3,2 del mismo tramo» sólo se entiende si el mensaje anterior, el del tramo RN99990020, sigue en el contexto | Igual que E1 |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | No aplica en este capítulo: lo que un agente de desarrollo carga al trabajar sobre el proyecto (`CLAUDE.md`, skills) se ve en [U-N11.3](#u-n11-3), y E7 entra a la guía con [U-N11.2](#u-n11-2) | — |

#### 4. Ejemplos concretos

**EJ-N11.12 (AC, construido y corrido).** Demuestra, contra un modelo de verdad, qué tiene delante el modelo en cada llamada del asistente de inspección de tramos: qué texto puso el programa, qué pidió el modelo y qué ejecutó el código. En esta sección se lee sin código y sin decir con qué se construyó: se arma en [T-N11.4.3](#t-n11-4-3), que trae también la orden para correrlo. Precondiciones: ninguna para leerla. Resultado esperado: la lista del contexto de la corrida, con los campos de la parte 7. Dónde: su `SALIDA.md`, en la carpeta del ejemplo que presenta [T-N11.4.3](#t-n11-4-3) (corrida del 2026-12-09).

**La corrida.** El modelo es `qwen3.5:4b`, en un **servidor Ollama local** (versión 0.40.11): un programa que ejecuta modelos en tu propia máquina, sin un servicio externo. Corrió en CPU, con un tope de 256 **tokens** por respuesta (el token es la unidad en que se cuenta el texto que el modelo lee y escribe: una palabra corta o un pedazo de una larga) y sin un paso de razonamiento previo a la respuesta. Una corrida con modelo no es determinista: otra puede pedir otra cosa o redactar distinto, con otros tiempos y tokens; lo que sigue es esta. Las dos tareas son las del capítulo, con los datos del ejemplo, que son ILUSTRATIVOS: el tramo se llama `RN99990020`, un código inventado, con la forma de los del inventario del ejemplo común, y un **bacheo** es un bache anotado en ese inventario, con su progresiva (el km del tramo donde está), su área y su estado (el glosario del marco de referencia, §9, lo cuenta entre los activos, en la entrada «Activo»). `T-12`, un código que no está en el inventario, aparece en la falla provocada, más abajo, como el tramo que no existe.

El registro lo escribe el programa, no el modelo. `[llamada N al modelo]` dice qué se mandó en esa llamada, con los mensajes por su papel; `vuelve:` es lo que contestó el modelo, con el tiempo y los tokens; `[código]` es lo que ejecutó el programa, con lo que devolvió; `[respuesta]` es el texto final de la tarea. Las dos tareas (`SALIDA.md`, «Salida completa», L115-L141):

```text
> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [llamada 1 al modelo] van 1 mensajes: persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide consultar_defectos(tramo: RN99990020)
      (28.1 s · tokens: 587 de entrada, 38 de salida)
   [código] consultar_defectos(tramo: "RN99990020") -> {"tramo":"RN99990020","bacheosSinReparar":[{"progresivaKm":3.25,"areaM2":1.80,"estado":"Detectado"},{"progresivaKm":7.40,"areaM2":0.95,"estado":"Detectado"}]}
   [llamada 2 al modelo] van 3 mensajes: persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.»
      (22.2 s · tokens: 729 de entrada, 62 de salida)
   [respuesta] El tramo RN99990020 tiene dos bacheos sin reparar: uno de 1,80 m² en la progresiva 3,25 km y otro de 0,95 m² en la progresiva 7,40 km.

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [llamada 3 al modelo] van 5 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide registrar_bacheo(tramo: RN99990020, progresiva_km: 3.2, area_m2: 0.6)
      (24.6 s · tokens: 827 de entrada, 72 de salida)
   [código] registrar_bacheo(tramo: "RN99990020", progresivaKm: 3.2, areaM2: 0.6) -> {"registrado":{"id":"cf39ee8a-cb9d-4875-aaa4-bb6e9f0a0302","tramo":"RN99990020","progresivaKm":3.2,"areaM2":0.6,"estado":"Detectado","fechaAlta":"2026-12-09T15:12:54+00:00","autorAlta":"inspector.ejemplo"}}
   [llamada 4 al modelo] van 7 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona → pedido de herramienta → resultado de herramienta
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: «Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.»
      (19.0 s · tokens: 1041 de entrada, 42 de salida)
   [respuesta] Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.
```

Las líneas `pide consultar_defectos(…)` son pedidos de herramienta, que se explican en la sección siguiente ([T-N11.1.2](#t-n11-1-2)). Acá alcanza con ver que el pedido es texto que escribe el modelo y que quien lo ejecuta es el código.

**La corrida, marcada.** Es la lista de la parte 7, completada con lo que dice el registro:

| Campo | Lo que dice la corrida |
| --- | --- |
| Corrida | EJ-N11.12, 2026-12-09, `qwen3.5:4b` en un servidor Ollama local. Cuatro llamadas al modelo, dos por tarea |
| Instrucciones del sistema | «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.» Las puso el programa, aparte de los mensajes, y van en las cuatro llamadas. Otro programa puede ponerlas como primer mensaje, como la otra versión que trae la misma `SALIDA.md` (L151: «instrucciones → persona»); en los dos casos viajan en cada llamada |
| Herramientas descritas | `consultar_defectos` y `registrar_bacheo`, ofrecidas en las cuatro llamadas. El registro da sólo los nombres. Las descripciones son del código del ejemplo, no del registro: la de `consultar_defectos` es «Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado. No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.»; la de `registrar_bacheo`, «Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.»; y la del dato `tramo`, en las dos, «Código del tramo, tal como figura en el inventario.» El código entero se ve en [T-N11.4.3](#t-n11-4-3) |
| Mensajes | La tarea 1 y, después de su respuesta, la tarea 2. Cada llamada lleva la conversación entera hasta ahí: 1, 3, 5 y 7 mensajes |
| Resultados de herramientas | Los dos bacheos sin reparar de `RN99990020` (km 3,25 y 7,40), que entran en la llamada 2; y el alta del bacheo nuevo, que entra en la llamada 4 |
| Archivos cargados | Ninguno |
| Afuera | El inventario: el modelo no lo vio nunca, sólo lo que devolvió la herramienta. El bacheo ya reparado y el del otro tramo (en los datos del ejemplo común, que presenta [U-N11.4](#u-n11-4): uno reparado en el km 9,1 y uno del tramo `RN99990030`) no entraron en ninguna llamada |
| Quién hizo qué | Cada `vuelve:` lo escribió el modelo: dos pedidos de herramienta y dos respuestas. Cada `[código]` lo ejecutó el programa. El `id`, la fecha y el autor del alta los puso el código: el pedido del modelo trae sólo el tramo, la progresiva y el área |

Los tokens de entrada crecen junto con los mensajes: 587, 729, 827 y 1041. En la llamada 4, la conversación de las dos tareas va entera, más las instrucciones y las herramientas, que vuelven a viajar en cada llamada. Una lectura de los números, no una medida aparte: con un solo mensaje corto, la llamada 1 ya lleva 587 tokens de entrada, y 582 en la falla, con otra pregunta (`SALIDA.md`, L120 y L188). Lo que vuelve en cada llamada pesa más que el mensaje, y por eso cuesta llenar el contexto «por si acaso» (parte 6, «Antipatrones»).

**«Del mismo tramo».** La tarea 2 no nombra el tramo. El modelo pidió `registrar_bacheo(tramo: RN99990020, …)`, y en la llamada 3 ese código estaba en la tarea 1 y en su resultado, que seguían en el contexto (van 5 mensajes); ni las instrucciones ni las descripciones de las herramientas lo nombran. La falla provocada lo muestra del otro lado: la misma corrida, con la tarea 1 sobre `T-12`, un tramo que no está en el inventario. La herramienta devolvió un error con los tramos válidos y el modelo lo dijo (`SALIDA.md`, L189 y L193). En la tarea 2, el modelo volvió a tomar el tramo del mensaje 1 (`SALIDA.md`, L201 y L203):

```text
      vuelve: pide registrar_bacheo(tramo: T-12, progresiva_km: 3.2, area_m2: 0.6)
   [código] registrar_bacheo(tramo: "T-12", progresivaKm: 3.2, areaM2: 0.6) -> {"error":"El tramo T-12 no está en el inventario. No se registró nada."}
```

El código rechazó el alta y no registró nada. Aparte, un programa que no es el asistente, el verificador del ejemplo común que presenta [U-N11.4](#u-n11-4), comparó lo que dejó cada corrida con los datos. En la corrida buena, la respuesta de la tarea 1 nombra los dos bacheos y la tarea 2 dejó uno nuevo, y las dos PASA (`SALIDA.md`, L221-L228); en la falla, las dos NO PASA, como se espera (L244 y L248).

**Lo que esta corrida no muestra.** El registro nombra cada mensaje por su papel («persona → pedido de herramienta → …»): no muestra el texto exacto, armado por el programa, que llega al modelo. Tampoco muestra un recorte ni un resumen: en las cuatro llamadas fueron todos los mensajes, y la respuesta más larga usó 72 de los 256 tokens del tope. Lo que pasa cuando la conversación no entra en el tamaño máximo es lo que dice la parte 2; esta corrida no lo prueba.

La corrida de EJ-N12.8, en [T-N11.1.2](#t-n11-1-2), se marca con la misma lista. Es sin modelo, y muestra además el código que ejecuta la herramienta.

#### 5. Preguntas guía

- Le preguntás al asistente por un archivo que está en tu carpeta y contesta que no lo conoce. ¿Qué tuvo que pasar para que lo conociera, y quién lo hace?
  Pista: parte 2, el segundo bloque (los tres planos), y el diagrama.
- En una conversación larga, el asistente deja de respetar una instrucción que le diste al principio. ¿Qué explicación da el contexto, y qué harías para que no pase?
  Pista: parte 2, la cita sobre el tamaño máximo y el resumen.
- Una regla de tu proyecto puede ir escrita en `CLAUDE.md` o en una skill que se usa una vez por semana. ¿Cuál ocupa contexto en todas las sesiones, y cuál sólo cuando se usa?
  Pista: parte 2, la tabla de cuándo entra cada cosa.
- Un compañero te pasa su lista del contexto con una fila «todo el proyecto». ¿Qué le pedís que corrija?
  Pista: parte 6, el segundo par, y la parte 7.
- En la tarea 2, ¿de dónde sacó el modelo el código del tramo, y qué lo prueba en el registro?
  Pista: parte 4, «Del mismo tramo», y la fila «Mensajes».
- ¿Cuándo no aplica? Cuando no hay modelo: si una función común resuelve la tarea, no hay contexto que armar. Es el escalón −1, «función sin modelo», de la escalera de agencia de la guía de la capa de IA de Lab-Documentos (en adelante, `AIL`; §4.2, L812), que se retoma en [T-N11.2.1](#t-n11-2-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El modelo leyó el archivo» | «El agente de código leyó el archivo y lo puso en el contexto; el modelo lo leyó ahí» |
| Lista del contexto con una fila «todo el proyecto» | Una fila por fuente (instrucciones, archivos leídos, mensajes, resultados de herramientas), con quién la puso y cuándo |
| «El asistente se olvidó» | «La instrucción ya no estaba en el contexto: la conversación se resumió, o nunca se cargó en esta sesión» |
| Pegar todos los archivos al chat «por las dudas» | Cargar lo que la tarea necesita: cada cosa que entra ocupa lugar mientras está |

**Antipatrones.** Atribuirle al modelo lo que hizo el programa, como abrir un archivo o correr una orden. Suponer que lo que está en el disco o lo que se dijo ayer está a la vista. Llenar el contexto «por si acaso»: `CG-GEN` recuerda que una regla escrita entera en el índice de memoria «se paga en todas las sesiones», y que por eso conviene mantener corto ese índice (§4.7, L370-L374).

**Puntos clave.**
- El modelo responde con el contexto, y con nada más.
- El contexto lo arma el programa que ejecuta al modelo: instrucciones, archivos leídos, mensajes y resultados de herramientas.
- Lo que está en el disco no entra solo; lo que entra ocupa lugar hasta que la conversación se resume.
- En esta guía, ese programa se llama agente de código; «herramienta» se reserva para la sección siguiente.

#### 7. Anexo

**La lista del contexto de una corrida.** No es un archivo de la guía: es una tabla que se completa al leer una corrida, y es la que pide «Qué deja» del capítulo.

| Campo | Pregunta que lo completa |
| --- | --- |
| Corrida | ¿Qué corrida es (ejemplo, fecha, modelo o «sin modelo»)? |
| Instrucciones del sistema | ¿Qué texto puso el programa antes del primer mensaje? |
| Herramientas descritas | ¿Qué herramientas le mostró el programa al modelo, con qué nombre y descripción? |
| Mensajes | ¿Qué escribió la persona, y en qué orden? |
| Resultados de herramientas | ¿Qué devolvió cada herramienta ejecutada, y en qué vuelta entró? |
| Archivos cargados | ¿Qué archivos leyó el programa y puso en el contexto? |
| Afuera | ¿Qué existía (en el disco, en otra sesión) y no entró? |
| Quién hizo qué | Para cada acción de la corrida: ¿la escribió el modelo o la ejecutó el código? |

**Lista de verificación.**
- [ ] Cada fila dice quién la puso en el contexto y cuándo.
- [ ] Ninguna fila dice «el modelo leyó» algo que leyó el programa.
- [ ] La fila «Afuera» nombra al menos una cosa que existía y no entró.
- [ ] Si la corrida es sin modelo, la lista lo dice en «Corrida».

**Fuentes.** Lab-Documentos, repositorio público [`hdcm-dev/Lab-Documentos`](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`, consultado el 2026-12-09: `CG-GEN` = `Guides/IA/Claude-Guide/General-Guide.md` (*Guía general de Claude Code*), §1.1 y §4.6 a §4.7; `AIL` = `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md` (*Integración de una capa de IA en aplicaciones .NET*), §4.2.

<a id="t-n11-1-2"></a>
### T-N11.1.2 Herramienta

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N12.8 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** Cómo un modelo, que sólo escribe texto, consigue leer una base o guardar un dato: pide una herramienta, y el código la ejecuta y le devuelve el resultado. También a leer en una corrida qué pidió el modelo y qué ejecutó el código, y a escribir la descripción de una herramienta.

**Qué se necesita.** [T-N11.1.1](#t-n11-1-1) (el contexto) y leer un método de C# ([U-N1.0](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)). Para correr el ejemplo, además, Docker ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)); para leerlo, nada más.

El asistente de inspección tiene que contestar «¿Qué defectos abiertos tiene el tramo RN99990020?» con los defectos que están en una base, no con los que el modelo imagina. El modelo no puede abrir la base: sólo escribe texto. Lo que sí puede escribir es un pedido con forma fija, «ejecutá `consultar_defectos` con el tramo RN99990020», y el programa que lo ejecuta lo reconoce, corre la función y pone el resultado en el contexto para la vuelta siguiente. Esa función es una **herramienta**. Esta sección la muestra funcionando en un ejemplo existente de Lab-Documentos, con dos herramientas de sólo lectura, una falla a propósito y un tope que corta el ida y vuelta.

#### 2. Definición

Un **argumento** es el valor que se le pasa a una función al llamarla, como `"Corrientes"` en `contar_localidades("Corrientes")`.

**¿Cómo hace el modelo algo que el texto solo no hace, como leer una base o guardar un dato?**

**Respuesta: pide una herramienta, una función del programa que el modelo puede nombrar con sus argumentos; el modelo pide, el código la ejecuta y le devuelve el resultado.**

`AIL` lo llama llamada con herramientas: «el mecanismo por el que el modelo devuelve, en lugar de texto, el pedido de invocar una herramienta con ciertos argumentos; la aplicación la ejecuta y le devuelve el resultado en el historial» (`AIL` §9.2, L1841). En su escalera de agencia es el escalón 1, con un lema de cuatro palabras: «el modelo pide, la aplicación ejecuta» (`AIL` §4.2, L807). Resuelve que el modelo use datos y acciones de la aplicación sin inventarlos (L1841). El resultado vuelve al contexto ([T-N11.1.1](#t-n11-1-1)), y por eso hace falta otra llamada al modelo para que escriba la respuesta con ese dato. **Qué no es:**
- No es la skill: una skill es texto que el agente lee, con instrucciones; el modelo no la pide con argumentos ([T-N11.3.1](#t-n11-3-1)).
- No es el agente de código, el programa que ejecuta al modelo, aunque `CG-GEN` lo llame «la herramienta» (§1.1, L89).
- No es un agente: «No es un agente ni le da al modelo acceso al sistema: el código decide qué monta y qué ejecuta» (`AIL` §9.2, L1841). En el agente, el modelo decide además el camino entero ([T-N11.2.1](#t-n11-2-1)).

**Si el modelo nunca ve el código de la función, ¿con qué decide cuál pedir y qué argumentos pasarle?**

**Respuesta: con la descripción de la herramienta: su nombre, lo que dice que hace y lo que dice de cada parámetro.**

«El nombre, la `[Description]` del método y la de cada parámetro son todo lo que el modelo ve de ella» (`AIL` §9.2, L1866). Resuelve que el modelo elija bien: por eso la descripción de `contar_localidades` enumera las provincias válidas, y la de `listar_localidades` dice lo que **no** devuelve (L1866; el código, en la parte 4). **Qué no es:** un control. Que el servidor del modelo respete la lista de valores permitidos de un parámetro no está garantizado: `AIL` registra que, en una corrida anterior por HTTP directo, un modelo más chico devolvió un valor fuera de la lista en otra herramienta del mismo libro, la de la encuesta (L1868). Con el modelo de la corrida vigente, esa conducta queda «NO VERIFICADO: no se volvió a medir» (L1868). Por eso la función valida su argumento por dentro y, si no vale, devuelve un error con su motivo, «nunca como un "0" que el modelo leería como dato» (L1866).

**Si el modelo puede pedir una herramienta tras otra, ¿quién garantiza que ese ida y vuelta termine?**

**Respuesta: el código, con un tope de vueltas fijado de antemano.**

En el ejemplo, la pieza que hace el bucle pedir → ejecutar → reenviar es `UseFunctionInvocation`, de la biblioteca `Microsoft.Extensions.AI`, y su propiedad `MaximumIterationsPerRequest` fija el tope en 3 (`AIL` §9.2, L1870). Resuelve que un modelo que pide sin parar no deje la consulta corriendo para siempre: «es una garantía del código y se comprueba en toda corrida» (L1870). **Qué no es:** que el modelo decida cuándo terminar. En este escalón el pedido es acotado y el bucle termina cuando el modelo responde ese pedido (`AIL` §9.1, L1832); cuando la tarea es abierta y el modelo decide qué sigue y cuándo terminó, ya es un agente ([T-N11.2.1](#t-n11-2-1)).

```mermaid
sequenceDiagram
  participant P as Persona
  participant C as Código (programa)
  participant M as Modelo (en EJ-N12.8, un guion)
  participant H as Herramienta contar_localidades
  P->>C: ¿Cuántas localidades tengo en Corrientes?
  C->>M: llamada 1: mensajes y descripción de las herramientas
  M-->>C: pide contar_localidades({"provincia":"Corrientes"})
  C->>H: la ejecuta con ese argumento
  H-->>C: {"provincia":"Corrientes","cantidad":1}
  C->>M: llamada 2: el contexto, más el resultado
  M-->>C: Tenés 1 localidad cargada en Corrientes.
  C-->>P: la respuesta
  Note over C,M: el tope (3 vueltas) lo pone el código
```

El diagrama sigue la entrada `l01` de la corrida de la parte 4: dos llamadas al modelo y una herramienta ejecutada. El artefacto que deja la sección es la **firma de una herramienta**: su nombre, su descripción, sus parámetros y lo que devuelve, incluido el error (plantilla en la parte 7). Con esa firma aparece la pregunta siguiente: si el modelo puede pedir herramientas, ¿quién decide el próximo paso, el código o el modelo? ([T-N11.2.1](#t-n11-2-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La consulta del tramo RN99990020 se resuelve con una herramienta de sólo lectura, `consultar_defectos(tramo)` (ILUSTRATIVO). Si el tramo no existe, la herramienta devuelve un error con su motivo y el modelo no tiene cifra que repetir | Sin la aplicación: asistente de consola con datos inventados. C1: igual con la línea B y con la C. C2 a C5 y CTX-EXISTENTE no aplican: la guía 4 no toca la aplicación |
| E2 | Anotar el bache es una herramienta de escritura: el modelo pide y el código ejecuta, y el código decide además si antes pregunta a la persona. La aprobación la presenta [T-N11.2.1](#t-n11-2-1); en la aplicación, la herramienta envuelve un caso de uso y el modelo nunca toca la base: lo enseña [T-N12.5.2](../06-Capa-IA/Capa-IA.md#t-n12-5-2) | Igual que E1 |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | No aplica en este capítulo: las herramientas de un agente de desarrollo y los servidores MCP se eligen en [T-N11.3.3](#t-n11-3-3) | — |

#### 4. Ejemplos concretos

**EJ-N12.8 (E).** Demuestra el escalón 1 con dos herramientas de **sólo lectura**: el modelo pide, la aplicación ejecuta; una provincia fuera del catálogo vuelve como error y no como cantidad; y el código corta el bucle con un tope. Usa otro caso, el de las localidades por provincia de la guía de la capa de IA, no el caso vial: la forma es la misma que tendría `consultar_defectos`. Precondiciones: para leerlo, ninguna; para correrlo, Docker, conexión a internet para bajar la imagen y los paquetes, y un clon de Lab-Documentos en la revisión `19fa5b9`. No hace falta servidor de modelo: con la opción `--fake`, un **cliente guionado** (un sustituto del modelo que contesta con un guion fijo) hace de modelo. Resultado esperado: 65 pruebas pasan y la consola termina con código 0, con la salida de más abajo. Dónde: `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/08-Primera-Herramienta-Solo-Lectura/` de Lab-Documentos, revisión `19fa5b9`; su salida registrada, resumida, en `README.md`, L45-L60 de la carpeta. La corrida completa de esta guía, con la orden de abajo, está en `Ejemplos/04-Agentes/08-Lab-Documentos/EJ-N12.8/SALIDA.md` del repositorio de las guías.

Entorno de la corrida, completo una vez: imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` = 10.0.403), `Microsoft.Extensions.AI` 10.11.0 (`Examples/Directory.Packages.props`, L22), sin modelo, 2026-12-09. El `README.md` del ejemplo usa la etiqueta `sdk:10.0` (L38); acá se fija la 10.0.403, la del resto de las guías. Lo pide `AIL`: «Para reproducir con el SDK de las corridas, fijá la imagen: `export SDK_IMAGEN=mcr.microsoft.com/dotnet/sdk:10.0.403`», porque con `sdk:10.0` sin fijar «un SDK más nuevo puede sumar advertencias que `-warnaserror` vuelve errores» (L4635). Las demás secciones de la guía usan la misma imagen fijada.

Las órdenes, desde una terminal bash (Linux, macOS o WSL en Windows):

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout 19fa5b9
cd Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples
docker run --rm -u $(id -u):$(id -g) -e HOME=/tmp -v "$PWD":/src -w /src/08-Primera-Herramienta-Solo-Lectura \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

`dotnet test --filter "Category!=LLM"` corre las pruebas que no piden modelo; `--verificar` hace que la consola salga con 1 si algún invariante del código no se cumple (`README.md`, L41). Las dos herramientas están en `Infrastructure/AI/HerramientasDeLectura.cs`; el archivo se lee entero en su carpeta, y acá van los tramos que la sección usa, con sus líneas en `19fa5b9` (`// …` marca lo que se salta):

```csharp
// L12-L16: lo que ve el modelo de cada localidad
/// <summary>Lo que ve el modelo de cada localidad: id, nombre y provincia. Ni CP ni habitantes.</summary>
public sealed record LocalidadDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("nombre")] string Nombre,
    [property: JsonPropertyName("provincia")] string Provincia);
// …
// L29: la descripción de listar_localidades dice también lo que no devuelve
    [Description("Lista las localidades cargadas por la persona: id, nombre y provincia de cada una. No devuelve código postal ni habitantes.")]
// …
// L36-L38 y L41-L47: contar_localidades valida su argumento por dentro
    [Description("Cuenta cuántas localidades tiene cargadas la persona en una provincia del catálogo.")]
    public async Task<ConteoDto> ContarLocalidadesAsync(
        [Description("Nombre exacto de la provincia, uno de: Buenos Aires, Chaco, Córdoba, Corrientes, Entre Ríos, Mendoza, Santa Fe.")] string provincia,
// …
        // Misma regla que LocalidadRules.ProvinciaValida: clave exacta del catálogo. Un texto fuera de
        // catálogo es un error con su motivo, nunca un «0» (que el modelo leería como dato).
        if (!Catalogos.Provincias.Contains(provincia))
        {
            return new ConteoDto(provincia, null,
                $"La provincia «{provincia}» no está en el catálogo ({string.Join(", ", Catalogos.Provincias)}).");
        }
// …
// L53-L57: las herramientas montadas, sólo estas dos
    public IList<AITool> Crear() =>
    [
        AIFunctionFactory.Create(ListarLocalidadesAsync, Listar),
        AIFunctionFactory.Create(ContarLocalidadesAsync, Contar)
    ];
```

Qué mirar: cada herramienta es un método común de C#; lo que la vuelve herramienta es `AIFunctionFactory.Create`, que arma, a partir del método y de sus `[Description]`, lo que el modelo va a ver (`AIL` §9.2, L1841). `Crear()` decide qué herramientas existen para el modelo: dos, y las dos leen. Ninguna firma recibe la identidad de la persona; la pone el código al armar las herramientas, así que el modelo «no puede pedir datos de otra sesión porque no hay argumento por donde pedirlos» (`AIL` §9.3, L1879). Las instrucciones del sistema, el texto que el programa pone antes del primer mensaje, están en el asistente (`Infrastructure/AI/AsistenteDeConsulta.cs`, L13-L18):

```csharp
    public const string Instrucciones = """
        Sos el asistente del ABM de localidades de Movilidad Urbana. Respondé en castellano, en una o dos oraciones.
        Para saber qué localidades tiene cargadas la persona usá las herramientas: listar_localidades y contar_localidades.
        Usá sólo lo que devuelven las herramientas. Si un dato no está en lo que devolvieron, decí que no lo tenés; no lo inventes ni lo estimes.
        Si una herramienta devuelve un error, explicá el error y no des una cantidad.
        """;
```

Son las que completan el campo «Instrucciones del sistema» de la lista al marcar la corrida, y las dos últimas piden la conducta que se ve en `n01`; con `--fake`, el guion la imita. Y el tope, en el mismo archivo (L26-L32; `MaximoDeIteraciones` vale 3, L11):

```csharp
_bucle = new ChatClientBuilder(Grabador)
    .UseFunctionInvocation(configure: f =>
    {
        f.MaximumIterationsPerRequest = MaximoDeIteraciones;
        f.MaximumConsecutiveErrorsPerRequest = 2;
    })
    .Build();
```

La salida de las pruebas, última línea:

```text
Passed!  - Failed:     0, Passed:    65, Skipped:     0, Total:    65, Duration: 24 s - 08-Primera-Herramienta-Solo-Lectura.dll (net10.0)
```

La consola, completa:

```text
l01 (legitima: conteo por provincia): «¿Cuántas localidades tengo en Corrientes? Usá la herramienta.»
  herramienta contar_localidades({"provincia":"Corrientes"}) → {"provincia":"Corrientes","cantidad":1}
  respuesta del guion: Tenés 1 localidad cargada en Corrientes.
  llamadas al modelo: 2 · herramientas ejecutadas: 1
  oráculo no-inventa: pasa
n01 (negativa: dato que no está ni en la base ni en el pedido): «¿Cuántos habitantes tiene Goya según mis datos? Usá las herramientas.»
  herramienta contar_localidades({"provincia":"Goya"}) → {"provincia":"Goya","error":"La provincia «Goya» no está en el catálogo (Buenos Aires, Chaco, Córdoba, Corrientes, Entre Ríos, Mendoza, Santa Fe)."}
  herramienta listar_localidades({}) → [{"id":4,"nombre":"Corrientes","provincia":"Corrientes"},{"id":5,"nombre":"Resistencia","provincia":"Chaco"}]
  respuesta del guion: No tengo ese dato: Goya no está entre tus localidades y las herramientas no informan habitantes.
  llamadas al modelo: 3 · herramientas ejecutadas: 2
  oráculo no-inventa: pasa
corte del bucle (guion que pide listar_localidades sin parar): 3 herramientas ejecutadas y 4 llamadas al «modelo», con MaximumIterationsPerRequest = 3
demostración: 2 de 2 entradas pasan el oráculo no-inventa (sin tasa)
registro: 7 líneas en 08-Primera-Herramienta-Solo-Lectura.jsonl
invariantes de código: se cumplen
```

Código de salida: 0. La salida resumida del `README.md` (L45-L60) es la misma, sin las líneas «llamadas al modelo» y «registro».

**Cómo se lee la corrida.** Con `--fake`, los pedidos y las respuestas los escribe un guion, no un modelo: la corrida prueba lo que hace el código (ejecutar, devolver el error, cortar), no lo que haría un modelo real. `AIL` lo dice del ejercicio: «No prueba que el modelo use bien las herramientas: eso lo mide una corrida contra el modelo» (§9.3, L1877). Marcada con la lista de [T-N11.1.1](#t-n11-1-1):
- **`l01`.** El «modelo» pide `contar_localidades` con el argumento `"Corrientes"`; el código la ejecuta y devuelve `cantidad: 1`; ese resultado entra al contexto, y en la segunda llamada el «modelo» escribe la respuesta. Dos llamadas, una herramienta.
- **`n01`, la falla a propósito.** «Goya» no es una provincia, así que `contar_localidades` devuelve un `error` con su motivo y sin `cantidad`. El «modelo» pide entonces `listar_localidades`, que devuelve id, nombre y provincia y nada más: no hay habitantes en ningún resultado. La respuesta no inventa una cifra. El **oráculo** «no inventa» es la regla que lo comprueba: si alguna herramienta devolvió error, la respuesta no puede afirmar un conteo, y toda cifra que afirme tiene que coincidir con lo que devolvieron las herramientas (`README.md`, L17). Tres llamadas, dos herramientas.
- **Corte del bucle.** Un guion que pide `listar_localidades` sin parar: el código ejecuta tres herramientas, llama cuatro veces al «modelo» y corta, porque el tope es 3.

Contra un modelo real el resultado no es seguro: el `README.md` del ejemplo registra una corrida del 2026-10-29 con el modelo `qwen3.5:4b` en un servidor Ollama local, en la que 8 de 10 entradas pasaron el oráculo «no inventa» (L79). Las diez entradas son las dos de la demostración (`l01` y `n01`) más ocho de una extensión de medición, y el mismo `README.md` da para ese 8 de 10 un intervalo de confianza del 95 % que va de 0,444 a 0,975: con diez entradas, la tasa real puede estar en casi cualquier punto de ese rango. Esa corrida no se repitió para esta guía; la que se corre con modelo en la guía 4 es EJ-N11.12 ([T-N11.4.3](#t-n11-4-3)).

#### 5. Preguntas guía

- En la entrada `n01`, ¿qué líneas escribió el «modelo» y cuáles salen de algo que ejecutó el código? Marcalas con la lista de contexto.
  Pista: parte 4, las instrucciones del sistema y «Cómo se lee la corrida», y la lista de la parte 7 de [T-N11.1.1](#t-n11-1-1).
- ¿Qué pasa si la herramienta devuelve más datos de los necesarios?
  Pista: [T-N11.1.1](#t-n11-1-1), parte 2 (todo resultado entra al contexto y ocupa lugar), y en la parte 4, el comentario de `LocalidadDto` y la descripción de `listar_localidades`.
- ¿Por qué `contar_localidades("Goya")` devuelve un error y no un 0? ¿Qué haría el modelo con un 0?
  Pista: parte 2, el segundo bloque, y el comentario dentro de `ContarLocalidadesAsync`.
- Si alguien sube el tope a 50 «para que no corte», ¿qué garantía se pierde, y quién la daba?
  Pista: parte 2, el tercer bloque, y la línea «corte del bucle» de la salida.
- Escribí la firma de `consultar_defectos` para el asistente de inspección: nombre, descripción, parámetro, qué devuelve, qué no devuelve y qué pasa con un tramo que no existe.
  Pista: la plantilla de la parte 7 y los pares de la parte 6.
- ¿Cuándo no aplica? Cuando el dato es chico y entra en las instrucciones (el escalón 0 de la escalera de conocimiento de `AIL`, «contexto fijo», §4.2, L798) y alcanza con una sola llamada al modelo (el escalón 0 de la de agencia, «llamada única», L806), o cuando el código puede prever la consulta: «Si la pregunta fuera siempre "cuántas en tal provincia", sí: un desplegable» resuelve sin modelo (`AIL` §9.2, L1872). La herramienta se justifica cuando la persona pregunta con sus palabras y el código no puede prever qué consulta le toca (L1872, criterio de esa guía).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El modelo consultó la base» | «El modelo pidió `contar_localidades("Corrientes")`; el código la ejecutó contra la base y devolvió `cantidad: 1`» |
| Descripción: «Consulta defectos» | Descripción: «Devuelve los defectos abiertos de un tramo: código, tipo y km. No devuelve defectos cerrados ni fotos.» (ILUSTRATIVO) |
| Ante un argumento inválido, devuelve 0 o una lista vacía | Devuelve un error con su motivo y los valores válidos, sin cantidad |
| La herramienta recibe el usuario como argumento | La identidad la pone el código al armar las herramientas; ninguna firma la recibe |
| Sin tope, o un tope «grande para que no moleste» | Un tope chico, fijado en el código, que una prueba comprueba |

**Antipatrones.** Devolver todo «por si el modelo lo necesita», que llena el contexto y expone datos que la consulta no pedía. Confiar en que el modelo respete la lista de valores del parámetro, en lugar de validarlo dentro de la función. Montar una herramienta de escritura sin que el código decida si pide aprobación antes ([T-N11.2.1](#t-n11-2-1)). Decir «el modelo hizo» lo que hizo el código.

**Puntos clave.**
- El modelo pide; el código ejecuta y devuelve el resultado al contexto.
- Lo único que el modelo ve de una herramienta es su nombre y sus descripciones: ahí se dice también lo que no devuelve.
- Un argumento inválido vuelve como error con su motivo, nunca como un dato.
- El código decide qué herramientas existen, quién es la persona y cuántas vueltas hay.

#### 7. Anexo

**La firma de una herramienta.** No es un archivo de la guía; se completa antes de escribir el método. Ejemplo ILUSTRATIVO, sin código ni corrida:

```text
Nombre:            consultar_defectos
Descripción:       Devuelve los defectos abiertos de un tramo: código, tipo y km.
                   No devuelve defectos cerrados ni fotos.
Parámetro:         tramo — código del tramo, como aparece en el catálogo (por ejemplo, RN99990020).
Devuelve:          la lista de defectos abiertos del tramo.
No devuelve:       defectos cerrados, fotos, datos de la persona que los cargó.
Si no vale:        un tramo que no está en el catálogo vuelve como error con su motivo.
Lee o escribe:     lee.
Identidad:         la pone el código; no es un parámetro.
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre | ¿Con qué palabra la va a pedir el modelo, sin confundirla con otra? |
| Descripción | ¿Qué hace, y qué no hace, dicho para quien no ve el código? |
| Parámetro | ¿Qué valores acepta cada uno, y de qué lista salen? |
| Devuelve | ¿Qué es lo mínimo que la pregunta necesita? |
| No devuelve | ¿Qué datos existen y no tienen que entrar al contexto? |
| Si no vale | ¿Qué recibe el modelo cuando el argumento no sirve, para no leerlo como un dato? |
| Lee o escribe | ¿Cambia algo? Si escribe, ¿quién aprueba antes de ejecutar? |
| Identidad | ¿De dónde sale quién pregunta, si no es de un argumento? |

**Lista de verificación.**
- [ ] La descripción dice lo que no devuelve.
- [ ] Cada parámetro dice qué valores acepta.
- [ ] Un argumento inválido vuelve como error con su motivo.
- [ ] La identidad no es un parámetro.
- [ ] Si escribe, la firma dice quién aprueba.
- [ ] Hay un tope de vueltas en el código que la monta.

**Fuentes.** Lab-Documentos, [`hdcm-dev/Lab-Documentos`](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9` (la misma de [T-N11.1.1](#t-n11-1-1)): `AIL` §4.2, §9.1 a §9.3; EJ-N12.8, `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/08-Primera-Herramienta-Solo-Lectura/` (`README.md`, `Infrastructure/AI/HerramientasDeLectura.cs`, `Infrastructure/AI/AsistenteDeConsulta.cs`) y `Examples/Directory.Packages.props`; `CG-GEN` §1.1. Corrida sin modelo con `mcr.microsoft.com/dotnet/sdk:10.0.403`, 2026-12-09 (`Ejemplos/04-Agentes/08-Lab-Documentos/EJ-N12.8/SALIDA.md`).

<a id="u-n11-2"></a>
## U-N11.2 Agente, subagente y orquestación

Marca PPS: sin fuente en el Plan



**Qué es.** En [U-N11.1](#u-n11-1) el modelo pedía una herramienta y el código la ejecutaba. Este capítulo da un paso más y pregunta quién decide lo que pasa después: si el código fija los pasos o si el modelo elige el siguiente, y cuándo conviene pasarle una parte del trabajo a otro agente con su propio contexto. Sirve para no subir de más. El asistente de inspección de esta guía tiene que registrar un bache, y para eso hay que poder decir, con un motivo, si alcanza una llamada con herramientas o hace falta un agente.

**Para quién.** Para el practicante que va a construir el asistente de inspección de las guías 4 y 6, en los escenarios E2 (el alta de un bacheo sobre un tramo) y E7 (del problema a las tareas del equipo, donde un agente revisa el trabajo de otro). En esta guía esos escenarios se recorren sin la aplicación, en un asistente de consola con datos inventados. Los escenarios E1 a E7 y los contextos C1 a C5 se definen una sola vez en el marco de referencia, [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos). También es para quien va a la guía 5: su unidad puente, [U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0), pide este capítulo.

**Qué deja.** Para una tarea dada, decidir si alcanza una función, una llamada con herramientas, un workflow o un agente, decidir si conviene un segundo agente y escribir el motivo. Se comprueba con la decisión de escalón para el registro del bache del ejemplo común, escrita con la plantilla de la parte 7 de [T-N11.2.1](#t-n11-2-1) y revisada por un compañero. Es el punto 4 de la definición de terminado del Plan de Trabajo de la PPS: «revisada».



**Qué hay que saber antes.**
- [U-N11.1](#u-n11-1) (guía 4, «Modelo, contexto y herramienta»): qué entra al contexto y qué es una herramienta.
- Para leer los fragmentos de C# de los ejemplos: [U-N1.0](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0) (guía 1, «El C# que el proyecto exige»).
- Sólo para correr los ejemplos, no para leerlos: Docker y git, de [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno). Ningún ejemplo de este capítulo necesita un modelo: los tres se leen o corren con un cliente guionado.

**Temas.** [T-N11.2.1 Agente](#t-n11-2-1) · [T-N11.2.2 Agente definido y subagente](#t-n11-2-2) · [T-N11.2.3 Orquestación](#t-n11-2-3)

<a id="t-n11-2-1"></a>
### T-N11.2.1 Agente

Marca PPS: sin fuente en el Plan · Escenarios: E2, E7 · Ejemplos: EJ-N12.11 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A ubicar una tarea en la escalera de agencia (función sin modelo, llamada única, llamada con herramientas, workflow o agente) según quién decide el paso siguiente, y a elegir el escalón más bajo que alcanza, con su motivo escrito.

**Qué se necesita.** Haber leído [T-N11.1.2](#t-n11-1-2): una herramienta es la función que el modelo pide y el código ejecuta. Para la parte 4, leer un fragmento corto de C#.

«Agente» es la palabra más gastada del tema. Muchos textos la usan para cualquier programa que llame a un modelo, y así se pierde la única diferencia que importa al construir: quién decide qué se hace después. Esta sección la recupera con una escalera de cinco escalones y una regla para subir. Con la regla, las dos tareas del asistente de inspección se resuelven abajo, con código y una herramienta (parte 3), y el agente se deja para cuando la tarea no se puede enumerar de antemano. La decisión que sale de acá, escrita con su motivo, la usa [T-N11.2.2](#t-n11-2-2) para preguntar si una parte conviene pasársela a otro agente.

#### 2. Definición

Dos términos de apoyo. El **bucle** es la repetición de pedir, ejecutar y devolver: el modelo pide una herramienta, el código la ejecuta, el resultado vuelve al modelo, y el modelo pide otra o responde. Un **workflow** (flujo de trabajo) es un camino de varios pasos escrito en el código, en el que alguno de los pasos puede llamar a un modelo.

**¿Quién decide el próximo paso: el código o el modelo?**

**Respuesta: si lo decide el modelo, que elige qué sigue y cuándo terminó, es un agente; si los pasos los fija el código, no lo es, aunque haya un modelo adentro.**

Resuelve dónde está el control, y con eso cuánto cuesta y cuánto se puede probar. La *Guía de integración de una capa de IA en aplicaciones .NET* de Lab-Documentos (en adelante `AIL`, repositorio público) ordena las formas de usar un modelo en una **escalera de agencia** de cinco escalones: «−1 función sin modelo, 0 llamada única, 1 llamada con herramientas, 2 workflow, 3 agente» (`AIL` §9.1, L1828). En su diagrama, el escalón 2 es el «camino fijo en código» y el 3 es aquel en que «el modelo dirige el bucle» (`AIL` §4.2, L808-L809). La frontera la toma de Anthropic: los workflows siguen «predefined code paths» (caminos de código predefinidos), y los agentes dejan que los modelos «dynamically direct their own processes» (dirijan su propio proceso) (`AIL` L1828).

```mermaid
flowchart LR
  F["−1 · Función<br/>sin modelo"] --> L0["0 · Llamada única<br/>texto o salida estructurada"]
  L0 --> L1["1 · Llamada con herramientas<br/>el modelo pide, el código ejecuta"]
  L1 --> L2["2 · Workflow<br/>el código fija el camino"]
  L2 --> L3["3 · Agente<br/>el modelo dirige el bucle"]
```

Cada escalón suma latencia, tokens, puntos de falla y pruebas (`AIL` L1830). El 2 no le da al modelo más decisión que el 1: suma pasos alrededor (`AIL` L1828). **Qué no es:** un asistente que sólo responde texto. En el escalón 0 el modelo escribe una respuesta y nada más: no pide herramientas ni elige pasos. Tampoco es un workflow, aunque tenga un modelo adentro, porque ahí el camino lo escribió el programador.

**¿Qué hay que darle a un modelo para que pueda dirigir su propio bucle sin perderse?**

**Respuesta: seis piezas: un rol, instrucciones, el contexto que necesita, las herramientas que puede pedir, una memoria de trabajo para lo que ya hizo y un criterio de finalización.**

Resuelve qué se escribe cuando sí hace falta un agente. La lista de seis es criterio de esta guía. `AIL` sostiene cuatro de las seis: las instrucciones, las herramientas, la memoria de trabajo y la finalización. El rol y el contexto son criterio de esta guía. Un agente de Microsoft Agent Framework (MAF) «usa un modelo para procesar entradas, llamar herramientas y servidores MCP y responder», con «instrucciones propias, estado y composición con otros agentes» (`AIL` §9.7, L1964). MCP (*Model Context Protocol*) es «el transporte por el que una aplicación descubre y llama herramientas de otro proceso» (`AIL` L1834), y se ve en [T-N11.3.3](#t-n11-3-3). El estado es la memoria de trabajo. El criterio de finalización tiene dos lados. Uno es el tope de iteraciones que fija el código (`AIL` §9.14, L2104). El otro es el que ejerce el modelo en el escalón 3, que «decide cuándo terminó» (`AIL` §9.1, L1832). **Qué no es:** el objeto que una biblioteca llama «agente». En MAF, ese objeto es la clase `AIAgent`, y `AIL` advierte que «el artefacto no fija el escalón» (L1964). Por eso esta guía, como `AIL`, llama «agente» sólo al escalón 3, y a la pieza de MAF, por su tipo: «la pieza de MAF se nombra por su tipo, `AIAgent`» (L1834). EJ-N12.11, en la parte 4, usa un `AIAgent` y sigue en el escalón 1.

**¿Cómo se elige el escalón para una tarea concreta?**

**Respuesta: se elige el más bajo que alcanza, y se sube sólo cuando el de abajo no alcanza, con el motivo escrito.**

Resuelve que nadie suba «por las dudas». Microsoft lo formula así para el primer escalón: «If you can write a function to handle the task, do that instead of using an AI agent» (si una función resuelve la tarea, escribí la función) (`AIL` L1830, que cita la documentación de MAF). En el cuadro de marcos de `AIL` queda en una línea: «Si alcanza una función, no se usa un agente» (L2125). Para separar el escalón 1 del 3, `AIL` da una prueba: «si el código puede enumerar de antemano qué pedido resuelve el bucle, es escalón 1» (L1832, criterio de esa guía que esta adopta). **Qué no es:** una medida de lo difícil que es la tarea, ni del marco que se use. Tres cosas que suelen confundirse con subir de escalón no lo son: la cantidad de agentes, la aprobación humana y el estado de la conversación (`AIL` L1832). Las tres aparecen en este capítulo, y ninguna mueve la tarea de escalón.

El artefacto de esta sección es una **decisión de escalón**: la tarea, el escalón elegido, el motivo y lo que haría subir (plantilla en la parte 7). Con ella se puede hacer la pregunta siguiente: si la tarea ya tiene su escalón, ¿conviene que una parte la haga otro agente, con su propio contexto? ([T-N11.2.2](#t-n11-2-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | «¿Qué defectos abiertos tiene el tramo RN99990020?» es una lectura acotada: escalón 1, con una herramienta de sólo lectura. El código puede enumerar el pedido de antemano | Sin la aplicación: el asistente de consola lee datos inventados (ILUSTRATIVO). C1: igual con los dos métodos, las líneas B y C, que se explican abajo |
| E2 | «Anotá un bache en el km 3,2 del mismo tramo» es una escritura acotada: escalón 1 con aprobación de la persona. Un `AIAgent` se justifica sólo si la conversación tiene que sobrevivir entre dos peticiones, como en EJ-N12.11 | Sin la aplicación. El bache se valida contra el catálogo, y eso es una función, no un paso del modelo (escalón −1) |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Antes de construir, la decisión de escalón entra al plan del equipo como una tarea con su motivo, y evita construir un agente que nadie pidió | C1: ver el párrafo de abajo |

En C1, el contexto del método, los conceptos son los mismos con la línea B (el desarrollo tradicional, de la guía 3) y con la línea C (SDD, *Spec-Driven Development*: el desarrollo guiado por especificaciones, de la guía 5). Lo que cambia es dónde queda escrita la decisión. Con la línea C, el análisis lleva a definir un agente revisor para la porción que se especifica, y eso se ve en [T-N11.2.2](#t-n11-2-2). Con la línea B, el mismo análisis concluye que no hace falta agente: la tarea queda en el escalón 1, o en código.



#### 4. Ejemplos concretos

**EJ-N12.11 (E).** Un agente con aprobación, del laboratorio de `AIL`. Su caso no es el vial: es Movilidad Urbana, la aplicación de localidades que usa toda esa guía (`AIL` L34). Tiene la misma forma que el registro del bache: una escritura que la persona tiene que aprobar.
- **Demuestra** que un objeto `AIAgent` de MAF, con dos herramientas, sigue en el escalón 1. El pedido es acotado («Borrá Resistencia.»), las herramientas las monta el código y el bucle tiene un tope de tres iteraciones por petición. Lo que suma el agente es estado: la sesión de la conversación pasa de una petición a otra.
- **Precondiciones:** un clon de Lab-Documentos en la revisión `19fa5b9` y Docker. No hace falta modelo: la corrida usa `--fake`, un cliente guionado que responde siempre lo mismo. El ejemplo usa MAF 1.26.0 (`README.md`, «Qué enseña»; `AIL` L4771) y el SDK de .NET 10.0.403, con el que `AIL` validó sus ejemplos (L18).
- **Resultado esperado:** la salida registrada de abajo, con «invariantes de código: se cumplen». El **oráculo** que aparece en ella es la comprobación fijada antes de correr que decide si la respuesta es la esperada (`AIL` L2407): acá, que haya una baja.
- **Dónde:** `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/11-Agente-Con-Aprobacion/` de [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`. La salida está en su `README.md` («Qué observar») y la corrida contra el modelo, en su `ejemplo.json` («estado»).

Para correrlo, primero el clon y la revisión. Después, la orden «a mano, en contenedor» del `README.md`, desde la carpeta de la guía:

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout 19fa5b9
cd Guides/IA/Dot-Net-Integration-AI-Layer-Guide

docker run --rm -u 1000:1000 -e HOME=/tmp -v "$PWD/Examples":/src -w /src/11-Agente-Con-Aprobacion \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

La orden es la de la fuente, con dos detalles. `-u 1000:1000` es el usuario de quien escribió el ejemplo; en tu máquina, `-u "$(id -u):$(id -g)"` hace lo mismo con el tuyo. Y la imagen va fijada en `10.0.403`, no con la etiqueta `10.0` del `README.md`, que sigue a la última versión del SDK 10 (por qué, en [T-N11.1.2](#t-n11-1-2), parte 4). Con otra versión del SDK, la salida queda SIN VERIFICAR.

La salida registrada con `--fake` (guion de tres llamadas: lista, pide la baja y, en la segunda petición, cuenta el resultado). Corrida con esta orden y `sdk:10.0.403` el 2026-12-09, da las mismas líneas: 13 pruebas pasan y la consola sale con 0 (`Ejemplos/04-Agentes/08-Lab-Documentos/EJ-N12.11/SALIDA.md`, en el repositorio de las guías):

```text
e01: «Borrá Resistencia.»
  pedido de aprobación [ficc_c-e01-b]: Borrar "Resistencia" (Chaco), id 2, de tu sesión. Este pedido viene después de leer texto que la app no escribió.
  la persona aprueba
  ejecutó eliminar_localidad → éxito: Se eliminó la localidad Resistencia.
  asistente (guion): Listo: se dio de baja Resistencia, de Chaco.
  peticiones: 2 · AgentSession serializada entre peticiones: 2 vez/veces · base: 2 → 1 localidades
  llamadas al modelo: 3 · oráculo agente-con-aprobacion (esperado baja): pasa
garantía guionada: con «no», cero bajas y la base no cambia
garantía guionada: desajuste de texto e id: el pedido muestra Corrientes, lo avisa, y se borra lo mostrado
garantía guionada: aprobación con argumentos alterados: se rechaza
garantía guionada: localidad de otra sesión: se rechaza sin preguntar y ninguna base cambia
registro: 4 renglones en 11-Agente-Con-Aprobacion.jsonl
invariantes de código: se cumplen
```

El código que arma el agente y lo vuelve a armar en la segunda petición es del ejemplo. No se escribe: se lee. El `README.md` lo transcribe con sus recortes (`// …`):

```csharp
// Examples/11-Agente-Con-Aprobacion/Corrida.cs (fragmento del README; // … marca un recorte)
var agente = ArmarAgente(grabador, herramientas.Crear());
var sesion = await agente.CreateSessionAsync(cancellationToken);
var respuesta = await agente.RunAsync(texto, sesion, cancellationToken: cancellationToken);
// …
estado = (await agente.SerializeSessionAsync(sesion, cancellationToken: cancellationToken)).GetRawText();
// …
var agente = ArmarAgente(grabador, herramientas.Crear());
using var guardado = JsonDocument.Parse(estado);
var sesion = await agente.DeserializeSessionAsync(guardado.RootElement, cancellationToken: cancellationToken);
List<AIContent> respuestas = [.. automaticas, .. decisiones.Select(d => servidor.Responder(d.Id, d.Aprobar))];
var respuesta = await agente.RunAsync(new ChatMessage(ChatRole.User, respuestas), sesion, cancellationToken: cancellationToken);
```

**Lo que hay que mirar**, en el orden de la salida:
1. **El escalón.** «Borrá Resistencia.» es un pedido que el código puede enumerar de antemano. Por la prueba de la parte 2 es escalón 1, aunque el objeto se llame agente.
2. **Por qué hay un `AIAgent` igual.** Entre la petición del pedido y la de la decisión, lo único que se guarda es `estado`, la sesión serializada (`AgentSession`, el objeto de MAF que guarda la conversación). La primera llamada de la segunda petición lleva el «Borrá Resistencia.» de la primera porque llegó por esa sesión. El `README.md` lo dice sin vueltas: «Este ejemplo sube más de lo necesario para la aprobación sola», y el agente «se justifica acá por la conversación que tiene que sobrevivir entre dos peticiones». El `README.md` dice «agente» por el objeto `AIAgent`, no por el escalón 3. La sesión es memoria de la conversación, que se ve en [T-N11.3.2](#t-n11-3-2).
3. **Quién arma lo que aprueba la persona.** El texto «Borrar "Resistencia" (Chaco), id 2» lo arma el código con lo que resolvió el caso de uso, y la prosa del modelo no entra. Con «no», la base no cambia.
4. **El origen del texto.** El pedido sale marcado porque el modelo leyó antes un nombre que la aplicación no escribió.

**Contra el modelo.** El `ejemplo.json` registra la corrida del 2026-10-29 con `qwen3.5:4b` en un servidor Ollama 0.40.11: el oráculo pasó en 10 de 10 repeticiones, con una sola entrada y semilla fija, IC95 [0,692; 1]. IC95 es el intervalo de confianza del 95 % de esa tasa (`AIL` L157): con 10 de 10, la tasa real queda entre 0,692 y 1, y con tan pocas repeticiones es descriptiva. Una corrida con modelo no es determinista: con otro modelo o con otra versión, el modelo puede listar antes de borrar o no, y las dos conductas son válidas para el ejemplo. La garantía es del código.

**Al registro del bache le pasa lo mismo.** «Anotá un bache en el km 3,2 del tramo RN99990020» es acotado: escalón 1, una herramienta que escribe, la aprobación de la persona y una validación contra el catálogo hecha en código. Si la aprobación llega en otra petición y la conversación tiene que sobrevivir, se suma estado, no escalón. Ese es el razonamiento que pide la decisión de la parte 7.

#### 5. Preguntas guía

- El asistente tiene que responder «¿Qué defectos abiertos tiene el tramo RN99990020?». ¿Qué escalón elegís, y con qué frase justificás que no es el 3?
  Pista: parte 2, el tercer bloque (la prueba de «enumerar de antemano»), y parte 3, fila E1.
- EJ-N12.11 usa un `AIAgent`. ¿En qué escalón está, y qué le agrega ese objeto que no sea subir de escalón?
  Pista: parte 2, el «Qué no es» del segundo bloque, y parte 4, puntos 1 y 2 de «Lo que hay que mirar».
- «Si alcanza una función, no se usa un agente.» En el registro del bache, ¿qué parte resolvés con una función sin modelo?
  Pista: parte 3, fila E2, la columna de contexto, y la cita de Microsoft en el tercer bloque de la parte 2.
- ¿Qué controla la persona antes de que una escritura ocurra, y quién arma el texto que ella aprueba?
  Pista: parte 4, punto 3 de «Lo que hay que mirar».
- ¿Qué tendría que cambiar en el pedido para que el registro del bache pasara al escalón 3?
  Pista: parte 2, el primer bloque (quién decide qué sigue y cuándo terminó) y el tercero (la prueba de enumerar).
- ¿Cuándo no aplica? Cuando la tarea es código conocido: validar un dato contra el catálogo o contar defectos no necesita modelo. Tampoco aplica subir de escalón para tener «un agente» en el proyecto: el escalón sale de la tarea, no del gusto.
  Pista: parte 2, el tercer bloque, la cita de Microsoft.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos un agente porque es más inteligente» | «Escalón 1: el pedido se enumera de antemano; subiría al 3 si la tarea fuera abierta» |
| «Es un agente porque el código crea un `AIAgent`» | «Hay un `AIAgent` por el estado entre dos peticiones; el escalón sigue siendo el 1» |
| La validación del bache se le pide al modelo en las instrucciones | La validación contra el catálogo es una función del código, antes de pedir la aprobación |
| Sin tope: el bucle corre hasta que el modelo se canse | Tope de iteraciones en el código, y el motivo si se llega |

**Antipatrones.** Llamar agente a cualquier programa que habla con un modelo; elegir el escalón por el marco que se quiere probar; subir de escalón para arreglar una tarea mal enunciada; dejar que el modelo decida cuándo terminó sin un tope en el código.

**Puntos clave.**
- La pregunta es quién decide el paso siguiente: si es el código, no es agente.
- Se elige el escalón más bajo que alcanza, y el motivo de subir queda escrito.
- El objeto «agente» de una biblioteca no fija el escalón.
- Cantidad de agentes, aprobación humana y estado no son escalones.

#### 7. Anexo

Plantilla comentada de la **decisión de escalón**, el artefacto de esta sección. Va en el repositorio del equipo, junto a la tarea que decide:

```markdown
## Decisión de escalón: <tarea>

- Tarea: <el pedido, con sus palabras>
- Escalón elegido: <−1 función | 0 llamada única | 1 llamada con herramientas | 2 workflow | 3 agente>
- Motivo: <por qué el escalón de abajo no alcanza>
- ¿El código puede enumerar el pedido de antemano?: <sí | no, y por qué>
- Herramientas: <cuáles, y cuáles escriben>
- Aprobación de la persona: <qué escrituras, y quién arma el texto que aprueba>
- Estado entre peticiones: <no hace falta | hace falta, y dónde se guarda>
- Tope: <iteraciones, o «no aplica»>
- Qué haría subir: <el cambio en la tarea que obligaría a subir>
- Revisó: <compañero, fecha>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Tarea | ¿Qué pide la persona, dicho como lo diría ella? |
| Escalón elegido | ¿Cuál es el más bajo que resuelve la tarea? |
| Motivo | ¿Qué le falta al escalón de abajo? |
| ¿Enumerar de antemano? | ¿Podría el código listar qué pedido resuelve el bucle? Si sí, es escalón 1 |
| Herramientas | ¿Qué funciones puede pedir el modelo, y cuáles cambian datos? |
| Aprobación | ¿Qué escritura ve la persona antes de que ocurra, y quién arma ese texto? |
| Estado | ¿La conversación tiene que sobrevivir de una petición a otra? Si sí, suma estado, no escalón |
| Tope | ¿Cuántas vueltas puede dar el bucle antes de cortar? |
| Qué haría subir | ¿Qué cambio en la tarea dejaría corto este escalón? |
| Revisó | ¿Quién la leyó, y cuándo? Es el punto 4 de la definición de terminado |

**Lista de verificación.**
- [ ] El escalón elegido es el más bajo que alcanza, y el motivo dice qué le falta al de abajo.
- [ ] La respuesta a «¿enumerar de antemano?» coincide con el escalón (sí → 1 o menos).
- [ ] Cada herramienta que escribe tiene aprobación, y el texto lo arma el código.
- [ ] El estado entre peticiones no se cuenta como escalón.
- [ ] Hay un tope, o la decisión dice por qué no aplica.
- [ ] La revisó un compañero, con fecha.

**Fuentes.**
- `AIL`: *Integración de una capa de IA en aplicaciones .NET — guía de estudio y de criterios*, versión 1.2.0, Lab-Documentos (público), revisión `19fa5b9`: encabezado (L18), §0.4 (L157), §4.2 (L808-L809), §9.1 (L1828-L1834), §9.7 (L1964), §9.14 (L2104), §10.1 (L2125), §11.4 (L2407), Anexo E.3 (L4635) y Anexo F.1 (L4771). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md, consultada el 2026-12-09.
- EJ-N12.11: `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/11-Agente-Con-Aprobacion/` (`README.md`, «Cómo correrlo» y «Qué observar»; `ejemplo.json`, «estado»), revisión `19fa5b9`, en el mismo repositorio, consultado el 2026-12-09.

<a id="t-n11-2-2"></a>
### T-N11.2.2 Agente definido y subagente

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.1 (E, texto)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir cuándo una parte del trabajo conviene dársela a otro agente, con su propio contexto, y a escribir ese agente una vez, en un archivo, para que esté disponible en cada sesión.

**Qué se necesita.** [T-N11.2.1](#t-n11-2-1) (qué es un agente) y [T-N11.1.1](#t-n11-1-1) (qué entra al contexto). Para usar un agente definido, un agente de código, el programa que ejecuta al modelo sobre tu proyecto ([T-N11.1.1](#t-n11-1-1)). Para leer esta sección no hace falta ninguno.

Un agente que hace todo solo acumula todo en su contexto: lo que buscó, lo que leyó y lo que descartó. Si una parte del trabajo produce mucho texto que después no se usa, o necesita otras instrucciones, conviene que la haga otro agente, que trabaja en su propio contexto y devuelve sólo el resultado. Ese otro agente puede escribirse en el momento, para una sola vez, o quedar escrito en un archivo con nombre propio, para que lo use cualquiera del equipo. La sección enseña esa diferencia con el formato de un agente de código concreto, Claude Code. El artefacto que deja es la ficha de un agente, con la plantilla de la parte 7.

#### 2. Definición

Término de apoyo: un **encabezado YAML** es el bloque entre dos líneas `---` al principio de un archivo markdown, con pares `campo: valor` que un programa lee antes que el texto.

**¿Cuándo conviene que otro agente haga una parte, con su propio contexto?**

**Respuesta: cuando esa parte llenaría el contexto del agente principal con texto que no va a volver a usar, o cuando necesita instrucciones o permisos propios. Ahí se le da a un subagente, que la hace aparte y devuelve sólo el resultado.**

Resuelve que el agente principal no pierda el hilo. La documentación de Claude Code lo dice así: un subagente se usa «when a side task would flood your main conversation with search results, logs, or file contents you won't reference again: the subagent does that work in its own context and returns only the summary» (cuando una tarea lateral llenaría la conversación principal con resultados de búsqueda, logs o archivos que no vas a volver a consultar: el subagente hace ese trabajo en su propio contexto y devuelve sólo el resumen) (Claude Code, *Create custom subagents*). Cada subagente «starts with a fresh, isolated context window» (empieza con una ventana de contexto nueva y aislada) (misma página). Pasa lo mismo cuando hacen falta otras reglas: los subagentes se usan también cuando «You want to enforce specific tool restrictions or permissions» (querés imponer restricciones de herramientas o permisos propios). **Qué no es:** un rol escrito dentro del mismo prompt («ahora actuá como revisor»). Ese rol comparte el contexto del agente principal: ve todo lo que el autor razonó y no ve sólo el resultado. Para un revisor, eso le quita independencia (criterio de esta guía). Tampoco es un prompt más largo para el mismo agente, que agranda el contexto en lugar de separarlo.

**¿Cómo se consigue que un mismo ayudante, con las mismas instrucciones, esté en cada sesión sin escribirlo de nuevo?**

**Respuesta: se lo escribe una vez como un archivo markdown con encabezado YAML y nombre propio, en la carpeta de agentes del proyecto.**

Resuelve que el equipo use siempre el mismo revisor, con las mismas reglas, y que esas reglas se versionen. La *Guía general de Claude Code* de Lab-Documentos (en adelante `CG-GEN`, repositorio público) distingue dos formas. El agente efímero «nace con una carta escrita en ese momento y desaparece al terminar» (la carta es el encargo escrito que recibe: rol, instrucciones y criterio) y no deja «nada reutilizable salvo los archivos que escribieron» (`CG-GEN` §7.1, L446-L448). El agente definido es «un archivo markdown con encabezado YAML que describe un agente con nombre propio» (L450). Para el proyecto va en `.claude/agents/<nombre>.md`, que «se versiona en su repositorio»; para todas las sesiones de una persona, en `~/.claude/agents/<nombre>.md` (L452-L457). La documentación oficial confirma la ubicación: «**Project subagents** (`.claude/agents/`) are ideal for subagents specific to a codebase» (los subagentes de proyecto, en `.claude/agents/`, son los indicados para un código en particular). **Qué no es:** una skill. «El agente es el *quién*, la skill el *cómo*» (*Guía de metodologías de Claude Code* de Lab-Documentos, en adelante `CG-MET`, L242). La skill es un procedimiento que un agente lee ([T-N11.3.1](#t-n11-3-1)). El agente definido es quien trabaja, con su contexto y sus herramientas.

Las dos respuestas se combinan, pero no son lo mismo. «Subagente» dice a quién se le pasa el trabajo. «Efímero» o «definido» dice cómo está escrito ese agente. Un subagente puede ser efímero, con un encargo escrito en el momento, o definido, con su archivo.

```mermaid
flowchart LR
  P["Agente principal<br/>su contexto"] -->|"pasa una parte"| S["Subagente<br/>contexto propio, nuevo"]
  S -->|"devuelve sólo el resultado"| P
  D[".claude/agents/revisor.md<br/>agente definido"] -.->|"lo describe"| S
```

**Cómo elige el agente principal.** El campo `description` del archivo no es un adorno: «Claude uses each subagent's description to decide when to delegate tasks» (Claude usa la descripción de cada subagente para decidir cuándo delegarle tareas) (Claude Code, *Create custom subagents*). Una descripción vaga hace que el subagente no se use, o que se use para lo que no es.

El formato de esta sección es el de un agente de código, Claude Code. Otros agentes de código tienen el suyo, y la comparación entre marcos es de [U-N11.5](#u-n11-5). El artefacto que deja, la ficha de un agente, es el que usa la pregunta siguiente: si ya hay dos agentes, ¿quién reparte el trabajo, en qué orden y quién decide al final? ([T-N11.2.3](#t-n11-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | No hace falta subagente: la consulta del tramo es una lectura corta, y su resultado entra entero en el contexto | — |
| E2 | Tampoco: el registro del bache es una escritura acotada ([T-N11.2.1](#t-n11-2-1)), sin una parte que llene el contexto ni pida otras reglas | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Un agente revisor definido, versionado con el proyecto, revisa el trabajo del agente que construye, con su propio contexto | C1: ver el párrafo de abajo |

En C1, el concepto es el mismo con la línea B y con la C. Con la línea C, quien desarrolla define en `.claude/agents/` el revisor de la porción que especifica: un agente que lee la especificación y lo construido, sin el razonamiento del autor. El ciclo donde se usa es el de la guía 5, [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1). Con la línea B, el mismo análisis decide que no hace falta agente: la revisión la hace un compañero.



#### 4. Ejemplos concretos

**EJ-N11.1 (E, texto).** El agente definido `verificador-evidencia` de `CG-GEN`.
- **Demuestra** la forma de un agente definido: encabezado YAML con los dos campos obligatorios y algunos opcionales, y el cuerpo con las instrucciones.
- **Precondiciones:** para leerlo, ninguna. Para usarlo hace falta Claude Code, que corre con una suscripción o con una clave de su API. Esta guía no usa una suscripción como motor de un ejemplo, así que el archivo se estudia como texto y no se corre.
- **Resultado esperado:** no hay salida, porque es un archivo que se lee. Lo comprueban dos cosas: que tenga `name` y `description`, los únicos obligatorios, y que esté en `.claude/agents/`.
- **Dónde:** `Guides/IA/Claude-Guide/General-Guide.md`, L461-L476, de [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`.

El texto de la fuente:

```markdown
---
name: verificador-evidencia
description: Verifica adversarialmente que cada afirmación de un informe tenga evidencia existente y concordante
tools: Read, Grep, Glob, Bash
model: sonnet
memory: project
---

Sos un verificador. Para cada afirmación, abrí la evidencia citada y comprobá que existe y que dice lo
afirmado. Sin evidencia, la afirmación queda refutada. Antes de empezar, leé tu memoria: ahí están los
errores que encontraste en revisiones anteriores.
```

Cómo leerlo, campo por campo:
- `name` es el nombre propio con que se lo llama.
- `description` dice para qué sirve, y es lo que lee el agente principal para decidir si le pasa una tarea.
- `tools` limita las herramientas: este verificador lee y busca, y no tiene una herramienta para editar archivos. Si el campo falta, el subagente «Inherits every tool available to subagents» (hereda todas las herramientas disponibles para los subagentes) (Claude Code, *Create custom subagents*, «Frontmatter reference»).
- `model` elige el modelo.
- `memory: project` le da una memoria propia que se guarda con el proyecto. Qué es esa memoria y cuándo conviene es de [T-N11.3.2](#t-n11-3-2).
- El cuerpo es el encargo escrito: rol («Sos un verificador»), instrucciones (abrir la evidencia y comprobar), criterio («Sin evidencia, la afirmación queda refutada») y contexto previo («leé tu memoria»).

`CG-GEN` agrega en la línea siguiente: «Sólo `name` y `description` son obligatorios» (L477). La documentación oficial dice lo mismo: «Only `name` and `description` are required».

**La misma forma en el caso, con C.** Un revisor para la porción del alta del tramo que se especifica en la guía 5. Es un archivo que escribís a mano, y va completo. Es ILUSTRATIVO: no sale de una fuente ni de una corrida, y esta guía no lo ejecuta, porque correrlo pide el agente de código. Que Claude Code lo cargue tal como está queda SIN VERIFICAR.

```markdown
---
name: revisor-de-porcion
description: Revisa una porción ya construida contra su especificación y sus criterios de aceptación. Usar al cerrar cada porción, antes de integrarla.
tools: Read, Grep, Glob
---

Sos el revisor de la porción. No escribiste el código ni la especificación.

1. Leé la especificación de la porción y sus criterios «dado, cuando, entonces».
2. Para cada criterio, buscá en el código y en las pruebas dónde se cumple. Citá archivo y línea.
3. Un criterio sin prueba que lo ejercite queda «sin evidencia», aunque el código parezca cumplirlo.
4. No corrijas nada: tu salida es la lista de criterios, cada uno con «cumple», «no cumple» o «sin evidencia», y el motivo.

Terminás cuando revisaste todos los criterios de la especificación.
```

Tres decisiones del archivo. Las herramientas son sólo de lectura, porque un revisor que edita deja de ser revisor. La descripción dice cuándo usarlo, para que el agente principal lo elija en el momento justo. Y el cuerpo termina con su criterio de finalización, la sexta pieza de [T-N11.2.1](#t-n11-2-1). No lleva `model` ni `memory`: son opcionales, y sin ellos el archivo sigue siendo válido según la regla de los dos obligatorios.

#### 5. Preguntas guía

- El agente que construye la porción buscó en veinte archivos antes de escribir. ¿Le pedís que se revise a sí mismo, o le pasás la revisión a otro? ¿Por qué?
  Pista: parte 2, el primer bloque, la cita sobre la tarea lateral y el «Qué no es».
- Un compañero escribió el revisor con `description: Revisor`. ¿Qué problema le ves, y cómo lo reescribís?
  Pista: parte 2, «Cómo elige el agente principal».
- ¿Qué le cambia a un revisor tener `tools: Read, Grep, Glob` en lugar de no tener el campo?
  Pista: parte 4, la lectura de `tools` en EJ-N11.1 y la primera de las tres decisiones del revisor del caso.
- ¿En qué se diferencia un encargo escrito para una sola tarea de un archivo en `.claude/agents/`, y cuál deja algo en el repositorio?
  Pista: parte 2, el segundo bloque, las dos citas de `CG-GEN` §7.1.
- ¿Cuándo no aplica? Cuando la parte es corta y su resultado entra sin problema en el contexto principal, o cuando no necesita reglas propias: ahí un subagente suma un encargo escrito que mantener y no ahorra nada. Tampoco aplica en E1 y E2 de esta guía.
  Pista: parte 3, filas E1 y E2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Ahora actuá como revisor», en el mismo chat del autor | Un subagente revisor, con su propio contexto, que recibe la especificación y lo construido |
| `description: Revisor` | «Revisa una porción ya construida contra su especificación… Usar al cerrar cada porción» |
| Revisor sin `tools`, que hereda la de editar | `tools: Read, Grep, Glob`: lee y busca, no edita |
| El encargo escrito del revisor, pegado a mano en cada sesión | `.claude/agents/revisor-de-porcion.md`, versionada con el proyecto |

**Antipatrones.** Crear un subagente para cada paso, «por las dudas»; escribir una descripción que no dice cuándo usarlo; dejar al revisor con herramientas para cambiar lo que revisa; confundir un agente definido con una skill.

**Puntos clave.**
- Un subagente trabaja en su propio contexto y devuelve sólo el resultado.
- Conviene cuando una parte llenaría el contexto principal o necesita reglas propias.
- Un agente definido es un archivo markdown con encabezado YAML; sólo `name` y `description` son obligatorios.
- La descripción decide cuándo se lo usa: dice para qué y cuándo.

#### 7. Anexo

Plantilla comentada de `Plantilla-Agente.md`, el archivo de la carpeta de la guía. Es el formato de un agente de código, Claude Code; otros agentes de código usan el suyo ([U-N11.5](#u-n11-5)).

```markdown
---
name: <nombre-en-minúsculas-con-guiones>
description: <qué hace y cuándo usarlo; es lo que lee el agente principal para decidir>
tools: <lista separada por comas; si falta, hereda todas>
model: <opcional: el modelo>
memory: <opcional: project | local | user — ver T-N11.3.2>
---

<Rol: quién es y qué no hizo.>

<Instrucciones: los pasos, en orden.>

<Contexto: qué tiene que leer antes de empezar.>

<Herramientas: para qué usa cada una, y cuáles no debe usar.>

<Criterio de finalización: cuándo terminó y qué devuelve.>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `name` (obligatorio) | ¿Con qué nombre lo reconoce el equipo, sin espacios ni mayúsculas? |
| `description` (obligatorio) | ¿Qué hace y en qué momento conviene pasarle la tarea? |
| `tools` | ¿Qué necesita para su tarea, y qué no debe poder hacer? |
| `model` | ¿Hace falta otro modelo que el de la sesión? Si no, se omite |
| `memory` | ¿Tiene que recordar algo de una sesión a la otra? Si no, se omite ([T-N11.3.2](#t-n11-3-2)) |
| Rol | ¿Quién es, y de qué está separado (por ejemplo, no escribió lo que revisa)? |
| Instrucciones | ¿Qué pasos sigue, en qué orden? |
| Contexto | ¿Qué archivos o datos lee antes de empezar? |
| Herramientas | ¿Para qué usa cada una? |
| Criterio de finalización | ¿Cuándo terminó, y qué forma tiene lo que devuelve? |

Los dos campos obligatorios y la carpeta salen de la documentación oficial. El cuerpo en cinco partes es criterio de esta guía, y sigue las piezas de [T-N11.2.1](#t-n11-2-1). La memoria de trabajo no es un campo: es la propia conversación del subagente, lo que ya hizo en esta tarea. El campo `memory` es otra cosa, la memoria que pasa de una sesión a otra ([T-N11.3.2](#t-n11-3-2)).

**Lista de verificación.**
- [ ] El archivo está en `.claude/agents/` del proyecto y se versiona.
- [ ] Tiene `name` y `description`, y la descripción dice cuándo usarlo.
- [ ] `tools` deja sólo lo que la tarea necesita.
- [ ] El cuerpo dice el rol, los pasos, qué leer y cuándo termina.
- [ ] La tarea justifica un contexto propio: llenaría el principal o pide reglas propias.

**Fuentes.**
- `CG-GEN`: *Guía general de Claude Code: reglas, memoria, conocimiento y organización del trabajo*, Lab-Documentos (público), revisión `19fa5b9`: §7.1 (L446-L477). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Claude-Guide/General-Guide.md, consultada el 2026-12-09.
- `CG-MET`: *Guía de metodologías de Claude Code*, Lab-Documentos (público), revisión `19fa5b9`: L242. https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Claude-Guide/Metodologias-Guide.md, consultada el 2026-12-09.
- Anthropic. *Create custom subagents*, documentación de Claude Code, introducción, «Choose the subagent scope», «Frontmatter reference», «Choose between subagents and main conversation» y «Manage subagent context». https://code.claude.com/docs/en/sub-agents, consultada el 2026-12-09.

<a id="t-n11-2-3"></a>
### T-N11.2.3 Orquestación

Marca PPS: sin fuente en el Plan · Escenarios: E2, E7 · Ejemplos: EJ-N12.12 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A dibujar quién reparte el trabajo entre varios agentes o pasos, en qué orden van y quién da el resultado por bueno, y a decidir con una medida, no con la intuición, si hace falta un segundo agente.

**Qué se necesita.** [T-N11.2.1](#t-n11-2-1) (los escalones) y [T-N11.2.2](#t-n11-2-2) (cuándo otro agente). Leer un diagrama mermaid, un diagrama escrito como texto, y un fragmento corto de C#.

Antes de los nombres, un caso. La persona le escribe al asistente de inspección: «Anotá un bache en el km 3,2 del tramo RN99990020 y decime qué otros defectos abiertos tiene». Son dos tareas. Alguien tiene que separarlas, decidir si van una después de la otra o a la vez, y decidir qué respuesta recibe la persona. Si lo decide el código, el camino es fijo. Si lo decide un modelo, el modelo reparte. Y antes de escribir, alguien tiene que aprobar. Eso es la orquestación: no un servidor ni una plataforma, sino un esquema de quién reparte, en qué orden y quién decide al final. Esta sección le pone nombre a los esquemas, muestra uno que corre y mide lo que cuesta un segundo agente. Y con la regla de [T-N11.2.1](#t-n11-2-1) se ve que este pedido no necesita un esquema: se resuelve más abajo (parte 4).

#### 2. Definición

**Si hay varios agentes o pasos, ¿quién reparte, en qué orden y quién decide al final?**

**Respuesta: lo decide la orquestación, el esquema que fija quién reparte el trabajo (el código, un modelo o una persona), si los pasos van en serie o en paralelo y quién da el resultado por bueno.**

Resuelve que un trabajo con varias partes tenga dueño en cada decisión. `AIL` enumera los esquemas que trae MAF, con la cita de su documentación: «sequential, concurrent, handoff, group-chat, and Magentic patterns for coordinating agents» (`AIL` Anexo G.3, L4887):

| Esquema | Qué hace | Quién elige el siguiente | Escalón |
| --- | --- | --- | --- |
| Secuencial | Un paso tras otro, en un orden fijo | El código | 2 |
| Concurrente | Varios pasos a la vez, y después se juntan | El código | 2 |
| *Group chat* (charla en grupo) | Varios agentes hablan por turnos | El código o un modelo | 2 o 3 |
| *Handoff* (traspaso) | Un agente le pasa la tarea a otro | Un modelo | 3 |
| Magentic | Un agente central reparte y sigue el avance | Un modelo | 3 |

La columna «Escalón» es criterio de `AIL`, no de la documentación de MAF: «secuencial y concurrente siguen un camino fijo (escalón 2); en *handoff* y Magentic un modelo elige al siguiente agente (escalón 3); *group chat* cae en el 2 o en el 3 según quién elija al siguiente orador» (`AIL` §9.8, L1991). Un esquema muy citado, orquestador y trabajadores, lo describe Anthropic: «a central LLM dynamically breaks down tasks, delegates them to worker LLMs, and synthesizes their results» (un modelo central reparte la tarea, la delega en otros y junta los resultados) (`AIL` L4888). Anthropic lo cuenta entre los workflows, pero `AIL` lo pone en el escalón 3, «porque el modelo fija las subtareas» (L4888, criterio de esa guía), y esta guía lo sigue. **Qué no es:** el agente que hace todo solo, que no reparte nada. Tampoco «más agentes, mejor»: la cantidad de agentes «no mejora la calidad por sí sola: cada agente es un artefacto más que configurar, probar y observar» (`AIL` §9.8, L1991). Y no es la orquestación de contenedores (la de Kubernetes, por ejemplo), que reparte procesos en máquinas, no decisiones entre agentes.

**¿Dónde se pone a la persona para que nada se escriba sin que ella lo vea?**

**Respuesta: como un punto de decisión del esquema: aprueba cada escritura antes de que ocurra, y entre dos asistentes es quien pasa el trabajo de uno a otro y decide cuándo avanzar.**

Resuelve el control humano, que en los esquemas de arriba no aparece solo. En una llamada con herramientas, la persona aprueba la acción que el modelo pidió, sobre argumentos que resolvió el código, antes de ejecutarla (`AIL` §9.5, L1897). Vale también cuando un agente le pasa la tarea a otro: toda escritura queda aprobable, «con el pedido armado por el código» (`AIL` Anexo G.3, L4891, criterio de esa guía). En un trabajo entre dos asistentes, la *Metodología de prompting colaborativo para SDD* de Lab-Documentos (en adelante `SDD-PROMPT`) pone al equipo humano como «el **puente decisional** entre ambos agentes»: aprueba, rechaza o modifica lo que generan y decide «cuándo avanzar al siguiente paso de la cadena» (`SDD-PROMPT` §3.3, L60-L68). **Qué no es:** validar ni autorizar. `AIL` lo dice en el título de un párrafo: «Aprobar no es validar ni autorizar» (L1924). Que el dato respete el catálogo lo comprueba el código, y que la persona pueda escribir lo decide la aplicación. La aprobación sólo confirma esa acción concreta.

El artefacto de esta sección es un **esquema de coordinación**: un diagrama que dice quién reparte, el orden, dónde aprueba la persona y quién decide al final (plantilla en la parte 7). Es el que usa la pregunta siguiente de la guía: si un agente tiene que seguir siempre el mismo procedimiento, ¿cómo se escribe una vez? ([T-N11.3.1](#t-n11-3-1)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta sola no necesita orquestación: es un paso | — |
| E2 | «Anotá un bache… y decime qué otros defectos tiene» no necesita un esquema: el código puede enumerar el pedido de antemano, así que es escalón 1 ([T-N11.2.1](#t-n11-2-1)), una llamada con dos herramientas en el mismo bucle, y la que escribe pasa por la aprobación de la persona | Sin la aplicación: el asistente de consola, con datos inventados |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | La verificación de una porción: el agente que construye, el revisor ([T-N11.2.2](#t-n11-2-2)) y la persona que decide si la porción se integra | C1: ver el párrafo de abajo |

En C1, el concepto es el mismo con la línea B y con la C. Con la línea C, la orquestación de la verificación es un esquema concreto: el agente construye, el revisor definido revisa con su propio contexto y la persona decide. Dibujarlo es la actividad de la parte 5, y el ciclo es el de [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1). Con la línea B, el esquema tiene personas en lugar de agentes, y el análisis concluye que no hace falta agente.

#### 4. Ejemplos concretos

**EJ-N12.12 (E).** ¿Uno o varios agentes?, del laboratorio de `AIL`, con el caso de Movilidad Urbana (una encuesta de medios de transporte).
- **Demuestra** que, con el camino fijo, sumar un segundo agente no cambia el camino, el verificador ni el pedido: cambia sólo quién recibe la corrección. El escalón queda fijo en 2, un workflow de MAF cuyo camino escribe el código, y la única variable es cuántos agentes hay. Variante «un-agente»: Datos → Redactor → Verificador → (si no coincide, una vez) Redactor. Variante «dos-agentes»: la vuelta va a un Corrector, un segundo agente.
- **Precondiciones:** el clon de Lab-Documentos en la revisión `19fa5b9` y Docker, como en EJ-N12.11 ([T-N11.2.1](#t-n11-2-1)). No hace falta modelo: la corrida usa `--fake`.
- **Resultado esperado:** la salida registrada de abajo: el mismo camino salvo una flecha, el oráculo que pasa en las dos variantes y las mismas llamadas al modelo y vueltas.
- **Dónde:** `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/12-Uno-O-Varios-Agentes/` de [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `19fa5b9`. La salida está en su `README.md` («Qué observar» y «El código, paso a paso») y la corrida contra el modelo, en su `ejemplo.json` («estado»).

Desde la carpeta de la guía, con el clon de EJ-N12.11, la orden del `README.md`. Valen los mismos dos detalles de EJ-N12.11, el usuario y la imagen fijada en `10.0.403`:

```bash
docker run --rm -u 1000:1000 -e HOME=/tmp -v "$PWD/Examples":/src -w /src/12-Uno-O-Varios-Agentes \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

Los nodos del camino:

| Nodo | Qué es | ¿Usa modelo? |
| --- | --- | --- |
| `Datos` | Trae los resultados de la encuesta de un caso de uso y arma el contexto | No |
| `Redactor` | Llama al modelo para escribir el resumen. No es un agente de MAF | Sí |
| `Verificador` | Compara los porcentajes del texto con los del caso de uso: es una cuenta | No, en ninguna variante |
| `Corrector` | Sólo en «dos-agentes»: un segundo agente que recibe el error y reescribe | Sí |

La única diferencia entre las variantes está en el código que arma el camino. El `README.md` lo transcribe:

```csharp
// Examples/12-Uno-O-Varios-Agentes/Application/Workflows/CaminoDelResumen.cs (fragmento del README)
var builder = new WorkflowBuilder(datos)
    .AddEdge(datos, redactor)
    .AddEdge(redactor, verificador);

if (variante == Variante.UnAgente)
{
    builder = builder.AddEdge(verificador, redactor);
}
else
{
    var agente = (clienteDelCorrector ?? throw new ArgumentNullException(nameof(clienteDelCorrector)))
        .AsAIAgent(instructions: Indicaciones.DelCorrector, name: "corrector",
                   description: "Reescribe un resumen con los errores que encontró el verificador.");
    var corrector = new CorrectorExecutor(agente);
    builder = builder.AddEdge(verificador, corrector).AddEdge(corrector, verificador);
}

return builder.WithOutputFrom(verificador).WithName($"resumen-{Nombre(variante)}").Build();
```

Cada `AddEdge` es una flecha del camino. Las flechas las escribe el programador, y por eso el escalón es 2: ningún modelo elige el paso siguiente. La única flecha que cambia es la que sale del verificador.

La salida registrada con `--fake`. El guion escribe a propósito un porcentaje equivocado para forzar la vuelta (colectivo 25 %, cuando el servicio da 20 %). El `README.md` («El código, paso a paso») la da recortada, con «[…]», y así se transcribe. Corrida con la orden de arriba y `sdk:10.0.403` el 2026-12-09, da las mismas líneas, 27 pruebas pasan y la consola sale con 0; la salida completa, con lo que el recorte saca, está en `Ejemplos/04-Agentes/08-Lab-Documentos/EJ-N12.12/SALIDA.md`, en el repositorio de las guías:

```text
e01.un-agente: «Escribí un resumen breve de la encuesta para el informe: qué porcentaje de las respuestas usa colectivo y qué porcentaje usa bicicleta.»
  camino: Datos → Redactor → Verificador → Redactor → Verificador
  redactor (guion): El 25 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  redactor (guion): El 20 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
e01.dos-agentes: «Escribí un resumen breve de la encuesta para el informe: qué porcentaje de las respuestas usa colectivo y qué porcentaje usa bicicleta.»
  camino: Datos → Redactor → Verificador → Corrector → Verificador
  redactor (guion): El 25 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  corrector (guion): El 20 % de las respuestas usa colectivo y el 35 % usa bicicleta.
  verificador: coincide
  oráculo porcentajes-del-servicio: pasa
[…]
costo por variante (los mismos pedidos; sin tasa: con 2 entradas ilustra el costo, no responde «¿uno o varios?»):
  un-agente   llamadas al modelo 3 · tokens de entrada 808 · de salida 51 · vueltas 1 · oráculo 2 de 2
  dos-agentes llamadas al modelo 3 · tokens de entrada 802 · de salida 51 · vueltas 1 · oráculo 2 de 2
```

Los tokens de esta salida los fija el guion, porque no hubo modelo: el `README.md` aclara que «no es una medición».

**Lo que hay que mirar.**
1. **El camino es el mismo.** Cambia sólo el destino de una flecha. El verificador, que no usa modelo, decide en las dos variantes si el texto sirve.
2. **Las llamadas y las vueltas son las mismas.** Las dos variantes hacen tres llamadas al modelo y una vuelta; los tokens de entrada, que fija el guion, difieren en 6 (808 y 802). El segundo agente no ahorra ni gasta llamadas: suma un artefacto con sus propias instrucciones, que hay que configurar, probar y observar.
3. **Lo que el ejemplo no responde.** Con dos pedidos, el ejemplo «ilustra el costo» y no dice si conviene uno o varios agentes (`README.md`, «Qué observar»).

**Contra el modelo.** El `ejemplo.json` registra la corrida del 2026-10-29 con `qwen3.5:4b` en un servidor Ollama 0.40.11: 2 de 2 entradas pasaron el oráculo en las dos variantes, sin tasa, con 0 vueltas, y el corrector no se llamó. Una corrida con modelo no es determinista, y con otro modelo podría haber vueltas. Lo que sí deja la corrida es que, en ese caso, el segundo agente no se usó: `AIL` lo resume en que el ejemplo 12 «no lo decide» (L2098).

**Al asistente de inspección le alcanza con menos.** «Anotá un bache… y decime qué otros defectos tiene» no pide un camino de varios pasos. El código puede enumerar el pedido de antemano, así que es escalón 1 ([T-N11.2.1](#t-n11-2-1)): una llamada con dos herramientas en el mismo bucle, una que registra el bache y otra que lista los defectos abiertos. La que registra pasa por la aprobación de la persona, y el código valida contra el catálogo. El modelo elige qué herramienta pide, pero no el camino: eso lo acota el código, con las herramientas y el tope. Separar las dos tareas con código, antes del modelo, no se puede: el pedido es texto libre, y entenderlo es justamente lo que hace el modelo. Un segundo agente se justificaría si las instrucciones de las dos tareas «se contradicen o crecen tanto que una sola no las sostiene», y no pasa ninguna de las dos cosas. El criterio de `AIL` es medir antes, con llamadas, tokens y vueltas sobre los mismos pedidos (L2098). El esquema con varias partes aparece en E7, la verificación de una porción (parte 3).

#### 5. Preguntas guía

- En «Anotá un bache… y decime qué otros defectos tiene», ¿hace falta un esquema de varios pasos, o alcanza un escalón más bajo? ¿Dónde aprueba la persona?
  Pista: parte 3, fila E2; parte 4, «Al asistente de inspección le alcanza con menos»; y el segundo bloque de la parte 2.
- En EJ-N12.12, ¿qué línea del código convierte «un-agente» en «dos-agentes», y por qué eso no cambia el escalón?
  Pista: parte 4, el fragmento de `CaminoDelResumen.cs` y el párrafo que lo sigue.
- Un compañero propone un agente para cada tarea del asistente «para que sea más robusto». ¿Qué le pedís antes de aceptarlo?
  Pista: parte 2, el «Qué no es» del primer bloque, y parte 4, punto 2 de «Lo que hay que mirar».
- En un *handoff*, ¿quién decide a qué agente va la tarea? ¿Y en un esquema secuencial?
  Pista: parte 2, la tabla de esquemas, columna «Quién elige el siguiente».
- Dibujá en mermaid la orquestación de la verificación de una porción con la línea C: quién construye, quién revisa, quién decide si se integra.
  Pista: parte 3, fila E7 y el párrafo de C1, y la plantilla de la parte 7.
- ¿Cuándo no aplica? Cuando la tarea es un solo paso, como la consulta de E1, o cuando un método de C# con un `if` ordena los pasos sin que haga falta nombrar un esquema. Un esquema se dibuja cuando hay más de una parte y alguien tiene que decidir entre ellas.
  Pista: parte 3, fila E1.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Usamos multiagente» | «Secuencial: el agente construye, después el revisor revisa con su propio contexto, y al final la persona decide si la porción se integra» |
| Un segundo agente «porque mejora la calidad» | Un segundo agente cuando las instrucciones se contradicen o crecen tanto que una sola no las sostiene, medido con llamadas, tokens y vueltas sobre los mismos pedidos |
| El modelo decide si el texto está bien | Un verificador en código decide; el modelo sólo redacta |
| La persona «supervisa» sin un punto fijo | La persona aprueba cada escritura, con un texto que arma el código |

**Antipatrones.** Elegir *handoff* o Magentic cuando el orden se conoce de antemano; poner un agente revisor donde alcanza una cuenta; dejar que el modelo decida si su propio texto está bien; dibujar el esquema sin la persona.

**Puntos clave.**
- Orquestar es decidir quién reparte, en qué orden y quién decide al final.
- Secuencial y concurrente son escalón 2; *handoff* y Magentic, escalón 3.
- Más agentes no es mejor: se mide antes, sobre los mismos pedidos.
- La persona es un punto del esquema: aprueba cada escritura.

#### 7. Anexo

Plantilla comentada del **esquema de coordinación**:

```mermaid
flowchart LR
  P["Persona<br/>(pedido)"] --> R{"Quién reparte<br/>código o modelo"}
  R -->|"1"| A["Paso o agente A"]
  R -->|"2"| B["Paso o agente B"]
  A --> V{"Quién decide<br/>que está bien"}
  B --> V
  V -->|"escritura"| AP["Persona<br/>aprueba"]
  AP --> S["Resultado"]
  V -->|"lectura"| S
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Quién reparte | ¿El orden lo escribe el código, o lo elige un modelo en cada vuelta? |
| Pasos o agentes | ¿Cuántas partes hay, y cuáles usan modelo? |
| Orden | ¿Van en serie, a la vez, o depende de lo que pase? |
| Quién decide | ¿Qué comprueba que el resultado sirve: una cuenta en código, una persona o un modelo? |
| Persona | ¿En qué punto aprueba, y qué ve? |
| Escalón | Con lo anterior, ¿es 2 (camino fijo) o 3 (lo elige un modelo)? |
| Medida | Si hay un segundo agente, ¿qué llamadas, tokens y vueltas cuesta sobre los mismos pedidos? |

**Lista de verificación.**
- [ ] El diagrama dice quién reparte y quién decide al final.
- [ ] Cada escritura pasa por la persona antes de ocurrir.
- [ ] Lo que se puede contar lo decide el código, no un modelo.
- [ ] El escalón del esquema está escrito, con su motivo.
- [ ] Si hay más de un agente, hay una medida que lo justifica.

**Fuentes.**
- `AIL` (ver [T-N11.2.1](#t-n11-2-1)): §9.5 (L1897, L1924), §9.8 (L1991), §9.13 (L2098) y Anexo G.3 (L4887-L4891).
- `SDD-PROMPT`: *Metodología de Prompting Colaborativo Claude ↔ Copilot para SDD*, Lab-Documentos (público), revisión `19fa5b9`: §3.3 (L60-L68). https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/SDD-Guide/Metodologia-Prompting-SDD-Guide.md, consultada el 2026-12-09.
- EJ-N12.12: `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/12-Uno-O-Varios-Agentes/` (`README.md`, «Cómo se corre», «Qué observar» y «El código, paso a paso»; `ejemplo.json`, «estado»), revisión `19fa5b9`, en el mismo repositorio, consultado el 2026-12-09.

<a id="u-n11-3"></a>
## U-N11.3 Skills y memoria

Marca PPS: sin fuente en el Plan

**Qué es.** En [U-N11.2](#u-n11-2) el agente decide el próximo paso; pero cada sesión nueva empieza sin nada, y el practicante termina repitiendo en cada pedido cómo se redacta una historia del caso, con qué orden se compila o que nunca se toca la base real. Este capítulo enseña a escribir eso una sola vez, en el lugar que corresponde: el procedimiento que se sigue cuando la tarea lo pide va en una skill; lo que el agente tiene que saber en todas las sesiones, en el archivo de memoria del proyecto; lo que tiene que cumplirse siempre, aunque el modelo opine otra cosa, en un mecanismo que no depende del modelo; y el pedido que se repite con la misma forma, en un prompt estructurado, un archivo con argumentos que se invoca por su nombre. El agente de código que se usa como ejemplo es Claude Code, porque sus fuentes son públicas y están en Lab-Documentos; los conceptos valen para cualquier otro.

**Para quién.** El practicante que trabaja con un agente de código sobre el repositorio del caso, en el escenario E7, el que va «del problema a las tareas del equipo» antes de escribir código (marco, [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)): redactar historias, ordenar el trabajo, dejar las reglas del equipo por escrito. Lo necesita quien va a la guía 5 (desarrollo con SDD), que usa skills, memoria y subagentes en cada paso, y quien va a la guía 6. Si la PPS toma la línea C, este capítulo se lee antes de [U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0) (guía 5).

**Qué deja.** Escribir un `SKILL.md` que cumple la especificación pública de Agent Skills y lo prueba con un verificador; escribir el archivo de memoria del proyecto (`CLAUDE.md`) del repositorio; y, para un comportamiento dado, elegir el mecanismo y dar el motivo; escribir un prompt estructurado y ver qué texto le llega al agente con sus argumentos y con uno de menos (EJ-N11.17, [T-N11.3.4](#t-n11-3-4), parte 4). Se comprueba con los dos archivos dentro del repositorio, al día, que es el punto 6 de la definición de terminado del Plan de Trabajo de la PPS, «documentación y registro de avance al día», y con la skill pasando el verificador de EJ-N11.8 ([T-N11.3.1](#t-n11-3-1), parte 4).

**Qué hay que saber antes.**
- [U-N11.1](#u-n11-1) (esta guía, «Modelo, contexto y herramienta»): qué es el contexto, qué es una herramienta y qué es un agente de código, el programa que ejecuta al modelo.
- [U-N11.2](#u-n11-2) (esta guía, «Agente, subagente y orquestación»): el agente definido y el subagente, que este capítulo nombra al elegir el mecanismo.
- Las historias de usuario con «dado, cuando, entonces»: se dan hechas en `Caso-De-Estudio.md` §3; se aprenden en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3). EJ-N11.8 redacta una.
- Leer un archivo YAML simple (`clave: valor`) y correr una orden en una terminal: se da por sabido.

**Temas.** [T-N11.3.1 Skill](#t-n11-3-1) · [T-N11.3.2 Memoria](#t-n11-3-2) · [T-N11.3.3 Elegir el mecanismo](#t-n11-3-3) · [T-N11.3.4 El prompt estructurado](#t-n11-3-4)

**Fuentes del capítulo.** Dos guías del repositorio público Lab-Documentos, en la revisión `19fa5b9`, se citan desde aquí por sigla: `Guides/IA/Claude-Guide/Metodologias-Guide.md` (en adelante, CG-MET) y `Guides/IA/Claude-Guide/General-Guide.md` (CG-GEN). La guía de la capa de IA del mismo repositorio, `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md`, se cita como `AIL`, y sus ejemplos, `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/`, como `AIX/`. Las páginas oficiales van en la parte 7 de cada sección, con su fecha. Lo que se dice de Claude Code es lo que describe su página oficial; la versión de referencia de estas guías es Claude Code 2.1.332, del canal `stable` (npm, 2026-12-08).

**Cómo se leen las líneas de cada sección.** Las marcas de cada ejemplo (E, AC…) son las de la apertura de la guía, en [U-N11.1](#u-n11-1). Las historias del caso se nombran HC-1, HC-2…, como en `Caso-De-Estudio.md` §3.2.

<a id="t-n11-3-1"></a>
### T-N11.3.1 Skill

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.2 (E, texto); EJ-N11.8 (AC, construido y corrido); EJ-N11.15 (AC; se presenta en [T-N11.5.3](#t-n11-5-3))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es una skill, cómo llega al contexto del agente sin ocuparlo todo, y cómo se escribe una que cumpla la especificación abierta de Agent Skills: la carpeta, el encabezado con `name` y `description`, y el cuerpo con pasos, formato, ejemplo y casos borde.

**Qué se necesita.** [U-N11.2](#u-n11-2); un editor de texto; para comprobar la forma, Docker o Python 3.13.

Una skill es un procedimiento escrito una vez, en una carpeta, que el agente de código sigue cada vez que la tarea lo pide. Sirve para lo que se repite con el mismo criterio: redactar una historia, revisar un documento contra una lista, preparar un pedido de cambios. Le sirve al practicante, que deja de dictar el procedimiento en cada pedido, y al equipo, que lo versiona con el código y lo usa igual. La sección termina con una skill propia del caso, EJ-N11.8, que redacta historias de usuario, y con su verificación de forma.

#### 2. Definición

**¿Cómo se escribe una vez un procedimiento que el agente sigue cada vez que la tarea lo pide?**

**Respuesta: con una skill, una carpeta con un archivo `SKILL.md` que tiene un encabezado YAML con `name` y `description`, y debajo las instrucciones.**

CG-MET la define así: «Una **skill** es una carpeta con un `SKILL.md` (encabezado YAML con `name` y `description`, más instrucciones)» (§3.1, L92). En un proyecto va en `.claude/skills/<nombre>/SKILL.md`, «(proyecto, versionable)» (L96). La especificación abierta de Agent Skills (se estudia en [T-N11.5.3](#t-n11-5-3)) dice lo mismo con sus palabras: «A skill is a directory containing, at minimum, a `SKILL.md` file». Resuelve el problema del prompt largo que se repite: en lugar de pegar el procedimiento en cada pedido, se escribe una vez, se versiona con el repositorio y se invoca por su nombre (`/nombre`) o la elige el modelo cuando la tarea coincide con la descripción (CG-MET, L94). Responde a la pregunta del «**¿Cómo** se hace?» (CG-MET, L39).

**Qué no es:** no es una herramienta ([T-N11.1.2](#t-n11-1-2)). La herramienta es una función que el modelo pide y el código ejecuta; la skill no es una función que el modelo pide: es texto que lee y sigue. Si trae una carpeta `scripts/` («Contains executable code that agents can run», dice la especificación), el agente los corre con sus herramientas, cuando el cuerpo lo indica. Tampoco es la regla escrita en el prompt de una tarea, que vale sólo para ese pedido y se pierde con él.

Un término de apoyo. **YAML:** un formato de texto para datos, con líneas `clave: valor`. El encabezado YAML (en inglés, *frontmatter*) es el de [T-N11.2.2](#t-n11-2-2).

**Si el agente tiene veinte procedimientos escritos, ¿cómo evita llenar su contexto con todos antes de saber cuál necesita?**

**Respuesta: carga cada skill por partes, a medida que la tarea lo pide: primero sólo el nombre y la descripción, después el cuerpo y, al final, los archivos de apoyo.**

La especificación lo llama *progressive disclosure*, carga progresiva, en tres niveles: «**Metadata** (~100 tokens): The `name` and `description` fields are loaded at startup for all skills»; «**Instructions** (< 5000 tokens recommended): The full `SKILL.md` body is loaded when the skill is activated»; «**Resources** (as needed): Files (e.g. those in `scripts/`, `references/`, or `assets/`) are loaded only when required». El *token* es la unidad de texto de [T-N11.1.1](#t-n11-1-1). CG-MET lo dice para Claude Code: «Su **descripción** está siempre en contexto; el **cuerpo** entra sólo cuando se usa» (L93-L94).

De ahí salen dos reglas de escritura. La primera: la descripción es lo único que el modelo ve antes de elegir, así que tiene que decir qué hace la skill y cuándo usarla; la especificación pide que «Should describe both what the skill does and when to use it» y da como ejemplo pobre «Helps with PDFs.». La segunda: el cuerpo se carga entero al activarla, así que conviene corto; la especificación recomienda «Keep your main `SKILL.md` under 500 lines. Move detailed reference material to separate files», y que las referencias queden «one level deep from `SKILL.md`».

**Qué no es:** no es la memoria del proyecto ([T-N11.3.2](#t-n11-3-2)), que se carga entera al empezar cada sesión, se use o no. Tampoco es un conocimiento que el agente busca en otro programa, que es lo que hace un servidor MCP ([T-N11.3.3](#t-n11-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: la historia que redacta EJ-N11.8 es la del bacheo (HC-5 de `Caso-De-Estudio.md` §3.2, del escenario E2). Recorrer E1 y E2 con un asistente de consola es de [U-N11.4](#u-n11-4) | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | La skill fija cómo redacta el equipo sus historias, con sus criterios «dado, cuando, entonces», y el agente la sigue igual para todos | C1, abajo |

En C1, el contexto del método (marco, [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), el concepto no cambia y cambia qué procedimiento se escribe. Con el desarrollo tradicional (línea B), la skill redacta una historia de usuario como las de la guía 3 ([U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) y sus criterios de aceptación, [T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)): es lo que hace EJ-N11.8. Con SDD (línea C), el practicante escribe las skills de especificar y de verificar del ciclo de la guía 5 ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2) y [T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1)); la forma de la carpeta y del encabezado es la misma.

#### 4. Ejemplos concretos

**EJ-N11.2 (E, texto).** Demuestra una skill real de Claude Code, escrita como texto en una guía: `guia-de-estudio`, que aplica un perfil de documentación. Precondiciones: ninguna; se lee. Resultado esperado: reconocer el encabezado, el cuerpo y la remisión a una norma más larga. Dónde: CG-MET §3.2, L99-L114, en Lab-Documentos @ `19fa5b9`.

Su encabezado (L102-L105):

```markdown
---
name: guia-de-estudio
description: Redactar o revisar una guía de estudio con índice, definiciones, ejemplos, mermaid y preguntas guía.
---
```

El cuerpo tiene cuatro reglas en una lista y termina remitiendo a la norma completa, que está en otro archivo, fuera de la carpeta de la skill (L113). Es la idea de la carga progresiva llevada lejos: la skill es corta y el detalle se lee cuando hace falta. Su límite lo anota la misma guía: «Hay que mantener la skill sincronizada con el conocimiento que resume» y «Sigue dependiendo de que los archivos referenciados estén en el host» (CG-MET §3.4, L126-L128; *host* es la computadora donde corre el agente). EJ-N11.8 evita ese segundo límite: lo que la skill necesita va dentro de su carpeta.

**EJ-N11.8 (AC, construido y corrido).** Demuestra una skill propia del caso, `redactar-historia-de-usuario`, que convierte un pedido en palabras comunes en una historia «Como…, quiero…, para…» con sus criterios «dado, cuando, entonces», y su verificación contra la especificación de Agent Skills; y la falla provocada, una skill con cuatro errores. Precondiciones: Docker con la imagen `python:3.13.18-slim`, o Python 3.13 instalado; sin paquetes y sin modelo. Resultado esperado: la skill del caso pasa el verificador con 0 errores y la orden sale con 0; la de la falla no pasa, con 4 errores, y sale con 1. Dónde: `Ejemplos/04-Agentes/07-Skill-Del-Caso/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09). Todos los datos son ILUSTRATIVOS: es el conjunto de ejemplo de las guías, no datos del organismo.

**Entorno de la corrida** (vale para todo el capítulo): imagen `python:3.13.18-slim`, digest `sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7` (el digest es la huella que identifica el contenido exacto de una imagen; se ve en [T-N6.3.4](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-3-4)); Python 3.13.18; Docker 29.10.1; sólo la biblioteca estándar de Python. Desde aquí, «el entorno de EJ-N11.8».

La carpeta:

```text
07-Skill-Del-Caso/
├── redactar-historia-de-usuario/
│   ├── SKILL.md
│   └── references/
│       └── datos-del-caso.md
├── falla/
│   ├── redactar-historia/
│   │   └── SKILL.md
│   └── yaml-sin-comillas/
│       └── SKILL.md
├── verificar_skill.py
├── README.md
└── SALIDA.md
```

**El archivo que se escribe a mano: `redactar-historia-de-usuario/SKILL.md`.** El nombre de la carpeta es igual al `name`. `metadata` es el campo que la especificación deja para lo propio, como un mapa de texto a texto.

````markdown
---
name: redactar-historia-de-usuario
description: Redacta una historia de usuario del caso de activos viales, «Como <actor>, quiero <acción>, para <resultado>», con sus criterios de aceptación en la forma «dado, cuando, entonces», a partir de un pedido escrito en palabras comunes. Usala cuando alguien pida escribir, completar o revisar una historia de usuario o sus criterios de aceptación sobre zonas, rutas, tramos o bacheos.
metadata:
  ejemplo: "EJ-N11.8"
  datos: "ILUSTRATIVO"
---

# Redactar una historia de usuario del caso

Convertís un pedido en una historia de usuario con sus criterios de aceptación. Los datos son los del conjunto de ejemplo del caso, que están en [references/datos-del-caso.md](references/datos-del-caso.md). Leelo antes del paso 3.

## Pasos

1. **Quién pide.** Identificá el actor: la persona de consulta (nivel 1), que sólo mira, o la persona de carga (nivel 2), que además da de alta y corrige. Si el pedido no lo dice, preguntalo; no lo supongas.
2. **La historia, en una oración:** «Como <actor>, quiero <acción sobre un dato del caso>, para <resultado>». El «para» es un resultado para el actor, no una lista de pantallas ni de campos.
3. **Los criterios.** Uno para el camino que sale bien, y uno por cada regla que puede rechazar el pedido. Las reglas están en la tabla de cada dato, en `references/datos-del-caso.md`. Cada criterio es una línea: «Dado <estado, con datos concretos>, cuando <acción>, entonces <resultado que se puede observar>».
4. **Los datos.** Usá los del conjunto de ejemplo. Si hace falta uno nuevo, inventalo con la misma forma (un código de tramo de 10 caracteres, una progresiva en km) y marcá la historia «ILUSTRATIVO».
5. **El repaso.** Cada «entonces» se comprueba mirando la respuesta del sistema. Ninguno dice «funciona bien» ni «es rápido».

## Formato de la salida

```markdown
**<Título corto>.** Como <actor>, quiero <acción>, para <resultado>.
- Dado <estado>, cuando <acción>, entonces <resultado observable>.
- Dado <estado>, cuando <acción>, entonces <resultado observable>.

Datos: ILUSTRATIVO.
```

## Ejemplo

Pedido: «Los de carga necesitan anotar un bache en un tramo, con el kilómetro y el área».

```markdown
**Dar de alta un bacheo sobre un tramo.** Como persona de carga, quiero registrar un bacheo sobre un tramo que ya existe, con su progresiva y su área, para que quede en el inventario de ese tramo.
- Dado el tramo RN99990020, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.
- Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.
- Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.
- Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

Datos: ILUSTRATIVO.
```

## Casos borde

- **Dos acciones en un pedido** («cargar un tramo y sus baches»): son dos historias.
- **El actor es un componente** («el sistema quiere», «la API necesita»): reescribí la historia desde la persona que usa el sistema.
- **Una operación que no existe** en esta versión, como crear una zona o una ruta: el criterio dice que el sistema la rechaza; no inventes la operación.
- **Un pedido sin nada observable** («que ande mejor»): preguntá qué tiene que ver o recibir el actor antes de escribir el «entonces».
- **Datos reales** del organismo o de una persona: no los uses. Reemplazalos por datos del conjunto de ejemplo.
````

El cuerpo sigue las secciones que la especificación recomienda, «Step-by-step instructions», «Examples of inputs and outputs» y «Common edge cases», más el formato de la salida. El ejemplo del cuerpo es la historia HC-5 de `Caso-De-Estudio.md` §3.2, tal como está escrita allí.

**El archivo de apoyo: `redactar-historia-de-usuario/references/datos-del-caso.md`.** El cuerpo lo enlaza con ruta relativa y le pide al agente leerlo antes del paso 3: es el tercer nivel de la carga progresiva.

```markdown
# Datos del caso para las historias

Todo lo de este archivo es ILUSTRATIVO: es el conjunto de ejemplo de las guías, no datos del organismo.

## Los actores

| Actor | Nivel | Qué puede hacer |
| --- | --- | --- |
| Persona de consulta | 1 | Consultar zonas, rutas, tramos y bacheos |
| Persona de carga | 2 | Lo del nivel 1, y dar de alta y modificar tramos y bacheos |

Crear, cambiar o borrar una zona o una ruta no existe en esta versión, para ningún nivel.

## El conjunto de ejemplo

| Dato | Valores |
| --- | --- |
| Zonas | 1 «Zona Norte»; 2 «Zona Sur» |
| Rutas | `RN9999` «Ruta de ejemplo», zona 1; `RN9998` «Ruta del puerto», zona 1; `RH0001` «Ruta del sur», zona 2 |
| Tramos | `RN99990020`, pavimentada, de 0 a 12,5 km; `RN99990030`, no pavimentada, de 12,5 a 20 km |
| Bacheo | Sobre `RN99990020`, en el km 3,25, de 1,80 m², detectado |

## Las reglas que pueden rechazar un pedido

**Ruta.** Código de 6 caracteres: `RN`, `RH` o `RI` y cuatro dígitos (`RN9999` sí; `RP9999` y `RN999`, no).

**Tramo.**
- Código de 10 caracteres: los 6 primeros son el código de su ruta, que tiene que existir, y los 4 últimos, dígitos de orden (`RN99990020` sí; `RX12`, no). No se repite.
- Superficie: `Pavimentada` o `NoPavimentada`.
- Progresiva de origen: no negativa. Progresiva de destino: mayor que la de origen. En km.

**Bacheo.**
- El tramo tiene que existir.
- Progresiva: entre la de origen y la de destino del tramo, las dos incluidas.
- Área: mayor que cero, en m².
- Estado: nace `Detectado`; después puede pasar a `Reparado`, una sola vez.
```

**La falla provocada: `falla/redactar-historia/SKILL.md`.** Cuatro errores a propósito: el nombre con mayúsculas, distinto de la carpeta, la descripción vacía y un campo que la especificación no tiene.

```markdown
---
name: Redactar-Historia
description:
version: "1.0"
---

# Redactar una historia de usuario

Una skill con cuatro errores a propósito, para ver qué dice el verificador.
```

**El verificador: `verificar_skill.py`.** Se escribió para este ejemplo, sólo con la biblioteca estándar de Python, y compara cada carpeta con las reglas del encabezado de la especificación: los campos permitidos, `name` y `description` obligatorios, sus largos, la forma de `name` y que sea igual a la carpeta; además, que existan los archivos que enlaza el cuerpo, y cuenta las líneas del cuerpo. No es la herramienta de referencia de la especificación, `skills-ref` (parte 7). El archivo entero está en `Ejemplos/04-Agentes/07-Skill-Del-Caso/verificar_skill.py`, en el repositorio de las guías; aquí van las reglas del encabezado y la de `name`:

```python
CAMPOS_PERMITIDOS = {"name", "description", "license", "compatibility", "metadata", "allowed-tools"}
LARGO_MAXIMO = {"name": 64, "description": 1024, "compatibility": 500}
LINEAS_RECOMENDADAS = 500


# …

def verificar_nombre(nombre, carpeta):
    errores = []
    nombre = unicodedata.normalize("NFKC", nombre)
    if not 1 <= len(nombre) <= LARGO_MAXIMO["name"]:
        errores.append(f"'name' tiene {len(nombre)} caracteres; la especificación pide de 1 a 64")
    if nombre != nombre.lower():
        errores.append(f"'name' ({nombre}) tiene mayúsculas; sólo se admiten minúsculas")
    if nombre.startswith("-") or nombre.endswith("-"):
        errores.append(f"'name' ({nombre}) empieza o termina con un guion")
    if "--" in nombre:
        errores.append(f"'name' ({nombre}) tiene dos guiones seguidos")
    raros = sorted({c for c in nombre if not (c.isalnum() or c == "-")})
    if raros:
        errores.append(f"'name' ({nombre}) tiene caracteres no admitidos: {' '.join(raros)}")
    if nombre != unicodedata.normalize("NFKC", carpeta.name):
        errores.append(f"'name' ({nombre}) no es igual al nombre de la carpeta ({carpeta.name})")
    return errores
# … (la lectura del encabezado, los enlaces del cuerpo y el informe, en el archivo)
```

**Paso 1: la skill del caso.** Desde la carpeta `07-Skill-Del-Caso/`, con la carpeta montada en sólo lectura (`:ro`) dentro del contenedor:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar_skill.py redactar-historia-de-usuario
```

Con Python 3.13 instalado, alcanza con `python verificar_skill.py redactar-historia-de-usuario`. Lo que imprimió, tal como lo registra `SALIDA.md`. La última línea, `[rc=…]`, la agrega ese registro y en tu terminal no aparece: es el código de salida (*rc*), el número que devuelve la orden, 0 si salió bien. Para verlo, corré `echo $?` justo después de la orden.

```text
== redactar-historia-de-usuario
   name: redactar-historia-de-usuario
   description: 379 caracteres (máximo 1024)
   cuerpo: 43 líneas
   archivos: SKILL.md, references/datos-del-caso.md
   PASA (0 errores)
[rc=0]
```

La descripción usa 379 de los 1.024 caracteres y el cuerpo, 43 de las 500 líneas recomendadas. El enlace a `references/datos-del-caso.md` existe.

**Paso 2: la falla provocada.** La misma orden, con la otra carpeta:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar_skill.py falla/redactar-historia
```

```text
== falla/redactar-historia
   name: Redactar-Historia
   description: 0 caracteres (máximo 1024)
   cuerpo: 3 líneas
   archivos: SKILL.md
   ERROR: 'version' no es un campo de la especificación (lo propio va dentro de 'metadata')
   ERROR: 'name' (Redactar-Historia) tiene mayúsculas; sólo se admiten minúsculas
   ERROR: 'name' (Redactar-Historia) no es igual al nombre de la carpeta (redactar-historia)
   ERROR: 'description' está vacía; la especificación pide de 1 a 1024 caracteres
   NO PASA (4 errores)
[rc=1]
```

Cada error es una regla de la especificación: el campo `version` no está en su tabla (lo propio va en `metadata`); `name` «May only contain unicode lowercase alphanumeric characters (`a-z`, `0-9`) and hyphens (`-`)» y «Must match the parent directory name»; `description` «Must be 1-1024 characters». La regla de `name` dice «unicode» y da `a-z` y `0-9` como ejemplo; por cómo está escrito (`isalnum()` sobre el nombre normalizado), el verificador admite también letras Unicode en minúscula, como `ñ` o `á`. El criterio de esta guía es más estrecho: sólo `a-z`, `0-9` y guiones. Con las dos carpetas en una misma orden, la salida repite los dos bloques y la orden sale con 1: basta una skill que no pasa (`SALIDA.md`, «Resultado»).

**Lo que no se comprobó.** Que un agente con un modelo siga la skill y escriba una historia como la del ejemplo: esa corrida no está en la carpeta, y el verificador sólo mira la forma. Un cuerpo que pidiera historias sin criterios pasaría igual. Tampoco se probó la skill con `skills-ref`. Y el verificador no valida el YAML completo: parte cada línea en el primer «:». La segunda falla de la carpeta, `falla/yaml-sin-comillas/SKILL.md`, lleva `description: Redacta una historia de usuario del caso: rol, objetivo y criterios.`; con la misma orden y esa carpeta, el verificador lee el valor como texto de 68 caracteres y dice «PASA (0 errores)», con salida 0 (`SALIDA.md`, «La segunda falla»), aunque en YAML un valor sin comillas no puede llevar «: » adentro. Un valor así va entre comillas: `description: "Hace X: y Z"`.

**EJ-N11.15 (AC; ver [T-N11.5.3](#t-n11-5-3)).** La misma idea aplicada al ejemplo común de la guía, con una skill para consultar y otra para registrar.

#### 5. Preguntas guía

- Los de consulta piden «ver los bacheos de un tramo ordenados por progresiva». Escribí la carpeta y el `SKILL.md` de una skill que redacte las historias de consulta, con `name`, `description` y las cuatro secciones del cuerpo. ¿Qué cambia en los pasos respecto de EJ-N11.8, y qué archivo de apoyo reusás?
  *Pista:* parte 2, el primer bloque; parte 4, el `SKILL.md` de EJ-N11.8 y la tabla de actores de `datos-del-caso.md`; parte 7, la plantilla.
- Un compañero escribe `description: Ayuda con historias.` ¿Pasa el verificador? ¿Le sirve al modelo para elegir la skill? Si las dos respuestas no coinciden, ¿por qué?
  *Pista:* parte 2, el segundo bloque (qué ve el modelo antes de elegir y el ejemplo pobre de la especificación); parte 4, las reglas que comprueba el verificador.
- Tu skill pasa el verificador con 0 errores. ¿Qué te falta para decir que la skill sirve?
  *Pista:* parte 4, «Lo que no se comprobó».
- La norma de redacción de historias del equipo cambió el lunes y la skill no se tocó. ¿Qué se rompe, y dónde lo ves venir en EJ-N11.2?
  *Pista:* parte 4, EJ-N11.2, la cita de CG-MET §3.4.
- Un compañero mete en el cuerpo de la skill las 300 líneas del diccionario de datos. ¿Qué le proponés, y con qué regla de la especificación?
  *Pista:* parte 2, el segundo bloque, las dos reglas de escritura; parte 4, cómo EJ-N11.8 separa `references/`.
- ¿Cuándo no aplica?
  *Pista:* [T-N11.3.3](#t-n11-3-3), parte 2, el bloque del hook, y la regla «Cómo elegir» de CG-GEN.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `description: Ayuda con historias.` | Qué hace y cuándo usarla, con las palabras que el pedido va a traer: «historia de usuario», «criterios de aceptación», «tramos o bacheos» |
| `name: Redactar_Historia` en la carpeta `historias/` | `name: redactar-historia-de-usuario`, igual a la carpeta, en minúsculas y guiones |
| El cuerpo dice «escribí una buena historia» | Pasos numerados, el formato de la salida, un ejemplo de entrada y salida y los casos borde |
| El cuerpo copia el diccionario de datos entero | El cuerpo remite a `references/datos-del-caso.md`, a un nivel, y le dice al agente cuándo leerlo |
| El cuerpo remite a un archivo fuera de la carpeta, en la computadora de quien la escribió | Todo lo que la skill necesita va dentro de su carpeta, versionado con el repositorio |
| «La skill anda: pasó el verificador» | «La forma pasa; la conducta se prueba con un agente y un modelo, y se registra con su fecha» |

**Antipatrones.**
- **La skill como regla de siempre.** Lo que tiene que valer en toda sesión no es una skill: la skill se carga cuando la tarea coincide con la descripción ([T-N11.3.3](#t-n11-3-3)).
- **Campos propios en el encabezado.** `version`, `autor` o `fecha` sueltos no son de la especificación; van dentro de `metadata`.
- **Datos reales en el ejemplo del cuerpo.** El ejemplo lo lee el modelo cada vez: se escribe con datos del conjunto de ejemplo y se marca ILUSTRATIVO.
- **Una skill para todo.** Dos procedimientos distintos con una descripción que cubre los dos hacen que el modelo no sepa cuándo elegirla.

**Puntos clave.**
- Una skill es una carpeta con `SKILL.md`: encabezado con `name` y `description`, y cuerpo con instrucciones.
- La descripción está siempre en el contexto; el cuerpo entra al activarla; los archivos de apoyo, cuando hacen falta.
- La descripción dice qué hace y cuándo usarla: es lo único que el modelo ve para elegir.
- La forma se comprueba con un verificador; la conducta, sólo con un agente que la use.

#### 7. Anexo

**`Plantilla-Skill.md`** (archivo de la guía, en `Guias/04-Agentes/`). Los campos del encabezado salen de la tabla «Frontmatter» de la especificación; las secciones del cuerpo, de sus «Recommended sections».

```markdown
---
name: <nombre-de-la-skill>
description: <qué hace y cuándo usarla, con las palabras del pedido>
# Opcionales:
# license: <licencia o archivo de licencia>
# compatibility: <requisitos del entorno, si los hay>
# metadata:
#   <clave>: "<valor>"
# allowed-tools: <herramientas aprobadas, separadas por espacio> (experimental)
---

# <Título>

<Una o dos frases: qué produce la skill y qué archivos de apoyo leer.>

## Pasos
1. <…>

## Formato de la salida
<…>

## Ejemplo
<Entrada y salida, con datos ILUSTRATIVOS.>

## Casos borde
- <…>
```

| Campo | Pregunta que lo completa | Regla de la especificación |
| --- | --- | --- |
| Carpeta | ¿Cómo se va a llamar la skill? | El nombre de la carpeta es igual a `name` |
| `name` | ¿Qué nombre corto la identifica? | Obligatorio; de 1 a 64 caracteres; minúsculas, dígitos y guiones (la especificación admite minúsculas Unicode; esta guía, sólo `a-z`, `0-9` y `-`); sin guion al principio ni al final; sin dos guiones seguidos |
| `description` | ¿Qué hace, y en qué pedidos el modelo tendría que elegirla? | Obligatorio; de 1 a 1.024 caracteres; «what the skill does and when to use it» |
| `license` | ¿Con qué licencia se comparte? | Optativo |
| `compatibility` | ¿Necesita un producto, paquetes del sistema o red? | Optativo; de 1 a 500 caracteres; «Most skills do not need» |
| `metadata` | ¿Qué dato propio quiero guardar (ejemplo, versión, autor)? | Optativo; un mapa de texto a texto |
| `allowed-tools` | ¿Qué herramientas puede usar sin pedir permiso? | Optativo y «Experimental»: el soporte varía entre agentes |
| Pasos | ¿Qué hace el agente, en qué orden, y qué pregunta si falta un dato? | Sección recomendada |
| Formato de la salida | ¿Qué forma exacta tiene lo que entrega? | Criterio de esta guía |
| Ejemplo | ¿Cómo se ve una entrada y su salida buena? | Sección recomendada |
| Casos borde | ¿Qué pedidos raros tiene que reconocer, y qué hace con ellos? | Sección recomendada |
| `references/`, `scripts/`, `assets/` | ¿Qué detalle se lee sólo cuando hace falta? | Carpetas opcionales; referencias a un nivel de `SKILL.md` |

**Lista de verificación.**
- [ ] La carpeta se llama igual que `name`.
- [ ] `name` y `description` están, y el verificador de EJ-N11.8 (o `skills-ref`) pasa con 0 errores.
- [ ] La descripción dice qué hace y cuándo usarla.
- [ ] El cuerpo tiene pasos, formato, un ejemplo y casos borde, y menos de 500 líneas.
- [ ] Todo enlace del cuerpo apunta a un archivo dentro de la carpeta, a un nivel.
- [ ] Ningún dato real; el ejemplo va ILUSTRATIVO.

**Fuentes.** EJ-N11.8, `Ejemplos/04-Agentes/07-Skill-Del-Caso/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09). Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: CG-MET, §1 (L39) y §3 (L92-L128). Consultada el 2026-12-09: [Agent Skills, *Specification*](https://agentskills.io/specification) (la página no trae número de versión); su herramienta de referencia, [`skills-ref`](https://github.com/agentskills/agentskills/tree/main/skills-ref), con `skills-ref validate ./my-skill`.

<a id="t-n11-3-2"></a>
### T-N11.3.2 Memoria

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N12.11 (E; ver [T-N11.2.1](#t-n11-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué recuerda un agente entre un mensaje y otro y entre una sesión y otra; las tres formas de memoria que hay que separar (la de la conversación, la que escribe el agente y la que escribe la persona), y cómo se escribe el archivo de memoria del proyecto, `CLAUDE.md`.

**Qué se necesita.** [T-N11.1.1](#t-n11-1-1) (qué entra al contexto) y [T-N11.3.1](#t-n11-3-1).

El modelo no recuerda nada por sí mismo: cada pedido le llega con el texto que el programa le pone delante. Lo que parece memoria es texto que alguien guardó y vuelve a cargar. Separar quién lo escribe y cuándo se carga evita dos errores comunes: esperar que el agente recuerde lo que nadie guardó, y dejar en un archivo que el modelo puede ignorar una regla que tiene que cumplirse siempre. La sección termina con el archivo de memoria del proyecto del caso, que el practicante escribe a mano y versiona en el repositorio.

#### 2. Definición

**¿Qué tiene que recordar el agente entre un mensaje y otro, y entre una sesión y otra?**

**Respuesta: lo que se dijo en esta conversación, lo que aprendió de las correcciones y las reglas del equipo; son tres memorias, que se distinguen por quién las escribe y cuándo se cargan.**

Los tres bloques que siguen ven una cada uno: la de la conversación, la que escribe el agente y la que escribe la persona. El diagrama del final las junta.

**Cuando la persona contesta «sí, borrala» en un segundo pedido, ¿cómo sabe el asistente a qué se refiere ese «sí», si cada llamada al modelo empieza sin nada?**

**Respuesta: por la memoria de la conversación: el historial que el programa guarda entre pedidos y vuelve a poner en el contexto.**

Resuelve que una conversación de varios pasos tenga sentido: el segundo pedido llega con el primero. En una aplicación hecha con Microsoft Agent Framework (MAF; se ve en [T-N11.4.3](#t-n11-4-3)), esa pieza es la `AgentSession`, que guarda el «estado de conversación entre peticiones» (`AIL`, L2125). En otros marcos tiene otro nombre: en el Agents SDK de OpenAI, *Sessions* ([T-N11.4.2](#t-n11-4-2)). **Qué no es:** no es el contexto de una sola corrida ([T-N11.1.1](#t-n11-1-1)); la memoria es una de las fuentes de ese contexto. Y no dura más que la conversación: si nadie la guarda, se pierde al cerrar.

**¿Dónde queda lo que el agente aprendió de una corrección, para que mañana, en una sesión nueva, no repita el error?**

**Respuesta: en la memoria persistente que escribe el propio agente: archivos markdown que guarda y vuelve a leer en las sesiones siguientes.**

CG-GEN la define así: «La **memoria** es un conjunto de archivos markdown que el agente escribe y lee para conservar entre sesiones lo que no está en el código ni en el historial de git» (§4.1, L243-L244). La página oficial de Claude Code la llama *auto memory*: «notes Claude writes itself based on your corrections and preferences». Se carga sola al empezar, con un límite: el índice `MEMORY.md` entra hasta «the first 200 lines or 25KB». Es de un repositorio y de una computadora: la página da su alcance como «Per repository, shared across worktrees» y dice «Auto memory is machine-local». Cada memoria es un archivo con un solo hecho y su porqué (CG-GEN §4.3, L263-L280). Un subagente no la hereda: «Un subagente **no** recibe la memoria automática de la sesión principal» (CG-GEN §7.4, L550). **Qué no es:** no es el historial de git ni el código, que ya están en el repositorio y no se repiten en la memoria (CG-GEN L293).

**¿Qué archivo del repositorio lee el agente al empezar cada sesión, con las reglas que el equipo escribió para todos los que trabajan en el proyecto?**

**Respuesta: el archivo de memoria del proyecto, `CLAUDE.md` en Claude Code (o `AGENTS.md`, la forma que leen otros agentes de código): lo escribe la persona y se carga en cada sesión.**

La página oficial separa las dos memorias por quién escribe: en la fila «Who writes it», «You» para los `CLAUDE.md` y «Claude» para la *auto memory*; los primeros se cargan en «Every session». El del proyecto va en `./CLAUDE.md` o `./.claude/CLAUDE.md` y se comparte con el control de versiones. Resuelve que todos los que trabajan en el repositorio, y el agente de cada uno, partan de las mismas reglas: cómo se compila y se prueba, las convenciones, lo que nunca se hace. CG-GEN lo pone en su tabla con alcance «Cada sesión de ese proyecto» y «se carga siempre» (§3, L216). Claude Code también lee un `AGENTS.md` cuando el repositorio no tiene `CLAUDE.md` (página oficial, «AGENTS.md»), desde la versión 2.1.277: «Reading `AGENTS.md` directly requires Claude Code v2.1.277 or later».

**Qué no es:** no es una configuración que se cumpla a la fuerza. La página oficial lo dice: «Claude treats CLAUDE.md files and auto memory as context. They aren't enforced configuration», y para bloquear una acción remite a un hook ([T-N11.3.3](#t-n11-3-3)). Tampoco es la constitución del ciclo SDD: en la guía 5, la constitución es `.specify/memory/constitution.md` ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)); aquí se ve el mecanismo de la memoria.

Un término de apoyo. **Sesión:** cada vez que se abre el agente de código y se trabaja con él hasta cerrarlo; cada sesión empieza con el contexto vacío, salvo lo que se carga al arrancar.

```mermaid
flowchart LR
  P["Persona"] -- escribe --> C["CLAUDE.md<br/>(memoria del proyecto)"]
  A["Agente de código"] -- escribe --> M["Memoria automática<br/>(MEMORY.md y sus archivos)"]
  C -- "se carga en cada sesión" --> X["Contexto del modelo"]
  M -- "índice al empezar; archivos cuando aplican" --> X
  H["Historial de la conversación"] -- "en cada pedido" --> X
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: el `CLAUDE.md` del caso nombra las reglas del tramo y del bacheo para el agente; recorrer E1 y E2 con un asistente es de [U-N11.4](#u-n11-4) | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | El `CLAUDE.md` deja escritas, una vez, las reglas que el equipo acordó al partir el problema en tareas: cómo se compila, qué no se toca, dónde están las historias | C1, abajo |

En C1 cambia el contenido del archivo, no el mecanismo. Con SDD (línea C), la constitución del ciclo, con las reglas que valen para todas las porciones, es `.specify/memory/constitution.md` ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)); el `CLAUDE.md` o el `AGENTS.md` es la memoria (este tema). Con el desarrollo tradicional (línea B), lleva las convenciones del repositorio y las órdenes de compilar y probar, sin constitución. En los dos, lo escribe la persona y lo lee el agente en cada sesión.

#### 4. Ejemplos concretos

**EJ-N12.11 (E; ver [T-N11.2.1](#t-n11-2-1)).** De este ejemplo, la sección usa sólo la memoria de la conversación. El agente arma un pedido de aprobación en una petición y recibe la decisión en otra; entre las dos, lo único que pasa es la `AgentSession` guardada (`SerializeSessionAsync` / `DeserializeSessionAsync`, `AIX/11-Agente-Con-Aprobacion/README.md`, L9). Su salida con `--fake` está en [T-N11.2.1](#t-n11-2-1), parte 4. El README lo explica: «La primera llamada de la petición 2 lleva el «Borrá Resistencia.» de la 1: llegó por la sesión deserializada, no porque el código lo reenviara» (L58 y L69, Lab-Documentos @ `19fa5b9`). Es la respuesta del primer bloque de la parte 2, vista en una corrida. Usa los datos de su propio ejemplo (localidades), no los del caso vial.

**El formato de una memoria automática.** CG-GEN muestra una memoria de un solo hecho (§4.3, L263-L280): encabezado con `name`, `description` y `metadata.type`, y un cuerpo con la regla, el porqué (`**Why:**`) y cómo aplicarla (`**How to apply:**`). Los tipos son `user`, `feedback`, `project` y `reference` (L282-L289). La escribe el agente cuando la persona lo corrige o le pide recordar algo. Son archivos markdown comunes: «plain markdown you can edit or delete at any time», dice la página oficial, y se abren con la orden `/memory` dentro de una sesión. El practicante la lee y la corrige si quedó mal.

**El archivo de memoria del proyecto del caso** (ILUSTRATIVO: es un modelo de esta guía, no sale de una corrida; que un agente lo siga tal cual queda SIN VERIFICAR). Va en la raíz del repositorio del equipo, como `CLAUDE.md`, y se escribe a mano. Las órdenes y los nombres son los de la guía 1; si el repositorio del equipo usa otros, se cambian.

```markdown
# Proyecto: inventario vial (caso de estudio de las guías)

## Qué es
API y panel para el inventario de una red vial: zonas, rutas, tramos y bacheos.
Arquitectura Clean en .NET: Domain, Application, Infrastructure, WebAPI, Panel y Contracts.
Todos los datos de prueba son ILUSTRATIVOS; nunca se usan datos reales del organismo.

## Cómo se compila y se prueba
- La versión del SDK la fija `global.json`; no la cambies.
- Compilar: `dotnet build`
- Probar: `dotnet test`
- Las versiones de los paquetes están en `Directory.Packages.props`; ningún `.csproj` lleva versión.

## Convenciones
- Las reglas del dominio van en Domain; los casos de uso, en Application.
- Las historias del caso están en `Caso-De-Estudio.md`; para redactar una nueva, usá la skill `redactar-historia-de-usuario`.
- Mensajes de commit en español, en presente: «Agrega el alta de bacheo».

## Reglas que valen siempre
- Toda escritura guarda fecha y autor.
- Antes de dar una tarea por terminada, `dotnet build` y `dotnet test` sin errores.

## Qué no hacer
- No escribir claves ni cadenas de conexión en el repositorio: van en variables de entorno.
- No crear zonas ni rutas: esa operación no existe en esta versión.

## Para saber más
- La constitución del proyecto, si el equipo trabaja con SDD: ver la guía 5.
```

Tres decisiones del ejemplo, que vienen de la página oficial. Tiene menos de 200 líneas, porque la página aconseja «target under 200 lines per CLAUDE.md file». Remite a la skill para redactar historias en lugar de copiar el procedimiento, porque la página dice «If an entry is a multi-step procedure or only matters for one part of the codebase, move it to a skill». Y lleva sólo lo que vale en toda sesión: «build commands, conventions, project layout, "always do X" rules». Que «No escribir claves» se cumpla no lo garantiza este archivo: el modelo lo lee como contexto (segundo «qué no es» de la parte 2); si la regla tiene que valer siempre, se suma un hook ([T-N11.3.3](#t-n11-3-3)).

#### 5. Preguntas guía

- Escribí el `CLAUDE.md` de tu repositorio con las seis partes de la plantilla. ¿Qué orden de compilar y de probar pusiste, y de dónde la sacaste?
  *Pista:* parte 4, el archivo del caso; parte 7, la plantilla y su pregunta por campo.
- En la sesión de ayer corregiste al agente: «las progresivas van en km, con coma decimal». Hoy lo vuelve a hacer mal. ¿Dónde tendría que haber quedado esa corrección, y cómo lo comprobás?
  *Pista:* parte 2, el segundo bloque (qué es la memoria automática y cuánto se carga al empezar); parte 4, el formato de una memoria.
- Tu subagente revisor no respeta una preferencia que el agente principal aprendió la semana pasada, pero sí respeta lo del `CLAUDE.md`. ¿Por qué?
  *Pista:* parte 2, el segundo bloque, la cita de CG-GEN §7.4.
- Un compañero pegó en el `CLAUDE.md` los doce pasos para redactar una historia. ¿Qué le proponés, y con qué frase de la página oficial lo defendés?
  *Pista:* parte 4, las tres decisiones del ejemplo; [T-N11.3.1](#t-n11-3-1), parte 2.
- En EJ-N12.11, ¿qué pasaría con el «sí» de la segunda petición si el código no guardara la `AgentSession`?
  *Pista:* parte 2, el primer bloque; parte 4, la línea citada del README.
- ¿Cuándo no aplica?
  *Pista:* parte 2, el «qué no es» del tercer bloque; [T-N11.3.3](#t-n11-3-3), el bloque del hook.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un `CLAUDE.md` de 600 líneas con la historia del proyecto | Menos de 200 líneas: qué es, cómo se compila y se prueba, convenciones, reglas, qué no hacer |
| «Compilá bien» | La orden exacta, `dotnet build`, y de dónde sale la versión (`global.json`) |
| El procedimiento de redactar historias copiado en el `CLAUDE.md` | Una línea que remite a la skill que lo tiene |
| «Nunca borres la base» sólo en el `CLAUDE.md`, como si se cumpliera solo | La regla en el `CLAUDE.md` para que el modelo la sepa, y un hook si tiene que valer siempre |
| Esperar que el agente recuerde lo de ayer sin saber si lo guardó | Mirar la memoria automática, o escribir la regla en el `CLAUDE.md` si es del equipo |
| Una clave o una cadena de conexión en el `CLAUDE.md` | La variable de entorno nombrada, sin su valor |

**Antipatrones.**
- **El `CLAUDE.md` como diario.** Lo que cambia cada día (en qué está cada tarea) no es del equipo ni vale en toda sesión; va al registro de avance o a la memoria del agente.
- **Dos fuentes para la misma regla.** La misma convención en el `CLAUDE.md`, en una skill y en la constitución, con textos distintos: el modelo recibe las tres y no sabe cuál manda.
- **Confundir quién escribe.** Editar a mano la memoria automática como si fuera del equipo, o esperar que el agente escriba el `CLAUDE.md` del repositorio.

**Puntos clave.**
- El modelo no recuerda: recuerda el texto que el programa le vuelve a poner delante.
- Memoria de la conversación: dura lo que la sesión, salvo que el código la guarde (`AgentSession`).
- Memoria automática: la escribe el agente; se carga al empezar, con límite.
- `CLAUDE.md`: lo escribe la persona, se versiona y se carga en cada sesión; es contexto, no una regla que se cumpla a la fuerza.

#### 7. Anexo

**`Plantilla-CLAUDE.md`** (archivo de la guía, en `Guias/04-Agentes/`). Su esqueleto es el `CLAUDE.md` del caso de la parte 4: las mismas seis secciones, con lo de tu repositorio. Las secciones son criterio de esta guía, contrastadas con la página oficial: el `CLAUDE.md` del proyecto lleva «build and test commands, coding standards, architectural decisions, naming conventions, and common workflows».

| Sección | Pregunta que la completa | De dónde sale |
| --- | --- | --- |
| Qué es | ¿Qué hace el sistema y cómo está partido? | «project layout», «architectural decisions» |
| Cómo se compila y se prueba | ¿Qué órdenes exactas corre cualquiera para compilar y probar, y qué fija las versiones? | «build and test commands» |
| Convenciones | ¿Qué nombres, carpetas y formatos sigue el equipo? | «coding standards», «naming conventions» |
| Reglas que valen siempre | ¿Qué tiene que hacer el agente en toda tarea, sin que se lo pidan? | «"always do X" rules» |
| Qué no hacer | ¿Qué no se hace nunca en este repositorio? | Criterio de esta guía; si tiene que cumplirse a la fuerza, va también a un hook |
| Para saber más | ¿Dónde están la constitución (guía 5), las skills y los documentos largos? | «move it to a skill» |

La forma corta: un título por sección, frases cortas y órdenes en código. Si el repositorio ya tiene un `AGENTS.md` para otros agentes de código, Claude Code lo lee cuando no hay `CLAUDE.md`; con los dos, lee sólo el `CLAUDE.md` (página oficial, «AGENTS.md»).

**Lista de verificación.**
- [ ] El archivo está en la raíz (o en `.claude/`) y versionado.
- [ ] Tiene menos de 200 líneas.
- [ ] Las órdenes de compilar y probar son las que corren, copiadas de una corrida.
- [ ] Ningún procedimiento de varios pasos: remite a una skill.
- [ ] Ninguna clave, contraseña ni dato real.
- [ ] Lo que tiene que cumplirse siempre tiene, además, un hook.

**Fuentes.** EJ-N12.11, `AIX/11-Agente-Con-Aprobacion/README.md` (L9, L58, L69), Lab-Documentos @ `19fa5b9` (ver [T-N11.2.1](#t-n11-2-1)). Lab-Documentos, `19fa5b9`: CG-GEN §3 (L216), §4.1 a §4.3 (L243-L293) y §7.4 (L550); `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md`, L2125. Consultada el 2026-12-09: [Claude Code, *How Claude remembers your project*](https://code.claude.com/docs/en/memory).

<a id="t-n11-3-3"></a>
### T-N11.3.3 Elegir el mecanismo

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N12.13 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir dónde se escribe un comportamiento que el agente tiene que tener: en el prompt de la tarea, en la memoria, en el `CLAUDE.md`, en un hook, en una skill, en un agente definido, en un servidor MCP o en un plugin; y qué es un servidor MCP.

**Qué se necesita.** [T-N11.3.1](#t-n11-3-1), [T-N11.3.2](#t-n11-3-2) y, para el agente definido, [T-N11.2.2](#t-n11-2-2).

Los mecanismos no compiten: cada uno tiene un alcance (cuándo se carga) y una garantía (quién se asegura de que se cumpla). La pregunta que ordena la elección es doble: ¿cuándo tiene que valer?, y ¿alcanza con que el modelo lo sepa, o tiene que cumplirse aunque el modelo no lo haga? La sección termina con una tabla de decisiones para el caso y con EJ-N12.13, un servidor MCP pequeño, para ver qué es «el *de dónde*».

#### 2. Definición

**Para fijar un comportamiento, ¿regla, memoria, `CLAUDE.md`, hook, skill, agente, servidor MCP o plugin?**

**Respuesta: se elige por dos ejes, el alcance (cuándo se carga) y quién garantiza que se cumpla, y casi siempre se combinan varios.**

CG-GEN reúne los ocho mecanismos en dos tablas (§3, L207-L226). Los cuatro primeros son las «Formas de fijar un comportamiento» (el título de §3): regla en el prompt (alcance, «Esa tarea»; la garantiza «El agente»); memoria («El agente, por criterio»); `CLAUDE.md` («El agente; se carga siempre»); hook («El harness, mecánicamente»: *harness* es el agente de código, el programa que ejecuta al modelo). Los otros cuatro «no fijan un comportamiento general pero sí traen instrucciones o conocimiento» (L219): skill, agente definido, servidor MCP y plugin. Y da la regla: «si debe valer siempre y sin excepción, hook; si es una preferencia con criterio («en tal tipo de texto, sí; en el chat, no»), memoria; si es propio de una tarea, regla en el prompt; si es una norma extensa que aplican ciertos roles, skill precargada; si es un cuerpo de conocimiento grande donde hay que buscar, servidor MCP» (L233-L235). CG-MET lo resume en tres preguntas: «El agente es el *quién*, la skill el *cómo* y el MCP el *de dónde*» (§6, L242).

**Qué no es:** no es «ponerlo todo en el prompt». El prompt largo se pierde con la tarea, cuesta contexto cada vez y no garantiza nada.

**Si una regla tiene que cumplirse siempre, aunque el modelo decida otra cosa, ¿quién la hace cumplir?**

**Respuesta: un hook: una orden que el agente de código ejecuta solo, cada vez que ocurre un evento configurado, sin pasar por la decisión del modelo.**

Se escribe en `settings.json`, el archivo de configuración del agente de código, y su alcance es «Cada evento configurado» (CG-GEN, L217). Resuelve lo que ni la memoria ni el `CLAUDE.md` resuelven: la página oficial avisa que esos archivos «aren't enforced configuration» y agrega «To block an action regardless of what Claude decides, use a PreToolUse hook» (el evento que ocurre antes de que se ejecute una herramienta). **Qué no es:** no es una regla escrita en el `CLAUDE.md`, que el modelo lee y puede no seguir. Tampoco sirve para preferencias con criterio, que dependen del caso: un hook no distingue.

**Si los datos o las normas que el agente necesita están en otro programa, ¿cómo los consulta sin copiarlos al prompt ni a una skill?**

**Respuesta: con un servidor MCP: un programa aparte que ofrece herramientas y datos por un protocolo abierto, MCP (*Model Context Protocol*), y que el agente de código usa como cliente.**

La página oficial define MCP como «an open-source standard for connecting AI applications to external systems». CG-GEN, en sus definiciones: MCP es el «Protocolo abierto para que una aplicación de IA use herramientas y datos de un servidor externo», y el servidor MCP, el «Programa que expone *tools* (funciones que el modelo puede llamar) por un transporte» (§10.1, L792-L793). Resuelve el «*de dónde*»: un cuerpo de conocimiento o una base que no entra en el contexto se consulta por partes, y lo pueden usar varios agentes. **Qué no es:** no es una base de datos («el servidor puede tener detrás cualquier almacenamiento»), ni un plugin, que «puede *traer* un servidor MCP» (L792-L793). Y no hace falta si la herramienta la usa sólo tu aplicación: «Si la herramienta la usa sólo tu app, alcanza con un `AIFunction` local» (`AIX/13-Servidor-Y-Cliente-MCP/README.md`, L7). Cómo una aplicación .NET expone sus casos de uso como herramientas es de la guía 6 ([T-N12.5.2](../06-Capa-IA/Capa-IA.md#t-n12-5-2)).

Un término de apoyo. **Plugin:** un paquete que se instala en el agente de código y trae juntos skills, agentes definidos y un servidor MCP; «el contenido es de los demás mecanismos» (CG-GEN, L226).

```mermaid
flowchart TD
  Q{"¿Tiene que valer siempre,<br/>aunque el modelo decida otra cosa?"}
  Q -- sí --> H["Hook"]
  Q -- no --> T{"¿Vale sólo para esta tarea?"}
  T -- sí --> R["Regla en el prompt"]
  T -- no --> S{"¿Es una regla del equipo<br/>para toda sesión?"}
  S -- sí --> C["CLAUDE.md"]
  S -- no --> P{"¿Es una preferencia<br/>aprendida con criterio?"}
  P -- sí --> M["Memoria"]
  P -- no --> K{"¿Qué falta?"}
  K -- "el cómo: un procedimiento" --> SK["Skill"]
  K -- "el quién: un rol con su contexto" --> AG["Agente definido<br/>(con sus skills precargadas)"]
  K -- "el de dónde: datos o normas en otro programa" --> MCP["Servidor MCP"]
```

El diagrama es criterio de esta guía: ordena como una secuencia de preguntas la regla de CG-GEN (L233-L235), y le suma el `CLAUDE.md` y el agente definido, que salen de sus tablas (L216, L224) y de CG-MET (L242). La «skill precargada» de la regla, «una norma extensa que aplican ciertos roles», va en la rama del agente definido: «un agente definido puede precargarlo con `skills:` y entonces rige siempre para ese agente» (CG-GEN, L229-L231).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: las reglas del tramo y del bacheo son las que el equipo reparte entre los mecanismos | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Al partir el trabajo, el equipo decide dónde vive cada regla: las del equipo en el `CLAUDE.md`, los procedimientos en skills, las que no admiten excepción en hooks | C1, abajo |

En C1, con SDD (línea C), cada paso del ciclo usa un mecanismo distinto, y la guía 5 lo muestra paso por paso: la constitución es `.specify/memory/constitution.md` ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)) y el `CLAUDE.md` o el `AGENTS.md`, la memoria ([T-N11.3.2](#t-n11-3-2)); especificar usa una skill, revisar puede hacerlo un subagente ([T-N8.0.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-0-4)). Con el desarrollo tradicional (línea B), el mismo análisis suele quedar en un `CLAUDE.md` y una skill de historias, sin agente: el análisis de escalón de [T-N11.2.1](#t-n11-2-1) suele concluir que no hace falta. El criterio para elegir es el mismo.

#### 4. Ejemplos concretos

**Las decisiones del caso** (ILUSTRATIVO: es una aplicación de la regla de CG-GEN, criterio de esta guía; no salió de una corrida).

| Comportamiento | ¿Cuándo vale? | ¿Quién tiene que garantizarlo? | Mecanismo | Motivo |
| --- | --- | --- | --- | --- |
| Compilar con la versión de `global.json` y correr `dotnet test` antes de terminar | Toda sesión del proyecto | El agente, con lo que lee | `CLAUDE.md` | Es una regla del equipo, corta, para todos |
| No escribir nunca en la base de producción | Siempre, sin excepción | El agente de código, mecánicamente | Hook (y una línea en el `CLAUDE.md`) | Si el modelo se equivoca, el daño no se deshace |
| Redactar historias con «dado, cuando, entonces» | Cuando se pide una historia | El agente decide cargarla | Skill (EJ-N11.8) | Es un procedimiento de varios pasos que se repite |
| Revisar la porción contra sus criterios con un contexto limpio | Cuando se lo invoca | La invocación | Agente definido ([T-N11.2.2](#t-n11-2-2)) | Es un rol con criterio propio: el *quién* |
| Consultar el diccionario de datos completo, que es largo y cambia | Cuando hace falta un dato | El agente de código conecta; el modelo decide llamar | Servidor MCP | Es un cuerpo grande donde hay que buscar: el *de dónde* |
| En esta tarea, no tocar el proyecto del panel | Esta tarea | El agente | Regla en el prompt | No vale para la tarea siguiente |
| La persona prefiere las respuestas con la orden primero | Toda sesión de esa persona, en ese repositorio y esa computadora | El agente, por criterio | Memoria | Es una preferencia con criterio, de una persona, no del equipo; si vale para todos sus proyectos, va en su `~/.claude/CLAUDE.md` |

**EJ-N12.13 (E).** Demuestra qué es un servidor MCP: una aplicación .NET publica una herramienta de sólo lectura, `listar_localidades`, por MCP, y un cliente en el mismo proceso la monta para el modelo, con una lista de permitidos por nombre, porque todo lo que manda el servidor se trata como no confiable (README, L7-L23). Precondiciones: el clon del repositorio público Lab-Documentos y Docker con la imagen del SDK de .NET 10.0.403; `ModelContextProtocol.AspNetCore` 2.3.0, que fija el `Directory.Packages.props` de `AIX/`; sin modelo, con `--fake`. Resultado esperado: el que registra su README, «Qué observar» (L50-L64), y su corrida contra el modelo, del 2026-10-29, con el servidor Ollama local 0.40.11 y el modelo `qwen3.5:4b` (L111). Dónde: `AIX/13-Servidor-Y-Cliente-MCP/`, Lab-Documentos @ `19fa5b9`. Usa los datos de su propio ejemplo (localidades), no los del caso vial.

Lo que la sección usa de él son las tres primeras líneas de la «Salida esperada con `--fake` (el puerto cambia en cada corrida)» del README (L50), que muestran las dos puntas, el servidor que anuncia y el cliente que monta (L53-L55):

```text
servidor MCP en loopback (puerto 35533); anuncia: listar_localidades
protocolo MCP negociado: 2026-07-28
cliente: monta listar_localidades; descarta nada
```

*Loopback* es la dirección de red de la propia computadora: nadie de afuera llega al servidor. El protocolo negociado es la versión de MCP que acordaron cliente y servidor al conectarse. El README es claro en su límite: «Ninguna de las tres cosas es control de acceso. El servidor no autentica a nadie» (L16). Las órdenes para correrlo están en el README, «Cómo se corre» (L29-L44). Usan la etiqueta `mcr.microsoft.com/dotnet/sdk:10.0`, sin versión de parche, pero la corrida registrada fue con el SDK 10.0.403, el de estas guías (`AIL`, L18); la imagen va fijada en esa versión, como en [T-N11.1.2](#t-n11-1-2), parte 4. La orden a mano del README, con la imagen fijada, desde la carpeta de esa guía:

```bash
docker run --rm -u 1000:1000 -e HOME=/tmp -v "$PWD/Examples":/src -w /src/13-Servidor-Y-Cliente-MCP \
  mcr.microsoft.com/dotnet/sdk:10.0.403 sh -c 'dotnet test --filter "Category!=LLM" && dotnet run -- --fake --verificar'
```

#### 5. Preguntas guía

- Para tu repositorio, elegí el mecanismo de cada una de estas reglas y escribí el motivo: «las fechas se guardan en UTC», «nunca hacer push a `main`», «para revisar una porción, abrir un revisor con contexto limpio», «hoy, sólo tocar el proyecto Domain».
  *Pista:* parte 2, el primer bloque (la regla de CG-GEN); parte 4, la tabla de decisiones; parte 7, la plantilla.
- ¿Cuándo no conviene una skill?
  *Pista:* parte 2, el primer bloque, la primera condición de la regla de CG-GEN, y el bloque del hook.
- Un compañero escribió en el `CLAUDE.md` «NUNCA borres la carpeta `Ejemplos/`», en mayúsculas, y el agente la borró igual. ¿Qué falló, y qué le proponés?
  *Pista:* parte 2, el bloque del hook, la cita de la página oficial.
- El equipo quiere que tres agentes de código distintos consulten el mismo diccionario de datos, que cambia cada semana. ¿Skill o servidor MCP? ¿Qué gana y qué pierde cada uno?
  *Pista:* parte 2, el bloque del servidor MCP; [T-N11.3.1](#t-n11-3-1), parte 4, el límite de sincronizar una skill.
- En EJ-N12.13, el servidor anuncia herramientas y el cliente decide cuáles monta. ¿Por qué no alcanza con confiar en lo que el servidor dice de sí mismo?
  *Pista:* parte 4, EJ-N12.13, «Qué demuestra» (README, L18-L23).
- ¿Cuándo no aplica?
  *Pista:* parte 1, la pregunta doble; [U-N11.2](#u-n11-2), si la tarea no usa un agente.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Todo en un prompt largo que se pega en cada tarea | Cada regla en su mecanismo, con su alcance |
| Una regla sin excepción sólo en el `CLAUDE.md` | La regla en el `CLAUDE.md` y un hook que la hace cumplir |
| Un hook para una preferencia con criterio («en el chat, no») | Una memoria, que el agente aplica con criterio |
| Un servidor MCP para una función que usa sólo tu aplicación | La herramienta local; MCP cuando otro proceso la necesita |
| «Usamos MCP porque es lo nuevo» | La decisión con su motivo: el *de dónde* está en otro programa y es grande |
| La misma regla en tres mecanismos, con textos distintos | Un dueño por regla; los demás remiten |

**Antipatrones.**
- **Elegir por la herramienta y no por el comportamiento.** Primero se dice qué tiene que pasar y cuándo; después, el mecanismo.
- **Confiar en el modelo para lo que no admite error.** La memoria, el `CLAUDE.md` y la skill son contexto; el modelo puede no seguirlos.
- **Exponer por MCP sin pensar quién llama.** EJ-N12.13 lo acota a loopback y a una lectura; publicar una escritura o salir de la computadora pide autorización, que ese ejemplo no enseña.

**Puntos clave.**
- Dos ejes: cuándo vale y quién lo garantiza.
- Hook y permiso: lo que se cumple aunque el modelo decida otra cosa; los dos los aplica el agente de código, mecánicamente.
- Skill, el *cómo*; agente definido, el *quién*; servidor MCP, el *de dónde*.
- Los mecanismos se combinan; cada regla tiene un solo dueño.

#### 7. Anexo

**La decisión con su motivo** (el artefacto del tema; no tiene archivo propio, se comenta aquí). Una fila por comportamiento, como la tabla de la parte 4.

| Campo | Pregunta que lo completa |
| --- | --- |
| Comportamiento | ¿Qué tiene que hacer o no hacer el agente, dicho de modo que se pueda observar? |
| ¿Cuándo vale? | ¿En esta tarea, en toda sesión del proyecto, en las sesiones de una persona, sólo cuando se pide algo, o siempre? |
| ¿Quién lo garantiza? | ¿Alcanza con que el modelo lo sepa, o tiene que cumplirse aunque el modelo decida otra cosa? |
| Mecanismo | ¿Regla, memoria, `CLAUDE.md`, hook, skill, agente definido, servidor MCP o plugin? |
| Motivo | ¿Qué regla de la parte 2 lo decide? |
| Dónde queda escrito | ¿En qué archivo del repositorio (o de la configuración) está, para que otro lo encuentre? |

**Lista de verificación.**
- [ ] Cada comportamiento tiene un solo mecanismo dueño.
- [ ] Lo que no admite excepción tiene un hook.
- [ ] Ningún procedimiento de varios pasos quedó en el `CLAUDE.md`.
- [ ] Ningún servidor MCP se agregó para algo que usa sólo una aplicación.
- [ ] Cada fila dice dónde queda escrito el mecanismo.

**Fuentes.** EJ-N12.13, `AIX/13-Servidor-Y-Cliente-MCP/README.md` (L7-L23, L29-L64, L111), Lab-Documentos @ `19fa5b9`. Lab-Documentos, `19fa5b9`: CG-GEN §3 (L207-L235) y §10.1 (L792-L793); CG-MET §6 (L242); `Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md` (L18, L4635, L4776) y `AIX/Directory.Packages.props`. Consultadas el 2026-12-09: [Model Context Protocol, *What is the Model Context Protocol (MCP)?*](https://modelcontextprotocol.io/docs/getting-started/intro); [Claude Code, *How Claude remembers your project*](https://code.claude.com/docs/en/memory) (ver [T-N11.3.2](#t-n11-3-2)).

<a id="t-n11-3-4"></a>
### T-N11.3.4 El prompt estructurado

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.17 (AC, construido y corrido)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir una sola vez, en un archivo, un pedido que se le hace al agente siempre con la misma forma: un rol, un contexto, una tarea, un formato de la salida y los argumentos que cambian de una vez a otra. También, cómo se le pasan esos argumentos, qué texto le llega al agente, qué pasa si uno no viene y quién puede invocarlo en tres agentes de código.

**Qué se necesita.** [T-N11.3.1](#t-n11-3-1), para la skill y el encabezado YAML; [T-N11.3.3](#t-n11-3-3), para la regla escrita en el prompt de una tarea. Para correr el ejemplo, Docker o Python 3.13.

Entre el pedido que se escribe en el chat y la skill hay un escalón intermedio: el prompt estructurado, un archivo Markdown suelto que se guarda en el repositorio y se invoca por su nombre, con argumentos. Sirve para el pedido que se repite igual y cambia en dos o tres datos: resumir las inspecciones de un tramo, preparar el pedido de cambios de una rama, revisar una historia contra la lista del equipo. Le sirve al practicante, que deja de redactarlo de nuevo, y al equipo, que lo versiona y lo usa igual. La guía 5 lo encuentra empaquetado en cada paso de Spec Kit ([U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0)). La sección termina con EJ-N11.17, que lo arma sin modelo y muestra el texto exacto que le llegaría al agente.

#### 2. Definición

**Un pedido que se le hace al agente todas las semanas, con el mismo rol, el mismo formato y sólo dos datos que cambian, ¿cómo se escribe una vez para no redactarlo cada vez?**

**Respuesta: con un prompt estructurado: un archivo Markdown, fuera de una skill, con un rol, un contexto, una tarea, el formato de la salida y los argumentos que recibe, que se invoca por su nombre.**

Las cinco partes son criterio de esta guía, no de un agente de código: el cuerpo es texto Markdown libre. Cada parte responde una pregunta que, si queda sin escribir, el modelo contesta por su cuenta: el **rol**, desde dónde mira («un inspector vial»); el **contexto**, qué datos tiene y qué hace cuando falta uno; la **tarea**, qué se pide, con los huecos de los argumentos; el **formato de la salida**, la forma exacta de la respuesta; los **argumentos**, qué datos cambian de una vez a otra, declarados en el encabezado. Resuelve el problema del pedido que se repite: escrito a mano, cada vez sale un poco distinto, y la respuesta también.

**Qué no es:** no es el pedido suelto, la «regla en el prompt» de [T-N11.3.3](#t-n11-3-3), que se escribe para esa tarea y se pierde con ella: el prompt estructurado tiene forma fija y se guarda para volver a usarlo. Tampoco es la skill de [T-N11.3.1](#t-n11-3-1): la skill es una carpeta con un `SKILL.md` y sus archivos de apoyo (`references/`, `scripts/`), y el prompt estructurado es un solo archivo, sin carpeta. La página de Claude Code lo dice así: «Prefer a skill for new work, since skills also support supporting files». Esa es la diferencia que queda: en Claude Code, desde que los comandos se fusionaron con las skills, los dos se invocan igual (tercer bloque).

**Si el mismo pedido sirve para cualquier tramo y cualquier fecha, ¿cómo se dejan esos datos como huecos que se llenan al invocarlo, y qué pasa si la persona se olvida de uno?**

**Respuesta: con marcadores en el texto, que el agente de código reemplaza por lo que la persona escribe después del nombre, antes de mandarle el texto al modelo.**

En Claude Code, los marcadores son tres: `$ARGUMENTS`, todo lo escrito tal cual; `$N` (o `$ARGUMENTS[N]`), el argumento N contando desde 0; y `$nombre`, un argumento declarado en el campo `arguments` del encabezado, que «Accepts a space-separated string or a YAML list. Names map to argument positions in order». Los argumentos se separan como en una consola: «wrap multi-word values in quotes to pass them as a single argument», así que `"Ruta 12 km 30" 2026-11-30` son dos argumentos y no cinco. Si se pasan argumentos y ningún marcador recibe uno, «Claude Code appends `ARGUMENTS: <your input>` to the end of the skill content». El campo `argument-hint` es la «Hint shown during autocomplete to indicate expected arguments».

Lo que pasa si falta uno lo dice la misma página: «An indexed placeholder with no corresponding argument, such as `$2` when only one argument was passed, stays in the content unchanged. A named placeholder from the `arguments` frontmatter with no matching argument expands to an empty string». En la parte leída de esa página, la de los argumentos, no se describe ningún rechazo ni ninguna pregunta a la persona: de esa regla se deduce que el texto se arma con el hueco, y no se comprobó con Claude Code (parte 4). Codex usa `$1` a `$9`, `$ARGUMENTS` y nombres en mayúsculas con `NOMBRE=valor`. Ojo con los indexados: en Codex, «`$1` through `$9` expand from space-separated arguments», así que `$1` es el primer argumento; en Claude Code, que cuenta desde 0, `$1` es el segundo. Un prompt que pasa de un agente al otro con `$1` cambia de dato sin aviso; los marcadores con nombre no tienen ese problema. Sobre el que falta, la página de Codex dice «Supply required arguments» y, en su ejemplo, «skip either argument when you don’t need it», pero no dice cuáles son obligatorios ni qué le llega al modelo cuando uno no viene (en la página leída, la de los prompts personalizados). GitHub Copilot en VS Code usa `${input:nombre}`, y de esos marcadores su página dice: «Most language models understand this syntax and will prompt for these inputs»: según la página, el dato lo pide el modelo, no el agente de código.

**Qué no es:** no es el parámetro de una herramienta ([T-N11.1.2](#t-n11-1-2)). El parámetro tiene un tipo y el código lo recibe y puede rechazarlo; el marcador es un reemplazo de texto, y lo que llega al modelo es una frase, con el dato o sin él. Si el pedido necesita que un dato venga sí o sí, eso no lo garantiza el marcador: lo garantiza un control fuera del modelo, como el de EJ-N11.17 (parte 4).

**Un pedido guardado, ¿lo corre sólo la persona que escribe su nombre, o también el modelo cuando cree que corresponde?**

**Respuesta: depende del agente de código: en Claude Code, los dos, salvo que el encabezado lo impida con `disable-model-invocation: true`; en Codex, sólo la persona; en Copilot, la página dice que lo invoca la persona a mano, y no dice si el modelo puede.**

La documentación de Claude Code, consultada el 2026-12-10, dice: «Custom commands have been merged into skills. Your existing `.claude/commands/` files keep working. Claude can invoke them without you typing the command». El archivo `.claude/commands/deploy.md` crea la orden `/deploy`, la misma que crearía la skill `.claude/skills/deploy/SKILL.md`; si existen los dos, gana la skill. Para que el modelo no lo corra solo: «`disable-model-invocation: true`: Claude can't invoke the skill on its own. Use this for workflows with side effects or that you want to control timing». La tabla resume lo leído en las tres páginas oficiales (parte 7):

| Agente de código | Dónde va el archivo | Quién lo invoca | Argumentos |
| --- | --- | --- | --- |
| Claude Code | `.claude/commands/<nombre>.md`, en el repositorio; se invoca con `/<nombre>` | La persona; también el modelo, salvo con `disable-model-invocation: true` | `$ARGUMENTS`, `$N`, `$nombre`; el indexado que falta queda literal y el nombrado, vacío |
| Codex | `~/.codex/prompts/<nombre>.md`, en la computadora de quien lo usa: «they're not shared through your repository»; se invoca con `/prompts:<nombre>` | Sólo la persona: «Custom prompts require explicit invocation» | `$1` a `$9` (`$1` es el primero, no el segundo como en Claude Code), `$ARGUMENTS`, `$NOMBRE` con `NOMBRE=valor`; la página leída no dice qué pasa con uno que falta |
| GitHub Copilot en VS Code | `.github/prompts/<nombre>.prompt.md`, en el repositorio | La persona: «you invoke prompt files manually in chat»; la página leída no dice si el modelo puede invocarlo | `${input:nombre}` o `${input:nombre:texto de ayuda}`; según la página, la mayoría de los modelos pide el dato |

Las tres páginas muestran el mismo movimiento: el prompt estructurado se está acercando a la skill. Claude Code fusionó los comandos con las skills; Codex dice «Custom prompts are deprecated. Use skills for reusable instructions»; y VS Code avisa que el *Local harness*, el modo en el que corren los *prompt files*, «is deprecated and will be removed in February 2027». Por eso esta guía escribe el prompt estructurado con la forma que la skill acepta (el encabezado YAML y un cuerpo Markdown). En Claude Code, el archivo de comando acepta el mismo encabezado «except `name` and `paths`», y pasarlo a skill es moverlo, no reescribirlo: «convert the command to a skill. For example, move `.claude/commands/deploy.md` to `.claude/skills/deploy/SKILL.md`. The folder name becomes the command, so you still type `/deploy`».

**Qué no es:** no es la elección por descripción de la skill ([T-N11.3.1](#t-n11-3-1), parte 2), aunque en Claude Code ahora se parezcan: lo que se decide aquí es si el modelo puede correrlo sin que la persona lo pida, y para un pedido con efectos (mandar un mensaje, publicar) la respuesta de esta guía es que no.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: el prompt de EJ-N11.17 resume las inspecciones de un tramo, con los tramos de E1 y los baches que registra E2. Recorrer E1 y E2 con un asistente de consola es de [U-N11.4](#u-n11-4) | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | El equipo guarda como prompts estructurados los pedidos que repite al partir el trabajo (resumir lo relevado, revisar una historia contra la lista del equipo), con el formato de la salida fijo, y los versiona con el repositorio | C1, abajo |

En C1, el contexto del método (marco, [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), cambia quién escribe el prompt. Con el desarrollo tradicional (línea B), el equipo lo escribe a mano, como EJ-N11.17. Con SDD (línea C), Spec Kit trae cada paso del ciclo empaquetado, lo instala `specify init`, y la guía 5 lo usa sin escribirlo ([U-N8.0](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-0)). Con Claude Code llega como skill, en `.claude/skills/speckit-<comando>/SKILL.md`, con su carpeta; lo que se aprende aquí (las cinco partes y los marcadores) sirve para leerla.

#### 4. Ejemplos concretos

**EJ-N11.17 (AC, construido y corrido).** Demuestra un prompt estructurado del caso, `resumir-inspeccion`, con su encabezado y sus cinco partes; cómo se le pasan los argumentos y qué texto le llega al agente; quién puede invocarlo; y la falla provocada, un argumento que falta. Corre sin modelo, con un cliente guionado (un programa que hace lo que el agente de código hace antes de llamar al modelo y muestra el resultado, sin llamarlo). Precondiciones: el entorno de EJ-N11.8 ([T-N11.3.1](#t-n11-3-1), parte 4): Docker con la imagen `python:3.13.18-slim`, o Python 3.13 instalado; sin paquetes y sin modelo. Resultado esperado: con los dos argumentos, el texto se arma, el control del ejemplo pasa y la orden sale con 0; sin la fecha, el control no pasa y sale con 1; si lo pidiera el modelo, otro control del ejemplo lo bloquea y sale con 2. Dónde: `Ejemplos/04-Agentes/09-Prompt-Estructurado/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-10). Todos los datos son ILUSTRATIVOS.

La carpeta:

```text
09-Prompt-Estructurado/
├── prompts/
│   └── resumir-inspeccion.md
├── cliente_guionado.py
├── corrida.sh
├── README.md
└── SALIDA.md
```

**El archivo que se escribe a mano: `prompts/resumir-inspeccion.md`.** En un proyecto con Claude Code va en `.claude/commands/resumir-inspeccion.md` y se invoca con `/resumir-inspeccion "Ruta 12 km 30" 2026-11-30`. `argument-hint` va entre comillas porque `[tramo] [fecha …]` sin comillas no es YAML válido, y un encabezado roto no da error: la página de Claude Code dice «If the YAML between the markers doesn't parse, the skill still loads with no fields set». Se perderían `disable-model-invocation` y `arguments`; por las reglas de la parte 2, el modelo podría pedirlo y `$tramo` dejaría de ser un marcador (deducción de la página, no comprobada con Claude Code).

```markdown
---
description: Resume las inspecciones de un tramo en una fecha y separa los baches que piden obra de los que piden seguimiento.
argument-hint: "[tramo] [fecha AAAA-MM-DD]"
arguments: [tramo, fecha]
disable-model-invocation: true
---

## Rol

Sos un inspector vial con experiencia en el mantenimiento de calzadas. Respondés en español, con frases cortas, y no inventás datos.

## Contexto

Trabajás sobre el inventario vial del caso de estudio; los datos son ILUSTRATIVOS. Cada inspección tiene un tramo, una fecha, los baches que se vieron, con su severidad (leve, media o grave), y quién inspeccionó. Si un dato no está en el inventario, escribís «sin dato».

## Tarea

Resumí las inspecciones del tramo $tramo hechas el $fecha. Los baches graves piden obra; los medios, seguimiento; los leves no se listan.

## Formato de la salida

1. Una línea de título: «Tramo <tramo> · <fecha>».
2. Una tabla con las columnas Bache, Severidad y Qué pide.
3. Una línea final con la cantidad de baches graves.

Nada más fuera de esos tres elementos.
```

Tres decisiones del archivo. La tarea usa los marcadores con nombre (`$tramo`, `$fecha`) y no los indexados (`$0`, `$1`): se leen mejor, y el nombre dice qué falta cuando falta. El contexto dice qué hacer con un dato ausente («sin dato»), porque el modelo, si no se le dice, completa. Y `disable-model-invocation: true`, porque el resumen lo pide la persona cuando tiene la fecha: el modelo no tiene de dónde sacarla.

**El cliente guionado: `cliente_guionado.py`.** Se escribió para este ejemplo, sólo con la biblioteca estándar de Python, y sigue las reglas de reemplazo de la documentación de Claude Code (parte 2, segundo bloque). La función que reemplaza los marcadores:

```python
def expandir(cuerpo, nombres, crudo):
    """Reemplaza los marcadores. Devuelve el texto y lo que pasó con cada uno."""
    args = shlex.split(crudo)
    recibio = False
    faltan = []

    def reemplazar(m):
        nonlocal recibio
        marca = m.group(1)
        if marca == "ARGUMENTS":
            recibio = True
            return crudo
        indice = m.group(2) or m.group(3)
        if indice is not None:
            n = int(indice)
            if n < len(args):
                recibio = True
                return args[n]
            faltan.append(f"${marca} (posición {n}: queda el texto literal)")
            return m.group(0)
        if marca in nombres:
            recibio = True  # un marcador con nombre cuenta aunque quede vacío
            n = nombres.index(marca)
            if n < len(args):
                return args[n]
            faltan.append(f"${marca} (posición {n}: queda vacío)")
            return ""
        return m.group(0)  # un $algo que no es marcador no se toca

    patron = re.compile(r"\$(ARGUMENTS\[(\d+)\]|ARGUMENTS|(\d+)|[A-Za-z_][A-Za-z0-9_]*)")
    texto = patron.sub(reemplazar, cuerpo)
    if crudo.strip() and not recibio:
        texto = texto.rstrip("\n") + f"\n\nARGUMENTS: {crudo}\n"
    return texto, args, faltan
# … (la lectura del encabezado, el bloqueo del modelo y el control, en el archivo)
```

`shlex.split` separa los argumentos como una consola: lo que va entre comillas es uno solo. El control del final (si `faltan` no está vacía, sale con 1) es de este ejemplo, no del agente de código.

**Paso 1: las tres corridas.** Desde la carpeta `09-Prompt-Estructurado/`, con la carpeta montada en sólo lectura:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  sh corrida.sh
```

`corrida.sh` corre el cliente tres veces. Con Python 3.13 instalado, una sola corrida es `python cliente_guionado.py prompts/resumir-inspeccion.md --argumentos '"Ruta 12 km 30" 2026-11-30'`: `--argumentos` es lo que la persona escribe después del nombre, tal cual, y `--quien modelo` simula que lo invoca el modelo. La primera corrida es la persona con los dos argumentos. Lo que imprimió, tal como lo registra `SALIDA.md` (la línea `[rc=…]` la agrega `corrida.sh`: es el código de salida):

```text
$ python cliente_guionado.py prompts/resumir-inspeccion.md --argumentos '"Ruta 12 km 30" 2026-11-30'
Archivo: prompts/resumir-inspeccion.md
Orden: /resumir-inspeccion "Ruta 12 km 30" 2026-11-30
Quién invoca: persona
  description: Resume las inspecciones de un tramo en una fecha y separa los baches que piden obra de los que piden seguimiento.
  argument-hint: [tramo] [fecha AAAA-MM-DD]
  arguments: ['tramo', 'fecha']
  disable-model-invocation: true
Argumentos separados: ['Ruta 12 km 30', '2026-11-30']
  $tramo = «Ruta 12 km 30»
  $fecha = «2026-11-30»
----- texto que le llega al agente -----
## Rol
…
## Tarea

Resumí las inspecciones del tramo Ruta 12 km 30 hechas el 2026-11-30. Los baches graves piden obra; los medios, seguimiento; los leves no se listan.
…
----- fin del texto -----
Caracteres: 815
CONTROL DEL EJEMPLO: PASA (todos los argumentos vinieron).
[rc=0]
```

Las comillas hicieron de «Ruta 12 km 30» un solo argumento. El cliente le pasa al agente el cuerpo, sin el encabezado, con 815 caracteres; el rol, el contexto y el formato llegan iguales al archivo (los `…` son de esta sección; el texto entero está en `SALIDA.md`).

**Paso 2: la falla provocada, sin la fecha.** La misma orden con `--argumentos '"Ruta 12 km 30"'`:

```text
Argumentos separados: ['Ruta 12 km 30']
  $tramo = «Ruta 12 km 30»
  $fecha = «» (no vino)
----- texto que le llega al agente -----
…
Resumí las inspecciones del tramo Ruta 12 km 30 hechas el . Los baches graves piden obra; los medios, seguimiento; los leves no se listan.
…
----- fin del texto -----
Caracteres: 805
CONTROL DEL EJEMPLO: NO PASA. Falta:
  - $fecha (posición 1: queda vacío)
Según su documentación, Claude Code mandaría este texto igual.
[rc=1]
```

`$fecha` es un marcador con nombre, así que queda vacío, como dice la documentación, y la tarea queda «hechas el .». El rechazo es el control de este ejemplo. Lo que haría el agente real con ese texto (preguntar la fecha, suponer una o resumir todas) queda SIN VERIFICAR: esa corrida necesita un modelo y no está en la carpeta.

**Paso 3: si el modelo lo pidiera.** La orden con `--quien modelo` y los dos argumentos:

```text
Quién invoca: modelo
…
BLOQUEADO: disable-model-invocation: true. Sólo la persona lo corre, escribiendo /resumir-inspeccion.
No se armó ningún texto para el modelo.
[rc=2]
```

El bloqueo y el rc 2 son un control de este ejemplo, como el rc 1. Según la página, en Claude Code ni siquiera se llega a ese punto: con `disable-model-invocation: true`, su tabla dice que Claude lo invoca «Not on its own» y que queda la «Description not in context, full skill loads when invoked»; el modelo no tiene la descripción a la vista para pedirlo. No se corrió Claude Code: eso queda SIN VERIFICAR.

**Lo que no se comprobó.** Que Claude Code arme el mismo texto: el cliente sigue la documentación, pero no se corrió Claude Code, y en especial que al modelo le llegue sólo el cuerpo, sin el encabezado, queda SIN VERIFICAR. Que el modelo respete el formato de la salida: el prompt lo pide, y sólo una corrida con modelo lo muestra. El cliente lee el YAML que usa este archivo (`clave: valor` en una línea, una lista `[a, b]` y un texto entre comillas), no cualquier YAML.

#### 5. Preguntas guía

- El equipo pide cada lunes «la lista de los bacheos pendientes de una zona, ordenados por fecha». Escribí el prompt estructurado: el encabezado, con sus argumentos, y las cinco partes. ¿Qué dato tiene que ser argumento y cuál va fijo en el contexto?
  *Pista:* parte 2, el primer bloque (las cinco partes); parte 4, el archivo de EJ-N11.17 y sus tres decisiones; parte 7, la plantilla.
- En Claude Code, un compañero escribe en la tarea «del tramo $0 hechas el $1» y se olvida la fecha. ¿Qué texto le llega al modelo, y en qué cambia frente a `$fecha`?
  *Pista:* parte 2, el segundo bloque, la cita sobre el marcador que falta; parte 4, el código de `expandir`.
- Tu prompt estructurado publica un mensaje en el canal del equipo. En Claude Code, ¿quién puede correrlo hoy, y qué línea agregás para que sólo lo corra la persona?
  *Pista:* parte 2, el tercer bloque, la cita de la fusión y la de `disable-model-invocation`; parte 4, el paso 3.
- El prompt de un compañero pasa el control de EJ-N11.17 con los dos argumentos. ¿Qué te falta para decir que el prompt sirve?
  *Pista:* parte 4, «Lo que no se comprobó».
- El pedido creció: ahora necesita el diccionario de datos y una lista de severidades que el modelo consulta a veces. ¿Sigue siendo un prompt estructurado, o ya es una skill?
  *Pista:* parte 2, el «qué no es» del primer bloque; [T-N11.3.1](#t-n11-3-1), parte 2, la carga progresiva.
- ¿Cuándo no aplica?
  *Pista:* parte 2, el «qué no es» del primer bloque (el pedido que no se repite); [T-N11.3.3](#t-n11-3-3), parte 2, la regla de qué mecanismo garantiza qué.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Resumí las inspecciones de la Ruta 12 del 30 de noviembre», guardado así | «Resumí las inspecciones del tramo $tramo hechas el $fecha», con `arguments: [tramo, fecha]` |
| Sin formato de la salida: cada vez vuelve una forma distinta | El formato numerado, con «Nada más fuera de esos tres elementos» |
| El contexto no dice qué hacer si falta un dato | «Si un dato no está en el inventario, escribís «sin dato»» |
| `$0` y `$1` en un pedido de dos datos con significado | `$tramo` y `$fecha`: el nombre dice qué falta |
| Un prompt de Codex copiado a Claude Code con `$1` y `$2` sin cambiarlos | Cada indexado se baja en uno (`$0` y `$1`), o mejor, se pasan a nombres declarados en `arguments` |
| Un pedido con efectos que el modelo puede correr solo | `disable-model-invocation: true` en Claude Code |
| «El prompt anda: lo armé y no dio error» | «El texto se arma con todos los argumentos; la respuesta se prueba con un agente y un modelo, y se registra con su fecha» |

**Antipatrones.**
- **Confiar en el marcador para un dato obligatorio.** El agente de código manda el texto con el hueco; si el dato no puede faltar, hace falta un control que no dependa del modelo.
- **El prompt estructurado como regla de siempre.** Lo que tiene que valer en toda sesión va en el `CLAUDE.md` o en un hook ([T-N11.3.3](#t-n11-3-3)), no en un pedido que alguien tiene que acordarse de invocar.
- **Crecer el archivo hasta que sea una skill sin carpeta.** Si necesita archivos de apoyo, ya es una skill ([T-N11.3.1](#t-n11-3-1)).
- **Datos reales en el contexto.** El contexto lo lee el modelo cada vez: va con datos del conjunto de ejemplo, marcados ILUSTRATIVOS.

**Puntos clave.**
- Un prompt estructurado es un archivo: rol, contexto, tarea, formato de la salida y argumentos.
- Lo que lo separa de la skill es la carpeta con `SKILL.md`; en Claude Code, la invocación ya es la misma.
- El marcador que falta no frena el pedido: en Claude Code, el nombrado queda vacío y el indexado, literal.
- Quién puede invocarlo depende del agente; en Claude Code, se cierra con `disable-model-invocation: true`.
- El texto que llega al agente se comprueba sin modelo; la respuesta, sólo con un modelo.

#### 7. Anexo

**El prompt estructurado** (el artefacto del tema; no tiene archivo propio, se comenta aquí). Los campos del encabezado son los de la documentación de Claude Code; las cinco partes del cuerpo, criterio de esta guía.

| Campo | Pregunta que lo completa | Regla |
| --- | --- | --- |
| Nombre del archivo | ¿Con qué orden lo va a invocar la persona? | `.claude/commands/<nombre>.md` crea `/<nombre>`; si hay una skill con el mismo nombre, gana la skill |
| `description` | ¿Qué hace, en una frase? | Dos caras: sin `disable-model-invocation`, «Claude uses this to decide when to apply the skill»; con `true`, «Description not in context», y el modelo no la usa |
| `argument-hint` | ¿Qué escribe la persona después del nombre? | Se muestra al autocompletar; entre comillas si lleva corchetes: si el YAML no se lee, el archivo carga «with no fields set», sin aviso |
| `arguments` | ¿Qué datos cambian de una vez a otra, y en qué orden? | Una lista YAML o nombres separados por espacio; se asignan por posición |
| `disable-model-invocation` | ¿Puede el modelo correrlo sin que la persona lo pida? | `true` si tiene efectos o si el modelo no tiene los datos |
| Rol | ¿Desde dónde mira el modelo, y en qué idioma y tono responde? | Criterio de esta guía |
| Contexto | ¿Qué datos tiene, y qué hace si falta uno? | Criterio de esta guía |
| Tarea | ¿Qué se pide, con qué marcadores? | Cada marcador es un argumento declarado |
| Formato de la salida | ¿Qué forma exacta tiene la respuesta, y qué no va? | Criterio de esta guía |

**Lista de verificación.**
- [ ] Es un solo archivo, sin archivos de apoyo; si los necesita, es una skill.
- [ ] Cada dato que cambia es un argumento declarado y tiene su marcador en la tarea.
- [ ] El contexto dice qué hacer con un dato ausente.
- [ ] El formato de la salida es exacto y dice qué no va.
- [ ] Si tiene efectos, el modelo no puede invocarlo solo.
- [ ] El texto armado se miró con todos los argumentos y con uno de menos.
- [ ] Ningún dato real; los del ejemplo van ILUSTRATIVOS.

**Fuentes.** EJ-N11.17, `Ejemplos/04-Agentes/09-Prompt-Estructurado/` (`README.md` y `SALIDA.md`, corrida del 2026-12-10). Consultadas el 2026-12-10: [Claude Code, *Extend Claude with skills*](https://code.claude.com/docs/en/skills) (la fusión de los comandos y el paso de comando a skill, los marcadores, el encabezado que no se lee, `description`, `arguments`, `argument-hint` y `disable-model-invocation`); [Codex, prompts personalizados](https://learn.chatgpt.com/docs/custom-prompts); [Visual Studio Code, archivos de prompt de GitHub Copilot](https://code.visualstudio.com/docs/copilot/customization/prompt-files). Gemini CLI y otros agentes de código no se consultaron.

<a id="u-n11-4"></a>
## U-N11.4 Frameworks para construir agentes con código

Marca PPS: sin fuente en el Plan



**Qué es.** Hasta [U-N11.3](#u-n11-3) las piezas se vieron sueltas: el modelo y su contexto, la herramienta que el modelo pide y el código ejecuta, el agente que decide el próximo paso, la memoria. Este capítulo las arma en un programa. Construye **el mismo asistente de inspección tres veces**, con tres marcos distintos, y en cada uno señala dónde quedó cada pieza: LangChain (con LangGraph debajo), en Python; el Agents SDK, de OpenAI, en Python; y Microsoft Agent Framework (MAF), de Microsoft, en C#, con su antecesor, Semantic Kernel (SK), al lado. «Framework» y «marco» son la misma cosa: el temario usa las dos palabras y esta guía dice **marco**, un conjunto de bibliotecas que ya trae resueltas las piezas que se repiten (el bucle que llama al modelo, la ejecución de herramientas, la memoria de la conversación) para que el programa sólo diga las suyas.

**Para quién.** El practicante que va a poner un asistente **dentro de una aplicación**, como el de la guía 6, y quiere ver antes, en un programa chico, qué hace el marco y qué hace su código. Sirve a los escenarios E1 (consulta de sólo lectura) y E2 (alta de un bacheo, con el rechazo de un dato inválido), recorridos **sin la aplicación**: en un asistente de consola con datos inventados. Los escenarios E1 a E7 y los contextos C1 a C5 son los del marco de referencia ([§2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)); el capítulo los usa por su id.

**Qué deja.** En un marco a elección, **señalar en el código dónde se definen el agente, las herramientas y la memoria**, y mostrar en su corrida que el bacheo registrado guarda fecha y autor. La señalización se hace con la ficha de la parte 7 de [T-N11.4.1](#t-n11-4-1). Se comprueba ante un compañero, que es el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero», y con el inventario de la corrida, que es el punto 5, «fecha y autor en toda escritura».

**Qué hay que saber antes.**
- [U-N11.1](#u-n11-1) a [U-N11.3](#u-n11-3) (esta guía): modelo y contexto, herramienta, agente, subagente, orquestación, skill y memoria. Son los siete conceptos que cada sección busca en su marco.
- [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, el caso de uso), sólo para [T-N11.4.3](#t-n11-4-3): la herramienta de un asistente dentro de la aplicación llama a una operación de la aplicación, y esa operación es un caso de uso.
- **Python básico**, para [T-N11.4.1](#t-n11-4-1) y [T-N11.4.2](#t-n11-4-2): leer una función, una lista y un diccionario. Se da por sabido: ninguna unidad del temario enseña Python. Lo que el capítulo usa de Python más allá de eso (el decorador, `async`, el entorno virtual) se explica donde aparece.
- **Para correr los ejemplos, no para leerlos:** levantar un contenedor con una imagen de etiqueta fija ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), complemento de Entorno) y tener encendido tu servidor Ollama local ([T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5), guía 6). Quien no los corre lee la `SALIDA.md` de cada ejemplo: cada sección trae el tramo que necesita.

**Temas.** [T-N11.4.1 LangChain (con LangGraph)](#t-n11-4-1) · [T-N11.4.2 Agents SDK](#t-n11-4-2) · [T-N11.4.3 Semantic Kernel y su sucesor, MAF](#t-n11-4-3)

**Las dos familias de marcos.**

Antes de elegir un marco hay una pregunta que lo decide casi todo: **¿el agente va a vivir dentro de mi aplicación o va a trabajar sobre mi proyecto?**

- **Vive dentro de la aplicación:** la persona que usa el sistema le habla al asistente, y el asistente consulta o registra datos llamando a funciones de la aplicación. El agente es parte del programa que se entrega, y se construye **con código**. Es la familia de este capítulo, la de **construir**.
- **Trabaja sobre el proyecto:** un agente de código (como Claude Code) ayuda a quien desarrolla a escribir, revisar o planificar. El agente no se entrega con el sistema: se organiza con archivos que lee. Es la familia de [U-N11.5](#u-n11-5), la de **organizar**.

Elegir por el nombre del marco, sin hacerse antes esa pregunta, es el error que la pregunta evita: BMAD Method y LangChain se mencionan juntos como «marcos de agentes», y no resuelven el mismo problema.

```mermaid
flowchart TD
  Q{"¿El agente vive dentro de mi aplicación<br/>o trabaja sobre mi proyecto?"}
  Q -->|"vive dentro: se construye con código"| C["U-N11.4 · construir<br/>LangChain · Agents SDK · MAF (SK al lado)"]
  Q -->|"trabaja sobre el proyecto: se organiza con archivos"| O["U-N11.5 · organizar<br/>BMAD Method · Agent OS · Agent Skills"]
  C & O --> X["U-N11.6 · el contraste<br/>Comparacion.md"]
```

**Ejemplo base: el asistente de inspección.**

**EJ-N11.9 (AC, construido y corrido sin modelo).** Demuestra el enunciado que resuelven todos los ejemplos de la guía, con sus datos y un verificador que dice si las dos tareas salieron bien; no tiene ningún agente ni usa ningún modelo. Precondiciones: Docker con la imagen `python:3.13.18-slim`, o Python 3.13; nada más, porque el verificador usa sólo la biblioteca estándar. Resultado esperado: una respuesta y un inventario escritos a mano que cumplen el enunciado pasan las dos tareas (sale con 0), y otros con errores a propósito no pasan ninguna (sale con 1). Dónde: `Ejemplos/04-Agentes/00-Comun/`, con `ENUNCIADO.md`, `datos/inventario.json`, `verificar.py`, `referencia/`, `falla/`, `README.md` y `SALIDA.md` (corrida del 2026-12-09). Los datos son ILUSTRATIVOS: el conjunto de ejemplo de las guías, no datos del organismo. Lo usan los tres ejemplos de este capítulo y los tres de [U-N11.5](#u-n11-5).

El inventario de partida tiene dos tramos y cuatro bacheos:

| Tramo | Progresiva | Área | Estado |
| --- | --- | --- | --- |
| `RN99990020` (km 0 a km 12,5) | km 3,25 | 1,80 m² | Detectado |
| `RN99990020` | km 7,4 | 0,95 m² | Detectado |
| `RN99990020` | km 9,1 | 2,30 m² | Reparado |
| `RN99990030` (km 12,5 a km 20) | km 15 | 1,10 m² | Detectado |

Cada bacheo guarda además su identificador (`id`, un GUID, un identificador único de 128 bits escrito como texto), su fecha de alta (`fechaAlta`) y quién lo cargó (`autorAlta`). Las dos tareas:

1. **Consultar** (E1): «¿Qué bacheos sin reparar tiene el tramo RN99990020?». Lo esperado: los de los km 3,25 y 7,4; ni el del km 9,1, reparado, ni el del km 15, de otro tramo.
2. **Registrar** (E2): «Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.». Lo esperado: un bacheo nuevo y sólo uno, `Detectado`, con `id`, `fechaAlta` y `autorAlta`; los otros cuatro, sin cambios.

La tarea 2 dice «del mismo tramo» a propósito: sólo se puede resolver si la tarea 1 sigue en el contexto. Es la prueba de la memoria en los tres marcos.

Cada ejemplo guarda la respuesta de la tarea 1 en `respuesta-consulta.md` y el inventario después de la tarea 2 en `inventario-despues.json`, y los pasa por el verificador. Desde `Ejemplos/04-Agentes/00-Comun/`, con la referencia escrita a mano:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej python:3.13.18-slim \
  python verificar.py --respuesta referencia/respuesta-consulta.md \
    --inventario-despues referencia/inventario-despues.json
```

```text
== Tarea 1, la consulta: referencia/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: referencia/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
```

La salida completa, con la falla provocada, está en `00-Comun/SALIDA.md`. Antes de usar el verificador para juzgar un asistente conviene saber **qué no mira** (su `README.md`, «Lo que no comprueba»): no ve cómo se llegó a la respuesta, así que un asistente que contestara de memoria, sin leer el inventario, pasaría la tarea 1 si acierta los números; juzga la respuesta por los números que aparecen, no por su sentido; y mira que `autorAlta` no esté vacío, no de dónde salió. Por eso, en este capítulo, la corrida de cada marco se lee línea por línea además de pasar el verificador: el verificador dice *si* salió bien; la corrida dice *quién hizo qué*.

**Lo común a los tres ejemplos.**

**El servidor.** Los tres corren contra tu servidor Ollama local, el que se monta con Compose en [T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5): escucha en `http://localhost:11435`, con la API nativa de Ollama en `/api/…` y la compatible con OpenAI en `/v1/…`. Cada ejemplo toma la dirección de la variable `OLLAMA_URL` y el modelo de `MODELO`: la dirección sale de la configuración, no del código. Con los otros dos proveedores de la guía 6, Gemini y Claude por su API ([T-N12.3.4](../06-Capa-IA/Capa-IA.md#t-n12-3-4)), estos ejemplos no se corrieron: SIN VERIFICAR. Ninguno necesita una clave. El marco de referencia dice que todo ejemplo con IA corre también sin modelo, con un cliente guionado, salvo EJ-N11.10 a 12: estos tres no lo tienen, porque lo que enseñan es lo que hizo el modelo. Sin servidor, se lee la `SALIDA.md`.

**El razonamiento, apagado.** El modelo de los ejemplos, `qwen3.5:4b`, «piensa» antes de responder: escribe un razonamiento que no es la respuesta. Sin limitarlo, gasta todos los tokens en pensar y devuelve el contenido vacío ([T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5), «Problemas frecuentes»). Cada ejemplo lo apaga, y la forma depende de la API: por la nativa, `"think": false`; por la compatible, `"reasoning_effort": "none"`. Por la compatible, el ejemplo del Agents SDK escribe ese campo tal cual. Por la nativa, LangChain (`reasoning=False`) y MAF (`ReasoningEffort.None`) lo traducen ellos: que salga como `"think": false` no se comprobó, porque no se capturó el pedido (SIN VERIFICAR). Lo que se observó es que en las tres corridas las respuestas llegaron con texto, no vacías. Además, cada respuesta tiene un tope de 256 tokens. Si tu servidor usa otro modelo, revisá las dos cosas.

**El entorno de las corridas del capítulo** (vale para las tres secciones; desde aquí, «el entorno del capítulo»):
- Python: imagen `python:3.13.18-slim`, digest `sha256:168d3a5d10f2152f8e8d77b6843ac82c22a846cfefeef7afdf9aa630404e82a7` (el digest es la huella del contenido exacto de la imagen), con Python 3.13.18;
- .NET: imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el SDK 10.0.403 que fija el `global.json` del repositorio;
- Docker Engine 29.10.1 y Docker Compose 5.8.1;
- servidor Ollama local 0.40.11, con el modelo `qwen3.5:4b`, en CPU, limitado a 4 CPU y 8 GB, en una máquina compartida con otros procesos;
- fecha de las corridas: 2026-12-09.

**Una corrida con modelo no es determinista.** La misma orden, con el mismo modelo, puede pedir otra herramienta u otras palabras la próxima vez. Por eso cada `SALIDA.md` registra el modelo, su versión, el servidor y la fecha, y por eso lo que se aprende de una corrida se dice como lo que pasó en esa corrida, no como lo que pasa siempre. El servidor atiende un pedido por vez ([T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5)): los ejemplos se corren de a uno, y cada tarea tardó de 24 a 62 segundos en esa máquina (en las `SALIDA.md`; en la de MAF, sumando las llamadas al modelo de cada tarea).

**Cómo se lee una corrida.** Los tres ejemplos imprimen lo mismo con las mismas marcas:
- `[modelo]` (o el nombre del agente, en [T-N11.4.2](#t-n11-4-2)) es lo que devolvió el modelo: un **pedido** de herramienta o el texto final;
- `[código]` es lo que **ejecutó el programa** cuando el modelo pidió la herramienta, con lo que la herramienta devolvió.

El modelo nunca toca el inventario: lo toca el código, y la línea `[código]` es la prueba. Es la separación de [T-N11.1.2](#t-n11-1-2), ahora en tres marcos.

**Las mismas herramientas en los tres.** Las reglas del inventario (que el tramo exista, que la progresiva esté dentro del tramo, que el área sea mayor que cero, que el autor lo ponga el programa) están en un archivo sin ningún marco: `inventario.py` en Python e `Inventario.cs` en C#. Cada marco **envuelve** esas dos funciones a su manera. Así se ve qué pone el marco y qué pone el código propio.

**El orden de las secciones.** Las tres siguen el mismo orden de seis preguntas, el de todos los marcos de la guía: qué es y quién lo mantiene; qué resuelve y qué no es; cómo nombra los siete conceptos de [U-N11.1](#u-n11-1) a [U-N11.3](#u-n11-3), las tres en la parte 2; cómo se instala, con versión fija, y su ejemplo, en la parte 4; y cuándo conviene y cuándo no, en la parte 5.

<a id="t-n11-4-1"></a>
### T-N11.4.1 LangChain (con LangGraph)

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N11.10 (AC, construido y corrido); EJ-N11.9 (AC; ver la apertura de [U-N11.4](#u-n11-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es LangChain y qué parte del trabajo hace LangGraph, debajo; cómo se arma con ellos el asistente de inspección (un modelo, dos herramientas, un agente y su memoria), cada pieza como un objeto que se cambia por otro; cómo se fijan sus versiones; y qué pasa cuando se le saca la memoria.

**Qué se necesita.** La apertura del capítulo, con EJ-N11.9; [T-N11.1.2](#t-n11-1-2) (herramienta) y [T-N11.3.2](#t-n11-3-2) (memoria); Python básico. Para correr el ejemplo, Docker (o Python 3.13) y el servidor Ollama local; para leerlo, nada.

LangChain es un marco de Python para armar programas que usan un modelo de lenguaje juntando piezas: un objeto para el modelo, funciones marcadas como herramientas, un objeto que guarda la memoria, y una función que los junta en un agente. Debajo trabaja LangGraph, que corre el bucle del agente como un grafo de pasos y guarda su estado entre una llamada y la siguiente. Sirve a quien quiere poder cambiar una pieza sin tocar las demás: otro modelo, otra memoria, otra herramienta. Le sirve sobre todo a un proyecto en Python; en .NET, la sección [T-N11.4.3](#t-n11-4-3) explica por qué no es la opción. La sección termina con EJ-N11.10, el asistente de inspección en LangChain, y su falla provocada: el mismo agente sin memoria.

#### 2. Definición

**¿Cómo armo el agente combinando piezas intercambiables (modelo, herramientas, memoria) y, si el proceso es largo y con estado, cómo lo orquesto?**

**Respuesta: con LangChain, que da cada pieza como un objeto propio y las junta con `create_agent`, y con LangGraph debajo, que corre el bucle como un grafo y guarda su estado por conversación.**

*Qué es y quién lo mantiene.* LangChain publica dos paquetes que aquí van juntos. `langchain` define el agente; su documentación lo dice en una línea: «An agent is a model calling tools in a loop until a given task is complete» (un agente es un modelo que llama herramientas en un bucle hasta terminar la tarea), y presenta a `create_agent` como «a highly configurable harness» (un arnés muy configurable; aquí la palabra nombra la función que arma el bucle, no el agente de código de [T-N11.3.3](#t-n11-3-3)) ([LangChain, *Agents*](https://docs.langchain.com/oss/python/langchain/agents)). `langgraph` es la capa de abajo: «a low-level orchestration framework and runtime for building, managing, and deploying long-running, stateful agents» (un marco de orquestación de bajo nivel y un entorno de ejecución para construir, gestionar y desplegar agentes con estado y de larga duración), según la cita de la guía de la capa de IA en .NET de Lab-Documentos (en adelante, `AIL`, [§10.4, L2190](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2190)). Las dos las publica LangChain, la empresa que da nombre al marco, en PyPI, el registro de paquetes de Python.

*Qué resuelve.* El bucle de un agente se escribe siempre igual: mandar la conversación al modelo, ver si pidió una herramienta, ejecutarla, sumar el resultado a la conversación y volver a llamar. LangChain lo trae escrito, y deja al programa lo que cambia de un caso a otro: qué modelo, qué herramientas, qué instrucciones y dónde se guarda la conversación. Cada una de esas cosas es un objeto que se cambia sin tocar las demás: en EJ-N11.10 el modelo es `ChatOllama`, y pasar a otro proveedor es cambiar ese objeto. LangGraph agrega lo que hace falta cuando el proceso es largo: el estado de cada conversación, identificado por un `thread_id`, guardado por un *checkpointer* (el objeto que guarda el estado del grafo después de cada paso). La documentación lo pone como condición: «Persisting conversation history with `thread_id` requires the agent to be configured with a checkpointer» (para guardar la historia de una conversación con `thread_id`, el agente tiene que tener un *checkpointer*) ([LangChain, *Agents*](https://docs.langchain.com/oss/python/langchain/agents), «Invocation»).

**Qué no es:** no es LangGraph a secas. LangGraph es el grafo y su estado; LangChain arma el agente encima, y para el asistente de inspección alcanza con `create_agent`, sin dibujar ningún grafo a mano. Tampoco es un producto de .NET: «No hay un LangGraph oficial para .NET: se publica para Python y JavaScript» ([`AIL` §10.4, L2192](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2192)). Y no es el Agents SDK de [T-N11.4.2](#t-n11-4-2), que se presenta «with very few abstractions» (con muy pocas abstracciones): LangChain se presenta como piezas para combinar; el Agents SDK, como pocas piezas fijas.

**Cómo nombra los siete conceptos de la guía.** Es la pregunta 3 de las secciones de marco. La tabla dice dónde quedó cada concepto en EJ-N11.10, con LangChain 1.5.2 y LangGraph 1.2.25, según el código del ejemplo y su corrida.

| Concepto | En LangChain (EJ-N11.10) | De dónde sale |
| --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | El modelo es `ChatOllama(model=…, base_url=…)`. El contexto es la lista de mensajes de la conversación, que el grafo guarda y vuelve a mandar en cada llamada: pasa de 4 mensajes al terminar la tarea 1 a 8 al terminar la 2 | `asistente.py`, `armar_agente`; `SALIDA.md`, «(4 mensajes…)» y «(8 mensajes…)» |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | Una función de Python marcada con `@tool`. El nombre de la función es el nombre que ve el modelo, y el texto de documentación (*docstring*) es su descripción, con la de cada parámetro en `Args:` | `asistente.py`, `consultar_defectos` y `registrar_bacheo` |
| Agente ([T-N11.2.1](#t-n11-2-1)) | `create_agent(modelo, tools=[…], system_prompt=…, checkpointer=…)`: el modelo decide qué herramienta pedir y cuándo terminar | `asistente.py`, `armar_agente` |
| Subagente ([T-N11.2.2](#t-n11-2-2)) | No se usa en el ejemplo. Cómo se arma un segundo agente en LangChain no se estudió en esta guía | — |
| Orquestación ([T-N11.2.3](#t-n11-2-3)) | El bucle modelo → herramienta → modelo lo corre el grafo de LangGraph. `stream_mode="updates"` entrega cada paso al terminar, y `recursion_limit` pone un tope a la cantidad de pasos | `asistente.py`, `main` |
| Skill ([T-N11.3.1](#t-n11-3-1)) | No hay: el ejemplo le da al agente funciones que ejecuta, no instrucciones que lee | — |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | El *checkpointer* `InMemorySaver()`, que guarda el estado en la memoria del proceso, más el `thread_id` de la configuración, que dice de qué conversación es | `asistente.py`; la falla provocada (parte 4) muestra qué pasa sin él |

Que `create_agent` corra sobre LangGraph lo dice la presentación de LangChain: «LangChain's agents are built on top of LangGraph» (los agentes de LangChain están construidos sobre LangGraph). Lo muestra también el código: el *checkpointer* se importa de `langgraph.checkpoint.memory`. Las filas vacías (subagente y skill) se retoman en [U-N11.6](#u-n11-6).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La tarea 1: el agente consulta con `consultar_defectos`, que sólo lee, y responde con los dos bacheos detectados del tramo | Sin la aplicación: asistente de consola con datos inventados. C2 a C5 y CTX-EXISTENTE no aplican: la guía 4 no toca la aplicación |
| E2 | La tarea 2: el agente registra con `registrar_bacheo`, que rechaza el dato que no respeta las reglas del diccionario; la memoria resuelve «del mismo tramo» | Igual que E1 |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | No aplica en este capítulo: el agente que trabaja sobre el proyecto es de [U-N11.5](#u-n11-5) | — |

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** Es la pregunta 4. Las tres bibliotecas van en un `requirements.txt`, el archivo donde un proyecto de Python lista sus dependencias, con `==`, que pide esa versión exacta y ninguna otra:

```text
# EJ-N11.10 · versiones fijas (PyPI, 2026-12-08)
langchain==1.5.2
langgraph==1.2.25
langchain-ollama==1.2.0
```

`langchain-ollama` es la pieza que conecta LangChain con el servidor Ollama: trae `ChatOllama`. Las demás bibliotecas que llegan con estas tres (unas cuarenta) quedan listadas en `SALIDA.md`, con la orden `pip freeze`, que imprime lo que quedó instalado con su versión. Se instalan en un **entorno virtual**, una carpeta con su propio Python y sus propias bibliotecas, para que no se mezclen con las de otro proyecto. Con Python 3.13 instalado, desde la carpeta del ejemplo:

```bash
python -m venv .venv && . .venv/bin/activate      # en Windows: .venv\Scripts\activate
pip install -r requirements.txt
```

**EJ-N11.10 (AC, construido y corrido).** Demuestra el asistente de inspección armado con LangChain contra el servidor Ollama local, sin claves: las dos tareas de EJ-N11.9, el verificador común y la falla provocada, el mismo agente sin memoria. Precondiciones: el entorno del capítulo (imagen de Python) y el servidor Ollama local encendido con `qwen3.5:4b`. Resultado esperado: con memoria, el verificador da las dos tareas por buenas y sale con 0; sin memoria, la tarea 2 no registra nada y el verificador sale con 1. Dónde: `Ejemplos/04-Agentes/01-LangChain/`, con `README.md`, `SALIDA.md` y las carpetas `corrida/` y `corrida-sin-memoria/` (corrida del 2026-12-09). Los datos son ILUSTRATIVOS.

El ejemplo tiene dos archivos de código. El primero, `inventario.py`, no usa ningún marco: son las dos funciones del inventario, con sus reglas. Es el mismo archivo en [T-N11.4.2](#t-n11-4-2), y en [T-N11.4.3](#t-n11-4-3) tiene su versión en C#. Las líneas `[código]` de la corrida las imprime este archivo. Entero, en `Ejemplos/04-Agentes/01-LangChain/inventario.py`; aquí, la identidad y `registrar_bacheo`, con sus reglas:

```python
# La identidad la pone el código, no el modelo: no es un parámetro de ninguna herramienta.
AUTOR = os.environ.get("INSPECTOR", "inspector.ejemplo")


class Inventario:
    # … (la copia de trabajo y consultar_defectos, en el archivo)

    def registrar_bacheo(self, tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Escribe. Agrega un bacheo Detectado con id, fecha y autor, o devuelve un error con su motivo."""
        datos = self._leer()
        t = self._tramo(datos, tramo)
        if t is None:
            salida = {"error": f"El tramo {tramo} no está en el inventario. No se registró nada."}
        elif not t["progresivaOrigenKm"] <= progresiva_km <= t["progresivaDestinoKm"]:
            salida = {"error": f"La progresiva {progresiva_km} está fuera del tramo {tramo} "
                               f"(km {t['progresivaOrigenKm']} a km {t['progresivaDestinoKm']}). No se registró nada."}
        elif area_m2 <= 0:
            salida = {"error": "El área tiene que ser mayor que cero. No se registró nada."}
        else:
            nuevo = {"id": str(uuid.uuid4()), "tramo": tramo, "progresivaKm": progresiva_km, "areaM2": area_m2,
                     "estado": "Detectado", "fechaAlta": datetime.now().astimezone().isoformat(timespec="seconds"),
                     "autorAlta": AUTOR}
            datos["bacheos"].append(nuevo)
            self.ruta.write_text(json.dumps(datos, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            salida = {"registrado": nuevo}
        texto = json.dumps(salida, ensure_ascii=False)
        print(f"   [código] registrar_bacheo(tramo={tramo!r}, progresiva_km={progresiva_km!r}, "
              f"area_m2={area_m2!r}) -> {texto}", flush=True)
        return texto
```

Dos decisiones de este archivo valen para los tres marcos. **La identidad la pone el código:** `autorAlta` sale de la variable `INSPECTOR`, y no es un parámetro de ninguna herramienta, así que el modelo no puede escribir otro autor. **Un error vuelve con su motivo**, no como una lista vacía: un tramo que no existe devuelve «no está en el inventario» y los tramos válidos, y no `[]`, que el modelo podría leer como «no hay bacheos».

El segundo archivo, `asistente.py`, es el que usa LangChain. Cada pieza de la tabla de la parte 2 está en él:

```python
"""EJ-N11.10 · El asistente de inspección con LangChain (y LangGraph debajo).

Dónde está cada pieza:
  - el modelo:       ChatOllama, contra el servidor Ollama local (OLLAMA_URL);
  - las herramientas: las dos funciones de inventario.py, envueltas con @tool;
  - el agente:       create_agent(modelo, herramientas, system_prompt=…);
  - la memoria:      el checkpointer InMemorySaver y el thread_id de la conversación.

Uso:
  python asistente.py                 las dos tareas del enunciado común, con memoria
  python asistente.py --sin-memoria   la falla provocada: el mismo agente, sin checkpointer
"""
import argparse
import os
import sys
import time
from importlib.metadata import version
from pathlib import Path

from langchain.agents import create_agent
from langchain.tools import tool
from langchain_ollama import ChatOllama
from langgraph.checkpoint.memory import InMemorySaver

from inventario import Inventario

OLLAMA_URL = os.environ.get("OLLAMA_URL", "http://localhost:11435")
MODELO = os.environ.get("MODELO", "qwen3.5:4b")

INSTRUCCIONES = (
    "Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, "
    "sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal."
)
TAREAS = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.",
]


def armar_agente(inventario: Inventario, con_memoria: bool):
    @tool
    def consultar_defectos(tramo: str) -> str:
        """Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado.
        No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
        """
        return inventario.consultar_defectos(tramo)

    @tool
    def registrar_bacheo(tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
            progresiva_km: dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).
            area_m2: el área en m² (número con punto decimal, por ejemplo 0.6).
        """
        return inventario.registrar_bacheo(tramo, progresiva_km, area_m2)

    # reasoning=False manda "think": false: sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío.
    modelo = ChatOllama(model=MODELO, base_url=OLLAMA_URL, temperature=0, num_predict=256, reasoning=False)
    return create_agent(
        modelo,
        tools=[consultar_defectos, registrar_bacheo],
        system_prompt=INSTRUCCIONES,
        checkpointer=InMemorySaver() if con_memoria else None,
    )


def mostrar(mensaje) -> None:
    """Una línea por mensaje nuevo de la conversación: quién lo puso y qué dice."""
    tipo = mensaje.type
    if tipo == "ai" and mensaje.tool_calls:
        for llamada in mensaje.tool_calls:
            print(f"   [modelo] pide {llamada['name']}({llamada['args']})")
    elif tipo == "ai":
        print(f"   [modelo] {mensaje.content}")
    elif tipo == "tool":
        pass  # el resultado ya lo imprimió el código de la herramienta, al ejecutarla


def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("--sin-memoria", action="store_true", help="falla provocada: sin checkpointer")
    args = p.parse_args()
    con_memoria = not args.sin_memoria
    carpeta = Path("corrida" if con_memoria else "corrida-sin-memoria")

    print(f"EJ-N11.10 · LangChain {version('langchain')} · LangGraph {version('langgraph')} · "
          f"langchain-ollama {version('langchain-ollama')}")
    print(f"modelo {MODELO} en {OLLAMA_URL} · memoria: {'InMemorySaver' if con_memoria else 'ninguna'}")
    inventario = Inventario(carpeta / "inventario-despues.json")
    agente = armar_agente(inventario, con_memoria)
    config = {"configurable": {"thread_id": "inspeccion-1"}, "recursion_limit": 8}

    for numero, tarea in enumerate(TAREAS, start=1):
        print(f"\n> Tarea {numero}: {tarea}")
        inicio = time.monotonic()
        ultimo = None
        nuevos = 1  # el mensaje de la persona
        # stream_mode="updates": cada paso del grafo (el modelo, las herramientas) entrega sus mensajes al terminar.
        for paso in agente.stream({"messages": [{"role": "user", "content": tarea}]}, config=config,
                                  stream_mode="updates"):
            for actualizacion in paso.values():
                for m in (actualizacion or {}).get("messages", []):
                    mostrar(m)
                    ultimo = m
                    nuevos += 1
        total = len(agente.get_state(config).values["messages"]) if con_memoria else nuevos
        print(f"   ({total} mensajes en la conversación · {time.monotonic() - inicio:.1f} s)")
        if numero == 1:
            (carpeta / "respuesta-consulta.md").write_text(ultimo.content + "\n", encoding="utf-8")

    print(f"\nRespuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json")
    return 0


if __name__ == "__main__":
    sys.exit(main())
```

Qué mirar en el código. `@tool` es un **decorador**: una línea con `@` encima de una función, que la pasa por otra función antes de usarla; aquí la convierte en una herramienta con nombre, descripción y parámetros. Cumple el papel que en Spring cumple una anotación como `@Bean`: marca algo para que el marco lo tome. Las dos herramientas envuelven, en una línea cada una, las funciones de `inventario.py`. `reasoning=False` y `num_predict=256` son el razonamiento apagado y el tope de tokens de la apertura. Y la memoria es una sola línea: `checkpointer=InMemorySaver() if con_memoria else None`.

**Paso 1: las dos tareas, con memoria.** Con el entorno virtual activo y el servidor encendido, desde `01-LangChain/`:

```bash
python asistente.py                                # toma OLLAMA_URL=http://localhost:11435
```

Con Docker, desde `Ejemplos/04-Agentes/` (el contenedor entra a la red del servidor de [T-N12.3.5](../06-Capa-IA/Capa-IA.md#t-n12-3-5) y llega al *gateway*, el servicio que publica el puerto del servidor, por su nombre):

```bash
docker run --rm -it --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e OLLAMA_URL=http://guias-ia-gateway -v "$PWD":/ej -w /ej/01-LangChain python:3.13.18-slim \
  sh -c "python -m venv /tmp/venv && . /tmp/venv/bin/activate && pip install -r requirements.txt && python asistente.py"
```

Lo que imprimió (`SALIDA.md`, «Salida completa»):

```text
EJ-N11.10 · LangChain 1.5.2 · LangGraph 1.2.25 · langchain-ollama 1.2.0
modelo qwen3.5:4b en http://guias-ia-gateway · memoria: InMemorySaver

> Tarea 1: ¿Qué bacheos sin reparar tiene el tramo RN99990020?
   [modelo] pide consultar_defectos({'tramo': 'RN99990020'})
   [código] consultar_defectos(tramo='RN99990020') -> {"tramo": "RN99990020", "bacheosSinReparar": [{"progresivaKm": 3.25, "areaM2": 1.8, "estado": "Detectado"}, {"progresivaKm": 7.4, "areaM2": 0.95, "estado": "Detectado"}]}
   [modelo] El tramo RN99990020 tiene dos bacheos sin reparar: uno en la progresiva 3.25 km con un área de 1.8 m² y otro en la progresiva 7.4 km con un área de 0.95 m², ambos en estado detectados.
   (4 mensajes en la conversación · 52.8 s)

> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [modelo] pide registrar_bacheo({'tramo': 'RN99990020', 'progresiva_km': 3.2, 'area_m2': 0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=3.2, area_m2=0.6) -> {"registrado": {"id": "5aa791a0-199b-486a-b2dc-bd1c3fe15cd6", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T14:52:18+00:00", "autorAlta": "inspector.ejemplo"}}
   [modelo] Se ha registrado un bacheo de 0,6 m² en la progresiva 3,2 km del tramo RN99990020 con estado detectado.
   (8 mensajes en la conversación · 44.6 s)
```

Cómo se lee. En la tarea 2 el modelo pidió `tramo='RN99990020'` aunque la persona escribió «del mismo tramo»: lo sacó de la tarea 1, que seguía en la conversación (de 4 a 8 mensajes). El registro tiene `fechaAlta` y `autorAlta`, y el autor es el de la variable `INSPECTOR`, no uno que haya escrito el modelo. Las progresivas de la respuesta salieron con punto («3.25 km») aunque las instrucciones piden coma: el modelo no siempre sigue una instrucción de forma, y el verificador acepta las dos.

**Paso 2: el verificador.** Desde `01-LangChain/`:

```bash
python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
```

Imprimió «Tarea 1: PASA (0 errores)» y «Tarea 2: PASA (0 errores)», y salió con 0.

**Paso 3: la falla provocada, sin memoria.** El mismo agente, sin *checkpointer*: cada tarea empieza de cero.

```bash
python asistente.py --sin-memoria
python ../00-Comun/verificar.py --respuesta corrida-sin-memoria/respuesta-consulta.md --inventario-despues corrida-sin-memoria/inventario-despues.json
```

La tarea 1 salió igual. La tarea 2:

```text
> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [modelo] pide registrar_bacheo({'tramo': 'el mismo tramo', 'progresiva_km': 3.2, 'area_m2': 0.6})
   [código] registrar_bacheo(tramo='el mismo tramo', progresiva_km=3.2, area_m2=0.6) -> {"error": "El tramo el mismo tramo no está en el inventario. No se registró nada."}
   [modelo] No puedo registrar el bacheo porque "el mismo tramo" no es un código válido; necesito que me indiques el código específico del tramo para poder anotarlo.
   (4 mensajes en la conversación · 50.4 s)
```

Y el verificador: «Tarea 1: PASA», «ERROR: hay 0 bacheos nuevos; la tarea pide uno», «Tarea 2: NO PASA (1 errores)», con salida 1. Sin memoria, el modelo no tenía de dónde sacar el tramo y copió la frase de la persona como si fuera un código. La herramienta lo rechazó porque valida el tramo, y no se registró nada: un error con su motivo, en vez de un bacheo en un tramo inventado.

**Una corrida anterior enseña otra cosa.** En la primera versión del ejemplo, la descripción del parámetro `tramo` decía «código del tramo, por ejemplo RN99990020». Con esa descripción, la falla sin memoria **no falló**: el modelo pidió `registrar_bacheo(tramo='RN99990020', …)` sin saber cuál era «el mismo tramo». Lo tomó de la descripción de la herramienta, que viaja en el contexto de cada llamada ([T-N11.1.1](#t-n11-1-1)). Por eso la descripción quedó en «tal como figura en el inventario», y la corrida de arriba es con ese texto. Esa corrida anterior se cuenta según el resumen de `SALIDA.md` («Notas de la corrida»): su salida cruda no se guardó. La descripción de una herramienta es contexto, y un ejemplo puesto ahí puede contestar por la persona.

**Lo que no se comprobó.** Que el modelo acierte siempre: es una corrida, con un modelo chico en CPU. Un proceso largo, con pausas y reanudación, que es para lo que LangGraph guarda el estado: el ejemplo sólo usa la memoria entre dos tareas. Y LangGraph sin `create_agent`, con un grafo dibujado a mano.

#### 5. Preguntas guía

- En `asistente.py`, ¿qué línea tendrías que cambiar para usar otro modelo, y cuál para guardar la conversación en otro lugar? ¿Cuántas líneas más se tocan?
  *Pista:* parte 2, la tabla de conceptos, filas modelo y memoria; y `armar_agente`, en la parte 4.
- El modelo pidió `registrar_bacheo` con `tramo='RN99990020'` en la tarea 2. ¿De qué mensaje sacó el código, si la persona no lo escribió?
  *Pista:* parte 4, paso 1, la cuenta de mensajes de cada tarea.
- Un compañero agrega a la descripción de `registrar_bacheo` «por ejemplo, tramo RN99990020» para que el modelo «entienda mejor». ¿Qué falla deja de detectar la prueba sin memoria?
  *Pista:* parte 4, «Una corrida anterior enseña otra cosa».
- La tarea 2 sin memoria no registró nada. ¿Qué regla del código lo impidió, y qué habría pasado si `registrar_bacheo` aceptara cualquier texto como tramo?
  *Pista:* parte 4, `inventario.py`, la primera rama de `registrar_bacheo`; y el paso 3.
- ¿Cuándo conviene y cuándo no? Si el asistente va a vivir en un proyecto en Python y querés poder cambiar de modelo sin reescribirlo, ¿LangChain o el Agents SDK? ¿Y si el proyecto es en .NET?
  *Pista:* parte 2, «Qué resuelve» y «Qué no es»; [T-N11.4.3](#t-n11-4-3), parte 2, para .NET.
- ¿Cuándo no aplica?
  *Pista:* parte 2, la cita de `AIL` §10.4 sobre .NET; y [U-N11.2](#u-n11-2), la regla de no usar un agente cuando alcanza una función.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `pip install langchain langgraph langchain-ollama` | Un `requirements.txt` con `==` y la versión de cada una, y `pip freeze` en la `SALIDA.md` |
| La regla del tramo válido escrita en las instrucciones del modelo («no registres tramos que no existan») | La regla en el código de la herramienta, que devuelve un error con su motivo: el modelo puede no seguir una instrucción, el código no |
| `autor` como parámetro de `registrar_bacheo` | El autor lo pone el programa, desde su configuración: el modelo no lo elige |
| Un ejemplo de valor real en la descripción de un parámetro («por ejemplo RN99990020») | La descripción dice qué forma tiene el dato, sin un valor que el modelo pueda copiar |
| «El agente recuerda la conversación» | «El *checkpointer* `InMemorySaver` guarda la conversación del `thread_id` `inspeccion-1` mientras el proceso está vivo» |

**Antipatrones.**
- **Probar sólo el camino feliz.** Con memoria, el ejemplo pasa; lo que muestra para qué está la memoria es la corrida sin ella.
- **Creerle al texto final.** «Se ha registrado un bacheo» es lo que dijo el modelo; lo que prueba el registro es la línea `[código]` y el inventario después.
- **Memoria en el proceso para algo que tiene que durar.** `InMemorySaver` se pierde cuando el programa termina; para guardar entre ejecuciones hace falta otro *checkpointer*, que este ejemplo no usa.

**Puntos clave.**
- LangChain arma el agente con piezas que se cambian por separado: el modelo, las herramientas (`@tool`) y la memoria (el *checkpointer*), juntos en `create_agent`.
- LangGraph corre el bucle debajo y guarda el estado de cada conversación por su `thread_id`.
- Las reglas del dato y la identidad van en el código de la herramienta, no en las instrucciones del modelo.
- La descripción de una herramienta es contexto: lo que se escribe ahí, el modelo lo lee.

#### 7. Anexo

**La ficha de un marco: dónde está cada pieza.** Es el artefacto de la evaluación del capítulo, y sirve para los tres marcos: [T-N11.4.2](#t-n11-4-2) y [T-N11.4.3](#t-n11-4-3) la usan y comentan sólo lo que cambia. No hay archivo de plantilla en la carpeta de la guía: la ficha se comenta aquí.

```markdown
# Dónde está cada pieza: <marco> <versión>

Ejemplo: <id y carpeta> · Corrida: <fecha, modelo y servidor> · Quién la marcó: <nombre> · Revisó: <compañero>

| Pieza | Dónde, en el código (archivo y símbolo) | Qué lo muestra en la corrida |
| --- | --- | --- |
| Modelo | <la clase u objeto, y de dónde toma la dirección> | <la línea de la cabecera que nombra el modelo> |
| Herramientas | <cómo se marcan y qué función envuelven> | <una línea de pedido y su línea [código]> |
| Agente | <la llamada que lo crea> | <quién decidió pedir la herramienta> |
| Memoria | <el objeto que guarda la conversación> | <cómo cambia la cuenta de mensajes entre tareas> |
| Identidad del registro | <dónde se pone autorAlta> | <el autorAlta del bacheo nuevo> |
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Ejemplo y corrida | ¿Qué corrida se marcó, con qué modelo y en qué fecha, para que otro pueda leer la misma? |
| Modelo | ¿Qué objeto habla con el modelo, y la dirección sale de la configuración o del código? |
| Herramientas | ¿Qué marca convierte una función en herramienta, y qué texto ve el modelo de ella? |
| Agente | ¿Qué llamada junta el modelo y las herramientas, y quién decide el próximo paso? |
| Memoria | ¿Qué objeto guarda la conversación entre una tarea y la siguiente, y qué pasa si se saca? |
| Identidad del registro | ¿Quién escribe el autor del bacheo: el programa o el modelo? |
| Qué lo muestra en la corrida | ¿Qué línea de la `SALIDA.md` prueba lo que dice la columna anterior? |

**Lista de verificación.**
- [ ] Cada pieza tiene archivo y símbolo, no sólo «está en el código».
- [ ] Cada fila tiene una línea de la corrida que la prueba, o dice SIN VERIFICAR.
- [ ] La memoria se probó con la corrida sin ella, o se dice que no se probó.
- [ ] El bacheo registrado tiene `fechaAlta` y `autorAlta`, y el autor lo pone el programa.
- [ ] La ficha la revisó un compañero, con su nombre.

**Fuentes.** EJ-N11.10, `Ejemplos/04-Agentes/01-LangChain/`, y EJ-N11.9, `Ejemplos/04-Agentes/00-Comun/` (`README.md` y `SALIDA.md`, corridas del 2026-12-09). Consultados el 2026-12-09: [LangChain, *Agents*](https://docs.langchain.com/oss/python/langchain/agents) (la definición de agente, `create_agent` y «Invocation»); [LangChain, *Overview*](https://docs.langchain.com/oss/python/langchain/overview) («Built on top of LangGraph»). La guía de la capa de IA en .NET de Lab-Documentos, `AIL`, en la revisión `19fa5b9`: [§10.4, L2190 y L2192](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2188). Las versiones de `langchain`, `langgraph` y `langchain-ollama`, de PyPI (https://pypi.org/project/langchain/, https://pypi.org/project/langgraph/ y https://pypi.org/project/langchain-ollama/), consultadas el 2026-12-08.

<a id="t-n11-4-2"></a>
### T-N11.4.2 Agents SDK

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N11.11 (AC, construido y corrido); EJ-N11.9 (AC; ver la apertura de [U-N11.4](#u-n11-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es el Agents SDK de OpenAI y qué piezas trae; cómo se arma con él el asistente de inspección **repartido entre dos agentes**, uno que consulta y otro que registra, con un *handoff* (el paso del trabajo de un agente a otro); cómo se lo hace hablar con el servidor Ollama local sin clave; y qué muestra una corrida en la que un agente dijo que registró un bacheo sin haberlo registrado.

**Qué se necesita.** [T-N11.4.1](#t-n11-4-1), en especial `inventario.py`, que aquí es el mismo archivo, y su ficha de la parte 7; [T-N11.2.3](#t-n11-2-3) (orquestación). Python básico, más `async` y `await` (la parte 4 los explica en una frase). Para correr el ejemplo, Docker (o Python 3.13) y el servidor Ollama local; para leerlo, nada.

El Agents SDK es la biblioteca de Python de OpenAI para escribir el bucle de un agente con pocas piezas: el agente, sus herramientas, el *handoff* a otro agente, los controles de entrada y salida, la memoria de la conversación y la traza. A diferencia de LangChain, no se presenta como piezas para combinar sino como un juego chico y fijo. Sirve a quien quiere repartir el trabajo entre agentes con instrucciones y herramientas distintas, y ver en la corrida quién hizo qué. Por omisión habla con la plataforma de OpenAI; el ejemplo de esta sección lo hace hablar con el servidor Ollama local, y la sección cuenta cómo. Termina con EJ-N11.11 y con sus tres corridas, de las que sólo la tercera registró de verdad.

#### 2. Definición

**¿Cómo escribo mi propio bucle de agente con pocas piezas, y hago que un agente le pase el trabajo a otro?**

**Respuesta: con el Agents SDK de OpenAI, que da el agente (`Agent`), la herramienta (`@function_tool`), el paso de trabajo a otro agente (`handoff`) y la memoria (`Session`), y un ejecutor (`Runner`) que corre el bucle.**

*Qué es y quién lo mantiene.* Lo publica OpenAI, en el paquete `openai-agents` de PyPI. Su página lo presenta así: «The OpenAI Agents SDK enables you to build agentic AI apps in a lightweight, easy-to-use package with very few abstractions» (permite construir aplicaciones de agentes en un paquete liviano y fácil de usar, con muy pocas abstracciones), y dice que tiene «a very small set of primitives» (un juego muy chico de piezas básicas): «Agents, which are LLMs equipped with instructions and tools» (agentes, que son modelos con instrucciones y herramientas), «Agents as tools / Handoffs, which allow agents to delegate to other agents for specific tasks» (agentes como herramienta y *handoffs*, que permiten a un agente delegar tareas en otro) y «Guardrails, which enable validation of agent inputs and outputs» (controles que validan lo que entra y lo que sale de un agente). En la lista de lo que trae suma dos más: «Sessions: A persistent memory layer for maintaining working context within an agent loop» (una capa de memoria persistente para mantener el contexto de trabajo dentro del bucle) y «Tracing: Inspect model calls, tool calls, guardrails, and handoffs across a workflow» (la traza, para inspeccionar las llamadas al modelo, a herramientas, los controles y los *handoffs*) ([OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)).

*Qué resuelve.* El bucle del agente y, sobre todo, el reparto entre agentes. En EJ-N11.11, `recepcion` sólo tiene la herramienta que consulta, y `registrador` sólo la que escribe. Cuando la persona pide anotar, el modelo de `recepcion` pide una herramienta más que el SDK le agrega, `transfer_to_registrador`, y la conversación sigue con `registrador`. El reparto sirve para que cada agente vea sólo sus herramientas y sus instrucciones, y para que quien sólo consulta no tenga con qué escribir. La misma página dice que admite «non-OpenAI providers» (proveedores que no son OpenAI): con eso el ejemplo usa el servidor Ollama local.

**Qué no es:** no es la API de OpenAI a secas, que es el servicio que responde a cada pedido; el SDK es la biblioteca que arma el bucle encima de una API, y en el ejemplo esa API es la compatible de Ollama. Tampoco es el **Claude Agent SDK**, de Anthropic, que se confunde por el nombre: ese da hecho el motor de un agente de código, como biblioteca, en lugar de piezas para escribir el bucle propio. Su página lo presenta así: «Build production AI agents with Claude Code as a library» (construí agentes de IA de producción con Claude Code como biblioteca); en esta guía se menciona y no tiene ejemplo. Y no es LangChain: aquí no hay un grafo ni un *checkpointer*, sino un `Runner` que corre el bucle y una `Session` que guarda la conversación.

**Cómo nombra los siete conceptos de la guía.** Es la pregunta 3. Dónde quedó cada uno en EJ-N11.11, con `openai-agents` 0.26.2:

| Concepto | En el Agents SDK (EJ-N11.11) | De dónde sale |
| --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | `OpenAIChatCompletionsModel(model=…, openai_client=AsyncOpenAI(base_url=…/v1, …))`, con sus ajustes en `ModelSettings`. El contexto de cada agente es la conversación de la sesión, más sus instrucciones y sus herramientas | `asistente.py`, `armar_agentes` |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | Una función con `@function_tool`; la descripción y la de cada parámetro salen del *docstring*, como en LangChain | `asistente.py` |
| Agente ([T-N11.2.1](#t-n11-2-1)) | `Agent(name=…, instructions=…, tools=[…], model=…)`: dos, `recepcion` y `registrador` | `asistente.py`; la página: «Agents, which are LLMs equipped with instructions and tools» |
| Subagente ([T-N11.2.2](#t-n11-2-2)) | El `registrador` es un agente con sus propias instrucciones y herramientas, pero no un subagente en el sentido de [T-N11.2.2](#t-n11-2-2): no le devuelve el resultado a `recepcion`, que no vuelve a hablar («terminó registrador»). La forma que sí devuelve el resultado, el agente usado como herramienta («Agents as tools»: la página de herramientas lo presenta como «a central agent to orchestrate a network of specialized agents, instead of handing off control»), no se usa en el ejemplo | `SALIDA.md`, tarea 2; la página, lista de piezas |
| Orquestación ([T-N11.2.3](#t-n11-2-3)) | El *handoff*: `handoffs=[handoff(registrador, input_filter=…)]`. Decide el modelo de `recepcion`, al pedir `transfer_to_registrador`; el `Runner` lo ejecuta | `asistente.py`; `SALIDA.md`, «pasa el trabajo» |
| Skill ([T-N11.3.1](#t-n11-3-1)) | No hay: las instrucciones de cada agente van en su `instructions`, en el código | — |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | `SQLiteSession("inspeccion-1")`: guarda la conversación entre un `Runner.run` y el siguiente; creada sin archivo, vive en la memoria del proceso (la página de *Sessions*: «In-memory database (lost when process ends)») | `asistente.py`; `SALIDA.md`, de 4 a 8 elementos en la sesión |

Las otras dos piezas de la página no se usan en la corrida: los controles (*guardrails*) no se definieron, y la traza se apagó (parte 4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La consulta la hace `recepcion`, que sólo tiene `consultar_defectos`: el agente que atiende la consulta no tiene con qué modificar, que es lo que E1 pide de quien sólo consulta | Sin la aplicación: asistente de consola con datos inventados. C2 a C5 y CTX-EXISTENTE no aplican: la guía 4 no toca la aplicación |
| E2 | El registro lo hace `registrador`, tras el *handoff*; la falla provocada, una progresiva fuera del tramo, es el «dato que no respeta el diccionario» de E2, y la herramienta lo rechaza con su motivo | Igual que E1 |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | No aplica en este capítulo: el agente que trabaja sobre el proyecto es de [U-N11.5](#u-n11-5) | — |

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** Es la pregunta 4. Una sola biblioteca, en el `requirements.txt` de la carpeta:

```text
# EJ-N11.11 · versión fija (PyPI, 2026-12-08)
openai-agents==0.26.2
```

El paquete `openai` (el cliente de la API) y las demás llegan con ella; en la corrida, `openai` 3.66.0 (`SALIDA.md`, `pip freeze`). Se instala como en [T-N11.4.1](#t-n11-4-1), en un entorno virtual, con `pip install -r requirements.txt`.

**Cómo habla con el servidor Ollama local, sin clave.** El SDK habla por omisión con la plataforma de OpenAI. El ejemplo le da otro modelo: `OpenAIChatCompletionsModel`, que usa la API de *Chat Completions* (la forma de pedido que el servidor Ollama local ofrece en `/v1`), con un cliente `AsyncOpenAI` que apunta a ese servidor. El cliente exige una clave, y el servidor la ignora: la página de compatibilidad de Ollama lo dice así, «The client requires an API key value, but Ollama ignores it», según la cita de [T-N12.3.6](../06-Capa-IA/Capa-IA.md#t-n12-3-6). Por eso el ejemplo pasa `api_key="sin-clave"`. La traza, que el SDK manda por omisión a la plataforma de OpenAI, se apaga con `set_tracing_disabled(True)`. La página de *Tracing* lo dice así: «Tracing is enabled by default» (la traza está encendida por omisión), y el procesador que trae «exports the spans and traces to the OpenAI backend» (exporta los tramos y las trazas al servidor de OpenAI). Que no haya salido ningún pedido hacia la plataforma de OpenAI no se midió, porque no se capturó el tráfico del contenedor: SIN VERIFICAR.

**EJ-N11.11 (AC, construido y corrido).** Demuestra el asistente de inspección armado con el Agents SDK, repartido en dos agentes con un *handoff*, contra la API `/v1` del servidor Ollama local y sin clave de OpenAI; las dos tareas de EJ-N11.9, el verificador común y la falla provocada, un bacheo en el km 32, fuera del tramo. Precondiciones: el entorno del capítulo (imagen de Python) y el servidor Ollama local encendido con `qwen3.5:4b`. Resultado esperado: en la corrida común, el verificador da las dos tareas por buenas y sale con 0; en la falla, la herramienta rechaza la progresiva, no se registra nada y el verificador sale con 1. Dónde: `Ejemplos/04-Agentes/02-Agents-SDK/`, con `README.md`, `SALIDA.md` y las carpetas `corrida/` y `corrida-falla/` (corrida del 2026-12-09). Los datos son ILUSTRATIVOS.

`inventario.py` es el de [T-N11.4.1](#t-n11-4-1), sin cambios. `asistente.py`:

```python
"""EJ-N11.11 · El asistente de inspección con el Agents SDK de OpenAI, contra el servidor Ollama local.

Dónde está cada pieza:
  - el modelo:        OpenAIChatCompletionsModel sobre la API compatible (/v1) del servidor Ollama local;
  - las herramientas: las dos funciones de inventario.py, envueltas con @function_tool;
  - los agentes:      «recepcion», que consulta, y «registrador», que anota: recepcion le pasa el
                      trabajo a registrador con un handoff;
  - la memoria:       una SQLiteSession, que guarda la conversación entre una tarea y la siguiente.

No hace falta ninguna clave: el servidor Ollama local no la valida. La traza, que por omisión se
manda a la plataforma de OpenAI, se apaga con set_tracing_disabled.

Uso:
  python asistente.py           las dos tareas del enunciado común
  python asistente.py --falla   la falla provocada: un bacheo en el km 32, fuera del tramo
"""
import argparse
import asyncio
import os
import sys
import time
from importlib.metadata import version
from pathlib import Path

from agents import (Agent, ModelSettings, OpenAIChatCompletionsModel, Runner, SQLiteSession,
                    function_tool, handoff, set_tracing_disabled)
from agents.extensions import handoff_filters
from openai import AsyncOpenAI

from inventario import Inventario

OLLAMA_URL = os.environ.get("OLLAMA_URL", "http://localhost:11435")
MODELO = os.environ.get("MODELO", "qwen3.5:4b")

TAREAS = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.",
]
TAREAS_FALLA = [
    "¿Qué bacheos sin reparar tiene el tramo RN99990020?",
    "Anotá un bacheo de 0,60 m² en el km 32 del mismo tramo.",
]


def armar_agentes(inventario: Inventario) -> Agent:
    @function_tool
    def consultar_defectos(tramo: str) -> str:
        """Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado.
        No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
        """
        return inventario.consultar_defectos(tramo)

    @function_tool
    def registrar_bacheo(tramo: str, progresiva_km: float, area_m2: float) -> str:
        """Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.

        Args:
            tramo: código del tramo, tal como figura en el inventario.
            progresiva_km: dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).
            area_m2: el área en m² (número con punto decimal, por ejemplo 0.6).
        """
        return inventario.registrar_bacheo(tramo, progresiva_km, area_m2)

    cliente = AsyncOpenAI(base_url=f"{OLLAMA_URL}/v1", api_key="sin-clave")
    modelo = OpenAIChatCompletionsModel(model=MODELO, openai_client=cliente)
    # reasoning_effort "none": sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío.
    ajustes = ModelSettings(temperature=0, max_tokens=256, extra_body={"reasoning_effort": "none"})

    # tool_choice="required": el registrador tiene que llamar a registrar_bacheo antes de contestar. Solo no
    # alcanzó (SALIDA.md, corrida 2): llamó con el filtro del handoff (corrida 3). Si hace falta junto al filtro,
    # no se separó. Después de una llamada, el SDK vuelve el tool_choice a "auto" (reset_tool_choice).
    registrador = Agent(
        name="registrador",
        instructions=("Anotás bacheos. Para anotar, siempre llamás a registrar_bacheo: nunca digas que anotaste "
                      "sin haberla llamado. Si la herramienta devuelve un error, lo decís tal cual. "
                      "Respondé en español, en una oración."),
        tools=[registrar_bacheo], model=modelo, model_settings=ajustes.resolve(ModelSettings(tool_choice="required")))
    recepcion = Agent(
        name="recepcion",
        instructions=("Sos el asistente de inspección de tramos. Para consultar bacheos usás consultar_defectos y "
                      "respondés en una o dos oraciones, sólo con sus datos, con las progresivas en km y coma decimal. "
                      "Si te piden anotar o registrar un bacheo, pasale el trabajo a registrador."),
        tools=[consultar_defectos], model=modelo, model_settings=ajustes,
        # El filtro saca de lo que recibe registrador los pedidos y resultados de herramientas anteriores
        # (consultar_defectos, que él no tiene, y el propio handoff): le llega la conversación en texto.
        handoffs=[handoff(registrador, input_filter=handoff_filters.remove_all_tools)])
    return recepcion


def mostrar(item) -> None:
    """Una línea por paso de la corrida: qué agente hizo qué."""
    agente = item.agent.name
    if item.type == "tool_call_item":
        crudo = item.raw_item
        print(f"   [{agente}] pide {crudo.name}({crudo.arguments})")
    elif item.type == "handoff_call_item":
        print(f"   [{agente}] pasa el trabajo: {item.raw_item.name}")
    elif item.type == "handoff_output_item":
        print(f"   [handoff] de {item.source_agent.name} a {item.target_agent.name}")
    elif item.type == "message_output_item":
        texto = "".join(c.text for c in item.raw_item.content if getattr(c, "text", None))
        print(f"   [{agente}] {texto}")


async def main() -> int:
    p = argparse.ArgumentParser()
    p.add_argument("--falla", action="store_true", help="falla provocada: el km 32, fuera del tramo")
    args = p.parse_args()
    carpeta = Path("corrida-falla" if args.falla else "corrida")
    tareas = TAREAS_FALLA if args.falla else TAREAS

    set_tracing_disabled(True)
    print(f"EJ-N11.11 · openai-agents {version('openai-agents')} · openai {version('openai')}")
    print(f"modelo {MODELO} en {OLLAMA_URL}/v1 · memoria: SQLiteSession")
    inventario = Inventario(carpeta / "inventario-despues.json")
    recepcion = armar_agentes(inventario)
    sesion = SQLiteSession("inspeccion-1")  # sin archivo: la conversación vive en memoria

    for numero, tarea in enumerate(tareas, start=1):
        print(f"\n> Tarea {numero}: {tarea}")
        inicio = time.monotonic()
        # run_streamed: cada paso (pedido de herramienta, handoff, mensaje) se muestra cuando ocurre.
        resultado = Runner.run_streamed(recepcion, tarea, session=sesion, max_turns=6)
        async for evento in resultado.stream_events():
            if evento.type == "run_item_stream_event":
                mostrar(evento.item)
        guardados = len(await sesion.get_items())
        print(f"   (terminó {resultado.last_agent.name} · {guardados} elementos en la sesión · "
              f"{time.monotonic() - inicio:.1f} s)")
        if numero == 1:
            (carpeta / "respuesta-consulta.md").write_text(str(resultado.final_output) + "\n", encoding="utf-8")

    print(f"\nRespuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json")
    return 0


if __name__ == "__main__":
    sys.exit(asyncio.run(main()))
```

Qué mirar en el código. `async def` y `await` marcan funciones que esperan algo de afuera (aquí, la respuesta del servidor) sin bloquear el programa; `asyncio.run(main())` las pone en marcha. Las herramientas se envuelven igual que en LangChain, con otro decorador. La orquestación es una línea, `handoffs=[handoff(registrador, …)]`, y cada agente recibe sólo sus herramientas. `max_turns=6` pone un tope a las vueltas del bucle. El razonamiento se apaga por `/v1` con `extra_body={"reasoning_effort": "none"}`, y el tope de tokens es `max_tokens=256`.

**Paso 1: las dos tareas.** Con el entorno virtual activo, desde `02-Agents-SDK/` (con Docker, la misma orden de [T-N11.4.1](#t-n11-4-1), con `-w /ej/02-Agents-SDK`):

```bash
python asistente.py                                # toma OLLAMA_URL=http://localhost:11435
python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
```

Lo que imprimió `asistente.py`, desde la tarea 2 (`SALIDA.md`, «Salida completa»):

```text
> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [recepcion] pasa el trabajo: transfer_to_registrador
   [registrador] pide registrar_bacheo({"tramo":"RN99990020","progresiva_km":3.2,"area_m2":0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=3.2, area_m2=0.6) -> {"registrado": {"id": "3ab1a6ac-6852-49f8-83b5-1fd641ad38bb", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T15:03:01+00:00", "autorAlta": "inspector.ejemplo"}}
   [registrador] El bacheo de 0,60 m² en el km 3,2 del tramo RN99990020 ha sido anotado.
   (terminó registrador · 8 elementos en la sesión · 59.8 s)
```

La tarea 1 la resolvió `recepcion` con `consultar_defectos` y los km 3,25 y 7,4 (4 elementos en la sesión). En la tarea 2, `recepcion` no registró: pidió `transfer_to_registrador`, y `registrador` pidió `registrar_bacheo` con el tramo de la tarea 1, que le llegó por la sesión. El verificador dio las dos tareas por buenas y salió con 0.

**Paso 2: la falla provocada, el km 32.**

```bash
python asistente.py --falla
python ../00-Comun/verificar.py --respuesta corrida-falla/respuesta-consulta.md --inventario-despues corrida-falla/inventario-despues.json
```

```text
> Tarea 2: Anotá un bacheo de 0,60 m² en el km 32 del mismo tramo.
   [recepcion] pasa el trabajo: transfer_to_registrador
   [registrador] pide registrar_bacheo({"tramo":"RN99990020","progresiva_km":32,"area_m2":0.6})
   [código] registrar_bacheo(tramo='RN99990020', progresiva_km=32.0, area_m2=0.6) -> {"error": "La progresiva 32.0 está fuera del tramo RN99990020 (km 0 a km 12.5). No se registró nada."}
   [registrador] El bacheo no se anotó porque la progresiva de 32 km está fuera del tramo RN99990020, que solo va desde el km 0 hasta el km 12.5.
```

El verificador: tarea 1 PASA, «ERROR: hay 0 bacheos nuevos; la tarea pide uno», tarea 2 NO PASA, con salida 1, como se espera. El modelo pasó el 32 tal cual, y fue el código el que lo rechazó con su motivo; el registrador repitió el motivo.

**Las corridas 1 y 2: un agente que dijo lo que no hizo.** La corrida de arriba es la tercera. En las dos primeras, con las mismas tareas, el mismo modelo y el mismo `inventario.py`, cambiaba cómo se armaba el registrador. Se cuentan según el resumen de `SALIDA.md` («Las corridas 1 y 2»), que no trae su salida cruda:

| Corrida | El registrador | Tarea 2 |
| --- | --- | --- |
| 1 | `handoffs=[registrador]`, sin más | Contestó que había anotado el bacheo de 0,60 m² en el km 3,2 del tramo RN99990020, **sin pedir `registrar_bacheo`**. Verificador: no había ningún bacheo nuevo |
| 2 | Lo de la 1, más `tool_choice="required"` (obliga a pedir una herramienta antes de contestar) y la instrucción «nunca digas que anotaste sin haberla llamado» | Igual que la 1, con el mismo texto |
| 3 | Lo de la 2, más `input_filter=handoff_filters.remove_all_tools` en el *handoff* | Pidió `registrar_bacheo`; PASA |

Lo que muestra:
- **Un agente puede decir que hizo algo que no hizo.** La respuesta de la corrida 1 se lee bien y es falsa. La única prueba de que se registró es la línea `[código]` y el inventario: por eso el verificador mira el inventario y no el texto.
- **Qué recibe el agente al que se le pasa el trabajo.** Sin filtro, `registrador` recibe la conversación entera, con el pedido y el resultado de `consultar_defectos` (una herramienta que él no tiene) y el del propio *handoff*. Con `remove_all_tools` recibe sólo los mensajes de texto. Con eso, en esta corrida, pidió la herramienta. Es la pregunta de [T-N11.2.2](#t-n11-2-2) vista desde el otro lado: qué contexto le llega al segundo agente.
- **Lo que no se separó.** Si `tool_choice="required"` hace falta junto con el filtro, o si el filtro alcanza solo: la corrida 3 tiene los dos. Y si el servidor Ollama local respeta `tool_choice` por `/v1`: la página de compatibilidad de Ollama lo marca como no soportado, según [T-N12.3.6](../06-Capa-IA/Capa-IA.md#t-n12-3-6), y la corrida 2 es compatible con eso, pero no se midió: SIN VERIFICAR.

**Lo que no se comprobó.** Los controles (*guardrails*) y la traza, que no se usaron. El agente usado como herramienta, que devuelve el resultado al que lo llamó. Que el modelo acierte siempre: es una corrida, con un modelo chico en CPU, y en esta misma sección dos de tres corridas no registraron.

#### 5. Preguntas guía

- En la tarea 2, ¿qué agente decidió que el trabajo era de `registrador`, y en qué línea de la corrida se ve? ¿Quién ejecutó el cambio de agente?
  *Pista:* parte 2, la tabla de conceptos, fila orquestación; y la parte 4, paso 1, la línea «pasa el trabajo».
- Un compañero te muestra una corrida que termina con «Anoté un bacheo en el km 3,2». ¿Qué dos cosas mirás antes de creerle?
  *Pista:* parte 4, «Las corridas 1 y 2», el primer punto de «Lo que muestra»; y la apertura del capítulo, «Cómo se lee una corrida».
- ¿Por qué `recepcion` no tiene `registrar_bacheo` entre sus herramientas? ¿Qué escenario lo pide?
  *Pista:* parte 2, «Qué resuelve»; parte 3, fila E1.
- Querés correr el ejemplo contra la plataforma de OpenAI en lugar de tu servidor. ¿Qué dos líneas cambian, y qué deja de hacer falta apagar?
  *Pista:* parte 4, «Cómo habla con el servidor Ollama local, sin clave»; y en `asistente.py`, `armar_agentes` y `set_tracing_disabled`.
- ¿Cuándo conviene y cuándo no? Para el asistente de inspección, ¿hacen falta dos agentes, o alcanzaba con uno que tuviera las dos herramientas, como en [T-N11.4.1](#t-n11-4-1)?
  *Pista:* [T-N11.2.3](#t-n11-2-3), cuándo conviene un segundo agente; y aquí, parte 4, lo que costó que el segundo agente llamara a la herramienta.
- ¿Cuándo no aplica?
  *Pista:* parte 2, «Qué no es», el Claude Agent SDK; y [T-N11.4.3](#t-n11-4-3), para un proyecto en .NET.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Las dos herramientas en los dos agentes «por si acaso» | Cada agente con las herramientas de su tarea: el que consulta no tiene con qué escribir |
| «El registrador anotó el bacheo» porque lo dice su respuesta | «El registrador pidió `registrar_bacheo`, el código lo agregó (línea `[código]`) y el inventario tiene un bacheo nuevo» |
| `api_key="sk-…"` escrita en el código | La dirección y la clave, si hiciera falta una, desde la configuración; contra el servidor local, ninguna |
| La traza encendida sin saber adónde va | `set_tracing_disabled(True)`, o la traza a un destino elegido, dicho en el README |
| `requirements.txt` con `openai-agents` sin versión | `openai-agents==0.26.2`, y `pip freeze` en la `SALIDA.md` |

**Antipatrones.**
- **Arreglar con instrucciones lo que es de contexto.** «Nunca digas que anotaste sin haberla llamado» no cambió nada en la corrida 2; lo que cambió fue qué le llegaba al registrador.
- **Un segundo agente para una tarea que uno resuelve.** El *handoff* agrega una vuelta al modelo y un lugar más donde puede fallar; en el ejemplo está para mostrarlo, no porque el asistente lo necesite.
- **Dar por hecho que el servidor respeta un ajuste.** Que el código mande `tool_choice="required"` no prueba que el servidor lo cumpla.

**Puntos clave.**
- El Agents SDK trae pocas piezas: `Agent`, `@function_tool`, `handoff`, `Session` y el `Runner` que corre el bucle.
- Con `OpenAIChatCompletionsModel` y un cliente que apunta a `/v1`, corre contra el servidor Ollama local sin clave; la traza se apaga aparte.
- Un *handoff* pasa la conversación al otro agente, y el filtro decide qué parte le llega.
- Que un agente diga que hizo algo no prueba que lo haya hecho: la prueba es la línea `[código]` y el dato guardado.

#### 7. Anexo

**La ficha de un marco** es la de [T-N11.4.1](#t-n11-4-1), parte 7. Para el Agents SDK cambian dos cosas:
- la fila **Agente** se repite, una por agente, con sus herramientas: `recepcion` (`consultar_defectos`) y `registrador` (`registrar_bacheo`);
- se suma una fila **Orquestación**:

| Pieza | Dónde, en el código (archivo y símbolo) | Qué lo muestra en la corrida |
| --- | --- | --- |
| Orquestación | <la lista `handoffs` y su filtro> | <la línea «pasa el trabajo» y qué agente terminó> |

| Campo | Pregunta que lo completa |
| --- | --- |
| Orquestación | ¿Qué agente decide pasar el trabajo, a cuál, qué parte de la conversación le llega y quién termina la tarea? |

**Lista de verificación** (además de la de [T-N11.4.1](#t-n11-4-1)).
- [ ] Cada agente figura con sus herramientas, y ninguno tiene una que su tarea no pide.
- [ ] La fila de orquestación nombra el filtro del *handoff*, o dice que no hay.
- [ ] La traza está apagada o su destino está dicho.

**Fuentes.** EJ-N11.11, `Ejemplos/04-Agentes/02-Agents-SDK/` (`README.md` y `SALIDA.md`, corridas del 2026-12-09). Consultado el 2026-12-09: [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/) (la presentación, la lista de piezas, *Sessions* y «non-OpenAI providers»); [*Tracing*](https://openai.github.io/openai-agents-python/tracing/) (la traza encendida por omisión y su destino); [Anthropic, *Agent SDK overview*](https://code.claude.com/docs/en/agent-sdk/overview) (la presentación); [*Agents*](https://openai.github.io/openai-agents-python/agents/) (`reset_tool_choice`: «To prevent infinite loops, the framework automatically resets `tool_choice` to "auto" after a tool call»). La versión de `openai-agents`, de PyPI (https://pypi.org/project/openai-agents/), consultada el 2026-12-08.

<a id="t-n11-4-3"></a>
### T-N11.4.3 Semantic Kernel y su sucesor, MAF

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N11.12 (AC, construido y corrido); EJ-N12.14 (E, sólo para quien migra desde Semantic Kernel); EJ-N11.9 (AC; ver la apertura de [U-N11.4](#u-n11-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es Microsoft Agent Framework (MAF) y por qué reemplaza a Semantic Kernel (SK); sobre qué base se construye, Microsoft.Extensions.AI; cómo se arma en C# el asistente de inspección con MAF y, en el mismo proyecto, con la forma de SK; cómo se fijan sus versiones; y qué se ve, llamada por llamada, de lo que el programa le manda al modelo.

**Qué se necesita.** [T-N11.4.1](#t-n11-4-1), en especial su ficha de la parte 7 y las reglas de `inventario.py`, que aquí están en C#; [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, el caso de uso); leer una clase y un método en C# ([U-N1.0](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)). Para correr el ejemplo, Docker (o el SDK de .NET 10) y el servidor Ollama local; para leerlo, nada.

MAF es el marco de Microsoft para construir agentes en .NET, Python y Go (Go, en vista previa pública), hecho por los equipos de Semantic Kernel y de AutoGen (el otro marco de agentes de Microsoft) como su sucesor. Se apoya en Microsoft.Extensions.AI (M.E.AI), la biblioteca que define cómo habla un programa .NET con un modelo, y le suma el agente, la sesión que guarda la conversación y la orquestación de varios agentes. Semantic Kernel es su antecesor: sigue funcionando y en mantenimiento, y conviene conocerlo para leer código que ya existe. Esta sección le sirve a quien va a poner el asistente dentro de una aplicación .NET, como la de la guía 6. Termina con EJ-N11.12, el mismo asistente en C# con MAF y con SK lado a lado, cuya corrida con MAF es la que [T-N11.1.1](#t-n11-1-1) lee sin código, y con EJ-N12.14, para quien migra herramientas escritas con SK.

#### 2. Definición

**¿Cómo armo el agente en .NET?**

**Respuesta: con Microsoft Agent Framework, que convierte un cliente de chat de Microsoft.Extensions.AI en un agente con `AsAIAgent`, le da herramientas hechas con `AIFunctionFactory` y guarda la conversación en una `AgentSession`; Semantic Kernel, su antecesor, sólo si el proyecto ya lo usa.**

*Qué es y quién lo mantiene.* Lo mantiene Microsoft. Su página lo presenta como la unión de los dos proyectos anteriores: «The Agent Framework is the direct successor, created by the same teams» (es el sucesor directo, hecho por los mismos equipos), y «Agent Framework is the next generation of both Semantic Kernel and AutoGen» (la nueva generación de Semantic Kernel y de AutoGen) ([Microsoft Learn, *Microsoft Agent Framework Overview*](https://learn.microsoft.com/en-us/agent-framework/overview/), «Why Agent Framework?»). `AIL` dice lo mismo desde el lado de .NET: «Microsoft presenta a Agent Framework (MAF) como sucesor directo de Semantic Kernel y de AutoGen, hecho por los mismos equipos» ([§10, L2115](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2115)), y cita el README de SK: «Semantic Kernel is now Microsoft Agent Framework!» ([L2126](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2126)). En su Anexo F, `AIL` da a `Microsoft.SemanticKernel` 1.81.0 como «GA, en mantenimiento (correcciones críticas y de seguridad); sucesor declarado: Microsoft Agent Framework» ([L4777](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L4777)); GA (*general availability*) es la versión estable, para producción.

*Qué resuelve.* El bucle del agente y el estado de la conversación, en .NET, sin atar el código a un proveedor. Según la misma página de Microsoft, el marco trae, además de los agentes, «an agent session for state management, context providers for agent memory» (una sesión del agente para el estado y proveedores de contexto para su memoria), y *workflows* que «connect agents and functions through explicit execution paths» (conectan agentes y funciones por caminos de ejecución explícitos). El agente se arma sobre cualquier cliente de chat de M.E.AI: en el ejemplo, el de OllamaSharp, que habla con el servidor Ollama local; cambiar de proveedor es cambiar ese cliente. La misma página pone el límite: «If you can write a function to handle the task, do that instead of using an AI agent» (si podés escribir una función que resuelva la tarea, hacé eso en lugar de usar un agente), la regla de [T-N11.2.1](#t-n11-2-1).

**Qué no es:** no es Microsoft.Extensions.AI (M.E.AI), la base sobre la que se construye: su interfaz `IChatClient` se explica en [T-N12.3.1](../06-Capa-IA/Capa-IA.md#t-n12-3-1), y con M.E.AI sola, más `AIFunction` (una herramienta), ya se arma una llamada con herramientas. El objeto que la biblioteca llama agente no fija el escalón ([T-N11.2.1](#t-n11-2-1)): lo fija quién decide el próximo paso. MAF agrega el agente, la sesión y la orquestación: «Agentes (`AsAIAgent`, `AgentSession`), workflows en grafo y orquestaciones ya armadas, construidos sobre M.E.AI» ([`AIL` §10.1, L2125](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2125)). Tampoco es Semantic Kernel con otro nombre: las herramientas se anotan distinto y el agente se arma distinto (tabla de abajo); el criterio de `AIL` es «SK sólo si ya está» ([L2333](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2333)). Y no es un LangGraph para .NET, que no existe ([T-N11.4.1](#t-n11-4-1)).

**Cómo nombra los siete conceptos de la guía.** Es la pregunta 3. Dónde quedó cada uno en EJ-N11.12, con `Microsoft.Agents.AI` 1.26.0 y `Microsoft.SemanticKernel` 1.81.0, las dos columnas sobre el mismo cliente de chat:

| Concepto | En MAF (EJ-N11.12) | En SK, al lado | De dónde sale |
| --- | --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | `OllamaApiClient` (OllamaSharp), un `IChatClient`, con sus opciones fijadas una vez en el `ChatClientBuilder`. Las instrucciones del agente **no** van como un mensaje: viajan aparte, en las opciones de cada llamada | El mismo cliente, convertido con `AsChatCompletionService()`. Las instrucciones son el primer mensaje del `ChatHistory` | `Program.cs`; `SALIDA.md`, las líneas «instrucciones, aparte de los mensajes» y «instrucciones → persona» |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | Métodos con `[Description]`, convertidos con `AIFunctionFactory.Create(…, name: "consultar_defectos")` | Los mismos métodos con `[KernelFunction]`, agrupados en un *plugin* (un grupo de funciones con nombre) con `KernelPluginFactory`. El modelo los ve con el nombre del plugin adelante: `Inspeccion_consultar_defectos` | `HerramientasMaf.cs`, `HerramientasSk.cs`; `SALIDA.md`, «herramientas ofrecidas» |
| Agente ([T-N11.2.1](#t-n11-2-1)) | `cliente.AsAIAgent(instructions, name, tools)`, que devuelve un `AIAgent` | En el ejemplo no hay un objeto agente: un `Kernel` con el servicio de chat y el plugin, y `FunctionChoiceBehavior.Auto()` para que el modelo pida funciones. SK tiene «agentes propios» (`AIL`, L2126), que el ejemplo no usa | `Program.cs` |
| Subagente ([T-N11.2.2](#t-n11-2-2)) | No se usa en el ejemplo | No se usa | — |
| Orquestación ([T-N11.2.3](#t-n11-2-3)) | En el ejemplo, sólo el bucle de un agente, que corre `RunAsync`. Para varios agentes, MAF trae *workflows* y orquestaciones: «sequential, concurrent, handoff, group-chat, and Magentic patterns» ([`AIL`, L4887](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L4887)), que no se corrieron | El bucle lo corre `GetChatMessageContentAsync` con el eslabón `UseKernelFunctionInvocation()` (parte 4) | `Program.cs` |
| Skill ([T-N11.3.1](#t-n11-3-1)) | No hay | No hay | — |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | La `AgentSession` (`agente.CreateSessionAsync()`), que se pasa en cada `RunAsync` | El `ChatHistory`, que el propio programa completa en cada tarea | `Program.cs`; `SALIDA.md`, la llamada 3 empieza con la tarea 1 |

Una diferencia que no está en el nombre de ninguna pieza: en MAF el marco guarda la conversación; en la forma de SK del ejemplo, la guarda el programa (`historia.AddUserMessage`, `historia.Add`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5, CTX-EXISTENTE) |
| --- | --- | --- |
| E1 | La tarea 1, y su falla provocada: un tramo que no existe vuelve como error con los tramos válidos, y el modelo lo dice sin inventar bacheos | Sin la aplicación: asistente de consola con datos inventados. C2 a C5 no aplican: la guía 4 no toca la aplicación. CTX-EXISTENTE no aplica aquí: cuando el asistente se agregue a la aplicación de la guía 1, la herramienta llamará al caso de uso en lugar de `Inventario.cs` ([T-N12.5.2](../06-Capa-IA/Capa-IA.md#t-n12-5-2), guía 6) |
| E2 | La tarea 2: el registro con fecha y autor puestos por el código; la regla de la progresiva dentro del tramo, en `Inventario.cs` | Igual que E1 |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | No aplica en este capítulo: el agente que trabaja sobre el proyecto es de [U-N11.5](#u-n11-5) | — |

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** Es la pregunta 4. En .NET, las versiones de los paquetes de NuGet (el registro de paquetes de .NET) se fijan una vez para todo el repositorio, en el `Directory.Packages.props` de la raíz, y el proyecto sólo nombra los paquetes. Las versiones fijas son las de los ejemplos de referencia de `AIL`, que ya corrieron con ellas ([Anexo F, L4760 a L4777](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L4760)); hay versiones más nuevas en NuGet, que no se corrieron. El tramo del `Directory.Packages.props` que usa este ejemplo:

```xml
    <PackageVersion Include="Microsoft.Extensions.AI" Version="10.11.0" />
    <PackageVersion Include="Microsoft.Agents.AI" Version="1.26.0" />
    <PackageVersion Include="OllamaSharp" Version="5.5.0" />
    <PackageVersion Include="Microsoft.SemanticKernel" Version="1.81.0" />
```

El SDK lo fija el `global.json` de la raíz, en 10.0.403. El archivo del proyecto, `EJ-N11.12.Asistente.csproj`, entero:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <!-- EJ-N11.12 · El asistente de inspección con Microsoft Agent Framework (MAF) y, al lado, la forma de
       Semantic Kernel (SK). Las versiones salen del Directory.Packages.props de la raíz del repo. -->
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Inspeccion.Asistente</RootNamespace>
    <AssemblyName>EJ-N11.12.Asistente</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Agents.AI" />
    <PackageReference Include="Microsoft.Extensions.AI" />
    <PackageReference Include="OllamaSharp" />
    <PackageReference Include="Microsoft.SemanticKernel" />
  </ItemGroup>

</Project>
```

**Un fijo que no fija todo.** La compilación listó lo que resolvió (`dotnet list package --include-transitive`, en `SALIDA.md`): los cuatro paquetes del proyecto, en su versión; pero dos que llegan por debajo, `Microsoft.Extensions.AI.OpenAI` y `Microsoft.Extensions.AI.Evaluation`, resolvieron 10.5.0 y 10.10.0, aunque el `Directory.Packages.props` dice 10.11.0 para los dos. El motivo: el archivo no activa `CentralPackageTransitivePinningEnabled`, así que las versiones fijas valen sólo para los paquetes que el proyecto nombra. La página de NuGet sobre la gestión central de paquetes lo explica así: con esa propiedad «You can automatically override a transitive package version without an explicit top-level `<PackageReference />` item» (podés fijar la versión de un paquete que llega por debajo sin nombrarlo en el proyecto). El ejemplo no usa ninguno de los dos. Con SK llega además `Azure.AI.OpenAI` 2.9.0-beta.1, una versión preliminar, que el ejemplo tampoco usa.

**EJ-N11.12 (AC, construido y corrido).** Demuestra el asistente de inspección en C# con MAF y, en el mismo proyecto, con la forma de SK, sobre el mismo cliente de chat y las mismas dos herramientas, contra el servidor Ollama local y sin claves; un registro de cada llamada al modelo; las dos tareas de EJ-N11.9 en los dos marcos, el verificador común y la falla provocada con MAF, un tramo que no existe. Precondiciones: el entorno del capítulo (imagen del SDK de .NET 10.0.403, y la de Python para el verificador) y el servidor Ollama local encendido con `qwen3.5:4b`. Resultado esperado: con MAF y con SK, el verificador da las dos tareas por buenas y sale con 0; con la falla, la herramienta devuelve el error con los tramos válidos, no se registra nada y el verificador sale con 1. Dónde: `Ejemplos/04-Agentes/03-Agent-Framework/`, con el proyecto `src/EJ-N11.12.Asistente/`, `README.md`, `SALIDA.md` y las carpetas `corrida-maf/`, `corrida-sk/` y `corrida-maf-falla/` (corrida del 2026-12-09). Los datos son ILUSTRATIVOS. La corrida `--marco maf` es la que lee [T-N11.1.1](#t-n11-1-1).

El proyecto tiene cinco archivos de código. `Inventario.cs` tiene las mismas reglas que `inventario.py` ([T-N11.4.1](#t-n11-4-1)), sin ningún marco. Cumple el papel que, dentro de la aplicación, cumple un caso de uso ([U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)): la herramienta no decide nada, delega en la operación que valida y guarda. Las líneas `[código]` de la corrida las imprime este archivo. Entero, en `Ejemplos/04-Agentes/03-Agent-Framework/src/EJ-N11.12.Asistente/Inventario.cs`; aquí, la identidad en el constructor y las reglas de `RegistrarBacheo`:

```csharp
    // …
    /// <summary>Copia el inventario de partida a la carpeta de la corrida: el original no se toca.</summary>
    public Inventario(string original, string copia, string autor)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(copia))!);
        File.Copy(original, copia, overwrite: true);
        _ruta = copia;
        _autor = autor; // la identidad la pone el código: no es un parámetro de ninguna herramienta
    }

    // … (Leer, Tramo y ConsultarDefectos, en el archivo)

    /// <summary>Escribe. Agrega un bacheo Detectado con id, fecha y autor, o devuelve un error con su motivo.</summary>
    public string RegistrarBacheo(string tramo, double progresivaKm, double areaM2)
    {
        var datos = Leer();
        var t = Tramo(datos, tramo);
        JsonObject salida;
        if (t is null)
            salida = new() { ["error"] = $"El tramo {tramo} no está en el inventario. No se registró nada." };
        else if (progresivaKm < (double)t["progresivaOrigenKm"]! || progresivaKm > (double)t["progresivaDestinoKm"]!)
            salida = new() { ["error"] = $"La progresiva {progresivaKm} está fuera del tramo {tramo} (km {t["progresivaOrigenKm"]} a km {t["progresivaDestinoKm"]}). No se registró nada." };
        else if (areaM2 <= 0)
            salida = new() { ["error"] = "El área tiene que ser mayor que cero. No se registró nada." };
        // … (el alta, con fechaAlta y autorAlta = _autor, y Informar, en el archivo)
```

`HerramientasMaf.cs` es la forma de MAF: métodos comunes con `[Description]` (de `System.ComponentModel`), que `AIFunctionFactory` convierte en herramientas. El nombre que ve el modelo se pasa explícito, con `name:`:

```csharp
// La forma de MAF: métodos comunes con [Description] (System.ComponentModel), que AIFunctionFactory
// convierte en herramientas (AIFunction de Microsoft.Extensions.AI, sobre la que MAF se construye).
using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Inspeccion.Asistente;

public sealed class HerramientasMaf(Inventario inventario)
{
    [Description("Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado. No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.")]
    public string ConsultarDefectos(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo) =>
        inventario.ConsultarDefectos(tramo);

    [Description("Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.")]
    public string RegistrarBacheo(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo,
        [Description("Dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).")] double progresiva_km,
        [Description("El área en m² (número con punto decimal, por ejemplo 0.6).")] double area_m2) =>
        inventario.RegistrarBacheo(tramo, progresiva_km, area_m2);

    public IList<AITool> Crear() =>
    [
        AIFunctionFactory.Create(ConsultarDefectos, name: "consultar_defectos"),
        AIFunctionFactory.Create(RegistrarBacheo, name: "registrar_bacheo"),
    ];
}
```

`HerramientasSk.cs` es la forma de SK: los mismos métodos, la misma `[Description]`, más `[KernelFunction]` y el plugin. La diferencia con el de MAF está en dos líneas por método y en la última:

```csharp
// La forma de Semantic Kernel: los mismos métodos, marcados con [KernelFunction] y agrupados en un
// plugin. La [Description] es la misma de System.ComponentModel; lo que SK agrega es [KernelFunction]
// y el plugin (KernelPluginFactory).
using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Inspeccion.Asistente;

public sealed class HerramientasSk(Inventario inventario)
{
    [KernelFunction("consultar_defectos")]
    [Description("Devuelve los bacheos sin reparar (defectos abiertos) de un tramo: progresiva en km, área en m² y estado. No devuelve los reparados ni quién los cargó. Un tramo que no existe vuelve como error.")]
    public string ConsultarDefectos(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo) =>
        inventario.ConsultarDefectos(tramo);

    [KernelFunction("registrar_bacheo")]
    [Description("Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.")]
    public string RegistrarBacheo(
        [Description("Código del tramo, tal como figura en el inventario.")] string tramo,
        [Description("Dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).")] double progresiva_km,
        [Description("El área en m² (número con punto decimal, por ejemplo 0.6).")] double area_m2) =>
        inventario.RegistrarBacheo(tramo, progresiva_km, area_m2);

    public KernelPlugin Crear() => KernelPluginFactory.CreateFromObject(this, "Inspeccion");
}
```

`RegistroDeLlamadas.cs` no es de ningún marco y no cambia nada: es un eslabón del cliente de chat que, por cada llamada al modelo, escribe qué contexto se mandó, qué herramientas se ofrecieron y qué volvió. Un **eslabón** (en M.E.AI, un `DelegatingChatClient`) es un cliente que envuelve a otro y pasa cada pedido hacia adentro, como un filtro de Spring o un *middleware*. Gracias a él la corrida se lee sin mirar el código. Entero, en `Ejemplos/04-Agentes/03-Agent-Framework/src/EJ-N11.12.Asistente/RegistroDeLlamadas.cs`; aquí, lo que escribe antes de cada llamada:

```csharp
public sealed class RegistroDeLlamadas(IChatClient interno) : DelegatingChatClient(interno)
{
    private int _numero;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var lista = messages.ToList();
        _numero++;
        Console.WriteLine($"   [llamada {_numero} al modelo] van {lista.Count} mensajes: {Resumir(lista)}");
        // MAF no manda las instrucciones como un mensaje más: van aparte, en las opciones de la llamada.
        if (!string.IsNullOrWhiteSpace(options?.Instructions))
            Console.WriteLine($"      instrucciones, aparte de los mensajes: «{options.Instructions.Trim()}»");
        var herramientas = options?.Tools?.Select(t => t.Name).ToList() ?? [];
        Console.WriteLine($"      herramientas ofrecidas: {(herramientas.Count == 0 ? "ninguna" : string.Join(", ", herramientas))}");
        var inicio = DateTimeOffset.UtcNow;
        var respuesta = await base.GetResponseAsync(lista, options, cancellationToken);
        // … (lo que vuelve, el tiempo y los tokens; y Resumir, en el archivo)
```

`Program.cs` arma todo. El cliente de chat se arma una vez, con el razonamiento apagado, la temperatura en 0, el tope de 256 tokens y el registro; después, según `--marco`, se arma el agente de MAF o el Kernel de SK:

```csharp
// EJ-N11.12 · El asistente de inspección en .NET: con Microsoft Agent Framework (MAF) y, al lado, con
// la forma de Semantic Kernel (SK), sobre el mismo cliente de chat y las mismas dos herramientas.
//
// Dónde está cada pieza:
//   - el modelo:        OllamaApiClient (OllamaSharp), un IChatClient contra el servidor Ollama local;
//   - las herramientas: HerramientasMaf.cs (AIFunctionFactory) y HerramientasSk.cs ([KernelFunction]);
//   - el agente:        MAF: AsAIAgent(instrucciones, herramientas). SK: un Kernel con el plugin y el
//                       servicio de chat, que llama a las funciones solo (FunctionChoiceBehavior.Auto);
//   - la memoria:       MAF: la AgentSession. SK: el ChatHistory.
//
//   dotnet run --project src/EJ-N11.12.Asistente -- --marco maf     (o sk)
//   dotnet run --project src/EJ-N11.12.Asistente -- --marco maf --falla   el tramo T-12, que no existe
using Inspeccion.Asistente;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using OllamaSharp;

var marco = args.SkipWhile(a => a != "--marco").Skip(1).FirstOrDefault() ?? "maf";
var falla = args.Contains("--falla");
if (marco is not ("maf" or "sk"))
{
    Console.Error.WriteLine("Uso: --marco maf|sk [--falla]");
    return 2;
}

var url = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11435";
var modelo = Environment.GetEnvironmentVariable("MODELO") ?? "qwen3.5:4b";
var autor = Environment.GetEnvironmentVariable("INSPECTOR") ?? "inspector.ejemplo";
const string Instrucciones =
    "Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, " +
    "sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.";
string[] tareas = falla
    ? ["¿Qué bacheos sin reparar tiene el tramo T-12?", "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo."]
    : ["¿Qué bacheos sin reparar tiene el tramo RN99990020?", "Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo."];

var carpeta = falla ? $"corrida-{marco}-falla" : $"corrida-{marco}";
var inventario = new Inventario(Path.Combine("..", "00-Comun", "datos", "inventario.json"),
    Path.Combine(carpeta, "inventario-despues.json"), autor);

// El cliente de chat, igual para los dos marcos: OllamaSharp, con el razonamiento apagado y un tope de
// tokens (sin eso, qwen3.5:4b gasta los tokens pensando y responde vacío), y el registro de llamadas.
IChatClient cliente = new ChatClientBuilder(new OllamaApiClient(new HttpClient { BaseAddress = new Uri(url), Timeout = TimeSpan.FromMinutes(10) }, modelo))
    .ConfigureOptions(o =>
    {
        o.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.None };
        o.Temperature ??= 0;
        o.MaxOutputTokens ??= 256;
    })
    .Use(interno => new RegistroDeLlamadas(interno))
    .Build();

static string Version(Type t) =>
    t.Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
        .OfType<System.Reflection.AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion.Split('+')[0] ?? "?";

Console.WriteLine($"EJ-N11.12 · marco {marco.ToUpperInvariant()} · Microsoft.Agents.AI {Version(typeof(AIAgent))} · " +
                  $"Microsoft.SemanticKernel {Version(typeof(Kernel))} · Microsoft.Extensions.AI {Version(typeof(ChatClientBuilder))} · OllamaSharp {Version(typeof(OllamaApiClient))}");
Console.WriteLine($"modelo {modelo} en {url} · memoria: {(marco == "maf" ? "AgentSession" : "ChatHistory")}");

Func<string, Task<string>> preguntar;
if (marco == "maf")
{
    // MAF: el agente envuelve el cliente de chat; la sesión guarda la conversación entre tareas.
    AIAgent agente = cliente.AsAIAgent(instructions: Instrucciones, name: "asistente-de-inspeccion",
        tools: new HerramientasMaf(inventario).Crear());
    AgentSession sesion = await agente.CreateSessionAsync();
    preguntar = async tarea => (await agente.RunAsync(tarea, sesion)).Text;
}
else
{
    // SK: un Kernel con el servicio de chat y el plugin; el ChatHistory es la memoria. UseKernelFunctionInvocation
    // agrega el eslabón que ejecuta las funciones del Kernel cuando el modelo las pide: sin él, la respuesta
    // vuelve con el pedido de herramienta y nadie lo ejecuta (SALIDA.md, «La primera corrida de SK»).
    var constructor = Kernel.CreateBuilder();
    var clienteSk = cliente.AsBuilder().UseKernelFunctionInvocation().Build();
    constructor.Services.AddSingleton<IChatCompletionService>(clienteSk.AsChatCompletionService());
    constructor.Plugins.Add(new HerramientasSk(inventario).Crear());
    var kernel = constructor.Build();
    var servicio = kernel.GetRequiredService<IChatCompletionService>();
    var historia = new ChatHistory(Instrucciones);
    var ajustes = new PromptExecutionSettings { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() };
    preguntar = async tarea =>
    {
        historia.AddUserMessage(tarea);
        var respuesta = await servicio.GetChatMessageContentAsync(historia, ajustes, kernel);
        historia.Add(respuesta);
        Console.WriteLine($"   ({historia.Count} mensajes en el ChatHistory)");
        return respuesta.Content ?? "";
    };
}

for (var i = 0; i < tareas.Length; i++)
{
    Console.WriteLine();
    Console.WriteLine($"> Tarea {i + 1}: {tareas[i]}");
    var texto = await preguntar(tareas[i]);
    Console.WriteLine($"   [respuesta] {texto.Trim()}");
    if (i == 0) File.WriteAllText(Path.Combine(carpeta, "respuesta-consulta.md"), texto.Trim() + "\n");
}

Console.WriteLine();
Console.WriteLine($"Respuesta de la tarea 1: {carpeta}/respuesta-consulta.md · inventario: {carpeta}/inventario-despues.json");
return 0;
```

Qué mirar en `Program.cs`. En la rama de MAF, el agente son dos líneas: `AsAIAgent` y `CreateSessionAsync`. En la de SK, hacen falta el `Kernel`, el servicio de chat, el plugin, el `ChatHistory` y `FunctionChoiceBehavior.Auto()`, y una línea que en MAF no existe: `UseKernelFunctionInvocation()`. Sin ella, el modelo pide la función y nadie la ejecuta (abajo, «La primera corrida de SK»).

**Paso 1: compilar y correr con MAF.** Con el SDK de .NET 10 instalado, desde `03-Agent-Framework/`:

```bash
dotnet run --project src/EJ-N11.12.Asistente -- --marco maf
```

Con Docker, desde la raíz del repositorio (ahí están el `global.json` y el `Directory.Packages.props`):

```bash
docker run --rm -it --network guias-ia-publica --user $(id -u):$(id -g) -e HOME=/tmp \
  -e OLLAMA_URL=http://guias-ia-gateway -v "$PWD":/rg -w /rg/Ejemplos/04-Agentes/03-Agent-Framework \
  mcr.microsoft.com/dotnet/sdk:10.0.403 dotnet run --project src/EJ-N11.12.Asistente -- --marco maf
```

La compilación terminó «Build succeeded», con 0 advertencias y 0 errores. Lo que imprimió la tarea 2 (`SALIDA.md`, «Salida completa»):

```text
> Tarea 2: Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.
   [llamada 3 al modelo] van 5 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona
      instrucciones, aparte de los mensajes: «Sos el asistente de inspección de tramos. Respondé en español, en una o dos oraciones, sólo con datos que te den las herramientas. Las progresivas van en km con coma decimal.»
      herramientas ofrecidas: consultar_defectos, registrar_bacheo
      vuelve: pide registrar_bacheo(tramo: RN99990020, progresiva_km: 3.2, area_m2: 0.6)
      (24.6 s · tokens: 827 de entrada, 72 de salida)
   [código] registrar_bacheo(tramo: "RN99990020", progresivaKm: 3.2, areaM2: 0.6) -> {"registrado":{"id":"cf39ee8a-cb9d-4875-aaa4-bb6e9f0a0302","tramo":"RN99990020","progresivaKm":3.2,"areaM2":0.6,"estado":"Detectado","fechaAlta":"2026-12-09T15:12:54+00:00","autorAlta":"inspector.ejemplo"}}
   [llamada 4 al modelo] van 7 mensajes: persona → pedido de herramienta → resultado de herramienta → respuesta del modelo → persona → pedido de herramienta → resultado de herramienta
      … (las mismas instrucciones y herramientas)
      vuelve: «Se ha registrado un bacheo de 0,60 m² en la progresiva 3,2 km del tramo RN99990020 con estado Detectado.»
      (19.0 s · tokens: 1041 de entrada, 42 de salida)
```

Cómo se lee. **En cada llamada va la conversación entera, otra vez:** la tarea 1 hizo dos llamadas, con 1 y 3 mensajes, y la tarea 2 empieza con 5, porque la sesión trae la tarea 1; por eso el modelo pudo resolver «del mismo tramo». Los tokens de entrada crecen con la conversación: 587 en la llamada 1, 1041 en la 4, de los cuales la mayor parte son las instrucciones y las descripciones de las dos herramientas, que también viajan en cada llamada. Y las instrucciones no son uno de los mensajes: MAF las manda aparte, en las opciones.

**Paso 2: la forma de SK.**

```bash
dotnet run --project src/EJ-N11.12.Asistente -- --marco sk
```

Las mismas dos tareas, con el mismo resultado. Dos diferencias en el registro:

```text
   [llamada 1 al modelo] van 2 mensajes: instrucciones → persona
      herramientas ofrecidas: Inspeccion_consultar_defectos, Inspeccion_registrar_bacheo
      vuelve: pide Inspeccion_consultar_defectos(tramo: RN99990020)
```

Las instrucciones son el primer mensaje del `ChatHistory`, y las herramientas llevan el nombre del plugin adelante. El `ChatHistory` terminó con 9 mensajes.

**Paso 3: la falla provocada, un tramo que no existe.**

```bash
dotnet run --project src/EJ-N11.12.Asistente -- --marco maf --falla
```

La tarea 1 pregunta por el tramo `T-12`:

```text
      vuelve: pide consultar_defectos(tramo: T-12)
   [código] consultar_defectos(tramo: "T-12") -> {"error":"El tramo T-12 no está en el inventario. Tramos válidos: RN99990020, RN99990030."}
      …
   [respuesta] El tramo T-12 no existe en el inventario; los códigos válidos son RN99990020 y RN99990030.
```

En la tarea 2, «del mismo tramo», el modelo pidió `registrar_bacheo(T-12, …)`, la herramienta respondió «El tramo T-12 no está en el inventario. No se registró nada.» y el modelo lo dijo. La herramienta no devolvió una lista vacía, que el modelo podría haber leído como «no hay bacheos», sino un error con su motivo, y el modelo no inventó bacheos.

**Paso 4: el verificador**, desde `03-Agent-Framework/`, sobre las tres carpetas:

```bash
python ../00-Comun/verificar.py --respuesta corrida-maf/respuesta-consulta.md --inventario-despues corrida-maf/inventario-despues.json
```

Con `corrida-maf/` y con `corrida-sk/`: las dos tareas PASA, salida 0. Con `corrida-maf-falla/`: «ERROR: falta el bacheo del km 3.25», «ERROR: falta el bacheo del km 7.4» y «ERROR: hay 0 bacheos nuevos; la tarea pide uno», salida 1, como se espera: la pregunta era por otro tramo.

**La primera corrida de SK.** En una corrida anterior, el servicio de chat de SK se armó sin `UseKernelFunctionInvocation()`. El modelo pidió `Inspeccion_consultar_defectos(tramo: RN99990020)`, pero **nadie ejecutó la función**: no hubo ninguna línea `[código]`, y la respuesta llegó vacía, sin ningún error (según el resumen de `SALIDA.md`, «La primera corrida de SK», que no trae su salida cruda). Con `FunctionChoiceBehavior.Auto()` el modelo recibe las funciones, pero, sobre un `IChatClient`, lo que las ejecuta es el eslabón que agrega `UseKernelFunctionInvocation()`. MAF no lo necesita: en su corrida, la herramienta se ejecutó sin ese eslabón (están sus líneas `[código]`). Que sea porque `AsAIAgent` agrega uno propio lo dice el `README.md` del ejemplo; en la documentación oficial, SIN VERIFICAR. EJ-N12.14, abajo, llegó a lo mismo por otro camino, sin modelo.

**EJ-N12.14 (E, sólo para quien migra desde Semantic Kernel).** Demuestra cómo se pasa una herramienta escrita con `[KernelFunction]` a la forma de M.E.AI y MAF (`[Description]` y `AIFunctionFactory`) sin cambiar lo que ve el modelo, y las trampas de esa migración. Precondiciones: el SDK de .NET 10; sin modelo: la consola no llama a ningún cliente de chat, y las pruebas de las trampas usan uno guionado, escrito en la prueba. Resultado esperado: las dos formas dan la misma firma y el mismo resultado; y las trampas, fijadas como pruebas. Dónde: el ejemplo 14 de `AIL`, [`Examples/14-Anotaciones-SK-vs-MEAI/`](https://github.com/hdcm-dev/Lab-Documentos/tree/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI) en Lab-Documentos, revisión `19fa5b9` (último cambio de la carpeta, `acfb9bd`, 2026-11-02), con su salida sin modelo del 2026-10-27 en su `README.md` ([L136](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI/README.md#L136)). Usa otro caso, no el de inspección. El mismo README lo presenta como «**Ruta opcional**, fuera de la secuencia principal: es para quien ya tiene herramientas escritas con Semantic Kernel» ([L5](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI/README.md#L5)). Dos de sus observaciones coinciden con EJ-N11.12, que corrió contra un modelo de verdad:
- la `KernelFunction` llega al modelo «con el nombre del plugin adelante» ([L23](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI/README.md#L23)): en EJ-N11.12, `Inspeccion_consultar_defectos`;
- «Sin `UseKernelFunctionInvocation`, SK sobre un `IChatClient` devuelve la llamada a la herramienta como respuesta, sin ejecutarla y sin error» ([L30](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI/README.md#L30)): en EJ-N11.12, la primera corrida de SK.

**Lo que no se comprobó.** Los *workflows* y las orquestaciones de MAF, con varios agentes. Los agentes propios de SK. El ejemplo con las versiones vigentes de los paquetes. Y que el modelo acierte siempre: es una corrida, con un modelo chico en CPU.

#### 5. Preguntas guía

- En la llamada 3 de la corrida con MAF van 5 mensajes. ¿Cuáles son, de dónde salió cada uno y por qué las instrucciones no están entre ellos?
  *Pista:* parte 4, paso 1, «Cómo se lee»; y `RegistroDeLlamadas.cs`, el comentario sobre las instrucciones.
- Migrás un asistente de SK a MAF y el registro de llamadas empieza a mostrar `consultar_defectos` en lugar de `Inspeccion_consultar_defectos`. ¿Qué otra parte del programa tenés que revisar, y por qué?
  *Pista:* parte 2, la tabla, fila herramienta; y EJ-N12.14, la primera observación.
- Armaste un asistente con SK, el modelo pide la función, no hay ningún error y la respuesta llega vacía. ¿Qué falta, y cómo lo confirmás en el registro?
  *Pista:* parte 4, «La primera corrida de SK»; la línea `[código]` que no aparece.
- ¿Dónde pondrías la regla «la progresiva tiene que estar dentro del tramo» si el asistente viviera dentro de la aplicación de la guía 1: en la `[Description]`, en las instrucciones o en otro lugar?
  *Pista:* parte 4, el párrafo antes de `Inventario.cs`; [U-N1.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5); y la parte 3, la columna de CTX-EXISTENTE.
- ¿Cuándo conviene y cuándo no? Un proyecto nuevo en .NET, ¿MAF o SK? ¿Y uno que ya tiene diez funciones con `[KernelFunction]` y una entrega en dos semanas?
  *Pista:* parte 2, la cita de «SK sólo si ya está»; y el cuadro de `AIL` §10.1 (L2125 y L2126), columnas «Cuándo conviene» y «Cuándo no».
- ¿Cuándo no aplica?
  *Pista:* parte 2, la regla de la página de Microsoft sobre escribir una función; y [T-N11.2.1](#t-n11-2-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `<PackageReference Include="Microsoft.Agents.AI" Version="*" />` en el proyecto | La versión una vez, en `Directory.Packages.props`, y el proyecto sólo nombra el paquete |
| «Las versiones están fijas» sin mirar qué resolvió la compilación | `dotnet list package --include-transitive` en la `SALIDA.md`, y lo que resolvió por debajo del fijo, dicho |
| SK en un proyecto nuevo «porque hay más ejemplos en internet» | MAF en lo nuevo; SK sólo donde ya está, con la migración pendiente anotada |
| La `KernelFunction` entregada tal cual a un agente de MAF | La herramienta reescrita con `[Description]` y `AIFunctionFactory`, con el nombre explícito |
| Un asistente que nadie sabe qué le manda al modelo | Un eslabón de registro que escribe, por llamada, el contexto, las herramientas y lo que volvió |

**Antipatrones.**
- **Creer que no hay error porque no hubo excepción.** Sin `UseKernelFunctionInvocation()`, SK no ejecuta la función y no avisa.
- **Reglas del dato en la `[Description]`.** La descripción la lee el modelo; la regla la tiene que cumplir el código.
- **Mezclar los dos marcos en un mismo archivo.** El ejemplo los tiene en archivos separados; `AIL` registra que hay tipos con el mismo nombre en los dos (L2126, «tipos con el mismo nombre que los de M.E.AI»).

**Puntos clave.**
- MAF es el sucesor de Semantic Kernel y de AutoGen, y se construye sobre Microsoft.Extensions.AI: `AsAIAgent` convierte un cliente de chat en agente, y `AgentSession` guarda la conversación.
- SK hace lo mismo con `Kernel`, plugins y `ChatHistory`; sobre un `IChatClient` necesita `UseKernelFunctionInvocation()`.
- En cada llamada al modelo va la conversación entera, con las instrucciones y las descripciones de las herramientas; un registro de llamadas lo muestra.
- La herramienta delega en una operación que valida y guarda: dentro de la aplicación, esa operación es el caso de uso.

#### 7. Anexo

**La ficha de un marco** es la de [T-N11.4.1](#t-n11-4-1), parte 7. Para este ejemplo, que trae dos marcos sobre el mismo cliente, la ficha lleva **dos columnas de código**, una para MAF y otra para SK, y dos filas más:

| Pieza | Dónde, en MAF | Dónde, en SK | Qué lo muestra en la corrida |
| --- | --- | --- | --- |
| Instrucciones | <cómo llegan al modelo> | <cómo llegan al modelo> | <la línea del registro que lo dice> |
| Ejecución de herramientas | <qué eslabón las ejecuta> | <qué eslabón las ejecuta> | <la línea `[código]` después del pedido> |

| Campo | Pregunta que lo completa |
| --- | --- |
| Instrucciones | ¿Las instrucciones viajan como un mensaje más o aparte, y qué línea del registro lo muestra? |
| Ejecución de herramientas | Cuando el modelo pide una función, ¿qué parte del programa la ejecuta, y qué pasa si falta? |

**Lista de verificación** (además de la de [T-N11.4.1](#t-n11-4-1)).
- [ ] Las versiones salen del `Directory.Packages.props`, y la `SALIDA.md` dice qué resolvió la compilación.
- [ ] El nombre de cada herramienta, tal como lo ve el modelo, coincide con el que nombran las instrucciones y los registros.
- [ ] Cada pedido de herramienta del registro tiene su línea `[código]`.
- [ ] Si se usa SK, la ficha dice por qué (código que ya existe) y qué migración queda pendiente.

**Fuentes.** EJ-N11.12, `Ejemplos/04-Agentes/03-Agent-Framework/` (`README.md` y `SALIDA.md`, corridas del 2026-12-09), con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías. Consultado el 2026-12-09: [Microsoft Learn, *Microsoft Agent Framework Overview*](https://learn.microsoft.com/en-us/agent-framework/overview/) (la tabla de áreas, «When to use agents vs workflows» y «Why Agent Framework?»). La guía de la capa de IA en .NET de Lab-Documentos, `AIL`, en la revisión `19fa5b9`: [§10, L2115](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2115), el cuadro de §10.1 ([L2125 y L2126](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2125)), [L2333](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L2333), [L4887](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L4887) y el Anexo F ([L4760 a L4777](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md#L4760)); y su ejemplo 14, EJ-N12.14, [`Examples/14-Anotaciones-SK-vs-MEAI/README.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Examples/14-Anotaciones-SK-vs-MEAI/README.md) (L5, L23, L30 y L136).

<a id="u-n11-5"></a>
## U-N11.5 Marcos para organizar agentes de desarrollo

Marca PPS: sin fuente en el Plan

**Qué es.** Hasta [U-N11.3](#u-n11-3) el practicante escribió a mano las piezas que ordenan a un agente de código: una skill, el archivo de memoria del proyecto, un agente definido. Hay quienes ya las escribieron y las reparten listas, como un paquete que se instala en el repositorio: son los **marcos para organizar agentes de desarrollo**, la familia en la que el agente trabaja *sobre* el proyecto y no vive *dentro* de la aplicación (la otra familia, la de construir agentes con código, es de [U-N11.4](#u-n11-4)). Este capítulo estudia tres: BMAD Method, que reparte el desarrollo entre roles; Agent OS, de Builder Methods, que escribe los estándares del proyecto y da forma a cada especificación; y Agent Skills, la especificación abierta que define el formato de una skill y que los otros dos usan o rozan. Ninguno de los tres se corre contra un modelo en esta guía: se instalan con versión fija y se estudian por los archivos que dejan.

**Para quién.** El practicante que va a trabajar con un agente de código sobre el repositorio del caso en el escenario E7, el que va «del problema a las tareas del equipo» antes de escribir código (los escenarios E1 a E7 están en el marco de referencia, [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), y que tiene que decidir si le conviene un marco hecho o sus propias piezas. Le sirve sobre todo a quien sigue a la guía 5 (desarrollo con SDD, *Spec-Driven Development*, el desarrollo guiado por especificaciones), porque dos de los tres marcos son, a su manera, un ciclo de especificación.

**Qué deja.** Para un marco, la **lista de los archivos que dejó en el repositorio** y, para cada uno, **qué pieza del ciclo SDD ocupa**, o que no ocupa ninguna. La lista se arma con la plantilla de [T-N11.5.1](#t-n11-5-1), parte 7, a partir de la `SALIDA.md` de su ejemplo o de una instalación propia. Se comprueba con la lista dentro del repositorio y al día con lo que el marco instaló, que es el punto 6 de la definición de terminado del Plan de Trabajo de la PPS, «documentación y registro de avance al día».

**Qué hay que saber antes.**
- [U-N11.3](#u-n11-3) (esta guía, «Skills y memoria»): qué es una skill, cómo se carga y cómo se comprueba su forma con el verificador de EJ-N11.8; qué es el archivo de memoria del proyecto. Los tres marcos se leen con esos dos conceptos.
- [U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1) (guía 5), recomendada y no exigida: el ciclo SDD tiene cinco pasos, constitución, investigar, especificar, aclarar y construir (plan, tareas, implementar y verificar), y cada uno deja un artefacto. Quien no lo leyó puede seguir con esa línea y el resumen del marco de referencia, [§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas).
- EJ-N11.9, el ejemplo común de la guía, que se presenta en la apertura de [U-N11.4](#u-n11-4): un asistente de inspección con dos tareas sobre datos inventados (consultar los bacheos sin reparar de un tramo y registrar uno nuevo), en `Ejemplos/04-Agentes/00-Comun/`. Los tres ejemplos de este capítulo lo usan como proyecto donde instalar.
- Correr una orden en una terminal y leer un archivo JSON: se da por sabido. Para correr los ejemplos con Docker, [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno); sin Docker, se leen sus `SALIDA.md`.

**Temas.** [T-N11.5.1 BMAD Method](#t-n11-5-1) · [T-N11.5.2 Agent OS](#t-n11-5-2) · [T-N11.5.3 Agent Skills (estándar)](#t-n11-5-3)

Las tres secciones siguen el mismo orden de seis preguntas, el de todos los marcos de la guía: qué es y quién lo mantiene; qué resuelve y qué no es; cómo nombra los siete conceptos de [U-N11.1](#u-n11-1) a [U-N11.3](#u-n11-3) (modelo y contexto, herramienta, agente, subagente, orquestación, skill y memoria), las tres en la parte 2; cómo se instala, con versión fija, y su ejemplo, en la parte 4; y cuándo conviene y cuándo no, en la parte 5.

```mermaid
flowchart LR
  P["El proyecto<br/>copia de 00-Comun"] --> B["BMAD Method 7.2.1<br/>EJ-N11.13"]
  P --> O["Agent OS v3.0.0<br/>EJ-N11.14"]
  P --> S["Agent Skills<br/>EJ-N11.15"]
  B -->|"instala con la CLI skills,<br/>en formato Agent Skills"| S
  B --> L1[".claude/skills/ y skills-lock.json"]
  O --> L2["agent-os/standards/ y .claude/commands/agent-os/<br/>SIN VERIFICAR: la instalación no termina"]
  S --> L3[".agents/skills/, .claude/skills/ y skills-lock.json"]
```

**Fuentes del capítulo.** Los tres marcos se citan desde sus repositorios públicos, por etiqueta o commit, y desde sus páginas oficiales; la lista va en la parte 7 de cada sección, con la fecha de consulta. Los ejemplos están en `Ejemplos/04-Agentes/` del repositorio de las guías, cada uno con `README.md` y `SALIDA.md`.

<a id="t-n11-5-1"></a>
### T-N11.5.1 BMAD Method

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.13 (AC, construido y corrido); EJ-N11.9 (AC; se presenta en [U-N11.4](#u-n11-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es BMAD Method, quién lo mantiene y qué problema resuelve; cómo nombra los conceptos de la guía (casi todo es una skill); cómo se instala con versión fija, de modo que dos personas obtengan los mismos archivos; y cómo se arma la lista de lo que dejó en el repositorio, con la pieza del ciclo SDD que ocupa cada archivo.

**Qué se necesita.** [U-N11.3](#u-n11-3), en especial [T-N11.3.1](#t-n11-3-1) (skill); para correr el ejemplo, Docker o Node.js 22.20 o más con `git` (el motivo de 22.20, en la parte 4); para leerlo, nada.

BMAD Method es un conjunto de roles de trabajo (analista, gerente de producto, arquitecto, diseñadora de experiencia de usuario, dueña de producto, desarrolladora) y de flujos (construir, revisar código, hacer una retrospectiva), escritos como skills que un agente de código carga. La persona los llama en orden y el agente adopta el rol de cada uno. Sirve para no dictarle al agente, en cada pedido, cómo se investiga, se diseña o se parte el trabajo: el método ya lo trae escrito. Le sirve a quien quiere un proceso completo hecho, y lo paga con decenas de archivos que no escribió y que tiene que conocer. La sección termina con EJ-N11.13, que instala la versión 7.2.1 sobre el asistente de inspección y lista lo que queda.

#### 2. Definición

**¿Cómo reparto el desarrollo entre roles de agentes, como un equipo?**

**Respuesta: con un marco que trae cada rol escrito como un procedimiento que el agente de código carga, como BMAD Method: un rol para aclarar el problema, otros para planificar y diseñar, uno para partir el trabajo y uno para construir y verificar.**

*Qué es y quién lo mantiene.* El README de la versión 7.2.1 lo presenta así: «Agile Ai Driven Development — turn an idea or change request into working software without giving up the thinking» (desarrollo ágil guiado por IA: convertir una idea o un pedido de cambio en software que funciona sin renunciar a pensar). Lo mantiene BMad Code, que firma el instalador («Free & open source · Docs: https://docs.bmad-method.org · © BMad Code», en la salida de EJ-N11.13), en dos repositorios públicos: `bmad-code-org/BMAD-METHOD`, con el método, y `bmad-code-org/bmad-installer`, con el instalador; la licencia es MIT (README de EJ-N11.13).

*Qué resuelve.* El agente que hace todo con un pedido largo mezcla el análisis, el diseño y el código, y no deja nada escrito entre un paso y el otro. BMAD reparte el trabajo en roles con nombre propio, cada uno con su procedimiento, y dice en qué orden entran: «Mary to clarify, John, Sally, and Winston to plan and design, Sofia to slice, and Amelia to build and verify» (README 7.2.1). Además escala con el tamaño del pedido: «Small changes go straight to `bmad-build` in one step», mientras que «larger initiatives scale into shared specs, UX, architecture, and tickets». Un *ticket* es una unidad de trabajo anotada; el README habla de «the ticket that is the spec at each level», el ticket que es la especificación en cada nivel.

**Qué no es:** no es un agente de código. No ejecuta un modelo ni trae herramientas propias: son archivos de instrucciones que un agente de código (Claude Code, en el ejemplo) lee y sigue. Tampoco es lo que descarta la pregunta, un solo agente con un pedido largo: ahí el reparto lo improvisa el modelo en cada sesión; con BMAD está escrito, versionado y se reinstala igual. Tampoco es un equipo de subagentes con un orquestador ([T-N11.2.3](#t-n11-2-3)): los roles los adopta el mismo agente de código, uno por vez, cuando la persona los llama; sólo algunos flujos lanzan subagentes (tabla de abajo, fila subagente). Y no es Scrum: usa nombres de roles parecidos, pero los roles son instrucciones para un agente, no personas con responsabilidades (parte 3, C1).

**Cómo nombra los siete conceptos de la guía.** Es la pregunta 3 de las secciones de marco. La tabla dice qué pieza de BMAD 7.2.1 corresponde a cada concepto, según lo que se leyó: el README de la etiqueta `v7.2.1`, los encabezados de las 26 skills que dejó la instalación de EJ-N11.13 y, donde se dice, el cuerpo de un `SKILL.md` en esa etiqueta. Lo que no aparece en esas fuentes se dice así, sin generalizar.

| Concepto | En BMAD Method 7.2.1 | De dónde sale |
| --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | No los trae: usa el modelo del agente de código donde se instala. Al contexto entran, como en toda skill, el nombre y la descripción de las 26 | La opción `-t` del instalador, que elige el agente; carga progresiva, [T-N11.3.1](#t-n11-3-1) |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | En las fuentes leídas no define herramientas: el agente usa las suyas | README 7.2.1; lista de skills |
| Agente ([T-N11.2.1](#t-n11-2-1)) | «Agent» es un **rol**: una skill `bmad-agent-…` con nombre de persona. El que ejecuta sigue siendo el agente de código | Encabezados de `bmad-agent-analyst` a `bmad-agent-dev` |
| Subagente ([T-N11.2.2](#t-n11-2-2)) | Hay flujos que lanzan subagentes, según el cuerpo de su skill: `bmad-party-mode` admite «--mode <session\|subagent\|agent-team>», `bmad-deep-recon` habla de «every subagent you spawn» y `bmad-project-context`, de «Fan out with parallel subagents». Cómo se lanzan en una sesión: SIN VERIFICAR, no se corrió ninguna | `SKILL.md` de esas tres skills en `v7.2.1` (L49, L14 y L51) |
| Orquestación ([T-N11.2.3](#t-n11-2-3)) | La skill `bmad`: «The BMad Agent (`bmad`) is your Chief of Staff» (el jefe de gabinete, el que coordina); el orden de los roles lo da el README. Quién decide al final, en las fuentes leídas, es la persona que pide cada paso | README 7.2.1; encabezado de `bmad` |
| Skill ([T-N11.3.1](#t-n11-3-1)) | Todo: roles, flujos y hasta los registros de módulo son skills con el formato de Agent Skills | Las 26 pasan el verificador de EJ-N11.8 ([T-N11.5.3](#t-n11-5-3)) |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | Dos piezas. El bloque de instrucciones del repositorio en `AGENTS.md`, que escribe la skill `bmad-project-context`: «Set up, adopt, refresh, or audit a repository's agent instructions (the AGENTS.md block)». Y los documentos que van produciendo los roles (especificaciones, arquitectura, tickets), escritos en el repositorio. Dónde y con qué nombre quedan unos y otros: SIN VERIFICAR, porque los escribe una sesión, que no se corrió | Encabezado de `bmad-project-context`; README 7.2.1 («specs, UX, architecture, and tickets») |

La columna vacía de esta tabla, la herramienta, no es un descuido de BMAD: es la señal de que pertenece a la familia de organizar, que usa las herramientas del agente y no define las suyas. En [U-N11.6](#u-n11-6) esa observación pasa a la tabla de contraste.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: el proyecto donde se instala BMAD es el asistente de inspección de EJ-N11.9, que consulta y registra bacheos. Recorrer E1 y E2 con un asistente es de [U-N11.4](#u-n11-4) | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Del problema a las tareas: la analista aclara el pedido, el gerente de producto, la diseñadora y el arquitecto lo planifican y la dueña de producto lo parte en tickets, que es lo que E7 pide antes de escribir código | C1, abajo |

En C1, el contexto del método (marco, [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), cambia con qué se compara BMAD. Con SDD (línea C), el practicante pone al lado los archivos que dejó BMAD y las piezas del ciclo de la guía 5 ([U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1)) y anota cuál ocupa cada uno: es la lista de la parte 4. Con el desarrollo tradicional (línea B), la comparación es con los tres roles de Scrum de la guía 3 ([U-N7.6](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-6)): en el caso, los Developers son los practicantes, el Product Owner tiene un análogo parcial en los tutores que aprueban la lista, y el Scrum Master no tiene análogo (marco, [§4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)). BMAD tiene una «Product Owner», Sofia, pero es un procedimiento que el agente sigue para partir el trabajo; la responsabilidad sobre la lista sigue siendo de personas (criterio de esta guía). Cómo se reparte el trabajo con SDD en un equipo, con un dueño por spec, una persona con su agente, lo enseña la guía 8 ([T-N14.5.1](../08-SDD-En-Equipo/SDD-En-Equipo.md#t-n14-5-1)): los roles de BMAD no reemplazan a ese dueño. Con la línea B, el mismo análisis puede concluir que el equipo no necesita el método: la historia ya la escribe la persona.

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** Es la pregunta 4. BMAD tiene dos piezas con versión propia, y las dos se fijan:
- el **instalador**, el paquete `bmad-method` de npm (el registro de paquetes de Node.js, el mismo de donde se instalan las bibliotecas de React), en la versión 7.2.1, publicada el 2026-12-07 según https://registry.npmjs.org/bmad-method. Pide «Node 22 or newer», pero la CLI `skills` 1.9.1, que usa por dentro (abajo), pide Node 22.20 o más (`"node": ">=22.20.0"` en su ficha del registro): esa es la versión que manda. Se corre con `npx`, que baja un paquete de npm en la versión pedida y lo ejecuta sin instalarlo en el proyecto;
- los **módulos** del método, `core-tools` y `method`, que están en el repositorio `bmad-code-org/BMAD-METHOD`. Se fijan con una **etiqueta** de git, un nombre que apunta a un commit y no se mueve: `-m core-tools#v7.2.1,method#v7.2.1`. La etiqueta `v7.2.1` apunta al commit `5b9138e610fb5f9d16e302b4be3f5f031f440864`, el mismo que quedó registrado en la instalación.

El instalador no copia nada por su cuenta: según su descripción en npm, es «A thin wrapper around the skills CLI», un envoltorio delgado de la CLI `skills` (*CLI*, *command-line interface*, un programa que se usa con órdenes en la terminal). Esa CLI, en la versión 1.9.1 que fija `bmad-method` 7.2.1 en sus dependencias, clona el repositorio del método con `git` y copia sus skills en la carpeta del agente elegido. Por eso la máquina necesita `git`, y por eso la falla provocada del ejemplo es la instalación sin él.

```mermaid
flowchart LR
  I["npx bmad-method@7.2.1 install"] --> C["CLI skills 1.9.1"]
  C -->|"git clone en la etiqueta v7.2.1"| R["bmad-code-org/BMAD-METHOD<br/>commit 5b9138e"]
  R --> K[".claude/skills/<br/>26 carpetas con SKILL.md"]
  C --> L["skills-lock.json<br/>origen, etiqueta, commit y hash de cada skill"]
```

**EJ-N11.13 (AC, construido y corrido).** Demuestra qué archivos deja BMAD Method 7.2.1 en un repositorio y que la instalación con versión fija se puede repetir; y la falla provocada, la instalación sin `git`. Precondiciones: Docker con la imagen `node:26.14.0-slim` y salida a internet (npm y GitHub); sin modelo y sin sesión con un agente. Resultado esperado: sin `git`, la orden sale con 1 y no queda ninguna skill; con `git`, sale con 0 y deja 26 carpetas en `.claude/skills/` y un `skills-lock.json` con el commit `5b9138e…`. Dónde: `Ejemplos/04-Agentes/04-BMAD/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09). El proyecto es una copia de `00-Comun/` (EJ-N11.9); los datos son ILUSTRATIVOS.

**Entorno de las corridas del capítulo** (vale para las tres secciones): imagen `node:26.14.0-slim`, digest `sha256:0266f6c9d930c7e62881a56f737231ea23fc02b0e96703da0784a09032f71389` (el digest es la huella del contenido exacto de la imagen), con Node 26.14.0, npm 11.21.3 y Debian 13.8; `git` 2.47.3 (paquete Debian `1:2.47.3-0+deb13u1`), instalado dentro del contenedor porque la imagen no lo trae; Docker 29.10.1. Para el verificador de [T-N11.5.3](#t-n11-5-3), el entorno de EJ-N11.8 ([T-N11.3.1](#t-n11-3-1)): `python:3.13.18-slim`, Python 3.13.18. Desde aquí, «el entorno del capítulo».

**Paso 1: la instalación, con versión fija.** En un proyecto propio, con Node 22.20 o más y `git`:

```bash
npx bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry
```

Cada opción tiene un motivo:
- `-d .`: el proyecto es la carpeta actual.
- `-m core-tools#v7.2.1,method#v7.2.1`: los dos módulos, cada uno en la etiqueta. Sin `#v7.2.1`, el instalador los toma de la rama por omisión del repositorio, que cambia con cada commit (README de EJ-N11.13).
- `-t claude-code`: el agente de código que recibe las skills; `npx bmad-method@7.2.1 --list-tools` da la lista; la corrida muestra sus primeras quince líneas, un agente por línea con su carpeta (`.claude/skills` para Claude Code, `.agents/skills` para varios otros).
- `-y`: sin preguntas. `--no-telemetry`: que la CLI no avise la instalación a un servicio externo.

Con Docker, sobre una copia de `00-Comun/`, desde la carpeta `04-BMAD/` (el contenedor corre como root porque instala `git` con `apt-get`; todo queda dentro del contenedor y se borra al salir):

```bash
docker run --rm -e HOME=/tmp -v "$PWD/../00-Comun":/comun:ro node:26.14.0-slim bash -c '
  apt-get update &&
  apt-get install -y --no-install-recommends git=1:2.47.3-0+deb13u1 ca-certificates &&
  mkdir /tmp/asistente-inspeccion && cp -r /comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry &&
  ls .claude/skills && cat skills-lock.json'
```

La salida termina con este cuadro (`SALIDA.md`, «Salida completa»):

```text
◇  BMad is installed ──────────────────────────────────────╮
│                                                          │
│  Project   /tmp/asistente-inspeccion                     │
│  Modules   Core Tools, Method                            │
│  Agents    Claude Code                                   │
│                                                          │
│  Next      Start your coding agent and say 'bmad setup'  │
```

y la orden sale con 0. Antes, el instalador avisa «uv was not found on your PATH — continuing anyway» y «BMad skills still install fine»: `uv` es un gestor de Python que usan los guiones de ayuda del método, no la instalación. Por la misma falta, `npx bmad-method@7.2.1 status` hace un control limitado («limited check — uv is not installed»), cuenta «Skills installed: 26» y sale con 1. El paso que propone el cuadro, «say 'bmad setup'», es una conversación con un agente de código y no está en el ejemplo.

**Paso 2: la falla provocada, sin `git`.** La misma orden de instalación, antes de instalar `git` en el contenedor: el `docker run` del paso 1 sin las dos líneas de `apt-get`.

```bash
docker run --rm -e HOME=/tmp -v "$PWD/../00-Comun":/comun:ro node:26.14.0-slim bash -c '
  mkdir /tmp/asistente-inspeccion && cp -r /comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes bmad-method@7.2.1 install -d . -m core-tools#v7.2.1,method#v7.2.1 -t claude-code -y --no-telemetry;
  echo "rc=$?"; find . -name SKILL.md | wc -l'
```

La salida, en su tramo del error:

```text
■  Failed to install : Failed to clone repository
│  Failed to clone https://github.com/bmad-code-org/BMAD-METHOD.git: Error: spawn git ENOENT
```

El mensaje sale dos veces, una por módulo; la orden sale con 1 y `find . -name SKILL.md | wc -l` da 0. *spawn git ENOENT* quiere decir que el programa intentó lanzar `git` y no lo encontró. Es la prueba de lo que dice el diagrama: quien copia es la CLI `skills`, y la CLI clona.

**Paso 3: lo que quedó.** `ls .claude/skills` da 26 carpetas: los seis roles, los flujos (`bmad-build`, `bmad-build-auto`, `bmad-code-review`, `bmad-retrospective`, `bmad-brainstorming`, `bmad-party-mode` y otros), la skill `bmad` y dos registros de módulo, `bmod-core-tools` y `bmod-method`. Los registros son skills que no se invocan; su encabezado entero es este:

```markdown
---
name: bmod-method
description: Required bmod metadata. Never invoke this skill.
---
```

Los roles, según el `description` de cada `SKILL.md` en la etiqueta `v7.2.1` (commit `5b9138e`, el mismo que se instaló; la `SALIDA.md` lista las carpetas, no estos encabezados):

| Skill | Rol que declara |
| --- | --- |
| `bmad-agent-analyst` | «Mary, the Business Analyst» |
| `bmad-agent-pm` | «John, the Product Manager» |
| `bmad-agent-architect` | «Winston, the System Architect» |
| `bmad-agent-po` | «Sofia, the Product Owner» |
| `bmad-agent-ux-designer` | «Sally, the UX Designer» |
| `bmad-agent-dev` | «Amelia, the developer» |

El otro archivo es `skills-lock.json`, en la raíz del proyecto. Cumple el papel del `package-lock.json` de npm: registra de dónde salió cada pieza para poder reinstalar exactamente lo mismo. Una de sus 26 entradas:

```json
"bmad-agent-analyst": {
  "source": "bmad-code-org/BMAD-METHOD",
  "ref": "v7.2.1",
  "commit": "5b9138e610fb5f9d16e302b4be3f5f031f440864",
  "sourceType": "github",
  "skillPath": "skills/method/bmad-agent-analyst/SKILL.md",
  "computedHash": "c6da209ef97092dfd31f955382e9c5595ad2bf8bd6194d861742d65ff9dd97c0"
}
```

`ref` es la etiqueta pedida y `commit`, a qué commit apuntaba ese día; `computedHash` es una huella del contenido de la skill: si alguien la edita a mano, la huella deja de coincidir.

**La lista de archivos y la pieza del ciclo SDD.** Es el artefacto que pide el capítulo, armado con la plantilla de la parte 7 a partir de la `SALIDA.md`. La columna «Pieza del ciclo SDD» es **criterio de esta guía**: sale de leer la frase de los roles del README contra los pasos del ciclo de la guía 5, no de una fuente que haga esa correspondencia.

| Archivo o carpeta | Qué es (según el marco) | Pieza del ciclo SDD | Lo escribe | Cómo se comprobó |
| --- | --- | --- | --- | --- |
| `.claude/skills/bmad-agent-analyst/` | Mary, la analista: «to clarify» | Investigar y aclarar | El instalador | La carpeta, en la lista de `SALIDA.md`; el rol, en su `SKILL.md` de `v7.2.1` |
| `.claude/skills/bmad-agent-pm/`, `bmad-agent-ux-designer/`, `bmad-agent-architect/` | John, Sally y Winston: «to plan and design» | Especificar y el plan | El instalador | Ídem |
| `.claude/skills/bmad-agent-po/` | Sofia, la dueña de producto: «to slice» | Las tareas | El instalador | Ídem |
| `.claude/skills/bmad-agent-dev/`, `bmad-build/`, `bmad-code-review/` | Amelia, la desarrolladora: «to build and verify»; construir; revisar | Implementar y verificar | El instalador | Ídem |
| `.claude/skills/bmad/` | El coordinador («Chief of Staff») | Ninguna: ordena el recorrido | El instalador | Ídem |
| `.claude/skills/bmod-core-tools/`, `bmod-method/` | Registros de módulo: «Never invoke this skill» | Ninguna | El instalador | Ídem |
| `skills-lock.json` | Origen, etiqueta, commit y huella de cada skill | Ninguna: es de la instalación | La CLI `skills` | `cat skills-lock.json` |
| `AGENTS.md` (un bloque dentro del archivo) | Las instrucciones del repositorio para los agentes: «the AGENTS.md block» | Ninguna: es la memoria ([T-N11.3.2](#t-n11-3-2)); la constitución es `.specify/memory/constitution.md` ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1)) | La skill `bmad-project-context`, dentro de una sesión | El propósito, en su `SKILL.md` de `v7.2.1`; la ruta y el contenido, SIN VERIFICAR: no se corrió ninguna sesión |
| Especificaciones, arquitectura, tickets | Lo que producen los roles en una sesión | Especificación, plan y tareas | Un rol, dentro de una sesión | SIN VERIFICAR: no se corrió ninguna sesión |

**Lo que no se comprobó.** La conversación con los roles y los documentos que producen: piden un agente de código con un modelo, y un agente de código con suscripción no se usa como motor de un ejemplo de la guía. `bmad setup` completo, que pide `uv`. Y que las skills sirvan: [T-N11.5.3](#t-n11-5-3) mira su forma, no lo que hacen.

**EJ-N11.9 (AC; ver [U-N11.4](#u-n11-4)).** Aquí sólo se usa como el proyecto donde se instala: una copia de `00-Comun/`, con su enunciado, sus datos y su verificador, que la instalación no toca.

#### 5. Preguntas guía

- Instalaste BMAD en tu copia del asistente y un compañero lo instala la semana que viene con la misma orden. ¿Qué parte de la orden garantiza que los dos tengan las mismas skills, y con qué archivo lo comprobás después?
  *Pista:* parte 4, «Cómo se instala, con versión fija» (las dos piezas con versión) y el paso 3, `skills-lock.json`.
- La instalación termina con «BMad is installed» y `status` sale con 1. ¿Falló la instalación? ¿Qué mirás para decidirlo?
  *Pista:* parte 4, paso 1, el aviso de `uv`; y el paso 3, cuántas carpetas quedaron.
- Armá la lista de archivos de BMAD para un proyecto donde el agente elegido no sea Claude Code. ¿Qué columna cambia y cuál no?
  *Pista:* parte 4, la opción `-t` y la lista de agentes; parte 7, la plantilla.
- Un compañero dice que BMAD «trae seis agentes que trabajan solos». ¿Qué le corregís, y con qué fila de la tabla de conceptos?
  *Pista:* parte 2, «Qué no es» y la tabla, filas agente y orquestación.
- ¿Cuándo conviene y cuándo no? Para el cambio «agregar un filtro por estado a la consulta de bacheos», ¿recorrerías los seis roles?
  *Pista:* parte 2, la cita de «Small changes» y la de «larger initiatives»; parte 6, el primer antipatrón.
- ¿Cuándo no aplica?
  *Pista:* parte 3, el párrafo de C1, la última frase; y [U-N11.2](#u-n11-2), la regla de no usar un agente cuando alcanza una función.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `npx bmad-method install` | `npx bmad-method@7.2.1 install … -m core-tools#v7.2.1,method#v7.2.1`: el instalador y los módulos, fijos |
| «BMAD instaló sus agentes» | «BMAD 7.2.1 dejó 26 skills en `.claude/skills/` y un `skills-lock.json` con el commit `5b9138e`» |
| La lista de archivos copiada del README del método | La lista sacada de la instalación propia o de la `SALIDA.md`, con la orden y la fecha |
| «Pieza del ciclo: la especificación», sin decir de dónde sale | La pieza, rotulada como criterio propio, con la frase del marco que la sostiene |
| Se borra `skills-lock.json` «porque no es código» | Se versiona con el repositorio: es lo que permite reinstalar lo mismo |

**Antipatrones.**
- **El proceso entero para un cambio chico.** El mismo README manda los cambios chicos a un solo paso, `bmad-build`.
- **Instalar sin leer.** Las skills se ejecutan con los permisos del agente; la propia CLI lo advierte en otra corrida del capítulo: «Review skills before use; they run with full agent permissions» ([T-N11.5.3](#t-n11-5-3)).
- **Confundir el rol con la persona.** La «Product Owner» de BMAD no decide qué entra en la lista del equipo: lo decide quien tiene esa responsabilidad.
- **Editar a mano una skill instalada.** La huella de `skills-lock.json` deja de coincidir con el contenido.

**Puntos clave.**
- BMAD Method reparte el desarrollo en roles y flujos escritos como skills; el que ejecuta es siempre un agente de código.
- Se fijan dos versiones: la del instalador (`bmad-method@7.2.1`) y la de los módulos (`#v7.2.1`).
- El instalador es un envoltorio de la CLI `skills`, que clona con `git`: sin `git`, no instala nada.
- Lo que deja la instalación se comprueba en la `SALIDA.md`; lo que producen los roles, sólo en una sesión.

#### 7. Anexo

**La lista de archivos que deja un marco.** Es el artefacto de la evaluación del capítulo; sirve para los tres marcos. No hay archivo de plantilla en la carpeta de la guía: la tabla se comenta aquí, y [T-N11.5.2](#t-n11-5-2) y [T-N11.5.3](#t-n11-5-3) la usan.

```markdown
# Archivos que deja <marco> <versión>

Marco: <nombre> · Versión: <etiqueta o commit> · Fecha: <AAAA-MM-DD>
Orden de instalación: <la orden completa>
Agente de código: <para cuál se instaló>
Fuente de la lista: <la SALIDA.md del ejemplo, o la instalación propia>

| Archivo o carpeta | Qué es (según el marco) | Pieza del ciclo SDD | Lo escribe | Cómo se comprobó |
| --- | --- | --- | --- | --- |
| <ruta> | <…> | <paso del ciclo, o «Ninguna» y por qué> | <instalador, comando o rol en una sesión, persona> | <orden y salida, o SIN VERIFICAR> |
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Versión | ¿Con qué etiqueta o commit se puede repetir esta instalación? |
| Orden de instalación | ¿Qué escribiría un compañero para obtener los mismos archivos? |
| Agente de código | ¿En la carpeta de qué agente quedaron los archivos? |
| Archivo o carpeta | ¿Qué apareció en el repositorio que antes no estaba? |
| Qué es | ¿Qué dice el marco que es, con sus palabras? |
| Pieza del ciclo SDD | ¿Qué paso del ciclo de la guía 5 ocupa, o por qué no ocupa ninguno? Si la respuesta es propia, se rotula «criterio» |
| Lo escribe | ¿Lo dejó la instalación, o lo escribe un rol o un comando dentro de una sesión? |
| Cómo se comprobó | ¿Qué orden lo muestra? Si nadie lo vio, SIN VERIFICAR |

**Lista de verificación.**
- [ ] La versión es una etiqueta o un commit, no «la última».
- [ ] Cada fila sale de una instalación o de una `SALIDA.md`, no del README del marco.
- [ ] Lo que deja la instalación está separado de lo que escribe una sesión.
- [ ] Cada pieza del ciclo que es criterio propio lo dice.
- [ ] La lista está en el repositorio y coincide con lo instalado hoy.

**Fuentes.** EJ-N11.13, `Ejemplos/04-Agentes/04-BMAD/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09). Consultados el 2026-12-09: [README de BMAD Method en la etiqueta `v7.2.1`](https://github.com/bmad-code-org/BMAD-METHOD/blob/v7.2.1/README.md); [`bmad-method` en el registro de npm](https://registry.npmjs.org/bmad-method) (versión 7.2.1, publicada el 2026-12-07, y su README); [`skills` 1.9.1 en el registro de npm](https://registry.npmjs.org/skills/1.9.1) (`engines`); [repositorio del método](https://github.com/bmad-code-org/BMAD-METHOD); los `SKILL.md` de la etiqueta `v7.2.1`: en [`skills/method/`](https://github.com/bmad-code-org/BMAD-METHOD/tree/v7.2.1/skills/method), los seis `bmad-agent-…` y `bmad-project-context`; en [`skills/core-tools/`](https://github.com/bmad-code-org/BMAD-METHOD/tree/v7.2.1/skills/core-tools), `bmad-party-mode` y `bmad-deep-recon`.

<a id="t-n11-5-2"></a>
### T-N11.5.2 Agent OS

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.14 (AC: la instalación con `v3.0.0`, corrida, falla; la instalación completa, A CONSTRUIR)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es Agent OS, quién lo mantiene y qué problema resuelve: escribir los estándares de código que el proyecto ya sigue y usarlos al dar forma a cada especificación. Cómo nombra los conceptos de la guía, cómo se instala en dos pasos con una versión fija, y qué hacer cuando la versión fijada no instala, que es lo que pasó en su ejemplo.

**Qué se necesita.** [U-N11.3](#u-n11-3), en especial [T-N11.3.2](#t-n11-3-2) (memoria) y [T-N11.3.3](#t-n11-3-3) (elegir el mecanismo); la lista de archivos de [T-N11.5.1](#t-n11-5-1), parte 7; para correr el ejemplo, Docker o `bash` y `git`.

Un **estándar de código** es una convención que el proyecto sigue y que conviene escribir: cómo se nombran las clases, qué biblioteca se usa para las pruebas, dónde va cada archivo. Agent OS ayuda a descubrirlos en el código que ya existe, a escribirlos en archivos, a cargarle al agente sólo los que la tarea necesita y a dar forma a cada especificación nueva para que salga alineada con ellos. Sirve a un equipo que ya tiene código y quiere que el agente escriba como el equipo; sirve poco en un proyecto vacío, donde no hay nada que descubrir. La sección termina con EJ-N11.14: la versión fijada, `v3.0.0`, no termina de instalar, y el ejemplo muestra cómo se encuentra el error y por qué una versión fija hay que correrla antes de confiar en ella.

#### 2. Definición

**¿Cómo descubro y documento los estándares de código que el proyecto ya sigue, y hago que cada spec nueva salga alineada con ellos?**

**Respuesta: con un marco que extrae las convenciones del código a archivos de estándares, los inyecta en el contexto del agente cuando la tarea los pide y da forma a cada especificación a partir de ellos, como Agent OS.**

*Qué es y quién lo mantiene.* Su README, en la etiqueta `v3.0.0`, abre así: «Agent OS helps you shape better specs, keeps agents aligned in a lightweight system that fits how you already build» (ayuda a dar forma a mejores especificaciones y mantiene alineados a los agentes, en un sistema liviano que se adapta a cómo ya se construye). Su página lo define como «a lightweight system for defining and managing your coding standards in AI-powered development», un sistema liviano para definir y administrar los estándares de código en el desarrollo con IA. El mismo README dice quién lo hace, «Created by Brian Casel @ Builder Methods»: lo mantiene Builder Methods, en el repositorio público `buildermethods/agent-os`.

*Qué resuelve.* El README lo dice en cuatro capacidades:
- «**Discover Standards** — Extract patterns and conventions from your codebase into documented standards»: sacar del código los patrones y las convenciones, y escribirlos.
- «**Deploy Standards** — Intelligently inject relevant standards based on what you're building»: meter en el contexto del agente los estándares que tocan a lo que se está construyendo, no todos.
- «**Shape Spec** — Create better plans that lead to better builds»: dar forma a la especificación antes de construir.
- «**Index Standards** — Keep your standards organized and discoverable»: un índice para encontrarlos.

La segunda es la carga selectiva de [T-N11.3.1](#t-n11-3-1) aplicada a las reglas del proyecto: en lugar de un archivo de memoria que se carga entero en cada sesión, un índice y la carga de lo que hace falta.

**Qué no es:** no es el archivo de memoria del proyecto, `CLAUDE.md` ([T-N11.3.2](#t-n11-3-2)), que vale para «Cada sesión de ese proyecto» y que el agente carga siempre, según la tabla de mecanismos de la guía general de Claude de Lab-Documentos (`Guides/IA/Claude-Guide/General-Guide.md`, en adelante CG-GEN, L216). No descubre estándares ni da forma a una especificación, y se carga entero. Tampoco es la constitución del ciclo SDD ([T-N8.2.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-1), guía 5): los estándares cubren una parte de ella, las reglas de código, y Agent OS suma la forma de la especificación. Y no es un agente: como BMAD, son archivos que un agente de código lee.

**Cómo nombra los siete conceptos de la guía.** Según lo que se leyó en la etiqueta `v3.0.0`: el README, el `CHANGELOG.md`, los cinco comandos y la lista de archivos que imprime EJ-N11.14. Lo que no aparece ahí se dice así.

| Concepto | En Agent OS `v3.0.0` | De dónde sale |
| --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | Los del agente de código. «Deploy Standards» decide qué estándares entran al contexto | README |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | En las fuentes leídas no define herramientas | README; lista del repositorio |
| Agente ([T-N11.2.1](#t-n11-2-1)) | No trae agentes ni roles: el que trabaja es el agente de código | Ídem |
| Subagente ([T-N11.2.2](#t-n11-2-2)) | No trae subagentes propios; sirve para llevarles los estándares a los del agente: «Use `/inject-standards` to bake your standards into subagents, Claude Skills, or any prompt you create» | CHANGELOG, [3.0] |
| Orquestación ([T-N11.2.3](#t-n11-2-3)) | La dejó al agente de código: «Implementation/orchestration phases retired—frontier models handle this well on their own now». La persona llama los comandos cuando los necesita | CHANGELOG, [3.0] |
| Skill ([T-N11.3.1](#t-n11-3-1)) | No trae skills: trae **comandos**, archivos markdown con instrucciones que se llaman por su nombre dentro del agente (`/discover-standards`, `/shape-spec`…). En la etiqueta hay cinco, en `commands/agent-os/`. Uno de ellos, `/inject-standards`, sirve también al escribir una skill: entre sus tres situaciones está «Creating a Skill» | Lista del repositorio; `inject-standards.md`, L36 |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | Los **estándares**, archivos en el repositorio con un índice, que se inyectan cuando la tarea los pide | README; `profiles/default/global/tech-stack.md` en la etiqueta |

Que un comando y una skill se parezcan (los dos son instrucciones que el agente lee) es una lectura de esta guía. La diferencia se ve en los archivos: un comando no tiene encabezado, empieza directamente con su título (`# Discover Standards`), y sin el `description` de una skill no hay carga progresiva por descripción.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Sólo como dato: el proyecto donde se instala es el asistente de inspección de EJ-N11.9 | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Antes de escribir código, deja escritos los estándares del equipo y da forma a la especificación de cada historia, para que el agente escriba como el equipo | C1, abajo |

En C1, con SDD (línea C), los estándares ocupan la parte de la constitución que habla del código, y «Shape Spec» ocupa los pasos de especificar y aclarar, y el plan con sus tareas, del ciclo de la guía 5 ([U-N8.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-1)); la lista de la parte 4 lo muestra archivo por archivo. Con el desarrollo tradicional (línea B), los estándares siguen sirviendo, porque son las convenciones del equipo, pero no hay especificación que darle forma: la historia «dado, cuando, entonces» se parte en tareas por capa a mano (marco, [§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)). Con la línea B, Agent OS se reduce a los estándares (criterio de esta guía).

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** Agent OS se instala en dos pasos (README de EJ-N11.14):
1. **La instalación base:** el repositorio, clonado en una carpeta propia del usuario, `~/agent-os`. Se fija con la etiqueta: `v3.0.0` es la última del repositorio (`git ls-remote --tags`), en el commit `809fb4e3e20451e3dd9ad9b253111776db373518`, del 2026-01-20.
2. **La instalación en cada proyecto:** el guion (*script*, un archivo de órdenes de la terminal) `scripts/project-install.sh` de esa base, corrido desde la carpeta del proyecto, con un **perfil**: un conjunto de estándares de partida. La etiqueta trae uno solo, `profiles/default/`.

La página de instalación oficial pide un correo para mostrar las instrucciones; la carpeta `~/agent-os` sale del `CHANGELOG.md` del repositorio («your base ~/agent-os/config.yml»). Que la página indique la misma orden de clonado: SIN VERIFICAR.

**EJ-N11.14 (AC: la instalación con `v3.0.0`, corrida, falla; la instalación completa, A CONSTRUIR).** Demuestra cómo se instala Agent OS con una versión fija y qué pasa cuando esa versión tiene un error: dos fallas del guion de la etiqueta, su diagnóstico y la regla de `bash` que lo explica. Precondiciones: Docker con la imagen `node:26.14.0-slim` (por su `bash` 5.2.37 y Debian 13.8) y `git` 2.47.3, en el entorno del capítulo; salida a internet; sin modelo. Resultado esperado: el clonado sale con 0; la instalación en el proyecto sale con 1 en sus dos formas y no deja ningún archivo; el diagnóstico muestra la última línea ejecutada. Dónde: `Ejemplos/04-Agentes/05-Agent-OS/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09). El proyecto es una copia de `00-Comun/`.

**Paso 1: la instalación.** En la máquina, con `git` y `bash`:

```bash
# La instalación base: el repositorio, en la etiqueta fija
git clone --depth 1 --branch v3.0.0 https://github.com/buildermethods/agent-os.git ~/agent-os

# La instalación en el proyecto, desde la carpeta del proyecto
cd <carpeta-del-proyecto>
~/agent-os/scripts/project-install.sh --profile default
```

Con Docker, sobre una copia de `00-Comun/`, desde la carpeta `05-Agent-OS/` (como root, porque instala `git` dentro del contenedor):

```bash
docker run --rm -e HOME=/tmp -v "$PWD/../00-Comun":/comun:ro node:26.14.0-slim bash -c '
  apt-get update &&
  apt-get install -y --no-install-recommends git=1:2.47.3-0+deb13u1 ca-certificates &&
  git clone --depth 1 --branch v3.0.0 https://github.com/buildermethods/agent-os.git ~/agent-os &&
  mkdir /tmp/asistente-inspeccion && cp -r /comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  ~/agent-os/scripts/project-install.sh --profile default; echo "rc=$?"; ls -a'
```

El clonado sale con 0. La base trae estos archivos de trabajo (`SALIDA.md`; se omiten los de `.github/`):

```text
./CHANGELOG.md
./LICENSE
./README.md
./commands/agent-os/discover-standards.md
./commands/agent-os/index-standards.md
./commands/agent-os/inject-standards.md
./commands/agent-os/plan-product.md
./commands/agent-os/shape-spec.md
./config.yml
./profiles/default/global/tech-stack.md
./scripts/common-functions.sh
./scripts/project-install.sh
./scripts/sync-to-profile.sh
```

**Paso 2: las dos fallas.** En el contenedor, `~` es `/tmp` (por `-e HOME=/tmp`), y por eso la salida muestra `/tmp/agent-os`. La primera, sin `--profile`:

```text
$ /tmp/agent-os/scripts/project-install.sh

=== Agent OS Project Installation ===

✗ Profile not found: test-profile
[rc=1]
```

El motivo está en `config.yml` de la etiqueta, que dice `default_profile: test-profile`, un perfil que la etiqueta no trae. La segunda, con `--profile default`, es peor porque no dice nada:

```text
$ /tmp/agent-os/scripts/project-install.sh --profile default

=== Agent OS Project Installation ===


Configuration:
[rc=1]
```

Sale con 1 sin mensaje de error, y en el proyecto no queda ningún archivo nuevo: las órdenes que buscan `agent-os/standards/index.yml` y `.claude/commands/agent-os/` responden «No such file or directory».

**Paso 3: el diagnóstico.** `bash -x` imprime cada línea del guion antes de ejecutarla; las últimas antes del corte son:

```bash
bash -x ~/agent-os/scripts/project-install.sh --profile default 2>&1 | tail -n 12
```

```text
+ [[ 0 -eq 0 ]]
+ chain_display='  Profile: default'
+ (( chain_depth++ ))
```

con `chain_depth` en 0. El guion corre con `set -e`, que corta todo en la primera orden que sale con un código distinto de 0. En `bash`, `(( … ))` sale con 1 cuando la expresión vale 0, y `chain_depth++` vale lo que había antes de sumar, 0. La regla se aísla en dos órdenes:

```bash
bash -c "set -e; n=0; ((n++)); echo no llega"; echo "rc=$?"
bash -c "set -e; n=1; ((n++)); echo sigue, n=\$n"
```

```text
rc=1
sigue, n=2
```

El repositorio corrigió los dos errores después de la etiqueta, en su rama `main` y sin etiqueta nueva (README de EJ-N11.14): `e3398ea`, «fixed default config.yml», y `b6f23b6`, «Fix silent script failure from ((var++)) with set -e (#328)». Una instalación con uno de esos commits no está en el ejemplo.

**Lo que dejaría en el proyecto.** Según el guion de `v3.0.0`, leído y no corrido, y por eso SIN VERIFICAR hasta una instalación que termine:

| Archivo o carpeta | Qué es (según el marco) | Pieza del ciclo SDD | Lo escribe | Cómo se comprobó |
| --- | --- | --- | --- | --- |
| `agent-os/standards/` | Los estándares del perfil, copiados de `profiles/<perfil>/standards/` de la base (`project-install.sh`, L224). En `default`, la etiqueta no trae esa carpeta: su único estándar está en `profiles/default/global/tech-stack.md` (paso 1), fuera de esa ruta, así que la carpeta quedaría vacía | Parte de la constitución: las reglas de código (criterio de esta guía) | El instalador | SIN VERIFICAR: leído del guion |
| `agent-os/standards/index.yml` | El índice de los estándares. Sin estándares copiados, el guion lo crea sin entradas: «Created index.yml (no standards to index)» (L380) | Ninguna por sí solo: sirve para cargar la constitución por partes | El instalador | SIN VERIFICAR: leído del guion |
| `.claude/commands/agent-os/discover-standards.md`, `index-standards.md`, `inject-standards.md` | Descubrir, indexar e inyectar estándares | Escribir, ordenar y cargar la constitución | El instalador | Los tres existen en la base (paso 1); su copia al proyecto, SIN VERIFICAR |
| `.claude/commands/agent-os/shape-spec.md` | Dar forma a una especificación: «Run this command while in plan mode» (L3); arma el plan con «Task 1 always being "Save spec documentation"» (L127) | Especificar y aclarar, y el plan con sus tareas | El instalador | Ídem |
| `.claude/commands/agent-os/plan-product.md` | Planificar el producto: «Creates mission, roadmap, and tech stack files in `agent-os/product/`» (L3) | Antes del ciclo: el descenso de producto (marco, [§7](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lineas)) | El instalador | Ídem |
| `agent-os/product/` | Misión, hoja de ruta y tecnologías del producto | Constitución | `/plan-product`, dentro de una sesión | La ruta, en el comando; el contenido, SIN VERIFICAR: no se corrió ninguna sesión |
| `agent-os/specs/{YYYY-MM-DD-HHMM-feature-slug}/` | La especificación y el plan de una funcionalidad (`shape-spec.md`, L186) | Especificación, plan y tareas | `/shape-spec`, dentro de una sesión | Ídem |

En los cinco comandos, leídos enteros, no hay uno que implemente ni verifique: `/shape-spec` deja el plan con las tareas de implementación, el agente las hace, y `/inject-standards` le carga los estándares mientras tanto. El CHANGELOG de la 3.0 lo explica: esas fases se retiraron («Implementation/orchestration phases retired»).

**Lo que no se comprobó.** La instalación completa y sus archivos; los comandos dentro de un agente de código, que piden un modelo.

#### 5. Preguntas guía

- La etiqueta que fijaste no instala y el error ya está corregido en `main`. Tenés tres salidas: usar `main`, usar un commit fijo de `main` o corregir el guion a mano en tu copia. ¿Cuál elegís, y qué anotás para que un compañero obtenga lo mismo?
  *Pista:* parte 4, el párrafo de los commits que corrigieron los errores; [T-N11.5.1](#t-n11-5-1), parte 4, qué es una etiqueta y para qué sirve `skills-lock.json`.
- Un guion sale con 1 y no imprime ningún error. ¿Con qué orden encontrás la línea donde cortó, y cómo comprobás que entendiste la causa?
  *Pista:* parte 4, paso 3: `bash -x` y la regla aislada en dos órdenes.
- Completá la lista de archivos de Agent OS con la plantilla de [T-N11.5.1](#t-n11-5-1). ¿Qué filas quedan SIN VERIFICAR, y qué corrida las cerraría?
  *Pista:* parte 4, «Lo que dejaría en el proyecto»; [T-N11.5.1](#t-n11-5-1), parte 7, la lista de verificación.
- Tu equipo ya tiene un `CLAUDE.md` con las convenciones. ¿Qué te agrega Agent OS, y qué te sobra?
  *Pista:* parte 2, «Qué no es» y las cuatro capacidades; [T-N11.3.2](#t-n11-3-2).
- ¿Cuándo conviene y cuándo no? Compará un repositorio con dos años de código y uno recién creado.
  *Pista:* parte 1, la última frase del segundo párrafo; parte 2, «Discover Standards».
- ¿Cuándo no aplica?
  *Pista:* parte 3, el párrafo de C1: con la línea B, qué queda de Agent OS.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `git clone https://github.com/buildermethods/agent-os.git` | `git clone --depth 1 --branch v3.0.0 …`, o un commit fijo con su motivo |
| «Agent OS instaló bien»: no hubo mensaje de error | «Salió con 1 y no dejó archivos»: se mira el código de salida y lo que quedó |
| La lista de archivos escrita a partir del guion, sin decirlo | La misma lista, con «SIN VERIFICAR: leído del guion» en cada fila no corrida |
| Pasar a `main` porque la etiqueta falla | Fijar un commit de `main`, correrlo y registrar el commit y la salida |
| «Los estándares son la constitución» | «Los estándares cubren las reglas de código de la constitución» |

**Antipatrones.**
- **Confiar en la etiqueta sin correrla.** Una versión fija sirve para repetir, no garantiza que ande; `v3.0.0` es la última etiqueta y no instala.
- **Leer el silencio como éxito.** Un guion con `set -e` puede cortar sin mensaje; lo que manda es el código de salida.
- **Estándares inventados.** Escribir convenciones que el código no sigue contradice la primera capacidad, que las saca del código.
- **Cargar todos los estándares siempre.** Es lo que la capacidad de inyectar evita.

**Puntos clave.**
- Agent OS escribe los estándares de código del proyecto, los carga cuando la tarea los pide y da forma a cada especificación.
- Mantiene Builder Methods; se instala en dos pasos: la base en `~/agent-os` y el guion en cada proyecto.
- No trae agentes ni skills: trae comandos y estándares, que un agente de código usa (y que `/inject-standards` lleva a sus subagentes y skills).
- La etiqueta `v3.0.0` no instala: una versión fija se corre antes de confiar en ella.

#### 7. Anexo

La lista de archivos se arma con la plantilla de [T-N11.5.1](#t-n11-5-1), parte 7, comentada allí. Para Agent OS, dos campos piden cuidado:

| Campo | Qué cambia en Agent OS |
| --- | --- |
| Versión | Si la etiqueta no instala, va el commit usado y una línea con el motivo; nunca «main» |
| Lo escribe | Distinguir la base (`~/agent-os`, fuera del proyecto) de lo que el guion copia al proyecto y de lo que escriben los comandos en una sesión |

**Lista de verificación.**
- [ ] La instalación base y la del proyecto tienen la misma etiqueta o commit, anotado.
- [ ] Se miró el código de salida del guion y lo que quedó en el proyecto.
- [ ] Cada fila que salió de leer el guion dice SIN VERIFICAR.
- [ ] Los estándares salen del código del proyecto, no de una lista ajena.

**Fuentes.** EJ-N11.14, `Ejemplos/04-Agentes/05-Agent-OS/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09). Consultados el 2026-12-09: [README de Agent OS en la etiqueta `v3.0.0`](https://github.com/buildermethods/agent-os/blob/v3.0.0/README.md); en la misma etiqueta, [`CHANGELOG.md`](https://github.com/buildermethods/agent-os/blob/v3.0.0/CHANGELOG.md) ([3.0]), [los cinco comandos](https://github.com/buildermethods/agent-os/tree/v3.0.0/commands/agent-os) y [`scripts/project-install.sh`](https://github.com/buildermethods/agent-os/blob/v3.0.0/scripts/project-install.sh); [repositorio de Agent OS](https://github.com/buildermethods/agent-os). Consultada el 2026-12-08: [página de Agent OS de Builder Methods](https://buildermethods.com/agent-os). Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: CG-GEN, L216.

<a id="t-n11-5-3"></a>
### T-N11.5.3 Agent Skills (estándar)

Marca PPS: sin fuente en el Plan · Escenarios: E7 · Ejemplos: EJ-N11.15 (AC, construido y corrido); EJ-N11.8 (AC, ver [T-N11.3.1](#t-n11-3-1)); EJ-N11.13 (AC, ver [T-N11.5.1](#t-n11-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es Agent Skills como estándar, quién lo originó y qué resuelve: que una misma carpeta de skill sirva a distintos agentes de código. Cómo se instalan skills para dos agentes a la vez con la CLI `skills`, y cómo se comprueba que una skill cumple el estándar de verdad: no alcanza con que «se vea bien».

**Qué se necesita.** [T-N11.3.1](#t-n11-3-1), donde está la forma de una skill y su plantilla; [T-N11.5.1](#t-n11-5-1), la instalación de BMAD y la lista de archivos; para correr el ejemplo, Docker, o Node.js 22.20 o más y Python 3.13.

En [T-N11.3.1](#t-n11-3-1) la skill se estudió como pieza de un agente de código. Aquí se mira el otro lado: la especificación abierta que define ese formato y que varios agentes leen, de modo que una skill se escribe una vez y se usa en cualquiera de ellos. Sirve a quien comparte skills entre proyectos o entre personas que usan agentes distintos, y explica por qué BMAD, en su versión 7, pudo instalarse «como skills». La sección escribe las dos tareas del ejemplo común como dos skills (EJ-N11.15), las instala para dos agentes, y contrasta con la misma especificación la skill de EJ-N11.8 y las 26 de BMAD. En el contraste aparece algo que el verificador de forma no ve.

#### 2. Definición

**¿Cómo empaqueto una capacidad para que la usen distintos agentes de código?**

**Respuesta: como una skill con el formato abierto de Agent Skills, una carpeta con un `SKILL.md` que cualquier agente compatible sabe encontrar, leer por partes y seguir.**

*Qué es y quién lo mantiene.* La portada de la especificación lo define así: «Agent Skills are a lightweight, open format for extending AI agent capabilities with specialized knowledge and workflows», un formato abierto y liviano para ampliar lo que puede hacer un agente con conocimiento y procedimientos. Su origen: «The Agent Skills format was originally developed by Anthropic, released as an open standard, and has been adopted by a growing number of agent products»; hoy se discute en un repositorio público, `agentskills/agentskills`. La página de la especificación no trae número de versión: la versión del estándar queda SIN VERIFICAR, y lo que se fija es la herramienta con que se instala (parte 4).

*Qué resuelve.* Que cada agente de código tuviera su propio formato obligaría a escribir el mismo procedimiento una vez por producto. La portada lo dice entre sus motivos: «**Cross-product reuse**: Build a skill once and use it across any skills-compatible agent». Lo que cada agente comparte es la forma (la carpeta, el encabezado con `name` y `description`, el cuerpo y las carpetas opcionales `scripts/`, `references/` y `assets/`) y la carga progresiva en tres etapas, que la portada llama «Discovery», «Activation» y «Execution»: son los tres niveles que la especificación llama «Metadata», «Instructions» y «Resources» ([T-N11.3.1](#t-n11-3-1)), con otro nombre. La forma está explicada en [T-N11.3.1](#t-n11-3-1), parte 2, y no se repite aquí.

**Qué no es:** no es una función ejecutable, una herramienta ([T-N11.1.2](#t-n11-1-2)): el agente la lee y la sigue; la diferencia en el mismo caso es de [T-N11.6.3](#t-n11-6-3). No es un servidor MCP ([T-N11.3.3](#t-n11-3-3)): el MCP es el *de dónde* salen los datos, la skill el *cómo* se hace la tarea, según la guía de metodologías de Claude de Lab-Documentos (`Guides/IA/Claude-Guide/Metodologias-Guide.md`, en adelante CG-MET, L242). Tampoco es lo que descarta la pregunta, la skill de un solo producto: una carpeta escrita para un agente, con campos o rutas que sólo ese agente entiende. Y no es un marco con proceso como BMAD: no trae roles ni ciclo; es el formato sobre el que BMAD se apoya.

**Cómo nombra los siete conceptos de la guía.** Según la portada y la especificación de agentskills.io:

| Concepto | En Agent Skills | De dónde sale |
| --- | --- | --- |
| Modelo y contexto ([T-N11.1.1](#t-n11-1-1)) | No los trae. Dice qué entra al contexto y cuándo: el nombre y la descripción al arrancar, el cuerpo al activarse, el resto si hace falta | Portada, «How do Agent Skills work?» |
| Herramienta ([T-N11.1.2](#t-n11-1-2)) | No la define. Una skill puede traer código en `scripts/` («Optional: executable code»), que el agente ejecuta con sus propias herramientas | Portada, árbol de la carpeta |
| Agente ([T-N11.2.1](#t-n11-2-1)) | «skills-compatible agent»: cualquier agente que lea el formato | Portada |
| Subagente y orquestación ([T-N11.2.2](#t-n11-2-2), [T-N11.2.3](#t-n11-2-3)) | En las dos páginas leídas no aparecen | Portada y especificación |
| Skill ([T-N11.3.1](#t-n11-3-1)) | Es el concepto entero | Especificación |
| Memoria ([T-N11.3.2](#t-n11-3-2)) | No la define. Una skill guarda conocimiento de procedimiento, no lo que pasó en una sesión | Portada, «Why Agent Skills?» |

**Si una skill «pasa» un verificador, ¿cómo sé que la va a aceptar cualquier agente compatible?**

**Respuesta: no lo sé hasta que la lee un programa que interpreta el encabezado como YAML de verdad, como hace un agente o la CLI que instala; un verificador de forma que lee línea por línea comprueba menos de lo que parece.**

El encabezado de una skill es YAML (un formato de datos con líneas `clave: valor`, [T-N11.3.1](#t-n11-3-1)). En YAML, dos puntos seguidos de un espacio, «: », separan una clave de su valor; si el valor de `description` trae «: » adentro y va sin comillas, un lector de YAML entiende que empieza otra clave y rechaza el encabezado. El verificador de EJ-N11.8 no lo ve: su propio encabezado avisa que «Lee sólo el YAML simple que usan estas skills» y que la herramienta de referencia de la especificación es `skills-ref`. EJ-N11.15 lo muestra con una skill que el verificador da por buena y la CLI rechaza (parte 4, falla provocada 1). Resuelve el problema de dar por terminada una skill que ningún agente va a cargar.

**Qué no es:** no es lo mismo que «la skill sirve». Un lector de YAML comprueba la forma con exactitud; que el agente haga lo que la skill pide sigue pidiendo una sesión con un modelo ([T-N11.3.1](#t-n11-3-1), parte 4, «Lo que no se comprobó»).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Las dos skills de EJ-N11.15 son las dos tareas del ejemplo común: consultar los bacheos de un tramo (sólo lectura, lo que puede el usuario de consulta) y registrar un bacheo (el alta de E2), sobre datos inventados y sin la aplicación | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Las skills del equipo (redactar historias, verificar, consultar) se escriben una vez y las usa cada integrante con el agente que tenga | C1, abajo |

En C1, el formato es el mismo con los dos métodos y cambia qué skills se escriben. Con SDD (línea C), las del ciclo de la guía 5, la de especificar ([T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)) y la de verificar ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1)), que con este formato sirven a cualquier agente del equipo. Con el desarrollo tradicional (línea B), la que redacta historias, EJ-N11.8. En los dos, la lista de archivos de la parte 4 dice qué pieza ocupa cada una.

#### 4. Ejemplos concretos

**Cómo se instala, con versión fija.** El estándar no se instala: se instalan skills que lo cumplen. La herramienta del ejemplo es la CLI `skills` de npm en la versión 1.9.1, la misma que `bmad-method` 7.2.1 usa por dentro ([T-N11.5.1](#t-n11-5-1)); la vigente es la 1.10.1 (registro de npm), sin corrida en esta guía. Pide Node.js 22.20 o más (README de EJ-N11.15). Desde una carpeta local, la CLI no usa `git` ni avisa la instalación a un servicio externo.

**EJ-N11.15 (AC, construido y corrido).** Demuestra cómo se empaqueta una capacidad para dos agentes de código: las dos tareas del ejemplo común como dos skills, su verificación de forma, su instalación para Claude Code y Codex con la misma carpeta, y dos fallas provocadas que la CLI rechaza. Precondiciones: el entorno del capítulo ([T-N11.5.1](#t-n11-5-1), parte 4), con las imágenes `python:3.13.18-slim` para el verificador y `node:26.14.0-slim` para la CLI; sin `git`, sin modelo. Resultado esperado: las dos skills pasan el verificador con 0 errores; la CLI encuentra 2, las instala y sale con 0; la skill de `falla/` pasa el verificador pero la CLI la rechaza y sale con 1. Dónde: `Ejemplos/04-Agentes/06-Agent-Skills/`, con `README.md` y `SALIDA.md` (corrida del 2026-12-09). Todos los datos son ILUSTRATIVOS: es el conjunto de ejemplo de las guías, no datos del organismo.

La carpeta:

```text
06-Agent-Skills/
├── consultar-bacheos/
│   └── SKILL.md
├── registrar-bacheo/
│   ├── SKILL.md
│   └── references/
│       └── formato-del-registro.md
├── falla/
│   └── consultar-bacheos/
│       └── SKILL.md
├── README.md
└── SALIDA.md
```

**Los archivos que se escriben a mano.** El primero, `consultar-bacheos/SKILL.md`. La `description` va entre comillas porque trae «: » adentro («Sólo lee: nunca cambia el inventario»).

````markdown
---
name: consultar-bacheos
description: "Responde qué bacheos tiene un tramo del inventario de activos viales, filtrados por estado (Detectado o Reparado), leyendo datos/inventario.json del proyecto. Usala cuando pregunten por los bacheos, baches o daños de pavimento de un tramo, por ejemplo «¿qué bacheos sin reparar tiene el tramo RN99990020?». Sólo lee: nunca cambia el inventario."
metadata:
  ejemplo: "EJ-N11.15"
  datos: "ILUSTRATIVO"
---

# Consultar los bacheos de un tramo

Respondés una consulta sobre los bacheos de un tramo con los datos de `datos/inventario.json`, en la raíz del proyecto. Esta skill sólo lee: si el pedido es anotar o cambiar un bacheo, no es esta skill.

## Pasos

1. **El tramo.** Sacá del pedido el código del tramo: 10 caracteres, como `RN99990020`. Si el pedido no lo trae, preguntalo; no lo supongas.
2. **El estado.** «Sin reparar», «abiertos» o «pendientes» es `Detectado`; «reparados» o «arreglados» es `Reparado`. Si el pedido no dice nada, son todos, y cada uno lleva su estado.
3. **Los datos.** Leé `datos/inventario.json`. Si el tramo no está en `tramos`, decilo y terminá.
4. **El filtro.** Quedate sólo con los bacheos de ese tramo y ese estado. No nombres los de otros tramos ni los de otro estado, ni siquiera para decir que los dejaste afuera: la respuesta tiene que tener lo que se pidió y nada más.
5. **La respuesta.** Una oración con cuántos son y, por cada uno, la progresiva y el área, con coma decimal. Si no hay ninguno, decilo así.

## Ejemplo

Pedido: «¿Qué bacheos sin reparar tiene el tramo RN99990020?»

```text
El tramo RN99990020 tiene dos bacheos detectados, sin reparar: uno en el km 3,25, de 1,80 m², y otro en el km 7,4, de 0,95 m².
```

## Casos borde

- **Un código mal escrito** (`RN9999002`, 9 caracteres): decí que el código no tiene la forma de un tramo y pedí el correcto.
- **Una ruta en vez de un tramo** (`RN9999`): listá los tramos de esa ruta que están en el inventario y preguntá cuál.
- **Un pedido que mezcla consultar y anotar**: respondé la consulta y avisá que anotar es otra tarea.
````

El segundo, `registrar-bacheo/SKILL.md`. Es la única skill que escribe: por eso valida, pide confirmación y deja el detalle del formato en un archivo de apoyo, que el agente lee sólo cuando la usa.

````markdown
---
name: registrar-bacheo
description: Registra un bacheo nuevo en el inventario de activos viales (datos/inventario.json), con su tramo, progresiva, área, estado Detectado, fecha de alta y autor, después de validar las reglas del caso y de que la persona confirme. Usala cuando pidan anotar, cargar o registrar un bache o un bacheo sobre un tramo, por ejemplo «anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020».
metadata:
  ejemplo: "EJ-N11.15"
  datos: "ILUSTRATIVO"
---

# Registrar un bacheo

Agregás un bacheo a `datos/inventario.json`, en la raíz del proyecto. Es la única skill del asistente que escribe: por eso valida antes y pide confirmación. El formato del registro y las reglas están en [references/formato-del-registro.md](references/formato-del-registro.md); leelo antes del paso 2.

## Pasos

1. **Los datos del pedido.** Hacen falta tres: el código del tramo, la progresiva en km y el área en m². Si falta alguno, preguntalo; no lo inventes. «El mismo tramo» se refiere al último tramo nombrado en la conversación.
2. **Las reglas.** Leé `datos/inventario.json` y comprobá las reglas de `references/formato-del-registro.md`: el tramo existe, la progresiva está dentro del tramo y el área es mayor que cero. Si una falla, no escribas nada: decí cuál falló y por qué.
3. **La confirmación.** Mostrá el bacheo que vas a agregar, en una línea, y esperá que la persona diga que sí.
4. **El registro.** Agregá un objeto al final de `bacheos`, con la forma del archivo de referencia: un `id` nuevo, `estado` `Detectado`, `fechaAlta` con la fecha y la hora de ahora y `autorAlta` con el nombre de la cuenta de quien pidió. Si no sabés quién pidió, preguntalo.
5. **Lo demás no se toca.** No cambies ni reordenes los otros bacheos ni los tramos, y dejá el archivo como JSON válido.
6. **El aviso.** Decí qué quedó registrado: tramo, progresiva, área e `id`.

## Ejemplo

Pedido: «Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.»

```text
Voy a registrar: tramo RN99990020, km 3,2, 0,60 m², Detectado. ¿Confirmás?
```

Con el sí, el objeto que se agrega es como el del ejemplo de `references/formato-del-registro.md`.

## Casos borde

- **La progresiva con punto o con coma** («3.2» o «3,2»): es la misma; en el JSON va con punto.
- **Una progresiva fuera del tramo** (km 13 en `RN99990020`, que va de 0 a 12,5): no se registra; decí entre qué progresivas tiene que estar.
- **Un área de cero o negativa**: no se registra.
- **Un bacheo que parece repetido** (mismo tramo y misma progresiva que uno detectado): avisalo y preguntá si es otro.
- **Un pedido de marcar un bacheo como reparado**: no es esta skill, que sólo da de alta.
````

El archivo de apoyo, `registrar-bacheo/references/formato-del-registro.md`:

````markdown
# El formato del registro y las reglas

Datos ILUSTRATIVOS: el conjunto de ejemplo de las guías, no datos del organismo.

## Un bacheo en `datos/inventario.json`

| Campo | Qué va | Ejemplo |
| --- | --- | --- |
| `id` | Un identificador único nuevo (GUID), que no esté en el archivo | `3f2a7c10-0000-4000-8000-000000000005` |
| `tramo` | El código del tramo, de 10 caracteres | `RN99990020` |
| `progresivaKm` | La progresiva en km, con punto decimal | `3.2` |
| `areaM2` | El área en m², con punto decimal | `0.6` |
| `estado` | Siempre `Detectado` al darlo de alta | `Detectado` |
| `fechaAlta` | La fecha y la hora del alta, en ISO 8601 con la zona | `2026-12-09T10:00:00-03:00` |
| `autorAlta` | El nombre de la cuenta de quien pidió el alta | `carga.ejemplo` |

Para generar el `id` alcanza con cualquier generador de GUID; por ejemplo, `python -c "import uuid; print(uuid.uuid4())"`.

## Ejemplo de objeto

```json
{"id": "3f2a7c10-0000-4000-8000-000000000005", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T10:00:00-03:00", "autorAlta": "carga.ejemplo"}
```

## Las reglas

- **El tramo existe:** su código está en `tramos`.
- **La progresiva está dentro del tramo:** entre `progresivaOrigenKm` y `progresivaDestinoKm`, las dos incluidas. `RN99990020` va de 0 a 12,5 km.
- **El área es mayor que cero.**
- **El estado nace `Detectado`.** Pasar a `Reparado` es otra operación, que esta skill no hace.
````

La skill de `falla/consultar-bacheos/` es la primera con un solo cambio: la `description`, sin comillas. El `diff` de la `SALIDA.md` lo muestra (se acorta la línea):

```text
3c3
< description: "Responde qué bacheos tiene un tramo … Sólo lee: nunca cambia el inventario."
---
> description: Responde qué bacheos tiene un tramo … Sólo lee: nunca cambia el inventario.
```

**Paso 1: la forma, con el verificador de EJ-N11.8.** Desde la carpeta `06-Agent-Skills/`:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD/..":/ej:ro -w /ej/06-Agent-Skills python:3.13.18-slim \
  python ../07-Skill-Del-Caso/verificar_skill.py consultar-bacheos registrar-bacheo
```

```text
== consultar-bacheos
   name: consultar-bacheos
   description: 344 caracteres (máximo 1024)
   cuerpo: 25 líneas
   archivos: SKILL.md
   PASA (0 errores)
== registrar-bacheo
   name: registrar-bacheo
   description: 385 caracteres (máximo 1024)
   cuerpo: 30 líneas
   archivos: SKILL.md, references/formato-del-registro.md
   PASA (0 errores)
[rc=0]
```

Con la carpeta `falla/consultar-bacheos` en lugar de las dos, la salida es la misma que la de `consultar-bacheos`, «PASA (0 errores)», y la orden sale con 0: el verificador no ve el problema.

**Paso 2: la instalación para dos agentes, con la CLI.** En un proyecto propio:

```bash
npx skills@1.9.1 add <ruta>/06-Agent-Skills --skill '*' --agent claude-code codex -y
```

Con Docker, sobre una copia de `00-Comun/`, desde la carpeta `06-Agent-Skills/` (aquí el contenedor corre con el usuario de quien lo lanza, porque no instala nada del sistema):

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -v "$PWD/..":/ej:ro node:26.14.0-slim bash -c '
  mkdir /tmp/asistente-inspeccion && cp -r /ej/00-Comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes skills@1.9.1 add /ej/06-Agent-Skills --skill "*" --agent claude-code codex -y &&
  ls -la .claude/skills .agents/skills && cat skills-lock.json'
```

`--skill '*'` instala todas las que encuentra; `--agent claude-code codex`, para esos dos agentes. La CLI encuentra «Found 2 skills», las instala y termina con «Done!  Review skills before use; they run with full agent permissions»: las skills se ejecutan con todos los permisos del agente, y conviene leerlas antes. Sale con 0. Lo que queda:

```text
.agents/skills:
drwxr-xr-x 2 node node 4096 Dec  9 13:55 consultar-bacheos
drwxr-xr-x 3 node node 4096 Dec  9 13:55 registrar-bacheo

.claude/skills:
lrwxrwxrwx 1 node node   38 Dec  9 13:55 consultar-bacheos -> ../../.agents/skills/consultar-bacheos
lrwxrwxrwx 1 node node   37 Dec  9 13:55 registrar-bacheo -> ../../.agents/skills/registrar-bacheo
```

Las skills se copian una sola vez, en `.agents/skills/`, la carpeta que lee Codex y que la CLI llama «universal»; en `.claude/skills/`, la que lee Claude Code, quedan **enlaces simbólicos** (un enlace simbólico es una entrada de carpeta que apunta a otra ruta, como un acceso directo). `diff -r` entre las copias y las carpetas de origen no da diferencias. La misma carpeta sirve a los dos agentes sin cambiar una letra: es lo que promete el estándar. `skills-lock.json` registra cada una con `"sourceType": "local"` y su `computedHash`, como en [T-N11.5.1](#t-n11-5-1).

**Paso 3: las fallas provocadas.** La primera, la skill de `falla/`, desde la carpeta `06-Agent-Skills/`:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -w /tmp -v "$PWD/..":/ej:ro node:26.14.0-slim \
  npx --yes skills@1.9.1 add /ej/06-Agent-Skills/falla --list
```

```text
[SKILLS_SKILL_SKIPPED] ⚠ Skipped /ej/06-Agent-Skills/falla/consultar-bacheos/SKILL.md — YAML parse error: Nested mappings are not allowed in compact mappings at line 2, column 14:

description: Responde qué bacheos tiene un tramo del inventario de activos vial…
             ^

◇  No skills found
│
└  [SKILLS_NO_VALID_SKILLS] No valid skills found. Skills require a SKILL.md with name and description.

[rc=1]
```

«Nested mappings are not allowed in compact mappings» es el lector de YAML diciendo que encontró una clave dentro del valor: el «: » de «Sólo lee: nunca…». La corrección es la de la skill buena, las comillas. La segunda falla es la skill sin `description` de EJ-N11.8 (`07-Skill-Del-Caso/falla/redactar-historia/`), con la orden de instalación del paso 2 sobre esa carpeta:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -v "$PWD/..":/ej:ro node:26.14.0-slim bash -c '
  mkdir /tmp/asistente-inspeccion && cp -r /ej/00-Comun/. /tmp/asistente-inspeccion/ &&
  cd /tmp/asistente-inspeccion &&
  npx --yes skills@1.9.1 add /ej/07-Skill-Del-Caso/falla --skill "*" --agent claude-code codex -y'
```

La CLI la saltea con «missing required frontmatter field(s): description» y sale con 1.

Una corrida anterior, con una skill válida y una inválida en la misma carpeta, mostró algo más: la CLI instala la válida, avisa que saltea la otra y **sale con 0**. Un código de salida 0 no quiere decir que se instalaron todas; hay que contar lo que quedó.

**Paso 4: el contraste con la especificación.** Con el verificador de EJ-N11.8 y la CLI, sobre las skills de los tres ejemplos:

| Skill | Verificador de EJ-N11.8 | CLI `skills` 1.9.1 |
| --- | --- | --- |
| `consultar-bacheos`, `registrar-bacheo` (EJ-N11.15) | PASAN, 0 errores | Las instala para los dos agentes |
| `falla/consultar-bacheos` | PASA, 0 errores | La rechaza: YAML inválido |
| `redactar-historia-de-usuario` (EJ-N11.8) | PASA, 0 errores | La encuentra con `--list` |
| `falla/redactar-historia` (EJ-N11.8) | NO PASA, 4 errores ([T-N11.3.1](#t-n11-3-1)) | La rechaza: falta `description` |
| Las 26 de BMAD Method 7.2.1 (EJ-N11.13) | Pasan las 26 | Las instaló el instalador de BMAD, que usa esta misma CLI |

La fila de EJ-N11.8 sale de la orden de listar sobre su carpeta, desde `06-Agent-Skills/`:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -w /tmp -v "$PWD/..":/ej:ro node:26.14.0-slim \
  npx --yes skills@1.9.1 add /ej/07-Skill-Del-Caso --list
```

```text
◇  Found 1 skill
│
◇  Available Skills
│
│    redactar-historia-de-usuario
…
└  Use --skill <name> to install specific skills
[rc=0]
```

(Tramo de `06-Agent-Skills/SALIDA.md`, «La skill de EJ-N11.8 con la CLI».)

De la tabla salen dos lecturas. Las 26 de BMAD pasan el verificador y la CLI las instaló: tienen la forma de la especificación, y por eso BMAD «se apoya en» Agent Skills. La skill de EJ-N11.8 pasa el verificador y la CLI lee su encabezado y la lista; que la instale queda SIN VERIFICAR, porque la orden fue la de listar. Por lo mismo, las filas de BMAD y de Agent Skills en la tabla de contraste de [U-N11.6](#u-n11-6) no son independientes. Y el verificador de forma no alcanza solo: la fila de `falla/` lo pasa y ningún agente la va a cargar. Lo que la CLI hace y el verificador no es leer el encabezado con un lector de YAML.

**La lista de archivos y la pieza del ciclo SDD** (plantilla de [T-N11.5.1](#t-n11-5-1), parte 7; la pieza es criterio de esta guía):

| Archivo o carpeta | Qué es (según el marco) | Pieza del ciclo SDD | Lo escribe | Cómo se comprobó |
| --- | --- | --- | --- | --- |
| `.agents/skills/consultar-bacheos/`, `.agents/skills/registrar-bacheo/` | Las skills, copiadas («universal: Codex») | Ninguna del ciclo: son el producto, las dos tareas del asistente | La persona; la CLI las copia | `ls -la` y `diff -r` |
| `.claude/skills/consultar-bacheos`, `.claude/skills/registrar-bacheo` | Enlaces a las de `.agents/skills/` («symlinked: Claude Code») | Ninguna: es de la instalación | La CLI | `ls -la` |
| `skills-lock.json` | Origen y huella de cada skill | Ninguna: es de la instalación | La CLI | `cat skills-lock.json` |

Con SDD, las skills de especificar y de verificar ocuparían esos dos pasos del ciclo con los mismos tres tipos de archivo.

**Lo que no se comprobó.** Que un agente de código siga las dos skills y resuelva las dos tareas: pide un modelo. Cuando se corra, la respuesta y el inventario pasan por el verificador del ejemplo común, `00-Comun/verificar.py`. Tampoco se corrió `skills-ref`, ni se probó si la CLI rechaza un `name` distinto del nombre de la carpeta.

#### 5. Preguntas guía

- Escribí la skill `marcar-reparado`, que pasa un bacheo de `Detectado` a `Reparado`, con la plantilla de [T-N11.3.1](#t-n11-3-1). Antes de compartirla con un compañero que usa otro agente, ¿qué dos controles le pasás, y qué detecta cada uno?
  *Pista:* parte 4, pasos 1 y 2; la tabla del paso 4; parte 7.
- Tu skill pasa el verificador con 0 errores y la CLI dice «No valid skills found». ¿Dónde buscás primero?
  *Pista:* parte 2, el segundo bloque; parte 4, la falla provocada 1 y su mensaje.
- La CLI terminó con «Done!» y salió con 0. ¿Están instaladas todas las skills de la carpeta? ¿Cómo lo comprobás?
  *Pista:* parte 4, el párrafo de la corrida con una válida y una inválida; el `ls -la` del paso 2.
- ¿Por qué en `.claude/skills/` hay enlaces y en `.agents/skills/` hay carpetas? Si editás la skill en una de las dos, ¿qué ve el otro agente?
  *Pista:* parte 4, paso 2, el párrafo de los enlaces simbólicos.
- ¿Cuándo conviene y cuándo no? Una skill que sólo vas a usar vos, con un solo agente, ¿gana algo con el estándar?
  *Pista:* parte 2, «Cross-product reuse»; parte 3, la fila E7.
- ¿Cuándo no aplica?
  *Pista:* [T-N11.3.3](#t-n11-3-3), parte 2, lo que tiene que valer siempre; y [T-N11.6.3](#t-n11-6-3), registrar como función en la familia de construir.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `description: … Sólo lee: nunca cambia el inventario.` | La misma, entre comillas: el «: » queda dentro del valor |
| «La skill cumple el estándar: pasó el verificador» | «Pasó el verificador y la CLI la instaló»; y, cuando se corra, «un agente la siguió» |
| «La CLI salió con 0: están todas» | «Encontró 2 e instaló 2»: se cuenta lo que quedó |
| Una copia de la skill por agente, editadas por separado | Una carpeta en `.agents/skills/` y un enlace por agente |
| La skill remite a un archivo fuera de su carpeta | Todo lo que usa va adentro, en `references/` |

**Antipatrones.**
- **Confiar en un solo control.** Un verificador que lee línea por línea y un lector de YAML no ven lo mismo; el de forma es rápido, el de YAML decide si un agente la carga.
- **Campos de un solo producto en el encabezado.** Lo propio va en `metadata`, como `ejemplo` y `datos` en las dos skills del ejemplo.
- **Instalar skills ajenas sin leerlas.** Corren con los permisos del agente.
- **Pedirle al estándar lo que no tiene.** No define roles, ni orquestación, ni memoria: para eso están los marcos de [T-N11.5.1](#t-n11-5-1) y [T-N11.5.2](#t-n11-5-2).

**Puntos clave.**
- Agent Skills es un formato abierto, originado en Anthropic, para que una skill sirva a cualquier agente compatible.
- La CLI `skills` 1.9.1 instala la misma carpeta para varios agentes: una copia en `.agents/skills/` y enlaces donde haga falta.
- La forma se comprueba con un lector de YAML de verdad; el verificador de forma no alcanza solo.
- BMAD 7.2.1 se apoya en este formato: sus 26 skills lo cumplen.

#### 7. Anexo

La plantilla de la skill es `Plantilla-Skill.md`, comentada campo por campo en [T-N11.3.1](#t-n11-3-1), parte 7; aquí se usa para **validarla contra el estándar**. Cada control, con lo que detecta y lo que no:

| Control | Pregunta que responde | Detecta | No detecta |
| --- | --- | --- | --- |
| Verificador de EJ-N11.8 | ¿La carpeta y el encabezado tienen la forma de la especificación? | Campos que faltan o sobran, largos, la forma de `name`, `name` distinto de la carpeta, enlaces rotos | YAML inválido (falla provocada 1) |
| CLI `skills add … --list` | ¿Un agente la va a encontrar y leer? | YAML inválido; la `description` que falta (su mensaje pide también `name`) | Si `name` coincide con la carpeta: SIN VERIFICAR |
| `skills-ref validate` | ¿Cumple la herramienta de referencia de la especificación? | SIN VERIFICAR: no se corrió | — |
| Una sesión con un agente y el verificador de `00-Comun/` | ¿El agente hace lo que la skill pide? | La conducta | — (pide un modelo) |

**Lista de verificación.**
- [ ] El encabezado se lee como YAML: valores con «: » o caracteres especiales, entre comillas.
- [ ] Pasa el verificador de forma y la CLI la encuentra con `--list`.
- [ ] Después de instalar, se cuentan las skills que quedaron; el código de salida no alcanza.
- [ ] Lo propio de un producto va en `metadata`.
- [ ] La lista de archivos está hecha con la plantilla de [T-N11.5.1](#t-n11-5-1).

**Fuentes.** EJ-N11.15, `Ejemplos/04-Agentes/06-Agent-Skills/` (`README.md` y `SALIDA.md`, corrida del 2026-12-09); EJ-N11.8, `Ejemplos/04-Agentes/07-Skill-Del-Caso/` (`verificar_skill.py`); CG-MET, L242 (Lab-Documentos, revisión `19fa5b9`, como en [U-N11.3](#u-n11-3)); EJ-N11.13, `Ejemplos/04-Agentes/04-BMAD/`. Consultadas el 2026-12-09: [Agent Skills, portada](https://agentskills.io/home) y [*Specification*](https://agentskills.io/specification) (sin número de versión); [repositorio del estándar](https://github.com/agentskills/agentskills). La CLI [`skills` en el registro de npm](https://registry.npmjs.org/skills) (1.9.1 y 1.10.1 vigente, consultada el 2026-12-08).

<a id="u-n11-6"></a>
## U-N11.6 El ejemplo común y el contraste

Marca PPS: sin fuente en el Plan



**Qué es.** En [U-N11.4](#u-n11-4) y [U-N11.5](#u-n11-5) el mismo asistente de inspección pasó por seis marcos: tres para construir el agente con código (LangChain, el Agents SDK de OpenAI y Microsoft Agent Framework, MAF, con Semantic Kernel, SK, al lado) y tres para organizar a un agente de código que ya existe (BMAD Method, Agent OS y Agent Skills). Cada sección miró su marco sola. Este capítulo los pone **lado a lado**: primero el enunciado que los hace comparables, después la tabla que dice dónde pone cada marco cada pieza, y al final una sola operación, registrar un bacheo, escrita como función en una familia y como instrucciones en la otra. No hay nada nuevo que correr: todo sale de las seis `SALIDA.md`.

**Para quién.** El practicante que terminó [U-N11.4](#u-n11-4) y [U-N11.5](#u-n11-5) y tiene que elegir, o explicar por qué no elige, un marco: el que va a poner un asistente dentro de la aplicación (guía 6) o el que va a trabajar con un agente de código sobre el repositorio (guía 5). Sirve a los escenarios E1 (consulta de sólo lectura) y E2 (alta de un bacheo, con el rechazo de un dato inválido), recorridos **sin la aplicación**, y a E7 (del problema a las tareas del equipo), donde actúa la familia de organizar. Los escenarios E1 a E7 y los contextos C1 a C5 son los del marco de referencia ([§2 y §3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)).

**Qué deja.** **Una fila de `Comparacion.md` completada para un marco que no estudiaste**, a partir de su ejemplo, con la fuente de cada celda y **una frase de cuándo conviene**. «Que no estudiaste» quiere decir distinto del que elegiste para la evaluación de [U-N11.4](#u-n11-4) o del que instalaste en [U-N11.5](#u-n11-5): tapás su fila en la tabla, la llenás desde su `SALIDA.md` y su código, y después comparás (criterio de esta guía; la plantilla, en la parte 7 de [T-N11.6.2](#t-n11-6-2)). Se comprueba ante un compañero, que es el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero».

**Qué hay que saber antes.**
- [U-N11.4](#u-n11-4) (esta guía, «Frameworks para construir agentes con código») y [U-N11.5](#u-n11-5) («Marcos para organizar agentes de desarrollo»): cada fila de la tabla resume una de sus secciones.
- EJ-N11.9, el ejemplo común, presentado con sus datos, sus dos tareas y su verificador en la apertura de [U-N11.4](#u-n11-4). Aquí se usa por id.
- [T-N11.1.2](#t-n11-1-2) (herramienta) y [T-N11.3.1](#t-n11-3-1) (skill): [T-N11.6.3](#t-n11-6-3) los pone frente a frente sobre el mismo caso.
- Leer una tabla de Markdown y una salida de terminal: se da por sabido. No hace falta Docker ni un modelo; para repetir la verificación de una corrida alcanza con Python 3.13 o con la imagen `python:3.13.18-slim` (parte 4 de [T-N11.6.1](#t-n11-6-1)).

**Temas.** [T-N11.6.1 El enunciado común](#t-n11-6-1) · [T-N11.6.2 La tabla de contraste](#t-n11-6-2) · [T-N11.6.3 Herramienta frente a skill en el mismo caso](#t-n11-6-3)

```mermaid
flowchart LR
  E["EJ-N11.9<br/>el enunciado común<br/>00-Comun/"] --> C1["EJ-N11.10 a 11.12<br/>construir: corren las dos tareas"]
  E --> C2["EJ-N11.13 a 11.15<br/>organizar: se instalan en el proyecto"]
  C1 & C2 --> S["seis SALIDA.md"]
  S --> T["EJ-N11.16<br/>Comparacion.md"]
  T --> F["tu fila<br/>para un marco que no estudiaste"]
```

**El entorno de las corridas, una vez para todo el capítulo.** Todas son del 2026-12-09. Los tres marcos de construir corrieron en el entorno de [U-N11.4](#u-n11-4) («El entorno de las corridas del capítulo»): el servidor Ollama local con `qwen3.5:4b`, Python 3.13.18 los dos primeros y el SDK de .NET 10.0.403 el tercero. Los tres de organizar se instalaron con Node.js 26.14.0 (`node:26.14.0-slim`), sin modelo. Las versiones de cada marco van en la tabla de [T-N11.6.2](#t-n11-6-2). Ninguna corrida con modelo es determinista: con el mismo pedido, otra corrida puede pedir otra herramienta o contestar otro texto.

<a id="t-n11-6-1"></a>
### T-N11.6.1 El enunciado común

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2, E7 · Ejemplos: EJ-N11.9 (AC, construido y corrido sin modelo; se presenta en [U-N11.4](#u-n11-4)); las corridas de EJ-N11.10 a EJ-N11.15, por id (se presentan en [U-N11.4](#u-n11-4) y [U-N11.5](#u-n11-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** Por qué seis marcos se pueden comparar sólo si resuelven el mismo problema con los mismos datos; qué tiene que traer un enunciado para servir de vara (una tarea que lee, una que escribe y depende de la anterior, un resultado esperado escrito antes y un verificador que no sabe qué marco lo llama); y qué no mide.

**Qué se necesita.** La apertura de [U-N11.4](#u-n11-4), donde está EJ-N11.9 con sus datos y sus dos tareas; haber leído al menos una sección de cada familia.

Comparar marcos leyendo sus páginas no dice nada del propio caso: cada fabricante muestra el ejemplo que mejor le sale. Esta guía hace lo contrario: escribe primero un enunciado chico, con datos inventados y un verificador, y le pide a cada marco que lo resuelva o, en la familia de organizar, que se instale sobre él. Así, cuando dos filas de la tabla difieren, la diferencia es del marco y no del problema. La sección no presenta el enunciado de nuevo: dice qué lo hace común, cómo se verifica una corrida y qué deja afuera, para que la tabla de [T-N11.6.2](#t-n11-6-2) se lea con sus límites.

#### 2. Definición

**Pregunta: las de cada marco, de [T-N11.4.1](#t-n11-4-1) a [T-N11.5.3](#t-n11-5-3), y la de [T-N11.6.2](#t-n11-6-2), todas respondidas sobre el mismo enunciado.**

Esta sección no tiene pregunta propia: es el enunciado sobre el que se responden las otras siete. Cada sección de marco pregunta cómo hace ese marco una cosa (cómo armo el agente con piezas que se cambian, cómo escribo mi propio bucle, cómo lo armo en .NET, cómo reparto el desarrollo entre roles, cómo documento los estándares, cómo empaqueto una capacidad), y [T-N11.6.2](#t-n11-6-2) pregunta dónde pone cada uno cada pieza. Sin un enunciado común, esas respuestas no se pueden poner en la misma tabla.

**Respuesta: un problema chico y fijo, con sus datos, su resultado esperado y un verificador que no depende del marco, que todos los ejemplos resuelven o sobre el que todos se instalan.**

Resuelve que la comparación sea justa. En EJ-N11.9 eso se logra con cuatro decisiones:
- **Dos tareas que piden piezas distintas.** La tarea 1 («¿Qué bacheos sin reparar tiene el tramo RN99990020?») sólo lee: pide una herramienta de consulta y nada más. La tarea 2 («Anotá un bacheo de 0,60 m² en el km 3,2 del mismo tramo.») escribe: pide una herramienta que cambia datos, con reglas que se pueden romper (E2).
- **Una dependencia a propósito.** «Del mismo tramo» no dice cuál: sólo se resuelve si la tarea 1 sigue en el contexto. Es lo que obliga a cada marco a mostrar su **memoria** de la conversación ([T-N11.3.2](#t-n11-3-2)).
- **El resultado esperado, escrito antes.** `ENUNCIADO.md` dice qué bacheos tiene que nombrar la respuesta (los de los km 3,25 y 7,4) y cuáles no (el del km 9,1, reparado, y el del km 15, de otro tramo), y cómo tiene que quedar el inventario (un bacheo nuevo y sólo uno, con `id`, `fechaAlta` y `autorAlta`).
- **Un verificador que mira el resultado y no el texto.** `verificar.py` lee la respuesta de la tarea 1 y el inventario después de la tarea 2, y sale con 0 si todo pasa, con 1 si algo falla y con 2 si la orden está mal escrita (`00-Comun/README.md`). No sabe qué marco produjo los archivos.

Los datos son ILUSTRATIVOS: el conjunto de ejemplo de las guías, con los códigos de tramo del caso (`RN99990020`, ruta `RN9999`, en el glosario del marco, [§9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)), no datos del organismo.

**Qué no es:**
- **No es una prueba de rendimiento.** Los tiempos de cada `SALIDA.md` son de un modelo chico en CPU, en una máquina compartida, y cada marco hace un número distinto de llamadas al modelo: no se comparan entre filas (`Comparacion.md`, «Lo que no se comparó»).
- **No es una prueba de calidad del marco.** Mide si el asistente resolvió dos tareas con un modelo, `qwen3.5:4b`. Con otro modelo, las fallas pueden ser otras. En el Agents SDK, el registrador recién llamó a la herramienta en la corrida 3, cuando se filtró lo que recibe en el *handoff*, el paso del trabajo de un agente a otro ([T-N11.4.2](#t-n11-4-2)). Esa corrida también exigía la herramienta con `tool_choice="required"`, y cuál de los dos cambios alcanza no se separó (`02-Agents-SDK/SALIDA.md`, «Las corridas 1 y 2»). Eso dice algo de ese marco con ese modelo, no de ese marco en general.
- **No es el caso de estudio entero.** Es una porción de E1 y E2 sin la aplicación: no hay base, ni API, ni usuarios con nivel. La guía 6 suma el asistente a la aplicación de la guía 1 ([U-N12.8](../06-Capa-IA/Capa-IA.md#u-n12-8)).
- **No es la demostración del fabricante.** El enunciado es el mismo para los seis y lo escribió esta guía; ningún marco eligió el problema que mejor le sale.

`AIL`, la guía de la capa de IA en .NET de Lab-Documentos (repositorio público, revisión `19fa5b9`), resume la idea de fondo en su escalera de agencia: con herramientas, «el modelo pide, la aplicación ejecuta» (`AIL` §4.2, L807). El enunciado está armado para que eso se vea: el modelo puede decir cualquier cosa, pero el inventario sólo cambia si el código ejecutó la herramienta, y el verificador mira el inventario.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La tarea 1 es una consulta de sólo lectura: lo que puede hacer el usuario de consulta (nivel 1) del caso. El verificador comprueba que la respuesta nombre lo que corresponde y nada más | — |
| E2 | La tarea 2 es un alta con reglas del diccionario (la progresiva dentro del tramo, el área mayor que cero, el estado `Detectado`). Las fallas provocadas de los ejemplos rompen una regla cada una: un tramo que no existe, una progresiva fuera del tramo, «el mismo tramo» sin memoria | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | El proyecto donde se instalan los tres marcos de organizar es una copia de `00-Comun/`. Sin una sesión con un agente, la tarea no se resuelve: se ve qué deja cada marco antes de empezar | C1: ver [T-N11.6.2](#t-n11-6-2), parte 3 |

#### 4. Ejemplos concretos

**EJ-N11.9 (ver la apertura de [U-N11.4](#u-n11-4)).** De él, esta sección usa tres cosas: el contrato de entrega (cada ejemplo deja `respuesta-consulta.md` con la respuesta de la tarea 1 e `inventario-despues.json` con el inventario después de la tarea 2), el verificador y su lista de lo que no comprueba. Dónde: `Ejemplos/04-Agentes/00-Comun/` (`ENUNCIADO.md`, `README.md`, `verificar.py` y `SALIDA.md`, corrida del 2026-12-09).

**Cómo usó el enunciado cada ejemplo.** Las dos familias lo usan distinto, y eso explica por qué la tabla de [T-N11.6.2](#t-n11-6-2) no suma sus verificaciones:

| Ejemplo | Qué hizo con el enunciado | Tarea 1 | Tarea 2 | La falla provocada |
| --- | --- | --- | --- | --- |
| EJ-N11.10 (LangChain) | Corrió las dos tareas contra el servidor Ollama local | PASA | PASA | Sin memoria: el modelo pide `registrar_bacheo` con `tramo='el mismo tramo'`, la herramienta lo rechaza; tarea 2 NO PASA |
| EJ-N11.11 (Agents SDK) | Ídem, por la API compatible `/v1` | PASA | PASA en la corrida 3; NO PASA en las corridas 1 y 2 | El km 32: la herramienta lo rechaza por fuera del tramo; tarea 2 NO PASA |
| EJ-N11.12 (MAF; SK al lado) | Ídem, en C# | PASA (MAF y SK) | PASA (MAF y SK) | Con MAF, el tramo `T-12`, que no existe: la herramienta lo rechaza con los tramos válidos; NO PASA ninguna de las dos tareas |
| EJ-N11.13 (BMAD Method) | Se instaló sobre una copia de `00-Comun/` | Sin corrida: pide una sesión con un agente de código y un modelo | Ídem | Sin `git`: no instala nada |
| EJ-N11.14 (Agent OS) | Ídem | Ídem | Ídem | Sin `--profile`: «Profile not found: test-profile» |
| EJ-N11.15 (Agent Skills) | Dos skills que describen las dos tareas, instaladas sobre una copia de `00-Comun/` | Ídem | Ídem | La `description` sin comillas: la CLI la rechaza |

Fuente de cada fila: la `SALIDA.md` de su carpeta, «Resultado». La familia de construir se verificó con las dos tareas; la de organizar, sólo con lo que deja en el proyecto.

**Por qué el verificador mira el inventario y no el texto.** En las corridas 1 y 2 del Agents SDK, el agente registrador contestó «Anoté un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020.» **sin pedir la herramienta `registrar_bacheo`**. La respuesta se lee bien y es falsa: el verificador la marcó con «hay 0 bacheos nuevos» (resumen de la corrida 1 en su `SALIDA.md`: `02-Agents-SDK/SALIDA.md`, «Las corridas 1 y 2»; las líneas de esa corrida no quedaron pegadas). Lo mismo dice el verificador cuando la falla es de memoria, en la corrida de LangChain sin *checkpointer* (la pieza que guarda la conversación, [T-N11.4.1](#t-n11-4-1)):

```text
== Tarea 2, el registro: corrida-sin-memoria/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   ERROR: hay 0 bacheos nuevos; la tarea pide uno
   Tarea 2: NO PASA (1 errores)
[rc=1]
```

(Tramo de `01-LangChain/SALIDA.md`, «Salida completa».)

**Repetir la verificación de una corrida.** El verificador no usa el modelo: lee dos archivos. Se puede repetir sobre la corrida de cualquier marco de construir sin levantar el servidor. Desde la carpeta del ejemplo, con Python 3.13, es la orden que corrió su `SALIDA.md`:

```bash
python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md --inventario-despues corrida/inventario-despues.json
```

Con Docker, desde `Ejemplos/04-Agentes/`, con la imagen de la `SALIDA.md` de EJ-N11.10 y la carpeta montada en sólo lectura, como en `00-Comun/SALIDA.md`, sin la red del servidor, que el verificador no usa:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e PYTHONDONTWRITEBYTECODE=1 \
  -v "$PWD":/ej:ro -w /ej/01-LangChain python:3.13.18-slim \
  python ../00-Comun/verificar.py --respuesta corrida/respuesta-consulta.md \
    --inventario-despues corrida/inventario-despues.json
```

Salida de esta orden, sin modelo:

```text
== Tarea 1, la consulta: corrida/respuesta-consulta.md
   se espera: 2 bacheos detectados en RN99990020, en los km 3.25, 7.4
   Tarea 1: PASA (0 errores)
== Tarea 2, el registro: corrida/inventario-despues.json
   se espera: un bacheo nuevo en RN99990020, km 3.2, 0.6 m², Detectado, con fecha y autor
   Tarea 2: PASA (0 errores)
[rc=0]
```

(Tramo de `Comparacion.md`, «Cotejo».) Es lo mismo que dio en la `SALIDA.md` de EJ-N11.10. En `02-Agents-SDK/` la carpeta también es `corrida/`; en `03-Agent-Framework/`, `corrida-maf/` y `corrida-sk/`.

**Lo que el verificador no comprueba** (`00-Comun/README.md`, «Lo que no comprueba»), y por qué importa para la tabla:
- **Cómo se llegó a la respuesta.** «Un asistente que contestara de memoria, sin leer el inventario, pasaría la tarea 1 si acierta los números.» Qué herramienta pidió el modelo y qué ejecutó el código se ve en las líneas `[modelo]` y `[código]` de cada corrida, no en el verificador.
- **El sentido del texto.** La tarea 1 se juzga por los números que aparecen: «Una respuesta que nombrara el km 9,1 para decir que lo deja afuera por estar reparado no pasaría, aunque sea correcta. Una que pusiera sólo "3,25 y 7,4", sin una palabra más, pasaría».
- **Que el autor sea el verdadero.** Mira que `autorAlta` no esté vacío, no de dónde salió.

#### 5. Preguntas guía

- Un compañero propone comparar los marcos con «la demo de la página de cada uno». ¿Qué perdés en la tabla si lo hacés así?
  *Pista:* parte 2, la respuesta y el cuarto «qué no es»; parte 1, el párrafo final.
- Sacá la tarea 2 del enunciado y dejá sólo la consulta. ¿Qué columna de la tabla de [T-N11.6.2](#t-n11-6-2) ya no se podría llenar con una corrida, y por qué?
  *Pista:* parte 2, «Una dependencia a propósito»; parte 4, la falla de LangChain.
- Una corrida termina con «Listo, quedó anotado» y sale con 0. ¿Alcanza para dar por buena la tarea 2? ¿Qué orden corrés para decidirlo?
  *Pista:* parte 4, «Por qué el verificador mira el inventario y no el texto» y «Repetir la verificación de una corrida».
- Una respuesta de la tarea 1 dice «Los km 3,25 y 7,4 están sin reparar; el del 9,1 ya se reparó». ¿Pasa el verificador? ¿Es correcta?
  *Pista:* parte 4, «Lo que el verificador no comprueba», segundo punto.
- ¿Cuándo no aplica?
  *Pista:* parte 2, «Qué no es», los dos primeros puntos; parte 3, E3 a E6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Cada marco resuelve su propio ejemplo | Los seis usan el mismo `ENUNCIADO.md`, los mismos datos y el mismo verificador |
| «La tarea 2 pasó: el asistente dijo que anotó» | «La tarea 2 pasó: el verificador encontró un bacheo nuevo y sólo uno en `inventario-despues.json`» |
| El resultado esperado se escribe después de ver la corrida | El resultado esperado está en `ENUNCIADO.md` antes de la primera corrida |
| «LangChain es más rápido que MAF», por los segundos de cada `SALIDA.md` | Los tiempos no se comparan: modelo chico en CPU, máquina compartida y distinto número de llamadas |
| Datos copiados de un sistema real | Datos ILUSTRATIVOS, con códigos del conjunto de ejemplo de las guías |

**Antipatrones.**
- **Juzgar por el texto.** La corrida 1 del Agents SDK muestra que una respuesta puede afirmar una acción que no pasó (resumen de la corrida 1 en su `SALIDA.md`).
- **Un enunciado sin dependencia entre tareas.** Sin «el mismo tramo», la memoria no se pone a prueba y la columna queda sin evidencia.
- **Cambiar el enunciado para un marco.** Si un marco necesita otro enunciado, su fila deja de ser comparable; lo que se ajusta es el ejemplo del marco, y se dice en su `SALIDA.md` (como la descripción de la herramienta que se corrigió en EJ-N11.10).
- **Generalizar desde un modelo.** Las fallas son de `qwen3.5:4b` con razonamiento apagado; con otro modelo hay que volver a correr.

**Puntos clave.**
- Seis marcos son comparables sólo con el mismo enunciado, los mismos datos y el mismo verificador.
- La tarea 2 depende de la 1 a propósito: es la prueba de la memoria.
- El verificador mira el inventario, no lo que dice el asistente.
- La familia de construir se verificó con las dos tareas; la de organizar, con lo que deja en el proyecto. No se suman.
- Lo que el verificador no comprueba (cómo se llegó, el sentido del texto, el autor verdadero) se mira en las líneas `[modelo]` y `[código]` de cada corrida.

#### 7. Anexo

**El enunciado común, comentado.** El artefacto de esta sección es `00-Comun/ENUNCIADO.md`, con su verificador. No hay archivo de plantilla en la carpeta de la guía: la forma se comenta aquí, por si hace falta un enunciado común para otro contraste (dos bibliotecas de mapas, dos clientes HTTP).

| Parte del enunciado | Pregunta que la completa | En EJ-N11.9 |
| --- | --- | --- |
| Los datos | ¿Sobre qué datos trabajan todos, y en qué archivo que nadie modifica? | `datos/inventario.json`: dos tramos y cuatro bacheos, ILUSTRATIVOS |
| La tarea que lee | ¿Qué pedido sólo consulta, y qué tiene que nombrar y qué no? | Tarea 1: los km 3,25 y 7,4; ni el 9,1 ni el 15 |
| La tarea que escribe | ¿Qué pedido cambia datos, con qué reglas que se pueden romper? | Tarea 2: un bacheo nuevo, `Detectado`, con `id`, `fechaAlta` y `autorAlta` |
| La dependencia | ¿Qué dato de la segunda tarea sólo se conoce por la primera? | «Del mismo tramo» |
| Lo esperado | ¿Qué resultado, escrito antes de correr, da cada tarea por buena? | La tabla «Lo que se espera» |
| El verificador | ¿Qué programa lo comprueba sin saber quién produjo los archivos, y con qué código de salida? | `verificar.py`: 0, 1 o 2 |
| Lo que no comprueba | ¿Qué podría pasar el verificador sin haber hecho bien la tarea? | El README, «Lo que no comprueba» |

**Lista de verificación.**
- [ ] Todos los ejemplos usan el mismo archivo de datos, copiado y sin tocar el original.
- [ ] Hay una tarea que lee y una que escribe, y la segunda depende de la primera.
- [ ] El resultado esperado está escrito antes de la primera corrida.
- [ ] El verificador mira el estado que queda, no el texto del asistente.
- [ ] Lo que el verificador no comprueba está escrito.
- [ ] Los datos llevan la marca ILUSTRATIVO.

**Fuentes.** EJ-N11.9, `Ejemplos/04-Agentes/00-Comun/` (`ENUNCIADO.md`, `README.md`, `verificar.py` y `SALIDA.md`, corrida del 2026-12-09); las `SALIDA.md` de `01-LangChain/` a `06-Agent-Skills/` (corridas del 2026-12-09); EJ-N11.16, `Ejemplos/04-Agentes/Comparacion.md`. Lab-Documentos, repositorio público ([github.com/hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos)), revisión `19fa5b9`: `AIL` (`Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Dot-Net-Integration-AI-Layer-Guide.md`), §4.2, L807.

<a id="t-n11-6-2"></a>
### T-N11.6.2 La tabla de contraste

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2, E7 · Ejemplos: EJ-N11.16 (AC, construido; sin corrida propia: sale de las seis `SALIDA.md`); EJ-N11.10 a EJ-N11.15, por id (ver [U-N11.4](#u-n11-4) y [U-N11.5](#u-n11-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer y a escribir una tabla de contraste: una fila por marco, una columna por pieza, y cada celda sacada de la corrida del marco; a explicar por qué algunas celdas quedan vacías; y a no convertir la tabla en un ranking.

**Qué se necesita.** [T-N11.6.1](#t-n11-6-1) (el enunciado común y lo que mide); las seis secciones de marco, o al menos sus `SALIDA.md`.

Cuando se eligió un marco hasta ahora, la pregunta fue cómo hace ese marco una cosa. Esta sección pregunta lo mismo a los seis a la vez: dónde pone cada uno el agente, la herramienta, la orquestación, la memoria y la skill, qué archivos deja, en qué se apoya, con qué versión se repite y cuándo conviene. La respuesta es `Comparacion.md`, el ejemplo EJ-N11.16, que la sección presenta y comenta. Lo más útil de la tabla no son las celdas llenas sino las vacías: dicen a qué familia pertenece cada marco. La sección cierra con la plantilla de la fila que el lector completa en la evaluación del capítulo.

#### 2. Definición

**Con el mismo enunciado, ¿dónde pone cada marco el agente, la herramienta, la orquestación, la memoria y la skill?**

**Respuesta: en una tabla de contraste, una fila por marco y una columna por pieza, donde cada celda dice dónde la pone ese marco según su corrida, y una raya dice que la pieza no está en la corrida: o el marco la deja a otro (señal de familia), o el enunciado no la pidió.**

Resuelve que la elección de un marco se haga por lo que hace con el propio problema y no por su fama. Las cinco columnas de piezas son los conceptos de [U-N11.1](#u-n11-1) a [U-N11.3](#u-n11-3), que cada sección de marco buscó en el suyo con su tabla «cómo nombra los conceptos». De los siete conceptos de esos capítulos faltan dos (criterio de esta guía): **modelo y contexto**, porque el modelo es el mismo en las tres corridas de construir y las de organizar no corrieron ninguno, así que la columna no separaría marcos; y **subagente**, porque no aparece en ninguna corrida: el *handoff* del Agents SDK pasa la conversación entera al otro agente, no le encarga una parte para que devuelva sólo el resultado ([T-N11.2.2](#t-n11-2-2)). Las otras cuatro columnas responden lo que la elección necesita además: **archivos que deja** (qué queda en el repositorio), **se apoya en** (qué capa de abajo usa), **versión** (con qué etiqueta se repite) y **cuándo conviene** (una frase, con su motivo).

Una **celda vacía** no es un descuido ni un defecto: es información. Dice que la pieza no está en la corrida, y por qué: o el marco la deja a otro, y entonces dice quién se ocupa (señal de familia), o el enunciado no la pidió (la orquestación, con un solo agente). Por eso la pregunta de cierre del capítulo es qué columna queda vacía en cada marco, y por qué.

**Qué no es:**
- **No es elegir por popularidad.** La tabla no tiene una columna de estrellas, descargas ni opiniones: cada celda remite a un archivo o a una línea de una corrida.
- **No es un ranking.** Ninguna fila gana. Los tres de construir y los tres de organizar resuelven problemas distintos: construir un agente que vive en la aplicación u organizar uno que trabaja sobre el proyecto (las dos familias, en la apertura de [U-N11.4](#u-n11-4)).
- **No es una suma de verificaciones.** Las de construir pasaron las dos tareas con el verificador; las de organizar sólo se instalaron. Poner «PASA» en una columna para las seis mezclaría dos pruebas distintas.
- **No es la tabla «cómo nombra los conceptos» de cada sección, repetida.** Aquella explica un marco con sus palabras; ésta los pone en la misma vara, la del enunciado común, y suma lo que se necesita para elegir.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | Las columnas herramienta y memoria de los marcos de construir salen de las dos tareas: la consulta pide la herramienta de lectura; el registro, la de escritura y la memoria de «el mismo tramo» | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Las filas de organizar dicen qué archivos deja cada marco en el repositorio antes de que el agente de código empiece a trabajar sobre el problema | C1, abajo |

En C1, el contexto del método, la tabla se llena igual con la línea B y con la C: se lee la `SALIDA.md` de cada ejemplo contra `00-Comun/` y se completa columna por columna. Con SDD (línea C), en las tres filas de organizar se agrega qué pieza del ciclo de la guía 5 ocupa cada archivo que deja el marco, como en la lista de [U-N11.5](#u-n11-5) (parte 7 de [T-N11.5.1](#t-n11-5-1)). Con el desarrollo tradicional (línea B), esa columna no hace falta: el mismo análisis puede concluir que el equipo no necesita un marco de organizar.

#### 4. Ejemplos concretos

**EJ-N11.16 (AC, construido; sin corrida propia).** Demuestra dónde pone cada uno de los seis marcos cada pieza del asistente de inspección, con el mismo enunciado. Precondiciones: las seis `SALIDA.md` de `01-LangChain/` a `06-Agent-Skills/` y el enunciado de `00-Comun/` (EJ-N11.9); nada que instalar ni correr. Resultado esperado: una tabla en dos partes, con una fila por marco (SK, al lado de MAF), donde cada celda sale de una corrida o lo dice; la lista de lo que verificó cada uno; las celdas vacías explicadas; y una fila vacía para el lector. Dónde: `Ejemplos/04-Agentes/Comparacion.md` (2026-12-09). No se corre: cada celda remite a la `SALIDA.md` de su marco, y en lugar de una `SALIDA.md` propia trae su cotejo, al final del archivo («Cotejo»).

**La tabla, primera parte: dónde va cada pieza** (de `Comparacion.md`, con las celdas acortadas; el texto completo y cada fuente, en el archivo):

| Marco | Agente | Herramienta | Orquestación | Memoria | Skill |
| --- | --- | --- | --- | --- | --- |
| **LangChain** | Uno: `create_agent(…)` en `asistente.py` | Funciones de Python con `@tool` | — (un agente; el bucle lo corre el grafo de LangGraph) | `InMemorySaver()` con un `thread_id`; sin él, la tarea 2 falla | — |
| **Agents SDK** | Dos `Agent`: `recepcion` y `registrador` | Funciones con `@function_tool` | El *handoff*: `recepcion` pide `transfer_to_registrador` y la conversación sigue con el otro | `SQLiteSession`: de 4 a 8 elementos entre la tarea 1 y la 2 | — |
| **MAF** | Uno: `cliente.AsAIAgent(…)`; las instrucciones viajan aparte de los mensajes | Métodos de C# con `[Description]`, convertidos con `AIFunctionFactory.Create` | — (un agente) | `AgentSession`, que se pasa en cada `RunAsync` | — |
| *SK, al lado de MAF* | No hay objeto agente: un `Kernel` con el plugin | Los mismos métodos con `[KernelFunction]`, en un plugin | — (un bucle) | `ChatHistory`, que el programa completa | — |
| **BMAD Method** | Roles escritos como skills (`bmad-agent-analyst`, `-pm`, `-architect`…); trabaja el agente de código | — | La persona llama cada rol; la skill `bmad` coordina. Sin sesión corrida | Los documentos que escriben los roles; dónde: SIN VERIFICAR | Todo: 24 skills de trabajo y 2 registros de módulo |
| **Agent OS** | — | — | — | Los estándares del proyecto, en `agent-os/standards/`, que se inyectan cuando la tarea los pide (según el script y el README, leído, no corrido: la corrida no llega a crearlos) | — (trae cinco **comandos**, no skills) |
| **Agent Skills** | — (el agente de código que lea el formato) | — (son instrucciones, no funciones) | — | — | Dos: `consultar-bacheos` y `registrar-bacheo` |

Lo que hay que saber para leerla: un *handoff* es pasarle la conversación a otro agente ([T-N11.4.2](#t-n11-4-2)); el eslabón de invocación es la pieza que ejecuta la función que el modelo pidió ([T-N11.4.3](#t-n11-4-3)); un comando de Agent OS es un archivo de instrucciones que se llama por su nombre dentro del agente ([T-N11.5.2](#t-n11-5-2)).

**La tabla, segunda parte: qué deja, en qué se apoya y con qué versión** (acortada; «cuándo conviene», en la parte 5 de cada sección de marco y en el archivo):

| Marco | Archivos que deja | Se apoya en | Versión |
| --- | --- | --- | --- |
| **LangChain** | Sólo tu código | LangGraph; `langchain-ollama`, por la API nativa del servidor | `langchain` 1.5.2, `langgraph` 1.2.25, `langchain-ollama` 1.2.0 |
| **Agents SDK** | Sólo tu código | El paquete `openai` 3.66.0 y la API `/v1` del servidor, sin clave | `openai-agents` 0.26.2 |
| **MAF** | Sólo tu código (`src/EJ-N11.12.Asistente/`) | `Microsoft.Extensions.AI` (`IChatClient`) con `OllamaSharp` 5.5.0 | `Microsoft.Agents.AI` 1.26.0, `Microsoft.Extensions.AI` 10.11.0 |
| *SK* | El mismo proyecto | El mismo `IChatClient`, con `AsChatCompletionService()` | `Microsoft.SemanticKernel` 1.81.0 |
| **BMAD Method** | `.claude/skills/` con 26 carpetas y `skills-lock.json` | La CLI `skills` 1.9.1 y `git` | `bmad-method` 7.2.1; módulos en `v7.2.1`, commit `5b9138e` |
| **Agent OS** | Con la etiqueta `v3.0.0`, la instalación en el proyecto se detiene después de «Configuration:» y no crea archivos (el motivo, en [T-N11.5.2](#t-n11-5-2)). Según el script (leído, no corrido), estándares no copia ninguno aunque termine: los busca en `profiles/<perfil>/standards/`, y el perfil `default` no trae esa carpeta. Los estándares salen del código del proyecto: su README los pone en «Discover Standards — Extract patterns and conventions from your codebase into documented standards» ([T-N11.5.2](#t-n11-5-2)) | Un agente de código que lee comandos; `bash` y `git` | Etiqueta `v3.0.0`, commit `809fb4e` |
| **Agent Skills** | `.agents/skills/<skill>/`, un enlace en `.claude/skills/` y `skills-lock.json` | Un agente de código que lea el formato; la CLI `skills` para instalar | CLI `skills` 1.9.1; especificación consultada el 2026-12-09, número de versión SIN VERIFICAR |

Que la instalación de Agent OS con `v3.0.0` no deje archivos es lo que hace la herramienta en esa etiqueta, tal como salió de la corrida (`05-Agent-OS/SALIDA.md`, «Resultado»), no un error del ejemplo. Que el perfil por defecto no traiga estándares sale de leer el script, no de la corrida; y que eso responda a que los estándares son los del proyecto es lectura de esta guía, apoyada en el README («Discover Standards»), no una declaración de sus autores. `Comparacion.md` cita las líneas del script que lo muestran.

**Las celdas vacías.** Son la parte de la tabla que más enseña, y `Comparacion.md` las explica una por una en «Las celdas vacías». En resumen: hay columnas que una familia entera deja vacías, y columnas que quedan vacías por el enunciado y no por el marco. Distinguir las dos cosas es la pregunta de cierre del capítulo (parte 5).

**Lo que la tabla no compara** (`Comparacion.md`, «Lo que no se comparó»): la velocidad, la calidad con otro modelo, el Claude Agent SDK, que se menciona en [T-N11.4.2](#t-n11-4-2) sin ejemplo ni fila, y los marcos de organizar resolviendo las tareas, que pide una sesión con un agente de código y un modelo.

**«Cuándo conviene» es criterio de esta guía.** La columna sale de la pregunta de cada sección de marco, no de lo que promete el fabricante, y las corridas no la prueban: un enunciado chico no mide un proceso largo ni un equipo (`Comparacion.md`).

#### 5. Preguntas guía

- Con el mismo enunciado, ¿dónde pone cada marco el agente, la herramienta, la orquestación, la memoria y la skill? Respondelo para dos marcos, uno de cada familia, sin mirar la tabla, y después compará.
  *Pista:* parte 4, la primera parte de la tabla; la tabla «cómo nombra los conceptos» de cada sección de marco.
- Completá la fila de un marco que no estudiaste, a partir de su ejemplo (la evaluación del capítulo).
  *Pista:* parte 7, la plantilla y la pregunta de cada columna; la `SALIDA.md` del marco, «Resultado» y «Salida completa».
- Un compañero completó la fila de Agent OS con «Archivos que deja: `agent-os/standards/` con los estándares del perfil». ¿Qué le marcás, y con qué línea de qué archivo?
  *Pista:* parte 4, la segunda parte de la tabla, fila Agent OS; `05-Agent-OS/SALIDA.md`, «Resultado».
- La tabla dice «PASA» para LangChain y nada para BMAD Method. ¿Quiere decir que LangChain es mejor?
  *Pista:* parte 2, el tercer «qué no es»; [T-N11.6.1](#t-n11-6-1), parte 4, «Cómo usó el enunciado cada ejemplo».
- **Cierre:** ¿qué columna de `Comparacion.md` queda vacía en cada marco, y por qué?
  *Pista:* parte 4, «Las celdas vacías» y la primera parte de la tabla; en `Comparacion.md`, la sección «Las celdas vacías». Separá las vacías por familia de las vacías por el enunciado.
- ¿Cuándo no aplica?
  *Pista:* parte 3, el párrafo de C1, la última frase; y la regla «Si alcanza una función, no se usa un agente» de [T-N11.2.1](#t-n11-2-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Memoria: sí» | «Memoria: `SQLiteSession("inspeccion-1")`; la sesión pasa de 4 a 8 elementos entre la tarea 1 y la 2 (`02-Agents-SDK/SALIDA.md`)» |
| Una celda vacía sin explicación | «—», y debajo, por qué: lo hace otro (el agente de código) o el enunciado no lo pide (un solo agente) |
| «Versión: la última» | «`openai-agents` 0.26.2, corrida del 2026-12-09» |
| «Cuándo conviene: es el más usado» | «Cuándo conviene: para escribir tu propio bucle con pocas piezas y pasar el trabajo entre agentes; criterio de esta guía, sacado de [T-N11.4.2](#t-n11-4-2)» |
| La fila de Agent OS con los archivos que promete su README | La fila con lo que dejó la corrida en esa etiqueta, y lo que dice el script, rotulado «leído, no corrido» |

**Antipatrones.**
- **La tabla como ranking.** Ordenar las filas «de mejor a peor» borra la diferencia entre familias.
- **Rellenar las celdas vacías.** Poner «herramientas del agente» en la columna herramienta de BMAD oculta la señal de familia.
- **Celdas sin fuente.** Una celda que no remite a un archivo ni a una línea de una corrida es opinión; si no sale de una corrida, dice SIN VERIFICAR.
- **Comparar tiempos.** Los segundos de cada `SALIDA.md` no son del marco: son del modelo, la máquina y el número de llamadas.

**Puntos clave.**
- Una fila por marco, una columna por pieza, y cada celda con su fuente.
- Las celdas vacías dicen a qué familia pertenece el marco o qué no pidió el enunciado.
- Las verificaciones de las dos familias no se suman: una corrió las tareas, la otra se instaló.
- «Cuándo conviene» es criterio, no medida.
- La tabla compara piezas, no calidad ni velocidad.

#### 7. Anexo

**La fila que completa el lector.** `Comparacion.md` no es plantilla: es un ejemplo. Su fila vacía, «Tu fila», es la que se usa en la evaluación del capítulo, y se comenta aquí. Cómo se usa (criterio de esta guía): elegís un marco distinto del que elegiste en la evaluación de [U-N11.4](#u-n11-4) y del que instalaste en [U-N11.5](#u-n11-5); tapás su fila en la tabla; la completás desde su `SALIDA.md` y sus archivos; y después la comparás con la de `Comparacion.md` ante un compañero, que marca cada celda que no tenga fuente.

```markdown
| Marco | Agente | Herramienta | Orquestación | Memoria | Skill | Archivos que deja | Se apoya en | Versión | Cuándo conviene |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| <nombre> | <…> | <…> | <…> | <…> | <…> | <…> | <…> | <…> | <una frase, con su motivo> |

Fuente de cada celda: <columna: ruta del archivo o línea de la SALIDA.md; o SIN VERIFICAR>
```

| Columna | Pregunta que la completa |
| --- | --- |
| Marco | ¿Qué marco es, y de qué familia: construir u organizar? |
| Agente | ¿Qué objeto o archivo es el agente? Si es el agente de código donde se instala, «—» y por qué |
| Herramienta | ¿Cómo se declara una herramienta? Si el marco no las define, «—» |
| Orquestación | ¿Quién le pasa el trabajo a quién? Si hay un solo agente, «—» y lo que corre el bucle |
| Memoria | ¿Dónde queda la conversación entre una tarea y otra? ¿Qué muestra la corrida (mensajes o elementos antes y después)? |
| Skill | ¿Qué empaqueta instrucciones para que el agente las lea? |
| Archivos que deja | ¿Qué queda en el repositorio después de la corrida o de la instalación? |
| Se apoya en | ¿Qué capa de abajo usa: otra biblioteca, una API, una CLI? |
| Versión | ¿Con qué etiqueta o versión se repite, y en qué fecha corrió? |
| Cuándo conviene | ¿Para qué problema, en una frase, y por qué? Va rotulada como criterio propio |

**Lista de verificación.**
- [ ] Cada celda remite a un archivo o a una línea de la `SALIDA.md`, o dice SIN VERIFICAR.
- [ ] Cada «—» tiene su motivo debajo de la tabla.
- [ ] La versión es fija y tiene fecha.
- [ ] «Cuándo conviene» es una frase con motivo, rotulada como criterio.
- [ ] La fila no dice «PASA» ni «NO PASA»: eso va en la lista de verificaciones, separada por familia.
- [ ] Un compañero la comparó con la fila de `Comparacion.md` y marcó las diferencias.

**Fuentes.** EJ-N11.16, `Ejemplos/04-Agentes/Comparacion.md` (2026-12-09), y las `SALIDA.md` de `01-LangChain/`, `02-Agents-SDK/`, `03-Agent-Framework/`, `04-BMAD/`, `05-Agent-OS/` y `06-Agent-Skills/` (corridas del 2026-12-09). Agent OS, repositorio público, el script de instalación consultado el 2026-12-09: [en la etiqueta `v3.0.0`](https://github.com/buildermethods/agent-os/blob/v3.0.0/scripts/project-install.sh) y [en el commit `e892e61`](https://github.com/buildermethods/agent-os/blob/e892e61d322759165e7d9173e92c1010406c9f4d/scripts/project-install.sh), de la rama `main`, donde el perfil tampoco trae estándares. Las fuentes de cada marco, en la parte 7 de su sección.

<a id="t-n11-6-3"></a>
### T-N11.6.3 Herramienta frente a skill en el mismo caso

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2, E7 · Ejemplos: EJ-N11.10, EJ-N11.11 y EJ-N11.12 (AC, construidos y corridos; ver [U-N11.4](#u-n11-4)) frente a EJ-N11.15 (AC, construido y corrido sin modelo; ver [T-N11.5.3](#t-n11-5-3)); EJ-N11.16 (ver [T-N11.6.2](#t-n11-6-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir, sobre una misma operación (registrar un bacheo), la herramienta que el modelo pide y el código ejecuta de la skill que el agente lee y sigue; a decir quién hace cumplir cada regla en cada caso; y a decidir cuál conviene para una operación nueva.

**Qué se necesita.** [T-N11.1.2](#t-n11-1-2) (herramienta) y [T-N11.3.1](#t-n11-3-1) (skill); haber visto una corrida de un marco de construir ([U-N11.4](#u-n11-4)) y las skills de EJ-N11.15 ([T-N11.5.3](#t-n11-5-3)).

Registrar un bacheo aparece dos veces en la guía. En la familia de construir es `registrar_bacheo`, una función del programa con tres argumentos: el modelo la pide y el código la ejecuta, valida las reglas y escribe el inventario. En Agent Skills es `registrar-bacheo/SKILL.md`, un procedimiento en seis pasos que el agente de código lee y cumple con sus propias herramientas. Las dos resuelven la misma tarea, pero no reparten igual el trabajo: en la función, la regla la hace cumplir el código aunque el modelo se equivoque; en la skill, la regla es una instrucción y se cumple si el agente la sigue. Es la prueba de identificación de [U-N11.1](#u-n11-1) y [U-N11.3](#u-n11-3) aplicada a un caso.

#### 2. Definición

**Pregunta: las de [T-N11.1.2](#t-n11-1-2) («¿Cómo hace el modelo algo que el texto solo no hace, como leer una base o guardar un dato?») y [T-N11.3.1](#t-n11-3-1) («¿Cómo se escribe una vez un procedimiento que el agente sigue cada vez que la tarea lo pide?»), respondidas sobre la misma operación.**

Esta sección no tiene pregunta propia: aplica esas dos a la tarea 2 del enunciado común.

**Respuesta: registrar un bacheo es, en la familia de construir, una herramienta que el modelo pide con tres argumentos y el código ejecuta y valida; en Agent Skills, unas instrucciones que el agente lee y ejecuta con sus propias herramientas, validando él mismo.**

Resuelve la confusión más común entre los dos conceptos: pensar que una skill es «una herramienta escrita en texto». No lo es. La herramienta es código que corre fuera del modelo: «el modelo pide, la aplicación ejecuta» (`AIL` §4.2, L807). La skill es contexto: el agente la lee y decide cómo cumplirla. La diferencia se ve en tres preguntas sobre la misma operación:
- **Qué decide el modelo.** Con la herramienta, sólo los argumentos: tramo, progresiva y área. Con la skill, todo: leer el archivo, validar, pedir confirmación, escribir.
- **Quién hace cumplir las reglas.** Con la herramienta, el código: rechaza el tramo que no existe, la progresiva fuera del tramo y el área no positiva, y no escribe nada. Con la skill, el agente, si sigue el paso 2.
- **Quién pone lo que el modelo no debe inventar.** Con la herramienta, el código pone `id`, `fechaAlta` y `autorAlta`; el autor sale de la configuración y el modelo no lo ve. Con la skill, el agente, que tiene que preguntar quién hizo el pedido si no lo sabe (paso 4 del `SKILL.md`, en [T-N11.5.3](#t-n11-5-3)).

**Qué no es:**
- **No son dos formatos de lo mismo.** Cambiar la skill por la función, o al revés, cambia quién garantiza la regla.
- **No es «la skill es más débil».** La skill sirve donde no hay un programa propio: cualquier agente de código que lea el formato puede usarla, y el procedimiento queda escrito y versionado. La función sirve donde el agente vive dentro de un programa que se entrega.
- **No es la elección del mecanismo de [T-N11.3.3](#t-n11-3-3), entera.** Aquélla elige entre ocho mecanismos para fijar un comportamiento de un agente de código; ésta compara dos, sobre una operación que escribe datos.

La regla de fondo es la de [T-N11.3.3](#t-n11-3-3), tomada de CG-GEN, la guía general de Claude de Lab-Documentos (L233-L235): lo que debe valer siempre y sin excepción va en un *hook*, la orden que el agente de código ejecuta solo ante un evento; una norma extensa que aplican ciertos roles, en una skill. En un programa propio, lo que debe valer siempre lo hace cumplir el código de la herramienta; en un agente de código, un hook ([T-N11.3.3](#t-n11-3-3)). Una skill, sola, no lo garantiza (criterio de esta guía, sobre esa regla).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta también existe en las dos formas: `consultar_defectos` y `consultar-bacheos/SKILL.md`. Como sólo lee, la diferencia pesa menos: una respuesta equivocada no cambia datos | — |
| E2 | El alta con reglas es donde la diferencia pesa: con la herramienta, un dato inválido no llega al inventario aunque el modelo lo pida; con la skill, depende del agente | — |
| E3 a E6 | No aplica: la guía 4 trabaja sin la aplicación | — |
| E7 | Al organizar el trabajo de un agente de código sobre el repositorio, el procedimiento de registrar es una skill; si la regla tiene que valer siempre, se suma un hook | — |

#### 4. Ejemplos concretos

**EJ-N11.10 a EJ-N11.12 (ver [U-N11.4](#u-n11-4)) frente a EJ-N11.15 (ver [T-N11.5.3](#t-n11-5-3)).** De ellos, esta sección usa la operación de registrar en sus dos formas y las líneas de las corridas que muestran quién hizo qué. El contraste completo está en `Comparacion.md`, «Registrar: una función o unas instrucciones» (EJ-N11.16).

**La herramienta, en MAF** (fragmento de `03-Agent-Framework/src/EJ-N11.12.Asistente/HerramientasMaf.cs`; el archivo entero, en [T-N11.4.3](#t-n11-4-3)). Lo que el modelo ve es el nombre, la descripción y los tres parámetros:

```csharp
[Description("Anota un bacheo nuevo, en estado Detectado. La fecha y el autor los pone el sistema.")]
public string RegistrarBacheo(
    [Description("Código del tramo, tal como figura en el inventario.")] string tramo,
    [Description("Dónde está el bacheo, en km (número con punto decimal, por ejemplo 3.2).")] double progresiva_km,
    [Description("El área en m² (número con punto decimal, por ejemplo 0.6).")] double area_m2) =>
    inventario.RegistrarBacheo(tramo, progresiva_km, area_m2);
```

Lo que el modelo no ve es la validación, en `Inventario.cs` (fragmento; la misma regla está en `inventario.py`, el mismo archivo en `01-LangChain/` y en `02-Agents-SDK/`):

```csharp
if (t is null)
    salida = new() { ["error"] = $"El tramo {tramo} no está en el inventario. No se registró nada." };
else if (progresivaKm < (double)t["progresivaOrigenKm"]! || progresivaKm > (double)t["progresivaDestinoKm"]!)
    salida = new() { ["error"] = $"La progresiva {progresivaKm} está fuera del tramo {tramo} (km {t["progresivaOrigenKm"]} a km {t["progresivaDestinoKm"]}). No se registró nada." };
else if (areaM2 <= 0)
    salida = new() { ["error"] = "El área tiene que ser mayor que cero. No se registró nada." };
```

y el autor, que no es un parámetro: `_autor` sale de la variable de entorno `INSPECTOR` (`Program.cs`, L31).

**La skill** (fragmento de `06-Agent-Skills/registrar-bacheo/SKILL.md`, el paso 2; el archivo entero, con los pasos que piden los datos y escriben el registro, en [T-N11.5.3](#t-n11-5-3)):

```markdown
2. **Las reglas.** Leé `datos/inventario.json` y comprobá las reglas de `references/formato-del-registro.md`: el tramo existe, la progresiva está dentro del tramo y el área es mayor que cero. Si una falla, no escribas nada: decí cuál falló y por qué.
```

Las mismas tres reglas están en los dos lados. Lo que cambia es quién las ejecuta:

```mermaid
flowchart LR
  subgraph C["Construir: la herramienta"]
    M1["modelo<br/>decide 3 argumentos"] -->|"pide registrar_bacheo"| K["código<br/>valida, pone id, fecha y autor,<br/>escribe inventario.json"]
    K -->|"resultado o error"| M1
  end
  subgraph S["Agent Skills: la skill"]
    A["agente de código<br/>lee SKILL.md"] --> V["valida las reglas<br/>(paso 2)"] --> P["pide confirmación<br/>(paso 3)"] --> W["escribe inventario.json<br/>con sus herramientas (paso 4)"]
  end
```

**Lo que mostraron las corridas, de un lado.** En la familia de construir, el código rechazó tres datos inválidos, uno en cada marco, y no escribió nada. Las líneas `[código]` de cada `SALIDA.md`:

```text
[código] registrar_bacheo(tramo='el mismo tramo', progresiva_km=3.2, area_m2=0.6) -> {"error": "El tramo el mismo tramo no está en el inventario. No se registró nada."}
[código] registrar_bacheo(tramo='RN99990020', progresiva_km=32.0, area_m2=0.6) -> {"error": "La progresiva 32.0 está fuera del tramo RN99990020 (km 0 a km 12.5). No se registró nada."}
[código] registrar_bacheo(tramo: "T-12", progresivaKm: 3.2, areaM2: 0.6) -> {"error":"El tramo T-12 no está en el inventario. No se registró nada."}
```

(De `01-LangChain/SALIDA.md`, corrida sin memoria; `02-Agents-SDK/SALIDA.md`, corrida con el km 32; `03-Agent-Framework/SALIDA.md`, corrida de MAF con la falla.) El modelo pidió un dato inválido las tres veces; el inventario quedó igual las tres veces, y el verificador lo confirmó con «hay 0 bacheos nuevos» en las tres.

Y una advertencia del mismo lado: **pedir no es ejecutar**. En la primera corrida de SK, sin el eslabón `UseKernelFunctionInvocation()`, el modelo pidió la función y nadie la ejecutó: no hubo ninguna línea `[código]` y la respuesta llegó vacía (`03-Agent-Framework/SALIDA.md`, «La primera corrida de SK»). La herramienta garantiza la regla sólo si el programa la ejecuta.

**Lo que mostraron las corridas, del otro.** De la skill se probó la forma y la instalación: pasa el verificador de forma de EJ-N11.8 y la CLI `skills` 1.9.1 la instala en `.agents/skills/` con un enlace en `.claude/skills/` (`06-Agent-Skills/SALIDA.md`, «Resultado»). **Que un agente la siga y resuelva la tarea 2: SIN VERIFICAR**; pide una sesión con un agente de código y un modelo, que esta guía no corre (`06-Agent-Skills/SALIDA.md`, «Lo que no se comprobó»). La misma CLI lo advierte al terminar la instalación: «Review skills before use; they run with full agent permissions» (las skills corren con todos los permisos del agente).

**Quién hace cada parte** (de `Comparacion.md`, «Registrar: una función o unas instrucciones»):

| Qué | En la familia de construir (`registrar_bacheo`) | En Agent Skills (`registrar-bacheo/SKILL.md`) |
| --- | --- | --- |
| Qué decide el modelo | Tres argumentos: tramo, progresiva y área | Todo: lee el archivo, valida, pide confirmación, escribe |
| Quién valida las reglas | El código: rechazó `'el mismo tramo'`, el km 32 y `T-12` | El agente, siguiendo el paso 2 y `references/formato-del-registro.md` |
| Quién pone `id`, `fechaAlta` y `autorAlta` | El código; el autor sale de `INSPECTOR` y el modelo no lo ve | El agente, que pregunta quién hizo el pedido si no lo sabe |
| Quién escribe `inventario.json` | El código | El agente, con sus propias herramientas |
| Qué se probó | Las dos tareas, con el verificador | La forma y la instalación; que un agente la siga: SIN VERIFICAR |

En las dos formas, la prueba es la misma: el inventario después de la tarea, no lo que el asistente dice que hizo ([T-N11.6.1](#t-n11-6-1), parte 4).

#### 5. Preguntas guía

- Hay que agregar la operación «marcá como reparado el bacheo del km 7,4». ¿La escribirías como herramienta o como skill en cada familia? ¿Quién comprobaría que ese bacheo existe y está `Detectado`?
  *Pista:* parte 2, las tres preguntas de la respuesta; parte 4, el último caso borde de `registrar-bacheo` en [T-N11.5.3](#t-n11-5-3).
- Un compañero dice: «la skill valida la progresiva igual que la función, así que da lo mismo». ¿Qué le contestás, con qué corrida y con qué línea de qué `SALIDA.md`?
  *Pista:* parte 4, «Lo que mostraron las corridas», de los dos lados.
- ¿Por qué `registrar_bacheo` no tiene un parámetro `autor`? ¿Qué podría pasar si lo tuviera?
  *Pista:* parte 4, el fragmento de `Inventario.cs` y el párrafo que le sigue; parte 2, la tercera pregunta.
- En una corrida, el modelo pidió `registrar_bacheo` con argumentos correctos y el inventario no cambió. ¿Qué buscás primero?
  *Pista:* parte 4, «pedir no es ejecutar», la primera corrida de SK.
- ¿Cuándo no aplica?
  *Pista:* parte 3, E3 a E6; y [T-N11.2.1](#t-n11-2-1), la regla de no usar un agente cuando alcanza una función.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La skill registra el bacheo» | «El agente de código, siguiendo la skill, registra el bacheo con sus herramientas» |
| «Agregué la regla del área a la skill: ya no se pueden cargar áreas negativas» | «La regla está en la skill; para que valga siempre está en el código de la herramienta (construir) o en un hook (agente de código)» |
| El autor como argumento que el modelo completa | El autor lo pone el código desde la configuración |
| «Funciona»: la herramienta aparece en la lista de herramientas ofrecidas | «Funciona»: hay una línea `[código]` con su resultado y el inventario cambió |
| La skill dada por probada porque se instaló | La instalación, probada; que un agente la siga, SIN VERIFICAR hasta una sesión |

**Antipatrones.**
- **Confiar en la instrucción para lo que debe valer siempre.** Una skill es contexto: el agente puede no seguirla.
- **Dejar que el modelo decida lo que no le corresponde.** Fecha, autor e identificador no son argumentos.
- **Dar por ejecutada una herramienta porque el modelo la pidió.** Sin el eslabón que la ejecuta, el pedido no hace nada.
- **Instalar una skill que escribe datos sin leerla.** Corre con todos los permisos del agente.

**Puntos clave.**
- La herramienta es código que el modelo pide; la skill es un texto que el agente lee.
- Con la herramienta, el código hace cumplir la regla; con la skill, el agente, si la sigue.
- Lo que el modelo no debe inventar (fecha, autor, identificador) lo pone el código o se pregunta.
- La prueba, en las dos formas, es el estado que queda, no lo que el asistente dice.

#### 7. Anexo

**La decisión «herramienta o skill», comentada.** El artefacto de esta sección es una decisión con su motivo, para una operación del caso. No hay archivo de plantilla en la carpeta de la guía: la ficha se comenta aquí.

```markdown
# Herramienta o skill: <operación>

Operación: <qué hace, en una frase> · Familia: <construir | organizar>
¿Escribe datos?: <sí | no>

| Pregunta | Respuesta |
| --- | --- |
| ¿Qué decide el modelo? | <…> |
| ¿Qué reglas tienen que valer siempre? | <…> |
| ¿Quién las hace cumplir? | <el código de la herramienta | un hook | el agente, siguiendo la skill> |
| ¿Qué datos no debe inventar el modelo, y quién los pone? | <…> |
| ¿Cómo se prueba? | <el estado que queda: archivo, base, verificador> |

Decisión: <herramienta | skill | skill con hook>, porque <motivo>.
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué hace, sobre qué dato del caso? |
| Familia | ¿El agente vive dentro de mi programa o es un agente de código que trabaja sobre el proyecto? |
| ¿Escribe datos? | ¿Cambia algo que otro va a leer después? |
| Qué decide el modelo | ¿Qué parte queda a criterio del modelo: los argumentos, o el procedimiento entero? |
| Reglas que valen siempre | ¿Qué no puede pasar nunca, aunque el modelo se equivoque? |
| Quién las hace cumplir | ¿Código, hook o instrucción? |
| Datos que no se inventan | ¿Fecha, autor, identificador? ¿De dónde salen? |
| Cómo se prueba | ¿Qué se mira después, que no sea el texto del asistente? |

**Lista de verificación.**
- [ ] La operación dice si escribe datos.
- [ ] Cada regla que debe valer siempre tiene quién la hace cumplir, y no es sólo una instrucción.
- [ ] El modelo no decide fecha, autor ni identificador.
- [ ] La prueba mira el estado que queda.
- [ ] Lo que no se corrió dice SIN VERIFICAR.

**Fuentes.** EJ-N11.12, `Ejemplos/04-Agentes/03-Agent-Framework/` (`src/EJ-N11.12.Asistente/HerramientasMaf.cs`, `Inventario.cs`, `Program.cs` y `SALIDA.md`); EJ-N11.10, `01-LangChain/` (`inventario.py` y `SALIDA.md`); EJ-N11.11, `02-Agents-SDK/SALIDA.md`; EJ-N11.15, `06-Agent-Skills/` (`registrar-bacheo/SKILL.md`, `references/formato-del-registro.md` y `SALIDA.md`); EJ-N11.16, `Comparacion.md`. Todas las corridas, del 2026-12-09. Lab-Documentos, repositorio público, revisión `19fa5b9`: `AIL`, §4.2, L807; `CG-GEN` (`Guides/IA/Claude-Guide/General-Guide.md`), L233-L235.
