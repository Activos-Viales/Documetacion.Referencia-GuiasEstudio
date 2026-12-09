# EJ-N2.14 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 00:52:55 a 00:53:43 (hora de Argentina; el contenedor la muestra en UTC). La misma corrida compiló y corrió EJ-N2.15 (su `SALIDA.md`).
- **Turnos:** 912 (SDK; perfil `prioritario`, 2 CPU, 4 GB; cerrado «terminado») y 911 (la base). Antes, el 904 (sólo compilación) y el par 909/906, una corrida igual para este ejemplo que se repitió porque cambió el código de EJ-N2.15.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (SDK 10.0.403), con `--user` del usuario y `HOME=/tmp`; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (salida de `--pull always`), PostgreSQL 18 con PostGIS 3.7.0.
- **Paquetes:** `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 y `Microsoft.EntityFrameworkCore` 10.0.12, de la raíz.
- **Red:** el contenedor del SDK usó la red del de PostGIS (`--network container:guias-pg-1202`): `localhost:5432` para la base y salida a internet sólo para el restore de NuGet. La base no publicó ningún puerto.
- **Volúmenes:** ninguno. Los datos de PostgreSQL fueron a un `tmpfs`, que se borra con el contenedor (`--rm`). La base se apagó sola al terminar el guion (archivo de señal).
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg`.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución (EJ-N1.12, EJ-N2.7 y este ejemplo) | 0 | 0 avisos, 0 errores |
| 2 | `dotnet list … reference` y `package --include-transitive` | 0 | `Infrastructure.Seguimiento` → `Infrastructure` de EJ-N2.7 y `Domain.Bacheos` → `Domain` de EJ-N1.12. Ver la nota de `Relational` abajo |
| 3 | `dotnet run` del programa | 0 | alta, edición (dos veces la misma propiedad, y el estado), baja, consulta con `Include`, proyección y las cuatro fallas |

## Lo que sirve a quien escribe

- **Los estados, medidos** (T-N2.7.2): el bacheo recién creado está `Detached`; después de `Add`, `Added`, y el tramo que lo acompaña sigue `Unchanged`; después de guardar, los dos `Unchanged`. Al cambiar el área, `Modified` con una sola propiedad modificada (`AreaM2`), y `LongView` muestra `AreaM2: 2.40 Modified Originally 1.80`. Al borrar, `Deleted`; después de guardar, el contexto ya no lo sigue y vuelve a `Detached`.
- **«¿Qué SQL sale si cambio dos veces la misma propiedad?»:** un solo `UPDATE "Bacheos" SET "AreaM2" = @p0 WHERE "Id" = @p1`, con el último valor (2.40). Sólo la columna que cambió: «EF Core tracks changes at the property level».
- **«¿Qué estado tiene el tramo si sólo cambié uno de sus bacheos?»:** `Unchanged`, y no hay SQL para el tramo.
- **La relación** (T-N2.7.3): la clave foránea vive en el bacheo (`"TramoId" uuid NOT NULL`, `FK_Bacheos_Tramos_TramoId … ON DELETE RESTRICT`), y EF crea solo el índice `IX_Bacheos_TramoId`. Desde el objeto, el bacheo llega a su tramo por la navegación `Tramo`.
- **La consulta** (T-N2.7.5): `Include` arma un `INNER JOIN` y deja **todas** las entidades seguidas (tres, `Unchanged`). La proyección arma un `LEFT JOIN` sobre una subconsulta, trae sólo las columnas del resumen y **no sigue ninguna entidad**.
- **Las cuatro fallas provocadas:**
  - 5.a (T-N2.7.2) Se crea el bacheo y se olvida el `Add`: `SaveChangesAsync` devuelve 0, sin error; el bacheo sigue `Detached` y en la base quedan los dos de antes. Que el bacheo apunte a un tramo seguido no alcanza: el tramo no tiene lista de bacheos, y EF no lo descubre.
  - 5.b (T-N2.7.3) Se borra un tramo con bacheos: lo rechaza **la base**, no EF (el contexto sólo seguía al tramo). `DbUpdateException` con una `PostgresException` adentro: **SqlState 23001** (no 23503: la clave foránea es `RESTRICT`), restricción `FK_Bacheos_Tramos_TramoId`. El detalle va oculto salvo que la conexión diga `Include Error Detail`.
  - 5.c (T-N2.7.5) Sin `Include`, `Tramo` está en null aunque `TramoId` tenga valor: EF Core no carga solo. Si después el mismo contexto lee el tramo, la navegación se completa sola (*fix-up*).
  - 5.d (T-N2.7.1) El contexto dentro de un Singleton: con `ValidateOnBuild`, `BuildServiceProvider` falla con `Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext' from singleton 'RegistroDeBacheos'`. Con `AddScoped`: el mismo contexto dentro de un ámbito (un pedido) y otro en otro ámbito.
- **Lo que no muestra:** las migraciones (la base se crea con `EnsureCreated`; las migraciones son de U-N2.3 y de la segunda parte de EJ-N2.7), la transacción explícita (T-N2.1.3) y la lectura sin seguimiento (T-N2.1.5).
- **Nota de versiones:** sin `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Relational` resuelve **10.0.4** (el mínimo que pide Npgsql 10.0.3), mientras EF Core va en 10.0.12. Compila y corre, pero la raíz no fija `Relational`. En EJ-N2.15, que referencia `Design` 10.0.12, el problema no aparece en los paquetes directos.

## Cómo se reproduce

La base y el SDK, cada uno con su turno (`correr-con-turno.sh workspace-dev-9d prioritario 2 4 …`); estos son los argumentos de `docker run` que lanzó el turno:

```bash
# 1) PostGIS, con su nombre y sin puertos; se apaga cuando aparece /senal/fin
docker run --rm --pull always --name guias-pg-1202 -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql:rw,size=1g -v <senal>:/senal:ro --entrypoint bash postgis/postgis:18-3.7 \
  -c 'docker-entrypoint.sh postgres & p=$!; for i in $(seq 1 1300); do [ -f /senal/fin ] && break; sleep 2; done; echo "senal de fin: apagando"; kill -INT $p; wait $p'
# 2) el SDK, en la red de la base
docker run --rm --network container:guias-pg-1202 --user $(id -u):$(id -g) -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <senal>:/senal mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/principal.sh
```

El guion, tal cual (los pasos 4 a 9 son de EJ-N2.15):

```bash
#!/bin/bash
# Fase 1202, eslabón 3 — corrida 2: EJ-N2.14 y EJ-N2.15 contra PostgreSQL (PostGIS 18-3.7, en la red del contenedor guias-pg-1202).
set -u
trap 'touch /senal/fin' EXIT
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
paso "Espera de PostgreSQL en localhost:5432"
for i in $(seq 1 60); do (echo > /dev/tcp/127.0.0.1/5432) 2>/dev/null && { echo "listo a los $((i*2)) s"; break; }; sleep 2; done

E14=EJ-N2.14-Seguimiento-Y-Relaciones
paso "1. EJ-N2.14: build de la solución"
run dotnet build $E14/$E14.slnx -nologo
paso "2. EJ-N2.14: referencias y paquetes"
for p in $E14/src/*/*.csproj; do run dotnet list $p reference; done
run dotnet list $E14/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj package --include-transitive
paso "3. EJ-N2.14: la corrida (alta, edición, baja, consultas y fallas)"
run dotnet run --project $E14/src/EJ-N2.14.Seguimiento.Demo --no-build

cd EJ-N2.15-Anexo-Mapeos
A=src/EJ-N2.15.Anexo.Mapeos
paso "4. EJ-N2.15, combinación de referencia (EF Core 10.0.12 con Npgsql 10.0.3): build y paquetes"
run dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo
run dotnet list $A package
paso "5. EJ-N2.15, combinación de referencia: las 13 filas"
ANEXO_SUFIJO=_a dotnet run --project $A --no-build -- filas > /tmp/anexo-a.txt 2>&1; echo "[rc=$?]"
cat /tmp/anexo-a.txt
paso "6. EJ-N2.15: falla provocada de T-N2.7.4 (TPT y TPC con objeto de valor), paso por paso"
ANEXO_SUFIJO=_a run dotnet run --project $A --no-build -- falla-tpt
paso "7. EJ-N2.15: la misma falla, con la herramienta (lo que ve quien pide la migración)"
run dotnet tool restore
run dotnet ef migrations add Falla --context FallaTptConObjetoDeValorContext --output-dir Migraciones/Falla --project $A --no-build

paso "8. EJ-N2.15, combinación vigente (EF Core 10.0.16 con Npgsql 10.0.4), sólo en la copia"
cd /tmp/rg
sed -i -e 's/"Microsoft.EntityFrameworkCore" Version="10.0.12"/"Microsoft.EntityFrameworkCore" Version="10.0.16"/' \
       -e 's/"Microsoft.EntityFrameworkCore.Design" Version="10.0.12"/"Microsoft.EntityFrameworkCore.Design" Version="10.0.16"/' \
       -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.4"/' \
       -e 's/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.3"/"Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite" Version="10.0.4"/' Directory.Packages.props
run grep -n 'EntityFrameworkCore' Directory.Packages.props
cd /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos
rm -rf $A/Migraciones/Falla
run dotnet build EJ-N2.15-Anexo-Mapeos.slnx -nologo
run dotnet list $A package
ANEXO_SUFIJO=_b dotnet run --project $A --no-build -- filas > /tmp/anexo-b.txt 2>&1; echo "[rc=$?]"
paso "8.b La prueba de TPT y TPC con objeto de valor, con la combinación vigente"
ANEXO_SUFIJO=_b run dotnet run --project $A --no-build -- falla-tpt
paso "9. Diferencias entre las dos combinaciones (sin la línea de versiones ni el sufijo de la base)"
norm(){ sed -e '1d' -e 's/ · base anexo_fila\([0-9]*\)_[ab]$/ · base anexo_fila\1/' "$1"; }
norm /tmp/anexo-a.txt > /tmp/na.txt; norm /tmp/anexo-b.txt > /tmp/nb.txt
head -1 /tmp/anexo-a.txt; head -1 /tmp/anexo-b.txt
echo "líneas: $(wc -l < /tmp/na.txt) y $(wc -l < /tmp/nb.txt)"
diff /tmp/na.txt /tmp/nb.txt; echo "[diff rc=$?]"
date -Iseconds
```

## Salida completa

La parte de este ejemplo (pasos 1 a 3), sin cortes. Los identificadores (Guid) cambian en cada corrida.

```text
2026-12-09T03:52:55+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]

### Espera de PostgreSQL en localhost:5432
listo a los 2 s

### 1. EJ-N2.14: build de la solución
$ dotnet build EJ-N2.14-Seguimiento-Y-Relaciones/EJ-N2.14-Seguimiento-Y-Relaciones.slnx -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj (in 96 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/EJ-N2.14.Tramos.Infrastructure.Seguimiento.csproj (in 2.79 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 2.9 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/EJ-N2.14.Tramos.Domain.Bacheos.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 3 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj (in 625 ms).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.14.Tramos.Domain.Bacheos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/bin/Debug/net10.0/Tramos.Domain.Bacheos.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.14.Tramos.Infrastructure.Seguimiento -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/bin/Debug/net10.0/Tramos.Infrastructure.Seguimiento.dll
  EJ-N2.14.Seguimiento.Demo -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/bin/Debug/net10.0/Seguimiento.Demo.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.23
[rc=0]

### 2. EJ-N2.14: referencias y paquetes
$ dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj reference
Project reference(s)
--------------------
../EJ-N2.14.Tramos.Infrastructure.Seguimiento/EJ-N2.14.Tramos.Infrastructure.Seguimiento.csproj
[rc=0]
$ dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/EJ-N2.14.Tramos.Domain.Bacheos.csproj reference
Project reference(s)
--------------------
../../../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj
[rc=0]
$ dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/EJ-N2.14.Tramos.Infrastructure.Seguimiento.csproj reference
Project reference(s)
--------------------
../../../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
../EJ-N2.14.Tramos.Domain.Bacheos/EJ-N2.14.Tramos.Domain.Bacheos.csproj
[rc=0]
$ dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.14.Seguimiento.Demo' has the following package references
   [net10.0]: 
   Top-level Package                            Requested   Resolved
   > Npgsql.EntityFrameworkCore.PostgreSQL      10.0.3      10.0.3  

   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore                              10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                   10.0.4  
   > Microsoft.Extensions.Caching.Abstractions                  10.0.12 
   > Microsoft.Extensions.Caching.Memory                        10.0.12 
   > Microsoft.Extensions.Configuration.Abstractions            10.0.4  
   > Microsoft.Extensions.DependencyInjection                   10.0.12 
   > Microsoft.Extensions.DependencyInjection.Abstractions      10.0.12 
   > Microsoft.Extensions.Logging                               10.0.12 
   > Microsoft.Extensions.Logging.Abstractions                  10.0.12 
   > Microsoft.Extensions.Options                               10.0.12 
   > Microsoft.Extensions.Primitives                            10.0.12 
   > Npgsql                                                     10.0.3  

[rc=0]

### 3. EJ-N2.14: la corrida (alta, edición, baja, consultas y fallas)
$ dotnet run --project EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo --no-build

### 0. Preparar la base: borrarla, crear el esquema y sembrar una zona, una ruta y un tramo
SQL> CREATE DATABASE ej_n2_14;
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
         CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
     );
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
SQL> CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
SQL> CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
SQL> CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
SQL> CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
SQL> INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p0, @p1);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p2, @p3, @p4);
     INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p5, @p6, @p7, @p8, @p9, @p10);
     @p0 = 1
     @p1 = 'Zona Norte'
     @p2 = 'RN9999'
     @p3 = 'Ruta de ejemplo'
     @p4 = 1
     @p5 = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
     @p6 = 'RN99990020'
     @p7 = 12.5
     @p8 = 0
     @p9 = 'RN9999'
     @p10 = 1

### 1. Alta de un bacheo (contexto nuevo)
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @tramoId
     LIMIT 2
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
-- Estados después de leer el tramo:
   tramo RN99990020       Unchanged
   El bacheo recién creado, antes de Add: Detached
-- Estados después de Add y antes de SaveChangesAsync:
   bacheo en km 3.250     Added
   tramo RN99990020       Unchanged
SQL> INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")
     VALUES (@p0, @p1, @p2, @p3, @p4);
     @p0 = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
     @p1 = 1.80
     @p2 = 1
     @p3 = 3.250
     @p4 = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   tramo RN99990020       Unchanged
   bacheo en km 3.250     Unchanged

### 2. Edición: el área cambia dos veces antes de guardar (contexto nuevo)
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Bacheos" AS b
     INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
     WHERE b."Id" = @bacheoId
     LIMIT 2
     @bacheoId = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
-- Estados después de leer el bacheo con su tramo (Include):
   bacheo en km 3.250     Unchanged
   tramo RN99990020       Unchanged
-- Estados después de cambiar el área dos veces:
   bacheo en km 3.250     Modified  (propiedades modificadas: AreaM2)
   tramo RN99990020       Unchanged
-- ChangeTracker.DebugView.LongView (valor original y actual de cada propiedad):
Bacheo {Id: ff065e52-b9d3-4f3b-bcb1-1faeba6900e3} Modified
    Id: 'ff065e52-b9d3-4f3b-bcb1-1faeba6900e3' PK
    AreaM2: 2.40 Modified Originally 1.80
    Estado: 'Detectado'
    ProgresivaKm: 3.250
    TramoId: '9bc7e108-833f-45cd-8b32-53e4e9ef0786' FK
  Tramo: {Id: 9bc7e108-833f-45cd-8b32-53e4e9ef0786}
Tramo {Id: 9bc7e108-833f-45cd-8b32-53e4e9ef0786} Unchanged
    Id: '9bc7e108-833f-45cd-8b32-53e4e9ef0786' PK
    Codigo: 'RN99990020'
    ProgresivaDestinoKm: 12.500
    ProgresivaOrigenKm: 0.000
    RutaCodigo: 'RN9999' FK
    Superficie: 'Pavimentada'

SQL> UPDATE "Bacheos" SET "AreaM2" = @p0
     WHERE "Id" = @p1;
     @p1 = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
     @p0 = 2.40
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   bacheo en km 3.250     Unchanged
   tramo RN99990020       Unchanged

### 2.b Edición: el mismo bacheo pasa a reparado (mismo contexto)
-- Estados después de MarcarReparado:
   bacheo en km 3.250     Modified  (propiedades modificadas: Estado)
   tramo RN99990020       Unchanged
SQL> UPDATE "Bacheos" SET "Estado" = @p0
     WHERE "Id" = @p1;
     @p1 = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
     @p0 = 2
   SaveChangesAsync devolvió 1

### 3. Baja del bacheo (contexto nuevo)
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
     FROM "Bacheos" AS b
     WHERE b."Id" = @bacheoId
     LIMIT 2
     @bacheoId = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
-- Estados después de Remove:
   bacheo en km 3.250     Deleted
SQL> DELETE FROM "Bacheos"
     WHERE "Id" = @p0;
     @p0 = ff065e52-b9d3-4f3b-bcb1-1faeba6900e3
   SaveChangesAsync devolvió 1
-- Estados después de SaveChangesAsync:
   (el contexto no sigue ninguna entidad)
   El bacheo borrado, ahora: Detached

### 4. Consultas con la relación: Include y proyección (dos bacheos nuevos, sembrados sin mostrar el SQL)
-- 4.a Los bacheos del tramo, cada uno con su tramo (Include):
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId", t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Bacheos" AS b
     INNER JOIN "Tramos" AS t ON b."TramoId" = t."Id"
     WHERE b."TramoId" = @tramoId
     ORDER BY b."ProgresivaKm"
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   bacheo en km 1.100, área 0.75 m², tramo RN99990020
   bacheo en km 9.400, área 3.20 m², tramo RN99990020
-- Estados después de la consulta con Include:
   bacheo en km 1.100     Unchanged
   tramo RN99990020       Unchanged
   bacheo en km 9.400     Unchanged
-- 4.b El tramo con sus bacheos, proyectado a un resumen (Select):
SQL> SELECT t0."Codigo", t0."ProgresivaOrigenKm", t0."ProgresivaDestinoKm", t0."Id", b."ProgresivaKm", b."AreaM2", b."Estado", b."Id"
     FROM (
         SELECT t."Codigo", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm", t."Id"
         FROM "Tramos" AS t
         WHERE t."Id" = @tramoId
         LIMIT 2
     ) AS t0
     LEFT JOIN "Bacheos" AS b ON t0."Id" = b."TramoId"
     ORDER BY t0."Id", b."ProgresivaKm"
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   RN99990020 (km 0.000 a 12.500): 2 bacheos
     km 1.100, área 0.75 m², Detectado
     km 9.400, área 3.20 m², Detectado
-- Estados después de la proyección:
   (el contexto no sigue ninguna entidad)

### 5. Fallas provocadas
-- 5.a Seguimiento (T-N2.7.2): se crea un bacheo y se olvida el Add
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @tramoId
     LIMIT 2
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   SaveChangesAsync devolvió 0; el bacheo nuevo está Detached
SQL> SELECT count(*)::int
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @tramoId
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   Bacheos del tramo en la base: 2

-- 5.b Relación (T-N2.7.3): se borra un tramo que tiene bacheos (Restrict)
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @tramoId
     LIMIT 2
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
-- Estados después de Remove del tramo:
   tramo RN99990020       Deleted
SQL (falló)> DELETE FROM "Tramos"
     WHERE "Id" = @p0;
     @p0 = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
   adentro, PostgresException: SqlState 23001, restricción FK_Bacheos_Tramos_TramoId
   update or delete on table "Tramos" violates RESTRICT setting of foreign key constraint "FK_Bacheos_Tramos_TramoId" on table "Bacheos"
   Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.

-- 5.c Consulta (T-N2.7.5): la navegación sin Include
SQL> SELECT b."Id", b."AreaM2", b."Estado", b."ProgresivaKm", b."TramoId"
     FROM "Bacheos" AS b
     WHERE b."TramoId" = @tramoId
     ORDER BY b."ProgresivaKm"
     LIMIT 1
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   Sin Include: TramoId = el del tramo; Tramo = null
SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @tramoId
     LIMIT 2
     @tramoId = 9bc7e108-833f-45cd-8b32-53e4e9ef0786
   Después de leer el tramo con el mismo contexto: Tramo = RN99990020

-- 5.d Vida del contexto (T-N2.7.1): el contexto dentro de un Singleton
   AggregateException: Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: RegistroDeBacheos Lifetime: Singleton ImplementationType: RegistroDeBacheos': Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext' from singleton 'RegistroDeBacheos'.)
   Lo mismo con AddScoped:
   mismo ámbito, el mismo contexto: True; otro ámbito, otro contexto: True
[rc=0]

```
