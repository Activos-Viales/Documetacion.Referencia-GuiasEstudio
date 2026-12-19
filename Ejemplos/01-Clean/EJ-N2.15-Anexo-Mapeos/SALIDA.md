# EJ-N2.15 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 02:14:56 a 02:15:35 (hora de Argentina; 05:14:56 a 05:15:35 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18 con PostGIS 3.7.0).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: la combinación de referencia, EF Core 10.0.12 (con `Design` y `Relational` en la misma versión) y Npgsql 10.0.3, con su `NetTopologySuite`. Después, la combinación vigente, EF Core 10.0.16 con Npgsql 10.0.4, cambiando las versiones en `Directory.Packages.props` y reponiéndolas al final (paso 7). En las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0.
- **La herramienta** `dotnet-ef` 10.0.12 sale del manifiesto de la raíz del repo, `.config/dotnet-tools.json` (paso 1).
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo, desde la carpeta del ejemplo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-15-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432, la conexión que el programa usa si no hay ANEXO_PG
docker run --rm -it --network container:ej-n2-15-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-15-pg
```

- **Red:** el SDK usa la red del contenedor de la base, y sale a internet sólo para el restore. **Volúmenes:** ninguno. Una base por fila (`anexo_fila01` a `anexo_fila13`) y una por cada falla.
- **Las órdenes del paso 6 y del paso 7 cambian archivos** del ejemplo, y el mismo paso los repone: la migración de la falla se borra, y `Directory.Packages.props` vuelve a su copia.
- **En las líneas `$`** no se ven las comillas de la orden: `--logger "console;verbosity=normal"` sale como `--logger console;verbosity=normal`. Al escribirla, van. **En los pasos 4 y 7 tampoco se ve la redirección:** las 13 filas fueron a `/tmp/anexo-a.txt` (paso 4, que después muestra el archivo) y a `/tmp/anexo-b.txt` (paso 7, por eso `-- filas` sale vacío), los dos archivos que compara el paso 8. La tercera corrida (pasos 13 a 16) repite los tres pasos con la redirección a la vista y da lo mismo: el archivo de la referencia es igual, línea por línea, a lo que muestra el paso 4, y el `diff` es el del paso 8.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet tool restore` y `dotnet tool list --local` | 0 | `dotnet-ef` 10.0.12, del manifiesto `/repo/.config/dotnet-tools.json` (la raíz del repo) |
| 2 | `dotnet build` y `dotnet list package --include-transitive` | 0 | 0 avisos, 0 errores. Design, Relational, EF Core y sus piezas, en 10.0.12; Npgsql en 10.0.3 |
| 3 | `dotnet test` y `dotnet ef dbcontext list` | 0 | 13 de 13: cada fila tiene una migración, `…_Inicial`, y su modelo no cambió desde entonces. La herramienta encuentra los 13 contextos y los 2 de la falla |
| 4 | Las 13 filas contra la base: script, `MigrateAsync`, el catálogo de la base y la comprobación | 0 | las 13 migran y corren |
| 5 | **Falla provocada** de T-N2.7.4: TPT y TPC con un objeto de valor | 0 | ver abajo |
| 6 | `dotnet ef migrations add` del contexto de la falla (TPT) | 0 | **no falla**: la herramienta genera la migración. Con TPC y con el registro de EF Core, en la segunda corrida (pasos 10 a 12) |
| 7 | La combinación vigente: build, pruebas, las 13 filas y la falla | 0 | 0 avisos; 13 de 13; el mismo resultado |
| 8 | `diff` de las 13 filas entre las dos combinaciones, sin la primera línea (las versiones) | 1 | sólo cambian las 13 líneas del historial de migraciones: `'10.0.12'` → `'10.0.16'` |

## Lo que sirve a quien escribe

**Qué queda en la base, fila por fila** (medido en el catálogo de PostgreSQL):

| Fila | Lo medido |
| --- | --- |
| 1 Uno a muchos | `"TramoId"` en `Bacheos`, con `FK_Bacheos_Tramos_TramoId … ON DELETE CASCADE` (la convención para una relación obligatoria) e índice `IX_Bacheos_TramoId` |
| 2 Uno a uno | **Índice único** `IX_Fichas_TramoId`: la segunda ficha del mismo tramo la rechaza la base, 23505 |
| 3 Muchos a muchos | Tabla de unión `CampaniaTramo` (`CampaniasId`, `TramosId`, clave de las dos), sin clase: en el modelo es una entidad de tipo `Dictionary<string, object>` |
| 4 Objeto de valor | Columnas **`Progresiva_InicioKm` y `Progresiva_FinKm`**, `numeric(9,3)`, en `Tramos` |
| 5 TPH | Una tabla `Elementos` con la columna `Tipo` (`character varying(20)`) y la progresiva como objeto de valor. La inspección de un elemento inexistente: 23503 |
| 6 TPT | `Elementos` y una tabla por tipo (`Alcantarilla`, `Bacheo`, `SenalVertical`, en singular: sin `DbSet` propio, EF usa el nombre de la clase), cada una con FK de `Id` a `Elementos`. La inspección de un elemento inexistente: 23503 |
| 7 TPC | **Sin tabla** `Elementos`: cada tipo con todas sus columnas. La consulta, `UNION ALL`. **Sin FK** desde `Inspecciones`: la inspección de un elemento inexistente **se guarda** |
| 8 Clave compuesta | `PK_Valores` sobre las dos columnas: el mismo código en dos catálogos se guarda; repetido en el mismo, 23505 |
| 9 Índice único | `IX_Tramos_Codigo` único: el código repetido, 23505 |
| 10 Conversión | `"Estado" character varying(20)`; la base guarda `Reparado`, y el filtro de la consulta compara con el texto |
| 11 Geometría | Extensión `postgis 3.7.0` (la crea la migración); `Linea` `geometry(LineString,4326)`, `Referencia` `geometry` (sin tipo: acepta un polígono). **Una línea con SRID 0 se guardó** en la columna de 4326, y quedó con SRID 4326: la base le puso el de la columna (`ST_SRID`, tercera corrida, paso 18) |
| 12 Filtro global | Sólo la columna `DadoDeBaja`. Con el filtro, 1 bacheo; con `IgnoreQueryFilters`, 2; leyendo la tabla directo (como QGIS), 2 |
| 13 Proyección | Nada en la base. La entidad entera trae `CostoInternoPorKm`; la proyección pide sólo `Codigo` y la resta de las progresivas, y no sigue ninguna entidad |

**La falla de T-N2.7.4.** Con EF Core 10, una jerarquía con TPT o TPC y la progresiva como objeto de valor (`ComplexProperty`) **no se rechaza al configurarla**: el modelo se arma, `GenerateCreateScript` y `EnsureCreated` crean el esquema y `dotnet ef migrations add` genera la migración, con TPT (paso 6) y con TPC (paso 10), sin error. Con el registro de EF Core encendido (`LogTo`), tampoco hay ninguna advertencia, ni en `Warning` ni en `Debug` (pasos 11 y 12). Lo que falla es después:
- **TPT:** las columnas `Progresiva_*` quedan en `Elementos` y el alta guarda las 6 filas, pero la consulta no se traduce: `InvalidOperationException: Sequence contains more than one element`.
- **TPC:** el esquema **no tiene las columnas de la progresiva** en ninguna tabla, y el alta guarda 3 filas **perdiendo la progresiva sin avisar**; la consulta falla con `NullReferenceException`.

Por eso, en la 10, con TPT o TPC la progresiva va en columnas propias (filas 6 y 7). La guía de EF Core 11 lo dice así: «until now these features could not be used on entities with TPT (table-per-type) or TPC (table-per-concrete-type) inheritance» (https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew, abierta el 2026-12-09).

**Las dos combinaciones de versiones,** con base: migran, guardan y consultan las 13 filas con el mismo resultado, y la falla es la misma. La diferencia medida es sólo la versión que queda en el historial de migraciones. Las migraciones generadas con 10.0.12 se aplican sin cambios con 10.0.16, y su modelo no cambia (las 13 pruebas pasan con las dos).

**Lo que no muestra:** la fila 11 no prueba un SRID distinto de 0 ni otro tipo de geometría en la columna tipada; la fila 1 no prueba el borrado en cascada.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos, y dentro del programa, las filas. La primera línea es la hora de inicio. Los identificadores (Guid) y los nombres de las migraciones de la falla cambian en cada corrida.

```text
2026-12-09T05:14:56+00:00

### 1. La herramienta dotnet-ef, del manifiesto de la raíz del repo
$ dotnet --version
10.0.403
[rc=0]

$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]

$ dotnet tool list --local
Package Id      Version      Commands       Manifest                       
---------------------------------------------------------------------------
dotnet-ef       10.0.12      dotnet-ef      /repo/.config/dotnet-tools.json
[rc=0]


### 2. Compila, y los paquetes de EF Core (Relational en la versión de EF Core)
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/EJ-N2.15.Anexo.Mapeos.Tests.csproj (in 2.84 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 4.47 sec).
  EJ-N2.15.Anexo.Mapeos -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll
  EJ-N2.15.Anexo.Mapeos.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.84
[rc=0]

$ dotnet list src/EJ-N2.15.Anexo.Mapeos package --include-transitive | grep -E "EntityFrameworkCore|Npgsql"
   > Microsoft.EntityFrameworkCore.Design                        10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                    10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL                       10.0.3      10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite      10.0.3      10.0.3  
   > Microsoft.EntityFrameworkCore                              10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  
   > Npgsql.NetTopologySuite                                    10.0.3  
[rc=0]


### 3. Las pruebas: cada fila tiene su migración y su modelo no cambió (sin base)
$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build --logger console;verbosity=normal
Test run for /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll
   NUnit3TestExecutor discovered 13 of 13 NUnit test cases using Current Discovery mode, Non-Explicit run
Uno a muchos · Tramo y sus bacheos: 20261209033651_Inicial

Uno a uno · Tramo y su ficha de superficie: 20261209033653_Inicial

Muchos a muchos · Tramos y campañas: 20261209033656_Inicial

Objeto de valor · Progresiva de inicio y fin: 20261209033659_Inicial

Herencia TPH · Elementos en una tabla: 20261209033702_Inicial

Herencia TPT · Una tabla por tipo: 20261209033704_Inicial

Herencia TPC · Una tabla por tipo concreto: 20261209033707_Inicial

Clave compuesta · Valor de catálogo por catálogo y código: 20261209033709_Inicial

Índice único · Código del tramo: 20261209033712_Inicial

  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 01 · Uno a muchos · Tramo y sus bacheos) [428 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 02 · Uno a uno · Tramo y su ficha de superficie) [27 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 03 · Muchos a muchos · Tramos y campañas) [70 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 04 · Objeto de valor · Progresiva de inicio y fin) [24 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 05 · Herencia TPH · Elementos en una tabla) [46 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 06 · Herencia TPT · Una tabla por tipo) [17 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 07 · Herencia TPC · Una tabla por tipo concreto) [12 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 08 · Clave compuesta · Valor de catálogo por catálogo y código) [11 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 09 · Índice único · Código del tramo) [5 ms]
Conversión · Estado del bacheo como texto: 20261209033714_Inicial

Geometría · Línea del tramo: 20261209033717_Inicial

Filtro global · Baja lógica: 20261209033720_Inicial

Proyección a DTO · Tramo que devuelve la API: 20261209033723_Inicial

NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 10 · Conversión · Estado del bacheo como texto) [32 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 11 · Geometría · Línea del tramo) [40 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 12 · Filtro global · Baja lógica) [6 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 13 · Proyección a DTO · Tramo que devuelve la API) [3 ms]

Test Run Successful.
Total tests: 13
     Passed: 13
 Total time: 1.3617 Seconds
[rc=0]

$ dotnet ef dbcontext list --project src/EJ-N2.15.Anexo.Mapeos --no-build
Anexo.Mapeos.Fila13.Fila13Context
Anexo.Mapeos.Fila12.Fila12Context
Anexo.Mapeos.Fila11.Fila11Context
Anexo.Mapeos.Fila10.Fila10Context
Anexo.Mapeos.Fila09.Fila09Context
Anexo.Mapeos.Fila08.Fila08Context
Anexo.Mapeos.Fila07.Fila07Context
Anexo.Mapeos.Fila06.Fila06Context
Anexo.Mapeos.Fila05.Fila05Context
Anexo.Mapeos.Fila04.Fila04Context
Anexo.Mapeos.Fila03.Fila03Context
Anexo.Mapeos.Fila02.Fila02Context
Anexo.Mapeos.Fila01.Fila01Context
Anexo.Mapeos.Fallas.FallaTptConObjetoDeValorContext
Anexo.Mapeos.Fallas.FallaTpcConObjetoDeValorContext
[rc=0]


### 4. Las 13 filas contra la base: script, migración aplicada, lo que queda en la base y la comprobación
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas
[rc=0]
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

### Fila 1 · Uno a muchos · Tramo y sus bacheos · base anexo_fila01
-- Migraciones del contexto: 20261209033651_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "TramoId" uuid NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033651_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033651_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Bacheos"
     columna Id: uuid, not null
     columna AreaM2: numeric(7,2), not null
     columna TramoId: uuid, not null
     restricción FK_Bacheos_Tramos_TramoId: FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE CASCADE
     restricción Bacheos_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheos_Id_not_null: NOT NULL "Id"
     restricción Bacheos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheos: PRIMARY KEY ("Id")
     índice IX_Bacheos_TramoId: CREATE INDEX "IX_Bacheos_TramoId" ON public."Bacheos" USING btree ("TramoId")
     índice PK_Bacheos: CREATE UNIQUE INDEX "PK_Bacheos" ON public."Bacheos" USING btree ("Id")
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   SQL de Tramos.Include(t => t.Bacheos):
     SELECT t."Id", t."Codigo", b."Id", b."AreaM2", b."TramoId"
     FROM "Tramos" AS t
     LEFT JOIN "Bacheos" AS b ON t."Id" = b."TramoId"
     ORDER BY t."Id"
   leído: RN99990020 con 2 bacheos

### Fila 2 · Uno a uno · Tramo y su ficha de superficie · base anexo_fila02
-- Migraciones del contexto: 20261209033653_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Fichas" (
       "Id" uuid NOT NULL,
       "Superficie" character varying(20) NOT NULL,
       "AnchoM" numeric(5,2) NOT NULL,
       "TramoId" uuid NOT NULL,
       CONSTRAINT "PK_Fichas" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Fichas_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE UNIQUE INDEX "IX_Fichas_TramoId" ON "Fichas" ("TramoId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033653_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033653_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Fichas"
     columna Id: uuid, not null
     columna Superficie: character varying(20), not null
     columna AnchoM: numeric(5,2), not null
     columna TramoId: uuid, not null
     restricción FK_Fichas_Tramos_TramoId: FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE CASCADE
     restricción Fichas_AnchoM_not_null: NOT NULL "AnchoM"
     restricción Fichas_Id_not_null: NOT NULL "Id"
     restricción Fichas_Superficie_not_null: NOT NULL "Superficie"
     restricción Fichas_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Fichas: PRIMARY KEY ("Id")
     índice IX_Fichas_TramoId: CREATE UNIQUE INDEX "IX_Fichas_TramoId" ON public."Fichas" USING btree ("TramoId")
     índice PK_Fichas: CREATE UNIQUE INDEX "PK_Fichas" ON public."Fichas" USING btree ("Id")
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   ¿La base acepta una segunda ficha para el mismo tramo? (contexto nuevo, sin leer la primera)
   rechazado por la base: DbUpdateException → PostgresException 23505, restricción IX_Fichas_TramoId
   duplicate key value violates unique constraint "IX_Fichas_TramoId"

### Fila 3 · Muchos a muchos · Tramos y campañas · base anexo_fila03
-- Migraciones del contexto: 20261209033656_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Campanias" (
       "Id" uuid NOT NULL,
       "Nombre" character varying(60) NOT NULL,
       CONSTRAINT "PK_Campanias" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "CampaniaTramo" (
       "CampaniasId" uuid NOT NULL,
       "TramosId" uuid NOT NULL,
       CONSTRAINT "PK_CampaniaTramo" PRIMARY KEY ("CampaniasId", "TramosId"),
       CONSTRAINT "FK_CampaniaTramo_Campanias_CampaniasId" FOREIGN KEY ("CampaniasId") REFERENCES "Campanias" ("Id") ON DELETE CASCADE,
       CONSTRAINT "FK_CampaniaTramo_Tramos_TramosId" FOREIGN KEY ("TramosId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_CampaniaTramo_TramosId" ON "CampaniaTramo" ("TramosId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033656_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033656_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "CampaniaTramo"
     columna CampaniasId: uuid, not null
     columna TramosId: uuid, not null
     restricción FK_CampaniaTramo_Campanias_CampaniasId: FOREIGN KEY ("CampaniasId") REFERENCES "Campanias"("Id") ON DELETE CASCADE
     restricción FK_CampaniaTramo_Tramos_TramosId: FOREIGN KEY ("TramosId") REFERENCES "Tramos"("Id") ON DELETE CASCADE
     restricción CampaniaTramo_CampaniasId_not_null: NOT NULL "CampaniasId"
     restricción CampaniaTramo_TramosId_not_null: NOT NULL "TramosId"
     restricción PK_CampaniaTramo: PRIMARY KEY ("CampaniasId", "TramosId")
     índice IX_CampaniaTramo_TramosId: CREATE INDEX "IX_CampaniaTramo_TramosId" ON public."CampaniaTramo" USING btree ("TramosId")
     índice PK_CampaniaTramo: CREATE UNIQUE INDEX "PK_CampaniaTramo" ON public."CampaniaTramo" USING btree ("CampaniasId", "TramosId")
   tabla "Campanias"
     columna Id: uuid, not null
     columna Nombre: character varying(60), not null
     restricción Campanias_Id_not_null: NOT NULL "Id"
     restricción Campanias_Nombre_not_null: NOT NULL "Nombre"
     restricción PK_Campanias: PRIMARY KEY ("Id")
     índice PK_Campanias: CREATE UNIQUE INDEX "PK_Campanias" ON public."Campanias" USING btree ("Id")
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   la entidad de unión que EF arma sola: «CampaniaTramo», tipo Dictionary`2
   leída: «Relevamiento de otoño» con 2 tramos

### Fila 4 · Objeto de valor · Progresiva de inicio y fin · base anexo_fila04
-- Migraciones del contexto: 20261209033659_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       "Progresiva_FinKm" numeric(9,3) NOT NULL,
       "Progresiva_InicioKm" numeric(9,3) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033659_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033659_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     columna Progresiva_FinKm: numeric(9,3), not null
     columna Progresiva_InicioKm: numeric(9,3), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción Tramos_Progresiva_FinKm_not_null: NOT NULL "Progresiva_FinKm"
     restricción Tramos_Progresiva_InicioKm_not_null: NOT NULL "Progresiva_InicioKm"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   SQL de Tramos.Where(t => t.Progresiva.FinKm > 10):
     SELECT t."Id", t."Codigo", t."Progresiva_FinKm", t."Progresiva_InicioKm"
     FROM "Tramos" AS t
     WHERE t."Progresiva_FinKm" > 10.0
   leído: RN99990020, Progresiva { InicioKm = 0.000, FinKm = 12.500 }

### Fila 5 · Herencia TPH · Elementos en una tabla · base anexo_fila05
-- Migraciones del contexto: 20261209033702_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Elementos" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Tipo" character varying(20) NOT NULL,
       "Progresiva_FinKm" numeric(9,3) NOT NULL,
       "Progresiva_InicioKm" numeric(9,3) NOT NULL,
       "DiametroM" numeric(4,2),
       "AreaM2" numeric(7,2),
       "Leyenda" character varying(60),
       CONSTRAINT "PK_Elementos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Inspecciones" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspecciones" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Inspecciones_Elementos_ElementoId" FOREIGN KEY ("ElementoId") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Inspecciones_ElementoId" ON "Inspecciones" ("ElementoId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033702_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033702_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Elementos"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna Tipo: character varying(20), not null
     columna Progresiva_FinKm: numeric(9,3), not null
     columna Progresiva_InicioKm: numeric(9,3), not null
     columna DiametroM: numeric(4,2), null
     columna AreaM2: numeric(7,2), null
     columna Leyenda: character varying(60), null
     restricción Elementos_Id_not_null: NOT NULL "Id"
     restricción Elementos_Progresiva_FinKm_not_null: NOT NULL "Progresiva_FinKm"
     restricción Elementos_Progresiva_InicioKm_not_null: NOT NULL "Progresiva_InicioKm"
     restricción Elementos_Tipo_not_null: NOT NULL "Tipo"
     restricción Elementos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Elementos: PRIMARY KEY ("Id")
     índice PK_Elementos: CREATE UNIQUE INDEX "PK_Elementos" ON public."Elementos" USING btree ("Id")
   tabla "Inspecciones"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción FK_Inspecciones_Elementos_ElementoId: FOREIGN KEY ("ElementoId") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Inspecciones_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspecciones_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspecciones_Id_not_null: NOT NULL "Id"
     restricción PK_Inspecciones: PRIMARY KEY ("Id")
     índice IX_Inspecciones_ElementoId: CREATE INDEX "IX_Inspecciones_ElementoId" ON public."Inspecciones" USING btree ("ElementoId")
     índice PK_Inspecciones: CREATE UNIQUE INDEX "PK_Inspecciones" ON public."Inspecciones" USING btree ("Id")
-- Comprobación:
   SQL de Elementos (todos los tipos):
     SELECT e."Id", e."Tipo", e."TramoId", e."DiametroM", e."AreaM2", e."Leyenda", e."Progresiva_FinKm", e."Progresiva_InicioKm"
     FROM "Elementos" AS e
   SQL de Elementos.OfType<Bacheo>():
     SELECT e."Id", e."Tipo", e."TramoId", e."AreaM2", e."Progresiva_FinKm", e."Progresiva_InicioKm"
     FROM "Elementos" AS e
     WHERE e."Tipo" = 'bacheo'
   leídos: Bacheo, SenalVertical, Alcantarilla
   ¿La base acepta una inspección de un elemento que no existe?
   rechazado por la base: DbUpdateException → PostgresException 23503, restricción FK_Inspecciones_Elementos_ElementoId
   insert or update on table "Inspecciones" violates foreign key constraint "FK_Inspecciones_Elementos_ElementoId"

### Fila 6 · Herencia TPT · Una tabla por tipo · base anexo_fila06
-- Migraciones del contexto: 20261209033704_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Elementos" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "ProgresivaInicioKm" numeric(9,3) NOT NULL,
       "ProgresivaFinKm" numeric(9,3) NOT NULL,
       CONSTRAINT "PK_Elementos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "DiametroM" numeric(4,2) NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Alcantarilla_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheo_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   CREATE TABLE "Inspecciones" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspecciones" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Inspecciones_Elementos_ElementoId" FOREIGN KEY ("ElementoId") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "Leyenda" character varying(60) NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_SenalVertical_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Inspecciones_ElementoId" ON "Inspecciones" ("ElementoId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033704_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033704_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna DiametroM: numeric(4,2), not null
     restricción FK_Alcantarilla_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna AreaM2: numeric(7,2), not null
     restricción FK_Bacheo_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Elementos"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna ProgresivaInicioKm: numeric(9,3), not null
     columna ProgresivaFinKm: numeric(9,3), not null
     restricción Elementos_Id_not_null: NOT NULL "Id"
     restricción Elementos_ProgresivaFinKm_not_null: NOT NULL "ProgresivaFinKm"
     restricción Elementos_ProgresivaInicioKm_not_null: NOT NULL "ProgresivaInicioKm"
     restricción Elementos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Elementos: PRIMARY KEY ("Id")
     índice PK_Elementos: CREATE UNIQUE INDEX "PK_Elementos" ON public."Elementos" USING btree ("Id")
   tabla "Inspecciones"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción FK_Inspecciones_Elementos_ElementoId: FOREIGN KEY ("ElementoId") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Inspecciones_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspecciones_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspecciones_Id_not_null: NOT NULL "Id"
     restricción PK_Inspecciones: PRIMARY KEY ("Id")
     índice IX_Inspecciones_ElementoId: CREATE INDEX "IX_Inspecciones_ElementoId" ON public."Inspecciones" USING btree ("ElementoId")
     índice PK_Inspecciones: CREATE UNIQUE INDEX "PK_Inspecciones" ON public."Inspecciones" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna Leyenda: character varying(60), not null
     restricción FK_SenalVertical_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- Comprobación:
   SQL de Elementos (todos los tipos):
     SELECT e."Id", e."ProgresivaFinKm", e."ProgresivaInicioKm", e."TramoId", a."DiametroM", b."AreaM2", s."Leyenda", CASE
         WHEN s."Id" IS NOT NULL THEN 'SenalVertical'
         WHEN b."Id" IS NOT NULL THEN 'Bacheo'
         WHEN a."Id" IS NOT NULL THEN 'Alcantarilla'
     END AS "Discriminator"
     FROM "Elementos" AS e
     LEFT JOIN "Alcantarilla" AS a ON e."Id" = a."Id"
     LEFT JOIN "Bacheo" AS b ON e."Id" = b."Id"
     LEFT JOIN "SenalVertical" AS s ON e."Id" = s."Id"
   SQL de Elementos.OfType<Bacheo>():
     SELECT e."Id", e."ProgresivaFinKm", e."ProgresivaInicioKm", e."TramoId", b."AreaM2", CASE
         WHEN b."Id" IS NOT NULL THEN 'Bacheo'
     END AS "Discriminator"
     FROM "Elementos" AS e
     LEFT JOIN "Bacheo" AS b ON e."Id" = b."Id"
     WHERE b."Id" IS NOT NULL
   leídos: Bacheo, SenalVertical, Alcantarilla
   ¿La base acepta una inspección de un elemento que no existe?
   rechazado por la base: DbUpdateException → PostgresException 23503, restricción FK_Inspecciones_Elementos_ElementoId
   insert or update on table "Inspecciones" violates foreign key constraint "FK_Inspecciones_Elementos_ElementoId"

### Fila 7 · Herencia TPC · Una tabla por tipo concreto · base anexo_fila07
-- Migraciones del contexto: 20261209033707_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "ProgresivaInicioKm" numeric(9,3) NOT NULL,
       "ProgresivaFinKm" numeric(9,3) NOT NULL,
       "DiametroM" numeric(4,2) NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "ProgresivaInicioKm" numeric(9,3) NOT NULL,
       "ProgresivaFinKm" numeric(9,3) NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Inspecciones" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspecciones" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "ProgresivaInicioKm" numeric(9,3) NOT NULL,
       "ProgresivaFinKm" numeric(9,3) NOT NULL,
       "Leyenda" character varying(60) NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id")
   );
   
   CREATE INDEX "IX_Inspecciones_ElementoId" ON "Inspecciones" ("ElementoId");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033707_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033707_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna ProgresivaInicioKm: numeric(9,3), not null
     columna ProgresivaFinKm: numeric(9,3), not null
     columna DiametroM: numeric(4,2), not null
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción Alcantarilla_ProgresivaFinKm_not_null: NOT NULL "ProgresivaFinKm"
     restricción Alcantarilla_ProgresivaInicioKm_not_null: NOT NULL "ProgresivaInicioKm"
     restricción Alcantarilla_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna ProgresivaInicioKm: numeric(9,3), not null
     columna ProgresivaFinKm: numeric(9,3), not null
     columna AreaM2: numeric(7,2), not null
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción Bacheo_ProgresivaFinKm_not_null: NOT NULL "ProgresivaFinKm"
     restricción Bacheo_ProgresivaInicioKm_not_null: NOT NULL "ProgresivaInicioKm"
     restricción Bacheo_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Inspecciones"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción Inspecciones_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspecciones_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspecciones_Id_not_null: NOT NULL "Id"
     restricción PK_Inspecciones: PRIMARY KEY ("Id")
     índice IX_Inspecciones_ElementoId: CREATE INDEX "IX_Inspecciones_ElementoId" ON public."Inspecciones" USING btree ("ElementoId")
     índice PK_Inspecciones: CREATE UNIQUE INDEX "PK_Inspecciones" ON public."Inspecciones" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna ProgresivaInicioKm: numeric(9,3), not null
     columna ProgresivaFinKm: numeric(9,3), not null
     columna Leyenda: character varying(60), not null
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción SenalVertical_ProgresivaFinKm_not_null: NOT NULL "ProgresivaFinKm"
     restricción SenalVertical_ProgresivaInicioKm_not_null: NOT NULL "ProgresivaInicioKm"
     restricción SenalVertical_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- Comprobación:
   SQL de Elementos (todos los tipos):
     SELECT a."Id", a."ProgresivaFinKm", a."ProgresivaInicioKm", a."TramoId", a."DiametroM", NULL AS "AreaM2", NULL::character varying(60) AS "Leyenda", 'Alcantarilla' AS "Discriminator"
     FROM "Alcantarilla" AS a
     UNION ALL
     SELECT b."Id", b."ProgresivaFinKm", b."ProgresivaInicioKm", b."TramoId", NULL AS "DiametroM", b."AreaM2", NULL AS "Leyenda", 'Bacheo' AS "Discriminator"
     FROM "Bacheo" AS b
     UNION ALL
     SELECT s."Id", s."ProgresivaFinKm", s."ProgresivaInicioKm", s."TramoId", NULL AS "DiametroM", NULL AS "AreaM2", s."Leyenda", 'SenalVertical' AS "Discriminator"
     FROM "SenalVertical" AS s
   SQL de Elementos.OfType<Bacheo>():
     SELECT b."Id", b."ProgresivaFinKm", b."ProgresivaInicioKm", b."TramoId", b."AreaM2", 'Bacheo' AS "Discriminator"
     FROM "Bacheo" AS b
   leídos: Bacheo, SenalVertical, Alcantarilla
   ¿La base acepta una inspección de un elemento que no existe?
   guardado: 1 filas

### Fila 8 · Clave compuesta · Valor de catálogo por catálogo y código · base anexo_fila08
-- Migraciones del contexto: 20261209033709_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Valores" (
       "Catalogo" character varying(30) NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       "Descripcion" character varying(100) NOT NULL,
       CONSTRAINT "PK_Valores" PRIMARY KEY ("Catalogo", "Codigo")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033709_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033709_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Valores"
     columna Catalogo: character varying(30), not null
     columna Codigo: character varying(10), not null
     columna Descripcion: character varying(100), not null
     restricción Valores_Catalogo_not_null: NOT NULL "Catalogo"
     restricción Valores_Codigo_not_null: NOT NULL "Codigo"
     restricción Valores_Descripcion_not_null: NOT NULL "Descripcion"
     restricción PK_Valores: PRIMARY KEY ("Catalogo", "Codigo")
     índice PK_Valores: CREATE UNIQUE INDEX "PK_Valores" ON public."Valores" USING btree ("Catalogo", "Codigo")
-- Comprobación:
   el mismo código «PAV» en dos catálogos: guardado
   ¿Y el mismo catálogo con el mismo código otra vez? (contexto nuevo)
   rechazado por la base: DbUpdateException → PostgresException 23505, restricción PK_Valores
   duplicate key value violates unique constraint "PK_Valores"

### Fila 9 · Índice único · Código del tramo · base anexo_fila09
-- Migraciones del contexto: 20261209033712_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033712_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033712_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice IX_Tramos_Codigo: CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON public."Tramos" USING btree ("Codigo")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   ¿La base acepta un segundo tramo con el mismo código? (contexto nuevo)
   rechazado por la base: DbUpdateException → PostgresException 23505, restricción IX_Tramos_Codigo
   duplicate key value violates unique constraint "IX_Tramos_Codigo"

### Fila 10 · Conversión · Estado del bacheo como texto · base anexo_fila10
-- Migraciones del contexto: 20261209033714_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "Estado" character varying(20) NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033714_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033714_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Bacheos"
     columna Id: uuid, not null
     columna AreaM2: numeric(7,2), not null
     columna Estado: character varying(20), not null
     restricción Bacheos_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheos_Estado_not_null: NOT NULL "Estado"
     restricción Bacheos_Id_not_null: NOT NULL "Id"
     restricción PK_Bacheos: PRIMARY KEY ("Id")
     índice PK_Bacheos: CREATE UNIQUE INDEX "PK_Bacheos" ON public."Bacheos" USING btree ("Id")
-- Comprobación:
   lo que guarda la base: Reparado
   SQL de Bacheos.Where(b => b.Estado == EstadoDeBacheo.Reparado):
     SELECT b."Id", b."AreaM2", b."Estado"
     FROM "Bacheos" AS b
     WHERE b."Estado" = 'Reparado'

### Fila 11 · Geometría · Línea del tramo · base anexo_fila11
-- Migraciones del contexto: 20261209033717_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE EXTENSION IF NOT EXISTS postgis;
   
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       "Linea" geometry(LineString, 4326) NOT NULL,
       "Referencia" geometry,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033717_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033717_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   extensiones: postgis 3.7.0
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     columna Linea: geometry(LineString,4326), not null
     columna Referencia: geometry, null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción Tramos_Linea_not_null: NOT NULL "Linea"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   leído: RN99990020, LINESTRING (-60.7 -31.6, -60.65 -31.58) (SRID 4326); referencia POINT (-60.68 -31.59)
   ¿La base acepta una línea sin SRID (0) en la columna declarada con 4326?
   guardado: 1 filas
   ¿Y un polígono en la columna sin tipo declarado?
   guardado: 1 filas

### Fila 12 · Filtro global · Baja lógica · base anexo_fila12
-- Migraciones del contexto: 20261209033720_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "DadoDeBaja" boolean NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033720_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033720_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Bacheos"
     columna Id: uuid, not null
     columna AreaM2: numeric(7,2), not null
     columna DadoDeBaja: boolean, not null
     restricción Bacheos_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheos_DadoDeBaja_not_null: NOT NULL "DadoDeBaja"
     restricción Bacheos_Id_not_null: NOT NULL "Id"
     restricción PK_Bacheos: PRIMARY KEY ("Id")
     índice PK_Bacheos: CREATE UNIQUE INDEX "PK_Bacheos" ON public."Bacheos" USING btree ("Id")
-- Comprobación:
   SQL de Bacheos (con el filtro):
     SELECT b."Id", b."AreaM2", b."DadoDeBaja"
     FROM "Bacheos" AS b
     WHERE NOT (b."DadoDeBaja")
   SQL de Bacheos.IgnoreQueryFilters():
     SELECT b."Id", b."AreaM2", b."DadoDeBaja"
     FROM "Bacheos" AS b
   con el filtro: 1 bacheos; sin el filtro: 2
   lo que ve quien lee la tabla directo (QGIS): 2 filas

### Fila 13 · Proyección a DTO · Tramo que devuelve la API · base anexo_fila13
-- Migraciones del contexto: 20261209033723_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       "ProgresivaInicioKm" numeric(9,3) NOT NULL,
       "ProgresivaFinKm" numeric(9,3) NOT NULL,
       "CostoInternoPorKm" numeric(12,2) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261209033723_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261209033723_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     columna ProgresivaInicioKm: numeric(9,3), not null
     columna ProgresivaFinKm: numeric(9,3), not null
     columna CostoInternoPorKm: numeric(12,2), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_CostoInternoPorKm_not_null: NOT NULL "CostoInternoPorKm"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción Tramos_ProgresivaFinKm_not_null: NOT NULL "ProgresivaFinKm"
     restricción Tramos_ProgresivaInicioKm_not_null: NOT NULL "ProgresivaInicioKm"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   SQL de Tramos (la entidad entera):
     SELECT t."Id", t."Codigo", t."CostoInternoPorKm", t."ProgresivaFinKm", t."ProgresivaInicioKm"
     FROM "Tramos" AS t
   SQL de Tramos.Select(t => new TramoResponse(…)):
     SELECT t."Codigo", t."ProgresivaFinKm" - t."ProgresivaInicioKm"
     FROM "Tramos" AS t
   leído: TramoResponse { Codigo = RN99990020, LongitudKm = 12.500 }
   entidades seguidas después de proyectar: 0


### 5. Falla provocada: TPT y TPC con un objeto de valor, paso por paso
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- falla-tpt
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

### Falla: TPT con un objeto de valor (ComplexProperty) · base anexo_fallatptconobjetodevalor
-- a. armar el modelo
   5 entidades
-- b. el script del esquema (GenerateCreateScript)
   CREATE TABLE "Elementos" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Progresiva_FinKm" numeric NOT NULL,
       "Progresiva_InicioKm" numeric NOT NULL,
       CONSTRAINT "PK_Elementos" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "DiametroM" numeric NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Alcantarilla_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheo_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "Inspeccion" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspeccion" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Inspeccion_Elementos_ElementoId" FOREIGN KEY ("ElementoId") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "Leyenda" text NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_SenalVertical_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE INDEX "IX_Inspeccion_ElementoId" ON "Inspeccion" ("ElementoId");
-- c. crear la base (EnsureDeleted y EnsureCreated)
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna DiametroM: numeric, not null
     restricción FK_Alcantarilla_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna AreaM2: numeric, not null
     restricción FK_Bacheo_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Elementos"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna Progresiva_FinKm: numeric, not null
     columna Progresiva_InicioKm: numeric, not null
     restricción Elementos_Id_not_null: NOT NULL "Id"
     restricción Elementos_Progresiva_FinKm_not_null: NOT NULL "Progresiva_FinKm"
     restricción Elementos_Progresiva_InicioKm_not_null: NOT NULL "Progresiva_InicioKm"
     restricción Elementos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Elementos: PRIMARY KEY ("Id")
     índice PK_Elementos: CREATE UNIQUE INDEX "PK_Elementos" ON public."Elementos" USING btree ("Id")
   tabla "Inspeccion"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción FK_Inspeccion_Elementos_ElementoId: FOREIGN KEY ("ElementoId") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Inspeccion_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspeccion_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspeccion_Id_not_null: NOT NULL "Id"
     restricción PK_Inspeccion: PRIMARY KEY ("Id")
     índice IX_Inspeccion_ElementoId: CREATE INDEX "IX_Inspeccion_ElementoId" ON public."Inspeccion" USING btree ("ElementoId")
     índice PK_Inspeccion: CREATE UNIQUE INDEX "PK_Inspeccion" ON public."Inspeccion" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna Leyenda: text, not null
     restricción FK_SenalVertical_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- d. guardar un elemento de cada tipo
   guardado: 6 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: InvalidOperationException: Sequence contains more than one element

### Falla: TPC con un objeto de valor (ComplexProperty) · base anexo_fallatpcconobjetodevalor
-- a. armar el modelo
   5 entidades
-- b. el script del esquema (GenerateCreateScript)
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "DiametroM" numeric NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "AreaM2" numeric NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Inspeccion" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspeccion" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Leyenda" text NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id")
   );
   
   
   CREATE INDEX "IX_Inspeccion_ElementoId" ON "Inspeccion" ("ElementoId");
-- c. crear la base (EnsureDeleted y EnsureCreated)
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna DiametroM: numeric, not null
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción Alcantarilla_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna AreaM2: numeric, not null
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción Bacheo_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Inspeccion"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción Inspeccion_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspeccion_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspeccion_Id_not_null: NOT NULL "Id"
     restricción PK_Inspeccion: PRIMARY KEY ("Id")
     índice IX_Inspeccion_ElementoId: CREATE INDEX "IX_Inspeccion_ElementoId" ON public."Inspeccion" USING btree ("ElementoId")
     índice PK_Inspeccion: CREATE UNIQUE INDEX "PK_Inspeccion" ON public."Inspeccion" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna Leyenda: text, not null
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción SenalVertical_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- d. guardar un elemento de cada tipo
   guardado: 3 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: NullReferenceException: Object reference not set to an instance of an object.
[rc=0]


### 6. La misma falla, con la herramienta: lo que ve quien pide la migración
$ dotnet ef migrations add Falla --context FallaTptConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]

$ ls src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
20261209051522_Falla.Designer.cs
20261209051522_Falla.cs
FallaTptConObjetoDeValorContextModelSnapshot.cs
[rc=0]

$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
[rc=0]


### 7. La combinación vigente (EF Core 10.0.16 con Npgsql 10.0.4): se cambian las versiones y después se reponen
$ cp /repo/Directory.Packages.props /tmp/Directory.Packages.props
[rc=0]

$ sed -i -e s/"Microsoft.EntityFrameworkCore" Version="10.0.12"/"Microsoft.EntityFrameworkCore" Version="10.0.16"/ -e s/"Microsoft.EntityFrameworkCore.Design" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Design" Version="10.0.16"/ -e s/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.16"/ -e s/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4"/ -e s/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4"/ /repo/Directory.Packages.props
[rc=0]

$ grep -n Include="Microsoft.EntityFrameworkCore\|Include="Npgsql /repo/Directory.Packages.props
19:    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
20:    <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16" />
21:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4" />
22:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4" />
30:    <PackageVersion Include="Microsoft.EntityFrameworkCore.Relational" Version="10.0.16" />
98:    <PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.11" />
[rc=0]

$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 1.84 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/EJ-N2.15.Anexo.Mapeos.Tests.csproj (in 1.83 sec).
  EJ-N2.15.Anexo.Mapeos -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll
  EJ-N2.15.Anexo.Mapeos.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.25
[rc=0]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 830 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas
[rc=0]

$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- falla-tpt
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4

### Falla: TPT con un objeto de valor (ComplexProperty) · base anexo_fallatptconobjetodevalor
-- a. armar el modelo
   5 entidades
-- b. el script del esquema (GenerateCreateScript)
   CREATE TABLE "Elementos" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Progresiva_FinKm" numeric NOT NULL,
       "Progresiva_InicioKm" numeric NOT NULL,
       CONSTRAINT "PK_Elementos" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "DiametroM" numeric NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Alcantarilla_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheo_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "Inspeccion" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspeccion" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Inspeccion_Elementos_ElementoId" FOREIGN KEY ("ElementoId") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "Leyenda" text NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_SenalVertical_Elementos_Id" FOREIGN KEY ("Id") REFERENCES "Elementos" ("Id") ON DELETE CASCADE
   );
   
   
   CREATE INDEX "IX_Inspeccion_ElementoId" ON "Inspeccion" ("ElementoId");
-- c. crear la base (EnsureDeleted y EnsureCreated)
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna DiametroM: numeric, not null
     restricción FK_Alcantarilla_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna AreaM2: numeric, not null
     restricción FK_Bacheo_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Elementos"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna Progresiva_FinKm: numeric, not null
     columna Progresiva_InicioKm: numeric, not null
     restricción Elementos_Id_not_null: NOT NULL "Id"
     restricción Elementos_Progresiva_FinKm_not_null: NOT NULL "Progresiva_FinKm"
     restricción Elementos_Progresiva_InicioKm_not_null: NOT NULL "Progresiva_InicioKm"
     restricción Elementos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Elementos: PRIMARY KEY ("Id")
     índice PK_Elementos: CREATE UNIQUE INDEX "PK_Elementos" ON public."Elementos" USING btree ("Id")
   tabla "Inspeccion"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción FK_Inspeccion_Elementos_ElementoId: FOREIGN KEY ("ElementoId") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción Inspeccion_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspeccion_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspeccion_Id_not_null: NOT NULL "Id"
     restricción PK_Inspeccion: PRIMARY KEY ("Id")
     índice IX_Inspeccion_ElementoId: CREATE INDEX "IX_Inspeccion_ElementoId" ON public."Inspeccion" USING btree ("ElementoId")
     índice PK_Inspeccion: CREATE UNIQUE INDEX "PK_Inspeccion" ON public."Inspeccion" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna Leyenda: text, not null
     restricción FK_SenalVertical_Elementos_Id: FOREIGN KEY ("Id") REFERENCES "Elementos"("Id") ON DELETE CASCADE
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- d. guardar un elemento de cada tipo
   guardado: 6 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: InvalidOperationException: Sequence contains more than one element

### Falla: TPC con un objeto de valor (ComplexProperty) · base anexo_fallatpcconobjetodevalor
-- a. armar el modelo
   5 entidades
-- b. el script del esquema (GenerateCreateScript)
   CREATE TABLE "Alcantarilla" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "DiametroM" numeric NOT NULL,
       CONSTRAINT "PK_Alcantarilla" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Bacheo" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "AreaM2" numeric NOT NULL,
       CONSTRAINT "PK_Bacheo" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "Inspeccion" (
       "Id" uuid NOT NULL,
       "Fecha" date NOT NULL,
       "ElementoId" uuid NOT NULL,
       CONSTRAINT "PK_Inspeccion" PRIMARY KEY ("Id")
   );
   
   
   CREATE TABLE "SenalVertical" (
       "Id" uuid NOT NULL,
       "TramoId" uuid NOT NULL,
       "Leyenda" text NOT NULL,
       CONSTRAINT "PK_SenalVertical" PRIMARY KEY ("Id")
   );
   
   
   CREATE INDEX "IX_Inspeccion_ElementoId" ON "Inspeccion" ("ElementoId");
-- c. crear la base (EnsureDeleted y EnsureCreated)
   tabla "Alcantarilla"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna DiametroM: numeric, not null
     restricción Alcantarilla_DiametroM_not_null: NOT NULL "DiametroM"
     restricción Alcantarilla_Id_not_null: NOT NULL "Id"
     restricción Alcantarilla_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Alcantarilla: PRIMARY KEY ("Id")
     índice PK_Alcantarilla: CREATE UNIQUE INDEX "PK_Alcantarilla" ON public."Alcantarilla" USING btree ("Id")
   tabla "Bacheo"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna AreaM2: numeric, not null
     restricción Bacheo_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheo_Id_not_null: NOT NULL "Id"
     restricción Bacheo_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheo: PRIMARY KEY ("Id")
     índice PK_Bacheo: CREATE UNIQUE INDEX "PK_Bacheo" ON public."Bacheo" USING btree ("Id")
   tabla "Inspeccion"
     columna Id: uuid, not null
     columna Fecha: date, not null
     columna ElementoId: uuid, not null
     restricción Inspeccion_ElementoId_not_null: NOT NULL "ElementoId"
     restricción Inspeccion_Fecha_not_null: NOT NULL "Fecha"
     restricción Inspeccion_Id_not_null: NOT NULL "Id"
     restricción PK_Inspeccion: PRIMARY KEY ("Id")
     índice IX_Inspeccion_ElementoId: CREATE INDEX "IX_Inspeccion_ElementoId" ON public."Inspeccion" USING btree ("ElementoId")
     índice PK_Inspeccion: CREATE UNIQUE INDEX "PK_Inspeccion" ON public."Inspeccion" USING btree ("Id")
   tabla "SenalVertical"
     columna Id: uuid, not null
     columna TramoId: uuid, not null
     columna Leyenda: text, not null
     restricción SenalVertical_Id_not_null: NOT NULL "Id"
     restricción SenalVertical_Leyenda_not_null: NOT NULL "Leyenda"
     restricción SenalVertical_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_SenalVertical: PRIMARY KEY ("Id")
     índice PK_SenalVertical: CREATE UNIQUE INDEX "PK_SenalVertical" ON public."SenalVertical" USING btree ("Id")
-- d. guardar un elemento de cada tipo
   guardado: 3 filas
-- e. leerlos (contexto nuevo)
   SQL de Elementos:
   FALLA: NullReferenceException: Object reference not set to an instance of an object.
[rc=0]


### 8. Diferencias entre las dos combinaciones, en las 13 filas
$ head -n 1 /tmp/anexo-a.txt /tmp/anexo-b.txt
==> /tmp/anexo-a.txt <==
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

==> /tmp/anexo-b.txt <==
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4
[rc=0]

$ diff <(tail -n +2 /tmp/anexo-a.txt) <(tail -n +2 /tmp/anexo-b.txt)
29c29
<    VALUES ('20261209033651_Inicial', '10.0.12');
---
>    VALUES ('20261209033651_Inicial', '10.0.16');
88c88
<    VALUES ('20261209033653_Inicial', '10.0.12');
---
>    VALUES ('20261209033653_Inicial', '10.0.16');
151c151
<    VALUES ('20261209033656_Inicial', '10.0.12');
---
>    VALUES ('20261209033656_Inicial', '10.0.16');
203c203
<    VALUES ('20261209033659_Inicial', '10.0.12');
---
>    VALUES ('20261209033659_Inicial', '10.0.16');
259c259
<    VALUES ('20261209033702_Inicial', '10.0.12');
---
>    VALUES ('20261209033702_Inicial', '10.0.16');
354c354
<    VALUES ('20261209033704_Inicial', '10.0.12');
---
>    VALUES ('20261209033704_Inicial', '10.0.16');
475c475
<    VALUES ('20261209033707_Inicial', '10.0.12');
---
>    VALUES ('20261209033707_Inicial', '10.0.16');
564c564
<    VALUES ('20261209033709_Inicial', '10.0.12');
---
>    VALUES ('20261209033709_Inicial', '10.0.16');
603c603
<    VALUES ('20261209033712_Inicial', '10.0.12');
---
>    VALUES ('20261209033712_Inicial', '10.0.16');
639c639
<    VALUES ('20261209033714_Inicial', '10.0.12');
---
>    VALUES ('20261209033714_Inicial', '10.0.16');
681c681
<    VALUES ('20261209033717_Inicial', '10.0.12');
---
>    VALUES ('20261209033717_Inicial', '10.0.16');
722c722
<    VALUES ('20261209033720_Inicial', '10.0.12');
---
>    VALUES ('20261209033720_Inicial', '10.0.16');
767c767
<    VALUES ('20261209033723_Inicial', '10.0.12');
---
>    VALUES ('20261209033723_Inicial', '10.0.16');
[rc=1]

$ cp /tmp/Directory.Packages.props /repo/Directory.Packages.props
[rc=0]

$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 233 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/EJ-N2.15.Anexo.Mapeos.Tests.csproj (in 231 ms).
  EJ-N2.15.Anexo.Mapeos -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll
  EJ-N2.15.Anexo.Mapeos.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.34
[rc=0]

2026-12-09T05:15:35+00:00
```

## Segunda corrida · `migrations add` con TPC y el registro de EF Core

### Qué se corrió

- **Fecha:** 2026-12-09, de 10:17:08 a 10:17:40 (hora de Argentina; 13:17:08 a 13:17:40 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, en la red de la base de arriba (`--network container:…`); la base no se usa. Paquetes: la combinación de referencia (EF Core 10.0.12 con Npgsql 10.0.3).
- **Qué cambia en el ejemplo:** el paso 10 genera la migración y la borra. El paso 11 le suma a `FilaContext.cs` el registro de EF Core, `.LogTo(Console.WriteLine, LogLevel.Warning)`, en la misma línea de `UseNpgsql` (el `diff` lo muestra), y el paso 12 lo pasa a `LogLevel.Debug`; al final se repone el archivo con su copia y se vuelve a compilar.

### Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 9 | `dotnet tool restore` y `dotnet build` | 0 | 0 avisos, 0 errores |
| 10 | `dotnet ef migrations add` del contexto TPC, sin registro | 0 | **no falla**: `Done.` y los tres archivos. La migración crea `Alcantarilla`, `Bacheo` y `SenalVertical`, y **ninguna línea nombra `Progresiva`** |
| 11 | El mismo pedido con `LogTo` en `Warning`, con TPC y con TPT | 0 | `Done.` en los dos, **sin ninguna advertencia** |
| 12 | El mismo pedido con `LogTo` en `Debug`, con TPC | 0 | El registro entero son cinco líneas: el inicio y el cierre del contexto, y `Done.` Nada sobre la progresiva ni sobre el tipo complejo |

### Lo que sirve a quien escribe

- **La herramienta no avisa, con TPT ni con TPC.** La migración de TPC se genera sin las columnas de la progresiva, igual que el esquema del paso 5.
- **EF Core tampoco avisa en su registro.** Que el registro estaba encendido lo prueba el paso 12: en `Debug` aparece el inicio del contexto, con la versión de EF Core y del proveedor.
- **Lo que no muestra:** el registro de la consulta que falla (pasos 5 y 7), que se corrió sin `LogTo`.

### Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin. El nombre de la migración cambia en cada corrida.

```text
2026-12-09T13:17:08+00:00
### 9. La herramienta y la compilación
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/EJ-N2.15.Anexo.Mapeos.Tests.csproj (in 6.02 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 6.25 sec).
  EJ-N2.15.Anexo.Mapeos -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll
  EJ-N2.15.Anexo.Mapeos.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/tests/EJ-N2.15.Anexo.Mapeos.Tests/bin/Debug/net10.0/Anexo.Mapeos.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.70
[rc=0]
### 10. migrations add con TPC, sin registro: lo que ve quien pide la migración
$ dotnet ef migrations add Falla --context FallaTpcConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ ls src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
20261209131724_Falla.Designer.cs
20261209131724_Falla.cs
FallaTpcConObjetoDeValorContextModelSnapshot.cs
[rc=0]
$ grep -c Progresiva src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla/*_Falla.cs
0
[rc=1]
$ grep -n -E 'name: "(Alcantarilla|Bacheo|SenalVertical|Inspecciones)"' src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla/*_Falla.cs
15:                name: "Alcantarilla",
28:                name: "Bacheo",
54:                name: "SenalVertical",
76:                name: "Alcantarilla");
79:                name: "Bacheo");
85:                name: "SenalVertical");
[rc=0]
$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
[rc=0]
### 11. El registro de EF Core con LogTo, en el nivel Warning: se suma una línea y después se repone
$ sed -i 's/=> optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql);/=> optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql).LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Warning);/' src/EJ-N2.15.Anexo.Mapeos/FilaContext.cs && diff /tmp/FilaContext.cs.bak src/EJ-N2.15.Anexo.Mapeos/FilaContext.cs
19c19
<         => optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql);
---
>         => optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql).LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Warning);
[rc=1]
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -v q -nologo | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.60
[rc=0]
$ dotnet ef migrations add Falla --context FallaTpcConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
[rc=0]
$ dotnet ef migrations add Falla --context FallaTptConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
[rc=0]
### 12. El mismo registro en el nivel Debug, con TPC: cuántas líneas y cuáles nombran la progresiva
$ sed -i 's/LogLevel.Warning/LogLevel.Debug/' src/EJ-N2.15.Anexo.Mapeos/FilaContext.cs && grep -n LogTo src/EJ-N2.15.Anexo.Mapeos/FilaContext.cs
19:        => optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql).LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Debug);
[rc=0]
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -v q -nologo | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.13
[rc=0]
$ dotnet ef migrations add Falla --context FallaTpcConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build > /tmp/registro-debug.txt 2>&1; echo "rc de migrations add: $?"; wc -l < /tmp/registro-debug.txt; cat /tmp/registro-debug.txt
rc de migrations add: 0
5
dbug: 12/09/2026 13:17:38.554 CoreEventId.ContextInitialized[10403] (Microsoft.EntityFrameworkCore.Infrastructure) 
      Entity Framework Core 10.0.12 initialized 'FallaTpcConObjetoDeValorContext' using provider 'Npgsql.EntityFrameworkCore.PostgreSQL:10.0.3+5e912bf071068a44e5abbdab497b313ba99d3ee1' with options: None
dbug: 12/09/2026 13:17:39.010 CoreEventId.ContextDisposed[10407] (Microsoft.EntityFrameworkCore.Infrastructure) 
      'FallaTpcConObjetoDeValorContext' disposed.
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/Falla
[rc=0]
$ cp /tmp/FilaContext.cs.bak src/EJ-N2.15.Anexo.Mapeos/FilaContext.cs && dotnet build EJ-N2.15-Anexo-Mapeos.slnx -v q -nologo | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.75
[rc=0]
2026-12-09T13:17:40+00:00
```

## Tercera corrida · las redirecciones de los pasos 4, 7 y 8 a la vista, y el SRID de la fila 11

### Qué se corrió

- **Fecha:** 2026-12-09, de 10:39:04 a 10:40:15 (hora de Argentina; 13:39:04 a 13:40:15 UTC, como la muestran los contenedores).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, la misma de la primera corrida.
- **Cómo:** la base como arriba (`--tmpfs`, sin puertos publicados). El SDK, en su red, con el repo montado en sólo lectura en `/rg` y las órdenes sobre una copia en `/tmp/w` (con `global.json`, `Directory.Packages.props` y `.config` de la raíz): así el cambio de versiones del paso 15 toca la copia y no el `Directory.Packages.props` del repo. Para leer el SRID, `psql` desde la imagen de PostGIS, en la misma red:

```bash
docker run --rm --network container:ej-n2-15-pg -e PGPASSWORD=guias postgis/postgis:18-3.7 \
  psql -h 127.0.0.1 -U postgres -d anexo_fila11 -c '…'
```

### Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 13 | `dotnet build` en la copia | 0 | 0 avisos, 0 errores |
| 14 | Las 13 filas con la combinación de referencia, a `/tmp/anexo-a.txt` | 0 | 13 filas; el archivo es igual, línea por línea, a lo que muestra el paso 4 (comparado fuera del contenedor, sin las líneas en blanco) |
| 15 | La combinación vigente en la copia, las 13 filas a `/tmp/anexo-b.txt`, y la copia repuesta | 0 | 13 filas con EF Core 10.0.16 y Npgsql 10.0.4; la copia vuelve a ser igual a la del repo (`cmp`) |
| 16 | `diff` de los dos archivos sin la primera línea | 1 | el del paso 8: sólo las 13 líneas del historial de migraciones, `'10.0.12'` → `'10.0.16'` |
| 17 | La fila 11 otra vez, con la referencia | 0 | la misma comprobación del paso 4; deja la base `anexo_fila11` |
| 18 | `ST_SRID` de las tres líneas de la fila 11 | 0 | **las tres en 4326**, también `RN99990030`, la que se guardó con SRID 0; la columna declara 4326 (`Find_SRID`) |

### Lo que sirve a quien escribe

- **Una geometría con SRID 0 no queda en 0 en una columna con SRID declarado:** la base la guarda con el de la columna. La fila 11 no ve el error de quien se olvida del SRID: lo ve sólo si lo lee en la base.
- **Lo que no muestra:** una geometría con otro SRID distinto de 0 en la misma columna.

### Salida completa

Como la de arriba: cada orden empieza con `$` y termina con `[rc=…]`; los `###` separan los pasos, y la primera y la última línea de cada contenedor son su hora de inicio y de fin. Primero el SDK (pasos 13 a 17) y después `psql` (paso 18).

```text
2026-12-09T13:39:04+00:00
### 13. La compilación, en la copia
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:26.60
[rc=0]

### 14. Las 13 filas con la combinación de referencia, a un archivo
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas > /tmp/anexo-a.txt; echo "rc del programa: $?"; head -n 1 /tmp/anexo-a.txt; grep -c "^### Fila" /tmp/anexo-a.txt
rc del programa: 0
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3
13
[rc=0]

### 15. La combinación vigente: se cambian las versiones en la copia, las 13 filas a otro archivo, y se reponen
$ cp /tmp/w/Directory.Packages.props /tmp/Directory.Packages.props
[rc=0]

$ sed -i -e 's/"Microsoft.EntityFrameworkCore" Version="10.0.12"/"Microsoft.EntityFrameworkCore" Version="10.0.16"/' -e 's/"Microsoft.EntityFrameworkCore.Design" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Design" Version="10.0.16"/' -e 's/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.16"/' -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4"/' -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4"/' /tmp/w/Directory.Packages.props
[rc=0]

$ diff /tmp/Directory.Packages.props /tmp/w/Directory.Packages.props
19,22c19,22
<     <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.12" />
<     <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.12" />
<     <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3" />
<     <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3" />
---
>     <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
>     <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16" />
>     <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4" />
>     <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4" />
30c30
<     <PackageVersion Include="Microsoft.EntityFrameworkCore.Relational" Version="10.0.12" />
---
>     <PackageVersion Include="Microsoft.EntityFrameworkCore.Relational" Version="10.0.16" />
[rc=1]

$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.73
[rc=0]

$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas > /tmp/anexo-b.txt; echo "rc del programa: $?"; head -n 1 /tmp/anexo-b.txt; grep -c "^### Fila" /tmp/anexo-b.txt
rc del programa: 0
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4
13
[rc=0]

$ cp /tmp/Directory.Packages.props /tmp/w/Directory.Packages.props && cmp /rg/Directory.Packages.props /tmp/w/Directory.Packages.props && echo repuesto
repuesto
[rc=0]

### 16. Las diferencias entre los dos archivos, sin la primera línea (las versiones)
$ head -n 1 /tmp/anexo-a.txt /tmp/anexo-b.txt
==> /tmp/anexo-a.txt <==
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

==> /tmp/anexo-b.txt <==
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4
[rc=0]

$ diff <(tail -n +2 /tmp/anexo-a.txt) <(tail -n +2 /tmp/anexo-b.txt)
29c29
<    VALUES ('20261209033651_Inicial', '10.0.12');
---
>    VALUES ('20261209033651_Inicial', '10.0.16');
88c88
<    VALUES ('20261209033653_Inicial', '10.0.12');
---
>    VALUES ('20261209033653_Inicial', '10.0.16');
151c151
<    VALUES ('20261209033656_Inicial', '10.0.12');
---
>    VALUES ('20261209033656_Inicial', '10.0.16');
203c203
<    VALUES ('20261209033659_Inicial', '10.0.12');
---
>    VALUES ('20261209033659_Inicial', '10.0.16');
259c259
<    VALUES ('20261209033702_Inicial', '10.0.12');
---
>    VALUES ('20261209033702_Inicial', '10.0.16');
354c354
<    VALUES ('20261209033704_Inicial', '10.0.12');
---
>    VALUES ('20261209033704_Inicial', '10.0.16');
475c475
<    VALUES ('20261209033707_Inicial', '10.0.12');
---
>    VALUES ('20261209033707_Inicial', '10.0.16');
564c564
<    VALUES ('20261209033709_Inicial', '10.0.12');
---
>    VALUES ('20261209033709_Inicial', '10.0.16');
603c603
<    VALUES ('20261209033712_Inicial', '10.0.12');
---
>    VALUES ('20261209033712_Inicial', '10.0.16');
639c639
<    VALUES ('20261209033714_Inicial', '10.0.12');
---
>    VALUES ('20261209033714_Inicial', '10.0.16');
681c681
<    VALUES ('20261209033717_Inicial', '10.0.12');
---
>    VALUES ('20261209033717_Inicial', '10.0.16');
722c722
<    VALUES ('20261209033720_Inicial', '10.0.12');
---
>    VALUES ('20261209033720_Inicial', '10.0.16');
767c767
<    VALUES ('20261209033723_Inicial', '10.0.12');
---
>    VALUES ('20261209033723_Inicial', '10.0.16');
[rc=1]

### 17. La fila 11 otra vez, con la combinación de referencia: deja la base anexo_fila11 para leerle el SRID
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:04.19
[rc=0]

$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas 11 | sed -n "1p;/^-- Comprobación/,\$p"
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3
-- Comprobación:
   leído: RN99990020, LINESTRING (-60.7 -31.6, -60.65 -31.58) (SRID 4326); referencia POINT (-60.68 -31.59)
   ¿La base acepta una línea sin SRID (0) en la columna declarada con 4326?
   guardado: 1 filas
   ¿Y un polígono en la columna sin tipo declarado?
   guardado: 1 filas
[rc=0]

2026-12-09T13:39:53+00:00
2026-12-09T13:40:15+00:00
### 18. El SRID con que quedó cada línea de la fila 11, leído en la base
$ psql -h 127.0.0.1 -U postgres -d anexo_fila11 -c 'SELECT "Codigo", ST_SRID("Linea") AS srid_linea, ST_AsText("Linea") AS linea, GeometryType("Referencia") AS referencia FROM "Tramos" ORDER BY "Codigo";'
   Codigo   | srid_linea |                 linea                 | referencia 
------------+------------+---------------------------------------+------------
 RN99990020 |       4326 | LINESTRING(-60.7 -31.6,-60.65 -31.58) | POINT
 RN99990030 |       4326 | LINESTRING(-60.7 -31.6,-60.65 -31.58) | 
 RN99990040 |       4326 | LINESTRING(-60.7 -31.6,-60.65 -31.58) | POLYGON
(3 rows)

[rc=0]

$ psql -h 127.0.0.1 -U postgres -d anexo_fila11 -c "SELECT Find_SRID('public', 'Tramos', 'Linea') AS srid_de_la_columna;"
 srid_de_la_columna 
--------------------
               4326
(1 row)

[rc=0]

2026-12-09T13:40:15+00:00
```


## Cuarta corrida · las filas 14 y 15 (T-N2.7.6): la entidad sin clave y la función mapeada

### Qué se corrió

- **Fecha:** 2026-12-16, de 13:35:14 a 13:36:33 (hora de Argentina; 16:35:14 a 16:36:33 UTC, como la muestra el contenedor). El paso 28, de otra corrida del mismo día, de 13:37:18 a 13:38:36.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, la misma de las otras corridas.
- **Cómo:** la base y el SDK como en la primera corrida (`ej-n2-15-pg`, `--tmpfs`, sin puertos publicados; el SDK con `--network container:ej-n2-15-pg` y el repo en `/repo`). Las migraciones `Inicial` de las filas 14 y 15 se generaron antes con `dotnet ef migrations add Inicial --context Fila14Context --output-dir Migraciones/Fila14` (y lo mismo para la 15); después se les agregó a mano el `migrationBuilder.Sql` que crea la función, en `Up`, y el que la borra, en `Down`. La combinación vigente (paso 30) se corre en una copia en `/tmp/w`, como en la tercera corrida: el `Directory.Packages.props` del repo no cambia.
- **Los rojos** (pasos 25 a 28) cambian un archivo con `sed`, corren las pruebas y lo reponen desde su copia; el paso 29 corre las 17 otra vez.

### Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 19 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 20 | `dotnet test` | 0 | **17 de 17**: las 15 filas con su migración (13 + 2) y las 2 de la función |
| 21 | `dotnet ef dbcontext list` | 0 | 15 contextos de fila y 3 de falla (`FallaEntidadSinClaveContext` es nuevo) |
| 22 | `filas 14 15` contra la base | 0 | las dos migran y corren; ver abajo |
| 23 | Las 15 filas a un archivo | 1 | el programa sale con 0 y corre las 15; el rc 1 es del último `grep -c FALLA`, que cuenta 0 líneas |
| 24 | **Falla provocada** de T-N2.7.6: `migrations add` con sólo `HasNoKey()` | 0 | **crea la tabla** `BacheosDeTramo` (`CreateTable`, con sus tres columnas); la migración se borra |
| 25 | Rojo 1: la fila 14 sin `ExcludeFromMigrations` | 0 | **no lo ve:** 15 de 15 en la prueba de la migración y el modelo (ver abajo) |
| 26 | Rojo 2: la migración de la fila 14 crea `bacheos_del_tramo` | 0 | rojo: 1 de 2, la fila 14 |
| 27 | Rojo 3: la fila 15 mapea `area_bacheada` | 0 | rojo: 1 de 2, la fila 15 |
| 28 | Rojo 4: la fila 15 cambia la precisión de `AreaM2` y no genera migración | 0 | rojo: 1 de 15, la fila 15 (`HasPendingModelChanges` da `True`) |
| 29 | Repuesto: las 17 pruebas | 0 | 17 de 17 |
| 30 | La combinación vigente, en la copia | 0 | 0 avisos; 17 de 17; las dos filas corren con EF Core 10.0.16 y Npgsql 10.0.4 |
| 31 | `diff` de las filas 14 y 15 entre las dos combinaciones | 1 | las 2 líneas del historial (`'10.0.12'` → `'10.0.16'`) y el `Guid` del parámetro, que cambia en cada corrida |

### Lo que sirve a quien escribe

| Fila | Lo medido |
| --- | --- |
| 14 Entidad sin clave | Con sólo `HasNoKey()`, `migrations add` **crea una tabla** para la clase de lectura (`BacheosDeTramo`, paso 24). Con `.ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations())`, la migración crea `Tramos`, `Bacheos` y la función, y **no** la tabla (en la base, 0 tablas `BacheosDeTramo`). `FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})")` manda el `Guid` como parámetro (`@p0`), y el `Where` de LINQ se compone encima: `SELECT … FROM (SELECT * FROM bacheos_de_tramo(@p0)) AS a WHERE a."AreaM2" > 1.0`. Después de leer, 0 entidades seguidas. La base guarda la función con `numeric` sin precisión en el resultado: los `(9,3)` y `(7,2)` del `RETURNS TABLE` no quedan |
| 15 Función mapeada | `HasDbFunction(…).HasName("area_bacheada_m2")` sobre un método estático: el `Select` se traduce a `SELECT t."Codigo", area_bacheada_m2(t."Id") AS "AreaM2" FROM "Tramos" AS t`. Un tramo sin bacheos da 0 (el `coalesce` de la función). Llamado fuera de una consulta, el método lanza `NotSupportedException` |

- **Quitar `ExcludeFromMigrations` no lo ve la prueba de la migración y el modelo** (paso 25): `HasPendingModelChanges` sigue en `False`; se espera que sea porque la tabla ya está en la instantánea del modelo (no medido). La prueba de la función no se corrió en ese paso, y no debería verlo: lee la migración, que no cambia. Sí lo vería la próxima migración de una base nueva (paso 24). Una prueba que mire el modelo de diseño quedaba pendiente: la agrega la quinta corrida (paso 35).
- **Lo que no muestra:** `ToView(null)` como otra forma de dejar la entidad fuera, una función tabular mapeada con `HasDbFunction` y los procedimientos (EJ-N2.17 y EJ-N2.19).

### Salida completa

Como la de arriba: cada orden empieza con `$` y termina con `[rc=…]`; los `###` separan los pasos. El paso 28 va al final, de la otra corrida.

```text
2026-12-16T16:35:14+00:00
### 19. La compilación, con las filas 14 y 15
$ dotnet tool restore > /dev/null && dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 4
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:33.47
[rc=0]

### 20. Las pruebas: 15 filas con su migración, y la función de las filas 14 y 15
$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build --logger 'console;verbosity=normal' 2>&1 | grep -E '^ *(Passed|Failed) |Total|Passed!|Failed!'
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 01 · Uno a muchos · Tramo y sus bacheos) [356 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 02 · Uno a uno · Tramo y su ficha de superficie) [23 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 03 · Muchos a muchos · Tramos y campañas) [55 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 04 · Objeto de valor · Progresiva de inicio y fin) [19 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 05 · Herencia TPH · Elementos en una tabla) [31 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 06 · Herencia TPT · Una tabla por tipo) [12 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 07 · Herencia TPC · Una tabla por tipo concreto) [15 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 08 · Clave compuesta · Valor de catálogo por catálogo y código) [3 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 09 · Índice único · Código del tramo) [2 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 10 · Conversión · Estado del bacheo como texto) [9 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 11 · Geometría · Línea del tramo) [103 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 12 · Filtro global · Baja lógica) [5 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 13 · Proyección a DTO · Tramo que devuelve la API) [2 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 14 · Entidad sin clave · Lo que devuelve una función de la base) [6 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 15 · Función mapeada · El área bacheada de un tramo, calculada en la base) [12 ms]
  Passed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 14 · Entidad sin clave) [6 ms]
  Passed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 15 · Función mapeada) [2 ms]
Total tests: 17
 Total time: 1.5558 Seconds
[rc=0]

### 21. Los contextos que encuentra la herramienta
$ dotnet ef dbcontext list --project src/EJ-N2.15.Anexo.Mapeos --no-build 2>&1 | grep -v '^Build'
Anexo.Mapeos.Fila15.Fila15Context
Anexo.Mapeos.Fila14.Fila14Context
Anexo.Mapeos.Fila13.Fila13Context
Anexo.Mapeos.Fila12.Fila12Context
Anexo.Mapeos.Fila11.Fila11Context
Anexo.Mapeos.Fila10.Fila10Context
Anexo.Mapeos.Fila09.Fila09Context
Anexo.Mapeos.Fila08.Fila08Context
Anexo.Mapeos.Fila07.Fila07Context
Anexo.Mapeos.Fila06.Fila06Context
Anexo.Mapeos.Fila05.Fila05Context
Anexo.Mapeos.Fila04.Fila04Context
Anexo.Mapeos.Fila03.Fila03Context
Anexo.Mapeos.Fila02.Fila02Context
Anexo.Mapeos.Fila01.Fila01Context
Anexo.Mapeos.Fallas.FallaEntidadSinClaveContext
Anexo.Mapeos.Fallas.FallaTptConObjetoDeValorContext
Anexo.Mapeos.Fallas.FallaTpcConObjetoDeValorContext
[rc=0]

### 22. Las filas 14 y 15 contra la base
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas 14 15 | tee /tmp/anexo-a.txt
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

### Fila 14 · Entidad sin clave · Lo que devuelve una función de la base · base anexo_fila14
-- Migraciones del contexto: 20261216163400_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "InicioKm" numeric(9,3) NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "TramoId" uuid NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
   
   CREATE FUNCTION bacheos_de_tramo(p_tramo uuid)
   RETURNS TABLE ("BacheoId" uuid, "InicioKm" numeric(9,3), "AreaM2" numeric(7,2))
   LANGUAGE sql STABLE
   AS $$
       SELECT b."Id", b."InicioKm", b."AreaM2" FROM "Bacheos" b WHERE b."TramoId" = p_tramo ORDER BY b."InicioKm"
   $$;
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261216163400_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261216163400_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Bacheos"
     columna Id: uuid, not null
     columna InicioKm: numeric(9,3), not null
     columna AreaM2: numeric(7,2), not null
     columna TramoId: uuid, not null
     restricción FK_Bacheos_Tramos_TramoId: FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE CASCADE
     restricción Bacheos_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheos_Id_not_null: NOT NULL "Id"
     restricción Bacheos_InicioKm_not_null: NOT NULL "InicioKm"
     restricción Bacheos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheos: PRIMARY KEY ("Id")
     índice IX_Bacheos_TramoId: CREATE INDEX "IX_Bacheos_TramoId" ON public."Bacheos" USING btree ("TramoId")
     índice PK_Bacheos: CREATE UNIQUE INDEX "PK_Bacheos" ON public."Bacheos" USING btree ("Id")
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   tablas "BacheosDeTramo" en la base: 0
   función en la base: bacheos_de_tramo(p_tramo uuid) → TABLE("BacheoId" uuid, "InicioKm" numeric, "AreaM2" numeric)
   SQL de BacheosDeTramo.FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})").Where(b => b.AreaM2 > 1):
     -- p0='01a27fb5-f671-7fef-8514-fcbdf46322de'
     SELECT a."AreaM2", a."BacheoId", a."InicioKm"
     FROM (
         SELECT * FROM bacheos_de_tramo(@p0)
     ) AS a
     WHERE a."AreaM2" > 1.0
   leído: km 3.250, 1.80 m²
   todos los del tramo: 2
   entidades seguidas después de leer: 0

### Fila 15 · Función mapeada · El área bacheada de un tramo, calculada en la base · base anexo_fila15
-- Migraciones del contexto: 20261216163402_Inicial
-- Script de la migración (el mismo SQL que «dotnet ef migrations script»):
   CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
       "MigrationId" character varying(150) NOT NULL,
       "ProductVersion" character varying(32) NOT NULL,
       CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
   );
   
   START TRANSACTION;
   CREATE TABLE "Tramos" (
       "Id" uuid NOT NULL,
       "Codigo" character varying(10) NOT NULL,
       CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id")
   );
   
   CREATE TABLE "Bacheos" (
       "Id" uuid NOT NULL,
       "AreaM2" numeric(7,2) NOT NULL,
       "TramoId" uuid NOT NULL,
       CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
       CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE CASCADE
   );
   
   CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
   
   CREATE FUNCTION area_bacheada_m2(p_tramo uuid)
   RETURNS numeric
   LANGUAGE sql STABLE
   AS $$
       SELECT coalesce(sum(b."AreaM2"), 0) FROM "Bacheos" b WHERE b."TramoId" = p_tramo
   $$;
   
   INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
   VALUES ('20261216163402_Inicial', '10.0.12');
   
   COMMIT;
-- Aplicada: 20261216163402_Inicial
-- Qué queda en la base (catálogo de PostgreSQL):
   tabla "Bacheos"
     columna Id: uuid, not null
     columna AreaM2: numeric(7,2), not null
     columna TramoId: uuid, not null
     restricción FK_Bacheos_Tramos_TramoId: FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE CASCADE
     restricción Bacheos_AreaM2_not_null: NOT NULL "AreaM2"
     restricción Bacheos_Id_not_null: NOT NULL "Id"
     restricción Bacheos_TramoId_not_null: NOT NULL "TramoId"
     restricción PK_Bacheos: PRIMARY KEY ("Id")
     índice IX_Bacheos_TramoId: CREATE INDEX "IX_Bacheos_TramoId" ON public."Bacheos" USING btree ("TramoId")
     índice PK_Bacheos: CREATE UNIQUE INDEX "PK_Bacheos" ON public."Bacheos" USING btree ("Id")
   tabla "Tramos"
     columna Id: uuid, not null
     columna Codigo: character varying(10), not null
     restricción Tramos_Codigo_not_null: NOT NULL "Codigo"
     restricción Tramos_Id_not_null: NOT NULL "Id"
     restricción PK_Tramos: PRIMARY KEY ("Id")
     índice PK_Tramos: CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
-- Comprobación:
   función en la base: area_bacheada_m2(p_tramo uuid) → numeric
   SQL de Tramos.Select(t => new { t.Codigo, AreaM2 = AreaBacheadaM2(t.Id) }):
     SELECT t."Codigo", area_bacheada_m2(t."Id") AS "AreaM2"
     FROM "Tramos" AS t
     ORDER BY t."Codigo"
   leído: RN99990020, 2.55 m²
   leído: RN99990030, 0 m²
   llamada fuera de LINQ: NotSupportedException: Sólo dentro de una consulta de LINQ.
[rc=0]

### 23. Las 15 filas, a un archivo: cuántas corren
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas > /tmp/anexo-todas.txt; echo "rc del programa: $?"; grep -c '^### Fila' /tmp/anexo-todas.txt; grep -c FALLA /tmp/anexo-todas.txt
rc del programa: 0
15
0
[rc=1]

### 24. Falla provocada de T-N2.7.6: con sólo HasNoKey(), qué genera migrations add
$ dotnet ef migrations add SoloHasNoKey --context FallaEntidadSinClaveContext --output-dir Migraciones/FallaSinClave --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]

$ sed -n '/void Up/,/void Down/p' src/EJ-N2.15.Anexo.Mapeos/Migraciones/FallaSinClave/*_SoloHasNoKey.cs | grep -E 'CreateTable|name: "|Column'
            migrationBuilder.CreateTable(
                name: "BacheosDeTramo",
                    BacheoId = table.Column<Guid>(type: "uuid", nullable: false),
                    InicioKm = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    AreaM2 = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false)
            migrationBuilder.CreateTable(
                name: "Tramos",
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
            migrationBuilder.CreateTable(
                name: "Bacheos",
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InicioKm = table.Column<decimal>(type: "numeric(9,3)", precision: 9, scale: 3, nullable: false),
                    AreaM2 = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    TramoId = table.Column<Guid>(type: "uuid", nullable: false)
                        name: "FK_Bacheos_Tramos_TramoId",
                        principalColumn: "Id",
                name: "IX_Bacheos_TramoId",
[rc=0]

$ rm -rf src/EJ-N2.15.Anexo.Mapeos/Migraciones/FallaSinClave
[rc=0]

### 25. Rojo 1: la fila 14 sin ExcludeFromMigrations (la prueba de la migración y el modelo)
$ cp src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs /tmp/copia.cs && sed -i 's|            .ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());|            ;|' src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs
47c47
<             .ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());
---
>             ;
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo --filter 'FullyQualifiedName~La_fila_tiene_su_migracion' 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 1 s - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs && echo repuesto
repuesto
[rc=0]

### 26. Rojo 2: la migración de la fila 14 crea otra función
$ cp src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/*_Inicial.cs /tmp/copia.cs && sed -i 's|CREATE FUNCTION bacheos_de_tramo(|CREATE FUNCTION bacheos_del_tramo(|' src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/*_Inicial.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/*_Inicial.cs
53c53
<                 CREATE FUNCTION bacheos_de_tramo(p_tramo uuid)
---
>                 CREATE FUNCTION bacheos_del_tramo(p_tramo uuid)
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo --filter 'FullyQualifiedName~La_migracion_crea_la_funcion' 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
  Failed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 14 · Entidad sin clave) [578 ms]
     Assert.That(sql, Has.Some.Contains($"CREATE FUNCTION {funcion}("))
  Expected: some item String containing "CREATE FUNCTION bacheos_de_tramo("
  But was:  < "CREATE FUNCTION bacheos_del_tramo(p_tramo uuid)
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2, Duration: 596 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/*_Inicial.cs && echo repuesto
repuesto
[rc=0]

### 27. Rojo 3: la fila 15 mapea otro nombre
$ cp src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs /tmp/copia.cs && sed -i 's|.HasName("area_bacheada_m2")|.HasName("area_bacheada")|' src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs
40c40
<             .HasName("area_bacheada_m2");
---
>             .HasName("area_bacheada");
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo --filter 'FullyQualifiedName~La_migracion_crea_la_funcion' 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
  Failed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 15 · Función mapeada) [30 ms]
     Assert.That(db.Model.GetDbFunctions().Select(f => f.Name), Has.Member(funcion))
  Expected: some item equal to "area_bacheada_m2"
  But was:  < "area_bacheada" >
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2, Duration: 522 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs && echo repuesto
repuesto
[rc=0]

### 29. Repuesto: las 17 pruebas otra vez
$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | grep -E 'Passed!|Failed!'
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 851 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

### 30. La combinación vigente, en una copia: se cambian las versiones, las filas 14 y 15 a otro archivo
$ mkdir -p /tmp/w/Ejemplos/01-Clean && cp -r /repo/global.json /repo/Directory.Packages.props /repo/.config /tmp/w/ && cp -r /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos /tmp/w/Ejemplos/01-Clean/ && find /tmp/w -name bin -o -name obj | xargs rm -rf && echo copia
copia
[rc=0]

$ sed -i -e 's/"Microsoft.EntityFrameworkCore" Version="10.0.12"/"Microsoft.EntityFrameworkCore" Version="10.0.16"/' -e 's/"Microsoft.EntityFrameworkCore.Design" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Design" Version="10.0.16"/' -e 's/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Relational" Version="10.0.16"/' -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4"/' -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4"/' /tmp/w/Directory.Packages.props && diff /repo/Directory.Packages.props /tmp/w/Directory.Packages.props | grep -c '^>'
5
[rc=0]

$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.31
[rc=0]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build 2>&1 | grep -E 'Passed!|Failed!'
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 555 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas 14 15 > /tmp/anexo-b.txt; echo "rc del programa: $?"; head -n 1 /tmp/anexo-b.txt
rc del programa: 0
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4
[rc=0]

### 31. Diferencias entre las dos combinaciones, sin la primera línea
$ diff <(tail -n +2 /tmp/anexo-a.txt) <(tail -n +2 /tmp/anexo-b.txt)
37c37
<    VALUES ('20261216163400_Inicial', '10.0.12');
---
>    VALUES ('20261216163400_Inicial', '10.0.16');
66c66
<      -- p0='01a27fb5-f671-7fef-8514-fcbdf46322de'
---
>      -- p0='01a27fb6-72f8-793c-a56e-7bb7d3ad7bb5'
110c110
<    VALUES ('20261216163402_Inicial', '10.0.12');
---
>    VALUES ('20261216163402_Inicial', '10.0.16');
[rc=1]

2026-12-16T16:36:33+00:00
```

```text
### 28. Rojo 4: la fila 15 cambia su modelo y no genera otra migración
$ cp src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs /tmp/copia.cs && sed -i 's|b => b.AreaM2).HasPrecision(7, 2)|b => b.AreaM2).HasPrecision(8, 2)|' src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs
35c35
<         modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(7, 2);
---
>         modelBuilder.Entity<Bacheo>().Property(b => b.AreaM2).HasPrecision(8, 2);
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo --filter 'FullyQualifiedName~La_fila_tiene_su_migracion' 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
  Failed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 15 · Función mapeada · El área bacheada de un tramo, calculada en la base) [25 ms]
     Assert.That(db.Database.HasPendingModelChanges(), Is.False)
  Expected: False
  But was:  True
Failed!  - Failed:     1, Passed:    14, Skipped:     0, Total:    15, Duration: 1 s - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila15FuncionMapeada.cs && echo repuesto
repuesto
[rc=0]
```

## Quinta corrida · la prueba de la función mira también el modelo de diseño (T-N2.7.6)

### Qué se corrió

- **Fecha:** 2026-12-17, de 07:34:46 a 07:35:19 (hora de Argentina; 10:34:46 a 10:35:19 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, las mismas de las otras corridas.
- **Cómo:** la base y el SDK como en la primera corrida. **Qué cambió:** la prueba `La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave` suma una aserción: en el modelo de diseño (`db.GetService<IDesignTimeModel>().Model`, del espacio de nombres `Microsoft.EntityFrameworkCore.Metadata`, en el paquete `Microsoft.EntityFrameworkCore`), toda entidad sin clave con tabla tiene `IsTableExcludedFromMigrations()`. Es el modelo que usa `migrations add`; `db.Model`, el de ejecución, no sirve para esto: leída ahí, la aserción daba rojo también con la fila correcta. La cuenta no cambia: 17 pruebas.
- **Los rojos** (pasos 35 y 36) se provocaron en una copia del ejemplo, con `sed`, y se repusieron desde su copia; el paso 37 corre las 17 otra vez.

### Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 32 | `dotnet build` | 0 | 0 avisos, 0 errores |
| 33 | `dotnet test` | 0 | **17 de 17** |
| 34 | `filas 14 15` contra la base | 1 | el programa sale con 0; el rc 1 es del `grep -c FALLA`, que cuenta 0 líneas |
| 35 | Rojo 1 otra vez: la fila 14 sin `ExcludeFromMigrations` | 0 | **ahora rojo:** 1 de 17, la fila 14 en la prueba de la función (`But was: < "BacheosDeTramo" >`). La prueba de la migración y el modelo sigue sin verlo, como en el paso 25 |
| 36 | Rojo 5: la migración de la fila 14 crea la tabla `BacheosDeTramo` | 0 | rojo: 1 de 2, la fila 14 (`tablas.Intersect(sinClave)`) |
| 37 | Repuesto: las 17 pruebas | 0 | 17 de 17 |

- **Lo que mide cada cláusula de la prueba de la función:** la función que crea la migración (paso 26), ninguna tabla para una entidad sin clave en la migración escrita (paso 36), la entidad sin clave fuera de las migraciones en el modelo (paso 35) y el nombre de la función mapeada (paso 27).

### Salida completa

Como las de arriba: cada orden empieza con `$` y termina con `[rc=…]`; los `###` separan los pasos. En esta corrida las líneas `$` muestran la orden tal como se escribió, con sus comillas.

```text
2026-12-17T10:34:46+00:00
### 32. La compilación, con la prueba del modelo de diseño
$ dotnet tool restore > /dev/null && dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | tail -n 4
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.49
[rc=0]

### 33. Las pruebas
$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build --logger 'console;verbosity=normal' 2>&1 | grep -E '^ *(Passed|Failed) |Total|Passed!|Failed!'
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 01 · Uno a muchos · Tramo y sus bacheos) [390 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 02 · Uno a uno · Tramo y su ficha de superficie) [21 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 03 · Muchos a muchos · Tramos y campañas) [51 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 04 · Objeto de valor · Progresiva de inicio y fin) [17 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 05 · Herencia TPH · Elementos en una tabla) [30 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 06 · Herencia TPT · Una tabla por tipo) [12 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 07 · Herencia TPC · Una tabla por tipo concreto) [14 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 08 · Clave compuesta · Valor de catálogo por catálogo y código) [3 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 09 · Índice único · Código del tramo) [2 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 10 · Conversión · Estado del bacheo como texto) [8 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 11 · Geometría · Línea del tramo) [56 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 12 · Filtro global · Baja lógica) [4 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 13 · Proyección a DTO · Tramo que devuelve la API) [2 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 14 · Entidad sin clave · Lo que devuelve una función de la base) [6 ms]
  Passed La_fila_tiene_su_migracion_y_el_modelo_no_cambio_desde_entonces(Fila 15 · Función mapeada · El área bacheada de un tramo, calculada en la base) [11 ms]
  Passed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 14 · Entidad sin clave) [5 ms]
  Passed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 15 · Función mapeada) [2 ms]
Total tests: 17
 Total time: 1.2564 Seconds
[rc=0]

### 34. Las filas 14 y 15 contra la base
$ dotnet run --no-build --project src/EJ-N2.15.Anexo.Mapeos -- filas 14 15 > /tmp/f1415.txt 2>&1; echo "rc del programa: $?"; grep -c FALLA /tmp/f1415.txt
rc del programa: 0
0
[rc=1]

### 35. Rojo 1 otra vez: la fila 14 sin ExcludeFromMigrations (en una copia)
$ dotnet tool restore > /dev/null && dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | grep -E ' (Warning|Error)\(s\)'
    0 Warning(s)
    0 Error(s)
[rc=0]

$ cp src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs /tmp/copia.cs && sed -i 's|            .ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());|            ;|' src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs
47c47
<             .ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations());
---
>             ;
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
  Failed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 14 · Entidad sin clave) [18 ms]
     Assert.That(sinClaveEnMigraciones, Is.Empty)
  Expected: <empty>
  But was:  < "BacheosDeTramo" >
Failed!  - Failed:     1, Passed:    16, Skipped:     0, Total:    17, Duration: 929 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Filas/Fila14EntidadSinClave.cs && echo repuesto
repuesto
[rc=0]

### 36. Rojo 5: la migración de la fila 14 crea la tabla de la entidad sin clave
$ cp src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/20261216163400_Inicial.cs /tmp/copia.cs && sed -i 's|name: "Bacheos",|name: "BacheosDeTramo",|' src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/20261216163400_Inicial.cs && diff /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/20261216163400_Inicial.cs
27c27
<                 name: "Bacheos",
---
>                 name: "BacheosDeTramo",
[rc=1]

$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo --filter 'FullyQualifiedName~La_migracion_crea_la_funcion' 2>&1 | grep -E '^ *(Failed|Passed|Expected|But was|  Expected|Assert)|Failed!|Passed!|error CS' | head -n 12
  Failed La_migracion_crea_la_funcion_y_ninguna_tabla_para_una_entidad_sin_clave(Fila 14 · Entidad sin clave) [510 ms]
     Assert.That(tablas.Intersect(sinClave), Is.Empty)
  Expected: <empty>
  But was:  < "BacheosDeTramo" >
Failed!  - Failed:     1, Passed:     1, Skipped:     0, Total:     2, Duration: 528 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

$ cp /tmp/copia.cs src/EJ-N2.15.Anexo.Mapeos/Migraciones/Fila14/20261216163400_Inicial.cs && echo repuesto
repuesto
[rc=0]

### 37. Repuesto: las 17 pruebas otra vez
$ dotnet test EJ-N2.15-Anexo-Mapeos.slnx -nologo 2>&1 | grep -E 'Passed!|Failed!'
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 977 ms - Anexo.Mapeos.Tests.dll (net10.0)
[rc=0]

2026-12-17T10:35:19+00:00
```
