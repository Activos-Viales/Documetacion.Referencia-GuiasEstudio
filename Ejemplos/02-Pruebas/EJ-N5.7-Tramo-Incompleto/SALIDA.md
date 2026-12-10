# EJ-N5.7 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 20:29:39 a 20:30:08 (hora de Argentina; 23:29:39 a 23:30:08 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Paquetes:** NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0, de `Directory.Packages.props`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Dónde:** la captura se hizo sobre una copia del repo dentro del contenedor, en `/tmp/repo` (sin `bin/`, `obj/` ni `.git`), para que la falla provocada no tocara el `Tramo.cs` de EJ-N3.16 en el disco. Las órdenes son las mismas; en las rutas de la salida, `/tmp/repo` ocupa el lugar de `/repo`.
- **La falla provocada** cambia una línea de `Tramo.cs`: el `grep` muestra la línea tal como quedó, y el paso 4 la repone desde la copia.
- La línea «An issue was encountered verifying workloads» la imprime el SDK de la imagen al arrancar; no cambia el resultado.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N5.7-Tramo-Incompleto.slnx` | 0 | 0 avisos, 0 errores; compila también el `Domain` de EJ-N3.16, por la referencia |
| 2 | `dotnet test`, sin volver a compilar | 0 | 2 pruebas en verde |
| 3 | **Falla provocada:** en `Tramo.cs`, `EstaIncompleto => Codigo is null` pasa a `EstaIncompleto => false` | **1** | `Failed Un_tramo_sin_codigo_esta_incompleto`: `Expected: True But was: False`; 1 en rojo y 1 en verde |
| 4 | Se repone `Tramo.cs`; estado final, `dotnet test` | 0 | las 2 pruebas en verde |

## Salida completa

Cada orden aparece después de `$` tal como se escribe, con sus comillas. `[rc=n]` es el código de salida de la orden.

```text
== Fecha (UTC): 2026-12-09 23:29:39

$ dotnet --version
10.0.403
[rc=0]

===== PASO 1: compila

$ dotnet build EJ-N5.7-Tramo-Incompleto.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/EJ-N5.7.Tramos.Domain.UnitTests.csproj (in 13.11 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 3 ms).
  EJ-N3.16.Tramos.Domain -> /tmp/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:20.78
[rc=0]

===== PASO 2: las pruebas, en verde

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --no-build --logger "console;verbosity=normal"
Test run for /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [4 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.6005 Seconds
[rc=0]

===== PASO 3: falla provocada, la regla rota en Tramo.cs

$ D=../../01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain
[rc=0]

$ cp $D/Tramo.cs /tmp/Tramo.cs.orig
[rc=0]

$ sed -i 's/public bool EstaIncompleto => Codigo is null;/public bool EstaIncompleto => false;/' $D/Tramo.cs
[rc=0]

$ grep -n EstaIncompleto $D/Tramo.cs
28:    public bool EstaIncompleto => false;
[rc=0]

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /tmp/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
Test run for /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [3 ms]
  Failed Un_tramo_sin_codigo_esta_incompleto [20 ms]
  Error Message:
     Assert.That(tramo.EstaIncompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19

1)    at Tramos.Domain.UnitTests.TramoIncompletoTests.Un_tramo_sin_codigo_esta_incompleto() in /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/TramoIncompletoTests.cs:line 19



Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 0.6421 Seconds
[rc=1]

===== PASO 4: se repone Tramo.cs; estado final

$ cp /tmp/Tramo.cs.orig $D/Tramo.cs
[rc=0]

$ grep -n EstaIncompleto $D/Tramo.cs
28:    public bool EstaIncompleto => Codigo is null;
[rc=0]

$ dotnet test EJ-N5.7-Tramo-Incompleto.slnx --logger "console;verbosity=normal"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /tmp/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N5.7.Tramos.Domain.UnitTests -> /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
Test run for /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/02-Pruebas/EJ-N5.7-Tramo-Incompleto/tests/EJ-N5.7.Tramos.Domain.UnitTests/bin/Debug/net10.0/Tramos.Domain.UnitTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_tramo_con_codigo_no_esta_incompleto [3 ms]
  Passed Un_tramo_sin_codigo_esta_incompleto [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.6373 Seconds
[rc=0]

== Fin (UTC): 2026-12-09 23:30:08
```
