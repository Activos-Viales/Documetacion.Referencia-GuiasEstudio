# EJ-N2.15 · Salida

## Qué se corrió

- **Dos corridas.** La 1 (turno 904, 2026-12-09 de 00:36:23 a 00:37:23, sin base) compiló y generó las 13 migraciones con `dotnet ef migrations add`; se copiaron tal cual a `Migraciones/`. La 2 (turnos 912 del SDK y 911 de la base, de 00:52:55 a 00:53:43) compiló con esas migraciones, las aplicó y corrió todo lo demás. Hora de Argentina; el contenedor la muestra en UTC. El par 909/906 fue una corrida 2 anterior, repetida porque la prueba de la falla se amplió (de «armar el modelo» a los cinco pasos).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (SDK 10.0.403), con `--user` del usuario y `HOME=/tmp`; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, PostgreSQL 18 con PostGIS 3.7.0.
- **Combinaciones de P-ENM-D.1:** la de referencia, EF Core 10.0.12 con Npgsql 10.0.3 (la de la raíz), y la vigente, EF Core 10.0.16 con Npgsql 10.0.4, cambiando las cuatro versiones **sólo en la copia** del contenedor. Herramienta: `dotnet-ef` 10.0.12, local (`.config/dotnet-tools.json`).
- **Red y volúmenes:** como EJ-N2.14 (la misma corrida): la red del contenedor de la base, sin puertos publicados; datos en `tmpfs`, sin volúmenes. Una base por fila y por combinación (`anexo_filaNN_a`, `anexo_filaNN_b`).

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| C1 | `dotnet build` y `dotnet ef migrations add Inicial` × 13 | 0 | 0 avisos; 13 migraciones (`Migraciones/Fila01` a `Fila13`) |
| 4 | `dotnet build` y `dotnet list package`, referencia | 0 | 0 avisos; Design 10.0.12, Npgsql 10.0.3, NetTopologySuite 10.0.3 |
| 5 | Las 13 filas: script, `MigrateAsync`, catálogo de la base y comprobación | 0 | las 13 migran y corren; `MigrateAsync` no dio el error de cambios de modelo sin migrar |
| 6 | Falla de T-N2.7.4: TPT y TPC con objeto de valor | 0 | ver abajo |
| 7 | `dotnet ef migrations add` del contexto de la falla | 0 | **no falla**: la herramienta genera la migración |
| 8 | Combinación vigente: build, paquetes, las 13 filas y la falla | 0 | 0 avisos; mismo resultado |
| 9 | `diff` entre las dos salidas de las 13 filas (793 líneas cada una) | 1 | sólo cambian las 13 líneas de `ProductVersion` en el historial (10.0.12 → 10.0.16) |

## Lo que sirve a quien escribe

**Qué queda en la base, fila por fila** (medido en el catálogo de PostgreSQL):

| Fila | Lo medido |
| --- | --- |
| 1 Uno a muchos | `"TramoId"` en `Bacheos`, con `FK_Bacheos_Tramos_TramoId … ON DELETE CASCADE` (la convención para una relación obligatoria) e índice `IX_Bacheos_TramoId` |
| 2 Uno a uno | **Índice único** `IX_Fichas_TramoId` (deja de estar SIN VERIFICAR): la segunda ficha del mismo tramo la rechaza la base, 23505 |
| 3 Muchos a muchos | Tabla de unión `CampaniaTramo` (`CampaniasId`, `TramosId`, clave de las dos), sin clase: en el modelo es una entidad de tipo `Dictionary<string, object>` |
| 4 Objeto de valor | Columnas **`Progresiva_InicioKm` y `Progresiva_FinKm`**, `numeric(9,3)`, en `Tramos` (deja de estar SIN VERIFICAR) |
| 5 TPH | Una tabla `Elementos` con la columna `Tipo` (`character varying(20)`); las columnas de cada tipo, nulas; la progresiva como objeto de valor. La inspección de un elemento inexistente: 23503 |
| 6 TPT | `Elementos` y una tabla por tipo (`Alcantarilla`, `Bacheo`, `SenalVertical`, en singular: sin `DbSet` propio, EF usa el nombre de la clase), cada una con FK de `Id` a `Elementos`. Consulta: `LEFT JOIN` por tipo. Inspección inexistente: 23503 |
| 7 TPC | **Sin tabla** `Elementos`; cada tipo con todas las columnas. Consulta: `UNION ALL`. **Sin FK** desde `Inspecciones`: la inspección de un elemento inexistente **se guarda** |
| 8 Clave compuesta | `PK_Valores` sobre las dos columnas: el mismo código en dos catálogos se guarda; repetido en el mismo, 23505 |
| 9 Índice único | `IX_Tramos_Codigo` único: el código repetido, 23505 |
| 10 Conversión | `"Estado" character varying(20)`; la base guarda `Reparado`, y el filtro de la consulta compara con el texto |
| 11 Geometría | Extensión `postgis 3.7.0` (la crea la migración); `Linea` `geometry(LineString,4326)`, `Referencia` `geometry` (sin tipo: acepta un polígono). **Una línea con SRID 0 se guardó** en la columna de 4326; con qué SRID quedó no se leyó |
| 12 Filtro global | Sólo la columna `DadoDeBaja`. Con el filtro, 1 bacheo; con `IgnoreQueryFilters`, 2; leyendo la tabla directo (como QGIS), 2 |
| 13 Proyección | Nada en la base. La entidad entera trae `CostoInternoPorKm`; la proyección pide sólo `Codigo` y la resta de progresivas, y no sigue ninguna entidad |

**La falla de T-N2.7.4: el temario la tiene que corregir.** El temario dice que con EF Core 10.0.12 un objeto de valor no se puede usar con TPT o TPC, y la guía de EF Core 11 dice «until now these features could not be used on entities with TPT (table-per-type) or TPC (table-per-concrete-type) inheritance» (https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew, abierta el 2026-12-09). Medido con las dos combinaciones, la 10 **no lo rechaza al configurarlo**:
- el modelo se arma, `GenerateCreateScript` y `EnsureCreated` crean el esquema y `dotnet ef migrations add` genera la migración (paso 7), todo sin error ni aviso;
- **TPT:** las columnas `Progresiva_*` quedan en `Elementos` y el alta guarda las 6 filas, pero la consulta no se traduce: `InvalidOperationException: Sequence contains more than one element`;
- **TPC:** el esquema **no tiene las columnas de la progresiva** en ninguna tabla y el alta guarda 3 filas **perdiendo la progresiva sin avisar**; la consulta falla con `NullReferenceException`.

Para el texto: en la 10, con TPT o TPC la progresiva va en columnas propias (filas 6 y 7), como ya dice el temario, pero el motivo no es un error de configuración, sino una consulta que falla y, en TPC, un dato que se pierde.

**P-ENM-D.1, con base:** las dos combinaciones migran, guardan y consultan las 13 filas con el mismo resultado, y la falla es la misma. La diferencia medida es sólo el `ProductVersion` del historial de migraciones. Las migraciones generadas con 10.0.12 se aplican sin cambios con 10.0.16.

**Lo que no muestra:** la fila 11 no prueba un SRID distinto de 0 ni otro tipo de geometría en la columna tipada; la fila 1 no prueba el borrado en cascada.

## Cómo se reproduce

Corrida 2: los mismos `docker run` y el mismo guion que `../EJ-N2.14-Seguimiento-Y-Relaciones/SALIDA.md` (pasos 4 a 9). Corrida 1, sin base:

```bash
docker run --rm --user $(id -u):$(id -g) -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <salida>:/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/generar.sh
```

```bash
#!/bin/bash
# Fase 1202, eslabón 3 — corrida 1: compilar EJ-N2.14 y EJ-N2.15 y generar las migraciones del anexo (sin base).
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return $rc; }
date -Iseconds
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
paso "EJ-N2.14: build"
run dotnet build EJ-N2.14-Seguimiento-Y-Relaciones/EJ-N2.14-Seguimiento-Y-Relaciones.slnx -nologo
cd EJ-N2.15-Anexo-Mapeos
paso "EJ-N2.15: herramienta local y build"
run dotnet tool restore
run dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo || exit 1
paso "EJ-N2.15: una migración por fila"
for n in 01 02 03 04 05 06 07 08 09 10 11 12 13; do
  run dotnet ef migrations add Inicial --context Fila${n}Context --output-dir Migraciones/Fila$n \
     --project src/EJ-N2.15.Anexo.Mapeos --no-build || exit 1
done
cp -a src/EJ-N2.15.Anexo.Mapeos/Migraciones /salida/ && echo "migraciones copiadas"
date -Iseconds
```

## Salida completa

### Corrida 1 (turno 904)

```text
2026-12-09T03:36:23+00:00
copiado
$ dotnet --version
10.0.403
[rc=0]

### EJ-N2.14: build
$ dotnet build EJ-N2.14-Seguimiento-Y-Relaciones/EJ-N2.14-Seguimiento-Y-Relaciones.slnx -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj (in 102 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/EJ-N2.14.Tramos.Infrastructure.Seguimiento.csproj (in 2.84 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 2.97 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/EJ-N2.14.Tramos.Domain.Bacheos.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj (in 1.03 sec).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.14.Tramos.Domain.Bacheos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/bin/Debug/net10.0/Tramos.Domain.Bacheos.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.14.Tramos.Infrastructure.Seguimiento -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/bin/Debug/net10.0/Tramos.Infrastructure.Seguimiento.dll
  EJ-N2.14.Seguimiento.Demo -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/bin/Debug/net10.0/Seguimiento.Demo.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.45
[rc=0]

### EJ-N2.15: herramienta local y build
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 6.34 sec).
  EJ-N2.15.Anexo.Mapeos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.10
[rc=0]

### EJ-N2.15: una migración por fila
$ dotnet ef migrations add Inicial --context Fila01Context --output-dir Migraciones/Fila01 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila02Context --output-dir Migraciones/Fila02 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila03Context --output-dir Migraciones/Fila03 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila04Context --output-dir Migraciones/Fila04 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila05Context --output-dir Migraciones/Fila05 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila06Context --output-dir Migraciones/Fila06 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila07Context --output-dir Migraciones/Fila07 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila08Context --output-dir Migraciones/Fila08 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila09Context --output-dir Migraciones/Fila09 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila10Context --output-dir Migraciones/Fila10 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila11Context --output-dir Migraciones/Fila11 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila12Context --output-dir Migraciones/Fila12 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ dotnet ef migrations add Inicial --context Fila13Context --output-dir Migraciones/Fila13 --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
migraciones copiadas
2026-12-09T03:37:23+00:00
```

### Corrida 2 (turnos 912 y 911), pasos 4 a 9

El arranque del contenedor (copia y espera de la base) está al principio de la salida de EJ-N2.14.

```text
### 4. EJ-N2.15, combinación de referencia (EF Core 10.0.12 con Npgsql 10.0.3): build y paquetes
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 5.12 sec).
  EJ-N2.15.Anexo.Mapeos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.83
[rc=0]
$ dotnet list src/EJ-N2.15.Anexo.Mapeos package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.15.Anexo.Mapeos' has the following package references
   [net10.0]: 
   Top-level Package                                             Requested   Resolved
   > Microsoft.EntityFrameworkCore.Design                        10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL                       10.0.3      10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite      10.0.3      10.0.3  

[rc=0]

### 5. EJ-N2.15, combinación de referencia: las 13 filas
[rc=0]
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

### Fila 1 · Uno a muchos · Tramo y sus bacheos · base anexo_fila01_a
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

### Fila 2 · Uno a uno · Tramo y su ficha de superficie · base anexo_fila02_a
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

### Fila 3 · Muchos a muchos · Tramos y campañas · base anexo_fila03_a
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

### Fila 4 · Objeto de valor · Progresiva de inicio y fin · base anexo_fila04_a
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

### Fila 5 · Herencia TPH · Elementos en una tabla · base anexo_fila05_a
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

### Fila 6 · Herencia TPT · Una tabla por tipo · base anexo_fila06_a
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

### Fila 7 · Herencia TPC · Una tabla por tipo concreto · base anexo_fila07_a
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

### Fila 8 · Clave compuesta · Valor de catálogo por catálogo y código · base anexo_fila08_a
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

### Fila 9 · Índice único · Código del tramo · base anexo_fila09_a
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

### Fila 10 · Conversión · Estado del bacheo como texto · base anexo_fila10_a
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

### Fila 11 · Geometría · Línea del tramo · base anexo_fila11_a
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

### Fila 12 · Filtro global · Baja lógica · base anexo_fila12_a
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

### Fila 13 · Proyección a DTO · Tramo que devuelve la API · base anexo_fila13_a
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

### 6. EJ-N2.15: falla provocada de T-N2.7.4 (TPT y TPC con objeto de valor), paso por paso
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- falla-tpt
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3

### Falla: TPT con un objeto de valor (ComplexProperty) · base anexo_fallatptconobjetodevalor_a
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

### Falla: TPC con un objeto de valor (ComplexProperty) · base anexo_fallatpcconobjetodevalor_a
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

### 7. EJ-N2.15: la misma falla, con la herramienta (lo que ve quien pide la migración)
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet ef migrations add Falla --context FallaTptConObjetoDeValorContext --output-dir Migraciones/Falla --project src/EJ-N2.15.Anexo.Mapeos --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]

### 8. EJ-N2.15, combinación vigente (EF Core 10.0.16 con Npgsql 10.0.4), sólo en la copia
$ grep -n EntityFrameworkCore Directory.Packages.props
19:    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
20:    <PackageVersion Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16" />
21:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4" />
22:    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4" />
72:         arrastra EF Core 10.0.11 de forma transitiva si no referencia Microsoft.EntityFrameworkCore directo;
79:    <PackageVersion Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.11" />
[rc=0]
$ dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 1.86 sec).
  EJ-N2.15.Anexo.Mapeos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.48
[rc=0]
$ dotnet list src/EJ-N2.15.Anexo.Mapeos package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.15.Anexo.Mapeos' has the following package references
   [net10.0]: 
   Top-level Package                                             Requested   Resolved
   > Microsoft.EntityFrameworkCore.Design                        10.0.16     10.0.16 
   > Npgsql.EntityFrameworkCore.PostgreSQL                       10.0.4      10.0.4  
   > Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite      10.0.4      10.0.4  

[rc=0]
[rc=0]

### 8.b La prueba de TPT y TPC con objeto de valor, con la combinación vigente
$ dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- falla-tpt
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4

### Falla: TPT con un objeto de valor (ComplexProperty) · base anexo_fallatptconobjetodevalor_b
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

### Falla: TPC con un objeto de valor (ComplexProperty) · base anexo_fallatpcconobjetodevalor_b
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

### 9. Diferencias entre las dos combinaciones (sin la línea de versiones ni el sufijo de la base)
EF Core 10.0.12 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3
EF Core 10.0.16 · Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4
líneas: 793 y 793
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
[diff rc=1]
2026-12-09T03:53:43+00:00
```
