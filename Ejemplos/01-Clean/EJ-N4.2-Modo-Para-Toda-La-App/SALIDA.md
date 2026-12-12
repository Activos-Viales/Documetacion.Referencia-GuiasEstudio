# EJ-N4.2 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:11:21 a 06:11:53 (hora de Argentina; 09:11:21 a 09:11:53 UTC, como la muestra el contenedor en la primera y la última línea de la salida).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. El panel escucha sólo en `127.0.0.1`, dentro del contenedor, y se lo consulta con `curl`: **no hay navegador**, así que no se abre ningún circuito. Se cuentan las marcas `<!--Blazor:{"type":"server"…` que el servidor deja en el HTML para que el navegador abra el circuito.
- **Antes de cada consulta**, el guion espera a que el panel responda pidiendo `/` una vez. Por eso, en la falla 3, la excepción aparece dos veces en el registro: una por ese pedido y otra por `/tramos`.
- **Las fallas provocadas** cambian un archivo con `sed`, que se muestra como quedó; la copia de `/tmp` lo devuelve a su estado.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version` | 0 | 10.0.403 |
| 2 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 3 | `dotnet test` | 0 | 4 pruebas en verde (las de EJ-N4.1: la página no declara el modo, y bUnit la pinta igual) |
| 4 | `grep rendermode` y el panel corriendo | 0 | el modo aparece sólo en `App.razor` (L14 `HeadOutlet`, L18 `Routes`); `/` y `/tramos` traen **2** marcas cada una: una antes del `<title>` (la de `HeadOutlet`) y otra la de `Routes` |
| 5 | **Falla provocada 1:** `<Routes />` sin el modo | build 0 | `/` y `/tramos` traen **1** marca cada una: queda la de `HeadOutlet`; las páginas ya no llevan la suya |
| 6 | **Falla provocada 2:** la página vuelve a declarar `@rendermode InteractiveServer` | build 0 | `/tramos` da HTTP 200 y el registro no trae `fail:` ni excepciones |
| 7 | **Falla provocada 3:** `AddRazorComponents()` sin `.AddInteractiveServerComponents()` | build 0 | compila y arranca; `/tramos` da **500**: `System.InvalidOperationException: Unable to find a provider for the render mode: Microsoft.AspNetCore.Components.Server.InternalServerRenderMode. This generally means that a call to 'AddInteractiveWebAssemblyComponents' or 'AddInteractiveServerComponents' is missing.` |
| 8 | estado final: `build` y `test` | 0 | 0 avisos, 0 errores; 4 pruebas en verde |

## Lo que sirve a quien escribe

- **Una declaración para todas las páginas** (paso 4): ninguna página lleva `@rendermode` y las dos llegan marcadas. El modo baja de `Routes` a todo lo que contiene.
- **`Routes` es la que importa para las páginas** (paso 5): sin el modo en `Routes`, queda la marca de `HeadOutlet` y las páginas vuelven a pintarse una sola vez.
- **Declararlo dos veces no rompe nada** (paso 6), con el mismo modo: en esta corrida, ni error al compilar ni al pedir la página. Con otro modo no se probó.
- **Las dos mitades de `Program.cs`:** sin los servicios (falla 3 de este ejemplo) el mensaje habla del proveedor del modo; sin el punto de conexión (falla 2 de EJ-N4.1), de los endpoints. En los dos casos compila y arranca, y el error aparece al pedir una página interactiva.
- **El registro del panel** trae los tres avisos que no son del ejemplo (Data Protection en el contenedor y el puerto HTTPS), como EJ-N4.1. El primer build imprime «An issue was encountered verifying workloads»; no afecta el build.
- **Lo que no se capturó:** el comportamiento en el navegador (la navegación entre páginas con el circuito abierto). Necesita un navegador, que esta imagen no trae.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin (UTC).

```text
inicio: 2026-12-09T09:11:21Z

### 1. El SDK
$ dotnet --version
10.0.403
[rc=0]


### 2. Compila la solución
$ dotnet build EJ-N4.2-Modo-Para-Toda-La-App.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/src/EJ-N4.2.Tramos.Contracts/EJ-N4.2.Tramos.Contracts.csproj (in 51 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/src/EJ-N4.2.Tramos.Panel/EJ-N4.2.Tramos.Panel.csproj (in 2.29 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/tests/EJ-N4.2.Tramos.Panel.Tests/EJ-N4.2.Tramos.Panel.Tests.csproj (in 6.87 sec).
  EJ-N4.2.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/src/EJ-N4.2.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.2.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/src/EJ-N4.2.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.2.Tramos.Panel.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/tests/EJ-N4.2.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.95
[rc=0]


### 3. Las pruebas de la página y de la fila (bUnit, sin navegador)
$ dotnet test EJ-N4.2-Modo-Para-Toda-La-App.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/tests/EJ-N4.2.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 330 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]


### 4. Corre: las dos páginas llegan marcadas para el circuito, aunque ninguna declara el modo
$ grep -rn 'rendermode' src/EJ-N4.2.Tramos.Panel/Components
src/EJ-N4.2.Tramos.Panel/Components/Pages/ListaDeTramos.razor:5:   No declara @rendermode: lo hereda de Routes, que lo declara en App.razor para toda la
src/EJ-N4.2.Tramos.Panel/Components/Pages/Home.razor:9:@* Esta página tampoco declara @rendermode, y es interactiva igual: lo hereda de Routes. *@
src/EJ-N4.2.Tramos.Panel/Components/App.razor:14:    <HeadOutlet @rendermode="InteractiveServer" />
src/EJ-N4.2.Tramos.Panel/Components/App.razor:18:    <Routes @rendermode="InteractiveServer" />
[rc=0]

$ dotnet run --project src/EJ-N4.2.Tramos.Panel --no-build --urls http://127.0.0.1:5082 > /tmp/panel.log 2>&1 &
$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5082/tramos | grep -E '<title>|<h1>|id="resumen"|^HTTP'
    <!--Blazor:{"type":"server","prerenderId":"d4c53e9a22a0408887d4d1e6641d2208","key":{"locationHash":"77D12F14A8105320B1AAED6AE7E689DA0EC4483270A645E84079EAA0FFDF550D:17","formattedComponentKey":""},"sequence":0,"descriptor":"CfDJ8MhRKI2tzihAhe9pfWu5qyXqegyXbq1DFqmOWHVTzeXDsXL2vhhtHyDwGZ7ReH2KBTnpyNWjPu7RK85ob7fl3kHN5vG3EBPfg/3DjcrPERDzevtuqEbGOLYEhpbLxLYvmPszt6O3cca/VDSfIYVJM\u002BwfdNSuCAt2YkB85JQyeK8Zcs6P7nK5zkCldDzziGnfoxqn8zSIknortuGCfbriI\u002BENa6TZHEIQmnApnHs7x4uP95et8OT97HieIfztT2yIGIT3Afhulwfh0vCQLpJoiyyjDSguaOhALo/xrRYbAib/gtppLO/6EqQM1j3iWq75rofAyNMC2iX/IScCg7mF8996VVOvlQwZJWEtA2WjcMs1i1g35pKc19XSt7ybLO7TWnfkEKUmW4/vC28pE2b1DW5N/dPEus/0iPJdSNNqJStoPS/F/qQ8dL1sP8AhHUQZZSWjym77xbhsUd/qxUpo96qV7CpnreqnkKefT53iwnFXRQLycOE42jsojok\u002BsAok\u002Bv5syer4E2B5YXMAHjIqdSBJdCoFPAFDXPtcekRaDKMD7a8WXHqjT1Dn/Ue5cCh\u002BQ1hET1ToFi\u002BZ24n7OufIfM8="}--><title>Tramos</title><!--Blazor:{"prerenderId":"d4c53e9a22a0408887d4d1e6641d2208"}--></head>
<h1>Tramos</h1>
<p id="resumen">Hay 3 tramos. Todav&#xED;a no cambi&#xF3; nada.</p>
HTTP 200
[rc=0]

$ curl -s http://127.0.0.1:5082/ | grep -o '<!--Blazor:{"type":"server"' | wc -l
2
[rc=0]

$ curl -s http://127.0.0.1:5082/tramos | grep -o '<!--Blazor:{"type":"server"' | wc -l
2
[rc=0]

$ kill %1
[rc=0]

$ cat /tmp/panel.log
Using launch settings from src/EJ-N4.2.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {8d2851c8-cead-4028-85ef-697d6bb9ab25} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5082'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5082
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N4.2-Modo-Para-Toda-La-App/src/EJ-N4.2.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]


### 5. Falla provocada 1: Routes sin el modo (queda sólo en HeadOutlet)
$ sed -i 's|<Routes @rendermode="InteractiveServer" />|<Routes />|' src/EJ-N4.2.Tramos.Panel/Components/App.razor && grep -n 'Routes\|HeadOutlet @' src/EJ-N4.2.Tramos.Panel/Components/App.razor
12:    @* El modo se declara una vez, para toda la aplicación: en Routes, que contiene todas las
14:    <HeadOutlet @rendermode="InteractiveServer" />
18:    <Routes />
[rc=0]

$ dotnet build src/EJ-N4.2.Tramos.Panel 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:01.59
[rc=0]

$ dotnet run --project src/EJ-N4.2.Tramos.Panel --no-build --urls http://127.0.0.1:5082 > /tmp/panel.log 2>&1 &
$ curl -s http://127.0.0.1:5082/ | grep -o '<!--Blazor:{"type":"server"' | wc -l
1
[rc=0]

$ curl -s http://127.0.0.1:5082/tramos | grep -o '<!--Blazor:{"type":"server"' | wc -l
1
[rc=0]

$ kill %1
[rc=0]

$ cp /tmp/App.razor src/EJ-N4.2.Tramos.Panel/Components/App.razor
[rc=0]


### 6. Falla provocada 2: la página vuelve a declarar el modo, que ya hereda
$ sed -i '1a @rendermode InteractiveServer' src/EJ-N4.2.Tramos.Panel/Components/Pages/ListaDeTramos.razor && head -3 src/EJ-N4.2.Tramos.Panel/Components/Pages/ListaDeTramos.razor
@page "/tramos"
@rendermode InteractiveServer
@inject TramosEnMemoria Almacen
[rc=0]

$ dotnet build src/EJ-N4.2.Tramos.Panel 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:01.61
[rc=0]

$ dotnet run --project src/EJ-N4.2.Tramos.Panel --no-build --urls http://127.0.0.1:5082 > /tmp/panel.log 2>&1 &
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5082/tramos
HTTP 200
[rc=0]

$ kill %1
[rc=0]

$ grep -E 'fail:|Exception' /tmp/panel.log | head -6
[rc=0]

$ cp /tmp/ListaDeTramos.razor src/EJ-N4.2.Tramos.Panel/Components/Pages/ListaDeTramos.razor
[rc=0]


### 7. Falla provocada 3: Program.cs sin los servicios interactivos
$ sed -i 's/^builder.Services.AddRazorComponents()$/builder.Services.AddRazorComponents();/; /^    .AddInteractiveServerComponents();$/d' src/EJ-N4.2.Tramos.Panel/Program.cs && grep -n -A1 'AddRazorComponents' src/EJ-N4.2.Tramos.Panel/Program.cs
7:builder.Services.AddRazorComponents();
8-
[rc=0]

$ dotnet build src/EJ-N4.2.Tramos.Panel 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:00:01.52
[rc=0]

$ dotnet run --project src/EJ-N4.2.Tramos.Panel --no-build --urls http://127.0.0.1:5082 > /tmp/panel.log 2>&1 &
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5082/tramos
HTTP 500
[rc=0]

$ kill %1
[rc=0]

$ grep -E 'fail:|crit:|Exception' /tmp/panel.log | head -6
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      System.InvalidOperationException: Unable to find a provider for the render mode: Microsoft.AspNetCore.Components.Server.InternalServerRenderMode. This generally means that a call to 'AddInteractiveWebAssemblyComponents' or 'AddInteractiveServerComponents' is missing. For example, change builder.Services.AddRazorComponents() to builder.Services.AddRazorComponents().AddInteractiveServerComponents().
         at Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddlewareImpl.Invoke(HttpContext context)
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      System.InvalidOperationException: Unable to find a provider for the render mode: Microsoft.AspNetCore.Components.Server.InternalServerRenderMode. This generally means that a call to 'AddInteractiveWebAssemblyComponents' or 'AddInteractiveServerComponents' is missing. For example, change builder.Services.AddRazorComponents() to builder.Services.AddRazorComponents().AddInteractiveServerComponents().
         at Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddlewareImpl.Invoke(HttpContext context)
[rc=0]

$ cp /tmp/Program.cs src/EJ-N4.2.Tramos.Panel/Program.cs
[rc=0]


### 8. Estado final
$ dotnet build EJ-N4.2-Modo-Para-Toda-La-App.slnx 2>&1 | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.60
[rc=0]

$ dotnet test EJ-N4.2-Modo-Para-Toda-La-App.slnx --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 441 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]

fin: 2026-12-09T09:11:53Z
```
