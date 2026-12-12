# EJ-N3.3 · Salida

La API del tramo con un controlador, sobre la carpeta completa: EJ-N2.14 (el bacheo y su relación) más lo que EJ-N2.7 sumó en su segunda parte (el proveedor de PostgreSQL, la restricción de catálogo y la migración `Inicial`), una segunda migración para la tabla del bacheo, y lo propio de este paso: el contrato de entrada, el controlador y su `Program.cs`.

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:28:50 a 03:29:53 (hora de Argentina; 06:28:50 a 06:29:53 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18 con PostGIS 3.7).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: en Infrastructure, `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; en la WebAPI, `Microsoft.EntityFrameworkCore.Design` 10.0.12; en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **Las migraciones:** `20261209052518_Inicial` es la de EJ-N2.7, copiada sin cambios. `20261209054648_Bacheos` se generó antes, con la misma imagen y sin base, con esta orden (la cadena de conexión tiene que estar puesta, aunque nadie la abre); los archivos se copiaron sin editarlos:

```bash
dotnet ef migrations add Bacheos --project src/EJ-N3.3.Tramos.Infrastructure \
  --startup-project src/EJ-N3.3.Tramos.WebAPI --output-dir Persistence/Migrations
```

- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n3-3-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n3-3-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n3-3-pg
```

- **Las bases:** `tramos` es la de la aplicación y de `dotnet ef` (variable `ConnectionStrings__Tramos`). Las pruebas leen sólo `ConnectionStrings__TramosPruebas`: las de Infrastructure usan `tramos_pruebas`, y las de la API, `tramos_pruebas_api` (el mismo nombre con `_api` al final), para que los dos proyectos de prueba puedan correr a la vez. Cada prueba borra su base y la vuelve a crear. El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base, y sale a internet sólo para el restore de NuGet y de la herramienta. **Volúmenes:** ninguno.
- **Las fallas provocadas** cambian un archivo: el `diff` muestra el cambio, y la orden `cp` del final de cada paso lo deshace. La tercera corre las pruebas con base sin la variable.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas. La API levantada a mano (paso 8) corre en segundo plano y se apaga con Ctrl+C (`SIGINT`) después del pedido.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | `dotnet list … reference` y las migraciones | 0 | Contracts no referencia ningún proyecto; la WebAPI, Application, Infrastructure y Contracts; el panel, sólo Contracts. Dos migraciones: `Inicial` y `Bacheos` |
| 3 | `dotnet test --filter "Category!=Base"` | 0 | 72 en verde, sin base: 45 en Domain, 8 en Application, 17 en Infrastructure y 2 en WebAPI |
| 4 | `dotnet ef migrations script 20261209052518_Inicial` | 0 | sólo lo que suma `Bacheos`: la tabla, su clave foránea `RESTRICT` hacia `Tramos`, el índice y la fila del historial |
| 5 | `dotnet ef database update`, `migrations list` y `has-pending-model-changes` | 0 | crea `tramos` y le aplica las dos migraciones, en orden; ningún cambio sin migrar |
| 6 | las 15 pruebas de la API, con base | 0 | **201** con `Location` y **200** con la entidad; **422** por el código repetido, la ruta que no existe (`RN1234`), el formato (`RX12`), las progresivas al revés, la progresiva fuera de rango (`1000000`), los decimales de más (`12.3456`) y el código vacío o ausente; **400** por una progresiva que falta, la superficie `Ripio`, la superficie `pavimentada` (en minúscula) y un JSON cortado; **404** por un Id que no existe; **405** por `DELETE`, con `Allow: GET` |
| 7 | **Falla provocada:** `Program.cs` sin `app.MapControllers()` | **1** | compila; 14 de las 15 pruebas en rojo: cada pedido da **404**. Pasa sólo la del Id inexistente, que esperaba 404 |
| 8 | **Falla provocada:** el caso de uso sin la pregunta por la ruta | **1** | la ruta que no existe da **500** en lugar de 422, con un ProblemDetails sin detalle. Con la API levantada a mano, el registro muestra el `INSERT` y la respuesta de la base: **23503**, `FK_Tramos_Rutas_RutaCodigo` |
| 9 | **Falla provocada:** las pruebas con base, sin la variable | 0 | las 15 quedan ignoradas (`Skipped`), no fallan |
| 10 | Estado final, `dotnet test` | 0 | 102 en verde: 45, 8, 32 y 17 |
| 11 | el alta sana por `curl`, con la API levantada a mano | 0 | **201** con `Location` y sin cuerpo; la consulta de esa dirección, **200** con el tramo. En el registro, el `INSERT` en `Tramos`. Antes, la base `tramos` migrada otra vez y una zona y una ruta cargadas con `psql` |
| 12 | **Falla provocada:** `[Required]` en el código del contrato | **1** | los 2 casos de `Sin_codigo_422_lo_rechaza_el_caso_de_uso` en rojo: **400** con `"errors":{"Codigo":["The Codigo field is required."]}` en lugar de **422**; el pedido no llega al caso de uso. Repuesto el archivo, 2 de 2 en verde |

## Lo que sirve a quien escribe

- **El controlador no tiene reglas ni confirma** (T-N3.1.2). Traduce el contrato al Command, llama al caso de uso y traduce el resultado: `DomainException` → 422 en ProblemDetails, con el `Message` en `detail` y un `title` fijo. Confirma el caso de uso, con `IUnidadDeTrabajo`, una sola vez: el controlador no conoce la base.
- **Los 422 salen del dominio y del caso de uso, sin cambios** (T-N3.1.3): el formato, las progresivas al revés y la precisión 9,3 del diccionario (`1000000`, `12.3456`), de `CodigoDeTramo.Crear` y `Tramo.Crear`; el código repetido, la ruta que no existe y el código que falta, del alta. Los tres del caso de uso responden igual, como pide el caso. Los 400 los da el contrato de entrada (`[Required]` en la superficie y las progresivas, `[AllowedValues]`) antes de entrar a la acción, con los mensajes de ASP.NET Core, en inglés.
- **El código no lleva `[Required]` en el contrato:** el diccionario lo hace obligatorio en el alta y pone esa regla en el caso de uso, así que el código vacío y el que falta llegan al alta y responden 422 con «El código de tramo es obligatorio.» (paso 6). Con `[Required]`, el mismo pedido daba 400 sin llegar al caso de uso.
- **Sin la precisión en el dominio,** `1000000` llegaba a la base y la API respondía 500 (22003, *numeric field overflow*), y `12.3456` se guardaba `12.346` sin aviso: lo midió una sonda sobre EJ-N3.16 antes de esta regla. Ahora los dos responden 422 y no se escribe nada (paso 6).
- **La superficie va con la palabra exacta del catálogo:** `pavimentada`, en minúscula, da 400 (paso 6). `[AllowedValues]` compara sin pasar a mayúsculas.
- **La ruta que no existe es una regla del alta; la clave foránea es la segunda defensa.** Sin la pregunta del caso de uso (paso 8), el `INSERT` llega a la base, la base lo rechaza (**23503**) y nadie traduce esa excepción: la API responde 500, que en `Production` no muestra nada interno. El registro sí muestra la excepción; Npgsql oculta el `DETAIL` salvo que la cadena de conexión diga `Include Error Detail`.
- **«¿Qué devuelve el alta si el tramo ya existe?»** Aquí, 422: el caso de uso lanza la misma `DomainException` para todas sus reglas. Si dos altas del mismo código llegan a la vez, las dos pueden pasar la pregunta y una la rechaza la base por el índice único (23505). Esa carrera es un límite de este ejemplo: no se provocó, y su respuesta queda sin medir.
- **La consulta devuelve la entidad, a propósito** (paso 6): 7 campos, con `codigo` como objeto (`{valor, ruta}`), `superficie` como número (`1`), y `longitudKm` y `estaIncompleto`, que nadie decidió publicar. Es el punto de partida de T-N3.1.5, que lo corrige en EJ-N3.16.
- **`app.MapControllers()`** (paso 7): sin esa línea el programa compila sin avisos y arranca, y ningún controlador recibe pedidos: todo pedido a `/api/tramos` da 404. El compilador no lo detecta; lo detectan las pruebas de la API.
- **La segunda migración** (paso 4): `Bacheos` suma una tabla y no cambia las otras tres. El script desde `Inicial` muestra sólo eso. `dotnet ef database update` aplica las dos en orden sobre una base que no existe (paso 5).
- **Las pruebas de la API** levantan el programa dentro del proceso (`WebApplicationFactory`) y le pasan la cadena de las pruebas como su cadena `Tramos`. Antes de cada prueba comprueban que la base que usa la API es la de las pruebas: la de la aplicación no se toca aunque su variable esté puesta, como en esta corrida.
- **Lo que esta corrida no muestra:** la carrera del código repetido (arriba); la modificación (`PUT`), porque el tramo no tiene una operación de cambio todavía; el contrato de salida, que es de EJ-N3.16.
- **El panel** (paso 2) sigue siendo la plantilla del esqueleto: referencia sólo `Contracts` y compila con la solución. Todavía no consume esta API.
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen) y `Overriding HTTP_PORTS '8080'` (la variable de la imagen; `--urls` manda). La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) y los `traceId` cambian en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base; la última, la hora de fin.

```text
2026-12-09T06:28:50+00:00
base lista a los 0 s

### 1. La solución, con el contrato, el controlador y la migración del bacheo: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.3-Endpoints-Tramo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Panel/EJ-N3.3.Tramos.Panel.csproj (in 182 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/EJ-N3.3.Tramos.Infrastructure.csproj (in 182 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/EJ-N3.3.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/EJ-N3.3.Tramos.Application.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/EJ-N3.3.Tramos.Infrastructure.Tests.csproj (in 37 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/EJ-N3.3.Tramos.Domain.Tests.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/EJ-N3.3.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj (in 59 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj (in 47 ms).
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N3.3.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.78
[rc=0]

### 2. Lo que sumó este paso: Contracts sigue sin referencias, y Infrastructure trae una segunda migración
$ dotnet list src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj reference
There are no Project to Project references in project src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj.
[rc=0]

$ dotnet list src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj reference
Project reference(s)
--------------------
../EJ-N3.3.Tramos.Application/EJ-N3.3.Tramos.Application.csproj
../EJ-N3.3.Tramos.Infrastructure/EJ-N3.3.Tramos.Infrastructure.csproj
../EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj
[rc=0]

$ dotnet list src/EJ-N3.3.Tramos.Panel/EJ-N3.3.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj
[rc=0]

$ ls src/EJ-N3.3.Tramos.Infrastructure/Persistence/Migrations
20261209052518_Inicial.Designer.cs
20261209052518_Inicial.cs
20261209054648_Bacheos.Designer.cs
20261209054648_Bacheos.cs
TramosDbContextModelSnapshot.cs
[rc=0]

### 3. Las pruebas que no piden base
$ dotnet test EJ-N3.3-Endpoints-Tramo.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 28 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 38 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 441 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 4. Leer antes de aplicar: el SQL que la migración Bacheos suma sobre Inicial
$ dotnet ef migrations script 20261209052518_Inicial --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build
START TRANSACTION;
CREATE TABLE "Bacheos" (
    "Id" uuid NOT NULL,
    "TramoId" uuid NOT NULL,
    "ProgresivaKm" numeric(9,3) NOT NULL,
    "AreaM2" numeric(7,2) NOT NULL,
    "Estado" integer NOT NULL,
    CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209054648_Bacheos', '10.0.12');

COMMIT;


[rc=0]

### 5. La base de la aplicación: dotnet ef database update aplica Inicial y Bacheos
$ dotnet ef database update --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (213ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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

$ dotnet ef migrations list --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209054648_Bacheos
[rc=0]

$ dotnet ef migrations has-pending-model-changes --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 6. La API con base: cada pedido, con su respuesta (las pruebas de WebAPI, con la salida de cada una)
$ dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 15 of 15 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758

> GET /api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"339a4822-24d6-4f86-b615-bbc4c239e758","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}

Campos publicados: id (String), codigo (Object), superficie (Number), progresivaOrigenKm (Number), progresivaDestinoKm (Number), longitudKm (Number), estaIncompleto (False)

  Passed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
 
 > GET /api/tramos/339a4822-24d6-4f86-b615-bbc4c239e758
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"339a4822-24d6-4f86-b615-bbc4c239e758","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
 
 Campos publicados: id (String), codigo (Object), superficie (Number), progresivaOrigenKm (Number), progresivaDestinoKm (Number), longitudKm (Number), estaIncompleto (False)


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-10078a2ae5914bcc35d7c537b9504120-2622ec2701681260-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/4d372007-9afc-456e-8949-6923f49d580f

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-5158c50e6bb77756e39bf23952bda7f2-b75b4e5838fcb057-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-1640e4303216d3d0560e8361c4350d0d-34dce35c52fc42bd-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","traceId":"00-58e1ec1dd9356d0ef22eca930678b44a-df7f1c569dc86a70-00"}


> POST /api/tramos
> {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-2d1712e133c2539a4333d9226560c553-a07be051f7557a36-00"}


> POST /api/tramos
> {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-a025d8b4daa84b73c605bbc18cd8f6f1-c0e7c0c86e944de4-00"}


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-0feee199291f92d5146a97923200fb7a-f899936e34048dff-00"}


  Passed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-10078a2ae5914bcc35d7c537b9504120-2622ec2701681260-00"}
 


  Passed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [202 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/4d372007-9afc-456e-8949-6923f49d580f
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-5158c50e6bb77756e39bf23952bda7f2-b75b4e5838fcb057-00"}
 


  Passed Falta_un_dato_400_sin_llegar_a_la_accion [164 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-1640e4303216d3d0560e8361c4350d0d-34dce35c52fc42bd-00"}
 


  Passed Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [161 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","traceId":"00-58e1ec1dd9356d0ef22eca930678b44a-df7f1c569dc86a70-00"}
 


  Passed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [181 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-2d1712e133c2539a4333d9226560c553-a07be051f7557a36-00"}
 


  Passed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [120 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-a025d8b4daa84b73c605bbc18cd8f6f1-c0e7c0c86e944de4-00"}
 


  Passed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [159 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-0feee199291f92d5146a97923200fb7a-f899936e34048dff-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040",
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["Expected start of a property name or value, but instead reached end of data. Path: $ | LineNumber: 0 | BytePositionInLine: 22."],"request":["The request field is required."]},"traceId":"00-bb22ded87b46128d40964ecc3027d2ef-38f43e602d8db184-00"}


> GET /api/tramos/00000000-0000-0000-0000-000000000000
< 404 Not Found
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7a0eea5d3729b649f1d18ca63666aa24-b8aac2f5268f2f6b-00"}


> DELETE /api/tramos/00000000-0000-0000-0000-000000000000
< 405 Method Not Allowed
< Allow: GET
< Content-Type: application/problem+json
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-4367b1d1cf1b2822ee216a804c5f5b20-8e3c856888f59b29-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino no puede pasar de 999999.999 km.","traceId":"00-b75f7fb43b837798965fdccc228962af-4c3fa74748b0dc71-00"}


  Passed Un_cuerpo_que_no_es_JSON_400 [396 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["Expected start of a property name or value, but instead reached end of data. Path: $ | LineNumber: 0 | BytePositionInLine: 22."],"request":["The request field is required."]},"traceId":"00-bb22ded87b46128d40964ecc3027d2ef-38f43e602d8db184-00"}
 


  Passed Un_id_que_no_existe_404 [591 ms]
  Standard Output Messages:
 > GET /api/tramos/00000000-0000-0000-0000-000000000000
 < 404 Not Found
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-7a0eea5d3729b649f1d18ca63666aa24-b8aac2f5268f2f6b-00"}
 


  Passed Un_verbo_que_el_controlador_no_tiene_405 [153 ms]
  Standard Output Messages:
 > DELETE /api/tramos/00000000-0000-0000-0000-000000000000
 < 405 Method Not Allowed
 < Allow: GET
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-4367b1d1cf1b2822ee216a804c5f5b20-8e3c856888f59b29-00"}
 


  Passed Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [250 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino no puede pasar de 999999.999 km.","traceId":"00-b75f7fb43b837798965fdccc228962af-4c3fa74748b0dc71-00"}
 


> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-ede8ea1cbb9e81584b269228446380c9-a850b8f9be26af1d-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-775804a46f5c20bfee605f2fc9ab9b17-5ec74bf8e4aabd88-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-84e4840c687761709ca16fb9df1695e1-43a89f7cbf7cc7b3-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [467 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-ede8ea1cbb9e81584b269228446380c9-a850b8f9be26af1d-00"}
 


  Passed Una_superficie_fuera_del_catalogo_400("Ripio") [113 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-775804a46f5c20bfee605f2fc9ab9b17-5ec74bf8e4aabd88-00"}
 


  Passed Una_superficie_fuera_del_catalogo_400("pavimentada") [144 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-84e4840c687761709ca16fb9df1695e1-43a89f7cbf7cc7b3-00"}
 



Test Run Successful.
Total tests: 15
     Passed: 15
 Total time: 6.9341 Seconds
[rc=0]

### 7. Falla provocada: Program.cs sin app.MapControllers()
$ sed -i '/app.MapControllers();/d' src/EJ-N3.3.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N3.3.Tramos.WebAPI/Program.cs
31d30
< app.MapControllers();        // sin esta línea, ningún controlador recibe pedidos
[rc=1]

$ dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "Category=Base"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.Created))
  Expected: Created
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 22


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-3738f703ab30b84740c17e610cba51e7-e01805d127305993-00"}
 


  Failed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [531 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Destino_menor_que_el_origen_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 71


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-20b0d2bfeb3351fa1855dc67ade888b9-01756906afcb0d32-00"}
 


  Failed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [238 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 40


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-133f59a4795a55b7753c439ac8ab8777-9e1523f175bffa35-00"}
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-9d58a23bca9ae41c14a5a5bbbbf1957f-da35cb873986b1a7-00"}
 


  Failed Falta_un_dato_400_sin_llegar_a_la_accion [409 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 115
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 115


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-198f86b9995bf15537a2db48661d366e-9ecf93c6e4c6db29-00"}
 


  Failed Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [172 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 94


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-976a31b77279adb94a855835e7b6e0c2-76c97f07500354eb-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [200 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-0f5e64a9fd15addf15fd1f875cc06d3a-000b59667e35ec29-00"}
 


  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [283 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Sin_codigo_422_lo_rechaza_el_caso_de_uso(String pedido) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 105


  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-10f57b8ef48343f730ffb966d27c1ec3-0c7b492c67c58f96-00"}
 


  Failed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [112 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 62


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b301d97058a66416233db2e09026ceb4-bce4fa2f9ce26bb1-00"}
 


  Failed Un_cuerpo_que_no_es_JSON_400 [141 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 135
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 135


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-9750865373c8baaca46d0d2b9875fc90-12648dfa49ae74b9-00"}
 


  Failed Un_verbo_que_el_controlador_no_tiene_405 [137 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.MethodNotAllowed))
  Expected: MethodNotAllowed
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 151
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 151


  Standard Output Messages:
 > DELETE /api/tramos/00000000-0000-0000-0000-000000000000
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-847ce8321921f74d0afea455700cacb8-6cd799b35ba15d4b-00"}
 


  Failed Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [165 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 82


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-afb47bed885c928b8099de079e03b13b-6af806464454d992-00"}
 


  Failed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [125 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a25ce348dc7756283130d1041ae500ec-027f69371a910974-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("Ripio") [206 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 126
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 126


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c896babf5f26f21e365b0d00fb217892-c9b2d152977bdf6e-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("pavimentada") [191 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 126
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 126


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-ccd6eb3b47a8a9e48cf246375e04dc91-d648b7807bc83403-00"}
 



Failed!  - Failed:    14, Passed:     1, Skipped:     0, Total:    15, Duration: 4 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/Program.cs src/EJ-N3.3.Tramos.WebAPI/Program.cs
[rc=0]

### 8. Falla provocada: el caso de uso sin la pregunta por la ruta. La API responde 500, y su registro muestra que la base rechazó el INSERT
$ sed -i '/_rutas.ExisteAsync/,+1d' src/EJ-N3.3.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]

$ diff /tmp/AltaDeTramoHandler.cs src/EJ-N3.3.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
28,29d27
<         if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
<             throw new DomainException($"La ruta {codigo.Ruta} no existe.");
[rc=1]

$ dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~Una_ruta_que_no_existe" --logger "console;verbosity=detailed"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 500 Internal Server Error
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-60794e941261ce34c8c25530988dd500-3275f3a654761ce8-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Failed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  InternalServerError

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 51


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 500 Internal Server Error
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-60794e941261ce34c8c25530988dd500-3275f3a654761ce8-00"}
 



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 2.4503 Seconds
[rc=1]

La misma falla con la API levantada a mano, contra la base de la aplicación (tramos: migrada en el paso 5, sin zonas ni rutas), para leer su registro:

$ ( cd src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 ) &

$ curl -s -i -X POST http://127.0.0.1:5080/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | grep -v '^Date:'
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json; charset=utf-8
Server: Kestrel
Cache-Control: no-cache,no-store
Expires: -1
Pragma: no-cache
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-810a989cb212611701c6729999d2f5f8-1f1e6bbd41e039cc-00"}
[rc=0]



El registro de la API, sin los marcos de la pila (las líneas «at …»):
$ grep -v '^ *at ' /tmp/api.log
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (30ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
      Failed executing DbCommand (8ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
fail: Microsoft.EntityFrameworkCore.Update[10000]
      An exception occurred in the database while saving changes for context type 'Tramos.Infrastructure.Persistence.TramosDbContext'.
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
fail: Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware[1]
      An unhandled exception has occurred while executing the request.
      Microsoft.EntityFrameworkCore.DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
       ---> Npgsql.PostgresException (0x80004005): 23503: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
      
      DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
        Exception data:
          Severity: ERROR
          SqlState: 23503
          MessageText: insert or update on table "Tramos" violates foreign key constraint "FK_Tramos_Rutas_RutaCodigo"
          Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
          SchemaName: public
          TableName: Tramos
          ConstraintName: FK_Tramos_Rutas_RutaCodigo
          File: ri_triggers.c
          Line: 2826
          Routine: ri_ReportViolation
         --- End of inner exception stack trace ---
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc=0]

$ cp /tmp/AltaDeTramoHandler.cs src/EJ-N3.3.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]

### 9. Falla provocada: las pruebas con base, sin la variable de la conexión de las pruebas
$ env -u ConnectionStrings__TramosPruebas dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "Category=Base"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [16 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [17 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [17 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [17 ms]
  Skipped Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [17 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [17 ms]
  Skipped Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [17 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [17 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [17 ms]
  Skipped Un_id_que_no_existe_404 [17 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [17 ms]
  Skipped Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [17 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [17 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [17 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [17 ms]

Skipped! - Failed:     0, Passed:     0, Skipped:    15, Total:    15, Duration: 17 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 10. Estado final: todas las pruebas, con base
$ dotnet test EJ-N3.3-Endpoints-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 54 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 5 s - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N3.3.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 27 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 8 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:29:53+00:00
```

## Corridas que se sumaron después (2026-12-09, de 11:14:20 a 11:15:37, hora de Argentina)

Sobre la misma carpeta, con las mismas imágenes y las órdenes de «Cómo se abren los contenedores» (en esta corrida la base se llamó `tramos-pg`). El SDK da `10.0.403`; `dotnet build`, 0 avisos y 0 errores. Las salidas de `dotnet test` van sin los `Stack Trace` ni la copia de cada salida en `Standard Output Messages`, y sin las líneas de compilación.

### 11. El alta sana por `curl`: 201 con `Location`, y la consulta de esa dirección da 200

La base de la aplicación se creó y migró otra vez (como en el paso 5):

```text
$ dotnet ef database update --project src/EJ-N3.3.Tramos.Infrastructure --startup-project src/EJ-N3.3.Tramos.WebAPI --no-build 2>&1 | grep -E 'Applying migration|Done|rror' 
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
      Applying migration '20261209052518_Inicial'.
Applying migration '20261209052518_Inicial'.
      Applying migration '20261209054648_Bacheos'.
Applying migration '20261209054648_Bacheos'.
Done.
[rc=0]
```

El alta pide que la ruta exista, y `tramos` nace vacía: se cargan una zona y una ruta desde el contenedor de la base, en el host (los mismos datos que siembran las pruebas, ILUSTRATIVOS):

```text
$ docker exec tramos-pg psql -U postgres -d tramos -c "INSERT INTO \"Zonas\" (\"Id\", \"Nombre\") VALUES (1, 'Zona Norte'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1);"
INSERT 0 1
INSERT 0 1
[rc=0]
```

La API levantada a mano, en segundo plano, y los pedidos desde el contenedor del SDK. La tercera orden muestra que en este paso la API todavía no tiene la lista por ruta (llega en EJ-N3.16): para `GET /api/tramos` sólo existe el `POST`. Del registro de la API se muestran el arranque y el `INSERT`:

```text
$ ( cd src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0 && dotnet Tramos.WebAPI.dll --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 ) &
[rc=0]

(responde a los 0 s)

$ curl -s -i -X POST http://127.0.0.1:5080/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}' | tee /tmp/alta.txt | grep -v -i '^date:'
HTTP/1.1 201 Created
Content-Length: 0
Server: Kestrel
Location: http://127.0.0.1:5080/api/tramos/b66c6cb6-0380-4d93-95b7-fad8b2f6fde8

[rc=0]

$ curl -s -i http://127.0.0.1:5080/api/tramos/b66c6cb6-0380-4d93-95b7-fad8b2f6fde8 | grep -v -i '^date:'
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
Transfer-Encoding: chunked

{"id":"b66c6cb6-0380-4d93-95b7-fad8b2f6fde8","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
[rc=0]

$ curl -s -i 'http://127.0.0.1:5080/api/tramos?ruta=RN9999' | grep -v -i '^date:'
HTTP/1.1 405 Method Not Allowed
Content-Type: application/problem+json
Server: Kestrel
Allow: POST
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-099aa7b922581332657c741882a1e59e-0ca60439e19b8fc3-00"}
[rc=0]

$ kill %1   # la API se detiene
[rc=0]

$ grep -v '^ *at ' /tmp/api.log | grep -E -A3 'INSERT|Now listening|fail' | head -n 40
      Now listening on: http://127.0.0.1:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
--
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@id='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']
[rc=0]
```

### 12. Falla provocada: el código con `[Required]` en el contrato. El código vacío y el que falta dan 400, no 422

```text
$ cp src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs /tmp/AltaDeTramoRequest.cs
[rc=0]

$ sed -i 's/^    string? Codigo,/    [Required] string? Codigo,/' src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
[rc=0]

$ diff /tmp/AltaDeTramoRequest.cs src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
15c15
<     string? Codigo,
---
>     [Required] string? Codigo,
[rc=1]

$ dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~Sin_codigo" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.3.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Codigo":["The Codigo field is required."]},"traceId":"00-d45c572b74fbb1a084ddd4c49eac6b4c-b150173e63cd7cfc-00"}

> POST /api/tramos
> {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Codigo":["The Codigo field is required."]},"traceId":"00-dc4d71c447a2d0960b2535585cffe222-a2428d1113925004-00"}

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [1 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  BadRequest

  Failed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [124 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  BadRequest

Test Run Failed.
Total tests: 2
     Failed: 2
 Total time: 3.1296 Seconds
[rc=1]

$ cp /tmp/AltaDeTramoRequest.cs src/EJ-N3.3.Tramos.Contracts/AltaDeTramoRequest.cs
[rc=0]

$ dotnet test tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~Sin_codigo" 2>&1 | tail -n 2

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
```

Con el atributo, el código vacío (`""`) y el que falta los rechaza la validación del contrato, en inglés y con `errors` por campo, antes de la acción: el mensaje del caso de uso («El código de tramo es obligatorio.») ya no sale. `[Required]` rechaza también la cadena vacía.
