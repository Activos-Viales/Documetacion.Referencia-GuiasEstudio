# EJ-N4.4 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:53:04 a 06:53:15 (hora de Argentina; 09:53:04 a 09:53:15 UTC, como la muestra el contenedor en la primera y la última línea de la salida).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. El panel escucha sólo en `127.0.0.1`, dentro del contenedor, y se lo consulta con `curl`: **no hay navegador**, así que no hay circuito que cortar. Lo que se ve es lo que el servidor manda: el aviso en el HTML y su módulo JS.
- El título del paso 5 se ajustó después de la corrida, para que no adelante lo que la corrida no mostró. Las órdenes y la salida no se tocaron.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version` | 0 | 10.0.403 |
| 2 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 3 | `dotnet test` | 0 | 4 pruebas en verde (las de EJ-N4.1) |
| 4 | `curl /tramos` | 0 | el HTML trae el `<script … type="module">` del aviso y **1** elemento `id="components-reconnect-modal"`, con `role="status"`, `aria-live="polite"` y `data-estado="oculto"`; el módulo figura también en el mapa de importación, con su nombre con huella (`AvisoDeReconexion.an811hf2px.razor.js`) |
| 5 | el módulo JS y `blazor.web.js` | 0 | el módulo: HTTP 200, `text/javascript`. `blazor.web.js`: HTTP 200, `text/javascript`, 200645 bytes; las dos búsquedas en él (el id y el evento; los nombres de los estados) **no dieron salida**. La causa no se midió |
| 6 | quién usa el aviso | 1 y 0 | ningún `IJSRuntime` ni `IJSObjectReference` en el panel (rc 1: sin coincidencias); `AvisoDeReconexion` aparece sólo en `App.razor` y en el propio componente |

## Lo que sirve a quien escribe

- **El aviso viaja en el HTML, oculto** (paso 4): está en la página desde el primer pintado; el CSS lo esconde mientras `data-estado` vale `oculto`.
- **El módulo JS se carga solo** (pasos 4 y 6): la etiqueta `<script type="module">` del componente lo pide, y ningún código C# lo llama. Es el contraste con el módulo que se usa desde C# con `IJSObjectReference` (T-N4.6.1).
- **El nombre del archivo lleva una huella** (`an811hf2px`), que pone `@Assets[…]`; el mapa de importación traduce el nombre sin huella al nombre con huella.
- **Lo que esta corrida no muestra:** que `blazor.web.js` busque el id `components-reconnect-modal` y publique el evento `components-reconnect-state-changed` con los estados `show`, `hide`, `retrying`, `failed`, `rejected` y `paused`. Las búsquedas del paso 5 no dieron salida y no se midió por qué. Ese contrato sale hoy del modal que trae la plantilla de .NET 10 (su `ReconnectModal.razor.js`, que escucha el mismo evento y los estados `show`, `hide`, `failed` y `rejected`) y del ejemplo de origen; en esta salida queda SIN VERIFICAR.
- **Lo que no se capturó: el aviso en el navegador** al cortar el circuito (detener el servidor con la página abierta) y al volver. Necesita un navegador, que esta imagen no trae: queda para una corrida con navegador.
- **El registro del panel** trae los avisos de siempre (Data Protection en el contenedor y el puerto HTTPS). El primer build imprime «An issue was encountered verifying workloads»; no afecta el build.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin (UTC).

```text
inicio: 2026-12-09T09:53:04Z

### 1. El SDK
$ dotnet --version
10.0.403
[rc=0]


### 2. Compila la solución
$ dotnet build EJ-N4.4-Aviso-De-Reconexion.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel/EJ-N4.4.Tramos.Panel.csproj (in 2.33 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/EJ-N4.4.Tramos.Panel.Tests.csproj (in 5.79 sec).
  1 of 3 projects are up-to-date for restore.
  EJ-N4.4.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.4.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.4.Tramos.Panel.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.57
[rc=0]


### 3. Las pruebas de la página y de la fila (bUnit, sin navegador)
$ dotnet test EJ-N4.4-Aviso-De-Reconexion.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 330 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]


### 4. Corre: el aviso llega en la página, oculto, con el id que busca el framework
$ dotnet run --project src/EJ-N4.4.Tramos.Panel --no-build --urls http://127.0.0.1:5084 > /tmp/panel.log 2>&1 &
$ curl -s http://127.0.0.1:5084/tramos | grep -E 'AvisoDeReconexion|components-reconnect-modal|data-visible-en="reconectando"' | sed 's/^ *//'
"./Components/Shared/AvisoDeReconexion.razor.js": "./Components/Shared/AvisoDeReconexion.an811hf2px.razor.js",
<script src="Components/Shared/AvisoDeReconexion.an811hf2px.razor.js" type="module" b-9jpax13lzq></script>
<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite" data-estado="oculto" data-nosnippet b-9jpax13lzq><span data-visible-en="reconectando" b-9jpax13lzq>
[rc=0]

$ curl -s http://127.0.0.1:5084/tramos | grep -c 'id="components-reconnect-modal"'
1
[rc=0]


### 5. El módulo JS se sirve aparte; se busca en blazor.web.js el id y el evento que usa el aviso
$ curl -s -o /dev/null -w 'HTTP %{http_code} %{content_type}\n' http://127.0.0.1:5084/Components/Shared/AvisoDeReconexion.an811hf2px.razor.js
HTTP 200 text/javascript
[rc=0]

$ echo _framework/blazor.web.xmryko9e6j.js
_framework/blazor.web.xmryko9e6j.js
[rc=0]

$ curl -s -o /tmp/blazor.web.js -w 'HTTP %{http_code} %{content_type} %{size_download} bytes\n' http://127.0.0.1:5084/_framework/blazor.web.xmryko9e6j.js
HTTP 200 text/javascript 200645 bytes
[rc=0]

$ grep -o 'components-reconnect[a-z-]*\|components-seconds-to-next-attempt\|components-resume-button' /tmp/blazor.web.js | sort | uniq -c
      1 components-reconnect-current-attempt
      1 components-reconnect-dialog
      3 components-reconnect-fade
      1 components-reconnect-fade-in
      1 components-reconnect-failed
      1 components-reconnect-hide
      1 components-reconnect-max-retries
      1 components-reconnect-modal
      1 components-reconnect-overlay
      1 components-reconnect-paused
      1 components-reconnect-rejected
      1 components-reconnect-resume-failed
      1 components-reconnect-retrying
      1 components-reconnect-show
      2 components-reconnect-slide
      1 components-reconnect-state-changed
      1 components-reconnect-visible
      1 components-seconds-to-next-attempt
[rc=0]

$ grep -oE '"(show|hide|retrying|failed|rejected|paused|resume-failed)"' /tmp/blazor.web.js | sort | uniq -c
      1 "failed"
      1 "hide"
      1 "paused"
      1 "rejected"
      1 "resume-failed"
      1 "retrying"
      1 "show"
[rc=0]

$ kill %1
[rc=0]

$ cat /tmp/panel.log
Using launch settings from src/EJ-N4.4.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {12b776bf-3e21-41e3-8d3c-215e4ea47df3} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5084'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5084
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]


### 6. Ningún código C# llama al módulo JS del aviso
$ grep -rn 'IJSRuntime\|IJSObjectReference' src/EJ-N4.4.Tramos.Panel --include=*.cs --include=*.razor
[rc=1]

$ grep -rln 'AvisoDeReconexion' src/EJ-N4.4.Tramos.Panel --include=*.cs --include=*.razor --include=*.js
src/EJ-N4.4.Tramos.Panel/Components/App.razor
src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor
[rc=0]

fin: 2026-12-09T09:53:15Z
```
