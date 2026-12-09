# EJ-N1.20 · Salida

El `Program.cs` de la API del tramo, comentado línea por línea, sobre la carpeta completa: EJ-N3.16 con los mismos proyectos, las mismas pruebas y las mismas 21 líneas de código en `Program.cs`. La corrida muestra que el código no cambió, que la solución da lo mismo que EJ-N3.16, qué atiende cada línea de la segunda mitad con la API levantada, y qué pasa al borrar o mover cada línea que los comentarios discuten.

## Qué se corrió

- **Fecha:** 2026-12-09, de 09:37:15 a 09:38:53 (hora de Argentina; 12:37:15 a 12:38:53 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403) y `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Digests leídos con `docker image inspect`.
- **Paquetes y herramienta:** los de EJ-N3.16, de `Directory.Packages.props` en la raíz del repo, y `dotnet-ef` 10.0.12 del manifiesto `.config/dotnet-tools.json`. Nada nuevo.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n1-20-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n1-20-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n1-20-pg   # al terminar
```

- **La API levantada** (pasos 6 a 13): desde su salida compilada, en segundo plano, con `--environment Development` y la dirección del perfil `http` de `launchSettings.json` (`http://localhost:5071`). Los pedidos van con `curl` desde el mismo contenedor, y la línea `Date:` se quita porque cambia en cada corrida. Al terminar cada caso, la API se detiene (`kill %1`) y se muestra su registro (`cat /tmp/api.log`). Las líneas entre paréntesis («responde a los 1 s», «el proceso terminó solo») las escribe la espera, no una orden.
- **Las bases:** las pruebas usan `tramos_pruebas` (Infrastructure) y `tramos_pruebas_api` (la API), y cada una la borra, la migra y siembra el conjunto de ejemplo del caso. La API levantada usa `tramos`, migrada en el paso 5 y vacía.
- **Las fallas provocadas** cambian una línea de `Program.cs` con `sed`. El `diff` muestra el cambio, y una orden `cp` lo deshace desde la copia guardada en `/tmp/Program.cs` antes del paso 1.
- **La comparación sin comentarios** (paso 2): `sed` quita de cada archivo lo que sigue a `//` y las líneas vacías; `diff` compara lo que queda.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet tool restore` y `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | los dos `Program.cs` sin comentarios | 0 | **iguales**. El comentado: 21 líneas de código y 64 de comentario, 100 en total; el de EJ-N3.16, 35 |
| 3 | `dotnet test --filter "Category!=Base"` | 0 | 74 en verde, sin base: 45 en Domain, 10 en Application, 17 en Infrastructure y 2 en WebAPI. Los mismos números que EJ-N3.16 |
| 4 | `dotnet test`, con base | 0 | 112 en verde: 45, 10, 34 y 23. Los mismos números que EJ-N3.16 |
| 5 | `dotnet ef database update` | 0 | crea `tramos` y aplica `Inicial` y `Bacheos` |
| 6 | la API levantada | 0 | `GET /capas` **200** con las cuatro capas. El alta, **422** «La ruta RN9999 no existe.» (la base de la aplicación no tiene rutas). `GET /api/tramos/{Id vacío}` **404**, `DELETE` **405** con `Allow: GET`, y `GET /no-existe` **404**: los tres con `application/problem+json`. En el registro, el SQL de las dos consultas |
| 7 | sin `ConnectionStrings__Tramos` | 0 | **arranca.** `GET /capas` **200**; el alta, **500** con un ProblemDetails sin detalles; en el registro, `InvalidOperationException: Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).` |
| 8 | **Falla provocada:** sin `AddScoped<AltaDeTramoHandler>()` | **1** | compila y **arranca**. El alta y la consulta por Id, **500**; en el registro, `Unable to resolve service for type 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler' while attempting to activate 'Tramos.WebAPI.Controllers.TramosController'.` Pruebas de la API: **20 de 23 en rojo**; pasan las 2 sin base y la del 405. El pedido sin un dato obligatorio también da 500 y no 400 |
| 9 | **Falla provocada:** ese registro, después de `builder.Build()` | **134** | compila y **no arranca** (rc 134): `The service collection cannot be modified because it is read-only.`, en la línea movida (`Program.cs:line 66`) |
| 10 | **Falla provocada:** sin `AddProblemDetails()` | **134** | compila y **no arranca** (rc 134): `An error occurred when configuring the exception handler middleware. Either the 'ExceptionHandlingPath' or the 'ExceptionHandler' property must be set in 'UseExceptionHandler()'…`, desde `app.Run()` (`Program.cs:line 99`). `curl` no se conecta (rc 1) |
| 11 | **Falla provocada:** sin `UseStatusCodePages()` | 0 | `GET /no-existe` **404** y `DELETE` **405**, los dos con `Content-Length: 0`. `GET /api/tramos/{Id vacío}` sigue en **404** con `application/problem+json`: ese cuerpo lo escribe el controlador |
| 12 | **Falla provocada:** sin `MapControllers()` | **1** | compila y **arranca**. `GET /capas` **200**; el alta y la consulta por Id, **404**. Pruebas de la API: **20 de 23 en rojo** (el 405 también da 404); pasan las 2 sin base y la que espera un 404 |
| 13 | `MapControllers()` justo después de `builder.Build()`, antes de los `Use…` | 0 | nada cambia: `GET /no-existe` **404** y `DELETE` **405** con `application/problem+json`; pruebas de la API, **23 de 23 en verde** |
| 14 | Estado final: `cmp` con la copia guardada y `dotnet test` | 0 | `Program.cs` igual al del paso 1; 112 en verde: 10, 45, 34 y 23 |

El rc de la tabla es el de la orden que decide el resultado: en 8 y 12, `dotnet test`; en 9 y 10, el de la API, que termina sola.

## Lo que sirve a quien escribe

- **Comentar no cambia el programa** (paso 2): sin comentarios, el `Program.cs` es el de EJ-N3.16 línea por línea, y las pruebas dan los mismos números (pasos 3, 4 y 14).
- **Tres momentos distintos para el mismo tipo de error, medidos.** Un registro que falta para un controlador no se ve al compilar ni al arrancar: sale con el primer pedido (paso 8). Un registro después de `Build()` se ve al arrancar, en esa línea (paso 9). Una pieza de la segunda mitad que necesita algo de la primera se ve al arrancar, desde `app.Run()` (paso 10). Contraste: en EJ-N1.22 lo que pide un endpoint de Minimal API sí se revisa al arrancar.
- **El paso 8 rompe más que el alta:** `TramosController` pide en su constructor el alta, la consulta por Id y la consulta de tramos, así que sin una de ellas no se puede armar, y falla toda acción, la consulta y el 400 de validación incluidos. Lo que no pasa por el controlador (`/capas`) y el 405 siguen bien.
- **De dónde sale cada cuerpo de error** (pasos 6 y 11): el 404 de un tramo que no existe lo escribe el controlador; el 404 de una dirección que no existe y el 405, `UseStatusCodePages()`; el 500, `UseExceptionHandler()` con `AddProblemDetails()`. Sin `UseStatusCodePages()`, los dos primeros salen vacíos.
- **Un orden que importa y uno que no:** mover un registro después de `Build()` rompe el arranque (paso 9); mover `MapControllers()` antes de los `Use…` no cambia nada medible (paso 13).
- **Sin `MapControllers()`** (paso 12) pasa lo que midió EJ-N3.3 con su propio `Program.cs`: todo `/api/tramos` da 404 y pasa la prueba que esperaba un 404. Aquí se suma que el endpoint de Minimal API (`/capas`) sigue respondiendo.
- **El 500 no muestra detalles** (pasos 7 y 8): el cuerpo trae `type`, `title`, `status` y `traceId`; la excepción, con su pila, queda sólo en el registro.
- Ruido que no es del ejemplo: `warn: … Overriding HTTP_PORTS '8080'` sale porque el contenedor trae el puerto 8080 configurado (no lo pone ninguna orden de esta corrida) y la orden pasa `--urls`. El `fail: … An error occurred using the connection to database 'tramos'` del paso 5 es la herramienta que prueba la base antes de crearla. Los `traceId`, los Guid y los tiempos cambian en cada corrida. En los pasos 9 y 10 la API termina con rc 134 (aborta por la excepción sin capturar) y deja un archivo `core.<n>` en su carpeta de salida (`bin/Debug/net10.0`); no se versiona.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base; la última, la hora de fin.

```text
2026-12-09T12:37:15+00:00
base lista a los 0 s

### 1. La solución compila, con el Program.cs comentado
$ dotnet --version
10.0.403
[rc=0]

$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]

$ dotnet build EJ-N1.20-Program-Comentado.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/EJ-N1.20.Tramos.Infrastructure.csproj (in 1.41 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Panel/EJ-N1.20.Tramos.Panel.csproj (in 1.41 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/EJ-N1.20.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/EJ-N1.20.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/EJ-N1.20.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/EJ-N1.20.Tramos.Infrastructure.Tests.csproj (in 2.98 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/EJ-N1.20.Tramos.WebAPI.Tests.csproj (in 2.99 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/EJ-N1.20.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/EJ-N1.20.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/EJ-N1.20.Tramos.WebAPI.csproj (in 7.78 sec).
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.20.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.20.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.20.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:21.18
[rc=0]


### 2. El código es el de EJ-N3.16: sin los comentarios, los dos Program.cs son iguales
$ diff <(sed -e 's@[[:space:]]*//.*$@@' -e '/^[[:space:]]*$/d' ../EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/Program.cs) <(sed -e 's@[[:space:]]*//.*$@@' -e '/^[[:space:]]*$/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs)
[rc=0]

$ sed -e 's@[[:space:]]*//.*$@@' -e '/^[[:space:]]*$/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs | wc -l; grep -c '^[[:space:]]*//' src/EJ-N1.20.Tramos.WebAPI/Program.cs; wc -l < ../EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/Program.cs; wc -l < src/EJ-N1.20.Tramos.WebAPI/Program.cs
21
64
35
100
[rc=0]


### 3. Las pruebas que no piden base
$ dotnet test EJ-N1.20-Program-Comentado.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 96 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 90 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 794 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]


### 4. Todas las pruebas, con base: las mismas de EJ-N3.16
$ dotnet test EJ-N1.20-Program-Comentado.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 64 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 28 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 4 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]


### 5. La base de la aplicación: las dos migraciones
$ dotnet ef database update --project src/EJ-N1.20.Tramos.Infrastructure --startup-project src/EJ-N1.20.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (25ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209052518_Inicial'.
Applying migration '20261209052518_Inicial'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Rutas" (
          "Codigo" character varying(6) NOT NULL,
          "Nombre" character varying(100) NOT NULL,
          "ZonaId" integer NOT NULL,
          CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
          CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Tramos" (
          "Id" uuid NOT NULL,
          "Codigo" character varying(10),
          "Superficie" integer NOT NULL,
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
          CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
          CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209052518_Inicial', '10.0.12');
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209054648_Bacheos'.
Applying migration '20261209054648_Bacheos'.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Bacheos" (
          "Id" uuid NOT NULL,
          "TramoId" uuid NOT NULL,
          "ProgresivaKm" numeric(9,3) NOT NULL,
          "AreaM2" numeric(7,2) NOT NULL,
          "Estado" integer NOT NULL,
          CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
          CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209054648_Bacheos', '10.0.12');
Done.
[rc=0]


### 6. La API levantada: lo que atiende cada línea de la segunda mitad
$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i http://localhost:5071/capas | grep -v -i '^date:'
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

["Domain","Application","Infrastructure","Contracts"]
[rc=0]

$ curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | grep -v -i '^date:'
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN9999 no existe.","traceId":"00-710e55095f3966aefc6babec480e03cf-3f5e342a5df09b82-00"}
[rc=0]

$ curl -s -i http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-e2abd5c514e5d3df10d48ab6ed49c611-9f2056745df9e1d2-00"}
[rc=0]

$ curl -s -i -X DELETE http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
Server: Kestrel
Allow: GET
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-128b11b7a7acea592dfb4e5422c3ac7f-111cd870f2cfb759-00"}
[rc=0]

$ curl -s -i http://localhost:5071/no-existe | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-48c1d390b38e8f8d07b326fe3a2c398c-46aad5f9f85c0916-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (38ms) [Parameters=[@codigoDeRuta='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (4ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]


### 7. Sin la cadena de conexión: arranca, y el error sale con el primer pedido que usa la base
$ printenv ConnectionStrings__Tramos
[rc=1]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i http://localhost:5071/capas | grep -v -i '^date:'
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

["Domain","Application","Infrastructure","Contracts"]
[rc=0]

$ curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | grep -v -i '^date:'
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-3b9f38f6b6610f9345da2ae888c7f2db-99b41d3f2afb037e-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).
         at Tramos.Infrastructure.DependencyInjection.<>c__DisplayClass0_0.<AddInfrastructure>b__0(DbContextOptionsBuilder opciones) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/DependencyInjection.cs:line 23
         at Microsoft.Extensions.DependencyInjection.EntityFrameworkServiceCollectionExtensions.<>c__DisplayClass1_0`2.<AddDbContext>b__0(IServiceProvider _, DbContextOptionsBuilder b)
         at Microsoft.EntityFrameworkCore.Infrastructure.Internal.DbContextOptionsConfiguration`1.Configure(IServiceProvider serviceProvider, DbContextOptionsBuilder optionsBuilder)
         at Microsoft.Extensions.DependencyInjection.EntityFrameworkServiceCollectionExtensions.CreateDbContextOptions[TContext](IServiceProvider applicationServiceProvider)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitCache(ServiceCallSite callSite, RuntimeResolverContext context, ServiceProviderEngineScope serviceProviderEngine, RuntimeResolverLock lockType)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitConstructor(ConstructorCallSite constructorCallSite, RuntimeResolverContext context)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitCache(ServiceCallSite callSite, RuntimeResolverContext context, ServiceProviderEngineScope serviceProviderEngine, RuntimeResolverLock lockType)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitConstructor(ConstructorCallSite constructorCallSite, RuntimeResolverContext context)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitCache(ServiceCallSite callSite, RuntimeResolverContext context, ServiceProviderEngineScope serviceProviderEngine, RuntimeResolverLock lockType)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitConstructor(ConstructorCallSite constructorCallSite, RuntimeResolverContext context)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteRuntimeResolver.VisitCache(ServiceCallSite callSite, RuntimeResolverContext context, ServiceProviderEngineScope serviceProviderEngine, RuntimeResolverLock lockType)
         at Microsoft.Extensions.DependencyInjection.ServiceLookup.DynamicServiceProviderEngine.<>c__DisplayClass2_0.<RealizeService>b__0(ServiceProviderEngineScope scope)
         at lambda_method11(Closure, IServiceProvider, Object[])
         at Microsoft.AspNetCore.Mvc.Controllers.ControllerFactoryProvider.<>c__DisplayClass6_0.<CreateControllerFactory>g__CreateController|0(ControllerContext controllerContext)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.Next(State& next, Scope& scope, Object& state, Boolean& isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.InvokeInnerFilterAsync()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeFilterPipelineAsync>g__Awaited|20_0(ResourceInvoker invoker, Task lastTask, State next, Scope scope, Object state, Boolean isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl.<Invoke>g__Awaited|10_0(ExceptionHandlerMiddlewareImpl middleware, HttpContext context, Task task)
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]


### 8. Falla provocada: sin registrar el caso de uso del alta
$ sed -i '/^builder.Services.AddScoped<AltaDeTramoHandler>();/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
56d55
< builder.Services.AddScoped<AltaDeTramoHandler>();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.74
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | grep -v -i '^date:'
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-5a732374839b7d1eb966b9f056db1f3c-cfe5e1cf3f4be567-00"}
[rc=0]

$ curl -s -i http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-d3b81db52c0a746ab74b459dd69e3573-bc69cfa50f02df43-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Unable to resolve service for type 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler' while attempting to activate 'Tramos.WebAPI.Controllers.TramosController'.
         at Microsoft.Extensions.DependencyInjection.ActivatorUtilities.ThrowHelperUnableToResolveService(Type type, Type requiredBy)
         at lambda_method11(Closure, IServiceProvider, Object[])
         at Microsoft.AspNetCore.Mvc.Controllers.ControllerFactoryProvider.<>c__DisplayClass6_0.<CreateControllerFactory>g__CreateController|0(ControllerContext controllerContext)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.Next(State& next, Scope& scope, Object& state, Boolean& isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.InvokeInnerFilterAsync()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeFilterPipelineAsync>g__Awaited|20_0(ResourceInvoker invoker, Task lastTask, State next, Scope scope, Object state, Boolean isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl.<Invoke>g__Awaited|10_0(ExceptionHandlerMiddlewareImpl middleware, HttpContext context, Task task)
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      System.InvalidOperationException: Unable to resolve service for type 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler' while attempting to activate 'Tramos.WebAPI.Controllers.TramosController'.
         at Microsoft.Extensions.DependencyInjection.ActivatorUtilities.ThrowHelperUnableToResolveService(Type type, Type requiredBy)
         at lambda_method19(Closure, IServiceProvider, Object[])
         at Microsoft.AspNetCore.Mvc.Controllers.ControllerFactoryProvider.<>c__DisplayClass6_0.<CreateControllerFactory>g__CreateController|0(ControllerContext controllerContext)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.Next(State& next, Scope& scope, Object& state, Boolean& isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker.InvokeInnerFilterAsync()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeFilterPipelineAsync>g__Awaited|20_0(ResourceInvoker invoker, Task lastTask, State next, Scope scope, Object state, Boolean isCompleted)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Mvc.Infrastructure.ResourceInvoker.<InvokeAsync>g__Awaited|17_0(ResourceInvoker invoker, Task task, IDisposable scope)
         at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl.<Invoke>g__Awaited|10_0(ExceptionHandlerMiddlewareImpl middleware, HttpContext context, Task task)
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

$ dotnet test tests/EJ-N1.20.Tramos.WebAPI.Tests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.20.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8cd47dfa9cca87515d251ea5303ee70a-24682e5a1687c57a-00"}
 


  Failed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [145 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-4e4223ffe7de1b0f566192c1d78cf8f3-0ff3e824a7f97862-00"}
 


  Failed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [109 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-a0570340c907c942445690d5e51e9cf3-769d6c1d448a9e68-00"}
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-1c956a16885e4e8547e2863454be2286-c3ae0d3ac28c54a8-00"}
 


  Failed Falta_un_dato_400_sin_llegar_a_la_accion [83 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 128
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 128


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-21356356834351fb78d34a382a14173e-a496bcac6b4b3013-00"}
 


  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [60 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116


  Standard Output Messages:
 > GET /api/tramos?ruta=rn9999
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-196d18209c394b01385d461681489596-c0f76a66aef7c9d9-00"}
 


  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [50 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116


  Standard Output Messages:
 > GET /api/tramos?ruta=%20RN9999%20
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-c8114ea05bd134d73d0b31bf824e4df4-0efb1a8ce98ae0c9-00"}
 


  Failed Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [48 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-db386e8300f9c42b2182823fc3db167b-bb00526aca93b7fc-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [61 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-477e5b49d520513840a3daa509d43eb3-664cf1104df106d1-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [52 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-fd28ea50a34ef6d5196c1d9a38785109-97c2f58d2603cca9-00"}
 


  Failed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [87 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-dbe6f71938ab831bd5427148196ef215-f8d45510df80ae56-00"}
 


  Failed Un_cuerpo_que_no_es_JSON_400 [59 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 148
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 148


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-907bf8606b77659ad68c6d5c56c0b081-6c4a89465d841cc3-00"}
 


  Failed Un_id_que_no_existe_404 [60 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.NotFound))
  Expected: NotFound
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_id_que_no_existe_404() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 156
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_id_que_no_existe_404() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 156


  Standard Output Messages:
 > GET /api/tramos/00000000-0000-0000-0000-000000000000
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-ee9aa0ab84b19dc5e56daa41ed3b7d9d-1fd77b18b340cc44-00"}
 


  Failed Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [56 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-f3d764884369d66403aa197ccf9be93a-fe739fdf846559bf-00"}
 


  Failed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [67 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-2cc7107e7b4e9182476b6b39a23cf85a-ed87106e5abac2ca-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("Ripio") [60 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-b68a0e77a1d4a0794c1d6836acfaffb2-abde81c266303345-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("pavimentada") [72 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-2c31f08516d0335d6b9848c852333d8b-0f73b2bd94a749ac-00"}
 


  Failed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [71 ms]
  Error Message:
     Assert.That(alta, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 30
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 30


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-d134590760ec12ad0e3fb6ee60171729-f6f8bf428701247b-00"}
 


  Failed Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo [58 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 44


  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-c753f278e592e1d23654e5ae44817043-17607eb503f7ad8e-00"}
 


  Failed Sin_la_ruta_400 [63 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Sin_la_ruta_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 67
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Sin_la_ruta_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 67


  Standard Output Messages:
 > GET /api/tramos
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-cae77fdd7953d73970fa0c24a5b25a8d-c7399b861ba5a7a5-00"}
 


  Failed Una_ruta_sin_tramos_da_una_lista_vacia [48 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Una_ruta_sin_tramos_da_una_lista_vacia() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 58
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Una_ruta_sin_tramos_da_una_lista_vacia() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 58


  Standard Output Messages:
 > GET /api/tramos?ruta=RH0001
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-d4a0489013825226b252c38fedc43568-e2623b40accd86c1-00"}
 



Failed!  - Failed:    20, Passed:     3, Skipped:     0, Total:    23, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 9. Falla provocada: el mismo registro, después de builder.Build()
$ sed -i -e '/^builder.Services.AddScoped<AltaDeTramoHandler>();/d' -e '/^var app = builder.Build();/a builder.Services.AddScoped<AltaDeTramoHandler>();' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
56d55
< builder.Services.AddScoped<AltaDeTramoHandler>();
66a66
> builder.Services.AddScoped<AltaDeTramoHandler>();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.59
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(el proceso terminó solo, rc=134)

$ cat /tmp/api.log
Unhandled exception. System.InvalidOperationException: The service collection cannot be modified because it is read-only.
   at Microsoft.Extensions.DependencyInjection.ServiceCollection.ThrowReadOnlyException()
   at Microsoft.Extensions.DependencyInjection.ServiceCollection.System.Collections.Generic.ICollection<Microsoft.Extensions.DependencyInjection.ServiceDescriptor>.Add(ServiceDescriptor item)
   at Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddScoped(IServiceCollection services, Type serviceType, Type implementationType)
   at Program.<Main>$(String[] args) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/Program.cs:line 66
[rc=0]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 10. Falla provocada: sin AddProblemDetails
$ sed -i '/^builder.Services.AddProblemDetails();/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
44d43
< builder.Services.AddProblemDetails();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.61
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(el proceso terminó solo, rc=134)

$ curl -s -i http://localhost:5071/capas | grep -v -i '^date:'
[rc=1]

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
crit: Microsoft.AspNetCore.Hosting.Diagnostics[6]
      Application startup exception
      System.InvalidOperationException: An error occurred when configuring the exception handler middleware. Either the 'ExceptionHandlingPath' or the 'ExceptionHandler' property must be set in 'UseExceptionHandler()'. Alternatively, set one of the aforementioned properties in 'Startup.ConfigureServices' as follows: 'services.AddExceptionHandler(options => { ... });' or configure to generate a 'ProblemDetails' response in 'service.AddProblemDetails()'.
         at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl..ctor(RequestDelegate next, ILoggerFactory loggerFactory, IOptions`1 options, DiagnosticListener diagnosticListener, IEnumerable`1 exceptionHandlers, IMeterFactory meterFactory, IProblemDetailsService problemDetailsService)
         at Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.<>c__DisplayClass5_0.<SetExceptionHandlerMiddleware>b__0(RequestDelegate next)
         at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
         at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
         at Microsoft.AspNetCore.Hosting.GenericWebHostService.StartAsync(CancellationToken cancellationToken)
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      System.InvalidOperationException: An error occurred when configuring the exception handler middleware. Either the 'ExceptionHandlingPath' or the 'ExceptionHandler' property must be set in 'UseExceptionHandler()'. Alternatively, set one of the aforementioned properties in 'Startup.ConfigureServices' as follows: 'services.AddExceptionHandler(options => { ... });' or configure to generate a 'ProblemDetails' response in 'service.AddProblemDetails()'.
         at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl..ctor(RequestDelegate next, ILoggerFactory loggerFactory, IOptions`1 options, DiagnosticListener diagnosticListener, IEnumerable`1 exceptionHandlers, IMeterFactory meterFactory, IProblemDetailsService problemDetailsService)
         at Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.<>c__DisplayClass5_0.<SetExceptionHandlerMiddleware>b__0(RequestDelegate next)
         at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
         at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
         at Microsoft.AspNetCore.Hosting.GenericWebHostService.StartAsync(CancellationToken cancellationToken)
         at Microsoft.Extensions.Hosting.Internal.Host.<StartAsync>b__14_1(IHostedService service, CancellationToken token)
         at Microsoft.Extensions.Hosting.Internal.Host.ForeachService[T](IEnumerable`1 services, CancellationToken token, Boolean concurrent, Boolean abortOnFirstException, List`1 exceptions, Func`3 operation)
Unhandled exception. System.InvalidOperationException: An error occurred when configuring the exception handler middleware. Either the 'ExceptionHandlingPath' or the 'ExceptionHandler' property must be set in 'UseExceptionHandler()'. Alternatively, set one of the aforementioned properties in 'Startup.ConfigureServices' as follows: 'services.AddExceptionHandler(options => { ... });' or configure to generate a 'ProblemDetails' response in 'service.AddProblemDetails()'.
   at Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddlewareImpl..ctor(RequestDelegate next, ILoggerFactory loggerFactory, IOptions`1 options, DiagnosticListener diagnosticListener, IEnumerable`1 exceptionHandlers, IMeterFactory meterFactory, IProblemDetailsService problemDetailsService)
   at Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.<>c__DisplayClass5_0.<SetExceptionHandlerMiddleware>b__0(RequestDelegate next)
   at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
   at Microsoft.AspNetCore.Builder.ApplicationBuilder.Build()
   at Microsoft.AspNetCore.Hosting.GenericWebHostService.StartAsync(CancellationToken cancellationToken)
   at Microsoft.Extensions.Hosting.Internal.Host.<StartAsync>b__14_1(IHostedService service, CancellationToken token)
   at Microsoft.Extensions.Hosting.Internal.Host.ForeachService[T](IEnumerable`1 services, CancellationToken token, Boolean concurrent, Boolean abortOnFirstException, List`1 exceptions, Func`3 operation)
   at Microsoft.Extensions.Hosting.Internal.Host.StartAsync(CancellationToken cancellationToken)
   at Microsoft.Extensions.Hosting.HostingAbstractionsHostExtensions.RunAsync(IHost host, CancellationToken token)
   at Microsoft.Extensions.Hosting.HostingAbstractionsHostExtensions.RunAsync(IHost host, CancellationToken token)
   at Microsoft.Extensions.Hosting.HostingAbstractionsHostExtensions.Run(IHost host)
   at Program.<Main>$(String[] args) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/Program.cs:line 99
[rc=0]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 11. Falla provocada: sin UseStatusCodePages
$ sed -i '/^app.UseStatusCodePages();/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
76d75
< app.UseStatusCodePages();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.30
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i http://localhost:5071/no-existe | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Length: 0
Server: Kestrel

[rc=0]

$ curl -s -i -X DELETE http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 405 Method Not Allowed
Content-Length: 0
Server: Kestrel
Allow: GET

[rc=0]

$ curl -s -i http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-04dbb273e1785f58459d8fac133bcd94-0a5d33ca54908490-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (39ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
      SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 12. Falla provocada: sin MapControllers
$ sed -i '/^app.MapControllers();/d' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
96d95
< app.MapControllers();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.38
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i http://localhost:5071/capas | grep -v -i '^date:'
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

["Domain","Application","Infrastructure","Contracts"]
[rc=0]

$ curl -s -i -X POST http://localhost:5071/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0d9d2e18cd7b19bbdf557d7f822828ac-aa23960408689167-00"}
[rc=0]

$ curl -s -i http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b4786592bc707ca357b25c319db8345f-f4ffff55b499c53f-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

$ dotnet test tests/EJ-N1.20.Tramos.WebAPI.Tests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.20.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-bdef26b954f5aea115d6a2c9170e1199-6261a9c15742049e-00"}
 


  Failed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [84 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b31776ffe45b7404525691dbda83c5b8-1fa88605be4ca17b-00"}
 


  Failed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [148 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-ed842e548afe8896784b8d2ef67d43bd-0c0582688caa9424-00"}
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b8cc647f46719b1cb20b79eadc8dd381-184431bd6b8462cd-00"}
 


  Failed Falta_un_dato_400_sin_llegar_a_la_accion [65 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 128
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 128


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-2de5b033296727f0ee652f98af71db7e-f121f093cbb9cb40-00"}
 


  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [55 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116


  Standard Output Messages:
 > GET /api/tramos?ruta=rn9999
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-1182c6da5c2cc4eaf657d6d37665b969-62873f123157d0f3-00"}
 


  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [62 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios(String ruta) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 116


  Standard Output Messages:
 > GET /api/tramos?ruta=%20RN9999%20
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a54b825eb18edc0813b27de883a70330-224fe1dfc3d168d4-00"}
 


  Failed Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [54 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-518a098c29c96a7b7e642f755c00ab79-05f7131d3890b04f-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [65 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0543d0cc577e6fb342a76b5a03e1291b-3f0a2f552ead85f2-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [90 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b0fbdc1afbe8845212ad5a61ac515556-e5ac0679740c6725-00"}
 


  Failed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [79 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c49fa5acfdebc30035e27286e9017364-86e6eccf86dc11d6-00"}
 


  Failed Un_cuerpo_que_no_es_JSON_400 [60 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 148
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 148


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-488c6886be5d819d629556705c706875-e7a0d876ba633b26-00"}
 


  Failed Un_verbo_que_el_controlador_no_tiene_405 [62 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.MethodNotAllowed))
  Expected: MethodNotAllowed
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 164
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 164


  Standard Output Messages:
 > DELETE /api/tramos/00000000-0000-0000-0000-000000000000
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-ffa1acce782db73e928e8a888a055572-314fc44c1adaa9fd-00"}
 


  Failed Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [70 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-03ef7f22ddf0e3f7613c5a9a2fba445b-d3b75b5c7faa7e0a-00"}
 


  Failed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [68 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-1203a7d5831fae09d5227b6f5e47b238-4b103b91d84f4146-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("Ripio") [66 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-211f5a0ba4ef068d52d2c3875cc1fdb7-de9c4d0c3c38f125-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("pavimentada") [61 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 139


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-d00b8224fdc2a5e0170bfdae823b91cb-b8a02f6e471ffa3b-00"}
 


  Failed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [64 ms]
  Error Message:
     Assert.That(alta, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 30
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 30


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-3959eccf59e59b2eae6b436369719053-2636c13e6a49764c-00"}
 


  Failed Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo [62 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 44


  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-1a4ea52ad13c1f060ae80fd70dc4fe0c-49d97a7665804e69-00"}
 


  Failed Sin_la_ruta_400 [71 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Sin_la_ruta_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 67
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Sin_la_ruta_400() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 67


  Standard Output Messages:
 > GET /api/tramos
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-14633534d009f391d264e610d9573812-b609eb78eda58c6a-00"}
 


  Failed Una_ruta_sin_tramos_da_una_lista_vacia [58 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Una_ruta_sin_tramos_da_una_lista_vacia() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 58
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.Una_ruta_sin_tramos_da_una_lista_vacia() in /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 58


  Standard Output Messages:
 > GET /api/tramos?ruta=RH0001
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-61c5f0e90f820b30efcfed1038998fae-c493f01beac91e6d-00"}
 



Failed!  - Failed:    20, Passed:     3, Skipped:     0, Total:    23, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 13. Un orden que no importa: MapControllers antes de los Use…
$ sed -i -e '/^app.MapControllers();/d' -e '/^var app = builder.Build();/a app.MapControllers();' src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
66a67
> app.MapControllers();
96d96
< app.MapControllers();
[rc=1]

$ dotnet build src/EJ-N1.20.Tramos.WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.59
[rc=0]

$ ( cd src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --environment Development --urls http://localhost:5071 > /tmp/api.log 2>&1 ) &
(responde a los 1 s)

$ curl -s -i http://localhost:5071/no-existe | grep -v -i '^date:'
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-6f1fee5ee786a7c8e1a06590ecdbc50c-54ecd9f8055db903-00"}
[rc=0]

$ curl -s -i -X DELETE http://localhost:5071/api/tramos/00000000-0000-0000-0000-000000000000 | grep -v -i '^date:'
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
Server: Kestrel
Allow: GET
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-a5a7f2933d011ebb98b892f8427c9796-6918a5b3a168c78e-00"}
[rc=0]

$ kill %1   # la API se detiene

$ cat /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5071'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5071
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

$ dotnet test tests/EJ-N1.20.Tramos.WebAPI.Tests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.20.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]


### 14. Estado final: el Program.cs comentado, sin cambios, y todas las pruebas
$ cmp /tmp/Program.cs src/EJ-N1.20.Tramos.WebAPI/Program.cs
[rc=0]

$ dotnet test EJ-N1.20-Program-Comentado.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.20.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.20.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.20.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 32 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.20.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
  EJ-N1.20.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 76 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.20.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.20.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.20.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/src/EJ-N1.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.20.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.20-Program-Comentado/tests/EJ-N1.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 3 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T12:38:53+00:00
```
