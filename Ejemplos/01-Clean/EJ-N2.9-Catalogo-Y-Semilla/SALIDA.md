# EJ-N2.9 · Salida

El catálogo v1 y la red de ejemplo, sembrados dentro de una migración: lo que queda en una base nueva, que aplicar dos veces (con `dotnet ef`, con `MigrateAsync` o con el script SQL) no duplica nada, que la base rechaza un estado fuera del catálogo, y qué pasa al cambiar el código o la descripción de un valor.

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:01:19 a 07:05:07 (hora de Argentina; 10:01:19 a 10:05:07 UTC, como la muestran los contenedores). Los pasos 1 a 9 y el 12, de 10:01:19 a 10:02:02 UTC; los pasos 10 y 11, en un segundo contenedor del SDK sobre la misma base, de 10:04:19 a 10:04:53 UTC; los pasos 13 y 14, con `psql`, a las 10:05:07 UTC. El paso 15, en otra corrida del SDK, sin base, a las 10:02:19 (13:02:19 UTC).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base y `psql`, `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7). Digest de la base: `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído en el mismo equipo con `docker image inspect --format "{{index .RepoDigests 0}}" postgis/postgis:18-3.7`; la etiqueta apuntaba a esa imagen desde antes de la corrida (su última asignación es anterior).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: en Infrastructure, `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; en la WebAPI, `Microsoft.EntityFrameworkCore.Design` 10.0.12. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **Las dos migraciones nuevas** se generaron antes, con la misma imagen y sin base, y se copiaron a `src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/` sin editarlas. Primero `Bacheos`, con la carpeta que sólo sumaba el bacheo (sin `Catalogos/`, `Semilla/` ni las dos claves foráneas al catálogo); después `CatalogoYSemilla`, con la carpeta completa. Antes de cada una, `dotnet build` (sin el restore, `dotnet ef` responde «Unable to retrieve project metadata»):

```bash
dotnet ef migrations add Bacheos --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations add CatalogoYSemilla --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations
dotnet ef migrations has-pending-model-changes --project src/EJ-N2.9.Tramos.Infrastructure \
  --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
# No changes have been made to the model since the last migration.
```

- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo y, las de los pasos 13 y 14, del tercero):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-9-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# psql, con la misma imagen de la base, en su red (pasos 13 y 14)
docker run --rm -it --network container:ej-n2-9-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e PGPASSWORD=guias postgis/postgis:18-3.7 bash

# al terminar
docker stop ej-n2-9-pg
```

- **Las bases:** `tramos`, la de la aplicación y de `dotnet ef`; `tramos_pruebas`, la de las pruebas, que cada prueba borra y vuelve a crear; `tramos_script`, la que se crea en el paso 13 para aplicar el script con `psql`. Usuario y clave, los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base y sale a internet sólo para el restore. **Volúmenes:** ninguno.
- **Las fallas provocadas:** tres son pruebas que esperan el error de la base (superficie 9, estado 9 y la base sin migrar); la del paso 10 cambia un archivo en una copia de la carpeta (`../EJ-N2.9-cambio`), y el contraste del paso 11, en otra (`../EJ-N2.9-nombre`). Las dos copias se borran al final del paso 11; la carpeta del ejemplo no cambia.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas; «(salió con N)», debajo, marca una orden que terminó con un código distinto de cero (en `diff`, 1 quiere decir que hay diferencias). `idempotente.sql` lo escribe el paso 8 en la carpeta y lo borra el paso 14.

## Resultado, paso por paso

| Paso | Qué se ve |
| --- | --- |
| 1 | Compila: 0 avisos y 0 errores |
| 2 | Sin base, 70 pruebas en verde: 45 en `Domain`, 8 en `Application`, 2 en `WebAPI` y 15 en `Infrastructure` |
| 3 | Las tres migraciones en orden, y la semilla dentro de `CatalogoYSemilla` como `InsertData`: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2 |
| 4 | La base `tramos` no existe: las tres migraciones, `(Pending)` |
| 5 | El SQL de `CatalogoYSemilla`: tres `CREATE TABLE`, los `INSERT` con la clave fijada, dos índices y dos claves foráneas, en una sola transacción |
| 6 | `dotnet ef database update` crea la base y aplica las tres migraciones |
| 7 | La segunda vez: «No migrations were applied. The database is already up to date.» |
| 8 | El script idempotente: 20 `INSERT INTO`, cada bloque dentro de un `IF NOT EXISTS` sobre `__EFMigrationsHistory` |
| 9 | Con base, 11 pruebas en verde. Aplicar dos veces deja los mismos conteos y la segunda no manda ningún `INSERT`. Estado 9: 23503, `FK_Bacheos_EstadosDeBacheo_Estado`. Superficie 9: 23514, `CK_Tramos_Superficie` (la restricción salta antes que la clave foránea nueva). El bacheo del caso se carga sobre el tramo de la semilla sin cargar nada antes |
| 10 | Cambiar `Detectado = 1` por `3`: la migración generada es `DeleteData` del 1 e `InsertData` del 3, sin tocar los bacheos. Con un bacheo en estado 1, la base la rechaza con 23001 (`RESTRICT` de `FK_Bacheos_EstadosDeBacheo_Estado`) y la migración queda `(Pending)` |
| 11 | Cambiar la descripción del valor 2: un solo `UpdateData` sobre `EstadosDeBacheo`. `dotnet ef` avisa igual «may result in the loss of data» |
| 12 | Todo, con base: 81 pruebas en verde (26 en `Infrastructure`) |
| 13 | El script con `psql`, dos veces, sobre una base nueva: los mismos conteos (2, 2, 6, 2, 3, 2 y 3 migraciones); la segunda, sólo un `NOTICE` |
| 14 | Lo que quedó en `tramos` y en `tramos_pruebas` después de la falla: el bacheo sigue en estado 1, el catálogo sin cambios y tres migraciones en el historial |
| 15 | Cambiar el nombre del valor 2 (`Reparado` por `Bacheado`, el miembro del `enum`, en una copia): un solo `UpdateData` sobre la columna `Nombre` de `EstadosDeBacheo`, con el mismo aviso «may result in the loss of data»; el `Down` vuelve a `Reparado` |

## Lo que sirve a quien escribe

- **Repetible por el historial, no por el SQL:** los `INSERT` de la semilla no llevan `ON CONFLICT`; lo que impide duplicar es que la migración no se vuelve a aplicar (pasos 7, 9 y 13).
- **El catálogo cerrado lo hace cumplir la base:** clave foránea (23503) para el estado; para la superficie ya estaba la restricción de `Inicial` (23514), que queda.
- **Cambiar el código de un valor no es renombrarlo:** EF lo trata como borrar una fila e insertar otra; las filas que lo usan no se actualizan, y la clave foránea frena la migración (paso 10). Cambiar la descripción es un `UpdateData` (paso 11), y cambiar el nombre, que aquí es renombrar el miembro del `enum`, también: uno solo, sobre `Nombre` (paso 15).
- **La semilla choca con los datos de prueba:** las pruebas heredadas de EJ-N2.7 dejaron de cargar zonas y rutas, y el alta usa `RN99980010`, porque `RN99990030` ya lo trae la semilla.
- **Mensajes literales** de la base: `insert or update on table "Bacheos" violates foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado"`; `update or delete on table "EstadosDeBacheo" violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado" on table "Bacheos"`. El detalle de la fila sale «redacted» porque la cadena no lleva `Include Error Detail`.

## Salida completa

### 1. La solución compila

```text
$ dotnet --version
10.0.403
$ dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.24
```

### 2. Las pruebas que no piden base

```text
$ dotnet test EJ-N2.9-Catalogo-Y-Semilla.slnx --no-build --filter "Category!=Base" 2>&1 | grep -E "Passed!|Failed!|Failed |error"
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 76 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 79 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 594 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
```

### 3. La semilla dentro de la migración, leída sin base

```text
$ dotnet test tests/EJ-N2.9.Tramos.Infrastructure.Tests/EJ-N2.9.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~MigracionSinBaseTests" --logger "console;verbosity=detailed" 2>&1 | sed -n "/Passed\|Failed\|Standard Output\|^  *[A-Z]/p" | grep -v "^ *at "
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo [549 ms]
  Standard Output Messages:
 Tablas: Zonas, Rutas, Tramos
 CK_Tramos_Superficie: "Superficie" IN (1, 2)
  Passed El_modelo_no_tiene_cambios_sin_migrar [185 ms]
  Passed La_semilla_esta_en_la_migracion_como_operaciones_de_datos [79 ms]
  Standard Output Messages:
 CreateTable  EstadosDeBacheo
 CreateTable  Superficies
 CreateTable  TiposDeActivo
 InsertData   EstadosDeBacheo: 2 filas
 InsertData   Superficies: 2 filas
 InsertData   TiposDeActivo: 6 filas
 InsertData   Zonas: 2 filas
 InsertData   Rutas: 3 filas
 InsertData   Tramos: 2 filas
 CreateIndexOperation
 CreateIndexOperation
 AddForeignKey FK_Bacheos_EstadosDeBacheo_Estado
 AddForeignKey FK_Tramos_Superficies_Superficie
  Passed Las_migraciones_son_Inicial_Bacheos_y_CatalogoYSemilla_en_ese_orden [1 ms]
  Standard Output Messages:
 Migraciones del ensamblado: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla
     Passed: 4
 Total time: 1.4339 Seconds
```

### 4. La herramienta local; la base todavía no existe

```text
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
$ dotnet ef migrations list --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
20261209095205_Bacheos (Pending)
20261209095214_CatalogoYSemilla (Pending)
```

### 5. Leer antes de aplicar: el SQL de CatalogoYSemilla

```text
$ dotnet ef migrations script Bacheos CatalogoYSemilla --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
START TRANSACTION;
CREATE TABLE "EstadosDeBacheo" (
    "Codigo" integer NOT NULL,
    "Nombre" character varying(40) NOT NULL,
    "Descripcion" character varying(100) NOT NULL,
    CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
);

CREATE TABLE "Superficies" (
    "Codigo" integer NOT NULL,
    "Nombre" character varying(40) NOT NULL,
    "Descripcion" character varying(100) NOT NULL,
    CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
);

CREATE TABLE "TiposDeActivo" (
    "Codigo" integer NOT NULL,
    "Nombre" character varying(60) NOT NULL,
    "Naturaleza" character varying(10),
    CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
);

INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
VALUES (1, 'Registrado, sin reparar', 'Detectado');
INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
VALUES (2, 'Registrado como reparado', 'Reparado');

INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');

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

INSERT INTO "Zonas" ("Id", "Nombre")
VALUES (1, 'Zona Norte');
INSERT INTO "Zonas" ("Id", "Nombre")
VALUES (2, 'Zona Sur');

INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
VALUES ('RH0001', 'Ruta del sur', 2);
INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
VALUES ('RN9998', 'Ruta del puerto', 1);
INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
VALUES ('RN9999', 'Ruta de ejemplo', 1);

INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);

CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");

CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");

ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;

ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209095214_CatalogoYSemilla', '10.0.12');

COMMIT;
```

### 6. Primera actualización: crea la base y aplica las tres migraciones

```text
$ dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (34ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.info: Microsoft.EntityFrameworkCore.Migrations[20411]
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
      Applying migration '20261209095205_Bacheos'.
Applying migration '20261209095205_Bacheos'.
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
      VALUES ('20261209095205_Bacheos', '10.0.12');
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209095214_CatalogoYSemilla'.
Applying migration '20261209095214_CatalogoYSemilla'.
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
      Executed DbCommand (8ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Registrado, sin reparar', 'Detectado');
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Registrado como reparado', 'Reparado');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (1, 'Zona Norte');
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (2, 'Zona Sur');
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      VALUES ('20261209095214_CatalogoYSemilla', '10.0.12');
Done.
```

### 7. Segunda actualización: no aplica nada

```text
$ dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (18ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
$ dotnet ef migrations list --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209095205_Bacheos
20261209095214_CatalogoYSemilla
```

### 8. El script idempotente: cada bloque pregunta por el historial

```text
$ dotnet ef migrations script --idempotent --output idempotente.sql --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build
$ grep -c "INSERT INTO" idempotente.sql
20
$ grep -n -B1 -A12 "MigrationId\" = '[0-9]*_CatalogoYSemilla'" idempotente.sql | sed -n "1,40p"
123-BEGIN
124:    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095214_CatalogoYSemilla') THEN
125-    CREATE TABLE "EstadosDeBacheo" (
126-        "Codigo" integer NOT NULL,
127-        "Nombre" character varying(40) NOT NULL,
128-        "Descripcion" character varying(100) NOT NULL,
129-        CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
130-    );
131-    END IF;
132-END $EF$;
133-
134-DO $EF$
135-BEGIN
136:    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095214_CatalogoYSemilla') THEN
137-    CREATE TABLE "Superficies" (
138-        "Codigo" integer NOT NULL,
139-        "Nombre" character varying(40) NOT NULL,
140-        "Descripcion" character varying(100) NOT NULL,
141-        CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
142-    );
143-    END IF;
144-END $EF$;
145-
146-DO $EF$
147-BEGIN
148:    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095214_CatalogoYSemilla') THEN
149-    CREATE TABLE "TiposDeActivo" (
150-        "Codigo" integer NOT NULL,
151-        "Nombre" character varying(60) NOT NULL,
152-        "Naturaleza" character varying(10),
153-        CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
154-    );
155-    END IF;
156-END $EF$;
157-
158-DO $EF$
159-BEGIN
160:    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095214_CatalogoYSemilla') THEN
161-    INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
162-    VALUES (1, 'Registrado, sin reparar', 'Detectado');
```

### 9. Las pruebas con base (categoría Base), con su salida

```text
$ dotnet test tests/EJ-N2.9.Tramos.Infrastructure.Tests/EJ-N2.9.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/tests/EJ-N2.9.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/tests/EJ-N2.9.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/tests/EJ-N2.9.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 11 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = 1
     ORDER BY r."Codigo"
Estado de cada ruta: Unchanged, Unchanged
Entidades que sigue el contexto: 2
Después de cambiar el nombre, RN9998 está Modified
SQL> UPDATE "Rutas" SET "Nombre" = @p0
     WHERE "Codigo" = @p1;
     @p1 = 'RN9998'
     @p0 = 'Ruta del puerto nuevo'
SaveChangesAsync devolvió 1

SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9998'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99980010'
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
     @p0 = d0a54ba2-e5ed-44e9-badf-77dcf1a57c1f
     @p1 = 'RN99980010'
     @p2 = 8
     @p3 = 0
     @p4 = 'RN9998'
     @p5 = 2
Tramo RN99980010, estado después del alta: Unchanged; RutaCodigo = RN9998

SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN1234'
DomainException: La ruta RN1234 no existe.
SQL> SELECT count(*)::int
     FROM "Tramos" AS t

SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = @zonaId
     ORDER BY r."Codigo"
     @zonaId = 1
Rutas de la zona 1: RN9998 «Ruta del puerto», RN9999 «Ruta de ejemplo»
Estado de cada ruta: Detached, Detached
Entidades que sigue el contexto: 0
SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = @zonaId
     ORDER BY r."Codigo"
     @zonaId = 1
¿La misma ruta, leída dos veces, es el mismo objeto? False
Cambié el nombre de RN9998 y SaveChangesAsync devolvió 0, con 0 comandos SQL
SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."Codigo" = 'RN9998'
     LIMIT 2
En la base, RN9998 sigue «Ruta del puerto»

SQL (falló)> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Migraciones pendientes: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla
SQL (falló)> INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p0, @p1);
     @p0 = 1
     @p1 = 'Zona Norte'
DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
La base respondió SqlState 42P01: relation "Zonas" does not exist

SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
     VALUES (@p0, @p1, @p2, 20, 25, 'RN9999')
     @p0 = 79e5eb00-7fff-46eb-840d-0197fa1def3a
     @p1 = 'RN99990040'
     @p2 = 9
Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie: new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
Superficie 2: entró (1 fila)

Primera vez:
SQL> CREATE DATABASE tramos_pruebas;
SQL> SELECT 1
SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
         "MigrationId" character varying(150) NOT NULL,
         "ProductVersion" character varying(32) NOT NULL,
         CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
     );
SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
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
SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
     VALUES ('20261209052518_Inicial', '10.0.12');
SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> CREATE TABLE "Bacheos" (
         "Id" uuid NOT NULL,
         "TramoId" uuid NOT NULL,
         "ProgresivaKm" numeric(9,3) NOT NULL,
         "AreaM2" numeric(7,2) NOT NULL,
         "Estado" integer NOT NULL,
         CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
         CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
     );
SQL> CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
     VALUES ('20261209095205_Bacheos', '10.0.12');
SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> CREATE TABLE "EstadosDeBacheo" (
         "Codigo" integer NOT NULL,
         "Nombre" character varying(40) NOT NULL,
         "Descripcion" character varying(100) NOT NULL,
         CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
     );
SQL> CREATE TABLE "Superficies" (
         "Codigo" integer NOT NULL,
         "Nombre" character varying(40) NOT NULL,
         "Descripcion" character varying(100) NOT NULL,
         CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
     );
SQL> CREATE TABLE "TiposDeActivo" (
         "Codigo" integer NOT NULL,
         "Nombre" character varying(60) NOT NULL,
         "Naturaleza" character varying(10),
         CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
     );
SQL> INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
     VALUES (1, 'Registrado, sin reparar', 'Detectado');
     INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
     VALUES (2, 'Registrado como reparado', 'Reparado');
SQL> INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
     VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
     INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
     VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
SQL> INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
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
SQL> INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (1, 'Zona Norte');
     INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (2, 'Zona Sur');
SQL> INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES ('RH0001', 'Ruta del sur', 2);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES ('RN9998', 'Ruta del puerto', 1);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES ('RN9999', 'Ruta de ejemplo', 1);
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
     INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);
SQL> CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");
SQL> CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");
SQL> ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;
SQL> ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;
SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
     VALUES ('20261209095214_CatalogoYSemilla', '10.0.12');
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Aplicadas: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla

Lo que quedó en la base (pg_constraint e índices):
  "Bacheos" · Bacheos_AreaM2_not_null · NOT NULL "AreaM2"
  "Bacheos" · Bacheos_Estado_not_null · NOT NULL "Estado"
  "Bacheos" · Bacheos_Id_not_null · NOT NULL "Id"
  "Bacheos" · Bacheos_ProgresivaKm_not_null · NOT NULL "ProgresivaKm"
  "Bacheos" · Bacheos_TramoId_not_null · NOT NULL "TramoId"
  "Bacheos" · FK_Bacheos_EstadosDeBacheo_Estado · FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo"("Codigo") ON DELETE RESTRICT
  "Bacheos" · FK_Bacheos_Tramos_TramoId · FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE RESTRICT
  "Bacheos" · PK_Bacheos · PRIMARY KEY ("Id")
  "EstadosDeBacheo" · EstadosDeBacheo_Codigo_not_null · NOT NULL "Codigo"
  "EstadosDeBacheo" · EstadosDeBacheo_Descripcion_not_null · NOT NULL "Descripcion"
  "EstadosDeBacheo" · EstadosDeBacheo_Nombre_not_null · NOT NULL "Nombre"
  "EstadosDeBacheo" · PK_EstadosDeBacheo · PRIMARY KEY ("Codigo")
  "Rutas" · FK_Rutas_Zonas_ZonaId · FOREIGN KEY ("ZonaId") REFERENCES "Zonas"("Id") ON DELETE RESTRICT
  "Rutas" · PK_Rutas · PRIMARY KEY ("Codigo")
  "Rutas" · Rutas_Codigo_not_null · NOT NULL "Codigo"
  "Rutas" · Rutas_Nombre_not_null · NOT NULL "Nombre"
  "Rutas" · Rutas_ZonaId_not_null · NOT NULL "ZonaId"
  "Superficies" · PK_Superficies · PRIMARY KEY ("Codigo")
  "Superficies" · Superficies_Codigo_not_null · NOT NULL "Codigo"
  "Superficies" · Superficies_Descripcion_not_null · NOT NULL "Descripcion"
  "Superficies" · Superficies_Nombre_not_null · NOT NULL "Nombre"
  "TiposDeActivo" · PK_TiposDeActivo · PRIMARY KEY ("Codigo")
  "TiposDeActivo" · TiposDeActivo_Codigo_not_null · NOT NULL "Codigo"
  "TiposDeActivo" · TiposDeActivo_Nombre_not_null · NOT NULL "Nombre"
  "Tramos" · CK_Tramos_Superficie · CHECK (("Superficie" = ANY (ARRAY[1, 2])))
  "Tramos" · FK_Tramos_Rutas_RutaCodigo · FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT
  "Tramos" · FK_Tramos_Superficies_Superficie · FOREIGN KEY ("Superficie") REFERENCES "Superficies"("Codigo") ON DELETE RESTRICT
  "Tramos" · PK_Tramos · PRIMARY KEY ("Id")
  "Tramos" · Tramos_Id_not_null · NOT NULL "Id"
  "Tramos" · Tramos_ProgresivaDestinoKm_not_null · NOT NULL "ProgresivaDestinoKm"
  "Tramos" · Tramos_ProgresivaOrigenKm_not_null · NOT NULL "ProgresivaOrigenKm"
  "Tramos" · Tramos_Superficie_not_null · NOT NULL "Superficie"
  "Zonas" · PK_Zonas · PRIMARY KEY ("Id")
  "Zonas" · Zonas_Id_not_null · NOT NULL "Id"
  "Zonas" · Zonas_Nombre_not_null · NOT NULL "Nombre"
  "__EFMigrationsHistory" · PK___EFMigrationsHistory · PRIMARY KEY ("MigrationId")
  "__EFMigrationsHistory" · __EFMigrationsHistory_MigrationId_not_null · NOT NULL "MigrationId"
  "__EFMigrationsHistory" · __EFMigrationsHistory_ProductVersion_not_null · NOT NULL "ProductVersion"
  Bacheos · IX_Bacheos_Estado
  Bacheos · IX_Bacheos_TramoId
  Bacheos · PK_Bacheos
  EstadosDeBacheo · PK_EstadosDeBacheo
  Rutas · IX_Rutas_ZonaId
  Rutas · PK_Rutas
  Superficies · PK_Superficies
  TiposDeActivo · PK_TiposDeActivo
  Tramos · IX_Tramos_Codigo
  Tramos · IX_Tramos_RutaCodigo
  Tramos · IX_Tramos_Superficie
  Tramos · PK_Tramos
  Zonas · IX_Zonas_Nombre
  Zonas · PK_Zonas
  __EFMigrationsHistory · PK___EFMigrationsHistory

Segunda vez:
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
SQL> SELECT 1
SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
         "MigrationId" character varying(150) NOT NULL,
         "ProductVersion" character varying(32) NOT NULL,
         CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
     );
SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Aplicadas: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla

Después de la primera vez: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2, Bacheos 0
Segunda vez (el SQL que manda EF):
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
SQL> SELECT 1
SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
         "MigrationId" character varying(150) NOT NULL,
         "ProductVersion" character varying(32) NOT NULL,
         CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
     );
SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Después de la segunda vez: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2, Bacheos 0

SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = '00000000-0000-0000-0000-999900200000'
     LIMIT 2
Tramo de la semilla: RN99990020, Pavimentada, de 0.000 a 12.500 km
SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
     VALUES (@p0, @p1, @p2, @p3, @p4);
     @p0 = 733ef6f3-7740-4ac4-a4c4-d46952435a23
     @p1 = 1.80
     @p2 = 1
     @p3 = 3.25
     @p4 = 00000000-0000-0000-0000-999900200000
SQL> SELECT count(*)::int
     FROM "Bacheos" AS b
     WHERE b."Estado" = 1

  Passed Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [1 s]
  Standard Output Messages:
 SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
      FROM "Rutas" AS r
      WHERE r."ZonaId" = 1
      ORDER BY r."Codigo"
 Estado de cada ruta: Unchanged, Unchanged
 Entidades que sigue el contexto: 2
 Después de cambiar el nombre, RN9998 está Modified
 SQL> UPDATE "Rutas" SET "Nombre" = @p0
      WHERE "Codigo" = @p1;
      @p1 = 'RN9998'
      @p0 = 'Ruta del puerto nuevo'
 SaveChangesAsync devolvió 1


  Passed El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [199 ms]
  Standard Output Messages:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9998'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99980010'
 SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
      @p0 = d0a54ba2-e5ed-44e9-badf-77dcf1a57c1f
      @p1 = 'RN99980010'
      @p2 = 8
      @p3 = 0
      @p4 = 'RN9998'
      @p5 = 2
 Tramo RN99980010, estado después del alta: Unchanged; RutaCodigo = RN9998


  Passed El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [89 ms]
  Standard Output Messages:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN1234'
 DomainException: La ruta RN1234 no existe.
 SQL> SELECT count(*)::int
      FROM "Tramos" AS t


  Passed Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [78 ms]
  Standard Output Messages:
 SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
      FROM "Rutas" AS r
      WHERE r."ZonaId" = @zonaId
      ORDER BY r."Codigo"
      @zonaId = 1
 Rutas de la zona 1: RN9998 «Ruta del puerto», RN9999 «Ruta de ejemplo»
 Estado de cada ruta: Detached, Detached
 Entidades que sigue el contexto: 0
 SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
      FROM "Rutas" AS r
      WHERE r."ZonaId" = @zonaId
      ORDER BY r."Codigo"
      @zonaId = 1
 ¿La misma ruta, leída dos veces, es el mismo objeto? False
 Cambié el nombre de RN9998 y SaveChangesAsync devolvió 0, con 0 comandos SQL
 SQL> SELECT r."Codigo", r."Nombre", r."ZonaId"
      FROM "Rutas" AS r
      WHERE r."Codigo" = 'RN9998'
      LIMIT 2
 En la base, RN9998 sigue «Ruta del puerto»


  Passed Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [38 ms]
  Standard Output Messages:
 SQL (falló)> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Migraciones pendientes: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla
 SQL (falló)> INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (@p0, @p1);
      @p0 = 1
      @p1 = 'Zona Norte'
 DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
 La base respondió SqlState 42P01: relation "Zonas" does not exist


  Passed Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [57 ms]
  Standard Output Messages:
 SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
      VALUES (@p0, @p1, @p2, 20, 25, 'RN9999')
      @p0 = 79e5eb00-7fff-46eb-840d-0197fa1def3a
      @p1 = 'RN99990040'
      @p2 = 9
 Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie: new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
 Superficie 2: entró (1 fila)


  Passed Migrar_crea_la_base_le_aplica_las_tres_migraciones_y_una_segunda_vez_no_aplica_nada [122 ms]
  Standard Output Messages:
 Primera vez:
 SQL> CREATE DATABASE tramos_pruebas;
 SQL> SELECT 1
 SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
 SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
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
 SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209052518_Inicial', '10.0.12');
 SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
 SQL> CREATE TABLE "Bacheos" (
          "Id" uuid NOT NULL,
          "TramoId" uuid NOT NULL,
          "ProgresivaKm" numeric(9,3) NOT NULL,
          "AreaM2" numeric(7,2) NOT NULL,
          "Estado" integer NOT NULL,
          CONSTRAINT "PK_Bacheos" PRIMARY KEY ("Id"),
          CONSTRAINT "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos" ("Id") ON DELETE RESTRICT
      );
 SQL> CREATE INDEX "IX_Bacheos_TramoId" ON "Bacheos" ("TramoId");
 SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209095205_Bacheos', '10.0.12');
 SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
 SQL> CREATE TABLE "EstadosDeBacheo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_EstadosDeBacheo" PRIMARY KEY ("Codigo")
      );
 SQL> CREATE TABLE "Superficies" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(40) NOT NULL,
          "Descripcion" character varying(100) NOT NULL,
          CONSTRAINT "PK_Superficies" PRIMARY KEY ("Codigo")
      );
 SQL> CREATE TABLE "TiposDeActivo" (
          "Codigo" integer NOT NULL,
          "Nombre" character varying(60) NOT NULL,
          "Naturaleza" character varying(10),
          CONSTRAINT "PK_TiposDeActivo" PRIMARY KEY ("Codigo")
      );
 SQL> INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Registrado, sin reparar', 'Detectado');
      INSERT INTO "EstadosDeBacheo" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Registrado como reparado', 'Reparado');
 SQL> INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (1, 'Tramo con calzada pavimentada', 'Pavimentada');
      INSERT INTO "Superficies" ("Codigo", "Descripcion", "Nombre")
      VALUES (2, 'Tramo sin pavimentar', 'NoPavimentada');
 SQL> INSERT INTO "TiposDeActivo" ("Codigo", "Naturaleza", "Nombre")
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
 SQL> INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (1, 'Zona Norte');
      INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (2, 'Zona Sur');
 SQL> INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RH0001', 'Ruta del sur', 2);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9998', 'Ruta del puerto', 1);
      INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
      VALUES ('RN9999', 'Ruta de ejemplo', 1);
 SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900200000', 'RN99990020', 12.5, 0.0, 'RN9999', 1);
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES ('00000000-0000-0000-0000-999900300000', 'RN99990030', 20.0, 12.5, 'RN9999', 2);
 SQL> CREATE INDEX "IX_Tramos_Superficie" ON "Tramos" ("Superficie");
 SQL> CREATE INDEX "IX_Bacheos_Estado" ON "Bacheos" ("Estado");
 SQL> ALTER TABLE "Bacheos" ADD CONSTRAINT "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo" ("Codigo") ON DELETE RESTRICT;
 SQL> ALTER TABLE "Tramos" ADD CONSTRAINT "FK_Tramos_Superficies_Superficie" FOREIGN KEY ("Superficie") REFERENCES "Superficies" ("Codigo") ON DELETE RESTRICT;
 SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209095214_CatalogoYSemilla', '10.0.12');
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Aplicadas: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla
 
 Lo que quedó en la base (pg_constraint e índices):
   "Bacheos" · Bacheos_AreaM2_not_null · NOT NULL "AreaM2"
   "Bacheos" · Bacheos_Estado_not_null · NOT NULL "Estado"
   "Bacheos" · Bacheos_Id_not_null · NOT NULL "Id"
   "Bacheos" · Bacheos_ProgresivaKm_not_null · NOT NULL "ProgresivaKm"
   "Bacheos" · Bacheos_TramoId_not_null · NOT NULL "TramoId"
   "Bacheos" · FK_Bacheos_EstadosDeBacheo_Estado · FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo"("Codigo") ON DELETE RESTRICT
   "Bacheos" · FK_Bacheos_Tramos_TramoId · FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE RESTRICT
   "Bacheos" · PK_Bacheos · PRIMARY KEY ("Id")
   "EstadosDeBacheo" · EstadosDeBacheo_Codigo_not_null · NOT NULL "Codigo"
   "EstadosDeBacheo" · EstadosDeBacheo_Descripcion_not_null · NOT NULL "Descripcion"
   "EstadosDeBacheo" · EstadosDeBacheo_Nombre_not_null · NOT NULL "Nombre"
   "EstadosDeBacheo" · PK_EstadosDeBacheo · PRIMARY KEY ("Codigo")
   "Rutas" · FK_Rutas_Zonas_ZonaId · FOREIGN KEY ("ZonaId") REFERENCES "Zonas"("Id") ON DELETE RESTRICT
   "Rutas" · PK_Rutas · PRIMARY KEY ("Codigo")
   "Rutas" · Rutas_Codigo_not_null · NOT NULL "Codigo"
   "Rutas" · Rutas_Nombre_not_null · NOT NULL "Nombre"
   "Rutas" · Rutas_ZonaId_not_null · NOT NULL "ZonaId"
   "Superficies" · PK_Superficies · PRIMARY KEY ("Codigo")
   "Superficies" · Superficies_Codigo_not_null · NOT NULL "Codigo"
   "Superficies" · Superficies_Descripcion_not_null · NOT NULL "Descripcion"
   "Superficies" · Superficies_Nombre_not_null · NOT NULL "Nombre"
   "TiposDeActivo" · PK_TiposDeActivo · PRIMARY KEY ("Codigo")
   "TiposDeActivo" · TiposDeActivo_Codigo_not_null · NOT NULL "Codigo"
   "TiposDeActivo" · TiposDeActivo_Nombre_not_null · NOT NULL "Nombre"
   "Tramos" · CK_Tramos_Superficie · CHECK (("Superficie" = ANY (ARRAY[1, 2])))
   "Tramos" · FK_Tramos_Rutas_RutaCodigo · FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT
   "Tramos" · FK_Tramos_Superficies_Superficie · FOREIGN KEY ("Superficie") REFERENCES "Superficies"("Codigo") ON DELETE RESTRICT
   "Tramos" · PK_Tramos · PRIMARY KEY ("Id")
   "Tramos" · Tramos_Id_not_null · NOT NULL "Id"
   "Tramos" · Tramos_ProgresivaDestinoKm_not_null · NOT NULL "ProgresivaDestinoKm"
   "Tramos" · Tramos_ProgresivaOrigenKm_not_null · NOT NULL "ProgresivaOrigenKm"
   "Tramos" · Tramos_Superficie_not_null · NOT NULL "Superficie"
   "Zonas" · PK_Zonas · PRIMARY KEY ("Id")
   "Zonas" · Zonas_Id_not_null · NOT NULL "Id"
   "Zonas" · Zonas_Nombre_not_null · NOT NULL "Nombre"
   "__EFMigrationsHistory" · PK___EFMigrationsHistory · PRIMARY KEY ("MigrationId")
   "__EFMigrationsHistory" · __EFMigrationsHistory_MigrationId_not_null · NOT NULL "MigrationId"
   "__EFMigrationsHistory" · __EFMigrationsHistory_ProductVersion_not_null · NOT NULL "ProductVersion"
   Bacheos · IX_Bacheos_Estado
   Bacheos · IX_Bacheos_TramoId
   Bacheos · PK_Bacheos
   EstadosDeBacheo · PK_EstadosDeBacheo
   Rutas · IX_Rutas_ZonaId
   Rutas · PK_Rutas
   Superficies · PK_Superficies
   TiposDeActivo · PK_TiposDeActivo
   Tramos · IX_Tramos_Codigo
   Tramos · IX_Tramos_RutaCodigo
   Tramos · IX_Tramos_Superficie
   Tramos · PK_Tramos
   Zonas · IX_Zonas_Nombre
   Zonas · PK_Zonas
   __EFMigrationsHistory · PK___EFMigrationsHistory
 
 Segunda vez:
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 SQL> SELECT 1
 SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
 SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Aplicadas: 20261209052518_Inicial, 20261209095205_Bacheos, 20261209095214_CatalogoYSemilla


  Passed Aplicar_dos_veces_no_duplica_el_catalogo_ni_la_red [71 ms]
  Standard Output Messages:
 Después de la primera vez: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2, Bacheos 0
 Segunda vez (el SQL que manda EF):
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 SQL> SELECT 1
 SQL> CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
          "MigrationId" character varying(150) NOT NULL,
          "ProductVersion" character varying(32) NOT NULL,
          CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
      );
 SQL> LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Después de la segunda vez: Superficies 2, EstadosDeBacheo 2, TiposDeActivo 6, Zonas 2, Rutas 3, Tramos 2, Bacheos 0


  Passed Con_la_red_sembrada_el_bacheo_del_caso_se_carga_sin_cargar_nada_antes [106 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = '00000000-0000-0000-0000-999900200000'
      LIMIT 2
 Tramo de la semilla: RN99990020, Pavimentada, de 0.000 a 12.500 km
 SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
      VALUES (@p0, @p1, @p2, @p3, @p4);
      @p0 = 733ef6f3-7740-4ac4-a4c4-d46952435a23
      @p1 = 1.80
      @p2 = 1
      @p3 = 3.25
      @p4 = 00000000-0000-0000-0000-999900200000
 SQL> SELECT count(*)::int
      FROM "Bacheos" AS b
      WHERE b."Estado" = 1


Superficies:
  1 · Pavimentada · Tramo con calzada pavimentada
  2 · NoPavimentada · Tramo sin pavimentar
EstadosDeBacheo:
  1 · Detectado · Registrado, sin reparar
  2 · Reparado · Registrado como reparado
TiposDeActivo:
  1 · Bacheo o daño de pavimento · Puntual
  2 · Señal horizontal · Lineal
  3 · Señal vertical · Puntual
  4 · Banquina · Lineal
  5 · Alcantarilla · (sin naturaleza)
  6 · Defensa · (sin naturaleza)

SQL (falló)> INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado")
     VALUES (@p0, @p1, 3.25, 1.80, @p2)
     @p0 = 939d234d-6e0f-47a0-a24d-0c8585cc62a4
     @p1 = 00000000-0000-0000-0000-999900200000
     @p2 = 9
Estado 9: SqlState 23503, restricción FK_Bacheos_EstadosDeBacheo_Estado: insert or update on table "Bacheos" violates foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado"
Detalle: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Estado 1: entró (1 fila)

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_catalogo_queda_en_la_base_con_su_codigo_y_su_nombre [89 ms]
  Standard Output Messages:
 Superficies:
   1 · Pavimentada · Tramo con calzada pavimentada
   2 · NoPavimentada · Tramo sin pavimentar
 EstadosDeBacheo:
   1 · Detectado · Registrado, sin reparar
   2 · Reparado · Registrado como reparado
 TiposDeActivo:
   1 · Bacheo o daño de pavimento · Puntual
   2 · Señal horizontal · Lineal
   3 · Señal vertical · Puntual
   4 · Banquina · Lineal
   5 · Alcantarilla · (sin naturaleza)
   6 · Defensa · (sin naturaleza)


  Passed Falla_un_estado_fuera_del_catalogo_escrito_por_SQL_lo_rechaza_la_base_con_23503 [82 ms]
  Standard Output Messages:
 SQL (falló)> INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado")
      VALUES (@p0, @p1, 3.25, 1.80, @p2)
      @p0 = 939d234d-6e0f-47a0-a24d-0c8585cc62a4
      @p1 = 00000000-0000-0000-0000-999900200000
      @p2 = 9
 Estado 9: SqlState 23503, restricción FK_Bacheos_EstadosDeBacheo_Estado: insert or update on table "Bacheos" violates foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado"
 Detalle: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
 Estado 1: entró (1 fila)



Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 2.9923 Seconds
```

### 10. Falla provocada: cambiar el código de un valor que está en uso

```text
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
$ dotnet test tests/EJ-N2.9.Tramos.Infrastructure.Tests/EJ-N2.9.Tramos.Infrastructure.Tests.csproj --no-build --filter "Name=Con_la_red_sembrada_el_bacheo_del_caso_se_carga_sin_cargar_nada_antes" 2>&1 | grep -E "Passed!|Failed!"
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
$ mkdir ../EJ-N2.9-cambio && tar -c --exclude=bin --exclude=obj . | tar -x -C ../EJ-N2.9-cambio && cd ../EJ-N2.9-cambio
$ sed -i "s/Detectado = 1,/Detectado = 3,/" src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs
$ diff /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla/src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs
10c10
<     Detectado = 1,
---
>     Detectado = 3,
(salió con 1)
$ dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:08.86
$ dotnet ef migrations add CambioDeCodigo --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations 2>&1 | tail -n 3
Build succeeded.
An operation was scaffolded that may result in the loss of data. Please review the migration for accuracy.
Done. To undo this action, use 'ef migrations remove'
$ sed -n "/protected override void Up/,/^        }/p" src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/*_CambioDeCodigo.cs
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EstadosDeBacheo",
                keyColumn: "Codigo",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "EstadosDeBacheo",
                columns: new[] { "Codigo", "Descripcion", "Nombre" },
                values: new object[] { 3, "Registrado, sin reparar", "Detectado" });
        }
$ dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --connection "$ConnectionStrings__TramosPruebas"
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
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209100438_CambioDeCodigo'.
Applying migration '20261209100438_CambioDeCodigo'.
fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
      Failed executing DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      DELETE FROM "EstadosDeBacheo"
      WHERE "Codigo" = 1;
Failed executing DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
DELETE FROM "EstadosDeBacheo"
WHERE "Codigo" = 1;
Npgsql.PostgresException (0x80004005): 23001: update or delete on table "EstadosDeBacheo" violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado" on table "Bacheos"

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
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
    SqlState: 23001
    MessageText: update or delete on table "EstadosDeBacheo" violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado" on table "Bacheos"
    Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
    SchemaName: public
    TableName: Bacheos
    ConstraintName: FK_Bacheos_EstadosDeBacheo_Estado
    File: ri_triggers.c
    Line: 2839
    Routine: ri_ReportViolation
23001: update or delete on table "EstadosDeBacheo" violates RESTRICT setting of foreign key constraint "FK_Bacheos_EstadosDeBacheo_Estado" on table "Bacheos"

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
(salió con 1)
$ dotnet ef migrations list --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --no-build --connection "$ConnectionStrings__TramosPruebas"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (14ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
20261209095205_Bacheos
20261209095214_CatalogoYSemilla
20261209100438_CambioDeCodigo (Pending)
$ cd /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla
```

### 11. Contraste: cambiar la descripción de un valor

```text
$ mkdir ../EJ-N2.9-nombre && tar -c --exclude=bin --exclude=obj . | tar -x -C ../EJ-N2.9-nombre && cd ../EJ-N2.9-nombre
$ sed -i "s/\"Registrado como reparado\"/\"Reparado en obra\"/" src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/CatalogoConfiguration.cs
$ dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:03.81
$ dotnet ef migrations add CambioDeDescripcion --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations 2>&1 | tail -n 3
Build succeeded.
An operation was scaffolded that may result in the loss of data. Please review the migration for accuracy.
Done. To undo this action, use 'ef migrations remove'
$ sed -n "/protected override void Up/,/^        }/p" src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/*_CambioDeDescripcion.cs
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EstadosDeBacheo",
                keyColumn: "Codigo",
                keyValue: 2,
                column: "Descripcion",
                value: "Reparado en obra");
        }
$ cd /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla
$ rm -rf ../EJ-N2.9-cambio ../EJ-N2.9-nombre
```

### 12. Estado final: todas las pruebas, con base

```text
$ dotnet test EJ-N2.9-Catalogo-Y-Semilla.slnx --no-build 2>&1 | grep -E "Passed!|Failed!|Failed "
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 22 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 40 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 390 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
```

### 13. El script con psql, dos veces, en una base nueva

```text
$ psql -h localhost -U postgres -c "CREATE DATABASE tramos_script"
CREATE DATABASE
$ psql -h localhost -U postgres -d tramos_script -v ON_ERROR_STOP=1 -q -f idempotente.sql
$ psql -h localhost -U postgres -d tramos_script -c 'SELECT (SELECT count(*) FROM "Superficies") AS superficies, (SELECT count(*) FROM "EstadosDeBacheo") AS estados, (SELECT count(*) FROM "TiposDeActivo") AS tipos, (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas, (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones'
 superficies | estados | tipos | zonas | rutas | tramos | migraciones 
-------------+---------+-------+-------+-------+--------+-------------
           2 |       2 |     6 |     2 |     3 |      2 |           3
(1 row)

$ psql -h localhost -U postgres -d tramos_script -v ON_ERROR_STOP=1 -q -f idempotente.sql
psql:idempotente.sql:5: NOTICE:  relation "__EFMigrationsHistory" already exists, skipping
$ psql -h localhost -U postgres -d tramos_script -c 'SELECT (SELECT count(*) FROM "Superficies") AS superficies, (SELECT count(*) FROM "EstadosDeBacheo") AS estados, (SELECT count(*) FROM "TiposDeActivo") AS tipos, (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas, (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones'
 superficies | estados | tipos | zonas | rutas | tramos | migraciones 
-------------+---------+-------+-------+-------+--------+-------------
           2 |       2 |     6 |     2 |     3 |      2 |           3
(1 row)
```

### 14. Lo que quedó en las bases

```text
$ psql -h localhost -U postgres -d tramos -c 'SELECT (SELECT count(*) FROM "Superficies") AS superficies, (SELECT count(*) FROM "EstadosDeBacheo") AS estados, (SELECT count(*) FROM "TiposDeActivo") AS tipos, (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas, (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones'
 superficies | estados | tipos | zonas | rutas | tramos | migraciones 
-------------+---------+-------+-------+-------+--------+-------------
           2 |       2 |     6 |     2 |     3 |      2 |           3
(1 row)

$ psql -h localhost -U postgres -d tramos -c "SELECT * FROM \"EstadosDeBacheo\" ORDER BY \"Codigo\""
 Codigo |  Nombre   |       Descripcion        
--------+-----------+--------------------------
      1 | Detectado | Registrado, sin reparar
      2 | Reparado  | Registrado como reparado
(2 rows)

$ psql -h localhost -U postgres -d tramos -c "SELECT \"Codigo\", \"Superficie\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\" FROM \"Tramos\" ORDER BY \"Codigo\""
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+------------+--------------------+---------------------+------------
 RN99990020 |          1 |              0.000 |              12.500 | RN9999
 RN99990030 |          2 |             12.500 |              20.000 | RN9999
(2 rows)

$ psql -h localhost -U postgres -d tramos -c "\d \"Bacheos\""
                    Table "public.Bacheos"
    Column    |     Type     | Collation | Nullable | Default 
--------------+--------------+-----------+----------+---------
 Id           | uuid         |           | not null | 
 TramoId      | uuid         |           | not null | 
 ProgresivaKm | numeric(9,3) |           | not null | 
 AreaM2       | numeric(7,2) |           | not null | 
 Estado       | integer      |           | not null | 
Indexes:
    "PK_Bacheos" PRIMARY KEY, btree ("Id")
    "IX_Bacheos_Estado" btree ("Estado")
    "IX_Bacheos_TramoId" btree ("TramoId")
Foreign-key constraints:
    "FK_Bacheos_EstadosDeBacheo_Estado" FOREIGN KEY ("Estado") REFERENCES "EstadosDeBacheo"("Codigo") ON DELETE RESTRICT
    "FK_Bacheos_Tramos_TramoId" FOREIGN KEY ("TramoId") REFERENCES "Tramos"("Id") ON DELETE RESTRICT

$ psql -h localhost -U postgres -d tramos_pruebas -c "SELECT \"Estado\", count(*) FROM \"Bacheos\" GROUP BY 1; SELECT \"Codigo\", \"Nombre\" FROM \"EstadosDeBacheo\" ORDER BY 1; SELECT \"MigrationId\" FROM \"__EFMigrationsHistory\" ORDER BY 1"
 Estado | count 
--------+-------
      1 |     1
(1 row)

 Codigo |  Nombre   
--------+-----------
      1 | Detectado
      2 | Reparado
(2 rows)

           MigrationId           
---------------------------------
 20261209052518_Inicial
 20261209095205_Bacheos
 20261209095214_CatalogoYSemilla
(3 rows)

$ rm idempotente.sql
```

### 15. Contraste: cambiar el nombre de un valor (renombrar el miembro del `enum`)

```text
2026-12-09T13:02:19Z
$ mkdir ../EJ-N2.9-renombre && tar -c --exclude=bin --exclude=obj . | tar -x -C ../EJ-N2.9-renombre && cd ../EJ-N2.9-renombre
[rc=0]
$ sed -i -E 's/^(\s+)Reparado = 2,/\1Bacheado = 2,/; s/EstadoDeBacheo\.Reparado\b/EstadoDeBacheo.Bacheado/g' src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs src/EJ-N2.9.Tramos.Domain/Bacheo.cs src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/CatalogoConfiguration.cs tests/EJ-N2.9.Tramos.Domain.Tests/BacheoTests.cs
[rc=0]
$ diff -r ../EJ-N2.9-Catalogo-Y-Semilla/src src; diff ../EJ-N2.9-Catalogo-Y-Semilla/tests/EJ-N2.9.Tramos.Domain.Tests/BacheoTests.cs tests/EJ-N2.9.Tramos.Domain.Tests/BacheoTests.cs
diff -r ../EJ-N2.9-Catalogo-Y-Semilla/src/EJ-N2.9.Tramos.Domain/Bacheo.cs src/EJ-N2.9.Tramos.Domain/Bacheo.cs
59c59
<         if (Estado == EstadoDeBacheo.Reparado)
---
>         if (Estado == EstadoDeBacheo.Bacheado)
61c61
<         Estado = EstadoDeBacheo.Reparado;
---
>         Estado = EstadoDeBacheo.Bacheado;
diff -r ../EJ-N2.9-Catalogo-Y-Semilla/src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs src/EJ-N2.9.Tramos.Domain/EstadoDeBacheo.cs
11c11
<     Reparado = 2,
---
>     Bacheado = 2,
diff -r ../EJ-N2.9-Catalogo-Y-Semilla/src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/CatalogoConfiguration.cs src/EJ-N2.9.Tramos.Infrastructure/Persistence/Catalogos/CatalogoConfiguration.cs
57c57
<                 EstadoDeBacheo.Reparado => "Registrado como reparado",
---
>                 EstadoDeBacheo.Bacheado => "Registrado como reparado",
66c66
<         Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Reparado));
---
>         Assert.That(bacheo.Estado, Is.EqualTo(EstadoDeBacheo.Bacheado));
[rc=1]
$ dotnet build EJ-N2.9-Catalogo-Y-Semilla.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:17.56
[rc=0]
$ dotnet ef migrations add CambioDeNombre --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI --output-dir Persistence/Migrations 2>&1 | tail -n 3
Build succeeded.
An operation was scaffolded that may result in the loss of data. Please review the migration for accuracy.
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ sed -n "/protected override void Up/,/^        }/p" src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/*_CambioDeNombre.cs
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EstadosDeBacheo",
                keyColumn: "Codigo",
                keyValue: 2,
                column: "Nombre",
                value: "Bacheado");
        }
[rc=0]
$ sed -n "/protected override void Down/,/^        }/p" src/EJ-N2.9.Tramos.Infrastructure/Persistence/Migrations/*_CambioDeNombre.cs
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EstadosDeBacheo",
                keyColumn: "Codigo",
                keyValue: 2,
                column: "Nombre",
                value: "Reparado");
        }
[rc=0]
$ cd /repo/Ejemplos/01-Clean/EJ-N2.9-Catalogo-Y-Semilla && rm -rf ../EJ-N2.9-renombre
[rc=0]
```
