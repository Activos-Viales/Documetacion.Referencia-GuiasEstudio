# Plantilla · Mapa conversacional de un asistente

El mapa conversacional dice, antes de escribir código, **qué hace la persona con el producto, qué le toca contestar al asistente, con qué palabras le van a preguntar y a qué lugares puede llevarla**. Tiene cuatro tablas, que se llenan en este orden porque cada una se alimenta de la anterior, y una batería inicial que las pone a prueba.

Sale de las plantillas A.1 a A.4 de la guía de diseño conversacional de Lab-Documentos (`Guides/IA/Dot-Net-Integration-AI-Layer-Guide/Conversational-Design-Framework-Guide.md`, Anexo A), adaptadas a un asistente que vive dentro de un panel. Las tablas son Markdown a propósito: se versionan junto al producto y se revisan como cualquier cambio.

**Regla común a las cuatro tablas:** una fila es una decisión. Si en una celda tenés que escribir «depende», la fila son dos.

**Quién llena y quién aprueba.** Son funciones, no puestos: en un trabajo práctico una misma persona puede llenar todo. Lo que conviene sostener es que quien aprueba no sea quien escribió.

```mermaid
flowchart LR
  A["1. Inventario<br/>tareas y pantallas"] --> B["2. Anillos<br/>qué le toca al asistente"]
  B --> C["3. Glosario<br/>palabras y sinónimos"]
  B --> D["4. Destinos<br/>pantallas y herramientas"]
  C --> E["5. Batería inicial<br/>preguntas literales"]
  D --> E
  E -. "una pregunta sin fila mueve el mapa" .-> B
```

## Índice

- [1. Inventario de tareas y pantallas](#1-inventario-de-tareas-y-pantallas)
- [2. Mapa de anillos](#2-mapa-de-anillos)
- [3. Glosario y sinónimos](#3-glosario-y-sinónimos)
- [4. Catálogo de destinos y herramientas](#4-catálogo-de-destinos-y-herramientas)
- [5. Batería inicial](#5-batería-inicial)

## 1. Inventario de tareas y pantallas

**Para qué.** Listar lo que la persona hace con el producto, en sus palabras, y dónde lo hace hoy. Es la materia prima del mapa de anillos.

| Columna | Qué va |
| --- | --- |
| Id | `T-nn`, estable: no se renumera |
| Tarea (en palabras de quien la hace) | Verbo y objeto, entre comillas, como lo diría la persona; nunca un endpoint ni una clase |
| Rol | Quién la hace, con los roles del producto |
| Pantalla o ruta | Dónde se hace hoy; *pendiente* si todavía no existe |
| Frecuencia | Alta, media o baja, o la cuenta si hay datos |
| Fuente | De dónde sale la fila: historia, recorrido del panel, soporte, entrevista |
| Estado | Hoy · con fecha · no se hará |

| Id | Tarea | Rol | Pantalla o ruta | Frecuencia | Fuente | Estado |
| --- | --- | --- | --- | --- | --- | --- |
| T-__ | | | | | | |

**Terminado cuando:** están las tareas más frecuentes; cada fila tiene fuente; ninguna tarea está escrita con vocabulario interno, y las que el producto no hace están marcadas *no se hará* (van a la lista de no promesas de la tabla 2).

## 2. Mapa de anillos

**Para qué.** Decidir, intención por intención, si al asistente le toca operar, explicar, orientar o rechazar. Es el contrato del asistente: **lo que no está en el mapa no se construye ni se acepta.**

Los cuatro anillos, de adentro hacia afuera:

| Anillo | Qué logra la persona | Qué hace el asistente |
| --- | --- | --- |
| 1 · Operar el producto | Hacer una tarea o conocer un dato suyo | Da pasos, cifras reales y un enlace a la pantalla de la acción |
| 2 · Entender el dominio | Comprender un concepto sin el cual no puede operar | Define el término y lo ata a la pantalla donde aparece |
| 3 · Lo de al lado | Saber a dónde ir con algo vecino al producto | Orienta y deriva, sin inventar el procedimiento ajeno |
| Afuera | Saber que esto no se responde acá | Rechaza con amabilidad y da dos o tres ejemplos de lo que sí |

El anillo se elige por **lo que la persona logra con la respuesta**, no por el tema: «¿cuántos bacheos tiene este tramo?» es del anillo 1 y «¿qué es un bacheo?», del 2. Si la respuesta haría el trabajo de la persona (decidir por ella, opinar), va afuera.

| Columna | Qué va |
| --- | --- |
| Id | `I-nn`, estable: la batería apunta a este id |
| Intención | Lo que la persona quiere lograr, en una frase |
| Anillo | 1, 2, 3 o afuera |
| Riesgo | leer · actuar · irreversible |
| Roles | Para quién vale la fila |
| Respuesta que le toca | Anillo 1: pasos, dato y destino; anillo 2: el término explicado; anillo 3: la derivación; afuera: el rechazo con ejemplos |
| Destinos | Ids de la tabla 4 (`D-nn`, `H-nn`) que usa la respuesta, o «—» |
| Tareas | `T-nn` de la tabla 1 de donde sale la fila, o «—» |
| No promete | Qué no se dice aunque se pida |

| Id | Intención | Anillo | Riesgo | Roles | Respuesta que le toca | Destinos | Tareas | No promete |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| I-__ | | | | | | | | |

**Lista de no promesas,** al pie de la tabla: una línea por cosa que el producto no hace y que alguien va a pedir, con lo que el asistente ofrece en su lugar.

**Terminado cuando:** toda tarea de la tabla 1 que no esté marcada *no se hará* tiene al menos una fila; menos del 20 % de la batería inicial queda sin una fila única; la lista de no promesas existe y la aprobó quien decide sobre el producto.

## 3. Glosario y sinónimos

**Para qué.** Que el asistente entienda las palabras de quien recién empieza y le enseñe las del producto.

| Columna | Qué va |
| --- | --- |
| Id | `G-nn`, estable |
| Palabra de la persona | Cómo lo dice quien pregunta |
| Término del sistema | Cómo lo llama el producto, con la palabra exacta de la pantalla o del catálogo |
| Definición llana | Una frase, sin explicar jerga con jerga |
| Pantalla | Dónde aparece el término |
| Anillo | En qué anillo se explica (casi siempre el 2) |
| Sinónimos (clase · fuente) | Cada sinónimo con su clase y de dónde salió |
| Primera vez | Si el asistente explica el término la primera vez que aparece **en la conversación** (no por persona: no se guarda quién vio qué) |
| Aclaración si es ambiguo | La pregunta que hace antes de contestar, cuando la palabra tiene dos sentidos |

*Clase del sinónimo:* **equivalente** (se trata igual), **cercano** (se acepta y se aclara en la respuesta), **falso amigo** (se aclara antes de contestar).

| Id | Palabra de la persona | Término del sistema | Definición llana | Pantalla | Anillo | Sinónimos (clase · fuente) | Primera vez | Aclaración si es ambiguo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| G-__ | | | | | | | | |

**Terminado cuando:** cada término que usan las respuestas de la tabla 2 está acá; cada sinónimo tiene clase y una fuente real (soporte, entrevista, recorrido), no inventada por quien diseña; los términos con dos sentidos tienen su pregunta de aclaración.

## 4. Catálogo de destinos y herramientas

**Para qué.** La lista cerrada de lugares a los que el asistente puede llevar (`D-nn`) y de datos que puede traer (`H-nn`). **El modelo no inventa rutas ni cifras: el código elige de esta lista y arma los argumentos.**

| Columna | Qué va |
| --- | --- |
| Id | `D-nn` (destino) o `H-nn` (herramienta) |
| Qué resuelve | La intención de la tabla 2 |
| Pantalla o herramienta | Ruta de la pantalla, o nombre y parámetros de la herramienta; para una derivación, «derivación» y a quién |
| Argumentos que arma el código | Qué valores pone el código en la ruta o en la llamada, y de dónde los saca |
| Permiso requerido | Rol o permiso; se revisa al armar el enlace y otra vez al abrirlo |
| Qué devuelve | Para una herramienta: campos, unidad y qué cuenta (la nota de métrica) |
| Si falta | Qué dice el asistente cuando no hay dato o no hay permiso |
| Estado | publicado · pendiente |

| Id | Qué resuelve | Pantalla o herramienta | Argumentos que arma el código | Permiso | Qué devuelve | Si falta | Estado |
| --- | --- | --- | --- | --- | --- | --- | --- |
| D-__ | | | | | | | |

**Terminado cuando:** cada intención del anillo 1 tiene su herramienta o su destino; **ningún destino *pendiente* aparece en una respuesta**; el permiso de cada fila se prueba en la aceptación.

## 5. Batería inicial

**Para qué.** Poner el mapa a prueba con preguntas escritas como las escribiría la persona, antes de construir nada. No es todavía la batería de aceptación (esa suma la respuesta esperada con sus formas aceptadas, el criterio firmado y las corridas): es la prueba de que el mapa alcanza.

| Columna | Qué va |
| --- | --- |
| Id | `B-nn` |
| Pregunta | Literal, entre comillas, con los errores y las palabras de quien pregunta |
| Rol | Quién pregunta |
| Clase | respondible · no sé · deriva · afuera |
| Fila del mapa | **Un solo** `I-nn` de la tabla 2; si caben dos, el mapa tiene un hueco |
| Destino esperado | El `D-nn` o `H-nn` que la respuesta usa, o «—» |

| Id | Pregunta | Rol | Clase | Fila del mapa | Destino esperado |
| --- | --- | --- | --- | --- | --- |
| B-__ | | | | | |

**Terminado cuando:** cada pregunta apunta a una sola fila; hay preguntas de «no sé» (el sistema no tiene el dato) y de «afuera»; ninguna pregunta espera un destino *pendiente*.
