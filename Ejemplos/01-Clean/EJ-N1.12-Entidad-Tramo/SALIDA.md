# EJ-N1.12 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:26:45 a 03:27:01 (hora de Argentina; 06:26:45 a 06:27:01 UTC, como la muestra el contenedor).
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
| 2 | `dotnet test` | 0 | 25 pruebas en verde: 21 en Domain (las 20 del tramo y la de la capa), 1 en Application, 1 en Infrastructure y 2 en WebAPI |
| 3 | las 13 pruebas de las reglas del diccionario, con su nombre | 0 | en verde: `1000000` se rechaza como destino y como origen; `12.3456` y `0.0005`, por los decimales; `999999.999` con origen `12.345` y `12.5000` se aceptan; el código, con sus siete formatos inválidos (entre ellos `RX12`, `RP99990020` y `RN999A0020`, la ruta mal formada) |
| 4 | **Falla provocada:** asignar `ProgresivaDestinoKm` desde afuera y crear un `Tramo` con `new` | **1** | `error CS0200: Property or indexer 'Tramo.ProgresivaDestinoKm' cannot be assigned to -- it is read only` y `error CS1729: 'Tramo' does not contain a constructor that takes 0 arguments` |
| 5 | Estado final, `dotnet test` | 0 | las 25 pruebas en verde |

## Lo que sirve a quien escribe

- **Los códigos de error medidos** son CS0200 (no CS0272) y CS1729 (no CS0122): desde otro ensamblado, el `private set` se informa como «read only», y el constructor privado, como «no hay constructor sin argumentos».
- **La precisión 9,3 del diccionario es una regla del dominio** (paso 3): sin ella, la base guarda `12.3456` como `12.346` sin avisar y rechaza `1000000` con un error que la API devuelve como 500 (medido sobre EJ-N3.16 antes de esta regla). El dominio compara el valor con su redondeo a tres decimales, así que `12.5000` es `12.5` y pasa. El tope, `Tramo.ProgresivaMaximaKm`, es 999999.999.
- **Qué es invariante y qué no:** las progresivas y la superficie se controlan en `Tramo.Crear`; el código no, porque un tramo incompleto existe. Que el alta desde la aplicación exija el código y que no se repita es del caso de uso (EJ-N1.13).
- **Excepción o resultado:** este ejemplo rechaza lanzando `DomainException`. La variante que devuelve un resultado no está construida.
- **Superficie empieza en 1:** así `default(Superficie)` (0) significa «sin elegir», y la prueba `Crear_sin_elegir_la_superficie_se_rechaza` lo comprueba.
- **La prueba de la capa sigue en verde:** la entidad sólo usa la biblioteca base de .NET.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
2026-12-09T06:26:45+00:00

### 1. Compila
$ dotnet build EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/EJ-N1.12.Tramos.Infrastructure.csproj (in 71 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/EJ-N1.12.Tramos.Contracts.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/EJ-N1.12.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Panel/EJ-N1.12.Tramos.Panel.csproj (in 152 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/EJ-N1.12.Tramos.Infrastructure.Tests.csproj (in 12 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/EJ-N1.12.Tramos.WebAPI.Tests.csproj (in 76 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/EJ-N1.12.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/EJ-N1.12.Tramos.WebAPI.csproj (in 2 ms).
  EJ-N1.12.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.12.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.12.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.12.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.12.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.12.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.12.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.12.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.76
[rc=0]

### 2. Las reglas del tramo, probadas sin base, y las pruebas de cada capa
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 62 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 513 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 3. Las reglas del diccionario: el rango y los decimales de las progresivas, y el formato del código y de su ruta
$ dotnet test tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj --no-build --filter "FullyQualifiedName~fuera_de_rango|FullyQualifiedName~decimales|FullyQualifiedName~ceros|FullyQualifiedName~mas_grande|FullyQualifiedName~otro_formato" --logger "console;verbosity=normal"
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 13 of 13 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002") [3 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002A") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX12") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RP99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN999A0020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("") [< 1 ms]
  Passed Crear_con_ceros_de_mas_a_la_derecha_se_acepta [1 ms]
  Passed Crear_con_la_progresiva_mas_grande_y_tres_decimales_se_acepta [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0","12.3456") [< 1 ms]
  Passed Crear_con_mas_de_tres_decimales_se_rechaza("0.0005","12.5") [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("0","1000000") [< 1 ms]
  Passed Crear_con_una_progresiva_fuera_de_rango_se_rechaza("1000000","1000001") [< 1 ms]

Test Run Successful.
Total tests: 13
     Passed: 13
 Total time: 0.4722 Seconds
[rc=0]

### 4. Falla provocada: cambiar el tramo desde afuera, o crearlo sin pasar por sus reglas
$ cat tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
namespace Tramos.Domain.Tests;

// Falla provocada: dos atajos que las reglas del tramo no dejan tomar.
public static class Intento
{
    public static void AcortarDesdeAfuera(Tramo tramo) => tramo.ProgresivaDestinoKm = 1m;

    public static Tramo CrearSinReglas() => new Tramo();
}
[rc=0]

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

Time Elapsed 00:00:01.16
[rc=1]

$ rm tests/EJ-N1.12.Tramos.Domain.Tests/Intento.cs
[rc=0]

### 5. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.12.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.12.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
  EJ-N1.12.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 103 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.12.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.12.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.12.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.12.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 162 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:27:01+00:00
```
