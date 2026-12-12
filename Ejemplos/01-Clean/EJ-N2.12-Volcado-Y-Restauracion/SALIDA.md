# EJ-N2.12 · Salida

La base del caso (zonas, rutas y tramos, con el esquema de la migración `Inicial` de EJ-N2.7, cuatro cuentas y sus permisos) se vuelca con `pg_dump`, se borra, y se restaura en contenedores limpios: primero sin las cuentas (falla provocada) y después con las cuentas creadas antes.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:50 a 07:02 (hora de Argentina). El esquema se generó a las 06:50:39 (09:50:39 UTC); el volcado, a las 09:59:06 UTC, según su índice (paso 1.8).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403), con la herramienta `dotnet-ef` 10.0.12 del manifiesto `.config/dotnet-tools.json` de la raíz. La base, `postgis/postgis:18-3.7`: el volcado dice «Dumped from database version: 18.7 (Debian 18.7-1.pgdg13+5)» y «Dumped by pg_dump version: 18.7» (paso 1.8). Digest de la base: `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído en el mismo equipo con `docker image inspect --format "{{index .RepoDigests 0}}" postgis/postgis:18-3.7`; la etiqueta apuntaba a esa imagen desde antes de la corrida (su última asignación es anterior).
- **Paquetes:** los de EJ-N2.7, de `Directory.Packages.props`; esta carpeta no suma ninguno.
- **Las órdenes,** desde la raíz del repo, son las del `README.md`: el SDK genera `generado/esquema.sql`; después, cada guion corre en su propio contenedor de PostGIS, sin red (`--network none`) y con la carpeta del ejemplo montada en sólo lectura. La base de ayer guarda sus datos en el volumen `guias-ej-n2-12-origen`, y el respaldo, en `guias-ej-n2-12-respaldo`; los dos contenedores de la restauración guardan sus datos en memoria (`--tmpfs`). Los dos volúmenes se borraron con `docker volume rm` (abajo).
- **Las cuentas y sus claves** son las de `sql/cuentas.sql`, ILUSTRATIVAS. Dentro de cada contenedor, la administración entra como `postgres` por el socket; cada cuenta del caso entra por TCP con su clave, como entraría la aplicación.
- **Las pruebas de cada cuenta** (`probar-permisos.sh`) no cambian datos: cada `UPDATE` permitido vuelve a escribir el mismo valor.
- **La falla provocada** es el guion 2: el mismo volcado de texto, en un contenedor limpio al que no se le crearon las cuentas. Cambia una sola cosa respecto del guion 3: las cuentas.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 0 | `dotnet ef migrations script --idempotent` sobre EJ-N2.7 | 0 | el script de `Inicial`, idempotente; el archivo empieza con la marca BOM (`ef bb bf`, paso 1.2) |
| 1.1–1.3 | cuentas, base de la dueña, esquema, permisos y datos | 0 | `psql -f` aplica el script con la marca BOM sin error; 4 `GRANT`; 2 zonas, 3 rutas y 2 tramos (los tramos, con la cuenta de la aplicación) |
| 1.4 | `\dt` y `\dp` de la base de ayer | 0 | las 4 tablas, de `tramos_duenio`; consulta `r`, aplicación `arw` en `Tramos`, técnico `ar` más `w` por columna en `Codigo` y `RutaCodigo`. Se guarda en `/respaldo/permisos-origen.txt` |
| 1.5 | lo que cada cuenta puede | 0 / 3 | consulta lee y no modifica; la aplicación modifica, y no borra (*permission denied*) ni cambia la estructura (*must be owner*); el técnico cambia la ruta y no la superficie |
| 1.6 | `pg_dump` en texto y en formato personalizado | 0 | `tramos.sql`, 6.416 bytes; `tramos.dump`, 8.614 bytes |
| 1.7 | qué trae el volcado de texto | 0 / 1 | `CREATE TABLE`, `OWNER TO tramos_duenio`, `COPY` de las 4 tablas (también `__EFMigrationsHistory`) y 14 `GRANT`, 2 de ellos por columna; **ningún** `CREATE ROLE` (`grep -c` da 0) |
| 1.8 | `pg_restore --list` | 0 | el índice del volcado sin restaurarlo («TOC Entries: 28») (tablas, ACL, datos, restricciones, índices y claves foráneas) |
| 1.9 | `pg_dumpall --roles-only --no-role-passwords` | 0 | las cuentas, que van aparte: `CREATE ROLE` y `ALTER ROLE` de las 4 y de `postgres`, sin claves |
| — | `docker volume rm guias-ej-n2-12-origen` | 0 | la base de ayer ya no existe; el respaldo sigue en su volumen |
| 2.1 | **falla:** el contenedor limpio | 0 | sólo existe `postgres` |
| 2.2 | **falla:** `psql -v ON_ERROR_STOP=1 -f tramos.sql` | **3** | se detiene en la línea 37: `role "tramos_duenio" does not exist`; queda una tabla, `Rutas`, de `postgres` |
| 2.3 | **falla:** el mismo volcado sin `ON_ERROR_STOP` | **0** | 18 errores `role … does not exist` (4 `OWNER TO` y 14 `GRANT`), y la orden termina con 0 |
| 2.4 | **falla:** lo que quedó | 1 / 0 / 2 | `diff` con la base de ayer: las 4 tablas de `postgres` y sin ningún permiso; los datos, completos (2, 3, 2 y 1 fila); `tramos_app` no puede entrar: `role "tramos_app" does not exist` |
| 3.1–3.2 | las cuentas primero; la base vacía desde `template0` (`createdb -T template0`); el volcado de texto con `psql`, restaurado por la dueña | 0 | sin errores |
| 3.3 | `diff` de `\dt` y `\dp` con la base de ayer | 0 | **dueños y permisos: iguales**; las mismas filas y la migración `20261209052518_Inicial` en el historial |
| 3.4 | lo que cada cuenta puede, en la base restaurada | 0 / 3 | lo mismo que en el paso 1.5, orden por orden |
| 3.5 | el volcado personalizado con `pg_restore --exit-on-error`, en una base nueva, también desde `template0` | 0 | **dueños y permisos: iguales**; las mismas filas |
| — | `docker volume rm guias-ej-n2-12-respaldo` | 0 | no queda ningún volumen del ejemplo |

## Lo que sirve a quien escribe

- **El volcado trae la base, no el servidor** (T-N2.6.1): estructura, datos, dueños, permisos (también por columna) y las filas de `__EFMigrationsHistory`, que la migración sola no trae con los datos. No trae las cuentas: `pg_dumpall --roles-only` las vuelca aparte, y con `--no-role-passwords`, sin claves. Aquí las cuentas viven en un script versionado, `sql/cuentas.sql`, que se corre en los dos lados.
- **La falla no avisa si no se le pide** (T-N2.6.2): sin `ON_ERROR_STOP`, `psql` muestra 18 errores y termina con 0; los datos llegan completos y las tablas quedan de `postgres`, sin un solo permiso. Una restauración que «terminó bien» puede dejar la base sin permisos: se mira con `\dp`, o se compara como aquí. Con `ON_ERROR_STOP=1`, se detiene en el primer error (rc 3) y deja la base a medias.
- **Lo que tiene que existir antes de cargar el volcado:** las cuentas que son dueñas de objetos o reciben permisos, y la base vacía. Con eso, el resultado es el mismo con los dos formatos: texto con `psql` y personalizado con `pg_restore` (paso 3.5).
- **¿Qué cuenta restaura?** El volcado de texto lo restauró la dueña de la base (`tramos_duenio`), sin superusuario, y los dueños y los permisos quedaron iguales (paso 3.3). El personalizado lo restauró `postgres`, con el mismo resultado. No se probó restaurar con una cuenta que no sea la dueña.
- **¿Cómo sé que el respaldo sirve sin restaurarlo?** `pg_restore --list` lee el índice del volcado personalizado (paso 1.8): prueba que el archivo se lee y qué trae, no que se pueda restaurar. La prueba es restaurarlo en un contenedor limpio y comparar, como en el guion 3.
- **La marca BOM:** `dotnet ef migrations script` escribe el archivo con la marca BOM, y `psql -f` lo aplicó sin error (paso 1.2).
- **El esquema sale de la cadena sin copiarla:** el script de `Inicial` se genera desde la carpeta de EJ-N2.7, que no cambia.
- **Lo que esta corrida no muestra:** la geometría (el esquema de EJ-N2.7 no tiene columnas de PostGIS; es de EJ-N2.10); el respaldo programado y su retención; restaurar sobre una base que ya tiene datos; una versión de PostgreSQL distinta en el destino.
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen); `A newer version of tool 'dotnet-ef' is available` (el manifiesto fija 10.0.12); el `set_config` que imprime `psql` al empezar el volcado de texto, que es su primera orden (`search_path` vacío). Las líneas `\restrict` y `\unrestrict` de `pg_dumpall` llevan una clave al azar que cambia en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); dentro de cada contenedor, los `###` separan los pasos del guion.

### 0. El esquema, con el SDK

```text
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj (in 77 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 4.94 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/EJ-N2.7.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/EJ-N2.7.Tramos.Application.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj (in 5.56 sec).
  EJ-N2.7.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.7.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.7.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.7.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:11.66
[rc=0]
$ dotnet ef migrations script --idempotent --project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure --startup-project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI --no-build -o generado/esquema.sql
[rc=0]
$ cat generado/esquema.sql
﻿CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE TABLE "Zonas" (
        "Id" integer NOT NULL,
        "Nombre" character varying(60) NOT NULL,
        CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE TABLE "Rutas" (
        "Codigo" character varying(6) NOT NULL,
        "Nombre" character varying(100) NOT NULL,
        "ZonaId" integer NOT NULL,
        CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
        CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209052518_Inicial') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209052518_Inicial', '10.0.12');
    END IF;
END $EF$;
COMMIT;

[rc=0]
```

### 1. La base de ayer y su volcado: `bash 1-origen.sh`

```text
### 1. Las cuentas, y la base vacía con su dueña
$ psql -X -v ON_ERROR_STOP=1 -f sql/cuentas.sql
CREATE ROLE
CREATE ROLE
CREATE ROLE
CREATE ROLE
[rc=0]
$ createdb --owner=tramos_duenio tramos
[rc=0]

### 2. El esquema: el script de las migraciones de EJ-N2.7, aplicado por la dueña
$ head -c 3 generado/esquema.sql | od -An -tx1
 ef bb bf
[rc=0]
$ PGPASSWORD=guias-duenio psql -X -q -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f generado/esquema.sql
[rc=0]

### 3. Los permisos de cada cuenta y los datos del caso
$ PGPASSWORD=guias-duenio psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f sql/permisos.sql
GRANT
GRANT
GRANT
GRANT
[rc=0]
$ PGPASSWORD=guias-duenio psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f sql/datos.sql
INSERT 0 2
INSERT 0 3
[rc=0]
$ PGPASSWORD=guias-app psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_app -d tramos -f sql/tramos.sql
INSERT 0 2
[rc=0]

### 4. La base de ayer: dueños y permisos (se guardan para compararlos después) y filas
$ psql -X -d tramos -c "\dt" -c "\dp" > /respaldo/permisos-origen.txt; cat /respaldo/permisos-origen.txt
                     List of tables
 Schema |         Name          | Type  |     Owner     
--------+-----------------------+-------+---------------
 public | Rutas                 | table | tramos_duenio
 public | Tramos                | table | tramos_duenio
 public | Zonas                 | table | tramos_duenio
 public | __EFMigrationsHistory | table | tramos_duenio
(4 rows)

                                                      Access privileges
 Schema |         Name          | Type  |          Access privileges           |        Column privileges         | Policies 
--------+-----------------------+-------+--------------------------------------+----------------------------------+----------
 public | Rutas                 | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
        |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
        |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
        |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
 public | Tramos                | table | tramos_duenio=arwdDxtm/tramos_duenio+| Codigo:                         +| 
        |                       |       | tramos_app=arw/tramos_duenio        +|   tramos_tecnico=w/tramos_duenio+| 
        |                       |       | tramos_tecnico=ar/tramos_duenio     +| RutaCodigo:                     +| 
        |                       |       | tramos_consulta=r/tramos_duenio      |   tramos_tecnico=w/tramos_duenio | 
 public | Zonas                 | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
        |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
        |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
        |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
 public | __EFMigrationsHistory | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
        |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
        |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
        |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
(4 rows)

[rc=0]
$ psql -d tramos <<SQL
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL
 zonas | rutas | tramos | migraciones 
-------+-------+--------+-------------
     2 |     3 |      2 |           1
(1 row)

[rc=0]

### 5. Lo que cada cuenta puede y no puede, en la base de ayer
$ PGPASSWORD=guias-consulta psql -h 127.0.0.1 -U tramos_consulta -d tramos <<SQL
SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo";
SQL
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+------------+--------------------+---------------------+------------
 RN99990020 |          1 |              0.000 |              12.500 | RN9999
 RN99990030 |          2 |             12.500 |              20.000 | RN9999
(2 rows)

[rc=0]
$ PGPASSWORD=guias-consulta psql -h 127.0.0.1 -U tramos_consulta -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
UPDATE 1
[rc=0]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
ALTER TABLE "Tramos" ADD COLUMN "Nota" text;
SQL
ERROR:  must be owner of table Tramos
[rc=3]
$ PGPASSWORD=guias-tecnico psql -h 127.0.0.1 -U tramos_tecnico -d tramos <<SQL
UPDATE "Tramos" SET "RutaCodigo" = "RutaCodigo" WHERE "Codigo" = 'RN99990030';
SQL
UPDATE 1
[rc=0]
$ PGPASSWORD=guias-tecnico psql -h 127.0.0.1 -U tramos_tecnico -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]

### 6. El volcado lógico, en los dos formatos: texto (SQL) y personalizado
$ pg_dump -d tramos -f /respaldo/tramos.sql
[rc=0]
$ pg_dump -d tramos --format=custom -f /respaldo/tramos.dump
[rc=0]
$ ls -l /respaldo
total 24
-rw-r--r-- 1 root root 2590 Dec  9 09:59 permisos-origen.txt
-rw-r--r-- 1 root root 8614 Dec  9 09:59 tramos.dump
-rw-r--r-- 1 root root 6416 Dec  9 09:59 tramos.sql
[rc=0]

### 7. Qué trae el volcado de texto: tablas, dueños, permisos, datos y el historial de migraciones
$ grep -nE "^(CREATE TABLE|ALTER TABLE .* OWNER TO|GRANT|COPY)" /respaldo/tramos.sql
30:CREATE TABLE public."Rutas" (
37:ALTER TABLE public."Rutas" OWNER TO tramos_duenio;
43:CREATE TABLE public."Tramos" (
54:ALTER TABLE public."Tramos" OWNER TO tramos_duenio;
60:CREATE TABLE public."Zonas" (
66:ALTER TABLE public."Zonas" OWNER TO tramos_duenio;
72:CREATE TABLE public."__EFMigrationsHistory" (
78:ALTER TABLE public."__EFMigrationsHistory" OWNER TO tramos_duenio;
84:COPY public."Rutas" ("Codigo", "Nombre", "ZonaId") FROM stdin;
95:COPY public."Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo") FROM stdin;
105:COPY public."Zonas" ("Id", "Nombre") FROM stdin;
115:COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
200:GRANT SELECT ON TABLE public."Rutas" TO tramos_app;
201:GRANT SELECT ON TABLE public."Rutas" TO tramos_tecnico;
202:GRANT SELECT ON TABLE public."Rutas" TO tramos_consulta;
209:GRANT SELECT,INSERT,UPDATE ON TABLE public."Tramos" TO tramos_app;
210:GRANT SELECT,INSERT ON TABLE public."Tramos" TO tramos_tecnico;
211:GRANT SELECT ON TABLE public."Tramos" TO tramos_consulta;
218:GRANT UPDATE("Codigo") ON TABLE public."Tramos" TO tramos_tecnico;
225:GRANT UPDATE("RutaCodigo") ON TABLE public."Tramos" TO tramos_tecnico;
232:GRANT SELECT ON TABLE public."Zonas" TO tramos_app;
233:GRANT SELECT ON TABLE public."Zonas" TO tramos_tecnico;
234:GRANT SELECT ON TABLE public."Zonas" TO tramos_consulta;
241:GRANT SELECT ON TABLE public."__EFMigrationsHistory" TO tramos_app;
242:GRANT SELECT ON TABLE public."__EFMigrationsHistory" TO tramos_tecnico;
243:GRANT SELECT ON TABLE public."__EFMigrationsHistory" TO tramos_consulta;
[rc=0]
$ grep -c "CREATE ROLE" /respaldo/tramos.sql
0
[rc=1]

### 8. Leer el volcado personalizado sin restaurarlo: su índice
$ pg_restore --list /respaldo/tramos.dump
;
; Archive created at 2026-12-09 09:59:06 UTC
;     dbname: tramos
;     TOC Entries: 28
;     Compression: gzip
;     Dump Version: 1.16-0
;     Format: CUSTOM
;     Integer: 4 bytes
;     Offset: 8 bytes
;     Dumped from database version: 18.7 (Debian 18.7-1.pgdg13+5)
;     Dumped by pg_dump version: 18.7 (Debian 18.7-1.pgdg13+5)
;
;
; Selected TOC Entries:
;
221; 1259 19028 TABLE public Rutas tramos_duenio
3472; 0 0 ACL public TABLE "Rutas" tramos_duenio
222; 1259 19041 TABLE public Tramos tramos_duenio
3473; 0 0 ACL public TABLE "Tramos" tramos_duenio
3474; 0 0 ACL public COLUMN "Tramos"."Codigo" tramos_duenio
3475; 0 0 ACL public COLUMN "Tramos"."RutaCodigo" tramos_duenio
220; 1259 19021 TABLE public Zonas tramos_duenio
3476; 0 0 ACL public TABLE "Zonas" tramos_duenio
219; 1259 19014 TABLE public __EFMigrationsHistory tramos_duenio
3477; 0 0 ACL public TABLE "__EFMigrationsHistory" tramos_duenio
3464; 0 19028 TABLE DATA public Rutas tramos_duenio
3465; 0 19041 TABLE DATA public Tramos tramos_duenio
3463; 0 19021 TABLE DATA public Zonas tramos_duenio
3462; 0 19014 TABLE DATA public __EFMigrationsHistory tramos_duenio
3308; 2606 19035 CONSTRAINT public Rutas PK_Rutas tramos_duenio
3312; 2606 19050 CONSTRAINT public Tramos PK_Tramos tramos_duenio
3305; 2606 19027 CONSTRAINT public Zonas PK_Zonas tramos_duenio
3302; 2606 19020 CONSTRAINT public __EFMigrationsHistory PK___EFMigrationsHistory tramos_duenio
3306; 1259 19056 INDEX public IX_Rutas_ZonaId tramos_duenio
3309; 1259 19057 INDEX public IX_Tramos_Codigo tramos_duenio
3310; 1259 19058 INDEX public IX_Tramos_RutaCodigo tramos_duenio
3303; 1259 19059 INDEX public IX_Zonas_Nombre tramos_duenio
3313; 2606 19036 FK CONSTRAINT public Rutas FK_Rutas_Zonas_ZonaId tramos_duenio
3314; 2606 19051 FK CONSTRAINT public Tramos FK_Tramos_Rutas_RutaCodigo tramos_duenio
[rc=0]

### 9. Las cuentas no van en el volcado de la base: se vuelcan aparte, con pg_dumpall
$ pg_dumpall --roles-only --no-role-passwords
--
-- PostgreSQL database cluster dump
--

\restrict aFPxq6ol5RfhuyVIKCyxcnEWXhxWQaBgULae7Ta3ChwAhf7ao7mzW6el40ngrhn

SET default_transaction_read_only = off;

SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;

--
-- Roles
--

CREATE ROLE postgres;
ALTER ROLE postgres WITH SUPERUSER INHERIT CREATEROLE CREATEDB LOGIN REPLICATION BYPASSRLS;
CREATE ROLE tramos_app;
ALTER ROLE tramos_app WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
CREATE ROLE tramos_consulta;
ALTER ROLE tramos_consulta WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
CREATE ROLE tramos_duenio;
ALTER ROLE tramos_duenio WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
CREATE ROLE tramos_tecnico;
ALTER ROLE tramos_tecnico WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;

--
-- User Configurations
--






\unrestrict aFPxq6ol5RfhuyVIKCyxcnEWXhxWQaBgULae7Ta3ChwAhf7ao7mzW6el40ngrhn

--
-- PostgreSQL database cluster dump complete
--

[rc=0]
```

### La base se rompe: se borra su volumen

```text
$ docker volume rm guias-ej-n2-12-origen
guias-ej-n2-12-origen
[rc=0]
```

### 2. Falla provocada: `bash 2-restaurar-sin-cuentas.sh`, en un contenedor limpio

```text
### 1. El contenedor limpio: sólo la cuenta de la imagen
$ psql -X -c "\du"
                             List of roles
 Role name |                         Attributes                         
-----------+------------------------------------------------------------
 postgres  | Superuser, Create role, Create DB, Replication, Bypass RLS

[rc=0]

### 2. Restaurar con ON_ERROR_STOP: se detiene en el primer error
$ createdb tramos
[rc=0]
$ psql -X -q -v ON_ERROR_STOP=1 -d tramos -f /respaldo/tramos.sql
 set_config 
------------
 
(1 row)

psql:/respaldo/tramos.sql:37: ERROR:  role "tramos_duenio" does not exist
[rc=3]
$ psql -X -d tramos -c "\dt"
          List of tables
 Schema | Name  | Type  |  Owner   
--------+-------+-------+----------
 public | Rutas | table | postgres
(1 row)

[rc=0]

### 3. Restaurar sin ON_ERROR_STOP, en una base nueva: sigue, y termina con 0
$ dropdb tramos && createdb tramos
[rc=0]
$ psql -X -q -d tramos -f /respaldo/tramos.sql
 set_config 
------------
 
(1 row)

psql:/respaldo/tramos.sql:37: ERROR:  role "tramos_duenio" does not exist
psql:/respaldo/tramos.sql:54: ERROR:  role "tramos_duenio" does not exist
psql:/respaldo/tramos.sql:66: ERROR:  role "tramos_duenio" does not exist
psql:/respaldo/tramos.sql:78: ERROR:  role "tramos_duenio" does not exist
psql:/respaldo/tramos.sql:200: ERROR:  role "tramos_app" does not exist
psql:/respaldo/tramos.sql:201: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:202: ERROR:  role "tramos_consulta" does not exist
psql:/respaldo/tramos.sql:209: ERROR:  role "tramos_app" does not exist
psql:/respaldo/tramos.sql:210: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:211: ERROR:  role "tramos_consulta" does not exist
psql:/respaldo/tramos.sql:218: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:225: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:232: ERROR:  role "tramos_app" does not exist
psql:/respaldo/tramos.sql:233: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:234: ERROR:  role "tramos_consulta" does not exist
psql:/respaldo/tramos.sql:241: ERROR:  role "tramos_app" does not exist
psql:/respaldo/tramos.sql:242: ERROR:  role "tramos_tecnico" does not exist
psql:/respaldo/tramos.sql:243: ERROR:  role "tramos_consulta" does not exist
[rc=0]

### 4. Lo que quedó: los datos están; los dueños y los permisos, no
$ psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt
1,7c1,7
<                      List of tables
<  Schema |         Name          | Type  |     Owner     
< --------+-----------------------+-------+---------------
<  public | Rutas                 | table | tramos_duenio
<  public | Tramos                | table | tramos_duenio
<  public | Zonas                 | table | tramos_duenio
<  public | __EFMigrationsHistory | table | tramos_duenio
---
>                   List of tables
>  Schema |         Name          | Type  |  Owner   
> --------+-----------------------+-------+----------
>  public | Rutas                 | table | postgres
>  public | Tramos                | table | postgres
>  public | Zonas                 | table | postgres
>  public | __EFMigrationsHistory | table | postgres
10,28c10,16
<                                                       Access privileges
<  Schema |         Name          | Type  |          Access privileges           |        Column privileges         | Policies 
< --------+-----------------------+-------+--------------------------------------+----------------------------------+----------
<  public | Rutas                 | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
<         |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
<         |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
<         |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
<  public | Tramos                | table | tramos_duenio=arwdDxtm/tramos_duenio+| Codigo:                         +| 
<         |                       |       | tramos_app=arw/tramos_duenio        +|   tramos_tecnico=w/tramos_duenio+| 
<         |                       |       | tramos_tecnico=ar/tramos_duenio     +| RutaCodigo:                     +| 
<         |                       |       | tramos_consulta=r/tramos_duenio      |   tramos_tecnico=w/tramos_duenio | 
<  public | Zonas                 | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
<         |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
<         |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
<         |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
<  public | __EFMigrationsHistory | table | tramos_duenio=arwdDxtm/tramos_duenio+|                                  | 
<         |                       |       | tramos_app=r/tramos_duenio          +|                                  | 
<         |                       |       | tramos_tecnico=r/tramos_duenio      +|                                  | 
<         |                       |       | tramos_consulta=r/tramos_duenio      |                                  | 
---
>                                      Access privileges
>  Schema |         Name          | Type  | Access privileges | Column privileges | Policies 
> --------+-----------------------+-------+-------------------+-------------------+----------
>  public | Rutas                 | table |                   |                   | 
>  public | Tramos                | table |                   |                   | 
>  public | Zonas                 | table |                   |                   | 
>  public | __EFMigrationsHistory | table |                   |                   | 
[rc=1]
$ psql -d tramos <<SQL
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL
 zonas | rutas | tramos | migraciones 
-------+-------+--------+-------------
     2 |     3 |      2 |           1
(1 row)

[rc=0]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
SELECT count(*) FROM "Tramos";
SQL
psql: error: connection to server at "127.0.0.1", port 5432 failed: FATAL:  role "tramos_app" does not exist
[rc=2]
```

### 3. Con las cuentas creadas antes: `bash 3-restaurar-con-cuentas.sh`, en otro contenedor limpio

El guion crea las bases desde `template0` (`createdb -T template0`), como pide la documentación. Corrió el 2026-12-09, de 10:10 a 10:22 (hora de Argentina), sobre un respaldo nuevo: los pasos 0 y 1 se repitieron con las mismas órdenes, y la salida del guion 1 dio igual a la de arriba, línea por línea, salvo las horas y la clave de `\restrict` (comparada con `diff`). La versión anterior del guion, con `createdb` sin `-T`, dio el mismo resultado en todos los pasos.

```text
### 1. Primero las cuentas, con el mismo script que en la base de ayer
$ psql -X -v ON_ERROR_STOP=1 -f sql/cuentas.sql
CREATE ROLE
CREATE ROLE
CREATE ROLE
CREATE ROLE
[rc=0]

### 2. La base vacía, de la misma dueña, y el volcado de texto con psql, restaurado por la dueña
$ createdb -T template0 --owner=tramos_duenio tramos
[rc=0]
$ PGPASSWORD=guias-duenio psql -X -q -v ON_ERROR_STOP=1 -h 127.0.0.1 -U tramos_duenio -d tramos -f /respaldo/tramos.sql
 set_config 
------------
 
(1 row)

[rc=0]

### 3. Dueños y permisos: los de la base de ayer
$ psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"
dueños y permisos: iguales
[rc=0]
$ psql -d tramos <<SQL
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory";
SQL
 zonas | rutas | tramos | migraciones 
-------+-------+--------+-------------
     2 |     3 |      2 |           1
(1 row)

      MigrationId       | ProductVersion 
------------------------+----------------
 20261209052518_Inicial | 10.0.12
(1 row)

[rc=0]

### 4. Lo que cada cuenta puede y no puede, en la base restaurada
$ PGPASSWORD=guias-consulta psql -h 127.0.0.1 -U tramos_consulta -d tramos <<SQL
SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo";
SQL
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+------------+--------------------+---------------------+------------
 RN99990020 |          1 |              0.000 |              12.500 | RN9999
 RN99990030 |          2 |             12.500 |              20.000 | RN9999
(2 rows)

[rc=0]
$ PGPASSWORD=guias-consulta psql -h 127.0.0.1 -U tramos_consulta -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
UPDATE 1
[rc=0]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]
$ PGPASSWORD=guias-app psql -h 127.0.0.1 -U tramos_app -d tramos <<SQL
ALTER TABLE "Tramos" ADD COLUMN "Nota" text;
SQL
ERROR:  must be owner of table Tramos
[rc=3]
$ PGPASSWORD=guias-tecnico psql -h 127.0.0.1 -U tramos_tecnico -d tramos <<SQL
UPDATE "Tramos" SET "RutaCodigo" = "RutaCodigo" WHERE "Codigo" = 'RN99990030';
SQL
UPDATE 1
[rc=0]
$ PGPASSWORD=guias-tecnico psql -h 127.0.0.1 -U tramos_tecnico -d tramos <<SQL
UPDATE "Tramos" SET "Superficie" = "Superficie" WHERE "Codigo" = 'RN99990030';
SQL
ERROR:  permission denied for table Tramos
[rc=3]

### 5. El volcado personalizado, con pg_restore, en una base nueva
$ dropdb tramos && createdb -T template0 --owner=tramos_duenio tramos
[rc=0]
$ pg_restore --exit-on-error -d tramos /respaldo/tramos.dump
[rc=0]
$ psql -X -d tramos -c "\dt" -c "\dp" > /tmp/permisos-destino.txt; diff /respaldo/permisos-origen.txt /tmp/permisos-destino.txt && echo "dueños y permisos: iguales"
dueños y permisos: iguales
[rc=0]
$ psql -d tramos <<SQL
SELECT (SELECT count(*) FROM "Zonas") AS zonas, (SELECT count(*) FROM "Rutas") AS rutas,
       (SELECT count(*) FROM "Tramos") AS tramos, (SELECT count(*) FROM "__EFMigrationsHistory") AS migraciones;
SQL
 zonas | rutas | tramos | migraciones 
-------+-------+--------+-------------
     2 |     3 |      2 |           1
(1 row)

[rc=0]
```

### Al terminar

```text
$ docker volume rm guias-ej-n2-12-respaldo
guias-ej-n2-12-respaldo
[rc=0]
```
