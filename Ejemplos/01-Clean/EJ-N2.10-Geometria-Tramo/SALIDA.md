# EJ-N2.10 · Salida

La línea del tramo en PostgreSQL con PostGIS (T-N2.2.3), sobre una copia de EJ-N2.7 completo. Una sola corrida, sobre la carpeta como está en el repo.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:51:31 a 06:52:45 (hora de Argentina; 09:51:31 a 09:52:45 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`: PostgreSQL 18.7, PostGIS 3.7.0 y PROJ 9.9.0 (paso 9).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: en Domain, `NetTopologySuite` 2.6.0; en Infrastructure, `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 y `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 10.0.3. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **La migración `Geometria`** se generó antes, con la misma imagen y sin base, con esta orden; los dos archivos y la instantánea actualizada se copiaron a `src/EJ-N2.10.Tramos.Infrastructure/Persistence/Migrations/` sin editarlos. `Inicial` es la de EJ-N2.7, sin tocar:

```bash
dotnet ef migrations add Geometria --project src/EJ-N2.10.Tramos.Infrastructure \
  --startup-project src/EJ-N2.10.Tramos.WebAPI --output-dir Persistence/Migrations
```

- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-10-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-10-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-10-pg
```

- **Una diferencia con esas órdenes:** en esta corrida los dos contenedores se vieron por la red por omisión de Docker, y el SDK llegó a la base por la IP interna de su contenedor, no por `localhost`. Esa IP aparece dos veces en el paso 8 y se reemplazó por `<ip-de-la-base>`; es la única edición de la salida. Lo demás no cambia: mismas imágenes, mismas bases, mismo usuario.
- **Las dos bases:** `tramos` es la de la aplicación y de `dotnet ef` (variable `ConnectionStrings__Tramos`); `tramos_pruebas`, la de las pruebas (variable `ConnectionStrings__TramosPruebas`), que cada prueba borra y vuelve a crear. El usuario, las claves y la cuenta `app_tramos` de la sonda son los de una base de prueba, ILUSTRATIVOS.
- **Los sistemas de referencia son ILUSTRATIVOS,** hasta que el organismo complete el dato: la línea se guarda en EPSG:4326 y se mide en metros en EPSG:5348 (POSGAR 2007 / Argentina faja 6). La línea, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`, es la del tramo sintético del complemento de Entorno (EJ-N6.6). El nombre `Geometria` también es ILUSTRATIVO: el diccionario de datos v1 no trae la geometría.
- **Red:** el SDK sale a internet sólo para el restore de NuGet y de la herramienta. **Volúmenes:** ninguno.
- **Las fallas provocadas:** la del paso 7 cambia un archivo (el `diff` muestra la línea, que se repone con la orden siguiente; el `diff` da `rc=1` porque los archivos difieren); las demás son pruebas que esperan el error.
- **En las líneas `$`** las órdenes salen sin las comillas con que se escribieron (`--filter "Category!=Base"` aparece como `--filter Category!=Base`).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | `dotnet list … package` de Domain e Infrastructure, y `grep` de las líneas de la geometría | 0 | Domain: sólo `NetTopologySuite` 2.6.0. Infrastructure: EF Core y Relational 10.0.12, Npgsql 10.0.3 y su complemento NetTopologySuite 10.0.3, que trae `Npgsql.NetTopologySuite` 10.0.3 y `NetTopologySuite.IO.PostGis` 2.1.0. Tres líneas de código: la propiedad en `Tramo.cs:36`, `HasColumnType` en `TramoConfiguration.cs:59` y `UseNetTopologySuite` en `DependencyInjection.cs:27` |
| 3 | `dotnet tool restore` y la migración `Geometria` | 0 | `Up`: `AlterDatabase()` con la anotación `Npgsql:PostgresExtension:postgis` y `AddColumn<LineString>` de tipo `geometry(LineString, 4326)`, que admite nulo. `Down`, al revés |
| 4 | `dotnet ef migrations script Inicial Geometria` | 0 | `CREATE EXTENSION IF NOT EXISTS postgis;` y `ALTER TABLE "Tramos" ADD "Geometria" geometry(LineString, 4326);`, más la fila del historial, en una transacción |
| 5 | `dotnet test --filter "Category!=Base"` | 0 | 62 en verde, sin base: 36 en Domain, 8 en Application, 16 en Infrastructure y 2 en WebAPI |
| 6 | Las dos pruebas de la geometría sin base, con su salida | 0 | La columna del modelo y la extensión que pide. **Falla provocada:** el proveedor sin `UseNetTopologySuite`: `InvalidOperationException`, «The 'LineString' property 'Tramo.Geometria' could not be mapped to the database type 'geometry(LineString, 4326)'…» |
| 7 | **Falla provocada:** la prueba de referencias del Domain sin la excepción de NetTopologySuite | **1** | `Expected: <empty> But was: < "NetTopologySuite" >`. Se repone el archivo |
| 8 | `dotnet ef database update`, `migrations list` y `has-pending-model-changes` | 0 | Crea `tramos` y aplica `Inicial` y `Geometria` (con `CREATE EXTENSION IF NOT EXISTS postgis`); las dos, aplicadas; sin cambios pendientes |
| 9 | Las seis pruebas de la geometría contra PostGIS, con su salida | 0 | 6 de 6, abajo, en «Lo que sirve a quien escribe» |
| 10 | Estado final, `dotnet test` | 0 | 75 en verde: 36, 8, 29 y 2 |

## Lo que sirve a quien escribe

- **Qué hace falta** (T-N2.2.3, «¿qué paquete y qué llamada suma la geometría al proveedor?»): un paquete en Infrastructure, `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite`; una llamada, `npgsql => npgsql.UseNetTopologySuite()` dentro de `UseNpgsql`; la propiedad `LineString?` en la entidad, y su columna con tipo y sistema de referencia, `HasColumnType("geometry(LineString, 4326)")`. La migración que sale de eso le pide a la base la extensión (`CREATE EXTENSION IF NOT EXISTS postgis`, pasos 3 y 4): la cita de `NPG-NTS` dice que desde EF 6.0 eso es automático, y aquí se ve.
- **Sin `UseNetTopologySuite`,** el modelo no se arma: la excepción sale al pedir el modelo, antes de tocar la base (paso 6).
- **El Domain ahora tiene un paquete.** `LineString` es de NetTopologySuite, y la prueba de referencias del Domain se pone en rojo apenas Domain lo usa (paso 7). La solución del ejemplo es una excepción declarada en la prueba: NetTopologySuite es una biblioteca de geometría, no de persistencia. Es una decisión de diseño que el texto puede discutir.
- **La aplicación no escribe la línea.** El alta con el caso de uso deja `Geometria` en `NULL`; la línea la carga QGIS directo en la tabla (aquí, con el SQL que escribiría QGIS) y la aplicación la lee como `LineString`, SRID 4326, dos puntos. El `INSERT` de EF Core nombra **todas** las columnas mapeadas, también `Geometria`, con `NULL` (paso 9).
- **El sistema de referencia en la imagen:** EPSG:5348 está en `spatial_ref_sys` de `postgis/postgis:18-3.7`, «POSGAR 2007 / Argentina 6», con `+proj=tmerc +lat_0=-90 +lon_0=-57 … +x_0=6500000 … +units=m`. El meridiano central de la faja es -57°; la línea está a -58,4°.
- **«¿Por qué el largo de mi tramo dio 0,05?»** (el contraste de T-N9.2.3). Medida en su sistema de guardado, la línea mide **0,05385164807134093**: son grados, no kilómetros. Da lo mismo en la aplicación, con `Geometria.Length` de NetTopologySuite, que en la base, con LINQ: EF Core traduce `t.Geometria.Length` a `ST_Length(t."Geometria")`. En metros:

  | Cómo | Largo |
  | --- | --- |
  | `ST_Length(Geometria)`, en 4326 | 0,05385164807134093 (grados) |
  | `ST_Length(ST_Transform(Geometria, 5348))`, en el plano de la faja | 5.095,457234365804 m |
  | `ST_Length(Geometria::geography)`, sobre el elipsoide | 5.094,458996192575 m |
  | Diferencia 5348 − geography | 0,998 m (0,0196 %) |
  | El largo por progresivas del tramo (`LongitudKm`), otro dato | 5,100 km |

  Los 5.094 m de geography son los mismos que mostró EJ-N6.6 con la misma línea. Quién calcula el largo en metros: la base (la aplicación, con NetTopologySuite, sólo da grados).
- **Lo que rechaza la columna** (falla provocada, como lo escribiría QGIS): un punto, **22023** «Geometry type (Point) does not match column type (LineString)»; la línea en 5348, **22023** «Geometry SRID (5348) does not match column SRID (4326)». La línea **sin** sistema de referencia (SRID 0) **entró**, y quedó guardada con SRID 4326.
- **Sonda de permisos para T-N2.2.2** (la cuenta App «no toca geometría»), con una cuenta `app_tramos` de prueba:
  1. `INSERT` y `UPDATE` sólo sobre las columnas sin la línea: el alta con EF Core falla, **42501** «permission denied for table Tramos», porque el `INSERT` nombra `Geometria` aunque vaya `NULL`.
  2. `INSERT` sobre todas las columnas y `UPDATE` sin la línea: el alta entra (la línea en `NULL`) y la misma cuenta no puede cargar la línea, **42501**.
- **Lo que esta corrida no muestra:** el índice espacial, la consulta por cercanía o por cruce, QGIS de verdad (aquí se imita con SQL) y el autor de la línea (U-N2.5). El permiso de borrar y de cambiar la estructura de la cuenta App no se probó.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió, salvo la IP del paso 8 (arriba). Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin. La salida de cada prueba con base aparece dos veces: mientras corre y en `Standard Output Messages`; el orden en que NUnit imprime lo de mientras corre no es el de las pruebas. Los identificadores (Guid) cambian en cada corrida.

```text
2026-12-09T09:51:31+00:00
### 1. El SDK y la solución entera
$ dotnet --version
10.0.403
[rc=0]
$ dotnet build EJ-N2.10-Geometria-Tramo.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/EJ-N2.10.Tramos.Infrastructure.Tests.csproj (in 11.64 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.WebAPI.Tests/EJ-N2.10.Tramos.WebAPI.Tests.csproj (in 11.64 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/EJ-N2.10.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Application.Tests/EJ-N2.10.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Panel/EJ-N2.10.Tramos.Panel.csproj (in 798 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Infrastructure/EJ-N2.10.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/EJ-N2.10.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Contracts/EJ-N2.10.Tramos.Contracts.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Application/EJ-N2.10.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.WebAPI/EJ-N2.10.Tramos.WebAPI.csproj (in 8.04 sec).
  EJ-N2.10.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.10.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.10.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.10.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N2.10.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N2.10.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N2.10.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.10.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N2.10.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.10.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:28.96
[rc=0]
### 2. Los paquetes de Domain e Infrastructure, y las líneas que suman la geometría
$ dotnet list src/EJ-N2.10.Tramos.Domain/EJ-N2.10.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.10.Tramos.Domain' has the following package references
   [net10.0]: 
   Top-level Package       Requested   Resolved
   > NetTopologySuite      2.6.0       2.6.0   

[rc=0]
$ dotnet list src/EJ-N2.10.Tramos.Infrastructure/EJ-N2.10.Tramos.Infrastructure.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.10.Tramos.Infrastructure' has the following package references
   [net10.0]: 
   Top-level Package                                             Requested   Resolved
   > Microsoft.EntityFrameworkCore                               10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                    10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL                       10.0.3      10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite      10.0.3      10.0.3  

[rc=0]
$ dotnet list src/EJ-N2.10.Tramos.Infrastructure/EJ-N2.10.Tramos.Infrastructure.csproj package --include-transitive | grep -E 'NetTopologySuite|Npgsql '
   > Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite      10.0.3      10.0.3  
   > NetTopologySuite                                           2.6.0   
   > NetTopologySuite.IO.PostGis                                2.1.0   
   > Npgsql                                                     10.0.3  
   > Npgsql.NetTopologySuite                                    10.0.3  
[rc=0]
$ grep -rn -E 'UseNetTopologySuite|HasColumnType|LineString' src --include=*.cs | grep -v '/Migrations/'
src/EJ-N2.10.Tramos.Domain/Tramo.cs:36:    public LineString? Geometria { get; private set; }
src/EJ-N2.10.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs:56:        // la base rechaza un punto o una línea de otro sistema. Sin HasColumnType, la columna sería
src/EJ-N2.10.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs:59:            .HasColumnType($"geometry(LineString, {SridDeGuardado})")
src/EJ-N2.10.Tramos.Infrastructure/DependencyInjection.cs:22:        // La geometría (EJ-N2.10): UseNetTopologySuite le suma al proveedor los tipos de NetTopologySuite,
src/EJ-N2.10.Tramos.Infrastructure/DependencyInjection.cs:23:        // como la LineString del tramo, y su traducción a las columnas y funciones de PostGIS.
src/EJ-N2.10.Tramos.Infrastructure/DependencyInjection.cs:27:            npgsql => npgsql.UseNetTopologySuite()));
[rc=0]
### 3. La migración Geometria, generada con dotnet ef migrations add Geometria
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ cat src/EJ-N2.10.Tramos.Infrastructure/Persistence/Migrations/*_Geometria.cs
﻿using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Geometria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.AddColumn<LineString>(
                name: "Geometria",
                table: "Tramos",
                type: "geometry(LineString, 4326)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Geometria",
                table: "Tramos");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
[rc=0]
### 4. El SQL de la migración Geometria, para leer antes de aplicar
$ dotnet ef migrations script Inicial Geometria --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build
START TRANSACTION;
CREATE EXTENSION IF NOT EXISTS postgis;

ALTER TABLE "Tramos" ADD "Geometria" geometry(LineString, 4326);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209091324_Geometria', '10.0.12');

COMMIT;


[rc=0]
### 5. Las pruebas que no piden base
$ dotnet test EJ-N2.10-Geometria-Tramo.slnx --no-build --filter Category!=Base
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 24 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 41 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 602 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
### 6. La geometría en el modelo, sin base, con la salida de cada prueba (falla provocada: sin UseNetTopologySuite)
$ dotnet test tests/EJ-N2.10.Tramos.Infrastructure.Tests --no-build --filter FullyQualifiedName~GeometriaSinBaseTests --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
Tramo.Geometria: tipo .NET LineString, columna «Geometria» geometry(LineString, 4326), admite nulo: True
Extensiones que el modelo le pide a la base: Npgsql:PostgresExtension:postgis

InvalidOperationException: The 'LineString' property 'Tramo.Geometria' could not be mapped to the database type 'geometry(LineString, 4326)' because the database provider does not support mapping 'LineString' properties to 'geometry(LineString, 4326)' columns. Consider mapping to a different database type or converting the property value to a type supported by the database using a value converter. See https://aka.ms/efcore-docs-value-converters for more information. Alternately, exclude the property from the model using the '[NotMapped]' attribute or by using 'EntityTypeBuilder.Ignore' in 'OnModelCreating'.

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Con_UseNetTopologySuite_la_linea_es_una_columna_geometry_LineString_4326_y_el_modelo_pide_PostGIS [637 ms]
  Standard Output Messages:
 Tramo.Geometria: tipo .NET LineString, columna «Geometria» geometry(LineString, 4326), admite nulo: True
 Extensiones que el modelo le pide a la base: Npgsql:PostgresExtension:postgis


  Passed Falla_sin_UseNetTopologySuite_el_proveedor_no_sabe_guardar_una_LineString [31 ms]
  Standard Output Messages:
 InvalidOperationException: The 'LineString' property 'Tramo.Geometria' could not be mapped to the database type 'geometry(LineString, 4326)' because the database provider does not support mapping 'LineString' properties to 'geometry(LineString, 4326)' columns. Consider mapping to a different database type or converting the property value to a type supported by the database using a value converter. See https://aka.ms/efcore-docs-value-converters for more information. Alternately, exclude the property from the model using the '[NotMapped]' attribute or by using 'EntityTypeBuilder.Ignore' in 'OnModelCreating'.



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.2769 Seconds
[rc=0]
### 7. Falla provocada: la prueba de referencias del Domain, sin la excepción de NetTopologySuite
$ sed -i 's/var permitidas = new\[\] { "NetTopologySuite" };/var permitidas = new string[0];/' tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs && diff /tmp/referencias.bak tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs
18c18
<         var permitidas = new[] { "NetTopologySuite" };
---
>         var permitidas = new string[0];
[rc=1]
$ dotnet test tests/EJ-N2.10.Tramos.Domain.Tests --filter FullyQualifiedName~ReferenciasDelDominioTests
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N2.10.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/src/EJ-N2.10.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.10.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [14 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System") && !permitidas.Contains(nombre)), Is.Empty)
  Expected: <empty>
  But was:  < "NetTopologySuite" >

  Stack Trace:
     at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 19

1)    at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 19



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 14 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=1]
$ cp /tmp/referencias.bak tests/EJ-N2.10.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs && dotnet build tests/EJ-N2.10.Tramos.Domain.Tests -v q -nologo | tail -3
    0 Error(s)

Time Elapsed 00:00:01.18
[rc=0]
### 8. La base: dotnet ef database update aplica Inicial y Geometria
$ dotnet ef database update --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://<ip-de-la-base>:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://<ip-de-la-base>:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (28ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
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
      Applying migration '20261209091324_Geometria'.
Applying migration '20261209091324_Geometria'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (202ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE EXTENSION IF NOT EXISTS postgis;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD "Geometria" geometry(LineString, 4326);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209091324_Geometria', '10.0.12');
Done.
[rc=0]
$ dotnet ef migrations list --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (18ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209091324_Geometria
[rc=0]
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]
### 9. La geometría contra PostgreSQL con PostGIS, con la salida de cada prueba
$ dotnet test tests/EJ-N2.10.Tramos.Infrastructure.Tests --no-build --filter Category=Base&FullyQualifiedName~GeometriaTests --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
Alta desde la aplicación (caso de uso):
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
     @p0 = 35bebb96-f3d9-4c84-9c23-ccd2c911df7f
     @p1 = 'RN99990020'
     @p2 = NULL
     @p3 = 25.1
     @p4 = 20
     @p5 = 'RN9999'
     @p6 = 1
Después del alta: Geometria = null

QGIS carga la línea, con SQL:
SQL> UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
Filas cambiadas: 1

La aplicación lee el tramo:
SQL> SELECT t."Id", t."Codigo", t."Geometria", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @id
     LIMIT 2
     @id = 35bebb96-f3d9-4c84-9c23-ccd2c911df7f
Geometria: NetTopologySuite.Geometries.LineString, SRID 4326, 2 puntos: LINESTRING (-58.4 -34.6, -58.35 -34.62)

1. En la aplicación, con NetTopologySuite (Geometria.Length):
SQL> SELECT t."Id", t."Codigo", t."Geometria", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @id
     LIMIT 2
     @id = 1ed5d59a-a5a7-4750-a5bc-c0429c901726
   0.05385164807134093

2. En la base, con una consulta LINQ (t.Geometria.Length):
SQL> SELECT ST_Length(t."Geometria")
     FROM "Tramos" AS t
     WHERE t."Id" = @id
     LIMIT 2
     @id = 1ed5d59a-a5a7-4750-a5bc-c0429c901726
   0.05385164807134093

3. En la base, con SQL: en grados, transformada a EPSG:5348 y como geography:
   ST_Length(Geometria)                      = 0.05385164807134093   (grados)
   ST_Length(ST_Transform(Geometria, 5348))  = 5095.457234365804   (metros, en el plano de la faja)
   ST_Length(Geometria::geography)           = 5094.458996192575   (metros, sobre el elipsoide)
   Diferencia 5348 - geography: 0.998 m (0.0196 %)
   Largo por progresivas (LongitudKm): 5.100 km

  Passed El_alta_desde_la_aplicacion_no_trae_linea_y_la_linea_que_carga_QGIS_la_lee_la_aplicacion [1 s]
  Standard Output Messages:
 Alta desde la aplicación (caso de uso):
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9999'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 SQL> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
      @p0 = 35bebb96-f3d9-4c84-9c23-ccd2c911df7f
      @p1 = 'RN99990020'
      @p2 = NULL
      @p3 = 25.1
      @p4 = 20
      @p5 = 'RN9999'
      @p6 = 1
 Después del alta: Geometria = null
 
 QGIS carga la línea, con SQL:
 SQL> UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
 Filas cambiadas: 1
 
 La aplicación lee el tramo:
 SQL> SELECT t."Id", t."Codigo", t."Geometria", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 2
      @id = 35bebb96-f3d9-4c84-9c23-ccd2c911df7f
 Geometria: NetTopologySuite.Geometries.LineString, SRID 4326, 2 puntos: LINESTRING (-58.4 -34.6, -58.35 -34.62)


  Passed El_largo_de_la_linea_en_grados_y_en_metros [1 s]
  Standard Output Messages:
 1. En la aplicación, con NetTopologySuite (Geometria.Length):
 SQL> SELECT t."Id", t."Codigo", t."Geometria", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 2
      @id = 1ed5d59a-a5a7-4750-a5bc-c0429c901726
    0.05385164807134093
 
 2. En la base, con una consulta LINQ (t.Geometria.Length):
 SQL> SELECT ST_Length(t."Geometria")
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 2
      @id = 1ed5d59a-a5a7-4750-a5bc-c0429c901726
    0.05385164807134093
 
 3. En la base, con SQL: en grados, transformada a EPSG:5348 y como geography:
    ST_Length(Geometria)                      = 0.05385164807134093   (grados)
    ST_Length(ST_Transform(Geometria, 5348))  = 5095.457234365804   (metros, en el plano de la faja)
    ST_Length(Geometria::geography)           = 5094.458996192575   (metros, sobre el elipsoide)
    Diferencia 5348 - geography: 0.998 m (0.0196 %)
    Largo por progresivas (LongitudKm): 5.100 km


PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0 · PROJ 9.9.0 NETWORK_ENABLED=OFF URL_ENDPOINT=https://cdn.proj.org USER_WRITABLE_DIRECTORY=/var/lib/postgresql/.local/share/proj DATABASE_PATH=/usr/share/proj/proj.db
4326 · EPSG:4326 · WGS 84 · +proj=longlat +datum=WGS84 +no_defs 
5348 · EPSG:5348 · POSGAR 2007 / Argentina 6 · +proj=tmerc +lat_0=-90 +lon_0=-57 +k=1 +x_0=6500000 +y_0=0 +ellps=GRS80 +towgs84=0,0,0,0,0,0,0 +units=m +no_defs 

Un punto, en 4326:
   SqlState 22023: Geometry type (Point) does not match column type (LineString)
La misma línea, en 5348:
   SqlState 22023: Geometry SRID (5348) does not match column SRID (4326)
La misma línea, sin SRC (SRID 0):
   entró (1 fila); ST_SRID de lo guardado: 4326

Extensión: postgis 3.7.0
Columna de geometría: Tramos.Geometria · tipo LINESTRING · SRID 4326

  Passed El_SRC_5348_esta_en_spatial_ref_sys_de_la_imagen [388 ms]
  Standard Output Messages:
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0 · PROJ 9.9.0 NETWORK_ENABLED=OFF URL_ENDPOINT=https://cdn.proj.org USER_WRITABLE_DIRECTORY=/var/lib/postgresql/.local/share/proj DATABASE_PATH=/usr/share/proj/proj.db
 4326 · EPSG:4326 · WGS 84 · +proj=longlat +datum=WGS84 +no_defs 
 5348 · EPSG:5348 · POSGAR 2007 / Argentina 6 · +proj=tmerc +lat_0=-90 +lon_0=-57 +k=1 +x_0=6500000 +y_0=0 +ellps=GRS80 +towgs84=0,0,0,0,0,0,0 +units=m +no_defs 


  Passed Falla_la_columna_rechaza_un_punto_y_una_linea_de_otro_SRC [400 ms]
  Standard Output Messages:
 Un punto, en 4326:
    SqlState 22023: Geometry type (Point) does not match column type (LineString)
 La misma línea, en 5348:
    SqlState 22023: Geometry SRID (5348) does not match column SRID (4326)
 La misma línea, sin SRC (SRID 0):
    entró (1 fila); ST_SRID de lo guardado: 4326


  Passed La_migracion_dejo_la_extension_PostGIS_y_la_columna_con_tipo_y_SRC [343 ms]
  Standard Output Messages:
 Extensión: postgis 3.7.0
 Columna de geometría: Tramos.Geometria · tipo LINESTRING · SRID 4326


1. app_tramos: INSERT y UPDATE en Tramos sólo sobre las columnas sin la línea. Alta con EF Core:
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
     @p0 = 449843a4-b0c0-453d-ae00-c734827657bd
     @p1 = 'RN99990020'
     @p2 = NULL
     @p3 = 25.1
     @p4 = 20
     @p5 = 'RN9999'
     @p6 = 1
   DbUpdateException; la base respondió SqlState 42501: permission denied for table Tramos

2. app_tramos: INSERT en todas las columnas; UPDATE, sin la línea. Alta con EF Core:
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
     @p0 = 83ff8516-5669-4c62-8e23-96bc6afbe4c2
     @p1 = 'RN99990020'
     @p2 = NULL
     @p3 = 25.1
     @p4 = 20
     @p5 = 'RN9999'
     @p6 = 1
   el alta entró, con la línea en NULL
   La misma cuenta intenta cargar la línea, con SQL:
   SqlState 42501: permission denied for table Tramos

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Sonda_de_permisos_la_cuenta_de_la_aplicacion_sin_permiso_sobre_la_linea [488 ms]
  Standard Output Messages:
 1. app_tramos: INSERT y UPDATE en Tramos sólo sobre las columnas sin la línea. Alta con EF Core:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9999'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
      @p0 = 449843a4-b0c0-453d-ae00-c734827657bd
      @p1 = 'RN99990020'
      @p2 = NULL
      @p3 = 25.1
      @p4 = 20
      @p5 = 'RN9999'
      @p6 = 1
    DbUpdateException; la base respondió SqlState 42501: permission denied for table Tramos
 
 2. app_tramos: INSERT en todas las columnas; UPDATE, sin la línea. Alta con EF Core:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9999'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 SQL> INSERT INTO "Tramos" ("Id", "Codigo", "Geometria", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
      @p0 = 83ff8516-5669-4c62-8e23-96bc6afbe4c2
      @p1 = 'RN99990020'
      @p2 = NULL
      @p3 = 25.1
      @p4 = 20
      @p5 = 'RN9999'
      @p6 = 1
    el alta entró, con la línea en NULL
    La misma cuenta intenta cargar la línea, con SQL:
    SqlState 42501: permission denied for table Tramos



Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 4.9241 Seconds
[rc=0]
### 10. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.10-Geometria-Tramo.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 25 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 35 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/tests/EJ-N2.10.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 500 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    29, Skipped:     0, Total:    29, Duration: 6 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
2026-12-09T09:52:45+00:00
```
