# EJ-N4.18 · Salida

Un módulo JavaScript aislado (`wwwroot/js/ultimo-tramo.js`) que la página `/ultimo-tramo` importa en el primer render, usa y libera en `DisposeAsync`, sobre el esqueleto del panel (Panel → Contracts). El ejemplo existente que se cita, `Home.razor` de la demo de tus (`hdcm-dev/Lab-Documentos` en `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`), no se volvió a correr: se cita por su revisión.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:27:43 a 06:48 (hora de Argentina; 09:27:43 a 09:48 UTC, como la muestra el contenedor).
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
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel/EJ-N4.18.Tramos.Panel.csproj (in 2.22 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Contracts/EJ-N4.18.Tramos.Contracts.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/EJ-N4.18.Tramos.Panel.Tests.csproj (in 5.33 sec).
  EJ-N4.18.Tramos.Contracts -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.18.Tramos.Panel -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/src/EJ-N4.18.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.18.Tramos.Panel.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.18-Modulo-JS-Aislado/tests/EJ-N4.18.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.95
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
  Passed Al_descartar_la_pagina_libera_el_modulo [242 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose


  Passed Con_el_circuito_cerrado_liberar_no_rompe_la_pagina [7 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.dispose → JSDisconnectedException


  Passed Importa_el_modulo_despues_del_primer_render_una_sola_vez [49 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)


  Passed Recordar_le_pide_al_modulo_que_guarde_el_codigo [7 ms]
  Standard Output Messages:
   JS ← import(./js/ultimo-tramo.js)
   JS ← modulo.leer(tramos.ultimo)
   JS ← modulo.guardar(tramos.ultimo, RN99990040)



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 0.9119 Seconds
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
    "./js/ultimo-tramo.js": "./js/ultimo-tramo.zn5iyrx0gt.js"
  }
}</script>
    <title>Último tramo consultado</title></head>

<body><!--Blazor:{"type":"server","prerenderId":"bcab4f3e85c44323a533ebf8e9096fb1","key":{"locationHash":"1EFC40BE5315F67875161E87DC4195DB53A5F5F766ECC6D6B2193A4AEA1DDFCF:0","formattedComponentKey":""},"sequence":0,"descriptor":"CfDJ8Nq/4dHaprtHukoGWbuTR4ACquLaoSjrVQMtpyMU0TmNMa8ANo0lePVP6/geGE\u002B9QsSb8LKTYlqtYNtXnj/7eXU6bAToON7UHwdyNNAlBK8U8BasTOzz8S/24MGPLcwVvUJpSB6OcsMHXcMOOhR5qhWQDEQxp8WTujLCXt6SgU/fi65ii8R3ta0glOeQRU8HjPfJVuMTvdRVIT5t4xJiX6HM8sUuNdyZphRnPQ2lWu63oXIxJYRRzGD7VtIZCb1/DPuCgBXSHxuyO2\u002BUCLkFWZ0GDnKhYmCIoNTDZXGgY95P9GKbuy8V4L0SYo3Vq8Qw/MBRcK3tuxIJkj96JynM42BxkLw63kWmrAxH2rDi\u002BNdldwN6CYJVnzU4Ap1fu1rs67S3I7bBEmpjDmFp6YOlhj1O15oRkyHhT5YQw2j2AyoYe86f/erfkPEFdr0iTYiMAItISsjjDYnUVeW301h\u002B5X\u002BL0GnaWm7ZuZGxzkQ3JJKMElQ9mHUykmNmnKsv3VSnvpU9jl50q/HrfcWkAkDkrLlPeiuWjGgW7ZYp6w/7rf\u002BY"}-->

<h1>Último tramo consultado</h1>
<p>El panel recuerda, en este navegador, el último tramo que consultaste. El dato no viaja al servidor.</p>

<p id="recordado">Cargando&#x2026;</p>

<label>Código del tramo <input id="codigo" value="" /></label>
<button id="recordar" disabled>Recordar</button>
<button id="olvidar" disabled>Olvidar</button><!--Blazor:{"prerenderId":"bcab4f3e85c44323a533ebf8e9096fb1"}-->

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
    <script src="_framework/blazor.web.xmryko9e6j.js"></script></body></html><!--Blazor-Server-Component-State:CfDJ8Nq/4dHaprtHukoGWbuTR4BA5RDFYxcvLSaQbq38BXbP2fyag3Rrr91hsRfyjeFvbRLB1M2kxVsYvw0k8Rz1GitjDrtI0ZVerjvAr9fauXWHdCmWpK7S2la1Q3jHJ56C+jNsTM0/P9kfrDx19kO9umf0CUQGwAbveUiayjwctq/g+aWrQS9nPpBrw7xso+Ou+WUsXCeyBfQfa+BO/nALVTdyQz2exYJOJHTqW/Dn5TZns5tqIEV8ww/ZxkDg/6BJ4XcPKn8aGgvitA7gXHus1+ph6QthC59JJ6EqmcqvV7o8yAhhziIfSLp4+LxxE9Gq8efu35o4JeW4y/AqjOyf6XZUsCSxxAcFDlMEGAaTDiY8+BdUjIGF8Av14jZliGQwuNTsVUufYClPgE8mQ5r1WRUN7ZDuwDpwXuWwspaLu9oq+7vE3ubrM8dA4/crO2riXAaPTbSC62JFxeaUvsVLyRskuBQjIb8/zDHw3bAWnUurcJbjr//rjKwDm5o93F5xPrev/76maTWM2X2em0Bs+TQ2B/5v+yAnA7PvCALsaKtQx9PT1XesIPOoPH/0+S1O+6KBZVZ6nybE0AyzX2hTZPTmGxDW5xfu30cf5i+2J6Sg2L7Iwj2BAl1AqpljcDbHhxC5MVwacm/UQG1Mykp6dEd5gH6cjqMDJh/SJHSorN5LhX7i4sYDDbMBUnv/LePbtiAxYcLITHIwmlTbaFqcXdZ9pJdbBlIZdc9CFrkpe8jB2weTe74P5Z2KbPQHRBJdSoWkmMPRYFn588mq08QCp0LcFMLaE7ZMykBCRUxtuLHjikKb/2szbLj8Dx+bYbmSW8MGsK7b7z9UDwnyRJT2rT19iFr+esLG31urLc0B55FFaMSP/5aHYKtjWd8GCD0+bWKV0CO77mTSGSXhxjSVzCMii2dS/YHYCW6/TvL2CPaMosmzwn9u0AK67jKcGLjLsfL0HdzjXkshuqMQVIDTYfymNF/SM5BLHAGYSn7imkUqiO9E+pe5f4w7w2M3iNM5J9kypUAFsT1QdEiLHZfbaylQ1A1hizict9EYMS53xcOF0Oy7WmLKKhVI4UNqiJ6a+b/NnepmmVpQ7uOFqRviLTqP/kpB9yqjqD0lF7J5TlV+4STiN1nDZ90G33ykYSzbAg==-->
$ curl -s http://localhost:5256/ultimo-tramo | grep -c "ultimo-tramo.js"
1
$ curl -s -D - -o /dev/null http://localhost:5256/js/ultimo-tramo.js
HTTP/1.1 200 OK
Content-Length: 582
Content-Type: text/javascript
Date: Wed, 09 Dec 2026 09:27:57 GMT
Server: Kestrel
Accept-Ranges: bytes
Cache-Control: no-cache
ETag: "L6t4t4Oi2RUVTww4VUsBVa2aty2YWIgbJx5xmPf6/EY="
Last-Modified: Wed, 09 Dec 2026 09:27:43 GMT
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
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {d1e1bfda-a6da-47bb-ba4a-0659bb934780} may be persisted to storage in unencrypted form.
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

## 5. En el navegador: SIN VERIFICAR

Lo que pasa con un navegador de verdad no se capturó: la imagen del SDK no trae navegador. Queda SIN VERIFICAR, pendiente de corrida: que la página cargue el módulo después de abrir el circuito (pestaña «Red»), que «Recordar» deje la clave `tramos.ultimo` en `localStorage` y que el código siga ahí al recargar. El paso 3 muestra el lado del servidor y las pruebas del paso 2, el lado C# de la interop, sin ejecutar el archivo `.js`.
