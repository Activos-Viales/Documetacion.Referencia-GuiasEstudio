# EJ-N2.7 · Salida

Tres partes. La primera (pasos 1 a 7): el modelo y su configuración, sin base, corrida sobre la carpeta sin lo que suma la segunda; describe la carpeta en el paso de U-N2.1. La segunda (pasos 8 a 19): el proveedor de PostgreSQL, la primera migración, la actualización sobre una base vacía y la salida de la lectura sin seguimiento, corrida sobre la carpeta completa. La tercera (pasos 20 a 22): dos sondas, `Relational` sin la referencia directa y un código mal formado escrito por SQL.

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:27:16 a 03:27:37 (hora de Argentina; 06:27:16 a 06:27:37 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`. Paquetes de `Directory.Packages.props`, en la raíz del repo: `Microsoft.EntityFrameworkCore` 10.0.12; en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **La carpeta de esta parte** es la de hoy sin lo que suma la segunda: sin `DependencyInjection.cs` ni `Persistence/Migrations/` en Infrastructure, sin Npgsql ni `Relational` en su `.csproj`, sin la restricción `CK_Tramos_Superficie` en `TramoConfiguration.cs`, sin `Ruta.CambiarNombre` (ni sus dos pruebas), sin `ConBase/` ni `Migracion/` en las pruebas de Infrastructure, y con la WebAPI sin `Design` ni la llamada a `AddInfrastructure`. Es el estado del que copia EJ-N2.14. Con la carpeta completa, los pasos 3 y 4 dan otra cosa: los paquetes de la segunda parte y sus pruebas.
- **Red:** sólo para el restore de NuGet. **Base:** ninguna.
- **La falla provocada** cambia un archivo: el `diff` muestra la línea que se sumó, y la orden siguiente lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` del proyecto Domain, solo, y `sha256sum` de `Tramos.Domain.dll` | 0 | 0 avisos, 0 errores; huella `8350c99d…b0649e6` |
| 2 | `dotnet build` de la solución entera, con EF Core en Infrastructure | 0 | 0 avisos, 0 errores. Para Domain, `Skipping target "CoreCompile"`; la huella es la misma (`sha256sum -c`: OK) |
| 3 | `dotnet list … package` y `reference` | 0 | Domain no tiene paquetes. Infrastructure referencia sólo Application, y su único paquete directo es EF Core 10.0.12, sin proveedor |
| 4 | `dotnet test` | 0 | 54 pruebas en verde: 33 en Domain, 8 en Application, 11 en Infrastructure y 2 en WebAPI |
| 5 | `dotnet test` de Infrastructure, con la salida de cada prueba | 0 | 11 de 11. El modelo de zona, ruta y tramo como lo describe EF, y el error del contexto sin proveedor |
| 6 | **Falla provocada:** `[Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]` sobre `Tramo`, y `dotnet build` de Domain | **1** | `error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft'`. Se repone el archivo |
| 7 | Estado final, `dotnet test` | 0 | las 54 pruebas en verde |

## Lo que sirve a quien escribe

- **La entidad no se entera** (T-N2.1.1): el mapeo vive en `Infrastructure/Persistence/Configurations/`. Escrito en la entidad, con el atributo de EF Core, Domain no compila (paso 6), porque no referencia EF Core: para usarlo habría que sumarle el paquete, y eso es lo que el mapeo desde afuera evita.
- **Domain no se vuelve a compilar** (T-N2.1.2): misma huella SHA-256 antes y después de compilar Infrastructure con EF Core (pasos 1 y 2). La huella sirve para comparar dentro de una misma copia del repo.
- **Zona y Ruta van en el mismo Domain que el tramo,** con sus reglas en `Crear` (pruebas `ZonaYRutaTests`, con los ejemplos válidos e inválidos del diccionario). La prueba de Domain que sólo admite `System.*` sigue en verde.
- **La clave foránea que la clase no tiene:** `RutaCodigo` es una propiedad en la sombra (`Shadow FK` en el modelo). La completa el adaptador desde el código del tramo (`RN99990020` → `RN9999`).
- **Cómo se leyó el modelo sin base:** con un `ModelBuilder` vacío, sin las convenciones de EF, que aplica las tres configuraciones. Muestra sólo lo configurado: por eso dice `no field` y no hay tablas ni columnas, que son del proveedor relacional. La precisión 9,3 de las progresivas está configurada, pero `ToDebugString` no la imprime. El contexto real no arma su modelo sin proveedor: `No database provider has been configured for this DbContext`.
- **Los puertos ya tienen adaptador:** `TramoRepository` (prepara y no confirma), `ConsultaDeRutas` (la pregunta del alta, «¿existe la ruta?», y las rutas de una zona leídas sin seguimiento) y `UnidadDeTrabajo` (confirma con `SaveChangesAsync`). Ninguno se corrió: sin base no hay consulta. Su salida llega con la segunda parte.
- **Lo que esta parte no muestra:** los nombres de tabla y de columna, la restricción de catálogo de la superficie y qué valor rechaza la base sola. Necesitan el proveedor relacional.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T06:27:16+00:00

### 1. El Domain, compilado solo, y su huella
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj (in 64 ms).
  EJ-N2.7.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.93
[rc=0]

$ sha256sum src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
8350c99d8fefc2e51bc7c52de820b43156fe12bf455a0d09a73c6cb34b0649e6  src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
[rc=0]

### 2. La solución entera, con EF Core en Infrastructure: el Domain no se vuelve a compilar
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -m:1 -v n > /tmp/build.log
[rc=0]

$ grep -n 'CoreCompile:\|Skipping target "CoreCompile"\|Done Building Project.*(default targets)' /tmp/build.log
160:CoreCompile:
161:Skipping target "CoreCompile" because all output files are up-to-date with respect to the input files.
166:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj" (default targets).
169:CoreCompile:
193:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/EJ-N2.7.Tramos.Application.csproj" (default targets).
202:CoreCompile:
221:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/EJ-N2.7.Tramos.Contracts.csproj" (default targets).
230:CoreCompile:
256:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj" (default targets).
270:CoreCompile:
319:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Panel/EJ-N2.7.Tramos.Panel.csproj" (default targets).
333:CoreCompile:
376:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj" (default targets).
385:CoreCompile:
566:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/EJ-N2.7.Tramos.Application.Tests.csproj" (default targets).
575:CoreCompile:
754:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/EJ-N2.7.Tramos.Domain.Tests.csproj" (default targets).
763:CoreCompile:
956:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj" (default targets).
965:CoreCompile:
1484:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/EJ-N2.7.Tramos.WebAPI.Tests.csproj" (default targets).
1485:Done Building Project "/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx" (default targets).
[rc=0]

$ tail -n 5 /tmp/build.log
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.17
[rc=0]

$ sha256sum -c /tmp/huella-antes
src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll: OK
[rc=0]

### 3. Referencias y paquetes de Domain e Infrastructure
$ dotnet list src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj reference
Project reference(s)
--------------------
../EJ-N2.7.Tramos.Application/EJ-N2.7.Tramos.Application.csproj
[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Infrastructure' has the following package references
   [net10.0]: 
   Top-level Package                    Requested   Resolved
   > Microsoft.EntityFrameworkCore      10.0.12     10.0.12 

[rc=0]

### 4. Las pruebas de cada capa
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.A total of 1 test files matched the specified pattern.


Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 27 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 39 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 192 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 502 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 5. El modelo, sin proveedor y sin base: las pruebas de Infrastructure, con su salida
$ dotnet test tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj --no-build --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 11 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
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

  Passed Cada_entidad_tiene_su_clave [6 ms]
  Passed El_codigo_del_tramo_es_unico_admite_nulo_y_se_guarda_como_texto_de_10 [2 ms]
  Passed El_modelo_completo_como_lo_describe_EF [8 ms]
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
  Passed Sin_proveedor_el_contexto_no_arma_su_modelo [39 ms]
  Standard Output Messages:
 No database provider has been configured for this DbContext. A provider can be configured by overriding the 'DbContext.OnConfiguring' method or by using 'AddDbContext' on the application service provider. If 'AddDbContext' is used, then also ensure that your DbContext type accepts a DbContextOptions<TContext> object in its constructor and passes it to the base constructor for DbContext.


Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Zona_ruta_y_tramo_estan_en_Domain_y_Domain_no_referencia_EF_Core [1 ms]
  Standard Output Messages:
 Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections


  Passed Infrastructure_solo_depende_de_Application_y_Domain [1 ms]

Test Run Successful.
Total tests: 11
     Passed: 11
 Total time: 0.5482 Seconds
[rc=0]

### 6. Falla provocada: el mapeo escrito dentro de la entidad (un atributo de EF Core en Tramo)
$ cp src/EJ-N2.7.Tramos.Domain/Tramo.cs /tmp/Tramo.cs
[rc=0]

$ sed -i 's|^public class Tramo$|[Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]\npublic class Tramo|' src/EJ-N2.7.Tramos.Domain/Tramo.cs
[rc=0]

$ diff /tmp/Tramo.cs src/EJ-N2.7.Tramos.Domain/Tramo.cs
6a7
> [Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]
[rc=1]

$ dotnet build src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/Tramo.cs(7,12): error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj]

Build FAILED.

/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/Tramo.cs(7,12): error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:00.69
[rc=1]

$ cp /tmp/Tramo.cs src/EJ-N2.7.Tramos.Domain/Tramo.cs
[rc=0]

### 7. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N2.7.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.7.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    33, Skipped:     0, Total:    33, Duration: 20 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N2.7.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.7.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.7.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.7.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N2.7.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 289 ms - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N2.7.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 59 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 75 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:27:37+00:00
```

## Segunda parte · Qué se corrió

- **Fecha:** 2026-12-09, de 03:27:37 a 03:28:23 (hora de Argentina; 06:27:37 a 06:28:23 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`; `dotnet --version` da 10.0.403. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18 con PostGIS 3.7).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo: en Infrastructure, `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3; en la WebAPI, `Microsoft.EntityFrameworkCore.Design` 10.0.12. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz.
- **La migración** se generó antes, con la misma imagen y sin base, con esta orden; los tres archivos se copiaron a `src/EJ-N2.7.Tramos.Infrastructure/Persistence/Migrations/` sin editarlos:

```bash
dotnet ef migrations add Inicial --project src/EJ-N2.7.Tramos.Infrastructure \
  --startup-project src/EJ-N2.7.Tramos.WebAPI --output-dir Persistence/Migrations
```

- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-7-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n2-7-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-7-pg
```

- **Las dos bases:** `tramos` es la de la aplicación y de `dotnet ef` (variable `ConnectionStrings__Tramos`); `tramos_pruebas`, la de las pruebas (variable `ConnectionStrings__TramosPruebas`), que cada prueba borra y vuelve a crear. El usuario y la clave son los del contenedor de prueba, ILUSTRATIVOS.
- **Red:** el SDK usa la red del contenedor de la base, y sale a internet sólo para el restore de NuGet y de la herramienta. **Volúmenes:** ninguno.
- **Las fallas provocadas** no cambian ningún archivo: dos son pruebas que esperan el error de la base, y la tercera corre las pruebas con base sin la variable.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas.

## Segunda parte · Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 8 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 9 | `dotnet list … package` y `grep UseNpgsql` | 0 | Domain y Application, sin paquetes. Infrastructure: EF Core 10.0.12, Relational 10.0.12 y Npgsql 10.0.3. WebAPI: sólo Design; por Infrastructure le llegan EF Core y Relational en 10.0.12. `UseNpgsql`, en una sola línea de código: `DependencyInjection.cs:22` |
| 10 | `dotnet test --filter "Category!=Base"` | 0 | 60 en verde, sin base: 36 en Domain, 8 en Application, 14 en Infrastructure y 2 en WebAPI |
| 11 | `dotnet tool restore` y `dotnet ef dbcontext info` | 0 | `Provider name: Npgsql.EntityFrameworkCore.PostgreSQL`, `Database name: tramos` |
| 12 | `dotnet ef migrations script` | 0 | el SQL de `Inicial`, para leer antes de aplicar |
| 13 | `dotnet ef migrations list` | 0 | la base no existe (error de conexión en el registro); `Inicial (Pending)` |
| 14 | `dotnet ef database update` y `migrations list` | 0 | `CREATE DATABASE tramos`, la tabla del historial, las tres tablas, los cuatro índices y la fila del historial; `Inicial`, aplicada |
| 15 | `dotnet ef database update`, otra vez | 0 | `No migrations were applied. The database is already up to date.` |
| 16 | `dotnet ef migrations has-pending-model-changes` | 0 | `No changes have been made to the model since the last migration.` |
| 17 | `dotnet test` de Infrastructure, `--filter "Category=Base"`, con la salida de cada prueba | 0 | 7 de 7 contra PostgreSQL, con dos fallas provocadas: sin migrar, **42P01**; superficie 9, **23514** |
| 18 | **Falla provocada:** las mismas 7, sin la variable de la conexión | 0 | las 7 quedan ignoradas (`Skipped`), no fallan |
| 19 | Estado final, `dotnet test` | 0 | 67 en verde: 36, 8, 21 y 2 |

## Segunda parte · Lo que sirve a quien escribe

- **El proveedor** (T-N2.2.1, «¿qué paquete cambio?»). Cambian un paquete, `Npgsql.EntityFrameworkCore.PostgreSQL` en Infrastructure, y una línea, `opciones.UseNpgsql(…)` en `AddInfrastructure`. `Program.cs` llama a `AddInfrastructure` con la cadena `Tramos` y no nombra el motor. Domain y Application siguen sin paquetes (paso 9), y el caso de uso del alta corre contra PostgreSQL sin cambiar una línea (paso 17).
- **`Relational` va directo en Infrastructure.** El proveedor pide `Relational` desde una versión mínima más vieja que la de EF Core, y NuGet toma esa mínima. Con la referencia directa queda en 10.0.12, también en la WebAPI, que la recibe por Infrastructure (paso 9).
- **La migración y la instantánea** (T-N2.3.1). `…_Inicial.cs` tiene `Up` (crea `Zonas`, `Rutas` y `Tramos`, con sus claves, las foráneas `RESTRICT`, la restricción de catálogo y cuatro índices) y `Down` (borra las tres tablas). `TramosDbContextModelSnapshot.cs` es el modelo completo, en código: con él, la próxima migración se calcula por diferencia. El script (paso 12) trae la tabla del historial, `__EFMigrationsHistory`, y la fila de `Inicial` con la versión de EF Core, todo dentro de `START TRANSACTION; … COMMIT;`.
- **«¿Cómo se entera la base?»** No se entera sola. Con la base vacía y la migración pendiente, el primer `INSERT` falla: `DbUpdateException`, y adentro la base responde **42P01**, `relation "Zonas" does not exist` (paso 17, falla provocada). `dotnet ef database update` crea la base si no existe y le aplica lo que dice el script (paso 14); la segunda vez no aplica nada (paso 15).
- **Cómo encuentra `dotnet ef` el contexto:** arranca el proyecto de inicio, la WebAPI, y toma el contexto de sus servicios, ya configurado con el proveedor y la cadena (paso 11). La cadena llega por la variable de entorno. Sin ella, `AddInfrastructure` lanza una excepción que nombra la variable cuando alguien pide el contexto (es lo que dice el código; esa corrida no se capturó: SIN VERIFICAR).
- **Lo que guardó la base de la restricción:** `CHECK (("Superficie" = ANY (ARRAY[1, 2])))`, que es como PostgreSQL reescribe el `IN (1, 2)` de la migración. Una fila con superficie 9, escrita con SQL sin pasar por `Tramo.Crear` (como desde QGIS), la rechaza la base: `PostgresException`, **SqlState 23514**, restricción `CK_Tramos_Superficie`. La misma fila con superficie 2 entra (paso 17, falla provocada).
- **La lectura sin seguimiento** (T-N2.1.5, `ConsultaDeRutas.DeLaZonaAsync`), con su contraste:

  | | Sin seguimiento (`AsNoTracking`) | Con seguimiento |
  | --- | --- | --- |
  | SQL | `SELECT … WHERE r."ZonaId" = @zonaId ORDER BY r."Codigo"` | el mismo, con la zona como constante (`= 1`), porque la consulta del contraste la escribe literal |
  | Estado de cada ruta | `Detached` | `Unchanged` |
  | Entidades que sigue el contexto | 0 | 2 |
  | ¿La misma ruta, leída dos veces, es el mismo objeto? | `False` | — |
  | Cambiar el nombre y guardar | `SaveChangesAsync` devuelve **0**, sin SQL ni error, y la base sigue con el nombre viejo (falla provocada) | `Modified`; `UPDATE "Rutas" SET "Nombre" = @p0 WHERE "Codigo" = @p1`, 1 fila |

- **El alta con los adaptadores reales** (H4 del caso, HC-2): el caso de uso pregunta primero si la ruta existe (`SELECT EXISTS … "Rutas"`), después si el código ya está (`SELECT EXISTS … "Tramos"`) y, al confirmar, manda un `INSERT` con las seis columnas; `RutaCodigo = 'RN9999'` lo completó el adaptador. Con la ruta `RN1234`, que no existe, sale sólo la primera pregunta y una `DomainException`, «La ruta RN1234 no existe.», sin `INSERT`.
- **El registro del SQL:** las pruebas lo imprimen con los valores de los parámetros, porque leen el comando que ejecutó EF Core. `dotnet ef` lo imprime con el registro de la aplicación, que no muestra valores.
- **Lo que esta parte no muestra:** una segunda migración (EJ-N2.8); el script idempotente y el *bundle* (T-N2.3.2); `EnsureCreated` frente a migrar (EJ-N2.13); la semilla dentro de la migración (U-N2.4), y la geometría (EJ-N2.10).

## Segunda parte · Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base. La salida de cada prueba con base aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) cambian en cada corrida.

```text
2026-12-09T06:27:37+00:00
base lista a los 0 s

### 8. La solución entera, con el proveedor en Infrastructure: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj (in 1.78 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/EJ-N2.7.Tramos.WebAPI.Tests.csproj (in 1.78 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/EJ-N2.7.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/EJ-N2.7.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Panel/EJ-N2.7.Tramos.Panel.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/EJ-N2.7.Tramos.Contracts.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/EJ-N2.7.Tramos.Application.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj (in 4.4 sec).
  EJ-N2.7.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N2.7.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.7.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N2.7.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N2.7.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.7.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N2.7.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N2.7.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N2.7.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.96
[rc=0]

### 9. Qué cambió con el proveedor: paquetes por proyecto y la única línea que nombra el motor
$ dotnet list src/EJ-N2.7.Tramos.Domain/EJ-N2.7.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.Application/EJ-N2.7.Tramos.Application.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Application' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Infrastructure' has the following package references
   [net10.0]: 
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  

[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.WebAPI' has the following package references
   [net10.0]: 
   Top-level Package                           Requested   Resolved
   > Microsoft.EntityFrameworkCore.Design      10.0.12     10.0.12 

[rc=0]

$ dotnet list src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj package --include-transitive | grep -E "EntityFrameworkCore|Npgsql "
   > Microsoft.EntityFrameworkCore.Design      10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore                   10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions      10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers         10.0.12 
   > Microsoft.EntityFrameworkCore.Relational        10.0.12 
   > Npgsql                                          10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL           10.0.3  
[rc=0]

$ grep -rn --include=*.cs UseNpgsql src
src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs:20:        // organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs:22:        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(
[rc=0]

### 10. Las pruebas que no piden base
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 23 ms - Tramos.Application.Tests.dll (net10.0)

Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 49 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 471 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 11. La herramienta local y el contexto que ve desde el proyecto de inicio
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

Restore was successful.
[rc=0]

$ dotnet ef dbcontext info --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
Type: Tramos.Infrastructure.Persistence.TramosDbContext
Provider name: Npgsql.EntityFrameworkCore.PostgreSQL
Database name: tramos
Data source: tcp://localhost:5432
Options: None
[rc=0]

### 12. Leer antes de aplicar: el SQL de la migración Inicial
$ dotnet ef migrations script --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE "Zonas" (
    "Id" integer NOT NULL,
    "Nombre" character varying(60) NOT NULL,
    CONSTRAINT "PK_Zonas" PRIMARY KEY ("Id")
);

CREATE TABLE "Rutas" (
    "Codigo" character varying(6) NOT NULL,
    "Nombre" character varying(100) NOT NULL,
    "ZonaId" integer NOT NULL,
    CONSTRAINT "PK_Rutas" PRIMARY KEY ("Codigo"),
    CONSTRAINT "FK_Rutas_Zonas_ZonaId" FOREIGN KEY ("ZonaId") REFERENCES "Zonas" ("Id") ON DELETE RESTRICT
);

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

CREATE INDEX "IX_Rutas_ZonaId" ON "Rutas" ("ZonaId");

CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON "Tramos" ("Codigo");

CREATE INDEX "IX_Tramos_RutaCodigo" ON "Tramos" ("RutaCodigo");

CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON "Zonas" ("Nombre");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261209052518_Inicial', '10.0.12');

COMMIT;


[rc=0]

### 13. La base todavía no existe: la migración está pendiente
$ dotnet ef migrations list --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
20261209052518_Inicial (Pending)
[rc=0]

### 14. Actualización local: dotnet ef database update crea la base vacía y le aplica Inicial
$ dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
fail: Microsoft.EntityFrameworkCore.Database.Connection[20004]
      An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
An error occurred using the connection to database 'tramos' on server 'tcp://localhost:5432'.
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (77ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE DATABASE tramos;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (4ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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

$ dotnet ef migrations list --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (21ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT "MigrationId", "ProductVersion"
      FROM "__EFMigrationsHistory"
      ORDER BY "MigrationId";
20261209052518_Inicial
[rc=0]

### 15. Una segunda actualización no aplica nada
$ dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (10ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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

### 16. Ningún cambio del modelo quedó sin migrar
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 17. Las pruebas con base: la base sin migrar, la migración, el alta, la lectura sin seguimiento y la restricción (con la salida de cada prueba)
$ dotnet test tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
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
     @p0 = 4a971494-5082-4d86-a396-d69514c1eccd
     @p1 = 'RN99990030'
     @p2 = 20
     @p3 = 12.5
     @p4 = 'RN9999'
     @p5 = 2
Tramo RN99990030, estado después del alta: Unchanged; RutaCodigo = RN9999

  Passed El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [1 s]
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
      @p0 = 4a971494-5082-4d86-a396-d69514c1eccd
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
     @p0 = cd0ffa47-537d-4e29-b843-52f6afd3dcb9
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

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [343 ms]
  Standard Output Messages:
 SQL> SELECT EXISTS (
          SELECT 1
          FROM "Rutas" AS r
          WHERE r."Codigo" = @codigoDeRuta)
      @codigoDeRuta = 'RN1234'
 DomainException: La ruta RN1234 no existe.
 SQL> SELECT count(*)::int
      FROM "Tramos" AS t


  Passed Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [325 ms]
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


  Passed Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [115 ms]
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


  Passed Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [130 ms]
  Standard Output Messages:
 SQL (falló)> INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
      VALUES (@p0, @p1, @p2, 20, 25, 'RN9999')
      @p0 = cd0ffa47-537d-4e29-b843-52f6afd3dcb9
      @p1 = 'RN99990040'
      @p2 = 9
 Superficie 9: SqlState 23514, restricción CK_Tramos_Superficie: new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
 Superficie 2: entró (1 fila)


  Passed Migrar_crea_la_base_le_aplica_Inicial_y_una_segunda_vez_no_aplica_nada [147 ms]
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



Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 4.2319 Seconds
[rc=0]

### 18. Falla provocada: las pruebas con base, sin la variable de la conexión
$ env -u ConnectionStrings__TramosPruebas dotnet test tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj --no-build --filter "Category=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped Contraste_leida_con_seguimiento_el_mismo_cambio_sale_en_un_UPDATE [12 ms]
  Skipped El_alta_con_el_caso_de_uso_pregunta_por_la_ruta_y_por_el_codigo_y_confirma_un_INSERT [13 ms]
  Skipped El_alta_con_una_ruta_que_no_existe_se_rechaza_sin_escribir [13 ms]
  Skipped Falla_las_rutas_leidas_sin_seguimiento_no_se_guardan_si_cambian [13 ms]
  Skipped Falla_sin_migrar_la_base_vacia_no_tiene_tablas_y_el_primer_INSERT_da_42P01 [13 ms]
  Skipped Falla_una_superficie_fuera_del_catalogo_escrita_por_SQL_la_rechaza_la_base_con_23514 [13 ms]
  Skipped Migrar_crea_la_base_le_aplica_Inicial_y_una_segunda_vez_no_aplica_nada [13 ms]

Skipped! - Failed:     0, Passed:     0, Skipped:     7, Total:     7, Duration: 13 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 19. Estado final: todas las pruebas, con base
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 35 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 32 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 404 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 3 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:28:23+00:00
```

## Tercera parte · Qué se corrió

Dos sondas sobre la carpeta completa, que no cambian nada del ejemplo: la primera quita una línea de un `.csproj` y la repone en el mismo paso; la segunda es un programa de un solo archivo que vive fuera del repo, en `/tmp`.

- **Fecha:** 2026-12-09, de 10:17:40 a 10:18:10 (hora de Argentina; 13:17:40 a 13:18:10 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; la base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`.
- **Los contenedores** son los de la segunda parte, con las mismas órdenes y las mismas dos variables de conexión.
- **Paso 21:** se borra de Infrastructure la línea `<PackageReference Include="Microsoft.EntityFrameworkCore.Relational" />`, se compila, se miran las versiones y se corren las pruebas; después se repone el archivo y se compila otra vez.
- **Paso 22:** el programa `LeerCodigoMalFormado.cs` (se escribe con `cat > /tmp/sonda/LeerCodigoMalFormado.cs`; su texto está en la salida) referencia Infrastructure con `#:project` y se corre con `dotnet run`. Borra y migra la base de las pruebas (`tramos_pruebas`), escribe con SQL una zona, una ruta y dos tramos, uno con el código `RX12`, y lee de seis maneras. Un programa de un solo archivo se publica con AOT por omisión, y con AOT EF Core no arma el modelo: la línea `#:property PublishAot=false` lo apaga.
- **En las líneas `$`** se ven las órdenes tal como se escriben, con sus comillas.

## Tercera parte · Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 20 | Con la referencia directa, como está en el repo | 0 | Infrastructure: EF Core 10.0.12, Relational 10.0.12, Npgsql 10.0.3 |
| 21 | **Sonda:** Infrastructure sin la referencia directa a Relational | 0 | 0 avisos y 0 errores. Relational queda en **10.0.4** en Infrastructure y en sus pruebas, y en **10.0.12** en la WebAPI (la trae `Design`). Las 67 pruebas pasan. Repuesta la línea, vuelve a 10.0.12 |
| 22 | **Sonda:** un código mal formado, escrito por SQL, leído con el mapeo | 0 | La base acepta `RX12`. Contar y buscar el tramo sano andan; leer todos los tramos, con o sin seguimiento, y proyectar el código fallan con la `DomainException` de `CodigoDeTramo.Crear`, sin envolver; proyectar otra columna anda |

## Tercera parte · Lo que sirve a quien escribe

- **La trampa de versiones, medida.** Sin la referencia directa, NuGet deja `Relational` en la mínima que pide el proveedor, 10.0.4, con EF Core en 10.0.12. Y no avisa: compila con 0 avisos, las 67 pruebas pasan, y la misma solución queda con dos versiones de `Relational`. Infrastructure y sus pruebas tienen la 10.0.4. La WebAPI tiene la 10.0.12, porque `Microsoft.EntityFrameworkCore.Design` la pide en su versión. Los `.deps.json` lo confirman (paso 21).
- **El código mal formado** (la regla que la base no comprueba):
  - la base acepta la fila con `RX12` (`character varying(10)`, sin restricción de formato);
  - las consultas que no materializan el código andan: `CountAsync` da 2, la búsqueda del tramo sano por su código da `RN99990020` y la proyección de otra columna da 2;
  - toda consulta que lee el código de esa fila falla: leer todos los tramos, sin seguimiento y con seguimiento, y también la proyección `Select(t => t.Codigo)`;
  - el llamador ve la excepción del dominio tal cual, `Tramos.Domain.DomainException: El código de tramo «RX12» no tiene el formato esperado…`, sin otra excepción de EF Core que la envuelva y sin excepción interna.
- **Lo que no muestra:** qué responde la API, porque este paso del ejemplo no tiene una ruta que lea tramos; la escritura desde QGIS de verdad (aquí se imita con SQL).

## Tercera parte · Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T13:17:40+00:00
### 20. Con la referencia directa a Relational, como está en el repo
$ dotnet --version
10.0.403
[rc=0]
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -v q -nologo | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.36
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive | grep -E 'EntityFrameworkCore|Npgsql'
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  
[rc=0]
### 21. Sonda: Relational sin la referencia directa (se quita la línea y después se repone)
$ sed -i '/<PackageReference Include="Microsoft.EntityFrameworkCore.Relational" \/>/d' src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj && diff /tmp/infra.csproj.bak src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
21d20
<     <PackageReference Include="Microsoft.EntityFrameworkCore.Relational" />
[rc=1]
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo 2>&1 | grep -E 'warning|error|Warning\(s\)|Error\(s\)' | sort -u
    0 Error(s)
    0 Warning(s)
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive | grep -E 'EntityFrameworkCore|Npgsql'
   > Microsoft.EntityFrameworkCore              10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL      10.0.3      10.0.3  
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                   10.0.4  
   > Npgsql                                                     10.0.3  
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.WebAPI/EJ-N2.7.Tramos.WebAPI.csproj package --include-transitive | grep -E 'EntityFrameworkCore|Npgsql'
   > Microsoft.EntityFrameworkCore.Design      10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore                   10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions      10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers         10.0.12 
   > Microsoft.EntityFrameworkCore.Relational        10.0.12 
   > Npgsql                                          10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL           10.0.3  
[rc=0]
$ dotnet list tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj package --include-transitive | grep -E 'EntityFrameworkCore|Npgsql'
   > Microsoft.EntityFrameworkCore                              10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                   10.0.4  
   > Npgsql                                                     10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL                      10.0.3  
[rc=0]
$ grep -h -o 'Microsoft.EntityFrameworkCore.Relational/[0-9.]*' src/EJ-N2.7.Tramos.WebAPI/bin/Debug/net10.0/*.deps.json tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/*.deps.json | sort | uniq -c
      2 Microsoft.EntityFrameworkCore.Relational/10.0.12
      2 Microsoft.EntityFrameworkCore.Relational/10.0.4
[rc=0]
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build 2>&1 | grep -E '^(Passed|Failed)!|error' 
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 26 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 31 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 436 ms - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
$ cp /tmp/infra.csproj.bak src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj && dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -v q -nologo | tail -4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.57
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive | grep -E 'Relational'
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
[rc=0]
### 22. Sonda: un código mal formado, escrito por SQL (como desde QGIS), y leído con el mapeo
$ cat /tmp/sonda/LeerCodigoMalFormado.cs
#:project /repo/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure
// Un programa de un solo archivo se publica con AOT por omisión, y AOT no arma el modelo de EF Core: se apaga.
#:property PublishAot=false
using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;

// Una base nueva y migrada; dos tramos escritos con SQL, sin pasar por Tramo.Crear: uno sano y uno con «RX12».
var opciones = new DbContextOptionsBuilder<TramosDbContext>()
    .UseNpgsql(Environment.GetEnvironmentVariable("ConnectionStrings__TramosPruebas")).Options;
await using (var db = new TramosDbContext(opciones))
{
    await db.Database.EnsureDeletedAsync();
    await db.Database.MigrateAsync();
    var filas = await db.Database.ExecuteSqlRawAsync("""
        INSERT INTO "Zonas" ("Id", "Nombre") VALUES (1, 'Zona Norte');
        INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId") VALUES ('RN9999', 'Ruta de ejemplo', 1);
        INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
        VALUES (gen_random_uuid(), 'RN99990020', 1, 0, 12.5, 'RN9999'),
               (gen_random_uuid(), 'RX12', 1, 12.5, 20, NULL);
        """);
    Console.WriteLine($"Filas escritas por SQL: {filas} (la base aceptó «RX12»)");
}

await Probar("Contar los tramos", db => db.Tramos.CountAsync());
await Probar("Buscar el tramo sano por su código", async db =>
    (await db.Tramos.AsNoTracking().SingleAsync(t => t.Codigo == CodigoDeTramo.Crear("RN99990020"))).Codigo!.Valor);
await Probar("Leer todos los tramos, sin seguimiento", async db => (await db.Tramos.AsNoTracking().ToListAsync()).Count);
await Probar("Leer todos los tramos, con seguimiento", async db => (await db.Tramos.ToListAsync()).Count);
await Probar("Proyectar sólo el código", async db => (await db.Tramos.Select(t => t.Codigo).ToListAsync()).Count);
await Probar("Proyectar sin el código", async db => (await db.Tramos.Select(t => t.ProgresivaDestinoKm).ToListAsync()).Count);

async Task Probar<T>(string que, Func<TramosDbContext, Task<T>> consulta)
{
    await using var db = new TramosDbContext(opciones);
    try
    {
        Console.WriteLine($"{que}: {await consulta(db)}");
    }
    catch (Exception error)
    {
        Console.WriteLine($"{que}: FALLA");
        for (var e = error; e is not null; e = e.InnerException)
            Console.WriteLine($"  {e.GetType().FullName}: {e.Message}");
    }
}
[rc=0]
$ dotnet run /tmp/sonda/LeerCodigoMalFormado.cs 2>&1 | grep -v -E '^\s*$'
Filas escritas por SQL: 4 (la base aceptó «RX12»)
Contar los tramos: 2
Buscar el tramo sano por su código: RN99990020
Leer todos los tramos, sin seguimiento: FALLA
  Tramos.Domain.DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
Leer todos los tramos, con seguimiento: FALLA
  Tramos.Domain.DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
Proyectar sólo el código: FALLA
  Tramos.Domain.DomainException: El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).
Proyectar sin el código: 2
[rc=0]
2026-12-09T13:18:10+00:00
```
