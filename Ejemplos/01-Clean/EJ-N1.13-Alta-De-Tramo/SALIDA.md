# EJ-N1.13 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 00:13:05 a 00:13:29 (hora de Argentina; el contenedor la muestra en UTC).
- **Turno:** 897, perfil `prioritario`, 2 CPU y 4 GB; cerrado «terminado».
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con `--user` del usuario y `HOME=/tmp`. SDK 10.0.403.
- **Repo:** montado sólo para lectura y copiado a `/tmp/rg` (base técnica `79d501f` más los archivos de EJ-N1.12 y de este ejemplo, todavía sin commit). El rojo se provocó en la copia; el código de esta carpeta es el del verde.
- **Red:** sólo para el restore de NuGet.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.13-Alta-De-Tramo.slnx` | 0 | compila `Tramos.Domain` (de EJ-N1.12), `Tramos.Application` y las pruebas; 0 avisos, 0 errores |
| 1 | `dotnet list … reference` | 0 | `Application` → el `Domain` de EJ-N1.12; las pruebas → sólo `Application` |
| 2 | **Rojo:** se quitan del handler las dos líneas de la regla (el `diff` está en la salida) y `dotnet test` | **1** | 3 en verde y 1 en rojo: `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada`, «Expected: <Tramos.Domain.DomainException> But was: null» |
| 3 | **Verde:** el handler original y `dotnet test` | 0 | 4 de 4 en verde |
| 4 | Las pruebas de EJ-N1.12, desde su carpeta | 0 | `Passed!  - Failed: 0, Passed: 11` |

## Lo que sirve a quien escribe

- **El rojo prueba la prueba:** sin la regla, la prueba del código repetido falla y las otras tres siguen en verde. Una prueba que nunca se vio fallar no dice si mira la regla.
- **Qué no levanta:** ni base, ni Infrastructure, ni WebAPI. El proyecto de pruebas referencia sólo `Application`, y el doble del puerto vive en el proyecto de pruebas.
- **Dónde vive cada regla:** el formato del código y las progresivas, en `Domain` (EJ-N1.12); que el alta desde la aplicación exija el código y que no se repita, en el handler. La regla del código repetido también tendrá su índice único en la base (parte de persistencia): son dos defensas, no una.
- **Nombres:** intención en español y patrón en inglés (`AltaDeTramoCommand`, `AltaDeTramoHandler`, `ExistsByCodigoAsync`), según la convención de la guía de arquitectura del laboratorio.

## Cómo se reproduce

El guion que corrió en el contenedor, tal cual (el repo en `/src`, sólo lectura):

```bash
#!/bin/bash
# EJ-N1.13 — el alta de un tramo con el repositorio como puerto, probada sin base (fase 1202, eslabón 1).
set -u
paso(){ echo; echo "### $*"; }
run(){ echo "\$ $*"; "$@" 2>&1; local rc=$?; echo "[rc=$rc]"; return 0; }
date -Iseconds
paso "Copia de RG/ a /tmp/rg (RG/ queda intacto)"
mkdir -p /tmp/rg && cp -a /src/. /tmp/rg/ && echo copiado
cd /tmp/rg
run dotnet --version
cd Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo
run find . -type f -not -path '*/bin/*' -not -path '*/obj/*'

paso "1. Compila: Application referencia el Domain de EJ-N1.12 (no lo copia)"
run dotnet build EJ-N1.13-Alta-De-Tramo.slnx
run dotnet list src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj reference
run dotnet list tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj reference

H=src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
paso "2. Primero en rojo: el handler sin la regla del código repetido"
cp $H /tmp/handler.original
sed -i '/ExistsByCodigoAsync/,+1d' $H
run diff /tmp/handler.original $H
run dotnet test EJ-N1.13-Alta-De-Tramo.slnx --logger "console;verbosity=normal"

paso "3. Después en verde: el handler con la regla"
cp /tmp/handler.original $H
run diff /tmp/handler.original $H
run dotnet test EJ-N1.13-Alta-De-Tramo.slnx --logger "console;verbosity=normal"

paso "4. La regla del tramo sigue en verde (las pruebas de EJ-N1.12, desde su carpeta)"
run dotnet test ../EJ-N1.12-Entidad-Tramo/EJ-N1.12-Entidad-Tramo.slnx
date -Iseconds
exit 0
```

## Salida completa

```text
2026-12-09T03:13:05+00:00

### Copia de RG/ a /tmp/rg (RG/ queda intacto)
copiado
$ dotnet --version
10.0.403
[rc=0]
$ find . -type f -not -path */bin/* -not -path */obj/*
./EJ-N1.13-Alta-De-Tramo.slnx
./tests/Directory.Packages.props
./tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj
./tests/EJ-N1.13.Tramos.Application.Tests/FakeTramoRepository.cs
./tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs
./src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj
./src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoCommand.cs
./src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]

### 1. Compila: Application referencia el Domain de EJ-N1.12 (no lo copia)
$ dotnet build EJ-N1.13-Alta-De-Tramo.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 84 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj (in 5.14 sec).
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Application.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.96
[rc=0]
$ dotnet list src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj reference
Project reference(s)
--------------------
../../../EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/EJ-N1.12.Tramos.Domain.csproj
[rc=0]
$ dotnet list tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj reference
Project reference(s)
--------------------
../../src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj
[rc=0]

### 2. Primero en rojo: el handler sin la regla del código repetido
$ diff /tmp/handler.original src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
21,22d20
<         if (await _repository.ExistsByCodigoAsync(codigo, ct))
<             throw new DomainException($"Ya existe un tramo con el código {codigo}.");
[rc=1]
$ dotnet test EJ-N1.13-Alta-De-Tramo.slnx --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Application.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [69 ms]
  Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [26 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada() in /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada() in /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs:line 33
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()


  Passed El_alta_sin_codigo_se_rechaza_y_no_guarda_nada [< 1 ms]
  Passed El_alta_valida_guarda_el_tramo_y_devuelve_su_id [11 ms]

Test Run Failed.
Total tests: 4
     Passed: 3
     Failed: 1
 Total time: 1.5961 Seconds
[rc=1]

### 3. Después en verde: el handler con la regla
$ diff /tmp/handler.original src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]
$ dotnet test EJ-N1.13-Alta-De-Tramo.slnx --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Application.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/rg/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [8 ms]
  Passed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [4 ms]
  Passed El_alta_sin_codigo_se_rechaza_y_no_guarda_nada [< 1 ms]
  Passed El_alta_valida_guarda_el_tramo_y_devuelve_su_id [4 ms]

Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 1.2621 Seconds
[rc=0]

### 4. La regla del tramo sigue en verde (las pruebas de EJ-N1.12, desde su carpeta)
$ dotnet test ../EJ-N1.12-Entidad-Tramo/EJ-N1.12-Entidad-Tramo.slnx
  Determining projects to restore...
  Restored /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/EJ-N1.12.Tramos.Domain.Tests.csproj (in 222 ms).
  1 of 2 projects are up-to-date for restore.
  EJ-N1.12.Tramos.Domain -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/src/EJ-N1.12.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.12.Tramos.Domain.Tests -> /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/rg/Ejemplos/01-Clean/EJ-N1.12-Entidad-Tramo/tests/EJ-N1.12.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 14 ms - Tramos.Domain.Tests.dll (net10.0)
[rc=0]
2026-12-09T03:13:29+00:00
```
