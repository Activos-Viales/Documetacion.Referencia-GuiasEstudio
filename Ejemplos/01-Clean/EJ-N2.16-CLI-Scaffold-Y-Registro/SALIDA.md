# EJ-N2.16 · Salida

Una corrida sobre la carpeta completa (pasos 1 a 13), y otra que repite el filtro del paso 12 (paso 14, del 2026-12-09, 10:03 a 10:11, hora de Argentina): la herramienta local, dos fallas por el proyecto equivocado, una migración vacía generada y quitada, la base creada con la CLI, el *scaffold* de esa base y su comparación con el modelo, la falla de regenerar sobre lo editado y el registro del SQL del alta.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:51:09 a 06:58:04 (hora de Argentina; 09:51:09 a 09:58:04 UTC, como la muestra el contenedor). De 06:51 a 06:57 el SDK esperó la base; los pasos 1 a 4 no la necesitan.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. La base, `postgis/postgis:18-3.7`; su registro de arranque dice `PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5)`. Digest de la base: `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído en el mismo equipo con `docker image inspect --format "{{index .RepoDigests 0}}" postgis/postgis:18-3.7`; la etiqueta apuntaba a esa imagen desde antes de la corrida (su última asignación es anterior); es el mismo que registró EJ-N2.7.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: los de EJ-N2.7 (en Infrastructure, `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; en la WebAPI, `Microsoft.EntityFrameworkCore.Design` 10.0.12; en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0). Ninguno nuevo. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-16-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-16-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-16-pg
```

- **En esta corrida** el orden fue el inverso (el SDK primero y la base en su red), con el mismo efecto: los dos contenedores comparten `localhost`. El SDK corrió con `HOME` en una carpeta propia, para guardar la caché de NuGet entre corridas.
- **Las dos bases:** `tramos`, la de la aplicación, de `dotnet ef` y del *scaffold* (variable `ConnectionStrings__Tramos`); `tramos_pruebas`, la de las pruebas (variable `ConnectionStrings__TramosPruebas`), que cada prueba con base borra y vuelve a crear. El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** sólo para el restore de NuGet y de la herramienta. **Volúmenes:** ninguno.
- **Las fallas provocadas:** las de los pasos 3 y 4 no cambian ningún archivo. La del paso 10 cambia el *scaffold*, que está en `/tmp/leida`, fuera del repositorio. La migración del paso 6 se genera y se quita en el mismo paso.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas. Los archivos generados empiezan con la marca BOM de UTF-8; aquí se muestran sin ella.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | El manifiesto, `dotnet tool restore`, `dotnet tool list --local` y `dotnet ef --version` | 0 | `dotnet-ef` 10.0.12, del manifiesto `/repo/.config/dotnet-tools.json`. El restore avisa que hay una 11.0.1 y no la instala |
| 2 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 3 | **Falla provocada:** `dotnet ef migrations list` sin `--project`, desde la carpeta de la solución | **1** | `No project was found. Change the current working directory or use the --project option.` |
| 4 | **Falla provocada:** `--project` Infrastructure, sin `--startup-project` | **1** | `Your startup project 'Tramos.Infrastructure' doesn't reference Microsoft.EntityFrameworkCore.Design.` La herramienta tomó como proyecto de inicio el mismo Infrastructure |
| 5 | `migrations list` con los dos proyectos; la base `tramos` todavía no existe | 0 | `20261209052518_Inicial (Pending)`, y antes una línea `fail:` por la conexión a una base que no existe |
| 6 | `has-pending-model-changes`; `migrations add SinCambios`; `migrations remove` | 0 | Sin cambios del modelo. La migración nueva sale con `Up` y `Down` vacíos; `remove` la borra y revierte la instantánea |
| 7 | `dotnet ef database update` y `migrations list` | 0 | `CREATE DATABASE tramos;`, la tabla del historial y `Inicial` aplicada; la lista ya no dice `(Pending)` |
| 8 | `dotnet ef dbcontext scaffold` de la base `tramos` | 0 | Cuatro archivos: `TramosLeidoContext` y `Ruta`, `Tramo` y `Zona` |
| 9 | El modelo del proyecto, para comparar | 0 | `TramoConfiguration.cs` y las propiedades públicas de `Tramo` |
| 10 | **Falla provocada:** una línea a mano en `Tramo.cs` del *scaffold*, una parte propia en `Tramo.Propio.cs`, y regenerar | **1**, 0 | Sin `--force`: `The following file(s) already exist…` y no escribe. Con `--force`: la línea a mano desaparece (`grep -c` da 0, rc 1); `Tramo.Propio.cs` queda igual |
| 11 | `dotnet test` sin base (`Category!=Base`) | 0 | 62 en verde: 36 en Domain, 8 en Application, 16 en Infrastructure y 2 en WebAPI |
| 12 | `dotnet test` de Infrastructure con la salida de cada prueba | 0 | 26 en verde. El filtro `FullyQualifiedName~Registro` no achicó la corrida: corrieron las 26 pruebas de Infrastructure (la causa, en el paso 14). Las cinco de `Registro/` están al final del paso |
| 13 | Estado final, `dotnet test` con base | 0 | 72 en verde: 36, 8, 26 y 2 |
| 14 | El filtro del paso 12, otra vez: con la carpeta y con el `.csproj` (con base), y con otros filtros (sin base) | 0 | `FullyQualifiedName~Registro` corre las 26 también con la ruta al `.csproj`. Achican a las 5 de `Registro/`: `FullyQualifiedName~Tests.Registro.` y `Name~Registro`; `FullyQualifiedName~RegistroDelAlta` deja 3. `ClassName~Registro` y `Namespace=…` no encuentran ninguna |

**Medido después de la corrida** (con `diff`, fuera del contenedor): `migrations remove` (paso 6) no dejó la instantánea igual que antes. Revirtió el modelo desde la migración anterior y escribió tres líneas de otra forma, equivalentes: `b.ToTable("Rutas", (string)null);` en lugar de `b.ToTable("Rutas");`, lo mismo con `Zonas`, y `b.ToTable("Tramos", null, t =>` en lugar de `b.ToTable("Tramos", t =>`. Las pruebas de los pasos 11 a 13 corrieron con esa instantánea (`El_modelo_no_tiene_cambios_sin_migrar` en verde). En la carpeta se repuso la instantánea de EJ-N2.7, sin cambios.

**El filtro** (paso 14): `FullyQualifiedName~Registro` elige las 26 pruebas, con la carpeta o con el `.csproj`, mientras que `FullyQualifiedName~Tests.Registro.`, con el punto del espacio de nombres, elige las 5 de `Registro/`. Que la palabra suelta coincida con la ruta del ensamblado (la carpeta del ejemplo termina en `-Y-Registro`) se deduce y no se probó: SIN VERIFICAR.

## Lo que sirve a quien escribe

- **La versión vive en el repositorio** (T-N2.8.1): `dotnet tool restore` instala la versión del manifiesto, aunque haya otra más nueva (paso 1: avisa de la 11.0.1 y deja la 10.0.12). `dotnet tool list --local` dice de qué manifiesto salió.
- **Dos proyectos, dos papeles:** `--project` es donde están el contexto y las migraciones (Infrastructure); `--startup-project` es el programa que la herramienta compila y arranca para leer el contexto configurado (la WebAPI, con `Design`). Sin ninguno, no encuentra proyecto (paso 3); sin el de inicio, usa el mismo Infrastructure y le falta `Design` (paso 4).
- **La migración es la diferencia contra la instantánea:** sin cambios en el modelo, `migrations add` genera una migración vacía (paso 6). `migrations remove` la quita porque no está aplicada: antes de borrarla mira la base (por eso la línea `fail:`, porque `tramos` todavía no existía). Después de `remove`, `git diff` puede mostrar la instantánea con diferencias de forma (arriba, «Medido después de la corrida»).
- **`database update` crea la base si no existe** (paso 7: `CREATE DATABASE tramos;`) y registra cada orden.
- **El *scaffold* comparado con el modelo** (T-N2.8.2), pasos 8 y 9:

| En el modelo del proyecto | En el *scaffold* de la misma base |
| --- | --- |
| `Codigo` es `CodigoDeTramo?`, con conversor que valida el formato | `string? Codigo`, con `HasMaxLength(10)`: sin conversor ni validación |
| `Superficie` es el enum `Superficie` | `int Superficie` |
| `CK_Tramos_Superficie` (la base la tiene: `CREATE TABLE "Tramos"` del paso 7) | no aparece en `TramosLeidoContext` |
| la ruta del tramo es una propiedad en la sombra, sin navegación | `string? RutaCodigo` y `Ruta? RutaCodigoNavigation`; en `Ruta`, `ICollection<Tramo> Tramos` |
| zona sin navegación a sus rutas | en `Zona`, `ICollection<Ruta> Ruta` (el nombre en singular lo eligió el *scaffold*) |
| propiedades con `private set` y `Crear` con las reglas | propiedades con `get; set;` públicas, clases `partial` |
| índices por convención | índices con su nombre de la base (`IX_Tramos_Codigo`, …) |

  Lo que la base no sabe (el objeto de valor, el enum, las reglas de `Crear`) no vuelve. Que el *scaffold* no traiga la restricción de la tabla es lo medido con EF Core 10.0.12 y Npgsql 10.0.3; la causa, SIN VERIFICAR. La tabla del historial de migraciones no aparece como clase.
- **Regenerar pisa lo editado** (paso 10): sin `--force`, la herramienta se niega y nombra los archivos; con `--force`, los reescribe y la línea a mano se pierde. Lo propio va en otro archivo de la clase parcial (`Tramo.Propio.cs`), que el *scaffold* no toca. `Tramo.Propio.cs` no se compiló: el *scaffold* quedó fuera de todo proyecto.
- **El SQL del alta** (T-N2.8.3), paso 12, la misma alta (`RN99990030`) de tres maneras:
  - `LogTo(…, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)`: las tres órdenes del alta (las dos preguntas del caso de uso, `SELECT EXISTS`, y el `INSERT INTO "Tramos"`), con los parámetros como `'?'`.
  - con `EnableSensitiveDataLogging()`: las mismas órdenes con los valores (`@p1='RN99990030'`, `@p4='RN9999'`, `@p5='2'`, el `Guid` del tramo).
  - sin `LogTo`, con el registro de la aplicación (`AddLogging` y `AddInfrastructure`, como en `Program.cs`): el contexto toma el registro del contenedor de dependencias. Categoría `Microsoft.EntityFrameworkCore.Database.Command`, evento 20101, el mismo SQL sin valores.
- **Los datos tampoco van en los errores:** dos zonas con el número 1 en el mismo contexto. Sin datos sensibles, `another instance with the same key value for {'Id'}` y la sugerencia de `EnableSensitiveDataLogging`; con ellos, `with the key value '{Id: 1}'`. Sin base.
- **Ruido de la imagen:** `An issue was encountered verifying workloads` (paso 1) sale del SDK y no cambia el resultado.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T09:51:09+00:00
### 1. La herramienta local, con su versión en el repositorio
$ cat ../../../.config/dotnet-tools.json
{
  "version": 1,
  "isRoot": true,
  "tools": {
    "dotnet-ef": {
      "version": "10.0.12",
      "commands": [
        "dotnet-ef"
      ],
      "rollForward": false
    }
  }
}
[rc=0]

$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]

$ dotnet tool list --local
Package Id      Version      Commands       Manifest                       
---------------------------------------------------------------------------
dotnet-ef       10.0.12      dotnet-ef      /repo/.config/dotnet-tools.json
[rc=0]

$ dotnet ef --version
Entity Framework Core .NET Command-line Tools
10.0.12
[rc=0]

### 2. La solución compila
$ dotnet build EJ-N2.16-CLI-Scaffold-Y-Registro.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:15.93
[rc=0]

### 3. Falla provocada: dotnet ef sin decir qué proyecto
$ dotnet ef migrations list --no-build
No project was found. Change the current working directory or use the --project option.
[rc=1]

### 4. Falla provocada: el proyecto de inicio es Infrastructure (no se dice --startup-project)
$ dotnet ef migrations list --project src/EJ-N2.16.Tramos.Infrastructure --no-build
Your startup project 'Tramos.Infrastructure' doesn't reference Microsoft.EntityFrameworkCore.Design. This package is required for the Entity Framework Core Tools to work. Ensure your startup project is correct, install the package, and try again.
[rc=1]

### 5. Con el proyecto correcto: la base todavía no existe
$ dotnet ef migrations list --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
[rc=0]

### 6. Una migración: el modelo no cambió, y la migración sale vacía
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

$ dotnet ef migrations add SinCambios --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]

$ ls src/EJ-N2.16.Tramos.Infrastructure/Persistence/Migrations
20261209052518_Inicial.Designer.cs
20261209052518_Inicial.cs
20261209095727_SinCambios.Designer.cs
20261209095727_SinCambios.cs
TramosDbContextModelSnapshot.cs
[rc=0]

$ cat src/EJ-N2.16.Tramos.Infrastructure/Persistence/Migrations/*_SinCambios.cs
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tramos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SinCambios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
[rc=0]

$ dotnet ef migrations remove --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
Removing migration '20261209095727_SinCambios'.
Reverting the model snapshot.
Done.
[rc=0]

$ ls src/EJ-N2.16.Tramos.Infrastructure/Persistence/Migrations
20261209052518_Inicial.Designer.cs
20261209052518_Inicial.cs
TramosDbContextModelSnapshot.cs
[rc=0]

### 7. La base, creada y migrada con la CLI
$ dotnet ef database update --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI
Build started...
Build succeeded.
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (30ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
Done.
[rc=0]

$ dotnet ef migrations list --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (17ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
[rc=0]

### 8. El scaffold: el modelo leído de la base
$ dotnet ef dbcontext scaffold "Name=ConnectionStrings:Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir /tmp/leida/Entidades --context-dir /tmp/leida --context TramosLeidoContext --namespace Leida --context-namespace Leida --no-onconfiguring --no-build
[rc=0]

$ find /tmp/leida -type f | sort
/tmp/leida/Entidades/Ruta.cs
/tmp/leida/Entidades/Tramo.cs
/tmp/leida/Entidades/Zona.cs
/tmp/leida/TramosLeidoContext.cs
[rc=0]

$ cat /tmp/leida/Entidades/Ruta.cs
using System;
using System.Collections.Generic;

namespace Leida;

public partial class Ruta
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int ZonaId { get; set; }

    public virtual ICollection<Tramo> Tramos { get; set; } = new List<Tramo>();

    public virtual Zona Zona { get; set; } = null!;
}
[rc=0]

$ cat /tmp/leida/Entidades/Tramo.cs
using System;
using System.Collections.Generic;

namespace Leida;

public partial class Tramo
{
    public Guid Id { get; set; }

    public string? Codigo { get; set; }

    public int Superficie { get; set; }

    public decimal ProgresivaOrigenKm { get; set; }

    public decimal ProgresivaDestinoKm { get; set; }

    public string? RutaCodigo { get; set; }

    public virtual Ruta? RutaCodigoNavigation { get; set; }
}
[rc=0]

$ cat /tmp/leida/Entidades/Zona.cs
using System;
using System.Collections.Generic;

namespace Leida;

public partial class Zona
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Ruta> Ruta { get; set; } = new List<Ruta>();
}
[rc=0]

$ cat /tmp/leida/TramosLeidoContext.cs
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Leida;

public partial class TramosLeidoContext : DbContext
{
    public TramosLeidoContext(DbContextOptions<TramosLeidoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ruta> Rutas { get; set; }

    public virtual DbSet<Tramo> Tramos { get; set; }

    public virtual DbSet<Zona> Zonas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ruta>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.HasIndex(e => e.ZonaId, "IX_Rutas_ZonaId");

            entity.Property(e => e.Codigo).HasMaxLength(6);
            entity.Property(e => e.Nombre).HasMaxLength(100);

            entity.HasOne(d => d.Zona).WithMany(p => p.Ruta)
                .HasForeignKey(d => d.ZonaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tramo>(entity =>
        {
            entity.HasIndex(e => e.Codigo, "IX_Tramos_Codigo").IsUnique();

            entity.HasIndex(e => e.RutaCodigo, "IX_Tramos_RutaCodigo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Codigo).HasMaxLength(10);
            entity.Property(e => e.ProgresivaDestinoKm).HasPrecision(9, 3);
            entity.Property(e => e.ProgresivaOrigenKm).HasPrecision(9, 3);
            entity.Property(e => e.RutaCodigo).HasMaxLength(6);

            entity.HasOne(d => d.RutaCodigoNavigation).WithMany(p => p.Tramos)
                .HasForeignKey(d => d.RutaCodigo)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Zona>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "IX_Zonas_Nombre").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
[rc=0]

### 9. El modelo del proyecto, para comparar: la configuración del tramo y la entidad
$ cat src/EJ-N2.16.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Configurations;

/// <summary>
/// Diccionario, fila «Tramo»: clave Id; Codigo de 10 caracteres, único y que puede faltar (tramo
/// incompleto); Superficie obligatoria; progresivas en km con tres decimales; pertenece a una ruta
/// (tramo → ruta). La clase Tramo no cambia por nada de esto: el mapeo vive aquí, en Infrastructure.
/// </summary>
public class TramoConfiguration : IEntityTypeConfiguration<Tramo>
{
    /// <summary>
    /// La clave foránea hacia la ruta. Tramo no tiene esa propiedad: es una propiedad «en la
    /// sombra» (shadow), que existe en el modelo y no en la clase. Su valor sale del código.
    /// </summary>
    public const string RutaCodigo = "RutaCodigo";

    public void Configure(EntityTypeBuilder<Tramo> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever(); // lo genera Tramo.Crear

        // CodigoDeTramo es un objeto de valor: se guarda su texto y se reconstruye con Crear,
        // que vuelve a comprobar el formato. Si el valor es nulo (tramo incompleto), queda nulo.
        builder.Property(t => t.Codigo)
            .HasConversion(
                codigo => codigo!.Valor,
                valor => CodigoDeTramo.Crear(valor))
            .HasMaxLength(10)
            .IsRequired(false);

        // Dos tramos no comparten código. El caso de uso ya lo controla (el alta); el índice
        // único es la segunda defensa, la que vale también para lo que llega desde QGIS.
        builder.HasIndex(t => t.Codigo).IsUnique();

        // Obligatoria, y sólo con los valores del catálogo. La restricción vive en la tabla: también la
        // cumple una fila que llega por fuera de la aplicación (QGIS). El texto entre comillas es el
        // nombre de la columna en PostgreSQL.
        builder.Property(t => t.Superficie).IsRequired();
        var superficies = string.Join(", ", Enum.GetValues<Superficie>().Select(s => (int)s));
        builder.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_Tramos_Superficie", $"\"Superficie\" IN ({superficies})"));

        builder.Property(t => t.ProgresivaOrigenKm).HasPrecision(9, 3);
        builder.Property(t => t.ProgresivaDestinoKm).HasPrecision(9, 3);

        // tramo → ruta. Puede faltar mientras el tramo esté incompleto.
        builder.Property<string?>(RutaCodigo).HasMaxLength(Ruta.LargoDelCodigo);
        builder.HasOne<Ruta>()
            .WithMany()
            .HasForeignKey(RutaCodigo)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
[rc=0]

$ grep -n 'public ' src/EJ-N2.16.Tramos.Domain/Tramo.cs
7:public class Tramo
9:    public Guid Id { get; private set; }
16:    public CodigoDeTramo? Codigo { get; private set; }
18:    public Superficie Superficie { get; private set; }
21:    public decimal ProgresivaOrigenKm { get; private set; }
24:    public decimal ProgresivaDestinoKm { get; private set; }
26:    public decimal LongitudKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
28:    public bool EstaIncompleto => Codigo is null;
34:    public const decimal ProgresivaMaximaKm = 999_999.999m;
37:    public const int DecimalesDeLaProgresiva = 3;
46:    public static Tramo Crear(
[rc=0]

### 10. Falla provocada: regenerar el scaffold sobre una clase editada
$ echo '    // nota a mano: el tramo lo dibuja QGIS' >> /tmp/leida/Entidades/Tramo.cs
[rc=0]

$ printf 'namespace Leida;\n\n// Lo propio va en otra parte de la clase parcial: el scaffold no la toca.\npublic partial class Tramo\n{\n    public decimal LargoKm => ProgresivaDestinoKm - ProgresivaOrigenKm;\n}\n' > /tmp/leida/Entidades/Tramo.Propio.cs
[rc=0]

$ tail -n 3 /tmp/leida/Entidades/Tramo.cs
    public virtual Ruta? RutaCodigoNavigation { get; set; }
}
    // nota a mano: el tramo lo dibuja QGIS
[rc=0]

$ dotnet ef dbcontext scaffold "Name=ConnectionStrings:Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir /tmp/leida/Entidades --context-dir /tmp/leida --context TramosLeidoContext --namespace Leida --context-namespace Leida --no-onconfiguring --no-build
The following file(s) already exist in directory '/tmp/leida/Entidades': ../TramosLeidoContext.cs,Ruta.cs,Tramo.cs,Zona.cs. Use the Force flag to overwrite these files.
[rc=1]

$ dotnet ef dbcontext scaffold "Name=ConnectionStrings:Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.16.Tramos.Infrastructure --startup-project src/EJ-N2.16.Tramos.WebAPI --output-dir /tmp/leida/Entidades --context-dir /tmp/leida --context TramosLeidoContext --namespace Leida --context-namespace Leida --no-onconfiguring --no-build --force
[rc=0]

$ grep -c 'nota a mano' /tmp/leida/Entidades/Tramo.cs
0
[rc=1]

$ cat /tmp/leida/Entidades/Tramo.Propio.cs
namespace Leida;

// Lo propio va en otra parte de la clase parcial: el scaffold no la toca.
public partial class Tramo
{
    public decimal LargoKm => ProgresivaDestinoKm - ProgresivaOrigenKm;
}
[rc=0]

### 11. Las pruebas que no piden base
$ dotnet test EJ-N2.16-CLI-Scaffold-Y-Registro.slnx --filter "Category!=Base" -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 29 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 27 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 572 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 12. El registro del SQL: el alta con LogTo, con datos sensibles y con el registro de la aplicación (salida de cada prueba)
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~Registro" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 26 of 26 NUnit test cases using Current Discovery mode, Non-Explicit run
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


SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990030'
SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
     @p0 = aa6e1636-8c36-4653-965a-a39d5857b379
     @p1 = 'RN99990030'
     @p2 = 20
     @p3 = 12.5
     @p4 = 'RN9999'
     @p5 = 2
Tramo RN99990030, estado después del alta: Unchanged; RutaCodigo = RN9999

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
Migraciones pendientes: 20261209052518_Inicial
SQL (falló)> INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p0, @p1);
     @p0 = 1
     @p1 = 'Zona Norte'
DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
La base respondió SqlState 42P01: relation "Zonas" does not exist

SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
     VALUES (@p0, @p1, @p2, 20, 25, 'RN9999')
     @p0 = 48fa3473-33dc-4548-b58f-c4e8d81b8031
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
SQL> SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Aplicadas: 20261209052518_Inicial

Lo que quedó en la base (pg_constraint e índices):
  "Rutas" · FK_Rutas_Zonas_ZonaId · FOREIGN KEY ("ZonaId") REFERENCES "Zonas"("Id") ON DELETE RESTRICT
  "Rutas" · PK_Rutas · PRIMARY KEY ("Codigo")
  "Rutas" · Rutas_Codigo_not_null · NOT NULL "Codigo"
  "Rutas" · Rutas_Nombre_not_null · NOT NULL "Nombre"
  "Rutas" · Rutas_ZonaId_not_null · NOT NULL "ZonaId"
  "Tramos" · CK_Tramos_Superficie · CHECK (("Superficie" = ANY (ARRAY[1, 2])))
  "Tramos" · FK_Tramos_Rutas_RutaCodigo · FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT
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
  Rutas · IX_Rutas_ZonaId
  Rutas · PK_Rutas
  Tramos · IX_Tramos_Codigo
  Tramos · IX_Tramos_RutaCodigo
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
Aplicadas: 20261209052518_Inicial

Tablas: Zonas, Rutas, Tramos
CK_Tramos_Superficie: "Superficie" IN (1, 2)

Migraciones del ensamblado: 20261209052518_Inicial

  Passed El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [159 ms]
  Standard Output Messages:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9999'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990030'
 SQL> INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
      @p0 = aa6e1636-8c36-4653-965a-a39d5857b379
      @p1 = 'RN99990030'
      @p2 = 20
      @p3 = 12.5
      @p4 = 'RN9999'
      @p5 = 2
 Tramo RN99990030, estado después del alta: Unchanged; RutaCodigo = RN9999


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


  Passed Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [104 ms]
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


  Passed Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [49 ms]
  Standard Output Messages:
 SQL (falló)> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Migraciones pendientes: 20261209052518_Inicial
 SQL (falló)> INSERT INTO "Zonas" ("Id", "Nombre")
      VALUES (@p0, @p1);
      @p0 = 1
      @p1 = 'Zona Norte'
 DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details.
 La base respondió SqlState 42P01: relation "Zonas" does not exist


  Passed Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [63 ms]
  Standard Output Messages:
 SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
      VALUES (@p0, @p1, @p2, 20, 25, 'RN9999')
      @p0 = 48fa3473-33dc-4548-b58f-c4e8d81b8031
      @p1 = 'RN99990040'
      @p2 = 9
 Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie: new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
 Superficie 2: entró (1 fila)


  Passed Migrar_crea_la_base_le_aplica_Inicial_y_una_segunda_vez_no_aplica_nada [82 ms]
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
 SQL> SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
 Aplicadas: 20261209052518_Inicial
 
 Lo que quedó en la base (pg_constraint e índices):
   "Rutas" · FK_Rutas_Zonas_ZonaId · FOREIGN KEY ("ZonaId") REFERENCES "Zonas"("Id") ON DELETE RESTRICT
   "Rutas" · PK_Rutas · PRIMARY KEY ("Codigo")
   "Rutas" · Rutas_Codigo_not_null · NOT NULL "Codigo"
   "Rutas" · Rutas_Nombre_not_null · NOT NULL "Nombre"
   "Rutas" · Rutas_ZonaId_not_null · NOT NULL "ZonaId"
   "Tramos" · CK_Tramos_Superficie · CHECK (("Superficie" = ANY (ARRAY[1, 2])))
   "Tramos" · FK_Tramos_Rutas_RutaCodigo · FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT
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
   Rutas · IX_Rutas_ZonaId
   Rutas · PK_Rutas
   Tramos · IX_Tramos_Codigo
   Tramos · IX_Tramos_RutaCodigo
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
 Aplicadas: 20261209052518_Inicial


  Passed Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo [2 ms]
  Standard Output Messages:
 Tablas: Zonas, Rutas, Tramos
 CK_Tramos_Superficie: "Superficie" IN (1, 2)


  Passed El_modelo_no_tiene_cambios_sin_migrar [2 ms]
  Passed La_unica_migracion_es_Inicial [< 1 ms]
  Standard Output Messages:
 Migraciones del ensamblado: 20261209052518_Inicial


Model: 
  EntityType: Ruta
    Properties: 
      Codigo (no field, string) Required PK AfterSave:Throw MaxLength(6)
      Nombre (no field, string) Required MaxLength(100)
      ZonaId (no field, int) Required FK
    Keys: 
      Codigo PK
    Foreign keys: 
      Ruta {'ZonaId'} -> Zona {'Id'} Required Restrict
  EntityType: Tramo
    Properties: 
      Id (no field, Guid) Required PK AfterSave:Throw
      Codigo (no field, CodigoDeTramo) Index MaxLength(10)
      ProgresivaDestinoKm (no field, decimal) Required
      ProgresivaOrigenKm (no field, decimal) Required
      RutaCodigo (no field, string) Shadow FK MaxLength(6)
      Superficie (no field, Superficie) Required
    Keys: 
      Id PK
    Foreign keys: 
      Tramo {'RutaCodigo'} -> Ruta {'Codigo'} Restrict
    Indexes: 
      Codigo Unique
  EntityType: Zona
    Properties: 
      Id (no field, int) Required PK AfterSave:Throw
      Nombre (no field, string) Required Index MaxLength(60)
    Keys: 
      Id PK
    Indexes: 
      Nombre Unique

No database provider has been configured for this DbContext. A provider can be configured by overriding the 'DbContext.OnConfiguring' method or by using 'AddDbContext' on the application service provider. If 'AddDbContext' is used, then also ensure that your DbContext type accepts a DbContextOptions<TContext> object in its constructor and passes it to the base constructor for DbContext.

  Passed Cada_entidad_tiene_su_clave [< 1 ms]
  Passed El_codigo_del_tramo_es_unico_admite_nulo_y_se_guarda_como_texto_de_10 [< 1 ms]
  Passed El_modelo_completo_como_lo_describe_EF [3 ms]
  Standard Output Messages:
 Model: 
   EntityType: Ruta
     Properties: 
       Codigo (no field, string) Required PK AfterSave:Throw MaxLength(6)
       Nombre (no field, string) Required MaxLength(100)
       ZonaId (no field, int) Required FK
     Keys: 
       Codigo PK
     Foreign keys: 
       Ruta {'ZonaId'} -> Zona {'Id'} Required Restrict
   EntityType: Tramo
     Properties: 
       Id (no field, Guid) Required PK AfterSave:Throw
       Codigo (no field, CodigoDeTramo) Index MaxLength(10)
       ProgresivaDestinoKm (no field, decimal) Required
       ProgresivaOrigenKm (no field, decimal) Required
       RutaCodigo (no field, string) Shadow FK MaxLength(6)
       Superficie (no field, Superficie) Required
     Keys: 
       Id PK
     Foreign keys: 
       Tramo {'RutaCodigo'} -> Ruta {'Codigo'} Restrict
     Indexes: 
       Codigo Unique
   EntityType: Zona
     Properties: 
       Id (no field, int) Required PK AfterSave:Throw
       Nombre (no field, string) Required Index MaxLength(60)
     Keys: 
       Id PK
     Indexes: 
       Nombre Unique


  Passed El_nombre_de_la_zona_es_obligatorio_y_unico [< 1 ms]
  Passed El_numero_de_zona_y_el_codigo_de_ruta_no_los_genera_la_base [< 1 ms]
  Passed El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene [< 1 ms]
  Passed La_ruta_pertenece_a_una_zona_y_la_zona_es_obligatoria [< 1 ms]
  Passed Salen_tres_entidades_del_diccionario [< 1 ms]
  Passed Sin_proveedor_el_contexto_no_arma_su_modelo [1 ms]
  Standard Output Messages:
 No database provider has been configured for this DbContext. A provider can be configured by overriding the 'DbContext.OnConfiguring' method or by using 'AddDbContext' on the application service provider. If 'AddDbContext' is used, then also ensure that your DbContext type accepts a DbContextOptions<TContext> object in its constructor and passes it to the base constructor for DbContext.


Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections

InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the key value '{Id: 1}' is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached.

InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the same key value for {'Id'} is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached. Consider using 'DbContextOptionsBuilder.EnableSensitiveDataLogging' to see the conflicting key values.

Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='?'], CommandType='Text', CommandTimeout='30']
SELECT EXISTS (
    SELECT 1
    FROM "Rutas" AS r
    WHERE r."Codigo" = @codigoDeRuta)
Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
SELECT EXISTS (
    SELECT 1
    FROM "Tramos" AS t
    WHERE t."Codigo" = @codigo)
Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

info: 12/09/2026 09:57:58.185 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='RN9999'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
info: 12/09/2026 09:57:58.189 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (1ms) [Parameters=[@codigo='RN99990030'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: 12/09/2026 09:57:58.200 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (1ms) [Parameters=[@p0='b7d45504-632a-488d-b1e6-e3d9a63ee377', @p1='RN99990030', @p2='20', @p3='12.5', @p4='RN9999', @p5='2'], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

info: 12/09/2026 09:57:58.255 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
info: 12/09/2026 09:57:58.260 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (5ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
info: 12/09/2026 09:57:58.262 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
      Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Zona_ruta_y_tramo_estan_en_Domain_y_Domain_no_referencia_EF_Core [< 1 ms]
  Standard Output Messages:
 Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections


  Passed Infrastructure_solo_depende_de_Application_y_Domain [1 ms]
  Passed Con_datos_sensibles_el_error_muestra_el_valor_que_choco [24 ms]
  Standard Output Messages:
 InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the key value '{Id: 1}' is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached.


  Passed Sin_datos_sensibles_el_error_nombra_la_clave_pero_no_su_valor [< 1 ms]
  Standard Output Messages:
 InvalidOperationException: The instance of entity type 'Zona' cannot be tracked because another instance with the same key value for {'Id'} is already being tracked. When attaching existing entities, ensure that only one entity instance with a given key value is attached. Consider using 'DbContextOptionsBuilder.EnableSensitiveDataLogging' to see the conflicting key values.


  Passed El_registro_de_la_aplicacion_recibe_el_mismo_SQL_sin_LogTo [103 ms]
  Standard Output Messages:
 Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='?'], CommandType='Text', CommandTimeout='30']
 SELECT EXISTS (
     SELECT 1
     FROM "Rutas" AS r
     WHERE r."Codigo" = @codigoDeRuta)
 Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (1ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
 SELECT EXISTS (
     SELECT 1
     FROM "Tramos" AS t
     WHERE t."Codigo" = @codigo)
 Information: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
 INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
 VALUES (@p0, @p1, @p2, @p3, @p4, @p5);


  Passed LogTo_con_EnableSensitiveDataLogging_muestra_tambien_los_valores [129 ms]
  Standard Output Messages:
 info: 12/09/2026 09:57:58.185 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='RN9999'], CommandType='Text', CommandTimeout='30']
       SELECT EXISTS (
           SELECT 1
           FROM "Rutas" AS r
           WHERE r."Codigo" = @codigoDeRuta)
 info: 12/09/2026 09:57:58.189 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@codigo='RN99990030'], CommandType='Text', CommandTimeout='30']
       SELECT EXISTS (
           SELECT 1
           FROM "Tramos" AS t
           WHERE t."Codigo" = @codigo)
 info: 12/09/2026 09:57:58.200 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@p0='b7d45504-632a-488d-b1e6-e3d9a63ee377', @p1='RN99990030', @p2='20', @p3='12.5', @p4='RN9999', @p5='2'], CommandType='Text', CommandTimeout='30']
       INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
       VALUES (@p0, @p1, @p2, @p3, @p4, @p5);


  Passed LogTo_muestra_el_SQL_del_alta_sin_los_valores [61 ms]
  Standard Output Messages:
 info: 12/09/2026 09:57:58.255 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@codigoDeRuta='?'], CommandType='Text', CommandTimeout='30']
       SELECT EXISTS (
           SELECT 1
           FROM "Rutas" AS r
           WHERE r."Codigo" = @codigoDeRuta)
 info: 12/09/2026 09:57:58.260 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (5ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
       SELECT EXISTS (
           SELECT 1
           FROM "Tramos" AS t
           WHERE t."Codigo" = @codigo)
 info: 12/09/2026 09:57:58.262 RelationalEventId.CommandExecuted[20101] (Microsoft.EntityFrameworkCore.Database.Command) 
       Executed DbCommand (1ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
       INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
       VALUES (@p0, @p1, @p2, @p3, @p4, @p5);



Test Run Successful.
Total tests: 26
     Passed: 26
 Total time: 2.6720 Seconds
[rc=0]

### 13. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.16-CLI-Scaffold-Y-Registro.slnx --no-build -v q
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 23 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 19 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 499 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T09:58:04+00:00
```

### 14. El filtro del paso 12, otra vez

Con base, la misma orden del paso 12 con la carpeta y con la ruta al `.csproj` (de la salida, sólo el descubrimiento y el resumen):

```text
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests --no-build --filter "FullyQualifiedName~Registro" 2>&1 | grep -E "discovered|Total tests|Passed:|Passed!|Failed!"
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~Registro" --logger "console;verbosity=detailed"
   NUnit3TestExecutor discovered 26 of 26 NUnit test cases using Current Discovery mode, Non-Explicit run
Total tests: 26
     Passed: 26
[rc=0]
```

Sin base (sin `ConnectionStrings__TramosPruebas`: las que piden base quedan ignoradas), con otros filtros:

```text
2026-12-09T13:10:31Z
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~Registro" 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
Passed!  - Failed:     0, Passed:    16, Skipped:    10, Total:    26, Duration: 695 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~Tests.Registro." 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
Passed!  - Failed:     0, Passed:     2, Skipped:     3, Total:     5, Duration: 558 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~RegistroDelAlta" 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
Skipped! - Failed:     0, Passed:     0, Skipped:     3, Total:     3, Duration: 21 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "ClassName~Registro" 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
No test matches the given testcase filter `ClassName~Registro` in /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "Namespace=Tramos.Infrastructure.Tests.Registro" 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
No test matches the given testcase filter `Namespace=Tramos.Infrastructure.Tests.Registro` in /repo/Ejemplos/01-Clean/EJ-N2.16-CLI-Scaffold-Y-Registro/tests/EJ-N2.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "Name~Registro" 2>&1 | grep -E "Passed!|Failed!|No test matches|Skipped!"
Passed!  - Failed:     0, Passed:     2, Skipped:     3, Total:     5, Duration: 517 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --list-tests 2>&1 | grep -c '^    '
26
[rc=0]
$ dotnet test tests/EJ-N2.16.Tramos.Infrastructure.Tests/EJ-N2.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~Registro" --logger "console;verbosity=normal" 2>&1 | grep -E '^\s+(Passed|Skipped|Failed) ' | sed -E 's/ \[.*//' | sort | uniq -c | sort -rn | head -40
      1   Skipped Migrar_crea_la_base_le_aplica_Inicial_y_una_segunda_vez_no_aplica_nada
      1   Skipped LogTo_muestra_el_SQL_del_alta_sin_los_valores
      1   Skipped LogTo_con_EnableSensitiveDataLogging_muestra_tambien_los_valores
      1   Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514
      1   Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01
      1   Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian
      1   Skipped El_registro_de_la_aplicacion_recibe_el_mismo_SQL_sin_LogTo
      1   Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir
      1   Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT
      1   Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE
      1   Passed Zona_ruta_y_tramo_estan_en_Domain_y_Domain_no_referencia_EF_Core
      1   Passed Sin_proveedor_el_contexto_no_arma_su_modelo
      1   Passed Sin_datos_sensibles_el_error_nombra_la_clave_pero_no_su_valor
      1   Passed Salen_tres_entidades_del_diccionario
      1   Passed La_unica_migracion_es_Inicial
      1   Passed La_ruta_pertenece_a_una_zona_y_la_zona_es_obligatoria
      1   Passed Infrastructure_solo_depende_de_Application_y_Domain
      1   Passed El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene
      1   Passed El_numero_de_zona_y_el_codigo_de_ruta_no_los_genera_la_base
      1   Passed El_nombre_de_la_zona_es_obligatorio_y_unico
      1   Passed El_modelo_no_tiene_cambios_sin_migrar
      1   Passed El_modelo_completo_como_lo_describe_EF
      1   Passed El_codigo_del_tramo_es_unico_admite_nulo_y_se_guarda_como_texto_de_10
      1   Passed Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo
      1   Passed Con_datos_sensibles_el_error_muestra_el_valor_que_choco
      1   Passed Cada_entidad_tiene_su_clave
[rc=0]
2026-12-09T13:10:43Z
```
