# EJ-N1.21 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 09:59:58 a 10:00:23 (hora de Argentina; 12:59:58 a 13:00:23 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`; el runtime de ASP.NET Core es el 10.0.14.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base: los tramos viven en memoria mientras la app está levantada.
- **Cada versión** se levanta en segundo plano con `dotnet run` desde su carpeta, se le hacen los seis pedidos de `pedidos.sh` y se baja con Ctrl+C (`kill -INT`). Después de cada una se muestra su registro: lo que el host escribió al arrancar y al bajar.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.21-Arranque-Tres-Versiones.slnx` | 0 | 0 avisos, 0 errores (6 proyectos) |
| 2 | Versión 1, a mano y sin contenedor | 0 | 200 `[]`; 201 `RN99990040`; 422 «El código RN99990040 ya existe.»; 422 «La ruta RN1234 no existe.»; 422 por las progresivas; 200 con un tramo |
| 3 | Versión 2, con registros sueltos | 0 | lo mismo |
| 4 | Versión 3, por capa | 0 | lo mismo |
| 5 | `diff` de la salida de la versión 1 contra la 2 y contra la 3 | 0 y 0 | sin diferencias: las tres versiones responden lo mismo |
| 6 | Versión 2 con la variable de entorno `Rutas__Conocidas__3=RN1234` | 0 | el alta de `RN12340010` pasa de 422 a 201: la ruta se sumó sin tocar el código ni `appsettings.json` |

## Lo que sirve a quien escribe

- **El host arranca el servidor:** las cuatro corridas muestran las mismas líneas de `Microsoft.Hosting.Lifetime` («Now listening on», «Application started», «Hosting environment: Production», «Content root path») y, al recibir Ctrl+C, «Application is shutting down...». El entorno es Production porque nadie fijó `ASPNETCORE_ENVIRONMENT` y la carpeta no trae `launchSettings.json`.
- **El aviso de `HTTP_PORTS`** sale porque la imagen de Docker fija `HTTP_PORTS=8080`, y `--urls` lo reemplaza. Fuera de Docker no se corrió: SIN VERIFICAR si aparece.
- **La misma salida:** el paso 5 compara las tres salidas con `diff` y no hay diferencias. Lo que cambia entre versiones es sólo quién crea los objetos.
- **La configuración:** `appsettings.json` trae tres rutas; la variable `Rutas__Conocidas__3` (el `__` separa las secciones) suma una cuarta, y el alta de `RN12340010` se acepta. El paso 6 muestra que el arranque lee la configuración de más de una fuente y que una variable de entorno completa lo del archivo.
- **El código en minúsculas** (`rn99990050`) se pasa a mayúsculas antes de validarse; el rechazo de ese pedido es por las progresivas (31,5 a 31,5).

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Las líneas entre paréntesis las escribe el guion que esperó a que la app respondiera. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T12:59:58+00:00

### 0. Herramientas
$ dotnet --version
10.0.403
[rc=0]
$ dotnet --list-runtimes | grep AspNetCore
Microsoft.AspNetCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.AspNetCore.App]
[rc=0]
$ curl --version | head -1
curl 8.5.0 (x86_64-pc-linux-gnu) libcurl/8.5.0 OpenSSL/3.0.13 zlib/1.3 brotli/1.1.0 zstd/1.5.5 libidn2/2.3.7 libpsl/0.21.2 (+libidn2/2.3.7) libssh/0.10.6/openssl/zlib nghttp2/1.59.0 librtmp/2.3 OpenLDAP/2.6.10
[rc=0]

### 1. Compila
$ dotnet build EJ-N1.21-Arranque-Tres-Versiones.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V2.RegistrosSueltos/EJ-N1.21.V2.RegistrosSueltos.csproj (in 104 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V1.AMano/EJ-N1.21.V1.AMano.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.WebAPI/EJ-N1.21.V3.Tramos.WebAPI.csproj (in 35 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Application/EJ-N1.21.V3.Tramos.Application.csproj (in 1.85 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Infrastructure/EJ-N1.21.V3.Tramos.Infrastructure.csproj (in 1.67 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Domain/EJ-N1.21.V3.Tramos.Domain.csproj (in 2 ms).
  EJ-N1.21.V2.RegistrosSueltos -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V2.RegistrosSueltos/bin/Debug/net10.0/ArranqueRegistrosSueltos.dll
  EJ-N1.21.V1.AMano -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V1.AMano/bin/Debug/net10.0/ArranqueAMano.dll
  EJ-N1.21.V3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.21.V3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.21.V3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.21.V3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.36
[rc=0]

### 2. Versión 1: src/EJ-N1.21.V1.AMano
$ cd src/EJ-N1.21.V1.AMano && dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh | tee /tmp/v1.txt
GET /tramos  -> [] [200]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} [201]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"error":"El código RN99990040 ya existe."} [422]
POST /tramos {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} -> {"error":"La ruta RN1234 no existe."} [422]
POST /tramos {"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5} -> {"error":"La progresiva de destino tiene que ser mayor que la de origen."} [422]
GET /tramos  -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V1.AMano
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

### 3. Versión 2: src/EJ-N1.21.V2.RegistrosSueltos
$ cd src/EJ-N1.21.V2.RegistrosSueltos && dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh | tee /tmp/v2.txt
GET /tramos  -> [] [200]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} [201]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"error":"El código RN99990040 ya existe."} [422]
POST /tramos {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} -> {"error":"La ruta RN1234 no existe."} [422]
POST /tramos {"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5} -> {"error":"La progresiva de destino tiene que ser mayor que la de origen."} [422]
GET /tramos  -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V2.RegistrosSueltos
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

### 4. Versión 3: src/EJ-N1.21.V3.Tramos.WebAPI
$ cd src/EJ-N1.21.V3.Tramos.WebAPI && dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh | tee /tmp/v3.txt
GET /tramos  -> [] [200]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} [201]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"error":"El código RN99990040 ya existe."} [422]
POST /tramos {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} -> {"error":"La ruta RN1234 no existe."} [422]
POST /tramos {"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5} -> {"error":"La progresiva de destino tiene que ser mayor que la de origen."} [422]
GET /tramos  -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V3.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

### 5. Las tres versiones dan la misma salida
$ diff /tmp/v1.txt /tmp/v2.txt
[rc=0]
$ diff /tmp/v1.txt /tmp/v3.txt
[rc=0]

### 6. La configuración cambia sin tocar el código: una variable de entorno suma una ruta (versión 2)
$ cd src/EJ-N1.21.V2.RegistrosSueltos && Rutas__Conocidas__3=RN1234 dotnet run --no-build --urls http://localhost:5000 > /tmp/app.log 2>&1 &
(la app responde en http://localhost:5000)
$ ./pedidos.sh
GET /tramos  -> [] [200]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} [201]
POST /tramos {"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5} -> {"error":"El código RN99990040 ya existe."} [422]
POST /tramos {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} -> {"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5} [201]
POST /tramos {"codigo":"rn99990050","superficie":"NoPavimentada","desde":31.5,"hasta":31.5} -> {"error":"La progresiva de destino tiene que ser mayor que la de origen."} [422]
GET /tramos  -> [{"codigo":"RN99990040","superficie":"Pavimentada","desde":20,"hasta":31.5},{"codigo":"RN12340010","superficie":"NoPavimentada","desde":0,"hasta":5}] [200]
[rc=0]
$ kill -INT %1   # Ctrl+C: se baja la app
--- registro de la app (/tmp/app.log) ---
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5000'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.21-Arranque-Tres-Versiones/src/EJ-N1.21.V2.RegistrosSueltos
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
--- fin del registro ---

2026-12-09T13:00:23+00:00
```
