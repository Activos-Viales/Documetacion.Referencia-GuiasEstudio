# EJ-N1.13 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:27:01 a 03:27:16 (hora de Argentina; 06:27:01 a 06:27:16 UTC, como la muestra el contenedor). Los pasos 3 y 4 se volvieron a correr de 10:18:31 a 10:18:44 (13:18:31 a 13:18:44 UTC), para mostrar la copia previa del handler.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base.
- **Las fallas provocadas** escriben un archivo o cambian uno: el `cat` muestra el archivo tal como quedó, y la orden siguiente lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.13-Alta-De-Tramo.slnx` | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test` | 0 | 32 pruebas en verde: 8 en Application (las 7 del alta y la de la capa), 21 en Domain, 1 en Infrastructure y 2 en WebAPI |
| 3 | **Falla provocada:** se quita del handler la regla del código repetido | **1** | `Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada`: `Expected: <Tramos.Domain.DomainException> But was: null`; 1 en rojo y 7 en verde |
| 4 | Se repone el handler; estado final, `dotnet test` | 0 | las 32 pruebas en verde |

## Lo que sirve a quien escribe

- **El rojo dice qué regla falta:** sin la pregunta al puerto, el segundo alta con el mismo código no lanza nada y la prueba espera `DomainException`. Las otras siete siguen en verde: cada prueba responde una sola pregunta.
- **Sin base:** las tres dependencias del handler (`ITramoRepository`, `IConsultaDeRutas`, `IUnidadDeTrabajo`) son dobles en memoria del proyecto de pruebas. Ni Infrastructure ni la WebAPI participan.
- **Quién confirma:** el handler confirma una sola vez, al final. Las pruebas de rechazo comprueban que no se guardó ni se confirmó nada.
- **La ruta que no existe** se rechaza con `DomainException`, como el código repetido: quien exponga el alta las traduce igual.
- **Las progresivas que el diccionario no admite** (`1000000`, `12.3456`) las rechaza `Tramo.Crear` dentro del alta, con la misma `DomainException`: el alta no guarda ni confirma nada. El alta sin código lo rechaza `CodigoDeTramo.Crear` («El código de tramo es obligatorio.»).

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio. Los pasos 3 y 4 de esta corrida se reemplazaron por los de la segunda, que va abajo con su hora de inicio y de fin.

```text
2026-12-09T06:27:01+00:00

### 1. Compila
$ dotnet build EJ-N1.13-Alta-De-Tramo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/EJ-N1.13.Tramos.WebAPI.Tests.csproj (in 229 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/EJ-N1.13.Tramos.Infrastructure.Tests.csproj (in 229 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EJ-N1.13.Tramos.Domain.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.WebAPI/EJ-N1.13.Tramos.WebAPI.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Infrastructure/EJ-N1.13.Tramos.Infrastructure.csproj (in 0.9 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Panel/EJ-N1.13.Tramos.Panel.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/EJ-N1.13.Tramos.Domain.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 0.6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Contracts/EJ-N1.13.Tramos.Contracts.csproj (in 0.8 ms).
  EJ-N1.13.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.13.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.13.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.13.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.13.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.13.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.13.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.13.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.10
[rc=0]

### 2. El alta y sus reglas, probadas sin base, y las pruebas de cada capa
$ dotnet test EJ-N1.13-Alta-De-Tramo.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 60 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 14 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 328 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

```

**Pasos 3 y 4, corridos otra vez** el 2026-12-09, de 10:18:31 a 10:18:44 (hora de Argentina; 13:18:31 a 13:18:44 UTC), con la misma imagen y sobre el estado que dejan los pasos 1 y 2. La corrida anterior no mostraba la copia del handler que se guarda antes de cambiarlo; ésta la muestra (la primera orden del paso 3). Primera y última línea: la hora de inicio y de fin.

```text
2026-12-09T13:18:31+00:00

### 3. Falla provocada: el handler sin la regla del código repetido
$ cp src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs /tmp/AltaDeTramoHandler.cs
[rc=0]

$ sed -i '/Regla del alta: dos tramos no comparten código/,+3d' src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]

$ cat src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
using Tramos.Domain;

namespace Tramos.Application.AltaDeTramo;

/// <summary>
/// El caso de uso del alta de un tramo desde la aplicación (escenario E1).
/// Las reglas que hacen que un tramo pueda existir están en Tramo.Crear; aquí van las del alta.
/// </summary>
public class AltaDeTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IConsultaDeRutas _rutas;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public AltaDeTramoHandler(ITramoRepository repository, IConsultaDeRutas rutas, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _rutas = rutas;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<Guid> Handle(AltaDeTramoCommand command, CancellationToken ct = default)
    {
        // Desde la aplicación el código es obligatorio: un tramo incompleto sólo llega desde QGIS.
        var codigo = CodigoDeTramo.Crear(command.Codigo);

        // Regla del alta: el tramo pertenece a una ruta que ya existe. Se le pregunta al puerto, no a la base.
        if (!await _rutas.ExisteAsync(codigo.Ruta, ct))
            throw new DomainException($"La ruta {codigo.Ruta} no existe.");

        var tramo = Tramo.Crear(codigo, command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _repository.AddAsync(tramo, ct);

        // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return tramo.Id;
    }
}
[rc=0]

$ dotnet test tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.13.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [73 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada() in /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs:line 37
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada() in /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/AltaDeTramoHandlerTests.cs:line 37
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.Application.Tests.AltaDeTramoHandlerTests.El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada()



Failed!  - Failed:     1, Passed:     7, Skipped:     0, Total:     8, Duration: 94 ms - Tramos.Application.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/AltaDeTramoHandler.cs src/EJ-N1.13.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
[rc=0]

### 4. Estado final: compila y las pruebas pasan
$ dotnet test EJ-N1.13-Alta-De-Tramo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.13.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.13.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 5 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.13.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 23 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.13.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.13.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 19 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.13.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.13.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 294 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T13:18:44+00:00
```
