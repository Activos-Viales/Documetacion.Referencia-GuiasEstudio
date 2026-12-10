---
doc_id: guia-01-arquitectura-net-clean-parte-3
doc_type: study-guide
title: "Guía 1 · Arquitectura .NET Clean · Parte 3 · La API"
version: 0.1.0
status: borrador
origin: ai-assisted
confidence: alta en lo capturado; media en lo rotulado como criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-10
audience: [desarrollador que recién empieza, practicante de la Tecnicatura en Programación]
prerequisites: ["Git y la base en contenedor (complemento de Entorno, U-N6.1 a U-N6.3)", "los datos del caso (01-Marco-De-Referencia/Caso-De-Estudio.md)"]
sdk_validado: "SDK 10.0.403, 10.0.400; Node.js 22.23.5, 24.18.1; PostgreSQL 18.7; PostGIS 3.7.0; Playwright 1.62.1; Android 13; WebView 94, 83, 155"
traces: [U-N3.1, U-N3.2, U-N3.3, U-N3.4, U-N3.5, U-N3.6, U-N3.7, T-N3.1.1, T-N3.1.2, T-N3.1.3, T-N3.1.4, T-N3.1.5, T-N3.2.1, T-N3.2.2, T-N3.2.3, T-N3.2.4, T-N3.3.1, T-N3.3.2, T-N3.3.3, T-N3.4.1, T-N3.4.2, T-N3.4.3, T-N3.4.4, T-N3.4.5, T-N3.5.1, T-N3.5.2, T-N3.5.3, T-N3.6.1, T-N3.6.2, EJ-N3.3, EJ-N3.2, EJ-N3.1, EJ-N1.20, EJ-N3.16, EJ-N3.6, EJ-N3.5, EJ-N3.4, EJ-N3.9, EJ-N3.8, EJ-N3.7, EJ-N3.11, EJ-N1.22, EJ-N3.10, EJ-N3.12, EJ-N4.12, EJ-N3.14, EJ-N3.13, EJ-N3.15, EJ-N2.11]
related: [Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md, Ejemplos/01-Clean/]
guia: 1
nucleos: [N3]
escenarios: [E1, E2, E3, E4, E5, E6, E7]
---

# Guía 1 · Arquitectura .NET Clean · Parte 3 · La API

<a id="indice"></a>
## Índice

- [U-N3.1 La API como adaptador de entrada](#u-n3-1)
  - [T-N3.1.1 HTTP y REST](#t-n3-1-1)
  - [T-N3.1.2 Endpoint con controladores](#t-n3-1-2)
  - [T-N3.1.3 Validación, códigos y ProblemDetails](#t-n3-1-3)
  - [T-N3.1.4 Minimal APIs: lo que Microsoft recomienda para proyectos nuevos](#t-n3-1-4)
  - [T-N3.1.5 DTO y su mapeo](#t-n3-1-5)
- [U-N3.2 El contrato: OpenAPI](#u-n3-2)
  - [T-N3.2.1 OpenAPI nativo de .NET 10](#t-n3-2-1)
  - [T-N3.2.2 Seguridad declarada](#t-n3-2-2)
  - [T-N3.2.3 El contrato en B y en C](#t-n3-2-3)
  - [T-N3.2.4 Esquema Bearer en Scalar](#t-n3-2-4)
- [U-N3.3 Autenticación](#u-n3-3)
  - [T-N3.3.1 Autenticación frente a autorización](#t-n3-3-1)
  - [T-N3.3.2 Cookie y token Bearer](#t-n3-3-2)
  - [T-N3.3.3 Sistema de identidad de la plataforma](#t-n3-3-3)
- [U-N3.4 Autorización por niveles](#u-n3-4)
  - [T-N3.4.1 `[Authorize]`, roles y políticas](#t-n3-4-1)
  - [T-N3.4.2 Seguro por defecto](#t-n3-4-2)
  - [T-N3.4.3 Niveles como políticas](#t-n3-4-3)
  - [T-N3.4.4 Autorización por recurso](#t-n3-4-4)
  - [T-N3.4.5 La misma política en el panel](#t-n3-4-5)
- [U-N3.5 Secretos y configuración](#u-n3-5)
  - [T-N3.5.1 Qué es un secreto](#t-n3-5-1)
  - [T-N3.5.2 Variables de entorno y Secret Manager](#t-n3-5-2)
  - [T-N3.5.3 Opciones tipadas](#t-n3-5-3)
- [U-N3.6 Identidad en la trazabilidad](#u-n3-6)
  - [T-N3.6.1 Autor desde `ClaimsPrincipal`](#t-n3-6-1)
  - [T-N3.6.2 Cuentas separadas](#t-n3-6-2)
- [U-N3.7 Lo que no hace falta todavía](#u-n3-7)

<a id="u-n3-1"></a>
## U-N3.1 La API como adaptador de entrada

Marca PPS: esencial (DoD 3) · [T-N3.1.4](#t-n3-1-4), opcional

**Qué es.** Hasta aquí, el alta de un tramo sólo la puede pedir un programa que tenga el caso de uso en su propio código: la prueba unitaria de [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5). El panel, una prueba de integración o la app de la cuadrilla no comparten ese código: llegan por la red. Esta unidad pone una puerta HTTP delante del caso de uso, la API, que traduce lo que llega al Command, llama al caso de uso y traduce el resultado a una respuesta, sin decidir ninguna regla. También decide qué campos del tramo salen por esa puerta. El contrato publicado de la API (OpenAPI) se trata en [U-N3.2](#u-n3-2), y quién puede llamar, en [U-N3.3](#u-n3-3) y [U-N3.4](#u-n3-4).

**Para quién.** El practicante que construye la porción del tramo (E1) y después la del bacheo (E2), en el compromiso de la PPS (C3); con el desarrollo tradicional o con SDD (C1), porque la API es la misma. Lo necesita también quien escribe el panel ([U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)) y quien prueba la API ([U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3), guía 2). E1 a E7 son los escenarios del caso; C1 a C5, los contextos que cambian la respuesta, e I0 a I7, los incrementos en que se construye; los define el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos) e [incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Exponer el alta y la consulta del tramo con un controlador que responde 201, 200, 400, 404 y 422 según el caso, sin la regla adentro, y publicar un contrato de salida propio, distinto de la entidad. Se comprueba con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla», con las pruebas de la API de EJ-N3.3 y EJ-N3.16 en verde, y respondiendo la pregunta identificadora de [T-N3.1.2](#t-n3-1-2) y la de [T-N3.1.3](#t-n3-1-3).

**Qué hay que saber antes.**
- [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, el caso de uso con su Command y su prueba sin base): el controlador lo llama tal cual.
- [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (guía 1, la inyección de dependencias): el controlador recibe el caso de uso por su constructor.
- [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, `Program.cs` y el contenedor de servicios): las dos mitades del arranque, donde se registran los controladores.
- [U-N2.7](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) y [U-N2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) (guía 1, el modelo y las migraciones): el ejemplo trae la base del tramo ya migrada; aquí sólo se usa.
- Levantar PostgreSQL en un contenedor ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), complemento de Entorno), para las pruebas con base.
- Las historias HC-2 y HC-3 y el diccionario del tramo: se dan hechos en `Caso-De-Estudio.md` (§3.2 y §4.3); las historias se aprenden a escribir en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Temas.** [T-N3.1.1 HTTP y REST](#t-n3-1-1) · [T-N3.1.2 Endpoint con controladores](#t-n3-1-2) · [T-N3.1.3 Validación, códigos y ProblemDetails](#t-n3-1-3) · [T-N3.1.4 Minimal APIs: lo que Microsoft recomienda para proyectos nuevos](#t-n3-1-4) · [T-N3.1.5 DTO y su mapeo](#t-n3-1-5)

<a id="t-n3-1-1"></a>
### T-N3.1.1 HTTP y REST

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: ninguno propio; usa los pedidos capturados de EJ-N3.3 (ver [T-N3.1.2](#t-n3-1-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer y a escribir un pedido HTTP a la API del tramo: qué parte nombra la cosa, qué parte dice qué hacer con ella, qué viaja en el cuerpo y qué dice el número de la respuesta.

**Qué se necesita.** Haber usado alguna vez una página web, y saber qué es un objeto con propiedades en C# ([U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)).

El panel, una prueba y otro programa le van a pedir lo mismo al servidor: «guardá este tramo», «dame aquel». Si cada uno lo pidiera a su manera, el servidor necesitaría una puerta por cliente. HTTP es el idioma que ya hablan todos, y REST es una forma de usarlo para que la API se lea igual de una operación a la otra. Esta sección da las palabras que usan las cuatro siguientes. No enseña a diseñar una API grande: da una definición práctica para empezar, y dice qué no cubre.

#### 2. Definición

**Si el panel, una prueba y otro programa piden lo mismo, ¿qué idioma común usan?**

**Respuesta: HTTP, un protocolo de pedido y respuesta: el cliente manda un pedido a una dirección y el servidor contesta con un número y, a veces, un cuerpo.**

Resuelve que clientes escritos en lenguajes distintos (C# en las pruebas, el navegador en el panel, la app móvil de la guía 7) usen la misma puerta. **Qué no es:** una llamada a un método de C#. El cliente no conoce `AltaDeTramoHandler` ni sus tipos: sólo conoce la dirección, el verbo y el texto que manda. Si cambia el nombre de una clase de C#, el cliente no se entera; si cambia la dirección, deja de funcionar.

**¿Qué parte del pedido nombra la cosa sobre la que se actúa?**

**Respuesta: el recurso, identificado por su dirección (URI): `/api/tramos` es la colección de tramos y `/api/tramos/{id}` es un tramo.**

«The target of an HTTP request is called a "resource"» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-3.1), §3.1). **Qué no es:** una tabla de la base. El recurso «tramo» de la API no tiene por qué tener las mismas columnas que la tabla `Tramos`; qué campos muestra lo decide [T-N3.1.5](#t-n3-1-5). Tampoco es una acción: `/api/crearTramo` mezcla el recurso con lo que se quiere hacer, y esa parte la dice el verbo.

**¿Qué parte del pedido dice qué hacer con el recurso?**

**Respuesta: el verbo (en HTTP, el método): `GET` pide una representación y `POST` le entrega datos al recurso para que los procese.**

«The GET method requests transfer of a current selected representation for the target resource» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.3.1), §9.3.1); «The POST method requests that the target resource process the representation enclosed in the request according to the resource's own specific semantics» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.3.3), §9.3.3). El ABM del tramo queda así: alta, `POST /api/tramos`; consulta, `GET /api/tramos/{id}`; modificación, `PUT /api/tramos/{id}` (A CONSTRUIR: la historia HC-4 del caso la pide, y ningún ejemplo de esta guía construye todavía la operación de cambio del tramo); baja, `DELETE`, que en esta versión no existe. Dos propiedades que conviene saber desde ahora: un método es **seguro** si sólo lee («essentially read-only», [RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.1), §9.2.1), como `GET`; y es **idempotente** si repetirlo deja el servidor igual que hacerlo una vez: «PUT, DELETE, and safe request methods are idempotent» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.2), §9.2.2). `POST` no es ninguna de las dos: dos altas iguales no son una. **Qué no es:** un detalle de estilo. Si la consulta se hiciera con `POST`, un navegador o un intermediario no sabría que puede repetirla sin riesgo.

**¿Qué le dice el servidor al cliente, en un número, sobre lo que pasó?**

**Respuesta: el código de estado: los 2xx dicen que salió bien, los 4xx que el pedido tiene un problema del cliente y los 5xx que falló el servidor.**

Resuelve que el cliente decida qué hacer sin leer un texto: un 201 es «creado», un 404 es «no está», un 500 es «no es culpa tuya». **Qué no es:** el mensaje de error. El número es lo estable; la explicación en palabras viaja en el cuerpo y se trata en [T-N3.1.3](#t-n3-1-3).

**¿En qué forma viajan los datos del tramo dentro del pedido y de la respuesta?**

**Respuesta: en una representación de texto; en esta API, JSON, que el encabezado `Content-Type: application/json` anuncia.**

JSON (*JavaScript Object Notation*) escribe un objeto como pares nombre y valor entre llaves: `{"codigo":"RN99990040","superficie":"Pavimentada"}`. ASP.NET Core convierte el JSON en un objeto de C# al entrar y un objeto en JSON al salir; esa conversión se llama **serialización**. **Qué no es:** el objeto de C#. En el JSON no hay tipos de C#: sólo texto, número, verdadero o falso, objeto, lista y `null`. Por eso un enum de C# puede salir como número (`"superficie":1`), un caso que [T-N3.1.5](#t-n3-1-5) mide.

**¿Qué hace que una API sobre HTTP se lea igual de una operación a la otra?**

**Respuesta: el estilo REST, que pide una interfaz uniforme (recursos con dirección, verbos con su significado, códigos y representaciones) y pedidos sin estado guardado en el servidor.**

Lo definió Roy Fielding: «The central feature that distinguishes the REST architectural style from other network-based styles is its emphasis on a uniform interface between components», y la comunicación sin estado exige que «each request from client to server must contain all of the information necessary to understand the request» ([Fielding, 2000, cap. 5](https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm)). Para este capítulo es **una definición práctica para empezar** (criterio de esta guía): recursos con dirección, verbos con su significado y códigos correctos. **Qué no es:** cualquier API que use HTTP. Una API que manda todo por `POST /api/ejecutar` con el nombre de la operación en el cuerpo usa HTTP y no es REST en este sentido. Fielding pide más (por ejemplo, que las respuestas lleven enlaces a las acciones siguientes); esta guía no lo construye.

Términos de apoyo: protocolo, URI, cuerpo, encabezado, serialización, método seguro, idempotente.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las palabras para leer el alta y la consulta del tramo: `POST /api/tramos`, `GET /api/tramos/{id}`, 201, 200, 404 | C3: en I1 se usa sobre la entidad de ejemplo; en I2, sobre el tramo ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo es otro recurso, con sus propios verbos; el vocabulario no cambia | Ninguno |
| E3, E6 | No aplica: el técnico corrige la geometría desde QGIS contra la base (E3), y la revisión en oficina (E6) no tiene API propia en esta guía | — |
| E4 | En otra computadora, la API se llama igual: cambia la dirección del servidor, no los verbos ni los códigos | La dirección sale de la configuración |
| E5 | La app de la cuadrilla habla el mismo idioma con la misma API (U-N13.8, A CONSTRUIR, guía 7) | C2: cliente MAUI sin conexión, que manda cuando vuelve la red |
| E7 | Al partir una historia en tareas, «exponer el alta» ya se puede escribir con verbo, recurso y códigos | C1: ver abajo |

En C1 el vocabulario es el mismo. Con B, el verbo y la dirección salen de la tarea que nace de la historia HC-2; con C, la especificación los fija antes de escribir el código, y el contrato OpenAPI los publica ([U-N3.2](#u-n3-2)).

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio: los pedidos de EJ-N3.3, que se describe entero en [T-N3.1.2](#t-n3-1-2), sirven para leer las cinco partes. Uno capturado, tal como lo imprimió la prueba (`>` es lo que manda el cliente y `<` lo que contesta el servidor):

```text
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
```

Cómo se lee: `POST` es el verbo; `/api/tramos`, el recurso (la colección); la segunda línea, el cuerpo en JSON; `201 Created`, el código; `Location`, un encabezado de la respuesta con la dirección del tramo nuevo, como pide la norma: «The primary resource created by the request is identified by either a Location header field in the response or, if no Location header field is received, by the target URI» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.3.2), §15.3.2). El identificador cambia en cada corrida. Dónde: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, paso 6 (revisión `b2428a1`).

Ejercicio, sin código: en la misma salida, el `DELETE /api/tramos/{id}` responde `405 Method Not Allowed` con el encabezado `Allow: GET`. Buscá en [T-N3.1.3](#t-n3-1-3) por qué la norma obliga a mandar ese encabezado.

#### 5. Preguntas guía

- ¿Qué verbo y qué dirección corresponden al alta, a la modificación y a la consulta del tramo?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-1-1), en el párrafo que arma el ABM del tramo.
- En un pedido capturado, ¿qué parte nombra el recurso y cuál la acción? ¿Dónde está el dato que manda el usuario?
  *Pista:* el pedido de EJ-N3.3 y su «Cómo se lee», en la [parte 4](#t-n3-1-1); el dato, en la cuarta pregunta de la parte 2.
- Te proponen `GET /api/tramos/borrar/7`: ¿qué propiedad de `GET` rompe, y qué puede pasar si un programa repite ese pedido?
  *Pista:* las dos propiedades que cierran la tercera pregunta de la [parte 2](#t-n3-1-1).
- ¿Cuándo no aplica? Cuando los dos lados son el mismo programa: si el panel corriera en el mismo proceso que el caso de uso y lo llamara directo, no haría falta HTTP entre ellos (la variante de [T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3)). Y una API que llama operaciones por nombre (`POST /ejecutar`) usa HTTP sin ser REST en el sentido de esta guía.
  *Pista:* el «Qué no es» de la primera pregunta de la [parte 2](#t-n3-1-1) y la última pregunta, la del estilo REST.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `POST /api/crearTramo` y `POST /api/buscarTramo` | `POST /api/tramos` y `GET /api/tramos/{id}`: el recurso en la dirección, la acción en el verbo |
| La consulta responde 200 con `{"error":"no existe"}` | La consulta responde 404 |
| El alta responde 200 y el cliente no sabe dónde quedó el tramo | El alta responde 201 con `Location` |

**Antipatrones.** Verbos en la dirección; un 200 para todo con el resultado escrito en el cuerpo; usar `GET` para algo que cambia datos; diseñar las direcciones a partir de las tablas en lugar de lo que el cliente necesita.

**Puntos clave.**
- HTTP es el idioma común: dirección, verbo, encabezados, cuerpo y código.
- La dirección nombra el recurso; el verbo dice qué hacer.
- `GET` es seguro; `PUT` y `DELETE` son idempotentes; `POST` no es ninguna de las dos cosas.
- El código de estado es lo que el cliente usa para decidir.

#### 7. Anexo

Plantilla comentada de una fila de la tabla de operaciones de un recurso, la que el practicante arma antes de escribir el controlador:

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué quiere hacer el usuario, con las palabras de la historia? |
| Verbo | ¿Lee (`GET`), crea (`POST`), reemplaza (`PUT`) o borra (`DELETE`)? |
| Dirección | ¿Qué recurso nombra, sin verbos? |
| Cuerpo de entrada | ¿Qué datos decide quien llama? ([T-N3.1.5](#t-n3-1-5)) |
| Respuestas | ¿Qué código sale cuando va bien, y cuál por cada forma de fallar? ([T-N3.1.3](#t-n3-1-3)) |
| Historia | ¿Qué criterio de aceptación la pide? |

**Lista de verificación.**
- [ ] Ninguna dirección lleva un verbo.
- [ ] Toda operación que sólo lee usa `GET`.
- [ ] Cada operación tiene al menos una respuesta de éxito y una de falla, con su código.
- [ ] Cada fila nombra la historia que la pide.

**Fuentes.** IETF, *RFC 9110, HTTP Semantics* (2022), §3.1, §9.2.1, §9.2.2, §9.3.1, §9.3.3 y §15.3.2, https://www.rfc-editor.org/rfc/rfc9110.html, consultada el 2026-12-09. Fielding, R. T. (2000), *Architectural Styles and the Design of Network-based Software Architectures*, cap. 5, https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm, consultada el 2026-12-09. EJ-N3.3, `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/SALIDA.md`, revisión `b2428a1`.

<a id="t-n3-1-2"></a>
### T-N3.1.2 Endpoint con controladores

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.3 (AC, construido); EJ-N3.2 (E\*: código existente, salida capturada); EJ-N3.1 (Ext pendiente: todavía no está publicado en su fuente; ver la parte 4); EJ-N1.20 (AC, construido; de [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10): ver la parte 4)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir la puerta HTTP del alta y la consulta del tramo como un controlador de ASP.NET Core que traduce, llama al caso de uso y responde, y a reconocer lo que no le toca hacer.

**Qué se necesita.** El caso de uso del alta ([U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)), la inyección por constructor ([U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)), las dos mitades de `Program.cs` ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)) y el vocabulario de [T-N3.1.1](#t-n3-1-1).

El caso de uso ya sabe dar de alta un tramo: valida, guarda y confirma. Lo que falta es que alguien de afuera pueda pedírselo. Un controlador es la clase que recibe ese pedido. Su trabajo es corto y siempre el mismo: pasar el pedido a las palabras del caso de uso, llamarlo y pasar el resultado a las palabras de HTTP. Si el controlador empieza a decidir reglas, la regla queda atada a HTTP y el panel o la prueba unitaria ya no la ven. Esta guía usa controladores por criterio propio; Microsoft recomienda otra forma para proyectos nuevos, y [T-N3.1.4](#t-n3-1-4) dice cuál y por qué no se eligió aquí.

#### 2. Definición

**¿Cómo usa otro programa un caso de uso sin pasar por la pantalla?**

**Respuesta: llamando a un endpoint, una dirección con un verbo que la API atiende; en esta guía, una acción de un controlador.**

Resuelve que el caso de uso tenga una entrada que no es la pantalla. **Qué no es:** el caso de uso. `AltaDeTramoHandler` vive en Application y no sabe que existe HTTP; el endpoint vive en la WebAPI y no sabe ninguna regla del tramo. Tampoco es la página del panel, que es otra entrada al mismo caso de uso (N4). Y no es HTTP: el protocolo de [T-N3.1.1](#t-n3-1-1) es el idioma en que se habla; el endpoint es una puerta concreta en ese idioma, una dirección con su verbo y la acción que la atiende. Es el adaptador de entrada de Clean: traduce de afuera hacia adentro (tabla de [T-N1.9.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3)).

**¿Qué clase agrupa los endpoints de un recurso y cómo los encuentra la aplicación?**

**Respuesta: el controlador, una clase que deriva de `ControllerBase`; `AddControllers()` la registra y `MapControllers()` conecta sus acciones con sus direcciones.**

«*Controllers* in a web API are classes that derive from ControllerBase. Controllers are activated and disposed on a per request basis» ([Microsoft Learn, *Create web APIs with ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0)): el contenedor crea uno nuevo por pedido y le pasa lo que pide su constructor. Cada método público con `[HttpPost]` o `[HttpGet]` es una **acción**. `[ApiController]` suma comportamientos propios de una API; el que más importa aquí es la respuesta 400 automática cuando el pedido no cumple el contrato de entrada ([T-N3.1.3](#t-n3-1-3)). **Qué no es:** un controlador de MVC que devuelve páginas: «`Controller` derives from ControllerBase and adds support for views, so it's for handling web pages, not web API requests» (misma página). Y no es una decisión de capas: «Ninguno de los dos modelos dice nada sobre capas, dirección de dependencias ni modelo de dominio» (*Minimal APIs y controllers*, de Lab-Documentos, en adelante `TMIN`).

Si conocés Spring, el papel es el de una clase con `@RestController`: en Spring MVC, «`@Controller` and `@RestController` components use annotations to express request mappings, request input, exception handling, and more» ([Spring Framework 7.1.0, *Annotated Controllers*](https://docs.spring.io/spring-framework/reference/web/webmvc/mvc-controller.html)). Los atributos `[HttpPost]` y `[Route]` cumplen la función de sus anotaciones de mapeo.

**¿Quién confirma el alta en la base: el que recibe el pedido o el que aplica las reglas?**

**Respuesta: el caso de uso, con `IUnidadDeTrabajo`, una sola vez y después de todas sus reglas; el controlador no conoce la base.**

Resuelve que el alta quede entera o no quede, la llame quien la llame. **Qué no es:** un paso del controlador. Si el controlador llamara a `SaveChanges`, la prueba sin base de [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) ya no probaría lo que pasa de verdad, y el panel tendría que repetir esa línea.

```mermaid
flowchart LR
  CL["Cliente<br/>(panel, prueba, otro programa)"] -->|"POST /api/tramos + JSON"| CT["TramosController<br/>(WebAPI)"]
  CT -->|"AltaDeTramoCommand"| UC["AltaDeTramoHandler<br/>(Application)"]
  UC -->|"reglas"| DO["Tramo, CodigoDeTramo<br/>(Domain)"]
  UC -->|"guardar y confirmar"| IN["Repositorio y unidad de trabajo<br/>(Infrastructure)"]
  UC -->|"Id o DomainException"| CT
  CT -->|"201, 400 o 422"| CL
```

El artefacto que deja este tema, una acción que llama al caso de uso, nombra la pregunta siguiente: cuando el caso de uso dice que no, ¿qué le contesta la API a quien llamó? ([T-N3.1.3](#t-n3-1-3)).

Términos de apoyo: endpoint, controlador, acción, adaptador de entrada.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | `TramosController`: el alta (`POST /api/tramos`) y la consulta (`GET /api/tramos/{id}`) del tramo | C3: en I1, un controlador sobre la entidad de ejemplo; en I2, sobre el tramo. C4: la superficie llega como palabra del catálogo |
| E2 | El bacheo lleva su propio controlador con la misma forma; en los ejemplos de este capítulo todavía no tiene endpoint | Ninguno |
| E3, E6 | No aplica: QGIS escribe contra la base sin pasar por la API (E3), y E6 no tiene API en esta guía | — |
| E4 | `Program.cs` no nombra el motor ni la cadena de conexión: en otra computadora sólo cambia la variable `ConnectionStrings__Tramos` | Se trata en [U-N3.5](#u-n3-5) |
| E5 | La app de la cuadrilla manda el hallazgo a un endpoint de esta API (U-N13.8, A CONSTRUIR, guía 7) | C2: cliente MAUI |
| E7 | La tarea «exponer el alta» de la historia HC-2 es exactamente una acción y su prueba | C1: ver abajo |

En C1: con B, el practicante parte de la historia HC-2, escribe la tarea «exponer el alta» y lee primero un controlador existente (EJ-N3.2) antes de escribir el del tramo; con C, el endpoint se genera desde la especificación y su contrato ([U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3), guía 5) y se verifica contra ella. El controlador que resulta es el mismo.

#### 4. Ejemplos concretos

**EJ-N3.3 (AC, construido).** Demuestra que un controlador expone el alta y la consulta del tramo sin ninguna regla: traduce el pedido al Command, llama al caso de uso y traduce el resultado a un código; y que sin `app.MapControllers()` todo compila y nada responde. Precondiciones: el SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; un PostgreSQL para las pruebas con base (la corrida usó `postgis/postgis:18-3.7`); la variable `ConnectionStrings__TramosPruebas` para las pruebas. Es la solución completa de este paso de la cadena: el esqueleto con su panel, el tramo, el bacheo, el alta, las dos migraciones (`Inicial` y `Bacheos`) y, como novedad, la API. De dónde sale cada parte: la carpeta une EJ-N2.14 (el bacheo y su relación con el tramo) con lo que sumó la segunda parte de EJ-N2.7 (`AddInfrastructure` con el proveedor de PostgreSQL, la restricción de catálogo de la superficie, `Ruta.cs` y `TramoConfiguration.cs` como quedaron ahí, y la migración `Inicial`, sin cambios). Como `Inicial` no tiene la tabla del bacheo, este paso suma una segunda migración, `Bacheos`, generada con la imagen del SDK y sin base (la cadena de conexión tiene que estar puesta, aunque nadie la abre):

```bash
dotnet ef migrations add Bacheos --project src/EJ-N3.3.Tramos.Infrastructure \
  --startup-project src/EJ-N3.3.Tramos.WebAPI --output-dir Persistence/Migrations
```

Los datos (zonas 1 y 2, rutas `RN9999`, `RN9998` y `RH0001`, el tramo `RN99990040`) son los del conjunto de ejemplo del caso: ILUSTRATIVO. Resultado esperado: compila con 0 avisos y 0 errores; las 15 pruebas de la API, en verde, con 201, 200, 400, 404, 405 y 422 según el pedido. Dónde: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/` y su `SALIDA.md` (revisión `b2428a1`; SDK 10.0.403, 2026-12-09).

Los tres archivos que se escriben a mano en este paso. El contrato de entrada, en el proyecto `Contracts` (lo que decide cada atributo se explica en [T-N3.1.3](#t-n3-1-3)):

```csharp
// src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un tramo (el cuerpo JSON del POST). Es el contrato de entrada, separado
/// de la entidad: Tramo no se puede armar desde afuera (su constructor es privado) y no todo lo que tiene lo
/// decide quien llama (el Id lo pone el sistema).
/// Los atributos controlan la forma del pedido, no las reglas del tramo: si falta una progresiva o la superficie
/// no es una palabra del catálogo, la API responde 400 sin llegar al caso de uso. El código no lleva [Required]:
/// el diccionario de datos lo hace obligatorio en el alta, y eso lo decide el caso de uso (422), como su formato,
/// que su ruta exista, el rango y los decimales de las progresivas o que la de destino sea mayor que la de origen.
/// </summary>
public record AltaDeTramoRequest(
    string? Codigo,
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
```

El controlador, en la WebAPI:

```csharp
// src/EJ-N3.3.Tramos.WebAPI/Controllers/TramosController.cs
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// La puerta de entrada HTTP del tramo. No decide ninguna regla ni confirma nada: traduce el pedido al Command,
/// llama al caso de uso (que valida y confirma) y traduce el resultado a un código HTTP.
/// </summary>
[ApiController]                 // valida el cuerpo antes de entrar a la acción: si no cumple, 400 automático
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ITramoRepository _repositorio;

    // El contenedor arma el controlador en cada pedido y le pasa lo que pide su constructor.
    public TramosController(AltaDeTramoHandler alta, ITramoRepository repositorio)
    {
        _alta = alta;
        _repositorio = repositorio;
    }

    /// <summary>POST /api/tramos: el alta. 201 con la ubicación del tramo nuevo; 400 si el pedido está mal
    /// formado; 422 si una regla del tramo o del alta lo rechaza.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        // Traducir el contrato al Command. Los ! son seguros: [ApiController] ya rechazó el pedido si faltaba la
        // superficie o una progresiva. El código puede faltar: el caso de uso lo exige y responde 422.
        var command = new AltaDeTramoCommand(
            request.Codigo ?? "",
            Enum.Parse<Superficie>(request.Superficie!),
            request.ProgresivaOrigenKm!.Value,
            request.ProgresivaDestinoKm!.Value);

        Guid id;
        try
        {
            id = await _alta.Handle(command, ct);   // el caso de uso valida, guarda y confirma
        }
        catch (DomainException ex)
        {
            // Una regla rechazó el pedido: no es un error del servidor, y quien llama tiene que saber por qué.
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: la consulta. 200 con el tramo; 404 si no existe.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _repositorio.GetByIdAsync(id, ct);

        // Devuelve la entidad tal cual: es el atajo que T-N3.1.5 revisa con EJ-N3.16 (DTO y su mapeo).
        return tramo is null ? NotFound() : Ok(tramo);
    }
}
```

El arranque, con las dos mitades de [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10):

```csharp
// src/EJ-N3.3.Tramos.WebAPI/Program.cs
using Tramos.Application.AltaDeTramo;
using Tramos.Infrastructure;

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

builder.Services.AddControllers();                 // los controladores, con su validación
builder.Services.AddProblemDetails();              // los errores, en formato ProblemDetails
builder.Services.AddScoped<AltaDeTramoHandler>();  // el caso de uso del alta, tal cual

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails

// Las capas que la WebAPI alcanza por sus referencias. Domain no está referenciado
// directamente: llega a través de Application, porque las referencias son transitivas.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

app.Run();
```

Cómo se lee el controlador, en orden: `[Route("api/tramos")]` fija el recurso; `[HttpPost]` y `[HttpGet("{id:guid}")]`, los verbos (`{id:guid}` sólo acepta un identificador con forma de GUID, el identificador único que el sistema le asigna a cada tramo, según el diccionario; qué responde con otro texto en esa posición no se midió). La acción `Alta` hace tres cosas y nada más: arma el Command, llama a `Handle` y elige la respuesta. `CreatedAtAction` arma el 201 con `Location` apuntando a `ObtenerPorId`. El controlador recibe `AltaDeTramoHandler` por su constructor, y el handler, a su vez, el repositorio, la consulta de rutas y la unidad de trabajo, que es la que confirma ([U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)). La consulta lee con el repositorio y devuelve la entidad: es un atajo a propósito, que [T-N3.1.5](#t-n3-1-5) corrige.

Las órdenes. Primero los dos contenedores, desde la raíz del repositorio (`SALIDA.md`, «Qué se corrió»); las que siguen al primer bloque se escriben adentro del segundo (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n3-3-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n3-3-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n3-3-pg
```

Adentro del SDK, desde la carpeta del ejemplo:

```bash
dotnet build EJ-N3.3-Endpoints-Tramo.slnx
dotnet test EJ-N3.3-Endpoints-Tramo.slnx --filter "Category!=Base"     # sin base: 72 pruebas
export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj \
  --filter "Category=Base" --logger "console;verbosity=detailed"      # la API, con cada pedido y su respuesta
```

La clave `guias` es la del contenedor de prueba: ILUSTRATIVO, y nunca va en el repositorio de un proyecto real ([U-N3.5](#u-n3-5)). Las pruebas de la API levantan el programa dentro del proceso, con `WebApplicationFactory` (paquete `Microsoft.AspNetCore.Mvc.Testing` 10.0.11), y cada una imprime el pedido y la respuesta: la herramienta se enseña en [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) (guía 2). Resultado medido: `dotnet build` con 0 avisos y 0 errores; sin base, 72 pruebas en verde; la API, 15 de 15 (paso 6 de `SALIDA.md`). El primer pedido y su consulta:

```text
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758

> GET /api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"339a4822-24d6-4f86-b615-bbc4c239e758","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
```

**Fuera de las pruebas, con `curl`.** La API también se levanta sola y se llama desde la consola, como lo haría otro programa. Dentro del contenedor del SDK, con la solución compilada y la base de la aplicación migrada (`dotnet ef database update --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build`, paso 5 de `SALIDA.md`):

```bash
( cd src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 ) &
curl -s -i -X POST http://127.0.0.1:5080/api/tramos -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
```

La primera línea levanta la API en segundo plano y deja su registro en `/tmp/api.log`; `-i` hace que `curl` muestre el código y los encabezados además del cuerpo. Anotá el código de cada pedido. La base de la aplicación nace vacía y el alta pide que la ruta exista, así que antes del pedido se cargan una zona y una ruta, con `psql` desde el contenedor de la base (en la consola del host; los datos son los que siembran las pruebas, ILUSTRATIVOS):

```bash
docker exec ej-n3-3-pg psql -U postgres -d tramos -c "INSERT INTO \"Zonas\" (\"Id\", \"Nombre\") VALUES (1, 'Zona Norte'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1);"
```

Lo que respondió el alta, y la consulta de la dirección que devolvió en `Location` (`curl -s -i` con esa dirección; paso 11 de `SALIDA.md`, sin la línea `Date:`):

```text
HTTP/1.1 201 Created
Content-Length: 0
Server: Kestrel
Location: http://127.0.0.1:5080/api/tramos/b66c6cb6-0380-4d93-95b7-fad8b2f6fde8

HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"id":"b66c6cb6-0380-4d93-95b7-fad8b2f6fde8","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
```

El 201 no trae cuerpo: lo que se creó se lee en la dirección de `Location`. El registro de la API muestra el `INSERT` en `Tramos`. Sin la zona y la ruta cargadas, el alta no se guarda: el caso de uso responde 422 porque la ruta no existe (lo mide EJ-N1.20, paso 6, más abajo).

**La falla provocada: `Program.cs` sin `app.MapControllers()`.** Se borra esa línea y se corren las pruebas de la API. El programa compila sin avisos y arranca, pero ningún controlador recibe pedidos: 14 de las 15 pruebas quedan en rojo, cada pedido a `/api/tramos` da 404, y pasa sólo la que esperaba un 404 (el Id inexistente). La salida dice `Expected: Created` y `But was: NotFound`, y la orden sale con código 1 (`SALIDA.md`, paso 7). El compilador no lo detecta: lo detectan las pruebas.

⚠ **Trampa:** un 404 en todos los pedidos no quiere decir que el tramo no exista; primero mirá si la aplicación mapeó los controladores. La prueba que espera un 404 pasa igual con la línea borrada, así que una sola prueba de «no encontrado» no alcanza para saber que la API está viva.

**EJ-N3.2 (E\*: código existente, salida capturada).** Demuestra una API con controladores, existente y pública, que publica el ABM completo de localidades (alta, consulta, modificación y baja) y no tiene autenticación: es el contraste de la API del tramo, que la guía protege después ([U-N3.3](#u-n3-3)). Precondiciones: Docker y conexión para el restore; el código del repositorio público `hdcm-dev/Lab-E2E.WebBlazor`, carpeta `src/MovilidadUrbana.ApiWeb/`, con sus propias versiones de paquetes (EF Core Sqlite 10.0.11, `Microsoft.AspNetCore.OpenApi` 10.0.11 y `Scalar.AspNetCore` 2.17.3). Resultado esperado: 200, 201 con `Location`, 400, 404, 200 en `PUT`, 204 en `DELETE` y 404 al borrar otra vez; ninguna coincidencia de `Authentication`, `Authorization` ni `Authorize` en `Program.cs` ni en los controladores. Dónde: el código, `src/MovilidadUrbana.ApiWeb/` en la revisión `1f02f40` del repositorio de origen (`LocalidadesController.cs:L11-L77`; `Program.cs:L22` y `L45`, `AddControllers()` y `MapControllers()`); la salida, `Ejemplos/01-Clean/EJ-N3.2-Localidades-Sin-Identidad/SALIDA.md`, revisión `264647b` del repo de guías (SDK 10.0.403, 2026-12-09; la carpeta no copia el código: lo monta en sólo lectura). Qué mirar al leerlo: `LocalidadesController` recibe `LocalidadRequest`, llama a un servicio y responde con `LocalidadDto`; las reglas están en el servicio y en el dominio, no en el controlador. Para leer, no para copiar: en la modificación el controlador consulta él mismo el repositorio para saber si la localidad existe (`L60`), una decisión que en el tramo es del caso de uso. Y la regla de negocio rota (la localidad repetida) responde 400, no 422: es la diferencia que discute [T-N3.1.3](#t-n3-1-3).

**EJ-N3.1 (Ext pendiente; ruta y revisión: A CONSTRUIR, al publicarse).** Un controlador con el ABM de productos y sus capturas con `curl`, todavía sin publicar en el repositorio público del laboratorio: el lector no lo puede abrir, y queda SIN VERIFICAR hasta que se publique. Este tema no depende de él: la forma del ABM la muestra EJ-N3.2, y la respuesta 403, [U-N3.4](#u-n3-4).

**EJ-N1.20 (AC, construido; de [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)).** Demuestra qué hace cada línea del `Program.cs` de la API del tramo, en qué mitad va ([T-N1.10.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2)) y si su lugar importa; y que nada de eso es una opinión: cada línea que el comentario discute se borró o se movió, y se corrió. Se lee al cerrar el capítulo, después de [T-N3.1.5](#t-n3-1-5), porque es la carpeta completa de EJ-N3.16, el último paso de la cadena del tramo, todavía sin identidad ([U-N3.3](#u-n3-3)): su `Program.cs` ya registra la consulta por Id. Lo único nuevo son los comentarios. Sin ellos, el archivo es el de EJ-N3.16 línea por línea, y por eso lo que se aprende acá vale para EJ-N3.16. Precondiciones: las de EJ-N3.3. Resultado esperado: compila con 0 avisos y 0 errores; los mismos números que EJ-N3.16, 74 pruebas en verde sin base y 112 con base; y cada cambio provocado da lo que dice su comentario. Dónde: `Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/` y su `SALIDA.md` (SDK 10.0.403 y `postgis/postgis:18-3.7`, 2026-12-09).

Antes de leer los comentarios, escribí vos el `Program.cs` que pide [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10): partí del de EJ-N3.3 que está más arriba, sumale la línea de la consulta por Id de [T-N3.1.5](#t-n3-1-5) y anotá al lado de cada línea en qué mitad va y qué pasa si se borra o se mueve. Lo comprobás sin adivinar: el código, con el `diff` de más abajo, poniendo tu archivo en lugar del segundo (sin salida, si es igual); tus respuestas, con la tabla de lo que se provocó. Después compará con el archivo comentado, que está entero en `Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/Program.cs`, en el repositorio de guías. Es el `Program.cs` de EJ-N3.16 con un comentario por línea, en tres partes: los `using`, con lo que trae cada capa; los registros en `builder.Services`, todos antes de `builder.Build()`; y la tubería de `app`, en su orden. Qué hace cada línea, y por qué en esa mitad, es de [T-N1.10.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2).

El comentario de `AddControllers()` separa dos cosas: los controladores son las clases que derivan de `ControllerBase` (parte 2), y el 400 automático lo pone el atributo: «The `[ApiController]` attribute makes model validation errors automatically trigger an HTTP 400 response» (el atributo `[ApiController]` hace que los errores de validación del modelo disparen solos una respuesta 400; Microsoft Learn, *Create web APIs with ASP.NET Core*).

Las órdenes, desde la raíz del repositorio. Primero los dos contenedores: la base, con los datos en memoria, y el SDK, que la ve en `localhost:5432` (las órdenes que siguen se escriben adentro del segundo):

```bash
docker run -d --rm --name ej-n1-20-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n1-20-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro, compilar, comprobar que los comentarios no cambiaron el código, correr las pruebas, migrar la base de la aplicación y levantar la API (pasos 1 a 6 de `SALIDA.md`):

```bash
dotnet tool restore
dotnet build EJ-N1.20-Program-Comentado.slnx
diff <(sed -e 's@[[:space:]]*//.*$@@' -e '/^[[:space:]]*$/d' ../EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/Program.cs) \
     <(sed -e 's@[[:space:]]*//.*$@@' -e '/^[[:space:]]*$/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs)   # sin salida: iguales
dotnet test EJ-N1.20-Program-Comentado.slnx --no-build --filter "Category!=Base"   # sin base: 74
dotnet test EJ-N1.20-Program-Comentado.slnx --no-build                              # con base: 112
dotnet ef database update --project src/EJ-N1.20.Tramos.Infrastructure \
  --startup-project src/EJ-N1.20.Tramos.WebAPI --no-build
( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
# antes del primer curl, esperá a que /tmp/api.log diga «Now listening on» (en la corrida, 1 s)
curl -s -i http://localhost:5071/capas
curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
curl -s -i http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000
curl -s -i -X DELETE http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000
curl -s -i http://localhost:5071/no-existe
kill %1; cat /tmp/api.log                                                           # detener la API y leer su registro
```

El `diff` usa `sed` para quitar de cada archivo lo que sigue a `//` y las líneas vacías, y `<(…)` le pasa cada resultado como si fuera un archivo: sin salida y con código 0, quiere decir que lo que queda es igual. La API se levanta desde su salida compilada, y no con `dotnet run`, para poder detenerla entre un caso y otro; `5071` es el puerto del perfil `http` de su `launchSettings.json`. Si pegás el bloque entero, el primer `curl` puede salir antes de que la API escuche y no dice nada: por eso la espera. `GET /capas` responde 200 con `["Domain","Application","Infrastructure","Contracts"]`. El alta a mano contra esa base responde 422, «La ruta RN9999 no existe.», porque la base de la aplicación está migrada y vacía: el 201 lo muestran las pruebas, que siembran su propia base (paso 4). El Id vacío da 404; el `DELETE`, 405 con `Allow: GET`, y `/no-existe`, 404: los tres con `application/problem+json`.

En los registros hay líneas que no son del ejemplo. `warn: … Overriding HTTP_PORTS '8080'` sale porque el contenedor del SDK trae el puerto 8080 configurado y la orden pasa `--urls`. El `fail: … An error occurred using the connection to database 'tramos'` de `dotnet ef database update` es la herramienta, que prueba la base antes de crearla. Y `dotnet tool restore` avisa «A newer version of tool 'dotnet-ef' is available (version '11.0.1')»: no se actualiza, porque el ejemplo fija `dotnet-ef` 10.0.12 en `.config/dotnet-tools.json`, como todas las versiones de la guía.

**Lo que se provocó.** Cada caso cambia una sola cosa (una línea, con `sed`, o la variable de la cadena), levanta la API y hace los pedidos; los pasos 8, 12 y 13 corren además las 23 pruebas de la API. Después se repone el archivo. Ordenados por el momento en que el error se ve:

| Paso | Cambio | Compila | Arranca | Qué pasa |
| --- | --- | --- | --- | --- |
| 9 | `AddScoped<AltaDeTramoHandler>()` después de `builder.Build()` | sí | no | «The service collection cannot be modified because it is read-only», en la línea movida |
| 10 | sin `AddProblemDetails()` | sí | no | el error sale de `app.Run()`: `UseExceptionHandler()` no tiene con qué responder |
| 8 | sin `AddScoped<AltaDeTramoHandler>()` | sí | sí | toda acción de `TramosController` responde 500, la consulta también; un verbo que no existe sigue en 405; 20 de 23 pruebas en rojo |
| 7 | sin la variable `ConnectionStrings__Tramos` | sí | sí | `/capas` 200; el alta, 500, y el registro dice «Falta la cadena de conexión «Tramos»» |
| 12 | sin `MapControllers()` | sí | sí | `/capas` 200; todo `/api/tramos`, 404; 20 de 23 en rojo |
| 11 | sin `UseStatusCodePages()` | sí | sí | el 404 de una dirección que no existe y el 405 salen sin cuerpo; el 404 de un tramo que no existe no cambia |
| 13 | `MapControllers()` justo después de `builder.Build()` | sí | sí | nada: 23 de 23 en verde, y los errores salen igual |

Ninguna falla la ve el compilador. Dos las ve el arranque, y las otras cuatro, recién un pedido o una prueba. El paso 13 no es una falla: es el orden que no importa.

Para reproducir el paso 8, guardá antes una copia del archivo (`cp src/EJ-N1.20.Tramos.WebAPI/Program.cs /tmp/Program.cs`). Después:

```bash
sed -i '/^builder.Services.AddScoped<AltaDeTramoHandler>();/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs
diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs          # muestra la línea borrada
dotnet build src/EJ-N1.20.Tramos.WebAPI
( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
# esperá a que /tmp/api.log diga «Now listening on»
curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' \
  -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}'
kill %1; cat /tmp/api.log
dotnet test tests/EJ-N1.20.Tramos.WebAPI.Tests
cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs          # repone la línea
```

Los otros casos son la misma secuencia con otro `sed`, salvo el 7, que en lugar del `sed` quita la variable de la cadena del entorno antes de levantar la API (`unset ConnectionStrings__Tramos`; `printenv ConnectionStrings__Tramos` sale con código 1 si ya no está); cada uno está en su paso de `SALIDA.md`. El 500 no muestra detalles; el detalle queda en el registro de la API (paso 8):

```text
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-5a732374839b7d1eb966b9f056db1f3c-cfe5e1cf3f4be567-00"}

info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Unable to resolve service for type 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler' while attempting to activate 'Tramos.WebAPI.Controllers.TramosController'.

Failed!  - Failed:    20, Passed:     3, Skipped:     0, Total:    23, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
```

Pasan sólo las dos pruebas sin base y la del 405. Hasta el pedido al que le falta un dato, que con la API sana da 400 sin llegar a la acción, da 500 (`Falta_un_dato_400_sin_llegar_a_la_accion`, `Expected: BadRequest`, `But was: InternalServerError`): el contenedor no pudo armar `TramosController`, que pide el alta, la consulta por Id y la consulta de tramos en su constructor, y sin controlador no hay acción ni revisión del pedido. Lo que no llega al controlador sigue respondiendo: `/capas`, y el `DELETE`, que no tiene acción y da 405.

**Por qué arranca, si en EJ-N1.22 no arrancaba.** En [T-N1.10.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-7), EJ-N1.22 no arranca en Development cuando falta un servicio: la revisión del arranque recorre los servicios registrados. Acá también corre en Development, y arranca. Es el mismo caso que la página con `[Inject]` de EJ-N1.7 en esa sección, ahora con un controlador. Microsoft lo dice para los controladores: «By default, ASP.NET Core doesn't register controllers as services in the DI container» (por defecto, ASP.NET Core no registra los controladores como servicios en el contenedor). El controlador se crea pedido por pedido (la cita de la parte 2) y recién entonces se le busca lo que pide su constructor, así que el arranque no tiene nada que revisar.

**Por qué el lugar de `MapControllers()` no importa.** Microsoft lo explica: «Apps typically don't need to call `UseRouting` or `UseEndpoints`. WebApplicationBuilder configures a middleware pipeline that wraps middleware added in `Program.cs` with `UseRouting` and `UseEndpoints`» (las aplicaciones no suelen llamar a `UseRouting` ni a `UseEndpoints`: `WebApplicationBuilder` envuelve los middleware de `Program.cs` entre esos dos) ([Microsoft Learn, *Routing in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-10.0)). Los endpoints se ejecutan al final del recorrido, escriba donde se escriba el `Map…`: eso midió el paso 13. El orden entre los `Use…`, en cambio, sí cuenta: con la identidad, invertir `UseAuthentication()` y `UseAuthorization()` cambia la respuesta (EJ-N1.22, en [T-N1.10.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2)).

⚠ **Trampa:** si toda la API responde 500, incluso un pedido mal formado que tendría que dar 400, no busques el error en la regla del alta: leé el registro. «Unable to resolve service … while attempting to activate …Controller» dice que falta un registro en la primera mitad, y no que el caso de uso esté mal. Y que la aplicación haya arrancado en Development no lo descarta.

#### 5. Preguntas guía

- ¿Qué parte del código cambia si mañana el panel llama al mismo caso de uso? ¿Y si lo llama la app de la cuadrilla?
  *Pista:* la primera pregunta de la [parte 2](#t-n3-1-2) y su «Qué no es»; y la fila E5 de la parte 3.
- En `LocalidadesController` (EJ-N3.2), ¿qué hace la acción de modificación además de recibir y responder, y qué de eso iría al caso de uso?
  *Pista:* EJ-N3.2, en la [parte 4](#t-n3-1-2): lo que dice «Para leer, no para copiar».
- Te pasan un controlador con un `if` que compara la progresiva de origen con la de destino. ¿Dónde tendría que estar esa comparación, y qué prueba dejaría de verla si se queda en el controlador?
  *Pista:* el «Qué no es» de la primera pregunta de la [parte 2](#t-n3-1-2) y la tercera pregunta, con la prueba sin base de [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5).
- Sin correr nada: si se borra `builder.Services.AddScoped<AltaDeTramoHandler>()`, ¿quién se queja, cuándo y de qué? (la respuesta medida está en EJ-N1.20, en la parte 4, y por qué difiere de EJ-N1.22, en el párrafo que los compara).
  *Pista:* «Lo que se provocó», en EJ-N1.20, [parte 4](#t-n3-1-2), y el párrafo «Por qué arranca, si en EJ-N1.22 no arrancaba».
- ¿Cuándo no aplica? Cuando no hay otro programa que llame: si el único cliente es una página en el mismo proceso, el caso de uso se llama directo ([T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3)). Y la forma con controladores no aplica cuando el proyecto elige Minimal APIs ([T-N3.1.4](#t-n3-1-4)): el criterio de esta sección (traducir, llamar, responder) vale igual.
  *Pista:* [T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3) para el cliente en el mismo proceso, y la tabla de [T-N3.1.4, parte 2](#t-n3-1-4) para la otra forma.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La acción valida el código del tramo con una expresión regular y después llama al caso de uso | La acción arma el Command y llama; el formato lo valida `CodigoDeTramo.Crear`, en el dominio |
| El controlador recibe el `DbContext`, agrega el tramo y llama a `SaveChanges` | El controlador recibe el caso de uso; el caso de uso confirma con `IUnidadDeTrabajo` |
| `return Ok()` después del alta | `return CreatedAtAction(...)`: 201 con `Location` |
| «Las pruebas de la API pasan»: corrió sólo la del 404 | Las 15 pruebas, cada una con su pedido y su respuesta |

**Antipatrones.** Reglas del negocio en la acción; confirmar en el controlador; un controlador que habla con la base «porque es más corto»; una acción por cada variante de pedido en lugar de un recurso con verbos; dar por viva una API porque responde algo.

**Puntos clave.**
- Un endpoint es una dirección con un verbo; en esta guía, una acción de un controlador.
- El controlador traduce, llama y responde. No decide reglas ni confirma.
- `AddControllers()` registra los controladores; `MapControllers()` los conecta. Sin la segunda, todo compila y todo da 404.
- La misma regla vale si el cliente es el panel, una prueba o la app: por eso vive en el caso de uso.

#### 7. Anexo

Plantilla comentada de una acción:

```csharp
[HttpPost]                                   // ¿Qué verbo pide la operación (T-N3.1.1)?
public async Task<IActionResult> Alta(       // ¿Con qué nombre del negocio se la reconoce?
    AltaDeTramoRequest request,              // ¿Qué contrato de entrada recibe (T-N3.1.5)?
    CancellationToken ct)                    // ¿Se corta el trabajo si el cliente abandona el pedido?
{
    var command = /* … */;                   // ¿Qué Command arma, y qué dato pone el sistema y no el cliente?
    // ¿Qué caso de uso llama, y qué excepción de regla puede devolver?
    // ¿Qué código responde en cada caso (T-N3.1.3)?
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Verbo y ruta | ¿Qué recurso y qué acción, sin verbos en la dirección? |
| Parámetros | ¿Qué viene del cuerpo, qué de la ruta y qué del servicio? |
| Command | ¿Qué decide el usuario y qué pone el sistema? |
| Llamada | ¿Qué caso de uso, uno solo? |
| Respuestas | ¿Qué código por cada desenlace? |

**Lista de verificación.**
- [ ] La acción no tiene ningún `if` sobre datos del negocio.
- [ ] El controlador no recibe ni el `DbContext` ni la unidad de trabajo.
- [ ] `Program.cs` tiene `AddControllers()` y `MapControllers()`.
- [ ] El alta responde 201 con `Location`, y una prueba lo afirma.
- [ ] Hay una prueba por código de respuesta, con el pedido y la respuesta impresos.

**Fuentes.** Microsoft Learn, *Create web APIs with ASP.NET Core* (ASP.NET Core 10.0, actualizada el 2026-12-02), https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0, consultada el 2026-12-09. Spring, *Annotated Controllers*, Spring Framework 7.1.0, https://docs.spring.io/spring-framework/reference/web/webmvc/mvc-controller.html, consultada el 2026-12-09. `TMIN`, *Minimal APIs y controllers*, Lab-Documentos (público), revisión `19fa5b9`, L38-L40, https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Minimal-APIs-y-Controllers.md, consultada el 2026-12-09. Lab-E2E.WebBlazor (público), revisión `1f02f40`, `src/MovilidadUrbana.ApiWeb/`, https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f40/src/MovilidadUrbana.ApiWeb, consultada el 2026-12-09. Microsoft Learn, *Dependency injection into controllers in ASP.NET Core* (ASP.NET Core 10.0, actualizada el 2026-12-02), «Controllers as services», https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection?view=aspnetcore-10.0, consultada el 2026-12-09. Microsoft Learn, *Routing in ASP.NET Core* (ASP.NET Core 10.0, actualizada el 2026-12-03), https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-10.0, consultada el 2026-12-09. EJ-N3.3, `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/`, revisión `264647b`; EJ-N3.2, `Ejemplos/01-Clean/EJ-N3.2-Localidades-Sin-Identidad/SALIDA.md`, revisión `b2428a1`; EJ-N1.20, `Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/SALIDA.md`.

<a id="t-n3-1-3"></a>
### T-N3.1.3 Validación, códigos y ProblemDetails

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.3 (ver [T-N3.1.2](#t-n3-1-2)); EJ-N3.2 (ver [T-N3.1.2](#t-n3-1-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A elegir el código de cada rechazo del alta del tramo (400, 422, 404, 405 o 500), a saber quién lo produce, y a leer el cuerpo de error estándar que acompaña cada uno.

**Qué se necesita.** El controlador de [T-N3.1.2](#t-n3-1-2) y las reglas del tramo del diccionario (`Caso-De-Estudio.md`, §4.3).

Un alta puede fallar de varias maneras, y quien llama necesita saber cuál: no es lo mismo «tu JSON está roto» que «ese código ya existe» o «se cayó el servidor». La API lo dice con dos cosas: un código, que el programa usa para decidir, y un cuerpo con forma estándar, ProblemDetails, que explica a una persona qué pasó. Esta sección reparte los rechazos del tramo en dos familias: los de forma, que el contrato de entrada frena antes de llegar al caso de uso (400), y los de regla, que el dominio o el caso de uso devuelven (422). Todo lo que se afirma salió de una corrida.

#### 2. Definición

**¿Qué le dice la API a quien llama cuando no pudo hacer lo pedido?**

**Respuesta: un código de estado 4xx o 5xx con un cuerpo ProblemDetails, un objeto JSON con `type`, `title`, `status` y, a veces, `detail` y `errors`.**

ProblemDetails es la norma RFC 9457: «This document defines a "problem detail" to carry machine-readable details of errors in HTTP response content to avoid the need to define new error response formats for HTTP APIs» ([RFC 9457](https://www.rfc-editor.org/rfc/rfc9457.html), que reemplaza a la RFC 7807). Se reconoce por el encabezado `Content-Type: application/problem+json`. En ASP.NET Core, `AddProblemDetails()` registra el servicio que lo arma, y con `UseExceptionHandler()` y `UseStatusCodePages()` se genera «a problem details response for all HTTP client and server error responses that don't have body content yet» ([Microsoft Learn, *Handle errors in ASP.NET Core APIs*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0)). **Qué no es:** el código de estado solo, que es de [T-N3.1.1](#t-n3-1-1). El número dice qué clase de falla fue y es lo que usa el programa; ProblemDetails es el cuerpo que viaja con él y explica cuál fue. Tampoco es una excepción sin capturar. Una excepción que se escapa llega al cliente como 500 y no le dice qué hacer; el rechazo de una regla es una respuesta prevista, con su código y su explicación.

**¿Qué código corresponde a un pedido que el servidor no puede ni leer, porque le falta un dato o tiene una forma que no se esperaba?**

**Respuesta: 400 (Bad Request), que en un controlador con `[ApiController]` sale solo, antes de entrar a la acción, cuando el contrato de entrada no se cumple.**

«The 400 (Bad Request) status code indicates that the server cannot or will not process the request due to something that is perceived to be a client error (e.g., malformed request syntax …)» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.1), §15.5.1). En ASP.NET Core, «The `[ApiController]` attribute makes model validation errors automatically trigger an HTTP 400 response», y «The default response type for an HTTP 400 response is ValidationProblemDetails» ([Microsoft Learn, *Create web APIs with ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0)), que suma `errors`, un error por campo. El **enlace de modelo** (*model binding*) es el paso que convierte el JSON en el `AltaDeTramoRequest`; la **validación de modelo** revisa sus atributos (`[Required]`, `[AllowedValues]`). **Qué no es:** una regla del negocio. Que falte la superficie es un problema de forma; que el código ya exista, no.

**¿Qué código corresponde a un pedido bien formado que rompe una regla del tramo o del alta?**

**Respuesta: 422 (Unprocessable Content): el servidor entendió el pedido, pero no puede cumplirlo.**

«The 422 (Unprocessable Content) status code indicates that the server understands the content type of the request content …, and the syntax of the request content is correct, but it was unable to process the contained instructions» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.21), §15.5.21). Es el mismo código que la RFC 4918 llamaba «422 Unprocessable Entity» ([RFC 4918](https://www.rfc-editor.org/rfc/rfc4918.html#section-11.2), §11.2): dos nombres para un solo número. ASP.NET Core todavía lo escribe con ese nombre (`Status422UnprocessableEntity`, y así aparece en las respuestas de la parte 4). En EJ-N3.3, el controlador captura la `DomainException` que lanzan el dominio y el caso de uso y la traduce con `Problem(statusCode: 422)`. **Qué no es:** un 409 (Conflict) por obligación. Para el código repetido, 409 también es defendible; este ejemplo usa 422 para todas las reglas porque el caso de uso lanza la misma excepción para todas, y distinguir la colisión pediría otra (decisión del ejemplo, `README.md`, decisión 3). Tampoco es un 403: 403 es «identificado, sin permiso» ([U-N3.4](#u-n3-4)), no «dato inválido».

**¿Qué responde la API cuando lo que se pide no existe, o el verbo no existe para esa dirección?**

**Respuesta: 404 si el recurso no está, y 405 si la dirección existe pero no admite ese verbo, con el encabezado `Allow`.**

«The 404 (Not Found) status code indicates that the origin server did not find a current representation for the target resource or is not willing to disclose that one exists» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.5), §15.5.5). Para el 405, «The origin server MUST generate an Allow header field in a 405 response containing a list of the target resource's currently supported methods» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.6), §15.5.6): ASP.NET Core lo hace solo. **Qué no es:** un 200 con un cuerpo vacío o con `null`.

**¿Qué pasa cuando falla algo que ninguna regla previó?**

**Respuesta: 500 (Internal Server Error), con un ProblemDetails genérico que no muestra nada interno; el detalle va al registro del servidor.**

«The 500 (Internal Server Error) status code indicates that the server encountered an unexpected condition that prevented it from fulfilling the request» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.6.1), §15.6.1). Microsoft advierte: «Don't share detailed exception information publicly when the app runs in production» ([*Handle errors in ASP.NET Core APIs*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0)). **Qué no es:** la forma de rechazar una regla. Si una regla del alta llega a 500, es que nadie la preguntó antes: la base la frenó, y eso es una falla del caso de uso (la falla provocada de la parte 4).

```mermaid
flowchart TD
  P["POST /api/tramos"] --> J{"¿El JSON se lee y cumple<br/>el contrato de entrada?"}
  J -->|no| E400["400 · ValidationProblemDetails<br/>(lo arma ASP.NET Core)"]
  J -->|sí| A["Acción del controlador → caso de uso"]
  A --> R{"¿Pasan las reglas del dominio<br/>y del alta?"}
  R -->|no| E422["422 · ProblemDetails<br/>(lo arma el controlador)"]
  R -->|sí| OK["201 Created + Location"]
  A -.->|"excepción no prevista"| E500["500 · ProblemDetails genérico<br/>(UseExceptionHandler)"]
```

El artefacto que deja este tema, la tabla de rechazos con su código, es el que usa la pregunta siguiente para quien llama sin leer el código: ¿cómo se publica esa tabla? ([U-N3.2](#u-n3-2)).

Términos de apoyo: ProblemDetails, enlace de modelo, validación de modelo, `ValidationProblemDetails`.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La tabla de rechazos del alta del tramo: 400 por forma, 422 por regla, 404 por Id, 405 por verbo | C4: la superficie fuera del catálogo es de forma (400); C5: un tramo sin código desde la app es una regla del alta (422) |
| E2 | «Qué pasa cuando un dato no respeta el diccionario» (pregunta de E2) se responde con la misma división 400 / 422 | El bacheo no tiene alta por la API todavía; si se suma, necesita las mismas reglas de precisión en el dominio |
| E3, E6 | No aplica: no pasan por la API | — |
| E4 | En `Production`, un 500 no muestra nada interno; el registro sí | El ambiente sale de la configuración |
| E5 | La app de la cuadrilla decide si reintenta por el código: un 5xx puede reintentarse, un 422 no, porque el mismo dato va a volver a romper la misma regla (criterio de esta guía) | C2: sin conexión, el reintento espera la red |
| E7 | Cada criterio de rechazo de HC-2 se convierte en una fila con su código | C1: ver abajo |

En C1: con B, la tabla de rechazos sale de los criterios de aceptación de HC-2 y se prueba uno por uno; con C, la especificación declara las respuestas de cada operación y el contrato las publica ([U-N3.2](#u-n3-2)); la prueba es la misma.

#### 4. Ejemplos concretos

**EJ-N3.3 (ver [T-N3.1.2](#t-n3-1-2)).** De él se usan aquí los rechazos medidos (paso 6 de `SALIDA.md`) y una falla provocada (paso 8). La tabla, contra el diccionario del tramo:

| Pedido | Código | Quién lo decide |
| --- | --- | --- |
| Falta `progresivaDestinoKm` | 400 | el contrato de entrada (`[Required]`) |
| `"superficie":"Ripio"`, o `"pavimentada"` en minúscula | 400 | el contrato de entrada (`[AllowedValues]`, que compara la palabra exacta) |
| JSON cortado | 400 | el enlace de modelo, antes de la acción |
| Código vacío, o sin el campo `codigo` | 422 | el caso de uso: el diccionario lo hace obligatorio en el alta |
| Código `RX12` | 422 | el dominio, `CodigoDeTramo.Crear` |
| Destino menor que el origen | 422 | el dominio, `Tramo.Crear` |
| Progresiva `1000000` o `12.3456` | 422 | el dominio: precisión 9,3 del diccionario |
| Progresiva de origen negativa (`-0.5`) | 422, SIN VERIFICAR por la API | el dominio, `Tramo.Crear` (`Tramo.cs:L54-L55`): su prueba del dominio (`TramoTests.cs:L37`) está entre las 45 en verde del paso 3; por la API no se pidió |
| Código repetido | 422 | el caso de uso |
| Ruta que no existe (`RN12340010`) | 422 | el caso de uso, por un puerto de Application |
| Id que no existe | 404 | la acción (`NotFound()`) |
| `DELETE /api/tramos/{id}` | 405, con `Allow: GET` | ASP.NET Core: el verbo no existe para esa dirección |

Un 400 y un 422, tal como salieron:

```text
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-1640e4303216d3d0560e8361c4350d0d-34dce35c52fc42bd-00"}

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-5158c50e6bb77756e39bf23952bda7f2-b75b4e5838fcb057-00"}
```

Cómo se leen: el 400 lo arma ASP.NET Core, en inglés, con `errors` por campo; el 422 lo arma el controlador, con un `title` fijo y el mensaje de la regla en `detail`. El `type` del 422 apunta a la RFC 4918 (WebDAV), donde nació ese código; hoy lo define la RFC 9110, §15.5.21, y así lo devolvió ASP.NET Core 10 en esta corrida. `traceId` identifica el pedido en el registro y cambia en cada corrida.

**Por qué el código vacío da 422 y no 400.** El contrato de entrada no le pone `[Required]` al código, a propósito: el diccionario dice que es obligatorio «en el alta desde la aplicación», pero no en el tramo (un tramo incompleto puede llegar desde QGIS), así que esa regla es del caso de uso y responde 422 con «El código de tramo es obligatorio.». Con `[Required]` en el contrato, el mismo pedido respondería 400 sin llegar al caso de uso, como cualquier otro campo obligatorio del contrato: es lo que dice la regla de `[ApiController]` (parte 2), y lo midió una falla provocada más, con el atributo puesto (EJ-N3.3, paso 12 de `SALIDA.md`): los dos pedidos, el código vacío y el que no trae el campo, responden 400 con `"errors":{"Codigo":["The Codigo field is required."]}`, en inglés, y el mensaje del caso de uso ya no sale. `[Required]` rechaza también la cadena vacía.

**La falla provocada: el caso de uso sin la pregunta por la ruta.** Se borran las dos líneas que preguntan si la ruta existe y se pide el alta de `RN12340010`, cuya ruta `RN1234` no existe. Sin esa pregunta, el `INSERT` llega a la base, la base lo rechaza por la clave foránea y nadie traduce esa excepción:

```text
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 500 Internal Server Error
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-60794e941261ce34c8c25530988dd500-3275f3a654761ce8-00"}
```

El cliente no sabe qué pasó; el registro de la API, sí. La salida de la prueba no muestra ese registro, así que el paso 8 repite la falla con la API levantada a mano contra la base de la aplicación, que no tiene ninguna ruta cargada, y otro pedido: `curl` con el alta de `RN99990040`, que también responde 500. Su registro dice `23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"`. Con la pregunta en su lugar, el mismo pedido da 422 con «La ruta RN1234 no existe.» (paso 6). La clave foránea queda como segunda defensa.

⚠ **Trampa:** las reglas tienen orden. El alta pregunta por la ruta antes de crear el `Tramo`, así que un pedido con una ruta inexistente **y** una progresiva inválida responde sólo por la ruta; el cliente que corrige ese dato recibe el segundo rechazo en el pedido siguiente. Deducido del código (`AltaDeTramoHandler.cs:L28-L35`: primero la ruta, después el código repetido y recién al final `Tramo.Crear`); un pedido con los dos errores no se capturó: SIN VERIFICAR.

**Lo que este ejemplo no mide.** Dos altas del mismo código que llegan a la vez pueden pasar las dos la pregunta del caso de uso; la base rechaza una por el índice único. Qué responde la API en ese caso no se provocó: queda SIN VERIFICAR, como límite del ejemplo.

**EJ-N3.2 (ver [T-N3.1.2](#t-n3-1-2)): dos 400 con dos formas.** En la API de localidades, el error que arma la aplicación no es un ProblemDetails completo: `Content-Type: application/json`, título en castellano, `errors` por campo, sin `type` ni `traceId`. Y la regla de negocio rota, la localidad repetida, también da 400:

```text
HTTP/1.1 400 Bad Request
Content-Type: application/json; charset=utf-8
{"title":"La solicitud tiene datos inválidos.","status":400,"errors":{"nombre":["Ya existe una localidad con ese nombre en la provincia."]}}
```

El cuerpo que no es JSON, en cambio, lo frena el enlace de modelo antes del controlador, con la forma estándar (`type` de la RFC 9110, `title` en inglés, `traceId`). Un cliente de esa API tiene que entender dos formas para el mismo código. Y la provincia fuera del catálogo pasa sin error: la regla del ejemplo sólo pide que no esté vacía (`SALIDA.md`, paso 5). Dónde: `Ejemplos/01-Clean/EJ-N3.2-Localidades-Sin-Identidad/SALIDA.md`, pasos 5 a 7, revisión `264647b`.

#### 5. Preguntas guía

- ¿Qué devuelve el alta si el tramo ya existe? ¿Y si dos altas del mismo código llegan a la vez?
  *Pista:* la tabla de rechazos de EJ-N3.3, en la [parte 4](#t-n3-1-3); la segunda mitad, en «Lo que este ejemplo no mide», que la deja SIN VERIFICAR.
- Para cada fila del diccionario del tramo, ¿quién la valida (contrato, dominio, caso de uso o base) y qué código responde?
  *Pista:* la tabla de EJ-N3.3 contra el diccionario, al comienzo de la [parte 4](#t-n3-1-3), y la plantilla de la parte 7.
- Te llega un 500 en una prueba de alta. ¿Qué mirás primero: el cuerpo de la respuesta o el registro de la API? ¿Por qué?
  *Pista:* la quinta pregunta de la [parte 2](#t-n3-1-3), la falla provocada de EJ-N3.3 en la parte 4 y la última «Trampa» de [T-N3.1.2, parte 4](#t-n3-1-2).
- ¿Por qué un cliente no tendría que decidir nada leyendo el texto de `detail`?
  *Pista:* la primera pregunta de la [parte 2](#t-n3-1-3) y los «Antipatrones» de la parte 6.
- ¿Cuándo un rechazo es regla de negocio?
  *Pista:* la segunda y la tercera pregunta de la [parte 2](#t-n3-1-3), y «Por qué el código vacío da 422 y no 400», en la parte 4.
- ¿Cuándo no aplica? Una operación que no puede fallar por el pedido (una consulta sin parámetros) no necesita tabla de rechazos; igual responde 500 si falla el servidor.
  *Pista:* la quinta pregunta de la [parte 2](#t-n3-1-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El código repetido responde 500 porque lo frenó el índice único de la base | El caso de uso lo pregunta y responde 422; la base es la segunda defensa |
| Toda falla responde 400 «Bad Request» | 400 por forma, 422 por regla, 404 por Id, 405 por verbo |
| El 500 muestra la traza y el SQL al cliente | El 500 es genérico; el detalle está en el registro |
| El cliente compara el texto «Ya existe un tramo…» para saber qué pasó | El cliente decide por el código; el texto es para una persona |
| `[Required]` en el código del contrato «por las dudas» | El código obligatorio en el alta es regla del caso de uso: 422 |

**Antipatrones.** Usar el `Message` de la excepción como contrato: «es prosa, cambia cuando alguien corrige una redacción y el cliente no puede ramificar con ella» (guía de arquitectura .NET de Lab-Documentos, en adelante `ARQ`); dejar que la base sea la única que valide; dos formas de error en la misma API; un 200 con un campo `error`.

**Puntos clave.**
- 400: el pedido no tiene la forma del contrato; lo frena `[ApiController]` antes de la acción.
- 422: el pedido se entiende, pero rompe una regla; lo traduce el controlador desde la excepción del dominio o del caso de uso.
- 404 y 405 los da el marco; el 405 lleva `Allow`.
- Un 500 en una regla es una pregunta que faltó en el caso de uso.
- ProblemDetails (RFC 9457) es una sola forma para todos los errores.

#### 7. Anexo

Plantilla comentada de la tabla de rechazos de una operación (se completa antes de escribir las pruebas; [U-N3.2](#u-n3-2) la publica y [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3) la prueba):

| Campo | Pregunta que lo completa |
| --- | --- |
| Pedido | ¿Qué dato, o qué combinación, provoca el rechazo? |
| Regla | ¿Qué fila del diccionario, o qué criterio de la historia, lo pide? |
| Quién lo decide | ¿El contrato de entrada, el dominio, el caso de uso o la base? |
| Código | ¿400, 404, 405, 422 o, si es la base, cuál debería ser en su lugar? |
| Cuerpo | ¿`errors` por campo o `detail`? ¿Qué `title`? |
| Prueba | ¿Qué prueba lo provoca y qué afirma? |

**Lista de verificación.**
- [ ] Cada regla del diccionario tiene su fila, con quién la decide.
- [ ] Ninguna regla del alta llega a la base sin que el caso de uso la haya preguntado.
- [ ] Todos los errores salen con `application/problem+json`.
- [ ] En `Production`, el 500 no muestra datos internos.
- [ ] Hay una prueba por fila, que imprime el pedido y la respuesta.

**Fuentes.** IETF, *RFC 9457, Problem Details for HTTP APIs* (2023), https://www.rfc-editor.org/rfc/rfc9457.html, consultada el 2026-12-09. IETF, *RFC 9110*, §15.5.1, §15.5.5, §15.5.6, §15.5.21 y §15.6.1. Microsoft Learn, *Handle errors in ASP.NET Core APIs* (ASP.NET Core 10.0, actualizada el 2026-12-03), https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0, consultada el 2026-12-09. Microsoft Learn, *Create web APIs with ASP.NET Core*. `ARQ`, *Guía de arquitectura .NET*, Lab-Documentos (público), revisión `19fa5b9`, §7.2 d (L2165-L2176), https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Dot-NET-Arquitectura-Guide/Dot-NET-Arquitectura-Guide.md, consultada el 2026-12-09. EJ-N3.3, `SALIDA.md`, pasos 6 y 8, revisión `b2428a1`; EJ-N3.2, `SALIDA.md`, pasos 5 a 7.

<a id="t-n3-1-4"></a>
### T-N3.1.4 Minimal APIs: lo que Microsoft recomienda para proyectos nuevos

Marca PPS: opcional (alcanza con reconocerla para leer código ajeno) · Escenarios: E1 · Ejemplos: ninguno propio; usa `GET /capas` de EJ-N3.3 (ver [T-N3.1.2](#t-n3-1-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer la otra forma de escribir endpoints en ASP.NET Core, la que Microsoft recomienda para proyectos nuevos, y a explicar por qué esta guía usa controladores.

**Qué se necesita.** [T-N3.1.2](#t-n3-1-2).

ASP.NET Core tiene dos formas de escribir una API: con controladores, como en esta guía, y con Minimal APIs, donde cada endpoint es una línea en `Program.cs` (o en un archivo que la agrupa) con una función. Microsoft recomienda la segunda para proyectos nuevos. Esta guía usa controladores por criterio propio: es la forma estándar de .NET con controladores, DTO y mapeo, la de los ejemplos existentes que el lector va a leer, y Microsoft la admite para casos como éste. Un proyecto registra esa elección en un ADR ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)). Las dos responden lo mismo en la red; lo que cambia es dónde se declara cada cosa. El lector va a encontrar las dos en código ajeno: esta sección le da lo necesario para leer la que no usa.

#### 2. Definición

**¿Qué recomienda Microsoft para una API nueva, y por qué esta guía elige otra forma?**

**Respuesta: Minimal APIs, endpoints declarados con `app.MapGet`, `app.MapPost` y una función; esta guía elige controladores por criterio propio, en un caso que Microsoft admite.**

La recomendación es explícita: «For new projects, we recommend using Minimal APIs as they provide a simplified, high-performance approach for building APIs with minimal code and configuration» ([Microsoft Learn, *APIs overview*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/apis?view=aspnetcore-10.0)). La misma página dice cuándo considerar controladores: «Consider controller-based APIs if you need: Model binding extensibility (IModelBinderProvider, IModelBinder); Advanced validation features (IModelValidator); Application parts or the application model; OData support», y agrega: «Most of these features can be implemented in Minimal APIs with custom solutions, but controllers provide them out of the box». Además, presenta los controladores como alternativa que «may be preferred for: Large applications with complex business logic; Teams familiar with the MVC pattern; Applications requiring specific MVC features». Esta guía no necesita ninguna de las cuatro capacidades de la primera lista: elige controladores por la segunda, porque es la forma que esta guía fijó y la que usan los ejemplos existentes que el lector va a leer (EJ-N3.2). **Qué no es:** «la forma vieja» ni un error. Tampoco es una decisión de capas: con cualquiera de las dos, el endpoint traduce y llama al caso de uso; meter la regla en la función de un `MapPost` es el mismo error que meterla en una acción (`TMIN`).

| | Controlador (esta guía) | Minimal API |
| --- | --- | --- |
| Dónde vive el endpoint | Una acción en una clase que deriva de `ControllerBase` | Una función pasada a `MapGet`, `MapPost`, … |
| Cómo se registra | `AddControllers()` y `MapControllers()` | La línea `Map…` es el registro |
| De dónde salen las dependencias | El constructor del controlador | Los parámetros de la función |
| 400 automático por el contrato | `[ApiController]`; el cuerpo es un `ValidationProblemDetails` | No por los mismos atributos; se resuelve de otra forma, y el cuerpo del 400 es un `HttpValidationProblemDetails` (`TMIN`; SIN VERIFICAR en esta guía: no se corrió) |
| Qué responde en la red | Lo mismo: códigos, encabezados y JSON | Lo mismo |

La última fila la afirma `TMIN`, que muestra el alta de una reserva en las dos formas: «Las dos respuestas son idénticas en el cable. Lo que difiere es dónde se declara el contrato: en el tipo de retorno o en los atributos. Y difiere el tipo concreto del cuerpo del `400`: `HttpValidationProblemDetails` en el primer caso, `ValidationProblemDetails` en el segundo» (`TMIN`; el primer caso es la Minimal API y el segundo, el controlador). La fila del 400 automático sale de esa cita y no se probó en una corrida de esta guía: queda marcada.

Términos de apoyo: Minimal API, función lambda (una función sin nombre escrita en el lugar, `() => …`).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Leer una API del tramo escrita por otro con Minimal APIs, y reconocer que hace lo mismo | C3: no cambia el alcance |
| E2 a E7 | No aplica de forma propia: la elección de forma no cambia ningún escenario; vale lo de E1 | — |

En C1 no hay diferencia: con B o con C la forma la fija la decisión del proyecto (un ADR, [T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), no el método.

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio. El `Program.cs` de EJ-N3.3 ([T-N3.1.2](#t-n3-1-2)) ya tiene las dos formas, una al lado de la otra: el alta y la consulta del tramo van por el controlador, y `GET /capas`, que lista las capas que la WebAPI alcanza por sus referencias, es un endpoint mínimo:

```csharp
// del Program.cs de EJ-N3.3: un endpoint mínimo, sin controlador
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
});
```

`MapGet` dice el verbo y la dirección; la función dice qué devolver, y ASP.NET Core la convierte en JSON con 200. No hay clase ni atributos. Resultado medido: la prueba `Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI` pide `/capas` y espera `Domain`, `Application`, `Infrastructure` y `Contracts`; está en verde en el paso 3 de `SALIDA.md` (2 de 2 pruebas de la WebAPI sin base). Dónde: `Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/Program.cs` y `tests/EJ-N3.3.Tramos.WebAPI.Tests/SuperficieTests.cs` (revisión `b2428a1`).

Para ver el mismo alta en las dos formas, con los tres desenlaces (creado, inválido y conflicto), leé `TMIN`, «El mismo endpoint en los dos modelos» (`TMIN`): es un ejemplo sintético, del dominio de reserva de salas, que no se corrió en esta guía.

La forma mínima en un ejemplo de autenticación queda A CONSTRUIR.

#### 5. Preguntas guía

- Leé `TMIN` y anotá, renglón por renglón, qué cambia entre las dos formas y qué queda igual.
  *Pista:* el último párrafo de la [parte 4](#t-n3-1-4), que dice qué mirar en `TMIN`, y la tabla de la parte 2.
- Si el alta del tramo se escribiera con `app.MapPost`, ¿de dónde sacaría la función el `AltaDeTramoHandler`?
  *Pista:* la fila «De dónde salen las dependencias» de la tabla de la [parte 2](#t-n3-1-4), y `GET /capas` en la parte 4.
- ¿Cuándo elegirías Minimal APIs aquí?
  *Pista:* la recomendación de Microsoft y la página que dice cuándo considerar controladores, en la [parte 2](#t-n3-1-4).
- ¿Cuándo no aplica? Cuando el proyecto ya fijó controladores en su ADR, como esta guía: reconocer la otra forma alcanza, y mezclar las dos para los endpoints del negocio sólo agrega una segunda manera de leer el mismo código. `/capas`, que no es del negocio, es la excepción que se ve en EJ-N3.3.
  *Pista:* el párrafo de C1 de la [parte 3](#t-n3-1-4) y `GET /capas`, en la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Minimal APIs no escala: el `Program.cs` creció a cuatrocientas líneas» | Lo que no escala es el dominio adentro de los endpoints (`TMIN`); los endpoints se agrupan fuera de `Program.cs` |
| «Microsoft dice que los controladores están obsoletos» | Microsoft recomienda Minimal APIs para proyectos nuevos y admite controladores para ciertos casos (cita literal) |
| Cambiar de forma a mitad del proyecto sin registrar la decisión | La forma queda en un ADR, con el motivo |

**Antipatrones.** Atribuirle a Microsoft razones que no dio; elegir por moda sin leer la lista de capacidades; creer que la forma decide la arquitectura.

**Puntos clave.**
- Microsoft recomienda Minimal APIs para proyectos nuevos.
- Esta guía usa controladores por criterio propio, en un caso que Microsoft admite.
- Las dos formas responden igual en la red.
- Ninguna de las dos dice nada sobre capas.

#### 7. Anexo

Plantilla comentada de la decisión, para el ADR del proyecto ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2); la plantilla es `Plantilla-ADR.md` de la guía):

| Campo | Pregunta que lo completa |
| --- | --- |
| Decisión | ¿Controladores o Minimal APIs para los endpoints del negocio? |
| Contexto | ¿Hace falta alguna de las cuatro capacidades de la lista de Microsoft? ¿Qué conoce el equipo? |
| Alternativa descartada | ¿Qué se pierde y qué se gana con la otra? |
| Consecuencias | ¿Qué ejemplos y qué plantillas siguen esta forma? |

**Lista de verificación.**
- [ ] La decisión cita la recomendación de Microsoft tal cual, con su fecha.
- [ ] La forma elegida es la misma en todos los endpoints del negocio.
- [ ] Ningún endpoint, en ninguna de las dos formas, tiene una regla del negocio.

**Fuentes.** Microsoft Learn, *APIs overview* (ASP.NET Core 10.0, actualizada el 2026-12-03), https://learn.microsoft.com/en-us/aspnet/core/fundamentals/apis?view=aspnetcore-10.0, consultada el 2026-12-09. `TMIN`, L38-L40 y L216-L276. EJ-N3.3, `Program.cs` y `SALIDA.md`, paso 3, revisión `b2428a1`.

<a id="t-n3-1-5"></a>
### T-N3.1.5 DTO y su mapeo

Marca PPS: esencial (la API expone el caso de uso, punto 3 de la definición de terminado del Plan de Trabajo) · Escenarios: E1, E2 · Ejemplos: EJ-N3.16 (AC, construido); EJ-N3.3 (ver [T-N3.1.2](#t-n3-1-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir, campo por campo, qué publica la API del tramo, a escribir ese contrato separado de la entidad, a copiarlo a mano o proyectarlo en la consulta, y a probar que no se cuela nada.

**Qué se necesita.** [T-N3.1.2](#t-n3-1-2) y [T-N3.1.3](#t-n3-1-3); la entidad `Tramo` ([U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4)); la proyección con `Select` ([T-N2.7.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-5)); la historia HC-3 (`Caso-De-Estudio.md`, §3.2).

La consulta de EJ-N3.3 devuelve la entidad tal cual, y sale con siete campos: entre ellos, la longitud y el estado de incompleto, que nadie decidió publicar, y la superficie como un número. El día que alguien agregue un campo interno a la entidad, va a salir también, sin que nadie lo note. La solución es un contrato de salida propio, el Response, con los campos que pide la historia y ninguno más, y un lugar donde alguien escribe esa copia. Esta sección cierra la API del capítulo: entra un Request, sale un Response, y la entidad no cruza la puerta.

#### 2. Definición

**¿Qué campos publica la API del tramo, y quién decidió cada uno?**

**Respuesta: los del contrato de salida, `TramoResponse`, un tipo propio de la API con los campos que pide la historia HC-3; cada campo está porque alguien lo decidió.**

HC-3 dice qué ve quien consulta un tramo: «su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más» (`Caso-De-Estudio.md`, §3.2). El contrato es la promesa: «exactamente los campos del contrato, y ninguno más» (`ARQ` §7.2 d); agregar un campo es fácil, y quitarlo rompe a cada cliente que lo usaba. **Qué no es:** la entidad. «Devolver la Entity: cualquier campo nuevo de la tabla (un costo interno) llega al cliente sin que nadie lo decida» (`ARQ`). Tampoco es el modelo de persistencia ([T-N2.1.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-1)) ni el Command ([T-N1.5.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)), que es la intención interna del caso de uso.

**¿Qué objetos sólo llevan datos de un lado al otro, sin comportamiento, y dónde vive cada uno?**

**Respuesta: los DTO (*Data Transfer Object*): el Request y el Response, en el proyecto `Contracts`; el modelo de lectura, en Application.**

En sentido estricto, el DTO cruza un límite de proceso: el Request es «el contrato HTTP público y el único de los dos que es un DTO en el sentido de Fowler», frente al Command, que no sale del proceso (`ARQ`). En sentido amplio, se llama `Dto` también al modelo de lectura que devuelve una consulta de Application, para que el controlador no reciba la entidad (`ARQ`, que lo rotula «criterio de esta guía»). Así queda la cadena del tramo, medida en EJ-N3.16:

```mermaid
flowchart LR
  RQ["AltaDeTramoRequest<br/>(Contracts)"] -->|"controlador: ACommand"| CM["AltaDeTramoCommand<br/>(Application)"]
  CM --> EN["Tramo<br/>(Domain)"]
  EN -->|"TramoDto.From"| RD["TramoDto<br/>(Application)"]
  RD -->|"controlador: AResponse"| RS["TramoResponse<br/>(Contracts)"]
```

**Qué no es:** un objeto de pantalla. Lo que necesita mostrar o editar el panel es su propio modelo, en el cliente (tabla de [T-N1.9.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-9-3); N4).

**¿Dónde se escribe la copia de un objeto al otro, y de qué maneras?**

**Respuesta: en el mapeo, que tiene tres formas: a mano, con un generador de código, o proyectando en la consulta; esta guía usa la primera y la tercera.**

Las tres, según `SER` (*Serialización y modelos*, de Lab-Documentos): **a mano**, con un método `static` (`TramoDto.From`), «explícito, sin dependencias, verificable leyendo»; **con un generador** que escribe el código al compilar, donde «un campo no mapeado es un error de compilación»; y **proyectando**, con un `Select` que arma el modelo de lectura en la consulta y que «imposibilita el error de devolver la entidad: nunca existió una instancia de la entidad». La recomendación: «Esta guía recomienda mapeo a mano o proyección en la consulta», porque «el mapeo a mano es el lugar donde alguien decide, campo por campo, qué se publica. Un mapeador que copia por convención de nombres publica lo que la entidad tenga» (`SER`). AutoMapper, una biblioteca que copia por convención de nombres, se nombra sólo en [T-N1.7.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-3), por su licencia. **Qué no es:** un lugar para reglas. Si el mapeo decide algo del negocio (por ejemplo, poner una superficie por omisión), esa regla queda fuera del dominio y ninguna prueba del caso de uso la ve.

**¿Cómo se sabe, sin mirar el código, que la respuesta no publica nada de más?**

**Respuesta: con una prueba que compara el nombre y el tipo JSON de cada campo publicado contra la lista decidida, y se pone en rojo si sobra, falta o cambia de forma.**

**Qué no es:** una prueba que compara sólo los nombres. El modelo de lectura tiene los mismos nombres que el contrato, pero su superficie es el enum de C#, que sale como número: una prueba de nombres lo dejaría pasar (lo mide la parte 4).

El artefacto que deja este tema, el contrato de salida con su prueba, es el que usa la pregunta siguiente: ¿cómo sabe quien llama qué operaciones hay y qué recibe, sin leer el código? ([U-N3.2](#u-n3-2)).

Términos de apoyo: DTO, contrato de entrada, contrato de salida, modelo de lectura, mapeo, proyección.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | `TramoResponse` con los cinco campos de HC-3, y la lista de tramos de una ruta | C4: la superficie sale como palabra del catálogo, no como número. C5: el código puede venir `null` si el tramo llegó incompleto desde QGIS |
| E2 | El bacheo tendrá su propio Response; la regla de decidir campo por campo es la misma | El área y la progresiva, con la precisión del diccionario |
| E3 | Lo que corrige el técnico en QGIS (la geometría) no sale por esta API hasta que un contrato lo decida | — |
| E4, E6 | No aplica: el contrato no cambia al levantar en otra computadora (E4), y E6 no tiene API en esta guía | — |
| E5 | La app de la cuadrilla genera su cliente desde el contrato: un campo que se cuela pasa a ser parte de la app | C2: cliente MAUI |
| E7 | «¿Qué historia pide este campo?» es la pregunta que arma el Response | C1: ver abajo |

En C1: con B, el practicante anota qué historia pide cada campo del Response, desde HC-3; con C, la prueba del contrato de EJ-N3.16 es la compuerta: no se integra un cambio que la ponga en rojo.

#### 4. Ejemplos concretos

**EJ-N3.16 (AC, construido).** Demuestra que la API publica un contrato propio y no la entidad: entra un `AltaDeTramoRequest`, sale un `TramoResponse`, y en el medio nadie de afuera ve `Tramo`; con las dos formas recomendadas de mapear (a mano y proyectando) y una prueba que es la compuerta del contrato. Precondiciones: las de EJ-N3.3 ([T-N3.1.2](#t-n3-1-2)); es su continuación, una copia que suma el contrato de salida. Datos: los del conjunto de ejemplo del caso, ILUSTRATIVO. Resultado esperado: la compuerta en verde con el contrato; en rojo con el modelo de lectura sin traducir, con la entidad, y con un campo nuevo en la entidad; en verde otra vez cuando vuelve el contrato. Dónde: `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/` y su `SALIDA.md` (revisión `b2428a1`; SDK 10.0.403, 2026-12-09).

Los archivos que se escriben a mano en este paso. El contrato de salida:

```csharp
// src/EJ-N3.16.Tramos.Contracts/TramoResponse.cs
namespace Tramos.Contracts;

/// <summary>
/// Lo que la API publica de un tramo. Cada campo está porque lo pide la historia HC-3 del caso de estudio
/// («su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más»):
/// - Id: para pedir ese tramo otra vez (la ubicación que devuelve el alta lo usa);
/// - Codigo: el que la persona de carga lee en la lista; falta (null) si el tramo llegó incompleto desde QGIS;
/// - Superficie: la palabra del catálogo, no el número con que se guarda;
/// - ProgresivaOrigenKm y ProgresivaDestinoKm: dónde empieza y dónde termina el tramo en la ruta.
/// Lo que no está aquí no sale, aunque la entidad lo tenga.
/// </summary>
public record TramoResponse(
    Guid Id,
    string? Codigo,
    string Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);
```

El modelo de lectura, con el mapeo a mano:

```csharp
// src/EJ-N3.16.Tramos.Application/Lectura/TramoDto.cs
using Tramos.Domain;

namespace Tramos.Application.Lectura;

/// <summary>
/// El modelo de lectura del tramo: lo que devuelven las consultas de Application, para que el controlador no
/// reciba la entidad. Se llama «Dto» en el sentido amplio; el contrato público es TramoResponse.
/// </summary>
public record TramoDto(
    Guid Id,
    string? Codigo,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm)
{
    /// <summary>El mapeo a mano: una copia campo a campo, que se lee entera y que alguien escribió.</summary>
    public static TramoDto From(Tramo tramo) =>
        new(tramo.Id, tramo.Codigo?.Valor, tramo.Superficie, tramo.ProgresivaOrigenKm, tramo.ProgresivaDestinoKm);
}
```

La consulta por Id, en Application, que lee con el repositorio y entrega el modelo de lectura:

```csharp
// src/EJ-N3.16.Tramos.Application/Lectura/ObtenerTramoPorId.cs
using Tramos.Domain;

namespace Tramos.Application.Lectura;

/// <summary>La Query: pide un tramo por su Id, sin cambiar nada.</summary>
public record ObtenerTramoPorIdQuery(Guid Id);

/// <summary>
/// La consulta por Id. Lee la entidad con el repositorio de siempre y la convierte, a mano, en el modelo de
/// lectura: la entidad no sale de Application.
/// </summary>
public class ObtenerTramoPorIdHandler
{
    private readonly ITramoRepository _repository;

    public ObtenerTramoPorIdHandler(ITramoRepository repository) => _repository = repository;

    public async Task<TramoDto?> Handle(ObtenerTramoPorIdQuery query, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(query.Id, ct);
        return tramo is null ? null : TramoDto.From(tramo);
    }
}
```

El puerto de la lista de los tramos de una ruta, en Application:

```csharp
// src/EJ-N3.16.Tramos.Application/Lectura/IConsultaDeTramos.cs
namespace Tramos.Application.Lectura;

/// <summary>
/// El puerto de la consulta de los tramos de una ruta. Devuelve ya el modelo de lectura: quien lo implementa
/// puede armarlo en la consulta misma (proyección), sin cargar entidades.
/// </summary>
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default);
}
```

La lista, proyectada en la consulta, en Infrastructure:

```csharp
// src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Los tramos de una ruta, proyectados: el Select arma el modelo de lectura en la consulta, así que la base
/// devuelve sólo esas columnas y ninguna entidad llega a existir (no hay nada que seguir ni que devolver por error).
/// </summary>
public class ConsultaDeTramos : IConsultaDeTramos
{
    private readonly TramosDbContext _context;

    public ConsultaDeTramos(TramosDbContext context) => _context = context;

    public async Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default)
    {
        // El diccionario de datos: los códigos se guardan sin espacios y en mayúsculas, así que se buscan igual.
        // Sin esta línea, «rn9999» da una lista vacía aunque el alta lo haya aceptado y guardado como RN9999.
        var codigo = ruta.Trim().ToUpperInvariant();

        return await _context.Tramos
            .Where(t => EF.Property<string?>(t, TramoConfiguration.RutaCodigo) == codigo)
            .OrderBy(t => t.ProgresivaOrigenKm)
            .Select(t => new TramoDto(
                t.Id,
                t.Codigo == null ? null : t.Codigo.Valor,
                t.Superficie,
                t.ProgresivaOrigenKm,
                t.ProgresivaDestinoKm))
            .ToListAsync(ct);
    }
}
```

Y el controlador, que ahora hace las dos traducciones de los bordes:

```csharp
// src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
/// </summary>
[ApiController]
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;

    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
    }

    /// <summary>POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(ACommand(request), ct);
        }
        catch (DomainException ex)
        {
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: un tramo. La entidad se convierte en Application (TramoDto.From) y aquí, en Response.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TramoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
        return tramo is null ? NotFound() : Ok(AResponse(tramo));
    }

    /// <summary>GET /api/tramos?ruta=RN9999: los tramos de una ruta, proyectados en la consulta.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TramoResponse>>> DeLaRuta([FromQuery] string ruta, CancellationToken ct)
    {
        var tramos = await _consulta.DeLaRutaAsync(ruta, ct);
        return Ok(tramos.Select(AResponse).ToList());
    }

    // Entrada: del contrato al Command. Quien llama decide estos cuatro datos; el Id lo pone el sistema.
    // El código puede faltar: el caso de uso lo exige y responde 422.
    private static AltaDeTramoCommand ACommand(AltaDeTramoRequest request) => new(
        request.Codigo ?? "",
        Enum.Parse<Superficie>(request.Superficie!),
        request.ProgresivaOrigenKm!.Value,
        request.ProgresivaDestinoKm!.Value);

    // Salida: del modelo de lectura al contrato. Aquí se decide, campo por campo, qué se publica.
    private static TramoResponse AResponse(TramoDto tramo) => new(
        tramo.Id,
        tramo.Codigo,
        tramo.Superficie.ToString(),
        tramo.ProgresivaOrigenKm,
        tramo.ProgresivaDestinoKm);
}
```

Las dos piezas nuevas se registran en el contenedor: en cada archivo se suma un `using`, junto a los otros, y una línea; lo demás queda como en EJ-N3.3. La consulta por Id, en `Program.cs`, debajo del registro del alta:

```csharp
// src/EJ-N3.16.Tramos.WebAPI/Program.cs
using Tramos.Application.Lectura;
// …
builder.Services.AddScoped<ObtenerTramoPorIdHandler>(); // la consulta por Id, que devuelve el modelo de lectura
```

Y el adaptador de la lista, en `AddInfrastructure`, debajo del de `IUnidadDeTrabajo`:

```csharp
// src/EJ-N3.16.Tramos.Infrastructure/DependencyInjection.cs
using Tramos.Application.Lectura;
// …
        services.AddScoped<IConsultaDeTramos, ConsultaDeTramos>();
```

Las pruebas nuevas están en la carpeta del ejemplo. La compuerta del contrato, el corazón de la prueba (`tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs`), es una lista y una comparación:

```csharp
// Cada campo como sale en el JSON (camelCase, lo que hace ASP.NET Core por omisión) y su tipo JSON.
private static readonly string[] CamposDecididos =
[
    "id: String",
    "codigo: String",
    "superficie: String",
    "progresivaOrigenKm: Number",
    "progresivaDestinoKm: Number",
];

// … en la prueba, después del alta y la consulta:
Assert.That(Forma(documento.RootElement), Is.EquivalentTo(CamposDecididos));

/// <summary>Los campos de un objeto JSON, cada uno con su tipo: «nombre: tipo».</summary>
private static string[] Forma(JsonElement objeto) =>
    objeto.EnumerateObject().Select(p => $"{p.Name}: {p.Value.ValueKind}").ToArray();
```

Resultado medido. Con el contrato, la consulta por Id da 200 con cinco campos (paso 4):

```text
< {"id":"59b307d7-8d02-4669-b44d-c76033591357","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
```

`GET /api/tramos?ruta=RN9999` devuelve `RN99990020` y `RN99990030`, en orden de progresiva; `?ruta=RH0001`, `[]`; sin `ruta`, 400. Las cuatro pruebas de la compuerta, en verde; todo el ejemplo, 112 pruebas en verde con base (paso 11).

**Las fallas provocadas** (pasos 6 a 9), cada una con un cambio de una línea en el controlador o en la entidad:

| Paso | Qué se cambió | Lo que dijo la compuerta |
| --- | --- | --- |
| 6 | La consulta devuelve `TramoDto` sin traducirlo a `TramoResponse` | en rojo: `Missing (1): < "superficie: String" >`, `Extra (1): < "superficie: Number" >`. Los nombres son los mismos; el tipo, no |
| 7 | La consulta devuelve la entidad, como en EJ-N3.3 | en rojo: `Missing (2): < "codigo: String", "superficie: String" >`, `Extra (4): < "codigo: Object", "estaIncompleto: False", "longitudKm: Number", "superficie: Number" >` |
| 8 | Además, un campo nuevo en `Tramo`: `public decimal CostoInternoPorKm => 1250000m;` | en rojo, y el campo nuevo aparece en `Extra (5)`: `"costoInternoPorKm: Number"` |
| 9 | El mismo campo nuevo, con el controlador del contrato otra vez | en verde: la respuesta tiene los mismos cinco campos y el costo no llega |

El paso 8 responde con una corrida la pregunta «¿qué llega al cliente si agrego un campo a la entidad?»: con la entidad, llega; con el contrato, no. `estaIncompleto: False` es el tipo JSON de un booleano en `false`. El campo nuevo es una propiedad calculada, sin columna: no hizo falta una migración.

**Las dos lecturas, en SQL** (paso 5, con el registro de EF Core). La consulta por Id carga la entidad entera, con las seis columnas de la tabla, y el contexto la sigue; la lista proyectada pide sólo cinco columnas, sin `RutaCodigo` en el `SELECT`, y el contexto no sigue ninguna entidad:

```text
SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
     FROM "Tramos" AS t
     WHERE t."RutaCodigo" = @codigo
```

El SQL pide sólo la columna `Codigo`, un texto; el `.Valor` que usa la proyección se arma después, en memoria, a partir de ese texto. Eso se deduce del SQL de esta corrida (EF Core 10.0.12 y Npgsql 10.0.3), no de la documentación de EF Core.

**La ruta de la consulta, como la guarda el alta** (paso 10). `?ruta=rn9999` y `?ruta=%20RN9999%20` dan los mismos dos tramos, porque la consulta pasa la ruta a mayúsculas y sin espacios, como dice el diccionario; sin esa línea, `rn9999` y ` RN9999 ` dan una lista vacía aunque los tramos existan: un 200 con `[]`, sin error ni aviso, porque la base compara el texto tal cual (falla provocada, paso 12 de la `SALIDA.md` de EJ-N3.16).

**Lo que la compuerta no ve.** Un campo con el mismo nombre, el mismo tipo JSON y otro significado (metros donde decía kilómetros) pasa. Y fija `"codigo: String"`, aunque `TramoResponse.Codigo` es `string?`: un tramo incompleto, que llegó sin código desde QGIS (C5), saldría con `"codigo": null`, de tipo `Null`, y la pondría en rojo sin que el contrato esté roto. Las pruebas de la compuerta consultan tramos con código, así que ese caso no se corrió (deducido del tipo: SIN VERIFICAR); un proyecto que lo necesite acepta los dos tipos para ese campo. Para eso hace falta el contrato publicado, con su descripción ([U-N3.2](#u-n3-2), EJ-N3.6), o una respuesta de ejemplo completa. La variante con un generador de mapeos es opcional y no se construyó: no hay salida que mostrar.

#### 5. Preguntas guía

- ¿Qué llega al cliente si agrego una columna a la tabla, o una propiedad a la entidad? ¿Cómo lo comprobás sin leer el código?
  *Pista:* el paso 8 de las fallas provocadas, al final de la [parte 4](#t-n3-1-5), y la cuarta pregunta de la parte 2.
- ¿Qué campo del Request decide el usuario y cuál pone el sistema?
  *Pista:* la segunda pregunta de la [parte 2](#t-n3-1-5) y `AltaDeTramoRequest`, en [T-N3.1.2, parte 4](#t-n3-1-2).
- Para cada campo de `TramoResponse`, ¿qué historia lo pide? Si un campo no tiene historia, ¿qué hacés?
  *Pista:* la primera pregunta de la [parte 2](#t-n3-1-5), con la cita de HC-3, y el párrafo de C1 de la parte 3.
- ¿Por qué la compuerta compara el tipo además del nombre? Dá el caso que lo muestra.
  *Pista:* el «Qué no es» de la cuarta pregunta de la [parte 2](#t-n3-1-5) y las fallas provocadas de la parte 4.
- ¿Cuándo proyectarías en la consulta y cuándo cargarías la entidad para copiarla?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-1-5) y «Las dos lecturas, en SQL», en la parte 4.
- ¿Cuándo no aplica? Cuando no hay un cliente fuera del proceso que dependa del contrato: un guion interno que lee y escribe la misma tabla no necesita un Response propio. Y no hace falta un modelo de lectura en Application si la consulta proyecta directo en Infrastructure y nadie más la usa: es criterio de esta guía mantenerlo, para que el controlador nunca reciba la entidad.
  *Pista:* la primera y la segunda pregunta de la [parte 2](#t-n3-1-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `return Ok(tramo);` con la entidad | `return Ok(AResponse(tramo));` con el contrato |
| La superficie sale como `1` | Sale como `"Pavimentada"`, la palabra del catálogo: un enum como número obliga al consumidor a mantener una tabla de equivalencias, y reordenarlo es «un cambio rompiente invisible» (`SER`) |
| El Request trae `Id` y `LongitudKm` | El Request trae sólo lo que decide quien llama; el Id lo pone el sistema y la longitud se calcula |
| Un mapeador automático copia todo lo que coincide por nombre | Una copia escrita a mano, o un `Select` en la consulta |
| La prueba del contrato compara sólo nombres | Compara nombre y tipo JSON |
| El mapeo pone `Superficie = Pavimentada` si viene vacía | El mapeo sólo copia; la falta de superficie la frena el contrato (400) |

**Antipatrones.** Devolver la entidad; pedir en la entrada lo que el usuario no decide (`ARQ`); un mapeador que «publica lo que la entidad tenga» (`SER`); una regla en el mapeo; recibir el Command como cuerpo HTTP, que ata el contrato público al caso de uso interno (`ARQ`).

**Puntos clave.**
- La API publica un contrato propio: entra un Request, sale un Response.
- Cada campo del Response tiene una historia que lo pide.
- Se mapea a mano o proyectando; el mapeo copia, no decide.
- Una prueba que compara nombre y tipo de cada campo es la compuerta del contrato.

#### 7. Anexo

Plantilla comentada del contrato de salida:

```csharp
/// ¿Qué historia pide este contrato, y con qué criterio de aceptación?
public record TramoResponse(
    Guid Id,                     // ¿Para qué lo necesita quien llama? (volver a pedirlo)
    string? Codigo,              // ¿Puede faltar? ¿En qué caso del diccionario?
    string Superficie,           // ¿Sale la palabra del catálogo o el número con que se guarda?
    decimal ProgresivaOrigenKm,  // ¿En qué unidad, y con qué precisión?
    decimal ProgresivaDestinoKm);
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Cada propiedad | ¿Qué historia la pide? Si ninguna, no va |
| Tipo | ¿Cómo sale en JSON: texto, número, booleano, objeto? |
| Nulable | ¿Hay un caso del diccionario en que falte? |
| El mapeo | ¿Dónde está la copia escrita a mano, o el `Select` que lo arma? |
| La prueba | ¿Qué lista de «nombre: tipo» afirma? |

**Lista de verificación.**
- [ ] Ninguna acción devuelve una entidad del dominio.
- [ ] Cada campo del Response nombra su historia.
- [ ] Los enums salen como palabra del catálogo.
- [ ] El mapeo no tiene ningún `if` del negocio.
- [ ] La prueba del contrato compara nombre y tipo, y se pone en rojo con un campo nuevo en la entidad.

**Fuentes.** `ARQ`, L1036, L1155, L2157, L2163 y §7.2 d (L2165-L2176). `SER`, *Serialización y modelos*, Lab-Documentos (público), revisión `19fa5b9`, L113 y L194-L202, https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Serializacion-y-Modelos.md, consultada el 2026-12-09. EJ-N3.16, `Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/` y su `SALIDA.md`, pasos 4 a 12, revisión `b2428a1`. `Caso-De-Estudio.md`, §3.2 (HC-3) y §4.3, en `01-Marco-De-Referencia/`.

<a id="u-n3-2"></a>
## U-N3.2 El contrato: OpenAPI

Marca PPS: esencial · [T-N3.2.4](#t-n3-2-4), sin fuente en el Plan

**Qué es.** Al terminar [U-N3.1](#u-n3-1), la API del tramo ya responde, pero quien la quiere usar (el panel, una prueba, la app de la guía 7 o el compañero que escribe el cliente) tiene que leer el controlador para saber qué direcciones hay, qué mandar y qué le pueden contestar. Esta unidad hace que la API publique esa información en un documento que un programa y una persona pueden leer: el documento OpenAPI. También declara en él qué operaciones piden credencial, lo compara con un contrato escrito antes del código y deja probar la API desde una página, Scalar. Quién emite la credencial se trata en [U-N3.3](#u-n3-3), y qué nivel puede hacer cada operación, en [U-N3.4](#u-n3-4). El panel del caso llama a la API con su cookie ([U-N3.3](#u-n3-3)); el token Bearer de esta unidad es para los clientes de afuera y para las pruebas.

**Para quién.** El practicante que expone la porción del tramo (E1) y después la del bacheo (E2). Con el desarrollo tradicional (B) o con SDD (C), porque el contrato es el mismo y cambia sólo qué nace primero (C1). Lo usan también quien prueba la API ([U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3), guía 2) y quien verifica el código contra la spec ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4), guía 5). E1 a E7 son los escenarios del caso; C1 a C5, los contextos que cambian la respuesta, e I0 a I7, los incrementos en que se construye; los define el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos) e [incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Publicar el documento OpenAPI de la API del tramo, con cada operación, sus códigos y su seguridad; compararlo con el contrato escrito primero; y probar que lo que declara de la seguridad es lo que la API exige. Se comprueba con el punto 3 de la definición de terminado del Plan de Trabajo de la PPS, «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla», y con lo que pide la ficha de la unidad: «el documento lista cada operación» (el temario de las guías) con sus códigos, y una prueba verifica que existe; aquí, con las pruebas del contrato de EJ-N3.6 en verde y respondiendo la pregunta identificadora de [T-N3.2.1](#t-n3-2-1) y la de [T-N3.2.3](#t-n3-2-3).

**Qué hay que saber antes.**
- [U-N3.1](#u-n3-1) (guía 1, el controlador del tramo con su Request y su Response): el documento describe esa API, y nada más.
- [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, `Program.cs` y sus dos mitades): aquí se suman servicios en la primera mitad y direcciones en la segunda.
- [T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3) (guía 1, el proyecto `Contracts`): el Request y el Response que el documento describe viven allí.
- Levantar PostgreSQL en un contenedor ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), complemento de Entorno), sólo para las pruebas con base.
- **Prerrequisito invertido.** El token que esta unidad usa para probar se da hecho: lo firma la prueba con una clave inventada. Se aprende en [U-N3.3](#u-n3-3). La matriz nivel × operación se da hecha en `Caso-De-Estudio.md` §6; se aprende a convertir en políticas en [U-N3.4](#u-n3-4).
- Las historias HC-2, HC-3 y HC-5 se dan hechas en `Caso-De-Estudio.md` §3.2; se aprenden a escribir en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base: EJ-N3.6 (AC, construido).** Atraviesa las cuatro secciones; cada una lo nombra y usa una parte.
- **Qué demuestra:** que quien llama puede saber qué operaciones hay, qué mandar, qué le responden y que cada una pide un token, sin leer el código; que el documento generado se puede comparar con el contrato escrito primero; y que lo que el documento declara de la seguridad es lo que la API exige.
- **Precondiciones:** la carpeta de EJ-N3.16 ([T-N3.1.5](#t-n3-1-5)), de la que es copia; el SDK de .NET 10 (`mcr.microsoft.com/dotnet/sdk:10.0.403`) y, para las pruebas con base, `postgis/postgis:18-3.7`. Los datos son los del conjunto de ejemplo del caso, ILUSTRATIVOS.
- **Qué suma a EJ-N3.16:** el contrato escrito primero (`contrato/tramos-v1.openapi.json`); `AddOpenApi` y `MapOpenApi`; Scalar; dos transformers que declaran el esquema Bearer y, en cada operación, el requisito y el 401; la autenticación con token y la política de respaldo; los códigos de cada acción en el controlador; y las pruebas del contrato.
- **Paquetes:** `Microsoft.AspNetCore.OpenApi` 10.0.16, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Scalar.AspNetCore` 3.4.4, las estables vigentes de nuget.org (los dos de Microsoft, en la línea 10.0; Scalar tiene su propia numeración), publicadas el 2026-12-08 (`Directory.Packages.props` de la raíz del repositorio de guías). NuGet resolvió `Microsoft.OpenApi` 2.13.0 (`SALIDA.md`, «Qué se corrió»).
- **Resultado esperado, medido:** 79 pruebas en verde sin base y 119 con base; tres fallas provocadas en rojo (sin `MapOpenApi`, un campo del Response renombrado, sin la política de respaldo).
- **Dónde:** `Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09), en la revisión `b2428a1`.

**Temas.** [T-N3.2.1 OpenAPI nativo de .NET 10](#t-n3-2-1) · [T-N3.2.2 Seguridad declarada](#t-n3-2-2) · [T-N3.2.3 El contrato en B y en C](#t-n3-2-3) · [T-N3.2.4 Esquema Bearer en Scalar](#t-n3-2-4)

<a id="t-n3-2-1"></a>
### T-N3.2.1 OpenAPI nativo de .NET 10

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.6 (AC, construido: el ejemplo base); EJ-N3.5 (E: código existente en el laboratorio público, salida del 2026-12-09); EJ-N3.4 (Ext pendiente: todavía no está publicado en su fuente; ver la parte 4)

#### 1. Resumen ejecutivo

**Qué se aprende.** A hacer que la API del tramo genere y publique su documento OpenAPI, a leer qué dice de cada operación y a escribir la prueba que se pone en rojo si el documento deja de publicarse.

**Qué se necesita.** El controlador del tramo de [U-N3.1](#u-n3-1) y las dos mitades de `Program.cs` ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)).

Una API sin descripción obliga a quien llama a leer el código, o a preguntarle al autor. OpenAPI es un formato estándar para describir una API HTTP en JSON, y .NET 10 lo genera desde el mismo código de los controladores: dos líneas en `Program.cs` y el documento queda en una dirección fija. La sección muestra qué ve el generador solo y qué hay que decirle, y cierra con la prueba que vigila que el documento siga allí. Le sirve a quien construye la API y a quien la consume.

#### 2. Definición

**¿Cómo sabe quien llama qué operaciones hay y qué mandar, sin leer el código?**

**Respuesta: por el documento OpenAPI, una descripción en JSON de cada operación de la API: dirección, verbo, parámetros, cuerpo que pide, códigos que responde con su cuerpo, y los modelos de datos.**

Lo dice la especificación: «The OpenAPI Specification (OAS) defines a standard, programming language-agnostic interface description for HTTP APIs, which allows both humans and computers to discover and understand the capabilities of a service without requiring access to source code, additional documentation, or inspection of network traffic» ([OpenAPI 3.1.1](https://spec.openapis.org/oas/v3.1.1.html#abstract), «What is the OpenAPI Specification?», al principio de la página). Resuelve que el panel, una prueba y otro equipo sepan cómo llamar sin abrir `TramosController.cs`, y que una herramienta pueda armar un cliente o una página de prueba. **Qué no es:** la página que lo muestra. Scalar o Swagger UI son interfaces sobre el documento; el documento es el JSON que ellas leen. Tampoco es el proyecto `Contracts` de [T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3): ese comparte tipos de C# con un cliente .NET; el documento OpenAPI lo lee cualquier lenguaje. Ni es un `README.md` que cuenta la API en prosa: el README lo lee una persona; el documento OpenAPI tiene una forma fija que también lee un programa.

**¿Qué tiene que hacer la API para producir ese documento sin que nadie lo escriba a mano?**

**Respuesta: registrar el generador con `AddOpenApi()` en la primera mitad de `Program.cs` y publicar el documento con `MapOpenApi()` en la segunda; queda en `/openapi/v1.json`.**

Microsoft lo describe así: «The Microsoft.AspNetCore.OpenApi package provides built-in support for OpenAPI document generation in ASP.NET Core»; «Adds OpenAPI services using the AddOpenApi extension method on the app builder's service collection»; «Maps an endpoint for viewing the OpenAPI document in JSON format with the MapOpenApi extension method on the app»; y «By default, the OpenAPI endpoint registered via a call to MapOpenApi exposes the document at the /openapi/{documentName}.json endpoint» ([Microsoft Learn, *Generate OpenAPI documents*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0), vista 10.0). La versión del formato: «In .NET 10, the default is 3.1» (misma página); EJ-N3.6 lo midió: `openapi: 3.1.1`. **Qué no es:** una interfaz. «Interactive UIs such as Swagger UI or Scalar are not included by default and must be added separately» (misma página): Scalar es otro paquete y otra línea. Tampoco es un archivo del repositorio: el documento generado se arma al pedirlo, desde el código que corre.

**¿Qué sabe el generador de una operación sin que se lo digan, y qué hay que decirle?**

**Respuesta: ve la dirección, el verbo, los parámetros, el tipo del cuerpo y el tipo que devuelve la acción; los demás códigos que la acción puede responder se le declaran con `[ProducesResponseType]`.**

Resuelve que el documento diga todo lo que la acción puede contestar, no sólo el caso feliz. En EJ-N3.6 todos los códigos están declarados con `ProducesResponseType` en el controlador, también los dos 200 de las consultas (`ProducesResponseType<TramoResponse>` y `ProducesResponseType<IReadOnlyList<TramoResponse>>`), además del 201, el 400, el 404 y el 422; el documento medido los lista (parte 4). Sin esos atributos lo midió una falla provocada (paso 11 de `SALIDA.md`): cada operación queda con un 200 y el 401 del transformer, y nada más. En las dos consultas, ese 200 trae el tipo que devuelve la acción (`ActionResult<…>`); en el alta, que devuelve `IActionResult`, es un 200 sin cuerpo, aunque la acción responde 201. El 400, el 404 y el 422 desaparecen, y con ellos los esquemas `ProblemDetails` y `ValidationProblemDetails`. **Qué no es:** una lectura del código de la acción. El generador no entra al `catch` que devuelve el 422: si no se declara, quien llama no se entera de que existe.

**¿Quién avisa si un cambio deja a la API sin publicar su documento?**

**Respuesta: una prueba automática que pide el documento y se pone en rojo si no está.**

Resuelve que el contrato no desaparezca sin que nadie lo note: borrar `MapOpenApi()` compila igual. EJ-N3.5 y EJ-N3.6 lo miden en la parte 4. **Qué no es:** la prueba de la página de Scalar. En los dos ejemplos, sin el documento, la página se sigue sirviendo y su prueba sigue en verde.

Términos de apoyo: documento OpenAPI, especificación OpenAPI, generador, transformer (se define en [T-N3.2.2](#t-n3-2-2)), interfaz de prueba.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El documento del alta y la consulta del tramo: `POST /api/tramos`, `GET /api/tramos`, `GET /api/tramos/{id}` con sus códigos | C3: en I1 se publica para la entidad de ejemplo; en I2, para el tramo ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)) |
| E2 | El bacheo entra al documento cuando tenga controlador; mientras tanto, sólo está en el contrato escrito ([T-N3.2.3](#t-n3-2-3)) | Ninguno |
| E3, E6 · No aplica | El técnico corrige la geometría desde QGIS contra la base (E3), y la revisión en oficina (E6) no tiene API propia en esta guía | — |
| E4 | En otra computadora el documento sale igual: es parte del código. Sólo se publica en desarrollo (parte 4) | La dirección del servidor que el documento anuncia depende de dónde corre |
| E5 | La app de la cuadrilla puede leer el mismo documento para conocer la API (U-N13.8, A CONSTRUIR, guía 7) | C2: cliente MAUI |
| E7 | Al partir una historia en tareas, «publicar la operación en el documento» es parte de terminar el endpoint | C1: ver abajo |

En C1, con B el documento se genera del código y se lee después; con C, el contrato se escribe antes en la spec y el generado se compara con él ([T-N3.2.3](#t-n3-2-3)).

#### 4. Ejemplos concretos

**EJ-N3.6 (AC, construido; el ejemplo base, ver la apertura).** Lo que usa este tema: el generador, la dirección del documento y los códigos de cada acción.

El proyecto WebAPI suma tres referencias a paquetes, sin versión, porque las versiones viven en el `Directory.Packages.props` de la raíz:

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.OpenApi" />
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" />
  <PackageReference Include="Scalar.AspNetCore" />
</ItemGroup>
```

```xml
<PackageVersion Include="Microsoft.AspNetCore.OpenApi" Version="10.0.16" />
<PackageVersion Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.16" />
<PackageVersion Include="Scalar.AspNetCore" Version="3.4.4" />
```

`Program.cs` completo. Lo nuevo frente a EJ-N3.16: los números estrictos, `AddOpenApi` con sus dos transformers, la autenticación y la política de respaldo (primera mitad); `UseAuthentication`, `UseAuthorization`, el documento y Scalar (segunda mitad). La seguridad se explica en [T-N3.2.2](#t-n3-2-2) y [T-N3.2.4](#t-n3-2-4); los números, en [T-N3.2.3](#t-n3-2-3).

```csharp
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Infrastructure;
using Tramos.WebAPI.OpenApi;

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// Los números del JSON, sólo como números. Por omisión, ASP.NET Core también acepta "12.5" (texto) donde va un
// número, y el documento generado lo declara («number|string»). El contrato dice «number»: el código se ajusta al
// contrato. Se fija en los dos lugares: el de los controladores (lo que la API acepta) y el que lee el generador
// del documento (lo que la API declara).
builder.Services.AddControllers()                  // los controladores, con su validación
    .AddJsonOptions(o => o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddProblemDetails();             // los errores, en formato ProblemDetails
builder.Services.AddScoped<AltaDeTramoHandler>();  // el caso de uso del alta, tal cual
builder.Services.AddScoped<ObtenerTramoPorIdHandler>(); // la consulta por Id, que devuelve el modelo de lectura

// El documento OpenAPI, generado desde el código. Los dos transformers agregan lo que el generador no sabe solo:
// el esquema de seguridad Bearer (documento) y, en cada operación que pide credencial, el requisito y su 401.
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaBearer>();
    opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();
});

// Quién llama: un token Bearer firmado. La clave, el emisor y la audiencia salen de la configuración (sección
// «Autenticacion»; en desarrollo, variables de entorno como Autenticacion__ClaveDeFirma), nunca del repositorio.
// Sin clave, ningún token es válido y toda operación protegida responde 401. Quién emite el token es otro tema.
var autenticacion = builder.Configuration.GetSection("Autenticacion");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        var clave = autenticacion["ClaveDeFirma"];
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = autenticacion["Emisor"],
            ValidAudience = autenticacion["Audiencia"],
            IssuerSigningKey = string.IsNullOrEmpty(clave) ? null : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            ClockSkew = TimeSpan.Zero,
        };
    });

// Toda operación pide credencial salvo la que se marca pública a propósito (AllowAnonymous). Es la fila «Sin
// identificar → 401» de la matriz nivel × operación del caso. Los niveles 1 y 2 (403) todavía no están.
builder.Services.AddAuthorization(opciones =>
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 404 o un 405 sin cuerpo también sale en ProblemDetails

app.UseAuthentication();     // lee el token, si viene
app.UseAuthorization();      // decide: sin usuario identificado, 401

// El documento y su página, sólo en desarrollo (como la plantilla), y públicos a propósito: quien llama los lee antes
// de tener un token. El documento queda en /openapi/v1.json y la página en /scalar/v1.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference(opciones => opciones
            .WithTitle("Tramos — API")
            .AddPreferredSecuritySchemes([EsquemaBearer.Nombre]))
        .AllowAnonymous();
}

// Las capas que la WebAPI alcanza por sus referencias. No es una operación del caso: no entra en el documento y
// queda pública, como en los pasos anteriores.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

app.Run();
```

Cómo se lee lo de este tema: `AddOpenApi(...)` registra el generador; `app.MapOpenApi()` publica el documento en `/openapi/v1.json`, y `.AllowAnonymous()` lo deja leer sin token, porque quien llama lo necesita antes de tener uno. Las dos líneas están dentro de `if (app.Environment.IsDevelopment())`, como en el ejemplo de Microsoft, que también publica el documento sólo en desarrollo (página citada en la parte 2). Fuera de desarrollo la API no publica el documento; publicarlo en producción es una decisión del proyecto, que esta guía no toma. `/capas` lleva `.ExcludeFromDescription()`: no es una operación del caso y no entra al documento.

`TramosController.cs` completo. Frente a EJ-N3.16 cambian sólo los atributos `ProducesResponseType`, uno por cada código que la acción puede responder:

```csharp
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
/// Los ProducesResponseType declaran en el documento OpenAPI los códigos que cada acción puede responder: el
/// generador sólo ve el tipo que devuelve la acción (200), no los 400, 404 o 422 que salen de su código. El 401 lo
/// agrega el transformer de seguridad.
/// </summary>
[ApiController]
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;

    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
    }

    /// <summary>POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(ACommand(request), ct);
        }
        catch (DomainException ex)
        {
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: un tramo. La entidad se convierte en Application (TramoDto.From) y aquí, en Response.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<TramoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TramoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
        return tramo is null ? NotFound() : Ok(AResponse(tramo));
    }

    /// <summary>GET /api/tramos?ruta=RN9999: los tramos de una ruta, proyectados en la consulta.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TramoResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<TramoResponse>>> DeLaRuta([FromQuery] string ruta, CancellationToken ct)
    {
        var tramos = await _consulta.DeLaRutaAsync(ruta, ct);
        return Ok(tramos.Select(AResponse).ToList());
    }

    // Entrada: del contrato al Command. Quien llama decide estos cuatro datos; el Id lo pone el sistema.
    // El código puede faltar: el caso de uso lo exige y responde 422.
    private static AltaDeTramoCommand ACommand(AltaDeTramoRequest request) => new(
        request.Codigo ?? "",
        Enum.Parse<Superficie>(request.Superficie!),
        request.ProgresivaOrigenKm!.Value,
        request.ProgresivaDestinoKm!.Value);

    // Salida: del modelo de lectura al contrato. Aquí se decide, campo por campo, qué se publica.
    private static TramoResponse AResponse(TramoDto tramo) => new(
        tramo.Id,
        tramo.Codigo,
        tramo.Superficie.ToString(),
        tramo.ProgresivaOrigenKm,
        tramo.ProgresivaDestinoKm);
}
```

Una aclaración sobre el comentario de la clase: dice que el generador «sólo ve el tipo que devuelve la acción (200)», pero en este controlador los dos 200 también están declarados con `ProducesResponseType`. Sin esos atributos, el generador pone un 200 en cada operación, también en el alta, que responde 201 (medido; parte 2).

Precondiciones: la carpeta del ejemplo y los dos contenedores. La base y el SDK se levantan así (`SALIDA.md`, «Qué se corrió»), desde la raíz del repositorio de guías (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run -d --rm --name ej-n3-6-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-6-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n3-6-pg   # al terminar
```

Y dentro del contenedor del SDK, en la carpeta del ejemplo:

```bash
dotnet test EJ-N3.6-Contrato-OpenAPI.slnx --filter "Category!=Base"   # sin base: el contrato, los 401 y Scalar
dotnet test EJ-N3.6-Contrato-OpenAPI.slnx                             # todo, con base
```

Resultado, tal como lo imprimió la prueba que pide el documento sin token (`SALIDA.md`, paso 3):

```text
> GET /openapi/v1.json (sin token)
< 200 OK; application/json; charset=utf-8
openapi: 3.1.1
POST  /api/tramos          [201, 400, 422, 401]
GET   /api/tramos          [200, 400, 401]
GET   /api/tramos/{id}     [200, 404, 401]
```

Tres operaciones, cada una con sus códigos, y `/capas` no aparece. El 401 lo agrega el transformer de [T-N3.2.2](#t-n3-2-2). El documento completo está en el mismo paso; dos detalles que conviene ver allí: el título que pone el generador es `Tramos.WebAPI | v1`, y la dirección del servidor, `http://localhost/`, la del servidor de pruebas.

La prueba que pide el documento es la primera de `DocumentoOpenApiTests.cs`. El archivo trae las cinco pruebas del contrato; cada sección explica la suya. Completo:

```csharp
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// El contrato de la API, sin base: el documento generado se publica, coincide con el contrato escrito primero
/// (contrato/tramos-v1.openapi.json) salvo lo que todavía no tiene código, y lo que declara de la seguridad es lo que
/// la API exige.
/// </summary>
public class DocumentoOpenApiTests
{
    /// <summary>
    /// Lo que el contrato escrito primero dice y el código todavía no tiene: el bacheo (HC-5) y el 403 de los niveles.
    /// Si el código lo suma, la línea sale de esta lista; si el código cambia otra cosa, la prueba lo marca.
    /// </summary>
    private static readonly string[] PendienteDeCodigo =
    [
        "GET /api/bacheos/{id}",
        "GET /api/bacheos/{id} · 200: BacheoResponse",
        "GET /api/bacheos/{id} · 401: sin cuerpo",
        "GET /api/bacheos/{id} · 404: ProblemDetails",
        "GET /api/bacheos/{id} · parámetro id en path: string",
        "GET /api/bacheos/{id} · seguridad Bearer",
        "POST /api/tramos/{tramoId}/bacheos",
        "POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string",
        "POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest",
        "POST /api/tramos/{tramoId}/bacheos · seguridad Bearer",
        "POST /api/tramos · 403: sin cuerpo",
        "AltaDeBacheoRequest.areaM2: number",
        "AltaDeBacheoRequest.progresivaKm: number",
        "BacheoResponse.areaM2: number",
        "BacheoResponse.estado: string",
        "BacheoResponse.id: string",
        "BacheoResponse.progresivaKm: number",
        "BacheoResponse.tramoId: string",
    ];

    /// <summary>
    /// Lo que el documento generado dice distinto, sabido: los tres datos obligatorios del alta. El contrato dice
    /// «string» y «number»; el generado, «null|string» y «null|number», porque el pedido usa tipos que admiten null para
    /// que [Required] responda 400 cuando falta el dato. Un null también da 400: el generado describe el tipo de C#,
    /// no lo que la API acepta. Es un caso en que el documento generado no alcanza como contrato.
    /// </summary>
    private static readonly (string Contrato, string Generado)[] DiferenciasSabidas =
    [
        ("AltaDeTramoRequest.superficie: string", "AltaDeTramoRequest.superficie: null|string"),
        ("AltaDeTramoRequest.progresivaOrigenKm: number", "AltaDeTramoRequest.progresivaOrigenKm: null|number"),
        ("AltaDeTramoRequest.progresivaDestinoKm: number", "AltaDeTramoRequest.progresivaDestinoKm: null|number"),
    ];

    private WebApplicationFactory<Program> _fabrica = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        _fabrica = ApiSinBase.Crear();
        _cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Apagar()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    [Test]
    public async Task El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos()
    {
        var respuesta = await _cliente.GetAsync("/openapi/v1.json");
        var json = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"> GET /openapi/v1.json (sin token)");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; {respuesta.Content.Headers.ContentType}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        TestContext.Out.WriteLine($"openapi: {documento.RootElement.GetProperty("openapi").GetString()}");
        foreach (var ruta in documento.RootElement.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
            TestContext.Out.WriteLine($"{verbo.Name.ToUpperInvariant(),-5} {ruta.Name,-20} " +
                $"[{string.Join(", ", verbo.Value.GetProperty("responses").EnumerateObject().Select(r => r.Name))}]");

        TestContext.Out.WriteLine("");
        TestContext.Out.WriteLine("El documento generado, completo:");
        TestContext.Out.WriteLine(JsonSerializer.Serialize(documento.RootElement, new JsonSerializerOptions { WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    }

    [Test]
    public async Task El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo()
    {
        using var generado = JsonDocument.Parse(await _cliente.GetStringAsync("/openapi/v1.json"));
        using var escrito = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "contrato", "tramos-v1.openapi.json")));

        var delCodigo = Firma.De(generado.RootElement);
        var delContrato = Firma.De(escrito.RootElement);
        var soloEnElContrato = delContrato.Except(delCodigo).ToList();
        var soloEnElCodigo = delCodigo.Except(delContrato).ToList();

        TestContext.Out.WriteLine($"Firma del contrato escrito: {delContrato.Count} líneas; del documento generado: {delCodigo.Count}; en las dos: {delContrato.Intersect(delCodigo).Count()}.");
        TestContext.Out.WriteLine("");
        TestContext.Out.WriteLine("En las dos:");
        foreach (var l in delContrato.Intersect(delCodigo)) TestContext.Out.WriteLine($"  = {l}");
        TestContext.Out.WriteLine($"Sólo en el contrato escrito ({soloEnElContrato.Count}):");
        foreach (var l in soloEnElContrato) TestContext.Out.WriteLine($"  - {l}");
        TestContext.Out.WriteLine($"Sólo en el documento generado ({soloEnElCodigo.Count}):");
        foreach (var l in soloEnElCodigo) TestContext.Out.WriteLine($"  + {l}");

        Assert.Multiple(() =>
        {
            Assert.That(soloEnElCodigo, Is.EquivalentTo(DiferenciasSabidas.Select(d => d.Generado)),
                "El código publica algo que el contrato no dice.");
            Assert.That(soloEnElContrato, Is.EquivalentTo(PendienteDeCodigo.Concat(DiferenciasSabidas.Select(d => d.Contrato))),
                "El contrato dice algo que el código no cumple.");
        });
    }

    [Test]
    public async Task Cada_operacion_que_declara_seguridad_responde_401_sin_token()
    {
        using var generado = JsonDocument.Parse(await _cliente.GetStringAsync("/openapi/v1.json"));
        var probadas = 0;

        foreach (var ruta in generado.RootElement.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
        {
            var declara = verbo.Value.TryGetProperty("security", out var s) && s.GetArrayLength() > 0;
            var direccion = ruta.Name.Replace("{id}", Guid.NewGuid().ToString()) + (ruta.Name == "/api/tramos" ? "?ruta=RN9999" : "");
            using var pedido = new HttpRequestMessage(new HttpMethod(verbo.Name.ToUpperInvariant()), direccion);
            if (verbo.Name == "post")
                pedido.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            var respuesta = await _cliente.SendAsync(pedido);
            TestContext.Out.WriteLine($"> {pedido.Method} {direccion} (sin token; declara seguridad: {(declara ? "sí" : "no")})");
            TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; WWW-Authenticate: {respuesta.Headers.WwwAuthenticate}");

            Assert.That(declara, Is.True, $"{pedido.Method} {ruta.Name} no declara seguridad.");
            Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(respuesta.Headers.WwwAuthenticate.ToString(), Does.StartWith("Bearer"));
            probadas++;
        }
        Assert.That(probadas, Is.EqualTo(3));
    }

    [Test]
    public async Task Un_token_vencido_o_firmado_con_otra_clave_tambien_401()
    {
        foreach (var (que, token) in new[]
                 {
                     ("vencido", TokenDePrueba.Crear(vencido: true)),
                     ("de otra clave", TokenDePrueba.Crear(clave: "otra-clave-de-32-caracteres-o-mas-que-la-api-no-conoce")),
                 })
        {
            using var pedido = new HttpRequestMessage(HttpMethod.Get, "/api/tramos?ruta=RN9999");
            pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var respuesta = await _cliente.SendAsync(pedido);
            TestContext.Out.WriteLine($"> GET /api/tramos?ruta=RN9999 (token {que})");
            TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; WWW-Authenticate: {respuesta.Headers.WwwAuthenticate}");
            Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }

    [Test]
    public async Task Scalar_se_sirve_sin_credencial_apunta_al_documento_y_ofrece_el_esquema_Bearer()
    {
        var respuesta = await _cliente.GetAsync("/scalar/v1");
        var html = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"> GET /scalar/v1 (sin token)");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; {respuesta.Content.Headers.ContentType}");
        foreach (var linea in html.Split('\n').Where(l => l.Contains("openapi/v1.json") || l.Contains("Bearer") || l.Contains("<title>")))
            TestContext.Out.WriteLine($"< {linea.Trim()}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(respuesta.Content.Headers.ContentType!.MediaType, Is.EqualTo("text/html"));
        Assert.That(html, Does.Contain("openapi/v1.json").And.Contain("Bearer"));
    }
}
```

El comentario de `DiferenciasSabidas` dice que «Un null también da 400», y lo midió una prueba de comprobación, escrita para esa corrida y borrada después (paso 12 de `SALIDA.md`): con token y sin base, el alta con `"superficie": null` responde 400 con dos errores para el campo, `The Superficie field is required.` y el de `AllowedValues`; con `"progresivaOrigenKm": null`, 400 con `The ProgresivaOrigenKm field is required.`.

`ApiSinBase.cs`, la API dentro del proceso de la prueba, sin abrir la base, con `WebApplicationFactory` (las pruebas de la API se enseñan en la guía 2, [U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3)):

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// La API dentro del proceso, sin base: el documento, la página de Scalar y los 401 no la necesitan, porque la
/// autorización corta el pedido antes de llegar al controlador. La cadena de conexión apunta a una base que no se
/// abre nunca. La API acepta los tokens de TokenDePrueba. El entorno es Development, el de la plantilla.
/// </summary>
public static class ApiSinBase
{
    public static WebApplicationFactory<Program> Crear() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", "Host=localhost;Database=no_se_abre");
            TokenDePrueba.Configurar(web);
        });
}
```

El proyecto de pruebas copia el contrato escrito junto a la prueba (lo usa [T-N3.2.3](#t-n3-2-3)):

```xml
<!-- El contrato escrito primero viaja con las pruebas, que lo comparan con el documento generado. -->
<ItemGroup>
  <None Include="..\..\contrato\tramos-v1.openapi.json" Link="contrato\tramos-v1.openapi.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

**Falla provocada: la API deja de publicar el documento.** Se comenta `MapOpenApi` y se corren las pruebas del contrato (`SALIDA.md`, paso 7):

```text
$ diff /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
74c74
<     app.MapOpenApi().AllowAnonymous();
---
>     // app.MapOpenApi().AllowAnonymous();
[…]
  Failed El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos [72 ms]
  Error Message:
     Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  Unauthorized
[…]
Failed!  - Failed:     3, Passed:     2, Skipped:     0, Total:     5, Duration: 715 ms - Tramos.WebAPI.Tests.dll (net10.0)
```

Tres de cinco en rojo, y con **401**, no 404: con la política de respaldo de [T-N3.2.2](#t-n3-2-2), una dirección que no existe también pide token. La prueba de Scalar sigue en verde: la página se sirve aunque el documento no esté.

**EJ-N3.5 (E: código existente, salida del 2026-12-09).** Demuestra la misma vigilancia en una API sin identidad. Precondiciones: un clon del laboratorio público `hdcm-dev/Lab-E2E.WebBlazor` en `1f02f402054f8b256489e875e10879852dcfc16d` (2026-11-22) y el SDK 10.0.403; el laboratorio usa sus propios paquetes (`Microsoft.AspNetCore.OpenApi` 10.0.11, `Scalar.AspNetCore` 2.17.3). Resultado esperado: dos pruebas en verde; sin `app.MapOpenApi();`, la del documento en rojo. Dónde: la prueba, [`tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs) (último cambio `946d023`); la API, `src/MovilidadUrbana.ApiWeb/Program.cs:L24` (`AddOpenApi`) y `L38` (`MapOpenApi`); la salida, `Ejemplos/01-Clean/EJ-N3.5-Prueba-De-Documentacion/SALIDA.md` (corrida del 2026-12-09, revisión `264647b`). El código no se copia: se lee en el laboratorio.

Las dos pruebas en verde (paso 1) y la falla provocada (paso 2):

```text
  Passed ElContratoOpenApiDeclaraLasRutas [984 ms]
  Passed ScalarSeSirveYApuntaAlContrato [60 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
[…]
$ diff /tmp/Program.cs.orig src/MovilidadUrbana.ApiWeb/Program.cs
38c38
<     app.MapOpenApi();
---
>     // app.MapOpenApi();
[…]
  Failed ElContratoOpenApiDeclaraLasRutas [1 s]
  Error Message:
   System.Net.Http.HttpRequestException : Response status code does not indicate success: 404 (Not Found).
[…]
  Passed ScalarSeSirveYApuntaAlContrato [89 ms]

Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
```

Aquí la dirección que falta da **404**: el laboratorio no tiene política de respaldo. Es la diferencia con EJ-N3.6, medida en los dos.

**EJ-N3.4 (Ext pendiente; ruta y revisión: A CONSTRUIR, al publicarse).** Una captura del documento y de la página de Scalar de una API con token, todavía sin publicar en el repositorio público del laboratorio: el lector no la puede abrir, y queda SIN VERIFICAR hasta que se publique. Este tema no depende de ella: lo que mostraba (el documento, el esquema Bearer y la página de Scalar) lo cubre EJ-N3.6, medido.

#### 5. Preguntas guía

- ¿Lista el documento cada operación del tramo con sus códigos? ¿Falta alguno de los que la acción puede responder?
  *Pista:* el documento que imprimió la prueba, en la [parte 4](#t-n3-2-1), contra los `ProducesResponseType` de `TramosController.cs`; y la tercera pregunta de la parte 2.
- ¿Qué prueba falla si el documento deja de publicarse? ¿Y cuál no lo detecta?
  *Pista:* la falla provocada de EJ-N3.6 y la de EJ-N3.5, al final de la [parte 4](#t-n3-2-1), y el «Qué no es» de la cuarta pregunta de la parte 2.
- Agregaste una acción que devuelve 409 desde un `catch`: ¿qué hay que tocar para que el documento lo diga?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-2-1) y los atributos de `TramosController.cs`, en la parte 4.
- ¿Cuándo no aplica? Cuando nadie fuera del proceso llama a la API: si el panel usara el caso de uso en el mismo proceso ([T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3)), no habría a quién describirle la API. Y el documento generado no alcanza como contrato cuando lo que importa es lo que la API acepta y no el tipo de C# que lo recibe ([T-N3.2.3](#t-n3-2-3)).
  *Pista:* [T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3) y la tercera pregunta de [T-N3.2.3, parte 2](#t-n3-2-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El documento dice que el alta responde 201 y nada más | El alta declara 201, 400, 422 y 401, cada falla con su cuerpo |
| Sólo hay una prueba de la página de Scalar | Una prueba pide `/openapi/v1.json`, y su falla se provocó y se vio en rojo |
| Una prueba que dice en su descripción «declara las ocho rutas» y busca cuatro, como texto (la de EJ-N3.5) | Una prueba que recorre el documento y cuenta lo que comprueba |
| Una operación interna (`/capas`) aparece en el documento | Lo que no es del caso lleva `ExcludeFromDescription()` |

**Antipatrones.** Escribir el documento a mano y dejar que el código cambie por su lado; publicarlo detrás del token sin un motivo escrito (criterio de esta guía: quien llama lo necesita antes de tener uno; Microsoft documenta la opción contraria, «Limit OpenAPI document access to authorized users», en la página citada en la parte 2, y es válida cuando el documento no debe ser público); creer que Scalar es el contrato; no declarar los códigos de falla porque «se ven en el código».

**Puntos clave.**
- El documento OpenAPI describe la API en JSON para personas y programas; Scalar es una página sobre él.
- `AddOpenApi()` registra el generador y `MapOpenApi()` lo publica en `/openapi/v1.json`; en .NET 10, en formato 3.1.
- El generador ve el tipo que devuelve la acción; los demás códigos se declaran con `ProducesResponseType`.
- Una prueba que pide el documento vigila que siga publicado; la de la página no alcanza.

#### 7. Anexo

Plantilla comentada de la tabla «qué publica la API», la que el practicante arma para revisar el documento generado:

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué verbo y qué dirección? ¿Qué historia la pide? |
| Parámetros | ¿Qué va en la dirección y qué en la consulta, con qué tipo? |
| Cuerpo que pide | ¿Qué modelo, y qué campos son obligatorios? |
| Respuestas | ¿Qué código sale cuando va bien y cuál por cada forma de fallar, con qué cuerpo? |
| Seguridad | ¿Pide credencial? ([T-N3.2.2](#t-n3-2-2)) |
| En el documento | ¿Aparece tal cual en `/openapi/v1.json`? |

**Lista de verificación.**
- [ ] `AddOpenApi()` y `MapOpenApi()` están en `Program.cs`, y el documento se publica sin credencial.
- [ ] Cada operación del caso aparece con todos sus códigos.
- [ ] Lo que no es del caso no aparece.
- [ ] Una prueba pide el documento, y se la vio en rojo sin `MapOpenApi()`.

**Fuentes.** OpenAPI Initiative, *OpenAPI Specification v3.1.1* (2024-10-24), «What is the OpenAPI Specification?», https://spec.openapis.org/oas/v3.1.1.html#abstract, consultada el 2026-12-09. Microsoft Learn, *Generate OpenAPI documents* (ASP.NET Core 10.0), https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0, consultada el 2026-12-09. nuget.org, `Microsoft.AspNetCore.OpenApi` 10.0.16 y `Scalar.AspNetCore` 3.4.4, con su URL en el `Directory.Packages.props` del repositorio de guías, consultadas el 2026-12-09. `hdcm-dev/Lab-E2E.WebBlazor` en `1f02f40`, `tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs`. EJ-N3.6 y EJ-N3.5, `Ejemplos/01-Clean/`, `SALIDA.md` del 2026-12-09.

<a id="t-n3-2-2"></a>
### T-N3.2.2 Seguridad declarada

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.6 (AC, construido; ver la apertura); EJ-N3.4 (Ext pendiente: todavía no está publicado en su fuente; ver [T-N3.2.1](#t-n3-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A declarar en el documento qué operaciones piden credencial y cuáles son públicas a propósito, y a probar que lo declarado es lo que la API exige.

**Qué se necesita.** El documento de [T-N3.2.1](#t-n3-2-1). Qué es una credencial se ve en [U-N3.3](#u-n3-3); aquí alcanza con saber que la API pide un token y responde 401 si no llega.

Quien llama necesita saber, antes de intentar, si una operación le va a pedir credencial. El documento lo dice operación por operación, pero lo dice porque alguien se lo agregó: el generador no sabe cómo se identifica quien llama. Y lo que el documento dice no protege nada: protege la API. Por eso la sección termina con una prueba que llama a cada operación sin token y comprueba el 401. Le sirve a quien publica la API y a quien la revisa.

#### 2. Definición

**¿Cómo sabe quien llama, sin leer el código, que una operación pide credencial?**

**Respuesta: por el requisito de seguridad de la operación en el documento (`security`), que nombra un esquema declarado en `components.securitySchemes`.**

La especificación define el requisito así: «Lists the required security schemes to execute this operation. The name used for each property MUST correspond to a security scheme declared in the Security Schemes under the Components Object» ([OpenAPI 3.1.1, §4.8.30](https://spec.openapis.org/oas/v3.1.1.html#security-requirement-object)). En EJ-N3.6, cada operación lleva `"security": [ { "Bearer": [] } ]` y una respuesta 401. **Qué no es:** el esquema. El esquema dice *cómo* se presenta la credencial (un token Bearer, [T-N3.2.4](#t-n3-2-4)); el requisito dice *qué* operación la pide. Por eso el requisito no depende del esquema: EJ-N3.6 usa un token Bearer, y si la identidad del panel llega a la API de otra forma, como lo resuelve [U-N3.3](#u-n3-3), cambia el esquema que el requisito nombra, no la regla de qué operación pide credencial.

**¿Qué pieza agrega al documento lo que el generador no sabe solo?**

**Respuesta: un transformer, una clase que recibe el documento, una operación o un esquema mientras se genera y lo modifica.**

«Operation transformers apply to each individual operation»; «Document transformers have access to the entire OpenAPI document» ([Microsoft Learn, *Customize OpenAPI documents*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-10.0), vista 10.0). EJ-N3.6 usa uno de operación para el requisito y el 401, y uno de documento para el esquema ([T-N3.2.4](#t-n3-2-4)). **Qué no es:** un atributo en el controlador. El transformer aplica una regla a todas las operaciones a la vez; el atributo dice algo de una acción.

**¿Qué queda público a propósito, y cómo se marca?**

**Respuesta: lo que quien llama necesita antes de tener credencial (el documento y la página de Scalar) se marca con `AllowAnonymous`, y el transformer no le pone requisito.**

Resuelve que la regla «todo pide credencial» tenga excepciones explícitas y visibles en el código. **Qué no es:** una operación que alguien se olvidó de proteger. Con la política de respaldo, lo que no se marca queda protegido; lo público es lo que se marcó.

**¿Cómo se sabe que lo que el documento declara es lo que la API exige?**

**Respuesta: con una prueba que recorre las operaciones del documento y llama a cada una sin credencial: toda la que declara seguridad tiene que responder 401.**

Resuelve el punto débil de esta sección: el documento y la API son dos piezas. En EJ-N3.6, la exigencia es la política de respaldo de `Program.cs`, y la declaración es el transformer; los dos siguen la misma regla, pero si se quita una, la otra sigue. La falla provocada lo mide (parte 4). **Qué no es:** leer el documento. Un documento que declara 401 en todas partes pasa cualquier revisión a ojo aunque la API no pida nada.

```mermaid
flowchart LR
  R["Regla: todo pide credencial,<br/>salvo lo marcado AllowAnonymous"]
  R --> P["Política de respaldo<br/>(Program.cs)"]
  R --> T["Transformer de operación<br/>(SeguridadDeCadaOperacion)"]
  P --> X["Lo que la API exige:<br/>401 sin token"]
  T --> D["Lo que el documento declara:<br/>security Bearer y 401"]
  X --> Q{"Prueba: ¿cada operación<br/>que declara, responde 401?"}
  D --> Q
```

Términos de apoyo: requisito de seguridad, esquema de seguridad, transformer, política de respaldo.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las tres operaciones del tramo declaran que piden token, y la prueba lo comprueba: es la columna «Sin identificar → 401» de la matriz del caso (`Caso-De-Estudio.md` §6) | C3: en I2, sobre el tramo |
| E2 | El bacheo, igual: el contrato escrito ya declara su seguridad ([T-N3.2.3](#t-n3-2-3)) | Ninguno |
| E3, E6 · No aplica | QGIS entra a la base con su propia cuenta, no por la API (E3); la revisión en oficina no tiene API propia en esta guía (E6) | — |
| E4 | En otra computadora la regla es la misma; la clave del token llega por configuración, nunca del repositorio ([U-N3.5](#u-n3-5)) | — |
| E5 | La app de la cuadrilla ve en el documento qué operaciones le van a pedir credencial ([T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5), guía 7) | C2 |
| E7 | La matriz nivel × operación se vuelve una línea por operación en el documento | C1: ver abajo |

En C1, con B la seguridad del documento sale del transformer; con C la escribe primero la spec, y la comparación de [T-N3.2.3](#t-n3-2-3) la controla igual que el resto.

#### 4. Ejemplos concretos

**EJ-N3.6 (ver la apertura).** Lo que usa este tema: el transformer de operación, la política de respaldo de `Program.cs` (mostrado en [T-N3.2.1](#t-n3-2-1)) y la prueba `Cada_operacion_que_declara_seguridad_responde_401_sin_token` (en `DocumentoOpenApiTests.cs`, mostrado en [T-N3.2.1](#t-n3-2-1)).

`OpenApi/SeguridadDeCadaOperacion.cs`, completo:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de operación: en cada operación que pide credencial, agrega el requisito «Bearer» y la respuesta 401.
/// Sigue la misma regla que la API: todo pide credencial (la política de respaldo de Program.cs) salvo lo marcado
/// con AllowAnonymous. Así el documento dice, operación por operación, lo mismo que la API exige.
/// </summary>
internal sealed class SeguridadDeCadaOperacion : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;   // pública a propósito: sin requisito y sin 401

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(EsquemaBearer.Nombre, context.Document)] = [],
        });

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Sin identificar: falta el token o no es válido." });
        return Task.CompletedTask;
    }
}
```

Se registra en `Program.cs`, dentro de `AddOpenApi`: `opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();`. Lo que deja en el documento generado, para el alta (`SALIDA.md`, paso 3, fragmento):

```json
          "401": {
            "description": "Sin identificar: falta el token o no es válido."
          }
        },
        "security": [
          {
            "Bearer": []
          }
        ]
      },
```

Lo exigido, en la API: tres pedidos sin token, como los imprime la prueba (`SALIDA.md`, paso 5). La prueba arma la dirección igual para las dos operaciones de `/api/tramos`, por eso el `POST` lleva también `?ruta=RN9999`:

```text
> POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer
> GET /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer
> GET /api/tramos/46d11540-4fba-4eda-ac5d-e7bacb2982d4 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer
```

Con cuerpo, el 401 del alta llega así (misma corrida):

```text
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-003348b1d68ddbdab9226cb19bf00cbb-21c538e80974647c-00"}
```

El 401 trae un `ProblemDetails` en el cuerpo, y el documento lo declara «sin cuerpo». La comparación de [T-N3.2.3](#t-n3-2-3) no lo ve, porque los dos documentos dicen lo mismo: es una diferencia entre el documento y la API, no entre el documento y el contrato. Queda anotada.

**Falla provocada: el documento declara seguridad y la API no la exige.** Se quita la política de respaldo (`SALIDA.md`, paso 9):

```text
$ diff /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
59c59
<     opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
---
>     { });
[…]
> POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 400 Bad Request; WWW-Authenticate: 
[…]
  Expected: Unauthorized
  But was:  BadRequest
```

El documento sigue diciendo `Bearer` y 401, pero el alta sin token responde **400**: el pedido llegó hasta la validación del controlador. Sólo la prueba que llama lo detecta.

#### 5. Preguntas guía

- ¿Qué operaciones del tramo declaran seguridad y cuáles no? ¿Coincide con lo que la API exige?
  *Pista:* lo que el transformer deja en el documento y los tres pedidos sin token, en la [parte 4](#t-n3-2-2); y la fila E1 de la parte 3.
- Si agregás una acción con `[AllowAnonymous]`, ¿qué cambia en el documento y qué en la API? ¿Hace falta tocar el transformer?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-2-2) y `SeguridadDeCadaOperacion.cs`, en la parte 4.
- ¿Qué prueba se pone en rojo si alguien borra la política de respaldo? ¿Y si borra el transformer?
  *Pista:* la falla provocada de la [parte 4](#t-n3-2-2) y la cuarta pregunta de la parte 2. Quitar el transformer no está corrido: se responde con la corrida de EJ-N3.6 sin `AddOperationTransformer`.
- ¿Cuándo no aplica? Cuando la API no pide credencial a nadie, como la del laboratorio de EJ-N3.5: no hay nada que declarar. ¿Qué queda público a propósito y cómo se marca? Aquí, el documento y Scalar, con `AllowAnonymous`.
  *Pista:* EJ-N3.5, en [T-N3.2.1, parte 4](#t-n3-2-1), y la tercera pregunta de la [parte 2](#t-n3-2-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `[Authorize]` en cada controlador y una lista a mano de operaciones seguras en el documento | Una regla (política de respaldo) y un transformer que la sigue |
| El documento declara 401 y nadie lo probó | Una prueba recorre el documento y llama sin token; su falla se vio en rojo |
| El documento publicado detrás del token sin un motivo escrito | El documento y su página, públicos a propósito y marcados (criterio de esta guía; Microsoft documenta también limitar el documento a usuarios autorizados, [T-N3.2.1](#t-n3-2-1), parte 6) |

**Antipatrones.** Tomar el documento como prueba de seguridad; declarar la seguridad en el documento y no en la API; marcar `AllowAnonymous` para «probar rápido» y dejarlo.

**Puntos clave.**
- El requisito de seguridad dice qué operación pide credencial; el esquema dice cómo se presenta.
- El generador no sabe cómo se identifica quien llama: lo agrega un transformer.
- Lo público se marca con `AllowAnonymous`; lo demás, protegido por omisión.
- Lo declarado y lo exigido son dos piezas: una prueba que llama sin token las ata.

#### 7. Anexo

Plantilla comentada de la tabla «declarado y exigido», una fila por operación:

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué verbo y qué dirección? |
| Declara seguridad | ¿El documento le pone requisito y 401? |
| Pública a propósito | ¿Lleva `AllowAnonymous`? ¿Por qué la necesita quien llama sin credencial? |
| Exige | ¿Qué responde la API sin token? |
| Fila de la matriz | ¿Qué fila de `Caso-De-Estudio.md` §6 la pide? (los niveles, en [U-N3.4](#u-n3-4)) |

**Lista de verificación.**
- [ ] Toda operación del caso declara seguridad, salvo las marcadas.
- [ ] Lo marcado `AllowAnonymous` tiene un motivo escrito.
- [ ] Una prueba llama sin token a cada operación que declara seguridad y espera 401.
- [ ] Se vio en rojo esa prueba al quitar la política.

**Fuentes.** OpenAPI Initiative, *OpenAPI Specification v3.1.1*, §4.8.30 «Security Requirement Object». Microsoft Learn, *Customize OpenAPI documents* (ASP.NET Core 10.0), https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-10.0, consultada el 2026-12-09. EJ-N3.6, `Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/SALIDA.md`, pasos 3, 5 y 9.

<a id="t-n3-2-3"></a>
### T-N3.2.3 El contrato en B y en C

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.6 (AC, construido; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué nace primero, el código o el contrato; a escribir el contrato antes del código cuando el método es SDD; y a compararlo automáticamente con el documento generado para ver qué falta y qué dice distinto.

**Qué se necesita.** El documento generado de [T-N3.2.1](#t-n3-2-1) y su seguridad ([T-N3.2.2](#t-n3-2-2)). Qué es una spec se ve en la guía 5, [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2); aquí alcanza con saber que es un documento escrito antes del código.

Con el desarrollo tradicional (B), el contrato es lo que el código publica: se escribe el controlador y se genera el documento. Con SDD (C), el contrato forma parte de la spec y se escribe antes; el código tiene que alcanzarlo. En los dos casos el formato es el mismo, y lo que cambia es quién manda cuando dicen cosas distintas. La sección compara los dos documentos con una prueba que mira lo que quien llama necesita saber, y muestra un caso en que el documento generado no alcanza como contrato.

#### 2. Definición

**¿Qué nace primero, el código o el contrato?**

**Respuesta: depende del método: en B nace el código y el documento se genera de él; en C nace el contrato, escrito en la spec, y el código se construye para cumplirlo.**

Resuelve quién tiene razón cuando difieren. En B, el documento describe el código: si difieren, el documento está desactualizado. En C, el contrato es lo pedido: si difieren, el código está incompleto o la spec está mal, y se decide cuál ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4), guía 5). **Qué no es:** una diferencia de herramienta. Los dos son documentos OpenAPI y se leen igual; lo que cambia es el orden y quién manda.

**¿Cómo se ve, sin leer los dos JSON a mano, en qué difieren el contrato y el código?**

**Respuesta: comparando su firma: una línea por cada cosa que quien llama necesita saber (operación, seguridad, parámetro, cuerpo, código con su cuerpo, campo con su tipo JSON y esquema de seguridad) y restando una lista de la otra.**

Resuelve que la comparación no dependa del orden, de las descripciones ni del formato, que cambian sin cambiar lo que quien llama necesita. La firma de EJ-N3.6 compara nombres y tipos JSON. **Qué no es:** comparar el texto de los dos archivos. El título del generado (`Tramos.WebAPI | v1`) y el del contrato (`Tramos — API`) difieren, y a quien llama no le importa. Tampoco es una prueba de la API: compara dos documentos, no llama a nada.

**¿Cuándo el documento generado no alcanza como contrato?**

**Respuesta: cuando describe el tipo de C# que recibe el dato y no lo que la API acepta, o cuando calla algo que la API hace.**

EJ-N3.6 lo midió en tres casos (parte 4): el Request usa `string?` y `decimal?` para que `[Required]` responda 400 si falta el dato, y el generado declara esos campos como «admite null», aunque la API no los acepta vacíos (un null explícito da 400: medido con `superficie` y `progresivaOrigenKm`, paso 12 de `SALIDA.md`); el cuerpo del 401 es un `ProblemDetails` que el generado no declara; y la superficie, que sólo admite valores del catálogo, sale sin la lista de valores (`enum`). **Qué no es:** un error que siempre hay que corregir en el código. A veces se ajusta el código (los números, parte 4) y a veces el contrato escrito queda como la descripción correcta y la diferencia se anota.

```mermaid
flowchart TB
  subgraph B["B · desarrollo tradicional"]
    B1["Historia y tarea"] --> B2["Controlador"] --> B3["Documento generado"]
    B3 --> B4["Se lee y se publica"]
  end
  subgraph C["C · SDD"]
    C1["Spec con el contrato"] --> C2["Controlador"] --> C3["Documento generado"]
    C1 --> C4{"Comparación<br/>de firmas"}
    C3 --> C4
    C4 -->|"falta código"| C2
    C4 -->|"la spec está mal"| C1
  end
```

Términos de apoyo: contrato, spec, firma de un documento.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El contrato del tramo, escrito desde HC-2 y HC-3, y comparado con el generado | C1: el mismo contrato con B y con C; cambia el orden |
| E2 | El contrato del bacheo (HC-5) existe antes que su código: la comparación lo lista como pendiente | Ninguno |
| E3, E5, E6 · No aplica | El técnico (E3) no usa la API; la app de la cuadrilla (E5) y la revisión en oficina (E6) no tienen contrato propio en esta guía | — |
| E4 | El contrato viaja con el repositorio y la comparación corre sin base: sirve en cualquier computadora | — |
| E7 | Al partir las historias en tareas, con C el contrato es una de las primeras: lo que publica la API queda fijado antes de escribirla | C1: ver abajo |

En C1, B: el documento sale del código y no hay contrato previo que comparar; se lee el generado y se revisa contra las historias. C: el contrato es parte de la spec y la comparación es una compuerta; la guía 5 la usa al verificar contra la spec ([T-N8.4.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-1), donde el contrato OpenAPI en el pipeline es opcional).

#### 4. Ejemplos concretos

**EJ-N3.6 (ver la apertura).** Lo que usa este tema: el contrato escrito primero, la firma y la prueba de comparación (`El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo`, en `DocumentoOpenApiTests.cs`, mostrado en [T-N3.2.1](#t-n3-2-1)). Sigue la línea C: el contrato se escribió desde las historias HC-2, HC-3 y HC-5, el diccionario v1 y la matriz nivel × operación del caso.

`contrato/tramos-v1.openapi.json`, completo. Lo escribe el lector a mano, antes del código:

```json
{
  "openapi": "3.1.1",
  "info": {
    "title": "Tramos — API",
    "version": "1.0.0",
    "description": "El contrato del tramo y del bacheo, escrito antes del código (desarrollo con SDD). Sale de las historias HC-2, HC-3 y HC-5 del caso de estudio, del diccionario de datos v1 y de la matriz nivel × operación. Toda operación pide un token Bearer; sin él, 401. El 403 es el nivel sin permiso (nivel 1 en un alta)."
  },
  "paths": {
    "/api/tramos": {
      "get": {
        "summary": "Los tramos de una ruta (HC-3)",
        "parameters": [
          { "name": "ruta", "in": "query", "required": true, "schema": { "type": "string" } }
        ],
        "responses": {
          "200": {
            "description": "Los tramos de la ruta, por progresiva de origen; [] si no tiene.",
            "content": { "application/json": { "schema": { "type": "array", "items": { "$ref": "#/components/schemas/TramoResponse" } } } }
          },
          "400": {
            "description": "Falta la ruta.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ValidationProblemDetails" } } }
          },
          "401": { "description": "Sin identificar." }
        },
        "security": [ { "Bearer": [] } ]
      },
      "post": {
        "summary": "El alta de un tramo con su superficie (HC-2)",
        "requestBody": {
          "required": true,
          "content": { "application/json": { "schema": { "$ref": "#/components/schemas/AltaDeTramoRequest" } } }
        },
        "responses": {
          "201": { "description": "Registrado; Location apunta a la consulta del tramo." },
          "400": {
            "description": "La forma del pedido: falta un dato o la superficie no es del catálogo.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ValidationProblemDetails" } } }
          },
          "401": { "description": "Sin identificar." },
          "403": { "description": "Identificado, sin permiso: el nivel 1 no da altas." },
          "422": {
            "description": "Una regla del alta: código repetido o sin formato, ruta que no existe, progresivas fuera del diccionario.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
          }
        },
        "security": [ { "Bearer": [] } ]
      }
    },
    "/api/tramos/{id}": {
      "get": {
        "summary": "Un tramo (HC-3)",
        "parameters": [
          { "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }
        ],
        "responses": {
          "200": {
            "description": "El tramo.",
            "content": { "application/json": { "schema": { "$ref": "#/components/schemas/TramoResponse" } } }
          },
          "401": { "description": "Sin identificar." },
          "404": {
            "description": "No hay un tramo con ese identificador.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
          }
        },
        "security": [ { "Bearer": [] } ]
      }
    },
    "/api/tramos/{tramoId}/bacheos": {
      "post": {
        "summary": "El alta de un bacheo sobre un tramo (HC-5)",
        "parameters": [
          { "name": "tramoId", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }
        ],
        "requestBody": {
          "required": true,
          "content": { "application/json": { "schema": { "$ref": "#/components/schemas/AltaDeBacheoRequest" } } }
        },
        "responses": {
          "201": { "description": "Registrado como detectado; Location apunta a la consulta del bacheo." },
          "400": {
            "description": "La forma del pedido: falta un dato.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ValidationProblemDetails" } } }
          },
          "401": { "description": "Sin identificar." },
          "403": { "description": "Identificado, sin permiso: el nivel 1 no da altas." },
          "404": {
            "description": "No hay un tramo con ese identificador.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
          },
          "422": {
            "description": "Una regla del alta: la progresiva fuera del tramo o el área de cero o negativa.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
          }
        },
        "security": [ { "Bearer": [] } ]
      }
    },
    "/api/bacheos/{id}": {
      "get": {
        "summary": "Un bacheo (matriz: consultar un bacheo)",
        "parameters": [
          { "name": "id", "in": "path", "required": true, "schema": { "type": "string", "format": "uuid" } }
        ],
        "responses": {
          "200": {
            "description": "El bacheo.",
            "content": { "application/json": { "schema": { "$ref": "#/components/schemas/BacheoResponse" } } }
          },
          "401": { "description": "Sin identificar." },
          "404": {
            "description": "No hay un bacheo con ese identificador.",
            "content": { "application/problem+json": { "schema": { "$ref": "#/components/schemas/ProblemDetails" } } }
          }
        },
        "security": [ { "Bearer": [] } ]
      }
    }
  },
  "components": {
    "schemas": {
      "AltaDeTramoRequest": {
        "type": "object",
        "required": [ "superficie", "progresivaOrigenKm", "progresivaDestinoKm" ],
        "properties": {
          "codigo": { "type": [ "null", "string" ] },
          "superficie": { "type": "string", "enum": [ "Pavimentada", "NoPavimentada" ] },
          "progresivaOrigenKm": { "type": "number" },
          "progresivaDestinoKm": { "type": "number" }
        }
      },
      "TramoResponse": {
        "type": "object",
        "properties": {
          "id": { "type": "string", "format": "uuid" },
          "codigo": { "type": [ "null", "string" ] },
          "superficie": { "type": "string" },
          "progresivaOrigenKm": { "type": "number" },
          "progresivaDestinoKm": { "type": "number" }
        }
      },
      "AltaDeBacheoRequest": {
        "type": "object",
        "required": [ "progresivaKm", "areaM2" ],
        "properties": {
          "progresivaKm": { "type": "number" },
          "areaM2": { "type": "number" }
        }
      },
      "BacheoResponse": {
        "type": "object",
        "properties": {
          "id": { "type": "string", "format": "uuid" },
          "tramoId": { "type": "string", "format": "uuid" },
          "progresivaKm": { "type": "number" },
          "areaM2": { "type": "number" },
          "estado": { "type": "string", "enum": [ "Detectado", "Reparado" ] }
        }
      },
      "ProblemDetails": { "type": "object" },
      "ValidationProblemDetails": { "type": "object" }
    },
    "securitySchemes": {
      "Bearer": {
        "type": "http",
        "scheme": "bearer",
        "bearerFormat": "JWT",
        "description": "El token de acceso, sin la palabra «Bearer» delante."
      }
    }
  }
}
```

Dos decisiones de este ejemplo, que el caso no fija (criterio de este ejemplo): las direcciones del bacheo (`POST /api/tramos/{tramoId}/bacheos` y `GET /api/bacheos/{id}`) y el 404 cuando el tramo no existe; HC-5 sólo dice que el sistema rechaza el alta. El contrato no cubre HC-4 ni HC-6. El 403 del alta es la fila «nivel 1 → 403» de la matriz (`Caso-De-Estudio.md` §6), que llega con [U-N3.4](#u-n3-4).

`Contrato/Firma.cs`, completo:

```csharp
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// La firma de un documento OpenAPI: una línea por cada cosa que quien llama necesita saber. Cada operación (verbo y
/// ruta), su seguridad, sus parámetros, el cuerpo que pide, cada código que responde con su cuerpo, cada campo de
/// los modelos del caso con su tipo JSON, y el esquema de seguridad. Dos documentos con la misma firma dicen lo
/// mismo a quien llama, aunque difieran en descripciones, orden o formato.
/// Los cuerpos de error (ProblemDetails) se comparan por nombre, no por campo: son de la plataforma, no del caso.
/// </summary>
public static class Firma
{
    private static readonly HashSet<string> DeLaPlataforma =
        ["ProblemDetails", "ValidationProblemDetails", "HttpValidationProblemDetails"];

    public static SortedSet<string> De(JsonElement documento)
    {
        var lineas = new SortedSet<string>(StringComparer.Ordinal);
        var esquemas = documento.GetProperty("components").GetProperty("schemas");
        var delCaso = new SortedSet<string>(StringComparer.Ordinal);
        var global = documento.TryGetProperty("security", out var s) ? Requisitos(s) : [];

        foreach (var ruta in documento.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
        {
            if (verbo.Name is not ("get" or "post" or "put" or "patch" or "delete")) continue;
            var op = $"{verbo.Name.ToUpperInvariant()} {ruta.Name}";
            var o = verbo.Value;
            lineas.Add(op);

            foreach (var r in o.TryGetProperty("security", out var so) ? Requisitos(so) : global)
                lineas.Add($"{op} · seguridad {r}");

            if (o.TryGetProperty("parameters", out var ps))
                foreach (var p in ps.EnumerateArray())
                    lineas.Add($"{op} · parámetro {p.GetProperty("name").GetString()} en {p.GetProperty("in").GetString()}: {Tipo(p.GetProperty("schema"), delCaso)}");

            if (o.TryGetProperty("requestBody", out var pedido))
                lineas.Add($"{op} · pedido: {Cuerpo(pedido, delCaso)}");

            foreach (var respuesta in o.GetProperty("responses").EnumerateObject())
                lineas.Add($"{op} · {respuesta.Name}: {Cuerpo(respuesta.Value, delCaso)}");
        }

        foreach (var nombre in delCaso)
        foreach (var campo in esquemas.GetProperty(nombre).GetProperty("properties").EnumerateObject())
            lineas.Add($"{nombre}.{campo.Name}: {Tipo(campo.Value, null)}");

        foreach (var esquema in documento.GetProperty("components").GetProperty("securitySchemes").EnumerateObject())
            lineas.Add($"esquema de seguridad {esquema.Name}: {esquema.Value.GetProperty("type").GetString()} {esquema.Value.GetProperty("scheme").GetString()}");

        return lineas;
    }

    private static IEnumerable<string> Requisitos(JsonElement seguridad) =>
        seguridad.EnumerateArray().SelectMany(r => r.EnumerateObject().Select(e => e.Name)).ToList();

    // El cuerpo de un pedido o de una respuesta: el esquema de su JSON, o «sin cuerpo».
    private static string Cuerpo(JsonElement elemento, ISet<string> delCaso)
    {
        if (!elemento.TryGetProperty("content", out var contenido)) return "sin cuerpo";
        foreach (var tipo in new[] { "application/json", "application/problem+json" })
            if (contenido.TryGetProperty(tipo, out var c) && c.TryGetProperty("schema", out var esquema))
                return Tipo(esquema, delCaso);
        return "sin cuerpo JSON";
    }

    // El tipo JSON: el nombre del modelo si es una referencia, array<…>, o el «type» (con null si admite null).
    private static string Tipo(JsonElement esquema, ISet<string>? delCaso)
    {
        if (esquema.TryGetProperty("$ref", out var referencia))
        {
            var nombre = referencia.GetString()!.Split('/')[^1];
            if (!DeLaPlataforma.Contains(nombre)) delCaso?.Add(nombre);
            return nombre;
        }
        if (!esquema.TryGetProperty("type", out var tipo)) return "sin tipo";
        if (tipo.ValueKind == JsonValueKind.Array)
            return string.Join("|", tipo.EnumerateArray().Select(t => t.GetString()).Order(StringComparer.Ordinal));
        return tipo.GetString() == "array" ? $"array<{Tipo(esquema.GetProperty("items"), delCaso)}>" : tipo.GetString()!;
    }
}
```

La prueba toma la firma de los dos documentos y exige que las diferencias sean exactamente las sabidas: lo que todavía no tiene código (`PendienteDeCodigo`) y lo que el generado describe distinto (`DiferenciasSabidas`). Cuando el código sume el bacheo, esas líneas salen de la lista; si cambia otra cosa, la prueba la marca. Resultado (`SALIDA.md`, paso 4):

```text
Firma del contrato escrito: 53 líneas; del documento generado: 29; en las dos: 26.

En las dos:
  = AltaDeTramoRequest.codigo: null|string
  = GET /api/tramos
  = GET /api/tramos · 200: array<TramoResponse>
  = GET /api/tramos · 400: ValidationProblemDetails
  = GET /api/tramos · 401: sin cuerpo
  = GET /api/tramos · parámetro ruta en query: string
  = GET /api/tramos · seguridad Bearer
  = GET /api/tramos/{id}
  = GET /api/tramos/{id} · 200: TramoResponse
  = GET /api/tramos/{id} · 401: sin cuerpo
  = GET /api/tramos/{id} · 404: ProblemDetails
  = GET /api/tramos/{id} · parámetro id en path: string
  = GET /api/tramos/{id} · seguridad Bearer
  = POST /api/tramos
  = POST /api/tramos · 201: sin cuerpo
  = POST /api/tramos · 400: ValidationProblemDetails
  = POST /api/tramos · 401: sin cuerpo
  = POST /api/tramos · 422: ProblemDetails
  = POST /api/tramos · pedido: AltaDeTramoRequest
  = POST /api/tramos · seguridad Bearer
  = TramoResponse.codigo: null|string
  = TramoResponse.id: string
  = TramoResponse.progresivaDestinoKm: number
  = TramoResponse.progresivaOrigenKm: number
  = TramoResponse.superficie: string
  = esquema de seguridad Bearer: http bearer
Sólo en el contrato escrito (27):
  - AltaDeBacheoRequest.areaM2: number
  - AltaDeBacheoRequest.progresivaKm: number
  - AltaDeTramoRequest.progresivaDestinoKm: number
  - AltaDeTramoRequest.progresivaOrigenKm: number
  - AltaDeTramoRequest.superficie: string
  - BacheoResponse.areaM2: number
  - BacheoResponse.estado: string
  - BacheoResponse.id: string
  - BacheoResponse.progresivaKm: number
  - BacheoResponse.tramoId: string
  - GET /api/bacheos/{id}
  - GET /api/bacheos/{id} · 200: BacheoResponse
  - GET /api/bacheos/{id} · 401: sin cuerpo
  - GET /api/bacheos/{id} · 404: ProblemDetails
  - GET /api/bacheos/{id} · parámetro id en path: string
  - GET /api/bacheos/{id} · seguridad Bearer
  - POST /api/tramos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos
  - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
  - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
  - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
Sólo en el documento generado (3):
  + AltaDeTramoRequest.progresivaDestinoKm: null|number
  + AltaDeTramoRequest.progresivaOrigenKm: null|number
  + AltaDeTramoRequest.superficie: null|string
```

Cómo se lee: 26 líneas coinciden. Sólo en el contrato, 27: el bacheo entero (23), el 403 del alta y los tres datos obligatorios del alta con su tipo sin null. Sólo en el generado, 3: esos mismos tres datos, con null. El campo `codigo` del alta es `null|string` en los dos, y la firma no ve más: el contrato no lo pone entre los obligatorios y acepta que falte, porque el caso de uso lo exige y responde 422 ([T-N3.1.3](#t-n3-1-3)); el generado sí lo pone (ver «Lo que la firma no ve»).

**Los números: el contrato mandó y cambió el código.** Por omisión, ASP.NET Core también acepta un número escrito como texto (`"12.5"`), y el generador lo declara así. Lo dice Microsoft: «In ASP.NET Core Web API apps, the default value of this property is `JsonNumberHandling.AllowReadingFromString`», y con ese valor un `decimal` sale como `[number,string]`, con un `pattern`; con `JsonNumberHandling.Strict`, como `number` ([Microsoft Learn, *Include OpenAPI metadata*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/include-metadata?view=aspnetcore-10.0), «Numeric types», vista 10.0). El contrato dice `number`, así que el código se ajustó: `JsonNumberHandling.Strict` en `Program.cs` ([T-N3.2.1](#t-n3-2-1)), en los dos lugares, lo que la API acepta y lo que el generador declara. Con eso, el generado dice `number` (paso 3). Que la API ahora rechace `"12.5"` no se probó con un pedido: SIN VERIFICAR.

**Lo que la firma no ve.** El cuerpo del 401 ([T-N3.2.2](#t-n3-2-2)); las descripciones; el `required` y el `enum`. Y en el `required` hay una diferencia real que la comparación esconde: el generado pone `codigo` entre los obligatorios y el contrato no. La causa la da Microsoft: en una clase o un record con un solo constructor público, «any property with the same type and name (case-insensitive match) as a parameter to the constructor is required in the corresponding schema» (*Include OpenAPI metadata*, «required», misma página). Así, dos documentos con la misma firma no siempre dicen lo mismo a quien llama, aunque el comentario de `Firma` lo prometa. Una variante de la firma que suma el `required` de cada modelo lo mide (paso 13 de `SALIDA.md`; la variante no queda en el ejemplo): la comparación queda en rojo, con seis líneas sólo en el generado, `AltaDeTramoRequest.codigo: obligatorio` y los cinco campos de `TramoResponse` (el contrato no marca obligatorio ningún campo de la respuesta), y dos sólo en el contrato, las del bacheo, que todavía no tiene código. Los otros tres obligatorios del alta coinciden. Sumar el `required` al ejemplo obliga a decidir esas seis diferencias: anotarlas como sabidas o cambiar el contrato. Se ve en el documento generado completo (paso 3): el esquema del pedido lista los cuatro campos como obligatorios, pero los tipos admiten null, y la superficie no trae `enum`:

```json
      "AltaDeTramoRequest": {
        "required": [
          "codigo",
          "superficie",
          "progresivaOrigenKm",
          "progresivaDestinoKm"
        ],
        "type": "object",
        "properties": {
          "codigo": {
            "type": [
              "null",
              "string"
            ]
          },
          "superficie": {
            "type": [
              "null",
              "string"
            ]
          },
          "progresivaOrigenKm": {
            "type": [
              "null",
              "number"
            ],
            "format": "double"
          },
          "progresivaDestinoKm": {
            "type": [
              "null",
              "number"
            ],
            "format": "double"
          }
        }
      },
```

**Falla provocada: el código cambia y el contrato no.** Se renombra un campo del Response (`SALIDA.md`, paso 8):

```text
$ diff /tmp/TramoResponse.cs.orig src/EJ-N3.6.Tramos.Contracts/TramoResponse.cs
16c16
<     decimal ProgresivaOrigenKm,
---
>     decimal OrigenKm,
[…]
  - TramoResponse.progresivaOrigenKm: number
Sólo en el documento generado (4):
  + AltaDeTramoRequest.progresivaDestinoKm: null|number
  + AltaDeTramoRequest.progresivaOrigenKm: null|number
  + AltaDeTramoRequest.superficie: null|string
  + TramoResponse.origenKm: number
[…]
  Extra (1): < "TramoResponse.origenKm: number" >
[…]
  Extra (1): < "TramoResponse.progresivaOrigenKm: number" >
```

La comparación nombra el campo de los dos lados: quien consume la API habría recibido `origenKm` donde el contrato prometía `progresivaOrigenKm`. Con B, ese cambio habría pasado sin aviso: el documento se habría generado con el nombre nuevo.

#### 5. Preguntas guía

- En tu proyecto, ¿qué nace primero? ¿Quién decide cuando el código y el contrato difieren?
  *Pista:* la primera pregunta de la [parte 2](#t-n3-2-3) y el párrafo de C1 de la parte 3.
- ¿Qué se rompe si el código cambia y el contrato no? ¿Qué prueba lo dice, y con qué líneas?
  *Pista:* la falla provocada del final de la [parte 4](#t-n3-2-3), con la salida de la comparación.
- En B, ¿de dónde se genera el documento, y contra qué se revisa?
  *Pista:* la primera pregunta de la [parte 2](#t-n3-2-3) y el párrafo de C1 de la parte 3.
- El generado dice «admite null». Si la API rechaza el null con 400 (medido en EJ-N3.6, paso 12 de `SALIDA.md`), ¿qué describís en el contrato, y por qué?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-2-3) y su «Qué no es»; la medición, en el párrafo sobre `DiferenciasSabidas`, [T-N3.2.1, parte 4](#t-n3-2-1).
- ¿Cuándo no aplica? En B no hay spec previa: comparar spec y generado no aplica, y el control es leer el generado contra las historias. Tampoco aplica comparar descripciones o ejemplos: la firma mira lo que cambia la llamada.
  *Pista:* el párrafo de C1 de la [parte 3](#t-n3-2-3) y la segunda pregunta de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Comparar los dos JSON como texto, y fallar por el título o el orden | Comparar la firma: nombres y tipos JSON de lo que quien llama necesita |
| Una lista de diferencias aceptadas que nadie revisa | Cada diferencia aceptada lleva su motivo, y sale de la lista cuando el código la cumple |
| Copiar el documento generado como «contrato» al final del trabajo | Con C, el contrato escrito antes, desde las historias, y comparado en cada corrida |

**Antipatrones.** Ajustar el contrato al código cada vez que la comparación falla; creer que el generado es la verdad porque «sale del código»; comparar sólo que existan las rutas.

**Puntos clave.**
- En B el contrato sale del código; en C lo escribe la spec antes, y la comparación es la compuerta.
- La firma compara lo que quien llama necesita, no el texto.
- El generado describe tipos de C#; a veces no alcanza como contrato, y la diferencia se anota.
- Cuando el contrato tiene razón, cambia el código: así entraron los números estrictos.

#### 7. Anexo

Plantilla comentada de una diferencia aceptada, como las listas de la prueba:

| Campo | Pregunta que lo completa |
| --- | --- |
| Línea de la firma | ¿Qué dice el contrato y qué dice el generado, tal cual los imprime la prueba? |
| Clase | ¿Falta código (pendiente) o el generado describe distinto (sabida)? |
| Motivo | ¿Por qué no se corrige ahora? ¿Qué historia o qué unidad la cierra? |
| Salida | ¿Cuándo sale de la lista? |

**Lista de verificación.**
- [ ] El contrato nombra la historia de cada operación.
- [ ] La comparación corre sin base y está en verde.
- [ ] Cada diferencia aceptada tiene motivo.
- [ ] Se vio en rojo la comparación con un campo renombrado.

**Fuentes.** OpenAPI Initiative, *OpenAPI Specification v3.1.1*. Microsoft Learn, *Include OpenAPI metadata in an ASP.NET Core app* (ASP.NET Core 10.0), «Numeric types» y «required», https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/include-metadata?view=aspnetcore-10.0, consultada el 2026-12-09. EJ-N3.6, `SALIDA.md`, pasos 3, 4 y 8.

<a id="t-n3-2-4"></a>
### T-N3.2.4 Esquema Bearer en Scalar

Marca PPS: sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N3.6 (AC, construido; ver la apertura); EJ-N3.4 (Ext pendiente: todavía no está publicado en su fuente; ver [T-N3.2.1](#t-n3-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A declarar en el documento que la API se llama con un token Bearer, a servir la página de Scalar que ofrece ese esquema, y a probar la misma operación sin token y con token.

**Qué se necesita.** La seguridad declarada de [T-N3.2.2](#t-n3-2-2). El token se da hecho: lo firma la prueba ([U-N3.3](#u-n3-3) enseña quién lo emite en el sistema).

El Plan de Trabajo pide la API documentada con OpenAPI, pero no dice cómo se identifica quien la llama desde afuera: por eso este tema va «sin fuente en el Plan». En los ejemplos de esta guía, la API pide un token Bearer: una cadena que el cliente manda en el encabezado `Authorization`. El documento declara ese esquema, y Scalar, una página que lee el documento, lo ofrece al probar. Le sirve a quien prueba la API a mano y a quien escribe un cliente.

#### 2. Definición

**¿Cómo prueba alguien desde la interfaz una operación que pide token?**

**Respuesta: con una página de prueba que lee el documento, como Scalar, que ofrece el esquema de seguridad declarado para pegar el token y mandar el pedido con él.**

Resuelve probar la API sin escribir un cliente. En EJ-N3.6, Scalar se sirve en `/scalar/v1`, sin token, y su configuración nombra el esquema preferido, `Bearer` (parte 4). **Qué no es:** el documento. Scalar es una de las interfaces que «must be added separately» ([T-N3.2.1](#t-n3-2-1)); si el documento falta, la página se sigue sirviendo igual (la falla provocada de [T-N3.2.1](#t-n3-2-1)). Tampoco es un cliente aparte, como Postman, que se instala en la computadora de quien prueba y se arma por su cuenta: Scalar lo sirve la misma API y lee el documento que ella publica. Que la página muestre el campo del token y mande `Authorization: Bearer …` no se vio en un navegador: SIN VERIFICAR en esta corrida.

**¿Qué le dice el documento a quien llama sobre cómo presentar la credencial?**

**Respuesta: el esquema de seguridad: aquí, de tipo `http` con `scheme: bearer` y `bearerFormat: JWT`, declarado una vez en `components.securitySchemes`.**

La especificación trae este mismo ejemplo (`type: http`, `scheme: bearer`, `bearerFormat: JWT`) y aclara: «A hint to the client to identify how the bearer token is formatted. Bearer tokens are usually generated by an authorization server, so this information is primarily for documentation purposes» ([OpenAPI 3.1.1, §4.8.27](https://spec.openapis.org/oas/v3.1.1.html#security-scheme-object)). Lo agrega un transformer de documento; Microsoft remite a uno igual: «For an example of registering the Bearer security scheme, see the BearerSecuritySchemeTransformer» ([*Customize OpenAPI documents*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-10.0)). **Qué no es:** la validación del token. El esquema describe; quien valida es `AddJwtBearer` en `Program.cs`.

**¿De dónde sale un token para probar, si la identidad del sistema todavía no existe?**

**Respuesta: lo firma la prueba con una clave inventada, y la API recibe esa clave, el emisor y la audiencia por configuración.**

Resuelve probar la seguridad ahora, sin esperar a [U-N3.3](#u-n3-3). La clave, el emisor y la audiencia son ILUSTRATIVOS y viven sólo en las pruebas; la API los lee de la sección `Autenticacion` de la configuración, nunca del repositorio ([U-N3.5](#u-n3-5)). **Qué no es:** la identidad del sistema. Quién emite el token y cómo llega la identidad del panel a la API lo decide [U-N3.3](#u-n3-3); si cambia el esquema, cambian el contrato y su prueba (decisión de este ejemplo).

Términos de apoyo: token Bearer, JWT (*JSON Web Token*, un token firmado que lleva datos), encabezado `Authorization`, clave de firma.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Probar la consulta del tramo sin token (401) y con token (200) desde la página o desde la prueba | C3: el Plan no fija el token: sin fuente |
| E2 | Igual para el bacheo, cuando tenga código | Ninguno |
| E3, E6 · No aplica | QGIS no usa la API (E3); la revisión en oficina no tiene API propia en esta guía (E6) | — |
| E4 | En otra computadora la clave llega por variable de entorno (`Autenticacion__ClaveDeFirma`), nunca del repositorio | [U-N3.5](#u-n3-5) |
| E5 | La app de la cuadrilla se autentica con su propio flujo ([T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5), guía 7) | C2 |
| E7 | No aplica: la forma del token no cambia las tareas | — |

En C1, el esquema es el mismo con B y con C; con C, la spec lo declara en el contrato ([T-N3.2.3](#t-n3-2-3)).

#### 4. Ejemplos concretos

**EJ-N3.6 (ver la apertura).** Lo que usa este tema: el transformer de documento, Scalar, el token de prueba y la prueba con base sin token y con token.

`OpenApi/EsquemaBearer.cs`, completo:

```csharp
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de documento: declara en el documento el esquema de seguridad «Bearer» (HTTP, con un token JWT). El
/// generador describe rutas y modelos, pero no sabe cómo se identifica quien llama: eso lo agrega este transformer.
/// Con el esquema en el documento, Scalar muestra el campo donde se pega el token.
/// Tipos de Microsoft.OpenApi 2.x, los de .NET 10.
/// </summary>
internal sealed class EsquemaBearer : IOpenApiDocumentTransformer
{
    public const string Nombre = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Nombre] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "El token de acceso, sin la palabra «Bearer» delante.",
        };
        return Task.CompletedTask;
    }
}
```

Se registra en `Program.cs` con `opciones.AddDocumentTransformer<EsquemaBearer>();`, y Scalar lo toma como preferido con `.AddPreferredSecuritySchemes([EsquemaBearer.Nombre])` ([T-N3.2.1](#t-n3-2-1)). Lo que deja en el documento generado (`SALIDA.md`, paso 3):

```json
    "securitySchemes": {
      "Bearer": {
        "type": "http",
        "description": "El token de acceso, sin la palabra «Bearer» delante.",
        "scheme": "bearer",
        "bearerFormat": "JWT"
      }
    }
```

`TokenDePrueba.cs`, completo:

```csharp
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Un token Bearer firmado por la prueba, con una clave de prueba. En el sistema, el token lo emite la identidad
/// (otro tema); aquí la prueba hace de emisor para poder llamar a la API. La clave, el emisor y la audiencia son
/// inventados (ILUSTRATIVOS) y sólo viven en las pruebas: la API los recibe por configuración, como recibiría los reales.
/// </summary>
public static class TokenDePrueba
{
    public const string Emisor = "https://identidad.ejemplo.invalid";
    public const string Audiencia = "tramos-api";
    public const string Clave = "clave-de-prueba-de-32-caracteres-o-mas-solo-para-las-pruebas";

    /// <summary>La configuración de la API para que acepte los tokens de esta clase.</summary>
    public static void Configurar(IWebHostBuilder web)
    {
        web.UseSetting("Autenticacion:Emisor", Emisor);
        web.UseSetting("Autenticacion:Audiencia", Audiencia);
        web.UseSetting("Autenticacion:ClaveDeFirma", Clave);
    }

    /// <summary>Un token para la cuenta «carga.ejemplo», válido por 5 minutos, o vencido, o firmado con otra clave.</summary>
    public static string Crear(bool vencido = false, string clave = Clave)
    {
        var ahora = DateTime.UtcNow;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Emisor,
            Audience = Audiencia,
            Subject = new ClaimsIdentity([new Claim("sub", "carga.ejemplo")]),
            NotBefore = vencido ? ahora.AddMinutes(-10) : ahora.AddSeconds(-5),
            IssuedAt = vencido ? ahora.AddMinutes(-10) : ahora.AddSeconds(-5),
            Expires = vencido ? ahora.AddMinutes(-5) : ahora.AddMinutes(5),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
```

Dos opciones de `AddJwtBearer` en `Program.cs` ([T-N3.2.1](#t-n3-2-1)) deciden cómo se lee este token. `MapInboundClaims = false` deja los datos del token (los *claims*) con el nombre corto con que vienen en el JSON; por omisión vale `true` y ASP.NET Core los traduce a nombres largos de otra convención ([Microsoft Learn, `JwtBearerOptions.MapInboundClaims`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.jwtbearer.jwtbeareroptions.mapinboundclaims?view=aspnetcore-10.0): «The default value is true»). `ClockSkew = TimeSpan.Zero` quita la tolerancia de reloj al mirar el vencimiento; por omisión es de «300 seconds (5 minutes)» ([`TokenValidationParameters.DefaultClockSkew`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters.defaultclockskew)). Importa para la prueba del token vencido: `TokenDePrueba` lo vence hace 5 minutos, justo el margen por omisión. Con la tolerancia por omisión (sin la línea de `ClockSkew`), ese token sigue en 401 `invalid_token` (paso 14 de `SALIDA.md`): el pedido llega apenas después del borde de los 5 minutos. Un token vencido hace menos de 5 minutos no se probó: por la tolerancia citada, ahí cambiaría la respuesta (SIN VERIFICAR).

Las pruebas con base de EJ-N3.16 son las mismas; su clase base suma la configuración del token y lo manda en cada pedido. El cambio, en `Api/ApiConBase.cs`:

```diff
         _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
         {
             web.UseSetting("ConnectionStrings:Tramos", _conexion);
             web.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "Warning");
+            TokenDePrueba.Configurar(web);
         });
         Cliente = _fabrica.CreateClient();
+        // Desde EJ-N3.6 la API pide un token en toda operación: el cliente de estas pruebas lo manda siempre.
+        Cliente.DefaultRequestHeaders.Authorization = new("Bearer", TokenDePrueba.Crear());
```

El registro de cada pedido imprime, además, el encabezado `WWW-Authenticate`.

`Api/ConYSinTokenTests.cs`, completo:

```csharp
using System.Net;
using System.Net.Http.Headers;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La misma consulta, sin token y con token, contra la base del conjunto de ejemplo: lo que vería quien prueba desde
/// Scalar antes y después de pegar el token.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class ConYSinTokenTests : ApiConBase
{
    [Test]
    public async Task Sin_token_401_y_con_token_200_con_los_tramos_de_la_ruta()
    {
        var token = Cliente.DefaultRequestHeaders.Authorization;

        Cliente.DefaultRequestHeaders.Authorization = null;
        var (sin, _, _) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Cliente.DefaultRequestHeaders.Authorization = token;
        TestContext.Out.WriteLine("(con Authorization: Bearer <token>)");
        var (con, _, cuerpo) = await PedirAsync(HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Assert.That(sin, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(con, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(cuerpo, Does.Contain("RN99990020").And.Contain("RN99990030"));
    }

    [Test]
    public async Task El_alta_sin_token_401_no_guarda_nada()
    {
        var token = Cliente.DefaultRequestHeaders.Authorization;
        Cliente.DefaultRequestHeaders.Authorization = null;
        try
        {
            var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos",
                """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""");
            Assert.That(estado, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(await TramosConCodigoAsync("RN99990040"), Is.Zero);
        }
        finally
        {
            Cliente.DefaultRequestHeaders.Authorization = token;
        }
    }
}
```

Resultado: la misma consulta sin token y con token, contra la base del conjunto de ejemplo (`SALIDA.md`, paso 5, que tomó también estas pruebas):

```text
> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-feda36e13ebe696f87f87a9b653d26c9-da8c597e70e4034b-00"}

(con Authorization: Bearer <token>)
> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"29421bd9-f333-4c8f-9db0-c2996f05bd9c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"b3589a15-51bc-44fe-9aae-be89b7d3ee40","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
```

La página de Scalar, sin token, y dos tokens que la API rechaza (mismo paso):

```text
> GET /scalar/v1 (sin token)
< 200 OK; text/html
< <title>Tramos — API</title>
< {"authentication":{"preferredSecurityScheme":["Bearer"]},"favicon":"favicon.svg","_integration":"dotnet","sources":[{"title":"v1","url":"openapi/v1.json"}]},

> GET /api/tramos?ruta=RN9999 (token vencido)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 09:52:36'"
> GET /api/tramos?ruta=RN9999 (token de otra clave)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"
```

Cómo se lee: la página es HTML, apunta al documento y ofrece `Bearer`; un token vencido y uno firmado con otra clave dan 401, y el encabezado `WWW-Authenticate` dice por qué. Las horas y los identificadores cambian en cada corrida.

Para verlo en un navegador: `dotnet run --project src/EJ-N3.6.Tramos.WebAPI` y abrir `http://localhost:5071/scalar/v1` (`README.md` del ejemplo). Para probar una operación desde allí hace falta un token firmado con la clave que reciba la API (`Autenticacion__ClaveDeFirma`). Esa prueba en el navegador no se capturó: SIN VERIFICAR.

**EJ-N3.4 (Ext pendiente).** Ver [T-N3.2.1](#t-n3-2-1), parte 4: su captura no está en un repositorio público, y lo que mostraba lo cubre EJ-N3.6.

#### 5. Preguntas guía

- ¿Qué responde la API sin token y con token? ¿Y con un token vencido?
  *Pista:* las salidas de `ConYSinTokenTests.cs` y de la página de Scalar, al final de la [parte 4](#t-n3-2-4), con su «Cómo se lee».
- ¿Qué transformer declara el esquema, y qué pasa en el documento si no se registra?
  *Pista:* `EsquemaBearer.cs` y lo que deja en el documento, en la [parte 4](#t-n3-2-4). Sin registrarlo no está corrido: se responde con la corrida de EJ-N3.6 sin `AddDocumentTransformer<EsquemaBearer>()`.
- ¿Dónde vive la clave del token en tu proyecto? ¿Podría alguien leerla en el repositorio?
  *Pista:* la tercera pregunta de la [parte 2](#t-n3-2-4) y la fila E4 de la parte 3; el tema entero, en [U-N3.5](#u-n3-5).
- ¿Cuándo no aplica? Si la API no tiene clientes con token: en la variante de los ejemplos de esta guía, el panel consume la API con su cookie, y el token Bearer queda «sin fuente» (el temario de las guías). Entonces queda la seguridad declarada de [T-N3.2.2](#t-n3-2-2) con el esquema que corresponda, y este tema sólo sirve para probar a mano.
  *Pista:* la fila E1 de la [parte 3](#t-n3-2-4) y la seguridad declarada de [T-N3.2.2](#t-n3-2-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La clave del token escrita en `appsettings.json` | La clave por configuración, fuera del repositorio; en las pruebas, inventada y marcada |
| Probar sólo con token válido | Sin token, con token, vencido y de otra clave, cada uno con su código |
| El esquema declarado y ninguna operación que lo pida | El esquema en `components` y el requisito en cada operación ([T-N3.2.2](#t-n3-2-2)) |

**Antipatrones.** Desactivar la autenticación «para probar en Scalar»; usar un token real copiado de otro sistema; confundir la página de prueba con el contrato.

**Puntos clave.**
- El esquema Bearer dice cómo se presenta la credencial; el requisito, qué operación la pide.
- Scalar lee el documento y ofrece el esquema preferido; se sirve sin token.
- El token de prueba lo firma la prueba con una clave inventada, recibida por configuración.
- Este tema no tiene fuente en el Plan (el temario de las guías): si el proyecto usa token, es una decisión propia, que va a su ADR ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2); criterio de esta guía).

#### 7. Anexo

Plantilla comentada de la ficha «cómo se llama a la API», para el `README.md` de quien la publica:

| Campo | Pregunta que lo completa |
| --- | --- |
| Documento | ¿En qué dirección está, y en qué entorno se publica? |
| Página de prueba | ¿En qué dirección, y qué esquema ofrece? |
| Esquema | ¿Qué tipo (`http`, `bearer`) y qué formato de token? |
| Token | ¿Quién lo emite? ¿Cuánto dura? |
| Configuración | ¿Qué claves lee la API (clave, emisor, audiencia), y de dónde? |
| Prueba | ¿Qué prueba comprueba sin token, con token y con uno inválido? |

**Lista de verificación.**
- [ ] El esquema está en `components.securitySchemes` y lo nombran las operaciones.
- [ ] Scalar se sirve sin token y ofrece el esquema.
- [ ] Ninguna clave real está en el repositorio.
- [ ] Hay pruebas sin token, con token, con uno vencido y con uno de otra clave.

**Fuentes.** OpenAPI Initiative, *OpenAPI Specification v3.1.1*, §4.8.27 «Security Scheme Object». Microsoft Learn, *Customize OpenAPI documents*. Microsoft Learn, referencia de la API: `JwtBearerOptions.MapInboundClaims`, https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.jwtbearer.jwtbeareroptions.mapinboundclaims?view=aspnetcore-10.0, y `TokenValidationParameters.DefaultClockSkew`, https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters.defaultclockskew, consultadas el 2026-12-09. nuget.org, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Scalar.AspNetCore` 3.4.4, con su URL en el `Directory.Packages.props` del repositorio de guías, consultadas el 2026-12-09. EJ-N3.6, `SALIDA.md` y `README.md`.

<a id="u-n3-3"></a>
## U-N3.3 Autenticación

Marca PPS: esencial · el token Bearer (JWT) de la API, sin fuente en el Plan

**Qué es.** Al terminar [U-N3.2](#u-n3-2), la API del tramo pide una credencial en cada operación, pero el token con que se la prueba lo firma la propia prueba; y el panel de [U-N4.9](Arquitectura-NET-Clean-4-Panel.md#u-n4-9) muestra un «Usuario de ejemplo» que nadie eligió. Nadie ingresa de verdad. Esta unidad resuelve las dos cosas con una sola pieza: la persona escribe su usuario y su clave en el panel, el sistema de identidad de la plataforma la reconoce y, desde ahí, cada pedido lleva una credencial con la que la API sabe quién llama. Distingue además las dos respuestas de rechazo, 401 («no sé quién sos») y 403 («sé quién sos, y no podés»). Qué puede hacer cada nivel, la otra mitad del 403, es de [U-N3.4](#u-n3-4).

**Para quién.** El practicante de cualquier perfil, y sobre todo el del perfil C (acceso y trazabilidad), que construye el ingreso del esqueleto. Toca las porciones del tramo (E1) y del bacheo (E2), porque las dos operaciones piden ahora una persona identificada, en el panel web Blazor Interactive Server (C2). E1 a E7 son los escenarios del caso y C1 a C5 sus contextos, definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); C1, por ejemplo, es el método: tradicional o SDD.

**Qué deja.** Configurar el ingreso del panel con la cuenta guardada por el sistema de identidad, y demostrar, con la API y con el panel corriendo, que una consulta sin credencial responde 401 y la misma consulta con la cookie del ingreso responde 200. Se comprueba como pide esta unidad, con el 401 y el 200 mostrados ante un compañero, que es el punto 1 de la definición de terminado del Plan de Trabajo de la PPS: «criterios de aceptación demostrados ante un compañero»; aquí, con las pruebas del ingreso de EJ-N3.9 en verde y el recorrido de punta a punta del paso 7 de su `SALIDA.md` repetido ante otra persona.

**Qué hay que saber antes.**
- [U-N3.1](#u-n3-1) (guía 1, la API del tramo): la API que aquí se protege.
- [U-N3.2](#u-n3-2) (guía 1, el contrato): la política de respaldo, el requisito de seguridad en el documento y el token de prueba; aquí el documento cambia el esquema que declara.
- [U-N4.1](Arquitectura-NET-Clean-4-Panel.md#u-n4-1) y [U-N4.9](Arquitectura-NET-Clean-4-Panel.md#u-n4-9) (guía 1, la página Interactive Server y el cascarón del panel): el panel al que se ingresa.
- [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, `Program.cs` y el pipeline): aquí se suman servicios y dos piezas del pipeline, `UseAuthentication` y `UseAuthorization`.
- [U-N2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3) (guía 1, las migraciones): las cuentas llegan a la base con una migración propia.
- **Prerrequisito invertido.** La matriz nivel × operación se da hecha en `Caso-De-Estudio.md` §6; esta unidad usa sólo su columna «Sin identificar» (401). Se aprende a convertir en políticas en [U-N3.4](#u-n3-4).

**Ejemplo base: EJ-N3.9 (AC, construido).** Atraviesa las tres secciones; cada una lo nombra y usa una parte.
- **Qué demuestra:** cómo sabe la API quién llama y cómo ingresa la persona al panel. Sin cookie, la API responde 401 y el panel manda a la página de ingreso; la API verifica la clave con ASP.NET Core Identity y emite una cookie de sesión; el panel la lee con las mismas claves y se la reenvía a la API en cada pedido; con la cookie, la misma consulta da 200.
- **Precondiciones:** la carpeta de EJ-N3.16 ([T-N3.1.5](#t-n3-1-5)) con el panel de EJ-N4.19 ([U-N4.9](Arquitectura-NET-Clean-4-Panel.md#u-n4-9)), de la que es copia; el SDK de .NET 10 (`mcr.microsoft.com/dotnet/sdk:10.0.403`) y, para las pruebas con base y el recorrido de punta a punta, `postgis/postgis:18-3.7`. Las cuentas y sus claves se inventan en cada corrida: ILUSTRATIVAS.
- **Qué suma:** las cuentas (`CuentasDbContext`, en el esquema `identidad`, con su migración `Cuentas`); Identity, la cookie de sesión y el anillo de claves compartido en la API; el ingreso, la sesión y la salida como endpoints de la API; el primer administrador; la cookie como esquema de seguridad del documento OpenAPI; en el panel, la misma cookie, la página de ingreso, el reenvío de la cookie y el usuario de la sesión en el menú.
- **Paquetes:** `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12, la versión de EF Core del repositorio (la [10.0.16](https://www.nuget.org/packages/Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.16), vigente en nuget.org el 2026-12-09, pide EF Core Relational 10.0.16 entre sus dependencias, y el repositorio fija 10.0.12); `Microsoft.AspNetCore.OpenApi` 10.0.16, como en EJ-N3.6. La cookie, Data Protection y `SignInManager` vienen con el framework (`Directory.Packages.props` de la raíz del repositorio de guías).
- **Resultado esperado, medido:** 122 pruebas en verde sin base (y 49 ignoradas, las de base) y 171 con base; dos fallas provocadas (la API sin el evento del 401, y el panel con otro directorio de claves).
- **Dónde:** `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09), en la revisión `aa7a889`.

**Temas.** [T-N3.3.1 Autenticación frente a autorización](#t-n3-3-1) · [T-N3.3.2 Cookie y token Bearer](#t-n3-3-2) · [T-N3.3.3 Sistema de identidad de la plataforma](#t-n3-3-3)

<a id="t-n3-3-1"></a>
### T-N3.3.1 Autenticación frente a autorización

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.9 (AC, construido; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A separar las dos preguntas que el servidor se hace ante cada pedido, quién es y qué puede hacer, a contestar cada rechazo con su código (401 o 403) y a escribir la prueba que se pone en rojo si la API, en vez de contestar, manda a una página de ingreso.

**Qué se necesita.** La API del tramo de [U-N3.1](#u-n3-1) y la política de respaldo de [T-N3.2.2](#t-n3-2-2).

HTTP no recuerda a nadie: cada pedido llega solo, y el servidor tiene que averiguar de nuevo quién lo manda. Esa averiguación es la autenticación, y es distinta de la decisión que viene después, si esa persona puede hacer lo que pide. Confundirlas lleva a contestar mal: a decirle «no tenés permiso» a quien todavía no se identificó, o a mandar a una página de ingreso a un programa que no tiene pantalla. La sección muestra las dos piezas en el pipeline de la API y las respuestas medidas en EJ-N3.9. Le sirve a quien construye la API y a quien escribe sus pruebas.

#### 2. Definición

**Si HTTP no recuerda al cliente, ¿cómo sabe el servidor quién llama?**

**Respuesta: por la autenticación, que en cada pedido reconstruye la identidad de quien llama a partir de una credencial que el pedido trae.**

Microsoft la define así: «Authentication is the process of determining a user's identity. Authorization is the process of determining whether a user has access to a resource» ([Microsoft Learn, *Overview of ASP.NET Core Authentication*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0), vista 10.0). En ASP.NET Core, el resultado es un `ClaimsPrincipal` en `HttpContext.User`: la identidad de quien llama, con sus datos (*claims*, [T-N3.3.2](#t-n3-3-2)). **Qué no es:** la autorización. La autenticación contesta «¿quién sos?»; la autorización, «¿podés hacer esto?», y necesita la respuesta de la primera. Tampoco es el ingreso: el ingreso pasa una vez, cuando la persona escribe su clave ([T-N3.3.3](#t-n3-3-3)); la autenticación pasa en cada pedido, con la credencial que dejó el ingreso.

**¿Qué le contesta la API a quien no pudo identificar, y qué a quien identificó pero no deja pasar?**

**Respuesta: 401 a quien no trae una credencial válida, y 403 a quien la trae pero no tiene permiso para esa operación.**

La especificación de HTTP: «The 401 (Unauthorized) status code indicates that the request has not been applied because it lacks valid authentication credentials for the target resource» ([RFC 9110, §15.5.2](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.2)); «The 403 (Forbidden) status code indicates that the server understood the request but refuses to fulfill it» ([RFC 9110, §15.5.4](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.4)). El nombre del 401, *Unauthorized*, engaña: el código habla de credenciales, no de permisos. Resuelve que quien llama sepa qué hacer: con un 401, conseguir una credencial (ingresar); con un 403, nada, porque ingresar de nuevo no le da el permiso. **Qué no es:** un rechazo de negocio. Que un tramo no pueda darse de alta porque su ruta no existe es una regla del caso, y contesta 422 aunque la persona tenga todos los permisos: «La autorización no es validación de negocio. […] su incumplimiento produce `409` o `422`, no `403`» ([Lab-Documentos, *Autenticación y autorización*, L46](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md#L46); en adelante, `TAUTH`). La matriz del caso fija los tres valores para cada operación: «403 es "identificado, sin permiso"; 401, "no identificado"» (`Caso-De-Estudio.md` §6).

**¿Qué hace el servidor cuando una operación pide identidad y el pedido no la trae?**

**Respuesta: lanza un desafío (*challenge*), y la forma del desafío la decide el esquema de la credencial: la cookie manda a una página de ingreso; el token contesta 401.**

«An authentication challenge is invoked by Authorization when an unauthenticated user requests an endpoint that requires authentication»; sus ejemplos: «A cookie authentication scheme redirecting the user to a login page» y «A JWT bearer scheme returning a 401 result with a `www-authenticate: bearer` header». El caso del 403 se llama *forbid*: «A cookie authentication scheme redirecting the user to a page indicating access was forbidden» y «A JWT bearer scheme returning a 403 result» (las dos, de [*Overview of ASP.NET Core Authentication*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)). Ahí está la trampa de esta unidad: el panel y la API usan la misma cookie, y la redirección que le sirve a una persona en el navegador no le sirve a un programa. **Qué no es:** el 401. El desafío es la acción del servidor; el 401 es una de sus formas, y la redirección a una página de ingreso es otra. Tampoco es una regla de la API. Es el comportamiento del esquema, y en una API se cambia: desde .NET 10, «unauthenticated and unauthorized requests made to known API endpoints protected by cookie authentication now result in 401 and 403 responses rather than redirecting to a login or access-denied URI», pero «The 401 and 403 responses still include a `Location` header holding the login or access-denied URI. Only the status code changes» ([Microsoft Learn, *Cookie login redirects are disabled for known API endpoints*](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/10/cookie-authentication-api-endpoints?view=aspnetcore-10.0), actualizada el 2026-11-11). EJ-N3.9 lo midió: sin el evento que lo corrige, la API contesta 401 con un `Location` hacia una página que no tiene (parte 4, falla provocada).

**¿Dónde, en el camino del pedido, se hace cada pregunta?**

**Respuesta: en dos piezas del pipeline, en este orden: `UseAuthentication`, que lee la credencial y arma la identidad, y `UseAuthorization`, que decide con esa identidad si el pedido sigue.**

Resuelve que el controlador no tenga que preguntar nada: cuando el pedido llega a la acción, ya pasó las dos. Microsoft pide el orden: «Call `UseAuthentication` before any middleware that depends on users being authenticated» (*Overview of ASP.NET Core Authentication*). **Qué no es:** la protección de una operación. Configurar la autenticación no protege nada por sí solo: «Configuring authentication doesn't automatically restrict access to endpoints. To require authenticated users by default in a server-side app, configure a fallback authorization policy» (misma página). EJ-N3.9 conserva la política de respaldo de [T-N3.2.2](#t-n3-2-2): todo pide sesión salvo lo marcado `AllowAnonymous`. Por qué una operación nueva queda protegida sin marcarla se trata en [T-N3.4.2](#t-n3-4-2).

```mermaid
flowchart LR
  P["Pedido"] --> A["UseAuthentication<br/>¿trae una credencial válida?<br/>arma HttpContext.User"]
  A --> Z{"UseAuthorization<br/>¿la operación pide algo?"}
  Z -- "AllowAnonymous" --> C["Controlador"]
  Z -- "pide sesión y no hay identidad" --> R401["challenge: 401"]
  Z -- "hay identidad y no alcanza" --> R403["forbid: 403<br/>(los niveles, U-N3.4)"]
  Z -- "hay identidad y alcanza" --> C
  C --> N["Regla del caso:<br/>422 si no se cumple"]
```

Términos de apoyo: autenticación, autorización, credencial, identidad (`ClaimsPrincipal`), desafío (*challenge*), prohibición (*forbid*), esquema de autenticación.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Consultar un tramo pide una persona identificada: sin ella, 401 (`Caso-De-Estudio.md` §6, HC-3). Dar de alta un tramo también; el 403 del nivel 1 llega con [U-N3.4](#u-n3-4) | C2: en el panel web, el 401 se ve como una vuelta a la página de ingreso; en la API, como el código. C1: igual con B y con C |
| E2 | Lo mismo para el bacheo (HC-5): la columna «Sin identificar» es 401 en cada fila | Igual que en E1 |
| E3 | No aplica en esta unidad: el técnico QGIS trabaja contra la base, no por la API (`Caso-De-Estudio.md` §6, «Lo que la matriz no cubre»); su cuenta de base es de la guía 1, N2 | — |
| E4 | Al levantar desde cero, la API tiene que responder 401 sin credencial igual que en la computadora de desarrollo: es una de las respuestas que la demostración puede mostrar | C3: vale en el compromiso |
| E5 | No aplica aquí: el ingreso en la app de teléfono lo enseña la guía 7, [T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5) | C2 (captura MAUI) |
| E6 | No aplica: la extensión no se construye en el compromiso | — |
| E7 | La columna «Sin identificar» de la matriz es un criterio de aceptación más de cada historia: «dado alguien sin identificar, cuando consulta, entonces 401» | C1: con B, sale de la tarea; con C, de la spec |

En C1 no hay diferencia de método: con B o con C, el 401 y el 403 son los mismos; cambia sólo dónde se escriben como criterio.

#### 4. Ejemplos concretos

**EJ-N3.9 (AC, construido; ver la apertura).** Esta sección usa el `Program.cs` de la API y las pruebas del ingreso. Precondiciones: las de la apertura. Resultado esperado: sin cookie, 401 con `application/problem+json` y sin `Location`; con la cookie del ingreso, 200; con una cookie alterada, 401; sin el evento `OnRedirectToLogin`, la prueba del 401 en rojo. Dónde: `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/`, `SALIDA.md` (pasos 5, 6 y 7.1), en la revisión `aa7a889`.

**`src/EJ-N3.9.Tramos.WebAPI/Program.cs`**, completo. Respecto de EJ-N3.6 cambian el anillo de claves, la identidad, la cookie con sus dos eventos, el esquema del documento y el primer administrador; la política de respaldo ya estaba. Las líneas del anillo de claves se explican en [T-N3.3.2](#t-n3-3-2), y las de Identity y el primer administrador, en [T-N3.3.3](#t-n3-3-3).

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure;
using Tramos.WebAPI.Cuentas;
using Tramos.WebAPI.OpenApi;

// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
// ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

builder.Services.AddControllers();                 // los controladores, con su validación
builder.Services.AddProblemDetails();              // los errores, en formato ProblemDetails
builder.Services.AddScoped<AltaDeTramoHandler>();  // el caso de uso del alta, tal cual
builder.Services.AddScoped<ObtenerTramoPorIdHandler>(); // la consulta por Id, que devuelve el modelo de lectura

// El anillo de claves con que se cifra la cookie. Para que el panel lea la cookie que emite esta API, las dos usan el
// mismo nombre de aplicación y el mismo directorio de claves (Sesion__DirectorioDeClaves, fuera del repositorio:
// quien tiene las claves puede fabricar una sesión). Sin directorio, las claves van al lugar que ASP.NET Core elige
// según el entorno (con HOME, la carpeta .aspnet/DataProtection-Keys del usuario; si no hay ninguno, sólo la memoria
// del proceso), y en un contenedor se pierden con él: las sesiones dejan de valer.
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

// Quién llama: el sistema de identidad de la plataforma (ASP.NET Core Identity) guarda las cuentas y verifica la
// clave; la sesión viaja en una cookie con el esquema Identity.Application.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddSignInManager()            // el ingreso: verifica la clave, cuenta los intentos y emite la cookie
    .AddAlmacenDeCuentas();        // dónde están las cuentas: lo decide Infrastructure
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = Sesion.Cookie;
    opciones.Cookie.HttpOnly = true;               // el JavaScript de la página no la puede leer
    opciones.Cookie.SameSite = SameSiteMode.Lax;   // desde otro sitio viaja sólo al navegar con GET, nunca en su POST
    opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
    opciones.SlidingExpiration = true;

    // Una API no manda a nadie a una página de ingreso: responde con el código y nada más. Desde .NET 10, en los
    // controladores con [ApiController] el manejador de la cookie ya responde 401 y 403 en lugar de redirigir, pero
    // deja un encabezado Location hacia /Account/Login, una página que esta API no tiene. Con estas dos líneas sale
    // sólo el código, y en todos los endpoints.
    opciones.Events.OnRedirectToLogin = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;   // no sé quién sos
        return Task.CompletedTask;
    };
    opciones.Events.OnRedirectToAccessDenied = contexto =>
    {
        contexto.Response.StatusCode = StatusCodes.Status403Forbidden;      // sé quién sos, y no podés
        return Task.CompletedTask;
    };
});

// Toda operación pide sesión salvo la que se marca pública a propósito (AllowAnonymous). Es la fila «Sin
// identificar → 401» de la matriz nivel × operación del caso. Los niveles 1 y 2 (403) todavía no están.
builder.Services.AddAuthorization(opciones =>
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// El documento OpenAPI declara el esquema de la cookie y, en cada operación que la pide, el requisito y su 401.
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer<EsquemaDeCookie>();
    opciones.AddOperationTransformer<SeguridadDeCadaOperacion>();
});

// Segunda mitad: armar el pipeline que recorre cada pedido.
var app = builder.Build();

app.UseExceptionHandler();   // una excepción que nadie capturó sale como 500, en ProblemDetails y sin detalles internos
app.UseStatusCodePages();    // un 401, un 404 o un 405 sin cuerpo también sale en ProblemDetails

app.UseAuthentication();     // lee la cookie, si viene
app.UseAuthorization();      // decide: sin usuario identificado, 401

// El documento, sólo en desarrollo y público a propósito: quien llama lo lee antes de tener sesión.
if (app.Environment.IsDevelopment())
    app.MapOpenApi().AllowAnonymous();

// Las capas que la WebAPI alcanza por sus referencias. No es una operación del caso: queda pública y fuera del
// documento, como en los pasos anteriores.
app.MapGet("/capas", () => new[]
{
    Tramos.Domain.Capa.Nombre,
    Tramos.Application.Capa.Nombre,
    Tramos.Infrastructure.Capa.Nombre,
    Tramos.Contracts.Capa.Nombre,
}).AllowAnonymous().ExcludeFromDescription();

app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos

// El primer arranque: si no hay cuentas y la configuración trae AdministradorInicial, se crea esa cuenta.
await PrimerAdministrador.CrearSiFaltaAsync(app.Services, app.Configuration);

app.Run();
```

Qué mirar: los dos eventos de la cookie cambian la redirección por el código, y nada más; `UseAuthentication` va antes de `UseAuthorization`; el documento y `/capas` son públicos a propósito.

**`tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/IngresoTests.cs`**, completo. Son pruebas con base (`[Category("Base")]`): levantan la API contra PostgreSQL. La prueba del 401 afirma tres cosas: el código, que no haya `Location` y que el cuerpo sea ProblemDetails.

```csharp
using System.Net.Http.Json;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Quién llama: sin cookie, 401; con la cookie que emitió el ingreso, la misma consulta da 200. El valor de la cookie
/// es un secreto mientras dura la sesión: la salida de las pruebas lo muestra tapado.
/// </summary>
[Category("Base")]
[TestFixture]
public class IngresoTests : ApiConBase
{
    private const string Consulta = "/api/tramos?ruta=RN9999";

    private static string Tapar(string setCookie)
    {
        var (par, atributos) = (setCookie.Split(';', 2)[0], setCookie.Contains(';') ? setCookie[setCookie.IndexOf(';')..] : "");
        var valor = par[(par.IndexOf('=') + 1)..];
        return $"{par[..par.IndexOf('=')]}=<{valor.Length} caracteres>{atributos}";
    }

    private async Task<string> IngresarAsync(HttpClient cliente)
    {
        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204));
        var setCookie = ingreso.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith(Sesion.Cookie + "="));
        TestContext.Out.WriteLine($"< 204; Set-Cookie: {Tapar(setCookie)}");
        return setCookie;
    }

    [Test]
    public async Task Sin_cookie_la_consulta_responde_401_y_no_redirige()
    {
        using var anonimo = ClienteSinSesion();

        var respuesta = await anonimo.GetAsync(Consulta);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"GET {Consulta}, sin cookie -> {(int)respuesta.StatusCode} {respuesta.Content.Headers.ContentType}");
        TestContext.Out.WriteLine(cuerpo);

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
        Assert.That(respuesta.Headers.Location, Is.Null, "una API no manda a una página de ingreso");
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    [Test]
    public async Task Con_la_cookie_del_ingreso_la_misma_consulta_responde_200()
    {
        using var cliente = ClienteSinSesion();
        var setCookie = await IngresarAsync(cliente);

        Assert.That(setCookie.ToLowerInvariant(), Does.Contain("httponly").And.Contain("samesite=lax").And.Contain("path=/"));

        using var pedido = new HttpRequestMessage(HttpMethod.Get, Consulta);
        pedido.Headers.Add("Cookie", setCookie.Split(';')[0]);
        var respuesta = await cliente.SendAsync(pedido);
        TestContext.Out.WriteLine($"GET {Consulta}, con la cookie -> {(int)respuesta.StatusCode}");
        TestContext.Out.WriteLine(await respuesta.Content.ReadAsStringAsync());

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
    }

    [TestCase(Operador, "Clave-equivocada-1")]
    [TestCase("nadie", "Clave-equivocada-1")]
    public async Task Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo(string usuario, string clave)
    {
        using var cliente = ClienteSinSesion();

        var respuesta = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(usuario, clave));
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"POST ingreso ({usuario}) -> {(int)respuesta.StatusCode} {cuerpo}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
        Assert.That(respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith(Sesion.Cookie + "=")), Is.False, "sin cookie de sesión");
        Assert.That(cuerpo, Does.Contain("Usuario o clave incorrectos."));
    }

    [Test]
    public async Task La_sesion_dice_a_quien_reconoce_la_API()
    {
        var (estado, _, cuerpo) = await PedirAsync(HttpMethod.Get, "/api/cuentas/sesion");

        Assert.That((int)estado, Is.EqualTo(200));
        Assert.That(cuerpo, Is.EqualTo("""{"usuario":"operador"}"""));
    }

    [Test]
    public async Task Una_cookie_alterada_da_401()
    {
        using var cliente = ClienteSinSesion();
        var par = (await IngresarAsync(cliente)).Split(';')[0];
        var medio = par.Length / 2;
        var alterada = par[..medio] + (par[medio] == 'A' ? 'B' : 'A') + par[(medio + 1)..];

        using var pedido = new HttpRequestMessage(HttpMethod.Get, Consulta);
        pedido.Headers.Add("Cookie", alterada);
        var respuesta = await cliente.SendAsync(pedido);
        TestContext.Out.WriteLine($"GET {Consulta}, con un carácter cambiado en la cookie -> {(int)respuesta.StatusCode}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task La_salida_le_pide_al_navegador_que_borre_la_cookie()
    {
        var respuesta = await Cliente.PostAsync("/api/cuentas/salida", null);
        var setCookie = respuesta.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith(Sesion.Cookie + "="));
        TestContext.Out.WriteLine($"POST salida -> {(int)respuesta.StatusCode}; Set-Cookie: {setCookie}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(204));
        Assert.That(setCookie, Does.StartWith($"{Sesion.Cookie}=;").And.Contain("expires=Thu, 01 Jan 1970"));
    }
}
```

**`tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/ApiConBase.cs`**, completo. Es la base de las pruebas con base de EJ-N3.16; ahora, antes de cada prueba, crea la cuenta `operador` con una clave inventada en la corrida e ingresa con ella, y ofrece `ClienteSinSesion()`, un cliente que no guarda cookies ni sigue redirecciones.

```csharp
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tramos.Contracts.Cuentas;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La API entera dentro del proceso de la prueba (WebApplicationFactory), contra PostgreSQL. Cada prueba parte de
/// la base del conjunto de ejemplo del caso: borrada, migrada y sembrada (zonas 1 y 2; rutas RN9999, RN9998 y
/// RH0001; tramos RN99990020 y RN99990030).
///
/// La conexión sale de la variable ConnectionStrings__TramosPruebas, propia de las pruebas, con «_api» al final del
/// nombre de la base: así no choca con las pruebas de Infrastructure, que usan la misma variable y pueden correr a
/// la vez. Se le pasa a la API como su cadena «Tramos», y la base de la aplicación no se toca aunque su variable
/// esté puesta. Sin la variable de las pruebas, quedan ignoradas, no fallan. Cada clase que hereda lleva la
/// categoría «Base».
///
/// La API pide sesión. Cada prueba parte también con una cuenta, «operador», cuya clave se inventa en cada corrida
/// (no está escrita en ningún lado), y el cliente de las pruebas ingresa con ella: guarda la cookie y la manda sola.
/// </summary>
public abstract class ApiConBase
{
    public const string Variable = "ConnectionStrings__TramosPruebas";
    protected const string Operador = "operador";
    protected static readonly string ClaveDelOperador = $"Prueba-1{Guid.NewGuid():N}";

    private string _conexion = "";
    private WebApplicationFactory<Program> _fabrica = null!;
    protected HttpClient Cliente { get; private set; } = null!;
    protected IServiceProvider Servicios => _fabrica.Services;

    /// <summary>Un cliente sin sesión, que no guarda cookies ni sigue redirecciones: lo que llega es lo que se ve.</summary>
    protected HttpClient ClienteSinSesion() =>
        _fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, AllowAutoRedirect = false });

    [OneTimeSetUp]
    public void LevantarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");

        var cadena = new NpgsqlConnectionStringBuilder(variable);
        cadena.Database = (cadena.Database ?? cadena.Username) + "_api";
        _conexion = cadena.ConnectionString;

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("ConnectionStrings:Tramos", _conexion);
            web.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "Warning");
        });
        Cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Apagar()
    {
        Cliente?.Dispose();
        _fabrica?.Dispose();
    }

    [SetUp]
    public async Task BaseDelConjuntoDeEjemplo()
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();

        // La API de la prueba trabaja sobre la base de las pruebas, no sobre la de la aplicación.
        Assert.That(db.Database.GetDbConnection().Database,
            Is.EqualTo(new NpgsqlConnectionStringBuilder(_conexion).Database));

        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        db.Zonas.AddRange(Zona.Crear(1, "Zona Norte"), Zona.Crear(2, "Zona Sur"));
        db.Rutas.AddRange(
            Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
            Ruta.Crear("RN9998", "Ruta del puerto", 1),
            Ruta.Crear("RH0001", "Ruta del sur", 2));
        var tramos = ambito.ServiceProvider.GetRequiredService<ITramoRepository>();
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
        await db.SaveChangesAsync();

        // Las cuentas, en su esquema, con su propia migración; y la cuenta de las pruebas.
        await ambito.ServiceProvider.GetRequiredService<CuentasDbContext>().Database.MigrateAsync();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var creada = await cuentas.CreateAsync(new IdentityUser(Operador), ClaveDelOperador);
        Assert.That(creada.Succeeded, Is.True, string.Join(" ", creada.Errors.Select(e => e.Description)));

        var ingreso = await Cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "el ingreso de la cuenta de las pruebas");
    }

    /// <summary>Cuántos tramos con ese código hay en la base, leído aparte de la API.</summary>
    protected async Task<int> TramosConCodigoAsync(string codigo)
    {
        await using var ambito = _fabrica.Services.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return await db.Tramos.CountAsync(t => t.Codigo == valor);
    }

    /// <summary>Un pedido HTTP: lo imprime, con la respuesta entera (estado, encabezados y cuerpo).</summary>
    protected async Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
        HttpMethod metodo, string ruta, string? json = null)
    {
        using var pedido = new HttpRequestMessage(metodo, ruta);
        if (json is not null)
            pedido.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var respuesta = await Cliente.SendAsync(pedido);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        TestContext.Out.WriteLine($"> {metodo} {ruta}");
        if (json is not null)
            TestContext.Out.WriteLine($"> {json}");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}");
        foreach (var (nombre, valores) in respuesta.Headers.Concat(respuesta.Content.Headers)
                     .Where(h => h.Key is "Location" or "Allow" or "Content-Type"))
            TestContext.Out.WriteLine($"< {nombre}: {string.Join(", ", valores)}");
        if (cuerpo != "")
            TestContext.Out.WriteLine($"< {cuerpo}");
        TestContext.Out.WriteLine("");

        return (respuesta.StatusCode, respuesta, cuerpo);
    }
}
```

**Cómo se corre** (`SALIDA.md`, «Qué se corrió» y pasos 1 y 5). La base y el SDK, en contenedores, desde la raíz del repositorio de guías; dentro del SDK, la compilación y las pruebas del ingreso (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run -d --rm --name ej-n3-9-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

dotnet build EJ-N3.9-Ingreso-Panel.slnx -v q -nologo
dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~IngresoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests" --logger "console;verbosity=normal"
dotnet test tests/EJ-N3.9.Tramos.Panel.Tests --no-build --filter "FullyQualifiedName~IngresoTests" --logger "console;verbosity=normal"

docker stop ej-n3-9-pg   # al terminar
```

**Lo medido** (`SALIDA.md`, paso 5). Lo que imprimen las pruebas del ingreso: sin cookie, con la cookie, la salida, a quién reconoce la API y los dos ingresos rechazados.

```text
< 204; Set-Cookie: .Tramos.Sesion=<624 caracteres>; path=/; samesite=lax; httponly
GET /api/tramos?ruta=RN9999, con la cookie -> 200
[{"id":"4f36793e-43eb-4e72-ad4d-51d015607814","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"ac2b7eb1-64f2-4dd0-bd24-14ff1b235216","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]

POST salida -> 204; Set-Cookie: .Tramos.Sesion=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; samesite=lax; httponly

> GET /api/cuentas/sesion
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"usuario":"operador"}


GET /api/tramos?ruta=RN9999, sin cookie -> 401 application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-5585f3f8824930a34abf1fc5be07e64c-e6aa05a00ff84a69-00"}

POST ingreso (operador) -> 401 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Usuario o clave incorrectos.","status":401,"traceId":"00-131aacb6f2173bb40382250f12ccad2b-6019682baa56f358-00"}

POST ingreso (nadie) -> 401 {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Usuario o clave incorrectos.","status":401,"traceId":"00-ad05c4eea57eda3367bd7c571c54f98e-7a13c748197acbcc-00"}
```

**La falla provocada** (`SALIDA.md`, paso 6): se borran las cinco líneas de `OnRedirectToLogin` y se corre la prueba del 401. La API **sigue respondiendo 401** (el cambio de .NET 10), pero con un `Location` hacia `/Account/Login`, una página que esta API no tiene.

```text
### 6. Falla provocada: la API sin la línea que cambia la redirección por 401
51,55d50
<     opciones.Events.OnRedirectToLogin = contexto =>
<     {
<         contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;   // no sé quién sos
<         return Task.CompletedTask;
<     };
[rc=1]
$ dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --filter FullyQualifiedName~Sin_cookie_la_consulta_responde_401_y_no_redirige --logger console;verbosity=normal -v q
Test run for /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /rg/Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET /api/tramos?ruta=RN9999, sin cookie -> 401 application/problem+json; charset=utf-8
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-e13cdf5acee5f52021cf44ccf4038ec9-657c7a1dd3ac1352-00"}

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Sin_cookie_la_consulta_responde_401_y_no_redirige [2 s]
  Error Message:
     una API no manda a una página de ingreso
Assert.That(respuesta.Headers.Location, Is.Null)
  Expected: null
  But was:  <http://localhost/Account/Login?ReturnUrl=%2Fapi%2Ftramos%3Fruta%3DRN9999>
```

La orden que la pone en rojo (`SALIDA.md`, paso 6; la salida no trae la que la deshace):

```bash
dotnet test tests/EJ-N3.9.Tramos.WebAPI.Tests --filter "FullyQualifiedName~Sin_cookie_la_consulta_responde_401_y_no_redirige" --logger "console;verbosity=normal" -v q
```

Por qué importa si el código ya es 401: el encabezado le dice a quien llama que vaya a una página que no existe, y un cliente que sigue redirecciones la va a pedir. Con el evento, sale sólo el código.

La API y el panel se levantan así, dentro del contenedor del SDK (`SALIDA.md`, paso 7). La `SALIDA.md` abrevia las tres órdenes `dotnet ef`; aquí van completas, con el proyecto y el de arranque de su paso 2, y las dos `dotnet run`, el entorno y `--no-launch-profile` que dice «Qué se corrió». La clave es una que inventás:

```bash
dotnet ef database drop --force --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI
dotnet ef database update --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI
dotnet ef database update --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI
ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves AdministradorInicial__Usuario=admin AdministradorInicial__Clave='<clave inventada>' dotnet run --project src/EJ-N3.9.Tramos.WebAPI --no-launch-profile --urls http://localhost:5071 &
ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves Api__Direccion=http://localhost:5071/ dotnet run --project src/EJ-N3.9.Tramos.Panel --no-launch-profile --urls http://localhost:5256 &
```

**De punta a punta** (`SALIDA.md`, paso 7.1), con `curl` contra la API corriendo:

```text
### 7.1 La API, sin cookie
$ curl -s -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 10:49:33 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-fa07496363d622153c2064eae7e4e816-f90a9c947debf9e8-00"}
[rc=0]
```

**Lo que no se midió todavía.** El 403: el evento `OnRedirectToAccessDenied` está configurado, pero ninguna operación lo pide hasta que lleguen los niveles (EJ-N3.11, [U-N3.4](#u-n3-4)); su respuesta queda SIN VERIFICAR en este ejemplo. Y un desvío de la norma, que este ejemplo no corrige: un 401 debe llevar un encabezado `WWW-Authenticate` (Microsoft lo recuerda citando la RFC 9110: «The server generating a 401 response MUST send a `WWW-Authenticate` header field», [*Configure JWT bearer authentication*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)). El token de EJ-N3.6 lo manda (`WWW-Authenticate: Bearer`, [T-N3.3.2](#t-n3-3-2)); en los encabezados del paso 7.1, la cookie no lo manda. Es un MUST de la norma, no un detalle, y aquí queda declarado como desvío, con su motivo: los únicos clientes de la API son el panel y las pruebas, que reconocen el 401 por el código y no leen ese encabezado. Un cliente que siga la norma al pie de la letra sí lo extrañaría.

#### 5. Preguntas guía

- ¿Qué código devuelve una consulta de tramos sin credencial, y cuál con una credencial válida? Escribilo antes de correr EJ-N3.9 y compará con el paso 5.
  *Pista:* [T-N3.3.1, parte 2](#t-n3-3-1), la pregunta «¿Qué le contesta la API a quien no pudo identificar…?»; lo medido, en la parte 4, «Lo medido» (paso 5).
- Reproducí la tabla del anexo para el alta y la consulta del tramo: ¿qué celdas podés llenar con lo medido aquí, y cuáles quedan para [U-N3.4](#u-n3-4)?
  *Pista:* la tabla está en la [parte 7 de T-N3.3.1](#t-n3-3-1); lo medido, en la parte 4 (pasos 5 y 7.1) y en su párrafo «Lo que no se midió todavía».
- Leyendo una prueba ajena: ¿afirma sólo el código, o también que no haya `Location`? ¿Pasaría con la falla provocada del paso 6?
  *Pista:* en la parte 4 de [T-N3.3.1](#t-n3-3-1), `IngresoTests.cs` y «La falla provocada» (paso 6); la parte 6 compara la prueba mala con la buena.
- ¿Cuándo no aplica? Cuando el rechazo no es por quién llama sino por la regla del caso: una ruta que no existe o un dato fuera del diccionario dan 422 aunque quien llama tenga todos los permisos ([T-N3.4.1](#t-n3-4-1)). Y en lo público a propósito, como el documento OpenAPI, donde no hay nada que rechazar.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La consulta sin credencial responde 403, o 302 a una página de ingreso | Responde 401, sin `Location`, con ProblemDetails (paso 5) |
| Un dato fuera del diccionario responde 403 «porque no se puede» | Responde 422: es una regla del caso, no un permiso (`TAUTH`) |
| La prueba del 401 afirma sólo el código | Afirma el código, que no hay `Location` y el tipo del cuerpo: así se pone en rojo con la falla del paso 6 |
| `UseAuthorization` antes de `UseAuthentication` | Primero se arma la identidad, después se decide con ella |
| Cada controlador lleva `[Authorize]` y alguien se olvida de uno | Política de respaldo: lo público es lo que se marca `AllowAnonymous` |

**Antipatrones.** Usar 401 y 403 como sinónimos; probar el rechazo con un navegador que sigue la redirección y «ve la página de ingreso», en lugar de mirar el código; comprobar dentro del controlador si hay usuario (`if (User.Identity is null)`), cuando el pipeline ya lo resolvió.

**Puntos clave.**
- Autenticación: quién sos, en cada pedido. Autorización: qué podés hacer, con esa identidad.
- 401, «no sé quién sos»; 403, «sé quién sos, y no podés»; 422, «la regla del caso no se cumple».
- La forma del desafío la decide el esquema: en la API, sólo el código.
- Configurar la autenticación no protege nada: protege la política.

#### 7. Anexo

**La tabla de decisión 401 / 403 de una operación.** Sin archivo propio: se llena aquí, una fila por operación, y sale de la matriz del caso.

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué hace, en palabras de la historia (HC-…)? |
| Sin credencial | ¿Qué responde si el pedido no trae cookie ni token? (401, o «pública a propósito» y por qué) |
| Credencial inválida | ¿Qué responde con una cookie alterada, vencida o de otras claves? (401) |
| Identificado, sin permiso | ¿Qué nivel no la puede hacer, y qué responde? (403; se llena con [U-N3.4](#u-n3-4)) |
| Identificado, con permiso | ¿Qué responde cuando todo está bien? (200, 201) |
| Regla del caso | ¿Qué dato hace que, aun con permiso, se rechace, y con qué código? (422) |
| Prueba | ¿Qué prueba afirma cada celda, y qué falla provocada la pone en rojo? |

**Lista de verificación.**
- [ ] Ninguna operación responde 403 a quien no se identificó.
- [ ] La API no responde con una redirección: sin `Location` en el 401 ni en el 403.
- [ ] `UseAuthentication` va antes de `UseAuthorization`.
- [ ] Lo público está marcado `AllowAnonymous` y es lo único público.
- [ ] Ningún rechazo de negocio usa 403.
- [ ] Cada celda medida tiene su prueba; las del 403 esperan a [U-N3.4](#u-n3-4).

**Fuentes.** [Microsoft Learn, *Overview of ASP.NET Core Authentication*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [Microsoft Learn, *Cookie login redirects are disabled for known API endpoints*](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/10/cookie-authentication-api-endpoints?view=aspnetcore-10.0) (actualizada el 2026-11-11; consultada el 2026-12-09); [Microsoft Learn, *Configure JWT bearer authentication in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [RFC 9110, §15.5.2 y §15.5.4](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.2) (consultada el 2026-12-09); `TAUTH`, [Lab-Documentos, *Autenticación y autorización*, en `19fa5b9`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md), L46; `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/SALIDA.md` (2026-12-09); `01-Marco-De-Referencia/Caso-De-Estudio.md` §6.

<a id="t-n3-3-2"></a>
### T-N3.3.2 Cookie y token Bearer

Marca PPS: la cookie del panel, esencial; el token Bearer, sin fuente en el Plan · Escenarios: E1, E2 · Ejemplos: EJ-N3.9 (AC, construido; ver la apertura); EJ-N3.8 (E: código existente en el laboratorio público, salida del 2026-12-09; el «malo»); EJ-N3.6 (AC, de [U-N3.2](#u-n3-2): el token de prueba); EJ-N3.7 (Ext pendiente: todavía no está publicado en su fuente)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer las dos formas de la credencial que viaja en cada pedido, la cookie y el token Bearer; a configurar la cookie de sesión para que la emita la API y la lea el panel; a reenviarla del panel a la API; y a saber qué pasa con una credencial copiada después de que la persona salió.

**Qué se necesita.** La autenticación de [T-N3.3.1](#t-n3-3-1) y el token de prueba de [T-N3.2.4](#t-n3-2-4).

Después del ingreso, la persona no vuelve a escribir su clave: lo que viaja en cada pedido es otra cosa, una credencial que el servidor sabe verificar. En el navegador esa credencial es una cookie, que el navegador manda solo. Un programa sin navegador suele mandar un token en un encabezado. En los ejemplos de esta guía, el panel consume la API, así que la cookie tiene que servir en los dos lados, y el panel tiene que pasársela a la API en nombre de la persona. La sección arma ese camino con EJ-N3.9, muestra el «malo» de EJ-N3.8 y deja el token Bearer como la otra forma, con lo medido en EJ-N3.6. Le sirve a quien construye el panel y la API.

#### 2. Definición

**Si HTTP no recuerda al cliente, ¿qué presenta en cada petición para que el servidor lo reconozca?**

**Respuesta: una credencial que el servidor sabe verificar sin preguntarle nada a la persona: una cookie de sesión o un token en el encabezado `Authorization`.**

Microsoft compara las dos: con el token, «the identity provider issues a JWT or tokens when authentication succeeds. You can send these tokens to other servers to authenticate, unlike cookies which you only send back to the issuing domain» ([*Configure JWT bearer authentication in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0), vista 10.0). Resuelve que la clave viaje una sola vez, en el ingreso. **Qué no es:** la clave. Si la clave viajara en cada pedido, cualquier registro de pedidos la tendría; la credencial vence y se puede descartar sin cambiar la clave.

**¿Qué guarda el navegador después del ingreso para no pedir la clave en cada página?**

**Respuesta: la cookie de autenticación, un valor cifrado con las claves del servidor que lleva adentro la identidad de la persona, y que el navegador devuelve en cada pedido al mismo sitio.**

En EJ-N3.9 se llama `.Tramos.Sesion`, la emite la API en el ingreso y mide 624 caracteres (`SALIDA.md`, paso 7.4). Lleva los datos de la identidad adentro: por eso Microsoft pide no cargarla, «developers should minimize the number of claim information included to just that necessary for their needs» ([Microsoft Learn, *Share authentication cookies among ASP.NET apps*](https://learn.microsoft.com/en-us/aspnet/core/security/cookie-sharing?view=aspnetcore-10.0)). Dos atributos la protegen en el navegador, y se configuran en el `Program.cs` de la API ([T-N3.3.1](#t-n3-3-1)): `HttpOnly`, que impide que el JavaScript de la página la lea, y `SameSite=Lax`, que la deja afuera de casi todos los pedidos que otro sitio arma por la persona, pero no de todos. Viaja igual cuando la persona sigue un enlace desde otro sitio: con `Lax`, el navegador la manda «for cross-site requests that meet both of the following criteria: The request is a top-level navigation […] The request uses a safe method», y un método seguro excluye «POST, PUT, and DELETE» ([MDN, *Set-Cookie*](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)). Por eso lo que cambia algo, como el ingreso y la salida, va por `POST`. Un tercer atributo, `Secure`, «Indicates that the cookie is sent to the server only when a request is made with the `https:` scheme (except on localhost)» (misma página), y en EJ-N3.9 depende de cómo llegó el navegador al panel: por HTTP, el `Set-Cookie` del paso 7.4 dice `path=/; samesite=lax; httponly`; por HTTPS, el panel le suma `secure` (paso 9). Ver la fila E4 de la parte 3. **Qué no es:** un número de sesión que se busca en una tabla. Quien tiene las claves con que se cifró la puede leer, y quien no las tiene, no: una cookie con un carácter cambiado da 401 (paso 5).

**¿Cómo lee el panel una cookie que emitió la API?**

**Respuesta: compartiendo con la API cuatro cosas: el nombre de la cookie, el esquema, el nombre de aplicación de Data Protection y el anillo de claves.**

El anillo de claves es el conjunto de claves con que Data Protection, la biblioteca de cifrado de ASP.NET Core, cifra y descifra la cookie. Microsoft lo dice para Identity: «Data protection keys and the app name must be shared among apps», y del esquema: «Whatever scheme is used, it must be used consistently *within and across* the shared cookie apps […] The scheme is used when encrypting and decrypting cookies» ([*Share authentication cookies among ASP.NET apps*](https://learn.microsoft.com/en-us/aspnet/core/security/cookie-sharing?view=aspnetcore-10.0), actualizada el 2026-12-04). En EJ-N3.9, el nombre y la aplicación son constantes de `Contracts` (`Sesion.Cookie`, `Sesion.Aplicacion`), el esquema es `Identity.Application` en los dos, y el directorio de claves sale de la configuración (`Sesion__DirectorioDeClaves`), fuera del repositorio, porque quien tiene las claves puede fabricar una sesión ([U-N3.5](#u-n3-5)). Que nadie configure el directorio no quiere decir que las claves queden dentro de un proceso: Data Protection busca un lugar solo, «If the user profile is available, keys are persisted to the *%LOCALAPPDATA%\ASP.NET\DataProtection-Keys* folder», y sólo cuando no encuentra ninguno, «keys aren't persisted outside of the current process» ([Microsoft Learn, *Data Protection key management and lifetime in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/default-settings?view=aspnetcore-10.0), actualizada el 2026-12-04). En el contenedor de las pruebas, ese lugar fue `/tmp/.aspnet/DataProtection-Keys` (paso 5). De las dos citas se deduce que dos aplicaciones del mismo usuario, en la misma máquina y con el mismo nombre de aplicación, compartirían las claves sin haberlo decidido (no se midió en EJ-N3.9). Por eso el ejemplo fija el directorio por configuración: dónde están las claves es una decisión, no un efecto del entorno. **Qué no es:** un ingreso único entre organizaciones. Compartir la cookie sirve entre aplicaciones de un mismo sitio que se confían; que una aplicación acepte el ingreso que hizo otra organización es OpenID Connect ([U-N3.7](#u-n3-7)). La falla provocada lo mide: con otro directorio de claves, el panel no puede descifrar la cookie y vuelve a mandar a ingresar (paso 7.7).

**Si el que llama a la API es el panel, ¿cómo llega a la API la identidad de la persona?**

**Respuesta: el panel copia la cookie de la persona en cada pedido que le hace a la API, con un `DelegatingHandler` en su cliente HTTP.**

Es una decisión de los ejemplos de esta guía, que se asienta como ADR ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)): el panel consume la API por *loopback*, con la cookie de la persona. *Loopback* quiere decir que la API y el panel se hablan dentro de la misma máquina, por `localhost`. El patrón es el de Microsoft para llamar a una API desde una Blazor Web App, con la cookie en lugar del token: «Subclass `DelegatingHandler` to attach a user's access token to outgoing requests. The token handler only executes on the server, so using `HttpContext` is safe» ([Microsoft Learn, *ASP.NET Core Blazor additional server-side security scenarios*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/additional-scenarios?view=aspnetcore-10.0), «Use a token handler for web API calls», actualizada el 2026-12-02). Ese «safe» vale para lo que se dibuja en el servidor dentro del pedido del navegador; desde el evento de un componente interactivo no siempre, y por eso el panel llama a la API sólo desde páginas sin `@rendermode` y desde endpoints (medido en EJ-N3.9, paso 8; se cuenta en la parte 4). Un detalle que el ejemplo resolvió: el cliente se crea con `UseCookies = false`. El manejador HTTP se comparte entre pedidos, y si guardara cookies, la de una persona viajaría en el pedido de otra. **Qué no es:** una cuenta propia del panel. Si el panel llamara a la API con su propia credencial, todas las altas quedarían a nombre del panel y la API no podría decidir por nivel ([U-N3.6](#u-n3-6), [U-N3.7](#u-n3-7)).

**¿Qué datos de la identidad viajan con la credencial para que la política decida?**

**Respuesta: los *claims*, pares de tipo y valor sobre la persona (su nombre, su nivel) que la credencial lleva y que la API lee de `HttpContext.User`.**

En EJ-N3.9 alcanza con el nombre: `GET /api/cuentas/sesion` devuelve `{"usuario":"admin"}` con la cookie que llegó desde el panel (paso 7.6), y el menú del panel muestra el mismo nombre (paso 7.5). El nivel como *claim* y la política que lo lee son de [U-N3.4](#u-n3-4). **Qué no es:** un dato que manda el cliente en el cuerpo. El autor de un alta sale de la identidad, nunca del pedido ([U-N3.6](#u-n3-6)).

**¿Qué presenta un programa sin navegador, que no guarda cookies?**

**Respuesta: un token Bearer, una credencial que el programa manda en el encabezado `Authorization: Bearer <token>`; en ASP.NET Core suele ser un JWT, un token firmado que lleva adentro sus *claims* y su vencimiento.**

«A JWT is a self-contained token that encapsulates information for an API resource or a client. The client that requests the JWT can request data from an API resource by using the Authorization header and a bearer token» (*Configure JWT bearer authentication*). La API lo valida sin consultar a nadie: firma, emisor, audiencia y vencimiento. Es la forma de EJ-N3.6, donde el token lo firma la prueba ([T-N3.2.4](#t-n3-2-4)), y lo medido allí muestra lo que pasa con un token vencido y con uno firmado con otra clave (parte 4). Nivel: sin fuente en el Plan de Trabajo, que no nombra JWT; en los ejemplos, el panel no lo usa. **Qué no es:** un token que el proyecto fabrica a partir del usuario y la clave. Microsoft lo desaconseja: «You should **NOT** create an access token from a username/password request», y para una aplicación web: «Only a secure HTTP only cookie is shared on the client browser» (*Configure JWT bearer authentication*). Por eso EJ-N3.7, que emite el token desde un servicio propio con usuario y clave, se cita para ver el token por dentro y no como modelo.

**¿Qué pasa con una credencial copiada después de que la persona salió?**

**Respuesta: sigue valiendo hasta que vence, porque el servidor la verifica con sus claves y no con una lista de sesiones abiertas; la salida sólo le pide al navegador que la borre.**

Del token, lo dice `TAUTH`: «Un JWT firmado es autocontenido: la API lo valida verificando la firma y los *claims*, sin consultar a nadie. Esa es exactamente la propiedad que lo hace escalable y la que hace que **no exista forma de invalidarlo antes de su `exp`** dentro del mecanismo» ([`TAUTH`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md#L162)). Con la cookie, EJ-N3.9 lo midió: después de la salida, el panel vuelve a mandar a ingresar, pero una copia de la cookie tomada antes sigue dando 200 en la API (paso 7.8). Lo que acota la ventana es el vencimiento (8 horas, renovables, en el ejemplo) y, con Identity, el sello de seguridad: «Custom C# code that's required to force a sign out on a user can call `UserManager<TUser>.UpdateSecurityStampAsync`, which immediately invalidates existing cookies the next time they're checked» ([Microsoft Learn, *ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0)). La misma página dice cuándo se comprueba: el validador del sello «hooks into the `CookieAuthenticationEvents.OnValidatePrincipal` event of an authentication cookie and queries the user datastore», y su intervalo, `SecurityStampValidatorOptions.ValidationInterval`, «defaults to 30 minutes because validating users on every request triggers a database query on every request for every user». En EJ-N3.9 no se midió: SIN VERIFICAR. Y hay una asimetría que se ve en el código: la API registra Identity, pero el panel lee la cookie con `AddCookie`, sin Identity y sin acceso a las cuentas. Que el panel siga aceptando una cookie después de un cambio del sello queda SIN VERIFICAR. **Qué no es:** borrar la cookie del navegador. «Lo que no es una salida es suponer que borrar el token del cliente lo invalida» (`TAUTH`).

```mermaid
sequenceDiagram
  participant N as Navegador
  participant P as Panel
  participant A as API
  N->>P: POST /cuenta/ingreso (usuario, clave)
  P->>A: POST /api/cuentas/ingreso (loopback)
  A-->>P: 204 + Set-Cookie .Tramos.Sesion
  P-->>N: 302 a / + la misma Set-Cookie
  N->>P: GET / con la cookie
  Note over P: la lee con el mismo esquema,<br/>nombre, aplicación y claves
  P->>A: GET /api/cuentas/sesion<br/>+ Cookie (ReenvioDeLaSesion)
  A-->>P: 200 {"usuario":"admin"}
  P-->>N: 200, la página
```

Términos de apoyo: cookie de autenticación, `HttpOnly`, `SameSite`, Data Protection, anillo de claves, loopback, `DelegatingHandler`, *claim*, token Bearer, JWT, vencimiento, sello de seguridad.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La cookie del ingreso viaja en cada consulta y en cada alta de un tramo, del navegador al panel y del panel a la API | C2: es la credencial del panel web; C1: igual con B y con C |
| E2 | Lo mismo para el bacheo | Igual que en E1 |
| E3 | No aplica: el técnico QGIS no usa cookie ni token; entra con su cuenta de base | — |
| E4 | En contenedores, el directorio de claves tiene que ser el mismo para la API y el panel y sobrevivir a un reinicio: si no, las sesiones dejan de valer. Las pruebas que no lo configuran ya lo advierten: «Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container» (`SALIDA.md`, paso 5). Microsoft lo pide así: «When hosting in a Docker container, keys should be persisted in a folder that's a Docker volume» (*Data Protection key management and lifetime*, parte 2). Cómo se comparte entre contenedores, en el complemento de Entorno, [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5). Con HTTPS en el panel, falta `Secure`: la API arma la cookie en un pedido HTTP por *loopback*, y su atributo `Secure` «is determined from the `HttpContext`» que la emite ([Microsoft Learn, `CookieBuilder.SecurePolicy`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookiebuilder.securepolicy?view=aspnetcore-10.0)). Copiada tal cual, llegaba al navegador sin `Secure` también con el panel en HTTPS (medido); por eso el panel se lo suma cuando el pedido del navegador es HTTPS (`EndpointsDeSesion.cs`; `SALIDA.md`, paso 9) | C3: vale en el compromiso. El volumen compartido: SIN VERIFICAR en este ejemplo, que corrió los dos en el mismo contenedor. Detrás de un proxy que termina el TLS, el panel ve HTTP: `Secure` depende de que reciba el esquema original (SIN VERIFICAR) |
| E5 | La app de teléfono no guarda cookies del panel: su sesión es de la guía 7, [T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5) | C2 (captura MAUI) |
| E6 | No aplica: la extensión no se construye en el compromiso | — |
| E7 | No aplica: la forma de la credencial no es un criterio de la historia, sino una decisión técnica: el ADR de los ejemplos de esta guía que dice que el panel consume la API con la cookie de la persona ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)) | — |

En C1 no hay diferencia: la cookie es la misma con B y con C. Con C, la spec puede nombrar el esquema de seguridad del contrato ([T-N3.2.3](#t-n3-2-3)).

#### 4. Ejemplos concretos

**EJ-N3.9 (AC, construido; ver la apertura).** Esta sección usa la parte del panel: la constante compartida, el `Program.cs` del panel, el reenvío, los endpoints del ingreso y la salida, y el documento que declara la cookie. Precondiciones: las de la apertura. Resultado esperado: sin cookie, el panel manda a `/ingreso`; con la cookie, 200 y la API reconoce a la persona; con otro directorio de claves, el panel no lee la cookie; después de la salida, una copia de la cookie sigue valiendo en la API. Dónde: `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/`, `SALIDA.md` (pasos 5 y 7), en la revisión `aa7a889`.

**`src/EJ-N3.9.Tramos.Contracts/Cuentas/Sesion.cs`**, completo: lo que el panel y la API acuerdan. Va en `Contracts` porque es el único proyecto que los dos referencian.

```csharp
namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Lo que el panel y la API tienen que acordar para que la cookie que emite una la lea la otra. Además de estos dos
/// valores, las dos usan el mismo esquema (Identity.Application) y el mismo anillo de claves (un directorio que se
/// configura con Sesion__DirectorioDeClaves, fuera del repositorio).
/// </summary>
public static class Sesion
{
    /// <summary>El nombre de la cookie de sesión.</summary>
    public const string Cookie = ".Tramos.Sesion";

    /// <summary>El nombre de aplicación de Data Protection: con otro, las claves no se comparten.</summary>
    public const string Aplicacion = "Tramos";
}
```

**`src/EJ-N3.9.Tramos.Panel/Program.cs`**, completo. El panel no registra Identity ni ve la base de cuentas: sólo sabe leer la cookie. Sigue referenciando sólo `Contracts`.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Components;
using Tramos.Panel.Cuentas;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La sesión es la cookie que emite la API. El panel la lee con el mismo esquema, el mismo nombre de cookie, el mismo
// nombre de aplicación y el mismo directorio de claves (Sesion__DirectorioDeClaves, fuera del repositorio).
var proteccion = builder.Services.AddDataProtection().SetApplicationName(Sesion.Aplicacion);
var directorioDeClaves = builder.Configuration["Sesion:DirectorioDeClaves"];
if (!string.IsNullOrEmpty(directorioDeClaves))
    proteccion.PersistKeysToFileSystem(new DirectoryInfo(directorioDeClaves));

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opciones =>
    {
        opciones.Cookie.Name = Sesion.Cookie;
        opciones.LoginPath = "/ingreso";          // sin sesión, el panel manda a la persona a ingresar
    });

// Todo el panel pide sesión, salvo lo que se marca público a propósito: la página de ingreso y las hojas de estilo.
builder.Services.AddAuthorization(opciones =>
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddCascadingAuthenticationState();   // los componentes saben quién ingresó

// La API, por loopback, con la cookie de quien pide. UseCookies = false: el cliente no guarda cookies propias.
// Si las guardara, la cookie de una persona viajaría en los pedidos de otra, porque el manejador se comparte.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ReenvioDeLaSesion>();
builder.Services.AddHttpClient(ApiDeTramos.Nombre, cliente =>
        cliente.BaseAddress = new Uri(builder.Configuration["Api:Direccion"]
            ?? throw new InvalidOperationException("Falta la dirección de la API (Api:Direccion).")))
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { UseCookies = false })
    .AddHttpMessageHandler<ReenvioDeLaSesion>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets().AllowAnonymous();   // las hojas y los scripts: la página de ingreso también los usa
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapearSesion();

app.Run();
```

**`src/EJ-N3.9.Tramos.Panel/Cuentas/ReenvioDeLaSesion.cs`** y **`ApiDeTramos.cs`**, completos:

```csharp
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// Cada pedido que el panel le hace a la API lleva la cookie de sesión de la persona que está usando el panel. La
/// cookie la trajo el navegador en su pedido al panel; este manejador la copia en el pedido a la API. Sólo copia esa
/// cookie: las demás del navegador no son asunto de la API.
/// Es el patrón de Microsoft para llamar a una API desde un Blazor Web App (un DelegatingHandler que lee el
/// HttpContext del servidor), con la cookie en lugar de un token. Vale en lo que se dibuja en el servidor dentro del
/// pedido del navegador (páginas sin @rendermode y endpoints), que es donde el panel llama a la API. Desde el evento
/// de un componente interactivo no sirve: sin WebSocket no hay HttpContext y la API responde 401; con WebSocket viaja
/// la cookie que el navegador mandó al abrir el circuito, aunque después la haya borrado.
/// </summary>
public sealed class ReenvioDeLaSesion(IHttpContextAccessor contexto) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken cancelacion)
    {
        var valor = contexto.HttpContext?.Request.Cookies[Sesion.Cookie];
        if (!string.IsNullOrEmpty(valor))
            pedido.Headers.Add("Cookie", $"{Sesion.Cookie}={valor}");

        return base.SendAsync(pedido, cancelacion);
    }
}
```

```csharp
namespace Tramos.Panel.Cuentas;

/// <summary>El cliente HTTP con que el panel llama a la API, por loopback. Su dirección sale de la configuración (Api:Direccion).</summary>
public static class ApiDeTramos
{
    public const string Nombre = "Api";
}
```

La dirección de la API va en `appsettings.json` del panel, como dato de desarrollo (no es un secreto):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Api": {
    "Direccion": "http://localhost:5071/"
  }
}
```

**`src/EJ-N3.9.Tramos.Panel/Cuentas/EndpointsDeSesion.cs`**, completo. El ingreso y la salida son endpoints y no código de un componente: la cookie se escribe en la respuesta HTTP, y con el circuito de Blazor abierto esa respuesta ya se mandó. El panel no verifica la clave ni arma la cookie: le pasa al navegador la que emitió la API.

```csharp
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// El ingreso y la salida del panel. Son endpoints y no código de un componente porque la cookie se escribe en la
/// respuesta HTTP: con el circuito ya abierto, esa respuesta ya se mandó.
/// </summary>
public static class EndpointsDeSesion
{
    public static void MapearSesion(this IEndpointRouteBuilder app)
    {
        // El ingreso: el panel no verifica la clave ni arma la cookie. Le pasa el usuario y la clave a la API, y si la
        // API acepta, le pasa al navegador la cookie que emitió la API, tal cual.
        app.MapPost("/cuenta/ingreso", async (HttpContext http, [FromForm] string? usuario, [FromForm] string? clave,
            [FromForm] string? returnUrl, IHttpClientFactory clientes) =>
        {
            var api = clientes.CreateClient(ApiDeTramos.Nombre);
            using var respuesta = await api.PostAsJsonAsync("api/cuentas/ingreso",
                new IngresoRequest(usuario ?? "", clave ?? ""));

            if (respuesta.StatusCode != HttpStatusCode.NoContent
                || !respuesta.Headers.TryGetValues("Set-Cookie", out var cookies))
                return Results.Redirect($"/ingreso?estado=rechazado&ReturnUrl={Uri.EscapeDataString(DestinoLocal(returnUrl))}");

            // La API la arma en un pedido HTTP (loopback), y por eso sin Secure. Si el navegador llegó por HTTPS, el
            // panel se lo pone: así la cookie no viaja nunca por HTTP.
            foreach (var cookie in cookies)
                http.Response.Headers.Append("Set-Cookie",
                    http.Request.IsHttps && !cookie.Contains("; secure", StringComparison.OrdinalIgnoreCase)
                        ? cookie + "; secure"
                        : cookie);
            return Results.Redirect(DestinoLocal(returnUrl));
        }).AllowAnonymous();

        // La salida: el navegador borra la cookie. Es un POST con su token antifalsificación (IFormCollection lo pide),
        // no un enlace: un enlace lo puede disparar otra página.
        app.MapPost("/cuenta/salida", async (HttpContext http, IFormCollection formulario) =>
        {
            await http.SignOutAsync(IdentityConstants.ApplicationScheme);
            return Results.Redirect("/ingreso?estado=salida");
        });
    }

    /// <summary>
    /// Sólo se vuelve a una dirección del panel: con una dirección de afuera, el ingreso serviría para mandar a la
    /// persona a otro sitio (una redirección abierta).
    /// </summary>
    public static string DestinoLocal(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith('/')
        && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\")
            ? returnUrl
            : "/";
}
```

**El inicio del panel pregunta a quién reconoce la API.** Es la prueba visible del reenvío. El bloque `@code` de `Components/Pages/Home.razor`, que se suma a la página de [U-N4.9](Arquitectura-NET-Clean-4-Panel.md#u-n4-9), más el `@inject IHttpClientFactory Clientes` y el párrafo `<p id="sesion-en-la-api">@reconocimiento</p>` en la cabecera:

```razor
@code {
    private string reconocimiento = "";

    // La página se dibuja en el servidor, dentro del pedido del navegador: el cliente «Api» toma de ese pedido la
    // cookie de sesión y se la pasa a la API (ReenvioDeLaSesion).
    protected override async Task OnInitializedAsync()
    {
        try
        {
            var api = Clientes.CreateClient(ApiDeTramos.Nombre);
            using var respuesta = await api.GetAsync("api/cuentas/sesion");
            reconocimiento = respuesta.IsSuccessStatusCode
                ? $"La API te reconoce como «{(await respuesta.Content.ReadFromJsonAsync<SesionResponse>())?.Usuario}»."
                : $"La API no reconoce la sesión: respondió {(int)respuesta.StatusCode}.";
        }
        catch (HttpRequestException)
        {
            reconocimiento = "La API no respondió.";
        }
    }
}
```

**El menú de usuario muestra la sesión.** En `Components/Layout/Navegacion.razor` de [U-N4.9](Arquitectura-NET-Clean-4-Panel.md#u-n4-9) cambian tres cosas: el nombre y las iniciales salen de la sesión, la salida pasa a ser un formulario `POST` con su token antifalsificación, y el componente recibe el estado de la sesión. El token antifalsificación es un valor que el servidor pone en el formulario y comprueba cuando el formulario vuelve, para que otro sitio no pueda mandarlo en nombre de la persona: «The server sends a token associated with the current user's identity to the client», el cliente lo devuelve, y «If the server receives a token that doesn't match the authenticated user's identity, the request is rejected» ([Microsoft Learn, *Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0), actualizada el 2026-12-04). Los cambios, en el formato de `diff` (`<` lo de EJ-N4.19, `>` lo de EJ-N3.9):

```diff
5a6
> @using Microsoft.AspNetCore.Components.Authorization
44c45
<         @* El usuario es ILUSTRATIVO: el ingreso real llega con la autenticación. *@
---
>         @* El usuario es el de la sesión: el nombre viaja en la cookie que emitió la API. *@
48,49c49,50
<                 <span class="avatar" aria-hidden="true">UE</span>
<                 <span>Usuario de ejemplo</span>
---
>                 <span class="avatar" aria-hidden="true">@Iniciales</span>
>                 <span>@usuario</span>
53c54
<                     <span class="avatar" aria-hidden="true">UE</span>
---
>                     <span class="avatar" aria-hidden="true">@Iniciales</span>
55,56c56,57
<                         <div class="user-menu__name">Usuario de ejemplo</div>
<                         <div class="user-menu__email">usuario@ejemplo.test</div>
---
>                         <div class="user-menu__name">@usuario</div>
>                         <div class="user-menu__email">Sesión del panel</div>
64,66c65,70
<                 @* El lugar del cierre de sesión. Su forma real es un formulario POST con el botón adentro,
<                    y se arma con el ingreso; mientras tanto, el botón está deshabilitado. *@
<                 <button type="button" class="user-menu__item user-menu__item--danger" disabled>Cerrar sesión</button>
---
>                 @* El cierre de sesión es un formulario POST con el botón adentro y su token antifalsificación:
>                    un enlace lo podría disparar otra página. data-enhance="false": lo envía el navegador. *@
>                 <form method="post" action="cuenta/salida" data-enhance="false">
>                     <AntiforgeryToken />
>                     <button type="submit" class="user-menu__item user-menu__item--danger">Cerrar sesión</button>
>                 </form>
106a111,123
>     private string usuario = "";
> 
>     /// <summary>Quién ingresó. Lo da AddCascadingAuthenticationState, a partir de la cookie.</summary>
>     [CascadingParameter]
>     private Task<AuthenticationState>? EstadoDeSesion { get; set; }
> 
>     private string Iniciales => usuario.Length == 0 ? "?" : usuario[..Math.Min(2, usuario.Length)].ToUpperInvariant();
> 
>     protected override async Task OnInitializedAsync()
>     {
>         if (EstadoDeSesion is not null)
>             usuario = (await EstadoDeSesion).User.Identity?.Name ?? "";
>     }
```

**El documento declara la cookie.** [T-N3.2.2](#t-n3-2-2) dejó dicho que el requisito no depende del esquema; aquí cambia el esquema que el requisito nombra. En OpenAPI, una cookie se describe como una clave de API que viaja en una cookie. Los dos transformers, completos:

```csharp
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de documento: declara el esquema de seguridad de la API, la cookie de sesión. En OpenAPI, una cookie
/// se describe como una clave de API que viaja en una cookie (type: apiKey, in: cookie, name: el nombre de la cookie).
/// El generador describe rutas y modelos, pero no sabe cómo se identifica quien llama: eso lo agrega este transformer.
/// Tipos de Microsoft.OpenApi 2.x, los de .NET 10.
/// </summary>
internal sealed class EsquemaDeCookie : IOpenApiDocumentTransformer
{
    public const string Nombre = "Sesion";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Nombre] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Cookie,
            Name = Sesion.Cookie,
            Description = "La cookie de sesión que emite POST /api/cuentas/ingreso. El panel la reenvía en cada pedido.",
        };
        return Task.CompletedTask;
    }
}
```

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de operación: en cada operación que pide sesión, agrega el requisito «Sesion» y la respuesta 401.
/// Sigue la misma regla que la API: todo pide sesión (la política de respaldo de Program.cs) salvo lo marcado con
/// AllowAnonymous. Así el documento dice, operación por operación, lo mismo que la API exige.
/// </summary>
internal sealed class SeguridadDeCadaOperacion : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;   // pública a propósito: sin requisito y sin 401

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(EsquemaDeCookie.Nombre, context.Document)] = [],
        });

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Sin identificar: falta la cookie de sesión o no es válida." });
        return Task.CompletedTask;
    }
}
```

```csharp
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// El documento OpenAPI dice cómo se identifica quien llama: la cookie de sesión, como clave de API en una cookie.
/// No pide base: el documento sale del código.
/// </summary>
public class DocumentoDeLaSesionTests
{
    [Test]
    public async Task El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        using var doc = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json"));
        var raiz = doc.RootElement;
        var esquema = raiz.GetProperty("components").GetProperty("securitySchemes").GetProperty("Sesion");
        TestContext.Out.WriteLine($"securitySchemes.Sesion: {esquema}");

        Assert.That(esquema.GetProperty("type").GetString(), Is.EqualTo("apiKey"));
        Assert.That(esquema.GetProperty("in").GetString(), Is.EqualTo("cookie"));
        Assert.That(esquema.GetProperty("name").GetString(), Is.EqualTo(Sesion.Cookie));

        var paths = raiz.GetProperty("paths");
        var consulta = paths.GetProperty("/api/tramos/{id}").GetProperty("get");
        var ingreso = paths.GetProperty("/api/cuentas/ingreso").GetProperty("post");

        Assert.That(consulta.GetProperty("security")[0].TryGetProperty("Sesion", out _), Is.True);
        Assert.That(consulta.GetProperty("responses").TryGetProperty("401", out _), Is.True);
        Assert.That(ingreso.TryGetProperty("security", out _), Is.False, "el ingreso es público");
    }
}
```

**Las pruebas del panel** (enteras, en el repositorio de guías; aquí, el ayudante que fabrica la cookie y una prueba de cada archivo): sin sesión, la página de ingreso, una cookie de otras claves y el reenvío. No necesitan la API ni la base: la cookie la fabrica la prueba con las claves del panel.

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>
/// Una cookie de sesión para las pruebas del panel, cifrada con las claves del panel que corre en la prueba: es la
/// misma que emitiría la API si compartiera esas claves. Así las pruebas de las páginas no necesitan la API.
/// </summary>
internal static class SesionDePrueba
{
    /// <summary>Una dirección donde nadie escucha: el panel de la prueba no tiene API.</summary>
    public const string ApiAusente = "http://127.0.0.1:9/";

    public static string Cookie(IServiceProvider servicios, string usuario)
    {
        var opciones = servicios.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);
        return $"{Sesion.Cookie}={opciones.TicketDataFormat.Protect(Ticket(usuario))}";
    }

    public static AuthenticationTicket Ticket(string usuario) => new(
        new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, usuario)], IdentityConstants.ApplicationScheme)),
        IdentityConstants.ApplicationScheme);
}
```

```csharp
// …
public class IngresoTests
// …
    [TestCase("/")]
    [TestCase("/tramos")]
    [TestCase("/bacheos")]
    public async Task Sin_sesion_cada_pagina_manda_a_ingresar(string ruta)
    {
        var respuesta = await cliente.GetAsync(ruta);

        TestContext.Out.WriteLine($"GET {ruta} -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.PathAndQuery,
            Is.EqualTo($"/ingreso?ReturnUrl={Uri.EscapeDataString(ruta)}"));
    }

// … (el resto, en el archivo)
```

```csharp
// …
public class ReenvioDeLaSesionTests
// …
    [Test]
    public async Task Pasa_la_cookie_de_sesion_y_ninguna_otra()
    {
        var pedido = await Reenviar($"tema=oscuro; {Sesion.Cookie}=valor-cifrado; otra=1");

        Assert.That(pedido.Headers.GetValues("Cookie"), Is.EqualTo(new[] { $"{Sesion.Cookie}=valor-cifrado" }));
    }

// … (el resto, en el archivo)
```

**Lo medido.** El documento (paso 5):

```text
securitySchemes.Sesion: {
        "type": "apiKey",
        "description": "La cookie de sesión que emite POST /api/cuentas/ingreso. El panel la reenvía en cada pedido.",
        "name": ".Tramos.Sesion",
        "in": "cookie"
      }
```

Las pruebas del panel (paso 5):

```text
GET / -> 302 http://localhost/ingreso?ReturnUrl=%2F

GET /tramos -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos

  Passed Con_la_cookie_la_pagina_responde_200 [246 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("/tramos","/tramos") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("https://otro.sitio/","/") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel("//otro.sitio/","/") [< 1 ms]
  Passed Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel(null,"/") [< 1 ms]
  Passed La_pagina_de_ingreso_es_publica_y_trae_el_formulario [111 ms]
  Passed Las_hojas_de_estilo_son_publicas [21 ms]
  Passed Sin_sesion_cada_pagina_manda_a_ingresar("/") [4 ms]
  Passed Sin_sesion_cada_pagina_manda_a_ingresar("/tramos") [< 1 ms]
GET /bacheos -> 302 http://localhost/ingreso?ReturnUrl=%2Fbacheos

GET / con otra clave -> 302 http://localhost/ingreso?ReturnUrl=%2F
```

De punta a punta (pasos 7.2 y 7.5 a 7.8; el 7.4, el ingreso, está en [T-N3.3.3](#t-n3-3-3)): sin cookie, el panel manda a ingresar; con la cookie, el panel y la API reconocen a `admin`; con otro directorio de claves, el panel no lee la cookie; y después de la salida, la copia sigue valiendo en la API.

```text
### 7.2 El panel, sin cookie
$ curl -s -i http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]
```

```text
### 7.5 El panel con la cookie: la página y lo que la API le contestó al panel
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
<p id="sesion-en-la-api">La API te reconoce como &#xAB;admin&#xBB;.</p>
<div class="user-menu__name">admin</div>
[rc=0]

### 7.6 La API, con la misma cookie
$ curl -s -i --cookie ".Tramos.Sesion=<la del navegador>" http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"usuario":"admin"}

[rc=0]

### 7.7 Falla provocada: el panel con otro directorio de claves
$ Sesion__DirectorioDeClaves=/tmp/otras-claves … dotnet run --project src/EJ-N3.9.Tramos.Panel --urls http://localhost:5256 &
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]
$ Sesion__DirectorioDeClaves=/tmp/claves … dotnet run --project src/EJ-N3.9.Tramos.Panel --urls http://localhost:5256 &   (de vuelta)

### 7.8 La salida, y la cookie copiada antes de salir
$ curl -s -b sesion.txt http://localhost:5256/   (el token del formulario de salida, en el menú de usuario)
token del formulario: 198 caracteres
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>" http://localhost:5256/cuenta/salida
HTTP/1.1 302 Found
Location: /ingreso?estado=salida
Set-Cookie: .Tramos.Sesion=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; samesite=lax; httponly
[rc=0]
$ curl -s -i -b sesion.txt http://localhost:5256/
HTTP/1.1 302 Found
Location: http://localhost:5256/ingreso?ReturnUrl=%2F
[rc=0]
$ curl -s -i --cookie ".Tramos.Sesion=<la copiada en 7.4>" http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
{"usuario":"admin"}

[rc=0]
```

**El reenvío desde el circuito, medido aparte** (`SALIDA.md`, paso 8). El inicio llama a la API mientras se dibuja en el servidor, dentro del pedido del navegador (paso 7.5). Para ver qué pasa con el circuito ya abierto, una página de prueba con `@rendermode InteractiveServer`, que no queda en el ejemplo, llamó a `GET /api/cuentas/sesion` desde el evento de un botón, en Chromium:

```text
1. circuito por WebSocket, con la sesión
  resultado de la API: 200 admin
  HttpContext: GET /_blazor; WebSockets=True; cookie de sesión presente=True
1b. mismo circuito, después de borrar las cookies del navegador
  resultado de la API: 200 admin
2. circuito sin WebSocket (window.WebSocket = undefined), con la sesión
  resultado de la API: 401
  HttpContext: null
```

Con WebSocket, el manejador ve el pedido que abrió el circuito (`GET /_blazor`) y su cookie, y la API reconoce a la persona. Pero esa cookie es la de aquel momento: con las cookies del navegador ya borradas, la API sigue respondiendo 200. Sin WebSocket, el circuito viaja por otros pedidos, no hay `HttpContext` y la API responde 401. Es lo que advierte Microsoft: «IHttpContextAccessor generally should be avoided with interactive rendering because a valid HttpContext isn't always available» ([Microsoft Learn, *IHttpContextAccessor/HttpContext in ASP.NET Core Blazor apps*](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/httpcontext?view=aspnetcore-10.0), actualizada el 2026-12-02). Por eso, en EJ-N3.9 y en los pasos que lo copian, el panel llama a la API sólo desde páginas sin `@rendermode` y desde endpoints, y el comentario de `ReenvioDeLaSesion` lo dice.

**EJ-N3.8 (E: código existente en el laboratorio público, salida del 2026-12-09; el «malo»).** Demuestra un ingreso por cookie en Blazor Server que funciona de punta a punta con una sola credencial escrita como constante en el código: sirve para ver dónde se configura la cookie de un panel y, a la vez, qué no se hace. Precondiciones: el SDK de .NET 10 y un clon limpio del laboratorio. Resultado esperado: sin cookie, 302 a `/login`; con la credencial que está en el código, 302 a `/` y la cookie `auth_token`; con la cookie, la página de inicio. Dónde: el laboratorio público [Lab-E2E.WebBlazor, en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d): la cookie en [`src/WebBlazor.Login/Program.cs`, L21-L22](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/src/WebBlazor.Login/Program.cs#L21-L22) y la credencial en [`src/WebBlazor.Login/Services/IdentityService.cs`, L18-L19](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/src/WebBlazor.Login/Services/IdentityService.cs#L18-L19); su salida, en `Ejemplos/01-Clean/EJ-N3.8-Credencial-Fija-De-Laboratorio/SALIDA.md`. Aquí no se copia el código: se muestra lo capturado.

```text
### 1. Dónde está la credencial y dónde se configura la cookie
$ grep -n Admitido src/WebBlazor.Login/Services/IdentityService.cs
18:    private const string IdentificadorAdmitido = "admin";
19:    private const string SecretoAdmitido = "admin";
30:        if (!string.Equals(identificador, IdentificadorAdmitido, StringComparison.Ordinal)
31:            || !string.Equals(secreto, SecretoAdmitido, StringComparison.Ordinal))
[rc=0]
$ sed -n 20,35p src/WebBlazor.Login/Program.cs
#region Autentificación - login - esquema basado en cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token"; //default Cookie
        options.LoginPath = IdentityEndpoints.SuperficieDeAcceso;
        options.AccessDeniedPath = "/Error";
        options.ReturnUrlParameter = "returnurl";
        //
        options.Cookie.IsEssential = true;//algunos navegadores bloquean las cookies que no son esenciales
        options.Cookie.MaxAge = null;// TimeSpan.FromMinutes(30);
        //                             //options.IdleTimeout = TimeSpan.FromDays(30); //tiempo de inactividad
        options.Cookie.HttpOnly = true; //evita acceso de javascript
        options.Cookie.SameSite = SameSiteMode.Strict;// Lax para casos como OAuth, OpenID Connect, etc.
    });
builder.Services.AddAuthorization();
[rc=0]
```

El paso 2 de la `SALIDA.md`, la compilación, se omite aquí: no muestra nada de la cookie ni de la credencial.

```text

### 3. El ingreso, con lo que dice el código
$ dotnet run --project src/WebBlazor.Login --urls http://localhost:5300 &
$ curl -s -i http://localhost:5300/
HTTP/1.1 302 Found
Location: http://localhost:5300/login?returnurl=%2F
[rc=0]
token del formulario: 155 caracteres
$ curl -s -i -b j.txt -c j.txt -d "__RequestVerificationToken=<token>&identificador=admin&secreto=otra&returnurl=/" http://localhost:5300/identidad/ingreso
HTTP/1.1 302 Found
Location: /login?estado=credenciales-rechazadas
[rc=0]
$ curl -s -i -b j.txt -c j.txt -d "__RequestVerificationToken=<token>&identificador=admin&secreto=admin&returnurl=/" http://localhost:5300/identidad/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: auth_token=<tapado>; path=/; samesite=strict; httponly
[rc=0]
$ curl -s -i -b j.txt http://localhost:5300/
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
<h1>Inicio</h1>
[rc=0]
```

Qué se toma de él y qué no. Se toma lo mismo que hace EJ-N3.9: el ingreso es un endpoint `POST`, el rechazo no dice qué campo falló, la vuelta sólo va a una ruta local, y la cookie es `HttpOnly`. No se toma la credencial: el ingreso funciona, y quien lee el repositorio público ingresa. No hay cuentas ni hash: la comparación es con una constante. Es también el «malo» de [U-N3.5](#u-n3-5). Una diferencia que no es error: aquí `SameSite=Strict`; en EJ-N3.9, `Lax`.

**EJ-N3.6 (AC, de [U-N3.2](#u-n3-2)): el token Bearer, medido.** El token lo firma la prueba (`TokenDePrueba`, [T-N3.2.4](#t-n3-2-4)), con una clave, un emisor y una audiencia inventados, y la API lo valida con `AddJwtBearer`. Lo que contesta la API con un token vencido y con uno firmado con otra clave (`Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/SALIDA.md`, paso 5):

```text
> GET /api/tramos?ruta=RN9999 (token vencido)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 09:52:36'"
> GET /api/tramos?ruta=RN9999 (token de otra clave)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"
```

Dos diferencias con la cookie, medidas: el 401 del token lleva `WWW-Authenticate: Bearer` con el motivo; y el token no viaja solo, lo pone en el encabezado el programa que llama.

**EJ-N3.7 (Ext pendiente; nivel: sin fuente en el Plan; ruta y revisión: A CONSTRUIR, al publicarse).** Todavía no está publicado en el repositorio público del laboratorio, así que nada de lo que sigue se puede comprobar hoy: queda SIN VERIFICAR para el lector hasta que se publique. Tal como se lo describe aquí, es la solución `RestApiJwt` del laboratorio Lab-Documentos: un servicio que comprueba usuario y clave y emite los tokens, una API que los valida y una consola que pide el token, llama y lo renueva cuando vence. Se cita para ver el token por dentro: sus *claims*, su vencimiento y la renovación. Su topología, con el emisor en otro programa, se ubica en [U-N3.7](#u-n3-7). No es un modelo para el panel: emite el token desde un pedido con usuario y clave, lo que Microsoft desaconseja (parte 2).

#### 5. Preguntas guía

- ¿Qué cuatro cosas tienen que compartir el panel y la API para que la cookie que emite una la lea la otra? Para cada una, decí dónde está en EJ-N3.9.
  *Pista:* [T-N3.3.2, parte 2](#t-n3-3-2), «¿Cómo lee el panel una cookie que emitió la API?»; en la parte 4, `Sesion.cs` y los dos `Program.cs`; en la parte 7, «El acuerdo de la cookie compartida».
- ¿Dónde se configura la cookie del panel en EJ-N3.8, y qué le falta para no ser el «malo»?
  *Pista:* la parte 4 de [T-N3.3.2](#t-n3-3-2), «EJ-N3.8», con su punto 1, «Dónde está la credencial y dónde se configura la cookie»; la fila de EJ-N3.8 en la parte 6.
- ¿Qué pasa con un token vencido? Leé la línea del paso 5 de EJ-N3.6 y decí qué parte del encabezado te lo dice.
  *Pista:* la parte 4 de [T-N3.3.2](#t-n3-3-2), «EJ-N3.6 … el token Bearer, medido»; qué dice el encabezado de un 401, en la pregunta del desafío de [T-N3.3.1, parte 2](#t-n3-3-1).
- Leyendo un panel ajeno: ¿su cliente HTTP guarda cookies? Si las guarda, ¿en el pedido de quién puede terminar la cookie de otra persona?
  *Pista:* en la parte 4 de [T-N3.3.2](#t-n3-3-2), el `Program.cs` del panel (cómo se registra su cliente HTTP) y `ReenvioDeLaSesion.cs`; la parte 6 lo pone como par malo y bueno.
- Después de la salida, ¿qué credencial sigue valiendo y hasta cuándo? ¿Qué harías si hubiera que cortar una sesión robada?
  *Pista:* [T-N3.3.2, parte 2](#t-n3-3-2), «¿Qué pasa con una credencial copiada después de que la persona salió?»; lo medido, en la parte 4, paso 7.8.
- ¿Cuándo no aplica? El token Bearer no aplica al panel de los ejemplos: el navegador no debe guardar tokens y el panel ya tiene la cookie. Aplicaría si la API tuviera clientes que no son el panel ni las pruebas (otro sistema, la app de la guía 7), y cuándo no sirve un JWT lo dice su revocación: si hay que cortar una sesión ya, un token sin lista de revocación no se corta (`TAUTH`).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La credencial está escrita en el código y el ingreso compara con una constante (EJ-N3.8) | Las cuentas las guarda el sistema de identidad, con el hash de la clave ([T-N3.3.3](#t-n3-3-3)) |
| El panel llama a la API con una credencial propia | El panel reenvía la cookie de la persona: la API sabe quién es |
| El cliente HTTP del panel guarda cookies | `UseCookies = false`: cada pedido lleva sólo la cookie de quien lo originó |
| El directorio de claves va en el repositorio, o cada aplicación usa el suyo | El mismo directorio, fuera del repositorio, por configuración (`Sesion__DirectorioDeClaves`) |
| El navegador guarda un JWT en el almacenamiento local y lo manda | El navegador sólo tiene una cookie `HttpOnly` |
| «La salida cierra la sesión en todos lados» | La salida borra la cookie del navegador; una copia vale hasta vencer, salvo el sello de seguridad, que Identity comprueba cada 30 minutos por omisión, y sólo en la API (SIN VERIFICAR aquí) |
| La cookie que el panel copia de la API se da por segura detrás de HTTPS | La API la arma en un pedido HTTP y sale sin `Secure`; el panel se lo suma cuando el navegador llegó por HTTPS, y se comprueba corriendo con HTTPS (paso 9; fila E4) |

**Antipatrones.** Copiar todas las cookies del navegador a la API (el reenvío copia sólo la de sesión); escribir la cookie desde el código de un componente interactivo; llamar a la API con el cliente «Api» desde el evento de un componente interactivo (paso 8); cargar la cookie con datos que la política no usa; fabricar un JWT propio para el panel «porque la API ya pide Bearer».

**Puntos clave.**
- La credencial reemplaza a la clave en cada pedido: cookie en el navegador, token en un programa.
- Para que dos aplicaciones lean la misma cookie: nombre, esquema, nombre de aplicación y anillo de claves.
- En los ejemplos, el panel reenvía la cookie de la persona a la API (una decisión de esta guía, con su ADR, [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)).
- Una credencial copiada vale hasta que vence: la salida no la revoca.

#### 7. Anexo

**El acuerdo de la cookie compartida.** Sin archivo propio: es lo que `Sesion.cs` y los dos `Program.cs` tienen que decir igual. Se comenta aquí.

| Campo | Valor en EJ-N3.9 | Pregunta que lo completa |
| --- | --- | --- |
| Nombre de la cookie | `.Tramos.Sesion` (`Sesion.Cookie`) | ¿Con qué nombre la busca cada aplicación en el pedido? |
| Esquema | `Identity.Application` | ¿Con qué esquema se cifra y se descifra? ¿Es el mismo en las dos? |
| Nombre de aplicación | `Tramos` (`Sesion.Aplicacion`) | ¿Qué nombre separa estas claves de las de otras aplicaciones? |
| Anillo de claves | `Sesion__DirectorioDeClaves`, fuera del repositorio | ¿Dónde están las claves, quién más las tiene y sobreviven a un reinicio? |
| `HttpOnly` | sí | ¿Puede leerla el JavaScript de la página? |
| `SameSite` | `Lax` | ¿En qué pedidos de otro sitio viaja (un enlace seguido con `GET`) y en cuáles no (un `POST`, un `fetch`)? |
| `Secure` | sí con el panel en HTTPS (lo suma el panel); no por HTTP | ¿La cookie que llega al navegador detrás de HTTPS lleva `Secure`? |
| Vencimiento | 8 horas, renovables | ¿Cuánto vale una copia robada? |
| Reenvío | `ReenvioDeLaSesion`, sólo esa cookie | ¿Qué viaja del panel a la API, y en nombre de quién? |

**Lista de verificación.**
- [ ] El nombre y la aplicación son constantes de `Contracts`, no textos repetidos.
- [ ] El esquema es el mismo en el panel y en la API.
- [ ] El directorio de claves sale de la configuración y no está en el repositorio.
- [ ] El cliente del panel no guarda cookies y reenvía sólo la de sesión.
- [ ] El documento OpenAPI declara la cookie como esquema, y el requisito sigue en cada operación.
- [ ] El texto no promete que la salida revoca la cookie.

**Fuentes.** [Microsoft Learn, *Share authentication cookies among ASP.NET apps*](https://learn.microsoft.com/en-us/aspnet/core/security/cookie-sharing?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [Microsoft Learn, *ASP.NET Core Blazor additional server-side security scenarios*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/additional-scenarios?view=aspnetcore-10.0) (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *IHttpContextAccessor/HttpContext in ASP.NET Core Blazor apps*](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/httpcontext?view=aspnetcore-10.0) (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *Configure JWT bearer authentication in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) (actualizada el 2026-12-04); [Microsoft Learn, *ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0) (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *Data Protection key management and lifetime in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/default-settings?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [Microsoft Learn, `CookieBuilder.SecurePolicy`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.cookiebuilder.securepolicy?view=aspnetcore-10.0) (consultada el 2026-12-09); [Microsoft Learn, *Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [MDN, *Set-Cookie*](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie) (consultada el 2026-12-09); `TAUTH`, [Lab-Documentos, en `19fa5b9`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md), L160-L166; [Lab-E2E.WebBlazor, en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d) (EJ-N3.8); `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/SALIDA.md`, `Ejemplos/01-Clean/EJ-N3.8-Credencial-Fija-De-Laboratorio/SALIDA.md` y `Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/SALIDA.md` (2026-12-09).

<a id="t-n3-3-3"></a>
### T-N3.3.3 Sistema de identidad de la plataforma

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.9 (AC, construido; ver la apertura); EJ-N3.8 (E, ver [T-N3.3.2](#t-n3-3-2)), como contraste

#### 1. Resumen ejecutivo

**Qué se aprende.** A dejar que el sistema de identidad de la plataforma guarde las cuentas y verifique las claves, sin escribir ese código; a ubicar sus piezas en las capas; a crear la primera cuenta sin poner una clave en el repositorio; y a escribir un ingreso que no le dice a nadie qué falló.

**Qué se necesita.** La cookie de [T-N3.3.2](#t-n3-3-2), el contexto de EF Core y sus migraciones ([U-N2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-3)).

Guardar claves es fácil de hacer mal: guardarlas como texto, compararlas a mano, decir «el usuario no existe» o no frenar a quien prueba mil claves. El Plan de Trabajo pide «usuarios del panel con el sistema de identidad de la plataforma», y en .NET ese sistema, para los ejemplos de esta guía, es ASP.NET Core Identity: guarda la cuenta y el hash de la clave, verifica la clave y emite la cookie. La sección muestra dónde vive cada pieza en Clean, cómo nace la primera cuenta y qué contesta el ingreso. Le sirve a quien construye el esqueleto, sobre todo en el perfil C.

#### 2. Definición

**¿Quién guarda los usuarios del panel y verifica su contraseña, sin que el proyecto escriba ese código?**

**Respuesta: el sistema de identidad de la plataforma; en los ejemplos de esta guía, ASP.NET Core Identity.**

Microsoft lo describe así: ASP.NET Core Identity «Is an API that supports user interface (UI) login functionality» y «Manages users, passwords, profile data, roles, claims, tokens, email confirmation, and more» ([Microsoft Learn, *Introduction to Identity on ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0), actualizada el 2026-12-04). El Plan de Trabajo lo pide sin nombrarlo: «usuarios del panel con el sistema de identidad de la plataforma y autorización en el servidor», con su referencia [8], «Microsoft Learn, autenticación y autorización en Blazor»; esa página dice de las aplicaciones Blazor del lado del servidor: «Authentication uses the same ASP.NET Core Identity authentication as Razor Pages and MVC apps» ([*ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0)). **Que el sistema que pide el Plan sea ASP.NET Core Identity queda SIN VERIFICAR** como requisito: el Plan no lo nombra. Es criterio de este material, con esa fuente. **Qué no es:** una tabla de usuarios que el proyecto escribe, ni la credencial fija de EJ-N3.8. Tampoco es la base de datos: la base guarda las cuentas, pero qué se guarda, cómo se calcula el hash y cómo se compara la clave lo decide Identity. Tampoco es la plataforma de identidad de Microsoft en la nube: «ASP.NET Core Identity isn't related to the Microsoft identity platform» (*Introduction to Identity on ASP.NET Core*).

**¿Qué guarda la base de una cuenta, si no debe guardar la clave?**

**Respuesta: el nombre de la cuenta y un hash de la clave, un valor del que no se puede volver a la clave, más los datos del bloqueo por intentos; Identity calcula el hash al crear la cuenta y lo compara al ingresar.**

En EJ-N3.9, las tablas son las de Identity, en el esquema `identidad` de la misma base, con su propio historial de migraciones: la tabla `AspNetUsers` tiene la columna `PasswordHash` (`Persistence/Cuentas/Migrations/…_Cuentas.cs`) y ninguna columna con la clave. Resuelve que una copia de la base no entregue las claves. Cómo calcula Identity el hash (el algoritmo y sus iteraciones) no se verificó en una fuente abierta: SIN VERIFICAR. **Qué no es:** cifrar la clave. Lo cifrado se descifra con la clave del cifrado; el hash sólo se compara.

**¿Cómo entra la primera persona, si todavía no hay ninguna cuenta?**

**Respuesta: por el primer arranque: si no hay cuentas y la configuración trae un administrador inicial, la API lo crea con ese usuario y esa clave, y después ya no crea otro.**

Es como entra la administración en el caso: «administración, por el primer arranque que crea el administrador» (`01-Marco-De-Referencia/Marco-De-Referencia.md` §4), y el administrador (nivel 4) «se crea en el primer arranque, por datos iniciales» (`Caso-De-Estudio.md` §6). La clave sale de la configuración (`AdministradorInicial__Clave`), nunca del repositorio, y tiene que cumplir la política de claves de Identity: si no la cumple, la API no arranca con una cuenta débil (lo midió la prueba del paso 5). **Qué no es:** un usuario «admin» con clave «admin» en el código. Eso es EJ-N3.8, y quien lee el repositorio ingresa. Tampoco es el alta de cuentas: las demás las crea quien administra, y esa pantalla no está en el compromiso.

**¿Qué le contesta el ingreso a quien se equivocó?**

**Respuesta: lo mismo siempre: 401 y «Usuario o clave incorrectos.», sin decir si el usuario existe, y sin cookie.**

Resuelve que el ingreso no sirva para averiguar qué cuentas existen. EJ-N3.9 lo prueba con una clave equivocada para `operador` y con un usuario que no existe: los dos dan el mismo 401 y el mismo texto (paso 5). El bloqueo por intentos está pedido (`lockoutOnFailure: true`); por omisión, Identity bloquea tras cinco intentos fallidos durante cinco minutos (`MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5)`, en el ejemplo de configuración de *Introduction to Identity on ASP.NET Core*, que dice que configura «Identity with default option values»). En EJ-N3.9 no se probó el bloqueo: SIN VERIFICAR. **Qué no es:** un mensaje amable que guía («el usuario no existe; ¿quisiste decir…?»). En el ingreso, guiar es informar a quien ataca.

**¿En qué capa vive cada pieza del sistema de identidad?**

**Respuesta: las cuentas y su almacén en Infrastructure; Identity, la cookie y el ingreso en la WebAPI; en el panel, sólo la lectura de la cookie; el dominio no sabe nada de cuentas.**

Resuelve que la identidad sea un detalle técnico, como la base: `CuentasDbContext` y `AddAlmacenDeCuentas` en Infrastructure; `AddIdentityCore`, `AddSignInManager` y `CuentasController` en la WebAPI, que es quien arranca la aplicación ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)); `Contracts` lleva sólo lo que comparten panel y API (el pedido de ingreso, la respuesta de la sesión, el nombre de la cookie). El panel sigue referenciando sólo `Contracts`. **Qué no es:** una entidad `Usuario` del dominio. La persona aparece en el dominio cuando hace falta registrar quién hizo algo, y aparece como un nombre de cuenta ([U-N3.6](#u-n3-6)). Una advertencia de la fuente, para no exagerar el alcance: «ASP.NET Core Identity adds user interface (UI) login functionality to ASP.NET Core web apps. To secure web APIs and SPAs, consider one of the following» (Microsoft Entra ID, OpenIddict, Duende IdentityServer y otras; *Introduction to Identity on ASP.NET Core*). En los ejemplos, la API no tiene otros clientes que el panel y las pruebas, y el ingreso es el del panel; si la API se abriera a otros sistemas, el mapa de [U-N3.7](#u-n3-7) dice qué se suma. Criterio de esta guía.

```mermaid
flowchart TB
  subgraph Panel["Panel (sólo Contracts)"]
    PI["/ingreso y /cuenta/ingreso"]
    PC["la cookie: AddCookie"]
  end
  subgraph WebAPI
    CC["CuentasController<br/>ingreso, sesión, salida"]
    ID["AddIdentityCore + AddSignInManager"]
    PA["PrimerAdministrador"]
  end
  subgraph Infrastructure
    CD["CuentasDbContext<br/>esquema identidad"]
    AL["AddAlmacenDeCuentas"]
  end
  subgraph Contracts
    IR["IngresoRequest · SesionResponse · Sesion"]
  end
  D["Domain: no sabe de cuentas"]
  PI -- "usuario y clave, una vez" --> CC
  CC --> ID --> AL --> CD
  PA --> ID
  Panel --> Contracts
  WebAPI --> Contracts
```

Términos de apoyo: sistema de identidad, cuenta, hash de la clave, política de claves, bloqueo por intentos, primer arranque, administrador inicial.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La persona de carga y la de consulta ingresan con su cuenta; sin cuenta, no hay alta ni consulta | C2: el ingreso es una página del panel web; C1: igual con B y con C |
| E2 | Lo mismo para el bacheo | Igual que en E1 |
| E3 | La cuenta del técnico QGIS no pasa por este sistema: es una cuenta de la base, con su propio permiso (Plan de Trabajo de la PPS, «Cuentas»; la guía 1, N2) | — |
| E4 | Al levantar desde cero, la base no tiene cuentas: la primera la crea el primer arranque con la configuración del entorno, sin pasos a mano | C3: vale en el compromiso |
| E5 | No aplica aquí: la sesión de la app de teléfono es de la guía 7 | C2 (captura MAUI) |
| E6 | No aplica: la extensión no se construye en el compromiso | — |
| E7 | La historia que pide quién ve qué (HC-7) da por hecho que cada persona tiene su cuenta: la cuenta es la condición de los criterios del 403 | C1: con B, sale de la tarea; con C, de la spec |

#### 4. Ejemplos concretos

**EJ-N3.9 (AC, construido; ver la apertura).** Esta sección usa las cuentas, su registro, el ingreso de la API, el primer administrador y la página de ingreso del panel. Precondiciones: las de la apertura, con la base y las dos migraciones. Resultado esperado: el primer arranque crea `admin` y lo registra; una clave que no cumple la política no crea la cuenta; un ingreso equivocado da 401 sin cookie y sin decir qué falló; el ingreso correcto da la cookie. Dónde: `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/`, `SALIDA.md` (pasos 2, 5, 7.3, 7.4 y 7.9), en la revisión `aa7a889`.

**El paquete.** En el proyecto de Infrastructure (la versión, en `Directory.Packages.props`):

```xml
  <!--
    Las cuentas del panel: ASP.NET Core Identity guarda usuarios y claves (su hash) con EF Core, en el mismo proveedor.
  -->
  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" />
  </ItemGroup>
```

**`src/EJ-N3.9.Tramos.Infrastructure/Persistence/Cuentas/CuentasDbContext.cs`**, completo:

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Tramos.Infrastructure.Persistence.Cuentas;

/// <summary>
/// Las cuentas del panel: el usuario, el hash de su clave (nunca la clave) y su bloqueo por intentos fallidos. Las tablas
/// y el código que las usa son los de ASP.NET Core Identity: el proyecto no escribe ni el hash ni la comparación.
/// Van en la misma base que el caso, pero en su propio esquema («identidad») y con su propia tabla de migraciones,
/// para que no se mezclen con las tablas del dominio.
/// </summary>
public sealed class CuentasDbContext(DbContextOptions<CuentasDbContext> opciones) : IdentityDbContext<IdentityUser>(opciones)
{
    public const string Esquema = "identidad";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // las tablas de Identity: AspNetUsers, AspNetRoles y las que las unen
        modelBuilder.HasDefaultSchema(Esquema);
    }
}
```

**`src/EJ-N3.9.Tramos.Infrastructure/DependencyInjection.cs`**, completo. Se suman el contexto de cuentas, con su historial de migraciones en su esquema, y `AddAlmacenDeCuentas`:

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Application;
using Tramos.Application.Lectura;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Cuentas;
using Tramos.Infrastructure.Persistence.Repositories;

namespace Tramos.Infrastructure;

/// <summary>
/// Lo que Infrastructure le aporta al contenedor de dependencias: el contexto, con su base, y los adaptadores
/// de los puertos. Quien arranca la aplicación (Program.cs) llama a AddInfrastructure y no sabe nada más.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? cadenaDeConexion)
    {
        // El proveedor. Es la única línea que nombra el motor: el laboratorio decía UseSqlite; el motor del
        // organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
        // Las opciones se arman la primera vez que alguien pide el contexto: sin cadena, el error sale ahí.
        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion)));

        // Las cuentas del panel, en la misma base y en su esquema. Su historial de migraciones va aparte, en
        // identidad.__EFMigrationsHistory: las migraciones del caso y las de las cuentas no se pisan.
        services.AddDbContext<CuentasDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CuentasDbContext.Esquema)));

        // Un contexto por ámbito (por pedido), y los adaptadores con el mismo ciclo de vida.
        services.AddScoped<ITramoRepository, TramoRepository>();
        services.AddScoped<IConsultaDeRutas, ConsultaDeRutas>();
        services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        services.AddScoped<IConsultaDeTramos, ConsultaDeTramos>();

        return services;
    }

    /// <summary>
    /// Dónde guarda Identity las cuentas: en CuentasDbContext, con EF Core. Quien arranca la aplicación registra
    /// Identity (AddIdentityCore) y le dice, con esta línea, dónde están las cuentas, sin nombrar el contexto.
    /// </summary>
    public static IdentityBuilder AddAlmacenDeCuentas(this IdentityBuilder identidad) =>
        identidad.AddEntityFrameworkStores<CuentasDbContext>();

    private static string Cadena(string? cadenaDeConexion) =>
        cadenaDeConexion ?? throw new InvalidOperationException(
            "Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).");
}
```

**La migración de las cuentas** se genera con la herramienta de EF Core ([U-N2.8](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-8)), nombrando el contexto, porque ahora hay dos (la orden, como la registró `SALIDA.md`, «Qué se corrió»):

```bash
dotnet ef migrations add Cuentas --context CuentasDbContext \
  --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI \
  --output-dir Persistence/Cuentas/Migrations
```

El archivo de la migración lo genera la herramienta: no se copia aquí (está en la carpeta). Que no quede nada sin migrar en ninguno de los dos contextos (paso 2):

```text
### 2. Ningún cambio del modelo sin migrar, en los dos contextos
$ dotnet ef migrations has-pending-model-changes --context TramosDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
$ dotnet ef migrations has-pending-model-changes --context CuentasDbContext --project src/EJ-N3.9.Tramos.Infrastructure --startup-project src/EJ-N3.9.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
```

**`src/EJ-N3.9.Tramos.Contracts/Cuentas/IngresoRequest.cs`** y **`SesionResponse.cs`**, completos:

```csharp
namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Lo que el panel manda para ingresar: el usuario y la clave que escribió la persona. Viaja una sola vez, en el
/// ingreso; después viaja la cookie.
/// </summary>
public record IngresoRequest(string Usuario, string Clave);
```

```csharp
namespace Tramos.Contracts.Cuentas;

/// <summary>Quién es, para la API, el que llama: el nombre de usuario que trae la cookie.</summary>
public record SesionResponse(string Usuario);
```

**`src/EJ-N3.9.Tramos.WebAPI/Controllers/CuentasController.cs`**, completo:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El ingreso y la sesión. La API es la única que conoce las cuentas: verifica la clave con Identity y, si es la
/// correcta, emite la cookie de sesión. El panel no ve la base de cuentas: pide el ingreso aquí, por loopback.
/// </summary>
[ApiController]
[Route("api/cuentas")]
public class CuentasController : ControllerBase
{
    private readonly SignInManager<IdentityUser> _ingreso;

    public CuentasController(SignInManager<IdentityUser> ingreso) => _ingreso = ingreso;

    /// <summary>
    /// POST /api/cuentas/ingreso: público a propósito (quien ingresa todavía no tiene sesión). Con la clave correcta,
    /// 204 y la cookie en Set-Cookie. Con cualquier otra cosa, 401 y el mismo mensaje: no se dice si falló el usuario,
    /// la clave o si la cuenta quedó bloqueada por intentos.
    /// </summary>
    [HttpPost("ingreso")]
    [AllowAnonymous]
    public async Task<IActionResult> Ingreso(IngresoRequest pedido)
    {
        var resultado = await _ingreso.PasswordSignInAsync(pedido.Usuario, pedido.Clave,
            isPersistent: false, lockoutOnFailure: true);

        return resultado.Succeeded
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Usuario o clave incorrectos.");
    }

    /// <summary>GET /api/cuentas/sesion: quién es, para la API, el que llama. Sin cookie válida, 401.</summary>
    [HttpGet("sesion")]
    public ActionResult<SesionResponse> Actual() => new SesionResponse(User.Identity!.Name!);

    /// <summary>POST /api/cuentas/salida: la API le pide al navegador que borre la cookie (Set-Cookie vencida).</summary>
    [HttpPost("salida")]
    public async Task<IActionResult> Salida()
    {
        await _ingreso.SignOutAsync();
        return NoContent();
    }
}
```

**`src/EJ-N3.9.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs`**, completo:

```csharp
using Microsoft.AspNetCore.Identity;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// El primer arranque: si no hay ninguna cuenta y la configuración trae «AdministradorInicial», crea esa cuenta.
/// El usuario y la clave salen de la configuración (en desarrollo, de las variables de entorno
/// AdministradorInicial__Usuario y AdministradorInicial__Clave), nunca del repositorio. Si ya hay cuentas, no hace
/// nada: la clave inicial deja de servir para crear otra. Las demás cuentas las crea quien administra.
/// </summary>
public static class PrimerAdministrador
{
    /// <summary>Devuelve true si creó la cuenta.</summary>
    public static async Task<bool> CrearSiFaltaAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        var usuario = configuracion["AdministradorInicial:Usuario"];
        var clave = configuracion["AdministradorInicial:Clave"];
        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            return false;   // nada que crear: no se pidió

        await using var ambito = servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var registro = ambito.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Tramos.Cuentas");

        if (cuentas.Users.Any())
        {
            registro.LogInformation("Ya hay cuentas: no se crea el administrador inicial.");
            return false;
        }

        // Identity guarda el hash de la clave, no la clave, y rechaza la que no cumple su política (largo, dígito,
        // mayúscula, minúscula y un signo, por omisión).
        var resultado = await cuentas.CreateAsync(new IdentityUser(usuario), clave);
        if (!resultado.Succeeded)
            throw new InvalidOperationException("No se pudo crear el administrador inicial: "
                + string.Join(" ", resultado.Errors.Select(e => e.Description)));

        registro.LogInformation("Se creó la primera cuenta, «{Usuario}».", usuario);
        return true;
    }
}
```

**`tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/PrimerAdministradorTests.cs`**, completo:

```csharp
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El primer arranque crea la primera cuenta, sólo si no hay ninguna. La clave sale de la configuración; aquí se
/// inventa en cada corrida.
/// </summary>
[Category("Base")]
[TestFixture]
public class PrimerAdministradorTests : ApiConBase
{
    private static readonly string ClaveInicial = $"Inicial-1{Guid.NewGuid():N}";

    private static IConfiguration Configuracion(string? usuario, string? clave) =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AdministradorInicial:Usuario"] = usuario,
            ["AdministradorInicial:Clave"] = clave,
        }).Build();

    private async Task<string[]> CuentasAsync()
    {
        await using var ambito = Servicios.CreateAsyncScope();
        return ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>().Users
            .Select(u => u.UserName!).OrderBy(n => n).ToArray();
    }

    private async Task BorrarLasCuentasAsync()
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var cuenta in cuentas.Users.ToList())
            await cuentas.DeleteAsync(cuenta);
    }

    [Test]
    public async Task Sin_cuentas_crea_la_primera_y_despues_ya_no()
    {
        await BorrarLasCuentasAsync();
        var configuracion = Configuracion("admin", ClaveInicial);

        var primera = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, configuracion);
        var segunda = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, configuracion);

        Assert.That(primera, Is.True);
        Assert.That(segunda, Is.False);
        Assert.That(await CuentasAsync(), Is.EqualTo(new[] { "admin" }));

        using var cliente = ClienteSinSesion();
        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest("admin", ClaveInicial));
        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "la cuenta creada ingresa");
    }

    [Test]
    public async Task Con_cuentas_no_crea_otra()
    {
        var creada = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion("admin", ClaveInicial));

        Assert.That(creada, Is.False);
        Assert.That(await CuentasAsync(), Is.EqualTo(new[] { Operador }));
    }

    [Test]
    public async Task Sin_configuracion_no_hace_nada()
    {
        await BorrarLasCuentasAsync();

        var creada = await PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion(null, null));

        Assert.That(creada, Is.False);
        Assert.That(await CuentasAsync(), Is.Empty);
    }

    [Test]
    public async Task Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta()
    {
        await BorrarLasCuentasAsync();

        var error = Assert.ThrowsAsync<InvalidOperationException>(() =>
            PrimerAdministrador.CrearSiFaltaAsync(Servicios, Configuracion("admin", "admin")));
        TestContext.Out.WriteLine(error!.Message);

        Assert.That(await CuentasAsync(), Is.Empty);
    }
}
```

**La página de ingreso del panel**, `Components/Pages/Ingreso.razor` y su marco `Components/Layout/IngresoLayout.razor`, completos. La página se dibuja en el servidor, sin circuito, y su formulario va por `POST` al endpoint de [T-N3.3.2](#t-n3-3-2), con su token antifalsificación:

```razor
@page "/ingreso"
@using Microsoft.AspNetCore.Authorization
@attribute [AllowAnonymous]
@layout IngresoLayout

@* Sin @rendermode: se dibuja en el servidor y no abre circuito. El formulario viaja por POST a un endpoint, porque la
   cookie se escribe en la respuesta HTTP. Lleva su token antifalsificación, y data-enhance="false" deja que el
   navegador haga el envío completo. *@

<PageTitle>Ingresar · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <span class="crumb__here" aria-current="page">Ingresar</span>
</nav>

<div class="head">
    <div>
        <h1>Ingresar <em>al panel</em></h1>
        <p>Con el usuario y la clave que te dio quien administra el panel.</p>
    </div>
</div>

@if (Estado == "rechazado")
{
    @* Un solo mensaje para todo rechazo: no dice si falló el usuario o la clave. *@
    <p class="msg-state" role="alert">Usuario o clave incorrectos.</p>
}
else if (Estado == "salida")
{
    <p class="msg-state">Cerraste la sesión.</p>
}

<form method="post" action="cuenta/ingreso" data-enhance="false" class="form-ingreso">
    <AntiforgeryToken />
    <input type="hidden" name="returnUrl" value="@ReturnUrl" />

    <label class="field__label" for="usuario">Usuario</label>
    <input class="form-ingreso__campo" id="usuario" name="usuario" type="text" autocomplete="username" required />

    <label class="field__label" for="clave">Clave</label>
    <input class="form-ingreso__campo" id="clave" name="clave" type="password" autocomplete="current-password" required />

    <button type="submit" class="btn btn--primario">Ingresar</button>
</form>

@code {
    /// <summary>Cómo terminó el intento anterior: «rechazado» o «salida».</summary>
    [SupplyParameterFromQuery(Name = "estado")]
    public string? Estado { get; set; }

    /// <summary>La página que la persona pidió antes de que el panel la mandara a ingresar.</summary>
    [SupplyParameterFromQuery(Name = "ReturnUrl")]
    public string? ReturnUrl { get; set; }
}
```

```razor
@* El marco de la página de ingreso: sin barra ni menú, porque todavía no hay a dónde ir. *@
@inherits LayoutComponentBase

<div class="shell">
    <main class="wrap">
        @Body
    </main>
</div>
```

Dos cambios chicos completan el panel: `Components/_Imports.razor` suma `@using Tramos.Contracts.Cuentas` y `@using Tramos.Panel.Cuentas`, y la hoja `wwwroot/css/panel.css` suma las clases del formulario de ingreso:

```diff
243a244,251
> 
> /* El formulario de ingreso: una columna angosta, con los campos uno debajo del otro. */
> .form-ingreso { display: grid; gap: 8px; max-width: 360px; }
> .form-ingreso__campo {
>     padding: 10px 12px; font: inherit; color: var(--ink);
>     background: var(--surface); border: 1px solid var(--line); border-radius: var(--radius-sm);
> }
> .form-ingreso .btn { margin-top: 12px; justify-self: start; }
```

**Lo medido.** La política de claves de Identity, en el primer arranque con una clave débil (paso 5, con el mensaje de Identity en inglés):

```text
No se pudo crear el administrador inicial: Passwords must be at least 6 characters. Passwords must have at least one non alphanumeric character. Passwords must have at least one digit ('0'-'9'). Passwords must have at least one uppercase ('A'-'Z').
```

El ingreso rechazado y el aceptado, desde el panel (pasos 7.3 y 7.4), y el registro del primer arranque (paso 7.9):

```text
### 7.3 La página de ingreso y un ingreso rechazado
$ curl -s -c sesion.txt http://localhost:5256/ingreso?ReturnUrl=%2F   (se guarda la cookie antifalsificación y se lee el token del formulario)
token del formulario: 155 caracteres
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=Otra-clave-1&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /ingreso?estado=rechazado&ReturnUrl=%2F
[rc=0]

### 7.4 El ingreso aceptado
$ curl -s -i -b sesion.txt -c sesion.txt -d "__RequestVerificationToken=<token>&usuario=admin&clave=<la del primer arranque>&returnUrl=/" http://localhost:5256/cuenta/ingreso
HTTP/1.1 302 Found
Location: /
Set-Cookie: .Tramos.Sesion=<tapado>; path=/; samesite=lax; httponly
[rc=0]
cookie de sesión guardada: 624 caracteres
```

```text
### 7.9 El registro de la API: el primer arranque
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin».
$ ls /tmp/claves
key-cbd29cc1-0d37-4969-9f0b-0dbb30baf63f.xml
2026-12-09T10:49:42+00:00
```

**EJ-N3.8, como contraste** ([T-N3.3.2](#t-n3-3-2)): el mismo ingreso, sin sistema de identidad. Lo que lo hace «malo» es exactamente lo que esta sección resuelve: no hay cuentas, no hay hash y la credencial está en el código.

#### 5. Preguntas guía

- ¿Qué tablas y qué columnas crea la migración `Cuentas`? Buscá dónde estaría la clave y explicá por qué no está.
  *Pista:* [T-N3.3.3, parte 2](#t-n3-3-3), «¿Qué guarda la base de una cuenta…?», y `CuentasDbContext.cs` en la parte 4. Las columnas no están en la guía: se leen en el archivo que genera la orden de la migración de la parte 4, en la carpeta de EJ-N3.9.
- ¿Cómo se crea el primer administrador en EJ-N3.9, y qué pasa si arrancás la API una segunda vez con otra clave inicial?
  *Pista:* [T-N3.3.3, parte 2](#t-n3-3-3), «¿Cómo entra la primera persona…?»; en la parte 4, `PrimerAdministrador.cs` y `PrimerAdministradorTests.cs`.
- ¿Qué diferencia hay entre este sistema y la credencial fija de laboratorio de EJ-N3.8? Respondé con lo que cada uno guarda y con lo que cada uno compara.
  *Pista:* «EJ-N3.8, como contraste», al final de la parte 4 de [T-N3.3.3](#t-n3-3-3), y el ejemplo entero en la parte 4 de [T-N3.3.2](#t-n3-3-2).
- Leyendo un ingreso ajeno: ¿el mensaje de error distingue usuario de clave? ¿Cuenta los intentos fallidos?
  *Pista:* [T-N3.3.3, parte 2](#t-n3-3-3), «¿Qué le contesta el ingreso a quien se equivocó?»; `CuentasController.cs` en la parte 4, y las filas «Bloqueo» y «Mensaje de rechazo» del anexo.
- ¿Cuándo no aplica? Para las cuentas que no ingresan al panel: el técnico QGIS entra a la base con su cuenta de base (Plan de Trabajo de la PPS; guía 1, N2), y la cuenta de la aplicación con que la API habla con la base tampoco es una cuenta de Identity.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una tabla `Usuarios` propia con la clave en texto, o un hash calculado a mano | Las tablas y el código de Identity: el proyecto no escribe ni el hash ni la comparación |
| La primera cuenta está en el código o en una migración con su clave | Sale de la configuración del entorno, sólo si no hay cuentas |
| «El usuario no existe» y «La clave es incorrecta» | Un solo mensaje y el mismo código para todo rechazo |
| Una entidad `Usuario` en Domain para poder ingresar | Las cuentas en Infrastructure; el dominio conoce sólo el nombre de quien hizo algo ([U-N3.6](#u-n3-6)) |
| Las tablas de cuentas mezcladas con las del caso y sus migraciones | Su propio esquema y su propio historial de migraciones |

**Antipatrones.** Desactivar la política de claves «para probar» y olvidarse; mandar la clave en cada pedido en lugar de usar la cookie; que el panel abra la base de cuentas para verificar la clave por su cuenta.

**Puntos clave.**
- Las cuentas y las claves las guarda el sistema de identidad: en los ejemplos, ASP.NET Core Identity (criterio del material; que sea lo que pide el Plan sigue SIN VERIFICAR).
- La base guarda el hash, no la clave.
- La primera cuenta sale de la configuración, en el primer arranque.
- El ingreso no dice qué falló.

#### 7. Anexo

**La ficha del sistema de identidad del proyecto.** Sin archivo propio: se completa aquí y va al ADR del proyecto si cambia alguna respuesta ([U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7)).

| Campo | En EJ-N3.9 | Pregunta que lo completa |
| --- | --- | --- |
| Sistema | ASP.NET Core Identity (`AddIdentityCore`) | ¿Qué sistema guarda las cuentas y con qué fuente se justifica? |
| Almacén | `CuentasDbContext`, esquema `identidad`, misma base | ¿Dónde viven las cuentas, y separadas de qué? |
| Qué se guarda | nombre de cuenta, hash de la clave, datos de bloqueo | ¿Hay alguna columna con la clave o con un dato que no hace falta? |
| Primera cuenta | `AdministradorInicial__Usuario` y `__Clave`, sólo si no hay cuentas | ¿Cómo entra la primera persona sin una clave en el repositorio? |
| Política de claves | la de Identity, por omisión | ¿Qué rechaza, y se probó? |
| Bloqueo | `lockoutOnFailure: true`; no probado | ¿Cuántos intentos, cuánto tiempo, y qué prueba lo mide? |
| Mensaje de rechazo | 401, «Usuario o clave incorrectos.» | ¿Distingue algo que no debería? |
| Quién ve la base de cuentas | sólo la API | ¿Algún otro proyecto la referencia? |

**Lista de verificación.**
- [ ] Ningún archivo del repositorio tiene una clave de una cuenta.
- [ ] La migración de cuentas no tiene columna con la clave.
- [ ] El primer arranque no crea una segunda cuenta.
- [ ] Una clave débil no crea la cuenta.
- [ ] Usuario inexistente y clave equivocada dan la misma respuesta.
- [ ] El panel referencia sólo `Contracts`.

**Fuentes.** [Microsoft Learn, *Introduction to Identity on ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [Microsoft Learn, *ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0) (actualizada el 2026-12-02); `01-Marco-De-Referencia/Marco-De-Referencia.md` §4 y `01-Marco-De-Referencia/Caso-De-Estudio.md` §6; `Ejemplos/01-Clean/EJ-N3.9-Ingreso-Panel/` y su `SALIDA.md` (2026-12-09).

<a id="u-n3-4"></a>
## U-N3.4 Autorización por niveles

Marca PPS: esencial (los niveles 1 y 2, «comprobados en el servidor») · complementario (las cuentas de técnico y de consulta en la base, que son de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)) · opcional (la autorización por recurso, [T-N3.4.4](#t-n3-4-4)) · niveles 3 y 4, sin marca PPS

**Qué es.** Al terminar [U-N3.3](#u-n3-3), la API del tramo sabe quién llama: sin cookie responde 401 y con la cookie del ingreso responde 200. Pero a cualquier persona identificada le deja hacer todo, y el caso de estudio pide otra cosa: quien consulta «ve todo y no modifica, ni por panel ni por API» (Plan de Trabajo de la PPS y `Caso-De-Estudio.md`, HC-7). Esta unidad convierte los niveles del organismo en reglas que el servidor comprueba en cada pedido, con la respuesta 403 («sé quién sos, y tu nivel no alcanza») y con una red para el endpoint que alguien se olvida de marcar. También muestra la pregunta que el nivel no responde, «¿este registro en particular?», y dice qué pasa si el panel no pasa por la API.

**Para quién.** El practicante de cualquier perfil, y sobre todo el del perfil C (acceso y trazabilidad), cuyo compromiso dice «Niveles 1 y 2 comprobados en el servidor». Toca el alta y la consulta del tramo (E1), que ahora dependen del nivel de la cuenta, y las del bacheo (E2), que usan las mismas políticas cuando se publique su endpoint. Los usuarios del caso son los del marco de referencia (`Marco-De-Referencia.md`, sección 4, «Actores»): consulta (nivel 1), carga (nivel 2) y el administrador del primer arranque (nivel 4). E1 a E7 son los escenarios del caso y C1 a C5 sus contextos, definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios), [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); C1, por ejemplo, es el método: tradicional o SDD.

**Qué deja.** Escribir la matriz nivel × operación de una API, convertir cada columna en una política del servidor y probar cada celda con su respuesta: 200 (o 201) donde el nivel alcanza, y un 403 en cada fila que escribe. Se comprueba con la evaluación que pide el temario para esta unidad, la matriz con su 200 y su 403, y con el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero»: aquí, los criterios 1 y 4 de HC-7 y el 2 en la parte del tramo (la del bacheo, cuando se publique su endpoint), con las pruebas de la matriz de EJ-N3.11 en verde y el recorrido del paso 10 de su `SALIDA.md` repetido ante otra persona. El criterio 3 de HC-7 (el nivel 1 recibe en el panel la misma negativa) no se mide en este capítulo: el panel de esta cadena todavía no tiene alta, y lo prueba EJ-N4.12, en [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5).

**Qué hay que saber antes.**
- [U-N3.3](#u-n3-3) (guía 1, la autenticación): la cookie de sesión, `ClaimsPrincipal`, el 401 y los dos eventos de la cookie que cambian la redirección por un código. Aquí se usa el otro evento, el del 403.
- [U-N3.1](#u-n3-1) (guía 1, la API del tramo): el controlador y el 422 del caso de uso.
- [U-N3.2](#u-n3-2) (guía 1, el contrato): la red que pide sesión en todo lo no marcado y los *transformers* del documento OpenAPI; aquí la red recibe su nombre de .NET y el documento suma el 403.
- [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, `Program.cs` y el pipeline): las dos mitades de `Program.cs` y el orden de las piezas del pipeline. El tercer caso de EJ-N1.22 se estudia aquí, en [T-N3.4.1](#t-n3-4-1).
- La matriz nivel × operación se da hecha en `Caso-De-Estudio.md` §6: esta unidad enseña a leerla, a escribirla y a convertirla en políticas. Las historias (HC-2, HC-5, HC-7) se dan hechas en `Caso-De-Estudio.md` §3; se aprenden a escribir en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base: EJ-N3.11 (AC, construido).** Atraviesa [T-N3.4.1](#t-n3-4-1) a [T-N3.4.3](#t-n3-4-3); cada una lo nombra y usa una parte.
- **Qué demuestra:** cómo la matriz del caso se vuelve algo que el servidor comprueba. Cada cuenta tiene un nivel, guardado como rol del sistema de identidad, y el rol viaja en la cookie. La API define dos políticas, una por columna de la matriz: `Lectura` (niveles 1, 2 y 4) y `AltaYModificacion` (niveles 2 y 4). Una cuenta de nivel 1 lee (200) y, si intenta un alta, recibe 403; una de nivel 2 da de alta (201); sin cookie, 401. La política de respaldo hace que un endpoint que nadie marcó pida sesión igual.
- **Precondiciones:** la carpeta de EJ-N3.9 ([U-N3.3](#u-n3-3)), de la que es copia; el SDK de .NET 10 (`mcr.microsoft.com/dotnet/sdk:10.0.403`) y, para las pruebas con base y el recorrido de punta a punta, `postgis/postgis:18-3.7` (su digest no se midió en esta corrida: SIN VERIFICAR). Las cuentas de las pruebas y sus claves se inventan en cada corrida: ILUSTRATIVAS.
- **Qué suma a EJ-N3.9:** los niveles y las dos políticas (`Niveles.cs`, en `Contracts`); los roles en Identity, la política de respaldo y las dos políticas (`Program.cs`); las marcas en el controlador; la creación de los roles y de una cuenta con su nivel; el nivel 4 en el primer arranque; dos cuentas de ejemplo sólo en desarrollo; el 403 en el documento OpenAPI; las pruebas de la matriz y del seguro por defecto.
- **Paquetes y migraciones:** ninguno nuevo. Los roles, las políticas e `IAuthorizationService` vienen con el framework y con `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.12, que ya estaba; las tablas de roles (`AspNetRoles`, `AspNetUserRoles`) ya venían en la migración `Cuentas` de EJ-N3.9, y el paso 2 de su `SALIDA.md` comprueba que no hay cambios sin migrar.
- **Resultado esperado, medido:** 126 pruebas en verde sin base (y 65 ignoradas, las de base) y 191 con base; tres fallas provocadas en rojo (el alta sin su política de nivel, sin política de respaldo, y la autorización antes que la autenticación); el recorrido con `curl` con una cuenta de cada nivel.
- **Dónde:** `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09), en la revisión `aa7a889`.

**Temas.** [T-N3.4.1 `[Authorize]`, roles y políticas](#t-n3-4-1) · [T-N3.4.2 Seguro por defecto](#t-n3-4-2) · [T-N3.4.3 Niveles como políticas](#t-n3-4-3) · [T-N3.4.4 Autorización por recurso](#t-n3-4-4) · [T-N3.4.5 La misma política en el panel](#t-n3-4-5)

<a id="t-n3-4-1"></a>
### T-N3.4.1 `[Authorize]`, roles y políticas

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.11 (AC, construido; ver la apertura); EJ-N1.22, su tercer caso (AC, con `SALIDA.md`; viene de [T-N1.10.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-7)); EJ-N3.10 (Ext pendiente: existe en el laboratorio, todavía sin publicar)

#### 1. Resumen ejecutivo

**Qué se aprende.** A declarar qué tiene que cumplir quien llama para que una operación se ejecute, con una política con nombre y un atributo sobre el controlador o la acción, y a distinguir ese rechazo (403) del rechazo por no estar identificado (401) y del rechazo por un dato inválido (422).

**Qué se necesita.** La API con ingreso de [U-N3.3](#u-n3-3) (EJ-N3.9) y la matriz del caso (`Caso-De-Estudio.md` §6).

Después de [U-N3.3](#u-n3-3), el servidor sabe quién llama. La pregunta siguiente es otra: con esa identidad, ¿se puede hacer esto? ASP.NET Core la responde con políticas: conjuntos de requisitos con nombre que el framework evalúa antes de ejecutar la acción. El controlador no pregunta nada; lleva una marca, `[Authorize(Policy = "…")]`, y el middleware de autorización decide. Esta sección arma esas piezas sobre el tramo, muestra que una acción con dos marcas tiene que cumplir las dos y que la autorización corre antes que la validación, y mide qué pasa si las dos piezas del pipeline se escriben al revés.

#### 2. Definición

**¿Qué decide, después de saber quién llama, si esa persona puede ejecutar esta operación?**

**Respuesta: la autorización, que en ASP.NET Core se escribe como una política: un conjunto de requisitos con nombre que el framework evalúa.**

Resuelve que la regla de quién puede qué viva en un solo lugar y no repartida en `if` dentro de cada acción. Microsoft define la política como «a set of one or more authorization requirements that the framework evaluates to decide whether a user is allowed to access a resource», y «If an authorization policy contains multiple authorization requirements, all of the requirements must pass in order for the policy evaluation to succeed» ([*Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0), actualizada el 2026-12-08). Un requisito (*requirement*) es una condición; el manejador (*handler*) es el código que la comprueba. **Qué no es:** autenticación. La autenticación arma la identidad ([T-N3.3.1](#t-n3-3-1)); la autorización la usa. Si falta la identidad, la respuesta es 401; si la identidad está y no alcanza, 403. **Tampoco es validación de negocio:** que una ruta no exista o un código no respete el diccionario es una regla del caso y se responde 422, aunque quien llama tenga todos los permisos. El laboratorio de Lab-Documentos lo dice así: «su incumplimiento produce `409` o `422`, no `403`» (Lab-Documentos, *Autenticación y autorización*, L46; en adelante, `TAUTH`).

**¿Cómo le dice el código a una operación qué tiene que cumplir quien la llama, sin escribir la comprobación adentro?**

**Respuesta: con el atributo `[Authorize]`, sin nombre o con el de una política: `[Authorize(Policy = "Lectura")]`.**

Una política con nombre se aplica «with `[Authorize(Policy = "...")]` (Razor components, pages, and controllers) or `RequireAuthorization(...)` (endpoints)» (*Policy-based authorization*). Puesto sobre la clase, vale para todas sus acciones; puesto también sobre una acción, se suma: con varias marcas, «All requirements in the combined policy must succeed» (*Policy-based authorization*, tabla «Default and fallback policies»). **Qué no es:** una comprobación que la acción hace por su cuenta. El atributo se evalúa antes de la acción: «Attribute evaluation occurs before data binding and before execution of any method that loads a resource» ([*Resource-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0), actualizada el 2026-12-08); por eso no puede mirar datos que todavía no se cargaron (eso es [T-N3.4.4](#t-n3-4-4)). **Tampoco es ocultar el botón** en la pantalla, que no protege nada ([T-N3.4.3](#t-n3-4-3)). `[Authorize]` sin nombre usa otra política, la «por defecto» (*default policy*), que de fábrica «requires an authenticated user» (*Policy-based authorization*).

**¿Cómo se agrupan las personas que pueden lo mismo, con una etiqueta que la cuenta lleva en su identidad, para no nombrarlas una por una?**

**Respuesta: con roles: una etiqueta que la cuenta tiene y que viaja en su identidad; una política puede pedir uno de varios roles con `RequireRole`.**

Resuelve escribir «pueden los de carga y los administradores» en lugar de una lista de usuarios. Con el sistema de identidad de la plataforma, los roles se activan con `AddRoles`: «AddRoles must be called to add Role services when setting up the app's identity system» ([*Role-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0), actualizada el 2026-12-04). Varios roles en un mismo `RequireRole` se combinan con «o»: «users are authorized if they belong to the `Admin` *or* `SuperUser` roles» (*Role-based authorization*). **Qué no es:** la política. El rol es un dato de la cuenta; la política es la regla que lo lee. En EJ-N3.11 cada nivel del caso se guarda como un rol, y las operaciones no piden roles: piden políticas (`Lectura`, `AltaYModificacion`), que dicen qué roles las cumplen. Así, si mañana se agrega un nivel, cambia una línea de la política y ningún controlador.

**Si venís de Spring.** En Spring Security, `@PreAuthorize("hasRole('ADMIN')")` sobre un método cumple un papel parecido al de `[Authorize(Policy = …)]`: el método «is only invoked if the `Authentication` has the `ROLE_ADMIN` authority» ([Spring Security 7.2.0, *Method Security*](https://docs.spring.io/spring-security/reference/servlet/authorization/method-security.html)). La diferencia que importa aquí: en ASP.NET Core la política tiene nombre propio y se define una vez en `Program.cs`, y el atributo sólo la nombra.

```mermaid
flowchart LR
  P[Pedido con cookie] --> AN["UseAuthentication<br/>arma User con su rol"]
  AN --> AZ["UseAuthorization<br/>evalúa la política de la acción"]
  AZ -->|sin identidad| R401[401]
  AZ -->|identidad sin el rol| R403[403]
  AZ -->|cumple| A[Acción del controlador]
  A -->|regla del caso| R422[422]
  A -->|bien| R201[201 o 200]
```

El orden de la figura es el del pipeline: si se escribe al revés, la autorización mira una identidad que todavía no existe. No hace falta creerlo: la parte 4 lo mide dos veces, con el tercer caso de EJ-N1.22 (todo lo marcado responde 401) y con el paso 8 de EJ-N3.11 (el nivel 1 deja de recibir 403). La página de roles de Microsoft da el mismo orden para otro tipo de aplicación, y con su condición: «In Blazor Server apps, call UseAuthorization in the `Program` file after the line that calls UseAuthentication (if present)» (*Role-based authorization*); la misma página aclara que en una Blazor Web App de .NET 8 o posterior llamar a `UseAuthorization` no es obligatorio. La API del tramo no es ninguna de las dos: es una API con controladores que llama a las dos piezas, y el orden lo sostienen las dos fallas medidas. El artefacto que deja esta sección, una operación marcada con su política, es el que usa la pregunta siguiente: ¿qué pasa con el endpoint que nadie marcó? ([T-N3.4.2](#t-n3-4-2)).

Términos de apoyo: autorización, política, requisito, manejador, rol, política por defecto.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta del tramo pide `Lectura`; el alta pide además `AltaYModificacion`: el nivel 1 consulta y no da de alta | C3: en el compromiso, sólo los niveles 1 y 2 tienen filas en la matriz |
| E2 | El alta del bacheo pide la misma política que el alta del tramo (fila «Dar de alta un bacheo», `Caso-De-Estudio.md` §6) | Su endpoint no está en esta cadena todavía: la fila se prueba cuando se publique |
| E3 | No aplica: el técnico corrige la geometría desde QGIS, contra la base y no por la API; la matriz no lo cubre (`Caso-De-Estudio.md` §6) | Sus permisos son los de su cuenta de base ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)) |
| E4 | En otra computadora, las políticas viajan en el código: no hay nada que configurar a mano | El primer arranque crea el administrador con su nivel ([T-N3.4.3](#t-n3-4-3)) |
| E5, E6 | No aplica: E5 es de la guía 7 y E6 sólo aparece en el ejemplo opcional de [T-N3.4.4](#t-n3-4-4) | — |
| E7 | La matriz se escribe antes que el código, como documento ([T-N3.4.3](#t-n3-4-3)) | — |

En C1 no cambia el mecanismo. Con B, cada fila de la matriz es un criterio de aceptación de la historia; con C, la matriz entra en la especificación como requisito y la verificación la recorre ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N3.11 (AC, construido; ver la apertura).** Esta sección usa los niveles, el `Program.cs` de la API, el controlador y las pruebas de la matriz. Precondiciones: las de la apertura. Resultado esperado: consultar, 200 con nivel 1 y con nivel 2 y 401 sin identificar; dar de alta, 403 con nivel 1, 201 con nivel 2 y 401 sin identificar, y sólo el 201 escribe; con un cuerpo inválido, el nivel 1 recibe 403 y el nivel 2, su 422 o su 400. Dónde: `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/`, `SALIDA.md` (pasos 5, 6 y 8), en la revisión `aa7a889`.

**`src/EJ-N3.11.Tramos.Contracts/Cuentas/Niveles.cs`**, completo. Los niveles y las políticas van en `Contracts` porque el panel también los lee de la cookie ([T-N1.6.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-6-3), el proyecto que comparten la API y el panel).

```csharp
namespace Tramos.Contracts.Cuentas;

/// <summary>
/// Los niveles de usuario del organismo, como roles: cada cuenta tiene uno. Los niveles son acumulativos (el 2 puede
/// todo lo del 1), y eso no se resuelve dándole dos roles a una cuenta sino en las políticas: cada política dice qué
/// roles la cumplen (ver <see cref="Politicas"/>). Van en Contracts porque el panel también los lee de la cookie.
/// </summary>
public static class Niveles
{
    /// <summary>Nivel 1 · Consulta: «Solo lectura».</summary>
    public const string Consulta = "Consulta";

    /// <summary>Nivel 2 · Carga de datos: «Alta y modificación».</summary>
    public const string Carga = "Carga";

    /// <summary>
    /// Nivel 4 · Administrador: lo crea el primer arranque. Como los niveles son acumulativos, puede lo mismo que el 2.
    /// El nivel 3 (analista de priorización) está previsto sin funciones propias: no tiene rol en este paso.
    /// </summary>
    public const string Administrador = "Administrador";

    /// <summary>Todos los roles que la aplicación crea si faltan.</summary>
    public static readonly string[] Todos = [Consulta, Carga, Administrador];
}

/// <summary>
/// Las políticas de autorización: una por columna de la matriz nivel × operación del caso. El nombre dice qué
/// permite, no a quién: así una operación pide «Lectura» y no tiene que saber qué niveles leen.
/// </summary>
public static class Politicas
{
    /// <summary>Leer: la cumplen los niveles 1, 2 y 4.</summary>
    public const string Lectura = "Lectura";

    /// <summary>Dar de alta y modificar: la cumplen los niveles 2 y 4. El nivel 1 recibe 403.</summary>
    public const string AltaYModificacion = "AltaYModificacion";

    /// <summary>Los roles que cumplen «Lectura».</summary>
    public static readonly string[] QuienesLeen = [Niveles.Consulta, Niveles.Carga, Niveles.Administrador];

    /// <summary>Los roles que cumplen «AltaYModificacion».</summary>
    public static readonly string[] QuienesCargan = [Niveles.Carga, Niveles.Administrador];
}
```

**`src/EJ-N3.11.Tramos.WebAPI/Program.cs`** (entero, en el repositorio de guías; aquí, las líneas que cambian). Respecto de EJ-N3.9 cambian cuatro cosas: `AddRoles<IdentityRole>()` (línea 38), el bloque de autorización con la política de respaldo y las dos políticas (líneas 65 a 73, que reemplazan el `AddAuthorization` de EJ-N3.9), el comentario de las dos piezas del pipeline (líneas 88 y 89) y las cuentas de ejemplo en desarrollo (líneas 111 a 114). Lo demás se explica en [U-N3.3](#u-n3-3).

```csharp
// …
    .AddRoles<IdentityRole>()      // los niveles, como roles: al ingresar, el rol de la cuenta viaja en la cookie
// …
// Qué puede hacer quien llama. Dos políticas, una por columna de la matriz nivel × operación del caso: «Lectura»
// (niveles 1, 2 y 4) y «AltaYModificacion» (niveles 2 y 4). Cada operación del controlador dice cuál pide; si la
// persona está identificada y su rol no alcanza, 403.
// La política de respaldo (fallback) es la red: un endpoint que nadie marcó, ni con [Authorize] ni con
// [AllowAnonymous], pide sesión igual. Sin esta línea, la política de respaldo es null y ese endpoint queda público.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
// …
app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
app.UseAuthorization();      // decide: sin usuario identificado, 401; identificado y sin el rol que pide la política, 403
// …
// Sólo en desarrollo, y sólo si la configuración trae CuentasDeEjemplo:Clave: una cuenta de cada nivel del
// compromiso, «consulta» (nivel 1) y «carga» (nivel 2), para probar la matriz a mano.
if (app.Environment.IsDevelopment())
    await CuentasDeEjemplo.CrearSiFaltanAsync(app.Services, app.Configuration);
// … (el resto, en el archivo)
```

Cómo se leen las líneas de este tema. `AddAuthorizationBuilder()` registra la autorización y devuelve un constructor donde se encadenan las políticas. `.AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))` define la política `Lectura` con un solo requisito: tener uno de los roles de la lista. Las dos líneas del final del pipeline van en ese orden: primero se arma la identidad, después se decide.

**`src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs`**, completo. Lo nuevo frente a EJ-N3.9 son las dos marcas: `[Authorize(Policy = Politicas.Lectura)]` sobre la clase y `[Authorize(Policy = Politicas.AltaYModificacion)]` sobre el alta.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Contracts.Cuentas;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
///
/// La autorización, por nivel: todo el controlador pide «Lectura» (niveles 1, 2 y 4), y el alta pide además
/// «AltaYModificacion» (niveles 2 y 4). Una acción con dos [Authorize] tiene que cumplir los dos.
/// </summary>
[ApiController]
[Route("api/tramos")]
[Authorize(Policy = Politicas.Lectura)]
public class TramosController : ControllerBase
{
    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;

    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
    }

    /// <summary>
    /// POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma. La autorización corre
    /// antes que todo eso: a un nivel 1 se le responde 403 sin leer el cuerpo, aunque el tramo fuera inválido.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = Politicas.AltaYModificacion)]
    public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(ACommand(request), ct);
        }
        catch (DomainException ex)
        {
            return Problem(
                title: "El tramo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/tramos/{id}: un tramo. La entidad se convierte en Application (TramoDto.From) y aquí, en Response.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TramoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
        return tramo is null ? NotFound() : Ok(AResponse(tramo));
    }

    /// <summary>GET /api/tramos?ruta=RN9999: los tramos de una ruta, proyectados en la consulta.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TramoResponse>>> DeLaRuta([FromQuery] string ruta, CancellationToken ct)
    {
        var tramos = await _consulta.DeLaRutaAsync(ruta, ct);
        return Ok(tramos.Select(AResponse).ToList());
    }

    // Entrada: del contrato al Command. Quien llama decide estos cuatro datos; el Id lo pone el sistema.
    // El código puede faltar: el caso de uso lo exige y responde 422.
    private static AltaDeTramoCommand ACommand(AltaDeTramoRequest request) => new(
        request.Codigo ?? "",
        Enum.Parse<Superficie>(request.Superficie!),
        request.ProgresivaOrigenKm!.Value,
        request.ProgresivaDestinoKm!.Value);

    // Salida: del modelo de lectura al contrato. Aquí se decide, campo por campo, qué se publica.
    private static TramoResponse AResponse(TramoDto tramo) => new(
        tramo.Id,
        tramo.Codigo,
        tramo.Superficie.ToString(),
        tramo.ProgresivaOrigenKm,
        tramo.ProgresivaDestinoKm);
}
```

**`tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/MatrizNivelPorOperacionTests.cs`**, completo. Una prueba por celda de la matriz que la API publica en este paso. La base de las pruebas (`ApiConBase`) crea las dos cuentas, `operador` (nivel 2) y `consulta` (nivel 1); su cambio se muestra en [T-N3.4.3](#t-n3-4-3).

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La matriz nivel × operación del caso de estudio, celda por celda, contra la API con su base. Cada fila es una
/// operación que la API publica en este paso, y cada columna, quien llama: una cuenta de nivel 1 (Consulta), una de
/// nivel 2 (Carga) o nadie. Las filas de la matriz que piden un endpoint que la API todavía no publica (zonas y rutas,
/// modificar un tramo, el bacheo) no están: no hay política que probar.
/// </summary>
[Category("Base")]
[TestFixture]
public class MatrizNivelPorOperacionTests : ApiConBase
{
    public enum Quien { Nivel1, Nivel2, SinIdentificar }

    private const string AltaValida =
        """{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""";

    private async Task<HttpClient> ClientePara(Quien quien) => quien switch
    {
        Quien.Nivel1 => await ClienteDe(DeConsulta, ClaveDeConsulta),
        Quien.Nivel2 => await ClienteDe(Operador, ClaveDelOperador),
        _ => ClienteSinSesion(),
    };

    private async Task<Guid> IdDelTramoAsync(string codigo)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var valor = CodigoDeTramo.Crear(codigo);
        return await db.Tramos.Where(t => t.Codigo == valor).Select(t => t.Id).SingleAsync();
    }

    [TestCase(Quien.Nivel1, 200)]
    [TestCase(Quien.Nivel2, 200)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Consultar_un_tramo(Quien quien, int esperado)
    {
        var id = await IdDelTramoAsync("RN99990020");
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Consultar un tramo · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Get, $"/api/tramos/{id}");

        Assert.That((int)estado, Is.EqualTo(esperado));
    }

    [TestCase(Quien.Nivel1, 200)]
    [TestCase(Quien.Nivel2, 200)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Consultar_los_tramos_de_una_ruta(Quien quien, int esperado)
    {
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Consultar los tramos de una ruta · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Get, "/api/tramos?ruta=RN9999");

        Assert.That((int)estado, Is.EqualTo(esperado));
    }

    [TestCase(Quien.Nivel1, 403)]
    [TestCase(Quien.Nivel2, 201)]
    [TestCase(Quien.SinIdentificar, 401)]
    public async Task Dar_de_alta_un_tramo(Quien quien, int esperado)
    {
        using var cliente = await ClientePara(quien);
        TestContext.Out.WriteLine($"# Dar de alta un tramo · {quien}");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", AltaValida);

        Assert.That((int)estado, Is.EqualTo(esperado));
        Assert.That(await TramosConCodigoAsync("RN99990040"), Is.EqualTo(esperado == 201 ? 1 : 0),
            "sólo el alta aceptada escribe");
    }

    [Test]
    public async Task El_403_es_un_ProblemDetails_sin_redireccion()
    {
        using var nivel1 = await ClientePara(Quien.Nivel1);

        var (_, respuesta, _) = await PedirAsync(nivel1, HttpMethod.Post, "/api/tramos", AltaValida);

        Assert.That(respuesta.Headers.Location, Is.Null, "una API no manda a una página de «acceso denegado»");
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
    }

    // La autorización no es validación de negocio: corre antes. Al nivel 1 se le responde 403 sin mirar el cuerpo;
    // el mismo cuerpo, con el nivel 2, llega a la validación y recibe su 400 o su 422.
    [TestCase("""{"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422,
        TestName = "La_autorizacion_va_antes_que_la_validacion(ruta que no existe)")]
    [TestCase("""{"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""", 422,
        TestName = "La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario)")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}""", 400,
        TestName = "La_autorizacion_va_antes_que_la_validacion(falta un dato)")]
    public async Task La_autorizacion_va_antes_que_la_validacion(string cuerpo, int delNivel2)
    {
        using var nivel1 = await ClientePara(Quien.Nivel1);
        using var nivel2 = await ClientePara(Quien.Nivel2);

        TestContext.Out.WriteLine("# Nivel1");
        var (estado1, _, _) = await PedirAsync(nivel1, HttpMethod.Post, "/api/tramos", cuerpo);
        TestContext.Out.WriteLine("# Nivel2");
        var (estado2, _, _) = await PedirAsync(nivel2, HttpMethod.Post, "/api/tramos", cuerpo);

        Assert.That((int)estado1, Is.EqualTo(403));
        Assert.That((int)estado2, Is.EqualTo(delNivel2));
    }

    [Test]
    public async Task La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo()
    {
        // GET /api/cuentas/sesion no lleva política de nivel: cualquier cuenta identificada recibe 200.
        using var nivel1 = await ClientePara(Quien.Nivel1);

        var (estado, _, cuerpo) = await PedirAsync(nivel1, HttpMethod.Get, "/api/cuentas/sesion");

        Assert.That((int)estado, Is.EqualTo(200));
        Assert.That(cuerpo, Does.Contain(DeConsulta));
    }
}
```

**Cómo se corre** (`SALIDA.md`, «Qué se corrió» y pasos 1, 4 y 5). La base y el SDK, en contenedores, desde la raíz del repositorio de guías; dentro del SDK, la compilación y las pruebas de la matriz (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run -d --rm --name ej-n3-11-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-11-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

dotnet tool restore
dotnet build EJ-N3.11-Politicas-Por-Nivel.slnx -v q -nologo
export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~MatrizNivelPorOperacionTests|FullyQualifiedName~SeguroPorDefectoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests" --logger "console;verbosity=normal"

docker stop ej-n3-11-pg  # al terminar
```

**Lo que salió** (paso 5 de `SALIDA.md`, extracto: las líneas del alta y de la autorización antes que la validación, tal cual):

```text
# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-82d7b5e473a9714c4333b08a682a8120-b2864c87334de593-00"}


  Passed Consultar_un_tramo(Nivel1,200) [343 ms]
  Passed Consultar_un_tramo(Nivel2,200) [370 ms]
  Passed Consultar_un_tramo(SinIdentificar,401) [251 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [340 ms]
# Dar de alta un tramo · Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/cfc0ba10-90d6-4808-82bc-4db94d264e78


# Dar de alta un tramo · SinIdentificar
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-6d0b096ebb2d6998d8c2a20dc3a59f4a-0c6027d2000ca20c-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-b175eef1a8ce9e0d73d9069d08d38269-a312202f3f894202-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-646f33125b7a96dde54d05e46299c7fa-82bc6c0f15ba33cf-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-d07fc85873a531e535788d2a6ee5ad85-818466b4aed60fbc-00"}


# Nivel1
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-f0d349bc89c9d165c1f33f154fa797f9-947e749a88002664-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-27ab8a487b03385073818d4125f68128-2a52eec305358d16-00"}


  Passed Dar_de_alta_un_tramo(Nivel2,201) [328 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [267 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [284 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [411 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [375 ms]
# Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-91d33e00217ee8979534e00a0d77993d-8ecf5295d1b2d57f-00"}

# Nivel2
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-74f71c4144c208353004977c6b87a01b-aa7a566fce23a34d-00"}


```

El 403 sale en `application/problem+json` y sin `Location`: el evento `OnRedirectToAccessDenied` que EJ-N3.9 dejó configurado sin poder medirlo ([U-N3.3](#u-n3-3), [T-N3.3.1](#t-n3-3-1), «Lo que no se midió todavía») queda medido aquí. Y la autorización corre antes que la validación: con una ruta que no existe (`RN1234`), con un código fuera del diccionario (`RX12`) o con un dato que falta, el nivel 1 recibe 403 y el nivel 2, 422 o 400. Una prueba que mandara un cuerpo inválido para «probar el 403» no distinguiría las dos cosas.

**Falla provocada: el alta sin su política de nivel** (paso 6). Se borra la línea `[Authorize(Policy = Politicas.AltaYModificacion)]`:

```text
$ sed -i /\[Authorize(Policy = Politicas.AltaYModificacion)\]/d src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ diff /tmp/TramosController.cs.original src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
39d38
<     [Authorize(Policy = Politicas.AltaYModificacion)]
[rc=1]
(…)
# Dar de alta un tramo · Nivel1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/82c91d03-a38b-4dd1-b896-3676c98e21e1


  Failed Dar_de_alta_un_tramo(Nivel1,403) [2 s]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 403
  But was:  201
(…)
# Nivel1
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-269b2b1422f737fe1cbf1f4fe509e51f-8b87d9b4fc0cf661-00"}
(…)
  Failed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [374 ms]
  Error Message:
     Assert.That((int)estado1, Is.EqualTo(403))
  Expected: 403
  But was:  422
(…)
Total tests: 6
     Passed: 2
     Failed: 4
```

La orden que la pone en rojo y la que la deshace (`SALIDA.md`, paso 6):

```bash
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter "FullyQualifiedName~Dar_de_alta_un_tramo|FullyQualifiedName~La_autorizacion_va_antes_que_la_validacion" --logger "console;verbosity=normal" -v q
cp /tmp/TramosController.cs.original src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
```

Compila, arranca y el nivel 1 **escribe**: 201, y el tramo queda en la base. Con un código fuera del diccionario, el nivel 1 llega a la validación y recibe 422 en lugar de 403. Nada avisa: lo detecta sólo la prueba de la celda del 403. Las líneas marcadas `(…)` se omitieron aquí; están completas en `SALIDA.md`.

**EJ-N1.22, tercer caso (AC, con `SALIDA.md`): la autorización antes que la autenticación.** Viene de [T-N1.10.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-7), donde se presentó con una autenticación de juguete: un encabezado `X-Usuario` que manda el nombre (ILUSTRATIVO, no es seguridad), con `ana` y `beto` como usuarios inventados. Demuestra que el pipeline corre en el orden en que se escribió. Precondiciones: las de EJ-N1.22 (el SDK 10.0.403, sin base). Resultado esperado: con `UseAuthorization()` antes de `UseAuthentication()`, compila y arranca, pero `ana` y `beto` reciben 401 aunque mandan su usuario, en Development y en Production. Dónde: `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md`, «Falla 3» (corrida del 2026-12-09, la segunda con el mismo código: los tres casos dieron lo mismo), en la revisión `aa7a889`. El código de EJ-N1.22 está transcripto en [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10); aquí va lo que salió:

```text
### Falla 3: autorización antes de autenticación (se invierte el orden de las dos líneas)
$ sed -i s|^app.UseAuthentication(); |app.UseAUTORIZACION(); |; s|^app.UseAuthorization(); |app.UseAuthentication();|; s|^app.UseAUTORIZACION(); |app.UseAuthorization(); | src/EJ-N1.22.Arranque/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N1.22.Arranque/Program.cs
23,24c23,24
< app.UseAuthentication();                                   // Falla 3: estas dos líneas,
< app.UseAuthorization();                                    //          en el orden inverso
---
> app.UseAuthorization();                                   // Falla 3: estas dos líneas,
> app.UseAuthentication();                                   //          en el orden inverso
[rc=1]
$ dotnet build EJ-N1.22-Errores-De-Arranque.slnx -v q -clp:NoSummary

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.27
[rc=0]

#### Falla 3 en Development
$ cd src/EJ-N1.22.Arranque && ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
ana    POST /tramos ->  [401]
beto   POST /tramos ->  [401]
-      POST /tramos ->  [401]
-      GET /tramos -> [] [200]
[rc=0]
```

La autorización miró al usuario antes de que la autenticación lo armara, lo encontró anónimo y respondió 401. `GET /tramos`, que no pide autorización, siguió respondiendo 200: la falla cierra lo marcado, pero no abre nada.

**Con identidad de verdad, el mismo error borra el 403** (EJ-N3.11, paso 8). Se pasa `app.UseAuthentication();` después de `app.UseAuthorization();`:

```text
$ sed -i /^app.UseAuthentication();/{h;d};/^app.UseAuthorization();/G src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
87d86
< app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
88a88
> app.UseAuthentication();     // lee la cookie, si viene: arma quién es, con su rol
[rc=1]
(…)
  Failed Dar_de_alta_un_tramo(Nivel1,403) [408 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(esperado))
  Expected: 403
  But was:  401
(…)
  Failed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [400 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(200))
  Expected: 200
  But was:  401
(…)
Total tests: 14
     Passed: 4
     Failed: 10
```

La orden que la pone en rojo y la que la deshace (`SALIDA.md`, paso 8):

```bash
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter "FullyQualifiedName~MatrizNivelPorOperacionTests" --logger "console;verbosity=normal" -v q
cp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
```

Diez de catorce en rojo: todo lo que pide política responde 401, aun a las cuentas con nivel; el nivel 2 no da de alta y el nivel 1 recibe 401 en lugar de 403. Las cuatro en verde son las tres de quien no se identificó, que esperan 401, y la del formato del rechazo (parte 6). Development no avisa: compila con 0 errores.

**EJ-N3.10 (Ext pendiente; ruta y revisión: A CONSTRUIR, al publicarse).** Es el controlador de productos de la solución `RestApiJwt` del laboratorio Lab-Documentos: lectura para cualquier autenticado (`[Authorize] // lectura: cualquier usuario autenticado`) y escritura con una política que exige el rol `Admin` (`[Authorize(Policy = Policies.ProductsWrite)] // escritura: exige rol Admin (si no, 403)`), registrada con `AddAuthorizationBuilder().AddPolicy(Policies.ProductsWrite, policy => policy.RequireRole(Roles.Admin))`, con una captura de `curl` donde un lector recibe 403 al crear. Todavía no está publicado en el repositorio público del laboratorio, así que nada de esto se puede comprobar hoy: queda SIN VERIFICAR para el lector hasta que se publique. Se cita porque tiene la misma forma que EJ-N3.11 (lectura frente a escritura = nivel 1 frente a nivel 2) en otro dominio y con token Bearer en lugar de cookie.

#### 5. Preguntas guía

- ¿Qué requisitos tiene la política de escritura del tramo, y qué pasa si se le agrega otro con `.RequireRole(...)` encadenado en lugar de sumar el rol a la lista?
  *Pista:* [T-N3.4.1, parte 2](#t-n3-4-1), la pregunta de los roles; en la parte 4, las políticas de `Program.cs` y «Cómo se leen las líneas de este tema».
- Una acción tiene `[Authorize(Policy = "Lectura")]` en la clase y `[Authorize(Policy = "AltaYModificacion")]` en el método: ¿qué tiene que cumplir una cuenta para ejecutarla? Comprobalo con la celda del nivel 1 en el paso 5.
  *Pista:* [T-N3.4.1, parte 2](#t-n3-4-1), la pregunta del atributo `[Authorize]`; en la parte 4, `TramosController.cs` y «Lo que salió» (paso 5).
- Te pasan una prueba del 403 que manda un tramo con la ruta `RN1234`, que no existe. ¿Qué afirma de verdad? ¿Qué pasaría con ella si se borra la política del alta (paso 6)?
  *Pista:* en la parte 4 de [T-N3.4.1](#t-n3-4-1), `MatrizNivelPorOperacionTests.cs` (la prueba de la autorización antes que la validación) y la falla del paso 6.
- ¿Cuándo no aplica? Cuando el rechazo no depende de quién llama sino del dato: una ruta que no existe o un código fuera del diccionario son 422, no 403. Y `[Authorize]` sin nombre alcanza cuando la operación sólo pide una persona identificada, sin nivel: la política por defecto pide eso y nada más (*Policy-based authorization*).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La acción pregunta `if (User.IsInRole("Carga"))` adentro, en cada método | La acción lleva `[Authorize(Policy = Politicas.AltaYModificacion)]` y la regla vive en `Program.cs` |
| Las acciones piden roles (`[Authorize(Roles = "Carga,Administrador")]`) y cada una repite la lista | Las acciones piden una política con el nombre de lo que permite; la política dice qué roles la cumplen |
| El 403 se prueba con un cuerpo inválido | El 403 se prueba con un cuerpo válido, y la misma prueba afirma que el 201 escribe y el 403 no |
| Un dato fuera del diccionario responde 403 | Responde 422: la autorización no es validación de negocio (`TAUTH`) |
| `UseAuthorization()` antes de `UseAuthentication()` | Primero se arma la identidad, después se decide |

**Antipatrones.** Resolver los niveles acumulativos dándole dos roles a una cuenta (la de carga, también «Consulta»): funciona hasta que alguien le saca uno. Confiar en una prueba que sólo afirma el formato del rechazo: `El_403_es_un_ProblemDetails_sin_redireccion` siguió en verde con la autorización antes que la autenticación (paso 8), porque un 401 también sale en `application/problem+json` y sin `Location`. Esa prueba controla el formato, no el código; el código lo controla la celda. Buscar los 403 en el registro: con la categoría `Microsoft.AspNetCore` en `Warning`, como en el `appsettings.json` del ejemplo, los rechazos de la autorización no aparecen (`SALIDA.md`, «Lo que sirve a quien escribe»).

**Puntos clave.**
- La autorización decide qué puede hacer una identidad que ya existe: sin identidad, 401; con identidad que no alcanza, 403.
- Una política es un conjunto de requisitos con nombre; todos tienen que cumplirse, y varias marcas sobre una acción se suman.
- Varios roles dentro de un `RequireRole` se combinan con «o».
- La autorización corre antes que la acción y antes que la validación: un 403 no mira el cuerpo, y un 422 sólo lo recibe quien tiene permiso.
- `UseAuthentication()` va antes que `UseAuthorization()`; al revés, desaparece el 403 y nada avisa.

#### 7. Anexo

Plantilla comentada de una política por columna, en `Program.cs`:

```csharp
builder.Services.AddAuthorizationBuilder()
    // ¿Qué permite esta columna de la matriz? El nombre dice qué, no a quién.
    // ¿Qué roles la cumplen? Si los niveles son acumulativos, todos los de arriba también.
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Nombre de la política | ¿Qué operación permite, dicho como verbo del caso? |
| Requisitos | ¿Qué tiene que cumplir quien llama? ¿Todos a la vez (requisitos encadenados) o uno de varios (roles en la misma lista)? |
| Dónde se aplica | ¿En la clase (todas sus acciones) o en una acción? ¿Qué suma con la de la clase? |
| Prueba | ¿Qué celda de la matriz la pone en rojo si se borra la marca? |

**Lista de verificación.**
- [ ] Cada acción que escribe tiene una política de nivel, además de la de la clase.
- [ ] Ninguna acción compara roles en su código.
- [ ] El 403 tiene prueba con un cuerpo válido, y la prueba afirma que no se escribió nada.
- [ ] Un dato inválido con permiso da 422 o 400, nunca 403.
- [ ] `UseAuthentication()` está antes que `UseAuthorization()`.

**Fuentes.** [Microsoft Learn, *Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) (actualizada el 2026-12-08; consultada el 2026-12-09); [Microsoft Learn, *Role-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [Microsoft Learn, *Resource-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0) (actualizada el 2026-12-08; consultada el 2026-12-09); [Spring Security 7.2.0, *Method Security*](https://docs.spring.io/spring-security/reference/servlet/authorization/method-security.html) (consultada el 2026-12-09); `TAUTH`, [Lab-Documentos, *Autenticación y autorización*, en `19fa5b9`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md), L46; `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/SALIDA.md` y `Ejemplos/01-Clean/EJ-N1.22-Errores-De-Arranque/SALIDA.md` (2026-12-09); `01-Marco-De-Referencia/Caso-De-Estudio.md` §6.

<a id="t-n3-4-2"></a>
### T-N3.4.2 Seguro por defecto

Marca PPS: esencial · Escenarios: E1, E2 · Ejemplos: EJ-N3.11 (AC, construido; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A que un endpoint nuevo, que nadie marcó, pida sesión igual; a marcar a propósito lo que es público; y a comprobar las dos cosas con pruebas que no dependen de acordarse.

**Qué se necesita.** [T-N3.4.1](#t-n3-4-1) y el `Program.cs` de EJ-N3.11.

Las marcas de [T-N3.4.1](#t-n3-4-1) protegen lo que alguien marcó. El problema es lo que nadie marcó: un controlador nuevo, una acción que se agregó apurado. De fábrica, ASP.NET Core lo deja pasar. Esta sección muestra la línea que cambia eso, la política de respaldo, que la API del tramo tiene desde [U-N3.2](#u-n3-2); mide qué pasa sin ella, y deja una prueba que obliga a decir, endpoint por endpoint, qué es público a propósito.

#### 2. Definición

**¿Qué protege a un endpoint que nadie marcó, ni para pedir permiso ni para dejarlo abierto?**

**Respuesta: la política de respaldo (*fallback policy*), que se aplica a todo endpoint sin metadatos de autorización; de fábrica es `null` y no pide nada.**

Microsoft lo escribe como una tabla: sin metadatos, «The AuthorizationOptions.FallbackPolicy is used, if it's configured. By default, the fallback policy is `null`, so authorization isn't required»; y recomienda, para una aplicación donde casi todo pide sesión, una política de respaldo que exija usuario identificado: «This secure-by-default approach protects newly added endpoints that don't specify authorization metadata» (*Policy-based authorization*, «Require global user authentication»). En EJ-N3.11 es la línea `.SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())`. **Qué no es:** la política por defecto. La por defecto (*default policy*) es la que usa `[Authorize]` sin nombre; la de respaldo es la que se usa cuando no hay ninguna marca: «The fallback policy, not the default policy, applies to endpoints that don't specify authorization metadata» (*Policy-based authorization*). En [U-N3.2](#u-n3-2) y [U-N3.3](#u-n3-3) la misma política aparece como «la política por omisión», escrita como `opciones.FallbackPolicy = …` dentro de `AddAuthorization`; aquí es la misma política, escrita con `SetFallbackPolicy`. Su nombre en .NET es `FallbackPolicy`, y en esta guía se llama «de respaldo»; «por defecto» queda para `DefaultPolicy`. **Tampoco es una política de nivel:** sólo pide que la persona esté identificada; no distingue el nivel 1 del 2.

**¿Cómo se deja abierto, a propósito, lo que tiene que funcionar antes de que la persona ingrese?**

**Respuesta: con `[AllowAnonymous]` o `.AllowAnonymous()` sobre ese endpoint, y con nada más.**

Resuelve el ingreso: si `POST /api/cuentas/ingreso` pidiera sesión, nadie podría ingresar. Microsoft: «Apply `[AllowAnonymous]` or call `AllowAnonymous()` for endpoints that are intentionally public» (*Policy-based authorization*). En EJ-N3.11 hay tres: el ingreso, `GET /capas` y, en desarrollo, el documento OpenAPI. **Qué no es:** quitar la política de respaldo para que algo funcione. Eso abre todo lo no marcado, no sólo lo que se quería abrir (parte 4, falla del paso 7).

```mermaid
flowchart TD
  E[Endpoint] --> M{¿Tiene marca?}
  M -->|AllowAnonymous| PUB[Público, a propósito]
  M -->|Authorize con política| POL[Esa política]
  M -->|ninguna| FB{¿Hay política de respaldo?}
  FB -->|sí| SES[Pide sesión: 401 sin cookie]
  FB -->|no: null| AB[Abierto a cualquiera]
```

**Lo que no cubre.** La política de respaldo actúa en el middleware de autorización: «Static files served by static file middleware before the authorization middleware aren't protected by the fallback policy» (*Policy-based authorization*). La API del tramo no sirve archivos estáticos; el panel sí (sus `.css` y `.js` de `wwwroot`), y los que se sirvan antes del middleware de autorización quedan fuera de esta red. El artefacto que deja esta sección, la lista de lo público a propósito, es el que usa la pregunta siguiente: ¿qué nivel pide cada operación que no es pública? ([T-N3.4.3](#t-n3-4-3)).

Términos de apoyo: política de respaldo, endpoint público a propósito, metadatos de autorización.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La consulta y el alta del tramo están marcadas; la sesión y la salida, no, y las cubre la política de respaldo | C3: lo mismo en el compromiso y en los Bloques 1 y 2 |
| E2 | El endpoint del bacheo, cuando se publique, pide sesión aunque alguien se olvide de marcarlo | — |
| E3 | No aplica: QGIS no pasa por la API | — |
| E4 | En otra computadora, la red viaja en el código: no depende de una configuración que alguien tenga que acordarse de copiar | — |
| E5 a E7 | No aplica: ninguno agrega endpoints a esta API | — |

En C1 no hay diferencia: con B o con C, la lista de lo público a propósito es parte del contrato; con C entra en la especificación como requisito.

#### 4. Ejemplos concretos

**EJ-N3.11 (AC, construido; ver la apertura).** Esta sección usa la línea de la política de respaldo (`Program.cs`, línea 71, en [T-N3.4.1](#t-n3-4-1)) y las pruebas del seguro por defecto. Precondiciones: las de la apertura; estas pruebas no piden base. Resultado esperado: la política de respaldo es `DenyAnonymousAuthorizationRequirement`; `GET /api/cuentas/sesion`, que nadie marcó, responde 401 sin cookie; lo público a propósito es exactamente el ingreso, `/capas` y el documento. Dónde: `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/`, `SALIDA.md` (pasos 5 y 7), en la revisión `aa7a889`.

**`tests/EJ-N3.11.Tramos.WebAPI.Tests/SeguroPorDefectoTests.cs`**, completo. La tercera prueba recorre todos los endpoints de la aplicación y obliga a que la lista de los públicos sea la que está escrita: si mañana alguien marca otro como público, la prueba se pone en rojo hasta que lo agregue aquí, a propósito.

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Seguro por defecto: un endpoint que nadie marcó pide sesión igual, por la política de respaldo. No piden base: la
/// configuración y la lista de endpoints salen del código, y un pedido sin cookie no llega a la base.
/// </summary>
public class SeguroPorDefectoTests
{
    [Test]
    public async Task La_politica_de_respaldo_pide_usuario_identificado()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        var opciones = fabrica.Services.GetRequiredService<IOptions<AuthorizationOptions>>().Value;

        TestContext.Out.WriteLine($"FallbackPolicy: {Describir(opciones.FallbackPolicy)}");
        TestContext.Out.WriteLine($"DefaultPolicy:  {Describir(opciones.DefaultPolicy)}");

        Assert.That(opciones.FallbackPolicy, Is.Not.Null, "sin política de respaldo, lo que nadie marcó queda público");
        Assert.That(opciones.FallbackPolicy!.Requirements.OfType<DenyAnonymousAuthorizationRequirement>(), Is.Not.Empty);
    }

    [Test]
    public async Task Un_endpoint_que_nadie_marco_responde_401_sin_cookie()
    {
        // GET /api/cuentas/sesion no tiene [Authorize] ni [AllowAnonymous]: lo cubre sólo la política de respaldo.
        // Su controlador pide la base para construirse, aunque la acción no la usa: se le da una cadena que nunca se
        // abre. Así, si el pedido pasara la autorización, la respuesta sería la de la acción y no un 500 por la base.
        await using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", "Host=localhost;Database=no_se_abre"));
        using var anonimo = fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, AllowAutoRedirect = false });

        var respuesta = await anonimo.GetAsync("/api/cuentas/sesion");
        TestContext.Out.WriteLine($"GET /api/cuentas/sesion, sin cookie -> {(int)respuesta.StatusCode}");
        TestContext.Out.WriteLine(await respuesta.Content.ReadAsStringAsync());

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task Cada_endpoint_publico_lo_es_a_proposito()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        var endpoints = fabrica.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Select(e => (
                Ruta: $"{string.Join(",", e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["*"])} /{e.RoutePattern.RawText!.TrimStart('/')}",
                Publico: e.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                Politicas: e.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy ?? "(por defecto)").ToList()))
            .OrderBy(e => e.Ruta, StringComparer.Ordinal)
            .ToList();

        foreach (var e in endpoints)
            TestContext.Out.WriteLine($"{e.Ruta,-32} {(e.Publico ? "público, a propósito" : e.Politicas.Count > 0 ? string.Join(" + ", e.Politicas) : "sin marcar: la política de respaldo")}");

        // Si mañana alguien marca otro endpoint como público, esta lista lo obliga a decirlo aquí.
        Assert.That(endpoints.Where(e => e.Publico).Select(e => e.Ruta), Is.EquivalentTo(new[]
        {
            "GET /capas",
            "GET /openapi/{documentName}.json",
            "POST /api/cuentas/ingreso",
        }));
    }

    private static string Describir(AuthorizationPolicy? politica) => politica is null
        ? "null"
        : string.Join(", ", politica.Requirements.Select(r => r.GetType().Name));
}
```

En esta prueba, el rótulo «(por defecto)» marca un `[Authorize]` sin nombre de política: es la política por defecto (`DefaultPolicy`), no la de respaldo. Lo que no lleva ninguna marca sale como «sin marcar: la política de respaldo».

La orden del paso 5 (con los contenedores de «Cómo se corre», en [T-N3.4.1](#t-n3-4-1)):

```bash
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~MatrizNivelPorOperacionTests|FullyQualifiedName~SeguroPorDefectoTests|FullyQualifiedName~PrimerAdministradorTests|FullyQualifiedName~DocumentoDeLaSesionTests" --logger "console;verbosity=normal"
```

**Lo que salió** (paso 5, extracto): la lista de endpoints con su marca, y las dos políticas.

```text
GET /api/cuentas/sesion          sin marcar: la política de respaldo
GET /api/tramos                  Lectura
GET /api/tramos/{id:guid}        Lectura
GET /capas                       público, a propósito
GET /openapi/{documentName}.json público, a propósito
POST /api/cuentas/ingreso        público, a propósito
POST /api/cuentas/salida         sin marcar: la política de respaldo
POST /api/tramos                 Lectura + AltaYModificacion
(…)
FallbackPolicy: DenyAnonymousAuthorizationRequirement
DefaultPolicy:  DenyAnonymousAuthorizationRequirement
(…)
GET /api/cuentas/sesion, sin cookie -> 401
```

**Falla provocada: sin política de respaldo** (paso 7). Se borra la línea `.SetFallbackPolicy(…)`:

```text
$ sed -i /\.SetFallbackPolicy(/d src/EJ-N3.11.Tramos.WebAPI/Program.cs
[rc=0]
$ diff /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
70d69
<     .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
[rc=1]
(…)
FallbackPolicy: null
DefaultPolicy:  DenyAnonymousAuthorizationRequirement
(…)
GET /api/cuentas/sesion, sin cookie -> 200
{"usuario":null}
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_endpoint_publico_lo_es_a_proposito [402 ms]
  Failed La_politica_de_respaldo_pide_usuario_identificado [105 ms]
  Error Message:
     sin política de respaldo, lo que nadie marcó queda público
Assert.That(opciones.FallbackPolicy, Is.Not.Null)
  Expected: not null
  But was:  null
(…)
  Failed Un_endpoint_que_nadie_marco_responde_401_sin_cookie [235 ms]
  Error Message:
     Assert.That((int)respuesta.StatusCode, Is.EqualTo(401))
  Expected: 401
  But was:  200
(…)
Total tests: 3
     Passed: 1
     Failed: 2
```

La orden que la pone en rojo y la que la deshace (`SALIDA.md`, paso 7):

```bash
dotnet test tests/EJ-N3.11.Tramos.WebAPI.Tests --filter "FullyQualifiedName~SeguroPorDefectoTests" --logger "console;verbosity=normal" -v q
cp /tmp/Program.cs.original src/EJ-N3.11.Tramos.WebAPI/Program.cs
```

Sin la línea, la política de respaldo es `null` y `GET /api/cuentas/sesion`, que nadie marcó, **responde 200** a quien no se identificó, con `{"usuario":null}`. La falla abre: no da un error, deja pasar. La lista de lo público a propósito sigue en verde, porque los metadatos no cambiaron; por eso hacen falta las dos pruebas, la de la configuración y la del pedido. Las operaciones del tramo tienen su marca, y según la tabla de Microsoft una política con nombre se usa «instead of the fallback policy» (*Policy-based authorization*): la red sólo cuenta en lo que nadie marcó. Este paso no corrió las pruebas de la matriz, así que eso no está medido aquí.

#### 5. Preguntas guía

- ¿Qué endpoints de tu API quedarían abiertos si se borra la política de respaldo? Escribí la lista antes de correr la prueba de los endpoints y compará con el paso 5.
  *Pista:* en la parte 4 de [T-N3.4.2](#t-n3-4-2), «Lo que salió» (paso 5): la marca de cada endpoint; y la falla del paso 7.
- ¿Qué endpoints son públicos a propósito, y por qué cada uno? ¿Alguno lo es sólo en desarrollo?
  *Pista:* [T-N3.4.2, parte 2](#t-n3-4-2), «¿Cómo se deja abierto, a propósito…?»; la lista del paso 5 en la parte 4, y el `Program.cs` de [T-N3.4.1, parte 4](#t-n3-4-1).
- Leyendo una prueba ajena del seguro por defecto: ¿mira la configuración, el pedido o los dos? ¿Pasaría con la falla del paso 7?
  *Pista:* `SeguroPorDefectoTests.cs`, en la parte 4 de [T-N3.4.2](#t-n3-4-2): qué mira cada una de sus pruebas; y la falla del paso 7.
- ¿Cuándo no aplica? En una aplicación donde casi todo es público (un sitio de lectura abierta), la política de respaldo que pide sesión obligaría a marcar `AllowAnonymous` casi en todo; Microsoft la recomienda «For a server-side app where most or all endpoints require authentication» (*Policy-based authorization*). Y no cubre lo que se sirve antes del middleware de autorización, como los archivos estáticos.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Sin política de respaldo, y una marca en cada controlador «para no olvidarse» | Política de respaldo con usuario identificado, y marcas sólo donde hace falta un nivel |
| Para que el ingreso funcione, se quita la política de respaldo | El ingreso lleva `[AllowAnonymous]`, y es lo único público junto con lo que se lista |
| Ninguna prueba dice qué es público | Una prueba lista lo público a propósito y se pone en rojo si cambia |

**Antipatrones.** Confundir la política por defecto con la de respaldo y configurar la que no se usa. Marcar un controlador entero `[AllowAnonymous]` para abrir una sola acción. Probar el seguro por defecto sólo con un endpoint marcado: un endpoint con `[Authorize]` usa la política por defecto y no la de respaldo (*Policy-based authorization*), así que esa prueba no puede detectar la falla del paso 7 (criterio de esta guía, por la tabla de Microsoft; no se midió).

**Puntos clave.**
- De fábrica, un endpoint sin marcas no pide nada: la política de respaldo es `null`.
- Con una política de respaldo que pide usuario identificado, lo que nadie marcó pide sesión.
- Lo público se marca a propósito con `AllowAnonymous`, y una prueba lo lista.
- La política de respaldo no ve lo que se sirve antes del middleware de autorización.

#### 7. Anexo

**La lista de lo público a propósito.** Sin archivo propio: se llena aquí, una fila por endpoint público.

| Campo | Pregunta que lo completa |
| --- | --- |
| Endpoint | ¿Qué verbo y qué ruta? |
| Por qué es público | ¿Qué deja de funcionar si pide sesión? (el ingreso: nadie podría ingresar) |
| Desde cuándo y hasta cuándo | ¿Es público siempre o sólo en desarrollo, como el documento OpenAPI? |
| Qué expone | ¿Qué devuelve a quien no se identificó? ¿Algún dato del caso? |
| Prueba | ¿Qué prueba lo lista, y cuál se pone en rojo si alguien agrega otro? |

**Lista de verificación.**
- [ ] La política de respaldo pide usuario identificado (la prueba lee `FallbackPolicy`).
- [ ] Un endpoint sin marcar responde 401 sin cookie (la prueba hace el pedido).
- [ ] Lo público a propósito está listado en una prueba, con su motivo.
- [ ] Ningún controlador entero es `[AllowAnonymous]` para abrir una sola acción.

**Fuentes.** [Microsoft Learn, *Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) (actualizada el 2026-12-08); `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/SALIDA.md` (2026-12-09).

<a id="t-n3-4-3"></a>
### T-N3.4.3 Niveles como políticas

Marca PPS: esencial (niveles 1 y 2); niveles 3 y 4, sin marca PPS · Escenarios: E1, E2 · Ejemplos: EJ-N3.11 (AC, construido; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer y escribir la matriz nivel × operación del caso, a convertir sus columnas en políticas y sus niveles en roles, y a probarla celda por celda: cada celda con su respuesta, y un 403 en cada fila que escribe.

**Qué se necesita.** [T-N3.4.1](#t-n3-4-1), [T-N3.4.2](#t-n3-4-2) y la matriz de `Caso-De-Estudio.md` §6.

El Plan de Trabajo de la PPS define los niveles del organismo: el 1, «Consulta», con «Solo lectura»; el 2, «Carga de datos», con «Alta y modificación». Y fija la regla de dónde se comprueban: «Autorización siempre en el servidor», con el contraste del sistema de referencia, que «muestra acciones deshabilitadas que igual se ejecutan». Esta sección baja esas dos líneas a código: la matriz como documento, los niveles como roles, las columnas como políticas, el primer administrador y las cuentas de ejemplo, y el recorrido con `curl` con una cuenta de cada nivel.

#### 2. Definición

**¿Cómo se convierten «Solo lectura» y «Alta y modificación» en algo que el servidor compruebe?**

**Respuesta: con una matriz nivel × operación escrita antes del código, una política por columna que dice qué niveles la cumplen, y una prueba por celda.**

Resuelve que «quién puede qué» sea un documento que se revisa y no una suma de decisiones sueltas en el código. La matriz del caso está dada en `Caso-De-Estudio.md` §6: una fila por operación, una columna por nivel y otra para quien no se identificó; los niveles son acumulativos («el 2 puede todo lo del 1») y la matriz «vale igual para el panel y para la API, porque el panel pasa por la API». En EJ-N3.11 las columnas se vuelven dos políticas: `Lectura`, que cumplen los niveles 1, 2 y 4, y `AltaYModificacion`, que cumplen el 2 y el 4. **Qué no es:** ocultar el botón en la pantalla. El Plan de Trabajo da el malo con nombre: el sistema de referencia «muestra acciones deshabilitadas que igual se ejecutan». El bueno es que la API rechace con 403 aunque la pantalla muestre el botón; mostrar u ocultar acciones por nivel es de [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5), y no protege nada.

**¿Dónde se guarda el nivel de una cuenta, para que llegue al servidor en cada pedido sin consultarlo de nuevo?**

**Respuesta: como un rol del sistema de identidad: la cuenta queda unida a un rol, y al ingresar el rol viaja en la cookie como parte de la identidad.**

Resuelve que la política pueda decidir con lo que ya trae el pedido. En EJ-N3.11 los roles son `Consulta`, `Carga` y `Administrador`, uno por nivel que el caso construye; viven en las tablas `AspNetRoles` y `AspNetUserRoles`, que la migración `Cuentas` de EJ-N3.9 ya traía. **Qué no es:** el nivel acumulado en la cuenta. Una cuenta tiene un solo rol; lo acumulativo va en la política, que lista todos los roles que la cumplen. Darle a la cuenta de carga también el rol de consulta «para que lea» repite la regla en dos lugares.

**¿Qué usuarios que el Plan prevé quedan sin filas en la tabla de permisos del compromiso, y por qué?**

**Respuesta: los niveles 3 y 4: el Plan de Trabajo no los ubica en ningún bloque, y la matriz del caso no les da filas.**

El nivel 3, analista de priorización, figura «Previsto, sin funciones propias (Etapa 2)» (Plan de Trabajo de la PPS); el 4, administrador, «Por datos iniciales y procedimiento; pantalla en ampliación; resto en Etapas 1 y 2». En EJ-N3.11 el nivel 4 existe porque el primer arranque crea una cuenta con él, y como los niveles son acumulativos cumple las dos políticas; el 3 no tiene rol. **Qué no es:** una omisión del ejemplo. Es el alcance del caso (`Caso-De-Estudio.md` §6, «Lo que la matriz no cubre en esta versión»); qué hacen el 3 y el 4 lo decide la integración del proyecto.

```mermaid
flowchart LR
  subgraph Matriz
    L[Columna: leer] --> PL[Política Lectura]
    A[Columna: alta y modificación] --> PA[Política AltaYModificacion]
  end
  C1[Cuenta nivel 1<br/>rol Consulta] --> PL
  C2[Cuenta nivel 2<br/>rol Carga] --> PL
  C2 --> PA
  C4[Cuenta nivel 4<br/>rol Administrador] --> PL
  C4 --> PA
```

El artefacto que deja esta sección, la matriz probada celda por celda, es el que usa la pregunta siguiente: el nivel alcanza para dar de alta tramos, pero ¿alcanza para dar de alta **este** tramo? ([T-N3.4.4](#t-n3-4-4)).

Términos de apoyo: nivel de usuario, niveles acumulativos, primer arranque. La matriz nivel × operación ya está en el glosario del caso (`Marco-De-Referencia.md`, sección 9).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las tres filas del tramo que la API publica en este paso: consultar uno, consultar los de una ruta, dar de alta | C3: «Modificar un tramo» espera a que su endpoint se publique; su política ya existe (`AltaYModificacion`) |
| E2 | Las filas del bacheo usan las mismas dos políticas | Sus endpoints no están en esta cadena: sus celdas no se dan por medidas |
| E3 | No aplica: el técnico QGIS no tiene columna; sus permisos son los de su cuenta de base ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)) | Bloques 1 y 2 |
| E4 | En una base vacía, el primer arranque crea los roles y el administrador con el nivel 4; las cuentas de ejemplo, sólo en desarrollo | El directorio de claves compartido entre contenedores, en [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) |
| E5, E6 | No aplica: fuera del compromiso | — |
| E7 | La matriz se escribe como documento en la tarea 4 del Plan, que pide la «matriz de permisos por cuenta», antes del código; las políticas llegan después | — |

**En C1.** Con B, la matriz es un entregable de la tarea 4 del Plan y cada fila es un criterio de aceptación de su historia. Con C, la matriz va a la especificación como requisito y la verificación la recorre celda por celda ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N3.11 (AC, construido; ver la apertura).** Esta sección usa los roles de los niveles, el primer administrador, las cuentas de ejemplo, el 403 en el documento y el recorrido de punta a punta. Precondiciones: las de la apertura; el recorrido, con la base de la aplicación migrada en los dos contextos. Resultado esperado: el registro dice el nivel de cada cuenta creada; con `consulta`, la consulta da 200 y el alta 403; con `carga` y con `admin`, el alta pasa la autorización. Dónde: `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/`, `SALIDA.md` (pasos 5 y 10), en la revisión `aa7a889`.

**La matriz, en este paso.** La API publica tres operaciones del caso; las demás filas no tienen endpoint todavía y no hay política que probar.

| Operación | Nivel 1 · Consulta | Nivel 2 · Carga | Sin identificar | Prueba |
| --- | --- | --- | --- | --- |
| Consultar un tramo (`GET /api/tramos/{id}`) | 200 | 200 | 401 | `Consultar_un_tramo` |
| Consultar los tramos de una ruta (`GET /api/tramos?ruta=…`) | 200 | 200 | 401 | `Consultar_los_tramos_de_una_ruta` |
| Dar de alta un tramo (`POST /api/tramos`) | 403 | 201 | 401 | `Dar_de_alta_un_tramo` |

Las nueve celdas salieron así en el paso 5 de `SALIDA.md` ([T-N3.4.1](#t-n3-4-1), parte 4).

**`src/EJ-N3.11.Tramos.WebAPI/Cuentas/RolesDeLosNiveles.cs`**, completo. Crea los roles que falten y une una cuenta a su rol. Lo usan el primer arranque, las cuentas de ejemplo y las pruebas.

```csharp
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// Los niveles viven en la base de cuentas como roles de Identity (la tabla AspNetRoles, que la migración «Cuentas»
/// ya trae), y cada cuenta queda unida a uno (AspNetUserRoles). Estos dos pasos los usan el primer arranque, las
/// cuentas de ejemplo y las pruebas.
/// </summary>
public static class RolesDeLosNiveles
{
    /// <summary>Crea los roles de <see cref="Niveles.Todos"/> que falten. Pide un proveedor con ámbito.</summary>
    public static async Task CrearSiFaltanAsync(IServiceProvider servicios)
    {
        var roles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in Niveles.Todos)
            if (!await roles.RoleExistsAsync(rol))
                Comprobar(await roles.CreateAsync(new IdentityRole(rol)), $"el rol {rol}");
    }

    /// <summary>Crea una cuenta con su clave y la une a un rol. Si Identity rechaza algo, lanza con sus mensajes.</summary>
    public static async Task CrearCuentaAsync(UserManager<IdentityUser> cuentas, string usuario, string clave, string nivel)
    {
        var cuenta = new IdentityUser(usuario);
        Comprobar(await cuentas.CreateAsync(cuenta, clave), $"la cuenta «{usuario}»");
        Comprobar(await cuentas.AddToRoleAsync(cuenta, nivel), $"el nivel de «{usuario}»");
    }

    private static void Comprobar(IdentityResult resultado, string que)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException($"No se pudo crear {que}: "
                + string.Join(" ", resultado.Errors.Select(e => e.Description)));
    }
}
```

**`src/EJ-N3.11.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs`**, lo que cambia frente a EJ-N3.9 (el archivo completo está en [U-N3.3](#u-n3-3), [T-N3.3.3](#t-n3-3-3)): la cuenta inicial se crea con el nivel 4, y antes se crean los roles.

```diff
--- EJ-N3.9-Ingreso-Panel/src/EJ-N3.9.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs
+++ EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/Cuentas/PrimerAdministrador.cs
@@ -1,12 +1,13 @@
 using Microsoft.AspNetCore.Identity;
+using Tramos.Contracts.Cuentas;
 
 namespace Tramos.WebAPI.Cuentas;
 
 /// <summary>
-/// El primer arranque: si no hay ninguna cuenta y la configuración trae «AdministradorInicial», crea esa cuenta.
-/// El usuario y la clave salen de la configuración (en desarrollo, de las variables de entorno
-/// AdministradorInicial__Usuario y AdministradorInicial__Clave), nunca del repositorio. Si ya hay cuentas, no hace
-/// nada: la clave inicial deja de servir para crear otra. Las demás cuentas las crea quien administra.
+/// El primer arranque: si no hay ninguna cuenta y la configuración trae «AdministradorInicial», crea esa cuenta con
+/// el nivel 4 (Administrador). El usuario y la clave salen de la configuración (en desarrollo, de las variables de
+/// entorno AdministradorInicial__Usuario y AdministradorInicial__Clave), nunca del repositorio. Si ya hay cuentas, no
+/// hace nada: la clave inicial deja de servir para crear otra. Las demás cuentas las crea quien administra.
 /// </summary>
 public static class PrimerAdministrador
 {
@@ -28,14 +29,13 @@
             return false;
         }
 
+        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);
+
         // Identity guarda el hash de la clave, no la clave, y rechaza la que no cumple su política (largo, dígito,
         // mayúscula, minúscula y un signo, por omisión).
-        var resultado = await cuentas.CreateAsync(new IdentityUser(usuario), clave);
-        if (!resultado.Succeeded)
-            throw new InvalidOperationException("No se pudo crear el administrador inicial: "
-                + string.Join(" ", resultado.Errors.Select(e => e.Description)));
+        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, usuario, clave, Niveles.Administrador);
 
-        registro.LogInformation("Se creó la primera cuenta, «{Usuario}».", usuario);
+        registro.LogInformation("Se creó la primera cuenta, «{Usuario}», con el nivel {Nivel}.", usuario, Niveles.Administrador);
         return true;
     }
 }
```

**`src/EJ-N3.11.Tramos.WebAPI/Cuentas/CuentasDeEjemplo.cs`**, completo. Sólo en desarrollo, y sólo si la configuración trae `CuentasDeEjemplo__Clave` (fuera del repositorio, como enseña [U-N3.5](#u-n3-5)): una cuenta de nivel 1 y una de nivel 2 para recorrer la matriz a mano.

```csharp
using Microsoft.AspNetCore.Identity;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// Sólo en desarrollo: una cuenta de cada nivel del compromiso, para recorrer la matriz nivel × operación a mano.
/// «consulta» tiene el nivel 1 y «carga», el 2. La clave de las dos sale de la configuración
/// (CuentasDeEjemplo__Clave, fuera del repositorio); sin clave, no se crea nada. Una cuenta que ya existe no se toca.
/// Program.cs la llama sólo si el entorno es Development: en producción las cuentas las crea quien administra.
/// </summary>
public static class CuentasDeEjemplo
{
    public static readonly (string Usuario, string Nivel)[] Cuentas =
    [
        ("consulta", Niveles.Consulta),
        ("carga", Niveles.Carga),
    ];

    /// <summary>Devuelve cuántas cuentas creó.</summary>
    public static async Task<int> CrearSiFaltanAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        var clave = configuracion["CuentasDeEjemplo:Clave"];
        if (string.IsNullOrEmpty(clave))
            return 0;

        await using var ambito = servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var registro = ambito.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Tramos.Cuentas");
        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);

        var creadas = 0;
        foreach (var (usuario, nivel) in Cuentas)
        {
            if (await cuentas.FindByNameAsync(usuario) is not null)
                continue;
            await RolesDeLosNiveles.CrearCuentaAsync(cuentas, usuario, clave, nivel);
            registro.LogInformation("Cuenta de ejemplo «{Usuario}», con el nivel {Nivel}.", usuario, nivel);
            creadas++;
        }
        return creadas;
    }
}
```

**`src/EJ-N3.11.Tramos.WebAPI/OpenApi/SeguridadDeCadaOperacion.cs`**, lo que cambia frente a EJ-N3.9 (el *transformer* completo está en [U-N3.3](#u-n3-3)): en cada operación con política de nivel, el documento declara también la respuesta 403.

```diff
--- EJ-N3.9-Ingreso-Panel/src/EJ-N3.9.Tramos.WebAPI/OpenApi/SeguridadDeCadaOperacion.cs
+++ EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/OpenApi/SeguridadDeCadaOperacion.cs
@@ -5,9 +5,10 @@
 namespace Tramos.WebAPI.OpenApi;
 
 /// <summary>
-/// Transformer de operación: en cada operación que pide sesión, agrega el requisito «Sesion» y la respuesta 401.
-/// Sigue la misma regla que la API: todo pide sesión (la política por omisión de Program.cs) salvo lo marcado con
-/// AllowAnonymous. Así el documento dice, operación por operación, lo mismo que la API exige.
+/// Transformer de operación: en cada operación que pide sesión, agrega el requisito «Sesion» y la respuesta 401; en
+/// la que además pide una política por nivel, la respuesta 403. Sigue la misma regla que la API: todo pide sesión (la
+/// política de respaldo de Program.cs) salvo lo marcado con AllowAnonymous. Así el documento dice, operación por
+/// operación, lo mismo que la API exige.
 /// </summary>
 internal sealed class SeguridadDeCadaOperacion : IOpenApiOperationTransformer
 {
@@ -24,6 +25,14 @@
 
         operation.Responses ??= new OpenApiResponses();
         operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Sin identificar: falta la cookie de sesión o no es válida." });
+
+        var politicas = context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>()
+            .Select(a => a.Policy).Where(p => p is not null).Distinct().ToList();
+        if (politicas.Count > 0)
+            operation.Responses.TryAdd("403", new OpenApiResponse
+            {
+                Description = $"Identificado, sin permiso: el nivel de la cuenta no cumple {string.Join(" y ", politicas)}.",
+            });
         return Task.CompletedTask;
     }
 }
```

**`tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/ApiConBase.cs`**, lo que cambia frente a EJ-N3.9: los roles, la segunda cuenta (`consulta`, de nivel 1) y un cliente que ingresa con otra cuenta (`ClienteDe`).

```diff
--- EJ-N3.9-Ingreso-Panel/tests/EJ-N3.9.Tramos.WebAPI.Tests/Api/ApiConBase.cs
+++ EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/ApiConBase.cs
@@ -11,6 +11,7 @@
 using Tramos.Domain;
 using Tramos.Infrastructure.Persistence;
 using Tramos.Infrastructure.Persistence.Cuentas;
+using Tramos.WebAPI.Cuentas;
 
 namespace Tramos.WebAPI.Tests.Api;
 
@@ -25,14 +26,17 @@
 /// esté puesta. Sin la variable de las pruebas, quedan ignoradas, no fallan. Cada clase que hereda lleva la
 /// categoría «Base».
 ///
-/// La API pide sesión. Cada prueba parte también con una cuenta, «operador», cuya clave se inventa en cada corrida
-/// (no está escrita en ningún lado), y el cliente de las pruebas ingresa con ella: guarda la cookie y la manda sola.
+/// La API pide sesión y nivel. Cada prueba parte también con dos cuentas, cuya clave se inventa en cada corrida (no
+/// está escrita en ningún lado): «operador», de nivel 2 (Carga), y «consulta», de nivel 1 (Consulta). El cliente de
+/// las pruebas ingresa con «operador»: guarda la cookie y la manda sola. ClienteDe(...) ingresa con otra cuenta.
 /// </summary>
 public abstract class ApiConBase
 {
     public const string Variable = "ConnectionStrings__TramosPruebas";
     protected const string Operador = "operador";
     protected static readonly string ClaveDelOperador = $"Prueba-1{Guid.NewGuid():N}";
+    protected const string DeConsulta = "consulta";
+    protected static readonly string ClaveDeConsulta = $"Prueba-1{Guid.NewGuid():N}";
 
     private string _conexion = "";
     private WebApplicationFactory<Program> _fabrica = null!;
@@ -91,16 +95,26 @@
         await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
         await db.SaveChangesAsync();
 
-        // Las cuentas, en su esquema, con su propia migración; y la cuenta de las pruebas.
+        // Las cuentas, en su esquema, con su propia migración; los roles de los niveles y las dos cuentas de las pruebas.
         await ambito.ServiceProvider.GetRequiredService<CuentasDbContext>().Database.MigrateAsync();
+        await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);
         var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
-        var creada = await cuentas.CreateAsync(new IdentityUser(Operador), ClaveDelOperador);
-        Assert.That(creada.Succeeded, Is.True, string.Join(" ", creada.Errors.Select(e => e.Description)));
+        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, Operador, ClaveDelOperador, Niveles.Carga);
+        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, DeConsulta, ClaveDeConsulta, Niveles.Consulta);
 
         var ingreso = await Cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(Operador, ClaveDelOperador));
         Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), "el ingreso de la cuenta de las pruebas");
     }
 
+    /// <summary>Un cliente que ya ingresó con esa cuenta: guarda su cookie y no sigue redirecciones.</summary>
+    protected async Task<HttpClient> ClienteDe(string usuario, string clave)
+    {
+        var cliente = _fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
+        var ingreso = await cliente.PostAsJsonAsync("/api/cuentas/ingreso", new IngresoRequest(usuario, clave));
+        Assert.That((int)ingreso.StatusCode, Is.EqualTo(204), $"el ingreso de «{usuario}»");
+        return cliente;
+    }
+
     /// <summary>Cuántos tramos con ese código hay en la base, leído aparte de la API.</summary>
     protected async Task<int> TramosConCodigoAsync(string codigo)
     {
@@ -111,14 +125,18 @@
     }
 
     /// <summary>Un pedido HTTP: lo imprime, con la respuesta entera (estado, encabezados y cuerpo).</summary>
-    protected async Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
-        HttpMethod metodo, string ruta, string? json = null)
+    protected Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
+        HttpMethod metodo, string ruta, string? json = null) => PedirAsync(Cliente, metodo, ruta, json);
+
+    /// <summary>El mismo pedido, con otro cliente (otra cuenta, o ninguna).</summary>
+    protected static async Task<(HttpStatusCode Estado, HttpResponseMessage Respuesta, string Cuerpo)> PedirAsync(
+        HttpClient cliente, HttpMethod metodo, string ruta, string? json = null)
     {
         using var pedido = new HttpRequestMessage(metodo, ruta);
         if (json is not null)
             pedido.Content = new StringContent(json, Encoding.UTF8, "application/json");
 
-        var respuesta = await Cliente.SendAsync(pedido);
+        var respuesta = await cliente.SendAsync(pedido);
         var cuerpo = await respuesta.Content.ReadAsStringAsync();
 
         TestContext.Out.WriteLine($"> {metodo} {ruta}");
```

**Lo que salió en el documento** (paso 5, extracto): el 403 declarado en el alta.

```text
POST /api/tramos, 403: {
            "description": "Identificado, sin permiso: el nivel de la cuenta no cumple Lectura y AltaYModificacion."
          }
```

**De punta a punta, con una cuenta de cada nivel** (paso 10). La base de la aplicación se migró vacía, sin el conjunto de ejemplo: por eso el alta que la autorización acepta termina en el 422 del caso de uso («La ruta RN9999 no existe.»). El 201 está medido en las pruebas con base ([T-N3.4.1](#t-n3-4-1)). Las claves y el valor de cada cookie van tapados.

Antes de levantar la API, la base de la aplicación desde cero (`SALIDA.md`, paso 10; la `SALIDA.md` abrevia las tres órdenes, y aquí van completas, con el proyecto y el de arranque de su paso 2):

```bash
dotnet ef database drop --force --context TramosDbContext --project src/EJ-N3.11.Tramos.Infrastructure --startup-project src/EJ-N3.11.Tramos.WebAPI
dotnet ef database update --context TramosDbContext --project src/EJ-N3.11.Tramos.Infrastructure --startup-project src/EJ-N3.11.Tramos.WebAPI
dotnet ef database update --context CuentasDbContext --project src/EJ-N3.11.Tramos.Infrastructure --startup-project src/EJ-N3.11.Tramos.WebAPI
```

```text
$ ASPNETCORE_ENVIRONMENT=Development Sesion__DirectorioDeClaves=/tmp/claves AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<tapada> CuentasDeEjemplo__Clave=<tapada> dotnet run --project src/EJ-N3.11.Tramos.WebAPI --no-build --no-launch-profile --urls http://localhost:5071 &
(la API responde en http://localhost:5071)

### 10.1 Sin identificar: la consulta y el alta
$ curl -s -i "http://localhost:5071/api/tramos?ruta=RN9999"
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:35 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-4ed561692e8957da5b2f28d584326913-fe33c19105ed1ceb-00"}
[rc=0]

$ curl -s -i -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ef2017460d769bf2a543662e126067be-17263f81725a2099-00"}
[rc=0]

### 10.2 «consulta»: el ingreso, la sesión, la consulta y el alta
$ curl -s -i -c consulta.txt -H "Content-Type: application/json" -d '{"usuario":"consulta","clave":"<tapada>"}' http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly


[rc=0]

$ curl -s -b consulta.txt http://localhost:5071/api/cuentas/sesion
{"usuario":"consulta"}
[rc=0]

$ curl -s -o /dev/null -w "%{http_code}" -b consulta.txt "http://localhost:5071/api/tramos?ruta=RN9999"
200
[rc=0]

$ curl -s -i -b consulta.txt -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-1420aaccb70e989d8fd6461bad653a14-8af4f19a9fa892f1-00"}
[rc=0]

### 10.3 «carga»: el ingreso, la sesión, la consulta y el alta
$ curl -s -i -c carga.txt -H "Content-Type: application/json" -d '{"usuario":"carga","clave":"<tapada>"}' http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=<tapada>; path=/; samesite=lax; httponly


[rc=0]

$ curl -s -b carga.txt http://localhost:5071/api/cuentas/sesion
{"usuario":"carga"}
[rc=0]

$ curl -s -o /dev/null -w "%{http_code}" -b carga.txt "http://localhost:5071/api/tramos?ruta=RN9999"
200
[rc=0]

$ curl -s -i -b carga.txt -X POST -H "Content-Type: application/json" -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 11:22:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN9999 no existe.","traceId":"00-15b5e0f268dc2e5f71da493eac0ec85a-150e49d368842dab-00"}
[rc=0]

(…)
### 10.5 El registro de la API
$ grep -A1 -E "Tramos.Cuentas|^warn|Microsoft.Hosting.Lifetime" /tmp/api.log   (el registro completo trae además cada orden SQL de EF Core: 339 líneas)
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin», con el nivel Administrador.
info: Tramos.Cuentas[0]
      Cuenta de ejemplo «consulta», con el nivel Consulta.
info: Tramos.Cuentas[0]
      Cuenta de ejemplo «carga», con el nivel Carga.
```

Sin identificar, 401 en la consulta y en el alta. `consulta` (nivel 1): ingreso 204, consulta 200, alta **403**. `carga` (nivel 2): ingreso 204, consulta 200, y el alta pasa la autorización y llega al caso de uso. La cuenta `admin` (nivel 4, paso 10.4 de `SALIDA.md`) da lo mismo que `carga`. Con este recorrido, repetido ante otra persona, quedan mostrados los criterios 1 y 4 de HC-7 y el 2 en la parte del tramo; la del bacheo se muestra cuando se publique su endpoint.

**El panel recibe el rol y todavía no lo usa.** El ingreso lo emite la API, así que la cookie que el panel reenvía ya trae el rol. Mostrar «sin permiso» y la vista por nivel es de EJ-N4.12, en [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5): allí se mide el criterio 3 de HC-7.

#### 5. Preguntas guía

- ¿Tiene cada celda de tu matriz su respuesta probada, y cada fila que escribe su 403? ¿Por qué una fila de consulta no puede tener 403? ¿Qué filas no pueden probarse todavía, y por qué?
  *Pista:* [T-N3.4.3, parte 2](#t-n3-4-3), la primera pregunta; la matriz, en `Caso-De-Estudio.md` §6; las celdas medidas, en «Lo que salió» (paso 5) de [T-N3.4.1](#t-n3-4-1); lo que falta publicar, en la parte 3.
- Si la pantalla le muestra a un nivel 1 el botón de alta, ¿qué responde la API? ¿Qué prueba lo afirma?
  *Pista:* [T-N3.4.3, parte 2](#t-n3-4-3), el «Qué no es» de la primera pregunta; la prueba, en `MatrizNivelPorOperacionTests.cs` ([T-N3.4.1, parte 4](#t-n3-4-1)).
- Agregá a la matriz la fila «Modificar un tramo» con la política que ya existe: ¿qué cambia en el controlador cuando se publique su endpoint, y qué en `Program.cs`?
  *Pista:* las marcas de `TramosController.cs` y las políticas de `Program.cs`, en [T-N3.4.1, parte 4](#t-n3-4-1); la fila E1 de la parte 3 de [T-N3.4.3](#t-n3-4-3).
- ¿Cuándo no aplica? A los niveles 3 y 4, que no tienen filas en la matriz del compromiso; y a lo que no pasa por la API, como QGIS, cuyos permisos son los de su cuenta de base.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El botón de alta se oculta al nivel 1 y la API acepta su pedido | La API responde 403 al nivel 1 aunque la pantalla muestre el botón (Plan de Trabajo de la PPS) |
| La cuenta de carga tiene los roles `Carga` y `Consulta` | Una cuenta, un rol; la política `Lectura` lista los roles que leen |
| La matriz vive en la cabeza de quien escribió el controlador | La matriz es un documento con una prueba por celda |
| El administrador se crea con una clave escrita en el código | El primer arranque lo crea con usuario y clave de la configuración, fuera del repositorio |

**Antipatrones.** Probar sólo el camino feliz de cada nivel (el 200 del 1 y el 201 del 2) y no el 403. Inventar filas para los niveles 3 y 4 que el caso no tiene. Dejar las cuentas de ejemplo activas fuera de desarrollo.

**Puntos clave.**
- La matriz nivel × operación se escribe antes del código y se prueba celda por celda.
- Una columna de la matriz es una política; un nivel es un rol; una cuenta tiene un rol.
- Lo acumulativo va en la política, no en los roles de la cuenta.
- El 403 del servidor es la protección; ocultar el botón no lo es.
- Los niveles 3 y 4 no tienen filas en el compromiso.

#### 7. Anexo

**La matriz nivel × operación.** Sin archivo propio: se comenta aquí, como la da `Caso-De-Estudio.md` §6.

| Campo | Pregunta que lo completa |
| --- | --- |
| Operación | ¿Qué hace, en palabras de la historia (HC-…)? ¿La API la publica en esta versión? Si no, «No existe» |
| Una columna por nivel | ¿Qué responde a una cuenta de ese nivel? «Sí» (200 al leer, 201 al crear) o 403 |
| Sin identificar | ¿Qué responde sin sesión? (401; o pública a propósito, con su motivo, [T-N3.4.2](#t-n3-4-2)) |
| Historia | ¿Qué historia pide la fila, y qué criterio la comprueba? |
| Política | ¿Qué política protege la fila? ¿Es la misma para todas las filas de la columna? |
| Prueba | ¿Qué prueba afirma cada celda, y cuál se pone en rojo si se borra la política? |

La tabla de decisión 401 / 403 de [U-N3.3](#u-n3-3) ([T-N3.3.1](#t-n3-3-1), parte 7) dejó la columna «Identificado, sin permiso» para esta unidad: se llena con la columna del nivel 1 de esta matriz.

**Lista de verificación.**
- [ ] Cada operación que la API publica tiene su fila, y cada fila su historia.
- [ ] Cada celda tiene su prueba; cada fila que escribe tiene su 403, probado con un cuerpo válido.
- [ ] Una política por columna, con los roles que la cumplen.
- [ ] Ninguna cuenta tiene dos roles.
- [ ] El primer arranque crea los roles y el administrador desde la configuración.
- [ ] El documento OpenAPI declara el 403 en cada operación con política de nivel.

**Fuentes.** [Microsoft Learn, *Role-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0) (actualizada el 2026-12-04); [Microsoft Learn, *Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) (actualizada el 2026-12-08); `Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/SALIDA.md` (2026-12-09); `01-Marco-De-Referencia/Caso-De-Estudio.md` §3 (HC-7) y §6.

<a id="t-n3-4-4"></a>
### T-N3.4.4 Autorización por recurso

Marca PPS: opcional (el Plan no la pide) · Escenarios: E1; E6 sólo en el ejemplo · Ejemplos: EJ-N3.12 (AC, construido; opcional; la regla es ILUSTRATIVA)

#### 1. Resumen ejecutivo

**Qué se aprende.** A responder una pregunta que el nivel no responde, «¿puede esta cuenta tocar **este** registro?», con `IAuthorizationService.AuthorizeAsync` y el recurso, dentro de la acción, después de leerlo.

**Qué se necesita.** [T-N3.4.1](#t-n3-4-1) a [T-N3.4.3](#t-n3-4-3) y EJ-N3.11.

Las políticas de [T-N3.4.3](#t-n3-4-3) miran a la persona: su rol. Hay preguntas que necesitan además el dato: «¿esta reserva es tuya?», en el ejemplo del laboratorio, «no se puede responder mirando el token, porque la respuesta depende de un dato que está en la base de datos» (`TAUTH`). El caso de estudio no tiene una regla así: su matriz es por nivel. Para mostrar la técnica, EJ-N3.12 inventa una (ILUSTRATIVA): cada cuenta de carga trabaja en una zona, y sólo da de alta tramos en las rutas de su zona. La aplicación del caso no la usa, y los ejemplos que siguen parten de EJ-N3.11, no de éste.

#### 2. Definición

**¿Este registro está dentro de lo que este usuario puede tocar?**

**Respuesta: eso lo responde la autorización por recurso: la acción carga el dato y le pregunta al servicio de autorización con el dato y una política cuyo manejador compara a la persona con el recurso.**

Resuelve las reglas que dependen de un dato que no viene en la identidad. Microsoft explica por qué el atributo no alcanza: «Attribute evaluation occurs before data binding and before execution of any method that loads a resource. Declarative authorization with an `[Authorize]` attribute doesn't suffice for resource-based authorization. Instead, the app must invoke a custom authorization method—an approach known as *imperative authorization*» ([*Resource-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0), actualizada el 2026-12-08). El método es `AuthorizeAsync(ClaimsPrincipal user, object resource, string policyName)`, que «Checks if a user meets a specific authorization policy for a specified resource» (*Policy-based authorization*). **Qué no es:** una política de nivel con otro nombre. La de nivel se evalúa antes de la acción y no conoce el dato; la de recurso se evalúa en la acción, después de leerlo. Las dos conviven: en EJ-N3.12 el nivel 1 recibe 403 antes de que la acción lea la ruta. **Tampoco es validación:** si la ruta no existe, no hay recurso que autorizar, y responde el caso de uso con su 422.

**¿Quién hace la comparación entre la persona y el dato, y cómo sabe la política que se cumplió?**

**Respuesta: un manejador del requisito, que recibe la identidad y el recurso y llama a `context.Succeed(requirement)` sólo si se cumple; si nadie lo llama, la política falla.**

Resuelve que la regla quede escrita en una clase y no repartida en cada acción. «When AuthorizationHandlerContext.Succeed is called with the IAuthorizationRequirement, the policy is met» (*Policy-based authorization*); un manejador «isn't required to handle failures generally, as other handlers for the same requirement may succeed» (*Policy-based authorization*, «What should a handler return?»). **Qué no es:** la respuesta HTTP. El manejador sólo dice sí o no; el 403 lo devuelve la acción, con `Forbid()`, cuando la respuesta es no. Si la acción pregunta y no hace caso de la respuesta, la regla no existe (parte 4, falla provocada).

```mermaid
sequenceDiagram
  participant C as Cuenta de carga (zona 1)
  participant A as Acción Alta
  participant B as Base
  participant S as IAuthorizationService
  C->>A: POST /api/tramos (RH00010010)
  Note over A: el nivel ya pasó (atributo)
  A->>B: ¿de qué zona es la ruta RH0001?
  B-->>A: zona 2
  A->>S: AuthorizeAsync(User, zona 2, "MismaZona")
  S-->>A: no
  A-->>C: 403 (Forbid)
```

El laboratorio de Lab-Documentos señala por qué este tema se olvida: la comprobación «necesariamente ocurre **después** de cargar el recurso, dentro del código de la operación», y «Un endpoint que carga por identificador y devuelve sin comprobar titularidad pasa cualquier prueba del camino feliz» (`TAUTH`, `L200`). Y deja abierta una decisión que este ejemplo toma: ante el fallo, «responder `403` es informativo y confirma que `r-8842` existe; responder `404` no confirma nada» (`TAUTH`). EJ-N3.12 responde 403, porque la ruta y su zona no son secretas para una cuenta que ya puede leerlas (criterio de este ejemplo). El artefacto que deja esta sección, una regla por recurso con su prueba que usa el dato de otro, es el que usa la pregunta siguiente: si el panel no pasa por la API, ¿quién comprueba todo esto? ([T-N3.4.5](#t-n3-4-5)).

Términos de apoyo: recurso, autorización imperativa, *claim* de la cuenta (en el código del ejemplo, la clase `Reclamos` reúne los nombres de los *claims*: «reclamo» es su traducción).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo con una regla por zona (ILUSTRATIVA: el caso no la tiene) | C3: fuera del compromiso; opcional |
| E2 | La misma técnica serviría para «sólo el bacheo de mis tramos», si el caso la pidiera | — |
| E6 | La revisión en oficina por zona es el escenario donde una regla así tendría sentido; aquí sólo se ilustra | Extensión `X` |
| E3, E4, E5, E7 | No aplica: ninguno pide una regla por registro | — |

En C1 no hay diferencia de mecanismo. Con B o con C, una regla por recurso necesita primero una historia que la pida; sin ella, no se construye en el proyecto.

#### 4. Ejemplos concretos

**EJ-N3.12 (AC, construido; opcional; la regla es ILUSTRATIVA).** Demuestra que una regla que depende del dato se resuelve en la acción, con `AuthorizeAsync` y el recurso, y que convive con la política de nivel. La regla de la zona es inventada (el caso de estudio no fija un dueño por registro); el código y su salida son medidos. Precondiciones: las de EJ-N3.11, de la que es copia; ninguna migración nueva (la zona es un *claim* de la cuenta, en la tabla `AspNetUserClaims`, que ya venía). En el conjunto de ejemplo, `RN9999` es de la zona 1 y `RH0001`, de la zona 2; en las pruebas, `operador` (nivel 2) trabaja en la zona 1. Resultado esperado, medido: 197 pruebas en verde con base (126 sin base); la cuenta de la zona 1 da de alta en `RN9999` (201) y no en `RH0001` (403, sin escribir); una cuenta de carga sin zona, 403; el administrador, sin zona, 201 en cualquiera; el nivel 1, 403 antes de mirar el recurso; una ruta que no existe, 422. Dónde: `Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09), en la revisión `aa7a889`.

**`src/EJ-N3.12.Tramos.WebAPI/Autorizacion/MismaZona.cs`**, completo: el recurso, el requisito y su manejador.

```csharp
using Microsoft.AspNetCore.Authorization;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Autorizacion;

/// <summary>
/// El recurso que se autoriza: la zona de la ruta a la que va el tramo. La acción la lee de la base y se la pasa a
/// IAuthorizationService.AuthorizeAsync junto con la política «MismaZona».
/// </summary>
public sealed record ZonaDelRecurso(int ZonaId);

/// <summary>El requisito de la política «MismaZona»: no tiene datos; la regla está en su manejador.</summary>
public sealed class MismaZonaRequirement : IAuthorizationRequirement;

/// <summary>
/// La regla, ILUSTRATIVA (el caso de estudio no la tiene): una cuenta da de alta tramos sólo en las rutas de su zona,
/// la que dice su reclamo «zona». El administrador (nivel 4) no tiene zona: puede en todas. Si el manejador no llama
/// a Succeed, la política falla y la acción responde 403.
/// </summary>
public sealed class MismaZonaHandler : AuthorizationHandler<MismaZonaRequirement, ZonaDelRecurso>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, MismaZonaRequirement requirement, ZonaDelRecurso recurso)
    {
        if (context.User.IsInRole(Niveles.Administrador)
            || context.User.FindFirst(Reclamos.Zona)?.Value == recurso.ZonaId.ToString())
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
```

**`src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs`**, lo que cambia frente a EJ-N3.11: el controlador recibe el puerto de rutas y el servicio de autorización; el alta lee la zona de la ruta y pregunta antes del caso de uso.

```diff
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/Controllers/TramosController.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
@@ -1,10 +1,12 @@
 using Microsoft.AspNetCore.Authorization;
 using Microsoft.AspNetCore.Mvc;
+using Tramos.Application;
 using Tramos.Application.AltaDeTramo;
 using Tramos.Application.Lectura;
 using Tramos.Contracts;
 using Tramos.Contracts.Cuentas;
 using Tramos.Domain;
+using Tramos.WebAPI.Autorizacion;
 
 namespace Tramos.WebAPI.Controllers;
 
@@ -23,12 +25,17 @@
     private readonly AltaDeTramoHandler _alta;
     private readonly ObtenerTramoPorIdHandler _obtener;
     private readonly IConsultaDeTramos _consulta;
+    private readonly IConsultaDeRutas _rutas;
+    private readonly IAuthorizationService _autorizacion;
 
-    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta)
+    public TramosController(AltaDeTramoHandler alta, ObtenerTramoPorIdHandler obtener, IConsultaDeTramos consulta,
+        IConsultaDeRutas rutas, IAuthorizationService autorizacion)
     {
         _alta = alta;
         _obtener = obtener;
         _consulta = consulta;
+        _rutas = rutas;
+        _autorizacion = autorizacion;
     }
 
     /// <summary>
@@ -39,6 +46,17 @@
     [Authorize(Policy = Politicas.AltaYModificacion)]
     public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
     {
+        // Por recurso (ILUSTRATIVO): ¿la ruta del tramo es de la zona de esta cuenta? Un [Authorize] no lo puede
+        // responder, porque corre antes de la acción y no conoce la ruta. Primero se lee el recurso, después se
+        // pregunta. Si la ruta no existe o el código es inválido, no hay recurso: decide el caso de uso, con su 422.
+        var zona = await ZonaDeLaRutaAsync(request.Codigo, ct);
+        if (zona is not null)
+        {
+            var permiso = await _autorizacion.AuthorizeAsync(User, new ZonaDelRecurso(zona.Value), Politicas.MismaZona);
+            if (!permiso.Succeeded)
+                return Forbid();   // identificado, con el nivel, y sin permiso sobre este recurso: 403
+        }
+
         Guid id;
         try
         {
@@ -71,6 +89,18 @@
         return Ok(tramos.Select(AResponse).ToList());
     }
 
+    private async Task<int?> ZonaDeLaRutaAsync(string? codigo, CancellationToken ct)
+    {
+        try
+        {
+            return await _rutas.ZonaDeAsync(CodigoDeTramo.Crear(codigo).Ruta, ct);
+        }
+        catch (DomainException)
+        {
+            return null;   // un código inválido no tiene ruta: lo rechaza el caso de uso
+        }
+    }
+
     // Entrada: del contrato al Command. Quien llama decide estos cuatro datos; el Id lo pone el sistema.
     // El código puede faltar: el caso de uso lo exige y responde 422.
     private static AltaDeTramoCommand ACommand(AltaDeTramoRequest request) => new(
```

**`Program.cs`, `Niveles.cs` y la zona de la cuenta**, lo que cambia frente a EJ-N3.11: la política `MismaZona` con su requisito, el registro del manejador, el nombre del *claim* `zona` y el paso que lo guarda en la cuenta.

```diff
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/Program.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.WebAPI/Program.cs
@@ -5,6 +5,7 @@
 using Tramos.Application.Lectura;
 using Tramos.Contracts.Cuentas;
 using Tramos.Infrastructure;
+using Tramos.WebAPI.Autorizacion;
 using Tramos.WebAPI.Cuentas;
 using Tramos.WebAPI.OpenApi;
 
@@ -69,7 +70,11 @@
 builder.Services.AddAuthorizationBuilder()
     .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
     .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
-    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
+    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan))
+    // Por recurso: la política no mira sólo a la persona sino también el recurso, que le pasa la acción. La regla está
+    // en su manejador, que se registra en el contenedor.
+    .AddPolicy(Politicas.MismaZona, politica => politica.AddRequirements(new MismaZonaRequirement()));
+builder.Services.AddSingleton<IAuthorizationHandler, MismaZonaHandler>();
 
 // El documento OpenAPI declara el esquema de la cookie y, en cada operación que la pide, el requisito y su 401.
 builder.Services.AddOpenApi(opciones =>
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.Contracts/Cuentas/Niveles.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.Contracts/Cuentas/Niveles.cs
@@ -35,9 +35,22 @@
     /// <summary>Dar de alta y modificar: la cumplen los niveles 2 y 4. El nivel 1 recibe 403.</summary>
     public const string AltaYModificacion = "AltaYModificacion";
 
+    /// <summary>
+    /// Por recurso (ILUSTRATIVO: el caso de estudio no tiene esta regla): la ruta del tramo es de la zona de la cuenta.
+    /// No se aplica con [Authorize]: hace falta el recurso, y el recurso se lee en la acción.
+    /// </summary>
+    public const string MismaZona = "MismaZona";
+
     /// <summary>Los roles que cumplen «Lectura».</summary>
     public static readonly string[] QuienesLeen = [Niveles.Consulta, Niveles.Carga, Niveles.Administrador];
 
     /// <summary>Los roles que cumplen «AltaYModificacion».</summary>
     public static readonly string[] QuienesCargan = [Niveles.Carga, Niveles.Administrador];
 }
+
+/// <summary>Los datos de la cuenta que viajan en la cookie, además del nombre y el rol.</summary>
+public static class Reclamos
+{
+    /// <summary>La zona en la que carga una cuenta de nivel 2 (ILUSTRATIVO). Una cuenta sin zona no da de alta.</summary>
+    public const string Zona = "zona";
+}
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/Cuentas/RolesDeLosNiveles.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.WebAPI/Cuentas/RolesDeLosNiveles.cs
@@ -1,3 +1,4 @@
+using System.Security.Claims;
 using Microsoft.AspNetCore.Identity;
 using Tramos.Contracts.Cuentas;
 
@@ -20,11 +21,15 @@
     }
 
     /// <summary>Crea una cuenta con su clave y la une a un rol. Si Identity rechaza algo, lanza con sus mensajes.</summary>
-    public static async Task CrearCuentaAsync(UserManager<IdentityUser> cuentas, string usuario, string clave, string nivel)
+    public static async Task CrearCuentaAsync(UserManager<IdentityUser> cuentas, string usuario, string clave, string nivel,
+        int? zona = null)
     {
         var cuenta = new IdentityUser(usuario);
         Comprobar(await cuentas.CreateAsync(cuenta, clave), $"la cuenta «{usuario}»");
         Comprobar(await cuentas.AddToRoleAsync(cuenta, nivel), $"el nivel de «{usuario}»");
+        // La zona, como reclamo de la cuenta (la tabla AspNetUserClaims): al ingresar, viaja en la cookie.
+        if (zona is not null)
+            Comprobar(await cuentas.AddClaimAsync(cuenta, new Claim(Reclamos.Zona, zona.Value.ToString())), $"la zona de «{usuario}»");
     }
 
     private static void Comprobar(IdentityResult resultado, string que)
```

**El puerto que da la zona de una ruta** (`Application`) y su implementación (`Infrastructure`), lo que se suma: la acción no le pregunta a la base directamente, sino a un puerto de Application, como en [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5).

```diff
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.Application/IConsultaDeRutas.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.Application/IConsultaDeRutas.cs
@@ -8,4 +8,7 @@
 {
     /// <summary>¿Existe la ruta con este código (por ejemplo, RN9999)?</summary>
     Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default);
+
+    /// <summary>¿De qué zona es la ruta con este código? null si la ruta no existe.</summary>
+    Task<int?> ZonaDeAsync(string codigoDeRuta, CancellationToken ct = default);
 }
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeRutas.cs
+++ EJ-N3.12-Autorizacion-Por-Recurso/src/EJ-N3.12.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeRutas.cs
@@ -19,6 +19,10 @@
     public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
         _context.Rutas.AnyAsync(r => r.Codigo == codigoDeRuta, ct);
 
+    /// <summary>La zona de una ruta, o null si no existe. La pide la autorización por recurso del alta.</summary>
+    public Task<int?> ZonaDeAsync(string codigoDeRuta, CancellationToken ct = default) =>
+        _context.Rutas.Where(r => r.Codigo == codigoDeRuta).Select(r => (int?)r.ZonaId).SingleOrDefaultAsync(ct);
+
     /// <summary>Las rutas de una zona, ordenadas por código.</summary>
     public async Task<IReadOnlyList<Ruta>> DeLaZonaAsync(int zonaId, CancellationToken ct = default) =>
         await _context.Rutas
```

**`tests/EJ-N3.12.Tramos.WebAPI.Tests/Api/AutorizacionPorRecursoTests.cs`**, completo. La prueba que importa es la segunda: usa la ruta de **otra** zona, que es la que el camino feliz nunca prueba (`TAUTH`).

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// La autorización por recurso (ILUSTRATIVA: el caso de estudio no tiene esta regla). «operador» es de nivel 2 en la
/// zona 1: carga en RN9999 (zona 1) y no en RH0001 (zona 2). El nivel le alcanza en las dos; lo que cambia es el
/// recurso, y eso sólo se sabe después de leer la ruta.
/// </summary>
[Category("Base")]
[TestFixture]
public class AutorizacionPorRecursoTests : ApiConBase
{
    private static readonly string ClaveDeOtras = $"Prueba-1{Guid.NewGuid():N}";

    private static string Alta(string codigo) =>
        $$"""{"codigo":"{{codigo}}","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}""";

    private async Task CrearCuentaAsync(string usuario, string nivel, int? zona)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await RolesDeLosNiveles.CrearCuentaAsync(cuentas, usuario, ClaveDeOtras, nivel, zona);
    }

    [Test]
    public async Task Alta_en_una_ruta_de_su_zona_201()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RN9999 es de la zona 1");
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(201));
    }

    [Test]
    public async Task Alta_en_una_ruta_de_otra_zona_403_sin_escribir()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RH0001 es de la zona 2");
        var (estado, respuesta, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RH00010010"));

        Assert.That((int)estado, Is.EqualTo(403));
        Assert.That(respuesta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That(await TramosConCodigoAsync("RH00010010"), Is.EqualTo(0));
    }

    [Test]
    public async Task Una_cuenta_de_carga_sin_zona_403()
    {
        await CrearCuentaAsync("sin-zona", Niveles.Carga, zona: null);
        using var cliente = await ClienteDe("sin-zona", ClaveDeOtras);
        TestContext.Out.WriteLine("# sin-zona (nivel 2, sin zona) · RN9999");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(403));
    }

    [Test]
    public async Task El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera()
    {
        await CrearCuentaAsync("admin", Niveles.Administrador, zona: null);
        using var cliente = await ClienteDe("admin", ClaveDeOtras);
        TestContext.Out.WriteLine("# admin (nivel 4) · RH0001, zona 2");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RH00010010"));

        Assert.That((int)estado, Is.EqualTo(201));
    }

    [Test]
    public async Task El_nivel_1_recibe_403_antes_de_mirar_el_recurso()
    {
        using var cliente = await ClienteDe(DeConsulta, ClaveDeConsulta);
        TestContext.Out.WriteLine("# consulta (nivel 1) · RN9999, zona 1");

        var (estado, _, _) = await PedirAsync(cliente, HttpMethod.Post, "/api/tramos", Alta("RN99990040"));

        Assert.That((int)estado, Is.EqualTo(403));
    }

    [Test]
    public async Task Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422()
    {
        TestContext.Out.WriteLine("# operador (nivel 2, zona 1) · RN1234 no existe");
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", Alta("RN12340010"));

        Assert.That((int)estado, Is.EqualTo(422));
    }
}
```

**Lo que salió** (paso 5 de `SALIDA.md`, tal cual):

```text
### 5. Lo que imprimen las pruebas de la autorización por recurso
$ dotnet test tests/EJ-N3.12.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~AutorizacionPorRecursoTests --logger console;verbosity=normal
Test run for /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/tests/EJ-N3.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
# operador (nivel 2, zona 1) · RH0001 es de la zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-9787953b59fbf956440ca5b7e2b03396-bbc7eebab390bebc-00"}


# operador (nivel 2, zona 1) · RN9999 es de la zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/607c0aa7-b7f5-4cef-8d48-0a210fd15883


# admin (nivel 4) · RH0001, zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/edb62cf1-d4c1-45fa-954b-b402ee1f7f37


  Passed Alta_en_una_ruta_de_otra_zona_403_sin_escribir [1 s]
  Passed Alta_en_una_ruta_de_su_zona_201 [289 ms]
  Passed El_administrador_no_tiene_zona_y_da_de_alta_en_cualquiera [477 ms]
# consulta (nivel 1) · RN9999, zona 1
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-2a1ce0f14969836d4025cbe568b28fcc-7e8af0daa83c0a86-00"}


# sin-zona (nivel 2, sin zona) · RN9999
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 403 Forbidden
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-c31b65b1ec68818c8e992e272a13ae06-f62711cd686f12ac-00"}


# operador (nivel 2, zona 1) · RN1234 no existe
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-6265323d51fcbf3fcb8b005637f8facf-62ad3a46792f79ee-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_nivel_1_recibe_403_antes_de_mirar_el_recurso [301 ms]
  Passed Una_cuenta_de_carga_sin_zona_403 [348 ms]
  Passed Una_ruta_que_no_existe_no_es_un_recurso_y_responde_el_caso_de_uso_422 [233 ms]

Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 4.1344 Seconds
[rc=0]
```

**Falla provocada: la acción pregunta y no hace caso de la respuesta** (paso 6). Se borran las dos líneas que devuelven el 403:

```text
$ sed -i /if (!permiso.Succeeded)/,+1d src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
$ diff /tmp/TramosController.cs.original src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
56,57d55
<             if (!permiso.Succeeded)
<                 return Forbid();   // identificado, con el nivel, y sin permiso sobre este recurso: 403
[rc=1]
(…)
# operador (nivel 2, zona 1) · RH0001 es de la zona 2
> POST /api/tramos
> {"codigo":"RH00010010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 201 Created
< Location: http://localhost/api/tramos/b488cd75-c370-4bc5-8e38-c9b49580cdc7
(…)
  Failed Alta_en_una_ruta_de_otra_zona_403_sin_escribir [1 s]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(403))
  Expected: 403
  But was:  201
(…)
  Failed Una_cuenta_de_carga_sin_zona_403 [364 ms]
  Error Message:
     Assert.That((int)estado, Is.EqualTo(403))
  Expected: 403
  But was:  201
(…)
Test Run Failed.
Total tests: 6
     Passed: 4
     Failed: 2
```

La orden que la pone en rojo y la que la deshace (`SALIDA.md`, paso 6):

```bash
dotnet test tests/EJ-N3.12.Tramos.WebAPI.Tests --filter "FullyQualifiedName~AutorizacionPorRecursoTests" --logger "console;verbosity=normal" -v q
cp /tmp/TramosController.cs.original src/EJ-N3.12.Tramos.WebAPI/Controllers/TramosController.cs
```

Compila con 0 errores, la acción sigue preguntando, y la cuenta de la zona 1 **da de alta en la zona 2** (201); la cuenta sin zona, también. Nada avisa: lo detecta la prueba que usa el dato de otro.

#### 5. Preguntas guía

- ¿Qué prueba usa el registro de otra persona (aquí, la ruta de otra zona)? Si no existe, ¿qué detectaría la falla del paso 6?
  *Pista:* `AutorizacionPorRecursoTests.cs`, en la parte 4 de [T-N3.4.4](#t-n3-4-4), y la falla del paso 6.
- ¿Dónde se llama `AuthorizeAsync` con el recurso, y qué hace la acción cuando la respuesta es no?
  *Pista:* [T-N3.4.4, parte 2](#t-n3-4-4), «¿Quién hace la comparación entre la persona y el dato…?»; `TramosController.cs` de EJ-N3.12, en la parte 4.
- Si la ruta no existe, ¿por qué responde 422 y no 403? ¿Qué pasaría si la acción respondiera 403 sin recurso?
  *Pista:* lo que imprime el paso 5 para `RN1234`, en la parte 4 de [T-N3.4.4](#t-n3-4-4); la diferencia entre los dos códigos, en [T-N3.3.1, parte 2](#t-n3-3-1).
- ¿Cuándo no aplica? Mientras el caso no fije un dueño por registro: la matriz del compromiso es por nivel, y esta regla es ILUSTRATIVA. Una regla por recurso sin historia que la pida es código que nadie pidió.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un `[Authorize(Policy = "MismaZona")]` sobre la acción, que no conoce el recurso | `AuthorizeAsync(User, recurso, "MismaZona")` en la acción, después de leer el dato |
| La acción compara `User.FindFirst("zona")` con la zona en un `if` propio | La regla está en el manejador; la acción sólo pregunta y obedece |
| Se pregunta y se sigue igual | Si `Succeeded` es falso, `Forbid()` antes del caso de uso |
| Sólo se prueba la cuenta con su propia zona | Se prueba con la zona de otra cuenta, sin zona, y con el nivel que no alcanza |

**Antipatrones.** Usar la regla por recurso para lo que es nivel (lo que vale para todos los registros va en la política de nivel). Confundir «no existe» con «no es tuyo»: con un recurso que no existe no hay nada que autorizar. Dejar la regla ILUSTRATIVA en la aplicación del caso.

**Puntos clave.**
- El atributo se evalúa antes de leer el dato: no puede responder «¿este registro?».
- La acción lee el recurso, pregunta con `AuthorizeAsync` y devuelve 403 si la respuesta es no.
- Las políticas de nivel y de recurso conviven: primero el nivel, después el recurso.
- La prueba que importa usa el dato de otra persona.
- La regla de la zona de EJ-N3.12 es ILUSTRATIVA: el caso no la tiene.

#### 7. Anexo

Plantilla comentada de una regla por recurso:

```csharp
// ¿Qué dato hace falta para decidir, y cuándo se conoce? (después de leerlo: no va en el atributo)
public sealed record ElRecurso(/* ¿qué campo se compara? */);

// ¿Qué condición tiene que cumplir quien llama respecto de ese dato?
public sealed class LaRegla : IAuthorizationRequirement;

public sealed class LaReglaHandler : AuthorizationHandler<LaRegla, ElRecurso>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, LaRegla requirement, ElRecurso recurso)
    {
        // ¿Quién la cumple siempre (por ejemplo, el nivel 4)? ¿Qué dato de la identidad se compara con el recurso?
        // Sólo se llama a Succeed si se cumple; si no, la política falla.
        return Task.CompletedTask;
    }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Recurso | ¿Qué dato decide, y de dónde lo lee la acción? |
| Requisito y manejador | ¿Qué compara el manejador, y quién la cumple siempre? |
| Dónde se pregunta | ¿En qué acción, después de leer qué? ¿Antes del caso de uso? |
| Qué se responde | ¿403 o 404 ante el fallo? (`TAUTH`: es una decisión) |
| Prueba | ¿Qué prueba usa el dato de otra persona? |

**Lista de verificación.**
- [ ] La regla tiene una historia que la pide; si no, va como ILUSTRATIVA y fuera de la aplicación.
- [ ] El manejador está registrado en el contenedor.
- [ ] La acción devuelve `Forbid()` cuando la respuesta es no.
- [ ] Hay una prueba con el dato de otra persona, y otra sin el dato en la identidad.
- [ ] Un recurso que no existe no se responde con 403.

**Fuentes.** [Microsoft Learn, *Resource-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0) (actualizada el 2026-12-08); [Microsoft Learn, *Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) (actualizada el 2026-12-08); `TAUTH`, [Lab-Documentos, *Autenticación y autorización*, en `19fa5b9`](https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md), L194, L196, L200, L204; `Ejemplos/01-Clean/EJ-N3.12-Autorizacion-Por-Recurso/SALIDA.md` (2026-12-09).

<a id="t-n3-4-5"></a>
### T-N3.4.5 La misma política en el panel

Marca PPS: opcional (condicionado: el ADR pone el panel en el mismo proceso que Application) · Escenarios: E1, E2 · Ejemplos: ninguno (en la variante de los ejemplos lo cubre EJ-N3.11; el panel, EJ-N4.12 en [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A saber quién comprueba el nivel según cómo se conecte el panel: si consume la API, las políticas de [T-N3.4.3](#t-n3-4-3) lo cubren; si llama a los casos de uso en el mismo proceso, la misma política tiene que aplicarse en el panel, con su prueba negativa.

**Qué se necesita.** [T-N3.4.3](#t-n3-4-3) y el ADR de [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7) con las dos variantes.

El Plan de Trabajo de la PPS pide «Autorización siempre en el servidor», y su referencia [8] es «Microsoft Learn, autenticación y autorización en Blazor». En los ejemplos de esta guía el panel consume la API por *loopback*, con la cookie de la persona ([U-N3.3](#u-n3-3), [T-N3.3.2](#t-n3-3-2)): todo pedido del panel pasa por los endpoints y sus políticas, y este tema no agrega nada. Pero es una decisión de los ejemplos, que se asienta como ADR; el proyecto puede elegir la otra variante, y entonces cambia quién comprueba.

#### 2. Definición

**Si el panel llama al caso de uso sin pasar por la API, ¿quién comprueba el nivel?**

**Respuesta: el panel mismo, con la misma política que protege la API, puesta en el componente o en el caso de uso, y con su prueba negativa.**

Con el panel en el mismo proceso, el pedido no pasa por los endpoints y las políticas del controlador no lo ven. Microsoft aplica las políticas a los componentes con el mismo atributo: «Apply policies to Razor components using the `[Authorize]` attribute with the policy name», con la forma `@attribute [Authorize(Policy = "CustomerServiceMember")]` (*Policy-based authorization*, «Apply policies to Razor components»). Como `Niveles.cs` está en `Contracts`, el panel puede nombrar las mismas políticas, `Politicas.AltaYModificacion`, y los mismos roles que las cumplen, `Politicas.QuienesCargan`, sin repetir la lista de niveles. Pero nombrar no es registrar: en EJ-N3.11 las políticas se registran en el `Program.cs` de la API ([T-N3.4.1](#t-n3-4-1), parte 4), y el panel es otra aplicación, con su propio `Program.cs`, donde esa línea no corre. El `Program.cs` del panel tiene que registrarlas también, con la misma llamada a `AddPolicy` sobre las constantes de `Contracts`, o las dos aplicaciones llaman a una misma extensión que las registra; es un criterio de esta guía, SIN VERIFICAR, porque no hay ejemplo construido de esta variante. Si la comprobación va en el caso de uso, `Application` no puede usar ASP.NET Core (la regla de dependencias de [U-N1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)): el caso de uso pide un puerto, una interfaz propia del tipo «¿quien llama puede dar de alta?», y el panel lo implementa con `IAuthorizationService` y la misma política (criterio de esta guía, SIN VERIFICAR). **Qué no es:** la vista por nivel. Mostrar u ocultar el botón según el nivel es de [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5), y no protege nada ([T-N3.4.3](#t-n3-4-3), parte 2). Aquí la pregunta es quién rechaza la operación, no quién la muestra.

En la variante de los ejemplos, la respuesta es la API: el criterio 3 de HC-7 dice «recibe la misma negativa, porque el panel pasa por la API» (`Caso-De-Estudio.md` §3). El artefacto que deja esta sección es una decisión anotada en el ADR: quién comprueba el nivel en la variante elegida, y con qué prueba.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Si el panel está en el mismo proceso, la página de alta del tramo lleva la política de alta | En la variante de los ejemplos, la protege la API |
| E2 | Igual para el alta del bacheo | — |
| E3 a E7 | No aplica: ninguno depende de cómo se conecta el panel | — |

En C1 no hay diferencia: con B o con C, la variante la decide el ADR de la tarea 3 del Plan, que pide «justificar la plataforma con fuentes oficiales y ADR».

#### 4. Ejemplos concretos

**Ejemplos: ninguno propio.** En la variante de los ejemplos, el panel pasa por la API, y el rechazo lo prueba EJ-N3.11 ([T-N3.4.1](#t-n3-4-1)). La negativa vista desde el panel (el nivel 1 intenta un alta y recibe la misma respuesta) es EJ-N4.12, en [U-N4.5](Arquitectura-NET-Clean-4-Panel.md#u-n4-5), con su `SALIDA.md`. La variante con el panel en el mismo proceso no tiene ejemplo construido en esta guía: si el ADR del proyecto la elige, la política en el componente y su prueba negativa quedan A CONSTRUIR en ese proyecto.

#### 5. Preguntas guía

- ¿Qué variante eligió el ADR de tu proyecto? Con esa variante, ¿qué pieza devuelve la negativa al nivel 1?
  *Pista:* las dos variantes, en [T-N3.4.5, parte 2](#t-n3-4-5), y el ADR de [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7). Cuál eligió tu proyecto lo dice tu ADR, no esta guía.
- Si el panel está en el mismo proceso: ¿qué componente o qué caso de uso lleva la política, cuál es su prueba negativa, y es la misma política que protege la API?
  *Pista:* [T-N3.4.5, parte 2](#t-n3-4-5), la respuesta de su pregunta, y la lista de verificación de la parte 7. No hay ejemplo propio (parte 4): la prueba negativa sigue el modelo de `MatrizNivelPorOperacionTests.cs` ([T-N3.4.1](#t-n3-4-1)).
- ¿Cuándo no aplica? Cuando el panel consume la API, como en la variante de los ejemplos: lo cubre [T-N3.4.3](#t-n3-4-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Panel en el mismo proceso y la política sólo en el controlador | La misma política, registrada también en el `Program.cs` del panel, en el componente o, por un puerto, en el caso de uso, con su prueba negativa |
| El panel define su propia regla de niveles | El panel nombra las políticas de `Contracts` |
| «El botón no aparece, así que está protegido» | El rechazo lo da el servidor, en cualquier variante |

**Antipatrones.** Cambiar de variante sin revisar quién comprueba el nivel. Escribir la prueba del panel sólo con el nivel que puede.

**Puntos clave.**
- Si el panel consume la API, la API comprueba el nivel y este tema no agrega nada.
- Si el panel llama al caso de uso en el mismo proceso, la misma política va en el panel, con su prueba negativa.
- La vista por nivel no es autorización.

#### 7. Anexo

**La fila del ADR sobre la autorización.** Sin archivo propio: se agrega a la plantilla del ADR de [U-N1.7](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-7).

| Campo | Pregunta que lo completa |
| --- | --- |
| Variante | ¿El panel consume la API o llama a Application en el mismo proceso? |
| Quién comprueba | ¿Qué pieza rechaza a quien no tiene el nivel? |
| Qué política | ¿Es la misma que la de la API? ¿Dónde está definida? |
| Prueba negativa | ¿Qué prueba hace la operación con el nivel que no alcanza? |

**Lista de verificación.**
- [ ] El ADR dice qué variante se eligió y quién comprueba el nivel.
- [ ] En la variante del mismo proceso, cada componente o caso de uso que escribe lleva la política y su prueba negativa.
- [ ] Ninguna regla de nivel está escrita dos veces: los dos `Program.cs` registran las políticas con las constantes de `Contracts`.

**Fuentes.** [Microsoft Learn, *Policy-based authorization in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0), «Apply policies to Razor components» (actualizada el 2026-12-08); `01-Marco-De-Referencia/Caso-De-Estudio.md` §3 (HC-7).

<a id="u-n3-5"></a>
## U-N3.5 Secretos y configuración

Marca PPS: esencial (la cadena de conexión: «Contraseñas fuera del repo») · la clave de firma del token Bearer y su clase de opciones, sin fuente en el Plan

**Qué es.** Desde [U-N3.3](#u-n3-3), la API del caso necesita para arrancar valores que no pueden estar en el repositorio: la contraseña de la base, que viaja dentro de la cadena de conexión; la clave del primer administrador; y las claves con que se cifra la cookie de la sesión. Hasta ahora llegaban como variables de entorno que alguien escribía a mano en cada corrida. Esta unidad decide cuáles de esos valores son secretos, dónde viven en la computadora de desarrollo y dónde fuera de ella, cómo los lee el código sin saber de dónde vienen y cómo se comprueba que un clon del repositorio no trae ninguno. La clave de firma de un token, la otra forma de la credencial ([T-N3.3.2](#t-n3-3-2)), entra como contraste, sin fuente en el Plan.

**Para quién.** El practicante de cualquier perfil, y sobre todo el del perfil C (acceso y trazabilidad), que configura la API del esqueleto. Sirve a las porciones del tramo (E1) y del bacheo (E2), que corren sobre la misma API; a la cuenta propia del técnico (E3), cuya contraseña es otro secreto; y a la demostración en otra computadora (E4), donde el clon llega sin secretos. Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Sacar del repositorio los secretos de la API del caso, guardarlos en Secret Manager en desarrollo y pasarlos por variables de entorno fuera de él, leer la cadena de conexión con una clase de opciones validada al arrancar, y demostrar con la API corriendo que en «otra computadora» no arranca hasta que le llega la cadena, y entonces sí. Se comprueba con un clon limpio sin secretos que arranca con los valores del entorno, que es el punto 4 de la definición de terminado del Plan de Trabajo de la PPS: «revisada (…), integrada, y el sistema levanta desde cero». Aquí, con las dos pruebas de los secretos de EJ-N3.14 en verde y los pasos 7.4 y 7.5 de su `SALIDA.md` repetidos ante un compañero (sus órdenes, en [T-N3.5.2, parte 4](#t-n3-5-2)).

**Qué hay que saber antes.**
- [T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6) (guía 1, configuración y opciones): de dónde saca el arranque sus valores, en qué orden de prioridad y qué es el entorno (`Development`, `Production`). Esta unidad parte de ahí.
- [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (guía 1, ciclos de vida): las opciones se registran en el contenedor como cualquier servicio.
- [U-N3.3](#u-n3-3) (guía 1, autenticación): la API, las cuentas y la cookie de EJ-N3.9, de la que este ejemplo es copia; y el anillo de claves de la sesión.
- [T-N3.2.4](#t-n3-2-4) (guía 1, el token de prueba): la clave de firma que usa el token de EJ-N3.6.
- [T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3) (complemento de Entorno, secretos y `.gitignore`): qué no entra al repositorio, qué es una variable de entorno y por qué una clave que entró queda en la historia. Esta unidad no lo repite.

**Ejemplo base: EJ-N3.14 (AC, construido).** Atraviesa las tres secciones; cada una lo nombra y usa una parte.
- **Qué demuestra:** dónde viven la contraseña de la base y la clave del primer administrador para que no queden en el repositorio. En desarrollo, en Secret Manager, fuera de la carpeta del proyecto; en un contenedor o en otra computadora, en variables de entorno. El código no sabe de dónde vienen. Si la cadena de conexión no llegó por ningún lado, la API no arranca y el mensaje dice dónde va (medido sin la clave del primer administrador en la configuración; con ella y sin la cadena, ver [T-N3.5.3](#t-n3-5-3), parte 4). Una prueba revisa que ningún archivo de configuración versionado tenga un secreto.
- **Precondiciones:** la carpeta de EJ-N3.9 ([U-N3.3](#u-n3-3)), de la que es copia; el SDK de .NET 10 (`mcr.microsoft.com/dotnet/sdk:10.0.403`) y, para las pruebas con base y los pasos 7.2 a 7.5, `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído con `docker image inspect` el 2026-12-09). Las claves de la corrida se inventaron antes de empezar (la de la base, con `openssl rand`) y se guardaron fuera del repositorio: no aparecen en ninguna captura.
- **Qué suma:** el `UserSecretsId` de la API; la cadena de conexión como clase de opciones (`OpcionesDeLaBase`), validada al arrancar; dos pruebas, una que comprueba que sin la cadena la API no arranca y otra que revisa los `appsettings*.json` de `src/`; y una fábrica de la API para las pruebas que no abren la base. El panel no cambia.
- **Paquetes:** ninguno nuevo. Microsoft Learn ubica la validación en un paquete propio: «The `ValidateDataAnnotations` extension method is defined in the Microsoft.Extensions.Options.DataAnnotations NuGet package» ([Microsoft Learn, *Options pattern - .NET*](https://learn.microsoft.com/en-us/dotnet/core/extensions/options), actualizada el 2026-12-02; en adelante, *Options pattern*). En la API de EJ-N3.14 no hubo que agregarlo: la compilación no pidió ningún paquete (`SALIDA.md`, «Qué se corrió»). Que ese paquete, Secret Manager y las opciones lleguen con el marco de ASP.NET Core que ya usa la API es la lectura de esa medida, no una cita: SIN VERIFICAR.
- **Resultado esperado, medido:** 124 pruebas en verde sin base y 173 con base; tres fallas provocadas: una cadena de conexión en `appsettings.Development.json` (la prueba se pone en rojo y nombra la clave), la misma API fuera de desarrollo y la misma API en «otra computadora» (en las dos, no arranca y dice dónde va la cadena; en ninguna de las dos llegó la clave del primer administrador). Repetidas en la misma máquina después de guardar los secretos (paso 7.1), 3 de las 5 pruebas sin base de la API quedan en rojo ([T-N3.5.3](#t-n3-5-3), parte 4).
- **Dónde:** `Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09), en la revisión `aa7a889`.

**Temas.** [T-N3.5.1 Qué es un secreto](#t-n3-5-1) · [T-N3.5.2 Variables de entorno y Secret Manager](#t-n3-5-2) · [T-N3.5.3 Opciones tipadas](#t-n3-5-3)

<a id="t-n3-5-1"></a>
### T-N3.5.1 Qué es un secreto

Marca PPS: esencial · la parte de los tokens, sin fuente en el Plan · Escenarios: E1, E2, E3, E4, E7 · Ejemplos: EJ-N3.14 (AC, construido; ver la apertura); EJ-N3.8 (E, el «malo»; ver [T-N3.3.2](#t-n3-3-2)); EJ-N3.13 (Ext pendiente; sin fuente en el Plan)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer, entre los valores que la aplicación necesita para arrancar, cuáles son secretos, y a comprobar que el repositorio no trae ninguno.

**Qué se necesita.** [T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6) (la configuración y sus fuentes) y [U-N3.3](#u-n3-3) (las cuentas y la cookie de EJ-N3.9).

La API del caso no arranca sólo con su código: necesita la dirección de la base y su contraseña, el usuario y la clave del primer administrador, la carpeta donde guarda las claves de la sesión. Todos son configuración, y todos cambian de una computadora a otra. Pero no todos se pueden publicar. La diferencia no está en cuánto cambian, sino en qué gana quien los lee. Esta sección da la pregunta que separa unos de otros, el inventario de los secretos del caso y la prueba que convierte «contraseñas fuera del repo» en algo que se comprueba.

#### 2. Definición

**¿Qué dato, si se filtra, permite fabricar tokens válidos o entrar a la base?**

**Respuesta: un secreto: un valor que le da a quien lo conoce un acceso que el sistema reserva para otros.**

Resuelve qué valores no pueden viajar con el código. Microsoft lo dice sin matices: «Never store passwords or other sensitive data in source code or configuration files» ([Microsoft Learn, *Safe storage of app secrets in development*](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0), actualizada el 2026-12-04; en adelante, *App secrets*). En el caso hay cuatro, y cada uno abre algo distinto:
- **La contraseña de la base,** dentro de la cadena de conexión (el texto con el servidor, la base, el usuario y la contraseña con que la API se conecta). Quien la tiene entra a la base directamente, sin pasar por la API ni por sus niveles.
- **La clave del primer administrador.** Quien la tiene ingresa al panel con esa cuenta.
- **El anillo de claves de la sesión** ([T-N3.3.2](#t-n3-3-2)). Con él se cifra la cookie; quien lo tiene puede fabricar una cookie que la API acepte. Lo dice el comentario de `Program.cs` de EJ-N3.9 y EJ-N3.14 («quien tiene las claves puede fabricar una sesión»): es criterio del ejemplo, que se sigue de cómo funciona la cookie, y no se midió fabricando una.
- **La clave de firma de un token** (sin fuente en el Plan: el panel del caso no usa tokens). En EJ-N3.6 la prueba firma sus propios tokens con la clave que conoce, y la API los acepta; un token firmado con otra clave da 401, «The signature key was not found» ([T-N3.3.2](#t-n3-3-2), parte 4). Eso es «fabricar tokens válidos»: no hace falta robar un token, alcanza con la clave.

**Qué no es:** cualquier valor que cambia entre computadoras. La dirección de la API que usa el panel (`Api:Direccion`), los niveles de registro, el nombre de usuario del administrador o el `UserSecretsId` del proyecto cambian o configuran, pero leerlos no le da acceso a nadie: pueden ir en `appsettings.json`, versionado. Tampoco es lo mismo que una clave débil: una clave larga y aleatoria sigue siendo un secreto, y una clave fácil de recordar ni siquiera sirve como clave de firma: «human-memorizable passwords MUST NOT be directly used as the key to a keyed-MAC algorithm such as "HS256"» ([RFC 8725, *JSON Web Token Best Current Practices*, §3.5](https://www.rfc-editor.org/rfc/rfc8725.html#section-3.5), febrero de 2020). HS256 es el algoritmo de firma con clave compartida que usa el token de prueba de EJ-N3.6.

**¿Cómo se comprueba que lo que baja otra computadora no trae ninguno de esos valores?**

**Respuesta: revisando el clon limpio con una prueba que falla si algún archivo de configuración versionado tiene un secreto, y buscando las claves reales en la carpeta.**

Un **clon limpio** es el repositorio tal como lo baja una computadora que nunca lo tuvo: sólo lo que está en sus commits, sin los archivos que cada uno genera o guarda en su máquina. Resuelve que el criterio del Plan de Trabajo de la PPS, «Contraseñas fuera del repo», sea algo que se comprueba y no una promesa: en EJ-N3.14, la prueba `Ningun_appsettings_de_src_tiene_secretos` recorre los `appsettings*.json` de `src/`, los aplana con «:» entre secciones, como los lee la configuración, y falla si una clave nombra `ConnectionStrings`, `Clave`, `Password` o `Secret`, o si un valor contiene `Password=` (su código está en [T-N3.5.2](#t-n3-5-2), donde se la ve fallar). **Qué no es:** un buscador de secretos completo. La prueba mira sólo los archivos de configuración de `src/`; una constante en el código C#, como la de EJ-N3.8, no la ve (lectura del código de la prueba). Por eso la revisión se completa buscando cada clave real en la carpeta (paso 7.1 de EJ-N3.14). Tampoco es `.gitignore`: `.gitignore` evita que un archivo entre, y no dice nada de lo que ya está escrito en un archivo que sí entra ([T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3)).

Términos de apoyo: secreto, cadena de conexión, clon limpio, anillo de claves (ya definido en [T-N3.3.2](#t-n3-3-2)), clave de firma.

El artefacto de esta sección es el inventario de los secretos del caso: qué valor, qué acceso da y quién lo genera. La pregunta siguiente lo usa: ¿dónde vive cada uno, si no es en el repositorio? ([T-N3.5.2](#t-n3-5-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La API del alta del tramo necesita la contraseña de la base y el anillo de claves; el panel sólo necesita la dirección de la API y la ruta del anillo, que no son secretas | C2: panel web; los secretos están en el servidor, nunca en el navegador |
| E2 | El alta del bacheo corre sobre la misma API: no suma secretos | — |
| E3 | La cuenta propia del técnico en la base ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)) tiene su contraseña: es un secreto de la misma clase, que tampoco entra al repositorio | C3: Bloques 1 y 2 |
| E4 | En otra computadora, el clon no trae ningún secreto: quien demuestra los pone en su máquina antes de arrancar ([T-N3.5.2](#t-n3-5-2)) | C3: el compromiso |
| E5, E6 | No aplica: son extensiones opcionales y no agregan secretos a la API del compromiso. La credencial en una app MAUI es de la guía 7 ([T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5)) | — |
| E7 | Antes de escribir código, el inventario de secretos entra como criterio de la tarea o de la especificación | C1: ver el párrafo siguiente |

En C1 cambia dónde se escribe el criterio, no el inventario. Con el desarrollo tradicional (B), la tarea «sacar los secretos del repositorio» lleva como criterio de aceptación la evaluación de esta unidad, un clon limpio sin secretos que arranca. Con SDD (C), el requisito «Contraseñas fuera del repo» va a la especificación, y la verificación revisa un clon limpio que levanta desde cero, el punto 4 de la definición de terminado (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N3.14 (AC; ver la apertura).** Lo que usa esta sección: el inventario y la búsqueda de las claves. El inventario está en el `README.md` del ejemplo y se copia tal cual:

| Valor | ¿Secreto? | Dónde vive |
| --- | --- | --- |
| `ConnectionStrings:Tramos` (lleva la contraseña de la base) | sí | Secret Manager en desarrollo; `ConnectionStrings__Tramos` en el contenedor |
| `AdministradorInicial:Clave` | sí | Secret Manager en desarrollo; `AdministradorInicial__Clave` en el contenedor |
| el contenido del directorio de claves de la sesión (quien lo tiene puede fabricar una sesión) | sí | fuera del repositorio; su ruta, `Sesion__DirectorioDeClaves`, no es secreta |
| `AdministradorInicial:Usuario`, `Api:Direccion`, los niveles de registro | no | pueden ir en `appsettings.json` |

Después de guardar las claves en Secret Manager (paso 7.1, que se ve entero en [T-N3.5.2](#t-n3-5-2)), se buscó cada clave real en la carpeta del ejemplo. `grep` devuelve 1 cuando no encuentra nada:

```text
$ find . -name secrets.json
rc=0 (ninguno en la carpeta del ejemplo)
$ grep -rlF "$CLAVE_BASE" . ; grep -rlF "$CLAVE_ADMIN" .
rc=1 y 1 (1 = ningún archivo de la carpeta tiene la clave)
```

Las claves de la corrida se inventaron antes de empezar, la de la base con `openssl rand -base64 18` (`SALIDA.md`, «Qué se corrió»). No son ILUSTRATIVAS ni se muestran: son secretos de esa corrida y se tapan en toda la salida.

**EJ-N3.8 (E, el «malo»; ver [T-N3.3.2](#t-n3-3-2)).** Lo que usa esta sección: dónde está la credencial. En el laboratorio público [Lab-E2E.WebBlazor, en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d), el usuario y la clave admitidos son dos constantes del código; su salida, en `Ejemplos/01-Clean/EJ-N3.8-Credencial-Fija-De-Laboratorio/SALIDA.md`, paso 1:

```text
$ grep -n Admitido src/WebBlazor.Login/Services/IdentityService.cs
18:    private const string IdentificadorAdmitido = "admin";
19:    private const string SecretoAdmitido = "admin";
30:        if (!string.Equals(identificador, IdentificadorAdmitido, StringComparison.Ordinal)
31:            || !string.Equals(secreto, SecretoAdmitido, StringComparison.Ordinal))
[rc=0]
```

Es un laboratorio, y lo dice: una sola credencial fija para mostrar el ingreso. Como modelo para el caso es el «malo»: quien lee el repositorio público ingresa. Y la prueba de EJ-N3.14 no lo detectaría, porque no lee código C#: hace falta la búsqueda del paso 7.1 o la revisión de un compañero.

**EJ-N3.13 (Ext pendiente; nivel: sin fuente en el Plan; ruta y revisión: A CONSTRUIR, al publicarse).** Todavía no está publicado en el repositorio público del laboratorio Lab-Documentos, así que nada de lo que sigue se puede comprobar hoy: queda SIN VERIFICAR para el lector hasta que se publique. Tal como se lo describe aquí, es la misma solución `RestApiJwt` de EJ-N3.7 ([T-N3.3.2](#t-n3-3-2)): un servicio que emite tokens y una API que los valida, con la clave de firma en el `appsettings.json` de cada uno, marcada con el prefijo `SOLO-DESARROLLO-…` para que nadie la tome por buena. Se cita para ver qué se simplifica en un laboratorio y qué no: la clave queda en un archivo versionado, pero con una marca que avisa, y las dos aplicaciones se niegan a arrancar si falta o es corta ([T-N3.5.3](#t-n3-5-3)). En el caso, la marca no alcanza: la clave sale del archivo.

#### 5. Preguntas guía

- ¿Qué valores de la configuración de la API del caso son secretos, y qué acceso da cada uno? *Pista:* la parte 2, primer bloque, y el inventario de la parte 4.
- Si un compañero pregunta si `Api:Direccion` o el `UserSecretsId` pueden ir al repositorio, ¿qué le pregunta usted al valor para decidir? *Pista:* el «qué no es» del primer bloque.
- ¿Trae algún secreto un clon limpio de su repositorio? ¿Con qué lo comprobó, y qué parte del repositorio no cubre esa comprobación? *Pista:* el segundo bloque de la parte 2 y lo que la prueba no ve de EJ-N3.8.
- ¿Por qué tener la clave de firma alcanza para hacerse pasar por cualquiera, sin robar ningún token? *Pista:* el último punto de la lista de la parte 2 y la salida de EJ-N3.6 en [T-N3.3.2](#t-n3-3-2).
- ¿Cuándo no aplica? Un valor de configuración que no da acceso a nada (una dirección, un nivel de registro, un nombre) no es secreto y puede quedar versionado. *Pista:* la última fila del inventario.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La credencial como constante en el código (EJ-N3.8) o la cadena de conexión con su contraseña en `appsettings.json` | Ningún valor secreto en el código ni en archivos de configuración versionados; el archivo trae sólo lo que no da acceso |
| «Contraseñas fuera del repo» como promesa del equipo | Una prueba que falla si un archivo de configuración versionado tiene un secreto, más la búsqueda de cada clave real en la carpeta |
| Tratar como secreto todo lo que cambia entre computadoras, y esconder la dirección de la API | Separar con una pregunta: ¿qué gana quien lo lee? |
| Una clave de firma fácil de recordar, «porque es de desarrollo» | Una clave aleatoria, generada con una herramienta, distinta en cada máquina |

**Antipatrones.** El valor «de prueba» que se versiona porque «total es local»: termina siendo la clave de todos, y queda en la historia ([T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3)). La misma contraseña en desarrollo y en el servidor: «Production secrets shouldn't be used for development or test» (*App secrets*). Confiar en que el repositorio es privado: el Plan pide las dos cosas, y una no reemplaza a la otra ([T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3)).

**Puntos clave.**
- Secreto es lo que da acceso a quien lo lee, no lo que cambia entre máquinas.
- En el caso hay cuatro: la contraseña de la base, la clave del primer administrador, el anillo de claves de la sesión y, sin fuente en el Plan, la clave de firma de un token.
- Un clon limpio sin secretos se comprueba con una prueba y con una búsqueda; ninguna de las dos sola alcanza.

#### 7. Anexo

**Plantilla comentada: el inventario de secretos.** No tiene archivo propio en la guía; va en el `README.md` del repositorio, como en EJ-N3.14.

| Campo | Pregunta que lo completa |
| --- | --- |
| Valor | ¿Qué clave de la configuración es, escrita con «:» como la lee el código? |
| ¿Secreto? | Si alguien lo lee en el repositorio, ¿qué puede hacer que antes no podía? Si la respuesta es «nada», no es secreto |
| Qué acceso da | ¿A qué entra, o qué fabrica, quien lo tiene: la base, una cuenta, una sesión, un token? |
| Quién lo genera | ¿Lo inventa cada integrante en su máquina, o lo entrega quien administra el servidor? |
| Dónde vive | ¿Dónde está en desarrollo y dónde fuera de él? Lo completa [T-N3.5.2](#t-n3-5-2) |

**Lista de verificación.**
- [ ] Cada valor de los `appsettings*.json` y de las variables que pide el `README.md` está en el inventario, con su respuesta a «¿secreto?».
- [ ] Ningún secreto está en el código ni en un archivo de configuración versionado.
- [ ] La prueba de la configuración versionada está en verde, y la búsqueda de cada clave real en la carpeta no encuentra nada.
- [ ] Ninguna clave de firma es una palabra que se pueda recordar.

**Fuentes.** [Microsoft Learn, *Safe storage of app secrets in development*](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) (actualizada el 2026-12-04; consultada el 2026-12-09); [RFC 8725, *JSON Web Token Best Current Practices*, §3.5](https://www.rfc-editor.org/rfc/rfc8725.html#section-3.5) (consultada el 2026-12-09); [Lab-E2E.WebBlazor, en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d) (EJ-N3.8); `Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/README.md` y `SALIDA.md`, `Ejemplos/01-Clean/EJ-N3.8-Credencial-Fija-De-Laboratorio/SALIDA.md` y `Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/SALIDA.md` (2026-12-09).

<a id="t-n3-5-2"></a>
### T-N3.5.2 Variables de entorno y Secret Manager

Marca PPS: esencial · Escenarios: E1, E2, E4 · Ejemplos: EJ-N3.14 (AC, construido; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar los secretos de la API en Secret Manager mientras se desarrolla, a pasarlos por variables de entorno fuera de la máquina de desarrollo, y a ver qué pasa cuando no llegan.

**Qué se necesita.** El inventario de [T-N3.5.1](#t-n3-5-1); el orden de las fuentes de la configuración y el entorno, de [T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6); una terminal.

Si el secreto no puede estar en el repositorio, tiene que estar en la computadora donde corre la aplicación, y la aplicación tiene que encontrarlo sin que nadie cambie el código. .NET ofrece dos lugares: Secret Manager, una herramienta de desarrollo que guarda los valores en la carpeta del usuario, y las variables de entorno del proceso, que existen en cualquier computadora y en cualquier contenedor. Esta sección muestra los dos con EJ-N3.14, mide que Secret Manager sólo se lee en desarrollo, y repite lo que le pasa a quien clona el repositorio en otra computadora: la API no arranca hasta que le llega la cadena por variable de entorno.

#### 2. Definición

**¿Dónde vive la clave de firma o la contraseña de la base para que no quede en el repositorio?**

**Respuesta: fuera del árbol del proyecto, en el entorno de quien corre la aplicación: en Secret Manager mientras se desarrolla, y en variables de entorno en un contenedor o en el servidor.**

Resuelve que el mismo código corra en todas las computadoras con valores que no viajan con él. «Environment variables are used to avoid storage of app secrets in code or in local configuration files» (*App secrets*). La configuración de .NET junta esas fuentes con las demás, y la de más prioridad gana ([T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6)): el código pide `ConnectionStrings:Tramos` y no sabe cuál de las fuentes se lo dio. **Qué no es:** `appsettings.json` ni `appsettings.Development.json`. Los dos están en la carpeta del proyecto y se versionan: «Never store secrets in a configuration file such as *appsettings.json*, which might get checked in to a source code repository» (*App secrets*). El nombre «Development» no los saca del repositorio. Tampoco es un archivo `.env` versionado: el `.env` local, que git ignora, es de [T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3).

```mermaid
flowchart LR
  SM["Secret Manager<br/>secrets.json en la carpeta del usuario<br/>(sólo en Development)"] --> CFG["Configuración<br/>ConnectionStrings:Tramos"]
  ENV["Variable de entorno<br/>ConnectionStrings__Tramos<br/>(cualquier entorno)"] --> CFG
  APP["appsettings*.json<br/>(versionados: sin secretos)"] --> CFG
  CFG --> OPC["OpcionesDeLaBase<br/>validada al arrancar"]
  CFG --> INF["AddInfrastructure<br/>(el contexto de la base)"]
```

El diagrama dice que hay tres orígenes posibles y un solo destino. Si la cadena está en dos fuentes, gana la de más prioridad: la variable de entorno pisa lo que dice Secret Manager, y Secret Manager pisa lo que dicen los `appsettings*.json` ([T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6)). En EJ-N3.14, los archivos versionados no la traen nunca.

**¿Dónde guarda el practicante, en su computadora, los valores que la API necesita mientras desarrolla, sin crear ningún archivo dentro del proyecto?**

**Respuesta: en Secret Manager (`dotnet user-secrets`), que los guarda en un archivo JSON de la carpeta del usuario, en una subcarpeta con el nombre del `UserSecretsId` del proyecto.**

Resuelve tener los secretos a mano al desarrollar sin que estén en el árbol del proyecto: «App secrets are stored in a separate location from the project tree» (*App secrets*). En Linux y macOS, el archivo es `~/.microsoft/usersecrets/<user_secrets_id>/secrets.json`; en Windows, `%APPDATA%\Microsoft\UserSecrets\<user_secrets_id>\secrets.json` (*App secrets*). La orden `dotnet user-secrets init` agrega al `.csproj` el elemento `UserSecretsId`, cuyo texto «is arbitrary, but is unique to the project» (*App secrets*): no es secreto, es el nombre de la carpeta, y se versiona. ASP.NET Core lee ese archivo solo, sin código: `WebApplication.CreateBuilder` «calls the `AddUserSecrets` method when the `EnvironmentName` property is `Development`» (*App secrets*). Medido en EJ-N3.14: con los valores guardados, la API arranca en `Development` (paso 7.3) y no arranca en `Production` en la misma máquina (paso 7.4); y `dotnet ef`, que toma la configuración del proyecto de arranque (`--startup-project`), también los encuentra, sin variable de entorno (paso 7.2). Esa orden no fijó `ASPNETCORE_ENVIRONMENT`; por qué lee igual Secret Manager, si la cita dice «sólo en `Development`», no lo explica la página de EF sobre la creación del contexto en tiempo de diseño: se midió, y el porqué queda SIN VERIFICAR. **Qué no es:** un almacén seguro. «Secret Manager doesn't encrypt the stored secrets and shouldn't be treated as a trusted store. It's for development purposes only» (*App secrets*). Medido: el archivo queda con permisos sólo del usuario (`-rw-------`, paso 7.1), y nada más lo protege.

**¿Cómo le llega un secreto a la API en una computadora donde nadie corrió `dotnet user-secrets`, como un contenedor o el servidor?**

**Respuesta: como una variable de entorno del proceso, con dos guiones bajos donde la clave tiene dos puntos: `ConnectionStrings__Tramos`.**

Resuelve que el valor llegue en cualquier entorno, también en `Production`, sin archivos. La sección anidada se escribe con `__` porque el `:` no anda en todas las terminales: «All platforms support the double underscore (`__`) syntax and automatically replace it with a colon (`:`)» (*App secrets*). Y la variable manda sobre lo anterior: «Environment variables override configuration values for all previously specified configuration sources» (*App secrets*). Medido en EJ-N3.14: en «otra computadora», sin Secret Manager, la API no arranca; con `ConnectionStrings__Tramos` en el entorno, arranca en `Production` y responde igual que en desarrollo (paso 7.5). **Qué no es:** un lugar cifrado. «Environment variables are commonly stored as plain, unencrypted text. If the machine or process is compromised, environment variables are accessible to untrusted parties» (*App secrets*). Tampoco es el almacén de producción que Microsoft recomienda: «Production secrets should be accessed through a controlled means like Azure Key Vault» (*App secrets*). El caso no lo usa. El Plan de Trabajo de la PPS pide código abierto: «Sin excepciones: lenguaje, marco de trabajo y librería de mapa». Un almacén de secretos de nube no es ninguna de las tres cosas; que quede fuera del compromiso es criterio de esta guía, no una regla del Plan. Cómo pasan las variables a los contenedores, con `compose.yaml`, es del complemento de Entorno ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)).

**Si viene de Spring.** Spring Boot resuelve lo mismo con su configuración externa: «Spring Boot lets you externalize your configuration so that you can work with the same application code in different environments. You can use a variety of external configuration sources including Java properties files, YAML files, environment variables, and command-line arguments» ([Spring Boot 4.2.0, *Externalized Configuration*](https://docs.spring.io/spring-boot/4.2/reference/features/external-config.html); en adelante, *Externalized Configuration*). `application.properties` ocupa el lugar de `appsettings.json`, y la variable de entorno reemplaza los puntos por guiones bajos: «`SPRING_CONFIG_NAME` instead of `spring.config.name`» (misma página).

Términos de apoyo: Secret Manager, `UserSecretsId`, entorno (`ASPNETCORE_ENVIRONMENT`, ya en [T-N1.10.6](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-6)), variable de entorno (ya en [T-N6.1.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-3)).

El artefacto de esta sección es la API del caso con sus secretos fuera del repositorio: en Secret Manager en desarrollo y en variables de entorno fuera de él. La pregunta siguiente lo usa: ¿cómo los lee el código sin saber de cuál de los dos vinieron, y cómo se entera a tiempo de que falta uno? ([T-N3.5.3](#t-n3-5-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | En desarrollo, la API del alta del tramo lee la contraseña de la base desde Secret Manager; el panel no guarda secretos propios | C2: panel web; la ruta del anillo de claves llega por variable de entorno al panel y a la API |
| E2 | El alta del bacheo usa la misma API y los mismos valores | — |
| E3 | No aplica a la API: el técnico se conecta desde QGIS con su cuenta; dónde guarda QGIS esa contraseña no lo mide esta guía (SIN VERIFICAR) | — |
| E4 | En otra computadora no hay Secret Manager: los secretos llegan por variables de entorno, y si falta la cadena, la API no arranca y dice dónde va | C3: el compromiso; el paso a contenedores es de [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5) |
| E5 a E7 | No aplica: no hay API que arranque (E5 y E6 son extensiones opcionales; E7 es la planificación, que usa el inventario de [T-N3.5.1](#t-n3-5-1)) | — |

En C1 no cambia el lugar de los secretos: con B o con C, el código y las órdenes son los mismos. Con C, la especificación nombra las variables que la aplicación espera, sin sus valores (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N3.14 (AC; ver la apertura).** Lo que usa esta sección: el `UserSecretsId`, los secretos en Secret Manager, la prueba de la configuración versionada y los tres arranques (desarrollo, fuera de desarrollo, otra computadora). Todo, desde la carpeta del ejemplo, con la contraseña de la base inventada una vez y guardada fuera del repositorio. Las órdenes son las del `README.md` del ejemplo:

```bash
CLAVE_BASE=$(openssl rand -base64 18)        # una por máquina; no se escribe en ningún archivo del repositorio

dotnet user-secrets set "ConnectionStrings:Tramos" "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" --project src/EJ-N3.14.Tramos.WebAPI
dotnet user-secrets set "AdministradorInicial:Usuario" admin --project src/EJ-N3.14.Tramos.WebAPI
dotnet user-secrets set "AdministradorInicial:Clave" '…' --project src/EJ-N3.14.Tramos.WebAPI   # mayúscula, minúscula, dígito y un signo
dotnet user-secrets list --project src/EJ-N3.14.Tramos.WebAPI

dotnet ef database update --context TramosDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI
dotnet ef database update --context CuentasDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI

Sesion__DirectorioDeClaves=~/claves-tramos dotnet run --project src/EJ-N3.14.Tramos.WebAPI --launch-profile http
```

La base corre en un contenedor con la misma contraseña (`-e POSTGRES_PASSWORD="$CLAVE_BASE"`), como en EJ-N3.9, y el SDK en otro, en la misma red y abierto en la carpeta del ejemplo. Las dos órdenes, desde la raíz del repositorio de guías, copiadas de «Qué se corrió» de `SALIDA.md`; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña. Si ya generaste la `CLAVE_BASE` arriba, no repitas su primera línea: una clave nueva no abre la base que se creó con la anterior.

```bash
CLAVE_BASE=$(openssl rand -base64 18)     # fuera del repositorio
docker run -d --rm --name ej-n3-14-pg -e POSTGRES_PASSWORD="$CLAVE_BASE" \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-14-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e CLAVE_BASE="$CLAVE_BASE" -e CLAVE_ADMIN='…' \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n3-14-pg   # al terminar
```

La contraseña del administrador se escribe donde va `'…'`: la elige quien corre el ejemplo.

En las capturas de los pasos 1 a 7.1, las líneas que empiezan con `$` muestran cada orden sin sus comillas, como las registra `SALIDA.md`; para correrlas, las órdenes con comillas son las del bloque del `README.md`, el primero de esta parte. Los pasos 7.3 a 7.5 se volvieron a tomar con las órdenes escritas tal como se corren, con sus comillas (`SALIDA.md`, corrida 2).

*Paso 1: `dotnet user-secrets init`.* Una sola vez por proyecto. Lo que cambió en el `.csproj` de la API (la herramienta escribe la línea; no se copia a mano):

```text
== 1. dotnet user-secrets init (10:58:26 UTC)
$ dotnet user-secrets init --project src/EJ-N3.14.Tramos.WebAPI
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Set UserSecretsId to '67b3051b-a8ed-4c55-952e-2cc0f03bbc24' for MSBuild project '/repo/Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/src/EJ-N3.14.Tramos.WebAPI/EJ-N3.14.Tramos.WebAPI.csproj'.
rc=0
$ diff (el .csproj antes y después)
1c1
< <Project Sdk="Microsoft.NET.Sdk.Web">
---
> ﻿<Project Sdk="Microsoft.NET.Sdk.Web">
30a31
>     <UserSecretsId>67b3051b-a8ed-4c55-952e-2cc0f03bbc24</UserSecretsId>
```

El primer cambio no se ve: la herramienta agregó al principio del archivo la marca BOM, un carácter invisible (`SALIDA.md`, paso 1). La compilación del paso 2 da 0 avisos y 0 errores. Dos líneas que aparecen en varias capturas, empezando por la de arriba, son ruido del contenedor y no del ejemplo (`SALIDA.md`): «An issue was encountered verifying workloads», del SDK, y, en los pasos 7.4 y 7.5, el aviso de Data Protection de que el directorio de claves `/tmp/claves` no persiste fuera del contenedor.

*Paso 7.1: los secretos en Secret Manager.* `list` muestra los valores; en la captura, las dos claves están tapadas. En `ls -l`, el dueño y el grupo del archivo se reemplazaron por «usuario grupo». Con `HOME=/tmp` dentro del contenedor, la carpeta del usuario es `/tmp`:

```text
== 7.1 Los secretos en Secret Manager (10:59:23 UTC)
$ dotnet user-secrets set "ConnectionStrings:Tramos" "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved ConnectionStrings:Tramos to the secret store.
rc=0
$ dotnet user-secrets set "AdministradorInicial:Usuario" admin --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved AdministradorInicial:Usuario to the secret store.
rc=0
$ dotnet user-secrets set "AdministradorInicial:Clave" "$CLAVE_ADMIN" --project src/EJ-N3.14.Tramos.WebAPI
Successfully saved AdministradorInicial:Clave to the secret store.
rc=0
$ dotnet user-secrets list --project src/EJ-N3.14.Tramos.WebAPI
ConnectionStrings:Tramos = Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=‹clave de la base, tapada›
AdministradorInicial:Usuario = admin
AdministradorInicial:Clave = ‹clave del administrador, tapada›
rc=0
$ ls -l ~/.microsoft/usersecrets/67b3051b-a8ed-4c55-952e-2cc0f03bbc24/
total 4
-rw------- 1 usuario grupo 238 Dec  9 10:59 secrets.json
$ find . -name secrets.json
rc=0 (ninguno en la carpeta del ejemplo)
$ grep -rlF "$CLAVE_BASE" . ; grep -rlF "$CLAVE_ADMIN" .
rc=1 y 1 (1 = ningún archivo de la carpeta tiene la clave)
```

*Paso 7.2: las migraciones, con la cadena de Secret Manager.* De cada orden, la orden y sus últimas líneas:

```text
(dotnet tool restore: rc=0)
$ dotnet ef database update --context TramosDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI
Done.
rc=0
$ dotnet ef database update --context CuentasDbContext --project src/EJ-N3.14.Tramos.Infrastructure --startup-project src/EJ-N3.14.Tramos.WebAPI
Applying migration '20261209104149_Cuentas'.
Done.
rc=0
```

*Paso 7.3: la API en desarrollo.* La orden fija el entorno y la dirección, y no pasa la cadena: la toma de Secret Manager. Las tres respuestas, y del registro de la API, la cuenta creada en el primer arranque y el entorno:

```text
$ ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile &
$ curl -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:14 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-9c577a89d18452c714e948e7040a945b-ae1ccc5bd2d2b977-00"}
$ curl -i -c /tmp/frasco -H "Content-Type: application/json" -d "{\"usuario\":\"admin\",\"clave\":\"$CLAVE_ADMIN\"}" http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 13:21:15 GMT
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: Thu, 01 Jan 1970 00:00:00 GMT
Pragma: no-cache
Set-Cookie: .Tramos.Sesion=‹tapada›; path=/; samesite=lax; httponly

$ curl -i -b /tmp/frasco http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 13:21:15 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"usuario":"admin"}
```

```text
info: Tramos.Cuentas[0]
      Se creó la primera cuenta, «admin».
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
```

*Paso 7.4, falla provocada: la misma máquina, fuera de desarrollo.* Los valores siguen guardados en Secret Manager; sólo cambia el entorno. Las primeras líneas del registro:

```text
$ ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile > /tmp/api74.log 2>&1
rc=134
--- registro (primeras 20 líneas)
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
```

*Paso 7.5, falla provocada y arreglo: otra computadora.* La «otra computadora» es el mismo contenedor con otra carpeta de usuario, donde Secret Manager no tiene nada: lo que ve quien clona el repositorio. Primero en `Development`, sin nada (las primeras líneas del registro):

```text
$ HOME=/tmp/otra-computadora ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile > /tmp/api75a.log 2>&1
rc=134
--- registro (primeras 12 líneas)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/claves' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
```

Después, en `Production`, con la cadena como variable de entorno. Son los mismos tres pedidos del paso 7.3, y sus respuestas sólo cambian en `Date`, en el `traceId` del 401 y en la cookie, tapada: de cada pedido se copia aquí la línea de estado, y el cuerpo del último. La salida entera está en `SALIDA.md`, paso 7.5:

```text
$ HOME=/tmp/otra-computadora ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://localhost:5071 Sesion__DirectorioDeClaves=/tmp/claves ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=$CLAVE_BASE" dotnet run --project src/EJ-N3.14.Tramos.WebAPI --no-launch-profile &
$ curl -i http://localhost:5071/api/cuentas/sesion
HTTP/1.1 401 Unauthorized
$ curl -i -c /tmp/frasco2 -H "Content-Type: application/json" -d "{\"usuario\":\"admin\",\"clave\":\"$CLAVE_ADMIN\"}" http://localhost:5071/api/cuentas/ingreso
HTTP/1.1 204 No Content
$ curl -i -b /tmp/frasco2 http://localhost:5071/api/cuentas/sesion
HTTP/1.1 200 OK
{"usuario":"admin"}
```

```text
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
```

`admin` ya existía en la base desde el paso 7.3, por eso aquí no se pasó su clave inicial (`SALIDA.md`, paso 7.5). El mismo `Program.cs`, sin cambios, leyó la cadena de Secret Manager en 7.3 y de la variable de entorno en 7.5.

*La prueba de la configuración versionada,* `tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ConfiguracionVersionadaTests.cs`, se escribe a mano y va completa:

```csharp
using System.Text.Json;

namespace Tramos.WebAPI.Tests.Secretos;

/// <summary>
/// Lo que entra al repositorio no tiene secretos: ninguna cadena de conexión, clave o contraseña en los archivos de
/// configuración de src/. Es lo que vería quien clona el repositorio en otra computadora. No pide base.
/// </summary>
public class ConfiguracionVersionadaTests
{
    // Las palabras que delatan un secreto en el nombre de una clave de la configuración.
    private static readonly string[] NombresDeSecreto = ["ConnectionStrings", "Clave", "Password", "Secret"];

    [Test]
    public void Ningun_appsettings_de_src_tiene_secretos()
    {
        var archivos = ArchivosDeConfiguracion().ToList();
        var hallazgos = new List<string>();

        foreach (var archivo in archivos)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(archivo.FullName));
            foreach (var (clave, valor) in Aplanar(json.RootElement, ""))
            {
                var nombreDelata = NombresDeSecreto.Any(n => clave.Contains(n, StringComparison.OrdinalIgnoreCase));
                var valorDelata = valor.Contains("Password=", StringComparison.OrdinalIgnoreCase);
                if (nombreDelata || valorDelata)
                    hallazgos.Add($"{Path.GetRelativePath(Raiz().FullName, archivo.FullName)}: {clave}");
            }
        }

        TestContext.Out.WriteLine($"Archivos revisados: {archivos.Count}");
        foreach (var archivo in archivos)
            TestContext.Out.WriteLine($"  {Path.GetRelativePath(Raiz().FullName, archivo.FullName)}");
        foreach (var hallazgo in hallazgos)
            TestContext.Out.WriteLine($"Secreto en la configuración versionada: {hallazgo}");

        Assert.That(archivos, Is.Not.Empty, "no se encontró ningún appsettings en src/");
        Assert.That(hallazgos, Is.Empty);
    }

    /// <summary>Cada valor del JSON con su clave completa, con «:» entre secciones, como la lee la configuración.</summary>
    private static IEnumerable<(string Clave, string Valor)> Aplanar(JsonElement elemento, string prefijo)
    {
        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var propiedad in elemento.EnumerateObject())
            {
                var clave = prefijo == "" ? propiedad.Name : $"{prefijo}:{propiedad.Name}";
                foreach (var par in Aplanar(propiedad.Value, clave))
                    yield return par;
            }
        }
        else
        {
            yield return (prefijo, elemento.ToString());
        }
    }

    /// <summary>Los appsettings*.json de los proyectos de src/, sin bin ni obj.</summary>
    private static IEnumerable<FileInfo> ArchivosDeConfiguracion() =>
        new DirectoryInfo(Path.Combine(Raiz().FullName, "src"))
            .GetFiles("appsettings*.json", SearchOption.AllDirectories)
            .Where(f => !f.FullName.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                     && !f.FullName.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .OrderBy(f => f.FullName, StringComparer.Ordinal);

    /// <summary>La carpeta del ejemplo: la primera, subiendo desde la de la prueba, que tiene src/.</summary>
    private static DirectoryInfo Raiz()
    {
        var carpeta = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null && !Directory.Exists(Path.Combine(carpeta.FullName, "src")))
            carpeta = carpeta.Parent;
        return carpeta ?? throw new DirectoryNotFoundException("No se encontró src/ subiendo desde la carpeta de la prueba.");
    }
}
```

*Paso 6, falla provocada: una cadena de conexión en `appsettings.Development.json`.* La contraseña `guias` es ILUSTRATIVA y se puso a propósito para la falla; no es la de la corrida. El `diff` muestra el archivo cambiado (todas las líneas aparecen como cambiadas; lo que se agregó son las tres de `ConnectionStrings`), la prueba en rojo nombra el archivo y la clave, y `cp` lo deshace. De la salida de la prueba se copia desde «Archivos revisados» hasta la línea «Failed», y el resumen; donde va «(…)», `SALIDA.md` trae el mensaje del `Assert`, la traza y otra vez la lista de archivos y el hallazgo:

```text
== 6. Falla provocada: una cadena de conexión en appsettings.Development.json (10:59:19 UTC)
$ diff -u (el original) src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
--- /tmp/dev.json	2026-12-09 10:59:19.994815006 +0000
+++ src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json	2026-12-09 10:59:19.994815006 +0000
@@ -1,8 +1,11 @@
-{
-  "Logging": {
-    "LogLevel": {
-      "Default": "Information",
-      "Microsoft.AspNetCore": "Warning"
-    }
-  }
-}
+{
+  "ConnectionStrings": {
+    "Tramos": "Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias"
+  },
+  "Logging": {
+    "LogLevel": {
+      "Default": "Information",
+      "Microsoft.AspNetCore": "Warning"
+    }
+  }
+}
$ dotnet test tests/EJ-N3.14.Tramos.WebAPI.Tests --filter "FullyQualifiedName~ConfiguracionVersionada" --logger "console;verbosity=detailed"
Archivos revisados: 4
  src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
  src/EJ-N3.14.Tramos.Panel/appsettings.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.json
Secreto en la configuración versionada: src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json: ConnectionStrings:Tramos
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Ningun_appsettings_de_src_tiene_secretos [28 ms]
(…)
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 0.6508 Seconds
rc=1
$ cp (el original) src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json   # se deshace
```

**Lo que no se midió.** El paso a contenedores con `compose.yaml` y los secretos de Docker (del complemento de Entorno), Azure Key Vault u otro almacén de producción, y Secret Manager en Windows.

#### 5. Preguntas guía

- ¿Dónde está, en su computadora, el archivo de Secret Manager de su API, y qué lo protege? *Pista:* el segundo bloque de la parte 2 y el `ls -l` del paso 7.1.
- Si la API arranca en su máquina y no en la de un compañero que acaba de clonar, ¿qué le falta al compañero, y qué orden lo resuelve sin tocar el código? *Pista:* el paso 7.5 de EJ-N3.14.
- ¿Por qué la misma API, con los valores guardados en Secret Manager, no arranca si `ASPNETCORE_ENVIRONMENT` vale `Production`? *Pista:* la cita de `AddUserSecrets` y el paso 7.4.
- ¿Cómo se escribe como variable de entorno la clave `AdministradorInicial:Clave`? *Pista:* el tercer bloque de la parte 2.
- ¿Cuándo no aplica? Secret Manager no sirve fuera de desarrollo: en un contenedor o en el servidor, los secretos llegan por variables de entorno (o por un almacén de producción, que el caso no usa). *Pista:* el «qué no es» del segundo bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La cadena de conexión en `appsettings.Development.json` «porque es de desarrollo» (paso 6: la prueba la detecta) | La cadena en Secret Manager en desarrollo y en una variable de entorno fuera de él; los archivos versionados no la traen |
| Un `Program.cs` que lee distinto según la máquina (`if` por entorno para buscar la clave) | El mismo `Program.cs` en todas las máquinas: cambia la fuente, no el código (pasos 7.3 y 7.5) |
| Usar Secret Manager en el servidor, o copiar `secrets.json` al contenedor | Variables de entorno en el contenedor; Secret Manager, sólo en la máquina de quien desarrolla |
| `ConnectionStrings:Tramos` como nombre de variable en Bash | `ConnectionStrings__Tramos` |

**Antipatrones.** Escribir el código para que dependa de dónde guarda Secret Manager: «Don't write code that depends on the location or format of data saved with Secret Manager» (*App secrets*). Imprimir la cadena de conexión en el registro «para ver si llegó»: el registro también se copia y se comparte. Pasarse un `secrets.json` entre integrantes para «ahorrar pasos»: cada uno genera su propia contraseña de desarrollo. Los dos, criterio de esta guía.

**Puntos clave.**
- En desarrollo, Secret Manager: fuera del proyecto, sin cifrar, sólo en `Development`.
- Fuera de desarrollo, variables de entorno, con `__` en lugar de `:`.
- El código pide la misma clave en todos lados; la configuración decide de dónde sale.
- Lo versionado no trae secretos, y una prueba lo comprueba.

#### 7. Anexo

**Plantilla comentada: las órdenes de los secretos de un proyecto.** Van en el `README.md` del repositorio, en «Cómo se corre», como en EJ-N3.14.

| Orden | Pregunta que la completa |
| --- | --- |
| `dotnet user-secrets init --project <proyecto>` | ¿Qué proyecto lee los secretos? Se corre una vez; el `UserSecretsId` que escribe se versiona |
| `dotnet user-secrets set "<Seccion>:<Clave>" "<valor>" --project <proyecto>` | ¿Qué clave del inventario de [T-N3.5.1](#t-n3-5-1) es, y de dónde saca cada integrante su valor? |
| `dotnet user-secrets list --project <proyecto>` | ¿Están todos los que pide el inventario? |
| `<Seccion>__<Clave>=<valor>` en el entorno del proceso | ¿Qué variable necesita la aplicación fuera de desarrollo? Se documenta el nombre, nunca el valor |

**Lista de verificación.**
- [ ] El `README.md` nombra cada secreto y la orden que lo guarda en desarrollo, sin su valor.
- [ ] Ningún `appsettings*.json` versionado trae un secreto, y la prueba de la configuración versionada lo comprueba.
- [ ] La aplicación arranca en otra computadora sólo con variables de entorno, sin tocar el código.
- [ ] Nadie usa Secret Manager fuera de su máquina de desarrollo.

**Fuentes.** [*App secrets*](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) (ver [T-N3.5.1](#t-n3-5-1)); [Spring Boot 4.2.0, *Externalized Configuration*](https://docs.spring.io/spring-boot/4.2/reference/features/external-config.html) (consultada el 2026-12-09); `Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/README.md` y `SALIDA.md` (2026-12-09).

<a id="t-n3-5-3"></a>
### T-N3.5.3 Opciones tipadas

Marca PPS: la cadena de conexión, esencial; la clase de opciones de la clave de firma, sin fuente en el Plan · Escenarios: E1, E2, E4 · Ejemplos: EJ-N3.14 (AC, construido; ver la apertura); EJ-N3.13 (Ext pendiente; sin fuente en el Plan; ver [T-N3.5.1](#t-n3-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer un grupo de valores de la configuración como una clase, a validarlo al arrancar, y a escribir el mensaje que le dice a quien levanta la aplicación dónde va el valor que falta.

**Qué se necesita.** [T-N3.5.2](#t-n3-5-2) (de dónde sale la cadena) y la registración de servicios de [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3).

Con los secretos fuera del repositorio aparece un problema nuevo: en una computadora recién clonada falta un valor, y la aplicación tiene que decirlo. Si nadie lo valida, el error sale tarde y lejos, la primera vez que algo usa ese valor. El patrón de opciones reúne los valores de una sección en una clase; su validación al arrancar hace que la aplicación no arranque sin ellos y diga qué falta. Esta sección lo muestra con la cadena de conexión de EJ-N3.14, la parte esencial. La clase de opciones de una clave de firma (`JwtOptions`, en EJ-N3.13) es la misma idea, sin fuente en el Plan.

#### 2. Definición

**¿Cómo lee el código la clave sin saber de dónde viene?**

**Respuesta: con una clase de opciones: una clase con una propiedad por cada clave de una sección de la configuración, que el contenedor completa al arrancar.**

Resuelve dos cosas. El código pide la sección por su nombre y recibe un objeto, sin saber si el valor salió de Secret Manager o de una variable de entorno. Y los valores de una misma sección viajan juntos y con su tipo: «The options pattern uses classes to provide strongly typed access to groups of related settings» ([*Options pattern*](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)). La clase se registra con `AddOptions<T>()` y se enlaza a su sección; quien la necesita la recibe como `IOptions<T>`, que «can later be provided through dependency injection» (*Options pattern*). En EJ-N3.14 la clase es `OpcionesDeLaBase`, con una sola propiedad, `Tramos`, enlazada a la sección `ConnectionStrings`, la misma que lee `GetConnectionString`. La enlaza `BindConfiguration(OpcionesDeLaBase.Seccion)`, que toma la sección por su nombre; la página citada muestra la forma equivalente, `.Bind(builder.Configuration.GetSection(…))`, y `BindConfiguration` no figura en ella: que hace lo mismo está medido en EJ-N3.14 (pasos 5, 7.3 y 7.4), no citado. **Qué no es:** leer `builder.Configuration["ConnectionStrings:Tramos"]` en cada lugar que lo necesita. Eso también lee sin saber de qué fuente salió el valor ([T-N3.5.2](#t-n3-5-2)); lo que no da es lo que suma la clase: el tipo, el grupo de valores que viajan juntos y la validación. Es un texto suelto, que nadie valida y que se escribe distinto en cada archivo. Tampoco es una constante: la clase no guarda el valor, lo recibe (EJ-N3.8, [T-N3.5.1](#t-n3-5-1)).

Una aclaración sobre el ejemplo. En EJ-N3.14, la clase sirve para validar: nadie pide `IOptions<OpcionesDeLaBase>`, y `AddInfrastructure` sigue recibiendo la cadena con `GetConnectionString("Tramos")`, la misma clave. Es el cambio más chico sobre EJ-N3.9 (criterio del ejemplo). Si mañana una clase necesita la cadena, la pide por `IOptions<OpcionesDeLaBase>` y no lee la configuración.

**¿Cuándo se entera quien levanta la API de que falta un valor obligatorio: al arrancar, o recién cuando un pedido lo necesita?**

**Respuesta: al arrancar, si la clase de opciones se valida con sus atributos (`ValidateDataAnnotations`) y esa validación se pide en el arranque (`ValidateOnStart`).**

Resuelve que la falta se vea en el lugar y el momento en que se puede arreglar. `[Required]` es un atributo de `System.ComponentModel.DataAnnotations` que marca una propiedad como obligatoria; `ValidateDataAnnotations` hace que las opciones se validen con esos atributos (*Options pattern*). Pero por omisión la validación ocurre recién cuando alguien pide las opciones: «The validation occurs at runtime, but you can configure it to occur at startup by instead chaining a call to `ValidateOnStart`» (*Options pattern*). Medido en EJ-N3.14: sin la cadena, el arranque se corta con `OptionsValidationException` y el mensaje que escribió el ejemplo en el atributo, que dice dónde va el valor en desarrollo y fuera de él (pasos 5, 7.4 y 7.5). El proceso termina con el código 134 (pasos 7.4 y 7.5); que sea porque la excepción no se captura y aborta el proceso es la lectura que hace `SALIDA.md` («Lo que sirve a quien escribe»), sin medida ni fuente: SIN VERIFICAR. **Qué no es:** la validación de los datos de un pedido, que responde 400 o 422 ([T-N3.1.3](#t-n3-1-3)): aquí no hay pedido, la API ni siquiera escucha. Tampoco es un `try`/`catch` alrededor de la base. En general, sin `ValidateOnStart` la validación espera a que alguien pida las opciones (la cita de arriba). En EJ-N3.14 nadie pide `IOptions<OpcionesDeLaBase>`, así que sin esa línea la clase no se validaría nunca, y la falta de la cadena saldría por otro lado: según el comentario de `AddInfrastructure`, la primera vez que algo pide el contexto de la base, con otro mensaje. No se midió: SIN VERIFICAR.

**Si viene de Spring.** Es la idea de las propiedades tipadas: «Spring Boot provides an alternative method of working with properties that lets strongly typed beans govern and validate the configuration of your application» ([*Externalized Configuration*](https://docs.spring.io/spring-boot/4.2/reference/features/external-config.html), «Type-safe Configuration Properties»). `OpcionesDeLaBase` ocupa el lugar de esa clase anotada con `@ConfigurationProperties`, y `[Required]` el de las anotaciones de validación: «Spring Boot attempts to validate `@ConfigurationProperties` classes whenever they are annotated with Spring's `@Validated` annotation» (misma página, «@ConfigurationProperties Validation»). La página no dice si una falla de esa validación impide arrancar, como `ValidateOnStart`: SIN VERIFICAR.

Términos de apoyo: patrón de opciones, `IOptions<T>`, Data Annotations, validación al arrancar.

El artefacto de esta sección es una API que no arranca sin sus secretos y que los recibe de donde estén. Lo usa la demostración en otra computadora ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)): la primera señal de que falta un valor es el mensaje del arranque.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La API del alta del tramo no arranca sin la cadena de conexión, y dice dónde va | C2: el panel no cambia en EJ-N3.14 |
| E2 | Igual que E1: misma API | — |
| E4 | En otra computadora, el mensaje del arranque es la instrucción: qué variable falta y con qué nombre | C3: el compromiso |
| E3, E5 a E7 | No aplica: no hay una aplicación .NET del caso que arranque con secretos propios (E3 trabaja desde QGIS; E5 y E6 son extensiones; E7 es planificación) | — |

En C1 no hay diferencia de código. Con C, la especificación puede nombrar qué valores son obligatorios al arrancar, y la clase de opciones los hace cumplir (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N3.14 (AC; ver la apertura).** Lo que usa esta sección: la clase de opciones, su registro en `Program.cs`, la prueba del arranque sin secreto y la fábrica de la API para las pruebas que no abren la base.

La clase, `src/EJ-N3.14.Tramos.WebAPI/Configuracion/OpcionesDeLaBase.cs`, completa:

```csharp
using System.ComponentModel.DataAnnotations;

namespace Tramos.WebAPI.Configuracion;

/// <summary>
/// La cadena de conexión, leída como una clase. Program.cs pide que se valide al arrancar: si el secreto no llegó por
/// ningún lado, la API no arranca y el mensaje dice dónde va. El código no sabe de dónde viene el valor: en
/// desarrollo, de Secret Manager; en un contenedor o en el servidor, de una variable de entorno.
/// </summary>
public sealed class OpcionesDeLaBase
{
    /// <summary>La sección de la configuración: «ConnectionStrings», la misma que lee GetConnectionString.</summary>
    public const string Seccion = "ConnectionStrings";

    /// <summary>La cadena de la base del caso. Lleva la contraseña: es un secreto.</summary>
    [Required(ErrorMessage = "Falta la cadena de conexión «Tramos». En desarrollo: "
        + "dotnet user-secrets set \"ConnectionStrings:Tramos\" \"…\" --project src/EJ-N3.14.Tramos.WebAPI. "
        + "En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.")]
    public string? Tramos { get; set; }
}
```

En `src/EJ-N3.14.Tramos.WebAPI/Program.cs`, el bloque de las líneas 12 a 26. Lo que se suma son las líneas 19 a 26; además, el comentario de las líneas 15 y 16 deja de decir de dónde llega la cadena en desarrollo, y la línea 8 agrega `using Tramos.WebAPI.Configuracion;`. Lo demás del archivo es el de EJ-N3.9, en [U-N3.3](#u-n3-3):

```csharp
// Primera mitad: registrar en el contenedor lo que la aplicación usa.
var builder = WebApplication.CreateBuilder(args);

// La base: la cadena de conexión «Tramos» sale de la configuración, nunca del repositorio. Program.cs no nombra el
// motor: lo elige AddInfrastructure.
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));

// La cadena lleva la contraseña de la base: es un secreto. En desarrollo la guarda Secret Manager (dotnet user-secrets,
// en la carpeta del usuario y fuera del proyecto); en un contenedor o en el servidor llega por la variable de entorno
// ConnectionStrings__Tramos. Si no llegó por ningún lado, la API no arranca y dice qué falta (ValidateOnStart), en
// lugar de fallar en el primer pedido que toque la base.
builder.Services.AddOptions<OpcionesDeLaBase>()
    .BindConfiguration(OpcionesDeLaBase.Seccion)
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

La prueba del arranque sin secreto, `tests/EJ-N3.14.Tramos.WebAPI.Tests/Secretos/ArranqueSinSecretoTests.cs`, completa. La cadena vacía tapa la que hubiera en Secret Manager o en una variable de entorno de la máquina; lo que hace falta para que la prueba dé lo mismo en cualquier computadora se ve después del código:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace Tramos.WebAPI.Tests.Secretos;

/// <summary>
/// Sin la cadena de conexión, la API no arranca, y el mensaje dice dónde va. No pide base: falla antes de abrirla.
/// </summary>
public class ArranqueSinSecretoTests
{
    [Test]
    public void Sin_la_cadena_de_conexion_la_API_no_arranca_y_dice_donde_va()
    {
        // Vacía a propósito: tapa lo que hubiera en Secret Manager o en una variable de entorno de esta máquina.
        using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", ""));

        var error = Assert.Catch(() => fabrica.CreateClient());

        // El error de la validación puede venir envuelto: se busca en la cadena de excepciones internas.
        var validacion = Cadena(error).OfType<OptionsValidationException>().FirstOrDefault();
        TestContext.Out.WriteLine($"{validacion?.GetType().Name}: {validacion?.Message}");

        Assert.That(validacion, Is.Not.Null, "se esperaba la validación de las opciones al arrancar");
        Assert.That(validacion!.OptionsType.Name, Is.EqualTo("OpcionesDeLaBase"));
        Assert.That(validacion.Message, Does.Contain("dotnet user-secrets set"));
        Assert.That(validacion.Message, Does.Contain("ConnectionStrings__Tramos"));
    }

    private static IEnumerable<Exception> Cadena(Exception? error)
    {
        for (; error is not null; error = error.InnerException)
            yield return error;
    }
}
```

**Lo que la cadena vacía no tapa.** La prueba arranca la API con `WebApplicationFactory`, y «If the SUT's environment isn't set, the environment defaults to `Development`» ([Microsoft Learn, *Integration tests in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0), actualizada el 2026-12-03). En `Development` se lee Secret Manager ([T-N3.5.2](#t-n3-5-2)), y ahí el paso 7.1 guarda también `AdministradorInicial`, que la prueba no tapa. Con esa clave, `PrimerAdministrador` consulta la base (`cuentas.Users.Any()`), y lo hace en `Program.cs` antes de `app.Run()`. Los pasos 3 y 5 corrieron sin nada guardado en Secret Manager; repetidos después del paso 7.1, con el mismo `HOME`, dan otra cosa: 3 de las 5 pruebas sin base de la API quedan en rojo, y las tres fallan dentro de `PrimerAdministrador.CrearSiFaltaAsync`, antes de que se validen las opciones. Esta prueba no encuentra el error de la validación («The ConnectionString property has not been initialized», con la cadena vacía), y dos de las que usan `ApiSinBase` no encuentran la base («Name or service not known», `Host=sin-base`) (`SALIDA.md`, paso 7.1b). La prueba da lo mismo en cualquier computadora sólo mientras Secret Manager no tenga `AdministradorInicial`.

Desde que la API valida la cadena al arrancar, las pruebas que no abren la base tampoco arrancan sin ella. `tests/EJ-N3.14.Tramos.WebAPI.Tests/ApiSinBase.cs` les da una que no apunta a ninguna base y no tiene contraseña:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// La API dentro del proceso de la prueba, para las pruebas que no abren la base. Desde que la API valida la cadena
/// de conexión al arrancar, sin cadena no arranca: estas pruebas le dan una que apunta a ninguna base. No es un
/// secreto: no tiene contraseña y nadie la abre.
/// </summary>
internal static class ApiSinBase
{
    public const string CadenaSinBase = "Host=sin-base";

    public static WebApplicationFactory<Program> Fabrica() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", CadenaSinBase));
}
```

Y las pruebas sin base de EJ-N3.9 que creaban la API cambian una línea cada una (`SuperficieTests.cs` y `DocumentoDeLaSesionTests.cs`):

```diff
-        await using var fabrica = new WebApplicationFactory<Program>();
+        await using var fabrica = ApiSinBase.Fabrica();
```

*Paso 5: lo que imprimen las dos pruebas de los secretos.* La orden y, de la prueba del arranque, el error del host:

```text
$ dotnet test tests/EJ-N3.14.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~Tramos.WebAPI.Tests.Secretos" --logger "console;verbosity=detailed"
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      Microsoft.Extensions.Options.OptionsValidationException: DataAnnotation validation failed for 'OpcionesDeLaBase' members: 'Tramos' with the error: 'Falta la cadena de conexión «Tramos». En desarrollo: dotnet user-secrets set "ConnectionStrings:Tramos" "…" --project src/EJ-N3.14.Tramos.WebAPI. En un contenedor o en el servidor: la variable de entorno ConnectionStrings__Tramos.'.
```

De la prueba de la configuración versionada, los archivos revisados, y el resumen de las dos:

```text
Archivos revisados: 4
  src/EJ-N3.14.Tramos.Panel/appsettings.Development.json
  src/EJ-N3.14.Tramos.Panel/appsettings.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.Development.json
  src/EJ-N3.14.Tramos.WebAPI/appsettings.json
Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.7702 Seconds
rc=0
```

Los pasos 7.4 y 7.5, con la API arrancada fuera de desarrollo y en «otra computadora», están en [T-N3.5.2](#t-n3-5-2): el mismo mensaje, ahora en el registro de la API.

**EJ-N3.13 (Ext pendiente; sin fuente en el Plan; ver [T-N3.5.1](#t-n3-5-1)).** Lo que usa esta sección, tal como se lo describe y SIN VERIFICAR hasta que se publique: su clase `JwtOptions` lleva el emisor, la audiencia, la clave de firma y la vida del token, con `[Required]` y, en la clave, `[MinLength(32)]`; y se registra con `AddOptions<JwtOptions>().Bind(…).ValidateDataAnnotations().ValidateOnStart()`, de modo que si falta la clave o es corta, el servicio no arranca. Es la misma forma que `OpcionesDeLaBase`, con una regla más sobre el largo de la clave.

#### 5. Preguntas guía

- ¿Qué valores de su API son obligatorios para arrancar, y cuáles pueden faltar sin que nada se rompa? *Pista:* `AdministradorInicial` en EJ-N3.14 no se valida: si ya hay cuentas, no hace falta (el comentario de `PrimerAdministrador.cs`).
- ¿Qué le dice el mensaje de su validación a quien acaba de clonar el repositorio? ¿Le alcanza para arrancar sin preguntarle a nadie? *Pista:* el `ErrorMessage` de `OpcionesDeLaBase` y el paso 7.5.
- ¿Por qué la prueba del arranque sin secreto pone la cadena vacía en lugar de no ponerla? *Pista:* el comentario de la prueba y el orden de las fuentes de [T-N3.5.2](#t-n3-5-2).
- ¿Qué cambia para las pruebas que no abren la base cuando la API empieza a validar al arrancar? *Pista:* `ApiSinBase.cs`.
- ¿Cuándo no aplica? Un valor optativo, o uno que tiene un valor por omisión razonable, no necesita una clase validada al arrancar; se lee donde se usa. *Pista:* `AdministradorInicial`.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `builder.Configuration["ConnectionStrings:Tramos"]` repetido en varios archivos, sin validar | Una clase de opciones por sección, registrada una vez |
| Validar sólo cuando alguien pide las opciones («The validation occurs at runtime», *Options pattern*): la API arranca sin el valor, y la falta aparece lejos, la primera vez que algo lo usa | `ValidateOnStart`: no arranca, y el error está en el arranque |
| Un mensaje «Value cannot be null» | Un mensaje que dice qué falta y dónde va, en desarrollo y fuera de él (el `ErrorMessage` de EJ-N3.14) |
| El valor del secreto en el mensaje de error o en el registro | El nombre de la clave, nunca su valor |

**Antipatrones.** Criterio de esta guía: validar todo al arrancar, también lo optativo, hace que la aplicación deje de arrancar por un valor que nadie necesitaba; escribir el valor por omisión del secreto en la clase (`public string? Tramos { get; set; } = "Host=…;Password=…";`) vuelve a meter el secreto en el código; y atrapar la excepción del arranque para «arrancar igual» devuelve el error al primer pedido.

**Puntos clave.**
- La clase de opciones reúne una sección, con tipo, sin saber de dónde viene.
- `ValidateDataAnnotations` valida; `ValidateOnStart` lo adelanta al arranque.
- El mensaje del atributo es la primera documentación que lee quien clona.

#### 7. Anexo

**Plantilla comentada: una clase de opciones.** No tiene archivo propio en la guía; se comenta aquí sobre la forma de `OpcionesDeLaBase`.

```csharp
using System.ComponentModel.DataAnnotations;

namespace <Proyecto>.Configuracion;                 // ¿Qué proyecto la lee? El que arranca la aplicación.

public sealed class <Nombre>Opciones                 // ¿Qué grupo de valores reúne? Uno por sección.
{
    public const string Seccion = "<Seccion>";       // ¿Cómo se llama la sección en la configuración?

    [Required(ErrorMessage = "<qué falta y dónde va, en desarrollo y fuera de él>")]
    public string? <Clave> { get; set; }             // ¿Es obligatoria para arrancar? Si no, sin [Required].
}

// En Program.cs:
// builder.Services.AddOptions<<Nombre>Opciones>()
//     .BindConfiguration(<Nombre>Opciones.Seccion)
//     .ValidateDataAnnotations()                     // ¿Se validan los atributos?
//     .ValidateOnStart();                            // ¿Se valida antes de escuchar el primer pedido?
```

**Lista de verificación.**
- [ ] Cada valor obligatorio para arrancar está en una clase de opciones con `[Required]` y un mensaje que dice dónde va.
- [ ] La clase se registra con `ValidateDataAnnotations` y `ValidateOnStart`.
- [ ] Una prueba comprueba que sin el valor la aplicación no arranca, con la cadena vacía para no depender de lo que la máquina tenga en Secret Manager o en su entorno; y se corrió también en una máquina con los secretos de desarrollo guardados.
- [ ] Ni la clase, ni el mensaje, ni el registro tienen el valor de un secreto.

**Fuentes.** [Microsoft Learn, *Options pattern - .NET*](https://learn.microsoft.com/en-us/dotnet/core/extensions/options) (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *Integration tests in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0) (actualizada el 2026-12-03; consultada el 2026-12-09); [*Externalized Configuration*](https://docs.spring.io/spring-boot/4.2/reference/features/external-config.html) (ver [T-N3.5.2](#t-n3-5-2)); `Ejemplos/01-Clean/EJ-N3.14-Secretos-Fuera-Del-Repo/SALIDA.md` (2026-12-09).

<a id="u-n3-6"></a>
## U-N3.6 Identidad en la trazabilidad

Marca PPS: esencial (el compromiso del Plan de Trabajo de la PPS pide, para el perfil C, «fecha y autor por la aplicación en tramo y bacheo, con prueba contra la suplantación», y su definición de terminado, «fecha y autor en toda escritura»)

**Qué es.** Al terminar [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5), cada tramo guarda quién lo dio de alta y quién lo cambió por última vez, y cuándo; y al terminar [U-N3.4](#u-n3-4), la API sabe quién llama y qué puede hacer. Falta unir las dos cosas: que el nombre que queda en la fila sea el de la persona que inició la sesión y no uno que alguien escribió en el pedido. El caso de estudio lo pide en su historia HC-8: «sin que nadie pueda registrar a nombre de otro» (`Caso-De-Estudio.md` §3.2). Esta unidad enseña de dónde sale el autor en la API, cómo se prueba que un autor falso en el cuerpo no cuenta y por qué la cuenta con que la aplicación entra a la base no es ese autor.

**Para quién.** El practicante del perfil C del Plan (acceso y trazabilidad), cuyo compromiso incluye esta prueba, y cualquiera que escriba un endpoint que guarde datos. Toca el alta del tramo (escenario E1) y la del bacheo (E2), y en ampliación la edición desde QGIS (E3). Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); los usuarios del caso, consulta (nivel 1) y carga (nivel 2), en sus [actores](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores).

**Qué deja.** Tomar el autor de una escritura de la identidad autenticada del pedido, sin que el contrato ni el caso de uso tengan un campo para él, y demostrarlo con una prueba que manda un autor falso en el cuerpo y lee la fila en la base. Se comprueba con la evaluación que pide el temario para esta unidad, «autor falso en el cuerpo», que es la prueba `El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo` de EJ-N3.15 en verde y su falla provocada en rojo, y con el punto 5 de la definición de terminado del Plan de Trabajo de la PPS: «fecha y autor en toda escritura». De HC-8 se comprueban aquí los dos primeros criterios (el autor del alta y el autor del cuerpo que no cuenta); el tercero (ver con sesión la última modificación) y el cuarto (el bacheo) piden una modificación y un alta del bacheo con identidad, que la subcadena de identidad de esta guía (EJ-N3.9 → EJ-N3.15) todavía no tiene. El alta del bacheo existe en la guía, sin identidad: EJ-N4.11, en [U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3). Esos dos criterios quedan sin medir.

**Qué hay que saber antes.**
- [U-N3.3](#u-n3-3) (guía 1, la autenticación): la cookie de sesión, que la API cifra y que lleva la identidad adentro, y los *claims*. Aquí se lee el nombre de esa identidad.
- [U-N3.4](#u-n3-4) (guía 1, la autorización por niveles): las políticas `Lectura` y `AltaYModificacion` y las cuentas `operador` (nivel 2) y `consulta` (nivel 1) de las pruebas. EJ-N3.15 es una copia de su ejemplo, EJ-N3.11.
- [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) (guía 1, la trazabilidad): las cuatro columnas de fecha y autor, el disparador de la base, el puerto `IAutorActual`, el interceptor `AutorInterceptor` y `SinAutor`. Aquí se usan sin cambios; sus archivos completos están en [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1).
- [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2) (guía 1, las cuentas de base por vía): es la dueña de la pregunta de [T-N3.6.2](#t-n3-6-2).
- La historia HC-8 y la matriz nivel × operación se dan hechas en `Caso-De-Estudio.md` (§3.2 y §6); escribir historias se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base: EJ-N3.15 (AC, construido), el autor sin suplantación.** Atraviesa el capítulo: [T-N3.6.1](#t-n3-6-1) usa su API y sus pruebas, y [T-N3.6.2](#t-n3-6-2) su migración y la cuenta con que la aplicación entra a la base.
- **Qué demuestra:** que el autor de cada alta es el nombre de cuenta de la persona de la sesión, aunque el cuerpo del pedido traiga otro; que dos cuentas de carga firman cada una con su nombre; que sin una persona autenticada no hay autor y no se escribe; y que la cuenta con que la aplicación se conecta a la base es otra identidad, que no es el autor.
- **Precondiciones:** la carpeta de EJ-N3.11 ([U-N3.4](#u-n3-4)), de la que es copia (no de EJ-N3.14: por eso la cadena de conexión llega por variable de entorno y no por Secret Manager, [U-N3.5](#u-n3-5)), y las columnas de fecha y autor de EJ-N2.11 ([U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5)), sin la baja lógica. El SDK de .NET 10 (la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, que es el SDK de `global.json`), la herramienta local `dotnet-ef` del manifiesto de la raíz y una base `postgis/postgis:18-3.7` (PostgreSQL 18.7). Los nombres de las cuentas de las pruebas y el autor de la siembra son fijos e ILUSTRATIVOS; las claves se generan en cada corrida.
- **Qué suma a EJ-N3.11:** el puerto, el interceptor, `SinAutor`, las columnas y la migración `Trazabilidad` de EJ-N2.11; el adaptador `AutorDeLaSesion` en la WebAPI y su registro en `Program.cs`; las pruebas del autor; y una siembra de prueba que firma con su propio autor. Ningún paquete nuevo: `IHttpContextAccessor` y `ClaimsPrincipal` vienen con el framework.
- **Resultado esperado, medido:** 130 pruebas en verde sin base (y 67 ignoradas, las de base) y 197 con base; dos fallas provocadas en rojo (la API que acepta el autor del cuerpo, y la API que no registra de dónde sale el autor).
- **Dónde:** `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09, con el SDK 10.0.403 y `postgis/postgis:18-3.7`, digests en la `SALIDA.md`), en la revisión `aa7a889`.

```mermaid
flowchart LR
  I[Ingreso<br/>usuario y clave] -->|la API emite la cookie<br/>con el nombre adentro| C[Cookie cifrada<br/>en el navegador]
  C -->|cada pedido| U[HttpContext.User<br/>ClaimsPrincipal autenticado]
  B[Cuerpo del alta<br/>con un autor falso] -->|el contrato no tiene<br/>campo de autor| X[Se ignora]
  U --> A[AutorDeLaSesion<br/>adaptador de IAutorActual]
  A --> N[AutorInterceptor<br/>antes de SaveChanges]
  N -->|cuenta de la base<br/>rol tramos_aplicacion| T[(Tramos<br/>el disparador deja el autor<br/>y pone la fecha)]
```

El nombre del autor sólo entra por la flecha de arriba, la de la cookie, que quien llama no puede escribir; la flecha del cuerpo no llega a ninguna parte. La última flecha muestra la otra identidad del capítulo: la cuenta con que la aplicación entra a la base, que es una sola para todas las personas ([T-N3.6.2](#t-n3-6-2)).

**Temas.** [T-N3.6.1 Autor desde `ClaimsPrincipal`](#t-n3-6-1) · [T-N3.6.2 Cuentas separadas](#t-n3-6-2)

<a id="t-n3-6-1"></a>
### T-N3.6.1 Autor desde `ClaimsPrincipal`

Marca PPS: esencial · Escenarios: E1, E2 (E3 en ampliación) · Ejemplos: EJ-N3.15 (AC, construido, con `SALIDA.md`; ver la apertura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A sacar el autor de una escritura de la identidad que armó la autenticación, y no de un dato que manda el cliente; a llevar ese nombre hasta la base sin que Application sepa de HTTP; y a probarlo con un pedido que trae un autor falso.

**Qué se necesita.** La API con ingreso y niveles de [U-N3.4](#u-n3-4) (EJ-N3.11) y las columnas de fecha y autor de [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1) (EJ-N2.11).

El Plan de Trabajo de la PPS, en su tabla «Trazabilidad», define el autor como «persona, nombre de cuenta» y pone dos condiciones: «sin suplantación, con prueba». *Suplantar* es registrar algo a nombre de otra persona. [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) dejó un lugar donde entra el autor, el puerto `IAutorActual`, y una base que firma por su cuenta a quien no es la aplicación; pero dentro de la aplicación, el nombre lo da quien implemente ese puerto. Esta sección lo implementa en la API con la persona de la sesión, y muestra qué pasa si en lugar de eso la API le cree al cuerpo: la escritura sale bien, responde 201 y deja el tramo firmado por otra persona, sin ningún aviso. Por eso la prueba es parte del tema y no un agregado.

#### 2. Definición

**¿Quién escribió este tramo, sin que nadie pueda firmar por otro?**

**Respuesta: la persona cuya identidad autenticó el servidor en ese pedido; su nombre de cuenta se toma de esa identidad, nunca de un dato que manda el cliente.**

Resuelve la mitad de la trazabilidad que la base no puede resolver sola. Todas las personas que usan la API escriben en la base con la misma cuenta, la de la aplicación ([T-N3.6.2](#t-n3-6-2)), así que la base no las distingue y guarda el autor que le manda la aplicación ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)). Si la aplicación lo toma de un lugar que el cliente controla, la base guarda lo que el cliente quiso. El **autor** es el nombre de cuenta (`operador`, `ana.carga`), no el nombre real de la persona; el caso lo trata como dato personal: «sólo se muestra con sesión» (`Caso-De-Estudio.md` §4.5). **Qué no es:** un campo del pedido. Un campo `autor` en el JSON, en la ruta o en un encabezado lo escribe quien llama, y con eso cualquier cuenta de carga puede firmar a nombre de otra; EJ-N3.15 lo mide en su falla 1 (parte 4). Tampoco es la cuenta de la base, que es una para todas las personas ([T-N3.6.2](#t-n3-6-2)). Y tiene un límite que ninguna prueba cambia: el autor es tan bueno como la identidad; si una persona usa la cuenta de otra, la fila guarda el nombre de la cuenta, no el de quien estaba frente a la pantalla.

**¿Qué identidad arma el servidor en cada pedido, que quien llama no puede escribir?**

**Respuesta: la identidad que arma la autenticación, un `ClaimsPrincipal` que ASP.NET Core deja en `HttpContext.User`, armado con la cookie que la propia API cifró al ingresar.**

Microsoft lo dice así: «The `HttpContext.User` property is used to get or set the user, represented by `ClaimsPrincipal`, for the request. The `ClaimsPrincipal` is typically set by ASP.NET Core authentication» ([Microsoft Learn, *Use HttpContext in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context?view=aspnetcore-10.0), «User»). El cliente sólo devuelve la cookie; no puede cambiar lo que tiene adentro sin las claves con que la API la cifró, que no están en el repositorio ([U-N3.5](#u-n3-5)). El nombre de cuenta es el *claim* de nombre, que se lee con `User.Identity.Name`. Pero un nombre no alcanza: hay que preguntar si la identidad está autenticada, y para eso está `IsAuthenticated`, que según la documentación es `true` «if the `AuthenticationType` property is not `null` or an empty string» ([Microsoft Learn, *ClaimsIdentity.IsAuthenticated Property*](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsidentity.isauthenticated), «Remarks»). Es decir, una identidad que no armó ningún esquema de autenticación no cuenta como autenticada. EJ-N3.15 lo mide sin servidor: una identidad armada como la arma la cookie, con su esquema, imprime `IsAuthenticated = True, Name = ana.carga`; una con el nombre `admin` y sin esquema imprime `IsAuthenticated = False, Name = admin` y no da autor (`SALIDA.md`, paso 6). **Qué no es:** cualquier `Claim` con un nombre. Un nombre suelto, sin esquema, lo puede armar cualquier código; lo que lo hace confiable es que lo armó la autenticación. Tampoco es la autorización: [U-N3.4](#u-n3-4) decide si `operador` puede dar de alta; este tema decide qué nombre queda escrito cuando lo hace.

**¿Cómo pide el caso de uso quién escribe, sin saber nada de HTTP ni de cookies?**

**Respuesta: por un puerto de Application, `IAutorActual`, que en la API implementa un adaptador, `AutorDeLaSesion`, que lee la identidad del pedido en curso con `IHttpContextAccessor`; si no hay una persona autenticada, lanza en vez de inventar un autor.**

Es la regla de dependencia de Clean ([U-N1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)) aplicada a la identidad: Application declara qué necesita (un nombre de cuenta) y la capa de afuera dice de dónde sale. El puerto y el interceptor que lo usa vienen de EJ-N2.11 sin cambios; lo nuevo es el adaptador. `IHttpContextAccessor` es el servicio que da el `HttpContext` del pedido en curso a una clase que no lo recibe como parámetro, y Microsoft avisa dos cosas que el adaptador respeta: «`IHttpContextAccessor.HttpContext` might be `null` if accessed outside of the request flow» y «Don't capture `IHttpContextAccessor.HttpContext` in a constructor» (misma página, «HttpContext isn't thread safe»). Por eso `AutorDeLaSesion` lee el contexto cada vez que se le pide el nombre, y si es `null`, o si la identidad no está autenticada, lanza. La misma sección avisa algo más: el accesor «should be used with caution», porque «Creates a dependency on "ambient state" which can make testing more difficult», y «If possible, `HttpContext` should be explicitly passed to the service». Criterio de esta guía: aquí va el accesor, porque pasar el usuario como parámetro obligaría a meter el autor en el Command, que es lo que el «Qué no es» de esta respuesta descarta; la dificultad de prueba se paga con `Sin_pedido_no_hay_autor` y `Un_nombre_sin_autenticacion_no_es_autor`, que arman el contexto a mano. Lo mismo que el adaptador hace `SinAutor`, el que registra Infrastructure por si nadie registró otro: sin autor no se escribe. EJ-N3.15 mide las dos cosas: sin pedido, el adaptador lanza (paso 6), y si la API no registra el adaptador, el alta responde 500 (paso 8); que además no escribe se deduce del código, no se leyó la base. En Spring, la misma pieza existe con otro nombre: Spring Data JPA anota quién creó y quién modificó con `@CreatedBy` y `@LastModifiedBy`, y para eso pide un `AuditorAware<T>` que «you have to implement to tell the infrastructure who the current user or system interacting with the application is»; su ejemplo lo arma con Spring Security y filtra `Authentication::isAuthenticated` ([Spring Data JPA 4.2.0, *Auditing*](https://docs.spring.io/spring-data/jpa/reference/auditing.html)). **Qué no es:** un campo del Command. Si `AltaDeTramoCommand` tuviera un autor, el controlador tendría que llenarlo, y cualquier otro que llame al caso de uso podría poner el que quisiera; con el puerto, el caso de uso ni lo ve. Tampoco es un autor por defecto («sistema», «anónimo»): una fila firmada por nadie en particular es una fila sin trazabilidad que parece tenerla.

**¿Qué pasa con los datos que el cliente manda de más en el cuerpo?**

**Respuesta: si el contrato de entrada no tiene un campo para ellos, no llegan a ninguna parte: el deserializador los ignora y el pedido sigue; si lo tuviera, el cliente podría escribir lo que el servidor debía decidir, que es la falla llamada asignación masiva.**

La guía de OWASP la describe así: «Software frameworks sometimes allow developers to automatically bind HTTP request parameters into program code variables»; «Attackers can sometimes use this methodology to create new parameters that the developer never intended»; «This is called a Mass Assignment vulnerability», y en ASP.NET MVC se la conoce como «Autobinding». Su primera defensa es la que usa la guía desde [T-N3.1.5](#t-n3-1-5): «Prefer dedicated input objects, such as Data Transfer Objects (DTOs), containing only fields the caller may edit» ([OWASP Cheat Sheet Series, *Mass Assignment*](https://cheatsheetseries.owasp.org/cheatsheets/Mass_Assignment_Cheat_Sheet.html)). `AltaDeTramoRequest` tiene cuatro campos (código, superficie y dos progresivas) y ninguno de autor. Lo que sobra en el JSON se descarta: «By default, if the JSON payload you're deserializing contains properties that don't exist in the plain old CLR object (POCO) type, they're simply ignored» ([Microsoft Learn, *Handle unmapped members during deserialization*](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members)). EJ-N3.15 lo mide en esta API: un alta con `"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"` responde 201 y la fila guarda `operador` (paso 6). **Qué no es:** un error de validación. El pedido es válido y no da 400: los campos de más no se rechazan, se ignoran. La misma página de Microsoft dice cómo rechazarlos (`JsonUnmappedMemberHandling.Disallow`, desde .NET 8); en esta API no se probó, y qué código respondería: SIN VERIFICAR. Ignorarlos alcanza para el autor, porque ningún campo del contrato lo recibe; la prueba del contrato (parte 4) cuida que siga así.

El artefacto que deja esta sección, el alta con el autor de la sesión y su prueba con un autor falso, es el que usa la pregunta siguiente: si el autor ya es la persona, ¿con qué cuenta entra la aplicación a la base, y qué no le dejo hacer? ([T-N3.6.2](#t-n3-6-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta del tramo guarda como autor a la persona de la sesión (HC-8, criterios 1 y 2), medido en EJ-N3.15 | C3: es la parte esencial, la del compromiso del perfil C |
| E2 | El bacheo usa el mismo puerto y el mismo adaptador; el interceptor tiene que anotar también la entidad del bacheo (HC-8, criterio 4) | El alta del bacheo existe sin identidad (EJ-N4.11, [U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)); la subcadena de identidad (EJ-N3.9 → EJ-N3.15) no la tiene: ningún ejemplo mide su autor |
| E3 | El autor no lo pone la aplicación: el técnico edita desde QGIS con su cuenta y la base firma con ella ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), medido en EJ-N2.11) | C3: es de los Bloques, en ampliación; QGIS se conecta en [U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3) |
| E4 a E6 · No aplica | E4 levanta lo mismo en otra computadora sin cambiar de dónde sale el autor; E5 es de la guía 7 (su receptor en la API, T-N13.8.3, A CONSTRUIR, tomaría el autor de esta unidad, como propuesta de la guía 7); E6 no escribe tramos en la guía 1 | — |
| E7 | El segundo criterio de HC-8 («un pedido de alta que trae en el cuerpo otro autor») es, escrito como prueba, la prueba de este tema | — |

En C1: con el desarrollo tradicional (B), «el autor es el de la identidad» es un criterio de aceptación de la historia del alta, y su prueba es la de la evaluación; con SDD (C), la regla del Plan entra a la especificación como requisito, y la verificación corre la misma prueba con el autor falso.

#### 4. Ejemplos concretos

**EJ-N3.15 (AC, construido): el alta con el autor de la sesión y la prueba de suplantación.** Lo que demuestra, sus precondiciones, el resultado esperado y dónde está, en la apertura. Aquí, lo que se escribe a mano, cómo se corre y qué imprimió.

**Cómo se arma.** Se parte de una copia de EJ-N3.11 ([U-N3.4](#u-n3-4)) y se le suman, sin cambios, los archivos de trazabilidad de EJ-N2.11 ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), donde están completos): `IAutorActual.cs` en Application; `AutorInterceptor.cs`, `ColumnasDeTrazabilidad.cs` y `SinAutor.cs` en `Persistence/Trazabilidad/`; las cuatro columnas en la sombra de `TramoConfiguration.cs`, sin la baja lógica; y la migración `Trazabilidad`, cuyo SQL está en [T-N3.6.2](#t-n3-6-2). El registro en Infrastructure queda así frente a EJ-N3.11:

```diff
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.Infrastructure/DependencyInjection.cs
+++ EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/DependencyInjection.cs
@@ -1,6 +1,7 @@
 using Microsoft.AspNetCore.Identity;
 using Microsoft.EntityFrameworkCore;
 using Microsoft.Extensions.DependencyInjection;
+using Microsoft.Extensions.DependencyInjection.Extensions;
 using Tramos.Application;
 using Tramos.Application.Lectura;
 using Tramos.Domain;
@@ -8,6 +9,7 @@
 using Tramos.Infrastructure.Persistence.Consultas;
 using Tramos.Infrastructure.Persistence.Cuentas;
 using Tramos.Infrastructure.Persistence.Repositories;
+using Tramos.Infrastructure.Persistence.Trazabilidad;
 
 namespace Tramos.Infrastructure;
 
@@ -22,7 +24,15 @@
         // El proveedor. Es la única línea que nombra el motor: el laboratorio decía UseSqlite; el motor del
         // organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
         // Las opciones se arman la primera vez que alguien pide el contexto: sin cadena, el error sale ahí.
-        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(Cadena(cadenaDeConexion)));
+        services.AddDbContext<TramosDbContext>((proveedor, opciones) => opciones
+            .UseNpgsql(Cadena(cadenaDeConexion))
+            // Toda escritura de la aplicación lleva el autor: lo anota el interceptor, con el autor de este pedido.
+            .AddInterceptors(proveedor.GetRequiredService<AutorInterceptor>()));
+
+        // Quién escribe. Sin identidad registrada, SinAutor: la escritura de un tramo falla en vez de inventar un autor.
+        // Quien conoce la identidad (la API, con la persona de la sesión) registra su IAutorActual antes, y éste no entra.
+        services.TryAddScoped<IAutorActual, SinAutor>();
+        services.AddScoped<AutorInterceptor>();
 
         // Las cuentas del panel, en la misma base y en su esquema. Su historial de migraciones va aparte, en
         // identidad.__EFMigrationsHistory: las migraciones del caso y las de las cuentas no se pisan.
```

`TryAddScoped` registra `SinAutor` sólo si nadie registró antes un `IAutorActual`. Por eso la API registra su adaptador antes de llamar a `AddInfrastructure`.

**El adaptador, en la WebAPI** (`src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs`), completo:

```csharp
using Tramos.Application;

namespace Tramos.WebAPI.Cuentas;

/// <summary>
/// El autor de una escritura, en la API: el nombre de cuenta de la persona de la sesión. Es el adaptador del puerto
/// IAutorActual (Application lo declara sin saber nada de HTTP ni de cookies; aquí se responde con el pedido en curso).
///
/// Sale del ClaimsPrincipal que armó la autenticación al leer la cookie, que la API cifró al ingresar: quien llama no
/// lo puede escribir. Nada del cuerpo, de la ruta ni de un encabezado cuenta: el pedido de alta ni siquiera tiene un
/// campo de autor. Si en este pedido no hay una persona autenticada, no hay autor y la escritura falla.
/// </summary>
public class AutorDeLaSesion(IHttpContextAccessor accesor) : IAutorActual
{
    public string NombreDeCuenta =>
        accesor.HttpContext?.User.Identity is { IsAuthenticated: true, Name: { Length: > 0 } nombre }
            ? nombre
            : throw new InvalidOperationException(
                "No hay una persona autenticada en este pedido: sin autor no se escribe.");
}
```

El patrón `{ IsAuthenticated: true, Name: { Length: > 0 } nombre }` pregunta tres cosas a la vez: que haya identidad, que esté autenticada y que tenga un nombre no vacío; si las tres se cumplen, deja el nombre en `nombre`.

**El registro, en `Program.cs`**, frente a EJ-N3.11:

```diff
--- EJ-N3.11-Politicas-Por-Nivel/src/EJ-N3.11.Tramos.WebAPI/Program.cs
+++ EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.WebAPI/Program.cs
@@ -1,6 +1,7 @@
 using Microsoft.AspNetCore.Authorization;
 using Microsoft.AspNetCore.DataProtection;
 using Microsoft.AspNetCore.Identity;
+using Tramos.Application;
 using Tramos.Application.AltaDeTramo;
 using Tramos.Application.Lectura;
 using Tramos.Contracts.Cuentas;
@@ -13,6 +14,11 @@
 
 // La base: la cadena de conexión «Tramos» sale de la configuración (en desarrollo, de la variable de entorno
 // ConnectionStrings__Tramos; nunca del repositorio). Program.cs no nombra el motor: lo elige AddInfrastructure.
+// Quién escribe: el autor de cada alta sale de la persona de la sesión (la cookie que leyó la autenticación), nunca
+// del cuerpo del pedido. Va antes de AddInfrastructure, que sólo registra su SinAutor si nadie registró un autor.
+builder.Services.AddHttpContextAccessor();
+builder.Services.AddScoped<IAutorActual, AutorDeLaSesion>();
+
 builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Tramos"));
 
 builder.Services.AddControllers();                 // los controladores, con su validación
```

`AddScoped` crea un `AutorDeLaSesion` por pedido, el mismo ámbito que el `DbContext` y el interceptor ([U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3)).

**El contrato del alta** (`src/EJ-N3.15.Tramos.Contracts/AltaDeTramoRequest.cs`): frente a EJ-N3.11 sólo cambia el comentario; lo que importa es lo que no tiene.

```csharp
using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un tramo (el cuerpo JSON del POST). Es el contrato de entrada, separado
/// de la entidad: Tramo no se puede armar desde afuera (su constructor es privado) y no todo lo que tiene lo
/// decide quien llama (el Id lo pone el sistema, y el autor sale de la sesión: no hay campo para mandarlo).
/// Los atributos controlan la forma del pedido, no las reglas del tramo: si falta una progresiva o la superficie
/// no es una palabra del catálogo, la API responde 400 sin llegar al caso de uso. El código no lleva [Required]:
/// el diccionario de datos lo hace obligatorio en el alta, y eso lo decide el caso de uso (422), como su formato,
/// que su ruta exista, el rango y los decimales de las progresivas o que la de destino sea mayor que la de origen.
/// </summary>
public record AltaDeTramoRequest(
    string? Codigo,
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
```

El controlador tampoco cambia, salvo un comentario: traduce los mismos cuatro datos al Command y no nombra al autor.

**Las pruebas sin base** (`tests/EJ-N3.15.Tramos.WebAPI.Tests/AutorDeLaSesionTests.cs`), completas. Prueban el adaptador con un pedido armado a mano y que ni el contrato ni el Command tengan dónde llevar un autor:

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Tramos.Application.AltaDeTramo;
using Tramos.Contracts;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// De dónde sale el autor, sin base y sin servidor: el adaptador AutorDeLaSesion con un pedido armado a mano, y el
/// contrato y el Command del alta, que no tienen dónde llevar un autor.
/// </summary>
public class AutorDeLaSesionTests
{
    private static AutorDeLaSesion ConUsuario(ClaimsPrincipal? usuario)
    {
        var accesor = new HttpContextAccessor();
        if (usuario is not null)
            accesor.HttpContext = new DefaultHttpContext { User = usuario };
        return new AutorDeLaSesion(accesor);
    }

    [Test]
    public void El_autor_es_el_nombre_de_la_persona_autenticada()
    {
        // Como lo arma la autenticación al leer la cookie: una identidad con su esquema y el nombre de cuenta.
        var identidad = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "ana.carga") }, IdentityConstants.ApplicationScheme);
        var autor = ConUsuario(new ClaimsPrincipal(identidad));

        TestContext.Out.WriteLine($"IsAuthenticated = {identidad.IsAuthenticated}, Name = {identidad.Name}");
        Assert.That(autor.NombreDeCuenta, Is.EqualTo("ana.carga"));
    }

    [Test]
    public void Un_nombre_sin_autenticacion_no_es_autor()
    {
        // Un nombre suelto, sin esquema de autenticación: nadie lo verificó. No alcanza con que diga «admin».
        var identidad = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "admin") });
        var autor = ConUsuario(new ClaimsPrincipal(identidad));

        TestContext.Out.WriteLine($"IsAuthenticated = {identidad.IsAuthenticated}, Name = {identidad.Name}");
        var error = Assert.Throws<InvalidOperationException>(() => _ = autor.NombreDeCuenta);
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void Sin_pedido_no_hay_autor()
    {
        var error = Assert.Throws<InvalidOperationException>(() => _ = ConUsuario(null).NombreDeCuenta);
        TestContext.Out.WriteLine(error!.Message);
    }

    [Test]
    public void Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor()
    {
        foreach (var tipo in new[] { typeof(AltaDeTramoRequest), typeof(AltaDeTramoCommand) })
        {
            var campos = tipo.GetProperties().Select(p => p.Name).ToList();
            TestContext.Out.WriteLine($"{tipo.Name}: {string.Join(", ", campos)}");
            Assert.That(campos, Has.None.Contains("Autor"));
        }
    }
}
```

**Las pruebas con base** (`tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/AutorSinSuplantacionTests.cs`), completas. Levantan la API entera dentro del proceso de la prueba (`WebApplicationFactory`, [U-N3.2](#u-n3-2)) contra PostgreSQL, ingresan con `operador` y leen la fila con SQL, aparte de la API, porque la API no publica el autor:

```csharp
using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.Infrastructure.Persistence;
using Tramos.WebAPI.Cuentas;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// El autor sin suplantación (historia HC-8 del caso): el alta guarda como autor el nombre de cuenta de la persona de
/// la sesión, con la fecha del servidor, aunque el cuerpo del pedido traiga otro autor. La fila se lee aparte de la
/// API, con SQL: la API no publica el autor (TramoResponse no lo tiene).
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AutorSinSuplantacionTests : ApiConBase
{
    /// <summary>Un alta válida que, además, trae un autor en el cuerpo: tres nombres que no son los de quien llama.</summary>
    private static string AltaConAutorFalso(string codigo) =>
        $$"""{"codigo":"{{codigo}}","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}""";

    [Test]
    public async Task El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo()
    {
        var antes = DateTimeOffset.UtcNow;
        var (estado, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990040"));
        var despues = DateTimeOffset.UtcNow;
        Assert.That(estado, Is.EqualTo(HttpStatusCode.Created));

        var fila = await TrazabilidadDeAsync("RN99990040");
        Assert.That(fila.AutorDelAlta, Is.EqualTo(Operador), "el autor del alta es la cuenta de la sesión");
        Assert.That(fila.AutorDeLaModificacion, Is.EqualTo(Operador));
        Assert.That(fila.AutorDelAlta, Is.Not.AnyOf("consulta", "admin"), "ningún autor del cuerpo cuenta");

        // La fecha la puso la base al escribir, no la mandó nadie: cae entre el antes y el después del pedido (con un
        // margen de un segundo para los relojes) y, recién dada de alta, el alta y la modificación son la misma.
        Assert.That(fila.FechaDeAlta, Is.InRange(antes.AddSeconds(-1), despues.AddSeconds(1)));
        Assert.That(fila.FechaDeModificacion, Is.EqualTo(fila.FechaDeAlta));
    }

    [Test]
    public async Task Cada_cuenta_de_carga_firma_con_su_nombre()
    {
        const string otraCuenta = "otra.carga";
        var clave = $"Prueba-1{Guid.NewGuid():N}";
        await using (var ambito = Servicios.CreateAsyncScope())
        {
            var cuentas = ambito.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            await RolesDeLosNiveles.CrearCuentaAsync(cuentas, otraCuenta, clave, Niveles.Carga);
        }
        var otra = await ClienteDe(otraCuenta, clave);

        // Las dos cuentas mandan el mismo cuerpo, con el mismo autor falso; sólo cambia la cookie.
        var (primera, _, _) = await PedirAsync(HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990040"));
        var (segunda, _, _) = await PedirAsync(otra, HttpMethod.Post, "/api/tramos", AltaConAutorFalso("RN99990050"));
        Assert.That(primera, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(segunda, Is.EqualTo(HttpStatusCode.Created));

        Assert.That((await TrazabilidadDeAsync("RN99990040")).AutorDelAlta, Is.EqualTo(Operador));
        Assert.That((await TrazabilidadDeAsync("RN99990050")).AutorDelAlta, Is.EqualTo(otraCuenta));
        Assert.That((await TrazabilidadDeAsync("RN99990020")).AutorDelAlta, Is.EqualTo(AutorDeLaSiembra));
    }

    private record Trazabilidad(
        string AutorDelAlta, string AutorDeLaModificacion, DateTimeOffset FechaDeAlta,
        DateTimeOffset FechaDeModificacion, string CuentaDeLaBase);

    /// <summary>
    /// Las columnas de la trazabilidad de un tramo, leídas con SQL, aparte de la API. También la cuenta con que la
    /// aplicación se conecta a la base (session_user): es otra identidad, la de la base, y no es el autor.
    /// </summary>
    private async Task<Trazabilidad> TrazabilidadDeAsync(string codigo)
    {
        await using var ambito = Servicios.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<TramosDbContext>();
        var conexion = db.Database.GetDbConnection();
        await conexion.OpenAsync();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = """
            SELECT "AutorDelAlta", "AutorDeLaModificacion", "FechaDeAlta", "FechaDeModificacion", session_user::text
            FROM "Tramos" WHERE "Codigo" = @codigo
            """;
        var parametro = comando.CreateParameter();
        parametro.ParameterName = "codigo";
        parametro.Value = codigo;
        comando.Parameters.Add(parametro);

        await using var lector = await comando.ExecuteReaderAsync();
        Assert.That(await lector.ReadAsync(), Is.True, $"el tramo {codigo} está en la base");
        var fila = new Trazabilidad(
            lector.GetString(0), lector.GetString(1),
            lector.GetFieldValue<DateTimeOffset>(2), lector.GetFieldValue<DateTimeOffset>(3), lector.GetString(4));
        TestContext.Out.WriteLine(
            $"# {codigo} en la base: AutorDelAlta = {fila.AutorDelAlta}, AutorDeLaModificacion = " +
            $"{fila.AutorDeLaModificacion}, FechaDeAlta = {fila.FechaDeAlta:O}, FechaDeModificacion = " +
            $"{fila.FechaDeModificacion:O}; la aplicación se conecta como {fila.CuentaDeLaBase}");
        return fila;
    }
}
```

**La siembra de las pruebas firma con su propio autor.** La clase base de las pruebas con base, `ApiConBase.cs` (completa en [U-N3.3](#u-n3-3), con los cambios de EJ-N3.11 en [U-N3.4](#u-n3-4)), cargaba los dos tramos del conjunto de ejemplo con el contexto de la API. Ahora ese contexto pide el autor a la persona de la sesión, y la preparación de la prueba no tiene pedido ni sesión: `AutorDeLaSesion` lanzaría y no se escribiría nada. La preparación usa un contexto propio que firma `siembra.de.prueba`:

```diff
--- EJ-N3.11-Politicas-Por-Nivel/tests/EJ-N3.11.Tramos.WebAPI.Tests/Api/ApiConBase.cs
+++ EJ-N3.15-Autor-Sin-Suplantacion/tests/EJ-N3.15.Tramos.WebAPI.Tests/Api/ApiConBase.cs
@@ -7,10 +7,13 @@
 using Microsoft.EntityFrameworkCore;
 using Microsoft.Extensions.DependencyInjection;
 using Npgsql;
+using Tramos.Application;
 using Tramos.Contracts.Cuentas;
 using Tramos.Domain;
 using Tramos.Infrastructure.Persistence;
 using Tramos.Infrastructure.Persistence.Cuentas;
+using Tramos.Infrastructure.Persistence.Repositories;
+using Tramos.Infrastructure.Persistence.Trazabilidad;
 using Tramos.WebAPI.Cuentas;
 
 namespace Tramos.WebAPI.Tests.Api;
@@ -38,6 +41,12 @@
     protected const string DeConsulta = "consulta";
     protected static readonly string ClaveDeConsulta = $"Prueba-1{Guid.NewGuid():N}";
 
+    /// <summary>
+    /// El autor de los dos tramos del conjunto de ejemplo: los carga la preparación de la prueba, fuera de un pedido
+    /// y sin sesión, así que no hay persona de la que sacar el autor. Nombre ILUSTRATIVO.
+    /// </summary>
+    protected const string AutorDeLaSiembra = "siembra.de.prueba";
+
     private string _conexion = "";
     private WebApplicationFactory<Program> _fabrica = null!;
     protected HttpClient Cliente { get; private set; } = null!;
@@ -90,11 +99,21 @@
             Ruta.Crear("RN9999", "Ruta de ejemplo", 1),
             Ruta.Crear("RN9998", "Ruta del puerto", 1),
             Ruta.Crear("RH0001", "Ruta del sur", 2));
-        var tramos = ambito.ServiceProvider.GetRequiredService<ITramoRepository>();
-        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
-        await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
         await db.SaveChangesAsync();
 
+        // Los dos tramos, con un contexto propio: el de la API toma el autor de la persona de la sesión, y aquí no hay
+        // pedido ni sesión (sin autor, no se escribe). Este contexto firma con el autor de la siembra.
+        await using (var siembra = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
+                         .UseNpgsql(_conexion)
+                         .AddInterceptors(new AutorInterceptor(new AutorFijo(AutorDeLaSiembra)))
+                         .Options))
+        {
+            var tramos = new TramoRepository(siembra);
+            await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990020"), Superficie.Pavimentada, 0m, 12.5m));
+            await tramos.AddAsync(Tramo.Crear(CodigoDeTramo.Crear("RN99990030"), Superficie.NoPavimentada, 12.5m, 20m));
+            await siembra.SaveChangesAsync();
+        }
+
         // Las cuentas, en su esquema, con su propia migración; los roles de los niveles y las dos cuentas de las pruebas.
         await ambito.ServiceProvider.GetRequiredService<CuentasDbContext>().Database.MigrateAsync();
         await RolesDeLosNiveles.CrearSiFaltanAsync(ambito.ServiceProvider);
@@ -152,4 +171,10 @@
 
         return (respuesta.StatusCode, respuesta, cuerpo);
     }
+
+    /// <summary>Un autor dado, para lo que se escribe fuera de un pedido (la siembra de la prueba).</summary>
+    private sealed class AutorFijo(string nombreDeCuenta) : IAutorActual
+    {
+        public string NombreDeCuenta { get; } = nombreDeCuenta;
+    }
 }
```

Las pruebas con base de Infrastructure también escriben ahora con un autor fijo (`tests/EJ-N3.15.Tramos.Infrastructure.Tests/ConBase/AutorFijo.cs`), y la que cuenta migraciones espera tres: `Inicial`, `Bacheos` y `Trazabilidad`.

**Cómo se corre.** Dos contenedores en la misma red, la base y el SDK, con la carpeta del repositorio montada (desde la raíz del repositorio de guías; `guias` es la clave del contenedor de prueba, ILUSTRATIVA; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run -d --rm --name ej-n3-15-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-15-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Dentro del contenedor del SDK:

```bash
dotnet tool restore
dotnet build EJ-N3.15-Autor-Sin-Suplantacion.slnx
dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx --no-build                     # sin la variable de las pruebas: 130 en verde, 67 ignoradas (las de base)

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test EJ-N3.15-Autor-Sin-Suplantacion.slnx --no-build                     # con base: 197 en verde

dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --no-build \
  --filter "FullyQualifiedName~AutorSinSuplantacionTests|FullyQualifiedName~AutorDeLaSesionTests" \
  --logger "console;verbosity=normal"                                          # lo que imprimen las seis del autor
```

Al terminar, `docker stop ej-n3-15-pg` desde afuera. La base vive en `--tmpfs`: no queda nada.

**Lo que imprimieron las seis pruebas del autor** (`SALIDA.md`, paso 6):

```text
$ dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests --no-build --filter "FullyQualifiedName~AutorSinSuplantacionTests|FullyQualifiedName~AutorDeLaSesionTests" --logger "console;verbosity=normal"
(…)
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/cc39624e-4b11-4dc7-a671-1882d8dd404f

> POST /api/tramos
> {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/5b87f4e6-de10-4705-89b0-f85e1019c22d

# RN99990040 en la base: AutorDelAlta = operador, AutorDeLaModificacion = operador, FechaDeAlta = 2026-12-09T13:33:03.0477500+00:00, FechaDeModificacion = 2026-12-09T13:33:03.0477500+00:00; la aplicación se conecta como postgres
# RN99990050 en la base: AutorDelAlta = otra.carga, AutorDeLaModificacion = otra.carga, FechaDeAlta = 2026-12-09T13:33:03.0710410+00:00, FechaDeModificacion = 2026-12-09T13:33:03.0710410+00:00; la aplicación se conecta como postgres
# RN99990020 en la base: AutorDelAlta = siembra.de.prueba, AutorDeLaModificacion = siembra.de.prueba, FechaDeAlta = 2026-12-09T13:33:02.2371230+00:00, FechaDeModificacion = 2026-12-09T13:33:02.2371230+00:00; la aplicación se conecta como postgres

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5,"autor":"consulta","autorDelAlta":"admin","autorDeLaModificacion":"admin"}
< 201 Created
< Location: http://localhost/api/tramos/d2ed645a-c5b9-42bf-8db2-cfda9f0132be

# RN99990040 en la base: AutorDelAlta = operador, AutorDeLaModificacion = operador, FechaDeAlta = 2026-12-09T13:33:03.3680540+00:00, FechaDeModificacion = 2026-12-09T13:33:03.3680540+00:00; la aplicación se conecta como postgres

IsAuthenticated = True, Name = ana.carga

AltaDeTramoRequest: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm
AltaDeTramoCommand: Codigo, Superficie, ProgresivaOrigenKm, ProgresivaDestinoKm

No hay una persona autenticada en este pedido: sin autor no se escribe.

IsAuthenticated = False, Name = admin
No hay una persona autenticada en este pedido: sin autor no se escribe.

(…)
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [1 s]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [282 ms]
  Passed El_autor_es_el_nombre_de_la_persona_autenticada [< 1 ms]
  Passed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [< 1 ms]
  Passed Sin_pedido_no_hay_autor [1 ms]
  Passed Un_nombre_sin_autenticacion_no_es_autor [< 1 ms]

Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 2.9686 Seconds
[rc=0]

```

Se lee así. Las dos primeras altas son de la prueba de las dos cuentas: el mismo cuerpo, con tres autores falsos, y dos cookies distintas; cada fila guarda la cuenta de su cookie (`operador`, `otra.carga`), y el tramo de la siembra conserva el suyo. La tercera alta es la de la prueba principal. Las fechas del alta y de la modificación son iguales, y las puso la base ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)). La última línea de cada `#` dice con qué cuenta entra la aplicación a la base: `postgres`, que no es el autor ([T-N3.6.2](#t-n3-6-2)). Después vienen las pruebas sin base: el nombre autenticado es autor; el nombre sin autenticar, no; sin pedido, tampoco; y el contrato y el Command no tienen campo de autor.

**Falla 1: la API le cree al cuerpo.** Se cambian tres archivos por una versión que acepta el autor del cuerpo: el contrato suma un campo `Autor`, el controlador lo guarda en `HttpContext.Items` y el adaptador lo prefiere a la identidad. Para reproducirla, se aplican a mano los cambios de los tres `diff`, se corre la misma orden de pruebas sin `--no-build`, y después se vuelve a los archivos originales (con `git checkout` sobre los tres archivos, o copiándolos de vuelta). Lo que se cambió y lo que respondió (`SALIDA.md`, paso 7, con las trazas de pila recortadas):

```text
(…)
# RN99990040 en la base: AutorDelAlta = consulta, AutorDeLaModificacion = consulta, FechaDeAlta = 2026-12-09T13:33:11.4165030+00:00, FechaDeModificacion = 2026-12-09T13:33:11.4165030+00:00; la aplicación se conecta como postgres

  Failed Cada_cuenta_de_carga_firma_con_su_nombre [3 s]
(…)
  Expected: "operador"
  But was:  "consulta"
(…)
  Failed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [435 ms]
(…)
  Failed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [4 ms]
(…)
  Expected: no item String containing "Autor"
  But was:  < "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Autor" >
(…)
Test Run Failed.
Total tests: 6
     Passed: 3
     Failed: 3
```

Compila, cada alta responde 201, con los mismos dos pedidos del paso 6 (recortados aquí; están en el paso 7 de la `SALIDA.md`), y no hay ningún aviso: `operador` dio de alta un tramo y la fila quedó firmada por `consulta`, una cuenta de nivel 1 que ni siquiera puede dar de alta ([U-N3.4](#u-n3-4)). La autorización hizo bien su trabajo, porque dejó pasar a quien podía escribir; el autor lo eligió el cuerpo. De las seis pruebas del autor, tres quedan en rojo, y la del contrato encuentra el campo nuevo (`Autor`) aunque nadie haya mirado la base. Con la suite entera y la misma API, las tres son las únicas en rojo: 194 de 197 pasan, y ninguna otra prueba ve el autor cambiado (`SALIDA.md`, paso 7b).

**Falla 2: la API no dice de dónde sale el autor.** Se borra de `Program.cs` la línea que registra `AutorDeLaSesion`; queda el `SinAutor` de Infrastructure. Para reproducirla:

```bash
sed -i '/AddScoped<IAutorActual, AutorDeLaSesion>/d' src/EJ-N3.15.Tramos.WebAPI/Program.cs
dotnet test tests/EJ-N3.15.Tramos.WebAPI.Tests \
  --filter "FullyQualifiedName~AutorSinSuplantacionTests.El_alta_guarda|FullyQualifiedName~AltaYConsultaTests.Alta_valida" \
  --logger "console;verbosity=normal"
git checkout -- src/EJ-N3.15.Tramos.WebAPI/Program.cs     # o la copia del original
```

Lo que respondió (`SALIDA.md`, paso 8, recortado):

```text
(…)
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 500 Internal Server Error
(…)
  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [2 s]
(…)
Test Run Failed.
Total tests: 2
     Failed: 2
```

El alta válida, con autor en el cuerpo o sin él, responde 500. Y no escribe: leída la base después del 500, no hay ninguna fila `RN99990040`; quedan sólo los dos tramos de la siembra (`SALIDA.md`, paso 8b). El mensaje de la excepción no aparece en la respuesta, que es un `ProblemDetails` sin detalles, ni en esta salida; que el 500 venga de `SinAutor` también se deduce del código. Es la diferencia entre fallar y firmar con un autor inventado.

**Lo que no mide este ejemplo.** La otra vía, una cuenta de la base que no es la de la aplicación y firma con su nombre aunque la fila traiga otro autor, no se repite aquí: la midió EJ-N2.11 ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)), que prueba la vía de la aplicación con un autor fijo y cita este ejemplo para el autor de la identidad. El alta desde el panel existe en la guía sin identidad (EJ-N4.10 y EJ-N4.11, [U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)), pero no en la subcadena de identidad (EJ-N3.9 → EJ-N3.15); como el panel pasa por la API con la cookie de la persona ([U-N3.3](#u-n3-3)), su alta debería quedar firmada igual, pero no se corrió: SIN VERIFICAR. Tampoco se midió el autor del bacheo (HC-8, criterio 4).

#### 5. Preguntas guía

- ¿De qué dato de la identidad sale el nombre de cuenta, y qué propiedad hay que mirar antes de usarlo?
  *Pista:* la segunda pregunta de la parte 2, y la prueba `Un_nombre_sin_autenticacion_no_es_autor` en la parte 4.
- ¿Qué prueba manda un autor falso, qué lee y dónde lo lee?
  *Pista:* `El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo` y su método `TrazabilidadDeAsync`, en la parte 4.
- Si un compañero agrega un campo `Autor` al contrato «por si hace falta», ¿qué prueba se pone en rojo y por qué no alcanza con mirar el código HTTP?
  *Pista:* la falla 1 de la parte 4, y la cuarta pregunta de la parte 2.
- ¿Por qué Application no lee `HttpContext`, y qué pasa si nadie registra el adaptador?
  *Pista:* la tercera pregunta de la parte 2 y la falla 2 de la parte 4.
- ¿Por qué la siembra de las pruebas necesita su propio autor?
  *Pista:* el `diff` de `ApiConBase.cs` en la parte 4.
- ¿Cuándo no aplica? Cuando el autor no lo pone la aplicación: la edición desde QGIS, en ampliación, que firma la base con la cuenta del técnico.
  *Pista:* la fila E3 de la parte 3 y [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El contrato de alta tiene un campo `Autor` y el controlador lo pasa al Command | El contrato no tiene campo de autor; el autor sale de `HttpContext.User` por un puerto de Application |
| El adaptador devuelve `User.Identity.Name` sin mirar si está autenticado, o devuelve «anónimo» si no hay nombre | El adaptador exige `IsAuthenticated` y un nombre no vacío; si faltan, lanza y no se escribe |
| La prueba del autor da de alta y comprueba sólo el 201 | La prueba manda un autor falso, lee la fila en la base, aparte de la API, y compara con la cuenta de la sesión |
| Una sola cuenta de carga en las pruebas | Dos cuentas con el mismo cuerpo: cada una firma con su nombre |
| El autor de la siembra se toma de una sesión de prueba fingida en el pedido | La siembra, que no tiene pedido, firma con un autor fijo y declarado |

**Antipatrones.**
- *Confiar en el cliente:* tomar el autor del cuerpo, de la ruta o de un encabezado como `X-Usuario`. Todo lo que viaja en el pedido lo escribe quien llama.
- *El autor por defecto:* «si no hay usuario, sistema». Oculta justo el error que la falla 2 muestra.
- *Probar sólo el camino feliz:* una prueba sin autor falso no tiene cómo notar la API de la falla 1, porque nada en el cuerpo elige otro autor.
- *Capturar el `HttpContext` en el constructor* de un servicio que vive más que el pedido: Microsoft lo desaconseja; el adaptador lo lee en cada llamada.

**Puntos clave.**
- El autor es la persona de la sesión: sale del `ClaimsPrincipal` autenticado, nunca del pedido.
- Application pide el autor por un puerto; la API lo implementa con la identidad del pedido.
- Sin una persona autenticada no hay autor, y sin autor no se escribe.
- La falla peligrosa responde 201: el código HTTP no la muestra; la muestra una prueba con un autor falso que lee la base.

#### 7. Anexo

La prueba de suplantación es el artefacto de este tema. Comentada, por partes:

| Parte de la prueba | Pregunta que la guía |
| --- | --- |
| La cuenta que llama (`operador`, nivel 2) | ¿Puede esta cuenta escribir? Si no puede, la prueba mide la autorización y no el autor |
| El cuerpo con autores falsos (`autor`, `autorDelAlta`, `autorDeLaModificacion`) | ¿Probé cada nombre que alguien podría intentar, incluidos los de las columnas? |
| Los nombres falsos elegidos: una cuenta que existe (`consulta`) y un nombre que no es ninguna cuenta (`admin`) | ¿Ninguno es la cuenta que llama, para que el error se note? ¿Probé una cuenta real, que es la suplantación que importa? |
| El código esperado (201) | ¿El pedido es válido, para que la prueba llegue a escribir? |
| La lectura de la fila, aparte de la API | ¿Leo lo que quedó en la base y no lo que la API dice que quedó? |
| La comparación con la cuenta de la sesión | ¿Comparo con quien llamó, y no sólo con «distinto del falso»? |
| La segunda cuenta | ¿Dos cuentas con el mismo cuerpo dejan dos autores distintos? |

**Lista de verificación.**
- [ ] Ni el contrato de entrada ni el Command tienen un campo de autor, y una prueba lo comprueba.
- [ ] El adaptador exige una identidad autenticada con nombre; si no la hay, lanza.
- [ ] El adaptador se registra antes de `AddInfrastructure`.
- [ ] La prueba de suplantación manda un autor falso, lee la base y compara con la cuenta de la sesión.
- [ ] Hay una prueba con dos cuentas que firman cada una con su nombre.
- [ ] Lo que se escribe fuera de un pedido (siembra, tareas programadas) declara su autor.

**Fuentes.** Microsoft Learn: [*Use HttpContext in ASP.NET Core*](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context?view=aspnetcore-10.0) (actualizada el 2026-12-03); [*ClaimsIdentity.IsAuthenticated Property*](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsidentity.isauthenticated) (actualizada el 2026-07-01); [*Handle unmapped members during deserialization*](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members) (actualizada el 2025-01-31). [OWASP Cheat Sheet Series, *Mass Assignment*](https://cheatsheetseries.owasp.org/cheatsheets/Mass_Assignment_Cheat_Sheet.html). [Spring Data JPA 4.2.0, *Auditing*](https://docs.spring.io/spring-data/jpa/reference/auditing.html). Todas consultadas el 2026-12-09. Ejemplo: `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/` (`README.md`, `SALIDA.md`), revisión `aa7a889`. Caso: `01-Marco-De-Referencia/Caso-De-Estudio.md`, HC-8 y §4.5. Plan de Trabajo de la PPS: el compromiso del perfil C y la definición de terminado, y en los anexos la tabla «Trazabilidad».

<a id="t-n3-6-2"></a>
### T-N3.6.2 Cuentas separadas

Marca PPS: esencial · Escenarios: E1, E2 (E3 en ampliación) · Ejemplos: EJ-N3.15 (ver [T-N3.6.1](#t-n3-6-1): su migración y la cuenta con que entra la aplicación); EJ-N2.11 (AC, guía 1: ver [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir las dos identidades que hay detrás de cada escritura, la persona de la aplicación y la cuenta de la base, y a explicar por qué la aplicación, el técnico y la consulta no entran a la base con la misma cuenta.

**Qué se necesita.** [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), que enseña las cuentas y los permisos de la base, y [T-N3.6.1](#t-n3-6-1).

Esta sección no tiene pregunta propia: aplica a la identidad de la aplicación la de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), que es su dueña. Allí se aprende a crear una cuenta de la base por vía y a negarle lo que no le toca; aquí se aprende qué tiene que ver eso con el autor. La respuesta corta: en la aplicación hay muchas personas y una sola cuenta de la base, y en QGIS hay una cuenta de la base por persona. Por eso el autor de la aplicación lo dice la aplicación ([T-N3.6.1](#t-n3-6-1)) y el de QGIS lo dice la base, y la base tiene que saber cuál es cuál.

#### 2. Definición

**Pregunta: la de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), «¿Con qué identidad escribe cada vía y qué no le dejo hacer?»**

**Respuesta, aplicada a la identidad: la aplicación escribe con una sola cuenta de la base para todas las personas, y a cada persona la identifica la sesión; el técnico de QGIS y la consulta entran con cuentas propias de la base. Son identidades de dos sistemas distintos, y cada una responde una cosa distinta.**

El Plan de Trabajo de la PPS lo fija en su tabla «Cuentas»: «App (servicio): lee y escribe según nivel; no toca geometría, no borra físicamente, no cambia estructura. Técnico: alta de tramos, geometría, ruta y código; nada más. Consulta: lee todo; no modifica ni lee cuentas de la app. Contraseñas fuera del repo». Una **cuenta de la base** es el usuario de la cadena de conexión ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)); una **cuenta de la aplicación** es la de una persona en el sistema de identidad de la plataforma, con su nivel ([U-N3.3](#u-n3-3), [U-N3.4](#u-n3-4)). La cuenta de la base decide qué tablas y columnas puede tocar el programa, y la de la aplicación decide qué puede hacer la persona y qué nombre queda como autor. EJ-N3.15 imprime las dos en la misma línea: la fila dice `AutorDelAlta = operador` y la conexión dice que «la aplicación se conecta como postgres» (`SALIDA.md`, paso 6). **Qué no es:** la misma cuenta con dos nombres. El usuario `consulta` de las pruebas es una persona de nivel 1 de la aplicación; la cuenta «Consulta» del Plan es una cuenta de la base, para leer desde afuera de la aplicación. Tampoco es la autorización: los niveles 1 y 2 no llegan a la base, que sólo ve la cuenta de la aplicación ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)). Aplicada a la identidad, la separación de cuentas es lo que le permite a la base saber en quién confiar: el disparador de [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), que EJ-N3.15 trae en su migración `Trazabilidad`, pregunta con `pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER')` si la cuenta de la conexión es de la aplicación; si lo es, deja el autor que mandó, y si no, firma con `session_user`, que «is normally the user who initiated the current database connection; but superusers can change this setting with SET SESSION AUTHORIZATION» ([PostgreSQL 18, *System Information Functions and Operators*](https://www.postgresql.org/docs/18/functions-info.html), §9.27.1). Por eso, si el técnico de QGIS entrara con la cuenta de la aplicación, la base le creería el autor que escribiera, y el «sin suplantación» del Plan se perdería por esa vía; cómo está escrito el disparador, y por qué esa mitad vive en la base y no en la aplicación, es de [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1).

El artefacto que deja esta sección, la tabla de las identidades de cada vía, cierra la unidad; lo que sigue en la guía es [U-N3.7](#u-n3-7), opcional, con la otra topología de la identidad.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta por la API entra a la base con la cuenta de la aplicación, y la persona queda como autor | C3: en el compromiso, sólo la cuenta de la aplicación es esencial; su matriz de permisos es un entregable del perfil C |
| E2 | El bacheo entra con la misma cuenta; la migración de EJ-N3.15 le da alta y modificación sobre `Bacheos`, sin borrado, sólo a `tramos_aplicacion`, con la tabla entera y sin disparador (⚠ de la parte 4) | El alta del bacheo existe sin identidad (EJ-N4.11, [U-N4.3](Arquitectura-NET-Clean-4-Panel.md#u-n4-3)); ningún ejemplo de esta guía escribe todavía un bacheo con autor |
| E3 | El técnico entra con su cuenta, que no está en `tramos_aplicacion`, y la base firma con ella aunque la fila traiga otro autor (medido en EJ-N2.11) | C3: las cuentas de técnico y de consulta son de los Bloques, en ampliación; QGIS se conecta en [U-N9.3](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-3) |
| E4 | En otra computadora, los roles viajan en la migración; las cuentas con contraseña las crea quien administra la base, fuera del repositorio ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)) | — |
| E5 a E7 · No aplica | E5 es de la guía 7; E6 no escribe tramos en la guía 1; E7 es anterior al código | — |

#### 4. Ejemplos concretos

**EJ-N3.15 (ver [T-N3.6.1](#t-n3-6-1)).** De este ejemplo, esta sección usa dos cosas: la migración, que crea los roles de las dos vías y el disparador, y la cuenta con que se conectan las pruebas.

**La parte escrita a mano de la migración `Trazabilidad`**, tal como la imprime `dotnet ef migrations script Bacheos Trazabilidad --context TramosDbContext --project src/EJ-N3.15.Tramos.Infrastructure --startup-project src/EJ-N3.15.Tramos.WebAPI` (`SALIDA.md`, paso 3; las columnas generadas, antes, son las de [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)):

```sql
DO $$
BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
    CREATE ROLE tramos_aplicacion NOLOGIN;
  END IF;
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
    CREATE ROLE tramos_qgis NOLOGIN;
  END IF;
END $$;

GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Bacheos" TO tramos_aplicacion;

CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    NEW."FechaDeAlta" := now();
  ELSE
    NEW."FechaDeAlta" := OLD."FechaDeAlta";
    NEW."AutorDelAlta" := OLD."AutorDelAlta";
  END IF;
  NEW."FechaDeModificacion" := now();
  IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
    IF TG_OP = 'INSERT' THEN
      NEW."AutorDelAlta" := session_user;
    END IF;
    NEW."AutorDeLaModificacion" := session_user;
  END IF;
  RETURN NEW;
END $$;

CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
```

Frente a EJ-N2.11 cambia una sola cosa: la aplicación recibe también alta y modificación, sin `DELETE`, sobre `Bacheos`, la tabla que suma la cadena de esta guía; `tramos_qgis`, ninguna. Leídos en la base después de las pruebas, `tramos_aplicacion` tiene `INSERT, SELECT, UPDATE` sobre `Bacheos` y `Tramos`, y `tramos_qgis` sólo sobre `Tramos`, más `SELECT` sobre `Rutas` y `Zonas` (`SALIDA.md`, paso 8b). El disparador es el mismo, y sigue puesto sólo en `"Tramos"`.

⚠ **Los permisos de la tabla entera son una simplificación.** Como en [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1), `GRANT SELECT, INSERT, UPDATE ON "Tramos"` les da a las dos vías todas las columnas, lo que contradice los permisos por columna de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2) y la tabla «Cuentas» del Plan citada en la parte 2 («Técnico: alta de tramos, geometría, ruta y código; nada más»). Los bacheos ya no entran en esa línea: van sólo a `tramos_aplicacion`, porque según esa tabla el técnico no tiene nada que hacer con ellos. Y `"Bacheos"` no tiene columnas de trazabilidad ni disparador: la fecha y el autor de un bacheo no los guarda todavía ningún ejemplo de esta guía (la fila E2 de la parte 3). Lo que hay que copiar son los permisos por columna de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), no estos `GRANT`.

**La cuenta con que entran las pruebas.** Cada línea `#` del paso 6 termina con «la aplicación se conecta como postgres». `postgres` es el superusuario del contenedor de prueba, y para la base cuenta como miembro de `tramos_aplicacion`: EJ-N2.11 lo midió (`postgres · ¿es la aplicación? true`). Por eso, en estas pruebas, el disparador deja el autor que manda la aplicación. Es una comodidad de la prueba y no la forma de producción: la aplicación entra con una cuenta del rol `tramos_aplicacion`, sin permisos de superusuario ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2)). La mitad de la base ya está medida en EJ-N2.11: la cuenta `app_tramos`, del rol `tramos_aplicacion`, imprime `app_tramos · superusuario = false · ¿es la aplicación? true`, y con ella la prueba `Alta_desde_la_aplicacion_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor` pasa en verde ([T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)). Lo que no se corrió es la API de punta a punta con una cuenta así: SIN VERIFICAR. Le harían falta, además de los `GRANT` de esta migración, permisos sobre el esquema `identidad`, el de las cuentas de la aplicación, y sobre `__EFMigrationsHistory`, que esta migración no da; es una inferencia de lectura del código, también SIN VERIFICAR.

**EJ-N2.11 (AC, guía 1; ver [T-N2.5.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)).** Mide la otra mitad: la cuenta `carla_qgis`, que no es de la aplicación, mandó `ana.carga` como autor y la fila quedó con `carla_qgis` (`Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/SALIDA.md`). Lo que esta sección aporta es la lectura de las dos salidas juntas:

| Vía | Cuenta de la base | Quién es el autor | Quién lo decide | Medido en |
| --- | --- | --- | --- | --- |
| API (y el panel, que pasa por la API) | una, del rol `tramos_aplicacion` | la persona de la sesión | la aplicación ([T-N3.6.1](#t-n3-6-1)); la base le cree | EJ-N3.15, paso 6, como `postgres`; la base con `app_tramos`, en EJ-N2.11 |
| QGIS | una por técnico, fuera de `tramos_aplicacion` | la cuenta de la base | la base, con `session_user` | EJ-N2.11 |
| Consulta desde afuera | una, sólo lectura | no escribe | — | no se corrió en esta guía |

#### 5. Preguntas guía

- ¿Qué puede y qué no puede la cuenta de la base de la aplicación?
  *Pista:* la tabla «Cuentas» del Plan, citada en la parte 2, y los permisos por columna de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2); el ⚠ de la parte 4 dice por qué los `GRANT` de EJ-N3.15 no son la respuesta.
- ¿Qué cuenta es de la base y cuál de la aplicación, en la línea `#` del paso 6?
  *Pista:* la parte 2, «una cuenta de la base» y «una cuenta de la aplicación».
- Si el técnico de QGIS usara la cadena de conexión de la aplicación, ¿qué autor quedaría en la fila?
  *Pista:* el final de la parte 2 (`pg_has_role` y `session_user`) y el disparador de la parte 4.
- ¿Por qué las pruebas pueden conectarse como `postgres` y la aplicación en producción no?
  *Pista:* el párrafo «La cuenta con que entran las pruebas», en la parte 4.
- ¿Cuándo no aplica? ¿Qué parte no enseña este tema? Las cuentas y los roles de la base, su creación y sus permisos por columna: son de [T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2).
  *Pista:* la apertura de esta sección.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La aplicación y QGIS comparten la cadena de conexión | Una cuenta de la base por vía, y la de QGIS fuera del rol de la aplicación |
| La aplicación crea una cuenta de la base por persona del panel | Una sola cuenta de la base para la aplicación; la persona la identifica la sesión |
| La aplicación se conecta como superusuario «porque anda» | La aplicación entra con una cuenta del rol `tramos_aplicacion`, sin `DELETE` ni cambios de estructura; el superusuario queda para el contenedor de prueba |
| «Consulta» significa lo mismo en la base y en la aplicación | Se dice de qué sistema es cada cuenta: nivel 1 de la aplicación o cuenta de lectura de la base |

**Antipatrones.**
- *Una cuenta para todo:* con una sola cuenta, la base no puede distinguir a la aplicación de QGIS y le cree el autor a cualquiera.
- *La persona como cuenta de la base:* multiplica las contraseñas y deja la autorización de los niveles en manos de la base, que no la conoce.
- *Probar sólo con el superusuario* y dar por medido el permiso de la cuenta de la aplicación.

**Puntos clave.**
- Detrás de cada escritura hay dos identidades: la persona (aplicación) y la cuenta (base).
- La aplicación pone el autor de sus personas; la base, el de quien no es la aplicación.
- La separación de cuentas es lo que le permite a la base saber en quién confiar.

#### 7. Anexo

La tabla de las identidades por vía (la de la parte 4) es el artefacto de esta sección. No tiene archivo propio en la guía; se escribe en el ADR de la tarea 3 o junto a la matriz de permisos de la tarea 4 ([T-N2.2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-2), que comenta la tabla vía × permiso). Comentada, por columna:

| Columna | Pregunta que la guía |
| --- | --- |
| Vía | ¿Por dónde llega la escritura: API, panel, QGIS, un script? |
| Cuenta de la base | ¿Con qué usuario se abre la conexión, y está en el rol de la aplicación? |
| Quién es el autor | ¿El nombre que queda en la fila es una persona o una cuenta de la base? |
| Quién lo decide | ¿Lo decide la aplicación con la sesión, o la base con `session_user`? |
| Medido en | ¿Qué prueba lo demuestra, y con qué cuenta se corrió? |

**Lista de verificación.**
- [ ] Cada vía tiene su fila y su cuenta de la base.
- [ ] Ninguna cuenta que no sea de la aplicación está en el rol de la aplicación.
- [ ] La cuenta de la aplicación no es superusuario fuera de las pruebas.
- [ ] Cada fila dice qué prueba la mide; lo no medido lo dice.

**Fuentes.** [PostgreSQL 18, *System Information Functions and Operators*](https://www.postgresql.org/docs/18/functions-info.html), la versión de los ejemplos, consultada el 2026-12-09. Ejemplos: `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/SALIDA.md`, pasos 3 y 6, revisión `aa7a889`; `Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/SALIDA.md`. Plan de Trabajo de la PPS, anexos, tablas «Trazabilidad» y «Cuentas».

<a id="u-n3-7"></a>
## U-N3.7 Lo que no hace falta todavía

Marca PPS: opcional · Escenarios: sin escenario propio · Ejemplos: EJ-N3.7 (Ext pendiente: todavía no está publicado en su fuente; se usa sólo su topología; ver [T-N3.3.2](#t-n3-3-2))

**Qué es.** Al terminar [U-N3.3](#u-n3-3) y [U-N3.4](#u-n3-4), la persona ingresa al panel, la API sabe quién llama y cada nivel hace sólo lo que le toca. Mientras se construye eso van a aparecer otros nombres: OAuth 2.0, OpenID Connect, API key, servidor de autenticación, servicio a servicio, mTLS, BFF y la autenticación en una app de teléfono. Esta unidad no enseña a construir ninguno. Es una tabla para reconocerlos: qué problema resuelve cada uno, con qué pieza de esta guía se confunde y qué tendría que pedir el Plan para que hiciera falta.

**Para quién.** El practicante de cualquier perfil, y sobre todo el del perfil C (acceso y trazabilidad), que ya leyó [U-N3.3](#u-n3-3) y [U-N3.4](#u-n3-4) y quiere ubicar esos nombres cuando los encuentra en la documentación de ASP.NET Core, en un tutorial o en otro proyecto. Es de lectura opcional: el compromiso de 60 h del Plan de Trabajo de la PPS no nombra ninguno de estos mecanismos y ninguna unidad de la guía la tiene como prerrequisito. No tiene escenario propio: ninguno de los escenarios E1 a E7 del marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)) usa estos mecanismos, y E5, la carga sin señal, entra por la guía 7 (la fila de MAUI).

**Qué deja.** Completar, para los ocho mecanismos, la tabla «qué problema resuelve / por qué aquí no», con la frase del Plan que haría falta para pedir cada uno, y ubicar en ella la topología de EJ-N3.7. No tiene evaluación en el compromiso de la PPS: el lector se comprueba solo con las preguntas guía del final.

**Qué hay que saber antes.**
- [U-N3.3](#u-n3-3) (guía 1, «Autenticación»), sobre todo [T-N3.3.1](#t-n3-3-1), autenticación frente a autorización, y [T-N3.3.2](#t-n3-3-2), cookie y token Bearer.
- [U-N3.4](#u-n3-4) (guía 1, «Autorización por niveles»): los niveles 1 y 2 como políticas que decide el servidor.
- [U-N3.6](#u-n3-6) (guía 1, «Identidad en la trazabilidad»): el autor sale de la identidad, no del cuerpo del pedido.
- [T-N3.2.4](#t-n3-2-4) (guía 1, «Esquema Bearer en Scalar»): el token de prueba de la API.

**Temas.** Ninguno: la unidad es una sola tabla de reconocimiento, sin secciones (el temario no le asigna temas).

**El criterio que ordena la tabla**

El Plan de Trabajo de la PPS pide, para la seguridad, dos cosas: que los usuarios del panel ingresen «con el sistema de identidad de la plataforma» y que la autorización se haga «en el servidor»; y el compromiso de 60 h entrega «niveles 1 y 2 y fecha y autor desde la aplicación». Con eso alcanza para el caso: una aplicación (el panel y su API), dos niveles, y un autor que sale de la identidad de quien ingresó (`Caso-De-Estudio.md` §3.2, HC-7 y HC-8). Criterio de esta guía: un mecanismo de seguridad entra cuando el Plan plantea el problema que ese mecanismo resuelve. Por eso cada fila de la tabla termina con la frase que el Plan tendría que decir para pedirlo; si esa frase no está, el mecanismo sólo agrega piezas que hay que configurar, desplegar y probar.

Las palabras que usa la tabla, en una frase cada una:
- **Credencial:** lo que quien llama presenta para probar quién es: una contraseña, una cookie, un token, una clave o un certificado.
- **Token de acceso:** una credencial con vencimiento que un emisor entrega y que una API acepta sin volver a pedir la contraseña.
- **Emisor de tokens** (en OAuth, *authorization server*, servidor de autorización): el programa que comprueba quién es la persona o la aplicación y entrega los tokens.
- **Servidor de recursos** (*resource server*): la API que guarda los datos protegidos y acepta tokens; en el caso, la API del tramo.
- **Cliente:** el programa que llama a la API; en el caso, el panel.
- **Proveedor de identidad:** un servicio, propio o de otra organización, que guarda las cuentas y hace el ingreso por todas las aplicaciones que confían en él.
- **Ingreso único** (*single sign-on*, SSO): ingresar una vez y entrar a varias aplicaciones con la misma cuenta.
- **Certificado:** un archivo firmado que asocia una clave con un nombre; TLS, la capa que cifra HTTPS, lo usa para que una parte pruebe quién es.
- **Delegar:** dejar que un programa actúe en nombre de una persona sin darle la contraseña de esa persona.
- **MAUI** (.NET MAUI): el marco de .NET para escribir una app que se instala en el teléfono; lo enseña la guía 7.
- **ADR** (registro de decisión de arquitectura): un documento corto con una decisión, el problema que la pidió y la alternativa descartada ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)).

**El caso hoy, y dónde entraría cada mecanismo**

Las flechas llenas son lo que el caso construye; las punteadas, dónde aparecería cada mecanismo si el Plan lo pidiera.

```mermaid
flowchart LR
    N[Navegador] -- "cookie del ingreso" --> P["Panel<br/>Blazor Interactive Server"]
    P -- "la identidad de quien ingresó (U-N3.3)" --> A[API del tramo]
    A --> B[("PostgreSQL con PostGIS")]
    Q[QGIS] -- "cuenta propia de la base" --> B
    C["Celular, etapa 5<br/>(app en MAUI)"] -. "pide el token (OAuth 2.0)" .-> E["Emisor de tokens"]
    C -. "token de acceso" .-> A
    S["Otro sistema"] -. "API key, Client Credentials o mTLS" .-> A
    I["Proveedor de identidad externo"] -. "OpenID Connect" .-> P
    W["Panel que corre en el navegador"] -. "cookie de sesión" .-> F["BFF"]
    F -. "token de acceso" .-> A
```

En el caso, el panel pasa por la API: la misma negativa que recibe un usuario de nivel 1 llamando a la API la recibe en el panel (`Caso-De-Estudio.md` §3.2, HC-7). El técnico QGIS no usa la API: trabaja contra la base con su cuenta (`Caso-De-Estudio.md` §6, «Lo que la matriz no cubre»).

**La tabla de reconocimiento**

| Mecanismo | Qué problema resuelve | Qué no es (el vecino de esta guía) | Frase del Plan que haría falta | Por qué en el caso todavía no |
| --- | --- | --- | --- | --- |
| **OAuth 2.0** | Que una aplicación de terceros obtenga un acceso limitado a un servicio HTTP en nombre de una persona, sin recibir su contraseña: «enables a third-party application to obtain limited access to an HTTP service» (RFC 6749, «Abstract»). La guía de organización y estilo de API REST de Lab-Documentos, en su tema «Autenticación y autorización» (`TAUTH` en las fuentes), lo resume así: no es «un mecanismo de autenticación sino un marco de delegación de autorización» (`TAUTH`) | No es el ingreso del panel con usuario y contraseña ([U-N3.3](#u-n3-3)) ni los niveles de [U-N3.4](#u-n3-4): allí el servidor decide qué puede hacer una identidad propia; OAuth reparte el permiso de actuar en nombre de otro. Tampoco es «usar un token Bearer»: Bearer es la forma de mandar un token en la cabecera (RFC 6750, según `TAUTH`, L70), y el token de prueba de [T-N3.2.4](#t-n3-2-4) no sale de ningún flujo OAuth | Criterio de esta guía: «una aplicación de otra organización consulta o carga tramos en nombre de un usuario del organismo» | El Plan sólo nombra al panel y a la API, con usuarios del sistema de identidad de la plataforma. No hay una aplicación de terceros que necesite actuar en nombre de nadie |
| **OpenID Connect** (OIDC) | Que una aplicación acepte un ingreso que hizo otro servicio, a menudo de otra organización, y sepa así quién es la persona: es «a simple identity layer on top of the OAuth 2.0 protocol» que permite a los clientes «verify the identity of the End-User based on the authentication performed by an Authorization Server» (OpenID Connect Core 1.0, «Abstract») | No es OAuth 2.0 a secas: OAuth entrega un permiso para la API; OIDC agrega quién es la persona. No es el sistema de identidad de [T-N3.3.3](#t-n3-3-3): en esta guía las cuentas se guardan dentro de la propia aplicación (criterio de esta guía; qué sistema concreto usa está SIN VERIFICAR y lo trata [T-N3.3.3](#t-n3-3-3)) | Criterio de esta guía: «los usuarios ingresan con la cuenta que ya tienen en el organismo, la misma de sus otros sistemas» (ingreso único) | El Plan no lo pide: los usuarios del panel ingresan «con el sistema de identidad de la plataforma», sin una cuenta de otra organización, y hay una sola aplicación. El nivel 4 se crea en el primer arranque, por datos iniciales (`Caso-De-Estudio.md` §6) |
| **API key** | Que una aplicación se identifique con una cadena que el servidor le entregó: «Identifica a la **aplicación** llamante, no al usuario final» (`TAUTH`). Esa guía la recomienda «solo para acceso de servicio a servicio con permisos gruesos, con rotación prevista desde el diseño» (`TAUTH`) | No es la contraseña de una persona ni reemplaza el nivel: con una clave por aplicación, todas las altas llevarían el mismo autor, y HC-8 pide el nombre de cuenta de quien cargó ([U-N3.6](#u-n3-6)) | Criterio de esta guía: «otro sistema del organismo lee los tramos por la API», con permisos de lectura y sin persona detrás | En el compromiso no hay integraciones. QGIS, que es el otro programa que toca los datos, va contra la base con su cuenta y no por la API (`Caso-De-Estudio.md` §6) |
| **Servidor de autenticación independiente** | Sacar la emisión de tokens a un servicio propio, aparte de la aplicación, para que varias aplicaciones de la misma organización confíen en las mismas cuentas: es una decisión de despliegue propia, no un ingreso que hace otro. OAuth lo prevé: «The authorization server may be the same server as the resource server or a separate entity» (RFC 6749, §1.1) | No es separar el código en proyectos: en esta guía el ingreso vive dentro de la aplicación (criterio de esta guía; ver [T-N3.3.3](#t-n3-3-3)). Tampoco es OpenID Connect: aquí las cuentas siguen siendo del organismo, y el servicio lo levanta y lo opera el mismo equipo. Y no basta con poner el emisor en otro programa para tener un proveedor de identidad: ver «Dónde cae EJ-N3.7», más abajo | Criterio de esta guía: «el organismo levanta su propio servicio de cuentas, aparte del panel, para el panel y otras aplicaciones suyas» | Hay una sola aplicación. Un servicio más es una pieza más que levantar desde cero en otra computadora (E4, HC-9) y que tiene que estar en pie para que alguien pueda ingresar (criterio de esta guía) |
| **Servicio a servicio** (Client Credentials) | Que un programa sin persona detrás pida un token con sus propias credenciales, para recursos que le pertenecen: «using only its client credentials […] when the client is requesting access to the protected resources under its control» (RFC 6749, §4.4). «Client Credentials elimina al usuario del cuadro» (`TAUTH`) | No es el panel llamando a la API: el panel llama en nombre de la persona que ingresó. Si el panel usara una credencial propia de servicio, la API vería siempre al panel, y el nivel y el autor de cada pedido se perderían (HC-7 y HC-8) | Criterio de esta guía: «un proceso automático importa o exporta tramos todas las noches» | En el compromiso, toda escritura tiene una persona detrás, con su nivel y su nombre como autor (HC-7, HC-8); el Plan no prevé procesos sin persona |
| **mTLS** (TLS mutuo) | Que el servidor también compruebe el certificado del cliente, y así la identidad quede probada antes de que exista el pedido HTTP: «además de que el cliente verifique el certificado del servidor, el servidor verifica el del cliente» (`TAUTH`) | No es el HTTPS común, en el que sólo el servidor muestra su certificado. Tampoco identifica a una persona: identifica a un programa o a una máquina | Criterio de esta guía: «la contraparte exige certificados», o pocos servicios conocidos que se hablan entre sí. `TAUTH` (L115) lo ubica allí: «con un número acotado de servicios» y «cuando la contraparte lo exige» | No hay contraparte externa. El costo es operativo y «no es menor: emisión, distribución, rotación y revocación de certificados para cada cliente» (`TAUTH`) |
| **BFF** (*Backend for Frontend*) | Que una aplicación que corre en el navegador no guarde tokens: un componente del servidor se encarga de OAuth y de las llamadas a la API, y el navegador sólo lleva una cookie de sesión. La aplicación «relies on a backend component to handle all OAuth responsibilities and API interactions» (RFC 10017, §6.1) | No es, sin más, el «BFF» de diseño de APIs, que la guía de API REST de Lab-Documentos define como «una API diseñada para un cliente concreto» (`TEM-ARQ`, L140): mismo nombre, otro foco. El BFF de OAuth es una forma de ese patrón, centrada en dónde se guardan los tokens. Tampoco es un servidor más delante del panel | Criterio de esta guía: «el panel se escribe como aplicación que corre en el navegador», por ejemplo con Blazor WebAssembly o con React, y llama a una API que pide tokens | El panel es Blazor Interactive Server: su C# corre en el servidor y el navegador sólo mantiene la conexión. En el caso, el panel llama a la API desde el servidor con la cookie de quien ingresó ([U-N3.3](#u-n3-3)): la cookie queda en el navegador, la llamada sale del servidor y no hay token que esconder. La misma guía de API REST, en su tema «Consumo desde Blazor y MAUI» (`TEM-CONSUMO`), lo dice para ese modo cuando sí hay token: «El token de acceso nunca llega al navegador» (L123). Criterio de esta guía: el panel ya tiene la forma que el BFF busca |
| **Autenticación en MAUI** (app de teléfono) | Que una app instalada en el teléfono ingrese, guarde la sesión sin exponer tokens y siga cargando sin señal. La enseña la guía 7, en [T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5) | No es el ingreso del panel ([U-N3.3](#u-n3-3)): la app es otro cliente, con su propio ciclo de entrega: el contenedor por la tienda y el contenido por el canal (ver [U-N13.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1)) | El Plan ya la anuncia: el panel «no funciona sin conexión → la carga desde el celular (Etapa 5) necesitará otro cliente» | La carga desde el celular queda al final de la hoja de ruta del Plan, fuera de las 60 h. Es la primera fila que dejaría de ser opcional |

Cinco filas son de la misma familia, y conviene saberlo para no contarlas dos veces: OpenID Connect se apoya en OAuth 2.0; Client Credentials es uno de los flujos de OAuth 2.0 (RFC 6749, §4.4); el BFF es una forma de guardar del lado del servidor los tokens de OAuth; y la app de teléfono, en producción, ingresa con OAuth 2.0 (la guía 7 lo trata en [T-N13.6.5](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-5)). Si alguna vez entra una de ellas, lo más probable es que entre la familia.

**Dónde cae EJ-N3.7**

EJ-N3.7 es la solución `RestApiJwt` del laboratorio Lab-Documentos, con tres programas, cada uno en su proceso: `RestApiJwt.Auth`, que comprueba usuario y contraseña y emite los tokens; `RestApiJwt.Api`, la API de productos que los valida; y `RestApiJwt.Client`, una consola que pide el token, llama a la API y lo renueva cuando vence. [T-N3.3.2](#t-n3-3-2) toma de él el token, sus datos (*claims*) y el vencimiento; aquí sólo interesa su topología.

```mermaid
flowchart LR
    C["RestApiJwt.Client<br/>(consola)"] -- "usuario y contraseña" --> AU["RestApiJwt.Auth<br/>emite tokens"]
    AU -- "token de acceso y de renovación" --> C
    C -- "Authorization: Bearer" --> API["RestApiJwt.Api<br/>valida el token"]
    AU -. "la misma clave de firma, en la configuración de los dos" .- API
```

Por su forma, cae en la fila del servidor de autenticación independiente: el emisor está en otro programa que la API. Por su protocolo, no: el emisor expone sus propias direcciones (`/auth/token`, `/auth/refresh`, `/auth/revoke` y `/auth/validate`), no las de OAuth 2.0 ni las de OpenID Connect, y la API valida los tokens con la misma clave de firma que tiene el emisor en su configuración. Criterio de esta guía: es un ejemplo para ver el token por dentro, no un proveedor de identidad; un proveedor de verdad publica sus claves y sus direcciones para que cualquier API confíe en él sin compartir un secreto.

EJ-N3.7 es Ext pendiente: ruta y revisión A CONSTRUIR, al publicarse en el repositorio público del laboratorio. Hasta entonces, lo que esta unidad dice de sus tres programas y de la clave compartida queda SIN VERIFICAR para el lector.

**Preguntas guía**

- (Identificación) Elegí una fila y escribí el problema que resuelve sin nombrar el mecanismo; después, decí si el Plan plantea ese problema.
  *Pista:* la columna «Qué problema resuelve» de «La tabla de reconocimiento», más arriba, y para el Plan, «El criterio que ordena la tabla».
- ¿Qué problema resuelve cada uno, y qué frase del Plan haría falta para pedirlo? Si no podés escribir la frase, el mecanismo es sobreingeniería en este caso.
  *Pista:* las columnas «Frase del Plan que haría falta» y «Por qué en el caso todavía no» de la tabla, con el criterio del párrafo que la ordena.
- ¿Qué ejemplo existente usa uno de estos mecanismos? EJ-N3.7, sólo por su forma: decí en qué fila cae y por qué no es un proveedor de identidad.
  *Pista:* «Dónde cae EJ-N3.7», separando su forma de su protocolo, y la fila del servidor de autenticación independiente.
- ¿Qué pasa con el autor del alta (HC-8) si el panel llama a la API con una API key o con Client Credentials?
  *Pista:* la columna «Qué no es» de las filas API key y Servicio a servicio, y de dónde sale el autor en [U-N3.6](#u-n3-6).
- ¿Cuándo no aplica esta tabla? Cuando la frase aparece. Con la carga desde el celular (etapa 5 del Plan) o con un cliente que necesite tokens propios, el mecanismo deja de ser opcional, y la decisión va en un ADR, el registro de decisión de arquitectura ([T-N1.7.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-7-2)), con el problema observado y la alternativa descartada.
  *Pista:* la fila «Autenticación en MAUI» y el párrafo que sigue a la tabla, sobre las filas de la misma familia.

**Cómo se nota un mecanismo adoptado antes de tiempo**

| Malo | Bueno |
| --- | --- |
| El panel llama a la API con una API key o con una credencial propia de servicio «porque es más simple»: todas las altas quedan con el panel como autor (ILUSTRATIVO) | El panel llama con la identidad de la persona que ingresó ([U-N3.3](#u-n3-3)), y la API toma el autor de esa identidad ([U-N3.6](#u-n3-6)) |
| «Usamos OAuth» porque la API recibe un token Bearer | «La API acepta un token Bearer» y, si alguna vez lo emite un servidor OAuth, se dice cuál y con qué flujo |
| Levantar un proveedor de identidad propio para una aplicación con dos niveles (ILUSTRATIVO) | El sistema de identidad de la plataforma y los niveles como políticas ([U-N3.4](#u-n3-4)); un ADR cuando aparezca la frase del Plan |

**Antipatrones.** Elegir el mecanismo por el nombre y no por el problema; reemplazar la identidad de la persona por la de un programa; sumar un servicio de identidad que hay que levantar desde cero en E4 sin que el Plan lo pida (criterio de esta guía).

**Puntos clave.**
- Cada mecanismo resuelve un problema; si el Plan no lo plantea, sólo queda su costo.
- OAuth 2.0 delega permisos; OpenID Connect dice quién es la persona; Bearer es sólo la forma de mandar el token.
- Una API key o una credencial de servicio identifican a un programa, no a una persona: no sirven para el autor de HC-8.
- El panel en Interactive Server ya guarda la credencial del lado del servidor; el BFF hace falta cuando el cliente corre en el navegador.
- La autenticación en el teléfono es la primera que dejaría de ser opcional, y la enseña la guía 7.

**Fuentes.**
- IETF. (2012, octubre). *The OAuth 2.0 Authorization Framework* (RFC 6749). IETF. «Abstract», §1.1 y §4.4. https://www.rfc-editor.org/rfc/rfc6749.html, consultada el 2026-12-09.
- OpenID Foundation. (2023, 15 de diciembre). *OpenID Connect Core 1.0 incorporating errata set 2*. «Abstract». https://openid.net/specs/openid-connect-core-1_0.html, consultada el 2026-12-09.
- IETF. (2026, agosto). *OAuth 2.0 for Browser-Based Applications* (RFC 10017, BCP 212). §6.1, «Backend for Frontend (BFF)». https://www.rfc-editor.org/rfc/rfc10017.html, consultada el 2026-12-09.
- `TAUTH`, tema «Autenticación y autorización» de la guía de organización y estilo de API REST de Lab-Documentos (público), revisión `19fa5b9`: L56-L60, L70, L84, L105, L113-L115. https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/70-Seguridad-y-Robustez/Autenticacion-y-Autorizacion.md, consultada el 2026-12-09.
- `TEM-CONSUMO`, tema «Consumo desde Blazor y MAUI» de la misma guía (público), revisión `19fa5b9`: L112-L123. https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Consumo-desde-Blazor-y-MAUI.md, consultada el 2026-12-09.
- `TEM-ARQ`, tema «Arquitectura y REST» de la misma guía (público), revisión `19fa5b9`: L140. https://github.com/hdcm-dev/Lab-Documentos/blob/19fa5b9/Guides/Arquitectura/Organizacion-Estilo-Rest-API/95-Transversales/Arquitectura-y-REST.md, consultada el 2026-12-09.
- `Caso-De-Estudio.md`, en `01-Marco-De-Referencia/` del repositorio de guías: §3.2 (HC-7, HC-8, HC-9) y §6.
- Plan de Trabajo de la PPS: el cuerpo (la hoja de ruta, el compromiso de 60 h y la seguridad), citado textual arriba.
