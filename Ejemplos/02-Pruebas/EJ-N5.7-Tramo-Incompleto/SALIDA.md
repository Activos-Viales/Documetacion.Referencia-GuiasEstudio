# EJ-N5.7 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:20:00 a 11:20:15 (hora de Argentina; 14:20:00 a 14:20:15 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Paquetes:** NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0, de `Directory.Packages.props`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Dónde:** la captura se hizo sobre una copia del repo dentro del contenedor (sin `bin/`, `obj/` ni `.git`), para que la falla provocada no tocara el `Tramo.cs` de EJ-N3.16 en el disco. Las órdenes y las rutas son las mismas.
- **La falla provocada** cambia una línea de `Tramo.cs`: el `grep` muestra la línea tal como quedó, y el paso 4 la repone desde la copia.
- La línea «An issue was encountered verifying workloads» la imprime el SDK de la imagen al arrancar; no cambia el resultado.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N5.7-Tramo-Incompleto.slnx` | 0 | 0 avisos, 0 errores; compila también el `Domain` de EJ-N3.16, por la referencia |
| 2 | `dotnet test`, sin volver a compilar | 0 | 3 pruebas en verde |
| 3 | **Falla provocada:** en `Tramo.cs`, `EstaIncompleto => Codigo is null` pasa a `EstaIncompleto => false` | **1** | `Failed Un_tramo_sin_codigo_esta_incompleto`: `Expected: True But was: False`; 1 en rojo y 2 en verde |
| 4 | Se repone `Tramo.cs`; estado final, `dotnet test` | 0 | las 3 pruebas en verde |

## Salida completa

Cada orden aparece después de `$`, tal como la recibió el intérprete: sin las comillas. Para copiarla, usá la forma con comillas del `README.md` (`--logger "console;verbosity=normal"` y el `sed` entre comillas simples). `[rc=n]` es el código de salida de la orden.

```text
== Fecha (UTC): 2026-12-09 14:20:00

$ dotnet --version
10.0.403
[rc=0]

===== PASO 1: compila

$ dotnet build EJ-N5.7-Tramo-Incompleto.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 69 ms).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 4.7 sec).
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.01
[rc=0]

===== PASO 2: las pruebas, en verde

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --no-build --logger console;verbosity=normal
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [2 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]
  Passed Un_tramo_sin_codigo_no_tiene_ruta [< 1 ms]

Test Run Successful.
Total tests: 3
     Passed: 3
 Total time: 0.5955 Seconds
[rc=0]

===== PASO 3: falla provocada, la regla rota en Tramo.cs

$ cp ../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs /tmp/Tramo.cs.orig
[rc=0]

$ sed -i s/public bool EstaIncompleto => Codigo is null;/public bool EstaIncompleto => false;/ ../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
[rc=0]

$ grep -n EstaIncompleto ../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
28:    public bool EstaIncompleto => false;
[rc=0]

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [3 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [26 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19

1)    at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19


  Passed Un_tramo_sin_codigo_no_tiene_ruta [< 1 ms]

Test Run Failed.
Total tests: 3
     Passed: 2
     Failed: 1
 Total time: 0.6027 Seconds
[rc=1]

===== PASO 4: se repone Tramo.cs; estado final

$ cp /tmp/Tramo.cs.orig ../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
[rc=0]

$ grep -n EstaIncompleto ../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/Tramo.cs
28:    public bool EstaIncompleto => Codigo is null;
[rc=0]

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [7 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]
  Passed Un_tramo_sin_codigo_no_tiene_ruta [< 1 ms]

Test Run Successful.
Total tests: 3
     Passed: 3
 Total time: 0.6787 Seconds
[rc=0]
```
