# EJ-N2.11 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:03:32 a 07:04:27 (hora de Argentina; 10:03:32 a 10:04:27 UTC, como la muestra el contenedor). La migración se generó a las 06:59:52 (09:59:52 UTC). Los pasos 12 a 14, en una segunda corrida, de 10:02:43 a 10:03:10 (13:02:43 a 13:03:10 UTC), con las mismas imágenes y otra base nueva: el `Down` de `Trazabilidad` y una prueba nueva, la del límite de `ExecuteUpdate`.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version` da 10.0.403) y, para la base, `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7). Digest de la base: `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, leído en el mismo equipo con `docker image inspect --format "{{index .RepoDigests 0}}" postgis/postgis:18-3.7`; la etiqueta apuntaba a esa imagen desde antes de la corrida (su última asignación es anterior).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: los de EJ-N2.7 (EF Core 10.0.12, `Relational` 10.0.12 y Npgsql 10.0.3 en Infrastructure; `Design` 10.0.12 en la WebAPI; NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0 en las pruebas). No se sumó ningún paquete. La herramienta `dotnet-ef` 10.0.12, del manifiesto de la raíz.
- **La migración `Trazabilidad`** se generó con esta orden, sin base, sobre la solución ya compilada:

```text
2026-12-09T09:59:52Z

Restore was successful.
    0 Error(s)

Time Elapsed 00:00:12.26
$ dotnet ef migrations add Trazabilidad --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
[rc=0]
20261209052518_Inicial.Designer.cs
20261209052518_Inicial.cs
20261209100014_Trazabilidad.Designer.cs
20261209100014_Trazabilidad.cs
TramosDbContextModelSnapshot.cs

```

  Después se le sumó a mano, con `migrationBuilder.Sql`, el SQL que EF Core no genera: al final de `Up`, quitar el valor por defecto `''` de los autores, los roles `tramos_aplicacion` y `tramos_qgis`, sus permisos y el disparador; al principio de `Down`, lo que lo deshace. El `.Designer.cs` y la instantánea no se tocaron. El SQL completo está en el paso 3.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-11-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-11-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-11-pg
```

- **Las bases y las cuentas:** `tramos` es la de la aplicación y de `dotnet ef`; `tramos_pruebas`, la de las pruebas, que cada prueba borra y vuelve a crear. Las pruebas se conectan como `postgres` (superusuario del contenedor de prueba) para preparar la base y crear dos cuentas de login: `app_tramos`, en el rol `tramos_aplicacion`, y `carla_qgis`, en el rol `tramos_qgis`. La vía QGIS se prueba con SQL directo y la cuenta `carla_qgis`, como lo mandaría QGIS al guardar una capa. Usuarios, claves y autores (`ana.carga`, `beto.carga`) son ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base, y sale a internet sólo para el restore. **Volúmenes:** ninguno.
- **Las fallas provocadas** no cambian ningún archivo: son pruebas que esperan el error (42501, 23502, 23505, la consulta que falla con un código mal formado y la tabla sin el disparador, que se apaga y se vuelve a prender dentro de la prueba), y la última corre las pruebas con base sin la variable.
- **En las líneas `$`** las órdenes salen sin las comillas del filtro: se escriben `--filter "Category!=Base"` y `--filter "FullyQualifiedName~TrazabilidadTests"`.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | `dotnet ef migrations list` | 0 | `Inicial` y `Trazabilidad`, las dos pendientes (la base `tramos` no existe: la herramienta lo avisa) |
| 3 | `dotnet ef migrations script Inicial Trazabilidad` | 0 | Cinco `ADD` generados (los autores con `DEFAULT ''`, la baja con `DEFAULT FALSE`, las fechas con `DEFAULT (now())`) y lo escrito a mano |
| 4 | `dotnet test --filter "Category!=Base"` | 0 | 65 en verde: 40 en Domain, 8 en Application, 2 en WebAPI y 15 en Infrastructure |
| 5 | `dotnet ef database update` | 0 | crea `tramos` y aplica las dos migraciones |
| 6 | `dotnet ef migrations has-pending-model-changes` | 0 | sin cambios pendientes |
| 7 | pruebas sin base de Infrastructure, con su salida | 0 | las cuatro columnas en la sombra, quién genera cada una, y el SQL con el filtro y sin él |
| 8 | las 12 pruebas de la trazabilidad, con base | 0 | 12 de 12 (abajo, una por una) |
| 9 | **Falla provocada:** las mismas, sin `ConnectionStrings__TramosPruebas` | 0 | quedan ignoradas (`Skipped`), no fallan |
| 10 | estado final, `dotnet test` con base | 0 | 84 en verde: 40, 8, 2 y 34 (las 19 con base: 7 heredadas de EJ-N2.7 y 12 nuevas) |
| 12 | `dotnet ef migrations script Trazabilidad Inicial`: el `Down`, leído sin aplicarlo | 0 | borra el disparador y la función, quita los permisos, borra las cinco columnas y la fila del historial; ningún `DROP ROLE` |
| 13 | **Límite:** la prueba nueva, `Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior` | 0 | `ExecuteUpdate` con la cuenta de la aplicación y otro autor (`beto.carga`): un `UPDATE` directo, con el filtro de la baja; la fila queda firmada por `ana.carga`, el autor anterior, y la fecha de modificación cambia |
| 14 | estado final con la prueba nueva | 0 | las 13 de la trazabilidad en verde; con base, 85: 40, 8, 2 y 35; sin base, 65 |

## Lo que sirve a quien escribe

- **La fecha es del servidor de la base.** EF Core no la manda en el `INSERT` ni en el `UPDATE` y la lee de vuelta con `RETURNING`. Aunque la fila traiga `2000-01-01`, la base guarda su `now()`, venga de la aplicación o de QGIS. En el alta, la fecha de alta y la de modificación salen iguales (medido).
- **El autor de la aplicación sale de `IAutorActual`,** que anota `AutorInterceptor` antes de cada `SaveChanges`. Sin identidad registrada, `SinAutor` lanza antes de mandar SQL (0 comandos). Por SQL, la cuenta de la aplicación sin autor da 23502.
- **QGIS no puede firmar por otro:** la cuenta `carla_qgis` mandó `ana.carga` y quedó `carla_qgis`. Con el disparador apagado, quedan el autor y la fecha que mandó QGIS: por eso la regla vive en la base.
- **El alta no se reescribe:** la aplicación corrige un tramo de QGIS y el alta sigue siendo de `carla_qgis`; QGIS corrige uno de la aplicación, trata de cambiar el autor del alta, y sigue siendo `ana.carga`. Sólo cambia la última modificación. Los valores anteriores no se guardan.
- **Para la base, la aplicación es quien está en el rol `tramos_aplicacion`, y el superusuario también** (`postgres · ¿es la aplicación? true`): la aplicación no se conecta como superusuario.
- **La baja lógica:** el filtro agrega `WHERE NOT (t."DadoDeBaja")` a toda consulta de EF Core sobre tramos, también a `GetByIdAsync`, que devuelve `null`. `IgnoreQueryFilters()` lo apaga. QGIS, por SQL, ve los dos tramos con su marca. La cuenta de la aplicación no puede borrar: 42501, y la fila queda.
- **El código de un tramo dado de baja sigue ocupado:** con el filtro, `AnyAsync` responde `False`; el alta pregunta con `IgnoreQueryFilters` y lo rechaza con `DomainException`, sin escribir. Sin preguntar, la base responde 23505 por `IX_Tramos_Codigo`.
- **Límite del conversor de `Codigo`:** la base no valida el formato del código, así que QGIS pudo guardar `RX12`; al leer, el conversor vuelve a crear `CodigoDeTramo`, y la consulta de todos los tramos falla con `DomainException`. Una fila mal formada que entró por QGIS rompe la lectura de la aplicación.
- **`ExecuteUpdate` no pasa por el interceptor** (paso 13): manda un `UPDATE` directo, sin `SaveChanges`, y el disparador no le pone autor a la cuenta de la aplicación. La fila queda firmada por quien la modificó antes, sin error; la fecha sí cambia, porque la pone la base. EF Core agrega igual el filtro global (`WHERE NOT (t."DadoDeBaja")`).
- **El valor por defecto `''` de los autores** lo pone EF Core en la migración generada, para que las filas que ya existían reciban la columna obligatoria. Antes de quitarlo, en una corrida previa, la cuenta de la aplicación pudo guardar una fila sin autor (la prueba `Falla_sin_autor_no_se_escribe` quedó en rojo: `Expected: <Npgsql.PostgresException> But was: null`). Una fila que ya existía antes de la migración queda con autor vacío.

## Salida completa

### 0. Versiones

```text
2026-12-09T10:03:56Z
$ dotnet --version
10.0.403
[rc=0]

```

### 1. Compilar la solución

```text
2026-12-09T10:03:59Z
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.34
[rc=0]

```

### 2. Las migraciones que ve la herramienta (la base `tramos` todavía no existe)

```text
2026-12-09T10:04:01Z
$ dotnet ef migrations list --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
20261209100014_Trazabilidad (Pending)
[rc=0]

```

### 3. Leer antes de aplicar: el SQL de la migración Trazabilidad

```text
2026-12-09T10:04:04Z
$ dotnet ef migrations script Inicial Trazabilidad --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI --no-build
START TRANSACTION;
ALTER TABLE "Tramos" ADD "AutorDeLaModificacion" character varying(100) NOT NULL DEFAULT '';

ALTER TABLE "Tramos" ADD "AutorDelAlta" character varying(100) NOT NULL DEFAULT '';

ALTER TABLE "Tramos" ADD "DadoDeBaja" boolean NOT NULL DEFAULT FALSE;

ALTER TABLE "Tramos" ADD "FechaDeAlta" timestamp with time zone NOT NULL DEFAULT (now());

ALTER TABLE "Tramos" ADD "FechaDeModificacion" timestamp with time zone NOT NULL DEFAULT (now());

ALTER TABLE "Tramos" ALTER COLUMN "AutorDelAlta" DROP DEFAULT,
                     ALTER COLUMN "AutorDeLaModificacion" DROP DEFAULT;

DO $$
BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_aplicacion') THEN
    CREATE ROLE tramos_aplicacion NOLOGIN;
  END IF;
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'tramos_qgis') THEN
    CREATE ROLE tramos_qgis NOLOGIN;
  END IF;
END $$;

GRANT SELECT ON "Zonas", "Rutas" TO tramos_aplicacion, tramos_qgis;
GRANT SELECT, INSERT, UPDATE ON "Tramos" TO tramos_aplicacion, tramos_qgis;

CREATE FUNCTION tramos_trazabilidad() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    NEW."FechaDeAlta" := now();
  ELSE
    NEW."FechaDeAlta" := OLD."FechaDeAlta";
    NEW."AutorDelAlta" := OLD."AutorDelAlta";
  END IF;
  NEW."FechaDeModificacion" := now();
  IF NOT pg_has_role(session_user, 'tramos_aplicacion', 'MEMBER') THEN
    IF TG_OP = 'INSERT' THEN
      NEW."AutorDelAlta" := session_user;
    END IF;
    NEW."AutorDeLaModificacion" := session_user;
  END IF;
  RETURN NEW;
END $$;

CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
  FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209100014_Trazabilidad', '10.0.12');

COMMIT;


[rc=0]

```

### 4. Las pruebas que no piden base

```text
2026-12-09T10:04:06Z
$ dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx --no-build --filter Category!=Base -nologo
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 34 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    40, Skipped:     0, Total:    40, Duration: 41 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 475 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

```

### 5. Actualización local de la base `tramos` (se muestran las últimas 8 líneas del registro)

```text
2026-12-09T10:04:10Z
      CREATE TRIGGER "TR_Tramos_Trazabilidad" BEFORE INSERT OR UPDATE ON "Tramos"
        FOR EACH ROW EXECUTE FUNCTION tramos_trazabilidad();
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
      VALUES ('20261209100014_Trazabilidad', '10.0.12');
Done.
[rc=0]

```

### 6. Ningún cambio del modelo quedó sin migrar

```text
2026-12-09T10:04:12Z
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

```

### 7. Las pruebas de Infrastructure sin base, con su salida

```text
2026-12-09T10:04:14Z
$ dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests --no-build --filter FullyQualifiedName~Migracion --logger console;verbosity=detailed -nologo
Test run for /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
Tablas: Zonas, Rutas, Tramos
CK_Tramos_Superficie: "Superficie" IN (1, 2)
FechaDeAlta: timestamp with time zone, en la sombra = True, la genera la base = OnAdd, por defecto = now()
AutorDelAlta: character varying(100), en la sombra = True, la genera la base = Never, por defecto = -
FechaDeModificacion: timestamp with time zone, en la sombra = True, la genera la base = OnAddOrUpdate, por defecto = now()
AutorDeLaModificacion: character varying(100), en la sombra = True, la genera la base = Never, por defecto = -
DadoDeBaja: boolean, por defecto = False
db.Tramos:
SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
FROM "Tramos" AS t
WHERE NOT (t."DadoDeBaja")
db.Tramos.IgnoreQueryFilters():
SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
FROM "Tramos" AS t
Migraciones del ensamblado: 20261209052518_Inicial, 20261209100014_Trazabilidad
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Con_el_proveedor_cada_entidad_tiene_su_tabla_y_el_tramo_su_restriccion_de_catalogo [468 ms]
  Standard Output Messages:
 Tablas: Zonas, Rutas, Tramos
 CK_Tramos_Superficie: "Superficie" IN (1, 2)
  Passed El_modelo_no_tiene_cambios_sin_migrar [104 ms]
  Passed La_trazabilidad_son_cuatro_columnas_que_Tramo_no_tiene_y_las_fechas_las_genera_la_base [213 ms]
  Standard Output Messages:
 FechaDeAlta: timestamp with time zone, en la sombra = True, la genera la base = OnAdd, por defecto = now()
 AutorDelAlta: character varying(100), en la sombra = True, la genera la base = Never, por defecto = -
 FechaDeModificacion: timestamp with time zone, en la sombra = True, la genera la base = OnAddOrUpdate, por defecto = now()
 AutorDeLaModificacion: character varying(100), en la sombra = True, la genera la base = Never, por defecto = -
 DadoDeBaja: boolean, por defecto = False
 db.Tramos:
 SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
 FROM "Tramos" AS t
 WHERE NOT (t."DadoDeBaja")
 db.Tramos.IgnoreQueryFilters():
 SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
 FROM "Tramos" AS t
  Passed Las_migraciones_son_Inicial_y_Trazabilidad_en_ese_orden [7 ms]
  Standard Output Messages:
 Migraciones del ensamblado: 20261209052518_Inicial, 20261209100014_Trazabilidad
Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 1.3474 Seconds
[rc=0]

```

### 8. Las pruebas de la trazabilidad, con base y con su salida

```text
2026-12-09T10:04:16Z
$ dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests --no-build --filter FullyQualifiedName~TrazabilidadTests --logger console;verbosity=detailed -nologo
Test run for /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 12 of 12 NUnit test cases using Current Discovery mode, Non-Explicit run
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
SQL> INSERT INTO "Tramos" ("Id", "AutorDeLaModificacion", "AutorDelAlta", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)
     RETURNING "DadoDeBaja", "FechaDeAlta", "FechaDeModificacion";
     @p0 = c4a56e48-b067-47ca-bb49-fac1077cc039
     @p1 = 'ana.carga'
     @p2 = 'ana.carga'
     @p3 = 'RN99990020'
     @p4 = 12.5
     @p5 = 0
     @p6 = 'RN9999'
     @p7 = 1
Lo que EF Core leyó de vuelta: FechaDeAlta = 2026-12-09T10:04:19.0084090+00:00
En la base: RN99990020 · alta 2026-12-09T10:04:19.0084090+00:00 por ana.carga · modificación 2026-12-09T10:04:19.0084090+00:00 por ana.carga · baja = False
Reloj de la base antes del alta: 2026-12-09T10:04:18.7705650+00:00; después: 2026-12-09T10:04:19.0190640+00:00
QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · modificación 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · baja = False
  Passed Alta_desde_la_aplicacion_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [1 s]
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
      @codigo = 'RN99990020'
 SQL> INSERT INTO "Tramos" ("Id", "AutorDeLaModificacion", "AutorDelAlta", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)
      RETURNING "DadoDeBaja", "FechaDeAlta", "FechaDeModificacion";
      @p0 = c4a56e48-b067-47ca-bb49-fac1077cc039
      @p1 = 'ana.carga'
      @p2 = 'ana.carga'
      @p3 = 'RN99990020'
      @p4 = 12.5
      @p5 = 0
      @p6 = 'RN9999'
      @p7 = 1
 Lo que EF Core leyó de vuelta: FechaDeAlta = 2026-12-09T10:04:19.0084090+00:00
 En la base: RN99990020 · alta 2026-12-09T10:04:19.0084090+00:00 por ana.carga · modificación 2026-12-09T10:04:19.0084090+00:00 por ana.carga · baja = False
 Reloj de la base antes del alta: 2026-12-09T10:04:18.7705650+00:00; después: 2026-12-09T10:04:19.0190640+00:00
  Passed Alta_desde_QGIS_firma_con_la_cuenta_de_la_persona_aunque_la_fila_traiga_otro_autor [131 ms]
  Standard Output Messages:
 QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · modificación 2026-12-09T10:04:19.1505760+00:00 por carla_qgis · baja = False
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "DadoDeBaja" = @p1
     WHERE "Id" = @p2
     RETURNING "FechaDeModificacion";
     @p2 = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
     @p0 = 'beto.carga'
     @p1 = True
Las consultas de la aplicación:
SQL> SELECT t."Codigo"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja")
  db.Tramos: RN99990020
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
  GetByIdAsync del dado de baja: null
SQL> SELECT t."Codigo", t."DadoDeBaja"
     FROM "Tramos" AS t
  db.Tramos.IgnoreQueryFilters(): RN99990020 (baja = False), RN99990030 (baja = True)
Lo que lee QGIS, por SQL y sin la aplicación:
  RN99990020 · DadoDeBaja = false · modificó ana.carga
  RN99990030 · DadoDeBaja = true · modificó beto.carga
Después del alta:       RN99990020 · alta 2026-12-09T10:04:19.4394910+00:00 por ana.carga · modificación 2026-12-09T10:04:19.4394910+00:00 por ana.carga · baja = False
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = beaba762-7dbd-4812-bd5c-ea133578ffae
SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "ProgresivaDestinoKm" = @p1, "Superficie" = @p2
     WHERE "Id" = @p3
     RETURNING "FechaDeModificacion";
     @p3 = beaba762-7dbd-4812-bd5c-ea133578ffae
     @p0 = 'beto.carga'
     @p1 = 13
     @p2 = 2
Después de la corrección: RN99990020 · alta 2026-12-09T10:04:19.4394910+00:00 por ana.carga · modificación 2026-12-09T10:04:19.4449500+00:00 por beto.carga · baja = False
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = 02ddf917-6f42-4f0c-8ce0-ec9b1bbe2759
SQL> UPDATE "Tramos" SET "DadoDeBaja" = @p0
     WHERE "Id" = @p1
     RETURNING "FechaDeModificacion";
     @p1 = 02ddf917-6f42-4f0c-8ce0-ec9b1bbe2759
     @p0 = True
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE NOT (t."DadoDeBaja") AND t."Codigo" = @codigo)
     @codigo = 'RN99990020'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
¿Existe RN99990020? Con el filtro: False; con IgnoreQueryFilters: True
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Rutas" AS r
         WHERE r."Codigo" = @codigoDeRuta)
     @codigoDeRuta = 'RN9999'
SQL> SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
     @codigo = 'RN99990020'
El alta: DomainException: Ya existe un tramo con el código RN99990020.
SQL (falló)> INSERT INTO "Tramos" ("Id", "AutorDeLaModificacion", "AutorDelAlta", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)
     RETURNING "DadoDeBaja", "FechaDeAlta", "FechaDeModificacion";
     @p0 = 0866b53d-039e-400b-85db-db92485c4a32
     @p1 = 'ana.carga'
     @p2 = 'ana.carga'
     @p3 = 'RN99990020'
     @p4 = 12.5
     @p5 = 0
     @p6 = NULL
     @p7 = 1
Sin preguntar: SqlState 23505, IX_Tramos_Codigo: duplicate key value violates unique constraint "IX_Tramos_Codigo"
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = b896461f-4a00-4fc2-91f2-06c7f173171b
SQL (falló)> DELETE FROM "Tramos"
     WHERE "Id" = @p0;
     @p0 = b896461f-4a00-4fc2-91f2-06c7f173171b
DELETE con la cuenta de la aplicación: SqlState 42501: permission denied for table Tramos
Filas en Tramos después del intento: 1
Sin identidad: InvalidOperationException: No hay autor: falta registrar IAutorActual con la identidad de quien escribe. Sin autor no se escribe.
Comandos SQL enviados: 0
La cuenta de la aplicación, sin autor: SqlState 23502, columna AutorDeLaModificacion: null value in column "AutorDeLaModificacion" of relation "Tramos" violates not-null constraint
Sin el disparador, QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2000-01-01T00:00:00.0000000+00:00 por ana.carga · modificación 2026-12-09T10:04:19.7321030+00:00 por ana.carga · baja = False
SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     LIMIT 1
     @id = 31637d44-bacd-4322-aa0a-a62d758ee3e9
SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "ProgresivaDestinoKm" = @p1
     WHERE "Id" = @p2
     RETURNING "FechaDeModificacion";
     @p2 = 31637d44-bacd-4322-aa0a-a62d758ee3e9
     @p0 = 'beto.carga'
     @p1 = 21
Cargado por QGIS, corregido por la aplicación: RN99990030 · alta 2026-12-09T10:04:19.8032210+00:00 por carla_qgis · modificación 2026-12-09T10:04:19.8195870+00:00 por beto.carga · baja = False
Cargado por la aplicación, corregido por QGIS: RN99990020 · alta 2026-12-09T10:04:19.8133690+00:00 por ana.carga · modificación 2026-12-09T10:04:19.8209330+00:00 por carla_qgis · baja = False
Mandó 2000-01-01; en la base: RN99990020 · alta 2026-12-09T10:04:19.8895290+00:00 por ana.carga · modificación 2026-12-09T10:04:19.8895290+00:00 por ana.carga · baja = False
Leer todos los tramos: DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
  Passed Baja_logica_desaparece_de_las_consultas_de_EF_y_queda_en_la_base [203 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
 SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "DadoDeBaja" = @p1
      WHERE "Id" = @p2
      RETURNING "FechaDeModificacion";
      @p2 = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
      @p0 = 'beto.carga'
      @p1 = True
 Las consultas de la aplicación:
 SQL> SELECT t."Codigo"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja")
   db.Tramos: RN99990020
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = 9670184e-a3a9-405f-ba85-dc69f7f5c0e3
   GetByIdAsync del dado de baja: null
 SQL> SELECT t."Codigo", t."DadoDeBaja"
      FROM "Tramos" AS t
   db.Tramos.IgnoreQueryFilters(): RN99990020 (baja = False), RN99990030 (baja = True)
 Lo que lee QGIS, por SQL y sin la aplicación:
   RN99990020 · DadoDeBaja = false · modificó ana.carga
   RN99990030 · DadoDeBaja = true · modificó beto.carga
  Passed Corregir_desde_la_aplicacion_cambia_la_ultima_modificacion_y_no_toca_el_alta [87 ms]
  Standard Output Messages:
 Después del alta:       RN99990020 · alta 2026-12-09T10:04:19.4394910+00:00 por ana.carga · modificación 2026-12-09T10:04:19.4394910+00:00 por ana.carga · baja = False
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = beaba762-7dbd-4812-bd5c-ea133578ffae
 SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "ProgresivaDestinoKm" = @p1, "Superficie" = @p2
      WHERE "Id" = @p3
      RETURNING "FechaDeModificacion";
      @p3 = beaba762-7dbd-4812-bd5c-ea133578ffae
      @p0 = 'beto.carga'
      @p1 = 13
      @p2 = 2
 Después de la corrección: RN99990020 · alta 2026-12-09T10:04:19.4394910+00:00 por ana.carga · modificación 2026-12-09T10:04:19.4449500+00:00 por beto.carga · baja = False
  Passed El_codigo_de_un_tramo_dado_de_baja_sigue_ocupado [76 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = 02ddf917-6f42-4f0c-8ce0-ec9b1bbe2759
 SQL> UPDATE "Tramos" SET "DadoDeBaja" = @p0
      WHERE "Id" = @p1
      RETURNING "FechaDeModificacion";
      @p1 = 02ddf917-6f42-4f0c-8ce0-ec9b1bbe2759
      @p0 = True
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE NOT (t."DadoDeBaja") AND t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 ¿Existe RN99990020? Con el filtro: False; con IgnoreQueryFilters: True
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN9999'
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Tramos" AS t
          WHERE t."Codigo" = @codigo)
      @codigo = 'RN99990020'
 El alta: DomainException: Ya existe un tramo con el código RN99990020.
 SQL (falló)> INSERT INTO "Tramos" ("Id", "AutorDeLaModificacion", "AutorDelAlta", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)
      RETURNING "DadoDeBaja", "FechaDeAlta", "FechaDeModificacion";
      @p0 = 0866b53d-039e-400b-85db-db92485c4a32
      @p1 = 'ana.carga'
      @p2 = 'ana.carga'
      @p3 = 'RN99990020'
      @p4 = 12.5
      @p5 = 0
      @p6 = NULL
      @p7 = 1
 Sin preguntar: SqlState 23505, IX_Tramos_Codigo: duplicate key value violates unique constraint "IX_Tramos_Codigo"
  Passed Falla_la_cuenta_de_la_aplicacion_no_puede_borrar_un_tramo_42501 [77 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = b896461f-4a00-4fc2-91f2-06c7f173171b
 SQL (falló)> DELETE FROM "Tramos"
      WHERE "Id" = @p0;
      @p0 = b896461f-4a00-4fc2-91f2-06c7f173171b
 DELETE con la cuenta de la aplicación: SqlState 42501: permission denied for table Tramos
 Filas en Tramos después del intento: 1
  Passed Falla_sin_autor_no_se_escribe [79 ms]
  Standard Output Messages:
 Sin identidad: InvalidOperationException: No hay autor: falta registrar IAutorActual con la identidad de quien escribe. Sin autor no se escribe.
 Comandos SQL enviados: 0
 La cuenta de la aplicación, sin autor: SqlState 23502, columna AutorDeLaModificacion: null value in column "AutorDeLaModificacion" of relation "Tramos" violates not-null constraint
  Passed Falla_sin_el_disparador_QGIS_firma_por_otro_y_elige_la_fecha [54 ms]
  Standard Output Messages:
 Sin el disparador, QGIS mandó «ana.carga» y 2000-01-01; en la base: RN99990030 · alta 2000-01-01T00:00:00.0000000+00:00 por ana.carga · modificación 2026-12-09T10:04:19.7321030+00:00 por ana.carga · baja = False
  Passed La_aplicacion_no_pisa_a_QGIS_ni_QGIS_a_la_aplicacion [87 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."AutorDeLaModificacion", t."AutorDelAlta", t."Codigo", t."DadoDeBaja", t."FechaDeAlta", t."FechaDeModificacion", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      LIMIT 1
      @id = 31637d44-bacd-4322-aa0a-a62d758ee3e9
 SQL> UPDATE "Tramos" SET "AutorDeLaModificacion" = @p0, "ProgresivaDestinoKm" = @p1
      WHERE "Id" = @p2
      RETURNING "FechaDeModificacion";
      @p2 = 31637d44-bacd-4322-aa0a-a62d758ee3e9
      @p0 = 'beto.carga'
      @p1 = 21
 Cargado por QGIS, corregido por la aplicación: RN99990030 · alta 2026-12-09T10:04:19.8032210+00:00 por carla_qgis · modificación 2026-12-09T10:04:19.8195870+00:00 por beto.carga · baja = False
 Cargado por la aplicación, corregido por QGIS: RN99990020 · alta 2026-12-09T10:04:19.8133690+00:00 por ana.carga · modificación 2026-12-09T10:04:19.8209330+00:00 por carla_qgis · baja = False
  Passed La_fecha_la_pone_la_base_aunque_quien_escribe_mande_otra [70 ms]
  Standard Output Messages:
 Mandó 2000-01-01; en la base: RN99990020 · alta 2026-12-09T10:04:19.8895290+00:00 por ana.carga · modificación 2026-12-09T10:04:19.8895290+00:00 por ana.carga · baja = False
  Passed Limite_un_codigo_mal_formado_que_entro_por_QGIS_hace_fallar_la_consulta_de_la_aplicacion [73 ms]
  Standard Output Messages:
 Leer todos los tramos: DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
app_tramos · superusuario = false · ¿es la aplicación? true
carla_qgis · superusuario = false · ¿es la aplicación? false
postgres · superusuario = true · ¿es la aplicación? true
Permisos sobre la tabla Tramos (information_schema.table_privileges):
  tramos_aplicacion · INSERT, SELECT, UPDATE
  tramos_qgis · INSERT, SELECT, UPDATE
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Para_la_base_es_la_aplicacion_quien_esta_en_el_rol_tramos_aplicacion [56 ms]
  Standard Output Messages:
 app_tramos · superusuario = false · ¿es la aplicación? true
 carla_qgis · superusuario = false · ¿es la aplicación? false
 postgres · superusuario = true · ¿es la aplicación? true
 Permisos sobre la tabla Tramos (information_schema.table_privileges):
   tramos_aplicacion · INSERT, SELECT, UPDATE
   tramos_qgis · INSERT, SELECT, UPDATE
Test Run Successful.
Total tests: 12
     Passed: 12
 Total time: 2.6086 Seconds
[rc=0]

```

### 9. Falla provocada: las pruebas con base, sin la variable (se muestran las primeras líneas)

```text
2026-12-09T10:04:20Z
$ dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests --no-build --filter FullyQualifiedName~TrazabilidadTests -nologo
  Skipped Alta_desde_la_aplicacion_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [16 ms]
  Skipped Alta_desde_QGIS_firma_con_la_cuenta_de_la_persona_aunque_la_fila_traiga_otro_autor [17 ms]
  Skipped Baja_logica_desaparece_de_las_consultas_de_EF_y_queda_en_la_base [17 ms]
  Skipped Corregir_desde_la_aplicacion_cambia_la_ultima_modificacion_y_no_toca_el_alta [17 ms]
  Skipped El_codigo_de_un_tramo_dado_de_baja_sigue_ocupado [17 ms]
  Skipped Falla_la_cuenta_de_la_aplicacion_no_puede_borrar_un_tramo_42501 [17 ms]
  Skipped Falla_sin_autor_no_se_escribe [17 ms]

```

### 10. Estado final: todas las pruebas, con base

```text
2026-12-09T10:04:21Z
$ dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx --no-build -nologo
Passed!  - Failed:     0, Passed:    40, Skipped:     0, Total:    40, Duration: 24 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 46 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 392 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

```

### 11. Fin

```text
2026-12-09T10:04:27Z
2026-12-09T10:04:27Z
```

### 12. El `Down` de la migración Trazabilidad, leído sin aplicarlo

```text
2026-12-09T13:02:43Z
$ dotnet ef migrations script Trazabilidad Inicial --project src/EJ-N2.11.Tramos.Infrastructure --startup-project src/EJ-N2.11.Tramos.WebAPI --no-build
START TRANSACTION;
DROP TRIGGER "TR_Tramos_Trazabilidad" ON "Tramos";
DROP FUNCTION tramos_trazabilidad();
REVOKE ALL ON "Zonas", "Rutas", "Tramos" FROM tramos_aplicacion, tramos_qgis;

ALTER TABLE "Tramos" DROP COLUMN "AutorDeLaModificacion";

ALTER TABLE "Tramos" DROP COLUMN "AutorDelAlta";

ALTER TABLE "Tramos" DROP COLUMN "DadoDeBaja";

ALTER TABLE "Tramos" DROP COLUMN "FechaDeAlta";

ALTER TABLE "Tramos" DROP COLUMN "FechaDeModificacion";

DELETE FROM "__EFMigrationsHistory"
WHERE "MigrationId" = '20261209100014_Trazabilidad';

COMMIT;


[rc=0]
```

### 13. Límite: `ExecuteUpdate` no pasa por el interceptor, y queda el autor anterior

```text
2026-12-09T13:02:51Z
$ dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests/EJ-N2.11.Tramos.Infrastructure.Tests.csproj --no-build --filter "Name=Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/tests/EJ-N2.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Después del alta:            RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.3735940+00:00 por ana.carga · baja = False
SQL> UPDATE "Tramos" AS t
     SET "Superficie" = @p
     WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
     @p = 2
     @id = d249a9c0-8f39-4266-b29f-432a4d3e7e33
ExecuteUpdate devolvió 1
Después de ExecuteUpdate:    RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.4580510+00:00 por ana.carga · baja = False

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Limite_ExecuteUpdate_no_pasa_por_el_interceptor_y_queda_el_autor_anterior [1 s]
  Standard Output Messages:
 Después del alta:            RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.3735940+00:00 por ana.carga · baja = False
 SQL> UPDATE "Tramos" AS t
      SET "Superficie" = @p
      WHERE NOT (t."DadoDeBaja") AND t."Id" = @id
      @p = 2
      @id = d249a9c0-8f39-4266-b29f-432a4d3e7e33
 ExecuteUpdate devolvió 1
 Después de ExecuteUpdate:    RN99990020 · alta 2026-12-09T13:02:54.3735940+00:00 por ana.carga · modificación 2026-12-09T13:02:54.4580510+00:00 por ana.carga · baja = False



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.9134 Seconds
[rc=0]
```

### 14. Estado final, con la prueba nueva

```text
2026-12-09T13:02:54Z
$ dotnet test tests/EJ-N2.11.Tramos.Infrastructure.Tests/EJ-N2.11.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~TrazabilidadTests" 2>&1 | grep -E "Passed!|Failed!|Failed "
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx --no-build -nologo 2>&1 | grep -E "Passed!|Failed!|Failed "
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 24 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    40, Skipped:     0, Total:    40, Duration: 76 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 671 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ dotnet test EJ-N2.11-Fecha-Autor-Baja.slnx --no-build -nologo --filter "Category!=Base" 2>&1 | grep -E "Passed!|Failed!|Failed "
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 56 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    40, Skipped:     0, Total:    40, Duration: 19 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 406 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
```
