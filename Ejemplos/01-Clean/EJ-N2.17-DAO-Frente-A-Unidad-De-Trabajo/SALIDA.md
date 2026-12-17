# EJ-N2.17 · Salida

La misma alta de dos tablas (un bacheo nuevo y el tramo que pasa de incompleto a completo) en siete variantes, cada una con un código libre y con uno repetido. El código repetido hace fallar la segunda escritura, el `UPDATE` del tramo, por el índice único `IX_Tramos_Codigo` (23505). Después de cada caso, la captura de la base.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:51:54 a 06:59:18 (hora de Argentina; 09:51:54 a 09:59:18 UTC, como la muestra el contenedor). La compilación es de las 09:51:54; el programa corrió a las 09:59:17, cuando la base estuvo lista.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403) y `postgis/postgis:18-3.7`; `SELECT version()` da PostgreSQL 18.7. El digest de la imagen de la base no se midió en esta corrida: SIN VERIFICAR.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3. El DAO usa `Npgsql` 10.0.3, que llega con el proveedor (transitivo, medido con `dotnet list package --include-transitive`). No se sumó ningún paquete a la raíz.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-17-pg -e POSTGRES_PASSWORD=guias -e POSTGRES_DB=contraste \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-17-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Contraste=Host=localhost;Port=5432;Database=contraste;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-17-pg
```

- **En la corrida registrada** se abrió primero el SDK y la base se unió a su red (`--network container:` del SDK, al revés que arriba). La red es la misma: el programa ve la base en `localhost:5432`. El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK sale a internet sólo para el restore de NuGet. **Volúmenes:** ninguno.
- **Las órdenes**, adentro del SDK, desde la carpeta del ejemplo:

```bash
dotnet --version
dotnet build EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo.slnx
dotnet list src/EJ-N2.17.Contraste/EJ-N2.17.Contraste.csproj package --include-transitive
dotnet run --no-build --project src/EJ-N2.17.Contraste
```

- **Códigos de salida:** `dotnet build` y `dotnet run` terminan con 0 (0 avisos, 0 errores); el programa atrapa cada falla y la muestra en «Resultado».
- **La falla provocada** es parte del programa: el segundo caso de cada variante usa el código `RN99990020`, que ya tiene otro tramo. No se cambia ningún archivo.

## Resultado

| Variante | Código libre | Código repetido: qué quedó en la base |
| --- | --- | --- |
| A · DAO sin transacción | las dos escrituras | **a medias:** el bacheo quedó; el tramo sigue incompleto |
| B · DAO con la transacción propagada | las dos | nada: el servicio hizo `ROLLBACK` |
| C · EF Core, un `SaveChangesAsync` | las dos | nada: EF abrió la transacción y no la confirmó |
| B-1 · el servicio no pasa la transacción | las dos | nada: con Npgsql, las órdenes en la conexión del servicio corrieron igual dentro de su transacción |
| B-2 · un DAO abre su conexión | las dos | **a medias:** el `INSERT` corrió en otra conexión y quedó; el `ROLLBACK` del servicio no lo alcanzó |
| C-1 · EF Core, dos `SaveChangesAsync` | las dos | **a medias**, como A |
| D · el procedimiento en la base | las dos | nada: el `CALL` es una sola orden, y la base la deshizo entera |
| D-EF · EF Core: `SaveChangesAsync` y el `CALL` en una transacción del contexto | las tres (el bacheo del km 13 de EF y las dos del `CALL`) | nada: la transacción del contexto alcanzó al `CALL`; **pero el contexto sigue dando por guardado el bacheo del km 13** (`Unchanged`) hasta `ChangeTracker.Clear` |
| D-EF-1 · lo mismo sin transacción común (el control) | las tres | **a medias:** queda el bacheo del km 13 que guardó `SaveChangesAsync` |

Las dos últimas, y las lecturas INY, Q, F-1, F-2 y P-OUT, se corrieron el 2026-12-16: están en «SQL propio desde EF», al final.

**Lo que se lee en la salida:**
- **C:** EF mandó el `INSERT` del bacheo y el `UPDATE` del tramo en un solo lote, dentro de la transacción que abrió él mismo («Began transaction with isolation level 'ReadCommitted'»), y la confirmó una vez («Committed transaction»). Con el código repetido, el registro muestra «Failed executing DbCommand» y no muestra ningún evento de reversión; la captura muestra que no quedó nada.
- **B-1:** que el resultado sea el de B es lo medido con Npgsql 10.0.3 y PostgreSQL 18.7: la transacción es de la conexión. Con otro proveedor ADO.NET puede ser distinto: SIN VERIFICAR.
- **El registro de EF** va con `DbContextLoggerOptions.SingleLine`, que junta las líneas del SQL sin espacio: `"Superficie"FROM` y `@pLIMIT 1` son el efecto del registro, no el SQL que se mandó.

## Salida completa

La corrida del 2026-12-09, con las siete variantes de entonces. Hoy el programa tiene más, y esta misma salida sale de `dotnet run --no-build --project src/EJ-N2.17.Contraste -- A B C B-1 B-2 C-1 D` (medido el 2026-12-16: `diff` vacío después de cambiar cada `(Nms)` por uno fijo).

```text
$ dotnet --version
10.0.403

$ dotnet build EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo.slnx   (las últimas 8 líneas)
  Restored /repo/Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/src/EJ-N2.17.Contraste/EJ-N2.17.Contraste.csproj (in 3.93 sec).
  EJ-N2.17.Contraste -> /repo/Ejemplos/01-Clean/EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo/src/EJ-N2.17.Contraste/bin/Debug/net10.0/Contraste.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.13

$ dotnet list src/EJ-N2.17.Contraste/EJ-N2.17.Contraste.csproj package --include-transitive   (filas de EF y Npgsql)
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  

$ dotnet run --no-build --project src/EJ-N2.17.Contraste
Npgsql 10.0.3.0, EF Core 10.0.12.0
Base: PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
Esquema creado: Zonas, Rutas, Tramos, Bacheos y el procedimiento registrar_bacheo_y_completar_tramo.

=== A · DAO sin transacción
--- A, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión propia, sin transacción)
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- A, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión propia, sin transacción)
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== B · DAO con la transacción propagada
--- B, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, con su transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] COMMIT
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- B, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, con su transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== C · EF Core con un SaveChangesAsync
--- C, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [EF Core]  Executed DbCommand (8ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] SaveChangesAsync, una vez
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid), @p7='?' (DbType = Guid), @p5='?', @p6='?'], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);UPDATE "Tramos" SET "Codigo" = @p5, "RutaCodigo" = @p6WHERE "Id" = @p7;
    [EF Core]  Committed transaction.
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- C, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [EF Core]  Executed DbCommand (1ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] SaveChangesAsync, una vez
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Failed executing DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid), @p7='?' (DbType = Guid), @p5='?', @p6='?'], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);UPDATE "Tramos" SET "Codigo" = @p5, "RutaCodigo" = @p6WHERE "Id" = @p7;
    Resultado: DbUpdateException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== B-1 · DAO: el servicio abre la transacción y no la pasa
--- B-1, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, sin pasarle la transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, sin pasarle la transacción)
    [servicio] COMMIT
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- B-1, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión del servicio, sin pasarle la transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, sin pasarle la transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== B-2 · DAO: el servicio abre la transacción y un DAO abre su conexión
--- B-2, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] COMMIT
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- B-2, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BEGIN: abre la conexión y la transacción
    [DAO]      INSERT INTO "Bacheos" …   (conexión propia, sin transacción)
    [DAO]      UPDATE "Tramos" SET "Codigo" …   (conexión del servicio, con su transacción)
    [servicio] ROLLBACK
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== C-1 · EF Core con dos SaveChangesAsync
--- C-1, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [EF Core]  Executed DbCommand (1ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] SaveChangesAsync 1, el bacheo
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] SaveChangesAsync 2, el tramo
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p2='?' (DbType = Guid), @p0='?', @p1='?'], CommandType='Text', CommandTimeout='30']UPDATE "Tramos" SET "Codigo" = @p0, "RutaCodigo" = @p1WHERE "Id" = @p2;
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- C-1, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] SaveChangesAsync 1, el bacheo
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] SaveChangesAsync 2, el tramo
    [EF Core]  Failed executing DbCommand (0ms) [Parameters=[@p2='?' (DbType = Guid), @p0='?', @p1='?'], CommandType='Text', CommandTimeout='30']UPDATE "Tramos" SET "Codigo" = @p0, "RutaCodigo" = @p1WHERE "Id" = @p2;
    Resultado: DbUpdateException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)

=== D · El acto en la base: un procedimiento
--- D, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [DAO]      CALL registrar_bacheo_y_completar_tramo(…)   (conexión propia, sin transacción del programa)
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
--- D, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [DAO]      CALL registrar_bacheo_y_completar_tramo(…)   (conexión propia, sin transacción del programa)
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
```

## SQL propio desde EF

El SQL escrito a mano y mandado por EF Core: un `CALL` dentro de la transacción del contexto (D-EF y su control D-EF-1), un valor de afuera por el texto interpolado y por el armado (INY), y los tres métodos sobre los objetos nuevos de `Base/esquema.sql`: la función tabular `bacheos_de_tramo(uuid)`, la escalar `area_bacheada_m2(uuid)` y el procedimiento `contar_bacheos_de_tramo(uuid, INOUT integer)`. El procedimiento de D no cambió. Código: `Application/SqlPropioConEf.cs` e `Infrastructure/Ef/BacheoDeTramo.cs`.

### Qué se corrió

- **Fecha:** 2026-12-16, de 13:47:04 a 13:47:23 (hora de Argentina; 16:47:04 a 16:47:23 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`); `SELECT version()` da PostgreSQL 18.7. Los contenedores, como arriba. Paquetes: los mismos; no se sumó ninguno.
- **Las órdenes,** adentro del SDK, desde la carpeta del ejemplo:

```bash
dotnet build EJ-N2.17-DAO-Frente-A-Unidad-De-Trabajo.slnx
dotnet run --no-build --project src/EJ-N2.17.Contraste -- A B C B-1 B-2 C-1 D   # lo de antes
dotnet run --no-build --project src/EJ-N2.17.Contraste -- D-EF D-EF-1 INY Q F-1 F-2 P-OUT
```

- **Códigos de salida:** 0, 0 y 0. `dotnet build`: 0 avisos, 0 errores (el `FromSqlRaw` armado con `+` de INY no dio ningún aviso del analizador). **Lo de antes sigue andando:** la salida de `-- A B C B-1 B-2 C-1 D` es la «Salida completa» de arriba, con `diff` vacío después de normalizar los milisegundos.
- **Las comprobaciones.** Cada variante nueva termina en una o más líneas «Comprobación: bien» o «EN ROJO»; si una queda en rojo, el programa sale con 1. Para verlas fallar, en una copia del ejemplo se cambió: D-EF sin transacción y D-EF-1 con ella, y sin `CommitAsync`; INY con `FromSqlRaw` y el `+` en lugar del texto interpolado; `max` en lugar de `sum` en `area_bacheada_m2`; `"AreaM2" * 2` en `bacheos_de_tramo`; `count(*) + 1` en el procedimiento. Resultado: «Comprobaciones en rojo: 8», código de salida 1. El programa emite nueve comprobaciones: quedan en rojo todas menos la de D-EF con el código libre, que es de control. Esa da bien con la transacción y sin ella, así que no separa D-EF de D-EF-1: lo que los separa es el código repetido. El ejemplo publicado no lleva esos cambios.

### Lo que se lee

- **D-EF:** el `CALL` va por `ExecuteSqlAsync` con sus cinco `{…}` como `@p0` … `@p4`, y entra en la transacción porque se abrió antes («Began transaction» antes del `SELECT`; `ExecuteSql` no abre ninguna). El tramo seguido sigue con `Codigo=NULL` después del `CALL`, que no pasa por el contexto, hasta `ReloadAsync`. Con el código repetido la base deshizo todo, y el contexto da el bacheo del km 13 por guardado (`Unchanged`); después de `ChangeTracker.Clear`, `Detached`.
- **D-EF-1** es el control: sin él no se distingue, porque el `CALL` solo ya es atómico (D).
- **INY:** el texto interpolado llega como `WHERE "Codigo" = @p0` (0 filas); el armado con `+` llega como `WHERE "Codigo" = 'x' OR '1'='1'` y devuelve los dos tramos.
- **Q:** `SqlQuery<decimal>` lee la columna `Value`; con `SingleAsync`, EF compone encima (`FROM (…) AS s LIMIT 2`).
- **F-1:** `FromSql` sobre la entidad sin clave: el `Where` y el `OrderBy` van en el SQL, alrededor de la función; el contexto no sigue ninguna entrada. La entidad lleva `HasNoKey()` y `ToTable(…, t => t.ExcludeFromMigrations())`, la configuración medida en la fila 14 de EJ-N2.15 (aquí no hay migraciones).
- **F-2:** `HasDbFunction` pone `area_bacheada_m2(t."Id")` dentro del `SELECT`.
- **P-OUT, en orden fijo:** corrió la forma (1): el `CALL` con `NULL` en el lugar del `INOUT` devuelve una fila con la columna `cantidad`, leída con `SqlQuery<CantidadDeBacheos>` y `ToListAsync`, sin componer. La forma (2), un `NpgsqlParameter` con `Direction = InputOutput` en `ExecuteSqlRaw`, no hizo falta y no se corrió: SIN VERIFICAR.

**SIN VERIFICAR** (no se corrió): la forma (2) de P-OUT; un `SqlQuery` compuesto sobre el `CALL`; si el analizador avisa ante un `FromSqlRaw` con texto interpolado (con `+` no avisó); el error cuando un procedimiento confirma dentro de una transacción; nada de esto en SQL Server.

### Salida de las siete variantes (recortada: D-EF-1 con el código libre)

```text
$ dotnet run --no-build --project src/EJ-N2.17.Contraste -- D-EF D-EF-1 INY Q F-1 F-2 P-OUT
Npgsql 10.0.3.0, EF Core 10.0.12.0
Base: PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
Esquema creado: Zonas, Rutas, Tramos, Bacheos y el procedimiento registrar_bacheo_y_completar_tramo.

=== D-EF · EF Core: SaveChangesAsync y el CALL en una transacción del contexto
--- D-EF, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    [servicio] BeginTransactionAsync
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Executed DbCommand (6ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] Add del bacheo del km 13.0 y SaveChangesAsync
    [EF Core]  Executed DbCommand (2ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] ExecuteSqlAsync: CALL registrar_bacheo_y_completar_tramo(…)
    [EF Core]  Executed DbCommand (2ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Guid), @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?'], CommandType='Text', CommandTimeout='30']CALL registrar_bacheo_y_completar_tramo(@p0, @p1, @p2, @p3, @p4)
    [servicio] CommitAsync
    [EF Core]  Committed transaction.
    [servicio] El tramo seguido por el contexto: Codigo=NULL (el CALL no pasa por él)
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] Después de ReloadAsync: Codigo=RN99990030
    Resultado: sin error
    Captura de la base:
      Bacheos: ProgresivaKm=13.000  AreaM2=0.90  Estado=1
      Bacheos: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
      Tramo de 12,5 a 20 km: Codigo=RN99990030  RutaCodigo=RN9999  (completo)
    Comprobación: bien · quedan las tres escrituras: dos bacheos y el tramo completo
--- D-EF, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [servicio] BeginTransactionAsync
    [EF Core]  Began transaction with isolation level 'ReadCommitted'.
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] Add del bacheo del km 13.0 y SaveChangesAsync
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] ExecuteSqlAsync: CALL registrar_bacheo_y_completar_tramo(…)
    [EF Core]  Failed executing DbCommand (2ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Guid), @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?'], CommandType='Text', CommandTimeout='30']CALL registrar_bacheo_y_completar_tramo(@p0, @p1, @p2, @p3, @p4)
    [servicio] El bacheo del km 13.0, para el contexto: Unchanged
    [servicio] Después de ChangeTracker.Clear: Detached
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: (ninguna fila)
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
    Comprobación: bien · no queda nada: la transacción del contexto alcanzó al CALL

=== D-EF-1 · EF Core: SaveChangesAsync y el CALL sin transacción común (el control)
--- D-EF-1, código libre: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990030
    (…) lo mismo que D-EF con el código libre, sin las líneas de la transacción
--- D-EF-1, código repetido: bacheo en 15 km, 1.80 m², y el tramo pasa a RN99990020
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"FROM "Tramos" AS tWHERE t."Id" = @pLIMIT 1
    [servicio] Add del bacheo del km 13.0 y SaveChangesAsync
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Decimal), @p2='?' (DbType = Int32), @p3='?' (DbType = Decimal), @p4='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']INSERT INTO "Bacheos" ("Id", "AreaM2", "Estado", "ProgresivaKm", "TramoId")VALUES (@p0, @p1, @p2, @p3, @p4);
    [servicio] ExecuteSqlAsync: CALL registrar_bacheo_y_completar_tramo(…)
    [EF Core]  Failed executing DbCommand (0ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?' (DbType = Guid), @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?'], CommandType='Text', CommandTimeout='30']CALL registrar_bacheo_y_completar_tramo(@p0, @p1, @p2, @p3, @p4)
    [servicio] El bacheo del km 13.0, para el contexto: Unchanged
    [servicio] Después de ChangeTracker.Clear: Detached
    Resultado: PostgresException, 23505 duplicate key value violates unique constraint "IX_Tramos_Codigo"
    Captura de la base:
      Bacheos: ProgresivaKm=13.000  AreaM2=0.90  Estado=1
      Tramo de 12,5 a 20 km: Codigo=NULL  RutaCodigo=NULL  (incompleto)
    Comprobación: bien · queda el bacheo del km 13.0, a medias: sin transacción común

=== INY · Un valor de afuera: FromSql interpolado y FromSqlRaw armado
--- INY: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)
    [servicio] FromSql interpolado, con el código x' OR '1'='1
    [EF Core]  Executed DbCommand (1ms) [Parameters=[p0='?'], CommandType='Text', CommandTimeout='30']SELECT * FROM "Tramos" WHERE "Codigo" = @p0
    [servicio] Filas: 0
    Comprobación: bien · el SQL enviado lleva un parámetro y no el valor; 0 filas
    [servicio] FromSqlRaw con el texto armado con +, el mismo código (la falla provocada)
    [EF Core]  Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']SELECT * FROM "Tramos" WHERE "Codigo" = 'x' OR '1'='1'
    [EF Core]  Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']SELECT count(*)::intFROM "Tramos" AS t
    [servicio] Filas: 2 de 2: el valor entró al SQL como condición

=== Q · SqlQuery<decimal> sobre la función escalar
--- Q: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)
    [servicio] SqlQuery<decimal>: SELECT area_bacheada_m2(…) AS "Value"
    [EF Core]  Executed DbCommand (0ms) [Parameters=[p0='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT s."Value"FROM (    SELECT area_bacheada_m2(@p0) AS "Value" ) AS sLIMIT 2
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@tramoId='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT COALESCE(sum(b."AreaM2"), 0.0)FROM "Bacheos" AS bWHERE b."TramoId" = @tramoId
    [servicio] Área bacheada: 2.70 m²; la suma con LINQ: 2.70 m²
    Comprobación: bien · la función y LINQ dan la misma área

=== F-1 · FromSql sobre la función tabular, con un Where encima
--- F-1: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)
    [servicio] FromSql: SELECT * FROM bacheos_de_tramo(…), y encima Where(AreaM2 > 1)
    [EF Core]  Executed DbCommand (0ms) [Parameters=[p0='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT c."AreaM2", c."Estado", c."ProgresivaKm"FROM (    SELECT * FROM bacheos_de_tramo(@p0)) AS cWHERE c."AreaM2" > 1.0ORDER BY c."ProgresivaKm"
    [servicio] Fila: ProgresivaKm=15.000  AreaM2=1.80  Estado=1
    [servicio] Entradas que sigue el contexto: 0
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@tramoId='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT count(*)::intFROM "Bacheos" AS bWHERE b."TramoId" = @tramoId AND b."AreaM2" > 1.0
    Comprobación: bien · el Where va en el SQL, sobre la función, y da las filas de LINQ

=== F-2 · La función escalar mapeada con HasDbFunction, en un Select
--- F-2: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)
    [servicio] Select con ContrasteDbContext.AreaBacheadaM2(t.Id)
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@tramoId='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT t."ProgresivaOrigenKm", area_bacheada_m2(t."Id") AS "Area"FROM "Tramos" AS tWHERE t."Id" = @tramoIdLIMIT 2
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@tramoId='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT COALESCE(sum(b."AreaM2"), 0.0)FROM "Bacheos" AS bWHERE b."TramoId" = @tramoId
    [servicio] Tramo desde el km 12.500: 2.70 m²; la suma con LINQ: 2.70 m²
    Comprobación: bien · el SQL llama a la función y da la suma de LINQ

=== P-OUT · El procedimiento con un parámetro INOUT
--- P-OUT: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)
    [servicio] (1) SqlQuery<CantidadDeBacheos>: CALL contar_bacheos_de_tramo(…, NULL), y ToListAsync sin componer
    [EF Core]  Executed DbCommand (0ms) [Parameters=[p0='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']CALL contar_bacheos_de_tramo(@p0, NULL)
    [servicio] (1) corre: el CALL devolvió una fila, cantidad=2
    [EF Core]  Executed DbCommand (0ms) [Parameters=[@tramoId='?' (DbType = Guid)], CommandType='Text', CommandTimeout='30']SELECT count(*)::intFROM "Bacheos" AS bWHERE b."TramoId" = @tramoId
    Comprobación: bien · el INOUT trae la cantidad de LINQ (2)
```
