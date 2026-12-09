# EJ-N3.3 · Salida

La API del tramo con un controlador, sobre la carpeta completa: EJ-N2.14 (el bacheo y su relación) más lo que EJ-N2.7 sumó en su segunda parte (el proveedor de PostgreSQL, la restricción de catálogo y la migración `Inicial`), una segunda migración para la tabla del bacheo, y lo propio de este paso: el contrato de entrada, el controlador y su `Program.cs`.

## Qué se corrió

- **Fecha:** 2026-12-09, de 02:58:27 a 02:59:29 (hora de Argentina; 05:58:27 a 05:59:29 UTC, como la muestra el contenedor).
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
| 2 | `dotnet list … reference` y las migraciones | 0 | Contracts no referencia ningún proyecto; la WebAPI, Application, Infrastructure y Contracts. Dos migraciones: `Inicial` y `Bacheos` |
| 3 | `dotnet test --filter "Category!=Base"` | 0 | 61 en verde, sin base: 36 en Domain, 6 en Application, 17 en Infrastructure y 2 en WebAPI |
| 4 | `dotnet ef migrations script 20261209052518_Inicial` | 0 | sólo lo que suma `Bacheos`: la tabla, su clave foránea `RESTRICT` hacia `Tramos`, el índice y la fila del historial |
| 5 | `dotnet ef database update`, `migrations list` y `has-pending-model-changes` | 0 | crea `tramos` y le aplica las dos migraciones, en orden; ningún cambio sin migrar |
| 6 | las 11 pruebas de la API, con base | 0 | **201** con `Location` y **200** con la entidad; **422** por el código repetido, la ruta que no existe (`RN1234`), el formato (`RX12`) y las progresivas al revés; **400** por un dato que falta, la superficie `Ripio`, la superficie `pavimentada` (en minúscula) y un JSON cortado; **404** por un Id que no existe; **405** por `DELETE`, con `Allow: GET` |
| 7 | **Falla provocada:** `Program.cs` sin `app.MapControllers()` | **1** | compila; 10 de las 11 pruebas en rojo: cada pedido da **404**. Pasa sólo la del Id inexistente, que esperaba 404 |
| 8 | **Falla provocada:** el caso de uso sin la pregunta por la ruta | **1** | la ruta que no existe da **500** en lugar de 422, con un ProblemDetails sin detalle. Con la API levantada a mano, el registro muestra el `INSERT` y la respuesta de la base: **23503**, `FK_Tramos_Rutas_RutaCodigo` |
| 9 | **Falla provocada:** las pruebas con base, sin la variable | 0 | las 11 quedan ignoradas (`Skipped`), no fallan |
| 10 | Estado final, `dotnet test` | 0 | 87 en verde: 36, 6, 32 y 13 |

## Lo que sirve a quien escribe

- **El controlador no tiene reglas ni confirma** (T-N3.1.2). Traduce el contrato al Command, llama al caso de uso y traduce el resultado: `DomainException` → 422 en ProblemDetails, con el `Message` en `detail` y un `title` fijo. Confirma el caso de uso, con `IUnidadDeTrabajo`, una sola vez: el controlador no conoce la base.
- **Los 422 salen del dominio y del caso de uso, sin cambios** (T-N3.1.3): el formato y las progresivas, de `CodigoDeTramo.Crear` y `Tramo.Crear`; el código repetido y la ruta que no existe, de `AltaDeTramoHandler`. Los dos del caso de uso responden igual, como pide el caso. Los 400 los da el contrato de entrada (`[Required]`, `[AllowedValues]`) antes de entrar a la acción, con los mensajes de ASP.NET Core, en inglés.
- **La superficie va con la palabra exacta del catálogo:** `pavimentada`, en minúscula, da 400 (paso 6). `[AllowedValues]` compara sin pasar a mayúsculas.
- **La ruta que no existe es una regla del alta; la clave foránea es la segunda defensa.** Sin la pregunta del caso de uso (paso 8), el `INSERT` llega a la base, la base lo rechaza (**23503**) y nadie traduce esa excepción: la API responde 500, que en `Production` no muestra nada interno. El registro sí muestra la excepción; Npgsql oculta el `DETAIL` salvo que la cadena de conexión diga `Include Error Detail`.
- **«¿Qué devuelve el alta si el tramo ya existe?»** Aquí, 422: el caso de uso lanza la misma `DomainException` para todas sus reglas. Si dos altas del mismo código llegan a la vez, las dos pueden pasar la pregunta y una la rechaza la base por el índice único (23505). Esa carrera es un límite de este ejemplo: no se provocó, y su respuesta queda sin medir.
- **La consulta devuelve la entidad, a propósito** (paso 6): 7 campos, con `codigo` como objeto (`{valor, ruta}`), `superficie` como número (`1`), y `longitudKm` y `estaIncompleto`, que nadie decidió publicar. Es el punto de partida de T-N3.1.5, que lo corrige en EJ-N3.16.
- **`app.MapControllers()`** (paso 7): sin esa línea el programa compila sin avisos y arranca, y ningún controlador recibe pedidos: todo pedido a `/api/tramos` da 404. El compilador no lo detecta; lo detectan las pruebas de la API.
- **La segunda migración** (paso 4): `Bacheos` suma una tabla y no cambia las otras tres. El script desde `Inicial` muestra sólo eso. `dotnet ef database update` aplica las dos en orden sobre una base que no existe (paso 5).
- **Las pruebas de la API** levantan el programa dentro del proceso (`WebApplicationFactory`) y le pasan la cadena de las pruebas como su cadena `Tramos`. Antes de cada prueba comprueban que la base que usa la API es la de las pruebas: la de la aplicación no se toca aunque su variable esté puesta, como en esta corrida.
- **Lo que esta corrida no muestra:** la carrera del código repetido (arriba); la modificación (`PUT`), porque el tramo no tiene una operación de cambio todavía; el contrato de salida, que es de EJ-N3.16.
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen) y `Overriding HTTP_PORTS '8080'` (la variable de la imagen; `--urls` manda). La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) y los `traceId` cambian en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base.

```text
2026-12-09T05:58:27+00:00
base lista a los 0 s

### 1. La solución, con el contrato, el controlador y la migración del bacheo: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.3-Endpoints-Tramo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/EJ-N3.3.Tramos.Application.csproj (in 90 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/EJ-N3.3.Tramos.Domain.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/EJ-N3.3.Tramos.Contracts.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/EJ-N3.3.Tramos.Infrastructure.csproj (in 3.1 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/EJ-N3.3.Tramos.Infrastructure.Tests.csproj (in 1.05 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/EJ-N3.3.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/EJ-N3.3.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/EJ-N3.3.Tramos.WebAPI.Tests.csproj (in 4.04 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/EJ-N3.3.Tramos.WebAPI.csproj (in 4.39 sec).
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.3.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:15.32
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
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 73 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 24 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 583 ms - Tramos.WebAPI.Tests.dll (net10.0)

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
      Executed DbCommand (37ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
   NUnit3TestExecutor discovered 11 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/00935ce2-e257-428b-902f-8d7034df2c0b

> GET /api/tramos/00935ce2-e257-428b-902f-8d7034df2c0b
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"00935ce2-e257-428b-902f-8d7034df2c0b","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}

Campos publicados: id (String), codigo (Object), superficie (Number), progresivaOrigenKm (Number), progresivaDestinoKm (Number), longitudKm (Number), estaIncompleto (False)

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-e7c843ea3d2f560ae80d835427d672e4-af8219ed8419c4a0-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/f9a29ab5-9088-48b6-94c2-dfa41059ba16

> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-fcdbdf821bcdc5ee78ea3dd497b2e175-b53899ced813a102-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-c1c3d834deec6857048e702ecc72bdc9-58029deefa44ad36-00"}


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-ac9c222e764cb93526e4f7ef2e1fa96f-1d28daa86e24a204-00"}


> POST /api/tramos
> {"codigo":"RN99990040",
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["Expected start of a property name or value, but instead reached end of data. Path: $ | LineNumber: 0 | BytePositionInLine: 22."],"request":["The request field is required."]},"traceId":"00-3d07c1544b6e51fe837bed0ecd127e8d-7da0e38bbdb79b32-00"}


> GET /api/tramos/00000000-0000-0000-0000-000000000000
< 404 Not Found
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4e3dd525653bfbd61be8aa202c3cf7c2-1373be6c31f13ba3-00"}


> DELETE /api/tramos/00000000-0000-0000-0000-000000000000
< 405 Method Not Allowed
< Allow: GET
< Content-Type: application/problem+json
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-95276969248d19cc3edd3026b591493c-8af6136e04398237-00"}


> POST /api/tramos
> {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-a7925f9d62fcc511956396457d89569b-83cd6eb97ee0ce1d-00"}


  Passed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/00935ce2-e257-428b-902f-8d7034df2c0b
 
 > GET /api/tramos/00935ce2-e257-428b-902f-8d7034df2c0b
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"00935ce2-e257-428b-902f-8d7034df2c0b","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
 
 Campos publicados: id (String), codigo (Object), superficie (Number), progresivaOrigenKm (Number), progresivaDestinoKm (Number), longitudKm (Number), estaIncompleto (False)


  Passed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [126 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":20}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-e7c843ea3d2f560ae80d835427d672e4-af8219ed8419c4a0-00"}
 


  Passed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [87 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/f9a29ab5-9088-48b6-94c2-dfa41059ba16
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-fcdbdf821bcdc5ee78ea3dd497b2e175-b53899ced813a102-00"}
 


  Passed Falta_un_dato_400_sin_llegar_a_la_accion [53 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-c1c3d834deec6857048e702ecc72bdc9-58029deefa44ad36-00"}
 


  Passed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [62 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-ac9c222e764cb93526e4f7ef2e1fa96f-1d28daa86e24a204-00"}
 


  Passed Un_cuerpo_que_no_es_JSON_400 [69 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["Expected start of a property name or value, but instead reached end of data. Path: $ | LineNumber: 0 | BytePositionInLine: 22."],"request":["The request field is required."]},"traceId":"00-3d07c1544b6e51fe837bed0ecd127e8d-7da0e38bbdb79b32-00"}
 


  Passed Un_id_que_no_existe_404 [49 ms]
  Standard Output Messages:
 > GET /api/tramos/00000000-0000-0000-0000-000000000000
 < 404 Not Found
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4e3dd525653bfbd61be8aa202c3cf7c2-1373be6c31f13ba3-00"}
 


  Passed Un_verbo_que_el_controlador_no_tiene_405 [72 ms]
  Standard Output Messages:
 > DELETE /api/tramos/00000000-0000-0000-0000-000000000000
 < 405 Method Not Allowed
 < Allow: GET
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.6","title":"Method Not Allowed","status":405,"traceId":"00-95276969248d19cc3edd3026b591493c-8af6136e04398237-00"}
 


  Passed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [65 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-a7925f9d62fcc511956396457d89569b-83cd6eb97ee0ce1d-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-51269f692e179208c45c5a6c8a740896-d1eea08f22c6e88a-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-823e4b0cd7cb407b484f72cbbabbbc96-21ef7ee5e7f0f43d-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_superficie_fuera_del_catalogo_400("Ripio") [70 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-51269f692e179208c45c5a6c8a740896-d1eea08f22c6e88a-00"}
 


  Passed Una_superficie_fuera_del_catalogo_400("pavimentada") [57 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-823e4b0cd7cb407b484f72cbbabbbc96-21ef7ee5e7f0f43d-00"}
 



Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 2.6451 Seconds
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
  Failed Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [2 s]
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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-03ac123a77df8c0735199fada41ced69-06c8c9f5dc96019f-00"}
 


  Failed Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [93 ms]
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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b3ba8f0bc66691d8ddece2a08030d4f6-6a26fbfede4b2246-00"}
 


  Failed El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [143 ms]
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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a04c2918f5d9d0fe251f9a19b992d340-2e5cbfcf70aac59c-00"}
 
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-448e80ae25636bd3216257ab891d00c0-dc264cd92263a59a-00"}
 


  Failed Falta_un_dato_400_sin_llegar_a_la_accion [59 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 81
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Falta_un_dato_400_sin_llegar_a_la_accion() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 81


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4b47fd39b4287cb8f22479192e521851-1054fdd65ca114c9-00"}
 


  Failed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [54 ms]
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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c77b73cfeb1df327cb59b08970b36640-a84ddca7b87543e9-00"}
 


  Failed Un_cuerpo_que_no_es_JSON_400 [67 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 101
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_cuerpo_que_no_es_JSON_400() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 101


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040",
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-16e487dd2fdce6b89161e845708f090b-209d8dab9ebdbde7-00"}
 


  Failed Un_verbo_que_el_controlador_no_tiene_405 [54 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.MethodNotAllowed))
  Expected: MethodNotAllowed
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 117
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Un_verbo_que_el_controlador_no_tiene_405() in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 117


  Standard Output Messages:
 > DELETE /api/tramos/00000000-0000-0000-0000-000000000000
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-8bd1f17c73703aba541e7de11cf748eb-a470af222088c179-00"}
 


  Failed Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [69 ms]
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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-feb7cfefac2e685bb37315516a005fe9-4bc06f4da2307954-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("Ripio") [47 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 92
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 92


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-72810ebc07e9e74e9451617a4ebc4a27-fc5ea5309fa08303-00"}
 


  Failed Una_superficie_fuera_del_catalogo_400("pavimentada") [86 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  NotFound

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 92
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaYConsultaTests.Una_superficie_fuera_del_catalogo_400(String superficie) in /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/Api/AltaYConsultaTests.cs:line 92


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 404 Not Found
 < Content-Type: application/problem+json
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-6bbfb0a018145adb03131d908355a23f-856c1b5de7cd9e34-00"}
 



Failed!  - Failed:    10, Passed:     1, Skipped:     0, Total:    11, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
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
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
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
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8bbf54d805cafa98990bfd13216b111b-1eed7ec2c097dc1c-00"}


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
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8bbf54d805cafa98990bfd13216b111b-1eed7ec2c097dc1c-00"}
 



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 2.1144 Seconds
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

{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-8540be9a45466d3d859f20ac2f734c03-b7909948dbf74a34-00"}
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
      Executed DbCommand (29ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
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
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200 [21 ms]
  Skipped Destino_menor_que_el_origen_422_lo_rechaza_el_dominio [22 ms]
  Skipped El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso [22 ms]
  Skipped Falta_un_dato_400_sin_llegar_a_la_accion [22 ms]
  Skipped Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [22 ms]
  Skipped Un_cuerpo_que_no_es_JSON_400 [22 ms]
  Skipped Un_id_que_no_existe_404 [22 ms]
  Skipped Un_verbo_que_el_controlador_no_tiene_405 [22 ms]
  Skipped Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir [22 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("Ripio") [22 ms]
  Skipped Una_superficie_fuera_del_catalogo_400("pavimentada") [22 ms]

Skipped! - Failed:     0, Passed:     0, Skipped:    11, Total:    11, Duration: 22 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 10. Estado final: todas las pruebas, con base
$ dotnet test EJ-N3.3-Endpoints-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.3.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.3.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.3.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 26 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N3.3.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.3.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.3.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 39 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N3.3.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N3.3.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/src/EJ-N3.3.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.3.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.3-Endpoints-Tramo/tests/EJ-N3.3.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T05:59:29+00:00
```
