# EJ-N2.14 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:28:26 a 03:28:50 (hora de Argentina; 06:28:26 a 06:28:50 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18 con PostGIS 3.7).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: `Microsoft.EntityFrameworkCore` 10.0.12 en Infrastructure; en sus pruebas, además, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 y `Microsoft.EntityFrameworkCore.Relational` 10.0.12; NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-14-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-14-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-14-pg
```

- **Red:** el SDK usa la red del contenedor de la base, y sale a internet sólo para el restore de NuGet. **Volúmenes:** ninguno.
- **La base de las pruebas** es `tramos_pruebas`, y la nombra la variable `ConnectionStrings__TramosPruebas`, que es sólo de las pruebas. Cada prueba la borra y la vuelve a crear.
- **La falla provocada** no cambia ningún archivo: corre las pruebas con base sin la variable.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | `dotnet list … package` | 0 | Domain no tiene paquetes. Infrastructure tiene sólo EF Core 10.0.12, sin proveedor. El proveedor está sólo en las pruebas de Infrastructure, con Relational en 10.0.12; todo EF Core resuelve 10.0.12 |
| 3 | `dotnet test --filter "Category!=Base"` | 0 | 66 en verde, sin base: 42 en Domain, 8 en Application, 14 en Infrastructure y 2 en WebAPI |
| 4 | `dotnet test --filter "Category=Base"`, con la salida de cada prueba | 0 | 8 de 8 contra PostgreSQL: el estado de cada entidad, el SQL de cada `SaveChangesAsync` y tres fallas |
| 5 | **Falla provocada:** las mismas 8, sin la variable de la conexión | 0 | las 8 quedan ignoradas (`Skipped`), no fallan |
| 6 | Estado final, `dotnet test` | 0 | 74 en verde: 42, 8, 22 y 2 |

## Lo que sirve a quien escribe

- **Los estados, medidos** (T-N2.7.2). El bacheo recién creado está `Detached`. Después de `Add`, `Added`, y el tramo que lo acompaña sigue `Unchanged`. `SaveChangesAsync` manda un `INSERT INTO "Bacheos"` y devuelve 1, y los dos quedan `Unchanged`. Al borrar, `Deleted`; después de guardar, el contexto ya no lo sigue (`Detached`).
- **«¿Qué SQL sale si cambio dos veces la misma propiedad?»** Uno solo, `UPDATE "Bacheos" SET "AreaM2" = @p0 WHERE "Id" = @p1`, con el último valor (2.40). `LongView` muestra `AreaM2: 2.40 Modified Originally 1.80`: EF sigue el cambio por propiedad. Marcar el bacheo reparado manda otro `UPDATE`, sólo de `"Estado"` (el número 2).
- **«¿Qué estado tiene el tramo si sólo cambié uno de sus bacheos?»** `Unchanged`, y no sale SQL para el tramo.
- **La relación** (T-N2.7.3). La clave foránea vive en el bacheo (`TramoId`), y desde el objeto el bacheo llega a su tramo por la navegación `Tramo`. El tramo no tiene lista de bacheos: la navegación está de un solo lado (prueba `El_bacheo_pertenece_a_un_tramo…`, sin base).
- **La consulta** (T-N2.7.5). `Include` arma un `INNER JOIN "Tramos"` y deja seguidas las tres entidades, `Unchanged`. La proyección arma una subconsulta con `LEFT JOIN "Bacheos"`, trae sólo las columnas del resumen y no sigue ninguna entidad.
- **Las fallas provocadas:**
  - **El `Add` olvidado** (T-N2.7.2): `SaveChangesAsync` devuelve 0, sin error y sin mandar ningún comando. El bacheo sigue `Detached`, y en la base no hay ninguno. Que el bacheo apunte a un tramo seguido no alcanza: el tramo no tiene lista de bacheos, y EF no lo descubre.
  - **Borrar un tramo con bacheos** (T-N2.7.3): lo rechaza la base, no EF. `DbUpdateException`, con una `PostgresException` adentro: SqlState **23001** (la clave foránea es `RESTRICT`), restricción `FK_Bacheos_Tramos_TramoId`.
  - **La navegación sin `Include`** (T-N2.7.5): `Tramo` está en null aunque `TramoId` tenga valor. Si después el mismo contexto lee el tramo, la navegación se completa sola.
  - **El contexto dentro de un Singleton** (T-N2.7.1): con `ValidateOnBuild`, `BuildServiceProvider` falla con una `AggregateException`, y la prueba comprueba que su mensaje dice `Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext'`. Con `AddScoped`, cada ámbito tiene su propio contexto. Esas dos pruebas no piden base: corren en el paso 3, sin salida detallada.
  - **Sin la variable de la conexión** (paso 5), las pruebas con base quedan ignoradas: no buscan otra conexión, y nunca borran una base que no sea la suya.
- **El tramo entra por el adaptador.** Cada prueba siembra el tramo con `TramoRepository` y `UnidadDeTrabajo`. Es la primera vez que corren contra una base, y la clave foránea en la sombra queda completa: `RutaCodigo: 'RN9999' FK` en `LongView`.
- **Un detalle que se ve:** el bacheo recién creado dice «km 3.25», y el leído de la base, «km 3.250». La columna tiene precisión 9,3, y el valor vuelve con tres decimales.
- **Lo que no muestra:** las migraciones (la base se crea con `EnsureCreated`), la restricción de valores de la superficie, la transacción explícita, ni el caso de uso y el endpoint del alta de un bacheo.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base. La salida de cada prueba con base aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) cambian en cada corrida. La última línea es la hora de fin.

```text
2026-12-09T06:28:26+00:00
base lista a los 0 s

### 1. La solución entera: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N2.14-Seguimiento-Y-Relaciones.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Application.Tests/EJ-N2.14.Tramos.Application.Tests.csproj (in 234 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Domain.Tests/EJ-N2.14.Tramos.Domain.Tests.csproj (in 234 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.WebAPI/EJ-N2.14.Tramos.WebAPI.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.WebAPI.Tests/EJ-N2.14.Tramos.WebAPI.Tests.csproj (in 65 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Panel/EJ-N2.14.Tramos.Panel.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure/EJ-N2.14.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain/EJ-N2.14.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Contracts/EJ-N2.14.Tramos.Contracts.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Application/EJ-N2.14.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj (in 562 ms).
  EJ-N2.14.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.14.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.14.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N2.14.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.14.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N2.14.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.14.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N2.14.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N2.14.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.14.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.77
[rc=0]

### 2. Referencias y paquetes: Infrastructure sigue sin proveedor; el proveedor está sólo en sus pruebas
$ dotnet list src/EJ-N2.14.Tramos.Domain/EJ-N2.14.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.14.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]

$ dotnet list src/EJ-N2.14.Tramos.Infrastructure/EJ-N2.14.Tramos.Infrastructure.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.14.Tramos.Infrastructure' has the following package references
   [net10.0]: 
   Top-level Package                    Requested   Resolved
   > Microsoft.EntityFrameworkCore      10.0.12     10.0.12 

[rc=0]

$ dotnet list tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.14.Tramos.Infrastructure.Tests' has the following package references
   [net10.0]: 
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Microsoft.NET.Test.Sdk                        17.14.0     17.14.0 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   > NUnit                                         4.3.2       4.3.2   
   > NUnit3TestAdapter                             5.0.0       5.0.0   

[rc=0]

$ dotnet list tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj package --include-transitive | grep -E "EntityFrameworkCore|Npgsql "
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   > Microsoft.EntityFrameworkCore                              10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  
[rc=0]

### 3. Las pruebas que no piden base
$ dotnet test EJ-N2.14-Seguimiento-Y-Relaciones.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 19 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    42, Skipped:     0, Total:    42, Duration: 29 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 404 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14, Duration: 464 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 4. Las pruebas con base: estados, SQL y fallas (con la salida de cada prueba)
$ dotnet test tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 8 of 8 NUnit test cases using Current Discovery mode, Non-Explicit run
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = 93470201-052b-4cd6-be82-539c897a8585
-- Estados después de leer el tramo:
   tramo RN99990020       Unchanged
   El bacheo recién creado, antes de Add: Detached
-- Estados después de Add y antes de SaveChangesAsync:
   bacheo en km 3.25      Added
   tramo RN99990020       Unchanged
SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
     VALUES (@p0, @p1, @p2, @p3, @p4);
     @p0 = 4939aa0c-dd46-47dc-a673-076a06260385
     @p1 = 1.80
     @p2 = 1
     @p3 = 3.25
     @p4 = 93470201-052b-4cd6-be82-539c897a8585
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   tramo RN99990020       Unchanged
   bacheo en km 3.25      Unchanged

SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
     FROM "Bacheos" AS b
     WHERE b."Id" = @id
     LIMIT 2
     @id = 032bcdd7-aa64-42b4-b8d0-4bee35145fb7
-- Estados después de Remove:
   bacheo en km 3.250     Deleted
SQL> DELETE FROM "Bacheos"
     WHERE "Id" = @p0;
     @p0 = 032bcdd7-aa64-42b4-b8d0-4bee35145fb7
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   (el contexto no sigue ninguna entidad)
   El bacheo borrado, ahora: Detached

SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Bacheos" AS b
     INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
     WHERE b."Id" = @id
     LIMIT 2
     @id = 686be314-b203-4a7d-92f4-bc4df60bf21c
-- Estados después de leer el bacheo con su tramo (Include):
   bacheo en km 3.250     Unchanged
   tramo RN99990020       Unchanged
-- Estados después de cambiar el área dos veces:
   bacheo en km 3.250     Modified  (propiedades modificadas: AreaM2)
   tramo RN99990020       Unchanged
   ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):
   Bacheo {Id: 686be314-b203-4a7d-92f4-bc4df60bf21c} Modified
    Id: '686be314-b203-4a7d-92f4-bc4df60bf21c' PK
    AreaM2: 2.40 Modified Originally 1.80
    Estado: 'Detectado'
    ProgresivaKm: 3.250
    TramoId: '0fd81824-720b-4eda-9d13-5801138e4ded' FK
  Tramo: {Id: 0fd81824-720b-4eda-9d13-5801138e4ded}
Tramo {Id: 0fd81824-720b-4eda-9d13-5801138e4ded} Unchanged
    Id: '0fd81824-720b-4eda-9d13-5801138e4ded' PK
    Codigo: 'RN99990020'
    ProgresivaDestinoKm: 12.500
    ProgresivaOrigenKm: 0.000
    RutaCodigo: 'RN9999' FK
    Superficie: 'Pavimentada'

SQL> UPDATE "Bacheos" SET "AreaM2" = @p0
     WHERE "Id" = @p1;
     @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
     @p0 = 2.40
   SaveChangesAsync devolvió 1
   El mismo bacheo pasa a reparado (mismo contexto):
-- Estados después de MarcarReparado:
   bacheo en km 3.250     Modified  (propiedades modificadas: Estado)
   tramo RN99990020       Unchanged
SQL> UPDATE "Bacheos" SET "Estado" = @p0
     WHERE "Id" = @p1;
     @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
     @p0 = 2
   SaveChangesAsync devolvió 1
   Leído con un contexto nuevo: área 2.40 m², Reparado

SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = 8968a192-de08-415a-b295-56da3365376b
-- Estados después de Remove del tramo:
   tramo RN99990020       Deleted
SQL (falló)> DELETE FROM "Tramos"
     WHERE "Id" = @p0;
     @p0 = 8968a192-de08-415a-b295-56da3365376b
   DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
   adentro, PostgresException: SqlState 23001, restricción FK_Bacheos_Tramos_TramoId
   update or delete on table "Tramos" violates RESTRICT setting of foreign key constraint "FK_Bacheos_Tramos_TramoId" on table "Bacheos"

SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = c38c1c9b-ecc2-4133-ab40-1f1b394869a5
   SaveChangesAsync devolvió 0; el bacheo nuevo está Detached
SQL> SELECT count(*)::int
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @_tramoId
     @_tramoId = c38c1c9b-ecc2-4133-ab40-1f1b394869a5
   Bacheos del tramo en la base: 0

  Passed Alta_el_bacheo_pasa_de_Detached_a_Added_y_a_Unchanged_con_un_INSERT [1 s]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @_tramoId
      LIMIT 2
      @_tramoId = 93470201-052b-4cd6-be82-539c897a8585
 -- Estados después de leer el tramo:
    tramo RN99990020       Unchanged
    El bacheo recién creado, antes de Add: Detached
 -- Estados después de Add y antes de SaveChangesAsync:
    bacheo en km 3.25      Added
    tramo RN99990020       Unchanged
 SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
      VALUES (@p0, @p1, @p2, @p3, @p4);
      @p0 = 4939aa0c-dd46-47dc-a673-076a06260385
      @p1 = 1.80
      @p2 = 1
      @p3 = 3.25
      @p4 = 93470201-052b-4cd6-be82-539c897a8585
    SaveChangesAsync devolvió 1
 -- Estados después de SaveChangesAsync:
    tramo RN99990020       Unchanged
    bacheo en km 3.25      Unchanged


  Passed Baja_el_bacheo_pasa_a_Deleted_con_un_DELETE_y_despues_el_contexto_lo_suelta [204 ms]
  Standard Output Messages:
 SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
      FROM "Bacheos" AS b
      WHERE b."Id" = @id
      LIMIT 2
      @id = 032bcdd7-aa64-42b4-b8d0-4bee35145fb7
 -- Estados después de Remove:
    bacheo en km 3.250     Deleted
 SQL> DELETE FROM "Bacheos"
      WHERE "Id" = @p0;
      @p0 = 032bcdd7-aa64-42b4-b8d0-4bee35145fb7
    SaveChangesAsync devolvió 1
 -- Estados después de SaveChangesAsync:
    (el contexto no sigue ninguna entidad)
    El bacheo borrado, ahora: Detached


  Passed Edicion_dos_cambios_de_la_misma_propiedad_salen_en_un_solo_UPDATE_y_el_tramo_no_cambia [196 ms]
  Standard Output Messages:
 SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Bacheos" AS b
      INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
      WHERE b."Id" = @id
      LIMIT 2
      @id = 686be314-b203-4a7d-92f4-bc4df60bf21c
 -- Estados después de leer el bacheo con su tramo (Include):
    bacheo en km 3.250     Unchanged
    tramo RN99990020       Unchanged
 -- Estados después de cambiar el área dos veces:
    bacheo en km 3.250     Modified  (propiedades modificadas: AreaM2)
    tramo RN99990020       Unchanged
    ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):
    Bacheo {Id: 686be314-b203-4a7d-92f4-bc4df60bf21c} Modified
     Id: '686be314-b203-4a7d-92f4-bc4df60bf21c' PK
     AreaM2: 2.40 Modified Originally 1.80
     Estado: 'Detectado'
     ProgresivaKm: 3.250
     TramoId: '0fd81824-720b-4eda-9d13-5801138e4ded' FK
   Tramo: {Id: 0fd81824-720b-4eda-9d13-5801138e4ded}
 Tramo {Id: 0fd81824-720b-4eda-9d13-5801138e4ded} Unchanged
     Id: '0fd81824-720b-4eda-9d13-5801138e4ded' PK
     Codigo: 'RN99990020'
     ProgresivaDestinoKm: 12.500
     ProgresivaOrigenKm: 0.000
     RutaCodigo: 'RN9999' FK
     Superficie: 'Pavimentada'
 
 SQL> UPDATE "Bacheos" SET "AreaM2" = @p0
      WHERE "Id" = @p1;
      @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
      @p0 = 2.40
    SaveChangesAsync devolvió 1
    El mismo bacheo pasa a reparado (mismo contexto):
 -- Estados después de MarcarReparado:
    bacheo en km 3.250     Modified  (propiedades modificadas: Estado)
    tramo RN99990020       Unchanged
 SQL> UPDATE "Bacheos" SET "Estado" = @p0
      WHERE "Id" = @p1;
      @p1 = 686be314-b203-4a7d-92f4-bc4df60bf21c
      @p0 = 2
    SaveChangesAsync devolvió 1
    Leído con un contexto nuevo: área 2.40 m², Reparado


  Passed Falla_borrar_un_tramo_con_bacheos_lo_rechaza_la_base_y_no_EF_Core [135 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @_tramoId
      LIMIT 2
      @_tramoId = 8968a192-de08-415a-b295-56da3365376b
 -- Estados después de Remove del tramo:
    tramo RN99990020       Deleted
 SQL (falló)> DELETE FROM "Tramos"
      WHERE "Id" = @p0;
      @p0 = 8968a192-de08-415a-b295-56da3365376b
    DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
    adentro, PostgresException: SqlState 23001, restricción FK_Bacheos_Tramos_TramoId
    update or delete on table "Tramos" violates RESTRICT setting of foreign key constraint "FK_Bacheos_Tramos_TramoId" on table "Bacheos"


  Passed Falla_si_se_olvida_el_Add_SaveChanges_devuelve_cero_y_el_bacheo_no_llega_a_la_base [378 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @_tramoId
      LIMIT 2
      @_tramoId = c38c1c9b-ecc2-4133-ab40-1f1b394869a5
    SaveChangesAsync devolvió 0; el bacheo nuevo está Detached
 SQL> SELECT count(*)::int
      FROM "Bacheos" AS b
      WHERE b."TramoId" = @_tramoId
      @_tramoId = c38c1c9b-ecc2-4133-ab40-1f1b394869a5
    Bacheos del tramo en la base: 0


SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @_tramoId
     LIMIT 2
     @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
   Sin Include: TramoId es el del tramo; Tramo = null
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @_tramoId
     LIMIT 2
     @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
   Después de leer el tramo con el mismo contexto: Tramo = RN99990020

SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Bacheos" AS b
     INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
     WHERE b."TramoId" = @_tramoId
     ORDER BY b."ProgresivaKm"
     @_tramoId = 09cb3a25-72b1-4459-ac45-66aad93c3a22
   bacheo en km 1.100, área 0.75 m², tramo RN99990020
   bacheo en km 3.250, área 1.80 m², tramo RN99990020
-- Estados después de la consulta con Include:
   bacheo en km 1.100     Unchanged
   tramo RN99990020       Unchanged
   bacheo en km 3.250     Unchanged

SQL> SELECT t0."Codigo", t0."ProgresivaOrigenKm", t0."ProgresivaDestinoKm", t0."Id", b."ProgresivaKm", b."AreaM2", b."Estado", b."Id"
     FROM (
         SELECT t."Codigo", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm", t."Id"
         FROM "Tramos" AS t
         WHERE t."Id" = @_tramoId
         LIMIT 2
     ) AS t0
     LEFT JOIN "Bacheos" AS b ON t0."Id" = b."TramoId"
     ORDER BY t0."Id", b."ProgresivaKm"
     @_tramoId = cd18c065-2dab-4323-8f87-5ce451a0f16b
   RN99990020 (km 0.000 a 12.500): 2 bacheos
     km 3.250, área 1.80 m², Detectado
     km 9.400, área 3.20 m², Detectado
-- Estados después de la proyección:
   (el contexto no sigue ninguna entidad)

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Falla_sin_Include_la_navegacion_queda_en_null_aunque_la_clave_tenga_valor [250 ms]
  Standard Output Messages:
 SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
      FROM "Bacheos" AS b
      WHERE b."TramoId" = @_tramoId
      LIMIT 2
      @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
    Sin Include: TramoId es el del tramo; Tramo = null
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @_tramoId
      LIMIT 2
      @_tramoId = 9a903c1b-9ccf-4d94-9872-41eaf271c396
    Después de leer el tramo con el mismo contexto: Tramo = RN99990020


  Passed Include_trae_cada_bacheo_con_su_tramo_en_un_JOIN_y_el_contexto_sigue_todo [310 ms]
  Standard Output Messages:
 SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Bacheos" AS b
      INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
      WHERE b."TramoId" = @_tramoId
      ORDER BY b."ProgresivaKm"
      @_tramoId = 09cb3a25-72b1-4459-ac45-66aad93c3a22
    bacheo en km 1.100, área 0.75 m², tramo RN99990020
    bacheo en km 3.250, área 1.80 m², tramo RN99990020
 -- Estados después de la consulta con Include:
    bacheo en km 1.100     Unchanged
    tramo RN99990020       Unchanged
    bacheo en km 3.250     Unchanged


  Passed La_proyeccion_trae_el_tramo_con_sus_bacheos_sin_seguir_ninguna_entidad [212 ms]
  Standard Output Messages:
 SQL> SELECT t0."Codigo", t0."ProgresivaOrigenKm", t0."ProgresivaDestinoKm", t0."Id", b."ProgresivaKm", b."AreaM2", b."Estado", b."Id"
      FROM (
          SELECT t."Codigo", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm", t."Id"
          FROM "Tramos" AS t
          WHERE t."Id" = @_tramoId
          LIMIT 2
      ) AS t0
      LEFT JOIN "Bacheos" AS b ON t0."Id" = b."TramoId"
      ORDER BY t0."Id", b."ProgresivaKm"
      @_tramoId = cd18c065-2dab-4323-8f87-5ce451a0f16b
    RN99990020 (km 0.000 a 12.500): 2 bacheos
      km 3.250, área 1.80 m², Detectado
      km 9.400, área 3.20 m², Detectado
 -- Estados después de la proyección:
    (el contexto no sigue ninguna entidad)



Test Run Successful.
Total tests: 8
     Passed: 8
 Total time: 3.8997 Seconds
[rc=0]

### 5. Falla provocada: las pruebas con base, sin la variable de la conexión
$ env -u ConnectionStrings__TramosPruebas dotnet test tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Alta_el_bacheo_pasa_de_Detached_a_Added_y_a_Unchanged_con_un_INSERT [11 ms]
  Skipped Baja_el_bacheo_pasa_a_Deleted_con_un_DELETE_y_despues_el_contexto_lo_suelta [11 ms]
  Skipped Edicion_dos_cambios_de_la_misma_propiedad_salen_en_un_solo_UPDATE_y_el_tramo_no_cambia [11 ms]
  Skipped Falla_borrar_un_tramo_con_bacheos_lo_rechaza_la_base_y_no_EF_Core [11 ms]
  Skipped Falla_si_se_olvida_el_Add_SaveChanges_devuelve_cero_y_el_bacheo_no_llega_a_la_base [11 ms]
  Skipped Falla_sin_Include_la_navegacion_queda_en_null_aunque_la_clave_tenga_valor [11 ms]
  Skipped Include_trae_cada_bacheo_con_su_tramo_en_un_JOIN_y_el_contexto_sigue_todo [11 ms]
  Skipped La_proyeccion_trae_el_tramo_con_sus_bacheos_sin_seguir_ninguna_entidad [11 ms]

Skipped! - Failed:     0, Passed:     0, Skipped:     8, Total:     8, Duration: 12 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 6. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.14-Seguimiento-Y-Relaciones.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.


Passed!  - Failed:     0, Passed:    42, Skipped:     0, Total:    42, Duration: 39 msPassed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 20 ms - Tramos.Domain.Tests.dll (net10.0)
 - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/tests/EJ-N2.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 365 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:28:50+00:00
```
