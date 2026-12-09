# Research: Pruebas de punta a punta de la pantalla «Nuevo tramo»

**Feature**: `002-pruebas-e2e-nuevo-tramo` | **Plan**: [plan.md](plan.md) | **Spec**: [spec.md](spec.md)

Decisiones de diseño de la batería (E-01 a E-16). Las fija el pedido del plan, la spec, la
constitución o, cuando ninguno las fija, la opción más simple que los cumple. Las que se apartan
de la letra de la spec están marcadas **Desvío** y resumidas en [plan.md](plan.md#desvíos-de-la-spec).

## Pila (fijada por el pedido, sin cambios)

| Pieza | Versión | Licencia | Fuente |
|-------|---------|----------|--------|
| NUnit | 4.3.2 | MIT | `Directory.Packages.props` |
| NUnit3TestAdapter / Microsoft.NET.Test.Sdk | 5.0.0 / 17.14.0 | MIT | `Directory.Packages.props` |
| Microsoft.Playwright.NUnit (trae Microsoft.Playwright) | 1.62.0 | Apache-2.0 | `Directory.Packages.props` |
| Imagen del navegador | `mcr.microsoft.com/playwright:v1.62.1-noble` | Apache-2.0 (Ubuntu, Node.js MIT, Chromium BSD-3-Clause) | pedido del plan |
| Servidor de Playwright | `playwright@1.62.0` por `npx`, dentro de esa imagen | Apache-2.0 | pedido del plan |

Ninguna fila nueva en `Directory.Packages.props` (FR-012, constitución I y II).

## E-01. Dónde vive la batería

- **Decisión**: un proyecto nuevo, `tests/EJ-N1.11.Tramos.E2E/EJ-N1.11.Tramos.E2E.csproj`
  (`RootNamespace` y `AssemblyName` `Tramos.E2E`), agregado a `EJ-N1.11-Esqueleto.slnx` en la
  carpeta `/tests/`. **No** referencia ningún proyecto de `src/`: habla con el panel por el
  navegador y con la API por HTTP.
- **Razón**: pedido del plan. La constitución pide «un proyecto de pruebas por capa»; esta batería
  no prueba una capa sino el sistema armado (panel + API + base). Ninguno de los proyectos de
  pruebas existentes sirve: `WebAPI.Tests` levanta la API en proceso (VI) y referencia la WebAPI;
  meter ahí un navegador mezclaría dos maneras de probar. Justificación completa en
  [plan.md](plan.md#complexity-tracking).
- **Alternativas**: un `Panel.Tests` con bUnit (prueba componentes, no la pantalla en un navegador
  contra el sistema; además arrastra el NU1605 anotado en el `.props`); sumar los casos a
  `WebAPI.Tests` (rechazada por lo dicho).

## E-02. El navegador: remoto, no lanzado por la prueba

- **Decisión**: la prueba **se conecta** a un servidor de Playwright que corre en otro contenedor
  (`mcr.microsoft.com/playwright:v1.62.1-noble`, con
  `npx -y playwright@1.62.0 run-server --port 3000 --host 0.0.0.0`), con
  `IPlaywright.Chromium.ConnectAsync(E2E__Navegador)`. La prueba no instala navegadores
  (`playwright.ps1 install` no hace falta) ni lanza uno.
- **Navegador**: Chromium. La spec pide «un navegador real» y no nombra uno; con uno alcanza.
- **Versiones**: cliente .NET 1.62.0 y servidor 1.62.0: Playwright exige que coincidan.
- **Riesgo a verificar en la primera tarea**: la imagen trae los navegadores de la 1.62.1 y el
  servidor es 1.62.0. Si la 1.62.0 pide otra revisión de Chromium, `run-server` no encuentra el
  ejecutable y la conexión falla con un mensaje que lo dice. El pedido fija las dos versiones; si
  no andan juntas, se informa y no se cambia una versión sin una corrida que lo pruebe
  (constitución II).
- **Alternativas**: `PageTest`/`BrowserTest` de `Microsoft.Playwright.NUnit` lanzando el navegador
  local (el pedido lo descarta; además obliga a instalar navegadores en cada equipo, contra IX).

## E-03. Clases base de Microsoft.Playwright.NUnit: no se heredan

- **Decisión**: los casos **no** heredan de `PageTest`/`ContextTest`/`BrowserTest`. Una clase
  base propia (`CasoDePuntaAPunta`) abre la conexión, el contexto y la página. El paquete
  `Microsoft.Playwright.NUnit` se referencia (lo pide el pedido y es el que fija la versión de
  `Microsoft.Playwright` en `Directory.Packages.props`), y se usan de él la API de Playwright y
  `Assertions.Expect`.
- **Razón**: las clases base del paquete abren el navegador en su propio `[SetUp]`, que NUnit
  corre **antes** que el de la clase derivada. La batería tiene que decidir primero si el caso se
  ignora (E-05) y recién después tocar el navegador; con la clase base, un sistema sin configurar
  daría error en lugar de ignorado.
- **Alternativas**: heredar y sobrescribir las opciones de conexión del paquete (no resuelve el
  orden del `[SetUp]`).

## E-04. Dónde está cada cosa: tres variables

- **Decisión**: la batería lee tres variables de entorno (pedido del plan):

  | Variable | Qué es | Ejemplo con `compose.yaml` | Sin la variable |
  |----------|--------|----------------------------|-----------------|
  | `E2E__Panel` | URL del panel **como la ve el navegador** | `http://panel:8080/` | cada caso queda ignorado |
  | `E2E__Navegador` | URL WebSocket del servidor de Playwright | `ws://localhost:3000/` | cada caso queda ignorado |
  | `E2E__Api` | URL de la API **como la ve la prueba** | `http://localhost:8080/` | se usa `http://localhost:8080/` |

- **Razón**: el panel lo abre el navegador, que corre en otro contenedor; la dirección que
  publica `compose.yaml` (`localhost:8081`) no le sirve a ese contenedor, así que no hay un valor
  por defecto razonable para `E2E__Panel` ni para `E2E__Navegador`. La API, en cambio, la llama la
  prueba desde el equipo, y `http://localhost:8080/` es lo que publica `compose.yaml` (FR-005).
  Con variables se cambian las direcciones sin tocar las pruebas (FR-005). El doble guion bajo es
  el separador de secciones de la configuración de .NET; se leen con `Environment.GetEnvironmentVariable`,
  sin agregar `Microsoft.Extensions.Configuration` (no hace falta otra fuente).
- **Alternativas**: `.runsettings` (otro archivo y otra forma de pasar lo mismo).

## E-05. Ignorada o fallida: el orden de las comprobaciones

- **Decisión**: el estado del entorno se calcula **una vez por corrida** (perezoso, compartido) y
  cada caso lo aplica en su `[SetUp]` con `Assert.Ignore` o `Assert.Fail`:

  | # | Comprobación | Si no se cumple | Motivo que se informa |
  |---|--------------|-----------------|-----------------------|
  | 1 | `E2E__Panel` y `E2E__Navegador` definidas | **Ignorada** | «Faltan E2E__Panel / E2E__Navegador: la batería no sabe dónde está el sistema.» |
  | 2 | La API responde: `POST {E2E__Api}desarrollo/tokens` con 5 s de límite | **Ignorada** | «La API no responde en …» |
  | 2b | …y emite el token (200) | **Fallida** | «La API respondió … a /desarrollo/tokens: ¿no corre en Development?» |
  | 3 | Conexión al servidor de Playwright, 10 s de límite | **Fallida** | «El sistema está levantado pero el navegador no responde en …» |
  | 4 | El navegador abre `E2E__Panel` | **Ignorada** | «El panel no responde en … (visto desde el navegador).» |

- **Razón**: pedido del plan (variables ausentes → `Assert.Ignore`) y spec: sistema a medias →
  ignorada diciendo qué parte no responde; sistema arriba sin navegador → fallida. El orden
  API → navegador → panel existe porque el panel sólo se puede comprobar **desde el navegador**
  (su dirección es la que ve el navegador, no la prueba). Con el sistema apagado la corrida tarda,
  como mucho, lo que la comprobación 2 (5 s), una sola vez: SC-003 (< 30 s).
- **Desvío**: la spec dice que, con el sistema levantado y sin navegador, las pruebas **fallan**.
  Con el pedido del plan, si **falta la variable** `E2E__Navegador` el caso queda **ignorado**
  aunque el sistema esté arriba: sin la variable la batería no está configurada para correr y no
  puede saber si el sistema está levantado (no conoce la dirección del panel que ve el
  navegador). Cuando la variable **está** y el navegador no responde, falla, como pide la spec.
- **Por qué no `[SetUpFixture]` con `Assert.Ignore`**: un `Assert.Ignore` en el `[OneTimeSetUp]`
  de una fijación marca los casos sin pasar por cada uno; el pedido dice «cada caso queda
  ignorado (`Assert.Ignore`)». La `[SetUpFixture]` existe sólo para cerrar la conexión al final.

## E-06. Forma de cada caso: llegar, actuar, verificar

- **Decisión**: cada método de prueba tiene tres bloques, en este orden y separados por una línea
  en blanco con un comentario `// Llegar`, `// Actuar`, `// Verificar`:
  - **Llegar**: abrir el panel, esperar el primer dibujo (E-07), ingresar con el token por el menú
    «Ingresar», abrir «Nuevo tramo» desde el menú. En E2E-4.x incluye el alta previa por el panel
    (FR-004).
  - **Actuar**: completar el formulario y apretar «Guardar».
  - **Verificar**: leer la pantalla (confirmación, motivos, aviso) y, cuando el caso lo pide, abrir
    «Tramos de una ruta» desde el menú, buscar la ruta y leer la lista.
- **Navegación**: `GotoAsync` **sólo** una vez por caso, a la raíz del panel. Todo lo demás se abre
  desde el menú (FR-003). Además es necesario: la sesión del panel vive en el circuito
  (`SesionDelPanel` es *scoped*, R-12 de la 001), y una carga completa de página abriría otro
  circuito sin token.
- **Aislamiento**: un `IBrowserContext` y una `IPage` nuevos por caso (otra sesión, otro
  circuito); la conexión al navegador se comparte en la corrida.

## E-07. Esperar el primer dibujo del circuito (Blazor Interactive Server)

- **Problema**: el panel se prerenderiza en el servidor; el HTML aparece antes de que el circuito
  se conecte. Lo que se escribe o se aprieta antes se pierde (el `@bind` todavía no existe).
- **Decisión**: antes de `GotoAsync`, la página se suscribe a `page.WebSocket`; para el socket
  cuya URL contiene `/_blazor`, se suscribe a `FrameReceived` y completa una tarea cuando llega
  el primer marco que contiene `JS.RenderBatch` (el nombre del mensaje con el que el servidor
  manda un lote de dibujo; el protocolo de Blazor Server es MessagePack y el nombre del método
  viaja como texto UTF-8 dentro del marco binario). La prueba espera esa tarea (límite: el tiempo
  de espera general, E-12) antes de tocar nada. Después, la navegación por el menú ocurre dentro
  del mismo circuito y no hace falta volver a esperar.
- **Razón**: es una señal que emite el circuito, no una pausa fija; no cambia el panel (FR-009).
- **A verificar en la primera tarea**: que el marco llegue y contenga ese texto con el panel de
  `compose.yaml`. Si no, la alternativa es esperar a que el control responda: escribir un valor
  y comprobar que el circuito lo devuelve (por ejemplo, `Ingresar` muestra «Salir» sólo tras un
  ingreso procesado por el circuito). Se registra en el plan si se usa.
- **Alternativas**: `Task.Delay` (frágil y lento); esperar `networkidle` (el WebSocket abierto lo
  vuelve indeterminado); leer objetos internos de `window.Blazor` (no son API pública);
  reintentar el llenado (escondería un defecto real del panel).

## E-08. Cómo se encuentra cada cosa en la pantalla

- **Decisión** (pedido del plan): controles por su etiqueta (`GetByLabel`), botones y enlaces por
  rol y nombre (`GetByRole(AriaRole.Button|Link, new() { Name = …, Exact = true })`). Lo que no
  es un control se ubica así:
  - **Motivos junto a un campo**: los elementos `.validation-message` dentro del mismo contenedor
    que el control de esa etiqueta (`GetByLabel(etiqueta).Locator("xpath=..").Locator(".validation-message")`).
    Es la definición operativa de «junto al campo» (SC-005 de la 001).
  - **Confirmación**: la región `role=status` con el encabezado «Tramo creado»; cada dato es el
    `dd` que sigue al `dt` con su nombre.
  - **Aviso**: `role=alert`.
  - **Lista de la ruta**: las filas (`role=row`) de la tabla cuya primera celda es exactamente el
    código.
- El contrato completo de lo que la batería espera de la pantalla está en
  [contracts/pantallas.md](contracts/pantallas.md).
- **Desambiguación**: «Ingresar» es a la vez enlace del menú y botón del formulario; se distinguen
  por rol. El menú se busca dentro de `nav` (`GetByRole(AriaRole.Navigation)`).

## E-09. Verificar ausencias sin falsos aprobados

- **Decisión**: una ausencia («no aparece "Tramo creado"», «ningún motivo junto a las
  progresivas», «el código no figura en la ruta») se verifica **sólo después** de esperar una
  presencia que demuestra que la pantalla ya respondió:
  - en el formulario: primero se espera el motivo (o el aviso) que el caso sí espera;
  - en la lista: primero se espera la tabla **o** el texto «no tiene tramos cargados» (o el
    aviso), y recién ahí se cuentan las filas con el código.
- **Razón**: edge case de la spec: «nunca da por bueno un caso sin haber leído el resultado en
  pantalla».

## E-10. Números en la pantalla

- **Entrada**: las progresivas se escriben con punto (`12.350`), que es lo que acepta un
  `<input type="number">` en cualquier idioma del navegador. Los `12,350` de la spec son la misma
  cantidad en notación local.
- **Lectura**: el panel muestra los `decimal` con la cultura de su proceso (en el contenedor,
  invariante: punto decimal; la escala depende de lo que devuelve la API). La batería compara
  **valores**, no textos: quita el sufijo « km», interpreta con `CultureInfo.InvariantCulture` y
  compara con `decimal`. Si el panel cambiara de cultura, la prueba fallaría mostrando el texto
  leído (FR-011) y se ajusta el lector, no la verificación.

## E-11. Tokens

- **Decisión**: `POST {E2E__Api}desarrollo/tokens` con `{"usuario": …, "rol": "carga"|"consulta"}`
  y se lee `token` de la respuesta (pedido del plan, quickstart de la 001). Usuarios ILUSTRATIVOS:
  `e2e.carga` y `e2e.consulta`. Se piden una vez por corrida y se reutilizan (duran 8 h).
- **Razón**: FR-004 lo permite como preparación; la persona simulada **pega** ese token en
  «Ingresar» (FR-003). No se firman tokens en la prueba (no conoce la clave y no referencia la
  WebAPI).

## E-12. Tiempos de espera

- **Decisión**: tiempo de espera por defecto de la página y de `Expect`: **20 s**
  (`SetDefaultTimeout` y `Assertions.SetDefaultExpectTimeout`). Comprobación de la API: 5 s.
  Conexión al navegador: 10 s.
- **SC-005**: E2E-1.1 toma la hora antes de escribir el primer campo y después de ver «Tramo
  creado», y verifica que la diferencia es menor de 60 s.
- **Razón**: el primer pedido tras levantar puede tardar (edge case); 20 s × pocos pasos deja la
  batería muy por debajo de 5 min (SC-003) aun en el peor caso.

## E-13. Ruta y códigos de la corrida

- **Ruta**: `RN9999`, fija. La carga **quien levanta el sistema**, antes de las pruebas, como dice
  el quickstart de la 001 (pedido del plan). La batería no toca la base ni referencia Npgsql.
  Si la ruta no está, la API rechaza el alta con «La ruta RN9999 no existe.» junto a «Código» y
  E2E-1.1 falla mostrando ese texto (FR-011): el error se ve, no se esconde.
- **Desvío**: la spec (FR-004, FR-008 y supuestos) dice que la batería carga su ruta y que la ruta
  es propia de la corrida. El pedido del plan fija `RN9999` cargada desde afuera. FR-008 se sigue
  cumpliendo en lo que importa (no chocar con corridas anteriores) con códigos de **tramo**
  propios de la corrida.
- **Códigos de tramo**: un código de tramo es la ruta más cuatro dígitos (`RN9999` + `0000`…`9999`),
  así que hay 10 000 por ruta. Al primer pedido de la corrida, `CodigosDeLaCorrida` lee **una vez**
  `GET {E2E__Api}rutas/RN9999/tramos` (con el token de consulta) y reparte, sin repetir, códigos
  que no estén en esa lista, empezando en un punto al azar. Cada caso pide los suyos.
- **Razón**: códigos al azar sin mirar chocan pronto (con ~8 códigos por corrida, a las 100
  corridas la probabilidad de choque por corrida supera el 50 %); leer la lista una vez hace que
  dos corridas seguidas den el mismo resultado (SC-004). Esa lectura es **preparación**: elige
  datos libres y **no** decide si un caso pasa (FR-003). La spec no la nombra entre los medios de
  FR-004; se registra como desvío menor.
- **Agotamiento**: cada corrida guarda 4 tramos (E2E-1.1, 1.2, 4.1, 4.2); hay lugar para unas
  2 400 corridas. Si no quedan códigos libres, el caso **falla** con «No quedan códigos libres en
  RN9999: levantá el sistema desde cero (`docker compose down -v`)».
- **Fuera de alcance**: dos corridas simultáneas contra el mismo sistema (podrían elegir el mismo
  código).

## E-14. Informe de una prueba que falla (FR-011)

- **Qué criterio**: el nombre del método empieza por el criterio (`E2E_1_1_…`), como R-19 de la
  001; `[Description]` nombra los criterios de la 001 de los que sale.
- **Qué se esperaba y qué mostró la pantalla**: los mensajes de `Assertions.Expect` incluyen el
  localizador, el valor esperado y el recibido. Las comparaciones propias (números, conteos) usan
  `Assert.That` con un mensaje que cita el texto leído.
- **Captura**: en `[TearDown]`, si el resultado es fallido, `page.ScreenshotAsync` (página
  completa) en `TestContext.CurrentContext.WorkDirectory/capturas/<prueba>.png`, adjuntada con
  `TestContext.AddTestAttachment`. Viaja desde el servidor remoto; no requiere nada en el
  contenedor del navegador.
- **Alternativas**: traza de Playwright (`Tracing`) siempre (más pesada; se puede sumar después).

## E-15. Categoría, paralelismo y comando único

- **Categoría**: `[Category("E2E")]` en cada clase de casos (pedido del plan). Filtro:
  `--filter TestCategory=E2E`.
- **Paralelismo**: sin `[Parallelizable]`: los casos corren en serie. Con 9 casos alcanza para
  SC-003 y evita repartir códigos y circuitos en paralelo.
- **Comando único** (FR-010): `dotnet test EJ-N1.11-Esqueleto.slnx`, el de la 001; el proyecto entra
  porque está en la solución. Ignorados no hacen terminar con error; fallidos, sí (FR-007, FR-013).

## E-16. Lo que no se toca

- `src/`, `compose.yaml`, las migraciones y las pruebas existentes (FR-009). El contenedor del
  navegador **no** se agrega a `compose.yaml`: se levanta con `docker run` en la red de ese
  archivo (ver [quickstart.md](quickstart.md)).
- `Directory.Packages.props`: sin cambios.
