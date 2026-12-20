# EJ-N4.18 · Salida

Un módulo JavaScript aislado (`wwwroot/js/ultimo-tramo.js`) que la página `/ultimo-tramo` importa en el primer render, usa y libera en `DisposeAsync`, sobre el esqueleto del panel (Panel → Contracts). El ejemplo existente que se cita, `Home.razor` de la demo de tus (`hdcm-dev/Lab-Documentos` en `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`), no se volvió a correr: se cita por su revisión.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:27:43 a 06:48 (hora de Argentina; 09:27:43 a 09:48 UTC, como la muestra el contenedor).
- **Segunda corrida** (2026-12-09, de 10:04 a 10:25, hora de Argentina; 13:04 a 13:25 UTC): los pasos 1, 2, 3 y 5, después de dos cambios: el comentario de las líneas 1 y 2 de `ultimo-tramo.js` y el código de tramo de la prueba (`RN99990020`, del conjunto de ejemplo del caso). Los pasos 1 a 3 que siguen son los de esta corrida; el 4 es el de la primera, porque no depende de esos cambios. Con el comentario nuevo cambian la huella del módulo en el mapa de importación y su `Content-Length`.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo, sólo en las pruebas: `bunit` 2.15.2, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0. El panel no usa paquetes: sólo el framework de ASP.NET Core.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Esta captura** corrió sobre una copia de la carpeta (con el `global.json` y el `Directory.Packages.props` de la raíz) en `/tmp/repo`, por eso las rutas de la salida empiezan así. **Red:** sólo para el restore de NuGet. **Volúmenes:** ninguno. **Base:** ninguna.
- **El panel levantado** (pasos 3 y 4) corre en segundo plano con `dotnet run … &`, y `curl` le pide la página desde el mismo contenedor. Se paró con `SIGTERM` (`kill`), que hace lo mismo que Ctrl+C: el registro termina con «Application is shutting down...».
- **La falla provocada** (paso 4) cambia un archivo: el `diff` muestra el cambio, y la orden `cp` del final lo deshace.

## 1. Compilar y 2. Probar

Las cuatro pruebas usan `NavegadorDePrueba`, un doble de `IJSRuntime` que anota cada llamada de la página a JavaScript; las líneas `JS ←` son esas anotaciones, en orden. La primera prueba vuelve a pintar la página y el import no se repite. La tercera descarta la página y el módulo se libera. La cuarta es una falla provocada: el doble lanza `JSDisconnectedException` al liberar, como cuando el circuito ya se cerró, y la página no se rompe porque la atrapa.

```text
$ dotnet build EJ-N4.18-Modulo-JS-Aislado.slnx
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel/EJ-N4.18.Tramos.Panel.csproj (in 1.52 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Contracts/EJ-N4.18.Tramos.Contracts.csproj (in 3 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/EJ-N4.18.Tramos.Panel.Tests.csproj (in 16 sec).
  EJ-N4.18.Tramos.Contracts -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.18.Tramos.Panel -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.18.Tramos.Panel.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:36.33
[salida: 0]
$ dotnet test EJ-N4.18-Modulo-JS-Aislado.slnx --no-build --logger "console;verbosity=detailed"
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
  JS ← import(./js/ultimo-tramo.js)
  JS ← modulo.leer(tramos.ultimo)
  JS ← modulo.dispose

  JS ← import(./js/ultimo-tramo.js)
  JS ← modulo.leer(tramos.ultimo)
  JS ← modulo.dispose → JSDisconnectedException

  JS ← import(./js/ultimo-tramo.js)
  JS ← modulo.leer(tramos.ultimo)

  JS ← import(./js/ultimo-tramo.js)
  JS ← modulo.leer(tramos.ultimo)
  JS ← modulo.guardar(tramos.ultimo, RN99990040)

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Al_descartar_la_pagina_libera_el_modulo [207 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose


  Passed Con_el_circuito_cerrado_liberar_no_rompe_la_pagina [8 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose → JSDisconnectedException


  Passed Importa_el_modulo_despues_del_primer_render_una_sola_vez [44 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)


  Passed Recordar_le_pide_al_modulo_que_guarde_el_codigo [9 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.guardar(tramos.ultimo, RN99990040)



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 0.8011 Seconds
[salida: 0]
```

## 3. El panel levantado: la página prerenderizada y el módulo

`curl` no ejecuta JavaScript: ve la página tal como sale del prerender. Por eso dice «Cargando…» y los dos botones están deshabilitados: el import todavía no ocurrió. Ningún `<script>` carga `ultimo-tramo.js`; la única línea que lo nombra es la del mapa de importación (`importmap`), que `MapStaticAssets` arma con todos los `.js` del proyecto para traducir el nombre al archivo con huella. El módulo se sirve en `/js/ultimo-tramo.js` con sus tres `export`.

```text
$ dotnet run --project src/EJ-N4.18.Tramos.Panel --no-build --launch-profile http &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5256/ultimo-tramo
200
$ curl -s http://localhost:5256/ultimo-tramo
<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <base href="/">
    
    <link rel="stylesheet" href="app.z4z4fil66m.css" />
    <link rel="stylesheet" href="Tramos.Panel.fdhriharor.styles.css" />
    <script type="importmap">{
  "imports": {
    "./Components/Layout/ReconnectModal.razor.js": "./Components/Layout/ReconnectModal.cyz5k529gx.razor.js",
    "./_framework/blazor.server.js": "./_framework/blazor.server.7d17r9czpp.js",
    "./_framework/blazor.web.js": "./_framework/blazor.web.xmryko9e6j.js",
    "./js/ultimo-tramo.js": "./js/ultimo-tramo.vqetzeaf1n.js"
  }
}</script>
    <title>Último tramo consultado</title></head>

<body><!--Blazor:{"type":"server","prerenderId":"5f6036a05a8540bfaa35d1d2b997d61a","key":{"locationHash":"1EFC40BE5315F67875161E87DC4195DB53A5F5F766ECC6D6B2193A4AEA1DDFCF:0","formattedComponentKey":""},"sequence":0,"descriptor":"CfDJ8ODxA6DDrfJHkwyv4/bQwMmVXWCkWMyL/xmx\u002BkvdCiLsudW1E3z8dcEfpJKDuGqgnMbRSNqDsPuXvPUZhHNXCwCmzgFSArmZJYREpDtTTKK9t/dzWvtWJgswsSObt2vbnBnHm7BGYt31zfb0BYqZpIr8fZPRot3fgZ5g/o30TOTbnrdI8STFu7HdXtCWZLGrEAs1QkW2CdaXFIRM8q9tLYWTmBRM4TKcKK8EfUs6mMckqULt4UVE3mmmumuGGQswb5fSHGA2E8SfBwEDjkn5KQTSkZn5vLWPtxb/6OFgMJmDfi5EnUjfvnVEGSPtuyiJHl8EZ0GtL70ZF1xhtHpH9gkuUyQYzzlwZKwJUtfZfmHZOkYF0vDefOloPB10RZ31Em4O28JjAia/Liz3SlLujQ5oevapsSSNtilTR/XQMq0XpFXxV2HSGfzQ7OgAJdec49cRcBgfbKd5tTVmXqXjpUp2NQGLgl9Mmo7ncSj\u002BNv\u002BsAvRIZ0PuE0GsLENOMphdApCZSbX4BkoOMQKp2TnOFdUsjmyS971sn28T\u002Br9zQndz"}-->

<h1>Último tramo consultado</h1>
<p>El panel recuerda, en este navegador, el último tramo que consultaste. El dato no viaja al servidor.</p>

<p id="recordado">Cargando&#x2026;</p>

<label>Código del tramo <input id="codigo" value="" /></label>
<button id="recordar" disabled>Recordar</button>
<button id="olvidar" disabled>Olvidar</button><!--Blazor:{"prerenderId":"5f6036a05a8540bfaa35d1d2b997d61a"}-->

<div id="blazor-error-ui" data-nosnippet b-hxgi81jtk9>
    An unhandled error has occurred.
    <a href="." class="reload" b-hxgi81jtk9>Reload</a>
    <span class="dismiss" b-hxgi81jtk9>🗙</span></div>
        <blazor-focus-on-navigate selector="h1"></blazor-focus-on-navigate>
    <script type="module" src="Components/Layout/ReconnectModal.cyz5k529gx.razor.js" b-brnzc4zbn0></script>

<dialog id="components-reconnect-modal" data-nosnippet b-brnzc4zbn0><div class="components-reconnect-container" b-brnzc4zbn0><div class="components-rejoining-animation" aria-hidden="true" b-brnzc4zbn0><div b-brnzc4zbn0></div>
            <div b-brnzc4zbn0></div></div>
        <p class="components-reconnect-first-attempt-visible" b-brnzc4zbn0>
            Rejoining the server...
        </p>
        <p class="components-reconnect-repeated-attempt-visible" b-brnzc4zbn0>
            Rejoin failed... trying again in <span id="components-seconds-to-next-attempt" b-brnzc4zbn0></span> seconds.
        </p>
        <p class="components-reconnect-failed-visible" b-brnzc4zbn0>
            Failed to rejoin.<br b-brnzc4zbn0>Please retry or reload the page.
        </p>
        <button id="components-reconnect-button" class="components-reconnect-failed-visible" b-brnzc4zbn0>
            Retry
        </button>
        <p class="components-pause-visible" b-brnzc4zbn0>
            The session has been paused by the server.
        </p>
        <p class="components-resume-failed-visible" b-brnzc4zbn0>
            Failed to resume the session.<br b-brnzc4zbn0>Please retry or reload the page.
        </p>
        <button id="components-resume-button" class="components-pause-visible components-resume-failed-visible" b-brnzc4zbn0>
            Resume
        </button></div></dialog>
    <script src="_framework/blazor.web.xmryko9e6j.js"></script></body></html><!--Blazor-Server-Component-State:CfDJ8ODxA6DDrfJHkwyv4/bQwMmEWSCIo9fCl/Wq2W70AC1Bm06FROiFf9NU19KvwdUzcJMu2PCJh90Qx6TqGVUwG/bPTQFX1bqjDHR1sFlBlcb0KBXyy6O9v3LFCN9JJCDJXQx8IcUk5TYAfVuK1WSaSlHQpp0UxVzzh7mz1WeFderSDWSGRbeEcxCLU0DAA8Wi2RiLhOcW43lFBHE/vMpyw8HwrBxcrLqFRBxNze0Rukj5canvwMg3oBJ+W0W33VMkYeV2I3QpxnIsNlM5KOhaefcDjfC5HHr5qSo8G8L/qj95b09W1Mf8g8r2n41LW2t6mUq9DseyOp3sux1Ay4Ib+h4r19pcXuWflzm9LZEy8bzBq6r1FvGZm0YVtsb8H/hBrwgsIXzycQl+w/lWa0/RQcT4jjJVDFHRqevDHND1fyPBxIsbzHoOpScp0fxPZLnrNt+O94yBXhoyuJ3SSzudoe9m4QLCoLkbpARuQe0drbKzN5VHHWv4meAZ66DyFX5pBqUjwlKL4wc+i6u45YciDifsMr/vWPFHmovbvTdC0K8XlSXtkq7GlTec9uficgGVfUbENlsH+4368EE4xUb5Nirc2Q7cWYMMyx6QsjXJZvCt2mAaLgUb6on1MnPehdVw0618J0nn03f/iip2L21UM0p+NNpwdf0lnMIwSn1OZmuMUcYAuCBJf9PDbCK46PgXajY4nJ2uwhgS+R+DG2xSNpE4Zk61tIT4O+QBVRYYKh2DFtZHq8NzCIWFzuhbfcF+9DfbLBJqk0JvlsbF7oQj1GVGEbpP5ziYVu8uJzp+chKxfNhKWf11O9d4lurEQuoknxoM4ZsQ2NjkTNEgSycXFPjgWKHtPKE06yqIHKqupmiOCZnGGhuc6gdQ8hewo5gS11QzEZ+YjYF9AUE8xGMBdu0YHx/7ON7XgsOp+6HDHbQwsmogjrM6H2STqnikwL3oocB3fxwm6sNZMtYBD1tBYVOKfn/QHuQlD2ukjh/9ihlUfN0yU8RicNMXY4r9d0v5rPq/5CVYhsL1e2zddQrhCawlrdVS1RTksed8eB3BJmahVS7vqeIcJ5FNFBYSHmjcWPnul2sGaonkpOvdIvUzcchaoTUX0krGCvkPctxpfC7IOH70FKv9MCc5gjfkAtwuNw==-->
$ curl -s http://localhost:5256/ultimo-tramo | grep -c "ultimo-tramo.js"
1
$ curl -s -D - -o /dev/null http://localhost:5256/js/ultimo-tramo.js
HTTP/1.1 200 OK
Content-Length: 563
Content-Type: text/javascript
Date: Wed, 09 Dec 2026 13:16:04 GMT
Server: Kestrel
Accept-Ranges: bytes
Cache-Control: no-cache
ETag: "GbXbjmsV5VbH8gtnjld6TR5TfhCXrLJgLbPAwzQJIKg="
Last-Modified: Wed, 09 Dec 2026 13:00:39 GMT
Vary: Accept-Encoding

$ curl -s http://localhost:5256/js/ultimo-tramo.js | grep "^export"
export function leer(clave) {
export function guardar(clave, codigo) {
export function olvidar(clave) {
$ kill %1
--- registro del panel ---
Using launch settings from src/EJ-N4.18.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5256'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5256
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
```

## 4. Falla provocada: importar el módulo antes del primer render

Se agrega `OnInitializedAsync` con el import. En el prerender la página se arma en el servidor, sin navegador: el pedido da 500 y el registro dice por qué y dónde (`UltimoTramo.razor:line 32`, la línea del import). Al final, `cp` devuelve el archivo original y se vuelve a compilar.

```text
$ cp src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor /tmp/UltimoTramo.razor.orig   # y se edita el archivo
$ diff -u UltimoTramo.razor.orig UltimoTramo.razor
--- /tmp/UltimoTramo.razor.orig	2026-12-09 09:47:55.071127943 +0000
+++ src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor	2026-12-09 09:47:55.075128100 +0000
@@ -27,6 +27,11 @@
         : ultimo is null ? "Todavía no recordás ningún tramo."
         : $"El último que consultaste: {ultimo}.";
 
+    protected override async Task OnInitializedAsync()
+    {
+        modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./js/ultimo-tramo.js");
+    }
+
     protected override async Task OnAfterRenderAsync(bool primeraVez)
     {
         if (!primeraVez) return;

$ dotnet build src/EJ-N4.18.Tramos.Panel -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.62
[salida: 0]
$ dotnet run --project src/EJ-N4.18.Tramos.Panel --no-build --launch-profile http &
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5256/ultimo-tramo
500
$ kill %1
--- registro del panel ---
Using launch settings from src/EJ-N4.18.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5256'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5256
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: JavaScript interop calls cannot be issued at this time. This is because the component is being statically rendered. When prerendering is enabled, JavaScript interop calls can only be performed during the OnAfterRenderAsync lifecycle method.
         at Microsoft.AspNetCore.Components.Server.Circuits.RemoteJSRuntime.BeginInvokeJS(JSInvocationInfo& invocationInfo)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, JSCallType callType, CancellationToken cancellationToken, Object[] args)
         at Microsoft.JSInterop.JSRuntime.InvokeAsync[TValue](Int64 targetInstanceId, String identifier, JSCallType callType, Object[] args)
         at Tramos.Panel.Components.Pages.UltimoTramo.OnInitializedAsync() in /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor:line 32
         at Microsoft.AspNetCore.Components.ComponentBase.RunInitAndSetParametersAsync()
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.SetDirectParameters(ParameterView parameters)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InitializeNewComponentFrame(DiffContext& diffContext, Int32 frameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InitializeNewSubtree(DiffContext& diffContext, Int32 frameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.InsertNewFrame(DiffContext& diffContext, Int32 newFrameIndex)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.AppendDiffEntriesForRange(DiffContext& diffContext, Int32 oldStartIndex, Int32 oldEndIndexExcl, Int32 newStartIndex, Int32 newEndIndexExcl)
         at Microsoft.AspNetCore.Components.RenderTree.RenderTreeDiffBuilder.ComputeDiff(Renderer renderer, RenderBatchBuilder batchBuilder, Int32 componentId, ArrayRange`1 oldTree, ArrayRange`1 newTree)
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.RenderIntoBatch(RenderBatchBuilder batchBuilder, RenderFragment renderFragment, Exception& renderFragmentException)
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.ProcessRenderQueue()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.ProcessRenderQueue()
         at Microsoft.AspNetCore.Components.ComponentBase.StateHasChanged()
         at Microsoft.AspNetCore.Components.ComponentBase.CallOnParametersSetAsync()
         at Microsoft.AspNetCore.Components.ComponentBase.RunInitAndSetParametersAsync()
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.SetDirectParameters(ParameterView parameters)
         at Microsoft.AspNetCore.Components.RenderTree.Renderer.RenderRootComponentAsync(Int32 componentId, ParameterView initialParameters)
         at Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure.StaticHtmlRenderer.BeginRenderingComponent(IComponent component, ParameterView initialParameters)
         at Microsoft.AspNetCore.Components.Endpoints.EndpointHtmlRenderer.RenderEndpointComponent(HttpContext httpContext, Type rootComponentType, ParameterView parameters, Boolean waitForQuiescence)
         at Microsoft.AspNetCore.Components.Endpoints.RazorComponentEndpointInvoker.RenderComponentCore(HttpContext context)
         at Microsoft.AspNetCore.Components.Endpoints.RazorComponentEndpointInvoker.RenderComponentCore(HttpContext context)
         at Microsoft.AspNetCore.Components.Rendering.RendererSynchronizationContext.<>c.<<InvokeAsync>b__10_0>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Builder.ServerRazorComponentsEndpointConventionBuilderExtensions.<>c__DisplayClass1_1.<<AddInteractiveServerRenderMode>b__1>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddlewareImpl.Invoke(HttpContext context)
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
$ cp /tmp/UltimoTramo.razor.orig src/EJ-N4.18.Tramos.Panel/Components/Pages/UltimoTramo.razor
$ dotnet build src/EJ-N4.18.Tramos.Panel -v q -nologo

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.51
[salida: 0]
```

## 5. En el navegador

El panel levantado como en el paso 3, pero escuchando en todas las interfaces (`--urls http://0.0.0.0:5256`), y abierto en Chromium 151.0.7922.34, el de la imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, manejado con Playwright 1.62.1 desde otro contenedor. El recorrido es el del `README.md`: abrir `/ultimo-tramo`, esperar a que «Recordar» se habilite (el módulo ya está importado), escribir `RN99990040`, tocar «Recordar» y recargar. La lista de pedidos es la que muestra la pestaña «Red» de las herramientas del navegador (F12), leída con los eventos de Playwright; `localStorage` es lo que muestra «Almacenamiento».

```text
Pedidos de la primera carga, en orden (ms desde el goto):
      2 ms  GET /ultimo-tramo
     38 ms  GET /app.z4z4fil66m.css
     38 ms  GET /Tramos.Panel.fdhriharor.styles.css
     38 ms  GET /Components/Layout/ReconnectModal.cyz5k529gx.razor.js
     38 ms  GET /_framework/blazor.web.xmryko9e6j.js
     71 ms  GET /_blazor/initializers
     81 ms  POST /_blazor/negotiate
     90 ms  WebSocket /_blazor
    187 ms  GET /js/ultimo-tramo.vqetzeaf1n.js
#recordado antes: «Todavía no recordás ningún tramo.»
localStorage['tramos.ultimo'] = "RN99990040"
#recordado después de «Recordar»: «El último que consultaste: RN99990040.»
Después de recargar: #recordado = «El último que consultaste: RN99990040.»; localStorage = "RN99990040"
Pedidos de la recarga, en orden:
    377 ms  GET /ultimo-tramo
    411 ms  GET /app.z4z4fil66m.css
    411 ms  GET /Tramos.Panel.fdhriharor.styles.css
    412 ms  GET /Components/Layout/ReconnectModal.cyz5k529gx.razor.js
    412 ms  GET /_framework/blazor.web.xmryko9e6j.js
    418 ms  GET /_blazor/initializers
    421 ms  POST /_blazor/negotiate
    441 ms  WebSocket /_blazor
    450 ms  GET /js/ultimo-tramo.vqetzeaf1n.js
```

El módulo se pide último, después de abrirse el circuito (`WebSocket /_blazor`), con la huella del mapa de importación del paso 3. «Recordar» deja la clave `tramos.ultimo` en `localStorage`, y el código sigue ahí al recargar: la página lo lee del navegador en el primer render.

## 6. La demo tus: corte a mitad de un trozo

Lo que T-N13.8.4 cita de la demo de tus del mismo repositorio que `Home.razor`: `Guides/Media-File/Tus-Service/Demos/` de `hdcm-dev/Lab-Documentos`, en el commit `19fa5b9`, con su `scripts/probar.sh`. El caso que importa es «corte a mitad de un trozo»: un `PATCH` de 6.000.000 bytes, a 300 kB/s, cortado a los 4 s (`curl` sale con 28), deja `Upload-Offset` en 1245184, que no es múltiplo de 1 MiB. El `PATCH` con el resto da 204, y la descarga tiene la misma huella sha256. El cliente .NET corta después de 2 trozos, retoma con `HEAD` y termina con la misma huella. Es el protocolo tus del lado del servidor y de un cliente de consola: **no es la app**.

- **Fecha:** 2026-12-20, 10:08 (hora de Argentina; 13:08 UTC, como la muestra la fila registrada). **rc 0**, «== FALLAS: 0», 36 OK. tusdotnet 2.12.0.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. 2 CPU y 4 GB.

**Las órdenes del lector** (las del README de la demo: `scripts/probar.sh`, desde la carpeta de la demo, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.404`):

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git && git -C Lab-Documentos checkout -q 19fa5b9
cd Lab-Documentos/Guides/Media-File/Tus-Service/Demos
docker run --rm -v "$PWD":/demo -w /demo --user "$(id -u):$(id -g)" -e HOME=/tmp \
  mcr.microsoft.com/dotnet/sdk:10.0.404 bash scripts/probar.sh
```

**Diferencias entre la corrida y las órdenes del lector.**

- **El SDK:** la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y no la 10.0.404 que piden el README de la demo (L25 y L26) y su `Dockerfile` (L2). Compiló sin advertencias ni errores; el aviso «verifying workloads» es del SDK.
- **La carpeta:** la demo se extrajo del commit `19fa5b9` con `git archive` a una carpeta de trabajo, en lugar de un clon.
- **El contenedor** corrió con un nombre propio de la corrida, con 2 CPU y 4 GB, sin publicar puertos: el servicio escucha dentro del contenedor, en el puerto 5080, y `probar.sh` le habla desde ahí.

**Salida completa.**

```text
== compilar
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.02
== levantar
== criterios
OK    OPTIONS sin credenciales anuncia Tus-Version (1.0.0)
OK    OPTIONS sin credenciales responde (204)
OK    POST sin credenciales (401)
OK    POST sin metadatos (400)
OK    POST con filename pero sin filetype (400)
OK    POST con extensión no permitida (400)
OK    POST más grande que el tope (413)
OK    POST válido devuelve Location (/archivos/b8e5d3f6d0ec49a4a3d0ed3eb162c872)
OK    PATCH con offset equivocado (409)
OK    PATCH del primer trozo (204)
OK    HEAD informa lo recibido (5)
OK    GET de una suba incompleta (409)
OK    registrar una suba incompleta (409)
OK    GET de descarga sin credenciales (401)
OK    GET devuelve el contenido completo (abcdefghij)
OK    registrar la suba completa (201)
OK    registrar otra vez no duplica (200)
OK    Documento es la ruta relativa (descargas/b8e5d3f6d0ec49a4a3d0ed3eb162c872)
OK    GET con ..%2F en el id (ASP.NET Core no decodifica %2F dentro del tramo) (404)
OK    registrar una suba que no existe (404)
OK    documento OpenAPI (200)
OK    interfaz de Scalar (siguiendo la redirección) (200)
OK    página Blazor
== corte a mitad de un trozo
OK    POST de 6000000 bytes (/archivos/50845eb234e249cbad92f56c45a59461)
      curl cortó el PATCH con código de salida 28 (28 = tiempo agotado)
      offset después del corte: 1245184
OK    el corte deja un offset intermedio que no es múltiplo de 1048576 (1245184)
OK    PATCH con el resto desde el offset 1245184 (204)
OK    la descarga tras el corte tiene la misma huella sha256 (9b3cead0f1673c8d819f17d202f58967e4b740a0c76d272ec0f61c2ede35610e)
== borrado por tus deshabilitado
OK    DELETE de una suba completa y registrada no la borra (vino 404)
OK    la suba sigue descargable después del DELETE (200)
== filetype y traversal
OK    POST con filetype inválido (400)
OK    existe en disco una suba con id x-b8e5d3f6d0ec49a4a3d0ed3eb162c872
OK    GET con un id con caracteres no permitidos y archivo existente (404)
OK    GET con un id alfanumérico que no es un GUID (404)
OK    GET con un GUID válido que no existe (404)
== doble registro concurrente
      códigos de los dos registros: 200 y 201
OK    dos registros simultáneos del mismo idSuba dejan una sola fila (1)
== cliente .NET con corte y retoma
creada: http://127.0.0.1:5080/archivos/838d7bedbbb748bbbe2f45111c148413 (6754388 bytes)
corte simulado después de 2 trozos
HEAD después del corte: Upload-Offset=2097152 de 6754388
HEAD al terminar: Upload-Offset=6754388
registro: 201 y repetido: 200
fila: {"id":3,"documento":"descargas/838d7bedbbb748bbbe2f45111c148413","nombre":"prueba.txt","tipo":"text/plain","bytes":6754388,"descripcion":"desde la consola","fechaAlta":"2026-12-20T13:08:23.0408567+00:00","usuarioAlta":"demo"}
sha256 original=D1E1BAB6972EC8B6054734A06F4C01479E985302E2CCBED811BD7534D92C5E7F
sha256 bajado  =D1E1BAB6972EC8B6054734A06F4C01479E985302E2CCBED811BD7534D92C5E7F
RESULTADO: OK, mismo contenido
OK    cliente .NET: corte, retoma y misma huella
== registro del servidor (últimas líneas)
      AuthenticationScheme: ClaveDemo was challenged.
info: Tus[0]
      Suba completa 50845eb234e249cbad92f56c45a59461
info: Tus[0]
      Suba completa 838d7bedbbb748bbbe2f45111c148413
== tusdotnet: 2.12.0
== FALLAS: 0
```
