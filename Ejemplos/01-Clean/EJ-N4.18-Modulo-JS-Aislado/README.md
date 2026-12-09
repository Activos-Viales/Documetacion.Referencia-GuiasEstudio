# EJ-N4.18 · Un módulo JavaScript aislado, usado desde C# y liberado al salir

**Qué demuestra.** Cómo una página Blazor Interactive Server usa un JavaScript escrito a mano, dentro del mismo proyecto, sin funciones globales: la página importa el módulo `wwwroot/js/ultimo-tramo.js` con `IJSRuntime`, recibe una referencia (`IJSObjectReference`), llama a las funciones que el módulo exporta y, cuando la página se descarta, libera esa referencia en `DisposeAsync` (`IAsyncDisposable`). El import va en `OnAfterRenderAsync`, en el primer render: durante el prerender la página se arma en el servidor y todavía no hay navegador.

**Temas.** T-N4.6.1 (módulo JS aislado), del capítulo de U-N4.6. Lo continúa U-N4.10, donde el JavaScript viene de otro proyecto, con su propia construcción.

**El ejemplo existente que se cita.** La página de subas de la demo de tus, en el repositorio público `hdcm-dev/Lab-Documentos`, revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`: `Guides/Media-File/Tus-Service/Demos/src/TusDemo.Web/Components/Pages/Home.razor`. Usa la misma forma: `@rendermode InteractiveServer` (L2), el campo `IJSObjectReference? modulo` (L59), el import de `./js/tus-cliente.js` en el primer render (L76) y la liberación en `DisposeAsync`, que atrapa `JSDisconnectedException` (L199-L208). No se copia: este ejemplo la traslada al panel del caso.

**Sobre qué se construye.** El esqueleto del panel de la cadena (EJ-N1.11): `Tramos.Panel`, que referencia sólo `Tramos.Contracts`. Se suma:

| Se suma | Dónde |
| --- | --- |
| el módulo, con tres funciones exportadas: `leer`, `guardar` y `olvidar` | `src/EJ-N4.18.Tramos.Panel/wwwroot/js/ultimo-tramo.js` |
| la página `/ultimo-tramo`, que lo importa, lo usa y lo libera | `src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor` |
| un enlace a la página | `src/EJ-N4.18.Tramos.Panel/Components/Pages/Home.razor` |
| las pruebas de la página con bUnit, con un doble de `IJSRuntime` que anota cada llamada | `tests/EJ-N4.18.Tramos.Panel.Tests/` |

**Qué hace la página.** Recuerda, en el navegador (`localStorage`), el último tramo que la persona consultó, con la clave `tramos.ultimo`. El dato no viaja al servidor: C# no puede leer `localStorage`, y por eso hace falta JavaScript. Es un uso ILUSTRATIVO: ninguna historia del caso lo pide. Los códigos de tramo son los del conjunto de ejemplo del caso de estudio, ILUSTRATIVOS.

**Qué no es.** No es una función global (`window.algo`, llamada con `JS.InvokeVoidAsync("algo")`): las funciones del módulo sólo las alcanza quien tiene la referencia. No es un `<script type="module">` que C# no invoca, como `Components/Layout/ReconnectModal.razor.js`, que viene con la plantilla. No toca el DOM que Blazor administra.

**Precondiciones.** El SDK de .NET 10.0.403 (o el contenedor `mcr.microsoft.com/dotnet/sdk:10.0.403`), con el `global.json` y el `Directory.Packages.props` de la raíz del repo. Las pruebas no piden base ni navegador.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet build EJ-N4.18-Modulo-JS-Aislado.slnx
dotnet test EJ-N4.18-Modulo-JS-Aislado.slnx --no-build --logger "console;verbosity=detailed"
dotnet run --project src/EJ-N4.18.Tramos.Panel --launch-profile http   # http://localhost:5256/ultimo-tramo
```

Con el panel levantado, en un navegador: abrir `http://localhost:5256/ultimo-tramo`, escribir un código (por ejemplo `RN99990040`), tocar «Recordar» y recargar la página: el código sigue ahí. En las herramientas del navegador (F12), la pestaña «Red» muestra que `ultimo-tramo.js` se pide después de que la página carga, y «Almacenamiento» muestra la clave `tramos.ultimo`. Este recorrido en el navegador no se capturó: SIN VERIFICAR (`SALIDA.md`, paso 5).

**Resultado esperado.** Todo, con la salida, en `SALIDA.md`: la compilación, las cuatro pruebas, la página prerenderizada que el servidor devuelve (sin el módulo), el módulo servido con sus tres `export` y la falla provocada: el import movido a `OnInitializedAsync` rompe el prerender.

**Decisiones de este ejemplo.**
1. **El módulo va en `wwwroot/js/`,** como en la demo que se cita. Un módulo junto al componente (`UltimoTramo.razor.js`) también se importa; no se construyó.
2. **Sin llamadas de JavaScript a C#** (`DotNetObjectReference`): este ejemplo va sólo de C# a JavaScript. La vuelta la muestra la demo que se cita y la usa U-N4.10.
3. **El doble de `IJSRuntime`** reemplaza al de bUnit para anotar también la liberación del módulo y simular el circuito cerrado.
