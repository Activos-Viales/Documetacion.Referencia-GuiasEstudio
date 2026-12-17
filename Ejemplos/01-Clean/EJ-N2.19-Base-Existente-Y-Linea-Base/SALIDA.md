# EJ-N2.19 · Salida

Una base que se hereda (dos tablas, un `CHECK`, dos índices, una vista, una función y un procedimiento, con tres tramos) recorre las tres estrategias: la base primero (el *scaffold* dentro del proyecto, regenerado con `--force` y, la segunda vez, a mano), el cambio a migraciones con una línea base anotada en la base existente, y la clase primero. Al final, la compuerta de los dos caminos: el esquema de la base heredada contra el de una base creada desde cero con `database update`, con `pg_dump -s` y `diff`.

## Qué se corrió

- **Fecha:** 2026-12-16, de 13:39:06 a 13:44:07 (hora de Argentina; 16:39:06 a 16:44:07 UTC; el SDK muestra la hora UTC). El SDK corrió dos veces: los pasos 0 a 8a (16:41:22 a 16:42:20 UTC) y los pasos 8c y 8d (16:42:55 a 16:43:55 UTC). Los pasos 1, 8b y 8e corrieron con `docker exec` en la base.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403; digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `postgis/postgis:18-3.7`, cuyo registro de arranque dice `PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5)` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, el mismo que registró EJ-N2.16). Los dos digests, leídos en el mismo equipo con `docker image inspect --format "{{index .RepoDigests 0}}"` al terminar.
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Relational` y `Microsoft.EntityFrameworkCore.Design` 10.0.12, y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3. Ninguno nuevo. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes `dotnet` se escriben adentro del segundo, y las de `docker exec`, afuera):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-19-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-19-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-19-pg
```

- **Desde dónde se corrió:** sobre una copia de la carpeta que empezó sólo con el `.slnx`, el `.csproj` y `sql/`. Lo que se escribe a mano (`Program.cs`, `FabricaDeDiseno.cs`, `Tramo.Propio.cs`, las propiedades de los pasos 3b y 7 y el bloque del paso 8) se copió de una carpeta aparte, montada en `/a-mano`, y dos guiones de `awk` (`agregar-antes.sh` y `reponer.sh`) insertaron los bloques; cada inserción se muestra con `diff -u`. La carpeta publicada es el estado final de esa copia, sin `bin/` ni `obj/`.
- **Las tres bases** viven en el mismo contenedor: `tramos`, la heredada (pasos 1 a 7); `tramos_nueva`, creada desde cero con la línea base sin reponer (paso 8a), y `tramos_nueva_2`, con la línea base repuesta (paso 8d). El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **La cadena del *scaffold*** sale de la variable de entorno (`"$ConnectionStrings__Tramos"`, que expande el *shell*): la clave no se escribe en la orden y, con `--no-onconfiguring`, tampoco queda en el código generado (paso 2: `grep -c "Password"` da 0). La forma `"Name=ConnectionStrings:Tramos"` de EJ-N2.16 se resuelve con la configuración de un programa con *host*; este proyecto de consola no tiene *host*, y esa forma no se probó aquí: SIN VERIFICAR. La de las bases nuevas (pasos 8a y 8d) sale de la misma variable: `"${ConnectionStrings__Tramos/Database=tramos;/Database=tramos_nueva;}"` le cambia sólo el nombre de la base al expandirla, y la clave tampoco se escribe en la orden. La corrida registrada escribió la cadena entera, con la clave del contenedor de prueba; expandida, la forma de la variable da la misma cadena, así que la salida es la misma.
- **`psql` y `pg_dump`** corren en la base, con `docker exec`. La imagen del SDK no trae `psql`: desde el SDK, los cambios de la base (pasos 3a, 3b y 6) los manda el programa del ejemplo (`dotnet run -- sql <archivo>`), con Npgsql, el archivo entero como una sola orden.
- **`pg_dump` 18.7** escribe una línea `\restrict` al principio y `\unrestrict` al final, con una clave al azar distinta en cada volcado; el `grep -v` de los pasos 8b y 8e las saca para que el `diff` compare sólo el esquema.
- **Dos intentos que no quedaron en la salida:** el primero de la corrida de los pasos 0 a 8a falló en el *scaffold* (`NETSDK1004: Assets file … not found`: el proyecto no se había restaurado); se sumó el `dotnet build` del paso 2, antes del *scaffold*, y la base no había cambiado (se comprobó: las mismas tablas y columnas). El primero de los pasos 8c y 8d escribió la reposición y compiló (eso es el paso 8c de abajo), y las tres órdenes `dotnet ef` siguientes dieron `Run "dotnet tool restore" to make the "dotnet-ef" command available.`: el SDK nuevo no tenía la herramienta; el paso 8d la restaura y las repite.
- **Red:** el SDK sale a internet sólo para el restore de NuGet y de la herramienta. **Volúmenes:** ninguno.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas. Los archivos generados empiezan con la marca BOM de UTF-8; aquí se muestran sin ella.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | La base existente, con `psql`: `CREATE DATABASE tramos`, `sql/base-existente.sql`, `\dt`, `\dv`, `\di`, `\df` y `\d tramos` | 0 | `rutas` y `tramos`; la vista `tramos_por_ruta`; cuatro índices; `km_de_ruta` (`func`) y `registrar_tramo` (`proc`); `ck_tramos_superficie` y `tramos_ruta_codigo_fkey`. Tres tramos, cargados con `CALL registrar_tramo` |
| 0 | `dotnet tool restore` y `dotnet ef --version` | 0 | `dotnet-ef` 10.0.12, del manifiesto. Avisa que hay una 11.0.1 y no la instala |
| 2 | **La base primero:** `dbcontext scaffold` dentro del proyecto (`Datos/`), con `--no-onconfiguring` | 0 | Cuatro archivos: `TramosContext`, `Ruta`, `Tramo` y `TramosPorRutum` (la vista, sin clave, con `ToView`). `#warning`: 0; `Password`: 0. Nada para la función, el procedimiento ni el `CHECK` (`grep`, rc 1). Compila (0 avisos) y lista los tres tramos |
| 3a | La base suma `ancho_m`; `scaffold` sin y con `--force` | **1**, 0 | Sin `--force`: `The following file(s) already exist…`. Con `--force`: `Tramo` gana `AnchoM` y el contexto su `HasPrecision(4, 1)`; `Tramo.Propio.cs` sigue y compila; lista los tres tramos |
| 3b | La base suma `observaciones`; la propiedad, a mano (`[Column]` y `[StringLength(200)]`) | 0 | Compila (0 avisos) y lista los tres tramos |
| 4 | `migrations add LineaBase` | 0 | `CreateTable` de `rutas` y `tramos` (con `ancho_m` y `observaciones`), la clave, la clave foránea y los dos índices con sus nombres. Sin `Sql(`: ni el `CHECK`, ni la vista, ni la función, ni el procedimiento. En la instantánea, la vista va con `ToView` |
| 5 | **Falla provocada:** `database update` contra la base existente | **1** | `LineaBase (Pending)`, y `42P07: relation "rutas" already exists` en el primer `CREATE TABLE` |
| 6 | **La línea base (forma B):** del `migrations script`, sólo la tabla del historial y el `INSERT` de `LineaBase`, aplicados a la base existente | 0 | `migrations list` ya no dice `(Pending)`; `has-pending-model-changes`: sin cambios; lista los tres tramos |
| 7 | **La clase primero:** `FechaRelevamiento` en `Tramo`, `migrations add SumaFechaDeRelevamiento` y `database update` | 0 | `AddColumn<DateOnly>` `fecha_relevamiento`, `date`; aplicada; siguen los tres tramos |
| 8a | `database update` sobre una base vacía (`tramos_nueva`) | 0 | Las dos migraciones, aplicadas |
| 8b | **Falla provocada 2:** `pg_dump -s` de `tramos` y de `tramos_nueva`, y `diff` | **1** | 170 líneas contra 132. Faltan en la nueva la función, el procedimiento, el `CHECK` y la vista. Nada más: columnas, tipos, índices, claves e historial coinciden |
| 8c | Se reponen los cuatro en `LineaBase`, con `migrationBuilder.Sql` (y su `DROP` en `Down`) | 0 | Compila, 0 avisos |
| 8d | `database update` sobre otra base vacía (`tramos_nueva_2`) | 0 | `has-pending-model-changes`: sin cambios; las dos migraciones, aplicadas; lista los tres tramos de `tramos` |
| 8e | `pg_dump -s` de `tramos_nueva_2` y `diff` contra `tramos` | **0** | `diff` vacío. Un `CALL registrar_tramo` con `'pavimento'` en la base nueva choca con `ck_tramos_superficie`: el procedimiento y el `CHECK` están |

## Lo que sirve a quien escribe

- **Las tres estrategias, sobre la misma base** (T-N2.8.4): la base primero, regenerando (paso 3a) o a mano (paso 3b); el camino mixto, con la línea base (pasos 4 a 6); la clase primero (paso 7).
- **Qué escribe el *scaffold*** (paso 2): una clase por tabla y por vista. La vista sale como entidad sin clave (`HasNoKey().ToView("tramos_por_ruta")`), con todas sus propiedades anulables. Los nombres en minúsculas de la base quedan en `HasColumnName`, `HasName` y `HasConstraintName`, y los índices con su nombre. La función, el procedimiento y el `CHECK` no aparecen en ningún archivo (lo medido con EF Core 10.0.12 y Npgsql 10.0.3; la causa, SIN VERIFICAR).
- **Regenerar** (paso 3a): sin `--force`, la herramienta se niega y nombra los archivos; con `--force` reescribe `Tramo.cs` y `TramosContext.cs`, y `Tramo.Propio.cs` sigue y compila (aquí sí dentro del proyecto, a diferencia de EJ-N2.16). **A mano** (paso 3b): la propiedad y su nombre de columna; nada avisa si falta algo, y el error se vería recién al leer o escribir la columna.
- **La primera migración describe el modelo, no la base** (paso 4): lo que el *scaffold* no leyó tampoco está en `LineaBase`. Y la vista, que el *scaffold* sí leyó, tampoco: una entidad con `ToView` no entra en las migraciones.
- **Aplicarla a la base existente falla** (paso 5, 42P07): las tablas ya están. **La forma B de la línea base** (paso 6): la base existente recibe sólo la tabla del historial y la fila de `LineaBase`; desde ahí `migrations list` no deja nada pendiente y la clase primero funciona (paso 7).
- **La compuerta es el paso 8:** los pasos 1 a 7 salen en verde con una línea base incompleta. El `diff` de los dos esquemas muestra lo que falta (8b), y con la reposición en `LineaBase` queda vacío (8e). Reponer en una migración ya aplicada no toca la base heredada: ya tiene esos objetos y la fila de `LineaBase`, y `migrations list` no cambia (8d).
- **Ruido:** `An issue was encountered verifying workloads` (paso 0) sale de la imagen del SDK. `Failed executing DbCommand … FROM "__EFMigrationsHistory"` (paso 5) y `An error occurred using the connection to database 'tramos_nueva'` (pasos 8a y 8d) son EF Core preguntando por una tabla o una base que todavía no existen; la orden sigue.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. Las líneas sueltas con fecha marcan el principio y el fin de cada tramo: el de `docker exec` en hora de Argentina, el del SDK en UTC.

```text
2026-12-16T13:39:06-03:00
### 1. La base existente, con psql
$ docker exec ej-n2-19-pg psql -U postgres -c 'CREATE DATABASE tramos'
CREATE DATABASE
[rc=0]

$ docker exec -i ej-n2-19-pg psql -U postgres -d tramos -v ON_ERROR_STOP=1 -q < sql/base-existente.sql
[rc=0]

$ docker exec ej-n2-19-pg psql -U postgres -d tramos -c '\dt' -c '\dv' -c '\di' -c '\df'
           List of tables
 Schema |  Name  | Type  |  Owner   
--------+--------+-------+----------
 public | rutas  | table | postgres
 public | tramos | table | postgres
(2 rows)

               List of views
 Schema |      Name       | Type |  Owner   
--------+-----------------+------+----------
 public | tramos_por_ruta | view | postgres
(1 row)

                      List of indexes
 Schema |         Name          | Type  |  Owner   | Table  
--------+-----------------------+-------+----------+--------
 public | ix_tramos_codigo      | index | postgres | tramos
 public | ix_tramos_ruta_codigo | index | postgres | tramos
 public | rutas_pkey            | index | postgres | rutas
 public | tramos_pkey           | index | postgres | tramos
(4 rows)

                                                                                        List of functions
 Schema |      Name       | Result data type |                                                            Argument data types                                                             | Type 
--------+-----------------+------------------+--------------------------------------------------------------------------------------------------------------------------------------------+------
 public | km_de_ruta      | numeric          | p_ruta character varying                                                                                                                   | func
 public | registrar_tramo |                  | IN p_codigo character varying, IN p_ruta character varying, IN p_km_inicio numeric, IN p_km_fin numeric, IN p_superficie character varying | proc
(2 rows)

[rc=0]

$ docker exec ej-n2-19-pg psql -U postgres -d tramos -c '\d tramos'
                                     Table "public.tramos"
   Column    |         Type          | Collation | Nullable |             Default              
-------------+-----------------------+-----------+----------+----------------------------------
 id          | integer               |           | not null | generated by default as identity
 codigo      | character varying(10) |           | not null | 
 ruta_codigo | character varying(6)  |           | not null | 
 km_inicio   | numeric(7,3)          |           | not null | 
 km_fin      | numeric(7,3)          |           | not null | 
 superficie  | character varying(12) |           | not null | 
Indexes:
    "tramos_pkey" PRIMARY KEY, btree (id)
    "ix_tramos_codigo" UNIQUE, btree (codigo)
    "ix_tramos_ruta_codigo" btree (ruta_codigo)
Check constraints:
    "ck_tramos_superficie" CHECK (superficie::text = ANY (ARRAY['asfalto'::character varying, 'ripio'::character varying, 'tierra'::character varying]::text[]))
Foreign-key constraints:
    "tramos_ruta_codigo_fkey" FOREIGN KEY (ruta_codigo) REFERENCES rutas(codigo)

[rc=0]

$ docker exec ej-n2-19-pg psql -U postgres -d tramos -c 'SELECT * FROM tramos_por_ruta ORDER BY codigo' -c "SELECT km_de_ruta('RN9999')"
 codigo |       nombre       | tramos 
--------+--------------------+--------
 RN9998 | Ruta Nacional 9998 |      1
 RN9999 | Ruta Nacional 9999 |      2
(2 rows)

 km_de_ruta 
------------
     22.500
(1 row)

[rc=0]

2026-12-16T16:41:22+00:00
### 0. El SDK y la herramienta local
$ dotnet --version
10.0.403
[rc=0]

$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]

$ dotnet ef --version
Entity Framework Core .NET Command-line Tools
10.0.12
[rc=0]

### 2. La base primero: el scaffold, dentro del proyecto
$ cp /a-mano/Program-inicio.cs src/EJ-N2.19.LineaBase/Program.cs && find . -type f -not -path "*/bin/*" -not -path "*/obj/*" | sort
./EJ-N2.19-Base-Existente-Y-Linea-Base.slnx
./sql/base-existente.sql
./sql/cambio-en-la-base-1.sql
./sql/cambio-en-la-base-2.sql
./src/EJ-N2.19.LineaBase/EJ-N2.19.LineaBase.csproj
./src/EJ-N2.19.LineaBase/Program.cs
[rc=0]

$ cat src/EJ-N2.19.LineaBase/Program.cs
// El punto de partida: un proyecto de consola sin modelo. El scaffold escribe el modelo en Datos/.
Console.WriteLine("Sin modelo todavía: falta el scaffold.");
[rc=0]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:14.76
[rc=0]

$ dotnet ef dbcontext scaffold "$ConnectionStrings__Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.19.LineaBase --output-dir Datos/Entidades --context-dir Datos --context TramosContext --namespace LineaBase.Datos --context-namespace LineaBase.Datos --no-onconfiguring
Build started...
Build succeeded.
[rc=0]

$ find src/EJ-N2.19.LineaBase/Datos -type f | sort
src/EJ-N2.19.LineaBase/Datos/Entidades/Ruta.cs
src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
src/EJ-N2.19.LineaBase/Datos/Entidades/TramosPorRutum.cs
src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
[rc=0]

$ grep -c "#warning" src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
0
[rc=1]

$ grep -c "Password" src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
0
[rc=1]

$ cat src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LineaBase.Datos;

public partial class TramosContext : DbContext
{
    public TramosContext(DbContextOptions<TramosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ruta> Rutas { get; set; }

    public virtual DbSet<Tramo> Tramos { get; set; }

    public virtual DbSet<TramosPorRutum> TramosPorRuta { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ruta>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("rutas_pkey");

            entity.ToTable("rutas");

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Tramo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tramos_pkey");

            entity.ToTable("tramos");

            entity.HasIndex(e => e.Codigo, "ix_tramos_codigo").IsUnique();

            entity.HasIndex(e => e.RutaCodigo, "ix_tramos_ruta_codigo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("codigo");
            entity.Property(e => e.KmFin)
                .HasPrecision(7, 3)
                .HasColumnName("km_fin");
            entity.Property(e => e.KmInicio)
                .HasPrecision(7, 3)
                .HasColumnName("km_inicio");
            entity.Property(e => e.RutaCodigo)
                .HasMaxLength(6)
                .HasColumnName("ruta_codigo");
            entity.Property(e => e.Superficie)
                .HasMaxLength(12)
                .HasColumnName("superficie");

            entity.HasOne(d => d.RutaCodigoNavigation).WithMany(p => p.Tramos)
                .HasForeignKey(d => d.RutaCodigo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tramos_ruta_codigo_fkey");
        });

        modelBuilder.Entity<TramosPorRutum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("tramos_por_ruta");

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .HasColumnName("codigo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");
            entity.Property(e => e.Tramos).HasColumnName("tramos");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
[rc=0]

$ for f in src/EJ-N2.19.LineaBase/Datos/Entidades/*.cs; do echo "== $f"; cat "$f"; done
== src/EJ-N2.19.LineaBase/Datos/Entidades/Ruta.cs
using System;
using System.Collections.Generic;

namespace LineaBase.Datos;

public partial class Ruta
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Tramo> Tramos { get; set; } = new List<Tramo>();
}
== src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
using System;
using System.Collections.Generic;

namespace LineaBase.Datos;

public partial class Tramo
{
    public int Id { get; set; }

    public string Codigo { get; set; } = null!;

    public string RutaCodigo { get; set; } = null!;

    public decimal KmInicio { get; set; }

    public decimal KmFin { get; set; }

    public string Superficie { get; set; } = null!;

    public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
}
== src/EJ-N2.19.LineaBase/Datos/Entidades/TramosPorRutum.cs
using System;
using System.Collections.Generic;

namespace LineaBase.Datos;

public partial class TramosPorRutum
{
    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public long? Tramos { get; set; }
}
[rc=0]

$ grep -rn "km_de_ruta\|registrar_tramo\|ck_tramos_superficie" src/EJ-N2.19.LineaBase/Datos
[rc=1]

$ cp /a-mano/Program.cs /a-mano/FabricaDeDiseno.cs src/EJ-N2.19.LineaBase/ && cp /a-mano/Tramo.Propio.cs src/EJ-N2.19.LineaBase/Datos/Entidades/ && cat src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.Propio.cs
namespace LineaBase.Datos;

// La parte propia de la clase parcial: el scaffold escribe Tramo.cs y no toca este archivo.
public partial class Tramo
{
    public string Etiqueta => $"{Codigo}  {RutaCodigo}  km {KmInicio} a {KmFin}  {Superficie}";
}
[rc=0]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.81
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

### 3a. La base cambia: una columna nueva y scaffold --force
$ dotnet run --no-build --project src/EJ-N2.19.LineaBase -- sql sql/cambio-en-la-base-1.sql
Aplicado: cambio-en-la-base-1.sql
[rc=0]

$ cp src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs /tmp/Tramo.antes.cs && cp src/EJ-N2.19.LineaBase/Datos/TramosContext.cs /tmp/TramosContext.antes.cs
[rc=0]

$ dotnet ef dbcontext scaffold "$ConnectionStrings__Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.19.LineaBase --output-dir Datos/Entidades --context-dir Datos --context TramosContext --namespace LineaBase.Datos --context-namespace LineaBase.Datos --no-onconfiguring
Build started...
Build succeeded.
The following file(s) already exist in directory '/repo/Ejemplos/01-Clean/EJ-N2.19-Base-Existente-Y-Linea-Base/src/EJ-N2.19.LineaBase/Datos/Entidades': ../TramosContext.cs,Ruta.cs,Tramo.cs,TramosPorRutum.cs. Use the Force flag to overwrite these files.
[rc=1]

$ dotnet ef dbcontext scaffold "$ConnectionStrings__Tramos" Npgsql.EntityFrameworkCore.PostgreSQL --project src/EJ-N2.19.LineaBase --output-dir Datos/Entidades --context-dir Datos --context TramosContext --namespace LineaBase.Datos --context-namespace LineaBase.Datos --no-onconfiguring --force
Build started...
Build succeeded.
[rc=0]

$ diff -u /tmp/Tramo.antes.cs src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
--- /tmp/Tramo.antes.cs	2026-12-16 16:41:47.982300716 +0000
+++ src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs	2026-12-16 16:41:52.926492423 +0000
@@ -17,5 +17,7 @@
 
     public string Superficie { get; set; } = null!;
 
+    public decimal? AnchoM { get; set; }
+
     public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
 }
[rc=1]

$ diff -u /tmp/TramosContext.antes.cs src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
--- /tmp/TramosContext.antes.cs	2026-12-16 16:41:47.982300716 +0000
+++ src/EJ-N2.19.LineaBase/Datos/TramosContext.cs	2026-12-16 16:41:52.926492423 +0000
@@ -44,6 +44,9 @@
             entity.HasIndex(e => e.RutaCodigo, "ix_tramos_ruta_codigo");
 
             entity.Property(e => e.Id).HasColumnName("id");
+            entity.Property(e => e.AnchoM)
+                .HasPrecision(4, 1)
+                .HasColumnName("ancho_m");
             entity.Property(e => e.Codigo)
                 .HasMaxLength(10)
                 .HasColumnName("codigo");
[rc=1]

$ find src/EJ-N2.19.LineaBase/Datos -type f | sort
src/EJ-N2.19.LineaBase/Datos/Entidades/Ruta.cs
src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.Propio.cs
src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
src/EJ-N2.19.LineaBase/Datos/Entidades/TramosPorRutum.cs
src/EJ-N2.19.LineaBase/Datos/TramosContext.cs
[rc=0]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.00
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

### 3b. La base cambia otra vez: la propiedad, a mano
$ dotnet run --no-build --project src/EJ-N2.19.LineaBase -- sql sql/cambio-en-la-base-2.sql
Aplicado: cambio-en-la-base-2.sql
[rc=0]

$ cp src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs /tmp/Tramo.antes.cs && /a-mano/agregar-antes.sh src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs "public virtual Ruta " /a-mano/propiedad-observaciones.txt && /a-mano/agregar-antes.sh src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs "namespace LineaBase.Datos" /a-mano/usings.txt
[rc=0]

$ diff -u /tmp/Tramo.antes.cs src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
--- /tmp/Tramo.antes.cs	2026-12-16 16:41:56.246621158 +0000
+++ src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs	2026-12-16 16:41:56.938647991 +0000
@@ -1,6 +1,8 @@
 using System;
 using System.Collections.Generic;
 
+using System.ComponentModel.DataAnnotations;
+using System.ComponentModel.DataAnnotations.Schema;
 namespace LineaBase.Datos;
 
 public partial class Tramo
@@ -19,5 +21,9 @@
 
     public decimal? AnchoM { get; set; }
 
+    [Column("observaciones")]
+    [StringLength(200)]
+    public string? Observaciones { get; set; }
+
     public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
 }
[rc=1]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.69
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

### 4. El cambio de estrategia: la primera migración
$ dotnet ef migrations add LineaBase --project src/EJ-N2.19.LineaBase --output-dir Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]

$ find src/EJ-N2.19.LineaBase/Migrations -type f | sort
src/EJ-N2.19.LineaBase/Migrations/20261216164201_LineaBase.Designer.cs
src/EJ-N2.19.LineaBase/Migrations/20261216164201_LineaBase.cs
src/EJ-N2.19.LineaBase/Migrations/TramosContextModelSnapshot.cs
[rc=0]

$ cat src/EJ-N2.19.LineaBase/Migrations/*_LineaBase.cs
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LineaBase.Migrations
{
    /// <inheritdoc />
    public partial class LineaBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rutas",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rutas_pkey", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "tramos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ruta_codigo = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    km_inicio = table.Column<decimal>(type: "numeric(7,3)", precision: 7, scale: 3, nullable: false),
                    km_fin = table.Column<decimal>(type: "numeric(7,3)", precision: 7, scale: 3, nullable: false),
                    superficie = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    ancho_m = table.Column<decimal>(type: "numeric(4,1)", precision: 4, scale: 1, nullable: true),
                    observaciones = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("tramos_pkey", x => x.id);
                    table.ForeignKey(
                        name: "tramos_ruta_codigo_fkey",
                        column: x => x.ruta_codigo,
                        principalTable: "rutas",
                        principalColumn: "codigo");
                });

            migrationBuilder.CreateIndex(
                name: "ix_tramos_codigo",
                table: "tramos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tramos_ruta_codigo",
                table: "tramos",
                column: "ruta_codigo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tramos");

            migrationBuilder.DropTable(
                name: "rutas");
        }
    }
}
[rc=0]

$ grep -rn "km_de_ruta\|registrar_tramo\|tramos_por_ruta\|ck_tramos_superficie\|Sql(" src/EJ-N2.19.LineaBase/Migrations/*_LineaBase.cs
[rc=1]

$ grep -n "ToView\|ToTable" src/EJ-N2.19.LineaBase/Migrations/TramosContextModelSnapshot.cs
40:                    b.ToTable("rutas", (string)null);
98:                    b.ToTable("tramos", (string)null);
117:                    b.ToTable((string)null);
119:                    b.ToView("tramos_por_ruta", (string)null);
[rc=0]

### 5. Falla provocada: database update contra la base existente
$ dotnet ef migrations list --project src/EJ-N2.19.LineaBase
Build started...
Build succeeded.
Failed executing DbCommand (12ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
20261216164201_LineaBase (Pending)
[rc=0]

$ dotnet ef database update --project src/EJ-N2.19.LineaBase --no-build
Failed executing DbCommand (17ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Applying migration '20261216164201_LineaBase'.
Failed executing DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
CREATE TABLE rutas (
    codigo character varying(6) NOT NULL,
    nombre character varying(80) NOT NULL,
    CONSTRAINT rutas_pkey PRIMARY KEY (codigo)
);
Npgsql.PostgresException (0x80004005): 42P07: relation "rutas" already exists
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
    SqlState: 42P07
    MessageText: relation "rutas" already exists
    File: heap.c
    Line: 1488
    Routine: heap_create_with_catalog
42P07: relation "rutas" already exists
[rc=1]

### 6. La línea base (forma B): la tabla del historial y la fila de LineaBase, sin el esquema
$ dotnet ef migrations script --project src/EJ-N2.19.LineaBase --no-build --output /tmp/linea-base-completa.sql && sed -i "1s/^\xEF\xBB\xBF//" /tmp/linea-base-completa.sql && cat /tmp/linea-base-completa.sql
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE rutas (
    codigo character varying(6) NOT NULL,
    nombre character varying(80) NOT NULL,
    CONSTRAINT rutas_pkey PRIMARY KEY (codigo)
);

CREATE TABLE tramos (
    id integer GENERATED BY DEFAULT AS IDENTITY,
    codigo character varying(10) NOT NULL,
    ruta_codigo character varying(6) NOT NULL,
    km_inicio numeric(7,3) NOT NULL,
    km_fin numeric(7,3) NOT NULL,
    superficie character varying(12) NOT NULL,
    ancho_m numeric(4,1),
    observaciones character varying(200),
    CONSTRAINT tramos_pkey PRIMARY KEY (id),
    CONSTRAINT tramos_ruta_codigo_fkey FOREIGN KEY (ruta_codigo) REFERENCES rutas (codigo)
);

CREATE UNIQUE INDEX ix_tramos_codigo ON tramos (codigo);

CREATE INDEX ix_tramos_ruta_codigo ON tramos (ruta_codigo);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216164201_LineaBase', '10.0.12');

COMMIT;

[rc=0]

$ awk '/CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory"/,/^\);/ { print; next } /^INSERT INTO "__EFMigrationsHistory"/ { p=1 } p { print } p && /;$/ { p=0 }' /tmp/linea-base-completa.sql > /tmp/linea-base.sql && cat /tmp/linea-base.sql
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261216164201_LineaBase', '10.0.12');
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase -- sql /tmp/linea-base.sql
Aplicado: linea-base.sql
[rc=0]

$ dotnet ef migrations list --project src/EJ-N2.19.LineaBase --no-build
20261216164201_LineaBase
[rc=0]

$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.19.LineaBase --no-build
No changes have been made to the model since the last migration.
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

### 7. La clase primero: una propiedad, su migración y database update
$ cp src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs /tmp/Tramo.antes.cs && /a-mano/agregar-antes.sh src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs "public virtual Ruta " /a-mano/propiedad-fecha.txt && diff -u /tmp/Tramo.antes.cs src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs
--- /tmp/Tramo.antes.cs	2026-12-16 16:42:11.163199536 +0000
+++ src/EJ-N2.19.LineaBase/Datos/Entidades/Tramo.cs	2026-12-16 16:42:11.167199691 +0000
@@ -25,5 +25,8 @@
     [StringLength(200)]
     public string? Observaciones { get; set; }
 
+    [Column("fecha_relevamiento")]
+    public DateOnly? FechaRelevamiento { get; set; }
+
     public virtual Ruta RutaCodigoNavigation { get; set; } = null!;
 }
[rc=1]

$ dotnet ef migrations add SumaFechaDeRelevamiento --project src/EJ-N2.19.LineaBase --output-dir Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]

$ sed -n "/protected override void Up/,/^        }/p" src/EJ-N2.19.LineaBase/Migrations/*_SumaFechaDeRelevamiento.cs
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_relevamiento",
                table: "tramos",
                type: "date",
                nullable: true);
        }
[rc=0]

$ dotnet ef database update --project src/EJ-N2.19.LineaBase
Build started...
Build succeeded.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Applying migration '20261216164213_SumaFechaDeRelevamiento'.
Done.
[rc=0]

$ dotnet ef migrations list --project src/EJ-N2.19.LineaBase --no-build
20261216164201_LineaBase
20261216164213_SumaFechaDeRelevamiento
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

### 8a. Los dos caminos: una base vacía con database update (la línea base, sin reponer)
$ dotnet ef database update --project src/EJ-N2.19.LineaBase --no-build --connection "${ConnectionStrings__Tramos/Database=tramos;/Database=tramos_nueva;}"
An error occurred using the connection to database 'tramos_nueva' on server 'tcp://localhost:5432'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Applying migration '20261216164201_LineaBase'.
Applying migration '20261216164213_SumaFechaDeRelevamiento'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Done.
[rc=0]

2026-12-16T16:42:20+00:00
2026-12-16T13:42:44-03:00
### 8b. Falla provocada 2: pg_dump -s de las dos bases y diff
$ docker exec ej-n2-19-pg pg_dump -U postgres -s -d tramos | grep -v '^\\\(un\)\?restrict ' > tramos.sql
[rc=0]

$ docker exec ej-n2-19-pg pg_dump -U postgres -s -d tramos_nueva | grep -v '^\\\(un\)\?restrict ' > tramos_nueva.sql
[rc=0]

$ wc -l tramos.sql tramos_nueva.sql
 170 tramos.sql
 132 tramos_nueva.sql
 302 total
[rc=0]

$ diff -u tramos.sql tramos_nueva.sql
--- tramos.sql	2026-12-16 13:42:44.864506276 -0300
+++ tramos_nueva.sql	2026-12-16 13:42:44.964510154 -0300
@@ -18,28 +18,6 @@
 SET client_min_messages = warning;
 SET row_security = off;
 
---
--- Name: km_de_ruta(character varying); Type: FUNCTION; Schema: public; Owner: postgres
---
-
-CREATE FUNCTION public.km_de_ruta(p_ruta character varying) RETURNS numeric
-    LANGUAGE sql STABLE
-    AS $$ SELECT coalesce(sum(km_fin - km_inicio), 0) FROM tramos WHERE ruta_codigo = p_ruta $$;
-
-
-ALTER FUNCTION public.km_de_ruta(p_ruta character varying) OWNER TO postgres;
-
---
--- Name: registrar_tramo(character varying, character varying, numeric, numeric, character varying); Type: PROCEDURE; Schema: public; Owner: postgres
---
-
-CREATE PROCEDURE public.registrar_tramo(IN p_codigo character varying, IN p_ruta character varying, IN p_km_inicio numeric, IN p_km_fin numeric, IN p_superficie character varying)
-    LANGUAGE sql
-    AS $$ INSERT INTO tramos (codigo, ruta_codigo, km_inicio, km_fin, superficie) VALUES (p_codigo, p_ruta, p_km_inicio, p_km_fin, p_superficie) $$;
-
-
-ALTER PROCEDURE public.registrar_tramo(IN p_codigo character varying, IN p_ruta character varying, IN p_km_inicio numeric, IN p_km_fin numeric, IN p_superficie character varying) OWNER TO postgres;
-
 SET default_tablespace = '';
 
 SET default_table_access_method = heap;
@@ -81,8 +59,7 @@
     superficie character varying(12) NOT NULL,
     ancho_m numeric(4,1),
     observaciones character varying(200),
-    fecha_relevamiento date,
-    CONSTRAINT ck_tramos_superficie CHECK (((superficie)::text = ANY ((ARRAY['asfalto'::character varying, 'ripio'::character varying, 'tierra'::character varying])::text[])))
+    fecha_relevamiento date
 );
 
 
@@ -103,21 +80,6 @@
 
 
 --
--- Name: tramos_por_ruta; Type: VIEW; Schema: public; Owner: postgres
---
-
-CREATE VIEW public.tramos_por_ruta AS
- SELECT r.codigo,
-    r.nombre,
-    count(t.id) AS tramos
-   FROM (public.rutas r
-     LEFT JOIN public.tramos t ON (((t.ruta_codigo)::text = (r.codigo)::text)))
-  GROUP BY r.codigo, r.nombre;
-
-
-ALTER VIEW public.tramos_por_ruta OWNER TO postgres;
-
---
 -- Name: __EFMigrationsHistory PK___EFMigrationsHistory; Type: CONSTRAINT; Schema: public; Owner: postgres
 --
 
[rc=1]

2026-12-16T16:42:55+00:00
### 8c. Se repone en LineaBase lo que el scaffold no leyó, con migrationBuilder.Sql
$ M=$(ls src/EJ-N2.19.LineaBase/Migrations/*_LineaBase.cs) && cp "$M" /tmp/LineaBase.antes.cs && /a-mano/reponer.sh "$M" && diff -u /tmp/LineaBase.antes.cs "$M"
--- /tmp/LineaBase.antes.cs	2026-12-16 16:42:55.360913265 +0000
+++ src/EJ-N2.19.LineaBase/Migrations/20261216164201_LineaBase.cs	2026-12-16 16:42:55.364913421 +0000
@@ -57,11 +57,39 @@
                 name: "ix_tramos_ruta_codigo",
                 table: "tramos",
                 column: "ruta_codigo");
+
+            // Lo que el scaffold no leyó (paso 8): sin esto, una base creada desde cero sale distinta de la heredada.
+            migrationBuilder.Sql("""
+                ALTER TABLE tramos ADD CONSTRAINT ck_tramos_superficie CHECK (superficie IN ('asfalto', 'ripio', 'tierra'));
+                """);
+
+            migrationBuilder.Sql("""
+                CREATE VIEW tramos_por_ruta AS
+                    SELECT r.codigo, r.nombre, count(t.id) AS tramos
+                    FROM rutas r LEFT JOIN tramos t ON t.ruta_codigo = r.codigo
+                    GROUP BY r.codigo, r.nombre;
+                """);
+
+            migrationBuilder.Sql("""
+                CREATE FUNCTION km_de_ruta(p_ruta varchar) RETURNS numeric
+                    LANGUAGE sql STABLE
+                    AS $$ SELECT coalesce(sum(km_fin - km_inicio), 0) FROM tramos WHERE ruta_codigo = p_ruta $$;
+                """);
+
+            migrationBuilder.Sql("""
+                CREATE PROCEDURE registrar_tramo(p_codigo varchar, p_ruta varchar, p_km_inicio numeric, p_km_fin numeric, p_superficie varchar)
+                    LANGUAGE sql
+                    AS $$ INSERT INTO tramos (codigo, ruta_codigo, km_inicio, km_fin, superficie) VALUES (p_codigo, p_ruta, p_km_inicio, p_km_fin, p_superficie) $$;
+                """);
         }
 
         /// <inheritdoc />
         protected override void Down(MigrationBuilder migrationBuilder)
         {
+            migrationBuilder.Sql("DROP PROCEDURE registrar_tramo(varchar, varchar, numeric, numeric, varchar);");
+            migrationBuilder.Sql("DROP FUNCTION km_de_ruta(varchar);");
+            migrationBuilder.Sql("DROP VIEW tramos_por_ruta;");
+
             migrationBuilder.DropTable(
                 name: "tramos");
 
[rc=1]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:16.43
[rc=0]

### 8d. La línea base repuesta: otra base vacía con database update
$ dotnet tool restore 2>&1 | tail -n 1
Restore was successful.
[rc=0]

$ dotnet build EJ-N2.19-Base-Existente-Y-Linea-Base.slnx 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.11
[rc=0]

$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.19.LineaBase --no-build
No changes have been made to the model since the last migration.
[rc=0]

$ dotnet ef migrations list --project src/EJ-N2.19.LineaBase --no-build
20261216164201_LineaBase
20261216164213_SumaFechaDeRelevamiento
[rc=0]

$ dotnet ef database update --project src/EJ-N2.19.LineaBase --no-build --connection "${ConnectionStrings__Tramos/Database=tramos;/Database=tramos_nueva_2;}"
An error occurred using the connection to database 'tramos_nueva_2' on server 'tcp://localhost:5432'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Applying migration '20261216164201_LineaBase'.
Applying migration '20261216164213_SumaFechaDeRelevamiento'.
Acquiring an exclusive lock for migration application. See https://aka.ms/efcore-docs-migrations-lock for more information if this takes too long.
Done.
[rc=0]

$ dotnet run --no-build --project src/EJ-N2.19.LineaBase
RN99980010  RN9998  km 0.000 a 8.250  tierra
RN99990010  RN9999  km 10.000 a 20.000  asfalto
RN99990020  RN9999  km 20.000 a 32.500  ripio
[rc=0]

2026-12-16T16:43:55+00:00
2026-12-16T13:44:06-03:00
### 8e. Los dos caminos, otra vez: el diff queda vacío
$ docker exec ej-n2-19-pg pg_dump -U postgres -s -d tramos_nueva_2 | grep -v '^\\\(un\)\?restrict ' > tramos_nueva_2.sql
[rc=0]

$ diff -u tramos.sql tramos_nueva_2.sql
[rc=0]

$ docker exec ej-n2-19-pg psql -U postgres -d tramos_nueva_2 -c "CALL registrar_tramo('RN99990010', 'RN9999', 10.000, 20.000, 'pavimento')"
ERROR:  new row for relation "tramos" violates check constraint "ck_tramos_superficie"
DETAIL:  Failing row contains (1, RN99990010, RN9999, 10.000, 20.000, pavimento, null, null, null).
CONTEXT:  SQL function "registrar_tramo" statement 1
[rc=1]

2026-12-16T13:44:07-03:00
```
