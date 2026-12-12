# EJ-N4.1 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 05:46:09 a 05:46:37 (hora de Argentina; 08:46:09 a 08:46:37 UTC, como la muestra el contenedor en la primera y la última línea de la salida).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base ni API. El panel escucha sólo en `127.0.0.1`, dentro del contenedor, y se lo consulta con `curl`: **no hay navegador**, así que no se abre ningún circuito. Lo que se ve es lo que el servidor manda antes del circuito (el HTML pintado en el servidor, con la marca que el navegador usa para abrirlo) y la puerta por donde se abriría (`/_blazor/negotiate`).
- **Las fallas provocadas** cambian un archivo con `sed`, que se muestra como quedó; la copia de `/tmp` lo devuelve a su estado.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version` | 0 | 10.0.403 |
| 2 | `dotnet build` | 0 | `Contracts`, `Panel` y las pruebas; 0 avisos, 0 errores |
| 3 | `dotnet test` | 0 | 4 pruebas en verde (bUnit): la página muestra 3 tramos; «Sumar» la vuelve a pintar con 4; «Quitar» en una fila la deja en 2; la fila avisa el `Id` por evento |
| 4 | el panel corriendo: `curl /tramos`, `curl /` y `POST /_blazor/negotiate` | 0 | `/tramos`: HTTP 200, los 3 tramos pintados en el servidor y **1** marca `<!--Blazor:{"type":"server"…`; `/`: **0** marcas; `negotiate`: un `connectionId` y los transportes WebSockets, ServerSentEvents y LongPolling |
| 5 | **Falla provocada 1:** la página sin `@rendermode InteractiveServer` | build 0 | compila; `/tramos` da HTTP 200 con los mismos 3 tramos, pero **0** marcas: el servidor la pinta y no deja nada para abrir el circuito |
| 6 | **Falla provocada 2:** `MapRazorComponents<App>()` sin `.AddInteractiveServerRenderMode()` | build 0 | compila y arranca; `/` da 200 y `/tramos`, **500**: `System.InvalidOperationException: A component of type 'Tramos.Panel.Components.Pages.ListaDeTramos' has render mode 'InteractiveServerRenderMode', but the required endpoints are not mapped on the server.` |
| 7 | estado final: `build` y `test` | 0 | 0 avisos, 0 errores; 4 pruebas en verde |

## Lo que sirve a quien escribe

- **La marca es lo que cambia el modo** (pasos 4 y 5): con y sin `@rendermode`, el HTML trae los mismos tramos. La diferencia es la marca `<!--Blazor:{"type":"server"…` que el servidor deja al lado de la página interactiva; sin ella, el navegador no tiene nada que conectar.
- **La falla 2 aparece al pedir la página, no al compilar ni al arrancar** (paso 6): la inicio, que no es interactiva, sigue dando 200. El mensaje dice qué falta y dónde.
- **Lo que prueban las pruebas** (paso 3): bUnit pinta los componentes en memoria, sin navegador y sin circuito. Prueba que un clic cambia el dato y la tabla se vuelve a pintar, y que la fila avisa por evento; no prueba el viaje del clic por el circuito.
- **El registro del panel** (paso 4) trae tres avisos que no son del ejemplo: las claves de Data Protection en una carpeta del contenedor, sin cifrar, y `Failed to determine the https port for redirect`, porque se lo corrió sólo con HTTP. El primer build imprime «An issue was encountered verifying workloads»; no afecta el build.
- **Lo que no se capturó: lo que pasa en el navegador** cuando se hace clic con el circuito abierto, y cuando el circuito se corta. Necesita un navegador, que esta imagen no trae: queda para una corrida con navegador.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin (UTC).

```text
inicio: 2026-12-09T08:46:09Z

### 1. El SDK
$ dotnet --version
10.0.403
[rc=0]


### 2. Compila la solución
$ dotnet build EJ-N4.1-Pagina-Interactive-Server.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/src/EJ-N4.1.Tramos.Contracts/EJ-N4.1.Tramos.Contracts.csproj (in 64 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/src/EJ-N4.1.Tramos.Panel/EJ-N4.1.Tramos.Panel.csproj (in 1.98 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/tests/EJ-N4.1.Tramos.Panel.Tests/EJ-N4.1.Tramos.Panel.Tests.csproj (in 5.78 sec).
  EJ-N4.1.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/src/EJ-N4.1.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.1.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/src/EJ-N4.1.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.1.Tramos.Panel.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/tests/EJ-N4.1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.81
[rc=0]


### 3. Las pruebas de la página y de la fila (bUnit, sin navegador)
$ dotnet test EJ-N4.1-Pagina-Interactive-Server.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/tests/EJ-N4.1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 334 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]


### 4. Corre el panel: la página con ruta, pintada en el servidor, y la puerta del circuito
$ dotnet run --project src/EJ-N4.1.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &
$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5081/tramos | grep -E '<title>|<h1>|<td>RN|id="resumen"|^HTTP'
    <title>Tramos</title></head>
<h1>Tramos</h1>
<p id="resumen">Hay 3 tramos. Todav&#xED;a no cambi&#xF3; nada.</p>
    <tbody><tr><td>RN99990010</td>
    <td><button type="button" class="quitar">Quitar</button></td></tr><tr><td>RN99990020</td>
    <td><button type="button" class="quitar">Quitar</button></td></tr><tr><td>RN99990030</td>
HTTP 200
[rc=0]

$ curl -s http://127.0.0.1:5081/tramos | grep -o '<!--Blazor:{"type":"server"' | sort | uniq -c
      1 <!--Blazor:{"type":"server"
[rc=0]

$ curl -s http://127.0.0.1:5081/ | grep -c '<!--Blazor:{"type":"server"'
0
[rc=1]

$ curl -s -X POST 'http://127.0.0.1:5081/_blazor/negotiate?negotiateVersion=1' | head -c 300; echo
{"negotiateVersion":1,"connectionId":"7D4BEjMpbt71BAbFUVWO_w","connectionToken":"rUtHLXd8L33ehWzA82hC2g","availableTransports":[{"transport":"WebSockets","transferFormats":["Text","Binary"]},{"transport":"ServerSentEvents","transferFormats":["Text"]},{"transport":"LongPolling","transferFormats":["Te
[rc=0]

$ kill %1
[rc=0]

$ cat /tmp/panel.log
Using launch settings from src/EJ-N4.1.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {d1dad877-d014-47da-bcb1-b265724e7639} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5081'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5081
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N4.1-Pagina-Interactive-Server/src/EJ-N4.1.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]


### 5. Falla provocada 1: la página sin @rendermode
$ sed -i '/^@rendermode InteractiveServer/d' src/EJ-N4.1.Tramos.Panel/Components/Pages/ListaDeTramos.razor && head -3 src/EJ-N4.1.Tramos.Panel/Components/Pages/ListaDeTramos.razor
@page "/tramos"
@inject TramosEnMemoria Almacen

[rc=0]

$ dotnet build src/EJ-N4.1.Tramos.Panel 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:01.51
[rc=0]

$ dotnet run --project src/EJ-N4.1.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &
$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5081/tramos | grep -E '<title>|<td>RN|id="resumen"|^HTTP'
    <title>Tramos</title></head>
<p id="resumen">Hay 3 tramos. Todav&#xED;a no cambi&#xF3; nada.</p>
    <tbody><tr><td>RN99990010</td>
    <td><button type="button" class="quitar">Quitar</button></td></tr><tr><td>RN99990020</td>
    <td><button type="button" class="quitar">Quitar</button></td></tr><tr><td>RN99990030</td>
HTTP 200
[rc=0]

$ curl -s http://127.0.0.1:5081/tramos | grep -c '<!--Blazor:{"type":"server"'
0
[rc=1]

$ kill %1
[rc=0]

$ cp /tmp/ListaDeTramos.razor src/EJ-N4.1.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[rc=0]


### 6. Falla provocada 2: Program.cs sin el punto de conexión interactivo
$ sed -i 's/^app.MapRazorComponents<App>()$/app.MapRazorComponents<App>();/; /^    .AddInteractiveServerRenderMode();$/d' src/EJ-N4.1.Tramos.Panel/Program.cs && grep -n -A1 'MapRazorComponents' src/EJ-N4.1.Tramos.Panel/Program.cs
30:app.MapRazorComponents<App>();
31-
[rc=0]

$ dotnet build src/EJ-N4.1.Tramos.Panel 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:01.75
[rc=0]

$ dotnet run --project src/EJ-N4.1.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/
HTTP 200
[rc=0]

$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/tramos
HTTP 500
[rc=0]

$ kill %1
[rc=0]

$ grep -E 'fail:|Exception|rendermode|render mode' /tmp/panel.log | head -8
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      System.InvalidOperationException: A component of type 'Tramos.Panel.Components.Pages.ListaDeTramos' has render mode 'InteractiveServerRenderMode', but the required endpoints are not mapped on the server. When calling 'MapRazorComponents', add a call to 'AddInteractiveServerRenderMode'. For example, 'builder.MapRazorComponents<...>.AddInteractiveServerRenderMode()'
         at Microsoft.AspNetCore.Components.Rendering.ComponentState.RenderIntoBatch(RenderBatchBuilder batchBuilder, RenderFragment renderFragment, Exception& renderFragmentException)
         at Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddlewareImpl.Invoke(HttpContext context)
[rc=0]

$ cp /tmp/Program.cs src/EJ-N4.1.Tramos.Panel/Program.cs
[rc=0]


### 7. Estado final
$ dotnet build EJ-N4.1-Pagina-Interactive-Server.slnx 2>&1 | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.14
[rc=0]

$ dotnet test EJ-N4.1-Pagina-Interactive-Server.slnx --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 661 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

fin: 2026-12-09T08:46:37Z
```
