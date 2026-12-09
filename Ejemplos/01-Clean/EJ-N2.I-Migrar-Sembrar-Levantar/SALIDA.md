# EJ-N2.I · Salida

La aplicación levantada desde cero en una computadora nueva: base vacía, migraciones, semilla y API, con la falla provocada de levantar sin migrar; y el volcado de la computadora de ayer, restaurado en la nueva con su historial.

## Qué se corrió

- **Fecha:** 2026-12-09, de 09:32:18 a 09:40:07 (hora de Argentina; 12:32 a 12:40 UTC, como la muestran los contenedores).
- **Docker:** cliente y servidor 29.10.1; Docker Compose v5.8.1 (no se usa).
- **Imágenes,** con el digest que tenían en el equipo:
  - `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` da 10.0.403, el de `global.json`;
  - `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`), la base y sus herramientas (`pg_dump`, `pg_restore`, `createdb`, `psql`).
- **Paquetes,** de `Directory.Packages.props`: `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 en Infrastructure; `Microsoft.EntityFrameworkCore.Design` 10.0.12 en la WebAPI. La herramienta `dotnet-ef` 10.0.12, del manifiesto de la raíz.
- **La migración `CatalogoYSemilla`** se generó antes, con la misma imagen del SDK y sin base, sobre una copia de la carpeta, y se copió a `Persistence/Migrations/` sin editarla. `dotnet ef` pide la cadena de conexión aunque no se conecte: sin ella responde «Falta la cadena de conexión «Tramos»», el mensaje de `AddInfrastructure`.

```bash
dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx
dotnet ef migrations add CatalogoYSemilla --project src/EJ-N2.I.Tramos.Infrastructure \
  --startup-project src/EJ-N2.I.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations has-pending-model-changes --project src/EJ-N2.I.Tramos.Infrastructure \
  --startup-project src/EJ-N2.I.Tramos.WebAPI
# No changes have been made to the model since the last migration.
```

  Comparada con la de EJ-N2.9 (`20261209095214_CatalogoYSemilla.cs`), `diff` no da diferencias; la instantánea tampoco, salvo los nombres de los proyectos.
- **Cómo se abrieron los contenedores:** con las órdenes del README, desde la raíz del repo. Las bases corrieron en primer plano, en otra terminal, en lugar de `-d`; el resto es igual. El volcado se escribió en `respaldo/`, una carpeta fuera del repositorio.
- **Volúmenes:** `guias-ej-n2-i-ayer` y `guias-ej-n2-i-nueva`, montados en `/var/lib/postgresql` (no en `…/data`: con la imagen 18, el volumen va un nivel más arriba). Se borran al terminar.
- **Red:** el SDK usa la red del contenedor de su base (`--network container:…`) y sale a internet sólo para el restore.
- **En las líneas `$`** se ven las órdenes tal como se escriben; `[rc=N]`, debajo, es su código de salida. `(HTTP N)` es el código de la respuesta. Las líneas entre paréntesis las escribe `comun.sh`.

## Resultado, paso por paso

| Paso | Qué se ve |
| --- | --- |
| 1.1 y 1.2 | La computadora de ayer: compila (0 avisos, 0 errores) y `dotnet ef database update` crea `tramos` y aplica las tres migraciones |
| 1.3 | Alta de `RN99990040` por la API: 201 con `Location`. La ruta `RN9999` tiene tres tramos: los dos de la semilla y el nuevo |
| host | `pg_dump -Fc` de `tramos` (12.955 bytes); la base de ayer se para |
| 2.1 | La computadora nueva trae el SDK, pero no la herramienta: `dotnet ef` responde «Run "dotnet tool restore"» (rc 1). Con `dotnet tool restore`, `dotnet-ef` 10.0.12; compila |
| 2.2 | La base `tramos` no existe: `migrations list` avisa el error de conexión y da las tres migraciones `(Pending)` |
| 2.3 | Falla provocada: la API levanta sin migrar; `/capas` da 200 y la consulta de tramos da 500, en ProblemDetails, sin detalle. El registro dice `3D000: database "tramos" does not exist` |
| 2.4 | `dotnet ef database update` crea la base (`CREATE DATABASE tramos`) y aplica `Inicial`, `Bacheos` y `CatalogoYSemilla`, con los `INSERT` de la semilla; `migrations list`, sin `(Pending)` |
| 2.5 | La segunda vez: «No migrations were applied. The database is already up to date.» |
| 2.6 | La API lee la semilla: la ruta `RN9999` da `RN99990020` y `RN99990030`, y no `RN99990040`; el tramo sembrado, por su `Guid` fijo, 200 |
| host | En la base nueva: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2 y 3 migraciones en el historial |
| host | `createdb tramos_de_ayer` y `pg_restore --exit-on-error`: rc 0; vuelven los tres tramos y las tres filas del historial |
| 3.1 | Sobre `tramos_de_ayer`: `migrations list`, las tres sin `(Pending)`; `database update`, «No migrations were applied» |
| 3.2 | La API sobre la base restaurada: la ruta `RN9999` da los tres tramos, con el mismo `Guid` de `RN99990040` que en la de ayer |
| host | Al terminar, la base nueva se para y los dos volúmenes se borran |

## Lo que sirve a quien escribe

- **Lo que el repositorio reconstruye y lo que no:** el esquema, el catálogo y la red de ejemplo llegan con las migraciones (pasos 2.4 y 2.6). El tramo que se cargó ayer, no: sólo vuelve con el volcado (pasos 2.6 y 3.2).
- **La API levanta aunque la base no exista:** el arranque no se conecta. El error sale en el primer pedido que lee (paso 2.3), y el cliente ve un 500 sin detalle; el motivo está en el registro.
- **El historial viaja con el volcado:** la base restaurada ya tiene `__EFMigrationsHistory` con las tres migraciones, y `dotnet ef database update` no aplica nada (paso 3.1).
- **La herramienta no viene con el SDK:** en una computadora nueva hay que correr `dotnet tool restore` antes de `dotnet ef` (paso 2.1).
- **Mensaje literal** del registro de la API: `Npgsql.PostgresException (0x80004005): 3D000: database "tramos" does not exist`.
- La línea «An issue was encountered verifying workloads» la escribe el SDK de la imagen en cada contenedor nuevo; no cambia el resultado.

## Salida completa

### Host: versiones, volumen e imágenes

```text
$ date "+%F %T %Z"
2026-12-09 09:32:18 -03
[rc=0]
$ docker version --format "cliente {{.Client.Version}}, servidor {{.Server.Version}}"
cliente 29.10.1, servidor 29.10.1
[rc=0]
$ docker compose version
Docker Compose version v5.8.1
[rc=0]
$ docker volume create guias-ej-n2-i-ayer
guias-ej-n2-i-ayer
[rc=0]
$ docker image inspect --format "{{index .RepoDigests 0}}" postgis/postgis:18-3.7
postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
[rc=0]
$ docker image inspect --format "{{index .RepoDigests 0}}" mcr.microsoft.com/dotnet/sdk:10.0.403
mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[rc=0]
```

### Computadora de ayer (`1-la-de-ayer.sh`)

```text

### 1.1 Herramientas y compilación
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.61
[rc=0]

### 1.2 Migrar y sembrar
$ dotnet ef database update --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (126ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Rutas" (
          "Codigo" character varying(6) NOT NULL,
          "Nombre" character varying(100) NOT NULL,
          "ZonaId" integer NOT NULL,
          CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
          CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209123002_CatalogoYSemilla'.
Applying migration '20261209123002_CatalogoYSemilla'.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "EstadosDeBacheo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Superficies" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "TiposDeActivo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          "Naturaleza" character varying(10),
          CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Registrado, sin reparar', 'Detectado');
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Registrado como reparado', 'Reparado');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (1, 'Puntual', 'Bacheo o daño de pavimento');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (2, 'Lineal', 'Señal horizontal');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (3, 'Puntual', 'Señal vertical');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (4, 'Lineal', 'Banquina');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (5, NULL, 'Alcantarilla');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (6, NULL, 'Defensa');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (1, 'Zona Norte');
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (2, 'Zona Sur');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RH0001', 'Ruta del sur', 2);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9998', 'Ruta del puerto', 1);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9999', 'Ruta de ejemplo', 1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209123002_CatalogoYSemilla', '10.0.12');
Done.
[rc=0]

### 1.3 Un tramo cargado por la API
$ dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(la API responde en http://127.0.0.1:5080)
$ curl -X POST http://127.0.0.1:5080/api/tramos -H 'Content-Type: application/json' -d '{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":25}' -D - -o /dev/null
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 12:33:09 GMT
Server: Kestrel
Location: http://127.0.0.1:5080/api/tramos/e71bec01-46a9-4d1b-98fa-3587d4253809


(HTTP 201)
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
[{"id":"00000000-0000-0000-0000-999900200000","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"00000000-0000-0000-0000-999900300000","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"e71bec01-46a9-4d1b-98fa-3587d4253809","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":25.000}]
(HTTP 200)
(API parada)
```

### Host: el volcado de la de ayer, y el volumen nuevo

```text
$ docker exec guias-ej-n2-i-ayer pg_dump -U postgres -Fc tramos > respaldo/tramos.dump; ls -l respaldo/tramos.dump | awk "{print \$5, \$NF}"
12955 respaldo/tramos.dump
[rc=0]
$ docker exec guias-ej-n2-i-ayer psql -U postgres -d tramos -X -c 'select "Codigo" from "Tramos" order by 1'
   Codigo   
------------
 RN99990020
 RN99990030
 RN99990040
(3 rows)

[rc=0]
$ docker stop guias-ej-n2-i-ayer
guias-ej-n2-i-ayer
[rc=0]
$ docker volume create guias-ej-n2-i-nueva
guias-ej-n2-i-nueva
[rc=0]
```

### Computadora nueva (`2-maquina-nueva.sh`)

```text

### 2.1 Lo que trae la computadora: el SDK, sin la herramienta ni los paquetes
$ dotnet --version
10.0.403
[rc=0]
$ curl --version | head -n 1
curl 8.5.0 (x86_64-pc-linux-gnu) libcurl/8.5.0 OpenSSL/3.0.13 zlib/1.3 brotli/1.1.0 zstd/1.5.5 libidn2/2.3.7 libpsl/0.21.2 (+libidn2/2.3.7) libssh/0.10.6/openssl/zlib nghttp2/1.59.0 librtmp/2.3 OpenLDAP/2.6.10
[rc=0]
$ dotnet ef --version
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Run "dotnet tool restore" to make the "dotnet-ef" command available.
[rc=1]
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:14.18
[rc=0]

### 2.2 La base está vacía: las tres migraciones, pendientes
$ dotnet ef migrations list --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
20261209054648_Bacheos (Pending)
20261209123002_CatalogoYSemilla (Pending)
[rc=0]

### 2.3 Falla provocada: levantar la API sin migrar
$ dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(la API responde en http://127.0.0.1:5080)
$ curl http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
(HTTP 200)
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-476e8c92400222dbad1ec6c9aad225d8-eefea10e7487b031-00"}
(HTTP 500)
(API parada)
(el registro de la API: la excepción de la base)
Npgsql.PostgresException (0x80004005): 3D000: database "tramos" does not exist

### 2.4 Migrar y sembrar
$ dotnet ef database update --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (110ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209123002_CatalogoYSemilla'.
Applying migration '20261209123002_CatalogoYSemilla'.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "EstadosDeBacheo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Superficies" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "TiposDeActivo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          "Naturaleza" character varying(10),
          CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Registrado, sin reparar', 'Detectado');
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Registrado como reparado', 'Reparado');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (1, 'Puntual', 'Bacheo o daño de pavimento');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (2, 'Lineal', 'Señal horizontal');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (3, 'Puntual', 'Señal vertical');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (4, 'Lineal', 'Banquina');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (5, NULL, 'Alcantarilla');
      INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
      VALUES (6, NULL, 'Defensa');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (1, 'Zona Norte');
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (2, 'Zona Sur');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RH0001', 'Ruta del sur', 2);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9998', 'Ruta del puerto', 1);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9999', 'Ruta de ejemplo', 1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209123002_CatalogoYSemilla', '10.0.12');
Done.
[rc=0]
$ dotnet ef migrations list --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (15ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209054648_Bacheos
20261209123002_CatalogoYSemilla
[rc=0]

### 2.5 La segunda vez no aplica nada
$ dotnet ef database update --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (10ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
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
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20405]
      No migrations were applied. The database is already up to date.
No migrations were applied. The database is already up to date.
Done.
[rc=0]

### 2.6 Levantar: la API lee la semilla
$ dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(la API responde en http://127.0.0.1:5080)
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
[{"id":"00000000-0000-0000-0000-999900200000","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"00000000-0000-0000-0000-999900300000","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
(HTTP 200)
$ curl http://127.0.0.1:5080/api/tramos/00000000-0000-0000-0000-999900200000
{"id":"00000000-0000-0000-0000-999900200000","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
(HTTP 200)
(API parada)
```

### Host: lo que quedó en la base nueva

```text
$ docker exec guias-ej-n2-i-nueva psql -U postgres -d tramos -X -c 'select (select count(*) from "Superficies") superficies, (select count(*) from "EstadosDeBacheo") estados, (select count(*) from "TiposDeActivo") tipos, (select count(*) from "Zonas") zonas, (select count(*) from "Rutas") rutas, (select count(*) from "Tramos") tramos, (select count(*) from "__EFMigrationsHistory") migraciones' -c 'select "Codigo" from "Tramos" order by 1'
 superficies | estados | tipos | zonas | rutas | tramos | migraciones 
-------------+---------+-------+-------+-------+--------+-------------
           2 |       2 |     6 |     2 |     3 |      2 |           3
(1 row)

   Codigo   
------------
 RN99990020
 RN99990030
(2 rows)

[rc=0]
```

### Host: el volcado de ayer, restaurado en la computadora nueva

```text
$ docker exec guias-ej-n2-i-nueva createdb -U postgres tramos_de_ayer
[rc=0]
$ docker exec -i guias-ej-n2-i-nueva pg_restore -U postgres --exit-on-error -d tramos_de_ayer < respaldo/tramos.dump
[rc=0]
$ docker exec guias-ej-n2-i-nueva psql -U postgres -d tramos_de_ayer -X -c 'select "Codigo" from "Tramos" order by 1' -c 'select "MigrationId" from "__EFMigrationsHistory" order by 1'
   Codigo   
------------
 RN99990020
 RN99990030
 RN99990040
(3 rows)

           MigrationId           
---------------------------------
 20261209052518_Inicial
 20261209054648_Bacheos
 20261209123002_CatalogoYSemilla
(3 rows)

[rc=0]
```

### Los datos de ayer en la computadora nueva (`3-datos-de-ayer.sh`)

```text
$ dotnet tool restore > /dev/null; dotnet build EJ-N2.I-Migrar-Sembrar-Levantar.slnx -nologo -v q > /dev/null; echo listo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
listo
[rc=0]

### 3.1 El historial de migraciones viajó con el volcado
$ printenv ConnectionStrings__Tramos | sed "s/Password=[^;]*/Password=…/"
Host=localhost;Port=5432;Database=tramos_de_ayer;Username=postgres;Password=…
[rc=0]
$ dotnet ef migrations list --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (14ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209054648_Bacheos
20261209123002_CatalogoYSemilla
[rc=0]
$ dotnet ef database update --project src/EJ-N2.I.Tramos.Infrastructure --startup-project src/EJ-N2.I.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
info: Microsoft.EntityFrameworkCore.Migrations[20405]
      No migrations were applied. The database is already up to date.
No migrations were applied. The database is already up to date.
Done.
[rc=0]

### 3.2 La API, sobre la base restaurada
$ dotnet run --no-build --no-launch-profile --project src/EJ-N2.I.Tramos.WebAPI --urls http://127.0.0.1:5080 &
(la API responde en http://127.0.0.1:5080)
$ curl 'http://127.0.0.1:5080/api/tramos?ruta=RN9999'
[{"id":"00000000-0000-0000-0000-999900200000","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"00000000-0000-0000-0000-999900300000","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"e71bec01-46a9-4d1b-98fa-3587d4253809","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":25.000}]
(HTTP 200)
(API parada)
```

### Host: al terminar

```text
$ docker stop guias-ej-n2-i-nueva
guias-ej-n2-i-nueva
[rc=0]
$ docker volume rm guias-ej-n2-i-ayer guias-ej-n2-i-nueva
guias-ej-n2-i-ayer
guias-ej-n2-i-nueva
[rc=0]
```
