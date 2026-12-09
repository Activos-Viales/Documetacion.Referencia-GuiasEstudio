# EJ-N4.4 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09. Con el SDK, de 10:20:43 a 10:20:55 (hora de Argentina; 13:20:43 a 13:20:55 UTC, la primera y la última línea de la salida). En un navegador, de 10:25:40 a 10:30:25 (la parte de EJ-N4.4 del registro de la corrida).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el que fija `global.json`; el runtime es el 10.0.14) y, para el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34, sin interfaz).
- **Cómo se abre el contenedor del SDK** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Dónde:** sobre una copia del repo dentro del contenedor (`/tmp/f`). El paso 7 publica el panel en una carpeta de trabajo montada en `/g7`, que después usa el contenedor del navegador.
- **Red:** sólo para el restore de NuGet y, en el contenedor del navegador, para bajar `playwright-core@1.62.1` de npm. El panel escucha sólo en `127.0.0.1`, dentro de cada contenedor.
- **El navegador:** el mismo guion que recorre EJ-N4.19, en `../EJ-N4.19-Cascaron-Panel/capturas/` (`navegador.sh`, `navegador.mjs` y el registro completo, `navegador.txt`). Corre el panel publicado, lo abre en Chromium, y para cortar el circuito congela el proceso del servidor (`SIGSTOP`/`SIGCONT`) o lo detiene y lo vuelve a arrancar.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version` | 0 | 10.0.403 |
| 2 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 3 | `dotnet test` | 0 | 4 pruebas en verde (las de EJ-N4.1) |
| 4 | `curl /tramos` | 0 | el HTML trae el `<script … type="module">` del aviso y **1** elemento `id="components-reconnect-modal"`, con `role="status"`, `aria-live="polite"` y `data-estado="oculto"`; el texto del estado «reconectando» es «Se perdió la conexión con el servidor. Estamos reconectando.»; el módulo figura en el mapa de importación con su nombre con huella (`AvisoDeReconexion.an811hf2px.razor.js`) |
| 5 | el módulo JS y `blazor.web.js` | 0 | el módulo: HTTP 200, `text/javascript`. `blazor.web.js`: HTTP 200, `text/javascript`, 200645 bytes; **trae** `components-reconnect-modal`, `components-reconnect-state-changed` y `components-seconds-to-next-attempt` (una vez cada uno) y los siete estados entre comillas: `show`, `hide`, `retrying`, `failed`, `rejected`, `paused` y `resume-failed` |
| 6 | quién usa el aviso | 1 y 0 | ningún `IJSRuntime` ni `IJSObjectReference` en el panel (rc 1: sin coincidencias); `AvisoDeReconexion` aparece sólo en `App.razor` y en el propio componente |
| 7 | `dotnet publish` | 0 | para la corrida en navegador |
| N | En un navegador | 1 | 4 comprobaciones OK; el estado `failed` no llegó en 4 minutos (abajo) |

## Lo que sirve a quien escribe

- **El aviso viaja en el HTML, oculto** (paso 4), y el módulo JS se carga solo, sin C# (pasos 4 y 6). El nombre del módulo lleva una huella, que pone `@Assets[…]`.
- **El contrato está en `blazor.web.js`** (paso 5): el id que busca, el evento que publica y los estados.
- **En el navegador, con el circuito abierto** (bloque 1): el aviso no se ve (`display: none`) y un clic en «Sumar un tramo de prueba» viaja por el circuito: la página pasa a «Hay 4 tramos».
- **El aviso al cortar el circuito** (bloque 2): con el servidor congelado, a los 30 s llegan `show` y enseguida `retrying`; el aviso aparece abajo (`display: flex`) y queda en «reintentando». El árbol de accesibilidad lo expone como `status` con su texto. Si el lector de pantalla lo anuncia no se midió.
- **Volver al mismo circuito conserva la página** (bloque 2): al reanudar el servidor llega `hide`, el aviso se oculta y la página sigue con 4 tramos.
- **Volver a otro proceso no la conserva** (bloque 3): con el servidor detenido, un clic en «Sumar» no cambia nada; al arrancarlo otra vez llega `rejected`, el módulo recarga la página y vuelve a «Hay 3 tramos». Lo que había en la memoria del circuito se perdió: por eso el aviso no promete que lo escrito siga ahí.
- **El estado `failed` no llegó** (bloque 4): con el servidor detenido, `retrying` se repitió más o menos una vez por segundo durante cuatro minutos (al final, el aviso decía «en 28 segundos») y el estado `failed`, con el botón «Reintentar la conexión», no apareció. Cuántos intentos hace Blazor antes de rendirse no se midió.
- **Lo que se ve, distinto de lo que dice el HTML:** el texto con el contador se pinta sin espacios alrededor del número, «Volvemos a intentar en0segundos» (captura `capturas/n4.4-1-reconectando.png`), aunque el HTML trae los espacios. La causa probable es el `display: inline-flex` del `.razor.css` en cada texto, que deja el número como un elemento aparte; no se probó otra regla.
- **`resume-failed`** está en `blazor.web.js`, pero el módulo lo pasa a «reconectando» (`ESTADOS[estado] ?? "reconectando"`); en esta corrida no se publicó.
- **El registro del panel** trae los avisos de siempre (Data Protection en el contenedor y el puerto HTTPS).

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin (UTC).

```text
inicio: 2026-12-09T13:20:43Z

### 1. El SDK
$ dotnet --version
10.0.403
[rc=0]


### 2. Compila la solución
$ dotnet build EJ-N4.4-Aviso-De-Reconexion.slnx
  Determining projects to restore...
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel/EJ-N4.4.Tramos.Panel.csproj (in 189 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Contracts/EJ-N4.4.Tramos.Contracts.csproj (in 2 ms).
  Restored /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/EJ-N4.4.Tramos.Panel.Tests.csproj (in 246 ms).
  EJ-N4.4.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.4.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.4.Tramos.Panel.Tests -> /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.34
[rc=0]


### 3. Las pruebas de la página y de la fila (bUnit, sin navegador)
$ dotnet test EJ-N4.4-Aviso-De-Reconexion.slnx --no-build
Test run for /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/tests/EJ-N4.4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4, Duration: 403 ms - Tramos.Panel.Tests.dll (net10.0)
[rc=0]


### 4. Corre: el aviso llega en la página, oculto, con el id que busca el framework
$ dotnet run --project src/EJ-N4.4.Tramos.Panel --no-build --urls http://127.0.0.1:5084 > /tmp/panel.log 2>&1 &
[rc=0]

$ curl -s http://127.0.0.1:5084/tramos | grep -E 'AvisoDeReconexion|components-reconnect-modal|data-visible-en="reconectando"' | sed 's/^ *//'
"./Components/Shared/AvisoDeReconexion.razor.js": "./Components/Shared/AvisoDeReconexion.an811hf2px.razor.js",
<script src="Components/Shared/AvisoDeReconexion.an811hf2px.razor.js" type="module" b-9jpax13lzq></script>
<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite" data-estado="oculto" data-nosnippet b-9jpax13lzq><span data-visible-en="reconectando" b-9jpax13lzq>
[rc=0]

$ curl -s http://127.0.0.1:5084/tramos | grep -c 'id="components-reconnect-modal"'
1
[rc=0]

$ curl -s http://127.0.0.1:5084/tramos | grep -A1 'data-visible-en="reconectando"' | sed 's/^ *//'
<div id="components-reconnect-modal" class="aviso-reconexion" role="status" aria-live="polite" data-estado="oculto" data-nosnippet b-9jpax13lzq><span data-visible-en="reconectando" b-9jpax13lzq>
Se perdió la conexión con el servidor. Estamos reconectando.
[rc=0]

### 5. El módulo JS se sirve aparte; se busca en blazor.web.js el id, el evento y los estados que usa el aviso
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

$ kill 1302; sleep 1
[rc=0]

$ cat /tmp/panel.log
Using launch settings from src/EJ-N4.4.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5084'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5084
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

### 6. Ningún código C# llama al módulo JS del aviso
$ grep -rn 'IJSRuntime\|IJSObjectReference' src/EJ-N4.4.Tramos.Panel --include=*.cs --include=*.razor
[rc=1]

$ grep -rln 'AvisoDeReconexion' src/EJ-N4.4.Tramos.Panel --include=*.cs --include=*.razor --include=*.js
src/EJ-N4.4.Tramos.Panel/Components/Shared/AvisoDeReconexion.razor
src/EJ-N4.4.Tramos.Panel/Components/App.razor
[rc=0]

### 7. Se publica el panel para la corrida en navegador
$ dotnet publish src/EJ-N4.4.Tramos.Panel -o /g7/out/pub/ej-n4.4 2>&1 | tail -3
  EJ-N4.4.Tramos.Contracts -> /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
  EJ-N4.4.Tramos.Panel -> /tmp/f/Ejemplos/01-Clean/EJ-N4.4-Aviso-De-Reconexion/src/EJ-N4.4.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
  EJ-N4.4.Tramos.Panel -> /g7/out/pub/ej-n4.4/
[rc=0]

fin: 2026-12-09T13:20:55Z
```

## En un navegador

Con el panel publicado en el paso 7, en el contenedor `mcr.microsoft.com/playwright:v1.62.1-noble`, con 2 CPU (la orden y el guion, en `../EJ-N4.19-Cascaron-Panel/SALIDA.md`, «En un navegador»). El panel corre en `http://127.0.0.1:5084`. Cada línea lleva el tiempo desde el arranque del guion; las que empiezan con «evento» son los avisos de `components-reconnect-state-changed`, tomados en la página. Las comprobaciones llevan `OK`; la del bloque 4 terminó por tiempo.

| Captura | Qué muestra |
| --- | --- |
| `capturas/n4.4-1-reconectando.png` | el servidor congelado: el aviso abajo, en «reintentando», con la página intacta |
| `capturas/n4.4-2-servidor-detenido.png` | el servidor detenido: el aviso, antes del regreso y la recarga |

Lo que sigue es la parte de EJ-N4.4 del registro, tal cual, salvo las líneas repetidas del bloque 4, que se marcan donde se acortaron.

```text
[  25.7 s] ==== EJ-N4.4: el aviso de reconexión, en http://127.0.0.1:5084 ====
[  26.3 s] --- 1. /tramos con el circuito abierto: el aviso oculto y un clic que viaja por el circuito
[  26.4 s]   la página se cargó (load): http://127.0.0.1:5084/tramos
[  27.2 s] {"data-estado":"oculto","display":"none","visible":[],"resumen":"Hay 3 tramos. Todavía no cambió nada."}
[  27.2 s] OK    con el circuito abierto el aviso no se ve
[  28.1 s] clic en «Sumar un tramo de prueba»: Hay 4 tramos. Se sumó RN99990040. | filas: 4
[  28.1 s] OK    el clic cambia el dato y la página se vuelve a pintar
[  28.1 s] --- 2. El servidor se congela (SIGSTOP) y vuelve (SIGCONT): el mismo circuito
[  28.1 s] servidor congelado
[  58.3 s]   evento components-reconnect-state-changed: show
[  58.3 s]   evento components-reconnect-state-changed: retrying
[  58.4 s] aviso: {"data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 0 segundos."],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
[  58.4 s] OK    el aviso aparece abajo, con el texto de su estado
[  58.4 s] árbol de accesibilidad del aviso:
- status: La reconexión falló. Volvemos a intentar en 0 segundos.
[  61.5 s] servidor reanudado
[  61.6 s]   evento components-reconnect-state-changed: hide
[  62.4 s] aviso: {"data-estado":"oculto","display":"none","visible":[],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
[  62.4 s] OK    al volver al mismo circuito, lo que había en la página sigue (4 tramos)
[  62.4 s] --- 3. El servidor se detiene y vuelve a arrancar: otro proceso, sin el circuito
[  63.8 s]   evento components-reconnect-state-changed: show
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s]   evento components-reconnect-state-changed: retrying
[  63.8 s] servidor detenido
[  64.8 s]   evento components-reconnect-state-changed: retrying
[  66.4 s]   evento components-reconnect-state-changed: retrying
[  66.4 s] aviso: {"data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 3 segundos."],"resumen":"Hay 4 tramos. Se sumó RN99990040."}
[  66.8 s]   evento components-reconnect-state-changed: retrying
[  67.3 s] después de un clic en «Sumar» durante el corte: Hay 4 tramos. Se sumó RN99990040.
[  67.8 s]   evento components-reconnect-state-changed: retrying
[  68.6 s] servidor arrancado otra vez
[  69.1 s]   evento components-reconnect-state-changed: retrying
[  69.2 s]   evento components-reconnect-state-changed: rejected
[  69.2 s]   la página se cargó (load): http://127.0.0.1:5084/tramos
[  70.7 s] aviso: {"data-estado":"oculto","display":"none","visible":[],"resumen":"Hay 3 tramos. Todavía no cambió nada."}
[  70.7 s] resumen después del regreso: Hay 3 tramos. Todavía no cambió nada.
[  70.7 s] --- 4. El servidor no vuelve: el estado de falla y el botón
[  70.7 s]   evento components-reconnect-state-changed: show
[  70.7 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s]   evento components-reconnect-state-changed: retrying
[  70.8 s] servidor detenido
[  71.8 s]   evento components-reconnect-state-changed: retrying
[  72.8 s]   evento components-reconnect-state-changed: retrying
[  73.8 s]   evento components-reconnect-state-changed: retrying
[  74.8 s]   evento components-reconnect-state-changed: retrying
[  77.6 s]   evento components-reconnect-state-changed: retrying
[  77.6 s]   evento components-reconnect-state-changed: retrying
[… 235 líneas más, todas «evento components-reconnect-state-changed: retrying», una por segundo; están en el registro completo …]
[ 307.5 s]   evento components-reconnect-state-changed: retrying
[ 308.5 s]   evento components-reconnect-state-changed: retrying
[ 308.5 s]   evento components-reconnect-state-changed: retrying
[ 309.5 s]   evento components-reconnect-state-changed: retrying
[ 310.5 s]   evento components-reconnect-state-changed: retrying
[ 310.8 s] el estado «fallo» no llegó: no se cumplió en 240000 ms: () => document.getElementById('components-reconnect-modal').dataset.estado === 'fallo'
[ 310.8 s] aviso: {"data-estado":"reintentando","display":"flex","visible":["La reconexión falló. Volvemos a intentar en 28 segundos."],"resumen":"Hay 3 tramos. Todavía no cambió nada."}
[ 311.0 s] fallas: 3
[código de salida: 1]
fin: 2026-12-09T13:30:27Z
```
