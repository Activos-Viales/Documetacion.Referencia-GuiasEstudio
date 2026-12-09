# EJ-N2.13 · Salida

Contraejemplo: la base se crea desde el modelo con `EnsureCreated` y después se la quiere migrar. Primero lo muestran dos pruebas (la mezcla, que falla, y el orden inverso, que no hace nada); después, la herramienta `dotnet ef` sobre la base que dejó la primera.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:54:40 a 06:55:06 (hora de Argentina; 09:54:40 a 09:55:06 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el de `global.json`) y la base `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18.7 con PostGIS 3.7).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: EF Core, `Relational` y `Design` 10.0.12; `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11. La herramienta `dotnet-ef` 10.0.12, del manifiesto de la raíz.
- **De dónde sale la carpeta.** Es una copia de EJ-N2.7 completo (las dos partes), con `EJ-N2.7.` cambiado por `EJ-N2.13.` en los nombres de proyecto, y con la misma migración `Inicial`. Se suma una sola clase de pruebas: `tests/EJ-N2.13.Tramos.Infrastructure.Tests/ConBase/EnsureCreatedYMigrarTests.cs`.
- **Cómo se abren los contenedores:** los mismos de EJ-N2.7, segunda parte, con la carpeta de este ejemplo (desde la raíz del repo; las órdenes `dotnet` se escriben adentro del segundo, y las `docker exec … psql`, en otra terminal del host):

```bash
docker run -d --rm --name tramos-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:tramos-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop tramos-pg
```

- **La base:** sólo `tramos_pruebas`, la de las pruebas; las órdenes `dotnet ef` de los pasos 3 y 4 apuntan a ella con `--connection`, para mirar la base que dejó la prueba. Usuario y clave, los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base y sale a internet sólo para el restore (el caché de paquetes se montó aparte; no cambia la salida). **Volúmenes:** ninguno.
- **Las fallas provocadas** no cambian ningún archivo: una es una prueba que espera el error de la base, y la otra es `dotnet ef database update` sobre la base creada desde el modelo.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version`, `dotnet tool restore`, `dotnet build` de la solución | 0 | 10.0.403; `dotnet-ef` 10.0.12; 0 avisos, 0 errores |
| 2 | `dotnet test` de las dos pruebas nuevas, con la salida de cada una | 0 | 2 de 2. **Falla provocada:** `EnsureCreatedAsync` crea las tres tablas y ningún historial; EF Core ve `Inicial` pendiente; `MigrateAsync` intenta `CREATE TABLE "Zonas"` y la base responde **42P07**, `relation "Zonas" already exists`. Al revés, sobre la base migrada, `EnsureCreatedAsync` devuelve `False` y no crea nada |
| 3 | la primera prueba, sola; `psql \dt`; `dotnet ef migrations list` sobre esa base | 0 | cuatro tablas (las tres y `__EFMigrationsHistory`, vacía); `Inicial (Pending)` |
| 4 | **Falla provocada:** `dotnet ef database update` sobre esa base; `psql \dt` | **1** | `Applying migration '…_Inicial'` y **42P07**, `relation "Zonas" already exists`; la base sigue igual |
| 5 | Estado final, `dotnet test` | 0 | 69 en verde: 36 en Domain, 8 en Application, 23 en Infrastructure y 2 en WebAPI |

## Lo que sirve a quien escribe

- **«¿Por qué una base creada desde el modelo ya no se puede migrar?»** (T-N2.3.3). `EnsureCreated` crea las tablas, las restricciones y los índices desde el modelo, pero no la tabla del historial (paso 2, punto 2: `Tablas: Rutas, Tramos, Zonas`). Sin historial, para EF Core ninguna migración corrió: `Migraciones aplicadas: 0; pendientes: …_Inicial`. Migrar es entonces volver a crear lo que ya está: **42P07** en la primera tabla, `Zonas`. Lo mismo con la herramienta (paso 4).
- **Qué queda después de la falla:** las tres tablas y un historial vacío (pasos 2 y 4). La migración no se anotó, así que cada intento vuelve a fallar igual. El esquema que hizo `EnsureCreated` es el mismo que haría `Inicial` (el SQL del paso 2 coincide con el de EJ-N2.7, paso 12), pero la base no lo sabe.
- **El orden inverso no rompe nada, y tampoco sirve:** con la base migrada, `EnsureCreatedAsync` mira si hay tablas, devuelve `False` y no manda ningún `CREATE` (paso 2). No avisa si el modelo cambió.
- **Cuándo vale no migrar** (EJ-N2.4): un laboratorio que no versiona el esquema usa `EnsureCreated` a propósito; un proyecto que versiona, no lo mezcla con las migraciones.
- **El registro de la prueba no muestra todo lo que hizo `MigrateAsync`:** se ve la consulta al historial que falló y el `CREATE TABLE "Zonas"`, pero no el `CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory"`, que sí ocurrió (la tabla aparece después, paso 2, punto 4) y que la herramienta sí registra (paso 4). Por qué el registro de la prueba no lo muestra: SIN VERIFICAR.
- **Lo que esta parte no muestra:** cómo se sale de una base así (borrarla y migrar, o anotar la migración a mano en el historial): no se corrió.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin. La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`.

```text
2026-12-09T09:54:40+00:00

### 1. El SDK y la solución
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.13-EnsureCreated-Y-Migrar.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Infrastructure/EJ-N2.13.Tramos.Infrastructure.csproj (in 248 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Panel/EJ-N2.13.Tramos.Panel.csproj (in 248 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Contracts/EJ-N2.13.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Domain/EJ-N2.13.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Application/EJ-N2.13.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/EJ-N2.13.Tramos.Infrastructure.Tests.csproj (in 37 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.WebAPI.Tests/EJ-N2.13.Tramos.WebAPI.Tests.csproj (in 40 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Domain.Tests/EJ-N2.13.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Application.Tests/EJ-N2.13.Tramos.Application.Tests.csproj (in 17 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.WebAPI/EJ-N2.13.Tramos.WebAPI.csproj (in 56 ms).
  EJ-N2.13.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.13.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.13.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N2.13.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N2.13.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.13.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.13.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N2.13.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N2.13.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/src/EJ-N2.13.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.13.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.93
[rc=0]

### 2. Las dos pruebas: EnsureCreated y después MigrateAsync (falla provocada), y al revés, con la salida de cada una
$ dotnet test tests/EJ-N2.13.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~EnsureCreatedYMigrar" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
EnsureCreatedAsync sobre la base migrada:
SQL> SELECT 1
SQL> SELECT CASE WHEN COUNT(*) = 0 THEN FALSE ELSE TRUE END
     FROM pg_class AS cls
     JOIN pg_namespace AS ns ON ns.oid = cls.relnamespace
     WHERE
             cls.relkind IN ('r', 'v', 'm', 'f', 'p') AND
             ns.nspname NOT IN ('pg_catalog', 'information_schema') AND
             -- Exclude tables which are members of PG extensions
             NOT EXISTS (
                 SELECT 1 FROM pg_depend WHERE
                     classid=(
                         SELECT cls.oid
                         FROM pg_class AS cls
                                  JOIN pg_namespace AS ns ON ns.oid = cls.relnamespace
                         WHERE relname='pg_class' AND ns.nspname='pg_catalog'
                     ) AND
                     objid=cls.oid AND
                     deptype IN ('e', 'x')
             )
EnsureCreatedAsync devolvió False; comandos que creó o cambió algo: 0

1. EnsureCreatedAsync: crea la base y las tablas desde el modelo.
SQL> CREATE DATABASE tramos_pruebas;
SQL> SELECT 1
SQL> CREATE TABLE "Zonas" (
         "Id" integer NOT NULL,
         "Nombre" character varying(60) NOT NULL,
         CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
     );
SQL> CREATE TABLE "Rutas" (
         "Codigo" character varying(6) NOT NULL,
         "Nombre" character varying(100) NOT NULL,
         "ZonaId" integer NOT NULL,
         CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
         CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
     );
SQL> CREATE TABLE "Tramos" (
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
SQL> CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
SQL> CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
SQL> CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
SQL> CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
EnsureCreatedAsync devolvió True

2. Lo que quedó en la base, y lo que EF Core cree que le falta:
Tablas: Rutas, Tramos, Zonas
Migraciones aplicadas: 0; pendientes: 20261209052518_Inicial

3. MigrateAsync sobre esa base:
SQL (falló)> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
SQL (falló)> CREATE TABLE "Zonas" (
         "Id" integer NOT NULL,
         "Nombre" character varying(60) NOT NULL,
         CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
     );
Npgsql.PostgresException: 42P07: relation "Zonas" already exists
La base respondió SqlState 42P07: relation "Zonas" already exists

4. Después de la falla:
Tablas: Rutas, Tramos, Zonas, __EFMigrationsHistory
Migraciones aplicadas: 0

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Al_reves_con_la_base_migrada_EnsureCreated_no_hace_nada [877 ms]
  Standard Output Messages:
 EnsureCreatedAsync sobre la base migrada:
 SQL> SELECT 1
 SQL> SELECT CASE WHEN COUNT(*) = 0 THEN FALSE ELSE TRUE END
      FROM pg_class AS cls
      JOIN pg_namespace AS ns ON ns.oid = cls.relnamespace
      WHERE
              cls.relkind IN ('r', 'v', 'm', 'f', 'p') AND
              ns.nspname NOT IN ('pg_catalog', 'information_schema') AND
              -- Exclude tables which are members of PG extensions
              NOT EXISTS (
                  SELECT 1 FROM pg_depend WHERE
                      classid=(
                          SELECT cls.oid
                          FROM pg_class AS cls
                                   JOIN pg_namespace AS ns ON ns.oid = cls.relnamespace
                          WHERE relname='pg_class' AND ns.nspname='pg_catalog'
                      ) AND
                      objid=cls.oid AND
                      deptype IN ('e', 'x')
              )
 EnsureCreatedAsync devolvió False; comandos que creó o cambió algo: 0


  Passed Falla_EnsureCreated_y_despues_MigrateAsync_la_migracion_choca_con_las_tablas_que_ya_estan [73 ms]
  Standard Output Messages:
 1. EnsureCreatedAsync: crea la base y las tablas desde el modelo.
 SQL> CREATE DATABASE tramos_pruebas;
 SQL> SELECT 1
 SQL> CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
 SQL> CREATE TABLE "Rutas" (
          "Codigo" character varying(6) NOT NULL,
          "Nombre" character varying(100) NOT NULL,
          "ZonaId" integer NOT NULL,
          CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
          CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
      );
 SQL> CREATE TABLE "Tramos" (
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
 SQL> CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
 SQL> CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
 SQL> CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
 SQL> CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
 EnsureCreatedAsync devolvió True
 
 2. Lo que quedó en la base, y lo que EF Core cree que le falta:
 Tablas: Rutas, Tramos, Zonas
 Migraciones aplicadas: 0; pendientes: 20261209052518_Inicial
 
 3. MigrateAsync sobre esa base:
 SQL (falló)> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 SQL (falló)> CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
 Npgsql.PostgresException: 42P07: relation "Zonas" already exists
 La base respondió SqlState 42P07: relation "Zonas" already exists
 
 4. Después de la falla:
 Tablas: Rutas, Tramos, Zonas, __EFMigrationsHistory
 Migraciones aplicadas: 0



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.7428 Seconds
[rc=0]

### 3. La misma base, mirada con la herramienta: la primera prueba otra vez, sola, y dotnet ef sobre la base que dejó
$ dotnet test tests/EJ-N2.13.Tramos.Infrastructure.Tests --no-build --filter "Name~Falla_EnsureCreated"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 780 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos_pruebas -c '\dt'
                  List of tables
 Schema |         Name          | Type  |  Owner   
--------+-----------------------+-------+----------
 public | Rutas                 | table | postgres
 public | Tramos                | table | postgres
 public | Zonas                 | table | postgres
 public | __EFMigrationsHistory | table | postgres
(4 rows)

[rc=0]
$ dotnet ef migrations list --project src/EJ-N2.13.Tramos.Infrastructure --startup-project src/EJ-N2.13.Tramos.WebAPI --connection "$ConnectionStrings__TramosPruebas"
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (10ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial (Pending)
[rc=0]

### 4. Falla provocada con la herramienta: dotnet ef database update sobre la base creada desde el modelo
$ dotnet ef database update --project src/EJ-N2.13.Tramos.Infrastructure --startup-project src/EJ-N2.13.Tramos.WebAPI --connection "$ConnectionStrings__TramosPruebas"
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209052518_Inicial'.
Applying migration '20261209052518_Inicial'.
fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
      Failed executing DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Zonas" (
          "Id" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
      );
Failed executing DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
CREATE TABLE "Zonas" (
    "Id" integer NOT NULL,
    "Nombre" character varying(60) NOT NULL,
    CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
);
Npgsql.PostgresException (0x80004005): 42P07: relation "Zonas" already exists
   at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult()
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery(Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery()
   at Microsoft.EntityFrameworkCore.Storage.RelationalCommand.ExecuteNonQuery(RelationalCommandParameterObject parameterObject)
   at Microsoft.EntityFrameworkCore.Migrations.MigrationCommand.ExecuteNonQuery(IRelationalConnection connection, IReadOnlyDictionary`2 parameterValues)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.MigrationCommandExecutor.Execute(IReadOnlyList`1 migrationCommands, IRelationalConnection connection, MigrationExecutionState executionState, Boolean beginTransaction, Boolean commitTransaction, Nullable`1 isolationLevel)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.MigrationCommandExecutor.<>c.<ExecuteNonQuery>b__3_1(DbContext _, ValueTuple`6 s)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.Execute[TState,TResult](TState state, Func`3 operation, Func`3 verifySucceeded)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.MigrationCommandExecutor.ExecuteNonQuery(IReadOnlyList`1 migrationCommands, IRelationalConnection connection, MigrationExecutionState executionState, Boolean commitTransaction, Nullable`1 isolationLevel)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.Migrator.MigrateImplementation(DbContext context, String targetMigration, MigrationExecutionState state, Boolean useTransaction)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.Migrator.<>c.<Migrate>b__20_1(DbContext c, ValueTuple`4 s)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.Execute[TState,TResult](TState state, Func`3 operation, Func`3 verifySucceeded)
   at Microsoft.EntityFrameworkCore.Migrations.Internal.Migrator.Migrate(String targetMigration)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Migrations.Internal.NpgsqlMigrator.Migrate(String targetMigration)
   at Microsoft.EntityFrameworkCore.Design.Internal.MigrationsOperations.UpdateDatabase(String targetMigration, String connectionString, String contextType)
   at Microsoft.EntityFrameworkCore.Design.OperationExecutor.UpdateDatabaseImpl(String targetMigration, String connectionString, String contextType)
   at Microsoft.EntityFrameworkCore.Design.OperationExecutor.UpdateDatabase.<>c__DisplayClass0_0.<.ctor>b__0()
   at Microsoft.EntityFrameworkCore.Design.OperationExecutor.OperationBase.Execute(Action action)
  Exception data:
    Severity: ERROR
    SqlState: 42P07
    MessageText: relation "Zonas" already exists
    File: heap.c
    Line: 1488
    Routine: heap_create_with_catalog
42P07: relation "Zonas" already exists
[rc=1]
$ docker exec -i tramos-pg psql -U postgres -d tramos_pruebas -c '\dt'
                  List of tables
 Schema |         Name          | Type  |  Owner   
--------+-----------------------+-------+----------
 public | Rutas                 | table | postgres
 public | Tramos                | table | postgres
 public | Zonas                 | table | postgres
 public | __EFMigrationsHistory | table | postgres
(4 rows)

[rc=0]

### 5. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.13-EnsureCreated-Y-Migrar.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 27 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 20 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.13-EnsureCreated-Y-Migrar/tests/EJ-N2.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 387 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
2026-12-09T09:55:06+00:00
```
