# EJ-N1.12 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 01:52:54 a 01:53:12 (hora de Argentina; 04:52:54 a 04:53:12 UTC).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Las fallas provocadas** escriben un archivo o cambian uno: el `cat` muestra el archivo tal como quedó, y la orden siguiente lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.12-Entidad-Tramo.slnx` | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test` | 0 | 16 pruebas en verde: 12 en Domain (las 11 del tramo y la de la capa), 1 en Application, 1 en Infrastructure y 2 en WebAPI |
| 3 | **Falla provocada:** asignar `ProgresivaDestinoKm` desde afuera y crear un `Tramo` con `new` | **1** | `error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only` y `error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments` |
| 4 | Estado final, `dotnet test` | 0 | las 16 pruebas en verde |

## Lo que sirve a quien escribe

- **Los códigos de error medidos** son CS0200 (no CS0272) y CS1729 (no CS0122): desde otro ensamblado, el `private set` se informa como «read only», y el constructor privado, como «no hay constructor sin argumentos».
- **Qué es invariante y qué no:** las progresivas y la superficie se controlan en `Tramo.Crear`; el código no, porque un tramo incompleto existe. Que el alta desde la aplicación exija el código y que no se repita es del caso de uso (EJ-N1.13).
- **Excepción o resultado:** este ejemplo rechaza lanzando `DomainException`. La variante que devuelve un resultado no está construida.
- **Superficie empieza en 1:** así `default(Superficie)` (0) significa «sin elegir», y la prueba `Crear_sin_elegir_la_superficie_se_rechaza` lo comprueba.
- **La prueba de la capa sigue en verde:** la entidad sólo usa la biblioteca base de .NET.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos.

```text
### 1. Compila
$ dotnet build EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/EJ-N1.12.Tramos.Infrastructure.Tests.csproj (in 259 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj (in 259 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/EJ-N1.12.Tramos.WebAPI.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/EJ-N1.12.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/EJ-N1.12.Tramos.Infrastructure.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/EJ-N1.12.Tramos.Contracts.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/EJ-N1.12.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/EJ-N1.12.Tramos.WebAPI.Tests.csproj (in 47 ms).
  EJ-N1.12.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.12.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.12.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.12.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.12.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.12.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.12.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.16
[rc=0]

### 2. Las reglas del tramo, probadas sin base, y las pruebas de cada capa
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 7 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12, Duration: 23 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 7 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 365 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 3. Falla provocada: cambiar el tramo desde afuera, o crearlo sin pasar por sus reglas
$ cat tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
namespace Tramos.Domain.Tests;

// Falla provocada: dos atajos que las reglas del tramo no dejan tomar.
public static class Intento
{
    public static void AcortarDesdeAfuera(Tramo tramo) => tramo.ProgresivaDestinoKm = 1m;

    public static Tramo CrearSinReglas() => new Tramo();
}

$ dotnet build tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(6,59): error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only [/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(8,49): error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments [/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]

Build FAILED.

/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(6,59): error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only [/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs(8,49): error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments [/repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj]
    0 Warning(s)
    2 Error(s)

Time Elapsed 00:00:01.19
[rc=1]

$ rm tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
[rc=0]

### 4. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12, Duration: 60 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.12.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.12.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.12.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.12.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.12.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 8 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.12.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 320 ms - Tramos.WebAPI.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 5 ms - Tramos.Application.Tests.dll (net10.0)
[rc=0]
```
