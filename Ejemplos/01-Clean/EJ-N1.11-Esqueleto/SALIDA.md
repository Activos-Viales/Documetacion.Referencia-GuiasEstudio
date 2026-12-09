# EJ-N1.11 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 01:52:16 a 01:52:54 (hora de Argentina; 04:52:16 a 04:52:54 UTC).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Las fallas provocadas** escriben un archivo o cambian uno: el `cat` muestra el archivo tal como quedó, y la orden siguiente lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.11-Esqueleto.slnx` | 0 | cinco proyectos y cuatro de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet test` | 0 | 5 pruebas en verde: una por capa en Domain, Application e Infrastructure, y dos en WebAPI |
| 3 | `curl /capas` con la WebAPI corriendo | 0 | `["Domain","Application","Infrastructure","Contracts"]`, HTTP 200 |
| 4 | **Falla provocada 1:** `Domain` nombra `Tramos.Infrastructure.Capa` | **1** | `error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos'` |
| 5 | **Falla provocada 2:** se agrega `Domain → Infrastructure` | **1** | `dotnet add` sale con 0, y el build da `error MSB4006: There is a circular dependency in the target dependency graph` |
| 6 | **Lo que el compilador no ve:** `Domain → Contracts`, usado con `typeof` | build **0**, prueba **1** | compila sin errores; la prueba de Domain falla: `But was: < "Tramos.Contracts" >` |
| 7 | Estado final, `dotnet test` | 0 | las 5 pruebas en verde |

## Lo que sirve a quien escribe

- **La falla 1 es la regla misma:** sin referencia, el tipo no existe para el compilador (CS0234).
- **La falla 2 es la trampa:** `dotnet add reference` acepta la referencia prohibida (rc 0) y el error aparece recién en el build, en el restore, y señalado en `Application`, no en `Domain`.
- **La falla 3 no la ve el compilador:** `Domain → Contracts` no forma ciclo y compila. La ve la prueba de la capa, que lee en lo compilado qué ensamblados nombra el dominio.
- **El límite de esa prueba:** mira el metadato del ensamblado, y el compilador sólo nombra ahí los ensamblados que el código usa. Una referencia en el `.csproj` que nadie usa no aparece.
- **`/capas`:** la WebAPI alcanza `Domain` sin referenciarlo, por transitividad (llega por Application). La prueba de WebAPI lo comprueba con la API corriendo dentro de la prueba.
- **Avisos del SDK:** el primer build imprime «An issue was encountered verifying workloads»; no afecta el build.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos.

```text
### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila: cinco proyectos, uno por capa, y sus pruebas
$ dotnet build EJ-N1.11-Esqueleto.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 5.14 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 5.14 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:11.28
[rc=0]

### 2. Las pruebas de cada capa
$ dotnet test EJ-N1.11-Esqueleto.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 7 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 62 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 5 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 684 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 3. Corre: la WebAPI responde las capas que alcanza
$ dotnet run --project src/EJ-N1.11.Tramos.WebAPI --no-build --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 &
$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
[rc=0]

$ kill %1; cat /tmp/api.log
Using launch settings from src/EJ-N1.11.Tramos.WebAPI/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

### 4. Falla provocada 1: el dominio nombra un tipo de Infrastructure sin referencia
$ cat src/EJ-N1.11.Tramos.Domain/Atajo.cs
namespace Tramos.Domain;

// Falla provocada: el dominio quiere usar algo de Infrastructure.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Infrastructure.Capa);
}

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]

Build FAILED.

/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.50
[rc=1]

### 5. Falla provocada 2: «arreglarlo» con la referencia prohibida Domain -> Infrastructure
$ dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Reference `..\EJ-N1.11.Tramos.Infrastructure\EJ-N1.11.Tramos.Infrastructure.csproj` added to the project.
[rc=0]

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
/usr/share/dotnet/sdk/10.0.403/NuGet.targets(1298,5): error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj]

Build FAILED.

/usr/share/dotnet/sdk/10.0.403/NuGet.targets(1298,5): error MSB4006: There is a circular dependency in the target dependency graph involving target "_GenerateRestoreProjectPathWalk". [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:00.49
[rc=1]

$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Project reference `../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` removed.
[rc=0]

$ rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
[rc=0]

### 6. Lo que el compilador no ve: Domain -> Contracts compila; la prueba de Domain lo ve
$ dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Reference `..\EJ-N1.11.Tramos.Contracts\EJ-N1.11.Tramos.Contracts.csproj` added to the project.
[rc=0]

$ cat src/EJ-N1.11.Tramos.Domain/Atajo.cs
namespace Tramos.Domain;

// Falla provocada: el dominio usa un tipo de Contracts. No hay ciclo: Contracts no referencia nada.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Contracts.Capa);
}

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 306 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 306 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 24 ms).
  1 of 9 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.99
[rc=0]

$ dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [32 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty)
  Expected: <empty>
  But was:  < "Tramos.Contracts" >

  Stack Trace:
     at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 17

1)    at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 17



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 32 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=1]

$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Project reference `../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj` removed.
[rc=0]

$ rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
[rc=0]

### 7. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 110 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 294 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 140 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 33 ms).
  1 of 9 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 4 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 2 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 382 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
```
