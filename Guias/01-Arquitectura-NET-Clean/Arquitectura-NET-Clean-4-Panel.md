---
doc_id: guia-01-arquitectura-net-clean-parte-4
doc_type: study-guide
title: "Guía 1 · Arquitectura .NET Clean · Parte 4 · El panel"
version: 0.6.0
status: borrador
origin: ai-assisted
confidence: alta en lo capturado; media en lo rotulado como criterio de esta guía
owner: "<responsable del repo de guías>"
last_review: 2026-12-21
audience: [desarrollador que recién empieza, practicante de la Tecnicatura en Programación]
prerequisites: ["Git y la base en contenedor (complemento de Entorno, U-N6.1 a U-N6.3)", "los datos del caso (01-Marco-De-Referencia/Caso-De-Estudio.md)"]
sdk_validado: "SDK 10.0.403, 10.0.400; Node.js 22.23.5, 24.18.1; PostgreSQL 18.7, 17.6; PostGIS 3.7.0; Playwright 1.62.1; Android 13; WebView 94, 83, 155"
traces: [U-N4.1, U-N4.9, U-N4.2, U-N4.3, U-N4.4, U-N4.5, U-N4.6, U-N4.10, U-N4.7, U-N4.8, T-N4.1.1, T-N4.1.2, T-N4.1.3, T-N4.9.1, T-N4.9.2, T-N4.9.3, T-N4.2.1, T-N4.2.2, T-N4.2.3, T-N4.3.1, T-N4.3.2, T-N4.3.3, T-N4.3.4, T-N4.3.5, T-N4.4.1, T-N4.4.2, T-N4.4.3, T-N4.4.4, T-N4.4.5, T-N4.4.6, T-N4.5.1, T-N4.5.2, T-N4.6.1, T-N4.10.1, T-N4.10.2, T-N4.10.3, T-N4.10.4, T-N4.7.1, T-N4.7.2, T-N4.7.3, T-N4.7.4, T-N4.8.1, T-N4.8.2, T-N4.8.3, H-1, EJ-N4.1, EJ-N4.2, EJ-N4.4, EJ-N4.22, EJ-N4.19, EJ-N4.9, EJ-N4.10, EJ-N4.3, EJ-N4.5, EJ-N4.11, EJ-N4.20, EJ-N4.12, EJ-N4.6, EJ-N4.13, EJ-N4.7, EJ-N4.8, EJ-N4.18, EJ-N4.21, EJ-N4.14, EJ-N4.16, EJ-N4.15, EJ-N13.12]
related: [Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-1-Clean-Y-Arranque.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-2-Persistencia-EF-Core.md, Guias/01-Arquitectura-NET-Clean/Arquitectura-NET-Clean-3-API.md, Ejemplos/01-Clean/]
guia: 1
nucleos: [N4]
escenarios: [E1, E2, E3, E4, E5, E6, E7]
---

# Guía 1 · Arquitectura .NET Clean · Parte 4 · El panel

<a id="indice"></a>
## Índice

- [U-N4.1 Página Interactive Server](#u-n4-1)
  - [T-N4.1.1 Modo de render y circuito](#t-n4-1-1)
  - [T-N4.1.2 Componentes Razor](#t-n4-1-2)
  - [T-N4.1.3 Interactive Server frente a WebAssembly: dónde corre el código y cómo llega a los datos](#t-n4-1-3)
- [U-N4.9 El cascarón del panel con el sistema de diseño V2: barra superior, menú lateral y patrón de página](#u-n4-9)
  - [T-N4.9.1 Barra superior, menú horizontal, menú de usuario y tema](#t-n4-9-1)
  - [T-N4.9.2 Menú lateral: niveles, ítem activo y cajón](#t-n4-9-2)
  - [T-N4.9.3 Patrón de página](#t-n4-9-3)
- [U-N4.2 Flujo e inventario de estados](#u-n4-2)
  - [T-N4.2.1 Flujo de usuario](#t-n4-2-1)
  - [T-N4.2.2 Inventario de estados](#t-n4-2-2)
  - [T-N4.2.3 Microcopy de error](#t-n4-2-3)
- [U-N4.3 Formularios, validación y ABM](#u-n4-3)
  - [T-N4.3.1 Formularios y validaciones](#t-n4-3-1)
  - [T-N4.3.2 Grilla y filtro](#t-n4-3-2)
  - [T-N4.3.3 Dónde vive la regla](#t-n4-3-3)
  - [T-N4.3.4 Orden y paginado con el estado en la URL](#t-n4-3-4)
  - [T-N4.3.5 El acuse: el resultado, no la intención](#t-n4-3-5)
- [U-N4.4 Asistentes, diálogos, estilos](#u-n4-4)
  - [T-N4.4.1 Asistente de pasos](#t-n4-4-1)
  - [T-N4.4.2 Diálogo de confirmación](#t-n4-4-2)
  - [T-N4.4.3 Sistema de diseño](#t-n4-4-3)
  - [T-N4.4.4 CSS aislado, variables, adaptable](#t-n4-4-4)
  - [T-N4.4.5 Biblioteca de clases Razor](#t-n4-4-5)
  - [T-N4.4.6 Botones y acciones: jerarquía, orden y estado en curso](#t-n4-4-6)
- [U-N4.5 Ingreso y vista por nivel](#u-n4-5)
  - [T-N4.5.1 Ingreso y ruta protegida](#t-n4-5-1)
  - [T-N4.5.2 Vista por nivel](#t-n4-5-2)
- [U-N4.6 Interop con JavaScript](#u-n4-6)
  - [T-N4.6.1 Módulo JS aislado](#t-n4-6-1)
- [U-N4.10 Integrar un proyecto no .NET por bundle JS: la costura con el mapa del tramo](#u-n4-10)
  - [T-N4.10.1 Bundle y capa de interop](#t-n4-10-1)
  - [T-N4.10.2 El contrato entre los dos lenguajes](#t-n4-10-2)
  - [T-N4.10.3 La cadena de construcción](#t-n4-10-3)
  - [T-N4.10.4 Verificar la costura](#t-n4-10-4)
- [U-N4.7 Usabilidad breve y accesibilidad](#u-n4-7)
  - [T-N4.7.1 Heurísticas de Nielsen](#t-n4-7-1)
  - [T-N4.7.2 Tasa de éxito de tarea](#t-n4-7-2)
  - [T-N4.7.3 Tiempo en tarea y SUS](#t-n4-7-3)
  - [T-N4.7.4 Accesibilidad verificable](#t-n4-7-4)
- [U-N4.8 Captura sin conexión (C2)](#u-n4-8)
  - [T-N4.8.1 Blazor Hybrid](#t-n4-8-1)
  - [T-N4.8.2 MVVM en MAUI](#t-n4-8-2)
  - [T-N4.8.3 Captura de un toque](#t-n4-8-3)
  - [H-1 Guía de usuario por nivel (ficha de hueco)](#h-1)

<a id="u-n4-1"></a>
## U-N4.1 Página Interactive Server

Marca PPS: esencial (Plan de Trabajo de la PPS, §2.4, «Panel web»)

**Qué es.** El panel del caso es la pantalla donde la persona de carga da de alta un tramo y la de consulta lo mira, y el Plan de Trabajo de la PPS fija cómo se arma: «Blazor en modo Interactive Server: C# ejecutado en el servidor, conectado al navegador; apto para oficina, no funciona sin conexión» (§2.4). Esta unidad enseña a declarar ese modo, qué ve la persona cuando se corta la conexión que lo sostiene y cómo se arma una página con piezas reutilizables, los componentes. Qué ve la persona en cada estado de una pantalla (cargando, vacía, con error) es de [U-N4.2](#u-n4-2), y los formularios que llaman al caso de uso, de [U-N4.3](#u-n4-3).

**Para quién.** El practicante (perfiles A, B y C) que arma el panel web del caso, para el alta y la consulta del tramo (E1) y del bacheo (E2), en el cliente web (C2). Los escenarios (E1 a E7) y los contextos (C1 a C5; C1 es el método, tradicional o SDD) son los del [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Es la primera unidad del panel: todas las de N4 la piden.

**Qué deja.** Crear una página con ruta que muestra tramos y los cambia con un botón, en modo Interactive Server, partirla en un componente que recibe el tramo por parámetro y avisa por evento, y explicar qué pasa cuando el circuito se corta. Se comprueba con el punto 4 de la definición de terminado del Plan, «revisada (…), integrada, y el sistema levanta desde cero» (Anexo B): EJ-N4.1 compila desde la imagen del SDK, pasan sus cuatro pruebas y `/tramos` llega con la marca del circuito (la fila de la unidad en el temario pide «DoD 4»). Criterio de esta guía, sobre la regla general del temario, que suma a cada unidad «una prueba de identificación»: dada la pregunta de [T-N4.1.1](#t-n4-1-1), nombrar el modo y su vecino, WebAssembly.

**Qué hay que saber antes.**
- [U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0) (guía 1, «El C# que el proyecto exige»): clase, método, propiedad, `record`, lista.
- [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3) (guía 1, «Inversión e inyección»): registrar un servicio y recibirlo; aquí se recibe en una página con `@inject`.
- [U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) (guía 1, el arranque): las dos mitades de `Program.cs`, servicios y pipeline ([T-N1.10.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2)). El modo se activa con una línea en cada mitad.
- [T-N3.1.1](Arquitectura-NET-Clean-3-API.md#t-n3-1-1) (guía 1, HTTP y REST): un pedido, su respuesta y los códigos 200 y 500.
- Correr un contenedor con Docker: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno). Los ejemplos se corren con la imagen del SDK; no hace falta instalar .NET.
- HTML básico (una tabla, un botón, un enlace): se da por sabido; ninguna unidad del temario lo enseña.

**Temas.** [T-N4.1.1 Modo de render y circuito](#t-n4-1-1) · [T-N4.1.2 Componentes Razor](#t-n4-1-2) · [T-N4.1.3 Interactive Server frente a WebAssembly](#t-n4-1-3) (complementario)

<a id="t-n4-1-1"></a>
### T-N4.1.1 Modo de render y circuito

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C2 · Ejemplos: EJ-N4.1 (E\*: compilación, pruebas, HTML del servidor y dos fallas provocadas, corridas el 2026-12-09; el clic con el circuito abierto, SIN VERIFICAR); EJ-N4.2 (E\*: ídem, con tres fallas provocadas; la navegación en el navegador, SIN VERIFICAR); EJ-N4.4 (E\*: el aviso en el HTML y su módulo, y el aviso al cortarse el circuito en un navegador, corridos el 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir dónde corre el C# de una página del panel, a declarar el modo Interactive Server en una página o en toda la aplicación, a reconocer en el HTML que el servidor manda si la página va a abrir un circuito, y a decidir qué ve la persona cuando ese circuito se corta.

**Qué se necesita.** Las unidades de «Qué hay que saber antes» y Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, la que fija el `global.json` del repositorio de guías.

Una página del panel es C# y HTML en un mismo archivo `.razor`. Ese C# puede correr en dos lugares: en el servidor, que es lo que pide el Plan, o en el navegador, con WebAssembly. Con el modo Interactive Server, el navegador muestra la página y le manda al servidor cada clic por una conexión que queda abierta, el circuito; el servidor ejecuta el C#, cambia el dato y la página se vuelve a pintar con el cambio. Esa conexión es también la debilidad del modo: sin red, la página no responde, y si el servidor pierde la conexión, puede perder lo que la página tenía en memoria. La sección muestra las dos líneas de `Program.cs` y la línea de la página que encienden el modo, la falla que aparece cuando falta cada una, dónde se declara para toda la aplicación y el aviso que ve la persona cuando el circuito se corta.

#### 2. Definición

Cuatro términos de apoyo. **Componente Razor** es un archivo `.razor` que mezcla HTML y C#; la página es un componente con ruta propia, y se ve en [T-N4.1.2](#t-n4-1-2). **Prerenderizado** es la primera pasada: el servidor arma la página como HTML y la manda en la respuesta, antes de que exista ninguna conexión; Microsoft dice que «Prerendering is enabled by default for interactive components» (*ASP.NET Core Blazor render modes*, de Microsoft Learn, en adelante `MS-RM`, «Render modes»). **SignalR** es la biblioteca de ASP.NET Core con que el servidor y el navegador mantienen una conexión abierta en las dos direcciones; «Blazor works best when using WebSockets as the SignalR transport», y si WebSockets no está disponible usa otra forma, Long Polling (`MS-SR`, introducción). **`blazor.web.js`** es el script de Blazor que la página carga en el navegador: es el que abre la conexión.

**¿Dónde se ejecuta el C# de la pantalla y qué la mantiene conectada al navegador?**

**Respuesta: en el servidor, con el modo de render Interactive Server, que se declara con `@rendermode InteractiveServer`; lo mantiene conectado una conexión en tiempo real, el circuito.**

Resuelve tener una pantalla que reacciona a la persona escribiendo sólo C#, sin JavaScript propio. Microsoft define el modo como «Interactive server-side rendering (interactive SSR) using Blazor Server», con lugar de render «Server» e interactivo (`MS-RM`, tabla de «Render modes»). El modo de render es lo que decide, para cada componente, «the hosting model that it uses, where it's rendered, and whether or not it's interactive» (`MS-RM`). **Qué no es:**
- **WebAssembly** (Interactive WebAssembly): «Client-side rendering (CSR) using Blazor WebAssembly», con lugar de render «Client» (`MS-RM`). Ahí el C# baja al navegador y corre allí; en Interactive Server no baja nunca.
- **El render estático** (Static Server), que es el que toma una página sin modo: «The default render mode is Static» (`MS-RM`, «Render mode propagation»). El servidor la pinta una vez y no hay conexión: «The button isn't interactive and doesn't call the `UpdateMessage` method when selected» (`MS-RM`, «Static server-side rendering»). En EJ-N4.1, la página sin `@rendermode` llega con los mismos tramos y sin la marca que abre el circuito (parte 4, falla 1).
- **Algo que funcione sin conexión:** el Plan lo dice del panel, «no funciona sin conexión» (§2.4); la carga sin señal es de la guía 7 ([U-N13.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1)).

**¿Qué lleva el clic de la persona hasta el C# que corre en el servidor, y dónde queda lo que la página tiene en memoria mientras tanto?**

**Respuesta: el circuito, la conexión SignalR que el navegador abre con el servidor para la página interactiva, junto con el estado de esa página en la memoria del servidor.**

Resuelve que una página que corre lejos se comporte como si corriera en la pantalla. Microsoft lo dice así: «Interactive Server components handle web UI events using a real-time connection with the browser called a circuit. A circuit and its associated state are created when a root Interactive Server component is rendered. The circuit is closed when there are no remaining Interactive Server components on the page, which frees up server resources» (`MS-RM`, «Interactive server-side rendering»). El estado vive en un solo lugar: «client state is only held in the memory of the server that first established the client's circuit» (`MS-SR`, «Use session affinity»). **Qué no es:**
- **Un pedido HTTP por clic,** como un formulario clásico o una API: «User interactions are handled over a real-time connection with the browser» (`MS-RM`, «Interactive server-side rendering»). En EJ-N4.1 se ve la puerta por donde se abre: `POST /_blazor/negotiate` responde un `connectionId` y los transportes `WebSockets`, `ServerSentEvents` y `LongPolling` (parte 4, paso 4). Lo que viaja por el circuito después no se capturó: hace falta un navegador.
- **Una sesión que sobrevive a todo:** si la conexión se repone, «user state is often lost» (`MS-SR`, «Reflect the server-side connection state in the UI»).

```mermaid
sequenceDiagram
  participant N as Navegador
  participant S as Servidor (panel)
  N->>S: GET /tramos
  S-->>N: HTML prerenderizado con los tramos y la marca del circuito
  N->>S: POST /_blazor/negotiate (lo pide blazor.web.js)
  S-->>N: connectionId y transportes
  Note over N,S: circuito abierto (WebSockets): el estado de la página queda en la memoria del servidor
  N->>S: clic en «Sumar un tramo de prueba»
  S-->>N: la página vuelve a pintarse con el cambio
```

Las dos primeras flechas de ida y vuelta se capturaron en EJ-N4.1 con `curl`; las de abajo de la nota son las de `MS-RM` y no se capturaron (SIN VERIFICAR en este ejemplo).

**¿Dónde se escribe una sola vez que todas las páginas de la aplicación son interactivas, sin repetirlo en cada página?**

**Respuesta: en `App.razor`, en el componente `Routes` y en `HeadOutlet`: `<Routes @rendermode="InteractiveServer" />` y `<HeadOutlet @rendermode="InteractiveServer" />`.**

Resuelve no olvidar el modo en una página nueva. Microsoft lo indica para las aplicaciones hechas con la plantilla: el modo de toda la aplicación «is typically specified where the `Routes` component is used in the `App` component», porque «The Router component propagates its render mode to the pages it routes», y «You also typically must set the same interactive render mode on the `HeadOutlet` component» (`MS-RM`, «Apply a render mode to the entire app»). `HeadOutlet` es el componente que pinta lo que cada página pone en el `<head>`, como su `<title>`. **Qué no es:** el propio `App`: «Making a root component interactive, such as the `App` component, isn't supported» (`MS-RM`). Tampoco es el `@rendermode` de una página, que vale sólo para ella; EJ-N4.1 usa esa forma y EJ-N4.2, la de toda la aplicación.

**¿Qué ve la persona en la pantalla cuando se corta la conexión con el servidor, y quién decide ese mensaje?**

**Respuesta: el aviso de reconexión, un elemento de la página con el id `components-reconnect-modal` al que Blazor le avisa cada cambio de estado con el evento `components-reconnect-state-changed`; el mensaje lo decide la aplicación.**

Resuelve que la persona sepa que la pantalla perdió la conexión con el servidor y qué puede hacer mientras tanto. En EJ-N4.4, corrido en un navegador, un clic durante el corte no cambió nada, y lo que había en la página siguió sólo cuando la conexión volvió al mismo circuito (parte 4). Microsoft lo documenta así: Blazor pone o saca clases «on an element with an `id` of `components-reconnect-modal`» y publica «A `components-reconnect-state-changed` event (…) that indicates a reconnection status change», con los estados `show`, `paused`, `hide`, `retrying`, `failed` y `rejected`. Con `failed` se llama a `Blazor.reconnect()`; con `rejected`, «the server was reached but refused the connection, and the user's state on the server is lost», y se recarga con `location.reload()` (`MS-SR`, «Reflect the server-side connection state in the UI»). La plantilla de .NET 10 trae uno, `ReconnectModal` (`Components/Layout/ReconnectModal.razor`), que «can be customized as needed» (`MS-SR`). **Qué no es:** el diálogo de confirmación de [T-N4.4.2](#t-n4-4-2), que le pide a la persona una decisión antes de un acto; el aviso no pide nada, informa. Tampoco es un módulo JS que el C# usa ([T-N4.6.1](#t-n4-6-1)): ningún C# lo llama.

El artefacto que deja la sección, una página interactiva con su modo declarado y su aviso de reconexión, es el que usa la pregunta siguiente: ¿qué pieza de esa página se puede sacar para usarla en otra? ([T-N4.1.2](#t-n4-1-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista y el alta del tramo en el panel corren en el servidor; en los ejemplos de la guía, el panel consume la API en la misma computadora (por loopback), así que el C# de la página que llama a la API también corre en el servidor | C2: panel web; C4 no cambia el modo |
| E2 | La página del bacheo usa el mismo modo, declarado una vez en `App.razor` (EJ-N4.2) | Ninguno |
| E3 | No aplica: la geometría se corrige desde QGIS, contra la base, sin el panel | — |
| E4 | El panel se levanta desde cero en otra computadora con la imagen del SDK, como en la parte 4. Con un solo servidor, el circuito siempre vuelve al mismo; con más de uno, hace falta afinidad de sesión (`MS-SR`, «Use session affinity»), que el compromiso no usa | C3: compromiso, un solo contenedor del panel |
| E5 | Es el motivo de otro cliente: el panel «no funciona sin conexión» (Plan, §2.4), y la captura sin señal es de la guía 7 ([U-N13.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1)) | C2: captura MAUI sin conexión |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a la lista no deciden dónde corre la pantalla | — |

En C1 la página es la misma con B y con C. Con C, criterio de esta guía: la especificación del flujo ([U-N4.2](#u-n4-2)) responde la pregunta de la guía de UX de Lab-Documentos, «En Blazor Server, ¿está definido qué ve el usuario y qué conserva ante una caída del circuito?», y el agente no escribe el aviso sin esa respuesta.

#### 4. Ejemplos concretos

Los tres ejemplos son soluciones completas en el repositorio de guías, construidas sobre el esqueleto de la cadena de la guía 1: copian los proyectos `Panel` y `Contracts` del paso EJ-N3.16 ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)), con el prefijo de cada ejemplo. El panel referencia sólo `Contracts`, el proyecto que comparte con la API, y muestra `TramoResponse`, el contrato que publica la API; todavía no le pide nada a la API: los tramos viven en memoria. El proyecto `Panel` sale de la plantilla vacía de Blazor del esqueleto (EJ-N1.11, [U-N1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)); lo que genera la plantilla no se copia aquí.

Cómo se corrió, desde la raíz del repositorio de guías (`SALIDA.md`, «Qué se corrió» y paso 4): se abre el contenedor y las órdenes se escriben adentro; el panel escucha sólo dentro del contenedor y se lo consulta con `curl`. El puerto cambia por ejemplo: 5081, 5082, 5084.

Las opciones de `docker run` (`--rm`, `-e`, `--tmpfs`, `--network`, `-v`) se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña; aquí van sólo las órdenes de este ejemplo.

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
dotnet build EJ-N4.1-Pagina-Interactive-Server.slnx
dotnet test EJ-N4.1-Pagina-Interactive-Server.slnx --no-build
dotnet run --project src/EJ-N4.1.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &
curl -s http://127.0.0.1:5081/tramos
```

Para mirarlo en un navegador de la propia computadora, el `README.md` del ejemplo suma `-p 5081:5081` a `docker run`, arranca con `--urls http://0.0.0.0:5081` y abre `http://localhost:5081/tramos`. Esa variante no se corrió (SIN VERIFICAR, pendiente de una corrida con navegador).

**EJ-N4.1 (E\*: construido y corrido el 2026-12-09; el clic con el circuito abierto, SIN VERIFICAR).**
- **Qué demuestra.** Una página con ruta, `/tramos`, cuyo C# corre en el servidor: muestra tres tramos y los cambia con dos botones, sin recargar. La página declara `@rendermode InteractiveServer`; la de inicio, `/`, no lo declara y se pinta una sola vez.
- **Precondiciones.** Docker y la imagen del SDK 10.0.403; red sólo para el restore de NuGet. Sin base ni API.
- **Resultado esperado.** `dotnet build` con 0 avisos y 0 errores; 4 pruebas en verde; `/tramos` con HTTP 200, los tres tramos ya pintados y **una** marca `<!--Blazor:{"type":"server"…`; `/` sin marcas.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `264647b`.
- **De dónde sale la forma.** Del ejemplo `src/WebBlazor.HolaMundo/` del repositorio público Lab-E2E.WebBlazor, revisión `1f02f40`: `AddInteractiveServerComponents` (`Program.cs:L9`), `AddInteractiveServerRenderMode` (`L32`) y `@rendermode InteractiveServer` en la página (`Components/Pages/HolaMundo.razor:L2`). EJ-N4.1 cambia la frase por los tramos del caso.
- **Datos.** Los tramos `RN99990010`, `RN99990020` y `RN99990030`, con sus progresivas, son ILUSTRATIVOS: tienen el formato del diccionario (`Caso-De-Estudio.md` §4.3), pero no son el conjunto de ejemplo del caso (§3.1), que no tiene `RN99990010` y da otras progresivas.

Lo que se escribe a mano. En `Program.cs`, sobre lo que trae la plantilla, una línea en cada mitad enciende el modo, una tercera registra el almacén y un `using` arriba trae su espacio de nombres:

```csharp
// src/EJ-N4.1.Tramos.Panel/Program.cs (extracto: lo demás es de la plantilla)
using Tramos.Panel.Servicios;

// Primera mitad del modo Interactive Server: los servicios que mantienen el circuito.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Los tramos de la página viven en memoria, sin API ni base (el panel todavía no pide datos).
// Scoped en Blazor Server quiere decir «uno por circuito»: cada pestaña tiene su propia lista.
builder.Services.AddScoped<TramosEnMemoria>();

var app = builder.Build();
// … (la plantilla: manejo de errores, HTTPS, antiforgery, archivos estáticos)

// Segunda mitad: el punto de conexión por donde el navegador abre el circuito.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
```

Microsoft describe las dos extensiones: `AddInteractiveServerComponents` «adds services to support rendering Interactive Server components», y `AddInteractiveServerRenderMode` «configures interactive server-side rendering (interactive SSR) for the app» (`MS-RM`, «Enable support for interactive render modes»). Lo que dice el comentario sobre `Scoped` lo dice también Microsoft: «Server-side, scoped services have a lifetime equal to the duration of the circuit», y entre los casos en que se crea un circuito nuevo, y con él servicios nuevos, está «The user closes a tab of the app in a browser window. The user opens a new tab and navigates back to the app» (`MS-DI`, «Utility base component classes to manage a DI scope» y «Service lifetime»). La corrida no lo mide: hace falta un navegador. El ciclo de vida `Scoped` se enseña en [U-N1.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-3).

Para que las páginas encuentren `TramosEnMemoria`, el contrato `TramoResponse` y el componente `<FilaDeTramo>`, `Components/_Imports.razor` suma tres líneas a las de la plantilla; un `_Imports.razor` en `Components` «injects its references into all of the components in the folder hierarchy» (`MS-DI`, «Service injection via a top-level imports file»):

```razor
@* src/EJ-N4.1.Tramos.Panel/Components/_Imports.razor (las tres líneas que se suman) *@
@using Tramos.Contracts
@using Tramos.Panel.Components.Shared
@using Tramos.Panel.Servicios
```

El almacén de tramos, completo:

```csharp
// src/EJ-N4.1.Tramos.Panel/Servicios/TramosEnMemoria.cs
using Tramos.Contracts;

namespace Tramos.Panel.Servicios;

/// <summary>
/// Los tramos que muestra la página, guardados en memoria. Usa el contrato que la API publica
/// (TramoResponse), así que la página ya tiene la forma que va a tener cuando los pida por HTTP.
/// Los datos de arranque siguen el diccionario del caso: código de ruta y orden, superficie del
/// catálogo y progresivas en kilómetros con tres decimales.
/// </summary>
public sealed class TramosEnMemoria
{
    private readonly List<TramoResponse> _tramos =
    [
        new(Guid.NewGuid(), "RN99990010", "Pavimentada", 0.000m, 12.500m),
        new(Guid.NewGuid(), "RN99990020", "NoPavimentada", 12.500m, 30.250m),
        new(Guid.NewGuid(), "RN99990030", "Pavimentada", 30.250m, 41.000m),
    ];

    private int _siguienteOrden = 40;

    public IReadOnlyList<TramoResponse> Todos => _tramos;

    /// <summary>Suma un tramo de prueba a continuación del último, de 5 km.</summary>
    public TramoResponse SumarDePrueba()
    {
        var desde = _tramos.Count == 0 ? 0.000m : _tramos[^1].ProgresivaDestinoKm;
        var tramo = new TramoResponse(
            Guid.NewGuid(), $"RN9999{_siguienteOrden:0000}", "Pavimentada", desde, desde + 5.000m);
        _siguienteOrden += 10;
        _tramos.Add(tramo);
        return tramo;
    }

    /// <summary>Quita el tramo con ese Id. Devuelve false si no estaba.</summary>
    public bool Quitar(Guid id) => _tramos.RemoveAll(t => t.Id == id) > 0;
}
```

La página, completa. `@page` le da la ruta; `@rendermode` la hace interactiva; `@inject` recibe el almacén registrado en `Program.cs`. `FilaDeTramo` es el componente de [T-N4.1.2](#t-n4-1-2):

```razor
@* src/EJ-N4.1.Tramos.Panel/Components/Pages/ListaDeTramos.razor *@
@page "/tramos"
@rendermode InteractiveServer
@inject TramosEnMemoria Almacen

@* Una página: un componente con @page, es decir, con ruta propia.
   @rendermode InteractiveServer: el C# de esta página corre en el servidor, y el navegador le
   manda los clics por una conexión que queda abierta, el circuito. Sin esta línea, la página
   se pinta una vez en el servidor y no abre circuito. *@

<PageTitle>Tramos</PageTitle>

<h1>Tramos</h1>

<p id="resumen">Hay @Almacen.Todos.Count tramos. @_ultimoCambio</p>

<button type="button" id="sumar" @onclick="SumarUnTramo">Sumar un tramo de prueba</button>

<table>
    <thead>
        <tr>
            <th>Código</th>
            <th>Superficie</th>
            <th>Desde (km)</th>
            <th>Hasta (km)</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        @foreach (var tramo in Almacen.Todos)
        {
            <FilaDeTramo @key="tramo.Id" Tramo="tramo" AlQuitar="QuitarTramo" />
        }
    </tbody>
</table>

@code {
    private string _ultimoCambio = "Todavía no cambió nada.";

    private void SumarUnTramo()
    {
        var tramo = Almacen.SumarDePrueba();
        _ultimoCambio = $"Se sumó {tramo.Codigo}.";
    }

    private void QuitarTramo(Guid id)
    {
        var codigo = Almacen.Todos.FirstOrDefault(t => t.Id == id)?.Codigo;
        if (Almacen.Quitar(id))
        {
            _ultimoCambio = $"Se quitó {codigo}.";
        }
    }
}
```

`@onclick="SumarUnTramo"` une el botón con un método de C#: en modo interactivo, el clic llega al servidor por el circuito, el método cambia la lista y la página se vuelve a pintar: «The value of `message` changes, and the component is rerendered to update the message in the UI» (`MS-RM`, del ejemplo equivalente). La plantilla trae `using static Microsoft.AspNetCore.Components.Web.RenderMode` en `_Imports.razor`, por eso alcanza con escribir `InteractiveServer` (`MS-RM`, «Apply a render mode to a component instance»). En la página de inicio, que viene de la plantilla, se suma sólo un enlace a `tramos`.

Lo que dio la corrida (`SALIDA.md`, pasos 4 a 6; extractos tal cual):

```text
$ curl -s http://127.0.0.1:5081/tramos | grep -o '<!--Blazor:{"type":"server"' | sort | uniq -c
      1 <!--Blazor:{"type":"server"
$ curl -s http://127.0.0.1:5081/ | grep -c '<!--Blazor:{"type":"server"'
0
$ curl -s -X POST 'http://127.0.0.1:5081/_blazor/negotiate?negotiateVersion=1' | head -c 300; echo
{"negotiateVersion":1,"connectionId":"7D4BEjMpbt71BAbFUVWO_w","connectionToken":"rUtHLXd8L33ehWzA82hC2g","availableTransports":[{"transport":"WebSockets","transferFormats":["Text","Binary"]},{"transport":"ServerSentEvents","transferFormats":["Text"]},{"transport":"LongPolling","transferFormats":["Te
```

El HTML de `/tramos` ya trae los tres tramos (`<td>RN99990010</td>`…): es el prerenderizado. La marca es lo que distingue la página interactiva de la estática: sin ella, `blazor.web.js` no tiene nada que conectar.

**Falla provocada 1: la página sin `@rendermode InteractiveServer`.** Compila; `/tramos` da HTTP 200 con los mismos tres tramos, pero **0** marcas. La página se ve igual y no hay error que avise. Que los botones no respondan en el navegador no se capturó aquí (lo dice `MS-RM` del render estático, citado en la parte 2); lo que sí se capturó es que el servidor no deja la marca.

**Falla provocada 2: `MapRazorComponents<App>()` sin `.AddInteractiveServerRenderMode()`.** Compila y arranca; `/` da 200 y `/tramos`, **500**, con este mensaje en el registro:

```text
System.InvalidOperationException: A component of type 'Tramos.Panel.Components.Pages.ListaDeTramos' has render mode 'InteractiveServerRenderMode', but the required endpoints are not mapped on the server. When calling 'MapRazorComponents', add a call to 'AddInteractiveServerRenderMode'. For example, 'builder.MapRazorComponents<...>.AddInteractiveServerRenderMode()'
```

La falla aparece al pedir la página interactiva, no al compilar ni al arrancar. Los avisos (`warn:`) que trae el registro del paso 4, con el ejemplo sano, no son del ejemplo: dos de Data Protection (las claves se guardan dentro del contenedor y sin cifrar), uno porque `--urls` reemplaza el puerto que trae la imagen (`Overriding HTTP_PORTS`) y `Failed to determine the https port for redirect`, porque se corrió sólo con HTTP.

**EJ-N4.2 (E\*: construido y corrido el 2026-12-09; la navegación en el navegador, SIN VERIFICAR).**
- **Qué demuestra.** El modo declarado una vez, para toda la aplicación: ninguna página lleva `@rendermode` y todas son interactivas. Tres fallas provocadas responden qué pasa si `Routes` no lo lleva, si una página lo repite y si `Program.cs` no registra los servicios.
- **Precondiciones.** Las de EJ-N4.1; puerto 5082.
- **Resultado esperado.** 0 avisos y 0 errores; las 4 pruebas de EJ-N4.1 en verde; `/` y `/tramos` con **2** marcas cada una, la de `HeadOutlet` y la de `Routes`.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `264647b`.
- **De dónde sale la forma.** De `src/MovilidadUrbana.Web/Components/App.razor` de Lab-E2E.WebBlazor, revisión `1f02f40`: `<HeadOutlet @rendermode="InteractiveServer" />` (L15) y `<Routes @rendermode="InteractiveServer" … />` (L23), la forma que `MS-RM` da para toda la aplicación.

Es EJ-N4.1 con dos cambios: `ListaDeTramos.razor` pierde su línea `@rendermode`, y `App.razor` (de la plantilla) cambia en dos líneas:

```razor
@* src/EJ-N4.2.Tramos.Panel/Components/App.razor (las dos líneas que cambian) *@
    <HeadOutlet @rendermode="InteractiveServer" />
    …
    <Routes @rendermode="InteractiveServer" />
```

Lo que dio la corrida (`SALIDA.md`, pasos 4 a 7):

| Caso | `/` | `/tramos` |
| --- | --- | --- |
| Modo en `Routes` y `HeadOutlet` | 2 marcas | 2 marcas |
| Falla 1: `<Routes />` sin el modo | 1 marca (la de `HeadOutlet`) | 1 marca |
| Falla 2: la página repite `@rendermode InteractiveServer` | — | HTTP 200; sin `fail:` ni excepciones en el registro |
| Falla 3: `AddRazorComponents()` sin `.AddInteractiveServerComponents()` | — | HTTP **500** |

El mensaje de la falla 3:

```text
System.InvalidOperationException: Unable to find a provider for the render mode: Microsoft.AspNetCore.Components.Server.InternalServerRenderMode. This generally means that a call to 'AddInteractiveWebAssemblyComponents' or 'AddInteractiveServerComponents' is missing. For example, change builder.Services.AddRazorComponents() to builder.Services.AddRazorComponents().AddInteractiveServerComponents().
```

Las dos mitades de `Program.cs` fallan distinto: sin los servicios (EJ-N4.2, falla 3), el mensaje habla del proveedor del modo; sin el punto de conexión (EJ-N4.1, falla 2), de los *endpoints*. En los dos casos compila y arranca. Repetir el mismo modo en la página no rompió nada en esta corrida; con un modo distinto no se probó, y Microsoft advierte que no se puede: «You can't switch to a different interactive render mode in a child component» (`MS-RM`, «Render mode propagation»).

**EJ-N4.4 (E\*: el aviso en el HTML y su módulo, y el aviso al cortarse el circuito en un navegador, corridos el 2026-12-09).**
- **Qué demuestra.** Un aviso propio en lugar del modal de la plantilla: una banda abajo, que no tapa la pantalla, marcada como región activa (`role="status"`, `aria-live="polite"`); en el navegador, el árbol de accesibilidad la expone como `status` con su texto, y si un lector de pantalla la anuncia no se midió (SIN VERIFICAR). Blazor lo encuentra por su id y le avisa cada estado; un módulo JS al lado del componente traduce el estado a un atributo, y el CSS muestra el texto que corresponde. Ningún C# llama a ese JS.
- **Precondiciones.** Las de EJ-N4.1; puerto 5084. Para ver el aviso, un navegador con la página abierta y el servidor detenido (Ctrl+C) y vuelto a arrancar.
- **Resultado esperado.** En `/tramos`, **un** elemento `id="components-reconnect-modal"`, con `role="status"`, `aria-live="polite"` y `data-estado="oculto"`, y el `<script type="module">` del aviso; el módulo responde HTTP 200 y ningún `IJSRuntime` ni `IJSObjectReference` aparece en el panel.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `aa7a889`.
- **De dónde sale la forma.** De `src/MovilidadUrbana.Web/Components/Shared/ReconnectionNotice.razor` (con su `.razor.js` y su `.razor.css`) de Lab-E2E.WebBlazor, revisión `1f02f40`: el `<script … type="module">` (L5) y el elemento con el id del framework (L7). EJ-N4.4 lo traslada con nombres en castellano, los textos del caso y los colores en su propio CSS, sin el sistema de diseño de ese panel; el sistema de diseño V2 del panel del caso es de [U-N4.9](#u-n4-9).

Es EJ-N4.2 sin `ReconnectModal` (sus tres archivos de `Components/Layout/` se borran) y con `<AvisoDeReconexion />` en `App.razor`, donde estaba `<ReconnectModal />`. Los tres archivos del aviso se escriben a mano:

```razor
@* src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor *@
@* Aviso de reconexión del circuito. Reemplaza al modal de la plantilla (ReconnectModal).
   No es un modal: no tapa la pantalla mientras el circuito vuelve, y lo dice en una región
   activa (role="status") para que también lo oiga quien usa un lector de pantalla.
   El framework busca este elemento por su id, components-reconnect-modal, y le avisa cada
   cambio de estado con el evento components-reconnect-state-changed. El módulo JS de al lado
   traduce ese estado a un atributo, data-estado, y el CSS de al lado muestra el texto que
   corresponde. Ningún código C# llama a ese JS. *@

<script src="@Assets["Components/Shared/AvisoDeReconexion.razor.js"]" type="module"></script>

<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite"
     data-estado="oculto" data-nosnippet>
    <span data-visible-en="reconectando">
        Se perdió la conexión con el servidor. Estamos reconectando.
    </span>
    <span data-visible-en="reintentando">
        La reconexión falló. Volvemos a intentar en <span id="components-seconds-to-next-attempt"></span> segundos.
    </span>
    <span data-visible-en="fallo">
        No pudimos reconectar con el servidor.
    </span>
    <span data-visible-en="pausada">
        El servidor puso la sesión en pausa.
    </span>
    <span data-visible-en="fallo-al-retomar">
        No pudimos retomar la sesión.
    </span>
    <button id="components-reconnect-button" type="button" data-visible-en="fallo">
        Reintentar la conexión
    </button>
    <button id="components-resume-button" type="button" data-visible-en="pausada fallo-al-retomar">
        Retomar la sesión
    </button>
</div>
```

```javascript
// src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor.js
// Traduce los estados de reconexión que publica el framework al único atributo que mira el CSS
// del aviso, data-estado. El texto y los colores no se tocan desde acá.
const aviso = document.getElementById("components-reconnect-modal");

const ESTADOS = {
    show: "reconectando",
    retrying: "reintentando",
    failed: "fallo",
    paused: "pausada",
    hide: "oculto"
};

aviso.addEventListener("components-reconnect-state-changed", alCambiarElEstado);
document.getElementById("components-reconnect-button").addEventListener("click", reintentar);
document.getElementById("components-resume-button").addEventListener("click", retomar);

function mostrar(estado) {
    aviso.dataset.estado = estado;
}

function alCambiarElEstado(evento) {
    const estado = evento.detail.state;

    if (estado === "rejected") {
        // El servidor ya no tiene el circuito: recargar la página abre uno nuevo.
        location.reload();
        return;
    }

    mostrar(ESTADOS[estado] ?? "reconectando");

    if (estado === "failed") {
        document.addEventListener("visibilitychange", reintentarAlVolverALaPestania);
    }
}

async function reintentar() {
    document.removeEventListener("visibilitychange", reintentarAlVolverALaPestania);

    try {
        const reconectado = await Blazor.reconnect();
        if (!reconectado) {
            const retomado = await Blazor.resumeCircuit();
            if (!retomado) {
                location.reload();
            } else {
                mostrar("oculto");
            }
        }
    } catch {
        // No se llegó al servidor: se vuelve a intentar cuando la pestaña esté a la vista.
        document.addEventListener("visibilitychange", reintentarAlVolverALaPestania);
    }
}

async function retomar() {
    try {
        const retomado = await Blazor.resumeCircuit();
        if (!retomado) {
            location.reload();
        }
    } catch {
        mostrar("fallo-al-retomar");
    }
}

async function reintentarAlVolverALaPestania() {
    if (document.visibilityState === "visible") {
        await reintentar();
    }
}
```

```css
/* src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor.css */
/* El aviso no se ve mientras el estado es «oculto»; en cualquier otro estado, aparece abajo,
   sin tapar la pantalla. Dentro del aviso, sólo se ve el texto del estado actual. */

.aviso-reconexion {
    display: none;
    position: fixed;
    left: 1rem;
    right: 1rem;
    bottom: 1rem;
    z-index: 40;
    align-items: center;
    gap: 0.75rem;
    padding: 0.75rem 1rem;
    border: 1px solid #8a6d00;
    background: #fff4c2;
    color: #3d3000;
}

.aviso-reconexion:not([data-estado="oculto"]) {
    display: flex;
}

[data-visible-en] {
    display: none;
}

[data-estado="reconectando"] [data-visible-en~="reconectando"],
[data-estado="reintentando"] [data-visible-en~="reintentando"],
[data-estado="fallo"] [data-visible-en~="fallo"],
[data-estado="pausada"] [data-visible-en~="pausada"],
[data-estado="fallo-al-retomar"] [data-visible-en~="fallo-al-retomar"] {
    display: inline-flex;
}
```

El id `components-reconnect-modal`, el evento, los estados, `Blazor.reconnect()` y la recarga ante `rejected` son los de `MS-SR`; el id `components-seconds-to-next-attempt` también: «displays the number of seconds to the next reconnection attempt» (`MS-SR`). `Blazor.resumeCircuit()` y los dos botones salen del `ReconnectModal.razor.js` que genera la plantilla del SDK (la copia está en EJ-N4.1, `Components/Layout/`); `MS-SR` remite a la pausa de circuitos sin que aquí se haya abierto esa página (SIN VERIFICAR fuera de la plantilla).

Dos avisos sobre este código. El texto del primer estado dice sólo que se perdió la conexión y que se está reconectando: no promete que lo escrito siga ahí, porque eso es de la aplicación, no del framework, y sólo vale si la conexión vuelve al mismo circuito (`MS-SR`: si no, «user state is often lost»). La corrida en el navegador lo muestra, más abajo. Y el comentario del `.razor` dice para qué está la región activa; que un lector de pantalla la anuncie, sobre todo cuando el aviso pasa de oculto (`display: none`) a visible, no se midió y depende del lector (SIN VERIFICAR).

Cuatro términos que aparecen en la corrida. **`@Assets[…]`** le pide al panel la dirección con que se sirve un archivo del proyecto; Microsoft: el `Assets` «resolves the fingerprinted URL for a given asset» (`MS-SF`, «Deliver assets with Map Static Assets routing endpoint conventions»). La **huella** (*fingerprint*, en `MS-SF`) es ese pedazo que el panel agrega al nombre del archivo, `an811hf2px` en la corrida. El **mapa de importación** es un `<script type="importmap">` en la página que traduce el nombre sin huella al nombre con huella para los módulos JS (`MS-SF`, «`ImportMap` component»). El **CSS aislado** es el archivo `.razor.css` al lado del componente: «The styles defined in `Example.razor.css` are only applied to the rendered output of the `Example` component», y para eso Blazor agrega a cada elemento del componente un atributo con la forma `b-{STRING}` (`MS-CSS`, «Enable CSS isolation» y «CSS isolation bundling»); en la corrida es `b-9jpax13lzq`. `data-nosnippet`, que el ejemplo trae del modal de la plantilla, le pide a Google que no muestre ese texto en sus resultados: «You can also prevent certain parts of the page from being shown in a snippet by using the data-nosnippet attribute» (Google Search Central, *Control your snippets in search results*).

Lo que dio la corrida (`SALIDA.md`, pasos 4 a 6): el aviso viaja en el HTML desde el primer pintado, oculto; el módulo responde 200 y figura en el mapa de importación con su nombre con huella (`AvisoDeReconexion.an811hf2px.razor.js`); ningún C# lo usa. El contrato también está en el `blazor.web.js` que sirve el SDK (200.645 bytes, HTTP 200): la búsqueda del paso 5 encuentra `components-reconnect-modal`, `components-reconnect-state-changed` y `components-seconds-to-next-attempt` una vez cada uno, y los seis estados entre comillas, más uno que `MS-SR` no nombra como estado del evento, `"resume-failed"`:

```text
$ grep -oE '"(show|hide|retrying|failed|rejected|paused|resume-failed)"' /tmp/blazor.web.js | sort | uniq -c
      1 "failed"
      1 "hide"
      1 "paused"
      1 "rejected"
      1 "resume-failed"
      1 "retrying"
      1 "show"
```

Que ese texto se publique como estado del evento no se midió, y el módulo pasa todo estado que no conoce a «reconectando» (`ESTADOS[estado] ?? "reconectando"`), así que con `resume-failed` mostraría el texto de reconexión y no el de «No pudimos retomar la sesión» (SIN VERIFICAR).

El aviso al cortar el circuito se corrió en un navegador, Chromium con la imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, sobre el panel publicado (`SALIDA.md`, «En un navegador», con capturas en `capturas/`). Para cortar el circuito, el guion congela el proceso del servidor y lo reanuda, o lo detiene y lo vuelve a arrancar:

```text
[  28.1 s] clic en «Sumar un tramo de prueba»: Hay 4 tramos. Se sumó RN99990040. | filas: 4
[  28.1 s] servidor congelado
[  58.3 s]   evento components-reconnect-state-changed: show
[  58.3 s]   evento components-reconnect-state-changed: retrying
[  58.4 s] aviso: {"data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 0 segundos."],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
[  61.5 s] servidor reanudado
[  61.6 s]   evento components-reconnect-state-changed: hide
[  62.4 s] aviso: {"data-estado":"oculto","display":"none","visible":[],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
…
[  67.3 s] después de un clic en «Sumar» durante el corte: Hay 4 tramos. Se sumó RN99990040.
[  68.6 s] servidor arrancado otra vez
[  69.2 s]   evento components-reconnect-state-changed: rejected
[  69.2 s]   la página se cargó (load): http://127.0.0.1:5084/tramos
[  70.7 s] resumen después del regreso: Hay 3 tramos. Todavía no cambió nada.
```

Se leen tres cosas. Con el servidor congelado, el aviso tarda unos 30 s en aparecer, y `show` pasa enseguida a `retrying`: lo que más se ve es el texto de «reintentando». Si la conexión vuelve al mismo circuito, llega `hide` y la página sigue con sus 4 tramos. Si el servidor es otro proceso, llega `rejected`, el módulo recarga y la página vuelve a los 3 tramos del principio: lo que había en la memoria del circuito se perdió, y el clic hecho durante el corte no tuvo efecto. Con el servidor detenido, `retrying` se repitió durante cuatro minutos y el estado `failed`, con su botón, no llegó: cuántos intentos hace Blazor antes no se midió (SIN VERIFICAR). Y la captura muestra un defecto de forma: el texto con el contador se pinta «en0segundos», sin los espacios que trae el HTML, probablemente por el `display: inline-flex` del CSS en cada texto (sin probar otra regla).

#### 5. Preguntas guía

- Te pasan una página que se ve bien pero cuyos botones no hacen nada, sin ningún error: ¿qué buscás en el HTML que manda el servidor y qué línea mirás primero en la página y en `App.razor`?
  *Pista:* [T-N4.1.1, parte 4](#t-n4-1-1): la marca que deja el servidor y la falla provocada 1 de EJ-N4.1; para `App.razor`, la falla 1 de EJ-N4.2.
- Una página interactiva da 500 y la de inicio da 200: ¿cómo sabés por el mensaje cuál de las dos mitades de `Program.cs` falta?
  *Pista:* [T-N4.1.1, parte 4](#t-n4-1-1): la falla 2 de EJ-N4.1, la falla 3 de EJ-N4.2 y el párrafo que compara sus dos mensajes.
- ¿Dónde se declara el modo para toda la aplicación, y por qué no en `App`?
  *Pista:* [T-N4.1.1, parte 2](#t-n4-1-1), la tercera pregunta y su «qué no es».
- ¿Qué conserva la pantalla si el circuito se repone, y qué ve la persona si el servidor se reinició mientras tanto?
  *Pista:* [T-N4.1.1, parte 2](#t-n4-1-1), la cuarta pregunta, y la corrida de EJ-N4.4 en un navegador, al final de la parte 4.
- ¿Cuándo no aplica? Cuando la pantalla tiene que andar sin red, como la captura en el camino (E5, guía 7), o cuando una página sólo muestra datos y no reacciona a nada: entonces alcanza el render estático, sin circuito que mantener.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Los botones no andan: debe ser el navegador» | «`/tramos` llega con 0 marcas `Blazor:{"type":"server"`: falta el modo en la página o en `Routes`» |
| `@rendermode InteractiveServer` copiado en cada página nueva | El modo una vez, en `Routes` y `HeadOutlet` de `App.razor`, si todas las páginas son interactivas; con páginas estáticas, como la del ingreso, va por instancia ([T-N4.9.1](#t-n4-9-1)) |
| Un 500 al pedir la página y «hay que reinstalar .NET» | «El mensaje dice *endpoints are not mapped*: falta `AddInteractiveServerRenderMode()` en la segunda mitad» |
| El modal de la plantilla, en inglés, tal como viene | Criterio de esta guía: un aviso en castellano, con un texto por estado, en una región activa y sin tapar la pantalla |
| «Si se corta, no pasa nada: se reconecta solo» | «Si el servidor ya no tiene el circuito (`rejected`), se pierde el estado y se recarga» |

**Antipatrones.** Creer que la página corre en el navegador porque se ve ahí; guardar en la memoria de la página algo que la persona no puede perder; dar por probado el circuito porque pasan las pruebas de bUnit, que pintan sin circuito; prometer en el aviso que no se pierde nada sin haberlo medido.

**Puntos clave.**
- Con Interactive Server el C# corre en el servidor; WebAssembly es el vecino que corre en el navegador.
- El modo necesita tres cosas: los servicios, el punto de conexión y el `@rendermode` (en la página o en `Routes`).
- La marca `<!--Blazor:{"type":"server"…` en el HTML es la prueba de que la página va a abrir un circuito.
- El estado de la página vive en la memoria del servidor; si el circuito se pierde, el estado puede perderse.
- Lo que ve la persona al cortarse la conexión lo decide la aplicación, en un elemento con el id `components-reconnect-modal`.

#### 7. Anexo

Plantilla comentada del modo en una aplicación, en los tres lugares donde se declara:

```csharp
// Program.cs, primera mitad: ¿la aplicación tiene los servicios del modo?
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Program.cs, segunda mitad: ¿tiene el punto de conexión por donde se abre el circuito?
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
```

```razor
@* App.razor: ¿el modo vale para toda la aplicación? Entonces va acá, en los dos. *@
<HeadOutlet @rendermode="InteractiveServer" />
<Routes @rendermode="InteractiveServer" />

@* Una página: ¿sólo esta página es interactiva? Entonces va en ella, y no en Routes. *@
@page "/tramos"
@rendermode InteractiveServer
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `AddInteractiveServerComponents()` | ¿Algún componente de la aplicación es interactivo en el servidor? |
| `AddInteractiveServerRenderMode()` | ¿Por dónde abre el navegador el circuito? |
| `@rendermode` en `Routes` y `HeadOutlet` | ¿Todas las páginas son interactivas? |
| `@rendermode` en la página | ¿Sólo esta página lo es? |
| El aviso con id `components-reconnect-modal` | ¿Qué ve la persona en cada estado (`show`, `retrying`, `failed`, `paused`, `rejected`, `hide`), y qué puede hacer? |

**Lista de verificación.**
- [ ] `dotnet build` da 0 errores y la página interactiva responde 200.
- [ ] El HTML de cada página interactiva trae la marca `<!--Blazor:{"type":"server"`; el de una página estática, no.
- [ ] El modo está declarado en un solo lugar: o en `Routes` y `HeadOutlet`, o en cada página que lo necesita.
- [ ] La aplicación tiene un aviso de reconexión con un texto por estado, y el texto no promete lo que no se midió.
- [ ] En un navegador, con el servidor detenido y vuelto a arrancar, el aviso aparece y desaparece (en EJ-N4.4, medido en Chromium).

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor render modes* (`MS-RM`), https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Render modes», «Enable support for interactive render modes», «Apply a render mode to the entire app», «Interactive server-side rendering», «Render mode propagation».
- Microsoft Learn, *ASP.NET Core Blazor SignalR guidance* (`MS-SR`), https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Reflect the server-side connection state in the UI», «Use session affinity».
- Microsoft Learn, *ASP.NET Core Blazor dependency injection* (`MS-DI`), https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Service lifetime», «Service injection via a top-level imports file», «Utility base component classes to manage a DI scope».
- Microsoft Learn, *ASP.NET Core Blazor static files* (`MS-SF`), https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/static-files?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Deliver assets with Map Static Assets routing endpoint conventions», «`ImportMap` component».
- Microsoft Learn, *ASP.NET Core Blazor CSS isolation* (`MS-CSS`), https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Enable CSS isolation», «CSS isolation bundling».
- Google Search Central, *Control your snippets in search results*, https://developers.google.com/search/docs/appearance/snippet (consultada el 2026-12-09): «How to prevent snippets or adjust snippet length».
- Lab-E2E.WebBlazor (repositorio público), https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`: `src/WebBlazor.HolaMundo/Program.cs` (L9, L32) y `Components/Pages/HolaMundo.razor` (L2); `src/MovilidadUrbana.Web/Components/App.razor` (L15, L23); `src/MovilidadUrbana.Web/Components/Shared/ReconnectionNotice.razor` (L5, L7).
- Lab-Documentos (repositorio público), https://github.com/hdcm-dev/Lab-Documentos: `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md`, revisión `82b2fe1` (L389).
- `Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/SALIDA.md`, `EJ-N4.2-Modo-Para-Toda-La-App/SALIDA.md` y `EJ-N4.4-Aviso-De-Reconexion/SALIDA.md` del repositorio de guías (corridas del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).

<a id="t-n4-1-2"></a>
### T-N4.1.2 Componentes Razor

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C2 · Ejemplos: EJ-N4.1 (ver [T-N4.1.1](#t-n4-1-1); aquí, la fila y sus pruebas)

#### 1. Resumen ejecutivo

**Qué se aprende.** A sacar de una página una pieza que se repite, la fila de un tramo, y convertirla en un componente que recibe el dato por parámetro y avisa por evento lo que pidió la persona, sin decidir nada por su cuenta.

**Qué se necesita.** [T-N4.1.1](#t-n4-1-1) y el ejemplo EJ-N4.1.

En una página del panel hay piezas que se repiten: la fila de un tramo, un botón con su confirmación, un aviso. Escribirlas una vez y usarlas muchas es lo que hace un componente Razor. Un componente no tiene dirección propia en el navegador: vive dentro de otro. Recibe lo que necesita mostrar desde afuera, por parámetros, y cuando la persona hace algo, no lo resuelve: avisa con un evento al componente que lo contiene, que es el que sabe qué hacer. Esta sección muestra esa pieza en el panel del caso, cómo se distingue de la página y qué la prueba sin abrir un navegador.

#### 2. Definición

Dos términos de apoyo. **Layout** es el componente que envuelve a las páginas con lo que se repite en todas (la barra, el menú); en EJ-N4.1, `Routes.razor` lo fija para todas con `DefaultLayout="typeof(Layout.MainLayout)"`, y su contenido es de [U-N4.9](#u-n4-9). **bUnit** es una biblioteca de pruebas que pinta componentes Razor en memoria, sin navegador ni circuito; se enseña en la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)).

**¿Qué pieza reutilizable recibe datos por parámetro y avisa por evento?**

**Respuesta: el componente Razor, un archivo `.razor` con HTML y C# que se usa como una etiqueta dentro de otro, `<FilaDeTramo Tramo="…" AlQuitar="…" />`.**

Resuelve escribir una vez lo que se repite y mantener la decisión en un solo lugar. El dato entra por una propiedad marcada `[Parameter]`, que pone quien usa el componente; el aviso sale por un `EventCallback<T>`, un parámetro que el que contiene al componente llena con su propio método, y que el componente invoca con `InvokeAsync`. En EJ-N4.1, `FilaDeTramo` recibe un `TramoResponse` y, cuando la persona aprieta «Quitar», avisa el `Id` del tramo; la página es la que quita (parte 4). El binding, el tercer elemento que el temario le da al tema, se nombra aquí y se enseña con los formularios: `@bind` ata un campo de entrada a un campo del componente, una variable de C# declarada en su `@code`, y lleva lo que escribe la persona a esa variable (`MS-RM`: «the value bound to the `<input>` element»); se ve en [U-N4.3](#u-n4-3). **Qué no es:**
- **La página.** La página también es un componente, pero con `@page` y una ruta propia; sin `@page` no hay ruta, y el componente sólo existe dentro de otro (lo dice el temario). `FilaDeTramo` no tiene `@page`: no hay ninguna dirección que la abra sola.
- **Un componente que decide.** Si la fila quitara el tramo del almacén, cada lugar que la use quitaría igual, aunque no deba. La fila avisa; decide quien la contiene.

**¿Qué modo toma una pieza que no declara ninguno, puesta dentro de una página?**

**Respuesta: el de quien la contiene: el modo baja por la jerarquía de componentes.**

Resuelve no declarar el modo en cada pieza. Microsoft: «Render modes propagate down the component hierarchy»; una pieza sin modo dentro de una página estática «is also rendered statically and isn't interactive», y dentro de una que define el modo, «it inherits the applied render mode» (`MS-RM`, «Render mode inheritance»). Por eso `FilaDeTramo` no lleva `@rendermode`: hereda el de `ListaDeTramos`. **Qué no es:** una pieza atada a un modo. Microsoft pide que el autor de un componente lo escriba para cualquier modo: «component authors should typically design components to support any render mode or hosting model» (`MS-RM`, «Apply a render mode to a component definition»).

**Equivalencia con React.** Si venís de React, es la misma forma: los datos entran como *props* y el padre le pasa al hijo la función que reacciona, «You can declare an event handler in a parent and pass it as a prop to a child», y «By convention, event handler props should start with `on`, followed by a capital letter» (react.dev, *Responding to Events*). Aquí el parámetro de evento se llama `AlQuitar` por la misma convención, en castellano. La diferencia es dónde corre: en este panel, el método del padre se ejecuta en el servidor.

El artefacto que deja la sección, un componente con sus parámetros y su evento, es el que usan los temas siguientes del panel: el cascarón de [U-N4.9](#u-n4-9) y los diálogos y asistentes compartidos de [U-N4.4](#u-n4-4), que son componentes con la misma forma.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La fila del tramo es un componente: la usa la lista de tramos y la podrá usar la consulta por ruta (HC-3) | C4: la superficie entra como palabra del catálogo, dentro del parámetro `TramoResponse`. C5: el código que falta en un tramo incompleto se muestra «(sin código)», sin que la fila lo invente |
| E2 | La fila del bacheo sigue la misma forma: dato por parámetro, acción por evento | Ninguno |
| E3 | No aplica: la geometría se edita desde QGIS, sin el panel | — |
| E4 | No cambia nada: los componentes viajan en el proyecto y se compilan con él | Con el SDK de `global.json` |
| E5 | Los componentes Razor también corren dentro de la app de la guía 7, con otro modelo de ejecución ([T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1)) | C2: captura MAUI |
| E6, E7 | No aplica: no deciden cómo se parte una pantalla | — |

En C1 no hay diferencia de contenido. Con C, criterio de esta guía: la especificación nombra cada componente con sus parámetros y sus eventos, y la prueba de bUnit de la parte 4 es la compuerta que el agente tiene que dejar en verde.

#### 4. Ejemplos concretos

**EJ-N4.1 (ver [T-N4.1.1](#t-n4-1-1)).** De él, aquí se usa el componente sin ruta `FilaDeTramo` y sus pruebas. La fila, completa (se escribe a mano):

```razor
@* src/EJ-N4.1.Tramos.Panel/Components/Shared/FilaDeTramo.razor *@
@* Un componente: recibe un tramo por parámetro y avisa por evento cuando la persona pide quitarlo.
   No tiene @page, así que no tiene ruta: sólo existe dentro de otro componente. *@

<tr>
    <td>@(Tramo.Codigo ?? "(sin código)")</td>
    <td>@Tramo.Superficie</td>
    <td>@Tramo.ProgresivaOrigenKm</td>
    <td>@Tramo.ProgresivaDestinoKm</td>
    <td><button type="button" class="quitar" @onclick="AvisarQuitar">Quitar</button></td>
</tr>

@code {
    /// <summary>El dato entra por parámetro: lo pone el componente que contiene a la fila.</summary>
    [Parameter, EditorRequired]
    public TramoResponse Tramo { get; set; } = default!;

    /// <summary>El evento sale hacia el que contiene a la fila. La fila no quita nada: avisa.</summary>
    [Parameter]
    public EventCallback<Guid> AlQuitar { get; set; }

    private Task AvisarQuitar() => AlQuitar.InvokeAsync(Tramo.Id);
}
```

Y la línea de la página que la usa (de `ListaDeTramos.razor`, en [T-N4.1.1](#t-n4-1-1)):

```razor
<FilaDeTramo @key="tramo.Id" Tramo="tramo" AlQuitar="QuitarTramo" />
```

`Tramo="tramo"` llena el parámetro; `AlQuitar="QuitarTramo"` le da a la fila el método de la página que se va a llamar con el `Id`. `[EditorRequired]` marca el parámetro como obligatorio para quien escribe la etiqueta; qué avisa el compilador si falta no se provocó (SIN VERIFICAR). `@key="tramo.Id"` le da a cada fila la identidad de su tramo, para que Blazor no confunda una fila con otra al quitar una del medio; su efecto no lo mide este ejemplo (SIN VERIFICAR: la página de Microsoft sobre `@key` no se consultó para esta guía). `TramoResponse` es el contrato que publica la API, con sus cinco campos (`Id`, `Codigo`, `Superficie`, `ProgresivaOrigenKm`, `ProgresivaDestinoKm`), de [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5); la fila no ve la entidad del dominio.

**Las pruebas.** Cuatro pruebas de bUnit 2.15.2 con NUnit 4.3.2, en `tests/EJ-N4.1.Tramos.Panel.Tests/ListaDeTramosTests.cs`: la página muestra 3 tramos; «Sumar» la vuelve a pintar con 4; «Quitar» en la primera fila la deja en 2 («Hay 2 tramos. Se quitó RN99990010.»); y la fila, pintada sola con un tramo y un método de prueba como `AlQuitar`, avisa el `Id` de su tramo. No se transcriben: cómo se escribe una prueba de bUnit es de [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2). La salida (`SALIDA.md`, paso 3):

```text
$ dotnet test EJ-N4.1-Pagina-Interactive-Server.slnx --no-build
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 334 ms - Tramos.Panel.Tests.dll (net10.0)
```

Lo que prueban y lo que no: bUnit pinta en memoria, así que prueba que un clic cambia el dato, que la tabla se vuelve a pintar y que la fila avisa por evento; no prueba el viaje del clic por el circuito, que en EJ-N4.1 sigue SIN VERIFICAR.

#### 5. Preguntas guía

- En la fila de un bacheo, ¿qué dato entra por parámetro y qué evento sale? ¿Quién decide qué pasa con ese evento?
  *Pista:* [T-N4.1.2, parte 2](#t-n4-1-2), la primera pregunta y su «qué no es»; la fila del tramo de la parte 4 es el modelo.
- Te pasan un componente que llama al almacén para quitar el tramo: ¿qué problema le ves si lo usan dos páginas distintas, y cómo lo cambiás?
  *Pista:* [T-N4.1.2, parte 2](#t-n4-1-2), «Un componente que decide», y la primera fila de la parte 6.
- ¿Qué layout envuelve a la página de los tramos, y en qué archivo se declara su ruta?
  *Pista:* [T-N4.1.2, parte 2](#t-n4-1-2), el término «Layout»; la ruta, en la página de EJ-N4.1 ([T-N4.1.1, parte 4](#t-n4-1-1)).
- ¿Cuándo no aplica? Cuando la pieza aparece una sola vez y no tiene nada que avisar: separarla en un componente agrega un archivo y un parámetro sin quitar ninguna repetición.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La fila recibe el almacén con `@inject` y quita el tramo ella misma | La fila recibe el tramo y avisa `AlQuitar`; la página quita |
| La fila con `@page "/fila"` «para probarla» | La fila sin ruta, probada sola con bUnit |
| El parámetro es la entidad del dominio, con todos sus campos | El parámetro es `TramoResponse`, el contrato que publica la API |
| La fila declara `@rendermode InteractiveServer` | La fila no declara modo: lo hereda de la página |

**Antipatrones.** Un componente que decide en lugar de avisar; un componente con ruta que sólo se usa adentro de otro; atar un componente a un modo de render; dar por probado el panel porque pasa bUnit.

**Puntos clave.**
- Un componente Razor recibe datos por `[Parameter]` y avisa por `EventCallback<T>`.
- La página es un componente con `@page`; sin `@page` no hay ruta.
- La pieza no decide: decide el componente que la contiene.
- El modo de render baja de la página a sus piezas.

#### 7. Anexo

Plantilla comentada de un componente sin ruta:

```razor
@* ¿Tiene ruta propia? Si se usa sólo dentro de otro, no lleva @page. *@
@* ¿Necesita un modo? No: lo hereda de quien lo contiene. *@

<…marcado que muestra el dato…>

@code {
    // ¿Qué dato necesita para mostrarse, y quién se lo da? Un parámetro por dato.
    [Parameter, EditorRequired]
    public TipoDelDato Dato { get; set; } = default!;

    // ¿Qué puede pedir la persona aquí, y quién decide qué hacer? Un evento por pedido.
    [Parameter]
    public EventCallback<TipoDelAviso> AlPedirAlgo { get; set; }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `@page` | ¿La pieza tiene que abrirse sola, con una dirección? Si no, no va |
| `[Parameter]` | ¿Qué dato necesita y quién se lo da? |
| `[EditorRequired]` | ¿Sin ese dato la pieza no tiene sentido? |
| `EventCallback<T>` | ¿Qué pidió la persona, y qué dato necesita quien decide (el `Id`, por ejemplo)? |
| El nombre del evento | ¿Empieza con «Al» y dice qué pasó, como `AlQuitar`? |

**Lista de verificación.**
- [ ] El componente no tiene `@page`, salvo que sea una página.
- [ ] Cada dato entra por un `[Parameter]`; ningún dato llega por `@inject` si lo puede dar quien lo contiene.
- [ ] Cada acción de la persona sale por un `EventCallback`; el componente no decide.
- [ ] Una prueba de bUnit pinta el componente solo, con su parámetro, y comprueba el aviso.

**Fuentes.**
- `MS-RM` (cita completa en [T-N4.1.1](#t-n4-1-1), «Fuentes»): «Render mode propagation», «Render mode inheritance», «Apply a render mode to a component definition».
- react.dev, *Responding to Events*, https://react.dev/learn/responding-to-events (consultada el 2026-12-09).
- bUnit 2.15.2, https://www.nuget.org/packages/bunit (consultada el 2026-12-08); NUnit 4.3.2, https://www.nuget.org/packages/NUnit/4.3.2 (publicada el 2024-12-28; consultada el 2026-12-09), la versión que fija `Directory.Packages.props` del repositorio de guías.
- `SALIDA.md` de EJ-N4.1 (ver [T-N4.1.1](#t-n4-1-1), «Fuentes»).

<a id="t-n4-1-3"></a>
### T-N4.1.3 Interactive Server frente a WebAssembly: dónde corre el código y cómo llega a los datos

Marca PPS: complementario (los temas que exceden la pasantía quedan como consulta) · Escenarios: E1, E2, E5 · C2 · Ejemplos: EJ-N4.22 (`Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decir, para cada modo interactivo de Blazor, dónde corre el C# de la página y cómo llega a la base: Interactive Server puede usar EF Core en su mismo proceso, con una fábrica de contextos; Interactive WebAssembly corre en el navegador y le pide los datos a una API; Auto pone la llamada detrás de una interfaz con dos implementaciones. Y por qué el panel del caso, que es Interactive Server, igual pasa por la API.

**Qué se necesita.** [T-N4.1.1](#t-n4-1-1) (el modo y el circuito), [T-N2.1.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-3) (el contexto de EF Core como unidad de trabajo) y [T-N3.1.1](Arquitectura-NET-Clean-3-API.md#t-n3-1-1) (un pedido HTTP y su respuesta).

**La pregunta:** «Si el panel pasara a WebAssembly, ¿cómo llegaría a la base?». La respuesta corta: por la API, como hoy; cambia desde dónde sale la llamada. El panel del caso ya le pide todo a la API, así que el camino a los datos es el mismo; lo que cambia es que el pedido sale del navegador y no del servidor del panel (la parte 2 dice qué trae eso).

#### 2. Definición

Tres términos de apoyo. **Fábrica de contextos** es el servicio `IDbContextFactory<T>` de EF Core: en lugar de recibir un contexto armado, la página recibe la fábrica y crea un contexto nuevo para cada operación, que descarta al terminar. **Sandbox** (caja de arena) es el encierro en que el navegador corre el código de una página: no la deja abrir archivos del equipo ni conectarse a cualquier servidor. **Auto** (Interactive Auto) es el modo que arranca como Interactive Server y, cuando el navegador ya bajó lo necesario, sigue como WebAssembly en las visitas siguientes.

**¿Dónde corre el C# de una página interactiva, y cómo llega a la base en cada modo?**

**Respuesta: en Interactive Server corre en el servidor y puede usar EF Core ahí mismo, con una fábrica; en WebAssembly corre en el navegador y le pide los datos a una API del servidor, que es la que usa EF Core; en Auto, una interfaz tapa la diferencia.**

Microsoft da la tabla de los modos: Interactive Server es «Interactive server-side rendering (interactive SSR) using Blazor Server», con lugar de render «Server»; Interactive WebAssembly, «Client-side rendering (CSR) using Blazor WebAssembly», en «Client»; Interactive Auto, «Interactive SSR using Blazor Server initially and then CSR on subsequent visits after the Blazor bundle is downloaded», en «Server, then client» (`MS-RM`, «Render modes»). Los tres empiezan con el **prerenderizado**: «Prerendering is enabled by default for interactive components» (`MS-RM`), así que, por defecto, la primera pasada la arma el servidor, también en WebAssembly: «When using the interactive WebAssembly and Auto render modes, components are prerendered by default» (`MS-API`, «Service abstractions for web API calls»). Se puede desactivar: «When using the WebAssembly render mode, you also have the option of disabling prerendering, so the components only render from the client» (`MS-API`, misma sección).

| Modo | Dónde corre el C# | Qué lo mantiene vivo | Cómo llega a los datos | Si se corta la red |
| --- | --- | --- | --- | --- |
| Interactive Server | En el servidor; al navegador sólo llegan los cambios de la página | El circuito, una conexión abierta por persona ([T-N4.1.1](#t-n4-1-1)) | Puede usar EF Core en el mismo proceso, con una fábrica de contextos; o llamar a una API | La página deja de responder: el aviso de reconexión tapa la pantalla |
| Interactive WebAssembly | En el navegador, en el runtime de .NET que bajó con la página | El propio navegador: después de la descarga no necesita conexión para reaccionar | Por HTTP, a una API del servidor; la API usa EF Core. Con el prerenderizado (activo por defecto) la página también corre una vez en el servidor: la interfaz de Auto, o el prerenderizado desactivado | La página sigue reaccionando, pero cada pedido de datos falla |
| Interactive Auto | Primero en el servidor; en las visitas siguientes, en el navegador | El circuito al principio; después, el navegador | Detrás de una interfaz: en el servidor, acceso directo; en el navegador, `HttpClient` a la API | Depende de cuál de los dos esté corriendo esa página |

**Por qué una fábrica en Interactive Server.** EF Core registra el contexto como servicio «scoped», y en Blazor del lado del servidor el «scope» dura lo que dura el circuito: «the instance is shared across components within the user's circuit», y el contexto «isn't thread safe and isn't designed for concurrent use» (`MS-EF`, «Database access»). Dos componentes de la misma pantalla que consultan a la vez comparten un contexto que no admite dos operaciones juntas. Por eso: «The recommended approach to create a new DbContext with dependencies is to use a factory» (`MS-EF`, «New DbContext instances»), con `AddDbContextFactory` en `Program.cs` y `@inject IDbContextFactory<…>` en la página.

**Por qué una API en WebAssembly.** «Blazor WebAssembly apps run in a WebAssembly sandbox that prevents most direct database connections» (`MS-EF`, nota inicial). Además, todo lo que baja al navegador lo puede leer quien lo usa: una cadena de conexión ahí sería pública. La página le pide los datos a una API; la API, en el servidor, es la que tiene la cadena de conexión y usa EF Core.

**Por qué una interfaz en Auto (y en WebAssembly con prerenderizado).** La misma página puede correr en los dos lados, así que no puede depender de uno; Microsoft lo dice de los dos modos: «components using these render modes should be designed so that they run successfully from both the client and the server» (`MS-API`, misma sección). Una página WebAssembly que sólo recibe el cliente tipado falla al prerenderizarse si el servidor no registra ese servicio. La salida: «the recommended approach is to abstract that API call behind a service interface and implement client and server versions of the service» (`MS-API`, «Service abstractions for web API calls»). La versión del cliente llama con `HttpClient`; la del servidor accede directo, y Microsoft desaconseja que el servidor se llame a sí mismo por HTTP: «Injecting an HttpClient on the server that makes calls back to the server isn't recommended, as the network request is typically unnecessary» (`MS-API`, misma sección). El ejemplo de Microsoft es `BlazorWebAppCallWebApi`.

**Qué no es:** EF Core dentro del navegador. Microsoft lo deja afuera: «Running EF Core in Blazor WebAssembly is beyond the scope of this article» (`MS-EF`). Trabajar sin conexión, en este material, es la guía 7: la app móvil guarda en el equipo con EF Core y SQLite, pero dentro del contenedor nativo, no en el sandbox del navegador ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)); los tres modelos de hospedaje (Server, WebAssembly, Hybrid) se comparan en [T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1).

**El panel del caso pasa por la API, aunque sea Interactive Server.** Podría usar EF Core directo, con fábrica; no lo hace a propósito. El panel no referencia Application, Infrastructure ni Domain: lee y escribe llamando a la API, con el cliente tipado `ClienteDeTramos` de EJ-N4.20, y el «sin permiso» que muestra es la respuesta de la API. Así hay **una sola puerta a las reglas**: la autorización y las reglas del caso se aplican en la API, para el panel y para cualquier otro cliente, y no hay un atajo que las saltee. La prueba de concepto PdC-2, «El panel pasa por la API» (`Integracion/Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/`), lo comprueba: con la API detenida, el panel no lee ni escribe. La consecuencia es la respuesta a la pregunta del tema: **pasar el panel a WebAssembly o a Auto no cambia cómo llega a los datos**; cambia dónde corre la página. Esto no contradice la advertencia de Microsoft sobre llamarse a sí mismo: en el caso, el panel y la API son dos aplicaciones distintas, y la llamada cruza de una a otra.

**Qué cambia si el panel pasa a WebAssembly.** El camino es el mismo, pero la llamada sale del navegador, y eso trae tres consecuencias. Primera: la API tiene que ser alcanzable desde el navegador de la persona, no sólo desde el servidor del panel. Segunda: si el panel se sirve desde otro origen, la API tiene que admitirlo: «Blazor WebAssembly apps are often prevented from making direct calls across origins to web APIs due to Cross-Origin Request Sharing (CORS) security» (`MS-API`, «Cross-Origin Resource Sharing (CORS)»). Tercera: la credencial con que se llama a la API pasa al navegador, donde todo lo que baja se puede leer; tiene que ser la de la persona que entró al panel, nunca una guardada en el proyecto. En archivos: cambian el modo de render del componente, el registro del `HttpClient` en `Program.cs` (que pasa al proyecto `.Client`, con la dirección de la API que ve el navegador) y, en la API, su política de CORS; el cliente tipado `ClienteDeTramos` y lo que la página hace con él no cambian.

**Cómo se decide el modo leyendo un requisito.** Tres preguntas, en este orden:
1. **¿Tiene que andar sin conexión?** Si la persona trabaja sin señal (E5, el campo), ningún modo del navegador alcanza: va la app de la guía 7. Si se tolera un corte breve sin perder lo que se está mirando, WebAssembly o Auto; si no, Interactive Server sirve (el Plan lo dice del panel: «apto para oficina, no funciona sin conexión»).
2. **¿Cuántas personas a la vez?** Cada persona en Interactive Server ocupa un circuito, con su memoria, en el servidor; con muchas, WebAssembly descarga ese trabajo en cada navegador, a cambio de una primera descarga más pesada.
3. **¿Dónde están los datos y quién guarda las reglas?** Si los datos y sus reglas viven detrás de una API (como en el caso), el modo no cambia el acceso: la página llama a la API. Si la página es una herramienta interna sin API, en el mismo servidor que la base, Interactive Server con una fábrica de contextos es lo más corto.

El artefacto que deja la sección, la tabla de los modos con su acceso a datos, es el que usa quien diseña una pantalla nueva del panel: antes de elegir un modo, ubica dónde están los datos y quién decide sobre ellos.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | El panel de carga y consulta es Interactive Server y le pide todo a la API (PdC-2); el tema explica por qué y qué pasaría con otro modo | C2: si el panel cambiara de modo, la parte que llama a la API no cambia |
| E5 | Sin señal no sirve ningún modo del navegador: la captura es la app de la guía 7, con base local ([T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1)) | C2: captura MAUI |
| E3, E4, E6, E7 | No aplica: no deciden dónde corre una pantalla | — |

En C1 no hay diferencia de contenido. Con C, criterio de esta guía: la especificación de una pantalla dice su modo y por dónde llega a los datos, y el agente no agrega una referencia del panel a Application o Infrastructure.

#### 4. Ejemplos concretos

**EJ-N4.22** (`Ejemplos/01-Clean/EJ-N4.22-Server-Frente-A-WebAssembly/`) pone los dos caminos en proyectos que compilan. Aquí, el acceso a datos de cada modo, en su forma mínima (plantillas para adaptar; los nombres son los de EJ-N4.22, salvo `ClienteDeTramos`, que es el del panel de EJ-N4.20).

Interactive Server con fábrica, en el mismo proceso que la base. En `Program.cs`:

```csharp
builder.Services.AddDbContextFactory<TramosContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Tramos")));
```

Y en la página, un contexto por operación:

```razor
@inject IDbContextFactory<TramosContext> Fabrica

@code {
    private List<Tramo> tramos = [];

    protected override async Task OnInitializedAsync()
    {
        await using var contexto = await Fabrica.CreateDbContextAsync();
        tramos = await contexto.Tramos.AsNoTracking().ToListAsync();
    }
}
```

WebAssembly sin prerenderizado (y el panel del caso, en cualquier modo): la página recibe un cliente tipado y la API es la que usa EF Core. Con el prerenderizado activo, use la forma de Auto.

```csharp
public sealed class ClienteDeTramos(HttpClient http)
{
    public Task<List<TramoResponse>?> ListarAsync() =>
        http.GetFromJsonAsync<List<TramoResponse>>("api/tramos");
}
```

Auto (y WebAssembly con prerenderizado): una interfaz y dos implementaciones, registrada una en cada proyecto.

```csharp
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoResumen>> ListarPorRutaAsync(string ruta, CancellationToken ct = default);
}

// En el proyecto .Client: va por la API.
public sealed class ConsultaDeTramosEnCliente(HttpClient http) : IConsultaDeTramos { /* GetFromJsonAsync */ }

// En el proyecto del servidor: acceso directo, sin pedido HTTP a sí mismo.
public sealed class ConsultaDeTramosEnServidor(IDbContextFactory<TramosContext> fabrica) : IConsultaDeTramos { /* fábrica */ }
```

En el caso, el servidor del panel no tiene la base: su «versión del servidor» también llama a la API, porque la API es otra aplicación.

#### 5. Preguntas guía

- Si el panel pasara a WebAssembly, ¿cómo llegaría a la base? ¿Qué archivo del panel cambiaría y cuál no?
  *Pista:* [T-N4.1.3, parte 2](#t-n4-1-3), «El panel del caso pasa por la API».
- Dos componentes de la misma página Interactive Server consultan la base a la vez con un contexto inyectado y uno falla. ¿Por qué, y qué cambiás?
  *Pista:* [T-N4.1.3, parte 2](#t-n4-1-3), «Por qué una fábrica», y la primera plantilla de la parte 4.
- Te piden una pantalla para cargar bacheos en la ruta, donde no hay señal. ¿Qué modo de Blazor elegís?
  *Pista:* [T-N4.1.3, parte 2](#t-n4-1-3), la primera pregunta de «Cómo se decide el modo»; después, [T-N13.6.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-1).
- ¿Cuándo no aplica? Cuando la página es estática (sin modo interactivo): no hay circuito ni runtime en el navegador, y los datos se leen en el servidor al armar la respuesta.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Una página Interactive Server con `@inject TramosContext` compartido por todo el circuito | `IDbContextFactory<TramosContext>` y un contexto por operación |
| Una cadena de conexión en el proyecto WebAssembly | La cadena de conexión sólo en la API; el navegador llama por HTTP |
| En Auto, la versión del servidor llama por HTTP a su propio servidor | La versión del servidor accede directo; la del cliente, por `HttpClient` |
| El panel del caso referencia Application «porque es Interactive Server y puede» | El panel llama a la API: una sola puerta a las reglas (PdC-2) |

**Antipatrones.** Elegir el modo por moda y no por el requisito; buscar EF Core «dentro del navegador» para trabajar sin conexión; abrir un atajo del panel a las reglas porque el modo lo permite.

**Puntos clave.**
- Interactive Server corre en el servidor: puede usar EF Core directo, con fábrica.
- WebAssembly corre en el sandbox del navegador: llega a los datos por una API; si se prerenderiza (por defecto), también necesita la interfaz de Auto.
- Auto pone el acceso detrás de una interfaz con dos implementaciones.
- En el caso, el panel pasa por la API en cualquier modo: cambiar el modo no cambia el acceso a datos.

#### 7. Anexo

Plantilla de decisión, para una pantalla nueva:

| Pregunta | Si la respuesta es… | Entonces |
| --- | --- | --- |
| ¿Tiene que andar sin conexión? | Sí, sin señal durante horas | App de la guía 7, no una página web |
| ¿Cuántas personas a la vez? | Muchas, con poco servidor | WebAssembly o Auto |
| ¿Dónde están los datos y sus reglas? | Detrás de una API | La página llama a la API, en cualquier modo |
| ¿Dónde están los datos y sus reglas? | En la misma aplicación, sin API | Interactive Server con fábrica de contextos |

**Lista de verificación.**
- [ ] El modo está elegido por las tres preguntas, y la elección queda escrita.
- [ ] Si la página usa EF Core en Interactive Server, recibe la fábrica, no el contexto.
- [ ] Ningún proyecto que baja al navegador tiene una cadena de conexión.
- [ ] En Auto, cada proyecto registra su implementación de la interfaz.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor render modes* (`MS-RM`), https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0 (consultada el 2026-12-21; cita completa en [T-N4.1.1](#t-n4-1-1), «Fuentes»): «Render modes», «Automatic (Auto) rendering».
- Microsoft Learn, *ASP.NET Core Blazor with Entity Framework Core (EF Core)* (`MS-EF`), https://learn.microsoft.com/en-us/aspnet/core/blazor/blazor-ef-core?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-21): nota inicial, «Database access», «New DbContext instances».
- Microsoft Learn, *Call a web API from an ASP.NET Core Blazor app* (`MS-API`), https://learn.microsoft.com/en-us/aspnet/core/blazor/call-web-api?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-21): «Service abstractions for web API calls», «Cross-Origin Resource Sharing (CORS)».
- PdC-2, «El panel pasa por la API» (`Integracion/Pruebas-De-Concepto/PdC-2-El-Panel-Pasa-Por-La-API/README.md`), y EJ-N4.20 (`Program.cs` del panel, el cliente tipado).

<a id="u-n4-9"></a>
## U-N4.9 El cascarón del panel con el sistema de diseño V2: barra superior, menú lateral y patrón de página

Marca PPS: esencial (Plan de Trabajo de la PPS, §2.3, «Compromiso», y §2.4, «Panel web») · el tema oscuro de [T-N4.9.1](#t-n4-9-1): sin fuente en el Plan

**Qué es.** Quien entra al panel a consultar un tramo o a cargar un bacheo tiene que saber, antes de buscar el dato, en qué sección está y cómo se llega a las demás. Esta unidad arma lo que queda a la vista en todas las pantallas: la barra superior, el menú lateral y la forma común de toda página. A ese conjunto se lo llama el **cascarón** del panel. Se arma componiendo las clases de una hoja de estilos propia, con la forma del sistema de diseño del panel (V2), y ninguna pantalla escribe CSS. El Plan de Trabajo de la PPS pone el panel dentro del compromiso («API y panel en contenedores con pruebas contra base real», §2.3) y lo define como «Blazor en modo Interactive Server: C# ejecutado en el servidor, conectado al navegador» (§2.4): sin navegación no se llega a zonas, rutas, tramos y bacheos. El título nombra el sistema de diseño: qué es uno, y cómo se escriben sus tokens, su tema y sus nombres de clase, se enseña en [T-N4.4.3](#t-n4-4-3) y [T-N4.4.4](#t-n4-4-4). Esta unidad usa lo mínimo de él y remite allá.

**Para quién.** El practicante, perfiles A, B y C, que va a construir el panel web Blazor Interactive Server (C2) y necesita un lugar donde poner cada pantalla nueva antes de escribirla. Los escenarios (E1 a E7) y los contextos (C1 a C5; C1 es el método, tradicional o SDD) son los del [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)). Sirve a la columna conducida: en E1 la persona de consulta (nivel 1) llega a «Tramos», y en E2 la de carga (nivel 2) llega a «Bacheos». En esta unidad la persona es todavía un usuario de ejemplo, ILUSTRATIVO: el ingreso real llega con [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3), que se lee después.

**Qué deja.** El cascarón del panel vial: una barra superior con la marca, un menú horizontal y un menú de usuario con el tema; un menú lateral de dos niveles, con el ítem activo calculado por la ruta y un cajón en pantallas angostas; y la página en cuatro zonas. Todo compuesto con clases de la hoja, sin CSS en ninguna pantalla, y probado sin navegador. Se comprueba con el punto 4 de la definición de terminado del Plan: «revisada (por los dos cuando corresponde, D.3), integrada, y el sistema levanta desde cero» (Anexo B). EJ-N4.19 ejercita la parte «integrada»: compila sin avisos, pasan sus 35 pruebas del panel, cada sección responde 200 y las seis fallas provocadas fallan donde deben. Lo corre un `dotnet run` dentro de la imagen del SDK, que no es el arranque desde cero: ese llega con [U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5), cuando el panel entra a los contenedores del caso. Se comprueba también con la prueba de identificación: frente a una pantalla del panel, el lector señala la barra, el menú, la miga, la cabecera y el rótulo, y dice qué pregunta responde cada uno (criterio de esta guía para esta unidad).

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): dónde corre el C# de la pantalla y qué es el circuito ([T-N4.1.1](#t-n4-1-1)); los componentes Razor, con sus parámetros y eventos ([T-N4.1.2](#t-n4-1-2)).
- HTML y CSS básicos: una etiqueta con sus atributos, una clase y una regla de CSS con su selector. Se dan por sabidos: ninguna unidad del temario los enseña.
- Para leer las pruebas: bUnit dibuja un componente sin navegador y le hace clic. Se aprende en [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2) (guía 2); aquí alcanza con esa frase.

**Ejemplo base: EJ-N4.19 (AC, con `SALIDA.md`: compilación, pruebas, el panel corriendo, seis fallas provocadas y un recorrido en un navegador, corridos el 2026-12-09).** Atraviesa las tres secciones del capítulo. Cada una lo nombra por su id y muestra en su parte 4 los archivos que enseña.
- **Qué demuestra.** Lo que queda a la vista en todas las pantallas del panel y cómo se llega a cada sección, sin que ninguna pantalla escriba CSS: la barra superior con la marca, el menú horizontal y el menú de usuario, con el tema; el menú lateral de dos niveles, con el ítem activo calculado por la ruta y el cajón; la página en cuatro zonas; y una hoja mínima propia en tres archivos.
- **Precondiciones.** El SDK 10.0.403 (o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`), con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías; red para el primer restore. No pide base ni navegador. Es una copia del último paso de la cadena de código de la guía 1, EJ-N3.16 (cierre de [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1)), con el prefijo cambiado: las seis capas y sus pruebas vienen iguales, y sólo crecen el panel (`src/EJ-N4.19.Tramos.Panel`) y su proyecto de pruebas (`tests/EJ-N4.19.Tramos.Panel.Tests`). El panel sigue referenciando sólo `Contracts`, como en el esqueleto de punta a punta del incremento I1 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).
- **Resultado esperado.** El de la corrida del 2026-12-09: la solución compila con 0 avisos y 0 errores (en la del 2026-12-10, con 2 avisos `NU1903` de `Microsoft.Extensions.Validation` 10.0.13 en el proyecto de pruebas del panel: una vulnerabilidad publicada del paquete fijado en `Directory.Packages.props`, no un cambio de este ejemplo, y esta guía no cambia la versión fijada); pasan 109 pruebas sin base (45 del dominio, 10 de aplicación, 17 de infraestructura, 2 de la API y 35 del panel); el panel responde 200 en sus siete rutas y 404 en `/no-existe`; las seis fallas provocadas dan código de salida 1, cada una con la prueba que la ataja.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `00047e9`.
- **Datos.** Los del conjunto de ejemplo de [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md) §3.1, escritos a mano en `Datos/DatosDeEjemplo.cs`: dos zonas, tres rutas, los tramos `RN99990020` y `RN99990030` y un bacheo. Son ILUSTRATIVOS. El cascarón todavía no llama a la API, pero los tramos ya tienen la forma de `TramoResponse`, el contrato que publica ([T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)).
- **En un navegador.** La imagen del SDK no trae navegador; el recorrido se hizo aparte, con Chromium (imagen `mcr.microsoft.com/playwright:v1.62.1-noble`), sobre el panel publicado (`SALIDA.md`, «En un navegador», con capturas en `capturas/`). Se comprobó el menú anclado a 992 px y el cajón a 991 px, el menú horizontal oculto desde 1024 px, el tema elegido después de una recarga y de la navegación mejorada, el foco visible al recorrer con Tab y el menú horizontal con el teclado. También se comprobó lo que pasa al seguir un enlace con la navegación mejorada: la barra cierra sus menús y el menú lateral mueve el ítem activo. La fuente oficial no lo garantiza: los manejadores de `LocationChanged` «are typically invoked», y pide que la lógica de la aplicación «not rely on invoking a location changing handler, as there's no guarantee of the handler executing» ([Microsoft Learn, *ASP.NET Core Blazor navigation*](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0), «Enhanced navigation and form handling»); en la corrida, corrieron. La misma corrida mostró un defecto: el botón del cajón se veía también con el menú anclado, a 1280 y a 992 px, porque en `panel.css` la regla `.icon-btn` anulaba a `.topbar__menu { display: none; }`. En la corrida del 2026-12-10, con esa regla después de `.icon-btn`, el botón se oculta a 1280 y a 992 px y aparece a 991 px ([T-N4.9.2](#t-n4-9-2)); esa corrida también cambió el modal de reconexión de la plantilla por el aviso de EJ-N4.4 y lo vio aparecer con el servidor congelado (`SALIDA.md`, «Corrida del 2026-12-10», bloque 9). Quedan SIN VERIFICAR el parpadeo del tema, que no se filmó, y lo que anuncia un lector de pantalla.

Así se reparte el trabajo entre los archivos del panel:

```mermaid
flowchart TB
  App["App.razor<br/>el documento: tema.js y las hojas en el head"] --> R["Routes.razor<br/>(de la plantilla)"]
  R --> L["MainLayout.razor<br/>estático"]
  L --> N["Navegacion.razor<br/>@rendermode InteractiveServer<br/>barra superior y menú lateral"]
  L --> W["main class=wrap<br/>@Body: la página"]
  W --> P["cada página, estática<br/>miga · cabecera · rótulo · contenido"]
  M["MapaDeNavegacion.cs<br/>grupos, secciones y rótulos"] --> N
  M --> H["Home.razor"]
  T["tokens.css · marca.css · panel.css"] -.-> N
  T -.-> P
```

**Temas.** [T-N4.9.1 Barra superior, menú horizontal, menú de usuario y tema](#t-n4-9-1) · [T-N4.9.2 Menú lateral: niveles, ítem activo y cajón](#t-n4-9-2) · [T-N4.9.3 Patrón de página](#t-n4-9-3)

<a id="t-n4-9-1"></a>
### T-N4.9.1 Barra superior, menú horizontal, menú de usuario y tema

Marca PPS: esencial (la barra y los menús, heredada de la unidad) · sin fuente en el Plan (el tema oscuro) · Escenarios: E1, E2, E4 · Ejemplos: EJ-N4.19 (AC, ver la [apertura](#u-n4-9): la barra, sus dos menús y el tema, con `SALIDA.md`; el tema guardado y el foco, comprobados en un navegador)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir una sola vez la franja que queda arriba en todas las pantallas del panel, con la marca, un menú que abre cuando la persona lo activa, con un clic, Enter o espacio (nunca sólo al pasar el mouse), y el menú de la persona, con el cambio de tema. Y a decidir qué parte del cascarón es interactiva y qué parte no.

**Qué se necesita.** [U-N4.1](#u-n4-1), HTML y CSS básicos, y el SDK o la imagen de las precondiciones de EJ-N4.19 ([apertura](#u-n4-9)).

La barra superior es lo primero que ve la persona y lo único que no cambia cuando pasa de «Tramos» a «Bacheos». Si cada página la escribiera por su cuenta, bastaría que una se olvidara del menú de usuario para que la persona quedara sin salida. Por eso la barra es un componente que usa el layout, y las páginas no la conocen. Esta sección muestra sus tres piezas y el tema, que la persona elige desde su menú y que cambia el panel entero sin que ninguna pantalla se entere. Le sirve a quien arma el panel y a quien lo revisa: cada pieza tiene una prueba que la sostiene sin abrir un navegador.

#### 2. Definición

Cuatro términos de apoyo. **Layout** (en esta guía, el cascarón) es el componente que envuelve a todas las páginas: dibuja lo común y deja un hueco, `@Body`, donde Blazor pone la página de la ruta. **Token** es una variable de CSS con nombre (`--ink`, `--primario`) que guarda un valor de diseño; las reglas usan `var(--ink)` y nunca el color escrito. **BEM** (*Block, Element, Modifier*) es una forma de nombrar clases: el bloque (`user-menu`), el elemento con dos guiones bajos (`user-menu__panel`) y la variante con dos guiones (`user-menu__item--danger`); los estados van aparte, con `is-` (`is-open`). Tokens y BEM se enseñan en [T-N4.4.4](#t-n4-4-4). **Prerenderizado** es la primera pasada de una página interactiva: el servidor la arma como HTML y la manda antes de que exista el circuito ([T-N4.1.1](#t-n4-1-1)).

**¿Qué queda a la vista en todas las pantallas del panel, y desde dónde cambia la persona de sección o de tema?**

**Respuesta: la barra superior, una franja fija arriba con la marca, el menú horizontal para cambiar de sección y el menú de usuario, donde está el tema, escrita una vez en un componente que dibuja el layout.**

Resuelve la repetición y el olvido: la marca, los menús y el lugar del cierre de sesión están en un solo archivo, `Navegacion.razor`, y `MainLayout.razor` lo pone sobre todas las páginas. En EJ-N4.19, una prueba pide seis rutas (el inicio, las cuatro secciones y el detalle de un tramo) y comprueba en cada una que llegan `header.topbar`, `aside#menu-lateral` y `main.wrap` (`CascaronTests`, seis casos en verde en `SALIDA.md`, paso 4). **Qué no es:** el menú lateral, que también queda a la vista y vive en el mismo archivo, pero no tiene el tema: ordena las secciones en grupos y marca dónde está la persona ([T-N4.9.2](#t-n4-9-2)). Tampoco es el layout, que pone la barra sobre cada página pero no la dibuja. Ni la cabecera de la página, la segunda zona del patrón de [T-N4.9.3](#t-n4-9-3), que lleva el título de cada pantalla y cambia en cada una.

**¿Cómo llega a la lista de secciones de arriba una persona que usa sólo el teclado, o un teléfono sin mouse?**

**Respuesta: con un menú horizontal que abre cuando la persona activa su botón (un clic, un toque, Enter o espacio), nunca sólo al pasar el mouse, y que cierra con otro clic, con Escape, cuando el foco sale de la lista y al navegar.**

Resuelve que una rama del menú quede inalcanzable. El temario lo pide así: «el menú horizontal abre por clic y por foco, nunca sólo por hover». Lo que no se negocia es la última parte, «nunca sólo por hover». La apertura por foco, en cambio, choca con la guía de menús desplegables del W3C, que es la fuente pública de accesibilidad: «Submenus should not open when using the tab key to navigate through the menu», porque quien usa el teclado tendría que pasar por todos los ítems del submenú para llegar al siguiente, y el submenú se cierra «when the focus leaves the submenu» ([W3C WAI, *Fly-out Menus*](https://www.w3.org/WAI/tutorials/menus/flyout/), «Keyboard Users», actualizada el 13 de abril de 2026). Criterio de esta guía: prevalece el W3C. El menú abre por activación, cierra con Escape y al salir el foco, y nunca abre sólo por hover.

En EJ-N4.19 el disparador es un `<button>` con `aria-expanded`, que dice si la lista está abierta, y `aria-controls`, que dice qué lista abre. La activación por teclado no pide código aparte: la misma página del W3C aclara que «click events are activated regardless of the input method», así que el manejador del clic sirve también para el teclado: en Chromium, Enter y Espacio abrieron la lista (`SALIDA.md`, «En un navegador», bloque 2). La prueba `El_menu_horizontal_abre_por_clic_y_no_por_foco` comprueba que el foco solo no abre la lista, que un clic la abre y otro la cierra, y que Escape la cierra; `El_menu_horizontal_cierra_cuando_el_foco_sale_de_la_lista`, que sigue abierta cuando el foco pasa del botón a uno de sus enlaces y se cierra cuando sale (`SALIDA.md`, paso 4). Si el foco vuelve a abrir la lista, la primera falla: «el foco solo no lo abre» (paso 11). El cierre espera 100 ms porque, al pasar del botón a un enlace, el navegador avisa primero que el foco salió (`focusout`) y enseguida que entró (`focusin`), y los dos avisos viajan por el circuito. En Chromium, con Tab el foco llega a «Secciones» y la lista sigue cerrada; se recorren sus cuatro enlaces sin que se cierre; el Tab siguiente la cierra; y abrir el menú de usuario también la cierra, así que las dos listas no quedan abiertas a la vez (bloques 2 y 3). **Qué no es:** un menú que se despliega con `:hover` en CSS o con un evento de mouse, que el teclado y la pantalla táctil no alcanzan. Tampoco es un menú que se abre solo al pasar con Tab.

**¿Dónde encuentra la persona, en cualquier pantalla, lo que es suyo y no de la sección que está mirando?**

**Respuesta: en el menú de usuario, un botón con su nombre que abre un panel con sus datos, el cambio de tema y el lugar del cierre de sesión.**

Resuelve que lo personal quede siempre en el mismo lugar, arriba a la derecha, separado de la navegación. En EJ-N4.19 la persona es «Usuario de ejemplo», con un correo `usuario@ejemplo.test`: ILUSTRATIVO, porque el ingreso real llega con [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3). El cierre de sesión aparece como lugar, con su rótulo, pero deshabilitado (`El_cierre_de_sesion_es_un_lugar_todavia_deshabilitado`, paso 4). Su forma real es un formulario que se envía con POST, con el botón adentro, y se arma con el ingreso, en [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3) y [U-N4.5](#u-n4-5). **Qué no es:** un enlace `<a href>` que cierra la sesión al seguirlo. Tampoco es el control de acceso: mostrar u ocultar opciones según el nivel no protege nada, y eso se trata en [U-N4.5](#u-n4-5).

**¿Cómo pasa la persona todo el panel a colores oscuros, sin que ninguna pantalla tenga que saberlo?**

**Respuesta: con un tema por atributo: `data-theme="dark"` en `<html>` redefine los tokens, y sin el atributo rige el claro; la elección se guarda en el navegador y se aplica antes de pintar.**

Resuelve que el cambio toque un solo lugar. En EJ-N4.19, `tokens.css` declara los tokens en `:root` y los redefine bajo `html[data-theme="dark"]`; `panel.css` sólo usa `var(--…)`, así que no cambia una línea.

Un archivo `tema.js` pone o saca el atributo y guarda la elección en `localStorage`, el almacén del navegador para cada sitio ([U-N4.6](#u-n4-6)). Se carga en el `<head>`, antes de las hojas, para que la página se pinte de una vez con el tema elegido: en la corrida, `tema.js` está en la línea 5 del HTML y las hojas en las líneas 7 a 10 (paso 5). En Chromium, al recargar con el tema oscuro guardado, `<html>` ya tenía `data-theme="dark"` cuando entró la primera hoja (`SALIDA.md`, «En un navegador», bloque 5). El parpadeo en sí, un cuadro claro antes del oscuro, no se filmó: SIN VERIFICAR.

Falta una pieza, la navegación mejorada de Blazor. Al seguir un enlace, Blazor pide la página nueva y la aplica sobre el documento sin recargarlo, y la fuente oficial advierte que eso «may undo dynamic changes to the DOM if the updated content isn't part of the server rendering». El atributo del tema es uno de esos cambios: el servidor manda `<html>` sin él (lo comprueba `El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio`). Por eso `tema.js` lo vuelve a aplicar en el evento que la misma fuente indica: «you can use the `enhancedload` event to listen for enhanced page updates. This allows for re-applying changes to the DOM that may have been undone by an enhanced page update» ([Microsoft Learn, *ASP.NET Core Blazor navigation*](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0), «Enhanced navigation and form handling»). En Chromium funciona: después de seguir un enlace con la navegación mejorada, el tema siguió oscuro (bloque 5). **Qué no es:** `prefers-color-scheme`, una consulta de CSS (*media feature*). MDN la describe así: «is used to detect if a user has requested light or dark color themes» ([MDN, *prefers-color-scheme*](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-color-scheme), actualizada el 10 de noviembre de 2026). Esa preferencia la decide el equipo de la persona, no un botón del panel. Tampoco es una segunda hoja de estilos oscura, que habría que mantener a la par de la primera.

**¿Qué parte del cascarón necesita el circuito, y qué parte puede ir como HTML fijo?**

**Respuesta: sólo `Navegacion`, porque abre y cierra menús y cambia el tema; el layout y las páginas quedan estáticos, y el layout declara la barra interactiva donde la usa: `<Navegacion @rendermode="InteractiveServer" />`.**

Resuelve dos cosas. La primera es que el layout no puede ser interactivo en una aplicación con un modo por página. La fuente oficial lo explica: a un componente interactivo no se le puede pasar un fragmento de contenido desde un padre estático, y agrega: «The same thing happens if you attempt to adopt interactive rendering in a layout that inherits from LayoutComponentBase, such as the app's MainLayout component, in an app that adopts per-page/component rendering». La solución es la que propone la misma página: aplicar el modo a una instancia, «use the `@rendermode` Razor directive attribute where the component is used» ([Microsoft Learn, *ASP.NET Core Blazor render modes*](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0), «Apply a render mode to a component instance» y «Child component with a serializable parameter»). `Navegacion` no recibe parámetros, así que nada tiene que viajar. La segunda es que las páginas sólo muestran, y el modo por omisión es el estático ([T-N4.1.1](#t-n4-1-1)). Además, la identidad del panel ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)) va a necesitar páginas estáticas. Aunque la barra sea interactiva, el servidor la manda ya armada, porque el prerenderizado viene activado ([T-N4.1.1](#t-n4-1-1)): por eso `curl` y las pruebas ven el menú completo sin circuito. **Qué no es:** el modo para toda la aplicación, con `<Routes @rendermode="InteractiveServer" />`, que haría interactivas también las páginas ([U-N4.1](#u-n4-1)).

El artefacto que deja esta sección es la barra de `Navegacion.razor`, con sus dos menús y el tema. La pregunta siguiente es qué hay debajo de la barra, a la izquierda: [T-N4.9.2](#t-n4-9-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La persona de consulta llega a «Tramos» desde el menú «Secciones» de la barra, en cualquier pantalla. El menú de usuario muestra quién está; en esta unidad, un usuario ILUSTRATIVO | C2: sólo el panel web Blazor Interactive Server; abrir los menús pide el circuito, y sin conexión no abren |
| E2 | La persona de carga llega a «Bacheos» por el mismo menú; la barra no cambia | C5: no aplica a la barra, que no muestra datos del caso |
| E3, E5 | No aplica: la edición desde QGIS y la captura sin señal no pasan por el panel web | — |
| E4 | La hoja, el tema y el JavaScript se sirven desde el propio panel, sin CDN (un servidor de terceros que reparte archivos comunes a muchos sitios): la demostración en otra computadora no depende de un sitio de terceros (comprobado en el HTML, paso 4) | Con el SDK de `global.json` |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a la lista no deciden la barra | — |

En C1, la barra es la misma con B o con C. Cambia por dónde entra su forma. Con B, el criterio de aceptación lo escribe el equipo, por ejemplo «se llega a Tramos en dos clics desde cualquier pantalla» (ILUSTRATIVO). Con C, el mapa de navegación de [T-N4.9.2](#t-n4-9-2) entra a la especificación, y el agente no da la barra por hecha sin las pruebas de la parte 4.

#### 4. Ejemplos concretos

**EJ-N4.19 (AC, ver la [apertura](#u-n4-9)).** De este ejemplo, la sección usa la barra, los dos menús y el tema. Se escriben a mano ocho archivos: el proyecto del panel y sus `using` comunes; el documento, `App.razor`, que viene de la plantilla y cambia el `<head>`; el JavaScript del tema; los dos archivos de tokens; el componente de la barra y el menú; y sus pruebas con bUnit, con su proyecto. `Program.cs` y `Routes.razor` son los de la plantilla, sin cambios (README del ejemplo); el aviso de reconexión es el de EJ-N4.4, en lugar del modal de la plantilla (más abajo, con los tokens). Los demás archivos escritos a mano están en la carpeta del ejemplo y se muestran en la sección que los usa, o se nombran con su ruta: `src/EJ-N4.19.Tramos.Panel/Datos/DatosDeEjemplo.cs`, los datos ILUSTRATIVOS de la apertura, y `…/Datos/Formato.cs`, que da formato a las progresivas.

El proyecto del panel, `src/EJ-N4.19.Tramos.Panel/EJ-N4.19.Tramos.Panel.csproj`. Referencia sólo a `Contracts`, como en el esqueleto de punta a punta. `RootNamespace` y `AssemblyName` le sacan el prefijo del ejemplo al espacio de nombres (`Tramos.Panel`). `BlazorDisableThrowNavigationException` cambia la forma en que Blazor informa una navegación pedida desde el servidor; este ejemplo no la ejercita, y su efecto queda SIN VERIFICAR aquí. No trae paquetes: todo lo que usa viene con el SDK web.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <ItemGroup>
    <ProjectReference Include="..\EJ-N4.19.Tramos.Contracts\EJ-N4.19.Tramos.Contracts.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Panel</RootNamespace>
    <AssemblyName>Tramos.Panel</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>
  </PropertyGroup>

</Project>
```

Los `using` comunes a todos los componentes, `src/EJ-N4.19.Tramos.Panel/Components/_Imports.razor`. Las dos últimas líneas, `Tramos.Contracts` y `Tramos.Panel.Datos`, son las que dejan a las páginas usar `TramoResponse` y los datos de ejemplo sin nombrar el espacio de nombres.

```razor
@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using static Microsoft.AspNetCore.Components.Web.RenderMode
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.JSInterop
@using Tramos.Panel
@using Tramos.Panel.Components
@using Tramos.Panel.Components.Layout
@using Tramos.Contracts
@using Tramos.Panel.Datos
```

El documento, `src/EJ-N4.19.Tramos.Panel/Components/App.razor`. Lo que cambia respecto de la plantilla es el `<head>`: `tema.js` primero y después las hojas, en orden.

```razor
<!DOCTYPE html>
<html lang="es">

<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <base href="/" />
    @* El tema va antes que las hojas: así la página se pinta una sola vez, con el tema elegido. *@
    <script src="@Assets["js/tema.js"]"></script>
    <ResourcePreloader />
    <link rel="stylesheet" href="@Assets["css/tokens.css"]" />
    <link rel="stylesheet" href="@Assets["css/marca.css"]" />
    <link rel="stylesheet" href="@Assets["css/panel.css"]" />
    <link rel="stylesheet" href="@Assets["Tramos.Panel.styles.css"]" />
    <ImportMap />
    <HeadOutlet />
</head>

<body>
    <Routes />
    @* El aviso de reconexión de EJ-N4.4 en lugar del modal de la plantilla. *@
    <AvisoDeReconexion />
    <script src="@Assets["_framework/blazor.web.js"]"></script>
</body>

</html>
```

El tema, `src/EJ-N4.19.Tramos.Panel/wwwroot/js/tema.js`. Es un script clásico y no un módulo, porque tiene que correr antes de que se pinte la página, y deja tres funciones en `window.tema` para que el componente las llame. Es la excepción a [U-N4.6](#u-n4-6), que pide módulos: un módulo se importa después del primer render, y eso es tarde para el tema.

```javascript
// El tema del panel. Claro: <html> sin atributo. Oscuro: <html data-theme="dark">.
// La elección se guarda en el navegador (localStorage) y se aplica antes de pintar:
// por eso este archivo se carga en el <head>, antes de las hojas de estilo, y no es un módulo.
window.tema = (function () {
    var CLAVE = 'tema';

    function aplicar() {
        var guardado = null;
        try { guardado = localStorage.getItem(CLAVE); } catch (e) { /* sin almacenamiento: queda el claro */ }
        if (guardado === 'oscuro') {
            document.documentElement.setAttribute('data-theme', 'dark');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }
    }

    function actual() {
        return document.documentElement.getAttribute('data-theme') === 'dark' ? 'oscuro' : 'claro';
    }

    function alternar() {
        var nuevo = actual() === 'oscuro' ? 'claro' : 'oscuro';
        try { localStorage.setItem(CLAVE, nuevo); } catch (e) { /* se aplica igual, sin recordarlo */ }
        if (nuevo === 'oscuro') {
            document.documentElement.setAttribute('data-theme', 'dark');
        } else {
            document.documentElement.removeAttribute('data-theme');
        }
        return nuevo;
    }

    return { aplicar: aplicar, actual: actual, alternar: alternar };
})();

window.tema.aplicar();

// La navegación mejorada de Blazor actualiza el documento sin recargarlo y puede dejar <html> como lo
// mandó el servidor, sin el atributo. Se vuelve a aplicar después de cada navegación.
document.addEventListener('DOMContentLoaded', function () {
    if (window.Blazor && window.Blazor.addEventListener) {
        window.Blazor.addEventListener('enhancedload', window.tema.aplicar);
    }
});
```

Los tokens, `src/EJ-N4.19.Tramos.Panel/wwwroot/css/tokens.css`, y la marca, `…/css/marca.css`. Son los dos únicos archivos del panel con colores. El aviso de reconexión es el de EJ-N4.4 que pide [T-N4.1.1](#t-n4-1-1), en lugar del modal de la plantilla: `Components/Layout/AvisoDeReconexion.razor` y su JavaScript, iguales a los de EJ-N4.4, y su hoja aislada, que toma los colores de estos tokens (`--warning`, `--warning-tint` y `--ink`). En Chromium, con el servidor congelado, el aviso aparece abajo con un solo texto, «La reconexión falló. Volvemos a intentar en 0 segundos.», en una región `status`, y se oculta al volver el circuito (`SALIDA.md`, «Corrida del 2026-12-10», bloque 9, y la captura `capturas/n4.19-10-aviso-reconectando.png`). Los valores son neutros, de ejemplo, no medidos.

```css
/* Los tokens del panel: la única fuente de color, forma, sombra y movimiento.
   Una pantalla no escribe un color: usa var(--…). El tema oscuro sólo redefine tokens.
   Valores neutros de ejemplo, no medidos. La familia de la marca está en marca.css. */
:root {
    --ink: #0d2622;   --ink-soft: #3b524e;  --muted: #71857f;
    --line: #e3eae7;  --bg: #eef3f1;        --surface: #ffffff;
    --danger: #d63a4a;  --danger-tint: #fcebed;
    --success: #16a34a; --success-tint: #dcfce7;
    --warning: #e08a16; --warning-tint: #fbf1dd;
    --radius: 20px; --radius-sm: 13px;
    --shadow-sm: 0 1px 2px rgba(13, 38, 34, .05);
    --shadow: 0 10px 30px -12px rgba(13, 38, 34, .16);
    --ease: cubic-bezier(.22, .61, .36, 1);
    --font: system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
}

/* Tema oscuro: un atributo en <html>. Sin el atributo, el claro. */
html[data-theme="dark"] {
    --ink: #e4efec;   --ink-soft: #9ab8b3;  --muted: #5a7a75;
    --line: #1a3430;  --bg: #0d1f1d;        --surface: #112320;
    --danger-tint: #2e0f13; --success-tint: #0a2014; --warning-tint: #2a1d05;
    --shadow-sm: 0 1px 3px rgba(0, 0, 0, .4);
    --shadow: 0 10px 30px -12px rgba(0, 0, 0, .65);
}
```

```css
/* La marca de la organización: el único archivo que cambia de un producto a otro.
   Valores neutros de ejemplo, no medidos. */
:root {
    --primario: #3a5a78;       --primario-deep: #2b4560;
    --primario-tint: #e6edf3;  --primario-tint-2: #f3f6f9;
}

html[data-theme="dark"] {
    --primario-tint: #162330;  --primario-tint-2: #101b26;
}
```

La barra superior y el menú lateral, `src/EJ-N4.19.Tramos.Panel/Components/Layout/Navegacion.razor`. Va entero aquí; [T-N4.9.2](#t-n4-9-2) explica su segunda mitad, el `<aside>`.

```razor
@* La barra superior y el menú lateral: lo que queda a la vista en todas las pantallas.
   Es interactivo (el layout lo declara así) porque abre y cierra menús y cambia el tema. *@
@implements IDisposable
@inject NavigationManager Nav
@inject IJSRuntime JS

<header class="topbar">
    <div class="topbar__inner">
        <button type="button" class="icon-btn topbar__menu" aria-controls="menu-lateral"
                aria-expanded="@Si(cajonAbierto)" aria-label="@(cajonAbierto ? "Cerrar menú" : "Abrir menú")"
                @onclick="AlternarCajon">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="3" y1="6" x2="21" y2="6"></line><line x1="3" y1="12" x2="21" y2="12"></line><line x1="3" y1="18" x2="21" y2="18"></line></svg>
        </button>

        <a class="brand" href="">
            <span class="brand__crest" aria-hidden="true">PV</span>
            <span>
                <span class="brand__name">Panel vial</span>
                <span class="brand__sub">Tramos y bacheos</span>
            </span>
        </a>

        <nav class="horizontal-nav" aria-label="Principal">
            <div class="@(seccionesAbierto ? "horizontal-nav__item is-open" : "horizontal-nav__item")" @onkeydown="TeclaEnSecciones"
                 @onfocusin="FocoEntraEnSecciones" @onfocusout="FocoSaleDeSecciones">
                <button type="button" class="horizontal-nav__trigger" aria-expanded="@Si(seccionesAbierto)" aria-controls="menu-secciones"
                        @onclick="AlternarSecciones">
                    Secciones
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="6 9 12 15 18 9"></polyline></svg>
                </button>
                <div class="horizontal-nav__dropdown" id="menu-secciones" hidden="@(!seccionesAbierto)">
                    @foreach (var grupo in MapaDeNavegacion.Grupos)
                    {
                        @foreach (var seccion in grupo.Secciones)
                        {
                            <a class="horizontal-nav__link" href="@seccion.Ruta">@seccion.Titulo</a>
                        }
                    }
                </div>
            </div>
        </nav>

        <div class="topbar__spacer"></div>

        @* El usuario es ILUSTRATIVO: el ingreso real llega con la autenticación. *@
        <div class="@(usuarioAbierto ? "user-menu is-open" : "user-menu")" @onkeydown="TeclaEnUsuario">
            <button type="button" class="user" aria-expanded="@Si(usuarioAbierto)" aria-controls="menu-usuario"
                    @onclick="AlternarUsuario">
                <span class="avatar" aria-hidden="true">UE</span>
                <span>Usuario de ejemplo</span>
            </button>
            <div class="user-menu__panel" id="menu-usuario" hidden="@(!usuarioAbierto)">
                <div class="user-menu__header">
                    <span class="avatar" aria-hidden="true">UE</span>
                    <div>
                        <div class="user-menu__name">Usuario de ejemplo</div>
                        <div class="user-menu__email">usuario@ejemplo.test</div>
                    </div>
                </div>
                <div class="user-menu__divider"></div>
                <button type="button" id="tema" class="user-menu__item" @onclick="AlternarTema">
                    @(temaOscuro ? "Modo claro" : "Modo oscuro")
                </button>
                <div class="user-menu__divider"></div>
                @* El lugar del cierre de sesión. Su forma real es un formulario POST con el botón adentro,
                   y se arma con el ingreso; mientras tanto, el botón está deshabilitado. *@
                <button type="button" class="user-menu__item user-menu__item--danger" disabled>Cerrar sesión</button>
            </div>
        </div>
    </div>
</header>

<aside class="@(cajonAbierto ? "sidebar is-open" : "sidebar")" id="menu-lateral">
    <nav class="sidebar__body" aria-label="Secciones">
        <NavLink class="sidebar__link" ActiveClass="is-active" href="" Match="NavLinkMatch.All">Inicio</NavLink>
        @foreach (var grupo in MapaDeNavegacion.Grupos)
        {
            var abierto = grupoAbierto == grupo.Id;
            <div class="sidebar__group">
                <button type="button" class="sidebar__toggle" aria-expanded="@Si(abierto)" aria-controls="grupo-@grupo.Id"
                        @onclick="() => AlternarGrupo(grupo.Id)">
                    <span>@grupo.Titulo</span>
                    <svg class="sidebar__caret" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="9 18 15 12 9 6"></polyline></svg>
                </button>
                <div class="sidebar__submenu" id="grupo-@grupo.Id" hidden="@(!abierto)">
                    @foreach (var seccion in grupo.Secciones)
                    {
                        <NavLink class="sidebar__link" ActiveClass="is-active" href="@seccion.Ruta">@seccion.Titulo</NavLink>
                    }
                </div>
            </div>
        }
    </nav>
</aside>

@if (cajonAbierto)
{
    <div class="sidebar__backdrop" @onclick="CerrarTodo"></div>
}

@code {
    private bool cajonAbierto;
    private bool seccionesAbierto;
    private bool focoEnSecciones;
    private bool usuarioAbierto;
    private bool temaOscuro;
    private string? grupoAbierto;

    private static readonly TimeSpan EsperaAlSalirElFoco = TimeSpan.FromMilliseconds(100);

    protected override void OnInitialized()
    {
        // El grupo de la sección actual empieza abierto: el ítem activo queda a la vista.
        grupoAbierto = MapaDeNavegacion.GrupoDe(Nav.ToBaseRelativePath(Nav.Uri));
        Nav.LocationChanged += AlNavegar;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            // El tema lo aplicó tema.js antes de pintar; aquí sólo se lee para el rótulo del botón.
            temaOscuro = await JS.InvokeAsync<string>("tema.actual") == "oscuro";
            StateHasChanged();
        }
    }

    private void AlNavegar(object? sender, LocationChangedEventArgs e)
    {
        // Al llegar a otra sección se cierra todo lo que estaba abierto, y se abre el grupo del ítem activo.
        CerrarTodo();
        grupoAbierto = MapaDeNavegacion.GrupoDe(Nav.ToBaseRelativePath(e.Location)) ?? grupoAbierto;
        InvokeAsync(StateHasChanged);
    }

    private void AlternarCajon() => cajonAbierto = !cajonAbierto;

    // Menú horizontal: abre y cierra con su botón (clic, toque, Enter o espacio), nunca por foco ni por hover.
    // También cierra con Escape, al navegar y cuando el foco sale de la lista (W3C, Fly-out Menus).
    private void AlternarSecciones() => seccionesAbierto = !seccionesAbierto;

    // Al pasar con Tab del botón a un enlace de la misma lista, el navegador avisa primero que el foco
    // salió (focusout) y enseguida que entró (focusin). Por eso el cierre espera un momento: si el foco
    // volvió a entrar, la lista sigue abierta.
    private void FocoEntraEnSecciones() => focoEnSecciones = true;

    private async Task FocoSaleDeSecciones()
    {
        focoEnSecciones = false;
        await Task.Delay(EsperaAlSalirElFoco);
        if (!focoEnSecciones)
        {
            seccionesAbierto = false;
        }
    }

    private void TeclaEnSecciones(KeyboardEventArgs e)
    {
        if (e.Key == "Escape") seccionesAbierto = false;
    }

    private void AlternarUsuario() => usuarioAbierto = !usuarioAbierto;

    private void TeclaEnUsuario(KeyboardEventArgs e)
    {
        if (e.Key == "Escape") usuarioAbierto = false;
    }

    // Acordeón: abrir un grupo cierra el otro.
    private void AlternarGrupo(string id) => grupoAbierto = grupoAbierto == id ? null : id;

    private async Task AlternarTema()
    {
        temaOscuro = await JS.InvokeAsync<string>("tema.alternar") == "oscuro";
    }

    private void CerrarTodo()
    {
        cajonAbierto = false;
        seccionesAbierto = false;
        usuarioAbierto = false;
    }

    private static string Si(bool valor) => valor ? "true" : "false";

    public void Dispose() => Nav.LocationChanged -= AlNavegar;
}
```

El proyecto de pruebas del panel, `tests/EJ-N4.19.Tramos.Panel.Tests/EJ-N4.19.Tramos.Panel.Tests.csproj`. Referencia cinco paquetes sin versión: las versiones salen del `Directory.Packages.props` de la raíz (bUnit 2.15.2, Mvc.Testing 10.0.11, NUnit 4.3.2, Test.Sdk 17.14.0 y NUnit3TestAdapter 5.0.0). Las dos últimas llevan en ese archivo su página de nuget.org; las tres primeras son las versiones de referencia del laboratorio de pruebas del temario, sin una página oficial abierta: su fuente pública queda SIN VERIFICAR.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Panel.Tests</RootNamespace>
    <AssemblyName>Tramos.Panel.Tests</AssemblyName>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <!-- Las versiones salen del Directory.Packages.props de la raíz del repo. -->
  <ItemGroup>
    <!-- Mvc.Testing levanta el panel dentro de la prueba y pide páginas, como el navegador antes de conectarse. -->
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
    <!-- bUnit dibuja un componente sin navegador y le hace clic: la guía 2 lo enseña. Trae AngleSharp, que lee el HTML. -->
    <PackageReference Include="bunit" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit3TestAdapter" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\EJ-N4.19.Tramos.Panel\EJ-N4.19.Tramos.Panel.csproj" />
  </ItemGroup>

</Project>
```

Las pruebas de la barra y del menú, `tests/EJ-N4.19.Tramos.Panel.Tests/NavegacionTests.cs`.

```csharp
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Components.Layout;

namespace Tramos.Panel.Tests;

/// <summary>
/// La barra y el menú, dibujados sin navegador (bUnit). Se hace clic, se mueve el foco y se navega,
/// y se mira el HTML que resulta. El JavaScript del tema no corre aquí: se comprueba que se lo llama.
/// </summary>
public class NavegacionTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Setup<string>("tema.actual").SetResult("claro");
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<Navegacion> Dibujar(string ruta = "/")
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(ruta);
        return ctx.Render<Navegacion>();
    }

    private static bool Oculto(IRenderedComponent<Navegacion> cut, string selector) =>
        cut.Find(selector).HasAttribute("hidden");

    [Test]
    public void El_cajon_abre_con_el_boton_y_cierra_con_el_fondo()
    {
        var cut = Dibujar();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(cut.Find(".topbar__menu").GetAttribute("aria-expanded"), Is.EqualTo("false"));

        cut.Find(".topbar__menu").Click();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Contain("is-open"));
        Assert.That(cut.Find(".topbar__menu").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find(".sidebar__backdrop").Click();
        Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(cut.FindAll(".sidebar__backdrop"), Is.Empty);
    }

    [Test]
    public void Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion()
    {
        var cut = Dibujar("/tramos");
        Assert.That(Oculto(cut, "#grupo-red-vial"), Is.False);
        Assert.That(Oculto(cut, "#grupo-activos"), Is.True);
        cut.Find(".topbar__menu").Click();

        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/bacheos");

        cut.WaitForAssertion(() =>
        {
            Assert.That(cut.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
            Assert.That(Oculto(cut, "#grupo-activos"), Is.False);
            Assert.That(Oculto(cut, "#grupo-red-vial"), Is.True);
            Assert.That(cut.Find("#menu-lateral a.is-active").TextContent.Trim(), Is.EqualTo("Bacheos"));
        });
    }

    [Test]
    public void Los_grupos_son_un_acordeon()
    {
        var cut = Dibujar("/tramos");

        cut.Find("button[aria-controls='grupo-activos']").Click();

        Assert.That(Oculto(cut, "#grupo-activos"), Is.False);
        Assert.That(Oculto(cut, "#grupo-red-vial"), Is.True, "abrir uno cierra el otro");
    }

    [Test]
    public void El_menu_horizontal_abre_por_clic_y_no_por_foco()
    {
        var cut = Dibujar();
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True);

        cut.Find(".horizontal-nav__item").FocusIn(new FocusEventArgs());   // llegar con Tab
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "el foco solo no lo abre");

        cut.Find(".horizontal-nav__trigger").Click();          // clic, toque, Enter o espacio
        Assert.That(Oculto(cut, "#menu-secciones"), Is.False, "abre por clic");
        Assert.That(cut.Find(".horizontal-nav__trigger").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find(".horizontal-nav__trigger").Click();
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "otro clic lo cierra");

        cut.Find(".horizontal-nav__trigger").Click();
        cut.Find(".horizontal-nav__item").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "Escape lo cierra");
    }

    [Test]
    public async Task El_menu_horizontal_cierra_cuando_el_foco_sale_de_la_lista()
    {
        var cut = Dibujar();
        cut.Find(".horizontal-nav__trigger").Click();

        // Tab del botón al primer enlace: el foco sale de uno y entra en otro de la misma lista.
        // Los dos eventos suben hasta la lista, que es la que los escucha.
        var salida = cut.Find(".horizontal-nav__item").FocusOutAsync(new FocusEventArgs());
        cut.Find(".horizontal-nav__item").FocusIn(new FocusEventArgs());
        await salida;
        Assert.That(Oculto(cut, "#menu-secciones"), Is.False, "el foco sigue en la lista: queda abierta");

        // Tab desde el último enlace hacia afuera: el foco sale y no vuelve a entrar.
        await cut.Find(".horizontal-nav__item").FocusOutAsync(new FocusEventArgs());
        cut.WaitForAssertion(() => Assert.That(Oculto(cut, "#menu-secciones"), Is.True, "el foco salió: se cierra"));
        Assert.That(cut.Find(".horizontal-nav__trigger").GetAttribute("aria-expanded"), Is.EqualTo("false"));
    }

    [Test]
    public void El_menu_de_usuario_abre_por_clic_y_cierra_con_Escape()
    {
        var cut = Dibujar();
        Assert.That(Oculto(cut, "#menu-usuario"), Is.True);

        cut.Find("button.user").Click();
        Assert.That(Oculto(cut, "#menu-usuario"), Is.False);
        Assert.That(cut.Find("button.user").GetAttribute("aria-expanded"), Is.EqualTo("true"));

        cut.Find(".user-menu").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.That(Oculto(cut, "#menu-usuario"), Is.True);
    }

    [Test]
    public void El_boton_de_tema_llama_a_tema_alternar_y_cambia_su_rotulo()
    {
        ctx.JSInterop.Setup<string>("tema.alternar").SetResult("oscuro");
        var cut = Dibujar();
        Assert.That(cut.Find("#tema").TextContent.Trim(), Is.EqualTo("Modo oscuro"));

        cut.Find("button.user").Click();
        cut.Find("#tema").Click();

        ctx.JSInterop.VerifyInvoke("tema.alternar");
        Assert.That(cut.Find("#tema").TextContent.Trim(), Is.EqualTo("Modo claro"));
    }

    [Test]
    public void El_cierre_de_sesion_es_un_lugar_todavia_deshabilitado()
    {
        var cut = Dibujar();

        var cerrar = cut.Find(".user-menu__item--danger");

        Assert.That(cerrar.TextContent.Trim(), Is.EqualTo("Cerrar sesión"));
        Assert.That(cerrar.HasAttribute("disabled"), Is.True);
    }
}
```

Las ocho pruebas, como salieron en la corrida (`SALIDA.md`, paso 4):

```text
  Passed Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion [212 ms]
  Passed El_boton_de_tema_llama_a_tema_alternar_y_cambia_su_rotulo [45 ms]
  Passed El_cajon_abre_con_el_boton_y_cierra_con_el_fondo [10 ms]
  Passed El_cierre_de_sesion_es_un_lugar_todavia_deshabilitado [3 ms]
  Passed El_menu_de_usuario_abre_por_clic_y_cierra_con_Escape [6 ms]
  Passed El_menu_horizontal_abre_por_clic_y_no_por_foco [18 ms]
  Passed El_menu_horizontal_cierra_cuando_el_foco_sale_de_la_lista [210 ms]
  Passed Los_grupos_son_un_acordeon [5 ms]
```

**Falla provocada: `tema.js` después de las hojas.** Se movió la línea del script debajo de la última hoja y se corrió la prueba del `<head>`. Falla y dice en qué posición quedó cada cosa (`SALIDA.md`, paso 8):

```text
 3: css/tokens.clf0n12ese.css
 4: css/marca.cj2jnv2vzc.css
 5: css/panel.pb6jlimoue.css
 6: Tramos.Panel.cyw6yd9i8u.styles.css
 tema.js en la posición 7
  Failed El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio [340 ms]
  Error Message:
     tema.js antes de toda hoja
Assert.That(hojas.All(h => h.Indice > tema), Is.True)
  Expected: True
  But was:  False
```

La prueba ve el orden. En Chromium, al recargar, el tema ya estaba puesto cuando entró la primera hoja; el parpadeo que ese orden evita no se filmó.

#### 5. Preguntas guía

- ¿Qué tiene que estar en la barra de todas las pantallas, y qué tiene que quedarse en la cabecera de cada página? Si una acción sólo sirve en «Tramos», ¿dónde va?
  *Pista:* [T-N4.9.1, parte 2](#t-n4-9-1), la primera pregunta y su «qué no es»; la cabecera, en [T-N4.9.3, parte 2](#t-n4-9-3).
- Recorré la barra de EJ-N4.19 sólo con el teclado: ¿llegás a «Bacheos»?, ¿cuántas veces apretás Tab hasta el menú de usuario?, ¿qué pasa con la lista de secciones cuando salís de ella con Tab? Con la recomendación del W3C de la parte 2, decí qué parte de `Navegacion.razor` lo hace y qué prueba lo sostiene.
  *Pista:* [T-N4.9.1, parte 2](#t-n4-9-1), la segunda pregunta, y las pruebas `El_menu_horizontal_…` de `NavegacionTests.cs` (parte 4). El recorrido con Tab se responde con la corrida de EJ-N4.19 en un navegador (`SALIDA.md`, «En un navegador», bloque 2).
- Te pasan una barra cuyo menú abre con `:hover` en CSS. ¿Qué cambiás, y qué prueba muestra que el cambio alcanza?
  *Pista:* [T-N4.9.1, parte 2](#t-n4-9-1), la segunda pregunta y su «qué no es»; la prueba, en `NavegacionTests.cs` (parte 4).
- ¿Por qué `tema.js` no es un módulo, si [U-N4.6](#u-n4-6) pide módulos? ¿Qué pasaría con el tema si se cargara en `OnAfterRenderAsync`?
  *Pista:* [T-N4.9.1, parte 4](#t-n4-9-1), el párrafo de `tema.js` y la falla provocada; el orden del `<head>`, en la cuarta pregunta de la parte 2.
- ¿Cuándo no aplica? En una aplicación de una sola pantalla, o en una pantalla sin navegación, como la de ingreso, que no lleva el cascarón. El tema oscuro no aplica si el producto no lo pide: el Plan no lo nombra, y es opcional para el compromiso.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Cada página copia su propia barra | Una sola barra, en un componente que dibuja el layout |
| La lista de secciones abre con `:hover`, o se abre sola al pasar con Tab | Abre por activación (clic, toque, Enter o espacio), como recomienda el W3C, con `aria-expanded`, y cierra con Escape y al salir el foco |
| El layout entero con `@rendermode`, o la app entera interactiva «para que ande el menú» | Sólo el componente de la barra es interactivo; las páginas quedan estáticas |
| `<html class="dark">` puesto por cada página, o una segunda hoja oscura | `data-theme="dark"` en `<html>`, que sólo redefine tokens, aplicado antes de pintar y otra vez en `enhancedload` |
| El cierre de sesión como enlace | Un botón en el menú de usuario, que se vuelve un formulario POST con el ingreso |

**Antipatrones.** Escribir un color en la barra en lugar de un token; un script del tema al final del `<body>`, que deja pintar el claro y después cambia; un menú que sólo cierra con otro clic; un usuario escrito a mano que llega al ingreso sin la marca ILUSTRATIVO; fuentes o íconos desde un CDN, que dejan sin estilo la demostración en una computadora sin red.

**Puntos clave.**
- La barra se escribe una vez y la dibuja el layout: las páginas no la conocen.
- El menú de la barra abre por activación y nunca sólo por hover; con Tab no se abre solo, y cierra al salir el foco (W3C). EJ-N4.19 lo cumple: lo miden bUnit y Chromium.
- El tema es un atributo en `<html>` que redefine tokens: ninguna pantalla cambia.
- Sólo la barra es interactiva, y el prerenderizado la manda armada.
- Lo que hace un navegador (el tema guardado, el foco, los puntos de corte) se prueba en un navegador: en EJ-N4.19, con Chromium. El parpadeo no se filmó.

#### 7. Anexo

Plantilla comentada de la barra. Cada comentario es la pregunta que completa el campo.

```razor
<header class="topbar">
    <div class="topbar__inner">
        <button type="button" class="icon-btn topbar__menu" aria-controls="menu-lateral" aria-expanded="…">
            @* ¿Con qué se abre el menú lateral cuando no hay lugar para él? (T-N4.9.2) *@
        </button>
        <a class="brand" href="">@* ¿Qué marca se ve, y adónde lleva? *@</a>
        <nav class="horizontal-nav" aria-label="Principal">
            @* ¿Qué secciones se alcanzan desde aquí, y salen del mismo mapa que el menú lateral? *@
            @* ¿Abre por clic y con el teclado? ¿Cierra con Escape y al navegar? *@
        </nav>
        <div class="topbar__spacer"></div>
        <div class="user-menu">
            @* ¿Quién es la persona? (ILUSTRATIVO hasta U-N3.3) *@
            @* ¿Dónde cambia el tema? ¿Dónde está el cierre de sesión, y con qué forma? *@
        </div>
    </div>
</header>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Marca | ¿Qué nombre ve la persona, y desde qué archivo cambia de un producto a otro (`marca.css`)? |
| Menú horizontal | ¿Qué secciones lista, y salen del mapa de navegación? ¿Cómo se abre sin mouse? |
| Menú de usuario | ¿Qué datos de la persona muestra, y de dónde salen cuando haya ingreso? |
| Tema | ¿Qué atributo cambia, quién lo guarda y cuándo se vuelve a aplicar? |
| Cierre de sesión | ¿Está a la vista? ¿Qué forma tiene hoy, y cuál cuando llegue el ingreso? |
| Modo de render | ¿Qué componente es interactivo, y dónde se le pone el modo? |

**Lista de verificación.**
- [ ] La barra está en un componente y el layout la dibuja; ninguna página la repite.
- [ ] El menú horizontal abre por activación (no por foco ni sólo por hover), cierra con Escape, al salir el foco y al navegar, y lleva `aria-expanded` y `aria-controls`.
- [ ] El tema es `data-theme="dark"` en `<html>`, `tema.js` va antes de las hojas y se vuelve a aplicar en `enhancedload`.
- [ ] Sólo `Navegacion` declara `InteractiveServer`, en el layout.
- [ ] El usuario de ejemplo y el cierre de sesión están marcados como provisorios hasta [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3).
- [ ] Lo que pide un navegador está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor navigation* (`MS-NAV`), https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Enhanced navigation and form handling».
- Microsoft Learn, *ASP.NET Core Blazor render modes*, https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Render modes», «Apply a render mode to a component instance» y «Render mode propagation».
- W3C WAI, *Fly-out Menus*, https://www.w3.org/WAI/tutorials/menus/flyout/ (actualizada el 13 de abril de 2026; consultada el 2026-12-09): «Keyboard Users».
- MDN Web Docs, *prefers-color-scheme*, https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-color-scheme (actualizada el 10 de noviembre de 2026; consultada el 2026-12-09): el primer párrafo.
- `Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/README.md` y `SALIDA.md` del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).

<a id="t-n4-9-2"></a>
### T-N4.9.2 Menú lateral: niveles, ítem activo y cajón

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N4.19 (AC, ver la [apertura](#u-n4-9): el menú lateral, el mapa de navegación y el ítem activo, con `SALIDA.md`; el cajón a 991 px y el anclado a 992 px, comprobados en un navegador)

#### 1. Resumen ejecutivo

**Qué se aprende.** A armar el menú lateral del panel en dos niveles, desde un único mapa de navegación; a dejar que el framework marque el ítem de la sección donde está la persona, a partir de la ruta; y a convertir el menú en un cajón cuando la pantalla es angosta.

**Qué se necesita.** [T-N4.9.1](#t-n4-9-1) (el menú lateral vive en el mismo componente que la barra) y [U-N4.1](#u-n4-1).

El menú lateral responde dos preguntas a la vez: adónde puede ir la persona y en qué sección está ahora. La segunda es la que más se rompe. Si el ítem marcado se escribe a mano en el layout, el menú marca siempre el mismo, y deja de decir dónde está la persona. En Blazor lo calcula el componente `NavLink`, que compara su enlace con la URL. Esta sección muestra cómo se arma el menú desde un mapa, cómo se elige la comparación correcta (la falla provocada muestra la incorrecta) y qué pasa debajo de los 992 px de ancho.

#### 2. Definición

Dos términos de apoyo. **Ruta** es la parte de la URL que elige la página (`/tramos/RN99990020`); la ruta relativa es la misma sin la barra inicial (`tramos/RN99990020`). **Punto de corte** es el ancho de pantalla a partir del cual una regla de CSS cambia la disposición; se escribe con `@media (max-width: …)`.

**¿Cómo sabe la persona, sin leer la URL, en qué sección está?**

**Respuesta: por el ítem activo del menú lateral, el que el framework marca al comparar el enlace de cada ítem con la ruta actual.**

Resuelve que el menú diga dónde está la persona en cada página, también en las que no tienen ítem propio, como el detalle de un tramo. La fuente oficial describe el componente que lo hace: «A NavLink component behaves like an `<a>` element, except it toggles an `active` CSS class based on whether its `href` matches the current URL», y con `ActiveClass` se elige otra clase ([Microsoft Learn, *ASP.NET Core Blazor navigation*](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0), «NavLink component»). En EJ-N4.19 la clase es `is-active`, la de los estados de la hoja. La comparación tiene dos opciones, y la que trae por defecto es la de prefijo: «NavLinkMatch.Prefix (*default*): The NavLink is active when it matches any prefix of the current URL»; con la otra, «NavLinkMatch.All: The NavLink is active when it matches the current URL, ignoring the query string and fragment» (misma página). Medido en EJ-N4.19, con la comparación por prefijo: en `/tramos/12` queda marcado un solo ítem, «Tramos», con `is-active` y `aria-current="page"` (`SALIDA.md`, paso 5). Ese «12» no es un código del diccionario: la página responde «No hay un tramo «12» en los datos de ejemplo.», y aun así el menú marca la sección. El atributo `aria-current="page"`, que le dice a un lector de pantalla cuál es la página actual, lo pone `NavLink` sin pedírselo. Está medido en el HTML; la página de Microsoft consultada no lo menciona. «Inicio» sí lleva `NavLinkMatch.All`, porque su enlace es `""`, y toda ruta comienza con la cadena vacía: con prefijo marcaría todas. Así lo explica `SALIDA.md`, sin una corrida que lo muestre: SIN VERIFICAR. **Qué no es:** una clase `is-active` escrita a mano sobre un ítem del layout, que marca siempre el mismo. Tampoco es la miga de pan de [T-N4.9.3](#t-n4-9-3): la miga dice el camino hasta la pantalla (Inicio / Tramos / RN99990020); el menú dice a qué sección pertenece y adónde más se puede ir.

**¿Cómo se ordenan las secciones para que la persona encuentre la suya sin leer una lista larga, y dónde se escriben una sola vez?**

**Respuesta: en dos niveles, grupo y sección, escritos en un único mapa de navegación que leen los dos menús y la página de inicio.**

Resuelve dos cosas. La agrupación: «Red vial» junta Zonas, Rutas y Tramos, y «Activos» junta Bacheos, y cada grupo se abre y se cierra como un acordeón, en el que abrir uno cierra el otro (`Los_grupos_son_un_acordeon`, paso 4). Y el lugar único: `MapaDeNavegacion.cs` tiene los grupos, las secciones, sus rutas y sus rótulos, así que una sección nueva se agrega en un archivo y aparece en el menú lateral, en el menú de la barra y en las tarjetas de inicio. El grupo del ítem activo llega abierto desde el servidor: en `/tramos/12`, `grupo-red-vial` abierto y `grupo-activos` oculto (`El_grupo_del_item_activo_llega_abierto`, paso 4). Si el grupo llegara cerrado, el ítem marcado estaría escondido. **Qué no es:** un menú de tres niveles, que esconde secciones dos clics más adentro. Tampoco son dos listas escritas a mano, una por menú, que con el tiempo dejan de coincidir.

**¿Qué hace el menú cuando la pantalla no tiene lugar para él y para la página a la vez?**

**Respuesta: se vuelve un cajón: debajo de 992 px de ancho se oculta, lo abre un botón de la barra y lo cierran el fondo oscuro o la navegación; desde 992 px queda anclado a la izquierda.**

Resuelve que en una pantalla angosta la página no quede apretada contra el menú, sin perder la navegación. En EJ-N4.19 la regla está en `panel.css`, con el punto de corte `@media (max-width: 991.98px)`. Debajo de los 1024 px se oculta además el menú horizontal de la barra, y el cajón queda como único camino. El número 992 es criterio del material: lo toma de la forma del sistema de diseño del panel, que dejó el menú anclado porque, como cajón en todos los anchos, la navegación no se veía nunca. En Chromium, a 992 px el menú está anclado y a 991 px es un cajón cerrado; a 1025 px el menú horizontal se ve y a 1024 px no (`SALIDA.md`, «En un navegador», bloque 6). El botón del cajón se oculta a 992 y a 1280 px, con el menú anclado, y aparece a 991 px: en `panel.css`, `.topbar__menu { display: none; }` va después de `.icon-btn`, que tiene la misma especificidad (`SALIDA.md`, «Corrida del 2026-12-10»; en la corrida anterior iba antes, y el botón se veía). Lo que sí está medido es el estado: el botón abre el cajón y cambia su `aria-expanded`, el fondo lo cierra, y al navegar se cierra y se abre el grupo de la sección nueva (`El_cajon_abre_con_el_boton_y_cierra_con_el_fondo` y `Al_navegar_se_cierra_el_cajon_y_se_abre_el_grupo_de_la_seccion`, paso 4). Lo de «al navegar» lo midió bUnit, que avisa el cambio de ruta con un `NavigationManager` de prueba. En un navegador, con la navegación mejorada, la fuente oficial dice que los manejadores de `LocationChanged` «are typically invoked» y que no hay garantía de que corran ([Microsoft Learn, *ASP.NET Core Blazor navigation*](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0), «Enhanced navigation and form handling»). De ese aviso dependen `AlNavegar` y el ítem activo del `NavLink`, que está dentro del componente interactivo, después de seguir un enlace. En Chromium corrieron: al seguir un enlace desde el cajón, el cajón se cerró y el ítem activo pasó a la sección nueva (bloques 4 y 7). Que corran siempre, la fuente no lo garantiza. Lo medido es el estado con que cada página llega del servidor. Sin Bootstrap (una biblioteca de CSS y JavaScript muy usada) ni JavaScript de menús: el cajón es un campo `bool` del componente y una clase `is-open`. **Qué no es:** un cajón en todos los anchos, que obliga a abrir el menú para saber dónde se está. Tampoco es un menú que se encoge hasta dejar sólo íconos sin rótulo.

```mermaid
sequenceDiagram
  participant P as Persona
  participant N as NavLink (en el servidor)
  participant H as HTML del menú
  P->>N: pide /tramos/12
  N->>N: ¿"tramos" es prefijo de "tramos/12"? sí
  N->>H: class="sidebar__link is-active" aria-current="page"
  Note over N,H: «Zonas» y «Rutas» no son prefijo: sin clase
  Note over N,H: con NavLinkMatch.All, "tramos" ≠ "tramos/12": ningún ítem activo
```

El artefacto que deja esta sección es el menú lateral, con su mapa. Lo que falta es la parte derecha, la página: [T-N4.9.3](#t-n4-9-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | En el detalle de un tramo (`/tramos/RN99990020`) el menú sigue marcando «Tramos», y la persona de consulta sabe dónde está | C2: sólo el panel web. C5: el menú no cambia con los datos; una sección sin datos se marca igual |
| E2 | «Bacheos» está en otro grupo, «Activos», que se abre solo al llegar | Ninguno |
| E3, E5 | No aplica: no pasan por el panel web | — |
| E4 | No aplica: el menú no cambia nada en la demostración desde cero; lo comprueban las mismas pruebas | — |
| E6, E7 | No aplica: no deciden la navegación del panel | — |

En C1 el menú es el mismo con B o con C. Con B, el criterio de aceptación nombra adónde se llega y en cuántos pasos («se llega a Tramos en dos clics», ILUSTRATIVO). Con C, el mapa de navegación del anexo entra a la especificación, y cada fila es una comprobación.

#### 4. Ejemplos concretos

**EJ-N4.19 (AC, ver la [apertura](#u-n4-9)).** De este ejemplo, la sección usa el menú lateral (la segunda mitad de `Navegacion.razor`, que está entera en la parte 4 de [T-N4.9.1](#t-n4-9-1)), el mapa de navegación, el layout y las pruebas que piden páginas al panel.

El layout, `src/EJ-N4.19.Tramos.Panel/Components/Layout/MainLayout.razor`. Es estático; sólo la barra lleva el modo interactivo.

```razor
@inherits LayoutComponentBase

<div class="shell">
    <Navegacion @rendermode="InteractiveServer" />

    <main class="wrap">
        @Body
    </main>
</div>

<div id="blazor-error-ui" data-nosnippet>
    Ocurrió un error que la aplicación no manejó.
    <a href="." class="reload">Recargar</a>
    <span class="dismiss">🗙</span>
</div>
```

El mapa de navegación, `src/EJ-N4.19.Tramos.Panel/Components/Layout/MapaDeNavegacion.cs`:

```csharp
namespace Tramos.Panel.Components.Layout;

/// <summary>
/// El mapa de navegación del panel: un solo lugar para las secciones y sus rótulos.
/// Lo leen el menú lateral, el menú horizontal y la página de inicio, así que una sección nueva
/// se agrega aquí y aparece en los tres.
/// </summary>
public static class MapaDeNavegacion
{
    public sealed record Seccion(string Titulo, string Ruta, string Descripcion);

    public sealed record Grupo(string Id, string Titulo, IReadOnlyList<Seccion> Secciones);

    public static readonly IReadOnlyList<Grupo> Grupos =
    [
        new("red-vial", "Red vial",
        [
            new("Zonas", "zonas", "Las zonas en que el organismo divide la red."),
            new("Rutas", "rutas", "Cada ruta, con su código y su zona."),
            new("Tramos", "tramos", "Las partes de cada ruta, entre dos progresivas."),
        ]),
        new("activos", "Activos",
        [
            new("Bacheos", "bacheos", "Los baches detectados y reparados en cada tramo."),
        ]),
    ];

    /// <summary>
    /// El grupo de la sección en la que está la persona, según la ruta relativa (por ejemplo «tramos/12»),
    /// o null si no está en ninguna (la página de inicio).
    /// </summary>
    public static string? GrupoDe(string rutaRelativa)
    {
        var primerSegmento = rutaRelativa.Split('/', '?', '#')[0];
        return Grupos.FirstOrDefault(g => g.Secciones.Any(s => string.Equals(s.Ruta, primerSegmento, StringComparison.OrdinalIgnoreCase)))?.Id;
    }
}
```

Las pruebas que piden páginas al panel, `tests/EJ-N4.19.Tramos.Panel.Tests/CascaronTests.cs`. Usan dos piezas nuevas. `WebApplicationFactory`, del paquete Mvc.Testing, es una clase que arranca el panel entero dentro de la prueba y le da un cliente HTTP para pedirle páginas. AngleSharp, una biblioteca que llega con bUnit, convierte el HTML recibido en un árbol de elementos donde se busca con selectores de CSS, como `header.topbar`. Miran lo mismo que recibe el navegador antes de conectar el circuito. Este archivo también prueba la página y el `<head>`, que son de [T-N4.9.3](#t-n4-9-3) y [T-N4.9.1](#t-n4-9-1).

```csharp
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.Panel.Tests;

/// <summary>
/// El panel corre dentro de la prueba y se le piden páginas por HTTP. Lo que se mira es el HTML que manda
/// el servidor: el mismo que recibe el navegador antes de conectar el circuito.
/// </summary>
public class CascaronTests
{
    private WebApplicationFactory<Program> fabrica = null!;
    private HttpClient cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        fabrica = new WebApplicationFactory<Program>();
        cliente = fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Bajar()
    {
        cliente.Dispose();
        fabrica.Dispose();
    }

    private async Task<IDocument> Pedir(string ruta)
    {
        var respuesta = await cliente.GetAsync(ruta);
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200), $"GET {ruta}");
        return new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
    }

    [TestCase("/")]
    [TestCase("/zonas")]
    [TestCase("/rutas")]
    [TestCase("/tramos")]
    [TestCase("/tramos/RN99990020")]
    [TestCase("/bacheos")]
    public async Task Cada_seccion_trae_la_barra_el_menu_y_la_pagina(string ruta)
    {
        var doc = await Pedir(ruta);

        Assert.That(doc.QuerySelector("header.topbar"), Is.Not.Null, "barra superior");
        Assert.That(doc.QuerySelector("aside#menu-lateral"), Is.Not.Null, "menú lateral");
        Assert.That(doc.QuerySelector("main.wrap"), Is.Not.Null, "la página");
    }

    [TestCase("/", "Inicio")]
    [TestCase("/zonas", "Zonas")]
    [TestCase("/rutas", "Rutas")]
    [TestCase("/tramos", "Tramos")]
    [TestCase("/tramos/RN99990020", "Tramos")]
    [TestCase("/tramos/12", "Tramos")]
    [TestCase("/bacheos", "Bacheos")]
    public async Task El_item_activo_sale_de_la_ruta(string ruta, string esperado)
    {
        var doc = await Pedir(ruta);

        var activos = doc.QuerySelectorAll("#menu-lateral a.is-active")
            .Select(a => $"{a.TextContent.Trim()} (aria-current={a.GetAttribute("aria-current") ?? "no"})")
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> {string.Join(", ", activos)}");

        Assert.That(activos, Is.EqualTo(new[] { $"{esperado} (aria-current=page)" }));
    }

    [TestCase("/tramos/12", "red-vial")]
    [TestCase("/bacheos", "activos")]
    public async Task El_grupo_del_item_activo_llega_abierto(string ruta, string grupo)
    {
        var doc = await Pedir(ruta);

        var abiertos = doc.QuerySelectorAll("#menu-lateral .sidebar__submenu")
            .Where(s => !s.HasAttribute("hidden"))
            .Select(s => s.Id)
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> abiertos: {string.Join(", ", abiertos)}");

        Assert.That(abiertos, Is.EqualTo(new[] { $"grupo-{grupo}" }));
    }

    [TestCase("/")]
    [TestCase("/zonas")]
    [TestCase("/rutas")]
    [TestCase("/tramos")]
    [TestCase("/tramos/RN99990020")]
    [TestCase("/tramos/12")]
    [TestCase("/bacheos")]
    public async Task La_pagina_tiene_cuatro_zonas_en_orden(string ruta)
    {
        var doc = await Pedir(ruta);

        var zonas = doc.QuerySelector("main.wrap")!.Children
            .Select(e => $"{e.LocalName}.{e.ClassList.FirstOrDefault()}")
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> {string.Join(" | ", zonas)}");

        Assert.That(zonas, Has.Length.EqualTo(4));
        Assert.That(zonas.Take(3), Is.EqualTo(new[] { "nav.crumb", "div.head", "div.section-label" }));
        Assert.That(doc.QuerySelector("main.wrap .head h1"), Is.Not.Null, "la cabecera lleva el título");
    }

    [Test]
    public async Task El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio()
    {
        var doc = await Pedir("/");

        var cabecera = doc.Head!.Children.ToList();
        var tema = cabecera.FindIndex(e => e.LocalName == "script" && (e.GetAttribute("src") ?? "").Contains("js/tema"));
        var hojas = cabecera
            .Where(e => e.LocalName == "link" && e.GetAttribute("rel") == "stylesheet")
            .Select(e => (Indice: cabecera.IndexOf(e), Href: e.GetAttribute("href")!))
            .ToList();
        foreach (var (indice, href) in hojas) TestContext.Out.WriteLine($"{indice}: {href}");
        TestContext.Out.WriteLine($"tema.js en la posición {tema}");

        Assert.That(tema, Is.GreaterThanOrEqualTo(0), "tema.js en el <head>");
        Assert.That(hojas.All(h => h.Indice > tema), "tema.js antes de toda hoja");
        Assert.That(hojas, Has.Count.GreaterThanOrEqualTo(3));
        Assert.That(hojas[0].Href, Does.Contain("css/tokens"), "primero los tokens");
        Assert.That(hojas[1].Href, Does.Contain("css/marca"), "después la marca, que pisa los de la marca");
        Assert.That(hojas[2].Href, Does.Contain("css/panel"), "al final los bloques, que sólo usan tokens");

        var externos = doc.QuerySelectorAll("[src], link[href]")
            .Select(e => e.GetAttribute("src") ?? e.GetAttribute("href")!)
            .Where(u => u.StartsWith("http:") || u.StartsWith("https:") || u.StartsWith("//"))
            .ToArray();
        Assert.That(externos, Is.Empty, "sin CDN: todo sale del panel");

        Assert.That(doc.DocumentElement.HasAttribute("data-theme"), Is.False, "el servidor manda el claro");
    }
}
```

Lo que mostró la corrida (`SALIDA.md`, pasos 4 y 5). El ítem activo de cada ruta, y el menú de `/tramos/12` tal como lo manda el servidor:

```text
/ -> Inicio (aria-current=page)
/zonas -> Zonas (aria-current=page)
/rutas -> Rutas (aria-current=page)
/tramos -> Tramos (aria-current=page)
/tramos/RN99990020 -> Tramos (aria-current=page)
/tramos/12 -> Tramos (aria-current=page)
/bacheos -> Bacheos (aria-current=page)
```

```text
$ curl -s http://127.0.0.1:5081/tramos/12 | grep -E 'sidebar__link|sidebar__submenu|crumb__here|msg-state'
<aside class="sidebar" id="menu-lateral"><nav class="sidebar__body" aria-label="Secciones"><a href="" class="sidebar__link">Inicio</a><div class="sidebar__group"><button type="button" class="sidebar__toggle" aria-expanded="true" aria-controls="grupo-red-vial">
                <div class="sidebar__submenu" id="grupo-red-vial"><a href="zonas" class="sidebar__link">Zonas</a><a href="rutas" class="sidebar__link">Rutas</a><a href="tramos" class="sidebar__link is-active" aria-current="page">Tramos</a></div></div><div clas
                <div class="sidebar__submenu" id="grupo-activos" hidden><a href="bacheos" class="sidebar__link">Bacheos</a></div></div></nav></aside><!--Blazor:{"prerenderId":"ab339666d8fa474db205a240c61c5310"}-->
    <span class="crumb__here" aria-current="page">12</span></nav>
    <span class="section-label__count"><span class="badge">datos de ejemplo</span></span></div><p class="msg-state">No hay un tramo «12» en los datos de ejemplo.</p></main></div>
[código de salida: 0]
```

La salida está recortada aquí; entera, en `SALIDA.md`, paso 5; el comentario `<!--Blazor:{"prerenderId":…}-->` muestra que el menú llegó prerenderizado.

**Falla provocada: la sección compara la ruta entera.** Se agregó `Match="NavLinkMatch.All"` a los enlaces de sección y se corrió la prueba del ítem activo (`SALIDA.md`, paso 7). `/tramos` sigue marcando «Tramos», pero en el detalle de un tramo el menú ya no dice dónde se está:

```text
/tramos -> Tramos (aria-current=page)
/tramos/RN99990020 -> 
/tramos/12 -> 
  Failed El_item_activo_sale_de_la_ruta("/tramos/RN99990020","Tramos") [19 ms]
  Error Message:
     Assert.That(activos, Is.EqualTo(new[] { $"{esperado} (aria-current=page)" }))
  Expected is <System.String[1]>, actual is <System.String[0]>
  Values differ at index [0]
  Missing:  < "Tramos (aria-current=page)" >
```

Las reglas de `panel.css` del menú lateral y del cajón (el archivo completo está en la parte 4 de [T-N4.9.3](#t-n4-9-3)):

```css
.sidebar__link.is-active { background: var(--primario-tint); font-weight: 700; }
.sidebar__backdrop { display: none; }

@media (max-width: 991.98px) {
    .shell { grid-template-columns: minmax(0, 1fr); }
    .wrap { grid-column: 1; }
    .topbar__menu { display: inline-flex; }
    .sidebar {
        position: fixed; top: 0; bottom: 0; left: 0; z-index: 1041;
        width: min(300px, 85vw); overflow-y: auto;
        transform: translateX(-100%); visibility: hidden;
        transition: transform .25s var(--ease), visibility .25s;
    }
    .sidebar.is-open { transform: none; visibility: visible; box-shadow: var(--shadow); }
    .sidebar__backdrop {
        display: block; position: fixed; inset: 0; z-index: 1040;
        background: var(--ink); opacity: .35;
    }
}
```

#### 5. Preguntas guía

- ¿Qué ítem queda marcado en `/tramos/12`? ¿Y en `/tramos/RN99990020`? ¿Qué cambia si los enlaces de sección llevan `NavLinkMatch.All`, y por qué «Inicio» sí lo lleva?
  *Pista:* [T-N4.9.2, parte 2](#t-n4-9-2), la primera pregunta (las dos comparaciones de `NavLink`), y la falla provocada de la parte 4; «Inicio», en `Navegacion.razor` ([T-N4.9.1, parte 4](#t-n4-9-1)).
- ¿Y a 800 px de ancho? ¿Dónde está el menú, cómo se abre y qué lo cierra? ¿Qué parte de tu respuesta sale de una regla de CSS y qué parte comprobaste en una pantalla?
  *Pista:* [T-N4.9.2, parte 2](#t-n4-9-2), la tercera pregunta, y las reglas de `panel.css` al final de la parte 4. Lo que se ve en pantalla se responde con la corrida de EJ-N4.19 en un navegador (`SALIDA.md`, «En un navegador», bloques 6 y 7).
- Vas a sumar la sección «Señales» al grupo «Activos» (ILUSTRATIVO): ¿qué archivo tocás, y en qué tres lugares del panel aparece?
  *Pista:* [T-N4.9.2, parte 2](#t-n4-9-2), la segunda pregunta, y `MapaDeNavegacion.cs` en la parte 4.
- Te dan un layout con `class="sidebar__link is-active"` fijo sobre «Inicio». ¿Qué prueba de EJ-N4.19 lo atrapa?
  *Pista:* [T-N4.9.2, parte 4](#t-n4-9-2), `CascaronTests.cs` y la falla provocada; la primera fila de la parte 6.
- ¿Cuándo no conviene un menú lateral? Cuando la aplicación tiene tres o cuatro secciones, que entran en la barra; en un asistente de pasos, donde el camino es lineal y un menú invita a salir a mitad ([T-N4.4.1](#t-n4-4-1)); y en la pantalla de ingreso, que no tiene adónde ir.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El ítem activo escrito a mano en el layout | `NavLink` con `ActiveClass="is-active"`, que lo calcula por la ruta y pone `aria-current="page"` |
| Las secciones con `NavLinkMatch.All`: el detalle de un tramo no marca nada | Las secciones por prefijo (lo que trae por defecto); sólo «Inicio» con `NavLinkMatch.All` |
| Dos listas de secciones, una por menú | Un `MapaDeNavegacion` que leen los dos menús y la página de inicio |
| El grupo del ítem activo llega cerrado | El grupo de la ruta actual llega abierto desde el servidor |
| Un cajón en todos los anchos | Anclado desde 992 px y cajón debajo, que se cierra al navegar |

**Antipatrones.** Un tercer nivel de menú; rótulos que el menú acorta y la miga no («Tramos» en un lado, «Trm.» en el otro); un cajón que queda abierto después de elegir una sección; un menú que depende de JavaScript de terceros para abrir y cerrar; dar por comprobado el punto de corte porque la regla de CSS existe.

**Puntos clave.**
- El ítem activo lo calcula `NavLink` por la ruta; la comparación por prefijo es la que marca la sección en sus páginas de detalle.
- Dos niveles, un solo mapa: una sección nueva se agrega en un lugar.
- El grupo del ítem activo llega abierto.
- Anclado desde 992 px, cajón debajo; medido en Chromium. El botón del cajón se oculta con el menú anclado (1280 y 992 px) y aparece a 991 px, porque en `panel.css` la regla `.topbar__menu { display: none; }` va después de `.icon-btn`.

#### 7. Anexo

Plantilla comentada del mapa de navegación. Es la actividad de la unidad y lo que entra a la especificación con C. Una fila por destino, aunque no esté en el menú. Las filas son las de EJ-N4.19.

| Destino | Rótulo del ítem | ¿En el menú? | Grupo | Si no está en el menú, cómo se llega | Miga |
| --- | --- | --- | --- | --- | --- |
| `/` | Inicio | Sí (comparación exacta) | — | también la marca de la barra | Inicio |
| `/zonas` | Zonas | Sí | Red vial | tarjeta de inicio | Inicio / Zonas |
| `/rutas` | Rutas | Sí | Red vial | tarjeta de inicio | Inicio / Rutas |
| `/tramos` | Tramos | Sí | Red vial | tarjeta de inicio | Inicio / Tramos |
| `/tramos/{Codigo}` | — | No | Red vial (marca «Tramos») | el código en la tabla de tramos | Inicio / Tramos / {Codigo} |
| `/bacheos` | Bacheos | Sí | Activos | tarjeta de inicio | Inicio / Bacheos |

| Columna | Pregunta que la completa |
| --- | --- |
| Destino | ¿Qué ruta abre la pantalla, con sus parámetros? |
| Rótulo del ítem | ¿Con qué palabra la busca la persona? ¿Es la misma en el menú, en la miga y en el título? |
| ¿En el menú? | ¿Es una sección o una pantalla dentro de una sección? Si es lo primero, ¿con qué comparación? |
| Grupo | ¿Con qué secciones la junta la persona en su cabeza? |
| Cómo se llega | Si no está en el menú, ¿desde qué pantalla y con qué control se llega? |
| Miga | ¿Qué camino ve la persona hasta ella? |

**Lista de verificación.**
- [ ] Cada destino del panel tiene su fila, también los que no están en el menú.
- [ ] El menú, la barra y la página de inicio leen el mismo mapa.
- [ ] Las secciones usan la comparación por prefijo; «Inicio», la exacta; una prueba lo comprueba en una página de detalle.
- [ ] El grupo del ítem activo llega abierto.
- [ ] El cajón abre con el botón de la barra y cierra con el fondo y al navegar (medido con bUnit y en Chromium, con la navegación mejorada).
- [ ] El punto de corte está comprobado en un navegador o declarado SIN VERIFICAR.

**Fuentes.**
- `MS-NAV` (cita completa en [T-N4.9.1](#t-n4-9-1), «Fuentes»): «NavLink component».
- `README.md` y `SALIDA.md` de EJ-N4.19 (ver [T-N4.9.1](#t-n4-9-1), «Fuentes»).

<a id="t-n4-9-3"></a>
### T-N4.9.3 Patrón de página

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2, E4 · Ejemplos: EJ-N4.19 (AC, ver la [apertura](#u-n4-9): las cuatro zonas en las siete rutas, la hoja mínima y sus cuatro pruebas, con `SALIDA.md`; el foco visible, comprobado en un navegador)

#### 1. Resumen ejecutivo

**Qué se aprende.** A armar cualquier pantalla de trabajo del panel con las mismas cuatro zonas, en el mismo orden, componiendo clases que ya existen en la hoja, y a comprobar con pruebas que ninguna pantalla escribe CSS.

**Qué se necesita.** [T-N4.9.1](#t-n4-9-1) y [T-N4.9.2](#t-n4-9-2): la página va dentro del cascarón.

El cascarón resuelve lo común a todas las pantallas; lo que queda es lo que cambia en cada una. Si cada pantalla decidiera su propia forma, la persona tendría que aprender de nuevo dónde está el título, dónde el botón y dónde los datos. El patrón de página fija cuatro zonas: la miga, la cabecera con el título y las acciones, el rótulo de la sección y el contenido. Y fija una regla del sistema de diseño del panel: una pantalla nueva no escribe CSS, compone clases. Esta sección muestra el patrón en las páginas de EJ-N4.19, la hoja que lo sostiene y las cuatro pruebas que hacen falta para que la regla se cumpla de verdad, porque una sola no alcanza.

#### 2. Definición

Dos términos de apoyo. **Miga de pan** (en inglés, *breadcrumb*) es la línea de enlaces que muestra el camino desde el inicio hasta la pantalla actual. **Hoja de estilos** es un archivo `.css` con las reglas que dan forma a las clases.

**¿Qué piezas tiene toda pantalla de trabajo del panel, y en qué orden, para que la persona sepa dónde mirar en cualquiera?**

**Respuesta: el patrón de página: cuatro zonas dentro de `<main class="wrap">`, en este orden: la miga, la cabecera con el título y las acciones, el rótulo de la sección y el contenido.**

Resuelve que cada pantalla se lea igual. La miga dice el camino (Inicio / Tramos / RN99990020) y marca el último tramo con `aria-current="page"`. La cabecera (`div.head`) lleva el título, en un `<h1>`, una bajada de una línea y las acciones de la pantalla, como «Nuevo tramo». El rótulo de la sección (`div.section-label`) nombra lo que sigue y cuenta cuántos hay. El contenido cambia de forma según la pantalla: una tabla, una ficha o un mensaje. Medido en EJ-N4.19, las siete rutas traen las cuatro zonas en orden, y sólo cambia la cuarta: `section.grid` en el inicio, `div.table-wrap` en las listas, `div.panel` en el detalle de un tramo y `p.msg-state` cuando el tramo no existe (`La_pagina_tiene_cuatro_zonas_en_orden`, `SALIDA.md`, paso 4). Las acciones van en la cabecera, deshabilitadas mientras no existe el alta: el alta de tramos llega con el ABM (alta, baja y modificación) de [U-N4.3](#u-n4-3), y la jerarquía y el estado de los botones, con [T-N4.4.6](#t-n4-4-6). **Qué no es:** el layout, que es común a todas las pantallas y dibuja la barra y el menú: la página sólo compone dentro del hueco que el layout le deja. Tampoco es la barra superior de [T-N4.9.1](#t-n4-9-1), que no cambia.

**¿Qué escribe quien arma una pantalla nueva, y qué no escribe nunca?**

**Respuesta: escribe el marcado con clases que ya están en la hoja; no escribe CSS: ni `<style>`, ni `style=`, ni un color, ni una clase que la hoja no defina, ni una regla que anule el foco visible.**

Resuelve que el panel se vea igual en todas sus pantallas y que el tema oscuro funcione en todas sin tocarlas. Un color escrito en una página no cambia con el tema, y una clase inventada es CSS que alguien va a escribir. Las reglas viven en tres archivos: los tokens, la marca y `panel.css`, con los bloques del cascarón y del patrón, que sólo usa `var(--…)`. El criterio parece fácil de comprobar, pero no lo es, y por eso vale la pena el par malo y bueno. El temario ya lo advierte: el criterio «`grep -c '<style'` = 0» «lo pasa una página con `style="color:#c00"`». EJ-N4.19 lo midió con una falla provocada: con `<h2 style="color:#c00">` en la lista de tramos, `grep -c '<style'` sigue dando 0, y lo atajan dos pruebas, la que busca `style=` y la que busca colores literales fuera de los tokens (paso 6). Una tercera prueba busca clases sin definir: en la corrida, 68 clases usadas y 75 definidas, ninguna sin definir (paso 4). La cuarta condición la pone el temario junto al color: el foco visible. Son cuatro condiciones, y en EJ-N4.19 cada una tiene su prueba (parte 4). **Qué no es:** «una página sin `<style>`», que sólo es una de las cuatro condiciones. Tampoco es la hoja aislada de un componente (`Componente.razor.css`), que Blazor permite y que la plantilla trae para el aviso de reconexión ([U-N4.1](#u-n4-1)): en este panel una pantalla no la crea, y si la crea, la prueba de colores también la lee (parte 4).

El foco visible es parte de la misma hoja: `panel.css` dibuja un contorno con `:focus-visible` en enlaces, botones y `.btn`, y ninguna regla del panel lo anula (lo sostiene `El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula`, que ataja un `outline: none` en la falla provocada 5). En Chromium, al recorrer con Tab, el botón «Secciones» y los enlaces del menú lateral muestran un contorno sólido de 2 px (`SALIDA.md`, «En un navegador», bloques 2 y 8).

```mermaid
flowchart TB
  subgraph main["main class=wrap"]
    A["1 · nav.crumb<br/>Inicio / Tramos"] --> B["2 · div.head<br/>h1 · bajada · acciones"]
    B --> C["3 · div.section-label<br/>h2 · regla · cuenta"]
    C --> D["4 · contenido<br/>tabla · ficha · mensaje · tarjetas"]
  end
```

El artefacto que deja esta sección es una pantalla que compone las cuatro zonas sin CSS propio. Con el cascarón completo, la pantalla siguiente ya puede tener datos y acciones: el flujo del alta, en [U-N4.2](#u-n4-2), y el ABM, en [U-N4.3](#u-n4-3). Antes, la guía sigue con el ingreso, en [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3), que cambia el usuario de ejemplo de la barra por uno real.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista de tramos y el detalle de un tramo tienen la misma forma; la persona de consulta encuentra el código en la misma zona en las dos | C5: si el tramo no existe, la cuarta zona es un mensaje, y las otras tres no cambian |
| E2 | La lista de bacheos sigue el mismo patrón; el alta, cuando llegue, va como acción en la cabecera | C4: no aplica al patrón; la superficie es un dato de la cuarta zona |
| E3, E5 | No aplica: no pasan por el panel web | — |
| E4 | La hoja se sirve desde el panel y las pruebas de la hoja corren sin navegador ni base: la demostración desde cero las repite | Con el SDK de `global.json` |
| E6, E7 | No aplica: no deciden la forma de la pantalla | — |

En C1 la pantalla es la misma con B o con C. Con C, criterio de esta guía: la especificación de cada pantalla nombra sus cuatro zonas y su contenido, y la tarea no se cierra sin las cuatro pruebas de la hoja en verde.

#### 4. Ejemplos concretos

**EJ-N4.19 (AC, ver la [apertura](#u-n4-9)).** De este ejemplo, la sección usa dos páginas, la hoja mínima y las pruebas de la hoja. Las otras páginas (`Home`, `ListaDeZonas`, `ListaDeRutas` y `ListaDeBacheos`) siguen la misma forma que `ListaDeTramos` y están en la carpeta del ejemplo. Ninguna se llama `Tramos.razor`, y el motivo está en el README del ejemplo: una página con ese nombre tapa el espacio de nombres `Tramos` del panel y el proyecto no compila (CS0426). La corrida que lo mostró no está en `SALIDA.md`, así que el mensaje queda SIN VERIFICAR aquí.

La lista de tramos, `src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor`:

```razor
@page "/tramos"

<PageTitle>Tramos · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Tramos</span>
</nav>

<div class="head">
    <div>
        <h1>Tramos <em>de la red</em></h1>
        <p>Cada tramo es una parte de una ruta, entre dos progresivas.</p>
    </div>
    <div class="head__actions">
        @* La acción de la pantalla va en la cabecera. El alta llega con el ABM de tramos. *@
        <button type="button" class="btn btn--primario" disabled>Nuevo tramo</button>
    </div>
</div>

<div class="section-label">
    <h2>Todos los tramos</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
    <span class="section-label__count">@DatosDeEjemplo.Tramos.Count tramos · <span class="badge">datos de ejemplo</span></span>
</div>

<div class="table-wrap">
    <table class="dtable">
        <thead>
            <tr><th scope="col">Código</th><th scope="col">Superficie</th><th scope="col">Desde</th><th scope="col">Hasta</th></tr>
        </thead>
        <tbody>
            @foreach (var tramo in DatosDeEjemplo.Tramos)
            {
                <tr>
                    <td><a href="tramos/@tramo.Codigo">@tramo.Codigo</a></td>
                    <td>@tramo.Superficie</td>
                    <td>@Formato.Km(tramo.ProgresivaOrigenKm)</td>
                    <td>@Formato.Km(tramo.ProgresivaDestinoKm)</td>
                </tr>
            }
        </tbody>
    </table>
</div>
```

El detalle de un tramo, `src/EJ-N4.19.Tramos.Panel/Components/Pages/TramoDetalle.razor`. Busca el código con la regla del diccionario (sin espacios y en mayúsculas), en los datos de ejemplo:

```razor
@page "/tramos/{Codigo}"

<PageTitle>Tramo @Codigo · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <a href="tramos">Tramos</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">@Codigo</span>
</nav>

<div class="head">
    <div>
        <h1>Tramo <em>@Codigo</em></h1>
        <p>Los datos del tramo, como los publica la API.</p>
    </div>
</div>

<div class="section-label">
    <h2>Datos</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
    <span class="section-label__count"><span class="badge">datos de ejemplo</span></span>
</div>

@if (tramo is null)
{
    <p class="msg-state">No hay un tramo «@Codigo» en los datos de ejemplo.</p>
}
else
{
    <div class="panel">
        <div class="panel__body">
            <div class="field"><div class="field__label">Código</div><div class="field__value">@tramo.Codigo</div></div>
            <div class="field"><div class="field__label">Superficie</div><div class="field__value">@tramo.Superficie</div></div>
            <div class="field"><div class="field__label">Desde</div><div class="field__value">@Formato.Km(tramo.ProgresivaOrigenKm)</div></div>
            <div class="field"><div class="field__label">Hasta</div><div class="field__value">@Formato.Km(tramo.ProgresivaDestinoKm)</div></div>
        </div>
    </div>
}

@code {
    [Parameter]
    public string Codigo { get; set; } = "";

    private TramoResponse? tramo;

    protected override void OnParametersSet() => tramo = DatosDeEjemplo.TramoPorCodigo(Codigo);
}
```

La hoja mínima, `src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css` (entera, en el repositorio de guías; aquí, sus reglas de escritura). Es la hoja del sistema de diseño que componen todas las pantallas, y la cita también [U-N4.4](#u-n4-4). Se escribe una vez, y quien arma una pantalla no la toca.

```css
/* La hoja mínima del panel: los bloques del cascarón y del patrón de página.
   Reglas: sólo var(--…) para el color (ningún literal); nombres BEM (bloque__elemento--modificador);
   los estados con is-* (is-open, is-active). Una pantalla nueva no agrega CSS: compone estas clases. */
/* … (el resto, en el archivo) */
```

Las pruebas de la hoja leen los archivos del panel con un ayudante, `tests/EJ-N4.19.Tramos.Panel.Tests/Fuentes.cs`, que busca la carpeta `src/*.Tramos.Panel` subiendo desde la de la prueba y saltea `bin` y `obj`:

```csharp
// …
/// <summary>Dónde está el código del panel, para las pruebas que leen sus archivos.</summary>
internal static class Fuentes
{
    public static DirectoryInfo Panel()
// … (el resto, en el archivo)
```

Las cuatro pruebas de la hoja, `tests/EJ-N4.19.Tramos.Panel.Tests/HojaTests.cs`.

```csharp
using System.Drawing;
using System.Text.RegularExpressions;

namespace Tramos.Panel.Tests;

/// <summary>
/// «Una pantalla nueva no escribe CSS», medido sobre los archivos del panel. Son cuatro pruebas porque
/// cada una sola deja pasar algo: sin etiqueta style puede haber un atributo style con un color;
/// sin color literal puede haber una clase inventada que no está en la hoja; y con todo eso en orden,
/// una regla puede borrar el contorno del foco.
/// </summary>
public partial class HojaTests
{
    [GeneratedRegex(@"<style|\sstyle=", RegexOptions.IgnoreCase)]
    private static partial Regex Estilo();

    [GeneratedRegex(@"#[0-9a-fA-F]{3,8}\b|\b(?:rgba?|hsla?)\(")]
    private static partial Regex ColorLiteral();

    // El valor de una declaración de CSS («propiedad: valor»), donde puede haber un color con nombre.
    [GeneratedRegex(@"(?<![\w-])[a-z-]+\s*:\s*([^;{}]+)")]
    private static partial Regex Declaracion();

    // En un componente, un color con nombre va en un atributo de SVG: fill, stroke o color.
    [GeneratedRegex(@"\b(?:fill|stroke|color)=""([a-zA-Z]+)""")]
    private static partial Regex AtributoDeColor();

    [GeneratedRegex(@"/\*.*?\*/")]
    private static partial Regex Comentario();

    [GeneratedRegex(@"[a-zA-Z]+")]
    private static partial Regex Palabra();

    [GeneratedRegex(@"\boutline(?:-style|-width)?\s*:\s*(?:none|0)\b")]
    private static partial Regex ContornoAnulado();

    [GeneratedRegex(@"\b(?:class|ActiveClass)=""([^""@]*)""")]
    private static partial Regex ClaseFija();

    [GeneratedRegex(@"\bclass=""@\((.*?)\)""")]
    private static partial Regex ClaseCalculada();

    [GeneratedRegex(@"""([a-z][a-z0-9_ -]*)""")]
    private static partial Regex Literal();

    [GeneratedRegex(@"\.(-?[_a-zA-Z][\w-]*)")]
    private static partial Regex ClaseDefinida();

    private static IEnumerable<string> Hallazgos(IEnumerable<(string Ruta, string[] Lineas)> archivos, Regex regla) =>
        archivos.SelectMany(a => a.Lineas
            .Select((linea, i) => (linea, i))
            .Where(x => regla.IsMatch(x.linea))
            .Select(x => $"{a.Ruta}:{x.i + 1}: {x.linea.Trim()}"));

    [Test]
    public void Ningun_componente_escribe_estilos()
    {
        var hallazgos = Hallazgos(Fuentes.Archivos("*.razor"), Estilo()).ToArray();
        foreach (var h in hallazgos) TestContext.Out.WriteLine(h);

        Assert.That(hallazgos, Is.Empty, "ni <style> ni style= en un componente");
    }

    // Las hojas que no son de la pantalla: los dos archivos de tokens, donde viven los colores. La hoja aislada del
    // aviso de reconexión (AvisoDeReconexion.razor.css) no está en la lista: usa var(--…), como panel.css.
    private static readonly string[] HojasConColores = ["tokens.css", "marca.css"];

    private static IEnumerable<(string Ruta, string[] Lineas)> HojasDelPanel() =>
        Fuentes.Archivos("*.css").Where(a => !HojasConColores.Contains(Path.GetFileName(a.Ruta)));

    // Un color con nombre de CSS (white, red, teal…): los mismos nombres que conoce System.Drawing.Color.
    // Quedan afuera transparent y los colores del sistema operativo (Window, Menu…).
    private static bool EsColorConNombre(string palabra)
    {
        var color = Color.FromName(palabra);
        return color.IsKnownColor && !color.IsSystemColor && color != Color.Transparent;
    }

    private static IEnumerable<string> ColoresConNombre(string ruta, string[] lineas, Regex donde) =>
        lineas.SelectMany((linea, i) => donde.Matches(Comentario().Replace(linea, ""))
            .SelectMany(m => Palabra().Matches(m.Groups[1].Value).Select(p => p.Value))
            .Where(EsColorConNombre)
            .Select(color => $"{ruta}:{i + 1}: {color}"));

    [Test]
    public void Ningun_color_literal_fuera_de_los_tokens()
    {
        // Los colores sólo están en css/tokens.css y css/marca.css. Las demás hojas (panel.css y las aisladas
        // *.razor.css) y los componentes usan var(--…): ni hexadecimal, ni rgb/hsl, ni un color con nombre.
        var hojas = HojasDelPanel().ToArray();
        var componentes = Fuentes.Archivos("*.razor").ToArray();
        TestContext.Out.WriteLine($"hojas revisadas: {string.Join(", ", hojas.Select(h => h.Ruta))}");

        var hallazgos = Hallazgos(hojas.Concat(componentes), ColorLiteral())
            .Concat(hojas.SelectMany(h => ColoresConNombre(h.Ruta, h.Lineas, Declaracion())))
            .Concat(componentes.SelectMany(c => ColoresConNombre(c.Ruta, c.Lineas, AtributoDeColor())))
            .ToArray();
        foreach (var h in hallazgos) TestContext.Out.WriteLine(h);

        Assert.That(hallazgos, Is.Empty, "un color literal no cambia con el tema");
    }

    [Test]
    public void El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula()
    {
        // panel.css dibuja el contorno del foco en enlaces y botones; ninguna hoja del panel lo borra.
        var hojas = HojasDelPanel().ToArray();
        var reglasDelFoco = hojas.SelectMany(h => h.Lineas).Where(l => l.Contains(":focus-visible")).ToArray();
        var anulados = Hallazgos(hojas, ContornoAnulado()).ToArray();
        foreach (var r in reglasDelFoco) TestContext.Out.WriteLine($"foco: {r.Trim()}");
        foreach (var a in anulados) TestContext.Out.WriteLine($"anulado: {a}");

        Assert.Multiple(() =>
        {
            Assert.That(reglasDelFoco, Has.Some.Contains("a:focus-visible"), "los enlaces muestran el foco");
            Assert.That(reglasDelFoco, Has.Some.Contains("button:focus-visible"), "los botones muestran el foco");
            Assert.That(anulados, Is.Empty, "outline: none o 0 deja a quien usa el teclado sin saber dónde está");
        });
    }

    [Test]
    public void Cada_clase_de_un_componente_esta_en_la_hoja()
    {
        var definidas = Fuentes.Archivos("*.css")
            .SelectMany(a => a.Lineas)
            .SelectMany(l => ClaseDefinida().Matches(l).Select(m => m.Groups[1].Value))
            .ToHashSet();

        var usadas = Fuentes.Archivos("*.razor")
            .SelectMany(a => a.Lineas.SelectMany(l =>
                ClaseFija().Matches(l).Select(m => m.Groups[1].Value)
                    .Concat(ClaseCalculada().Matches(l).SelectMany(m =>
                        Literal().Matches(m.Groups[1].Value).Select(x => x.Groups[1].Value)))
                    .SelectMany(v => v.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    .Select(clase => (a.Ruta, clase))))
            .ToArray();

        var faltan = usadas.Where(u => !definidas.Contains(u.clase))
            .Select(u => $"{u.Ruta}: .{u.clase}")
            .Distinct()
            .ToArray();
        TestContext.Out.WriteLine($"{usadas.Select(u => u.clase).Distinct().Count()} clases usadas; {definidas.Count} definidas en las hojas");
        foreach (var f in faltan) TestContext.Out.WriteLine($"falta: {f}");

        Assert.That(faltan, Is.Empty, "una clase que no está en la hoja es CSS que alguien va a escribir");
    }
}
```

La primera versión de estas pruebas tenía dos huecos. La de colores miraba sólo los `.razor` y `panel.css`, y buscaba colores en hexadecimal y con `rgb`/`hsl`, no los que tienen nombre, como `white` o `red`: una hoja aislada nueva con un color pasaba. Y ninguna prueba miraba el foco visible. Las de arriba los cierran. La prueba de colores lee todas las hojas del panel salvo los tokens y la marca, también la del aviso de reconexión, y reconoce los colores con nombre con la lista de `System.Drawing.Color`. La cuarta prueba pide `:focus-visible` en enlaces y botones, y ningún `outline: none` ni `outline: 0`. Dos fallas provocadas lo muestran (`SALIDA.md`, pasos 9 y 10): una hoja aislada nueva, `ListaDeTramos.razor.css`, con `h2 { color: teal; }`, y una regla que borra el contorno del foco:

```text
$ grep -rn -E '#[0-9a-fA-F]{3,8}|rgb|hsl' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor.css
[código de salida: 1]
  Failed Ningun_color_literal_fuera_de_los_tokens [75 ms]
  Error Message:
     un color literal no cambia con el tema
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor.css:1: teal" >
```

```text
  Expected: <empty>
  But was:  < "wwwroot/css/panel.css:244: .sidebar__link:focus-visible { outline: none; }" >
```

Las cuatro zonas de cada ruta (`SALIDA.md`, paso 4):

```text
/ -> nav.crumb | div.head | div.section-label | section.grid
/zonas -> nav.crumb | div.head | div.section-label | div.table-wrap
/rutas -> nav.crumb | div.head | div.section-label | div.table-wrap
/tramos -> nav.crumb | div.head | div.section-label | div.table-wrap
/tramos/RN99990020 -> nav.crumb | div.head | div.section-label | div.panel
/tramos/12 -> nav.crumb | div.head | div.section-label | p.msg-state
/bacheos -> nav.crumb | div.head | div.section-label | div.table-wrap
68 clases usadas; 75 definidas en las hojas
```

**Falla provocada: un color en un atributo `style`.** Se cambió `<h2>Todos los tramos</h2>` por `<h2 style="color:#c00">Todos los tramos</h2>` y se corrieron el `grep` y las pruebas de la hoja (`SALIDA.md`, paso 6). El `grep` no lo ve; dos pruebas sí:

```text
$ grep -c '<style' src/EJ-N4.19.Tramos.Panel/Components/Pages/ListaDeTramos.razor
0
[código de salida: 1]
  Passed Cada_clase_de_un_componente_esta_en_la_hoja [27 ms]
  Passed El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula [6 ms]
  Failed Ningun_color_literal_fuera_de_los_tokens [76 ms]
  Error Message:
     un color literal no cambia con el tema
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >
  Failed Ningun_componente_escribe_estilos [2 ms]
  Error Message:
     ni <style> ni style= en un componente
Assert.That(hallazgos, Is.Empty)
  Expected: <empty>
  But was:  < "Components/Pages/ListaDeTramos.razor:22: <h2 style="color:#c00">Todos los tramos</h2>" >
Test Run Failed.
Total tests: 4
     Passed: 2
     Failed: 2
```

El código de salida 1 del `grep` no es un error: `grep -c` devuelve 1 cuando cuenta cero coincidencias.

**Cómo se corre** (desde la carpeta del ejemplo; las órdenes y la forma de abrir el contenedor están en `SALIDA.md`):

```bash
dotnet test EJ-N4.19-Cascaron-Panel.slnx --filter "Category!=Base"
dotnet run --project src/EJ-N4.19.Tramos.Panel --urls http://127.0.0.1:5081
# en otra terminal:
curl -s http://127.0.0.1:5081/tramos/12 | grep sidebar__link
```

#### 5. Preguntas guía

- Armá la pantalla «Señales» (ILUSTRATIVO) con las cuatro zonas: ¿qué clases usás en cada una, y cuántas reglas de CSS nuevas escribiste? Si la respuesta no es cero, ¿qué faltaba en la hoja, y a quién se lo pedís?
  *Pista:* [T-N4.9.3, parte 2](#t-n4-9-3), las dos preguntas; `ListaDeTramos.razor` (parte 4) es el modelo, y `HojaTests.cs` lo mide con las órdenes de «Cómo se corre».
- Te dan una página que pasa `grep -c '<style'` = 0. ¿Qué dos cosas más mirás antes de aceptarla, y con qué prueba?
  *Pista:* [T-N4.9.3, parte 2](#t-n4-9-3), la segunda pregunta, y la falla provocada del atributo `style` en la parte 4.
- ¿Qué va en la cabecera y qué en el rótulo de la sección? ¿Dónde va el botón «Nuevo tramo», y por qué está deshabilitado en EJ-N4.19?
  *Pista:* [T-N4.9.3, parte 2](#t-n4-9-3), la primera pregunta.
- En el detalle de un tramo que no existe, ¿qué cambia del patrón, y qué no?
  *Pista:* `TramoDetalle.razor` y las cuatro zonas de cada ruta, en [T-N4.9.3, parte 4](#t-n4-9-3); la fila E1 de la parte 3.
- ¿Cuándo no aplica? En la pantalla de ingreso, que no lleva el cascarón (las de error de EJ-N4.19 sí lo llevan: `NotFound.razor` usa el layout y las cuatro zonas, y `Error.razor` también arma las cuatro); en un diálogo, que vive encima de la página ([T-N4.4.2](#t-n4-4-2)); y en un componente compartido, que no es una pantalla y no lleva miga.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `<h2 style="color:#c00">` «porque es un solo título» | `<h2>` dentro de `div.section-label`, con el color que da la hoja |
| La regla «sin `<style>`», comprobada con un `grep` | Cuatro condiciones, cada una con su prueba: ningún `<style>` ni `style=`, ningún color literal fuera de los tokens (también en las hojas aisladas y con nombre), ninguna clase sin definir y el foco visible sin anular (en EJ-N4.19, las cuatro, cada una con su falla provocada) |
| Cada pantalla con su orden: el título abajo de la tabla, las acciones al pie | Las cuatro zonas en orden en todas, comprobadas en cada ruta |
| Una clase nueva en la página que nadie define (`class="titulo-rojo"`) | Una clase de la hoja; si falta, se agrega a la hoja, con su token |

**Antipatrones.** Un `<style>` en la página «para un caso puntual»; colores escritos en `panel.css` en lugar de tokens; una miga que no coincide con el menú; acciones repartidas entre la cabecera y la tabla; una pantalla que anula el foco con `outline: none`; dar la regla por cumplida porque una sola prueba pasa.

**Puntos clave.**
- Toda pantalla de trabajo tiene cuatro zonas, en orden: miga, cabecera, rótulo de la sección y contenido.
- La página compone clases; el layout pone el resto.
- «Sin CSS en la pantalla» son cuatro condiciones, y cada una necesita su prueba: una sola deja pasar algo. En EJ-N4.19, las cuatro tienen prueba.
- La hoja se escribe una vez, con tokens; el foco visible es parte de ella.

#### 7. Anexo

Plantilla comentada de una pantalla del panel. Cada comentario es la pregunta que completa la zona.

```razor
@page "/<ruta>"

<PageTitle><Sección> · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    @* 1 · ¿Qué camino hay desde el inicio? ¿Coincide con el mapa de navegación? *@
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page"><Sección></span>
</nav>

<div class="head">
    <div>
        <h1><Título> <em><resalte></em></h1>     @* 2 · ¿Cómo se llama la pantalla, con la palabra del menú? *@
        <p><Bajada de una línea></p>            @* ¿Qué hace la persona aquí? *@
    </div>
    <div class="head__actions">
        @* ¿Qué acción principal tiene la pantalla? ¿Está disponible ya, o llega con otro tema? *@
    </div>
</div>

<div class="section-label">
    <h2><Qué se lista></h2>                      @* 3 · ¿Qué nombra lo que sigue? *@
    <span class="section-label__rule" aria-hidden="true"></span>
    <span class="section-label__count"><cuántos></span>
</div>

@* 4 · ¿Tabla, ficha, tarjetas o mensaje? ¿Qué se ve si no hay datos? *@
```

| Zona | Clase | Pregunta que la completa |
| --- | --- | --- |
| Miga | `nav.crumb` | ¿Cuál es el camino, y qué lleva `aria-current="page"`? |
| Cabecera | `div.head` | ¿Qué título, qué bajada y qué acciones? |
| Rótulo de sección | `div.section-label` | ¿Qué nombra el contenido, y cuántos hay? |
| Contenido | `div.table-wrap`, `div.panel`, `section.grid` o `p.msg-state` | ¿Qué forma tiene el dato, y qué se muestra si falta? |

**Lista de verificación.**
- [ ] La pantalla tiene las cuatro zonas, en orden, dentro de `<main class="wrap">`.
- [ ] El título usa la palabra del menú y de la miga.
- [ ] Ningún `<style>`, ningún `style=`, ningún color literal (tampoco en un `*.razor.css` ni con nombre), ninguna clase sin definir y ningún `outline: none`: cada condición con su prueba en verde.
- [ ] Las acciones están en la cabecera; las que todavía no existen, deshabilitadas y explicadas.
- [ ] Si el dato no existe, la cuarta zona lo dice y las otras tres no cambian.
- [ ] El foco visible está comprobado en un navegador o declarado SIN VERIFICAR.

**Fuentes.**
- `README.md` y `SALIDA.md` de EJ-N4.19 (ver [T-N4.9.1](#t-n4-9-1), «Fuentes»).
- `Directory.Packages.props` del repositorio de guías, con las versiones de bUnit, Mvc.Testing, NUnit y Test.Sdk y sus fuentes.

<a id="u-n4-2"></a>
## U-N4.2 Flujo e inventario de estados

Marca PPS: esencial

**Qué es.** El panel ya tiene su cascarón ([U-N4.9](#u-n4-9)) y sabe mostrar tramos ([U-N4.1](#u-n4-1)); ahora la persona de carga tiene que poder dar de alta uno. Antes de escribir la pantalla hay que saber qué le puede pasar a esa persona: que la API diga que sí, que rechace un dato, que no responda, que diga que no tiene permiso. Esta unidad enseña a escribir eso como un **flujo de usuario** en un diagrama, a declarar los **estados** por los que pasa la pantalla y a redactar el **mensaje de error** que lee la persona en cada rama. Cómo se carga y se corrige un dato con un formulario, y dónde vive la regla que lo rechaza, es de [U-N4.3](#u-n4-3); aquí el formulario se usa sin enseñarlo.

**Para quién.** El practicante (perfiles A, B y C) que arma el panel del caso, para el alta del tramo (E1) y, con la misma forma, la del bacheo (E2), cuando un dato llega incompleto o fuera del diccionario (C5). Los escenarios E1 a E7 y los contextos C1 a C5 están definidos en el marco de referencia ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) y [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** Escribir en mermaid el flujo `FLU-ALTA-TRAMO` del alta de un tramo, con una rama por cada respuesta de la API, su tabla de estados y el texto de cada error, y una pantalla que los cumple rama por rama. Se comprueba con el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero»: un compañero toma la historia HC-2 de `Caso-De-Estudio.md`, recorre cada criterio en el flujo y encuentra la prueba que lo cubre. Y el flujo tiene al menos una rama de error por cada regla del alta que decide el centro (criterio de evaluación del núcleo N4).

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): una página con ruta, el circuito y qué pasa cuando se corta.
- [U-N4.9](#u-n4-9) (guía 1, el cascarón del panel): el ejemplo de este capítulo es una copia del cascarón con el alta sumada.
- [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3) (guía 1, «Validación, códigos y ProblemDetails»): qué quieren decir 201, 400 y 422, y el cuerpo de error estándar.
- La historia HC-2 y sus criterios «dado, cuando, entonces»: se dan hechos en `Caso-De-Estudio.md`; se aprenden en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Leer una prueba con bUnit: se da hecho en las pruebas del ejemplo; se aprende en la guía 2, [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2).
- Correr un contenedor: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno).

**Ejemplo base: EJ-N4.10 (AC), el flujo del alta de un tramo.** Lo usan las tres secciones; cada una muestra la parte que le toca.
- **Qué demuestra.** El alta de un tramo desde el panel con todas sus ramas: el flujo y la tabla de estados en `FLU-ALTA-TRAMO.md`, la pantalla `/tramos/nuevo` que pasa a un estado según lo que responde la API (201, 400, 422, 401 o 403, 5xx, o nada), y un mensaje por rama que dice qué pasó y qué hacer.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; para las pruebas con base y con la API, `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído con `docker image inspect` el 2026-12-09). Es la solución completa: una copia de EJ-N4.19, el cascarón, que parte de EJ-N3.16, el último paso de la cadena de la guía 1, con el prefijo cambiado y el alta sumada. Esta cadena va sin identidad: la identidad vive en EJ-N3.9 a EJ-N3.15 ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3) a [U-N3.6](Arquitectura-NET-Clean-3-API.md#u-n3-6)) y llega al panel en [U-N4.5](#u-n4-5). Las pruebas usan NUnit 4.3.2 y bUnit 2.15.2, las versiones que fija `Directory.Packages.props` en la raíz del repositorio de guías (puestas el 2026-12-08, con las pruebas de la guía 2).
- **Resultado esperado.** 180 pruebas en verde con base y con la API (58 del panel); 15 de ellas recorren el flujo sin API, una por rama, y 7 lo recorren contra la API por loopback. Las 15 se corren con el SDK, desde la carpeta del ejemplo, sin base ni API: `dotnet test tests/EJ-N4.10.Tramos.Panel.Tests/EJ-N4.10.Tramos.Panel.Tests.csproj --filter "FullyQualifiedName~FlujoDelAlta" --logger "console;verbosity=detailed"` (`SALIDA.md`, paso 4, sin `--no-build` y sin el filtro de la salida). Dos fallas provocadas fallan como corresponde (partes 4 de [T-N4.2.2](#t-n4-2-2) y [T-N4.2.3](#t-n4-2-3)).
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/` del repositorio de guías, con `README.md`, `FLU-ALTA-TRAMO.md` y `SALIDA.md` (corrida del 2026-12-09); revisión `aa7a889`.
- **Lo que no se comprobó** (SIN VERIFICAR): la pantalla en un navegador (el foco, el anuncio del aviso por un lector de pantalla, el tema oscuro); las pruebas miran el HTML que manda el servidor y el que dibuja bUnit. Tampoco se dibujó el mermaid con un intérprete.
- **Los datos** (el tramo `RN99990040`, la ruta `RN9999`) son los del conjunto de ejemplo del caso: ILUSTRATIVO.

**Temas.** [T-N4.2.1 Flujo de usuario](#t-n4-2-1) · [T-N4.2.2 Inventario de estados](#t-n4-2-2) · [T-N4.2.3 Microcopy de error](#t-n4-2-3)

<a id="t-n4-2-1"></a>
### T-N4.2.1 Flujo de usuario

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C5 · Ejemplos: EJ-N4.9 (E\*: medido el 2026-12-09 en `19fa5b9` de Lab-Documentos); EJ-N4.10 (AC, ver la [apertura](#u-n4-2); aquí, el flujo y las ramas en código)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir, antes de la pantalla, qué pasos, decisiones y errores atraviesa la persona de carga para dar de alta un tramo, como un diagrama de texto que se versiona junto al código; y a llevar cada rama del diagrama a una línea de código y a una prueba.

**Qué se necesita.** La historia HC-2 de `Caso-De-Estudio.md` y los códigos de [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3).

Una pantalla de alta parece simple: un formulario y un botón. Lo que no se ve en un dibujo de la pantalla es lo que pasa después de apretar Guardar: la API puede guardar, rechazar un dato, decir que la persona no tiene permiso o no contestar. Cada una de esas respuestas es una rama, y cada rama es trabajo: un estado de la pantalla, un mensaje, una prueba. El flujo de usuario las escribe todas antes de programar, en un diagrama mermaid, para que la pantalla, las pruebas y quien revisa partan del mismo papel. Esta sección escribe el flujo del alta de un tramo con el patrón de un flujo que ya existe, el `FLU-03` de la guía de UX de Lab-Documentos, y muestra el código del panel que traduce cada respuesta en una rama.

#### 2. Definición

Dos términos de apoyo. **Mermaid** es una forma de escribir diagramas como texto: un bloque `mermaid` dentro de un archivo Markdown, que un visor dibuja como cajas y flechas; como es texto, se compara línea por línea en un pull request. **Rama** es cada camino que sale de una decisión del diagrama (un rombo): «Sí», «No», «422»…

**¿Qué pasos, decisiones y errores atraviesa la persona de carga para dar de alta un tramo?**

**Respuesta: el flujo de usuario, un diagrama con un identificador `FLU-` que va del primer paso al objetivo y trae cada rama de error; se escribe como texto, junto al código, para que otro lo pueda probar.**

La guía de UX de Lab-Documentos (en adelante, `DOC-UX`) lo define así: «la secuencia de pasos, decisiones y estados que atraviesa una persona para alcanzar un objetivo, incluidas las ramas de error, de abandono y de reanudación» (`DOC-UX`), y pide escribirlo como texto: «Es texto versionable —Mermaid— y por lo tanto diffeable, revisable en pull request y consumible por un agente. Cada flujo recibe un identificador estable con prefijo `FLU-`» (`DOC-UX`). Resuelve especificar **qué pasa**, no sólo qué pantallas hay: cada rama del diagrama es un caso de prueba. **Qué no es:**
- **El catálogo de pantallas.** La guía de UX lo llama antipatrón: «Responde qué existe y no responde qué pasa, que es la única pregunta que la implementación necesita» (`DOC-UX`). Una lista de pantallas del panel no dice qué ve la persona cuando la ruta no existe.
- **El camino feliz único.** «El flujo llega de la primera pantalla a la confirmación sin ninguna rama. Es el antipatrón más caro porque no se ve» (`DOC-UX`). Un flujo del alta que sólo dibuja «carga → guarda → listo» deja sin escribir seis de las siete respuestas que puede dar la API (las enumera la pregunta que sigue).
- **La historia.** HC-2 dice qué quiere la persona y con qué criterios se acepta; el flujo dice por qué pasos y estados la lleva la pantalla para cumplirlos. Una historia sirve a la pantalla y a la API; el flujo es de la pantalla.

**¿De dónde sale cada rama del flujo del alta?**

**Respuesta: de cada respuesta distinta que puede dar la API al pedido del alta, agrupada por lo que la persona puede hacer después.**

El panel no decide las reglas del tramo: las decide el centro, detrás de `POST /api/tramos`, y el panel sólo ve el código de la respuesta ([T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)). Por eso las ramas del flujo se leen de la API, no se inventan: 201 (guardado), 400 (al pedido le falta un dato), 422 (el dato rompe una regla del alta), 401 o 403 (sin permiso), 502, 503 o 504 (el servicio no está), cualquier otro código (un error que el flujo no prevé) y ninguna respuesta. Lo que agrupa dos códigos en una rama es que la persona hace lo mismo después: con un 400 o un 422 corrige un dato y vuelve a guardar. **Qué no es:** una rama por mensaje. Las ocho reglas que dan 422 son una sola rama del flujo, porque llevan al mismo estado; lo que cambia es el texto y el campo, que van en una tabla aparte (parte 4).

El artefacto que deja la sección, el flujo con sus ramas, es el que usa la siguiente: cada caja del flujo dice un estado de la pantalla, y [T-N4.2.2](#t-n4-2-2) los junta en el inventario.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El flujo `FLU-ALTA-TRAMO` del alta del tramo (HC-2), con una rama por respuesta de la API | C4: la superficie que falta es un 400 de la forma del pedido, no una regla. C5: el código vacío, que sólo puede llegar desde QGIS en un tramo incompleto, en el alta desde el panel es una rama de 422 («El código de tramo es obligatorio.») |
| E2 | El alta del bacheo pide el mismo flujo, con el valor de catálogo que no existe como rama de rechazo (criterio de esta guía); su ejemplo, EJ-N4.11, es de [U-N4.3](#u-n4-3) | C5: igual que en E1 |
| E7 | Las ramas del flujo son tareas: cada una pide un estado, un texto y una prueba, y así se estima la historia | — |
| E3 a E6 · No aplica | E3 se trabaja desde QGIS, sin el panel; E4 no cambia el flujo; E5 es la captura sin conexión, de [U-N4.8](#u-n4-8); E6 queda fuera del compromiso | — |

**En C1, B frente a C.** Con B, el practicante parte de cada criterio «dado, cuando, entonces» de HC-2 y dibuja la rama que lo cumple. Con C, el flujo es la entrada del agente: la guía de UX lo dice con su propio ejemplo, «el mismo agente que recibe `FLU-03` con sus nueve estados y sus cuatro ramas de error genera los nueve estados» (`DOC-UX`). En los dos, la arquitectura y el resultado son los mismos.

#### 4. Ejemplos concretos

**EJ-N4.9 (E\*), el patrón: `FLU-03`, el alta de una reserva.** Demuestra cómo se escribe un flujo con sus ramas de error, en otro dominio (la reserva de salas): se copia el patrón, no el contenido. Precondiciones: ninguna, es un documento. Resultado esperado: el fragmento en la revisión fijada, medido con `sed`, `grep` y `sort`. Dónde: Lab-Documentos (repositorio público), `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md`, líneas 197 a 232, en la revisión `19fa5b9`; la medición, en `Ejemplos/01-Clean/EJ-N4.9-FLU-03-Alta-De-Reserva/SALIDA.md` (2026-12-09).

Lo que midió la corrida: el diagrama tiene 27 transiciones, 6 decisiones (capacidad, permiso, circuito activo, «¿Se creó?», validación del servidor, sala libre) y 12 ramas rotuladas, un «Sí» y un «No» por decisión; la del conflicto dice «No · HTTP 409». Dos cosas del patrón se copian: **cada caja dice el estado en que queda la pantalla** («Pantalla de alta<br/>estado: vacío»), y **cada error vuelve a un paso anterior sin perder lo cargado** («se conservan asistentes cargados»). Y una tercera, el párrafo que sigue al diagrama: «Lo que el diagrama fija y un mockup no puede fijar: (…) Esas cuatro afirmaciones generan cuatro casos de prueba» (`DOC-UX`).

**EJ-N4.10 (AC, ver la [apertura](#u-n4-2)): el flujo del alta de un tramo.** De él, aquí se usan el flujo y el código que traduce cada respuesta en una rama. El flujo es un archivo Markdown que se escribe a mano, `FLU-ALTA-TRAMO.md`; esta es su primera mitad, completa (la tabla de estados, la segunda, está en la parte 4 de [T-N4.2.2](#t-n4-2-2)):

````markdown
# FLU-ALTA-TRAMO · El alta de un tramo desde el panel, con sus ramas de error

**Historia:** HC-2 del caso de estudio («Dar de alta un tramo con su superficie»). **Quién:** la persona de carga. **Objetivo:** que el tramo quede registrado y se pueda consultar. **Precondición:** el panel y la API de tramos corren; la ruta del tramo existe. **Datos de ejemplo** (ILUSTRATIVOS, los del caso): el tramo `RN99990040`, pavimentado, de 20 a 31,5 km, sobre la ruta `RN9999`.

**Dónde vive cada cosa.** La pantalla es `src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor` (`/tramos/nuevo`); la traducción de cada respuesta HTTP a un estado, `Alta/ClienteDeTramos.cs`; los estados, `Alta/EstadoDelAlta.cs`; los textos, `Alta/TextosDelAlta.cs`. Las reglas no están en el panel: las deciden el caso de uso y el dominio, detrás de `POST /api/tramos`. Cada rama de este flujo tiene su prueba en `tests/EJ-N4.10.Tramos.Panel.Tests/Alta/` (sin API, `FlujoDelAltaTests`; contra la API, `AltaContraLaApiTests`), y su salida está en `SALIDA.md`.

## El flujo

```mermaid
flowchart TD
    Inicio(["La persona elige «Nuevo tramo» en Tramos"]) --> Form["Pantalla de alta<br/>estado: Vacio"]
    Form --> Datos["Carga código, superficie<br/>y las dos progresivas"]
    Datos --> Guardar["Elige Guardar<br/>estado: Enviando<br/>Guardar deshabilitado"]
    Guardar --> Resp{"¿Respondió la API?"}
    Resp -->|"No · sin conexión o 10 s"| Indisp["Estado Indisponible:<br/>aviso; lo cargado queda"]
    Indisp --> Guardar
    Resp -->|"Sí"| Codigo{"¿Qué respondió?"}
    Codigo -->|"201"| Leer["Lee el tramo en la<br/>ubicación del 201"]
    Leer --> Exito(["Estado Exito:<br/>«Tramo RN99990040 guardado.»<br/>y los datos que publicó la API"])
    Codigo -->|"400 · falta un dato"| Forma["Estado ErrorDeEntrada:<br/>texto del panel en el campo"]
    Codigo -->|"422 · rompe una regla"| Regla["Estado ErrorDeEntrada:<br/>texto de la regla en su campo"]
    Forma --> Corrige["Corrige el campo marcado<br/>(su mensaje se va)"]
    Regla --> Corrige
    Corrige --> Guardar
    Codigo -->|"401 · 403"| Permiso["Estado SinPermiso:<br/>dice quién lo da"]
    Codigo -->|"502 · 503 · 504"| Indisp
    Codigo -->|"otro, por ejemplo 500"| Inesp["Estado ErrorInesperado:<br/>avisar a quien administra"]
    Exito --> Otro{"¿Carga otro?"}
    Otro -->|"Sí"| Form
    Otro -->|"No"| Lista(["Ver los tramos"])
```

**Las ramas del 422**, una por regla del alta, con el campo que nombra la API (`errors`) y el texto que la persona lee al lado de ese campo (medidos contra la API: los cuerpos, en `SALIDA.md`, paso 7; la pantalla, paso 9):

| Regla (quién la decide) | Campo | Texto |
| --- | --- | --- |
| El código repetido (caso de uso) | Código | «Ya existe un tramo con el código RN99990040.» |
| La ruta que no existe (caso de uso) | Código | «La ruta RN1234 no existe.» |
| El formato del código (dominio) | Código | «El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).» |
| El código vacío (caso de uso) | Código | «El código de tramo es obligatorio.» |
| El destino igual o menor que el origen (dominio) | Progresiva de destino | «La progresiva de destino tiene que ser mayor que la de origen.» |
| La progresiva negativa (dominio) | Progresiva de origen | «La progresiva de origen no puede ser negativa.» |
| Más de 999999.999 km (dominio) | La progresiva que la pasa | «La progresiva de origen no puede pasar de 999999.999 km.» |
| Más de tres decimales (dominio) | La progresiva que los tiene | «La progresiva de destino admite hasta tres decimales: un metro.» |

El 400 es la forma del pedido: falta la superficie o una progresiva. La API lo dice en inglés («The Superficie field is required.»), y el panel pone su texto en el campo: «Elegí la superficie: pavimentada o no pavimentada.», «Escribí la progresiva de origen, en km.», «Escribí la progresiva de destino, en km.».
````

Cómo se lee contra HC-2: el primer criterio de la historia (el alta válida) es la rama 201; el segundo (el código repetido), el tercero (el formato), el cuarto (las progresivas) y el sexto (la ruta que no existe) son filas de la tabla del 422; el quinto (falta un dato o la superficie no está en el catálogo) es la rama 400, salvo el código que falta, que es una regla del alta y da 422 (la fila «El código vacío»; [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)). La rama sin permiso también tiene su criterio, en la matriz de permisos del caso: dar de alta un tramo responde 403 a quien sólo consulta y 401 a quien no se identificó (`Caso-De-Estudio.md`, la fila «Dar de alta un tramo», de HC-2 y HC-7). Todos los criterios tienen su rama, y sólo dos ramas quedan sin criterio, porque no dependen de los datos ni de quién carga: indisponible e inesperado.

Las ramas pasan al código en un solo lugar, la clase que le habla a la API. Es un `HttpClient` tipado: una clase que recibe un `HttpClient` ya configurado (la dirección de la API, el tiempo de espera) y expone un método por operación. Cada `case` del `switch` es una rama del flujo; la pantalla nunca mira un código HTTP. El archivo, completo (se escribe a mano):

```csharp
// src/EJ-N4.10.Tramos.Panel/Alta/ClienteDeTramos.cs
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Tramos.Contracts;

namespace Tramos.Panel.Alta;

/// <summary>
/// El panel le habla a la API por HTTP y sólo con el contrato (Panel → Contracts): manda un AltaDeTramoRequest y
/// recibe un TramoResponse o un ProblemDetails. Aquí, y sólo aquí, cada respuesta HTTP se traduce a un estado de la
/// pantalla. Las reglas del tramo no están aquí: las decide la API (el caso de uso y el dominio).
/// </summary>
public sealed class ClienteDeTramos(HttpClient http)
{
    public async Task<ResultadoDelAlta> DarDeAltaAsync(AltaDeTramoRequest pedido, CancellationToken ct = default)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await http.PostAsJsonAsync("api/tramos", pedido, ct);
        }
        catch (HttpRequestException)
        {
            // Nadie escucha en la dirección de la API, o se cortó la conexión: no hubo respuesta.
            return new(EstadoDelAlta.Indisponible);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            // Pasó el tiempo de espera del HttpClient sin respuesta.
            return new(EstadoDelAlta.Indisponible);
        }

        using (respuesta)
        {
            var codigo = (int)respuesta.StatusCode;
            switch (respuesta.StatusCode)
            {
                case HttpStatusCode.Created:
                    // El acuse sale del resultado: la API dijo que sí. El tramo se vuelve a leer de la ubicación que dio.
                    return new(EstadoDelAlta.Exito, await LeerAsync(respuesta.Headers.Location, ct), CodigoHttp: codigo);

                case HttpStatusCode.BadRequest:
                case HttpStatusCode.UnprocessableEntity:
                    var problema = await LeerProblemaAsync(respuesta, ct);
                    return new(EstadoDelAlta.ErrorDeEntrada,
                        Errores: new Dictionary<string, string[]>(problema?.Errors ?? new Dictionary<string, string[]>()),
                        Detalle: problema?.Detail,
                        CodigoHttp: codigo);

                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden:
                    return new(EstadoDelAlta.SinPermiso, CodigoHttp: codigo);

                case HttpStatusCode.BadGateway:
                case HttpStatusCode.ServiceUnavailable:
                case HttpStatusCode.GatewayTimeout:
                    return new(EstadoDelAlta.Indisponible, CodigoHttp: codigo);

                default:
                    return new(EstadoDelAlta.ErrorInesperado, CodigoHttp: codigo);
            }
        }
    }

    private async Task<TramoResponse?> LeerAsync(Uri? ubicacion, CancellationToken ct)
    {
        if (ubicacion is null) return null;
        try
        {
            return await http.GetFromJsonAsync<TramoResponse>(ubicacion, ct);
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException)
        {
            return null;
        }
    }

    private static async Task<HttpValidationProblemDetails?> LeerProblemaAsync(HttpResponseMessage respuesta, CancellationToken ct)
    {
        try
        {
            return await respuesta.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(ct);
        }
        catch (Exception e) when (e is JsonException or NotSupportedException)
        {
            return null;
        }
    }
}
```

El cliente se registra en el arranque del panel, en la primera mitad de `Program.cs` ([T-N1.10.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-10-2)). Estas son las líneas que se suman a `Program.cs` del cascarón, más el `using Tramos.Panel.Alta;` de arriba:

```csharp
// src/EJ-N4.10.Tramos.Panel/Program.cs, después de AddRazorComponents().AddInteractiveServerComponents()
// El panel le habla a la API de tramos por HTTP, sólo con el contrato (Panel → Contracts). La dirección sale de la
// configuración, «Api:Tramos» (en appsettings.json, la de la API en esta máquina; se cambia con la variable de
// entorno Api__Tramos). Diez segundos sin respuesta cuentan como «el servicio no responde».
builder.Services.AddHttpClient<ClienteDeTramos>(cliente =>
{
    cliente.BaseAddress = new Uri(builder.Configuration["Api:Tramos"]
        ?? throw new InvalidOperationException("Falta la dirección de la API de tramos (Api:Tramos)."));
    cliente.Timeout = TimeSpan.FromSeconds(10);
});
```

Y en `appsettings.json` del panel, la clave nueva (al lado de `AllowedHosts`): `"Api": { "Tramos": "http://127.0.0.1:5071/" }`. En `Components/_Imports.razor` se suma `@using Tramos.Panel.Alta`, y en `ListaDeTramos.razor` el botón deshabilitado «Nuevo tramo» del cascarón pasa a ser un enlace al flujo: `<a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>`. El panel sigue nombrando sólo a `Contracts`: el paso 2 de la salida lo comprueba (`dotnet list … reference` da una sola referencia, `EJ-N4.10.Tramos.Contracts.csproj`).

Lo que midió la corrida (`SALIDA.md`, pasos 4 y 9): las 15 pruebas del flujo sin API pasan, una por rama (vacío, enviando, éxito, cuatro 422, el 400, corregir el campo, 403 y 401, sin respuesta, 503 y 500, cargar otro), y las 7 contra la API también (el alta válida y seis rechazos). Cada prueba imprime lo que ve la persona; por ejemplo, la rama del 503:

```text
después del 503:
  estado: Indisponible
  aviso (alerta alerta--aviso): No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.
  codigo = «RN99990040»
```

**Lo que este flujo no decide.** El `FLU-03` tiene una rama que este no: si el circuito se corta durante el envío, «ante reconexión se consulta el estado real antes de mostrar cualquier cosa, porque la reserva pudo haberse creado con el circuito ya caído» (`DOC-UX`). En el alta del tramo esa rama queda A CONSTRUIR: el ejemplo usa el aviso de reconexión de la plantilla, sin cambios, y no lo prueba (SIN VERIFICAR).

#### 5. Preguntas guía

- ¿Cada criterio de la historia tiene una rama en el flujo, y cada rama tiene su prueba? Recorré HC-2 criterio por criterio, como lo haría el compañero del punto 1 del terminado.
  *Pista:* [T-N4.2.1, parte 4](#t-n4-2-1), el párrafo «Cómo se lee contra HC-2», y las pruebas del flujo, una por rama, en [T-N4.2.2, parte 4](#t-n4-2-2).
- «¿Qué pasa si el usuario abandona el flujo a la mitad y vuelve mañana?» (`DOC-UX`). En el alta del tramo, ¿lo cargado se pierde? ¿Hace falta conservarlo?
  *Pista:* las cajas del flujo de la parte 4 dicen qué pasa con lo cargado mientras la página sigue abierta. Volver otro día no lo trata la guía: se decide con HC-2 en `Caso-De-Estudio.md`.
- «¿Puede `ACT-05` [en Lab-Documentos, la persona de QA, que escribe los casos de prueba] escribir un caso de prueba a partir de este documento sin preguntar nada?» (`DOC-UX`): ¿quien prueba sabe, sólo con el flujo, qué espera ver en cada rama?
  *Pista:* el párrafo de `FLU-03` sobre los casos de prueba (EJ-N4.9, parte 4) y la columna «Texto exacto» de la tabla de estados, en [T-N4.2.2, parte 4](#t-n4-2-2).
- «En Blazor Server, ¿está definido qué ve el usuario y qué conserva ante una caída del circuito?» (`DOC-UX`). En `FLU-ALTA-TRAMO`, todavía no: ¿qué rama falta?
  *Pista:* «Lo que este flujo no decide», al final de la parte 4, frente al `FLU-03` de EJ-N4.9.
- ¿Cuándo no aplica? En una pantalla que sólo muestra datos y no tiene ninguna decisión (una ficha de sólo lectura), el flujo tiene una sola rama y no aporta más que la lista de estados de [T-N4.2.2](#t-n4-2-2).
  *Pista:* la segunda pregunta de la parte 2: de dónde sale cada rama.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Carga → Guardar → Tramo guardado», sin rombos | Un rombo por cada pregunta que la pantalla no controla («¿Respondió la API?», «¿Qué respondió?») y una rama rotulada por respuesta |
| Una rama por mensaje de error (ocho cajas para ocho reglas) | Una rama por lo que la persona hace después (corregir, pedir permiso, esperar, avisar) y una tabla con los textos |
| Cajas sin estado («Error») | Cada caja dice en qué estado queda la pantalla («Estado ErrorDeEntrada: texto de la regla en su campo») |
| El flujo en una imagen dentro de un documento | El flujo en un bloque mermaid, en la carpeta del código, revisado en el mismo pull request |
| Las ramas inventadas | Las ramas leídas de la API y de los criterios de la historia, cada una con su prueba |

**Antipatrones.** El catálogo de pantallas y el camino feliz único (`DOC-UX`, `L405`, parte 2). El código HTTP que se filtra a la pantalla: si la página mira `422` o `500`, cada pantalla vuelve a decidir qué hacer con cada código; en EJ-N4.10 lo decide sólo `ClienteDeTramos`.

**Puntos clave.**
- El flujo escribe qué pasa, no qué pantallas hay.
- Las ramas salen de las respuestas de la API y de los criterios de la historia; se agrupan por lo que la persona hace después.
- Cada caja dice un estado y cada rama tiene una prueba.
- Una sola clase traduce respuestas HTTP en ramas; la pantalla no ve códigos.

#### 7. Anexo

Plantilla comentada del flujo de una pantalla de alta (el archivo `FLU-<NOMBRE>.md`, en la carpeta del ejemplo):

| Campo | Pregunta que lo completa |
| --- | --- |
| Título con `FLU-` | ¿Qué identificador estable tiene el flujo, y qué objetivo nombra? |
| Historia | ¿Qué historia del caso cumple? |
| Quién · Objetivo · Precondición | ¿Quién lo recorre, qué quiere lograr y qué tiene que ser cierto antes? |
| Datos de ejemplo | ¿Con qué datos inventados (ILUSTRATIVO) se recorre? |
| Dónde vive cada cosa | ¿En qué archivo está la pantalla, la traducción de respuestas, los estados, los textos y las pruebas? |
| El diagrama | ¿Qué decisiones no controla la pantalla, y qué rama sale de cada respuesta? ¿Qué estado dice cada caja? |
| Las ramas de error, con su campo y su texto | ¿Qué regla dispara cada rechazo, qué campo nombra y qué lee la persona? |
| Lo que el flujo no decide | ¿Qué rama queda A CONSTRUIR, y por qué? |

**Lista de verificación.**
- [ ] Cada criterio de la historia tiene una rama, y cada rama, una prueba que pasa.
- [ ] Cada rombo tiene todas sus salidas rotuladas.
- [ ] Cada caja que no es un paso de la persona dice un estado de la pantalla.
- [ ] Ningún error deja a la persona sin un paso siguiente (corregir, esperar, pedir, avisar).
- [ ] La pantalla no compara códigos HTTP: lo hace una sola clase.
- [ ] Lo que el flujo no decide está escrito, con su marca.

**Fuentes.**
- Lab-Documentos (repositorio público), https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9` (el archivo, en `82b2fe1`): la guía de UX (`DOC-UX`), `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md`, L38, L87, L197-L232, L363, L382, L384, L389, L403, L405; y el actor `ACT-05`, en `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/00-Marco-de-Referencia/Actores.md`, L32.
- `Caso-De-Estudio.md` del marco de referencia (repositorio de guías): HC-2 y la matriz de permisos (la fila «Dar de alta un tramo»).
- `Ejemplos/01-Clean/EJ-N4.9-FLU-03-Alta-De-Reserva/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md` del repositorio de guías (corridas del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`).

<a id="t-n4-2-2"></a>
### T-N4.2.2 Inventario de estados

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C5 · Ejemplos: EJ-N4.3 (E\*: medido el 2026-12-09 en `1f02f40` de Lab-E2E.WebBlazor); EJ-N4.10 (AC, ver la [apertura](#u-n4-2); aquí, la tabla de estados, la pantalla y la falla provocada 2)

#### 1. Resumen ejecutivo

**Qué se aprende.** A listar, para una pantalla, todos los estados en que puede estar, con lo que se ve, lo que se puede hacer y lo que la saca de cada uno; a contrastar esa lista con los seis estados mínimos que pide la guía de UX; y a escribir la pantalla de modo que esté siempre en uno, y sólo en uno.

**Qué se necesita.** El flujo de [T-N4.2.1](#t-n4-2-1), cuyas cajas ya nombran los estados.

Una pantalla no tiene una sola cara. Mientras espera a la API se ve de una manera, cuando la API rechaza un dato de otra, cuando no hay permiso de otra. Un dibujo de la pantalla muestra una sola de esas caras; el inventario de estados las lista todas, con lo que la persona ve y puede hacer en cada una. Escrito antes de programar, el inventario evita las pantallas que se quedan con el botón deshabilitado para siempre o que muestran el mensaje de éxito junto al de error. Esta sección arma el inventario del alta de un tramo, lo compara con el de un laboratorio público, que no tiene «sin permiso», y lo lleva a un tipo de C# que la pantalla usa como única fuente de su estado.

#### 2. Definición

Un término de apoyo. **Enumeración** (`enum`) es un tipo de C# con una lista cerrada de valores con nombre (`Vacio`, `Enviando`…); una variable de ese tipo vale uno, y sólo uno, de esos valores.

**¿Qué ve la persona mientras espera, si no hay datos o si algo falla, y dónde queda escrito para cada pantalla?**

**Respuesta: el inventario de estados, la lista explícita de los estados de una pantalla con lo que se muestra y lo que se puede hacer en cada uno.**

La guía de UX de Lab-Documentos lo define y fija un mínimo: «la enumeración explícita de sus estados con el contenido y las acciones disponibles en cada uno. El conjunto mínimo que esta guía exige en `CTX-1` [en Lab-Documentos, el contexto «web y cliente interactivo», no el C1 de este marco] es de seis: vacío, cargando, con datos, error recuperable, error no recuperable y sin permiso. En Blazor *interactive server* se agregan dos propios de la tecnología: circuito desconectado y circuito reconectado con estado potencialmente obsoleto» (`DOC-UX`). Resuelve que ninguna cara de la pantalla quede sin diseñar, y da a quien prueba la lista de lo que tiene que ver. **Qué no es:**
- **El mockup.** «Su límite es que representa un estado por vez, lo que lo vuelve engañoso cuando se lo usa como especificación completa» (`DOC-UX`). El mockup del alta muestra el formulario vacío; el inventario dice también qué pasa con lo tipeado cuando llega un 422.
- **El flujo.** El flujo ([T-N4.2.1](#t-n4-2-1)) dice el orden de los pasos y las ramas; el inventario dice, para cada estado al que llegan, qué hay en la pantalla. Una rama puede llevar a un estado al que llega también otra (el 400 y el 422 llevan los dos a `ErrorDeEntrada`).

**¿Cómo se asegura el código de que la pantalla esté en un estado, y sólo en uno?**

**Respuesta: con un único dato de estado, una enumeración con un valor por fila del inventario, del que la pantalla deriva todo lo que muestra.**

Resuelve las combinaciones imposibles. Con dos datos sueltos, «está enviando» y «hubo error», la pantalla puede llegar a mostrar las dos cosas a la vez; con uno solo, no. En EJ-N4.10 el tipo es `EstadoDelAlta`, con siete valores (parte 4), y la pantalla expone el valor en el atributo `data-estado` para que las pruebas lo lean. **Qué no es:** el tipo de estados de otra pantalla copiado tal cual. El laboratorio Lab-E2E.WebBlazor tiene un tipo así, `SurfaceState`, con diez valores y ninguno de permiso (EJ-N4.3, parte 4); el alta lo necesita, y por eso tiene su propio tipo.

**Equivalencia con React.** Si venís de React, su documentación hace lo mismo con un formulario: primero, «you need to visualize all the different "states" of the UI the user might see», con cinco (*Empty*, *Typing*, *Submitting*, *Success*, *Error*); después, en vez de dos booleanos que pueden ser verdaderos a la vez, «you can combine these into a `status` that must be one of three values» (react.dev, *Reacting to Input with State*, pasos 1 y 4). `EstadoDelAlta` es ese `status`, en C#.

El artefacto que deja la sección, la tabla de estados con su tipo, es el que usa la siguiente: cada estado de error tiene un texto, y [T-N4.2.3](#t-n4-2-3) dice cómo se escribe.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La tabla de estados del alta del tramo, con siete estados, y el tipo `EstadoDelAlta` | C5: un dato que falta no es «sin datos»: la pantalla está en `ErrorDeEntrada`, con el campo marcado, no en `Vacio` |
| E2 | El alta del bacheo pide la misma tabla, con el valor de catálogo inválido como error de entrada (criterio de esta guía; su ejemplo, EJ-N4.11, es de [U-N4.3](#u-n4-3)) | C5: igual que en E1 |
| E7 | Cada fila del inventario es un criterio que se puede probar; la tabla entra a la definición de la tarea | — |
| E3 a E6 · No aplica | E3 se trabaja desde QGIS; E4 no cambia los estados; en E5, sin señal, el panel no sirve y los estados son los de la app de la guía 7 ([U-N4.8](#u-n4-8)); E6 queda fuera del compromiso | C2: el panel web no tiene estado «sin conexión» propio: lo cubre el aviso de reconexión de [U-N4.1](#u-n4-1) |

**En C1, B frente a C.** Con B, el practicante escribe la tabla después del flujo y antes de la página. Con C, la tabla va a la especificación junto con el flujo, y cada fila es un criterio que el agente tiene que cumplir; la prueba que lee `data-estado` es la compuerta.

#### 4. Ejemplos concretos

**EJ-N4.3 (E\*), un inventario que ya existe: `SurfaceState` del laboratorio Lab-E2E.WebBlazor.** Demuestra un inventario declarado en un solo tipo, con un bloque por estado. Precondiciones: el repositorio en la revisión fijada y el SDK 10.0.403. Resultado esperado: los valores del tipo, cuáles usa el código, la compilación y el estado de la primera respuesta de `/localidades`. Dónde: Lab-E2E.WebBlazor (repositorio público), `src/MovilidadUrbana.Web/Components/Shared/SurfaceState.cs` (L12-L43) en la revisión `1f02f40` (el archivo, en `946d023`); la corrida, en `Ejemplos/01-Clean/EJ-N4.3-Estados-De-Superficie/SALIDA.md` (2026-12-09). Su estilo es el del laboratorio, no el sistema de diseño del panel: se usa por el concepto.

Lo que midió la corrida: `SurfaceState` tiene 10 valores (`Cargando`, `Vacio`, `FiltradoSinResultados`, `ConDatos`, `Indisponible`, `Enviando`, `ErrorDeEntrada`, `ErrorDeOperacion`, `Exito`, `Reconectando`); el código usa 5 (`Cargando`, `Vacio`, `Indisponible`, `ConDatos`, `FiltradoSinResultados`) y los otros cinco quedan declarados. No es un descuido: el comentario del tipo dice que los estados que el producto no alcanza «quedan declarados igual, para que el inventario siga siendo el mismo en todas las superficies» (`SurfaceState.cs:L8-L10`). Compila con 0 avisos y 0 errores, y `/localidades` llega en `ConDatos` («Se muestran 2 localidades de 2.»).

Contra los seis mínimos de la guía de UX:

| Mínimo (`DOC-UX`) | `SurfaceState` (EJ-N4.3) | `EstadoDelAlta` (EJ-N4.10) |
| --- | --- | --- |
| Vacío | `Vacio` y `FiltradoSinResultados`: dos vacíos que «no son el mismo estado» | `Vacio` |
| Cargando | `Cargando` (y `Enviando`, para una acción) | `Enviando`: el alta no carga nada al abrir |
| Con datos | `ConDatos` (y `Exito`, para una acción) | `Exito` |
| Error recuperable | Partido por causa: `Indisponible`, `ErrorDeEntrada`, `ErrorDeOperacion` | `ErrorDeEntrada` e `Indisponible` |
| Error no recuperable | Ninguno se corresponde uno a uno | `ErrorInesperado` |
| Sin permiso | **No está** | `SinPermiso` |
| Circuito desconectado y reconectado | `Reconectando`, declarado sin uso | El aviso de reconexión de la plantilla, sin cambios (SIN VERIFICAR) |

Lo que el laboratorio enseña: un tipo por pantalla y dos vacíos con textos distintos. Lo que la persona ve es un bloque `EmptyState` por vacío, con título, cuerpo y acción: «Todavía no hay localidades», con «Cargar la primera localidad», y «Ninguna localidad coincide con el filtro», con «Limpiar el filtro» (`Localidades.razor:L194-L195`, `L202-L203`). Lo que oye quien usa un lector de pantalla es otro texto, el anuncio de la región viva: «Todavía no hay localidades.» y «Ninguna localidad coincide con el filtro.» (`Localidades.razor.cs:L166-L167`; la región, `Localidades.razor:L17`; todo en `1f02f40`). Lo que le falta: «sin permiso», que el diagrama de estados de la guía de UX sí tiene (`SinPermiso`, medido en EJ-N4.9).

**EJ-N4.10 (AC, ver la [apertura](#u-n4-2)): la tabla de estados, el tipo y la pantalla.** La segunda mitad de `FLU-ALTA-TRAMO.md`, completa (se escribe a mano):

```markdown
## La tabla de estados

Una fila por estado de `EstadoDelAlta`. La pantalla expone el estado en `data-estado`, en el bloque del contenido.

| Estado | Qué se muestra | Qué puede hacer la persona | Texto exacto | Qué lo abandona |
| --- | --- | --- | --- | --- |
| `Vacio` | El formulario con los cuatro campos vacíos; ningún aviso | Cargar y Guardar; Cancelar vuelve a Tramos | Botón «Guardar» | Guardar → `Enviando` |
| `Enviando` | El formulario con lo cargado; Guardar deshabilitado y con `aria-busy="true"` | Esperar. Un segundo envío no manda otro pedido | Botón «Guardando…» | La respuesta de la API, o su falta |
| `ErrorDeEntrada` | Aviso de error arriba; cada mensaje debajo de su campo, y el campo marcado; lo cargado, intacto | Corregir y volver a guardar | Arriba: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.» Debajo del campo: el texto de la regla (422) o el del panel (400) | Cambiar el campo marcado borra su mensaje; Guardar → `Enviando` |
| `SinPermiso` | Aviso de error; el formulario con lo cargado | Pedir el permiso; Cancelar | «No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.» | Guardar → `Enviando` |
| `Indisponible` | Aviso de advertencia (no de error); lo cargado, intacto | Volver a guardar más tarde | «No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.» | Guardar → `Enviando` |
| `ErrorInesperado` | Aviso de error; lo cargado, intacto | Avisar a quien administra; volver a guardar no lo arregla | «No se pudo guardar por un error del servicio de tramos (respuesta 500). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.» | Guardar → `Enviando` |
| `Exito` | Aviso de éxito y los datos del tramo como los publicó la API; el formulario se va | «Cargar otro tramo» o «Ver los tramos» | «Tramo RN99990040 guardado.» (el código, como lo guardó la API) | «Cargar otro tramo» → `Vacio` |

**Los seis mínimos de la guía de UX** (vacío, cargando, con datos, error recuperable, error no recuperable, sin permiso) quedan así: vacío es `Vacio`; cargando es `Enviando` (el alta no carga nada al abrir); con datos es `Exito`; error recuperable son `ErrorDeEntrada` e `Indisponible`; error no recuperable es `ErrorInesperado`; sin permiso es `SinPermiso`. Los dos de Blazor Interactive Server, el circuito cortado y el reconectado, los muestra el aviso de reconexión de la plantilla (`Components/Layout/ReconnectModal.razor`), sin cambios: este ejemplo no los prueba (SIN VERIFICAR).

**Lo que este flujo no decide.** Si el alta llegó a guardarse cuando el circuito se cortó durante `Enviando`: el flujo de la guía de UX vuelve a consultar antes de mostrar nada; este no, y queda A CONSTRUIR. La API todavía no pide identidad, así que `SinPermiso` sólo se provoca con la API falsa de las pruebas.
```

El tipo que lleva la tabla al código, completo (se escribe a mano):

```csharp
// src/EJ-N4.10.Tramos.Panel/Alta/EstadoDelAlta.cs
namespace Tramos.Panel.Alta;

/// <summary>
/// El inventario de estados de la pantalla de alta de un tramo: cada valor es una fila de la tabla de estados del
/// flujo (FLU-ALTA-TRAMO.md, en la carpeta del ejemplo). La pantalla está siempre en uno, y sólo en uno.
/// </summary>
public enum EstadoDelAlta
{
    /// <summary>El formulario, sin un intento de guardar todavía. Es el estado «vacío» de la pantalla.</summary>
    Vacio,

    /// <summary>El pedido viaja a la API: Guardar está deshabilitado. Es el estado «cargando».</summary>
    Enviando,

    /// <summary>La API rechazó un dato (400 por la forma del pedido, 422 por una regla del alta). Se corrige y se vuelve a guardar.</summary>
    ErrorDeEntrada,

    /// <summary>La API dice que quien carga no puede dar de alta tramos (401 o 403).</summary>
    SinPermiso,

    /// <summary>La API no respondió o respondió que no está disponible (502, 503, 504). Probar de nuevo puede andar.</summary>
    Indisponible,

    /// <summary>La API respondió algo que el flujo no prevé (por ejemplo, 500). Probar de nuevo no lo arregla.</summary>
    ErrorInesperado,

    /// <summary>La API respondió 201: el tramo está guardado. Es el estado «con datos».</summary>
    Exito,
}
```

Lo que el cliente de [T-N4.2.1](#t-n4-2-1) le devuelve a la pantalla, y lo que la persona va cargando, completos (se escriben a mano):

```csharp
// src/EJ-N4.10.Tramos.Panel/Alta/ResultadoDelAlta.cs
using Tramos.Contracts;

namespace Tramos.Panel.Alta;

/// <summary>
/// Lo que el panel sabe después de pedir el alta: a qué estado pasa la pantalla y con qué. Lo arma ClienteDeTramos a
/// partir de la respuesta HTTP; la pantalla no mira códigos HTTP.
/// </summary>
/// <param name="Estado">El estado al que pasa la pantalla.</param>
/// <param name="Tramo">En el éxito, el tramo como lo publica la API, leído de vuelta desde la ubicación del 201 (puede faltar si esa lectura falló).</param>
/// <param name="Errores">En el error de entrada, los mensajes de la API por campo del pedido («errors» del ProblemDetails).</param>
/// <param name="Detalle">El «detail» del ProblemDetails, si vino.</param>
/// <param name="CodigoHttp">El código de la respuesta, o null si no hubo respuesta.</param>
public sealed record ResultadoDelAlta(
    EstadoDelAlta Estado,
    TramoResponse? Tramo = null,
    IReadOnlyDictionary<string, string[]>? Errores = null,
    string? Detalle = null,
    int? CodigoHttp = null);
```

```csharp
// src/EJ-N4.10.Tramos.Panel/Alta/FormularioDeAlta.cs
namespace Tramos.Panel.Alta;

/// <summary>
/// Lo que la persona va cargando en la pantalla. No tiene atributos de validación: el panel no decide si un dato
/// sirve; lo manda y muestra lo que la API responde. La superficie vacía viaja como null.
/// </summary>
public sealed class FormularioDeAlta
{
    public string? Codigo { get; set; }
    public string? Superficie { get; set; }
    public decimal? ProgresivaOrigenKm { get; set; }
    public decimal? ProgresivaDestinoKm { get; set; }
}
```

La pantalla, completa (se escribe a mano). Usa un formulario de Blazor (`EditForm`, `InputText`, `ValidationMessage`), que se enseña en [T-N4.3.1](#t-n4-3-1); aquí importa que todo lo que se muestra se deriva de `estado`. El bloque de contenido lleva `data-estado`, y un `@if` decide entre el acuse del éxito y el formulario. La página es `@rendermode InteractiveServer` y llama a la API desde el evento del envío; en esta cadena la API no pide identidad. Cómo llega la cookie de la persona a la API desde un evento interactivo ya está medido en EJ-N3.9 (`SALIDA.md`, §8, explicado en [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)): con WebSocket llega la cookie con que se abrió el circuito; sin WebSocket no hay `HttpContext` y la API responde 401.

```razor
@* src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor *@
@page "/tramos/nuevo"
@rendermode InteractiveServer
@inject ClienteDeTramos Cliente

<PageTitle>Nuevo tramo · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <a href="tramos">Tramos</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Nuevo tramo</span>
</nav>

<div class="head">
    <div>
        <h1>Nuevo <em>tramo</em></h1>
        <p>El tramo queda en la red cuando el servicio de tramos lo acepta.</p>
    </div>
</div>

<div class="section-label">
    <h2>Datos del tramo</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
</div>

@* El contenido. data-estado dice en qué fila de la tabla de estados está la pantalla. *@
<div class="alta" data-estado="@estado">
    @if (estado == EstadoDelAlta.Exito)
    {
        <div class="alerta alerta--exito" role="status">@TextosDelAlta.Exito(tramo?.Codigo ?? enviado?.Codigo)</div>
        @if (tramo is not null)
        {
            <div class="panel">
                <div class="panel__body">
                    <div class="field"><div class="field__label">Código</div><div class="field__value">@tramo.Codigo</div></div>
                    <div class="field"><div class="field__label">Superficie</div><div class="field__value">@tramo.Superficie</div></div>
                    <div class="field"><div class="field__label">Desde</div><div class="field__value">@Formato.Km(tramo.ProgresivaOrigenKm)</div></div>
                    <div class="field"><div class="field__label">Hasta</div><div class="field__value">@Formato.Km(tramo.ProgresivaDestinoKm)</div></div>
                </div>
            </div>
        }
        <div class="form__actions">
            <button type="button" class="btn btn--primario" @onclick="CargarOtro">Cargar otro tramo</button>
            <a class="btn btn--secundario" href="tramos">Ver los tramos</a>
        </div>
    }
    else
    {
        @* La región viva está siempre, vacía cuando no hay aviso: así existe antes de que cambie su contenido. *@
        <div class="@ClaseDelAviso" role="alert" aria-atomic="true">
            @if (Aviso is { } aviso)
            {
                <p>@aviso</p>
                @foreach (var otro in otrosErrores)
                {
                    <p>@otro</p>
                }
            }
        </div>

        <EditForm EditContext="contexto" OnSubmit="GuardarAsync" class="form">
            <div class="form__field">
                <label class="form__label" for="codigo">Código</label>
                <InputText id="codigo" class="form__input" @bind-Value="modelo.Codigo" autocomplete="off" />
                <p class="form__hint">Por ejemplo, RN99990040.</p>
                <ValidationMessage For="() => modelo.Codigo" />
            </div>
            <div class="form__field">
                <label class="form__label" for="superficie">Superficie</label>
                <InputSelect id="superficie" class="form__input" @bind-Value="modelo.Superficie">
                    <option value="">Elegí una</option>
                    <option value="Pavimentada">Pavimentada</option>
                    <option value="NoPavimentada">No pavimentada</option>
                </InputSelect>
                <ValidationMessage For="() => modelo.Superficie" />
            </div>
            <div class="form__field">
                <label class="form__label" for="origen">Progresiva de origen (km)</label>
                <InputNumber id="origen" class="form__input" @bind-Value="modelo.ProgresivaOrigenKm" step="0.001" />
                <ValidationMessage For="() => modelo.ProgresivaOrigenKm" />
            </div>
            <div class="form__field">
                <label class="form__label" for="destino">Progresiva de destino (km)</label>
                <InputNumber id="destino" class="form__input" @bind-Value="modelo.ProgresivaDestinoKm" step="0.001" />
                <ValidationMessage For="() => modelo.ProgresivaDestinoKm" />
            </div>
            <div class="form__actions">
                <button type="submit" class="btn btn--primario" disabled="@(estado == EstadoDelAlta.Enviando)"
                        aria-busy="@(estado == EstadoDelAlta.Enviando ? "true" : "false")">
                    @(estado == EstadoDelAlta.Enviando ? TextosDelAlta.Guardando : TextosDelAlta.Guardar)
                </button>
                <a class="btn btn--secundario" href="tramos">Cancelar</a>
            </div>
        </EditForm>
    }
</div>

@code {
    private FormularioDeAlta modelo = new();
    private EditContext contexto = null!;
    private ValidationMessageStore mensajes = null!;
    private EstadoDelAlta estado = EstadoDelAlta.Vacio;
    private ResultadoDelAlta? resultado;
    private TramoResponse? tramo;
    private AltaDeTramoRequest? enviado;
    private readonly List<string> otrosErrores = [];

    protected override void OnInitialized() => Preparar();

    private void Preparar()
    {
        modelo = new FormularioDeAlta();
        contexto = new EditContext(modelo);
        mensajes = new ValidationMessageStore(contexto);
        // Cuando la persona cambia un campo marcado, el mensaje de ese campo se va: ya no describe lo que hay. Después
        // se avisa del cambio, para que los mensajes se vuelvan a dibujar.
        contexto.OnFieldChanged += (_, e) =>
        {
            mensajes.Clear(e.FieldIdentifier);
            contexto.NotifyValidationStateChanged();
        };
    }

    private async Task GuardarAsync()
    {
        if (estado == EstadoDelAlta.Enviando) return;   // un segundo clic no manda un segundo pedido

        mensajes.Clear();
        otrosErrores.Clear();
        contexto.NotifyValidationStateChanged();
        estado = EstadoDelAlta.Enviando;

        enviado = new AltaDeTramoRequest(
            modelo.Codigo,
            string.IsNullOrEmpty(modelo.Superficie) ? null : modelo.Superficie,
            modelo.ProgresivaOrigenKm,
            modelo.ProgresivaDestinoKm);
        resultado = await Cliente.DarDeAltaAsync(enviado);

        estado = resultado.Estado;
        tramo = resultado.Tramo;
        if (estado == EstadoDelAlta.ErrorDeEntrada)
            MarcarLosCampos(resultado);
        contexto.NotifyValidationStateChanged();
    }

    // Cada mensaje de la API va al lado del campo que nombra. Un 422 trae el texto de la regla, y se muestra tal cual;
    // un 400 dice que falta un dato, y el panel pone su texto. Lo que no nombra un campo va arriba, en el aviso.
    private void MarcarLosCampos(ResultadoDelAlta r)
    {
        foreach (var (clave, textos) in r.Errores ?? new Dictionary<string, string[]>())
        {
            var campo = CampoDelFormulario(clave);
            if (campo is null)
            {
                otrosErrores.Add(r.CodigoHttp == 422 ? string.Join(" ", textos) : TextosDelAlta.PedidoNoEntendido);
                continue;
            }
            if (r.CodigoHttp == 422)
                mensajes.Add(contexto.Field(campo), textos);
            else
                mensajes.Add(contexto.Field(campo), TextosDelAlta.FaltaElDato(campo));
        }
        if (r.Errores is null or { Count: 0 })
            otrosErrores.Add(r.Detalle ?? TextosDelAlta.PedidoNoEntendido);
    }

    private static string? CampoDelFormulario(string clave) => clave.ToLowerInvariant() switch
    {
        "codigo" => nameof(FormularioDeAlta.Codigo),
        "superficie" => nameof(FormularioDeAlta.Superficie),
        "progresivaorigenkm" => nameof(FormularioDeAlta.ProgresivaOrigenKm),
        "progresivadestinokm" => nameof(FormularioDeAlta.ProgresivaDestinoKm),
        _ => null,
    };

    private void CargarOtro()
    {
        Preparar();
        estado = EstadoDelAlta.Vacio;
        resultado = null;
        tramo = null;
        enviado = null;
    }

    // El aviso de arriba del formulario: qué pasó y qué hacer. Indisponible es un aviso (probar de nuevo puede andar);
    // los demás, un error.
    private string? Aviso => estado switch
    {
        EstadoDelAlta.ErrorDeEntrada => TextosDelAlta.ResumenDeEntrada,
        EstadoDelAlta.SinPermiso => TextosDelAlta.SinPermiso,
        EstadoDelAlta.Indisponible => TextosDelAlta.Indisponible,
        EstadoDelAlta.ErrorInesperado => TextosDelAlta.Inesperado(resultado?.CodigoHttp),
        _ => null,
    };

    // Sin aviso, la región no lleva clase: no se ve, pero está.
    private string? ClaseDelAviso => Aviso is null ? null
        : estado == EstadoDelAlta.Indisponible ? "alerta alerta--aviso" : "alerta alerta--error";
}
```

Dos decisiones que pide la documentación. La primera: cuando la persona cambia un campo marcado, el manejador de `OnFieldChanged` borra su mensaje y avisa del cambio. La documentación de Microsoft sobre la validación de los formularios de Blazor (en adelante, `MS-FV`) dice: «Clear or replace the affected messages and call `NotifyValidationStateChanged`» (sección «Add validation through `EditContext`»). La prueba «corregir el campo» pasa con la llamada (`SALIDA.md`, paso 4), y también pasaba sin ella, en la corrida anterior del ejemplo; lo probable es que entonces alcanzara porque el cambio del campo vuelve a dibujar la página, que contiene el formulario, pero es una inferencia, SIN VERIFICAR. Con la llamada, la pantalla no depende de eso. La segunda: el contenedor del aviso, con `role="alert"`, está siempre en la página, vacío y sin clase cuando no hay aviso; lo que entra y sale es su contenido. `MS-FV` lo pide para la región viva: «Keep the wrapper rendered even when there are no errors, so the live region exists before its content changes» (sección «Display validation messages»). El HTML que manda el servidor al abrir la pantalla ya lo trae: `<div role="alert" aria-atomic="true"></div>` (`SALIDA.md`, paso 10).

`Formato.Km` y las clases `crumb`, `head`, `section-label`, `panel` y `field` vienen del cascarón ([U-N4.9](#u-n4-9)). El aspecto de los estados son estas reglas, que se suman a `wwwroot/css/panel.css` después de la regla `.badge` y antes del bloque «Foco visible y movimiento reducido» (en el cascarón, después de la línea 204), sólo con tokens del sistema de diseño ([T-N4.4.4](#t-n4-4-4)):

```css
/* ---------- El formulario y los avisos del alta (EJ-N4.10) ---------- */
.alta { display: flex; flex-direction: column; gap: 16px; max-width: 640px; }
.form {
    display: flex; flex-direction: column; gap: 16px; padding: 20px;
    background: var(--surface); border: 1px solid var(--line); border-radius: var(--radius-sm);
}
.form__field { display: flex; flex-direction: column; gap: 4px; }
.form__label { font-weight: 600; }
.form__input {
    padding: 8px 12px; font: inherit; color: var(--ink);
    background: var(--surface); border: 1px solid var(--muted); border-radius: var(--radius-sm);
}
.form__input.invalid { border-color: var(--danger); }
.form__hint { font-size: .85rem; color: var(--ink-soft); }
.form__actions { display: flex; gap: 8px; }
/* El mensaje de un campo lo escribe ValidationMessage, con esta clase. */
.validation-message { font-size: .9rem; font-weight: 600; color: var(--danger); }
.btn--secundario { background: var(--surface); color: var(--ink); border-color: var(--line); }
.btn--secundario:hover { background: var(--primario-tint-2); }
.alerta { padding: 12px 16px; border-radius: var(--radius-sm); border: 1px solid; color: var(--ink); }
.alerta--error { background: var(--danger-tint); border-color: var(--danger); }
.alerta--aviso { background: var(--warning-tint); border-color: var(--warning); }
.alerta--exito { background: var(--success-tint); border-color: var(--success); }
.form__input:focus-visible {
    outline: 2px solid var(--primario);
    outline-offset: 2px;
}
```

Lo que midió la corrida (`SALIDA.md`, paso 4). Cada prueba del flujo dibuja la pantalla con bUnit, le hace contestar al `HttpClient` un manejador falso y mira `data-estado`. El estado `Enviando`, con la API sin contestar todavía:

```text
mientras la API no contesta:
  estado: Enviando
  codigo = «RN99990040»
  superficie = «Pavimentada»
  origen = «20»
  destino = «31.5»
  botón: «Guardando…» (deshabilitado)
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
```

Y el paso 10: con el panel corriendo, `/tramos/nuevo` responde 200 con `data-estado="Vacio"`, los cuatro campos y «Guardar».

**Falla provocada 2: sin la guarda de `Enviando`, un segundo envío manda un segundo pedido** (`SALIDA.md`, paso 12). Se borra la primera línea de `GuardarAsync`, la que vuelve si la pantalla ya está enviando:

```text
$ diff /tmp/AltaDeTramo.razor src/EJ-N4.10.Tramos.Panel/Components/Pages/AltaDeTramo.razor
125d124
<         if (estado == EstadoDelAlta.Enviando) return;   // un segundo clic no manda un segundo pedido
```

La prueba `Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido` envía el formulario dos veces seguidas, antes de que conteste la API, y falla:

```text
mientras la API no contesta:
  estado: Enviando
  codigo = «RN99990040»
  botón: «Guardando…» (deshabilitado)
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  pedido: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
  Failed Enviando_Guardar_deshabilitado_y_un_segundo_envio_no_manda_otro_pedido [373 ms]
  Error Message:
     un solo POST
Assert.That(manejador.Pedidos, Has.Count.EqualTo(1))
  Expected: property Count equal to 1
  But was:  2
```

Lo que enseña: el botón seguía deshabilitado y aun así salieron dos pedidos. Deshabilitar el botón es lo que ve la persona; la guarda en el código es lo que impide el segundo alta. El estado `Enviando` vale por las dos cosas juntas. Cómo se muestra un botón en curso es de [T-N4.4.6](#t-n4-4-6).

Las pruebas de la pantalla están en `tests/EJ-N4.10.Tramos.Panel.Tests/Alta/` (`FlujoDelAltaTests.cs`, `AltaContraLaApiTests.cs`, y dos ayudantes, `ManejadorFalso.cs` y `Pantalla.cs`); no se transcriben aquí porque cómo se escribe una prueba con bUnit es de la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)), y el lector las copia de la carpeta.

#### 5. Preguntas guía

- «¿Cada pantalla relevante tiene documentados sus seis estados mínimos, o solo el camino feliz?» (`DOC-UX`). Hacé la cuenta con la pantalla del bacheo antes de construirla.
  *Pista:* la cita de `DOC-UX` en la primera pregunta de la parte 2, la columna «Mínimo» de la parte 4 y la fila E2 de la parte 3.
- ¿A qué valor de `SurfaceState` corresponde cada uno de los seis, y cuál falta? ¿Qué harías si tu pantalla tuviera que usar ese tipo?
  *Pista:* la tabla de la parte 4 que pone lado a lado el mínimo, `SurfaceState` y `EstadoDelAlta`, y lo que midió la corrida de EJ-N4.3.
- ¿Puede la pantalla mostrar dos estados a la vez? Buscá dos variables que digan cosas del estado; si las hay, ¿cuál es la combinación imposible?
  *Pista:* la segunda pregunta de la parte 2 y la primera fila de la parte 6.
- Para cada estado, ¿qué acción saca a la persona de él? Un estado sin salida es una pantalla trabada.
  *Pista:* la columna «Qué lo abandona» de la tabla de estados, en la parte 4, y su campo en la plantilla de la parte 7.
- ¿Cuándo no aplica? En un componente que sólo muestra un dato que ya tiene (una etiqueta, un ícono), no hay espera ni error: el inventario tiene una fila y no hace falta un tipo.
  *Pista:* la primera pregunta de la parte 2: para qué pantallas pide el mínimo sus estados.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `bool enviando; bool huboError; string? mensaje;` | Un solo `EstadoDelAlta estado;` del que se deriva lo demás |
| La tabla con «Qué se muestra» y nada más | La tabla con lo que se muestra, lo que se puede hacer, el texto exacto y qué lo abandona |
| Seis estados copiados de la guía de UX sin pensar en la pantalla | Los estados de la pantalla, y una línea que dice cómo cubren los seis mínimos y cuál no aplica |
| El botón deshabilitado como única defensa contra el doble envío | La guarda en el código, probada con su falla provocada |
| «Sin permiso» olvidado porque la API todavía no pide identidad | El estado declarado y probado con la API falsa; la prueba real llega con la identidad ([U-N4.5](#u-n4-5)) |

**Antipatrones.** El mockup como especificación (`DOC-UX`). El estado deducido de los datos («si `tramo` no es null, salió bien»): cuando la lectura del 201 falla, el tramo falta y la pantalla no sabría qué mostrar; en el código de EJ-N4.10 el estado es `Exito` aunque el tramo leído falte, y el aviso usa el código enviado (lectura del código: esa rama no se corrió, SIN VERIFICAR). El spinner que tapa el formulario: lo cargado tiene que seguir a la vista en `Enviando`.

**Puntos clave.**
- El inventario lista todas las caras de la pantalla, con lo que se ve, lo que se puede hacer y la salida de cada una.
- Los seis mínimos de la guía de UX son una vara para contrastar, no una lista para copiar.
- Un solo dato de estado, una enumeración, evita las combinaciones imposibles.
- `data-estado` deja que una prueba lea el estado sin adivinarlo por el HTML.
- La pantalla está en `Enviando` por el botón y por la guarda; sin la guarda, salen dos pedidos.

#### 7. Anexo

Plantilla comentada de la tabla de estados (la segunda mitad del archivo `FLU-<NOMBRE>.md`):

| Columna | Pregunta que la completa |
| --- | --- |
| Estado | ¿Con qué nombre lo llama el código? (el valor de la enumeración) |
| Qué se muestra | ¿Qué hay en la pantalla: qué avisos, qué campos, con qué contenido? ¿Lo cargado sigue? |
| Qué puede hacer la persona | ¿Qué acciones tiene a mano, y cuáles no? |
| Texto exacto | ¿Qué lee, palabra por palabra? (las reglas de redacción, en [T-N4.2.3](#t-n4-2-3)) |
| Qué lo abandona | ¿Qué acción o respuesta lo cambia, y a qué estado? |

Debajo de la tabla, dos párrafos: cómo cubren los estados los seis mínimos de la guía de UX (y los dos de Blazor Interactive Server), y lo que el flujo no decide.

**Lista de verificación.**
- [ ] Cada caja de estado del flujo tiene su fila, y cada fila, su valor en la enumeración.
- [ ] Los seis mínimos están cubiertos, o la línea de debajo dice por qué no aplica alguno.
- [ ] Ningún estado de error borra lo cargado.
- [ ] Cada estado tiene una salida.
- [ ] La pantalla deriva todo de un solo dato de estado y lo expone para las pruebas.
- [ ] El doble envío está impedido en el código y probado.

**Fuentes.**
- `DOC-UX` (completa en las «Fuentes» de [T-N4.2.1](#t-n4-2-1)): L93, L103, L381; y el contexto `CTX-1`, en Lab-Documentos, revisión `19fa5b9`, `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/00-Marco-de-Referencia/Contextos.md`, L26.
- Lab-E2E.WebBlazor (repositorio público), https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`: `src/MovilidadUrbana.Web/Components/Shared/SurfaceState.cs` (L8-L10, L12-L43), `Components/Pages/Localidades.razor` (L17, L194-L195, L202-L203) y `Components/Pages/Localidades.razor.cs` (L166-L167).
- React, *Reacting to Input with State*, https://react.dev/learn/reacting-to-input-with-state (consultada el 2026-12-09): «Step 1: Identify your component's different visual states», «Step 4: Remove any non-essential state variables».
- Microsoft Learn, *ASP.NET Core Blazor forms validation* (`MS-FV`), https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Add validation through `EditContext`» y «Display validation messages».
- `Ejemplos/01-Clean/EJ-N4.3-Estados-De-Superficie/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md` del repositorio de guías (corridas del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).

<a id="t-n4-2-3"></a>
### T-N4.2.3 Microcopy de error

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C5 · Ejemplos: EJ-N4.10 (AC, ver la [apertura](#u-n4-2); aquí, los textos, el 422 que nombra su campo y la falla provocada 1); EJ-N4.3 (ver [T-N4.2.2](#t-n4-2-2); aquí, sus textos de estado)

#### 1. Resumen ejecutivo

**Qué se aprende.** A redactar lo que lee la persona cuando una operación falla, de modo que sepa qué pasó y qué hacer; a poner el mensaje de una regla al lado del dato que la rompió; y a reconocer el mensaje genérico, el que sólo dice un código, como un error del panel.

**Qué se necesita.** La tabla de estados de [T-N4.2.2](#t-n4-2-2) y el 422 de [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3).

Cuando el alta falla, la persona lee algo. Puede leer «Error 422», o puede leer «La ruta RN1234 no existe.» debajo del código que tipeó, con el resto de lo cargado intacto. Las dos pantallas describen el mismo rechazo de la API, y la primera deja a la persona sin saber qué hacer. El microcopy son las reglas para escribir esos textos. Esta sección las aplica a los siete estados del alta, junta los textos en un solo archivo, y hace que la API diga qué dato rompió cada regla para que el panel pueda poner el mensaje en su lugar sin adivinarlo.

#### 2. Definición

Un término de apoyo. **Microcopy** es el texto corto de una interfaz: rótulos, botones, ayudas y mensajes.

**¿Qué le dice la pantalla a la persona cuando la operación falló, para que sepa qué pasó y qué hacer?**

**Respuesta: el mensaje de error, escrito con las reglas del microcopy: qué pasó, en las palabras de la persona, y qué hacer a continuación.**

La guía de UX de Lab-Documentos pone ahí el límite: «El mensaje de error es el lugar donde el microcopy deja de ser cosmético: «Error 409» y «Esa sala se acaba de ocupar; hay tres horarios cercanos disponibles» describen el mismo evento y producen dos productos distintos» (`DOC-UX`). Resuelve que la persona pueda seguir sola. En el alta, cada aviso de error tiene las dos mitades: «No se pudo guardar: el servicio de tramos no responde.» (qué pasó) «Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.» (qué hacer). **Qué no es:**
- **El código del error.** El 422 es para el programa que llama: le dice a `ClienteDeTramos` qué rama tomar ([T-N4.2.1](#t-n4-2-1)). La persona no tiene por qué saber qué es un 422. La norma lo define en términos del servidor: el servidor «was unable to process the contained instructions» ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.21), §15.5.21); el mensaje lo traduce a lo que la persona hizo.
- **Un adorno.** Cambiar «Error» por «¡Ups! Algo salió mal» no agrega qué pasó ni qué hacer: es el mismo mensaje genérico con otro tono.
- **La regla.** El texto de una regla del tramo («La progresiva de destino tiene que ser mayor que la de origen.») lo escribe quien decide la regla, el dominio o el caso de uso; el panel lo muestra tal cual. Dónde vive la regla es de [T-N4.3.3](#t-n4-3-3).

**¿Cómo sabe el panel debajo de qué campo va el mensaje de una regla, sin leer el texto?**

**Respuesta: porque la API lo dice: el rechazo publica el mensaje bajo el nombre del campo del pedido, en `errors`, con la misma forma que el 400.**

Resuelve el mensaje en su lugar sin que el panel repita la regla ni busque palabras en el texto. En [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3) el 422 traía el mensaje sólo en `detail`, sin campo; con eso, el panel sólo podía ponerlo arriba, lejos del dato. Para este capítulo, la excepción del dominio lleva el campo que rompió la regla, y el controlador lo publica en `errors` (parte 4). EJ-N4.11 y EJ-N4.20 usan otra forma del mismo 422, con el campo en `Extensions["dato"]` ([T-N4.3.2](#t-n4-3-2)). El código no da un criterio para elegir: en los tres ejemplos el 422 sale de la misma excepción del dominio, con el campo que rompió la regla, y la validación del modelo es el 400, con `errors`. Las dos formas son una deuda de esta versión de la guía. Unificarlas queda para la siguiente, y arrastra a lo que lee `dato`: EJ-N4.11, EJ-N4.20, EJ-N5.9, EJ-N12.26 y la API y las pruebas de ID-1. Microsoft documenta, para los formularios de Blazor, que un mensaje asociado a un campo va a ese campo: «Validation results that identify a member are associated with that field. Results without a member name are associated with the model and appear in a validation summary rather than a field's `ValidationMessage` component» (`MS-FV`, «When validation runs»). La pantalla hace lo mismo con lo que manda la API. **Qué no es:** validar en el panel. El panel no sabe que la ruta `RN1234` no existe; sólo sabe que la API dijo que el campo `Codigo` rompió una regla, y con qué texto.

**¿Qué pasa con el texto que manda el framework cuando al pedido le falta un dato?**

**Respuesta: el panel no lo muestra; pone el suyo, por campo, porque el del framework está en inglés y habla del pedido, no de la persona.**

El 400 de la API, por la superficie que falta, trae dos textos: «The Superficie field is required.» y «The Superficie field does not equal any of the values specified in AllowedValuesAttribute.» (`SALIDA.md`, paso 7). La persona no tipeó ningún «field» ni sabe qué es `AllowedValuesAttribute`; lo que necesita leer es «Elegí la superficie: pavimentada o no pavimentada.». **Qué no es:** traducir el mensaje del framework palabra por palabra: «El campo Superficie es obligatorio» sigue sin decir qué valores hay.

El artefacto que deja la sección, los textos del alta en un solo archivo y el 422 con su campo, cierra el capítulo: con el flujo, la tabla y los textos, la pantalla del alta está especificada entera. El formulario que la usa se completa en [U-N4.3](#u-n4-3), y la prueba con una persona de carga, en [U-N4.7](#u-n4-7).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los textos de los siete estados del alta del tramo y el mensaje de cada regla en su campo | C4: la superficie que falta tiene su texto («Elegí la superficie: pavimentada o no pavimentada.»), que nombra los valores del catálogo. C5: el código vacío dice «El código de tramo es obligatorio.» debajo del código |
| E2 | La pregunta guía del núcleo: ¿qué texto muestra el alta del bacheo cuando el centro rechaza un valor de catálogo? Lo responde EJ-N4.11, en [U-N4.3](#u-n4-3) | C5: igual que en E1 |
| E7 | La etiqueta de cada campo es la del diccionario del caso: el texto es parte de lo que la tarea entrega | — |
| E3 a E6 · No aplica | E3 se trabaja desde QGIS; E4 no cambia los textos; E5 es de la app de la guía 7; E6 queda fuera del compromiso | — |

**En C1, B frente a C.** Con B, los textos se escriben en la tabla de estados antes de la pantalla. Con C, la tabla con sus textos va a la especificación, y la prueba que compara el texto exacto es la compuerta: un agente que genera «Ocurrió un error» no la pasa.

#### 4. Ejemplos concretos

**EJ-N4.3 (ver [T-N4.2.2](#t-n4-2-2)).** De él, aquí se usan sus textos de estado, cada uno con su papel. En la pantalla, el vacío de filtrado tiene un título y un cuerpo que dice qué pasó: «Ninguna localidad coincide con el filtro» y «Hay localidades cargadas; ninguna cumple lo que buscaste.», con la acción «Limpiar el filtro» (`Localidades.razor:L202-L203`). Para el lector de pantalla, el anuncio dice lo mismo en una línea: «Ninguna localidad coincide con el filtro.» (`Localidades.razor.cs:L167`). Los dos dicen qué pasó con lo que la persona hizo (filtró), no que «no hay datos»; el de la pantalla, además, dice qué hacer. La región que anuncia está siempre en la página, aunque no tenga texto (`Localidades.razor:L17`; todo en `1f02f40`).

**EJ-N4.10 (AC, ver la [apertura](#u-n4-2)): los textos, el 422 con su campo y la falla provocada 1.** Los textos del alta, en un solo archivo, completo (se escribe a mano):

```csharp
// src/EJ-N4.10.Tramos.Panel/Alta/TextosDelAlta.cs
namespace Tramos.Panel.Alta;

/// <summary>
/// El microcopy de la pantalla de alta, en un solo lugar: lo que la persona lee en cada estado. Cada mensaje de error
/// dice qué pasó y qué hacer, y ninguno muestra un código como única explicación. Los textos de las reglas del alta
/// (los 422) no están aquí: los escribe el dominio o el caso de uso, y la pantalla los muestra tal cual, al lado del
/// campo que nombran.
/// </summary>
public static class TextosDelAlta
{
    public const string Guardar = "Guardar";
    public const string Guardando = "Guardando…";

    /// <summary>Arriba del formulario, cuando la API rechazó uno o más datos (400 o 422).</summary>
    public const string ResumenDeEntrada = "No se guardó el tramo: revisá los datos marcados y volvé a guardar.";

    /// <summary>Un rechazo de la API que no nombra un campo del formulario.</summary>
    public const string PedidoNoEntendido = "El servicio de tramos no entendió el pedido. Revisá los datos y volvé a guardar.";

    public const string SinPermiso =
        "No tenés permiso para dar de alta tramos. Si lo necesitás, pedíselo a quien administra el panel.";

    public const string Indisponible =
        "No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; "
        + "probá guardar de nuevo en unos minutos.";

    public static string Inesperado(int? codigoHttp) =>
        $"No se pudo guardar por un error del servicio de tramos (respuesta {codigoHttp}). Lo que cargaste sigue en el "
        + "formulario. Si vuelve a pasar, avisale a quien administra el panel.";

    public static string Exito(string? codigo) => $"Tramo {codigo} guardado.";

    /// <summary>
    /// El 400 dice que al pedido le falta un dato (la forma del contrato). El texto del framework está en inglés y
    /// habla del pedido, no de la persona: el panel pone el suyo, por campo.
    /// </summary>
    public static string FaltaElDato(string campo) => campo switch
    {
        nameof(FormularioDeAlta.Codigo) => "Escribí el código del tramo.",
        nameof(FormularioDeAlta.Superficie) => "Elegí la superficie: pavimentada o no pavimentada.",
        nameof(FormularioDeAlta.ProgresivaOrigenKm) => "Escribí la progresiva de origen, en km.",
        nameof(FormularioDeAlta.ProgresivaDestinoKm) => "Escribí la progresiva de destino, en km.",
        _ => PedidoNoEntendido,
    };
}
```

Un solo mensaje muestra un código, el inesperado, y no como única explicación: «(respuesta 500)» es para quien administra, que es a quien el texto le pide avisar.

**El 422 que nombra su campo.** Del lado de la API cambian tres cosas de la cadena de la guía 1, en la copia que es este ejemplo. La excepción del dominio lleva el campo; el archivo, completo (se escribe a mano):

```csharp
// src/EJ-N4.10.Tramos.Domain/DomainException.cs
namespace Tramos.Domain;

/// <summary>Se lanza cuando una operación violaría una regla del tramo.</summary>
public class DomainException : Exception
{
    public DomainException(string message, string? campo = null) : base(message) => Campo = campo;

    /// <summary>
    /// El dato del tramo que rompió la regla (Codigo, Superficie, ProgresivaOrigenKm o ProgresivaDestinoKm), o null si
    /// la regla no es de un dato. Lo usa quien muestra el rechazo: la API lo publica en «errors», bajo ese nombre, y el
    /// panel pone el mensaje al lado de ese campo. La regla sigue aquí: el campo sólo dice dónde se rompió.
    /// </summary>
    public string? Campo { get; }
}
```

Cada `throw` de una regla suma el campo como segundo argumento, sin cambiar el texto, y `RevisarPrecision` recibe el campo como tercer parámetro. Son doce líneas en tres archivos, todas las que cambian (medidas con `diff` contra el cascarón, EJ-N4.19); cada `-` es la línea de antes y cada `+`, la que la reemplaza:

```diff
// src/EJ-N4.10.Tramos.Domain/CodigoDeTramo.cs (L24 y L34)
-            throw new DomainException("El código de tramo es obligatorio.");
+            throw new DomainException("El código de tramo es obligatorio.", nameof(Tramo.Codigo));
-                + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).");
+                + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).", nameof(Tramo.Codigo));

// src/EJ-N4.10.Tramos.Domain/Tramo.cs (L53, L55-L57, L59, L75, L78 y L80)
-            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
+            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.", nameof(Superficie));
-            throw new DomainException("La progresiva de origen no puede ser negativa.");
-        RevisarPrecision(progresivaOrigenKm, "de origen");
-        RevisarPrecision(progresivaDestinoKm, "de destino");
+            throw new DomainException("La progresiva de origen no puede ser negativa.", nameof(ProgresivaOrigenKm));
+        RevisarPrecision(progresivaOrigenKm, "de origen", nameof(ProgresivaOrigenKm));
+        RevisarPrecision(progresivaDestinoKm, "de destino", nameof(ProgresivaDestinoKm));
-            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.");
+            throw new DomainException("La progresiva de destino tiene que ser mayor que la de origen.", nameof(ProgresivaDestinoKm));
-    private static void RevisarPrecision(decimal progresivaKm, string cual)
+    private static void RevisarPrecision(decimal progresivaKm, string cual, string campo)
-            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.");
+            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.", campo);
-            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.");
+            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.", campo);

// src/EJ-N4.10.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs (L29 y L33)
-            throw new DomainException($"La ruta {codigo.Ruta} no existe.");
+            throw new DomainException($"La ruta {codigo.Ruta} no existe.", nameof(Tramo.Codigo));
-            throw new DomainException($"Ya existe un tramo con el código {codigo}.");
+            throw new DomainException($"Ya existe un tramo con el código {codigo}.", nameof(Tramo.Codigo));
```

Y el controlador separa los rechazos con campo de los que no lo tienen. El método del alta, completo (el resto de `TramosController.cs` no cambia; se suma `using Microsoft.AspNetCore.Mvc.ModelBinding;`):

```csharp
// src/EJ-N4.10.Tramos.WebAPI/Controllers/TramosController.cs, el método Alta
/// <summary>POST /api/tramos: el alta, como en EJ-N3.3. El caso de uso valida, guarda y confirma.</summary>
[HttpPost]
public async Task<IActionResult> Alta(AltaDeTramoRequest request, CancellationToken ct)
{
    Guid id;
    try
    {
        id = await _alta.Handle(ACommand(request), ct);
    }
    catch (DomainException ex) when (ex.Campo is null)
    {
        return Problem(
            title: "El tramo no cumple una regla del alta.",
            detail: ex.Message,
            statusCode: StatusCodes.Status422UnprocessableEntity);
    }
    catch (DomainException ex)
    {
        // La regla dice qué dato rompió: el rechazo lo publica en «errors», bajo el nombre del campo del pedido,
        // con la misma forma que el 400 de la validación del contrato. Así quien llama (el panel) pone el mensaje
        // al lado del campo, sin leer el texto para adivinarlo.
        var errores = new ModelStateDictionary();
        errores.AddModelError(ex.Campo!, ex.Message);
        return ValidationProblem(
            title: "El tramo no cumple una regla del alta.",
            detail: ex.Message,
            statusCode: StatusCodes.Status422UnprocessableEntity,
            modelStateDictionary: errores);
    }

    return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
}
```

La regla no se mueve: sigue en el dominio y en el caso de uso. El campo sólo dice dónde se rompió. Lo que midió la corrida con `curl` contra la API (`SALIDA.md`, paso 8):

```text
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","errors":{"Codigo":["La ruta RN1234 no existe."]},"traceId":"00-af4a1ade295b1eac70ee72c9e8f50633-9628a8a141981e47-00"}
```

Y la pantalla, contra esa API por loopback, con el mensaje debajo del código y lo cargado intacto (`SALIDA.md`, paso 9; sin API, con un manejador falso, el paso 4 da lo mismo):

```text
alta de «RN12340010», «Pavimentada», de «0» a «5»:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN12340010» [marcado] -> La ruta RN1234 no existe.
  superficie = «Pavimentada»
  origen = «0»
  destino = «5»
  botón: «Guardar»
```

Y el 400 de la superficie, con el texto del panel en lugar del del framework:

```text
después del 400:
  estado: ErrorDeEntrada
  aviso (alerta alerta--error): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  codigo = «RN99990040»
  superficie = «» [marcado] -> Elegí la superficie: pavimentada o no pavimentada.
```

Los otros siete textos del 422 están en la tabla de `FLU-ALTA-TRAMO.md` ([T-N4.2.1](#t-n4-2-1), parte 4), cada uno medido contra la API con su campo (`SALIDA.md`, paso 7: las 10 pruebas de `RechazoPorCampoTests`, en verde).

**Falla provocada 1: el panel trata el 422 como cualquier error** (`SALIDA.md`, paso 11). Se borra del cliente la línea `case HttpStatusCode.UnprocessableEntity:`, y el 422 cae en el `default`:

```text
$ diff /tmp/ClienteDeTramos.cs src/EJ-N4.10.Tramos.Panel/Alta/ClienteDeTramos.cs
44d43
<                 case HttpStatusCode.UnprocessableEntity:
```

Contra la API, la misma ruta que no existe se vuelve un error genérico, y la prueba falla:

```text
alta de «RN12340010», «Pavimentada», de «0» a «5»:
  estado: ErrorInesperado
  aviso (alerta alerta--error): No se pudo guardar por un error del servicio de tramos (respuesta 422). Lo que cargaste sigue en el formulario. Si vuelve a pasar, avisale a quien administra el panel.
  codigo = «RN12340010»
  botón: «Guardar»
  Failed Una_ruta_que_no_existe_el_mensaje_va_debajo_del_codigo [358 ms]
  Error Message:
     Assert.That(Estado(cut), Is.EqualTo(esperado))
  Expected string length 14 but was 15. Strings differ at index 5.
  Expected: "ErrorDeEntrada"
  But was:  "ErrorInesperado"
```

Sin API, las cuatro pruebas del 422 fallan igual (4 de 4). Lo que enseña: el texto genérico no lo escribió nadie a propósito; salió de una rama que faltaba. La persona lee «respuesta 422», no sabe qué dato corregir y llama a quien administra por un error que era suyo. El mensaje de error depende de que el flujo tenga la rama.

#### 5. Preguntas guía

- «¿La etiqueta que usa la interfaz coincide con el término del glosario, del SRS y del modelo de datos?» (`DOC-UX`). ¿«Progresiva de origen» es el nombre del diccionario del caso? ¿Y «Código»?
  *Pista:* la fila E7 de la parte 3 y las etiquetas de la pantalla en la parte 4; se responde contra el diccionario v1 de `Caso-De-Estudio.md`.
- ¿Qué texto muestra el alta del bacheo cuando el centro rechaza un valor de catálogo, y debajo de qué campo va?
  *Pista:* la fila E2 de la parte 3: se responde con EJ-N4.11, en [U-N4.3](#u-n4-3), y con la segunda pregunta de la parte 2.
- Leé cada aviso del alta tapando la segunda mitad: ¿dice qué pasó? Tapá la primera: ¿dice qué hacer?
  *Pista:* la primera pregunta de la parte 2 (las dos mitades de un mensaje) y los textos del alta, en la parte 4.
- ¿Quién escribe el texto de una regla, y qué pasaría si el panel tuviera su propia copia?
  *Pista:* la segunda pregunta de la parte 2 y «El 422 que nombra su campo», en la parte 4.
- ¿Cuándo no aplica? Cuando la pantalla no puede fallar por algo que la persona haga o pueda resolver (una página de ayuda estática): ahí no hay mensaje de error propio, y lo que falle es del servidor ([U-N4.1](#u-n4-1)).
  *Pista:* la primera pregunta de la parte 2: a quién le habla el mensaje y qué puede hacer.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Error 422» | «La ruta RN1234 no existe.» debajo del código, con lo cargado intacto |
| «Ocurrió un error. Intente nuevamente.» para todo | Un texto por estado: indisponible invita a reintentar; inesperado pide avisar, porque reintentar no lo arregla |
| «The Superficie field is required.» | «Elegí la superficie: pavimentada o no pavimentada.» |
| El panel busca «ruta» en el texto para saber qué campo marcar | La API dice el campo en `errors`; el panel no lee el texto |
| Los textos sueltos por la pantalla | Los textos en un archivo; los de las reglas, donde está la regla |
| «Tramo guardado» antes de que la API conteste | «Tramo RN99990040 guardado.» sólo con el 201, con el código que guardó la API ([T-N4.3.5](#t-n4-3-5)) |

**Antipatrones.** El código como mensaje (`DOC-UX`). El mensaje que culpa («Dato inválido») sin decir cuál ni por qué. El mensaje que borra: un error que vacía el formulario obliga a tipear todo de nuevo. La regla copiada en el panel para «mejorar el mensaje»: el día que la regla cambie en el centro, el panel dirá otra cosa. El aviso que nace junto con su texto: `MS-FV` pide, para el contenedor con `role="alert"`, «Keep the wrapper rendered even when there are no errors, so the live region exists before its content changes» («Display validation messages»); EJ-N4.3 deja su región siempre en la página (`Localidades.razor:L17`), y EJ-N4.10 también (parte 4). Que un lector de pantalla anuncie el aviso pide un navegador: SIN VERIFICAR.

**Puntos clave.**
- Cada mensaje de error dice qué pasó y qué hacer.
- El texto de una regla lo escribe quien la decide; el panel lo muestra en el campo que la API nombra.
- El texto del framework no llega a la persona: el panel pone el suyo.
- Un mensaje genérico suele ser una rama que falta en el flujo.

#### 7. Anexo

Plantilla comentada de un mensaje de error (una fila de la tabla de estados, columna «Texto exacto», o una entrada de `TextosDelAlta`):

| Parte | Pregunta que la completa |
| --- | --- |
| Qué pasó | ¿Qué no ocurrió, dicho con las palabras de la persona y no del servidor? («No se pudo guardar») |
| Por qué, si se sabe | ¿Qué causa puede entender la persona? («el servicio de tramos no responde») |
| Qué pasa con lo cargado | ¿Lo tipeado sigue? («Lo que cargaste sigue en el formulario») |
| Qué hacer | ¿Cuál es el paso siguiente, y quién lo da? («probá guardar de nuevo en unos minutos»; «avisale a quien administra el panel») |
| Dónde va | ¿Arriba, como aviso, o debajo del campo que lo causó? |
| Quién lo escribe | ¿El panel (estado de la pantalla, forma del pedido) o quien decide la regla (422)? |

**Lista de verificación.**
- [ ] Ningún mensaje tiene un código HTTP como única explicación.
- [ ] Cada mensaje de error dice qué pasó y qué hacer.
- [ ] Cada rechazo de una regla va debajo del campo que nombra la API, con lo cargado intacto.
- [ ] Ningún texto del framework en inglés llega a la pantalla.
- [ ] Las etiquetas de los campos son los nombres del diccionario del caso.
- [ ] Los textos del panel están en un solo archivo, y cada uno tiene su prueba con el texto exacto.

**Fuentes.**
- `DOC-UX` (completa en las «Fuentes» de [T-N4.2.1](#t-n4-2-1)): L105, L387.
- Lab-E2E.WebBlazor, revisión `1f02f40` (completa en las «Fuentes» de [T-N4.2.2](#t-n4-2-2)): `src/MovilidadUrbana.Web/Components/Pages/Localidades.razor` (L17, L202-L203) y `Components/Pages/Localidades.razor.cs` (L167).
- RFC 9110, *HTTP Semantics*, https://www.rfc-editor.org/rfc/rfc9110.html (consultada el 2026-12-09): §15.5.21.
- `MS-FV` (completa en las «Fuentes» de [T-N4.2.2](#t-n4-2-2)): «When validation runs», «Add validation through `EditContext`», «Display validation messages».
- `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`).

<a id="u-n4-3"></a>
## U-N4.3 Formularios, validación y ABM

Marca PPS: esencial. El compromiso de la PPS pide la «alta, modificación y consulta de un tramo con superficie» y el «Bacheo con valores de catálogo, modificación; rechazo de datos inválidos según el diccionario». [T-N4.3.4](#t-n4-3-4), el orden y el paginado, va «sin fuente en el Plan»: el compromiso pide la consulta, no su orden ni su paginado.

**Qué es.** La persona de carga necesita dar de alta un tramo, encontrarlo entre muchos, corregirlo y, si se cargó por error, darlo de baja; y registrar un bacheo sobre un tramo que ya existe. A ese conjunto de pantallas se lo llama **ABM**: alta, baja y modificación. Esta unidad enseña a construirlo de modo que **la pantalla no decida ninguna regla**: el formulario manda lo escrito a la API, la API llega al caso de uso y al dominio, y el rechazo vuelve y queda escrito debajo del campo que lo causó. También enseña a mostrar muchos tramos a la vez, a dejar el orden y la página en la dirección, y a avisar que algo se guardó sólo cuando el servidor lo confirmó.

Dos límites, para no buscar lo que no está. **La modificación del bacheo** (HC-6: corregir el área y marcarlo reparado) no tiene pantalla en esta unidad: la API de los ejemplos de esta guía no la publica todavía (el contrato de [T-N3.2.3](Arquitectura-NET-Clean-3-API.md#t-n3-2-3) no cubre HC-6), y cuando la publique, su formulario es el de la modificación del tramo ([T-N4.3.1](#t-n4-3-1)) con los campos del bacheo. **La baja física del tramo** es del ejemplo: el temario pide una «baja con guarda que nombra el tramo», pero la matriz del caso (`Caso-De-Estudio.md` §6) no tiene una fila de baja ni dice quién puede hacerla.

**Para quién.** El practicante (perfiles A, B y C) que arma el panel del caso, en el alta y la modificación del tramo (E1) y en el alta del bacheo con valores del catálogo (E2), cuando un dato llega fuera del diccionario o la superficie no es una del catálogo (C4). El panel es web, Blazor Interactive Server (C2). E1 a E7 son los escenarios y C1 a C5 los contextos del [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios): además de los de arriba, E3 es la edición de la geometría desde QGIS; E4, la demostración en otra computadora; E5, el relevamiento sin señal; E6, la revisión en oficina, y E7, el paso del problema a las tareas del equipo. C1 es el método, tradicional o SDD, y C3, el alcance ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Qué deja.** El ABM de tramos y el alta de un bacheo en el panel, que llaman a la API por HTTP y muestran el rechazo del centro debajo del campo, con la lista paginada en la dirección y el acuse sólo con el sí del servidor. Se comprueba con los puntos 2 y 3 de la definición de terminado del Plan de Trabajo de la PPS, «regla en la capa de aplicación con pruebas unitarias» y «expuesta en la API y, si escribe, integración contra PostGIS antes de construir la pantalla»: en EJ-N4.20 y EJ-N4.11, las reglas se prueban en el dominio y en el caso de uso sin base, la API se prueba contra PostgreSQL con PostGIS, y el panel se prueba aparte, primero con una API falsa y después contra la API de verdad. Y el lector explica, sin mirar la salida, por qué falla cada una de las cinco fallas provocadas de los dos ejemplos.

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): una página con ruta, un componente con parámetros y eventos, y el circuito.
- [U-N4.2](#u-n4-2) (guía 1, «Flujo e inventario de estados»): el flujo del alta, sus estados y el texto de cada error. Esta unidad construye las pantallas que ese flujo especifica.
- [U-N4.9](#u-n4-9) (guía 1, el cascarón del panel): los dos ejemplos de este capítulo son copias del cascarón con el ABM sumado; las clases de la hoja (`btn`, `dtable`, `msg-state`…) vienen de ahí.
- [U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5) (guía 1, «Application»): el caso de uso, su command y su handler, y la prueba sin base.
- [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1) (guía 1, «Modelo relacional»): el repositorio, la confirmación con la unidad de trabajo y la consulta de sólo lectura.
- [U-N3.1](Arquitectura-NET-Clean-3-API.md#u-n3-1) (guía 1, la API): el controlador, el contrato (`…Request`, `…Response`) y qué quieren decir 201, 204, 400, 404 y 422, con el cuerpo de error estándar, en [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3).
- El asistente de pasos (`Wizard`) y el diálogo de confirmación (`Dialog`): EJ-N4.20 los usa hechos, desde la biblioteca de componentes; se aprenden en el capítulo siguiente, [U-N4.4](#u-n4-4) ([T-N4.4.1](#t-n4-4-1) y [T-N4.4.2](#t-n4-4-2)). Aquí basta saber que `Wizard` muestra un paso por vez y que `Dialog` pregunta antes de actuar.
- Las historias HC-2 a HC-5, el diccionario v1 y el catálogo v1: se dan hechos en `Caso-De-Estudio.md`; las historias se aprenden en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Leer una prueba con bUnit: se da hecho en las pruebas de los ejemplos; se aprende en la guía 2, [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2).
- Correr un contenedor: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno).

**Ejemplo base: EJ-N4.20 (AC), el ABM de tramos.** Lo usan las cinco secciones; cada una muestra los archivos que le tocan.
- **Qué demuestra.** La lista, el alta, la modificación y la baja de tramos en el panel, sobre la API por loopback (la dirección `127.0.0.1`, que apunta al mismo equipo): el orden, el filtro, la página y su tamaño viven en la dirección y la base corta la página; los dos vacíos («todavía no hay tramos» y «ningún tramo coincide con el filtro») son estados distintos; el alta va en dos pasos con el `Wizard`; el rechazo del servidor queda en el modal, debajo de su campo, con lo escrito intacto; el acuse sale del resultado y la lista se vuelve a leer; la baja pasa por la guarda del `Dialog`, que nombra el tramo. Tres fallas provocadas: el acuse puesto antes de llamar a la API, cambiar el orden sin volver a la página 1 y el filtro escrito en LINQ sobre el código.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y PostgreSQL con PostGIS en la imagen `postgis/postgis:18-3.7`, con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías. Es la solución completa en este paso: una copia del último eslabón de la cadena de código de la guía 1 (EJ-N3.16, [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5)) con el panel de EJ-N4.19 ([U-N4.9](#u-n4-9)) y la biblioteca de EJ-N4.13 ([T-N4.4.5](#t-n4-4-5)), con el prefijo `EJ-N4.20.` en cada proyecto. El panel referencia sólo `Contracts` y la biblioteca: no ve Application ni Domain. Las pruebas usan NUnit 4.3.2 y bUnit 2.15.2, las versiones de `Directory.Packages.props`.
- **Resultado esperado.** El de la corrida del 2026-12-10 (`SALIDA.md`, tercera corrida): build con 0 errores y 2 avisos `NU1903` de `Microsoft.Extensions.Validation` 10.0.13, que llega a los proyectos de pruebas por bUnit: una vulnerabilidad publicada del paquete fijado, no del ejemplo, y esta guía no cambia la versión fijada (en la corrida del 2026-12-09, 0 avisos); 191 pruebas en verde sin la API en marcha (50 del dominio, 15 de Application, 39 de Infrastructure, 33 de la API y 54 del panel); las 5 del panel contra la API de verdad, en verde en la tanda, dos veces, cada una sobre la base vaciada y sembrada otra vez (paso 8, más abajo; `SALIDA.md`, cuarta corrida); cada falla provocada deja en rojo las pruebas que la miran (partes 4 de [T-N4.3.2](#t-n4-3-2), [T-N4.3.4](#t-n4-3-4) y [T-N4.3.5](#t-n4-3-5)).
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/` del repositorio de guías, con `README.md`, `sembrar.sql` y `SALIDA.md` (corrida del 2026-12-09, PostgreSQL 18.7 y PostGIS 3.7.0); revisión `e06c32b`.
- **Lo que no se comprobó** (SIN VERIFICAR): la pantalla en un navegador (el foco al abrir el modal, el anuncio del acuse por un lector de pantalla, F5 apretado por una persona); las pruebas miran el HTML que manda el servidor (`curl`) y el que dibuja bUnit.
- **La imagen de PostGIS, por su digest:** `postgis/postgis:18-3.7` es `postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (creada el 2026-12-07), leído con `docker image inspect` el 2026-12-09 sobre la imagen local con esa etiqueta, la que usó la segunda corrida de EJ-N4.11 y EJ-N4.20 (sus `SALIDA.md`, pasos 14 y 15).
- **Los datos.** Los del conjunto de ejemplo del caso (las rutas `RN9999` y `RN9998`, los tramos `RN99990020` y `RN99990030`, el bacheo del km 3,25), más 21 tramos de `RN9998` (`RN99980010` a `RN99980210`, de 5 en 5 km) para tener tres páginas: ILUSTRATIVO.
- **Cómo se corre** (`SALIDA.md` de EJ-N4.20, «Qué se corrió»). Desde la raíz del repositorio de guías se abren dos contenedores, la base y el SDK; las órdenes del capítulo se escriben dentro del SDK, desde la carpeta del ejemplo. Para EJ-N4.11, la carpeta de `-w` es `/repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo` (su `SALIDA.md`).

Las opciones de `docker run` (`--rm`, `-e`, `--tmpfs`, `--network`, `-v`) se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña; aquí van sólo las órdenes de este ejemplo.

```bash
docker run -d --name ej-pg -e POSTGRES_PASSWORD=guias -v ej-pg:/var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:ej-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# la semilla, desde otra terminal, en la raíz del ejemplo:
docker exec -i ej-pg psql -U postgres -d tramos < sembrar.sql
```

Dentro del SDK, la compilación y las 191 pruebas sin la API en marcha (pasos 1 y 14):

```bash
dotnet build EJ-N4.20-ABM-Tramos.slnx
dotnet test EJ-N4.20-ABM-Tramos.slnx --filter Category\!=Api
```

Las 5 pruebas de la categoría `Api` (paso 8) piden la base migrada y sembrada, y la API en marcha; las páginas del paso 10, el panel. Dentro del SDK (`SALIDA.md`, pasos 16 y 17):

```bash
dotnet ef database update --project src/EJ-N4.20.Tramos.Infrastructure --startup-project src/EJ-N4.20.Tramos.WebAPI
# la semilla (arriba), y después:
dotnet run --project src/EJ-N4.20.Tramos.WebAPI --urls http://127.0.0.1:5080 &
Api__BaseUrl=http://127.0.0.1:5080/ dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category=Api --logger "console;verbosity=detailed"
dotnet run --project src/EJ-N4.20.Tramos.Panel --urls http://127.0.0.1:5081 &
curl -s -o /tmp/p.html -w '%{http_code} /tramos?page=3&size=10&orden=codigo\n' 'http://127.0.0.1:5081/tramos?page=3&size=10&orden=codigo'
```

Las otras cuatro direcciones del paso 10 se piden igual: `/tramos?page=1&size=10&orden=-codigo&q=rn9999`, `/tramos?q=zz`, `/tramos?page=abc&size=7&orden=nombre` y `/tramos/8f1c2a3e-0000-4000-8000-000000000020`. Las pruebas escriben en la base: para repetirlas, la base se vacía y se siembra otra vez. En la corrida del 2026-12-10, con la base vaciada y sembrada antes de cada tanda, pasaron las 5, dos veces (`SALIDA.md`, paso 21). En la corrida anterior pasaban 3: `El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube` no encontraba `#alta-codigo` en la tanda y sola pasaba. La espera de `Lista()` termina adentro del dibujo de la lista, mientras el renderer todavía cierra esa vuelta; el clic en «Nuevo tramo» quedaba en cola, y `Click()` de bUnit no espera a que se atienda. Ahora `Lista()` espera a que el renderer quede libre (`cut.InvokeAsync(() => { })`), y las afirmaciones son las mismas (`SALIDA.md`, cuarta corrida).

El segundo ejemplo del capítulo, **EJ-N4.11 (AC), el alta de un bacheo**, se presenta en [T-N4.3.1](#t-n4-3-1) y lo usan también [T-N4.3.3](#t-n4-3-3) y [T-N4.3.5](#t-n4-3-5). **EJ-N4.12 (AC)**, la vista de consulta de sólo lectura del tramo con el estado «sin permiso», es de este capítulo en el temario, pero pide el ingreso: se construye con [U-N4.5](#u-n4-5) y se presenta allí.

**Temas.** [T-N4.3.1 Formularios y validaciones](#t-n4-3-1) · [T-N4.3.2 Grilla y filtro](#t-n4-3-2) · [T-N4.3.3 Dónde vive la regla](#t-n4-3-3) · [T-N4.3.4 Orden y paginado con el estado en la URL](#t-n4-3-4) · [T-N4.3.5 El acuse: el resultado, no la intención](#t-n4-3-5)

<a id="t-n4-3-1"></a>
### T-N4.3.1 Formularios y validaciones

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C5 · Ejemplos: EJ-N4.5 (E\*: `Localidades.razor` de Lab-E2E.WebBlazor, medido y corrido el 2026-12-09 en `1f02f40`); EJ-N4.11 (AC); EJ-N4.20 (AC, ver la [apertura](#u-n4-3); aquí, el modal de la modificación)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir el formulario del alta de un bacheo con `EditForm` de Blazor, que sólo anticipa que no falte nada, manda lo escrito a la API y pone cada rechazo del servidor debajo del campo que nombra, sin borrar lo escrito.

**Qué se necesita.** Una página Interactive Server ([U-N4.1](#u-n4-1)), el flujo y los textos del alta ([U-N4.2](#u-n4-2)) y el contrato de la API con su 400 y su 422 ([T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3)).

Un formulario es la parte de la pantalla donde la persona escribe datos y los manda. Lo tentador es poner en él todas las reglas del diccionario: que la progresiva caiga dentro del tramo, que el área sea mayor que cero. Pero el formulario no puede saber si la progresiva cae dentro del tramo sin preguntarle al servidor, y si repite la regla del área, hay dos copias que alguien va a olvidar cambiar juntas. Esta sección muestra un formulario que decide una sola cosa, que no falte ningún dato, y que deja todo lo demás al centro. El rechazo que vuelve de la API no se muestra como un error general: va al campo, porque la persona tiene que saber qué corregir. Dónde vive cada regla lo trata [T-N4.3.3](#t-n4-3-3).

#### 2. Definición

Un término de apoyo. **ABM** son las siglas de alta, baja y modificación: el conjunto de pantallas con que se mantiene un tipo de dato (en inglés se dice CRUD, por *create, read, update, delete*, que suma la consulta).

**¿Cómo se carga y se corrige un dato sin que la pantalla decida la regla?**

**Respuesta: con un formulario que valida sólo la forma de lo que se manda (que no falte nada) y muestra, al lado de cada campo, el rechazo que devuelve el centro.**

Resuelve que la persona cargue y corrija sin que la regla quede escrita en la pantalla. **Qué no es:** la regla de negocio. La guía de UX de Lab-Documentos lo pone como antipatrón: «"El selector no permite más de cuatro horas" escrito solo en el documento de UX. El día que aparezca una API, la regla no existirá del lado del servidor» (guía de UX de Lab-Documentos, en adelante `DOC-UX`, en `19fa5b9`). En el caso, la API ya existe, y quien la llama sin pasar por el panel no ve ningún formulario: la regla tiene que estar del otro lado ([T-N4.3.3](#t-n4-3-3)).

**¿Qué pieza de Blazor junta lo que la persona va escribiendo, sabe qué campo cambió y qué mensajes tiene cada uno?**

**Respuesta: el componente `EditForm` con su `EditContext`, el objeto que guarda el modelo, el estado de cada campo y sus mensajes de validación.**

Resuelve no llevar a mano, campo por campo, qué se tocó y qué está mal. `EditForm` dibuja un `<form>`; cada campo es un componente de entrada (`InputText`, `InputNumber`) atado a una propiedad del modelo con `@bind-Value`, y `ValidationMessage` muestra los mensajes de un campo. Microsoft lo resume así: «add data annotations validation attributes to the model and place a `DataAnnotationsValidator` component in the `EditForm`», y el envío válido corre sólo si la validación pasa: «The `OnValidSubmit` callback is invoked only when validation succeeds» (`MS-FV`). Una **anotación de datos** es un atributo de C# sobre una propiedad (`[Required]`, obligatorio) que una validación lee. **Qué no es:**
- **Un `<form>` HTML escrito a mano.** También sirve, y EJ-N4.20 lo usa en el modal de la modificación (parte 4), pero entonces la pantalla lleva sus propios mensajes por campo; `EditForm` los lleva en el `EditContext` y marca el campo con las clases `invalid` y `modified`.
- **El validador.** Sin él, las anotaciones no hacen nada: «Without a `DataAnnotationsValidator` component, validation attributes on the model don't participate in the form's validation» (`MS-FV`).

**¿Cómo llega a un campo un mensaje que no escribió la pantalla sino el servidor?**

**Respuesta: con un almacén de mensajes propio, `ValidationMessageStore`, atado al `EditContext`, donde la pantalla agrega el texto del rechazo bajo el campo que el rechazo nombra.**

Resuelve que el 422 del centro se lea al lado del dato. Microsoft lo nombra entre las piezas de la validación a medida: «`ValidationMessageStore` to add and clear messages», y `NotifyValidationStateChanged` «to notify the UI after messages change» (`MS-FV`, «Add validation through `EditContext`»). Y fija adónde va cada mensaje: «Validation results that identify a member are associated with that field. Results without a member name are associated with the model and appear in a validation summary rather than a field's `ValidationMessage` component» (`MS-FV`, «When validation runs»). Que el servidor diga qué campo rompió la regla es de [T-N4.2.3](#t-n4-2-3); aquí se usa. **Qué no es:** un mensaje general arriba del formulario. Dice que algo falló, pero no qué corregir: la falla provocada 2 de EJ-N4.11 lo mide (parte 4).

El artefacto que deja la sección, un formulario que manda y muestra el rechazo en su campo, es el que usa la pregunta siguiente: cuando hay muchos tramos cargados, ¿cómo encuentra la persona el que quiere corregir? ([T-N4.3.2](#t-n4-3-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta y la modificación del tramo (HC-2, HC-4) son formularios: el código, la superficie y las dos progresivas (EJ-N4.20) | C4: la superficie se elige de una lista del catálogo; que el valor sea del catálogo lo decide la API (400). Fuera del diccionario: un dato vuelve como 422 a su campo |
| E2 | El alta del bacheo (HC-5) es el formulario de EJ-N4.11: tramo, progresiva y área; el estado no se carga, porque todo bacheo nace detectado | Fuera del diccionario: la progresiva fuera del tramo y el tramo que no existe vuelven como 422, cada uno a su campo |
| E3 | No aplica: la geometría se corrige desde QGIS, sin formulario del panel | — |
| E4 | Lo mismo que E1 y E2, en otra computadora: el formulario no cambia; cambia la dirección de la API, que sale de la configuración (`Api:BaseUrl`) | — |
| E5 | Fuera del compromiso: la captura sin señal no usa un formulario sino un toque, de la guía 7 ([T-N13.8.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-1); en esta guía, como contexto, [U-N4.8](#u-n4-8)) | C2: cliente MAUI |
| E6, E7 | No aplica: E6 es revisión en oficina, sin alta propia; E7 es anterior al código | — |

En C1 no hay diferencia de contenido: con B o con C el formulario es el mismo. Con C, la frase «el formulario anticipa sólo lo que falta; la regla la decide el centro» entra a la especificación como restricción, y el agente no la da por cumplida sin la prueba del 422 en su campo (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N4.5 (E\*): el ABM de localidades de Lab-E2E.WebBlazor.** Demuestra un formulario de alta y edición con `EditForm` en otro dominio (localidades) y con otro estilo. Precondiciones: el clon del repositorio público `hdcm-dev/Lab-E2E.WebBlazor`. Resultado esperado: el de la corrida del 2026-12-09, sin copiar el código: compila con 0 avisos y 0 errores, las 48 pruebas de localidades del laboratorio en verde, y `/localidades` responde 200 con el formulario ya dibujado (sus cuatro campos, «Guardar» y «Cancelar»). Lo que pasa al enviar no se ve sin navegador: SIN VERIFICAR. Dónde: `src/MovilidadUrbana.Web/Components/Pages/Localidades.razor`, en `1f02f40` (2026-11-22): `EditForm Model="_model" OnSubmit="SaveAsync"` en L49, y `Localidades.razor.cs`, `SaveAsync` en L199; el `README.md` y la `SALIDA.md` están en `Ejemplos/01-Clean/EJ-N4.5-ABM-Localidades/` del repositorio de guías. Usa `OnSubmit`, no `OnValidSubmit`: con `OnSubmit` el método toma el control de la validación (`MS-FV`, «Control form submission»), y `SaveAsync` le pide al servicio de la aplicación que guarde y muestra su respuesta. La actividad que propone el núcleo es leerlo y rehacerlo para el tramo; EJ-N4.11 y EJ-N4.20 son ese rehacer, en el sistema de diseño del panel.

**EJ-N4.11 (AC): el alta de un bacheo.** Demuestra que las reglas del bacheo viven en el centro y valen igual para el panel y para la API: el formulario sólo marca que no falte nada, manda lo escrito y muestra el rechazo de la API debajo del campo que lo causó, con lo escrito intacto. Precondiciones: las de EJ-N4.20 (ver la [apertura](#u-n4-3)); es la misma copia del último eslabón de la cadena con el panel, con el prefijo `EJ-N4.11.` y, en vez del ABM, el alta del bacheo (`POST /api/bacheos`, `GET /api/bacheos` y `GET /api/bacheos/{id}`). Resultado esperado: el de la corrida del 2026-12-09: build con 0 avisos y 0 errores; 179 pruebas en verde sin la API en marcha (52, 17, 34, 30 y 46; la segunda corrida, con la región viva y el aviso) y 3 del panel contra la API de verdad (primera corrida); dos fallas provocadas, la primera en [T-N4.3.3](#t-n4-3-3) y la segunda aquí. Dónde: `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/`, con `README.md`, `sembrar.sql` y `SALIDA.md`; revisión `aa7a889`. Los datos (el tramo `RN99990020`, de 0 a 12,5 km) son los del conjunto de ejemplo: ILUSTRATIVO.

El contrato del pedido, en `Contracts`, que comparten la API y el panel, completo (se escribe a mano):

```csharp
// src/EJ-N4.11.Tramos.Contracts/AltaDeBacheoRequest.cs
using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien pide el alta de un bacheo (el cuerpo JSON del POST /api/bacheos), historia HC-5.
/// Los atributos controlan la forma del pedido: si falta un dato, la API responde 400 sin llegar al caso de uso.
/// Las reglas del bacheo (que el tramo exista, que la progresiva caiga dentro del tramo, que el área sea mayor
/// que cero, las precisiones del diccionario) no están aquí: las decide el centro y responden 422.
/// El estado no se manda: todo bacheo nace detectado.
/// </summary>
public record AltaDeBacheoRequest(
    [Required] string? Tramo,
    [Required] decimal? ProgresivaKm,
    [Required] decimal? AreaM2);
```

El formulario, completo (se escribe a mano). Las tres anotaciones `[Required]` del modelo `Formulario` son lo único que decide; el resto es mandar y mostrar:

```razor
@* src/EJ-N4.11.Tramos.Panel/Components/Formularios/FormularioDeBacheo.razor *@
@using System.ComponentModel.DataAnnotations
@inject ClienteDeBacheos Api
@inject NavigationManager Navegacion

@* El formulario del alta de un bacheo. Anticipa sólo que no falte nada; las reglas del bacheo las decide el centro,
   del otro lado de la API, y lo que responde se muestra al lado del campo que nombra. *@
<EditForm EditContext="contexto" OnValidSubmit="GuardarAsync" class="form panel">
    @* El formulario sólo anticipa que no falte nada. Las reglas del bacheo las decide el centro, del otro lado de la API. *@
    <DataAnnotationsValidator />

    <div class="form__row">
        <label class="form__label" for="tramo">Tramo</label>
        <InputText id="tramo" class="form__input" @bind-Value="formulario.Tramo" placeholder="RN99990020" />
        <span class="form__hint">El código del tramo: diez caracteres, como RN99990020.</span>
        <ValidationMessage For="() => formulario.Tramo" />
    </div>

    <div class="form__row">
        <label class="form__label" for="progresiva">Progresiva (km)</label>
        <InputNumber id="progresiva" class="form__input" @bind-Value="formulario.ProgresivaKm" />
        <span class="form__hint">Dentro del tramo, con hasta tres decimales.</span>
        <ValidationMessage For="() => formulario.ProgresivaKm" />
    </div>

    <div class="form__row">
        <label class="form__label" for="area">Área (m²)</label>
        <InputNumber id="area" class="form__input" @bind-Value="formulario.AreaM2" />
        <span class="form__hint">Mayor que cero, con hasta dos decimales.</span>
        <ValidationMessage For="() => formulario.AreaM2" />
    </div>

    @* La región viva está siempre, vacía cuando no hay aviso: así el lector de pantalla ya la conoce cuando cambia. *@
    <div role="alert">
        @if (general is not null)
        {
            <p class="msg-state msg-state--error" data-aviso>@general</p>
        }
    </div>

    <div class="form__actions">
        <a class="btn btn--secundario" href="bacheos">Cancelar</a>
        @* En curso: el mismo botón, deshabilitado y con el rótulo del acto que corre. *@
        <button type="submit" class="btn btn--primario" disabled="@enCurso" aria-busy="@(enCurso ? "true" : null)">
            @(enCurso ? "Guardando…" : "Guardar bacheo")
        </button>
    </div>
</EditForm>

@code {
    /// <summary>Lo que la persona escribe. Las tres marcas [Required] son lo único que el formulario decide.</summary>
    public sealed class Formulario
    {
        [Required(ErrorMessage = "Escriba el código del tramo.")]
        public string? Tramo { get; set; }

        [Required(ErrorMessage = "Escriba la progresiva, en km.")]
        public decimal? ProgresivaKm { get; set; }

        [Required(ErrorMessage = "Escriba el área, en m².")]
        public decimal? AreaM2 { get; set; }
    }

    private readonly Formulario formulario = new();
    private EditContext contexto = null!;
    private ValidationMessageStore delServidor = null!;
    private string? general;
    private bool enCurso;

    protected override void OnInitialized()
    {
        contexto = new EditContext(formulario);
        delServidor = new ValidationMessageStore(contexto);
        // Lo que dijo el servidor sobre un campo vale hasta que la persona cambia ese campo; después se avisa a la pantalla.
        contexto.OnFieldChanged += (_, e) =>
        {
            delServidor.Clear(e.FieldIdentifier);
            contexto.NotifyValidationStateChanged();
        };
    }

    private async Task GuardarAsync()
    {
        delServidor.Clear();
        general = null;
        enCurso = true;

        var resultado = await Api.AltaAsync(new AltaDeBacheoRequest(formulario.Tramo, formulario.ProgresivaKm, formulario.AreaM2));
        enCurso = false;

        switch (resultado)
        {
            case ResultadoDelAlta.Guardado guardado:
                // El servidor dijo que sí: la lista se vuelve a leer y da el acuse.
                Navegacion.NavigateTo($"bacheos?nuevo={guardado.Id}");
                return;

            case ResultadoDelAlta.Rechazado { Rechazo: var rechazo }:
                // Cada mensaje va al campo que nombra el servidor; lo escrito queda como estaba.
                foreach (var (campo, mensajes) in rechazo.PorCampo)
                {
                    var propiedad = typeof(Formulario).GetProperties()
                        .FirstOrDefault(p => string.Equals(p.Name, campo, StringComparison.OrdinalIgnoreCase));
                    if (propiedad is null)
                        general = rechazo.Mensaje;
                    else
                        delServidor.Add(contexto.Field(propiedad.Name), mensajes);
                }
                if (rechazo.PorCampo.Count == 0)
                    general = rechazo.Mensaje;
                contexto.NotifyValidationStateChanged();
                return;

            default:
                general = "No se pudo guardar: el servidor no respondió. Lo escrito sigue aquí; pruebe de nuevo.";
                return;
        }
    }
}
```

Tres decisiones se leen en el código. El `EditContext` se crea a mano, en `OnInitialized`, para poder atarle el almacén `delServidor`; por eso `EditForm` recibe `EditContext` y no `Model` (Microsoft pide no asignar los dos: «Don't assign both `Model` and `EditContext` to the same form», `MS-FV`). El mensaje del servidor sobre un campo se borra cuando la persona cambia ese campo (`OnFieldChanged`), y no antes: la séptima prueba del formulario lo mide (el 422 queda al lado de la progresiva, se cambia la progresiva y el mensaje se va). Después de limpiar, el código avisa a la pantalla, como pide Microsoft: «Clear or replace the affected messages and call `NotifyValidationStateChanged`» (`MS-FV`, «Add validation through `EditContext`»). Esa prueba no alcanza para probar el aviso: sin la línea, y aun sin `DataAnnotationsValidator`, el mensaje también se va (`SALIDA.md`, paso 14, fallas A y B). La línea queda porque es la forma que pide Microsoft; por qué la pantalla se vuelve a dibujar sin ella no se midió (SIN VERIFICAR). Y el nombre del campo que manda la API (`progresivaKm`) se busca entre las propiedades del modelo sin importar mayúsculas (`ProgresivaKm`); si no hay ninguna con ese nombre, el mensaje va abajo, como general.

La página que lo contiene es estática, como las demás del panel; sólo el formulario es interactivo, porque necesita el circuito para validar y mandar (completa, se escribe a mano):

```razor
@* src/EJ-N4.11.Tramos.Panel/Components/Pages/AltaDeBacheo.razor *@
@page "/bacheos/nuevo"

<PageTitle>Nuevo bacheo · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <a href="bacheos">Bacheos</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Nuevo</span>
</nav>

<div class="head">
    <div>
        <h1>Nuevo <em>bacheo</em></h1>
        <p>Un daño del pavimento sobre un tramo que ya existe. Nace detectado.</p>
    </div>
</div>

<div class="section-label">
    <h2>Datos del bacheo</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
</div>

@* La página es estática, como las demás; sólo el formulario es interactivo (necesita el circuito para validar y enviar). *@
<FormularioDeBacheo @rendermode="InteractiveServer" />
```

El formulario no lee el JSON de la API: se lo pide a dos clases del panel. `ClienteDeBacheos` habla con la API por HTTP y devuelve qué pasó (completo, se escribe a mano):

```csharp
// src/EJ-N4.11.Tramos.Panel/Api/ClienteDeBacheos.cs
using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Api;

/// <summary>
/// El panel habla con la API por HTTP, como cualquier otro cliente: no referencia Application ni Domain (sólo
/// Contracts). Por eso las reglas del bacheo las decide la API, y el panel muestra lo que ella responde.
/// La dirección de la API sale de la configuración («Api:BaseUrl»); en desarrollo, la del equipo (loopback).
/// </summary>
public class ClienteDeBacheos
{
    private readonly HttpClient _http;

    public ClienteDeBacheos(HttpClient http) => _http = http;

    /// <summary>La lista de bacheos, o null si la API no respondió.</summary>
    public async Task<IReadOnlyList<BacheoResponse>?> TodosAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<BacheoResponse>>("api/bacheos", ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <summary>El alta: Guardado con el Id del bacheo, Rechazado con lo que dijo la API, o SinRespuesta.</summary>
    public async Task<ResultadoDelAlta> AltaAsync(AltaDeBacheoRequest pedido, CancellationToken ct = default)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.PostAsJsonAsync("api/bacheos", pedido, ct);
        }
        catch (HttpRequestException)
        {
            return new ResultadoDelAlta.SinRespuesta();
        }

        using (respuesta)
        {
            if (respuesta.StatusCode == HttpStatusCode.Created && respuesta.Headers.Location is { } ubicacion)
                return new ResultadoDelAlta.Guardado(Guid.Parse(ubicacion.Segments[^1]));

            return new ResultadoDelAlta.Rechazado(await Rechazo.LeerAsync(respuesta, ct));
        }
    }
}

/// <summary>Lo que pasó con un alta. El acuse sólo se da con Guardado: es el resultado, no la intención.</summary>
public abstract record ResultadoDelAlta
{
    public sealed record Guardado(Guid Id) : ResultadoDelAlta;

    public sealed record Rechazado(Rechazo Rechazo) : ResultadoDelAlta;

    public sealed record SinRespuesta : ResultadoDelAlta;
}
```

Y `Rechazo` lee el cuerpo de error de la API, el ProblemDetails de [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3), y lo parte en un mensaje general y mensajes por campo. Es el mismo archivo en EJ-N4.11 y en EJ-N4.20 (comparados con `diff`, 2026-12-09); completo, se escribe a mano:

```csharp
// src/EJ-N4.11.Tramos.Panel/Api/Rechazo.cs (igual en EJ-N4.20)
using System.Text.Json;

namespace Tramos.Panel.Api;

/// <summary>
/// Un «no» del servidor, leído del ProblemDetails que manda la API. Tiene dos partes: el mensaje general (el
/// título y el detalle) y los mensajes por campo, con el nombre del dato tal como lo usa el contrato.
/// - Un 422 del centro trae «detail» y, si la regla es de un solo dato, «dato»: el mensaje va a ese campo.
/// - Un 400 del contrato trae «errors», un diccionario campo → mensajes.
/// El panel no inventa ni traduce el mensaje: muestra el que decidió el centro.
/// </summary>
public sealed record Rechazo(int Estado, string Mensaje, IReadOnlyDictionary<string, string[]> PorCampo)
{
    public static async Task<Rechazo> LeerAsync(HttpResponseMessage respuesta, CancellationToken ct = default)
    {
        var estado = (int)respuesta.StatusCode;
        var porCampo = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        string? titulo = null, detalle = null;

        try
        {
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(ct));
            var raiz = json.RootElement;
            if (raiz.TryGetProperty("title", out var t)) titulo = t.GetString();
            if (raiz.TryGetProperty("detail", out var d)) detalle = d.GetString();

            if (raiz.TryGetProperty("dato", out var dato) && dato.GetString() is { } campo && detalle is not null)
                porCampo[campo] = [detalle];

            if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Object)
                foreach (var error in errores.EnumerateObject())
                    porCampo[Campo(error.Name)] = error.Value.EnumerateArray().Select(m => m.GetString() ?? "").ToArray();
        }
        catch (JsonException)
        {
            // Sin cuerpo legible: queda el mensaje general.
        }

        return new Rechazo(estado, detalle ?? titulo ?? $"El servidor respondió {estado}.", porCampo);
    }

    /// <summary>«$.areaM2» o «AreaM2» → «areaM2»: el nombre del campo en el JSON, sin el prefijo de ruta.</summary>
    private static string Campo(string clave)
    {
        var nombre = clave.StartsWith("$.", StringComparison.Ordinal) ? clave[2..] : clave;
        return nombre.Length == 0 ? nombre : char.ToLowerInvariant(nombre[0]) + nombre[1..];
    }
}
```

El cliente se registra en el `Program.cs` del panel con la dirección de la configuración; el resto de ese archivo es el de EJ-N4.19 ([U-N4.9](#u-n4-9)). Las líneas que se suman:

```csharp
// src/EJ-N4.11.Tramos.Panel/Program.cs (las líneas del cliente)
builder.Services.AddHttpClient<ClienteDeBacheos>(http =>
    http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]
        ?? throw new InvalidOperationException("Falta la dirección de la API («Api:BaseUrl»).")));
```

Resultado esperado, de la corrida. Con una API falsa (bUnit), sin datos, el formulario no llama a la API y cada campo dice lo que falta: «Escriba el código del tramo. | Escriba la progresiva, en km. | Escriba el área, en m².» (`SALIDA.md`, paso 4). Con un 422 de la progresiva, el mensaje del centro queda debajo de su campo, el campo queda marcado y lo escrito sigue (paso 4):

```text
 POST /api/bacheos {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 <div class="form__row"><label class="form__label" for="progresiva">Progresiva (km)</label>
         <input step="any" type="number" id="progresiva" aria-invalid="true" name="formulario.ProgresivaKm" class="form__input modified invalid" value="13" blazor:onchange="27" blazor:elementreference="">
         <span class="form__hint">Dentro del tramo, con hasta tres decimales.</span>
         <div class="validation-message">El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.</div></div>
```

Contra la API de verdad, por loopback (paso 8): «Mensaje al lado de la progresiva: El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.» y «Mensaje al lado del tramo: No existe el tramo RN99990099.». Los números salen con tres decimales porque el tramo se leyó de la base, donde la columna es `numeric(9,3)`; sin base, el mismo mensaje dice «entre 0 y 12.5» (paso 4, notas de la salida). Las pruebas del panel están en `tests/EJ-N4.11.Tramos.Panel.Tests/FormularioDeBacheoTests.cs` y `PanelConApiTests.cs`; cómo se escribe una prueba con bUnit es de [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2). Esperan con `WaitForState` y afirman después (`Espera.cs`): con NUnit 4, una espera con `WaitForAssertion` dejaba la prueba en rojo aunque el último intento pasara, porque NUnit anota cada `Assert.That` fallido aunque se lo atrape (notas de `SALIDA.md`).

**La falla provocada 2 de EJ-N4.11: el rechazo con dato, mostrado como mensaje general.** En `GuardarAsync`, la línea que agrega el mensaje al campo se cambia por la del mensaje general:

```diff
                     if (propiedad is null)
                         general = rechazo.Mensaje;
                     else
-                        delServidor.Add(contexto.Field(propiedad.Name), mensajes);
+                        general = rechazo.Mensaje;
```

Con el cambio hecho, dentro del SDK (ver «Cómo se corre» en la [apertura](#u-n4-3)):

```bash
dotnet test tests/EJ-N4.11.Tramos.Panel.Tests/EJ-N4.11.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~FormularioDeBacheoTests --logger console\;verbosity=detailed
```

La pantalla sigue diciendo que algo falló, pero ningún campo dice qué. Las dos pruebas que miran el mensaje en el campo quedan en rojo (paso 12, `rc=1`):

```text
  Failed Un_400_del_contrato_tambien_va_a_su_campo [10 s]
  Error Message:
     Assert.That(actual(), restriccion)
  Expected: property Count equal to 1
  But was:  0
  Failed Un_422_del_centro_va_al_campo_que_nombra_y_lo_escrito_queda [10 s]
  …
Total tests: 6
Passed: 4
Failed: 2
```

Los 10 segundos son la espera de la prueba: el mensaje en el campo no aparece nunca.

**EJ-N4.20 (AC, ver la [apertura](#u-n4-3)): el modal de la modificación.** El mismo problema resuelto sin `EditForm`: un `<form>` con `@onsubmit`, campos con `@bind` y un diccionario `mensajes` de campo a texto, que la pantalla llena con lo que devuelve la API. El componente completo está en la parte 4 de [T-N4.3.2](#t-n4-3-2); el modal y el método que lo manda son estos fragmentos:

```razor
@* src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor (fragmento: el modal de la modificación) *@
<form class="modal-form__caja" role="dialog" aria-modal="true" aria-labelledby="edicion-titulo" @onsubmit="GuardarCambiosAsync">
    <h2 class="modal-form__titulo" id="edicion-titulo">Editar el tramo @edicion.Codigo</h2>
    …
    <div class="form__row">
        <label class="form__label" for="edicion-destino">Progresiva de destino (km)</label>
        <input class="form__input" id="edicion-destino" type="number" step="0.001" @bind="edicion.Destino"
               aria-invalid="@Invalido("progresivaDestinoKm")" aria-describedby="edicion-destino-error" />
        <p class="form__error" id="edicion-destino-error">@Mensaje("progresivaDestinoKm")</p>
    </div>
    …
</form>
```

Aquí la pantalla hace a mano lo que `EditForm` hace solo: marca el campo con `aria-invalid="true"` y escribe el mensaje en un párrafo que el campo nombra con `aria-describedby`, para que un lector de pantalla lo lea con el campo. Contra la API de verdad, una modificación con el destino menor que el origen deja «Mensaje al lado del destino: La progresiva de destino tiene que ser mayor que la de origen.» y, corregida, «Acuse: Tramo RN99990030 actualizado.» (`EJ-N4.20/SALIDA.md`, paso 8). Las dos formas sirven; la de `EditForm` trae además las clases de estado y la validación de las anotaciones (criterio de esta guía).

#### 5. Preguntas guía

- ¿Qué decide la pantalla de carga, y qué tiene que mostrar cuando el que decide es otro?
  - *Pista:* [T-N4.3.1, parte 2](#t-n4-3-1), el primer bloque y su «Qué no es».
- ¿Qué muestra el formulario si el centro rechaza la progresiva, y qué conserva de lo cargado?
  - *Pista:* [T-N4.3.1, parte 4](#t-n4-3-1), el «Resultado esperado» de EJ-N4.11 (pasos 4 y 8 de su `SALIDA.md`).
- Te pasan un formulario con `[Range(0.01, 99999.99)]` sobre el área: ¿qué regla está repetida, dónde vive la original y qué pasa el día que el diccionario cambie el tope?
  - *Pista:* la primera fila de la [parte 6](#t-n4-3-1); dónde vive la regla, en [T-N4.3.3, parte 2](#t-n4-3-3), primer bloque, y la primera fila de su parte 6.
- ¿Qué tiene que traer el rechazo de la API para que el formulario lo ponga en un campo, y qué hace el formulario si el campo que nombra no está en la pantalla?
  - *Pista:* [T-N4.3.1, parte 4](#t-n4-3-1): el archivo `Rechazo` y la última de las «Tres decisiones»; el 400 frente al 422, en [T-N4.3.3, parte 4](#t-n4-3-3).
- ¿Cuándo un mensaje del servidor deja de valer en la pantalla?
  - *Pista:* [T-N4.3.1, parte 4](#t-n4-3-1), la segunda de las «Tres decisiones», y la fila de `OnFieldChanged` en la parte 6.
- ¿Cuándo no aplica? Cuando no hay nada que cargar: una consulta de sólo lectura no lleva formulario (EJ-N4.12, [U-N4.5](#u-n4-5)). Y el `EditForm` no hace falta si la pantalla lleva sus propios mensajes por campo, como el modal de EJ-N4.20; lo que no se negocia es que el rechazo llegue a su campo.
  - *Pista:* [T-N4.3.1, parte 2](#t-n4-3-1), el `<form>` escrito a mano del segundo bloque, y el modal de EJ-N4.20 al final de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El formulario rechaza un área de 0 antes de mandar, con su propio `[Range]` | El formulario marca sólo que falte el área; el 0 lo rechaza el dominio y el mensaje vuelve a su campo |
| «No se pudo guardar.» arriba del formulario, con un 422 que nombra la progresiva | «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.» debajo de la progresiva |
| Después del rechazo, el formulario queda vacío | Lo escrito sigue; la persona corrige un dato y vuelve a mandar |
| El panel traduce o reescribe el mensaje del centro | El panel muestra el texto que escribió quien decide la regla ([T-N4.2.3](#t-n4-2-3)) |
| `OnFieldChanged` limpia el almacén y no avisa | Limpia y llama a `NotifyValidationStateChanged` (`MS-FV`); así lo hace EJ-N4.11; la prueba del borrado pasa también sin el aviso, así que no lo prueba (`SALIDA.md`, paso 14) |
| El aviso general con `role="alert"` aparece dentro de un `@if` | El contenedor con `role="alert"` está siempre, vacío cuando no hay aviso: «Keep the wrapper rendered even when there are no errors, so the live region exists before its content changes» (`MS-FV`, «Display validation messages»); así lo hace EJ-N4.11: con el formulario de antes, la prueba que mira la región vacía falla (`SALIDA.md`, paso 14, C) |

**Antipatrones.** Copiar las reglas del diccionario en anotaciones del formulario «para avisar antes»; poner todos los rechazos en un mensaje general; borrar el mensaje del servidor apenas llega otro evento, antes de que la persona cambie el campo; `EditForm` con `Model` y `EditContext` a la vez.

**Puntos clave.**
- El formulario anticipa la forma (que no falte nada); la regla la decide el centro.
- El rechazo vuelve con su campo y va debajo de ese campo, con lo escrito intacto.
- `EditForm` lleva el estado y los mensajes en el `EditContext`; los del servidor entran por un `ValidationMessageStore`.
- Un mensaje general dice que falló, no qué corregir.

#### 7. Anexo

Plantilla comentada del formulario de un alta en el panel:

| Parte | Pregunta que la completa |
| --- | --- |
| El modelo del formulario (`Formulario`) | ¿Qué escribe la persona, y qué falta para mandarlo? Sólo `[Required]`: ¿hay alguna otra anotación que repita una regla del diccionario? |
| `EditForm` con `EditContext` | ¿Necesito agregar mensajes del servidor? Si sí, `EditContext` creado a mano, sin `Model` |
| Cada campo | ¿Qué propiedad ata (`@bind-Value`), con qué rótulo y qué ayuda? ¿Tiene su `ValidationMessage`? |
| El almacén del servidor | ¿Dónde se agrega el mensaje del rechazo, y cuándo se borra? |
| El mensaje general | ¿Qué rechazos no nombran un campo de esta pantalla, y qué dice la falta de respuesta? |
| El botón de envío | ¿Qué rótulo tiene mientras corre, y está deshabilitado? ([T-N4.4.6](#t-n4-4-6)) |
| Después del sí | ¿Adónde va la persona, y quién le da el acuse? ([T-N4.3.5](#t-n4-3-5)) |

**Lista de verificación.**
- [ ] El modelo del formulario sólo tiene `[Required]`; ninguna regla del diccionario está copiada.
- [ ] Un 422 con dato queda debajo de su campo, con el campo marcado y lo escrito intacto (prueba del panel).
- [ ] Un 400 del contrato también va a su campo.
- [ ] Sin respuesta de la API, el formulario lo dice y no borra nada.
- [ ] La prueba que muestra el 422 en su campo queda en rojo si el rechazo se pone como mensaje general.

**Fuentes.** Microsoft Learn, *ASP.NET Core Blazor forms validation* (`MS-FV`), versión 10.0, actualizada el 2026-12-02: https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation?view=aspnetcore-10.0 (consultada el 2026-12-09). Lab-Documentos (público, `hdcm-dev/Lab-Documentos`), `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md` (`DOC-UX`), L415, en `19fa5b9`. Lab-E2E.WebBlazor (público, `hdcm-dev/Lab-E2E.WebBlazor`), `src/MovilidadUrbana.Web/Components/Pages/Localidades.razor` y `.razor.cs`, en `1f02f40` (2026-11-22). Repositorio de guías: `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md`, corridas del 2026-12-09.

<a id="t-n4-3-2"></a>
### T-N4.3.2 Grilla y filtro

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1 · Ejemplos: EJ-N4.5 (E\*, ver [T-N4.3.1](#t-n4-3-1); aquí, `Grid` y `ApplyFilter`); EJ-N4.20 (AC, ver la [apertura](#u-n4-3); aquí, la tabla, la barra, los dos vacíos y el filtro en la base, con la falla provocada 3)

#### 1. Resumen ejecutivo

**Qué se aprende.** A mostrar muchos tramos en una tabla con una barra de herramientas, a buscar uno por su código con un filtro que resuelve la base, y a distinguir en pantalla «todavía no hay tramos» de «ningún tramo coincide con el filtro».

**Qué se necesita.** El formulario de [T-N4.3.1](#t-n4-3-1), la consulta de sólo lectura de [T-N2.1.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-5) y el inventario de estados de [T-N4.2.2](#t-n4-2-2).

El ABM empieza por la lista: antes de corregir un tramo hay que encontrarlo. Con dos tramos, cualquier pantalla alcanza; con veintitrés, la persona necesita ver una parte, buscar por el código y saber, cuando no ve nada, si es porque no hay tramos o porque su búsqueda no encontró ninguno. Esta sección arma esa lista en el sistema de diseño del panel: una tabla con las acciones de cada fila, una barra con el buscador y el tamaño de página, y los dos vacíos. La búsqueda no la hace la pantalla sobre lo que ya recibió: la hace la base, y la sección muestra por qué en este caso hubo que escribirla en SQL. Cómo viajan el orden y la página en la dirección es de [T-N4.3.4](#t-n4-3-4).

#### 2. Definición

**¿Cómo muestra la pantalla muchos tramos a la vez y deja encontrar uno?**

**Respuesta: con una grilla, una tabla de filas homogéneas con una barra de herramientas encima, donde un filtro reduce lo que se ve a los tramos cuyo código contiene lo buscado.**

Resuelve encontrar un tramo sin recorrerlos todos. Lab-E2E lo dice de su componente de grilla: «Presentación de una colección homogénea», y «Los cuatro estados del ciclo de datos se resuelven acá, con un bloque por estado» (`src/MovilidadUrbana.Web/Components/Shared/Grid.razor:L2`, `L6`, en `1f02f40`). **Qué no es:** el formulario. La grilla muestra y filtra; no carga ni corrige. Las acciones de cada fila llevan a cargar o corregir, en un modal o en otra página, pero la grilla no tiene campos de entrada.

**¿Qué ve la persona cuando la lista no muestra ningún tramo?**

**Respuesta: uno de dos estados distintos, cada uno con su acción: «todavía no hay tramos», que invita a dar de alta el primero, o «ningún tramo coincide con el filtro», que ofrece quitar el filtro.**

Resuelve que la persona sepa qué hacer. El código de Lab-E2E lo explica en el lugar donde los separa: «Vacío de colección y vacío de filtrado son estados distintos, con acciones distintas: confundirlos le ofrece a la persona la acción equivocada» (`Localidades.razor.cs:L148-L149`, en `1f02f40`). **Qué no es:** el error de lectura. Si la API no respondió, la lista no está vacía: no se sabe qué tiene, y la pantalla lo dice con un aviso de error y un «Reintentar» ([T-N4.2.2](#t-n4-2-2)).

**¿Quién busca el texto dentro de los códigos: la pantalla, sobre los tramos que ya recibió, o la base?**

**Respuesta: la base, con el texto como parámetro de la consulta; la pantalla recibe sólo los tramos que coinciden.**

Resuelve que la búsqueda vea todos los tramos y no sólo los de la página que se está mirando. EJ-N4.5 filtra en memoria: recibe la lista entera en `_all` y deja en `_visible` los que coinciden (`ApplyFilter`, `Localidades.razor.cs:L151-L153`, en `1f02f40`). Sirve mientras la lista entera llegue a la pantalla; cuando la lista viene cortada en páginas, filtrar lo recibido busca sólo en esa página. **Qué no es:** una búsqueda armada pegando el texto de la persona en el SQL. El filtro de EJ-N4.20 va en SQL porque EF Core no traduce la búsqueda dentro del código (falla provocada 3), y lo escribe con `FromSql`, que pasa el texto como parámetro: «The `FromSql` and `FromSqlInterpolated` methods are safe against SQL injection, and always integrate parameter data as a separate SQL parameter» (`EF-SQL`, «Passing parameters»). La **inyección de SQL** es el ataque en que el texto que escribe una persona termina ejecutándose como parte de la consulta.

Un término de apoyo: el **objeto de valor**, de [T-N1.4.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-1); en el caso, `CodigoDeTramo`. EF Core lo guarda como texto con una conversión, y por eso no sabe traducir a SQL una búsqueda dentro de su propiedad `Valor`.

El artefacto que deja la sección, la lista con su buscador, es el que usa la pregunta siguiente: si el panel y la API llegan los dos al mismo tramo, ¿dónde se escribe la regla que los dos tienen que cumplir? ([T-N4.3.3](#t-n4-3-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista de tramos del ABM, con la búsqueda por código: lo que la persona de carga recorre antes de corregir (HC-4) y lo que la de consulta ve (HC-3) | C4: la superficie se muestra con la palabra del catálogo para la persona («No pavimentada»), no con la de la API (`NoPavimentada`). C5: un tramo sin código, cargado desde QGIS, se muestra «sin código» (`AbmDeTramos.razor:L89`; ninguna corrida trae un tramo así: SIN VERIFICAR) |
| E2 | La lista de bacheos de EJ-N4.11 es la misma forma, sin filtro ni páginas: con pocos bacheos, la lista entera alcanza (criterio de esta guía) | — |
| E3 | Fuera del compromiso: el tramo que se corrige desde QGIS vuelve a aparecer en la lista con sus datos nuevos, porque la lista se lee de la base | Bloques 1 y 2 |
| E4 | La misma lista en otra computadora: `sembrar.sql` carga el conjunto de ejemplo y las tres páginas | — |
| E5 a E7 | No aplica: E5 captura sin pantalla de lista, E6 es revisión en oficina y E7 es anterior al código | — |

En C1 no hay diferencia de contenido. Con C, los dos vacíos y «el filtro lo resuelve la base» entran a la especificación como criterios, con la prueba que los mide.

#### 4. Ejemplos concretos

**EJ-N4.5 (E\*, ver [T-N4.3.1](#t-n4-3-1)): la grilla y el filtro de localidades.** De él, aquí se leen el componente `Grid` (`Components/Shared/Grid.razor`, con un bloque por estado), su uso en la página (`<Grid TItem="Localidad" Items="_visible" State="_state"`, `Localidades.razor:L157`) y el filtro en memoria con sus dos vacíos (`Localidades.razor.cs:L151-L167`), todo en `1f02f40`. Su `SALIDA.md` (2026-12-09) los muestra y mide la primera respuesta de `/localidades`: 200, «Se muestran 2 localidades de 2.»; el filtro escrito por una persona queda SIN VERIFICAR.

**EJ-N4.20 (AC, ver la [apertura](#u-n4-3)): la lista del ABM.** La página `/tramos` le pasa al componente del ABM el estado de la dirección ([T-N4.3.4](#t-n4-3-4)); el componente lee la página a la API, dibuja la barra, la tabla, el paginador y los vacíos, y abre los modales del alta y de la modificación y la guarda de la baja. Es el archivo central del ejemplo; aquí va completo (se escribe a mano), y las secciones siguientes lo citan por fragmentos:

```razor
@* src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor *@
@inject ClienteDeTramos Api
@inject NavigationManager Navegacion

@* El ABM de tramos: la cabecera con «Nuevo tramo», el rótulo con la cuenta y el contenido (barra, tabla, paginador).
   Es interactivo (abre el alta, la edición y la guarda de la baja). La página le pasa el estado de la dirección tal
   como llegó, en texto; la conversión es de EstadoDeLaLista. La pantalla no decide ninguna regla del tramo: lo que
   rechaza la API se muestra al lado del campo que nombra. *@

<div class="head">
    <div>
        <h1>Tramos <em>de la red</em></h1>
        <p>Cada tramo es una parte de una ruta, entre dos progresivas.</p>
    </div>
    <div class="head__actions">
        <button type="button" class="btn btn--primario" data-accion="nuevo" @onclick="AbrirAlta">Nuevo tramo</button>
    </div>
</div>

<div class="section-label">
    <h2>@(estado.Q is null ? "Todos los tramos" : $"Tramos con «{estado.Q}»")</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
    @if (pagina is not null)
    {
        <span class="section-label__count">@pagina.Total @(pagina.Total == 1 ? "tramo" : "tramos") · página @estado.Page de @Paginas</span>
    }
</div>

<div class="contenido">
    @* La región viva del acuse está siempre, vacía hasta el sí: así el lector de pantalla ya la conoce cuando cambia. *@
    <div role="status">
        @if (acuse is not null) { <p class="msg-state msg-state--ok" data-acuse>@acuse</p> }
    </div>
    @if (errorDeBaja is not null)
    {
        <p class="msg-state msg-state--error" role="alert">@errorDeBaja</p>
    }

    @* La barra: el filtro es un formulario GET, así que buscar es cambiar la dirección (y volver a la página 1). *@
    <div class="toolbar">
        <form class="toolbar__buscar" method="get" action="tramos" role="search">
            <label class="sr-only" for="buscar">Buscar en el código</label>
            <input class="form__input" id="buscar" name="q" value="@estado.Q" placeholder="Buscar en el código (RN9998, 0050…)" />
            <input type="hidden" name="size" value="@estado.Size" />
            <input type="hidden" name="orden" value="@estado.Orden" />
            <button type="submit" class="btn btn--secundario">Buscar</button>
        </form>
        <nav class="toolbar__tamanos" aria-label="Tramos por página">
            <span>Por página:</span>
            @foreach (var tamano in EstadoDeLaLista.Tamanos)
            {
                <a class="pager__link @(tamano == estado.Size ? "is-active" : null)" href="@estado.ConTamano(tamano).Href"
                   aria-current="@(tamano == estado.Size ? "true" : null)">@tamano</a>
            }
        </nav>
    </div>

    @if (pagina is null)
    {
        <p class="msg-state msg-state--error" role="alert">No se pudo leer la lista de tramos: el servidor no respondió. <a href="@estado.Href">Reintentar</a></p>
    }
    else if (pagina.Total == 0 && estado.Q is null)
    {
        <p class="msg-state" data-vacio="sin-datos">Todavía no hay tramos. Dé de alta el primero con «Nuevo tramo».</p>
    }
    else if (pagina.Total == 0)
    {
        <p class="msg-state" data-vacio="sin-coincidencias">Ningún tramo tiene «@estado.Q» en el código. <a href="@estado.SinFiltro().Href">Quitar el filtro</a></p>
    }
    else if (pagina.Tramos.Count == 0)
    {
        <p class="msg-state">La página @estado.Page no existe: hay @Paginas. <a href="@estado.ConPagina(Paginas).Href">Ir a la última</a></p>
    }
    else
    {
        <div class="table-wrap">
            <table class="dtable">
                <thead>
                    <tr>
                        <th scope="col" aria-sort="@Sentido("codigo")"><a href="@estado.ConOrden(Siguiente("codigo")).Href">Código</a></th>
                        <th scope="col">Superficie</th>
                        <th scope="col" aria-sort="@Sentido("origen")"><a href="@estado.ConOrden(Siguiente("origen")).Href">Desde</a></th>
                        <th scope="col">Hasta</th>
                        <th scope="col"><span class="sr-only">Acciones</span></th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var tramo in pagina.Tramos)
                    {
                        var nombre = tramo.Codigo ?? "sin código";
                        <tr>
                            <td>@nombre</td>
                            <td>@Superficies.Rotulo(tramo.Superficie)</td>
                            <td>@Formato.Km(tramo.ProgresivaOrigenKm)</td>
                            <td>@Formato.Km(tramo.ProgresivaDestinoKm)</td>
                            <td class="dtable__acciones">
                                @* Lo frecuente con íconos; lo destructivo, aparte, en «⋮». Ver es ir a otra dirección: un enlace. *@
                                <a class="icon-btn" href="tramos/@tramo.Id" aria-label="Ver el tramo @nombre" data-accion="ver">
                                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>
                                </a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo @nombre" data-accion="editar"
                                        disabled="@enCurso" @onclick="() => AbrirEdicion(tramo)">
                                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg>
                                </button>
                                <div class="row-menu @(menuAbierto == tramo.Id ? "is-open" : null)">
                                    <button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="@(menuAbierto == tramo.Id ? "true" : "false")"
                                            aria-label="Más acciones del tramo @nombre" data-accion="mas" disabled="@enCurso"
                                            @onclick="() => AlternarMenu(tramo.Id)">
                                        <svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg>
                                    </button>
                                    <div class="row-menu__panel" role="menu" hidden="@(menuAbierto != tramo.Id)">
                                        <button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja"
                                                @onclick="() => DarDeBajaAsync(tramo)">Dar de baja</button>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>

        @* El paginador usa enlaces, no eventos: cada página es una dirección. *@
        <nav class="pager" aria-label="Páginas">
            @if (estado.Page > 1)
            {
                <a class="pager__link" href="@estado.ConPagina(estado.Page - 1).Href" rel="prev">Anterior</a>
            }
            else
            {
                <span class="pager__link is-disabled" aria-disabled="true">Anterior</span>
            }
            @for (var numero = 1; numero <= Paginas; numero++)
            {
                if (numero == estado.Page)
                {
                    <span class="pager__link is-active" aria-current="page">@numero</span>
                }
                else
                {
                    <a class="pager__link" href="@estado.ConPagina(numero).Href">@numero</a>
                }
            }
            @if (estado.Page < Paginas)
            {
                <a class="pager__link" href="@estado.ConPagina(estado.Page + 1).Href" rel="next">Siguiente</a>
            }
            else
            {
                <span class="pager__link is-disabled" aria-disabled="true">Siguiente</span>
            }
        </nav>
    }
</div>

@* El alta, en un modal con el asistente de la biblioteca: código y superficie, después las progresivas. *@
@if (alta is not null)
{
    <div class="modal-form" data-modal="alta">
        <div class="modal-form__caja" role="dialog" aria-modal="true" aria-labelledby="asistente-titulo">
            <Wizard Title="Nuevo tramo" Labels="PasosDelAlta" CurrentStep="alta.Paso" OnStepChange="CambiarPaso"
                    OnConfirm="DarDeAltaAsync" ConfirmLabel="Dar de alta" BusyLabel="Dando de alta…" Busy="enCurso">
                <WizardStep Number="1">
                    <div class="form__row">
                        <label class="form__label" for="alta-codigo">Código</label>
                        <input class="form__input" id="alta-codigo" @bind="alta.Codigo" placeholder="RN99990040"
                               aria-invalid="@Invalido("codigo")" aria-describedby="alta-codigo-error" />
                        <p class="form__error" id="alta-codigo-error">@Mensaje("codigo")</p>
                    </div>
                    <div class="form__row">
                        <label class="form__label" for="alta-superficie">Superficie</label>
                        <select class="form__input" id="alta-superficie" @bind="alta.Superficie"
                                aria-invalid="@Invalido("superficie")" aria-describedby="alta-superficie-error">
                            @foreach (var (valor, rotulo) in Superficies.Catalogo)
                            {
                                <option value="@valor">@rotulo</option>
                            }
                        </select>
                        <p class="form__error" id="alta-superficie-error">@Mensaje("superficie")</p>
                    </div>
                </WizardStep>
                <WizardStep Number="2">
                    <div class="form__row">
                        <label class="form__label" for="alta-origen">Progresiva de origen (km)</label>
                        <input class="form__input" id="alta-origen" type="number" step="0.001" @bind="alta.Origen"
                               aria-invalid="@Invalido("progresivaOrigenKm")" aria-describedby="alta-origen-error" />
                        <p class="form__error" id="alta-origen-error">@Mensaje("progresivaOrigenKm")</p>
                    </div>
                    <div class="form__row">
                        <label class="form__label" for="alta-destino">Progresiva de destino (km)</label>
                        <input class="form__input" id="alta-destino" type="number" step="0.001" @bind="alta.Destino"
                               aria-invalid="@Invalido("progresivaDestinoKm")" aria-describedby="alta-destino-error" />
                        <p class="form__error" id="alta-destino-error">@Mensaje("progresivaDestinoKm")</p>
                    </div>
                </WizardStep>
            </Wizard>
            @if (general is not null)
            {
                <p class="msg-state msg-state--error" role="alert">@general</p>
            }
            <div class="modal-form__pie">
                <button type="button" class="btn btn--secundario" data-accion="cerrar" disabled="@enCurso" @onclick="Cerrar">Cancelar</button>
            </div>
        </div>
    </div>
}

@* La modificación (historia HC-4): la superficie y las progresivas. El código no se corrige aquí. *@
@if (edicion is not null)
{
    <div class="modal-form" data-modal="edicion">
        <form class="modal-form__caja" role="dialog" aria-modal="true" aria-labelledby="edicion-titulo" @onsubmit="GuardarCambiosAsync">
            <h2 class="modal-form__titulo" id="edicion-titulo">Editar el tramo @edicion.Codigo</h2>
            <div class="form__row">
                <label class="form__label" for="edicion-superficie">Superficie</label>
                <select class="form__input" id="edicion-superficie" @bind="edicion.Superficie"
                        aria-invalid="@Invalido("superficie")" aria-describedby="edicion-superficie-error">
                    @foreach (var (valor, rotulo) in Superficies.Catalogo)
                    {
                        <option value="@valor">@rotulo</option>
                    }
                </select>
                <p class="form__error" id="edicion-superficie-error">@Mensaje("superficie")</p>
            </div>
            <div class="form__row">
                <label class="form__label" for="edicion-origen">Progresiva de origen (km)</label>
                <input class="form__input" id="edicion-origen" type="number" step="0.001" @bind="edicion.Origen"
                       aria-invalid="@Invalido("progresivaOrigenKm")" aria-describedby="edicion-origen-error" />
                <p class="form__error" id="edicion-origen-error">@Mensaje("progresivaOrigenKm")</p>
            </div>
            <div class="form__row">
                <label class="form__label" for="edicion-destino">Progresiva de destino (km)</label>
                <input class="form__input" id="edicion-destino" type="number" step="0.001" @bind="edicion.Destino"
                       aria-invalid="@Invalido("progresivaDestinoKm")" aria-describedby="edicion-destino-error" />
                <p class="form__error" id="edicion-destino-error">@Mensaje("progresivaDestinoKm")</p>
            </div>
            @if (general is not null)
            {
                <p class="msg-state msg-state--error" role="alert">@general</p>
            }
            <div class="modal-form__pie">
                <button type="button" class="btn btn--secundario" data-accion="cerrar" disabled="@enCurso" @onclick="Cerrar">Cancelar</button>
                <button type="submit" class="btn btn--primario" data-accion="guardar" disabled="@enCurso"
                        aria-busy="@(enCurso ? "true" : null)">@(enCurso ? "Guardando…" : "Guardar cambios")</button>
            </div>
        </form>
    </div>
}

<Dialog @ref="dialogo" />

@code {
    /// <summary>Los cuatro parámetros de la dirección, como llegaron (texto o nada).</summary>
    [Parameter] public string? Page { get; set; }
    [Parameter] public string? Size { get; set; }
    [Parameter] public string? Q { get; set; }
    [Parameter] public string? Orden { get; set; }

    private static readonly IReadOnlyList<string> PasosDelAlta = ["Código y superficie", "Progresivas"];

    /// <summary>Los datos que tienen campo en esta pantalla, con su nombre en el JSON de la API.</summary>
    private static readonly string[] Campos = ["codigo", "superficie", "progresivaOrigenKm", "progresivaDestinoKm"];

    /// <summary>Lo que la persona carga en el alta. Vive en la página, así que volver un paso no borra nada.</summary>
    private sealed class DatosDelAlta
    {
        public int Paso { get; set; } = 1;
        public string? Codigo { get; set; }
        public string Superficie { get; set; } = "";
        public decimal? Origen { get; set; }
        public decimal? Destino { get; set; }
    }

    private sealed class DatosDeLaEdicion
    {
        public Guid Id { get; init; }
        public string Codigo { get; init; } = "";
        public string Superficie { get; set; } = "";
        public decimal? Origen { get; set; }
        public decimal? Destino { get; set; }
    }

    private EstadoDeLaLista estado = EstadoDeLaLista.PorOmision;
    private PaginaDeTramosResponse? pagina;
    private DatosDelAlta? alta;
    private DatosDeLaEdicion? edicion;
    private Dialog dialogo = null!;
    private Guid? menuAbierto;
    private bool enCurso;
    private string? acuse;
    private string? errorDeBaja;
    private string? general;
    private Dictionary<string, string> mensajes = new(StringComparer.OrdinalIgnoreCase);

    private int Paginas => pagina is null || pagina.Total == 0 ? 1 : (pagina.Total + estado.Size - 1) / estado.Size;

    protected override async Task OnParametersSetAsync()
    {
        estado = EstadoDeLaLista.Desde(Page, Size, Q, Orden);
        await LeerAsync();
    }

    /// <summary>La lista se lee del servidor: al llegar y después de cada acción. Nunca se filtra la página recibida.</summary>
    private async Task LeerAsync() => pagina = await Api.PaginaAsync(estado);

    private string? Sentido(string columna) =>
        estado.Orden == columna ? "ascending" : estado.Orden == "-" + columna ? "descending" : null;

    private string Siguiente(string columna) => estado.Orden == columna ? "-" + columna : columna;

    private string? Mensaje(string campo) => mensajes.GetValueOrDefault(campo);

    private string? Invalido(string campo) => mensajes.ContainsKey(campo) ? "true" : null;

    private void Limpiar()
    {
        mensajes = new(StringComparer.OrdinalIgnoreCase);
        general = null;
        acuse = null;
        errorDeBaja = null;
        menuAbierto = null;
    }

    private void AbrirAlta()
    {
        Limpiar();
        alta = new DatosDelAlta();
    }

    private void AbrirEdicion(TramoResponse tramo)
    {
        Limpiar();
        edicion = new DatosDeLaEdicion
        {
            Id = tramo.Id,
            Codigo = tramo.Codigo ?? "sin código",
            Superficie = tramo.Superficie,
            Origen = tramo.ProgresivaOrigenKm,
            Destino = tramo.ProgresivaDestinoKm,
        };
    }

    private void Cerrar()
    {
        alta = null;
        edicion = null;
        mensajes = new(StringComparer.OrdinalIgnoreCase);
        general = null;
    }

    private void AlternarMenu(Guid id) => menuAbierto = menuAbierto == id ? null : id;

    /// <summary>El asistente pide cambiar de paso. Sin código no se avanza: es lo único que anticipa la pantalla.</summary>
    private void CambiarPaso(int paso)
    {
        if (alta is null)
            return;
        if (paso > alta.Paso && string.IsNullOrWhiteSpace(alta.Codigo))
        {
            mensajes["codigo"] = "Escriba el código del tramo.";
            return;
        }
        mensajes.Remove("codigo");
        alta.Paso = Math.Clamp(paso, 1, PasosDelAlta.Count);
    }

    private async Task DarDeAltaAsync()
    {
        if (alta is null)
            return;
        mensajes = new(StringComparer.OrdinalIgnoreCase);
        general = null;
        enCurso = true;

        var pedido = new AltaDeTramoRequest(alta.Codigo, Vacio(alta.Superficie), alta.Origen, alta.Destino);
        var resultado = await Api.AltaAsync(pedido);
        enCurso = false;

        if (resultado is ResultadoDelEnvio.Hecho hecho)
        {
            // El servidor dijo que sí: recién ahora hay acuse. El código del acuse es el que guardó el servidor
            // (se lee en la ubicación que devolvió), y la lista se vuelve a leer.
            alta = null;
            var guardado = hecho.Ubicacion is { } ubicacion && Guid.TryParse(ubicacion.Segments[^1], out var id)
                ? (await Api.ObtenerAsync(id)).Tramo
                : null;
            acuse = guardado?.Codigo is { } codigo ? $"Tramo {codigo} guardado." : "Tramo guardado.";
            await LeerAsync();
            return;
        }

        MostrarRechazo(resultado);
        // El mensaje queda en el paso de su campo: el asistente vuelve a ese paso, con todo lo escrito.
        if (mensajes.ContainsKey("codigo") || mensajes.ContainsKey("superficie"))
            alta.Paso = 1;
        else if (mensajes.Count > 0)
            alta.Paso = 2;
    }

    private async Task GuardarCambiosAsync()
    {
        if (edicion is null)
            return;
        mensajes = new(StringComparer.OrdinalIgnoreCase);
        general = null;
        enCurso = true;

        var pedido = new ModificacionDeTramoRequest(Vacio(edicion.Superficie), edicion.Origen, edicion.Destino);
        var resultado = await Api.ModificarAsync(edicion.Id, pedido);
        enCurso = false;

        if (resultado is ResultadoDelEnvio.Hecho)
        {
            acuse = $"Tramo {edicion.Codigo} actualizado.";
            edicion = null;
            await LeerAsync();
            return;
        }

        MostrarRechazo(resultado);
    }

    private async Task DarDeBajaAsync(TramoResponse tramo)
    {
        Limpiar();
        var nombre = tramo.Codigo ?? "sin código";

        // La guarda nombra lo que se borra, y el verbo del botón es el del acto.
        var confirmo = await dialogo.ConfirmAsync(new ConfirmationRequest(
            $"¿Dar de baja el tramo {nombre}?",
            "El tramo deja de estar en la red. No se puede deshacer.",
            "Dar de baja"));
        if (!confirmo)
            return;

        enCurso = true;
        var resultado = await Api.DarDeBajaAsync(tramo.Id);
        enCurso = false;

        switch (resultado)
        {
            case ResultadoDelEnvio.Hecho:
                acuse = $"Tramo {nombre} dado de baja.";
                break;
            case ResultadoDelEnvio.Rechazado { Rechazo: var rechazo }:
                errorDeBaja = $"No se dio de baja: {rechazo.Mensaje}";
                break;
            default:
                errorDeBaja = "No se dio de baja: el servidor no respondió. El tramo sigue en la lista.";
                break;
        }
        await LeerAsync();
    }

    /// <summary>Cada mensaje del servidor va al campo que nombra; si no nombra ninguno, va abajo, en el modal.</summary>
    private void MostrarRechazo(ResultadoDelEnvio resultado)
    {
        if (resultado is ResultadoDelEnvio.Rechazado { Rechazo: var rechazo })
        {
            foreach (var (campo, textos) in rechazo.PorCampo)
            {
                if (Campos.Contains(campo, StringComparer.OrdinalIgnoreCase))
                    mensajes[campo] = string.Join(" ", textos);
                else
                    general = rechazo.Mensaje;   // un dato que esta pantalla no tiene: el mensaje va abajo
            }
            if (rechazo.PorCampo.Count == 0)
                general = rechazo.Mensaje;
        }
        else
        {
            general = "No se pudo guardar: el servidor no respondió. Lo escrito sigue aquí; pruebe de nuevo.";
        }
    }

    private static string? Vacio(string texto) => string.IsNullOrEmpty(texto) ? null : texto;
}
```

Tres cosas de la grilla se leen en el marcado. La barra de herramientas tiene un buscador que es un formulario `GET`: buscar es ir a otra dirección (`tramos?q=…`), así que el filtro queda en la dirección y vuelve a la página 1 ([T-N4.3.4](#t-n4-3-4)). La tabla dibuja una fila por tramo con «ver» y «editar» como íconos y la baja aparte, en el menú «⋮»; por qué así es de [T-N4.4.6](#t-n4-4-6). La tabla va dentro de un `div class="table-wrap"`, que la hoja del panel declara con `overflow-x: auto` (`src/EJ-N4.20.Tramos.Panel/wwwroot/css/panel.css:L172`): en una pantalla angosta, la que se desplaza de costado es la tabla, no la página entera. Cómo se ve en una pantalla angosta no se probó (SIN VERIFICAR). Y antes de la tabla hay cuatro salidas distintas: sin respuesta, sin tramos, sin coincidencias y una página que no existe.

La lista se pide a la API, que se la pide al caso de lectura. El puerto, en Application, y el pedido de una página, completos (se escriben a mano):

```csharp
// src/EJ-N4.20.Tramos.Application/Lectura/IConsultaDeTramos.cs
namespace Tramos.Application.Lectura;

/// <summary>
/// El puerto de la consulta de los tramos de una ruta. Devuelve ya el modelo de lectura: quien lo implementa
/// puede armarlo en la consulta misma (proyección), sin cargar entidades.
/// </summary>
public interface IConsultaDeTramos
{
    Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default);

    /// <summary>
    /// Una página de la lista de todos los tramos, filtrada, ordenada y cortada en la base: la pantalla recibe
    /// sólo los tramos de esa página y el total, nunca la lista entera para filtrarla ella.
    /// </summary>
    Task<PaginaDeTramos> PaginaAsync(ConsultaDeLaLista consulta, CancellationToken ct = default);
}
```

```csharp
// src/EJ-N4.20.Tramos.Application/Lectura/ListaDeTramos.cs
namespace Tramos.Application.Lectura;

/// <summary>Por qué columna se ordena la lista de tramos, y en qué sentido.</summary>
public enum OrdenDeTramos
{
    CodigoAscendente,
    CodigoDescendente,
    OrigenAscendente,
    OrigenDescendente,
}

/// <summary>
/// El pedido de una página de la lista: el texto que se busca en el código (o nada), el orden, el número de página
/// (desde 1) y su tamaño. Quien lo arma ya convirtió y acotó los valores.
/// </summary>
public record ConsultaDeLaLista(string? Texto, OrdenDeTramos Orden, int Pagina, int Tamano);

/// <summary>Una página de la lista: sus tramos y cuántos hay en total con ese filtro (para el paginador).</summary>
public record PaginaDeTramos(IReadOnlyList<TramoDto> Tramos, int Total);
```

La implementación, en Infrastructure, completa (se escribe a mano). `DeLaRutaAsync` viene de EJ-N3.16; lo nuevo es `PaginaAsync`:

```csharp
// src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;
using Tramos.Domain;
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

    public async Task<PaginaDeTramos> PaginaAsync(ConsultaDeLaLista consulta, CancellationToken ct = default)
    {
        IQueryable<Tramo> tramos = _context.Tramos;

        // El filtro: el texto dentro del código, sin espacios y en mayúsculas, como se guardan los códigos.
        // El código es un objeto de valor con conversión (se guarda su texto), y EF Core no traduce a SQL una búsqueda
        // dentro de él (t.Codigo.Valor.Contains): esa única condición va escrita en SQL, con el texto como parámetro.
        if (!string.IsNullOrWhiteSpace(consulta.Texto))
        {
            var patron = "%" + Escapar(consulta.Texto.Trim().ToUpperInvariant()) + "%";
            tramos = _context.Tramos.FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" LIKE {patron}""");
        }

        var total = await tramos.CountAsync(ct);

        // El orden, con el Id al final para que dos tramos iguales en la columna elegida no cambien de página.
        var ordenados = consulta.Orden switch
        {
            OrdenDeTramos.CodigoDescendente => tramos.OrderByDescending(t => t.Codigo),
            OrdenDeTramos.OrigenAscendente => tramos.OrderBy(t => t.ProgresivaOrigenKm),
            OrdenDeTramos.OrigenDescendente => tramos.OrderByDescending(t => t.ProgresivaOrigenKm),
            _ => tramos.OrderBy(t => t.Codigo),
        };

        var pagina = await ordenados
            .ThenBy(t => t.Id)
            .Skip((consulta.Pagina - 1) * consulta.Tamano)
            .Take(consulta.Tamano)
            .Select(t => new TramoDto(
                t.Id,
                t.Codigo == null ? null : t.Codigo.Valor,
                t.Superficie,
                t.ProgresivaOrigenKm,
                t.ProgresivaDestinoKm))
            .ToListAsync(ct);

        return new PaginaDeTramos(pagina, total);
    }

    /// <summary>En LIKE, «%» y «_» son comodines y «\» los escapa: el texto de la persona se busca tal cual.</summary>
    private static string Escapar(string texto) =>
        texto.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
```

El filtro, en el SQL que mandó EF Core a PostgreSQL. La consulta escrita con `FromSql` queda como subconsulta, y el resto (el orden, el corte) se compone encima, como describe Microsoft: «EF Core will treat your SQL as a subquery and compose over it in the database» (`EF-SQL`, «Composing with LINQ»). El texto viaja como parámetro (`SALIDA.md`, paso 5):

```text
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM (
          SELECT * FROM "Tramos" WHERE "Codigo" LIKE @p0
      ) AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p2 OFFSET @p1
      p0 = '%RN9998002%'
      @p2 = 10
      @p1 = 0
 Total 1; en la página: RN99980020
```

En `LIKE`, el operador de SQL que compara un texto con un patrón, `%` y `_` son comodines; `Escapar` los convierte en texto, y buscar `%` da 0 tramos (`p0 = '%\%%'`, mismo paso). Los dos vacíos, como los dibuja bUnit con una API falsa (paso 4):

```text
  Passed Los_dos_vacios_no_son_el_mismo_estado [2 ms]
  Standard Output Messages:
   <p class="msg-state" data-vacio="sin-datos">Todavía no hay tramos. Dé de alta el primero con «Nuevo tramo».</p>
   <p class="msg-state" data-vacio="sin-coincidencias">Ningún tramo tiene «ZZ» en el código. <a href="tramos?page=1&amp;size=10&amp;orden=codigo">Quitar el filtro</a></p>
```

Contra la API de verdad (paso 8), el filtro lo aplica la API: con `rn9998001` en la dirección (`q`), «1 tramo · página 1 de 1: RN99980010» (`PanelConApiTests.cs`). Y el panel, pedido con `curl` (paso 10), manda la página ya dibujada: con `/tramos?q=zz`, «0 tramos · página 1 de 1» y «Ningún tramo tiene «zz» en el código. Quitar el filtro». Las pruebas están en `tests/EJ-N4.20.Tramos.Panel.Tests/AbmDeTramosTests.cs` y, con base, en `tests/EJ-N4.20.Tramos.Infrastructure.Tests/ConBase/PaginaDeTramosTests.cs`.

**La falla provocada 3 de EJ-N4.20: el filtro escrito en LINQ sobre el objeto de valor.** La línea de `FromSql` se cambia por la que parece natural:

```diff
-            tramos = _context.Tramos.FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" LIKE {patron}""");
+            tramos = _context.Tramos.Where(t => t.Codigo!.Valor.Contains(consulta.Texto.Trim().ToUpperInvariant()));
```

Con el cambio hecho, dentro del SDK (ver «Cómo se corre» en la [apertura](#u-n4-3)):

```bash
dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --filter FullyQualifiedName~PaginaDeTramosTests --logger console\;verbosity=detailed
```

Compila. Al correr contra la base, EF Core no puede traducirla, y fallan las tres pruebas que filtran (paso 13, `rc=1`):

```text
  Failed El_filtro_busca_dentro_del_codigo_en_la_base_y_sin_importar_mayusculas [2 s]
  Error Message:
   System.InvalidOperationException : The LINQ expression 'DbSet<Tramo>()
    .Where(t => t.Codigo.Valor.Contains(@ToUpperInvariant))' could not be translated. Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. See https://go.microsoft.com/fwlink/?linkid=2101038 for more information.
  …
Total tests: 5
Passed: 2
Failed: 3
```

El mensaje sugiere traer los tramos a la memoria (`ToList`) y filtrar ahí. Sería volver al filtro de EJ-N4.5: con la lista paginada, la base mandaría todos los tramos para quedarse con diez. La salida que eligió el ejemplo es la otra que el mensaje ofrece, «rewrite the query»: una sola condición en SQL, con parámetro, y el resto en LINQ.

Cómo se provoca y cómo se deshace (`SALIDA.md`, paso 18): `cp` guarda el archivo antes del cambio y lo devuelve después; el `diff` sin salida y las 5 pruebas en verde lo confirman.

```bash
cp src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs /tmp/ConsultaDeTramos.cs.orig
sed -i 's#_context.Tramos.FromSql(.*LIKE {patron}""");#_context.Tramos.Where(t => t.Codigo!.Valor.Contains(consulta.Texto.Trim().ToUpperInvariant()));#' src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --filter FullyQualifiedName~PaginaDeTramosTests   # rc 1: 3 de 5 en rojo
cp /tmp/ConsultaDeTramos.cs.orig src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
diff -u /tmp/ConsultaDeTramos.cs.orig src/EJ-N4.20.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs   # rc 0
dotnet test tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj --filter FullyQualifiedName~PaginaDeTramosTests   # rc 0: 5 de 5
```

#### 5. Preguntas guía

- ¿Qué estado muestra la grilla cuando el filtro no encuentra nada, y qué acción ofrece? ¿Y cuando no hay ningún tramo cargado?
  - *Pista:* [T-N4.3.2, parte 2](#t-n4-3-2), segundo bloque; los dos vacíos dibujados, en la parte 4 (paso 4).
- ¿Qué se pierde si el filtro corre en la pantalla sobre la página recibida? Probalo con 23 tramos, páginas de 10 y un código que está en la página 3.
  - *Pista:* [T-N4.3.2, parte 2](#t-n4-3-2), tercer bloque; los 23 tramos son los de `sembrar.sql` y su página 3, la del paso 10 en [T-N4.3.4, parte 4](#t-n4-3-4) (sus filas no son las que deja `sembrar.sql` en el paso 5: en medio están el alta y la baja del paso 8). Ningún ejemplo corre el filtro en memoria sobre una página: se responde con esas dos corridas.
- Un compañero filtra con `FromSqlRaw($"… LIKE '%{texto}%'")`: ¿qué escribe una persona en el buscador para romperlo, y qué cambia `FromSql`?
  - *Pista:* el «Qué no es» del tercer bloque de la [parte 2](#t-n4-3-2) y la cita de `EF-SQL`; en la parte 4, el SQL del paso 5.
- ¿Por qué la consulta ordena también por `Id`?
  - *Pista:* el comentario que precede a `.ThenBy(t => t.Id)` en `ConsultaDeTramos.cs`, [T-N4.3.2, parte 4](#t-n4-3-2).
- ¿Cuándo no aplica? Cuando la colección es corta y llega entera: la lista de bacheos de EJ-N4.11 no tiene filtro ni páginas, y un filtro en memoria como el de EJ-N4.5 alcanza mientras la lista entera llegue a la pantalla.
  - *Pista:* la fila E2 de la [parte 3](#t-n4-3-2) y el tercer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «No hay datos» tanto si no hay tramos como si la búsqueda no encontró ninguno | «Todavía no hay tramos. Dé de alta el primero…» frente a «Ningún tramo tiene «ZZ» en el código. Quitar el filtro» |
| La pantalla recibe la lista entera y filtra en memoria, con la lista paginada | La base filtra y corta; la pantalla recibe la página y el total |
| El texto de la persona pegado en el SQL | `FromSql` con el texto como parámetro, y los comodines escapados |
| La lista vacía cuando la API no respondió | «No se pudo leer la lista de tramos: el servidor no respondió. Reintentar» |

**Antipatrones.** Un solo mensaje para los dos vacíos; filtrar la página recibida; resolver «could not be translated» con `ToList()` antes del `Where`; armar el SQL con interpolación en `FromSqlRaw`; ordenar por una columna que se repite sin un desempate.

**Puntos clave.**
- La grilla muestra y filtra; no carga ni corrige.
- Sin datos y sin coincidencias son dos estados, con dos acciones.
- El filtro lo resuelve la base, con el texto como parámetro.
- Si EF Core no traduce una condición, se escribe esa condición en SQL y el resto sigue en LINQ.

#### 7. Anexo

Plantilla comentada de la lista de un ABM:

| Parte | Pregunta que la completa |
| --- | --- |
| La cabecera | ¿Cuál es la acción primaria de la pantalla («Nuevo tramo»)? |
| El rótulo con la cuenta | ¿Cuántos hay con este filtro, y en qué página estoy? |
| La barra | ¿Qué se busca y en qué dato? ¿Qué tamaños de página hay? ¿Buscar cambia la dirección? |
| La tabla | ¿Qué columnas ve la persona, con qué palabras (la del catálogo para la persona, no la de la API)? ¿Qué columnas ordenan? |
| Las acciones de la fila | ¿Qué consulta, qué corrige y qué borra, y dónde está cada una? ([T-N4.4.6](#t-n4-4-6)) |
| Los estados | ¿Qué dice sin respuesta, sin datos, sin coincidencias y con una página que no existe? |
| La consulta | ¿Quién filtra y corta? ¿Con qué parámetros? ¿Hay un desempate en el orden? |

**Lista de verificación.**
- [ ] Sin datos y sin coincidencias muestran textos y acciones distintos (prueba del panel).
- [ ] El filtro viaja a la API y la base lo resuelve: la prueba con base muestra el SQL con el parámetro.
- [ ] Un `%` en el buscador se busca como texto.
- [ ] Si la API no responde, la lista lo dice y ofrece reintentar.

**Fuentes.** Microsoft Learn, *SQL Queries - EF Core* (`EF-SQL`), actualizada el 2026-11-04: https://learn.microsoft.com/en-us/ef/core/querying/sql-queries (consultada el 2026-12-09). Lab-E2E.WebBlazor (público), `src/MovilidadUrbana.Web/Components/Shared/Grid.razor` y `Components/Pages/Localidades.razor.cs`, en `1f02f40`. Repositorio de guías: `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md`, corrida del 2026-12-09.

<a id="t-n4-3-3"></a>
### T-N4.3.3 Dónde vive la regla

Marca PPS: esencial (heredada de la unidad) · Escenarios: E1, E2 · C4, C5 · Ejemplos: EJ-N4.11 (AC, ver [T-N4.3.1](#t-n4-3-1); aquí, el dominio y el caso de uso del bacheo, con la falla provocada 1); EJ-N4.20 (AC, ver la [apertura](#u-n4-3); aquí, la modificación y la baja); EJ-N4.12 (AC, se construye con [U-N4.5](#u-n4-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A ubicar cada regla del alta del bacheo y de la modificación y la baja del tramo en el centro (el dominio y el caso de uso), de modo que el panel y la API la cumplan sin que ninguno la repita, y a comprobarlo con una prueba que no pasa por la pantalla.

**Qué se necesita.** El caso de uso y su prueba sin base ([U-N1.5](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-5)), la entidad con sus reglas ([U-N1.4](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-4)), el controlador ([T-N3.1.2](Arquitectura-NET-Clean-3-API.md#t-n3-1-2)) y el formulario de [T-N4.3.1](#t-n4-3-1).

El formulario de [T-N4.3.1](#t-n4-3-1) no rechaza un área de cero; aun así, nadie puede guardar un bacheo con área cero, ni desde el panel ni llamando a la API con otro programa. Eso es lo que enseña esta sección: dónde se escribe una regla para que valga para toda vía de carga. El Plan de Trabajo de la PPS lo pone como estructura del proyecto: «reglas de negocio escritas una vez en el centro, probadas sin base ni pantalla, compartidas por panel y API». La sección recorre el camino de un rechazo, del dominio a la pantalla, y muestra qué pasa cuando una regla falta en el centro: la API la deja pasar, aunque el formulario no haya cambiado.

#### 2. Definición

**¿Dónde se escribe la regla del catálogo del bacheo para que la cumplan panel y API?**

**Respuesta: en el centro: en la entidad del dominio, si la regla dice cuándo un bacheo puede existir, y en el caso de uso, si dice cuándo se puede hacer el alta; el panel y la API llegan los dos ahí.**

Resuelve que la regla se escriba una vez. En el bacheo, la entidad (`Bacheo.Crear`) decide que la progresiva caiga dentro del tramo, que el área sea mayor que cero, las precisiones del diccionario (progresiva 9,3; área 7,2) y que el estado nazca detectado, el valor del catálogo de estado; el caso de uso (`AltaDeBacheoHandler`) decide que el tramo exista. La superficie del tramo, el otro catálogo del caso, la controla dos veces: el contrato de la API rechaza la palabra que no está en el catálogo (400), y la entidad rechaza el valor que no está en la enumeración, para quien llegue sin pasar por la API. La guía de UX de Lab-Documentos lo dice del flujo de usuario: «Un flujo describe cómo se opera una regla; no la establece» (`DOC-UX`, en `19fa5b9`); la pantalla, lo mismo. **Qué no es:** la validación del formulario, que sólo anticipa lo que el centro decide. Si se repite en la pantalla, hay dos copias; si sólo está en la pantalla, la API no la tiene.

**¿Qué hace la entidad cuando una corrección rompe una de sus reglas a mitad de camino?**

**Respuesta: nada: revisa todas las reglas antes de cambiar un solo dato, y si una falla, el tramo queda como estaba.**

Resuelve que una modificación rechazada no deje el tramo a medias. `Tramo.Modificar` llama a la misma revisión que `Tramo.Crear` (`Validar`) y recién después asigna; el caso de uso no confirma nada si la entidad lanza su excepción. **Qué no es:** asignar y deshacer. Si la superficie se cambiara antes de revisar las progresivas, un rechazo en el destino dejaría la superficie nueva en un objeto que la unidad de trabajo podría confirmar después.

**¿Qué regla decide si un tramo se puede dar de baja?**

**Respuesta: una del diccionario: «Un tramo con bacheos no se puede borrar» (`Caso-De-Estudio.md` §4.4), que el caso de uso de la baja pregunta al repositorio antes de borrar, y que la base cumple también, como segunda defensa.**

Resuelve que la baja no deje bacheos colgando de un tramo que ya no existe. La baja física es del ejemplo: la matriz del caso no la fija, ni dice quién puede hacerla (`Caso-De-Estudio.md` §6). **Qué no es:** la baja lógica. En EJ-N4.20 la baja borra la fila; la baja lógica, en que el tramo queda en la base y sale de las consultas, es otra decisión del caso, con su fecha y su autor, y se enseña en [T-N2.5.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2). Tampoco es ocultar el botón: quién puede dar de baja lo decide la API, y la vista por nivel sólo lo refleja (EJ-N4.12, [U-N4.5](#u-n4-5)).

Cómo sabe el panel a qué campo corresponde un rechazo es de [T-N4.2.3](#t-n4-2-3): el rechazo lo dice. Aquí se ve de dónde sale ese dato: la excepción del dominio lo lleva, y el controlador lo publica.

```mermaid
flowchart LR
  P["Panel<br/>FormularioDeBacheo"] -->|"POST /api/bacheos"| C["API<br/>BacheosController"]
  C -->|"400: falta un dato<br/>(contrato)"| P
  C --> H["Application<br/>AltaDeBacheoHandler<br/>¿existe el tramo?"]
  H --> D["Domain<br/>Bacheo.Crear<br/>progresiva, área, precisión"]
  D -->|"DomainException<br/>(mensaje y dato)"| C
  H -->|"DomainException<br/>(dato: tramo)"| C
  C -->|"422 con detail y dato"| P
  X["Otro programa<br/>sin panel"] -->|"POST /api/bacheos"| C
```

El artefacto que deja la sección, las reglas en el centro con su prueba sin pantalla, es el que usa la pregunta siguiente: si la lista la corta la base, ¿dónde queda la página que se está mirando para que sobreviva a recargar? ([T-N4.3.4](#t-n4-3-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las reglas del alta y de la modificación del tramo (HC-2, HC-4) están en `Tramo` y en `AltaDeTramoHandler`; la baja, en `DarDeBajaTramoHandler` | C4: la superficie, en el contrato (400) y en la entidad. Fuera del diccionario: el código, la ruta y las progresivas, 422 |
| E2 | Las reglas del bacheo (HC-5) están en `Bacheo` y en `AltaDeBacheoHandler`; el panel no tiene ninguna | Fuera del diccionario: el tramo que no existe y la progresiva fuera del tramo, 422 con su dato |
| E3 | Fuera del compromiso: QGIS escribe en la base sin pasar por la API; para esa vía, las reglas que la base tiene (claves foráneas, restricciones) son la única defensa ([T-N1.4.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-4-3)) | Bloques 1 y 2 |
| E4 | Las pruebas del centro corren sin base ni pantalla en cualquier computadora | — |
| E5 | Fuera del compromiso: la captura sin señal manda a la misma API, y el centro decide igual (guía 7) | C2: cliente MAUI |
| E6, E7 | No aplica: E6 es revisión en oficina; en E7 la regla todavía es un criterio de la historia | — |

En C1, B y C difieren en el camino, no en el lugar de la regla. Con C, la tabla «dónde se valida cada dato» del anexo entra a la especificación, y el agente no la da por cumplida sin la prueba de la API que rompe cada regla.

#### 4. Ejemplos concretos

**EJ-N4.11 (AC, ver [T-N4.3.1](#t-n4-3-1)): las reglas del bacheo en el centro.** La excepción del dominio lleva, además del mensaje, el dato que rompió la regla. Es el mismo archivo en EJ-N4.11 y en EJ-N4.20 (comparados con `diff`, 2026-12-09); completo, se escribe a mano:

```csharp
// src/EJ-N4.11.Tramos.Domain/DomainException.cs (igual en EJ-N4.20)
namespace Tramos.Domain;

/// <summary>
/// Se lanza cuando una operación violaría una regla del dominio o del caso de uso.
/// Dato nombra el dato que rompió la regla (por ejemplo, «ProgresivaKm»), cuando la regla es de un solo dato:
/// así quien muestra el rechazo puede ponerlo al lado de ese dato. Si la regla no es de un dato, queda en null.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message, string? dato = null) : base(message) => Dato = dato;

    /// <summary>El nombre del dato que rompió la regla, como se llama en la entidad; null si la regla no es de un dato.</summary>
    public string? Dato { get; }
}
```

La entidad, completa (se escribe a mano). EJ-N4.20 parte del bacheo de la cadena, que no revisa las precisiones; EJ-N4.11 se las suma:

```csharp
// src/EJ-N4.11.Tramos.Domain/Bacheo.cs
namespace Tramos.Domain;

/// <summary>
/// Un bacheo (un daño del pavimento registrado en el inventario) en un punto de un tramo.
/// Es el primero de los elementos que «cuelgan del tramo». Diccionario de datos v1 del caso, fila «Bacheo»:
/// progresiva dentro del tramo y con precisión 9,3; área mayor que cero y con precisión 7,2; y nace detectado.
/// </summary>
public class Bacheo
{
    public Guid Id { get; private set; }

    /// <summary>El tramo al que pertenece: el dato que guarda la base (clave foránea).</summary>
    public Guid TramoId { get; private set; }

    /// <summary>
    /// El mismo tramo, como objeto (navegación). Puede estar en null aunque TramoId tenga valor:
    /// EF Core no lo trae si la consulta no lo pide.
    /// </summary>
    public Tramo? Tramo { get; private set; }

    /// <summary>Dónde está, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaKm { get; private set; }

    /// <summary>Superficie del daño, en metros cuadrados.</summary>
    public decimal AreaM2 { get; private set; }

    public EstadoDeBacheo Estado { get; private set; }

    /// <summary>El área más grande que admite el diccionario de datos v1: precisión 7,2, hasta 99.999,99 m².</summary>
    public const decimal AreaMaximaM2 = 99_999.99m;

    /// <summary>Los decimales del área: dos (diccionario de datos v1).</summary>
    public const int DecimalesDelArea = 2;

    // Constructor privado: un bacheo se crea con Crear, que hace cumplir las reglas.
    private Bacheo() { }

    /// <summary>
    /// Crea un bacheo sobre un tramo. Estas reglas valen para toda vía de carga: el panel, la API o una prueba.
    /// Cada rechazo nombra su dato, para que quien lo muestre lo ponga al lado de ese dato.
    /// </summary>
    public static Bacheo Crear(Tramo tramo, decimal progresivaKm, decimal areaM2)
    {
        ArgumentNullException.ThrowIfNull(tramo);

        // La misma precisión que la progresiva del tramo: hasta 999999.999 km, con tres decimales.
        if (progresivaKm > Tramo.ProgresivaMaximaKm)
            throw new DomainException("La progresiva del bacheo no puede pasar de 999999.999 km.", nameof(ProgresivaKm));
        if (decimal.Round(progresivaKm, Tramo.DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException("La progresiva del bacheo admite hasta tres decimales: un metro.", nameof(ProgresivaKm));

        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
            throw new DomainException(
                $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.",
                nameof(ProgresivaKm));

        ValidarArea(areaM2);

        return new Bacheo
        {
            Id = Guid.NewGuid(),
            TramoId = tramo.Id,
            Tramo = tramo,
            ProgresivaKm = progresivaKm,
            AreaM2 = areaM2,
            Estado = EstadoDeBacheo.Detectado,
        };
    }

    public void CorregirArea(decimal areaM2)
    {
        ValidarArea(areaM2);
        AreaM2 = areaM2;
    }

    public void MarcarReparado()
    {
        if (Estado == EstadoDeBacheo.Reparado)
            throw new DomainException("El bacheo ya está reparado.", nameof(Estado));
        Estado = EstadoDeBacheo.Reparado;
    }

    /// <summary>
    /// El área: mayor que cero y con la precisión 7,2 del diccionario. Sin las dos últimas reglas, la base
    /// guarda 1.234 como 1.23 sin avisar y rechaza 100000 con un error que la API devolvería como 500.
    /// </summary>
    private static void ValidarArea(decimal areaM2)
    {
        if (areaM2 <= 0)
            throw new DomainException("El área del bacheo tiene que ser mayor que cero.", nameof(AreaM2));
        if (areaM2 > AreaMaximaM2)
            throw new DomainException("El área del bacheo no puede pasar de 99999.99 m².", nameof(AreaM2));
        if (decimal.Round(areaM2, DecimalesDelArea) != areaM2)
            throw new DomainException("El área del bacheo admite hasta dos decimales.", nameof(AreaM2));
    }
}
```

El caso de uso del alta, con su command, completos (se escriben a mano). El código del tramo pasa por las reglas de `CodigoDeTramo` (sin espacios, en mayúsculas, con su formato), y el rechazo de esas reglas se reenvía con el dato del pedido, `Tramo`, que es donde la persona lo escribió:

```csharp
// src/EJ-N4.11.Tramos.Application/AltaDeBacheo/AltaDeBacheoCommand.cs
namespace Tramos.Application.AltaDeBacheo;

/// <summary>
/// Lo que la persona de carga quiere hacer: registrar un bacheo sobre un tramo que ya existe (historia HC-5).
/// El tramo va por su código, como lo lee la persona; el estado no se informa: todo bacheo nace detectado.
/// </summary>
public record AltaDeBacheoCommand(
    string Tramo,
    decimal ProgresivaKm,
    decimal AreaM2);
```

```csharp
// src/EJ-N4.11.Tramos.Application/AltaDeBacheo/AltaDeBacheoHandler.cs
using Tramos.Domain;

namespace Tramos.Application.AltaDeBacheo;

/// <summary>
/// El caso de uso del alta de un bacheo (escenario E2). Las reglas del bacheo (dentro del tramo, área mayor
/// que cero, precisiones) están en Bacheo.Crear; aquí va la del alta: el tramo tiene que existir.
/// El panel y la API llegan los dos aquí: ninguno decide estas reglas por su cuenta.
/// </summary>
public class AltaDeBacheoHandler
{
    /// <summary>El dato que nombran los rechazos del tramo, como se llama en el pedido.</summary>
    public const string DatoTramo = "Tramo";

    private readonly ITramoRepository _tramos;
    private readonly IBacheoRepository _bacheos;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeBacheoHandler(ITramoRepository tramos, IBacheoRepository bacheos, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _tramos = tramos;
        _bacheos = bacheos;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Guid> Handle(AltaDeBacheoCommand command, CancellationToken ct = default)
    {
        // El código del tramo con las reglas del diccionario (sin espacios, en mayúsculas, con su formato).
        // El rechazo del formato se reenvía con el dato del pedido, «Tramo», que es donde la persona lo escribió.
        CodigoDeTramo codigo;
        try
        {
            codigo = CodigoDeTramo.Crear(command.Tramo);
        }
        catch (DomainException ex)
        {
            throw new DomainException(ex.Message, DatoTramo);
        }

        // Regla del alta: el tramo tiene que existir. Se le pregunta al puerto, no a la base.
        var tramo = await _tramos.GetByCodigoAsync(codigo, ct)
            ?? throw new DomainException($"No existe el tramo {codigo}.", DatoTramo);

        var bacheo = Bacheo.Crear(tramo, command.ProgresivaKm, command.AreaM2);
        await _bacheos.AddAsync(bacheo, ct);

        // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return bacheo.Id;
    }
}
```

El controlador traduce el contrato al command y el rechazo a un 422; no tiene ninguna regla (completo, se escribe a mano):

```csharp
// src/EJ-N4.11.Tramos.WebAPI/Controllers/BacheosController.cs
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeBacheo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del bacheo. No tiene reglas: traduce el contrato al Command, llama al caso de uso y traduce el
/// rechazo a un 422. El rechazo lleva, además del mensaje, el dato que rompió la regla («dato»), con el nombre que
/// tiene en el JSON del pedido: así el panel puede ponerlo al lado del campo.
/// </summary>
[ApiController]
[Route("api/bacheos")]
public class BacheosController : ControllerBase
{
    private readonly AltaDeBacheoHandler _alta;
    private readonly IConsultaDeBacheos _consulta;

    public BacheosController(AltaDeBacheoHandler alta, IConsultaDeBacheos consulta)
    {
        _alta = alta;
        _consulta = consulta;
    }

    /// <summary>POST /api/bacheos: el alta. 201 con la ubicación; 422 si el centro lo rechaza; 400 si falta un dato.</summary>
    [HttpPost]
    public async Task<IActionResult> Alta(AltaDeBacheoRequest request, CancellationToken ct)
    {
        Guid id;
        try
        {
            id = await _alta.Handle(
                new AltaDeBacheoCommand(request.Tramo!, request.ProgresivaKm!.Value, request.AreaM2!.Value), ct);
        }
        catch (DomainException ex)
        {
            // El mismo ProblemDetails que en el alta del tramo, con un campo más: el dato que rompió la regla.
            var rechazo = (ObjectResult)Problem(
                title: "El bacheo no cumple una regla del alta.",
                detail: ex.Message,
                statusCode: StatusCodes.Status422UnprocessableEntity);
            if (ex.Dato is not null)
                ((ProblemDetails)rechazo.Value!).Extensions["dato"] = JsonNamingPolicy.CamelCase.ConvertName(ex.Dato);
            return rechazo;
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>GET /api/bacheos/{id}: un bacheo, o 404.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BacheoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var bacheo = await _consulta.PorIdAsync(id, ct);
        return bacheo is null ? NotFound() : Ok(AResponse(bacheo));
    }

    /// <summary>GET /api/bacheos: todos, por tramo y progresiva.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BacheoResponse>>> Todos(CancellationToken ct)
    {
        var bacheos = await _consulta.TodosAsync(ct);
        return Ok(bacheos.Select(AResponse).ToList());
    }

    private static BacheoResponse AResponse(BacheoDto bacheo) => new(
        bacheo.Id,
        bacheo.Tramo,
        bacheo.ProgresivaKm,
        bacheo.AreaM2,
        bacheo.Estado.ToString());
}
```

Los repositorios, la consulta de bacheos y su registro siguen la forma de los del tramo en la cadena ([T-N2.1.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-2)); están en la carpeta del ejemplo.

Resultado esperado, de la corrida con base (`SALIDA.md`, paso 5). Cada regla rota responde 422 con su `dato`, y la lista sigue vacía: no se escribió nada. Dos de los siete casos (sin las líneas `Content-Type` salvo la primera):

```text
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":0}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-2922a30fd11c7a1f1f07ef98888b6111-88d92e5d0d23b068-00","dato":"areaM2"}
 > GET /api/bacheos
 < 200 OK
 < []
 …
 > POST /api/bacheos
 > {"tramo":"RN99990099","progresivaKm":3.25,"areaM2":1.80}
 < 422 Unprocessable Entity
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"No existe el tramo RN99990099.","traceId":"00-d85ea170c444c1bb33fa595535b8859c-4e7d10494ce31633-00","dato":"tramo"}
```

Sin el área, en cambio, la API responde 400 sin llegar al caso de uso: `{"…","status":400,"errors":{"AreaM2":["The AreaM2 field is required."]},…}`. El 400 trae `errors`, un diccionario de campo a mensajes, con la clave en mayúscula (`AreaM2`); el 422 de estos dos ejemplos trae el campo en `dato`, en minúscula (`areaM2`). `Rechazo` ([T-N4.3.1](#t-n4-3-1)) lee las dos formas y compara sin importar mayúsculas. EJ-N4.10, el ejemplo de [U-N4.2](#u-n4-2), publica el campo del 422 en `errors`, con la misma forma que el 400: las dos formas conviven en la guía y la sección dueña es [T-N4.2.3](#t-n4-2-3).


Las pruebas sin base del dominio y del caso de uso están en `tests/EJ-N4.11.Tramos.Domain.Tests/BacheoTests.cs`, `BacheoPrecisionTests.cs` y `tests/EJ-N4.11.Tramos.Application.Tests/AltaDeBacheoHandlerTests.cs`, con un repositorio falso ([T-N1.5.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-5-3)); las de la API con base, en `tests/EJ-N4.11.Tramos.WebAPI.Tests/Api/AltaDeBacheoTests.cs`. Ninguna pasa por la pantalla.

**La falla provocada 1 de EJ-N4.11: el dominio sin las reglas de precisión del área.** Se borran las dos reglas de `ValidarArea`; el formulario no cambia:

```diff
         if (areaM2 <= 0)
             throw new DomainException("El área del bacheo tiene que ser mayor que cero.", nameof(AreaM2));
-        if (areaM2 > AreaMaximaM2)
-            throw new DomainException("El área del bacheo no puede pasar de 99999.99 m².", nameof(AreaM2));
-        if (decimal.Round(areaM2, DecimalesDelArea) != areaM2)
-            throw new DomainException("El área del bacheo admite hasta dos decimales.", nameof(AreaM2));
```

Con el cambio hecho, dentro del SDK (ver «Cómo se corre» en la [apertura](#u-n4-3)):

```bash
dotnet test tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj --filter FullyQualifiedName~AltaDeBacheoTests --logger console\;verbosity=detailed
```

La misma API acepta un área de 1,234 m² (en el JSON, `1.234`) y, con 100.000 m² (`100000`), responde 500 (paso 11, `rc=1`):

```text
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [170 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  Created
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [173 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError
Total tests: 7
Passed: 5
Failed: 2
```

El 201 dice que la base aceptó un área con tres decimales en una columna `numeric(7,2)`; el comentario de `ValidarArea` dice que la base la guarda redondeada sin avisar, y esta salida no muestra el valor guardado (SIN VERIFICAR en esta corrida). El 500 es la base que rechaza un número que no cabe en la columna, y el registro de la API no está en esta salida. Ningún formulario lo habría evitado: la regla tenía que estar en el centro, y la prueba que lo detecta no pasa por la pantalla.

**EJ-N4.20 (AC, ver la [apertura](#u-n4-3)): la modificación y la baja.** La entidad del tramo suma `Modificar`, que revisa las mismas reglas que `Crear` antes de cambiar nada (completa, se escribe a mano):

```csharp
// src/EJ-N4.20.Tramos.Domain/Tramo.cs
namespace Tramos.Domain;

/// <summary>
/// Un segmento de una ruta entre dos progresivas: la unidad central del caso.
/// Es una entidad: la identifica su Id, no sus datos.
/// </summary>
public class Tramo
{
    public Guid Id { get; private set; }

    /// <summary>
    /// Puede faltar. Un tramo cargado desde QGIS sin código existe igual y queda «incompleto»
    /// hasta que alguien lo completa: por eso el código no es un invariante del tramo.
    /// Que el alta desde la aplicación lo exija es una regla del caso de uso (EJ-N1.13).
    /// </summary>
    public CodigoDeTramo? Codigo { get; private set; }

    public Superficie Superficie { get; private set; }

    /// <summary>Progresiva de origen, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaOrigenKm { get; private set; }

    /// <summary>Progresiva de destino, en kilómetros desde el inicio de la ruta.</summary>
    public decimal ProgresivaDestinoKm { get; private set; }

    public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;

    public bool EstaIncompleto => Codigo is null;

    /// <summary>
    /// La progresiva más grande que admite el diccionario de datos v1: precisión 9,3, es decir, hasta
    /// 999.999,999 km. La columna de la base tiene la misma precisión.
    /// </summary>
    public const decimal ProgresivaMaximaKm = 999_999.999m;

    /// <summary>Los decimales de una progresiva: tres, que en kilómetros son un metro (diccionario de datos v1).</summary>
    public const int DecimalesDeLaProgresiva = 3;

    // Constructor privado: la única forma de crear un tramo es Crear, que hace cumplir las reglas.
    private Tramo() { }

    /// <summary>
    /// Crea un tramo. Las reglas de este método son las que, si se rompen, hacen que el tramo
    /// no deba existir en ninguna pantalla ni en ninguna vía de carga.
    /// </summary>
    public static Tramo Crear(
        CodigoDeTramo? codigo,
        Superficie superficie,
        decimal progresivaOrigenKm,
        decimal progresivaDestinoKm)
    {
        Validar(superficie, progresivaOrigenKm, progresivaDestinoKm);

        return new Tramo
        {
            Id = Guid.NewGuid(),
            Codigo = codigo,
            Superficie = superficie,
            ProgresivaOrigenKm = progresivaOrigenKm,
            ProgresivaDestinoKm = progresivaDestinoKm,
        };
    }

    /// <summary>
    /// Corrige la superficie y las progresivas (historia HC-4). Las reglas son las mismas que al crear, y se
    /// revisan todas antes de cambiar nada: si una falla, el tramo queda como estaba. El código y la ruta no
    /// se corrigen aquí (Bloque 2).
    /// </summary>
    public void Modificar(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        Validar(superficie, progresivaOrigenKm, progresivaDestinoKm);

        Superficie = superficie;
        ProgresivaOrigenKm = progresivaOrigenKm;
        ProgresivaDestinoKm = progresivaDestinoKm;
    }

    /// <summary>
    /// Las reglas del tramo. Cada rechazo nombra su dato (el segundo argumento), para que quien lo muestre
    /// lo ponga al lado de ese dato.
    /// </summary>
    private static void Validar(Superficie superficie, decimal progresivaOrigenKm, decimal progresivaDestinoKm)
    {
        if (!Enum.IsDefined(superficie))
            throw new DomainException(
                "La superficie del tramo es obligatoria: pavimentada o no pavimentada.", nameof(Superficie));

        if (progresivaOrigenKm < 0)
            throw new DomainException("La progresiva de origen no puede ser negativa.", nameof(ProgresivaOrigenKm));

        RevisarPrecision(progresivaOrigenKm, "de origen", nameof(ProgresivaOrigenKm));
        RevisarPrecision(progresivaDestinoKm, "de destino", nameof(ProgresivaDestinoKm));

        if (progresivaDestinoKm <= progresivaOrigenKm)
            throw new DomainException(
                "La progresiva de destino tiene que ser mayor que la de origen.", nameof(ProgresivaDestinoKm));
    }

    /// <summary>
    /// La precisión 9,3 del diccionario. Sin esta regla, la base guarda 12.3456 como 12.346 sin avisar,
    /// y rechaza 1000000 con un error que la API devuelve como 500.
    /// </summary>
    private static void RevisarPrecision(decimal progresivaKm, string cual, string dato)
    {
        if (progresivaKm > ProgresivaMaximaKm)
            throw new DomainException($"La progresiva {cual} no puede pasar de 999999.999 km.", dato);
        if (decimal.Round(progresivaKm, DecimalesDeLaProgresiva) != progresivaKm)
            throw new DomainException($"La progresiva {cual} admite hasta tres decimales: un metro.", dato);
    }
}
```

Los dos casos de uso nuevos, completos (se escriben a mano):

```csharp
// src/EJ-N4.20.Tramos.Application/ModificacionDeTramo/ModificarTramo.cs
using Tramos.Domain;

namespace Tramos.Application.ModificacionDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: corregir la superficie o las progresivas de un tramo (HC-4).</summary>
public record ModificarTramoCommand(
    Guid Id,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);

/// <summary>
/// El caso de uso de la modificación. Las reglas son las del tramo (Tramo.Modificar): si una falla, no se
/// confirma nada y el tramo queda como estaba. Devuelve false si el tramo no existe.
/// </summary>
public class ModificarTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ModificarTramoHandler(ITramoRepository repository, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<bool> Handle(ModificarTramoCommand command, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(command.Id, ct);
        if (tramo is null)
            return false;

        tramo.Modificar(command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return true;
    }
}
```

```csharp
// src/EJ-N4.20.Tramos.Application/BajaDeTramo/DarDeBajaTramo.cs
using Tramos.Domain;

namespace Tramos.Application.BajaDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: dar de baja un tramo.</summary>
public record DarDeBajaTramoCommand(Guid Id);

/// <summary>
/// El caso de uso de la baja. Regla del diccionario: un tramo con bacheos no se da de baja (la base lo rechaza
/// también, como segunda defensa). Devuelve false si el tramo no existe.
/// La baja de este ejemplo borra la fila. La baja lógica (el tramo queda en la base, fuera de las consultas) es
/// otra decisión del caso, que llega con la fecha y el autor.
/// </summary>
public class DarDeBajaTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public DarDeBajaTramoHandler(ITramoRepository repository, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<bool> Handle(DarDeBajaTramoCommand command, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(command.Id, ct);
        if (tramo is null)
            return false;

        if (await _repository.TieneBacheosAsync(tramo.Id, ct))
            throw new DomainException($"El tramo {tramo.Codigo} tiene bacheos: no se puede dar de baja.");

        _repository.Remove(tramo);
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return true;
    }
}
```

El puerto del repositorio suma dos métodos, `TieneBacheosAsync` y `Remove` (se escribe a mano; abajo, sólo lo que cambia); su implementación, en `TramoRepository.cs`, es una línea cada uno: `_context.Bacheos.AnyAsync(b => b.TramoId == id, ct)` y `_context.Tramos.Remove(tramo)`:

```csharp
// src/EJ-N4.20.Tramos.Domain/ITramoRepository.cs: los tres métodos de T-N1.1.3, y los dos que se suman
public interface ITramoRepository
{
    // … GetByIdAsync, ExistsByCodigoAsync y AddAsync, como en EJ-N1.12

    /// <summary>¿Tiene bacheos el tramo? Un tramo con bacheos no se da de baja (diccionario de datos v1).</summary>
    Task<bool> TieneBacheosAsync(Guid id, CancellationToken ct = default);

    /// <summary>Prepara la baja del tramo. No confirma: confirma el caso de uso.</summary>
    void Remove(Tramo tramo);
}
```

El contrato de la modificación, completo (se escribe a mano). Como en el alta, los atributos controlan la forma (400) y el dominio, las reglas (422):

```csharp
// src/EJ-N4.20.Tramos.Contracts/ModificacionDeTramoRequest.cs
using System.ComponentModel.DataAnnotations;

namespace Tramos.Contracts;

/// <summary>
/// Lo que manda quien corrige un tramo (el cuerpo del PUT /api/tramos/{id}), historia HC-4: la superficie y las
/// dos progresivas. El código y la ruta no se corrigen por aquí. Como en el alta, los atributos controlan la forma
/// (400) y las reglas del tramo las decide el dominio (422).
/// </summary>
public record ModificacionDeTramoRequest(
    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
    [Required] decimal? ProgresivaOrigenKm,
    [Required] decimal? ProgresivaDestinoKm);
```

Y el controlador del tramo, con la página de la lista ([T-N4.3.4](#t-n4-3-4)), la modificación y la baja, completo (se escribe a mano). Ninguna acción decide una regla; las tres que escriben traducen la excepción del centro con el mismo método, `Rechazo`:

```csharp
// src/EJ-N4.20.Tramos.WebAPI/Controllers/TramosController.cs
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Tramos.Application.AltaDeTramo;
using Tramos.Application.BajaDeTramo;
using Tramos.Application.ModificacionDeTramo;
using Tramos.Application.Lectura;
using Tramos.Contracts;
using Tramos.Domain;

namespace Tramos.WebAPI.Controllers;

/// <summary>
/// El controlador del tramo con su contrato: entra un AltaDeTramoRequest, sale un TramoResponse, y en el medio
/// nadie ve la entidad. Cada traducción está escrita a mano, en un solo lugar.
/// Para el ABM del panel suma la página de la lista, la modificación y la baja. Ninguna acción decide una regla:
/// el rechazo del centro sale como 422, con el dato que rompió la regla («dato») cuando la regla es de un dato.
/// </summary>
[ApiController]
[Route("api/tramos")]
public class TramosController : ControllerBase
{
    /// <summary>Los tamaños de página que acepta la lista.</summary>
    public static readonly int[] Tamanos = [10, 25, 50];

    private readonly AltaDeTramoHandler _alta;
    private readonly ObtenerTramoPorIdHandler _obtener;
    private readonly IConsultaDeTramos _consulta;
    private readonly ModificarTramoHandler _modificar;
    private readonly DarDeBajaTramoHandler _baja;

    public TramosController(
        AltaDeTramoHandler alta,
        ObtenerTramoPorIdHandler obtener,
        IConsultaDeTramos consulta,
        ModificarTramoHandler modificar,
        DarDeBajaTramoHandler baja)
    {
        _alta = alta;
        _obtener = obtener;
        _consulta = consulta;
        _modificar = modificar;
        _baja = baja;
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
            return Rechazo("El tramo no cumple una regla del alta.", ex);
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id }, null);
    }

    /// <summary>PUT /api/tramos/{id}: la modificación (HC-4). 204 si se guardó; 404 si no existe; 422 o 400 si no.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Modificar(Guid id, ModificacionDeTramoRequest request, CancellationToken ct)
    {
        try
        {
            var existe = await _modificar.Handle(new ModificarTramoCommand(
                id,
                Enum.Parse<Superficie>(request.Superficie!),
                request.ProgresivaOrigenKm!.Value,
                request.ProgresivaDestinoKm!.Value), ct);
            return existe ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El tramo no cumple una regla de la modificación.", ex);
        }
    }

    /// <summary>DELETE /api/tramos/{id}: la baja. 204 si se dio de baja; 404 si no existe; 422 si tiene bacheos.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DarDeBaja(Guid id, CancellationToken ct)
    {
        try
        {
            return await _baja.Handle(new DarDeBajaTramoCommand(id), ct) ? NoContent() : NotFound();
        }
        catch (DomainException ex)
        {
            return Rechazo("El tramo no se puede dar de baja.", ex);
        }
    }

    /// <summary>
    /// GET /api/tramos/pagina?q=&amp;orden=&amp;page=&amp;size=: una página de la lista de todos los tramos, con los
    /// mismos nombres que la dirección del panel. orden: codigo (por omisión), -codigo, origen o -origen; page desde 1;
    /// size 10, 25 o 50.
    /// Un valor que no está en esas listas es un pedido mal formado: 400.
    /// </summary>
    [HttpGet("pagina")]
    public async Task<ActionResult<PaginaDeTramosResponse>> Pagina(
        [FromQuery] string? q, [FromQuery] string? orden, [FromQuery] int page = 1, [FromQuery] int size = 10,
        CancellationToken ct = default)
    {
        OrdenDeTramos? elegido = (orden ?? "codigo") switch
        {
            "codigo" => OrdenDeTramos.CodigoAscendente,
            "-codigo" => OrdenDeTramos.CodigoDescendente,
            "origen" => OrdenDeTramos.OrigenAscendente,
            "-origen" => OrdenDeTramos.OrigenDescendente,
            _ => null,
        };
        if (elegido is null)
            ModelState.AddModelError(nameof(orden), "El orden es codigo, -codigo, origen o -origen.");
        if (page < 1)
            ModelState.AddModelError(nameof(page), "La página empieza en 1.");
        if (!Tamanos.Contains(size))
            ModelState.AddModelError(nameof(size), "El tamaño de página es 10, 25 o 50.");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var resultado = await _consulta.PaginaAsync(new ConsultaDeLaLista(q, elegido!.Value, page, size), ct);
        return Ok(new PaginaDeTramosResponse(resultado.Tramos.Select(AResponse).ToList(), resultado.Total, page, size));
    }

    /// <summary>El 422 de siempre, con el dato que rompió la regla, si la regla es de un dato, con su nombre en el JSON.</summary>
    private ObjectResult Rechazo(string titulo, DomainException ex)
    {
        var rechazo = (ObjectResult)Problem(title: titulo, detail: ex.Message, statusCode: StatusCodes.Status422UnprocessableEntity);
        if (ex.Dato is not null)
            ((ProblemDetails)rechazo.Value!).Extensions["dato"] = JsonNamingPolicy.CamelCase.ConvertName(ex.Dato);
        return rechazo;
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

El alta del tramo (`AltaDeTramoHandler`) es la de la cadena, con el dato en cada rechazo: la ruta que no existe y el código repetido nombran `Codigo` («La ruta RN1234 no existe.»), como pide el caso para HC-2: la ruta que no existe es «una regla más del alta, igual que el código repetido» (`Caso-De-Estudio.md` §3.2).

Resultado esperado, de la corrida con base (`SALIDA.md`, paso 5). La modificación que rompe una regla responde 422 con su dato, y el tramo queda como estaba (sin las líneas `Content-Type`):

```text
 > PUT /api/tramos/a7d7d866-219c-4d7b-8f9a-abb1a2ae5403
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":12.5}
 < 422 Unprocessable Entity
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-3131862d8e7dfbe8c932ceca85e5fc27-8587d82431a6d8c4-00","dato":"progresivaDestinoKm"}
 > GET /api/tramos/a7d7d866-219c-4d7b-8f9a-abb1a2ae5403
 < 200 OK
 < {"id":"a7d7d866-219c-4d7b-8f9a-abb1a2ae5403","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
```

La superficie sigue `NoPavimentada` aunque el pedido traía `Pavimentada`: la entidad revisó todo antes de cambiar. Una superficie fuera del catálogo (`"Ripio"`) responde 400 desde el contrato, y un Id que no existe, 404. La baja de un tramo con bacheos responde 422, sin `dato` porque la regla no es de un campo, y el tramo sigue (mismo recorte):

```text
 > DELETE /api/tramos/87f0740c-e37b-444b-96e2-3f44f93c75bc
 < 422 Unprocessable Entity
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no se puede dar de baja.","status":422,"detail":"El tramo RN99990020 tiene bacheos: no se puede dar de baja.","traceId":"00-0c03bfaa2c2e3ad6c15da09851a385a7-2501250d0c4c2556-00"}
 > GET /api/tramos/87f0740c-e37b-444b-96e2-3f44f93c75bc
 < 200 OK
```

La de un tramo sin bacheos responde 204, y después el mismo Id da 404. Las pruebas están en `tests/EJ-N4.20.Tramos.Domain.Tests/ModificarTramoTests.cs`, `tests/EJ-N4.20.Tramos.Application.Tests/ModificarYDarDeBajaTests.cs` (sin base) y `tests/EJ-N4.20.Tramos.WebAPI.Tests/Api/AbmDelTramoTests.cs` (con base). La prueba heredada que esperaba 405 con `DELETE` usa ahora `PATCH`, porque `DELETE` existe desde este ejemplo (notas de `SALIDA.md`).

**El contraste de Lab-E2E.** En el repositorio de EJ-N4.5, cada aplicación trae su propia copia de la clase que enuncia los requisitos de la localidad para la persona, `LocalidadPolicy`: una en la web, una en la API y una en la app MAUI, que difieren sólo en el espacio de nombres (`git diff --stat` entre las tres en `1f02f40`, 2026-12-09: 2 líneas cambiadas). Ahí la web no pasa por la API: tiene su propio dominio, y la copia es parte de ese diseño. En el caso, el panel pasa por la API, y por eso la regla tiene un solo lugar.

**EJ-N4.12 (AC): la vista de consulta, «sin permiso».** Que una persona de consulta no vea el botón de baja no protege nada: la API decide, y el panel sólo refleja lo que la API ya permite. Se construye con el ingreso y los niveles, en [U-N4.5](#u-n4-5).

#### 5. Preguntas guía

- ¿Qué pasa si alguien llama a la API sin pasar por el formulario, con un área de cero? ¿Qué prueba lo demuestra, y pasa por la pantalla?
  - *Pista:* [T-N4.3.3, parte 4](#t-n4-3-3), el «Resultado esperado» de EJ-N4.11 (paso 5) y el párrafo de sus pruebas que le sigue.
- ¿Qué prueba demuestra la regla sin pantalla y sin base?
  - *Pista:* el párrafo de las pruebas de EJ-N4.11 en la [parte 4](#t-n4-3-3); el criterio es el punto 2 de la definición de terminado, en «Qué deja» de la [apertura](#u-n4-3).
- Para cada dato del bacheo: ¿qué regla tiene, quién la decide (contrato, entidad, caso de uso, base) y qué responde la API cuando se rompe?
  - *Pista:* la plantilla del [anexo](#t-n4-3-3) (parte 7), «dónde se valida cada dato», y el primer bloque de la parte 2.
- Te pasan un `Modificar` que asigna la superficie y después revisa las progresivas: ¿qué queda en el tramo si el destino es menor que el origen, y quién lo podría confirmar?
  - *Pista:* [T-N4.3.3, parte 2](#t-n4-3-3), el segundo bloque y su «Qué no es»; la corrida, en el «Resultado esperado» de EJ-N4.20 (paso 5) en la parte 4.
- ¿Cuándo no aplica? Cuando la pantalla no tiene un centro detrás: un prototipo de pantalla con datos de mentira, que se descarta, no necesita la regla en el centro. Y en el panel del caso, cuando lo que se quiere es ayudar a cargar (la lista de superficies, la ayuda «dentro del tramo»): eso es de la pantalla y no repite la regla.
  - *Pista:* el último párrafo de la [parte 1](#t-n4-3-3) y, para la ayuda de carga, el formulario de EJ-N4.11 en [T-N4.3.1, parte 4](#t-n4-3-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| La regla del área en el formulario y en el dominio, con dos topes distintos | La regla en `Bacheo`; el formulario sólo pide que no falte el área |
| El controlador revisa que la progresiva caiga dentro del tramo | El controlador traduce; la entidad decide; la prueba de la API rompe la regla y espera 422 |
| `Modificar` asigna y después valida | `Validar` primero, todas las reglas; después se asigna |
| La baja confía en que la base rechace el tramo con bacheos y devuelve 500 | El caso de uso pregunta `TieneBacheosAsync` y responde 422 con un mensaje para la persona; la base queda como segunda defensa |

**Antipatrones.** La regla sólo en la pantalla; la regla copiada en la pantalla «para avisar antes»; reglas en el controlador; una modificación que deja la entidad a medias; dejar que una restricción de la base llegue a la persona como 500.

**Puntos clave.**
- La regla vive en el centro: la entidad si dice cuándo algo puede existir; el caso de uso si dice cuándo se puede hacer una operación.
- El contrato controla la forma (400); el centro, las reglas (422).
- La prueba de la regla no pasa por la pantalla.
- Si una regla falta en el centro, la API la deja pasar, por bien hecho que esté el formulario.

#### 7. Anexo

Plantilla comentada: dónde se valida cada dato, para el alta del bacheo y la modificación del tramo. La forma es la de la última columna del diccionario (`Caso-De-Estudio.md` §4); las filas son las de los dos ejemplos:

| Dato | Regla | Dónde se decide | Qué responde la API |
| --- | --- | --- | --- |
| Tramo del bacheo | Obligatorio | Contrato | 400 |
| Tramo del bacheo | Con el formato del código, y que exista | Caso de uso (`AltaDeBacheoHandler`) | 422, `dato: tramo` |
| Progresiva del bacheo | Dentro del tramo; 9,3 | Entidad (`Bacheo.Crear`) | 422, `dato: progresivaKm` |
| Área | Mayor que cero; 7,2 | Entidad (`ValidarArea`) | 422, `dato: areaM2` |
| Estado | Nace detectado (catálogo de estado) | Entidad | no se manda |
| Superficie del tramo | Del catálogo | Contrato y entidad | 400 |
| Progresivas del tramo | Origen no negativo, destino mayor; 9,3 | Entidad (`Tramo.Validar`) | 422, con el dato |
| Baja del tramo | Sin bacheos | Caso de uso (`DarDeBajaTramoHandler`); la base, segunda defensa | 422, sin dato |

Para cada fila nueva: ¿qué pasa si la regla falta en el lugar que dice la tercera columna? ¿Qué prueba, sin pantalla, lo detecta?

**Lista de verificación.**
- [ ] Ninguna regla del diccionario está en el panel.
- [ ] Cada regla rota por la API, sin el panel, responde 422 (o 400 si es de forma) y no escribe nada (prueba con base).
- [ ] Cada regla tiene su prueba sin base en el dominio o en el caso de uso.
- [ ] Una modificación rechazada deja la entidad como estaba.
- [ ] Quitar una regla del centro deja en rojo una prueba que no pasa por la pantalla.

**Fuentes.** Lab-Documentos (público), `DOC-UX`, L57, en `19fa5b9`. Lab-E2E.WebBlazor (público), `src/MovilidadUrbana.Web/Application/Localidades/LocalidadPolicy.cs` y sus copias en `MovilidadUrbana.ApiWeb` y `MovilidadUrbana.MAUI`, en `1f02f40`. Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md` §3.2 y §4.4; `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md`, corridas del 2026-12-09.

<a id="t-n4-3-4"></a>
### T-N4.3.4 Orden y paginado con el estado en la URL

Marca PPS: sin fuente en el Plan (el compromiso pide la consulta, no el orden ni el paginado) · Escenarios: E1 · Ejemplos: EJ-N4.20 (AC, ver la [apertura](#u-n4-3); aquí, el estado de la lista, la página que lee la dirección y la acción de la API, con la falla provocada 2)

#### 1. Resumen ejecutivo

**Qué se aprende.** A guardar en la dirección de la pantalla todo lo que define qué parte de la lista se está mirando (la página, su tamaño, el filtro y el orden), a leer cada parámetro como texto y convertirlo con un valor por omisión, a volver a la página 1 cuando cambia el orden, el filtro o el tamaño, y a pasar de página con enlaces.

**Qué se necesita.** La grilla de [T-N4.3.2](#t-n4-3-2) y el ruteo de una página con `@page` ([T-N4.1.2](#t-n4-1-2)).

Con veintitrés tramos y páginas de diez, la persona de carga ordena por código descendente, va a la página 3, corrige un tramo y aprieta F5 para ver si quedó bien. Si el orden y la página vivían sólo en la memoria del componente, F5 la devuelve a la página 1 ordenada por código. Y si un compañero le pide «mandame la lista donde está ese tramo», no hay nada que mandar. Esta sección pone ese estado en la dirección, donde sobrevive a recargar y se puede copiar. El tema no tiene fuente en el Plan de Trabajo: el compromiso pide la consulta, no su orden ni su paginado.

#### 2. Definición

Dos términos de apoyo. La **cadena de consulta** (*query string*) es la parte de la dirección que va después de `?`, con pares `nombre=valor` separados por `&`: en `tramos?page=3&size=10&orden=codigo`, `page`, `size` y `orden`. **Paginar** es mostrar una colección por partes de tamaño fijo, las páginas, con un control para pasar de una a otra, el paginador.

**¿Qué hace que el listado de tramos, ordenado por código y en la página 3, sobreviva a F5 y se pueda pasar por chat?**

**Respuesta: que la página, su tamaño, el filtro y el orden viajen en la cadena de consulta de la dirección, y que la pantalla se dibuje a partir de ella.**

Resuelve que recargar o compartir la dirección muestre lo mismo. Una página de Blazor recibe un parámetro de la cadena de consulta con el atributo `[SupplyParameterFromQuery]`: «Use the `[SupplyParameterFromQuery]` attribute to specify that a component parameter comes from the query string» (`MS-NAV`, «Query strings»). **Qué no es:** estado escondido en el navegador o en el servidor: ni el almacenamiento local del navegador (`localStorage`), ni una cookie, ni un campo del componente que vive en el circuito. Los tres hacen que la lista recuerde, pero la dirección no lo dice, y otra persona que la abre ve otra cosa. El panel sí guarda en `localStorage` una cosa: el tema claro u oscuro (`wwwroot/js/tema.js`, de [T-N4.9.1](#t-n4-9-1)), que es una preferencia de quien mira y no parte de lo que se mira (criterio de esta guía).

**¿Por qué la página lee cada parámetro de la dirección como texto, si la página es un número?**

**Respuesta: porque la dirección la puede escribir cualquiera; leída como texto, la conversión es del código, que decide qué hacer con un valor que no sirve: volver al valor por omisión.**

Resuelve que `tramos?page=abc` muestre la página 1 en vez de fallar. Blazor sabe convertir: «Component parameters supplied from the query string support the following types: `bool`, `DateTime`, `decimal`, `double`, `float`, `Guid`, `int`, `long`, `string`», con «culture-invariant formatting» (`MS-NAV`, «Query strings»). Qué hace con `page=abc` si el parámetro es `int?` no está en la página consultada ni se midió: SIN VERIFICAR. EJ-N4.20 no depende de eso: lee `string?` y convierte en `EstadoDeLaLista.Desde`, donde lo que no sirve vuelve a la página 1, al tamaño 10 y al orden por código (criterio del material). **Qué no es:** validar la regla de la consulta en la pantalla. La API tiene su propio contrato para la misma consulta y responde 400 a `size=7` o a `orden=nombre`; el panel no manda nunca un valor fuera de la lista, porque ya lo convirtió.

**¿Qué página muestra la lista cuando la persona cambia el orden, el filtro o el tamaño?**

**Respuesta: la página 1: la página 3 de un orden no tiene nada que ver con la página 3 de otro.**

Resuelve que la persona no caiga en una página sin relación con lo que estaba viendo, o en una que ya no existe porque el filtro dejó menos tramos. Cambiar de página, en cambio, conserva el orden, el filtro y el tamaño. **Qué no es:** volver a la página 1 por cualquier cambio. Pasar a la página siguiente no toca lo demás; y después de una acción del ABM la lista se vuelve a leer en la misma página ([T-N4.3.5](#t-n4-3-5)).

**¿Cómo pasa la persona a la página siguiente sin que el estado quede escondido en el componente?**

**Respuesta: con enlaces: cada número del paginador, «Anterior» y «Siguiente» son `<a href>` a la dirección de esa página, y lo mismo los encabezados que ordenan y los tamaños de página.**

Resuelve que cada página tenga su dirección, que se pueda abrir en otra pestaña y que el botón «Atrás» del navegador vuelva a la anterior. **Qué no es:** un botón con un evento (`@onclick`) que cambia un campo del componente y vuelve a pedir la lista: muestra la página nueva, pero la dirección sigue diciendo la de antes. En el ABM, lo que cambia datos es botón y lo que cambia de lugar es enlace ([T-N4.4.6](#t-n4-4-6)).

El artefacto que deja la sección, la lista con su estado en la dirección, es el que usa la pregunta siguiente: después de dar de alta un tramo desde esa lista, ¿cuándo puede decir la pantalla que se guardó? ([T-N4.3.5](#t-n4-3-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La lista de tramos de HC-3 y HC-4, con orden y páginas en la dirección: la persona vuelve al mismo lugar después de corregir | C3: el compromiso pide la consulta, no el orden ni el paginado; con pocos tramos, la lista entera alcanza |
| E2 | La lista de bacheos de EJ-N4.11 no pagina; con el inventario de los Bloques 1 y 2 se le suma la misma forma (criterio de esta guía) | C3: Bloques 1 y 2 |
| E3 | No aplica: QGIS tiene su propia tabla de atributos | — |
| E4 | La misma dirección abre la misma página en otra computadora, con los mismos datos | — |
| E5 a E7 | No aplica: E5 captura sin lista, E6 es revisión en oficina y E7 es anterior al código | — |

En C1 no hay diferencia de contenido. Con C, la tabla del anexo (parámetro, valores, omisión, qué hace al cambiar) entra a la especificación como el contrato de la dirección.

#### 4. Ejemplos concretos

**EJ-N4.20 (AC, ver la [apertura](#u-n4-3)): el estado de la lista en la dirección.** La página `/tramos` lee los cuatro parámetros como texto y se los pasa al ABM, que es el componente interactivo (completa, se escribe a mano):

```razor
@* src/EJ-N4.20.Tramos.Panel/Components/Pages/ListaDeTramos.razor *@
@page "/tramos"

<PageTitle>Tramos · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Tramos</span>
</nav>

@* La página lee la dirección y se la pasa al ABM tal como llegó. Cada parámetro es string?: la conversión, con sus
   valores por omisión, es de EstadoDeLaLista. El ABM es interactivo (abre modales); la página no. *@
<AbmDeTramos @rendermode="InteractiveServer" Page="@Page" Size="@Size" Q="@Q" Orden="@Orden" />

@code {
    [SupplyParameterFromQuery(Name = "page")] public string? Page { get; set; }
    [SupplyParameterFromQuery(Name = "size")] public string? Size { get; set; }
    [SupplyParameterFromQuery(Name = "q")] public string? Q { get; set; }
    [SupplyParameterFromQuery(Name = "orden")] public string? Orden { get; set; }
}
```

El estado de la lista, con la conversión, las reglas del cambio y las dos direcciones que arma (la del panel y la de la API), completo (se escribe a mano):

```csharp
// src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
using System.Globalization;

namespace Tramos.Panel.Datos;

/// <summary>
/// El estado de la lista de tramos, entero en la dirección: page, size, q y orden. Así sobrevive a F5 y se puede
/// pasar por chat. Nada vive en localStorage ni en una cookie.
/// Cada parámetro llega como texto (o no llega) y se convierte a mano: un valor que no sirve vuelve al de omisión,
/// en vez de romper la página. Cambiar el orden, el filtro o el tamaño vuelve a la página 1.
/// </summary>
public sealed record EstadoDeLaLista(int Page, int Size, string? Q, string Orden)
{
    public static readonly int[] Tamanos = [10, 25, 50];

    public static readonly string[] Ordenes = ["codigo", "-codigo", "origen", "-origen"];

    public static readonly EstadoDeLaLista PorOmision = new(1, 10, null, "codigo");

    public static EstadoDeLaLista Desde(string? page, string? size, string? q, string? orden)
    {
        var pagina = int.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out var p) && p >= 1 ? p : 1;
        var tamano = int.TryParse(size, NumberStyles.None, CultureInfo.InvariantCulture, out var t) && Tamanos.Contains(t) ? t : 10;
        var texto = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        var elegido = orden is not null && Ordenes.Contains(orden) ? orden : "codigo";
        return new EstadoDeLaLista(pagina, tamano, texto, elegido);
    }

    public EstadoDeLaLista ConPagina(int pagina) => this with { Page = pagina };

    public EstadoDeLaLista ConTamano(int tamano) => this with { Size = tamano, Page = 1 };

    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden, Page = 1 };

    public EstadoDeLaLista SinFiltro() => this with { Q = null, Page = 1 };

    /// <summary>La dirección del panel con este estado, relativa a la base («tramos?page=…»).</summary>
    public string Href => "tramos?" + Parametros();

    /// <summary>El mismo estado, como lo pide la API.</summary>
    public string ConsultaDeLaApi => "api/tramos/pagina?" + Parametros();

    private string Parametros()
    {
        var partes = new List<string>
        {
            $"page={Page.ToString(CultureInfo.InvariantCulture)}",
            $"size={Size.ToString(CultureInfo.InvariantCulture)}",
            $"orden={Uri.EscapeDataString(Orden)}",
        };
        if (Q is not null)
            partes.Add($"q={Uri.EscapeDataString(Q)}");
        return string.Join("&", partes);
    }
}
```

En el componente del ABM ([T-N4.3.2](#t-n4-3-2)), el estado se arma en `OnParametersSetAsync`, que corre cada vez que cambia la dirección, y cada enlace sale de él: `estado.ConPagina(numero).Href` en el paginador, `estado.ConOrden(Siguiente("codigo")).Href` en el encabezado, `estado.ConTamano(tamano).Href` en los tamaños. El buscador es un formulario `GET` que manda `q`, `size` y `orden`, y no manda `page`: buscar vuelve a la página 1.

Del lado de la API, la acción `Pagina` del controlador ([T-N4.3.3](#t-n4-3-3), completo) recibe los mismos nombres y responde 400 a lo que no está en sus listas; la respuesta trae la página y el total, para que el panel arme el paginador sin pedir la lista entera (completo, se escribe a mano):

```csharp
// src/EJ-N4.20.Tramos.Contracts/PaginaDeTramosResponse.cs
namespace Tramos.Contracts;

/// <summary>
/// Una página de la lista de tramos (GET /api/tramos/pagina): los tramos de esa página, cuántos hay en total con
/// ese filtro, y la página y el tamaño que se usaron. Con el total, el panel arma el paginador sin pedir la lista entera.
/// </summary>
public record PaginaDeTramosResponse(
    IReadOnlyList<TramoResponse> Tramos,
    int Total,
    int Pagina,
    int Tamano);
```

Resultado esperado, de la corrida. La conversión de cada parámetro, con valores buenos, ausentes y malos (`SALIDA.md`, paso 4):

```text
 page=3 size=25 q= rn9998  orden=-codigo -> tramos?page=3&size=25&orden=-codigo&q=rn9998
 page=∅ size=∅ q=∅ orden=∅ -> tramos?page=1&size=10&orden=codigo
 page=abc size=7 q=    orden=nombre -> tramos?page=1&size=10&orden=codigo
 page=0 size=-10 q= orden=ORIGEN -> tramos?page=1&size=10&orden=codigo
 page=+2 size=1e1 q=∅ orden=∅ -> tramos?page=1&size=10&orden=codigo
 page=99999999999 size=50 q=∅ orden=-origen -> tramos?page=1&size=50&orden=-origen
```

`+2` y `1e1` no pasan porque la conversión acepta sólo dígitos (`NumberStyles.None`); `99999999999` no cabe en un `int` y vuelve a 1; `ORIGEN` no está en la lista, que distingue mayúsculas. La página 3, ordenada por código descendente, con su paginador hecho de enlaces (paso 4, recortado):

```text
   el panel pidió: GET /api/tramos/pagina?page=3&size=10&orden=-codigo
   filas: RN99980030, RN99980020, RN99980010
   <nav class="pager" aria-label="Páginas"><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=-codigo" rel="prev">Anterior</a><a class="pager__link" href="tramos?page=1&amp;size=10&amp;orden=-codigo">1</a><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=-codigo">2</a><span class="pager__link is-active" aria-current="page">3</span><span class="pager__link is-disabled" aria-disabled="true …
```

El panel, pedido con `curl` (paso 10), manda la página 3 ya dibujada a partir de la dirección: «23 tramos · página 3 de 3», las filas `RN99990020`, `RN99990030` y `RN99990040`, el encabezado «Código» con `aria-sort="ascending"` y su enlace a `tramos?page=1&size=10&orden=-codigo` (vuelve a la página 1), y el paginador `Anterior → tramos?page=2&size=10&orden=codigo · 1 · 2 · 3 (actual) · Siguiente (inactivo)`. Es el HTML que el servidor manda a quien abre esa dirección, sin ningún estado previo: el de F5 o el de una dirección recibida por chat. Con `/tramos?page=abc&size=7&orden=nombre`, la página 1, de 10, por código. En el navegador no se probó (ver la [apertura](#u-n4-3)).

La base corta la página: con `page=3` y `size=10`, `OFFSET 20` y `LIMIT 10`, y el total sale de un `count(*)` aparte (paso 5):

```text
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      ORDER BY t."Codigo", t."Id"
      LIMIT @p1 OFFSET @p
      @p1 = 10
      @p = 20
 Total 23; en la página: RN99980210, RN99990020, RN99990030
```

Y la API, con un tamaño que no está en su lista: `400 /api/tramos/pagina?size=7` (paso 9). Las pruebas de la conversión están en `tests/EJ-N4.20.Tramos.Panel.Tests/EstadoDeLaListaTests.cs`.

**La falla provocada 2 de EJ-N4.20: cambiar el orden sin volver a la página 1.** En `ConOrden` se quita `Page = 1`:

```diff
     public EstadoDeLaLista ConTamano(int tamano) => this with { Size = tamano, Page = 1 };
-    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden, Page = 1 };
+    public EstadoDeLaLista ConOrden(string orden) => this with { Orden = orden };
     public EstadoDeLaLista SinFiltro() => this with { Q = null, Page = 1 };
```

Con el cambio hecho, dentro del SDK (ver «Cómo se corre» en la [apertura](#u-n4-3)):

```bash
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~EstadoDeLaListaTests\|FullyQualifiedName~La_pagina_3 --logger console\;verbosity=detailed
```

El enlace del encabezado lleva ahora a la página 3 con el orden nuevo, y fallan las dos pruebas que lo miran (paso 12, `rc=1`):

```text
  Failed La_pagina_3_ordenada_es_la_que_pide_la_direccion_y_el_paginador_son_enlaces [546 ms]
  Error Message:
     cambiar el orden vuelve a la página 1
  String lengths are both 34. Strings differ at index 12.
  Expected: "tramos?page=1&size=10&orden=codigo"
  But was:  "tramos?page=3&size=10&orden=codigo"
  -----------------------^
  Failed Cambiar_orden_tamano_o_filtro_vuelve_a_la_pagina_1_y_cambiar_de_pagina_no_toca_lo_demas [1 ms]
  …
Total tests: 10
Passed: 7
Failed: 2
```

Nada se rompe a la vista: la página 3 del orden descendente existe y tiene tramos. Por eso la regla necesita su prueba.

Cómo se provoca y cómo se deshace (`SALIDA.md`, paso 18): `cp` guarda el archivo antes del cambio y lo devuelve después; el `diff` sin salida y las pruebas en verde lo confirman.

```bash
cp src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs /tmp/EstadoDeLaLista.cs.orig
sed -i 's/this with { Orden = orden, Page = 1 }/this with { Orden = orden }/' src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~EstadoDeLaListaTests|FullyQualifiedName~La_pagina_3'   # rc 1: 2 en rojo
cp /tmp/EstadoDeLaLista.cs.orig src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs
diff -u /tmp/EstadoDeLaLista.cs.orig src/EJ-N4.20.Tramos.Panel/Datos/EstadoDeLaLista.cs   # rc 0
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter 'FullyQualifiedName~EstadoDeLaListaTests|FullyQualifiedName~La_pagina_3'   # rc 0: 9 en verde y 1 ignorada (la de la categoría Api, sin API)
```

#### 5. Preguntas guía

- ¿Qué parámetros tiene que llevar la dirección para que otra persona vea exactamente la misma parte de la lista? ¿Y cuál no hace falta, porque tiene un valor por omisión?
  - *Pista:* [T-N4.3.4, parte 2](#t-n4-3-4), primer bloque, y la columna «Por omisión» del anexo (parte 7).
- ¿Qué hace la pantalla con `tramos?page=0&size=7`, y qué hace la API con el mismo pedido? ¿Por qué no es contradictorio?
  - *Pista:* el segundo bloque de la [parte 2](#t-n4-3-4); en la parte 4, la conversión de cada parámetro (paso 4) y la API con un tamaño que no está en su lista (paso 9).
- ¿Qué cambios vuelven a la página 1, y cuál no?
  - *Pista:* el tercer bloque de la [parte 2](#t-n4-3-4), la columna «Al cambiar» del anexo y la falla provocada 2 de EJ-N4.20 en la parte 4.
- Te pasan un paginador hecho con `<button @onclick="() => pagina++">`: ¿qué pierde la persona, y cómo lo comprobás sin navegador?
  - *Pista:* el «Qué no es» del cuarto bloque de la [parte 2](#t-n4-3-4); sin navegador, el panel pedido con `curl` (paso 10) en la parte 4 y la primera casilla de la lista de verificación.
- ¿Cuándo no aplica? Cuando la colección cabe en una pantalla y no tiene orden propio: la lista de bacheos de EJ-N4.11. Y lo que no es estado de la lista, como el tema de colores, no va en la dirección.
  - *Pista:* la fila E2 de la [parte 3](#t-n4-3-4) y el primer bloque de la parte 2: qué es el estado de la lista.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| F5 en la página 3 vuelve a la página 1 | `tramos?page=3&size=10&orden=-codigo` dibuja la página 3, ordenada, también recién abierta |
| `[SupplyParameterFromQuery] public int Page` y una página que no se sabe qué hace con `page=abc` | `string? Page` y una conversión con valor por omisión, con su prueba |
| Cambiar el orden deja la página 3 | Cambiar el orden, el filtro o el tamaño vuelve a la página 1; cambiar de página no toca lo demás |
| El paginador son botones con eventos | El paginador son enlaces, con `aria-current="page"` en la actual |

**Antipatrones.** Guardar la página o el filtro en `localStorage`, en una cookie o en un campo del componente; confiar en la conversión del framework sin saber qué hace con un valor malo; recibir la lista entera y paginar en la pantalla; mandar a la API valores sin convertir.

**Puntos clave.**
- Lo que define qué parte de la lista se mira vive en la dirección.
- Cada parámetro se lee como texto y se convierte con un valor por omisión.
- Cambiar orden, filtro o tamaño vuelve a la página 1.
- Pasar de página es ir a otra dirección: enlaces, no eventos.

#### 7. Anexo

Plantilla comentada del contrato de la dirección de una lista:

| Parámetro | Valores | Por omisión | Al cambiar | Pregunta que lo completa |
| --- | --- | --- | --- | --- |
| `page` | entero desde 1 | 1 | conserva lo demás | ¿Qué muestra una página que no existe? |
| `size` | 10, 25 o 50 | 10 | vuelve a la página 1 | ¿Qué tamaños tienen sentido para esta lista? |
| `q` | texto, sin espacios al borde | ninguno | vuelve a la página 1 | ¿En qué dato se busca, y quién busca? ([T-N4.3.2](#t-n4-3-2)) |
| `orden` | `codigo`, `-codigo`, `origen`, `-origen` | `codigo` | vuelve a la página 1 | ¿Qué columnas ordenan, y cuál desempata? |

**Lista de verificación.**
- [ ] La dirección sola dibuja la página: `curl` a la dirección trae la misma página que ve la persona.
- [ ] Cada parámetro malo o ausente cae en su valor por omisión (prueba con valores malos).
- [ ] Cambiar orden, filtro o tamaño vuelve a la página 1, y una prueba lo mira.
- [ ] El paginador, los encabezados y los tamaños son enlaces.
- [ ] La página la corta la base; la API responde 400 a valores fuera de su lista.

**Fuentes.** Microsoft Learn, *ASP.NET Core Blazor navigation* (`MS-NAV`), versión 10.0, actualizada el 2026-12-02, sección «Query strings»: https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0 (consultada el 2026-12-09). Repositorio de guías: `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md`, corrida del 2026-12-09.

<a id="t-n4-3-5"></a>
### T-N4.3.5 El acuse: el resultado, no la intención

Marca PPS: esencial (el alta del tramo está en el compromiso) · Escenarios: E1, E2 · Ejemplos: EJ-N4.20 (AC, ver la [apertura](#u-n4-3); aquí, el acuse del alta, de la modificación y de la baja, con la falla provocada 1); EJ-N4.11 (AC, ver [T-N4.3.1](#t-n4-3-1); aquí, el acuse que sale de la lista del servidor)

#### 1. Resumen ejecutivo

**Qué se aprende.** A avisarle a la persona que su alta, su corrección o su baja se hizo sólo cuando el servidor respondió que sí, con el dato que guardó el servidor, y a volver a leer la lista después de cada acción; y a dejar el rechazo dentro del modal, sin acuse.

**Qué se necesita.** El ABM de [T-N4.3.2](#t-n4-3-2), el rechazo en su campo de [T-N4.3.1](#t-n4-3-1) y los estados del alta de [T-N4.2.2](#t-n4-2-2).

Un término de apoyo: el **acuse** es el aviso de que una acción se hizo («Tramo RN99990040 guardado.»). La tentación es ponerlo cuando la persona aprieta «Dar de alta»: la pantalla responde al instante y todo parece andar. Pero en ese momento nadie sabe si el servidor va a aceptar el tramo. Si después llega un 422, la persona ve el acuse verde y el error a la vez, y no sabe a cuál creerle; si ya cerró el modal, se va convencida de que el tramo quedó. Esta sección pone el acuse después de la respuesta, lo arma con lo que el servidor guardó y vuelve a leer la lista, para que lo que la persona ve al lado del acuse sea lo que hay en la base.

#### 2. Definición

**¿Cuándo puede decir el panel «Tramo guardado.», y qué lista muestra al lado?**

**Respuesta: sólo cuando el servidor respondió que sí (un 2xx: cualquier código de 200 a 299, como 201 o 204), y al lado muestra la lista vuelta a leer del servidor después de la acción.**

Resuelve que el acuse sea verdad. En EJ-N4.20, `ClienteDeTramos` devuelve uno de tres resultados (hecho, rechazado o sin respuesta), y el acuse se escribe sólo en la rama del hecho; después, la lista se pide otra vez a la API. Es el criterio del material para el ABM, que EJ-N4.20 demuestra con su falla provocada 1: el acuse se emite sobre el resultado, no sobre la intención. **Qué no es:**
- **Un aviso flotante que aparece y se va** (un *toast*). El acuse de los ejemplos es un párrafo en la zona de contenido de la página, con `role="status"`, que queda hasta la próxima acción. Que un aviso flotante sea peor para este panel es criterio del material, SIN VERIFICAR: ningún ejemplo lo compara, ni se probó cómo anuncia cada uno un lector de pantalla.
- **La validación del formulario** ([T-N4.3.1](#t-n4-3-1)), que dice qué falta o qué rompió una regla; el acuse dice qué se hizo.

**¿Por qué el acuse dice el código que guardó el servidor y no el que escribió la persona?**

**Respuesta: porque el servidor normaliza lo que recibe, y el acuse tiene que nombrar lo que quedó en la base.**

Resuelve que la persona lea lo que va a encontrar en la lista. El diccionario pide guardar los códigos sin espacios y en mayúsculas (`Caso-De-Estudio.md` §4): si la persona escribió ` rn99990040 `, el tramo quedó como `RN99990040`. En EJ-N4.20, con el 201, el panel lee la ubicación que devolvió la API, pide ese tramo y arma el acuse con su código. En EJ-N4.11 lo mismo se resuelve de otra forma: el formulario va a la lista con el Id nuevo en la dirección (`bacheos?nuevo=…`), y la lista da el acuse sólo si ese Id está entre los bacheos que devolvió la API. **Qué no es:** repetir lo tipeado. Un acuse armado con lo que escribió la persona puede nombrar un tramo que no existe con ese texto.

**¿Dónde queda el rechazo del servidor cuando la acción se pidió desde un modal?**

**Respuesta: dentro del modal, debajo del campo que nombra, con lo escrito intacto y sin acuse; si el modal es un asistente de pasos, vuelve al paso de ese campo.**

Resuelve que la persona corrija sin volver a cargar todo. En el alta de EJ-N4.20, un 422 que nombra el código lleva el asistente al paso 1; uno que nombra una progresiva, al paso 2. **Qué no es:** cerrar el modal y mostrar el error en la lista, ni el silencio. Si el servidor no respondió, la pantalla lo dice («No se pudo guardar: el servidor no respondió. Lo escrito sigue aquí; pruebe de nuevo.») y no hay acuse. En la baja, que no tiene modal propio, el rechazo va arriba de la lista: «No se dio de baja: …». La guarda que pregunta antes de la baja es de [T-N4.4.2](#t-n4-4-2); el botón deshabilitado mientras la acción corre, de [T-N4.4.6](#t-n4-4-6); el texto de cada aviso, de [T-N4.2.3](#t-n4-2-3).

El artefacto que deja la sección, el ABM con acuses que dicen la verdad, cierra el capítulo: la persona carga, encuentra, corrige y da de baja, y lo que la pantalla afirma es lo que hay en la base. Cómo se comprueba con una persona de carga real que completa el alta sin ayuda es de [U-N4.7](#u-n4-7).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | «Tramo RN99990040 guardado.», «Tramo RN99990030 actualizado.» y «Tramo RN99980210 dado de baja.», cada uno con el sí del servidor (HC-2, HC-4; la baja es del ejemplo, sin historia en el caso) | Fuera del diccionario: con un 422, ningún acuse; el mensaje queda en su campo |
| E2 | «Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.», que da la lista sólo si el bacheo está entre los que devolvió la API (HC-5) | Fuera del diccionario: igual que en E1 |
| E3 | No aplica: QGIS confirma su propia edición | — |
| E4 | En otra computadora, el acuse aparece sólo si la API de esa computadora respondió; con la API caída, el aviso de que no respondió | — |
| E5 | Fuera del compromiso: sin señal no hay respuesta del servidor, y la captura de un toque necesita otra forma de acuse, de la guía 7 ([T-N13.8.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-1); en esta guía, como contexto, [U-N4.8](#u-n4-8)) | C2: cliente MAUI |
| E6, E7 | No aplica: E6 es revisión en oficina; E7 es anterior al código | — |

En C1 no hay diferencia de contenido. Con C, «el acuse sólo con el 2xx, y la lista vuelta a leer» entra a la especificación con la prueba que pone el acuse antes de tiempo y queda en rojo.

#### 4. Ejemplos concretos

**EJ-N4.20 (AC, ver la [apertura](#u-n4-3)): los acuses del ABM.** El cliente del panel devuelve qué pasó con cada envío; sólo `Hecho` lleva a un acuse (completo, se escribe a mano):

```csharp
// src/EJ-N4.20.Tramos.Panel/Api/ClienteDeTramos.cs
using System.Net;
using System.Net.Http.Json;
using Tramos.Contracts;
using Tramos.Panel.Datos;

namespace Tramos.Panel.Api;

/// <summary>
/// El panel habla con la API por HTTP, como cualquier otro cliente: no referencia Application ni Domain (sólo
/// Contracts). Las reglas del tramo las decide la API; el panel muestra lo que ella responde.
/// La dirección de la API sale de la configuración («Api:BaseUrl»); en desarrollo, la del mismo equipo (loopback).
/// </summary>
public class ClienteDeTramos
{
    private readonly HttpClient _http;

    public ClienteDeTramos(HttpClient http) => _http = http;

    /// <summary>Una página de la lista, como la pide la dirección del panel; null si la API no respondió bien.</summary>
    public async Task<PaginaDeTramosResponse?> PaginaAsync(EstadoDeLaLista estado, CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<PaginaDeTramosResponse>(estado.ConsultaDeLaApi, ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <summary>Un tramo por su Id. SinRespuesta si la API no respondió; Tramo en null si no existe.</summary>
    public async Task<(bool SinRespuesta, TramoResponse? Tramo)> ObtenerAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            using var respuesta = await _http.GetAsync($"api/tramos/{id}", ct);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                return (false, null);
            respuesta.EnsureSuccessStatusCode();
            return (false, await respuesta.Content.ReadFromJsonAsync<TramoResponse>(ct));
        }
        catch (HttpRequestException)
        {
            return (true, null);
        }
    }

    public Task<ResultadoDelEnvio> AltaAsync(AltaDeTramoRequest pedido, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PostAsJsonAsync("api/tramos", pedido, ct), ct);

    public Task<ResultadoDelEnvio> ModificarAsync(Guid id, ModificacionDeTramoRequest pedido, CancellationToken ct = default) =>
        EnviarAsync(() => _http.PutAsJsonAsync($"api/tramos/{id}", pedido, ct), ct);

    public Task<ResultadoDelEnvio> DarDeBajaAsync(Guid id, CancellationToken ct = default) =>
        EnviarAsync(() => _http.DeleteAsync($"api/tramos/{id}", ct), ct);

    /// <summary>Un envío que cambia algo: sólo un 2xx es Hecho. Lo demás es Rechazado (con lo que dijo la API) o SinRespuesta.</summary>
    private static async Task<ResultadoDelEnvio> EnviarAsync(Func<Task<HttpResponseMessage>> enviar, CancellationToken ct)
    {
        HttpResponseMessage respuesta;
        try
        {
            respuesta = await enviar();
        }
        catch (HttpRequestException)
        {
            return new ResultadoDelEnvio.SinRespuesta();
        }

        using (respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return new ResultadoDelEnvio.Hecho(respuesta.Headers.Location);
            return new ResultadoDelEnvio.Rechazado(await Rechazo.LeerAsync(respuesta, ct));
        }
    }
}

/// <summary>Lo que pasó con un envío. El acuse sólo se da con Hecho: es el resultado, no la intención.</summary>
public abstract record ResultadoDelEnvio
{
    /// <summary>Hecho; en un alta, con la ubicación del recurso nuevo que devolvió el servidor.</summary>
    public sealed record Hecho(Uri? Ubicacion) : ResultadoDelEnvio;

    public sealed record Rechazado(Rechazo Rechazo) : ResultadoDelEnvio;

    public sealed record SinRespuesta : ResultadoDelEnvio;
}
```

Se registra en el `Program.cs` del panel como el de bacheos ([T-N4.3.1](#t-n4-3-1)), con `AddHttpClient<ClienteDeTramos>`. En el componente del ABM (completo en [T-N4.3.2](#t-n4-3-2)), el alta da el acuse sólo en la rama `Hecho`, con el código del tramo que pide a la API, y si no, deja el asistente en el paso del campo rechazado. Es `DarDeAltaAsync`, el fragmento que se leyó en [T-N4.3.2, parte 4](#t-n4-3-2).

La modificación (`GuardarCambiosAsync`) y la baja (`DarDeBajaAsync`) siguen la misma forma: el acuse en la rama `Hecho` («Tramo … actualizado.», «Tramo … dado de baja.»), el rechazo en su lugar y `LeerAsync()` después.

Resultado esperado, de la corrida. Con una API falsa (`SALIDA.md`, paso 4), el alta escrita como `rn99990040` hace cuatro pedidos: la lista, el alta, el tramo guardado y la lista otra vez; el acuse dice el código como lo guardó el servidor:

```text
  Passed Con_201_hay_acuse_con_el_codigo_que_guardo_el_servidor_y_la_lista_se_vuelve_a_leer [347 ms]
  Standard Output Messages:
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
   el panel pidió: POST /api/tramos {"codigo":"rn99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
   el panel pidió: GET /api/tramos/441d87dc-e90e-4586-b513-3cbc34b80b6c
   el panel pidió: GET /api/tramos/pagina?page=1&size=10&orden=codigo
```

Con un 422 del destino, el mensaje queda en el modal, debajo del destino, con lo escrito (`value="20"`), y sin acuse (paso 4):

```text
   <div class="form__row"><label class="form__label" for="alta-destino">Progresiva de destino (km)</label>
                         <input class="form__input" id="alta-destino" type="number" step="0.001" aria-invalid="true" aria-describedby="alta-destino-error" value="20" blazor:onchange="67">
                         <p class="form__error" id="alta-destino-error">La progresiva de destino tiene que ser mayor que la de origen.</p></div>
```

Contra la API de verdad, por loopback (paso 8, corrida del 2026-12-10, `SALIDA.md` paso 21: 5 de 5 en la tanda):

```text
  Passed El_alta_con_una_ruta_que_no_existe_deja_el_mensaje_de_la_API_en_el_codigo [479 ms]
   …
   Mensaje al lado del código: La ruta RN1234 no existe.
  Passed El_alta_valida_da_acuse_con_el_codigo_guardado_y_el_total_sube [256 ms]
   …
   Acuse: Tramo RN99990040 guardado.; 24 tramos · página 1 de 3
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [77 ms]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
```

«24 tramos» al lado del acuse es la lista vuelta a leer: antes del alta eran 23. La pantalla del ABM no se vio en un navegador; lo que se ve aquí es lo que dibujó bUnit (ver la [apertura](#u-n4-3)).

**La falla provocada 1 de EJ-N4.20: el acuse por la intención.** Se pone el acuse antes de llamar a la API:

```diff
         var pedido = new AltaDeTramoRequest(alta.Codigo, Vacio(alta.Superficie), alta.Origen, alta.Destino);
+        acuse = "Tramo guardado.";
         var resultado = await Api.AltaAsync(pedido);
```

Con el cambio hecho, dentro del SDK (ver «Cómo se corre» en la [apertura](#u-n4-3)):

```bash
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~AbmDeTramosTests --logger console\;verbosity=detailed
```

Con el 422 del alta, el acuse verde queda en la pantalla junto al error, y la prueba que lo mira queda en rojo (paso 11, `rc=1`):

```text
  Failed Un_422_del_alta_queda_en_el_modal_al_lado_de_su_campo_y_sin_acuse [46 ms]
  Error Message:
     sin acuse
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlParagraphElement> >
Total tests: 13
Passed: 12
Failed: 1
```

Con un 201 la falla no se ve: el acuse sale igual, sólo que antes. La única prueba que la detecta es la del rechazo.

Cómo se provoca y cómo se deshace (`SALIDA.md`, paso 18): `cp` guarda el archivo antes del cambio y lo devuelve después; el `diff` sin salida y las 13 pruebas en verde lo confirman.

```bash
cp src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor /tmp/AbmDeTramos.razor.orig
sed -i '/var resultado = await Api.AltaAsync(pedido);/i\        acuse = "Tramo guardado.";' src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~AbmDeTramosTests   # rc 1: 1 de 13 en rojo
cp /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor
diff -u /tmp/AbmDeTramos.razor.orig src/EJ-N4.20.Tramos.Panel/Components/Abm/AbmDeTramos.razor   # rc 0
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --filter FullyQualifiedName~AbmDeTramosTests   # rc 0: 13 de 13
```

**EJ-N4.11 (AC, ver [T-N4.3.1](#t-n4-3-1)): el acuse desde la lista del servidor.** El formulario no da el acuse: con el 201 va a la lista con el Id nuevo, y la lista lo busca entre los bacheos que devolvió la API (completa, se escribe a mano):

```razor
@* src/EJ-N4.11.Tramos.Panel/Components/Pages/ListaDeBacheos.razor *@
@page "/bacheos"
@inject ClienteDeBacheos Api

<PageTitle>Bacheos · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Bacheos</span>
</nav>

<div class="head">
    <div>
        <h1>Bacheos <em>en la red</em></h1>
        <p>Los baches detectados en cada tramo, y si ya se repararon.</p>
    </div>
    <div class="head__actions">
        @* Ir a otra pantalla es un enlace, aunque se vea como botón. *@
        <a class="btn btn--primario" href="bacheos/nuevo">Nuevo bacheo</a>
    </div>
</div>

<div class="section-label">
    <h2>Todos los bacheos</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
    @if (bacheos is not null)
    {
        <span class="section-label__count">@bacheos.Count @(bacheos.Count == 1 ? "bacheo" : "bacheos")</span>
    }
</div>

@* La cuarta zona, el contenido: el acuse arriba y la lista debajo. *@
<div class="contenido">
    @* El acuse sale de la lista que devolvió el servidor, no de la pantalla del alta: si el bacheo no está, no hay acuse.
       La región viva está siempre, vacía hasta el acuse. *@
    <div role="status">
        @if (guardado is not null)
        {
            <p class="msg-state msg-state--ok" data-acuse>
                Bacheo guardado en el tramo @guardado.Tramo, progresiva @Formato.Km(guardado.ProgresivaKm).
            </p>
        }
    </div>

    @if (bacheos is null)
    {
        <p class="msg-state msg-state--error" role="alert">No se pudo leer la lista: el servidor no respondió. <a href="bacheos">Reintentar</a></p>
    }
    else if (bacheos.Count == 0)
    {
        <p class="msg-state">Todavía no hay bacheos cargados. Registre el primero con «Nuevo bacheo».</p>
    }
    else
    {
        <div class="table-wrap">
            <table class="dtable">
                <thead>
                    <tr><th scope="col">Tramo</th><th scope="col">Progresiva</th><th scope="col">Área</th><th scope="col">Estado</th></tr>
                </thead>
                <tbody>
                    @foreach (var bacheo in bacheos)
                    {
                        <tr>
                            <td>@bacheo.Tramo</td>
                            <td>@Formato.Km(bacheo.ProgresivaKm)</td>
                            <td>@Formato.M2(bacheo.AreaM2)</td>
                            <td>@bacheo.Estado</td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    }
</div>

@code {
    /// <summary>El Id del bacheo recién guardado, si se llegó aquí desde el alta. Se lee como texto y se convierte a mano.</summary>
    [SupplyParameterFromQuery(Name = "nuevo")]
    public string? Nuevo { get; set; }

    private IReadOnlyList<BacheoResponse>? bacheos;
    private BacheoResponse? guardado;

    protected override async Task OnParametersSetAsync()
    {
        bacheos = await Api.TodosAsync();
        guardado = Guid.TryParse(Nuevo, out var id) ? bacheos?.FirstOrDefault(b => b.Id == id) : null;
    }
}
```

Resultado esperado: `curl` a `/bacheos?nuevo=0b1c2d3e-0000-4000-8000-000000000325` trae «Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.» con la lista de dos bacheos (`EJ-N4.11/SALIDA.md`, paso 10); con un Id que no está en la lista, no hay acuse (paso 4, `ListaDeBacheosTests`). El acuse depende de la lista del servidor, no de la pantalla del alta: si alguien escribe a mano `?nuevo=` con un Id inventado, la lista no lo encuentra y no dice nada.

#### 5. Preguntas guía

- ¿En qué rama del código se escribe el acuse, y qué pasa en las otras dos?
  - *Pista:* [T-N4.3.5, parte 2](#t-n4-3-5), primer bloque; en la parte 4, `ClienteDeTramos` y el fragmento del alta del componente.
- ¿Qué lista ve la persona al lado del acuse, y de dónde salió?
  - *Pista:* el primer bloque de la [parte 2](#t-n4-3-5) y la cuenta de tramos del «Resultado esperado» contra la API de verdad (paso 8), en la parte 4.
- Te pasan un ABM cuyas pruebas pasan todas con la API respondiendo 201: ¿qué prueba falta para saber si el acuse es del resultado o de la intención?
  - *Pista:* la falla provocada 1 de EJ-N4.20, en la [parte 4](#t-n4-3-5), y la frase que la cierra.
- La persona escribió ` rn99990040 `: ¿qué código dice el acuse, y por qué?
  - *Pista:* el segundo bloque de la [parte 2](#t-n4-3-5) y el alta con la API falsa (paso 4) en la parte 4.
- ¿Cuándo no aplica? Cuando no hay servidor que confirme: una captura sin señal (E5) necesita un acuse de otra clase, «guardado en el teléfono, pendiente de enviar», que es de la guía 7. Y en una acción que no cambia nada, como filtrar, no hay nada que acusar.
  - *Pista:* la fila E5 de la [parte 3](#t-n4-3-5) y el «Qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Tramo guardado.» apenas se aprieta el botón | «Tramo RN99990040 guardado.» con el 201, con el código que guardó el servidor |
| Después del alta, la lista suma el tramo en memoria | La lista se pide otra vez a la API: «24 tramos» |
| Con un 422, el modal se cierra y el error aparece en la lista | El modal queda, con el mensaje en su campo y lo escrito intacto |
| Sin respuesta, no pasa nada | «No se pudo guardar: el servidor no respondió. Lo escrito sigue aquí; pruebe de nuevo.» |
| El acuse con `role="status"` nace dentro de un `@if`, junto con su texto | El contenedor del acuse está siempre, vacío hasta el sí, para que el lector de pantalla ya lo conozca cuando cambia: Microsoft lo pide para la región que anuncia los errores, «Keep the wrapper rendered even when there are no errors, so the live region exists before its content changes» (`MS-FV`, «Display validation messages»), y vale igual para la que anuncia el acuse (criterio de esta guía). Así lo hacen EJ-N4.20 y EJ-N4.11 (sus `SALIDA.md`, pasos 15 y 14: con el archivo de antes, las pruebas que miran la región vacía fallan); el anuncio por un lector de pantalla, SIN VERIFICAR |

**Antipatrones.** El acuse antes del `await`; el acuse armado con lo tipeado; sumar a la lista en memoria lo que se acaba de mandar; un acuse genérico («Operación exitosa») que no nombra qué se hizo; tratar «sin respuesta» como «hecho».

**Puntos clave.**
- El acuse se escribe en la rama del sí del servidor, y en ninguna otra.
- Nombra lo que guardó el servidor, no lo que se escribió.
- Después de cada acción, la lista se vuelve a leer.
- El rechazo queda donde se pidió la acción; la falta de respuesta también se dice.

#### 7. Anexo

Plantilla comentada de los acuses de un ABM:

| Acción | Respuesta que da el acuse | Texto del acuse | Si es rechazo | Si no hay respuesta | Pregunta que lo completa |
| --- | --- | --- | --- | --- | --- |
| Alta | 201 con la ubicación | «Tramo {código guardado} guardado.» | En el modal, en su campo y en su paso | En el modal, abajo | ¿De dónde sale el código del acuse? |
| Modificación | 204 | «Tramo {código} actualizado.» | En el modal, en su campo | En el modal, abajo | ¿Qué lista se vuelve a leer? |
| Baja | 204 | «Tramo {código} dado de baja.» | Arriba de la lista: «No se dio de baja: {mensaje}» | Arriba de la lista: el tramo sigue | ¿Qué nombra la guarda antes de mandar? ([T-N4.4.2](#t-n4-4-2)) |

**Lista de verificación.**
- [ ] El acuse se escribe sólo en la rama del 2xx (lectura del código).
- [ ] Una prueba con 422 espera que no haya acuse, y queda en rojo si el acuse se pone antes de llamar.
- [ ] El acuse nombra el dato que guardó el servidor.
- [ ] Después de cada acción, la prueba ve un segundo pedido de la lista.
- [ ] Sin respuesta, la pantalla lo dice y no da acuse.

**Fuentes.** `MS-FV` (la cita completa, en las fuentes de [T-N4.3.1](#t-n4-3-1)), «Display validation messages». Repositorio de guías: `01-Marco-De-Referencia/Caso-De-Estudio.md` §4; `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/SALIDA.md`, corridas del 2026-12-09.

<a id="u-n4-4"></a>
## U-N4.4 Asistentes, diálogos, estilos

Marca PPS: complementario. El Plan de Trabajo de la PPS no nombra asistentes ni diálogos en lo que se entrega con 60 h; esta unidad entra en el Bloque 1 (I6) y la biblioteca de componentes, en los opcionales (`X`), como dice el marco de referencia ([`MR` §5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué es.** Cuando el panel crece, la misma pieza aparece en muchas pantallas: el alta de un tramo y la de un bacheo se cargan en pasos, y la baja de un tramo y el descarte de una carga piden la misma pregunta antes de actuar. Si cada pantalla escribe su propio asistente y su propio diálogo, cada una termina con un aspecto y un comportamiento distintos. Esta unidad enseña a escribir esas piezas una sola vez, con las decisiones de aspecto y de uso escritas aparte (el sistema de diseño del panel, V2), con estilos que no se filtran ni repiten valores, y a compartirlas entre dos aplicaciones sin copiarlas.

**Para quién.** El practicante (perfiles A, B y C) que ya armó una página Interactive Server y va a sumar al panel cargas en pasos y confirmaciones; en el caso, el alta de un bacheo (E2) y la baja de un tramo, en el panel web Blazor Interactive Server (C2). Quien construya la consola conversacional de la guía 6 usa de aquí los diálogos y la escala de capas ([U-N12.9](../06-Capa-IA/Capa-IA.md#u-n12-9)). Las siglas del caso son las del marco: los escenarios E1 a E7 ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)) y los contextos C1 a C5 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)); C1 es el método, tradicional o SDD.

**Qué deja.** Una biblioteca de clases Razor con un diálogo de confirmación y un asistente de pasos, su hoja de tokens con tema oscuro y su catálogo de uso, que dos aplicaciones usan sin copiarla. Se comprueba con el punto 4 de la definición de terminado del Plan, «revisada (…), integrada, y el sistema levanta desde cero»: la solución de EJ-N4.13 compila, pasan sus 9 pruebas y las dos aplicaciones sirven el mismo asistente; y el lector explica cada una de sus cuatro fallas provocadas.

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): el circuito ([T-N4.1.1](#t-n4-1-1)) y los componentes Razor con parámetros y eventos ([T-N4.1.2](#t-n4-1-2)).
- C#: `async`, `await` y `Task`, en [U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0).
- CSS básico: selector, propiedad y valor. Se da por sabido: ninguna unidad del temario lo enseña.

**Ejemplo base.** EJ-N4.13 atraviesa el capítulo: cinco de sus seis temas lo usan. Se presenta aquí una vez, y cada sección muestra sólo los archivos que usa.

**EJ-N4.13 (AC, construido y corrido; `SALIDA.md` del 2026-12-09).**
- **Qué demuestra.** Dos aplicaciones Blazor Interactive Server, el panel de tramos y la captura de bacheos, usan el mismo `Dialog` y el mismo `Wizard` desde una biblioteca de clases Razor, `Componentes`, que trae también su hoja de tokens con tema oscuro y su página de catálogo. Cuatro fallas provocadas: la captura sin `@using`, la captura sin la referencia, la biblioteca con una referencia de más y el panel sin una de las dos líneas que publican las páginas de la biblioteca.
- **Precondiciones.** El SDK que fija `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías; red para el primer restore. Sin base y sin API: los datos son ILUSTRATIVOS. El panel y su contrato son una copia del esqueleto de la cadena de código (EJ-N1.11, [U-N1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)): `Tramos.Panel` referencia `Tramos.Contracts`.
- **Resultado esperado.** El de la corrida: build con 0 avisos y 0 errores; 9 pruebas en verde (4 del diálogo, 3 del asistente y 2 del criterio de admisión); las dos aplicaciones responden 200 con el mismo marcado del asistente; `/componentes` da 200 en el panel y 404 en la captura.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/` del repositorio de guías, con `README.md` y `SALIDA.md`; la revisión es la del commit que versione la carpeta, todavía pendiente.
- **Los proyectos.**

| Proyecto | Qué es | Referencia a |
| --- | --- | --- |
| `Componentes` | La biblioteca: `Dialog`, `ConfirmationRequest`, `Wizard`, `WizardStep`, la página `/componentes` y `wwwroot/componentes.css` | nada |
| `Tramos.Contracts` | El contrato de la cadena (copia de EJ-N1.11) | nada |
| `Tramos.Panel` | El panel: `/tramos/nuevo` (alta en pasos) y `/tramos` (baja confirmada) | `Contracts`, `Componentes` |
| `Tramos.Captura` | Otra aplicación: la captura de un bacheo en pasos, con «Descartar» confirmado, en tema oscuro | `Componentes` |
| `Componentes.Tests` | Las pruebas de la biblioteca, con bUnit y NUnit, sin navegador | `Componentes` |

La orden con que se corrió, desde la raíz del repositorio de guías (las demás, dentro del contenedor, en `SALIDA.md`; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Lo que no muestra: los clics (siguiente, anterior, confirmar, cancelar) corren en el circuito y los prueba bUnit; en las aplicaciones no se recorrieron con un navegador, porque la imagen del SDK no trae ninguno (`SALIDA.md`, «Lo que sirve a quien escribe»).

**Temas.** [T-N4.4.1 Asistente de pasos](#t-n4-4-1) · [T-N4.4.2 Diálogo de confirmación](#t-n4-4-2) · [T-N4.4.3 Sistema de diseño](#t-n4-4-3) · [T-N4.4.4 CSS aislado, variables, adaptable](#t-n4-4-4) · [T-N4.4.5 Biblioteca de clases Razor](#t-n4-4-5) · [T-N4.4.6 Botones y acciones: jerarquía, orden y estado en curso](#t-n4-4-6)

<a id="t-n4-4-1"></a>
### T-N4.4.1 Asistente de pasos

Marca PPS: complementario (heredada de la unidad) · Escenarios: E2, E1 · Ejemplos: EJ-N4.6 (E\*: la encuesta de Lab-E2E.WebBlazor en `1f02f40`, corrida sin copiar el 2026-12-09, con `SALIDA.md`); EJ-N4.13 (AC, el ejemplo base: el asistente de la biblioteca y sus pruebas)

#### 1. Resumen ejecutivo

**Qué se aprende.** A partir un acto largo en pasos que comparten lo cargado: un componente que muestra un paso por vez, lleva la cuenta del paso y deja los datos en un solo modelo de la página, de modo que volver un paso no borra nada.

**Qué se necesita.** [U-N4.1](#u-n4-1) y el SDK 10.0.403 (o la imagen del SDK).

Algunos actos no entran cómodos en una pantalla: el alta de un tramo pide el código, después las progresivas y después la superficie, y cada parte conviene revisarla antes de seguir. Un asistente de pasos los ordena. La sección muestra dos asistentes corridos: el de una encuesta de un laboratorio público, que además no deja saltar pasos por la dirección, y el de la biblioteca del capítulo, que usan el alta de un tramo y la captura de un bacheo. Sirve a quien arma cualquier carga en pasos del panel, y la página del bacheo (E2) es la primera que lo necesita.

#### 2. Definición

Dos términos de apoyo. Un **acto divisible** es una operación que se puede partir en partes con sentido propio, cada una revisable antes de la siguiente (el alta de un tramo: código, progresivas, superficie). Un **paso** es cada una de esas partes en pantalla.

**¿Cómo se parte una carga larga en partes que se muestran de a una, que no dejan seguir hasta completar la vigente, sin que la persona pierda lo que ya cargó al ir y volver entre ellas?**

**Respuesta: con un asistente de pasos: un componente que dibuja sólo el paso vigente, lleva su número y la navegación, y deja todo lo cargado en un único modelo de la página que comparten los pasos.**

Resuelve la carga larga sin perder datos: como los pasos no guardan nada propio, volver al paso 1 vuelve a mostrar lo que se escribió ahí. En EJ-N4.13 lo prueba `Lo_cargado_se_conserva_al_volver_un_paso`: se escribe `RN99990020` en el paso 1, se avanza, se vuelve, y el campo conserva el valor (`SALIDA.md`, paso 3). El laboratorio de Lab-E2E.WebBlazor lo reserva así: «Solo para actos divisibles» (`src/MovilidadUrbana.Web/Components/Shared/Wizard.razor:L1`, revisión `1f02f40`). **Qué no es:**
- Una página por paso sin estado común: con `/alta/1`, `/alta/2` y `/alta/3` como páginas separadas, cada una con su propio modelo, lo cargado en la primera no existe en la segunda.
- Un formulario largo partido sólo a la vista, con secciones plegables: ahí todo está en pantalla a la vez, y no hay un «paso vigente» que valide antes de seguir.
- Un formulario con pestañas: también muestra una parte por vez y guarda todo en un modelo, pero deja saltar a cualquier pestaña sin completar la vigente.

**¿Quién decide si la persona puede pasar al paso siguiente, y qué pasa si la dirección pide un paso al que todavía no llegó?**

**Respuesta: la página, no el asistente: el asistente sólo avisa que la persona pidió otro paso, y la página concede el cambio o lo niega según lo que ya validó.**

Resuelve el salto de pasos. En EJ-N4.13 el asistente llama a `OnStepChange` con el número pedido, y `AltaDeTramo` no deja avanzar del paso 1 sin código. En la encuesta del laboratorio el paso está en la dirección (`/encuesta/{Paso:int}`), pero no manda: la página lo recorta al «paso máximo alcanzado» (`src/MovilidadUrbana.Web/Components/Pages/Encuesta.razor.cs:L71-L76`, `1f02f40`). Medido en EJ-N4.6: `/encuesta/3` y `/encuesta/2`, pedidos sin pasar por el 1, responden 200 y muestran el paso 1 (`SALIDA.md` de EJ-N4.6, pasos 4 y 5). **Qué no es:** una validación de negocio. Que el código del tramo tenga 10 caracteres lo decide el dominio y lo devuelve la API ([U-N4.3](#u-n4-3)); el asistente sólo impide avanzar con el paso vigente incompleto.

**¿Qué indicador de avance conviene mostrar, y de qué depende la elección?**

**Respuesta: depende de cuántos pasos hay y de si la persona tiene que poder volver a uno anterior; el sistema de diseño del panel (V2) prevé dos.**

Criterio de esta guía, tomado del sistema de diseño del panel:
- **Una línea de pasos, no navegable,** cuando son pocos pasos y cada uno deja un dato que conviene tener a la vista: cada nodo muestra el valor ya cargado, no un rótulo fijo, y no se salta con un clic.
- **Una barra de botones,** cuando son muchos pasos y conviene volver: cada paso alcanzado es un `<button>` (enfocable y activable con el teclado), y el que todavía no se alcanzó va `disabled`, inoperable de verdad.

Los dos llevan un contador «Paso n de N» y el atributo `aria-current="step"` en el paso vigente, para quien usa un lector de pantalla. EJ-N4.13 trae la primera forma en su versión mínima: la línea muestra el rótulo de cada paso, no el valor cargado; mostrar el valor es una mejora A CONSTRUIR. **Qué no es:** una barra de progreso en porcentaje, que dice cuánto falta pero no qué se cargó ni dónde está la persona.

**¿Dónde vive lo cargado mientras la persona avanza, y qué pasa si recarga la página?**

**Respuesta: en un panel Interactive Server vive en la memoria del servidor, dentro del circuito; al recargar se abre otro circuito y lo cargado en pasos se pierde, salvo que se haya guardado del lado del servidor.**

Por eso el sistema de diseño del panel elige la forma del asistente según dónde vive el estado (criterio de esta guía): una **pantalla de origen**, que sólo elige de dónde se parte; un **editor por secciones** en una sola página; o un asistente **lineal**, sólo cuando lo cargado queda guardado del lado del servidor, porque un lineal con el estado en memoria pierde lo hecho al recargar. El alta de EJ-N4.13 es lineal y guarda en la memoria de la página: sirve para enseñar la forma, y un alta real de varios pasos tendría que guardar un borrador. Que la recarga pierda lo cargado no se capturó: pide un navegador (SIN VERIFICAR). **Qué no es:** «el estado está en la dirección». La dirección de la encuesta dice qué paso se pidió; lo cargado no viaja en ella.

```mermaid
flowchart LR
  P["Página: un modelo<br/>(_alta)"] -->|CurrentStep| W["Wizard"]
  W -->|dibuja sólo el vigente| S1["WizardStep 1"]
  W -.-> S2["WizardStep 2"]
  W -.-> S3["WizardStep 3"]
  W -->|"OnStepChange(n)"| P
  P -->|"¿concede?"| W
  S1 -->|"@bind"| P
```

El artefacto de esta sección es una página con un asistente cuyos pasos se enlazan a un solo modelo. La pregunta siguiente es qué se le pregunta a la persona antes de un acto que no se deshace: [T-N4.4.2](#t-n4-4-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El alta de un tramo en tres pasos (código, progresivas, superficie) de EJ-N4.13, con datos ILUSTRATIVOS y sin API | C4: la superficie se elige en el último paso. C2: sólo el panel web |
| E2 | La captura de un bacheo en tres pasos (tramo, ubicación, medida) con el mismo asistente: es el escenario de la unidad | C2: en la web, con el circuito; la captura sin conexión es de la guía 7 |
| E3 | Fuera del asistente: la geometría se corrige desde QGIS | No aplica: el tema no cambia por el Bloque 1 |
| E4 | El asistente viaja dentro de la solución, como referencia de proyecto: levantar desde cero no suma pasos | Con el SDK de `global.json` |
| E5 | No aplica: «un toque crea el hallazgo» es lo contrario de un acto en pasos (guía 7) | C2: captura MAUI sin conexión |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a la lista no deciden cómo se parte una carga | — |

En C1 no cambia la forma: con B, la historia dice qué se carga y el flujo de [U-N4.2](#u-n4-2) muestra los pasos; con C, criterio de esta guía, la especificación nombra los pasos, qué valida cada uno y el comportamiento al volver, y el agente no da la tarea por cumplida sin la prueba de «lo cargado se conserva».

#### 4. Ejemplos concretos

**EJ-N4.6 (E\*: Lab-E2E.WebBlazor en `1f02f40`, corrida sin copiar, con `SALIDA.md`).**
- **Qué demuestra.** Una encuesta de tres pasos con un `Wizard` y un `WizardStep` por paso; lo cargado vive en un modelo de la página, y la dirección no deja saltar pasos.
- **Precondiciones.** El clon del repositorio público en la revisión fijada y la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`. El proyecto fija sus propios paquetes y crea un archivo SQLite al arrancar; la encuesta no usa su capa de IA.
- **Resultado esperado.** El de la corrida del 2026-12-09: build 0 avisos y 0 errores; `/encuesta`, `/encuesta/3` y `/encuesta/2` responden 200 y las tres muestran el paso 1, con «Anterior» deshabilitado.
- **Dónde.** El uso, en `src/MovilidadUrbana.Web/Components/Pages/Encuesta.razor` (el `<Wizard>` en la L29) y la regla en `Encuesta.razor.cs` (L71-L76), del repositorio https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`; la salida, en `Ejemplos/01-Clean/EJ-N4.6-Asistente-Encuesta/SALIDA.md` del repositorio de guías.
- **Estilo.** El del laboratorio (clases `mq-…`), no el del panel: es ejemplo del concepto.

Cómo se corrió, desde el clon (la orden de `SALIDA.md`):

```bash
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet build
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://127.0.0.1:5090 &
curl -s http://127.0.0.1:5090/encuesta    # y /encuesta/3, /encuesta/2
```

Para verlo en el navegador del host hay que publicar el puerto (`-p 5090:5090` en `docker run`) y escuchar en todas las interfaces (`--urls http://0.0.0.0:5090`). Las órdenes, desde el clon (`SALIDA.md` de EJ-N4.6, paso 6, con una sola copia de la aplicación):

```bash
docker run --rm -it -p 5090:5090 -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor, ya compilado:
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://0.0.0.0:5090 &
```

Después, en el navegador del host, `http://localhost:5090/encuesta`. La corrida lo midió desde el host, con una segunda copia publicada en el 5091 pero escuchando sólo en `127.0.0.1` (`SALIDA.md` de EJ-N4.6, paso 6):

```text
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://localhost:5090/encuesta
HTTP 200
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://localhost:5091/encuesta
HTTP 000
```

Con `127.0.0.1`, el pedido que entra por el puerto publicado no encuentra a nadie escuchando, y la conexión se corta.

Lo que devolvió `/encuesta/3` en la corrida (`SALIDA.md` de EJ-N4.6, paso 4):

```text
$ curl -s -o /tmp/e3.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5090/encuesta/3
HTTP 200
$ grep -oE '<li class="mq-paso[^>]*>|Paso [0-9] de [0-9]|data-testid="paso-[0-9]"' /tmp/e3.html
Paso 1 de 3
<li class="mq-paso mq-paso--actual" data-paso="1" aria-current="step">
<li class="mq-paso mq-paso--pendiente" data-paso="2">
<li class="mq-paso mq-paso--pendiente" data-paso="3">
Paso 1 de 3
data-testid="paso-1"
```

«Paso 1 de 3» aparece dos veces: una en el anuncio para lectores de pantalla y otra en el contador visible. Que lo cargado se conserva al volver un paso no se ve en el HTML del servidor (pide clics en el circuito): lo prueba la prueba de punta a punta del laboratorio `PermiteVolverAtrasConservandoLoCargado` (`tests/MovilidadUrbana.E2ETests/EncuestaTests.cs:L87-L88`, `1f02f40`), que este ejemplo no corrió porque pide un navegador.

**EJ-N4.13 (AC, el ejemplo base).** Usa de él el asistente de la biblioteca y las dos páginas que lo montan. Los dos archivos del componente, que se escriben a mano:

```razor
@* src/EJ-N4.13.Componentes/Wizard.razor
   Asistente de pasos, para un acto divisible. El asistente sólo lleva la cuenta del paso y dibuja
   la navegación: lo cargado vive en la página, en un único modelo que comparten todos los pasos,
   así que volver un paso no borra nada. La página decide si concede el cambio (OnStepChange): por
   ejemplo, no deja avanzar con el paso vigente inválido. *@

<CascadingValue Value="this" IsFixed="true">
    <section class="wizard" aria-labelledby="asistente-titulo">
        <header class="wizard__cabecera">
            <h2 class="wizard__titulo" id="asistente-titulo">@Title</h2>
            <ol class="wizard__pasos">
                @for (var numero = 1; numero <= Total; numero++)
                {
                    var paso = numero;
                    <li class="wizard__paso @StepClass(paso)" aria-current="@(paso == CurrentStep ? "step" : null)">
                        <span class="wizard__marca" aria-hidden="true">@paso</span>
                        <span class="wizard__rotulo">@Labels[paso - 1]</span>
                    </li>
                }
            </ol>
            <p class="wizard__contador" role="status">Paso @CurrentStep de @Total</p>
        </header>

        <div class="wizard__cuerpo">@ChildContent</div>

        <footer class="wizard__pie">
            <button type="button" class="btn btn--secundario" data-accion="anterior"
                    disabled="@(CurrentStep == 1 || Busy)" @onclick="PreviousAsync">Anterior</button>
            @if (CurrentStep < Total)
            {
                <button type="button" class="btn btn--primario" data-accion="siguiente"
                        disabled="@Busy" @onclick="NextAsync">Siguiente</button>
            }
            else
            {
                @* En curso: el mismo botón, deshabilitado y con el rótulo del acto que corre; sin
                   spinner. La persona no puede mandarlo dos veces. *@
                <button type="button" class="btn btn--primario" data-accion="confirmar"
                        disabled="@Busy" aria-busy="@(Busy ? "true" : null)"
                        @onclick="OnConfirm">@(Busy ? BusyLabel : ConfirmLabel)</button>
            }
        </footer>
    </section>
</CascadingValue>

@code {
    /// <summary>El nombre del acto completo; lo pone la aplicación.</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = string.Empty;

    /// <summary>Un rótulo por paso, en orden. Su cantidad es el total de pasos.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<string> Labels { get; set; } = [];

    /// <summary>El paso vigente, contado desde 1.</summary>
    [Parameter, EditorRequired] public int CurrentStep { get; set; } = 1;

    /// <summary>Los pasos, cada uno con <see cref="WizardStep" />.</summary>
    [Parameter, EditorRequired] public RenderFragment? ChildContent { get; set; }

    /// <summary>Pedido de cambio de paso: la página decide si lo concede.</summary>
    [Parameter] public EventCallback<int> OnStepChange { get; set; }

    /// <summary>El acto del último paso.</summary>
    [Parameter] public EventCallback OnConfirm { get; set; }

    [Parameter] public string ConfirmLabel { get; set; } = "Confirmar";

    [Parameter] public string BusyLabel { get; set; } = "Confirmando…";

    /// <summary>El acto del último paso está corriendo.</summary>
    [Parameter] public bool Busy { get; set; }

    public int Total => Labels.Count;

    private string StepClass(int paso) =>
        paso < CurrentStep ? "wizard__paso--hecho" : paso == CurrentStep ? "is-active" : string.Empty;

    private Task PreviousAsync() => OnStepChange.InvokeAsync(CurrentStep - 1);

    private Task NextAsync() => OnStepChange.InvokeAsync(CurrentStep + 1);
}
```

```razor
@* src/EJ-N4.13.Componentes/WizardStep.razor
   Un paso del asistente: se dibuja sólo cuando es el vigente. Lo que el paso muestra se enlaza al
   modelo de la página, no a un estado propio del paso. *@

@if (Wizard.CurrentStep == Number)
{
    <div class="wizard__contenido" data-paso="@Number">@ChildContent</div>
}

@code {
    [CascadingParameter] private Wizard Wizard { get; set; } = default!;

    /// <summary>El número del paso, contado desde 1.</summary>
    [Parameter, EditorRequired] public int Number { get; set; }

    [Parameter, EditorRequired] public RenderFragment? ChildContent { get; set; }
}
```

`CascadingValue` le pasa el asistente a todos los componentes de adentro sin declararlo en cada uno, y `WizardStep` lo recibe con `[CascadingParameter]`: así cada paso sabe cuál es el vigente. `ChildContent`, de tipo `RenderFragment`, es el marcado que la página escribe entre `<Wizard>` y `</Wizard>`. `IsFixed="true"` le avisa a Blazor que el valor pasado no va a cambiar, así que no sigue sus cambios. `[EditorRequired]` marca un parámetro como obligatorio: si la página no lo pasa, el compilador avisa. Un `EventCallback` es un parámetro por el que el componente le avisa algo a la página que lo contiene: con `OnStepChange` le pide pasar a otro paso, y la página decide.

La página del alta, en el panel, que concede o niega el cambio de paso:

```razor
@* src/EJ-N4.13.Tramos.Panel/Components/Pages/AltaDeTramo.razor *@
@page "/tramos/nuevo"
@rendermode InteractiveServer
@* El alta de un tramo en tres pasos, con el asistente de la biblioteca. Lo cargado vive en un solo
   modelo de la página (_alta): volver un paso no lo borra. Datos ILUSTRATIVOS: no hay API. *@

<PageTitle>Alta de un tramo</PageTitle>

@if (_resumen is null)
{
    <Wizard Title="Alta de un tramo" Labels="Pasos" CurrentStep="_paso" OnStepChange="CambiarDePaso"
            OnConfirm="ConfirmarAsync" ConfirmLabel="Dar de alta" BusyLabel="Dando de alta…" Busy="_enCurso">
        <WizardStep Number="1">
            <label for="codigo">Código del tramo</label>
            <input id="codigo" @bind="_alta.Codigo" placeholder="RN99990020" />
            @if (_error is not null)
            {
                <p class="error" role="alert">@_error</p>
            }
        </WizardStep>
        <WizardStep Number="2">
            <label for="origen">Progresiva de origen (km)</label>
            <input id="origen" type="number" step="0.001" @bind="_alta.ProgresivaOrigenKm" />
            <label for="destino">Progresiva de destino (km)</label>
            <input id="destino" type="number" step="0.001" @bind="_alta.ProgresivaDestinoKm" />
        </WizardStep>
        <WizardStep Number="3">
            <label for="superficie">Superficie</label>
            <select id="superficie" @bind="_alta.Superficie">
                <option value="Pavimentada">Pavimentada</option>
                <option value="NoPavimentada">No pavimentada</option>
            </select>
        </WizardStep>
    </Wizard>
}
else
{
    <p role="status">@_resumen</p>
}

@code {
    private static readonly string[] Pasos = ["Código", "Progresivas", "Superficie"];

    private readonly AltaEnPasos _alta = new();
    private int _paso = 1;
    private bool _enCurso;
    private string? _error;
    private string? _resumen;

    private void CambiarDePaso(int pedido)
    {
        // Hacia atrás, siempre; hacia adelante, sólo con el paso vigente completo.
        if (pedido > _paso && _paso == 1 && string.IsNullOrWhiteSpace(_alta.Codigo))
        {
            _error = "Escribí el código del tramo para seguir.";
            return;
        }
        _error = null;
        _paso = pedido;
    }

    private async Task ConfirmarAsync()
    {
        _enCurso = true;
        await Task.Delay(500); // ILUSTRATIVO: aquí iría la llamada a la API.
        _enCurso = false;
        _resumen = $"Datos listos para enviar: {_alta.Codigo}, km {_alta.ProgresivaOrigenKm} a {_alta.ProgresivaDestinoKm}, {_alta.Superficie}. Este ejemplo no llama a la API.";
    }

    private sealed class AltaEnPasos
    {
        public string Codigo { get; set; } = string.Empty;
        public decimal ProgresivaOrigenKm { get; set; }
        public decimal ProgresivaDestinoKm { get; set; }
        public string Superficie { get; set; } = "Pavimentada";
    }
}
```

**El paso 3 ofrece el catálogo del caso.** La superficie tiene dos valores, `Pavimentada` y `NoPavimentada` ([`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md), §5.2), y el `<select>` ofrece esos dos, con el texto «No pavimentada» para el segundo, como las otras páginas del alta de la cadena; el diccionario da «Ripio» como ejemplo de valor inválido (§4.3). En un alta real las opciones salen del catálogo, no se escriben en la página. Con este cambio, el ejemplo compila sin avisos, sus 9 pruebas siguen en verde y el paso 5 da lo mismo (paso 17 de `SALIDA.md`): la página recién abierta muestra el paso 1, y las opciones del paso 3 todavía no están en el HTML.

La captura de bacheos usa el mismo asistente con otros tres pasos (Tramo, Ubicación, Medida) y concede cualquier cambio (`OnStepChange="p => _paso = p"`); su página completa está en [T-N4.4.5](#t-n4-4-5). Lo que devolvió el panel en `/tramos/nuevo` (`SALIDA.md` de EJ-N4.13, paso 5):

```text
<section class="wizard" aria-labelledby="asistente-titulo" b-67zqie3w61>
<li class="wizard__paso is-active" aria-current="step" b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
Paso 1 de 3
<button type="button" class="btn btn--secundario" data-accion="anterior" disabled b-67zqie3w61>
<button type="button" class="btn btn--primario" data-accion="siguiente" b-67zqie3w61>
```

Las tres pruebas del asistente pasaron (`SALIDA.md`, paso 3): `Lo_cargado_se_conserva_al_volver_un_paso`, `En_el_primer_paso_Anterior_esta_deshabilitado` y `En_curso_el_boton_queda_deshabilitado_sin_spinner`. Usan una página mínima de prueba, `tests/EJ-N4.13.Componentes.Tests/AltaDePrueba.razor`, y se escriben con bUnit, que es tema de la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)): no se transcriben aquí.

#### 5. Preguntas guía

- ¿Qué partes del alta de un bacheo tienen sentido propio y se pueden revisar antes de la siguiente? Si no encontrás al menos dos, ¿hace falta un asistente?
  *Pista:* los dos términos de apoyo y el primer bloque de [T-N4.4.1, parte 2](#t-n4-4-1), con su «Qué no es»; los pasos de la captura de EJ-N4.13 están en la parte 4.
- Te pasan un asistente donde cada `WizardStep` tiene su propio campo privado para lo cargado: ¿qué pasa al volver un paso, y qué cambiás?
  *Pista:* el primer bloque de [T-N4.4.1, parte 2](#t-n4-4-1) dice dónde queda lo cargado; la prueba del asistente que vuelve un paso está en la parte 4.
- ¿Quién impide en tu página avanzar con el paso vigente incompleto, y qué ve la persona cuando no puede?
  *Pista:* el segundo bloque de [T-N4.4.1, parte 2](#t-n4-4-1) y la página del alta de EJ-N4.13, en la parte 4.
- Si alguien pega en el navegador la dirección del paso 3 sin haber pasado por el 1, ¿qué tiene que mostrar tu página, y cómo lo comprobás sin navegador?
  *Pista:* el segundo bloque de [T-N4.4.1, parte 2](#t-n4-4-1); la comprobación de EJ-N4.6 con `/encuesta/3` está en la parte 4.
- ¿Cuándo no aplica? Cuando el acto entra cómodo en una pantalla (un formulario corto); cuando los datos no dependen unos de otros y conviene verlos juntos (un editor por secciones); y cuando el asistente sería lineal con lo cargado sólo en memoria y la persona puede tardar o recargar: ahí, o se guarda un borrador del lado del servidor, o se elige otra forma.
  *Pista:* el cuarto bloque de [T-N4.4.1, parte 2](#t-n4-4-1) (dónde vive lo cargado y qué pasa al recargar) y los antipatrones de la parte 6.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Tres páginas `/alta/1`, `/alta/2`, `/alta/3`, cada una con su modelo | Una página con un modelo y un `Wizard` con tres `WizardStep` enlazados a él |
| El asistente decide solo si se avanza | El asistente avisa con `OnStepChange` y la página concede o niega |
| «Paso 2» sin contador ni `aria-current` | Contador «Paso n de N» con `role="status"` y `aria-current="step"` en el vigente |
| `/alta/3` muestra el paso 3 a quien nunca pasó por el 1 | La página recorta al paso máximo alcanzado, como la encuesta de EJ-N4.6 |

**Antipatrones.** Un asistente para dos campos; guardar lo cargado dentro de cada paso; validar en el asistente reglas que son del dominio; un lineal largo con el estado en memoria y sin borrador; puntos de avance que parecen botones y no se pueden activar con el teclado. Una limitación del ejemplo, que no hay que copiar a ciegas: `Wizard` usa un `id` fijo (`asistente-titulo`), así que admite un solo asistente por página.

**Puntos clave.**
- Un asistente sirve para un acto divisible: partes con sentido propio, revisables antes de la siguiente.
- Lo cargado vive en un solo modelo de la página; los pasos sólo lo muestran.
- La página decide si se avanza; la dirección dice qué paso se pidió, no cuál se muestra.
- La forma (origen, editor por secciones, lineal) depende de dónde vive el estado.

#### 7. Anexo

Plantilla comentada de una página con asistente:

```razor
@page "/<ruta>"
@rendermode InteractiveServer

<Wizard Title="<el acto>" Labels="Pasos" CurrentStep="_paso"   @* ¿Cuántos pasos, y con qué rótulo? *@
        OnStepChange="CambiarDePaso"                           @* ¿Quién concede el cambio? *@
        OnConfirm="ConfirmarAsync" ConfirmLabel="<verbo>"      @* ¿Qué verbo dice el último botón? *@
        BusyLabel="<verbo>ndo…" Busy="_enCurso">
    <WizardStep Number="1"> @* ¿Qué campos, enlazados a _modelo? *@ </WizardStep>
    <WizardStep Number="2"> … </WizardStep>
</Wizard>

@code {
    private static readonly string[] Pasos = ["<rótulo 1>", "<rótulo 2>"];
    private readonly Modelo _modelo = new();   // ¿Un solo modelo para todos los pasos?
    private int _paso = 1;
    private bool _enCurso;

    private void CambiarDePaso(int pedido) { /* ¿Qué falta para dejar avanzar? */ }
    private async Task ConfirmarAsync() { /* ¿Dónde se guarda, y qué ve la persona después? */ }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `Labels` | ¿Qué parte del acto es cada paso, en palabras de la persona? |
| Modelo | ¿Es uno solo, y vive en la página? |
| `OnStepChange` | ¿Qué condición del paso vigente impide avanzar, y qué mensaje ve la persona? |
| `ConfirmLabel` y `BusyLabel` | ¿Qué verbo exacto, y cómo se dice mientras corre? |
| Forma | ¿Origen, editor por secciones o lineal? ¿Dónde vive el estado si la persona recarga? |

**Lista de verificación.**
- [ ] El acto es divisible: cada paso tiene sentido propio.
- [ ] Todos los pasos se enlazan a un solo modelo de la página.
- [ ] Volver un paso conserva lo cargado, y hay una prueba que lo muestra.
- [ ] La página no deja avanzar con el paso vigente incompleto ni saltar pasos por la dirección.
- [ ] El paso vigente lleva `aria-current="step"` y el contador se anuncia.
- [ ] La recarga está decidida: borrador del lado del servidor, o declarada SIN VERIFICAR.
- [ ] Las opciones de un catálogo salen del catálogo, no de la página.

**Fuentes.**
- Lab-E2E.WebBlazor (repositorio público), https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40` (consultado el 2026-12-09): `src/MovilidadUrbana.Web/Components/Shared/Wizard.razor` (L1), `Components/Pages/Encuesta.razor` (L29) y `Encuesta.razor.cs` (L71-L76).
- `Ejemplos/01-Clean/EJ-N4.6-Asistente-Encuesta/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/SALIDA.md` del repositorio de guías (corridas del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).
- `01-Marco-De-Referencia/Caso-De-Estudio.md` del repositorio de guías, §4.3 y §5.2.

<a id="t-n4-4-2"></a>
### T-N4.4.2 Diálogo de confirmación

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N4.13 (AC, el ejemplo base: `Dialog`, sus pruebas y la baja de un tramo); el diálogo de Lab-E2E.WebBlazor en `1f02f40`, citado por su revisión como contraste, sin corrida

#### 1. Resumen ejecutivo

**Qué se aprende.** A pedirle a la persona una decisión antes de un acto que no se deshace, con un diálogo que nombra lo que se pierde, dice la consecuencia y usa el verbo exacto, y que la página llama donde ocurre el acto y del que recibe la respuesta.

**Qué se necesita.** [U-N4.1](#u-n4-1), `async` y `await` ([U-N1.0](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-0)), y el SDK 10.0.403.

Dar de baja un tramo o descartar un bacheo cargado son actos que no se deshacen con un clic. Antes de hacerlos, el panel pregunta. La sección enseña un diálogo que es estado del componente, sin JavaScript, y cuánta fricción poner según el daño. Le sirve a quien arma cualquier baja del panel, y a la guía 6, cuya consola conversacional usa estos diálogos ([U-N12.9](../06-Capa-IA/Capa-IA.md#u-n12-9)).

#### 2. Definición

Tres términos de apoyo. Un **modal** es una ventana que se pone por encima de la página y no deja usar lo de abajo hasta que se cierra. Un **velo** es la capa semitransparente que tapa la página detrás del modal. `TaskCompletionSource<bool>` es una clase de .NET que da una tarea (`Task<bool>`) que alguien completa más tarde, a mano: aquí la completa el botón que toca la persona.

**¿Cómo se le pide a la persona que decida, antes de un acto que no se deshace, sabiendo exactamente qué va a perder?**

**Respuesta: con un diálogo de confirmación: un modal que nombra lo que se afecta, dice la consecuencia en una oración y ofrece dos botones, «Cancelar» primero y el verbo exacto después, y que le devuelve a la página la decisión.**

Resuelve el acto por error: la persona ve el nombre del tramo y la consecuencia antes de confirmar. En EJ-N4.13 la página escribe `await _dialogo.ConfirmAsync(…)` donde ocurre el acto y recibe `true` si la persona confirmó o `false` si canceló; las pruebas lo muestran con un clic en cada botón (`Confirmar_devuelve_true_y_cierra`, `Cancelar_devuelve_false_y_cierra`, `SALIDA.md`, paso 3). El laboratorio lo define igual: «Decisión de la persona: confirmó o canceló.» (`src/MovilidadUrbana.Web/Components/Shared/Dialog.razor.cs:L18`, `1f02f40`). **Qué no es:**
- El aviso de reconexión, que aparece cuando se corta el circuito y no pide ninguna decisión. El laboratorio lo dice en su propio aviso: «No es un modal: cortar la interacción con un velo mientras el circuito vuelve no agrega nada» (`src/MovilidadUrbana.Web/Components/Shared/ReconnectionNotice.razor:L2`, `1f02f40`).
- `confirm()` del navegador: una ventana del sistema, con el aspecto del navegador y sin la forma del panel, que el sistema de diseño del panel no usa.
- Un aviso que no pide decisión: si no hay nada que elegir, no hace falta un modal.

**¿Cuánta resistencia conviene poner antes de un acto, y de qué depende?**

**Respuesta: la proporcional al daño y a la reversibilidad: cuanto más se pierde y menos se puede deshacer, más pasos y más atención pide la guarda.**

Resuelve el «aceptar sin leer»: un mismo modal para todo enseña a confirmar por reflejo. Criterio de esta guía, tomado del sistema de diseño del panel, en seis peldaños:

| Peldaño | Guarda | En el caso (ILUSTRATIVO) |
| --- | --- | --- |
| 1 | Ninguna: el acto es reversible y barato | Cambiar el orden de la lista de tramos |
| 2 | Un aviso que no bloquea | «Hay cambios sin guardar» |
| 3 | Una confirmación en línea, dentro de lo que la persona ya está mirando | Quitar un valor cargado en un paso |
| 4 | Un modal con el nombre de lo que se afecta | Dar de baja el tramo `RN99990020` (EJ-N4.13) |
| 5 | Un modal con el alcance contado | Dar de baja un tramo que tiene bacheos, con su número a la vista: «el tramo tiene 3 bacheos» (fuera del caso, ILUSTRATIVO: el caso no fija si la baja lógica alcanza a los bacheos; la baja que construye EJ-N4.20 borra la fila, [T-N4.4.6](#t-n4-4-6)) |
| 6 | Una confirmación escalonada: la persona escribe el nombre para habilitar el botón | Una baja en masa, como todos los tramos de una ruta (fuera del caso, ILUSTRATIVO: el caso no tiene bajas en masa, y la baja de una ruta no existe en la API) |

El sexto peldaño existe en el laboratorio: su diálogo no habilita el botón hasta que lo escrito coincide con el valor esperado (`src/MovilidadUrbana.Web/Components/Shared/Dialog.razor.cs:L35-L36`, `1f02f40`). EJ-N4.13 implementa el cuarto. **Qué no es:** «confirmar todo». Una guarda en un acto reversible es ruido, y la persona aprende a saltarla.

**¿Dónde vive el diálogo y cómo lo abre la página, sin que el componente dependa de una función de JavaScript?**

**Respuesta: el diálogo es estado del componente: la página lo monta una vez, guarda su referencia con `@ref` y llama a `ConfirmAsync`; mientras hay un pedido el componente se dibuja, y al responder se borra y completa la tarea.**

Resuelve dos cosas. No hay una función global que abrir ni cerrar, y por eso el diálogo se prueba sin navegador: las cuatro pruebas de `DialogTests` corren con bUnit, que no tiene JavaScript, y pasan (`SALIDA.md`, paso 3). Y el diálogo se dibuja sólo cuando hace falta: en `/tramos` hay 0 diálogos abiertos hasta que la persona toca «Dar de baja» (`SALIDA.md`, paso 6). Un segundo pedido con el diálogo abierto se rechaza con una excepción (`Un_segundo_pedido_con_el_dialogo_abierto_se_rechaza`): el sistema de diseño del panel no apila modales, porque dos preguntas a la vez no se pueden responder. **Qué no es:** el diálogo del laboratorio, que se abre y se cierra llamando a funciones globales de JavaScript, `mqDialogo.abrir` y `mqDialogo.cerrar` (`src/MovilidadUrbana.Web/Components/Shared/Dialog.razor.cs:L42`, L48, `1f02f40`), sobre el elemento `<dialog>` del navegador. Es lo que [T-N4.6.1](#t-n4-6-1) llama función global, y lo que el panel no hace.

```mermaid
sequenceDiagram
  participant P as Página (ListaDeTramos)
  participant D as Dialog
  participant U as Persona
  P->>D: ConfirmAsync(pedido)
  D->>D: guarda el pedido y crea la tarea
  D-->>U: modal con el nombre del tramo
  U->>D: «Cancelar» o «Dar de baja»
  D->>D: borra el pedido
  D-->>P: la tarea termina: false o true
  P->>P: si es true, da de baja
```

**Lo que este diálogo todavía no hace.** No lleva el foco al modal al abrirse, no lo atrapa adentro mientras está abierto y no se cierra con la tecla Escape: no se implementó ni se midió (`SALIDA.md`, «Lo que sirve a quien escribe»). Un modal accesible lo necesita; queda A CONSTRUIR y se verifica con [T-N4.7.4](#t-n4-7-4).

El artefacto de esta sección es un diálogo que devuelve una decisión. Pregunta siguiente: ¿dónde quedan escritas las decisiones que hacen que el diálogo y el asistente se vean y se usen igual en todo el panel? ([T-N4.4.3](#t-n4-4-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La baja de un tramo, con el código en el título del diálogo (EJ-N4.13, `/tramos`; datos ILUSTRATIVOS, sin API) | C3: la baja lógica de un tramo es del Bloque 1 ([U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5)). Si alcanza a sus bacheos el caso no lo fija (SIN VERIFICAR); si los alcanzara, pediría el peldaño 5 |
| E2 | Descartar un bacheo cargado en la captura, con el mismo diálogo | C2: en la web; sin conexión, la guía 7 |
| E3 | La geometría se corrige desde QGIS: el diálogo no participa | No aplica |
| E4 | El diálogo viaja en la biblioteca y no pide nada al levantar desde cero | Con el SDK de `global.json` |
| E5 | No aplica: la captura de un toque no pregunta | C2: captura MAUI sin conexión |
| E6, E7 | No aplica: no deciden cómo se confirma un acto | — |

En C1, con B, el criterio de aceptación de la baja dice qué se nombra y qué pasa si la persona cancela; con C, criterio de esta guía, la especificación lleva el peldaño de cada acto destructivo y la prueba de «cancelar no cambia nada».

#### 4. Ejemplos concretos

**EJ-N4.13 (AC, el ejemplo base).** Usa el diálogo, su pedido y la baja de un tramo. Los archivos que se escriben a mano:

```csharp
// src/EJ-N4.13.Componentes/ConfirmationRequest.cs
namespace Componentes;

/// <summary>
/// Lo que la página le pide al diálogo. El título nombra lo que se va a perder (la aplicación pone
/// el nombre de su objeto); el aviso dice qué pasa después; el rótulo de la acción es el verbo exacto.
/// </summary>
/// <param name="Title">La pregunta, con el nombre de lo que se afecta.</param>
/// <param name="Notice">La consecuencia, en una oración.</param>
/// <param name="ActionLabel">El verbo del botón que confirma; nunca «Aceptar».</param>
/// <param name="Destructive">Si el acto no se deshace: el botón usa la variante de peligro.</param>
public sealed record ConfirmationRequest(string Title, string Notice, string ActionLabel, bool Destructive = true);
```

```razor
@* src/EJ-N4.13.Componentes/Dialog.razor
   Diálogo de confirmación. Es estado del componente, no una función global de JavaScript: la
   página lo monta una vez, guarda su referencia con @ref y llama a ConfirmAsync donde ocurre el
   acto. ConfirmAsync devuelve la decisión de la persona: true si confirmó, false si canceló. *@

@if (_request is { } request)
{
    <div class="modal-overlay is-open">
        <div class="modal" role="dialog" aria-modal="true" aria-labelledby="dialogo-titulo"
             aria-describedby="dialogo-aviso">
            <h2 class="modal__titulo" id="dialogo-titulo">@request.Title</h2>
            <p class="modal__aviso" id="dialogo-aviso">@request.Notice</p>
            <div class="modal__pie">
                @* Cancelar va primero y es la acción segura. *@
                <button type="button" class="btn btn--secundario" data-accion="cancelar"
                        @onclick="() => Close(false)">Cancelar</button>
                <button type="button" class="btn @ActionClass" data-accion="confirmar"
                        @onclick="() => Close(true)">@request.ActionLabel</button>
            </div>
        </div>
    </div>
}

@code {
    private ConfirmationRequest? _request;
    private TaskCompletionSource<bool>? _decision;

    private string ActionClass => _request?.Destructive == true ? "btn--danger" : "btn--primario";

    /// <summary>Si el diálogo está abierto.</summary>
    public bool IsOpen => _request is not null;

    /// <summary>
    /// Abre el diálogo y espera la decisión. Un segundo pedido mientras hay uno abierto se rechaza:
    /// dos preguntas a la vez no se pueden responder.
    /// </summary>
    public Task<bool> ConfirmAsync(ConfirmationRequest request)
    {
        if (_request is not null)
            throw new InvalidOperationException("Ya hay una confirmación abierta.");

        _request = request;
        _decision = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        StateHasChanged();
        return _decision.Task;
    }

    private void Close(bool confirmed)
    {
        var decision = _decision;
        _request = null;
        _decision = null;
        decision?.SetResult(confirmed);
    }
}
```

`ConfirmationRequest` es un `record` posicional: con los parámetros entre paréntesis declara, en una línea, un tipo de datos con una propiedad por parámetro, que se fija al crearlo. `StateHasChanged()` le pide a Blazor que vuelva a dibujar el componente: sin esa línea, el modal no aparecería hasta el próximo evento. `RunContinuationsAsynchronously` hace que el código que espera la decisión siga después de que el botón terminó de cerrar el diálogo, y no en medio. Su estilo aislado, `Dialog.razor.css`, está en [T-N4.4.4](#t-n4-4-4).

La página que lo usa:

```razor
@* src/EJ-N4.13.Tramos.Panel/Components/Pages/ListaDeTramos.razor *@
@page "/tramos"
@rendermode InteractiveServer
@* La lista de tramos y la baja de uno, confirmada con el diálogo de la biblioteca. El diálogo se monta una vez y la
   página lo llama donde ocurre el acto. Datos ILUSTRATIVOS en memoria: no hay API. *@

<PageTitle>Tramos</PageTitle>

<h1>Tramos</h1>

<ul>
    @foreach (var codigo in _tramos)
    {
        <li>
            @codigo
            <button type="button" class="btn btn--danger" @onclick="() => DarDeBajaAsync(codigo)">Dar de baja</button>
        </li>
    }
</ul>

@if (_ultimo is not null)
{
    <p role="status">@_ultimo</p>
}

<Dialog @ref="_dialogo" />

@code {
    private readonly List<string> _tramos = ["RN99990020", "RN99990030"];
    private Dialog _dialogo = default!;
    private string? _ultimo;

    private async Task DarDeBajaAsync(string codigo)
    {
        var confirmo = await _dialogo.ConfirmAsync(new ConfirmationRequest(
            Title: $"¿Dar de baja el tramo {codigo}?",
            Notice: "El tramo deja de aparecer en el listado y en el mapa.",
            ActionLabel: "Dar de baja"));

        if (!confirmo)
        {
            _ultimo = $"Cancelado: {codigo} sigue en el listado.";
            return;
        }

        _tramos.Remove(codigo);
        _ultimo = $"{codigo} salió del listado de este ejemplo (sin API).";
    }
}
```

Los dos códigos son los tramos del conjunto de ejemplo del caso (`Caso-De-Estudio.md`, §3.1), ILUSTRATIVOS. Lo que devolvió `/tramos` (`SALIDA.md`, paso 6):

```text
$ curl -s -o /tmp/t.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/tramos
HTTP 200
$ grep -oE '<li>[^<]*RN[0-9]+|role="dialog"' /tmp/t.html; echo "diálogos abiertos: $(grep -c 'role="dialog"' /tmp/t.html)"
<li>RN99990020
<li>RN99990030
diálogos abiertos: 0
```

Las cuatro pruebas de `DialogTests` (`SALIDA.md`, paso 3) cubren lo que el HTML del servidor no muestra: que no dibuja nada hasta el pedido, que confirmar devuelve `true` y cierra, que cancelar devuelve `false` y cierra, y que un segundo pedido se rechaza. Se escriben con bUnit ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)).

**El diálogo del laboratorio, como contraste** (Lab-E2E.WebBlazor, `1f02f40`, sin corrida): `src/MovilidadUrbana.Web/Components/Shared/Dialog.razor` y `Dialog.razor.cs`. Lo monta una sola vez un anfitrión del layout (`<DialogHost />`, `Components/Layout/MainLayout.razor:L15`) y lo gobierna un servicio de diálogos (`AddScoped<IDialogService, DialogService>`, `Program.cs:L41`); la página de localidades lo llama con `Dialogs.ConfirmAsync(…)` (`Components/Pages/Localidades.razor.cs:L263`). Trae la confirmación escrita (peldaño 6), y se abre con funciones globales de JavaScript (L42, L48).

#### 5. Preguntas guía

- ¿Qué acto sobre un tramo no se deshace y pide confirmación, y en qué peldaño va? ¿Y la baja de un tramo que tiene bacheos?
  *Pista:* la tabla de peldaños del segundo bloque de [T-N4.4.2, parte 2](#t-n4-4-2); la baja que el servidor rechaza, en [T-N4.4.6, parte 4](#t-n4-4-6) (EJ-N4.20).
- ¿Qué queda igual si la persona cancela? Escribí la prueba que lo muestra.
  *Pista:* el primer bloque de [T-N4.4.2, parte 2](#t-n4-4-2) y el párrafo de `DialogTests` en la parte 4, que dice qué cubre cada prueba. El código no está en la guía: está en `tests/EJ-N4.13.Componentes.Tests/` del ejemplo, y bUnit se enseña en la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)).
- Te pasan un diálogo que dice «¿Está seguro?» con «Aceptar» y «Cancelar»: ¿qué tres cosas le faltan?
  *Pista:* la respuesta del primer bloque de [T-N4.4.2, parte 2](#t-n4-4-2) y el par malo y bueno de la parte 6.
- ¿Por qué el diálogo de EJ-N4.13 se puede probar sin navegador y el del laboratorio no?
  *Pista:* el tercer bloque de [T-N4.4.2, parte 2](#t-n4-4-2) y el diálogo del laboratorio, como contraste, al final de la parte 4.
- ¿Cuándo no aplica? Cuando el acto se deshace en un clic (peldaño 1: sin guarda); cuando no hay decisión que tomar (un aviso, o el aviso de reconexión); y cuando ya hay un diálogo abierto: no se apila otro, se transforma el que está (criterio de esta guía: EJ-N4.13 no lo implementa, rechaza el segundo pedido).
  *Pista:* el peldaño 1 de la tabla y el «Qué no es» del primer bloque de [T-N4.4.2, parte 2](#t-n4-4-2); el segundo pedido, en las pruebas de la parte 4.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «¿Está seguro?» · «Aceptar» | «¿Dar de baja el tramo RN99990020?» · «El tramo deja de aparecer en el listado y en el mapa.» · «Dar de baja» |
| `confirm("¿Borrar?")` del navegador | `Dialog` del sistema de diseño, con el nombre y la consecuencia |
| El mismo modal para todo | La guarda según el peldaño: ninguna para lo reversible, el nombre escrito para lo que borra mucho |
| El diálogo se abre con una función global de JavaScript | El diálogo es estado del componente; la página llama a `ConfirmAsync` |
| La acción de peligro va primero | «Cancelar» primero; el verbo, con la variante de peligro, después |

**Antipatrones.** Dos modales apilados; un diálogo por página, cada uno escrito de nuevo; el botón que confirma rotulado «Aceptar» o «Sí»; una guarda en lo reversible; un modal sin foco ni Escape presentado como accesible. Una limitación del ejemplo: los `id` del título y del aviso son fijos (`dialogo-titulo`, `dialogo-aviso`), así que admite un diálogo por página, que es lo que pide «no apilar».

**Puntos clave.**
- El diálogo nombra lo que se pierde, dice la consecuencia y usa el verbo exacto; «Cancelar» va primero.
- La fricción es proporcional al daño y a la reversibilidad.
- Es estado del componente: la página llama a `ConfirmAsync` y recibe la decisión; no hay funciones globales.
- No se apilan modales.
- Foco y Escape: A CONSTRUIR en este ejemplo.

#### 7. Anexo

El artefacto es el pedido de confirmación (`ConfirmationRequest`), que no tiene archivo de plantilla: se comenta aquí.

| Campo | Pregunta que lo completa |
| --- | --- |
| `Title` | ¿Qué se pierde, con su nombre propio? |
| `Notice` | ¿Qué pasa después, en una oración? ¿Se puede deshacer? |
| `ActionLabel` | ¿Cuál es el verbo exacto del acto? (nunca «Aceptar») |
| `Destructive` | ¿El acto no se deshace? Entonces el botón va con la variante de peligro |
| Peldaño | ¿Cuánto daño hace y cuán reversible es? (1 a 6) |

**Lista de verificación.**
- [ ] El título nombra lo que se afecta; el aviso dice la consecuencia; el botón dice el verbo.
- [ ] «Cancelar» va primero, y cancelar no cambia nada (hay una prueba).
- [ ] El peldaño está elegido por daño y reversibilidad, no por costumbre.
- [ ] El diálogo no usa funciones globales de JavaScript y se prueba sin navegador.
- [ ] Un segundo pedido con el diálogo abierto no apila otro modal.
- [ ] El foco entra al modal, queda adentro y vuelve al cerrar; Escape cancela: capturado, o declarado SIN VERIFICAR.

**Fuentes.**
- Lab-E2E.WebBlazor, revisión `1f02f40` (cita completa en [T-N4.4.1](#t-n4-4-1)): `src/MovilidadUrbana.Web/Components/Shared/Dialog.razor.cs` (L18, L35-L36, L42, L48), `Dialog.razor`, `ReconnectionNotice.razor` (L2) y `Components/Pages/Localidades.razor.cs` (L263).
- `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).

<a id="t-n4-4-3"></a>
### T-N4.4.3 Sistema de diseño

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N4.7 (E\*: `Tokens.css` de Lab-E2E.WebBlazor en `1f02f40`, corrido sin copiar el 2026-12-09, con `SALIDA.md`); EJ-N4.13 (AC, el ejemplo base: el catálogo `/componentes` y la hoja de la biblioteca); EJ-N4.19 (AC, guía 1: la hoja del cascarón, ver [U-N4.9](#u-n4-9))

#### 1. Resumen ejecutivo

**Qué se aprende.** A distinguir el sistema de diseño (las decisiones de aspecto y de uso) de la biblioteca de componentes que las implementa, y a dejar esas decisiones escritas, aparte del código: qué valores hay, qué componente se usa cuándo y qué no se escribe en una pantalla.

**Qué se necesita.** [U-N4.1](#u-n4-1); CSS básico (se da por sabido).

Veinte componentes que funcionan no alcanzan si nadie dice cuál usar cuándo: la interfaz diverge igual. El panel usa el sistema de diseño del panel (V2), que la guía describe con ejemplos propios. La sección muestra dónde vive cada decisión (la hoja de tokens, el catálogo de uso, el host y la página) y por qué una segunda hoja de estilos es deuda. Le sirve a quien agrega una pantalla y a quien revisa una ajena.

#### 2. Definición

Un término de apoyo. Un **token** es un valor visual con nombre (un color, un espaciado, un radio) que se define una vez y se usa por su nombre: `var(--ink)` en vez de `#0d2622`.

**¿Dónde quedan escritas las decisiones de aspecto y de uso de cada componente, aparte de su código?**

**Respuesta: en el sistema de diseño: el cuerpo de decisiones (paleta con su contraste, espaciado, tipografía, estados y criterio de uso de cada componente) que la biblioteca de componentes materializa.**

Resuelve la divergencia: con las decisiones escritas, dos pantallas usan el mismo componente por la misma razón. La guía de UX de Lab-Documentos lo dice así: «La biblioteca es la implementación —los componentes Razor, los controles MAUI, el paquete de estilos—; el sistema de diseño es el cuerpo de decisiones que la biblioteca materializa: escala tipográfica, paleta con sus ratios de contraste, unidad de espaciado, criterios de uso de cada componente, comportamiento de estados» (guía de UX de Lab-Documentos, en adelante `DOC-UX`, `19fa5b9`). En EJ-N4.13 las decisiones viven en dos lugares: los valores, en `componentes.css` ([T-N4.4.4](#t-n4-4-4)), y el criterio de uso, en la página `/componentes`, que el panel sirve con 200 (`SALIDA.md`, paso 8). **Qué no es:**
- La biblioteca de componentes: «Se puede tener biblioteca sin sistema, y es la situación habitual» (`DOC-UX`).
- Un catálogo con el aspecto de cada componente «y sin una línea sobre cuándo usar cada uno. La interfaz diverge igual, ahora con componentes consistentes mal aplicados» (`DOC-UX`). Por eso el catálogo de EJ-N4.13 tiene las columnas «Cuándo usarlo» y «Cuándo no».

**¿Qué capas tiene un sistema de diseño en una aplicación, y cuál puede tocar quien arma una pantalla nueva?**

**Respuesta: cuatro: el paquete (tokens, clases y comportamiento), la hoja de la aplicación, el host (el `App.razor`, que fija el orden de carga) y la página; una pantalla nueva sólo compone clases que ya existen y no escribe CSS.**

Resuelve la erosión: si cada pantalla escribe sus colores, el tema oscuro y el cambio de marca dejan de funcionar. Criterio de esta guía, tomado del sistema de diseño del panel:
- **El paquete** no se toca desde una aplicación.
- **El host** se toca al crear la aplicación (qué hoja va primero) y después casi nunca.
- **La página** sólo compone clases; un `style=` en línea queda para un valor puntual (un ancho de columna), nunca para color, borde ni sombra.
- **La segunda hoja es deuda, no un punto de extensión:** una hoja propia de la aplicación que repite y cambia la del paquete termina siendo otra versión que diverge. Un proyecto nuevo no la crea.

**Qué no es:** un *framework* de CSS (Bootstrap, por ejemplo), que trae clases genéricas pero no las decisiones del producto. Los ejemplos de esta guía no lo usan.

**La regla vale también para los ejemplos de esta guía.** EJ-N4.13 y EJ-N4.19 se construyeron en paralelo y cada uno trae su hoja: `componentes.css` de la biblioteca y `tokens.css` del cascarón. Los dos definen los mismos nombres con valores distintos: `--danger` es `#a3262f` en una y `#d63a4a` en la otra, y `--radius`, `13px` y `20px`. Es exactamente la segunda hoja: la unificación queda A CONSTRUIR, con una corrida de los dos ejemplos.

**¿Cómo se replica un sistema de diseño que se admira sin copiar también sus errores?**

**Respuesta: se replica su forma (tokens, convención de nombres, cascarón, diálogos, recorridos) y se miden sus valores antes de adoptarlos; lo que el sistema hace hoy no es un requisito.**

Resuelve la herencia de defectos. EJ-N4.7 lo muestra en un sistema público: `Tokens.css` del laboratorio cumple su regla («ningún `.razor`, `.razor.css` ni `.cs` escribe un color, una tipografía o un espaciado», `src/MovilidadUrbana.Web/wwwroot/css/Tokens.css:L4-L5`, `1f02f40`), y aun así uno de sus tokens de texto no llega al contraste mínimo ([T-N4.4.4](#t-n4-4-4)). **Qué no es:** «el mismo estilo», copiado tal cual. El sistema de diseño del panel (V2) se replica en las guías con una hoja mínima propia y valores neutros de ejemplo, no medidos como marca.

El artefacto de esta sección es la decisión escrita: el catálogo con su criterio de uso y una sola hoja de tokens. La pregunta siguiente es cómo se escribe el estilo de cada componente sin que se filtre ni repita valores ([T-N4.4.4](#t-n4-4-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Las pantallas del tramo (lista, alta) componen clases del sistema y no escriben CSS | C2: el panel web |
| E2 | La captura del bacheo usa los mismos componentes y el mismo catálogo | C2: en la web; la app de la guía 7 usa V2 donde aplique |
| E3 | No aplica: QGIS no usa el sistema de diseño del panel | — |
| E4 | La hoja y el catálogo viajan con el repositorio; sin CDN de terceros | Con el SDK de `global.json` |
| E5 | No aplica en esta guía (guía 7) | C2: captura MAUI |
| E6, E7 | No aplica: no deciden el aspecto | — |

En C1 la diferencia es de entrada: con B, el criterio de aceptación de una pantalla nombra los componentes del catálogo que usa; con C, criterio de esta guía, el catálogo y la hoja de tokens entran a la especificación, y el agente no escribe un color.

#### 4. Ejemplos concretos

**EJ-N4.7 (E\*: Lab-E2E.WebBlazor en `1f02f40`, corrido sin copiar, con `SALIDA.md`).**
- **Qué demuestra.** Un sistema de diseño con una sola hoja de tokens, enlazada antes que la de componentes, cuya regla «ningún color fuera de los tokens» se puede verificar con una búsqueda; y que tokens no es lo mismo que accesible.
- **Precondiciones.** El clon del repositorio público en la revisión fijada y la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; la aplicación se compila y arranca como en EJ-N4.6 ([T-N4.4.1](#t-n4-4-1)). El programa `contraste.cs`, de la carpeta del ejemplo.
- **Resultado esperado.** El de la corrida del 2026-12-09: `/encuesta` enlaza primero `css/Tokens.…css` y después `css/Componentes.…css`; 61 tokens definidos; ningún token usado sin definir; ningún color literal fuera de `Tokens.css`; `--color-text-tertiary` da 3,48:1.
- **Dónde.** `src/MovilidadUrbana.Web/wwwroot/css/Tokens.css` y `Componentes.css` de Lab-E2E.WebBlazor (cita completa en [T-N4.4.1](#t-n4-4-1)), revisión `1f02f402054f8b256489e875e10879852dcfc16d`; la salida y `contraste.cs`, en `Ejemplos/01-Clean/EJ-N4.7-Tokens-CSS/` del repositorio de guías.
- **Estilo.** El del laboratorio (`--color-…`, `--space-…`), no el del panel: es ejemplo del concepto.

Lo que midió la corrida (`SALIDA.md` de EJ-N4.7, pasos 6 a 9):

```text
$ grep -oE '<link rel="stylesheet" href="[^"]*css/[^"]*"' /tmp/e1.html
<link rel="stylesheet" href="css/Tokens.6kljhbj10y.css"
<link rel="stylesheet" href="css/Componentes.d4s9dw80fq.css"
$ grep -cE '^\s*--[a-z0-9-]+:' wwwroot/css/Tokens.css
61
$ comm -13 /tmp/definidos /tmp/usados
[rc=0]
$ grep -rnE '#[0-9A-Fa-f]{6}\b|#[0-9A-Fa-f]{3}\b|rgba?\(' --include=*.css --include=*.razor --include=*.cs --exclude-dir=bin --exclude-dir=obj . | grep -v '^./wwwroot/css/Tokens.css:'
[rc=1]
```

`comm` no imprime nada: ningún token usado falta en `Tokens.css`. El último `grep` no encuentra nada y por eso sale con 1: no hay colores literales fuera de la hoja de tokens. El patrón no ve un color con nombre (`red`), `hsl(…)` ni un valor armado en C#.

**EJ-N4.13 (AC, el ejemplo base).** Usa el catálogo de la biblioteca, que se escribe a mano:

```razor
@* src/EJ-N4.13.Componentes/Pages/Catalogo.razor *@
@page "/componentes"
@* El catálogo de la biblioteca: qué componente hay y cuándo se usa cada uno. Es una página de la
   biblioteca, así que la aplicación que la quiera mostrar tiene que sumar este ensamblado a su
   enrutador y a sus endpoints (AdditionalAssemblies). *@

<PageTitle>Componentes compartidos</PageTitle>

<h1>Componentes compartidos</h1>

<table class="catalogo">
    <thead>
        <tr><th>Componente</th><th>Cuándo usarlo</th><th>Cuándo no</th></tr>
    </thead>
    <tbody>
        <tr>
            <td><code>Dialog</code> con <code>ConfirmAsync</code></td>
            <td>Antes de un acto que no se deshace: el título nombra lo que se pierde y el botón dice el verbo.</td>
            <td>Para un acto que se deshace en un clic, ni para avisar algo que no pide decisión.</td>
        </tr>
        <tr>
            <td><code>Wizard</code> y <code>WizardStep</code></td>
            <td>Para un acto divisible, cuando cada paso necesita lo cargado en los anteriores.</td>
            <td>Para un formulario corto que entra en una pantalla.</td>
        </tr>
    </tbody>
</table>
```

En el panel, `/componentes` respondió 200 con `<h1>Componentes compartidos</h1>` (`SALIDA.md`, paso 8). Cómo llega a la aplicación una página de la biblioteca es de [T-N4.4.5](#t-n4-4-5). La hoja `componentes.css`, completa, está en [T-N4.4.4](#t-n4-4-4).

**EJ-N4.19 (AC, ver [U-N4.9](#u-n4-9)).** De él, esta sección usa sólo su hoja de tokens (`src/EJ-N4.19.Tramos.Panel/wwwroot/css/tokens.css`), para la comparación de la «segunda hoja» de la parte 2.

#### 5. Preguntas guía

- ¿Qué decisión del sistema de diseño materializa el diálogo de confirmación? ¿Y el asistente?
  *Pista:* el catálogo de EJ-N4.13 en [T-N4.4.3, parte 4](#t-n4-4-3); las decisiones del sistema de diseño del panel están en la parte 2 de [T-N4.4.1](#t-n4-4-1) (el indicador de avance) y de [T-N4.4.2](#t-n4-4-2) (los peldaños).
- ¿Dice tu catálogo cuándo usar cada componente, y cuándo no?
  *Pista:* el «Qué no es» del primer bloque de [T-N4.4.3, parte 2](#t-n4-4-3) y las columnas del catálogo de EJ-N4.13 en la parte 4.
- ¿Qué token cambia si cambia el color de marca, y cuántos archivos tenés que tocar?
  *Pista:* el bloque de los tokens en [T-N4.4.4, parte 2](#t-n4-4-4) y el párrafo «La regla vale también para los ejemplos de esta guía» de [T-N4.4.3, parte 2](#t-n4-4-3).
- Te pasan una pantalla nueva con su propio `<style>` y tres colores: ¿qué le pedís, y cómo lo verificás sin abrir el navegador?
  *Pista:* las cuatro capas del segundo bloque de [T-N4.4.3, parte 2](#t-n4-4-3); la verificación sin navegador, en EJ-N4.7 (parte 4), y su límite, en los antipatrones de la parte 6.
- ¿Cuándo no aplica? En un prototipo de una sola pantalla que se va a tirar; ahí el costo de escribir decisiones no se recupera. En el panel aplica siempre: hay más de una pantalla y más de una aplicación.
  *Pista:* qué resuelve el sistema de diseño, en el primer bloque de [T-N4.4.3, parte 2](#t-n4-4-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Un catálogo con el aspecto de cada componente y nada más | Un catálogo con «Cuándo usarlo» y «Cuándo no» por componente |
| Cada aplicación con su hoja que repite y cambia la del paquete | Una sola hoja de tokens; la marca cambia valores en un lugar |
| «El mismo estilo que el sistema X», copiado tal cual | La forma replicada y los valores medidos antes de adoptarlos |
| La regla «sin colores fuera de los tokens» escrita y nunca verificada | La regla con su búsqueda: 0 colores literales fuera de la hoja |

**Antipatrones.** Biblioteca sin sistema; catálogo sin criterio de uso; la segunda hoja de la aplicación; pantallas que escriben CSS; un criterio que sólo cuenta `<style` (lo pasa una página con `style="color:#c00"`).

**Puntos clave.**
- El sistema de diseño son decisiones; la biblioteca, su implementación.
- El catálogo dice cuándo usar cada componente, y cuándo no.
- Una pantalla nueva compone clases; no escribe CSS.
- La segunda hoja es deuda, también en los ejemplos de esta guía.

#### 7. Anexo

El artefacto es la ficha de un componente en el catálogo, que no tiene archivo de plantilla: se comenta aquí.

| Campo | Pregunta que lo completa |
| --- | --- |
| Componente | ¿Cómo se llama en el código, y qué parámetros obligatorios tiene? |
| Cuándo usarlo | ¿Qué situación del usuario lo pide? |
| Cuándo no | ¿Qué situación parecida no lo pide, y qué se usa en cambio? |
| Tokens que usa | ¿Qué valores toma de la hoja, y ninguno suelto? |
| Estados | ¿Qué estados tiene (`is-active`, en curso, deshabilitado), y cómo se ven? |

**Lista de verificación.**
- [ ] Cada componente de la biblioteca tiene su fila en el catálogo, con «Cuándo usarlo» y «Cuándo no».
- [ ] Hay una sola hoja de tokens por producto; ninguna aplicación tiene una segunda.
- [ ] Una búsqueda da 0 colores literales fuera de la hoja de tokens.
- [ ] Los valores de un sistema ajeno se midieron antes de adoptarlos.

**Fuentes.**
- Lab-Documentos (repositorio público; `DOC-UX`), https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9` (consultado el 2026-12-09): `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md` (L65, L413).
- Lab-E2E.WebBlazor, revisión `1f02f40` (cita completa en [T-N4.4.1](#t-n4-4-1)): `src/MovilidadUrbana.Web/wwwroot/css/Tokens.css` (L4-L5) y `Componentes.css`.
- `Ejemplos/01-Clean/EJ-N4.7-Tokens-CSS/SALIDA.md`, `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/` del repositorio de guías (corridas del 2026-12-09).

<a id="t-n4-4-4"></a>
### T-N4.4.4 CSS aislado, variables, adaptable

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N4.13 (AC, el ejemplo base: `componentes.css`, los `.razor.css` y el contraste de sus tokens); EJ-N4.7 (E\*, ver [T-N4.4.3](#t-n4-4-3): `contraste.cs` y el contraste de un token del laboratorio)

#### 1. Resumen ejecutivo

**Qué se aprende.** A darle estilo a un componente con un archivo que sólo lo alcanza a él, con valores que salen de tokens, con un tema oscuro que redefine tokens sin tocar componentes, con una escala de capas también como tokens, y a medir que ningún token de texto quede bajo el contraste mínimo.

**Qué se necesita.** [T-N4.4.3](#t-n4-4-3); CSS básico (se da por sabido); el SDK 10.0.403.

Un `.modal` de la biblioteca no tiene que pisar un `.modal` de la aplicación, el tema oscuro no tiene que reescribir cada componente y el texto tiene que leerse. Blazor aísla el estilo de cada componente en la compilación; las variables de CSS ponen los valores en un solo lugar; y una medida simple dice qué token no sirve como texto. Le sirve a quien escribe un componente y a quien revisa una hoja.

#### 2. Definición

Cuatro términos de apoyo. Una **variable de CSS** (o propiedad personalizada) se declara con dos guiones (`--ink: #0d2622;`) y se usa con `var(--ink)`; es la forma que toman los tokens. **BEM** (bloque, elemento, modificador) es una convención de nombres de clases: `.wizard` es el bloque, `.wizard__paso` un elemento suyo y `.btn--primario` una variante; los estados transitorios van aparte, con `is-` (`is-active`, `is-open`). Un **punto de quiebre** es el ancho de pantalla en el que cambia la disposición. La **relación de contraste** mide cuánto se distingue un color de texto de su fondo, de 1:1 (iguales) a 21:1 (negro sobre blanco).

**¿Cómo se le da estilo a un componente sin que esas reglas alcancen a otro elemento con la misma clase en otra parte de la aplicación?**

**Respuesta: con CSS aislado: un archivo `Componente.razor.css` junto al componente, cuyas reglas Blazor reescribe al compilar con un atributo propio del componente, `b-` más diez caracteres.**

Resuelve el choque de nombres entre componentes y aplicaciones. Microsoft lo dice así: «The styles defined in `Example.razor.css` are only applied to the rendered output of the `Example` component» (`MS-CSS`). Medido en EJ-N4.13: el asistente sale con el atributo `b-67zqie3w61` en las dos aplicaciones, y la hoja empaquetada trae `.wizard[b-67zqie3w61]` y `.modal-overlay[b-fho31t0ati]` (`SALIDA.md`, pasos 5 y 7). De qué depende ese atributo, y si cambia cuando cambia el archivo, no se midió (SIN VERIFICAR). **Qué no es:**
- Una hoja global con nombres «cuidadosos»: el aislamiento no depende de que nadie repita un nombre.
- Un estilo para los componentes hijos: «Scoped CSS only applies to ***HTML elements*** and not to Razor components» (`MS-CSS`); para alcanzar lo de adentro de un hijo existe `::deep`, que este ejemplo no usa.

**¿Cómo se escribe un valor visual una sola vez, de modo que cambiar la marca o pasar al tema oscuro no obligue a tocar cada componente?**

**Respuesta: con tokens: variables de CSS declaradas en `:root` en una sola hoja; los componentes sólo piden `var(--…)`, y el tema oscuro redefine los tokens bajo `html[data-theme="dark"]`.**

Resuelve la repetición y el tema. En EJ-N4.13 la captura pone `data-theme="dark"` en `<html>` y usa los mismos componentes sin tocarlos (`SALIDA.md`, paso 5). La búsqueda de colores literales en los `.razor`, `.razor.css` y `.cs` de la biblioteca da 0 (`SALIDA.md`, paso 9). En el sistema de diseño del panel la ausencia del atributo es el tema claro, y el tema oscuro redefine texto, superficie y tintes, no la marca ni los estados (criterio de esta guía; [T-N4.9.1](#t-n4-9-1) pone el atributo desde la barra superior). **Qué no es:** valores sueltos en cada componente, ni un `<style>` en la página. Un criterio que sólo contara `<style` no lo vería: un `style="color:#c00"` lo pasaría, y la búsqueda de literales lo atrapa (EJ-N4.7, [T-N4.4.3](#t-n4-4-3)).

**¿Cómo se sabe si un token de color sirve para escribir texto encima de un fondo?**

**Respuesta: midiendo la relación de contraste del par; para texto normal, el piso es 4,5:1.**

Resuelve el texto que no se lee. WCAG 2.2, criterio 1.4.3 (nivel AA): «The visual presentation of text and images of text has a contrast ratio of at least 4.5:1», con una excepción: «Large-scale text and images of large-scale text have a contrast ratio of at least 3:1», donde grande es «at least 18 point or 14 point bold» (`WCAG22`). Medido con `contraste.cs` en EJ-N4.7: en el laboratorio, `--color-text-tertiary` (`#8A8A82`) da 3,48:1 sobre blanco y 3,08:1 sobre su fondo secundario, y en `Componentes.css` se usa en 5 reglas como color de texto y en 1 como relleno de una serie de gráfico, `.mq-serie-6` (`SALIDA.md` de EJ-N4.7, pasos 10 y 11). Para ese relleno no rige el 1.4.3 sino el 1.4.11, el de lo que no es texto: «at least 3:1 against adjacent color(s)» (`WCAG22`). En EJ-N4.13 los 7 pares medidos pasan en los dos temas; el menor, 6,61:1, el de `--ink-soft` sobre `--primario-tint` en el tema oscuro (`SALIDA.md`, pasos 9 y 20: «--ink-soft #B5C4BF sobre --primario-tint #1F3A48: 6.61:1, pasa 4,5:1»). Qué texto pinta cada regla del laboratorio, y de qué tamaño, no se midió. **Qué no es:** «está en los tokens, entonces está bien». Tener tokens ordena los valores; no los vuelve legibles.

**¿Cómo se decide qué queda arriba cuando dos piezas se superponen (la barra, un menú, la consola, un modal)?**

**Respuesta: con una escala de capas como tokens: un token por capa, de abajo hacia arriba, que cada componente usa en su `z-index`.**

Resuelve el modal que queda debajo de un menú. El sistema de diseño del panel usa una escala de hecho (barra superior 50, paneles de menú 200, velo del modal 900), y la guía la vuelve tokens, con un lugar para la consola conversacional de la guía 6 entre la barra y los menús ([T-N12.9.3](../06-Capa-IA/Capa-IA.md#t-n12-9-3)). En EJ-N4.13: `--capa-barra: 50`, `--capa-consola: 100`, `--capa-menu: 200` y `--capa-modal: 900`; el 100 es ILUSTRATIVO, y el modal es el único componente del ejemplo que la usa, así que el orden de las capas no se vio en pantalla (SIN VERIFICAR). EJ-N4.19 escribe todavía sus capas como números sueltos en `panel.css`: `50` la barra superior, `200` los dos menús desplegables, `1000` la franja de error de Blazor (`#blazor-error-ui`), y, por debajo de 992 px, `1041` el cajón del menú lateral y `1040` su velo (líneas 35, 73, 95, 217, 233 y 240). Las tres últimas quedan por encima de `--capa-modal: 900`: si las dos hojas se juntaran como están, el cajón abierto taparía el diálogo de la biblioteca. Es el caso vivo del «modal que queda debajo», no visto en pantalla (SIN VERIFICAR), y otra parte de la unificación de [T-N4.4.3](#t-n4-4-3), A CONSTRUIR. **Qué no es:** un `z-index: 9999` puesto a ojo en el componente que «no se veía».

**Adaptable.** Un componente se adapta al ancho con `@media`. En EJ-N4.13, por debajo de 560 px el asistente esconde los rótulos y deja el contador; no se midió en un navegador (SIN VERIFICAR). El laboratorio usa el mismo recurso a 768 px (`src/MovilidadUrbana.Web/wwwroot/css/Componentes.css:L973`, `1f02f40`), y el menú del panel cambia a 992 px ([T-N4.9.2](#t-n4-9-2)).

El artefacto de esta sección es una hoja de tokens con su tema y su escala de capas, y componentes que sólo la usan. La pregunta siguiente es cómo se comparten esos componentes, con su estilo, entre dos aplicaciones ([T-N4.4.5](#t-n4-4-5)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El panel de tramos con la hoja de la biblioteca, en tema claro | C2: el panel web |
| E2 | La captura de bacheos con los mismos componentes en tema oscuro, sin tocarlos | C2: en la web |
| E3 | La capa del mapa del Bloque 1 se ubica en la misma escala ([U-N4.10](#u-n4-10)) | C3: Bloque 1 |
| E4 | La hoja y los estilos aislados se generan al compilar: levantar desde cero no suma pasos | Con el SDK de `global.json` |
| E5 | No aplica en esta guía (guía 7) | C2: captura MAUI |
| E6, E7 | No aplica: no deciden el estilo | — |

En C1 no cambia la técnica. Con C, criterio de esta guía, la especificación incluye las dos verificaciones (0 colores literales y el contraste de los pares de texto) y el agente las corre antes de entregar.

#### 4. Ejemplos concretos

**EJ-N4.13 (AC, el ejemplo base).** Usa la hoja de la biblioteca y los dos estilos aislados. La hoja, que se escribe a mano:

```css
/* src/EJ-N4.13.Componentes/wwwroot/componentes.css
   =============================================================================================
   La hoja de la biblioteca de componentes: los tokens, el tema oscuro y los botones.

   Es la fuente única de los valores visuales que usan los componentes: ningún .razor ni .razor.css
   de la biblioteca escribe un color, un tamaño o una capa; todos piden un token con var(--…).
   Los valores son neutros de ejemplo (ILUSTRATIVOS): la marca de cada producto los cambia acá.
   Las aplicaciones la enlazan una vez: _content/Componentes/componentes.css.
   ============================================================================================= */

:root {
    /* Texto */
    --ink: #0d2622;
    --ink-soft: #3b524e;
    /* Superficies */
    --bg: #eef3f1;
    --surface: #ffffff;
    --line: #c9d4d0;
    /* Marca (neutra de ejemplo) */
    --primario: #1d5c7a;
    --primario-tint: #dcebf2;
    --sobre-primario: #ffffff;
    /* Estado */
    --danger: #a3262f;
    --sobre-danger: #ffffff;
    /* Forma, sombra y velo */
    --radius: 13px;
    --shadow: 0 8px 24px rgba(13, 38, 34, 0.18);
    --velo: rgba(13, 38, 34, 0.45);
    /* Espaciado */
    --espacio-1: 4px;
    --espacio-2: 8px;
    --espacio-4: 16px;
    --espacio-6: 28px;
    /* Tipografía */
    --texto-titulo: 1.25rem;
    /* Capas: un token por capa, de abajo hacia arriba. La consola conversacional tiene su lugar
       entre la barra superior y los paneles de menú; el modal tapa todo lo demás. */
    --capa-barra: 50;
    --capa-consola: 100;
    --capa-menu: 200;
    --capa-modal: 900;
}

/* El tema oscuro redefine los tokens de texto, superficie y tinte; la marca y el estado no cambian.
   Se activa con el atributo en <html>; su ausencia es el tema claro. */
html[data-theme="dark"] {
    --ink: #e6efec;
    --ink-soft: #b5c4bf;
    --bg: #0d1715;
    --surface: #16221f;
    --line: #34463f;
    --primario-tint: #1f3a48;
}

body {
    background: var(--bg);
    color: var(--ink);
}

/* Botones: un bloque y sus variantes por modificador. Lo que cambia estado es un botón, no un enlace. */
.btn {
    padding: var(--espacio-2) var(--espacio-4);
    border: 1px solid transparent;
    border-radius: var(--radius);
    font: inherit;
    cursor: pointer;
}

.btn--primario {
    background: var(--primario);
    color: var(--sobre-primario);
}

.btn--secundario {
    border-color: var(--ink-soft);
    background: transparent;
    color: var(--ink);
}

.btn--danger {
    background: var(--danger);
    color: var(--sobre-danger);
}

.btn:disabled {
    cursor: not-allowed;
    opacity: 0.6;
}

.btn:focus-visible {
    outline: 3px solid var(--primario);
    outline-offset: 2px;
}
```

Los colores literales viven sólo aquí, que es la hoja de tokens: la búsqueda del paso 9 mira los `.razor`, `.razor.css` y `.cs`, no este archivo. `:focus-visible` dibuja el contorno cuando se llega al botón con el teclado; que se vea no se capturó (SIN VERIFICAR). En el tema oscuro la marca no cambia, y eso deja `--primario` (`#1D5C7A`) como contorno de foco sobre `--bg` (`#0D1715`) y como marca del paso activo del asistente sobre `--surface` (`#16221F`). Medidos con `contraste.cs` (`SALIDA.md`, paso 15, abajo), dan 2,49:1 y 2,23:1: debajo del 3:1 que el criterio 1.4.11 pide para lo que no es texto (`WCAG22`). En el tema claro, los mismos pares dan 6,54:1 y 7,33:1. Por eso el tema oscuro necesita un token de foco propio, o la regla «la marca no cambia en oscuro» tiene que tener una excepción. Los dos estilos aislados:

```css
/* src/EJ-N4.13.Componentes/Dialog.razor.css
   Estilo aislado: Blazor le agrega a cada regla el atributo propio del componente, así que estas
   clases no alcanzan a ningún otro .modal de la aplicación. Ningún valor suelto: todo es token. */
.modal-overlay {
    position: fixed;
    inset: 0;
    z-index: var(--capa-modal);
    display: grid;
    place-items: center;
    background: var(--velo);
}

.modal {
    width: min(32rem, calc(100vw - 2 * var(--espacio-4)));
    padding: var(--espacio-4);
    border-radius: var(--radius);
    background: var(--surface);
    color: var(--ink);
    box-shadow: var(--shadow);
}

.modal__titulo {
    margin: 0 0 var(--espacio-2);
    font-size: var(--texto-titulo);
}

.modal__aviso {
    margin: 0 0 var(--espacio-4);
    color: var(--ink-soft);
}

.modal__pie {
    display: flex;
    justify-content: flex-end;
    gap: var(--espacio-2);
}
```

```css
/* src/EJ-N4.13.Componentes/Wizard.razor.css
   Estilo aislado del asistente. Ningún valor suelto: todo es token de componentes.css. */
.wizard {
    border: 1px solid var(--line);
    border-radius: var(--radius);
    background: var(--surface);
    color: var(--ink);
}

.wizard__cabecera,
.wizard__cuerpo,
.wizard__pie {
    padding: var(--espacio-4);
}

.wizard__titulo {
    margin: 0 0 var(--espacio-2);
    font-size: var(--texto-titulo);
}

.wizard__pasos {
    display: flex;
    gap: var(--espacio-4);
    margin: 0;
    padding: 0;
    list-style: none;
}

.wizard__paso {
    display: flex;
    align-items: center;
    gap: var(--espacio-2);
    color: var(--ink-soft);
}

.wizard__marca {
    display: inline-grid;
    place-items: center;
    width: var(--espacio-6);
    height: var(--espacio-6);
    border: 1px solid var(--ink-soft);
    border-radius: 50%;
}

.wizard__paso.is-active {
    color: var(--ink);
    font-weight: 600;
}

.wizard__paso.is-active .wizard__marca {
    border-color: var(--primario);
    background: var(--primario);
    color: var(--sobre-primario);
}

.wizard__paso--hecho .wizard__marca {
    background: var(--primario-tint);
}

.wizard__contador {
    margin: var(--espacio-2) 0 0;
    color: var(--ink-soft);
}

.wizard__pie {
    display: flex;
    justify-content: space-between;
    border-top: 1px solid var(--line);
}

/* Adaptable: por debajo de 560 px los rótulos de los pasos se esconden y queda el contador. */
@media (max-width: 560px) {
    .wizard__rotulo {
        display: none;
    }
}
```

Quedan tres valores sueltos que no son color: `1px` de los bordes, `50%` del círculo y el peso `600`. La hoja no tiene tokens de borde ni de peso; sumarlos es una decisión del sistema, no del componente.

Lo que midió la corrida sobre la hoja y el estilo aislado (`SALIDA.md`, pasos 7 y 9; el contraste del tema oscuro, en el paso 15):

```text
$ curl -s http://127.0.0.1:5081/_content/Componentes/Componentes.bundle.scp.css | grep -E '^\.(modal-overlay|wizard)\[' | head -n 4
.modal-overlay[b-fho31t0ati] {
.wizard[b-67zqie3w61] {
$ grep -rnE '#[0-9A-Fa-f]{3,6}\b|rgba?\(' --include=*.razor --include=*.razor.css --include=*.cs src/EJ-N4.13.Componentes | grep -v '/bin/\|/obj/' ; echo "colores literales fuera de componentes.css: $(grep -rlE '#[0-9A-Fa-f]{3,6}\b|rgba?\(' --include=*.razor --include=*.razor.css --include=*.cs src/EJ-N4.13.Componentes | grep -vc '/bin/\|/obj/')"
colores literales fuera de componentes.css: 0
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css :root --ink:--surface --ink-soft:--surface --ink:--bg --ink-soft:--bg --ink-soft:--primario-tint --sobre-primario:--primario --sobre-danger:--danger
componentes.css, :root
  --ink #0D2622 sobre --surface #FFFFFF: 15.94:1, pasa 4,5:1
  --ink-soft #3B524E sobre --surface #FFFFFF: 8.39:1, pasa 4,5:1
  --ink #0D2622 sobre --bg #EEF3F1: 14.21:1, pasa 4,5:1
  --ink-soft #3B524E sobre --bg #EEF3F1: 7.48:1, pasa 4,5:1
  --ink-soft #3B524E sobre --primario-tint #DCEBF2: 6.88:1, pasa 4,5:1
  --sobre-primario #FFFFFF sobre --primario #1D5C7A: 7.33:1, pasa 4,5:1
  --sobre-danger #FFFFFF sobre --danger #A3262F: 7.30:1, pasa 4,5:1
```

Y `--primario` como marca no textual en el tema oscuro (paso 15; el script compara con 4,5:1, y la relación es la que se lee contra 3:1):

```text
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css 'html[data-theme="dark"]' --primario:--bg --primario:--surface
componentes.css, html[data-theme="dark"]
  --primario #1D5C7A sobre --bg #0D1715: 2.49:1, NO pasa 4,5:1 (no apto para texto)
  --primario #1D5C7A sobre --surface #16221F: 2.23:1, NO pasa 4,5:1 (no apto para texto)
```

**EJ-N4.7 (E\*, ver [T-N4.4.3](#t-n4-4-3)).** Usa de él `contraste.cs`, un programa de un solo archivo que se corre con `dotnet run contraste.cs -- <hoja> <selector> <texto>:<fondo> …` y sale con 1 si algún par queda bajo 4,5:1, así que sirve de compuerta en una integración continua. Se escribe a mano:

```csharp
// Ejemplos/01-Clean/EJ-N4.7-Tokens-CSS/contraste.cs
// contraste.cs — la relación de contraste entre pares de tokens de color de una hoja CSS.
//
// Uso (.NET 10, programa de un solo archivo):
//   dotnet run contraste.cs -- <hoja.css> <selector> <texto>:<fondo> [<texto>:<fondo> ...]
//
// Lee los tokens con color hexadecimal de seis cifras del bloque :root y, si el selector es otro
// (por ejemplo html[data-theme="dark"]), los de ese bloque encima. Para cada par imprime la relación
// de contraste de WCAG 2.2 (luminancia relativa de sRGB) y si llega a 4,5:1, el piso del texto normal.
// Sale con 1 si algún par queda por debajo de 4,5:1; con 0 si todos pasan; con 2 si falta un token.

using System.Globalization;
using System.Text.RegularExpressions;

if (args.Length < 3)
{
    Console.Error.WriteLine("uso: dotnet run contraste.cs -- <hoja.css> <selector> <texto>:<fondo> ...");
    return 2;
}

var css = File.ReadAllText(args[0]);
var selector = args[1];
var tokens = Leer(css, ":root");
if (selector != ":root")
    foreach (var (nombre, valor) in Leer(css, selector))
        tokens[nombre] = valor;

var rc = 0;
Console.WriteLine($"{Path.GetFileName(args[0])}, {selector}");
foreach (var par in args.Skip(2))
{
    var separador = par.IndexOf(":--", StringComparison.Ordinal);
    var (texto, fondo) = (par[..separador], par[(separador + 1)..]);
    if (!tokens.TryGetValue(texto, out var colorTexto) || !tokens.TryGetValue(fondo, out var colorFondo))
    {
        Console.WriteLine($"  {par}: falta un token con color hexadecimal");
        return 2;
    }

    var relacion = Relacion(colorTexto, colorFondo);
    var veredicto = relacion >= 4.5 ? "pasa 4,5:1"
        : relacion >= 3 ? "NO pasa 4,5:1 (sólo texto grande, 3:1)"
        : "NO pasa 4,5:1 (no apto para texto)";
    if (relacion < 4.5) rc = 1;
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
        $"  {texto} {colorTexto} sobre {fondo} {colorFondo}: {relacion:0.00}:1, {veredicto}"));
}
return rc;

static Dictionary<string, string> Leer(string css, string selector)
{
    var inicio = css.IndexOf(selector + " {", StringComparison.Ordinal);
    if (inicio < 0) throw new ArgumentException($"no hay un bloque «{selector} {{»");
    var fin = css.IndexOf('}', inicio);
    var bloque = css[inicio..fin];
    return Regex.Matches(bloque, @"(--[\w-]+)\s*:\s*(#[0-9A-Fa-f]{6})\b")
        .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value.ToUpperInvariant());
}

static double Luminancia(string hex)
{
    double Canal(int i)
    {
        var c = int.Parse(hex.AsSpan(1 + 2 * i, 2), NumberStyles.HexNumber) / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }
    return 0.2126 * Canal(0) + 0.7152 * Canal(1) + 0.0722 * Canal(2);
}

static double Relacion(string a, string b)
{
    var (la, lb) = (Luminancia(a), Luminancia(b));
    return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
}
```

La fórmula es la de WCAG 2.2: luminancia relativa de cada color y relación «(L1 + 0.05) / (L2 + 0.05)» (`WCAG22`, glosario, consultado el 2026-12-09). Sólo lee colores hexadecimales de seis cifras. Lo que devolvió para el laboratorio (`SALIDA.md` de EJ-N4.7, paso 11, dos de sus diez líneas):

```text
  --color-text-tertiary #8A8A82 sobre --color-background-primary #FFFFFF: 3.48:1, NO pasa 4,5:1 (sólo texto grande, 3:1)
  --color-text-tertiary #8A8A82 sobre --color-background-secondary #F1F1EF: 3.08:1, NO pasa 4,5:1 (sólo texto grande, 3:1)
[rc=1]
```

#### 5. Preguntas guía

- ¿Qué token cambia si cambia el color de marca? ¿Y qué cambia en el tema oscuro?
  *Pista:* el segundo bloque de [T-N4.4.4, parte 2](#t-n4-4-4) y la hoja de EJ-N4.13 en la parte 4, con su tema oscuro.
- Te pasan un componente con `color: #3b524e` en su `.razor.css`: ¿qué búsqueda lo encuentra, y qué lo reemplaza?
  *Pista:* la búsqueda de colores literales de EJ-N4.13 en [T-N4.4.4, parte 4](#t-n4-4-4) (`SALIDA.md`, paso 9) y el segundo bloque de la parte 2.
- ¿Qué pares de tokens usa tu interfaz como texto sobre fondo, y cuál es el menor? ¿Lo mediste en los dos temas?
  *Pista:* el tercer bloque de [T-N4.4.4, parte 2](#t-n4-4-4) y las corridas de `contraste.cs` de la parte 4, una por tema.
- ¿En qué capa va la consola conversacional, y qué pasa si un menú se abre mientras hay un modal?
  *Pista:* el cuarto bloque de [T-N4.4.4, parte 2](#t-n4-4-4), la escala de capas, y sus tokens en la hoja de la parte 4.
- ¿Qué cambia en el asistente por debajo del punto de quiebre, y cómo lo comprobás?
  *Pista:* el párrafo «Adaptable» de [T-N4.4.4, parte 2](#t-n4-4-4) y la regla `@media` de la hoja de la parte 4. La comprobación en un navegador no está en la guía: no se corrió (SIN VERIFICAR).
- ¿Cuándo no aplica? El aislamiento no sirve para dar estilo a un componente hijo ni a un componente Razor (sólo a elementos HTML); para eso, `::deep` o las clases del sistema. Y un token de color no se usa como texto si su par no llega a 4,5:1, aunque esté en la hoja.
  *Pista:* el «Qué no es» del primer bloque y el tercer bloque de [T-N4.4.4, parte 2](#t-n4-4-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `.modal { … }` en una hoja global | `.modal` en `Dialog.razor.css`, reescrito con `b-…` al compilar |
| `color: #0d2622` en el componente | `color: var(--ink)` y el valor sólo en la hoja de tokens |
| Un tema oscuro que reescribe cada componente | `html[data-theme="dark"]` que redefine tokens |
| `z-index: 9999` | `z-index: var(--capa-modal)`, de una escala de tokens |
| «Los tokens garantizan la accesibilidad» | `contraste.cs` en los dos temas, con salida 0 |
| Medir sólo los pares de texto | Medir también lo que no es texto (contorno de foco, marca activa, series de gráfico) contra su color vecino, con el piso de 3:1 |

**Antipatrones.** Colores con nombre o `hsl(…)` que esquivan la búsqueda; `!important` para ganarle a otra hoja; un token de texto bajo 4,5:1 «porque es gris claro y queda lindo»; `z-index` a ojo; medir el contraste sólo en el tema claro; un punto de quiebre por componente, cada uno con otro número.

**Puntos clave.**
- `Componente.razor.css` alcanza sólo al componente: Blazor agrega `b-…` en la compilación.
- Los valores viven como tokens en una hoja; el tema oscuro los redefine.
- El contraste del texto se mide: 4,5:1 para texto normal; lo que no es texto, 3:1 contra su vecino.
- Las capas también son tokens, con un lugar para la consola de la guía 6.

#### 7. Anexo

La plantilla es la hoja de tokens; se comenta su forma.

```css
:root {
    /* ¿Qué colores de texto hay, y cuál es su par de fondo medido? */
    --ink: <color>;
    /* ¿Qué superficies? */
    --surface: <color>;
    /* ¿Qué color de marca, y qué color va encima? */
    --primario: <color>;
    --sobre-primario: <color>;
    /* ¿Qué espaciados, en una escala? */
    --espacio-2: <medida>;
    /* ¿Qué capas, de abajo hacia arriba, y dónde va la consola? */
    --capa-modal: <número>;
}
html[data-theme="dark"] {
    /* ¿Qué tokens cambian en oscuro? (texto, superficie, tintes; no marca ni estado) */
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Token de texto | ¿Sobre qué fondos se usa, y qué relación da en cada tema? |
| Token de marca | ¿Qué color va encima, y pasa 4,5:1? |
| Escala de espaciado | ¿Cuántos pasos, y alcanza sin inventar valores? |
| Escala de capas | ¿Qué piezas se superponen y en qué orden? |
| Tema oscuro | ¿Qué tokens redefine y cuáles no cambia? |

**Lista de verificación.**
- [ ] Cada componente tiene su `.razor.css`; ninguno escribe un `<style>` ni un `style=` de color.
- [ ] La búsqueda de colores literales fuera de la hoja de tokens da 0.
- [ ] `contraste.cs` da 0 en el tema claro y en el oscuro, con todos los pares de texto.
- [ ] Los `z-index` usan la escala de capas.
- [ ] El comportamiento bajo cada punto de quiebre está capturado, o declarado SIN VERIFICAR.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor CSS isolation* (`MS-CSS`), https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Enable CSS isolation», «Child component support» y «Razor class library (RCL) support».
- W3C, *Web Content Accessibility Guidelines (WCAG) 2.2* (`WCAG22`), W3C Recommendation del 12 de diciembre de 2024, https://www.w3.org/TR/WCAG22/ (consultada el 2026-12-09): criterios 1.4.3 y 1.4.11, y glosario.
- Lab-E2E.WebBlazor, revisión `1f02f40` (cita completa en [T-N4.4.1](#t-n4-4-1)): `src/MovilidadUrbana.Web/wwwroot/css/Componentes.css` (L973).
- `Ejemplos/01-Clean/EJ-N4.7-Tokens-CSS/` (con `contraste.cs` y `SALIDA.md`), `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/SALIDA.md` y `Ejemplos/01-Clean/EJ-N4.19-Cascaron-Panel/src/EJ-N4.19.Tramos.Panel/wwwroot/css/panel.css` del repositorio de guías (corridas del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).

<a id="t-n4-4-5"></a>
### T-N4.4.5 Biblioteca de clases Razor

Marca PPS: complementario (heredada de la unidad) · Escenarios: E2, E1 · Ejemplos: EJ-N4.13 (AC, el ejemplo base: la biblioteca, las dos aplicaciones, el criterio de admisión y las cuatro fallas provocadas)

#### 1. Resumen ejecutivo

**Qué se aprende.** A poner componentes en un proyecto propio, una biblioteca de clases Razor, que dos aplicaciones referencian sin copiarlos; qué suma cada aplicación para usarlos y para mostrar las páginas de la biblioteca; y qué regla decide qué entra en la biblioteca, comprobada con una prueba.

**Qué se necesita.** [T-N4.4.1](#t-n4-4-1), [T-N4.4.2](#t-n4-4-2) y [T-N4.4.4](#t-n4-4-4); referencias entre proyectos ([U-N1.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1)); el SDK 10.0.403.

Con un solo panel, los componentes pueden vivir en una carpeta de la aplicación. Con dos aplicaciones (el panel y la captura), copiarlos lleva a dos versiones que divergen. Una biblioteca de clases Razor los pone en un proyecto que las dos referencian. La sección muestra las tres cosas que suma cada aplicación, las dos líneas que hacen falta para las páginas de la biblioteca, y una prueba que vigila que la biblioteca no se llene de cosas del dominio. Es el ejemplo de los opcionales del caso (`X`, `MR` §5).

#### 2. Definición

Un término de apoyo. El **host** (anfitrión) es la aplicación que arranca y sirve las páginas: aquí, el panel o la captura. La biblioteca no arranca sola.

**¿Cómo usan el mismo `Dialog` y el mismo `Wizard` dos aplicaciones sin copiarlos?**

**Respuesta: con una biblioteca de clases Razor (RCL): un proyecto con el SDK `Microsoft.NET.Sdk.Razor` que contiene los componentes, su estilo aislado y sus archivos de `wwwroot`, y que cada aplicación referencia como un proyecto más.**

Resuelve la copia: hay un solo `Dialog`, y un cambio llega a las dos aplicaciones en la próxima compilación. Microsoft lo dice así: «Components can be shared in a Razor class library (RCL) across projects», y «Just as components are regular .NET types, components provided by an RCL are normal .NET assemblies» (`MS-RCL`). Medido en EJ-N4.13: el panel y la captura sirven el mismo marcado del asistente, con el mismo atributo de estilo aislado, `b-67zqie3w61` (`SALIDA.md`, paso 5). Si venís de React, se parece a un paquete de componentes que varias aplicaciones instalan (comparación de esta guía, sin fuente abierta). **Qué no es:**
- La carpeta `Components/Shared/` de una sola aplicación: así los tiene el laboratorio de EJ-N4.6, y otra aplicación tendría que copiarlos.
- Una biblioteca de clases común (`Microsoft.NET.Sdk`): «An RCL uses the `Microsoft.NET.Sdk.Razor` SDK, while an ordinary class library project uses the `Microsoft.NET.Sdk` SDK» (`MS-RCL`); la común no compila archivos `.razor`.

**¿Qué tiene que sumar una aplicación para usar los componentes de la biblioteca, y qué más para mostrar una página que la biblioteca trae?**

**Respuesta: para los componentes, tres cosas: la referencia al proyecto, `@using` del espacio de nombres en `_Imports.razor` y el enlace a la hoja de `wwwroot` de la biblioteca; para sus páginas, dos líneas más: `AdditionalAssemblies` en el `Router` y `AddAdditionalAssemblies` en `MapRazorComponents`.**

Resuelve la pieza que «no aparece». Lo midieron las fallas provocadas de EJ-N4.13 (`SALIDA.md`, pasos 10, 11 y 13):
- **Sin `@using`** la etiqueta no es un error: para el compilador de Razor, `<Wizard>` es un elemento HTML desconocido, y avisa con RZ10012 («Found markup element with unexpected name 'Wizard'»). El ejemplo lo vuelve error con `<WarningsAsErrors>`; sin esa línea quedan 5 avisos y un solo error, CS0246, porque el tipo `Dialog` se usa en el `@code`. Qué dibuja una página que sólo tiene etiquetas sin resolver no se midió.
- **Sin la referencia** se suma CS0246 en `_Imports.razor`: «The type or namespace name 'Componentes' could not be found».
- **Sin `AddAdditionalAssemblies`,** `/componentes` da 404 aunque el `Router` conserve `AdditionalAssemblies`. La página de Microsoft sobre bibliotecas muestra sólo la línea del `Router`: «the RCL's assembly must be disclosed to the app's router» (`MS-RCL`); la segunda línea hace falta igual, y la captura, que no suma ninguna de las dos, da 404 en `/componentes` (paso 8).

El estilo aislado llega solo: la hoja `<Aplicación>.styles.css` de cada aplicación empieza con `@import '_content/Componentes/Componentes.….bundle.scp.css'` (paso 7), como dice `MS-CSS`: «Isolated styles for components in a NuGet package or Razor class library (RCL) are automatically bundled». Los archivos de `wwwroot` no: se enlazan con la ruta `_content/{PACKAGE ID}/…`, donde el identificador es el nombre del ensamblado si no se fija otro (`MS-RCL`). **Qué no es:** «registrar la biblioteca» en `Program.cs` para usar sus componentes. Los componentes no necesitan ninguna de las dos líneas: la captura usa `Dialog` y `Wizard` sin ellas (paso 5).

**¿Qué puede entrar en una biblioteca de componentes de interfaz, y cómo se comprueba sin preguntarle a nadie?**

**Respuesta: sólo lo que no conoce el dominio: cero referencias a otros proyectos y ninguna palabra del dominio en sus fuentes; las dos cosas las comprueba una prueba, porque el compilador no las ve.**

Resuelve la biblioteca que se vuelve un segundo dominio. Criterio de esta guía, tomado del sistema de diseño del panel, que distingue tres bibliotecas con su regla de admisión comprobable por referencias de proyecto:

| Biblioteca | Qué contiene | Criterio de admisión |
| --- | --- | --- |
| Componentes de interfaz | Diálogos, asistente, paginador, tabla | Cero referencias a proyectos; ninguna palabra del dominio |
| Componentes de dominio | El editor de un tramo, el alta de un bacheo | Puede referenciar el contrato; no la biblioteca de flujo |
| Dominio con interfaz incluida | Un flujo entero (pasos, buscadores, servicios), para usarlo completo | Ninguna de las otras dos la referencia |

EJ-N4.13 construye la primera. Medido: con una referencia de `Componentes` a `Tramos.Contracts`, la solución compila sin avisos, y la prueba `La_biblioteca_no_referencia_ningun_proyecto` falla con la ruta de la referencia (`SALIDA.md`, paso 12). Es la misma idea que la regla de dependencia de [T-N1.2.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-2-1): las flechas van hacia la biblioteca (Panel → Componentes, Captura → Componentes), nunca desde ella. **Qué no es:** «lo que se usa en más de un lugar». Un editor de tramos que usan dos pantallas es de dominio, aunque se repita, y no entra en la biblioteca de interfaz.

```mermaid
flowchart LR
  Panel["Tramos.Panel"] --> Contracts["Tramos.Contracts"]
  Panel --> Comp["Componentes (RCL)"]
  Captura["Tramos.Captura"] --> Comp
  Tests["Componentes.Tests"] --> Comp
  Comp -.->|prohibido: lo detecta AdmisionTests| Contracts
```

El artefacto de esta sección es una biblioteca con su criterio de admisión en una prueba. La pregunta siguiente es la de los botones que la biblioteca ya trae: cómo se distingue lo que consulta de lo que borra y qué se ve mientras corre ([T-N4.4.6](#t-n4-4-6)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El panel usa la biblioteca y además muestra su catálogo `/componentes` | C2: el panel web |
| E2 | La captura de bacheos usa los mismos componentes sin copiarlos y sin conocer el contrato del panel | C2: en la web |
| E3 | No aplica: QGIS no usa la biblioteca | — |
| E4 | La biblioteca es una referencia de proyecto: `dotnet build` de la solución la compila con las aplicaciones, sin pasos a mano | Con el SDK de `global.json`; si se publicara como paquete, su versión entraría en `Directory.Packages.props` |
| E5 | La guía 7 trata el contenido Blazor en el teléfono ([T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1)); que esta biblioteca corra allí no se probó (SIN VERIFICAR) | C2: captura MAUI |
| E6, E7 | No aplica: no deciden dónde viven los componentes | — |

En C1 no cambia la técnica. Con C, criterio de esta guía, la especificación de la biblioteca lleva su criterio de admisión, y la prueba que lo vigila es parte de lo que el agente entrega.

#### 4. Ejemplos concretos

**EJ-N4.13 (AC, el ejemplo base).** Usa los cinco proyectos. Lo que se escribe a mano, empezando por la biblioteca:

```xml
<!-- src/EJ-N4.13.Componentes/EJ-N4.13.Componentes.csproj -->
<Project Sdk="Microsoft.NET.Sdk.Razor">

  <!-- Biblioteca de clases Razor: los componentes de interfaz que comparten las dos aplicaciones.
       Criterio de admisión, comprobable: cero ProjectReference (sólo el marco de ASP.NET Core) y
       ninguna palabra del dominio en sus fuentes. Lo vigila tests/EJ-N4.13.Componentes.Tests. -->
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Componentes</RootNamespace>
    <AssemblyName>Componentes</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <SupportedPlatform Include="browser" />
  </ItemGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>

</Project>
```

```razor
@* src/EJ-N4.13.Componentes/_Imports.razor *@
@using Microsoft.AspNetCore.Components.Web
@using Componentes
```

`AssemblyName` vale `Componentes`, y por eso la ruta de su hoja es `_content/Componentes/componentes.css`. Los componentes (`Dialog`, `ConfirmationRequest`, `Wizard`, `WizardStep`), sus estilos, la hoja y el catálogo están en [T-N4.4.1](#t-n4-4-1) a [T-N4.4.4](#t-n4-4-4).

Lo que suma el panel. En su proyecto, las referencias y la línea que vuelve error a RZ10012:

```xml
<!-- src/EJ-N4.13.Tramos.Panel/EJ-N4.13.Tramos.Panel.csproj -->
<Project Sdk="Microsoft.NET.Sdk.Web">

  <!-- El panel: la aplicación de la cadena (Panel → Contracts) más la biblioteca de componentes. -->
  <ItemGroup>
    <ProjectReference Include="..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj" />
    <ProjectReference Include="..\EJ-N4.13.Componentes\EJ-N4.13.Componentes.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Panel</RootNamespace>
    <AssemblyName>Tramos.Panel</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>
    <!-- Una etiqueta de componente que el compilador no encuentra es sólo un aviso (RZ10012) y se
         dibuja como HTML vacío. Aquí es un error. -->
    <WarningsAsErrors>$(WarningsAsErrors);RZ10012</WarningsAsErrors>
  </PropertyGroup>

</Project>
```

El comentario dice «se dibuja como HTML vacío»: eso no se midió, y vale como SIN VERIFICAR. `BlazorDisableThrowNavigationException` viene de la plantilla del panel en la cadena, y no hace falta para este tema. Las tres líneas que se suman a archivos de la plantilla (`dotnet new blazor`), que no se copian enteros:

```razor
@* src/EJ-N4.13.Tramos.Panel/Components/_Imports.razor, al final *@
@using Componentes

@* src/EJ-N4.13.Tramos.Panel/Components/App.razor, en <head>, antes de app.css *@
<link rel="stylesheet" href="@Assets["_content/Componentes/componentes.css"]" />
```

```csharp
// src/EJ-N4.13.Tramos.Panel/Program.cs, al mapear los componentes
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    // Las páginas de la biblioteca (/componentes) existen sólo si el host suma su ensamblado.
    .AddAdditionalAssemblies(typeof(Componentes.Dialog).Assembly);
```

`@Assets[…]` también viene de la plantilla: arma la dirección del archivo estático, y no hace falta entenderlo para este tema. Y el enrutador, completo:

```razor
@* src/EJ-N4.13.Tramos.Panel/Components/Routes.razor *@
<Router AppAssembly="typeof(Program).Assembly" AdditionalAssemblies="new[] { typeof(Componentes.Dialog).Assembly }" NotFoundPage="typeof(Pages.NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)" />
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```

La captura suma lo mismo salvo las dos líneas de las páginas: su `Routes.razor` no tiene `AdditionalAssemblies` y su `Program.cs` es el de la plantilla. Su proyecto referencia sólo la biblioteca:

```xml
<!-- src/EJ-N4.13.Tramos.Captura/EJ-N4.13.Tramos.Captura.csproj -->
<Project Sdk="Microsoft.NET.Sdk.Web">

  <!-- La captura de bacheos: otra aplicación, que usa los mismos componentes sin copiarlos. No
       referencia Contracts ni el panel: sólo la biblioteca. -->
  <ItemGroup>
    <ProjectReference Include="..\EJ-N4.13.Componentes\EJ-N4.13.Componentes.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Captura</RootNamespace>
    <AssemblyName>Tramos.Captura</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>
    <WarningsAsErrors>$(WarningsAsErrors);RZ10012</WarningsAsErrors>
  </PropertyGroup>

</Project>
```

En su `App.razor` la etiqueta `<html>` lleva el tema oscuro: `<html lang="es" data-theme="dark">`. Su página, con el mismo asistente y el mismo diálogo:

```razor
@* src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor *@
@page "/"
@rendermode InteractiveServer
@* La captura de un bacheo en tres pasos, con el mismo asistente y el mismo diálogo que el panel.
   Datos ILUSTRATIVOS: no hay API. *@

<PageTitle>Captura de bacheos</PageTitle>

<h1>Captura de bacheos</h1>

@if (_resumen is null)
{
    <Wizard Title="Bacheo nuevo" Labels="Pasos" CurrentStep="_paso" OnStepChange="p => _paso = p"
            OnConfirm="Guardar" ConfirmLabel="Guardar el bacheo">
        <WizardStep Number="1">
            <label for="tramo">Tramo</label>
            <input id="tramo" @bind="_bacheo.Tramo" placeholder="RN99990020" />
        </WizardStep>
        <WizardStep Number="2">
            <label for="progresiva">Progresiva (km)</label>
            <input id="progresiva" type="number" step="0.001" @bind="_bacheo.Progresiva" />
        </WizardStep>
        <WizardStep Number="3">
            <label for="area">Área (m²)</label>
            <input id="area" type="number" step="0.1" @bind="_bacheo.Area" />
        </WizardStep>
    </Wizard>

    <button type="button" class="btn btn--secundario" @onclick="DescartarAsync">Descartar lo cargado</button>
}
else
{
    <p role="status">@_resumen</p>
}

<Dialog @ref="_dialogo" />

@code {
    private static readonly string[] Pasos = ["Tramo", "Ubicación", "Medida"];

    private Bacheo _bacheo = new();
    private int _paso = 1;
    private string? _resumen;
    private Dialog _dialogo = default!;

    private void Guardar() =>
        _resumen = $"Bacheo listo para enviar: {_bacheo.Tramo}, km {_bacheo.Progresiva}, {_bacheo.Area} m². Este ejemplo no llama a la API.";

    private async Task DescartarAsync()
    {
        if (await _dialogo.ConfirmAsync(new ConfirmationRequest(
                Title: "¿Descartar el bacheo cargado?",
                Notice: "Se borra lo cargado en los tres pasos; no queda guardado en ningún lado.",
                ActionLabel: "Descartar")))
        {
            _bacheo = new();
            _paso = 1;
        }
    }

    private sealed class Bacheo
    {
        public string Tramo { get; set; } = string.Empty;
        public decimal Progresiva { get; set; }
        public decimal Area { get; set; }
    }
}
```

El diccionario fija el área con dos decimales (`1.80` m², `Caso-De-Estudio.md` §4.4); con el `step="0.1"` del campo, el navegador marca `1.85` como inválido, y con `0.01` lo acepta. La marca no frena nada: el campo no está dentro de un `<form>` que valide, y la página guarda el valor igual (`SALIDA.md`, paso 16, en Chromium):

```text
step="0.1" con 1.85: {"step":"0.1","value":"1.85","stepMismatch":true,"valid":false,"mensaje":"Please enter a valid value. The two nearest valid values are 1.8 and 1.9."}
step="0.01" con 1.85 (un input suelto, fuera de la página): {"step":"0.01","value":"1.85","stepMismatch":false,"valid":true}
Tras «Guardar el bacheo» con 1.85: «Bacheo listo para enviar: RN99990020, km 3.25, 1.85 m². Este ejemplo no llama a la API.»
```

Conviene `0.01`, el paso del diccionario.

Las pruebas del criterio de admisión, que se escriben a mano:

```csharp
// tests/EJ-N4.13.Componentes.Tests/AdmisionTests.cs
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Componentes.Tests;

/// <summary>
/// El criterio de admisión de la biblioteca de componentes, comprobable: cero ProjectReference y
/// ninguna palabra del dominio en sus fuentes. El compilador no lo ve: una referencia que no forma
/// ciclo compila igual. Se mira el .csproj, no lo compilado, porque el compilador sólo nombra en el
/// ensamblado lo que el código usa: una referencia sin uso pasaría.
/// </summary>
public class AdmisionTests
{
    private static readonly Regex VocabularioDelDominio =
        new(@"\b(tramos?|bacheos?|rutas?|zonas?|progresivas?)\b", RegexOptions.IgnoreCase);

    private static string CarpetaDeLaBiblioteca()
    {
        var carpeta = new DirectoryInfo(NUnit.Framework.TestContext.CurrentContext.TestDirectory);
        while (carpeta is not null && !File.Exists(Path.Combine(carpeta.FullName, "EJ-N4.13-Biblioteca-Razor.slnx")))
            carpeta = carpeta.Parent;
        Assert.That(carpeta, Is.Not.Null, "no se encontró la carpeta del ejemplo");
        return Path.Combine(carpeta!.FullName, "src", "EJ-N4.13.Componentes");
    }

    [Test]
    public void La_biblioteca_no_referencia_ningun_proyecto()
    {
        var csproj = XDocument.Load(Path.Combine(CarpetaDeLaBiblioteca(), "EJ-N4.13.Componentes.csproj"));
        var referencias = csproj.Descendants("ProjectReference")
            .Select(r => (string?)r.Attribute("Include"));

        Assert.That(referencias, Is.Empty);
    }

    [Test]
    public void La_biblioteca_no_nombra_el_dominio()
    {
        var carpeta = CarpetaDeLaBiblioteca();
        var hallazgos = Directory.EnumerateFiles(carpeta, "*.*", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                     && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Where(f => f.EndsWith(".razor") || f.EndsWith(".cs") || f.EndsWith(".css"))
            .SelectMany(f => File.ReadLines(f).Select((linea, i) => (f, i, linea)))
            .Where(x => VocabularioDelDominio.IsMatch(x.linea))
            .Select(x => $"{Path.GetRelativePath(carpeta, x.f)}:{x.i + 1}: {x.linea.Trim()}");

        Assert.That(hallazgos, Is.Empty);
    }
}
```

La prueba lee el `.csproj` y no el ensamblado compilado: según el comentario del ejemplo, una referencia sin uso no queda nombrada en el ensamblado y pasaría una prueba sobre `GetReferencedAssemblies`; esa variante no se corrió (SIN VERIFICAR). El proyecto de pruebas toma bUnit 2.15.2, NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0 del `Directory.Packages.props` de la raíz.

Las referencias y la falla 3, como salieron (`SALIDA.md`, pasos 2 y 12):

```text
$ dotnet list src/EJ-N4.13.Tramos.Captura reference
Project reference(s)
--------------------
../EJ-N4.13.Componentes/EJ-N4.13.Componentes.csproj
$ dotnet add src/EJ-N4.13.Componentes reference src/EJ-N4.13.Tramos.Contracts
Reference `..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj` added to the project.
$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:03.11
$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build 2>&1 | grep -vE '^\s*$|^Test run for|^VSTest|^A total|^Starting|^Iniciando' | sed 's|/repo/[^ ]*/EJ-N4.13-Biblioteca-Razor/||' | head -n 20
  Failed La_biblioteca_no_referencia_ningun_proyecto [16 ms]
  Error Message:
     Assert.That(referencias, Is.Empty)
  Expected: <empty>
  But was:  < "..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj" >
  …
Failed!  - Failed:     1, Passed:     8, Skipped:     0, Total:     9, Duration: 740 ms - Componentes.Tests.dll (net10.0)
```

La falla 1, la captura sin `@using Componentes` (paso 10; las rutas, acortadas):

```text
    0 Warning(s)
    6 Error(s)
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(12,5): error RZ10012: Found markup element with unexpected name 'Wizard'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(43,13): error CS0246: The type or namespace name 'Dialog' could not be found (are you missing a using directive or an assembly reference?)
```

Aquí van dos de las seis líneas; las otras cuatro son RZ10012 por `WizardStep` (tres) y por `Dialog`. La falla 4, el panel sin `AddAdditionalAssemblies` (paso 13):

```text
$ curl -s -o /tmp/k2.html -w 'panel /componentes HTTP %{http_code}\n' http://127.0.0.1:5081/componentes
panel /componentes HTTP 404
```

La salida completa de las cuatro fallas, con el `diff` de cada cambio y la orden que lo deshace, está en `SALIDA.md`, pasos 10 a 14. En la falla 2 el resumen de MSBuild dice «14 Error(s)» y las líneas distintas son 7: la cuenta doble no se investigó.

#### 5. Preguntas guía

- ¿Qué queda en el host y qué en la biblioteca? Tomá `AltaDeTramo.razor`: ¿por qué no va en la biblioteca?
  *Pista:* el término «host» y el tercer bloque de [T-N4.4.5, parte 2](#t-n4-4-5), con la tabla de las tres bibliotecas.
- ¿Qué suma el host para encontrar las páginas de la biblioteca, y qué ves si falta una de las dos líneas?
  *Pista:* el segundo bloque de [T-N4.4.5, parte 2](#t-n4-4-5) y la falla 4 de EJ-N4.13 en la parte 4.
- Te pasan una biblioteca de interfaz que referencia el contrato del panel «para usar un enum»: ¿compila?, ¿qué prueba lo detecta?, ¿qué hacés con el enum?
  *Pista:* lo medido al final del tercer bloque de [T-N4.4.5, parte 2](#t-n4-4-5) y la falla 3 en la parte 4 (`SALIDA.md`, paso 12).
- ¿Por qué la captura no referencia `Tramos.Contracts`, y qué perdería si lo hiciera?
  *Pista:* la tabla de proyectos de la [apertura](#u-n4-4) y el diagrama de [T-N4.4.5, parte 2](#t-n4-4-5).
- ¿Cuándo no aplica? Con una sola aplicación, una carpeta de componentes alcanza: la biblioteca se justifica cuando hay dos consumidores, como aquí. Tampoco es lugar para lo que conoce el dominio: eso va en una biblioteca de componentes de dominio, con su propia regla.
  *Pista:* el «Qué no es» del primer bloque y la tabla del tercero, en [T-N4.4.5, parte 2](#t-n4-4-5).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `Dialog.razor` copiado en el panel y en la captura | `Dialog` en `Componentes`, referenciado por las dos |
| La biblioteca referencia `Tramos.Contracts` | Cero `ProjectReference`, vigilado por `AdmisionTests` |
| `<Wizard>` sin `@using`, y un aviso RZ10012 que nadie lee | `@using` en `_Imports.razor` y RZ10012 como error |
| Una página de la biblioteca que da 404 «sin motivo» | `AdditionalAssemblies` en el `Router` y `AddAdditionalAssemblies` en `MapRazorComponents` |
| Un `<link>` a cada `.razor.css` de la biblioteca | Nada: el estilo aislado llega solo por `@import`; sólo se enlaza la hoja de `wwwroot` |

**Antipatrones.** Una biblioteca «común» que junta interfaz, dominio y utilidades; una referencia de la biblioteca a la aplicación; confiar en el compilador para el criterio de admisión; ignorar los avisos RZ10012; una página de la biblioteca que sólo una de las aplicaciones necesita, sumada a las dos.

**Puntos clave.**
- Una RCL (`Microsoft.NET.Sdk.Razor`) comparte componentes, su estilo aislado y su `wwwroot`.
- Cada aplicación suma la referencia, `@using` y el enlace a la hoja; para las páginas, dos líneas más.
- Sin `@using`, RZ10012 es un aviso: conviene volverlo error.
- El criterio de admisión lo vigila una prueba, no el compilador.

#### 7. Anexo

La plantilla comentada es la del proyecto de la biblioteca:

```xml
<Project Sdk="Microsoft.NET.Sdk.Razor">            <!-- ¿Es Razor, y no Microsoft.NET.Sdk? -->
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <AssemblyName><Nombre></AssemblyName>         <!-- ¿Qué ruta resulta: _content/<Nombre>/…? -->
  </PropertyGroup>
  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
    <!-- ¿Hay algún ProjectReference? En una biblioteca de interfaz, ninguno. -->
  </ItemGroup>
</Project>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| SDK | ¿Compila archivos `.razor`? |
| `AssemblyName` | ¿Qué ruta usan las aplicaciones para la hoja de `wwwroot`? |
| Referencias | ¿Qué conoce la biblioteca? En una de interfaz, sólo el marco |
| Criterio de admisión | ¿Qué prueba lo vigila, y qué palabras del dominio barre? |
| Consumidores | ¿Qué suma cada aplicación, y cuál muestra las páginas de la biblioteca? |

**Lista de verificación.**
- [ ] La biblioteca usa `Microsoft.NET.Sdk.Razor` y no tiene `ProjectReference`.
- [ ] Hay una prueba del criterio de admisión, y falla con una referencia de más.
- [ ] Cada aplicación tiene la referencia, `@using` y el enlace a la hoja; RZ10012 es error.
- [ ] La aplicación que muestra páginas de la biblioteca tiene las dos líneas, y la otra no.
- [ ] `dotnet build` de la solución compila todo sin pasos a mano.

**Fuentes.**
- Microsoft Learn, *Consume ASP.NET Core Razor components from a Razor class library (RCL)* (`MS-RCL`), https://learn.microsoft.com/en-us/aspnet/core/blazor/components/class-libraries?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): introducción, «How an RCL is different from an ASP.NET Core class library», «Consume a Razor component from an RCL», «Make routable components available from the RCL» y «Create an RCL with static assets in the `wwwroot` folder».
- `MS-CSS` (cita completa en [T-N4.4.4](#t-n4-4-4)): «Razor class library (RCL) support».
- `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/` del repositorio de guías, con `README.md` y `SALIDA.md` (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).
- `01-Marco-De-Referencia/Caso-De-Estudio.md` del repositorio de guías, §4.4.

<a id="t-n4-4-6"></a>
### T-N4.4.6 Botones y acciones: jerarquía, orden y estado en curso

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · Ejemplos: EJ-N4.13 (AC, el ejemplo base: las variantes de botón y el botón en curso); EJ-N4.20 (AC, ver la apertura de [U-N4.3](#u-n4-3); aquí, las acciones de la fila, la baja en «⋮» y el alta en curso)

#### 1. Resumen ejecutivo

**Qué se aprende.** A dar a cada acción el peso que le corresponde (una primaria por zona, las demás secundarias y las destructivas con su propia variante), a ordenar las acciones de una fila para que lo que borra no quede al lado de lo que consulta, y a mostrar una acción en curso sin que se pueda mandar dos veces.

**Qué se necesita.** [T-N4.4.2](#t-n4-4-2) y [T-N4.4.4](#t-n4-4-4).

En la fila de un tramo conviven «ver», «editar» y «dar de baja». Si los tres botones pesan lo mismo, la persona tiene que leer cada uno antes de tocar, y un clic de más da de baja un tramo. Y si la acción tarda, un segundo clic la repite. La sección muestra las variantes de botón de la hoja, el botón en curso que prueba EJ-N4.13 y el orden de las acciones de una fila, que se construye con el ABM de [U-N4.3](#u-n4-3). Le sirve a quien arma cualquier lista o formulario del panel.

#### 2. Definición

**¿Cómo distingue la persona, en la fila de un tramo, lo que consulta de lo que borra, sin leer cada rótulo?**

**Respuesta: por la jerarquía visual de los botones: una sola acción primaria por zona, las demás secundarias, y la destructiva con su variante propia, separada de las frecuentes.**

Resuelve la acción equivocada. En la hoja de EJ-N4.13 la jerarquía va por modificador sobre un mismo bloque: `.btn` más `.btn--primario`, `.btn--secundario` o `.btn--danger` ([T-N4.4.4](#t-n4-4-4)). El asistente usa `btn--secundario` para «Anterior» y `btn--primario` para «Siguiente» (`SALIDA.md`, paso 5), y el diálogo, `btn--danger` para el verbo de un acto que no se deshace ([T-N4.4.2](#t-n4-4-2)). **Qué no es:** un enlace. Lo que cambia estado es un botón; un enlace lleva a otra dirección. Un «Dar de baja» hecho con `<a href>` se puede abrir en otra pestaña, queda en el historial y no se deshabilita.

**¿En qué orden van las acciones de una fila y de un editor largo?**

**Respuesta: en la fila, íconos para lo frecuente y no destructivo, y un menú «⋮» que agrupa lo destructivo, con los huecos de una acción que no aplica dejados inertes; en un editor largo, la acción primaria arriba y abajo.**

Criterio de esta guía, tomado del sistema de diseño del panel. Los huecos inertes mantienen las columnas en su lugar aunque una fila no tenga cierta acción: la persona aprende dónde está cada una y no la busca. En un editor largo, la primaria («Guardar») va en la cabecera y en el pie, y las dos llaman al mismo método, para que nunca quede fuera de la vista. La lista de EJ-N4.13 no sirve de muestra: pone un botón de texto «Dar de baja» en cada fila, porque su objeto es el diálogo y no la fila. El ABM de tramos, EJ-N4.20, muestra el orden: «ver» y «editar» como íconos y la baja aparte, en el menú «⋮», oculto hasta abrirlo (parte 4). Los huecos inertes y la primaria arriba y abajo no los muestra ningún ejemplo, y quedan como criterio del material, SIN VERIFICAR: en EJ-N4.20 todas las filas tienen sus cuatro acciones, y el modal de la modificación, corto, lleva «Guardar cambios» sólo en el pie (`AbmDeTramos.razor:L242`). **Qué no es:** una fila con cinco botones de texto del mismo peso, ni lo destructivo como primer ícono.

**¿Qué ve la persona mientras la acción corre, y qué impide que la mande dos veces?**

**Respuesta: el mismo botón, deshabilitado, con el rótulo del acto en curso («Dando de alta…») y marcado como ocupado para los lectores de pantalla; sus hermanos también se deshabilitan; no se cambia por un indicador giratorio.**

Resuelve el doble envío y la duda. El sistema de diseño del panel elige el botón deshabilitado con su rótulo y sin *spinner* (un ícono que gira): el botón ya dice qué está pasando, en el mismo lugar donde la persona tocó (criterio de esta guía). Medido en EJ-N4.13 con la prueba `En_curso_el_boton_queda_deshabilitado_sin_spinner`: con `Busy` en verdadero, el botón de confirmar tiene `disabled`, `aria-busy="true"` y el texto «Confirmando…»; «Anterior» también queda deshabilitado; y no hay ningún elemento con `spinner` en la clase (`SALIDA.md`, paso 3). `aria-busy` le dice a un lector de pantalla que el elemento se está actualizando. **Qué no es:** el asistente del laboratorio, que en curso pone otro botón con un *spinner* (`src/MovilidadUrbana.Web/Components/Shared/Wizard.razor:L57`, `1f02f40`). Tampoco es un botón que sigue habilitado «porque la llamada es rápida».

El artefacto de esta sección es la jerarquía y el estado en curso de las acciones de una pantalla. Con él cierra el capítulo: las piezas compartidas del panel tienen sus decisiones escritas ([T-N4.4.3](#t-n4-4-3)), su estilo ([T-N4.4.4](#t-n4-4-4)) y su lugar ([T-N4.4.5](#t-n4-4-5)). La consola conversacional de la guía 6 las usa ([U-N12.9](../06-Capa-IA/Capa-IA.md#u-n12-9)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La fila de un tramo: ver y editar como íconos, la baja en «⋮» (EJ-N4.20); el alta en pasos con «Dar de alta» en curso (EJ-N4.13) | C2: el panel web |
| E2 | «Guardar el bacheo» en la captura y «Descartar lo cargado» como secundario, confirmado | C2: en la web |
| E3 | No aplica: la edición de geometría ocurre en QGIS | — |
| E4 | No aplica: no cambia al levantar desde cero | — |
| E5 | No aplica en esta guía: el toque único de la guía 7 no tiene fila ni editor | C2: captura MAUI |
| E6, E7 | No aplica | — |

En C1, con B, el criterio de aceptación dice qué acción es la primaria de cada pantalla; con C, criterio de esta guía, la especificación de cada lista nombra las acciones de la fila con su lugar, y la prueba del botón en curso es parte de la entrega.

#### 4. Ejemplos concretos

**EJ-N4.13 (AC, el ejemplo base).** Usa las variantes de `componentes.css` ([T-N4.4.4](#t-n4-4-4)) y el pie del asistente ([T-N4.4.1](#t-n4-4-1)): «Anterior» deshabilitado en el primer paso o en curso, y en el último paso el botón de confirmar con `disabled`, `aria-busy` y el rótulo de curso. Lo que devolvió el panel en el primer paso (`SALIDA.md`, paso 5). La salida es la misma que se leyó en [T-N4.4.1](#t-n4-4-1), parte 4.

El estado en curso no se ve en el HTML del servidor (pide clics en el circuito); lo muestra la prueba, que pasó (`SALIDA.md`, paso 3):

```text
  Passed En_curso_el_boton_queda_deshabilitado_sin_spinner [15 ms]
```

La prueba está en `tests/EJ-N4.13.Componentes.Tests/WizardTests.cs` y se escribe con bUnit ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)). En `AltaDeTramo` el acto en curso es una espera de medio segundo, ILUSTRATIVA: no hay API.

**EJ-N4.20 (AC, ver la apertura de [U-N4.3](#u-n4-3)).** El ABM de tramos sobre la API. Aquí se usa lo que toca a las acciones: el orden de la fila, la baja aparte con su guarda, la baja que el servidor rechaza y el alta en curso. El componente `AbmDeTramos.razor` va entero en la parte 4 de [T-N4.3.2](#t-n4-3-2); de la fila importa esto (`AbmDeTramos.razor:L97-L112`): «ver» es un enlace (`<a href="tramos/{id}">`), porque lleva a otra dirección; «editar» y «⋮» son botones de ícono, cada uno con su rótulo accesible, escrito en el marcado como `aria-label="Editar el tramo @nombre"` y `aria-label="Más acciones del tramo @nombre"`, donde `@nombre` es el código del tramo (L89); y «Dar de baja» es un botón con `role="menuitem"` dentro del panel del menú, que lleva `hidden` mientras está cerrado. La corrida mide sólo el rótulo de «ver» («Ver el tramo RN99990020», en la prueba de abajo). Dónde: `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/` del repositorio de guías, revisión `e06c32b`, `SALIDA.md`, pasos 4, 8 y 10.

El orden lo mide una prueba del panel escrita con bUnit, que dibuja el ABM sin navegador contra una API falsa (un doble de prueba, [T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2)) y lee, en la primera fila, cada elemento que tiene `data-accion`, un atributo `data-` que el ejemplo pone en cada acción para que la prueba la encuentre sin depender del texto ni del estilo (fragmento de `tests/EJ-N4.20.Tramos.Panel.Tests/AbmDeTramosTests.cs`; `Dibujar()` es el ayudante del mismo archivo que dibuja el componente):

```csharp
[Test]
public void La_fila_ver_y_editar_con_iconos_y_la_baja_aparte_en_el_menu()
{
    var cut = Dibujar();
    var acciones = cut.FindAll("tbody tr")[0].QuerySelectorAll("[data-accion]").Select(e => $"{e.LocalName}:{e.GetAttribute("data-accion")}").ToArray();
    TestContext.Out.WriteLine("  acciones de la fila: " + string.Join(", ", acciones));

    Assert.That(acciones, Is.EqualTo(new[] { "a:ver", "button:editar", "button:mas", "button:baja" }));
    Assert.That(cut.FindAll("tbody tr")[0].QuerySelector(".row-menu__panel")!.HasAttribute("hidden"), "la baja no está a la vista");
    Assert.That(cut.FindAll("tbody tr")[0].QuerySelector("[data-accion=ver]")!.GetAttribute("aria-label"), Is.EqualTo("Ver el tramo RN99990020"));
}
```

Cada acción sale como `elemento:acción`: el primero es un enlace (`a`) y los otros tres, botones, en el orden del marcado. Lo que devolvió (`SALIDA.md`, paso 4):

```text
  Passed La_fila_ver_y_editar_con_iconos_y_la_baja_aparte_en_el_menu [2 ms]
  Standard Output Messages:
   acciones de la fila: a:ver, button:editar, button:mas, button:baja
```

Para correrlo, dentro del contenedor del SDK (las pruebas del panel no leen la base: el contenedor de la base se abre porque el del SDK se une a su red, con `--network container:ej-pg`), desde la raíz del repositorio de guías (`SALIDA.md`, «Cómo se abren los contenedores» y pasos 1 y 4):

```bash
docker run -d --name ej-pg -e POSTGRES_PASSWORD=guias -v ej-pg:/var/lib/postgresql postgis/postgis:18-3.7
docker run --rm -it --network container:ej-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet build EJ-N4.20-ABM-Tramos.slnx
dotnet test tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj --no-build --filter Category\!=Api --logger console\;verbosity=detailed
```

El panel manda la baja en el HTML, pero oculta. La corrida pidió cada página con `curl` y resumió sus filas (`SALIDA.md`, paso 10):

```text
pagina_tramos_page_3_size_10_orden_codigo.html
  cuenta: 23 tramos · página 3 de 3
  título: Tramos de la red
  fila: Código | Superficie | Desde | Hasta | Acciones
  fila: RN99990020 | Pavimentada | 0 km | 12,5 km | (menú «⋮»: Dar de baja, oculto)
```

El «⋮» es lo que las prácticas de ARIA del W3C llaman *menu button* (botón de menú), el término para buscarlo: «A menu button is a button that opens a menu as described in the Menu and Menubar Pattern» (`APG-BOTON-MENU`). Con el teclado, el patrón pide más que `aria-haspopup`: «Enter: opens the menu and places focus on the first menu item», y dentro del menú, Escape tiene que «Close the menu that contains focus and return focus to the element or context» desde el que se abrió (`APG-MENU`). El menú de la fila de EJ-N4.20 no atiende teclas, y medido con el teclado en Chromium (`SALIDA.md` de EJ-N4.20, paso 20) cumple sólo la primera mitad. Enter lo abre, porque «⋮» es un `<button>` y la tecla vale como clic (`aria-expanded="true"`), pero el foco se queda en «⋮» y no pasa a «Dar de baja». Escape no lo cierra; se cierra con otro Enter:

```text
  antes, con el foco en «⋮»: aria-expanded=false; menú oculto; foco en button[data-accion=mas]
  después de Enter: aria-expanded=true; menú visible; foco en button[data-accion=mas]
  después de Escape: aria-expanded=true; menú visible; foco en button[data-accion=mas]
  después de otro Enter: aria-expanded=false; menú oculto; foco en button[data-accion=mas]
```

Al elegir «Dar de baja», la guarda nombra el tramo: «¿Dar de baja el tramo RN99990030?», con «Cancelar» en `btn--secundario` y «Dar de baja» en `btn--danger` (paso 4; el diálogo es el de [T-N4.4.2](#t-n4-4-2)). Contra la API de verdad (paso 8):

```text
  Passed La_baja_de_un_tramo_con_bacheos_la_rechaza_la_API_y_la_de_uno_sin_bacheos_da_acuse [1 s]
  Standard Output Messages:
   1 tramo · página 1 de 1: RN99990020
   No se dio de baja: El tramo RN99990020 tiene bacheos: no se puede dar de baja.
   1 tramo · página 1 de 1: RN99980210
   Tramo RN99980210 dado de baja.
```

Una aclaración antes de leerla: la «baja» de EJ-N4.20 borra la fila (`src/EJ-N4.20.Tramos.Application/BajaDeTramo/DarDeBajaTramo.cs`, en su comentario), y eso es lo que el caso prohíbe para un tramo con bacheos: «Un tramo con bacheos no se puede borrar» (`Caso-De-Estudio.md` §4.4). La baja lógica de [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5) es otra cosa: deja el tramo en la base, fuera de las consultas, y el caso no fija si alcanza a sus bacheos. Esta salida dice algo sobre el hueco de la baja. RN99990020 tiene un bacheo y su fila conserva «Dar de baja»: lo que la API publica de un tramo (`src/EJ-N4.20.Tramos.Contracts/TramoResponse.cs`) no dice si tiene bacheos, así que el panel no sabe que la baja no aplica. La regla la hace cumplir el centro ([T-N4.3.3](#t-n4-3-3)), y la pantalla da el motivo, sin acuse. Para dejar ese hueco inerte, la API tendría que publicar el dato (criterio de esta guía).

En curso, el alta usa el mismo `Wizard` de EJ-N4.13, ahora con una llamada de verdad: la prueba retiene la respuesta de la API falsa hasta que ella decide soltarla, y mientras tanto mira el botón (paso 4):

```text
  Passed Mientras_el_alta_corre_el_boton_queda_deshabilitado_con_su_rotulo [14 ms]
  Standard Output Messages:
   <button type="button" class="btn btn--primario" data-accion="confirmar" disabled="" aria-busy="true" blazor:onclick="41" b-67zqie3w61="">Dando de alta…</button>
```

La misma prueba afirma que «Cancelar» también queda deshabilitado (`AbmDeTramosTests.cs:L187`). En la fila, «editar» y «⋮» llevan `disabled="@enCurso"` (`AbmDeTramos.razor:L101` y `L106`), pero ninguna prueba lo mide: SIN VERIFICAR.

#### 5. Preguntas guía

- ¿Cuál es la acción primaria de la pantalla de alta de un tramo? ¿Y la de la lista?
  *Pista:* los dos primeros bloques de [T-N4.4.6, parte 2](#t-n4-4-6) y la fila E1 de la parte 3.
- En la fila de un tramo con bacheos, que no se puede borrar, ¿qué hacés con el hueco de la baja, y por qué?
  *Pista:* el segundo bloque de la parte 2 y lo que dice la baja rechazada de EJ-N4.20 en la parte 4.
- Te pasan un alta donde el botón muestra un ícono que gira y sigue habilitado: ¿qué pasa si la persona toca dos veces, y qué cambiás?
  *Pista:* el tercer bloque de [T-N4.4.6, parte 2](#t-n4-4-6), con su «Qué no es».
- ¿Qué prueba muestra que «Anterior» no se puede tocar mientras el alta corre?
  *Pista:* lo que midió el tercer bloque de [T-N4.4.6, parte 2](#t-n4-4-6); la prueba y su archivo están en la parte 4.
- ¿Cuándo no aplica? El estado en curso no hace falta si la acción no sale del navegador ni tarda (abrir un menú); y el «⋮» no hace falta en una fila sin acciones destructivas.
  *Pista:* el segundo y el tercer bloque de [T-N4.4.6, parte 2](#t-n4-4-6).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| Tres botones primarios en la misma zona | Una primaria; las demás, secundarias |
| «Dar de baja» con `<a href="/tramos/RN99990020/baja">` | Un botón que abre la confirmación |
| «Ver», «Editar» y «Dar de baja» como texto, en ese orden, con el mismo peso | Íconos para ver y editar, la baja en «⋮», huecos inertes donde no aplica |
| En curso: el botón se cambia por un ícono que gira y sigue activo | En curso: el mismo botón, `disabled`, `aria-busy="true"` y «Dando de alta…» |

**Antipatrones.** Un botón que sólo cambia de color en curso pero sigue activo; deshabilitar sólo el botón que se tocó y dejar sus hermanos activos; columnas de acciones que «bailan» de fila en fila; un «Guardar» que en un editor largo queda fuera de la vista; un botón sin rótulo accesible cuando es sólo un ícono.

**Puntos clave.**
- La jerarquía va por modificador: primaria, secundaria, de peligro.
- Lo que cambia estado es un botón, no un enlace.
- En la fila, lo frecuente con íconos y lo destructivo en «⋮» (EJ-N4.20); los huecos inertes son criterio de esta guía.
- En curso: deshabilitado, con el rótulo del acto y sin *spinner*; los hermanos también.

#### 7. Anexo

El artefacto es la tabla de acciones de una pantalla, que no tiene archivo de plantilla: se comenta aquí.

| Campo | Pregunta que lo completa |
| --- | --- |
| Acción | ¿Qué verbo exacto? |
| Jerarquía | ¿Primaria, secundaria o de peligro? ¿Hay una sola primaria en la zona? |
| Lugar | ¿Cabecera, pie, fila (ícono o «⋮»)? En un editor largo, ¿arriba y abajo? |
| Guarda | ¿Qué peldaño de [T-N4.4.2](#t-n4-4-2)? |
| En curso | ¿Qué rótulo muestra, y qué otros botones se deshabilitan? |
| Elemento | ¿Botón (cambia estado) o enlace (navega)? |

**Lista de verificación.**
- [ ] Cada zona tiene una sola acción primaria.
- [ ] Ninguna acción que cambia estado es un enlace.
- [ ] Lo destructivo está separado de lo frecuente; los huecos de una acción que no aplica quedan inertes.
- [ ] En curso, el botón y sus hermanos quedan deshabilitados, con `aria-busy` y el rótulo del acto, y hay una prueba.
- [ ] Un botón que es sólo un ícono tiene rótulo accesible.

**Fuentes.**
- Lab-E2E.WebBlazor, revisión `1f02f40` (cita completa en [T-N4.4.1](#t-n4-4-1)): `src/MovilidadUrbana.Web/Components/Shared/Wizard.razor` (L57).
- `Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).
- W3C WAI, *ARIA Authoring Practices Guide: Menu Button Pattern* (`APG-BOTON-MENU`), https://www.w3.org/WAI/ARIA/apg/patterns/menu-button/ (consultada el 2026-12-09): «About This Pattern», «Keyboard Interaction».
- W3C WAI, *ARIA Authoring Practices Guide: Menu and Menubar Pattern* (`APG-MENU`), https://www.w3.org/WAI/ARIA/apg/patterns/menubar/ (consultada el 2026-12-09): «Keyboard Interaction», Escape.
- `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/SALIDA.md` del repositorio de guías, revisión `e06c32b` (corrida del 2026-12-09; las imágenes, las de la apertura de [U-N4.3](#u-n4-3)).

<a id="u-n4-5"></a>
## U-N4.5 Ingreso y vista por nivel

Marca PPS: esencial (los niveles 1 y 2 del compromiso)

**Qué es.** Al terminar [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4), la API del tramo ya decide qué puede hacer cada nivel: el nivel 1 (Consulta) lee y, si intenta un alta, recibe 403. El panel, en cambio, todavía le muestra a todos lo mismo: el mismo botón «Nuevo tramo» y las mismas páginas, aunque después la API diga que no. El caso de estudio pide que quien consulta «ve todo y no modifica, ni por panel ni por API» (`Caso-De-Estudio.md` §3, HC-7). Esta unidad enseña dos cosas del lado de la pantalla: qué ve quien llega a una página protegida, sin sesión o sin el nivel, y cómo el panel muestra a cada nivel sólo lo que la API le va a permitir. Y mide la pregunta del título: con la pantalla perfecta y la API sin su regla, el nivel 1 da de alta igual. Ocultar un botón no protege nada.

**Para quién.** El practicante de cualquier perfil, y sobre todo el del perfil C (acceso y trazabilidad), que tiene a su cargo los niveles 1 y 2. Toca el alta y la consulta del tramo (E1). Los usuarios son los del marco de referencia (`Marco-De-Referencia.md`, sección 4, «Actores»): consulta (nivel 1), carga (nivel 2) y el administrador del primer arranque (nivel 4). Las siglas del caso son las del marco de referencia (`MR`): los escenarios E1 a E7 ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), los contextos C1 a C5 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), donde C1 es el método, tradicional o SDD, y los incrementos I0 a I7 ([§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Un panel que muestra u oculta cada acción según el nivel con las políticas de la API (el mismo nombre y los mismos roles, leídos de `Contracts`), un estado «sin permiso» que dice qué puede hacer la persona y a quién pedir más, y la explicación, medida, de por qué eso no reemplaza la autorización del servidor. Se comprueba con el punto 1 de la definición de terminado del Plan de Trabajo de la PPS, «criterios de aceptación demostrados ante un compañero», con el criterio de consulta que pide el caso: aquí, el criterio 3 de HC-7 («Dado un usuario de nivel 1 en el panel, cuando intenta la misma operación, entonces recibe la misma negativa, porque el panel pasa por la API»), que [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4) dejó para esta unidad, más el 4 visto desde el panel. Los pasos 10 a 12 de la `SALIDA.md` de EJ-N4.12, repetidos ante otra persona, lo muestran en la parte del tramo. La del bacheo todavía no: el alta del bacheo está en EJ-N4.11 ([U-N4.3](#u-n4-3)), sin niveles, y su vista por nivel llega cuando las dos ramas de la cadena se unan.

**Qué hay que saber antes.**
- [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3) (guía 1, la autenticación): la cookie de sesión que emite la API y el panel reenvía, la página de ingreso del panel, `LoginPath` y la vuelta a una dirección local después de ingresar.
- [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4) (guía 1, la autorización por niveles): los niveles como roles, las políticas `Lectura` y `AltaYModificacion` en `Contracts`, la política de respaldo y el 403. [T-N3.4.5](Arquitectura-NET-Clean-3-API.md#t-n3-4-5) explica por qué, en la variante de los ejemplos, quien rechaza es la API.
- [U-N4.3](#u-n4-3) (guía 1, formularios y ABM): `EditForm`, el acuse que sale de la respuesta y el rechazo del Core dentro del formulario.
- [U-N4.2](#u-n4-2), [T-N4.2.2](#t-n4-2-2) (guía 1, el inventario de estados): «sin permiso» es uno de los seis estados mínimos de una pantalla.
- [U-N4.9](#u-n4-9) (guía 1, el cascarón del panel): la barra superior con el menú de usuario, donde ahora aparece el nivel.
- La historia HC-7 y la matriz nivel × operación se dan hechas en `Caso-De-Estudio.md` §3 y §6; las historias se aprenden a escribir en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).

**Ejemplo base: EJ-N4.12 (AC, construido).** Atraviesa [T-N4.5.1](#t-n4-5-1) y [T-N4.5.2](#t-n4-5-2); cada una lo nombra y usa una parte. [U-N4.3](#u-n4-3) lo cita.
- **Qué demuestra:** cómo el panel refleja lo que la API ya permite a cada nivel. Una cuenta de nivel 1 ve la lista de tramos sin el botón «Nuevo tramo», con la marca «sólo consulta»; si escribe la dirección del alta, el servidor del panel la manda a la página «sin permiso». Una de nivel 2 ve el botón, abre el formulario y da de alta: el panel le pasa a la API lo escrito con la cookie de la persona y muestra lo que la API responde. Si la API dice 403, el panel muestra «sin permiso». Y la falla que importa: con el panel intacto y la política del alta borrada en la API, el nivel 1 da de alta llamando a la API.
- **Precondiciones:** la carpeta de EJ-N3.11 ([U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)), de la que es copia; el SDK de .NET 10 (`mcr.microsoft.com/dotnet/sdk:10.0.403`) y, para las pruebas con base y el recorrido de punta a punta, `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído con `docker image inspect` el 2026-12-09). Las cuentas de las pruebas y sus claves se inventan en cada corrida, y los datos son los del conjunto de ejemplo del caso (`sembrar.sql`): ILUSTRATIVOS.
- **Qué suma a EJ-N3.11, sólo en el panel:** las dos políticas de la API y `AccessDeniedPath` en `Program.cs`; `AuthorizeRouteView` en el enrutador; el estado «sin permiso» y su página; el botón del alta dentro de `AuthorizeView`; una página de alta mínima, `/tramos/nuevo`, que pasa por la API; el nivel en el menú de usuario; y las pruebas de todo eso. El dominio, los casos de uso, las migraciones y la API no cambian.
- **Paquetes y migraciones:** ninguno nuevo. `AuthorizeView`, `AuthorizeRouteView` y las políticas del panel vienen con el framework; las pruebas usan bUnit 2.15.2 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11, las versiones fijadas en `Directory.Packages.props` de la raíz del repositorio de guías. El paso 2 de su `SALIDA.md` comprueba que no hay cambios del modelo sin migrar.
- **Resultado esperado, medido:** 145 pruebas en verde sin base (y 65 ignoradas, las de base) y 210 con base, 19 de ellas nuevas del panel; cuatro fallas provocadas (pasos 6, 7, 11 y 12); el recorrido con `curl` como navegador, con el nivel 1 y el 2 (pasos 10.1 a 10.3; el nivel 4 se prueba en el paso 5).
- **Dónde:** `Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/`, con su `README.md` y su `SALIDA.md` (corrida del 2026-12-09, y los pasos 15 a 17, del ingreso con la API detenida, del 2026-12-10), en la revisión `dbde341`.

Un límite de este paso, para no confundirse al mirar la pantalla: la lista y el detalle de tramos del panel todavía muestran los datos de ejemplo escritos en el panel (`Datos/DatosDeEjemplo.cs`), no los de la API. El tramo que se da de alta se ve en la API, no en la lista.

**Temas.** [T-N4.5.1 Ingreso y ruta protegida](#t-n4-5-1) · [T-N4.5.2 Vista por nivel](#t-n4-5-2)

<a id="t-n4-5-1"></a>
### T-N4.5.1 Ingreso y ruta protegida

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N4.12 (AC, construido; ver la [apertura](#u-n4-5)); EJ-N4.8 (E: código existente en el laboratorio público, salida del 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A decidir qué ve quien pide una página del panel que no le corresponde: sin sesión, la página de ingreso, con la dirección pedida para volver; con sesión y sin el nivel, el estado «sin permiso». Y a saber qué pieza lo resuelve en cada caso, porque en el panel de los ejemplos no es la que uno espera.

**Qué se necesita.** [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3) (la cookie, `LoginPath` y la página de ingreso) y [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4) (las políticas).

Una página protegida es una página que declara qué pide para abrirse: sesión, o una política. Blazor trae un componente para el enrutador, `AuthorizeRouteView`, que mira esa declaración antes de dibujar la página y, si no se cumple, dibuja otra cosa: el contenido de `NotAuthorized`. Pero el panel de los ejemplos dibuja sus páginas en el servidor, en cada pedido, y ahí el pedido lo atiende primero ASP.NET Core: la redirección a `LoginPath` o a `AccessDeniedPath` sale antes de que el enrutador exista, y por eso en este panel `NotAuthorized` no llega a actuar. Esta sección enseña las dos capas, cuál responde en cada modo y por qué conviene tener las dos bien escritas.

#### 2. Definición

**¿Qué ve quien llega a una página protegida sin haber ingresado?**

**Respuesta: la página de ingreso, a la que lo manda el servidor con la dirección que pidió, para volver a ella después de ingresar; el enrutador tiene su propia respuesta, `NotAuthorized`, pero en las páginas que se dibujan en el servidor no llega a actuar.**

Resuelve que nadie vea una pantalla a medio dibujar, ni datos, antes de saber quién es. En el panel hay dos piezas que pueden responder, y conviene distinguirlas:
- **El servidor (el *pipeline* de ASP.NET Core).** Es la cadena de piezas que atiende cada pedido HTTP ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10)). Cuando la página pide sesión y el pedido no trae cookie, el esquema de cookie responde con una redirección (un 302, «andá a esta otra dirección») a `LoginPath`, y agrega la dirección pedida en `ReturnUrl`. En EJ-N4.12, sin sesión, `/tramos/nuevo` responde «302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo» (`SALIDA.md`, paso 5). El cuerpo de esa respuesta no se midió en EJ-N4.12; en EJ-N4.8, la misma redirección del esquema de cookie llega con «Content-Length: 0» (parte 4).
- **El enrutador.** Es el componente de Blazor que elige qué página dibujar según la dirección (`Routes.razor`). Con `AuthorizeRouteView` en lugar de `RouteView`, antes de dibujar mira el `[Authorize]` de la página; si no se cumple, dibuja `NotAuthorized`. Microsoft Learn lo describe así: «The user fails an `[Authorize]` condition applied to the component. The markup of the `<NotAuthorized>` element is displayed», y si no se escribe nada, muestra «Not authorized.» (*ASP.NET Core Blazor authentication and authorization*, «Customize unauthorized content with the Router component»).

Cuál de las dos actúa depende del modo en que se dibuja la página. Las páginas del panel no llevan `@rendermode`: se dibujan en el servidor, en cada pedido, y se mandan como HTML; ese modo se llama **SSR estático** (*static server-side rendering*). En ese modo, dice la misma página de Microsoft Learn, «Blazor router features that display `<NotAuthorized>` and `<NotFound>` content aren't operational during static server-side rendering (static SSR) because request processing is entirely handled by ASP.NET Core middleware pipeline request processing and Razor components aren't rendered at all for unauthorized or bad requests», y recomienda las técnicas del servidor, «such as configuring LoginPath». Lo midieron los dos ejemplos: en EJ-N4.12 y en EJ-N4.8 responde siempre el servidor (pasos 5 y 10.1 de EJ-N4.12; paso 3 de EJ-N4.8).

¿Cuándo actúa, entonces, `NotAuthorized`? Con el **ruteo interactivo**: cuando el enrutador corre en un circuito abierto con el navegador y resuelve él mismo cada navegación dentro del panel, sin un pedido nuevo al servidor. Se activa poniendo un modo interactivo en el componente `Routes`, dentro de `App.razor` (`<Routes @rendermode="InteractiveServer" />`), porque «Routable pages use the same render mode as the Router component that rendered the page», y entonces «If the app exhibits root-level interactivity, server-side ASP.NET Core request processing isn't involved after the initial static SSR, which means that the preceding Blazor features work as expected» (Microsoft Learn, *ASP.NET Core Blazor render modes*). La primera carga de cualquier página la sigue atendiendo el servidor. En EJ-N4.12, `App.razor` tiene `<Routes />`, sin modo: en este panel `NotAuthorized` no actúa, por construcción. Está escrito para el día que el panel active el ruteo interactivo, y se probó con bUnit, que dibuja el enrutador sin servidor (paso 5).

**Qué no es:** la autenticación del servidor. Quién es la persona lo decide la cookie que emite la API y verifica el esquema de cookie ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)); esta sección sólo decide qué se le muestra a quien no la trae. Tampoco es la regla del alta: una página protegida no impide que alguien llame a la API sin el panel ([T-N4.5.2](#t-n4-5-2)).

**Con sesión, ¿qué ve quien pide una página que su nivel no abre?**

**Respuesta: el estado «sin permiso», en una página propia a la que lo manda el servidor (`AccessDeniedPath`), y no la página de ingreso ni una de error.**

Resuelve que la persona entienda que sí ingresó y que lo que le falta es nivel, no clave. `AccessDeniedPath` es la dirección a la que el esquema de cookie manda cuando la autorización falla con una identidad válida: «The AccessDeniedPath property is used by the handler for the redirection target when handling ForbidAsync» (Microsoft Learn, *CookieAuthenticationOptions.AccessDeniedPath*). En EJ-N4.12 vale `/sin-permiso`, y el nivel 1 que escribe `/tramos/nuevo` recibe «302 http://localhost:5256/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo», sin cuerpo (`SALIDA.md`, paso 10.1); la página dice el nivel y qué hacer ([T-N4.5.2](#t-n4-5-2)). El enrutador, con ruteo interactivo, haría lo mismo por su lado: su `NotAuthorized` distingue a quien no ingresó (lo manda a ingresar) de quien ingresó sin el nivel (le dibuja «sin permiso»). **Qué no es:** el 403 de la API. El 403 es la respuesta de un servicio a un programa; `AccessDeniedPath` es la pantalla que ve una persona. Tampoco es una página de error: el laboratorio de EJ-N4.8 tiene `AccessDeniedPath = "/Error"` (`Program.cs:L26`, leído en el paso 1 de su `SALIDA.md`), que le diría a quien no tiene permiso que algo se rompió.

**Y después de ingresar, ¿adónde vuelve la persona, sin que un enlace armado por otro la lleve fuera del panel?**

**Respuesta: a la dirección que pidió, si es una ruta local del panel; si no, al inicio.**

Resuelve que el ingreso no corte la tarea: quien abrió un enlace a un tramo vuelve a ese tramo. La dirección viaja en `ReturnUrl` y la página de ingreso la guarda en un campo oculto del formulario. Sólo se acepta una ruta local porque, si no, un enlace armado por otro podría mandar a la persona, ya con sesión, a otro sitio. EJ-N4.8 lo mide: con `returnurl` `/HolaMundo` vuelve a `/HolaMundo`; con `https://otro.sitio/` y con `//otro.sitio/`, a `/` (paso 4). En el panel de los ejemplos la comprobación es `DestinoLocal`, de [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3), con su prueba. **Qué no es:** la protección de la página. La vuelta es comodidad; si la dirección a la que vuelve pide un nivel que la cuenta no tiene, se repite lo de arriba.

El artefacto que deja la sección es el par de respuestas del panel a una página protegida (a ingresar, a «sin permiso»), configurado en el servidor y en el enrutador. La sección siguiente usa la segunda para decidir qué se dibuja dentro de una página que sí se abre.

```mermaid
flowchart TD
    Pedido["La persona pide /tramos/nuevo"] --> Cookie{"¿Trae la cookie de sesión?"}
    Cookie -->|"No"| Ingreso["302 a LoginPath<br/>/ingreso?ReturnUrl=/tramos/nuevo"]
    Cookie -->|"Sí"| Politica{"¿Cumple la política<br/>que declara la página?"}
    Politica -->|"No"| SinPermiso["302 a AccessDeniedPath<br/>/sin-permiso"]
    Politica -->|"Sí"| Enrutador["El enrutador dibuja la página"]
    Enrutador --> Api["Al enviar, el panel llama a la API,<br/>que vuelve a decidir"]
    Nota["En SSR estático responde el servidor;<br/>NotAuthorized del enrutador actúa sólo<br/>con ruteo interactivo (Routes con @rendermode)"] -.-> Enrutador
```

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Quien no ingresó va a ingresar y vuelve al tramo que pidió; el nivel 1 que escribe la dirección del alta ve «sin permiso» | C2: en el panel Blazor Server la página la decide el servidor; en un cliente que corre en el dispositivo, como una app MAUI, la decisión de la pantalla se puede saltear, y sólo vale la de la API (ver la parte 2 de [T-N4.5.2](#t-n4-5-2)) |
| E2 | Lo mismo para el alta del bacheo: su endpoint y su página están en EJ-N4.11 ([U-N4.3](#u-n4-3)), sin niveles; la ruta protegida llega cuando las dos ramas de la cadena se unan | — |
| E3 | No aplica: el técnico QGIS trabaja contra la base, no por el panel (`Caso-De-Estudio.md` §6) | — |
| E4 a E7 | No aplica: ninguno depende de qué se muestra a quien no ingresó (E5 es de la guía 7) | — |

En C1 no hay diferencia de resultado: con B, el practicante escribe las dos respuestas a partir del criterio 4 de HC-7 y de la fila «sin permiso» del inventario de estados; con C, esas dos respuestas tienen que estar en la especificación de la pantalla, porque un agente que no las recibe deja la que trae la plantilla, «Not authorized.».

#### 4. Ejemplos concretos

**EJ-N4.12 (AC, construido; ver la [apertura](#u-n4-5)).** Esta sección usa el `Program.cs` del panel, el enrutador, el componente que manda a ingresar y las pruebas del enrutador. Precondiciones: las de la apertura. Resultado esperado: sin sesión, 302 a `/ingreso?ReturnUrl=…`; el nivel 1 en `/tramos/nuevo`, 302 a `/sin-permiso?ReturnUrl=…`; los niveles 2 y 4, el formulario; con bUnit, el enrutador dibuja «sin permiso» al nivel 1 y manda a ingresar a quien no tiene sesión. Dónde: `Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/`, `SALIDA.md` (pasos 5, 6 y 10.1), en la revisión `dbde341`.

**`src/EJ-N4.12.Tramos.Panel/Program.cs`** (entero, en el repositorio de guías; aquí, las líneas 24 a 36). Respecto de EJ-N3.11 cambian dos cosas: `AccessDeniedPath` (línea 26) y el bloque de autorización, que ahora registra, además de la política de respaldo, las dos políticas de la API con los roles de `Contracts` (líneas 32 a 35). El reenvío de la cookie a la API es el de [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3).

```csharp
// …
        opciones.Cookie.Name = Sesion.Cookie;
        opciones.LoginPath = "/ingreso";          // sin sesión, el panel manda a la persona a ingresar
        opciones.AccessDeniedPath = "/sin-permiso"; // con sesión y sin el nivel que pide la página: el estado «sin permiso»
    });

// Todo el panel pide sesión, salvo lo que se marca público a propósito: la página de ingreso y las hojas de estilo.
// Las dos políticas son las de la API, con los mismos roles (Contracts): el panel las usa para decidir qué dibuja y
// qué página abre a cada nivel. No protegen los datos: eso lo hace la API, que vuelve a decidir en cada pedido.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Lectura, politica => politica.RequireRole(Politicas.QuienesLeen))
    .AddPolicy(Politicas.AltaYModificacion, politica => politica.RequireRole(Politicas.QuienesCargan));
builder.Services.AddCascadingAuthenticationState();   // los componentes saben quién ingresó
// … (el resto, en el archivo)
```

**`src/EJ-N4.12.Tramos.Panel/Components/Routes.razor`**, completo. En EJ-N3.11 el enrutador usaba `RouteView`, que no mira el `[Authorize]` de la página. Su `NotAuthorized` no actúa en este panel, sin ruteo interactivo (parte 2), pero queda escrito y probado.

```razor
<Router AppAssembly="typeof(Program).Assembly" NotFoundPage="typeof(Pages.NotFound)">
    <Found Context="routeData">
        @* AuthorizeRouteView mira el [Authorize] de la página antes de dibujarla. NotAuthorized es lo que dibuja el
           enrutador cuando no se cumple: sin sesión, ir a ingresar; con sesión y sin el nivel, el estado «sin permiso».
           En este panel las páginas se dibujan en el servidor (SSR estático), y ahí responde antes el pipeline de
           ASP.NET Core: LoginPath y AccessDeniedPath, en Program.cs. NotAuthorized actúa en el ruteo interactivo. *@
        <AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)">
            <NotAuthorized>
                @if (context.User.Identity?.IsAuthenticated != true)
                {
                    <IrAlIngreso />
                }
                else
                {
                    <SinPermiso />
                }
            </NotAuthorized>
        </AuthorizeRouteView>
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```

**`src/EJ-N4.12.Tramos.Panel/Components/Estados/IrAlIngreso.razor`**, completo. Lleva la dirección pedida, como hace el servidor, para que las dos capas manden al mismo lugar.

```razor
@inject NavigationManager Nav

@* Sin sesión no hay nada que mostrar: se va a ingresar, con la página pedida para volver después. *@

@code {
    protected override void OnInitialized()
    {
        var pedida = "/" + Nav.ToBaseRelativePath(Nav.Uri);
        Nav.NavigateTo($"ingreso?ReturnUrl={Uri.EscapeDataString(pedida)}", forceLoad: true);
    }
}
```

`_Imports.razor` suma tres `@using`: `Microsoft.AspNetCore.Authorization`, `Microsoft.AspNetCore.Components.Authorization` y `Tramos.Panel.Components.Estados`. `SinPermiso.razor` está en [T-N4.5.2](#t-n4-5-2), parte 4.

**`tests/EJ-N4.12.Tramos.Panel.Tests/RutaProtegidaTests.cs`**, completo. bUnit ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2), en la guía 2) dibuja componentes de Blazor dentro de una prueba, sin servidor; su autorización es de prueba: la cuenta cumple las políticas que la prueba le dice. Por eso estas pruebas miran lo que decide el enrutador solo.

```csharp
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Components;

namespace Tramos.Panel.Tests;

/// <summary>
/// Lo que dibuja el enrutador (AuthorizeRouteView) cuando la página pide una política que la cuenta no cumple: el
/// contenido de NotAuthorized. Con bUnit no hay pipeline de ASP.NET Core, así que se ve lo que el enrutador decide
/// solo, como en el ruteo interactivo. Con el servidor de verdad responde antes AccessDeniedPath (VistaPorNivelTests).
/// La autorización de bUnit es de prueba: la cuenta cumple las políticas que se le dicen.
/// </summary>
public class RutaProtegidaTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        ctx.Services.AddSingleton<AntiforgeryStateProvider, TokenDePrueba>();
        ctx.Services.AddHttpClient();
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<Routes> Ir(string ruta)
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo(ruta);
        return ctx.Render<Routes>();
    }

    [Test]
    public void Con_sesion_y_sin_la_politica_el_enrutador_dibuja_sin_permiso()
    {
        ctx.AddAuthorization().SetAuthorized("consulta").SetRoles(Niveles.Consulta).SetPolicies(Politicas.Lectura);

        var cut = Ir("tramos/nuevo");

        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · Consulta -> #sin-permiso: {(cut.FindAll("#sin-permiso").Count == 1 ? "sí" : "no")}; formulario del alta: {(cut.FindAll("#codigo").Count == 1 ? "sí" : "no")}");
        Assert.That(cut.FindAll("#sin-permiso"), Has.Count.EqualTo(1));
        Assert.That(cut.FindAll("#codigo"), Is.Empty, "el formulario del alta no se dibuja");
    }

    [Test]
    public void Con_la_politica_el_enrutador_dibuja_el_formulario()
    {
        ctx.AddAuthorization().SetAuthorized("carga").SetRoles(Niveles.Carga)
            .SetPolicies(Politicas.Lectura, Politicas.AltaYModificacion);

        var cut = Ir("tramos/nuevo");

        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · Carga -> #sin-permiso: {(cut.FindAll("#sin-permiso").Count == 1 ? "sí" : "no")}; formulario del alta: {(cut.FindAll("#codigo").Count == 1 ? "sí" : "no")}");
        Assert.That(cut.FindAll("#sin-permiso"), Is.Empty);
        Assert.That(cut.FindAll("#codigo"), Has.Count.EqualTo(1));
    }

    [Test]
    public void Sin_sesion_el_enrutador_manda_a_ingresar()
    {
        ctx.AddAuthorization();   // sin SetAuthorized: nadie ingresó

        Ir("tramos/nuevo");

        var destino = ctx.Services.GetRequiredService<NavigationManager>().Uri;
        NUnit.Framework.TestContext.Out.WriteLine($"tramos/nuevo · sin sesión -> {destino}");
        Assert.That(destino, Does.EndWith("/ingreso?ReturnUrl=%2Ftramos%2Fnuevo"));
    }

    private sealed class TokenDePrueba : AntiforgeryStateProvider
    {
        public override AntiforgeryRequestToken? GetAntiforgeryToken() =>
            new("token-de-prueba", "__RequestVerificationToken");
    }
}
```

Lo que imprimieron, junto con las pruebas del servidor de [T-N4.5.2](#t-n4-5-2) (`SALIDA.md`, paso 5, recortado a esta sección):

```text
tramos/nuevo · Consulta -> #sin-permiso: sí; formulario del alta: no
tramos/nuevo · Carga -> #sin-permiso: no; formulario del alta: sí
tramos/nuevo · sin sesión -> http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
GET /tramos/nuevo · Consulta -> 302 http://localhost/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo
GET /tramos/nuevo · sin sesión -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
```

Las líneas que empiezan con `tramos/nuevo` son de bUnit: el enrutador decide. Las que empiezan con `GET` piden la página al panel de verdad, dentro de la prueba: responde el servidor, con un 302, antes de que el enrutador dibuje nada (para el nivel 1, la prueba comprueba además que el cuerpo llega vacío).

**Falla provocada: la página del alta sin su política** (paso 6). Se borra la línea `@attribute [Authorize(Policy = Politicas.AltaYModificacion)]` de `AltaDeTramo.razor`. Las órdenes, dentro del contenedor del SDK (`SALIDA.md`, paso 6):

```bash
sed -i '/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
dotnet build tests/EJ-N4.12.Tramos.Panel.Tests -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
dotnet test tests/EJ-N4.12.Tramos.Panel.Tests --no-build --filter 'FullyQualifiedName~VistaPorNivelTests|FullyQualifiedName~RutaProtegidaTests' --logger 'console;verbosity=normal' 2>&1 | grep -E 'GET |tramos/nuevo|Failed |Passed!|Failed!|Expected|But was|Error Message' | grep -v 'https port'
```

Compila sin avisos, y cuatro pruebas se ponen en rojo. Extracto de la salida, con las líneas en el orden de la corrida (la salida completa, en el paso 6 de `SALIDA.md`):

```text
GET /tramos/nuevo · Consulta -> 200 
  Failed Con_sesion_y_sin_la_politica_el_enrutador_dibuja_sin_permiso [32 ms]
  Error Message:
  Expected: property Count equal to 1
  But was:  0
  Failed Sin_sesion_el_enrutador_manda_a_ingresar [2 ms]
  Error Message:
  Expected: String ending with "/ingreso?ReturnUrl=%2Ftramos%2Fnuevo"
  But was:  "http://localhost/tramos/nuevo"
  Failed El_nivel_1_que_escribe_la_direccion_del_alta_va_a_sin_permiso [15 ms]
  Error Message:
  Expected: 302
  But was:  200
GET /tramos/nuevo · sin sesión -> 302 http://localhost/ingreso?ReturnUrl=%2Ftramos%2Fnuevo
sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 200 
  Failed Una_cuenta_sin_rol_lee_pero_no_ve_el_alta [3 ms]
  Error Message:
  Expected: 302
  But was:  200
```

Se lee así: `AuthorizeRouteView` sólo hace cumplir lo que la página declara; sin la marca, el nivel 1 y una cuenta sin rol abren el formulario (200). Sin sesión, el servidor sigue mandando a ingresar («GET /tramos/nuevo · sin sesión -> 302 …/ingreso…», en la misma corrida), porque eso lo cubre la política de respaldo; el enrutador solo, en bUnit, ya no. Y la lista sigue sin el botón para el nivel 1: la vista no se enteró de que la página quedó abierta. Qué pasa si el nivel 1 envía ese formulario está en [T-N4.5.2](#t-n4-5-2).

**El ingreso con la API detenida** (pasos 16 y 17 de `SALIDA.md`, corrida del 2026-12-10). El panel no verifica la clave: la manda a la API. Si la API no contesta, `PostAsJsonAsync` lanza `HttpRequestException`, y sin atraparla el panel respondía 500. **`src/EJ-N4.12.Tramos.Panel/Cuentas/EndpointsDeSesion.cs`**, sólo el punto de ingreso, líneas 19 a 46, que es lo que cambió; la página de ingreso suma el estado `sin-api`, con su aviso.

```csharp
        app.MapPost("/cuenta/ingreso", async (HttpContext http, [FromForm] string? usuario, [FromForm] string? clave,
            [FromForm] string? returnUrl, IHttpClientFactory clientes) =>
        {
            var api = clientes.CreateClient(ApiDeTramos.Nombre);
            try
            {
                using var respuesta = await api.PostAsJsonAsync("api/cuentas/ingreso",
                    new IngresoRequest(usuario ?? "", clave ?? ""));

                if (respuesta.StatusCode != HttpStatusCode.NoContent
                    || !respuesta.Headers.TryGetValues("Set-Cookie", out var cookies))
                    return Results.Redirect($"/ingreso?estado=rechazado&ReturnUrl={Uri.EscapeDataString(DestinoLocal(returnUrl))}");

                // La API la arma en un pedido HTTP (loopback), y por eso sin Secure. Si el navegador llegó por HTTPS,
                // el panel se lo pone: así la cookie no viaja nunca por HTTP.
                foreach (var cookie in cookies)
                    http.Response.Headers.Append("Set-Cookie",
                        http.Request.IsHttps && !cookie.Contains("; secure", StringComparison.OrdinalIgnoreCase)
                            ? cookie + "; secure"
                            : cookie);
                return Results.Redirect(DestinoLocal(returnUrl));
            }
            catch (HttpRequestException)
            {
                // Sin la API, nadie puede verificar la clave: la persona vuelve a la página de ingreso con un aviso,
                // y no a una página de error (sin este catch, el panel respondía 500).
                return Results.Redirect($"/ingreso?estado=sin-api&ReturnUrl={Uri.EscapeDataString(DestinoLocal(returnUrl))}");
            }
```

Con la API detenida, el ingreso de `carga` vuelve a la página de ingreso con el aviso:

```text
$ curl -s -o /dev/null -w "API 5071: %{http_code}\n" http://localhost:5071/capas
API 5071: 000
[rc=7]
$ ingresar
HTTP/1.1 302 Found
Location: /ingreso?estado=sin-api&ReturnUrl=%2Ftramos
[rc=0]
$ curl -s 'http://localhost:5256/ingreso?estado=sin-api&ReturnUrl=%2Ftramos' | grep -oE '<p class="msg-state"[^>]*>[^<]*' | acentos
<p class="msg-state" role="alert">El panel no pudo comunicarse con el sistema. Probá de nuevo en unos minutos.
[rc=0]
```

La falla provocada (paso 17) vuelve al archivo de antes, sin el `try`: el mismo ingreso da `HTTP/1.1 500 Internal Server Error`, y el registro del panel, `System.Net.Http.HttpRequestException: Connection refused`. `ingresar` es una función del guion de la corrida: pide el token del formulario y manda el POST a `/cuenta/ingreso` con `curl`, como en el paso 10.1.

**EJ-N4.8 (E: código existente en el laboratorio público, salida del 2026-12-09).** Demuestra el ingreso y la ruta protegida de una aplicación Blazor con cookie, tal como está en el laboratorio: `[Authorize]` en las páginas, `AuthorizeRouteView` con un `NotAuthorized` que manda a `/login?estado=sesion-requerida`, y la página de ingreso que guarda `returnurl`. Precondiciones: el SDK de .NET 10 y un clon limpio del laboratorio, sin base. Resultado esperado: sin sesión, la página de ingreso por un 302 del servidor; después de ingresar, la vuelta a la dirección pedida si es local. Dónde: el laboratorio público [Lab-E2E.WebBlazor, en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d): el enrutador en [`src/WebBlazor.Login/Components/Routes.razor`, L3-L13](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/src/WebBlazor.Login/Components/Routes.razor#L3-L13) y la página en [`Components/Pages/Account/Login.razor`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/blob/1f02f402054f8b256489e875e10879852dcfc16d/src/WebBlazor.Login/Components/Pages/Account/Login.razor) (los dos, sin cambios desde `946d023`, 2026-09-18); la salida, en `Ejemplos/01-Clean/EJ-N4.8-Ingreso-Y-Ruta-Protegida/SALIDA.md`, en la revisión `73a6603`. No se copia: se cita. Su credencial está escrita en el código: es el «malo» de EJ-N3.8 ([T-N3.3.2](Arquitectura-NET-Clean-3-API.md#t-n3-3-2)), y aquí sólo se usa para ingresar.

Lo que mostró la corrida, con `curl` como navegador (pasos 3 y 4):

```text
$ curl -s -i http://localhost:5300/HolaMundo | grep -E '^(HTTP|Location|Content-Length)'
HTTP/1.1 302 Found
Content-Length: 0
Location: http://localhost:5300/login?returnurl=%2FHolaMundo
[rc=0]
```

El 302 lo arma el servidor, con `LoginPath` y `ReturnUrlParameter = "returnurl"`, no el `NotAuthorized` del enrutador, que mandaría a `?estado=sesion-requerida`. El ejemplo deja ver un detalle de diseño: las dos capas mandan a lugares distintos, y la del enrutador no lleva la dirección pedida (`Routes.razor:L8`, leída en el paso 1; no se vio actuar). Si el laboratorio activara el ruteo interactivo, esa capa respondería en las navegaciones dentro de la aplicación ya cargada, y la persona no volvería a la página que pidió. Por eso en EJ-N4.12 `IrAlIngreso` arma la misma dirección que el servidor.

#### 5. Preguntas guía

- En tu panel, ¿qué pieza responde a quien pide una página protegida sin sesión: el servidor o el enrutador? ¿En qué modo se dibuja esa página?
  *Pista:* las dos piezas y los dos modos del primer bloque de [T-N4.5.1, parte 2](#t-n4-5-1).
- ¿Las dos capas mandan al mismo lugar, con la dirección pedida? Si no, ¿qué ve la persona en cada modo?
  *Pista:* el primer bloque de [T-N4.5.1, parte 2](#t-n4-5-1) y `IrAlIngreso.razor` en la parte 4; EJ-N4.8, al final de la parte 4, es un caso en que no coinciden.
- Con sesión y sin el nivel, ¿la persona ve «sin permiso», la página de ingreso o una página de error? ¿Qué prueba lo afirma?
  *Pista:* el segundo bloque de [T-N4.5.1, parte 2](#t-n4-5-1) y lo que imprimieron las pruebas en la parte 4.
- ¿Qué prueba se pone en rojo si alguien borra el `[Authorize]` de una página que escribe?
  *Pista:* la falla provocada del paso 6, en [T-N4.5.1, parte 4](#t-n4-5-1).
- ¿Cuándo no aplica? En una página pública a propósito (la de ingreso, las hojas de estilo), que se marca con `AllowAnonymous` y queda fuera de la política de respaldo.
  *Pista:* los comentarios del `Program.cs` del panel en [T-N4.5.1, parte 4](#t-n4-5-1), y la política de respaldo en [U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `RouteView` sin autorización, y cada página pregunta adentro si hay sesión | `AuthorizeRouteView` y cada página declara su política con `[Authorize]` |
| `NotAuthorized` vacío: la persona lee «Not authorized.» | `NotAuthorized` distingue sin sesión (a ingresar) de sin nivel («sin permiso») |
| `AccessDeniedPath` a una página de error, o sin configurar | `AccessDeniedPath` a la página «sin permiso», que dice el nivel y qué hacer |
| El enrutador manda a ingresar sin la dirección pedida, y el servidor con ella | Las dos capas mandan al mismo lugar, con `ReturnUrl` |
| Probar la ruta protegida sólo con bUnit | Probar también la respuesta del servidor (302, a dónde, sin cuerpo), que es la que ve la persona en SSR estático |

**Antipatrones.** Confiar en `NotAuthorized` en un panel con páginas en SSR estático: no se ve nunca. Volver a cualquier `ReturnUrl` sin comprobar que sea local. Dejar una página que escribe sin `[Authorize]` porque «el botón no aparece».

**Puntos clave.**
- Una página protegida declara qué pide; `AuthorizeRouteView` lo hace cumplir en el enrutador, y el esquema de cookie en el servidor.
- En SSR estático responde el servidor: `LoginPath` sin sesión y `AccessDeniedPath` sin nivel. `NotAuthorized` actúa sólo con ruteo interactivo (`<Routes @rendermode=…>`), después de la primera carga.
- Sin sesión, a ingresar con la dirección pedida; con sesión y sin nivel, «sin permiso». Nunca una página de error.
- Después de ingresar se vuelve a la dirección pedida sólo si es local.
- Proteger la página no protege los datos: la API se puede llamar sin el panel ([T-N4.5.2](#t-n4-5-2)).

#### 7. Anexo

**Plantilla comentada de las dos respuestas.** Sin archivo propio: son dos lugares del panel.

```csharp
// Program.cs del panel
.AddCookie(esquema, opciones =>
{
    opciones.LoginPath = "/ingreso";            // ¿Adónde va quien no ingresó? ¿Esa página es pública?
    opciones.AccessDeniedPath = "/sin-permiso"; // ¿Adónde va quien ingresó y no tiene el nivel? ¿Qué le dice?
});
```

```razor
@* Routes.razor *@
<AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)">
    <NotAuthorized>
        @* ¿Distingue sin sesión de sin nivel? ¿Manda al mismo lugar que el servidor, con la dirección pedida? *@
    </NotAuthorized>
</AuthorizeRouteView>
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `LoginPath` | ¿Adónde va quien no ingresó, y vuelve después a la página que pidió? |
| `AccessDeniedPath` | ¿Qué ve quien ingresó sin el nivel? ¿Le dice qué puede hacer y a quién pedir más? |
| `[Authorize(Policy = …)]` en la página | ¿Qué política pide esta página? ¿Es la misma que pide la API para la operación? |
| `NotAuthorized` | ¿Qué dibuja el enrutador cuando la página se abre en el ruteo interactivo? |
| Vuelta | ¿Se comprueba que la dirección de vuelta sea local? |

**Lista de verificación.**
- [ ] El enrutador usa `AuthorizeRouteView`.
- [ ] Toda página que escribe declara su política con `[Authorize(Policy = …)]`.
- [ ] `LoginPath` y `AccessDeniedPath` están configurados, y `AccessDeniedPath` lleva a «sin permiso».
- [ ] `NotAuthorized` distingue sin sesión de sin nivel, y manda al mismo lugar que el servidor.
- [ ] Hay una prueba de la respuesta del servidor (302 y destino) para sin sesión y para sin nivel.
- [ ] La vuelta después de ingresar sólo acepta rutas locales.

**Fuentes.** [Microsoft Learn, *ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0), «Customize unauthorized content with the Router component» y «`AuthorizeView` component» (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *ASP.NET Core Blazor render modes*](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0), «Apply a render mode to a component definition» y «Static server-side rendering (static SSR)» (actualizada el 2026-12-02; consultada el 2026-12-09); [Microsoft Learn, *CookieAuthenticationOptions.AccessDeniedPath*](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.cookies.cookieauthenticationoptions.accessdeniedpath?view=aspnetcore-10.0) (actualizada el 2026-04-15; consultada el 2026-12-09); [Lab-E2E.WebBlazor en `1f02f40`](https://github.com/hdcm-dev/Lab-E2E.WebBlazor/tree/1f02f402054f8b256489e875e10879852dcfc16d) (consultado el 2026-12-09); `Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/` y `Ejemplos/01-Clean/EJ-N4.8-Ingreso-Y-Ruta-Protegida/` (2026-12-09).

<a id="t-n4-5-2"></a>
### T-N4.5.2 Vista por nivel

Marca PPS: esencial · Escenarios: E1 · Ejemplos: EJ-N4.12 (ver la [apertura](#u-n4-5))

#### 1. Resumen ejecutivo

**Qué se aprende.** A mostrar a cada nivel sólo las acciones que la API le va a permitir, con las políticas de la API (el mismo nombre y los mismos roles); a mostrar el estado «sin permiso» cuando la persona igual llega a una acción que no le corresponde; y a explicar, con una medida, por qué nada de eso protege los datos.

**Qué se necesita.** [T-N4.5.1](#t-n4-5-1), [T-N4.2.2](#t-n4-2-2) (el inventario de estados) y las políticas de [T-N3.4.3](Arquitectura-NET-Clean-3-API.md#t-n3-4-3).

Una pantalla que muestra un botón que después da 403 confunde a la persona: le ofrece algo que no puede hacer. Una pantalla que lo oculta es más clara, y eso es todo lo que hace: sirve a la persona, no a la seguridad. El Plan de Trabajo de la PPS lo pide con todas las letras, «Autorización siempre en el servidor», y en la misma línea anota el defecto del sistema de referencia que motiva la regla: muestra acciones deshabilitadas que igual se ejecutan. EJ-N4.12 mide las dos mitades: la pantalla que refleja bien y la API que decide.

#### 2. Definición

**¿Cómo refleja la pantalla lo que el servidor ya permite a cada nivel?**

**Respuesta: dibujando cada acción sólo para quien cumple la política que la API exige para esa operación, con el mismo nombre y los mismos roles, y mostrando a los demás que la pantalla es de sólo consulta.**

Resuelve que nadie vea una acción que va a ser rechazada. En Blazor, el componente `AuthorizeView` «selectively displays UI content depending on whether the user is authorized» (Microsoft Learn, «`AuthorizeView` component»), y acepta una política: `<AuthorizeView Policy="…">`, con un bloque `Authorized` para quien la cumple y otro `NotAuthorized` para quien no. La clave está en **cuál** política: la que la API pide para la operación. En EJ-N4.12 el botón «Nuevo tramo» va dentro de `AuthorizeView Policy="@Politicas.AltaYModificacion"`, el nombre de la política que la API pone en `POST /api/tramos`, con los mismos roles, leídos de `Contracts`. Si el panel tuviera su propia lista de niveles, el día que una cambie y la otra no la vista mentiría; lo que se cumple, igual, es lo de la API. Un límite, declarado: el nombre y los roles vienen de `Contracts`, pero la regla se escribe en las dos aplicaciones, una vez en el `Program.cs` del panel (parte 4 de [T-N4.5.1](#t-n4-5-1)) y otra en el de la API ([U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)). Si la API sumara un requisito a la política, la vista mentiría igual. Juntarlas en una sola extensión compartida, en `Contracts`, lo evitaría; es criterio de esta guía y en EJ-N4.12 no se construyó. El rol llega en la cookie que emitió la API ([U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)), y el panel no lo vuelve a buscar. **Qué no es:** la autorización. El Plan la pone en el servidor: «usuarios del panel con el sistema de identidad de la plataforma y autorización en el servidor». La vista sólo la refleja.

**Si la pantalla esconde la acción, ¿qué impide que alguien la haga igual?**

**Respuesta: nada de la pantalla; lo impide la política de la API, que vuelve a decidir en cada pedido, venga del panel o no.**

Resuelve el error más caro de esta unidad: creer que lo oculto está protegido. Una persona con sesión de nivel 1 puede escribir la dirección de la página del alta, o llamar a la API con su cookie sin pasar por el panel. Microsoft Learn lo dice para el código que corre en el dispositivo: «authorization code executing on the client can't be trusted to absolutely enforce access rules or control the display of client-side content», y «client-side authentication checks can be bypassed because all client-side code can be modified by users» (*ASP.NET Core Blazor authentication and authorization*, introducción y «Client-side Blazor authentication»). En el panel Blazor Server el `AuthorizeView` corre en el servidor, pero la API sigue siendo una puerta aparte. EJ-N4.12 lo mide con la falla provocada del paso 12: con el panel intacto (el nivel 1 no ve el botón, y la página del alta lo manda a «sin permiso») y la política del alta borrada en la API, el nivel 1 llama a la API con su cookie y da de alta un tramo: «HTTP/1.1 201 Created». **Qué no es:** una regla de negocio en la pantalla. La guía de UX de Lab-Documentos llama antipatrón a «La regla de negocio disfrazada de interacción»: escrita sólo en la pantalla, «El día que aparezca una API, la regla no existirá del lado del servidor» (guía de UX de Lab-Documentos, en adelante `DOC-UX`). Aquí la API ya existe, y la falla del paso 12 es exactamente eso.

**¿Qué le dice la pantalla a quien ingresó pero su nivel no alcanza para lo que pidió?**

**Respuesta: el estado «sin permiso»: que su cuenta no tiene permiso para esa acción, qué puede hacer con su nivel y a quién pedir más; sin el código del error ni la regla que falló.**

Resuelve que la persona sepa que no se rompió nada y qué hacer. Es el mismo estado al que manda el servidor en [T-N4.5.1](#t-n4-5-1) (segunda pregunta); aquí importa qué dice. Es uno de los seis estados mínimos de una pantalla, «vacío, cargando, con datos, error recuperable, error no recuperable y sin permiso» (`DOC-UX`; [T-N4.2.2](#t-n4-2-2)), y la misma guía de UX, en su flujo de ejemplo, le pide «explicar quién autoriza y ofrecer solicitud» (`DOC-UX`). El de EJ-N4.12 cumple la primera mitad, porque dice a quién pedir el nivel, pero no la segunda: no ofrece pedirlo desde la pantalla. Es un límite del ejemplo. En EJ-N4.12 el estado sale de dos lugares: de la página adonde manda el servidor (`AccessDeniedPath`, [T-N4.5.1](#t-n4-5-1)) y de la respuesta de la API, cuando el alta vuelve con 403. En ese caso el panel no vuelve a mostrar el formulario, porque no hay nada que corregir. **Qué no es:** el rechazo de una regla. Un código de tramo repetido da 422, y el panel lo muestra dentro del formulario con lo escrito intacto ([U-N4.3](#u-n4-3)); la autorización no es validación de negocio. Tampoco es el vacío: «no hay tramos» y «no podés ver tramos» son estados distintos.

El artefacto que deja la sección es la vista por nivel de una pantalla: qué acción dibuja a cada nivel, con qué política, y qué dice el estado «sin permiso». Lo usa la guía de usuario por nivel ([H-1](#h-1)), que se construye en I5, y lo prueba celda por celda la guía 2 ([U-N5.3](../02-Pruebas/Pruebas.md#u-n5-3)), desde la API.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El nivel 1 ve la lista de tramos «sólo consulta» y sin el botón del alta; el nivel 2 ve el botón y da de alta por la API; si la API dice 403, el panel muestra «sin permiso» | C2: en Blazor Server la vista se decide en el servidor; en un cliente que corre en el dispositivo (la captura MAUI de la extensión opcional `X`; `Marco-De-Referencia.md` §3, C2) la vista se puede alterar, y la regla vale menos todavía si no está en la API. C3: el compromiso construye los niveles 1 y 2; el 3 no tiene rol en este paso |
| E2 | La misma vista para el alta del bacheo, con la misma política. El alta del bacheo está en EJ-N4.11 ([U-N4.3](#u-n4-3)), sin niveles; su vista por nivel llega cuando las dos ramas de la cadena se unan | — |
| E3 | No aplica: el técnico QGIS no usa el panel | — |
| E4 a E7 | No aplica: ninguno depende de qué acciones se muestran por nivel | — |

En C1, B frente a C: con B, la vista sale de leer la matriz nivel × operación columna por columna y poner cada acción dentro de su política; con C, la especificación de la pantalla tiene que nombrar la política de cada acción, y la falla del paso 12 sirve de prueba de aceptación: si la tarea sólo pide «ocultar el botón al nivel 1», el agente puede cumplirla con la API abierta.

#### 4. Ejemplos concretos

**EJ-N4.12 (ver la [apertura](#u-n4-5)).** Esta sección usa la lista con la vista por nivel, el estado «sin permiso» y su página, el nivel en el menú, la página del alta que pasa por la API y las pruebas de todo eso. Resultado esperado: el nivel 1 ve «sólo consulta» y no el botón, y en `/tramos/nuevo` va a «sin permiso»; los niveles 2 y 4 ven el botón y el formulario; con la API falsa, 201 da el acuse, 403 da «sin permiso» y 422 el motivo; de punta a punta, con la API de verdad, el nivel 1 recibe 403 de la API y el nivel 2 da de alta. Dónde: `Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/`, `SALIDA.md` (pasos 5, 7, 10, 11 y 12), en la revisión `dbde341`.

**`src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor`**, lo que cambia frente a EJ-N3.11 (la página completa, en su forma de EJ-N4.19, está en [T-N4.9.3](#t-n4-9-3)): en la cabecera, el botón deshabilitado que esperaba al ABM pasa a ser la acción del alta, dentro de `AuthorizeView`.

```razor
    <div class="head__actions">
        @* La vista por nivel: el botón se dibuja sólo para quien cumple la política del alta (niveles 2 y 4).
           Ocultarlo no protege nada: quien no lo ve puede escribir la dirección o llamar a la API. Lo que protege es
           la política, en la página del alta y, sobre todo, en la API. *@
        <AuthorizeView Policy="@Politicas.AltaYModificacion">
            <Authorized>
                <a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>
            </Authorized>
            <NotAuthorized>
                <span class="badge" id="solo-consulta">sólo consulta</span>
            </NotAuthorized>
        </AuthorizeView>
    </div>
```

**`src/EJ-N4.12.Tramos.Panel/Components/Estados/SinPermiso.razor`**, completo. Usa las clases del sistema de diseño V2 que ya trae el panel ([U-N4.9](#u-n4-9)); no suma CSS.

```razor
@* El estado «sin permiso»: la persona ingresó, pero su nivel no alcanza para lo que pidió. Dice qué puede hacer y a
   quién pedir más; no dice qué regla falló. Lo dibujan la página /sin-permiso (adonde manda el servidor), el
   enrutador (NotAuthorized) y el alta, cuando la API responde 403. *@

<div class="section-label">
    <h2>Sin permiso</h2>
    <span class="section-label__rule" aria-hidden="true"></span>
</div>

<p class="msg-state" id="sin-permiso" role="alert">
    Tu cuenta (@nivel) no tiene permiso para esta acción. Con el nivel de consulta se ve todo lo que muestra el
    panel, pero no se cargan ni se cambian datos. Si lo necesitás, pedile el nivel de carga a quien administra el panel.
</p>

<p><a href="@Volver">Volver a los tramos</a></p>

@code {
    /// <summary>Adónde lleva el enlace de vuelta.</summary>
    [Parameter]
    public string Volver { get; set; } = "tramos";

    [CascadingParameter]
    private Task<AuthenticationState>? EstadoDeSesion { get; set; }

    private string nivel = "";

    protected override async Task OnInitializedAsync()
    {
        if (EstadoDeSesion is not null)
            nivel = NivelDeLaSesion.Rotulo((await EstadoDeSesion).User);
    }
}
```

**`src/EJ-N4.12.Tramos.Panel/Components/Pages/SinPermisoPagina.razor`**, completo. Es la página de `AccessDeniedPath`; como no declara política, sólo pide sesión, por la política de respaldo.

```razor
@page "/sin-permiso"

@* Adonde manda el servidor (AccessDeniedPath) a quien pide una página que su nivel no abre. *@

<PageTitle>Sin permiso · Panel vial</PageTitle>

<nav class="crumb" aria-label="Miga de pan">
    <a href="">Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Sin permiso</span>
</nav>

<div class="head">
    <div>
        <h1>Sin <em>permiso</em></h1>
        <p>La página que pediste no está abierta para tu nivel.</p>
    </div>
</div>

<SinPermiso />
```

**`src/EJ-N4.12.Tramos.Panel/Cuentas/NivelDeLaSesion.cs`**, completo. Traduce el rol a un rótulo para la persona; no decide nada.

```csharp
using System.Security.Claims;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// El nivel de quien ingresó, para mostrarlo. Sale del rol que trae la cookie que emitió la API. Sirve para la vista,
/// no para decidir: lo que cada nivel puede hacer lo deciden las políticas.
/// </summary>
public static class NivelDeLaSesion
{
    public static string Rotulo(ClaimsPrincipal usuario) =>
        usuario.IsInRole(Niveles.Administrador) ? "nivel 4 · Administrador"
        : usuario.IsInRole(Niveles.Carga) ? "nivel 2 · Carga"
        : usuario.IsInRole(Niveles.Consulta) ? "nivel 1 · Consulta"
        : "sin nivel";
}
```

**`src/EJ-N4.12.Tramos.Panel/Components/Layout/Navegacion.razor`**, lo que cambia frente a EJ-N3.11 (el componente completo está en [T-N4.9.1](#t-n4-9-1), y lo que le sumó la sesión, en [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)): el menú de usuario muestra el nivel donde decía «Sesión del panel».

```razor
                        <div class="user-menu__name">@usuario</div>
                        @* El nivel, para que la persona sepa qué puede hacer. Sale del rol que trae la cookie. *@
                        <div class="user-menu__email" id="nivel">@nivel</div>
```

```csharp
    private string nivel = "";

    protected override async Task OnInitializedAsync()
    {
        if (EstadoDeSesion is not null)
        {
            var sesion = (await EstadoDeSesion).User;
            usuario = sesion.Identity?.Name ?? "";
            nivel = NivelDeLaSesion.Rotulo(sesion);
        }
    }
```

**`tests/EJ-N4.12.Tramos.Panel.Tests/NavegacionTests.cs`**, lo que cambia frente a EJ-N3.11: una prueba nueva, al final de la clase, que dibuja la barra con bUnit para cada nivel y lee el rótulo. `Dibujar` es el ayudante de la clase que ya estaba ([T-N4.9.1](#t-n4-9-1)).

```csharp
    [TestCase("consulta", "Consulta", "nivel 1 · Consulta")]
    [TestCase("carga", "Carga", "nivel 2 · Carga")]
    [TestCase("admin", "Administrador", "nivel 4 · Administrador")]
    public void El_menu_de_usuario_muestra_el_nivel(string usuario, string rol, string esperado)
    {
        ctx.AddAuthorization().SetAuthorized(usuario).SetRoles(rol);

        var cut = Dibujar();

        NUnit.Framework.TestContext.Out.WriteLine($"{usuario} ({rol}) -> {cut.Find("#nivel").TextContent.Trim()}");
        Assert.That(cut.Find("#nivel").TextContent.Trim(), Is.EqualTo(esperado));
    }
```

**`src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor`** (entero, en el repositorio de guías; aquí, el comienzo, con la política que pide la página). Es un alta mínima, sin errores por campo, que existe para medir el criterio 3 de HC-7: el formulario completo del alta, con cada estado, es el de [U-N4.2](#u-n4-2) y [U-N4.3](#u-n4-3) (EJ-N4.10 y EJ-N4.20), en otra rama de la cadena. Lo que importa aquí es el `switch`: el 403 de la API se convierte en el estado «sin permiso».

```razor
@page "/tramos/nuevo"
@attribute [Authorize(Policy = Politicas.AltaYModificacion)]
@using System.Text.Json
@inject IHttpClientFactory Clientes
@inject NavigationManager Nav

@* El alta del tramo desde el panel. La página pide la política del alta: a un nivel 1 el servidor ni se la dibuja
   (lo manda a /sin-permiso). Pero quien decide es la API: el panel le manda lo escrito con la cookie de la persona y
   muestra lo que ella responde. Si la API dice 403, el panel muestra «sin permiso», aunque haya dibujado el
   formulario. Sin @rendermode: el formulario viaja por POST y la respuesta se dibuja en el servidor. *@
@* … (el resto, en el archivo) *@
```

**`tests/EJ-N4.12.Tramos.Panel.Tests/VistaPorNivelTests.cs`** (entero, en el repositorio de guías; aquí, una de sus pruebas). Pide las páginas al panel de verdad, dentro de la prueba (`WebApplicationFactory`, la fábrica que levanta la aplicación en memoria; [U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)), con una cookie que lleva el rol, y mira lo que recibe el navegador: el código y el HTML. `SesionDePrueba`, que arma esa cookie, viene de EJ-N3.9 y cambia en este paso (va después de esta prueba).

```csharp
// …
/// <summary>
/// Qué dibuja el panel a cada nivel y qué páginas le abre, sin la API. Cada pedido lleva la cookie de una cuenta con
/// su rol. Lo que se mira es la respuesta del servidor: el estado y el HTML que recibe el navegador.
/// </summary>
// …

    [Test]
    public async Task El_nivel_1_que_escribe_la_direccion_del_alta_va_a_sin_permiso()
    {
        // Ocultar el botón no basta: la dirección se puede escribir. La página del alta pide su política, y el
        // servidor responde antes de dibujarla: la manda a AccessDeniedPath.
        var respuesta = await Pedir("/tramos/nuevo", "consulta", Niveles.Consulta);

        TestContext.Out.WriteLine($"GET /tramos/nuevo · Consulta -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.PathAndQuery, Is.EqualTo("/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo"));
        Assert.That(await respuesta.Content.ReadAsStringAsync(), Is.Empty, "el enrutador no llegó a dibujar nada");
    }

// … (el resto, en el archivo)
```

**`tests/EJ-N4.12.Tramos.Panel.Tests/SesionDePrueba.cs`**, completo. Frente a EJ-N3.11 cambian `Cookie` y `Ticket`: reciben los roles (`params string[] roles`) y el ticket lleva un `Claim` de rol por cada uno. Sin ese cambio, `Pedir("/tramos", usuario, rol)` no compila.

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

    /// <summary>La cookie de una cuenta con sus roles: el nivel viaja en la cookie como rol, igual que la emite la API.</summary>
    public static string Cookie(IServiceProvider servicios, string usuario, params string[] roles)
    {
        var opciones = servicios.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);
        return $"{Sesion.Cookie}={opciones.TicketDataFormat.Protect(Ticket(usuario, roles))}";
    }

    public static AuthenticationTicket Ticket(string usuario, params string[] roles) => new(
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, usuario), .. roles.Select(rol => new Claim(ClaimTypes.Role, rol))],
            IdentityConstants.ApplicationScheme)),
        IdentityConstants.ApplicationScheme);
}
```

**`tests/EJ-N4.12.Tramos.Panel.Tests/AltaDesdeElPanelTests.cs`** (entero, en el repositorio de guías; aquí, la prueba del 403). La prueba que importa es la del 403. Las otras tres, con la misma API falsa (un doble de prueba, [T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2): un manejador HTTP que responde lo que la prueba le dice y guarda el último pedido), miran la cookie y lo escrito que viajan a la API, el acuse del 201 y el rechazo del 422. `EnviarAlta` hace lo que haría el navegador: pide el formulario, toma la cookie antifalsificación y los campos ocultos, y lo envía. El campo oculto `__RequestVerificationToken` es el token antifalsificación que el servidor pone en cada formulario y comprueba cuando vuelve ([U-N3.3](Arquitectura-NET-Clean-3-API.md#u-n3-3)); en los recorridos con `curl` de más abajo aparece como `<token>`, porque cambia en cada corrida.

```csharp
// …
    [Test]
    public async Task Con_403_el_panel_muestra_sin_permiso_aunque_haya_dibujado_el_formulario()
    {
        // La cuenta entró al formulario (el panel la vio de nivel 2), pero quien decide es la API. Si responde 403,
        // el panel no dice «guardado» ni muestra un error técnico: muestra el estado «sin permiso».
        api.Responder(HttpStatusCode.Forbidden,
            """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403}""");

        var doc = await EnviarAlta("RN99990040");

        TestContext.Out.WriteLine($"API 403 -> #sin-permiso: {(doc.QuerySelector("#sin-permiso") is null ? "no" : "sí")}; formulario: {(doc.QuerySelector("form input[name=_handler]") is null ? "no" : "sí")}; acuse: {(doc.QuerySelector("#acuse") is null ? "no" : "sí")}");
        Assert.That(doc.QuerySelector("#sin-permiso"), Is.Not.Null);
        Assert.That(doc.QuerySelector("form input[name=_handler]"), Is.Null, "el formulario no vuelve: no hay nada que corregir");
        Assert.That(doc.QuerySelector("#acuse"), Is.Null);
    }

// … (el resto, en el archivo)
```

Lo que imprimieron las pruebas nuevas de esta sección (`SALIDA.md`, paso 5, recortado):

```text
API 201 -> Tramo RN99990040 guardado.
API 403 -> #sin-permiso: sí; formulario: no; acuse: no
API 422 -> Ya existe un tramo con el código RN99990040.; código: RN99990040
a la API: POST /api/tramos {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
consulta (Consulta) -> nivel 1 · Consulta
carga (Carga) -> nivel 2 · Carga
admin (Administrador) -> nivel 4 · Administrador
GET /tramos · Consulta -> 200; «Nuevo tramo»: no; «sólo consulta»: sí
GET /tramos · Carga -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
GET /tramos · Administrador -> 200; «Nuevo tramo»: sí; «sólo consulta»: no
sin rol: GET /tramos -> 200; GET /tramos/nuevo -> 302 /sin-permiso
```

**Falla provocada: la lista sin la vista por nivel** (paso 7). Se reemplaza el `AuthorizeView` por el botón solo. Una prueba en rojo: «GET /tramos · Consulta -> 200; «Nuevo tramo»: sí; «sólo consulta»: no». Pero la página del alta lo sigue mandando a «sin permiso» («GET /tramos/nuevo · Consulta -> 302 http://localhost/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo», en la misma corrida). El botón y la página son dos defensas distintas, y ninguna es la de la API. Las órdenes (`SALIDA.md`, paso 7):

```bash
sed -i -e '/<AuthorizeView Policy="@Politicas.AltaYModificacion">/,/<\/AuthorizeView>/c\        <a class="btn btn--primario" href="tramos/nuevo">Nuevo tramo</a>' src/EJ-N4.12.Tramos.Panel/Components/Pages/ListaDeTramos.razor
dotnet build tests/EJ-N4.12.Tramos.Panel.Tests -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
dotnet test tests/EJ-N4.12.Tramos.Panel.Tests --no-build --filter 'FullyQualifiedName~VistaPorNivelTests' --logger 'console;verbosity=normal' 2>&1 | grep -E 'GET |Failed |Passed!|Failed!|Expected|But was|Error Message' | grep -v 'https port'
```

**De punta a punta, con la API de verdad** (pasos 10 a 12). La API en `localhost:5071` y el panel en `localhost:5256`, la base sembrada con `sembrar.sql`, y `curl` como navegador, con un archivo de cookies por cuenta. Cómo se levanta, con las órdenes de la `SALIDA.md` (los contenedores, en «Qué se corrió»; después, los pasos 8, 9, 10 y 10.1); las claves van como `<clave>`, y `<token>` es el token antifalsificación del formulario de ingreso (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# paso 8, dentro del contenedor del SDK: la base de la aplicación, desde cero
dotnet ef database drop --force --context TramosDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build
dotnet ef database update --context TramosDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build
dotnet ef database update --context CuentasDbContext --project src/EJ-N4.12.Tramos.Infrastructure --startup-project src/EJ-N4.12.Tramos.WebAPI --no-build
# paso 9, en el equipo, desde la carpeta del ejemplo: el conjunto de ejemplo
docker run --rm --network container:ej-n4-12-pg -e PGPASSWORD=guias -v "$PWD/sembrar.sql":/sembrar.sql:ro postgis/postgis:18-3.7 psql -h localhost -U postgres -d tramos -v ON_ERROR_STOP=1 -f /sembrar.sql
# paso 10, dentro del contenedor del SDK: la API y el panel, desde lo compilado
(cd src/EJ-N4.12.Tramos.WebAPI && AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<clave> CuentasDeEjemplo__Clave=<clave> dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://localhost:5071) &
(cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
# paso 10.1: el ingreso de «consulta» deja su cookie en consulta.txt (para «carga», carga.txt)
curl -s -i -b consulta.txt -c consulta.txt --data-urlencode __RequestVerificationToken=<token> -d usuario=consulta --data-urlencode clave=<clave> -d returnUrl=/tramos http://localhost:5256/cuenta/ingreso | grep -E '^(HTTP|Location|Set-Cookie)'
```

Lo que dice cada paso:

- **10.1, `consulta` en el panel:** el menú dice «nivel 1 · Consulta»; la lista, «sólo consulta» y sin el botón; `/tramos/nuevo`, 302 a `/sin-permiso`, y la página dice el nivel y qué hacer.
- **10.2, `consulta` con la misma cookie, directo a la API:** lo que el botón oculto no impide intentar.

```text
$ curl -s -i -b consulta.txt -X POST -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos | grep -E '^(HTTP|Location)|^\{'
HTTP/1.1 403 Forbidden
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-88d01c6c46289d05dde666be586f5c62-1951520db9934c33-00"}
[rc=0]
```

  La lectura de la API con esa cookie sigue trayendo los dos tramos de `RN9999`: el nivel 1 ve y no modifica (criterios 1 y 2 de HC-7).
- **10.3, `carga` en el panel:** el menú dice «nivel 2 · Carga»; la lista trae el botón; el alta por el panel da «Tramo RN99990040 guardado.» y la API lo lista; la segunda vez, el rechazo de la regla, dentro del formulario: «Ya existe un tramo con el código RN99990040.».
- **11, falla provocada: la página del alta sin su política, con la API intacta.** El nivel 1 abre el formulario (200) y envía `RN99990050`. El panel muestra «sin permiso», porque la API respondió 403, y `RN99990050` no está en la API. Es el criterio 3 de HC-7 medido: aun con la pantalla rota, la negativa llega, porque el panel pasa por la API. En la orden, `<token>` es el token antifalsificación que trajo el formulario, que cambia en cada corrida. La falla se provoca y el panel se vuelve a levantar con estas órdenes (`SALIDA.md`, paso 11):

```bash
sed -i '/@attribute \[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.Panel/Components/Pages/AltaDeTramo.razor
dotnet build src/EJ-N4.12.Tramos.Panel -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
(cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
```

```text
$ curl -s -b consulta.txt -c consulta.txt -d _handler=alta-de-tramo --data-urlencode __RequestVerificationToken=<token> -d Pedido.Codigo=RN99990050 -d Pedido.Superficie=Pavimentada -d Pedido.ProgresivaOrigenKm=20 -d Pedido.ProgresivaDestinoKm=31.5 -w '\nHTTP %{http_code}\n' http://localhost:5256/tramos/nuevo | grep -oE 'id="(acuse|rechazo|sin-permiso)"[^>]*>[^<]*|HTTP [0-9]+' | sed -E 's/ +/ /g'
id="sin-permiso" role="alert">
HTTP 200
[rc=0]
```

- **12, falla provocada: el alta de la API sin su política, con el panel intacto.** Se borra `[Authorize(Policy = Politicas.AltaYModificacion)]` del alta en `TramosController.cs`, se compila y se levantan otra vez la API y el panel (`SALIDA.md`, paso 12):

```bash
sed -i '/\[Authorize(Policy = Politicas.AltaYModificacion)\]/d' src/EJ-N4.12.Tramos.WebAPI/Controllers/TramosController.cs
dotnet build EJ-N4.12-Consulta-Sin-Permiso.slnx -v q -nologo 2>&1 | grep -E 'Warning\(s\)|Error\(s\)'
(cd src/EJ-N4.12.Tramos.WebAPI && AdministradorInicial__Usuario=admin AdministradorInicial__Clave=<clave> CuentasDeEjemplo__Clave=<clave> dotnet bin/Debug/net10.0/Tramos.WebAPI.dll --urls http://localhost:5071) &
(cd src/EJ-N4.12.Tramos.Panel && Api__Direccion=http://localhost:5071/ dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://localhost:5256) &
```

  El panel sigue igual para el nivel 1 («sólo consulta», sin botón, `/tramos/nuevo` a `/sin-permiso`), pero con la misma cookie:

```text
$ curl -s -i -b consulta.txt -X POST -H 'Content-Type: application/json' -d '{"codigo":"RN99990060","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' http://localhost:5071/api/tramos | grep -E '^(HTTP|Location)|^\{'
HTTP/1.1 201 Created
Location: http://localhost:5071/api/tramos/5947af5f-1224-42b8-8ef1-0668425bcbe0
[rc=0]
$ curl -s -b consulta.txt 'http://localhost:5071/api/tramos?ruta=RN9999' | grep -oE '"codigo":"[A-Z0-9]+"'
"codigo":"RN99990020"
"codigo":"RN99990030"
"codigo":"RN99990040"
"codigo":"RN99990060"
[rc=0]
```

La pantalla no protegió nada. Comparados, los pasos 11 y 12 responden la pregunta del título: con la pantalla rota y la API intacta, el nivel 1 no escribe; con la pantalla perfecta y la API abierta, escribe. Cada falla se deshace con `cp`, y `cmp` confirma que el archivo volvió a ser el original (pasos 11 y 12); el paso 13 compila la solución así restaurada.

#### 5. Preguntas guía

- Para cada acción de tu pantalla, ¿qué política la dibuja? ¿Es la misma que la API pide para esa operación, leída del mismo lugar?
  *Pista:* el primer bloque de [T-N4.5.2, parte 2](#t-n4-5-2), `ListaDeTramos.razor` en la parte 4 y la tabla de la parte 7.
- ¿Qué ve un usuario de consulta en la pantalla del tramo? ¿Y qué pasa si llama a la API directamente con su cookie? ¿Qué prueba o qué recorrido lo muestra?
  *Pista:* el segundo bloque de [T-N4.5.2, parte 2](#t-n4-5-2) y los pasos 10.1, 10.2 y 12 de la parte 4.
- Si la API responde 403 a una acción que la pantalla dibujó, ¿qué ve la persona? ¿Lo confunde con un rechazo de regla (422)?
  *Pista:* `AltaDesdeElPanelTests.cs` y el paso 11 en [T-N4.5.2, parte 4](#t-n4-5-2); el rechazo de una regla, en el paso 10.3.
- ¿El estado «sin permiso» dice qué puede hacer la persona y a quién pedir más, sin el código del error?
  *Pista:* el tercer bloque de [T-N4.5.2, parte 2](#t-n4-5-2) y `SinPermiso.razor` en la parte 4.
- ¿Cuándo no aplica? En una pantalla que todos los niveles usan igual, como la consulta de tramos: no hay nada que ocultar, y alcanza con la política de lectura de la API.
  *Pista:* el primer bloque de [T-N4.5.2, parte 2](#t-n4-5-2) y la fila «Ver la lista» de la tabla de la parte 7.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| El botón está para todos y la API dice 403 al apretarlo | El botón se dibuja sólo para quien cumple la política del alta; los demás ven «sólo consulta» |
| El panel decide con su propia lista de niveles (`if (rol == "Carga")`) | El panel usa los nombres y los roles de las políticas de `Contracts`, los mismos que la API (la regla se escribe en las dos aplicaciones: límite declarado en la parte 2) |
| «Ocultamos el botón, así que está protegido», y la API sin política | La política está en la API, con su prueba del 403; la vista sólo la refleja |
| Un 403 de la API se muestra como «Error 403» o como rechazo dentro del formulario | El 403 se muestra como «sin permiso», con el nivel y a quién pedir más; el 422, como rechazo dentro del formulario |
| La página de un alta sin `[Authorize]`, porque el botón ya no aparece | La página lleva la misma política que el botón |
| El acuse «guardado» después de enviar, sin mirar la respuesta | El acuse sólo con 201 ([U-N4.3](#u-n4-3)) |

**Antipatrones.** Deshabilitar el botón en lugar de ocultarlo y dejar la acción viva: es el defecto que el Plan anota del sistema de referencia. Probar la vista sólo con el nivel que puede. Escribir la regla del nivel en la pantalla y no en la API. Una página que lee datos de la API protegida sólo por la política de respaldo: en EJ-N4.12 una cuenta sin rol abre la lista (paso 5, «sin rol: GET /tramos -> 200»), que todavía muestra datos de ejemplo; cuando la lista lea la API, conviene que pida `Lectura` como la API (criterio de esta guía).

**Puntos clave.**
- La vista por nivel sirve a la persona: le evita ver una acción que va a ser rechazada.
- Usa el nombre y los roles de la política de la API, leídos de `Contracts`; si se escribe aparte, tarde o temprano miente. En EJ-N4.12 la regla todavía se arma en las dos aplicaciones.
- No protege nada: con la pantalla perfecta y la API sin su política, el nivel 1 escribe (paso 12). Quien protege es la API.
- «Sin permiso» es un estado de la pantalla, distinto del rechazo de una regla (422) y del vacío; dice qué hacer y a quién pedir más.
- El criterio 3 de HC-7 se cumple porque el panel pasa por la API: aun con la página abierta por error, la negativa llega (paso 11).

#### 7. Anexo

**La tabla de la vista por nivel de una pantalla.** Sin archivo propio: se escribe junto al inventario de estados de la pantalla ([T-N4.2.2](#t-n4-2-2), parte 7). Esta es la de la lista de tramos de EJ-N4.12:

| Acción | Política (`Contracts`) | Nivel 1 | Nivel 2 y 4 | Qué protege de verdad |
| --- | --- | --- | --- | --- |
| Ver la lista | respaldo (sesión) | la ve, «sólo consulta» | la ve | la política `Lectura` de la API, cuando la lista la lea |
| Nuevo tramo (botón) | `AltaYModificacion` | no lo ve | lo ve | la política del alta de la API |
| `/tramos/nuevo` (página) | `AltaYModificacion` | «sin permiso» | el formulario | la política del alta de la API |

| Columna | Pregunta que la completa |
| --- | --- |
| Acción | ¿Qué puede hacer la persona en esta pantalla, incluida cada página a la que se llega escribiendo la dirección? |
| Política | ¿Qué política de `Contracts` pide la API para esa operación? |
| Una columna por nivel | ¿Qué ve cada nivel: la acción, nada, o la marca «sólo consulta»? |
| Qué protege de verdad | ¿Qué política de la API rechaza a quien no tiene el nivel, y qué prueba la pone en rojo si se borra? |

**Lista de verificación.**
- [ ] Cada acción que escribe está dentro de `AuthorizeView` con la política de la API para esa operación.
- [ ] La página de esa acción lleva la misma política en `[Authorize]`.
- [ ] El 403 de la API se muestra como «sin permiso», sin el formulario y sin el código crudo; el 422, como rechazo dentro del formulario.
- [ ] «Sin permiso» dice el nivel, qué puede hacer y a quién pedir más.
- [ ] Hay una prueba de la vista con el nivel que no puede, y la API tiene la suya del 403 ([U-N3.4](Arquitectura-NET-Clean-3-API.md#u-n3-4)).
- [ ] Ninguna lista de niveles está escrita en el panel: se leen de `Contracts`. Si la política se arma en las dos aplicaciones, está dicho como límite.

**Fuentes.** [Microsoft Learn, *ASP.NET Core Blazor authentication and authorization*](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0), introducción, «Client-side Blazor authentication» y «`AuthorizeView` component» (cita completa en [T-N4.5.1](#t-n4-5-1)); la guía de UX de Lab-Documentos (`DOC-UX`), [`UX-UI-y-Flujo-de-Usuario.md`](https://github.com/hdcm-dev/Lab-Documentos/blob/82b2fe1fdf1b067ce22261d7643d4b548c912e75/Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md), L103, L212 y L415, en `82b2fe1` (consultada el 2026-12-09); `01-Marco-De-Referencia/Caso-De-Estudio.md` §3 (HC-7) y §6 (la matriz); `Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/` (2026-12-09).

<a id="u-n4-6"></a>
## U-N4.6 Interop con JavaScript

Marca PPS: complementario

**Qué es.** Casi todo el panel se escribe en C#: Blazor arma la página y la actualiza sin que haga falta JavaScript. Pero hay cosas que sólo el navegador sabe hacer, como guardar un dato en la computadora de la persona o dibujar un mapa, y para eso hace falta un JavaScript. Esta unidad enseña a escribir ese JavaScript dentro del propio proyecto, a usarlo desde una página en C# sin colgar sus funciones del espacio global de la página y a soltarlo cuando la página se cierra. El Plan de Trabajo de la PPS lo pide para el mapa, que entra en el Bloque 1 (I6): «tres incrementos (1.º sin datos espaciales = compromiso; 2.º y 3.º = Bloques 1 y 2)», con el mapa «aislado en un componente». El JavaScript que llega de otro proyecto, con su propia construcción, es de [U-N4.10](#u-n4-10), que continúa esta unidad.

**Para quién.** El practicante (perfiles A, B y C) que va a sumar al panel algo que C# no alcanza solo; en el caso, el camino al mapa del tramo del Bloque 1 (I6, E3), en el panel web Blazor Interactive Server (C2). Si viene de React, la idea le va a resultar conocida, y la parte 2 marca dónde se parece. Las siglas del caso son las del marco de referencia (`MR`): los escenarios E1 a E7 ([§2](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)), los contextos C1 a C5 ([§3](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)), donde C1 es el método, tradicional o SDD, y los incrementos I0 a I7 ([§5](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)).

**Qué deja.** Escribir un módulo de JavaScript propio, usarlo desde una página en C# después del primer render y liberarlo al salir, con una prueba que lo muestre. Se comprueba con el punto 4 de la definición de terminado del Plan, «revisada (…), integrada, y el sistema levanta desde cero»: el ejemplo EJ-N4.18 compila, pasan sus cuatro pruebas y la página prerenderizada responde 200; y el lector explica por qué el mismo import, movido a `OnInitializedAsync`, rompe la página con un 500.

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): dónde corre el C# de la pantalla y qué es el circuito ([T-N4.1.1](#t-n4-1-1)); componentes Razor, parámetros y eventos ([T-N4.1.2](#t-n4-1-2)).
- JavaScript básico: una función, `export` y el objeto `localStorage` del navegador. Se da por sabido: ninguna unidad del temario lo enseña.

**Temas.** [T-N4.6.1 Módulo JS aislado](#t-n4-6-1)

<a id="t-n4-6-1"></a>
### T-N4.6.1 Módulo JS aislado

Marca PPS: complementario (heredada de la unidad) · Escenarios: E3 (puente a N9, I6), E1 (ILUSTRATIVO), E4, E5 (guía 7) · Ejemplos: EJ-N4.18 (E: la demo de Lab-Documentos en `19fa5b9`, sin corrida; traslado al panel, con `SALIDA.md`: compilación, pruebas, página prerenderizada, falla provocada y el recorrido en un navegador, corridas el 2026-12-09)

#### 1. Resumen ejecutivo

**Qué se aprende.** A llamar desde una página Blazor a un JavaScript escrito por uno mismo, sin funciones globales: importarlo cuando ya hay navegador, guardar la referencia que devuelve el import, usarla y liberarla cuando la página se descarta, aunque el navegador ya no esté.

**Qué se necesita.** [U-N4.1](#u-n4-1), JavaScript básico y el SDK que fija `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`.

Una página Interactive Server corre en el servidor; el navegador sólo muestra lo que el circuito le manda. Cuando la página necesita algo que vive en el navegador, como `localStorage`, tiene que pedírselo a un JavaScript. La forma que recomienda Microsoft es un módulo: un archivo `.js` que exporta funciones y que la página importa, en lugar de colgar funciones de `window`. Esta sección muestra los tres momentos de ese módulo en la vida de la página (cuándo se importa, cómo se usa y quién lo suelta) con un ejemplo corrido sobre el esqueleto del panel. Es la base de [U-N4.10](#u-n4-10), donde el JavaScript ya no lo escribe uno, y del mapa de [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4).

#### 2. Definición

Tres términos de apoyo. **Interop** (de *interoperability*) es la llamada entre los dos lenguajes, de C# a JavaScript o al revés. **Prerenderizado** es la primera pasada de la página: el servidor la arma como HTML y la manda, antes de que exista el circuito; en ese momento no hay navegador del otro lado que pueda ejecutar JavaScript. **`localStorage`** es un almacén de pares clave y valor que el navegador guarda para cada sitio y que no viaja al servidor.

**¿Cómo uso desde una página en C# un JavaScript que escribo yo, dentro del proyecto, sin colgar sus funciones de `window`?**

**Respuesta: con un módulo JS aislado: un archivo `.js` que exporta sus funciones y que la página importa con `IJSRuntime`, que le devuelve una referencia (`IJSObjectReference`) por la que llama a esas funciones.**

Resuelve el choque de nombres y la dependencia oculta: las funciones del módulo no quedan en `window`, y sólo las usa quien importa el módulo, así que la dependencia queda a la vista en la página que lo importa. MDN lo explica del lado de JavaScript: «modules are executed in their own scope, not in the global scope» ([MDN, *JavaScript modules*](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules)). No es un control de acceso: el archivo se sirve como cualquier archivo estático (en EJ-N4.18, `/js/ultimo-tramo.js` responde 200) y otra página podría importarlo. La fuente oficial lo dice así: «JS isolation provides the following benefits: Imported JS no longer pollutes the global namespace. Consumers of a library and components aren't required to import the related JS» (`MS-JS`, «JavaScript isolation in JavaScript modules»). La palabra `import` en `JS.InvokeAsync<IJSObjectReference>("import", "./js/ultimo-tramo.js")` no es una función del proyecto: «By convention, the `import` identifier is a special identifier used specifically for importing a JS module» (`MS-JS`), y la ruta, con el `./` obligatorio, es la del archivo bajo `wwwroot`. **Qué no es:**
- Una función global, colgada de `window` y llamada con `JS.InvokeVoidAsync("guardarTramo", …)` (nombre ILUSTRATIVO): el identificador de esa llamada «is relative to the global scope (`window`)», y la misma página de Microsoft advierte de su ejemplo con función global: «The preceding example pollutes the client with a global function» (`MS-JS`).
- Un `<script type="module">` que C# no invoca, como `Components/Layout/ReconnectModal.razor.js`, que trae la plantilla y que el panel carga sin que ninguna página en C# lo llame.
- Manipular el DOM que Blazor administra: el módulo de este tema guarda un dato en el navegador y no toca los elementos que la página dibuja.
- Un proyecto de JavaScript con su propia construcción (TypeScript, `npm`, un bundle): eso es [U-N4.10](#u-n4-10).

**¿En qué momento de la vida de la página hay, por primera vez, un navegador del otro lado que pueda recibir la llamada?**

**Respuesta: después del primer render interactivo, en `OnAfterRenderAsync(firstRender)` con `firstRender` en `true`; ahí va el import.**

Resuelve la falla del prerenderizado: «During prerendering, calling into JavaScript (JS) isn't possible» (`MS-JS`, «Prerendering»), y en una app del servidor el prerenderizado está activo por omisión (`MS-JS`, «Invoke JS functions»). `firstRender` es el nombre que usa Microsoft para el parámetro; el nombre lo elige quien escribe la página, y en EJ-N4.18 se llama `primeraVez`. El `if (!primeraVez) return;` hace que el import ocurra una sola vez, aunque la página se vuelva a pintar. **Qué no es:** `OnInitializedAsync`, que corre también durante el prerenderizado. Medido en EJ-N4.18: con el import en `OnInitializedAsync`, el pedido de la página da 500 y el registro dice «JavaScript interop calls cannot be issued at this time. This is because the component is being statically rendered» (salida en la parte 4). Quien viene de React lo reconoce: un efecto «only run on the client. They don't run during server rendering» ([react.dev, *useEffect*](https://react.dev/reference/react/useEffect)); `OnAfterRenderAsync` cumple ese papel en Blazor.

**¿Quién le avisa al navegador que la página ya no va a usar lo que importó, y qué pasa si para entonces el navegador ya se fue?**

**Respuesta: la propia página, al implementar `IAsyncDisposable`: en `DisposeAsync` libera la referencia con `modulo.DisposeAsync()` y atrapa `JSDisconnectedException`, que llega cuando el circuito ya se cerró.**

Resuelve dos cosas. La referencia apunta a un objeto que vive en el navegador, y la fuente pide liberarlo en `IAsyncDisposable.DisposeAsync` «for garbage collection» (`MS-JS`). Y en el servidor, si la persona cerró la pestaña, la liberación misma falla. El circuito viaja sobre SignalR, la biblioteca de ASP.NET Core que mantiene abierta la conexión entre el servidor y el navegador; la fuente dice: «JS interop calls can't be issued after Blazor's SignalR circuit is disconnected», y entre las llamadas que «fail and log a message» están las «Dispose/DisposeAsync calls on any IJSObjectReference». El motivo del `try-catch` es el registro: «In order to avoid logging JSDisconnectedException or to log custom information in server-side Blazor, catch the exception in a try-catch statement» (`MS-JS`, «JavaScript isolation in JavaScript modules»). Con el `catch`, la excepción no sale de `DisposeAsync` y no deja un error en el registro. Lo que pasa sin el `catch` en un circuito real no se midió: SIN VERIFICAR. **Qué no es:** dejarlo al recolector de basura de .NET, que no ve el objeto del navegador; tampoco es atrapar cualquier excepción: se atrapa sólo `JSDisconnectedException`, la del circuito cerrado. En React es la función de limpieza del efecto, que corre «after your component is removed from the DOM» ([react.dev, *useEffect*](https://react.dev/reference/react/useEffect)).

```mermaid
sequenceDiagram
  participant S as Servidor (la página en C#)
  participant N as Navegador
  S->>N: prerenderizado: HTML con «Cargando…», sin JavaScript de la página
  N->>S: se abre el circuito
  S->>S: OnAfterRenderAsync(primeraVez = true)
  S->>N: import("./js/ultimo-tramo.js")
  N-->>S: IJSObjectReference (la referencia al módulo)
  S->>N: modulo.leer / guardar / olvidar
  S->>N: al descartar la página: modulo.DisposeAsync()
  Note over S,N: si el circuito ya se cerró, llega JSDisconnectedException y la página la atrapa
```

El artefacto que deja esta sección es una página que importa, usa y libera su propio módulo. La pregunta siguiente es qué cambia cuando ese JavaScript no lo escribe uno sino que sale de otro proyecto, con su propia construcción: [T-N4.10.1](#t-n4-10-1).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El panel del tramo puede usar lo que sólo tiene el navegador. En EJ-N4.18, recordar en el navegador el último tramo consultado: un uso ILUSTRATIVO, que ninguna historia del caso pide | C2: sólo el panel web Blazor Interactive Server, que tiene circuito; sin conexión no hay interop |
| E2 | La misma forma sirve a la página del bacheo; no se agrega nada propio | Ninguno |
| E3 | Es el paso previo del mapa del Bloque 1: en I6 el orden es U-N9.3 → U-N4.6 → U-N9.4 (`MR` §5). El mapa del tramo llega por [U-N4.10](#u-n4-10) y [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) | C3: Bloques 1 y 2, fuera del compromiso |
| E4 | El módulo es un archivo de `wwwroot` del proyecto: viaja con el repositorio y el panel lo sirve como archivo estático, sin un paso a mano ni Node.js (en EJ-N4.18, `/js/ultimo-tramo.js` responde 200) | Con el SDK de `global.json` |
| E5 | Fuera del panel. La guía 7 toma la demo citada en la parte 4 como cliente de subida reanudable de evidencias ([T-N13.8.4](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-4); la cola reanudable en la app sigue A CONSTRUIR) | C2: captura MAUI sin conexión |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a la lista no deciden cómo llama una página a JavaScript | — |

En C1 no hay diferencia de contenido: con B o con C la página es la misma. Con C, criterio de esta guía: la especificación nombra el módulo, sus funciones exportadas y los dos momentos (import tras el primer render, liberación al salir), y el agente no da la tarea por cumplida sin las pruebas de la parte 4.

#### 4. Ejemplos concretos

**EJ-N4.18 (E: la demo de Lab-Documentos en `19fa5b9`, sin corrida; traslado al panel, con `SALIDA.md`).**
- **Qué demuestra.** Una página Interactive Server que importa un módulo propio en el primer render, lo usa para leer, guardar y borrar un dato en `localStorage` y lo libera en `DisposeAsync`, aun con el circuito cerrado. Y la falla provocada: el import en `OnInitializedAsync` rompe el prerenderizado.
- **Precondiciones.** El SDK 10.0.403 (o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`), con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías; red para el primer restore. Ni base ni navegador. Se construye sobre el esqueleto del panel de la cadena de código (EJ-N1.11, [U-N1.2](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-2)): `Tramos.Panel`, que referencia sólo `Tramos.Contracts`.
- **Resultado esperado.** El de la corrida del 2026-12-09: build con 0 avisos y 0 errores; 4 pruebas en verde; la página `/ultimo-tramo` responde 200 con «Cargando…»; el módulo se sirve con sus tres `export`; con la falla provocada, 500.
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `f7d8c0c`.
- **De dónde sale la forma.** De una página existente del repositorio público Lab-Documentos, revisión `19fa5b9`: `Guides/Media-File/Tus-Service/Demos/src/TusDemo.Web/Components/Pages/Home.razor`, la demo de subida reanudable de archivos. Tiene `@rendermode InteractiveServer` (L2), el campo `IJSObjectReference? modulo` (L59), el import de `./js/tus-cliente.js` en el primer render (L76) y la liberación en `DisposeAsync`, que atrapa `JSDisconnectedException` (L199-L208). No se volvió a correr: se cita por su revisión, y EJ-N4.18 la traslada al panel del caso.
- **Datos.** Los códigos `RN99990040` (el tramo de la historia HC-2 de [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md)) y `RN99990020` (sólo en las pruebas; el tramo de ejemplo del bacheo, §4.4) son ILUSTRATIVOS.

Los dos archivos que se escriben a mano. El módulo:

```javascript
// src/EJ-N4.18.Tramos.Panel/wwwroot/js/ultimo-tramo.js
// Módulo JavaScript aislado: lo importa la página UltimoTramo.razor.
// Sus funciones no quedan en window: las usa quien importa el módulo, con la referencia que devuelve el import.
// Guarda en el navegador (localStorage) el último tramo que la persona consultó; el dato no viaja al servidor.

export function leer(clave) {
  return localStorage.getItem(clave); // null si todavía no se guardó nada
}

export function guardar(clave, codigo) {
  localStorage.setItem(clave, codigo);
}

export function olvidar(clave) {
  localStorage.removeItem(clave);
}
```

La página:

```razor
@* src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor *@
@page "/ultimo-tramo"
@rendermode InteractiveServer
@implements IAsyncDisposable
@inject IJSRuntime JS

<PageTitle>Último tramo consultado</PageTitle>

<h1>Último tramo consultado</h1>
<p>El panel recuerda, en este navegador, el último tramo que consultaste. El dato no viaja al servidor.</p>

<p id="recordado">@Recordado</p>

<label>Código del tramo <input id="codigo" @bind="codigo" /></label>
<button id="recordar" @onclick="RecordarAsync" disabled="@(modulo is null)">Recordar</button>
<button id="olvidar" @onclick="OlvidarAsync" disabled="@(modulo is null)">Olvidar</button>

@code {
    private const string Clave = "tramos.ultimo";

    // La referencia al módulo JS. La da el import y la libera DisposeAsync.
    private IJSObjectReference? modulo;
    private string? ultimo;
    private string codigo = "";

    private string Recordado =>
        modulo is null ? "Cargando…"
        : ultimo is null ? "Todavía no recordás ningún tramo."
        : $"El último que consultaste: {ultimo}.";

    protected override async Task OnAfterRenderAsync(bool primeraVez)
    {
        if (!primeraVez) return;
        // Recién acá hay navegador: en el prerender, la página se arma en el servidor y no hay JavaScript.
        modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./js/ultimo-tramo.js");
        ultimo = await modulo.InvokeAsync<string?>("leer", Clave);
        StateHasChanged();
    }

    private async Task RecordarAsync()
    {
        if (modulo is null || string.IsNullOrWhiteSpace(codigo)) return;
        var limpio = codigo.Trim();
        await modulo.InvokeVoidAsync("guardar", Clave, limpio);
        ultimo = limpio;
        codigo = "";
    }

    private async Task OlvidarAsync()
    {
        if (modulo is null) return;
        await modulo.InvokeVoidAsync("olvidar", Clave);
        ultimo = null;
    }

    // Blazor la llama cuando la página se descarta: al navegar a otra o al cerrarse el circuito.
    public async ValueTask DisposeAsync()
    {
        if (modulo is null) return;
        try
        {
            await modulo.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // El circuito ya se cerró (por ejemplo, se cerró la pestaña): del otro lado no queda
            // navegador, así que no hay nada que liberar allá.
        }
    }
}
```

Tres detalles que el novato suele pasar por alto. Los botones arrancan deshabilitados (`disabled="@(modulo is null)"`), porque hasta el import no hay con qué guardar. `StateHasChanged()` vuelve a pintar la página cuando llega el dato, porque `OnAfterRenderAsync` corre después de pintar. Y la página no usa el sistema de diseño V2: el ejemplo aísla la interop, y la hoja del panel llega con el cascarón de [U-N4.9](#u-n4-9). La página se enlaza desde `Home.razor` con una línea:

```razor
<p><a href="ultimo-tramo">Último tramo consultado</a>: la página que usa un módulo JavaScript aislado.</p>
```

**Cómo se corre.** Desde la raíz del repositorio de guías se abre el contenedor del SDK y, adentro, se compila; las pruebas y el panel corren después con `--no-build` (`SALIDA.md`, «Qué se corrió» y paso 1; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet build EJ-N4.18-Modulo-JS-Aislado.slnx
```

**Las pruebas.** Cuatro pruebas de bUnit (2.15.2), una biblioteca que pinta componentes Razor en memoria, sin navegador ni circuito; se enseña en la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)). En lugar del `IJSRuntime` real va un doble de prueba ([T-N5.2.2](../02-Pruebas/Pruebas.md#t-n5-2-2)), `NavegadorDePrueba`, que guarda cada llamada en orden y usa un diccionario como `localStorage`. Están en `tests/EJ-N4.18.Tramos.Panel.Tests/` de la carpeta del ejemplo. Prueban el lado C# de la interop: no ejecutan el archivo `.js`. Las líneas `JS ←` son las anotaciones del doble:

```text
$ dotnet test EJ-N4.18-Modulo-JS-Aislado.slnx --no-build --logger "console;verbosity=detailed"
  Passed Al_descartar_la_pagina_libera_el_modulo [207 ms]
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose
  Passed Con_el_circuito_cerrado_liberar_no_rompe_la_pagina [8 ms]
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose → JSDisconnectedException
  Passed Importa_el_modulo_despues_del_primer_render_una_sola_vez [44 ms]
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
  Passed Recordar_le_pide_al_modulo_que_guarde_el_codigo [9 ms]
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.guardar(tramos.ultimo, RN99990040)
Test Run Successful.
Total tests: 4
     Passed: 4
```

(Extracto de `SALIDA.md`, paso 2, sin las líneas en blanco ni los encabezados de cada prueba.) `Importa_el_modulo_despues_del_primer_render_una_sola_vez` vuelve a pintar la página y el import no se repite; `Con_el_circuito_cerrado_liberar_no_rompe_la_pagina` simula el circuito cerrado: el doble lanza `JSDisconnectedException` al liberar y la excepción no sale de `DisposeAsync`.

**La página prerenderizada.** Con el panel levantado (`dotnet run --project src/EJ-N4.18.Tramos.Panel --launch-profile http`), `curl`, que no ejecuta JavaScript, ve la página tal como sale del prerenderizado (extracto de `SALIDA.md`, paso 3):

```text
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5256/ultimo-tramo
200
$ curl -s http://localhost:5256/ultimo-tramo
…
    "./js/ultimo-tramo.js": "./js/ultimo-tramo.vqetzeaf1n.js"
…
<p id="recordado">Cargando&#x2026;</p>
…
<button id="recordar" disabled>Recordar</button>
<button id="olvidar" disabled>Olvidar</button>
…
$ curl -s http://localhost:5256/js/ultimo-tramo.js | grep "^export"
export function leer(clave) {
export function guardar(clave, codigo) {
export function olvidar(clave) {
```

El import todavía no ocurrió: «Cargando…» y los botones deshabilitados lo muestran. El nombre del módulo sí aparece una vez en el HTML, en el mapa de importación (`<script type="importmap">`). Lo escribe el componente `<ImportMap />` de `Components/App.razor`, con los archivos que publica `app.MapStaticAssets()` en `Program.cs`, y traduce el nombre `./js/ultimo-tramo.js` al archivo con huella, `./js/ultimo-tramo.vqetzeaf1n.js`: el mismo nombre con una marca agregada antes de la extensión. Ningún `<script>` lo carga.

**La falla provocada.** Se agrega el import en `OnInitializedAsync`:

```csharp
protected override async Task OnInitializedAsync()
{
    modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./js/ultimo-tramo.js");
}
```

Las órdenes, dentro del contenedor (`SALIDA.md`, paso 4): se guarda una copia antes de editar, se compila, se levanta el panel y, al terminar, se lo para y se deshace el cambio:

```bash
cp src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor /tmp/UltimoTramo.razor.orig   # y se edita el archivo
dotnet build src/EJ-N4.18.Tramos.Panel -v q -nologo
dotnet run --project src/EJ-N4.18.Tramos.Panel --no-build --launch-profile http &
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5256/ultimo-tramo
kill %1
cp /tmp/UltimoTramo.razor.orig src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor
dotnet build src/EJ-N4.18.Tramos.Panel -v q -nologo
```

Compila sin errores, y el pedido de la página da 500 (extracto de `SALIDA.md`, paso 4):

```text
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5256/ultimo-tramo
500
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: JavaScript interop calls cannot be issued at this time. This is because the component is being statically rendered. When prerendering is enabled, JavaScript interop calls can only be performed during the OnAfterRenderAsync lifecycle method.
         …
         at Tramos.Panel.Components.Pages.UltimoTramo.OnInitializedAsync() in …/UltimoTramo.razor:line 32
```

El mensaje dice qué pasó (la página se está armando sin navegador) y dónde se arregla (`OnAfterRenderAsync`); la línea 32 es la del import. La salida completa, con las órdenes y el `docker run`, está en `SALIDA.md`, pasos 1 a 4.

**En un navegador.** El recorrido del `README.md` corrió en Chromium 151, manejado con Playwright 1.62.1 (imagen `mcr.microsoft.com/playwright:v1.62.1-noble`): abrir `/ultimo-tramo`, escribir `RN99990040`, tocar «Recordar» y recargar. Los pedidos son los que muestra la pestaña «Red» de las herramientas del navegador (F12), y `localStorage` es lo que muestra «Almacenamiento» (extracto de `SALIDA.md`, paso 5):

```text
Pedidos de la primera carga, en orden (ms desde el goto):
      2 ms  GET /ultimo-tramo
     …
     81 ms  POST /_blazor/negotiate
     90 ms  WebSocket /_blazor
    187 ms  GET /js/ultimo-tramo.vqetzeaf1n.js
#recordado antes: «Todavía no recordás ningún tramo.»
localStorage['tramos.ultimo'] = "RN99990040"
#recordado después de «Recordar»: «El último que consultaste: RN99990040.»
Después de recargar: #recordado = «El último que consultaste: RN99990040.»; localStorage = "RN99990040"
```

El módulo se pide después de abrirse el circuito (`WebSocket /_blazor`), con la huella del mapa de importación; la clave queda en el navegador y sobrevive a la recarga.

#### 5. Preguntas guía

- ¿Qué funciones exporta tu módulo, y cuál de ellas tendría que poder llamar otra página? Si la respuesta es «ninguna», ¿por qué el módulo es de esa página y no de la aplicación?
  *Pista:* el primer bloque de [T-N4.6.1, parte 2](#t-n4-6-1), donde dice qué no es el aislamiento, y el módulo de EJ-N4.18 en la parte 4.
- Te pasan una página que llama `JS.InvokeVoidAsync("guardarTramo", codigo)` (ILUSTRATIVO) y un `<script>` en `App.razor` que define `window.guardarTramo`: ¿qué cambiás, y qué prueba muestra que el cambio funciona?
  *Pista:* el «Qué no es» del primer bloque de [T-N4.6.1, parte 2](#t-n4-6-1), el par malo y bueno de la parte 6 y las pruebas de la parte 4.
- ¿Por qué la misma línea de import anda en `OnAfterRenderAsync` y da 500 en `OnInitializedAsync`, y qué te dice la página cuando todavía no importó nada?
  *Pista:* el segundo bloque de [T-N4.6.1, parte 2](#t-n4-6-1) y, en la parte 4, «La página prerenderizada» y «La falla provocada».
- ¿Quién libera la referencia al módulo cuando la persona navega a otra página, y qué pasa si en vez de navegar cerró la pestaña?
  *Pista:* el tercer bloque de [T-N4.6.1, parte 2](#t-n4-6-1) y la prueba del circuito cerrado en la parte 4.
- ¿Cuándo no aplica? Cuando C# alcanza: mostrar datos, reaccionar a un clic o validar un formulario no necesitan JavaScript, porque Blazor ya lo hace. Tampoco cuando el JavaScript viene de otro proyecto, con dependencias y su propia construcción, como el mapa: eso es [U-N4.10](#u-n4-10). Y en una app sin circuito (Blazor WebAssembly) la liberación no puede encontrar el circuito cerrado: allí la fuente no atrapa `JSDisconnectedException` (`MS-JS`).
  *Pista:* el «Qué no es» del primer bloque y el tercer bloque de [T-N4.6.1, parte 2](#t-n4-6-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `window.guardarTramo = …` en un `<script>` de `App.razor`, y `JS.InvokeVoidAsync("guardarTramo", …)` | `export function guardar(…)` en un módulo, y `modulo.InvokeVoidAsync("guardar", …)` sobre la referencia del import |
| El import en `OnInitializedAsync` «porque es donde se cargan los datos» | El import en `OnAfterRenderAsync`, sólo con `primeraVez` en `true` |
| La página no implementa `IAsyncDisposable`, o libera con un `catch (Exception)` que se traga todo | `DisposeAsync` libera la referencia y atrapa sólo `JSDisconnectedException` |
| «Anda en mi navegador» | Las pruebas muestran el import una sola vez, la liberación y el circuito cerrado, y la falla provocada da 500 |

**Antipatrones.** Funciones globales en `window` para cada cosa que la página necesita; importar el módulo en cada render; habilitar los botones antes de tener la referencia; tocar desde JavaScript los elementos que dibuja Blazor; esconder con un `catch` general cualquier error de JavaScript; agregar un `<script>` para el módulo, cuando el `import` ya lo carga: «Don't place a `<script>` tag for the script after the Blazor script because the module is loaded and cached automatically when the dynamic `import()` is invoked» (`MS-JS`).

**Puntos clave.**
- El módulo exporta funciones y la página las alcanza sólo por su referencia: nada queda en `window`.
- Se importa después del primer render: en el prerenderizado no hay navegador.
- La página que importa libera la referencia en `DisposeAsync` y atrapa `JSDisconnectedException`, para que no salga de `DisposeAsync` ni deje un error en el registro.
- Las pruebas del lado C# no corren el `.js`: el navegador real es otra verificación.

#### 7. Anexo

Plantilla comentada de una página que usa un módulo propio:

```razor
@page "/<ruta>"
@rendermode InteractiveServer
@implements IAsyncDisposable            @* ¿Quién libera la referencia? La misma página. *@
@inject IJSRuntime JS

@code {
    private IJSObjectReference? modulo;  // ¿Qué hace la página mientras esto es null?

    protected override async Task OnAfterRenderAsync(bool primeraVez)
    {
        if (!primeraVez) return;         // ¿Se importa una sola vez?
        modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./js/<archivo>.js");
    }

    public async ValueTask DisposeAsync()
    {
        if (modulo is null) return;
        try { await modulo.DisposeAsync(); }
        catch (JSDisconnectedException) { }  // ¿Qué pasa si el circuito ya se cerró?
    }
}
```

| Campo | Pregunta que lo completa |
| --- | --- |
| Ruta del import | ¿Dónde está el archivo bajo `wwwroot`, con el `./` adelante? Si viene de una biblioteca Razor, `./_content/{PACKAGE ID}/…` (`MS-JS`) |
| Funciones exportadas | ¿Qué necesita la página del navegador, y nada más? |
| Momento del import | ¿Hay navegador en ese momento? |
| Estado mientras no hay referencia | ¿Qué ve la persona y qué no puede tocar todavía? |
| Liberación | ¿Quién la llama y qué excepción se espera? |

**Lista de verificación.**
- [ ] Ninguna función del módulo queda en `window`; la página no llama a ninguna función global.
- [ ] El import está en `OnAfterRenderAsync`, guardado con `primeraVez`, y una prueba muestra que no se repite.
- [ ] La página implementa `IAsyncDisposable`, libera la referencia y atrapa sólo `JSDisconnectedException`; hay una prueba con el circuito cerrado.
- [ ] Con el import movido a `OnInitializedAsync`, la página da 500 en el prerenderizado (la falla provocada).
- [ ] El recorrido en el navegador (Red, Almacenamiento, recarga) está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- Microsoft Learn, *Call JavaScript functions from .NET methods in ASP.NET Core Blazor* (`MS-JS`), https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): secciones «Invoke JS functions», «Prerendering» y «JavaScript isolation in JavaScript modules».
- react.dev, *useEffect*, https://react.dev/reference/react/useEffect (consultada el 2026-12-09).
- MDN Web Docs, *JavaScript modules*, https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules (consultada el 2026-12-09).
- Lab-Documentos (repositorio público), https://github.com/hdcm-dev/Lab-Documentos (consultado el 2026-12-09), `Guides/Media-File/Tus-Service/Demos/src/TusDemo.Web/Components/Pages/Home.razor`, revisión `19fa5b9` (L2, L59, L76, L199-L208).
- `Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/SALIDA.md` del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403`).
- bUnit 2.15.2, https://www.nuget.org/packages/bunit (consultada el 2026-12-08).

<a id="u-n4-10"></a>
## U-N4.10 Integrar un proyecto no .NET por bundle JS: la costura con el mapa del tramo

Marca PPS: complementario

**Qué es.** En [U-N4.6](#u-n4-6) el JavaScript lo escribía uno, dentro del panel, en un archivo de `wwwroot`. El mapa del tramo no se puede escribir así: usa Leaflet, una biblioteca de mapas de JavaScript, y conviene escribirlo en TypeScript, con sus propias dependencias y su propia construcción. Esta unidad enseña a traer ese JavaScript desde otro proyecto: cómo lo produce su construcción, qué tiene que coincidir entre los dos lenguajes, cómo se arma todo con la construcción de .NET y cómo se averigua de qué lado se rompió la unión cuando el clic deja de llegar. A esa unión entre el proyecto de JavaScript y el de .NET la llamamos **costura**. El Plan de Trabajo de la PPS pone el mapa en el 2.º incremento, «2.º y 3.º = Bloques 1 y 2», con Leaflet «aislado en un componente para poder cambiar a, por ejemplo, MapLibre GL JS». Qué capa geográfica cruza (GeoJSON, fondo y atribución) es del complemento de Mapas, [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4): acá cruza un dato mínimo, un tramo como una línea, sin fondo.

**Para quién.** El practicante (perfiles A, B y C) que va a sumar al panel web Blazor Interactive Server (C2) una pieza que viene de otro ecosistema; en el caso, el mapa del tramo, que llega con el Bloque 1 (I6, E3) sobre las porciones E1 y E2. Si viene de React, la mitad de TypeScript le va a resultar conocida; lo nuevo es la frontera con C#. Las siglas son ids del marco de referencia: E1 a E7, los [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios); C1 a C5, los [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos) que cambian la respuesta (C1, el método, tradicional o SDD; C5, el estado de carga del dato); I6, el [incremento](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos) del Bloque 1.

**Qué deja.** Un proyecto TypeScript que emite el mapa y su capa de interop, una biblioteca Razor que los construye y los sirve, y la capacidad de ubicar una falla de la costura con tres instrumentos. Se comprueba con el punto 4 de la definición de terminado del Plan, «revisada (…), integrada, y el sistema levanta desde cero»: EJ-N4.21 construye desde limpio, pasan su batería (7 pruebas) y sus pruebas .NET (6), y el lector ubica en la matriz de [T-N4.10.4](#t-n4-10-4) las cuatro fallas provocadas. El temario pide además el viaje capturado en un navegador (clic en el tramo → acuse en C#): en EJ-N4.21 se midió en dos mitades y después entero, en Chromium, con el panel y con el anfitrión HTML, con dos capturas (`SALIDA.md` §11). La matriz para leer una falla de [T-N4.10.4](#t-n4-10-4) sigue siendo criterio de esta guía: ninguna falla provocada pasó por el navegador.

**Qué hay que saber antes.**
- [U-N4.6](#u-n4-6) (guía 1, «Interop con JavaScript»): el módulo aislado, el import después del primer render y la liberación en `DisposeAsync` ([T-N4.6.1](#t-n4-6-1)).
- [T-N4.4.5](#t-n4-4-5) (guía 1, «Biblioteca de clases Razor»), sólo el concepto: un proyecto con el SDK `Microsoft.NET.Sdk.Razor` que las aplicaciones referencian y cuyos archivos de `wwwroot` se sirven bajo `_content/<nombre>/`.
- JavaScript básico (funciones, `import` y `export`, promesas) y la idea de un tipo en TypeScript. Se dan por sabidos: ninguna unidad del temario los enseña.

**Ejemplo base.** Todas las secciones usan **EJ-N4.21, la costura del mapa** (AC, con `SALIDA.md`).
- **Qué demuestra.** Un proyecto TypeScript (`mapa-tramo/`) que emite dos archivos, el mapa con Leaflet adentro (`dist/mapa.js`) y la capa de interop (`dist/main.js`); una biblioteca Razor (`Tramos.Mapa`) que los construye en su `dotnet build`, los sirve en `_content/Tramos.Mapa/` y los usa desde el componente `MapaTramo`; un panel mínimo con la página `/mapa`; y los instrumentos que ubican una falla: una batería sin navegador, un anfitrión HTML sin .NET y pruebas .NET que despachan la llamada que hizo `main.js`. Con cuatro fallas provocadas, F1 a F4, cada una con su salida.
- **Precondiciones.** Node.js 22 (la versión la pide `package.json`) y el SDK 10.0.403, con el `global.json` y el `Directory.Packages.props` de la raíz del repositorio de guías; o Docker con dos imágenes, `node:22-alpine` fijada por digest y `mcr.microsoft.com/dotnet/sdk:10.0.403`, porque ninguna trae las dos herramientas juntas. Red para `npm ci` y el restore de NuGet. Ni base ni API: el ejemplo no consulta datos.
- **Resultado esperado.** El de la corrida del 2026-12-09: el bundle construido y comprobado; la batería, 7 de 7; el anfitrión HTML servido; sin Node, el build se corta con un mensaje que dice qué falta; el build desde limpio registra el bundle como estático en la primera pasada; las pruebas .NET, 6 de 6; la página `/mapa` prerenderizada con 200; y las fallas F1 a F4 con su salida. **Prerenderizar** es la primera pasada de la página: el servidor la arma como HTML y la manda antes de que exista ninguna conexión con el navegador, así que en esa pasada no hay JavaScript ([T-N4.1.1](#t-n4-1-1)).
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/` del repositorio de guías, con `README.md` y `SALIDA.md`; revisión `aa7a889`.
- **Datos.** El tramo `RN99990040` es el de la historia HC-2 de [`Caso-De-Estudio.md`](../../01-Marco-De-Referencia/Caso-De-Estudio.md); su id y sus tres puntos son ILUSTRATIVOS: el caso no da geometría en esta versión (la geometría es del Bloque 1, I6).
- **Lo que no se corrió.** El comando único con Node y el SDK en la misma máquina, y las fallas provocadas en un navegador: SIN VERIFICAR (`SALIDA.md` §10). El clic en un navegador sí corrió (Leaflet dibujando las líneas, el acuse llegando por el circuito a la página; §11). El **circuito** es la conexión que queda abierta entre el navegador y el servidor en el modo Interactive Server: por ella viajan el clic hacia el C# y el cambio de vuelta a la página. La sostiene **SignalR**, la biblioteca de ASP.NET Core para conexiones abiertas en las dos direcciones ([T-N4.1.1](#t-n4-1-1)).

**Cómo se corre.** Desde la raíz del repositorio de guías se abren dos contenedores, porque ninguna imagen trae Node y el SDK juntos; las órdenes de cada sección se escriben adentro. El orden importa: primero el de Node (deja `dist/` y `build/llamada-hacia-dotnet.json`), después el del SDK (`SALIDA.md`, «Qué se corrió»; las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# Node: los apartados 1 a 3 y las fallas F1 (primera mitad) y F4
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh

# .NET: los apartados 4 a 7 y las fallas F1 (segunda mitad), F2 y F3
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

**Temas.** [T-N4.10.1 Bundle y capa de interop](#t-n4-10-1) · [T-N4.10.2 El contrato entre los dos lenguajes](#t-n4-10-2) · [T-N4.10.3 La cadena de construcción](#t-n4-10-3) · [T-N4.10.4 Verificar la costura](#t-n4-10-4)

<a id="t-n4-10-1"></a>
### T-N4.10.1 Bundle y capa de interop

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · C2; E3 (puente a N9, I6) · Ejemplos: EJ-N4.21 (AC, ejemplo base: bundle y comprobaciones, corridos el 2026-12-09; el dibujo en un navegador, también)

#### 1. Resumen ejecutivo

**Qué se aprende.** A separar en dos archivos el JavaScript que llega de otro proyecto: el que dibuja, que no sabe nada de Blazor, y el único que habla con .NET. Y a comprobar sobre los archivos construidos que esa separación se cumple.

**Qué se necesita.** [T-N4.6.1](#t-n4-6-1); Node y el SDK, o las dos imágenes de Docker, de la [apertura](#u-n4-10).

Un mapa de Leaflet no es un archivo que se escribe en `wwwroot`: es código TypeScript que depende de una biblioteca de terceros y que hay que traducir y juntar antes de que el navegador lo cargue. Ese trabajo lo hace otro proyecto, `mapa-tramo/`, con sus herramientas. La pregunta del tema es qué sale de ese proyecto y cómo llega a la página Blazor. La respuesta de EJ-N4.21 son dos artefactos de la misma construcción: el bundle `mapa.js`, que dibuja, y `main.js`, la capa de interop. La sección los arma y muestra las cuatro comprobaciones que corren sobre ellos.

#### 2. Definición

Cinco términos de apoyo. **Node.js** es el entorno que corre JavaScript fuera del navegador; acá se usa sólo para construir, no para servir el panel. **npm** es su gestor de paquetes: instala lo que declara `package.json` y corre sus scripts (`npm run build`, `npm test`). **TypeScript** es JavaScript con tipos que se comprueban antes de correr; el navegador no lo entiende, así que se traduce a JavaScript. Un **empaquetador** (acá, esbuild) junta en un solo archivo el código propio y el de sus dependencias. **Leaflet** es una biblioteca de JavaScript para dibujar mapas: «Leaflet 1.9.4 is the last 1.x release, and npm install leaflet installs it until 2.0.0 is out» (`LF-INS`, abierta el 2026-12-08).

**Si el JavaScript no lo escribo yo sino que viene de otro proyecto que se construye aparte, ¿cómo llega a la app Blazor?**

**Respuesta: como un bundle y su capa de interop: dos archivos que emite la construcción del otro proyecto y que la app recibe ya construidos, desde una biblioteca Razor.**

Resuelve la mezcla de dos mundos en un solo archivo. El **bundle** (`dist/mapa.js`) es un único archivo de JavaScript que trae adentro el código propio y Leaflet; dibuja sobre un elemento de la página y no conoce Blazor ni .NET: recibe una vista y avisa por una función que le pasan, `alActivar`. La **capa de interop** (`dist/main.js`) es el segundo archivo de la misma construcción: importa el bundle, recibe la referencia a .NET y es el único que llama a `invokeMethodAsync`. Así el bundle se puede probar sin .NET y cambiar sin tocar C#; el Plan de Trabajo lo pide «aislado en un componente». La forma es la que Microsoft describe para una biblioteca: «Consumers of a library and components aren't required to import the related JS» (`MS-JS`, «JavaScript isolation in JavaScript modules»): el panel no importa nada, el componente de la biblioteca lo hace. **Qué no es:**
- El módulo escrito a mano de [T-N4.6.1](#t-n4-6-1): aquel vive en `wwwroot` del panel y no se construye; este viene de otro proyecto, con dependencias, tipos y su propia construcción.
- Una copia de `mapa.js` pegada en `wwwroot` del panel: una copia mantenida a mano deja de ser la salida de su fuente y nadie se entera (criterio de esta guía; [T-N4.10.3](#t-n4-10-3) muestra cómo la copia la hace la construcción).
- Un bundle que también llama a .NET: si `mapa.js` conociera `invokeMethodAsync`, no se podría probar ni abrir sin Blazor.

**¿Qué archivo se ocupa de que el mapa no dependa de quién lo aloja, y cuál del lado de quien lo aloja?**

**Respuesta: el mapa (`mapa.ts` y su núcleo) sólo expone cuatro operaciones planas, `montar`, `render`, `activar` y `destruir`; `main.ts` las adapta a .NET.**

En EJ-N4.21 el mapa se parte en tres piezas de fuente: `tramos.ts`, el núcleo, que guarda una instancia por elemento, compara la versión de la vista y arma el acuse, sin dibujar; `dibujo-leaflet.ts`, que dibuja cada tramo como una línea con Leaflet; y `mapa.ts`, que los une y es la entrada del bundle. El núcleo no dibuja porque Leaflet necesita un navegador, y así la batería de [T-N4.10.4](#t-n4-10-4) lo prueba con un dibujo doble. `main.ts` es la entrada de la capa de interop y se traduce **sin empaquetar**: conserva su `import "./mapa.js"`, y el navegador lo resuelve en la misma carpeta. **Qué no es:** una «superficie» con todo lo que el código interno exporta: cada entrada exporta sólo las cuatro operaciones (criterio de esta guía: lo que se exporta es lo que otro va a llamar).

```mermaid
flowchart LR
  subgraph P["mapa-tramo/ (TypeScript, se construye con npm)"]
    N["tramos.ts<br/>núcleo: instancias, versión, acuse"] --> M["mapa.ts"]
    L["dibujo-leaflet.ts<br/>Leaflet: una línea por tramo"] --> M
    M -->|esbuild --bundle| B["dist/mapa.js<br/>(con Leaflet adentro)"]
    I["main.ts"] -->|esbuild sin --bundle| J["dist/main.js<br/>import ./mapa.js"]
  end
  J -->|invokeMethodAsync| R["Biblioteca Razor Tramos.Mapa<br/>MapaTramo.razor"]
  R --> W["Panel: /mapa"]
```

El artefacto de esta sección son los dos archivos de `dist/` y sus comprobaciones. Lo que tiene que coincidir entre lo que manda `main.js` y lo que espera C# es la pregunta de [T-N4.10.2](#t-n4-10-2).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El tramo dado de alta se puede ver como una línea en el panel; en EJ-N4.21, `RN99990040` con puntos ILUSTRATIVOS | C2: sólo el panel web Interactive Server; C4 no cambia el dibujo |
| E2 | La misma costura sirve para ubicar un bacheo sobre su tramo; el ejemplo no lo dibuja | C5: el contrato admite un tramo sin código (`codigo` en `null`), y en un navegador se dibuja igual y su acuse llega ([T-N4.10.2](#t-n4-10-2)) |
| E3 | Es el paso previo del mapa del Bloque 1: en I6 el orden es U-N9.3 → [U-N4.6](#u-n4-6) → U-N4.10 → [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4), que suma la capa, el fondo y la atribución | C3: Bloques 1 y 2, fuera del compromiso |
| E4 | La construcción en otra computadora necesita Node además del SDK: lo trata [T-N4.10.3](#t-n4-10-3) | Con las versiones fijas de la apertura |
| E5 | La guía 7 usa la misma forma, con Leaflet dentro del contenido Blazor WebAssembly de la app ([T-N9.5.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-5-2)) | C2: allí no hay circuito; lo que cambia en la liberación no se midió en este ejemplo: SIN VERIFICAR |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a la lista no deciden cómo llega un JavaScript a la página | — |

En C1 no hay diferencia de contenido: con B o con C los dos archivos son los mismos. Con C, criterio de esta guía: la especificación nombra los dos artefactos y prohíbe que el bundle llame a .NET, y la tarea no se da por cumplida sin las comprobaciones de la parte 4.

#### 4. Ejemplos concretos

**EJ-N4.21** (ver la apertura del capítulo). Esta sección usa el proyecto `mapa-tramo/` y el paso 1 de `SALIDA.md`. Los cuatro archivos se escriben a mano; el contrato (`contrato.ts`) está en [T-N4.10.2](#t-n4-10-2).

El núcleo, que no dibuja:

```typescript
// mapa-tramo/src/tramos.ts
// El núcleo del mapa: guarda una instancia por contenedor, compara la versión de la vista y arma el acuse.
// No dibuja: le pide el dibujo a un Dibujante. En el bundle es Leaflet (dibujo-leaflet.ts); en la batería, un doble.
import {
  VERSION_DEL_CONTRATO,
  type AcuseDeActivacion,
  type OpcionesDeMontaje,
  type TramoEnMapaDto,
  type VistaDto,
} from "./contrato.js";

export interface Lienzo {
  /** Dibuja la vista entera (borra lo anterior) y avisa con `alTocar` cuando tocan un tramo. */
  dibujar(tramos: readonly TramoEnMapaDto[], alTocar: (id: string) => void): void;
  destruir(): void;
}

export interface Dibujante {
  crear(contenedor: HTMLElement): Lienzo;
}

interface Instancia {
  opciones: OpcionesDeMontaje;
  lienzo: Lienzo;
  vista: VistaDto | null;
}

export function crearMapa(dibujante: Dibujante) {
  // Indexadas por contenedor: quien usa el mapa nunca sostiene la instancia.
  const instancias = new WeakMap<HTMLElement, Instancia>();

  function montar(contenedor: HTMLElement, opciones: OpcionesDeMontaje = {}): void {
    destruir(contenedor); // montar dos veces el mismo contenedor deja una sola instancia
    instancias.set(contenedor, { opciones, lienzo: dibujante.crear(contenedor), vista: null });
  }

  function render(contenedor: HTMLElement, vista: VistaDto): void {
    if (vista.version !== VERSION_DEL_CONTRATO) {
      throw new Error(
        `Contrato del mapa: la vista trae la versión ${vista.version} y este bundle entiende la ${VERSION_DEL_CONTRATO}.`,
      );
    }
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    instancia.vista = vista;
    instancia.lienzo.dibujar(vista.tramos, (id) => activar(contenedor, id));
  }

  function activar(contenedor: HTMLElement, id: string): void {
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    const tramo = instancia.vista?.tramos.find((t) => t.id === id);
    const acuse: AcuseDeActivacion = {
      tipo: "tramo-activado",
      version: VERSION_DEL_CONTRATO,
      id,
      codigo: tramo?.codigo ?? null,
      momento: new Date().toISOString(),
    };
    instancia.opciones.alActivar?.(acuse);
  }

  function destruir(contenedor: HTMLElement): void {
    const instancia = instancias.get(contenedor);
    if (!instancia) return;
    instancia.lienzo.destruir();
    instancias.delete(contenedor);
  }

  return { montar, render, activar, destruir };
}
```

Un `WeakMap` es un diccionario cuya clave es un objeto, acá el elemento de la página: cuando el elemento desaparece, la entrada se puede recolectar. Por eso C# nunca guarda «el mapa»: guarda el elemento, y cada operación lo recibe.

El dibujo con Leaflet, sin capa de teselas (las imágenes del fondo), para que el mapa no le pida nada a la red:

```typescript
// mapa-tramo/src/dibujo-leaflet.ts
// El dibujo con Leaflet: cada tramo es una línea, y tocarla avisa al núcleo.
// Sin capa de teselas: el mapa no le pide nada a la red. El fondo y la atribución se suman en otro capítulo.
import { latLngBounds, map, polyline, type LatLngTuple, type Polyline } from "leaflet";
import type { Dibujante } from "./tramos.js";

export const dibujanteLeaflet: Dibujante = {
  crear(contenedor) {
    const mapa = map(contenedor);
    let lineas: Polyline[] = [];

    return {
      dibujar(tramos, alTocar) {
        for (const linea of lineas) linea.remove(); // la vista llega entera: se borra lo anterior
        lineas = tramos.map((tramo) => {
          const linea = polyline(
            tramo.puntos.map((p): LatLngTuple => [p.latitud, p.longitud]),
            { weight: 6 },
          );
          linea.on("click", () => alTocar(tramo.id));
          return linea.addTo(mapa);
        });
        const todos = tramos.flatMap((t) => t.puntos.map((p): LatLngTuple => [p.latitud, p.longitud]));
        if (todos.length > 0) mapa.fitBounds(latLngBounds(todos), { padding: [16, 16] });
      },
      destruir() {
        mapa.remove();
      },
    };
  },
};
```

La entrada del bundle:

```typescript
// mapa-tramo/src/mapa.ts
// La entrada del bundle (dist/mapa.js). Dibuja con Leaflet, que va empaquetado adentro,
// y no sabe nada de Blazor ni de .NET: exporta sólo las cuatro operaciones del contrato.
import { dibujanteLeaflet } from "./dibujo-leaflet.js";
import { crearMapa } from "./tramos.js";

export const { montar, render, activar, destruir } = crearMapa(dibujanteLeaflet);
```

La capa de interop:

```typescript
// mapa-tramo/src/main.ts
// La capa de interop (dist/main.js): el único archivo que conoce invokeMethodAsync.
// Se transpila sin empaquetar: conserva el import de ./mapa.js, que el navegador resuelve
// en la misma carpeta que este archivo (_content/Tramos.Mapa/js/).
import { activar, destruir, montar as montarMapa, render } from "./mapa.js";

/** La referencia .NET, tipada por su forma: no importa nada de Blazor, y el anfitrión HTML le pasa un doble. */
export interface ReferenciaDotNet {
  invokeMethodAsync(metodo: string, ...args: unknown[]): Promise<unknown>;
}

// "TramoActivado" es el mismo literal que [JSInvokable] en la biblioteca Razor (Contrato.AlActivar).
// Ningún compilador lo compara: si difieren, el acuse deja de llegar a la página.
export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "TramoActivado"): void {
  montarMapa(contenedor, {
    alActivar: (acuse) => {
      referencia.invokeMethodAsync(metodo, acuse).catch((error: unknown) => {
        // Si .NET rechaza la llamada (circuito cerrado, método inexistente), queda en la consola.
        console.warn("El acuse no llegó a .NET:", error);
      });
    },
  });
}

export { activar, destruir, render };
```

`ReferenciaDotNet` describe la referencia por su forma (un objeto con `invokeMethodAsync`) y no importa nada de Blazor: por eso el anfitrión HTML y la batería pueden pasarle un doble.

**La construcción y sus comprobaciones** (extracto de `SALIDA.md`, paso 1, en el contenedor de Node). El script `build` de `package.json` ([T-N4.10.3](#t-n4-10-3)) comprueba los tipos, empaqueta `mapa.ts` con Leaflet y traduce `main.ts` sin empaquetar:

```text
$ npm ci --no-fund --no-audit
added 11 packages in 682ms
$ npm run build
> tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild src/main.ts --format=esm --outfile=dist/main.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css
  dist/mapa.js  382.1kb
  dist/main.js  408b
  dist/leaflet.css  12.7kb
[código de salida 0]
$ grep -c 'from "./mapa.js"' dist/main.js
1
$ grep -c -e 'fetch(' -e XMLHttpRequest -e WebSocket -e localStorage -e sessionStorage src/mapa.ts src/tramos.ts src/dibujo-leaflet.ts
src/mapa.ts:0
src/tramos.ts:0
src/dibujo-leaflet.ts:0
$ grep -o 'tile.openstreetmap[^"]*' dist/mapa.js | head -3; grep -c 'tileLayer\|TileLayer' dist/mapa.js
18
```

Se leen así. `main.js` pesa 408 bytes y `mapa.js` 382 KB: Leaflet está en el segundo y no en el primero. `main.js` importa `./mapa.js` una sola vez: no duplica el bundle. El código propio no usa red ni almacenamiento. El bundle no trae ninguna URL de teselas de OpenStreetMap; las 18 líneas que nombran `TileLayer` son del código de Leaflet, que el mapa no usa. Esta última comprobación no alcanza sola: un `fetch` armado con una URL concatenada no la hace fallar; la compuerta del fondo, que entra sólo por una opción de montaje, es de EJ-N9.6 ([U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4)).

**En un navegador** (Chromium, con la imagen de Playwright; `SALIDA.md` §11), Leaflet dibuja las dos líneas del fixture y tocar cada una dispara `alActivar`: el anfitrión HTML anota lo que recibiría .NET.

```text
== El anfitrión HTML: http://localhost:8080/anfitrion-html/
  la página respondió 200
  Leaflet dibujó 2 líneas en #mapa
  clic en la línea 1, en (502, 195): el medio del trazo
  clic en la línea 2, en (515, 343): el medio del trazo
  lo que anotó el doble de la referencia .NET (#recibido):
    TramoActivado [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T13:37:44.495Z"}]
    TramoActivado [{"tipo":"tramo-activado","version":1,"id":"b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07","codigo":null,"momento":"2026-12-09T13:37:44.531Z"}]
```

El núcleo, además, se prueba sin navegador con un dibujo doble ([T-N4.10.4](#t-n4-10-4)).

#### 5. Preguntas guía

- ¿Qué archivo de tu proyecto conoce `invokeMethodAsync`? Si hay más de uno, ¿cómo probás el mapa sin .NET?
  *Pista:* [T-N4.10.1, parte 2](#t-n4-10-1), la primera pregunta y su «Qué no es»; la batería, en [T-N4.10.4, parte 2](#t-n4-10-4).
- Te pasan un `mapa.js` que llama a `DotNet.invokeMethodAsync` desde el manejador del clic: ¿qué separás, y qué comprobación de la parte 4 te dice que quedó bien separado?
  *Pista:* [T-N4.10.1, parte 2](#t-n4-10-1), la segunda pregunta; en la parte 4, las órdenes del paso 1 y «Se leen así».
- ¿Por qué `main.js` se traduce sin empaquetar, y qué pasaría con el tamaño y con las instancias si trajera Leaflet adentro?
  *Pista:* [T-N4.10.1, parte 2](#t-n4-10-1), el párrafo de `main.ts` en la segunda pregunta; en la parte 4, «Se leen así» y el `WeakMap` de `tramos.ts`.
- ¿Cuándo no aplica? Cuando el JavaScript es corto, propio y sin dependencias, como el de [T-N4.6.1](#t-n4-6-1): un módulo en `wwwroot` alcanza, y montar otro proyecto con su construcción es costo sin ganancia.
  *Pista:* [T-N4.6.1](#t-n4-6-1), y el primer «Qué no es» de [T-N4.10.1, parte 2](#t-n4-10-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `mapa.js` copiado a mano en `wwwroot/js/` del panel | `mapa.js` sale de `npm run build` y la biblioteca lo copia en su construcción ([T-N4.10.3](#t-n4-10-3)) |
| El manejador del clic de Leaflet llama a `invokeMethodAsync` | El bundle llama a `alActivar(acuse)`; sólo `main.js` habla con .NET |
| `export * from "./tramos.js"` | Cada entrada exporta sólo `montar`, `render`, `activar` y `destruir` |
| `document.getElementById("mapa")` adentro del bundle | El bundle recibe el elemento en cada operación |

**Antipatrones.** El mismo bundle construido por dos proyectos distintos (el panel y la biblioteca): dos salidas que nadie garantiza iguales. Una URL de un tercero escrita en el bundle. «Compila, entonces anda»: los tipos de TypeScript no ven el lado C#.

**Puntos clave.**
- Dos artefactos de una misma construcción: el bundle dibuja; la capa de interop es la única que habla con .NET.
- El núcleo separado del dibujo permite probar el mapa sin navegador.
- Las comprobaciones corren sobre `dist/`, lo que de verdad se sirve, no sobre la fuente.

#### 7. Anexo

Ficha de los artefactos de un proyecto de bundle (sin archivo propio en la guía):

| Campo | Pregunta que lo completa | En EJ-N4.21 |
| --- | --- | --- |
| Entrada del bundle | ¿Qué archivo exporta las operaciones del contrato, y nada más? | `src/mapa.ts` → `dist/mapa.js` |
| Entrada de la capa de interop | ¿Qué archivo es el único que recibe la referencia .NET? | `src/main.ts` → `dist/main.js` |
| Dependencias de ejecución | ¿Qué biblioteca viaja dentro del bundle, con qué versión exacta? | `leaflet` 1.9.4 |
| Frontera hacia afuera | ¿Pide algo a la red o al almacenamiento? ¿Con qué comprobación lo sabés? | No; `grep -c` sobre `src/` |
| Superficie | ¿Qué exporta cada artefacto? | `montar`, `render`, `activar`, `destruir` |

**Lista de verificación.**
- [ ] `grep -c 'from "./mapa.js"' dist/main.js` da 1, y `main.js` no nombra la biblioteca de terceros.
- [ ] Ningún archivo del bundle llama a `invokeMethodAsync`.
- [ ] El bundle recibe el elemento en cada operación; montar dos veces deja una sola instancia.
- [ ] El código propio no usa red ni almacenamiento, o lo declara.
- [ ] El dibujo en un navegador está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- Microsoft Learn, *Call JavaScript functions from .NET methods in ASP.NET Core Blazor* (`MS-JS`), https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0 (consultada el 2026-12-09), «JavaScript isolation in JavaScript modules».
- Leaflet, *Download / Install* (`LF-INS`), https://leafletjs.com/install.html (consultada el 2026-12-08).
- `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/SALIDA.md` del repositorio de guías, paso 1 (corrida del 2026-12-09, `node:22-alpine` con Node 22.23.5).

<a id="t-n4-10-2"></a>
### T-N4.10.2 El contrato entre los dos lenguajes

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · C2, C5 · Ejemplos: EJ-N4.21 (AC, ejemplo base: pruebas .NET, falla F1 y falla F3, corridas el 2026-12-09; el viaje en un navegador, también)

#### 1. Resumen ejecutivo

**Qué se aprende.** Qué tiene que coincidir entre TypeScript y C# para que el clic sobre un tramo llegue a la página, cómo se escribe esa coincidencia en dos archivos hermanos y qué componente Razor sostiene los dos lados durante la vida de la página.

**Qué se necesita.** [T-N4.10.1](#t-n4-10-1) y [T-N4.6.1](#t-n4-6-1) (el ciclo de vida del import y de la liberación).

C# y TypeScript no se compilan uno contra el otro. Cada lado puede compilar sin errores y el clic no llegar nunca. Lo que cruza la frontera es JSON: la vista que C# manda para dibujar y el acuse que vuelve cuando la persona toca el tramo. Esta sección escribe ese contrato dos veces, una por lenguaje, le pone un número de versión que los dos lados comparan, y muestra con una falla provocada lo que pasa cuando un solo literal no coincide.

#### 2. Definición

Dos términos de apoyo. **`DotNetObjectReference`** es la envoltura de un objeto .NET que se le pasa a JavaScript para que pueda llamar sus métodos marcados con `[JSInvokable]`; en el JSON viaja como `{"__dotNetObject":1}` (medido en las pruebas de la parte 4). El **acuse** es el mensaje que vuelve de JavaScript cuando la persona toca un tramo: qué tramo, con qué versión del contrato y cuándo.

**¿Qué tiene que coincidir entre C# y TypeScript para que el clic sobre un tramo llegue a la página, si ningún compilador lo comprueba?**

**Respuesta: el contrato: los tipos de la vista y del acuse, declarados una vez en cada lenguaje (`contrato.ts` y `Contrato.cs`), con un número de versión que los dos lados comparan y el nombre literal del método por el que JavaScript llama a C#.**

Resuelve la falla silenciosa. Cinco cosas tienen que coincidir y ninguna la verifica un compilador:
- **Los nombres de los campos.** En C# van en PascalCase (`Latitud`, `Codigo`) y en TypeScript en camelCase (`latitud`, `codigo`). La serialización de la interop los traduce: en las pruebas, la vista sale de C# como `{"tramos":[{"id":…,"codigo":"RN99990040","puntos":[{"latitud":-38.9516,…}]}],"version":1}`, y el acuse en camelCase entra al registro `AcuseDeActivacion` de C#.
- **La ausencia.** Un campo que C# puede mandar nulo (`string? Codigo`) se declara `codigo: string | null` en TypeScript, no `codigo?: string`: el campo siempre está, y la falta del dato se dice con `null`. Lo que se midió es otra cosa: si `activar` recibe un id que la vista no trae, arma igual un acuse, con `codigo` en `null` (la prueba «un tramo que la vista no trae», parte 4 de [T-N4.10.4](#t-n4-10-4)). Un tramo de la vista con `codigo` en `null` (C5, dato parcial) también se midió: el fixture trae uno, C# lo manda con `"codigo":null` (la vista sigue igual al fixture en las pruebas .NET), y en un navegador se dibuja y vuelve con su acuse: «Llegó el acuse: tocaste el tramo (sin código).» (`SALIDA.md` §11).
- **La versión.** `VERSION_DEL_CONTRATO = 1` y `Contrato.Version = 1`. El bundle rechaza una vista con otra versión, y el componente rechaza un acuse con otra versión: medido en las dos pruebas «otra versión del contrato».
- **El nombre del método.** `metodo = "TramoActivado"` en `main.ts` y `[JSInvokable(Contrato.AlActivar)]` en C#, con `AlActivar = "TramoActivado"`. JavaScript llama por ese texto, no por el nombre del método C# (`RecibirAcuse`).
- **La ruta del módulo.** `./_content/Tramos.Mapa/js/main.js`, que sale del nombre del paquete de la biblioteca. La forma la da la fuente oficial: «`./_content/{PACKAGE ID}/{SCRIPT PATH AND FILE NAME (.js)}`» (`MS-JS`).

**Qué no es:** un tipo generado de un lado al otro (un `.d.ts` producido desde C#, o clases C# generadas desde TypeScript): ataría las dos herramientas de construcción, y el ejemplo no lo usa. Tampoco es un tercer archivo «de referencia» al lado de los dos: serían tres declaraciones que divergen sin que nada falle (criterio de esta guía). Lo que se usa es una regla de trabajo: los dos archivos cambian en el mismo commit, y lo que confirma que coinciden es la ejecución ([T-N4.10.4](#t-n4-10-4)).

**¿Qué pieza del lado .NET le presta un lugar al mapa en la página y se ocupa de abrirlo, alimentarlo y cerrarlo?**

**Respuesta: un componente envoltorio de la biblioteca, `MapaTramo.razor`, que importa `main.js` después del primer render, le pasa el elemento y una `DotNetObjectReference`, le manda la vista, recibe el acuse con `[JSInvokable]` y en `DisposeAsync` destruye el mapa, libera el módulo y suelta la referencia.**

Es el ciclo de [T-N4.6.1](#t-n4-6-1) con dos pasos más: la referencia .NET, que JavaScript usa para llamar de vuelta, y la vista, que se manda entera cada vez que cambia. Las dos reglas del ciclo vienen de la fuente oficial: «During prerendering, calling into JavaScript (JS) isn't possible» (`MS-JS`), así que el import va en `OnAfterRenderAsync`; y «JS interop calls can't be issued after Blazor's SignalR circuit is disconnected» (`MS-JS`), así que `DisposeAsync` atrapa `JSDisconnectedException`. El orden de la liberación importa: primero `destruir` y la liberación del módulo, dentro del `try`; después, siempre, `referencia.Dispose()`, fuera del `try`, para que JavaScript no pueda volver a llamar a un componente descartado (medido: después de descartar, la llamada de JavaScript da «There is no tracked object with id '1'»). **Qué no es:** la página del panel: `MapaTramo` no sabe para qué se usa el acuse; lo entrega por un `EventCallback` (`AlActivarTramo`), y la página decide.

```mermaid
sequenceDiagram
  participant P as Página /mapa (C#)
  participant C as MapaTramo (biblioteca)
  participant J as main.js
  participant B as mapa.js (Leaflet)
  C->>J: import("./_content/Tramos.Mapa/js/main.js") tras el primer render
  C->>J: montar(elemento, DotNetObjectReference)
  C->>J: render(elemento, vista)
  J->>B: montar / render
  B-->>J: alActivar(acuse) al tocar la línea
  J->>C: invokeMethodAsync("TramoActivado", acuse)
  C->>C: compara la versión
  C->>P: AlActivarTramo(acuse)
```

El artefacto de esta sección son los dos archivos del contrato y el envoltorio. Cómo se construye y se entrega todo con un comando es la pregunta de [T-N4.10.3](#t-n4-10-3).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Tocar el tramo `RN99990040` devuelve a C# su id y su código | C2: el acuse viaja por el circuito del panel Interactive Server |
| E2 | La forma del contrato (vista entera, acuse plano) sirve igual para un bacheo; el ejemplo no lo implementa | — |
| E3 | La capa GeoJSON de [T-N9.4.6](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-6) y [T-N9.4.7](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-4-7) se monta sobre este contrato: allí cambia **qué** cruza; acá, **cómo** | C3: Bloques 1 y 2 |
| E4 | El contrato no depende de la computadora: viaja con el repositorio | — |
| E5 | Mismo contrato en el contenido WebAssembly de la guía 7 ([T-N9.5.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-5-2)) | C2: sin circuito; no medido aquí, SIN VERIFICAR |
| E6, E7 | No aplica: no deciden qué cruza entre C# y JavaScript | — |

C5 entra por la ausencia: el contrato deja que un tramo con datos parciales llegue con `codigo` en `null`, y se dibuja igual (`SALIDA.md` §11). En C1, con B la historia que lo pide es, por ejemplo, «como analista quiero tocar un tramo y ver su ficha» (ILUSTRATIVO: el caso no la trae en esta versión); con C, el contrato de esta sección entra a la especificación y no se da por bueno sin el viaje de [T-N4.10.4](#t-n4-10-4) (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N4.21** (ver la apertura del capítulo). Esta sección usa los dos archivos del contrato, el envoltorio, la página del panel y los pasos 6, 7 y 8 (F1 y F3) de `SALIDA.md`. Todo se escribe a mano.

El contrato, lado TypeScript:

```typescript
// mapa-tramo/src/contrato.ts
// El contrato del lado de TypeScript. Su hermano es Contrato.cs, en la biblioteca Razor (Tramos.Mapa).
// Ninguno importa al otro ni se genera del otro: si uno cambia, el otro cambia en el mismo commit.
// Ningún compilador compara los dos lados: los comparan, al correr, la batería (npm test) y la prueba del viaje (dotnet test).

/** La versión del contrato. Viaja en la vista y en el acuse, y cada lado la compara con la suya. */
export const VERSION_DEL_CONTRATO = 1;

export interface PuntoDto {
  latitud: number;
  longitud: number;
}

/** Un tramo, dibujado como una línea y sin fondo. `codigo` llega null si el tramo vino incompleto. */
export interface TramoEnMapaDto {
  id: string;
  codigo: string | null;
  puntos: PuntoDto[];
}

/** Lo que .NET manda para dibujar: la vista entera, cada vez. */
export interface VistaDto {
  version: number;
  tramos: TramoEnMapaDto[];
}

/** Lo que vuelve a .NET cuando la persona toca un tramo. */
export interface AcuseDeActivacion {
  tipo: "tramo-activado";
  version: number;
  id: string;
  codigo: string | null; // null también si la vista no traía ese tramo
  momento: string; // ISO 8601, con la hora del navegador
}

export interface OpcionesDeMontaje {
  alActivar?: (acuse: AcuseDeActivacion) => void;
}
```

El contrato, lado C#, en la biblioteca `src/EJ-N4.21.Tramos.Mapa/`:

```csharp
// src/EJ-N4.21.Tramos.Mapa/Contrato.cs
namespace Tramos.Mapa;

// El contrato del lado de .NET. Su hermano es mapa-tramo/src/contrato.ts.
// Ninguno importa al otro ni se genera del otro: si uno cambia, el otro cambia en el mismo commit.
// Los nombres van en PascalCase acá y en camelCase allá: la serialización de la interop los traduce.

public static class Contrato
{
    /// <summary>La versión del contrato. Viaja en la vista y en el acuse, y cada lado la compara con la suya.</summary>
    public const int Version = 1;

    /// <summary>El nombre con que main.js llama a .NET. Es el mismo literal que el valor por omisión de «metodo» en main.ts.</summary>
    public const string AlActivar = "TramoActivado";

    public const string TipoTramoActivado = "tramo-activado";
}

public sealed record PuntoDto(double Latitud, double Longitud);

/// <summary>Un tramo, dibujado como una línea y sin fondo. Codigo es null si el tramo vino incompleto.</summary>
public sealed record TramoEnMapaDto(Guid Id, string? Codigo, IReadOnlyList<PuntoDto> Puntos);

/// <summary>Lo que .NET manda para dibujar: la vista entera, cada vez.</summary>
public sealed record VistaDto(IReadOnlyList<TramoEnMapaDto> Tramos)
{
    public int Version { get; init; } = Contrato.Version;
}

/// <summary>Lo que vuelve de JavaScript cuando la persona toca un tramo. Momento es la hora del navegador, en ISO 8601.</summary>
public sealed record AcuseDeActivacion(string Tipo, int Version, Guid Id, string? Codigo, string Momento);
```

El envoltorio, con su hoja aislada (Leaflet ocupa el contenedor, pero no le da alto) y sus `@using`:

```razor
@* src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor *@
@implements IAsyncDisposable
@inject IJSRuntime JS

@* El envoltorio no dibuja nada: le presta un elemento al mapa y sostiene el ciclo de vida de los dos lados. *@
<div @ref="contenedor" class="mapa-tramo" role="region" aria-label="Mapa del tramo"></div>

@code {
    // La ruta sale del PackageId de esta biblioteca (Tramos.Mapa): si cambia el PackageId, cambia la ruta.
    private const string RutaDelModulo = "./_content/Tramos.Mapa/js/main.js";

    private ElementReference contenedor;
    private IJSObjectReference? modulo;
    private DotNetObjectReference<MapaTramo>? referencia;
    private VistaDto? vistaDibujada;

    [Parameter, EditorRequired] public VistaDto Vista { get; set; } = default!;

    [Parameter] public EventCallback<AcuseDeActivacion> AlActivarTramo { get; set; }

    protected override async Task OnAfterRenderAsync(bool primeraVez)
    {
        if (primeraVez)
        {
            // Recién acá hay navegador: en el prerender, la página se arma en el servidor y no hay JavaScript.
            modulo = await JS.InvokeAsync<IJSObjectReference>("import", RutaDelModulo);
            referencia = DotNetObjectReference.Create(this);
            await modulo.InvokeVoidAsync("montar", contenedor, referencia);
        }

        if (modulo is not null && !ReferenceEquals(Vista, vistaDibujada))
        {
            await modulo.InvokeVoidAsync("render", contenedor, Vista);
            vistaDibujada = Vista;
        }
    }

    // main.js llama a este método por el nombre del atributo, no por el del método.
    [JSInvokable(Contrato.AlActivar)]
    public async Task RecibirAcuse(AcuseDeActivacion acuse)
    {
        if (acuse.Version != Contrato.Version)
        {
            throw new InvalidOperationException(
                $"Contrato del mapa: el acuse trae la versión {acuse.Version} y esta biblioteca entiende la {Contrato.Version}.");
        }

        await AlActivarTramo.InvokeAsync(acuse);
    }

    public async ValueTask DisposeAsync()
    {
        if (modulo is not null)
        {
            try
            {
                await modulo.InvokeVoidAsync("destruir", contenedor);
                await modulo.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // El circuito ya se cerró: del otro lado no queda navegador al que pedirle nada.
            }
        }

        // Siempre, aunque el circuito esté cerrado: deja de retener este componente para JavaScript.
        referencia?.Dispose();
    }
}
```

```css
/* src/EJ-N4.21.Tramos.Mapa/MapaTramo.razor.css */
/* El mapa necesita alto: Leaflet ocupa el contenedor y no le da tamaño. */
.mapa-tramo {
    height: 20rem;
    border: 1px solid #c8c8c8;
}
```

```razor
@* src/EJ-N4.21.Tramos.Mapa/_Imports.razor *@
@using Microsoft.AspNetCore.Components.Web
@using Microsoft.JSInterop
```

`ReferenceEquals(Vista, vistaDibujada)` hace que la vista se mande sólo cuando la página pasa otra: la vista se reemplaza entera, nunca se modifica en partes.

La página del panel, en `src/EJ-N4.21.Tramos.Panel/` (un panel creado con la plantilla `blazor`, que referencia la biblioteca y suma `@using Tramos.Mapa` a `Components/_Imports.razor`):

```razor
@* src/EJ-N4.21.Tramos.Panel/Components/Pages/Mapa.razor *@
@page "/mapa"
@rendermode InteractiveServer
@using System.Text.Json

<PageTitle>Mapa del tramo</PageTitle>

<h1>Mapa del tramo</h1>
<p>Tocá la línea del tramo: el mapa (JavaScript) avisa a esta página (C#), y la página muestra el acuse.</p>

<MapaTramo Vista="vista" AlActivarTramo="Registrar" />

<p id="acuse">@mensaje</p>

@* El viaje: la vista que salió de C# y el acuse que volvió. Es la forma del fixture del proyecto del bundle. *@
<pre id="viaje">@viaje</pre>

@code {
    // Dos tramos ILUSTRATIVOS, los mismos de mapa-tramo/fixture/viaje.json; el segundo llegó sin código.
    private readonly VistaDto vista = new([
        new TramoEnMapaDto(
            Guid.Parse("6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31"),
            "RN99990040",
            [new(-38.9516, -68.0591), new(-38.9475, -68.042), new(-38.9433, -68.0287)]),
        new TramoEnMapaDto(
            Guid.Parse("b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07"),
            null,
            [new(-38.9601, -68.0552), new(-38.9574, -68.0405), new(-38.9549, -68.0302)])
    ]);

    private string mensaje = "Todavía no tocaste ningún tramo.";
    private string viaje = "";

    // Las mismas convenciones que la interop: nombres en camelCase.
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private void Registrar(AcuseDeActivacion acuse)
    {
        mensaje = $"Llegó el acuse: tocaste el tramo {acuse.Codigo ?? "(sin código)"}.";
        viaje = JsonSerializer.Serialize(new { vista, acuse }, Web);
    }
}
```

En `Components/App.razor` del panel se suma una línea al `<head>`, para la hoja de Leaflet que sirve la biblioteca:

```razor
<link rel="stylesheet" href="@Assets["_content/Tramos.Mapa/css/leaflet.css"]" />
```

**Lo que dicen las pruebas .NET** (extracto de `SALIDA.md`, paso 6; cómo se arman, en [T-N4.10.4](#t-n4-10-4)). La orden, en el contenedor del SDK: `dotnet test EJ-N4.21-Costura-Mapa.slnx --no-build --logger "console;verbosity=detailed"`. La vista sale de C# en camelCase y la referencia viaja como `__dotNetObject`: eso lo produce la serialización real de .NET. El elemento como `__internalId` lo pone, en estas pruebas, el convertidor del propio doble, para imitar al panel (el doble, en [T-N4.10.4](#t-n4-10-4)); en el panel se midió aparte, en un navegador, y es la misma forma (abajo). La llamada que hizo `main.js` llega al `EventCallback`; un acuse con otra versión no llega:

```text
  JS ← import(["./_content/Tramos.Mapa/js/main.js"])
  JS ← modulo.montar([{"__internalId":"79fb05cc-…"},{"__dotNetObject":1}])
  JS ← modulo.render([{"__internalId":"79fb05cc-…"},{"tramos":[{"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","puntos":[{"latitud":-38.9516,"longitud":-68.0591},…]}],"version":1}])
  main.js llamó a «TramoActivado» con [{"tipo":"tramo-activado","version":1,"id":"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31","codigo":"RN99990040","momento":"2026-12-09T10:40:18.369Z"}]
  .NET respondió: Success=True
  EventCallback recibió: AcuseDeActivacion { Tipo = tramo-activado, Version = 1, Id = 6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31, Codigo = RN99990040, Momento = 2026-12-09T10:40:18.369Z }
  …
  .NET respondió: Success=False Contrato del mapa: el acuse trae la versión 2 y esta biblioteca entiende la 1.
  …
  JavaScript llama después de descartar: There is no tracked object with id '1'. Perhaps the DotNetObjectReference instance was already disposed. (Parameter 'dotNetObjectId')
Total tests: 6
     Passed: 6
```

(Los ids de elemento se acortaron con «…».)

**Falla F1: el nombre del método distinto de un lado** (`SALIDA.md` §8, F1). Se cambia sólo el valor por omisión en `main.ts`:

```text
-export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "TramoActivado"): void {
+export function montar(contenedor: HTMLElement, referencia: ReferenciaDotNet, metodo = "AlActivarTramo"): void {
```

`tsc` pasa, el bundle se construye y la batería da 7 de 7: no sabe qué nombre espera .NET. La llamada que dejó (`"metodo": "AlActivarTramo"`) se despacha en la prueba del viaje, y ahí falla:

```text
  .NET respondió: Success=False ArgumentException The type 'MapaTramo' does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")].
  Failed El_viaje_lo_que_main_js_manda_llega_al_EventCallback [257 ms]
Test Run Failed.
```

Ningún compilador vio la diferencia; la vio una ejecución. En un navegador, ese rechazo volvería a la promesa de `invokeMethodAsync`, que `main.js` atrapa y deja en la consola como «El acuse no llegó a .NET»: lo mide la batería con un doble; en un navegador, SIN VERIFICAR.

**Falla F3: el import en `OnInitializedAsync`** (`SALIDA.md` §8, F3). Es la falla de [T-N4.6.1](#t-n4-6-1), ahora en un componente de biblioteca: compila con un aviso (CS8604, posible nulo) y la página `/mapa` da 500, con «System.InvalidOperationException: JavaScript interop calls cannot be issued at this time. This is because the component is being statically rendered.» en el registro del panel, en `MapaTramo.OnInitializedAsync() … line 22`.

**El viaje completo en un navegador** (`SALIDA.md` §11): de la línea tocada al texto de `#acuse`, por el circuito. Lo que viaja por él tiene la forma que imita el doble: de .NET al navegador, el elemento como `{"__internalId":"…"}` y la referencia como `{"__dotNetObject":2}`; del navegador a .NET, `TramoActivado` con el acuse. Los mensajes del circuito son binarios; el guion cambia por `·` los bytes que no son texto.

```text
== El panel (Blazor, Interactive Server): http://localhost:5261/mapa
  la página respondió 200
  antes del circuito, #acuse dice: «Todavía no tocaste ningún tramo.»
  Leaflet dibujó 2 líneas; el contenedor quedó con class="mapa-tramo leaflet-container leaflet-touch leaflet-fade-anim leaflet-grab leaflet-touch-drag leaflet-touch-zoom"
  clic en la línea 1, en (502, 218): el medio del trazo
  #acuse: «Llegó el acuse: tocaste el tramo RN99990040.»
  clic en la línea 2, en (515, 366): el medio del trazo
  #acuse: «Llegó el acuse: tocaste el tramo (sin código).»
  …
  los mensajes del circuito que llevan la referencia al elemento o la llamada a .NET:
    servidor → navegador [__internalId] …r·····JS.BeginInvokeJS···montar·N[{"__internalId":"b30c8fad-2ada-4697-9590-2177337c7fc6"},{"__dotNetObject":2}]····…
    …
    navegador → servidor [TramoActivado] …·······BeginInvokeDotNetFromJS··2··TramoActivado··[{"tipo":"tramo-activado","version":1,"id":"b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07","codigo":null,"momento":"2026-12-09T13:37:45.873Z"}]…
```

#### 5. Preguntas guía

- Si agregás al acuse el campo `progresiva`, ¿qué archivos cambian en el mismo commit, y qué prueba fallaría si te olvidás de uno?
  *Pista:* [T-N4.10.2, parte 2](#t-n4-10-2), el «Qué no es» del contrato; las pruebas que leen el fixture, en [T-N4.10.4, parte 4](#t-n4-10-4).
- Un compañero renombra `RecibirAcuse` a `AlRecibirAcuse` en C#. ¿Se rompe el clic? ¿Y si cambia el texto de `Contrato.AlActivar`?
  *Pista:* [T-N4.10.2, parte 2](#t-n4-10-2), «El nombre del método»; en la parte 4, la falla F1.
- ¿Por qué `codigo` es `string | null` y no `codigo?: string`? Si `activar` recibe un id que la vista no trae, arma igual un acuse con `codigo` en `null`: ¿qué mostraría la página `/mapa` con ese acuse, y te parece bien que llegue?
  *Pista:* [T-N4.10.2, parte 2](#t-n4-10-2), «La ausencia», y el párrafo de C5 en la parte 3.
- ¿En qué orden libera `MapaTramo` lo que tomó, y qué pasa si JavaScript llama después de descartar?
  *Pista:* [T-N4.10.2, parte 2](#t-n4-10-2), la segunda pregunta; en la parte 4, `DisposeAsync` de `MapaTramo.razor` y la última línea del extracto del paso 6.
- ¿Cuándo no aplica? Cuando no hay vuelta: si el JavaScript sólo recibe datos y nunca llama a C#, no hace falta `DotNetObjectReference` ni el nombre del método; basta la mitad del contrato que va hacia JavaScript, como en [T-N4.6.1](#t-n4-6-1).
  *Pista:* el término `DotNetObjectReference` en [T-N4.10.2, parte 2](#t-n4-10-2).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| `[JSInvokable]` sin nombre, y `main.ts` llama por el nombre del método C# | `[JSInvokable(Contrato.AlActivar)]` y el mismo literal en `main.ts`, con un comentario que nombra al hermano |
| `codigo?: string` en TypeScript para un `string?` de C# | `codigo: string \| null` |
| Un campo `version` que nadie compara | La versión comparada en `render` y en `RecibirAcuse`, con una prueba de cada lado |
| `catch (Exception)` en `DisposeAsync`, o `referencia.Dispose()` dentro del `try` | Se atrapa sólo `JSDisconnectedException`, y la referencia se suelta siempre, fuera del `try` |

**Antipatrones.** Un `[JsonPropertyName]` de un solo lado, que deja un campo vacío sin error (criterio de esta guía, no medido en el ejemplo). El contrato en tres archivos. Dar la costura por buena porque los dos lados compilan.

**Puntos clave.**
- Dos declaraciones, una por lenguaje, que cambian juntas; ninguna se genera de la otra.
- Cinco cosas tienen que coincidir: nombres, ausencia, versión, nombre del método y ruta del módulo.
- El envoltorio importa tras el primer render, suelta la referencia siempre y entrega el acuse por un `EventCallback`.
- La coincidencia la prueba una ejecución: F1 pasa el compilador y la batería, y la atrapa la prueba del viaje.

#### 7. Anexo

Plantilla comentada del contrato (dos archivos hermanos):

| Campo | Pregunta que lo completa | TypeScript | C# |
| --- | --- | --- | --- |
| Versión | ¿Qué número cambia cuando cambia la forma, y quién lo compara? | `VERSION_DEL_CONTRATO` | `Contrato.Version` |
| Vista | ¿Qué manda C# para dibujar, entero, cada vez? | `VistaDto` | `record VistaDto` |
| Acuse | ¿Qué vuelve cuando la persona actúa, y con qué hora? | `AcuseDeActivacion` | `record AcuseDeActivacion` |
| Ausencia | ¿Qué campos pueden llegar nulos? | `T \| null` | `T?` |
| Nombre del método | ¿Con qué texto llama JavaScript a C#? | `metodo = "…"` en `main.ts` | `[JSInvokable(Contrato.AlActivar)]` |
| Ruta del módulo | ¿Qué nombre de paquete tiene la biblioteca? | — | `./_content/<nombre>/js/main.js` |

**Lista de verificación.**
- [ ] `grep -o 'JSInvokable([^)]*)'` en el `.razor` y `grep -o 'metodo = "[^"]*"' src/main.ts` dan el mismo nombre (directo o por la constante).
- [ ] La versión es igual en los dos archivos y cada lado la compara.
- [ ] Todo campo nulo de C# es `| null` en TypeScript.
- [ ] El segmento de `_content/<nombre>/` del envoltorio es el nombre del paquete de la biblioteca.
- [ ] `DisposeAsync` destruye, libera el módulo y suelta la referencia, en ese orden.
- [ ] El viaje en un navegador está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- `MS-JS` (ver [T-N4.10.1](#t-n4-10-1)): «Prerendering», «JavaScript isolation in JavaScript modules» y la ruta `_content/{PACKAGE ID}`.
- `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/SALIDA.md` del repositorio de guías, pasos 6 y 8 (F1, F3), corrida del 2026-12-09 con `mcr.microsoft.com/dotnet/sdk:10.0.403`.

<a id="t-n4-10-3"></a>
### T-N4.10.3 La cadena de construcción

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · C2; E4 · Ejemplos: EJ-N4.21 (AC, ejemplo base: build sin Node, build desde limpio, fallas F2 y F4, corridos el 2026-12-09; el comando único con Node y el SDK juntos, SIN VERIFICAR)

#### 1. Resumen ejecutivo

**Qué se aprende.** A hacer que la construcción de .NET construya también el bundle, que lo deje entre los archivos que el panel sirve desde la primera pasada, y que falle con un mensaje claro cuando falta Node o cuando Node no es el pedido.

**Qué se necesita.** [T-N4.10.1](#t-n4-10-1); la idea de un proyecto `.csproj` ([U-N1.1](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-1)).

Quien clona el repositorio corre `dotnet build`. Si el bundle se construye con un paso aparte que hay que recordar, el día que alguien lo olvide el panel se construye igual, verde, sin el mapa. Esta sección pone la construcción del bundle dentro de la biblioteca Razor, con tres pasos con nombre, y muestra con dos fallas provocadas lo que se rompe cuando un paso está mal: un 404 que aparece sólo al publicar desde limpio, y un `npm ci` que se niega a arrancar con otro Node.

#### 2. Definición

Cuatro términos de apoyo. Un **target de MSBuild** es un paso con nombre de la construcción de .NET, con tareas adentro (copiar, ejecutar un programa), que se ordena con `BeforeTargets`, `AfterTargets` y `DependsOnTargets`. El **archivo de bloqueo** (`package-lock.json`) fija la versión exacta de cada paquete de npm, incluidas las dependencias de las dependencias. El **manifiesto de estáticos** es la lista de archivos que el panel sabe servir bajo `_content/…`; en la biblioteca es `obj/<configuración>/net10.0/staticwebassets.build.json`. Y el **único generador** es el proyecto que construye un artefacto; los demás sólo lo usan.

**¿Qué hace que un clon limpio construya el panel con el mapa adentro sin un paso a mano?**

**Respuesta: una cadena de construcción en la que la biblioteca Razor es el único generador del bundle: su `dotnet build` corre `npm ci` y `npm run build` cuando cambió alguna fuente, copia la salida a su `wwwroot` y la declara como estático dentro de un target.**

Resuelve el paso olvidado y el bundle viejo. Tres targets, cada uno con una tarea:

```mermaid
flowchart LR
  F["Fuentes de mapa-tramo/<br/>src/*.ts · package.json · package-lock.json · tsconfig.json"] --> C{"ConstruirBundle<br/>¿cambió alguna fuente?"}
  C -->|sí: hace falta Node| N["npm ci + npm run build"] --> D["mapa-tramo/dist/"]
  C -->|no: se salta| D
  D --> E["EntregarBundle<br/>copia a wwwroot/js y wwwroot/css"]
  E --> R["DeclararArtefactos<br/>los suma como estáticos"]
  R --> M["manifiesto de estáticos<br/>_content/Tramos.Mapa/…"]
  M --> P["Panel (referencia la biblioteca)"]
```

- **`ConstruirBundle`** lleva `Inputs` (todas las fuentes del bundle, el archivo de bloqueo y la configuración) y `Outputs` (los tres archivos de `dist/`): MSBuild lo salta si las salidas son más nuevas que las entradas. Medido: con `dist/` al día y sin Node, el build da «Skipping target "ConstruirBundle" because all output files are up-to-date with respect to the input files» (`SALIDA.md`, paso 5). Si tiene que correr y no hay Node, se corta con un mensaje propio (paso 4).
- **`EntregarBundle`** copia `dist/` a `wwwroot/js/` y `wwwroot/css/` de la biblioteca. Esa copia no se versiona (`.gitignore`): la hace la construcción.
- **`DeclararArtefactos`** suma los archivos copiados a los ítems `Content` **dentro de un target**. El motivo está en cómo trabaja MSBuild: primero evalúa el proyecto y después ejecuta; en la evaluación «no actual build actions occur», y en esa fase se procesan los ítems de afuera de los targets: «Items defined inside a target are handled differently from items outside any target. In this phase, items outside any target, and their associated metadata, are processed» (Microsoft Learn, *How MSBuild builds projects*). El comodín `wwwroot/**` del SDK se evalúa antes de que `EntregarBundle` copie nada; en un build desde limpio, no ve los archivos recién copiados. Los ítems de adentro de un target se evalúan al ejecutarse: «properties and items that are defined within targets are evaluated together in a single phase in the order in which they appear» (misma página).

La versión de Node se escribe **en un solo lugar**, `engines` de `package.json`, y `.npmrc` con `engine-strict=true` hace que `npm ci` se niegue a instalar con otra versión (medido en F4). `npm ci` instala desde el archivo de bloqueo: «If dependencies in the package lock do not match those in package.json, npm ci will exit with an error», y «It will never write to package.json or any of the package-locks: installs are essentially frozen» (npm Docs, *npm-ci*). **Qué no es:**
- Un paso previo documentado en el README («antes de `dotnet build`, corré `npm run build`»): es el paso que se olvida (criterio de esta guía).
- Versionar `dist/` o `wwwroot/js/`: la salida se reconstruye desde su fuente; versionada, queda desincronizada sin que nada falle.
- `npm install` en la construcción: puede reescribir el archivo de bloqueo; `npm ci` no.
- Declarar los archivos con un `<Content Include="wwwroot/js/*.js" />` fuera de un target: es la falla F2 de la parte 4.

**¿Qué hace la construcción en una máquina, o en un contenedor, que no tiene Node?**

**Respuesta: si `dist/` está al día, construye igual, porque `ConstruirBundle` se salta; si no, se corta con un mensaje que dice qué falta y cómo construir el bundle aparte.**

Resuelve el error críptico (un «node: not found» con código 127) y abre una forma de construir en dos etapas: una con Node, que deja `dist/`, y otra con el SDK, que la recibe. Así se corrió EJ-N4.21, con dos imágenes. **Qué no es:** una construcción que entrega el panel sin mapa en silencio: sin `dist/` y sin Node, el build falla, no sigue. La versión en un solo contenedor con Node y el SDK juntos, donde `dotnet build` corre también `npm ci`, no se corrió: SIN VERIFICAR (`SALIDA.md` §10).

El artefacto de esta sección es el `.csproj` de la biblioteca con sus tres targets, y el `package.json` con su bloqueo. Cómo se sabe, cuando el clic no llega, de qué lado está la falla, es la pregunta de [T-N4.10.4](#t-n4-10-4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | El panel con el mapa del tramo se construye con `dotnet build` | C2: panel web |
| E2 | Igual que E1; el bacheo no suma pasos | — |
| E3 | El mapa del Bloque 1 ([U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4)) usa esta misma cadena: un solo generador del bundle | C3: Bloques 1 y 2 |
| E4 | Levantar en otra computadora «sólo con contenedores y sin pasos a mano» pide Node en la etapa que construye el bundle; la imagen del SDK no lo trae (medido: `command -v node` no encuentra Node en ella, parte 4). Lo trata el complemento de Entorno ([U-N6.5](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-5)) | Con las versiones fijas de la parte 4; la imagen en dos etapas no se construyó: SIN VERIFICAR |
| E5 | La guía 7 construye su contenido con la misma idea ([T-N9.5.2](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#t-n9-5-2)) | C2: captura MAUI |
| E6, E7 | No aplica: no deciden cómo se construye el panel | — |

En C1 no hay diferencia: con B o con C, la cadena es la misma. Con C, criterio de esta guía: la especificación dice «un comando construye todo desde limpio» y la tarea no se da por cumplida sin el paso 5 de `SALIDA.md` (el manifiesto con `main.js` en el primer build).

#### 4. Ejemplos concretos

**EJ-N4.21** (ver la apertura del capítulo). Esta sección usa los pasos 4 y 5 y las fallas F2 y F4 de `SALIDA.md`. Todo se escribe a mano, salvo `package-lock.json`, que lo genera una vez `npm install` y después sólo lee `npm ci`.

`mapa-tramo/package.json`:

```json
{
  "name": "tramos-mapa",
  "version": "0.1.0",
  "private": true,
  "type": "module",
  "engines": {
    "node": ">=22.23.5 <23"
  },
  "scripts": {
    "build": "tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild src/main.ts --format=esm --outfile=dist/main.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css",
    "test": "tsc -p tsconfig.pruebas.json && node --test build/pruebas/*.test.js",
    "anfitrion": "node anfitrion-html/servir.mjs"
  },
  "dependencies": {
    "leaflet": "1.9.4"
  },
  "devDependencies": {
    "@types/leaflet": "1.9.23",
    "@types/node": "22.20.7",
    "bootstrap": "5.3.9",
    "esbuild": "0.28.2",
    "typescript": "7.0.2"
  }
}
```

`mapa-tramo/.npmrc`, una línea:

```ini
engine-strict=true
```

`mapa-tramo/tsconfig.json`:

```json
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "ESNext",
    "moduleResolution": "bundler",
    "lib": ["ES2022", "DOM"],
    "types": [],
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "exactOptionalPropertyTypes": true,
    "noEmit": true
  },
  "include": ["src"],
  "exclude": ["src/pruebas"]
}
```

`tsconfig.json` sólo comprueba tipos (`noEmit`): la traducción la hace esbuild. Las pruebas tienen su propio `tsconfig.pruebas.json`, que hereda de este y emite a `build/` ([T-N4.10.4](#t-n4-10-4)). Los dos `.gitignore`:

```text
# mapa-tramo/.gitignore
node_modules/
dist/
build/

# src/EJ-N4.21.Tramos.Mapa/.gitignore
wwwroot/js/
wwwroot/css/
```

La biblioteca, con los tres targets:

```xml
<!-- src/EJ-N4.21.Tramos.Mapa/EJ-N4.21.Tramos.Mapa.csproj -->
<Project Sdk="Microsoft.NET.Sdk.Razor">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>Tramos.Mapa</RootNamespace>
    <!-- El PackageId sale del AssemblyName: los estáticos se sirven en _content/Tramos.Mapa/. -->
    <AssemblyName>Tramos.Mapa</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <!-- El proyecto del bundle: TypeScript, con su propia construcción. Esta biblioteca es su único generador. -->
    <CarpetaDelBundle>$(MSBuildThisFileDirectory)..\..\mapa-tramo\</CarpetaDelBundle>
  </PropertyGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>

  <ItemGroup>
    <!-- Todo lo que cambia el bundle: las fuentes, el bloqueo y la configuración. Las pruebas no cuentan. -->
    <FuenteDelBundle Include="$(CarpetaDelBundle)src\*.ts;$(CarpetaDelBundle)package.json;$(CarpetaDelBundle)package-lock.json;$(CarpetaDelBundle)tsconfig.json" />
    <SalidaDelBundle Include="$(CarpetaDelBundle)dist\mapa.js;$(CarpetaDelBundle)dist\main.js;$(CarpetaDelBundle)dist\leaflet.css" />
  </ItemGroup>

  <!-- 1. Construir el bundle: npm ci y npm run build, sólo si cambió alguna fuente (Inputs y Outputs).
       Hace falta Node; la versión está en un solo lugar, «engines» de package.json, y npm la compara (.npmrc). -->
  <Target Name="ConstruirBundle" Inputs="@(FuenteDelBundle)" Outputs="@(SalidaDelBundle)">
    <Exec Command="node --version" ContinueOnError="true" StandardOutputImportance="low">
      <Output TaskParameter="ExitCode" PropertyName="SalidaDeNode" />
    </Exec>
    <Error Condition="'$(SalidaDeNode)' != '0'"
           Text="Para construir el mapa hace falta Node, en la versión que pide mapa-tramo/package.json («engines»). Instalalo, o construí el bundle aparte con «npm ci» y «npm run build» en mapa-tramo/." />
    <Exec Command="npm ci --no-fund --no-audit" WorkingDirectory="$(CarpetaDelBundle)" />
    <Exec Command="npm run build" WorkingDirectory="$(CarpetaDelBundle)" />
  </Target>

  <!-- 2. Entregar: copiar la salida a los estáticos de la biblioteca. wwwroot/js y wwwroot/css no se versionan. -->
  <Target Name="EntregarBundle" DependsOnTargets="ConstruirBundle" BeforeTargets="BeforeBuild">
    <Copy SourceFiles="$(CarpetaDelBundle)dist\mapa.js;$(CarpetaDelBundle)dist\main.js" DestinationFolder="wwwroot\js\" SkipUnchangedFiles="true" />
    <Copy SourceFiles="$(CarpetaDelBundle)dist\leaflet.css" DestinationFolder="wwwroot\css\" SkipUnchangedFiles="true" />
  </Target>

  <!-- 3. Declarar lo copiado como estático DENTRO de un target. Los ítems se evalúan antes de que corra
       cualquier target: en un build desde limpio, el glob de wwwroot/** no ve lo que se copió recién.
       Exclude="@(Content)": si ya estaba al evaluar (segundo build), el glob lo trajo y no se agrega dos veces. -->
  <Target Name="DeclararArtefactos" AfterTargets="EntregarBundle" BeforeTargets="ResolveStaticWebAssetsInputs">
    <ItemGroup>
      <Content Include="wwwroot\js\mapa.js;wwwroot\js\main.js;wwwroot\css\leaflet.css" Exclude="@(Content)" />
    </ItemGroup>
  </Target>

</Project>
```

`FuenteDelBundle` toma `src/*.ts` y no las pruebas de `src/pruebas/`: cambiar una prueba no reconstruye el bundle. Lo que este `.csproj` no hace es controlar la caché del navegador: el panel sirve los archivos con huella (`main.q7syx0x12s.js`, paso 7 de `SALIDA.md`), como en [T-N4.6.1](#t-n4-6-1); la **huella** es el pedazo que el panel agrega al nombre del archivo, acá `q7syx0x12s` ([T-N4.1.1](#t-n4-1-1)), pero el `import` del envoltorio usa el nombre sin huella; si un cambio «no se ve» en el navegador, no se midió: SIN VERIFICAR.

**Sin Node y sin el bundle construido** (`SALIDA.md`, paso 4, en la imagen del SDK, con `dist/` apartado con `mv mapa-tramo/dist mapa-tramo/dist.aparte`, que se devuelve después):

```text
$ command -v node || echo 'no hay node en esta imagen'
no hay node en esta imagen
$ dotnet build src/EJ-N4.21.Tramos.Mapa -nologo -v q
…/EJ-N4.21.Tramos.Mapa.csproj(27,5): warning MSB3073: The command "node --version" exited with code 127.
…/EJ-N4.21.Tramos.Mapa.csproj(30,5): error : Para construir el mapa hace falta Node, en la versión que pide mapa-tramo/package.json («engines»). Instalalo, o construí el bundle aparte con «npm ci» y «npm run build» en mapa-tramo/.
Build FAILED.
[código de salida 1]
```

**Desde limpio, con el bundle ya construido** (paso 5): sin `bin/`, `obj/` ni `wwwroot/`, el primer build copia la salida y ya la registra:

```text
$ dotnet build EJ-N4.21-Costura-Mapa.slnx -nologo
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ ls src/EJ-N4.21.Tramos.Mapa/wwwroot/js
main.js
mapa.js
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Debug/net10.0/staticwebassets.build.json
1
$ dotnet build src/EJ-N4.21.Tramos.Mapa -nologo -v:d | grep -E 'target "(ConstruirBundle|EntregarBundle|DeclararArtefactos)"' | head -6
   1:7>Skipping target "ConstruirBundle" because all output files are up-to-date with respect to the input files.
   1:7>Done building target "ConstruirBundle" in project "EJ-N4.21.Tramos.Mapa.csproj".
   1:7>Done building target "EntregarBundle" in project "EJ-N4.21.Tramos.Mapa.csproj".
   1:7>Done building target "DeclararArtefactos" in project "EJ-N4.21.Tramos.Mapa.csproj".
```

Con el panel levantado (`dotnet run --project src/EJ-N4.21.Tramos.Panel --no-build --launch-profile http &`), los tres archivos se sirven desde la biblioteca: `curl -s -o /dev/null -w "%{http_code} %{content_type} %{size_download}\n" http://localhost:5261/_content/Tramos.Mapa/js/main.js` da `200 text/javascript 408` (paso 7).

**Falla F2: el artefacto sin declarar dentro de un target** (`SALIDA.md` §8, F2). Se apaga `DeclararArtefactos` con `Condition="false"`, y queda sólo el comodín del SDK:

```text
-- F2a. build desde limpio y dotnet run (Development)
$ grep -c 'main.js' src/EJ-N4.21.Tramos.Mapa/obj/Debug/net10.0/staticwebassets.build.json
0
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5261/_content/Tramos.Mapa/js/main.js
200
-- F2b. publish desde limpio y la app publicada (Production)
$ ls /tmp/publicado1/wwwroot/_content/Tramos.Mapa/js
ls: cannot access '/tmp/publicado1/wwwroot/_content/Tramos.Mapa/js': No such file or directory
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
404
-- F2c. segundo publish, sin borrar nada
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
200
-- F2d. con el target, publish desde limpio
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5262/_content/Tramos.Mapa/js/main.js
200
```

La falla tiene tres caras, y por eso es traicionera. En desarrollo no se ve: el manifiesto no tiene `main.js` (0), pero `dotnet run` responde 200. La fuente oficial explica el marco: «When running the consuming app from build output (`dotnet run`), static web assets are enabled by default in the `Development` environment», y mientras corre, «The assets in the RCL stay in their original folders» (`MS-RCL`, «Consume content from a referenced RCL» y «Multi-project development flow»). Que el panel sirva `main.js` desde la carpeta `wwwroot` de la biblioteca aunque el manifiesto no lo traiga es la lectura de esta guía para el 200 medido; la página no lo dice: SIN VERIFICAR. La app publicada desde limpio sale sin la carpeta `js/` y da 404, con el build y el publish verdes. Y un segundo publish la «arregla» solo, porque en la segunda evaluación el comodín ya encuentra los archivos. Con el target, el primer publish desde limpio ya los trae.

**Falla F4: otro Node que el pedido** (`SALIDA.md` §8, F4). Se pide `>=24` en `engines` y se corre con Node 22.23.5:

```text
$ npm ci --no-fund --no-audit
npm error code EBADENGINE
npm error engine Unsupported engine
npm error notsup Required: {"node":">=24"}
npm error notsup Actual:   {"npm":"10.9.9","node":"v22.23.5"}
[código de salida 1]
```

El mensaje nombra la versión pedida y la que hay. El corte lo da `engine-strict`: «If set to true, then npm will stubbornly refuse to install (or even consider installing) any package that claims to not be compatible with the current Node.js version» (npm Docs, *config*, `engine-strict`, valor por omisión `false`). Qué hace `npm ci` sin `engine-strict` no se midió: SIN VERIFICAR.

**Las versiones de la corrida** (2026-12-09):

| Pieza | Versión | Fuente y fecha |
| --- | --- | --- |
| SDK de .NET | 10.0.403 | `global.json` del repositorio; imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` (`SALIDA.md`) |
| Node.js | 22.23.5, con npm 10.9.9 | imagen `node:22-alpine` fijada por digest `sha256:1314fb30ec37…` (`SALIDA.md`). nodejs.org lista la línea 22 «Jod» como LTS el 2026-12-09, y su enlace apunta a v22.24.0, más nueva que la fijada. El fin de soporte de la línea 22 lo da el calendario oficial de Node.js: `"end": "2027-04-30"` (`nodejs/Release`, `schedule.json`) |
| Leaflet | 1.9.4 | `LF-INS`, 2026-12-08 |
| TypeScript, esbuild | 7.0.2 (2026-07-08), 0.28.2 (2026-08-08) | registro de npm, `npm view <paquete> time`, consultado el 2026-12-09 (`SALIDA.md`) |
| `@types/node`, `@types/leaflet` | 22.20.7 (2026-11-25), 1.9.23 (2026-11-25) | ídem; `@types/leaflet` porque Leaflet 1.9.4 no trae sus tipos |
| Bootstrap | 5.3.9 (2026-11-11) | ídem; lo usa sólo el anfitrión HTML ([T-N4.10.4](#t-n4-10-4)) |

Sobre Node, la página oficial dice: «LTS release status is "long-term support", which typically guarantees that critical bugs will be fixed for a total of 30 months. Production applications should only use Active LTS or Maintenance LTS releases» (nodejs.org, *Previous releases*). Pasar a otra línea de Node pide volver a correr el ejemplo entero (criterio de esta guía).

#### 5. Preguntas guía

- Borrás `bin/`, `obj/` y `wwwroot/` de la biblioteca y corrés `dotnet build`: ¿qué comando muestra si `main.js` entró al manifiesto, y qué número esperás?
  *Pista:* [T-N4.10.3, parte 2](#t-n4-10-3), `DeclararArtefactos`; en la parte 4, «Desde limpio, con el bundle ya construido».
- Cambiás una línea de `tramos.ts`: ¿qué target corre y cuál se salta? ¿Y si cambiás una prueba de `src/pruebas/`?
  *Pista:* [T-N4.10.3, parte 2](#t-n4-10-3), `ConstruirBundle` con sus `Inputs` y `Outputs`; en la parte 4, el párrafo que sigue al `.csproj`.
- ¿Por qué el 404 de F2 no aparece con `dotnet run` y sí en la app publicada?
  *Pista:* [T-N4.10.3, parte 2](#t-n4-10-3), `DeclararArtefactos` y la cita de MSBuild; en la parte 4, el párrafo que sigue a la salida de F2.
- ¿Qué se versiona en el repositorio y qué no, de `mapa-tramo/` y de la biblioteca?
  *Pista:* [T-N4.10.3, parte 2](#t-n4-10-3), `EntregarBundle` y el primer «Qué no es»; en la parte 4, los dos `.gitignore`.
- ¿Cuándo no aplica? Cuando no hay construcción de JavaScript: un módulo escrito a mano en `wwwroot` ([T-N4.6.1](#t-n4-6-1)) entra al manifiesto por el comodín del SDK sin ningún target.
  *Pista:* la falla F2 en [T-N4.10.3, parte 4](#t-n4-10-3), y [T-N4.6.1](#t-n4-6-1).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| README: «antes de compilar, corré `npm run build`» | `ConstruirBundle` en el `.csproj`, con `Inputs` y `Outputs` |
| `<Content Include="wwwroot/js/*.js" />` fuera de un target | Los archivos declarados en `DeclararArtefactos`, antes de `ResolveStaticWebAssetsInputs` |
| `npm install` en la construcción y versiones con `^` | `npm ci` contra `package-lock.json`, versiones exactas |
| La versión de Node escrita en el README, en la CI y en el Dockerfile | `engines` en `package.json` y `engine-strict=true`; los demás la leen |
| `dist/` versionado «para que ande sin Node» | `dist/` ignorado; sin Node, el build se corta con un mensaje que dice qué hacer |

**Antipatrones.** Dos generadores del mismo bundle (la biblioteca y el panel). `Inputs` incompletos, que dejan un bundle viejo con el build verde (criterio de esta guía, no medido). Probar sólo con `dotnet run`: F2 pasa en desarrollo.

**Puntos clave.**
- La biblioteca es el único generador: construye, entrega y declara, con tres targets.
- Lo que se copia durante la construcción se declara dentro de un target; si no, el primer publish desde limpio sale sin el archivo.
- Node en un solo lugar, comparado; `npm ci` contra el bloqueo.
- Sin Node y con `dist/` al día, el SDK construye igual; sin `dist/`, falla con un mensaje claro.

#### 7. Anexo

Plantilla comentada de los tres targets (las preguntas van como comentarios):

```xml
<!-- ¿Qué archivos cambian el bundle? Todos: fuentes, bloqueo y configuración. -->
<Target Name="ConstruirBundle" Inputs="@(FuenteDelBundle)" Outputs="@(SalidaDelBundle)">
  <!-- ¿Qué ve quien no tiene Node? Un mensaje que dice qué falta. -->
  <!-- npm ci y npm run build en la carpeta del bundle -->
</Target>
<!-- ¿Adónde va la salida? A wwwroot de la biblioteca, sin versionar. -->
<Target Name="EntregarBundle" DependsOnTargets="ConstruirBundle" BeforeTargets="BeforeBuild" />
<!-- ¿Entra al manifiesto en el primer build desde limpio? Sólo si se declara acá. -->
<Target Name="DeclararArtefactos" AfterTargets="EntregarBundle" BeforeTargets="ResolveStaticWebAssetsInputs" />
```

| Campo | Pregunta que lo completa |
| --- | --- |
| `Inputs` | ¿Qué archivo, si cambia, cambia el bundle? |
| `Outputs` | ¿Qué archivos de `dist/` se comparan por fecha? |
| Mensaje sin Node | ¿Qué tiene que hacer la persona para seguir? |
| Destino de la copia | ¿Bajo qué `_content/<nombre>/` se va a servir? |
| Declaración | ¿Está dentro de un target que corre antes de `ResolveStaticWebAssetsInputs`? |
| `engines` | ¿Qué rango de Node acepta el proyecto, y quién lo compara? |

**Lista de verificación.**
- [ ] Desde limpio, `grep -c 'main.js' obj/*/*/staticwebassets.build.json` da más de 0 en el primer build.
- [ ] `dotnet publish` desde limpio deja `wwwroot/_content/<nombre>/js/` en la app publicada.
- [ ] `git ls-files` no lista nada de `dist/` ni de `wwwroot/js/`.
- [ ] La versión de Node aparece en un solo archivo, y `npm ci` falla con otra.
- [ ] Sin Node y sin `dist/`, el build falla con un mensaje propio.
- [ ] El comando único con Node y el SDK juntos está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- Microsoft Learn, *How MSBuild builds projects*, https://learn.microsoft.com/en-us/visualstudio/msbuild/build-process-overview (actualizada el 2026-10-20; consultada el 2026-12-09): «Evaluation phase», «Evaluate items» y «Execution phase».
- npm Docs, *npm-ci*, https://docs.npmjs.com/cli/v10/commands/npm-ci (consultada el 2026-12-09).
- npm Docs, *config*, https://docs.npmjs.com/cli/v10/using-npm/config (consultada el 2026-12-09): `engine-strict`.
- Microsoft Learn, *Reusable Razor UI in class libraries with ASP.NET Core* (`MS-RCL`), https://learn.microsoft.com/en-us/aspnet/core/razor-pages/ui-class?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Consume content from a referenced RCL» y «Multi-project development flow».
- Node.js, *Previous releases*, https://nodejs.org/en/about/previous-releases (consultada el 2026-12-09).
- Node.js, calendario de versiones, https://github.com/nodejs/Release/blob/main/schedule.json (consultado el 2026-12-09): la entrada `v22`.
- `LF-INS` (ver [T-N4.10.1](#t-n4-10-1)).
- `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/SALIDA.md` del repositorio de guías, pasos 4, 5 y 7 y fallas F2 y F4 (corrida del 2026-12-09).

<a id="t-n4-10-4"></a>
### T-N4.10.4 Verificar la costura

Marca PPS: complementario (heredada de la unidad) · Escenarios: E1, E2 · C2 · Ejemplos: EJ-N4.21 (AC, ejemplo base: batería, anfitrión HTML servido, pruebas .NET y matriz, corridos el 2026-12-09; el anfitrión HTML abierto en un navegador y el viaje completo, también)

#### 1. Resumen ejecutivo

**Qué se aprende.** A probar cada lado de la costura sin el otro, a unir las dos mitades con un mismo archivo de datos y a leer una tabla que dice, según qué instrumento falla, en qué lado buscar.

**Qué se necesita.** [T-N4.10.1](#t-n4-10-1) a [T-N4.10.3](#t-n4-10-3); qué es un doble de prueba ([T-N4.6.1](#t-n4-6-1)); bUnit, que se enseña en la guía 2 ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)).

Cuando el clic deja de llegar, no hay un error en ningún lado: la línea se dibuja, la página no cambia. La tentación es abrir el navegador y probar cosas. Esta sección arma tres instrumentos que miran una parte cada uno: la batería de JavaScript, sin navegador ni .NET; el anfitrión HTML, el mapa sin .NET; y las pruebas .NET, sin JavaScript. Los tres leen el mismo archivo de datos, el fixture. Con su resultado, la matriz de la parte 4 dice dónde está la falla.

#### 2. Definición

Un término de apoyo. Un **fixture** (de *fixture*, accesorio fijo) es un archivo de datos que varias pruebas leen igual; acá, `fixture/viaje.json`, con la vista que manda .NET y el acuse que vuelve.

**Si el clic deja de llegar sin error, ¿qué instrumento dice si la falla está en el bundle, en `main.js` o en la costura .NET?**

**Respuesta: ninguno solo: una batería sin anfitrión para el bundle y `main.js`, un anfitrión HTML con un doble de la referencia .NET, y pruebas .NET que despachan al componente la llamada que hizo `main.js`; los tres leen el mismo fixture, y una matriz cruza sus resultados.**

Resuelve el «probar a ver qué pasa». Cada instrumento:
- **La batería** (`npm test`, con el corredor de pruebas de Node): prueba el núcleo con un dibujo doble y prueba el **artefacto** `dist/main.js` (no su fuente) con un doble de la referencia .NET. Deja en `build/llamada-hacia-dotnet.json` lo que `main.js` le mandaría a .NET.
- **El anfitrión HTML** (`npm run anfitrion`): una página sin .NET que carga `../dist/main.js`, la salida del proyecto y no una copia, y le pasa un doble que escribe en la página lo que recibiría C#.
- **Las pruebas .NET** (`dotnet test`): bUnit pinta `MapaTramo` y un `NavegadorDePrueba` hace de JavaScript detrás del `JSRuntime` real de .NET: las llamadas pasan por la serialización de .NET (la referencia y los nombres en camelCase son los reales; la forma del elemento la imita el doble) y la vuelta entra por el mismo despachador. Comparan la vista que sale de C# con la del fixture y despachan la llamada que dejó la batería: **el viaje**, en dos mitades.

**Qué no es:** «compila, entonces anda»: F1 compila en los dos lenguajes y pasa la batería ([T-N4.10.2](#t-n4-10-2)). Tampoco es una prueba del envoltorio que invoca el `EventCallback` directamente: pasaría con el nombre del método roto, porque no pasa por el despachador (criterio de esta guía). Y no reemplaza el navegador: Leaflet dibujando y el circuito real quedan afuera de los tres instrumentos; el viaje en un navegador se capturó aparte (`SALIDA.md`, §11).

**¿Qué ventaja tiene que las dos mitades lean el mismo archivo de datos y no cada una su propio ejemplo?**

**Respuesta: que lo que una mitad produce es exactamente lo que la otra consume: si la vista que sale de C# no es la del fixture, o la llamada de `main.js` no es la que acepta C#, una prueba falla.**

En EJ-N4.21 el fixture se escribió una vez a mano y lo vigilan las dos mitades: la batería lo dibuja y compara el acuse; la prueba .NET compara campo por campo la vista que serializa C# con la del fixture. **Qué no es:** una captura del viaje en un navegador. Lo completo sería regenerar el fixture desde la página `/mapa`, cuyo `<pre id="viaje">` muestra el viaje con la misma forma, cada vez que cambia el contrato (criterio de esta guía); en el ejemplo, la corrida en un navegador muestra en `#viaje` la misma vista que el fixture (`SALIDA.md` §11), pero el fixture no se regenera desde ahí. Mientras tanto, la regla es de trabajo: quien cambia el contrato cambia el fixture en el mismo commit (criterio de esta guía).

```mermaid
flowchart TB
  F["fixture/viaje.json<br/>vista + acuse"]
  F --> BT["Batería (npm test)<br/>núcleo + dist/main.js con dobles"]
  F --> AH["Anfitrión HTML<br/>dist/main.js con doble de .NET"]
  F --> NT["Pruebas .NET (dotnet test)<br/>MapaTramo con NavegadorDePrueba"]
  BT -->|build/llamada-hacia-dotnet.json| NT
```

El artefacto de esta sección son los tres instrumentos y la matriz. Con ellos termina la costura; lo que cruza por ella (la capa GeoJSON, el fondo, la atribución) sigue en [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Muestra, sin navegador, que tocar `RN99990040` llega al `EventCallback` con su código | C2: el circuito real, en un navegador (`SALIDA.md` §11) |
| E2 | Igual que E1 | — |
| E3 | El mapa de [U-N9.4](../Complemento-Mapas-Y-GIS/Complemento-Mapas-Y-GIS.md#u-n9-4) suma su capa sobre estos instrumentos; el fixture crece con ella | C3: Bloques 1 y 2 |
| E4 | La batería y las pruebas .NET corren en contenedores sin navegador, en otra computadora | Con Node y el SDK de la apertura |
| E5, E6, E7 | No aplica: la captura sin señal, la revisión en oficina y el paso a la lista no verifican esta costura | — |

En C1, con B el criterio de aceptación de la historia ILUSTRATIVA («al tocar un tramo veo su código») se demuestra con la prueba del viaje y con el viaje capturado en el navegador; con C, el agente no da la tarea por cumplida con un solo instrumento verde (criterio de esta guía).

#### 4. Ejemplos concretos

**EJ-N4.21** (ver la apertura del capítulo). Esta sección usa la batería, el anfitrión HTML, las pruebas .NET y los pasos 2, 3, 6 y 9 de `SALIDA.md`.

El fixture:

```json
{
  "vista": {
    "tramos": [
      {
        "id": "6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31",
        "codigo": "RN99990040",
        "puntos": [
          { "latitud": -38.9516, "longitud": -68.0591 },
          { "latitud": -38.9475, "longitud": -68.042 },
          { "latitud": -38.9433, "longitud": -68.0287 }
        ]
      },
      {
        "id": "b3e8d5a1-7c2f-4e90-8b16-5a4d3c2e1f07",
        "codigo": null,
        "puntos": [
          { "latitud": -38.9601, "longitud": -68.0552 },
          { "latitud": -38.9574, "longitud": -68.0405 },
          { "latitud": -38.9549, "longitud": -68.0302 }
        ]
      }
    ],
    "version": 1
  },
  "acuse": {
    "tipo": "tramo-activado",
    "version": 1,
    "id": "6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31",
    "codigo": "RN99990040",
    "momento": "2026-12-09T12:00:00.000Z"
  }
}
```

(`mapa-tramo/fixture/viaje.json`.) El dibujo doble, que reemplaza a Leaflet y deja «tocar» un tramo:

```typescript
// mapa-tramo/src/pruebas/dibujo-doble.ts
// Un doble del dibujo: anota lo que le piden dibujar y deja "tocar" un tramo, como haría un clic sobre la línea.
// Reemplaza a Leaflet, que necesita un navegador.
import type { TramoEnMapaDto } from "../contrato.js";
import type { Dibujante, Lienzo } from "../tramos.js";

export interface LienzoDoble extends Lienzo {
  tramos: readonly TramoEnMapaDto[];
  tocar(id: string): void;
}

export function crearDibujanteDoble() {
  const vivos = new Set<LienzoDoble>();
  const dibujante: Dibujante & { vivos: Set<LienzoDoble> } = {
    vivos,
    crear() {
      let alTocar: ((id: string) => void) | null = null;
      const lienzo: LienzoDoble = {
        tramos: [],
        dibujar(tramos, avisar) {
          lienzo.tramos = tramos;
          alTocar = avisar;
        },
        tocar(id) {
          alTocar?.(id);
        },
        destruir() {
          alTocar = null;
          vivos.delete(lienzo);
        },
      };
      vivos.add(lienzo);
      return lienzo;
    },
  };
  return dibujante;
}

/** Un contenedor cualquiera: el núcleo sólo lo usa como clave. */
export function contenedor(): HTMLElement {
  return {} as HTMLElement;
}
```

La batería del núcleo:

```typescript
// mapa-tramo/src/pruebas/tramos.test.ts
// La batería del bundle: corre con node --test, sin navegador y sin .NET, sobre el fixture.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import type { AcuseDeActivacion, VistaDto } from "../contrato.js";
import { crearMapa } from "../tramos.js";
import { contenedor, crearDibujanteDoble } from "./dibujo-doble.js";

const fixture = JSON.parse(readFileSync("fixture/viaje.json", "utf8")) as { vista: VistaDto; acuse: AcuseDeActivacion };
const sinMomento = (a: AcuseDeActivacion) => ({ ...a, momento: "" });

test("la vista del fixture, al tocar su tramo, da el acuse del fixture", () => {
  const dibujante = crearDibujanteDoble();
  const mapa = crearMapa(dibujante);
  const c = contenedor();
  let recibido: AcuseDeActivacion | null = null;

  mapa.montar(c, { alActivar: (a) => (recibido = a) });
  mapa.render(c, fixture.vista);
  const [lienzo] = [...dibujante.vivos];
  assert.equal(lienzo?.tramos.length, 2);
  lienzo?.tocar(fixture.acuse.id);

  assert.ok(recibido, "no llegó ningún acuse");
  assert.deepEqual(sinMomento(recibido), sinMomento(fixture.acuse));
  assert.match((recibido as AcuseDeActivacion).momento, /^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d\.\d{3}Z$/);
});

test("un tramo que la vista no trae da un acuse con codigo null", () => {
  const mapa = crearMapa(crearDibujanteDoble());
  const c = contenedor();
  let recibido: AcuseDeActivacion | null = null;
  mapa.montar(c, { alActivar: (a) => (recibido = a) });
  mapa.render(c, fixture.vista);

  mapa.activar(c, "00000000-0000-0000-0000-000000000000");

  assert.equal((recibido as AcuseDeActivacion | null)?.codigo, null);
});

test("una vista con otra versión del contrato no se dibuja", () => {
  const mapa = crearMapa(crearDibujanteDoble());
  const c = contenedor();
  mapa.montar(c);
  assert.throws(() => mapa.render(c, { ...fixture.vista, version: 2 }), /versión 2 .* entiende la 1/);
});

test("montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno", () => {
  const dibujante = crearDibujanteDoble();
  const mapa = crearMapa(dibujante);
  for (let i = 0; i < 100; i++) {
    const c = contenedor();
    mapa.montar(c);
    mapa.render(c, fixture.vista);
    mapa.destruir(c);
  }
  assert.equal(dibujante.vivos.size, 0);

  const c = contenedor();
  mapa.montar(c);
  mapa.montar(c);
  assert.equal(dibujante.vivos.size, 1);
});
```

La batería de la capa de interop corre sobre el **artefacto**. `main.js` importa `./mapa.js`; la prueba lo copia a una carpeta temporal junto a un `mapa.js` que reexporta `src/pruebas/mapa-doble.ts` (el núcleo real con el dibujo doble: `export const dibujante = crearDibujanteDoble(); export const { montar, render, activar, destruir } = crearMapa(dibujante);`):

```typescript
// mapa-tramo/src/pruebas/main.test.ts
// La capa de interop, probada sobre su artefacto (dist/main.js) y no sobre la fuente.
// main.js importa "./mapa.js": la batería lo copia a una carpeta temporal junto a un mapa.js que
// reexporta el núcleo real con el dibujo doble. La referencia .NET es un doble que anota cada llamada.
import assert from "node:assert/strict";
import { copyFileSync, mkdtempSync, readFileSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, resolve } from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import type { AcuseDeActivacion, VistaDto } from "../contrato.js";

const fixture = JSON.parse(readFileSync("fixture/viaje.json", "utf8")) as { vista: VistaDto; acuse: AcuseDeActivacion };

const carpeta = mkdtempSync(join(tmpdir(), "costura-"));
copyFileSync("dist/main.js", join(carpeta, "main.js"));
const urlDelDoble = pathToFileURL(resolve("build/pruebas/mapa-doble.js")).href;
writeFileSync(join(carpeta, "mapa.js"), `export * from ${JSON.stringify(urlDelDoble)};\n`);

const main = await import(pathToFileURL(join(carpeta, "main.js")).href);
const { dibujante } = await import(urlDelDoble);

test("dist/main.js no lleva el bundle adentro: importa ./mapa.js una vez y no nombra a Leaflet", () => {
  const codigo = readFileSync("dist/main.js", "utf8");
  assert.equal(codigo.split('from "./mapa.js"').length - 1, 1);
  assert.equal(/leaflet/i.test(codigo), false);
});

test("al tocar el tramo, main.js llama a .NET con un método y el acuse", async () => {
  const llamadas: { metodo: string; args: unknown[] }[] = [];
  const referencia = {
    invokeMethodAsync: async (metodo: string, ...args: unknown[]) => {
      llamadas.push({ metodo, args });
    },
  };
  const c = {} as HTMLElement;

  main.montar(c, referencia);
  main.render(c, fixture.vista);
  const lienzo = [...dibujante.vivos].at(-1);
  lienzo.tocar(fixture.acuse.id);
  await new Promise((r) => setImmediate(r));

  assert.equal(llamadas.length, 1);
  const [llamada] = llamadas;
  assert.deepEqual({ ...(llamada!.args[0] as AcuseDeActivacion), momento: "" }, { ...fixture.acuse, momento: "" });

  // Lo que .NET va a recibir: el nombre del método y los argumentos en JSON, como los manda Blazor.
  // La prueba del viaje (dotnet test) lo despacha a la biblioteca Razor. La batería no sabe qué nombre espera .NET.
  const salida = { metodo: llamada!.metodo, argsJson: JSON.stringify(llamada!.args) };
  writeFileSync("build/llamada-hacia-dotnet.json", JSON.stringify(salida, null, 2) + "\n");
  console.log("llamada hacia .NET:", JSON.stringify(salida));
  main.destruir(c);
});

test("si .NET rechaza la llamada, main.js la atrapa: no queda una promesa rechazada suelta", async () => {
  let suelta = false;
  const alSoltar = () => (suelta = true);
  process.on("unhandledRejection", alSoltar);
  const referencia = { invokeMethodAsync: () => Promise.reject(new Error("circuito cerrado")) };
  const c = {} as HTMLElement;

  main.montar(c, referencia);
  main.render(c, fixture.vista);
  main.activar(c, fixture.acuse.id);
  await new Promise((r) => setTimeout(r, 20));

  process.off("unhandledRejection", alSoltar);
  assert.equal(suelta, false);
  main.destruir(c);
});
```

Las pruebas se traducen con su propio `tsconfig.pruebas.json`, que hereda de `tsconfig.json` y sí emite, a `build/`:

`mapa-tramo/tsconfig.pruebas.json`:

```json
{
  "extends": "./tsconfig.json",
  "compilerOptions": {
    "types": ["node"],
    "noEmit": false,
    "rootDir": "src",
    "outDir": "build"
  },
  "include": ["src"],
  "exclude": []
}
```

y `npm test` corre `node --test build/pruebas/*.test.js`. Resultado (`SALIDA.md`, paso 2):

```text
$ npm test
# llamada hacia .NET: {"metodo":"TramoActivado","argsJson":"[{\"tipo\":\"tramo-activado\",\"version\":1,\"id\":\"6f1c2a7e-3b9d-4c55-9a40-2d8e1f0b7c31\",\"codigo\":\"RN99990040\",\"momento\":\"2026-12-09T10:40:13.934Z\"}]"}
# El acuse no llegó a .NET: Error: circuito cerrado
…
ok 7 - montar y destruir 100 veces no deja lienzos vivos; montar dos veces deja uno
1..7
# tests 7
# pass 7
# fail 0
[código de salida 0]
```

La línea «El acuse no llegó a .NET» es la tercera prueba: el doble rechaza la llamada y `main.js` la deja en la consola sin una promesa suelta.

**El anfitrión HTML** (`mapa-tramo/anfitrion-html/`). La página y su guion; el servidor de archivos mínimo, `servir.mjs`, sin dependencias, está en la misma carpeta:

```html
<!doctype html>
<!-- mapa-tramo/anfitrion-html/index.html
     El anfitrión HTML: el mapa sin .NET. Carga la SALIDA del proyecto (../dist/), nunca una copia,
     y le pasa a main.js un doble de la referencia .NET que muestra lo que recibiría la página.
     Se sirve desde mapa-tramo/ (npm run anfitrion) y se abre en http://localhost:8080/anfitrion-html/ -->
<html lang="es">
<head>
  <meta charset="utf-8">
  <title>Anfitrión HTML · mapa del tramo</title>
  <link rel="stylesheet" href="../node_modules/bootstrap/dist/css/bootstrap.min.css">
  <link rel="stylesheet" href="../dist/leaflet.css">
  <style>#mapa { height: 20rem; }</style>
</head>
<body class="container py-3">
  <h1 class="h4">Anfitrión HTML · mapa del tramo</h1>
  <p>Tocá la línea: el doble de la referencia .NET anota abajo lo que la página recibiría.</p>
  <div id="mapa" class="border"></div>
  <pre id="recibido" class="mt-3" aria-live="polite"></pre>
  <script type="module" src="./anfitrion.js"></script>
</body>
</html>
```

```javascript
// mapa-tramo/anfitrion-html/anfitrion.js
// El guion del anfitrión HTML: invoca a main.js igual que el componente Razor, y nada más.
import { montar, render } from "../dist/main.js";

const recibido = document.getElementById("recibido");

// Doble de la referencia .NET: en lugar de llamar a C#, escribe en la página el método y el acuse.
const referenciaDoble = {
  async invokeMethodAsync(metodo, ...args) {
    recibido.textContent += `${metodo} ${JSON.stringify(args)}\n`;
  },
};

const { vista } = await (await fetch("../fixture/viaje.json")).json();
const contenedor = document.getElementById("mapa");
montar(contenedor, referenciaDoble);
render(contenedor, vista);
```

Bootstrap 5.3.9 sólo da forma a esta página, servido desde `node_modules/`; el panel no lo usa. Servido con `npm run anfitrion &`, en el contenedor de Node, todo lo que pide la página existe (`SALIDA.md`, paso 3): `wget -q -S -O /dev/null http://localhost:8080/anfitrion-html/`, y la misma orden con la ruta de cada archivo, da `200 OK` para la página, `anfitrion.js`, `dist/main.js`, `dist/mapa.js`, `dist/leaflet.css`, el fixture y la hoja de Bootstrap, y `404 Not Found` para un archivo que no existe. Abierta en un navegador, Leaflet dibuja las dos líneas y tocarlas deja en `#recibido` las dos llamadas que recibiría .NET (`SALIDA.md` §11; el tramo, en [T-N4.10.1](#t-n4-10-1)).

**Las pruebas .NET** (`tests/EJ-N4.21.Tramos.Mapa.Tests/`, con bUnit 2.15.2 y NUnit 4.3.2, las de `Directory.Packages.props` de la raíz; NUnit 4.3.2 se publicó el 2024-12-28 y la estable vigente es la 5.0.0, del 2026-09-27, un salto de versión mayor que no se corrió: nuget.org). `NavegadorDePrueba.cs` hereda de `JSRuntime`: anota cada llamada de C# a JavaScript y contesta como el navegador, y su método `LlamarDesdeJavaScript` hace lo que hace Blazor cuando `main.js` llama a `invokeMethodAsync`, con `DotNetDispatcher.BeginInvokeDotNet`. Es lo que enseña la sección, y va entero:

```csharp
// tests/EJ-N4.21.Tramos.Mapa.Tests/NavegadorDePrueba.cs
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Microsoft.JSInterop.Infrastructure;

namespace Tramos.Mapa.Tests;

/// <summary>
/// Un navegador de mentira detrás del JSRuntime real de .NET. Las llamadas de C# a JavaScript pasan por la
/// misma serialización que en el panel (nombres en camelCase; la referencia .NET viaja como {"__dotNetObject":n})
/// y las de JavaScript a C# entran por el mismo despachador (DotNetDispatcher). Lo único que falta es el JavaScript:
/// en su lugar, este doble anota cada llamada y contesta.
/// </summary>
public sealed class NavegadorDePrueba : JSRuntime
{
    private TaskCompletionSource<DotNetInvocationResult> resultado = new();

    public NavegadorDePrueba()
    {
        // En el panel, el elemento viaja como {"__internalId":"…"}: lo agrega el runtime del circuito, no el JSRuntime base.
        JsonSerializerOptions.Converters.Add(new ElementoComoEnBlazor());
    }

    private readonly TaskCompletionSource dibujado = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public List<string> Anotaciones { get; } = [];

    /// <summary>Se completa cuando el navegador contestó el primer «render» del módulo.</summary>
    public Task Dibujado => dibujado.Task;

    /// <summary>El JSON de los argumentos de la última llamada a cada función del módulo.</summary>
    public Dictionary<string, string?> Argumentos { get; } = [];

    /// <summary>Simula el circuito cerrado: toda llamada al módulo lanza JSDisconnectedException.</summary>
    public bool CircuitoCerrado { get; set; }

    protected override void BeginInvokeJS(long taskId, string identifier, string? argsJson, JSCallResultType resultType, long targetInstanceId)
    {
        var quien = targetInstanceId == 0 ? identifier : $"modulo.{identifier}";
        if (CircuitoCerrado && targetInstanceId != 0)
        {
            Anotaciones.Add($"{quien} → JSDisconnectedException");
            throw new JSDisconnectedException("El circuito se cerró (simulado).");
        }

        Anotaciones.Add($"{quien}({argsJson})");
        Argumentos[identifier] = argsJson;

        // import devuelve una referencia al módulo; el resto, nada. La respuesta llega después, como del navegador.
        var respuesta = identifier == "import" ? """{"__jsObjectId":1}""" : "null";
        ThreadPool.QueueUserWorkItem(_ =>
        {
            DotNetDispatcher.EndInvokeJS(this, $"[{taskId},true,{respuesta}]");
            if (identifier == "render") dibujado.TrySetResult();
        });
    }

    protected override void EndInvokeDotNet(DotNetInvocationInfo invocationInfo, in DotNetInvocationResult invocationResult)
        => resultado.TrySetResult(invocationResult);

    /// <summary>El id con que la referencia .NET viajó en «montar»: es el que usa JavaScript para llamar de vuelta.</summary>
    public long IdDeLaReferencia()
    {
        var argumentos = JsonNode.Parse(Argumentos["montar"]!)!.AsArray();
        return argumentos[1]!["__dotNetObject"]!.GetValue<long>();
    }

    /// <summary>Lo que hace Blazor cuando main.js llama a invokeMethodAsync(metodo, ...args).</summary>
    public Task<DotNetInvocationResult> LlamarDesdeJavaScript(string metodo, long idDeLaReferencia, string argsJson)
    {
        resultado = new(TaskCreationOptions.RunContinuationsAsynchronously);
        DotNetDispatcher.BeginInvokeDotNet(this, new DotNetInvocationInfo(null, metodo, idDeLaReferencia, "1"), argsJson);
        return resultado.Task;
    }
}

/// <summary>Escribe el ElementReference como lo escribe Blazor: {"__internalId":"…"}.</summary>
internal sealed class ElementoComoEnBlazor : JsonConverter<ElementReference>
{
    public override ElementReference Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException();

    public override void Write(Utf8JsonWriter writer, ElementReference value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("__internalId", value.Id);
        writer.WriteEndObject();
    }
}
```

El convertidor `ElementoComoEnBlazor` es del doble: la forma `{"__internalId":"…"}` del elemento la pone él, para imitar al panel, y por eso no cuenta como medida ([T-N4.10.2](#t-n4-10-2)).

`ProyectoDelBundle.cs` lee el fixture y `build/llamada-hacia-dotnet.json` de `mapa-tramo/`. De `CosturaTests.cs`, la prueba del viaje:

```csharp
// tests/EJ-N4.21.Tramos.Mapa.Tests/CosturaTests.cs (una de sus seis pruebas)
[Test]
public async Task El_viaje_lo_que_main_js_manda_llega_al_EventCallback()
{
    AcuseDeActivacion? recibido = null;
    Pintar(a => recibido = a);
    var llamada = ProyectoDelBundle.LlamadaHaciaDotNet();
    NUnit.Framework.TestContext.Out.WriteLine($"  main.js llamó a «{llamada.Metodo}» con {llamada.ArgsJson}");

    var resultado = await navegador.LlamarDesdeJavaScript(llamada.Metodo, navegador.IdDeLaReferencia(), llamada.ArgsJson);

    NUnit.Framework.TestContext.Out.WriteLine($"  .NET respondió: Success={resultado.Success} {resultado.Exception?.GetType().Name} {resultado.Exception?.Message}");
    Assert.That(resultado.Success, Is.True, resultado.Exception?.Message);
    var esperado = ProyectoDelBundle.Fixture()["acuse"]!;
    Assert.That(recibido, Is.Not.Null);
    Assert.That(recibido!.Tipo, Is.EqualTo(esperado["tipo"]!.GetValue<string>()));
    Assert.That(recibido.Version, Is.EqualTo(Contrato.Version));
    Assert.That(recibido.Id, Is.EqualTo(Guid.Parse(esperado["id"]!.GetValue<string>())));
    Assert.That(recibido.Codigo, Is.EqualTo(esperado["codigo"]!.GetValue<string>()));
    Assert.That(DateTimeOffset.TryParse(recibido.Momento, out _), Is.True);
    NUnit.Framework.TestContext.Out.WriteLine($"  EventCallback recibió: {recibido}");
}
```

Las otras cinco: el import va después del primer render y una sola vez; la vista que sale de C# es la del fixture (`JsonNode.DeepEquals`); un acuse con otra versión no llega; al descartar se destruye el mapa, se libera el módulo y JavaScript ya no puede llamar; con el circuito cerrado, descartar no rompe. Su salida está en [T-N4.10.2](#t-n4-10-2): 6 de 6. El orden importa: `npm test` va antes que `dotnet test`, porque la prueba del viaje despacha lo que dejó la batería; si falta ese archivo, la prueba falla con «Falta …/build/llamada-hacia-dotnet.json: corré «npm test» en mapa-tramo/».

No se transcriben, y están completos en `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/` del repositorio de guías: las otras cinco pruebas de `CosturaTests.cs`, `tests/EJ-N4.21.Tramos.Mapa.Tests/ProyectoDelBundle.cs` (lee dos archivos de `mapa-tramo/`), el proyecto de pruebas `tests/EJ-N4.21.Tramos.Mapa.Tests/EJ-N4.21.Tramos.Mapa.Tests.csproj` (referencia la biblioteca y los cuatro paquetes de prueba, sin versión), `mapa-tramo/anfitrion-html/servir.mjs` y `navegador/viaje.cjs` (el guion del viaje en Chromium, con Playwright). Criterio de esta guía: sostienen las pruebas, pero no son lo que la sección enseña; se copian de la carpeta tal como están.

**La matriz medida** (`SALIDA.md`, paso 9: dónde quedó cada falla según los instrumentos que se corrieron):

| Falla | Batería (`npm test`) | Anfitrión HTML | Pruebas .NET / panel | Dónde está |
| --- | --- | --- | --- | --- |
| F1, nombre del método distinto | pasa | no corrido (navegador) | la del viaje falla: «does not contain a public invokable method with [JSInvokableAttribute("AlActivarTramo")]» | la costura: el literal de un lado |
| F2, artefacto sin target | pasa | — | pruebas verdes; publicado desde limpio: 404 en `_content/Tramos.Mapa/js/main.js` | el registro de estáticos de la biblioteca |
| F3, import en `OnInitializedAsync` | pasa | — | panel: 500 en el prerender, `InvalidOperationException` | el ciclo de vida del componente |
| F4, Node distinto | `npm ci` no arranca: `EBADENGINE` | — | — | la cadena de construcción |
| Sin Node | — | — | `dotnet build` se corta con el mensaje del target | la cadena de construcción |

**La matriz para leer una falla nueva** (criterio de esta guía; la columna del anfitrión HTML se ejercitó en un navegador sólo con el ejemplo sano, `SALIDA.md` §11: ninguna falla provocada pasó por ella):

| Batería | Anfitrión HTML | Pruebas .NET y panel | Dónde buscar |
| --- | --- | --- | --- |
| Falla | — | — | El bundle o `main.js` |
| Pasa | Falla | — | La forma de carga de la página, o el fixture desactualizado |
| Pasa | Pasa | Falla | La costura .NET: nombre del método, ruta `_content/`, registro de estáticos, ciclo de vida, nombres o nulos |
| Pasa | Pasa | Pasa | El anfitrión real: modo de render interactivo, hoja de estilos de Leaflet en el `<head>`, la biblioteca sin referenciar |

#### 5. Preguntas guía

- El clic no llega y no hay error. ¿Qué corrés primero, y qué te dice cada resultado posible de la matriz?
  *Pista:* [T-N4.10.4, parte 2](#t-n4-10-4), la primera pregunta; en la parte 4, «La matriz para leer una falla nueva».
- ¿Por qué la batería prueba `dist/main.js` y no `src/main.ts`? ¿Qué falla se le escaparía si probara la fuente?
  *Pista:* [T-N4.10.4, parte 2](#t-n4-10-4), «La batería»; en la parte 4, el párrafo que abre la batería de la capa de interop.
- Una prueba .NET que llama `AlActivarTramo.InvokeAsync(acuse)` directamente, ¿detecta F1? ¿Por qué la del viaje sí?
  *Pista:* [T-N4.10.4, parte 2](#t-n4-10-4), el «Qué no es» de la primera pregunta; en la parte 4, la prueba del viaje de `CosturaTests.cs`.
- Cambiaste el contrato: ¿qué archivo de datos cambia con él, y qué pruebas lo leen?
  *Pista:* [T-N4.10.4, parte 2](#t-n4-10-4), la segunda pregunta; en la parte 4, `ProyectoDelBundle.cs`.
- ¿Cuándo no aplica? Con un módulo propio sin construcción ni vuelta a C# ([T-N4.6.1](#t-n4-6-1)), las pruebas de bUnit del lado C# y el navegador alcanzan; los tres instrumentos son para una costura con dos construcciones.
  *Pista:* [T-N4.10.4, parte 2](#t-n4-10-4), la primera pregunta, y [T-N4.10.3](#t-n4-10-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Lo abrí en el navegador y anduvo» | Batería, pruebas .NET y, cuando se pueda, el navegador, cada uno con su salida |
| La batería importa `src/main.ts` | La batería carga `dist/main.js`, el archivo que se sirve |
| El anfitrión HTML trae su propia copia de `main.js` | Carga `../dist/main.js` del proyecto |
| La prueba .NET invoca el `EventCallback` y se presenta como prueba de la costura | La prueba .NET despacha la llamada de `main.js` por `DotNetDispatcher` |
| Cada lado con su propio ejemplo de datos | Un fixture que leen los tres instrumentos |

**Antipatrones.** Tocar código antes de leer la matriz. Una batería que lee archivos del proyecto .NET (se rompe al mover el bundle). Un fixture viejo con un contrato nuevo: los instrumentos siguen verdes contra lo que ya no corre.

**Puntos clave.**
- Tres instrumentos, cada uno sin el otro lado: batería, anfitrión HTML y pruebas .NET.
- Un fixture común une las dos mitades; la llamada que deja la batería la despacha la prueba .NET.
- La matriz ubica la falla por el patrón de resultados, antes de tocar código.
- El navegador sigue siendo una verificación aparte; en EJ-N4.21 corrió con Playwright (`navegador/viaje.cjs`).

#### 7. Anexo

Plantilla comentada de la verificación de una costura:

| Campo | Pregunta que lo completa | En EJ-N4.21 |
| --- | --- | --- |
| Fixture | ¿Qué vista manda .NET y qué acuse vuelve? ¿Quién lo actualiza cuando cambia el contrato? | `fixture/viaje.json` |
| Batería | ¿Prueba el artefacto o la fuente? ¿Corre sin navegador ni .NET? | `npm test`, sobre `dist/main.js` |
| Anfitrión HTML | ¿Carga la salida del proyecto? ¿Qué escribe el doble? | `anfitrion-html/`, `#recibido` |
| Pruebas .NET | ¿La vuelta pasa por el despachador de Blazor? ¿Compara la vista con el fixture? | `CosturaTests.cs`, 6 pruebas |
| Orden | ¿Qué corre antes, y qué archivo pasa de un lado al otro? | `npm test` → `build/llamada-hacia-dotnet.json` → `dotnet test` |
| Navegador | ¿Se capturó el viaje completo? | Sí, en Chromium: `navegador/viaje.cjs` y `capturas/` |

**Lista de verificación.**
- [ ] `npm test` da código de salida 0 sin navegador ni .NET.
- [ ] La batería carga `dist/main.js`, y el anfitrión HTML también.
- [ ] La prueba .NET del viaje despacha la llamada que dejó la batería.
- [ ] La vista que serializa C# es, campo por campo, la del fixture.
- [ ] Cada falla provocada tiene su fila en la matriz, con su salida.
- [ ] El viaje en un navegador está capturado o declarado SIN VERIFICAR.

**Fuentes.**
- `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/SALIDA.md` del repositorio de guías, pasos 2, 3, 6, 9 y 10 (corrida del 2026-12-09).
- bUnit 2.15.2, https://www.nuget.org/packages/bunit (consultada el 2026-12-08).
- NUnit 4.3.2, https://www.nuget.org/packages/NUnit/4.3.2 (consultada el 2026-12-09): fecha de la versión y estable vigente, en el historial de versiones.

<a id="u-n4-7"></a>
## U-N4.7 Usabilidad breve y accesibilidad

Marca PPS: esencial (la prueba con un usuario y su tasa de éxito) · complementario (heurísticas, tiempo en tarea y accesibilidad) · opcional (SUS)

**Qué es.** La pantalla del alta de un tramo ya está especificada ([U-N4.2](#u-n4-2)) y construida ([U-N4.3](#u-n4-3)), y sus pruebas automáticas dicen que hace lo que el flujo pide. Ninguna de esas pruebas dice si una persona de carga, sentada frente a la pantalla por primera vez, la puede usar. Esta unidad enseña a averiguarlo con cuatro instrumentos que miden cosas distintas: la revisión de un especialista contra una lista, sin participantes ([T-N4.7.1](#t-n4-7-1)); la prueba de una tarea con una persona real, que da la tasa de éxito ([T-N4.7.2](#t-n4-7-2)); el tiempo en tarea y el cuestionario SUS, que sirven para comparar dos versiones ([T-N4.7.3](#t-n4-7-3)); y los requisitos de accesibilidad escritos de modo que una prueba los pueda hacer fallar ([T-N4.7.4](#t-n4-7-4)). Es la «usabilidad breve» que pide el Plan de Trabajo de la PPS: «Usabilidad de una sola tarea (alta de tramo y bacheo) con un usuario de carga» (tarea T8).

**Para quién.** El practicante (perfiles A, B y C) que cierra el panel del caso: el alta del tramo (E1, el escenario conducido del [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)) y, con el mismo guion, la del bacheo (E2). Las tablas de la parte 3 nombran también los otros [escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios) (E3 a E7) y los [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos) C1 a C5, que cambian la respuesta dentro de un escenario. El actor que se observa es un usuario de carga, el nivel 2 del caso. La unidad entra en el incremento I5, el cierre, antes de [U-N5.7](../02-Pruebas/Pruebas.md#u-n5-7) de la guía 2. Allí, [T-N5.7.2](../02-Pruebas/Pruebas.md#t-n5-7-2), «Usabilidad breve», hace la misma pregunta que esta unidad, con las dos tareas: «¿Puede una persona dar de alta un tramo y un bacheo sin ayuda?». Esta unidad enseña a conducir y medir la prueba; U-N5.7 la pone en el plan de pruebas y registra los defectos que deja.

**Qué deja.** Un guion y una planilla para la prueba de una tarea, una sesión conducida por un practicante y observada por otro, con su registro (tarea, resultado y hallazgos), y dos requisitos de accesibilidad con su identificador, su criterio de WCAG 2.2 y una prueba que falla cuando el requisito no se cumple. Se comprueba con el registro de la sesión (la evaluación que fija la unidad) y con el punto 1 de la definición de terminado del Plan de Trabajo, «criterios de aceptación demostrados ante un compañero»: el compañero que observa es quien da fe del resultado.

**Qué hay que saber antes.**
- [U-N4.2](#u-n4-2) (guía 1, «Flujo e inventario de estados»): el flujo `FLU-ALTA-TRAMO`, la tabla de estados y el texto de cada error. La pantalla que se evalúa aquí es esa.
- [U-N4.3](#u-n4-3) (guía 1, «Formularios, validación y ABM»): el formulario del alta y el rechazo de la API mostrado en su campo.
- [T-N3.1.3](Arquitectura-NET-Clean-3-API.md#t-n3-1-3) (guía 1): qué quieren decir 400 y 422.
- La historia HC-2 del caso, con sus criterios «dado, cuando, entonces»: se da hecha en `Caso-De-Estudio.md`; se aprende en la guía 3, [U-N7.3](../03-Desarrollo-Tradicional/Desarrollo-Tradicional.md#u-n7-3).
- Leer una prueba con bUnit: se da hecho en las pruebas del ejemplo; se aprende en la guía 2, [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2).
- Correr un contenedor: [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2) (complemento de Entorno).

**Ejemplo base: EJ-N4.14 (AC), la evaluación del alta de un tramo.** Lo usan las cuatro secciones; cada una muestra la parte que le toca.
- **Qué demuestra.** Cómo se evalúa la pantalla `/tramos/nuevo` después de construirla: el guion y la planilla de la prueba con un usuario de carga (`USABILIDAD/Guion.md` y `USABILIDAD/Registro.md`), la revisión heurística con su evidencia (`USABILIDAD/Revision-Heuristica.md`) y dos requisitos de accesibilidad de nivel A (`ACCESIBILIDAD.md`), cada uno con sus pruebas y una falla provocada que la prueba detecta.
- **Precondiciones.** Es una copia de EJ-N4.10, el ejemplo de [U-N4.2](#u-n4-2), con el prefijo cambiado: la misma solución, un proyecto por capa, el panel que nombra sólo `Contracts`. Lo que crece: cada campo del formulario dice, con `aria-describedby`, dónde están su ayuda y su mensaje de error, y se suman las pruebas de `tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/`. Pide el SDK que fija `global.json` (10.0.403) o la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; para las pruebas con base y con la API, `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído con `docker image inspect` el 2026-12-09). Las pruebas usan NUnit 4.3.2 y bUnit 2.15.2, las versiones de `Directory.Packages.props` en la raíz del repositorio de guías. Para la prueba con un usuario: el panel y la API corriendo, un navegador, una persona de carga que no vio la pantalla y dos practicantes.
- **Resultado esperado.** 194 pruebas en verde con base y con la API (72 del panel); 14 de ellas comprueban los dos requisitos de accesibilidad, 10 sin API y 4 contra la API por loopback. Dos fallas provocadas fallan como corresponde, y en las dos la pantalla se ve igual y las pruebas del flujo siguen en verde ([T-N4.7.4](#t-n4-7-4), parte 4).
- **Dónde.** `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/` del repositorio de guías, con `README.md`, `FLU-ALTA-TRAMO.md`, `ACCESIBILIDAD.md`, `USABILIDAD/` y `SALIDA.md` (corrida del 2026-12-09); revisión `aa7a889`.
- **Lo que no se comprobó** (SIN VERIFICAR): **la prueba con un usuario no se condujo**, y `Registro.md` es la planilla vacía: ninguna tasa de éxito ni tiempo en tarea de este capítulo sale de una sesión. Tampoco se miró la pantalla en un navegador (el recorrido con Tab, el foco visible, lo que anuncia un lector de pantalla): las pruebas leen el HTML que dibuja bUnit y el que manda el servidor. El alta del bacheo, la otra tarea de T8, no está en esta copia: su pantalla es la de EJ-N4.11 ([U-N4.3](#u-n4-3)), y su consigna está en la parte 4 de [T-N4.7.2](#t-n4-7-2).
- **Los datos** (el tramo `RN99990040`, la ruta `RN9999`) son los del conjunto de ejemplo del caso: ILUSTRATIVO.

**Temas.** [T-N4.7.1 Heurísticas de Nielsen](#t-n4-7-1) · [T-N4.7.2 Tasa de éxito de tarea](#t-n4-7-2) · [T-N4.7.3 Tiempo en tarea y SUS](#t-n4-7-3) · [T-N4.7.4 Accesibilidad verificable](#t-n4-7-4)

<a id="t-n4-7-1"></a>
### T-N4.7.1 Heurísticas de Nielsen

Marca PPS: complementario · Escenarios: E1, E2 · C2, C4, C5 · Ejemplos: EJ-N4.14 (AC, ver la [apertura](#u-n4-7); aquí, `USABILIDAD/Revision-Heuristica.md`)

#### 1. Resumen ejecutivo

**Qué se aprende.** A revisar una pantalla contra las diez heurísticas de Nielsen sin reclutar a nadie, a anotar cada fila con su evidencia, y a separar lo que la revisión encuentra (sospechas de un especialista) de lo que sólo una persona usando la pantalla puede confirmar.

**Qué se necesita.** La pantalla del alta y su flujo ([U-N4.2](#u-n4-2)), y la salida de sus pruebas.

Antes de traer a una persona de carga conviene limpiar lo que se ve sin ella: un botón que no avisa que espera al servidor, un rechazo que dice sólo «Error». La evaluación heurística es eso: alguien que conoce los principios recorre la pantalla con una lista de diez y anota dónde no se cumplen. Es barata y rápida, y tiene un costo conocido: encuentra problemas que en el uso real no molestan a nadie. Por eso su resultado no es un veredicto sino una lista de cosas para mirar en la prueba con un usuario ([T-N4.7.2](#t-n4-7-2)).

#### 2. Definición

Dos términos de apoyo. Una **heurística** es una regla práctica, general, que orienta el juicio sin dar una respuesta exacta. Un **hallazgo** es un problema observado en una pantalla, escrito como lo que pasa (no como la solución), con la pantalla y el elemento donde pasa.

**¿Con qué lista revisa un especialista una pantalla sin reclutar usuarios?**

**Respuesta: con las diez heurísticas de usabilidad de Nielsen, en una evaluación heurística.**

La guía de UX de Lab-Documentos describe el instrumento así: la evaluación heurística, «hecha por especialistas contra un conjunto de principios, encuentra problemas sin necesidad de reclutar usuarios y a cambio produce falsos positivos: detecta violaciones de principio que en el contexto real no molestan a nadie» (guía de UX de Lab-Documentos, en adelante `DOC-UX`), y las diez heurísticas de Jakob Nielsen «siguen siendo el conjunto de referencia para esa evaluación» (`DOC-UX`). La lista la publica el Nielsen Norman Group (NN/g), con estos nombres: Visibility of System Status; Match Between the System and the Real World; User Control and Freedom; Consistency and Standards; Error Prevention; Recognition Rather than Recall; Flexibility and Efficiency of Use; Aesthetic and Minimalist Design; Help Users Recognize, Diagnose, and Recover from Errors; Help and Documentation (`NNG-10`). Resuelve llegar a la prueba con usuarios sin los problemas evidentes, que gastarían la sesión en tropiezos que cualquiera ve. **Qué no es:**
- **La prueba con un usuario.** En la revisión nadie intenta la tarea: el especialista imagina el uso. Lo que encuentra es una opinión fundada, con falsos positivos (`DOC-UX`). Si una persona de carga tropieza en el mismo lugar durante la prueba, el hallazgo pasa de sospecha a observación.
- **Una lista de accesibilidad.** Las heurísticas preguntan si la pantalla se entiende y se usa bien; los criterios de WCAG preguntan si se puede usar con teclado, con lector de pantalla o sin ver el color. Son listas distintas, y la de accesibilidad es de [T-N4.7.4](#t-n4-7-4).
- **Las pruebas automáticas.** `FlujoDelAltaTests` dice que la pantalla pasa al estado correcto en cada rama; no dice si la persona entiende el estado.

Las dos heurísticas que más se cruzan con lo que ya hizo el capítulo [U-N4.2](#u-n4-2) son la primera y la novena. La primera pide que el diseño mantenga a la persona informada de lo que pasa: «The design should always keep users informed about what is going on, through appropriate feedback» (`NNG-10`, heurística 1). La novena, que los mensajes de error estén «expressed in plain language (no error codes)» y digan con precisión cuál es el problema (`NNG-10`, heurística 9). La guía de Lab-Documentos da el ejemplo de cada una: «un botón Confirmar que no informa que está esperando al servidor viola la primera, y un `409` traducido como «Error» viola la novena» (`DOC-UX`).

El artefacto que deja la sección, la revisión con sus hallazgos, es la lista de lugares que la prueba con un usuario tiene que mirar ([T-N4.7.2](#t-n4-7-2)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La revisión de `/tramos/nuevo` antes de la prueba con la persona de carga | C2: se revisa el panel web; la captura del teléfono tiene sus propias pantallas (guía 7). C4: la superficie se elige de una lista, y eso cumple la heurística 6 (reconocer antes que recordar). C5: con un dato que falta o que no está en el diccionario, la que manda es la 9: el rechazo tiene que decir qué dato y qué hacer |
| E2 | La misma revisión, aplicada a la pantalla del alta del bacheo de EJ-N4.11 ([U-N4.3](#u-n4-3)); esa pantalla no se revisó en este ejemplo | C4 y C5: los valores de catálogo, como la superficie del tramo, se eligen de una lista |
| E7 | La revisión se planifica junto con la prueba: entra en la tarea del cierre como paso previo | — |
| E3 a E6 · No aplica | E3 se trabaja desde QGIS, con su propia interfaz; E4 levanta el sistema, no lo evalúa; E5 es de la app de la guía 7; E6 queda fuera del compromiso | — |

#### 4. Ejemplos concretos

**EJ-N4.14 (AC, ver la [apertura](#u-n4-7)): la revisión heurística del alta.** La revisión la hizo quien construyó el ejemplo, leyendo el código y las salidas de las pruebas. Es una debilidad, y el archivo la dice: lo ideal es que revise alguien que no hizo la pantalla. Cada fila lleva su evidencia: un paso de una `SALIDA.md` o un archivo del ejemplo; lo que sólo se ve en un navegador dice «no revisado». El archivo, completo (se escribe a mano):

~~~markdown
# Revisión heurística · La pantalla de alta de un tramo

La pantalla `/tramos/nuevo` mirada contra las diez heurísticas de Nielsen, **sin participantes**. La hizo quien construyó el ejemplo, leyendo el código y las salidas medidas: es la opinión de un revisor, con su evidencia al lado, y puede tener falsos positivos. No reemplaza la prueba con un usuario ([`Guion.md`](Guion.md)); sirve para llegar a ella sin los problemas que se ven sin nadie.

Fuente de las heurísticas: Jakob Nielsen, «10 Usability Heuristics for User Interface Design», Nielsen Norman Group, publicado el 24/4/1994 y revisado el 30/1/2024 (https://www.nngroup.com/articles/ten-usability-heuristics/), consultado el 2026-12-09. Los nombres en castellano son traducción de este ejemplo; entre paréntesis, el original.

**Evidencia:** «EJ-N4.10, paso n» es un paso de `../EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md`; «paso n» a secas, de `SALIDA.md` de esta carpeta. Lo que pide un navegador y no se miró dice «no revisado».

| N.º | Heurística | Lo que hace la pantalla | Evidencia | Hallazgo |
| --- | --- | --- | --- | --- |
| 1 | Que se vea el estado del sistema (Visibility of System Status) | Mientras espera a la API, el botón dice «Guardando…» y queda deshabilitado; al guardar, «Tramo RN99990040 guardado.» con los datos que publicó la API | EJ-N4.10, paso 4 | — |
| 2 | Que hable como el mundo real (Match Between the System and the Real World) | Los rótulos son los del diccionario del caso: código, superficie, progresiva de origen y de destino en km. El 400 del framework, en inglés, no se muestra: el panel pone su texto | EJ-N4.10, pasos 4 y 7 | — |
| 3 | Control y libertad (User Control and Freedom) | «Cancelar» vuelve a la lista sin guardar; después del alta, «Cargar otro tramo» y «Ver los tramos» | `AltaDeTramo.razor` | H1: un alta guardada por error no se deshace desde esta pantalla (la baja es otro tema) |
| 4 | Consistencia y estándares (Consistency and Standards) | Botón primario y secundario con las clases de la hoja del panel; el formulario usa controles nativos | `AltaDeTramo.razor`, `panel.css` | no revisado en navegador |
| 5 | Prevenir errores (Error Prevention) | La guarda de `Enviando` impide un segundo alta con un doble envío. Las reglas (ruta que existe, rango de progresivas, formato) se conocen recién al guardar | EJ-N4.10, paso 12 | H2: el rango de las progresivas no se dice antes de guardar |
| 6 | Reconocer antes que recordar (Recognition Rather than Recall) | La superficie se elige de una lista. El código hay que escribirlo, y la ruta tiene que existir: la persona tiene que recordar qué rutas hay | `AltaDeTramo.razor`; el 422 «La ruta RN1234 no existe.», EJ-N4.10, paso 9 | H3: no hay lista ni ayuda de las rutas existentes |
| 7 | Flexibilidad y eficiencia (Flexibility and Efficiency of Use) | Una sola tarea, de cuatro campos: no hay atajos que evaluar | — | no aplica a esta prueba |
| 8 | Diseño estético y mínimo (Aesthetic and Minimalist Design) | Cuatro campos, una ayuda y dos botones | `AltaDeTramo.razor` | no revisado en navegador |
| 9 | Reconocer, diagnosticar y recuperarse de los errores (Help Users Recognize, Diagnose, and Recover from Errors) | Cada rechazo va debajo de su campo, con el texto de la regla; lo cargado queda; al corregir, el mensaje se va. Si el 422 se tratara como un error cualquiera, la persona leería «…(respuesta 422)…» sin saber qué campo cambiar | EJ-N4.10, pasos 9 y 11; pasos 3 y 5 de esta carpeta | — |
| 10 | Ayuda y documentación (Help and Documentation) | Sólo el código tiene un ejemplo («Por ejemplo, RN99990040.»); las progresivas no dicen su formato decimal | `AltaDeTramo.razor` | H4: ¿coma o punto en «31,5»? Lo dirá la prueba con usuario |

**Las dos preguntas del tema.** Si el alta no avisara que espera al servidor, fallaría la 1. Si un rechazo de la API se mostrara sólo como «Error», fallaría la 9: es la falla 1 de EJ-N4.10 (paso 11).

**Lo que sigue.** H2, H3 y H4 son lo que la prueba con un usuario de carga tiene que mirar: si la persona tropieza ahí, el hallazgo pasa de opinión a observación, y va a `Registro.md`.
~~~

Cómo leer la tabla. Las filas 1, 2 y 9 no tienen hallazgo porque [U-N4.2](#u-n4-2) ya las trabajó: el estado «Enviando» con su texto, los rótulos del diccionario y el mensaje de cada regla en su campo. La falla provocada 1 de EJ-N4.10 es justamente la heurística 9 rota a propósito: sin la rama del 422, el rechazo cae en el error inesperado y la persona lee «respuesta 422» sin saber qué campo cambiar (`EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md`, paso 11, en [T-N4.2.3](#t-n4-2-3)). Las filas 4 y 8 dicen «no revisado en navegador», porque el aspecto no se mira leyendo el código. Las filas 5, 6 y 10 dejan tres hallazgos (H2 a H4) que son sospechas: la prueba con un usuario dirá si molestan.

#### 5. Preguntas guía

- ¿Qué heurística falla si el alta no informa que espera al servidor?; ¿cuál, si un rechazo de la API se muestra sólo como «Error»?
  *Pista:* [T-N4.7.1](#t-n4-7-1): la parte 2, el último párrafo, y la tabla de la parte 4.
- Tomá la pantalla del alta del bacheo de [U-N4.3](#u-n4-3) y revisala con la misma tabla: ¿qué heurística aprovecha que el tipo de bacheo salga del catálogo?
  *Pista:* [T-N4.7.1](#t-n4-7-1): la tabla de la parte 4, y cómo el ejemplo trata la superficie.
- ¿Qué hallazgo de la tabla puede ser un falso positivo, y qué tendría que pasar en la prueba con un usuario para descartarlo?
  *Pista:* [T-N4.7.1](#t-n4-7-1): la cita de `DOC-UX` en la parte 2 y el párrafo «Lo que sigue» del ejemplo.
- ¿Por qué conviene que la revise alguien que no construyó la pantalla?
  *Pista:* [T-N4.7.1](#t-n4-7-1): el primer párrafo de la parte 4.
- ¿Cuándo no aplica? Cuando no hay pantalla que una persona use (una API sin interfaz, un proceso nocturno): ahí no hay estado que mostrar ni error que leer. Tampoco reemplaza la prueba con un usuario cuando lo que se quiere saber es si la tarea se completa.
  *Pista:* [T-N4.7.1](#t-n4-7-1): la parte 2, «Qué no es».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «La pantalla es intuitiva» | Diez filas, una por heurística, cada una con lo que hace la pantalla y su evidencia |
| Un hallazgo que dice la solución: «Agregar un desplegable de rutas» | Un hallazgo que dice lo observado: «no hay lista ni ayuda de las rutas existentes» (H3) |
| Una fila sin evidencia | La fila apunta a un paso de `SALIDA.md` o a un archivo; lo que no se miró dice «no revisado» |
| La revisión como veredicto: «aprobada» | La revisión como lista de lo que la prueba con un usuario tiene que mirar |
| Revisa sólo quien hizo la pantalla, sin decirlo | Se dice quién revisó; si fue quien construyó, se declara como debilidad |

**Antipatrones.** La heurística como adorno: nombrar las diez sin aplicarlas a ningún elemento. La revisión que se presenta como prueba de usabilidad: nadie usó la pantalla. El hallazgo que culpa a la persona («el usuario no lee la ayuda»). Arreglar los hallazgos antes de la prueba sin decirlo: la prueba ya no puede confirmar si molestaban.

**Puntos clave.**
- La evaluación heurística encuentra problemas sin reclutar a nadie, y produce falsos positivos.
- Cada fila lleva su evidencia; lo que no se miró se dice.
- Un hallazgo describe lo que pasa, no la solución.
- Lo que la revisión sospecha, la prueba con un usuario lo confirma o lo descarta.

#### 7. Anexo

Plantilla comentada de la revisión heurística (una fila por heurística; el archivo de EJ-N4.14, `USABILIDAD/Revision-Heuristica.md`, es el modelo):

| Campo | Pregunta que lo completa |
| --- | --- |
| N.º y heurística | ¿Cuál de las diez, con su nombre original al lado si se traduce? |
| Lo que hace la pantalla | ¿Qué hace la pantalla, en concreto, respecto de esta heurística? (no si la cumple: qué hace) |
| Evidencia | ¿En qué paso de una `SALIDA.md`, archivo o captura se ve? ¿O dice «no revisado»? |
| Hallazgo | ¿Qué problema se observa, sin proponer la solución? ¿Con qué número (H1, H2…) lo va a buscar la prueba con un usuario? |
| Encabezado | ¿Quién revisó, sobre qué versión, con qué fuente de las heurísticas y en qué fecha? |

**Lista de verificación.**
- [ ] Están las diez heurísticas, con la fuente y la fecha de consulta.
- [ ] Cada fila tiene evidencia o dice «no revisado».
- [ ] Ningún hallazgo propone la solución.
- [ ] Se dice quién revisó y si construyó la pantalla.
- [ ] Los hallazgos pasan a la prueba con un usuario como cosas para mirar.

**Fuentes.**
- Lab-Documentos (repositorio público), https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9`: la guía de UX (`DOC-UX`), `Guides/Documentacion-Tecnica/Creacion-Guias-Tecnicas/95-Transversales/UX-UI-y-Flujo-de-Usuario.md`, L117, L119.
- Jakob Nielsen, *10 Usability Heuristics for User Interface Design* (`NNG-10`), Nielsen Norman Group, https://www.nngroup.com/articles/ten-usability-heuristics/ (publicado el 24/4/1994, revisado el 30/1/2024; consultado el 2026-12-09).
- `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Revision-Heuristica.md` y `Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/SALIDA.md` del repositorio de guías (corridas del 2026-12-09).

<a id="t-n4-7-2"></a>
### T-N4.7.2 Tasa de éxito de tarea

Marca PPS: esencial · Escenarios: E1, E2 · C1, C2 · Ejemplos: EJ-N4.14 (AC, ver la [apertura](#u-n4-7); aquí, `USABILIDAD/Guion.md` y `USABILIDAD/Registro.md`; la sesión, sin conducir)

#### 1. Resumen ejecutivo

**Qué se aprende.** A conducir la prueba de una tarea con una persona de carga, sin ayudarla; a decidir de antemano qué cuenta como «sin ayuda»; a registrar lo que pasa con la hora; y a informar la tasa de éxito con el número de participantes al lado.

**Qué se necesita.** El panel y la API corriendo sobre la base sembrada (EJ-N4.14), un navegador, una persona de carga que no haya visto la pantalla y dos practicantes: uno conduce y otro observa.

Las pruebas automáticas de [U-N4.2](#u-n4-2) dicen que la pantalla pasa al estado correcto cuando la API responde. No dicen si la persona encuentra dónde se da de alta un tramo, si entiende «progresiva de origen» o si sabe qué hacer después de un rechazo. Eso sólo se ve mirando a alguien que lo intenta. La tasa de éxito es el número que sale de mirar: cuántos de los que lo intentaron lo completaron sin ayuda. El Plan de Trabajo pide la prueba de una tarea; la tasa es la medida que la guía de UX da para aceptar un flujo (`DOC-UX`). Las dos juntas son la parte esencial de esta unidad.

#### 2. Definición

Dos términos de apoyo. Un **participante** es la persona que intenta la tarea en la prueba; no es quien la conduce ni quien la observa. **Pensar en voz alta** es pedirle al participante que diga lo que va pensando mientras hace la tarea, para que quien observa sepa por qué duda.

**¿Cómo se comprueba, observando a un usuario real, si completa el alta sin ayuda?**

**Respuesta: con una prueba de usabilidad de una tarea, cuyo resultado es la tasa de éxito: la proporción de participantes que completan la tarea sin ayuda.**

La definición es de la guía de UX de Lab-Documentos, que la da como instrumento de medición: la tasa de éxito de tarea mide la eficacia, se obtiene como la «Proporción de participantes que completan la tarea sin ayuda» y su uso característico es el «Criterio de aceptación de un flujo» (`DOC-UX`). La misma guía dice por qué conviene: las pruebas de usabilidad moderadas, «observar a alguien intentando completar una tarea real sin ayuda», son «el instrumento de mayor retorno por hora invertida y el que produce evidencia directamente convertible en requisitos» (`DOC-UX`). El Nielsen Norman Group la define igual, como «the percentage of users who were able to complete a task in a study», y la pone en el centro: «User success is the bottom line of usability» (`NNG-EXITO`). Resuelve saber si la pantalla sirve para lo que se hizo, con una persona que hace ese trabajo. **Qué no es:**
- **La opinión de quien revisa.** La guía de UX lo pregunta así: «¿Se midió algo antes de rediseñar, o el criterio de mejora va a ser la opinión del que revise?» (`DOC-UX`). Que a quien construyó la pantalla le parezca clara no cuenta; tampoco la revisión heurística de [T-N4.7.1](#t-n4-7-1).
- **Una prueba automática.** Una prueba de bUnit o de Playwright ([T-N5.5.1](../02-Pruebas/Pruebas.md#t-n5-5-1)) repite pasos que alguien escribió; no puede dudar, ni leer mal un rótulo, ni buscar el alta en el lugar equivocado. Esta prueba no se automatiza ni se delega en un agente: la hace una persona.
- **El tiempo en tarea.** Cuánto tardó es otra medida, de eficiencia, y sirve para comparar versiones ([T-N4.7.3](#t-n4-7-3)).

**¿Qué cuenta como «sin ayuda»?**

**Respuesta: lo que el guion fija antes de la sesión, igual para todos: quien conduce no responde preguntas sobre la pantalla, y si interviene, el resultado es «con ayuda» y no suma a la tasa.**

Resuelve que el número no dependa del humor de quien conduce. Si cada uno decide en el momento cuándo dar una pista, dos sesiones con la misma pantalla dan resultados distintos. El guion de EJ-N4.14 lo resuelve así: a una pregunta, quien conduce responde «¿Qué harías si yo no estuviera?»; si la persona sigue trabada dos minutos o pide ayuda dos veces, quien conduce ayuda con lo mínimo y se anota «con ayuda» con lo que se dijo (parte 4). Los dos umbrales son decisión del guion, no de una norma: lo importante es fijarlos antes y aplicarlos igual (criterio de esta guía). **Qué no es:** un puntaje parcial. El Nielsen Norman Group admite a veces crédito parcial por una tarea a medias, con niveles nombrados con palabras (`NNG-EXITO`); esta guía no lo usa en la tasa: la definición de `DOC-UX` cuenta sólo a quien completa sin ayuda, y los otros dos resultados («con ayuda», «no completó») quedan en el registro con lo que pasó, que es lo que sirve para arreglar la pantalla.

**¿Qué dice una tasa calculada con una sola persona?**

**Respuesta: si esa persona pudo, no cuántas podrían; por eso la tasa se informa con el número de participantes al lado, «1 de 1» o «3 de 5», y nunca como porcentaje solo.**

Resuelve que un número chico no se lea como una medida del público entero. Con un participante la tasa es 0 o 1; con cinco, un participante cambia el resultado en veinte puntos. **Qué no es:** una estadística de la población de usuarios. La prueba breve del Plan de Trabajo es de un usuario de carga: sirve para encontrar dónde se traba una persona real, no para decir qué porcentaje de las personas de carga completa el alta.

El artefacto que deja la sección es el registro de la sesión: tarea, resultado, lo observado con la hora y los hallazgos. Con él, la guía 2 planifica la prueba y registra los defectos ([T-N5.7.2](../02-Pruebas/Pruebas.md#t-n5-7-2)), y la sección siguiente pregunta qué medir si se quiere comparar con otra versión.

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | La prueba del alta del tramo (HC-2) con una persona de carga, con su tasa | C2: se prueba el panel web en un navegador; con la captura del teléfono (guía 7) la tarea y el dispositivo cambian |
| E2 | La misma prueba con el alta del bacheo (HC-5), la otra tarea de T8: el guion sirve igual, con la consigna y los datos del bacheo que están en la parte 4; la pantalla es la de EJ-N4.11 ([U-N4.3](#u-n4-3)) | C5: si se le da un dato incompleto a propósito, lo que se observa es cómo se recupera del rechazo |
| E4 | La sesión se corre sobre el sistema levantado desde cero en el cierre (I5): el guion pide la base sembrada otra vez antes de cada sesión | — |
| E7 | La tasa de éxito es el criterio de aceptación de la tarea de usabilidad: «completó sin ayuda» se escribe antes de la sesión | C1, ver el párrafo de abajo |
| E3, E5, E6 · No aplica | E3 se trabaja desde QGIS; E5 es de la app de la guía 7; E6 queda fuera del compromiso | — |

**En C1, B frente a C.** Con B, la prueba es la aceptación de la tarea de usabilidad, con el criterio escrito en la historia. Con C, el guion y el criterio pueden ir a la especificación, pero la sesión no se delega: un agente puede escribir el guion, no puede ser el participante.

#### 4. Ejemplos concretos

**EJ-N4.14 (AC, ver la [apertura](#u-n4-7)): el guion, la planilla y cómo se levanta la pantalla.** La sesión no se condujo: lo que sigue es el material para conducirla, no un resultado.

Para levantar la pantalla, desde la carpeta del ejemplo, en tres terminales. Son las órdenes del lector, las de `README.md`; `SALIDA.md` (pasos 4 y 5) corrió lo mismo dentro del contenedor del SDK, unido a la red de la base (`--network container:tramos-pg`), sin publicar el puerto y con `dotnet run --no-build` (las opciones de `docker run` se explican en [U-N6.2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#u-n6-2), la unidad dueña):

```bash
# 1. la base
docker run --rm --name tramos-pg -e POSTGRES_PASSWORD=guias -p 127.0.0.1:5432:5432 \
  -v tramos-pg:/var/lib/postgresql postgis/postgis:18-3.7
# 2. la semilla y la API (la semilla borra la base «tramos»: correla con la API parada)
export ConnectionStrings__Tramos="Host=127.0.0.1;Port=5432;Username=postgres;Password=guias;Database=tramos"
dotnet run --project tests/EJ-N4.14.Tramos.Semilla
dotnet run --project src/EJ-N4.14.Tramos.WebAPI --urls http://127.0.0.1:5071
# 3. el panel, para la prueba con un usuario
dotnet run --project src/EJ-N4.14.Tramos.Panel --urls http://127.0.0.1:5081
```

La semilla deja «Sembrado: 2 zonas, 3 rutas y 2 tramos.» (`SALIDA.md`, paso 4). Se abre `http://127.0.0.1:5081/tramos`, no `/tramos/nuevo`: encontrar el alta es parte de la tarea. Antes de cada sesión, con la API parada, se vuelve a sembrar: la tarea da de alta `RN99990040`, y la sesión siguiente lo encontraría repetido.

El guion, completo (se escribe a mano):

~~~markdown
# Guion de la prueba de usabilidad · El alta de un tramo

Una prueba de **una tarea** con **un usuario de carga**: ¿completa el alta de un tramo sin ayuda? La conduce un practicante y la observa otro. El resultado va en [`Registro.md`](Registro.md), una planilla por sesión.

**Qué mide:** la tasa de éxito de la tarea, la proporción de participantes que la completan sin ayuda. Con un participante, es 0 o 1: dice si esta persona pudo, no cuántas podrían. **Qué no mide:** si la pantalla «gusta», ni lo que opina quien la construyó.

## 1. Antes de la sesión

- **El panel y la API corren** sobre la base sembrada con el conjunto de ejemplo del caso (ILUSTRATIVO), como dice `README.md`. Se abre `/tramos` en el navegador, no `/tramos/nuevo`: encontrar el alta es parte de la tarea.
- **Se prueba que la tarea se puede hacer** con el código de la consigna: si `RN99990040` ya está cargado por un ensayo anterior, se para la API, se vuelve a sembrar y se arranca de nuevo.
- **Roles.** Quien **conduce** lee la consigna, responde sólo lo que este guion permite y decide cuándo termina la tarea. Quien **observa** no habla: anota en el registro lo que la persona hace, dice y duda, con la hora.
- **El participante** es una persona de carga (o alguien que hace ese trabajo) que no vio esta pantalla. No se anota su nombre ni ningún dato personal: es «P1», «P2»…

## 2. Lo que se le dice al participante (leído, igual para todos)

> Gracias por venir. Vamos a probar una pantalla del panel, no a vos: si algo no sale, es un problema de la pantalla y es lo que queremos encontrar. Te voy a dar una tarea; hacela como lo harías en tu trabajo. Si podés, contá en voz alta lo que vas pensando. No te puedo ayudar mientras la hacés; si querés dejarla, decilo y está bien.

## 3. La tarea (leída y entregada en papel)

> Llegó el alta de un tramo nuevo de la ruta RN9999: el tramo RN99990040, pavimentado, que va del kilómetro 20 al 31,5. Cargalo en el panel. Avisá cuando creas que terminaste.

Los datos son los de la historia HC-2 del caso (ILUSTRATIVOS). La consigna no nombra botones ni menús.

## 4. Durante la tarea

- **Quien conduce no ayuda.** A una pregunta responde: «¿Qué harías si yo no estuviera?». Si la persona sigue trabada **dos minutos** sin avanzar, o pide ayuda dos veces (los dos umbrales son una decisión de este guion, no de una norma: se fijan antes y valen igual para todos), quien conduce ayuda con lo mínimo y se anota **«con ayuda»**, con lo que se dijo.
- **Quien observa anota,** con la hora: dónde busca el alta, qué campo duda, qué mensaje lee, qué hace después de un rechazo, cuándo dice que terminó.
- **Si aparece un rechazo** (por ejemplo, un dato mal tipeado), no se interviene: cómo se recupera es parte de lo que se observa.
- **El tiempo en tarea** se toma desde que termina de leerse la consigna hasta que la persona dice que terminó (opcional: sirve para comparar con otra versión, no para juzgar esta).

## 5. Qué cuenta como resultado

| Resultado | Cuándo |
| --- | --- |
| **Completó sin ayuda** | La pantalla muestra «Tramo RN99990040 guardado.» con los datos de la consigna, y nadie la ayudó |
| **Completó con ayuda** | Lo guardó, pero quien conduce intervino (§4) |
| **No completó** | Lo dejó, se agotó el tiempo (diez minutos), o dijo que terminó sin haberlo guardado, o guardó otros datos |

Sólo «completó sin ayuda» suma a la tasa de éxito. Que el tramo quede bien guardado se mira en la pantalla de éxito (los datos los publica la API) o en `/tramos`.

## 6. Al terminar

- Una sola pregunta abierta: «¿Hubo algo que te costó o te sorprendió?». Se anota tal cual.
- El cuestionario SUS es **opcional**: mide la satisfacción percibida y sirve para comparar mediciones, no da un valor absoluto. Si se usa, va aparte, con su fuente.
- Quien observa pasa los hallazgos a `Registro.md` el mismo día: qué pasó, en qué pantalla, y la heurística que toca (ver [`Revision-Heuristica.md`](Revision-Heuristica.md)), sin proponer todavía el arreglo.

## 7. Lo que esta prueba no es

No es la revisión heurística: ahí un especialista mira la pantalla contra una lista, sin participantes. No es una prueba automática: las pruebas de `tests/` dicen si la pantalla hace lo que el flujo pide; esta dice si una persona la puede usar.
~~~

Cuatro decisiones del guion, para mirar con cuidado. La consigna da los datos de la historia HC-2 («del kilómetro 20 al 31,5») y no nombra ni un botón: si dijera «tocá Nuevo tramo», la prueba mediría si la persona sabe seguir instrucciones. Los umbrales (dos minutos trabada, dos pedidos de ayuda, diez minutos en total) se escriben antes y no se cambian en la sesión. El participante no tiene nombre en el registro: es «P1», sin datos personales. Y el éxito se comprueba en la pantalla, con el texto que muestra el panel sólo cuando la API dijo que sí («Tramo RN99990040 guardado.», el acuse de [T-N4.3.5](#t-n4-3-5)), no con lo que la persona cree.

**La otra mitad de T8: el alta del bacheo.** El Plan pide la prueba con las dos altas, «alta de tramo y bacheo». El guion de EJ-N4.14 trae sólo la del tramo, porque la pantalla del bacheo es la de EJ-N4.11 ([U-N4.3](#u-n4-3)). Para el bacheo se usa el mismo guion con otra consigna, armada con los datos de la historia HC-5 del caso (ILUSTRATIVOS) y, otra vez, sin nombrar botones ni menús:

> Se detectó un bacheo en el tramo RN99990020, en el kilómetro 3,25, de 1,80 metros cuadrados. Cargalo en el panel. Avisá cuando creas que terminaste.

El éxito se mira igual, en la pantalla: el panel de EJ-N4.11 muestra el acuse sólo con el bacheo que la API acaba de guardar, «Bacheo guardado en el tramo RN99990020, progresiva 3,25 km.» (`SALIDA.md` de EJ-N4.11, paso 10). Esa semilla ya trae un bacheo en el km 3,25 (`SALIDA.md` de EJ-N4.11, paso 7): verlo en la lista no prueba que la persona haya cargado el suyo; lo prueba el acuse. Esta consigna no se probó con ninguna sesión, como la del tramo.

La planilla, completa (se escribe a mano; en el ejemplo está vacía, como corresponde a una sesión que no se condujo):

~~~markdown
# Registro de la sesión · El alta de un tramo

Una copia de esta planilla por sesión (`Registro-P1.md`, `Registro-P2.md`…). Se llena durante y después de la sesión, según [`Guion.md`](Guion.md). **Esta planilla está vacía:** con este ejemplo no se condujo ninguna sesión con un usuario, y ningún resultado de aquí sale de una.

## Datos de la sesión

| Dato | Valor |
| --- | --- |
| Participante | P_ (sin nombre ni datos personales) |
| Fecha y hora | |
| Conduce | |
| Observa | |
| Versión del panel | (la revisión del repositorio, `git rev-parse --short HEAD`) |
| Navegador y dispositivo | |

## La tarea

| Dato | Valor |
| --- | --- |
| Resultado | Completó sin ayuda / Completó con ayuda / No completó |
| Si hubo ayuda, qué se dijo y cuándo | |
| Tiempo en tarea (opcional) | mm:ss |
| Lo que dijo al terminar | |

## Lo observado, con la hora

| Hora | Pantalla | Qué hizo o dijo |
| --- | --- | --- |
| | | |

## Hallazgos

| N.º | Qué pasó (lo observado, no la solución) | Pantalla y elemento | Heurística | ¿Impidió completar la tarea? |
| --- | --- | --- | --- | --- |
| 1 | | | | Sí / No |

## La tasa de éxito, con todas las sesiones

tasa de éxito = participantes que completaron sin ayuda ÷ participantes

Se informa con el número de participantes al lado («1 de 1», «3 de 5»): con pocos, el porcentaje solo engaña.
~~~

La columna «¿Impidió completar la tarea?» reemplaza una escala de gravedad: con una sola tarea, lo que importa de cada hallazgo es si dejó a la persona sin terminar. Una escala de gravedad propia no se adoptó porque no se verificó ninguna (criterio de esta guía). La fila «Versión del panel» ata el resultado a un commit: si la pantalla cambia, la tasa de antes no vale para la nueva.

**Lo que queda por hacer, y quién lo hace.** Conducir la sesión es la actividad de la unidad: la hace el practicante, con una persona de carga, sobre la pantalla que construyó. Ningún resultado de este capítulo la reemplaza: la tasa de EJ-N4.14 no existe hasta que alguien la mida.

#### 5. Preguntas guía

- ¿Qué cuenta como «sin ayuda»? Si la persona pregunta «¿la progresiva va con coma?» y quien conduce dice «probá», ¿fue ayuda?
  *Pista:* [T-N4.7.2](#t-n4-7-2): el segundo bloque de la parte 2 y el §4 del guion.
- «¿Se midió algo antes de rediseñar?» (`DOC-UX`): si después de la sesión se cambia la ayuda de las progresivas, ¿qué hay que hacer para saber si mejoró?
  *Pista:* [T-N4.7.2](#t-n4-7-2): el tercer bloque de la parte 2, y [T-N4.7.3](#t-n4-7-3).
- La persona dice «listo» con el formulario todavía abierto y un mensaje de error debajo del código. ¿Qué resultado se anota?
  *Pista:* [T-N4.7.2](#t-n4-7-2): el §5 del guion.
- ¿Por qué la consigna no dice «tocá Nuevo tramo»?
  *Pista:* [T-N4.7.2](#t-n4-7-2): el párrafo «Cuatro decisiones del guion».
- ¿Qué hallazgos de la revisión heurística de [T-N4.7.1](#t-n4-7-1) hay que mirar durante la sesión?
  *Pista:* [T-N4.7.2](#t-n4-7-2): el párrafo «Lo que sigue» de `Revision-Heuristica.md`.
- ¿Cuándo no aplica? Cuando no hay una tarea que una persona haga en la pantalla (un servicio sin interfaz), o cuando no se consigue ninguna persona que haga ese trabajo: una sesión con un compañero que construyó el panel no mide lo mismo, y si se hace, se dice.
  *Pista:* [T-N4.7.2](#t-n4-7-2): la parte 2, «Qué no es», y el §1 del guion, «El participante».

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Se la mostramos a un compañero y le gustó» | Una persona de carga intentó la tarea sin ayuda; el resultado está en el registro con la hora |
| La consigna dice qué botones tocar | La consigna da los datos de la historia y no nombra la interfaz |
| Quien conduce decide en el momento cuándo ayudar | Los umbrales se fijan en el guion, antes, y valen igual para todos |
| «Tasa de éxito: 100 %» | «1 de 1 completó sin ayuda», con la versión del panel |
| El registro anota la solución: «poner un desplegable» | El registro anota lo que pasó: «buscó la ruta en la lista de tramos» |
| El participante con nombre y apellido | «P1», sin datos personales |

**Antipatrones.** Ayudar «un poquito» y anotar «sin ayuda». Probar con quien hizo la pantalla. Explicar la pantalla antes de la tarea. Defender la pantalla durante la sesión («es que ese campo…»). Informar un porcentaje sin el número de participantes. Probar contra una base que ya tiene el tramo de la consigna: la persona falla por el dato, no por la pantalla.

**Puntos clave.**
- La tasa de éxito es la proporción de participantes que completan la tarea sin ayuda.
- «Sin ayuda» se define en el guion, antes de la sesión.
- Con pocos participantes, la tasa se informa como «n de m».
- La prueba la hace una persona real; no se automatiza ni se delega.

#### 7. Anexo

Plantilla comentada del guion (el de EJ-N4.14 es el modelo; la planilla se comenta con él):

| Parte | Pregunta que la completa |
| --- | --- |
| Qué mide y qué no | ¿Qué número sale de la prueba, y qué cosas no dice? |
| Antes de la sesión | ¿Qué tiene que estar corriendo, con qué datos, y cómo se comprueba que la tarea se puede hacer? |
| Roles | ¿Quién conduce, quién observa, y qué puede decir cada uno? |
| Participante | ¿Quién es (rol, no nombre) y por qué no vio la pantalla? |
| Texto de bienvenida | ¿Qué se le dice, igual para todos, para que sepa que se prueba la pantalla y no a la persona? |
| Consigna | ¿Qué datos de la historia se le dan, sin nombrar la interfaz? |
| Durante la tarea | ¿Qué responde quien conduce a una pregunta? ¿Con qué umbrales interviene? ¿Qué anota quien observa? |
| Resultados | ¿Qué cuenta como «completó sin ayuda», «con ayuda» y «no completó», y dónde se mira que el dato quedó guardado? |
| Al terminar | ¿Qué única pregunta se hace, y adónde van los hallazgos? |
| Planilla | ¿Qué versión del panel se probó, con qué navegador? ¿Cómo se calcula e informa la tasa? |

**Lista de verificación.**
- [ ] La consigna da datos de la historia y no nombra botones ni menús.
- [ ] Los umbrales de ayuda y de tiempo están escritos antes de la sesión.
- [ ] El éxito se comprueba en la pantalla, con el dato guardado.
- [ ] El registro tiene la versión del panel y ningún dato personal.
- [ ] La tasa se informa como «n de m».
- [ ] Los hallazgos dicen lo que pasó, no la solución.

**Fuentes.**
- `DOC-UX` (ver [T-N4.7.1](#t-n4-7-1)): L117, L125, L388.
- Jakob Nielsen y Raluca Budiu, *Success Rate: The Simplest Usability Metric* (`NNG-EXITO`), Nielsen Norman Group, https://www.nngroup.com/articles/success-rate-the-simplest-usability-metric/ (publicado el 17/2/2001, revisado el 20/7/2021; consultado el 2026-12-09).
- `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/README.md`, `USABILIDAD/Guion.md`, `USABILIDAD/Registro.md` y `SALIDA.md` (pasos 4 y 5) del repositorio de guías (2026-12-09); `Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/SALIDA.md` (pasos 7 y 10), para la consigna del bacheo.

<a id="t-n4-7-3"></a>
### T-N4.7.3 Tiempo en tarea y SUS

Marca PPS: complementario (tiempo en tarea) · opcional (SUS) · Escenarios: E1, E2 · Ejemplos: EJ-N4.14 (AC, ver la [apertura](#u-n4-7); aquí, la medición del tiempo en el guion y la columna de la planilla; sin medición)

#### 1. Resumen ejecutivo

**Qué se aprende.** A medir el tiempo en tarea para comparar dos versiones de una pantalla, a resumirlo con la mediana, y a leer un puntaje SUS como lo que es: una medida para comparar, no una nota.

**Qué se necesita.** El guion de [T-N4.7.2](#t-n4-7-2) y dos versiones de la pantalla que se quieran comparar.

La prueba de [T-N4.7.2](#t-n4-7-2) dice si la persona pudo. Cuando la pantalla cambia (por ejemplo, después de arreglar la ayuda de las progresivas), aparece otra pregunta: ¿la nueva se usa más rápido que la anterior? Para eso sirven el tiempo en tarea, que mide eficiencia, y el cuestionario SUS, que mide la satisfacción percibida. Las dos son medidas de comparación: con una sola versión no dicen nada que se pueda usar. Por eso en EJ-N4.14 quedan como opcionales y sin medir.

#### 2. Definición

Un término de apoyo. La **mediana** de una lista de números es el valor del medio cuando se los ordena; si la lista es par, el promedio de los dos del medio. A diferencia del promedio, un valor extremo (alguien que tardó diez minutos) no la arrastra.

**¿Cómo se sabe si la versión nueva se usa más rápido que la anterior?**

**Respuesta: midiendo el tiempo en tarea con la misma tarea en las dos versiones y comparando las medianas.**

La guía de UX de Lab-Documentos lo da como segundo instrumento: el tiempo en tarea mide la eficiencia, se obtiene como la «Mediana del tiempo hasta completar» y su uso característico es la «Comparación entre versiones» (`DOC-UX`). Resuelve decidir con un dato si un cambio mejoró la pantalla. Como la fuente lo define «hasta completar», el tiempo se toma de quienes completaron la tarea; quien no la completó queda en la tasa, no en el tiempo (criterio de esta guía, leído de esa definición). **Qué no es:** la tasa de éxito. La tasa mide eficacia (¿pudo?) y el tiempo mide eficiencia (¿cuánto le costó?) (`DOC-UX`): una pantalla puede ser más rápida y dejar a más gente sin terminar. Tampoco es un juicio sobre una sola versión: «tardó 3 minutos» no dice si es mucho o poco sin otra versión al lado.

Un cálculo, para ver la mediana (ILUSTRATIVO: los tiempos son inventados, no salen de ninguna sesión). Si cinco personas completan el alta en 1:40, 2:05, 2:10, 2:30 y 9:50, la mediana es 2:10, el tercer valor ordenado; el promedio sería 3:39, arrastrado por quien tardó casi diez minutos. Ese caso extremo no se borra: va al registro, porque es probable que ahí haya un hallazgo.

**¿Cómo se compara lo que las personas sienten al usar dos versiones de la pantalla?**

**Respuesta: con el cuestionario SUS (System Usability Scale), diez preguntas que dan un puntaje de 0 a 100 que sirve para comparar mediciones del mismo instrumento.**

La guía de UX lo describe como el tercer instrumento: mide la «Satisfacción percibida», con un «Cuestionario de 10 ítems, puntaje 0–100», y su uso característico es el «Seguimiento longitudinal; comparación entre productos» (`DOC-UX`). Lo propuso John Brooke, y su puntaje «no es un porcentaje y no debe leerse como tal; su utilidad está en la comparación entre mediciones del mismo instrumento, no en su valor absoluto» (`DOC-UX`). El Nielsen Norman Group dice lo mismo: «the 0–100 score is not equivalent to a percentage score, such as on an exam» (`NNG-SUS`). Resuelve tener una medida de la impresión de la persona que se puede repetir igual en otra versión. **Qué no es:** una nota ni una tasa. Un 70 no quiere decir que «al 70 % le gustó», ni que la pantalla aprobó. Y no reemplaza la observación: una persona puede puntuar alto una pantalla con la que no completó la tarea. El texto de las diez preguntas no se transcribe aquí porque no se verificó contra la fuente original: quien lo use lo toma de su fuente y la cita (SIN VERIFICAR).

El artefacto que deja la sección es una columna más en el registro (el tiempo, en `mm:ss`) y, si se usa, el puntaje SUS de cada participante, siempre con la versión del panel al lado. Con eso, la sección siguiente pasa de cómo se usa la pantalla a quién puede usarla: con teclado, sin ver el borde rojo ([T-N4.7.4](#t-n4-7-4)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Comparar el alta del tramo antes y después de un cambio (por ejemplo, la ayuda de las progresivas, H4 de [T-N4.7.1](#t-n4-7-1)) | C2: un tiempo medido en el navegador de escritorio no se compara con uno medido en el teléfono |
| E2 | Lo mismo con el alta del bacheo | C5: si la consigna trae un dato que la API rechaza, el tiempo incluye la recuperación; las dos versiones tienen que tener la misma consigna |
| E3 a E7 · No aplica | E3 se trabaja desde QGIS; E4 levanta el sistema; E5 es de la guía 7; E6 queda fuera; en E7 el Plan pide la prueba de una tarea, que se acepta con la tasa (`DOC-UX`), no con el tiempo | — |

La fuente nombra otro uso del tiempo en tarea, la comparación «entre origen y destino» en un escenario de su propio ejemplo (`DOC-UX`). En el caso no se mide: el sistema de referencia es contraste, no requisito.

#### 4. Ejemplos concretos

**EJ-N4.14 (AC, ver la [apertura](#u-n4-7)): dónde se mide, y por qué no hay medición.** El ejemplo tiene una sola versión de la pantalla, así que no hay nada que comparar: el tiempo y el SUS quedan preparados y sin medir. El guion fija cuándo empieza y cuándo termina el tiempo (§4): «se toma desde que termina de leerse la consigna hasta que la persona dice que terminó (opcional: sirve para comparar con otra versión, no para juzgar esta)». La planilla tiene su fila: «Tiempo en tarea (opcional) | mm:ss». Y el SUS queda en el §6 del guion como opcional: «mide la satisfacción percibida y sirve para comparar mediciones, no da un valor absoluto. Si se usa, va aparte, con su fuente». El guion y la planilla completos están en la parte 4 de [T-N4.7.2](#t-n4-7-2).

Para comparar dos versiones con este material hacen falta tres cosas que el ejemplo no tiene: la segunda versión de la pantalla, con su commit en la fila «Versión del panel»; la misma consigna y el mismo tipo de participante en las dos; y quién mide el tiempo, que es quien observa, con un reloj, desde el final de la lectura de la consigna hasta el «terminé». Un tiempo tomado de los registros del servidor no sirve: mide desde que llega el pedido, no desde que la persona empieza a buscar el alta.

#### 5. Preguntas guía

- ¿Contra qué versión se compara? Si sólo hay una, ¿qué se hace con el tiempo medido?
  *Pista:* [T-N4.7.3](#t-n4-7-3): el primer bloque de la parte 2 y el primer párrafo de la parte 4.
- ¿Por qué el puntaje SUS no se lee como porcentaje?
  *Pista:* [T-N4.7.3](#t-n4-7-3): el segundo bloque de la parte 2, las dos citas.
- En el cálculo de la parte 2, ¿qué cambia si se usa el promedio en vez de la mediana, y qué se hace con quien tardó 9:50?
  *Pista:* [T-N4.7.3](#t-n4-7-3): el cálculo ILUSTRATIVO de la parte 2.
- ¿Se puede comparar el tiempo de quien no completó la tarea?
  *Pista:* [T-N4.7.3](#t-n4-7-3): la definición de `DOC-UX` y lo que esta guía lee de ella.
- ¿Cuándo no aplica? Cuando hay una sola versión y nada con qué compararla: medir el tiempo no da información, y la prueba breve del Plan es de una tarea, que se acepta con la tasa (`DOC-UX`). Tampoco cuando las dos versiones se probaron con tareas o personas distintas.
  *Pista:* [T-N4.7.3](#t-n4-7-3): el «Qué no es» del primer bloque de la parte 2.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «Tardó 3 minutos: es rápida» | «Mediana 2:10 en la versión nueva frente a 3:05 en la anterior, misma consigna, 5 y 5 participantes» (la forma; los números de este ejemplo serían inventados) |
| El promedio, con un caso extremo adentro | La mediana, y el caso extremo como hallazgo en el registro |
| «SUS de 70: el 70 % está satisfecho» | «SUS de 70 en la versión nueva frente a 62 en la anterior, mismo cuestionario» |
| El tiempo tomado de los registros del servidor | El tiempo tomado por quien observa, desde el final de la consigna |
| Se compara el tiempo de quien no terminó | El tiempo es de quienes completaron; los demás quedan en la tasa |

**Antipatrones.** Medir el tiempo de una sola versión y presentarlo como juicio. Cambiar la consigna entre las dos versiones. Mezclar participantes de carga con compañeros del equipo. Apurar a la persona porque se mide el tiempo: la prueba deja de medir lo que mide. Leer el SUS como nota.

**Puntos clave.**
- El tiempo en tarea mide eficiencia; la tasa de éxito, eficacia.
- El tiempo se resume con la mediana y sirve para comparar versiones.
- El SUS da de 0 a 100 y no es un porcentaje: sirve para comparar mediciones del mismo instrumento.
- Con una sola versión, el tiempo y el SUS quedan preparados y sin conclusiones.

#### 7. Anexo

Plantilla comentada de la comparación entre versiones (sin archivo propio: va como un apartado del registro cuando hay dos versiones):

| Campo | Pregunta que lo completa |
| --- | --- |
| Versiones | ¿Qué dos commits del panel se comparan, y qué cambió entre ellos? |
| Consigna | ¿Es la misma en las dos? |
| Participantes | ¿Cuántos en cada versión, y del mismo tipo (personas de carga que no vieron la pantalla)? |
| Tasa | ¿«n de m» en cada versión? |
| Tiempo | ¿Mediana de quienes completaron, en cada versión, tomada por quien observa? |
| SUS (opcional) | ¿El mismo cuestionario, con su fuente? ¿Puntajes por participante y su resumen? |
| Lectura | ¿Qué cambió, y qué no se puede concluir con tan pocos participantes? |

**Lista de verificación.**
- [ ] Hay dos versiones, cada una con su commit.
- [ ] La consigna y el tipo de participante son los mismos.
- [ ] El tiempo es de quienes completaron, resumido con la mediana.
- [ ] El SUS, si se usa, va con su fuente y no se lee como porcentaje.
- [ ] La conclusión dice cuántos participantes la sostienen.

**Fuentes.**
- `DOC-UX` (ver [T-N4.7.1](#t-n4-7-1)): L125, L126, L127, L129.
- Page Laubheimer, *Beyond the NPS: Measure Perceived Usability with the SUS, NASA-TLX, and the Single Ease Question* (`NNG-SUS`), Nielsen Norman Group, https://www.nngroup.com/articles/measuring-perceived-usability/ (publicado el 11/2/2018, revisado el 19/8/2026; consultado el 2026-12-09).
- `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/USABILIDAD/Guion.md` y `USABILIDAD/Registro.md` del repositorio de guías (2026-12-09).

<a id="t-n4-7-4"></a>
### T-N4.7.4 Accesibilidad verificable

Marca PPS: complementario · Escenarios: E1, E2 · C1, C2, C5 · Ejemplos: EJ-N4.14 (AC, ver la [apertura](#u-n4-7); aquí, `ACCESIBILIDAD.md`, el cambio de la pantalla, las pruebas de `Accesibilidad/` y las dos fallas provocadas)

#### 1. Resumen ejecutivo

**Qué se aprende.** A escribir un requisito de accesibilidad con un identificador, un criterio de éxito de WCAG 2.2 con su número y su nivel, lo que se comprueba y la prueba que lo comprueba; a escribir esa prueba sobre el HTML de la pantalla; y a provocar la falla para ver que la prueba la detecta, aunque la pantalla se vea igual.

**Qué se necesita.** La pantalla del alta (EJ-N4.10, [U-N4.2](#u-n4-2)), leer una prueba de bUnit ([T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2)) y el SDK o la imagen de la [apertura](#u-n4-7).

«El panel es accesible» no se puede comprobar: no dice para quién, con qué criterio ni cómo se sabría que no lo es. Esta sección escribe dos requisitos que sí se pueden comprobar, para el alta del tramo: que se complete sólo con teclado (criterio 2.1.1 de WCAG 2.2) y que un dato rechazado quede identificado y descrito en texto (criterio 3.3.1). Cada uno tiene su prueba, y cada prueba tiene una falla provocada: un cambio de una línea que no altera lo que se ve y que la prueba del flujo no detecta, pero la de accesibilidad sí. El Plan de Trabajo de la PPS no pide accesibilidad de la interfaz: buscada la raíz «accesib» en su texto completo, aparece cuatro veces, y las cuatro hablan de acceso: «accesible desde cualquier equipo», «accesible desde cualquier máquina» y dos veces accesible «desde QGIS»; WCAG no aparece. El tema es complementario, con dos criterios de nivel A.

#### 2. Definición

Cinco términos de apoyo. **WCAG** (Web Content Accessibility Guidelines) es la recomendación del W3C, el consorcio que publica los estándares de la web, sobre accesibilidad del contenido web; la edición vigente de la versión 2.2 es del 12 de diciembre de 2024. Un **criterio de éxito** es una condición numerada de WCAG que se cumple o no («2.1.1 Teclado»), con un **nivel de conformidad**: A, AA o AAA. Un **lector de pantalla** es el programa que lee en voz alta (o en braille) lo que hay en la pantalla, para quien no la ve. **ARIA** es un conjunto de atributos HTML (`aria-…`) que le dicen a ese programa lo que el HTML solo no dice: `aria-invalid="true"` marca un campo con error, y `aria-describedby` nombra los elementos que lo describen. El **foco** es el elemento que recibe lo que se teclea; `Tab` lo mueve al siguiente, y `tabindex="-1"` saca un elemento de ese recorrido.

**¿Cómo se escribe un requisito de accesibilidad que una prueba pueda hacer fallar?**

**Respuesta: con un identificador, el criterio de éxito de WCAG 2.2 que cumple (número, nombre y nivel), lo que se comprueba en esta pantalla y la prueba que lo comprueba.**

La guía de UX de Lab-Documentos lo plantea así: «La formulación inaceptable es «la aplicación debe ser accesible». La formulación verificable declara nivel de conformidad, alcance y criterios concretos de `WCAG 2.2`» (`DOC-UX`), y cierra su tabla de requisitos con la diferencia: «accesibilidad como intención y accesibilidad como requisito: la segunda tiene ID, dueño y prueba que falla» (`DOC-UX`). Su tabla de ejemplo, para otro dominio, ya trae los dos criterios de esta sección: 2.1.1 Teclado, nivel A (`DOC-UX`), y 3.3.1 Identificación de errores, nivel A (`DOC-UX`). WCAG 2.2 define tres niveles: «A (lowest), AA, and AAA (highest)» (WCAG 2.2, en adelante `WCAG22`, «Conformance»). Resuelve que el requisito se pueda verificar en cada cambio, sin discutir qué quería decir. **Qué no es:**
- **La accesibilidad declarativa.** «El sistema cumplirá con estándares de accesibilidad.» La guía de UX la pone entre los antipatrones: «No cita nivel, no cita criterio, no genera ninguna prueba que pueda fallar. Es indistinguible de no haber escrito nada, salvo por el efecto tranquilizador» (`DOC-UX`).
- **La revisión heurística.** Las heurísticas de [T-N4.7.1](#t-n4-7-1) preguntan si la pantalla se entiende; un criterio de WCAG pregunta si se puede usar sin mouse o sin ver.
- **Cumplir WCAG entera.** Dos criterios de nivel A cubren sólo lo que dicen. La conformidad de una página con un nivel pide todos los criterios de ese nivel, y eso esta sección no lo afirma.

**¿Qué pide el requisito de teclado, y cómo se comprueba sin un navegador?**

**Respuesta: que toda la funcionalidad se pueda operar con el teclado (2.1.1, nivel A); se comprueba en el HTML buscando acciones atadas sólo al puntero y elementos sacados del recorrido de `Tab`.**

El criterio dice: «All functionality of the content is operable through a keyboard interface without requiring specific timings for individual keystrokes», con una excepción para lo que depende del recorrido del movimiento, como dibujar a mano alzada (`WCAG22-TECLADO`). Resuelve que quien no usa mouse (por una discapacidad motora, porque usa un lector de pantalla, o porque carga datos rápido con el teclado) pueda dar de alta un tramo. La página de WCAG que explica el criterio lista, entre las técnicas suficientes, «H91: Using HTML form controls and links», y entre las fallas, «F54: Failure of Success Criterion 2.1.1 due to using only pointing-device-specific event handlers (including gesture) for a function» (`WCAG22-TECLADO`). De ahí sale la comprobación de EJ-N4.14: todo elemento con un manejador de puntero (`@onclick` y parecidos) tiene que ser un control nativo (`button`, `input`, `select`, `textarea`, `form`) o un enlace con `href`, porque un `div` con `@onclick` no recibe el foco ni responde a Enter. Y ningún control (nativo, enlace o con manejador) lleva `tabindex` negativo: un botón fuera del recorrido de `Tab` hace algo que el teclado no alcanza (criterio de esta guía; la página no da una falla con ese número). La regla es para los controles, no para todo elemento: `tabindex="-1"` también sirve para lo que no se recorre con Tab pero tiene que recibir el foco desde el código. MDN da dos ejemplos, el diálogo que se abre y el mensaje de error: «`tabindex="-1"` may be useful for elements that should not be navigated to directly using the Tab key, but need to have keyboard focus set to them» (`MDN-TABINDEX`). **Qué no es:** el destino de un foco programático (el título de un diálogo, el aviso de error al que se lleva el foco); ese `tabindex="-1"` no viola nada. Tampoco es el foco visible. Que el foco se vea al pasar con `Tab` es otro criterio, 2.4.7, de nivel AA (`DOC-UX`), y no se comprueba aquí.

**¿Qué pide el requisito de error, y qué hace falta además del borde rojo?**

**Respuesta: que el campo con error quede identificado y el error se describa en texto (3.3.1, nivel A); en la pantalla del alta, el texto de la regla debajo del campo y asociado a él, para que un lector de pantalla lo lea al llegar.**

El criterio dice: «If an input error is automatically detected, the item that is in error is identified and the error is described to the user in text» (`WCAG22`, 3.3.1). Su intención es que la persona sepa que hubo un error y pueda determinar qué está mal (`WCAG22-ERROR`, «Intent»). Entre sus técnicas suficientes está «G85: Providing a text description when user input falls outside the required format or values» (`WCAG22-ERROR`): el texto de la regla, que la pantalla del alta ya muestra desde [T-N4.2.3](#t-n4-2-3). Resuelve que el error no dependa del color: el borde rojo solo no lo ve quien no distingue el rojo ni quien no ve la pantalla. **Qué no es:**
- **Sólo `aria-invalid`.** La marca dice que el campo tiene un error, no cuál. La página del criterio no lista el uso de `aria-invalid` entre sus técnicas suficientes (`WCAG22-ERROR`): lo que cumple el criterio es el texto.
- **El texto suelto.** El mensaje debajo del campo se ve, pero un lector de pantalla que llega al campo no sabe que ese párrafo le corresponde. EJ-N4.14 lo asocia con `aria-describedby`. Esa asociación es criterio de esta guía, para que la descripción llegue a quien usa lector de pantalla; la página de 3.3.1 no la exige.

El artefacto que deja la sección, `ACCESIBILIDAD.md` con sus dos requisitos y sus pruebas, cierra el capítulo: con la revisión, el guion, la planilla y los requisitos, la pantalla del alta tiene su evaluación entera, y la guía 2 la toma para su plan de pruebas ([U-N5.7](../02-Pruebas/Pruebas.md#u-n5-7)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1 | Los dos requisitos del alta del tramo, con sus 14 pruebas | C2: se prueba el panel web; la app del teléfono (guía 7) tiene otras herramientas de accesibilidad. C5: cada rechazo de un dato incompleto o fuera del diccionario es un caso de A11Y-ALTA-2 (la ruta que no existe, la progresiva fuera del diccionario, el destino igual al origen, la superficie que falta) |
| E2 | Los mismos dos requisitos valen para el alta del bacheo (EJ-N4.11): un valor de catálogo rechazado tiene que quedar en su campo, descrito en texto. No se probaron en esa pantalla | C4 y C5: igual que en E1 |
| E4 | Las pruebas de accesibilidad son parte de `dotnet test`: corren en la computadora nueva como las demás | — |
| E7 | El requisito con ID entra a la lista como un requisito no funcional, con su prueba; «el panel será accesible» no entra | C1, ver el párrafo de abajo |
| E3, E5, E6 · No aplica | E3 se trabaja desde QGIS; E5 es de la app de la guía 7; E6 queda fuera del compromiso | — |

**En C1, B frente a C.** Con B, el requisito se escribe en la tarea y la prueba se suma con la pantalla. Con C, el requisito con su ID va a la especificación y su prueba es la compuerta: un agente que genera un `div` con `@onclick` no la pasa. En los dos, quien escribe la prueba la hace fallar una vez a propósito.

#### 4. Ejemplos concretos

**EJ-N4.14 (AC, ver la [apertura](#u-n4-7)): los dos requisitos, sus pruebas y sus dos fallas.**

Lo que sigue va en este orden: el documento de los requisitos (`ACCESIBILIDAD.md`); el cambio en la pantalla; las comprobaciones (`Requisitos.cs`); las pruebas sin API y la prueba contra la API; cómo se corre, con su salida; y las dos fallas provocadas. Los tres archivos de código se escriben enteros; si es la primera lectura, conviene leer los requisitos y saltar a «Cómo se corre», y volver al código después.

**El documento de los requisitos,** completo (se escribe a mano):

~~~markdown
# Requisitos de accesibilidad del alta de un tramo

Dos requisitos de nivel A de WCAG 2.2, escritos para que una prueba los pueda hacer fallar: cada uno tiene un ID, el criterio que cita, lo que se comprueba y la prueba que lo comprueba. Lo que la prueba no alcanza está dicho al final de cada uno.

Fuente: WCAG 2.2, Recomendación del W3C (https://www.w3.org/TR/WCAG22/), y sus páginas «Understanding» de cada criterio (https://www.w3.org/WAI/WCAG22/Understanding/keyboard.html y https://www.w3.org/WAI/WCAG22/Understanding/error-identification.html), consultadas el 2026-12-09.

## A11Y-ALTA-1 · El alta se completa sólo con teclado

- **Criterio:** WCAG 2.2, 2.1.1 Keyboard (nivel A): «All functionality of the content is operable through a keyboard interface».
- **Qué se comprueba:**
  1. Ningún elemento de la pantalla de alta ni de la barra y el menú tiene un manejador del puntero (`@onclick` y parecidos) si no es un control nativo (`button`, `input`, `select`, `textarea`, `form`) o un enlace con `href`. Un `div` con `@onclick` no recibe el foco ni responde a Enter: el teclado no llega (la falla F54 de WCAG: «using only pointing-device-specific event handlers»).
  2. Ningún control lleva `tabindex` negativo: ni un control nativo, ni un enlace con `href`, ni un elemento con un manejador del puntero. El destino de un foco programático (un aviso al que el código lleva el foco) puede llevar `tabindex="-1"`: no es un control y no sale del recorrido de `Tab` nada que el teclado tenga que usar.
  3. Cada campo del formulario tiene su etiqueta (`label for`), y «Guardar» es el botón de envío del formulario.
  4. Las excepciones se escriben con su equivalente de teclado, y el equivalente tiene su prueba. Hay una: el fondo oscuro que cierra el menú lateral con un clic; con teclado, lo cierra el mismo botón que lo abrió.
- **Pruebas:** `tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs`, las que empiezan con `A11Y_ALTA_1`, y `El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado`. Miran el formulario vacío, después de un rechazo, después del alta y la barra con el menú abierto.
- **Cómo falla:** si al botón «Cargar otro tramo» se le pone `tabindex="-1"`, el clic sigue andando y la prueba del flujo que lo usa sigue en verde; la de accesibilidad falla y nombra el botón, porque el Tab ya no llega a él (`SALIDA.md`, paso 7).
- **Lo que no comprueba** (SIN VERIFICAR): el recorrido real con Tab en un navegador, el orden del foco y que el foco se vea (2.4.7). Las pruebas leen el HTML que dibuja bUnit, sin navegador.

## A11Y-ALTA-2 · Un dato rechazado queda identificado y descrito en texto

- **Criterio:** WCAG 2.2, 3.3.1 Error Identification (nivel A): «If an input error is automatically detected, the item that is in error is identified and the error is described to the user in text».
- **Qué se comprueba,** cuando la API rechaza un dato (un 422 de una regla o un 400 del contrato):
  1. El campo que lo rompió lleva `aria-invalid="true"`, y ningún otro.
  2. El `aria-describedby` del campo nombra el elemento que tiene el texto del error, y ese texto es el de la regla (o el del panel, en el 400). El borde rojo solo no alcanza: el error se describe en texto y queda asociado a su campo.
  3. Arriba del formulario, un aviso con `role="alert"` dice que hay datos marcados.
  4. Al corregir el campo, la marca y el mensaje se van.
- **Pruebas:** las `A11Y_ALTA_2` de `AccesibilidadDelAltaTests.cs` (sin API, con un manejador falso) y de `AccesibilidadContraLaApiTests.cs` (contra la API de verdad: la ruta que no existe, la progresiva fuera del diccionario, el destino igual al origen y la superficie que falta).
- **Cómo falla:** si al campo «Código» se le borra el `aria-describedby`, el mensaje sigue debajo y se ve igual, y las pruebas del flujo de EJ-N4.10 siguen en verde; la de accesibilidad falla, porque el lector de pantalla no lo asocia al campo (`SALIDA.md`, paso 6).
- **Lo que no comprueba** (SIN VERIFICAR): qué anuncia un lector de pantalla real, y en qué orden.

## Lo que no es

Un requisito como «el panel es accesible» no se puede hacer fallar: no dice qué criterio, qué nivel ni qué prueba. Estos dos dicen las tres cosas, y cubren sólo lo que dicen.
~~~

**El cambio en la pantalla.** `src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor` es el de EJ-N4.10 ([U-N4.2](#u-n4-2) y [U-N4.3](#u-n4-3)) con una sola diferencia, en el formulario: cada campo nombra, con `aria-describedby`, su ayuda y el contenedor de su mensaje, y cada mensaje va dentro de un contenedor con `id`. Como `diff` contra EJ-N4.10, sin el comentario que la copia suma arriba del formulario:

```diff
-                <InputText id="codigo" class="form__input" @bind-Value="modelo.Codigo" autocomplete="off" />
-                <p class="form__hint">Por ejemplo, RN99990040.</p>
-                <ValidationMessage For="() => modelo.Codigo" />
+                <InputText id="codigo" class="form__input" @bind-Value="modelo.Codigo" autocomplete="off"
+                           aria-describedby="codigo-ayuda codigo-error" />
+                <p id="codigo-ayuda" class="form__hint">Por ejemplo, RN99990040.</p>
+                <div id="codigo-error"><ValidationMessage For="() => modelo.Codigo" /></div>
 ...
-                <InputSelect id="superficie" class="form__input" @bind-Value="modelo.Superficie">
+                <InputSelect id="superficie" class="form__input" @bind-Value="modelo.Superficie"
+                             aria-describedby="superficie-error">
 ...
-                <ValidationMessage For="() => modelo.Superficie" />
+                <div id="superficie-error"><ValidationMessage For="() => modelo.Superficie" /></div>
 ...
-                <InputNumber id="origen" class="form__input" @bind-Value="modelo.ProgresivaOrigenKm" step="0.001" />
-                <ValidationMessage For="() => modelo.ProgresivaOrigenKm" />
+                <InputNumber id="origen" class="form__input" @bind-Value="modelo.ProgresivaOrigenKm" step="0.001"
+                             aria-describedby="origen-error" />
+                <div id="origen-error"><ValidationMessage For="() => modelo.ProgresivaOrigenKm" /></div>
 ...
-                <InputNumber id="destino" class="form__input" @bind-Value="modelo.ProgresivaDestinoKm" step="0.001" />
-                <ValidationMessage For="() => modelo.ProgresivaDestinoKm" />
+                <InputNumber id="destino" class="form__input" @bind-Value="modelo.ProgresivaDestinoKm" step="0.001"
+                             aria-describedby="destino-error" />
+                <div id="destino-error"><ValidationMessage For="() => modelo.ProgresivaDestinoKm" /></div>
```

Lo que el ejemplo no escribe: `aria-invalid="true"`. Lo pone Blazor en el campo que tiene un mensaje de validación, sin que el ejemplo lo pida; se ve en el paso 6 de `SALIDA.md`, donde la marca sigue aunque se borre el `aria-describedby`. Los contenedores `…-error` no llevan clase: una primera versión les puso `form__error`, y la prueba de la hoja del panel la rechazó porque esa clase no está en la hoja ([U-N4.9](#u-n4-9)).

**Las comprobaciones,** completas (se escriben a mano). Cada requisito es una función que recibe el HTML que dibujó bUnit y devuelve la lista de lo que no cumple: vacía, el requisito pasa; con algo, la prueba falla y dice qué elemento y por qué.

```csharp
// tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/Requisitos.cs
using AngleSharp.Dom;
using TestContext = NUnit.Framework.TestContext;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// Los dos requisitos de accesibilidad del alta (ACCESIBILIDAD.md), escritos como comprobaciones sobre el HTML que
/// dibuja bUnit. Cada una devuelve la lista de lo que no cumple: vacía, el requisito pasa; con algo, la prueba falla
/// y dice qué elemento y por qué.
/// </summary>
internal static class Requisitos
{
    /// <summary>Los elementos que el teclado alcanza y usa sin ayuda de un script (WCAG 2.1.1, técnica H91).</summary>
    private static readonly string[] ControlesNativos = ["button", "input", "select", "textarea", "form"];

    /// <summary>
    /// Los eventos que sólo dispara un puntero (mouse, dedo). Un clic sobre un botón o un enlace también lo dispara el
    /// teclado (Enter o Espacio en un botón; Enter en un enlace); sobre un div, no. Un onkeydown en un contenedor no entra: es justamente lo que hace
    /// andar el teclado (Escape cierra el menú de la barra).
    /// </summary>
    private static bool DelPuntero(string evento) =>
        evento is "blazor:onclick" or "blazor:ondblclick" or "blazor:oncontextmenu"
        || evento.StartsWith("blazor:onmouse", StringComparison.Ordinal)
        || evento.StartsWith("blazor:onpointer", StringComparison.Ordinal)
        || evento.StartsWith("blazor:ontouch", StringComparison.Ordinal);

    /// <summary>
    /// A11Y-ALTA-1 (WCAG 2.1.1, nivel A). Todo elemento con un manejador de puntero de Blazor (bUnit los muestra como
    /// atributos «blazor:onclick» y parecidos) tiene que ser un control nativo o un enlace con href, y ningún control
    /// (nativo, enlace con href o elemento con manejador) lleva tabindex negativo: el destino de un foco programático,
    /// como un aviso al que se lleva el foco, puede llevarlo. Las excepciones van con su equivalente de teclado escrito,
    /// y una prueba aparte lo comprueba.
    /// </summary>
    public static List<string> SoloConTeclado(IEnumerable<IElement> elementos, IReadOnlyDictionary<string, string>? excepciones = null)
    {
        var faltas = new List<string>();
        foreach (var e in elementos)
        {
            var eventos = e.Attributes.Select(a => a.Name).Where(DelPuntero).ToArray();
            var tabindex = e.GetAttribute("tabindex");
            if (eventos.Length == 0 && tabindex is null) continue;

            var etiqueta = e.LocalName;
            var nativo = ControlesNativos.Contains(etiqueta) || (etiqueta == "a" && e.HasAttribute("href"));
            var clase = e.ClassList.FirstOrDefault() ?? "";
            var nombre = $"<{etiqueta}{(e.Id is { Length: > 0 } id ? "#" + id : "")}{(clase == "" ? "" : "." + clase)}>";

            if (eventos.Length > 0 && !nativo)
            {
                if (excepciones is not null && excepciones.TryGetValue("." + clase, out var equivalente))
                    TestContext.Out.WriteLine($"  excepción: {nombre} [{string.Join(", ", eventos)}]; con teclado: {equivalente}");
                else
                    faltas.Add($"{nombre} [{string.Join(", ", eventos)}]: no es un control nativo ni un enlace con href; el teclado no llega");
            }
            if ((nativo || eventos.Length > 0) && tabindex is not null && int.TryParse(tabindex, out var t) && t < 0)
                faltas.Add($"{nombre}: tabindex=\"{tabindex}\" lo saca del orden del teclado");
        }
        return faltas;
    }

    /// <summary>Cada campo del formulario tiene su etiqueta (label for=id): es lo que el lector de pantalla lee al llegar.</summary>
    public static List<string> CamposConEtiqueta(IElement raiz)
    {
        var faltas = new List<string>();
        foreach (var campo in raiz.QuerySelectorAll("input, select, textarea"))
        {
            if (campo.GetAttribute("type") is "hidden") continue;
            if (string.IsNullOrEmpty(campo.Id) || raiz.QuerySelector($"label[for='{campo.Id}']") is null)
                faltas.Add($"<{campo.LocalName}#{campo.Id}>: sin label for");
        }
        return faltas;
    }

    /// <summary>
    /// A11Y-ALTA-2 (WCAG 3.3.1, nivel A). El campo con error queda identificado (aria-invalid="true") y el error se
    /// describe en texto: alguno de los elementos que nombra su aria-describedby tiene el texto del mensaje. Devuelve
    /// lo que falta y, en <paramref name="leido"/>, lo que un lector de pantalla asocia al campo.
    /// </summary>
    public static List<string> ErrorIdentificadoYDescrito(IElement raiz, string id, string mensaje, out string leido)
    {
        var faltas = new List<string>();
        var campo = raiz.QuerySelector($"#{id}");
        leido = "";
        if (campo is null) return [$"#{id}: no está"];

        if (campo.GetAttribute("aria-invalid") != "true")
            faltas.Add($"#{id}: sin aria-invalid=\"true\" (el campo no queda identificado)");

        var referidos = (campo.GetAttribute("aria-describedby") ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => raiz.QuerySelector($"#{r}"))
            .Where(r => r is not null)
            .Select(r => r!.TextContent.Trim())
            .Where(t => t != "")
            .ToArray();
        leido = string.Join(" | ", referidos);
        if (!referidos.Any(t => t.Contains(mensaje, StringComparison.Ordinal)))
            faltas.Add($"#{id}: su aria-describedby no lleva al texto «{mensaje}» (lleva a: «{leido}»)");

        return faltas;
    }

    /// <summary>Ningún campo sin error queda marcado como inválido.</summary>
    public static List<string> SoloLosCamposConError(IElement raiz, params string[] conError) =>
        raiz.QuerySelectorAll("[aria-invalid=true]")
            .Where(c => !conError.Contains(c.Id))
            .Select(c => $"#{c.Id}: aria-invalid sin error")
            .ToList();
}
```

Tres decisiones de este archivo. La comprobación de teclado mira sólo los eventos del puntero: una primera versión marcaba todo manejador fuera de un control nativo y falló con los `onkeydown` de dos contenedores de la barra, que son justamente los que cierran los menús con Escape; era un falso positivo. La lista de excepciones es explícita y cada excepción dice su equivalente de teclado, que tiene su propia prueba. Y `ErrorIdentificadoYDescrito` devuelve en `leido` lo que el campo tiene asociado, para que la salida muestre qué se comprobó y no sólo «pasó».

**Por qué el `tabindex` cuenta sólo en un control.** La primera versión de `SoloConTeclado` marcaba el `tabindex` negativo en cualquier elemento. Era más amplia que el criterio: el destino de un foco programático, como el aviso de error al que se lleva el foco, puede llevar `tabindex="-1"` sin romper 2.1.1 (parte 2). La versión de arriba lo mira sólo en los controles: los nativos, los enlaces con `href` y los elementos con un manejador. En el código es una condición más, `(nativo || eventos.Length > 0)`. La segunda corrida de `SALIDA.md` (pasos 9.2 a 9.4) lo mide: la falla provocada 2 sigue fallando, porque «Cargar otro tramo» es un `button`; el aviso con `role="alert"` y `tabindex="-1"` pasa; y con la condición de antes, ese mismo aviso falla:

```text
$ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter 'FullyQualifiedName~A11Y_ALTA_1' …
  Failed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [501 ms]
  But was:  < "<div.alerta>: tabindex="-1" lo saca del orden del teclado" >
Failed!  - Failed:     1, Passed:     2, Skipped:     0, Total:     3, Duration: 534 ms - Tramos.Panel.Tests.dll (net10.0)
```

En el teclado, el patrón de enlace de las prácticas de ARIA del W3C da «Enter: Executes the link and moves focus to the link target», sin Espacio (`APG-ENLACE`): por eso el comentario de `DelPuntero` distingue el botón del enlace.

**Las pruebas sin API,** completas (se escriben a mano). Usan los ayudantes `Cargar`, `Guardar`, `Esperar` y `Estado` de `tests/EJ-N4.14.Tramos.Panel.Tests/Alta/Pantalla.cs` y el `ManejadorFalso` de la misma carpeta, que vienen de EJ-N4.10 sin cambios ([U-N4.2](#u-n4-2)); cómo se escribe una prueba de bUnit es de [T-N5.5.2](../02-Pruebas/Pruebas.md#t-n5-5-2).

```csharp
// tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadDelAltaTests.cs
using System.Net;
using AngleSharp.Dom;
using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Layout;
using Tramos.Panel.Components.Pages;
using Tramos.Panel.Tests.Alta;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// Los requisitos A11Y-ALTA-1 (WCAG 2.1.1, teclado) y A11Y-ALTA-2 (WCAG 3.3.1, identificación del error) de
/// ACCESIBILIDAD.md, sin API: la pantalla habla con el manejador falso, como en FlujoDelAltaTests. Cada prueba
/// imprime lo que miró, para que la salida muestre qué se comprobó y no sólo «pasó».
/// </summary>
public class AccesibilidadDelAltaTests
{
    private BunitContext ctx = null!;

    private static readonly TramoResponse TramoNuevo =
        new(Guid.Parse("6f1c2b8e-0000-4000-8000-000000000040"), "RN99990040", "Pavimentada", 20m, 31.5m);

    /// <summary>
    /// La única acción del panel que no está en un control nativo: el fondo oscuro que cierra el menú lateral con un
    /// clic. Con teclado, lo cierra el mismo botón que lo abrió (lo comprueba
    /// El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado).
    /// </summary>
    private static readonly Dictionary<string, string> Excepciones = new()
    {
        [".sidebar__backdrop"] = "el botón «Cerrar menú» (.topbar__menu) hace lo mismo",
    };

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.JSInterop.Setup<string>("tema.actual").SetResult("claro");
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<AltaDeTramo> Dibujar(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
    {
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient(new ManejadorFalso(responder)) { BaseAddress = ManejadorFalso.Base }));
        return ctx.Render<AltaDeTramo>();
    }

    private static void Mirar(string momento, IEnumerable<IElement> elementos)
    {
        var conManejador = elementos
            .Where(e => e.Attributes.Any(a => a.Name.StartsWith("blazor:on", StringComparison.Ordinal)))
            .Select(e => $"<{e.LocalName}{(e.Id is { Length: > 0 } id ? "#" + id : "")}> "
                + string.Join(",", e.Attributes.Where(a => a.Name.StartsWith("blazor:on")).Select(a => a.Name["blazor:".Length..])))
            .ToArray();
        TestContext.Out.WriteLine($"{momento}: {conManejador.Length} elementos con manejador");
        foreach (var c in conManejador) TestContext.Out.WriteLine($"  {c}");
        Assert.That(conManejador, Is.Not.Empty, "la comprobación tiene que ver los manejadores: si no ve ninguno, no prueba nada");
    }

    // ---------- A11Y-ALTA-1 · WCAG 2.1.1 Teclado ----------

    [Test]
    public void A11Y_ALTA_1_el_formulario_vacio_se_usa_solo_con_teclado()
    {
        var cut = Dibujar(ManejadorFalso.Estado(HttpStatusCode.OK));
        Mirar("formulario vacío", cut.FindAll("*"));

        Assert.That(Requisitos.SoloConTeclado(cut.FindAll("*")), Is.Empty);
        Assert.That(Requisitos.CamposConEtiqueta(cut.Find("form")), Is.Empty);
        Assert.That(cut.Find("form").QuerySelector("button[type=submit]"), Is.Not.Null,
            "Guardar es el botón de envío del formulario: se activa con el teclado como cualquier botón");
    }

    [Test]
    public void A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien()
    {
        var conError = Dibujar(ManejadorFalso.Problema(422, "La ruta RN1234 no existe.", new() { ["Codigo"] = ["La ruta RN1234 no existe."] }));
        Cargar(conError, "RN12340010", "Pavimentada", "0", "5");
        Guardar(conError);
        Esperar(conError);
        Mirar("después del 422", conError.FindAll("*"));
        Assert.That(Requisitos.SoloConTeclado(conError.FindAll("*")), Is.Empty);

        ctx.Dispose();
        Preparar();
        var exito = Dibujar(ManejadorFalso.Creado(TramoNuevo));
        Cargar(exito, "RN99990040", "Pavimentada", "20", "31.5");
        Guardar(exito);
        Esperar(exito);
        Mirar("después del 201", exito.FindAll("*"));
        Assert.That(Requisitos.SoloConTeclado(exito.FindAll("*")), Is.Empty);
    }

    [Test]
    public void A11Y_ALTA_1_la_barra_y_el_menu_lateral_se_usan_con_teclado()
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/tramos/nuevo");
        var nav = ctx.Render<Navegacion>();
        nav.Find(".topbar__menu").Click();   // con el cajón abierto aparece el fondo
        Mirar("barra y menú, con el cajón abierto", nav.FindAll("*"));

        Assert.That(Requisitos.SoloConTeclado(nav.FindAll("*"), Excepciones), Is.Empty);
    }

    [Test]
    public void El_fondo_que_cierra_el_menu_tiene_su_equivalente_de_teclado()
    {
        ctx.Services.GetRequiredService<NavigationManager>().NavigateTo("/tramos/nuevo");
        var nav = ctx.Render<Navegacion>();

        nav.Find(".topbar__menu").Click();
        Assert.That(nav.Find("#menu-lateral").ClassList, Does.Contain("is-open"));
        Assert.That(nav.Find(".topbar__menu").GetAttribute("aria-label"), Is.EqualTo("Cerrar menú"));

        nav.Find(".topbar__menu").Click();   // el mismo botón, que el teclado alcanza
        Assert.That(nav.Find("#menu-lateral").ClassList, Does.Not.Contain("is-open"));
        Assert.That(nav.FindAll(".sidebar__backdrop"), Is.Empty);
        TestContext.Out.WriteLine("el botón del menú abre y cierra el cajón: el fondo no es la única forma de cerrarlo");
    }

    // ---------- A11Y-ALTA-2 · WCAG 3.3.1 Identificación del error ----------

    [TestCase("Codigo", "codigo", "La ruta RN1234 no existe.")]
    [TestCase("Codigo", "codigo", "Ya existe un tramo con el código RN99990040.")]
    [TestCase("ProgresivaOrigenKm", "origen", "La progresiva de origen no puede pasar de 999999.999 km.")]
    [TestCase("ProgresivaDestinoKm", "destino", "La progresiva de destino tiene que ser mayor que la de origen.")]
    public void A11Y_ALTA_2_un_422_identifica_el_campo_y_describe_el_error_en_texto(string campo, string id, string regla)
    {
        var cut = Dibujar(ManejadorFalso.Problema(422, regla, new() { [campo] = [regla] }));
        Assert.That(cut.FindAll("[aria-invalid=true]"), Is.Empty, "antes de guardar, ningún campo marcado");

        Cargar(cut, "RN12340010", "Pavimentada", "20", "31.5");
        Guardar(cut);
        Esperar(cut);

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, id, regla, out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, id));
        TestContext.Out.WriteLine($"422 en {campo}: #{id} aria-invalid=\"{cut.Find($"#{id}").GetAttribute("aria-invalid")}\", "
            + $"aria-describedby=\"{cut.Find($"#{id}").GetAttribute("aria-describedby")}\" -> «{leido}»");
        TestContext.Out.WriteLine($"  aviso (role=alert): {cut.Find("[role=alert]").TextContent.Trim()}");

        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }

    [Test]
    public void A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel()
    {
        var cut = Dibujar(ManejadorFalso.Problema(400, null, new() { ["Superficie"] = ["The Superficie field is required."] }));
        Cargar(cut, "RN99990040", "", "20", "31.5");
        Guardar(cut);
        Esperar(cut);

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, "superficie", TextosDelAlta.FaltaElDato("Superficie"), out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, "superficie"));
        TestContext.Out.WriteLine($"400 en Superficie: #superficie aria-invalid=\"{cut.Find("#superficie").GetAttribute("aria-invalid")}\" -> «{leido}»");
        TestContext.Out.WriteLine($"  aviso (role=alert): {cut.Find("[role=alert]").TextContent.Trim()}");

        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }

    [Test]
    public void A11Y_ALTA_2_al_corregir_el_campo_deja_de_estar_marcado()
    {
        var regla = "La ruta RN1234 no existe.";
        var cut = Dibujar(ManejadorFalso.Problema(422, regla, new() { ["Codigo"] = [regla] }));
        Cargar(cut, "RN12340010", "Pavimentada", "0", "5");
        Guardar(cut);
        Esperar(cut);
        Assert.That(cut.Find("#codigo").GetAttribute("aria-invalid"), Is.EqualTo("true"));

        cut.Find("#codigo").Change("RN99990010");
        TestContext.Out.WriteLine($"después de corregir: aria-invalid=\"{cut.Find("#codigo").GetAttribute("aria-invalid")}\", "
            + $"#codigo-error «{cut.Find("#codigo-error").TextContent.Trim()}»");
        Assert.That(cut.Find("#codigo").GetAttribute("aria-invalid"), Is.Not.EqualTo("true"));
        Assert.That(cut.Find("#codigo-error").TextContent.Trim(), Is.Empty, "el mensaje ya no describe lo que hay");
    }
}
```

La función `Mirar` está para que la prueba no pase en el vacío: si la comprobación no viera ningún manejador (por ejemplo, porque bUnit cambió cómo los muestra), no estaría probando nada, y la prueba lo dice en vez de quedar verde.

La prueba del 400 sin API mira lo mismo que las del 422: la lista de la superficie marcada y descrita, ningún otro campo marcado y el aviso con `role="alert"`. Pasa (segunda corrida de `SALIDA.md`, paso 9.1):

```text
400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
  Passed A11Y_ALTA_2_un_400_por_la_superficie_identifica_la_lista_con_el_texto_del_panel [14 ms]
```

**La prueba contra la API,** completa (se escribe a mano). Hace lo mismo que el segundo bloque de arriba, pero con los rechazos de la API de verdad, que corre aparte. Lee la dirección de la API de la variable `Api__TramosPruebas`, como `AltaContraLaApiTests` de EJ-N4.10; sin la variable, queda ignorada. Sólo manda pedidos que la API rechaza, así que no escribe nada en la base y se puede repetir.

```csharp
// tests/EJ-N4.14.Tramos.Panel.Tests/Accesibilidad/AccesibilidadContraLaApiTests.cs
using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Alta;
using Tramos.Panel.Components.Pages;
using Tramos.Panel.Tests.Alta;
using static Tramos.Panel.Tests.Alta.Pantalla;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// A11Y-ALTA-2 (WCAG 3.3.1) con los rechazos de la API de verdad, que corre aparte (variable Api__TramosPruebas,
/// como AltaContraLaApiTests). Sólo pedidos que la API rechaza y no escriben nada: se pueden repetir en cualquier orden.
/// Sin la variable, quedan ignoradas.
/// </summary>
[Category("Base")]
[NonParallelizable]
public class AccesibilidadContraLaApiTests
{
    private Uri api = null!;
    private BunitContext ctx = null!;

    [OneTimeSetUp]
    public void BuscarLaApi()
    {
        var variable = Environment.GetEnvironmentVariable(AltaContraLaApiTests.Variable) ?? "";
        if (variable == "")
            Assert.Ignore($"Sin API: falta la variable {AltaContraLaApiTests.Variable}.");
        api = new Uri(variable);
    }

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        ctx.Services.AddSingleton(new ClienteDeTramos(new HttpClient { BaseAddress = api }));
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    [TestCase("RN12340010", "Pavimentada", "0", "5", "codigo", "La ruta RN1234 no existe.")]
    [TestCase("RN99990050", "NoPavimentada", "1000000", "1000001", "origen", "La progresiva de origen no puede pasar de 999999.999 km.")]
    [TestCase("RN99990050", "NoPavimentada", "31.5", "31.5", "destino", "La progresiva de destino tiene que ser mayor que la de origen.")]
    [TestCase("RN99990050", "", "31.5", "40", "superficie", "Elegí la superficie: pavimentada o no pavimentada.")]
    public void A11Y_ALTA_2_el_rechazo_de_la_API_identifica_el_campo_y_lo_describe_en_texto(
        string codigo, string superficie, string origen, string destino, string id, string mensaje)
    {
        var cut = ctx.Render<AltaDeTramo>();
        Cargar(cut, codigo, superficie, origen, destino);
        Guardar(cut);
        Esperar(cut);
        Assert.That(Estado(cut), Is.EqualTo("ErrorDeEntrada"));

        var raiz = cut.Find("div.alta");
        var faltas = Requisitos.ErrorIdentificadoYDescrito(raiz, id, mensaje, out var leido);
        faltas.AddRange(Requisitos.SoloLosCamposConError(raiz, id));
        TestContext.Out.WriteLine($"alta de «{codigo}», «{superficie}», de «{origen}» a «{destino}»: #{id} "
            + $"aria-invalid=\"{cut.Find($"#{id}").GetAttribute("aria-invalid")}\" -> «{leido}»");
        Assert.That(faltas, Is.Empty);
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.EqualTo(TextosDelAlta.ResumenDeEntrada));
    }
}
```

**Cómo se corre.** Desde la carpeta del ejemplo, sin base ni API, compilar y correr las pruebas de accesibilidad con la salida detallada (paso 3 de `SALIDA.md`):

```bash
dotnet build EJ-N4.14-Usabilidad-Alta.slnx
dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build \
  --filter "FullyQualifiedName~Accesibilidad&Category!=Base" --logger "console;verbosity=detailed"
```

La compilación da «0 Warning(s)» y «0 Error(s)», y las pruebas, «Total tests: 10» y «Passed: 10» (`SALIDA.md`, pasos 1 y 3). Lo que imprimen las de A11Y-ALTA-2, tal cual (tramo de la salida del paso 3):

```text
400 en Superficie: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en Codigo: #codigo aria-invalid="true", aria-describedby="codigo-ayuda codigo-error" -> «Por ejemplo, RN99990040. | Ya existe un tramo con el código RN99990040.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaOrigenKm: #origen aria-invalid="true", aria-describedby="origen-error" -> «La progresiva de origen no puede pasar de 999999.999 km.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
422 en ProgresivaDestinoKm: #destino aria-invalid="true", aria-describedby="destino-error" -> «La progresiva de destino tiene que ser mayor que la de origen.»
  aviso (role=alert): No se guardó el tramo: revisá los datos marcados y volvé a guardar.
```

El código lee dos cosas: su ayuda y su error («Por ejemplo, RN99990040. | La ruta RN1234 no existe.»), porque su `aria-describedby` nombra dos elementos. Y lo que imprime A11Y-ALTA-1 para la barra con el cajón abierto muestra la única excepción y su equivalente:

```text
barra y menú, con el cajón abierto: 9 elementos con manejador
  <button> onclick
  <div> onkeydown
  <button> onclick,onfocus,onfocusout
  <div> onkeydown
  <button> onclick
  <button#tema> onclick
  <button> onclick
  <button> onclick
  <div> onclick
  excepción: <div.sidebar__backdrop> [blazor:onclick]; con teclado: el botón «Cerrar menú» (.topbar__menu) hace lo mismo
```

Los dos `div` con `onkeydown` son los que cierran los menús con Escape: no son del puntero y la comprobación no los marca. El último `div`, con `onclick`, es el fondo del cajón.

Con la base, la semilla y la API corriendo como en [T-N4.7.2](#t-n4-7-2) (parte 4), las cuatro de la API (paso 5 de `SALIDA.md`):

```bash
Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build \
  --filter "FullyQualifiedName~AccesibilidadContraLaApi" --logger "console;verbosity=detailed"
```

```text
alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «Por ejemplo, RN99990040. | La ruta RN1234 no existe.»
alta de «RN99990050», «NoPavimentada», de «1000000» a «1000001»: #origen aria-invalid="true" -> «La progresiva de origen no puede pasar de 999999.999 km.»
alta de «RN99990050», «NoPavimentada», de «31.5» a «31.5»: #destino aria-invalid="true" -> «La progresiva de destino tiene que ser mayor que la de origen.»
alta de «RN99990050», «», de «31.5» a «40»: #superficie aria-invalid="true" -> «Elegí la superficie: pavimentada o no pavimentada.»
```

con «Total tests: 4» y «Passed: 4». El mismo paso pide la pantalla al panel corriendo (`curl -s http://127.0.0.1:5081/tramos/nuevo`), y el HTML que manda el servidor ya trae la asociación, por ejemplo `<input id="codigo" autocomplete="off" aria-describedby="codigo-ayuda codigo-error" name="modelo.Codigo" class="form__input valid" />` (`SALIDA.md`, paso 5).

**Falla provocada 1 (A11Y-ALTA-2): el código pierde su `aria-describedby`.** Se borra el atributo del campo «Código» y se corren las pruebas de accesibilidad y las del flujo (paso 6 de `SALIDA.md`):

```bash
cp src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor /tmp/AltaDeTramo.razor
sed -i 's/aria-describedby="codigo-ayuda codigo-error" //' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj
Api__TramosPruebas=http://127.0.0.1:5071/ dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build \
  --filter "FullyQualifiedName~Accesibilidad" --logger "console;verbosity=normal"
dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~FlujoDelAlta"
cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
```

Lo que sale (tramos de la salida del paso 6):

```text
alta de «RN12340010», «Pavimentada», de «0» a «5»: #codigo aria-invalid="true" -> «»
...
 422 en Codigo: #codigo aria-invalid="true", aria-describedby="" -> «»
...
Total tests: 14
     Passed: 11
     Failed: 3
...
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 546 ms - Tramos.Panel.Tests.dll (net10.0)
```

Fallan 3 de 14: los dos 422 del código sin API y la ruta que no existe contra la API. El campo sigue marcado (`aria-invalid="true"`, que pone Blazor), pero lo que tiene asociado queda vacío. Y las 15 pruebas del flujo, `FlujoDelAltaTests`, siguen en verde: el mensaje sigue debajo del código y el borde sigue rojo. Lo que enseña: una pantalla que se ve igual puede dejar de cumplir el requisito, y sólo la prueba del requisito se entera.

**Falla provocada 2 (A11Y-ALTA-1): «Cargar otro tramo» fuera del recorrido de `Tab`.** Con la pantalla restaurada, se le pone `tabindex="-1"` al botón que aparece después del alta (paso 7 de `SALIDA.md`):

```bash
sed -i 's/<button type="button" class="btn btn--primario" @onclick="CargarOtro">/<button type="button" class="btn btn--primario" tabindex="-1" @onclick="CargarOtro">/' src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
dotnet build tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj
dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build \
  --filter "FullyQualifiedName~A11Y_ALTA_1" --logger "console;verbosity=normal"
dotnet test tests/EJ-N4.14.Tramos.Panel.Tests/EJ-N4.14.Tramos.Panel.Tests.csproj --no-build --filter "FullyQualifiedName~Cargar_otro"
cp /tmp/AltaDeTramo.razor src/EJ-N4.14.Tramos.Panel/Components/Pages/AltaDeTramo.razor
```

```text
  Failed A11Y_ALTA_1_con_un_error_y_despues_del_exito_tambien [385 ms]
  Error Message:
     Assert.That(Requisitos.SoloConTeclado(exito.FindAll("*")), Is.Empty)
  Expected: <empty>
  But was:  < "<button.btn>: tabindex="-1" lo saca del orden del teclado" >
...
Total tests: 3
     Passed: 2
     Failed: 1
...
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 356 ms - Tramos.Panel.Tests.dll (net10.0)
```

Falla 1 de 3, y el mensaje nombra el botón y el motivo. La prueba del flujo que hace clic en «Cargar otro tramo» sigue en verde: el clic de bUnit no pasa por el teclado, así que no se entera de que `Tab` ya no llega al botón.

Al final, con la base sembrada otra vez y la API corriendo, la solución entera da 194 en verde (`SALIDA.md`, paso 8): 10 de aplicación, 45 de dominio, 72 del panel, 34 de infraestructura y 33 de la API.

**Lo que este ejemplo no alcanza** (SIN VERIFICAR, en `SALIDA.md`): el recorrido real con `Tab` en un navegador, el orden del foco, que el foco se vea, y lo que anuncia un lector de pantalla al llegar al campo y cuando aparece el aviso. El aviso con `role="alert"` aparece recién con el error, dentro de un `@if`; si un lector de pantalla lo anuncia igual quedó sin comprobar, como dice el antipatrón de [T-N4.2.3](#t-n4-2-3). Esas comprobaciones piden un navegador; una prueba con Playwright podría cubrir el recorrido con `Tab` ([T-N5.5.1](../02-Pruebas/Pruebas.md#t-n5-5-1)).

#### 5. Preguntas guía

- «¿Los criterios de accesibilidad citan un criterio de éxito concreto de `WCAG 2.2` y un nivel?» (`DOC-UX`). ¿Los de `ACCESIBILIDAD.md`?
  *Pista:* [T-N4.7.4](#t-n4-7-4): el primer bloque de la parte 2 y el campo «Criterio» de cada requisito.
- ¿Se completa el alta del tramo sólo con teclado? ¿Qué parte de esa pregunta responde la prueba y qué parte queda para un navegador?
  *Pista:* [T-N4.7.4](#t-n4-7-4): el segundo bloque de la parte 2 y «Lo que no comprueba» de A11Y-ALTA-1.
- En la falla provocada 1, ¿por qué las 15 pruebas del flujo siguen en verde?
  *Pista:* [T-N4.7.4](#t-n4-7-4): el párrafo después de la salida de la falla 1.
- ¿Por qué `aria-invalid` solo no cumple 3.3.1, y qué hace que el ejemplo lo cumpla?
  *Pista:* [T-N4.7.4](#t-n4-7-4): el tercer bloque de la parte 2, «Qué no es».
- El diálogo de confirmación de [T-N4.4.2](#t-n4-4-2) no se cierra con Escape ni lleva el foco al abrirse. ¿Cómo escribirías su requisito de teclado, con ID, criterio y prueba?
  *Pista:* [T-N4.7.4](#t-n4-7-4): la plantilla de la parte 7 y A11Y-ALTA-1 como modelo.
- ¿Por qué la comprobación de teclado no marca los `onkeydown` de la barra?
  *Pista:* [T-N4.7.4](#t-n4-7-4): las tres decisiones de `Requisitos.cs`, en la parte 4.
- ¿Cuándo no aplica? Cuando no hay interfaz que una persona opere (una API sin pantalla), o cuando el requisito no se puede comprobar con ninguna prueba ni recorrido: ahí no se escribe como requisito sino como deuda, con lo que faltaría para verificarlo.
  *Pista:* [T-N4.7.4](#t-n4-7-4): la parte 2, «Qué no es» del primer bloque.

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El panel será accesible» | «A11Y-ALTA-1 · El alta se completa sólo con teclado · WCAG 2.2, 2.1.1, nivel A», con lo que se comprueba y su prueba |
| El error marcado sólo con el borde rojo | El texto de la regla debajo del campo, asociado con `aria-describedby`, y el campo con `aria-invalid="true"` |
| Un `div` con `@onclick` como botón | Un `button` (o un enlace con `href`), que el teclado alcanza |
| Una prueba que pasa sin mirar nada | Una prueba que imprime lo que miró y falla si no vio ningún manejador |
| La prueba nunca vio fallar su requisito | Una falla provocada, con la salida que la muestra |
| «Cumple WCAG» | «Cumple 2.1.1 y 3.3.1 en esta pantalla; el foco visible y el lector de pantalla, sin verificar» |

**Antipatrones.** La accesibilidad declarativa (`DOC-UX`). Una excepción sin equivalente de teclado. Un `tabindex` positivo, o uno negativo en un control, para «arreglar» el orden. Mostrar el error sólo con color. Afirmar lo que anuncia un lector de pantalla sin haberlo usado. Confiar en que las pruebas del flujo cubren la accesibilidad: en las dos fallas siguieron en verde.

**Puntos clave.**
- Un requisito de accesibilidad verificable tiene ID, criterio de WCAG con número y nivel, lo que se comprueba y una prueba que falla.
- 2.1.1: toda acción con teclado; un control nativo, no un `div` con `@onclick`, y ningún control fuera del recorrido de `Tab` (el destino de un foco programático puede llevar `tabindex="-1"`).
- 3.3.1: el campo identificado y el error descrito en texto; `aria-invalid` solo no alcanza.
- Una pantalla que se ve igual puede romper un requisito: la falla provocada lo muestra.
- Lo que pide un navegador o un lector de pantalla se dice, y no se afirma sin probarlo.

#### 7. Anexo

Plantilla comentada de un requisito de accesibilidad (`ACCESIBILIDAD.md` de EJ-N4.14 es el modelo):

| Campo | Pregunta que lo completa |
| --- | --- |
| ID y título | ¿Qué identificador lleva (`A11Y-<PANTALLA>-<n>`), y qué dice en una frase que se pueda comprobar? |
| Criterio | ¿Qué criterio de éxito de WCAG 2.2, con número, nombre, nivel y su texto citado? |
| Qué se comprueba | ¿Qué condiciones concretas de esta pantalla, en una lista numerada, cumplen el criterio? |
| Excepciones | ¿Qué elemento no cumple la condición, y cuál es su equivalente, con su prueba? |
| Pruebas | ¿Qué archivo y qué pruebas lo comprueban, y en qué estados de la pantalla miran? |
| Cómo falla | ¿Qué cambio de una línea lo rompe, sin cambiar lo que se ve, y qué paso de `SALIDA.md` lo muestra? |
| Lo que no comprueba | ¿Qué parte del criterio pide un navegador o una persona, y queda SIN VERIFICAR? |

**Lista de verificación.**
- [ ] Cada requisito tiene ID, criterio con número y nivel, y la fuente con su fecha.
- [ ] Lo que se comprueba es una lista de condiciones de esta pantalla, no una paráfrasis del criterio.
- [ ] Cada excepción tiene su equivalente y su prueba.
- [ ] Cada requisito tiene una falla provocada, y la salida la muestra.
- [ ] La prueba imprime lo que miró.
- [ ] Lo que no se comprobó está dicho como SIN VERIFICAR.

**Fuentes.**
- `DOC-UX` (ver [T-N4.7.1](#t-n4-7-1)): L314, L321, L322, L323, L327, L383, L409.
- W3C, *Web Content Accessibility Guidelines (WCAG) 2.2* (`WCAG22`), W3C Recommendation del 12/12/2024, https://www.w3.org/TR/WCAG22/ (consultada el 2026-12-09): «Conformance»; criterios 2.1.1 y 3.3.1.
- W3C WAI, *Understanding SC 2.1.1: Keyboard* (`WCAG22-TECLADO`), https://www.w3.org/WAI/WCAG22/Understanding/keyboard.html (consultada el 2026-12-09): técnica H91, falla F54.
- W3C WAI, *Understanding SC 3.3.1: Error Identification* (`WCAG22-ERROR`), https://www.w3.org/WAI/WCAG22/Understanding/error-identification.html (consultada el 2026-12-09): «Intent», técnica G85.
- MDN Web Docs, *tabindex* (`MDN-TABINDEX`), https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Global_attributes/tabindex (modificada el 17/4/2026; consultada el 2026-12-09): la nota sobre `tabindex="-1"`.
- W3C WAI, *ARIA Authoring Practices Guide: Link Pattern* (`APG-ENLACE`), https://www.w3.org/WAI/ARIA/apg/patterns/link/ (consultada el 2026-12-09): «Keyboard Interaction».
- `Ejemplos/01-Clean/EJ-N4.14-Usabilidad-Alta/ACCESIBILIDAD.md` y `SALIDA.md` (pasos 1, 3, 5, 6, 7 y 8) del repositorio de guías (corrida del 2026-12-09, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`).

<a id="u-n4-8"></a>
## U-N4.8 Captura sin conexión (C2)

Marca PPS: opcional (la carga desde el celular es la etapa 5 del Plan de Trabajo de la PPS, «última, por decisión del organismo») 

**Qué es.** El panel del caso no sirve sin señal, y la razón está en cómo corre. Con Interactive Server, el modo de render del panel ([T-N4.1.1](#t-n4-1-1)), el C# de cada página corre en el servidor y el navegador sólo muestra lo que el servidor le manda por una conexión abierta, el circuito. Microsoft lo dice entre las limitaciones de ese modelo: «There's no offline support. If the client connection fails, interactivity fails» (Microsoft Learn, *ASP.NET Core Blazor hosting models*, `MS-HOST`). En la tabla de esa página que compara los tres modelos, la fila «Run apps offline once downloaded» marca *Not supported* para Blazor Server y *Supported* para Blazor WebAssembly y Blazor Hybrid, y la página concluye: «If an app must run offline, standalone Blazor WebAssembly and Blazor Hybrid are the best choices» (`MS-HOST`). El Plan de Trabajo de la PPS saca la misma consecuencia: el panel «no funciona sin conexión → la carga desde el celular (Etapa 5) necesitará otro cliente» . Ese otro cliente, la app que registra un hallazgo en el camino con un toque y sin señal, se enseña en la guía 7, [U-N13.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-1) a [U-N13.8](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-8). Esta unidad deja dos de sus temas como remisiones a esa guía y enseña uno solo, como contraste con el panel: cómo organiza una pantalla una app nativa con .NET MAUI y el patrón MVVM ([T-N4.8.2](#t-n4-8-2)).

E5 y C2 son ids del [marco de referencia](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios): E5 es el escenario «Relevamiento sin señal: un toque crea el hallazgo», fuera del compromiso de la PPS; C2 es el contexto del cliente, el panel web o la captura en el teléfono ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)).

**Para quién.** El practicante que va a pasar a la extensión móvil de la PPS (la ruta de lectura RL-6 del marco, que sigue con la guía 7) y el que quiere saber, antes de prometer una carga «desde el celular», por qué el panel no la resuelve. La persona que usaría la app es la de la cuadrilla, que en el caso sólo aparece en E5.

**Qué deja.** Explicar, con la tabla de modelos de hospedaje de Microsoft, por qué el panel no corre sin conexión y qué modelos sí (WebAssembly autónomo y Hybrid); y señalar, en una pantalla MAUI existente, dónde vive su estado, qué línea lo une con la vista y por dónde llega un toque a una acción. Se comprueba con la pregunta identificadora de [T-N4.8.2](#t-n4-8-2) y con sus preguntas guía: la unidad es de identificación y no ejercita ningún punto de la definición de terminado del Plan de Trabajo.

**Qué hay que saber antes.**
- [U-N4.1](#u-n4-1) (guía 1, «Página Interactive Server»): Interactive Server, el circuito y el componente Razor, que aquí es el término de comparación.
- [U-N4.2](#u-n4-2) (guía 1, «Flujo e inventario de estados»): el inventario de estados de una pantalla (vacío, cargando, con datos…) y la enumeración con un valor por estado ([T-N4.2.2](#t-n4-2-2)). El ejemplo de esta unidad hace lo mismo con su lista.
- El contenedor de servicios y el registro con su vida ([U-N1.10](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#u-n1-10) y [T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)): la app del ejemplo arma sus pantallas con él.
- Leer XML: se da por sabido; ninguna unidad del temario lo enseña. Lo que hace falta de XAML se dice en la parte 2 de [T-N4.8.2](#t-n4-8-2).

**Temas.** [T-N4.8.1 Blazor Hybrid](#t-n4-8-1) · [T-N4.8.2 MVVM en MAUI](#t-n4-8-2) · [T-N4.8.3 Captura de un toque](#t-n4-8-3)

<a id="t-n4-8-1"></a>
### T-N4.8.1 Blazor Hybrid

Marca PPS: opcional (heredada) · Escenarios: E5 · C2 · Ejemplos: EJ-N4.16 (E\*, descrito en la parte 4 de [T-N4.8.2](#t-n4-8-2))

Este tema es de la guía 7: lo trata [T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1), «Tres modelos de hospedaje», donde Blazor Hybrid entra como contraste del modelo que usa la app de captura, Blazor WebAssembly servido dentro de un `HybridWebView`. Allí se responde la pregunta «¿cómo corren componentes Razor en el teléfono, sin servidor ni navegador?», y por qué la app de la guía 7 no es Blazor Hybrid.

<a id="t-n4-8-2"></a>
### T-N4.8.2 MVVM en MAUI

Marca PPS: opcional (heredada) · Escenarios: E5 · C2 · Ejemplos: EJ-N4.15 (E\*), EJ-N4.16 (E\*, contraste)

#### 1. Resumen ejecutivo

**Qué se aprende.** A leer una pantalla de una app .NET MAUI armada con el patrón MVVM: encontrar la clase donde vive su estado, la línea que la une con la vista y el camino por el que un toque llega a una acción; y a distinguirla de un componente Razor, que es como está hecho el panel.

**Qué se necesita.** C# básico, el componente Razor de [T-N4.1.2](#t-n4-1-2) y los estados de pantalla de [T-N4.2.2](#t-n4-2-2). No hace falta compilar nada: el tema se aprende leyendo dos ejemplos existentes.

El panel no es el único modo de escribir pantallas en .NET. Una app instalada en el teléfono con .NET MAUI (*Multi-platform App UI*, el marco de Microsoft para apps nativas de teléfono y escritorio) dibuja sus pantallas con controles del sistema y las describe en XAML. Si la pantalla mezcla lo que se ve con lo que recuerda (el texto buscado, la lista filtrada, si está cargando), cada cambio obliga a tocar las dos cosas juntas. MVVM las separa en dos clases: la vista sólo muestra, y otra clase, el ViewModel, guarda el estado y las acciones. La guía 7 deja MVVM fuera de la app de captura y lo nombra sólo como contraste ([T-N13.2.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-2-3)); por eso aquí se lee, no se construye. Sirve al practicante que se encuentre una app MAUI hecha así, y al que tenga que explicar por qué la pantalla de captura de la guía 7 no se parece a ella.

#### 2. Definición

XAML es un lenguaje de marcas basado en XML con que MAUI describe una pantalla: cada etiqueta es un control (una lista, un botón, un campo) y sus atributos, las propiedades del control. El archivo `.xaml.cs` que lo acompaña, el *code-behind*, es la clase C# de esa misma pantalla.

**¿Dónde vive el estado de una pantalla MAUI para que la vista XAML sólo lo muestre?**

**Respuesta: en el ViewModel, una clase C# aparte que la página toma como su contexto de enlace, el `BindingContext`.**

Resuelve que la vista y lo que la pantalla recuerda cambien por separado. Microsoft describe el patrón como una separación en tres capas: «the XAML user interface, called the view, the underlying data, called the model, and an intermediary between the view and the model, called the viewmodel», y agrega: «The `BindingContext` for the view is usually an instance of the viewmodel» (Microsoft Learn, *Data binding and MVVM*, `MS-MVVM`). La dirección del conocimiento es una sola: «a model is ignorant of the viewmodel, and a viewmodel is ignorant of the view» (`MS-MVVM`). En EJ-N4.15 la página recibe su ViewModel en el constructor y lo pone como contexto: `BindingContext = _vm = vm;` (`LocalidadesPage.xaml.cs`, L12). **Qué no es:**
- **Un componente Razor.** En el panel, la vista y el estado están en el mismo archivo: el marcado arriba y los campos en el bloque `@code` de abajo ([T-N4.1.2](#t-n4-1-2)). En EJ-N4.16, la misma pantalla de localidades escrita en Razor guarda su estado en campos como `_localidades`, `_modelo` y `_cargando`, dentro de su `@code` (`Localidades.razor`, L108-L114). No hay una segunda clase ni un contexto de enlace.
- **El code-behind.** Es parte de la vista. En EJ-N4.15 sólo hace dos cosas: asigna el contexto y, cuando la página aparece, le pide al ViewModel que cargue (`LocalidadesPage.xaml.cs`, L9-L20). Ningún dato de la pantalla se guarda ahí.

**¿Cómo se entera la vista de que un dato del ViewModel cambió, si el ViewModel no conoce a la vista?**

**Respuesta: por la notificación de cambio: el ViewModel avisa con el evento `PropertyChanged`, y el enlace de datos que declaró el XAML lo escucha y actualiza el control.**

Resuelve que el ViewModel pueda cambiar un valor sin llamar a la vista. «Viewmodels typically implement the `INotifyPropertyChanged` interface, which provides the ability for a class to raise the `PropertyChanged` event whenever one of its properties changes. The data binding mechanism in .NET MAUI attaches a handler to this `PropertyChanged` event» (`MS-MVVM`). El enlace se escribe en el XAML con `{Binding …}`: en EJ-N4.15, el buscador enlaza `Text="{Binding SearchText}"` (`LocalidadesPage.xaml`, L14) y la lista, `ItemsSource="{Binding Visible}"` (L32). La lista se entera de otro modo. `Visible` es una propiedad de sólo lectura que nunca cambia de valor: es siempre la misma `ObservableCollection<T>` (`LocalidadesViewModel.cs`, L20), «a dynamic data collection that provides notifications when items get added or removed, or when the whole list is refreshed» (Microsoft Learn, *ObservableCollection<T> Class*, `MS-OC`). Esa notificación es otro evento, `CollectionChanged`. Para refiltrar, el ViewModel vacía la colección y la vuelve a llenar (L90-L91), y la lista recibe cada cambio por ese evento, no por `PropertyChanged`. El ejemplo no escribe el evento `PropertyChanged` a mano: hereda de `ObservableObject` y marca sus campos con `[ObservableProperty]`, de la biblioteca CommunityToolkit.Mvvm, que «allows generating observable properties from annotated fields» (Microsoft Learn, *ObservableProperty attribute*, `MS-OBS`): del campo `_searchText` sale la propiedad `SearchText` (`LocalidadesViewModel.cs`, L24-L25). Para eso la clase se declara `partial`, partida en dos: una parte la escribe uno y la otra la genera la biblioteca al compilar («annotated fields need to be in a partial class», `MS-OBS`). La biblioteca genera también un método parcial que corre cuando el valor cambia, y el ejemplo lo usa para refiltrar: `partial void OnSearchTextChanged(string value) => ApplyFilter();` (L47). **Qué no es:** que el ViewModel redibuje la pantalla. El ViewModel sólo cambia sus propiedades y avisa; quien toca el control es el enlace. Tampoco es una lectura única: un enlace sin notificación muestra el valor del momento en que se creó la página, y Microsoft lo muestra con una fecha que «never change» (`MS-MVVM`, «Simple MVVM»).

**¿Cómo llega un toque de la persona a una acción del ViewModel sin un manejador en el code-behind?**

**Respuesta: por un comando: una propiedad del ViewModel de tipo `ICommand`, enlazada a la propiedad `Command` del control.**

Resuelve que la acción viva con el estado que modifica. «The viewmodel can contain commands, which are methods that are executed in reaction to a specific activity in the view such as a Button click» (`MS-MVVM`, «Commanding»). En EJ-N4.15, el botón flotante enlaza `Command="{Binding AddCommand}"` (`LocalidadesPage.xaml`, L84) y el gesto de arrastrar hacia abajo de la lista, `Command="{Binding LoadCommand}"` (L30). Del lado del ViewModel, los comandos salen de métodos marcados con `[RelayCommand]`: `LoadAsync` (`LocalidadesViewModel.cs`, L51-L66) es el que la página y el XAML usan como `LoadCommand`. El nombre sale de una regla fija: «The generator will use the method name and append "Command" at the end», y «for asynchronous methods, the "Async" suffix is also stripped before "Command" is appeneded» (Microsoft Learn, *RelayCommand attribute*, `MS-RC`; la errata «appeneded» es de la página). **Qué no es:** el manejador de evento. Microsoft lo nombra como la forma tradicional: los toques «traditionally they are processed in the code-behind file in a handler for the `Clicked` event» (`MS-MVVM`), y el comando es la alternativa «much better suited to the MVVM architecture».

```mermaid
flowchart LR
  V["Vista<br/>LocalidadesPage.xaml"] -->|"{Binding} y Command"| VM["ViewModel<br/>LocalidadesViewModel"]
  VM -->|"PropertyChanged"| V
  VM --> S["LocalidadService<br/>(Application)"]
  S --> R["Repositorio<br/>SQLite en el teléfono"]
```

La flecha de vuelta no es una referencia: el ViewModel no nombra a la vista, sólo dispara un evento que el enlace escucha. El artefacto de esta sección, la lectura de una pantalla con sus tres piezas (contexto, enlaces y comandos), es lo que usa la guía 7 para explicar por qué su pantalla de captura no tiene ViewModel: el contenido es Razor y corre en un WebView ([T-N13.2.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-2-3)).

#### 3. Aplicación por escenario

| Escenario | Qué aporta el tema | Qué cambia por contexto (C1 a C5) |
| --- | --- | --- |
| E1, E2 | No aplica: el alta del tramo y la del bacheo se hacen en el panel, con componentes Razor y sin ViewModel ([T-N4.1.2](#t-n4-1-2)) | C2: el panel web es el único cliente del compromiso |
| E3 | No aplica: la geometría se corrige desde QGIS, que no tiene pantallas propias del caso | — |
| E4 | No aplica: la demostración desde cero levanta la API y el panel con contenedores; una app de teléfono no entra en ella | — |
| E5 | Es el escenario del contraste: una app instalada que trabaja sin señal. EJ-N4.15 guarda sus datos en una base SQLite dentro del teléfono (`MauiProgram.cs`, L40-L41) y no habla con ningún servidor (`MovilidadUrbana.MAUI.csproj`, L3-L6); la app de captura de la guía 7 deja MVVM fuera de sus pantallas de negocio ([T-N13.2.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-2-3)) | C2: la captura en el teléfono. C5 (estado de carga del dato; [contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos)): lo que «falta subir» es de la guía 7 ([T-N13.6.2](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-6-2)) |
| E6, E7 | No aplica: la revisión en oficina y el paso del problema a las tareas no deciden cómo se organiza una pantalla | — |

#### 4. Ejemplos concretos

Los dos ejemplos son la misma pantalla, el ABM de localidades de un caso de movilidad urbana (no es el caso vial), escrita de dos maneras. Esta guía no los compiló ni los corrió: los dos son E\*, y lo que tienen registrado es una lectura del código con `git`, en `Ejemplos/01-Clean/EJ-N4.15-MVVM-En-MAUI/` y `Ejemplos/01-Clean/EJ-N4.16-Razor-En-Contenedor-MAUI/` del repositorio de guías, cada una con su `SALIDA.md`. Ninguna línea sale de una app corriendo.

**EJ-N4.15 (E\*).** Demuestra una pantalla MAUI con MVVM: la página XAML toma su ViewModel por inyección y lo pone como contexto; el ViewModel guarda el texto buscado, la provincia elegida, la lista visible y el estado de la lista, y expone los comandos. Precondiciones para leerlo: un clon del repositorio en la revisión citada. Para compilarlo hace falta, además, el workload de .NET MAUI con el SDK de Android: el proyecto apunta a `net10.0-android` con `<UseMaui>true</UseMaui>` (`MovilidadUrbana.MAUI.csproj`, L9 y L12) y usa CommunityToolkit.Mvvm 8.4.2 y Microsoft.EntityFrameworkCore.Sqlite 10.0.11 (L36-L37); la versión de MAUI la pone el workload (`$(MauiVersion)`, L34): SIN VERIFICAR. Resultado esperado, al leer:

| Qué buscar | Dónde está |
| --- | --- |
| El tipo de datos que la vista espera, declarado para que el compilador revise los enlaces («At XAML compile time, any invalid binding expressions will be reported as build errors», Microsoft Learn, *Compiled bindings*, `MS-CB`) | `Pages/LocalidadesPage.xaml`, L6: `x:DataType="vm:LocalidadesViewModel"` |
| El contexto de enlace | `Pages/LocalidadesPage.xaml.cs`, L12 |
| Los enlaces de la búsqueda, el filtro y la lista | `Pages/LocalidadesPage.xaml`, L14, L20 y L32 |
| Los estados de la lista (los de [T-N4.2.2](#t-n4-2-2)) | `Presentation/ListState.cs`: `Cargando`, `ConDatos`, `Vacio`, `FiltradoSinResultados`; el ViewModel los traduce en `IsLoading`, `IsEmpty` e `IsFilteredEmpty` (`LocalidadesViewModel.cs`, L37-L41), y el XAML muestra la lista con datos (`LocalidadesPage.xaml`, L32) o, cuando está vacía, el indicador de carga, el estado vacío o el de sin resultados (L62-L73) |
| Las propiedades observables y su reacción | `Presentation/Localidades/LocalidadesViewModel.cs`, L24-L35 y L47-L49 |
| Los comandos | `LocalidadesViewModel.cs`, L51-L79; enlazados en `LocalidadesPage.xaml`, L30 y L84 |
| Quién crea la página y el ViewModel | `MauiProgram.cs`, L49 y L53: los dos se registran con vida *transient* en el contenedor de servicios ([T-N1.3.3](Arquitectura-NET-Clean-1-Clean-Y-Arranque.md#t-n1-3-3)) |

Las órdenes para tenerlo a mano y leer las líneas de la tabla (las de la `SALIDA.md` de EJ-N4.15, que trae también lo que imprimen):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout -q 1f02f40
cd src/MovilidadUrbana.MAUI
ls Pages Presentation Presentation/Localidades
cat -n Pages/LocalidadesPage.xaml | sed -n '6p;14p;20p;30p;32p;62,64p;69p;84p'
cat -n Pages/LocalidadesPage.xaml.cs | sed -n '9,13p'
cat -n Presentation/Localidades/LocalidadesViewModel.cs | sed -n '24,41p;47,49p'
cat -n MauiProgram.cs | sed -n '40,41p;49p;53p'
```

Un tramo de lo que imprimen (`SALIDA.md` de EJ-N4.15):

```text
$ cat -n Pages/LocalidadesPage.xaml.cs | sed -n '9,13p'
     9	    public LocalidadesPage(LocalidadesViewModel vm)
    10	    {
    11	        InitializeComponent();
    12	        BindingContext = _vm = vm;
    13	    }
```

Dónde: repositorio público Lab-E2E.WebBlazor, `src/MovilidadUrbana.MAUI/` (las tres páginas en `Pages/`, sus ViewModels en `Presentation/Localidades/` y `Presentation/Encuestas/`), revisión `1f02f40`. Las capturas de `evidencia/` son de una revisión anterior y no muestran este código.

**EJ-N4.16 (E\*, contraste).** Demuestra pantallas Razor dentro de una app MAUI sin MVVM: un contenedor nativo MAUI (`src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj`, `<UseMaui>true</UseMaui>` en L30) muestra en un único `HybridWebView` (lo dice el comentario de `src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml`, L2, y se crea en el código, `ContenidoPage.xaml.cs`, L41) un contenido compilado a Blazor WebAssembly (`src/FrameworkConcept.Content/FrameworkConcept.Content.csproj`, L1: `Sdk="Microsoft.NET.Sdk.BlazorWebAssembly"`). Su pantalla de localidades, `src/FrameworkConcept.Content/Pages/Localidades.razor`, es la contracara de la de EJ-N4.15: el marcado y el estado en el mismo archivo (`@code`, L108). Precondiciones para correrlo: las que lista su `README.md`, «Qué hace falta» (Docker, la imagen de compilación con el workload de Android que arma el propio ejemplo, y un dispositivo Android con WebView 94 o mayor). Resultado esperado, al leer: los tres archivos citados, y que ninguna clase del contenido hereda de `ObservableObject` ni asigna un `BindingContext`. Por qué no es Blazor Hybrid, aunque corra Razor dentro de MAUI, es de [T-N13.3.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-3-1). Dónde: repositorio público Lab-Documentos, `Concepts/Framework-Concept/Demo/`, revisión `19fa5b9`.

Las órdenes para leerlo (las de la `SALIDA.md` de EJ-N4.16):

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout -q 19fa5b9
cd Concepts/Framework-Concept/Demo
grep -n 'UseMaui' src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj
grep -n 'new HybridWebView' src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml.cs
sed -n '1p' src/FrameworkConcept.Content/FrameworkConcept.Content.csproj
grep -n '@code' src/FrameworkConcept.Content/Pages/Localidades.razor
git grep -n -E 'ObservableObject|BindingContext' -- .
```

La última no imprime nada y sale con 1: en toda la carpeta, ninguna línea nombra `ObservableObject` ni `BindingContext` (`SALIDA.md` de EJ-N4.16).

#### 5. Preguntas guía

- ¿Qué propiedad del ViewModel enlaza la lista de localidades, y qué pasa en la pantalla cuando esa colección cambia?
  *Pista:* [T-N4.8.2](#t-n4-8-2): la tabla de EJ-N4.15 en la parte 4, fila de los enlaces, y en el segundo concepto de la parte 2, el párrafo de la colección.
- La persona escribe en el buscador: ¿qué método del ViewModel corre, y por qué el code-behind no se entera?
  *Pista:* [T-N4.8.2](#t-n4-8-2): `LocalidadesViewModel.cs`, L47, y el segundo concepto de la parte 2.
- ¿Qué cambia si la misma pantalla se escribe en Razor, como en el panel?
  *Pista:* [T-N4.8.2](#t-n4-8-2): el «Qué no es» del primer concepto y EJ-N4.16 en la parte 4.
- Te pasan una pantalla MAUI y no encontrás su ViewModel: ¿qué línea buscás primero, y en qué archivo?
  *Pista:* [T-N4.8.2](#t-n4-8-2): la tabla de EJ-N4.15, filas del contexto de enlace y de quién crea la página.
- En EJ-N4.15, ¿de dónde salen los datos de la lista?
  *Pista:* [T-N4.8.2](#t-n4-8-2): la fila E5 de la parte 3 y la fila «Datos» de la ficha del anexo.
- ¿Cuándo no aplica?
  *Pista:* [T-N4.8.2](#t-n4-8-2): la parte 3, filas E1 y E2, y lo que dice la guía 7 de sus pantallas en [T-N13.2.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-2-3).

#### 6. Criterios de calidad

| Malo | Bueno |
| --- | --- |
| «El estado está en la página» | «El estado está en `LocalidadesViewModel`; la página lo toma como `BindingContext` en `LocalidadesPage.xaml.cs`, L12» |
| «Al buscar, la página filtra la lista» | «Al cambiar `SearchText`, el ViewModel corre `ApplyFilter` (L47), que vacía y vuelve a llenar `Visible`; la colección avisa con `CollectionChanged` y el enlace actualiza la lista» |
| «El panel también podría usar MVVM, es lo mismo» | «El panel es Razor: estado y marcado en el mismo componente, en el servidor; MVVM es la forma de una app MAUI con XAML» |
| «La app de la guía 7 es MAUI, así que sus pantallas son XAML con MVVM» | «Su contenedor es MAUI, pero las pantallas de negocio son Razor en un WebView ([U-N13.3](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#u-n13-3))» |

**Antipatrones (criterio de esta guía).** Guardar datos de la pantalla en el code-behind; que el ViewModel nombre controles de la vista; manejar un toque con un evento `Clicked` y además con un comando.

**Puntos clave.**
- En MVVM la vista sólo muestra; el estado y las acciones están en el ViewModel, que la página toma como `BindingContext`.
- El ViewModel no conoce a la vista: avisa con `PropertyChanged` y el enlace hace el resto.
- Un toque llega al ViewModel por un comando, no por un manejador del code-behind.
- El panel no usa MVVM: es Razor, con estado y marcado en el mismo componente.

#### 7. Anexo

Ficha de lectura de una pantalla MVVM, para llenar al abrir una app MAUI ajena:

| Campo | Pregunta que lo completa |
| --- | --- |
| Página | ¿Qué archivo `.xaml` dibuja la pantalla, y cuál es su code-behind? |
| Tipo de datos de la vista | ¿Qué clase declara `x:DataType`? |
| Contexto de enlace | ¿Dónde se asigna el `BindingContext`, y quién crea esa instancia? |
| Enlaces | ¿Qué propiedades del ViewModel lee la vista, y cuáles escribe (la búsqueda, un selector)? |
| Notificación | ¿Cómo avisa el ViewModel de un cambio: `INotifyPropertyChanged` a mano o un atributo que lo genera? |
| Comandos | ¿Qué acciones expone, y qué control dispara cada una? |
| Estados | ¿Qué estados de pantalla tiene, y qué bloque de la vista muestra cada uno ([T-N4.2.2](#t-n4-2-2))? |
| Datos | ¿De dónde salen los datos: una base en el teléfono o un servidor? |

**Lista de verificación.**
- [ ] Ningún dato de la pantalla se guarda en el code-behind.
- [ ] El ViewModel no nombra ningún control de la vista.
- [ ] Cada control que cambia un valor tiene su enlace, y cada acción su comando.
- [ ] Cada estado de la lista tiene un bloque visible en la vista.
- [ ] La revisión del repositorio leído está anotada.

**Fuentes.**
- Microsoft Learn, *ASP.NET Core Blazor hosting models* (`MS-HOST`), https://learn.microsoft.com/en-us/aspnet/core/blazor/hosting-models?view=aspnetcore-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Blazor Server» (limitaciones) y la tabla «Which Blazor hosting model should I choose?», fila «Run apps offline once downloaded».
- Microsoft Learn, *Data binding and MVVM - .NET MAUI* (`MS-MVVM`), https://learn.microsoft.com/en-us/dotnet/maui/xaml/fundamentals/mvvm?view=net-maui-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): introducción, «Simple MVVM» y «Commanding».
- Microsoft Learn, *ObservableProperty attribute* (`MS-OBS`), https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty (consultada el 2026-12-09).
- Microsoft Learn, *ObservableCollection<T> Class* (`MS-OC`), https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1?view=net-10.0 (actualizada el 2026-07-01; consultada el 2026-12-09): resumen de la clase.
- Microsoft Learn, *RelayCommand attribute* (`MS-RC`), https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/relaycommand (actualizada el 2024-01-10; consultada el 2026-12-09): «How it works».
- Microsoft Learn, *Compiled bindings - .NET MAUI* (`MS-CB`), https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/data-binding/compiled-bindings?view=net-maui-10.0 (actualizada el 2026-12-02; consultada el 2026-12-09): «Compiled bindings in XAML».
- Lab-E2E.WebBlazor (repositorio público), https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f40`: `src/MovilidadUrbana.MAUI/`.
- Lab-Documentos (repositorio público), https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9`: `Concepts/Framework-Concept/Demo/`.

<a id="t-n4-8-3"></a>
### T-N4.8.3 Captura de un toque

Marca PPS: opcional (heredada) · Escenarios: E5 · C2 · Ejemplos: EJ-N13.12 (AC, guía 7: ver [T-N13.8.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-1))

Este tema es de la guía 7: lo trata [T-N13.8.1](../07-Aplicaciones-Moviles-UICascaron/Aplicaciones-Moviles-UICascaron.md#t-n13-8-1), «Un toque», que responde «¿cómo se registra un hallazgo sin señal y sin detenerse?» con una sola pantalla, sin mapa ni formulario, y con deshacer. No es un formulario de alta como el del panel ([U-N4.3](#u-n4-3)).

<a id="h-1"></a>
### H-1 Guía de usuario por nivel (ficha de hueco)

Marca PPS: esencial · Escenarios: E1, E2 · Incremento: I5

Esta ficha cierra la parte 3 de la guía. No es un capítulo: no tiene unidad ni temas, y no se estudia como los demás. Marca un entregable que la práctica profesional supervisada (PPS) pide y que estas guías todavía no enseñan a producir. Las siglas son las del marco de referencia: la marca PPS dice qué usa la práctica ([cómo se leen las guías](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-lectura)); E1 es el alta de un tramo con superficie y su consulta de sólo lectura, y E2, el alta de un bacheo con valores del catálogo ([escenarios](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-escenarios)); I5 es la etapa del caso que cierra el compromiso con la demostración en otra computadora ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos)). El compromiso es el alcance mínimo de la práctica; lo que se suma después, en los Bloques 1 y 2, es la ampliación ([contextos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-contextos), C3).

**Qué falta.** La guía de usuario del panel del caso, con una sección por nivel: qué ve y qué puede hacer quien consulta (nivel 1) y quien carga datos (nivel 2), los dos niveles que construye el compromiso ([matriz nivel × operación](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-matriz)). Los niveles 3 y 4 no tienen filas en esa matriz: el 3 (analista de priorización) está previsto sin funciones propias, y el 4 (administrador) se crea en el primer arranque. Si la guía les dedica una sección o no, es criterio de quien la construya. La pide el Plan de Trabajo de la PPS en su tarea 9, «Documentación técnica y de usuario»: «Redactar la guía de usuario del módulo, con una sección por nivel de usuario». A CONSTRUIR.

**Qué no es.** No es el manual técnico ([H-2](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#h-2)) ni la guía de instalación ([T-N6.5.4](../Complemento-Entorno-Contenedores-Git-CI/Complemento-Entorno-Contenedores-Git-CI.md#t-n6-5-4)), los dos del complemento de Entorno: esos le hablan a quien instala y mantiene el sistema; esta, a la persona del organismo que usa el panel. Tampoco es la guía del flujo QGIS ↔ sistema, que le habla al técnico que trabaja desde QGIS.

**Qué hay que saber antes.**
- [U-N4.2](#u-n4-2) (guía 1, «Flujo e inventario de estados»): los flujos `FLU-` del alta, con sus ramas de error y el texto de cada mensaje. La guía de usuario cuenta esos mismos recorridos con las palabras de quien usa el panel.
- [U-N4.5](#u-n4-5), sobre todo [T-N4.5.2](#t-n4-5-2) (guía 1, «Vista por nivel»): qué acción muestra el panel a cada nivel y qué dice el estado «sin permiso». De ahí sale cada sección por nivel.

**Qué deja cuando se construya.** Un documento para quien usa el panel, no para quien lo programa: una sección por nivel, con lo que ese nivel puede hacer y lo que ve cuando no puede. Cubre lo construido en el compromiso; el Plan ya le fija un contenido para cuando entre el Bloque 1 ([incrementos](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-incrementos), I6): explicar que, si un técnico cambió un registro desde QGIS, el panel puede rechazar un guardado «aunque el técnico haya cambiado otro dato del mismo registro». Va con el incremento I5. Por criterio de esta guía, su lugar es `Integracion/ID-1-Compromiso-Desde-Cero/` del repositorio de guías, la integración que crece de I1 a I5 ([integraciones](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-integraciones)); el nombre del archivo lo fija esa integración. En la PPS lo escribe el perfil B, el practicante de inventario ([actores](../../01-Marco-De-Referencia/Marco-De-Referencia.md#mr-actores): los perfiles A, B y C son practicantes, no las líneas A, B y C), y lo revisan los dos tutores; el practicante que sigue después de las horas del compromiso lo actualiza con lo que sume la ampliación.
