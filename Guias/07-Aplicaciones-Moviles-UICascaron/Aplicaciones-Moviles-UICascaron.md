---
doc_id: guia-07-aplicaciones-moviles-uicascaron
doc_type: study-guide
title: Aplicaciones móviles con UICascaron
version: 0.4.0
status: borrador
origin: ai-assisted
confidence: alta en lo leído en UICascaron e63fe48 y en lo capturado; media en lo rotulado PROPUESTA o criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-20
audience: [quien sabe C#, .NET básico y git, y no conoce MAUI, Blazor WebAssembly, firma digital ni integración continua]
prerequisites: ["Guía 1, con U-N1.10 y N3", "Guía 2", "Complemento de Entorno, U-N6.1 a U-N6.6", "Complemento de Mapas, U-N9.5"]
sdk_validado: "SDK 10.0.400; Python 3.12.3; Android 13, 35, 12; WebView 159, 109"
traces: [U-N13.1, U-N13.2, U-N13.3, U-N13.4, U-N13.5, U-N13.6, U-N13.7, U-N13.8, T-N13.1.1, T-N13.1.2, T-N13.1.3, T-N13.2.1, T-N13.2.2, T-N13.2.3, T-N13.2.4, T-N13.3.1, T-N13.3.2, T-N13.3.3, T-N13.3.4, T-N13.3.5, T-N13.4.1, T-N13.4.2, T-N13.4.3, T-N13.4.4, T-N13.5.1, T-N13.5.4, T-N13.5.2, T-N13.5.3, T-N13.6.1, T-N13.6.2, T-N13.6.3, T-N13.6.4, T-N13.6.5, T-N13.7.1, T-N13.7.2, T-N13.7.3, T-N13.8.1, T-N13.8.2, T-N13.8.3, T-N13.8.4, EJ-N4.4, EJ-N13.1, EJ-N4.16, EJ-N13.2, EJ-N4.15, EJ-N13.7, EJ-N13.4, EJ-N13.3, EJ-N13.5, EJ-N13.13, EJ-N13.6, EJ-N13.8, EJ-N13.14, EJ-N13.9, EJ-N13.10, EJ-N13.12, EJ-N13.11, EJ-N4.18]
related: [Guias/01-Arquitectura-NET-Clean/, Guias/02-Pruebas/, Complemento-Entorno, Complemento-Mapas-Y-GIS, Ejemplos/07-Movil/, "UICascaron en e63fe48"]
guia: 7
nucleos: [N13]
escenarios: [E1, E2, E4, E5]
---

# Aplicaciones móviles con UICascaron

<a id="indice"></a>
## Índice

- [U-N13.1 ¿Por qué otro cliente? Del panel sin señal a la app que se actualiza sola](#u-n13-1)
  - [T-N13.1.1 El panel no anda sin red](#t-n13-1-1)
  - [T-N13.1.2 Contenedor nativo y contenido](#t-n13-1-2)
  - [T-N13.1.3 Lo que permiten las tiendas](#t-n13-1-3)
- [U-N13.2 El contenedor nativo: `MauiProgram`, permisos y pantallas propias](#u-n13-2)
  - [T-N13.2.1 `MauiProgram`](#t-n13-2-1)
  - [T-N13.2.2 Permisos por tienda](#t-n13-2-2)
  - [T-N13.2.3 Pantallas propias](#t-n13-2-3)
  - [T-N13.2.4 Ciclo de vida](#t-n13-2-4)
- [U-N13.3 El contenido: Blazor WebAssembly en un `HybridWebView`](#u-n13-3)
  - [T-N13.3.1 Tres modelos de hospedaje](#t-n13-3-1)
  - [T-N13.3.2 `HybridWebView`](#t-n13-3-2)
  - [T-N13.3.3 Servir sin servidor](#t-n13-3-3)
  - [T-N13.3.4 Componentes y publicación](#t-n13-3-4)
  - [T-N13.3.5 El arranque del contenido: `Program.cs`, rutas e inyección](#t-n13-3-5)
- [U-N13.4 El puente de capacidades](#u-n13-4)
  - [T-N13.4.1 Un solo método](#t-n13-4-1)
  - [T-N13.4.2 Catálogo, `requires`, `optional`](#t-n13-4-2)
  - [T-N13.4.3 El contrato](#t-n13-4-3)
  - [T-N13.4.4 Cámara, audio y GPS](#t-n13-4-4)
- [U-N13.5 Actualizar sin tienda: OTA firmada con vuelta atrás](#u-n13-5)
  - [T-N13.5.1 Bajar no es aplicar](#t-n13-5-1)
  - [T-N13.5.4 Firmar y verificar: clave privada, clave pública y hash](#t-n13-5-4)
  - [T-N13.5.2 Nada sin firma](#t-n13-5-2)
  - [T-N13.5.3 Hacia adelante y vuelta atrás](#t-n13-5-3)
- [U-N13.6 Sin red y con cuenta](#u-n13-6)
  - [T-N13.6.1 Base local](#t-n13-6-1)
  - [T-N13.6.2 Outbox](#t-n13-6-2)
  - [T-N13.6.3 Idempotencia y carta muerta](#t-n13-6-3)
  - [T-N13.6.4 Clases de acción y red](#t-n13-6-4)
  - [T-N13.6.5 Sesión](#t-n13-6-5)
- [U-N13.7 Probar la app y proteger lo que funciona](#u-n13-7)
  - [T-N13.7.1 La compuerta](#t-n13-7-1)
  - [T-N13.7.2 Rojo provocado](#t-n13-7-2)
  - [T-N13.7.3 Contenido sin teléfono](#t-n13-7-3)
- [U-N13.8 Integración: un toque crea el hallazgo y la API de la guía 1 lo recibe](#u-n13-8)
  - [T-N13.8.1 Un toque](#t-n13-8-1)
  - [T-N13.8.2 La alerta](#t-n13-8-2)
  - [T-N13.8.3 La API como servidor](#t-n13-8-3)
  - [T-N13.8.4 Evidencias pesadas](#t-n13-8-4)

<a id="lamina"></a>
## La lámina de la guía

![LG-07](LG-07-pantalla.png)

Una **pizarra** que reúne en una sola hoja **todos los capítulos y todos los temas** de la guía 7, con el lenguaje del mapa-simple: un descenso vertical por pasos, de la pregunta que abre («¿Cómo anota la cuadrilla un problema sin señal?») al hallazgo que recibe la API de la guía 1.

Archivos: [LG-07-pantalla.png](LG-07-pantalla.png) (pantalla), [LG-07.png](LG-07.png) (impresión), [LG-07.svg](LG-07.svg) y su definición, [LG-07.def.json](LG-07.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

<a id="u-n13-1"></a>
## U-N13.1 ¿Por qué otro cliente? Del panel sin señal a la app que se actualiza sola

Marca PPS: opcional

**Qué es.** El panel web de la guía 1 sirve en la oficina, pero la cuadrilla anota los problemas del camino donde muchas veces no hay señal. Esta unidad explica por qué esa captura no puede hacerse con el panel y por qué hace falta otro programa, que corra en el teléfono. También explica cómo se parte ese programa en dos piezas, una que se instala por la tienda y otra que llega por la red, y qué permiten las tiendas. Es el porqué de la guía: cómo se arma cada pieza lo enseñan [U-N13.2](#u-n13-2) a [U-N13.6](#u-n13-6).

**Para quién.** El practicante de la extensión móvil de la PPS, que va a construir la app de captura del caso: el escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», en el contexto C2, la rama «captura MAUI sin conexión». Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos). C1 es el método, tradicional (B) o con SDD (C). La cuadrilla es uno de los actores del caso ([`MR` §4](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores)), y «hallazgo» se usa como lo define el glosario ([`MR` §9](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-glosario)).

**Qué deja.** Explicar por qué la captura no puede ser el panel, y dibujar, para una app, qué viaja por la tienda y qué por el canal: la tabla «por tienda / por el canal» del anexo de [T-N13.1.2](#t-n13-1-2). Se comprueba sólo por identificación: un compañero te lee las preguntas identificadoras de los tres temas sin el término y vos lo nombrás, y revisa tu tabla con su lista de verificación. Esta unidad no ejercita ningún punto de la definición de terminado del Plan de Trabajo de la PPS.

**Qué hay que saber antes.**
- [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1, «Página Interactive Server»): dónde corre el C# de una página del panel y qué es el circuito.
- [U-N1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2) (guía 1, «Regla de dependencia y Clean»): qué parte puede conocer a cuál. Acá se aplica a otra frontera: el contenido no conoce al contenedor nativo.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (complemento de Entorno), sólo para correr el ejemplo EJ-N13.1 en un contenedor Docker.
- Con el método B, la historia con criterios: [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) (guía 3). Con el método C, la especificación: [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5). Quien no leyó esas guías tiene el resumen de una línea en la parte 3 de [T-N13.1.1](#t-n13-1-1).

**Temas.** [T-N13.1.1 El panel no anda sin red](#t-n13-1-1) · [T-N13.1.2 Contenedor nativo y contenido](#t-n13-1-2) · [T-N13.1.3 Lo que permiten las tiendas](#t-n13-1-3)

**Tres «contenedores».** La guía usa la palabra con tres sentidos, y siempre con su apellido: el **contenedor nativo** es la app .NET MAUI que se instala por la tienda; el **contenedor Docker** es donde corren los ejercicios ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)); el **contenedor de servicios** es el que arma `MauiProgram` ([U-N1.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10), guía 1). Este capítulo usa los dos primeros.

**Marcas de los ejemplos.** E: existe en un repositorio público, citado con ruta y revisión. E\*: existía sin salida; esta guía la capturó en su `SALIDA.md`. Er: sólo en el repositorio remoto, en el commit indicado. AC: construido para esta guía, con carpeta en `Ejemplos/` y `SALIDA.md`. Ext: externo, con su URL. **Marca PPS:** cuánto usa la práctica el tema: esencial, complementario, opcional o sin fuente en el Plan.

**Siglas de las fuentes.** Las fuentes que se citan muchas veces van con sigla en toda la guía. De Microsoft Learn: `MS-HOST`, *ASP.NET Core Blazor hosting models*; `MS-HWV`, *HybridWebView - .NET MAUI*; `MS-BDI`, *ASP.NET Core Blazor dependency injection*; `MS-CRIPTO`, *Overview of encryption, signatures, and hash algorithms in .NET*. De UICascaron, en `e63fe48`: `DG`, la guía del desarrollador (`Developer-Guide.md`); `MFG`, el libro del framework (`MAUI-Framework-Developer-Guide.md`); `KUIC`, su base de conocimiento (`Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md`); `T01`, `T02` y `T04`, los documentos `01-Actualizacion-Sin-Tienda.md`, `02-Cascaron-Puente-Y-Capacidades.md` y `04-Estrategia-De-Pruebas.md`. De UICascaron, en la etiqueta `v0.5.3`: `KMAUI` y `KBWA`, sus conocimientos de .NET MAUI y de Blazor WebAssembly (`Conocimientos/Knowledge-MAUI.md` y `Conocimientos/Knowledge-Blazor-WebAssembly.md`). Su encabezado dice «demo y plantilla 0.1.6»; se citan con los números de línea de la `v0.5.3`.

**Versiones.** La documentación de UICascaron se lee en el commit `e63fe48` del repositorio público `UICascaron-Framework/UICascaron`. El framework está en borrador, así que cada cita va «en `e63fe48`» y se lee por su concepto, no como una interfaz estable. La versión que instala el lector es la etiqueta `v0.5.3` (commit `48fd43b`): la plantilla `UICascaron.Templates@0.5.3`, con el contenedor nativo 2.4.0 y el puente 2.3.0. Hasta la edición anterior de esta guía era la `v0.2.0` (`252f9ca`). Entre las dos: la 0.3.0 hace opcional el desbloqueo con la seguridad del teléfono (se elige al compilar con `-p:FcDesbloqueo`; por defecto, `Ninguno`, no se ofrece); la 0.3.1 suma `FC_PREFIJO` y `FC_SESION` a `guion.sh`; la 0.4.0 trae la cámara (`camera.capture`); la 0.5.0, un estilo por defecto que se puede reemplazar; la 0.5.1 saca la barra nativa y pasa «Diagnóstico» al menú ⋮ del contenido; la 0.5.2 da estilo a las pantallas propias del contenedor nativo, con splash e ícono, y la 0.5.3 deja el menú ⋮ por encima del contenido y saca la versión de la cabecera en pantallas angostas. Qué corrió con cada una: EJ-N13.3 (219 comprobaciones), y EJ-N13.7 y EJ-N13.9 en un teléfono Android 13, con la 0.5.3; EJ-N13.1, en el contenedor de compilación con la 0.5.0, la 0.5.1 y la 0.5.2 (la salida que se cita es la de la 0.5.2), y con la 0.5.3 armó las apps del teléfono; la compuerta de EJ-N13.10, con la 0.5.2, y sus órdenes siguen en `v0.5.2`, porque con la 0.5.3 no se corrió (la 0.5.3 no toca el contrato, el contenedor nativo ni las herramientas); EJ-N13.6, con la 0.5.0, y sigue valiendo, porque hasta la 0.5.3 no cambian sus herramientas, el receptor ni los paquetes; EJ-N13.14, con la 0.5.3, con el cuerpo que armó EJ-N13.12 y con la ruta de fotos ([U-N13.8](#u-n13-8)); EJ-N13.12, EJ-N13.13 y la prueba de concepto PdC-8, con la 0.5.3, en el navegador con el puente simulado: un toque, la foto y sus fallas, entre ellas el -32003 ([T-N13.4.4](#t-n13-4-4)). Quedan SIN VERIFICAR: la foto en el teléfono, y su envío desde la app al receptor; cancelar el diálogo del desbloqueo (en Android 13 con PIN no trae «Cancelar», y cerrarlo con Atrás no se probó); el ícono en el lanzador; `guion.sh instalar` (la app se instaló con `adb`); «sin red» en el teléfono (queda la corrida del emulador); GitHub Packages (las corridas usaron un feed local); el ingreso `Oidc`, y la compuerta con la 0.5.3. La [lámina de la guía](#lamina) muestra la declaración del contenido de `e63fe48`, con `auth.session` en `optional`, y el desbloqueo con la seguridad del teléfono como lo deja la 0.3.0: «va sólo si se activa (FcDesbloqueo=Sistema)» y, por defecto, no se ofrece ([T-N13.6.5](#t-n13-6-5)); desde la 0.2.0, `auth.session` va en `requires` ([T-N13.4.2](#t-n13-4-2)). El commit y las etiquetas se abren así:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git show e63fe48:MAUI-Framework-Developer-Guide.md | sed -n 135,151p   # un archivo, tal como estaba en e63fe48
git checkout v0.5.3                                                      # el árbol de la plantilla
```

<a id="t-n13-1-1"></a>
### T-N13.1.1 El panel no anda sin red

Marca PPS: opcional · Escenarios: E5, E2, E1 · C2, C5 · Ejemplos: ninguno (usa la corrida de EJ-N4.4, guía 1: ver [T-N4.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué deja de andar en el panel cuando se corta la señal, por qué eso no se arregla con una red mejor, y qué tiene que hacer el programa que lo reemplace en el camino.

**Qué se necesita.** [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1): el modo Interactive Server y el circuito.

El panel de la guía 1 es una aplicación Blazor en modo Interactive Server: el C# de cada página corre en el servidor, y el navegador sólo muestra el resultado y manda cada clic por una conexión abierta, el circuito. En la oficina eso anda bien. En el camino, donde la cuadrilla anota los baches, la señal va y viene, y sin conexión el panel deja de responder. El Plan de Trabajo de la PPS ya lo anticipa: el panel es «apto para oficina, no funciona sin conexión → la carga desde el celular (Etapa 5) necesitará otro cliente». Esta sección muestra qué pasa exactamente cuando se corta la conexión, con una corrida de la guía 1, y qué tiene que poder hacer ese otro cliente. Lo que deja, la lista de lo que el panel no puede hacer sin red, es lo que usa la sección siguiente para decidir cómo se parte la app nueva.

#### 2. Definición

Un **cliente** es el programa con el que la persona usa el sistema: el panel en el navegador es un cliente; la API de la guía 1, que recibe los datos, es el servidor.

**¿Qué deja de andar en el panel cuando se corta la señal?**

**Respuesta: toda la interactividad, porque cada clic tiene que viajar al servidor por el circuito, y sin conexión no hay quien lo atienda.**

Microsoft lo pone entre las limitaciones del modelo Blazor Server, que es el que usa el modo Interactive Server: «There's no offline support. If the client connection fails, interactivity fails» (Microsoft Learn, *ASP.NET Core Blazor hosting models*, en adelante `MS-HOST`, «Blazor Server»). La página sigue a la vista, pero ningún botón hace nada: en la corrida de EJ-N4.4 (guía 1), con el servidor detenido, un clic en «Sumar un tramo de prueba» dejó el resumen igual, «Hay 4 tramos», y cuando el servidor volvió como otro proceso, Blazor informó el estado `rejected`, la página se recargó y mostró «Hay 3 tramos. Todavía no cambió nada.»: el tramo sumado antes del corte ya no estaba (`Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/SALIDA.md`, «En un navegador», bloque 3). **Qué no es:** un problema de la red del organismo. Una red mejor en la oficina no cambia nada en el camino, donde no hay antena. Tampoco es que la página «se caiga» ante cualquier corte: los circuitos «can tolerate temporary network interruptions and attempts by the client to reconnect» (`MS-HOST`, «Blazor Server»), y en la misma corrida, con el servidor congelado unos 33 segundos, la página volvió al mismo circuito y conservó sus 4 tramos (bloque 2). El problema es el corte largo: una jornada entera sin señal.

```mermaid
sequenceDiagram
    participant P as Persona en el camino
    participant N as Navegador (panel)
    participant S as Servidor del panel
    P->>N: toca «Guardar»
    N-xS: el clic no llega: no hay señal
    Note over N: la página sigue a la vista,<br/>pero no cambia nada
    Note over N,S: vuelve la señal con otro proceso del servidor
    S-->>N: rejected: el circuito ya no existe
    N->>S: recarga la página
    Note over P: lo que no se guardó en el servidor se perdió
```

**¿Qué tiene que poder hacer el programa con que la cuadrilla anota un hallazgo donde no hay señal?**

**Respuesta: correr en el teléfono, guardar el hallazgo ahí mismo y enviarlo a la API cuando vuelva la señal, sin perderlo ni mandarlo dos veces.**

Resuelve el escenario E5 con lo que el Plan de Trabajo de la PPS pide para la práctica de inventario móvil: «Celular con GPS y foto, cola local, sincronización, validación». La **cola local** es una lista, guardada en el teléfono, de lo que todavía no se envió; la **sincronización** es el envío de esa cola cuando hay red. Ese programa es un **segundo cliente** de la aplicación de la guía 1: otro programa que usa la misma API, sin reemplazar al primero. La API sigue siendo el servidor, y el panel sigue siendo el cliente de la oficina. **Qué no es:** el panel en un teléfono. Abrir el panel en el navegador del celular no cambia dónde corre su C#: sigue en el servidor, y sigue necesitando el circuito. Tampoco es un reemplazo del panel: la oficina sigue dando de alta tramos (E1) y revisando lo relevado con el panel.

**¿Por qué no alcanza con una página web que funcione sin conexión, si Blazor puede correr en el navegador?**

**Respuesta: alcanzaría si la captura no necesitara el teléfono; el caso pide GPS, foto y un dato que no se puede perder, y UICascaron elige para eso una app instalada que guarda en su propia base.**

Blazor tiene un modelo que corre en el navegador, Blazor WebAssembly, y construido como aplicación web progresiva (PWA) puede «working offline» (`MS-HOST`, «Blazor WebAssembly»). **WebAssembly** es un formato de código que el navegador ejecuta, y con la app viaja al navegador el **runtime** de .NET; los dos se explican en [T-N13.3.1](#t-n13-3-1). La base de conocimiento pública de UICascaron (`Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` en `e63fe48`, en adelante `KUIC`) la pone como la primera alternativa a evaluar: «PWA con *service worker* si no hace falta tienda ni capacidades nativas» (`KUIC` L67-L68). Un *service worker* es un archivo JavaScript que el navegador registra para un sitio y que se pone entre la página y la red; sirve, entre otras cosas, para «enable the creation of effective offline experiences» (MDN, *Service Worker API*). Y dice cuándo conviene su modelo: cuando la app se usa «donde la red falta o es cara (trabajo de campo, encuestas, inspecciones) y el dato no puede perderse» (`KUIC` L50-L51). Que una PWA no alcance para este caso es criterio de UICascaron, no una medición de esta guía. **Qué no es:** un rechazo de la web. El modelo que se elige usa también una página web, pero adentro de la app (lo explica [T-N13.1.2](#t-n13-1-2)).

**Si venís de React.** Una aplicación de React ya compilada corre entera en el navegador, como Blazor WebAssembly; el panel no es eso, porque su código corre en el servidor. Lo que se parece a una aplicación de React es el contenido de la app nueva, no el panel (criterio de esta guía).

El artefacto que deja esta sección es la lista de lo que el panel no hace sin red: no responde a un clic, no guarda nada y pierde lo que tenía en el circuito si el servidor se reinicia. La pregunta siguiente es cómo se arma el programa que sí lo hace, y qué parte de él puede cambiar sin reinstalarse ([T-N13.1.2](#t-n13-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Es el porqué del escenario: la captura de un toque tiene que funcionar donde el panel no anda | C2: la rama «captura MAUI sin conexión» existe por esta sección |
| E2 | El alta de un activo puede hacerse en la oficina con el panel o en el camino con la app; la API que la recibe es la misma | C5: desde la app, el dato queda «pendiente de subir» hasta que haya señal ([U-N13.6](#u-n13-6)) |
| E1 | El alta del tramo sigue en el panel, en la oficina. La app sólo baja los tramos para que la cuadrilla elija dónde está | C2: el panel no se toca |
| E4 | No aplica: la demostración en otra computadora es del servidor y del panel; la de la app la cubre [U-N13.7](#u-n13-7) | — |
| E3, E6 | No aplica: la edición en QGIS y la revisión en oficina se hacen con red | — |
| E7 | Decidir, antes de escribir código, si el problema necesita un segundo cliente o alcanza con el panel | Ver «¿Cuándo no aplica?» en la parte 5 |

En C1 cambia cómo se escribe el pedido, no la respuesta. Con B, la unidad parte de una historia con su criterio, por ejemplo «como agente quiero registrar un bache sin señal», con el criterio «con el teléfono en modo avión, el bache queda guardado» (ILUSTRATIVO; la historia se enseña en [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), guía 3). Con C, el mismo criterio va en la especificación, y la falta de señal entra como restricción (la especificación se enseña en [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2), guía 5).

#### 4. Ejemplos concretos

Este tema no tiene ejemplo propio. Su evidencia es la corrida de EJ-N4.4, de la guía 1, que muestra el panel con el circuito cortado en un navegador, y dos lecturas: la página de Microsoft y el Plan de Trabajo de la PPS.

**EJ-N4.4 (E\*, guía 1: ver [T-N4.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1)).** De esa corrida esta sección usa sólo cómo se comporta un clic cuando el circuito está cortado. Precondiciones: el panel de EJ-N4.4 publicado y un navegador Chromium que lo abre; para cortar el circuito, el guion congela el proceso del servidor o lo detiene y lo vuelve a arrancar. Resultado: con el servidor detenido, el clic no cambia nada; al volver, la página se recarga y lo hecho antes del corte no está. Dónde: `Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/SALIDA.md`, «En un navegador», con las capturas `capturas/n4.4-1-reconectando.png` y `capturas/n4.4-2-servidor-detenido.png`. El tramo de la salida que importa acá (bloque 3, recortado: cada «(…)» marca eventos `retrying` u otras líneas que se quitaron):

```text
(…)
[  63.8 s] servidor detenido
(…)
[  66.4 s] aviso: {"data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 3 segundos."],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
(…)
[  67.3 s] después de un clic en «Sumar» durante el corte: Hay 4 tramos. Se sumó RN99990040.
(…)
[  68.6 s] servidor arrancado otra vez
(…)
[  69.2 s]   evento components-reconnect-state-changed: rejected
[  69.2 s]   la página se cargó (load): http://127.0.0.1:5084/tramos
(…)
[  70.7 s] resumen después del regreso: Hay 3 tramos. Todavía no cambió nada.
```

Las órdenes para repetir la corrida están en la parte 4 de [T-N4.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1): es un ejemplo de la guía 1 y no se repite acá. El tramo RN99990040 es ILUSTRATIVO: un dato inventado del ejemplo.

**La lectura.** Tres textos cortos que conviene leer en su fuente:
- `MS-HOST`, «Blazor Server»: la lista de limitaciones, donde está «There's no offline support». En la misma página, la tabla «Which Blazor hosting model should I choose?» marca «Run apps offline once downloaded» como no soportado en Blazor Server y soportado en Blazor WebAssembly y en Blazor Hybrid.
- El Plan de Trabajo de la PPS, en la fila del panel web: «no funciona sin conexión → la carga desde el celular (Etapa 5) necesitará otro cliente»; y en su hoja de ruta, el inventario móvil como etapa 5, «última, por decisión del organismo». Por eso la marca de toda esta guía es «opcional».
- `KUIC` §1, «Cuándo usarlo y cuándo no» (L44-L70): cuándo conviene una app con contenido que se actualiza sola y cuándo no.

**La actividad.** Con la corrida de EJ-N4.4 a la vista, completá la lista de lo que el panel no hace sin red y de lo que tendría que hacer la app de la cuadrilla. Una versión posible (ILUSTRATIVO: es una respuesta de ejemplo, no una salida):

| Necesidad en el camino | El panel sin red | Lo que pide el otro cliente |
| --- | --- | --- |
| Anotar un bache | El clic no llega al servidor | Guardarlo en el teléfono |
| No perder lo anotado | Lo que estaba en el circuito se pierde si el servidor se reinicia | Una base local que sobreviva al cierre de la app |
| Mandarlo a la oficina | Sólo con conexión | Una cola que espere la señal y envíe una sola vez |
| Saber dónde está el bache | El panel no lee el GPS | Pedirle la ubicación al teléfono |

#### 5. Preguntas guía

- ¿Qué ve la persona en el panel si toca un botón cuando no hay señal, y qué queda de lo que hizo cuando la señal vuelve?
  - *Pista:* el tramo de salida de EJ-N4.4 en la parte 4, y el primer bloque de la parte 2.
- Un compañero propone «mejorar el wifi del organismo» para que la cuadrilla use el panel. ¿Qué le contestás?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2.
- ¿Qué cuatro cosas pide el Plan de Trabajo de la PPS para el inventario móvil, y cuáles de ellas no puede dar el panel?
  - *Pista:* el segundo bloque de la parte 2 y la tabla de la actividad, en la parte 4.
- Si la captura no necesitara GPS ni foto y bastara con tipear un texto, ¿qué alternativa evaluarías antes de hacer una app?
  - *Pista:* el tercer bloque de la parte 2, con la cita de `KUIC` L67-L68.
- ¿Cuándo no aplica? Cuando el trabajo se hace siempre con red, como el alta de tramos en la oficina (E1) o la revisión de lo relevado (E6): ahí el panel alcanza, y un segundo cliente sólo suma algo que mantener.
  - *Pista:* las filas E1, E3 y E6 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El panel no anda en el campo porque la red es mala» | «El panel corre su C# en el servidor: sin conexión ningún clic llega, y lo que estaba en el circuito se pierde si el servidor se reinicia» |
| Pedir una app «porque es más moderna» | Pedir un segundo cliente por una necesidad que el panel no puede cumplir: trabajar sin señal y no perder el dato |
| Pensar la app como reemplazo del panel | Pensarla como segundo cliente de la misma API: la oficina sigue con el panel |

**Antipatrones.** Abrir el panel en el navegador del teléfono y llamarlo «la app móvil»; decidir hacer una app sin haber descartado una página que funcione sin conexión; afirmar que algo «anda offline» sin haberlo visto con el teléfono sin red.

**Puntos clave.**
- En el panel, el C# corre en el servidor: sin conexión no hay interactividad.
- Un corte corto se tolera; una jornada sin señal, no.
- La captura en el camino necesita un segundo cliente que guarde en el teléfono y envíe después.
- La API de la guía 1 sigue siendo el servidor; el panel sigue siendo el cliente de la oficina.

#### 7. Anexo

El artefacto de esta sección es la lista de la actividad (parte 4). Sus columnas, con la pregunta que completa cada una:

| Columna | Pregunta que la completa |
| --- | --- |
| Necesidad en el camino | ¿Qué tiene que hacer la persona de la cuadrilla, en sus palabras, sin nombrar la tecnología? |
| El panel sin red | ¿Qué pasa con esa necesidad si el clic no llega al servidor? Se responde con una corrida (EJ-N4.4) o con la fuente, nunca de memoria |
| Lo que pide el otro cliente | ¿Qué tendría que hacer el programa en el teléfono para cumplirla? Sin elegir todavía cómo |

**Lista de verificación.**
- [ ] Cada fila nombra una necesidad del caso, no una tecnología.
- [ ] La columna del panel se apoya en una corrida o en una cita, no en una suposición.
- [ ] Ninguna fila pide reemplazar el panel o la API.
- [ ] Se evaluó si una página que funcione sin conexión alcanzaba.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor hosting models* (`MS-HOST`), https://learn.microsoft.com/en-us/aspnet/core/blazor/hosting-models?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Blazor Server», «Blazor WebAssembly» y «Which Blazor hosting model should I choose?».
- MDN Web Docs, *WebAssembly*, https://developer.mozilla.org/en-US/docs/WebAssembly, y *Service Worker API*, https://developer.mozilla.org/en-US/docs/Web/API/Service_Worker_API (consultadas el 2026-12-09).
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron (consultado el 2026-12-09), commit `e63fe48`: `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (`KUIC`, L44-L70).
- Repositorio de guías: `Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/SALIDA.md`, «En un navegador».

<a id="t-n13-1-2"></a>
### T-N13.1.2 Contenedor nativo y contenido

Marca PPS: opcional · Escenarios: E5 · C2 · Ejemplos: EJ-N13.1 (E\*: la app de la plantilla `v0.1.3`, compilada en el contenedor Docker con los paquetes de un feed local, 2026-12-09, y las de `v0.1.5`, `v0.2.0` y `v0.5.0` a `v0.5.2`, desde la máquina con `contenedor.sh`, 2026-12-11, 2026-12-18 y 2026-12-19; la de `v0.5.3`, en un teléfono, 2026-12-19; los pasos con token de GitHub, SIN VERIFICAR); EJ-N4.16 (E\*, guía 1: ver [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A dividir una app de captura en dos piezas, el contenedor nativo y el contenido, a decir cuál de las dos cambia sin pasar por la tienda, y a decidir con una sola regla dónde va cada cambio.

**Qué se necesita.** [T-N13.1.1](#t-n13-1-1): por qué hace falta un segundo cliente. Para correr el ejemplo, Docker ([U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2)), el SDK de .NET 10 en tu máquina y una cuenta de GitHub.

Una app de teléfono se instala por la tienda, Google Play o App Store, y cada versión nueva pasa por su revisión. Las pantallas y las reglas del relevamiento, en cambio, van a cambiar seguido: una pregunta nueva en el formulario, un texto corregido, un orden distinto. UICascaron resuelve esa tensión partiendo la app en dos: una pieza que se instala por la tienda y cambia poco, y otra que el teléfono baja por la red, firmada, y activa sola. Esta sección define las dos piezas, muestra que en la app de la plantilla son dos proyectos que se compilan por separado, y da la regla para decidir dónde va un cambio. Lo que deja es la tabla «por tienda / por el canal» de una app, que la sección siguiente pone a prueba contra lo que permiten las tiendas.

#### 2. Definición

Un **canal** es el servidor propio desde el que el teléfono baja las versiones nuevas: publica un índice firmado y los paquetes del contenido (`Developer-Guide.md` en `e63fe48`, en adelante `DG`, §4.2, L139-L169). Una actualización **OTA** (*over-the-air*, «por el aire») es la que llega así, por la red, «sin pasar por Google Play ni App Store» (`DG` L34). Cómo se publica y se firma lo enseña [U-N13.5](#u-n13-5).

**¿Qué parte de la app cambia sin pasar por la tienda?**

**Respuesta: el contenido, las pantallas de negocio escritas en Razor y compiladas a Blazor WebAssembly, que el teléfono baja firmadas por el canal y muestra desde su disco.**

Resuelve que una pantalla nueva llegue a la cuadrilla sin esperar la revisión de la tienda ni reinstalar nada. El libro del framework lo define así: «El **contenido** (*web content*) es contenido web, distribuido como paquete de actualización OTA firmado: las pantallas de negocio, páginas Razor compiladas a Blazor WebAssembly, que baja el contenedor nativo» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, en adelante `MFG`, L145-L146). Blazor WebAssembly es el modelo de Blazor en que el C# corre en el navegador, sobre un runtime de .NET hecho en WebAssembly, y sus archivos «are deployed as static files» (`MS-HOST`, «Blazor WebAssembly»). **Qué no es:** un sitio web adentro de la app. «Un sitio remoto en vivo no anda sin red; acá el contenido está en el teléfono» (`MFG` L219). Tampoco es Blazor Hybrid, donde los componentes Razor se compilan dentro de la app y no se pueden bajar (`MFG` L218); la diferencia la trata [T-N13.3.1](#t-n13-3-1). Y no es una interfaz que el servidor describe con datos: el código de las pantallas viaja empaquetado, y sólo las encuestas viajan como datos (`MFG` L221).

**¿Qué parte de la app se instala por la tienda, cambia poco y es la única que toca el teléfono?**

**Respuesta: el contenedor nativo, la app .NET MAUI que trae el actualizador, el puente, la base local y unas pocas pantallas propias, y ninguna pantalla de negocio.**

Resuelve todo lo que necesita permisos o código nativo: leer el GPS, sacar una foto, guardar en la base del teléfono. .NET MAUI (*Multi-platform App UI*) es el marco de .NET para aplicaciones de teléfono y escritorio. El libro lo define así: «El **contenedor nativo** (*native shell*; en la jerga del proyecto, "cascarón") es la app .NET MAUI que se instala por tienda: tiene pantallas propias en XAML (arranque, error, «WebView viejo»), el actualizador, el puente y la base local, y no contiene pantallas de negocio» (`MFG` L143-L145). XAML es el lenguaje de marcado con que MAUI describe sus pantallas nativas. **Qué no es:** el contenedor Docker donde se compilan los ejercicios, ni el contenedor de servicios que arma `MauiProgram` ([U-N1.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)). Tampoco es «la app entera»: sin contenido, el contenedor nativo sólo muestra sus pantallas de arranque y de error.

**¿Con qué regla se decide, ante un cambio, si viaja por la tienda o por el canal?**

**Respuesta: si el cambio necesita un permiso nuevo o código nativo que el catálogo del contenedor no tiene, va al contenedor nativo y viaja por la tienda; si no, es contenido y viaja por el canal.**

El libro la llama «la regla de frontera»: «si algo necesita un permiso o un código nativo que el catálogo no tiene, va al contenedor nativo y viaja por tienda; si no, es contenido» (`MFG` L856). El **catálogo de capacidades** es la lista de funciones del teléfono que el contenedor nativo ofrece al contenido (ubicación, base local, estado de la red…); se enseña en [T-N13.4.2](#t-n13-4-2). El libro da el ejemplo: «agregar la cámara a la encuesta pide un permiso en el `AndroidManifest`: es un cambio del contenedor nativo» (`MFG` L150-L151). En cambio, una pregunta nueva en el formulario sólo cambia el contenido. **Qué no es:** una regla por tamaño o por frecuencia: un cambio chico que pide un permiso va por la tienda igual. Tampoco es una regla por pantalla: la pantalla de captura vive en el contenido, y la cámara que usa la pone el contenedor nativo. Lo que se decide es cada cambio, no cada pantalla.

**La regla de dependencia, en otra frontera.** En la guía 1, la regla de dependencia dice que el negocio no conoce a la base de datos ([T-N1.2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1)). Acá vale lo mismo entre las dos piezas: el contenido no conoce al contenedor nativo, sólo le pide cosas por el puente, que es un contrato con versión propia ([U-N13.4](#u-n13-4)). Por eso cada pieza puede publicarse por su lado. En la salida de EJ-N13.1 se ve: compilar el contenido no compila el contenedor nativo, y al revés (parte 4).

```mermaid
flowchart LR
    T["Tienda"] --> CN
    K["Canal firmado"] --> CO
    subgraph Telefono["El teléfono"]
        subgraph PorCanal["Viaja por el canal"]
            CO["Contenido · Blazor WebAssembly<br/>pantallas de negocio"]
        end
        subgraph PorTienda["Viaja por tienda"]
            P["Puente"]
            CN["Contenedor nativo · .NET MAUI<br/>actualizador, base local, permisos"]
        end
        CO -->|pide por| P --> CN
    end
    CN -->|baja y verifica| K
```

La figura adapta la 4.1 del libro (`MFG` L858-L875): a la izquierda, lo que llega por el canal; a la derecha, lo que llega por la tienda. El puente es parte del contenedor nativo, y por eso también viaja por la tienda: el contenido lo usa, pero no lo trae.

**Si venís de React.** El contenido se parece a una aplicación de React ya compilada: archivos estáticos que corren en un navegador. La diferencia es que acá el navegador es un componente dentro de la app, y los archivos los sirve el propio teléfono desde su disco, no un servidor web (criterio de esta guía; cómo se sirven lo enseña [T-N13.3.3](#t-n13-3-3)).

El artefacto que deja esta sección es la tabla «por tienda / por el canal» de una app (parte 7). La pregunta siguiente es por qué las tiendas dejan que el contenido cambie sin su revisión, y bajo qué condiciones ([T-N13.1.3](#t-n13-1-3)).

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework parte de la misma regla: «El contenedor nativo se actualiza sólo por tienda; el contenido, por el canal», y con ella reparte cada pieza en dos columnas. En la del contenedor van la base, el outbox, la red, la sesión, la cámara y el GPS «cuando exista» (`KMAUI` en `v0.5.3`, §1, L42-L47).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla de captura es contenido; la base donde espera el hallazgo y el GPS son del contenedor nativo | C2: la frontera es la que hace posible corregir una pantalla sin reinstalar la app en todos los teléfonos |
| E2 | Sumar un valor al catálogo de bacheo o una pregunta al formulario es un cambio de contenido, por el canal | C5: lo que la persona ya guardó y está «pendiente de subir» queda en la base del contenedor nativo, no en el contenido |
| E1 | La lista de tramos que la app baja la muestra el contenido; cómo se guarda en el teléfono es del contenedor | — |
| E4 | No aplica en esta sección: cómo se comprueba la app entera desde cero es de [U-N13.7](#u-n13-7) | — |
| E3, E6, E7 | No aplica: no pasan por el teléfono | — |

En C1, la frontera es la misma con los dos métodos. Con B, el criterio de la historia dice qué tiene que pasar («la pregunta nueva aparece sin reinstalar», ILUSTRATIVO); con C, la especificación suma la frontera como restricción: «ninguna pantalla de negocio en el contenedor nativo».

#### 4. Ejemplos concretos

**EJ-N13.1 (E\*).** Demuestra que una app nueva hecha con la plantilla de UICascaron tiene las dos piezas como dos proyectos que se compilan por separado: el contenido (`net10.0`, Blazor WebAssembly) y el contenedor nativo (`net10.0-android`, .NET MAUI), y que los dos compilan dentro del contenedor Docker de compilación del framework, sin instalar en tu máquina el workload de Android ni el JDK. Es el ejercicio 1 de `DG`, «Compilar sin instalar nada» (L275-L284), adaptado: en lugar de la demo del repositorio, se compila una app propia, y además del contenido se compila el contenedor nativo. Precondiciones: Docker, `git`, el clon del framework en la etiqueta `v0.5.3` y un token de GitHub con permiso `read:packages`; .NET no hace falta en tu máquina, porque también `dotnet new` corre en el contenedor. Resultado esperado: «Compilación correcta», 0 advertencias y 0 errores en cada pieza. Dónde: `Ejemplos/07-Movil/EJ-N13.1-Compilar/` (`README.md` y `SALIDA.md`); la plantilla en la etiqueta `v0.5.2` (`0d3c710`), corrida en §14 de esa `SALIDA.md` (con la 0.5.0 en §12 y con la 0.5.1 en §13; la 0.5.3 compiló y corrió en el teléfono de EJ-N13.7, §9 de su `SALIDA.md`); la de la 0.2.0 (`252f9ca`) está en §11, la de la 0.1.5 (`492255b`) está en §10, y la de la 0.1.3 (`c7b7ff4`), en §1 a §9.

El **workload** de Android es el agregado del SDK de .NET que sabe compilar para Android, y el **JDK** es el kit de Java que esa compilación necesita; los dos vienen dentro de la imagen de compilación. La primera vez, `scripts/contenedor.sh` construye esa imagen desde `contenedor/Dockerfile` y la etiqueta `fc-demo-build:<huella>`, donde la huella sale del contenido del Dockerfile: si la receta cambia, se construye otra.

Las órdenes, como las corre el lector con la 0.5.3: las de `SALIDA.md` §11.3, con la etiqueta y la plantilla de la versión, como en §12.3 y §14.3 (con la 0.2.0, `UICascaron.Templates::0.2.0` en la etiqueta `v0.2.0`):

```bash
# En la carpeta donde está el clon UICascaron (con la etiqueta v0.5.3), sin dotnet en la máquina
mkdir -p lector && cd lector

# 1. La plantilla y la app, en dos llamadas (la instalación queda en el volumen fc-home)
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil
ls -l scripts/                     # los tres con x: dotnet new ya dio el permiso

# 2. Las claves, las herramientas locales y los tokens de estilo
scripts/guion.sh claves
scripts/contenedor.sh dotnet tool restore
grep -n 'tokens.css\|app.css' src/GuiaMovil.Content/wwwroot/index.html

# 3. El canal (carpeta dev/puente-2)
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh verificar

# 4. Las dos piezas
scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64

# 5. Si venís de la 0.1.5 con el ingreso de ensayo: las dos formas viejas cortan
FC_OIDC_EMISOR=https://receptor.example.net/realms/demo scripts/guion.sh verificar     # sale con 2
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64 -p:FcModoDeIngreso=Oidc   # sale con 1
```

El paso 5 es sólo para quien viene de la 0.1.5 con el ingreso de ensayo: las dos formas viejas cortan, y el mensaje dice qué usar (§11.2, pasos 8 y 9). El ingreso está en [T-N13.6.5](#t-n13-6-5). En el paso 1, con la 0.2.0 la orden llevaba `::`, y `dotnet new install` avisaba que está en desuso (§11.6); con `@` el aviso no sale (§12.2). En el paso 2, el `grep` muestra los tokens del estilo por defecto, que desde la 0.5.0 viene con la versión y no pide nada; usar otro estilo es tema de [T-N13.3.2](#t-n13-3-2).

Con el token de GitHub Packages, `dotnet new install` necesita las dos variables del paso 1 de `SALIDA.md` §3, las de la página de instalación del framework (`wiki/Instalar-los-paquetes.md` en `v0.1.3`, §1 a §3); ese camino queda SIN VERIFICAR: las corridas armaron los paquetes en un feed local, sin token (`SALIDA.md` §4, §10.4 y §11.5). La app que crea la plantilla ya trae su `nuget.config` con esa fuente, que lee las dos variables de entorno (§2 de la misma página): en el repositorio el token no se escribe nunca. Si falta el token, la misma página anota que la restauración da `401 Unauthorized` (tabla «Si algo falla»).

Los rodeos que quitan la 0.1.5 y la 0.2.0 (`SALIDA.md` §9, §10.2 y §11.4):
- con la 0.1.3, el volumen `fc-nuget` que crea `contenedor.sh` nacía de `root`, y la primera restauración fallaba con «Access to the path '/nuget/packages' is denied.» hasta cambiarle el dueño; con la 0.1.5, `contenedor.sh` crea sus volúmenes (`fc-nuget` y `fc-home`, el `HOME` del contenedor) con tu usuario y la etiqueta `uicascaron.dueno`;
- con la 0.1.3, la plantilla que instalaba `dotnet new install` se perdía con su contenedor, y la instalación y la app iban en una sola llamada; con la 0.1.5 queda en `fc-home`, y van en dos;
- con la 0.1.3 y con la 0.1.5, `dotnet new` dejaba los guiones de la app sin permiso de ejecución (`ls -l`: `-rw-r--r--`), `scripts/contenedor.sh` daba «Permiso denegado» (código 126) y la primera llamada tenía que ser `bash scripts/guion.sh claves`, que les daba el permiso a `contenedor.sh` y a `imagen.sh`; con la 0.2.0, la plantilla da el permiso al crear la app (una acción posterior de su `template.json`, que no corre en Windows): `ls -l scripts/` da `-rwxr-xr-x` en los tres y `scripts/guion.sh claves` corre directo (§11.2, pasos 3 y 4).

Con la 0.1.3, el contenido daba dos avisos `NU1903` (§9.5, paso 7); con la 0.1.5, la 0.2.0 y la 0.5.2, las dos piezas compilan con 0 advertencias y 0 errores (§10.2, pasos 10 y 11; §11.2, paso 7; §14.2, paso 7). Las salidas que siguen son de la corrida con la 0.1.3 (app `guia-movil`, 2026-12-09): quedan como corrieron, y lo demás que muestran queda SIN VERIFICAR con la 0.5.3.

Lo que crea la plantilla (`SALIDA.md` §6, recortado a las dos piezas):

```text
$ ls src/guia-movil.Shell src/guia-movil.Content
src/guia-movil.Content:
App.razor
declaracion-del-contenido.json
guia-movil.Content.csproj
_Imports.razor
Layout
Pages
Program.cs
wwwroot

src/guia-movil.Shell:
Actualizacion
App.cs
Auth
Bitacora.cs
Bridge
Catalogo
ConfiguracionDelCascaron.cs
Data
FabricaHttp.cs
guia-movil.Shell.csproj
Hosting
MauiProgram.cs
Pages
Platforms
Red
Resources
Sync
```

Los nombres de las carpetas ya cuentan la frontera: en el contenedor nativo están `Actualizacion`, `Bridge` (el puente), `Catalogo`, `Data` (la base local), `Red` y `Sync`; en el contenido, sólo páginas (`Pages`, `Layout`, `App.razor`) y la declaración de lo que el contenido le pide al teléfono, `declaracion-del-contenido.json` ([T-N13.4.2](#t-n13-4-2)). Los dos archivos de proyecto lo confirman (`SALIDA.md` §6):

```text
$ grep -nE 'ApplicationTitle|ApplicationId>|TargetFrameworks|PackageReference' src/guia-movil.Shell/guia-movil.Shell.csproj
30:    <TargetFrameworks>$(FcDestinos)</TargetFrameworks>
37:    <ApplicationTitle>guia-movil</ApplicationTitle>
39:    <ApplicationId>com.uicascaron.guiamovil</ApplicationId>
197:    <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
199:    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="$(VersionEfCore)" />
203:    <PackageReference Include="UICascaron.Core" Version="$(VersionUICascaron)" />
$ grep -nE 'Project Sdk|TargetFramework|PackageReference' src/guia-movil.Content/guia-movil.Content.csproj
1:<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
14:    <TargetFramework>net10.0</TargetFramework>
82:    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="$(VersionAspNetCore)" />
88:    <PackageReference Include="UICascaron.Content.Kit" Version="$(VersionUICascaron)" />
```

El contenedor nativo usa MAUI, la base SQLite y el paquete `UICascaron.Core`; el contenido usa el SDK de Blazor WebAssembly y el paquete `UICascaron.Content.Kit`, que trae el cliente del puente. En Linux, `FcDestinos` vale `net10.0-android` cuando no se lo da (`SALIDA.md` §2).

Las dos compilaciones, en la corrida con la 0.1.3 (`SALIDA.md` §6; cada «(…)» marca las líneas de restauración y, en el contenedor nativo, un aviso de XAML que se quitaron):

```text
$ dotnet build src/guia-movil.Content -c Release
(…)
  guia-movil.Content -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/guia-movil.Content.dll
  guia-movil.Content (Blazor output) -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:25.37

$ dotnet build src/guia-movil.Shell -c Debug -p:RuntimeIdentifier=android-x64
(…)
  guia-movil.Shell -> /app/guia-movil/src/guia-movil.Shell/bin/Debug/net10.0-android/android-x64/guia-movil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:04:21.85
```

Cada compilación produce un solo proyecto: compilar el contenido no arrastra al contenedor nativo, y compilar el contenedor nativo no arrastra al contenido. La salida del contenido es una carpeta `wwwroot` con archivos estáticos, lo que después viaja por el canal; la del contenedor nativo es un APK, el paquete instalable de Android, de 49.439.236 bytes, lo que se instala por la tienda. Ese APK no lleva todavía el contenido ni las claves: sirve para ver que el contenedor compila, no para instalarlo (`SALIDA.md` §2). En la corrida, `/app` es la carpeta montada; con `scripts/contenedor.sh` es `/work`, y sólo cambian las rutas de los mensajes (`SALIDA.md` §4).

Entorno de la corrida: imagen `fc-demo-build:f327f6144f9b`, con el SDK 10.0.400, el workload `maui-android` 10.0.20 (workload set 10.0.400.1) y OpenJDK 17.0.21.1; 2 CPU y 4 GB de memoria; 2026-12-09. La app pide el SDK 10.0.400 con `rollForward: latestPatch` en su propio `global.json`. La construcción de la imagen desde la receta se corrió el 2026-12-10, sin caché, con la orden de `scripts/imagen.sh`: tardó 20 min 40 s en una máquina con otras cargas y dejó una imagen de 8.754.314.414 B con la misma huella. La corrida con la 0.1.5 usó la misma imagen: la receta de `v0.1.5` da la misma huella (`SALIDA.md` §10.1).

En este ejemplo no se escribe código a mano: todo lo genera la plantilla, y por eso no se copia.

**EJ-N4.16 (E\*, guía 1: ver [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2)).** De él esta sección usa sólo que la misma partición ya estaba en la demo anterior del framework, en el repositorio público `hdcm-dev/Lab-Documentos`, carpeta `Concepts/Framework-Concept/Demo/`, revisión `19fa5b9`: el contenedor nativo `src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj` declara `<UseMaui>true</UseMaui>` (L30), y el contenido `src/FrameworkConcept.Content/FrameworkConcept.Content.csproj` empieza con `<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">` (L1). Es una lectura, no una corrida: `Ejemplos/01-Clean/EJ-N4.16-Razor-En-Contenedor-MAUI/SALIDA.md`, «Resultado».

#### 5. Preguntas guía

- En la app de la plantilla, ¿en qué proyecto va una pantalla nueva del relevamiento, y por qué camino llega al teléfono?
  - *Pista:* el primer bloque de la parte 2 y el listado de carpetas de EJ-N13.1, en la parte 4.
- ¿Qué carpetas del contenedor nativo de EJ-N13.1 corresponden a cosas que el contenido no puede hacer solo?
  - *Pista:* el párrafo que sigue al listado de carpetas, en la parte 4, y el segundo bloque de la parte 2.
- Te piden sumar la foto del hallazgo a la pantalla de captura. ¿Viaja por la tienda, por el canal o por los dos? ¿Y si la cámara ya estuviera en el catálogo del contenedor?
  - *Pista:* el tercer bloque de la parte 2, con la regla de frontera y el ejemplo de la cámara.
- ¿Cómo mostrarías, con una salida y no con una opinión, que el contenido no depende del contenedor nativo para compilar?
  - *Pista:* los pasos 3 y 4 de la salida de EJ-N13.1, y el bloque «La regla de dependencia, en otra frontera».
- ¿Cuándo no aplica? Cuando la app no necesita cambiar sus pantallas más rápido de lo que tarda la revisión de la tienda, o cuando casi todo lo que cambia es nativo: si cada cambio pide un permiso nuevo, todos viajan por la tienda y partir la app no gana nada (`KUIC` L59-L60).
  - *Pista:* `KUIC` §1, «No conviene», y la cuarta fila de la tabla de la parte 7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una pantalla de negocio en XAML dentro del contenedor nativo | Toda pantalla de negocio en el contenido; en el contenedor sólo arranque, error y «WebView viejo» |
| «Lo grande va por la tienda» | «Lo que pide un permiso o código nativo que el catálogo no tiene va por la tienda» |
| El contenido llama directo a una clase del contenedor nativo | El contenido le pide al contenedor por el puente, y se compila sin él |
| Abrir una página remota en un WebView y llamarlo «contenido» | El contenido se guarda en el teléfono y se sirve desde su disco |

La primera fila es el criterio de la unidad en el temario: «ninguna pantalla de negocio en el contenedor nativo». Las demás son criterio de esta guía, sobre `MFG` L143-L151, L219 y L856.

**Antipatrones.** Decidir dónde va un cambio por intuición, sin la regla; poner en el contenido una llamada a una API del navegador que pide permisos (lo prohíbe la compuerta del framework: [T-N13.7.1](#t-n13-7-1)); guardar el token de GitHub en el `nuget.config` del repositorio.

**Puntos clave.**
- El contenedor nativo se instala por la tienda y cambia poco; el contenido llega por el canal y cambia seguido.
- La regla de frontera decide: permiso o código nativo que el catálogo no tiene, tienda; lo demás, canal.
- En la app de la plantilla son dos proyectos que se compilan por separado.
- El contenido no conoce al contenedor nativo: le pide cosas por el puente.

#### 7. Anexo

La tabla «por tienda / por el canal» es el artefacto de esta sección y no tiene archivo propio: se comenta acá. Se completa con una fila por cambio, y se revisa contra la regla de frontera. Las filas son ILUSTRATIVO: cambios inventados para practicar, salvo la de la cámara, que es el ejemplo del libro (`MFG` L150-L151).

| Cambio | ¿Pide un permiso nuevo? | ¿Pide código nativo o una capacidad que el catálogo no tiene? | Viaja por | Por qué |
| --- | --- | --- | --- | --- |
| Sumar una pregunta «¿Hay banquina?» al formulario | No | No | Canal | Sólo cambia una pantalla del contenido |
| Corregir el texto de un botón | No | No | Canal | Ídem |
| Sumar la foto del hallazgo, sin cámara en el catálogo | Sí (cámara) | Sí | Tienda, y después el canal para la pantalla | El permiso va en el `AndroidManifest` del contenedor nativo |
| Pasar a una versión nueva de .NET MAUI | No | Sí | Tienda | «Permisos, código nativo y SDK sólo cambian por tienda» (`MFG` L220) |
| Mostrar la ubicación del hallazgo, con la ubicación ya en el catálogo | No | No | Canal | El contenido la pide por el puente ([U-N13.4](#u-n13-4)) |

Cada columna, con la pregunta que la completa:

| Columna | Pregunta que la completa |
| --- | --- |
| Cambio | ¿Qué cambia, dicho como lo vería la persona que usa la app? |
| ¿Pide un permiso nuevo? | ¿El teléfono tendría que preguntarle algo nuevo a la persona, o el `AndroidManifest` tendría que declarar algo nuevo? |
| ¿Código nativo o capacidad fuera del catálogo? | ¿Lo puede pedir el contenido por el puente con lo que el contenedor ya ofrece? El catálogo se lee en [T-N13.4.2](#t-n13-4-2) |
| Viaja por | Tienda, canal, o los dos en orden: primero el contenedor por la tienda, después la pantalla por el canal |
| Por qué | ¿Qué parte de la regla de frontera decide la fila? Si es otra razón (el propósito de la app), ver [T-N13.1.3](#t-n13-1-3) |

**Lista de verificación.**
- [ ] Ninguna fila pone una pantalla de negocio en el contenedor nativo.
- [ ] Cada fila «tienda» nombra el permiso, el código nativo o el SDK que la obliga.
- [ ] Cada fila «canal» usa sólo capacidades que el catálogo ya ofrece.
- [ ] Cuando un cambio necesita las dos vías, la fila dice el orden.
- [ ] Se revisó, para cada fila «canal», si el cambio altera el propósito de la app ([T-N13.1.3](#t-n13-1-3)).

**Fuentes.**
- UICascaron, commit `e63fe48` (ver «Fuentes» de [T-N13.1.1](#t-n13-1-1)): `MAUI-Framework-Developer-Guide.md` (`MFG`; L143-L151, L218-L221, L856, L858-L875); `Developer-Guide.md` (`DG`; L34, §4.2 L139-L169, ejercicio 1 L275-L284); `KUIC` (L59-L60). Etiqueta `v0.1.3` (`c7b7ff4`): `wiki/Instalar-los-paquetes.md` y la plantilla `uicascaron-app`.
- `MS-HOST` (ver «Fuentes» de [T-N13.1.1](#t-n13-1-1)), «Blazor WebAssembly».
- Lab-Documentos (repositorio público `hdcm-dev/Lab-Documentos`), https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9`, carpeta `Concepts/Framework-Concept/Demo/`.
- Repositorio de guías: `Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`; `Ejemplos/01-Clean/EJ-N4.16-Razor-En-Contenedor-MAUI/SALIDA.md`.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§1, L42-L47).

<a id="t-n13-1-3"></a>
### T-N13.1.3 Lo que permiten las tiendas

Marca PPS: opcional · Escenarios: E5 · C2 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir por qué las pantallas de la app tienen que correr dentro de un WebView para poder actualizarse sin la tienda, qué condición de compilación mantiene al contenido del lado permitido, qué cambio tiene que pasar por la tienda aunque no pida permisos, y qué queda sin resolver.

**Qué se necesita.** [T-N13.1.2](#t-n13-1-2): el contenedor nativo, el contenido y la regla de frontera. Leer un párrafo en inglés con ayuda.

La partición de la sección anterior no es un gusto de diseño: es lo que dejan hacer las tiendas. Google Play no deja que una app se cambie a sí misma por otro camino que el suyo, salvo el código que corre en un intérprete, como el JavaScript de un WebView. Apple, por su lado, no deja bajar código que cambie las funciones de la app, y pide su permiso previo para que la app le abra funciones del teléfono al software que baja. UICascaron lee esas reglas y de ahí salen tres decisiones: el contenido corre adentro de un WebView, se compila sin AOT y no puede cambiar el propósito de la app. Esta sección cita las dos políticas, abiertas en su página, muestra dónde quedan escritas esas decisiones en el framework, y dice qué sigue sin verificar. Lo que deja es una revisión de la tabla «por tienda / por el canal» contra las tiendas, que es lo que [U-N13.2](#u-n13-2) y [U-N13.3](#u-n13-3) construyen pieza por pieza.

#### 2. Definición

Un **WebView** es un componente que muestra una página web adentro de una app, sin abrir el navegador. Una **política de tienda** es el reglamento que la tienda aplica al revisar una app; si la app lo incumple, la tienda puede rechazarla o sacarla.

**¿Por qué las pantallas tienen que correr en un WebView para actualizarse solas?**

**Respuesta: porque Google Play prohíbe que una app se actualice por un camino distinto del suyo, y sólo exceptúa el código que corre en una máquina virtual o en un intérprete que llega a Android de forma indirecta, como el JavaScript de un WebView.**

La política *Device and Network Abuse* de Google Play dice: «An app distributed via Google Play may not modify, replace, or update itself using any method other than Google Play's update mechanism», y a continuación: «This restriction does not apply to code that runs in a virtual machine or an interpreter where either provides indirect access to Android APIs (such as JavaScript in a webview or browser)» (Play Console Help, *Device and Network Abuse*). Un **intérprete** es un programa que ejecuta código leyéndolo, sin convertirlo antes en instrucciones del procesador. UICascaron saca de ahí su regla: «Lo que se actualiza tiene que correr **dentro** de un WebView y tocar el teléfono **indirectamente**» (`DG` L134-L135). Indirectamente quiere decir por el puente: el contenido nunca llama a Android, le pide al contenedor nativo que lo haga ([U-N13.4](#u-n13-4)). **Qué no es:** un permiso para bajar cualquier cosa. La misma página dice: «Likewise, an app may not download executable code (such as dex, JAR, .so files) from a source other than Google Play», y pone como violación «a webview with added JavaScript Interface that loads untrusted web content». Por eso, en UICascaron, «todo lo que se baja va firmado y se sirve desde un origen local» (`01-Actualizacion-Sin-Tienda.md` en `e63fe48`, en adelante `T01`, L77-L78). La firma se enseña en [T-N13.5.4](#t-n13-5-4).

**¿Qué decisión de compilación mantiene al contenido del lado del código que se interpreta?**

**Respuesta: compilar el contenido sin AOT, con `RunAOTCompilation` en `false`, para que lo que baja el teléfono siga siendo código intermedio que el runtime de .NET interpreta dentro del WebView.**

Blazor WebAssembly puede correr de dos maneras. Por defecto, el código de .NET viaja como **IL** (*intermediate language*, el código intermedio que produce el compilador de C#) y lo ejecuta un intérprete hecho en WebAssembly. Con **AOT** (*ahead-of-time*, compilación anticipada), «you can compile your .NET code directly into WebAssembly» (`MS-HOST`, «Blazor WebAssembly»). El framework fija la primera manera en el proyecto del contenido, con un comentario que da el motivo: «Con AOT el código descargado deja de ser IL interpretado y cambia de clase ante las tiendas: habilitarlo es una decisión con su propia revisión, no una optimización» (`Demo/src/UICascaron.Content/UICascaron.Content.csproj` en `e63fe48`, L15-L18). **Qué no es:** una cuestión de velocidad. Microsoft presenta AOT como una mejora de rendimiento a cambio de un paquete más grande (`MS-HOST`), y en otra app sería una optimización; acá cambia qué es el código ante la tienda. Tampoco es una garantía: ninguna de las dos políticas nombra WebAssembly. En la página de Play no aparecen «WebAssembly» ni «wasm», y en la de Apple, en la parte leída, que incluye las pautas 2.5.2 y 4.7, tampoco. El framework dice lo mismo: «Ninguna política lo nombra» (`DG` L512). Por eso, que un `.wasm` interpretado cuente como «código interpretado» ante Play y ante Apple queda SIN VERIFICAR (`T01` L88-L89 lo marca «NO VERIFICADO»).

**¿Qué cambio del contenido tiene que salir igual por la tienda, aunque no pida ningún permiso ni código nativo?**

**Respuesta: el que cambia el propósito de la app o las funciones que declara en su ficha de la tienda.**

La pauta 2.5.2 de Apple dice que las apps no pueden «download, install, or execute code which introduces or changes features or functionality of the app, including other apps» (Apple, *App Review Guidelines*). UICascaron la lee así: «Un contenido que cambie el propósito declarado en la ficha de la tienda tiene que salir también por tienda» (`T01` L85-L86). La **ficha de la tienda** es la página pública de la app en la tienda, con su descripción y lo que dice hacer. Un formulario de relevamiento con una pregunta más sigue siendo un formulario de relevamiento; un módulo nuevo que la ficha no describe, por ejemplo un chat, no. **Qué no es:** la regla de frontera de [T-N13.1.2](#t-n13-1-2). Aquella decide por lo técnico (permisos, código nativo); esta, por lo que la app dice ser. Un cambio puede pasar la primera y no la segunda. Tampoco es algo que esta guía practique: iOS figura en el framework como «Diseño sin ensayo, NO VERIFICADO — sin Mac ni cuenta de Apple Developer» (`DG` L523), así que lo de Apple se lee como diseño.

**La pauta 4.7 y el puente.** 2.5.2 no es la única pauta de Apple que toca al canal. La 4.7 deja que una app ofrezca «certain software that is not embedded in the binary, specifically HTML5 and JavaScript mini apps and mini games», con reglas adicionales, y una de ellas, la 4.7.2, dice: «Your app may not extend or expose native platform APIs or technologies to the software without prior permission from Apple». Eso es lo que hace el puente: el contenedor nativo le ofrece al contenido, que es software bajado, funciones del teléfono como la ubicación o la base local ([U-N13.4](#u-n13-4)). `KUIC` lo lee con esas palabras: «Apple lo regula en 2.5.2 y 4.7, y la 4.7.2 condiciona a un permiso previo que la app exponga API nativas al software descargado, que es lo que hace el puente con el contenido que corre en el WebView: cómo lo aplica App Review a este caso es **NO VERIFICADO**» (`KUIC` L54). Leídas juntas (criterio de esta guía, sobre esa lectura): 2.5.2 pone el límite en las funciones de la app, que la pregunta del propósito vigila; 4.7 abre el camino del software bajado, que nombra HTML5 y JavaScript y no WebAssembly; y 4.7.2 pone una condición al puente. Si App Review exige ese permiso para el puente de UICascaron queda SIN VERIFICAR.

```mermaid
flowchart TD
    C["Un cambio"] --> Q1{"¿Pide un permiso o código nativo<br/>que el catálogo no tiene?"}
    Q1 -->|sí| T["Tienda"]
    Q1 -->|no| Q2{"¿Cambia el propósito<br/>que declara la ficha?"}
    Q2 -->|sí| T
    Q2 -->|no| K["Canal: contenido compilado sin AOT,<br/>firmado y servido desde el teléfono"]
```

El artefacto que deja esta sección es la tabla «por tienda / por el canal» revisada con las dos preguntas de la figura. Las secciones siguientes arman cada pieza: qué instala la tienda ([U-N13.2](#u-n13-2)) y dónde corre lo que llega por el canal ([U-N13.3](#u-n13-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Corregir la pantalla de captura en todos los teléfonos sin pasar por la revisión de la tienda es posible por la excepción del intérprete | C2: sin esa excepción, cada corrección esperaría la tienda |
| E2 | Sumar un valor de catálogo o una pregunta no cambia el propósito: va por el canal | — |
| E1 | No cambia nada: bajar la lista de tramos son datos, no código | — |
| E4 | No aplica en esta sección: la compuerta que prueba el «sin AOT» con un rojo provocado es de [U-N13.7](#u-n13-7) | — |
| E3, E6, E7 | No aplica: no pasan por el teléfono ni por la tienda | — |

En C1, la diferencia es dónde queda escrita la pregunta del propósito. Con B, es un punto de la revisión de la historia antes de publicar; con C, la especificación la pone como restricción: «ningún cambio de contenido altera el propósito declarado en la ficha».

#### 4. Ejemplos concretos

Este tema no tiene ejemplo con id. Su ejemplo es leer en el framework dónde quedaron escritas las dos lecturas de las tiendas, y revisar con ellas una tabla «por tienda / por el canal».

**1. El «sin AOT», en el proyecto del contenido.** Se lee en `e63fe48`, con el clon de la apertura del capítulo:

```bash
git show e63fe48:Demo/src/UICascaron.Content/UICascaron.Content.csproj | sed -n 15,18p
```

Lo que muestra:

```xml
    <!-- P1 — SIN AOT. Con AOT el código descargado deja de ser IL interpretado y cambia de clase ante las
         tiendas: habilitarlo es una decisión con su propia revisión, no una optimización. El empaquetador lo
         comprueba y la compuerta lo prueba con un rojo provocado (P8). -->
    <RunAOTCompilation>false</RunAOTCompilation>
```

En la etiqueta `v0.1.3` el mismo comentario y la misma línea están en L17-L20 del mismo archivo. La plantilla arma el contenido de la app a partir del contenido mínimo de esa demo (`Demo/plantilla/UICascaron.Templates.csproj` en `v0.1.3`, L3-L4). La app `guia-movil` de EJ-N13.1 conserva esa línea. Para verlo en tu app, desde su carpeta (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §7):

```bash
grep -n RunAOTCompilation src/guia-movil.Content/guia-movil.Content.csproj
```

```text
20:    <RunAOTCompilation>false</RunAOTCompilation>
```

**2. La pregunta del propósito, en la plantilla de pedido de cambios.** En UICascaron, cada cambio entra por un *pull request* (PR), un pedido de integración que otro revisa, y su plantilla trae la pregunta como campo obligatorio (`06-Procedimientos-PR-Integracion-Versionado.md` en `e63fe48`, L166-L170):

```markdown
## ¿Cambia el propósito declarado en la ficha de tienda?
<!-- Si un contenido o una definición agrega un módulo visible que la ficha no describe: Sí → sale también por tienda -->
- [ ] No
- [ ] Sí — sale también por tienda (explicar):
- [ ] No aplica (el PR no toca la demo)
```

Los PR se enseñan en el complemento de Entorno ([T-N6.1.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-1-2), «GitHub flow»); acá importa sólo que la pregunta del propósito no queda a la memoria de nadie.

**3. La actividad.** Tomá la tabla del anexo de [T-N13.1.2](#t-n13-1-2) y agregale una columna, «¿Cambia el propósito?», y dos filas nuevas: «sumar un chat entre cuadrillas» y «cambiar el color del botón principal». Una respuesta posible (ILUSTRATIVO: es un ejercicio, no una salida):

| Cambio | ¿Permiso o código nativo fuera del catálogo? | ¿Cambia el propósito? | Viaja por |
| --- | --- | --- | --- |
| Sumar la pregunta «¿Hay banquina?» | No | No | Canal |
| Sumar un chat entre cuadrillas | Depende del catálogo | Sí: la ficha describe una app de relevamiento | Tienda |
| Cambiar el color del botón principal | No | No | Canal |

**Lo que queda abierto.** Cuatro puntos que esta guía no resuelve y que el lector tiene que conocer:
- si un `.wasm` interpretado cuenta como «código interpretado» ante las tiendas: SIN VERIFICAR (parte 2);
- si App Review exige el permiso de la pauta 4.7.2 para el puente: SIN VERIFICAR (parte 2, «La pauta 4.7 y el puente»);
- las políticas cambian: las citas de esta sección son de las páginas abiertas el 2026-12-09, y antes de publicar se vuelven a abrir;
- la práctica en iOS: el framework no la ensayó (`DG` L523).

#### 5. Preguntas guía

- ¿Qué frase de la política de Google Play deja que el contenido se actualice sin la tienda, y qué condición pone?
  - *Pista:* el primer bloque de la parte 2, la cita de *Device and Network Abuse*.
- Un compañero propone activar AOT en el contenido «para que arranque más rápido». ¿Qué le preguntás antes de aceptarlo?
  - *Pista:* el segundo bloque de la parte 2 y el comentario del `.csproj` en la parte 4, punto 1.
- ¿Por qué el contenido se baja firmado y se sirve desde el teléfono, si la política de Play ya exceptúa el JavaScript en un WebView?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2.
- Un cambio no pide ningún permiso pero agrega un módulo que la ficha no describe. ¿Por dónde sale, y quién lo pregunta antes de integrarlo?
  - *Pista:* el tercer bloque de la parte 2 y la plantilla de PR de la parte 4, punto 2.
- ¿Qué afirmación sobre las tiendas no podés hacer todavía, y por qué?
  - *Pista:* «Lo que queda abierto», al final de la parte 4.
- ¿Cuándo no aplica? Cuando la app no se distribuye por una tienda, por ejemplo si se instala a mano en teléfonos del organismo; o cuando no hay contenido que se actualice por el canal. Entonces la excepción del intérprete no hace falta, aunque la firma sigue protegiendo lo que se baja.
  - *Pista:* el primer bloque de la parte 2: la restricción es de las apps «distributed via Google Play».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Google deja actualizar apps por fuera de la tienda» | «Google Play exceptúa el código que corre en un intérprete con acceso indirecto a Android, como el JavaScript en un WebView», con la cita y la fecha |
| «WebAssembly está permitido» | «Ninguna política nombra WebAssembly: si cuenta como código interpretado queda SIN VERIFICAR» |
| Activar AOT por rendimiento | Dejar `RunAOTCompilation` en `false` y tratar un cambio como decisión con su propia revisión |
| Revisar sólo si el cambio pide permisos | Revisar además si cambia el propósito declarado en la ficha |

**Antipatrones.** Citar la política de memoria o de un resumen, sin abrir la página; tratar lo que dice el framework sobre las tiendas como si fuera la política; dar por resuelto lo de iOS porque Android anda.

**Puntos clave.**
- Play prohíbe actualizarse por fuera de Play, salvo el código interpretado con acceso indirecto, como el JavaScript en un WebView.
- Por eso el contenido corre en un WebView, pide todo por el puente y se compila sin AOT.
- Lo que se baja va firmado y se sirve desde el teléfono, porque cargar contenido no confiable en un WebView es una violación.
- Un cambio que altera el propósito declarado sale por la tienda aunque no pida permisos.
- Si `.wasm` cuenta como código interpretado sigue SIN VERIFICAR.
- Apple pide permiso previo para abrirle funciones nativas al software bajado (4.7.2), que es lo que hace el puente: si lo exige en este caso sigue SIN VERIFICAR.

#### 7. Anexo

Las dos decisiones de esta sección son dos campos de `Plantilla-Publicacion-De-Contenido.md`, la plantilla de la guía para registrar una publicación de contenido. La plantilla entera se presenta y se completa en [T-N13.5.3](#t-n13-5-3), parte 7; acá se comentan sólo los dos campos que enseña esta sección, sobre la lista de publicación del framework (`MFG` L817-L824, §3.10):

```markdown
- Compilado sin AOT: Sí            <!-- ¿El proyecto del contenido tiene RunAOTCompilation en false?
                                        Si alguien lo cambió, ¿hubo una revisión propia de esa decisión? -->
- ¿Cambia el propósito de la ficha?: No
                                   <!-- ¿Agrega un módulo visible o una función que la ficha de la tienda
                                        no describe? Si es Sí, también sale por tienda -->
```

Los demás campos (versión, canal, commit de origen, puente compatible, `requires` y `optional`, índice firmado, paquetes retenidos, «Listo» probado, retiradas y verificación) los completa [T-N13.5.3](#t-n13-5-3). El campo del propósito viene de la plantilla de publicación de `T01` (L236), y el de AOT, de la lista de `MFG` (L818).

**Lista de verificación.**
- [ ] El contenido se compila sin AOT, y se puede mostrar la línea que lo fija.
- [ ] Se respondió si el cambio altera el propósito declarado en la ficha.
- [ ] Toda cita de una política lleva la página, la frase y la fecha en que se abrió.
- [ ] Lo que las políticas no dicen (WebAssembly) va como SIN VERIFICAR, no como permitido.

**Fuentes.**
- Google, Play Console Help, *Device and Network Abuse*, https://support.google.com/googleplay/android-developer/answer/9888379 (consultada el 2026-12-09).
- Apple, *App Review Guidelines*, https://developer.apple.com/app-store/review/guidelines/ (consultada el 2026-12-09), pautas 2.5.2, 4.7 y 4.7.2.
- `MS-HOST` (ver «Fuentes» de [T-N13.1.1](#t-n13-1-1)), «Blazor WebAssembly».
- UICascaron, commit `e63fe48` (ver «Fuentes» de [T-N13.1.1](#t-n13-1-1)): `Developer-Guide.md` (`DG`; L134-L135, L512, L523); `01-Actualizacion-Sin-Tienda.md` (`T01`; L77-L78, L85-L89, L236); `KUIC` (L54); `MAUI-Framework-Developer-Guide.md` (`MFG`; L817-L824); `06-Procedimientos-PR-Integracion-Versionado.md` (L166-L170); `Demo/src/UICascaron.Content/UICascaron.Content.csproj` (L15-L18). Etiqueta `v0.1.3`: el mismo `.csproj` (L17-L20) y `Demo/plantilla/UICascaron.Templates.csproj` (L3-L4).

<a id="u-n13-2"></a>
## U-N13.2 El contenedor nativo: `MauiProgram`, permisos y pantallas propias

Marca PPS: opcional

**Qué es.** La app de captura tiene dos partes que se publican por caminos distintos ([U-N13.1](#u-n13-1)): el contenedor nativo (*native shell*; en la jerga del proyecto, «cascarón»), que es la app .NET MAUI que se instala por la tienda, y el contenido, las pantallas de negocio que bajan por la red. Esta unidad abre el contenedor nativo y lee tres cosas: el archivo donde se arman sus objetos, `MauiProgram.cs`; los permisos de Android que declara, que sólo pueden cambiar con una versión nueva en la tienda; y las pocas pantallas que dibuja él mismo, que son las que el teléfono muestra cuando el contenido no puede arrancar. Cierra con lo que hace la app cuando se abre desde cero y cuando vuelve de estar en segundo plano. En el caso, es la parte de la app que la cuadrilla instala una vez y que tiene que seguir andando aunque el contenido venga roto.

En esta guía «contenedor» tiene tres sentidos, y se dicen siempre completos: **contenedor nativo**, la app MAUI; **contenedor de servicios**, el objeto que arma `MauiProgram` y entrega los objetos que cada clase necesita ([U-N1.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10), guía 1); y **contenedor Docker**, donde se compilan los ejercicios.

**Para quién.** El practicante que va a construir o mantener la app de captura del escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», en el contexto C2, la rama «captura MAUI sin conexión». Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos); C1 es el método, tradicional (B) o con SDD (C), y en esta unidad no cambia nada: las dos variantes leen el mismo framework. También le sirve a quien revisa un cambio ajeno y tiene que decir si ese cambio obliga a publicar en la tienda.

**Qué deja.** Una lectura comentada del contenedor nativo de tu app: qué registra `MauiProgram.cs` y con qué vida, qué permisos declara el manifiesto de Android y por qué, y qué pantalla propia aparece en cada caso en que el contenido no arranca. Se comprueba con la identificación y la lectura comentada (las plantillas de la parte 7 de [T-N13.2.1](#t-n13-2-1) y de [T-N13.2.2](#t-n13-2-2)), y con el ejercicio 1, que compila la app desde cero en un contenedor Docker: ejercita en parte el punto 4 de la definición de terminado del Plan de Trabajo de la PPS, «el sistema levanta desde cero».

**Qué hay que saber antes.**
- [U-N13.1](#u-n13-1) (esta guía, «¿Por qué otro cliente?»): qué viaja por la tienda y qué por el canal.
- [U-N1.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, «El arranque de una aplicación .NET»): registrar ([T-N1.10.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3)) y resolver ([T-N1.10.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-5)) en el contenedor de servicios. `MauiProgram` aplica esa idea a una app de teléfono.
- [T-N1.3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3) (guía 1, «Ciclos de vida»): uno para toda la aplicación, uno por pedido o uno cada vez.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (complemento de Entorno), sólo para correr el ejercicio 1 en un contenedor Docker.
- Leer un archivo XML (etiquetas y atributos): se da por sabido; ninguna unidad lo enseña.

**Temas.** [T-N13.2.1 `MauiProgram`](#t-n13-2-1) · [T-N13.2.2 Permisos por tienda](#t-n13-2-2) · [T-N13.2.3 Pantallas propias](#t-n13-2-3) · [T-N13.2.4 Ciclo de vida](#t-n13-2-4)

**Versiones y entorno de este capítulo.** UICascaron es el repositorio público `UICascaron-Framework/UICascaron`. Está en borrador: cada fragmento va citado con su revisión y se lee por su concepto, no como una interfaz estable. La lectura es del commit `e63fe48`; los números de línea de la app que genera la plantilla son de la etiqueta `v0.1.3` (commit `c7b7ff4`), y donde las dos difieren se avisa en el lugar. El lector instala la 0.5.3 (etiqueta `v0.5.3`, commit `48fd43b`; hasta la edición anterior, la 0.2.0, `252f9ca`). EJ-N13.1 corrió con la 0.5.2 (su `SALIDA.md` §14), y con la 0.5.3 se armó la app que corrió en un teléfono Android 13 (EJ-N13.7 y EJ-N13.9, sus `SALIDA.md` §9); qué corrió con cada versión está en «Versiones», al comienzo de la guía. Los ejemplos que corrieron con la 0.1.5, la 0.1.3 o la 0.1.2 quedan como corrieron, y lo que muestran queda SIN VERIFICAR con la 0.5.3. La compilación del ejercicio 1 corrió con el SDK de .NET 10.0.400, el workload `maui-android` 10.0.20 y OpenJDK 17.0.21.1, dentro de la imagen de compilación del framework, `fc-demo-build:f327f6144f9b`, el 2026-12-09 con la 0.1.3, el 2026-12-11 con la 0.1.5, el 2026-12-18 con la 0.2.0 y el 2026-12-19 con la 0.5.0, la 0.5.1 y la 0.5.2. Las salidas de un teléfono que se citan son de un emulador Android 13 (API 33) con WebView 109, con la plantilla 0.1.2; la corrida de EJ-N13.7 se repitió con la 0.1.3 y con la 0.1.5 (su `SALIDA.md` §7 y §8).

<a id="t-n13-2-1"></a>
### T-N13.2.1 `MauiProgram`

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.2 (E), EJ-N13.1 (E\*, ver [T-N13.1.2](#t-n13-1-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A encontrar en el contenedor nativo el lugar donde se arman todos sus objetos, a decir qué registra y con qué vida, y a distinguir lo que registra el contenedor nativo de lo que registra el contenido.

**Qué se necesita.** Registrar y resolver en el contenedor de servicios ([T-N1.10.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3), [T-N1.10.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-5)) y los ciclos de vida ([T-N1.3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)). Leer C# básico.

En la API de la guía 1, `Program.cs` arma el contenedor de servicios antes de atender el primer pedido. Una app .NET MAUI hace lo mismo en otro archivo, `MauiProgram.cs`, con un método que se llama al crear el proceso de la app. El contenedor nativo de UICascaron registra ahí unos treinta objetos: la base local, el actualizador, el servidor que entrega el contenido al WebView, el puente, la red, la sesión y el outbox (la cola de envío; [T-N13.6.2](#t-n13-6-2)). Casi todos viven lo que vive la app, y las pantallas se crean cada vez. Esta sección lee ese archivo como lo tiene tu app recién generada y deja una tabla de lectura: cada registro con su vida y su motivo. Esa tabla es la que la sección siguiente usa para ubicar qué parte del contenedor nativo depende de un permiso.

#### 2. Definición

**¿Dónde se juntan, en una app de teléfono hecha con .NET, todos los objetos que la app va a necesitar, antes de que se vea la primera pantalla?**

**Respuesta: en `MauiProgram.CreateMauiApp`, que crea el constructor de la app, le dice qué clase es la aplicación con `UseMauiApp<App>()`, registra los servicios en `builder.Services` y cierra con `builder.Build()`.**

Resuelve que ninguna clase del contenedor nativo tenga que crear con `new` lo que usa: lo pide en su constructor y el contenedor de servicios se lo entrega. Microsoft lo recomienda así: el registro «should be performed in a single method in your app. This method should be invoked early in the app's lifecycle», y «Apps should typically perform this in the `CreateMauiApp` method in the `MauiProgram` class» (Microsoft Learn, *Dependency injection in .NET MAUI*, sección «Registration»). En Android, quien lo llama es la clase de la aplicación de Android de tu app, `MainApplication`: `protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();` (`Demo/src/UICascaron.Shell/Platforms/Android/MainApplication.cs` en `e63fe48`, L9). Android crea esa clase al crear el proceso: «The Application class, or your subclass of the Application class, is instantiated before any other class when the process for your application/package is created» (Android Developers, *Application*). Que MAUI no vuelva a llamar a `CreateMauiApp` mientras viva el proceso queda SIN VERIFICAR: no se leyó el código de `MauiApplication`. Lo registrado pasa al contenedor cuando se llama a `Build()`, y después ya no cambia: «the types registered with the dependency injection container will be immutable and no longer can be updated or modified» (misma página). Es la **raíz de composición** de la app (*composition root*, [T-N1.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-2)): el único lugar que sabe qué clase concreta va en cada lugar. **Qué no es:** el `Program.cs` de ASP.NET Core. Los dos arman un contenedor de servicios con la misma biblioteca, pero `MauiProgram` no levanta un servidor, no tiene una cadena de *middleware* ni atiende pedidos HTTP: arma una app que tiene una ventana. Tampoco es el `Program.cs` del contenido, que arma su propio contenedor de servicios dentro del WebView ([T-N13.3.5](#t-n13-3-5)).

**¿Cuánto vive cada objeto que entrega el contenedor de servicios de una app de teléfono, y quién lo decide?**

**Respuesta: lo decide el método con que se registra: `AddSingleton` da una sola instancia para toda la vida de la app, y `AddTransient`, una nueva cada vez que alguien la pide.**

Resuelve que haya una sola base, un solo actualizador y un solo puente por proceso, y que cada pantalla nazca limpia. Microsoft define las dos vidas así: `AddSingleton<T>` «Creates a single instance of the object which will remain for the lifetime of the app», y `AddTransient<T>` «Creates a new instance of the object when requested during resolution» (*Dependency injection in .NET MAUI*, «Dependency lifetime»). La misma página aconseja «`AddTransient<T>` for pages and view models» y «`AddSingleton<T>` for shared services such as database connections, settings, or caches». La tercera vida, `AddScoped`, en una app MAUI sin Blazor no tiene frontera: «scoped services effectively behave like singletons for the lifetime of the app» (misma sección). UICascaron no la usa en el contenedor nativo. **Qué no es:** el `AddScoped` del contenido. En el contenido, que es Blazor WebAssembly, `AddScoped` vale «una instancia por arranque del contenido» (`Demo/src/UICascaron.Content/Program.cs` en `e63fe48`, L20-L23; lo explica [T-N13.3.5](#t-n13-3-5)). Son dos contenedores de servicios distintos, en dos lugares distintos del teléfono, y el criterio de esta unidad es no confundirlos: lo que registra `MauiProgram` vive en el proceso nativo; lo que registra el contenido vive en el WebView y se pierde cuando el WebView se recarga.

**¿Cómo llega a una pantalla del contenedor nativo lo que necesita, si nadie la crea con `new`?**

**Respuesta: el contenedor de servicios la crea cuando alguien la pide, y en ese momento llena su constructor con los objetos registrados; si falta uno, la pide igual y falla.**

Pedirle un objeto al contenedor de servicios es **resolver**. En UICascaron, la app arranca resolviendo su primera pantalla: `servicios.GetRequiredService<ArranquePage>()` (`Demo/src/UICascaron.Shell/App.cs` en `e63fe48`, L19), y cada pantalla siguiente se pide con un ayudante que hace lo mismo, `App.Pantalla<T>()` (L49-L50). `ArranquePage` declara en su constructor siete objetos (la base, el proveedor del actualizador, el contenido activo, el sincronizador, las consultas al canal, la red y la sesión) y nunca los crea (`Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs` en `e63fe48`, L32-L33). Si uno de esos tipos no estuviera registrado, el contenedor no puede armar la pantalla: Microsoft dice que, al resolver, «If the type hasn't been registered, the container throws an exception» (*Dependency injection in .NET MAUI*, «Resolution»). El compilador no lo ve, porque los registros se leen al correr. **Qué no es:** la navegación de MAUI Shell, que resuelve las páginas sola por su ruta. El contenedor nativo de UICascaron no usa MAUI Shell: reemplaza la página raíz a mano (`App.MostrarRaiz`, `App.cs` L39-L43). Y el proyecto se llama `UICascaron.Shell`, pero no tiene que ver con `Microsoft.Maui.Controls.Shell`, el componente de navegación (`Decisiones/ADR-0001-Contenedor-Nativo.md` en `e63fe48`, L89-L91).

**Si venís de Spring.** `MauiProgram` cumple el papel de una clase `@Configuration` con sus `@Bean`: es donde se declara qué objetos administra el contenedor. La vida por defecto de Spring es la de `AddSingleton`: «The singleton scope is the default scope in Spring», y la de `AddTransient` se parece a `prototype`, que «Scopes a single bean definition to any number of object instances» (Spring Framework 7.1.0, *Bean Scopes*). La comparación es criterio de esta guía: en .NET la vida se elige en cada registro, y no hay una por defecto.

La pregunta siguiente es qué parte de todo esto no puede cambiar sin pasar por la tienda: los permisos ([T-N13.2.2](#t-n13-2-2)).

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework lo resume así: «Hay una sola instancia de cada pieza por proceso: una base, un actualizador, un puente y un `HybridWebView`. Las pantallas son transitorias y se crean cada vez» (`KMAUI` en `v0.5.3`, §2, L59-L61).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Todo lo que la captura usa del teléfono (la base local, el outbox, la red, la sesión) es un objeto registrado en `MauiProgram`, con vida de toda la app | C2: la base y el outbox son del contenedor nativo y no del contenido; por eso el hallazgo queda guardado aunque el contenido se recargue ([U-N13.6](#u-n13-6)) |
| E2 | El alta de un activo desde la app usa los mismos objetos registrados: la base y la cola | C5: el dato queda «pendiente de subir» en la base del contenedor nativo ([U-N13.6](#u-n13-6)) |
| E4 | El ejercicio 1 compila la app desde cero en un contenedor Docker, sin instalar MAUI en la máquina: es la parte de «levanta desde cero» que toca a la app | — |
| E1, E3, E6, E7 | No aplica: bajar tramos, editar geometría en QGIS, revisar en la oficina y bajar el problema a tareas no cambian lo que registra `MauiProgram` | — |

#### 4. Ejemplos concretos

**EJ-N13.2 (E).** Demuestra qué registra el contenedor nativo de UICascaron y con qué vida, y qué permisos declara. Precondiciones: el repositorio del framework clonado; no se compila nada. Resultado esperado: en `MauiProgram.cs`, `UseMauiApp<App>()` y una lista de registros, casi todos `AddSingleton`, más cinco pantallas `AddTransient`; en `AndroidManifest.xml`, tres permisos ([T-N13.2.2](#t-n13-2-2)). Dónde: `Demo/src/UICascaron.Shell/MauiProgram.cs` y `Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml`, en `e63fe48` y en `v0.1.3` (`c7b7ff4`), del repositorio público `UICascaron-Framework/UICascaron`; es lectura, sin carpeta propia en los ejemplos de la guía.

Para leerlo en tu máquina:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git show v0.1.3:Demo/src/UICascaron.Shell/MauiProgram.cs | cat -n
git diff e63fe48 v0.1.3 -- Demo/src/UICascaron.Shell/MauiProgram.cs
```

**EJ-N13.1 (E\*, ver [T-N13.1.2](#t-n13-1-2)).** De este ejemplo, esta sección usa sólo el archivo que deja la plantilla. La app que genera `dotnet new uicascaron-app -n guia-movil` con la 0.1.3 trae el contenedor nativo completo en `src/guia-movil.Shell/`, y su `MauiProgram.cs` es el mismo archivo que el de `v0.1.3`, byte por byte (`SALIDA.md` §7, con las órdenes de abajo). Lo que generás es lo que esta sección lee. Para generar la app con la 0.2.0 y compilar los dos proyectos, las órdenes están en `Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §11.3; las dos que compilan son:

```bash
scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64
```

En las dos corridas dieron «Compilación correcta», 0 advertencias y 0 errores (`SALIDA.md` §2, pasos 3 y 4, con la 0.1.3; §10.2, pasos 10 y 11, con la 0.1.5). La comparación que sigue corrió con la 0.1.3 (app `guia-movil`) y queda como corrió; con la 0.1.5 queda SIN VERIFICAR. Para comparar tu archivo con el del framework, desde la carpeta del repositorio clonado:

```bash
git show v0.1.3:Demo/src/UICascaron.Shell/MauiProgram.cs > /tmp/framework-MauiProgram.cs
diff <ruta-de-tu-app>/src/guia-movil.Shell/MauiProgram.cs /tmp/framework-MauiProgram.cs && echo iguales
```

En la corrida, desde la carpeta de la app, `diff` no encontró diferencias y los dos archivos dan el mismo `sha1sum` (`SALIDA.md` §7):

```text
$ diff src/guia-movil.Shell/MauiProgram.cs /tmp/framework-MauiProgram.cs && echo iguales
iguales
79dd1399a2dcba7f2599a2fc51dee0f05bd3aa18  src/guia-movil.Shell/MauiProgram.cs
79dd1399a2dcba7f2599a2fc51dee0f05bd3aa18  /tmp/framework-MauiProgram.cs
```

**1. El armado** (`MauiProgram.cs` en `v0.1.3`, L15-L26; igual en `e63fe48`):

```csharp
/// <summary>
/// Composición del cascarón: qué objeto usa cada pieza. Casi todo es singleton porque hay una sola de cada cosa por
/// proceso (una base, un actualizador, un puente, un HybridWebView). Las pantallas se crean cada vez.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        var s = builder.Services;
```

El comentario ya dice la regla de las vidas. `UseMauiApp<App>()` nombra la clase de la aplicación, que es la que abre la ventana ([T-N13.2.4](#t-n13-2-4)); `s` es la lista de registros.

**2. Los registros, por grupo.** En `v0.1.3` hay 27 `AddSingleton`; en `e63fe48`, 23. Las primeras 54 líneas no cambian entre las dos revisiones: la 0.1.3 suma cuatro registros en el grupo de red y acciones (commit `1657bc1`, «T1-6»). La tabla agrupa como agrupan los comentarios del archivo:

| Líneas (`v0.1.3`) | Grupo, según el comentario | Registros | Vida |
| --- | --- | --- | --- |
| L28 | Configuración | `ConfiguracionDelCascaron` | una para toda la app |
| L37-L40 | Datos: EF Core con SQLite, en los datos privados de la app | `IDb` (con una fábrica que arma `DbSqlite` con la ruta del archivo), `AlmacenDeDefinicionesSqlite` | una para toda la app |
| L43-L47 | Actualizador, con sus adaptadores de Android | `MotorWeb`, `EntornoDelCascaron`, `ClienteDeCanalHttp`, `ProveedorDelActualizador`, `ConsultasDelCanal` | una para toda la app |
| L50-L54 | Servidor de contenido, puente y eventos | `ContenidoActivo`, `ServidorDeContenido`, `EmisorDeEventos`, `DespachadorDelPuente`, `PuenteDelCascaron` | una para toda la app |
| L57-L65 | Red combinada y política de acciones | `IMonitorDeRed`, `TimeProvider.System`, `AccionesDeLaPoc.Declarar()`, `AlmacenDeReferencias`, `IGuardiaDeAcciones`, `AtencionDeAcciones`, `AtencionDeRed` | una para toda la app |
| L68-L70 | Sesión: OIDC con PKCE (el ingreso con una cuenta, que se ve en [T-N13.6.5](#t-n13-6-5)) y desbloqueo con la seguridad del teléfono | `CofreDeSesion`, `ISesionDelUsuario`, `AtencionDeSesion` | una para toda la app |
| L73 | Todo `HttpClient` sale de una fábrica | `FabricaHttp` | una para toda la app |
| L76-L78 | Outbox y sincronización | `IdentidadDelDispositivo`, `ClienteDelReceptor`, `SincronizadorDelOutbox` | una para toda la app |
| L81-L85 | Pantallas XAML propias | `ArranquePage`, `ContenidoPage`, `WebViewViejoPage`, `EstadoTerminalPage`, `DiagnosticoPage` | una nueva cada vez |

Los cuatro registros que suma la 0.1.3 (L58-L62 y L64) traen un comentario que te toca a vos: «Una app hecha con la plantilla cambia AccionesDeLaPoc.Declarar() por las suyas» (L58-L59). En `e63fe48` las pantallas están en L75-L79 y el grupo de red y acciones ocupa L57-L59.

Tres formas de registrar aparecen en el archivo, y conviene reconocerlas:
- por tipo, `s.AddSingleton<ContenidoActivo>();`: el contenedor de servicios crea la clase y llena su constructor;
- por interfaz, `s.AddSingleton<IMonitorDeRed, MonitorDeRed>();`: quien pide `IMonitorDeRed` recibe un `MonitorDeRed` ([T-N1.10.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-4));
- con una fábrica o un objeto ya creado, `s.AddSingleton<IDb>(_ => new DbSqlite(…))` y `s.AddSingleton(TimeProvider.System)`: cuando el objeto necesita un dato que el contenedor de servicios no conoce, como la ruta del archivo de la base.

**3. Por qué casi todo es singleton.** Lo dice el comentario de L16-L17: «hay una sola de cada cosa por proceso (una base, un actualizador, un puente, un HybridWebView)». Dos instancias de la base abrirían dos veces el mismo archivo; dos sincronizadores podrían mandar dos veces el mismo hallazgo. Las pantallas, en cambio, «se crean cada vez»: cada vez que el arranque decide adónde ir, pide una pantalla nueva con `App.Pantalla<T>()`.

**4. Lo que registra el contenido, para no confundirlo.** El `Program.cs` del contenido registra el cliente del puente, la sesión del puente, el estado de red y la sesión del contenido, los cuatro con `AddScoped` (`Demo/src/UICascaron.Content/Program.cs` en `e63fe48`, L22-L28). No hay ninguna base ni ninguna cola: el contenido se las pide al contenedor nativo por el puente ([U-N13.4](#u-n13-4)).

**5. Qué se rompe si falta un registro.** Si borrás, por ejemplo, la línea de `DiagnosticoPage`, la app compila: el compilador no lee los registros. La falla aparece al correr, cuando alguien toca «Diagnóstico» y `App.Pantalla<DiagnosticoPage>()` no encuentra el tipo: según Microsoft, «the container throws an exception». Qué excepción y qué mensaje muestra el teléfono en ese caso queda SIN VERIFICAR: ninguna corrida de esta guía lo provocó en la app. El mismo error, en una API web, está capturado y leído en [T-N1.10.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3), parte 4, con la forma «Unable to resolve service for type '…' while attempting to activate '…'».

#### 5. Preguntas guía

- ¿Qué objeto del contenedor nativo tiene que vivir toda la app, y qué pasaría si tuviera dos instancias?
  - *Pista:* el punto 3 de la parte 4, y el grupo «Outbox y sincronización» de la tabla del punto 2.
- ¿Qué se rompe si falta un registro, y cuándo te enterás?
  - *Pista:* el tercer bloque de la parte 2 y el punto 5 de la parte 4.
- ¿Por qué las cinco pantallas propias van con `AddTransient` y no con `AddSingleton`?
  - *Pista:* el segundo bloque de la parte 2 (la recomendación de Microsoft) y el punto 3 de la parte 4.
- Un compañero agrega una clase nueva al contenido con `AddScoped` y dice que «vive toda la app, como en `MauiProgram`». ¿Qué le contestás?
  - *Pista:* el «Qué no es» del segundo bloque de la parte 2, y el punto 4 de la parte 4.
- En tu app generada, ¿qué línea vas a cambiar para declarar las acciones de tu negocio?
  - *Pista:* el comentario de L58-L59 citado debajo de la tabla del punto 2.
- ¿Cuándo no aplica? Cuando lo que querés cambiar es una pantalla de negocio o un servicio del contenido: eso vive en el `Program.cs` del contenido y viaja por el canal, sin tocar `MauiProgram` ni pasar por la tienda.
  - *Pista:* el «Qué no es» del primer bloque de la parte 2 y [T-N13.1.2](#t-n13-1-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La base local registrada con `AddTransient`: cada pantalla abre su propia conexión al mismo archivo | La base con `AddSingleton`, una por proceso, como en L38-L39 |
| Una pantalla que hace `new DespachadorDelPuente(…)` en su constructor | La pantalla declara lo que necesita en su constructor y la crea el contenedor de servicios |
| «Es `AddScoped`, así que vive por pantalla», dicho de un registro del contenedor nativo | En MAUI sin Blazor, `AddScoped` se porta como singleton; el contenedor nativo no lo usa |
| Una lectura que lista los registros sin su vida | Una lectura que dice, para cada registro, su vida y por qué |

La primera fila es criterio de esta guía, apoyado en el comentario de L16-L17; las demás salen de la página de Microsoft citada en la parte 2.

**Antipatrones.** Registrar en el contenedor nativo un servicio que sólo usa una pantalla del contenido; poner lógica de negocio en `MauiProgram` («si es tal teléfono, registrar tal cosa») en lugar de configuración; copiar en el contenido un registro del contenedor nativo «para tenerlo a mano», que deja dos instancias que no se ven entre sí.

**Puntos clave.**
- `MauiProgram.CreateMauiApp` es la raíz de composición del contenedor nativo: se llama al crear el proceso, desde `MainApplication`, y termina con `Build()`.
- En UICascaron, casi todo es `AddSingleton` (uno por proceso) y las pantallas propias son `AddTransient` (una nueva cada vez).
- Un registro que falta no lo ve el compilador: falla al resolver, en el teléfono.
- El contenido tiene su propio contenedor de servicios, con `AddScoped`, y no comparte instancias con el nativo.

#### 7. Anexo

La lectura comentada de `MauiProgram`, que es el artefacto que deja esta sección. Una fila por grupo de registros, con la pregunta que completa cada columna:

```markdown
| Líneas | Registro | Vida | Por qué esa vida | Quién lo pide | ¿Usa un permiso? |
| --- | --- | --- | --- | --- | --- |
| <Lnn-Lmm, con la revisión> | <tipo, o interfaz → clase> | <una para toda la app / una nueva cada vez> | <¿hay una sola de esta cosa por proceso, o cada uso necesita una limpia?> | <¿qué constructor lo declara? ArranquePage, el puente, otro servicio> | <¿toca algo del teléfono que pida permiso? Si sí, cuál (lo completa T-N13.2.2)> |
```

La última columna se completa en [T-N13.2.2](#t-n13-2-2), parte 7.

**Lista de verificación.**
- [ ] Cada línea de registro de `MauiProgram.cs` está en una fila, con su revisión.
- [ ] Cada fila dice su vida y el motivo, no sólo el método.
- [ ] Ningún registro del contenido aparece en la tabla del contenedor nativo.
- [ ] Las pantallas propias están identificadas y su vida es una nueva cada vez.
- [ ] Si la app cambió algo de la plantilla, la tabla lo marca.

**Fuentes.** Las fuentes en línea de este capítulo se consultaron el 2026-12-09.
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron: commit `e63fe48`, `Demo/src/UICascaron.Shell/MauiProgram.cs` (L16-L17, L24-L79), `Demo/src/UICascaron.Shell/Platforms/Android/MainApplication.cs` (L9), `Demo/src/UICascaron.Shell/App.cs` (L19, L39-L43, L49-L50), `Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs` (L32-L33), `Demo/src/UICascaron.Content/Program.cs` (L20-L28), `Decisiones/ADR-0001-Contenedor-Nativo.md` (L89-L91); etiqueta `v0.1.3` (`c7b7ff4`), `Demo/src/UICascaron.Shell/MauiProgram.cs` (L15-L85) y el commit `1657bc1`.
- EJ-N13.1, `Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` (2026-12-09).
- Microsoft Learn, *Dependency injection in .NET MAUI*, https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/dependency-injection?view=net-maui-10.0 (actualizada el 2026-03-25): «Registration», «Dependency lifetime» y «Resolution».
- Android Developers, *Application*, https://developer.android.com/reference/android/app/Application: la descripción de la clase.
- Spring Framework 7.1.0, *Bean Scopes*, https://docs.spring.io/spring-framework/reference/core/beans/factory-scopes.html.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§2, L59-L61).

<a id="t-n13-2-2"></a>
### T-N13.2.2 Permisos por tienda

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.2 (E, ver [T-N13.2.1](#t-n13-2-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A encontrar los permisos de Android que declara el contenedor nativo, a decir para qué sirve cada uno, a distinguir los que el sistema da al instalar de los que hay que pedirle a la persona, y a reconocer qué cambio obliga a publicar una versión nueva en la tienda.

**Qué se necesita.** [T-N13.2.1](#t-n13-2-1) (qué objetos tiene el contenedor nativo) y [T-N13.1.2](#t-n13-1-2) (qué viaja por la tienda y qué por el canal).

En Android, una app no puede usar la red, la cámara o la ubicación si no lo declaró antes en un archivo que va dentro del instalador: el **manifiesto** (`AndroidManifest.xml`). Como el manifiesto viaja con el instalador, un permiso nuevo sólo llega al teléfono con una versión nueva de la app, por la tienda; el contenido, que baja por la red, no puede sumarlo. En `e63fe48`, el contenedor nativo de UICascaron declara tres permisos, ninguno de los cuales le pide nada a la persona; desde la 0.4.0 declara cinco, y los dos que suma para la cámara se le piden a la persona en el uso. Micrófono y ubicación no están: el día que la captura los use, habrá que publicar en la tienda y, además, pedirle permiso a la persona mientras usa la app. Esta sección lee el manifiesto y deja, para cada permiso, para qué está y por dónde llega; con eso se completa la última columna de la lectura de [T-N13.2.1](#t-n13-2-1).

#### 2. Definición

**¿Qué clase de cambio en la app no puede llegar al teléfono por el canal, aunque el contenido se actualice solo?**

**Respuesta: todo lo que cambia el instalador del contenedor nativo: un permiso nuevo, código nativo nuevo o una versión nueva del SDK; eso sólo llega publicando en la tienda.**

Resuelve saber, antes de empezar un cambio, si va a tardar lo que tarda el canal o lo que tarda una revisión de tienda. El libro de UICascaron lo pone como la confusión con «Actualizar el contenedor nativo»: «Permisos, código nativo y SDK sólo cambian por tienda» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L220). Y da la regla de frontera: «si algo necesita un permiso o un código nativo que el catálogo no tiene, va al contenedor nativo y viaja por tienda; si no, es contenido» (mismo libro, L856). El **catálogo de capacidades** es la lista de funciones del teléfono que el contenedor nativo sabe atender por el puente ([T-N13.4.2](#t-n13-4-2)). **Qué no es:** un permiso que pide el contenido. El contenido corre en un WebView y no declara nada en el manifiesto; las API del navegador que piden permisos, como `navigator.geolocation`, le están prohibidas ([T-N13.4.1](#t-n13-4-1)). Si la pantalla de captura necesita la ubicación, el permiso lo declara el contenedor nativo y la pantalla la pide por el puente.

**¿Qué diferencia hay entre un permiso que Android da solo al instalar y uno que la persona tiene que aceptar mientras usa la app?**

**Respuesta: el nivel de protección del permiso: los de nivel `normal` se otorgan al instalar; los de nivel `dangerous`, llamados permisos en tiempo de ejecución, además de declararse hay que pedirlos en el momento de usarlos.**

Resuelve qué tiene que programar el contenedor nativo además de la línea del manifiesto. Android lo explica así: los permisos de instalación «give your app limited access to restricted data or let your app perform restricted actions that minimally affect the system or other apps», y «The system automatically grants your app the permissions when the user installs your app»; los de tiempo de ejecución, «also known as dangerous permissions», requieren que la app los pida: «you need to request runtime permissions in your app before you can access the restricted data» (Android Developers, *Permissions on Android*). Los tres de UICascaron son de nivel `normal`: `ACCESS_NETWORK_STATE`, «Allows applications to access information about networks»; `INTERNET`, «Allows applications to open network sockets»; y `USE_BIOMETRIC`, «Allows an app to use device supported biometric modalities» (Android Developers, *Manifest.permission*). Los que la captura va a necesitar, según el diseño del framework, son de nivel `dangerous`: `CAMERA`, `RECORD_AUDIO` y `ACCESS_FINE_LOCATION` (misma referencia). Para la foto, ese diseño prevé `MediaPicker.CapturePhotoAsync`, que «Abre la cámara del sistema», y como permisos «`Permissions.Camera` en MAUI + `AndroidManifest.xml` (`CAMERA`)» (`Framework-APP.md` en `e63fe48`, L200 y L205). **Qué no es:** una regla de Android que diga que toda foto pide permiso. Android aclara: «You can fulfill many use cases in your app, such as taking photos […] without needing to declare any permissions» (*Permissions on Android*); declarar `CAMERA` es una decisión del diseño del framework. **Qué no es, tampoco:** el elemento `<queries>` del mismo manifiesto. No es un permiso: declara con qué otras apps necesita hablar la tuya, porque desde Android 11 «the system makes some apps visible to your app automatically, but it filters out other apps by default» (Android Developers, *Declaring package visibility needs*). UICascaron lo usa para ver el navegador con el que se ingresa a la cuenta.

La pregunta siguiente es qué muestra el contenedor nativo cuando algo de esto falla y el contenido no puede arrancar ([T-N13.2.3](#t-n13-2-3)).

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework lo pone como regla, «Una capacidad nueva del teléfono es un cambio de tienda», y como punto de su lista de control: «Si es una capacidad nueva: entra al catálogo del puente, y el contenido la declara (`requires` u `optional`)» (`KMAUI` en `v0.5.3`, L51 y L240). Qué capacidades hay hoy, y cuáles faltan, está en [T-N13.4.4](#t-n13-4-4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La foto, el audio y la ubicación del hallazgo necesitan permisos que hoy el contenedor nativo no declara: sumarlos es una versión nueva por tienda, y además pedirlos en el momento | C2: sin señal la app sigue usando los permisos que ya tiene; un permiso nuevo no llega hasta que la persona actualice desde la tienda |
| E2 | El alta de un activo con foto usa el mismo permiso de cámara | C5: sin foto el alta puede quedar parcial; que falte la foto no prueba que falte la función |
| E4 | La compuerta del framework compara el manifiesto con el catálogo de capacidades, según el comentario del manifiesto (L6-L7); se ve en [T-N13.7.1](#t-n13-7-1) | — |
| E1, E3, E6, E7 | No aplica: bajar tramos usa la red que ya está declarada, y la edición en QGIS, la revisión en la oficina y el paso del problema a tareas no tocan el teléfono | — |

#### 4. Ejemplos concretos

Esta sección usa el segundo archivo de EJ-N13.2 ([T-N13.2.1](#t-n13-2-1)): el manifiesto de Android del contenedor nativo. Es el mismo archivo en `e63fe48` y en `v0.1.3`, y el que genera la plantilla en tu app (`src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml`) es igual, byte por byte: en la corrida de EJ-N13.1, `diff` no encontró diferencias y los dos dan el mismo `sha1sum`, `63884359afe5691198568116d4e44f19615249ad` (`SALIDA.md` §7), como con `MauiProgram.cs` ([T-N13.2.1](#t-n13-2-1), parte 4). Para verlo y compararlo con el tuyo:

```bash
git show e63fe48:Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml | cat -n
git show e63fe48:Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml > /tmp/framework-AndroidManifest.xml
diff <ruta-de-tu-app>/src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml /tmp/framework-AndroidManifest.xml && echo iguales
```

**1. El manifiesto entero** (`Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` en `e63fe48`, L1-L20):

```xml
<?xml version="1.0" encoding="utf-8"?>
<!-- El «manifiesto de la app» (P10, glosario): sólo cambia por tienda. P12: declara sólo lo que el
     catálogo implementa (Core/Contracts/Puente/CatalogoDeCapacidades.cs):
       network.status → ACCESS_NETWORK_STATE
       auth.session   → USE_BIOMETRIC y <queries> CustomTabsService (folio 038; DISENO-RED-Y-AUTENTICACION.md §7)
     INTERNET lo usa el actualizador para el canal, no es una capacidad del contenido. La compuerta compara este
     archivo con el catálogo (P8). La actividad del redirect OIDC (com.uicascaron.demo://callback) la declara
     el atributo [IntentFilter] de Shell/Auth/CallbackDeAutenticacion.cs, no este archivo. -->
<manifest xmlns:android="http://schemas.android.com/apk/res/android">
	<!-- P2: sólo HTTPS; ver Platforms/Android/Red/ -->
	<application android:allowBackup="true" android:supportsRtl="true" android:networkSecurityConfig="@xml/network_security_config"></application>
	<uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
	<uses-permission android:name="android.permission.INTERNET" />
	<uses-permission android:name="android.permission.USE_BIOMETRIC" />
	<queries>
		<intent>
			<action android:name="android.support.customtabs.action.CustomTabsService" />
		</intent>
	</queries>
</manifest>
```

El comentario de arriba es la lectura que pide esta sección, hecha por el propio framework: cada permiso, con la capacidad que lo usa.

**2. Para qué está cada uno.**

| Línea | Declaración | Para qué, según el comentario | Nivel en Android | Llega por |
| --- | --- | --- | --- | --- |
| L12 | `ACCESS_NETWORK_STATE` | la capacidad `network.status`: saber si hay red | `normal` | tienda |
| L13 | `INTERNET` | el actualizador, para consultar el canal; «no es una capacidad del contenido» | `normal` | tienda |
| L14 | `USE_BIOMETRIC` | la capacidad `auth.session`: desbloquear con la seguridad del teléfono | `normal` | tienda |
| L15-L19 | `<queries>` con `CustomTabsService` | la capacidad `auth.session`: ver el navegador del ingreso | no es un permiso | tienda |

El nivel de cada permiso sale de *Manifest.permission*; ninguno de los tres pide un diálogo a la persona. Cámara, micrófono y ubicación no están declarados: es coherente con el catálogo de `e63fe48`, que tiene `device.info`, `network.status` y `auth.session` (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L55-L58). Eso vale para un contenedor anterior a la 0.4.0. Desde la 0.4.0, el manifiesto declara cinco permisos: suma `CAMERA` y `WRITE_EXTERNAL_STORAGE` (éste, sólo hasta Android 12, con `android:maxSdkVersion="32"`), los dos de nivel `dangerous`, que se piden en el uso (`Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` en `v0.5.3`, L16-L20), y el catálogo trae `camera.capture` (`CatalogoDeCapacidades.cs` en `v0.5.3`, L68).

**3. Lo que cuesta sumar la foto.** Para que la captura saque fotos, según el diseño del framework (`Framework-APP.md`, L200 y L205), el contenedor nativo necesita tres cosas, y las tres viajan por la tienda: la línea en el manifiesto, la capacidad en el catálogo y el código que pide el permiso a la persona antes de abrir la cámara. La línea del manifiesto es ésta; en `e63fe48` no estaba, y desde la 0.4.0 está (`Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` en `v0.5.3`, L19):

```xml
<uses-permission android:name="android.permission.CAMERA" />
```

Cómo pide UICascaron el permiso en el momento, y qué hace la pantalla mientras tanto, se trata en [T-N13.4.4](#t-n13-4-4). En un teléfono Android 13 con la 0.5.3, el pedido se vio: el diálogo del sistema, negar, «Ahora no» y cancelar (`Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/SALIDA.md` §9 y `capturas/0.5.3-telefono-7-camara-permiso-del-sistema.png` a `0.5.3-telefono-10-camara-cancelada.png`); la foto y su envío desde el teléfono quedan SIN VERIFICAR (en el navegador, con el puente simulado, corrieron en EJ-N13.13). Lo que sí se puede decir desde ahora: los teléfonos que no actualicen la app siguen con el contenedor nativo viejo, sin la capacidad en su catálogo. Una pantalla del contenido que declare la cámara como `optional` esconde el botón; si la declara como `requires`, esa versión del contenido no se activa en esos teléfonos ([T-N13.4.2](#t-n13-4-2)).

#### 5. Preguntas guía

- ¿Qué permiso suma la foto, de qué nivel es y qué más hay que programar además de la línea del manifiesto?
  - *Pista:* el segundo bloque de la parte 2 y el punto 3 de la parte 4.
- Te piden que la app «use el GPS» y alguien propone hacerlo sólo con una versión nueva del contenido. ¿Por qué no alcanza?
  - *Pista:* el primer bloque de la parte 2, con su «Qué no es».
- ¿Qué pasa con los teléfonos que no actualizaron la app desde la tienda cuando llega un contenido que usa la cámara?
  - *Pista:* el último párrafo del punto 3 de la parte 4, y [T-N13.4.2](#t-n13-4-2).
- `INTERNET` está declarado, pero no aparece en el catálogo de capacidades. ¿Quién lo usa?
  - *Pista:* la segunda fila de la tabla del punto 2 de la parte 4.
- ¿Es `<queries>` un permiso que la persona tenga que aceptar?
  - *Pista:* el «Qué no es» del segundo bloque de la parte 2.
- ¿Cuándo no aplica? Cuando el cambio es de una pantalla, una regla o un texto del contenido: no toca el manifiesto y viaja por el canal.
  - *Pista:* la regla de frontera del libro citada en el primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Declarar «por las dudas» cámara, micrófono y ubicación desde la primera versión | Declarar sólo lo que el catálogo implementa, como dice el comentario del manifiesto (L2-L3) |
| Declarar `CAMERA` en el manifiesto y abrir la cámara sin pedir el permiso | Declararlo y pedirlo en el momento de usarlo, porque es de nivel `dangerous` |
| Planificar «sumar la foto» como una versión del contenido | Planificarlo como una versión del contenedor nativo por tienda, más un contenido que la declare `optional` mientras haya teléfonos viejos |
| Una lectura del manifiesto que lista permisos sin decir quién los usa | Una lectura que dice, para cada permiso, la capacidad o la pieza que lo usa |

La primera fila es la regla del framework; la segunda sale de *Permissions on Android*; la tercera y la cuarta son criterio de esta guía.

**Antipatrones.** Usar desde el contenido una API del navegador que pide permisos «porque en la computadora anda»; copiar el manifiesto de otra app con permisos que la tuya no usa; tratar `<queries>` como si fuera un permiso.

**Puntos clave.**
- El manifiesto viaja dentro del instalador: un permiso nuevo es una versión nueva por tienda.
- En `e63fe48`, UICascaron declara tres permisos de nivel `normal`, cada uno atado a una capacidad o a una pieza del contenedor nativo; desde la 0.4.0 suma los dos de la cámara, de nivel `dangerous`.
- Cámara, micrófono y ubicación son de nivel `dangerous`: se declaran y, además, se piden en el momento.
- El contenido nunca declara permisos; pide la capacidad por el puente.

#### 7. Anexo

La lectura comentada del manifiesto, con la pregunta que completa cada columna. Sus filas completan la última columna de la tabla de [T-N13.2.1](#t-n13-2-1), parte 7:

```markdown
| Línea | Declaración | ¿Qué capacidad o qué pieza la usa? | Nivel | ¿Se pide en el momento? | ¿Cambia por tienda? |
| --- | --- | --- | --- | --- | --- |
| <Lnn> | <uses-permission o queries> | <id del catálogo (network.status…) o pieza del contenedor nativo (actualizador…)> | <normal / dangerous / no es permiso; según Manifest.permission> | <sí sólo si es dangerous> | <siempre sí> |
```

El campo «permiso que declara el contenedor y si viaja por tienda» de la plantilla del puente, `Plantilla-Capacidad-Del-Puente.md`, se completa con esta misma tabla cuando se diseña una capacidad nueva ([T-N13.4.2](#t-n13-4-2), parte 7).

**Lista de verificación.**
- [ ] Cada `uses-permission` tiene una capacidad del catálogo o una pieza del contenedor nativo que lo use.
- [ ] Ningún permiso está declarado sin uso.
- [ ] Cada permiso `dangerous` tiene el código que lo pide en el momento.
- [ ] El cambio que suma un permiso está planificado como versión por tienda.
- [ ] El contenido no usa ninguna API del navegador que pida permisos.

**Fuentes.**
- UICascaron, commit `e63fe48`, `Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` (L1-L20), `MAUI-Framework-Developer-Guide.md` (L220, L856), `02-Cascaron-Puente-Y-Capacidades.md` (L55-L58), `Framework-APP.md` (L200, L205); el manifiesto es igual en `v0.1.3`.
- Android Developers, *Permissions on Android*, https://developer.android.com/guide/topics/permissions/overview: «Workflow for using permissions», «Install-time permissions» y «Runtime permissions».
- Android Developers, *Manifest.permission*, https://developer.android.com/reference/android/Manifest.permission: `ACCESS_NETWORK_STATE`, `INTERNET`, `USE_BIOMETRIC`, `CAMERA`, `RECORD_AUDIO`, `ACCESS_FINE_LOCATION`.
- Android Developers, *Declaring package visibility needs*, https://developer.android.com/training/package-visibility/declaring.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (L51, L240).

<a id="t-n13-2-3"></a>
### T-N13.2.3 Pantallas propias

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N4.15 (E\*, guía 1: ver [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2); contraste), EJ-N13.7 (E\*, ver [T-N13.5.3](#t-n13-5-3); sólo su registro y una captura)

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer las pocas pantallas que dibuja el contenedor nativo sin el contenido, a decir cuándo aparece cada una y por qué no pueden ser parte del contenido, y a distinguirlas de una app MAUI cuyas pantallas de negocio son XAML.

**Qué se necesita.** [T-N13.2.1](#t-n13-2-1) (las pantallas son `AddTransient` y se piden con `App.Pantalla<T>()`). Para el contraste, haber visto MVVM en [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2) ayuda, pero no es obligatorio.

En una app MAUI común, las pantallas se escriben en **XAML**, el lenguaje de marcado de MAUI que describe una pantalla con controles nativos (etiquetas, botones, listas). En UICascaron las pantallas de negocio no son XAML: son el contenido, que corre en un WebView. Pero hay momentos en que el contenido no puede mostrarse: mientras se abre la base y se decide qué versión usar, cuando el WebView del teléfono es demasiado viejo, cuando ninguna versión del contenido está sana o cuando la base es de otra versión. Para esos momentos el contenedor nativo trae cinco pantallas XAML propias. Esta sección las recorre, muestra el punto del código donde el arranque elige una y deja una tabla de cada pantalla con su motivo. El ciclo de vida de [T-N13.2.4](#t-n13-2-4) explica cuándo se vuelve a pasar por ese punto.

#### 2. Definición

**¿Qué ve la persona en el teléfono cuando las pantallas de negocio no pueden arrancar?**

**Respuesta: una de las pantallas XAML del contenedor nativo, que sólo existen para el arranque, el diagnóstico, el WebView viejo y el estado terminal.**

Resuelve que la app nunca quede en blanco: siempre hay algo que explica qué pasa y qué hacer. La guía del framework las dibuja dentro de lo que «Se instala por tienda», como «Pantallas XAML propias», con cuatro nombres: «arranque · diagnóstico · WebView viejo · estado terminal» (`Developer-Guide.md` en `e63fe48`, L143-L145), y el libro dice que el contenedor nativo «tiene pantallas propias en XAML (arranque, error, «WebView viejo»), […] y no contiene pantallas de negocio» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L143-L145). La quinta, la que muestra el contenido, es `ContenidoPage`: una pantalla XAML que sólo aloja el `HybridWebView` ([U-N13.3](#u-n13-3)). **Qué no es:** una pantalla de negocio hecha con MVVM. En una app MAUI como la de EJ-N4.15, las pantallas de negocio son XAML con su ViewModel ([T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2)); en UICascaron, ninguna pantalla XAML lleva un formulario ni una lista del negocio.

**¿Por qué esas pantallas no pueden venir con el contenido, si el contenido se actualiza solo?**

**Respuesta: porque aparecen justo cuando el contenido no puede correr, así que tienen que estar en el instalador y dibujarse sin el WebView.**

Resuelve el caso que el contenido no puede resolver por sí mismo. Si el WebView del teléfono es más viejo que el que necesita Blazor WebAssembly, el contenido no arranca y no puede mostrar ni su propio error; si las versiones del contenido fallaron, no hay contenido que mostrar. El comentario de la pantalla del WebView viejo lo dice: el contenido de .NET 10 necesita Android System WebView 94 o mayor, «con uno más viejo […] el runtime no arranca» (`Demo/src/UICascaron.Shell/Pages/WebViewViejoPage.xaml` en `e63fe48`, L2-L4); el mínimo está fijo en el código, `WebViewMinimo = 94` (`Demo/src/UICascaron.Core/Contracts/ParametrosDeProducto.cs`, L10). **Android System WebView** es el componente del sistema que dibuja páginas web dentro de las apps; se actualiza desde la tienda, aparte de la app. **Qué no es:** una página de error del contenido, como la que muestra Blazor cuando una pantalla Razor falla. Esa existe sólo si el contenido ya arrancó; las pantallas propias cubren lo que pasa antes.

La pregunta siguiente es cuándo decide el contenedor nativo cuál de estas pantallas mostrar, y qué cambia si la app se abre desde cero o vuelve de segundo plano ([T-N13.2.4](#t-n13-2-4)).

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework trae una tabla de las pantallas propias con, para cada una, cuándo se ve y qué estados hay que recorrer; la de arranque se ve «Mientras se abre la base y el actualizador decide la versión; no usa la red» (`KMAUI` en `v0.5.3`, §4, L113-L117).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Si la versión nueva del contenido viene rota y la anterior también, la cuadrilla ve «No hay contenido para mostrar» y no una pantalla en blanco; el hallazgo ya guardado sigue en la base | C2: sin señal la pantalla de estado terminal espera la red para buscar otra versión; los datos y los pendientes «siguen guardados» |
| E2 | Igual que E5: un alta guardada no se pierde porque el contenido no arranque | C5: el pendiente de subir sigue en la cola, aunque se vea una pantalla propia |
| E4 | En una demostración desde cero, la primera pantalla que se ve es la de arranque, que no usa la red | — |
| E1, E3, E6, E7 | No aplica: no hay pantalla propia del contenedor nativo en la bajada de tramos, la edición en QGIS, la oficina ni el paso del problema a tareas | — |

#### 4. Ejemplos concretos

Este tema no tiene un ejemplo propio con id. Su ejemplo es leer, en el repositorio del framework, el punto donde el arranque elige la pantalla, y ver dos salidas de una corrida en emulador. Para leerlo:

```bash
git show e63fe48:Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs | sed -n 100,124p
git show e63fe48:Demo/src/UICascaron.Shell/Pages/EstadoTerminalPage.xaml.cs | sed -n 33,45p
git show e63fe48:Demo/src/UICascaron.Shell/Pages/WebViewViejoPage.xaml
```

**1. Dónde se elige la pantalla** (`Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs` en `e63fe48`, L100-L124; comentarios omitidos):

```csharp
private void Ir(ResultadoDeArranque resultado)
{
    switch (resultado.Estado)
    {
        case EstadoDeArranque.ContenidoListo:
            App.MostrarRaiz(App.Pantalla<ContenidoPage>());
            break;

        case EstadoDeArranque.MotorDesactualizado:
            App.MostrarRaiz(App.Pantalla<WebViewViejoPage>());
            _consultas.ConsultarEnSegundoPlano(DisparadorDeConsulta.ArranqueEnFrio);
            break;

        case EstadoDeArranque.CascaronNoSoportado:
            App.MostrarRaiz(App.Pantalla<EstadoTerminalPage>().Configurar(MotivoTerminal.CascaronNoSoportado, string.Join("\n", resultado.Notas)));
            break;

        default:
            App.MostrarRaiz(App.Pantalla<EstadoTerminalPage>().Configurar(MotivoTerminal.SinContenidoSano, string.Join("\n", resultado.Notas)));
            _consultas.ConsultarEnSegundoPlano(DisparadorDeConsulta.ArranqueEnFrio);
            break;
    }
}
```

Cada rama pide una pantalla nueva con `App.Pantalla<T>()` y la pone como raíz: no se puede volver atrás a la de arranque. Sólo una rama muestra el contenido. Si el arranque mismo falla, el `catch` de L57-L66 muestra el estado terminal con el motivo de la base de otra versión («La app no puede abrir sus datos») o con el de un error inesperado («Algo falló al arrancar»). En `v0.1.3` el archivo suma tres líneas para mostrar el nombre de la app en el título; la elección es la misma.

**2. Qué dice cada pantalla.** Los textos están en el código; no se capturaron en pantalla en esta guía, salvo el diagnóstico (punto 3):

| Pantalla | Cuándo aparece | Texto que muestra (código en `e63fe48`) | Qué deja hacer: botones del código y, entre comillas, lo que pide la explicación |
| --- | --- | --- | --- |
| `ArranquePage` | siempre, al abrir con el proceso cerrado | «UICascaron» arriba y la línea de estado «Arrancando…» (`ArranquePage.xaml`, L10 y L12) | nada: «No usa la red» (L2-L3) |
| `WebViewViejoPage` | el WebView del teléfono es menor que 94 | «Hay que actualizar el WebView del sistema» (`WebViewViejoPage.xaml`, L11) | «Abrir Play Store» y «Diagnóstico» (L22-L23) |
| `EstadoTerminalPage`, sin contenido sano | ni la versión actual ni la anterior del contenido sirven | «No hay contenido para mostrar» (`EstadoTerminalPage.xaml.cs`, L38-L39) | «Reintentar ahora», visible sólo en este caso (`EstadoTerminalPage.xaml`, L15; `.cs`, L47), y «Diagnóstico» (L16); además busca otra versión sola cuando vuelve la red (`.cs`, L50-L53) |
| `EstadoTerminalPage`, app no soportada | esta versión del contenedor nativo quedó por debajo de la mínima | «Actualizá la app» (`.cs`, L40-L41) | «Diagnóstico»; la explicación pide «Instalá la versión nueva» |
| `EstadoTerminalPage`, base de otra versión | el **esquema** de la base (la estructura de sus tablas, con un número de versión) no coincide | «La app no puede abrir sus datos» (`.cs`, L42-L43) | «Diagnóstico»; la explicación pide «Reinstalá la versión que la creó o una más nueva» |
| `EstadoTerminalPage`, error del arranque | el arranque mismo falló por otra causa | «Algo falló al arrancar» (`.cs`, L44) | «Diagnóstico»; la explicación pide «Cerrá la app y volvé a abrirla» |
| `DiagnosticoPage` | a pedido, desde la barra nativa de la página del contenido (desde la 0.5.1, desde el menú ⋮ del contenido), desde el WebView viejo y desde el estado terminal | «Diagnóstico» (`DiagnosticoPage.xaml`, L8) | «Actualizar» (L10); ver las versiones, el actualizador, la base y el outbox |

Desde la 0.5.2 (contenedor nativo 2.4.0), estas pantallas toman los estilos `Cascaron*` de `Estilo/Componentes.xaml`, con los colores de los tokens del estilo; Estado terminal, WebView viejo y Desbloqueo no tienen barra nativa, y la app trae splash e ícono (`emblema.svg` e `icono.svg`, con el color de marca) (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §14.2 y §14.4). Desde la 0.5.1, la página del contenido tampoco tiene barra nativa (`Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml` en `v0.5.3`, L10): la única barra es la del contenido, y «Diagnóstico» es la primera opción de su menú ⋮ (`Demo/src/UICascaron.Content/Layout/MainLayout.razor` en `v0.5.3`, L62-L64), que se ofrece sólo con el puente 2.3.0 o posterior; hasta la 0.5.0 era un botón de la barra nativa. Diagnóstico conserva su barra nativa, con «Actualizar». Tres de esos textos dicen lo mismo: «Tus datos y las encuestas sin enviar siguen guardados». Es la promesa que el contenedor nativo puede cumplir porque la base es suya ([T-N13.2.1](#t-n13-2-1)).

**3. Dos salidas de una corrida.** La corrida de EJ-N13.7 ([T-N13.5.3](#t-n13-5-3)), con la plantilla 0.1.2 en un emulador Android 13 con WebView 109, deja ver el camino feliz: el registro del primer arranque empieza con `arranque: pantalla visible` y, 13 segundos después, dice `arranque: ContenidoListo 1.0.0+local` (`Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` §6.2). Entre las dos líneas, el usuario ve la pantalla de arranque. La misma corrida capturó la pantalla de diagnóstico del contenedor nativo, con su barra «Actualizar» y la sección «Actualizador»: «current / previous: 1.0.0+local / —» y «En staging: 1.1.0+local» (`Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/capturas/3-v2-en-staging.png`, del emulador con la 0.1.2). Con la 0.5.3, en un teléfono, la misma pantalla se abre desde el menú ⋮ (`capturas/0.5.3-telefono-3-menu-diagnostico.png`) y muestra el contenedor nativo 2.4.0 (build 6), el puente 2.3.0 y «current / previous: 1.0.0+local / —» bajo una barra nativa del color de marca con «Actualizar» (`capturas/0.5.3-telefono-4-diagnostico.png`; `SALIDA.md` §9). El teléfono guarda dos versiones del contenido, la activa (`current`) y la anterior (`previous`), y **staging** es la versión ya bajada que espera al próximo arranque en frío para activarse (`01-Actualizacion-Sin-Tienda.md` en `e63fe48`, L112 y L135-L137); lo enseñan [T-N13.5.1](#t-n13-5-1) y [T-N13.5.3](#t-n13-5-3). Las ramas del WebView viejo y del estado terminal no se provocaron en ninguna corrida de esta guía: lo que se ve en esos casos queda SIN VERIFICAR en pantalla, y lo que dice esta parte sale del código.

**4. El contraste: una app MAUI con pantallas de negocio.** EJ-N4.15 es la app MAUI del laboratorio público `hdcm-dev/Lab-E2E.WebBlazor`, en la revisión `1f02f402054f8b256489e875e10879852dcfc16d`. Su `MauiProgram.cs` registra ViewModels (L49-L51) y tres pantallas de negocio con `AddTransient`, entre ellas la de localidades y la de la encuesta (L53-L55), y su manifiesto de Android no declara ningún permiso (`src/MovilidadUrbana.MAUI/Platforms/Android/AndroidManifest.xml`, L1-L6). Ahí las pantallas XAML son el negocio, y cambiarlas es publicar en la tienda. Su salida registrada está en `Ejemplos/01-Clean/EJ-N4.15-MVVM-En-MAUI/SALIDA.md`. En UICascaron las cinco pantallas XAML son del contenedor nativo y ninguna es del negocio.

#### 5. Preguntas guía

- ¿Qué ve la persona de la cuadrilla si su teléfono tiene un WebView menor que 94, y qué puede hacer desde ahí?
  - *Pista:* la segunda fila de la tabla del punto 2 de la parte 4.
- ¿Por qué la pantalla del WebView viejo no puede ser una página Razor del contenido?
  - *Pista:* el segundo bloque de la parte 2.
- En el código del arranque, ¿cuántas ramas terminan mostrando el contenido, y qué hace la de «sin contenido sano» además de mostrar su pantalla?
  - *Pista:* el punto 1 de la parte 4.
- Te piden agregar a la app una pantalla XAML con la lista de hallazgos del día. ¿Qué regla del framework rompe, y dónde va esa lista?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2, y [T-N13.1.2](#t-n13-1-2).
- ¿Cuándo no aplica? Cuando el contenido arrancó bien: desde ahí la persona ve las pantallas del contenido, y la única pantalla propia que puede abrir es la de diagnóstico.
  - *Pista:* la primera rama del punto 1 y la última fila de la tabla del punto 2 de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una pantalla XAML con un formulario del negocio «porque anda sin WebView» | Ninguna pantalla de negocio en el contenedor nativo; el formulario es contenido |
| Un estado terminal que dice «Error» y nada más | Un estado terminal que dice qué pasó, qué hacer y que los datos siguen guardados |
| Mostrar el contenido aunque el WebView no alcance, «a ver si anda» | Comparar con el mínimo antes de activar y, si no alcanza, mostrar la pantalla propia |

La primera fila es el criterio de la guía para esta unidad («ninguna pantalla de negocio en el contenedor nativo»); la segunda y la tercera salen del código citado en la parte 4.

**Antipatrones.** Usar la pantalla de arranque para pedir datos a la persona; agregar al contenedor nativo una pantalla de negocio porque «es más rápido que esperar al contenido», que después sólo puede cambiar por tienda; dejar que una pantalla propia dependa de la red para mostrarse.

**Puntos clave.**
- El contenedor nativo trae cinco pantallas XAML: arranque, contenido (que aloja el WebView), WebView viejo, estado terminal y diagnóstico.
- Aparecen cuando el contenido no puede correr, por eso viajan en el instalador.
- La elección se hace una vez, en el arranque, y la pantalla elegida queda como raíz.
- Ninguna es una pantalla de negocio; en una app MAUI con MVVM, en cambio, las pantallas XAML son el negocio.

#### 7. Anexo

La tabla de pantallas propias de tu app, con la pregunta que completa cada columna:

```markdown
| Pantalla | ¿Cuándo aparece? | ¿Qué le dice a la persona? | ¿Qué le deja hacer? | ¿Por qué no puede ser del contenido? | ¿Usa la red para mostrarse? |
| --- | --- | --- | --- | --- | --- |
| <clase XAML> | <rama del arranque, o a pedido> | <título y explicación, como están en el código> | <botones> | <¿aparece cuando el contenido no corre?> | <debería ser «no»> |
```

**Lista de verificación.**
- [ ] Cada pantalla XAML del contenedor nativo está en la tabla con la rama que la muestra.
- [ ] Ninguna es una pantalla de negocio.
- [ ] Cada estado terminal explica qué hacer y qué pasó con los datos.
- [ ] Ninguna pantalla propia necesita la red para mostrarse.
- [ ] Hay una forma de llegar al diagnóstico desde cada pantalla de error.

**Fuentes.**
- UICascaron, commit `e63fe48`, `Developer-Guide.md` (L143-L145), `MAUI-Framework-Developer-Guide.md` (L143-L145), `Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs` (L57-L66, L100-L124), `ArranquePage.xaml` (L2-L3, L10, L12), `WebViewViejoPage.xaml` (L2-L4, L11, L22-L23), `EstadoTerminalPage.xaml` (L15-L16), `EstadoTerminalPage.xaml.cs` (L36-L53), `DiagnosticoPage.xaml` (L8, L10), `Demo/src/UICascaron.Core/Contracts/ParametrosDeProducto.cs` (L10), `01-Actualizacion-Sin-Tienda.md` (L112, L135-L137).
- EJ-N13.7, `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` §6.2 y `capturas/3-v2-en-staging.png` (2026-12-09).
- EJ-N4.15, Lab-E2E.WebBlazor (repositorio público `hdcm-dev/Lab-E2E.WebBlazor`), https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`, `src/MovilidadUrbana.MAUI/MauiProgram.cs` (L49-L55) y `src/MovilidadUrbana.MAUI/Platforms/Android/AndroidManifest.xml` (L1-L6); salida en `Ejemplos/01-Clean/EJ-N4.15-MVVM-En-MAUI/SALIDA.md` (2026-12-09).
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§4, L113-L117).

<a id="t-n13-2-4"></a>
### T-N13.2.4 Ciclo de vida

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.7 (E\*, ver [T-N13.5.3](#t-n13-5-3); sólo su registro)

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir los dos modos en que una app vuelve a estar delante de la persona, abrirse con su proceso cerrado o volver de segundo plano, y a decir qué hace el contenedor nativo de UICascaron en cada uno y qué se pierde si el sistema cierra el proceso.

**Qué se necesita.** [T-N13.2.1](#t-n13-2-1) (los objetos de toda la app) y [T-N13.2.3](#t-n13-2-3) (el arranque elige la pantalla).

Un teléfono no deja que todas las apps corran todo el tiempo. Cuando la persona cambia de app o apaga la pantalla, la app pasa a **segundo plano**: sigue en memoria, pero no se ve. Si después vuelve, la app retoma donde estaba. Pero el sistema puede cerrar el proceso de una app en segundo plano para liberar memoria, y entonces la próxima vez se abre desde cero. UICascaron trata los dos casos de forma distinta: abrir desde cero es el único momento en que se activa una versión nueva del contenido; volver de segundo plano revisa la red, la sesión y el outbox, pero no cambia lo que se está mostrando. Esta sección lee el código que separa los dos casos y deja una tabla con lo que pasa en cada uno; esa tabla es la que [U-N13.5](#u-n13-5) usa para explicar cuándo llega una versión nueva.

#### 2. Definición

**¿Qué hace la app cuando la persona vuelve a ella después de haberla dejado en segundo plano?**

**Respuesta: el contenedor nativo escucha el aviso de que la ventana volvió (`Resumed`) y, sin cambiar de pantalla, revisa la sesión, la red, el canal de actualizaciones y el outbox.**

Resuelve que al volver la app esté al día sin hacer esperar. MAUI avisa los cambios de estado con eventos de la ventana: `Stopped` «is raised when the window is no longer visible», y `Resumed` «is raised when an app resumes after being stopped. This event won't be raised the first time your app launches, and can only be raised if the `Stopped` event has previously been raised» (Microsoft Learn, *App lifecycle - .NET MAUI*, «Cross-platform lifecycle events»). UICascaron se suscribe a los dos en `App.CreateWindow` (`Demo/src/UICascaron.Shell/App.cs` en `e63fe48`, L24-L34): al pasar a segundo plano anota la hora, y al volver hace cuatro cosas, en este orden: revisa si hay que pedir de nuevo la seguridad del teléfono, vuelve a evaluar la red, consulta el canal en segundo plano si hay un contenido activo y despierta el outbox. La app se bloquea «en frío y al volver de segundo plano después de 5 min» (`Developer-Guide.md` en `e63fe48`, L243-L244); el valor está fijo en el código, `BloqueoTrasSegundoPlano = TimeSpan.FromMinutes(5)` (`Demo/src/UICascaron.Core/Auth/Oidc.cs`, L249). **Qué no es:** el ciclo de un componente Razor del contenido (`OnInitialized`, `OnParametersSet`…), que pasa dentro del WebView cada vez que se dibuja una pantalla del contenido ([U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1)). Tampoco es un arranque: al volver no se elige pantalla ni se activa una versión nueva.

**¿Qué cambia entre abrir la app con su proceso cerrado y volver a ella?**

**Respuesta: abrir con el proceso cerrado, el arranque en frío, recorre todo el arranque desde la pantalla de arranque y es el único momento en que se activa una versión nueva del contenido; volver sólo dispara las revisiones de `Resumed`.**

Resuelve dónde puede cambiar la versión del contenido sin romper lo que la persona está viendo. La guía del framework define el **arranque en frío** como «la app se abre con su proceso cerrado» (`Developer-Guide.md` en `e63fe48`, L174), y la regla es que lo nuevo «se activa en el próximo arranque en frío […], antes de mostrar» (L173-L174). El código lo dice en el arranque: «Una sola vez por proceso: no hay activación en caliente» (`ArranquePage.xaml.cs` en `e63fe48`, L82), y la clase de la aplicación «Arranca siempre por su pantalla XAML de arranque» (`App.cs`, L12-L13). **Qué no es:** volver de segundo plano. Microsoft lo marca con la frase ya citada: `Resumed` no se dispara la primera vez que la app se abre.

Microsoft describe cuatro estados, «*not running*, *running*, *deactivated*, and *stopped*», y las cinco transiciones en las que MAUI avisa con un evento (*App lifecycle - .NET MAUI*, primer párrafo y tabla «Cross-platform lifecycle events»). Dibujadas, con lo que hace UICascaron en cada paso:

```mermaid
stateDiagram-v2
    [*] --> NotRunning
    NotRunning --> Running: Created, Activated (arranque en frío, con ArranquePage)
    Running --> Deactivated: Deactivated
    Deactivated --> Stopped: Stopped (UICascaron anota la hora)
    Stopped --> Running: Resumed (las cuatro revisiones, sin cambiar de pantalla)
    Stopped --> NotRunning: Destroying (el sistema cerró el proceso)
```

Los únicos dos eventos que escucha UICascaron son `Stopped` y `Resumed`; volver a `NotRunning` y salir de ahí es otro arranque en frío.

**¿Qué se pierde si el sistema cierra el proceso mientras la app está en segundo plano?**

**Respuesta: todo lo que estaba sólo en la memoria del proceso; lo que el contenedor nativo guardó en su base queda, y la próxima apertura es un arranque en frío.**

Resuelve por qué el hallazgo se guarda en la base y no en una variable. Microsoft avisa, para `Stopped`: «There's no guarantee that an app will resume from this state, because it may be terminated by the operating system», y en ese caso el evento siguiente es `Destroying` y la app queda «not running» (*App lifecycle - .NET MAUI*). En UICascaron, lo que vive en memoria incluye los objetos de toda la app de [T-N13.2.1](#t-n13-2-1) y la credencial de acceso de la sesión: «El access token vive en memoria» (`Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` en `e63fe48`, L271-L272). Lo que está en la base, como los documentos guardados y el outbox, sobrevive: es lo que prometen las pantallas propias, «Tus datos y las encuestas sin enviar siguen guardados» ([T-N13.2.3](#t-n13-2-3)). **Qué no es:** desinstalar la app, que sí borra la base, ni una falla: el sistema puede cerrar cualquier proceso en segundo plano, y la app tiene que estar hecha para eso.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La persona de la cuadrilla deja la app, maneja y vuelve: si pasaron más de 5 minutos, el teléfono le pide de nuevo su seguridad; el hallazgo guardado no se perdió aunque el sistema haya cerrado el proceso | C2: al volver, la app revisa la red y despierta la cola; si hay señal, lo pendiente se envía ([U-N13.6](#u-n13-6)) |
| E2 | El alta guardada antes de pasar a segundo plano sigue en la base | C5: queda «pendiente de subir» hasta la próxima vuelta con red |
| E4 | En una demostración, abrir la app «de cero» es un arranque en frío; para repetirlo hay que cerrar el proceso, no sólo salir de la app | — |
| E1, E3, E6, E7 | No aplica: la bajada de tramos, la edición en QGIS, la oficina y el paso del problema a tareas no dependen de cómo se abre la app | — |

#### 4. Ejemplos concretos

Este tema no tiene ejemplo con id. Su ejemplo es leer la clase de la aplicación, compararla con los eventos de MAUI y ver un arranque en frío en el registro de una corrida.

**1. La clase de la aplicación** (`Demo/src/UICascaron.Shell/App.cs` en `e63fe48`, L15-L36; igual en `v0.1.3`):

```csharp
public sealed class App(IServiceProvider servicios) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var ventana = new Window(Navegacion(servicios.GetRequiredService<ArranquePage>()));

        // P2 — Volver desde segundo plano: consulta en segundo plano (el actualizador la omite si no pasaron 15
        // minutos desde la última exitosa) y una pasada del outbox. MAUI llama a Resumed sólo al volver, no al abrir.
        // Folio 038, P4 — Pasar a segundo plano anota la hora; volver después de X minutos bloquea la entrada local.
        ventana.Stopped += (_, _) => servicios.GetRequiredService<ISesionDelUsuario>().AlPasarASegundoPlano();

        ventana.Resumed += (_, _) =>
        {
            Bitacora.Log("app: reanudada");
            servicios.GetRequiredService<ISesionDelUsuario>().AlVolverAlFrente();
            servicios.GetRequiredService<IMonitorDeRed>().Reevaluar();   // borrador §6 — chequeo de salud al volver
            if (servicios.GetRequiredService<ContenidoActivo>().Version is not null)
                servicios.GetRequiredService<ConsultasDelCanal>().ConsultarEnSegundoPlano(DisparadorDeConsulta.Reanudacion);
            servicios.GetRequiredService<SincronizadorDelOutbox>().Despertar();
        };
        return ventana;
    }
```

Para leerlo: `git show e63fe48:Demo/src/UICascaron.Shell/App.cs | cat -n`. La clase recibe el contenedor de servicios en su constructor y pide de él cada objeto cuando lo necesita. Todos los que pide en `Resumed` son de toda la app ([T-N13.2.1](#t-n13-2-1)): por eso, al volver, son los mismos que había antes de irse. La consulta al canal no corre siempre: el comentario dice que el actualizador la omite «si no pasaron 15 minutos desde la última exitosa».

**2. Los eventos de MAUI y los de Android.** MAUI traduce los eventos de cada plataforma a los suyos; la tabla de Microsoft da, para Android (*App lifecycle - .NET MAUI*, para MAUI 8 a 10):

| Evento de MAUI | Evento de Android | Lo usa UICascaron |
| --- | --- | --- |
| `Created` | `OnPostCreate` | no |
| `Activated` | `OnResume` | no |
| `Deactivated` | `OnPause` | no |
| `Stopped` | `OnStop` | sí: anota la hora |
| `Resumed` | `OnRestart` | sí: las cuatro revisiones |
| `Destroying` | `OnDestroy` | no |

Ojo con los nombres: el `OnResume` de Android corresponde a `Activated` de MAUI, y el `Resumed` de MAUI, a `OnRestart` de Android.

**3. Un arranque en frío, en el registro.** En la corrida de EJ-N13.7 ([T-N13.5.3](#t-n13-5-3); plantilla 0.1.2, emulador Android 13 con WebView 109), cada arranque se provocó cerrando el proceso y abriendo la app de nuevo (`Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` §3):

```bash
adb shell am force-stop com.ejemplo.guiamovil
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"
```

`adb shell am force-stop` cierra el proceso de la app; la guía del framework da la misma forma de «Abrir en frío» y su equivalente a mano, «quitarla de las recientes» (`Developer-Guide.md` en `e63fe48`, L186-L188). En tu app el paquete se llama distinto: la de EJ-N13.1 es `com.uicascaron.guiamovil`. El registro de ese primer arranque sigue el orden que describe el comentario de `ArranquePage` (L12-L20: base, red y sesión, actualizador, pantalla), en este extracto (`SALIDA.md` §6.2):

```text
12-09 05:21:02.564 I/FC      ( 6652): t=2010ms arranque: pantalla visible
12-09 05:21:02.925 I/FC      ( 6652): t=2376ms db: creada /data/user/0/com.ejemplo.guiamovil/files/cascaron.db con esquema 1
12-09 05:21:02.959 I/FC      ( 6652): t=2410ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:21:03.427 I/FC      ( 6652): t=2878ms semilla: contenido 1.0.0+local, 0 definición(es)
12-09 05:21:15.635 I/FC      ( 6652): t=15085ms actualizador: activada la semilla 1.0.0+local
12-09 05:21:15.648 I/FC      ( 6652): t=15098ms arranque: ContenidoListo 1.0.0+local
```

Dos palabras del registro: la **semilla** es la versión del contenido que viaja dentro del instalador, firmada igual que las del canal, para que haya algo que mostrar sin red desde el primer arranque (`01-Actualizacion-Sin-Tienda.md` en `e63fe48`, L113; [T-N13.5.2](#t-n13-5-2)); «esquema 1» es el número de versión de la estructura de la base ([T-N13.2.3](#t-n13-2-3), punto 2). El número entre paréntesis, `6652`, es el del proceso. En el segundo arranque de la misma corrida es `6865` y en el tercero, `7107` (§6.4 y §6.5): un proceso nuevo cada vez, como corresponde a un arranque en frío. En el segundo, la versión nueva se bajó pero no se activó; se activó en el tercero, «desde staging» (§2, pasos 3 y 4). Eso es «bajar no es aplicar», que enseña [T-N13.5.1](#t-n13-5-1).

**4. Una vuelta de segundo plano, en el registro.** El código escribe `app: reanudada` al volver (L28). La app de EJ-N13.1 ([T-N13.1.2](#t-n13-1-2)), instalada en un emulador Android 13 sin contenido ni canal, se abrió, pasó a segundo plano con la tecla de inicio y volvió (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §8):

```bash
adb shell input keyevent KEYCODE_HOME
adb shell am start -n "$(adb shell cmd package resolve-activity --brief com.uicascaron.guiamovil | tail -1 | tr -d '\r')"
adb logcat -d -v time -s FC:I
```

El final del registro (el arranque y los chequeos de red anteriores están en esa `SALIDA.md`; las horas son las del emulador, en UTC):

```text
12-09 23:34:32.117 I/FC      ( 3713): t=36182ms red: salud falla (HttpRequestException: Connection failure)
12-09 23:34:44.047 I/FC      ( 3713): t=48112ms app: reanudada
12-09 23:34:44.921 I/FC      ( 3713): t=48986ms red: salud falla (HttpRequestException: Connection failure)
```

El proceso es el mismo antes y después, `3713`, y `am start` avisa que la tarea «has been brought to the front»: no es un arranque en frío, a diferencia del punto 3. Como esa app no tiene un contenido activo, no hay consulta al canal después de la vuelta. El bloqueo después de 5 minutos no se pudo ver: en la app de la plantilla, `AlVolverAlFrente` no hace nada si la app no usa cuenta, y esa corrida no la usó. Queda SIN VERIFICAR en esta guía.

#### 5. Preguntas guía

- ¿Qué hace la app, en orden, cuando la persona vuelve a ella después de diez minutos?
  - *Pista:* el primer bloque de la parte 2 y el punto 1 de la parte 4, las líneas dentro de `Resumed`.
- ¿Por qué una versión nueva del contenido no aparece al volver de segundo plano, aunque ya esté bajada?
  - *Pista:* el segundo bloque de la parte 2 y el segundo arranque descrito en el punto 3 de la parte 4.
- ¿Qué se pierde si el sistema cierra el proceso, y qué no?
  - *Pista:* el tercer bloque de la parte 2.
- Para una demostración, ¿cómo forzás un arranque en frío y cómo comprobás en el registro que lo fue?
  - *Pista:* el punto 3 de la parte 4: la orden y el número de proceso.
- Un compañero pone la lógica de «volver» en el `OnResume` de Android porque «es lo mismo que `Resumed`». ¿Lo es?
  - *Pista:* la tabla del punto 2 de la parte 4.
- ¿Cuándo no aplica? Dentro del contenido: lo que pasa cuando una pantalla Razor se dibuja o cambia es el ciclo de un componente, no el de la app.
  - *Pista:* el «Qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Activar la versión nueva del contenido al volver de segundo plano | Activarla sólo en el próximo arranque en frío, antes de mostrar |
| Guardar el hallazgo «después», en una variable, hasta que haya señal | Guardarlo en la base en el momento; la memoria se pierde si el sistema cierra el proceso |
| Probar «el arranque» saliendo de la app y volviendo | Cerrar el proceso (`am force-stop`) y abrirla; comprobar el número de proceso nuevo |
| Consultar el canal en cada vuelta | No repetir la consulta si la última exitosa fue hace menos de 15 minutos, como hace el actualizador |

La primera, la segunda y la cuarta fila salen del código y de la guía del framework citados; la tercera es criterio de esta guía, apoyada en la corrida de EJ-N13.7.

**Antipatrones.** Hacer esperar a la persona al volver mientras se consulta la red; suponer que `Resumed` corre al abrir la app; guardar en memoria algo que la persona no puede volver a cargar.

**Puntos clave.**
- Abrir con el proceso cerrado es un arranque en frío: recorre todo el arranque y es el único momento en que se activa una versión nueva.
- Volver de segundo plano dispara `Resumed`: sesión, red, canal y outbox, sin cambiar de pantalla.
- `Resumed` no corre la primera vez que la app se abre.
- El sistema puede cerrar el proceso en segundo plano: lo que importa vive en la base.

#### 7. Anexo

La tabla del ciclo de vida de tu app, con la pregunta que completa cada columna:

```markdown
| Momento | Evento (MAUI / Android) | ¿Qué hace el contenedor nativo? | ¿Cambia la pantalla? | ¿Puede activar una versión nueva? | ¿Qué queda guardado? |
| --- | --- | --- | --- | --- | --- |
| <abrir con el proceso cerrado / pasar a segundo plano / volver / el sistema cierra el proceso> | <Created, Stopped, Resumed, Destroying; y su par de Android> | <las llamadas, en orden, con su línea> | <sí sólo en el arranque> | <sí sólo en el arranque en frío> | <lo que está en la base> |
```

**Lista de verificación.**
- [ ] Están los cuatro momentos, cada uno con su evento de MAUI y su par de Android.
- [ ] Ninguna versión nueva se activa fuera del arranque en frío.
- [ ] Lo que la persona no puede volver a cargar está en la base y no sólo en memoria.
- [ ] La vuelta de segundo plano no hace esperar a la persona.
- [ ] Hay una forma documentada de provocar un arranque en frío para probarlo.

**Fuentes.**
- UICascaron, commit `e63fe48`, `Demo/src/UICascaron.Shell/App.cs` (L12-L13, L15-L36), `Demo/src/UICascaron.Shell/Pages/ArranquePage.xaml.cs` (L12-L20, L82), `Developer-Guide.md` (L173-L174, L186-L188, L243-L244), `Demo/src/UICascaron.Core/Auth/Oidc.cs` (L249), `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (L271-L272), `01-Actualizacion-Sin-Tienda.md` (L113); `App.cs` es igual en `v0.1.3`.
- EJ-N13.7, `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` §2, §3, §6.2, §6.4 y §6.5 (2026-12-09).
- Microsoft Learn, *App lifecycle - .NET MAUI*, https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/app-lifecycle?view=net-maui-10.0 (actualizada el 2026-10-13): «Cross-platform lifecycle events».

<a id="u-n13-3"></a>
## U-N13.3 El contenido: Blazor WebAssembly en un `HybridWebView`

Marca PPS: opcional

**Qué es.** La app de captura tiene dos partes ([U-N13.1](#u-n13-1)): el contenedor nativo, que se instala por la tienda ([U-N13.2](#u-n13-2)), y el contenido, las pantallas de negocio que llegan por la red. Esta unidad abre el contenido y responde dónde corre una pantalla y cómo llega a la vista. Una pantalla del contenido es un componente Razor, como los del panel de la guía 1, pero no corre en un servidor: corre dentro del navegador que trae el teléfono, sobre un .NET compilado a WebAssembly. Ese navegador está metido en la app con un control de .NET MAUI, `HybridWebView`. Y como el contenido se bajó a una carpeta del teléfono, no hay ningún servidor web que lo entregue: el contenedor nativo atrapa cada pedido del navegador y responde el archivo él mismo. En el caso, es la parte de la app que se puede cambiar sin reinstalar: la pantalla con la que la cuadrilla registra el hallazgo.

En esta unidad, «Blazor Hybrid» aparece sólo como contraste ([T-N13.3.1](#t-n13-3-1)): es otro modelo de Microsoft, que UICascaron no usa, porque su código no se puede bajar por la red.

**Para quién.** El practicante que va a construir o mantener las pantallas de la app de captura del escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», en el contexto C2, la rama «captura MAUI sin conexión». Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos); C1 es el método, tradicional (B) o con SDD (C), y en esta unidad no cambia nada: las dos variantes leen el mismo framework. También le sirve a quien revisa un cambio ajeno y tiene que decir si toca el contenido o el contenedor nativo.

**Qué deja.** Una explicación, con el código del framework a la vista, de dónde corre una pantalla del contenido, cómo llega al `HybridWebView` sin un servidor HTTP y por qué no es Blazor Hybrid, más el ejercicio 8 de la guía del framework en verde en tu máquina. Se comprueba con la identificación (las preguntas de la parte 5 de cada tema y las plantillas de la parte 7). El ejercicio 8 es práctica: no ejercita ningún punto de la definición de terminado del Plan de Trabajo de la PPS.

**Qué hay que saber antes.**
- [U-N13.1](#u-n13-1) (esta guía, «¿Por qué otro cliente?»): el contenedor nativo y el contenido, y por qué el panel no anda sin red.
- [U-N4.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-1) (guía 1, «Página Interactive Server»): qué es un componente Razor ([T-N4.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-2)) y qué es el circuito, que se corta cuando falta la red ([T-N4.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1)).
- [U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6) (guía 1, «Interop con JavaScript»): cómo el C# de un componente llama a una función de JavaScript ([T-N4.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-6-1)). El contenido usa ese mismo mecanismo para llegar al puente.
- [U-N1.10](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, «El arranque de una aplicación .NET»), para [T-N13.3.5](#t-n13-3-5): registrar y resolver en el contenedor de servicios. Conviene haber leído también [T-N13.2.1](#t-n13-2-1), que es el contraste.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (complemento de Entorno), sólo para correr el ejercicio 8 en un contenedor Docker.
- Leer un archivo HTML y saber qué es una dirección web (origen, ruta): se da por sabido; ninguna unidad lo enseña.

**Temas.** [T-N13.3.1 Tres modelos de hospedaje](#t-n13-3-1) · [T-N13.3.2 `HybridWebView`](#t-n13-3-2) · [T-N13.3.3 Servir sin servidor](#t-n13-3-3) · [T-N13.3.4 Componentes y publicación](#t-n13-3-4) · [T-N13.3.5 El arranque del contenido: `Program.cs`, rutas e inyección](#t-n13-3-5)

**Versiones y entorno de este capítulo.** UICascaron es el repositorio público `UICascaron-Framework/UICascaron`. Está en borrador: cada fragmento va citado con su revisión y se lee por su concepto, no como una interfaz estable. La lectura del código es del commit `e63fe48`; los números de línea de la app que genera la plantilla son de la etiqueta `v0.1.3` (commit `c7b7ff4`), y donde las dos difieren se avisa en el lugar. El lector instala la 0.5.3 (etiqueta `v0.5.3`, commit `48fd43b`; hasta la edición anterior, la 0.2.0, `252f9ca`), con la que corrió EJ-N13.3 (su `SALIDA.md` §14); qué corrió con cada versión está en «Versiones», al comienzo de la guía. Los ejemplos que corrieron con la 0.1.5, la 0.1.3 o la 0.1.2 quedan como corrieron, y lo que muestran queda SIN VERIFICAR con la 0.5.3. El contenido usa `Microsoft.AspNetCore.Components.WebAssembly` 10.0.11 y el contenedor nativo, `Microsoft.Maui.Controls` 10.0.20 (`Demo/Directory.Build.props` en `e63fe48`, L26 y L32); con la 0.1.5, el contenido usa 10.0.16 (`Demo/Directory.Build.props` en `v0.1.5`, L34), como `Ejemplos/07-Movil/Directory.Packages.props`. El ejercicio 8 corrió el 2026-12-09 en dos contenedores Docker: la compilación, con el SDK de .NET 10.0.400 en la imagen de compilación del framework, `fc-demo-build:f327f6144f9b`; el navegador, Chromium sin ventana manejado por Playwright (una biblioteca que abre un navegador desde un programa, recorre las pantallas y saca capturas), con `playwright-core` 1.62.1 y Node 24.18.1, en la imagen oficial `mcr.microsoft.com/playwright:v1.62.1-noble`. Las salidas de un teléfono que se citan son de un emulador Android 13 (API 33) con WebView 109, con la plantilla 0.1.2; la corrida de EJ-N13.7 se repitió con la 0.1.3 y con la 0.1.5 (su `SALIDA.md` §7 y §8), y con la 0.5.3 en un teléfono Android 13 (§9).

<a id="t-n13-3-1"></a>
### T-N13.3.1 Tres modelos de hospedaje

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N4.16 (E\*, guía 1: ver [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2))

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir dónde corre el C# de una pantalla en cada uno de los tres modelos de Blazor (en el servidor, en el navegador o dentro de la app nativa), y por qué UICascaron eligió el que corre en el navegador del teléfono.

**Qué se necesita.** El circuito de Blazor Server ([T-N4.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-1)) y la partición entre contenedor nativo y contenido ([T-N13.1.2](#t-n13-1-2)).

Un mismo componente Razor puede correr en tres lugares. En el panel de la guía 1 corre en el servidor, y el navegador sólo recibe los cambios de la pantalla por una conexión abierta: si la conexión se corta, la pantalla deja de responder. En la app de captura, el componente tiene que seguir andando sin red, así que tiene que correr en el teléfono. Microsoft ofrece dos formas de hacerlo: compilar los componentes junto con la app nativa (Blazor Hybrid) o bajarlos al navegador y correrlos sobre un .NET hecho de WebAssembly (Blazor WebAssembly). UICascaron usa la segunda, dentro del navegador que trae la app. La razón no es la velocidad, que es peor, sino que lo que corre en el navegador se puede reemplazar por la red sin pasar por la tienda. Esta sección deja una tabla para decidir el modelo y nombrar lo que se gana y lo que se pierde.

#### 2. Definición

**¿Dónde corre el C# de una pantalla de la app de captura cuando la cuadrilla toca un botón, si el teléfono no tiene señal?**

**Respuesta: en el teléfono, dentro del navegador que trae la app, sobre un .NET compilado a WebAssembly: es el modelo Blazor WebAssembly.**

Resuelve que la pantalla responda sin red: no hay un servidor del otro lado esperando cada clic. Microsoft lo describe así: los componentes Razor pueden correr «server-side in ASP.NET Core (*Blazor Server*) versus client-side in the browser on a WebAssembly-based .NET runtime (*Blazor WebAssembly*, *Blazor Wasm*)», y en este segundo modelo «Razor components, their dependencies, and the .NET runtime are downloaded to the browser» (`MS-HOST`, secciones de apertura y «Blazor WebAssembly»). **WebAssembly** es un formato de código que los navegadores ejecutan, además de JavaScript; el **runtime** de .NET es el programa que ejecuta el código .NET compilado, y en este modelo viaja al navegador junto con la app. **Qué no es:** Blazor Server, el modelo del panel. En Blazor Server los componentes corren en el servidor y el navegador se conecta por un circuito; ese modelo no anda sin conexión, como mostró [T-N13.1.1](#t-n13-1-1).

**¿Qué modelo de Microsoft corre los componentes Razor dentro del proceso de la app nativa, sin pasar por WebAssembly?**

**Respuesta: Blazor Hybrid: los componentes se compilan con la app y se dibujan en un control `BlazorWebView`.**

Resuelve el acceso completo al teléfono desde C#: «In a Blazor Hybrid app, Razor components run directly in the native app (not on WebAssembly) along with any other .NET code and render web UI based on HTML and CSS to an embedded Web View control through a local interop channel» (`MS-HOST`, «Blazor Hybrid»), y por eso esas apps «have full access to native platform capabilities through normal .NET APIs» (misma sección). El precio es que el código de las pantallas queda dentro del paquete de la app. La guía del framework lo dice en un recuadro: los componentes «se compilan dentro de la DLL de la app y corren en el proceso .NET nativo», y «Ese código no se puede bajar sin reinstalar» (`MFG` L207-L209). **Qué no es:** lo que usa UICascaron. El mismo recuadro sigue: «En este framework el contenido es **Blazor WebAssembly** servido por `HybridWebView`: corre dentro del motor del WebView y se reemplaza por el canal» (`MFG` L209-L210).

**¿Por qué el framework acepta un modelo más lento si podría correr las pantallas en el proceso nativo?**

**Respuesta: porque sólo lo que corre dentro del navegador de la app se puede reemplazar por la red sin pasar por la tienda.**

La guía del desarrollador del framework cita la regla de Google Play que prohíbe a una app actualizarse por otro camino que la tienda, con una excepción para el código que corre en un intérprete, «such as JavaScript in a webview or browser» (`DG` L130-L131), y saca la consecuencia: «Lo que se actualiza tiene que correr **dentro** de un WebView y tocar el teléfono **indirectamente**. Por eso las pantallas son Blazor WebAssembly sin AOT (código intermedio interpretado dentro del WebView) y todo acceso al dispositivo pasa por un puente del cascarón» (`DG` L134-L136). La cita de la página de Play está en [T-N13.1.3](#t-n13-1-3); su alcance para los archivos `.wasm` el propio framework lo deja sin verificar. **Qué no es:** una elección por rendimiento. `MS-HOST` dice que Blazor Hybrid corre «natively on the target platform, which offers the best possible speed», y que WebAssembly usa un runtime «which is slower than running directly on the platform» («Near native execution speed»). El conocimiento público del framework mide el costo: con Blazor WebAssembly, la demo «mide 6,9–7,3 s en régimen frente a un umbral de 5 s» para arrancar (`KUIC` L61-L62).

El Plan de Trabajo de la PPS deja abiertas dos vías para el móvil, «Blazor WebAssembly como PWA o Blazor Hybrid», y no elige. La guía 7 sigue a UICascaron, que eligió Blazor WebAssembly dentro de una app MAUI, y no una PWA, que es una página web instalable que corre en el navegador común del teléfono y no tiene contenedor nativo.

La pregunta siguiente es qué control de la app muestra ese navegador y cómo le habla el contenido al contenedor nativo ([T-N13.3.2](#t-n13-3-2)).

**En los conocimientos de UICascaron.** El conocimiento de Blazor WebAssembly del framework da la misma razón: «Lo que se actualiza sin tienda tiene que correr dentro de un WebView y tocar el teléfono indirectamente», y por eso las pantallas son Blazor WebAssembly sin AOT y todo acceso al teléfono pasa por el puente (`KBWA` en `v0.5.3`, §1, L42-L44).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El hallazgo se registra con un toque en una pantalla que corre en el teléfono, sin un servidor que responda cada clic | C2: es la rama «captura MAUI sin conexión»; con la otra rama, el panel en Blazor Server, el toque no responde sin red ([T-N13.1.1](#t-n13-1-1)) |
| E2 | El alta de un activo desde la app corre en el mismo modelo: la pantalla valida y guarda en el teléfono | C5: el dato queda «pendiente de subir» y la pantalla lo muestra sin consultar a nadie ([U-N13.6](#u-n13-6)) |
| E1 | Los tramos que la app baja se consultan desde una pantalla del contenido, sin servidor | — |
| E3, E4, E6, E7 | No aplica: la geometría en QGIS, la demostración desde cero, la revisión en la oficina y las tareas del equipo no dependen de dónde corre una pantalla del teléfono | — |

#### 4. Ejemplos concretos

**EJ-N4.16 (E\*, guía 1: ver [T-N4.8.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-2)).** De este ejemplo, esta sección usa sólo que la demo anterior del framework ya separaba los dos modelos en dos proyectos. Demuestra que el contenido es un proyecto Blazor WebAssembly y que el contenedor nativo es un proyecto MAUI que lo muestra en un `HybridWebView`. Precondiciones: ninguna; es lectura. Resultado: en el repositorio público `hdcm-dev/Lab-Documentos`, revisión `19fa5b9`, carpeta `Concepts/Framework-Concept/Demo/`, el contenido empieza con `<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">` (`src/FrameworkConcept.Content/FrameworkConcept.Content.csproj`, L1), y el contenedor nativo crea `new HybridWebView { HybridRoot = "hwv", DefaultFile = "index.html" }` (`src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml.cs`, L41). Dónde: `Ejemplos/01-Clean/EJ-N4.16-Razor-En-Contenedor-MAUI/SALIDA.md`, «Resultado» (2026-12-09).

**La misma partición en UICascaron, para leer en tu máquina.** El framework actual repite la forma. El contenido declara el SDK de Blazor WebAssembly (`Demo/src/UICascaron.Content/UICascaron.Content.csproj` en `e63fe48`, L1), y su comentario de cabecera dice qué es:

```xml
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">

  <!-- El contenido descargable (P1): páginas Razor compiladas a Blazor WebAssembly, empaquetadas, firmadas
       y servidas por el cascarón desde un HybridWebView. No tiene ninguna encuesta compilada: las dibuja
       desde la definición que recibe por el puente.
```

Lo podés ver así:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git show e63fe48:Demo/src/UICascaron.Content/UICascaron.Content.csproj | head -5
git grep -n 'BlazorWebView' e63fe48 -- Demo/src
```

La segunda búsqueda mira si el código de la demo usa `BlazorWebView` en algún lado. No imprime ninguna línea y sale con código 1, que en `git grep` quiere decir que no encontró nada: la demo no lo usa, ni en `e63fe48` ni en `v0.1.3` (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §9). El control que usa la demo es `HybridWebView` ([T-N13.3.2](#t-n13-3-2)).

**Los tres modelos, lado a lado.** Son cinco de las diez filas de la tabla de `MS-HOST`, «Which Blazor hosting model should I choose?», con los valores que publica Microsoft; otra fila, *Direct access to server and network resources* (WebAssembly: no), la usa [T-N13.3.4](#t-n13-3-4). La última columna es la elección de UICascaron, con su fuente:

| Característica (`MS-HOST`) | Blazor Server (el panel) | Blazor WebAssembly (el contenido) | Blazor Hybrid | Qué hace UICascaron |
| --- | --- | --- | --- | --- |
| *Run apps offline once downloaded* | No | Sí | Sí | Necesita esta fila: es la razón de la app ([T-N13.1.1](#t-n13-1-1)) |
| *Full access to native client capabilities* | No | No | Sí | Lo resuelve el puente: el contenido pide y el contenedor nativo hace ([U-N13.4](#u-n13-4)) |
| *Near native execution speed* | Sí | Sí, sólo con AOT | Sí | Sin AOT (`DG` L135): paga el arranque más lento (`KUIC` L61-L62) |
| *Complete .NET API compatibility* | Sí | No | Sí | El contenido usa un subconjunto de .NET; lo que falta lo pide por el puente |
| *Web-based deployment* | Sí | Sí | No | Lo reemplaza por su propio canal firmado ([U-N13.5](#u-n13-5)) |

La tabla de Microsoft no tiene una fila para «actualizar sin tienda»: esa es la consecuencia que saca `DG` L134-L136, y es la que decide.

#### 5. Preguntas guía

- Un compañero propone pasar las pantallas a Blazor Hybrid «para que anden más rápido». ¿Qué se gana y qué se pierde?
  - *Pista:* el segundo y el tercer bloque de la parte 2, y las filas de velocidad y de despliegue de la tabla de la parte 4.
- ¿Por qué una pantalla del panel de la guía 1 no anda en el camino, si el componente Razor es el mismo?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2.
- Si una pantalla necesita la cámara, ¿la puede usar directamente desde el C# del contenido?
  - *Pista:* la fila *Full access to native client capabilities* de la tabla de la parte 4 y la cita de `DG` en el tercer bloque.
- El Plan de Trabajo deja abiertas dos vías. ¿Por qué la guía 7 no usa ninguna de las dos tal como están escritas?
  - *Pista:* el párrafo que sigue al tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando la app no necesita cambiar sus pantallas sin pasar por la tienda: entonces Blazor Hybrid da más velocidad y acceso directo al teléfono, y la decisión de esta sección no rige.
  - *Pista:* el «Qué no es» del tercer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El contenido es Blazor Hybrid porque corre en una app MAUI» | «El contenido es Blazor WebAssembly servido en un `HybridWebView`; Blazor Hybrid usa `BlazorWebView` y compila las pantallas dentro de la app» |
| «Elegimos WebAssembly porque es más rápido» | «Elegimos WebAssembly porque se reemplaza por el canal; es más lento, y el framework lo midió (`KUIC` L61-L62)» |
| Una tabla de modelos sin fuente, con columnas inventadas | La tabla de `MS-HOST`, con la fila que decide marcada y su consecuencia citada |
| «Sin red el contenido no puede hacer nada» | «Sin red el contenido corre; lo que necesita servidor espera en la cola del contenedor nativo» ([U-N13.6](#u-n13-6)) |

La primera y la segunda fila salen de `MFG` L207-L210 y de `MS-HOST`; la tercera y la cuarta son criterio de esta guía.

**Antipatrones.** Llamar «Blazor Hybrid» al contenido porque la app es híbrida (la palabra «híbrida» habla de la app, no del modelo de Blazor); elegir el modelo por la velocidad sin mirar cómo se actualiza; prometer en el contenido una función del teléfono que sólo Blazor Hybrid tendría sin puente.

**Puntos clave.**
- Blazor tiene tres modelos: en el servidor (el panel), en el navegador sobre WebAssembly (el contenido) y dentro de la app nativa (Blazor Hybrid).
- UICascaron corre el contenido en el navegador de la app porque sólo eso se reemplaza por la red sin tienda.
- El precio es la velocidad de arranque y el acceso al teléfono, que pasa por el puente.
- Blazor Hybrid es el contraste: compila las pantallas en la app y no se baja.

#### 7. Anexo

La ficha de decisión del modelo de hospedaje, que es el artefacto de esta sección. Se llena una vez por app, antes de escribir la primera pantalla:

```markdown
| Campo | Valor |
| --- | --- |
| App | <nombre y para qué escenario> |
| ¿Tiene que andar sin red? | <sí / no; si sí, Blazor Server queda afuera> |
| ¿Tiene que cambiar pantallas sin pasar por la tienda? | <sí / no; si sí, el código de las pantallas tiene que correr en el WebView> |
| ¿Qué capacidades del teléfono usa? | <cámara, ubicación…; cada una irá por el puente (U-N13.4)> |
| Presupuesto de arranque | <segundos; comparar con lo medido por el framework> |
| Modelo elegido | <Blazor Server / Blazor WebAssembly en HybridWebView / Blazor Hybrid> |
| Qué se pierde | <la fila de MS-HOST que queda en «No» y cómo se compensa> |
| Comprobación en el código | <la línea del .csproj con el Sdk, y lo que dio la búsqueda de BlazorWebView, con la revisión> |
```

**Lista de verificación.**
- [ ] La ficha contesta las dos preguntas que deciden: sin red y sin tienda.
- [ ] El modelo elegido se nombra con el control que usa (`HybridWebView` o `BlazorWebView`).
- [ ] Lo que se pierde está nombrado y tiene una compensación.
- [ ] La comprobación cita una línea de código con su revisión.

**Fuentes.** Consultadas el 2026-12-09.
- Microsoft Learn, *ASP.NET Core Blazor hosting models* (`MS-HOST`), https://learn.microsoft.com/en-us/aspnet/core/blazor/hosting-models?view=aspnetcore-10.0 (actualizada el 2026-12-02): apertura, «Blazor Server», «Blazor WebAssembly», «Blazor Hybrid», «Which Blazor hosting model should I choose?» y «Near native execution speed».
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron, commit `e63fe48`: `MAUI-Framework-Developer-Guide.md` (`MFG`, L207-L210), `Developer-Guide.md` (`DG`, L130-L131, L134-L136), `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (`KUIC`, L61-L62), `Demo/src/UICascaron.Content/UICascaron.Content.csproj` (L1-L5).
- EJ-N4.16: `Ejemplos/01-Clean/EJ-N4.16-Razor-En-Contenedor-MAUI/SALIDA.md`; Lab-Documentos (repositorio público `hdcm-dev/Lab-Documentos`), revisión `19fa5b9`.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KBWA` (§1, L42-L45).

<a id="t-n13-3-2"></a>
### T-N13.3.2 `HybridWebView`

Marca PPS: opcional · Escenarios: E5 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A reconocer el control de .NET MAUI que muestra el contenido, a seguir el camino de un pedido del contenido hasta el contenedor nativo, y a explicar por qué UICascaron no usa la carpeta de archivos que ese control trae por defecto.

**Qué se necesita.** El modelo Blazor WebAssembly ([T-N13.3.1](#t-n13-3-1)) y el llamado de C# a JavaScript ([T-N4.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-6-1)).

El contenido corre en un navegador, pero el teléfono no abre el navegador común: la app trae uno adentro, en una pantalla propia. En .NET MAUI ese navegador incrustado es un control, `HybridWebView`, que hace dos cosas: muestra una página web y deja que esa página le hable al código C# de la app. UICascaron crea uno solo, en la pantalla del contenido del contenedor nativo, y le registra un solo objeto al que el contenido puede llamar. Esta sección lee esas pocas líneas y arma el camino completo de un pedido: el C# del contenido llama a JavaScript, JavaScript cruza al contenedor nativo por el `HybridWebView`, y el contenedor nativo responde. Lo que viaja en ese pedido, el contrato del puente, es tema de [U-N13.4](#u-n13-4).

#### 2. Definición

**¿Qué control de una app .NET MAUI muestra una página web y además deja que esa página llame al código C# de la app?**

**Respuesta: `HybridWebView`, un control de .NET MAUI que hospeda HTML, JavaScript y CSS en una vista web y los comunica con C#.**

Resuelve que la app tenga pantallas hechas con tecnología web y, al mismo tiempo, acceso al teléfono por medio del código nativo. Microsoft lo define así: `HybridWebView` «enables hosting arbitrary HTML/JS/CSS content in a web view, and enables communication between the code in the web view (JavaScript) and the code that hosts the web view (C#/.NET)» (`MS-HWV`, apertura). Por debajo, en Android usa el componente del sistema: «Uses `android.webkit.WebView`, which is based on the Chromium browser engine. The specific version depends on the Android WebView system component installed on the device» (`MS-HWV`, «Browser engines»). Por eso el framework pide un WebView de versión 94 o mayor: «WebView ≥ 94» (`T02` L109; [T-N13.2.3](#t-n13-2-3)). **Qué no es:** `BlazorWebView`, el control de Blazor Hybrid ([T-N13.3.1](#t-n13-3-1)). `BlazorWebView` dibuja componentes Razor que corren en el proceso nativo; `HybridWebView` no sabe nada de Blazor: muestra la página que le den, y que esa página traiga Blazor WebAssembly es asunto de la página.

**¿Por qué camino le pide algo una pantalla del contenido al contenedor nativo?**

**Respuesta: el C# del contenido llama a una función de JavaScript, y esa función llama a `window.HybridWebView.InvokeDotNet`, que llega a un único objeto C# que el contenedor nativo registró con `SetInvokeJavaScriptTarget`.**

Resuelve que el contenido no toque nunca el teléfono por su cuenta: todo pedido cruza por una sola puerta, que el contenedor nativo controla. El contenedor nativo registra esa puerta al crear la vista, con `vista.SetInvokeJavaScriptTarget(puente);` y el comentario «un solo objeto, un solo método: Call(sobre)» (`Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` en `e63fe48`, L44). Del otro lado, el archivo de JavaScript del contenido explica el viaje: entrega el pedido con «`window.HybridWebView.InvokeDotNet('Call', [sobreComoTexto])`», «que viaja como POST /__hwvInvokeDotNet al mismo origen» (`Demo/src/UICascaron.Content/wwwroot/js/puente.js` en `e63fe48`, L3-L6). Microsoft pide incluir para eso la biblioteca del control: «Invoking the `window.HybridWebView.InvokeDotNet` JavaScript function requires your app to include the *HybridWebView.js* JavaScript library» (`MS-HWV`, «Invoke C# from JavaScript»). En .NET MAUI 10 no es un archivo que escribe la app: la página lo pide con la etiqueta `<script src="_framework/hybridwebview.js"></script>`, y lo sirve el propio control (`MS-HWV`, «Create a .NET MAUI HybridWebView app», el `index.html` de .NET 10). **Qué no es:** el interop de Blazor con JavaScript de la guía 1. Ese interop ([T-N4.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-6-1)) es sólo el primer tramo: el C# del contenido llama a `puente.llamar` con `IJSRuntime` (`Demo/src/UICascaron.Content/Bridge/BridgeClient.cs` en `e63fe48`, L21 y L38). El segundo tramo, de JavaScript al contenedor nativo, lo da `HybridWebView`, y no existe en un navegador común.

**¿Por qué el contenedor nativo no usa la carpeta de archivos que `HybridWebView` sirve por defecto?**

**Respuesta: porque esa carpeta está dentro del paquete instalado, y el contenido que llega por la red se guarda en otro lugar del teléfono.**

`HybridWebView` tiene una propiedad, `HybridRoot`, que según Microsoft es «the path within the app's raw asset resources that contain the web app's contents. The default value is *wwwroot*, which maps to *Resources/Raw/wwwroot*» (`MS-HWV`, propiedades). Esos archivos viajan dentro del APK, el paquete que instala la tienda. El contenido bajado está en una carpeta de datos de la app, y el framework lo dice en su documento del puente: se usa «`HybridWebView` con `WebResourceRequested` (no `HybridRoot`, que sólo ve el APK)» (`T02` L108-L109). **Qué no es:** que `HybridRoot` no se use. Se usa para una página de reserva: «HybridRoot apunta a una página de reserva del APK («hwv»): nunca se usa para el contenido descargado» (`ContenidoPage.xaml.cs` L38). Cómo llegan entonces los archivos bajados es la sección siguiente ([T-N13.3.3](#t-n13-3-3)).

El camino de un pedido, con los dos tramos:

```mermaid
flowchart LR
  P["Pantalla Razor<br/>(C# en WebAssembly)"] -->|"IJSRuntime<br/>puente.llamar"| J["puente.js<br/>(JavaScript)"]
  J -->|"window.HybridWebView.InvokeDotNet('Call', …)<br/>POST /__hwvInvokeDotNet"| H["HybridWebView<br/>(.NET MAUI)"]
  H -->|"SetInvokeJavaScriptTarget"| C["PuenteDelCascaron.Call<br/>(contenedor nativo)"]
  C -->|"sobre de respuesta"| J
```

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework lo fija igual: un solo `HybridWebView`, «creado en código con la versión que decidió el arranque» (`KMAUI` en `v0.5.3`, §3, L80).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El toque que crea el hallazgo es un pedido que cruza por el `HybridWebView` al contenedor nativo, que guarda en la base local | C2: es la única puerta entre la pantalla y el teléfono; sin ella, la pantalla no podría guardar ([U-N13.4](#u-n13-4)) |
| E2 | El alta de un activo cruza por la misma puerta | C5: el contenedor nativo decide si el alta se encola o se rechaza ([U-N13.6](#u-n13-6)) |
| E1, E3, E4, E6, E7 | No aplica: bajar tramos, editar geometría en QGIS, la demostración desde cero, la revisión en la oficina y las tareas del equipo no cambian el control que muestra el contenido | — |

#### 4. Ejemplos concretos

Esta sección no tiene ejemplo propio (Ejemplos: ninguno). Lee como fuente el lugar donde el contenedor nativo crea la vista, y el ejemplo que la muestra andando es EJ-N13.4, en [T-N13.3.3](#t-n13-3-3).

**1. Donde nace la vista** (`Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` en `e63fe48`, L37-L46):

```csharp
        // C-1 de E01 — un único HybridWebView; el contenido lo sirve WebResourceRequested desde content/versions/vN.
        // HybridRoot apunta a una página de reserva del APK («hwv»): nunca se usa para el contenido descargado.
        servidor.Raiz = contenido.Directorio;
        servidor.CargaIniciada += AlIniciarLaCarga;
        var vista = new HybridWebView { HybridRoot = "hwv", DefaultFile = "index.html" };
        _vista = vista;
        vista.WebResourceRequested += servidor.AlPedirRecurso;
        vista.SetInvokeJavaScriptTarget(puente);   // P3 — un solo objeto, un solo método: Call(sobre)
        emisor.Conectar(vista);
        Contenedor.Children.Add(vista);
```

Línea por línea:
- L39: el servidor de contenido apunta a la carpeta de la versión activa ([T-N13.3.3](#t-n13-3-3)).
- L41: se crea **un** `HybridWebView`. `DefaultFile = "index.html"` es el archivo que se pide primero.
- L43: cada pedido de archivo de la vista pasa por `servidor.AlPedirRecurso`.
- L44: el único objeto que el contenido puede llamar es `puente`, de la clase `PuenteDelCascaron`. Su comentario de cabecera lo dice: «El ÚNICO objeto que el contenido puede invocar […] Tiene un solo método, `Call`» (`Demo/src/UICascaron.Shell/Bridge/PuenteDelCascaron.cs` en `e63fe48`, L4-L5).
- L45: el emisor de eventos queda conectado a la vista, para avisarle al contenido cosas como «se fue la red» ([U-N13.6](#u-n13-6)).
- L46: la vista se agrega a la pantalla.

En `v0.1.3` estas diez líneas no cambian; cambia sólo la L35, el título de la pantalla, que pasa a mostrar el nombre de la app.

**2. El script del transporte, en la página del contenido** (`Demo/src/UICascaron.Content/wwwroot/index.html` en `e63fe48`, L14-L18):

```html
    <!-- C-2 de E01 — <base href="/"> y la etiqueta de _framework/hybridwebview.js. Ese archivo NO viene en
         el paquete: lo sirve el HybridWebView del cascarón (es el transporte del puente, P3). -->
    <base href="/" />
    <link rel="stylesheet" href="css/app.css" />
    <script src="_framework/hybridwebview.js"></script>
```

La página pide un archivo que no trae: lo pone el `HybridWebView`. Si la misma página se abre en un navegador común, ese script no existe y `window.HybridWebView` tampoco. El contenido lo detecta (`puente.js` L21-L22: `hayPuente()` mira si existe `window.HybridWebView.InvokeDotNet`) y lo dice en pantalla. Eso está corrido: en el ejercicio 8, la comprobación «Sin puente: el contenido lo dice» pasó, y la captura `capturas/09-sin-puente.png` muestra el contenido «abierto en un navegador común, sin window.HybridWebView» (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §7, y `capturas/09-sin-puente.txt`, revisión `v0.1.3`; ver [T-N13.3.4](#t-n13-3-4)).

Para leer los tres archivos en tu máquina, desde la carpeta del repositorio clonado:

```bash
git show e63fe48:Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs | sed -n '37,46p'
git show e63fe48:Demo/src/UICascaron.Content/wwwroot/index.html | cat -n
git show e63fe48:Demo/src/UICascaron.Content/wwwroot/js/puente.js | sed -n '1,25p'
```

**3. Lo que cambia en la app de la plantilla.** En la app que genera `dotnet new uicascaron-app` con la 0.1.3, el JavaScript del puente no está en tu proyecto: viene en el paquete `UICascaron.Content.Kit`, y la página lo pide como `_content/UICascaron.Content.Kit/js/puente.js` (`git diff e63fe48 v0.1.3 -- Demo/src/UICascaron.Content/wwwroot/index.html`). El camino del pedido es el mismo. Con la 0.1.5, la página enlaza además los tokens de estilo del paquete antes de la hoja de la app: en la app de EJ-N13.1, la L17 enlaza `_content/UICascaron.Content.Kit/css/tokens.css` y la L18, `css/app.css` (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`, §10.2, paso 8); con la 0.5.0 pasan a la L21 y la L22 (§12.2).

Desde la 0.5.0, esos tokens son el estilo por defecto del framework (ADR-0003, con la marca #1D5E84): viene con la versión y no pide nada. Hasta la 0.2.0 eran otros colores, con el principal en #7B3A7A. Un producto que quiere otro estilo no toca el framework: escribe un `tokens.json` parcial, con los nombres del contrato y sólo lo que cambia, y lo nombra en la propiedad `UICascaronEstilo`, en el contenido y en el contenedor nativo. Al compilar se generan `css/estilo.css`, que el `index.html` enlaza después de la hoja del paquete, y un `Tokens.xaml`. La compilación falla con `UIC0001` si el archivo no se puede leer o usa un nombre fuera del contrato, y con `UIC0002` si un par de contraste no llega a su piso (con `UICascaronEstiloSoloAviso=true` queda como advertencia). Necesita `python3`, y `css/estilo.css` conviene versionarlo, porque el que crea la primera compilación no entra en los recursos de esa misma compilación (`Demo/estilo/Guia-De-Estilo.md` en `v0.5.3`, §7, L363-L413). Lo comprueba la compuerta de EJ-N13.10, que corrió en verde con la 0.5.2: «reemplazo: el alternativo cambió --primario a #2E6B3F; el sin contraste falló con UIC0002» (`Ejemplos/07-Movil/EJ-N13.10-Compuerta/SALIDA.md`, §14.2 y §14.6).

#### 5. Preguntas guía

- Si el contenido necesita el estado de la red, ¿qué líneas de código cruza el pedido, en orden?
  - *Pista:* el diagrama de la parte 2 y el punto 1 de la parte 4 (L44).
- ¿Por qué el contenido no puede llamar a cualquier método del contenedor nativo?
  - *Pista:* el segundo bloque de la parte 2 y el comentario de `PuenteDelCascaron.cs` citado en el punto 1 de la parte 4.
- Abrís `index.html` del contenido en tu navegador y la pantalla dice que no hay puente. ¿Es una falla?
  - *Pista:* el punto 2 de la parte 4 y la captura `09-sin-puente.png`.
- ¿Qué habría que cambiar si el contenido viniera dentro del APK y no por la red?
  - *Pista:* el tercer bloque de la parte 2 (`HybridRoot`).
- ¿Cuándo no aplica? Cuando la app no tiene contenido web: una app MAUI hecha sólo con pantallas XAML no usa `HybridWebView` ni este camino.
  - *Pista:* el primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una pantalla del contenido que llama con `fetch` a un servicio de afuera | La pantalla pide por el puente y el contenedor nativo decide ([U-N13.4](#u-n13-4)) |
| Dos `HybridWebView` en la app, uno por pantalla | Uno solo, como en L41, con el ruteo dentro del contenido ([T-N13.3.5](#t-n13-3-5)) |
| Registrar con `SetInvokeJavaScriptTarget` un objeto con muchos métodos públicos | Un objeto con un solo método, `Call`, y las operaciones como filas de una tabla ([U-N13.4](#u-n13-4)) |
| «Es lo mismo que `BlazorWebView`» | «`HybridWebView` muestra una página cualquiera; Blazor corre adentro como WebAssembly» |

La segunda y la tercera fila salen de `ContenidoPage.xaml.cs` L37 y L44 y de `PuenteDelCascaron.cs` L4-L10; la primera, de la CSP de `index.html` L11-L12 ([T-N13.3.3](#t-n13-3-3)); la cuarta, de `MS-HWV` y `MS-HOST`.

**Antipatrones.** Escribir lógica que dependa de que la página esté en un navegador común (no tiene puente); copiar `hybridwebview.js` dentro del paquete del contenido (lo sirve el `HybridWebView`, `index.html` L14-L15); usar `HybridRoot` para el contenido bajado.

**Puntos clave.**
- `HybridWebView` muestra una página web cualquiera y la comunica con C#.
- El contenido llega al contenedor nativo en dos tramos: de C# a JavaScript con `IJSRuntime`, y de JavaScript al nativo con `window.HybridWebView.InvokeDotNet`.
- El contenedor nativo expone un solo objeto con un solo método, `Call`.
- `HybridRoot` sólo ve archivos del APK: el contenido bajado se sirve de otra forma.

#### 7. Anexo

La lectura de la pantalla del contenido, que es el artefacto de esta sección. Se completa sobre el `ContenidoPage.xaml.cs` de tu app:

```markdown
| Pregunta | Línea y revisión | Respuesta |
| --- | --- | --- |
| ¿Cuántos HybridWebView crea la app, y dónde? | <Lnn> | <uno, en …> |
| ¿Qué archivo pide primero? | <Lnn> | <DefaultFile> |
| ¿HybridRoot apunta al contenido bajado o a una reserva del APK? | <Lnn> | <…> |
| ¿Quién atiende los pedidos de archivos? | <Lnn> | <el manejador de WebResourceRequested; se completa en T-N13.3.3> |
| ¿Qué objeto puede llamar el contenido, y cuántos métodos tiene? | <Lnn> | <…> |
| ¿Cómo sabe el contenido que está fuera del teléfono? | <archivo y línea> | <…> |
```

**Lista de verificación.**
- [ ] La lectura nombra un solo `HybridWebView` y su línea.
- [ ] Distingue `HybridRoot` del lugar donde está el contenido bajado.
- [ ] Nombra los dos tramos del pedido con su archivo.
- [ ] No confunde `HybridWebView` con `BlazorWebView`.

**Fuentes.**
- Microsoft Learn, *HybridWebView - .NET MAUI* (`MS-HWV`), https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/hybridwebview?view=net-maui-10.0 (actualizada el 2026-07-16): apertura, propiedades, «Browser engines», «Create a .NET MAUI HybridWebView app» e «Invoke C# from JavaScript».
- UICascaron, commit `e63fe48`: `Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` (L37-L46), `Demo/src/UICascaron.Shell/Bridge/PuenteDelCascaron.cs` (L4-L10), `Demo/src/UICascaron.Content/wwwroot/index.html` (L11-L18), `Demo/src/UICascaron.Content/wwwroot/js/puente.js` (L3-L6, L21-L22), `Demo/src/UICascaron.Content/Bridge/BridgeClient.cs` (L21, L38), `02-Cascaron-Puente-Y-Capacidades.md` (`T02`, L108-L109); etiqueta `v0.1.3`, `index.html`.
- EJ-N13.3: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md` y `capturas/09-sin-puente.png`.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§3, L80).

<a id="t-n13-3-3"></a>
### T-N13.3.3 Servir sin servidor

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.4 (E); EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1): sólo el registro del primer arranque)

#### 1. Resumen ejecutivo

**Qué se aprende.** A explicar de dónde saca el `HybridWebView` los archivos de la versión activa del contenido sin que corra un servidor web en el teléfono, qué pedidos atiende el contenedor nativo y cuáles deja pasar, y a leer en el registro de un arranque real cómo se piden esos archivos.

**Qué se necesita.** El `HybridWebView` y su `HybridRoot` ([T-N13.3.2](#t-n13-3-2)). Saber qué es una dirección web: origen (esquema y servidor, como `https://ejemplo.org`) y ruta (`/css/app.css`).

Una página web pide archivos: el HTML, después las hojas de estilo, los scripts y, en Blazor WebAssembly, el runtime de .NET y cada ensamblado. En una computadora, esos pedidos los responde un servidor web. En el teléfono no hay ninguno, y levantar uno para la app sería un proceso más que cuidar. .NET MAUI 10 trae otra salida: el `HybridWebView` avisa cada vez que la página pide algo, y la app puede contestar con un archivo propio. UICascaron se apoya en eso: una clase del contenedor nativo, `ServidorDeContenido`, atrapa cada pedido y responde el archivo desde la carpeta de la versión activa. El nombre dice «servidor», pero no escucha en ningún puerto. Esta sección la lee y la ve andar en el registro de un emulador.

#### 2. Definición

**¿De dónde saca el navegador de la app los archivos de la versión del contenido que está activa, si en el teléfono no corre ningún servidor web?**

**Respuesta: el contenedor nativo atrapa cada pedido del `HybridWebView` con el evento `WebResourceRequested` y le responde el archivo que lee de la carpeta de la versión activa.**

Resuelve servir un contenido que cambia de carpeta en cada versión, sin red y sin un proceso extra. Microsoft lo documenta así: `HybridWebView` «can intercept and respond to web requests that originate from within the hosted web content. This enables scenarios such as modifying headers, redirecting requests, or supplying local responses», y para hacerlo hay que manejar el evento y, si se toma el pedido, «set `Handled` to `true` and provide a response via `SetResponse(statusCode, statusDescription, contentType, streamOrTaskOfStream)`» (`MS-HWV`, «Intercept web requests»). La clase del framework lo resume en su cabecera: «Sirve al HybridWebView los archivos de la versión activa del contenido, atrapando cada pedido con `WebResourceRequested` (.NET 10)» (`Demo/src/UICascaron.Shell/Hosting/ServidorDeContenido.cs` en `e63fe48`, L6-L7). **Qué no es:** un servidor local. No abre un puerto ni corre en otro hilo esperando conexiones: es un método que el `HybridWebView` llama, y si no toma el pedido, el `HybridWebView` sigue solo. Tampoco es `HybridRoot`, que sólo ve archivos del APK ([T-N13.3.2](#t-n13-3-2)).

**¿Qué pedidos de la página no responde el contenedor nativo, y por qué?**

**Respuesta: deja pasar los dos del transporte del puente, corta los que van a otro origen y no responde lo que no encuentra en la carpeta.**

Resuelve tres riesgos distintos. Primero, el transporte: `_framework/hybridwebview.js` y `POST /__hwvInvokeDotNet` «NO se atrapan: son el transporte del puente y los sirve el propio HybridWebView» (`ServidorDeContenido.cs` L10-L11); si el contenedor nativo los respondiera, rompería el puente ([T-N13.3.2](#t-n13-3-2)). Segundo, los otros orígenes, con dos barreras. La página los prohíbe con su política de seguridad, la **CSP** (*Content Security Policy*, una regla que el navegador hace cumplir): `default-src 'self'; script-src 'self' 'wasm-unsafe-eval'; connect-src 'self'; object-src 'none'` (`Demo/src/UICascaron.Content/wwwroot/index.html` en `e63fe48`, L11-L12). Y en Android, a un pedido que no va al origen local el código le responde un 403, «Origen no permitido», «además de la CSP del index.html» (L39-L47); ninguna corrida de esta guía mostró ese 403, ni cuál de las dos barreras corta primero un pedido que la CSP cubre, como una imagen de otro origen: SIN VERIFICAR. Tercero, la salida de la carpeta: una ruta con `../` no sale del directorio de la versión (L88-L89). **Qué no es:** un intermediario que modifica pedidos y los deja seguir. En Android eso no se puede: «Android does not directly allow "intercept-and-continue" for requests. The implementation is to rather notify you that a request is about to happen and you can either replace the whole request or do nothing and let the webview do it» (`MS-HWV`, «Implementation Restrictions»). El servidor de contenido hace exactamente eso: o reemplaza el pedido entero, o no hace nada.

**¿Por qué la página del contenido tiene una dirección `https://` en Android y otra distinta en iPhone, si nunca sale a internet?**

**Respuesta: porque cada sistema deja atrapar pedidos de esquemas distintos: Android atrapa `https` pero no esquemas propios, e iOS atrapa esquemas propios pero no `https`.**

Resuelve que el mismo paquete de contenido ande en las dos plataformas. La tabla de Microsoft lo dice por plataforma: Android, «Intercept HTTPS ✅», «Intercept Custom Schemes ❌»; iOS, al revés (`MS-HWV`, «Implementation Restrictions»), y en texto: «Android does not support custom schemes» e «iOS and Mac Catalyst do not allow interception of `http` and `https` requests». El framework fija un servidor que no existe en la red: «El host fijo del origen local: https://0.0.0.1/ en Android […]; app://0.0.0.1/ en iOS» (`ServidorDeContenido.cs` L16-L17), y explica que en iOS el chequeo de origen no cambia porque el servidor es el mismo, aunque allí sólo la CSP corta los pedidos a otro origen (L71-L78). **Qué no es:** una dirección a la que el teléfono se conecta. El código dice que en Android «MAUI atrapa los pedidos a https://0.0.0.1/ con shouldInterceptRequest» (L71); que ningún paquete salga a la red con esa dirección no lo midió ninguna corrida de esta guía: SIN VERIFICAR.

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework dice quién sirve cada cosa: «El contenido descargado lo sirve `WebResourceRequested` desde la carpeta de la versión», y `HybridRoot` apunta a una página de reserva del APK, «porque sólo ve archivos del paquete» (`KMAUI` en `v0.5.3`, §3, L81-L82).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla del hallazgo se carga en el camino, sin red: todos sus archivos salen de la carpeta de la versión activa | C2: la versión activa la eligió el actualizador al arrancar ([U-N13.5](#u-n13-5)); el servidor de contenido sólo la sirve |
| E2 | La pantalla de alta se carga igual, desde la misma carpeta | C5: si la versión activa es la semilla del APK, se sirve la semilla ([T-N13.5.2](#t-n13-5-2)) |
| E1, E3, E4, E6, E7 | No aplica: bajar tramos, editar geometría en QGIS, la demostración desde cero, la revisión en la oficina y las tareas del equipo no pasan por cómo se sirve el contenido en el teléfono | — |

#### 4. Ejemplos concretos

**EJ-N13.4 (E).** Demuestra cómo el contenedor nativo sirve la versión activa del contenido sin un servidor HTTP. Precondiciones: el repositorio del framework clonado; es lectura, no se compila nada. Resultado esperado: un manejador de `WebResourceRequested` que corta otros orígenes, deja pasar el transporte del puente, responde archivos de la carpeta activa y responde `index.html` para las rutas de página. Dónde: `Demo/src/UICascaron.Shell/Hosting/ServidorDeContenido.cs` y `Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` (L37-L43), en `e63fe48`, del repositorio público `UICascaron-Framework/UICascaron`; los dos archivos son iguales en `v0.1.3` salvo la L35 de `ContenidoPage.xaml.cs`, el título. Sin carpeta propia en los ejemplos de la guía.

Para leerlo en tu máquina, desde la carpeta del repositorio clonado:

```bash
git show e63fe48:Demo/src/UICascaron.Shell/Hosting/ServidorDeContenido.cs | cat -n
git diff e63fe48 v0.1.3 -- Demo/src/UICascaron.Shell/Hosting/ServidorDeContenido.cs
```

**1. El manejador** (`ServidorDeContenido.cs` en `e63fe48`, L34-L69):

```csharp
    public void AlPedirRecurso(object? sender, WebViewWebResourceRequestedEventArgs e)
    {
        var n = Interlocked.Increment(ref _contador);
        var uri = e.Uri;

        // P3 — Sólo el origen local. En Android, cualquier pedido a otro origen (navegación, script o fetch de afuera)
        // se corta acá, además de la CSP del index.html; en iOS no llega acá (nota del final).
        if (!string.Equals(uri.Host, HostLocal, StringComparison.OrdinalIgnoreCase))
        {
            e.Handled = true;
            e.SetResponse(403, "Forbidden", "text/plain", new MemoryStream(Encoding.UTF8.GetBytes("Origen no permitido")));
            Bitacora.Log($"servidor: bloqueado {e.Method} {uri}");
            return;
        }

        var ruta = Uri.UnescapeDataString(uri.AbsolutePath).TrimStart('/');
        if (ruta.Length == 0) ruta = "index.html";

        // C-2 — el transporte del puente no se toca.
        if (ruta.StartsWith("__hwv", StringComparison.Ordinal) || ruta == "_framework/hybridwebview.js")
            return;

        var archivo = Resolver(ruta);
        if (archivo is null)
        {
            if (n <= 60) Bitacora.Log($"servidor: req#{n} {e.Method} /{ruta} → sin manejar");
            return;
        }

        e.Handled = true;
        e.SetResponse(200, "OK", TipoMime(archivo), File.OpenRead(archivo));
        if (n <= 60) Bitacora.Log($"servidor: req#{n} {e.Method} /{ruta}");

        if (ruta == ArchivoDeInicioDeCarga && Interlocked.Exchange(ref _cargaAvisada, 1) == 0)
            CargaIniciada?.Invoke();
    }
```

Se lee en cuatro decisiones, en el orden del código:
1. **¿Es del origen local?** Si no, 403 y fin (L41-L47).
2. **¿Es el transporte del puente?** Si sí, `return` sin tocar `Handled`: el `HybridWebView` lo atiende solo (L52-L54).
3. **¿Está el archivo en la carpeta?** Si no, `return` y queda anotado «sin manejar» (L56-L61).
4. **Si está:** `Handled = true`, `SetResponse(200, …)` con el tipo del archivo y el archivo abierto (L63-L65). El tipo sale de la extensión: `.wasm` → `application/wasm`, `.js` → `text/javascript`, y así (L97-L110). Un **tipo MIME** es la etiqueta que le dice al navegador qué clase de archivo recibe.

La última línea avisa una sola vez que el contenido empezó a cargar, cuando se pide `_framework/dotnet.js` (L20, L67-L68). Esa señal la usa la vuelta atrás ([T-N13.5.3](#t-n13-5-3)).

**2. Las rutas de página** (L80-L95). Una dirección como `/formulario` no es un archivo: es una pantalla del contenido. El servidor responde `index.html`, y el ruteo de Blazor elige la pantalla ([T-N13.3.5](#t-n13-3-5)):

```csharp
        // Una ruta sin extensión es una página del enrutador de Blazor: se responde index.html y Blazor la resuelve.
        var indice = Path.Combine(Raiz, "index.html");
        return Path.HasExtension(ruta) || !File.Exists(indice) ? null : indice;
```

Si no hay versión activa, `Raiz` es nula o no existe, y no se responde nada (L83). Qué pantalla ve la persona en ese caso lo decide el arranque del contenedor nativo, antes de crear esta vista ([T-N13.2.3](#t-n13-2-3)).

**3. Lo mismo, andando en un teléfono: EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1)).** De esa corrida esta sección usa sólo el registro del primer arranque. Es otro caso: la app de la plantilla 0.1.2 en un emulador Android 13 (API 33) con WebView 109, el 2026-12-09, y el registro sale de `adb logcat`, la orden de las herramientas de Android que muestra en la computadora el registro del sistema del teléfono. Estas líneas son las del servidor de contenido (extracto, tal como están y en el orden en que aparecen; `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §6.2):

```text
12-09 05:21:23.940 I/FC      ( 6652): t=23391ms contenido: hybridwebview agregado (1.0.0+local)
12-09 05:21:37.723 I/FC      ( 6652): t=37174ms servidor: req#1 GET /index.html
12-09 05:21:38.101 I/FC      ( 6652): t=37552ms servidor: req#3 GET /css/app.css
12-09 05:21:38.117 I/FC      ( 6652): t=37568ms servidor: req#4 GET /_content/UICascaron.Content.Kit/js/puente.js
12-09 05:21:38.124 I/FC      ( 6652): t=37575ms servidor: req#5 GET /_framework/blazor.webassembly.js
12-09 05:21:38.156 I/FC      ( 6652): t=37607ms servidor: req#6 GET /_framework/dotnet.js
12-09 05:21:38.161 I/FC      ( 6652): t=37611ms contenido: carga iniciada (1.0.0+local)
12-09 05:21:38.176 I/FC      ( 6652): t=37627ms servidor: req#7 GET /favicon.ico → sin manejar
12-09 05:21:38.187 I/FC      ( 6652): t=37638ms servidor: req#10 GET /_framework/dotnet.native.wasm
12-09 05:21:38.231 I/FC      ( 6652): t=37682ms servidor: req#12 GET /_framework/System.Private.CoreLib.wasm
12-09 05:21:38.243 I/FC      ( 6652): t=37685ms servidor: req#13 GET /_framework/Microsoft.AspNetCore.Components.wasm
12-09 05:21:38.473 I/FC      ( 6652): t=37923ms servidor: req#47 GET /_framework/GuiaMovil.Content.wasm
12-09 05:21:40.670 I/FC      ( 6652): t=40121ms puente Listo(1.0.0+local)
```

Lo que se ve, cada cosa con su línea de código:
- el primer pedido es `index.html`, el `DefaultFile` de la vista ([T-N13.3.2](#t-n13-3-2));
- después de `dotnet.js` aparece «carga iniciada», la señal de L67-L68;
- `favicon.ico` no está en la carpeta y queda «sin manejar» (L59);
- los ensamblados de .NET llegan como archivos `.wasm`, incluido el de la app, `GuiaMovil.Content.wasm`: son los archivos que se publicaron ([T-N13.3.4](#t-n13-3-4));
- «puente Listo» es el aviso del contenido de que se dibujó ([U-N13.5](#u-n13-5)).

Falta el `req#2`. El código anota cada pedido con su número (L36), pero los dos del transporte vuelven antes de anotarse (L52-L54); que el `req#2` sea `_framework/hybridwebview.js` es una deducción del código, no algo que el registro muestre. En el tercer arranque de la misma corrida el que falta es el `req#3`, y el `req#2` es `css/app.css` (`SALIDA.md`, §6.5): el número que falta se corre de un arranque a otro, y eso cuadra con un pedido del transporte que va en paralelo con los demás. La ruta del puente, `_content/UICascaron.Content.Kit/js/puente.js`, es la de la app de la plantilla ([T-N13.3.2](#t-n13-3-2), parte 4, punto 3).

Para ver ese registro en tu emulador, con la app instalada como indica [T-N13.5.1](#t-n13-5-1), la orden de la corrida es (`SALIDA.md` de EJ-N13.7, §3):

```bash
adb logcat -d -v time | grep -E 'I/FC|FC-MARCA|AndroidRuntime'
```

**4. El contraste: el ejercicio 8 sí usa un servidor.** En el navegador de una computadora no hay `WebResourceRequested`. Por eso el ejercicio 8 levanta un servidor estático propio en `127.0.0.1`, uno por variante, que responde `_framework/hybridwebview.js` con un puente simulado (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §3). Y por eso ese ejercicio no prueba el servidor de contenido del teléfono ([T-N13.3.4](#t-n13-3-4)).

#### 5. Preguntas guía

- Una pantalla nueva del contenido carga una imagen desde una dirección de internet y en el teléfono no aparece. ¿Dónde se corta, y es una falla?
  - *Pista:* el segundo bloque de la parte 2 (la CSP y, en Android, el 403) y la decisión 1 del punto 1 de la parte 4.
- ¿Qué pasaría si el servidor de contenido respondiera también `_framework/hybridwebview.js`?
  - *Pista:* el segundo bloque de la parte 2 y la decisión 2 del punto 1 de la parte 4.
- La persona abre la app en la pantalla del formulario, `/formulario`. ¿Qué archivo responde el contenedor nativo, y quién elige la pantalla?
  - *Pista:* el punto 2 de la parte 4 y [T-N13.3.5](#t-n13-3-5).
- En el registro de un arranque aparece «sin manejar» para un archivo `.wasm`. ¿Qué buscás primero?
  - *Pista:* la decisión 3 del punto 1 de la parte 4 y la lista del punto 3.
- ¿Por qué el mismo paquete de contenido sirve en Android y en iPhone si las direcciones son distintas?
  - *Pista:* el tercer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando las páginas vienen dentro del APK y no cambian: entonces alcanza con `HybridRoot`, sin manejador.
  - *Pista:* el tercer bloque de la parte 2 de [T-N13.3.2](#t-n13-3-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Levantar un servidor HTTP con un puerto dentro de la app para servir el contenido | Atrapar los pedidos con `WebResourceRequested`, como `ServidorDeContenido` |
| Un manejador que pone `Handled = true` y después no llama a `SetResponse` | Si se toma el pedido, se responde enseguida; si no, `return` sin tocar `Handled` |
| Un manejador que responde cualquier ruta, incluso `../` | Un manejador que no sale de la carpeta de la versión (L88-L89) |
| Tocar el transporte del puente | Dejar pasar `hybridwebview.js` y `/__hwvInvokeDotNet` (L52-L54) |

La segunda fila sale de `MS-HWV`: «If you set `Handled = true`, you must supply a response immediately»; la primera es criterio de esta guía, apoyado en `T02` L107 («El cascarón no necesita un servidor HTTP local»); la tercera y la cuarta, del código citado.

**Antipatrones.** Trabajo lento dentro del manejador (Microsoft lo desaconseja: «Avoid long-running work in `WebResourceRequested`», `MS-HWV`); comprimir los archivos del contenido cuando el manejador los responde tal cual (`ServidorDeContenido.cs` L12; [T-N13.3.4](#t-n13-3-4)); depender de pedidos a otro origen desde el contenido.

**Puntos clave.**
- El contenedor nativo no levanta un servidor web: atrapa cada pedido con `WebResourceRequested` y responde el archivo.
- Deja pasar el transporte del puente, corta los otros orígenes y no sale de la carpeta de la versión.
- Una ruta sin extensión se responde con `index.html`, y la pantalla la elige Blazor.
- Android atrapa `https` y iOS un esquema propio: el origen local tiene el mismo servidor en los dos.

#### 7. Anexo

La tabla de pedidos del servidor de contenido, que es el artefacto de esta sección. Sirve para leer el manejador de tu app o para revisar el registro de un arranque. Completa la tabla de lectura de [T-N13.3.2](#t-n13-3-2), parte 7, fila «¿Quién atiende los pedidos de archivos?».

```markdown
| Pedido (ejemplo) | ¿Lo atiende el contenedor nativo? | Respuesta | Línea del manejador | ¿Aparece en el registro? |
| --- | --- | --- | --- | --- |
| /index.html | <sí / no> | <código y tipo MIME> | <Lnn> | <req#…> |
| /_framework/hybridwebview.js | <…> | <…> | <…> | <…> |
| POST /__hwvInvokeDotNet | <…> | <…> | <…> | <…> |
| /formulario | <…> | <…> | <…> | <…> |
| /favicon.ico (si no está) | <…> | <…> | <…> | <…> |
| https://otro-origen.example/x.js | <…> | <…> | <…> | <…> |
```

**Lista de verificación.**
- [ ] Cada fila cita la línea del manejador que la decide.
- [ ] Las filas del transporte dicen que el contenedor nativo no las toca.
- [ ] La fila de otro origen nombra las dos barreras: la CSP y, en Android, el 403 del código.
- [ ] Lo que la tabla dice del registro sale de un registro real, con su fecha; si no, va SIN VERIFICAR.

**Fuentes.**
- `MS-HWV`: «Intercept web requests» e «Implementation Restrictions».
- UICascaron, commit `e63fe48`: `Demo/src/UICascaron.Shell/Hosting/ServidorDeContenido.cs` (L6-L20, L34-L69, L71-L95, L97-L110), `Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` (L37-L43), `Demo/src/UICascaron.Content/wwwroot/index.html` (L11-L12), `T02` (L107).
- EJ-N13.7: `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §3, §6.2 y §6.5. EJ-N13.3: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §3.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§3, L81-L82).

<a id="t-n13-3-4"></a>
### T-N13.3.4 Componentes y publicación

Marca PPS: opcional · Escenarios: E5, E4 · Ejemplos: EJ-N13.3 (E\*: verde con `v0.1.3`, 97 comprobaciones; con `e63fe48`, 3 fallas del recorrido, 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué sale de publicar el contenido y por qué se publica sin compilación anticipada, a reconocer qué partes de Blazor usa el contenido y cuáles del panel no se pueden llevar, y a probar el contenido en un navegador, sin teléfono, con el ejercicio 8 del framework.

**Qué se necesita.** Componentes Razor ([T-N4.1.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-1-2)), el modelo Blazor WebAssembly ([T-N13.3.1](#t-n13-3-1)) y cómo se sirven los archivos en el teléfono ([T-N13.3.3](#t-n13-3-3)). Docker, para correr el ejercicio.

Publicar el contenido es correr `dotnet publish` sobre un proyecto de Blazor WebAssembly: sale una carpeta de archivos estáticos, con la página, el runtime de .NET y los ensamblados de la app. Esa carpeta es la que después se empaqueta, se firma y viaja por el canal ([U-N13.5](#u-n13-5)); el contenedor nativo no se vuelve a compilar. Las pantallas son componentes Razor como los del panel, con dos diferencias que importan: no hay circuito ni servidor del otro lado, y todo lo que en el panel era un servicio del servidor (la base, la cola) acá se pide por el puente. Como el contenido es una página web, se puede probar en un navegador sin teléfono, con un puente simulado: es el ejercicio 8, corrido para esta guía. La sección cierra con lo que esa prueba demuestra y lo que no.

#### 2. Definición

**¿Qué sale, como archivos, cuando se publica la parte de la app que cambia sin pasar por la tienda?**

**Respuesta: una carpeta `wwwroot` con archivos estáticos: `index.html`, los scripts de arranque, el runtime de .NET, los ensamblados de la app como archivos `.wasm` y las hojas de estilo.**

Resuelve que lo que viaja por el canal sea un conjunto de archivos que cualquier navegador sabe cargar, sin un servidor que ejecute código. Microsoft lo dice del modelo: «Assets are deployed as static files to a web server or service capable of serving static content to clients» (`MS-HOST`, «Blazor WebAssembly»). En el teléfono, ese «servicio» es el servidor de contenido ([T-N13.3.3](#t-n13-3-3)). El proyecto que se publica declara el SDK de Blazor WebAssembly (`UICascaron.Content.csproj` en `e63fe48`, L1), y su comentario da las dos órdenes de publicación de la demo, la versión de `versionado/contenido.json` y la v2 con `-p:ContenidoVersion=1.1.0` (L7-L9). Un **ensamblado** es el archivo que deja la compilación de un proyecto .NET; en Blazor WebAssembly cada uno viaja como un archivo `.wasm`, como muestra el registro de [T-N13.3.3](#t-n13-3-3), parte 4. **Qué no es:** el panel publicado. El panel (Blazor Server) se publica como una aplicación ASP.NET Core que tiene que estar corriendo: «An ASP.NET Core server is required to serve the app» (`MS-HOST`, «Blazor Server»). Tampoco es el APK: el contenedor nativo se publica aparte, por la tienda ([U-N13.2](#u-n13-2)).

**¿Por qué el contenido no se compila a código de WebAssembly antes de publicarlo, si así correría más rápido?**

**Respuesta: porque se publica sin AOT a propósito: el código queda como lenguaje intermedio que el runtime interpreta, que es lo que el framework considera permitido actualizar sin tienda.**

**AOT** e **IL** se definen en [T-N13.1.3](#t-n13-1-3): sin AOT, viaja el IL y el runtime lo interpreta. Microsoft explica la opción: «AOT compilation results in runtime performance improvements at the expense of a larger app size» (`MS-HOST`, «Blazor WebAssembly»). UICascaron la apaga en el proyecto con una razón escrita: «P1 — SIN AOT. Con AOT el código descargado deja de ser IL interpretado y cambia de clase ante las tiendas: habilitarlo es una decisión con su propia revisión, no una optimización» (`UICascaron.Content.csproj` L15-L18), y la guía del desarrollador lo repite: las pantallas son «Blazor WebAssembly sin AOT (código intermedio interpretado dentro del WebView)» (`DG` L135-L136). **Qué no es:** un olvido de configuración. En la corrida del ejercicio 8 el SDK avisa al publicar «Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload!», y la publicación termina igual (`SALIDA.md` de EJ-N13.3, §7, `v0.1.3`, paso 1). El aviso dice que al SDK de la imagen de compilación le falta el *workload* `wasm-tools` (un componente opcional del SDK), que hace la AOT y también el reenlace del runtime: «The same .NET WebAssembly build tools used for AOT compilation also relink the .NET WebAssembly runtime to trim unused runtime code» (`MS-HOST`, «Blazor WebAssembly»). Sin él, la publicación sale sin AOT y sin ese reenlace. La imagen del framework no lo trae, y el ejercicio no lo necesita: la publicación termina igual.

**¿Qué partes de Blazor usa una pantalla del contenido, y cuáles del panel no se pueden llevar?**

**Respuesta: usa los componentes Razor, el ruteo, la inyección de servicios y la publicación de WebAssembly; no puede llevar nada que necesite el servidor, como el `DbContext` o un servicio que lea la base.**

Resuelve qué se puede reusar de la guía 1. Lo que se escribe es lo mismo: «Regardless of the hosting model, the way you build Razor components *is the same*» (`MS-HOST`, apertura). Lo que cambia es lo que el componente puede tocar: «Razor components are restricted to the capabilities of the browser», y los componentes que corren en el cliente «don't have direct access to server and network resources» (`MS-HOST`, «Blazor WebAssembly» y «Direct access to server and network resources»). En UICascaron, además, la red del contenido «pasa por el puente, no por fetch» (`index.html` L8). **Qué no es:** el panel con otro nombre. El contenido no usa las directivas de modo de render del panel; `git grep -n 'rendermode' e63fe48 -- Demo/src/UICascaron.Content` no devuelve ninguna línea y sale con código 1, también con `-i` y en `v0.1.3`: ninguna pantalla de la demo declara un modo de render (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §9). Un componente del panel que inyecta un servicio del servidor no se puede llevar tal cual: ese servicio vive en el servidor, y el contenido no tiene acceso directo a él. Criterio de esta guía: se reusa el marcado y la validación, y se cambia el servicio por un pedido al puente ([U-N13.4](#u-n13-4)).

**En los conocimientos de UICascaron.** El conocimiento de Blazor WebAssembly del framework trae los ajustes del proyecto con su motivo; el primero es `Sdk="Microsoft.NET.Sdk.BlazorWebAssembly"` con `net10.0`, «Contenido descargable» (`KBWA` en `v0.5.3`, §2, L56-L60), y su §6 junta el estilo, las piezas del Kit y las reglas que cumple el contenido (L134-L138).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla del hallazgo es un componente Razor publicado como contenido; se prueba en el navegador antes de llegar a un teléfono | C2: la corrección de una pantalla viaja como una carpeta nueva por el canal, sin reinstalar ([U-N13.5](#u-n13-5)) |
| E4 | El ejercicio 8 corre en una máquina que sólo tiene Docker: compila y prueba el contenido desde cero, en dos contenedores | — |
| E2 | El alta de un activo se valida en la pantalla del contenido; la prueba en navegador comprueba que la cola registra «Por enviar: 1» con el puente simulado | C5: el dato encolado lleva la versión de la definición ([U-N13.6](#u-n13-6)) |
| E1, E3, E6, E7 | No aplica: bajar tramos, editar geometría en QGIS, la revisión en la oficina y las tareas del equipo no publican contenido | — |

#### 4. Ejemplos concretos

**EJ-N13.3 (E\*).** Demuestra que el contenido es una página web que corre en un navegador sin teléfono, publicada en dos versiones, y que se puede comprobar pantalla por pantalla con un puente simulado. Es el ejercicio 8 de la guía del framework, «El contenido en un navegador» (`DG` L401-L408). Precondiciones: Docker y el repositorio del framework clonado; nada más, porque el SDK de .NET corre en la imagen de compilación del framework y el navegador en la imagen oficial de Playwright. Resultado esperado: «219 comprobaciones OK, 0 fallas» en `v0.5.3` (108 en `v0.2.0` y 97 en `v0.1.3`). Dónde: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/` (`README.md`, `SALIDA.md` y `capturas/`), corrido el 2026-12-09 en `v0.1.3` (`c7b7ff4`) y en `e63fe48`, el 2026-12-18 en `v0.2.0` (`252f9ca`, `SALIDA.md` §10) y el 2026-12-19 en `v0.5.0` a `v0.5.3` (§11 a §14). Las capturas de `capturas/` son de la 0.5.3, de 412 × 915, salvo las diez de ingreso (21, 23, 25, 26, 26a a 26d, 29 y 30), que son de la 0.5.0: con la 0.5.2 y la 0.5.3 sólo cambian el pie y el tono de un botón, así que no se reemplazaron (§13 y §14); hasta la edición anterior eran de `v0.1.3`.

**1. Las órdenes del lector** (`README.md` y `SALIDA.md`, §3 y §10). Con la 0.5.3 el recorrido hace 219 comprobaciones, todas OK (§14): el puente que activa el contenido es el 2.3.0 y el incompatible, el 3.0.0, y se suman las de la cámara, las del menú ⋮ y las de la cabecera en pantallas de teléfono, a 360 y 412 px de ancho. Con la 0.2.0 hacía 108: suma la variante `sl` (1.2.0, que no avisa «Listo»), el puente que activa el contenido es el 2.0.0 y el incompatible pasa a ser el 3.0.0 (§10). Las salidas de la parte 3 son de la 0.1.3 y quedan como corrieron.

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git checkout -q v0.5.3
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

La guía del framework escribe la orden desde `Demo/` (`src/UICascaron.Content/Testing/probar-en-navegador.sh`, `DG` L404); el guion arma sus rutas solo, así que da igual desde dónde se lance. Sin `dotnet` en la máquina, la primera vez construye la imagen de compilación desde `Demo/contenedor/Dockerfile`, y tarda varios minutos. Si la máquina tiene `dotnet`, en `v0.1.3` el guion compila con ese SDK y no con la imagen. Las capturas quedan en `Demo/salida/contenido-navegador/capturas/`, y el guion sale con código 1 si alguna comprobación falla (`README.md`).

**2. Lo que hace el guion, en dos pasos.** Primero publica las dos versiones del contenido, en el contenedor de compilación (`SALIDA.md`, §3):

```bash
P=src/UICascaron.Content
dotnet build   $P -c Release --no-incremental
dotnet publish $P -c Release --no-build -o /trabajo/v1
dotnet build   $P -c Release --no-incremental -p:ContenidoVersion=1.1.0
dotnet publish $P -c Release --no-build -p:ContenidoVersion=1.1.0 -o /trabajo/v2
```

Después corre el recorrido en el contenedor de Playwright, con la carpeta publicada (`/trabajo/v1/wwwroot` y `/trabajo/v2/wwwroot`) y el puente simulado montados en sólo lectura. La orden completa del `docker run` está en `SALIDA.md`, §3. El recorrido levanta un servidor estático en `127.0.0.1` por versión, responde `_framework/hybridwebview.js` con `Testing/puente-simulado.js` y no publica ningún puerto.

**3. El resultado** (`SALIDA.md`, §2 y §7):

| Revisión | Compilación | Recorrido |
| --- | --- | --- |
| `v0.5.3` | 0 advertencias, 0 errores | 219 comprobaciones OK, 0 fallas |
| `v0.2.0` | 0 advertencias, 0 errores (v1, v2 y `sl`) | 108 comprobaciones OK, 0 fallas |
| `v0.1.3` | 0 advertencias, 0 errores (v1 y v2) | 97 comprobaciones OK, 0 fallas |
| `e63fe48` | 0 advertencias, 0 errores (v1 y v2) | 84 OK, 3 fallas |

Un tramo de la salida de `v0.1.3`, el de la primera pantalla (`SALIDA.md`, §7, paso 2):

```text
OK    v1: Inicio muestra contenido 1.0.0
OK    v1: Inicio muestra definición v1
OK    v1: Inicio muestra puente 1.4.0
OK    v1: sin tarjeta de novedades
OK    v1: avisó Listo(version) tras el primer render (1.0.0)
OK    el primer sobre es bridge.handshake (bridge.handshake, network.status, outbox.status)
OK    sobre JSON-RPC 2.0 con v=1.4.0 e id
OK    network.status presente → se muestra el estado de red
OK    sin violaciones de CSP (0)
OK    sin errores de consola ()
captura 01-inicio-v1.png
```

Y la última línea: `97 comprobaciones OK, 0 fallas`. En el tramo, un «sobre» es el texto de cada pedido del contenido al puente, escrito en JSON-RPC 2.0, un formato estándar de pedido y respuesta en JSON, y `bridge.handshake` es el saludo inicial, el primer pedido, en el que el contenido se entera de la versión del puente y de lo que el teléfono ofrece; los dos son tema de [T-N13.4.1](#t-n13-4-1) y [T-N13.4.2](#t-n13-4-2).

Las capturas que usa esta unidad, cada una con su `.txt` de tres líneas (qué muestra, cómo se obtuvo y qué se comprobó):

| Captura (`capturas/`, `v0.5.3`) | Qué muestra |
| --- | --- |
| `01-inicio-v1.png` | Inicio con el contenido 1.0.0: versiones de contenido, definición (v1), puente (2.3.0) y capacidades |
| `04-encuesta-registrada.png` | El formulario registrado y encolado, sin conexión: en la cabecera, el punto de la red y la cifra 1 de lo pendiente («Por enviar: 1» queda para el lector de pantalla), con el detalle abierto («Enviar ahora») y la banda «Sin conexión» sobre el formulario. Hasta la 0.2.0, «Por enviar: 1» se leía entero en el pie |
| `07-capacidades-faltantes.png` | Sin `network.status` ni `device.info`: el contenido no las llama y explica por qué |
| `08-puente-incompatible.png` | El contenedor simulado informa puente 3.0.0 y el contenido espera el 2.3.0: el contenido no muestra pantallas y no avisa «Listo» |
| `09-sin-puente.png` | El contenido en un navegador común, sin `window.HybridWebView` ([T-N13.3.2](#t-n13-3-2)) |
| `10-inicio-v2.png` | Inicio con el contenido 1.1.0: la tarjeta «Novedades de esta versión» |

Todas dicen en su `.txt`: «puente SIMULADO (Testing/puente-simulado.js) … NO es el cascarón ni el teléfono».

**4. Por qué la corrida verde es la de `v0.1.3`.** El código de esta guía se lee en `e63fe48`, pero en esa revisión el ejercicio 8 no pasa: el recorrido espera el puente 1.2.0 y el contrato ya está en 1.3.0, y una comprobación del ingreso con usuario y clave falla (`SALIDA.md`, §4):

```text
FALLA v1: Inicio muestra puente 1.2.0
FALLA sobre JSON-RPC 2.0 con v=1.2.0 e id
FALLA Login tradicional: sin desbloqueo activado no hay «Bloquear»
```

Las dos primeras son del recorrido y no del contenido: `Testing/recorrido.mjs` espera 1.2.0 (L115 y L123), y `Demo/src/UICascaron.Core/Contracts/Puente/ContratoDelPuente.cs` declara 1.3.0 (L18), los dos en `e63fe48`. En `v0.1.3` el recorrido espera 1.4.0 y las tres pasan. Por eso la corrida verde de esta parte es la de `v0.1.3`; las órdenes de arriba hacen `git checkout -q v0.5.3`, donde el recorrido y el contrato coinciden en el puente 2.3.0 (`SALIDA.md`, §14). Si comparás con la guía del framework: dice «76 de 76 comprobaciones» (`DG` L407) en las dos revisiones; el recorrido hace 87 en `e63fe48` y 97 en `v0.1.3` (las diez de más son de la pantalla «Actas»), y la de `v0.1.3` es la cuenta de esta parte; con `v0.5.3`, tu corrida hace 219 (§14).

**5. Qué no prueba.** El guion lo dice: no prueba el contenedor nativo real, el WebView de Android ni el transporte de `HybridWebView` (`README.md`, «Qué NO prueba»). El servidor estático del recorrido reemplaza al servidor de contenido del teléfono ([T-N13.3.3](#t-n13-3-3), parte 4, punto 4). Eso queda para la integración, [U-N13.8](#u-n13-8); en el teléfono, SIN VERIFICAR, y el uso del ejercicio 8 dentro de la compuerta del framework, para [T-N13.7.3](#t-n13-7-3).

#### 5. Preguntas guía

- ¿Qué carpeta se empaqueta y se firma cuando se publica una versión nueva del contenido, y qué no entra en ella?
  - *Pista:* el primer bloque de la parte 2 y el punto 2 de la parte 4 (`-o /trabajo/v1`).
- Un compañero activa `RunAOTCompilation` para que el contenido arranque más rápido. ¿Qué le pedís antes de aprobar el cambio?
  - *Pista:* el segundo bloque de la parte 2 (el comentario de L15-L18).
- ¿Qué pantalla del panel de la guía 1 podrías llevar al contenido, y qué tendrías que cambiarle?
  - *Pista:* el tercer bloque de la parte 2.
- Corriste el ejercicio 8 sobre `e63fe48` y salió con código 1. ¿El contenido está roto?
  - *Pista:* el punto 4 de la parte 4.
- ¿Qué parte del teléfono sigue sin probar aunque las 97 comprobaciones den OK?
  - *Pista:* el punto 5 de la parte 4.
- ¿Cuándo no aplica? Cuando lo que cambió es del contenedor nativo (un permiso, una capacidad nueva): eso no se publica como contenido y no lo prueba el navegador.
  - *Pista:* [T-N13.1.2](#t-n13-1-2) y el «Qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Publiqué el contenido» y en la carpeta hay un `.br` o un `.gz` por archivo | Archivos planos, como pide el proyecto con `CompressionEnabled` en `false` (`UICascaron.Content.csproj` L20-L22) |
| Una pantalla que se dio por buena porque «compila» | Una pantalla con su comprobación en el recorrido del navegador, en verde, con la revisión y la fecha |
| «En `e63fe48` el ejercicio falla, el contenido no anda» | «En `e63fe48` el recorrido espera otra versión del puente; en `v0.1.3` pasa entero» |
| AOT encendido para ganar velocidad | AOT apagado, con su motivo escrito, y el arranque medido |

La primera fila sale del proyecto y de `ServidorDeContenido.cs` L12 («los archivos se devuelven tal cual»); la tercera, de la corrida de EJ-N13.3; la segunda y la cuarta son criterio de esta guía.

**Antipatrones.** Copiar una pantalla del panel con sus servicios del servidor; publicar el contenido con una versión con sufijo de pre-release (el proyecto lo rechaza: `UICascaron.Content.csproj` L53-L54, y lo trata [U-N13.5](#u-n13-5)); tomar el verde del navegador como prueba del teléfono.

**Puntos clave.**
- Publicar el contenido deja una carpeta de archivos estáticos; es lo único que viaja por el canal.
- Se publica sin AOT a propósito: el código queda como IL interpretado.
- Los componentes Razor se escriben igual que en el panel, pero no tocan el servidor: piden al puente.
- El ejercicio 8 prueba el contenido en un navegador, con un puente simulado: 97 de 97 en `v0.1.3`, el 2026-12-09, 108 de 108 en `v0.2.0`, el 2026-12-18, y 219 de 219 en `v0.5.3`, el 2026-12-19.

#### 7. Anexo

La lista de publicación del contenido que se comenta en esta unidad son tres campos de la plantilla de la guía, `Plantilla-Publicacion-De-Contenido.md`, que se presenta entera en [T-N13.5.3](#t-n13-5-3). Aquí se comentan los campos que toca esta sección; los de firma, canal y vuelta atrás los completa [U-N13.5](#u-n13-5).

```markdown
| Campo | Pregunta que lo completa | Dónde se comprueba |
| --- | --- | --- |
| Versión | ¿Es mayor que la vigente y sin sufijo de pre-release? | <el valor de ContenidoVersion; el proyecto corta si lleva «-»> |
| Compilado sin AOT | ¿RunAOTCompilation sigue en false, y nadie lo cambió sin su revisión? | <la línea del .csproj, con la revisión> |
| Probado en navegador | ¿El recorrido del ejercicio 8 dio verde sobre esta versión? | <«N comprobaciones OK, 0 fallas», revisión y fecha de la corrida> |
```

**Lista de verificación.**
- [ ] La carpeta publicada es `wwwroot`, con archivos planos.
- [ ] `RunAOTCompilation` está en `false`, y si alguien lo cambió hay una revisión escrita.
- [ ] El recorrido en navegador está en verde, con su revisión y su fecha.
- [ ] Lo que el navegador no prueba (el WebView, el transporte) queda nombrado para la prueba en el teléfono.

**Fuentes.**
- `MS-HOST`: apertura, «Blazor Server», «Blazor WebAssembly» y «Direct access to server and network resources».
- UICascaron, commit `e63fe48`: `Demo/src/UICascaron.Content/UICascaron.Content.csproj` (L1, L7-L9, L15-L22, L53-L54), `Demo/src/UICascaron.Content/wwwroot/index.html` (L8), `DG` (L135-L136, L401-L408), `Demo/src/UICascaron.Content/Testing/recorrido.mjs` (L115, L123), `Demo/src/UICascaron.Core/Contracts/Puente/ContratoDelPuente.cs` (L18); etiqueta `v0.1.3` (`c7b7ff4`), `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh`.
- EJ-N13.3: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/README.md`, `SALIDA.md` (§2 a §4 y §7) y `capturas/`. Imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, con el digest que registra `SALIDA.md`, §1.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KBWA` (§2, L56-L60; §6, L134-L138).

<a id="t-n13-3-5"></a>
### T-N13.3.5 El arranque del contenido: `Program.cs`, rutas e inyección

Marca PPS: opcional · Escenarios: E5 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer el `Program.cs` del contenido y decir qué arranca primero dentro del `HybridWebView`, qué servicios registra y cuánto vive cada uno, y a seguir cómo una dirección llega a su pantalla y cómo una pantalla recibe sus servicios.

**Qué se necesita.** Registrar y resolver en el contenedor de servicios ([T-N1.10.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-3), [T-N1.10.5](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-5)) y los ciclos de vida ([T-N1.3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)). El `MauiProgram` del contenedor nativo ([T-N13.2.1](#t-n13-2-1)), como contraste.

Cuando el `HybridWebView` carga `index.html`, la página baja el runtime de .NET y le pasa el control al código de la app: el `Program.cs` del contenido. Ese archivo hace lo mismo que el `Program.cs` de la API de la guía 1 y que el `MauiProgram` del contenedor nativo: crea un constructor, registra servicios y arranca. Pero lo que arranca es distinto: no un servidor ni una ventana, sino un árbol de componentes que se dibuja dentro de un elemento de la página. Esta sección lee el archivo entero, que son 33 líneas, explica por qué sus servicios se registran con `AddScoped` y por qué en WebAssembly eso equivale a una instancia por arranque del contenido, y sigue el camino de una dirección como `/formulario` hasta la pantalla que la atiende.

#### 2. Definición

**¿Qué código del contenido corre primero dentro del navegador de la app, después de que la página bajó el runtime de .NET?**

**Respuesta: el `Program.cs` del contenido, que crea un `WebAssemblyHostBuilder`, monta el componente raíz `App` en el elemento `#app` de la página, registra los servicios y arranca con `Build().RunAsync()`.**

Resuelve dónde se arma el contenido antes de dibujar la primera pantalla. La página lo dispara con su último script, `_framework/blazor.webassembly.js` (`index.html` en `e63fe48`, L31), y Microsoft describe lo que hace ese script: «Downloading the .NET runtime, Razor components, and dependencies» y «Runtime initialization» (`MS-HOST`, «Blazor WebAssembly»). Después corre el `Program.cs`, que en el contenido de UICascaron se presenta así: «Punto de entrada del contenido. Corre dentro del HybridWebView del cascarón, como Blazor WebAssembly» (`Demo/src/UICascaron.Content/Program.cs` en `e63fe48`, L9). Microsoft muestra la misma forma para registrar servicios del lado del cliente: `var builder = WebAssemblyHostBuilder.CreateDefault(args);`, los registros en `builder.Services`, y `await builder.Build().RunAsync();` (`MS-BDI`, «Add client-side services»). **Qué no es:** `MauiProgram`, que arma el contenedor nativo en el proceso de la app ([T-N13.2.1](#t-n13-2-1)), ni el `WebApplication.CreateBuilder` de la API ([T-N1.10.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-1)). Este constructor no levanta un servidor ni una cadena de *middleware*, los pasos por los que pasa cada pedido HTTP en la API ([T-N1.10.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2)): monta componentes en una página. Son tres contenedores de servicios distintos, y el del contenido vive dentro del WebView.

**¿Cuántas instancias de un servicio del puente ven dos pantallas del contenido, y cuándo nace una nueva?**

**Respuesta: una sola, compartida por todas las pantallas: lo que el contenido registra con `AddScoped` vive como si fuera `AddSingleton`, y nace otra instancia sólo cuando el WebView recarga la página.**

Resuelve que todas las pantallas compartan un solo cliente del puente y una sola sesión con el contenedor nativo. Microsoft lo dice en la tabla de vidas: «Client-side doesn't currently have a concept of DI scopes. `Scoped`-registered services behave like `Singleton` services» (`MS-BDI`, «Service lifetime»). El comentario del framework lo traduce: «En WebAssembly hay un solo usuario por página, así que «scoped» equivale a una instancia por arranque del contenido» (`Program.cs` L20-L21). **Qué no es:** el `AddScoped` de la API, que da una instancia por pedido HTTP ([T-N1.3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)), ni el `AddScoped` del contenedor nativo, que el framework no usa ([T-N13.2.1](#t-n13-2-1)). Una consecuencia práctica: si el contenido se recarga (por ejemplo, al activar una versión nueva), estos servicios nacen de nuevo y lo que guardaban en memoria se pierde. Lo que tiene que sobrevivir se guarda del lado del contenedor nativo, por el puente ([U-N13.6](#u-n13-6)).

**¿Cómo llega una dirección como `/formulario` a la pantalla que la atiende, si no hay un servidor que la resuelva?**

**Respuesta: el componente `Router` de `App.razor` busca, entre los componentes del ensamblado del contenido, el que declara esa ruta con `@page`, y lo dibuja dentro del diseño común.**

Resuelve la navegación entre pantallas sin pedir nada afuera. `App.razor` es el componente raíz que monta `Program.cs` (L17), y su primera línea es `<Router AppAssembly="@typeof(App).Assembly">` (`Demo/src/UICascaron.Content/App.razor` en `e63fe48`, L1): mira las pantallas del ensamblado del contenido. Cada pantalla declara su dirección en su primera línea: `@page "/"` en `Pages/Inicio.razor` y `@page "/formulario"` en `Pages/Formulario.razor` (L1 de cada uno, en `e63fe48`). Si ninguna coincide, el `Router` muestra «No existe esa pantalla.» (`App.razor` L6-L10). Y si la dirección llega como pedido al contenedor nativo, el servidor de contenido responde `index.html` para que Blazor la resuelva ([T-N13.3.3](#t-n13-3-3), parte 4, punto 2). **Qué no es:** una ruta de la API de la guía 1 ([U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1)): aquella atiende un pedido HTTP en el servidor y devuelve datos; esta elige un componente dentro del navegador y lo dibuja.

**¿Cómo recibe una pantalla del contenido los servicios que registró `Program.cs`?**

**Respuesta: los pide con la directiva `@inject`, que nombra el tipo y la propiedad donde llega la instancia.**

Resuelve que la pantalla no cree con `new` el cliente del puente. Microsoft define la directiva con dos parámetros: «Type: The type of the service to inject» y «Property: The name of the property receiving the injected app service. The property doesn't require manual creation. The compiler creates the property» (`MS-BDI`, «Property injection»). `Inicio.razor` pide la sesión y el cliente del puente: `@inject BridgeSession Sesion` y `@inject BridgeClient Puente` (L2-L3); `Formulario.razor` pide además el estado de red (L2-L4). **Qué no es:** un parámetro del componente (`[Parameter]`), que lo pasa el componente padre al dibujarlo. Lo que llega con `@inject` lo da el contenedor de servicios del contenido.

**En los conocimientos de UICascaron.** El conocimiento de Blazor WebAssembly del framework lo dice para este contenido: «`Scoped` equivale a una instancia por arranque del contenido», porque en WebAssembly hay un solo usuario por página (`KBWA` en `v0.5.3`, §4, L96-L98); y del enrutado, que `FocusOnNavigate` lleva el foco al `h1` de cada página, así que toda página tiene uno (§5, L116-L117).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla del hallazgo es una ruta del contenido; recibe por `@inject` el cliente del puente con el que guarda | C2: si el contenido se recarga al activar una versión, los servicios nacen de nuevo; el hallazgo no se pierde porque ya está en el contenedor nativo ([U-N13.6](#u-n13-6)) |
| E2 | La pantalla de alta se suma como una ruta más, y sus servicios propios se registran en `Program.cs` | C5: el estado de red registrado en `Program.cs` dice si el alta se puede enviar o queda en la cola |
| E1, E3, E4, E6, E7 | No aplica: bajar tramos, editar geometría en QGIS, la demostración desde cero, la revisión en la oficina y las tareas del equipo no cambian cómo arranca el contenido | — |

#### 4. Ejemplos concretos

Esta sección no tiene ejemplo con id (Ejemplos: ninguno): lee como fuente el `Program.cs` y el `App.razor` del contenido del framework. El arranque corrido está en el ejercicio 8: una comprobación de Inicio, «v1: avisó Listo(version) tras el primer render (1.0.0)», sólo pasa si `Program.cs` arrancó y el `Router` dibujó la ruta `/` ([T-N13.3.4](#t-n13-3-4), parte 4, punto 3).

Para leer los archivos en tu máquina, desde la carpeta del repositorio clonado:

```bash
git show e63fe48:Demo/src/UICascaron.Content/Program.cs | cat -n
git show e63fe48:Demo/src/UICascaron.Content/App.razor | cat -n
git grep -n '@page' e63fe48 -- Demo/src/UICascaron.Content
git diff e63fe48 v0.1.3 -- Demo/src/UICascaron.Content/Program.cs
```

**1. El `Program.cs` del contenido, entero** (`Demo/src/UICascaron.Content/Program.cs` en `e63fe48`):

```csharp
using System.Globalization;
using UICascaron.Content;
using UICascaron.Content.Auth;
using UICascaron.Content.Bridge;
using UICascaron.Content.Red;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// Punto de entrada del contenido. Corre dentro del HybridWebView del cascarón, como Blazor WebAssembly.

// La cultura de la PoC es es-AR: números y fechas se muestran así en todas las pantallas.
var cultura = CultureInfo.GetCultureInfo("es-AR");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// El puente: un cliente (arma los sobres) y una sesión (handshake, capacidades, eventos). En WebAssembly
// hay un solo usuario por página, así que «scoped» equivale a una instancia por arranque del contenido.
builder.Services.AddScoped<BridgeClient>();
builder.Services.AddScoped<BridgeSession>();

// Folio 038 — Estado de red y política de acciones (Red/), sesión del usuario (Auth/). Los dos escuchan los eventos
// del cascarón por BridgeSession.EventoRecibido y nunca ven tokens (P3).
builder.Services.AddScoped<EstadoDeRedDelContenido>();
builder.Services.AddScoped<SesionDelContenido>();

// Las pantallas de la PoC no tienen casos de uso propios: guardan documentos y formularios por el puente (P5) y el
// formulario lo valida DefinicionValidator, guiado por la definición (P1). Una app agrega acá sus servicios.

await builder.Build().RunAsync();
```

Se lee en cinco tramos:

| Líneas | Qué hace | Con qué se relaciona |
| --- | --- | --- |
| L11-L14 | Fija la cultura `es-AR` para números y fechas en todas las pantallas | — |
| L16 | Crea el constructor del host de WebAssembly | `WebApplication.CreateBuilder` en la API ([T-N1.10.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-1)); `MauiApp.CreateBuilder` en el contenedor nativo ([T-N13.2.1](#t-n13-2-1)) |
| L17-L18 | Monta `App` en el elemento `#app` de la página y `HeadOutlet` en el lugar que indica el selector `"head::after"` | `index.html` L23-L25: `<div id="app">` con «Cargando…» hasta que arranca |
| L20-L28 | Registra cuatro servicios con `AddScoped`: el cliente y la sesión del puente, el estado de red y la sesión del usuario | Una instancia por arranque (segundo bloque de la parte 2) |
| L30-L33 | Dice dónde suma sus servicios una app, y arranca | El lugar donde tu app registra lo suyo |

En `v0.1.3`, y en la app que genera la plantilla, el archivo suma dos líneas antes de L16: `// T1-8 — El ensamblado de la app, para ContentInfo (versión, nombre y declaración).` y `ContentInfo.Usar(typeof(App).Assembly);`, que le dicen a la parte del framework que viene en el paquete `UICascaron.Content.Kit` cuál es el ensamblado de tu app. Con la línea en blanco que las sigue, el resto del archivo corre tres líneas.

**2. El ruteo** (`Demo/src/UICascaron.Content/App.razor` en `e63fe48`, entero):

```razor
<Router AppAssembly="@typeof(App).Assembly">
    <Found Context="routeData">
        <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
        <FocusOnNavigate RouteData="@routeData" Selector="h1" />
    </Found>
    <NotFound>
        <LayoutView Layout="@typeof(MainLayout)">
            <p class="fc-nota">No existe esa pantalla.</p>
        </LayoutView>
    </NotFound>
</Router>
```

- `Found`: la dirección coincide con un `@page`; `RouteView` dibuja esa pantalla dentro del diseño común, `MainLayout`, y `FocusOnNavigate` pone el foco en su primer título.
- `NotFound`: ninguna coincide; se dibuja el aviso dentro del mismo diseño.

Las rutas de `e63fe48` son dos, `/` (`Inicio.razor`) y `/formulario` (`Formulario.razor`); en `v0.1.3` se suma `/actas` (`Pages/Actas.razor`, L1).

**3. Una pantalla pide sus servicios** (`Demo/src/UICascaron.Content/Pages/Inicio.razor` en `e63fe48`, L1-L3):

```razor
@page "/"
@inject BridgeSession Sesion
@inject BridgeClient Puente
```

Las tres líneas juntan los tres temas: la ruta, y los dos servicios registrados en `Program.cs` L22-L23. `Puente` es el que hace el primer tramo del pedido al contenedor nativo ([T-N13.3.2](#t-n13-3-2)).

#### 5. Preguntas guía

- Tu app necesita un servicio que recuerde el último tramo elegido mientras la persona navega entre pantallas. ¿Dónde lo registrás, con qué vida, y qué pasa con lo que guarda si se activa una versión nueva del contenido?
  - *Pista:* el tramo L30-L33 de la tabla del punto 1 de la parte 4 y el segundo bloque de la parte 2.
- Agregás una pantalla nueva y al navegar a ella ves «No existe esa pantalla.». ¿Qué revisás primero?
  - *Pista:* el tercer bloque de la parte 2 y el punto 2 de la parte 4.
- Un compañero dice que `AddScoped` en el contenido «crea una instancia por pantalla». ¿Qué le contestás, con qué fuente?
  - *Pista:* el segundo bloque de la parte 2 (`MS-BDI` y `Program.cs` L20-L21).
- ¿Qué tienen en común y en qué se diferencian el `Program.cs` del contenido y `MauiProgram`?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2 y la tabla del punto 1 de la parte 4.
- ¿Cuándo no aplica? Cuando la pantalla no es del contenido sino del contenedor nativo (arranque, error, WebView viejo): esas se registran en `MauiProgram` y se dibujan en XAML.
  - *Pista:* [T-N13.2.3](#t-n13-2-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una pantalla que hace `new BridgeClient(…)` | La pantalla pide `@inject BridgeClient Puente` y el contenedor de servicios del contenido se lo da |
| Guardar en un servicio `AddScoped` del contenido el hallazgo que todavía no se envió | Guardarlo por el puente en el contenedor nativo, que lo conserva aunque el contenido se recargue |
| Registrar en `Program.cs` un servicio que abre la base local | La base es del contenedor nativo; el contenido la usa por el puente |
| Una pantalla sin `@page` a la que se llega «porque está en la carpeta Pages» | Cada pantalla navegable declara su ruta en su primera línea |

La primera y la cuarta fila salen de `MS-BDI` y de `App.razor`; la segunda y la tercera son criterio de esta guía, apoyado en `Program.cs` L30-L31 («guardan documentos y formularios por el puente»).

**Antipatrones.** Confundir los tres contenedores de servicios (API, contenedor nativo, contenido); poner lógica de negocio en `Program.cs` en lugar de en un servicio registrado; depender de que un servicio del contenido sobreviva a una recarga.

**Puntos clave.**
- El `Program.cs` del contenido corre dentro del WebView: crea el host de WebAssembly, monta `App` en `#app`, registra servicios y arranca.
- En el contenido, `AddScoped` vale una instancia por arranque, como un singleton.
- El `Router` de `App.razor` elige la pantalla por su `@page`, sin pedir nada afuera.
- Las pantallas reciben sus servicios con `@inject`.

#### 7. Anexo

La lectura comentada del `Program.cs` del contenido de tu app, que es el artefacto de esta sección. Una fila por registro, con la pregunta que completa cada columna:

```markdown
| Línea (con revisión) | Servicio | Método | Vida real en el contenido | ¿Qué pantallas lo piden con @inject? | ¿Guarda algo que tenga que sobrevivir a una recarga? |
| --- | --- | --- | --- | --- | --- |
| <Lnn> | <tipo> | <AddScoped / AddSingleton / AddTransient> | <una por arranque / una nueva cada vez> | <archivo y línea> | <sí: va al contenedor nativo por el puente / no> |
```

Y debajo, la tabla de rutas:

```markdown
| Ruta | Componente | Línea del @page | Servicios que pide |
| --- | --- | --- | --- |
| </…> | <Pages/….razor> | <L1> | <…> |
```

**Lista de verificación.**
- [ ] Cada registro de `Program.cs` tiene su fila, con la revisión.
- [ ] La vida real de cada `AddScoped` dice «una por arranque».
- [ ] Ningún servicio del contenido guarda lo que tiene que sobrevivir a una recarga.
- [ ] Cada pantalla navegable aparece en la tabla de rutas con su `@page`.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor dependency injection* (`MS-BDI`), https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-10.0 (actualizada el 2026-12-02): «Add client-side services», «Service lifetime» y «Property injection».
- `MS-HOST`: «Blazor WebAssembly».
- UICascaron, commit `e63fe48`: `Demo/src/UICascaron.Content/Program.cs` (entero), `Demo/src/UICascaron.Content/App.razor` (entero), `Demo/src/UICascaron.Content/Pages/Inicio.razor` (L1-L3), `Demo/src/UICascaron.Content/Pages/Formulario.razor` (L1-L4), `Demo/src/UICascaron.Content/wwwroot/index.html` (L23-L25, L31); etiqueta `v0.1.3`: `Program.cs` (L16-L17) y `Pages/Actas.razor` (L1).
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KBWA` (§4, L96-L98; §5, L116-L118).

<a id="u-n13-4"></a>
## U-N13.4 El puente de capacidades

Marca PPS: opcional

**Qué es.** Las pantallas de negocio de la app corren dentro de un WebView, como una página web, y desde ahí no pueden tocar el teléfono: ni la ubicación, ni la cámara, ni la base local. Para pedirle algo al teléfono, una pantalla del contenido se lo pide al contenedor nativo por un solo camino, el puente, y antes de eso declara qué funciones del teléfono necesita y cuáles puede no tener. Esta unidad enseña ese camino, esa declaración y el contrato que el contenedor nativo y el contenido comparten aunque se publiquen por vías distintas: el contenedor por la tienda y el contenido por el canal ([U-N13.1](#u-n13-1)). En el caso, es lo que permite que la captura de un hallazgo use el GPS o la cámara sin romperse en un teléfono que todavía no los ofrece.

**Para quién.** El practicante que va a escribir pantallas del contenido para la app de captura del caso: el escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», en el contexto C2, la rama «captura MAUI sin conexión». Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos); C1 es el método, tradicional (B) o con SDD (C). También le sirve a quien revisa el trabajo de un compañero: la evaluación de esta unidad es una revisión.

**Qué deja.** Escribir el pedido de una pantalla al contenedor nativo y la declaración de sus capacidades, `declaracion-del-contenido.json`, con cada una en `requires` o en `optional`, y revisarla contra el catálogo del contenedor que la va a recibir. Se comprueba con el punto 4 de la definición de terminado del Plan de Trabajo de la PPS, «revisada (por los dos cuando corresponde, D.3), integrada, y el sistema levanta desde cero» (D.3 es el anexo del Plan que dice cuándo revisan los dos): un compañero revisa la declaración con la lista de verificación de [T-N13.4.2](#t-n13-4-2), parte 7, y no queda ninguna capacidad sin decidir.

**Qué hay que saber antes.**
- [U-N13.2](#u-n13-2) (esta guía, «El contenedor nativo»): qué es el contenedor nativo y qué permisos de Android declara.
- [U-N13.3](#u-n13-3) (esta guía, «El contenido»): que el contenido es Blazor WebAssembly servido en un `HybridWebView`, y qué arranca primero en él ([T-N13.3.5](#t-n13-3-5)).
- Leer un JSON (objetos, listas, textos): [T-N3.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-1) (guía 1, «HTTP y REST»).
- Con el método B, la historia con criterios: [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) (guía 3). Con el método C, la especificación: [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5). Quien no leyó esas guías tiene el resumen en una línea en [T-N13.4.2](#t-n13-4-2), parte 3.

**Temas.** [T-N13.4.1 Un solo método](#t-n13-4-1) · [T-N13.4.2 Catálogo, `requires`, `optional`](#t-n13-4-2) · [T-N13.4.3 El contrato](#t-n13-4-3) · [T-N13.4.4 Cámara, audio y GPS](#t-n13-4-4)

La versión de UICascaron que lee este capítulo es el commit `e63fe48` del repositorio público `UICascaron-Framework/UICascaron`: el framework está en borrador, así que cada fragmento de código va citado «en `e63fe48`» y se lee por su concepto, no como una interfaz estable. [T-N13.4.4](#t-n13-4-4), que trata la cámara, se lee entero en la etiqueta `v0.5.3`. Donde la plantilla de la app, en la etiqueta `v0.1.3`, dice otra cosa, se avisa en el lugar, y los números de línea citados «en `v0.1.3`» son de esa versión. El lector instala la 0.5.3 (etiqueta `v0.5.3`, commit `48fd43b`; hasta la edición anterior, la 0.2.0, `252f9ca`): la declaración de [T-N13.4.2](#t-n13-4-2) es la de esa etiqueta, igual a la de la 0.2.0, y su `publicar v1` corrió en EJ-N13.1 (`SALIDA.md` §11 a §14). EJ-N13.7 corrió con la 0.5.3 en un teléfono Android 13 (su `SALIDA.md` §9); las órdenes que se dan de él en este capítulo siguen con la 0.1.5. Qué corrió con cada versión está en «Versiones», al comienzo de la guía. Los ejemplos que corrieron con la 0.1.5, la 0.1.3 o la 0.1.2 quedan como corrieron, y lo que muestran queda SIN VERIFICAR con la 0.5.3.

<a id="t-n13-4-1"></a>
### T-N13.4.1 Un solo método

Marca PPS: opcional · Escenarios: E5 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Por dónde le pide una pantalla del contenido algo al teléfono, qué viaja en ese pedido y por qué el contenedor nativo expone un solo método para todo.

**Qué se necesita.** [U-N13.3](#u-n13-3): el contenido corre en un `HybridWebView`. Leer C# básico y un JSON.

Una pantalla del contenido es una página que corre adentro de un WebView. Para saber si hay señal, guardar un dato o, más adelante, sacar una foto, necesita al contenedor nativo, que es el que tiene el teléfono en la mano. UICascaron le da un solo camino: un objeto de C# con un único método, `Call`, que recibe un texto con el pedido y devuelve un texto con la respuesta. Lo que cambia de un pedido a otro no es el método sino lo que va adentro del texto, el sobre. Esta sección muestra ese método, el sobre y lo que el contenedor responde cuando no puede atender el pedido. El artefacto que deja, el pedido escrito como sobre, es el que la sección siguiente completa con la pregunta de qué funciones tiene el teléfono.

#### 2. Definición

**¿Por qué camino le pide una pantalla que corre en un WebView algo al teléfono, si desde la página no puede tocar el hardware?**

**Respuesta: por el puente, un único objeto de C# con un único método, `Call(sobre)`, que el contenedor nativo registra en el `HybridWebView`.**

Resuelve que el contenido, que se baja por la red y cambia seguido, use funciones del teléfono sin tener código nativo propio. El puente es, en palabras del framework, «el único canal por el que el contenido del WebView le pide algo al cascarón» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L45). El control de MAUI trae el mecanismo: el código C# define métodos públicos y llama a `SetInvokeJavaScriptTarget` «to set the object that will be the target of JavaScript calls from the HybridWebView» (Microsoft Learn, *HybridWebView*, sección «Invoke C# from JavaScript»). UICascaron registra ahí un objeto con un solo método. **Qué no es:** la API del navegador. `navigator.geolocation` o `getUserMedia` existen en cualquier página web, pero en UICascaron están «prohibidas para el contenido: toda capacidad pasa por el puente, y la compuerta lo prueba» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L94; la compuerta del framework es [T-N13.7.1](#t-n13-7-1)). Tampoco es la interop de JavaScript del panel ([U-N4.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-6), guía 1): aquella llama de C# a un módulo de JavaScript dentro de la misma página; el puente cruza de la página al programa nativo que la hospeda.

**¿Cómo sabe el contenedor qué le piden, si el método que se llama es siempre el mismo?**

**Respuesta: por el sobre, un texto JSON con el formato JSON-RPC 2.0 que lleva el nombre de la operación, sus parámetros, un número de pedido y la versión del puente con que se escribió el contenido.**

Resuelve que se puedan sumar operaciones sin cambiar lo que el contenedor expone: «Agregar una operación no agrega un método acá: agrega una fila a la TablaDeMetodos (el contrato) y un caso en DespachadorDelPuente. Así la superficie C# expuesta al contenido no cambia nunca» (`Demo/src/UICascaron.Shell/Bridge/PuenteDelCascaron.cs` en `e63fe48`, L9-L10). JSON-RPC es un formato estándar para pedir que otro programa ejecute algo: «JSON-RPC is a stateless, light-weight remote procedure call (RPC) protocol» (especificación JSON-RPC 2.0). La **superficie** es el conjunto de métodos que un programa deja llamar desde afuera; cuanto más chica, menos puertas hay que vigilar. **Qué no es:** un pedido HTTP a un servidor. Por debajo el sobre viaja como `POST /__hwvInvokeDotNet` dentro del teléfono, pero no hay servidor de por medio y esa ruta sólo la acepta la página local (`PuenteDelCascaron.cs` en `e63fe48`, L11-L12). Tampoco es un método de C# por función, que es justo lo que el puente evita.

**Si venís de Spring.** La idea es la del *front controller*: «a central Servlet, the DispatcherServlet, provides a shared algorithm for request processing, while actual work is performed by configurable delegate components» (Spring Framework 7.1.0, *DispatcherServlet*). `Call` es la entrada única y el despachador reparte según el nombre del método, como el `DispatcherServlet` reparte según la ruta. La comparación es criterio de esta guía: en Spring hay HTTP y aquí no.

```mermaid
sequenceDiagram
    participant P as Pantalla Razor (contenido)
    participant JS as puente.js (contenido)
    participant W as HybridWebView
    participant C as Contenedor nativo, Call(sobre)
    participant D as Despachador
    P->>JS: pide network.status
    JS->>W: InvokeDotNet('Call', [sobre])
    W->>C: Call(sobre)
    C->>D: valida y busca la fila de la tabla
    D-->>C: sobre de respuesta (result o error)
    C-->>JS: texto JSON
    JS-->>P: resultado
```

Lo que deja esta sección es un pedido escrito como sobre. La pregunta siguiente es qué pasa si lo que se pide no está en ese teléfono: ahí entra el catálogo ([T-N13.4.2](#t-n13-4-2)).

**En los conocimientos de UICascaron.** El conocimiento de Blazor WebAssembly del framework lo cuenta desde el contenido: «El puente es un solo método». `BridgeClient` arma los parámetros, y `puente.js` los mete en un sobre JSON-RPC 2.0 que entrega a `window.HybridWebView.InvokeDotNet('Call', …)` (`KBWA` en `v0.5.3`, L99-L100).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Todo lo que la captura le pide al teléfono (estado de la red, guardar el hallazgo, más adelante ubicación y foto) pasa por `Call` | C2: es lo que hace posible trabajar sin señal, porque la base local y el outbox son del contenedor ([U-N13.6](#u-n13-6)) |
| E2 | El alta de un activo desde la app guarda su documento por el puente | C5: el dato queda «pendiente de subir» hasta que haya señal ([U-N13.6](#u-n13-6)) |
| E1 | Los tramos que la app baja se leen por el puente, no con un pedido HTTP propio de la pantalla | — |
| E4 | La compuerta del framework comprueba que el contenido no use API del navegador que piden permisos ([T-N13.7.1](#t-n13-7-1)) | — |
| E3, E6, E7 | No aplica: la edición en QGIS, la revisión en oficina y el descenso del problema a las tareas no pasan por el teléfono | — |

#### 4. Ejemplos concretos

Este tema no tiene ejemplo con id. Su ejemplo es leer, en el repositorio del framework, las tres piezas por las que pasa un pedido. Se lee en `e63fe48`; para verlo en tu máquina:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git show e63fe48:Demo/src/UICascaron.Shell/Bridge/PuenteDelCascaron.cs
git show e63fe48:Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs | sed -n 44p
git show e63fe48:Demo/src/UICascaron.Content/wwwroot/js/puente.js | sed -n 1,13p
```

**1. El método, del lado del contenedor nativo** (`PuenteDelCascaron.cs` en `e63fe48`, L14-L17):

```csharp
public sealed class PuenteDelCascaron(DespachadorDelPuente despachador)
{
    public Task<string> Call(string sobre) => despachador.AtenderAsync(sobre);
}
```

Una línea de trabajo: recibe un texto y se lo pasa al despachador. La página que lo registra, con `vista.SetInvokeJavaScriptTarget(puente);`, lo dice en su comentario: «un solo objeto, un solo método: Call(sobre)» (`Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` en `e63fe48`, L44).

**2. El llamado, del lado del contenido.** Las pantallas no llaman al puente directo: lo hace un cliente de C# del contenido, que usa un archivo de JavaScript, `puente.js`. Su comentario describe el viaje: arma «el sobre JSON-RPC 2.0 con «v»» y lo entrega con `window.HybridWebView.InvokeDotNet('Call', [sobreComoTexto])`, que viaja «como POST /__hwvInvokeDotNet al mismo origen» (`Demo/src/UICascaron.Content/wwwroot/js/puente.js` en `e63fe48`, L3-L6). En la etiqueta `v0.1.3`, que es la que usa la app de la plantilla, ese archivo se mudó al paquete `UICascaron.Content.Kit` (`Demo/src/UICascaron.Content.Kit/wwwroot/js/puente.js`); el concepto es el mismo.

**3. El sobre.** El libro del framework da este ejemplo de pedido (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L899-L901):

```json
{ "jsonrpc": "2.0", "v": "1.2.0", "id": "7", "method": "bridge.ready", "params": { "version": "1.1.0" } }
```

`method` es la operación, `params` sus datos, `id` el número del pedido para emparejar la respuesta y `v` la versión del puente contra la que se compiló el contenido. «La respuesta repite `id` y lleva `result` o `error`, nunca los dos» (mismo libro, L903).

**4. Lo que el contenedor responde cuando no puede.** El despachador valida cada sobre en un orden fijo y, en cada paso que falla, devuelve un código de error (`Demo/src/UICascaron.Shell/Bridge/DespachadorDelPuente.cs` en `e63fe48`, L21-L27; los números, en `Demo/src/UICascaron.Core/Contracts/Puente/Sobre.cs`, L42-L64). Es lo que dice el código; ninguna corrida de esta guía provocó estos errores:

| Paso | Si falla | Código |
| --- | --- | --- |
| El texto es JSON-RPC 2.0 con `id` y `method` | `JsonInvalido` o `PedidoInvalido` | -32700 o -32600 |
| El mayor de `v` (el primer número de la versión: el 1 de 1.4.0; se explica en [T-N13.4.2](#t-n13-4-2)) es el de este puente | `VersionDelPuenteIncompatible` | -32001 |
| El método está en la tabla | `MetodoInexistente` | -32601 |
| Su capacidad está en el catálogo | `CapacidadNoDisponible` | -32002 |
| Vienen los parámetros obligatorios | `ParametrosInvalidos` | -32602 |
| Si es una acción del negocio, está permitida ahora | `AccionBloqueada` | -32005 |

Los números de -32700 a -32600 son los de JSON-RPC, que define -32601 como «Method not found»; los -3200x son propios del framework. La fila de la capacidad es la que importa para la cámara o el GPS: si el teléfono no la tiene, el pedido no llega a ejecutarse y vuelve con -32002. Para no llegar a ese error, el contenido pregunta antes qué tiene el teléfono ([T-N13.4.2](#t-n13-4-2)).

#### 5. Preguntas guía

- ¿Qué responde el contenedor si la pantalla pide una capacidad que ese teléfono no tiene?
  - *Pista:* la tabla de la parte 4, punto 4, la fila de la capacidad.
- ¿Por qué la pantalla de captura no puede usar `navigator.geolocation`, si en una página web común funciona?
  - *Pista:* el «Qué no es» del primer bloque de la parte 2, y la fila E4 de la parte 3.
- Te piden sumar una operación nueva al puente. ¿Qué archivo del contenedor nativo cambia y cuál no cambia nunca?
  - *Pista:* el comentario de `PuenteDelCascaron.cs` citado en el segundo bloque de la parte 2.
- En un sobre, ¿qué campo dice contra qué versión del puente se escribió el contenido, y qué pasa si su mayor no coincide?
  - *Pista:* el punto 3 de la parte 4 y la segunda fila de la tabla del punto 4.
- ¿Cuándo no aplica? Cuando la pantalla no corre en el WebView del contenedor nativo: el panel web de la guía 1 corre en el servidor y no tiene puente, y el mismo contenido abierto en un navegador común no lo encuentra (`puente.js` lo detecta y avisa «SIN_PUENTE»).
  - *Pista:* el primer bloque de la parte 2 y el punto 2 de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un método del puente por función, sin versión | Un solo método `Call(sobre)` y una tabla de métodos versionada |
| La pantalla usa `navigator.geolocation` «porque anda en el navegador» | La pantalla pide la ubicación por el puente cuando el contenedor la ofrezca ([T-N13.4.4](#t-n13-4-4): hoy no la ofrece, A CONSTRUIR), y la compuerta lo vigila |
| La pantalla trata cualquier error del puente como «falló» | Lee el código: -32002 (falta la capacidad) no se arregla reintentando; -32005 (acción bloqueada) puede cambiar cuando vuelva la señal |

La primera fila es del framework (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L252); la segunda se apoya en la L94 del mismo archivo, y ella y la tercera son criterio de esta guía.

**Antipatrones.** Agregar un método público al objeto del puente para «una cosa rápida»; armar el sobre a mano en cada pantalla en lugar de usar el cliente del contenido; llamar una API web que pide permisos desde el contenido.

**Puntos clave.**
- El contenido le pide todo al teléfono por un solo método, `Call(sobre)`.
- Lo que cambia es el sobre: método, parámetros, `id` y `v`.
- Sumar una operación es sumar una fila a la tabla, no un método.
- Si falta la capacidad, el contenedor responde con un error y no ejecuta nada.

#### 7. Anexo

El sobre comentado, con la pregunta que completa cada campo:

```jsonc
{
  "jsonrpc": "2.0",          // ¿Es JSON-RPC 2.0? Siempre este valor.
  "v": "1.4.0",              // ¿Contra qué versión del puente se compiló este contenido? La pone el cliente, no la pantalla.
  "id": "7",                 // ¿Con qué número emparejo la respuesta? Uno por pedido; un evento no lleva id.
  "method": "network.status",// ¿Qué operación de la tabla pido? Nombre «área.verbo».
  "params": {}               // ¿Qué datos necesita? Los obligatorios no se omiten.
}
```

Los comentarios con `//` no son JSON válido: están para leer, no para copiar. El sobre es ILUSTRATIVO; el valor de `v`, 1.4.0, es el del puente de la app de la plantilla 0.1.2, informado en la corrida de EJ-N13.7 (`SALIDA.md` §1; [T-N13.5.3](#t-n13-5-3)).

**Lista de verificación.**
- [ ] La pantalla no llama ninguna API del navegador que pida permisos (`navigator.geolocation`, `getUserMedia`, `navigator.mediaDevices`, `<input capture>`).
- [ ] Todo pedido al teléfono pasa por el cliente del puente del contenido.
- [ ] La pantalla distingue «falta la capacidad» de «no se pudo ahora».
- [ ] Si suma una operación al puente, suma una fila a la tabla y no un método al objeto.

**Fuentes.**
Todas las fuentes web de este capítulo se consultaron el 2026-12-09.
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron, commit `e63fe48`: `02-Cascaron-Puente-Y-Capacidades.md` (L45, L94, L252), `MAUI-Framework-Developer-Guide.md` (L899-L903), `Demo/src/UICascaron.Shell/Bridge/PuenteDelCascaron.cs` (L9-L17), `Demo/src/UICascaron.Shell/Pages/ContenidoPage.xaml.cs` (L44), `Demo/src/UICascaron.Content/wwwroot/js/puente.js` (L3-L6), `Demo/src/UICascaron.Shell/Bridge/DespachadorDelPuente.cs` (L21-L27), `Demo/src/UICascaron.Core/Contracts/Puente/Sobre.cs` (L42-L64); etiqueta `v0.1.3` (`c7b7ff4`) para la ruta nueva de `puente.js`.
- Microsoft Learn, *HybridWebView - .NET MAUI* (`MS-HWV`), https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/hybridwebview?view=net-maui-10.0 (actualizada el 2026-07-16), sección «Invoke C# from JavaScript».
- JSON-RPC 2.0 Specification, https://www.jsonrpc.org/specification: «Overview» y «Error object».
- Spring Framework 7.1.0, *DispatcherServlet*, https://docs.spring.io/spring-framework/reference/web/webmvc/mvc-servlet.html.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KBWA` (L99-L100).

<a id="t-n13-4-2"></a>
### T-N13.4.2 Catálogo, `requires`, `optional`

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.5 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer el catálogo de capacidades de un contenedor nativo, a declarar las que usa una pantalla como `requires` o como `optional`, y a hacer que la pantalla esconda una función, explicando por qué, cuando el teléfono no la ofrece.

**Qué se necesita.** [T-N13.4.1](#t-n13-4-1): el puente y el sobre. Leer un JSON.

Un mismo contenido llega por el canal a teléfonos que tienen versiones distintas del contenedor nativo: el que actualizó la app desde la tienda y el que no. Si una pantalla usa la cámara y el contenedor de ese teléfono no la trae, hay dos salidas posibles: no activar esa versión del contenido, o activarla y esconder el botón. La primera se declara con `requires`; la segunda, con `optional`. Esta sección muestra dónde mira el contenido qué trae el teléfono, cómo se escribe esa declaración y cómo se ve, en el código del framework y en una corrida, una capacidad opcional que falta. Lo que deja es una declaración revisada contra el catálogo, que es la evaluación de la unidad.

#### 2. Definición

**¿Cómo se nombra una función del teléfono que una versión del contenedor nativo puede traer o no, y que una pantalla puede necesitar?**

**Respuesta: una capacidad, con un id estable y una versión propia.**

Resuelve que el contenido pregunte por una función con un nombre fijo, `network.status` o `camera.capture`, y no por «la versión de la app». El framework la define como «una función del dispositivo con id estable y versión propia, declarada en el catálogo con sus permisos de Android, claves de `Info.plist` y `<queries>`» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L958). **Qué no es:** un permiso de Android. Una capacidad puede no necesitar ninguno (`device.info`), y un permiso «normal» como `ACCESS_NETWORK_STATE` «se concede al instalar, no se pide en el uso» (`CatalogoDeCapacidades.cs` en `e63fe48`, L38). Tampoco es un servicio del contenedor: `documents.*`, `outbox.*` y `bridge.*` están siempre y no llevan capacidad (mismo libro, L957).

**¿Dónde mira el contenido qué funciones trae el contenedor nativo instalado en este teléfono?**

**Respuesta: en el catálogo de capacidades, una lista fija en el código del contenedor que le llega al contenido al arrancar, en la respuesta del saludo inicial con el puente.**

Resuelve que el contenido decida qué mostrar antes de que la persona toque un botón. Ese saludo es `bridge.handshake`, «lo primero que llama el contenido: versión del puente, catálogo con la versión de cada entrada y, sólo para diagnóstico, la huella de contrato.json» (`Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` en `v0.1.3`, L21-L22). El catálogo es una constante: para cambiarlo hay que publicar un contenedor nuevo por la tienda. **Qué no es:** el `AndroidManifest.xml`. El manifiesto de Android declara los permisos; el catálogo dice qué funciones implementa el contenedor, y «el manifiesto de la app (AndroidManifest.xml, Info.plist) declara sólo lo que este catálogo implementa; la compuerta lo compara» (`CatalogoDeCapacidades.cs` en `e63fe48`, L5-L6).

**¿Cómo dice una versión del contenido qué funciones del teléfono no puede dejar de tener y cuáles puede no tener?**

**Respuesta: con su declaración, `declaracion-del-contenido.json`, que pone cada capacidad en `requires` (sin ella, esa versión no se activa) o en `optional` (sin ella, la pantalla anda y esconde lo que depende de ella).**

Resuelve el desfase entre teléfonos: «Si tu contenido necesita una capacidad, la declarás en su manifiesto como `requires` (sin ella no se activa) u `optional` (sin ella degrada)» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L60-L61). Aquí «manifiesto» es el manifiesto del contenido, que es la declaración, y no el de Android; con ese sentido vuelve en el código de [T-N13.4.3](#t-n13-4-3). Quien decide `requires` es el contenedor, antes de activar la versión ([T-N13.4.3](#t-n13-4-3)); quien resuelve `optional` es la propia pantalla, con el catálogo que recibió en el saludo. **Qué no es:** un pedido de permiso a la persona, que se hace en el uso y lo resuelve el contenedor. Tampoco es una lista de lo que «algún día» va a usar la pantalla: declarar algo que no se usa obliga a revisarlo sin motivo.

Cada capacidad declarada lleva un **rango de versión**, que tiene siempre la forma `>=A.B.C <(A+1).0.0`: un piso y un techo en el próximo mayor. «El techo no es opcional: cualquier otro techo se rechaza al leer el rango» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L995). Las versiones siguen el versionado semántico, tres números MAYOR.MENOR.PARCHE: «Dado un número de versión MAYOR.MENOR.PARCHE, se incrementa: 1. La versión MAYOR cuando realizas un cambio incompatible en el API, 2. La versión MENOR cuando añades funcionalidad compatible con versiones anteriores, y 3. La versión PARCHE cuando reparas errores compatibles con versiones anteriores» (*Versionado Semántico 2.0.0*). Por eso el techo es el próximo mayor: ahí puede cambiar algo que rompa.

**Si venís de React.** Esconder una función que falta es renderizado condicional: «it often comes up when you want to render some JSX when the condition is true, or render nothing otherwise» (react.dev, *Conditional Rendering*). En Razor la condición es un `@if` sobre la disponibilidad de la capacidad. La diferencia es de dónde sale la condición: del catálogo que mandó el contenedor, no de un estado de la pantalla.

```mermaid
flowchart TD
    H["bridge.handshake: catálogo del contenedor"] --> D{"¿La capacidad está en la declaración?"}
    D -- "no" --> X["Error de programación: hay que declararla antes de usarla"]
    D -- "sí" --> C{"¿Está en el catálogo y en el rango?"}
    C -- "sí" --> M["La pantalla ofrece la función"]
    C -- "no, y es optional" --> O["La pantalla la esconde y dice por qué"]
    C -- "no, y es requires" --> R["No llega a pasar: el contenedor no activó esta versión (T-N13.4.3)"]
```

El artefacto que deja esta sección es la declaración revisada. La pregunta siguiente es qué pasa con ella cuando cambia el contenedor: el contrato ([T-N13.4.3](#t-n13-4-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla de captura declara lo que usa del teléfono y sabe qué hacer si falta. Qué capacidades nuevas pide la captura (cámara, audio, GPS) es de [T-N13.4.4](#t-n13-4-4) | C2: sin señal la declaración no cambia; las capacidades son del teléfono, no de la red |
| E2 | El alta de un activo con valores de catálogo usa sólo servicios del contenedor (documentos y outbox): no declara capacidades del dispositivo | C5: el «pendiente de subir» se lee con `outbox.status`, un servicio; si la pantalla además muestra si hay señal, usa `network.status`, que sí es una capacidad y va en `optional` |
| E1 | Los tramos bajados se leen con servicios del contenedor, sin capacidades | — |
| E4 | La compuerta compara el catálogo con el manifiesto de Android ([T-N13.7.1](#t-n13-7-1)) | — |
| E3, E6, E7 | No aplica: no corren en el teléfono | — |

**En C1.** Con B, el criterio de la historia lo dice en llano: «sin cámara, el botón no aparece» (ILUSTRATIVO); la historia con criterios se escribe como en [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) (guía 3). Con C, la capacidad entra en la especificación como restricción («la foto es opcional: el contenido no puede exigir `camera.capture`»), como en [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5). La declaración que sale es la misma.

#### 4. Ejemplos concretos

**EJ-N13.5 (E).** Demuestra una capacidad opcional que falta: el contenido declara `camera.capture` como `optional`, el catálogo del contenedor no la trae, y la pantalla esconde la foto y explica por qué. Precondiciones: el repositorio del framework clonado (las órdenes de [T-N13.4.1](#t-n13-4-1), parte 4); no se compila ni se corre nada. Resultado esperado: el catálogo tiene tres entradas y ninguna es `camera.capture`; la declaración la pone en `optional`; el formulario pregunta por ella y, si no está, muestra «No disponible» con el motivo, según el código (`Formulario.razor` en `e63fe48`, L87-L100); desde la 0.5.0 muestra «La foto llega en una versión próxima de la app.» y deja el motivo en «Detalle técnico» (`Demo/src/UICascaron.Content/Pages/Formulario.razor` en `v0.5.3`, L169-L173). La prueba de navegador del framework comprueba que ese bloque existe (`Demo/src/UICascaron.Content/Testing/recorrido.mjs` en `e63fe48` y en `v0.1.3`, L160), y la corrida de EJ-N13.3 ([T-N13.3.4](#t-n13-3-4)) la pasó: «OK    Formulario: capacidad opcional camera.capture explicada en el último paso» (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §7). Dónde: `Demo/src/UICascaron.Core/Contracts/Puente/CatalogoDeCapacidades.cs` y `Demo/src/UICascaron.Content/declaracion-del-contenido.json`, en `e63fe48`. El catálogo es igual en `v0.1.3`; la declaración cambia en una línea, que se explica abajo.

```bash
git show e63fe48:Demo/src/UICascaron.Core/Contracts/Puente/CatalogoDeCapacidades.cs | sed -n 33,50p
git show v0.1.3:Demo/src/UICascaron.Content/declaracion-del-contenido.json
git show e63fe48:Demo/src/UICascaron.Content/Pages/Formulario.razor | sed -n 87,100p
```

**1. El catálogo** (`CatalogoDeCapacidades.cs` en `e63fe48`, L37-L49, sin los comentarios de las L38-L40 y L42-L47):

```csharp
new("device.info", VersionSemantica.Parse("1.0.0"), [], []),
new("network.status", VersionSemantica.Parse("1.1.0"), ["android.permission.ACCESS_NETWORK_STATE"], []),
new("auth.session", VersionSemantica.Parse("1.1.0"), ["android.permission.USE_BIOMETRIC"], ["NSFaceIDUsageDescription"],
    ["android.support.customtabs.action.CustomTabsService"])
```

Cada entrada es: id, versión propia, permisos de Android, claves de iOS y, en la tercera, las aplicaciones que Android le deja ver (`<queries>`). No hay cámara, ni micrófono, ni ubicación. Así es en `e63fe48` y en un contenedor anterior a la 0.4.0; desde la 0.4.0 el catálogo trae `camera.capture` (`CatalogoDeCapacidades.cs` en `v0.5.3`, L68), y la falta se ve con un contenedor anterior o con el puente simulado de EJ-N13.3, que no la trae salvo con `?camara=1`.

**2. La declaración.** Es el archivo que el lector escribe a mano en su app, así que va entero. Así está en la etiqueta `v0.5.3`, la versión que instala el lector, igual que en la `v0.2.0` (`252f9ca`), y así la lee `publicar v1` (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §11.2 y §12.2):

```json
{
  "compatibleConPuente": ">=2.0.0 <3.0.0",
  "capabilities": {
    "requires": [
      { "id": "auth.session", "rango": ">=2.0.0 <3.0.0" }
    ],
    "optional": [
      { "id": "device.info", "rango": ">=1.0.0 <2.0.0" },
      { "id": "network.status", "rango": ">=1.1.0 <2.0.0" },
      { "id": "camera.capture", "rango": ">=1.0.0 <2.0.0" }
    ]
  }
}
```

`requires` trae sólo `auth.session`: esta versión del contenido se activa en un contenedor con el puente 2 y la sesión 2; el puente de la 0.5.3 es el 2.3.0 (`Demo/versionado/puente.json` en `v0.5.3`, L2), dentro del rango. Las otras tres capacidades son opcionales, y `camera.capture` está «a propósito: el catálogo no la tiene, y la demo muestra cómo degradar sin fallar» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L993). En `v0.1.3` y en `v0.1.5` la declaración decía `">=1.4.0 <2.0.0"`, con `requires` vacío y `auth.session` (`>=1.0.0 <2.0.0`) entre las opcionales; en `e63fe48`, `">=1.1.0 <2.0.0"`, con las mismas listas. El cambio a `>=1.4.0` llegó con una versión nueva del puente y es el ejemplo de [T-N13.4.3](#t-n13-4-3).

**3. La pantalla que esconde la foto** (`Demo/src/UICascaron.Content/Pages/Formulario.razor` en `e63fe48`, L87-L100):

```razor
@* P12 — «camera.capture» es OPCIONAL en la declaración del contenido. El cascarón de la PoC no la
   trae, así que la función no se ofrece y se explica por qué. *@
var camara = Sesion.Capacidad("camera.capture");
<div class="fc-capacidad" data-testid="capacidad-camara">
    <span class="fc-campo__etiqueta">Foto (opcional)</span>
    @if (camara.Disponible)
    {
        <span class="fc-nota">La app permite adjuntar fotos; esta versión del contenido todavía no lo usa.</span>
    }
    else
    {
        <span class="fc-nota">No disponible: @camara.Motivo</span>
    }
</div>
```

`Sesion.Capacidad` busca la capacidad primero en la declaración y después en el catálogo del saludo. Si no está declarada, lanza un error con el texto «no está en declaracion-del-contenido.json: declarala antes de usarla»; si está declarada y el catálogo no la trae, el motivo es «Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore» (`Demo/src/UICascaron.Content/Bridge/BridgeSession.cs` en `e63fe48`, L132-L147). La pantalla con el cartel se capturó en un navegador, con el contenido de la demo del framework en `v0.5.3` y el puente simulado de EJ-N13.3, cuyo catálogo no trae `camera.capture` (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/SALIDA.md`, §8, con la orden para repetirla, y `camara-no-disponible.mjs` como quedó en §11; `capturas/14-formulario-camara-no-disponible.png`). En `v0.1.3`, el recorrido del framework sólo comprueba que el bloque está (`Testing/recorrido.mjs`, L160), y en la corrida de EJ-N13.3 esa comprobación da OK (`SALIDA.md` §7); en `v0.5.3` comprueba además el texto y que no se ofrece «Agregar foto» (L162-L165). En el último paso del formulario, el bloque dice, con «Detalle técnico» abierto (`SALIDA.md` §13; con la 0.5.3, el mismo texto, §14):

```text
Foto (opcional)
La foto llega en una versión próxima de la app.
Detalle técnico
```

«Detalle técnico», abierto: «Esta versión de la app no trae «camera.capture». La función aparece cuando una versión de la app (por tienda) la incorpore.» Hasta la 0.2.0, el bloque mostraba ese motivo a la vista, como «No disponible: …».

Es el contenido en un Chromium sin ventana, no el teléfono: en el contenedor nativo de `e63fe48` la capacidad tampoco está en el catálogo (punto 1), pero esa pantalla no se capturó en un emulador; desde la 0.4.0 el contenedor la trae, y en un teléfono con la 0.5.3 el bloque ofrece «Agregar foto» (`Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/capturas/0.5.3-telefono-10-camara-cancelada.png`).

**4. La misma falta, vista en una corrida.** Al publicar el contenido, la herramienta del framework compara la declaración con el catálogo y avisa. Lo muestra la corrida de EJ-N13.7, que se describe en [T-N13.5.3](#t-n13-5-3): la app que crea la plantilla 0.1.2 (`GuiaMovil`, puente 1.4.0), compilada con la imagen del framework `fc-demo-build:f327f6144f9b` (SDK de .NET 10.0.400), el 2026-12-09; su `SALIDA.md` §7 la repite con la 0.1.3, y §8 con la 0.1.5, con el mismo aviso (§8.6.1). Al correr `scripts/guion.sh publicar v1`, salió:

```text
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
...
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
```

Dónde: `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §6.1, «NUEVA» y «CANAL». Con la 0.2.0, el `publicar v1` de una app recién creada da el mismo aviso P12 (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §11.2); desde la 0.5.0 ya no sale, porque el catálogo trae `camera.capture`, y `publicar` sólo la lista entre las `optional` (§12.2). Para verlo vos con la 0.1.5, son las órdenes 1 a 3 de esa misma `SALIDA.md` (§8.3), hasta `publicar v1`, sin .NET en tu máquina: `dotnet new` corre en el contenedor de compilación. Con la 0.1.3, en dos llamadas a `contenedor.sh` no andaba: la plantilla que instalaba la primera se perdía con su contenedor, la segunda decía «No se encontraron plantillas ni subcomandos que coincidan: "uicascaron-app".», y las dos iban en un solo contenedor (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`, §9). Con la 0.1.5, la instalación queda en el volumen `fc-home`, y van en dos (§10 de esa misma salida):

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La app, con la plantilla 0.1.5, en el contenedor de compilación: instalar y crear en dos llamadas.
#    En la carpeta donde va a quedar la app: scripts/contenedor.sh, scripts/imagen.sh y contenedor/Dockerfile de Demo/ en v0.1.5
bash scripts/contenedor.sh dotnet new install UICascaron.Templates::0.1.5
bash scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil

# 3. Claves, contenido v1, índice firmado, semilla y verificación
bash scripts/guion.sh claves
bash scripts/guion.sh publicar v1
```

El primer paso, con el token de GitHub, queda SIN VERIFICAR, por lo que dice [T-N13.1.2](#t-n13-1-2). Si una capacidad faltante estuviera en `requires`, el mismo programa avisa que «el actualizador no activará el paquete en él» (`Demo/tools/UICascaron.Tools/Empaquetador.cs` en `v0.1.3`, L199); ese aviso no salió en ninguna corrida: SIN VERIFICAR.

**Para practicar.** Escribí la declaración de una pantalla «Hallazgo con foto» (ILUSTRATIVO) para este contenedor: guarda el hallazgo, muestra si hay señal y, si el teléfono lo permite, adjunta una foto. Decidí cada capacidad y revisala contra el catálogo del punto 1 con la lista de la parte 7. No hace falta compilar: la evaluación es la revisión.

#### 5. Preguntas guía

- ¿Cuándo va una capacidad en `requires` y cuándo en `optional`?
  - *Pista:* el tercer bloque de la parte 2 y la última flecha del diagrama.
- ¿Qué pasa en el teléfono si falta una capacidad declarada en `requires`?
  - *Pista:* el último aviso del punto 4 de la parte 4, y el predicado de [T-N13.4.3](#t-n13-4-3), parte 2.
- Te pasan una declaración con `camera.capture` en `requires` para la pantalla «Hallazgo con foto». ¿La aprobás para el contenedor del punto 1? ¿Qué le pedís al autor?
  - *Pista:* el catálogo del punto 1 de la parte 4 y la lista de verificación de la parte 7.
- ¿Por qué el formulario del punto 3 dice por qué falta la foto en lugar de esconderla sin aviso?
  - *Pista:* el motivo que arma `BridgeSession.cs`, citado debajo del punto 3.
- ¿Cuándo no aplica? Cuando la pantalla sólo usa servicios del contenedor (documentos, outbox, el saludo): no hay capacidad que declarar, como en el alta de E2.
  - *Pista:* el «Qué no es» del primer bloque de la parte 2 y la fila E2 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `camera.capture` en `requires` porque «la foto es importante» | `optional`, porque el hallazgo se registra igual sin foto; `requires` sólo si sin esa capacidad la versión no sirve para nada |
| La pantalla llama a la cámara y espera el error | La pantalla pregunta por la capacidad antes y esconde la función |
| La función desaparece sin decir nada | Se ve que la función llega en una versión próxima, con el motivo a un toque («Detalle técnico») |
| Declarar capacidades que la pantalla no usa, por las dudas | Cada entrada de la declaración tiene una pantalla que la usa |

**Antipatrones.** Confundir la capacidad con el permiso; decidir según «la versión de la app» en lugar de la versión de la entrada del catálogo; escribir un rango sin techo.

**Puntos clave.**
- Una capacidad es una función del teléfono con id y versión propios; el catálogo dice cuáles trae este contenedor.
- El contenido recibe el catálogo en el saludo inicial, `bridge.handshake`.
- `requires`: sin ella, esa versión del contenido no se activa. `optional`: sin ella, la pantalla anda y esconde la función.
- Todo rango lleva piso y techo, y el techo es el próximo mayor.

#### 7. Anexo

La guía trae la plantilla `Plantilla-Capacidad-Del-Puente.md`, que se usa cada vez que una pantalla pide algo nuevo al teléfono. Aquí se comentan sus campos de la declaración; los del contrato, en [T-N13.4.3](#t-n13-4-3), parte 7, y la clase de acción, en [T-N13.6.4](#t-n13-6-4), que la enseña.

| Campo | Pregunta que lo completa |
| --- | --- |
| Pedido (área y verbo) | ¿Qué operación de la tabla usa la pantalla, con su nombre `área.verbo`? |
| Parámetros y respuesta | ¿Qué datos manda y qué recibe? ¿Algún dato es obligatorio? |
| Capacidad del catálogo y su versión | ¿Qué entrada del catálogo necesita la operación, y con qué versión mínima? ¿O es un servicio del contenedor, sin capacidad? |
| `requires` u `optional` | ¿La versión del contenido sirve sin esa capacidad? Si sirve, `optional` |
| Qué hace la pantalla si falta | ¿Qué esconde, y qué texto le explica a la persona por qué? |
| Permiso que declara el contenedor | ¿Qué permiso de Android (o clave de iOS) lleva la entrada? ¿Es «normal» o se pide en el uso? Todo cambio aquí viaja por tienda |

**Lista de verificación** (para revisar una declaración contra el catálogo).
- [ ] Cada capacidad que la pantalla usa está declarada, y cada capacidad declarada tiene una pantalla que la usa.
- [ ] Cada `requires` está en el catálogo del contenedor de destino, con una versión dentro del rango.
- [ ] Cada `optional` tiene su «qué hace la pantalla si falta» escrito y visible.
- [ ] Todo rango tiene la forma `>=A.B.C <(A+1).0.0`.
- [ ] Ninguna capacidad se usa con una API del navegador.

**Fuentes.**
- UICascaron, `e63fe48`: `02-Cascaron-Puente-Y-Capacidades.md` (L60-L61), `MAUI-Framework-Developer-Guide.md` (L957-L958, L993-L995), `CatalogoDeCapacidades.cs` (L5-L6, L37-L49), `Demo/src/UICascaron.Content/Pages/Formulario.razor` (L87-L100), `Demo/src/UICascaron.Content/Bridge/BridgeSession.cs` (L132-L147), `Demo/src/UICascaron.Content/Testing/recorrido.mjs` (L160, igual en `v0.1.3`); `v0.1.3`: `declaracion-del-contenido.json`, `TablaDeMetodos.cs` (L21-L22), `Demo/tools/UICascaron.Tools/Empaquetador.cs` (L199).
- `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, plantilla 0.1.2): §3, §4 y §6.1; con la 0.1.5 (2026-12-11), §8.3 y §8.6.1.
- *Versionado Semántico 2.0.0*, https://semver.org/lang/es/.
- react.dev, *Conditional Rendering*, https://react.dev/learn/conditional-rendering.

<a id="t-n13-4-3"></a>
### T-N13.4.3 El contrato

Marca PPS: opcional · Escenarios: E5, E4 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué tienen que compartir el contenedor nativo y el contenido para no romperse, qué cambio del puente es menor y cuál es mayor, y qué regla decide, antes de activar una versión nueva del contenido, si puede correr en el contenedor de este teléfono.

**Qué se necesita.** [T-N13.4.1](#t-n13-4-1) y [T-N13.4.2](#t-n13-4-2): el puente, el sobre, el catálogo y la declaración.

El contenedor nativo y el contenido se publican por caminos distintos y a ritmos distintos: el contenido puede cambiar varias veces por semana; el contenedor, sólo cuando sale una versión por la tienda y la persona actualiza. Lo que tienen en común, la lista de operaciones, el catálogo y la forma de viajar del sobre, es un contrato con versión propia. Esta sección explica cómo se clasifica un cambio de ese contrato, cómo el contenedor se niega a activar un contenido que no le corresponde y dónde aparece el error cuando alguien rompe el contrato sin avisar. El ejemplo es real: entre `e63fe48` y la etiqueta `v0.1.3` el puente pasó de 1.3.0 a 1.4.0, y el contenido tuvo que subir su piso.

#### 2. Definición

**¿Qué tienen que acordar dos programas que se publican por caminos distintos, uno por la tienda y otro por la red, para que uno no llame al otro con algo que no entiende?**

**Respuesta: el contrato del puente, formado por la tabla de métodos, el catálogo y el transporte, con una versión propia.**

Resuelve que un error de compatibilidad se vea antes de llegar a un teléfono: «Sin un contrato explícito, un contenido nuevo puede llamar a un método que el cascarón instalado no tiene, y el error aparece en el teléfono de alguien. Con contrato versionado e instantánea, ese error aparece en el PR» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L85-L86). El transporte es cómo viaja el sobre: el script de MAUI, la ruta local y el método `Call` ([T-N13.4.1](#t-n13-4-1)). **Qué no es:** un conjunto de interfaces de C# compartidas: «El contrato es la tabla de métodos + catálogo + transporte, serializada en `contrato.json`; no interfaces que el contenido referencia» (mismo archivo, L93). Tampoco es la versión de la app ni la del contenido: el contenedor 1.0.0 de la plantilla trae el puente 1.4.0, y el contenido va por su 1.0.0 (`Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §1).

**¿Qué cambio del puente deja andar al contenido ya publicado, y cuál obliga a separar los contenidos viejos de los nuevos?**

**Respuesta: un cambio menor suma sin quitar (método nuevo, entrada nueva del catálogo, campo opcional nuevo) y el contenido viejo sigue andando; un cambio mayor quita o cambia algo (método quitado, parámetro obligatorio nuevo, cambio de tipo o del transporte) y abre un mayor nuevo del puente.**

Resuelve qué hacer con cada cambio: el menor sube el segundo número de `versionado/puente.json` y regenera `contrato.json`; el mayor pide un «nuevo mayor del puente, índice nuevo `/canal/puente-N+1/` con su semilla, cascarón por tienda» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L165-L168). El índice es la lista firmada de versiones del contenido que publica el canal, y la semilla, la versión completa del contenido que trae la app instalada; los dos se ven en [U-N13.5](#u-n13-5). Es la misma regla del versionado semántico de [T-N13.4.2](#t-n13-4-2). Los dos cambian el contenedor, así que los dos viajan por la tienda: «toda capacidad nueva es un cambio de tienda» (`Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` en `e63fe48`, L59). La diferencia está en el contenido que ya circula: con un menor sigue andando; con un mayor, «cada contenedor nativo lee sólo el índice de su mayor del puente» y un contenido escrito para otro mayor nunca le llega (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L1041). **Qué no es:** el tamaño del cambio en líneas. Agregar un parámetro obligatorio es una línea y es mayor; agregar tres métodos son decenas de líneas y es menor. La 0.2.0 de UICascaron es un caso: sube el puente a 2.0.0, y el canal pasa a la carpeta `puente-2` («verificar: OK — dev/puente-2», `Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §11.2).

**¿Qué decide, antes de activar una versión nueva del contenido que bajó, si puede correr en el contenedor de este teléfono?**

**Respuesta: el predicado de compatibilidad, una regla del contenedor que exige tres cosas: que su puente esté dentro del rango `compatibleConPuente` del contenido, que cada `requires` esté en su catálogo y en rango, y que el WebView del teléfono alcance la versión mínima.**

Resuelve que una versión incompatible no se active nunca: si no coincide, el contenedor no la activa y sigue con la anterior. El predicado «evalúa siempre las tres dimensiones (puente, `requires`, motor), aunque la primera falle, para que el diagnóstico diga todo lo que falta» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L159-L160), y el motor mínimo nunca baja de 94, la versión del WebView de Android (L160-L161). Un **predicado** es una condición que da verdadero o falso. **Qué no es:** el saludo con el puente, que pasa después, cuando la versión ya se activó; ni la vieja idea de una «versión mínima del cascarón», `minShellVersion`, que el framework descartó por un predicado con rangos con techo (mismo archivo, L95). Y `optional` no entra en el predicado: lo resuelve la pantalla ([T-N13.4.2](#t-n13-4-2)).

**¿Cómo se entera el equipo de que alguien cambió el contrato sin subir su versión?**

**Respuesta: por la instantánea del contrato, una prueba de la compuerta que compara lo que dice el código con el archivo versionado `contrato.json`.**

Resuelve que el olvido se vea en el pedido de cambios (el PR) y no en un teléfono. La regla tiene dos rojos: «si difieren y la versión no subió → rojo; si la versión subió y no difieren → rojo» (`Demo/src/UICascaron.Core/Contracts/Puente/ContratoDelPuente.cs` en `e63fe48`, L9-L12). Una **instantánea** es una copia guardada de cómo era algo, contra la que se compara cómo es ahora. **Qué no es:** una prueba en el teléfono. La instantánea corre en la compuerta, sin emulador; que un `requires` faltante se comporte bien en un teléfono real «no se ejercitó en el dispositivo» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L1074).

```mermaid
flowchart TB
    A["1 · Antes de activar: predicado"] -->|"puente fuera de rango, falta un requires o WebView viejo"| A1["No activa: sigue la versión anterior"]
    A -->|compatible| B["Se activa y el contenido saluda: bridge.handshake"]
    B --> C["3 · El contenido: vuelve a comprobar compatibleConPuente; optional, mostrar u ocultar"]
    B --> D["2 · En cada llamada: el despachador"]
    D -->|"mayor de v distinto"| D1["-32001"]
    D -->|"método que no está"| D2["-32601"]
    D -->|"capacidad que no está"| D3["-32002"]
```

Las tres capas son las del libro del framework (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L1001-L1026): cada una atrapa un desfase distinto y en un momento distinto. La tercera, además de resolver `optional`, «vuelve a comprobar `compatibleConPuente`, porque es barato y porque el contenido pudo abrirse por otro camino» (mismo libro, L1026). Lo que deja esta sección, el criterio para clasificar un cambio y para fijar el piso de `compatibleConPuente`, es lo que usa la publicación del contenido en [U-N13.5](#u-n13-5).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | En la cuadrilla conviven teléfonos con contenedores de distintas versiones: el predicado evita activar un contenido que alguno no puede correr | C2: sin señal tampoco llega contenido nuevo; el predicado actúa cuando vuelve la señal y se baja una versión |
| E4 | La instantánea del contrato es una de las pruebas de la compuerta que se corre antes de integrar ([T-N13.7.1](#t-n13-7-1)) | C1: la misma prueba con B o con C |
| E2 | Si el alta de un activo necesita una operación nueva del puente, es un cambio menor y viaja por tienda antes que el contenido que la usa | — |
| E1, E3, E6, E7 | No aplica: no cambian el contrato entre el teléfono y su contenido | — |

**En C1.** Con B, la tarea de la historia que suma una operación lleva su clasificación (menor o mayor) en la definición de terminado. Con C, la versión del puente entra como restricción de la especificación y la instantánea es parte de su verificación contra la compuerta, como en [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5).

#### 4. Ejemplos concretos

Este tema no tiene ejemplo con id. Su ejemplo es un cambio real del contrato, leído en la historia del repositorio del framework: el paso del puente 1.3.0 al 1.4.0, entre `e63fe48` (2026-12-08) y la etiqueta `v0.1.3` (`c7b7ff4`, 2026-12-09). Con el repositorio clonado ([T-N13.4.1](#t-n13-4-1), parte 4):

```bash
git log --oneline e63fe48..v0.1.3 -- Demo/versionado/puente.json Demo/src/UICascaron.Content/declaracion-del-contenido.json
git diff e63fe48 v0.1.3 -- Demo/src/UICascaron.Core/Contracts/Puente/ContratoDelPuente.cs Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs
git show ac1a8ca -- Demo/src/UICascaron.Content/declaracion-del-contenido.json
```

**Paso 1: el puente sube un menor.** El commit `1657bc1` suma tres métodos a la tabla, `acciones.ejecutar`, `referencias.actualizar` y `referencias.get` (`TablaDeMetodos.cs` en `v0.1.3`, L97-L111), y sube la versión del puente de `1.3.0` a `1.4.0` en `ContratoDelPuente.cs` (L18) y en `versionado/puente.json`. Son métodos nuevos y no se quitó ninguno: es menor, como lo dice el propio archivo en su regla, «método nuevo, entrada nueva del catálogo, campo opcional nuevo en una respuesta → MENOR» (`TablaDeMetodos.cs` en `v0.1.3`, L9). El catálogo no cambia: los tres métodos son servicios del contenedor, no capacidades.

**Paso 2: el contenido sube su piso.** Después del paso 1, el contenido de la demo seguía declarando `"compatibleConPuente": ">=1.1.0 <2.0.0"`, aunque ya usaba lo nuevo. El siguiente commit que toca la declaración, `ac1a8ca`, que se titula «arreglos de la revisión independiente», cambia en ella una sola línea, a `">=1.4.0 <2.0.0"`; su mensaje lo dice así: «El contenido de la PoC pide >=1.4.0». El cliente del puente del contenido ya llamaba a `acciones.ejecutar` y a `referencias.*` (`Demo/src/UICascaron.Content.Kit/Red/BridgeClient.Acciones.cs` en `v0.1.3`, L9-L21). Dicho en llano: un contenido que usa lo que trajo el 1.4 no puede anunciarse compatible con contenedores 1.1, 1.2 o 1.3. Con el piso viejo, el predicado lo habría activado en un contenedor 1.3, y la primera llamada a `acciones.ejecutar` habría vuelto con «método inexistente» (-32601), según el orden del despachador de [T-N13.4.1](#t-n13-4-1); eso no se corrió en ninguna guía, es lo que dice el código.

**Paso 3: el predicado que lo usa** (`Demo/src/UICascaron.Core/Update/PredicadoDeCompatibilidad.cs` en `e63fe48`, L22-L32; igual en `v0.1.3`):

```csharp
if (!manifiesto.CompatibleConPuente.Contiene(entorno.VersionDelPuente))
    motivos.Add($"puente {entorno.VersionDelPuente} fuera de {manifiesto.CompatibleConPuente}");

foreach (var requisito in manifiesto.Capabilities.Requires)
{
    var entrada = entorno.Catalogo.FirstOrDefault(e => string.Equals(e.Id, requisito.Id, StringComparison.Ordinal));
    if (entrada is null)
        motivos.Add($"requires «{requisito.Id}»: el catálogo del cascarón no la tiene");
    else if (!requisito.Rango.Contiene(entrada.Version))
        motivos.Add($"requires «{requisito.Id}»: versión {entrada.Version} fuera de {requisito.Rango}");
}
```

Junta motivos en lugar de cortar en el primero, y `optional` no aparece. La tercera condición, el WebView, sigue en las L34-L40 del mismo archivo.

**Una corrida que muestra el piso.** En la corrida de EJ-N13.7 ([T-N13.5.3](#t-n13-5-3)), la app de la plantilla 0.1.2 informa «puente 1.4.0» y su contenido sale con `compatibleConPuente: >=1.4.0 <2.0.0` (`Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §1 y §6.1). El piso es el mismo que en `v0.1.3`: el contenido pide exactamente el puente que usa.

**Para practicar.** Clasificá estos tres cambios, todos ILUSTRATIVO: (a) sumar la entrada `location.current` al catálogo; (b) hacer obligatorio un parámetro que hoy es opcional en `documents.put`; (c) sumar una pregunta al formulario de la encuesta. Para el (c), mirá dónde vive el formulario: las encuestas viajan «como datos (definiciones con `encuestaId` y `version`)» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L37-L38). Que la instantánea quede igual después del (c) se comprueba corriendo la compuerta, como enseña [T-N13.7.1](#t-n13-7-1). Así se hizo, sobre la demo de `e63fe48` exportada dos veces con `git archive`: una copia sin tocar, como base, y otra con `definiciones/poc-formulario/v3.json`, que es la `v2.json` con `"version": 3` y una pregunta opcional más, `observaciones`, de tipo `texto`. Desde la copia con el cambio:

```bash
FC_GATE_BASE=<carpeta-de-la-copia-sin-tocar> scripts/ci-local.sh --hasta 4
cmp <carpeta-de-la-copia-sin-tocar>/src/UICascaron.Core/Contracts/contrato.json src/UICascaron.Core/Contracts/contrato.json && echo "contrato.json igual"
```

Las líneas de resultado, en la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (SDK 10.0.403), el 2026-12-09:

```text
Passed!  - Failed:     0, Passed:   194, Skipped:     0, Total:   194, Duration: 256 ms - UICascaron.Core.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   102, Skipped:     0, Total:   102, Duration: 5 s - UICascaron.Update.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    73, Skipped:     0, Total:    73, Duration: 836 ms - UICascaron.Gate.Tests.dll (net10.0)
contrato.json igual
```

La compuerta queda en verde, con la instantánea del contrato incluida, y `contrato.json` no cambia. Las pruebas de definiciones de la misma suite leen todos los `.json` de `definiciones/`, así que también revisaron la `v3.json` contra su esquema y contra la `v2` publicada. La salida completa no está en un ejemplo de la guía: este tema no tiene ejemplo con id.

#### 5. Preguntas guía

- ¿Qué cambio del puente pide un contenedor nuevo por la tienda, y cuál además separa el canal del contenido?
  - *Pista:* el segundo bloque de la parte 2.
- ¿Qué contenido no se activa en un contenedor viejo, y qué ve la persona en ese caso?
  - *Pista:* el tercer bloque de la parte 2 y el paso 3 de la parte 4.
- ¿Dónde aparece el error de un método que el contenedor no tiene: en el teléfono o en el PR?
  - *Pista:* el cuarto bloque de la parte 2 y la cita de la L85 del primero.
- Revisás un PR que suma un método al puente y deja `versionado/puente.json` igual. ¿Qué le marcás, y qué prueba lo habría frenado?
  - *Pista:* los dos rojos del cuarto bloque de la parte 2.
- Tu contenido empieza a usar una operación que llegó en el puente 1.4. ¿Qué piso ponés en `compatibleConPuente`?
  - *Pista:* el paso 2 de la parte 4.
- ¿Cuándo no aplica? Cuando el cambio es sólo del contenido o de los datos (una pantalla, una etiqueta, una pregunta de la encuesta): el contrato no se toca y no hay versión del puente que subir.
  - *Pista:* el ejercicio (c) de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Sumar un método y no subir la versión del puente | Sumar el método, clasificar el cambio, subir la versión y regenerar `contrato.json` |
| `compatibleConPuente` con un piso más bajo que el puente que el contenido usa | El piso es el puente mínimo que de verdad usa el contenido (paso 2 de la parte 4) |
| Quitar un método «que nadie usa» como cambio menor | Quitar es mayor, aunque nadie lo use hoy |
| Un rango sin techo, `>=1.4.0` | `>=1.4.0 <2.0.0` |

La segunda fila es la pregunta del libro del framework, «¿El piso del rango es el puente mínimo que de verdad usás?» (`MAUI-Framework-Developer-Guide.md` en `e63fe48`, L1084).

**Antipatrones.** Medir un cambio por su tamaño en líneas; regenerar `contrato.json` para que la prueba pase sin clasificar el cambio; confiar en que «todos actualizaron la app».

**Puntos clave.**
- El contrato es tabla de métodos, catálogo y transporte, con versión propia.
- Menor suma sin quitar y el contenido viejo sigue andando; mayor quita o cambia, y abre un canal por mayor.
- El predicado decide antes de activar: puente en rango, cada `requires` presente y en rango, WebView suficiente.
- La instantánea pone el error en el PR, no en un teléfono.

#### 7. Anexo

Los campos del contrato de `Plantilla-Capacidad-Del-Puente.md`; los de la declaración se comentan en [T-N13.4.2](#t-n13-4-2), parte 7, y la clase de acción en [T-N13.6.4](#t-n13-6-4).

| Campo | Pregunta que lo completa |
| --- | --- |
| Versión del puente y clase del cambio | ¿El cambio suma sin quitar (menor) o quita o cambia algo (mayor)? ¿A qué versión pasa `versionado/puente.json`? |
| Piso de `compatibleConPuente` del contenido | ¿Cuál es el puente mínimo que de verdad usa el contenido después del cambio? |
| Prueba del contrato | ¿La instantánea quedó en rojo antes de regenerar `contrato.json`, y en verde después? |

La plantilla del framework de la que sale este anexo pregunta lo mismo en sus comentarios: «¿Alguno es obligatorio nuevo? Entonces es MAYOR», «¿Sólo agrega campos opcionales? Entonces es MENOR» y «¿La instantánea quedó en rojo antes de regenerarla?» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L263-L269).

**Lista de verificación.**
- [ ] El cambio está clasificado como menor o mayor con la regla de la parte 2.
- [ ] `versionado/puente.json`, la versión del código y `contrato.json` dicen lo mismo.
- [ ] El piso de `compatibleConPuente` es el puente mínimo que el contenido usa.
- [ ] Si es mayor: hay canal nuevo por mayor y contenedor nuevo por tienda.
- [ ] La instantánea se vio en rojo antes de regenerarla.

**Fuentes.**
- UICascaron, `e63fe48`: `02-Cascaron-Puente-Y-Capacidades.md` (L37-L38, L85-L86, L93, L95, L159-L161, L165-L168, L263-L269), `MAUI-Framework-Developer-Guide.md` (L1001-L1026, L1041, L1074, L1084), `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (L59), `ContratoDelPuente.cs` (L9-L12), `Demo/src/UICascaron.Core/Update/PredicadoDeCompatibilidad.cs` (L22-L40); commits `1657bc1` y `ac1a8ca`; etiqueta `v0.1.3` (`c7b7ff4`): `TablaDeMetodos.cs` (L9, L97-L111), `ContratoDelPuente.cs` (L18), `versionado/puente.json`, `declaracion-del-contenido.json` (L2), `Demo/src/UICascaron.Content.Kit/Red/BridgeClient.Acciones.cs` (L9-L21).
- `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, plantilla 0.1.2): §1 y §6.1.

<a id="t-n13-4-4"></a>
### T-N13.4.4 Cámara, audio y GPS

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.13 (AC, parcial)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué funciones del teléfono pide la captura de un hallazgo, cuáles ofrece hoy el contenedor nativo de UICascaron y cuáles no, y cómo se escribe una pantalla que usa la cámara sin depender de ella.

**Qué se necesita.** [T-N13.4.1](#t-n13-4-1) a [T-N13.4.3](#t-n13-4-3): el puente, el catálogo, la declaración y el contrato; y [T-N13.2.2](#t-n13-2-2), los permisos que se declaran por tienda.

El caso pide más que una foto: una observación de campo con varias fotos, un video panorámico, notas de voz que se agregan después y el lugar donde se registró. En la versión que instala el lector, la `v0.5.3`, el catálogo del contenedor nativo trae cuatro capacidades, y de ellas sólo la cámara produce evidencia. Esta sección enseña la cámara con lo que corrió y nombra lo demás como A CONSTRUIR, con la fuente que muestra que falta.

#### 2. Definición

**¿Qué capacidad nueva pide la captura?** Las cuatro preguntas de esta parte la responden por pasos: qué hay hoy, cómo se usa la cámara, qué pasa si falla y qué falta.

**¿Qué funciones del teléfono le ofrece hoy el contenedor nativo a una pantalla del contenido?**

**Respuesta: las cuatro entradas del catálogo: `device.info` 1.0.0, `network.status` 1.1.0, `auth.session` 2.1.0 y `camera.capture` 1.0.0.**

Están en `Demo/src/UICascaron.Core/Contracts/Puente/CatalogoDeCapacidades.cs` en `v0.5.3` (L38, L42, L58 y L68-L70). Resuelve qué puede pedir la pantalla sin esperar una versión nueva de la app. **Qué no es:** una lista que el contenido pueda ampliar. «Una capacidad nueva del teléfono es un cambio de tienda»: va en el contenedor nativo y en el catálogo (`KMAUI` en `v0.5.3`, L51), como se vio en [T-N13.2.2](#t-n13-2-2).

**¿Cómo saca una foto una pantalla del contenido?**

**Respuesta: con `camera.capture {maxLado, calidad}`, y la foto completa nunca cruza el puente: queda en el contenedor nativo, y la pantalla la nombra por su `id`.**

`maxLado` va de 256 a 4096 (1600 por defecto) y `calidad`, de 30 a 95 (80). La respuesta trae el `id`, el tipo, el tamaño y una miniatura de 32 KB como mucho, y `camera.discard {id}` borra una foto que no se adjuntó (`02-Cascaron-Puente-Y-Capacidades.md` en `v0.5.3`, §2.9, L255-L258). El permiso `CAMERA` «se pide en el uso con su motivo y nunca al instalar» (`CatalogoDeCapacidades.cs`, L61), y el manifiesto lo declara junto con `WRITE_EXTERNAL_STORAGE`, que sólo existe hasta Android 12 (`Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` en `v0.5.3`, L19-L20). La foto va en `envio.fotos`, dentro del envío del formulario, y la fila queda `Enviada` sólo cuando llegaron todas (§2.9, L275-L279). **Qué no es:** una foto con ubicación. El contenedor nativo le quita los metadatos que pueden llevarla (L268-L270).

| Lo que pasa | Lo que responde `camera.capture` |
| --- | --- |
| La persona cancela | `{foto: null}`, sin error |
| Permiso negado, esta vez o para siempre | -32003, con «Podés volver a intentarlo» o con el camino a Ajustes |
| Teléfono sin cámara | -32002 |
| `maxLado` o `calidad` fuera de rango | -32602 |
| App bloqueada | -32005 |

La tabla es la del mismo archivo (L260-L266).

**¿Qué hace la pantalla si la cámara no está o falla?**

**Respuesta: la declara en `optional`, y sin ella o con cualquier falla el hallazgo se registra igual, sin foto.**

Resuelve que un teléfono con un contenedor viejo, o sin cámara, no deje a la cuadrilla sin registrar: es la regla de `optional` de [T-N13.4.2](#t-n13-4-2) aplicada a la evidencia.

**¿Qué de lo que pide el caso no está todavía?**

**Respuesta: todo lo que no es la foto.** No hay entrada del catálogo ni permiso en el manifiesto para eso; el manifiesto declara cinco permisos, y ninguno es del micrófono, de la ubicación ni de la vibración (`AndroidManifest.xml`, L16-L20).

| Lo que pide el caso | En la `v0.5.3` | Estado en esta guía |
| --- | --- | --- |
| Una foto por observación | `camera.capture` 1.0.0 y `camera.discard` | Corrida en el navegador con el puente simulado (EJ-N13.13); el permiso, en un teléfono |
| Varias fotos, vista previa, recuperar la captura si Android cierra la app | Anunciadas para la 0.6.0, que no tiene etiqueta publicada | No corrido con esta guía |
| Video de hasta 20 s y notas de voz | Sin capacidad ni permiso de micrófono | A CONSTRUIR |
| Ubicación del hallazgo y GPS continuo | Sin capacidad; `navigator.geolocation` prohibido para el contenido | A CONSTRUIR |
| Vibración y sonido de aviso | Sin capacidad | A CONSTRUIR |
| Geocercas y teselas sin señal | El canal lleva el contenido y las definiciones; `documents.put` guarda sólo JSON | A CONSTRUIR |

La prohibición está en el documento del puente: «Prohibidas para el contenido: toda capacidad pasa por el puente, y la compuerta lo prueba» (`02-Cascaron-Puente-Y-Capacidades.md` en `v0.5.3`, L104). El conocimiento de MAUI lo dice del mismo modo: «Audio, GPS y subida de archivos grandes. No están en el catálogo del puente de la demo» (`KMAUI` en `v0.5.3`, L251). `documents.put` tiene un solo campo de datos, `json` (`TablaDeMetodos.cs` en `v0.5.3`, L45-L48). La subida de archivos grandes es de [T-N13.8.4](#t-n13-8-4), y el hallazgo que sale sin ubicación, de [T-N13.8.1](#t-n13-8-1).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La foto del hallazgo, opcional, y la lista de lo que la captura todavía no puede pedir | C2: sin señal la foto queda en el teléfono, con su fila; sale cuando vuelve la red ([U-N13.6](#u-n13-6)) |
| E1, E2, E3, E4, E6, E7 | No aplica: no capturan evidencia en el teléfono | — |

**En C1.** Con B, el criterio de la historia dice qué ve la persona sin cámara, por ejemplo «sin cámara, el botón no aparece» (ILUSTRATIVO). Con C, la spec pone `camera.capture` como capacidad opcional y lo que falta como fuera de alcance, como en [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5).

#### 4. Ejemplos concretos

**EJ-N13.13 · Ubicación y foto** (AC, parcial; `Ejemplos/07-Movil/EJ-N13.13-Ubicacion-Y-Foto/`). Corre en el navegador, con el puente simulado de la demo y su parámetro `?camara=1`, que suma la cámara al catálogo; `?camaraFalla=` imita cinco casos de la tabla de la parte 2 (`cancelar`, `negar`, `negarSiempre`, `sincamara` y `bloqueada`); el de parámetros fuera de rango, -32602, no lo imita. No es el teléfono. Desde la carpeta `Demo` de un clon de UICascaron, con `EJ` apuntando a la carpeta del ejemplo:

```bash
git checkout -q v0.5.3
scripts/contenedor.sh bash -c 'dotnet publish src/UICascaron.Content -c Release -o salida/ej-n13-13/v1'
docker run --rm --ipc=host -u "$(id -u):$(id -g)" -e HOME=/tmp \
  -e PLAYWRIGHT_BROWSERS_PATH=/ms-playwright -e PLAYWRIGHT_CORE=/tmp/npm/node_modules/playwright-core \
  -e V1=/demo/salida/ej-n13-13/v1/wwwroot -e SIM=/demo/src/UICascaron.Content/Testing/puente-simulado.js \
  -e DEFINICIONES=/demo/definiciones -e DECLARACION=/demo/src/UICascaron.Content/declaracion-del-contenido.json \
  -e SALIDA=/salida -v "$PWD":/demo:ro -v "$EJ":/ejemplo:ro -v "$PWD/salida/ej-n13-13":/salida \
  mcr.microsoft.com/playwright:v1.62.1-noble \
  bash -c 'npm install --silent --ignore-scripts --prefix /tmp/npm playwright-core@1.62.1 && node /ejemplo/ubicacion-y-foto.mjs'
```

Las líneas de resultado, el 2026-12-20 (`SALIDA.md`, §1, «Salida completa»):

```text
OK    Declaración: camera.capture está en «optional», no en «requires»
OK    Sin camera.capture en el catálogo: no hay «Agregar foto» y el formulario sigue
OK    camera.capture con {"maxLado":1600,"calidad":80}
OK    Registrado con envio.fotos = ["foto-sim-1"]
OK    Ubicación: el contenido no llamó a navigator.geolocation (0 llamadas); el registro sale sin ella
OK    camaraFalla=negar: campo «Sin permiso para usar la cámara, no se puede sacar la foto. Podés volver a intentarlo.»; registrado sí, envio.fotos null
13 comprobaciones OK, 0 fallas
```

Cancelar no es un error: el campo queda «(sin aviso)» y el registro sale sin foto. Las otras tres (negada para siempre, sin cámara y app bloqueada) dan lo mismo que la negada: el texto del contenedor en el campo y el registro sin foto. Las capturas `capturas/01-foto-agregada.png` y `02-camara-bloqueada.png` muestran la miniatura y el aviso. La ubicación queda A CONSTRUIR: el ejemplo comprueba que no se pide y no la simula.

**En un teléfono.** Con la 0.5.3, en un Android 13, se vio el pedido del permiso: el diálogo del sistema, «No permitir», la explicación del contenedor antes del segundo pedido («Ahora no» y «Continuar») y la cámara abierta y cancelada (`Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/SALIDA.md`, §9.2, pasos 7 a 10). La primera vez, con la cámara abierta, el sistema cerró la app por falta de memoria, y al volver arrancó en frío (§9.5): es lo que la recuperación anunciada para la 0.6.0 viene a resolver. Una foto sacada y enviada desde el teléfono queda SIN VERIFICAR.

**Para practicar.** Sobre la declaración de [T-N13.4.2](#t-n13-4-2), decidí dónde va cada pedido de esta pantalla ILUSTRATIVA: «foto del bache», «ubicación del bache», «nota de voz». Para cada uno, la respuesta es `requires`, `optional` o «no existe todavía: la pantalla no lo ofrece».

#### 5. Preguntas guía

- ¿Por qué la foto va en `optional` y no en `requires`?
  - *Pista:* el tercer bloque de la parte 2 y la línea «Sin camera.capture en el catálogo» de la parte 4.
- ¿Por qué la ubicación no puede salir de la foto?
  - *Pista:* el «qué no es» del segundo bloque de la parte 2.
- Un compañero propone usar `navigator.geolocation` «hasta que el contenedor traiga el GPS». ¿Qué le contestás, y qué prueba lo frena?
  - *Pista:* la cita de la L104 en la parte 2.
- ¿Qué hace falta para que la app grabe notas de voz: una versión nueva del contenido o una de la app?
  - *Pista:* el primer bloque de la parte 2.
- ¿Cuándo no aplica? Cuando la pantalla no produce evidencia del teléfono: un listado, una consulta o el panel de la guía 1.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La foto en `requires`: en un contenedor sin cámara, esa versión del contenido no se activa | La foto en `optional`, y sin ella el hallazgo se registra igual |
| La pantalla pide la ubicación al navegador | La pantalla registra sin ubicación y lo dice; la ubicación espera su capacidad (A CONSTRUIR) |
| Decir «la app graba video» porque el caso lo pide | Separar lo corrido (la foto), lo anunciado (0.6.0, no corrido) y lo que falta (A CONSTRUIR) |

**Antipatrones.** Tratar `{foto: null}` como un error; mostrar la miniatura como si fuera la foto enviada; pedir el permiso de la cámara al abrir la app.

**Puntos clave.**
- En la `v0.5.3`, de lo que pide el caso, sólo la cámara es una capacidad del puente.
- La foto se queda en el contenedor nativo y viaja en el envío; la pantalla maneja su `id` y su miniatura.
- Cada falla de la cámara deja el registro sin foto; los errores, con el texto del contenedor, y cancelar, sin aviso.
- Audio, video, ubicación, vibración y teselas sin señal están A CONSTRUIR: cada uno es una capacidad nueva y, por eso, una versión nueva de la app.

#### 7. Anexo

**Lista de verificación de una pantalla con cámara.**
- [ ] `camera.capture` está en `optional`, y sin ella la pantalla esconde «Agregar foto».
- [ ] Cada una de las cinco respuestas de la parte 2 deja el registro sin foto; los errores muestran el texto del contenedor, y cancelar, ningún aviso.
- [ ] Una foto que no se adjuntó se borra con `camera.discard`.
- [ ] La pantalla no llama a `navigator.geolocation` ni a `getUserMedia`.
- [ ] Lo que la pantalla no puede pedir está escrito como fuera de alcance, no simulado.

**Fuentes.**
- UICascaron, etiqueta `v0.5.3` (`48fd43b`), https://github.com/UICascaron-Framework/UICascaron: `02-Cascaron-Puente-Y-Capacidades.md` (L104, §2.9 L253-L281), `Demo/src/UICascaron.Core/Contracts/Puente/CatalogoDeCapacidades.cs` (L38, L42, L58, L61-L70), `Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` (L45-L48, L85, L91), `Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml` (L16-L20), `KMAUI` (L51, L251).
- `Ejemplos/07-Movil/EJ-N13.13-Ubicacion-Y-Foto/` (`README.md` y `SALIDA.md` §1, corrida del 2026-12-20) y `Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/SALIDA.md` (§9.2 y §9.5) del repositorio de guías.

<a id="u-n13-5"></a>
## U-N13.5 Actualizar sin tienda: OTA firmada con vuelta atrás

Marca PPS: opcional

**Qué es.** Las pantallas de la app de captura cambian más seguido que la app que se instala por la tienda: una pregunta nueva, un texto corregido, un botón que falta. UICascaron las hace llegar por un canal propio, sin pasar por la tienda, como una actualización OTA ([T-N13.1.2](#t-n13-1-2)). Eso abre tres problemas que esta unidad resuelve: que la pantalla no cambie mientras alguien está registrando un hallazgo, que el teléfono pueda saber que la versión nueva la publicó quien tiene derecho a publicarla, y que una versión rota no deje a la cuadrilla sin app en el camino. Los tres se resuelven con tres reglas del framework, «bajar no es aplicar», «nada sin firma» y «hacia adelante», y con una vuelta atrás que el teléfono hace solo.

**Para quién.** El practicante que va a publicar versiones del contenido de la app de captura del caso: el escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», en el contexto C2, la rama «captura MAUI sin conexión». Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos); C1 es el método, tradicional (B) o con SDD (C). También le sirve a quien revisa la publicación de un compañero: la plantilla de esta unidad es una lista que se revisa.

**Qué deja.** Publicar y firmar una versión del contenido, ver cómo la verificación la rechaza cuando el índice o el paquete se tocan después de firmar, verla activarse en el próximo arranque en frío y ver que el teléfono vuelve solo a la versión anterior si la nueva no confirma «Listo». El artefacto es la publicación registrada con `Plantilla-Publicacion-De-Contenido.md` ([T-N13.5.3](#t-n13-5-3), parte 7). Se comprueba sólo por identificación: respondiendo la pregunta identificadora de cada tema. El ejercicio de la firma, con el rojo visto, es práctica y no ejercita un punto de la definición de terminado del Plan de Trabajo de la PPS.

**Qué hay que saber antes.**
- [U-N13.3](#u-n13-3) (esta guía, «El contenido»): qué se publica cuando se publica el contenido, la carpeta `wwwroot` sin AOT ([T-N13.3.4](#t-n13-3-4)), y cómo la sirve el contenedor nativo desde el disco ([T-N13.3.3](#t-n13-3-3)).
- [T-N13.1.2](#t-n13-1-2) (esta guía): qué es el canal y qué viaja por él; y [T-N13.2.4](#t-n13-2-4): qué es un arranque en frío.
- Para correr los ejercicios en un contenedor Docker: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) («Contenedores, imágenes, volúmenes») y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) («Entorno fijado»), del complemento de Entorno. Sólo para correrlos: el tema no depende de Docker.
- La firma digital no se da por sabida: se enseña aquí, en [T-N13.5.4](#t-n13-5-4).
- Levantar un emulador Android y usar `adb`, la herramienta de línea de órdenes que habla con él, para los ejemplos de [T-N13.5.1](#t-n13-5-1) y [T-N13.5.3](#t-n13-5-3): se da por sabido, porque ninguna unidad del temario lo enseña.

**Temas.** [T-N13.5.1 Bajar no es aplicar](#t-n13-5-1) · [T-N13.5.4 Firmar y verificar: clave privada, clave pública y hash](#t-n13-5-4) · [T-N13.5.2 Nada sin firma](#t-n13-5-2) · [T-N13.5.3 Hacia adelante y vuelta atrás](#t-n13-5-3)

T-N13.5.4 va antes de T-N13.5.2 a propósito: para entender por qué el teléfono no acepta nada sin firma hay que saber antes qué es una firma.

**Versiones y fuentes de este capítulo.** Los conceptos se leen en UICascaron, repositorio público `UICascaron-Framework/UICascaron`, commit `e63fe48`: la guía del desarrollador (`DG`), el libro del framework (`MFG`) y el capítulo de la actualización sin tienda (`T01`). El framework está en borrador: cada nombre y cada fragmento de código vale «en `e63fe48`» y se lee por su concepto. Las corridas usan la app que genera la plantilla de UICascaron, etiqueta `v0.1.3` (commit `c7b7ff4`), salvo el recorrido v1 → v2 de [T-N13.5.1](#t-n13-5-1), que se corrió con la `v0.1.2` (commit `fc9615f`). EJ-N13.7 se corrió de nuevo, de v1 a v2 y la vuelta atrás, con la `v0.1.5` (commit `492255b`), el 2026-12-11. El lector instala la `v0.5.3` (commit `48fd43b`); antes instalaba la `v0.2.0` (commit `252f9ca`), con la que corrió de nuevo EJ-N13.6, el 2026-12-18. EJ-N13.6 corrió otra vez con la `v0.5.0`, el 2026-12-19, con el mismo resultado (`SALIDA.md` §8), y de la 0.5.0 a la 0.5.3 sus herramientas no cambian (`git diff v0.5.0 v0.5.3 -- Demo/tools Demo/scripts/guion.sh Demo/scripts/contenedor.sh`: vacío). EJ-N13.7 corrió con la `v0.5.3` en un teléfono Android 13 (arm64, WebView 159), el 2026-12-19: de v1 a v2 y la vuelta atrás (`SALIDA.md` §9). Los ejemplos que corrieron con la 0.1.5, la 0.1.3 o la 0.1.2 quedan como corrieron, con su versión dicha. Todo se compiló dentro de la imagen de compilación del framework, `fc-demo-build:f327f6144f9b`, con el SDK de .NET 10.0.400 (la receta de la imagen es la misma en la `v0.1.5`); hasta la 0.1.5, el teléfono es un emulador Android 13 (API 33, x86_64) con el WebView 109.0.5414.123. Más adelante se dicen en forma corta: «la `v0.1.3`, en la imagen del framework».

<a id="t-n13-5-1"></a>
### T-N13.5.1 Bajar no es aplicar

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.7 (E\*: v1 → v2 con la plantilla `v0.1.2`; «current / previous» después de v2, con la `v0.1.3`; 2026-12-09; de nuevo con la `v0.1.5`, 2026-12-11)

#### 1. Resumen ejecutivo

**Qué se aprende.** Cuándo empieza a correr una versión del contenido que el teléfono ya bajó, dónde espera mientras tanto y cómo se ve, en la pantalla de diagnóstico de la app, qué versión está activa y cuál queda de reserva.

**Qué se necesita.** Qué es el canal ([T-N13.1.2](#t-n13-1-2)) y qué es un arranque en frío ([T-N13.2.4](#t-n13-2-4)). Para reproducir el ejemplo, Docker, `adb` y un emulador Android.

Una persona de la cuadrilla está registrando un hallazgo y, en ese momento, aparece en el canal una versión nueva de las pantallas. Si el teléfono cambiara la pantalla en ese instante, el formulario a medio llenar quedaría en el aire, o la mitad del trabajo se haría con una versión y la otra mitad con otra. UICascaron separa dos momentos que en otras apps van juntos: **bajar**, que pasa en segundo plano y no cambia nada de lo que se ve, y **aplicar**, que pasa recién la próxima vez que la app se abre con su proceso cerrado. Esta sección muestra los dos momentos en una corrida real, en un emulador, y la pantalla «Diagnóstico» de la app, que dice qué versión está activa, cuál quedó de reserva y cuál espera. El artefacto que deja, el estado de las versiones del teléfono, es el que usa la sección siguiente para preguntar quién garantiza que la versión que espera es legítima ([T-N13.5.4](#t-n13-5-4)).

#### 2. Definición

**¿Cuándo empieza a correr lo que se bajó?**

**Respuesta: recién en el próximo arranque en frío, antes de mostrar nada; mientras tanto, el teléfono la baja en segundo plano, la verifica y la deja esperando, aunque alguien esté usando la app.**

Resuelve que la pantalla no cambie debajo de los dedos de quien captura: durante una corrida de la app, la versión es una sola. La guía del framework lo pone como la primera de sus reglas que no se negocian: «**Bajar no es aplicar.** Lo nuevo se baja en segundo plano y se activa en el próximo arranque en frío (la app se abre con su proceso cerrado), antes de mostrar» (`DG`, L173-L174). **Qué no es:** actualizar mientras se captura, ni recargar en caliente la pantalla que se está viendo: «Nunca se activa en caliente» (`MFG`, L652). Tampoco es volver a la app desde las recientes: eso no cierra el proceso, y no es un arranque en frío ([T-N13.2.4](#t-n13-2-4)).

**¿Dónde queda lo que se bajó y se verificó, hasta que llegue su arranque?**

**Respuesta: en *staging*, un directorio aparte, donde espera una sola versión a la vez.**

Resuelve que lo nuevo esté listo en el disco sin tocar lo que se muestra: «Directorio donde la versión bajada y verificada espera su activación. Hay una sola a la vez» (`MFG`, L612). La consulta en segundo plano «baja el paquete a `staging/` y verifica firma y hash. Nunca activa nada» (`MFG`, L284-L285). **Qué no es:** la versión activa. Una versión en *staging* no se ve; si el teléfono se apaga, sigue ahí y se activa en el próximo arranque.

**¿Cómo sabe el teléfono qué versión mostrar, y a cuál puede volver si la nueva falla?**

**Respuesta: por el puntero, un archivo que guarda dos versiones, `current` (la que se muestra) y `previous` (la anterior, de reserva), y es la única fuente de verdad sobre qué se muestra.**

Resuelve que la decisión de qué mostrar no dependa de mirar carpetas: el puntero es el «archivo con `current`, `previous`, `pendiente` y `CargasSinListo`. Es la única fuente de verdad sobre qué versión se muestra» (`MFG`, L613). Al activar una versión nueva, la que estaba en `current` pasa a `previous`: «El teléfono guarda dos versiones, `current` y `previous`» (`MFG`, L288-L289). Los campos `pendiente` y `CargasSinListo` son de la vuelta atrás y se enseñan en [T-N13.5.3](#t-n13-5-3). **Qué no es:** la lista de versiones del canal. El servidor retiene al menos tres paquetes firmados por canal y mayor del puente (`MFG`, L774); el teléfono, sólo dos.

```mermaid
sequenceDiagram
    participant P as Quien publica
    participant K as Canal
    participant T as Teléfono (contenedor nativo)
    participant V as Pantalla (contenido)
    Note over T,V: arranque 1: se muestra 1.0.0
    P->>K: publica y firma 1.1.0
    Note over T,V: arranque 2: consulta y deja 1.1.0 en staging
    T->>K: consulta en segundo plano
    K-->>T: índice firmado y paquete 1.1.0
    T->>T: verifica y deja 1.1.0 en staging
    Note over V: sigue mostrando 1.0.0
    Note over T,V: arranque 3, en frío: activa, antes de mostrar
    T->>T: current = 1.1.0, previous = 1.0.0
    T->>V: carga 1.1.0
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Un hallazgo que se está registrando se termina con la misma versión con que se empezó: la nueva se aplica en el próximo arranque en frío | C2: la consulta al canal necesita red; activar lo que ya está en *staging* pasa en el arranque, antes de mostrar (`MFG`, L284-L287). Lo que se muestra es siempre `current` |
| E2 | El alta de un activo desde la app tampoco cambia de pantalla a mitad de camino | C5: un dato «pendiente de subir» no depende de la versión del contenido; lo envía el contenedor nativo ([U-N13.6](#u-n13-6)) |
| E4 | Quien demuestra la app en otra computadora ve el cambio de versión con dos arranques en frío y lo comprueba en «Diagnóstico» | — |
| E1 | No aplica: los tramos que la app baja son datos, no una versión del contenido; viajan por otro camino ([U-N13.6](#u-n13-6)) | — |
| E3, E6, E7 | No aplica: la edición en QGIS, la revisión en oficina y el descenso del problema a las tareas no pasan por el teléfono | — |

En C1, con SDD (C), «la versión nueva se activa en el próximo arranque en frío» puede entrar en la especificación como criterio verificable, y se verifica con el recorrido de la parte 4.

#### 4. Ejemplos concretos

**EJ-N13.7 (E\*).** Demuestra que la app baja una versión nueva del contenido sin mostrarla, la deja en *staging* y la activa en el arranque en frío siguiente, sin reinstalar nada; y que, después del cambio, la versión anterior queda como `previous`. Es el ejercicio 9 de `DG` («El recorrido v1 → v2 en un dispositivo», L410-L430), adaptado a la app de la plantilla: como la plantilla no trae una versión 2, la versión 2 es una línea agregada a mano. Precondiciones: Docker, `adb`, un emulador Android x86_64 con API 33 que pueda llegar a tu máquina por el nombre que va en la URL del canal, o un teléfono por USB en la máquina del receptor, con `adb reverse` (`SALIDA.md` §9.3) (`dotnet new` también corre en el contenedor de compilación) y un token de GitHub con permiso `read:packages` para bajar los paquetes de UICascaron (ese acceso, SIN VERIFICAR: [T-N13.1.2](#t-n13-1-2)). Resultado esperado: en el segundo arranque la pantalla sigue en 1.0.0 y la versión 1.1.0 queda en *staging*; en el tercero se ve 1.1.0, y «Diagnóstico» (desde la 0.5.1, en el menú ⋮ de la cabecera) muestra 1.1.0 como `current` y 1.0.0 como `previous`. Dónde: `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` (§2, §3 y §6) y las capturas `capturas/1-v1.png` a `capturas/4-v2.png` (plantilla `v0.1.2`, 2026-12-09); `SALIDA.md` §7 y las capturas `capturas/0.1.3-1-v1.png` y `capturas/0.1.3-2-v2-current-previous.png` (plantilla `v0.1.3`, 2026-12-09); `SALIDA.md` §8 y las capturas `capturas/0.1.5-1-v1.png` y `capturas/0.1.5-2-v2-current-previous.png` (plantilla `v0.1.5`, 2026-12-11); `SALIDA.md` §9 y las capturas `capturas/0.5.3-telefono-1-splash.png` a `capturas/0.5.3-telefono-10-fallida-current-previous.png` (plantilla `v0.5.3`, en un teléfono, 2026-12-19).

La app se crea, se publica su v1 con la semilla y se instala con las órdenes de `SALIDA.md` §8.3, pasos 1 a 5, las de la plantilla `v0.1.5` (las de §3 son las de la `v0.1.2`, con la que se tomaron las capturas 1 a 4, y las de §7.3, las de la `v0.1.3`; con la `v0.5.3`, las de §9.3, que cambian la versión de la plantilla, `UICascaron.Templates@0.5.3`, y con un teléfono por USB suman `adb reverse tcp:18750 tcp:18750` y `FC_URL_CANAL=https://localhost:18750`): la plantilla y la app con `bash scripts/contenedor.sh`, claves, `publicar v1`, `firmar`, `semilla`, `verificar`, el certificado de demostración, el receptor y el APK (el archivo instalable de una app de Android). El receptor didáctico es la herramienta local `uicascaron-receptor` de la app, que se levanta con `bash scripts/guion.sh servir`, sirve el canal y recibe los envíos de la app; con la `v0.1.3` se levantaba desde el repositorio del framework (`Demo/tools/UICascaron.Receptor`). El receptor de EJ-N13.14 ([T-N13.6.3](#t-n13-6-3)) es otro. Hasta la 0.3.0, el guion usaba nombres fijos en Docker (`fc-demo-receptor`); desde la 0.3.1, si dos personas corren la app en el mismo Docker, cada una elige su `FC_PREFIJO` (por defecto `fc-demo`: `servir` crea `$FC_PREFIJO-receptor` y `apk` guarda la llave de firma en `$FC_PREFIJO-keystore`), y con `FC_SESION` el guion no borra un contenedor de otra persona: corta y propone otro prefijo (`Demo/scripts/guion.sh` en `v0.5.3`, L75-L78 y L82-L90). Con la `v0.1.3`, además, `dotnet new install` y `dotnet new` iban en una sola llamada al contenedor, porque la plantilla instalada se perdía al terminar; la `v0.1.5` guarda el HOME del contenedor en el volumen `fc-home`, y van en dos llamadas. Lo nuevo de esta sección empieza después. La versión 2, «el menor siguiente» de `versionado/contenido.json` (1.1.0), es esta línea, que escribís a mano en `src/GuiaMovil.Content/Pages/Inicio.razor`, antes de `<section class="fc-tarjeta">`:

```razor
<p class="fc-novedad" data-testid="novedad-v2"><strong>Novedad de la versión 2:</strong> esta línea llegó por el canal, firmada, sin pasar por la tienda.</p>
```

Con el receptor encendido, se publica y se firma:

```bash
bash scripts/guion.sh publicar v2
bash scripts/guion.sh firmar
bash scripts/guion.sh verificar
```

Y cada arranque se hace en frío: primero se cierra el proceso y después se abre la app.

```bash
adb shell am force-stop com.ejemplo.guiamovil
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"
sleep 45
adb exec-out screencap -p > captura.png
adb logcat -d -v time | grep -E 'I/FC|FC-MARCA|AndroidRuntime'
```

`am force-stop` cierra el proceso de la app; sin él, `am start` sólo la trae al frente y no hay arranque en frío. `logcat` es el registro del teléfono, y `I/FC` es la etiqueta con que escribe el contenedor nativo de UICascaron.

Lo que salió, en extracto (`SALIDA.md` §6.4 y §6.5). Después de publicar v2, el índice ofrece las dos versiones: «firmar: … contenido: [1.0.0+local, 1.1.0+local]». En el segundo arranque la pantalla sigue diciendo «Contenido 1.0.0+local» (`capturas/2-llega-v2-sigue-v1.png`), y el registro dice:

```text
t=34145ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
t=35560ms puente Listo(1.0.0+local)
```

La pantalla «Diagnóstico» del contenedor nativo (hasta la 0.5.0, el botón «Diagnóstico» de la barra nativa; desde la 0.5.1 no hay barra nativa y se abre desde el menú ⋮ de la cabecera, su primera opción: `capturas/0.5.3-telefono-3-menu-diagnostico.png`), en su sección «Actualizador», muestra «current / previous: 1.0.0+local / —» y «En staging: 1.1.0+local» (`capturas/3-v2-en-staging.png`). En el tercer arranque, antes de mostrar nada:

```text
t=4494ms actualizador: activada 1.1.0+local (desde staging)
t=4591ms arranque: ContenidoListo 1.1.0+local
```

y la pantalla dice «Contenido 1.1.0+local», con la novedad (`capturas/4-v2.png`). En las capturas de la `v0.1.2`, la barra superior dice «UICascaron»; con la `v0.1.3` muestra el nombre de la app, y con la `v0.1.5` toma el color de los tokens de estilo (`tokens.css`). Con la `v0.5.3` no hay barra nativa: arriba va sólo la cabecera del contenido, de un renglón, con el emblema, el nombre de la app, el punto de la red, la cifra de lo pendiente y el menú ⋮; por debajo de 600 px de ancho la versión ya no va en la cabecera y se lee en la página («Contenido 1.0.0+local sobre el puente 2.3.0»), en «Versiones» y en «Diagnóstico» (`capturas/0.5.3-telefono-2-inicio.png` y `capturas/0.5.3-telefono-5-v2.png`; `app.css` en `v0.5.3`, L557-L569).

**Después del cambio, con la `v0.1.3` y la `v0.1.5`.** La misma secuencia, corrida con la plantilla `v0.1.3` y otra vez con la `v0.1.5`, dejó en «Diagnóstico» lo que la corrida de la `v0.1.2` no capturó, igual en las dos (`capturas/0.1.3-2-v2-current-previous.png` y `capturas/0.1.5-2-v2-current-previous.png`), y lo mismo en el teléfono con la `v0.5.3` (`capturas/0.5.3-telefono-6-v2-current-previous.png`):

```text
current / previous: 1.1.0+local / 1.0.0+local
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: ninguna
```

La 1.0.0 no se borró: quedó como `previous`, el lugar al que el teléfono puede volver. Con la `v0.1.3`, la app recién creada traía sus guiones sin permiso de ejecución, y antes de la primera orden iba `chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh` (`EJ-N13.6-Firmar-Y-Romper/SALIDA.md` §5, H1). Con la `v0.1.5` siguen naciendo así (`ls -l scripts/`: `-rw-r--r--`), y `scripts/contenedor.sh`, llamado antes que `guion.sh`, falla con «Permiso denegado», también con `bash`, porque sin `FC_IMAGEN` llama a `imagen.sh`. Por eso las órdenes empiezan con `bash scripts/guion.sh`, que les da el permiso a `contenedor.sh` y a `imagen.sh`; para llamar un guion sin `bash` antes de eso, el `chmod` sigue haciendo falta (`EJ-N13.1-Compilar/SALIDA.md` §10; SIN VERIFICAR: con la 0.1.5 no se corrió `chmod` antes de `contenedor.sh`). Con la 0.2.0, la plantilla da el permiso al crear la app, y `scripts/guion.sh` corre sin `bash` (`EJ-N13.1-Compilar/SALIDA.md` §11.2, pasos 3 y 4); el recorrido de EJ-N13.7 no corrió con la 0.2.0, y con la 0.5.3 corrió en un teléfono (`SALIDA.md` §9).

⚠ **Trampa:** si después de `am start` capturás enseguida, la pantalla puede no haber terminado de cargar, y la captura parece decir que no pasó nada. Las órdenes de `SALIDA.md` esperan 45 segundos; el registro dice cuándo el contenido avisó «Listo». El tercer arranque es el caso delicado: si cerrás antes de ese aviso, la carga cuenta en contra de la 1.1.0 recién activada ([T-N13.5.3](#t-n13-5-3), trampa 1).

#### 5. Preguntas guía

- ¿Qué ve la persona de la cuadrilla mientras el teléfono baja una versión nueva? *Pista:* el segundo arranque de la parte 4 y su captura.
- ¿Por qué no se activa enseguida lo que ya se bajó y se verificó? *Pista:* la primera pregunta de la parte 2 y la cita de `DG`.
- Tu compañero dice que «actualizó» la app y la pantalla sigue igual: ¿qué le pedís que mire, y en qué orden? *Pista:* la orden del arranque en frío de la parte 4 y la sección «Actualizador» de «Diagnóstico».
- Después de activar 1.1.0, ¿dónde está la 1.0.0, y para qué sirve? *Pista:* la tercera pregunta de la parte 2 y la captura `0.1.3-2`.
- ¿Cuándo no aplica? Cuando lo que cambia no es el contenido: un permiso nuevo, código nativo o una versión nueva del SDK viajan por la tienda y se instalan con la app ([T-N13.1.3](#t-n13-1-3)); y cuando la app no tiene contenido descargable, como el panel web, que se actualiza al recargar.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Publiqué y la app no cambió: el canal no anda» | «Publiqué; en el arranque siguiente quedó en *staging* y en el otro se activó: lo dice el registro» |
| Tocar el ícono de la app y dar por hecho un arranque en frío | `am force-stop` y después `am start`: el proceso nuevo lo prueba |
| «La versión vieja se perdió» | «La vieja es `previous`: «Diagnóstico» lo muestra» |

**Antipatrones.** Querer que la pantalla cambie en caliente «para que se vea rápido»; mirar sólo la pantalla y no el registro; capturar antes de que el contenido termine de cargar; leer «En staging» como si fuera la versión activa.

**Puntos clave.**
- Bajar es en segundo plano y no cambia nada de lo que se ve; aplicar es en el próximo arranque en frío, antes de mostrar.
- Lo bajado y verificado espera en *staging*, una versión por vez.
- El teléfono guarda dos versiones: `current`, la que se ve, y `previous`, la de reserva.
- «Diagnóstico», sección «Actualizador», dice en qué estado está cada una.

#### 7. Anexo

El artefacto de esta sección es una lectura: la sección «Actualizador» de la pantalla «Diagnóstico» de la app. Cada línea se completa con una pregunta.

| Línea de «Actualizador» | Pregunta que la completa |
| --- | --- |
| `current / previous` | ¿Qué versión se está mostrando, y a cuál puede volver el teléfono si ésa falla? |
| `Marca «pendiente»` | ¿La versión activa ya confirmó que llegó a dibujarse? ([T-N13.5.3](#t-n13-5-3)) |
| `En staging` | ¿Hay una versión bajada y verificada esperando el próximo arranque en frío? |
| `Fallidas en este teléfono` | ¿Hay versiones que este teléfono ya descartó y no va a volver a activar? ([T-N13.5.3](#t-n13-5-3)) |
| `Última consulta` | ¿Cuándo preguntó al canal por última vez, y qué le respondió? |

El campo «"Listo" probado en emulador» de la plantilla de publicación de la guía se completa con esta lectura y se comenta en [T-N13.5.3](#t-n13-5-3), parte 7.

**Lista de verificación.**
- [ ] Después de publicar, el arranque siguiente deja la versión nueva en *staging* y la pantalla no cambia.
- [ ] El arranque en frío siguiente la activa: el registro dice «activada … (desde staging)».
- [ ] «Diagnóstico» muestra la nueva como `current` y la anterior como `previous`.
- [ ] Cada arranque se hizo con el proceso cerrado (`am force-stop`).

**Fuentes.**
Todas las fuentes de este capítulo se consultaron el 2026-12-09.
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron, commit `e63fe48`: `Developer-Guide.md` (L173-L174; ejercicio 9, L410-L430) y `MAUI-Framework-Developer-Guide.md` (L284-L289, L612-L613, L652, L774); etiquetas `v0.1.2` (`fc9615f`) y `v0.1.3` (`c7b7ff4`) para la app de la plantilla.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `Demo/scripts/guion.sh` (L75-L78, L82-L90) y `Demo/src/UICascaron.Content/wwwroot/css/app.css` (L557-L569).
- `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/` de este repositorio: `SALIDA.md` y `capturas/`.

<a id="t-n13-5-4"></a>
### T-N13.5.4 Firmar y verificar: clave privada, clave pública y hash

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.6 (E\*: la `v0.1.3`, en la imagen del framework, 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué es un hash, qué es un par de claves y qué es una firma digital, y cómo los usa UICascaron para que el teléfono pueda saber que la lista de versiones del canal la escribió quien publica y que cada paquete llegó entero. Se ve en verde y en dos rojos: el índice tocado después de firmar y un byte cambiado en el paquete.

**Qué se necesita.** [T-N13.5.1](#t-n13-5-1): el teléfono baja del canal un índice y unos paquetes. Para reproducir el ejemplo, .NET 10 en tu máquina para `dotnet new`, Docker y Python 3.

El canal es un servidor, y un servidor se puede comprometer; entre el servidor y el teléfono, alguien puede cambiar lo que viaja. Si el teléfono activara cualquier cosa que le llega, quien controle el servidor o la red controlaría las pantallas de la cuadrilla. La salida no es confiar más en el servidor, sino no necesitar confiar en él: quien publica deja una marca que sólo él puede producir, y el teléfono la comprueba con un dato que viaja dentro de la app. Esta sección arma esa marca paso a paso con tres ideas, el hash, el par de claves y la firma, y la rompe dos veces para ver qué detecta cada una. El artefacto que deja, un índice firmado y verificado, es el que usa la sección siguiente para preguntar qué hace el teléfono con un índice antes de creerle ([T-N13.5.2](#t-n13-5-2)).

#### 2. Definición

**¿Qué valor corto, calculado a partir de un archivo, cambia por completo si cambia un solo byte, y sirve para saber que el archivo llegó entero?**

**Respuesta: el hash; UICascaron usa SHA-256, que da 32 bytes, escritos como 64 caracteres hexadecimales.**

Resuelve comprobar que un archivo grande no cambió sin compararlo byte por byte: «If you hash a paragraph of plaintext and change even one letter of the paragraph, a subsequent hash will produce a different value», y aunque muchas entradas den el mismo valor, «it is computationally infeasible to find two distinct inputs that hash to the same value» (`MS-CRIPTO`, «Hash Values»). En EJ-N13.6, el paquete de 3.804.926 bytes tenía el hash `eaeb95af…54ee`; con un solo byte invertido, el mismo tamaño dio `e2b08717…0dc5`. **Qué no es:** una firma. Cualquiera puede calcular un hash: quien cambia un archivo puede calcular el hash nuevo y ponerlo al lado. Comparar hashes dice que el archivo coincide con ese valor, pero no quién escribió el valor: ese método «does not establish the authenticity of the sender» (`MS-CRIPTO`, «Hash Values»).

**¿Qué necesita quien publica para dejar una marca que nadie más pueda producir, y qué necesita el teléfono para comprobarla sin poder producirla?**

**Respuesta: un par de claves: la privada, que firma y no sale de quien publica, y la pública, que sólo verifica y viaja dentro de la app.**

Resuelve repartir dos poderes distintos: «data that is signed with the private key can be verified only with the public key», y la pública «can be made available to anyone» (`MS-CRIPTO`, «Public-Key Encryption»). En UICascaron, la privada «no sale de quien publica» (`MFG`, L623) y el contenedor nativo trae embebidas las claves públicas que acepta, cada una con su nombre, el `keyId` (`MFG`, L646). En EJ-N13.6, `claves --forzar` generó `claves/privada-demo.pem`, de 241 bytes, con permisos sólo para su dueño y la leyenda «NO se versiona», y `claves/publica-demo.pem`, de 178 bytes, «se versiona», con el `keyId` `demo-2026`. **Qué no es:** una contraseña compartida, una clave secreta que tienen las dos partes. Con una clave compartida, el teléfono también podría firmar, y cualquiera que la sacara de la app podría publicar: con una clave secreta, quien la tenga puede producir datos «claiming it originated from you» (`MS-CRIPTO`, «Secret-Key Encryption»).

**¿Qué tiene el teléfono para saber que el índice no lo armó otro?**

**Respuesta: la firma digital: un valor que quien publica calcula con su clave privada sobre los bytes exactos del índice y guarda al lado, en `indice.json.sig`; el teléfono la comprueba con la clave pública.**

Resuelve el origen y la integridad juntos: las firmas digitales «authenticate the identity of a sender (if you trust the sender's public key) and help protect the integrity of data» (`MS-CRIPTO`, «Digital Signatures»). UICascaron firma con ECDSA, un algoritmo de firma de curvas elípticas, sobre la curva P-256 y con SHA-256: la combinación se llama ES256. Es la «Firma del índice | ECDSA P-256 con SHA-256 (ES256) sobre los bytes exactos de `indice.json`, guardada al lado en `indice.json.sig`» (`MFG`, L609). **Qué no es:** HTTPS ni TLS, la conexión cifrada con el servidor. TLS protege el viaje desde un servidor; la firma protege el contenido aunque el servidor esté comprometido: «La confianza no depende del servidor ni de TLS: depende de la firma. Un servidor comprometido o un intermediario pueden servir cualquier archivo, pero no pueden fabricar una firma válida sin la clave privada» (`MFG`, L623). Tampoco es cifrar: el índice firmado se puede leer; firmar «does not retain the secrecy of the message» (`MS-CRIPTO`, «Digital Signatures», nota).

**¿Por qué alcanza con firmar un archivo chico para proteger paquetes de varios megabytes?**

**Respuesta: porque lo que se firma es el índice del canal, que fija el tamaño y el hash de cada paquete; quien cambie un paquete tendría que cambiar el índice, y el índice cambiado ya no corresponde a su firma.**

El índice del canal es el «JSON firmado que lista lo que se puede bajar: entradas de contenido y de definiciones (versión, `size`, `sha256`), `expires`, `retiradas` y `keyId`» (`MFG`, L607). Es la misma idea que Microsoft describe en una línea: «Digital signatures are usually applied to hash values that represent larger data» (Microsoft Learn, *Cryptographic Signatures*, «Generate a signature»). **Qué no es:** el manifiesto del paquete, la declaración que viaja *dentro* del zip con la compatibilidad y las capacidades ([U-N13.4](#u-n13-4)): «No es el índice del canal» (`MFG`, L608).

```mermaid
flowchart LR
    subgraph Q["Quien publica"]
      PR["clave privada<br/>(no sale de acá)"]
    end
    subgraph K["Canal"]
      I["indice.json<br/>versión, size, sha256, expires"]
      S["indice.json.sig<br/>firma ES256"]
      Z["contenido-1.0.0.zip"]
    end
    subgraph T["Teléfono"]
      PU["clave pública<br/>(viaja en la app)"]
    end
    PR -- firma los bytes de --> I
    PR --> S
    I -- fija el sha256 de --> Z
    PU -- verifica --> S
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Las pantallas que la cuadrilla usa en el camino vienen de quien tiene la clave privada, aunque el servidor del canal falle o lo ataquen | C2: para verificar, el teléfono no le pregunta a nadie: las claves públicas viajan en la app |
| E4 | Quien demuestra la publicación en otra computadora corre `verificar` y ve el verde y los dos rojos | Con el par de claves de esa computadora: la privada no se copia de otra |
| E1, E2 | No aplica: los datos de tramos y activos no se firman con este mecanismo; lo que se firma es la versión del contenido | — |
| E3, E6, E7 | No aplica: no pasan por el teléfono ni por el canal | — |

En C1, con SDD (C), «nada que el canal ofrezca se activa sin firma válida» puede ir en la especificación como restricción, y su prueba es el rojo de la parte 4.

#### 4. Ejemplos concretos

**EJ-N13.6 (E\*).** Demuestra que la verificación da OK con el índice firmado, que lo rechaza si el índice cambia después de firmarlo, aunque sea una fecha, y que lo rechaza si cambia un byte de un paquete aunque el índice esté intacto. Es el ejercicio 6 de `DG` («Publicar, firmar y romper la firma», L350-L385), adaptado a una app hecha con la plantilla, con un segundo rojo que el ejercicio del framework no trae: el del paquete. Precondiciones: .NET 10 en tu máquina para `dotnet new`, Docker para compilar y para la herramienta que firma, Python 3 para el paso 5 y un token de GitHub con `read:packages` (los paquetes de UICascaron son públicos, pero GitHub Packages pide token igual). Resultado esperado: `verificar` da OK, después «RECHAZADO — FirmaInvalida» con código de salida 1, OK otra vez al volver a firmar, «RECHAZADO — HashDistinto» con código 1 y OK al reponer el paquete. Dónde: `Ejemplos/07-Movil/EJ-N13.6-Firmar-Y-Romper/SALIDA.md` (la `v0.1.3`, en la imagen del framework, 2026-12-09).

Las órdenes, como las corre el lector (`SALIDA.md` §3). Las claves que genera son de demostración y no sirven para publicar nada real. Corrió con la 0.1.3, y sus órdenes van como corrieron; con la `v0.2.0` corrió otra vez con el mismo resultado, OK y los dos rechazos (`SALIDA.md` §7), y cambian tres líneas, que van después del bloque. Con la `v0.5.0` dio lo mismo (`SALIDA.md` §8, con `UICascaron.Templates@0.5.0` en la primera línea), y con la `v0.5.3`, la que instala el lector, las órdenes son esas con `@0.5.3`: de la 0.5.0 a la 0.5.3 sus herramientas no cambian. Las órdenes de la 0.1.3, como corrieron:

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
#    (este paso, SIN VERIFICAR: ver T-N13.1.2)
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La plantilla y la app
dotnet new install UICascaron.Templates::0.1.3
dotnet new uicascaron-app -n guia-movil
cd guia-movil
chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh   # la plantilla 0.1.3 los deja sin permiso de ejecución

# 3. Claves, contenido v1 e índice firmado
scripts/guion.sh limpiar
scripts/guion.sh claves --forzar      # en una app nueva claves/ está vacía: --forzar no pisa nada
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh verificar            # OK

# 4. Romper la firma y arreglarla
scripts/guion.sh firma-invalida
scripts/guion.sh verificar            # RECHAZADO — FirmaInvalida (sale con 1)
scripts/guion.sh firmar
scripts/guion.sh verificar            # OK otra vez

# 5. Romper el paquete, no el índice
Z=salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
cp "$Z" contenido-original.zip
python3 - "$Z" <<'PY'
import sys
p=sys.argv[1]; b=bytearray(open(p,'rb').read()); i=len(b)//2; b[i]^=0xFF; open(p,'wb').write(b)
print(f"byte {i} de {len(b)} invertido")
PY
scripts/guion.sh verificar            # RECHAZADO — HashDistinto (sale con 1)
cp contenido-original.zip "$Z"
scripts/guion.sh verificar            # OK
```

Con la 0.2.0 (`SALIDA.md` §7.3):

```bash
dotnet new install UICascaron.Templates::0.2.0
dotnet new uicascaron-app -n guia-movil
cd guia-movil
ls -l scripts/                        # los tres con x: dotnet new ya dio el permiso
# pasos 3 y 4 de §3, sin cambios
Z=salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
# paso 5 de §3, sin cambios
```

Con la 0.1.3, la plantilla dejaba los guiones sin permiso de ejecución y hacía falta el `chmod +x`; con la 0.2.0, `dotnet new` ya da el permiso (`ls -l scripts/`: `-rwxr-xr-x`, §7.4). La carpeta del canal sigue al mayor del puente: `puente-2` con el puente 2.0.0. `dotnet new install` avisa que `::` está en desuso y propone `@0.2.0`; la orden con `::` anda igual (EJ-N13.1, `SALIDA.md` §11.6).

El paso 1 es el de la receta del framework: dos variables de tu sesión, y el token no se escribe en ningún archivo. `scripts/contenedor.sh` las pasa al contenedor de compilación por nombre, sin el valor en la línea de comandos (`Demo/scripts/contenedor.sh` en `v0.1.3`, L18-L19 y L44), y el `nuget.config` de la app las lee de ahí (`%GITHUB_PACKAGES_USUARIO%` y `%GITHUB_PACKAGES_TOKEN%`, L21-L22 del de la plantilla). En un capítulo sobre custodiar secretos, eso cuenta: usá un token sólo con `read:packages`.

El paso 5 es el único código que se escribe a mano: un guion de Python de tres líneas que invierte el byte del medio del paquete (`^= 0xFF` cambia cada bit de ese byte) y deja el archivo del mismo tamaño. `<<'PY'` … `PY` es un *here-document* de bash: le pasa a `python3` las líneas de en medio como programa, sin crear un archivo. Las órdenes de `scripts/guion.sh` las trae la app. La primera vez, `scripts/guion.sh` construye la imagen de compilación desde `contenedor/Dockerfile` (con `scripts/imagen.sh`). Esa construcción, corrida aparte con la misma orden y sin caché, tardó 20 min 40 s en una máquina con otras cargas; después, `claves`, `publicar v1`, `firmar` y `verificar` corrieron desde la máquina, sin .NET, y `verificar` dio «OK» (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`, §9). Con la 0.1.3, en una máquina limpia, antes había que darle al volumen `fc-nuget` el dueño de tu usuario: si no, la compilación fallaba con «Access to the path '/nuget/packages' is denied.» (la orden, en `Ejemplos/07-Movil/EJ-N13.10-Compuerta/SALIDA.md`, §8.3). La 0.1.5 crea sus volúmenes con el dueño de quien llama y la etiqueta `uicascaron.dueno` (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`, §10). Que `guion.sh` dispare la construcción por sí mismo sale de la lectura del guion.

Lo que salió (`SALIDA.md` §2 y §6). `claves --forzar` responde con las dos rutas, el `keyId` y la huella de la pública:

```text
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
```

`publicar v1` compila el contenido sin AOT y lo empaqueta: «zip: 3804926 B», «sha256: eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee». `firmar` escribe el índice, de 521 bytes, y la firma al lado:

```text
$ cat salida/canal/dev/puente-1/indice.json
{
  "formato": 1,
  "canal": "dev",
  "puenteMayor": 1,
  "keyId": "demo-2026",
  "emitido": "2026-12-09T18:05:46+00:00",
  "expires": "2027-01-08T18:05:46+00:00",
  "entradas": {
    "contenido": [
      {
        "version": "1.0.0+local",
        "ruta": "paquetes/contenido-1.0.0.zip",
        "size": 3804926,
        "sha256": "eaeb95af387e3f964a6b6ab7a9e2aec8f73b00dea3f76092a7ef36b0d82754ee",
        "mandatory": false
      }
    ],
    "definiciones": []
  },
  "retiradas": [],
  "definicionesRetiradas": []
}

$ cat salida/canal/dev/puente-1/indice.json.sig
{
  "keyId": "demo-2026",
  "algoritmo": "ES256",
  "firma": "WXekLjKRaPxc4GIMhit3fIBUS/ZfVqfbv4gJQwxmX4C198QR/08qo+9/HmFm15bkZeYYq67OaNiaHSj4lPOomg=="
}
```

Fijate que el índice se lee: la firma no lo esconde, sólo lo ata a quien tiene la privada. Las cuatro verificaciones:

```text
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
firma-invalida: salida/canal/dev/puente-1/indice.json alterado (expires + 1 año) y la firma de al lado quedó como estaba.
verificar: RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json
[rc=1]
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
byte 1902463 de 3804926 invertido
verificar: RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip
[rc=1]
```

y, con el paquete repuesto, OK otra vez. El primer rojo sale de la firma: `firma-invalida` cambió una sola fecha, `expires`, de 2027 a 2028, y dejó la firma como estaba; los bytes del índice ya no son los que se firmaron. El segundo sale del hash: el índice, firmado y sin tocar, sigue diciendo `eaeb95af…54ee`, y el paquete ahora da `e2b08717…0dc5`. Para dar por buena la versión, quien cambió el paquete tendría que cambiar el índice, y para eso necesitaría la privada. `[rc=1]` es el código de salida de la orden: 0 es que terminó bien.

Dos diferencias con el ejercicio del framework, que se ven en `SALIDA.md` §4 y §5. La app de la plantilla no trae definiciones de formulario, así que la orden `definicion v1` del ejercicio no se corre: en la app de la plantilla termina con una excepción, y por eso el índice dice `"definiciones": []` y `verificar`, «0 definición(es)». Y la app recién generada no trae un archivo `.gitignore`: si hacés `git init` y `git add .`, nada impide versionar la clave privada. Criterio de esta guía: antes del primer `git add`, creá en la raíz de la app un `.gitignore` con esta línea (no se probó en la corrida):

```text
claves/privada-*.pem
```

⚠ **Trampa:** `claves --forzar` genera un par nuevo, y la clave pública que acepta el teléfono viaja dentro de la app. Con un par nuevo, todo lo firmado antes, incluida la versión que viene en la app, deja de verificar: hay que rehacer `publicar`, `firmar` y `semilla` y volver a compilar la app; si no, el contenedor nativo «descarta la semilla y arranca sin contenido» (`MFG`, L2171). Por eso `claves` sin `--forzar` no pisa nada: «ya existe claves/privada-demo.pem; no se regenera».

#### 5. Preguntas guía

- ¿Por qué la clave privada no se versiona, y qué pasaría si estuviera en el repositorio? *Pista:* la segunda pregunta de la parte 2 y la salida de `claves`; `MFG`, L2159.
- ¿Qué pasa si generás un par de claves nuevo y no recompilás la app? *Pista:* la trampa de la parte 4.
- `firma-invalida` sólo cambió una fecha: ¿por qué alcanza para que la verificación rechace el índice? *Pista:* la tercera pregunta de la parte 2: la firma va sobre los bytes exactos.
- Si un intermediario cambia el paquete y también su `sha256` en el índice, ¿qué rojo aparece, el de la firma o el del hash? *Pista:* la cuarta pregunta de la parte 2 y el orden de las verificaciones en [T-N13.5.2](#t-n13-5-2).
- ¿Cuándo no aplica? Cuando lo que cambia viaja dentro de la app por la tienda: no pasa por este canal ([T-N13.1.3](#t-n13-1-3)). Y no conviene un canal OTA si nadie va a custodiar la clave privada: el conocimiento público de UICascaron lo pone entre los casos en que no usarlo, «no habrá quien custodie claves de firma: sin eso, OTA es un canal de ataque» (`KUIC` L65).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El canal es HTTPS, así que es seguro» | «El índice está firmado con ES256 y la pública viaja en la app: aunque el servidor caiga en otras manos, no puede firmar» |
| «Publiqué y verifiqué»: sólo el verde | «Vi el verde, el rojo de la firma y el del hash, y el verde otra vez» |
| La clave privada en la carpeta del repositorio, sin `.gitignore` | La privada fuera del control de versiones, y la pública versionada |
| «Regeneré las claves por las dudas» | «No regeneré: el par nuevo obliga a recompilar la app y a rehacer la semilla» |

**Antipatrones.** Confundir firmar con cifrar; creer que el hash solo prueba quién publicó; compartir la clave privada entre compañeros para «publicar más rápido»; dar por buena una publicación sin haber visto nunca el rojo.

**Puntos clave.**
- El hash detecta un cambio en un archivo, pero cualquiera lo puede calcular.
- La privada firma y no sale de quien publica; la pública verifica y viaja en la app.
- Se firma el índice del canal, que fija el tamaño y el hash de cada paquete: cambiar un paquete o el índice da rojo.
- La confianza depende de la firma, no del servidor ni de TLS.

#### 7. Anexo

La firma de un índice es un archivo chico, `indice.json.sig`, que se comenta así (base64 es una manera de escribir bytes cualesquiera con letras, números, `+`, `/` y `=`):

```json
{
  "keyId": "demo-2026",
  "algoritmo": "ES256",
  "firma": "<firma en base64>"
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `keyId` | ¿Con cuál de las claves que la app acepta se firmó? ¿Coincide con el `keyId` de adentro del índice? |
| `algoritmo` | ¿Es el que la app espera, ES256? |
| `firma` | ¿Se calculó sobre los bytes exactos de `indice.json`, el mismo archivo que se publica, sin volver a escribirlo después? |

Los dos campos de la plantilla de publicación de la guía que dependen de la firma, «Índice firmado y su vencimiento» y «Verificación como la haría el teléfono», se comentan en [T-N13.5.2](#t-n13-5-2), parte 7.

**Lista de verificación.**
- [ ] La clave privada no está versionada (`.gitignore`, o fuera de la carpeta de la app).
- [ ] La clave pública que viaja en la app es la del par con que se firma.
- [ ] Se vio el rojo de la firma (`firma-invalida`) y se volvió a firmar.
- [ ] Se vio el rojo del hash con un paquete alterado y se repuso el paquete.
- [ ] La última `verificar` dio OK.

**Fuentes.**
- UICascaron, commit `e63fe48`: `Developer-Guide.md` (ejercicio 6, L350-L385) y `MAUI-Framework-Developer-Guide.md` (L607-L609, L623, L646, L2159, L2171); etiqueta `v0.1.3` para la app de la plantilla: `Demo/scripts/contenedor.sh` (L18-L19, L44) y `Demo/plantilla/raiz/nuget.config` (L21-L22).
- UICascaron, commit `e63fe48`: `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (`KUIC`, L65).
- Microsoft Learn, *Overview of encryption, signatures, and hash algorithms in .NET* (`MS-CRIPTO`), https://learn.microsoft.com/en-us/dotnet/standard/security/cryptographic-services (actualizada el 2026-11-25): «Public-Key Encryption», «Digital Signatures», «Hash Values».
- Microsoft Learn, *Cryptographic Signatures*, https://learn.microsoft.com/en-us/dotnet/standard/security/cryptographic-signatures (actualizada el 2026-11-25): «Generate a signature».
- `Ejemplos/07-Movil/EJ-N13.6-Firmar-Y-Romper/` de este repositorio: `README.md` y `SALIDA.md`.

<a id="t-n13-5-2"></a>
### T-N13.5.2 Nada sin firma

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.6 (E\*, ver [T-N13.5.4](#t-n13-5-4): el orden de los rechazos); EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1): la semilla en el primer arranque)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué hace el teléfono con un índice del canal antes de creer lo que dice, por qué un índice bien firmado puede no valer y qué muestra una app recién instalada que todavía no habló con ningún canal.

**Qué se necesita.** [T-N13.5.4](#t-n13-5-4): qué son el hash, el par de claves y la firma.

Saber firmar no alcanza: hace falta una regla que diga que el teléfono no usa nada que no haya pasado la verificación, y en qué orden se verifica. La guía del framework la pone como segunda regla que no se negocia: «**Nada sin firma.** El índice se verifica con ECDSA P-256 antes de leer su contenido; vence a los 30 días» (`DG`, L175). Esta sección desarma esa frase en sus tres partes: verificar antes de leer, el vencimiento del índice, y la primera versión que trae la app, que también llega firmada. El artefacto que deja es la verificación de una publicación tal como la haría el teléfono, con sus rechazos posibles; la sección siguiente pregunta qué pasa si una versión que pasó todas las verificaciones igual viene rota ([T-N13.5.3](#t-n13-5-3)).

#### 2. Definición

**¿Cómo sabe el teléfono quién publicó?**

**Respuesta: verifica la firma del índice con las claves públicas que trae ([T-N13.5.4](#t-n13-5-4)), sobre los bytes tal como llegaron, y sólo si es válida lee el índice; después comprueba el vencimiento, el canal y, entrada por entrada, el tamaño y el hash de cada paquete.**

Resuelve que nada de lo que dice un índice falso llegue a usarse, ni siquiera para decidir qué bajar. El orden, en el código del framework: «1. firma y clave (conocida, no revocada) — sobre los BYTES recibidos, antes de leer el JSON · 2. el keyId de adentro coincide con el de la firma · 3. formato conocido · 4. expires · 5. canal y mayor del puente», y la regla en una línea: «Sólo ahora se lee el JSON: nada de lo que dice un índice sin firma válida se usa» (`MFG`, L626-L638). La herramienta `verificar` de la app aplica el mismo orden: en `Demo/tools/UICascaron.Tools/Verificador.cs` (`v0.1.3`, L29-L49), primero la clave y la firma, después «Sólo después de verificar la firma se interpreta el contenido del índice» (L34), y al final el tamaño y el hash de cada paquete. **Qué no es:** HTTPS. HTTPS dice con qué servidor hablás; no dice si lo que ese servidor sirve lo publicó quien debía ([T-N13.5.4](#t-n13-5-4)).

**¿Por qué un índice con una firma válida puede no valer?**

**Respuesta: porque vence: lleva una fecha, `expires`, treinta días después de firmado, y pasada esa fecha el teléfono no lo acepta.**

Resuelve un ataque que la firma sola no frena: alguien guarda un índice viejo y legítimo y lo sirve para siempre, y el teléfono queda congelado en una versión con un defecto conocido. Es el ataque de congelamiento (*freeze attack*): «Un índice firmado y vencido no vale. Sin vencimiento, un atacante que guardó un índice viejo y legítimo podría servirlo para siempre» (`MFG`, L642). En la demo del framework, el índice vale treinta días y se renueva cada siete (`MFG`, L642). En EJ-N13.6, `firmar` lo deja así: «emitido 2026-12-09 18:05Z · expires 2027-01-08 18:05Z». **Qué no es:** el vencimiento de la versión del contenido. Lo que vence es la lista firmada; la versión instalada sigue funcionando. Por eso quien publica tiene que volver a firmar aunque no haya versión nueva.

**¿Qué muestra una app recién instalada, sin red, si todavía no bajó nada del canal?**

**Respuesta: la semilla: una versión completa del contenido que viaja dentro de la app, firmada igual que el canal, y que se instala por el mismo camino que una versión bajada.**

Resuelve el primer arranque: «una app recién instalada, sin red, tiene que mostrar algo. Por eso el APK trae una versión completa, firmada igual que el canal, que se instala **por el mismo camino que un paquete bajado**» (`MFG`, L754). Se carga en el primer arranque, o cuando la tienda instala un contenedor nativo con una semilla más nueva que la versión activa (`MFG`, L756-L759). **Qué no es:** un destino de vuelta atrás. «La semilla **no** es destino de rollback» (`MFG`, L761): si ninguna versión sirve, el teléfono no vuelve a ella ([T-N13.5.3](#t-n13-5-3)). Tampoco es una excepción a la firma: una semilla firmada con otro par de claves se rechaza ([T-N13.5.4](#t-n13-5-4), la trampa).

```mermaid
flowchart TD
    A["bytes de indice.json e indice.json.sig"] --> B{"clave conocida<br/>y firma válida?"}
    B -- no --> R1["Rechazado: ClaveDesconocida o FirmaInvalida"]
    B -- sí --> C["recién ahora se lee el JSON"]
    C --> D{"keyId, formato,<br/>expires, canal y mayor?"}
    D -- no --> R2["Rechazado: IndiceVencido, OtroCanal…"]
    D -- sí --> E{"size y sha256<br/>de cada paquete?"}
    E -- no --> R3["Rechazado: TamanoDistinto o HashDistinto"]
    E -- sí --> F["a staging (T-N13.5.1)"]
```

Los nombres de los rechazos son los de `Verificador.cs` (`v0.1.3`, L29-L49). De ellos, en EJ-N13.6 se vieron corridos dos, `FirmaInvalida` y `HashDistinto`; los demás son lectura del código.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La app recién instalada muestra la captura desde el primer arranque, sin red, con la semilla; y nunca usa un índice que no verificó | C2: sin señal no hay consulta; con señal, un índice vencido o mal firmado se rechaza y la app sigue con lo que tiene (`DG`, L224, en la corrida del framework) |
| E4 | En otra computadora, `verificar` muestra el resultado como lo vería el teléfono, con los rechazos por su nombre | — |
| E1, E2 | No aplica: los datos que el teléfono baja o envía no pasan por este índice ([U-N13.6](#u-n13-6)) | — |
| E3, E6, E7 | No aplica: no pasan por el teléfono ni por el canal | — |

En C1, con el método tradicional (B), el criterio de aceptación «una versión con firma inválida no se activa» se prueba con el paso 4 de EJ-N13.6; con C, la misma frase va como restricción de la especificación.

#### 4. Ejemplos concretos

**EJ-N13.6 (E\*, ver [T-N13.5.4](#t-n13-5-4)).** De este ejemplo, esta sección usa el orden de los rechazos. Para verlo, se repiten los pasos 4 y 5 de las órdenes de [T-N13.5.4](#t-n13-5-4), que corrieron con la 0.1.3 y quedan como corrieron (con la 0.2.0 dan los mismos dos rechazos, en el mismo orden: `SALIDA.md` §7.2):

```bash
scripts/guion.sh firma-invalida
scripts/guion.sh verificar            # RECHAZADO — FirmaInvalida (sale con 1)
```

`firma-invalida` cambió `expires` de 2027-01-08 a 2028-01-08: un año más de vigencia. Si la verificación leyera el índice antes de comprobar la firma, aceptaría una fecha que nadie firmó; como verifica primero, el rechazo es por la firma, no por la fecha: «RECHAZADO — FirmaInvalida: la firma no corresponde a los bytes de indice.json» (`SALIDA.md` §6). En el paso 5 la firma es buena y el rechazo llega al final, en la comprobación de cada paquete: «RECHAZADO — HashDistinto: paquetes/contenido-1.0.0.zip». Los dos rechazos aparecen en el orden del diagrama de la parte 2.

Lo que hace el teléfono con un índice rechazado no se corrió en las corridas de esta guía: queda SIN VERIFICAR aquí. La corrida del framework, con su demo, lo registró en el paso 6 de su recorrido: «`Rechazado FirmaInvalida`; sigue 1.1.0» (`DG`, L224, en una corrida del framework).

**EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1)).** De este ejemplo, esta sección usa el primer arranque: la app recién instalada carga su clave pública y activa la semilla, la versión que trae adentro, sin bajar nada del canal. Se reproduce con las órdenes de `SALIDA.md` §8.3, pasos 1 a 5, las de la `v0.1.5`; el paso 3 arma la semilla con `bash scripts/guion.sh semilla`, después de `firmar`. Lo que salió (`SALIDA.md` §6.2, `v0.1.2`):

```text
t=2689ms claves: demo-2026 cargada
t=2878ms semilla: contenido 1.0.0+local, 0 definición(es)
t=15085ms actualizador: activada la semilla 1.0.0+local
t=15098ms arranque: ContenidoListo 1.0.0+local
```

y la pantalla dice «Contenido 1.0.0+local» (`capturas/1-v1.png`; con la `v0.1.3`, `capturas/0.1.3-1-v1.png`; con la `v0.1.5`, `capturas/0.1.5-1-v1.png`, «activada la semilla 1.0.0+local» en `SALIDA.md` §8.2). En el segundo arranque, la semilla ya no se vuelve a cargar: «actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga» (`SALIDA.md` §6.4).

⚠ **Trampa:** `semilla` copia a la carpeta `semilla/` lo que ofrece el índice firmado en ese momento (`MFG`, L2163). Si después regenerás las claves y compilás la app sin rehacer `publicar`, `firmar` y `semilla`, la app trae una semilla firmada con la clave vieja y una clave pública nueva: «el contenedor nativo descarta la semilla y arranca sin contenido». El framework lo frena en su compuerta ([T-N13.7.1](#t-n13-7-1)) con una prueba de la semilla (`MFG`, L2171).

#### 5. Preguntas guía

- ¿Qué pasa si el índice venció? *Pista:* la segunda pregunta de la parte 2 y el paso 4 del diagrama.
- ¿Qué muestra la app recién instalada sin red? *Pista:* la tercera pregunta de la parte 2 y el primer arranque de EJ-N13.7.
- `firma-invalida` alargó la vigencia del índice. ¿Por qué el rechazo es por la firma y no por la fecha? *Pista:* la primera pregunta de la parte 2: qué se comprueba antes de leer el JSON.
- Si no publicás nada nuevo durante cinco semanas, ¿qué tenés que hacer igual, y por qué? *Pista:* «Qué no es» de la segunda pregunta de la parte 2.
- ¿Cuándo no aplica? Cuando lo que llega no es una versión del contenido: los datos que la app envía o baja tienen su propio camino y su propia identidad ([U-N13.6](#u-n13-6)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El índice dice que la versión es segura» | «La firma del índice es válida con una clave que la app conoce, y el índice no venció: recién entonces cuenta lo que dice» |
| Firmar una vez y olvidarse | Volver a firmar antes de los treinta días, aunque no haya versión nueva |
| Regenerar las claves y compilar la app con la semilla de antes | Con claves nuevas, `publicar`, `firmar` y `semilla` otra vez, y recién después la app |

**Antipatrones.** Leer el JSON del índice «para ver qué trae» antes de verificarlo; creer que HTTPS reemplaza la firma; tratar la semilla como la versión de emergencia a la que se vuelve si todo falla.

**Puntos clave.**
- Primero se verifica la firma sobre los bytes, después se lee.
- Un índice vencido no vale aunque su firma sea buena: vence a los treinta días.
- La semilla es la primera versión, firmada igual que el canal; no es destino de vuelta atrás.

#### 7. Anexo

Dos campos de la plantilla de publicación de la guía, `Plantilla-Publicacion-De-Contenido.md`, se comentan aquí; la plantilla entera está en [T-N13.5.3](#t-n13-5-3), parte 7.

```markdown
| Índice firmado y su vencimiento | <keyId> · emitido <fecha> · expires <fecha> |
<!-- ¿Se firmó con la clave activa, la que la app en producción conoce? ¿expires quedó a 30 días?
     ¿Hay una fecha anotada para volver a firmar antes de que venza? -->
| Verificación como la haría el teléfono | <la línea de «verificar»: OK — …, N contenido(s) con size y sha256 correctos> |
<!-- ¿Dio OK sobre los mismos archivos que se publican? ¿Se vio el rojo de la firma en esta publicación
     o en una anterior con el mismo par de claves? -->
```

**Lista de verificación.**
- [ ] `verificar` da OK sobre los archivos que se publican, sin tocarlos después.
- [ ] El `expires` está a treinta días o menos, y hay fecha para volver a firmar.
- [ ] Si se regeneraron las claves, la semilla se rehízo con las nuevas antes de compilar la app.

**Fuentes.**
- UICascaron, commit `e63fe48`: `Developer-Guide.md` (L175, L224) y `MAUI-Framework-Developer-Guide.md` (L626-L638, L642, L754-L761, L2163, L2171); etiqueta `v0.1.3`: `Demo/tools/UICascaron.Tools/Verificador.cs` (L29-L49).
- `Ejemplos/07-Movil/EJ-N13.6-Firmar-Y-Romper/SALIDA.md` y `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/` de este repositorio.

<a id="t-n13-5-3"></a>
### T-N13.5.3 Hacia adelante y vuelta atrás

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1): la vuelta atrás con la `v0.1.5`, con la app como la trae la plantilla, 2026-12-11; antes, con la `v0.1.3` y una adaptación de la app, 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** Cómo se da cuenta el teléfono de que una versión nueva del contenido no arranca, qué hace solo para que la cuadrilla no se quede sin app, y cómo se corrige desde el lado de quien publica una versión mala que ya salió.

**Qué se necesita.** [T-N13.5.1](#t-n13-5-1) (*staging*, `current` y `previous`) y [T-N13.5.2](#t-n13-5-2) (la verificación). Para reproducir el ejemplo, la app de [T-N13.5.1](#t-n13-5-1) con la versión 1.1.0 activa.

Una versión puede pasar todas las verificaciones y venir rota igual: la firmó quien debía, el paquete llegó entero, y aun así tiene un error que no la deja arrancar. La firma dice quién publicó, no que lo publicado funcione. Para ese caso UICascaron tiene una vuelta atrás que el teléfono decide solo, por evidencia, sin esperar a nadie; y para quien publica, una sola dirección: no se «baja» de versión, se corrige hacia adelante. Esta sección muestra las dos cosas, con una corrida en un emulador en la que una versión que se ve bien en pantalla queda descartada igual. El artefacto que deja es la publicación registrada en la plantilla de la guía, con la prueba de «Listo» y el plan para corregir; la unidad siguiente sigue con lo que la app hace sin red ([U-N13.6](#u-n13-6)).

#### 2. Definición

**¿Cómo sabe el contenedor nativo que una versión recién activada llegó a dibujarse, si no puede mirar adentro del WebView?**

**Respuesta: porque el contenido le avisa «Listo», con su número de versión, después de su primer dibujo; hasta ese aviso, la versión queda con una marca «pendiente».**

Resuelve juzgar una versión desde afuera: «El contenedor nativo no puede inspeccionar el contenido por dentro, así que exige una prueba positiva: el contenido llama `bridge.ready` con su versión cuando terminó el primer render con el puente sano» (`MFG`, L699). La marca pendiente es el «Estado de una versión recién activada hasta que el contenido confirma `Listo(version)` por el puente» (`MFG`, L614), y un «Listo» de otra versión no confirma nada (`MFG`, L748). En el registro del teléfono se ve como «puente Listo(1.1.0+local)». **Qué no es:** que la pantalla se vea. En la corrida de la parte 4, la versión 1.2.0 se dibujó entera, con su número y su novedad (`capturas/0.1.3-3-sin-listo-activa.png`), y quedó descartada igual, porque nunca avisó.

**¿Qué hace el teléfono si la versión nueva no arranca?**

**Respuesta: si no avisa «Listo», la vuelve a intentar; cuando acumula dos cargas empezadas sin «Listo», la anota como fallida, vuelve a la versión anterior (`previous`) y nunca más activa la fallida.**

Resuelve que una versión rota no deje a la cuadrilla sin app: «Si la versión acumula `CargasSinListoParaFallar` cargas empezadas sin `Listo` (hoy, 2), el contenedor nativo la anota como fallida y vuelve a `previous`» (`MFG`, L290-L291). Sólo cuenta una carga que de verdad empezó, cuando el WebView pidió el archivo de arranque de .NET, `_framework/dotnet.js`; si la persona cerró la app antes, no cuenta: «El criterio es un conteo, no un tiempo» (`MFG`, L291-L294). El 2 «es un **parámetro** de la demo, no un valor de producto» (`MFG`, L714). Volver a `previous` es otra activación, con su propia marca; si tampoco confirma, el teléfono queda en el estado «sin versión sana» y no vuelve a la semilla (`MFG`, L669-L674). **Qué no es:** una vuelta atrás ordenada por el servidor. No existe un *rollback* remoto: la decide el teléfono con lo que vio, y el servidor no puede «bajar» la versión de nadie (`T01`, L66).

**¿Cómo corrige quien publica una versión mala que ya salió por el canal?**

**Respuesta: hacia adelante: publica una versión mayor con el arreglo, o la retira en el índice firmado; nunca vuelve a ofrecer una versión anterior.**

Resuelve el lado del servidor: «**Hacia adelante.** No hay "bajar de versión" en el servidor: se publica una mayor o se retira la mala» (`DG`, L176). Retirar es listarla en `retiradas` del índice firmado: «el próximo arranque en frío la trata como fallida local» (`MFG`, L777). El teléfono, además, sólo acepta versiones estrictamente mayores que la instalada: es una defensa contra que alguien le sirva una versión vieja con un defecto conocido (`Demo/src/UICascaron.Core/Update/Actualizador.cs` en `v0.1.3`, L412: «Anti-rollback: estrictamente mayor que la instalada»; lectura del código, no se corrió). **Qué no es:** volver a publicar la 1.1.0 «para que vuelvan todos»: el teléfono que ya tiene 1.2.0 no la toma.

```mermaid
stateDiagram-v2
    [*] --> Staging: bajada y verificada
    Staging --> Pendiente: arranque en frío
    Pendiente --> Current: el contenido avisa Listo
    Pendiente --> Pendiente: carga sin Listo (1 de 2)
    Pendiente --> Fallida: 2 cargas sin Listo
    Fallida --> PreviousActiva: vuelve a previous
    Current --> Fallida: aparece en retiradas
```

**En la industria.** Android usa la misma idea para el sistema operativo entero, con dos ranuras: «If an OTA update is applied but fails to boot, the device will reboot back into the old partition and remains usable», y la ranura nueva se marca como exitosa sólo después de unas comprobaciones al arrancar (Android Open Source Project, *A/B (seamless) system updates*). `current`, `previous` y «Listo» es esa idea llevada al contenido.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Si una versión del contenido viene rota, la cuadrilla vuelve a la anterior en la tercera apertura desde que se activó, si las dos anteriores empezaron a cargar (`MFG`, L291-L294), sin reinstalar ni llamar a nadie | C2: la vuelta atrás no necesita red; la decide el teléfono con lo que vio |
| E2 | El alta de un activo sigue funcionando con la versión anterior mientras quien publica corrige hacia adelante | C5: lo pendiente de subir no se toca por la vuelta atrás ([U-N13.6](#u-n13-6)) |
| E4 | La demostración en otra computadora puede mostrar la vuelta atrás con la variante defectuosa del ejemplo | — |
| E1, E3, E6, E7 | No aplica: ninguno publica versiones del contenido | — |

Con B, «sin “Listo”, el teléfono vuelve a la versión anterior» es un criterio de aceptación con su prueba en la parte 4. Con C, la misma frase va en la especificación, y la verificación es la misma corrida.

#### 4. Ejemplos concretos

**EJ-N13.7 (E\*, ver [T-N13.5.1](#t-n13-5-1)).** De este ejemplo, esta sección usa la vuelta atrás, corrida con la plantilla `v0.1.5`. Demuestra que una versión que se dibuja pero no avisa «Listo» se activa, se reintenta y, en el arranque siguiente, queda como fallida, mientras el teléfono vuelve a la versión anterior. Precondiciones: la app de [T-N13.5.1](#t-n13-5-1), con 1.1.0 activa y 1.0.0 como `previous`, y el receptor encendido. Resultado esperado: «rollback: 1.2.0+local … queda como fallida», «vuelve a previous 1.1.0+local», y en «Diagnóstico», 1.1.0 como `current` y 1.2.0 entre las fallidas. Dónde: `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md` §8 (las órdenes en §8.3, la salida en §8.6) y las capturas `capturas/0.1.5-3-sin-listo-activa.png`, `0.1.5-4-vuelve-a-1.1.0.png` y `0.1.5-5-fallida-current-previous.png` (la `v0.1.5`, 2026-12-11); con la `v0.5.3`, en un teléfono, `SALIDA.md` §9 y las capturas `capturas/0.5.3-telefono-7-sin-listo-activa.png` a `capturas/0.5.3-telefono-10-fallida-current-previous.png` (2026-12-19).

El guion de la app trae una variante defectuosa a propósito: `bash scripts/guion.sh publicar sin-listo` publica la versión siguiente a la v2, 1.2.0, defectuosa a propósito, para que se dibuje y no avise «Listo» (`MFG`, L813, que la describe con la constante `CONTENIDO_SIN_LISTO`). Con la plantilla `v0.1.5`, la app no se toca: el guion compila la 1.2.0 con `-p:ContenidoSinListo=true` (`Demo/scripts/guion.sh` en `v0.1.5`, L172), la 1.2.0 lleva esa marca en su ensamblado (`UICascaron.Content.Kit.targets` en `v0.1.5`, L16-L21), y el paquete `UICascaron.Content.Kit` la lee al arrancar y no avisa «Listo» (`Demo/src/UICascaron.Content.Kit/Bridge/BridgeSession.cs` en `v0.1.5`, L125). Con la `v0.1.3` el corte estaba en un `#if` dentro del paquete ya compilado, que no veía la constante de la app: la 1.2.0 avisó «Listo» igual, y la corrida tuvo que poner el corte en `MainLayout.razor`, un rodeo que la 0.1.4 dejó de necesitar (`SALIDA.md` §7.3 y §7.5).

Con el receptor encendido, se publica y se firma la variante:

```bash
# 7. La variante defectuosa a propósito: 1.2.0, que se dibuja y no avisa «Listo». La app no se toca
bash scripts/guion.sh publicar sin-listo
bash scripts/guion.sh firmar
bash scripts/guion.sh verificar
# cuatro arranques en frío; después, «Diagnóstico»
```

Lo que salió: «empaquetar: contenido 1.2.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.2.0.zip», «contenido: [1.0.0+local, 1.1.0+local, 1.2.0+local]» y «verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-10, 3 contenido(s) y 0 definición(es) con size y sha256 correctos». La versión está bien firmada: lo que tiene mal no lo ve ninguna verificación. Después se abre la app en frío cuatro veces, con las órdenes de [T-N13.5.1](#t-n13-5-1), parte 4 (`am force-stop`, `am start`, la espera, la captura y el registro), y al final se abre «Diagnóstico» (desde la 0.5.1, en el menú ⋮). El registro de cada arranque, de la corrida:

| Arranque | Qué pasa | Registro del teléfono | Captura |
| --- | --- | --- | --- |
| 1 | Se muestra 1.1.0; 1.2.0 se baja a *staging* | «consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.2.0+local preparada; se activa en el próximo arranque en frío» | — |
| 2 | Se activa 1.2.0 y se dibuja, sin «Listo» | «actualizador: activada 1.2.0+local (desde staging)», «actualizador: retención: borrada 1.0.0+local», «contenido: consulta del arranque en frío (sin Listo a los 10 s)» | `0.1.5-3-sin-listo-activa.png` |
| 3 | Se reintenta | «actualizador: 1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta» | — |
| 4 | Vuelta atrás | «actualizador: rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida», «actualizador: vuelve a previous 1.1.0+local», «actualizador: retención: borrada 1.2.0+local», «puente Listo(1.1.0+local)» y «consulta (ArranqueEnFrio): Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala» | `0.1.5-4-vuelve-a-1.1.0.png` |

Y en «Diagnóstico», sección «Actualizador» (`capturas/0.1.5-5-fallida-current-previous.png`; con la `v0.5.3`, lo mismo en el teléfono, `capturas/0.5.3-telefono-10-fallida-current-previous.png`; con la 1.2.0 activa y sin «Listo», el menú ⋮ sigue llevando a «Diagnóstico», con «Marca «pendiente»: 1.2.0+local», `capturas/0.5.3-telefono-8-sin-listo-diagnostico.png`):

```text
current / previous: 1.1.0+local / —
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: 1.2.0+local
Última consulta: 02:18:23 Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```

Al terminar, el receptor se baja con `bash scripts/guion.sh parar` (`SALIDA.md` §8.3, paso 8): en la corrida se bajó de otra forma, y esa orden queda SIN VERIFICAR.

Fijate en tres cosas. La captura del arranque 2 muestra «Contenido 1.2.0+local» con la novedad: para quien mira, la versión anda; para el teléfono, no confirmó. El arranque 4 hace la vuelta atrás antes de mostrar, y la 1.1.0 sí confirma. Y `previous` quedó vacío: el teléfono guarda dos versiones, así que al activar 1.2.0 borró 1.0.0, y al fallar 1.2.0 la borró también; eso es lo que el registro llama «retención», la limpieza de las versiones que el teléfono ya no guarda. Es lo que el framework describe para su demo: «tras el rollback de 1.2.0 queda `current 1.1.0 / previous —`» (`T01`, L198-L200); si ahora fallara 1.1.0, no habría a dónde volver.

⚠ **Trampa 1: la espera.** Si capturás o cerrás la app antes de que el contenido termine de cargar, el arranque cuenta como una carga empezada sin «Listo». El guion del framework lo avisa: «Una espera menor que lo que tarda “Listo” corta la app con la carga empezada: dos cortes así seguidos dejan una versión sana como fallida» (`Demo/scripts/guion.sh` en `v0.1.3`, L470-L471). Sólo cuenta para la versión que tiene la marca «pendiente» (`Demo/src/UICascaron.Core/Update/Actualizador.cs` en `v0.1.3`, L97-L111): mientras una versión la tiene, recién activada o recién vuelta a `previous` (L127-L130), dos aperturas apuradas alcanzan para descartarla aunque esté sana.

⚠ **Trampa 2: una versión, un paquete.** Si la 1.2.0 sale mal publicada (con la `v0.1.3`, sin el corte en `MainLayout.razor`, salió avisando «Listo»), queda así en el canal, y el guion no deja construir otro paquete distinto con la misma versión; el teléfono que ya la vio, además, la recuerda. Repetir el ejercicio con la 1.2.0 obliga a apartar ese paquete, volver a firmar y reinstalar la app: así se hizo en la corrida de la `v0.1.3`, después del primer intento sin el corte (`SALIDA.md` §7.4 y §7.6.2). En un canal real eso no se hace: la versión siguiente es otra, mayor.

#### 5. Preguntas guía

- ¿Cómo se corrige una versión mala que ya se publicó? *Pista:* la tercera pregunta de la parte 2.
- ¿Se vuelve a activar una versión fallida? *Pista:* el arranque 4 de la tabla de la parte 4 y la línea «Fallidas en este teléfono».
- La versión 1.2.0 se veía bien en la pantalla del arranque 2. ¿Por qué el teléfono la descartó? *Pista:* la primera pregunta de la parte 2 y «Fijate en tres cosas».
- Después de la vuelta atrás, ¿qué pasaría si también fallara 1.1.0? *Pista:* `previous` vacío en «Diagnóstico» y la segunda pregunta de la parte 2.
- ¿Por qué la corrida de la `v0.1.3` necesitó tocar `MainLayout.razor` para ver la vuelta atrás, y la de la `v0.1.5` no? *Pista:* el párrafo de la variante, en la parte 4.
- ¿Cuándo no aplica? Cuando lo que se rompió viaja por la tienda (un permiso, código nativo): la vuelta atrás es sólo del contenido ([T-N13.1.3](#t-n13-1-3)). Y la vuelta atrás no es una manera de probar: una versión se prueba antes de publicar ([U-N13.7](#u-n13-7)).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La 1.2.0 anda, la vi en pantalla» | «Anda si el registro dice “puente Listo(1.2.0+local)” y “Diagnóstico”, “Marca «pendiente»: no”; acá no lo dijo» |
| «Republiquemos la 1.1.0 para volver» | «Publiquemos la 1.3.0 con el arreglo, o retiremos la 1.2.0 en el índice firmado» |
| Dar por probada la vuelta atrás sin mirar «Fallidas» ni `previous` | «Diagnóstico»: `current` 1.1.0, `previous` vacío y 1.2.0 en fallidas |
| Publicar sin haber visto «Listo» en un emulador | «Listo» visto en el emulador de ensayo antes de publicar, como pide la lista del framework (`MFG`, L823) |

**Antipatrones.** Usar la vuelta atrás como red de seguridad para publicar sin probar; reutilizar el número de una versión que ya salió; capturar apurado y convertir una versión sana en fallida; creer que el servidor puede «bajar» la versión de los teléfonos.

**Puntos clave.**
- El teléfono confirma una versión sólo cuando el contenido avisa «Listo»; verse en pantalla no alcanza.
- Dos cargas empezadas sin «Listo» y la versión queda fallida; el teléfono vuelve a `previous` y no la activa nunca más.
- Del lado del servidor no hay «bajar de versión»: se corrige hacia adelante o se retira.
- El teléfono guarda dos versiones: después de una vuelta atrás, puede quedar sin reserva.

#### 7. Anexo

La guía trae la plantilla `Plantilla-Publicacion-De-Contenido.md`, que se copia y se completa cada vez que se publica una versión del contenido, y que revisa un compañero antes de firmar para `prod`. `dev`, `beta` y `prod` son los canales del framework: «un puntero con nombre (`dev`, `beta`, `prod`) que apunta a un artefacto publicado», y promover es «mover el puntero al **mismo** artefacto ya firmado, sin reconstruirlo» (`MFG` L1657). El archivo es la plantilla; aquí se recorre entera, en su orden: seis apartados, cada uno con una tabla y, encima, en un comentario, las preguntas que la completan. Algunos campos se comentan en los temas que los enseñan.

| Apartado | Campos, en su orden | Se comenta en |
| --- | --- | --- |
| 1. La versión | Versión · Canal · Commit de origen · ¿Mismo paquete que el probado? | esta sección; la versión también en [T-N13.3.4](#t-n13-3-4) |
| 2. Compatibilidad | `compatibleConPuente` · `requires` / `optional` revisados contra el catálogo · ¿Cambia el propósito de la ficha? | [T-N13.4.3](#t-n13-4-3), [T-N13.4.2](#t-n13-4-2), [T-N13.1.3](#t-n13-1-3) |
| 3. Compilación y prueba | Compilado sin AOT · Probado en navegador · «Listo» probado en emulador | [T-N13.1.3](#t-n13-1-3) y [T-N13.3.4](#t-n13-3-4); «Listo», esta sección y [T-N13.5.1](#t-n13-5-1) |
| 4. Firma y canal | Índice firmado y su vencimiento · Verificación como la haría el teléfono · Paquetes retenidos · Retiradas en este índice | [T-N13.5.2](#t-n13-5-2); retenidos y retiradas, esta sección |
| 5. Si sale mal | Corrección hacia adelante o retirada | esta sección |
| 6. Revisión | La lista que tilda quien revisa, con «Publicó», «Revisó» y la fecha | esta sección |

Los apartados que se comentan aquí, completados con la forma del archivo:

```markdown
## 1. La versión

<!-- ¿Es estrictamente mayor que la vigente, sin sufijo de pre-release («-beta», «-rc», que marcan una
     versión de prueba)? Un número que ya salió no se reutiliza, aunque el paquete se haya apartado:
     el teléfono que la vio la recuerda. ¿El commit es alcanzable desde la rama principal?
     ¿Se promueve el MISMO paquete de dev a beta y a prod, o se reconstruyó? Reconstruir es otro paquete. -->

| Versión | Canal | Commit de origen | ¿Mismo paquete que el probado? |
| --- | --- | --- | --- |
| 1.3.0+<commit> | dev | <sha corto> | Sí |

## 3. Compilación y prueba (sólo «Listo»)

<!-- ¿Se abrió en frío y el registro dijo «puente Listo(<versión>)»? ¿Se esperó lo suficiente antes de cerrar? -->

| … | «Listo» probado en emulador |
| --- | --- |
| … | API 33, WebView 109 · Diagnóstico: current 1.3.0 · pendiente: no |

## 4. Firma y canal (retenidos y retiradas)

<!-- ¿El servidor retiene al menos 3 paquetes firmados por canal y mayor del puente?
     ¿Hay alguna versión mala para listar en «retiradas» con esta misma firma? -->

| … | Paquetes retenidos | Retiradas en este índice |
| --- | --- | --- |
| … | 3 | 1.2.0+<commit> |

## 5. Si sale mal

<!-- ¿Qué versión mayor saldría con el arreglo? ¿Quién firma la retirada? Nunca «volver a publicar la anterior». -->

Corrección hacia adelante o retirada: si falla, retirar 1.3.0 y publicar 1.3.1.
```

El apartado 6 repite como casillas lo que piden los cinco anteriores: quien revisa no tilda una casilla sin ver el dato en su tabla. Los valores son ILUSTRATIVO: una publicación inventada, después de la 1.2.0 del ejemplo. La plantilla sale de la plantilla de publicación de `T01` (§7, L226-L240) y de la lista de verificación de publicación de `MFG` (§3.10, L815-L823); los campos «Probado en navegador» y «Corrección hacia adelante o retirada», con esos nombres, son criterio de esta guía.

**Lista de verificación.**
- [ ] La versión es mayor que la vigente, sin pre-release, y nunca se usó.
- [ ] El índice está firmado con la clave activa y `verificar` dio OK.
- [ ] «Listo» se vio en un emulador, con «Marca pendiente: no» en «Diagnóstico».
- [ ] El canal retiene al menos tres paquetes firmados.
- [ ] Hay escrito un plan hacia adelante: la versión del arreglo o la retirada.

**Fuentes.**
- UICascaron, commit `e63fe48`: `Developer-Guide.md` (L176), `01-Actualizacion-Sin-Tienda.md` (`T01`, L66, L198-L200, §7 L226-L240) y `MAUI-Framework-Developer-Guide.md` (L290-L294, L614, L669-L674, L699, L714, L748, L777, L813, §3.10 L815-L823); etiqueta `v0.1.5`: `Demo/src/UICascaron.Content.Kit/Bridge/BridgeSession.cs` (L125), `Demo/src/UICascaron.Content.Kit/build/UICascaron.Content.Kit.targets` (L16-L21) y `Demo/scripts/guion.sh` (L172); etiqueta `v0.1.3`: `Demo/src/UICascaron.Core/Update/Actualizador.cs` (L97-L111, L127-L130, L412) y `Demo/scripts/guion.sh` (L470-L471).
- Android Open Source Project, *A/B (seamless) system updates*, https://source.android.com/docs/core/ota/ab.
- `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/capturas/` de este repositorio.

<a id="u-n13-6"></a>
## U-N13.6 Sin red y con cuenta

Marca PPS: opcional

**Qué es.** En el camino no hay señal, y un hallazgo que la cuadrilla registra no puede esperar a que la haya, ni perderse si el teléfono se apaga, ni llegar dos veces al servidor porque el envío se repitió. Esta unidad enseña dónde queda guardado el hallazgo en el teléfono, dónde espera hasta que vuelve el servidor, por qué llega una sola vez, qué se puede hacer sin señal y en nombre de quién se envía. Son los capítulos 5, «Trabajo sin red: base local y outbox», y 6, «Red y sesión del dispositivo», del libro de UICascaron (L1099 y L1295). Del lado del servidor, el capítulo construye un receptor que no duplica; meterlo en la API de la guía 1, con su base y su identidad, es la integración de [U-N13.8](#u-n13-8).

**Para quién.** El practicante que escribe la captura del caso: el escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», y el E2, el alta de un activo con valores de catálogo, cuando se hace desde el teléfono. Los contextos que cambian algo son C2, en su rama «captura MAUI sin conexión», y C5, el estado de carga del dato, que aquí suma «pendiente de subir». Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia: [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos); C1 es el método, tradicional (B) o con SDD (C). También le sirve a quien escribe la API que recibe lo que manda el teléfono.

**Qué deja.** Explicar dónde queda un hallazgo tomado sin señal, cuándo sale y en nombre de quién, y levantar un receptor que, ante el mismo envío dos veces, deja un solo registro con su autor y su hora. Se comprueba con el punto 5 de la definición de terminado del Plan de Trabajo de la PPS, «fecha y autor en toda escritura»: en [T-N13.6.3](#t-n13-6-3), dos `curl` iguales dejan un registro con la hora de recepción y el autor tomado del token, y en [T-N13.6.5](#t-n13-6-5), un pedido sin token no escribe nada.

**Qué hay que saber antes.**
- [U-N13.4](#u-n13-4) (esta guía, «El puente de capacidades»): las pantallas le piden todo al contenedor nativo por un solo método, y las acciones del negocio pasan por ahí.
- [U-N2.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) (guía 1): el mapeo, el repositorio y la confirmación de varios cambios en una transacción ([T-N2.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3)); y [U-N2.7](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) (guía 1), el `DbContext` de EF Core.
- [U-N3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3) (guía 1): autenticación, cookie y token Bearer ([T-N3.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-3-2)). Para el autor del envío conviene también [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) (guía 1, «Identidad en la trazabilidad»).
- Con el método B, la historia con criterios: [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3) (guía 3). Con el método C, la especificación: [U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2) (guía 5). Quien no leyó esas guías tiene el resumen en una línea en [T-N13.6.2](#t-n13-6-2), parte 3.
- Para correr el receptor en un contenedor Docker en lugar de instalar .NET: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno).

**Temas.** [T-N13.6.1 Base local](#t-n13-6-1) · [T-N13.6.2 Outbox](#t-n13-6-2) · [T-N13.6.3 Idempotencia y carta muerta](#t-n13-6-3) · [T-N13.6.4 Clases de acción y red](#t-n13-6-4) · [T-N13.6.5 Sesión](#t-n13-6-5)

**Las versiones y las fuentes de este capítulo.** UICascaron, el repositorio público `UICascaron-Framework/UICascaron`, se lee en el commit `e63fe48`: el framework está en borrador, así que cada fragmento va citado «en `e63fe48`» y se lee por su concepto, no como una interfaz estable. Las rutas del receptor y la política de acciones de cada app son posteriores y se leen en el commit `b5a215a`; el cliente que envía, en la etiqueta `v0.1.3` (`c7b7ff4`), con la que se leyó. Cuatro documentos del framework se nombran corto: **el libro** es `MAUI-Framework-Developer-Guide.md`; **la guía del framework**, `Developer-Guide.md`; **el capítulo de red**, `07-Red-Y-Autenticacion.md`; y **el diseño de red**, `Demo/DISENO-RED-Y-AUTENTICACION.md`. Las cifras de tiempo que dan (30 s, 5 s, 10 min, 5 min) son parámetros de la demo, no una norma: el libro lo dice así (L371-L372). Los dos ejemplos que corrieron son EJ-N13.14, con el SDK de .NET 10.0.403 en la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Microsoft.EntityFrameworkCore.Sqlite` 10.0.11 (y, desde su corrida del 2026-12-11, `Microsoft.Bcl.Cryptography` 10.0.16); y EJ-N13.9, con la app de la plantilla `v0.1.2` en un emulador de Android 13 (API 33) con WebView 109. Las dos corridas son del 2026-12-09. El lector instala la `v0.5.3` de UICascaron (`48fd43b`). Antes instalaba la `v0.2.0` (`252f9ca`), que cambia el ingreso con cuenta: el 2026-12-18, EJ-N13.14 volvió a correr, sin cambio de versiones, otra vez 10 de 10 (su `SALIDA.md`, «Cuarta corrida»), y con ella corrió el ingreso con cuenta de EJ-N13.9, por `curl` (su `SALIDA.md` §8). La parte de EJ-N13.9 en el teléfono no corrió con la 0.2.0; con la `v0.5.3` corrió en un teléfono Android 13 (arm64), el 2026-12-19: sin servidor y de vuelta en línea, el ingreso con cuenta, el permiso de la cámara y el desbloqueo con la seguridad del teléfono (su `SALIDA.md` §9). «Sin red» sigue siendo la corrida de la 0.1.2 en el emulador. EJ-N13.14 corrió otra vez con la `v0.5.0`, 10 de 10 (su `SALIDA.md`, «Corrida con UICascaron 0.5.0»), y su receptor y sus paquetes no cambian hasta la 0.5.3. Lo que muestran los ejemplos que corrieron con la 0.1.5, la 0.1.3 o la 0.1.2 queda como corrió, con su versión dicha.

<a id="t-n13-6-1"></a>
### T-N13.6.1 Base local

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: ninguno

#### 1. Resumen ejecutivo

**Qué se aprende.** Contra qué datos trabaja una pantalla del teléfono cuando no hay señal, quién escribe en ellos y por qué no son una copia de lo que tiene el servidor.

**Qué se necesita.** [U-N13.4](#u-n13-4): el contenido le pide todo al contenedor nativo por el puente. [U-N2.7](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7) (guía 1): qué es un `DbContext`.

En el panel de la guía 1, cada clic va al servidor y la base está allá. En el teléfono, el hallazgo tiene que quedar guardado en el momento, haya o no señal, y sobrevivir a que la app se cierre. Por eso la app de UICascaron trabaja siempre contra una base que vive en el teléfono, y la red es algo que a veces está. Esa base es del contenedor nativo: las pantallas del contenido no la tocan, le piden que guarde. Esta sección muestra esa base, quién es su dueño y qué guarda. El artefacto que deja, un documento guardado en la base del teléfono, es el que la sección siguiente pone en cola para el servidor.

#### 2. Definición

**¿Contra qué datos trabaja una pantalla del teléfono, si no sabe si va a tener red en los próximos minutos ni en las próximas horas?**

**Respuesta: contra una base de datos que vive en el teléfono, SQLite manejada con EF Core, que la app trata como la fuente de verdad; la red es un recurso que puede faltar.**

Resuelve que la persona pueda trabajar en el camino sin esperar a nadie: lo que guarda queda guardado aunque no haya señal y aunque la app se cierre. El libro lo dice así: «Una app **offline-first** trabaja siempre contra su base local y trata la red como un recurso que puede faltar. En la demo, el contenedor nativo guarda documentos, definiciones y versiones de contenido en SQLite con EF Core» (libro en `e63fe48`, L352-L354). *Offline-first* quiere decir «primero sin conexión»: la app se diseña para el caso sin red, y la red es la excepción feliz. **SQLite** es un motor de base de datos que es un solo archivo, sin servidor aparte; EF Core es el mismo que usa la guía 1 con PostgreSQL, con otro proveedor. **Qué no es:** una caché de la API. Una caché es una copia de lo que tiene el servidor, que se puede tirar y volver a pedir. Lo que la persona registró en el camino no existe todavía en el servidor, y no se puede tirar: «El teléfono es la fuente de verdad de **lo que la persona hizo**, y el servidor es la fuente de verdad de **lo que la organización aceptó**» (libro, L1121).

**¿Quién escribe en esa base, si las pantallas de negocio se bajan por la red y cambian seguido?**

**Respuesta: sólo el contenedor nativo: el contenido le pide por el puente que guarde un documento, y las tablas son fijas y viajan por tienda con el contenedor nativo.**

Resuelve que una versión nueva del contenido no pueda romper los datos que ya están en el teléfono. «El contenido no habla con el servidor: le pide al contenedor nativo que guarde, y el contenedor nativo decide cuándo enviar» (libro, L354-L355). El código de las tablas lo dice desde el otro lado: «El cascarón es su dueño: el contenido no hace DDL, sólo guarda documentos JSON por el puente», y el esquema es «un "sobre fijo" de columnas estables. Una actualización de contenido nunca necesita migración» (`Demo/src/UICascaron.Shell/Data/Tablas.cs` en `e63fe48`, L3-L5; DDL son las órdenes que crean o cambian tablas). Un **documento** es un JSON guardado con su colección y su id, como una fila de una tabla genérica. **Qué no es:** la base del servidor de la guía 1. Allá el esquema cambia con migraciones a medida que crece el modelo; aquí, el capítulo del puente del framework lo deja explícito: «El esquema es del cascarón y fijo […]; una actualización de contenido nunca migra» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L96). Si hace falta una columna nueva, sale una versión nueva del contenedor nativo por tienda ([T-N13.1.3](#t-n13-1-3)).

```mermaid
flowchart LR
    P["Pantalla del contenido<br/>(WebView)"] -- "guardar documento<br/>(puente)" --> K["Contenedor nativo"]
    K -- "EF Core" --> B[("SQLite del teléfono<br/>documentos · outbox · versiones")]
    K -. "cuando haya red<br/>(T-N13.6.2)" .-> S["Servidor"]
```

La pantalla nunca llega a la base ni al servidor: llega al contenedor nativo, y el contenedor nativo decide. Lo que deja esta sección es el documento guardado en la base del teléfono. La pregunta siguiente es cómo sale de ahí hacia el servidor sin perderse: ahí entra el outbox ([T-N13.6.2](#t-n13-6-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El hallazgo se guarda como documento en la base del teléfono en el mismo toque, con señal o sin ella | C2: es lo que hace posible la rama «captura MAUI sin conexión»; el panel web no la tiene ([T-N13.1.1](#t-n13-1-1)) |
| E2 | El alta de un activo desde el teléfono guarda su documento igual que el hallazgo | C5: el documento existe en el teléfono antes que en el servidor; hasta que sale, está «pendiente de subir» ([T-N13.6.2](#t-n13-6-2)) |
| E1 | Los datos que la app baja del servidor, como los tramos del día, se guardan en la misma tabla de documentos, en una colección reservada (`_referencias`), sin cambiar las tablas (diseño de red en `b5a215a`, L408-L410) | — |
| E4 | Una prueba de la compuerta del framework vigila el modelo compilado de la base, después de una falla que dejaba el outbox sin enviar (`Demo/src/UICascaron.Shell/Data/ContextoDelCascaron.cs` en `e63fe48`, L23-L26; la compuerta es [T-N13.7.1](#t-n13-7-1)) | C1: con B o con C, la compuerta es la misma |
| E3, E6, E7 | No aplica: la edición en QGIS, la revisión en oficina y el paso del problema a las tareas no usan la base del teléfono | — |

#### 4. Ejemplos concretos

Este tema no tiene ejemplo con id. Su ejemplo es leer, en el repositorio del framework, dónde está la base y qué guarda. Para verlo en tu máquina:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git show e63fe48:Demo/src/UICascaron.Shell/Data/Tablas.cs | sed -n 1,8p
git show e63fe48:Demo/src/UICascaron.Shell/Data/Tablas.cs | sed -n 69,81p
git show e63fe48:Demo/src/UICascaron.Shell/Data/DbSqlite.cs | sed -n 8,16p
git show e63fe48:Demo/src/UICascaron.Shell/Data/ContextoDelCascaron.cs | sed -n 10,21p
```

**1. Qué guarda el contenido: un documento** (`Tablas.cs` en `e63fe48`, L69-L81):

```csharp
/// <summary>P5 — Un documento JSON del contenido: colección, id, versión de forma y el JSON tal cual.</summary>
public sealed class FilaDeDocumento
{
    public string Coleccion { get; set; } = "";
    public string Id { get; set; } = "";
    public int VersionDeForma { get; set; }

    /// <summary>Sube en cada cambio; con versionEsperada el puente rechaza el cambio de otro (D-04).</summary>
    public int Version { get; set; }

    public string Json { get; set; } = "";
    public long ActualizadoEn { get; set; }
}
```

El contenido no define tablas: manda una colección («hallazgos»), un id y el JSON. `VersionDeForma` dice con qué forma de JSON se escribió, para que una versión nueva del contenido pueda leer lo que escribió la anterior. `Version` sube en cada cambio del mismo documento. Las fechas van como milisegundos desde 1970 (un `long`), porque «SQLite no compara ni ordena DateTimeOffset» (mismo archivo, L7).

**2. Cómo se abre la base** (`Demo/src/UICascaron.Shell/Data/DbSqlite.cs` en `e63fe48`). El comentario de la clase da las dos reglas que importan: «Un DbContext nuevo por operación (EF Core no es seguro entre hilos) y un semáforo para que el puente, el sincronizador y el actualizador no escriban a la vez sobre el mismo archivo» (L9-L10). La base la usan tres actores a la vez: la pantalla que guarda, el sincronizador que envía ([T-N13.6.2](#t-n13-6-2)) y el actualizador que baja contenido nuevo ([U-N13.5](#u-n13-5)). Un **semáforo** es un turno: deja pasar a uno y los demás esperan. El mismo comentario explica por qué las consultas salen compiladas de antemano: en iOS no hay código generado en tiempo de ejecución (L12-L16). Es un detalle del framework, no algo que tengas que repetir.

**3. Las tablas del contenedor** (`ContextoDelCascaron.cs` en `e63fe48`, L10-L13 y L17-L21): documentos, definiciones de formularios, versiones de contenido, configuración y el outbox. Esta última, con un índice único sobre la clave de idempotencia (L21), es la de las dos secciones que siguen.

La base guarda aunque no haya red: en la corrida de EJ-N13.9, en modo avión, una nota quedó guardada en el teléfono («Notas guardadas: 1»; se ve en [T-N13.6.4](#t-n13-6-4), parte 4).

#### 5. Preguntas guía

- El teléfono se apaga con un hallazgo recién tomado sin señal. Al volver a abrir la app, ¿dónde está ese hallazgo, y qué no se perdió?
  - *Pista:* el primer bloque de la parte 2 y la cita del libro sobre la fuente de verdad.
- Una versión nueva del contenido necesita guardar un campo más en el hallazgo. ¿Hace falta cambiar la base del teléfono? ¿Y si lo que hace falta es una tabla nueva?
  - *Pista:* el segundo bloque de la parte 2 y el punto 1 de la parte 4 (`VersionDeForma`).
- Un compañero propone que la pantalla guarde el hallazgo en una variable y lo mande al servidor «cuando pueda». ¿Qué se pierde si la app se cierra antes?
  - *Pista:* el primer bloque de la parte 2.
- ¿Por qué el contenedor nativo abre un `DbContext` por operación y no uno para toda la app?
  - *Pista:* el punto 2 de la parte 4.
- ¿Cuándo no aplica? Cuando la pantalla sólo muestra lo que el servidor tiene ahora y no tiene sentido sin señal, como un tablero de la oficina: ese lugar es del panel de la guía 1.
  - *Pista:* la fila E5 de la parte 3 y [T-N13.1.1](#t-n13-1-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La pantalla llama a la API y, si no hay red, muestra un error | La pantalla guarda en el teléfono y sigue; el envío es asunto del contenedor |
| El contenido trae sus propias tablas y una migración | El contenido guarda documentos por el puente; las tablas son del contenedor y viajan por tienda |
| La base del teléfono se borra «para sincronizar limpio» | Lo que la persona hizo no se borra hasta que el servidor lo aceptó |

Las tres filas se apoyan en el libro (L352-L355 y L1121) y en `Tablas.cs` (L3-L5); la forma de decirlo es criterio de esta guía.

**Antipatrones.** Tratar la base del teléfono como caché y vaciarla; escribir en ella desde el contenido con otra vía que no sea el puente; cambiar las tablas en una versión de contenido.

**Puntos clave.**
- El teléfono trabaja contra su base y la red es la excepción.
- La base es del contenedor nativo; el contenido guarda documentos por el puente.
- Las tablas son fijas: una versión de contenido nunca migra la base.
- El teléfono es la fuente de verdad de lo que la persona hizo; el servidor, de lo que la organización aceptó.

#### 7. Anexo

El documento que guarda el contenido, comentado con la pregunta que completa cada campo (los nombres, en `e63fe48`):

| Campo | Pregunta |
| --- | --- |
| `Coleccion` | ¿A qué conjunto de documentos pertenece? («hallazgos»). No empieza con «_»: esas colecciones son del contenedor |
| `Id` | ¿Qué documento es? Uno por hallazgo, generado en el teléfono, porque sin red no hay servidor que lo asigne |
| `VersionDeForma` | ¿Con qué forma de JSON se escribió? Sube cuando el contenido cambia la forma |
| `Version` | ¿Cuántas veces cambió? La pone el contenedor nativo |
| `Json` | ¿Qué registró la persona? Los datos, tal cual |
| `ActualizadoEn` | ¿Cuándo cambió por última vez? La pone el contenedor nativo |

**Lista de verificación.**
- [ ] La pantalla guarda por el puente, nunca con un pedido HTTP propio.
- [ ] El id del documento se genera en el teléfono.
- [ ] Ninguna versión de contenido pide una tabla o una columna nueva.
- [ ] Nada que la persona registró se borra antes de que el servidor lo acepte.

**Fuentes.**
Todas las fuentes web de este capítulo se consultaron el 2026-12-09.
- UICascaron (repositorio público `UICascaron-Framework/UICascaron`), https://github.com/UICascaron-Framework/UICascaron, commit `e63fe48`: `MAUI-Framework-Developer-Guide.md` (el libro: L352-L355, L1121), `02-Cascaron-Puente-Y-Capacidades.md` (L96), `Demo/src/UICascaron.Shell/Data/Tablas.cs` (L3-L7, L69-L81), `Demo/src/UICascaron.Shell/Data/DbSqlite.cs` (L9-L16), `Demo/src/UICascaron.Shell/Data/ContextoDelCascaron.cs` (L10-L26); commit `b5a215a`: `Demo/DISENO-RED-Y-AUTENTICACION.md` (el diseño de red: L408-L410).

<a id="t-n13-6-2"></a>
### T-N13.6.2 Outbox

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.8 (E)

#### 1. Resumen ejecutivo

**Qué se aprende.** Dónde espera un hallazgo hasta que vuelve la señal, por qué se escribe junto con el dato y quién decide cuándo sale y cada cuánto se reintenta.

**Qué se necesita.** [T-N13.6.1](#t-n13-6-1): la base del teléfono es del contenedor nativo. [T-N2.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3) (guía 1): qué es confirmar varios cambios en una transacción. Leer C# básico.

Guardar el hallazgo en el teléfono no alcanza: alguien tiene que acordarse de mandarlo cuando vuelva el servidor, aunque la app se haya cerrado en el medio. UICascaron lo resuelve con una tabla de pendientes, el outbox, que se escribe en el mismo instante que el dato, y con un único componente que la vacía cuando puede. Esta sección muestra esa tabla, la escritura conjunta y el sincronizador que envía, con sus tiempos de espera. El artefacto que deja, una fila pendiente con su clave, es el que la sección siguiente usa para que el servidor no duplique.

#### 2. Definición

**¿Dónde espera un hallazgo hasta que vuelve la señal, de modo que no se pierda si la app se cierra entre guardarlo y enviarlo?**

**Respuesta: en el outbox, una tabla de la base del teléfono donde cada operación que necesita al servidor queda como fila pendiente, escrita en la misma transacción que el dato.**

Resuelve el hueco entre «guardé» y «mandé»: si el dato y su fila se escriben juntos, no puede quedar un hallazgo guardado que nadie va a mandar, ni una fila que mande algo que no se guardó. El libro lo define así: «El **outbox** (*transactional outbox*, aplicado al cliente) es una tabla de la base local donde cada operación que necesita servidor queda como fila pendiente, escrita en la misma transacción que el documento» (libro en `e63fe48`, L359-L360), y el capítulo del puente suma lo que lleva cada fila: va «con clave de idempotencia y dueño, hasta que se envía» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L66-L67). Una **transacción** es un grupo de cambios que la base aplica enteros o no aplica: EF Core lo hace solo con cada `SaveChanges`, «all changes in a single call to `SaveChanges` are applied in a transaction. If any of the changes fail, then the transaction is rolled back and none of the changes are applied to the database» (Microsoft Learn, *Transactions - EF Core*); es lo mismo que enseña [T-N2.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3) en el servidor. La idea viene de los servicios del lado del servidor, donde se llama igual: «first store the message in the database as part of the transaction that updates the business entities» (microservices.io, *Pattern: Transactional outbox*); UICascaron la aplica en el teléfono. **Qué no es:** «sincronizar antes de actualizar». El outbox no es una cola que haya que vaciar para seguir: el framework lo pone entre las ideas que descartó, «Ninguna actualización espera a vaciar el outbox ni descarta pendientes» (`02-Cascaron-Puente-Y-Capacidades.md` en `e63fe48`, L97). Tampoco es «mandar desde la pantalla y, si falla, guardar»: eso son dos pasos, y entre los dos se puede perder el dato.

**¿Quién decide cuándo sale cada fila, y cuánto espera para volver a probar si el servidor no respondió?**

**Respuesta: el sincronizador del outbox, el único componente que envía: hace una pasada cada 30 segundos, otra cuando vuelve el servidor o la sesión, y espera por fila un tiempo que se duplica después de cada falla, de 5 segundos a 10 minutos.**

Resuelve que el envío no dependa de que la persona se acuerde ni de que la pantalla esté abierta. El libro da las reglas: «El `SincronizadorDelOutbox` es el único componente que envía filas» (L1211); «Ante una falla de red o del servidor, la fila espera antes del próximo intento: 5 s, 10 s, 20 s y así hasta un máximo de 10 min, sin límite de intentos» (L1242); y corre una pasada «cada 30 s […], al volver la red a un estado con servidor, al volver la sesión a `Activa` […] y cuando la persona toca **«Enviar ahora»**», con un semáforo para que corra «una sola pasada a la vez» (L1246). Esa espera que crece se llama **espera exponencial** (*backoff*): no se martilla a un servidor caído y, si vuelve, la fila sale sola. **Qué no es:** el reintento del chequeo de salud. Los dos esperan y reintentan, pero miden cosas distintas: «el de salud mide si se alcanza el servidor, y el de fila mide si el servidor acepta ese envío» (libro, L1475). El de salud es de [T-N13.6.4](#t-n13-6-4).

```mermaid
sequenceDiagram
    participant P as Pantalla (contenido)
    participant K as Contenedor nativo
    participant B as SQLite (documento + outbox)
    participant S as Sincronizador
    participant R as Receptor (servidor)
    P->>K: guardar y encolar el hallazgo
    K->>B: documento y fila, en un solo SaveChanges
    K-->>P: «Por enviar: 1»
    Note over S: cada 30 s, al volver el servidor o la sesión, o con «Enviar ahora»
    S->>B: primeras filas pendientes de cada entidad
    S->>R: POST con la clave y el token del dueño
    R-->>S: aceptada, rechazada o falla
    S->>B: Enviada, carta muerta o próximo intento
```

El diagrama sigue la figura 5.1 del libro (L1188-L1207), recortada. Lo que deja esta sección es una fila pendiente con su clave. Qué hace el servidor si esa fila le llega dos veces es la pregunta de [T-N13.6.3](#t-n13-6-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El toque que crea el hallazgo escribe también su fila: el hallazgo sale solo cuando vuelve el servidor, sin que la persona haga nada | C2: sin conexión, la fila espera; con conexión, sale en la próxima pasada. C5: mientras espera, el hallazgo está «pendiente de subir» y la app lo cuenta en «Por enviar» |
| E2 | El alta de un activo con valores de catálogo va por la misma cola, con su propia entidad | C5: un alta rechazada por el servidor no frena los hallazgos, que son de otra entidad ([T-N13.6.3](#t-n13-6-3)) |
| E1 | No aplica: bajar los tramos es leer del servidor, no mandarle algo; no pasa por el outbox | — |
| E4 | La lógica de elegir y reintentar es código del contenedor, que se prueba sin teléfono ([T-N13.7.1](#t-n13-7-1)) | — |
| E3, E6, E7 | No aplica: no envían desde el teléfono | — |

**En C1.** Con el método B, el tema parte de dos criterios de la historia: «sin señal, queda pendiente» y «al volver la señal, se envía una vez» (ILUSTRATIVOS; la historia se escribe con [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3), guía 3). Con el método C, los mismos dos criterios van en la especificación como restricciones, y la verificación los contrasta con la compuerta ([U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2), guía 5). El código no cambia: cambia de dónde salen los criterios.

#### 4. Ejemplos concretos

**EJ-N13.8 (E).** Demuestra cómo el contenedor nativo escribe el dato y su fila juntos, y cómo el sincronizador elige, envía y vuelve a intentar. Precondiciones: el repositorio del framework clonado y C# básico; no se corre nada. Resultado esperado: ubicar en el código las cuatro decisiones del sincronizador: si hay servidor, qué filas salen, con qué token, y qué pasa con la fila según la respuesta. Dónde: `Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs` en `e63fe48` (igual en `v0.1.3`), y la escritura conjunta en `Demo/src/UICascaron.Shell/Data/DbSqlite.cs`, en el mismo commit.

```bash
git show e63fe48:Demo/src/UICascaron.Shell/Data/DbSqlite.cs | sed -n 142,172p
git show e63fe48:Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs | sed -n 21,25p
git show e63fe48:Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs | sed -n 99,113p
git show e63fe48:Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs | sed -n 156,173p
```

**1. El dato y su fila, juntos** (`DbSqlite.cs` en `e63fe48`, L142-L172, recortado):

```csharp
public async Task<bool> GuardarYEncolarAsync(FilaDeDocumento documento, FilaDeOutbox fila, CancellationToken ct = default)
{
    using var turno = await TomarTurnoAsync(ct);
    await using var db = NuevoContexto();
    var (clave, enColeccion, conId, corte) = (fila.ClaveIdempotencia, documento.Coleccion, documento.Id, ct);
    if (await db.Outbox.AnyAsync(f => f.ClaveIdempotencia == clave, corte))
        return false;
    // … agrega el documento o lo actualiza (L150-L163) …
    fila.CreadaEn = Ahora;
    fila.ProximoIntentoEn = Ahora;
    db.Outbox.Add(fila);

    // Un solo SaveChanges = una sola transacción de SQLite: el documento y la fila quedan juntos (P5).
    await db.SaveChangesAsync(ct);
    return true;
}
```

Tres cosas para mirar. El turno (`TomarTurnoAsync`) es el semáforo de [T-N13.6.1](#t-n13-6-1). Si la clave de la fila ya está en el outbox, el método devuelve `false` y no escribe nada: guardar dos veces desde la pantalla no encola dos envíos. Y el documento y la fila salen en un solo `SaveChanges`, o sea, en una transacción.

**2. Los tiempos** (`SincronizadorDelOutbox.cs` en `e63fe48`, L23-L25):

```csharp
private static readonly TimeSpan EsperaEntrePasadas = TimeSpan.FromSeconds(30);
private static readonly TimeSpan BackoffInicial = TimeSpan.FromSeconds(5);
private static readonly TimeSpan BackoffMaximo = TimeSpan.FromMinutes(10);
```

**3. Una pasada** (L99-L113, recortado): si hay servidor (`red.Actual.ConServidor`), elige las filas que tocan y las envía una por una; si acaba de volver el servidor, la pasada ignora la espera de cada fila (L107). Sin servidor, no intenta nada. Cuando vuelve, deja en el registro de la app la línea `outbox: volvió el servidor; se envía lo pendiente` (L59). Esa línea salió en la corrida de EJ-N13.9, al volver el receptor ([T-N13.6.4](#t-n13-6-4), parte 4).

**4. Qué pasa con la fila según la respuesta** (L156-L173):

```csharp
var (resultado, detalle) = await receptor.EnviarAsync(fila, token, ct);
fila.Intentos++;
fila.UltimoError = resultado == ResultadoDeEnvio.Aceptada ? null : detalle;

switch (resultado)
{
    case ResultadoDeEnvio.Aceptada:
        fila.Estado = EstadoDeFila.Enviada;
        fila.EnviadaEn = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        break;
    case ResultadoDeEnvio.Rechazada:
        fila.Estado = EstadoDeFila.Rechazada;
        break;
    default:
        var espera = TimeSpan.FromTicks(Math.Min(BackoffMaximo.Ticks, BackoffInicial.Ticks << Math.Min(fila.Intentos - 1, 16)));
        fila.ProximoIntentoEn = DateTimeOffset.UtcNow.Add(espera).ToUnixTimeMilliseconds();
        break;
}
```

`<<` corre los bits a la izquierda: cada lugar duplica el número. Con un intento fallido la espera es 5 s; con dos, 10 s; con tres, 20 s; y desde el octavo, 5 s × 2⁷ = 640 s pasa el tope y queda en 10 minutos. Es la cuenta del código, no una medición. Las filas aceptadas no se borran: quedan como `Enviada`, con la hora. Las rechazadas tampoco: son la carta muerta de [T-N13.6.3](#t-n13-6-3).

**Lo que corrió el framework.** El «Por enviar: 1» del diagrama es la captura que registró UICascaron en su recorrido de la demo anterior: con el receptor parado, una encuesta quedó «Por enviar: 1» y `Pendiente (Connection failure)`, y al levantarlo salió `Enviada (HTTP 201)` (guía del framework en `e63fe48`, L220-L221). El capítulo de red registra otra corrida: con el receptor de nuevo en marcha, «la app pasó sola a `EnLinea` en 6,4 s y la fila se envió a +0,57 s, con dueño `encuestador`» (`07-Red-Y-Autenticacion.md` en `e63fe48`, L249-L250). Son corridas del framework sobre su demo anterior, que esta guía cita como historia. En la corrida de esta guía con la app de la plantilla, «Por enviar» quedó en 0 en todos los pasos (con la 0.5.3, por debajo de 600 px de ancho, el chip de la cabecera muestra sólo la cifra, «0», y el rótulo «Por enviar: 0» queda en el detalle del estado, a un toque, y para el lector de pantalla: `app.css` en `v0.5.3`, L557-L583; la pantalla de ingreso, sin cabecera, lo escribe entero en el pie: `capturas/0.5.3-telefono-3-ingreso.png`), porque la plantilla no trae un formulario que encole envíos (`Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/SALIDA.md`, §4): ver una fila propia pendiente y salir queda para la integración, [U-N13.8](#u-n13-8).

#### 5. Preguntas guía

- La app se cierra justo después de que la persona tocó «Guardar», sin señal. ¿Puede quedar el hallazgo guardado y sin fila en el outbox? ¿Por qué?
  - *Pista:* el punto 1 de la parte 4 y la cita de EF Core del primer bloque de la parte 2.
- El servidor estuvo caído una hora y la fila ya falló varias veces. ¿Cuánto espera la fila para el próximo intento, y qué pasa cuando el servidor vuelve?
  - *Pista:* el punto 4 de la parte 4 (la cuenta) y el punto 3 (la reconexión).
- Te proponen que la pantalla de captura muestre «Enviando…» y espere la respuesta del servidor antes de dejar tomar el hallazgo siguiente. ¿Qué regla del sincronizador contradice, y qué ve la persona en el camino?
  - *Pista:* el segundo bloque de la parte 2 y la fila E5 de la parte 3.
- ¿Por qué hay dos esperas que crecen, una para la salud y otra para cada fila?
  - *Pista:* el «Qué no es» del segundo bloque de la parte 2.
- ¿Cuándo no aplica? En una acción que sólo tiene sentido con el servidor del otro lado en ese momento, como «Enviar ahora»: esa no se encola, se bloquea sin red ([T-N13.6.4](#t-n13-6-4)).
  - *Pista:* la clase `SoloEnLinea` de [T-N13.6.4](#t-n13-6-4), parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La pantalla guarda el dato y, en otro paso, «agenda» el envío | El dato y su fila se escriben en el mismo `SaveChanges` |
| Cada pantalla reintenta por su cuenta, con su propio temporizador | Un solo sincronizador envía, con una pasada a la vez |
| Reintento fijo cada 5 s, para siempre | Espera que se duplica por fila, con tope, y reconexión que no espera |
| La fila enviada o rechazada se borra | La enviada queda con su hora; la rechazada, a la vista |

La primera y la segunda fila son del libro (L359-L360, L1211, L1246); la tercera, de L1242 y del código (L170); la cuarta es criterio de esta guía, con `EstadoDeFila` de `Tablas.cs` (L57-L67).

**Antipatrones.** Mandar desde el contenido con un pedido HTTP propio; vaciar el outbox antes de actualizar el contenido; poner un límite de intentos que descarta filas en silencio.

**Puntos clave.**
- El outbox es una tabla del teléfono; cada operación que necesita al servidor deja ahí su fila.
- El dato y su fila se escriben en una sola transacción.
- Un solo sincronizador envía: cada 30 s, al volver el servidor o la sesión, o con «Enviar ahora».
- Sin servidor no intenta; con fallas, cada fila espera el doble, hasta 10 minutos.

#### 7. Anexo

La fila del outbox, comentada con la pregunta que completa cada campo (`Tablas.cs` en `e63fe48`, L9-L55; los nombres valen en ese commit):

| Campo | Pregunta |
| --- | --- |
| `ClaveIdempotencia` | ¿Con qué clave reconoce el servidor un reenvío de este mismo envío? Única en la tabla ([T-N13.6.3](#t-n13-6-3)) |
| `Dueno` | ¿En nombre de qué cuenta se manda? Sólo sale con la sesión de esa cuenta ([T-N13.6.5](#t-n13-6-5)) |
| `Accion` | ¿Qué tiene que hacer el servidor? Por ejemplo, «respuestas.crear»; da la ruta del receptor |
| `Entidad` | ¿Con qué otras filas comparte orden? Una fila trabada sólo frena a las de su misma entidad ([T-N13.6.3](#t-n13-6-3)) |
| `VersionPayload`, `VersionContenido` | ¿Con qué forma de cuerpo y con qué versión del contenido se tomó? |
| `EncuestaId`, `VersionDefinicion` | Si es la respuesta a un formulario, ¿con qué definición se tomó? |
| `VersionEsperada` | Si cambia algo que ya existe, ¿qué versión espera encontrar en el servidor? |
| `Payload` | ¿Qué JSON se manda? |
| `Estado` | ¿Está pendiente, enviada o en carta muerta? |
| `Intentos`, `ProximoIntentoEn`, `UltimoError` | ¿Cuántas veces se probó, cuándo se vuelve a probar y qué respondió la última vez? |
| `CreadaEn`, `EnviadaEn` | ¿Cuándo se tomó y cuándo la aceptó el servidor? |

**Lista de verificación.**
- [ ] Toda operación que necesita al servidor deja su fila en el mismo `SaveChanges` que el dato.
- [ ] Cada fila tiene clave, dueño y entidad.
- [ ] Sólo el sincronizador envía.
- [ ] La espera por fila tiene tope y la reconexión la ignora.
- [ ] Ninguna fila se descarta sin quedar a la vista.

**Fuentes.**
- UICascaron, commit `e63fe48`: el libro (L359-L360, L1188-L1211, L1242-L1246, L1475), `02-Cascaron-Puente-Y-Capacidades.md` (L66-L67, L97), `Developer-Guide.md` (la guía del framework: L220-L221), `07-Red-Y-Autenticacion.md` (el capítulo de red: L249-L250), `Demo/src/UICascaron.Shell/Data/DbSqlite.cs` (L142-L172), `Demo/src/UICascaron.Shell/Data/Tablas.cs` (L9-L67), `Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs` (L21-L25, L59, L99-L113, L156-L173).
- Microsoft Learn, *Transactions - EF Core*, https://learn.microsoft.com/en-us/ef/core/saving/transactions (actualizada el 2026-08-31), «Default transaction behavior».
- microservices.io, *Pattern: Transactional outbox*, https://microservices.io/patterns/data/transactional-outbox.html.
- `Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/SALIDA.md` (§4).

<a id="t-n13-6-3"></a>
### T-N13.6.3 Idempotencia y carta muerta

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.8 (E, ver [T-N13.6.2](#t-n13-6-2)), EJ-N13.14 (AC: construido y corrido con el SDK 10.0.403, 2026-12-09; otra vez el 2026-12-11, con las versiones de la `v0.1.5`, y el 2026-12-18, sin cambio de versiones con la `v0.2.0`)

#### 1. Resumen ejecutivo

**Qué se aprende.** Por qué el servidor no guarda dos hallazgos cuando el teléfono manda el mismo dos veces, quién garantiza eso de verdad, y qué pasa con un envío que el servidor rechaza.

**Qué se necesita.** [T-N13.6.2](#t-n13-6-2): cada fila del outbox lleva una clave. [T-N3.1.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-3) (guía 1): los códigos de respuesta HTTP y `ProblemDetails`. Leer C# básico y un endpoint de ASP.NET Core ([U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1), guía 1).

El sincronizador reintenta hasta que el servidor acepta. Eso tiene un costo: si el servidor guardó el hallazgo y la respuesta se perdió en el camino, el teléfono no se entera y lo vuelve a mandar. Sin una defensa, el servidor termina con dos baches donde hubo uno. Esta sección muestra la defensa, una clave por envío, y la construye en un receptor de ASP.NET Core: el mismo envío dos veces deja un solo registro. Muestra también qué hace el teléfono con lo que el servidor rechaza: no lo reintenta ni lo borra, lo deja a la vista. El artefacto que deja, el receptor que no duplica, es el que la sección [T-N13.6.5](#t-n13-6-5) completa con el autor y la integración de [U-N13.8](#u-n13-8) mete en la API de la guía 1.

#### 2. Definición

**Si el teléfono mandó un hallazgo, el servidor lo guardó y la respuesta se perdió en el camino, ¿qué impide que el reintento cree un segundo hallazgo?**

**Respuesta: una clave de idempotencia, un valor único por envío que viaja con cada intento y por el que el servidor reconoce que ya lo recibió: responde lo que guardó la primera vez y no escribe otra vez.**

Resuelve que el teléfono pueda reintentar sin miedo. El libro lo dice así: «Cada fila lleva una `ClaveIdempotencia` única y el receptor deduplica por ella, así que reenviar nunca duplica […]. Esto permite reintentar sin miedo: si el servidor recibió el POST pero la respuesta se perdió, el segundo envío se descarta del lado del servidor» (libro en `e63fe48`, L1215). Una operación es **idempotente** si hacerla dos veces deja lo mismo que hacerla una; la definición de HTTP y sus métodos están en [T-N3.1.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-1-1) (guía 1). `POST` no es idempotente: la clave lo vuelve idempotente. Hay un borrador del IETF que lo estandariza con un encabezado, `Idempotency-Key`, que «can be used to make non-idempotent HTTP methods such as POST or PATCH fault-tolerant» (IETF, *The Idempotency-Key HTTP Header Field*, borrador 09, 2026-11-21; es un borrador, no un estándar). El cliente de UICascaron manda la clave en ese encabezado (`ClienteDelReceptor.cs` en `v0.1.3`, L59) y también en el cuerpo, en `ClaveIdempotencia` (`Demo/src/UICascaron.Core/Red/Referencias.cs` en `v0.1.3`, L27-L38). **Qué no es:** el id del documento. Dos acciones sobre el mismo hallazgo, por ejemplo el alta y una anulación, son dos envíos con dos claves: «La clave no es el id del documento: dos acciones sobre la misma acta (alta y anulación) son dos envíos» (diseño de red en `b5a215a`, L414). Tampoco es «buscar antes de insertar»: la búsqueda sola no alcanza, como muestra la pregunta siguiente.

**¿Qué garantiza que haya un solo registro si dos reenvíos con la misma clave llegan al mismo tiempo y los dos buscan antes de que el otro escriba?**

**Respuesta: la base del servidor, con un índice único sobre la columna de la clave: el segundo `INSERT` falla, y el receptor lo trata como un reenvío.**

Resuelve la carrera entre dos pedidos simultáneos, que una búsqueda previa no puede cerrar: los dos buscan, los dos no encuentran, los dos escriben. Un **índice único** es una regla de la base: no puede haber dos filas con el mismo valor en esa columna. En EF Core se declara con `HasIndex(…).IsUnique()`, y «Attempting to insert more than one entity with the same values for the index's column set will cause an exception to be thrown» (Microsoft Learn, *Indexes - EF Core*, «Index uniqueness»). La parte 4 lo prueba: sin la búsqueda previa, todo sigue en verde; sin la búsqueda y sin el índice, el mismo envío dos veces deja dos registros. El teléfono hace lo mismo de su lado: el outbox tiene un índice único sobre la clave (`ContextoDelCascaron.cs` en `e63fe48`, L21). **Qué no es:** un cerrojo en la memoria del servidor, que vale para un solo proceso; con dos copias del servidor, sólo la base ve todos los pedidos (criterio de esta guía).

**¿Qué pasa con una fila que el servidor rechazó, o con una que reintentar no va a arreglar?**

**Respuesta: queda en carta muerta: sigue en la base del teléfono con estado `Rechazada` o `Error`, no se reintenta sola, no se borra, y se muestra a la persona y en la pantalla de Diagnóstico.**

Resuelve que un envío que no puede entrar no se pierda en silencio ni bloquee a todos los demás. El libro: «`Rechazada` (el servidor la rechazó) y `Error` (algo que reintentar no arregla, como un payload ilegible) forman la **carta muerta** (*dead letter*): **no se borran**, se muestran al usuario y en la pantalla de Diagnóstico» (L1250). El nombre viene del correo: la carta que no se puede entregar ni devolver. Qué cuenta como rechazo lo decide el cliente que envía: una respuesta 2xx es aceptada, «también la repetida»; 401, 408, 429 y 5xx se reintentan; cualquier otro 4xx es carta muerta (`Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` en `v0.1.3`, L27-L30 y L72-L78). Una carta muerta traba sólo a su **entidad**, el grupo de filas que tienen que salir en orden: «En cada pasada sale como mucho la primera fila pendiente de cada entidad, y si la primera fila de una entidad está en carta muerta, esa entidad queda trabada» (L1225), y «una encuesta rechazada no frena las respuestas de otra encuesta» (L1238). En la plantilla, la entidad de una acción es el documento: el alta y la anulación del mismo hallazgo salen en orden, y un alta trabada no frena el alta de otro hallazgo (`Demo/src/UICascaron.Shell/Red/AtencionDeAcciones.cs` en `v0.1.3`, L83: «el orden es por documento»). Cada respuesta a un formulario es su propia entidad (`Demo/src/UICascaron.Shell/Bridge/DespachadorDelPuente.cs` en `v0.1.3`, L245). **Qué no es:** reintentar sin control. Un 409 o un 403 no se arreglan solos; reintentarlos para siempre gasta y esconde el problema. Tampoco es borrar el error para que la cuenta quede en cero.

```mermaid
stateDiagram-v2
    [*] --> Pendiente: guardar y encolar
    Pendiente --> Pendiente: falla de red o del servidor (espera)
    Pendiente --> Enviada: 2xx, también «repetido»
    Pendiente --> Rechazada: otro 4xx
    Pendiente --> Error: falla que reintentar no arregla
    Enviada --> [*]
```

El diagrama es la figura 5.2 del libro (L1252-L1262), con los códigos del cliente. De `Rechazada` y `Error` no sale ninguna flecha: la carta muerta queda a la vista.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El hallazgo llega una sola vez aunque la señal se corte en el medio de la respuesta y el teléfono lo reenvíe | C2: es el caso normal sin conexión estable, no una rareza. C5: un hallazgo rechazado queda en el teléfono, visible, hasta que alguien decide |
| E2 | El alta de un activo con un valor que el servidor no acepta va a carta muerta y no frena los hallazgos, que son otra entidad | C5: la carta muerta es un dato que no entró; no prueba que falte la función |
| E1 | No aplica: leer los tramos con `GET` ya es idempotente, y no deja filas | — |
| E4 | Las pruebas del receptor, con la falla provocada vista en rojo, son las que una CI correría en cada cambio | C1: con B o con C, la prueba es la misma |
| E3, E6, E7 | No aplica: no envían desde el teléfono | — |

#### 4. Ejemplos concretos

**EJ-N13.8 (E, ver [T-N13.6.2](#t-n13-6-2)).** De la lectura del sincronizador, esta sección usa sólo dos cosas. La primera es el orden por entidad (`SincronizadorDelOutbox.cs` en `e63fe48`, L130-L136): sale la primera fila sin enviar de cada entidad, y si esa está en carta muerta, la entidad queda trabada. La segunda es cómo el cliente clasifica la respuesta (`ClienteDelReceptor.cs` en `v0.1.3`, L72-L78):

```csharp
if (respuesta.IsSuccessStatusCode) return (ResultadoDeEnvio.Aceptada, detalle);
// Folio 038, P4 — 401: la sesión dejó de valer, la fila no tiene la culpa. Se reintenta (ManejadorDeSesion
// ya le avisó a la sesión, que renueva una vez o pasa a Revocada y deja de enviar).
if (respuesta.StatusCode == HttpStatusCode.Unauthorized) return (ResultadoDeEnvio.Reintentar, detalle);
if (respuesta.StatusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests || codigo >= 500)
    return (ResultadoDeEnvio.Reintentar, detalle);
return (ResultadoDeEnvio.Rechazada, detalle);
```

**EJ-N13.14 (AC: construido y corrido).** Demuestra que el mismo envío dos veces deja un solo registro en el servidor, y que lo garantiza el índice único, no la búsqueda. Es un receptor de ASP.NET Core con las tres rutas que llama la app de UICascaron (más la de fotos, que se suma en [T-N13.8.4](#t-n13-8-4); el `Program.cs` y las 10 pruebas de esta sección son de antes de esa ruta, y hoy el ejemplo tiene 14), `POST /acciones/{accion}`, `POST /respuestas` y `GET /referencias/{conjunto}` (diseño de red en `b5a215a`, L408-L418; el cliente, en `v0.1.3`), más dos rutas para mirar: `GET /salud` y `GET /envios`, que lista lo que llegó de quien pregunta. Precondiciones: .NET 10 o Docker, con el SDK, la imagen y los paquetes de la apertura; las versiones de los paquetes salen de `Ejemplos/07-Movil/Directory.Packages.props`, que importa el de la raíz. La app que manda con este receptor tiene que tener cuenta: ver el límite del punto 5. Los datos (un bache en el tramo `RN99990020`, las cuentas `agente.norte` y `agente.sur`) son ILUSTRATIVOS. Resultado esperado: 10 pruebas en verde; el primer `curl` responde 201 «nuevo» y el segundo, igual, 200 «repetido», con la misma hora de recepción; `GET /envios` lista un registro. Dónde: `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (`README.md`, `SALIDA.md`, `src/`, `tests/`, `pedidos/`).

**1. El proyecto** (`src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj`) es una API web de .NET 10 (`Microsoft.NET.Sdk.Web`) con sus paquetes sin versión: los dos que usa y `Microsoft.Bcl.Cryptography`, que no usa directo. Ese llega con JwtBearer en 10.0.2, con un aviso de seguridad (`NU1903`), y la referencia directa lo sube a 10.0.16, como hace el receptor de UICascaron `v0.1.5`. Las versiones las fija `Ejemplos/07-Movil/Directory.Packages.props`, alineado con la `v0.1.5`; el `Microsoft.AspNetCore.Components.WebAssembly` 10.0.16 que declara no lo usa ninguno de los dos proyectos (`SALIDA.md`, «Tercera corrida»). Lleva además un `UserSecretsId`, para que la clave que firma los tokens de prueba quede fuera del repositorio.

**2. Dónde queda cada envío: la tabla y su índice único** (`src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs`):

```csharp
using Microsoft.EntityFrameworkCore;

namespace Hallazgos.Receptor.Envios;

/// <summary>Un envío que llegó: una fila por clave de idempotencia.</summary>
public class EnvioRecibido
{
    public int Id { get; set; }
    public required string Clave { get; set; }
    public required string Ruta { get; set; }
    public required string Autor { get; set; }
    public required string Cuerpo { get; set; }
    public DateTimeOffset RecibidoEl { get; set; }
}

public class EnviosDbContext(DbContextOptions<EnviosDbContext> opciones) : DbContext(opciones)
{
    public DbSet<EnvioRecibido> Envios => Set<EnvioRecibido>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var envio = modelo.Entity<EnvioRecibido>();
        envio.ToTable("Envios");
        envio.HasKey(e => e.Id);
        envio.Property(e => e.Clave).HasMaxLength(100);
        envio.Property(e => e.Ruta).HasMaxLength(100);
        envio.Property(e => e.Autor).HasMaxLength(200);
        // La clave no se repite, y no lo garantiza el código: lo garantiza la base.
        envio.HasIndex(e => e.Clave).IsUnique();
    }
}
```

Se guarda el cuerpo entero (`Cuerpo`) para poder distinguir un reenvío de un envío distinto que reusó la clave. La base es SQLite para que el ejemplo corra en un solo contenedor; la guía 1 usa PostgreSQL, y el índice único se declara igual.

**3. Cómo decide: una vez por clave** (`src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs`):

```csharp
using Microsoft.EntityFrameworkCore;

namespace Hallazgos.Receptor.Envios;

public enum ResultadoDelRegistro { Nuevo, Repetido, DeOtraIdentidad, OtroCuerpo }

/// <summary>
/// Guarda un envío una sola vez por clave. Con la misma clave, el mismo autor y el mismo cuerpo, es un reenvío:
/// responde lo que ya guardó y no escribe otra fila. Con la misma clave y otro autor, o con otro cuerpo, no es un
/// reenvío: lo rechaza (en el teléfono, un rechazo es carta muerta).
/// </summary>
public class RegistroDeEnvios(EnviosDbContext db, TimeProvider reloj)
{
    public async Task<(ResultadoDelRegistro Resultado, EnvioRecibido Guardado)> RegistrarAsync(
        string clave, string ruta, string autor, string cuerpo, CancellationToken ct)
    {
        // El camino corto: si la clave ya está, no se intenta escribir.
        var existente = await db.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.Clave == clave, ct);

        if (existente is null)
        {
            var nuevo = new EnvioRecibido
            {
                Clave = clave, Ruta = ruta, Autor = autor, Cuerpo = cuerpo, RecibidoEl = reloj.GetUtcNow()
            };
            db.Envios.Add(nuevo);
            try
            {
                await db.SaveChangesAsync(ct);
                return (ResultadoDelRegistro.Nuevo, nuevo);
            }
            catch (DbUpdateException)
            {
                // Otro pedido con la misma clave escribió entre la búsqueda y este INSERT, y el índice único lo frenó.
                // Se lee lo que guardó el otro y se sigue como con un reenvío.
                db.ChangeTracker.Clear();
                existente = await db.Envios.AsNoTracking().SingleAsync(e => e.Clave == clave, ct);
            }
        }

        if (existente.Autor != autor)
            return (ResultadoDelRegistro.DeOtraIdentidad, existente);
        if (existente.Ruta != ruta || existente.Cuerpo != cuerpo)
            return (ResultadoDelRegistro.OtroCuerpo, existente);
        return (ResultadoDelRegistro.Repetido, existente);
    }
}
```

Las dos defensas están a la vista: la búsqueda (el atajo) y el `catch` del `DbUpdateException`, que es lo que pasa cuando el índice único frena el segundo `INSERT`.

**4. Las rutas** (`src/EJ-N13.14.Hallazgos.Receptor/Program.cs`). El token Bearer (JWT), su claim `sub` y `dotnet user-jwts` se explican en [T-N13.6.5](#t-n13-6-5):

```csharp
using System.Text.Json;
using System.Text.RegularExpressions;
using Hallazgos.Receptor.Envios;
using Hallazgos.Receptor.Identidad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

// El receptor de la app: las tres rutas que la app de UICascaron llama cuando tiene red
// (POST acciones/{accion}, POST respuestas y GET referencias/{conjunto}), con el autor tomado del token
// y la clave de idempotencia de cada envío.
var builder = WebApplication.CreateBuilder(args);

// 1. Quién manda el pedido: el token Bearer. El emisor, la audiencia y la clave que lo firma salen de la
//    configuración, sección Authentication:Schemes:Bearer (en desarrollo, los que deja «dotnet user-jwts»).
//    MapInboundClaims = false: el claim «sub» llega como «sub», sin traducirse a un nombre largo de .NET.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones => opciones.MapInboundClaims = false);
builder.Services.AddAuthorization();

// 2. Dónde queda cada envío: una base SQLite con un índice único sobre la clave (EnviosDbContext).
builder.Services.AddDbContext<EnviosDbContext>((servicios, opciones) =>
    opciones.UseSqlite(servicios.GetRequiredService<IConfiguration>().GetConnectionString("Envios")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<RegistroDeEnvios>();

var app = builder.Build();

// La base se crea al arrancar, sin migraciones: el ejemplo enseña la clave, no el esquema (las migraciones son de la guía 1).
using (var alcance = app.Services.CreateScope())
    alcance.ServiceProvider.GetRequiredService<EnviosDbContext>().Database.EnsureCreated();

app.UseAuthentication();
app.UseAuthorization();

// Libre: para saber si el servidor responde (la app distingue «hay red» de «hay servidor»).
app.MapGet("/salud", () => Results.Ok(new { estado = "ok" }));

// Todo lo demás pide un token válido: sin token, 401.
var receptor = app.MapGroup("").RequireAuthorization();

// Una acción de la app (en el teléfono, una fila «accion:hallazgos.alta» del outbox).
receptor.MapPost("/acciones/{accion}", async (string accion, EnvioDeAccion envio, HttpContext http,
        RegistroDeEnvios registro, CancellationToken ct) =>
    envio.Accion != accion
        ? Problema(400, "la acción del cuerpo no coincide con la ruta")
        : await Registrar(http, registro, $"acciones/{accion}", envio.ClaveIdempotencia, envio, ct));

// La respuesta a un formulario del framework (fila «respuestas.crear»).
receptor.MapPost("/respuestas", (EnvioDeRespuesta envio, HttpContext http, RegistroDeEnvios registro,
        CancellationToken ct) =>
    Registrar(http, registro, "respuestas", envio.ClaveIdempotencia, envio, ct));

// Un conjunto de datos de referencia: { version, datos }, desde referencias/{conjunto}.json.
receptor.MapGet("/referencias/{conjunto}", (string conjunto, IWebHostEnvironment entorno) =>
{
    if (!Regex.IsMatch(conjunto, "^[a-z0-9][a-z0-9._-]{0,63}$"))
        return Problema(400, "id de conjunto inválido");
    var archivo = Path.Combine(entorno.ContentRootPath, "referencias", conjunto + ".json");
    return File.Exists(archivo)
        ? Results.Text(File.ReadAllText(archivo), "application/json")
        : Problema(404, $"no hay conjunto «{conjunto}»");
});

// Lo que llegó de quien pregunta, y nada de otro: para ver cuántos registros dejó un envío doble.
receptor.MapGet("/envios", async (HttpContext http, EnviosDbContext db, CancellationToken ct) =>
{
    var autor = AutorDelToken.De(http.User);
    var envios = await db.Envios.AsNoTracking()
        .Where(e => e.Autor == autor)
        .OrderBy(e => e.Id)
        .ToListAsync(ct);
    return Results.Ok(envios.Select(e => Recibo.De(e, "guardado")));
});

app.Run();

// Lo común de las dos rutas que escriben: la clave, el autor y lo que dice el registro.
static async Task<IResult> Registrar<T>(HttpContext http, RegistroDeEnvios registro, string ruta,
    string? clave, T envio, CancellationToken ct)
{
    if (string.IsNullOrWhiteSpace(clave))
        return Problema(400, "falta claveIdempotencia");
    var encabezado = http.Request.Headers["Idempotency-Key"].ToString();
    if (encabezado.Length > 0 && encabezado != clave)
        return Problema(400, "Idempotency-Key no coincide con claveIdempotencia");

    var autor = AutorDelToken.De(http.User);                          // del token, nunca del cuerpo
    var cuerpo = JsonSerializer.Serialize(envio, JsonSerializerOptions.Web);
    var (resultado, guardado) = await registro.RegistrarAsync(clave, ruta, autor, cuerpo, ct);

    return resultado switch
    {
        ResultadoDelRegistro.Nuevo => Results.Json(Recibo.De(guardado, "nuevo"), statusCode: 201),
        ResultadoDelRegistro.Repetido => Results.Json(Recibo.De(guardado, "repetido"), statusCode: 200),
        ResultadoDelRegistro.DeOtraIdentidad => Problema(403, "la clave pertenece a otra identidad"),
        _ => Problema(409, "la clave ya se usó con otro envío")
    };
}

static IResult Problema(int status, string detalle) => Results.Problem(detail: detalle, statusCode: status);

// Para que las pruebas levanten este programa con WebApplicationFactory<Program>.
public partial class Program;
```

`AutorDelToken`, en `Identidad/AutorDelToken.cs`, es de [T-N13.6.5](#t-n13-6-5).

**Los contratos: lo que llega y lo que vuelve** (`src/EJ-N13.14.Hallazgos.Receptor/Envios/Contratos.cs`, entero en la carpeta del ejemplo). `EnvioDeAccion` y `EnvioDeRespuesta` siguen la forma del envío de UICascaron, con su `ClaveIdempotencia` y sin campo de autor, porque el autor sale del token; `Recibo` es la forma de las respuestas del punto 7: la clave, la ruta, el autor, la hora de recepción y el estado.

Las 10 pruebas (`tests/EJ-N13.14.Hallazgos.Receptor.Tests/EnvioIdempotenteTests.cs`) levantan el receptor dentro de la prueba; una manda cuatro pedidos a la vez con la misma clave y espera un 201, tres 200 y un registro. Las levanta un ayudante, con una base propia por prueba y un emisor de tokens de prueba (el **emisor** es quien firma los tokens; en producción, el servidor de identidad de [T-N13.6.5](#t-n13-6-5)) (`tests/EJ-N13.14.Hallazgos.Receptor.Tests/ReceptorDePrueba.cs`, entero en la carpeta del ejemplo): es una `WebApplicationFactory<Program>` que apunta la base a un archivo SQLite temporal y valida los tokens con un emisor, una audiencia y una clave de prueba; `ClienteDe(sub)` da un cliente que manda el token de ese `sub`, o ninguno si `sub` es nulo. Todos los tokens que emite duran 5 minutos: ninguna de las 10 pruebas usa un token vencido.

**5. Lo que el receptor responde, y qué hace el teléfono con eso:**

| Llega una clave… | Responde | En el teléfono |
| --- | --- | --- |
| nueva | 201 «nuevo», y la guarda | aceptada: la fila pasa a `Enviada` |
| ya guardada, del mismo autor y con el mismo cuerpo | 200 «repetido», sin escribir | aceptada: la fila pasa a `Enviada` |
| ya guardada, de otro autor | 403 | carta muerta |
| ya guardada, con otro cuerpo | 409 | carta muerta |
| sin token, o con uno vencido (los dos, corridos) | 401 | con cuenta, se reintenta: la sesión dejó de valer, la fila no tiene la culpa |

**Un límite: este receptor pide cuenta.** Exige token en todas las rutas salvo `/salud` (`Program.cs`, el grupo `RequireAuthorization()`). Una app sin cuenta, como la de la plantilla de esta guía (captura 5 de EJ-N13.9, en [T-N13.6.4](#t-n13-6-4)), manda sin token: el cliente sólo pone el encabezado `Authorization` si hay un token del dueño, y en modo sin cuenta no lo hay (`ClienteDelReceptor.cs` en `v0.1.3`, L49 y L60-L61). Según el código, contra este receptor cada fila recibiría 401, que el cliente reintenta (L75): quedaría pendiente sin fin, sin llegar nunca a carta muerta (SIN VERIFICAR: ninguna corrida de la guía juntó la app con este receptor). El receptor de prueba de UICascaron, en cambio, exige token sólo cuando se configura con un emisor (`RecepcionDeAcciones.cs` en `v0.1.3`, L72-L77). Cómo se junta la app sin cuenta con un receptor que toma el autor del token se decide en la integración, [T-N13.8.3](#t-n13-8-3).

Una diferencia que conviene conocer. Para «misma clave, otro cuerpo», el borrador del IETF dice: «If there is an attempt to reuse an idempotency key with a different request payload, the resource SHOULD reply with an HTTP 422 status code»; y para un reintento que llega mientras el primero se procesa, 409. El receptor de prueba de UICascaron responde 428 (`Demo/tools/UICascaron.Receptor/RecepcionDeAcciones.cs` en `v0.1.3`, L52-L57), y este ejemplo, 409. Para el teléfono los tres son «otro 4xx» y van a carta muerta. Elegir 409 es criterio de este ejemplo; un receptor nuevo puede seguir el borrador. El caso simultáneo, este ejemplo lo resuelve sin 409: espera al índice y responde como a un reenvío.

**6. Cómo se corre.** Las órdenes son las de `SALIDA.md`, pasos 1 a 4, desde la carpeta del ejemplo. Sin .NET instalado, primero se abre el contenedor del SDK desde la raíz del repositorio de guías, con la orden de `README.md`, «Cómo se corre»:

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

La primera corrida montó el repositorio en sólo lectura y trabajó en una copia (`SALIDA.md`, «Qué se corrió»); la segunda corrió esta orden, con escritura, sobre una copia del repositorio (`SALIDA.md`, «Segunda corrida»). Montado con escritura, como aquí, la base `envios.db` queda en tu clon, en la carpeta del proyecto, junto a `bin/` y `obj/`; el `.gitignore` del ejemplo la deja fuera de git. Adentro del contenedor, o con .NET instalado:

```bash
dotnet restore EJ-N13.14-Envio-A-La-API.slnx
dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore
dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build      # 10 de 10 (hoy, 14: 4 de fotos)

cd src/EJ-N13.14.Hallazgos.Receptor
TOKEN=$(dotnet user-jwts create --name agente.norte --output token)
dotnet run -c Release --no-build --launch-profile http &              # http://localhost:5080
PID=$!
for i in $(seq 1 60); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done

curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -H "Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01" -d @../../pedidos/hallazgo.json
# la misma orden otra vez
curl -s http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"
kill $PID           # para el receptor; antes, si seguís, las órdenes de T-N13.6.5, parte 4
```

`.slnx` es un archivo de solución en formato XML: reúne el proyecto del receptor y el de las pruebas, y el SDK 10.0.403 lo compila igual que un `.sln` (`SALIDA.md`, paso 2). El `&` al final de `dotnet run` deja el receptor corriendo de fondo y devuelve la consola para los `curl`; `PID=$!` guarda el número de ese proceso, el bucle `for` espera hasta 60 s a que `/salud` conteste, y `kill $PID` lo para.

El cuerpo que se manda, `pedidos/hallazgo.json` (ILUSTRATIVO):

```json
{
  "accion": "hallazgos.alta",
  "coleccion": "hallazgos",
  "idDelDocumento": "h-0001",
  "claveIdempotencia": "3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01",
  "versionContenido": "1.0.0",
  "versionesDeReferencia": { "plan": 3 },
  "datos": { "clasificacion": "bache", "tramo": "RN99990020", "progresivaKm": 3.25 }
}
```

**7. Lo que salió** (`SALIDA.md`, paso 4a y 4b; de cada respuesta, la línea de estado y el cuerpo):

```text
HTTP/1.1 201 Created
{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"nuevo"}

HTTP/1.1 200 OK
{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"repetido"}

$ curl -s http://localhost:5080/envios -H Authorization: Bearer $TOKEN
[{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"guardado"}]
```

El segundo trae la misma `recibidoEl` que el primero: no escribió, devolvió lo guardado. Con otro cuerpo y la misma clave (`pedidos/hallazgo-otro-cuerpo.json`, que dice «banquina» en lugar de «bache»), el paso 4e respondió `HTTP/1.1 409 Conflict` con `"detail":"la clave ya se usó con otro envío"`.

**8. Las dos fallas provocadas** (`SALIDA.md`, pasos 5 a 7). Cada una cambia una línea con `sed`; antes se guarda una copia de cada archivo, y el paso 7 los vuelve a dejar como estaban. Desde la carpeta del ejemplo (`cd ../..` si venís del punto 6), con el receptor parado:

```bash
cp src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs /tmp/Registro.orig
cp src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs /tmp/Contexto.orig
# falla A: sin la búsqueda previa (queda el índice único)
sed -i "s|var existente = await db.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.Clave == clave, ct);|EnvioRecibido? existente = null;|" src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs
dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release
# falla B: además, sin el índice único
sed -i "s|envio.HasIndex(e => e.Clave).IsUnique();|envio.HasIndex(e => e.Clave);|" src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs
dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release
# falla B con curl, sobre una base nueva (dotnet test ya recompiló)
cd src/EJ-N13.14.Hallazgos.Receptor
ConnectionStrings__Envios="Data Source=/tmp/falla.db" dotnet run -c Release --no-build --launch-profile http &
PID=$!
for i in $(seq 1 60); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done
curl -s -o /dev/null -w "%{http_code}\n" -X POST http://localhost:5080/acciones/hallazgos.alta \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json
# la misma orden otra vez
curl -s http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"
kill $PID
cd ../..
# paso 7: se deshacen las fallas
cp /tmp/Registro.orig src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs
cp /tmp/Contexto.orig src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs
dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release                 # 10 de 10
```

Se usa una base nueva porque la `envios.db` del punto 6 ya tiene la tabla con el índice único, y `EnsureCreated` no toca el esquema de una base con tablas: «If any tables exist (including tables for another `DbContext` class), the schema won't be initialized» (Microsoft Learn, *Create and Drop APIs - EF Core*). `ConnectionStrings__Envios` reemplaza, sólo para ese proceso, la cadena de conexión de `appsettings.json`.

Con la falla A, las 10 pruebas siguen en verde. El registro de EF Core muestra por qué: cada `INSERT` repetido choca con el índice.

```text
---> Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 19: 'UNIQUE constraint failed: Envios.Clave'.
```

Con la falla B, fallan 5 de las 10 pruebas, y con `curl`, sobre una base nueva, el mismo envío dos veces da `201` y `201`, y `GET /envios` lista dos registros con la misma clave y dos horas distintas (18:07:36,537 y 18:07:36,826). La búsqueda es un atajo y el índice es la garantía. La salida completa está en `SALIDA.md`.

#### 5. Preguntas guía

- El teléfono manda un hallazgo, el servidor lo guarda y la señal se corta antes de que llegue la respuesta. ¿Qué ve el servidor en el reintento, y qué responde?
  - *Pista:* el primer bloque de la parte 2 y la tabla del punto 5 de la parte 4.
- Si tuvieras que quedarte con una sola de las dos defensas del receptor, ¿cuál, y qué corrida lo muestra?
  - *Pista:* el segundo bloque de la parte 2 y el punto 8 de la parte 4.
- Llega la misma clave con otro cuerpo. ¿Qué responde este receptor, qué recomienda el borrador del IETF, y qué hace el teléfono en cada caso?
  - *Pista:* la tabla y el párrafo que sigue en el punto 5 de la parte 4, y el código del cliente de EJ-N13.8.
- Una fila de altas de activos quedó en carta muerta. ¿Qué filas siguen saliendo y cuáles quedan esperando?
  - *Pista:* el tercer bloque de la parte 2: qué es la entidad de una acción en la plantilla (`AtencionDeAcciones.cs`, L83).
- ¿Por qué el receptor guarda el cuerpo entero del envío y no sólo la clave?
  - *Pista:* el comentario del punto 2 de la parte 4 y la fila «otro cuerpo» de la tabla del punto 5.
- ¿Cuándo no aplica? En lo que HTTP ya define como idempotente, como leer con `GET` o reemplazar con `PUT`, y en las acciones que no salen del teléfono (las `SoloLocal` de [T-N13.6.4](#t-n13-6-4)).
  - *Pista:* la cita de RFC 9110 del primer bloque de la parte 2, y la fila E1 de la parte 3.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La clave es el id del documento | Una clave por envío; el alta y la anulación del mismo hallazgo son dos claves |
| El servidor busca la clave y, si no está, inserta | Busca como atajo, y un índice único en la base frena el segundo `INSERT` |
| El reenvío vuelve a escribir y responde 201 | El reenvío responde 200 «repetido» con lo que se guardó la primera vez |
| Un 4xx se reintenta para siempre, o se borra | Un 4xx (salvo 401, 408 y 429) va a carta muerta, visible, y traba sólo a su entidad |

La primera fila es del diseño de red (`b5a215a`, L414); la segunda, de las fallas A y B de EJ-N13.14; la tercera, del libro (L1215) y de la salida de EJ-N13.14; la cuarta, del libro (L1225, L1250) y del cliente (`v0.1.3`, L72-L78).

**Antipatrones.** Generar la clave en el servidor (el teléfono no la conoce y no puede reenviarla igual); generar una clave nueva en cada reintento; confiar en la búsqueda previa sin índice; responder 500 cuando el índice frena un `INSERT` repetido, que el teléfono reintentaría para siempre. El receptor de EJ-N13.14 tiene un caso así, corrido, con un token sin `sub` ([T-N13.6.5](#t-n13-6-5), parte 4).

**Puntos clave.**
- Reintentar sin miedo exige una clave por envío, que el servidor reconoce.
- La búsqueda es un atajo; el índice único en la base es la garantía.
- El reenvío responde lo guardado; un envío distinto con la misma clave se rechaza.
- Lo que el servidor rechaza queda en carta muerta: a la vista, sin borrarse y sin trabar a otras entidades.

#### 7. Anexo

El contrato de un receptor que no duplica, comentado con la pregunta que completa cada punto. Sirve para revisar el de la guía 1 en [U-N13.8](#u-n13-8):

| Punto | Pregunta |
| --- | --- |
| Clave | ¿Dónde viene la clave, en el cuerpo, en `Idempotency-Key` o en los dos? Si vienen los dos, ¿se exige que coincidan? |
| Unicidad | ¿Qué columna tiene el índice único? ¿Se probó con dos pedidos a la vez? |
| Reenvío | ¿Qué responde con la misma clave, el mismo autor y el mismo cuerpo? ¿Devuelve lo guardado, sin escribir? |
| Otro cuerpo | ¿Qué responde con la misma clave y otro cuerpo? ¿Es un 4xx que el teléfono manda a carta muerta? |
| Otro autor | ¿Qué responde si la clave la usó otra cuenta? |
| Sin sesión | ¿Responde 401, que el teléfono reintenta, y no escribe nada? |
| Falla del índice | ¿El `INSERT` frenado se trata como reenvío, y no como un 500? |

**Lista de verificación.**
- [ ] La clave la genera el teléfono, una por envío, y no cambia entre reintentos.
- [ ] La tabla del servidor tiene un índice único sobre la clave.
- [ ] La falla provocada sin el índice se vio en rojo.
- [ ] Ningún rechazo de negocio es 401, 408, 429 ni 5xx.
- [ ] La carta muerta se ve en el teléfono y no se borra sola.

**Fuentes.**
- UICascaron, commit `e63fe48`: el libro (L1215, L1225, L1238, L1250-L1262), `Demo/src/UICascaron.Shell/Data/ContextoDelCascaron.cs` (L21), `Demo/src/UICascaron.Shell/Sync/SincronizadorDelOutbox.cs` (L130-L136); commit `b5a215a`: el diseño de red (L408-L418); etiqueta `v0.1.3` (`c7b7ff4`): `Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` (L27-L30, L49, L59-L61, L72-L78), `Demo/src/UICascaron.Core/Red/Referencias.cs` (L27-L38), `Demo/src/UICascaron.Shell/Red/AtencionDeAcciones.cs` (L83), `Demo/src/UICascaron.Shell/Bridge/DespachadorDelPuente.cs` (L245), `Demo/tools/UICascaron.Receptor/RecepcionDeAcciones.cs` (L52-L57, L72-L77).
- IETF, RFC 9110, *HTTP Semantics*, https://www.rfc-editor.org/rfc/rfc9110, §9.2.2 «Idempotent Methods».
- IETF, *The Idempotency-Key HTTP Header Field*, borrador `draft-ietf-httpapi-idempotency-key-header-09` (2026-11-21), https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/.
- Microsoft Learn, *Indexes - EF Core*, https://learn.microsoft.com/en-us/ef/core/modeling/indexes (actualizada el 2026-07-13), «Index uniqueness».
- Microsoft Learn, *Create and Drop APIs - EF Core*, https://learn.microsoft.com/en-us/ef/core/managing-schemas/ensure-created (actualizada el 2025-01-15), «EnsureCreatedAsync».
- Las versiones de EJ-N13.14: nuget.org, https://www.nuget.org/packages/Microsoft.AspNetCore.Authentication.JwtBearer/10.0.16 (publicada el 2026-12-08) y https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Sqlite/10.0.11 (publicada el 2026-08-11; apunta a .NET 10.0); la imagen del SDK, en la lista de etiquetas de Microsoft Artifact Registry, https://mcr.microsoft.com/v2/dotnet/sdk/tags/list (trae `10.0.403`).
- `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (`README.md`, `SALIDA.md`).

<a id="t-n13-6-4"></a>
### T-N13.6.4 Clases de acción y red

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.9 (E\*: sin red, con red sin servidor y de vuelta en línea, capturado con la app de la plantilla `v0.1.2` en un emulador, 2026-12-09; con la `v0.1.3` no se repitió)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué acciones se pueden hacer sin señal, quién lo decide, y cómo sabe la app si de verdad llega a su servidor.

**Qué se necesita.** [T-N13.6.2](#t-n13-6-2): qué es el outbox. [T-N13.4.1](#t-n13-4-1): el despachador del puente y sus códigos de error.

No todos los botones de la captura son iguales sin señal. Guardar una nota en el teléfono no necesita a nadie; registrar un hallazgo puede esperar en el outbox; «Enviar ahora» no tiene sentido sin servidor. UICascaron le pone a cada acción una clase que dice eso, y decide con la clase y con el estado de la red qué se permite, qué queda pendiente y qué se bloquea, con un motivo que la persona lee. El estado de la red, a su vez, no es lo que dice el sistema operativo: es lo que comprueba la app preguntándole a su servidor. Esta sección muestra las clases, el estado de red y una corrida en un emulador que pasa por sin red, red sin servidor y en línea. El artefacto que deja, la clase de cada acción, completa la plantilla de capacidad de [T-N13.4.2](#t-n13-4-2) y es el dato que usa [T-N13.6.5](#t-n13-6-5) para el ingreso con cuenta.

#### 2. Definición

**¿Cómo sabe la pantalla si un botón se puede usar sin señal, si eso depende de lo que el botón le pida al servidor?**

**Respuesta: por la clase de la acción, que el contenedor nativo declara para cada una: `SoloLocal` se hace siempre, `Encolable` se guarda y sale cuando haya servidor, y `SoloEnLinea` se bloquea sin servidor, con un motivo.**

Resuelve que la persona sepa antes de tocar qué va a pasar, y que ninguna pantalla pueda saltearse la regla. El libro define las clases: «`SoloLocal`: se ejecuta siempre. `Encolable`: se guarda en el outbox y sale cuando haya red y sesión válida. `SoloEnLinea`: sin servidor se bloquea, con el botón deshabilitado y un motivo», más `SoloWiFi`, que «está contemplada en la lógica, pero ninguna acción de la demo la usa» (libro en `e63fe48`, L1344-L1349). La regla se aplica dos veces: el contenido deshabilita el botón con su motivo, y el despachador del puente rechaza la acción con `AccionBloqueada` (-32005) si no está permitida; «El contenido puede tener un error y el despachador no» (L1364-L1369; el código -32005 es el de [T-N13.4.1](#t-n13-4-1)). Desde el puente 1.4.0, cada app declara además las suyas, y puede **endurecer** una clase pero nunca relajarla, en el orden `SoloLocal` < `Encolable` < `EncolableConDatosVigentes` < `SoloEnLinea` < `SoloWiFi` (diseño de red en `b5a215a`, L391-L399). `EncolableConDatosVigentes` es una `Encolable` que además exige tener bajados y vigentes ciertos datos de referencia (L404-L406, L438). **Qué no es:** una decisión del contenido. «Decide el cascarón; el despachador del puente rechaza con `AccionBloqueada` (-32005) aunque el contenido se equivoque» (capítulo de red en `e63fe48`, L98).

**¿Qué tiene que comprobar la app, además de lo que dice el sistema operativo, para saber que su servidor va a contestar?**

**Respuesta: un chequeo de salud contra su propio servidor: la app lo combina con la señal del sistema, y sólo ese chequeo la pone «en línea»; de ahí salen cuatro estados: `EnLinea`, `EnLineaMedida`, `RedSinServidor` y `SinRed`.**

Resuelve el caso más engañoso del camino: el teléfono tiene señal, pero el servidor no contesta. «El sistema operativo informa si hay conectividad, pero eso no garantiza que el servidor responda: puede haber un portal cautivo, un DNS caído o un servidor en mantenimiento» (libro, L1309). El **DNS** es el servicio que traduce el nombre del servidor a su dirección; si está caído, el nombre no lleva a ninguna parte aunque haya señal. Un **portal cautivo** es la página de una red Wi-Fi pública que pide aceptar condiciones antes de dejar pasar. El **chequeo de salud** es un `GET /salud` con un tiempo máximo de 3 s, cuyo resultado se reusa 10 s (L1340). Los cuatro estados, con el aviso que ve la persona (L1313-L1318):

| Estado | Qué quiere decir | Aviso |
| --- | --- | --- |
| `EnLinea` | Hay red y el servidor responde | ninguno |
| `EnLineaMedida` | Igual, pero por datos móviles, sin Wi-Fi | «Datos móviles» |
| `RedSinServidor` | Hay red, pero el servidor no responde | «Hay red pero el servidor no responde. Reintentando…» |
| `SinRed` | El sistema no tiene conectividad | «Sin conexión. Lo que hagas se guarda y se envía cuando vuelva.» |

**Qué no es:** `Connectivity` solo, la API de .NET MAUI que informa la red del sistema. Su propia documentación avisa: «it's possible that `Internet` is reported by `NetworkAccess` but full access to the web isn't available. Because of how connectivity works on each platform, it can only guarantee that a connection is available» (Microsoft Learn, *Connectivity - .NET MAUI*, «Limitations»).

```mermaid
stateDiagram-v2
    SinRed --> RedSinServidor: el sistema tiene red
    RedSinServidor --> EnLinea: salud ok (sin datos móviles)
    RedSinServidor --> EnLineaMedida: salud ok (datos móviles)
    EnLinea --> RedSinServidor: salud falla o un pedido falla
    EnLineaMedida --> RedSinServidor: salud falla o un pedido falla
    EnLinea --> EnLineaMedida: pasa a datos móviles
    EnLineaMedida --> EnLinea: vuelve el Wi-Fi
    EnLinea --> SinRed: el sistema pierde la red
    EnLineaMedida --> SinRed: el sistema pierde la red
    RedSinServidor --> SinRed: el sistema pierde la red
```

El diagrama es la figura 6.1 del libro (L1324-L1338), con las señales en palabras. De `SinRed` nunca se pasa directo a `EnLinea`: siempre se pasa por `RedSinServidor` hasta que la salud lo confirme (L1338).

Con la clase y el estado, el evaluador decide (diseño de red en `b5a215a`, L432-L436, recortado):

| Clase | Permitida si | Queda pendiente si |
| --- | --- | --- |
| `SoloLocal` | entrada abierta | nunca |
| `Encolable` | entrada abierta | no hay servidor, o la sesión no es válida |
| `SoloEnLinea` | entrada abierta, con servidor y sesión válida | nunca: sin eso, se bloquea con su motivo |

«Entrada abierta» es el modo sin cuenta, o una sesión `Activa`, `Vencida` o `Revocada`: la app no está esperando un desbloqueo ni un ingreso; «con servidor», `EnLinea` o `EnLineaMedida` (L429-L430). La sesión es de [T-N13.6.5](#t-n13-6-5). Lo que deja esta sección es la clase de cada acción de la pantalla.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Registrar el hallazgo es `Encolable`: se hace siempre y queda pendiente sin servidor; «Enviar ahora» es `SoloEnLinea` | C2: la banda «Sin conexión» o «Sin acceso al servidor» le dice a la persona en qué estado está, sin que tenga que preguntar |
| E2 | El alta de un activo que depende de un catálogo puede declararse `EncolableConDatosVigentes` (criterio de esta guía): sin el catálogo bajado y vigente, el botón dice qué falta | C5: con el catálogo vencido, el alta no se permite y el motivo dice qué actualizar (diseño de red en `b5a215a`, L438) |
| E1 | Bajar los tramos del día (`referencias.actualizar` en la plantilla) necesita servidor: sin red, no se permite | — |
| E4 | La máquina de estados de la red y el evaluador de acciones son funciones puras, sin MAUI: se prueban sin teléfono (libro, L1322; diseño de red en `b5a215a`, L382-L383) | — |
| E3, E6, E7 | No aplica: no son acciones del teléfono | — |

#### 4. Ejemplos concretos

**EJ-N13.9 (E\*).** Demuestra que la app pasa sola por sin red, red sin servidor y en línea, que una acción `SoloLocal` se hace igual sin red y que el contenedor nativo dice, acción por acción, qué se permite en cada estado. Es la parte de red del ejercicio 10 de la guía del framework (`e63fe48`, L431-L474), adaptada a la app de la plantilla, que guarda notas en el teléfono. Precondiciones: la app de EJ-N13.7 instalada en el emulador y en línea (los pasos 1 a 6 de `Ejemplos/07-Movil/EJ-N13.7-V1-A-V2/SALIDA.md`, §3, que son de [T-N13.5.1](#t-n13-5-1)); UICascaron en la etiqueta `v0.1.2` (`fc9615f`), con sus paquetes armados en un feed local; la imagen de compilación del framework `fc-demo-build:f327f6144f9b`; el emulador y el WebView de la apertura (x86_64; WebView 109.0.5414.123, y la app pide 94 o más); el receptor didáctico del repositorio del framework en un contenedor Docker, como se corrió con la `v0.1.2`. Con la `v0.1.5`, el receptor es la herramienta local `uicascaron-receptor` de la app: lo levanta `bash scripts/guion.sh servir`, como en EJ-N13.7 (`SALIDA.md` §8), y lo que recibió se ve con `bash scripts/guion.sh respuestas` (SIN VERIFICAR: no se corrió). En un Docker compartido, desde la 0.3.1, `FC_PREFIJO` y `FC_SESION` separan los contenedores de cada persona ([T-N13.5.1](#t-n13-5-1); `Demo/scripts/guion.sh` en `v0.5.3`, L75-L78 y L82-L90). Resultado esperado: las cinco capturas y el registro de abajo. Dónde: `Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/` (`README.md`, `SALIDA.md`, `capturas/1-sin-red.png` a `capturas/5-cuenta.png`; con la `v0.5.3`, en un teléfono, `SALIDA.md` §9 y `capturas/0.5.3-telefono-1-sin-servidor-nota-guardada.png` a `capturas/0.5.3-telefono-10-camara-cancelada.png`, 2026-12-19).

Las órdenes (`SALIDA.md`, §3). Esta parte corrió con la 0.1.2 y sus órdenes quedan como corrieron. Con la `v0.5.3`, la que instala el lector, corrió en un teléfono por USB sin el paso 1: en ese teléfono no se cortó la red, y «sin red» queda SIN VERIFICAR con la 0.5.3. El receptor se baja con `bash scripts/guion.sh parar` y vuelve con `servir` (`SALIDA.md` §9.3), y «Diagnóstico» se abre desde el menú ⋮: desde la 0.5.1 no hay barra nativa:

```bash
adb shell cmd connectivity airplane-mode enable      # paso 1: sin red
# paso 2: tocar «Guardar una nota»
docker stop receptor-guiamovil                       # paso 3: sin servidor…
adb shell cmd connectivity airplane-mode disable     # …pero con red
# paso 4: volver a levantar el receptor (el docker run del paso 5 de EJ-N13.7); la app vuelve sola a «En línea»
# paso 5: tocar «Diagnóstico» y bajar hasta «Red»
adb exec-out screencap -p > captura.png              # en cada paso
```

Lo que pasó (`SALIDA.md`, §2):

| Paso | Qué se ve | Captura |
| --- | --- | --- |
| 1. Modo avión | Banda «Sin conexión. Lo que hagas se guarda y se envía cuando vuelva.» | `capturas/1-sin-red.png` |
| 2. Guardar una nota sin red | «Notas guardadas: 1»: `documentos.guardar` es `SoloLocal` y sigue permitida sin red | `capturas/2-sin-red-nota-guardada.png` |
| 3. Vuelve la red, sin receptor | Banda «Sin acceso al servidor. Hay red pero el servidor no responde. Reintentando…» | `capturas/3-red-sin-servidor.png`; con la 0.5.3, la misma banda en el teléfono, y el punto de la red de la cabecera cambia de verde a ámbar: `capturas/0.5.3-telefono-1-sin-servidor-nota-guardada.png` |
| 4. Vuelve el receptor | Sin tocar la app, pasa a «En línea»; la nota sigue ahí. Con la 0.5.3, la banda se va y, por debajo de 600 px de ancho, «En línea» no se escribe en la cabecera: lo dice su punto verde, con el rótulo para el lector de pantalla (`app.css` en `v0.5.3`, L557-L581) | `capturas/4-vuelve-en-linea.png` (0.1.2); `capturas/0.5.3-telefono-2-vuelve-en-linea.png` |
| 5. La cuenta | En «Diagnóstico»: «Acción sesion.ingresar: SoloEnLinea: bloqueada — Esta app no usa cuenta» | `capturas/5-cuenta.png` ([T-N13.6.5](#t-n13-6-5)) |

El registro de la app en los pasos 1, 3 y 4 (`SALIDA.md`, §7.1 a §7.3, recortado):

```text
12-09 05:24:38.330 I/FC      ( 7107): t=61291ms red: SinRed (señal SistemaSinRed; sistema sin internet)
12-09 05:24:38.330 I/FC      ( 7107): t=61291ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no

12-09 05:25:53.113 I/FC      ( 7107): t=136074ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:25:53.154 I/FC      ( 7107): t=136115ms red: salud falla (HttpRequestException: Connection failure)
12-09 05:26:08.189 I/FC      ( 7107): t=151150ms red: salud falla (HttpRequestException: Connection failure)

12-09 05:26:28.824 I/FC      ( 7107): t=171785ms red: salud ok (HTTP 200)
12-09 05:26:28.824 I/FC      ( 7107): t=171785ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:26:28.824 I/FC      ( 7107): t=171785ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:26:28.825 I/FC      ( 7107): t=171786ms acciones: documentos.guardar=sí, formulario.enviar=sí, outbox.enviarAhora=sí, sesion.ingresar=no, referencias.actualizar=sí
```

Cómo se lee. Las cinco acciones son las del framework en la plantilla (diseño de red en `b5a215a`, L392-L393); `documentos.guardar` y `formulario.enviar` son los nombres nuevos de las acciones `SoloLocal` y `Encolable` de la demo (L455-L456, y la tabla de L460-L465). Sin red, `documentos.guardar` (`SoloLocal`) dice «sí», `formulario.enviar` (`Encolable`) dice «pendiente», y `outbox.enviarAhora` (`SoloEnLinea`) dice «no»; `referencias.actualizar` también dice «no». Con la red de vuelta pero sin receptor, la app queda en `RedSinServidor` y la salud falla dos veces, a 15 s una de otra. Cuando el receptor vuelve, una salud ok la pasa a `EnLinea` y todo se permite, salvo `sesion.ingresar`, que sigue en «no» porque esta app no usa cuenta. Dos límites de esta corrida, dichos en su `SALIDA.md` (§4): la plantilla no trae un formulario que encole envíos, así que «Por enviar» quedó en 0; y `EnLineaMedida`, que pide datos móviles, no se ensayó.

#### 5. Preguntas guía

- En el camino, el teléfono muestra las barras de señal llenas pero el hallazgo no sale. ¿En qué estado está la app, y qué ve la persona?
  - *Pista:* la tabla de estados del segundo bloque de la parte 2 y el paso 3 de la parte 4.
- Te piden un botón «Cerrar la jornada» que sólo vale si ya no queda nada por enviar. ¿Qué clase le ponés, y qué requisito suma?
  - *Pista:* el orden de endurecer del primer bloque de la parte 2, y `OutboxVacio` en el anexo.
- Un contenido viejo, con un error, deja habilitado «Enviar ahora» sin red. ¿Qué pasa cuando la persona lo toca?
  - *Pista:* el doble cerrojo del primer bloque de la parte 2 y el código -32005 de [T-N13.4.1](#t-n13-4-1).
- ¿Por qué `Connectivity` de MAUI no alcanza para decidir que la app está en línea?
  - *Pista:* el «Qué no es» del segundo bloque de la parte 2.
- En el registro de la parte 4, ¿qué línea muestra que una acción `Encolable` no se bloquea sin red?
  - *Pista:* la línea «acciones» del paso 1.
- ¿Cuándo no aplica? En una app que no tiene servidor propio o que no trabaja sin red, como el panel de la guía 1, donde todo es «en línea» por construcción.
  - *Pista:* [T-N13.1.1](#t-n13-1-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Todos los botones se deshabilitan sin señal | Cada acción tiene su clase: lo local sigue, lo encolable queda pendiente, lo en línea se bloquea con motivo |
| El botón se deshabilita sin decir por qué | El motivo se lee debajo del botón: «Sin conexión», «El servidor no responde» |
| La pantalla decide con `Connectivity` si hay red | La app decide con el estado combinado y el chequeo de salud |
| Una app relaja la clase de una acción del framework | Una app sólo endurece |
| Un aviso que aparece y se va («toast») | Una banda permanente mientras dure el estado |

Las filas salen del libro (L1344-L1369, L1309) y del diseño de red (`b5a215a`, L398-L403); la última, del capítulo de red (`e63fe48`, L96).

**Antipatrones.** Llamar a la red desde la pantalla para «probar si hay»; poner la política de acciones en el contenido; tratar `RedSinServidor` como si fuera `SinRed` (no es lo mismo: hay red, y se puede estar en un portal cautivo).

**Puntos clave.**
- Cada acción tiene una clase: `SoloLocal`, `Encolable`, `SoloEnLinea`, más `SoloWiFi` y `EncolableConDatosVigentes`.
- Decide el contenedor nativo; el contenido muestra el motivo y el despachador hace cumplir.
- «Hay red» no es «hay servidor»: sólo el chequeo de salud pone la app en línea.
- Una app puede endurecer una clase, nunca relajarla.

#### 7. Anexo

La guía trae la plantilla `Plantilla-Capacidad-Del-Puente.md`, que se presentó en [T-N13.4.2](#t-n13-4-2). Su sección 5, «Clase de acción», tiene sólo el título y una pregunta; abajo van los campos que esta sección propone para completarla, con su comentario. Las preguntas salen de la plantilla para una acción nueva del libro (L1371) y de los requisitos del diseño de red (`b5a215a`, L404-L406):

```markdown
## 5. Clase de acción

| Campo | Valor |
| --- | --- |
| Id de la acción | <dominio y verbo en español, estable: «hallazgos.alta»> |
| Clase | <SoloLocal | Encolable | EncolableConDatosVigentes | SoloEnLinea | SoloWiFi> |
| Métodos del puente que la ejecutan | <los de la tabla; si es de la app, acciones.ejecutar> |
| Motivo cuando no está permitida o queda pendiente | <lo que lee la persona debajo del botón> |
| Entidad (sólo si encola) | <con qué otras filas comparte orden en el outbox> |
| Requisitos | <DatosVigentes: qué conjuntos y con qué plazo · OutboxVacio: sí o no> |
```

- **Id:** ¿con qué nombre la reconoce el contenedor nativo, la pantalla y el servidor? No cambia entre versiones.
- **Clase:** ¿qué pasa con esta acción sin red? Si duda entre dos, la más estricta.
- **Métodos del puente:** ¿qué pedidos del contenido hace cumplir el despachador con esta clase?
- **Motivo:** ¿qué entiende la persona en el camino al leerlo, sin conocer el sistema?
- **Entidad:** si una fila de esta acción queda en carta muerta, ¿qué otras filas tienen que esperar con ella? ([T-N13.6.3](#t-n13-6-3)).
- **Requisitos:** ¿necesita datos bajados hace poco, o que no quede nada pendiente?

**Lista de verificación.**
- [ ] Cada acción de la pantalla tiene clase, motivo y, si encola, entidad.
- [ ] Ninguna acción de la app relaja una del framework.
- [ ] La pantalla usa `BotonDeAccion`, que se deshabilita y muestra el motivo, en lugar de un `<button>` suelto (capítulo de red en `e63fe48`, L61).
- [ ] La prueba manual pasa por los tres estados: sin red, red sin servidor y en línea.

**Fuentes.**
- UICascaron, commit `e63fe48`: el libro (L1309, L1313-L1349, L1364-L1371), el capítulo de red (L61, L96, L98), la guía del framework (L431-L474); commit `b5a215a`: el diseño de red (L382-L383, L391-L406, L429-L438, L455-L465); etiqueta `v0.1.2` (`fc9615f`), con la que se corrió EJ-N13.9.
- Microsoft Learn, *Connectivity - .NET MAUI*, https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/communication/networking?view=net-maui-10.0, «Limitations».
- `Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/` (`README.md`, `SALIDA.md`, `capturas/`).

<a id="t-n13-6-5"></a>
### T-N13.6.5 Sesión

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.9 (E\*, ver [T-N13.6.4](#t-n13-6-4): la captura 5, con la 0.1.2, y el ingreso con cuenta por `curl`, con la `v0.2.0`, 2026-12-18; en el teléfono, SIN VERIFICAR), EJ-N13.14 (AC, ver [T-N13.6.3](#t-n13-6-3): el autor tomado del token)

#### 1. Resumen ejecutivo

**Qué se aprende.** En nombre de quién se envía un hallazgo tomado sin señal, quién guarda la prueba de que esa persona ingresó, y cómo el servidor saca el autor sin creerle al cuerpo del pedido.

**Qué se necesita.** [T-N13.6.2](#t-n13-6-2): cada fila del outbox tiene dueño. [T-N3.3.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-3-2) (guía 1): cookie y token Bearer. [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1) (guía 1): el autor sale de `ClaimsPrincipal`.

En el panel de la guía 1, la persona ingresa, el navegador guarda una cookie y cada pedido dice quién es en el momento. En el teléfono, un hallazgo se toma el lunes sin señal y sale el miércoles, cuando vuelve el servidor; en el medio la app se cerró, el teléfono se bloqueó y, en un equipo compartido, puede haberlo usado otra persona. Esta sección muestra cómo UICascaron ata cada fila a la cuenta que la tomó, quién guarda los tokens y por qué el contenido nunca los ve, y cómo ingresa la persona: con la API del producto, que esta guía corre, o con un emisor OIDC, que queda como teoría. Del lado del servidor, completa el receptor de [T-N13.6.3](#t-n13-6-3) con el autor tomado del token. El artefacto que deja, un envío con un autor que nadie puede escribir a mano, es el que pide el punto 5 de la definición de terminado: «fecha y autor en toda escritura».

#### 2. Definición

**¿En nombre de quién se envía un hallazgo tomado hace tres días, si desde entonces la app se cerró, el teléfono se bloqueó y la red fue y vino?**

**Respuesta: en nombre del dueño de la fila, la cuenta que lo tomó: la fila guarda su identificador, y el sincronizador sólo la envía con una sesión válida de esa misma cuenta y con su token; si la sesión no es válida, la fila espera.**

Resuelve que un hallazgo no salga con el nombre de otro, aunque el teléfono cambie de manos. El libro: «Cada fila tiene un `Dueno` […]. El sincronizador sólo mira las filas cuyo dueño es la identidad presente con sesión válida, y las filtra **antes** de aplicar el orden por entidad, para que una fila ajena no trabe a nadie […]. Justo antes de enviar, vuelve a validar al dueño y toma *su* token, porque la sesión pudo cambiar durante la pasada» (libro en `e63fe48`, L1219). Con cuenta, el dueño es el identificador de la cuenta: con un emisor OIDC, el `sub` (el identificador del usuario que pone en el token el emisor, el servidor de identidad que se presenta en el bloque siguiente); con el ingreso de la API del producto, `api:` y el id de la cuenta (`Demo/src/UICascaron.Core/Auth/IngresoApi.cs` en `252f9ca`, L77); sin cuenta, el id de instalación de la app (L1221). Si la persona cerró la sesión, lo pendiente se conserva: «Con red y sin sesión, el outbox no envió. Al reingresar con la misma cuenta, la fila salió […]. El criterio es "retener es reversible, borrar no"» (L1482). **Qué no es:** un período de gracia en el que el teléfono sigue enviando con una sesión vencida. «No existe: sin red se opera sin límite; al vencer la sesión se reingresa con red antes de sincronizar» (capítulo de red en `e63fe48`, L97). Tampoco es el ingreso del panel ([U-N3.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-3), guía 1), donde la cookie vive en el navegador y cada pedido sale en el momento.

**¿Quién guarda la prueba de que la persona ingresó, si las pantallas que la usan se bajan por la red?**

**Respuesta: el contenedor nativo: guarda los tokens, sella el que sirve para renovar la sesión con una clave del hardware del teléfono, y al contenido sólo le da el estado de la sesión, nunca un token.**

Resuelve que un contenido bajado por la red, aunque venga firmado, no tenga en la mano nada que alguien pueda robar. Un **token de acceso** es lo que viaja en cada pedido al servidor (`Authorization: Bearer …`) y vence pronto; el **token de renovación** (*refresh token*) sirve para pedir uno nuevo sin volver a ingresar. La guía del framework lo resume: «El contenido nunca ve tokens: el cascarón los guarda, el refresh queda sellado en el Keystore […] y el contenido sólo recibe `auth.session`» (guía del framework en `e63fe48`, L241-L243). El **Keystore** de Android guarda claves que no salen del hardware; la de UICascaron exige la huella, el rostro, el PIN o el patrón en cada uso (libro, L1413). La regla la vigila una prueba de la compuerta que recorre todo el contrato del puente y falla si algún campo nombra un token (L1447). **Qué no es:** la biometría como forma de ingresar. «La seguridad del teléfono (huella, rostro, PIN o patrón) **no es identidad**. Sólo abre un secreto» (L1413): la identidad la da quien emite los tokens: la API del producto o un **emisor**, el servidor de identidad que los emite con el protocolo OIDC (*OpenID Connect*, OAuth 2.0 con identidad).

**¿Por dónde ingresa la persona a su cuenta la primera vez?**

**Respuesta: en la práctica de esta guía, por un formulario propio contra la API del producto (`-p:FcIngreso=Api`): la clave viaja una sola vez, del contenido al contenedor nativo, que la canjea con la API por un token de sesión. Con un emisor OIDC (`Oidc`), por el navegador del sistema, con el flujo de código de autorización y PKCE; en la 0.2.0 ese camino compila y queda sin verificar, y esta guía lo trata como teoría.**

Resuelve que la persona ingrese sin que el contenido se quede con nada que robar. Desde la 0.2.0, la autenticación de UICascaron se arma con piezas que se eligen al compilar, y por defecto no hay cuenta (ADR-0002, `Decisiones/ADR-0002-Autenticacion-Por-Piezas.md`, en `482d621`, PR #25; el código llegó con el PR #28, `252f9ca`). Con `Api`, «el contenido manda usuario y clave con `auth.signInWithPassword`, el cascarón habla con la API del producto y el contenido nunca ve tokens» (capítulo de red en `252f9ca`, L39-L40). El framework no lo esconde: es «un apartamiento declarado de RFC 8252 §5» (L95), la norma para apps nativas, que dice «OAuth 2.0 authorization requests from native apps should only be made through external user-agents, primarily the user's browser» (IETF, RFC 8252, *OAuth 2.0 for Native Apps*). La clave se escribe en el contenido, que llega por OTA firmado, viaja una sola vez por el puente, se borra del componente y no se registra (L95). La ADR anota el precio: la API tiene que emitir, vencer y revocar su token y limitar los intentos, y la clave «pasa por el cliente y no admite doble factor» (ADR-0002 en `482d621`, L114-L116).

**OIDC, en teoría.** Un emisor OIDC resuelve que la identidad viva fuera del producto: un servidor de identidad guarda las cuentas y emite los tokens, y la app confía en él. `Oidc` es «code + PKCE en el navegador del sistema contra cualquier emisor que cumpla OpenID Connect» (ADR-0002 en `482d621`, L59). Conviene cuando el ingreso necesita lo que el formulario no da: para producción, la ADR anota que el capítulo de red recomienda el borrador *OAuth 2.0 for First-Party Applications* «o el modo `Oidc` con doble factor» (L116-L117). **PKCE** se usa porque «la app es un cliente público sin secreto» (libro en `e63fe48`, L1386): la app genera un verificador para cada ingreso, y el código que devuelve el emisor sólo se canjea junto con ese verificador (figura 6.2 del libro, L1395-L1400). En la 0.2.0, `Oidc` «queda como teoría: compila, pero la demo no trae emisor» (capítulo de red en `252f9ca`, L41): esta guía no lo corrió, y queda SIN VERIFICAR. Hasta la 0.1.5, la demo traía un emisor de ensayo, Keycloak en un contenedor, con el que la guía del framework describía el ingreso en su ejercicio 10 (`e63fe48`, L431-L447); la 0.2.0 lo sacó (ADR-0002, L92). **Qué no es:** mandarle usuario y clave directo al emisor, **ROPC** (*Resource Owner Password Credentials*). Hasta la 0.1.5 la demo lo usaba con ese emisor de ensayo, y la guía del framework avisaba que «sólo habilita el emisor de ensayo; en producción corresponde OAuth 2.0 for First-Party Applications o el modo Navegador (RFC 8252)» (guía del framework en `e63fe48`, L240-L241); en la 0.2.0, «No hay canje de clave contra un emisor OIDC (RFC 9700 §2.4)» (capítulo de red en `252f9ca`, L41-L42). La práctica actual de seguridad de OAuth es terminante: «The resource owner password credentials grant [RFC6749] MUST NOT be used» (IETF, RFC 9700, §2.4).

```mermaid
flowchart LR
    E["API del producto o emisor OIDC"] -- "token de acceso y de renovación" --> K["Contenedor nativo"]
    K -- "acceso, en memoria" --> M["Memoria del proceso"]
    K -- "renovación, sellada" --> B[("Base del teléfono")]
    H[("Keystore: clave que pide huella o PIN")] -- "sella y abre" --> K
    K -. "sólo el estado (auth.session), nunca tokens" .-> C["Contenido"]
    K -- "fila del dueño + su token de acceso" --> R["Receptor"]
```

El diagrama sigue la figura 6.3 del libro (L1429-L1437), con la flecha del envío agregada y la API del producto junto al emisor.

**Del lado del servidor, el autor sale del token.** El receptor no le cree al cuerpo: el autor es el `sub` del token que validó la autenticación, como en la guía 1 el autor salía de la sesión ([T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1)). **Si venís de Spring.** Spring Security hace lo mismo por defecto: «`Authentication#getName` maps to the JWT’s `sub` property, if one is present» (Spring Security 7.2.0, *OAuth 2.0 Resource Server JWT*). EJ-N13.14 valida un JWT con `sub`, el caso de un emisor OIDC; el ingreso `Api` emite un token opaco con dueño `api:{id}`, y que un receptor propio lo acepte queda SIN VERIFICAR (`SALIDA.md` de EJ-N13.14, «Cuarta corrida»). Lo que deja esta sección es un envío con su autor y su hora, que nadie puede escribir a mano.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El hallazgo sale con el autor que lo tomó, aunque salga días después | C2: sin red se sigue trabajando; al vencer la sesión, se reingresa con red antes de enviar. C5: las filas de otra cuenta quedan pendientes hasta que su dueño ingresa |
| E2 | El alta de un activo queda con su autor en la base del servidor, que es lo que pide la trazabilidad de la guía 1 ([U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6)) | — |
| E1 | Bajar los tramos del día también lleva el token: el servidor sabe quién los pidió | — |
| E4 | La prueba de la compuerta que falla si un token cruza el puente corre en cada cambio (libro, L1447) | C1: con B o con C, la misma prueba |
| E3, E6, E7 | No aplica: la sesión del teléfono no interviene | — |

#### 4. Ejemplos concretos

**EJ-N13.9 (E\*, ver [T-N13.6.4](#t-n13-6-4)).** De esa corrida, esta sección usa dos partes. La primera es la captura 5, con la 0.1.2 (`Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/capturas/5-cuenta.png`). En «Diagnóstico», la app de la plantilla dice: «Acción sesion.ingresar: SoloEnLinea: bloqueada — Esta app no usa cuenta». La app se compiló sin emisor, así que trabaja en modo sin cuenta: el diseño de red lo dice con esas palabras, «En modo Dispositivo: no permitida, "Esta app no usa cuenta"» (`b5a215a`, L449-L451). En ese modo, el dueño de cada fila es el id de instalación (libro, L1221).

**El ingreso con cuenta, con la 0.2.0 y sin Keycloak.** La segunda parte de EJ-N13.9 es el ingreso con la API del producto, corrido fuera del teléfono con `curl` el 2026-12-18 (`SALIDA.md` §8). El receptor didáctico de la app hace también de API: guarda las cuentas en `salida/cuentas.json`, sólo con sus hashes, y emite su propio token, opaco. Las órdenes, desde la raíz de una app recién creada con la plantilla 0.2.0 (§8.1):

```bash
bash scripts/guion.sh cuenta-nueva encuestador "Encuestador"   # anotá la clave: se muestra una sola vez
FC_INGRESO=Api bash scripts/guion.sh servir                     # receptor con --ingreso-api salida/cuentas.json
U=http://localhost:8099                                         # con «guion.sh tls»: https://… y --cacert claves/tls/ca_demo_tls.crt
curl -i -X POST -H 'Content-Type: application/json' \
     -d '{"usuario":"encuestador","clave":"<clave>"}' $U/sesion/ingreso             # 200 y el token
curl -i -X POST -H 'Content-Type: application/json' \
     -d '{"usuario":"encuestador","clave":"no-es-la-clave"}' $U/sesion/ingreso      # 401: corta
curl -i $U/respuestas                                                               # 401: sin sesión
curl -i -H "Authorization: Bearer <accessToken>" $U/respuestas                      # 200
```

Lo que funciona: `cuenta-nueva` guarda la cuenta y muestra la clave una sola vez; el ingreso con la clave da `HTTP/1.1 200 OK`, con `Cache-Control: no-store`, un `accessToken` de 300 s, una `renovacion` de 8 h y el usuario; con ese token, `GET /respuestas` da 200 (§8.3, pasos 1 y 4). Lo que corta: con la clave equivocada, `401 Unauthorized` y `{"error":"credenciales"}`, y el mismo 401 si lo que está mal es el usuario, según el código del receptor, que la corrida no probó con un usuario (`Demo/tools/UICascaron.Receptor/IngresoApi/IngresoApiDelReceptor.cs` en `v0.2.0`, L61: «El mismo 401 para usuario o clave mal»); sin sesión, `GET /respuestas` da 401; con `curl -f`, los dos salen con 22 (§8.1 y §8.3, pasos 2, 3 y 5). El token no aparece en el registro del receptor, que dice «ingreso api: entró u-…» y «ingreso api: credenciales rechazadas» (§8.3). La corrida no llamó a `guion.sh servir`, que borra y vuelve a crear un contenedor de nombre fijo, sino a lo mismo que arma, con otro nombre, y fue por HTTP en loopback; el teléfono pide HTTPS (§8.2).

**En el teléfono, con la 0.5.3.** Con la 0.2.0, el formulario, la sesión iniciada y «Diagnóstico» no se capturaron. Con la `v0.5.3` corrieron en un teléfono, con el APK de `Api` (`SALIDA.md` §9): «Ingresá con tu cuenta», la sesión («sesión: Encuestador» y «Cerrar sesión» en Inicio) y, en «Diagnóstico», abierto desde el menú ⋮, «Acción sesion.ingresar: SoloEnLinea: bloqueada — Ya ingresaste» y la llamada «POST /sesion/ingreso → 200» (`capturas/0.5.3-telefono-3-ingreso.png` a `capturas/0.5.3-telefono-5-diagnostico-red.png`). En el ingreso, el botón «Ingresar» queda debajo del pie fijo y hay que desplazar para tocarlo (`SALIDA.md` §9.5). En la 0.2.0, después del primer ingreso la app pregunta «¿Usar la seguridad del teléfono para entrar?» (capítulo de red en `252f9ca`, L70), pero con `Api` el desbloqueo «todavía no se ofrece»: la sesión informa `DesbloqueoLocal.NoDisponible` con el motivo, porque el cofre sella la renovación y la API la rota (L194-L198). La 0.3.0 (`ec645ce`) lo cambia: el desbloqueo se elige al compilar con `-p:FcDesbloqueo=Ninguno` o `Sistema`, la pregunta desaparece y, con `Api` y `Sistema`, el desbloqueo vuelve a andar (capítulo de red en `ec645ce`, L67-L68, L73 y L210; `Demo/README.md` en `ec645ce`, «Cómo se prueba el desbloqueo», L505). En la 0.5.3, con `-p:FcDesbloqueo=Ninguno`, el valor por defecto, el desbloqueo no se ofrece y `auth.enableUnlock` contesta -32002; con `-p:FcDesbloqueo=Sistema` es obligatorio, con cuenta o sin ella, pide Android 11 y bloqueo de pantalla (si no, la app no abre y dice el motivo), y la app no deja capturar su pantalla (`Demo/src/UICascaron.Shell/IngresoDelCascaron.targets` en `v0.5.3`, L14-L17 y L29; `Platforms/Android/MainActivity.cs`, L20-L24). En el teléfono, con un PIN de bloqueo, `Sistema` abrió el diálogo del sistema «Usar la seguridad del teléfono»; con el PIN, la sesión pasó de `Bloqueada` a `Activa` y se abrió Inicio, y al cerrar y abrir la app lo volvió a pedir (`SALIDA.md` §9.7, por el registro: las capturas salen vacías). Queda SIN VERIFICAR cancelar ese diálogo: en Android 13 con PIN no trae botón «Cancelar», y Atrás no se probó.

**EJ-N13.14 (AC, ver [T-N13.6.3](#t-n13-6-3)).** De este ejemplo, esta sección usa el autor. `Program.cs`, que está entero en [T-N13.6.3](#t-n13-6-3), parte 4, configura la autenticación con token Bearer y `MapInboundClaims = false`, para que el `sub` llegue como `sub`, y exige un token válido en todas las rutas salvo `/salud`. El autor sale de este archivo (`src/EJ-N13.14.Hallazgos.Receptor/Identidad/AutorDelToken.cs`):

```csharp
using System.Security.Claims;

namespace Hallazgos.Receptor.Identidad;

/// <summary>
/// El autor de un envío: el «sub» del token que validó la autenticación. Quien llama no lo puede escribir: nada del
/// cuerpo, de la ruta ni de otro encabezado cuenta. Es la misma regla que el autor de la sesión de la guía 1
/// (EJ-N3.15, Cuentas/AutorDeLaSesion.cs), con el token del teléfono en lugar de la cookie del panel.
/// Sin «sub» no hay autor, y sin autor no se escribe.
/// </summary>
public static class AutorDelToken
{
    public static string De(ClaimsPrincipal usuario) =>
        usuario.Identity?.IsAuthenticated == true && usuario.FindFirst("sub")?.Value is { Length: > 0 } sub
            ? sub
            : throw new InvalidOperationException("El token no trae «sub»: sin autor no se escribe.");
}
```

Es la misma regla que `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.WebAPI/Cuentas/AutorDeLaSesion.cs`, de la guía 1: allá la identidad viene en la cookie del panel; acá, en el token del teléfono.

Un límite de este archivo: con un token válido que no trae `sub`, `De` lanza una excepción, y el receptor responde 500, que el teléfono reintenta para siempre: el antipatrón que nombra [T-N13.6.3](#t-n13-6-3), parte 6. Se corrió con un token firmado aparte con la misma clave y sin `sub`: «HTTP/1.1 500 Internal Server Error», y en el registro del receptor, «System.InvalidOperationException: El token no trae «sub»: sin autor no se escribe.»; el mismo token con `sub` da 200 (`SALIDA.md`, «Segunda corrida»). Ninguna de las 10 pruebas lo cubre: los tokens de `dotnet user-jwts` y los del ayudante de pruebas siempre traen `sub`.

Los tokens de prueba los emite `dotnet user-jwts`, la herramienta del SDK que «can create and manage app specific local JSON Web Tokens», y que guarda la clave que los firma en los secretos de usuario de la máquina, fuera del repositorio (Microsoft Learn, *Generate tokens with dotnet user-jwts*). En producción, el token lo emite el emisor OIDC y el receptor valida su firma contra él. Las órdenes, después de las de [T-N13.6.3](#t-n13-6-3), parte 4 (`SALIDA.md`, paso 4):

```bash
TOKEN_SUR=$(dotnet user-jwts create --name agente.sur --output token)
# 4c: sin token
curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta \
  -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json
# 4d: la misma clave, desde la otra cuenta
curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta \
  -H "Authorization: Bearer $TOKEN_SUR" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json
```

Lo que salió (`SALIDA.md`, pasos 4c y 4d, recortado; en esa salida todos los tokens aparecen tapados como `$TOKEN`):

```text
HTTP/1.1 401 Unauthorized
WWW-Authenticate: Bearer

HTTP/1.1 403 Forbidden
Content-Type: application/problem+json
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"detail":"la clave pertenece a otra identidad"}
```

Y lo que lleva adentro el token de `agente.norte`. Es un JWT (*JSON Web Token*): tres partes separadas por puntos, y la del medio trae los datos de la persona; aquí va decodificada, sin la firma (`SALIDA.md`, paso 4):

```text
{"unique_name":"agente.norte","sub":"agente.norte","jti":"9b95f5f4","aud":"http://localhost:5080","nbf":1796839635,"exp":1804615635,"iat":1796839635,"iss":"dotnet-user-jwts"}
```

Tres cosas para leer juntas. Sin token, 401 y nada escrito; qué hace el teléfono con ese 401, con cuenta y sin ella, está en [T-N13.6.3](#t-n13-6-3), parte 4, punto 5. Con la cuenta de otra persona y la misma clave, 403: no puede apropiarse del envío ajeno, y en el teléfono va a carta muerta. Y el registro que quedó del paso 4a dice `"autor":"agente.norte"` aunque el cuerpo no tenga ningún campo de autor ([T-N13.6.3](#t-n13-6-3), parte 4, punto 7). Una de las 10 pruebas lo confirma al revés: manda un cuerpo con un campo `autor` inventado y el recibo vuelve con el del token (`El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro`, en `SALIDA.md`, paso 3).

#### 5. Preguntas guía

- Una persona toma tres hallazgos sin señal, cierra la sesión y le pasa el teléfono a un compañero, que ingresa con su cuenta. Cuando vuelve la señal, ¿qué filas salen y con qué autor?
  - *Pista:* el primer bloque de la parte 2, las dos citas del libro (L1219 y L1482).
- ¿Por qué el contenido no puede leer el token, ni siquiera para mostrar el nombre de la persona? ¿De dónde saca ese nombre?
  - *Pista:* el segundo bloque de la parte 2 y el diagrama.
- Un compañero propone que la pantalla de ingreso sea un formulario con usuario y clave. ¿Qué cambia entre mandarlos a la API del producto (`Api`) y mandarlos a un emisor OIDC (ROPC)? ¿Cuándo conviene pasar a `Oidc`?
  - *Pista:* el tercer bloque de la parte 2, con las dos RFC y la ADR-0002.
- Con `curl`, una clave equivocada da 401, y un usuario que no existe, según el código del receptor, el mismo 401. ¿Qué ganaría quien prueba nombres si las dos respuestas fueran distintas?
  - *Pista:* el ingreso con la 0.2.0, en la parte 4.
- El receptor responde 401 a una fila de una app con cuenta. ¿Qué hace el teléfono con esa fila, y por qué no la manda a carta muerta?
  - *Pista:* el último párrafo de la parte 4.
- ¿Por qué el contrato del envío no tiene un campo «autor»?
  - *Pista:* el archivo `AutorDelToken.cs` de la parte 4 y [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1).
- ¿Cuándo no aplica? En una app compilada sin ingreso con cuenta (`FcIngreso=Ninguno`, el valor por defecto), que trabaja sin cuenta: el dueño es la instalación, y el ingreso no se ofrece (la captura 5 de EJ-N13.9).
  - *Pista:* el primer párrafo de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El cuerpo del envío trae «autor» y el servidor lo guarda | El servidor toma el autor del token validado; el contrato no tiene ese campo |
| El contenido guarda el token para mandar pedidos | Sólo el contenedor nativo tiene los tokens; el contenido recibe el estado |
| La huella «es el login» | La huella abre el token de renovación; la identidad la da el emisor |
| Formulario que manda la clave a un emisor OIDC (ROPC) | Con emisor, el navegador del sistema con PKCE; sin emisor, la clave va una vez a la API del producto por el contenedor nativo (`Api`), con el apartamiento declarado |
| Al cerrar sesión se borran las filas pendientes | Se conservan y salen cuando su dueño vuelve a ingresar |

Las filas salen de EJ-N13.14 y de [T-N3.6.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#t-n3-6-1) (la primera), de la guía del framework (L241-L243) y del libro (L1413, L1447, L1482), y de RFC 8252 y RFC 9700 (la cuarta).

**Antipatrones.** Mandar las filas pendientes con la sesión de quien esté ingresado ahora; renovar el token desde el contenido; pedir la clave en una WebView propia y guardarla o registrarla; responder 403 o 409 cuando la sesión venció (el teléfono la mandaría a carta muerta).

**Puntos clave.**
- Cada fila tiene dueño y sale sólo con la sesión válida de ese dueño, con su token.
- Lo pendiente no se borra al cerrar sesión: espera a su dueño.
- El contenido nunca ve un token; la seguridad del teléfono abre un secreto, no es identidad.
- Con un emisor OIDC se ingresa por el navegador del sistema; ROPC, nunca. Sin emisor, la clave va una sola vez a la API del producto.
- El servidor toma el autor del token, nunca del cuerpo.

#### 7. Anexo

Quién guarda qué en la sesión del teléfono, comentado con la pregunta que lo decide (libro, L1429-L1439, y capítulo de red, L66-L80):

| Pieza | Dónde vive | Pregunta |
| --- | --- | --- |
| Token de acceso | En la memoria del proceso del contenedor | ¿Se suelta al bloquear la app? Sí, el de acceso; el de renovación, no |
| Token de renovación | En la base del teléfono, cifrado con una clave del Keystore | ¿Qué hace falta para abrirlo? La persona frente al teléfono: huella, rostro, PIN o patrón (con `Api` en la 0.2.0, sin desbloqueo; desde la 0.3.0, sólo con `-p:FcDesbloqueo=Sistema`: parte 4) |
| Estado de la sesión | Lo recibe el contenido por `auth.session` | ¿Qué necesita la pantalla? Quién es y si la sesión está activa o bloqueada; nunca el token |
| Dueño de cada fila | En la fila del outbox | ¿Con qué cuenta se tomó? El `sub`, o el id de instalación sin cuenta |
| Autor en el servidor | En el registro que guarda el receptor | ¿De dónde sale? Del `sub` del token validado |

**Lista de verificación.**
- [ ] El contrato del envío no tiene campo de autor.
- [ ] El receptor exige token en todas las rutas que escriben, y sin token responde 401.
- [ ] Una clave de otra cuenta se rechaza con un 4xx que no es 401.
- [ ] Ningún parámetro, respuesta ni evento del puente nombra un token.
- [ ] Con emisor OIDC, el ingreso usa el navegador del sistema con PKCE; con `Api`, la clave no queda en el contenido ni en un registro.
- [ ] Cerrar sesión no borra filas pendientes.

**Fuentes.**
- UICascaron, commit `e63fe48`: el libro (L1219, L1221, L1386, L1395-L1400, L1413, L1429-L1439, L1447, L1482), la guía del framework (L240-L243, L431-L447), el capítulo de red (L66-L80, L97); etiqueta `v0.2.0` (`252f9ca`, PR #28): el capítulo de red (L39-L42, L70, L95, L194-L198) y `Demo/src/UICascaron.Core/Auth/IngresoApi.cs` (L77); commit `482d621` (PR #25): `Decisiones/ADR-0002-Autenticacion-Por-Piezas.md` (L59, L92, L114-L117); etiqueta `v0.3.0` (`ec645ce`): el capítulo de red (L67-L68, L73, L210) y `Demo/README.md` (L505); commit `b5a215a`: el diseño de red (L449-L451); etiqueta `v0.1.3` (`c7b7ff4`): `Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` (L73-L75).
- IETF, RFC 8252, *OAuth 2.0 for Native Apps* (octubre de 2017), https://www.rfc-editor.org/rfc/rfc8252, «Abstract».
- IETF, RFC 9700, *Best Current Practice for OAuth 2.0 Security* (enero de 2025), https://www.rfc-editor.org/rfc/rfc9700, §2.4.
- Microsoft Learn, *Generate tokens with dotnet user-jwts*, https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0 (actualizada el 2026-12-04).
- Spring Security 7.2.0, *OAuth 2.0 Resource Server JWT*, https://docs.spring.io/spring-security/reference/servlet/oauth2/resource-server/jwt.html.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `Demo/src/UICascaron.Shell/IngresoDelCascaron.targets` (L14-L17, L29), `Demo/src/UICascaron.Shell/Platforms/Android/MainActivity.cs` (L20-L24), `Demo/scripts/guion.sh` (L75-L78, L82-L90) y `Demo/src/UICascaron.Content/wwwroot/css/app.css` (L557-L583).
- `Ejemplos/07-Movil/EJ-N13.9-Red-Y-Cuenta/` (`capturas/5-cuenta.png` y las `0.5.3-telefono-*`, `SALIDA.md`, §8 con la 0.2.0 y §9 con la 0.5.3); `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (`SALIDA.md`); `Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/`.

<a id="u-n13-7"></a>
## U-N13.7 Probar la app y proteger lo que funciona

Marca PPS: opcional

**Qué es.** En las unidades anteriores la app de captura se armó por partes: el contenedor nativo ([U-N13.2](#u-n13-2)), el contenido ([U-N13.3](#u-n13-3)), el puente entre los dos ([U-N13.4](#u-n13-4)), la actualización firmada ([U-N13.5](#u-n13-5)) y la cola sin red ([U-N13.6](#u-n13-6)). Cada parte tiene pruebas. Esta unidad responde la pregunta que queda: ¿cómo sé que un cambio no rompió lo que andaba antes de que llegue a un teléfono? La respuesta tiene tres piezas. Una lista fija de pruebas que todo cambio tiene que pasar antes de entrar a la rama común, y que se corre igual en tu máquina y en GitHub. Un error puesto a propósito, guardado como parche, que demuestra que cada prueba de esa lista vería el error de verdad. Y una prueba del contenido en un navegador de computadora, sin teléfono, que dice también qué queda para el emulador. En el caso, es lo que impide que una corrección de la pantalla del hallazgo rompa la captura de toda la cuadrilla.

**Para quién.** El practicante que cambia la app de captura del escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», y quien revisa ese cambio antes de aprobarlo. También quien tiene que mostrar que la app compila y se prueba en una computadora que nunca la tuvo, sólo con Docker (escenario E4, «Demostración en otra computadora, contenedores desde cero»). Los escenarios E1 a E7 y los contextos C1 a C5 están en el marco de referencia (`MR`): [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos). C1 es el método, tradicional (B) o con SDD (C): las pruebas son las mismas, y lo que cambia es dónde se escribe qué se prueba ([T-N13.7.1](#t-n13-7-1), parte 3).

**Qué deja.** Correr en tu máquina la compuerta de la demo de UICascaron, verla en verde, romperla tres veces con los parches del framework, ver en qué paso aparece cada rojo y dejar el código como estaba; y decir, de un cambio dado, qué lo prueba sin teléfono y qué queda para el emulador. Se comprueba reproduciendo las corridas de EJ-N13.10: la verde, el rojo de las unitarias y el rojo del contenedor nativo, que sólo aparece en el último paso. Ejercita el punto 2 de la definición de terminado del Plan de Trabajo de la PPS (la práctica profesional supervisada), «regla en la capa de aplicación con pruebas unitarias», usado como compuerta: el rojo visto antes del verde.

**Qué hay que saber antes.**
- [U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2) (guía 2, «Unitarias y dobles»): una prueba se cree cuando se la vio fallar con la regla rota a propósito. Esta unidad lleva esa idea de una prueba a la lista entera.
- [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4) (guía 2, «La prueba depende de la capa»): qué clase de prueba lleva cada capa. Acá se usa como dada.
- [U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1) (complemento de Entorno, «Git y ramas cortas»): la rama corta y el PR (*pull request*, el pedido de integrar una rama) revisado.
- [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) (complemento de Entorno, «Integración continua»): el workflow que corre en cada PR y el guion local que hace lo mismo.
- [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (complemento de Entorno), sólo para correr los ejercicios en un contenedor Docker.
- [T-N13.3.4](#t-n13-3-4) (esta guía), para [T-N13.7.3](#t-n13-7-3): el ejercicio del contenido en el navegador.
- Leer un parche (un archivo de diferencias, `diff`): ninguna unidad anterior lo enseña; se explica en [T-N13.7.2](#t-n13-7-2), parte 2.

**Temas.** [T-N13.7.1 La compuerta](#t-n13-7-1) · [T-N13.7.2 Rojo provocado](#t-n13-7-2) · [T-N13.7.3 Contenido sin teléfono](#t-n13-7-3)

**Versiones y entorno de este capítulo.** UICascaron es el repositorio público `UICascaron-Framework/UICascaron`, en borrador: cada fragmento va con su revisión y se lee por su concepto, no como una interfaz estable. La compuerta se corrió sobre la demo del commit `e63fe48`; en la etiqueta `v0.1.3` (commit `c7b7ff4`), el guion de la compuerta y los tres parches son iguales, pero cambian cinco archivos de pruebas, así que con la 0.1.3 los totales pueden ser otros: valen los de tu corrida. La compuerta corrió el 2026-12-09 en un contenedor Docker de 2 CPU y 4 GB, con la imagen de compilación del framework, `fc-demo-build:f327f6144f9b` (SDK de .NET 10.0.400, el que fija `Demo/global.json`), y GNU `patch` fuera del contenedor. `ci-local.sh` corrió dentro de esa imagen, y no desde la máquina con `scripts/contenedor.sh`, como lo corre el lector (`SALIDA.md` de EJ-N13.10, §4). Ese camino se corrió el 2026-12-10 sobre `e63fe48`, con la imagen construida desde la receta (`SALIDA.md`, §8): con el volumen `fc-nuget` recién creado, la restauración no podía escribir («Access to the path '/nuget/packages' is denied.»), y con el volumen pasado a tu usuario, el paso 1 quedó en rojo con NU1903, un aviso de seguridad de dos paquetes que la demo recibe como dependencias; en un clon de `main`, lo mismo (`SALIDA.md`, §7). El lector instala la 0.5.3 (etiqueta `v0.5.3`, commit `48fd43b`), pero las órdenes de la compuerta quedan en la `v0.5.2` (commit `0d3c710`): con ella, el 2026-12-19, la compuerta quedó en verde y el rojo provocado del contrato cortó en el paso 4 (`SALIDA.md`, §14). De la 0.5.2 a la 0.5.3 no cambian el contrato, el contenedor nativo ni las herramientas, pero con la 0.5.3 la compuerta no se corrió: queda SIN VERIFICAR. Antes, el lector instalaba la 0.2.0 (etiqueta `v0.2.0`, commit `252f9ca`): con ella, el 2026-12-18, la compuerta quedó en verde y el rojo provocado del contrato cortó en el paso 4, los dos con `ci-local.sh` desde la máquina (`SALIDA.md`, §10); con la 0.1.5, el 2026-12-11, igual (§9). Los ejemplos que corrieron con `e63fe48`, la 0.1.5, la 0.1.3 o la 0.1.2 quedan como corrieron, con su versión dicha. El contenido en el navegador es el de [T-N13.3.4](#t-n13-3-4): Chromium sin ventana manejado por Playwright 1.62.1, en la imagen oficial `mcr.microsoft.com/playwright:v1.62.1-noble`, sobre `v0.1.3`, y otra vez sobre `v0.5.3` (EJ-N13.3, `SALIDA.md` §14). Las fuentes del framework que se citan son dos documentos de su repositorio: la guía del desarrollador (`DG`) y la estrategia de pruebas (`T04`), los dos en `e63fe48`.

<a id="t-n13-7-1"></a>
### T-N13.7.1 La compuerta

Marca PPS: opcional · Escenarios: E5, E4 · Ejemplos: EJ-N13.10 (E\*: la compuerta en verde con `e63fe48`, pasos 0 a 4 y completa, 2026-12-09; con `v0.5.2`, pasos 0 a 4, verde y rojo del contrato, 2026-12-19)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué tiene que pasar un cambio de la app antes de entrar a `main`, a correr eso mismo en tu máquina antes de abrir el PR, y a leer qué paso de la compuerta mira qué parte de la app.

**Qué se necesita.** Las capas de la app ([U-N13.1](#u-n13-1) a [U-N13.6](#u-n13-6)), el PR ([U-N6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-1)), el workflow de integración continua ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)) y Docker con `git`, para correr el ejercicio.

Una app con dos partes que se publican por caminos distintos puede romperse de muchas maneras: una regla del dominio, el actualizador, el contrato del puente, el contenido o el propio APK. Ninguna persona se acuerda de probar todo eso a mano en cada cambio. UICascaron lo resuelve con una lista fija de pasos, en un orden fijo, que todo PR tiene que pasar: la compuerta. La misma lista está escrita en un guion, `scripts/ci-local.sh`, que corrés en tu máquina antes de abrir el PR, y en un workflow de GitHub que la corre en cada PR. La sección muestra los siete pasos, la corrida en verde de EJ-N13.10 y un detalle que importa: el workflow del repositorio corre sólo los pasos 0 a 4, y el APK queda afuera.

#### 2. Definición

**¿Qué tiene que pasar un cambio, sin que nadie lo decida en el momento, para poder entrar a la rama común?**

**Respuesta: un conjunto fijo de pruebas que el PR tiene que pasar para poder fusionarse; si una falla, el cambio no debería entrar, y lo que lo impide es la protección de la rama.**

Resuelve que la decisión de integrar no dependa de la memoria ni del criterio de quien revisa ese día. La estrategia de pruebas del framework la define así: «**Compuerta.** El conjunto de pruebas que un PR tiene que pasar para poder fusionarse» (`T04` L44). Lo que la compuerta exige es una lista de comprobaciones de sí o no, cada una con su código de salida: 0 es verde, distinto de 0 es rojo. **Qué no es:** la regla que dice qué clase de prueba lleva cada capa. Esa regla es de [T-N5.1.4](../02-Pruebas/Pruebas.md#t-n5-1-4) y decide cómo se escribe cada prueba; la compuerta decide cuáles de esas pruebas son obligatorias para integrar y en qué orden corren. Tampoco es la integración continua: la integración continua es la máquina que corre la lista en cada PR ([U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6)); la compuerta es la lista. Y la lista sola no bloquea nada: lo que impide fusionar con un rojo es la **protección de la rama**. GitHub la describe así: «After enabling required status checks, all required status checks must pass before collaborators can merge changes into the protected branch» (GitHub Docs, *About protected branches*), y [T-N6.6.1](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-6-1) lo enseña: «La CI sola informa; la protección es la que bloquea». En UICascaron, al 2026-12-09, `main` no está protegida: la API de GitHub (`/repos/UICascaron-Framework/UICascaron/branches/main`) devuelve `"protected": false`, y el framework deja la protección de `main` para un tramo posterior de su plan (`00-Marco.md` en `e63fe48`, L136-L137). En ese repositorio, el rojo lo hace cumplir quien revisa.

**¿Cómo sabés, antes de abrir el PR, qué te va a contestar la máquina de GitHub?**

**Respuesta: corriendo en tu máquina un guion que hace los mismos pasos, en el mismo orden, que el workflow.**

Resuelve el «en mi máquina andaba». `T04` lo dice como regla: «Corrés `scripts/ci-local.sh` antes de abrir el PR; en el runner corre lo mismo, en el mismo orden» (L46); un **runner** es la máquina que ejecuta el workflow. El guion lista sus pasos en el encabezado (`Demo/scripts/ci-local.sh` en `e63fe48`, L6-L12):

| Paso | Qué hace, como lo dice el guion | Qué parte de la app mira |
| --- | --- | --- |
| 0 | «base del PR»: copia de la demo en la rama de destino, para comparar contrato y definiciones | Lo ya publicado (ver el bloque siguiente) |
| 1 | «build»: `UICascaron.Demo.SinMaui.slnf`, avisos como error (`CI=true`) | Todo menos el contenedor nativo |
| 2 | «Core.Tests»: dominio, reglas portadas y contrato | Las reglas ([U-N13.6](#u-n13-6)) |
| 3 | «Update.Tests»: actualizador | La actualización firmada ([U-N13.5](#u-n13-5)) |
| 4 | «Gate.Tests»: instantánea del contrato, definiciones, catálogo frente al manifiesto, contenido sin AOT | El puente ([U-N13.4](#u-n13-4)) y el contenido ([T-N13.3.4](#t-n13-3-4)) |
| 5 | «contenido»: `dotnet publish` del contenido Blazor y «empaquetar» | Que el contenido se publique ([U-N13.5](#u-n13-5)) |
| 6 | «APK»: el contenedor nativo para `android-arm64` | Que el contenedor nativo compile ([U-N13.2](#u-n13-2)) |

Los pasos 2 a 4 corren cada uno una **suite**, el conjunto de pruebas de un proyecto de pruebas. «Sin AOT» quiere decir publicado sin compilación anticipada: AOT se define en [T-N13.1.3](#t-n13-1-3), y [T-N13.3.4](#t-n13-3-4) explica por qué el contenido va sin ella. Un **archivo `.slnf`** es un filtro de solución: nombra qué proyectos de la solución se compilan. El de la demo lista ocho proyectos y no incluye `UICascaron.Shell`, el contenedor nativo (`Demo/UICascaron.Demo.SinMaui.slnf` en `e63fe48`); por eso los pasos 1 a 4 corren sin MAUI y en segundos. **Avisos como error** quiere decir que, con la variable `CI` en `true`, un aviso del compilador detiene la compilación igual que un error (`Demo/Directory.Build.props` en `e63fe48`, L18: `TreatWarningsAsErrors` con la condición `'$(CI)' == 'true'`); el guion la fija siempre (`ci-local.sh` L44). **Qué no es:** un guion «parecido» al de la integración continua. `T04` pone en la columna pobre «Un local "parecido" al CI» y en la buena «`ci-local.sh` y el workflow con los mismos pasos en el mismo orden» (§6). Y hay un detalle que no se ve en la tabla: el workflow del repositorio corre sólo los pasos 0 a 4. Lo dice su encabezado, «El APK y el contenido no van acá todavía» (`.github/workflows/compuerta.yml` en `e63fe48`, L2-L3), y su último paso es `bash Demo/scripts/ci-local.sh --hasta 4` (L40-L41); en `v0.1.3` ese paso sigue igual. El paso 6 lo tenés que correr vos ([T-N13.7.2](#t-n13-7-2) muestra qué pasa si no).

**¿Contra qué compara la compuerta un cambio en el contrato del puente o en una pregunta del formulario?**

**Respuesta: contra la base del PR, una copia de la demo tal como está publicada en la rama de destino, que el paso 0 extrae antes de probar.**

Resuelve que un cambio que rompe lo ya publicado (cambiar un método del puente sin subir su versión, editar una pregunta sin subir la versión de la definición) se detecte comparando con lo que ya está en `main`, y no sólo mirando el código nuevo. El guion la arma con `git archive` desde `origin/main`, o desde la rama que diga `FC_BASE_REF`, en `salida/compuerta/base` (`ci-local.sh` L85-L111). Si la carpeta no está en un repositorio git, no hay con qué comparar y el guion lo dice: «base: la demo no está en un repositorio git → base vacía» (L107). **Qué no es:** la rama de tu cambio, ni una prueba más. Es el dato contra el que comparan las pruebas de `Gate.Tests`. Con una copia fuera de git, como en el ejercicio, la base queda vacía y esas comparaciones no tienen nada que comparar; con un clon del repositorio, la base es la demo de `main`. Ese segundo caso se corrió el 2026-12-10 en un clon de `main` (`d4df442`): el paso 0 imprime «base: origin/main:Demo → salida/compuerta/base» y la compuerta quedó en verde, con 226, 102 y 71 pruebas, con la auditoría de paquetes apagada (`NuGetAudit=false`) para ver el resto de la compuerta: sin eso, el paso 1 quedaba en rojo con NU1903, un aviso de seguridad de dos paquetes que la demo recibe como dependencias, que `CI=true` vuelve error (`SALIDA.md` de EJ-N13.10, §7.2). Con la 0.1.5, en un clon en `v0.1.5`, el paso 0 imprime lo mismo y la compuerta queda en verde sin ese desvío (§9.2). El de un clon sin la demo en `main` queda SIN VERIFICAR, como en la guía del framework (`DG` L310-L314).

**En los conocimientos de UICascaron.** El conocimiento de .NET MAUI del framework marca el límite de lo que la compuerta y el navegador ven: «El navegador no ve lo nativo», y en una vista nativa sin emulador ni teléfono el juicio es «Sin observar», que «nunca da “validado”» (`KMAUI` en `v0.5.3`, §6, L194-L196).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Ninguna corrección de la pantalla del hallazgo, de una regla o del actualizador llega a la cuadrilla sin pasar los pasos 0 a 4 en el PR; el paso 6, en tu máquina | C2: el contenido viaja por el canal, sin la revisión de una tienda ([U-N13.5](#u-n13-5)); criterio de esta guía: la compuerta es la revisión automática que queda antes de publicar |
| E4 | La compuerta corre en una computadora que sólo tiene Docker y `git`: la primera vez construye la imagen de compilación desde el `Dockerfile` del framework | — |
| E1, E2, E3, E6, E7 | No aplica: la compuerta de esta unidad es la de la app de captura; la del tramo y el bacheo es la de la guía 2 y la de los PR del equipo, la de [U-N6.6](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-6) | — |

En C1 hay diferencia. Con B, lo que la compuerta cubre se escribe en el plan de pruebas de la guía 2, `Plantilla-Plan-De-Pruebas.md`, con una fila por nivel; esta unidad le suma las filas de la app y la del puente (parte 7). Con C, la spec declara sus restricciones (la frontera entre contenedor y contenido, el puente como contrato), y la verificación de la spec contra la compuerta es la que hace [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4) (guía 5): cada restricción tiene que tener un paso de la compuerta que la mire.

#### 4. Ejemplos concretos

**EJ-N13.10 (E\*).** Demuestra la compuerta de la demo de UICascaron en verde, primero con los pasos 0 a 4, como la corre el workflow, y después completa, con el contenido publicado y el APK. Es el ejercicio 2 de `DG` («La compuerta en verde», L286-L305), más la compuerta completa. Precondiciones: Docker, `git` y GNU `patch`; .NET no hace falta, porque cada paso corre dentro de la imagen de compilación del framework. Resultado esperado, en la corrida del 2026-12-09: pasos 0 a 4 en verde con `Core.Tests` 194 de 194, `Update.Tests` 102 de 102 y `Gate.Tests` 71 de 71, y la compuerta completa en verde con el APK firmado. Con `e63fe48`, desde el 2026-12-10 el paso 1 quedaba en rojo por una dependencia; con la 0.1.5, los pasos 0 a 4 quedan en verde («La compuerta en rojo por una dependencia, y el arreglo», después de las órdenes). Dónde: `Ejemplos/07-Movil/EJ-N13.10-Compuerta/` (`README.md` y `SALIDA.md`), corrido el 2026-12-09 sobre la demo de `e63fe48` exportada fuera de git, y el 2026-12-11 con la 0.1.5 (`SALIDA.md`, §9). La misma carpeta tiene los tres rojos de [T-N13.7.2](#t-n13-7-2).

**1. Las órdenes del lector**, con la 0.5.2 (`SALIDA.md`, §14.3; con la 0.2.0 eran las de §11.3). Llevan `FC_BASE_REF=v0.5.2` porque el paso 0 toma como base, si no se le dice otra cosa, la demo de `origin/main`, y `origin/main` avanza con cada versión que se publica: contra una base más nueva, el código de una etiqueta anterior puede dar rojo (con la 0.2.0 pasó así cuando `main` llegó a la 0.3.0, con el puente 2.1.0). Para probar una etiqueta, la base es esa misma etiqueta (`ci-local.sh` en `v0.2.0`, L17 y L99; `SALIDA.md`, §11.1):

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron && git checkout v0.5.2 && cd Demo
FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4
# en src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs, en documents.get, C("id", "string") pasa a C("id", "int")
FC_BASE_REF=v0.5.2 scripts/ci-local.sh --hasta 4
git checkout -- .
```

Con la 0.5.2 y la base fija, el verde da `Core.Tests` 350 de 350, `Update.Tests` 117 de 117 y `Gate.Tests` 134 de 134, y el paso 0 dice «base: v0.5.2:Demo»; el rojo corta en el paso 4 con «el contrato cambió y la versión del puente sigue en 2.3.0; corresponde subir el MAYOR (P3)», 133 de 134 (§14.2). Con la 0.2.0, el verde daba 267, 112 y 100, y el rojo, 99 de 100, con el puente en 2.0.0 (§11.2; la misma corrida sin `FC_BASE_REF`, cuando `origin/main` todavía era la 0.2.0, en §10.2). La corrida con la 0.1.5 está en §9.

La compuerta completa (el paso 6, con el APK) y los parches de [T-N13.7.2](#t-n13-7-2) no se corrieron con la 0.1.5, la 0.2.0 ni la 0.5.2. Las órdenes de la corrida del 2026-12-09, sobre la demo de `e63fe48` (`SALIDA.md`, §3, pasos 1, 2 y 6), quedan como corrieron, y lo que muestran queda SIN VERIFICAR con la 0.5.3; con esa demo, desde el 2026-12-10 el paso 1 da el rojo de NU1903 (abajo):

```bash
# 1. La demo de e63fe48, fuera de git (así el paso 0 arma una base vacía, como en la guía del framework)
git clone https://github.com/UICascaron-Framework/UICascaron.git
mkdir -p ~/compuerta
git -C UICascaron archive e63fe48 Demo | tar -x -C ~/compuerta --strip-components=1
cd ~/compuerta

# 2. La compuerta en verde (la primera vez construye la imagen fc-demo-build:f327f6144f9b)
scripts/ci-local.sh --hasta 4

# 6. La compuerta completa en verde
scripts/ci-local.sh
```

`git archive` exporta la carpeta `Demo/` de ese commit sin la historia de git: así el clon no se toca y la copia queda fuera de un repositorio. Si tu máquina no tiene `dotnet`, `ci-local.sh` corre cada paso dentro de la imagen con `scripts/contenedor.sh` (`ci-local.sh` L20 y L113-L123), y `contenedor.sh` monta la demo en `/work` y guarda la caché NuGet en el volumen Docker `fc-nuget` (`Demo/scripts/contenedor.sh` en `e63fe48`, L2, L15, L27 y L42-L44). Con el `contenedor.sh` de `e63fe48` y de la 0.1.3, ese volumen nacía con dueño `root`, y como `contenedor.sh` corre con tu usuario, la primera vez el paso 1 fallaba con «Access to the path '/nuget/packages' is denied.» hasta que se le cambiaba el dueño (`SALIDA.md`, §8.2 y §8.3). Con la 0.1.5, `contenedor.sh` crea sus volúmenes, `fc-nuget` y `fc-home`, con tu usuario y la etiqueta `uicascaron.dueno`, y `ci-local.sh` corrió desde la máquina sin ese paso (`SALIDA.md`, §9.2). Al terminar podés borrar `salida/`, `bin/` y `obj/`, y el volumen con `docker volume rm fc-nuget` (`SALIDA.md`, §3); con la 0.1.5, también `fc-home`. Si tu máquina tiene `dotnet`, los pasos corren con ese SDK y no con la imagen (`ci-local.sh` L113-L114); el paso 6 necesita entonces la carga de trabajo de MAUI para Android instalada, y ese camino también queda SIN VERIFICAR.

**La compuerta en rojo por una dependencia, y el arreglo.** Con la demo de `e63fe48`, las órdenes de la corrida y la misma imagen, el 2026-12-10 el paso 1 se cortó con dos `error NU1903`: `Microsoft.Extensions.Validation` 10.0.11 y `Microsoft.Bcl.Cryptography` 10.0.2 tenían un aviso de seguridad publicado de gravedad alta, y `CI=true` vuelve ese aviso error (`SALIDA.md`, §8.2; en un clon de `main`, lo mismo, §7.2). El rojo era real, y lo daba una dependencia, no el código: ninguno de los dos paquetes se nombra en un proyecto de la demo; llegan como dependencias de otros. En la corrida de §7.2, para ver el resto de la compuerta, se apagó la auditoría de paquetes con `NuGetAudit=false`. El arreglo es subir de versión: la 0.1.5 sube ASP.NET Core a 10.0.16 y fija `Microsoft.Bcl.Cryptography` en 10.0.16 en el receptor, y con ella la compuerta queda en verde sin `NU1903`, el rojo provocado del contrato sigue cortando en el paso 4, y `ci-local.sh` corre desde la máquina (`SALIDA.md`, §9.2).

Para subir a la 0.1.5 una app hecha con una plantilla anterior, la lista de UICascaron:
- `VersionUICascaron` a 0.1.5, en `Directory.Build.props` y en `.config/dotnet-tools.json`;
- copiar de la plantilla nueva `scripts/contenedor.sh`, `scripts/guion.sh` y `.config/dotnet-tools.json`;
- copiar `versionado/puente.json` de esa versión del framework: el guion lo usa para la carpeta del canal (`README.md` de la app de la plantilla, en `v0.1.5`);
- si la app copió `app.css` o `index.html` de una plantilla anterior, sumar en `index.html` el enlace a `_content/UICascaron.Content.Kit/css/tokens.css` antes del de `css/app.css`, o tomar los dos archivos de la plantilla nueva;
- en una app de la 0.1.4, para los guiones sin permiso de ejecución alcanza con `chmod +x scripts/*.sh`.

Para la 0.2.0, quien usaba el ingreso de ensayo de la 0.1.5 encuentra dos cortes, `FC_OIDC_EMISOR` y `-p:FcModoDeIngreso`, que dicen qué usar (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md` §11.2, pasos 8 y 9); el resto de la subida de una app anterior a la 0.2.0 queda SIN VERIFICAR.

Para la 0.5.x, el estilo por defecto (ADR-0003, con el azul de marca #1D5E84) llega en dos partes. Los colores vienen en el paquete (`tokens.css`), y para ellos alcanza con subir los paquetes. La cabecera, la navegación, el menú ⋮ y el teclado están en archivos que la plantilla copia a la app: `MainLayout.razor`, `app.css`, `index.html`, `Estilo/Tokens.xaml` y `scripts/tokens.py` (`Demo/scripts/plantilla.sh` en `v0.5.3`, L32, L69-L70, L102-L104 y L109-L110). Una app ya generada no los toma con sólo subir los paquetes: los copia de la plantilla nueva. Los ejemplos de esta guía generan la app de cero y los toman solos; la subida sobre una app existente queda SIN VERIFICAR.

La app de la plantilla 0.1.5 trae además `VersionAspNetCore` 10.0.16 en su `Directory.Build.props` (`Ejemplos/07-Movil/EJ-N13.1-Compilar/SALIDA.md`, §10.1), la versión que quita el `NU1903` de `Microsoft.Extensions.Validation`. Esa subida no se corrió sobre una app existente: queda SIN VERIFICAR como subida. Lo verificado es una app nueva de la 0.1.5 que compila con 0 advertencias (EJ-N13.1, §10) y la compuerta de la demo de `v0.1.5` en verde (§9).

**2. El tramo de la corrida verde, pasos 0 a 4** (`SALIDA.md`, §6, corrida 1; se quitan las líneas de restauración y de compilación de cada proyecto, la de inicio de cada serie de pruebas y el tiempo del build):

```text
=== 0. Base del PR ===
base: la demo no está en un repositorio git → base vacía

=== Cadena de herramientas (global.json fija el SDK con rollForward latestPatch) ===
10.0.400

=== 1. Build sin el cascarón MAUI, avisos como error ===
Compilación correcta.
    0 Advertencia(s)
    0 Errores

=== 2. Core.Tests ===
Correctas! - Con error:     0, Superado:   194, Omitido:     0, Total:   194, Duración: 262 ms - UICascaron.Core.Tests.dll (net10.0)

=== 3. Update.Tests ===
Correctas! - Con error:     0, Superado:   102, Omitido:     0, Total:   102, Duración: 605 ms - UICascaron.Update.Tests.dll (net10.0)

=== 4. Gate.Tests (FC_GATE_BASE=salida/compuerta/base) ===
Correctas! - Con error:     0, Superado:    71, Omitido:     0, Total:    71, Duración: 1 s - UICascaron.Gate.Tests.dll (net10.0)
```

Código de salida 0, en 31,7 s, con la primera restauración de paquetes incluida. Cada título `=== n. … ===` es un paso de la tabla de la parte 2, y la línea del paso 0 es la base vacía del tercer bloque.

**3. La compuerta completa** (`SALIDA.md`, §2 y §6, corrida 5). Los pasos 1 a 4 dan lo mismo. El paso 5 publica el contenido y lo empaqueta: `contenido-1.0.0.zip`, 47 archivos, 3.782.290 B. El paso 6 compila el contenedor nativo (se quitan la restauración, las líneas `UICascaron.Core ->` y `UICascaron.Shell ->` de cada proyecto compilado, un aviso informativo sobre XAML y los tiempos de `time`):

```text
=== 6. APK del cascarón (android-arm64) ===
Compilación correcta.
    0 Advertencia(s)
    0 Errores
Tiempo transcurrido 00:01:34.18
-rw-r--r-- 1 ubuntu ubuntu 53139751 dic  9 18:15 src/UICascaron.Shell/bin/Debug/net10.0-android/android-arm64/com.uicascaron.demo-Signed.apk
```

Código de salida 0, en 1 min 50 s.

**4. Si comparás con la guía del framework.** El ejercicio 2 de `DG` registra 211, 102 y 52 pruebas, de una corrida del 2026-10-26 (L292-L301). Sobre `e63fe48` son 194, 102 y 71: las cifras de `DG` son de una versión anterior de la demo. Valen las de tu corrida. Con `v0.1.3`, los totales pueden ser otros, porque cambian cinco archivos de pruebas (`SALIDA.md`, §1): valen también los de tu corrida. Con la 0.1.5 fueron 226, 102 y 71 (`SALIDA.md`, §9.2).

**5. La corrida y tus órdenes.** Lo que cambia entre la corrida de EJ-N13.10 y las órdenes del punto 1 está en `SALIDA.md`, §4.

#### 5. Preguntas guía

- Tu cambio toca la pantalla del hallazgo y una regla de validación. ¿Qué pasos de la compuerta lo miran, y cuál no hace falta para saber si la regla anda?
  - *Pista:* la tabla de la parte 2, columna «Qué parte de la app mira».
- El PR está en verde en GitHub. ¿Qué no te dice ese verde sobre el APK?
  - *Pista:* el final del segundo bloque de la parte 2 (`compuerta.yml`, L40-L41).
- ¿Por qué correr `ci-local.sh` antes de abrir el PR, si el workflow lo va a correr igual?
  - *Pista:* el segundo bloque de la parte 2 (`T04` L46 y §6).
- Corriste la compuerta en un clon del repositorio y no en una copia. ¿Qué cambia en el paso 0, y qué pruebas lo usan?
  - *Pista:* el tercer bloque de la parte 2.
- Un compañero dice que su corrida dio 211 pruebas en `Core.Tests` y la tuya 194. ¿Alguno de los dos está mal?
  - *Pista:* el punto 4 de la parte 4.
- ¿Cuándo no aplica? Cuando el cambio es sólo de documentación fuera de la demo, o cuando lo que querés probar necesita un teléfono: eso no lo mira ningún paso de la compuerta.
  - *Pista:* [T-N13.7.3](#t-n13-7-3), tercer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Pasó el CI» como prueba de que la app anda | «Pasos 0 a 4 en verde en el PR y el paso 6 en verde en mi máquina, sobre el mismo commit» |
| Un guion local que compila y prueba «más o menos» lo que hace el workflow | El mismo `ci-local.sh` en los dos lados, con los mismos pasos en el mismo orden (`T04` §6) |
| Totales de pruebas copiados de la guía del framework | Totales de tu corrida, con la revisión, la imagen y la fecha |
| Una corrida verde sin decir si la base estaba vacía | La línea del paso 0 copiada con la salida, porque dice contra qué se comparó |

La segunda fila sale de `T04` §6; las demás son criterio de esta guía, con la corrida de EJ-N13.10.

**Antipatrones.** Saltear el paso 6 porque «el PR ya está verde»; agregar a la compuerta una prueba que nadie vio fallar ([T-N13.7.2](#t-n13-7-2)); reintentar el workflow hasta que pase: `T04` manda las pruebas intermitentes, las que pasan y fallan sobre el mismo código, a cuarentena y no a reintentos (L59-L61).

**Puntos clave.**
- La compuerta es la lista de pruebas que un PR tiene que pasar para fusionarse; la integración continua es la máquina que la corre, y la protección de la rama, la que impide fusionar con un rojo. Sin protección, como en UICascaron al 2026-12-09, lo impide quien revisa.
- `ci-local.sh` corre en tu máquina los mismos pasos, en el mismo orden.
- El workflow del repositorio corre los pasos 0 a 4: el APK (paso 6) lo corrés vos.
- La base del PR es lo ya publicado en `main`; con una copia fuera de git queda vacía.
- En `e63fe48`: 194, 102 y 71 pruebas en verde, y el APK compila (2026-12-09).

#### 7. Anexo

**Las filas de la app en el plan de pruebas.** El plan de pruebas es una plantilla de la guía 2, `Plantilla-Plan-De-Pruebas.md`, que comenta entera su tema dueño, [T-N5.7.1](../02-Pruebas/Pruebas.md#t-n5-7-1). Aquí se comentan sólo las filas de su sección «2. Niveles» que suma la app de captura, con la fila del puente; las columnas son las de la plantilla. La columna «Quién» queda para el equipo.

```markdown
## 2. Niveles
| Nivel | Qué verifica | Dónde corre | Quién |
| --- | --- | --- | --- |
| Build sin el contenedor nativo | <!-- ¿Qué proyectos compila el paso 1, y con qué filtro? --> | ci-local.sh, paso 1 | |
| Unitarias del dominio | <!-- ¿Qué reglas del formulario y de la cola cuida Core.Tests? --> | ci-local.sh, paso 2 | |
| Unitarias del actualizador | <!-- ¿Qué casos de la actualización firmada se prueban sin teléfono? --> | ci-local.sh, paso 3 | |
| Puente: instantánea del contrato | <!-- ¿Qué prueba falla si cambia un método sin subir la versión del puente? --> | ci-local.sh, paso 4 (Gate.Tests) | |
| Catálogo, definiciones, contenido sin AOT | <!-- ¿Contra qué base del PR se comparan? --> | ci-local.sh, paso 4 (Gate.Tests) | |
| APK del contenedor nativo | <!-- ¿Quién lo corre, si el workflow se corta en el paso 4? --> | ci-local.sh, paso 6, en la máquina del autor | |
| Contenido en navegador | <!-- ¿Qué pantallas recorre, con qué puente simulado? (T-N13.7.3) --> | probar-en-navegador.sh | |
| Teléfono o emulador | <!-- ¿Qué se prueba a mano, y dónde queda el registro? (T-N13.7.3) --> | manual, con registro, fuera del PR | |
```

La fila del puente es la cuarta: según `T04`, la instantánea del contrato está en `Gate.Tests/Contrato/InstantaneaDelContratoTests.cs` y su rojo se provoca así: «Cambiar la forma de un método sin subir el puente» (`T04` L119). Ese rojo se corrió en un clon de `main` (`SALIDA.md` de EJ-N13.10, §7.2): con el parámetro `id` de `documents.get` cambiado de `string` a `int` y el puente en 1.4.0, falla `ElCodigoCoincideConContratoJson` con «[Mayor] «documents.get», parámetros: «id» cambió de tipo string → int»; si además se regenera `contrato.json` sin subir la versión, el código y la instantánea coinciden y falla `LaVersionSubeSegunLaClasificacionFrenteALaBase`, la comparación con la base de `main`. La sección «3. Exclusiones» de la misma plantilla recibe lo que esta tabla no cubre: en `e63fe48`, el APK en el PR y todo lo que necesita un teléfono.

**Lista de verificación.**
- [ ] Corrí `scripts/ci-local.sh --hasta 4` antes de abrir el PR, y está en verde.
- [ ] Corrí la compuerta completa, con el paso 6, sobre el mismo commit.
- [ ] Copié la línea del paso 0 y los totales de cada suite, con la revisión, la imagen y la fecha.
- [ ] Sé qué paso mira cada parte que toqué.
- [ ] Lo que la compuerta no mira está en las exclusiones del plan.

**Fuentes.**
- UICascaron, commit `e63fe48` (`e63fe48b4c1180ab682072d0063acd50c38a1a72`), https://github.com/UICascaron-Framework/UICascaron: `04-Estrategia-De-Pruebas.md` (`T04`: L44, L46, L59-L61, L119, §6), `Developer-Guide.md` (`DG`: L286-L314), `Demo/scripts/ci-local.sh` (L6-L12, L20, L44, L85-L123), `Demo/scripts/contenedor.sh` (L2, L15, L27, L42-L44), `Demo/UICascaron.Demo.SinMaui.slnf`, `Demo/Directory.Build.props` (L18), `.github/workflows/compuerta.yml` (L2-L3, L40-L41), `00-Marco.md` (L136-L137); etiqueta `v0.1.3` (`c7b7ff4`), `.github/workflows/compuerta.yml`.
- GitHub Docs, *About protected branches*, https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches. API de GitHub, https://api.github.com/repos/UICascaron-Framework/UICascaron/branches/main (campo `protected`).
- EJ-N13.10: `Ejemplos/07-Movil/EJ-N13.10-Compuerta/README.md` y `SALIDA.md` (§2 a §4 y §6, corridas 1 y 5; §7.2 y §8.2, el rojo por NU1903; §9, la compuerta con la 0.1.5). Imagen `fc-demo-build:f327f6144f9b`, con el id que registra `SALIDA.md`, §1.
- Consultado el 2026-12-09.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KMAUI` (§6, L194-L196).

<a id="t-n13-7-2"></a>
### T-N13.7.2 Rojo provocado

Marca PPS: opcional · Escenarios: E5, E4 · Ejemplos: EJ-N13.10 (ver [T-N13.7.1](#t-n13-7-1); E\*: tres rojos provocados con `e63fe48`, 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A demostrar que cada prueba de la compuerta vería el error que dice cuidar, rompiendo el código a propósito con un parche guardado en el repositorio; a ver en qué paso aparece cada rojo; a deshacer el parche y dejar el código igual que antes; y a saber adónde va un rojo que no provocaste vos.

**Qué se necesita.** La compuerta y sus pasos ([T-N13.7.1](#t-n13-7-1)), la prueba vista fallar ([U-N5.2](../02-Pruebas/Pruebas.md#u-n5-2)) y GNU `patch` en tu máquina.

Una compuerta en verde puede estar en verde porque cuida todo o porque no mira nada. La única forma de saberlo es romper a propósito lo que dice cuidar y ver que se pone en rojo. UICascaron guarda esos errores a propósito como parches, en la carpeta `etapas/` de la demo: tres capas tienen su parche, y los rojos de las demás se provocan desde las propias pruebas (parte 2). En esta sección se aplican los tres, cada uno sobre la compuerta en verde de [T-N13.7.1](#t-n13-7-1), y cada rojo aparece en un paso distinto. El tercero enseña lo que más importa: el error del contenedor nativo deja verdes los pasos 1 a 5 y sólo lo ve el paso 6, el que el workflow del repositorio no corre.

#### 2. Definición

**¿Cómo sabés que una suite en verde está mirando algo, y no pasa porque no mira nada?**

**Respuesta: rompiendo a propósito lo que la suite dice cuidar, con el cambio más chico posible, y viendo que se pone en rojo.**

Resuelve la suite que pasa siempre. `T04` lo define: «**Rojo provocado.** Un cambio mínimo que debe hacer fallar una suite, para demostrar que la suite mira lo que dice mirar» (L51-L52), y el conocimiento del framework lo vuelve regla: «cada compuerta tiene un parche que la hace fallar a propósito, para probar que detecta» (`Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` en `e63fe48`, §9). Que el cambio sea mínimo importa: si rompe muchas cosas a la vez, el rojo no dice cuál de ellas vio la prueba. Y tiene que ser un cambio que la prueba deba ver: `T04` da el caso de un parche que cambiaba sólo una constante y «queda en verde, y por eso no sirve como prueba de la protección» (L68-L70), y su plantilla pregunta, para cada parche, «¿Es el cambio mínimo que debe fallar?» (L169). **Qué no es:** una prueba que falla por azar. Una prueba que pasa y falla sobre el mismo código es una **prueba intermitente** (*flaky*), y va a cuarentena (`T04` L59-L61); el rojo provocado falla siempre, con el parche puesto, y pasa siempre, sin él. Tampoco es lo mismo que ver una unitaria en rojo mientras se la escribe ([T-N5.2.1](../02-Pruebas/Pruebas.md#t-n5-2-1)): aquel rojo se ve una vez y se pierde; este queda guardado en el repositorio para que cualquiera lo repita sobre la compuerta entera.

**¿Dónde se guarda el error puesto a propósito, para que otra persona lo aplique igual y lo saque sin dejar rastro?**

**Respuesta: como un parche en `etapas/`, que se aplica con `patch -p1` y se deshace con `patch -R -p1`.**

Un **parche** es un archivo de texto con las diferencias entre dos versiones de uno o más archivos, en el formato de `diff`: por cada archivo, su ruta (`---` la de antes, `+++` la de después), un encabezado `@@` con las líneas donde cae el cambio, las líneas de contexto sin marca, las que se quitan con `-` y las que se agregan con `+`. La orden `patch` lo aplica sobre la carpeta; con `-R` lo aplica al revés y deshace el cambio; con `-p1` quita de cada ruta el primer componente (`a/` o `b/`). La demo lo explica así: «Los parches se aplican desde la carpeta de la demo y se deshacen con `-R`» (`Demo/etapas/README.md` en `e63fe48`, L3-L9). Resuelve que el error sea siempre el mismo, en el mismo lugar, para todos; y que deshacerlo devuelva el código exacto. **Qué no es:** una edición a mano «para probar», que nadie puede repetir igual ni deshacer con certeza; tampoco una rama con el error, que se mezcla con la historia del proyecto. La demo trae tres parches, uno por capa que se rompe sin tocar las pruebas; los rojos de las otras capas (la instantánea del contrato, las definiciones, el catálogo, el contenido con AOT) «se provocan desde las propias pruebas o con `guion.sh humo`» (`etapas/README.md` L17-L18).

**¿Por qué un error puede estar en el código y la compuerta seguir en verde?**

**Respuesta: porque cada rojo aparece sólo en el paso que mira esa parte de la app; si la compuerta se corta antes de ese paso, el error pasa.**

Resuelve leer bien un verde. En la demo, el paso 1 compila todo menos el contenedor nativo ([T-N13.7.1](#t-n13-7-1), parte 2), y ninguna suite lo compila. Un error en `App.cs` del contenedor nativo no lo ve nadie hasta el paso 6, el APK. Con `--hasta 4`, que es como corre el workflow del repositorio, la compuerta termina en verde con el contenedor roto: EJ-N13.10 lo midió (parte 4, punto 3). **Qué no es:** un defecto de las pruebas. Es una decisión de diseño de la compuerta (lo rápido en el PR, el APK aparte), y por eso el verde de los pasos 0 a 4 se informa como «pasos 0 a 4», no como «la app compila». La pregunta para cada rojo provocado es doble: si la suite lo ve, y si el paso que lo ve se corre.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Antes de confiar en la compuerta de la app, ver que cada suite se pone en rojo con su parche: la regla del formulario, el aviso del compilador y el contenedor nativo | C2: un error del contenedor nativo viaja por la tienda y no se arregla con una actualización del contenido ([U-N13.1](#u-n13-1)); por eso importa verlo en el paso 6 |
| E4 | Los tres rojos se repiten en una computadora que sólo tiene Docker, `git` y `patch`, y el código vuelve a quedar igual | — |
| E1, E2, E3, E6, E7 | No aplica: los parches de esta unidad son de la demo de la app de captura. La regla del validador se parece al rechazo de datos inválidos del alta de un activo (E2), pero esa regla y su prueba son de la guía 1 y de la guía 2 | — |

#### 4. Ejemplos concretos

**EJ-N13.10 (ver [T-N13.7.1](#t-n13-7-1)).** Aquí se usan sus corridas 2, 3 y 4: los tres parches de `etapas/`, cada uno sobre su copia en verde, y su deshacer. Resultado esperado: un rojo en `Core.Tests`, uno en el build y uno sólo en el APK, con código de salida 1 cada uno, y el código igual al verde después de `patch -R`. Son los ejercicios 3 y 4 de `DG` (L316-L339) y la fila del APK de su §7 (L493).

**1. Las órdenes del lector** (`SALIDA.md`, §3, pasos 3 a 5), desde la copia de la demo de `e63fe48` de [T-N13.7.1](#t-n13-7-1), parte 4. Corrieron el 2026-12-09, con esa copia en verde, y quedan como corrieron: con la 0.1.5 no se corrieron, y lo que muestran queda SIN VERIFICAR con ella (los tres parches también están en `Demo/etapas/` de `v0.1.5`). Desde el 2026-12-10, con esa copia el paso 1 se corta antes por `NU1903` (`SALIDA.md`, §8.2):

```bash
# 3. Un rojo en las unitarias
patch -p1 < etapas/M-validador-largo-minimo.patch
scripts/ci-local.sh --hasta 4
patch -R -p1 < etapas/M-validador-largo-minimo.patch

# 4. Un aviso que se vuelve error
patch -p1 < etapas/aviso-promovido-a-error.patch
scripts/ci-local.sh --hasta 1
patch -R -p1 < etapas/aviso-promovido-a-error.patch

# 5. Un error que sólo ve el APK: la compuerta completa
patch -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
scripts/ci-local.sh
patch -R -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
rm -f src/UICascaron.Shell/App.cs.orig

# Después de deshacer: tu copia contra una copia limpia del mismo commit
mkdir -p ~/verde
git -C ~/UICascaron archive e63fe48 Demo | tar -x -C ~/verde --strip-components=1
diff -rq ~/verde/src ~/compuerta/src -x bin -x obj
```

La línea `rm -f` borra una copia que deja `patch` en el tercer caso (punto 5). Las tres últimas exportan otra vez la demo, sin parches, a `~/verde`, y comparan su `src/` con el de tu copia, sin `bin/` ni `obj/`: si el código quedó igual, `diff -rq` no nombra ningún archivo. En `git -C`, poné la ruta de tu clon del paso 1. La corrida de la compuerta usó una copia por caso (punto 5); esta secuencia sobre una sola copia se corrió aparte, sólo con `git`, `patch` y `diff`, sin la compuerta entre parche y parche: antes del `rm -f`, `diff -rq` nombra `App.cs.orig`, y después no nombra nada (`SALIDA.md` §6, «Una sola copia»).

**2. El rojo de las unitarias.** El parche cambia una sola línea del validador de definiciones: un texto con el largo mínimo justo deja de ser válido (`Demo/etapas/M-validador-largo-minimo.patch` en `e63fe48`):

```diff
-            TipoDePregunta.Texto => valor is string texto && texto.Trim().Length >= (reglas.LargoMinimo ?? 0),
+            TipoDePregunta.Texto => valor is string texto && texto.Trim().Length > (reglas.LargoMinimo ?? 0),
```

El build pasa y el paso 2 se pone en rojo (`SALIDA.md`, §6, corrida 2; se quitan los seguimientos de pila y el mensaje del segundo caso, igual al del primero):

```text
=== 2. Core.Tests ===
  Con error Texto_respeta_el_largo_minimo_sin_contar_espacios("Ana",True) [14 ms]
  Mensaje de error:
     Assert.That(DefinicionValidator.EsValida(P("nombre"), valor), Is.EqualTo(valida))
  Expected: True
  But was:  False

  Con error Texto_respeta_el_largo_minimo_sin_contar_espacios("  Ana  ",True) [< 1 ms]
  Con error ValidarPaso_devuelve_un_error_por_pregunta_invalida_con_su_mensaje [3 ms]
  Mensaje de error:
     Assert.That(errores.Keys, Is.EquivalentTo(new[] { "edad", "medida" }))
  Expected: equivalent to < "edad", "medida" >
  But was:  < "nombre", "edad", "medida" >
  Extra (1): < "nombre" >

Con error! - Con error:     3, Superado:   191, Omitido:     0, Total:   194, Duración: 396 ms - UICascaron.Core.Tests.dll (net10.0)
```

Código de salida 1. La compuerta se corta en el paso 2: los pasos 3 y 4 no corren. Las tres pruebas que fallan son las que miran el largo mínimo: dos con «Ana», que tiene justo el mínimo, y una que recibe un error de más en `nombre`.

**3. El aviso que se vuelve error.** El parche agrega una variable que nunca se usa en `VersionSemantica.TryParse` (`Demo/etapas/aviso-promovido-a-error.patch`):

```diff
+        var sinUso = 0;   // CS0219: variable asignada y nunca usada (un aviso)
```

Con `CI=true`, el aviso es un error y el paso 1 no compila (`SALIDA.md`, §6, corrida 3; se quitan la restauración, la repetición del error, «ERROR al compilar.» y los tiempos):

```text
=== 1. Build sin el cascarón MAUI, avisos como error ===
/w/rojo-aviso/src/UICascaron.Core/Contracts/VersionSemantica.cs(47,13): error CS0219: La variable 'sinUso' está asignada pero su valor nunca se usa [/w/rojo-aviso/src/UICascaron.Core/UICascaron.Core.csproj]
    0 Advertencia(s)
    1 Errores
```

Código de salida 1, en 3 s. La ruta `/w/rojo-aviso/` es la de la copia de la corrida. Desde tu máquina, `contenedor.sh` monta la demo en `/work` (L43), y las rutas de los mensajes empiezan por `/work/`: así salieron en la corrida desde la máquina (`/work/src/UICascaron.Content/UICascaron.Content.csproj`, `SALIDA.md`, §8.2), donde el paso 1 se cortó antes por NU1903 y no llegó a CS0219. Según `etapas/README.md` (L14), sin `CI` el mismo cambio compila con un aviso; `ci-local.sh` fija siempre `CI=true`. Con `dotnet build UICascaron.Demo.SinMaui.slnf -c Release` directo, sin `CI`, se corrió en un clon de `main`: «warning CS0219», «Build succeeded», 1 aviso y 0 errores; con `CI=true`, el mismo build da «error CS0219» (`SALIDA.md` de EJ-N13.10, §7.2, casos 4a y 4b).

**4. El error que sólo ve el APK.** El parche asigna un texto a un `int` en `App.cs` del contenedor nativo (`Demo/etapas/error-de-compilacion-en-el-cascaron.patch`):

```diff
+        int errorDeCompilacion = "texto";   // CS0029: no se puede convertir string en int
```

Con la compuerta completa, los pasos 1 a 5 quedan en verde (194, 102 y 71 pruebas; el contenido se publica y se empaqueta) y el paso 6 se pone en rojo (`SALIDA.md`, §6, corrida 4; se quitan la restauración, la línea `UICascaron.Core ->`, el aviso sobre XAML, la repetición del error, «ERROR al compilar.» y los tiempos):

```text
=== 6. APK del cascarón (android-arm64) ===
/w/rojo-cascaron/src/UICascaron.Shell/App.cs(20,34): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int' [/w/rojo-cascaron/src/UICascaron.Shell/UICascaron.Shell.csproj::TargetFramework=net10.0-android]
    0 Advertencia(s)
    1 Errores
```

Código de salida 1. La corrida verde completa de [T-N13.7.1](#t-n13-7-1) (parte 4, punto 3) es la contraprueba: sin el parche, el paso 6 pasa; el rojo es del parche. Con `--hasta 4` este error no se ve.

**5. Deshacer** (`SALIDA.md`, §6, «Deshacer los parches»):

```text
$ patch -R -p1 < etapas/M-validador-largo-minimo.patch
patching file src/UICascaron.Core/Definiciones/DefinicionValidator.cs
$ patch -R -p1 < etapas/aviso-promovido-a-error.patch
patching file src/UICascaron.Core/Contracts/VersionSemantica.cs
$ patch -R -p1 < etapas/error-de-compilacion-en-el-cascaron.patch
patching file src/UICascaron.Shell/App.cs
Hunk #1 succeeded at 17 (offset 2 lines).
$ diff -rq verde/src rojo-cascaron/src -x bin -x obj
Sólo en rojo-cascaron/src/UICascaron.Shell: App.cs.orig
```

En la corrida, cada parche tuvo su copia, y por eso la comparación es entre `verde/` y `rojo-cascaron/`; con una sola copia, la tuya, es la del final del punto 1. Después de deshacer, `diff -rq` contra la copia verde no da diferencias en el código del validador ni en el del aviso. En el tercer parche, el encabezado `@@` ubica el bloque (el *hunk*: cada bloque `@@` de un parche) en la línea 15 de `App.cs` y `patch` lo encuentra en la 17: lo aplica igual, corrido dos líneas («offset 2 lines»), y deja `App.cs.orig`, una copia con el error. «Succeeded» quiere decir que lo aplicó: no es una falla. Al aplicar el parche, `patch` (GNU patch 2.8) dice lo mismo, «Hunk #1 succeeded at 17 (offset 2 lines)», y ya ahí deja `App.cs.orig`, con el archivo limpio; al deshacerlo, la reemplaza por la copia con el error (`SALIDA.md` §6, «Una sola copia»). `App.cs.orig` no se compila, porque no termina en `.cs`, pero queda en la carpeta: por eso la orden `rm -f` del punto 1.

**6. Si comparás con la guía del framework.** El ejercicio 3 de `DG` aplica `etapas/M-13-codigo-postal-cinco-digitos.patch` y espera 6 fallas de 211 (L316-L325). Ese parche no está en `e63fe48` ni en `v0.1.3`: `etapas/README.md` dice que `M-validador-largo-minimo.patch` «Reemplaza al parche M-13 sobre `LocalidadRules`» (L13). El rojo que vale es el de esta corrida, 3 de 194. La pregunta del mismo ejercicio sobre un parche «M-12» remite a `etapas/README.md`, que en `e63fe48` no lo nombra; la idea está en `T04` (L68-L70) y en el primer bloque de la parte 2.

**Resumen de las tres corridas** (`SALIDA.md`, §2):

| Parche | Orden | Paso en rojo | Lo que se ve | Salida |
| --- | --- | --- | --- | --- |
| `M-validador-largo-minimo.patch` | `ci-local.sh --hasta 4` | 2, `Core.Tests` | 3 de 194 con error | 1 |
| `aviso-promovido-a-error.patch` | `ci-local.sh --hasta 1` | 1, build | CS0219 | 1 |
| `error-de-compilacion-en-el-cascaron.patch` | `ci-local.sh` | 6, APK | CS0029; pasos 1 a 5 en verde | 1 |

#### 5. Preguntas guía

- ¿Qué parche rompe el contenedor nativo, y con qué orden de la compuerta lo ves?
  - *Pista:* la parte 4, punto 4, y la tabla del final de la parte 4.
- ¿Cómo se deshace un parche, y cómo comprobás que el código quedó igual que antes?
  - *Pista:* el segundo bloque de la parte 2, las últimas órdenes del punto 1 de la parte 4 y su punto 5.
- Escribiste una prueba nueva para una regla del formulario. ¿Qué cambio mínimo usarías para provocar su rojo, y cómo sabés que no es un cambio que «queda en verde»?
  - *Pista:* el primer bloque de la parte 2 (`T04` L68-L70 y L169) y el punto 2 de la parte 4.
- El PR de un compañero tiene los pasos 0 a 4 en verde y toca `App.cs`. ¿Qué le pedís antes de aprobarlo?
  - *Pista:* el tercer bloque de la parte 2.
- Seguiste el ejercicio 3 de la guía del framework y `patch` no encuentra el archivo. ¿Es un rojo tuyo?
  - *Pista:* el punto 6 de la parte 4 y el apartado de fallas de la parte 7.
- ¿Cuándo no aplica? Cuando la prueba falla sin que hayas puesto ningún parche: eso no es un rojo provocado, es un rojo que hay que entender, sea de tu código, sea intermitente o del framework.
  - *Pista:* el «Qué no es» del primer bloque de la parte 2 y el apartado de fallas de la parte 7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La suite anda: está en verde» | «La suite está en verde sin el parche y en rojo con él: 3 de 194, `rc=1`, en `e63fe48`, el 2026-12-09» |
| Un parche que cambia diez líneas en tres archivos | Un parche de una línea, que rompe sólo lo que la suite dice cuidar |
| Romper el código a mano y «acordarse» de arreglarlo | Un parche en `etapas/`, aplicado con `patch -p1` y deshecho con `patch -R -p1` |
| Dar por bueno el contenedor nativo con `--hasta 4` | Correr el paso 6 cuando el cambio toca el contenedor nativo |
| Un rojo informado de memoria | La línea del error o del resumen de `dotnet test`, copiada tal cual, con la orden y la fecha |

La primera, la segunda y la quinta filas siguen a `T04` (§6, «Una suite que nadie vio fallar» y «Las salidas registradas con SDK, workload e imagen»; L169); la tercera y la cuarta son criterio de esta guía, con la corrida de EJ-N13.10. `rc` es el código de salida de la orden (*return code*): 0 es verde; distinto de 0, rojo.

**Antipatrones.** Un parche que queda en verde y se toma como prueba de la protección (`T04` L68-L70); reintentar una prueba que falla a veces en lugar de mandarla a cuarentena; dejar el `.orig` en la carpeta; copiar las cifras del rojo de la guía del framework en lugar de las de tu corrida.

**Puntos clave.**
- Un rojo provocado es un cambio mínimo que debe hacer fallar una suite; demuestra que la suite mira lo que dice mirar.
- Los parches viven en `etapas/`: se aplican con `patch -p1` y se deshacen con `patch -R -p1`.
- Cada rojo aparece en un paso: el validador en el 2, el aviso en el 1, el contenedor nativo en el 6.
- Con `--hasta 4`, el error del contenedor nativo pasa en verde.
- Un rojo que no provocaste vos no se reintenta: se entiende, y si es del framework, se informa.

#### 7. Anexo

**El registro de un rojo provocado.** La plantilla es la del framework (`T04` §7, L162-L173, «criterio de esta guía» en el original), con las preguntas de cada campo como comentarios. Debajo, llena con el rojo de las unitarias de EJ-N13.10.

```markdown
## Rojo provocado: <nombre>
- Capa: <una de las ocho de P8>             <!-- ¿La prueba pertenece a fw-ok? -->
- Cambio: <parche o edición>                <!-- ¿Es el cambio mínimo que debe fallar? ¿No es un M-12? -->
- Comando: scripts/ci-local.sh --hasta 4    <!-- ¿Se puede repetir desde un clon limpio? -->
- Salida: <línea de dotnet test o build>     <!-- ¿Copiada tal cual, con fecha e imagen? -->
- Deshacer: patch -R -p1 < etapas/<parche>  <!-- ¿Quedó el árbol limpio después? -->
```

En la plantilla, «P8» es la decisión del framework que lista las ocho capas de pruebas (la tabla de `T04` §4.1, L116-L123) y «fw-ok» es el nombre que el framework le da al check que resume la compuerta (`00-Marco.md` en `e63fe48`, L80-L81); en este repositorio, ese check es el workflow `Compuerta`, con su job `compuerta` (`.github/workflows/compuerta.yml`, L7 y L22); «M-12» es el parche que queda en verde del primer bloque de la parte 2. Llena:

```markdown
## Rojo provocado: el largo mínimo de un texto
- Capa: unitarias del framework (Core.Tests)
- Cambio: etapas/M-validador-largo-minimo.patch (una línea: >= pasa a >)
- Comando: scripts/ci-local.sh --hasta 4
- Salida: Con error! - Con error: 3, Superado: 191, Omitido: 0, Total: 194 (rc=1; e63fe48; fc-demo-build:f327f6144f9b; 2026-12-09)
- Deshacer: patch -R -p1 < etapas/M-validador-largo-minimo.patch (diff -rq de src/ contra el verde: sin diferencias)
```

**Si encontrás una falla o tenés una duda.** Un rojo que no provocaste no siempre es de tu código. Puede ser del framework: una orden de su guía que ya no anda, una prueba que espera otra versión (como el recorrido del navegador en `e63fe48`, [T-N13.7.3](#t-n13-7-3)) o un parche que no está (parte 4, punto 6). UICascaron recibe las fallas y las dudas en su repositorio público, y todo lo que se escribe ahí lo puede leer cualquiera: no pongas datos del organismo ni de su proyecto, ni claves, tokens o direcciones de tu red.
- **Una falla** (algo no anda como dice la documentación): https://github.com/UICascaron-Framework/UICascaron/issues/new/choose, con la plantilla «Falla». Pide la versión de los paquetes o el commit del framework, los pasos para reproducirla, lo esperado, lo observado (con el mensaje o el registro) y dónde: teléfono o emulador, versión de Android y del WebView (`.github/ISSUE_TEMPLATE/falla.yml` en `v0.1.3`). Cuando se arregla, el issue se cierra con la versión que la resuelve.
- **Una duda:** https://github.com/UICascaron-Framework/UICascaron/discussions/categories/q-a. **Una idea o propuesta:** https://github.com/UICascaron-Framework/UICascaron/discussions/categories/ideas. Las novedades del framework salen en la categoría «Announcements», donde escribe sólo el equipo.
- **La documentación:** la wiki, https://github.com/UICascaron-Framework/UICascaron/wiki, con la página «Fallas y dudas», que explica lo mismo que este apartado.
- **El permiso para escribir.** El repositorio deja escribir sólo a sus colaboradores. Pasale tu usuario de GitHub a tu tutor; lo da de alta el responsable del framework. Sin ese alta podés leer todo, pero no abrir issues ni escribir en las discusiones (wiki, «Fallas y dudas», «Cómo se pide permiso para escribir»).

Una falla útil se escribe con la misma disciplina que un rojo provocado: la orden, la salida copiada tal cual, la revisión y la fecha.

**Lista de verificación.**
- [ ] Cada suite que agregué o toqué tiene su rojo provocado, visto con su orden.
- [ ] El parche es mínimo y se deshace con `patch -R -p1`; después, `diff -rq` contra una copia limpia no da diferencias y no quedan `.orig`.
- [ ] El rojo está registrado con la plantilla: capa, cambio, comando, salida y deshacer.
- [ ] Si toqué el contenedor nativo, corrí el paso 6.
- [ ] Un rojo que no provoqué está explicado: mío, intermitente o del framework, y en ese caso, informado.

**Fuentes.**
- `T04`: L51-L52, L59-L61, L68-L70, L116-L123, L162-L173 y §6. `DG`: L316-L339 y L493.
- UICascaron, commit `e63fe48`: `Demo/etapas/README.md` (L3-L9, L13-L14, L17-L18) y sus tres parches; `Conocimientos/Knowledge-App-Hibrida-OTA-Offline-First.md` (§9); `00-Marco.md` (L79-L81); `.github/workflows/compuerta.yml` (L7, L22). Etiqueta `v0.1.3` (`c7b7ff4`): `.github/ISSUE_TEMPLATE/falla.yml`.
- Las direcciones de issues, discusiones y wiki, y la página «Fallas y dudas» de la wiki, abiertas el 2026-12-09.
- EJ-N13.10: `Ejemplos/07-Movil/EJ-N13.10-Compuerta/SALIDA.md` (§2, §3, §5 y §6, corridas 2 a 4 y «Deshacer los parches»).

<a id="t-n13-7-3"></a>
### T-N13.7.3 Contenido sin teléfono

Marca PPS: opcional · Escenarios: E5, E4 · Ejemplos: EJ-N13.3 (ver [T-N13.3.4](#t-n13-3-4); E\*: 97 comprobaciones OK con `v0.1.3`, 108 con `v0.2.0`, 2026-12-18, y 219 con `v0.5.3`, 2026-12-19; 3 fallas del recorrido con `e63fe48`, 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir qué parte de la app se prueba en una computadora sin teléfono, qué contesta en lugar del teléfono, y qué queda para el emulador.

**Qué se necesita.** El contenido y su publicación ([T-N13.3.4](#t-n13-3-4)), el puente y el catálogo de capacidades ([U-N13.4](#u-n13-4)), y la idea de doble de prueba de la guía 2 ([T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2)).

La compuerta de [T-N13.7.1](#t-n13-7-1) prueba código .NET sin pantalla. Pero el contenido es una página web, y una página web se puede abrir en un navegador de computadora. UICascaron lo aprovecha: publica el contenido y lo recorre en Chromium sin ventana, con un puente simulado en lugar del contenedor nativo, pantalla por pantalla, con comprobaciones de sí o no y una captura de cada una. Así se prueban sin teléfono las pantallas, sus errores y cómo reaccionan cuando falta una capacidad o se corta la red. No se prueban el contenedor nativo, los permisos, el WebView del teléfono ni la actualización de verdad: eso queda para el emulador, a mano y con registro.

#### 2. Definición

**¿Qué parte de la app de captura se puede comprobar en una computadora, sin teléfono ni emulador?**

**Respuesta: el contenido, publicado y abierto en un navegador sin ventana, con un puente simulado en lugar del contenedor nativo.**

Resuelve probar las pantallas de negocio en cada cambio, en segundos y sin dispositivo. La guía del framework lo plantea como ejercicio: «El contenido corre en Chromium headless con el puente simulado» (`DG` L407); *headless* quiere decir sin ventana: el navegador corre y dibuja la página, pero nadie la ve, y un programa, Playwright, la recorre y saca las capturas ([T-N13.3.4](#t-n13-3-4)). En `v0.1.3` el recorrido es además una prueba de cada PR: el workflow `navegador.yml` corre `probar-en-navegador.sh` en los runners de GitHub, «con el PUENTE SIMULADO (sin cascarón ni teléfono)» (`.github/workflows/navegador.yml` en `v0.1.3`, L1 y L35-L36). En `e63fe48` ese workflow no existe: el recorrido se corría a mano. **Qué no es:** la prueba del teléfono. No prueba permisos ni red reales, y el propio ejercicio lo declara: no prueba «el cascarón real, el WebView de Android ni el transporte de `HybridWebView`» (`Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/README.md`, «Qué NO prueba»). Tampoco es la compuerta de [T-N13.7.1](#t-n13-7-1): aquella prueba el código .NET; esta, lo que se ve en pantalla.

**¿Qué le contesta al contenido, en la computadora, cuando le pide algo al teléfono?**

**Respuesta: un puente simulado, un archivo JavaScript que el servidor de la prueba entrega en lugar del transporte de `HybridWebView` y que contesta los pedidos como lo haría el contenedor nativo, en el estado que arma cada caso del recorrido.**

Resuelve probar cómo reacciona el contenido a lo que el teléfono tiene o no tiene, sin tener el teléfono. El recorrido levanta un servidor estático en `127.0.0.1` y responde `_framework/hybridwebview.js` con `Testing/puente-simulado.js` (`SALIDA.md` de EJ-N13.3, §3); el contenido no se entera de la diferencia y le habla por el mismo contrato ([U-N13.4](#u-n13-4)). Con eso arma casos que en un teléfono costaría provocar: un contenedor sin capacidades, uno que informa una versión del puente que el contenido no acepta, una red que se corta. Es un **doble de prueba** en el sentido de la guía 2: algo que se pone en lugar de un colaborador real para poder probar sin él ([T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2)). **Qué no es:** el contenedor nativo. Cada captura lo dice en su `.txt`: «puente SIMULADO (Testing/puente-simulado.js) … NO es el cascarón ni el teléfono» (`SALIDA.md` de EJ-N13.3, §2). Lo que el puente simulado contesta es lo que su autor escribió: si el contenedor nativo real contesta otra cosa, el recorrido no lo ve.

**¿Qué hay que probar en un teléfono o en un emulador, porque ninguna prueba en la computadora lo alcanza?**

**Respuesta: lo que necesita el contenedor nativo de verdad: los permisos, el WebView del teléfono, el transporte del puente, la red real y la actualización con su vuelta atrás; se prueba a mano, con registro, fuera del PR.**

Resuelve no dar por probado lo que no se probó. `T04` ordena las pruebas por nivel: la base son pruebas que «corren en milisegundos sin dispositivo», y «Lo que necesita un teléfono queda arriba, fuera del PR, como prueba manual con registro» (L87-L88). No va en el PR por una razón práctica: el runner «no tiene KVM ni `docker.sock`» (`T04` L78); KVM es la virtualización por hardware de Linux, y `docker.sock`, el acceso al motor Docker de la máquina. **Qué no es:** una compuerta. Por regla general, una prueba en el emulador no bloquea el PR: `T04` la ubica «al etiquetar» una versión (L92), y es un registro que alguien hace a mano: la versión, la orden, lo que se vio, la captura y el registro del teléfono. Hay una excepción: «¿Mi PR toca `global.json` o `Directory.Build.props`? Entonces exige una prueba en dispositivo «manual: con registro» antes de fusionar» (`T04` L148-L149). `T04` agrega que «el workflow avisa», pero en los workflows de `e63fe48` y de `v0.1.3` (`.github/workflows/`, buscando `global.json`, `Directory.Build.props` y «dispositivo») no aparece ese aviso: esa prueba la pide quien revisa. `T04` pregunta así por el registro: «¿Lo que pruebo a mano en el emulador quedó registrado (logcat, captura, comando)?» (§5, pregunta 5); *logcat* es el registro de Android. En esta guía, la prueba en el emulador de la actualización y su vuelta atrás es EJ-N13.7 ([T-N13.5.3](#t-n13-5-3)).

```mermaid
flowchart TB
    D["Emulador o teléfono<br/>a mano, con registro, al etiquetar<br/>permisos, WebView, transporte, actualización"]
    N["Contenido en Chromium sin ventana<br/>puente simulado<br/>pantallas, capacidades, red simulada"]
    G["Gate.Tests: contrato, definiciones,<br/>catálogo, contenido sin AOT"]
    U["Update.Tests: actualizador"]
    C["Core.Tests: dominio y reglas"]
    D --- N --- G --- U --- C
```

El diagrama está basado en el de `T04` §2.4 (L90-L96), con tres cambios: la caja de arriba suma lo que queda para el emulador (este bloque); la del navegador no lleva la cuenta de comprobaciones, que en `e63fe48` está vieja (parte 4, punto 3); y las de `Gate.Tests` y `Core.Tests` llevan los rótulos de la tabla de [T-N13.7.1](#t-n13-7-1), parte 2, en lugar de los de `T04` («contrato, definiciones, catálogo, contenido, semilla» y «dominio, reglas, red, sesión»).

**En los conocimientos de UICascaron.** El conocimiento de Blazor WebAssembly del framework describe el mismo medio: un servidor estático que responde `Testing/puente-simulado.js` en la ruta `_framework/hybridwebview.js`, las definiciones en `/sim/definiciones/` e `index.html` para las rutas que no son archivos (`KBWA` en `v0.5.3`, §8, L312-L317); las pruebas de componentes aisladas quedan fuera, NO VERIFICADO si conviene sumarlas (§11, L416-L417).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla del hallazgo se prueba sin teléfono: el registro sin red queda «pendiente», y sin una capacidad la pantalla lo explica en lugar de fallar | C2: la red sin conexión es simulada; la red real del camino se prueba en el emulador o en el teléfono |
| E4 | El recorrido corre en una computadora que sólo tiene Docker: la compilación y el navegador van en dos contenedores | — |
| E1, E2, E3, E6, E7 | No aplica: ni los tramos, ni el alta de un activo, ni QGIS, ni la revisión en la oficina, ni las tareas del equipo corren en el contenido de la demo; el formulario que el recorrido encola es la encuesta de la demo, no el alta de E2 | — |

#### 4. Ejemplos concretos

**EJ-N13.3 (ver [T-N13.3.4](#t-n13-3-4)).** Allí está entero: qué demuestra, sus órdenes, sus dos pasos y su resultado. Aquí se usa lo que importa para probar: qué casos arma el puente simulado, qué no prueba y por qué en `e63fe48` sale en rojo. Dónde: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/` (`README.md`, `SALIDA.md` y `capturas/`), corrido el 2026-12-09.

**1. La orden** (`README.md`). Con la 0.5.3, el recorrido da 219 comprobaciones OK y 0 fallas (`SALIDA.md` de EJ-N13.3, §14; con la 0.2.0 eran 108, §10); las salidas de la parte 2 son de la 0.1.3 y quedan como corrieron.

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git
cd UICascaron
git checkout -q v0.5.3
Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh
```

El guion sale con código 1 si alguna comprobación falla, y deja las capturas en `Demo/salida/contenido-navegador/capturas/`.

**2. Lo que contesta el puente simulado.** Tres casos del recorrido de `v0.1.3`, con sus comprobaciones (`SALIDA.md` de EJ-N13.3, §7, paso 2; líneas sueltas, en el orden en que salen) y su captura (`capturas/`, con su `.txt`):

```text
OK    Capacidades faltantes: el contenido no las llama
OK    Puente 2.0.0: el contenido dice que no es compatible
OK    Puente incompatible: NO avisa Listo (P2: rollback por marca)
OK    Red: la encuesta (Encolable) se registra sin red y dice que quedó pendiente
OK    Red: «Enviar ahora» (SoloEnLinea) deshabilitado sin red
OK    Red: outbox.sendNow sin red se rechaza con AccionBloqueada (-32005 Sin conexión)
```

| Captura | Qué arma el puente simulado | Qué se comprobó (su `.txt`) |
| --- | --- | --- |
| `07-capacidades-faltantes.png` | Un contenedor con el catálogo vacío | «sin llamadas a device.info ni network.status, sin indicador de red, motivo visible por capacidad» |
| `08-puente-incompatible.png` | Un contenedor que informa el puente 3.0.0 (con la 0.1.3, el 2.0.0) | «mensaje de incompatibilidad y bridge.ready NO llamado, para que el próximo arranque vuelva a previous» |
| `11-red-sin-conexion.png` | La red cortada | «aviso-red data-estado=sinRed con motivo, encuesta-pendiente, boton-enviar-ahora disabled y motivo-outbox.enviarAhora «Sin conexión»» |

En esas líneas, `previous` es la versión anterior que guarda el puntero del actualizador ([T-N13.5.3](#t-n13-5-3)), y «P2: rollback por marca» nombra la regla del framework que vuelve a `previous` cuando la versión activada no llama a `Listo` en dos cargas (`99-Anexos.md` en `e63fe48`, L51). El segundo caso enseña el límite. El recorrido comprueba que el contenido *no avisa* «Listo» con un puente incompatible; que el contenedor nativo, al no recibir ese aviso, vuelva a la versión anterior en el arranque siguiente ([T-N13.5.3](#t-n13-5-3)) no lo puede comprobar, porque en la computadora no hay contenedor nativo. Eso lo prueba EJ-N13.7 en el emulador y, con la 0.5.3, en un teléfono.

Las tres capturas son ahora de la 0.5.3, a 412 × 915: la cabecera va en un renglón, con el emblema, el nombre, el punto de la red y la cifra de lo pendiente, y la navegación va abajo, con Inicio, Formulario y Actas; en la 08, que no llega a activar el contenido, la cabecera trae sólo el emblema y el nombre. En la 07 la cabecera no trae el punto de la red, porque falta `network.status`, e Inicio explica cada capacidad que falta; en la 08, «Este contenido no es compatible con esta versión de la app.» y «El contenido espera el puente 2.3.0 y este es 3.0.0. (-32001)»; en la 11, el punto ámbar con «1», «Enviar ahora» deshabilitado con «Sin conexión» y la banda «Sin conexión».

**3. Un rojo que no es del contenido.** Sobre `e63fe48`, el mismo recorrido termina con código 1 (`SALIDA.md` de EJ-N13.3, §4):

```text
FALLA v1: Inicio muestra puente 1.2.0
FALLA sobre JSON-RPC 2.0 con v=1.2.0 e id
FALLA Login tradicional: sin desbloqueo activado no hay «Bloquear»
```

Las dos primeras son del recorrido: en esa revisión espera el puente 1.2.0, y el contrato ya está en 1.3.0. La tercera es una comprobación del ingreso con usuario y clave. En `v0.1.3` las tres pasan. Es el caso que nombra el apartado de fallas de [T-N13.7.2](#t-n13-7-2): un rojo que no provocaste y que no es de tu código. Y la guía del framework dice «76 de 76 comprobaciones» (`DG` L407), cuando el recorrido hace 87 en `e63fe48` y 97 en `v0.1.3`: vale la cuenta de tu corrida.

**4. Lo que queda para el emulador.** En esta guía, la actualización con vuelta atrás en un emulador Android 13 (API 33) con WebView 109 es EJ-N13.7: se presenta y se lee en [T-N13.5.3](#t-n13-5-3). La captura en el teléfono del caso, de punta a punta, con la API de la guía 1, es de [U-N13.8](#u-n13-8); en el teléfono, SIN VERIFICAR.

#### 5. Preguntas guía

- ¿Qué queda para el emulador, aunque el recorrido del navegador dé todo OK?
  - *Pista:* el tercer bloque de la parte 2 y el punto 2 de la parte 4 (el caso del puente 2.0.0).
- ¿Qué responde el puente simulado cuando el contenido pide una capacidad que el catálogo no tiene?
  - *Pista:* el segundo bloque de la parte 2 y la captura `07-capacidades-faltantes` de la parte 4.
- Tu cambio agrega a la pantalla del hallazgo un botón que necesita la cámara. ¿Qué parte probás en el navegador y qué parte en el emulador?
  - *Pista:* el primer y el tercer bloque de la parte 2; la cámara como capacidad, en [U-N13.4](#u-n13-4).
- El recorrido sobre `e63fe48` sale con código 1. ¿Qué mirás antes de tocar el contenido?
  - *Pista:* el punto 3 de la parte 4.
- ¿Qué tiene que tener el registro de una prueba hecha a mano en el emulador para que otra persona la repita?
  - *Pista:* el tercer bloque de la parte 2 (`T04` §5) y la plantilla de la parte 7.
- ¿Cuándo no aplica? Cuando el cambio es del contenedor nativo (un permiso, una capacidad nueva del catálogo): el navegador no lo ve, y se prueba con el paso 6 de la compuerta y en el emulador.
  - *Pista:* el «Qué no es» del primer bloque de la parte 2 y [T-N13.7.2](#t-n13-7-2), tercer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Probé la app en el navegador» | «Probé el contenido en el navegador con el puente simulado: 97 comprobaciones OK en `v0.1.3`, el 2026-12-09; el contenedor nativo no entró en la prueba» |
| Un caso de capacidad faltante probado a mano en un teléfono al que se le sacó el permiso | El mismo caso con el puente simulado, en cada PR, y el teléfono sólo para lo que el simulado no alcanza |
| «En el emulador anduvo» | La versión, la orden, lo que se vio, la captura y el logcat, en un registro |
| Arreglar el contenido porque el recorrido salió en rojo | Leer primero qué falló: si la comprobación espera otra versión del puente, la falla es del recorrido |

La primera y la última filas salen de la corrida de EJ-N13.3; la tercera, de `T04` §5; la segunda es criterio de esta guía.

**Antipatrones.** Tomar el verde del navegador como prueba del teléfono; poner el emulador como paso obligatorio del PR, en un runner sin KVM (`T04` L78); probar a mano en el emulador sin dejar registro; agregar al puente simulado una respuesta que el contenedor nativo real no da.

**Puntos clave.**
- El contenido es una página web: se prueba en Chromium sin ventana, con un puente simulado, sin teléfono.
- El puente simulado es un doble del contenedor nativo: arma los casos difíciles (sin capacidades, puente incompatible, sin red).
- No prueba permisos, el WebView del teléfono, el transporte ni la actualización real.
- Lo que necesita un teléfono se prueba a mano, con registro, fuera del PR.
- En `v0.1.3`, el recorrido corre en cada PR; en `e63fe48`, se corría a mano y sale en rojo por el recorrido, no por el contenido.

#### 7. Anexo

**El registro de una prueba en el emulador.** La guía no trae una plantilla con archivo para esto; los campos salen de la pregunta de `T04` §5 («logcat, captura, comando») y de lo que registra cada `.txt` de las capturas de EJ-N13.3 (qué muestra, cómo se obtuvo y qué se comprobó). Es criterio de esta guía.

```markdown
## Prueba en emulador: <qué se prueba>
- Versiones: <contenido, contenedor nativo y puente>      <!-- ¿Qué versión de cada parte estaba instalada? -->
- Dispositivo: <emulador o teléfono, API de Android, WebView> <!-- ¿Otra persona puede armar el mismo? -->
- Orden: <lo que se corrió para llegar al estado>        <!-- ¿Se puede repetir desde un clon limpio? -->
- Lo esperado: <en una frase>                            <!-- ¿Se escribió antes de correr? -->
- Lo observado: <la pantalla y la línea del registro>    <!-- ¿Copiado tal cual, sin claves ni direcciones de tu red? -->
- Captura y logcat: <archivos>                           <!-- ¿Cada captura dice qué muestra y de qué versión es? -->
- Qué no prueba: <lo que quedó afuera>                   <!-- ¿Lo que no se vio está nombrado? -->
- Fecha: <AAAA-MM-DD>
```

El campo «Lo esperado» va antes de correr: escrito después, se acomoda a lo que salió. El campo «Qué no prueba» cierra el registro igual que el `README.md` de EJ-N13.3 cierra el suyo.

**Lista de verificación.**
- [ ] El recorrido del navegador está en verde sobre la revisión que voy a publicar, con la cuenta de comprobaciones y la fecha.
- [ ] Sé qué casos de mi cambio arma el puente simulado y cuáles no.
- [ ] Lo que necesita el contenedor nativo está probado en el emulador o en el teléfono, con su registro.
- [ ] Un rojo del recorrido está leído antes de tocar el contenido.

**Fuentes.**
- `DG`: L401-L408. `T04`: L78, L87-L96, L148-L149 y §5.
- UICascaron, etiqueta `v0.1.3` (`c7b7ff4`): `.github/workflows/` (`navegador.yml`, L1 y L35-L36, y los demás, sin el aviso de `T04` L149) y `Demo/src/UICascaron.Content/Testing/probar-en-navegador.sh`; commit `e63fe48`: `.github/workflows/` (sólo `compuerta.yml`) y `99-Anexos.md` (L51).
- EJ-N13.3: `Ejemplos/07-Movil/EJ-N13.3-Contenido-Navegador/README.md` («Qué NO prueba»), `SALIDA.md` (§2 a §4 y §7) y `capturas/` (`07-capacidades-faltantes`, `08-puente-incompatible`, `11-red-sin-conexion`, con sus `.txt`).
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `KBWA` (§8, L312-L317; §11, L416-L417).

<a id="u-n13-8"></a>
## U-N13.8 Integración: un toque crea el hallazgo y la API de la guía 1 lo recibe

Marca PPS: opcional

**Qué es.** Las siete unidades anteriores armaron la app de captura por partes: el contenedor nativo, el contenido, el puente, la actualización firmada, la cola sin red y la compuerta. Esta unidad las junta en el caso: una persona de la cuadrilla, en el camino y sin señal, toca un botón y queda registrado un hallazgo ya clasificado; cuando vuelve la señal, el hallazgo llega una sola vez, con su autor, al servidor. Responde cuatro preguntas: cómo es la pantalla de un toque, cómo viaja un aviso a planeamiento, qué endpoint lo recibe y en nombre de quién, y qué pasa con una evidencia grande, como un video, cuando la señal se corta a mitad de camino. Lo que se corrió con la `v0.5.3` de UICascaron está dicho como corrido; lo que el framework todavía no ofrece queda A CONSTRUIR, con lo que hoy existe y su fuente.

**Para quién.** El practicante que construye la captura del escenario E5, «Relevamiento sin señal: un toque crea el hallazgo», y quien escribe la API que la recibe (E2, el alta desde la app). Los contextos que cambian algo son C2, en su rama «captura MAUI sin conexión», y C5, el estado de carga del dato, que suma «pendiente de subir». Los escenarios y los contextos están en el marco de referencia: [§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos). C1 es el método, tradicional (B) o con SDD (C): ver «La integración por método», más abajo.

**Qué deja.** Una pantalla de un toque que guarda el hallazgo sin señal, con deshacer, y el mismo hallazgo recibido una sola vez por un endpoint que toma el autor del token. Se comprueba con la prueba de concepto [PdC-8, captura sin conexión](../../Integracion/Pruebas-De-Concepto/PdC-8-Captura-Sin-Conexion/README.md), que esta unidad tiene como dueña (más abajo), y con dos puntos de la definición de terminado del Plan de Trabajo de la PPS: el 1, criterios demostrados ante un compañero (los de la historia o la spec, corridos con EJ-N13.12), y el 5, fecha y autor en toda escritura (EJ-N13.14: el registro lleva la hora de recepción y el autor del token).

**Qué hay que saber antes.**
- [U-N13.1](#u-n13-1) a [U-N13.7](#u-n13-7) (esta guía). Sobre todo [T-N13.6.2](#t-n13-6-2) (el outbox), [T-N13.6.3](#t-n13-6-3) (la clave de idempotencia), [T-N13.6.5](#t-n13-6-5) (el ingreso con cuenta) y [T-N13.3.4](#t-n13-3-4) (el contenido en el navegador).
- [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1) (guía 1, «La API como adaptador de entrada»), [U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) («Autorización por niveles») y [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) («Identidad en la trazabilidad»): el endpoint, quién puede escribir y el autor tomado de la identidad.
- [U-N9.5](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-5) (complemento de Mapas, «Mapa en el campo y proximidad»): el mapa del teléfono va en el contenido. La pantalla de un toque no usa mapa; las teselas sin señal están A CONSTRUIR ([T-N13.4.4](#t-n13-4-4)).
- Con el método B, la guía 3; con el método C, la guía 5 (ver «La integración por método»).
- Para correr los ejemplos en un contenedor Docker: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) y [U-N6.3](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-3) (complemento de Entorno).

**Temas.** [T-N13.8.1 Un toque](#t-n13-8-1) · [T-N13.8.2 La alerta](#t-n13-8-2) · [T-N13.8.3 La API como servidor](#t-n13-8-3) · [T-N13.8.4 Evidencias pesadas](#t-n13-8-4)

**Las versiones y las fuentes de este capítulo.** UICascaron se lee en la etiqueta `v0.5.3` (commit `48fd43b`) del repositorio público `UICascaron-Framework/UICascaron`, con el puente 2.3.0: el catálogo de capacidades trae cuatro, `device.info` 1.0.0, `network.status` 1.1.0, `auth.session` 2.1.0 y `camera.capture` 1.0.0 (`Demo/src/UICascaron.Core/Contracts/Puente/CatalogoDeCapacidades.cs`, L38, L42, L58 y L68-L70). La `0.6.0`, anunciada y sin etiqueta publicada, sumaría a la cámara la vista previa y varias fotos ([T-N13.4.4](#t-n13-4-4)): no se corrió con esta guía. Dos conocimientos del framework se citan en `v0.5.3`: `Conocimientos/Knowledge-MAUI.md` (el contenedor nativo) y `Conocimientos/Knowledge-Blazor-WebAssembly.md` (el contenido); su encabezado dice «demo y plantilla 0.1.6» (L10 de cada uno), así que se leen por su concepto. Los ejemplos corrieron el 2026-12-20 en contenedores Docker de 2 CPU y 4 GB: la plantilla y el contenido con la imagen de compilación del framework, `fc-demo-build:f327f6144f9b` (SDK 10.0.400); el recorrido en Chromium sin ventana con `mcr.microsoft.com/playwright:v1.62.1-noble` y `playwright-core` 1.62.1; el receptor con `mcr.microsoft.com/dotnet/sdk:10.0.403`. Los paquetes de la plantilla salieron de un feed local armado con `Demo/scripts/paquetes.sh`, sin token; desde GitHub Packages, SIN VERIFICAR. Ninguna corrida usó un teléfono: el salto del outbox del teléfono a la API queda SIN VERIFICAR.

**La integración por método (C1).** El código no cambia con el método; cambia de dónde salen los criterios y cómo se cierra el incremento.
- **Con B (guía 3).** La porción E5 es un incremento con sus historias: «como agente quiero registrar un bache sin señal», «sin señal queda pendiente», «al volver se envía una vez» (ILUSTRATIVOS). Cada historia lleva sus criterios ([T-N7.3.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-3) y [T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4)); el backlog y el incremento terminado, en [U-N7.5](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-5) ([T-N7.5.1](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-1) y [T-N7.5.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-5-3)). El plan de pruebas es la plantilla de la guía 2, `Plantilla-Plan-De-Pruebas.md`, con las filas de la app de [T-N13.7.1](#t-n13-7-1), parte 7, más una: «PdC-8».
- **Con C (guía 5).** Los mismos criterios van en la spec como restricciones: la acción del toque es encolable, el autor sale del token, la misma clave deja un registro ([U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2), [T-N8.2.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-2-2)). El plan y las tareas, con `Plantilla-Plan.md` y `Plantilla-Tasks.md`, en [U-N8.3](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-3) ([T-N8.3.1](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-1) y [T-N8.3.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-3-2)); la verificación de la spec contra la compuerta y contra PdC-8, en [U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4), con converge ([T-N8.4.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#t-n8-4-4)).

<a id="pdc-8"></a>
**[PdC-8, captura sin conexión](../../Integracion/Pruebas-De-Concepto/PdC-8-Captura-Sin-Conexion/README.md).** Es la prueba de concepto que tiene como dueña esta unidad (marco de referencia, [§6](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones): «La unidad dueña de PdC-8 es U-N13.8, en la guía 7, con EJ-N13.12 a EJ-N13.14»).
- **Qué valida.** Que un hallazgo tomado sin señal queda en el teléfono, sale cuando vuelve la señal y llega una sola vez al servidor, con el autor de la cuenta y no el que diga el cuerpo.
- **Qué la pasaría sin validar.** Una prueba que manda un hallazgo con red y mira que el servidor tenga un registro. Una app que envía directo, sin outbox, y una API que guarda dos veces el mismo envío la pasan igual. Por eso PdC-8 mira cuatro cosas: con la red cortada, «Sin subir: 1»; con la red de vuelta, «Sin subir: 0»; el mismo cuerpo, con la misma clave, dos veces, deja un registro (201 y después 200 «repetido»); el autor es el `sub` del token.
- **De qué se compone.** De EJ-N13.12 (las dos primeras, en el navegador con el puente simulado) y de EJ-N13.14 (las dos últimas, con el cuerpo que armó EJ-N13.12). Los dos corrieron el 2026-12-20 ([T-N13.8.1](#t-n13-8-1) y [T-N13.8.3](#t-n13-8-3), parte 4).
- **Dónde corre.** En su carpeta, [`Integracion/Pruebas-De-Concepto/PdC-8-Captura-Sin-Conexion/`](../../Integracion/Pruebas-De-Concepto/PdC-8-Captura-Sin-Conexion/README.md), con el `correr.sh` de EJ-N13.12, que hace las cuatro de una vez. Corrida del 2026-12-20: las cuatro pasan; 201 «nuevo» y 200 «repetido» con la misma `recibidoEl`, y `GET /envios` con un registro de `agente.norte` (su `SALIDA.md`, §2).
- **Lo que falta.** El tramo real, del outbox de un teléfono a la API: SIN VERIFICAR, porque el simulador vacía el outbox sin mandar nada y el cuerpo se mandó con `curl`.

**El ejemplo del capítulo, EJ-N13.15 (Ext, A CONSTRUIR).** El ejemplo integrador de UICascaron, una app completa de relevamiento construida con el framework, todavía no tiene código público. Cuando lo tenga, este capítulo lo cita con su revisión; hasta entonces, la integración se enseña con EJ-N13.11 a EJ-N13.14.

<a id="t-n13-8-1"></a>
### T-N13.8.1 Un toque

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.12 (AC: corrido con `v0.5.3` en el navegador, 2026-12-20); EJ-N13.11 (Ext: la app de la plantilla `v0.5.3`); EJ-N13.13 (lo usa, de [T-N13.4.4](#t-n13-4-4))

#### 1. Resumen ejecutivo

**Qué se aprende.** A armar la pantalla con la que la cuadrilla registra un hallazgo sin detenerse: un botón por clase, sin mapa ni formulario, con unos segundos para deshacer y la lista de lo hecho en el día.

**Qué se necesita.** El outbox ([T-N13.6.2](#t-n13-6-2)), el puente ([U-N13.4](#u-n13-4)) y el contenido en el navegador ([T-N13.3.4](#t-n13-3-4)). Para correr el ejemplo, Docker.

El temario lo pide así: «una sola pantalla, sin mapa ni formulario» y «Un toque crea el hallazgo ya clasificado, con su fecha, hora y ubicación». Esta sección construye esa pantalla sobre la app de la plantilla de UICascaron y dice qué parte de la frase se cumple con la `v0.5.3`: la clase, la fecha y la hora sí; la ubicación no, porque el framework todavía no la ofrece. Este tema es también el que remite la guía 1 desde [T-N4.8.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#t-n4-8-3).

#### 2. Definición

**¿Cómo se registra un hallazgo sin señal y sin detenerse?**

**Respuesta: con un toque que entrega al contenedor nativo una acción de la app declarada como encolable; el contenedor guarda el dato y su fila del outbox juntos, y la manda sola cuando vuelve la señal.**

Resuelve que la cuadrilla no tenga que esperar la red ni llenar un formulario. La pantalla no guarda nada por su cuenta: llama al puente con `acciones.ejecutar`, que «Ejecuta una acción que declaró la app» y, si es encolable ([T-N13.6.4](#t-n13-6-4)), «guarda el documento y su fila del outbox en la misma transacción» (`Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` en `v0.5.3`, L120-L123). La acción se declara del lado del contenedor nativo, con su clase: es «Las acciones del negocio que declara la app, con su clase y sus requisitos» (`Demo/src/UICascaron.Shell/Hosting/AccionesDeLaApp.cs` en `v0.5.3`, L6). El conocimiento del contenido fija qué le dice la pantalla a la persona en cada estado de red; para una acción encolable sin red: «Se guarda en el teléfono y se envía cuando vuelva la conexión» (`Knowledge-Blazor-WebAssembly.md` en `v0.5.3`, L199). **Qué no es:** el alta del panel de la guía 1 ([U-N4.3](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-3)), con sus campos y su validación en el servidor. Aquí no hay campos: la clase es el botón, y la fecha y la hora las pone la pantalla al tocar.

**¿Por qué el «deshacer» va antes de guardar, y no después?**

**Respuesta: porque una vez en el outbox no hay forma de sacarla desde el contenido; la ventana de deshacer vive en la pantalla, antes de llamar al puente.**

Resuelve el toque equivocado sin mandar al servidor un alta y después una baja. El puente de la `v0.5.3` tiene `outbox.status` y `outbox.sendNow`, pero ningún método para retirar una fila (`TablaDeMetodos.cs`, la lista de métodos, L66 y L114). En EJ-N13.12 la pantalla espera unos segundos con el aviso «se guarda en unos segundos» y el botón «Deshacer»; si nadie lo toca, recién entonces llama a `acciones.ejecutar`. **Qué no es:** una baja lógica ([T-N2.5.2](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2)): lo deshecho no existió nunca para el servidor.

**¿Y la ubicación, el tramo y el GPS que falla?**

**Respuesta: con la `v0.5.3` el hallazgo sale sin ubicación, y la pantalla lo dice; el tramo con un botón que se prende y se apaga, y el GPS que falla, quedan A CONSTRUIR.**

La ubicación no está en el catálogo de la `v0.5.3`, y el contenido no puede pedírsela al navegador: `navigator.geolocation` está «Prohibidas para el contenido: toda capacidad pasa por el puente, y la compuerta lo prueba» (`T02` en `v0.5.3`, L104). El conocimiento del contenedor nativo lo dice igual: «Audio, GPS y subida de archivos grandes. No están en el catálogo del puente de la demo» (`Knowledge-MAUI.md` en `v0.5.3`, L251). Qué pide la captura y qué capacidad haría falta está en [T-N13.4.4](#t-n13-4-4). Un problema que ocupa un tramo («un botón que se prende al empezar y se apaga al terminar») necesita la ubicación al empezar y al terminar: A CONSTRUIR. Del «GPS que falla» hoy queda sólo el caso «la capacidad no está»: cuando exista, irá en `optional` y la pantalla registrará sin ubicación, como hace la foto sin cámara en EJ-N13.13.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La pantalla de captura del caso: un toque, deshacer, la lista del día | C2: sin señal, la acción encolable queda en el outbox; C5: la fila dice «guardado en el teléfono» hasta que sube |
| E2 | Un alta desde la app, con la clase como valor de catálogo | — |
| E1, E3, E4, E6, E7 | No aplica: no registran desde el teléfono | — |

**En C1.** Con B, el criterio de la historia es «un toque guarda el hallazgo sin señal, y se puede deshacer durante unos segundos» (ILUSTRATIVO; [T-N7.3.4](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#t-n7-3-4), guía 3). Con C, la spec lo pone como restricción: la acción es `Encolable` y no hay método para retirarla ([U-N8.2](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-2), guía 5).

#### 4. Ejemplos concretos

**EJ-N13.11 (Ext).** La app de la plantilla de UICascaron `v0.5.3`, generada de cero: `dotnet new install UICascaron.Templates@0.5.3` y `dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo`. No tiene carpeta propia: su corrida está en la `SALIDA.md` de EJ-N13.12, §2 («Resultado, paso por paso»): la plantilla «instaló correctamente», la app «se creó correctamente», y el contenedor nativo, con la acción del toque declarada, compiló para `android-x64` con 0 advertencias y 0 errores (APK de 49.490.670 B). La plantilla no trae el puente simulado: se toma del clon del framework.

**EJ-N13.12 (AC).** Demuestra la pantalla de un toque sobre EJ-N13.11. Precondiciones: Docker, el clon de UICascaron en `v0.5.3` y la app de EJ-N13.11, una al lado de la otra. Datos (tres clases, una cuenta) ILUSTRATIVOS. Dónde: `Ejemplos/07-Movil/EJ-N13.12-Un-Toque/` (`README.md`, `src/`, `tests/`, `capturas/`, `SALIDA.md`).

**1. Lo que se suma a la app.** Dos archivos. `src/AccionesDeLaApp.cs` declara la acción en el contenedor nativo:

```csharp
new(AltaDeHallazgo, ClaseDeAccion.Encolable, [],
    "Un toque crea el hallazgo: sin red queda en el outbox y sale solo cuando vuelve.")
```

`src/Hallazgo.razor` es la pantalla (`@page "/hallazgo"`). Al tocar, espera la ventana de deshacer y después manda el dato (L91-L94 y L107-L110):

```csharp
try { await Task.Delay(VentanaMs, fila.Corte.Token); }
catch (TaskCanceledException) { return; }
...
var datos = new { clasificacion = fila.Clase, creadoEl = fila.CreadoEl, alertaPlaneamiento = fila.Alerta, ubicacion = (object?)null };
var r = await Puente.EjecutarAccionAsync("hallazgos.alta", "hallazgos", "h-" + Guid.NewGuid().ToString("N")[..12], datos);
```

La lista del día vive en la memoria de la pantalla: se pierde si el contenido se recarga. Leerla de los documentos que guarda el contenedor (`documents.list`) es una idea que esta guía no corrió: SIN VERIFICAR. La lista y los botones usan las clases del estilo por defecto de la plantilla (`fc-tarjeta` y `fc-boton`, en `src/Hallazgo.razor`), no el sistema de diseño V2 del panel de la guía 1 ([U-N4.9](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-4-Panel.md#u-n4-9)): llevarlo al contenido del teléfono es una decisión que esta guía no tomó.

**2. Las órdenes del lector** (`README.md`), desde la raíz de este repositorio:

```bash
git clone https://github.com/UICascaron-Framework/UICascaron.git ../UICascaron && git -C ../UICascaron checkout -q v0.5.3
mkdir -p ../lector && cd ../lector
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd -
Ejemplos/07-Movil/EJ-N13.12-Un-Toque/tests/correr.sh ../UICascaron ../lector/GuiaMovil
```

`dotnet new install` baja la plantilla de GitHub Packages, que pide un token también para paquetes públicos (`wiki/Instalar-los-paquetes.md` de UICascaron en `v0.5.3`, §1; la guía, [T-N13.1.2](#t-n13-1-2), parte 4). Ese camino queda SIN VERIFICAR: la corrida usó un feed local, armado con `Demo/scripts/paquetes.sh salida/feed` y pasado con `--add-source` (`SALIDA.md` de EJ-N13.12, §3 y §4).

`correr.sh` publica el contenido, recorre la pantalla en Chromium con el puente simulado, como enseña el conocimiento del contenido (`Knowledge-Blazor-WebAssembly.md` en `v0.5.3`, §8, L312-L317), y manda el cuerpo al receptor de EJ-N13.14. El simulador de la etiqueta trae sólo las acciones de su demo: `tests/recorrido.mjs` le suma `hallazgos.alta` como encolable, igual que la declara la app.

**3. Resultado** (`SALIDA.md`, §2 y §5). 10 comprobaciones, 0 fallas. Sin señal, la fila espera la ventana de deshacer y queda en el outbox («Sin subir: 1», captura `01-sin-senal-guardado.png`); el segundo toque, deshecho, no llega (`02-deshecho.png`); con señal, «Sin subir: 0» (`03-con-senal-subido.png`). El sobre llega sin `ubicacion`, y la comprobación lo pide así: «el sobre: hallazgos.alta, alertaPlaneamiento true, sin ubicacion». El contrato del puente omite las nulas (`Demo/src/UICascaron.Core/Contracts/JsonDelContrato.cs` en `v0.5.3`, L20, `JsonIgnoreCondition.WhenWritingNull`). Para el servidor, una ubicación que falta y una nula se leen igual: «sin dato». Una corrida anterior esperaba `ubicacion: null` y dio 1 falla, la del sobre: era de la comprobación, no de la app (§5).

**4. Qué no prueba.** El contenedor nativo real, el WebView de Android ni el salto del outbox del teléfono al servidor: el simulador vacía el outbox sin mandar nada (`README.md`, «Qué no prueba»).

#### 5. Preguntas guía

- ¿Por qué la pantalla no guarda el hallazgo en el `localStorage` del navegador si no hay red?
  - *Pista:* la primera pregunta de la parte 2 (`TablaDeMetodos.cs`, L120-L123).
- La persona tocó «Bache» por error hace diez segundos. ¿Se puede deshacer? ¿Y si pasaron dos?
  - *Pista:* la segunda pregunta de la parte 2 y la ventana `VentanaMs` de `Hallazgo.razor`.
- ¿Qué cambia en el código de la pantalla cuando el framework ofrezca la ubicación?
  - *Pista:* la tercera pregunta de la parte 2 y [T-N13.4.4](#t-n13-4-4).
- ¿Cuándo no aplica? Cuando la carga necesita varios campos, una validación del servidor o un mapa: eso es un formulario, no un toque.
  - *Pista:* «Qué no es», en la primera pregunta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un formulario con la clase en una lista desplegable | Un botón por clase; la fecha y la hora las pone la pantalla |
| «Deshacer» que manda una baja al servidor | La ventana de deshacer antes de encolar |
| La ubicación inventada o tomada de `navigator.geolocation` | El hallazgo sin ubicación, dicho en la pantalla, hasta que exista la capacidad |
| «Probado» por haberlo visto en el navegador | El recorrido con sus comprobaciones y lo que no prueba, dicho |

La tercera fila sale de `T02` en `v0.5.3`, L104; las demás son criterio de esta guía, con la corrida de EJ-N13.12.

**Antipatrones.** Llamar al servidor desde la pantalla «cuando hay red»; guardar en el contenido una copia propia de la cola; esconder la falla de la ubicación.

**Puntos clave.**
- Un toque es una acción de la app declarada `Encolable` y ejecutada con `acciones.ejecutar`.
- Deshacer va antes de encolar: después no hay cómo.
- Con la `v0.5.3` el hallazgo sale sin ubicación; el tramo y el GPS que falla, A CONSTRUIR.

#### 7. Anexo

**Lista de verificación.**
- [ ] La acción está declarada `Encolable` en el contenedor nativo.
- [ ] La pantalla no tiene campos: la clase es el botón.
- [ ] Deshacer cancela antes de llamar al puente.
- [ ] Sin red, «Sin subir» cuenta la fila; con red, vuelve a 0.
- [ ] La falta de ubicación está dicha.

**Fuentes.**
- UICascaron, etiqueta `v0.5.3` (`48fd43b`), https://github.com/UICascaron-Framework/UICascaron: `Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` (L66, L114, L120-L123), `Demo/src/UICascaron.Shell/Hosting/AccionesDeLaApp.cs` (L6), `Demo/src/UICascaron.Core/Contracts/JsonDelContrato.cs` (L20), `02-Cascaron-Puente-Y-Capacidades.md` (`T02`, L104), `Conocimientos/Knowledge-MAUI.md` (L251), `Conocimientos/Knowledge-Blazor-WebAssembly.md` (L199, L312-L317).
- EJ-N13.12: `Ejemplos/07-Movil/EJ-N13.12-Un-Toque/` (`README.md`; `SALIDA.md`, §2 y §5).
- Consultado el 2026-12-20.

<a id="t-n13-8-2"></a>
### T-N13.8.2 La alerta

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N13.12 (AC, ver [T-N13.8.1](#t-n13-8-1))

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir el hallazgo que no puede esperar al cierre del día, y a decir qué parte del aviso hace el teléfono y qué parte hace el servidor.

**Qué se necesita.** [T-N13.8.1](#t-n13-8-1) y el outbox ([T-N13.6.2](#t-n13-6-2)).

El temario lo pide así: el toque crea el hallazgo «y avisa a planeamiento en cuanto se sube». La frase tiene dos mitades. La primera, «avisa», es una marca que viaja con el dato. La segunda, «en cuanto se sube», dice cuándo: no antes. Sin señal nadie se entera, y la sección no lo promete.

#### 2. Definición

**¿Qué hallazgo no espera al cierre?**

**Respuesta: el que la persona marca al tocar; la marca es un campo del dato, y el aviso lo da el servidor al recibirlo.**

Resuelve que un problema grave, una señal caída en una curva, llegue a planeamiento con el primer envío y no en un informe del día. En EJ-N13.12 la marca es la casilla «Avisar a planeamiento en cuanto se suba»: el dato lleva `alertaPlaneamiento: true` y la fila de la lista dice «avisa a planeamiento · guardado en el teléfono» (`SALIDA.md`, §2, captura `01-sin-senal-guardado.png`). El cuerpo que llega al receptor la trae (`SALIDA.md`, §5: `datos` con `clasificacion`, `creadoEl` y `alertaPlaneamiento`). **Qué no es:** un aviso en tiempo real sin red. La fila con la marca viaja por el mismo outbox que las demás y sale cuando vuelve la señal.

**¿Por qué el teléfono no avisa por su cuenta, con un sonido o una vibración?**

**Respuesta: porque el aviso es para planeamiento, que no está en el camino, y porque la `v0.5.3` no tiene esas capacidades.**

El sonido y la vibración no están en el catálogo de la `v0.5.3` (ver [T-N13.4.4](#t-n13-4-4)): A CONSTRUIR. Y aunque estuvieran, avisarían a la cuadrilla, no a planeamiento. Quién se entera, y por qué medio (una lista en el panel, un correo), es del servidor. **Qué no es:** una notificación *push* al teléfono de otra persona; eso pide un servicio que esta guía no trata.

**¿Qué hace el servidor con la marca?**

**Respuesta: hoy, la guarda con el resto del dato; el aviso a planeamiento queda A CONSTRUIR en la API.**

El receptor de EJ-N13.14 guarda `datos` como llegan (su `SALIDA.md`, «Corrida con UICascaron 0.5.3»): no mira la marca ni avisa a nadie. En la API de la guía 1, el aviso es una regla de la capa de aplicación al recibir el alta (por ejemplo, listar en el panel los hallazgos con alerta sin atender): A CONSTRUIR, porque la API de la guía 1 no envía avisos; esta guía muestra el lado de la app y el contrato, y el aviso iría en la capa de aplicación de la guía 1, en el caso de uso del alta ([T-N1.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-1)). Si una fila con alerta tiene que salir antes que las demás del outbox es una decisión que esta guía no corrió.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | La marca de alerta en el hallazgo, y quién la atiende | C2: sin señal la marca espera en el outbox; C5: «pendiente de subir» vale también para la alerta |
| E1, E2, E3, E4, E6, E7 | No aplica | — |

**En C1.** Con B, el criterio es «un hallazgo marcado aparece para planeamiento en cuanto llega al servidor» (ILUSTRATIVO), y su prueba es del lado de la API. Con C, la spec separa las dos mitades: la marca como restricción del dato y el aviso como requisito del servidor.

#### 4. Ejemplos concretos

**EJ-N13.12 (AC, ver [T-N13.8.1](#t-n13-8-1)).** De este ejemplo, esta sección usa la casilla «Avisar a planeamiento» y el cuerpo que arma: la comprobación «el sobre: hallazgos.alta, alertaPlaneamiento true» y la captura `01-sin-senal-guardado.png` (`SALIDA.md`, §2 y §5). El aviso del lado del servidor no tiene ejemplo: A CONSTRUIR.

#### 5. Preguntas guía

- La cuadrilla marca una alerta a las 9:00, sin señal, y la señal vuelve a las 13:00. ¿A qué hora se entera planeamiento?
  - *Pista:* «Qué no es», en la primera pregunta de la parte 2.
- ¿Por qué la marca va en el dato y no en una acción aparte?
  - *Pista:* la primera pregunta: viaja con la misma clave y llega una sola vez.
- ¿Cuándo no aplica? Cuando el hallazgo puede esperar al cierre: sin marca, la fila es una más.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Avisa a planeamiento» prometido aunque no haya señal | «Avisa en cuanto se sube», dicho en la pantalla |
| La alerta como una segunda acción que puede llegar sin el hallazgo | La marca como campo del mismo dato |
| El teléfono «notifica» con un sonido que no existe en el catálogo | El aviso, del servidor; el sonido, A CONSTRUIR |

Criterio de esta guía, con la corrida de EJ-N13.12.

**Antipatrones.** Mandar la alerta como una acción aparte del hallazgo; prometer en la pantalla un aviso que, sin señal, todavía no salió; hacer sonar en el teléfono algo que el catálogo no ofrece.

**Puntos clave.**
- La alerta es una marca del dato; el aviso lo da el servidor al recibir.
- Sin señal, la alerta espera como cualquier fila.
- El aviso en la API, A CONSTRUIR.

#### 7. Anexo

**Lista de verificación.**
- [ ] La marca viaja en el cuerpo (mirado en el cuerpo, no en la pantalla).
- [ ] La pantalla dice «en cuanto se suba».
- [ ] La API tiene dicho quién atiende la marca, o está A CONSTRUIR.

**Fuentes.** EJ-N13.12 (`SALIDA.md`, §2 y §5); EJ-N13.14 (`SALIDA.md`, «Corrida con UICascaron 0.5.3»). Consultado el 2026-12-20.

<a id="t-n13-8-3"></a>
### T-N13.8.3 La API como servidor

Marca PPS: opcional · Escenarios: E5, E2 · Ejemplos: EJ-N13.14 (AC: corrido con el cuerpo de EJ-N13.12, 2026-12-20)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué endpoint recibe la fila del outbox, cómo no la guarda dos veces y de dónde sale el autor.

**Qué se necesita.** [T-N13.6.3](#t-n13-6-3) (la clave), [T-N13.6.5](#t-n13-6-5) (el ingreso con cuenta), y de la guía 1, [U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1), [U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4) y [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6).

El contenedor nativo no conoce la API de la guía 1: manda cada fila a un receptor cuya dirección toma al compilar. Esta sección muestra las rutas que llama, el endpoint de EJ-N13.14 que las atiende, y la decisión que [T-N13.6.3](#t-n13-6-3) dejó para esta unidad: la app que manda a esta API ingresa con cuenta, porque sin cuenta no hay autor. Es PROPUESTA de esta guía: UICascaron no compromete qué servidor usa cada app.

#### 2. Definición

**¿Qué endpoint recibe el hallazgo?**

**Respuesta: `POST {receptor}/acciones/{accion}`, con la clave de idempotencia de la fila; para el toque, `POST /acciones/hallazgos.alta`.**

El cliente del contenedor nativo arma la ruta desde la fila: «Prefijo de las filas que son acciones de la app: «accion:actas.alta» va a POST acciones/actas.alta» (`Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` en `v0.5.3`, L30). EJ-N13.14 atiende esa ruta (`src/EJ-N13.14.Hallazgos.Receptor/Program.cs`, L44-L49) y rechaza con 400 un cuerpo cuya acción no coincide con la ruta. La misma clave dos veces deja un registro: lo garantiza el índice único sobre la clave, no una búsqueda previa ([T-N13.6.3](#t-n13-6-3)). **Qué no es:** el endpoint del alta del panel de la guía 1. Recibe un sobre del outbox, con su clave, y responde 201 la primera vez y 200 «repetido» las siguientes.

**¿Quién es el autor?**

**Respuesta: el `sub` del token que validó la autenticación; nunca un campo del cuerpo.**

Es la regla de [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6) con el token del teléfono en lugar de la cookie del panel: «El autor de un envío: el «sub» del token que validó la autenticación. Quien llama no lo puede escribir» (`Identidad/AutorDelToken.cs`, L6). El contenedor nativo pone el token si hay cuenta: «Con sesión OIDC, el pedido lleva «Authorization: Bearer»», y «Un 401 NO es un rechazo de la fila» sino un «reintentar» (`ClienteDelReceptor.cs` en `v0.5.3`, L18-L19). Por eso una app sin cuenta, contra un receptor que exige token, deja la fila pendiente sin fin ([T-N13.6.3](#t-n13-6-3), parte 4, «Un límite: este receptor pide cuenta»). **La decisión de esta unidad:** la app que manda a la API de la guía 1 ingresa con cuenta ([T-N13.6.5](#t-n13-6-5)); sin cuenta no hay autor, y sin autor no se escribe. Quién puede dar de alta un hallazgo es un nivel de la cuenta ([U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4)): en la API de la guía 1, una cuenta de consulta no escribe. EJ-N13.14 no tiene niveles: pide sólo un token válido.

**¿Dónde va en la API de la guía 1, y qué pasa con las fotos?**

**Respuesta: como un adaptador de entrada más, con su tabla y su índice único; las fotos van por una ruta aparte, que EJ-N13.14 tiene con el contrato de UICascaron.**

EJ-N13.14 es un receptor aparte, con su base SQLite. Llevarlo a la API Clean de la guía 1 es poner las rutas en su proyecto web ([U-N3.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-1)), el alta en la capa de aplicación, con la fecha y el autor ([T-N2.5.1](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-1)), y el índice único en su base. Queda A CONSTRUIR porque EJ-N13.14 prueba el contrato con un receptor aparte, sin tocar la API; dentro de la guía 1 iría en esos tres lugares. Las fotos no viajan con la acción del toque: van en `envio.fotos` de un formulario (`encuestas.enqueueRespuesta`, `TablaDeMetodos.cs` en `v0.5.3`, L61-L62) y salen después de la respuesta, una por una, con `PUT {receptor}/respuestas/{clave}/fotos/{id}` (`ClienteDelReceptor.cs`, L21-L23). El receptor de prueba de UICascaron tiene esa ruta, con un tope de 10 MB por foto (`Demo/tools/UICascaron.Receptor/RecepcionDeFotos.cs`, L15-L21; `FotosRecibidas.cs`, L24). EJ-N13.14 la suma con ese contrato (`src/EJ-N13.14.Hallazgos.Receptor/Fotos/RecepcionDeFotos.cs`), y corrió el 2026-12-20: 14 pruebas de 14; la foto, 201 «recibida» y otra vez 200 «repetida»; 415 con `image/png`; 413 «la foto pasa de 10 MB»; 422 «el cuerpo no es un JPEG entero» ([su `SALIDA.md`, «La ruta de fotos»](../../Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/SALIDA.md#la-ruta-de-fotos)). No revisa lo que sí el de UICascaron: que la respuesta haya llegado antes (404 y 422) y que la foto venga sin ubicación (422). El envío de la foto desde la app, contra este receptor, sigue SIN VERIFICAR.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | El servidor que recibe la captura, sin duplicar y con autor | C5: «pendiente de subir» termina con el 201 o el 200 |
| E2 | El alta desde la app entra por la API, con los niveles de la guía 1 | — |
| E4 | El receptor y sus pruebas corren en un contenedor Docker, sin teléfono | — |
| E1, E3, E6, E7 | No aplica | — |

**En C1.** Con B, «al volver se envía una vez» (ILUSTRATIVO) se prueba en la API con dos envíos iguales. Con C, la spec declara las tres restricciones (ruta, clave, autor del token) y la verificación las contrasta con las pruebas del receptor ([U-N8.4](../05-Desarrollo-Con-SDD/Desarrollo-Con-SDD.md#u-n8-4)).

#### 4. Ejemplos concretos

**EJ-N13.14 (AC, ver [T-N13.6.3](#t-n13-6-3)).** De este ejemplo, esta sección usa la corrida con el cuerpo que armó EJ-N13.12 al tocar «Bache» sin señal. Precondiciones: Docker; el SDK, la imagen y los paquetes de su `README.md`. Resultado esperado: 14 pruebas en verde (la salida de abajo es de la corrida de las 13:10, anterior a la ruta de fotos de [T-N13.8.4](#t-n13-8-4), y por eso dice 10); el cuerpo, mandado dos veces con su clave y el token de `agente.norte` (cuenta ILUSTRATIVA, emitida con `dotnet user-jwts`), da 201 y 200 «repetido» con la misma hora de recepción, y `GET /envios` lista un registro. Dónde: `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (`SALIDA.md`, «Corrida con UICascaron 0.5.3»).

Las órdenes son las de su `README.md` (`dotnet test`, `dotnet user-jwts create`, `dotnet run --launch-profile http` y `curl`), con `-d @cuerpo.json` en lugar del pedido de ejemplo. La salida:

```text
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 2 s - Hallazgos.Receptor.Tests.dll (net10.0)
##### POST /acciones/hallazgos.alta (primera), cuerpo de EJ-N13.12
HTTP/1.1 201 Created
{"clave":"555aed3f-477c-484b-be57-ba006dc5299d","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:11:13.3429982+00:00","estado":"nuevo"}
##### POST /acciones/hallazgos.alta (segunda), cuerpo de EJ-N13.12
HTTP/1.1 200 OK
{"clave":"555aed3f-477c-484b-be57-ba006dc5299d","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:11:13.3429982+00:00","estado":"repetido"}
```

Entre la `v0.5.0` y la `v0.5.3` no cambian ni el receptor del framework ni el cliente que envía (`SALIDA.md`, «Corrida con UICascaron 0.5.3», «Qué se comparó»). **Qué no prueba:** que el contenedor nativo de un teléfono mande esa fila a este receptor. SIN VERIFICAR.

#### 5. Preguntas guía

- El cuerpo trae `"autor": "otra.persona"`. ¿Quién queda como autor?
  - *Pista:* la segunda pregunta de la parte 2 (`AutorDelToken.cs`, L6).
- La app de la plantilla manda sin cuenta. ¿Qué ve la cuadrilla, y qué ve el servidor?
  - *Pista:* `ClienteDelReceptor.cs`, L18-L19, y [T-N13.6.3](#t-n13-6-3), parte 4.
- ¿Por qué el segundo envío responde 200 y no 409?
  - *Pista:* [T-N13.6.3](#t-n13-6-3): para el cliente, «ya lo tengo» es éxito.
- ¿Cuándo no aplica? Cuando lo que manda el teléfono es una consulta, no una escritura: no pasa por el outbox.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El autor tomado del cuerpo «porque la app es nuestra» | El `sub` del token; sin token, 401 |
| Buscar la clave antes de insertar | El índice único sobre la clave, y 200 «repetido» |
| La app sin cuenta contra una API que exige token | Ingreso con cuenta, decidido y dicho |
| «Integrado» sin haber mandado un cuerpo real de la app | El cuerpo que armó el contenido, con su clave |

La primera fila sale de [U-N3.6](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-6); las demás son criterio de esta guía, con la corrida de EJ-N13.14.

**Antipatrones.** Tomar el autor del cuerpo; buscar la clave antes de insertar en lugar del índice único; dar por integrada la app sin haber mandado un cuerpo real.

**Puntos clave.**
- La ruta es `POST /acciones/{accion}`, con la clave de la fila.
- El autor es el `sub` del token; la app ingresa con cuenta.
- Con la API de la guía 1, A CONSTRUIR; las fotos van por `PUT /respuestas/{clave}/fotos/{id}`, hasta 10 MB.

#### 7. Anexo

**El contrato del receptor, para revisar el de la API.** Cada punto, con la pregunta que lo completa y lo que respondió EJ-N13.14 en su corrida del 2026-12-20:

| Punto | Pregunta | En EJ-N13.14 |
| --- | --- | --- |
| Ruta | ¿Atiende `POST /acciones/{accion}` y rechaza una acción que no coincide con la ruta? | Sí: 400 «la acción del cuerpo no coincide con la ruta» (`Program.cs`, L44-L49) |
| Clave | ¿Qué índice único impide el segundo registro, y qué devuelve el segundo envío? | El de `Clave` (`Envios/EnviosDbContext.cs`, L29); el segundo da 200 «repetido» con la misma `recibidoEl` ([«Corrida con UICascaron 0.5.3»](../../Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/SALIDA.md#corrida-con-uicascaron-053)) |
| Autor | ¿De qué claim sale, y qué pasa sin token? | Del `sub` (`Identidad/AutorDelToken.cs`, L6-L14); sin token, 401 y no escribe; sin `sub`, 500 y no escribe ([su `SALIDA.md`](../../Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/SALIDA.md), «Segunda corrida») |
| Nivel | ¿Qué nivel de cuenta puede dar de alta un hallazgo? ([U-N3.4](../01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md#u-n3-4)) | No lo mira: alcanza un token válido (`RequireAuthorization()`, `Program.cs`, L41). En la API, lo fija U-N3.4 |
| Fotos | ¿Tiene `PUT /respuestas/{clave}/fotos/{id}`, con qué tope? | Sí, hasta 10 MB: 201, 200 «repetida», 415, 413 y 422 ([«La ruta de fotos»](../../Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/SALIDA.md#la-ruta-de-fotos)) |
| Alerta | ¿Quién atiende `alertaPlaneamiento`? ([T-N13.8.2](#t-n13-8-2)) | Nadie: la guarda con `datos`. El aviso va en la API de la guía 1 (A CONSTRUIR, T-N13.8.2) |

**Fuentes.**
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` (L18-L19, L21-L23, L30), `Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` (L61-L62), `Demo/tools/UICascaron.Receptor/RecepcionDeFotos.cs` (L15-L21), `Demo/tools/UICascaron.Receptor/FotosRecibidas.cs` (L24).
- EJ-N13.14: `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (`src/EJ-N13.14.Hallazgos.Receptor/Program.cs`, L41-L49; `Fotos/RecepcionDeFotos.cs`; `SALIDA.md`, «La ruta de fotos»; `Identidad/AutorDelToken.cs`, L6-L14; `SALIDA.md`, «Corrida con UICascaron 0.5.3»).
- Consultado el 2026-12-20.

<a id="t-n13-8-4"></a>
### T-N13.8.4 Evidencias pesadas

Marca PPS: opcional · Escenarios: E5 · Ejemplos: EJ-N4.18 (lo usa: la demo tus que cita, corrida el 2026-12-20)

#### 1. Resumen ejecutivo

**Qué se aprende.** Por qué una evidencia grande, como un video, no puede subirse entera de un solo envío cuando la señal se corta, y qué hace una subida reanudable.

**Qué se necesita.** El outbox ([T-N13.6.2](#t-n13-6-2)) y la cámara ([T-N13.4.4](#t-n13-4-4)).

El caso pide una observación con varias fotos, un video panorámico y notas de voz. Con la `v0.5.3` sólo existe la foto, y viaja entera. Esta sección muestra qué hace hoy el outbox con una foto, qué haría falta para un video y cómo se ve una subida reanudable funcionando, con la demo tus que la guía 1 ya cita para EJ-N4.18.

#### 2. Definición

**¿Cómo sube un video con señal intermitente?**

**Respuesta: por partes, con un servidor que recuerda cuántos bytes recibió; el cliente le pregunta y sigue desde ahí, en lugar de empezar de nuevo.**

Es lo que define el protocolo tus: «The core protocol describes how to resume an interrupted upload»; el encabezado `Upload-Offset` «indicates a byte offset within a resource», y «A HEAD request is used to determine the offset at which the upload should be continued» (tus, *Resumable upload protocol* 1.0.0). Resuelve que un corte a los 4 MB de un video de 60 MB no obligue a mandar otra vez los 4 MB. **Qué no es:** un reintento. Reintentar es volver a mandar todo; reanudar es seguir desde el último byte que el servidor confirma.

**¿Qué hace hoy el outbox de UICascaron con una foto?**

**Respuesta: la manda entera, en un solo `PUT`, después de la respuesta; si se corta, la vuelve a mandar entera. Es parcial: hay reintento, no reanudación.**

El cliente arma un solo `PUT` con la foto completa: `Content = new ByteArrayContent(jpeg)` (`Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` en `v0.5.3`, L65-L69). El receptor del framework acepta hasta 10 MB por foto (`Demo/tools/UICascaron.Receptor/FotosRecibidas.cs`, L24: `LimiteDeBytes = 10 * 1024 * 1024`). Desde el contenido se ve cuántas filas esperan (`outbox.status`) y se puede pedir una pasada ya (`outbox.sendNow`) (`TablaDeMetodos.cs` en `v0.5.3`, L66 y L114); no se ve cuánto de una foto llegó, porque no hay offset. Para una foto de 1600 px reescalada esto alcanza; para un video, no. El conocimiento del contenedor nativo lo deja dicho: «Audio, GPS y subida de archivos grandes. No están en el catálogo del puente de la demo» (`Knowledge-MAUI.md` en `v0.5.3`, L251). La cola reanudable dentro del contenedor nativo y la captura de video quedan A CONSTRUIR; según lo que UICascaron anunció, la `0.6.0` no suma ninguna de las dos (SIN VERIFICAR: no se corrió).

**¿Qué muestra la demo tus, y qué no?**

**Respuesta: el protocolo del lado del servidor y de un cliente de consola, con un corte a mitad de un trozo; no muestra la app.**

La demo de subida reanudable del repositorio público `hdcm-dev/Lab-Documentos`, revisión `19fa5b9`, en `Guides/Media-File/Tus-Service/Demos/`, es la que usa la página de EJ-N4.18 de la guía 1. Su guion de prueba, `scripts/probar.sh`, corta un envío a mitad de un trozo y lo retoma (L65-L89), y después corta y retoma un cliente .NET (L116 en adelante). **Qué no es:** el cliente del teléfono. Llevar ese protocolo al outbox del contenedor nativo es trabajo del framework.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E5 | Qué evidencia puede viajar hoy (la foto) y qué no (video, audio) | C2: con señal intermitente, una foto cortada vuelve a salir entera; C5: «pendiente de subir» incluye las fotos |
| E1, E2, E3, E4, E6, E7 | No aplica: no suben evidencia desde el teléfono | — |

**En C1.** Con B, el criterio «un video cortado a mitad se retoma sin empezar de nuevo» (ILUSTRATIVO) queda fuera del incremento hasta que el framework lo ofrezca. Con C, la spec lo declara como restricción no cumplida, con su dueño, y la verificación lo marca pendiente.

#### 4. Ejemplos concretos

**EJ-N4.18 (lo usa).** Su ejemplo en la guía 1 es la página Blazor que usa un módulo JS (`Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/`); aquí se usa la demo tus de la que sale esa página. Precondiciones: Docker y `git`. Datos generados por el guion. Resultado esperado: `== FALLAS: 0`.

**1. Las órdenes del lector** (las del `SALIDA.md` de EJ-N4.18, §6: el guion llama a `dotnet`, así que corre dentro de la imagen del SDK).

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git && git -C Lab-Documentos checkout -q 19fa5b9
cd Lab-Documentos/Guides/Media-File/Tus-Service/Demos
docker run --rm -v "$PWD":/demo -w /demo --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.404 bash scripts/probar.sh
```

**2. Resultado**, corrida del 2026-12-20, con tusdotnet 2.12.0 ([`SALIDA.md` de EJ-N4.18, §6, «La demo tus: corte a mitad de un trozo»](../../Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/SALIDA.md#6-la-demo-tus-corte-a-mitad-de-un-trozo), con el SDK 10.0.403 en lugar del 10.0.404 que pide la demo, declarado ahí): 36 comprobaciones en verde, 0 fallas. Lo que sirve a este tema:

```text
== corte a mitad de un trozo
OK    POST de 6000000 bytes (/archivos/50845eb234e249cbad92f56c45a59461)
      curl cortó el PATCH con código de salida 28 (28 = tiempo agotado)
      offset después del corte: 1245184
OK    el corte deja un offset intermedio que no es múltiplo de 1048576 (1245184)
OK    PATCH con el resto desde el offset 1245184 (204)
OK    la descarga tras el corte tiene la misma huella sha256 (9b3cead0f1673c8d819f17d202f58967e4b740a0c76d272ec0f61c2ede35610e)
== cliente .NET con corte y retoma
corte simulado después de 2 trozos
HEAD después del corte: Upload-Offset=2097152 de 6754388
HEAD al terminar: Upload-Offset=6754388
RESULTADO: OK, mismo contenido
== FALLAS: 0
```

**3. Diferencias con la demo.** La demo pide la imagen `mcr.microsoft.com/dotnet/sdk:10.0.404`; la corrida usó la `10.0.403`, y compiló sin advertencias ni errores.

**4. El contraste.** El corte dejó 1.245.184 bytes en el servidor y el segundo envío mandó sólo el resto. Con el outbox de la `v0.5.3`, la misma foto cortada vuelve a salir desde el byte 0. Con una foto de hasta 10 MB eso se tolera; con un video, no.

#### 5. Preguntas guía

- Un video de 60 MB se corta a los 40 MB. ¿Cuánto manda el segundo intento con tus, y cuánto con el outbox de la `v0.5.3`?
  - *Pista:* la segunda pregunta de la parte 2 y el punto 4 de la parte 4.
- ¿Por qué el offset del corte no es múltiplo de 1 MiB, y por qué importa?
  - *Pista:* el guion lo comprueba: el servidor guarda lo que llegó, no trozos enteros.
- ¿Cuándo no aplica? Con evidencias chicas, como la foto reescalada: el reintento entero alcanza.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El outbox reintenta, así que el video llega» | Reintenta entero; reanudar pide offset |
| La demo tus mostrada como «la app ya sube videos» | La demo muestra el protocolo; el teléfono, A CONSTRUIR |
| Un tope de tamaño sin decir | 10 MB por foto en el receptor del framework, dicho |

La primera fila sale de `ClienteDelReceptor.cs`, L65-L69, y del protocolo tus; las demás son criterio de esta guía.

**Antipatrones.** Confiar en el reintento del outbox para un video; mostrar la demo tus como si fuera la app; aceptar archivos sin un tope de tamaño dicho.

**Puntos clave.**
- Reanudar es seguir desde el offset que confirma el servidor; reintentar es mandar todo.
- La `v0.5.3` manda la foto entera: parcial.
- La cola reanudable y el video, A CONSTRUIR.

#### 7. Anexo

**Lista de verificación.**
- [ ] Sé el tamaño máximo de cada evidencia y quién lo pone.
- [ ] Lo que no es reanudable está dicho.
- [ ] Corrí `probar.sh` y vi el offset intermedio.

**Fuentes.**
- tus, *Resumable upload protocol* 1.0.0, https://tus.io/protocols/resumable-upload.
- UICascaron, etiqueta `v0.5.3` (`48fd43b`): `Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs` (L65-L69), `Demo/tools/UICascaron.Receptor/FotosRecibidas.cs` (L24), `Demo/src/UICascaron.Core/Contracts/Puente/TablaDeMetodos.cs` (L66, L114), `Conocimientos/Knowledge-MAUI.md` (L251).
- `hdcm-dev/Lab-Documentos`, revisión `19fa5b9`, https://github.com/hdcm-dev/Lab-Documentos: `Guides/Media-File/Tus-Service/Demos/scripts/probar.sh` (L65-L89, L116).
- Consultado el 2026-12-20.
