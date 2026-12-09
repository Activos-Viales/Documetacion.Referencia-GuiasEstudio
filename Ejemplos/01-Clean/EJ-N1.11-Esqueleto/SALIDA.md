# EJ-N1.11 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:26:03 a 03:26:45 (hora de Argentina; 06:26:03 a 06:26:45 UTC, como la muestra el contenedor en la primera y la última línea de la salida). El paso 9 se corrió aparte, de 10:18:47 a 10:19:00 (13:18:47 a 13:19:00 UTC), con la misma imagen.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base. La WebAPI y el panel escuchan sólo en `127.0.0.1`, dentro del contenedor.
- **Las fallas provocadas** escriben un archivo o cambian uno: el `cat` muestra el archivo tal como quedó, y la orden siguiente lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.11-Esqueleto.slnx` | 0 | cinco proyectos de capa, el panel y cuatro de pruebas; 0 avisos, 0 errores |
| 2 | `dotnet list … reference`, proyecto por proyecto | 0 | la tabla de referencias del README; el panel, sólo `Contracts` |
| 3 | `dotnet test` | 0 | 5 pruebas en verde: una por capa en Domain, Application e Infrastructure, y dos en WebAPI |
| 4 | `curl /capas` con la WebAPI corriendo, y `curl /` con el panel | 0 | `["Domain","Application","Infrastructure","Contracts"]`, HTTP 200; el panel, su página de inicio (`<title>Home</title>`), HTTP 200 |
| 5 | **Falla provocada 1:** `Domain` nombra `Tramos.Infrastructure.Capa` | **1** | `error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos'` |
| 6 | **Falla provocada 2:** se agrega `Domain → Infrastructure` | **1** | `dotnet add` sale con 0, y el build da `error MSB4006: There is a circular dependency in the target dependency graph` |
| 7 | **Lo que el compilador no ve:** `Domain → Contracts`, usado con `typeof` | build **0**, prueba **1** | compila sin errores; la prueba de Domain falla: `But was: < "Tramos.Contracts" >` |
| 8 | Estado final, `dotnet test` | 0 | las 5 pruebas en verde |
| 9 | **Sonda:** `Domain → Contracts` sin usarla (sin `Atajo.cs`) | build **0**, prueba **0** | compila sin errores y la prueba de Domain pasa: no ve la referencia. `dotnet list … reference` sí la muestra. Se quita, y las 5 pruebas siguen en verde |

## Lo que sirve a quien escribe

- **La falla 1 es la regla misma:** sin referencia, el tipo no existe para el compilador (CS0234).
- **La falla 2 es la trampa:** `dotnet add reference` acepta la referencia prohibida (rc 0) y el error aparece recién en el build, en el restore, y señalado en `Infrastructure`, no en `Domain` (en otra forma del ejemplo, con otros proyectos, lo señalaba en `Application`; por qué cambia no se midió).
- **La falla 3 no la ve el compilador:** `Domain → Contracts` no forma ciclo y compila. La ve la prueba de la capa, que lee en lo compilado qué ensamblados nombra el dominio.
- **El límite de esa prueba:** mira el metadato del ensamblado, y el compilador sólo nombra ahí los ensamblados que el código usa. Una referencia en el `.csproj` que nadie usa no aparece: con `Domain → Contracts` y sin `Atajo.cs`, la prueba de Domain pasa, y sólo `dotnet list … reference` la muestra (paso 9).
- **`/capas`:** la WebAPI alcanza `Domain` sin referenciarlo, por transitividad (llega por Application). La prueba de WebAPI lo comprueba con la API corriendo dentro de la prueba.
- **El panel es una aplicación aparte** (pasos 2 y 4): referencia sólo `Contracts`, el contrato que comparte con la API, y corre en su propio puerto. Es la plantilla vacía de Blazor y todavía no le pide nada a la API: la consume por HTTP, por loopback, desde los ejemplos del panel de la guía 1. Ninguna prueba de capa lo mira: que no referencie otra capa lo muestra `dotnet list` (paso 2).
- **El registro del panel** (paso 4) trae tres avisos que no son del ejemplo: las claves de Data Protection en una carpeta del contenedor, sin cifrar, y `Failed to determine the https port for redirect`, porque se lo corrió sólo con HTTP.
- **Avisos del SDK:** a veces el primer build imprime «An issue was encountered verifying workloads»; no afecta el build. En esta corrida no apareció.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T06:26:03+00:00

### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. Compila: cinco proyectos, uno por capa, el panel y las pruebas de cada capa
$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 4.4 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 4.4 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (in 306 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 0.9 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj (in 0.5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 3.06 sec).
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.11.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:14.43
[rc=0]

### 2. Las referencias de cada proyecto: el panel sólo nombra Contracts
$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj.
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj.
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]

### 3. Las pruebas de cada capa
$ dotnet test EJ-N1.11-Esqueleto.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 6 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 2 ms - Tramos.Domain.Tests.dll (net10.0)
A total of 1 test files matched the specified pattern.
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 57 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 299 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 4. Corre: la WebAPI responde las capas que alcanza, y el panel es otra aplicación
$ dotnet run --project src/EJ-N1.11.Tramos.WebAPI --no-build --urls http://127.0.0.1:5080 > /tmp/api.log 2>&1 &
$ dotnet run --project src/EJ-N1.11.Tramos.Panel --no-build --urls http://127.0.0.1:5081 > /tmp/panel.log 2>&1 &

$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5080/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
[rc=0]

$ curl -s -w '\nHTTP %{http_code}\n' http://127.0.0.1:5081/ | grep -E '<title>|<h1>|^HTTP'
    <title>Home</title></head>
<h1>Hello, world!</h1>
HTTP 200
[rc=0]

$ kill %1 %2; cat /tmp/api.log /tmp/panel.log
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
Using launch settings from src/EJ-N1.11.Tramos.Panel/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {89fe2ee2-64a7-4c44-a960-3d1a187243ce} may be persisted to storage in unencrypted form.
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://127.0.0.1:5081'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://127.0.0.1:5081
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

### 5. Falla provocada 1: el dominio nombra un tipo de Infrastructure sin referencia
$ cat src/EJ-N1.11.Tramos.Domain/Atajo.cs
namespace Tramos.Domain;

// Falla provocada: el dominio quiere usar algo de Infrastructure.
public static class Atajo
{
    public static readonly Type Destino = typeof(Tramos.Infrastructure.Capa);
}
[rc=0]

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]
  EJ-N1.11.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll

Build FAILED.

/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/Atajo.cs(6,57): error CS0234: The type or namespace name 'Infrastructure' does not exist in the namespace 'Tramos' (are you missing an assembly reference?) [/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj]
    0 Warning(s)
    1 Error(s)

Time Elapsed 00:00:01.71
[rc=1]

### 6. Falla provocada 2: «arreglarlo» con la referencia prohibida Domain -> Infrastructure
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

Time Elapsed 00:00:00.50
[rc=1]

$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
Project reference `../EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj` removed.
[rc=0]

$ rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
[rc=0]

### 7. Lo que el compilador no ve: Domain -> Contracts compila; la prueba de Domain lo ve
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
[rc=0]

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 65 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 94 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 146 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 152 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 2 ms).
  2 of 10 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.26
[rc=0]

$ dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_dominio_solo_usa_la_biblioteca_base_de_NET [21 ms]
  Error Message:
     Assert.That(referencias.Where(nombre => !nombre.StartsWith("System")), Is.Empty)
  Expected: <empty>
  But was:  < "Tramos.Contracts" >

  Stack Trace:
     at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 17

1)    at Tramos.Domain.Tests.ReferenciasDelDominioTests.El_dominio_solo_usa_la_biblioteca_base_de_NET() in /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/ReferenciasDelDominioTests.cs:line 17



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 21 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=1]

$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Project reference `../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj` removed.
[rc=0]

$ rm src/EJ-N1.11.Tramos.Domain/Atajo.cs
[rc=0]

### 8. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 287 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 287 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  2 of 10 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 5 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 59 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 4 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 394 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:26:45+00:00
```

**Paso 9, corrido aparte** (la primera y la última línea son la hora de inicio y de fin). Sale del estado final del paso 8: no hay `Atajo.cs`, y la referencia se agrega sin ningún código que la use.

```text
2026-12-09T13:18:47+00:00

### 9. Sonda: Domain -> Contracts sin usarla; el compilador y la prueba no la ven, dotnet list sí
$ dotnet add src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Reference `..\EJ-N1.11.Tramos.Contracts\EJ-N1.11.Tramos.Contracts.csproj` added to the project.
[rc=0]

$ ls src/EJ-N1.11.Tramos.Domain/*.cs
src/EJ-N1.11.Tramos.Domain/Capa.cs
[rc=0]

$ dotnet build EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 322 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 322 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 1 ms).
  2 of 10 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.96
[rc=0]

$ dotnet test tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 2 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc=0]

$ dotnet remove src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
Project reference `../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj` removed.
[rc=0]

$ dotnet list src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj reference
There are no Project to Project references in project src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj.
[rc=0]

$ dotnet test EJ-N1.11-Esqueleto.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj (in 253 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj (in 253 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 2 ms).
  2 of 10 projects are up-to-date for restore.
  EJ-N1.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 4 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.11.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 280 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T13:19:00+00:00
```
