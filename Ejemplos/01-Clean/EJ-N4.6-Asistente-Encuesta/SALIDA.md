# EJ-N4.6 · Salida

El asistente de pasos de la encuesta del laboratorio, en su revisión pública: la aplicación compila y corre, y para cada dirección se lee la primera respuesta del servidor (el HTML prerenderizado), que dice qué paso muestra.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:56:05 a 06:56:31 (hora de Argentina; 09:56:05 a 09:56:31 UTC, como la muestra el contenedor).
- **Código:** https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`, carpeta `src/MovilidadUrbana.Web` (sacada con `git archive`, sin cambios).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, SDK 10.0.403 (paso 0). El proyecto fija sus paquetes en su `.csproj` (EF Core Sqlite 10.0.11, Microsoft.Extensions.AI 10.11.0, OllamaSharp 5.5.0): no usa el `Directory.Packages.props` de este repo. La base es un archivo SQLite que la aplicación crea al arrancar (`datos/movilidad.db`); la corrida no define ninguna variable `OLLAMA_*` (la capa de IA del laboratorio; la encuesta no la usa).
- **Cómo se corrió** (desde el clon, en la revisión fijada):

```bash
docker run --rm -it -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor:
dotnet build
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://127.0.0.1:5090 &
curl -s http://127.0.0.1:5090/encuesta    # y /encuesta/3, /encuesta/2
```

- La misma corrida captura también EJ-N4.7 (pasos 6 a 12, en su `SALIDA.md`).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 2 | la aplicación arranca | — | responde a los 3 s |
| 3 | `/encuesta` | 0 | **200**. «Paso 1 de 3»; el paso 1 con `aria-current="step"`, los pasos 2 y 3 pendientes; sólo se dibuja el contenido del paso 1 (`data-testid="paso-1"`); «Anterior» sale `disabled` y «Siguiente» habilitado |
| 4 | `/encuesta/3`, sin haber pasado por el 1 | 0 | **200**, y muestra el **paso 1**, no el 3: la página no deja saltar pasos por la dirección |
| 5 | `/encuesta/2` | 0 | **200**, también el **paso 1** |
| 6 | el puerto publicado, desde el host (corrida aparte) | 0 / 56 | escuchando en `0.0.0.0:5090`: **200**; escuchando sólo en `127.0.0.1:5091`, aunque esté publicado: **sin respuesta** (`HTTP 000`, rc 56) |

## Lo que sirve a quien escribe

- **El paso está en la dirección, pero no manda.** `Encuesta.razor.cs`, `OnParametersSet`: el paso pedido se recorta entre 1 y 3 y después al «paso máximo alcanzado» mientras la página vive (`_pasoMaximoAlcanzado`). Una persona nueva que pide `/encuesta/3` ve el 1 (pasos 4 y 5). Es la diferencia con «una página por paso sin estado común»: cada paso depende de lo validado en el anterior.
- **Lo cargado es un solo modelo** (`_model`, un `EncuestaModel`) que comparten los tres `WizardStep`; el asistente sólo dibuja el paso vigente. Que lo cargado se conserva al volver un paso no se ve en el HTML del servidor (pide clics en el circuito): lo prueban las pruebas de punta a punta del laboratorio, `tests/MovilidadUrbana.E2ETests/EncuestaTests.cs`, que este ejemplo no corrió (piden un navegador). En este repo, EJ-N4.13 lo prueba con bUnit sobre su propio `Wizard`.
- «Paso 1 de 3» aparece dos veces: una en el anuncio para lectores de pantalla (`role="status"`, `aria-live="polite"`) y otra en el contador visible.
- **En curso, el laboratorio cambia el botón y muestra un spinner** (`Wizard.razor`, rama `Busy`: `<span class="mq-spinner">`). El sistema de diseño del panel pide lo contrario: el mismo botón deshabilitado, con el rótulo del acto, y sin spinner (EJ-N4.13). Esta corrida no llega al último paso, así que no muestra ninguno de los dos.
- El estilo es el del laboratorio (`mq-…`): es ejemplo del concepto, no del sistema de diseño del panel.

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos (la numeración es la de la corrida común con EJ-N4.7). La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T09:56:05+00:00
### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. La aplicación del laboratorio, en la revisión 1f02f40: compila
$ dotnet build 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.94
[rc=0]

### 2. La aplicación corre
listo a los 3 s

### 3. EJ-N4.6: /encuesta, el primer paso del asistente
$ curl -s -o /tmp/e1.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5090/encuesta
HTTP 200
[rc=0]
$ grep -oE '<li class="mq-paso[^>]*>|Paso [0-9] de [0-9]|data-testid="paso-[0-9]"|<button[^>]*data-testid="boton-(anterior|siguiente|finalizar)"[^>]*>' /tmp/e1.html
Paso 1 de 3
<li class="mq-paso mq-paso--actual" data-paso="1" aria-current="step">
<li class="mq-paso mq-paso--pendiente" data-paso="2">
<li class="mq-paso mq-paso--pendiente" data-paso="3">
Paso 1 de 3
data-testid="paso-1"
<button type="button" class="mq-btn mq-btn--secundario" data-testid="boton-anterior" disabled>
<button type="button" class="mq-btn mq-btn--primario" data-testid="boton-siguiente">
[rc=0]

### 4. EJ-N4.6: la dirección pide el paso 3 sin haber pasado por el 1
$ curl -s -o /tmp/e3.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5090/encuesta/3
HTTP 200
[rc=0]
$ grep -oE '<li class="mq-paso[^>]*>|Paso [0-9] de [0-9]|data-testid="paso-[0-9]"' /tmp/e3.html
Paso 1 de 3
<li class="mq-paso mq-paso--actual" data-paso="1" aria-current="step">
<li class="mq-paso mq-paso--pendiente" data-paso="2">
<li class="mq-paso mq-paso--pendiente" data-paso="3">
Paso 1 de 3
data-testid="paso-1"
[rc=0]

### 5. EJ-N4.6: la dirección pide el paso 2
$ curl -s -o /tmp/e2.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5090/encuesta/2
HTTP 200
[rc=0]
$ grep -oE 'Paso [0-9] de [0-9]|data-testid="paso-[0-9]"' /tmp/e2.html
Paso 1 de 3
Paso 1 de 3
data-testid="paso-1"
[rc=0]

2026-12-09T09:56:31+00:00
```

## Corrida que se sumó después (2026-12-09, 10:04 a 10:07, hora de Argentina)

### 6. Verla desde fuera del contenedor: el puerto publicado y la dirección de escucha

La misma revisión y la misma imagen (`dotnet --version` da 10.0.403), con el contenedor abierto publicando dos puertos. Adentro, la aplicación corre dos veces, cada una desde su propia copia de la carpeta (cada una crea su base SQLite): una escucha en todas las interfaces, la otra sólo en la interfaz interna del contenedor.

```bash
docker run --rm -it -p 5090:5090 -p 5091:5091 -v "$PWD":/lab -w /lab/src/MovilidadUrbana.Web \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
# dentro del contenedor, ya compilado (paso 1):
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://0.0.0.0:5090 &
# y, desde una copia de la carpeta:
ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/MovilidadUrbana.Web.dll --urls http://127.0.0.1:5091 &
```

Adentro del contenedor responden las dos:

```text
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5090/encuesta
HTTP 200
[rc=0]
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://127.0.0.1:5091/encuesta
HTTP 200
[rc=0]
```

Desde el host, en otra terminal (lo mismo que pide un navegador del host):

```text
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://localhost:5090/encuesta
HTTP 200
[rc=0]
$ curl -s -o /dev/null -w 'HTTP %{http_code}\n' http://localhost:5091/encuesta
HTTP 000
[rc=56]
```

Hacen falta las dos cosas: publicar el puerto y escuchar en todas las interfaces. Con `127.0.0.1`, el pedido que llega por el puerto publicado no encuentra a nadie escuchando, y la conexión se corta (rc 56 de `curl`: falla al recibir).
