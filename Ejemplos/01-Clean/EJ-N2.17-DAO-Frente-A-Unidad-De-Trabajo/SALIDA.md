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

**Lo que se lee en la salida:**
- **C:** EF mandó el `INSERT` del bacheo y el `UPDATE` del tramo en un solo lote, dentro de la transacción que abrió él mismo («Began transaction with isolation level 'ReadCommitted'»), y la confirmó una vez («Committed transaction»). Con el código repetido, el registro muestra «Failed executing DbCommand» y no muestra ningún evento de reversión; la captura muestra que no quedó nada.
- **B-1:** que el resultado sea el de B es lo medido con Npgsql 10.0.3 y PostgreSQL 18.7: la transacción es de la conexión. Con otro proveedor ADO.NET puede ser distinto: SIN VERIFICAR.
- **El registro de EF** va con `DbContextLoggerOptions.SingleLine`, que junta las líneas del SQL sin espacio: `"Superficie"FROM` y `@pLIMIT 1` son el efecto del registro, no el SQL que se mandó.

## Salida completa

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
