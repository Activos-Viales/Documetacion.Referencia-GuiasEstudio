# EJ-N2.8 · Salida

La superficie llega al tramo como una segunda migración, aplicada sobre una base que ya tiene la primera y datos. Primero se generan las dos migraciones (pasos 1 a 7, sin base); después se aplican (pasos 8 a 15), se produce y se aplica el script idempotente (16 a 18), se arma el *bundle* (19) y se corren las pruebas (20 y 21).

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:52:22 a 06:54:25 (hora de Argentina; 09:52:22 a 09:54:25 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403, el de `global.json`) y la base `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18.7 con PostGIS 3.7).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: en Infrastructure, `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; en la WebAPI, `Microsoft.EntityFrameworkCore.Design` 10.0.12; en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **De dónde sale la carpeta.** Es una copia de EJ-N2.7 completo (las dos partes), con `EJ-N2.7.` cambiado por `EJ-N2.8.` en los nombres de proyecto. Para contar la superficie como un cambio que llega después, la copia volvió atrás un paso: sin la superficie, la herramienta generó la primera migración, `Inicial`; con la superficie de vuelta, generó la segunda, `SuperficieDelTramo`. Por eso la `Inicial` de esta carpeta no es la de EJ-N2.7: no tiene la columna `Superficie` ni la restricción `CK_Tramos_Superficie`. El modelo final, las clases y la instantánea son los mismos de EJ-N2.7 (la instantánea, idéntica byte a byte).
- **El estado de partida (pasos 1 y 2)** es esta carpeta sin lo que muestra el `diff` del paso 3: sin `Superficie.cs`, sin la propiedad y el parámetro `superficie` de `Tramo`, sin `Superficie` en `AltaDeTramoCommand` ni en `AltaDeTramoHandler`, sin las líneas de la superficie en `TramoConfiguration.cs`, y sin `Persistence/Migrations/`. Las pruebas no se compilaron en ese estado: los pasos 1 a 7 compilan sólo la WebAPI y lo que referencia.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes `dotnet` se escriben adentro del segundo, y las `docker exec … psql`, en otra terminal del host):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name tramos-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:tramos-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop tramos-pg
```

- **Las bases:** `tramos`, la de la aplicación y de `dotnet ef` (la que recibe las dos migraciones); `tramos_script`, la que recibe el script idempotente; `tramos_bundle`, la que recibe el *bundle*; `tramos_pruebas`, la de las pruebas, que cada prueba borra y vuelve a crear. Usuario y clave, los del contenedor de prueba, ILUSTRATIVOS. Los datos (zonas, rutas y los dos tramos) son los del conjunto de ejemplo del caso de estudio, ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base y sale a internet sólo para el restore de NuGet y de la herramienta (el caché de paquetes se montó aparte; no cambia la salida). **Volúmenes:** ninguno.
- **Archivos que cambian durante la corrida:** el paso 3 vuelve a poner la superficie (el `diff` lo muestra); el paso 13 edita a mano la migración `SuperficieDelTramo` (el `diff` lo muestra; es la versión que queda en la carpeta). `idempotente.sql` y `efbundle` se generan en la carpeta y se borran en el paso 19.
- **En las líneas `$`** se ven las órdenes como se escriben, con sus comillas. Las `docker exec … psql` corren en el host, desde la raíz del repo.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet --version`, `dotnet tool restore`, `dotnet build` de la WebAPI (estado de partida) | 0 | 10.0.403; `dotnet-ef` 10.0.12; compila |
| 2 | `dotnet ef migrations add Inicial` | 0 | la primera migración, sin superficie |
| 3 | el cambio del modelo (`diff`) | — | `Superficie.cs` nuevo; `Tramo`, el comando, el caso de uso y `TramoConfiguration` suman la superficie |
| 4 | `dotnet ef migrations has-pending-model-changes` | **1** | en rojo: `Changes have been made to the model since the last migration. Add a new migration.` |
| 5 | `dotnet ef migrations add SuperficieDelTramo` | 0 | dos archivos nuevos y la instantánea al día |
| 6 | la compuerta otra vez | 0 | en verde: `No changes have been made to the model since the last migration.` |
| 7 | leer la migración: el `.cs` y `dotnet ef migrations script Inicial SuperficieDelTramo` | 0 | `ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;` y la restricción `CHECK ("Superficie" IN (1, 2))` |
| 8 | `dotnet ef database update Inicial` | 0 | crea `tramos` y le aplica sólo `Inicial` |
| 9 | `psql`: zonas, rutas y dos tramos, sin superficie | 0 | `RN99990020` (0 a 12,5) y `RN99990030` (12,5 a 20) |
| 10 | `dotnet ef migrations list` | 0 | `Inicial`; `SuperficieDelTramo (Pending)` |
| 11 | **Falla provocada:** `dotnet ef database update` con la migración tal como salió | **1** | la columna entra con 0 en los dos tramos y la restricción la rechaza: **23514**, `check constraint "CK_Tramos_Superficie" of relation "Tramos" is violated by some row` |
| 12 | `psql`: el historial y la tabla | 0 | sólo `Inicial` en el historial; `Tramos` sin la columna: la migración entera se deshizo |
| 13 | la corrección: la migración se edita (`diff`), y su SQL otra vez | 0 | dos `UPDATE` entre la columna y la restricción |
| 14 | `dotnet ef database update` y `psql` | 0 | `RN99990020` con superficie 1 y `RN99990030` con 2; dos filas en el historial; la columna queda con `Default 0` |
| 15 | `database update` otra vez y la compuerta | 0 | `No migrations were applied. The database is already up to date.`; en verde |
| 16 | `dotnet ef migrations script --idempotent` | 0 | cada sentencia dentro de `IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '…')` |
| 17 | el script con `psql`, sobre `tramos_script` (con `Inicial` y los dos tramos) | 0 | aplica sólo lo de `SuperficieDelTramo`: dos migraciones en el historial y las superficies 1 y 2 |
| 18 | el mismo script, una segunda vez | 0 | no cambia nada: 2 migraciones, los mismos tramos |
| 19 | `dotnet ef migrations bundle`, `./efbundle --help` y `./efbundle --connection …` dos veces, sobre `tramos_bundle` | 0 | crea la base y aplica las dos; la segunda vez, `No migrations were applied` |
| 20 | `dotnet test` de las pruebas de la migración, con su salida | 0 | 4 de 4: las dos migraciones en orden; la base con `Inicial` y dos tramos recibe la superficie sin perder filas |
| 21 | Estado final, `dotnet test` | 0 | 68 en verde: 36 en Domain, 8 en Application, 22 en Infrastructure y 2 en WebAPI |

## Lo que sirve a quien escribe

- **«¿Cómo se entera la base de que agregué la superficie al tramo?»** (T-N2.3.1). No se entera sola: el cambio del modelo (paso 3) no toca la base. La herramienta compara el modelo con la instantánea y lo dice (paso 4, en rojo, rc 1); `migrations add` escribe la migración y pone la instantánea al día (paso 5); `database update` la aplica y anota una fila en `__EFMigrationsHistory` (paso 14). `migrations list` dice qué le falta a la base que tiene sólo la primera (paso 10).
- **Leer antes de aplicar, con un caso real.** La migración generada pone `defaultValue: 0` a la columna nueva, obligatoria, y después la restricción que sólo admite 1 y 2 (paso 7). Con la tabla vacía, eso pasa; con dos tramos ya cargados, la base la rechaza: **23514** (paso 11). La migración corre en una transacción: la base quedó como estaba, sin la columna y con una sola migración en el historial (paso 12).
- **La migración se edita; la instantánea, no.** La corrección son dos `UPDATE` con la superficie de cada tramo que ya estaba, entre la columna y la restricción (paso 13, `migrationBuilder.Sql`). El valor no lo decide la herramienta ni el programador: lo da el dueño del dato (aquí, el conjunto de ejemplo del caso, ILUSTRATIVO). Un tramo que no esté en la lista sigue en 0 y la migración vuelve a fallar.
- **Evolución sin pérdida:** después de la segunda migración siguen los dos tramos, con sus progresivas, y cada uno tiene su superficie (pasos 14 y 20).
- **Dos esquemas que se parecen.** El modelo y la instantánea son los de EJ-N2.7, idénticos; la tabla, no del todo: aquí `Superficie` es la última columna y queda con `Default 0` (paso 14), y en EJ-N2.7 va después de `Codigo` y sin valor por omisión. El valor por omisión no deja pasar un tramo sin superficie (la restricción rechaza el 0).
- **La compuerta** (T-N2.3.3, complementaria): `dotnet ef migrations has-pending-model-changes` sale con 1 si el modelo cambió sin migración (paso 4) y con 0 si no (pasos 6 y 15). Lo mismo, como prueba: `El_modelo_no_tiene_cambios_sin_migrar` (paso 20).
- **El script idempotente** (T-N2.3.2): cada sentencia va dentro de un `DO $EF$ … IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '…') THEN … END IF; END $EF$;`, y el script crea el historial con `CREATE TABLE IF NOT EXISTS` (paso 16). Sobre una base que tiene sólo `Inicial`, aplica lo que falta (paso 17); una segunda vez, no cambia nada (paso 18). Lo aplicó `psql`, sin la herramienta ni el código. La corrección del paso 13 viaja en el script.
- **El *bundle*** (T-N2.3.2): un ejecutable, `efbundle`, que aplica las migraciones con sólo la cadena de conexión (paso 19). Aquí corrió dentro del contenedor del SDK; que corra sin el SDK ni el código fuente no se probó (SIN VERIFICAR). Su `--help` muestra que recibe la migración destino y la cadena, y ninguna opción que muestre el SQL antes de aplicarlo. Lo que aplicó se ve en su registro, mientras lo aplica.
- **El historial no es la versión de la base:** guarda qué migraciones corrieron y con qué versión de EF Core (`10.0.12`), una fila por migración (pasos 12 y 14).
- **Lo que esta parte no muestra:** `EnsureCreated` frente a migrar (EJ-N2.13); la semilla dentro de la migración (U-N2.4, EJ-N2.9); la reversión (`database update Inicial` sobre la base con las dos, que correría el `Down`), que no se corrió.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Los pasos 3 y 13 no son órdenes: son el `diff` de los archivos que cambiaron. La primera y la última línea son la hora de inicio y de fin. La ruta del script en las órdenes `psql` se acortó a la del repo.

```text
2026-12-09T09:52:22+00:00

### 1. El SDK y la herramienta local
$ dotnet --version
10.0.403
[rc=0]
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

Restore was successful.
[rc=0]

### 2. Antes del cambio: el tramo sin superficie. La primera migración, Inicial
$ dotnet build src/EJ-N2.8.Tramos.WebAPI
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Domain/EJ-N2.8.Tramos.Domain.csproj (in 65 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Infrastructure/EJ-N2.8.Tramos.Infrastructure.csproj (in 194 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Contracts/EJ-N2.8.Tramos.Contracts.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Application/EJ-N2.8.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.WebAPI/EJ-N2.8.Tramos.WebAPI.csproj (in 144 ms).
  EJ-N2.8.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.8.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.8.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.8.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.8.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.15
[rc=0]
$ dotnet ef migrations add Inicial --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]

### 3. El cambio del modelo: la superficie llega al tramo (diff de los archivos que cambian)
--- /dev/null
+++ b/src/EJ-N2.8.Tramos.Domain/Superficie.cs
@@ -0,0 +1,13 @@
+namespace Tramos.Domain;
+
+/// <summary>
+/// El tipo de superficie del tramo. Es el dato del tramo que cambia el cálculo (contexto C4).
+/// Son los valores del catálogo v1 del caso de estudio (ILUSTRATIVOS: el organismo todavía no dio los suyos).
+/// </summary>
+public enum Superficie
+{
+    // Empieza en 1 a propósito: el 0 es el valor por omisión de un enum, y aquí quiere decir
+    // «nadie eligió la superficie».
+    Pavimentada = 1,
+    NoPavimentada = 2,
+}
--- a/src/EJ-N2.8.Tramos.Domain/Tramo.cs
+++ b/src/EJ-N2.8.Tramos.Domain/Tramo.cs
@@ -15,6 +15,8 @@
     /// </summary>
     public CodigoDeTramo? Codigo { get; private set; }
 
+    public Superficie Superficie { get; private set; }
+
     /// <summary>Progresiva de origen, en kilómetros desde el inicio de la ruta.</summary>
     public decimal ProgresivaOrigenKm { get; private set; }
 
@@ -43,9 +45,12 @@
     /// </summary>
     public static Tramo Crear(
         CodigoDeTramo? codigo,
+        Superficie superficie,
         decimal progresivaOrigenKm,
         decimal progresivaDestinoKm)
     {
+        if (!Enum.IsDefined(superficie))
+            throw new DomainException("La superficie del tramo es obligatoria: pavimentada o no pavimentada.");
         if (progresivaOrigenKm < 0)
             throw new DomainException("La progresiva de origen no puede ser negativa.");
         RevisarPrecision(progresivaOrigenKm, "de origen");
@@ -57,6 +62,7 @@
         {
             Id = Guid.NewGuid(),
             Codigo = codigo,
+            Superficie = superficie,
             ProgresivaOrigenKm = progresivaOrigenKm,
             ProgresivaDestinoKm = progresivaDestinoKm,
         };
--- a/src/EJ-N2.8.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs
+++ b/src/EJ-N2.8.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs
@@ -5,5 +5,6 @@
 /// <summary>Lo que la persona de carga quiere hacer: dar de alta un tramo, con estos datos.</summary>
 public record AltaDeTramoCommand(
     string Codigo,
+    Superficie Superficie,
     decimal ProgresivaOrigenKm,
     decimal ProgresivaDestinoKm);
--- a/src/EJ-N2.8.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
+++ b/src/EJ-N2.8.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
@@ -32,7 +32,7 @@
         if (await _repository.ExistsByCodigoAsync(codigo, ct))
             throw new DomainException($"Ya existe un tramo con el código {codigo}.");
 
-        var tramo = Tramo.Crear(codigo, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
+        var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
         await _repository.AddAsync(tramo, ct);
 
         // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
--- a/src/EJ-N2.8.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs
+++ b/src/EJ-N2.8.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs
@@ -6,7 +6,7 @@
 
 /// <summary>
 /// Diccionario, fila «Tramo»: clave Id; Codigo de 10 caracteres, único y que puede faltar (tramo
-/// incompleto); progresivas en km con tres decimales; pertenece a una ruta
+/// incompleto); Superficie obligatoria; progresivas en km con tres decimales; pertenece a una ruta
 /// (tramo → ruta). La clase Tramo no cambia por nada de esto: el mapeo vive aquí, en Infrastructure.
 /// </summary>
 public class TramoConfiguration : IEntityTypeConfiguration<Tramo>
@@ -35,6 +35,14 @@
         // único es la segunda defensa, la que vale también para lo que llega desde QGIS.
         builder.HasIndex(t => t.Codigo).IsUnique();
 
+        // Obligatoria, y sólo con los valores del catálogo. La restricción vive en la tabla: también la
+        // cumple una fila que llega por fuera de la aplicación (QGIS). El texto entre comillas es el
+        // nombre de la columna en PostgreSQL.
+        builder.Property(t => t.Superficie).IsRequired();
+        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
+        builder.ToTable(tabla => tabla.HasCheckConstraint(
+            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));
+
         builder.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
         builder.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);
 

### 4. Compuerta: ¿cambió el modelo sin migración? (en rojo)
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
Changes have been made to the model since the last migration. Add a new migration.
[rc=1]

### 5. La segunda migración, SuperficieDelTramo
$ dotnet ef migrations add SuperficieDelTramo --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]
$ ls src/EJ-N2.8.Tramos.Infrastructure/Persistence/Migrations
20261209095231_Inicial.Designer.cs
20261209095231_Inicial.cs
20261209095239_SuperficieDelTramo.Designer.cs
20261209095239_SuperficieDelTramo.cs
TramosDbContextModelSnapshot.cs
[rc=0]

### 6. Compuerta otra vez (en verde)
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
No changes have been made to the model since the last migration.
[rc=0]

### 7. Leer la migración antes de aplicarla: el código y su SQL
$ cat src/EJ-N2.8.Tramos.Infrastructure/Persistence/Migrations/*_SuperficieDelTramo.cs
﻿using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SuperficieDelTramo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Superficie",
                table: "Tramos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Tramos_Superficie",
                table: "Tramos",
                sql: "\"Superficie\" IN (1, 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Tramos_Superficie",
                table: "Tramos");

            migrationBuilder.DropColumn(
                name: "Superficie",
                table: "Tramos");
        }
    }
}
[rc=0]
$ dotnet ef migrations script Inicial SuperficieDelTramo --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
START TRANSACTION;
ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;

ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');

COMMIT;


[rc=0]

### 8. La base con la primera migración: dotnet ef database update Inicial
$ dotnet ef database update Inicial --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (30ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (6ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Applying migration '20261209095231_Inicial'.
Applying migration '20261209095231_Inicial'.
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
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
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
      VALUES ('20261209095231_Inicial', '10.0.12');
Done.
[rc=0]

### 9. Los datos que ya estaban: zonas, rutas y dos tramos, sin superficie (conjunto de ejemplo del caso)
$ docker exec -i tramos-pg psql -U postgres -d tramos -c "INSERT INTO \"Zonas\" VALUES (1, 'Zona Norte'), (2, 'Zona Sur'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1), ('RN9998', 'Ruta del puerto', 1), ('RH0001', 'Ruta del sur', 2); INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\") VALUES (gen_random_uuid(), 'RN99990020', 0, 12.5, 'RN9999'), (gen_random_uuid(), 'RN99990030', 12.5, 20, 'RN9999');"
INSERT 0 2
INSERT 0 3
INSERT 0 2
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "Codigo", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY 1'
   Codigo   | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+--------------------+---------------------+------------
 RN99990020 |              0.000 |              12.500 | RN9999
 RN99990030 |             12.500 |              20.000 | RN9999
(2 rows)

[rc=0]

### 10. Qué le falta a esta base
$ dotnet ef migrations list --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (23ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209095231_Inicial
20261209095239_SuperficieDelTramo (Pending)
[rc=0]

### 11. Falla provocada: aplicar SuperficieDelTramo tal como la generó la herramienta
$ dotnet ef database update --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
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
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209095239_SuperficieDelTramo'.
Applying migration '20261209095239_SuperficieDelTramo'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
fail: Microsoft.EntityFrameworkCore.Database.Command[20102]
      Failed executing DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
Failed executing DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
Npgsql.PostgresException (0x80004005): 23514: check constraint "CK_Tramos_Superficie" of relation "Tramos" is violated by some row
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
    SqlState: 23514
    MessageText: check constraint "CK_Tramos_Superficie" of relation "Tramos" is violated by some row
    SchemaName: public
    TableName: Tramos
    ConstraintName: CK_Tramos_Superficie
    File: tablecmds.c
    Line: 6529
    Routine: ATRewriteTable
23514: check constraint "CK_Tramos_Superficie" of relation "Tramos" is violated by some row
[rc=1]

### 12. Después de la falla: la base quedó como estaba
$ docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory"'
      MigrationId       | ProductVersion 
------------------------+----------------
 20261209095231_Inicial | 10.0.12
(1 row)

[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos -c '\d "Tramos"'
                            Table "public.Tramos"
       Column        |         Type          | Collation | Nullable | Default 
---------------------+-----------------------+-----------+----------+---------
 Id                  | uuid                  |           | not null | 
 Codigo              | character varying(10) |           |          | 
 ProgresivaOrigenKm  | numeric(9,3)          |           | not null | 
 ProgresivaDestinoKm | numeric(9,3)          |           | not null | 
 RutaCodigo          | character varying(6)  |           |          | 
Indexes:
    "PK_Tramos" PRIMARY KEY, btree ("Id")
    "IX_Tramos_Codigo" UNIQUE, btree ("Codigo")
    "IX_Tramos_RutaCodigo" btree ("RutaCodigo")
Foreign-key constraints:
    "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT

[rc=0]

### 13. La corrección: la migración se edita (la instantánea no). diff de la migración
--- a/20261209095239_SuperficieDelTramo.cs
+++ b/20261209095239_SuperficieDelTramo.cs
@@ -17,6 +17,16 @@
                 nullable: false,
                 defaultValue: 0);
 
+            // Editado a mano, después de generarla. La columna nueva es obligatoria y la tabla ya tiene tramos:
+            // la herramienta les pone 0 (defaultValue), y la restricción de catálogo, que sólo admite 1 y 2,
+            // rechaza la migración entera. La superficie de cada tramo que ya estaba la da el dueño del dato;
+            // aquí, el conjunto de ejemplo del caso de estudio (ILUSTRATIVO). Un tramo que no esté en la lista
+            // sigue en 0, y la migración falla: la base no acepta un tramo sin superficie.
+            migrationBuilder.Sql("""
+                UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
+                UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
+                """);
+
             migrationBuilder.AddCheckConstraint(
                 name: "CK_Tramos_Superficie",
                 table: "Tramos",
$ dotnet ef migrations script Inicial SuperficieDelTramo --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
START TRANSACTION;
ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;

UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';

ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');

COMMIT;


[rc=0]

### 14. Aplicar la migración corregida
$ dotnet ef database update --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (12ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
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
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209095239_SuperficieDelTramo'.
Applying migration '20261209095239_SuperficieDelTramo'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
      UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');
Done.
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm" FROM "Tramos" ORDER BY 1'
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm 
------------+------------+--------------------+---------------------
 RN99990020 |          1 |              0.000 |              12.500
 RN99990030 |          2 |             12.500 |              20.000
(2 rows)

[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos -c 'SELECT "MigrationId", "ProductVersion" FROM "__EFMigrationsHistory" ORDER BY 1'
            MigrationId            | ProductVersion 
-----------------------------------+----------------
 20261209095231_Inicial            | 10.0.12
 20261209095239_SuperficieDelTramo | 10.0.12
(2 rows)

[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos -c '\d "Tramos"'
                            Table "public.Tramos"
       Column        |         Type          | Collation | Nullable | Default 
---------------------+-----------------------+-----------+----------+---------
 Id                  | uuid                  |           | not null | 
 Codigo              | character varying(10) |           |          | 
 ProgresivaOrigenKm  | numeric(9,3)          |           | not null | 
 ProgresivaDestinoKm | numeric(9,3)          |           | not null | 
 RutaCodigo          | character varying(6)  |           |          | 
 Superficie          | integer               |           | not null | 0
Indexes:
    "PK_Tramos" PRIMARY KEY, btree ("Id")
    "IX_Tramos_Codigo" UNIQUE, btree ("Codigo")
    "IX_Tramos_RutaCodigo" btree ("RutaCodigo")
Check constraints:
    "CK_Tramos_Superficie" CHECK ("Superficie" = ANY (ARRAY[1, 2]))
Foreign-key constraints:
    "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT

[rc=0]

### 15. Otra vez: no hay nada que aplicar, y ningún cambio del modelo quedó sin migrar
$ dotnet ef database update --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (14ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI
Build started...
Build succeeded.
No changes have been made to the model since the last migration.
[rc=0]

### 16. El script idempotente: todas las migraciones, cada una con su condición
$ dotnet ef migrations script --idempotent --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI -o idempotente.sql && cat idempotente.sql
Build started...
Build succeeded.
﻿CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE TABLE "Zonas" (
        "Id" integer NOT NULL,
        "Nombre" character varying(60) NOT NULL,
        CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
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
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE TABLE "Tramos" (
        "Id" uuid NOT NULL,
        "Codigo" character varying(10),
        "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
        "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
        "RutaCodigo" character varying(6),
        CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095231_Inicial') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209095231_Inicial', '10.0.12');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095239_SuperficieDelTramo') THEN
    ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095239_SuperficieDelTramo') THEN
    UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
    UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095239_SuperficieDelTramo') THEN
    ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261209095239_SuperficieDelTramo') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');
    END IF;
END $EF$;
COMMIT;

[rc=0]

### 17. El script, aplicado con psql a otra base que tiene sólo Inicial y los mismos datos
$ dotnet ef database update Inicial --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI --connection "Host=localhost;Port=5432;Database=tramos_script;Username=postgres;Password=guias"
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos_script' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos_script' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (27ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos_script;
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
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209095231_Inicial'.
Applying migration '20261209095231_Inicial'.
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
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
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
      VALUES ('20261209095231_Inicial', '10.0.12');
Done.
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos_script -c "INSERT INTO \"Zonas\" VALUES (1, 'Zona Norte'); INSERT INTO \"Rutas\" (\"Codigo\", \"Nombre\", \"ZonaId\") VALUES ('RN9999', 'Ruta de ejemplo', 1); INSERT INTO \"Tramos\" (\"Id\", \"Codigo\", \"ProgresivaOrigenKm\", \"ProgresivaDestinoKm\", \"RutaCodigo\") VALUES (gen_random_uuid(), 'RN99990020', 0, 12.5, 'RN9999'), (gen_random_uuid(), 'RN99990030', 12.5, 20, 'RN9999');"
INSERT 0 1
INSERT 0 1
INSERT 0 2
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos_script -v ON_ERROR_STOP=1 < Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/idempotente.sql
NOTICE:  relation "__EFMigrationsHistory" already exists, skipping
CREATE TABLE
START TRANSACTION
DO
DO
DO
DO
DO
DO
DO
DO
COMMIT
START TRANSACTION
DO
DO
DO
DO
COMMIT
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos_script -c 'SELECT "MigrationId" FROM "__EFMigrationsHistory" ORDER BY 1' -c 'SELECT "Codigo", "Superficie" FROM "Tramos" ORDER BY 1'
            MigrationId            
-----------------------------------
 20261209095231_Inicial
 20261209095239_SuperficieDelTramo
(2 rows)

   Codigo   | Superficie 
------------+------------
 RN99990020 |          1
 RN99990030 |          2
(2 rows)

[rc=0]

### 18. El mismo script, una segunda vez: no cambia nada
$ docker exec -i tramos-pg psql -U postgres -d tramos_script -v ON_ERROR_STOP=1 < Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/idempotente.sql
NOTICE:  relation "__EFMigrationsHistory" already exists, skipping
CREATE TABLE
START TRANSACTION
DO
DO
DO
DO
DO
DO
DO
DO
COMMIT
START TRANSACTION
DO
DO
DO
DO
COMMIT
[rc=0]
$ docker exec -i tramos-pg psql -U postgres -d tramos_script -c 'SELECT count(*) AS migraciones FROM "__EFMigrationsHistory"' -c 'SELECT "Codigo", "Superficie" FROM "Tramos" ORDER BY 1'
 migraciones 
-------------
           2
(1 row)

   Codigo   | Superficie 
------------+------------
 RN99990020 |          1
 RN99990030 |          2
(2 rows)

[rc=0]

### 19. El bundle: un ejecutable que aplica las migraciones
$ dotnet ef migrations bundle --project src/EJ-N2.8.Tramos.Infrastructure --startup-project src/EJ-N2.8.Tramos.WebAPI -o efbundle --force
Build started...
Build succeeded.
Building bundle...
Done. Migrations Bundle: /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/efbundle
Don't forget to copy appsettings.json alongside your bundle if you need it to apply migrations.
[rc=0]
$ ./efbundle --help
Entity Framework Core Migrations Bundle 10.0.12

Usage: efbundle [arguments] [options] [[--] <arg>...]]

Arguments:
  <MIGRATION>  The target migration. If '0', all migrations will be reverted. Defaults to the last migration.

Options:
  --connection <CONNECTION>  The connection string to the database. Defaults to the one specified in AddDbContext or OnConfiguring.
  --version                  Show version information
  -h|--help                  Show help information
  -v|--verbose               Show verbose output.
  --no-color                 Don't colorize output.
  --prefix-output            Prefix output with level.
[rc=0]
$ ./efbundle --connection "Host=localhost;Port=5432;Database=tramos_bundle;Username=postgres;Password=guias"
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos_bundle' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos_bundle' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (29ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos_bundle;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
      Applying migration '20261209095231_Inicial'.
Applying migration '20261209095231_Inicial'.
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
          "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
          "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
          "RutaCodigo" character varying(6),
          CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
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
      VALUES ('20261209095231_Inicial', '10.0.12');
info: Microsoft.EntityFrameworkCore.Migrations[20402]
      Applying migration '20261209095239_SuperficieDelTramo'.
Applying migration '20261209095239_SuperficieDelTramo'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Migrations[20411]
      Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
      UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');
Done.
[rc=0]
$ ./efbundle --connection "Host=localhost;Port=5432;Database=tramos_bundle;Username=postgres;Password=guias"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (9ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
$ rm -f efbundle idempotente.sql
[rc=0]

### 20. Las pruebas de la migración, con su salida
$ dotnet test tests/EJ-N2.8.Tramos.Infrastructure.Tests --filter "FullyQualifiedName~MigracionAditiva|FullyQualifiedName~MigracionSinBase" --logger "console;verbosity=detailed"
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Domain/EJ-N2.8.Tramos.Domain.csproj (in 73 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Application/EJ-N2.8.Tramos.Application.csproj (in 78 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Infrastructure/EJ-N2.8.Tramos.Infrastructure.csproj (in 103 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/EJ-N2.8.Tramos.Infrastructure.Tests.csproj (in 115 ms).
  EJ-N2.8.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.8.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.8.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.8.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
Antes: aplicada 20261209095231_Inicial; pendientes: 20261209095239_SuperficieDelTramo
  RN99990020 · 0.000 a 12.500
  RN99990030 · 12.500 a 20.000

Migrar:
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
SQL> ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
SQL> UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
     UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
SQL> ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
     VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');

Después: aplicadas 20261209095231_Inicial, 20261209095239_SuperficieDelTramo
  RN99990020 · 0.000 a 12.500 · superficie 1
  RN99990030 · 12.500 a 20.000 · superficie 2

Tablas: Zonas, Rutas, Tramos
CK_Tramos_Superficie: "Superficie" IN (1, 2)

Migraciones del ensamblado: 20261209095231_Inicial, 20261209095239_SuperficieDelTramo

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Sobre_la_base_con_Inicial_y_dos_tramos_SuperficieDelTramo_suma_la_columna_sin_perder_filas [1 s]
  Standard Output Messages:
 Antes: aplicada 20261209095231_Inicial; pendientes: 20261209095239_SuperficieDelTramo
   RN99990020 · 0.000 a 12.500
   RN99990030 · 12.500 a 20.000
 
 Migrar:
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
 SQL> ALTER TABLE "Tramos" ADD "Superficie" integer NOT NULL DEFAULT 0;
 SQL> UPDATE "Tramos" SET "Superficie" = 1 WHERE "Codigo" = 'RN99990020';
      UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990030';
 SQL> ALTER TABLE "Tramos" ADD CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2));
 SQL> INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209095239_SuperficieDelTramo', '10.0.12');
 
 Después: aplicadas 20261209095231_Inicial, 20261209095239_SuperficieDelTramo
   RN99990020 · 0.000 a 12.500 · superficie 1
   RN99990030 · 12.500 a 20.000 · superficie 2


  Passed Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo [2 ms]
  Standard Output Messages:
 Tablas: Zonas, Rutas, Tramos
 CK_Tramos_Superficie: "Superficie" IN (1, 2)


  Passed El_modelo_no_tiene_cambios_sin_migrar [18 ms]
  Passed Las_migraciones_son_Inicial_y_despues_SuperficieDelTramo [1 ms]
  Standard Output Messages:
 Migraciones del ensamblado: 20261209095231_Inicial, 20261209095239_SuperficieDelTramo



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 1.9105 Seconds
[rc=0]

### 21. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.8-Migracion-Aditiva.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Domain.Tests/EJ-N2.8.Tramos.Domain.Tests.csproj (in 237 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Application.Tests/EJ-N2.8.Tramos.Application.Tests.csproj (in 237 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.WebAPI.Tests/EJ-N2.8.Tramos.WebAPI.Tests.csproj (in 29 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Panel/EJ-N2.8.Tramos.Panel.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.WebAPI/EJ-N2.8.Tramos.WebAPI.csproj (in 36 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Contracts/EJ-N2.8.Tramos.Contracts.csproj (in 3 ms).
  4 of 10 projects are up-to-date for restore.
  EJ-N2.8.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.8.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 21 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N2.8.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.8.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.8.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.8.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/src/EJ-N2.8.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.8.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N2.8.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N2.8.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 191 ms - Tramos.WebAPI.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.8-Migracion-Aditiva/tests/EJ-N2.8.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 19 ms - Tramos.Application.Tests.dll (net10.0)
[rc=0]
2026-12-09T09:54:25+00:00
```
