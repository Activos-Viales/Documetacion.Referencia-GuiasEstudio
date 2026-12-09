# EJ-N1.14 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:14:08 a 06:14:45 (hora de Argentina; 09:14:08 a 09:14:45 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`. `dotnet --version` da 10.0.403, el que fija `global.json`.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes de abajo se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. No hay base: la «base» es `AlmacenDeTramos`, en memoria.
- **Punto de partida:** la carpeta sin `bin` ni `obj`.
- **La falla provocada** cambia una línea con `sed`; el `grep` muestra la línea tal como quedó, y el paso 5 la deshace.
- **Las líneas `Now listening on: http://*:8080`, `Hosting environment` y parecidas** las escribe la API que cada prueba levanta dentro de su proceso (`WebApplicationFactory`); el puerto 8080 sale de la configuración de la imagen. No hay ningún puerto abierto.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.14-Ciclos-De-Vida.slnx` | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test` | 0 | 36 pruebas en verde: 8 en Application, 21 en Domain, 1 en Infrastructure y 6 en WebAPI (las 2 de la superficie y las 4 de los ciclos de vida) |
| 3 | las 4 pruebas de los ciclos de vida, con lo que imprimen | 0 | `RN99990040` lo confirmó la unidad de trabajo n.º 1 y `RN99990050` la n.º 2, las de sus pedidos (1, 2); en otra prueba, el pedido 1 tuvo la n.º 3 y el pedido 2 la n.º 4 |
| 4 | **Falla provocada:** `AddScoped<AltaDeTramoHandler>` pasa a `AddSingleton<AltaDeTramoHandler>` | **1** | 2 en rojo y 4 en verde en WebAPI. En Production (sin validación): las dos altas las confirmó la unidad n.º 1, y los pedidos tenían la 2 y la 3 (`Values differ at index [0]`, `Expected: 2`, `But was: 1`). En la prueba de la superficie, que no fija el entorno (`WebApplicationFactory` pone Development: la corrida no lo imprime, SIN VERIFICAR): la API no arranca, `Cannot consume scoped service 'Tramos.Infrastructure.EnMemoria.UnidadDeTrabajoEnMemoria' from singleton 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler'.`, lanzado en `WebApplicationBuilder.Build()` |
| 5 | Se vuelve a `AddScoped`; estado final, `dotnet test` | 0 | las 36 pruebas en verde |

## Lo que sirve a quien escribe

- **El síntoma de la dependencia cautiva, medido:** el handler Singleton se construye una vez y se queda con la unidad de trabajo n.º 1, que no es la de ninguno de los dos pedidos (2 y 3). Que esa unidad sea la de la raíz del contenedor, y que viva lo que vive la aplicación, no lo mide esta corrida: SIN VERIFICAR. Las dos altas se confirmaron, y nada falló a la vista: el error sólo se ve mirando quién confirmó.
- **El mismo registro equivocado, en la prueba que no fija el entorno,** frena el arranque con el mensaje de arriba (validación al construir el proveedor). Es una observación de esta corrida; el diagnóstico es tema de T-N1.10.7 y de EJ-N1.22.
- **El nombre del mensaje:** el contenedor nombra el primer servicio Scoped que encuentra en la cadena (handler → repositorio → unidad de trabajo), no `IUnidadDeTrabajo`.
- **Los números de las unidades** dependen del orden de las pruebas; las pruebas comparan, no fijan números.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera y la última línea son la hora de inicio y de fin.

```text
inicio 2026-12-09T09:14:08Z
### 1. Compila
$ dotnet --version
10.0.403
[rc=0]
$ dotnet build EJ-N1.14-Ciclos-De-Vida.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Infrastructure/EJ-N1.14.Tramos.Infrastructure.csproj (in 2.11 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Panel/EJ-N1.14.Tramos.Panel.csproj (in 2.11 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Domain/EJ-N1.14.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Contracts/EJ-N1.14.Tramos.Contracts.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Application/EJ-N1.14.Tramos.Application.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/EJ-N1.14.Tramos.Infrastructure.Tests.csproj (in 3.04 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/EJ-N1.14.Tramos.Domain.Tests.csproj (in 90 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/EJ-N1.14.Tramos.Application.Tests.csproj (in 7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI/EJ-N1.14.Tramos.WebAPI.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/EJ-N1.14.Tramos.WebAPI.Tests.csproj (in 3.45 sec).
  EJ-N1.14.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.14.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.14.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.14.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N1.14.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.14.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N1.14.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.14.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.14.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.14.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.06
[rc=0]
### 2. Las pruebas de cada capa y las de los ciclos de vida
$ dotnet test EJ-N1.14-Ciclos-De-Vida.slnx --no-build
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 76 ms - Tramos.Application.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 28 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 9 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 812 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
### 3. Lo que vio cada prueba de los ciclos de vida
$ dotnet test tests/EJ-N1.14.Tramos.WebAPI.Tests --no-build --filter FullyQualifiedName~CiclosDeVida --logger 'console;verbosity=detailed'
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
RN99990040: lo confirmó la unidad de trabajo n.º 1
RN99990050: lo confirmó la unidad de trabajo n.º 2
unidades de los pedidos: 1, 2
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
pedido 1: unidad de trabajo n.º 3; pedido 2: n.º 4
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido [144 ms]
  Standard Output Messages:
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Production
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
 RN99990040: lo confirmó la unidad de trabajo n.º 1
 RN99990050: lo confirmó la unidad de trabajo n.º 2
 unidades de los pedidos: 1, 2
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...


  Passed Scoped_cada_pedido_tiene_su_unidad_de_trabajo_y_al_terminar_se_descarta [15 ms]
  Standard Output Messages:
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Production
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
 pedido 1: unidad de trabajo n.º 3; pedido 2: n.º 4
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...


  Passed Singleton_el_almacen_es_uno_para_toda_la_aplicacion [2 ms]
  Standard Output Messages:
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Production
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...


  Passed Transient_la_consulta_de_rutas_es_nueva_cada_vez [2 ms]
  Standard Output Messages:
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Production
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 0.8562 Seconds
[rc=0]
### 4. Falla provocada: el caso de uso registrado como Singleton
$ sed -i 's/services.AddScoped<AltaDeTramoHandler>();/services.AddSingleton<AltaDeTramoHandler>();/' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
[rc=0]
$ grep -n 'AltaDeTramoHandler>' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
17:        services.AddSingleton<AltaDeTramoHandler>();
[rc=0]
$ dotnet test EJ-N1.14-Ciclos-De-Vida.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.14.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.14.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 54 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.14.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.14.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.14.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.14.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.14.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N1.14.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido [311 ms]
  Error Message:
     cada alta tiene que confirmarla la unidad de trabajo de su propio pedido
Assert.That(unidadesQueConfirmaron, Is.EqualTo(unidadesDeLosPedidos))
  Expected and actual are both <System.Collections.Generic.List`1[System.Int32]> with 2 elements
  Values differ at index [0]
  Expected: 2
  But was:  1

  Stack Trace:
     at Tramos.WebAPI.Tests.CiclosDeVidaTests.Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido() in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/CiclosDeVidaTests.cs:line 100
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.CiclosDeVidaTests.Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido() in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/CiclosDeVidaTests.cs:line 100
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.WebAPI.Tests.CiclosDeVidaTests.Cada_alta_la_confirma_la_unidad_de_trabajo_de_su_pedido()


  Standard Output Messages:
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Production
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI
 RN99990040: lo confirmó la unidad de trabajo n.º 1
 RN99990050: lo confirmó la unidad de trabajo n.º 1
 unidades de los pedidos: 2, 3
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...


  Failed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [9 ms]
  Error Message:
   System.AggregateException : Some services are not able to be constructed (Error while validating the service descriptor 'ServiceType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler Lifetime: Singleton ImplementationType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler': Cannot consume scoped service 'Tramos.Infrastructure.EnMemoria.UnidadDeTrabajoEnMemoria' from singleton 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler'.)
  ----> System.InvalidOperationException : Error while validating the service descriptor 'ServiceType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler Lifetime: Singleton ImplementationType: Tramos.Application.AltaDeTramo.AltaDeTramoHandler': Cannot consume scoped service 'Tramos.Infrastructure.EnMemoria.UnidadDeTrabajoEnMemoria' from singleton 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler'.
  ----> System.InvalidOperationException : Cannot consume scoped service 'Tramos.Infrastructure.EnMemoria.UnidadDeTrabajoEnMemoria' from singleton 'Tramos.Application.AltaDeTramo.AltaDeTramoHandler'.
  Stack Trace:
     at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
   at Microsoft.Extensions.DependencyInjection.ServiceCollectionContainerBuilderExtensions.BuildServiceProvider(IServiceCollection services, ServiceProviderOptions options)
   at Microsoft.Extensions.Hosting.HostApplicationBuilder.Build()
   at Microsoft.AspNetCore.Builder.WebApplicationBuilder.Build()
   at Program.<Main>$(String[] args) in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI/Program.cs:line 11
   at InvokeStub_Program.<Main>$(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
--- End of stack trace from previous location ---
   at Microsoft.Extensions.Hosting.HostFactoryResolver.HostingListener.CreateHost()
   at Microsoft.Extensions.Hosting.HostFactoryResolver.<>c__DisplayClass10_0.<ResolveHostFactory>b__0(String[] args)
   at Microsoft.AspNetCore.Mvc.Testing.DeferredHostBuilder.Build()
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.CreateHost(IHostBuilder builder)
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.ConfigureHostBuilder(IHostBuilder hostBuilder)
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.StartServer()
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.CreateDefaultClient(DelegatingHandler[] handlers)
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.CreateDefaultClient(Uri baseAddress, DelegatingHandler[] handlers)
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.CreateClient(WebApplicationFactoryClientOptions options)
   at Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory`1.CreateClient()
   at Tramos.WebAPI.Tests.SuperficieTests.Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI() in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/SuperficieTests.cs:line 15
   at Tramos.WebAPI.Tests.SuperficieTests.Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI() in /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/SuperficieTests.cs:line 20
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.GetResult()
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)
   at System.Threading.ExecutionContext.RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state)
--- End of stack trace from previous location ---
   at System.Threading.ExecutionContext.RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state)
   at NUnit.Framework.Internal.ContextUtils.DoIsolated(ContextCallback callback, Object state)
   at NUnit.Framework.Internal.ContextUtils.DoIsolated[T](Func`1 func)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.PerformWork()
--InvalidOperationException
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider..ctor(ICollection`1 serviceDescriptors, ServiceProviderOptions options)
--InvalidOperationException
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitConstructor(ConstructorCallSite constructorCallSite, CallSiteValidatorState state)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteVisitor`2.VisitCallSite(ServiceCallSite callSite, TArgument argument)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitConstructor(ConstructorCallSite constructorCallSite, CallSiteValidatorState state)
   at Microsoft.Extensions.DependencyInjection.ServiceLookup.CallSiteValidator.VisitCallSite(ServiceCallSite callSite, CallSiteValidatorState argument)
   at Microsoft.Extensions.DependencyInjection.ServiceProvider.ValidateService(ServiceDescriptor descriptor)


Failed!  - Failed:     2, Passed:     4, Skipped:     0, Total:     6, Duration: 404 ms - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N1.14.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 25 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 6 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=1]
### 5. Se corrige: vuelve a Scoped; estado final
$ sed -i 's/services.AddSingleton<AltaDeTramoHandler>();/services.AddScoped<AltaDeTramoHandler>();/' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
[rc=0]
$ grep -n 'AltaDeTramoHandler>' src/EJ-N1.14.Tramos.Application/DependencyInjection.cs
17:        services.AddScoped<AltaDeTramoHandler>();
[rc=0]
$ dotnet test EJ-N1.14-Ciclos-De-Vida.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.14.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.14.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.14.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N1.14.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.14.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 26 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21, Duration: 59 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N1.14.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.14.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 4 ms - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N1.14.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/src/EJ-N1.14.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.14.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.14-Ciclos-De-Vida/tests/EJ-N1.14.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 383 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
fin 2026-12-09T09:14:45Z
```
