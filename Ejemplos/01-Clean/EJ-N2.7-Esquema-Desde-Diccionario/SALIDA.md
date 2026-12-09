# EJ-N2.7 · Salida

Dos partes, cada una con sus corridas. La **primera** (modelo y configuración sin base; fase 1202, eslabón 2) va desde aquí hasta la raya. La **segunda** (proveedor de PostgreSQL, primera migración, actualización local sobre base vacía en PostGIS y lectura sin seguimiento; eslabón 4) va después, en las secciones «Segunda parte».

## Qué se corrió

- **Fecha:** 2026-12-09, de 00:23:49 a 00:24:15 (hora de Argentina; el contenedor la muestra en UTC).
- **Turno:** 900, perfil `prioritario`, 2 CPU y 4 GB; cerrado «terminado». Antes, el turno 898 (una sonda fuera de `RG/`: el contexto sin proveedor y el `ModelBuilder` sin convenciones) y el 899 (la misma corrida, sin la prueba que imprime el modelo).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con `--user` del usuario y `HOME=/tmp`. SDK 10.0.403. Paquetes: `Microsoft.EntityFrameworkCore` 10.0.12 (de la raíz); en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0.
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg` (los archivos de EJ-N1.12, EJ-N1.13 y de este ejemplo, todavía sin commit). La falla se provocó en la copia.
- **Red:** sólo para el restore de NuGet. **Base:** ninguna; no se creó ningún volumen.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` del `Domain` de EJ-N1.12, solo, y `sha256sum` de `Tramos.Domain.dll` | 0 | `7ff5cb2b…2604f0` |
| 2 | `dotnet build` de la solución de EJ-N2.7, con `-v n` | 0 | 0 avisos, 0 errores. Para el `Domain` de EJ-N1.12: `Skipping target "CoreCompile"`; la huella es la misma (`sha256sum -c`: OK) |
| 3 | `dotnet list … reference` y `package` | 0 | `Infrastructure` → los dos `Domain`; único paquete directo, EF Core 10.0.12 (sin `Relational` ni proveedor); el `Domain` de EJ-N1.12 no tiene paquetes |
| 4 | `dotnet test` | 0 | 9 de 9 en verde; la descripción del modelo y el error del contexto sin proveedor, en la salida |
| 5 | **Falla provocada:** `[Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]` sobre `Tramo`, y `dotnet build` del `Domain` | **1** | `error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft'`. Se restauró el original (`diff` vacío) |

## Lo que sirve a quien escribe

- **La entidad no se entera** (T-N2.1.1): el mapeo vive en `Configurations/`. Si se lo quiere escribir en la entidad, con el atributo de EF, el `Domain` no compila (paso 5), porque no referencia EF Core. Para usarlo habría que sumar el paquete a `Domain`: eso es lo que el mapeo desde afuera evita.
- **Domain no se recompila** (T-N2.1.2; la verificación de C, «Domain no cambia de huella»): misma huella SHA-256 antes y después de compilar Infrastructure con EF Core (pasos 1 y 2), como `LAB/capturas/L16`.
- **La clave foránea que la clase no tiene:** `RutaCodigo` es una propiedad en la sombra (`Shadow FK` en el modelo). La completa el adaptador desde el código del tramo (`RN99990020` → `RN9999`).
- **Cómo se leyó el modelo sin base:** con un `ModelBuilder` vacío, **sin las convenciones de EF**, que aplica las tres configuraciones. Muestra sólo lo configurado: por eso dice `no field`, y no hay tablas ni columnas, que son del proveedor relacional. El contexto real (`TramosDbContext`) no arma su modelo sin proveedor: la prueba lo muestra con su error, `No database provider has been configured for this DbContext`.
- **Lo que esta parte no muestra:** los nombres de tabla y de columna, la precisión 9,3 de las progresivas (está configurada, pero `ToDebugString` no la imprime), la restricción de catálogo de la superficie (hoy un entero sin verificación) y «qué valor rechaza la base sola». Todo eso sale con el proveedor y la migración, en la segunda parte.
- **El repositorio prepara y no confirma:** `AddAsync` no llama a `SaveChangesAsync`; la confirmación es T-N2.1.3. No se corrió: sin base no hay consulta.

## Cómo se reproduce

La orden de `docker run` (el turno la lanzó con 2 CPU y 4 GB; `RG/` en sólo lectura y el guion en `/guion`):

```bash
docker run --rm --cpus 2 --memory 4g --user $(id -u):$(id -g) -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/ej-n2.7.sh
```

El guion, tal cual:

```bash
#!/bin/bash
# EJ-N2.7, primera parte — zona, ruta y tramo modelados y configurados desde el diccionario, sin base (fase 1202, eslabón 2).
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
run find EJ-N2.7-Esquema-Desde-Diccionario -type f -not -path '*/bin/*' -not -path '*/obj/*'

D=EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain
DLL=$D/bin/Debug/net10.0/Tramos.Domain.dll
paso "1. Domain de EJ-N1.12, compilado solo, y su huella"
run dotnet build $D/EJ-N1.12.Tramos.Domain.csproj -nologo
run sha256sum $DLL
sha256sum $DLL > /tmp/huella-antes

cd EJ-N2.7-Esquema-Desde-Diccionario
paso "2. La solución de EJ-N2.7 (Domain de EJ-N1.12, Domain.Red, Infrastructure con EF Core y pruebas)"
echo '$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo -v n > /tmp/build.log'; dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo -v n > /tmp/build.log 2>&1; echo "[rc=$?]"
echo "--- lo que dice MSBuild de Tramos.Domain (EJ-N1.12):"
grep -n 'Skipping target "CoreCompile"\|Done Building Project\|^ *CoreCompile:' /tmp/build.log | sed "s|/tmp/rg/Ejemplos/01-Clean/|…/|g" | head -40
echo "--- final del registro:"
tail -n 8 /tmp/build.log
cd ..
run sha256sum $DLL
echo "--- comparación con la huella de antes:"
run sha256sum -c /tmp/huella-antes
cd EJ-N2.7-Esquema-Desde-Diccionario

paso "3. Referencias y paquetes"
run dotnet list src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj reference
run dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj reference
run dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive
run dotnet list ../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj package

paso "4. Las pruebas: el modelo sin proveedor y sin base"
run dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build --logger "console;verbosity=detailed"

cd ..
paso "5. Falla provocada: el mapeo escrito dentro de la entidad (atributo de EF Core en Tramo)"
T=$D/Tramo.cs
cp $T /tmp/Tramo.original
sed -i 's|^public class Tramo$|[Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]\npublic class Tramo|' $T
run diff /tmp/Tramo.original $T
run dotnet build $D/EJ-N1.12.Tramos.Domain.csproj -nologo
cp /tmp/Tramo.original $T
run diff /tmp/Tramo.original $T
date -Iseconds
```

## Salida completa

Sin las dos líneas del turno (abrir y cerrar), que nombran el equipo donde corrió.

```text
2026-12-09T03:23:52+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]
$ find EJ-N2.7-Esquema-Desde-Diccionario -type f -not -path */bin/* -not -path */obj/*
EJ-N2.7-Esquema-Desde-Diccionario/tests/Directory.Packages.props
EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/ModeloSinBaseTests.cs
EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/Ruta.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/Zona.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/TramoConfiguration.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/ZonaConfiguration.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Configurations/RutaConfiguration.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/TramosDbContext.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/Persistence/Repositories/TramoRepository.cs
EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx
[rc=0]

### 1. Domain de EJ-N1.12, compilado solo, y su huella
$ dotnet build EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 64 ms).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.43
[rc=0]
$ sha256sum EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
7ff5cb2b9545943ae62173597cd42a3e810fbe953a9c6092f1fff3aa7f2604f0  EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
[rc=0]

### 2. La solución de EJ-N2.7 (Domain de EJ-N1.12, Domain.Red, Infrastructure con EF Core y pruebas)
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo -v n > /tmp/build.log
[rc=0]
--- lo que dice MSBuild de Tramos.Domain (EJ-N1.12):
17:     5>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj" (_GenerateProjectRestoreGraph target(s)).
23:     2>Done Building Project "…/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj" (_GenerateProjectRestoreGraph target(s)).
184:     1>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx" (Restore target(s)).
201:       CoreCompile:
202:       Skipping target "CoreCompile" because all output files are up-to-date with respect to the input files.
207:     2>Done Building Project "…/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj" (default targets).
222:       CoreCompile:
246:     5>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj" (default targets).
249:       CoreCompile:
275:     3>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj" (default targets).
278:       CoreCompile:
473:     4>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj" (default targets).
474:     1>Done Building Project "…/EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx" (default targets).
--- final del registro:
     4>Done Building Project "/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj" (default targets).
     1>Done Building Project "/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx" (default targets).

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.77
$ sha256sum EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
7ff5cb2b9545943ae62173597cd42a3e810fbe953a9c6092f1fff3aa7f2604f0  EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
[rc=0]
--- comparación con la huella de antes:
$ sha256sum -c /tmp/huella-antes
EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll: OK
[rc=0]

### 3. Referencias y paquetes
$ dotnet list src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj reference
Project reference(s)
--------------------
../../../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj reference
Project reference(s)
--------------------
../../../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj
../EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj
[rc=0]
$ dotnet list src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Infrastructure' has the following package references
   [net10.0]: 
   Top-level Package                    Requested   Resolved
   > Microsoft.EntityFrameworkCore      10.0.12     10.0.12 

   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Microsoft.Extensions.Caching.Abstractions                  10.0.12 
   > Microsoft.Extensions.Caching.Memory                        10.0.12 
   > Microsoft.Extensions.DependencyInjection                   10.0.12 
   > Microsoft.Extensions.DependencyInjection.Abstractions      10.0.12 
   > Microsoft.Extensions.Logging                               10.0.12 
   > Microsoft.Extensions.Logging.Abstractions                  10.0.12 
   > Microsoft.Extensions.Options                               10.0.12 
   > Microsoft.Extensions.Primitives                            10.0.12 

[rc=0]
$ dotnet list ../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N1.12.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]

### 4. Las pruebas: el modelo sin proveedor y sin base
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build --logger console;verbosity=detailed
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 9 of 9 NUnit test cases using Current Discovery mode, Non-Explicit run
Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections
Tramos.Domain.Red referencia: System.Runtime, System.Memory, System.Linq, Tramos.Domain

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

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_entidad_tiene_su_clave [6 ms]
  Passed Domain_no_referencia_EF_Core [1 ms]
  Standard Output Messages:
 Tramos.Domain referencia: System.Runtime, System.Memory, System.Linq, System.Collections
 Tramos.Domain.Red referencia: System.Runtime, System.Memory, System.Linq, Tramos.Domain


  Passed El_codigo_del_tramo_es_unico_admite_nulo_y_se_guarda_como_texto_de_10 [4 ms]
  Passed El_modelo_completo_como_lo_describe_EF [10 ms]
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
  Passed El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene [< 1 ms]
  Passed La_ruta_pertenece_a_una_zona_y_la_zona_es_obligatoria [< 1 ms]
  Passed Salen_tres_entidades_del_diccionario [< 1 ms]
  Passed Sin_proveedor_el_contexto_no_arma_su_modelo [50 ms]
  Standard Output Messages:
 No database provider has been configured for this DbContext. A provider can be configured by overriding the 'DbContext.OnConfiguring' method or by using 'AddDbContext' on the application service provider. If 'AddDbContext' is used, then also ensure that your DbContext type accepts a DbContextOptions<TContext> object in its constructor and passes it to the base constructor for DbContext.



Test Run Successful.
Total tests: 9
     Passed: 9
 Total time: 0.8170 Seconds
[rc=0]

### 5. Falla provocada: el mapeo escrito dentro de la entidad (atributo de EF Core en Tramo)
$ diff /tmp/Tramo.original EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs
6a7
> [Microsoft.EntityFrameworkCore.Index(nameof(Codigo), IsUnique = true)]
[rc=1]
$ dotnet build EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj -nologo
  Determining projects to restore...
  All projects are up-to-date for restore.
/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs(7,12): error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?) [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj]

Build FAILED.

/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs(7,12): error CS0234: The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?) [/tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.05
[rc=1]
$ diff /tmp/Tramo.original EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/Tramo.cs
[rc=0]
2026-12-09T03:24:11+00:00
```

---

## Segunda parte · Qué se corrió

- **Corridas** (hora de Argentina; el contenedor la muestra en UTC):
  - **Corrida 1** (turno 916, 2026-12-09, de 01:05:39 a 01:05:58, sin base): compiló y generó la primera migración con `dotnet ef migrations add Inicial`. Los tres archivos se copiaron tal cual a `src/EJ-N2.7.Tramos.Infrastructure/Persistence/Migrations/` (`cmp`: iguales). El turno 915 fue la misma corrida, que no compiló: faltaba `using Microsoft.Extensions.Configuration;` en `Program.cs` (CS1501).
  - **Corrida 3** (turnos 920 del SDK y 919 de la base, de 01:10:32 a 01:11:43): todo lo demás, desde `RG/`, con la migración ya en el repo. Es la que está abajo.
  - **Corrida 2** (turnos 918 y 917, de 01:07:15 a 01:08:22): la misma que la 3, pero con `Microsoft.EntityFrameworkCore.Relational` anclada sólo dentro de esta carpeta (anclado de transitivas). EJ-N2.7 corrió igual, y **EJ-N2.14 se cayó**. Se cambió a una referencia directa y se repitió (ver «Lo que sirve a quien escribe»).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (SDK 10.0.403), con `--user` del usuario y `HOME=/tmp`; `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (salida de `--pull always`, la misma en las corridas 2 y 3), PostgreSQL 18 con PostGIS 3.7.
- **Paquetes:** EF Core 10.0.12 y Npgsql 10.0.3, de la raíz; `Microsoft.EntityFrameworkCore.Relational` 10.0.12, del `Directory.Packages.props` de esta carpeta; `Microsoft.EntityFrameworkCore.Design` 10.0.12 en el programa. Herramienta: `dotnet-ef` 10.0.12, local (`.config/dotnet-tools.json`).
- **Red y volúmenes:** como EJ-N2.14. El SDK corrió en la red del contenedor de la base (`--network container:guias-pg-1202-e4b`): `localhost:5432` para la base y salida a internet sólo para el restore de NuGet y de la herramienta. La base no publicó ningún puerto. Datos de PostgreSQL en `tmpfs`, sin volúmenes; la base se apagó sola al terminar el guion (archivo de señal).
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg`. Cadena de conexión: por variable de entorno, sólo en el contenedor (usuario y clave del contenedor de prueba, ILUSTRATIVOS).

## Segunda parte · Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| C1 | `dotnet build` y `dotnet ef migrations add Inicial` | 0 | 0 avisos; `20261209040558_Inicial.cs`, `.Designer.cs` y `TramosDbContextModelSnapshot.cs` |
| 1 | `dotnet build` de la solución y `sha256sum` de `Tramos.Domain.dll` | 0 | 0 avisos; huella `6b57b72d…68c2f`, distinta de la primera parte: ver el paso 15 |
| 2 | `dotnet list … package` por proyecto y `grep UseNpgsql` | 0 | `Domain` (EJ-N1.12), `Application` (EJ-N1.13) y `Domain.Red`, sin paquetes. Infrastructure: EF Core 10.0.12, Relational 10.0.12 y Npgsql 10.0.3. `UseNpgsql`, en una sola línea de código: `DependencyInjection.cs:20` |
| 3 | `dotnet test` (las 9 de la primera parte) | 0 | 9 de 9 en verde, ahora con el proveedor en Infrastructure |
| 4 | `dotnet ef dbcontext info` | 0 | `Provider name: Npgsql.EntityFrameworkCore.PostgreSQL`, `Database name: ej_n2_7` |
| 5 | `dotnet ef migrations script` | 0 | el SQL de `Inicial`, para leer antes de aplicar |
| 6 | `crear-base-vacia`, `esquema` y `migrations list` | 0 | base sin tablas; `Inicial (Pending)` |
| 7 | **Falla provocada:** `recorrido` sin aplicar la migración | **1** | `DbUpdateException`; la base respondió **SqlState 42P01: relation "Zonas" does not exist** |
| 8 | `dotnet ef database update`, `migrations list` y `esquema` | 0 | `Done.`; `Inicial` aplicada; 3 tablas más el historial, 7 restricciones y 8 índices |
| 9 | `dotnet ef database update`, otra vez | 0 | `Done.`, sin aplicar nada: sólo lee el historial |
| 10 | `recorrido` | 0 | siembra (5 filas), alta (1), lectura sin y con seguimiento, y las dos fallas: abajo |
| 11 | `dotnet ef migrations has-pending-model-changes` | 0 | `No changes have been made to the model since the last migration.` |
| 12 | `dotnet build` de EJ-N2.14 y de EJ-N2.15 | 0 | 0 avisos; EJ-N2.14 recibe Relational 10.0.12 |
| 13 | El programa de EJ-N2.14, entero | 0 | igual a su `SALIDA.md` salvo una línea: `CK_Tramos_Superficie` en el `CREATE TABLE "Tramos"` |
| 14 | `database update --verbose` sobre otra base vacía | 0 | tampoco muestra las órdenes que aplica: ver abajo |
| 15 | La huella del `Domain` con el commit de la primera parte | 0 | `7ff5cb2b…2604f0`, la de la primera parte: la diferencia es el commit |

## Segunda parte · Lo que sirve a quien escribe

- **El proveedor** (T-N2.2.1, «¿qué paquete cambio?»). Cambian un paquete (`Npgsql.EntityFrameworkCore.PostgreSQL` en Infrastructure) y una línea (`opciones.UseNpgsql(cadenaDeConexion)` en `AddInfrastructure`, donde el laboratorio tenía `UseSqlite`). `Program.cs` sólo llama a `AddInfrastructure(cadena)` y no nombra el motor. «¿Qué capa no se entera?»: Domain, Domain.Red y Application no tienen paquetes (paso 2), y el caso de uso de EJ-N1.13 da de alta el tramo en PostgreSQL sin cambiar una línea (paso 10.2).
- **Una versión transitiva que rompe en tiempo de ejecución** (para el capítulo 17; el detalle es de la corrida 2). Npgsql 10.0.3 pide `Relational` desde la 10.0.4, y NuGet toma la mínima. Con `Relational` anclada en 10.0.12 sólo dentro de esta carpeta, Infrastructure se compiló contra la 10.0.12, pero EJ-N2.14, que la referencia desde otra carpeta, resolvió la 10.0.4. Se compiló con dos avisos `MSB3277` y se cayó al arrancar: `FileNotFoundException: Could not load file or assembly 'Microsoft.EntityFrameworkCore.Relational, Version=10.0.12.0'` en `TramoConfiguration.Configure`. EF Core numera sus ensamblados con la versión completa del paquete. Arreglo: Infrastructure referencia `Relational` directo (paso 2), y la 10.0.12 llega también a EJ-N2.14 (paso 12). La raíz sigue sin fijar `Relational`.
- **La migración y la instantánea** (T-N2.3.1). `Inicial.cs` tiene `Up` (crear `Zonas`, `Rutas` y `Tramos`, con claves, foráneas `RESTRICT`, la verificación y cuatro índices) y `Down` (borrar las tres). `TramosDbContextModelSnapshot.cs` es el modelo completo, en código: con él, la próxima migración se calcula por diferencia. El SQL (paso 5) trae la tabla del historial, `__EFMigrationsHistory`, y la fila `('20261209040558_Inicial', '10.0.12')`, todo dentro de `START TRANSACTION; … COMMIT;`.
- **«¿Cómo se entera la base?»** No se entera sola. Con la base vacía y la migración pendiente, el programa falla en el primer `INSERT` (42P01, paso 7). Después de `database update`, la base tiene lo que dice el script (paso 8). La segunda actualización no aplica nada (paso 9).
- **Lo que la base guardó de la restricción de catálogo:** `CHECK (("Superficie" = ANY (ARRAY[1, 2])))`, que es como PostgreSQL reescribe el `IN (1, 2)` de la migración. Falla provocada (paso 10.5): una fila con superficie 9, escrita con SQL sin pasar por `Tramo.Crear` (como desde QGIS), la rechaza la base: `PostgresException`, **SqlState 23514**, restricción `CK_Tramos_Superficie`. La misma fila con superficie 2 entra.
- **La lectura sin seguimiento** (T-N2.1.5, `ConsultaDeRutas.DeLaZonaAsync`):

  | | Sin seguimiento (`AsNoTracking`) | Con seguimiento |
  | --- | --- | --- |
  | SQL | el mismo `SELECT … WHERE r."ZonaId" = @zonaId ORDER BY r."Codigo"` | el mismo, con la zona como constante (`= 1`), porque la consulta del contraste la escribe literal |
  | Estado de cada ruta | `Detached` | `Unchanged` |
  | Entidades que sigue el contexto | 0 | 2 |
  | ¿La misma ruta, leída dos veces, es el mismo objeto? | `False` | `True` |
  | Cambiar el nombre y guardar | `SaveChangesAsync` devuelve **0**, sin SQL ni error, y la base sigue con el nombre viejo (falla provocada, paso 10.4) | `Modified`; `UPDATE "Rutas" SET "Nombre" = @p0 WHERE "Codigo" = @p1`, 1 fila |

- **El alta con el caso de uso** (paso 10.2): primero un `SELECT EXISTS (…)` (la regla del código único, contra la base) y después, al confirmar, un `INSERT` con las seis columnas. El tramo pasa de `Added` a `Unchanged`. `RutaCodigo = RN9999` lo completó el adaptador. Los valores de los parámetros salen como `'?'`, porque EF Core no los muestra si no se activa `EnableSensitiveDataLogging`.
- **Cómo encuentra `dotnet ef` el contexto:** arranca el proyecto de inicio hasta `Build()` y lo toma de los servicios: «Using application service provider from Microsoft.Extensions.Hosting» (paso 14). La cadena de conexión llega por la variable de entorno, y sin ella el programa se detiene con un mensaje.
- **Lo que no se explicó** [SIN VERIFICAR]. En la primera actualización de una base vacía (pasos 8 y 14, este con `--verbose`), el registro no muestra las órdenes que aplica ni el «Applying migration». Muestra sólo la consulta al historial, que falla porque la tabla todavía no existe, y `Done.`. La migración sí se aplicó (pasos 8 y 10). En la segunda actualización el registro muestra las órdenes de control (`SELECT 1`, `CREATE TABLE IF NOT EXISTS`, `LOCK TABLE`). No se averiguó la causa. Puede influir el filtro de registro del programa, que deja pasar sólo `Database.Command` en nivel `Information`. Para el texto: lo que aplica la migración se lee en el script (paso 5), y lo que quedó, en la base (paso 8).
- **La huella de `Tramos.Domain.dll` cambió**, y no por el código (paso 15). El SDK escribe el commit del repo en la versión informativa del ensamblado (`1.0.0+329bfb0…` contra `1.0.0+79d501f…`). Entre la primera parte y ésta hubo un commit en el repo, y con el commit de entonces la huella vuelve a ser `7ff5cb2b…2604f0`. Para comparar huellas antes y después, hay que hacerlo con el mismo commit, como en la primera parte. El `Domain` no se tocó: sus archivos son de las 00:11.
- **Lo que esta parte no muestra:** una segunda migración, que es EJ-N2.8; el script idempotente y el *bundle* (T-N2.3.2); `EnsureCreated` frente a migrar (EJ-N2.13); la semilla dentro de la migración (U-N2.4), y la geometría (EJ-N2.10, T-N2.2.3).

## Segunda parte · Cómo se reproduce

Cada contenedor con su turno (`correr-con-turno.sh workspace-dev-9d prioritario 2 4 …`). Éstos son los argumentos de `docker run` que lanzó el turno:

```bash
# Corrida 1, sin base
docker run --user $(id -u):$(id -g) -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <salida>:/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/generar.sh
# Corrida 3: 1) PostGIS, con su nombre y sin puertos; se apaga cuando aparece /senal/fin
docker run --pull always --name guias-pg-1202-e4b -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql:rw,size=1g -v <senal>:/senal:ro --entrypoint bash postgis/postgis:18-3.7 \
  -c 'docker-entrypoint.sh postgres & p=$!; for i in $(seq 1 1300); do [ -f /senal/fin ] && break; sleep 2; done; echo "senal de fin: apagando"; kill -INT $p; wait $p'
# 2) el SDK, en la red de la base
docker run --network container:guias-pg-1202-e4b --user $(id -u):$(id -g) -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v <RG>:/src:ro -v <guion>:/guion:ro -v <senal>:/senal -v <salida>:/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /guion/principal.sh
```

(El turno suma `--rm`, `--cpus 2`, `--memory 4g` y sus etiquetas.)

El guion de la corrida 1, tal cual:

```bash
#!/bin/bash
# Fase 1202, eslabón 4 — corrida 1: EJ-N2.7, segunda parte: compilar con el proveedor y generar la primera migración (sin base).
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return $rc; }
date -Iseconds
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario
run dotnet --version
paso "Herramienta local y build"
run dotnet tool restore
run dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo || exit 1
paso "La primera migración (la cadena de conexión no se usa: generar no se conecta)"
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n2_7;Username=postgres;Password=guias"
run dotnet ef migrations add Inicial --project src/EJ-N2.7.Tramos.Infrastructure \
    --startup-project src/EJ-N2.7.Tramos.Demo --output-dir Persistence/Migrations --no-build || exit 1
cp -a src/EJ-N2.7.Tramos.Infrastructure/Persistence/Migrations /salida/ && ls -la /salida/Migrations
date -Iseconds
```

El guion de la corrida 3, tal cual:

```bash
#!/bin/bash
# Fase 1202, eslabón 4 — corrida 3: EJ-N2.7, segunda parte, contra PostgreSQL (PostGIS 18-3.7, en la red del contenedor guias-pg-1202-e4b).
set -u
trap 'touch /senal/fin' EXIT
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
filtrar(){ echo "\$ $* | grep -E 'Project|Top-level|Transitive|EntityFrameworkCore|Npgsql'"; "$@" 2>&1 | grep -E "Project|Top-level|Transitive|EntityFrameworkCore|Npgsql"; echo "[rc=${PIPESTATUS[0]}]"; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg/Ejemplos/01-Clean
run dotnet --version
paso "Espera de PostgreSQL en localhost:5432"
for i in $(seq 1 60); do (echo > /dev/tcp/127.0.0.1/5432) 2>/dev/null && { echo "listo a los $((i*2)) s"; break; }; sleep 2; done

D=EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain
E=EJ-N2.7-Esquema-Desde-Diccionario
I=src/EJ-N2.7.Tramos.Infrastructure
P=src/EJ-N2.7.Tramos.Demo
paso "1. Build de la solución de EJ-N2.7 (con el proveedor, el programa y la migración) y la huella del Domain de EJ-N1.12"
run dotnet build $E/$E.slnx -nologo
run sha256sum $D/bin/Debug/net10.0/Tramos.Domain.dll

paso "2. Qué cambió con el proveedor: paquetes por proyecto y la línea que nombra el motor"
run dotnet list $D/EJ-N1.12.Tramos.Domain.csproj package
run dotnet list EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj package
run dotnet list $E/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj package
filtrar dotnet list $E/$I/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive
run dotnet list $E/$P/EJ-N2.7.Tramos.Demo.csproj reference
filtrar dotnet list $E/$P/EJ-N2.7.Tramos.Demo.csproj package --include-transitive
run grep -rn 'UseNpgsql' $E/src --include=*.cs

paso "3. Las pruebas de la primera parte, ahora con el proveedor en Infrastructure"
run dotnet test $E/$E.slnx --no-build

cd $E
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n2_7;Username=postgres;Password=guias"
EF="dotnet ef --project $I --startup-project $P --no-build"
paso "4. La herramienta local y el contexto que ve desde el proyecto de inicio"
run dotnet tool restore
run $EF dbcontext info

paso "5. Leer antes de aplicar: el SQL de la migración Inicial"
run ls $I/Persistence/Migrations
run $EF migrations script

paso "6. La base vacía"
run dotnet run --project $P --no-build -- crear-base-vacia
run dotnet run --project $P --no-build -- esquema
run $EF migrations list

paso "7. Falla provocada (T-N2.3.1): el programa contra la base vacía, sin aplicar la migración"
run dotnet run --project $P --no-build -- recorrido

paso "8. Actualización local: dotnet ef database update"
run $EF database update
run $EF migrations list
run dotnet run --project $P --no-build -- esquema

paso "9. La misma actualización, otra vez"
run $EF database update

paso "10. El recorrido: siembra, alta con el caso de uso, lectura sin seguimiento y dos fallas provocadas"
run dotnet run --project $P --no-build -- recorrido

paso "11. ¿Quedó algún cambio del modelo sin migración? (compuerta de T-N2.3.3, complementaria)"
run $EF migrations has-pending-model-changes

cd ..
paso "12. La cadena sigue compilando: EJ-N2.14 y EJ-N2.15 (EJ-N2.14 usa el contexto de EJ-N2.7)"
run dotnet build EJ-N2.14-Seguimiento-Y-Relaciones/EJ-N2.14-Seguimiento-Y-Relaciones.slnx -nologo
filtrar dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj package --include-transitive
run dotnet build EJ-N2.15-Anexo-Mapeos/EJ-N2.15-Anexo-Mapeos.slnx -nologo

paso "13. EJ-N2.14 con la segunda parte de EJ-N2.7: su programa, entero, a /salida/ej-n2.14.txt; aquí, el CREATE TABLE de Tramos y el final"
dotnet run --project EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo --no-build > /salida/ej-n2.14.txt 2>&1; echo "[rc=$?]"
grep -n -A10 'CREATE TABLE "Tramos"' /salida/ej-n2.14.txt
tail -n 3 /salida/ej-n2.14.txt

paso "14. La primera actualización con --verbose, sobre otra base vacía (ej_n2_7_v): la salida entera a /salida/update-verbose.txt"
cd $E
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n2_7_v;Username=postgres;Password=guias"
run dotnet run --project $P --no-build -- crear-base-vacia
$EF database update --verbose > /salida/update-verbose.txt 2>&1; echo "[rc=$?]"
grep -n -E "Applying migration|Migrating using|Acquiring|Releasing|CREATE TABLE|CREATE (UNIQUE )?INDEX|INSERT INTO|Executed DbCommand|Failed executing|^Done" /salida/update-verbose.txt | sed -e 's/^/  /' | head -60
cd ..

paso "15. La huella del Domain de EJ-N1.12: ¿por qué cambió desde la primera parte?"
run git -C /tmp/rg log -1 --format='HEAD %h %ci'
run grep -a -o -E '1\.0\.0\+[0-9a-f]{40}' $D/bin/Debug/net10.0/Tramos.Domain.dll
cd /tmp && mv /tmp/rg /tmp/rg-actual && mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && cd /tmp/rg && echo "copia nueva en /tmp/rg (la misma ruta que en la primera parte)"
run git -c advice.detachedHead=false checkout -q --detach 79d501f
run git log -1 --format='HEAD %h %ci'
run dotnet build Ejemplos/01-Clean/$D/EJ-N1.12.Tramos.Domain.csproj -nologo -v q
run sha256sum Ejemplos/01-Clean/$D/bin/Debug/net10.0/Tramos.Domain.dll
run grep -a -o -E '1\.0\.0\+[0-9a-f]{40}' Ejemplos/01-Clean/$D/bin/Debug/net10.0/Tramos.Domain.dll
date -Iseconds
```

La comparación del paso 13, hecha después de la corrida, sobre los archivos: la salida nueva de EJ-N2.14 contra la registrada en `../EJ-N2.14-Seguimiento-Y-Relaciones/SALIDA.md` (desde «### 0. Preparar la base»), con cada Guid reemplazado por `<guid>`:

````text
$ diff salida-registrada.txt salida-nueva.txt
0a1
> 
23a25
>          CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
226,228d227
< [rc=0]
< 
< ```
````

(La primera y las últimas líneas son el marco de cada archivo, no la salida del programa.)

## Segunda parte · Salida completa

### Corrida 1 (turno 916)

```text
2026-12-09T04:05:39+00:00
copiado
$ dotnet --version
10.0.403
[rc=0]

### Herramienta local y build
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 2.83 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj (in 3.2 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 0.9 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj (in 3.55 sec).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.7.Tramos.Demo -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Demo.dll
  EJ-N2.7.Tramos.Infrastructure.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.18
[rc=0]

### La primera migración (la cadena de conexión no se usa: generar no se conecta)
$ dotnet ef migrations add Inicial --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --output-dir Persistence/Migrations --no-build
Done. To undo this action, use 'ef migrations remove'
[rc=0]
total 24
drwxr-xr-x 2 ubuntu ubuntu 4096 Dec  9 04:05 .
drwxrwxr-x 3 ubuntu ubuntu 4096 Dec  9 04:05 ..
-rw-r--r-- 1 ubuntu ubuntu 4119 Dec  9 04:05 20261209040558_Inicial.Designer.cs
-rw-r--r-- 1 ubuntu ubuntu 4069 Dec  9 04:05 20261209040558_Inicial.cs
-rw-r--r-- 1 ubuntu ubuntu 4033 Dec  9 04:05 TramosDbContextModelSnapshot.cs
2026-12-09T04:05:58+00:00
```

### Corrida 3 (turnos 920 y 919)

```text
2026-12-09T04:10:32+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]

### Espera de PostgreSQL en localhost:5432
listo a los 2 s

### 1. Build de la solución de EJ-N2.7 (con el proveedor, el programa y la migración) y la huella del Domain de EJ-N1.12
$ dotnet build EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx -nologo
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj (in 5.37 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/EJ-N2.7.Tramos.Infrastructure.Tests.csproj (in 5.38 sec).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj (in 3 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 13 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj (in 3.06 sec).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.7.Tramos.Demo -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Demo.dll
  EJ-N2.7.Tramos.Infrastructure.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:15.30
[rc=0]
$ sha256sum EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
6b57b72d9a0efa9adce6c29812e82c8bc4abd6ad21d4ed39a570df5ffde68c2f  EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
[rc=0]

### 2. Qué cambió con el proveedor: paquetes por proyecto y la línea que nombra el motor
$ dotnet list EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N1.12.Tramos.Domain' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]
$ dotnet list EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N1.13.Tramos.Application' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]
$ dotnet list EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/EJ-N2.7.Tramos.Domain.Red.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N2.7.Tramos.Domain.Red' has the following package references
   [net10.0]: No packages were found for this framework.
[rc=0]
$ dotnet list EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj package --include-transitive | grep -E 'Project|Top-level|Transitive|EntityFrameworkCore|Npgsql'
Project 'EJ-N2.7.Tramos.Infrastructure' has the following package references
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  
   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Npgsql                                                     10.0.3  
[rc=0]
$ dotnet list EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj reference
Project reference(s)
--------------------
../EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
../../../EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj
[rc=0]
$ dotnet list EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj package --include-transitive | grep -E 'Project|Top-level|Transitive|EntityFrameworkCore|Npgsql'
Project 'EJ-N2.7.Tramos.Demo' has the following package references
   Top-level Package                           Requested   Resolved
   > Microsoft.EntityFrameworkCore.Design      10.0.12     10.0.12 
   Transitive Package                                Resolved
   > Microsoft.EntityFrameworkCore                   10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions      10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers         10.0.12 
   > Microsoft.EntityFrameworkCore.Relational        10.0.12 
   > Npgsql                                          10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL           10.0.3  
[rc=0]
$ grep -rn UseNpgsql EJ-N2.7-Esquema-Desde-Diccionario/src --include=*.cs
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs:19:        // del organismo es PostgreSQL, y la línea pasa a ser UseNpgsql. Domain y Application no cambian.
EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs:20:        services.AddDbContext<TramosDbContext>(opciones => opciones.UseNpgsql(cadenaDeConexion));
[rc=0]

### 3. Las pruebas de la primera parte, ahora con el proveedor en Infrastructure
$ dotnet test EJ-N2.7-Esquema-Desde-Diccionario/EJ-N2.7-Esquema-Desde-Diccionario.slnx --no-build
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/tests/EJ-N2.7.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 107 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 4. La herramienta local y el contexto que ve desde el proyecto de inicio
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
[rc=0]
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build dbcontext info
Type: Tramos.Infrastructure.Persistence.TramosDbContext
Provider name: Npgsql.EntityFrameworkCore.PostgreSQL
Database name: ej_n2_7
Data source: tcp://localhost:5432
Options: None
[rc=0]

### 5. Leer antes de aplicar: el SQL de la migración Inicial
$ ls src/EJ-N2.7.Tramos.Infrastructure/Persistence/Migrations
20261209040558_Inicial.Designer.cs
20261209040558_Inicial.cs
TramosDbContextModelSnapshot.cs
[rc=0]
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build migrations script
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
VALUES ('20261209040558_Inicial', '10.0.12');

COMMIT;


[rc=0]

### 6. La base vacía
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- crear-base-vacia

== Crear la base del ejemplo, vacía
SQL> CREATE DATABASE "ej_n2_7"
   Base «ej_n2_7» creada. No tiene ninguna tabla: el esquema lo trae la migración.
[rc=0]
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- esquema

== Esquema de la base «ej_n2_7» (proveedor Npgsql.EntityFrameworkCore.PostgreSQL)
   Migraciones aplicadas: ninguna
   Migraciones pendientes: 20261209040558_Inicial
   Tablas: ninguna
   Columnas: ninguna
   Restricciones (clave primaria, foránea, única y de verificación): ninguna
   Índices: ninguna
[rc=0]
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build migrations list
SQL> Failed executing DbCommand (19ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Failed executing DbCommand (19ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
20261209040558_Inicial (Pending)
[rc=0]

### 7. Falla provocada (T-N2.3.1): el programa contra la base vacía, sin aplicar la migración
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido

== 0. Proveedor: Npgsql.EntityFrameworkCore.PostgreSQL; base «ej_n2_7»

== 1. Siembra mínima: dos zonas y tres rutas (el tramo necesita que su ruta exista: clave foránea)
SQL> Failed executing DbCommand (40ms) [Parameters=[@p0='?' (DbType = Int32), @p1='?', @p2='?' (DbType = Int32), @p3='?', @p4='?', @p5='?', @p6='?' (DbType = Int32), @p7='?', @p8='?', @p9='?' (DbType = Int32), @p10='?', @p11='?', @p12='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p0, @p1);
     INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p2, @p3);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p4, @p5, @p6);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p7, @p8, @p9);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p10, @p11, @p12);
Error [Microsoft.EntityFrameworkCore.Update]: An exception occurred in the database while saving changes for context type 'Tramos.Infrastructure.Persistence.TramosDbContext'.

ERROR: DbUpdateException; la base respondió SqlState 42P01: relation "Zonas" does not exist
[rc=1]

### 8. Actualización local: dotnet ef database update
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build database update
SQL> Failed executing DbCommand (20ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Failed executing DbCommand (20ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
Done.
[rc=0]
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build migrations list
SQL> Executed DbCommand (9ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
20261209040558_Inicial
[rc=0]
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- esquema

== Esquema de la base «ej_n2_7» (proveedor Npgsql.EntityFrameworkCore.PostgreSQL)
   Migraciones aplicadas: 20261209040558_Inicial
   Migraciones pendientes: ninguna
   Tablas: 4
     Rutas
     Tramos
     Zonas
     __EFMigrationsHistory
   Columnas: 13
     Rutas.Codigo · character varying(6) · NOT NULL
     Rutas.Nombre · character varying(100) · NOT NULL
     Rutas.ZonaId · integer · NOT NULL
     Tramos.Id · uuid · NOT NULL
     Tramos.Codigo · character varying(10) · NULL
     Tramos.Superficie · integer · NOT NULL
     Tramos.ProgresivaOrigenKm · numeric(9,3) · NOT NULL
     Tramos.ProgresivaDestinoKm · numeric(9,3) · NOT NULL
     Tramos.RutaCodigo · character varying(6) · NULL
     Zonas.Id · integer · NOT NULL
     Zonas.Nombre · character varying(60) · NOT NULL
     __EFMigrationsHistory.MigrationId · character varying(150) · NOT NULL
     __EFMigrationsHistory.ProductVersion · character varying(32) · NOT NULL
   Restricciones (clave primaria, foránea, única y de verificación): 7
     "Rutas" · FK_Rutas_Zonas_ZonaId · FOREIGN KEY ("ZonaId") REFERENCES "Zonas"("Id") ON DELETE RESTRICT
     "Rutas" · PK_Rutas · PRIMARY KEY ("Codigo")
     "Tramos" · CK_Tramos_Superficie · CHECK (("Superficie" = ANY (ARRAY[1, 2])))
     "Tramos" · FK_Tramos_Rutas_RutaCodigo · FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas"("Codigo") ON DELETE RESTRICT
     "Tramos" · PK_Tramos · PRIMARY KEY ("Id")
     "Zonas" · PK_Zonas · PRIMARY KEY ("Id")
     "__EFMigrationsHistory" · PK___EFMigrationsHistory · PRIMARY KEY ("MigrationId")
   Índices: 8
     IX_Rutas_ZonaId · CREATE INDEX "IX_Rutas_ZonaId" ON public."Rutas" USING btree ("ZonaId")
     IX_Tramos_Codigo · CREATE UNIQUE INDEX "IX_Tramos_Codigo" ON public."Tramos" USING btree ("Codigo")
     IX_Tramos_RutaCodigo · CREATE INDEX "IX_Tramos_RutaCodigo" ON public."Tramos" USING btree ("RutaCodigo")
     IX_Zonas_Nombre · CREATE UNIQUE INDEX "IX_Zonas_Nombre" ON public."Zonas" USING btree ("Nombre")
     PK_Rutas · CREATE UNIQUE INDEX "PK_Rutas" ON public."Rutas" USING btree ("Codigo")
     PK_Tramos · CREATE UNIQUE INDEX "PK_Tramos" ON public."Tramos" USING btree ("Id")
     PK_Zonas · CREATE UNIQUE INDEX "PK_Zonas" ON public."Zonas" USING btree ("Id")
     PK___EFMigrationsHistory · CREATE UNIQUE INDEX "PK___EFMigrationsHistory" ON public."__EFMigrationsHistory" USING btree ("MigrationId")
[rc=0]

### 9. La misma actualización, otra vez
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build database update
SQL> Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
SQL> Executed DbCommand (3ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT 1
SQL> Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
         "MigrationId" character varying(150) NOT NULL,
         "ProductVersion" character varying(32) NOT NULL,
         CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
     );
SQL> Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     LOCK TABLE "__EFMigrationsHistory" IN ACCESS EXCLUSIVE MODE
SQL> Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Done.
[rc=0]

### 10. El recorrido: siembra, alta con el caso de uso, lectura sin seguimiento y dos fallas provocadas
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- recorrido

== 0. Proveedor: Npgsql.EntityFrameworkCore.PostgreSQL; base «ej_n2_7»

== 1. Siembra mínima: dos zonas y tres rutas (el tramo necesita que su ruta exista: clave foránea)
SQL> Executed DbCommand (29ms) [Parameters=[@p0='?' (DbType = Int32), @p1='?', @p2='?' (DbType = Int32), @p3='?', @p4='?', @p5='?', @p6='?' (DbType = Int32), @p7='?', @p8='?', @p9='?' (DbType = Int32), @p10='?', @p11='?', @p12='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p0, @p1);
     INSERT INTO "Zonas" ("Id", "Nombre")
     VALUES (@p2, @p3);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p4, @p5, @p6);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p7, @p8, @p9);
     INSERT INTO "Rutas" ("Codigo", "Nombre", "ZonaId")
     VALUES (@p10, @p11, @p12);
   SaveChangesAsync: 5 filas

== 2. Alta de un tramo con el caso de uso de EJ-N1.13 (sin cambios) y el repositorio de Infrastructure
SQL> Executed DbCommand (3ms) [Parameters=[@codigo='?'], CommandType='Text', CommandTimeout='30']
     SELECT EXISTS (
         SELECT 1
         FROM "Tramos" AS t
         WHERE t."Codigo" = @codigo)
   Después de Handle: tramo 952a371a-6ac0-4052-9cf7-f8c2034f1ced en estado Added; RutaCodigo = RN9999
SQL> Executed DbCommand (4ms) [Parameters=[@p0='?' (DbType = Guid), @p1='?', @p2='?' (DbType = Decimal), @p3='?' (DbType = Decimal), @p4='?', @p5='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     INSERT INTO "Tramos" ("Id", "Codigo", "ProgresivaDestinoKm", "ProgresivaOrigenKm", "RutaCodigo", "Superficie")
     VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
   SaveChangesAsync: 1 fila; estado Unchanged

== 3. Lectura sin seguimiento (T-N2.1.5): las rutas de la zona 1, con ConsultaDeRutas
SQL> Executed DbCommand (2ms) [Parameters=[@zonaId='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = @zonaId
     ORDER BY r."Codigo"
   RN9998 · Ruta del puerto · zona 1 · estado Detached
   RN9999 · Ruta de ejemplo · zona 1 · estado Detached
   Entidades que sigue el contexto: 0
SQL> Executed DbCommand (1ms) [Parameters=[@zonaId='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = @zonaId
     ORDER BY r."Codigo"
   Leída dos veces, ¿es el mismo objeto RN9998? False

== 3.b La misma consulta con seguimiento (el contraste)
SQL> Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = 1
     ORDER BY r."Codigo"
   RN9998 · Ruta del puerto · zona 1 · estado Unchanged
   RN9999 · Ruta de ejemplo · zona 1 · estado Unchanged
   Entidades que sigue el contexto: 2
SQL> Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = 1
     ORDER BY r."Codigo"
   Leída dos veces, ¿es el mismo objeto RN9998? True

== 4. Falla provocada (T-N2.1.5): se cambia una ruta leída sin seguimiento y se guarda
SQL> Executed DbCommand (0ms) [Parameters=[@zonaId='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."ZonaId" = @zonaId
     ORDER BY r."Codigo"
   En memoria: «Ruta del puerto (renombrada)»; estado para el contexto: Detached
   SaveChangesAsync: 0 filas (sin SQL y sin error)
SQL> Executed DbCommand (1ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT r."Nombre"
     FROM "Rutas" AS r
     WHERE r."Codigo" = 'RN9998'
     LIMIT 2
   En la base sigue: «Ruta del puerto»

== 4.b El mismo cambio sobre una ruta leída con seguimiento
SQL> Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT r."Codigo", r."Nombre", r."ZonaId"
     FROM "Rutas" AS r
     WHERE r."Codigo" = 'RN9998'
     LIMIT 2
   En memoria: «Ruta del puerto (renombrada)»; estado para el contexto: Modified
SQL> Executed DbCommand (1ms) [Parameters=[@p1='?', @p0='?'], CommandType='Text', CommandTimeout='30']
     UPDATE "Rutas" SET "Nombre" = @p0
     WHERE "Codigo" = @p1;
   SaveChangesAsync: 1 fila

== 5. Falla provocada: superficie 9, fuera del catálogo, escrita sin pasar por Tramo.Crear (como desde QGIS)
SQL> Failed executing DbCommand (4ms) [Parameters=[@p0='?', @p1='?' (DbType = Int32)], CommandType='Text', CommandTimeout='30']
     INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo")
     VALUES (gen_random_uuid(), @p0, @p1, 12.5, 20, 'RN9999')
   PostgresException: SqlState 23514, restricción CK_Tramos_Superficie
   new row for relation "Tramos" violates check constraint "CK_Tramos_Superficie"
   La misma fila con superficie 2, que está en el catálogo:
   1 fila
   Tramos en la base: 2
[rc=0]

### 11. ¿Quedó algún cambio del modelo sin migración? (compuerta de T-N2.3.3, complementaria)
$ dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo --no-build migrations has-pending-model-changes
No changes have been made to the model since the last migration.
[rc=0]

### 12. La cadena sigue compilando: EJ-N2.14 y EJ-N2.15 (EJ-N2.14 usa el contexto de EJ-N2.7)
$ dotnet build EJ-N2.14-Seguimiento-Y-Relaciones/EJ-N2.14-Seguimiento-Y-Relaciones.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/EJ-N2.14.Tramos.Domain.Bacheos.csproj (in 100 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/EJ-N2.14.Tramos.Infrastructure.Seguimiento.csproj (in 130 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj (in 1.13 sec).
  3 of 6 projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N2.14.Tramos.Domain.Bacheos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Domain.Bacheos/bin/Debug/net10.0/Tramos.Domain.Bacheos.dll
  EJ-N2.7.Tramos.Domain.Red -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Domain.Red/bin/Debug/net10.0/Tramos.Domain.Red.dll
  EJ-N2.7.Tramos.Infrastructure -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N2.14.Tramos.Infrastructure.Seguimiento -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/bin/Debug/net10.0/Tramos.Infrastructure.Seguimiento.dll
  EJ-N2.14.Seguimiento.Demo -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/bin/Debug/net10.0/Seguimiento.Demo.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.34
[rc=0]
$ dotnet list EJ-N2.14-Seguimiento-Y-Relaciones/src/EJ-N2.14.Seguimiento.Demo/EJ-N2.14.Seguimiento.Demo.csproj package --include-transitive | grep -E 'Project|Top-level|Transitive|EntityFrameworkCore|Npgsql'
Project 'EJ-N2.14.Seguimiento.Demo' has the following package references
   Top-level Package                            Requested   Resolved
   > Npgsql.EntityFrameworkCore.PostgreSQL      10.0.3      10.0.3  
   Transitive Package                                           Resolved
   > Microsoft.EntityFrameworkCore                              10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions                 10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers                    10.0.12 
   > Microsoft.EntityFrameworkCore.Relational                   10.0.12 
   > Npgsql                                                     10.0.3  
[rc=0]
$ dotnet build EJ-N2.15-Anexo-Mapeos/EJ-N2.15-Anexo-Mapeos.slnx -nologo
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/EJ-N2.15.Anexo.Mapeos.csproj (in 2.43 sec).
  EJ-N2.15.Anexo.Mapeos -> /tmp/rg/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/src/EJ-N2.15.Anexo.Mapeos/bin/Debug/net10.0/Anexo.Mapeos.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.70
[rc=0]

### 13. EJ-N2.14 con la segunda parte de EJ-N2.7: su programa, entero, a /salida/ej-n2.14.txt; aquí, el CREATE TABLE de Tramos y el final
[rc=0]
17:SQL> CREATE TABLE "Tramos" (
18-         "Id" uuid NOT NULL,
19-         "Codigo" character varying(10),
20-         "Superficie" integer NOT NULL,
21-         "ProgresivaOrigenKm" numeric(9,3) NOT NULL,
22-         "ProgresivaDestinoKm" numeric(9,3) NOT NULL,
23-         "RutaCodigo" character varying(6),
24-         CONSTRAINT "PK_Tramos" PRIMARY KEY ("Id"),
25-         CONSTRAINT "CK_Tramos_Superficie" CHECK ("Superficie" IN (1, 2)),
26-         CONSTRAINT "FK_Tramos_Rutas_RutaCodigo" FOREIGN KEY ("RutaCodigo") REFERENCES "Rutas" ("Codigo") ON DELETE RESTRICT
27-     );
   AggregateException: Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: RegistroDeBacheos Lifetime: Singleton ImplementationType: RegistroDeBacheos': Cannot consume scoped service 'Tramos.Infrastructure.Persistence.TramosDbContext' from singleton 'RegistroDeBacheos'.)
   Lo mismo con AddScoped:
   mismo ámbito, el mismo contexto: True; otro ámbito, otro contexto: True

### 14. La primera actualización con --verbose, sobre otra base vacía (ej_n2_7_v): la salida entera a /salida/update-verbose.txt
$ dotnet run --project src/EJ-N2.7.Tramos.Demo --no-build -- crear-base-vacia

== Crear la base del ejemplo, vacía
SQL> CREATE DATABASE "ej_n2_7_v"
   Base «ej_n2_7_v» creada. No tiene ninguna tabla: el esquema lo trae la migración.
[rc=0]
[rc=0]
  29:SQL> Failed executing DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
  33:Failed executing DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
  37:Done.

### 15. La huella del Domain de EJ-N1.12: ¿por qué cambió desde la primera parte?
$ git -C /tmp/rg log -1 --format=HEAD %h %ci
HEAD 329bfb0 2026-12-09 01:05:14 -0300
[rc=0]
$ grep -a -o -E 1\.0\.0\+[0-9a-f]{40} EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
1.0.0+329bfb06f397efb368889dc1b512912bbfa12c99
[rc=0]
copia nueva en /tmp/rg (la misma ruta que en la primera parte)
$ git -c advice.detachedHead=false checkout -q --detach 79d501f
[rc=0]
$ git log -1 --format=HEAD %h %ci
HEAD 79d501f 2026-12-08 19:17:55 -0300
[rc=0]
$ dotnet build Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.09
[rc=0]
$ sha256sum Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
7ff5cb2b9545943ae62173597cd42a3e810fbe953a9c6092f1fff3aa7f2604f0  Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
[rc=0]
$ grep -a -o -E 1\.0\.0\+[0-9a-f]{40} Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
1.0.0+79d501f010f3fc3bf54e6869e0a803d75be9d79f
[rc=0]
2026-12-09T04:11:43+00:00
```

### Paso 14, el archivo entero (`/salida/update-verbose.txt`)

```text
Using project '/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj'.
Using startup project '/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj'.
dotnet msbuild /getProperty:ProjectName /getProperty:AssemblyName /getProperty:DesignAssembly /getProperty:Language /getProperty:OutputPath /getProperty:PlatformTarget /getProperty:ProjectAssetsFile /getProperty:ProjectDir /getProperty:RootNamespace /getProperty:RuntimeFrameworkVersion /getProperty:TargetFileName /getProperty:TargetFrameworkMoniker /getProperty:Nullable /getProperty:TargetFramework /getProperty:TargetPlatformIdentifier /getProperty:Platform /t:ResolvePackageAssets /getItem:RuntimeCopyLocalItems /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj
dotnet msbuild /getProperty:ProjectName /getProperty:AssemblyName /getProperty:DesignAssembly /getProperty:Language /getProperty:OutputPath /getProperty:PlatformTarget /getProperty:ProjectAssetsFile /getProperty:ProjectDir /getProperty:RootNamespace /getProperty:RuntimeFrameworkVersion /getProperty:TargetFileName /getProperty:TargetFrameworkMoniker /getProperty:Nullable /getProperty:TargetFramework /getProperty:TargetPlatformIdentifier /getProperty:Platform /t:ResolvePackageAssets /getItem:RuntimeCopyLocalItems /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj
dotnet exec --depsfile /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Demo.deps.json --additionalprobingpath /tmp/.nuget/packages --runtimeconfig /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Demo.runtimeconfig.json /tmp/.nuget/packages/dotnet-ef/10.0.12/tools/net8.0/any/tools/net8.0/any/ef.dll database update --assembly /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Infrastructure.dll --project /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj --startup-assembly /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0/Tramos.Demo.dll --startup-project /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/EJ-N2.7.Tramos.Demo.csproj --project-dir /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/ --root-namespace Tramos.Infrastructure --language C# --framework net10.0 --design-assembly /tmp/.nuget/packages/microsoft.entityframeworkcore.design/10.0.12/lib/net10.0/Microsoft.EntityFrameworkCore.Design.dll --nullable --working-dir /tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario --verbose
Using assembly 'Tramos.Infrastructure'.
Using startup assembly 'Tramos.Demo'.
Using application base '/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo/bin/Debug/net10.0'.
Using working directory '/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Demo'.
Using root namespace 'Tramos.Infrastructure'.
Using project directory '/tmp/rg/Ejemplos/01-Clean/EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure/'.
Remaining arguments: .
Finding DbContext classes...
Using environment 'Development'.
Finding IDesignTimeDbContextFactory implementations...
Finding DbContext classes in the project...
Found DbContext 'TramosDbContext'.
Finding application service provider in assembly 'Tramos.Demo'...
Finding Microsoft.Extensions.Hosting service provider...
Using application service provider from Microsoft.Extensions.Hosting.
Using context 'TramosDbContext'.
Finding design-time services referenced by assembly 'Tramos.Demo'...
Finding design-time services referenced by assembly 'Tramos.Infrastructure'...
No referenced design-time services were found.
Finding design-time services for provider 'Npgsql.EntityFrameworkCore.PostgreSQL'...
Using design-time services from provider 'Npgsql.EntityFrameworkCore.PostgreSQL'.
Finding IDesignTimeServices implementations in assembly 'Tramos.Demo'...
No design-time services were found.
SQL> Failed executing DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
     SELECT "MigrationId", "ProductVersion"
     FROM "__EFMigrationsHistory"
     ORDER BY "MigrationId";
Failed executing DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";
Done.
```
