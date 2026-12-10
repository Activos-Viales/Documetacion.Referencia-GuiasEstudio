# EJ-N5.11 · Salida

La E2E del alta del tramo contra el sistema de EJ-N4.10 (la base, la API y el panel), con Chromium en otro contenedor: el caso en verde con la base recién sembrada, en rojo con el código ya usado, y en rojo con la API apagada (la falla provocada). Cada rojo deja escrito lo que veía la persona.

## Qué se corrió

- **Fecha:** 2026-12-09, de 17:54:44 a 18:01:47 UTC (14:54 a 15:01, hora de Argentina).
- **Imágenes**, con su digest leído con `docker image inspect` el mismo día:
  - `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`);
  - `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`); `dotnet --version` da 10.0.403, el que fija `global.json`;
  - `mcr.microsoft.com/playwright:v1.62.1-noble` (`sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`): Node v24.18.1 y Chromium de la revisión 1234 (151.0.7922.34).
- **Playwright:** el cliente es `Microsoft.Playwright` 1.62.0, el que trae `Microsoft.Playwright.NUnit` 1.62.0 de `Directory.Packages.props`. El servidor es `playwright@1.62.0`, que `npx` baja de npm al arrancar el contenedor del navegador, y usa el Chromium de la imagen: la revisión que pide (1234) es la que trae la imagen (paso 1). La documentación de Playwright pide la misma versión en las pruebas y en el servidor (https://playwright.dev/dotnet/docs/docker, «Remote connection»); la imagen es de la 1.62.1, y el servidor y el cliente, de la 1.62.0. Que la restauración resuelve el cliente en la 1.62.0 lo muestra `dotnet list package --include-transitive` (paso 7, corrido aparte el mismo día).
- **Cómo:** con `compose.yaml` desde esta carpeta, el proyecto `guias-ej-n5-11` y la clave en un archivo fuera del repositorio. Se sumó un segundo archivo, también fuera del repositorio (`-f`), con dos cambios que no son del ejemplo:
  - límites de CPU y memoria por servicio, 2 CPU y 4 GB en total;
  - la base en memoria (`tmpfs` en `/var/lib/postgresql`) en lugar del volumen. Con el equipo muy cargado, el primer intento con el volumen se cortó en la inicialización: el servidor temporal no terminó de cerrarse en 60 s (`pg_ctl: server does not shut down`) y la base salió con 1. La SALIDA de EJ-N4.10 cuenta lo mismo y lo resolvió igual. El `compose.yaml` del ejemplo sigue con el volumen.
- **Las órdenes** se escriben como las correría el lector, con `--env-file ../../../../e2e.env`, omitido en cada línea; el `-f` del segundo archivo no es del lector.
- **`[rc=…]`** es el código de salida de la orden.
- **Los intentos anteriores**, de 17:42 a 17:54 UTC: el primero es el `up` que se cortó en la base (arriba); el segundo, ya con la base en memoria, dio el mismo verde y el mismo rojo del código repetido. Su falla provocada no valió: `apagar-api` anotaba el número de proceso de la subshell y no el de la API, y la API siguió respondiendo («la API responde: 200»). Se corrigió `sistema.sh` (la función `servicio` y la espera en `apagar-api`), se bajó todo con `down -v` y se corrió de nuevo desde cero. Lo de abajo es esa segunda corrida.

## Resultado, paso por paso

| Paso | Qué se ve | Resultado |
| --- | --- | --- |
| 0 | `up -d --wait`: la base, el sistema y el navegador, sanos | rc 0, en 1 min 38 s |
| 1 | El sistema compiló (0 avisos, 0 errores), sembró 2 zonas, 3 rutas y 2 tramos, y levantó la API y el panel; el navegador escucha en `ws://0.0.0.0:3000/` con `playwright` 1.62.0 | listo |
| 2 | **Verde:** el caso carga `RN99990040`, lee «Tramo RN99990040 guardado.», y la API devuelve el tramo en la consulta de la ruta `RN9999` | Passed: 1 |
| 3 | **Rojo, el código repetido:** el mismo caso, sin bajar el sistema. La pantalla queda en `ErrorDeEntrada`, con «Ya existe un tramo con el código RN99990040.» debajo del código | Failed: 1 |
| 4 | **Rojo, la falla provocada:** la API apagada (`la API responde: 000`). La pantalla queda en `Indisponible`, con «No se pudo guardar: el servicio de tramos no responde…», y lo cargado sigue en el formulario | Failed: 1 |
| 5 | Sin `E2E__Panel` ni `E2E__Navegador`, el caso queda ignorado; con el filtro `Category!=E2E`, no corre | Skipped: 1; ninguna prueba |
| 6 | `down -v`: los contenedores, la red y el volumen, borrados | rc 0 |
| 7 | Aparte (2026-12-09, de 20:31 a 20:40, hora de Argentina): `dotnet list package --include-transitive` del proyecto de la prueba, en una copia dentro del contenedor del SDK 10.0.403, con el `Directory.Packages.props` de la raíz: `Microsoft.Playwright.NUnit` 1.62.0 y, transitivo, `Microsoft.Playwright` 1.62.0 | rc 0 |

En los dos rojos, el mensaje de Playwright dice qué esperaba y qué encontró (`'Exito'` contra `'ErrorDeEntrada'` o `'Indisponible'`), muestra el árbol accesible de la página en ese momento y la línea del caso que falló (`AltaDelTramoTests.cs:line 34`). La base del caso agrega lo que veía la persona: el estado y los avisos.

## Salida completa

### 0. El sistema, arriba

```text
$ docker compose up -d --wait
2026-12-09T17:54:44Z
 Network guias-ej-n5-11_default Creating 
 Network guias-ej-n5-11_default Created 
 Container guias-ej-n5-11-base-1 Creating 
 Container guias-ej-n5-11-navegador-1 Creating 
 Container guias-ej-n5-11-base-1 Created 
 Container guias-ej-n5-11-sistema-1 Creating 
 Container guias-ej-n5-11-navegador-1 Created 
 Container guias-ej-n5-11-sistema-1 Created 
 Container guias-ej-n5-11-navegador-1 Starting 
 Container guias-ej-n5-11-base-1 Starting 
 Container guias-ej-n5-11-navegador-1 Started 
 Container guias-ej-n5-11-base-1 Started 
 Container guias-ej-n5-11-base-1 Waiting 
 Container guias-ej-n5-11-base-1 Healthy 
 Container guias-ej-n5-11-sistema-1 Starting 
 Container guias-ej-n5-11-sistema-1 Started 
 Container guias-ej-n5-11-base-1 Waiting 
 Container guias-ej-n5-11-sistema-1 Waiting 
 Container guias-ej-n5-11-navegador-1 Waiting 
 Container guias-ej-n5-11-navegador-1 Healthy 
 Container guias-ej-n5-11-base-1 Healthy 
 Container guias-ej-n5-11-sistema-1 Healthy 
[rc=0]
2026-12-09T17:56:22Z
```

### 1 a 4. El sistema y el navegador; el verde, el rojo del código repetido y la falla provocada

```text
$ docker compose ps --format '{{.Service}} {{.Image}} {{.Status}}'
base postgis/postgis:18-3.7 Up About a minute (healthy)
navegador mcr.microsoft.com/playwright:v1.62.1-noble Up About a minute (healthy)
sistema mcr.microsoft.com/dotnet/sdk:10.0.403 Up About a minute (healthy)
$ docker compose logs --no-log-prefix sistema
$ dotnet --version
10.0.403
$ dotnet build EJ-N5.11-E2E-Alta-Tramo.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:50.48
$ (semilla)
Base «tramos»: migraciones 20261209052518_Inicial, 20261209054648_Bacheos.
Sembrado: 2 zonas, 3 rutas y 2 tramos.
listo: la API en 127.0.0.1:5071 y el panel en 0.0.0.0:5081 (2026-12-09T17:56:20Z)
$ docker compose logs --no-log-prefix navegador
Listening on ws://0.0.0.0:3000/
$ docker compose exec navegador sh -c 'node --version; ls /ms-playwright; grep '"version"' /tmp/.npm/_npx/*/node_modules/playwright/package.json; grep -A3 '"chromium"' /tmp/.npm/_npx/*/node_modules/playwright-core/browsers.json'
v24.18.1
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
  "version": "1.62.0",
      "name": "chromium",
      "revision": "1234",
      "installByDefault": true,
      "browserVersion": "151.0.7922.34",

### verde
2026-12-09T17:56:39Z
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000, RN99990040 Pavimentada 20.000-31.500

NUnit Adapter 5.0.0.0: Test execution complete
  Passed ElTramoGuardadoSigueEnLaConsulta [4 s]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 5.5955 Seconds
[rc=0]

### rojo-repetido
2026-12-09T17:56:45Z
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «Ya existe un tramo con el código RN99990040.»

NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [7 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    2 × locator resolved to <div class="alta" data-estado="Enviando">…</div>
      - unexpected value "Enviando"
    12 × locator resolved to <div class="alta" data-estado="ErrorDeEntrada">…</div>
       - unexpected value "ErrorDeEntrada"
Aria snapshot:
- alert:
  - paragraph: "No se guardó el tramo: revisá los datos marcados y volvé a guardar."
- text: Código
- textbox "Código" [invalid]: RN99990040
- paragraph: Por ejemplo, RN99990040.
- text: Ya existe un tramo con el código RN99990040. Superficie
- combobox "Superficie":
  - option "Elegí una"
  - option "Pavimentada" [selected]
  - option "No pavimentada"
- text: Progresiva de origen (km)
- spinbutton "Progresiva de origen (km)": "20"
- text: Progresiva de destino (km)
- spinbutton "Progresiva de destino (km)": "31.5"
- button "Guardar"
- link "Cancelar":
  - /url: tramos
  Stack Trace:
     at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, FrameExpectOptions expectOptions, Object expected, String message, String title) in /_/src/Playwright/Core/AssertionsBase.cs:line 97
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue[] expectedText, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 69
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue textValue, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 61
   at Tramos.E2E.AltaDelTramoTests.ElTramoGuardadoSigueEnLaConsulta() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/AltaDelTramoTests.cs:line 34
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

  Standard Output Messages:
 Lo que veía la persona: estado «ErrorDeEntrada».
   aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
   aviso: «Ya existe un tramo con el código RN99990040.»



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 7.6426 Seconds
[rc=1]

### falla provocada: la API apagada
2026-12-09T17:56:54Z
$ docker compose exec sistema bash sistema.sh apagar-api
la API responde: 000
[rc=0]
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «Indisponible».
  aviso: «No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.»

NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [7 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'Indisponible' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    14 × locator resolved to <div class="alta" data-estado="Indisponible">…</div>
       - unexpected value "Indisponible"
Aria snapshot:
- alert:
  - paragraph: "No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos."
- text: Código
- textbox "Código": RN99990040
- paragraph: Por ejemplo, RN99990040.
- text: Superficie
- combobox "Superficie":
  - option "Elegí una"
  - option "Pavimentada" [selected]
  - option "No pavimentada"
- text: Progresiva de origen (km)
- spinbutton "Progresiva de origen (km)": "20"
- text: Progresiva de destino (km)
- spinbutton "Progresiva de destino (km)": "31.5"
- button "Guardar"
- link "Cancelar":
  - /url: tramos
  Stack Trace:
     at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, FrameExpectOptions expectOptions, Object expected, String message, String title) in /_/src/Playwright/Core/AssertionsBase.cs:line 97
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue[] expectedText, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 69
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue textValue, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 61
   at Tramos.E2E.AltaDelTramoTests.ElTramoGuardadoSigueEnLaConsulta() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/AltaDelTramoTests.cs:line 34
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

  Standard Output Messages:
 Lo que veía la persona: estado «Indisponible».
   aviso: «No se pudo guardar: el servicio de tramos no responde. Lo que cargaste sigue en el formulario; probá guardar de nuevo en unos minutos.»



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 8.8061 Seconds
[rc=1]
2026-12-09T17:57:06Z
```

### 5. Sin las variables, y con el filtro de un paso que deja fuera la E2E

```text
### sin las variables, y con el filtro de un paso que deja fuera la E2E
2026-12-09T17:57:15Z
$ docker compose exec -w /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo sistema env -u E2E__Panel -u E2E__Navegador dotnet test tests/EJ-N5.11.Tramos.E2E --no-build --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
ElTramoGuardadoSigueEnLaConsulta: Sin sistema: falta la variable E2E__Navegador.
NUnit Adapter 5.0.0.0: Test execution complete
  Skipped ElTramoGuardadoSigueEnLaConsulta [442 ms]

Test Run Successful.
Total tests: 1
    Skipped: 1
 Total time: 1.0558 Seconds
[rc=0]
$ docker compose exec -w /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo sistema dotnet test tests/EJ-N5.11.Tramos.E2E --no-build --filter "Category!=E2E"
No test matches the given testcase filter `Category!=E2E` in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll

[rc=0]
```

### 6. Todo abajo

```text
$ docker compose down -v
2026-12-09T17:57:25Z
 Container guias-ej-n5-11-navegador-1 Stopping 
 Container guias-ej-n5-11-sistema-1 Stopping 
 Container guias-ej-n5-11-navegador-1 Stopped 
 Container guias-ej-n5-11-navegador-1 Removing 
 Container guias-ej-n5-11-sistema-1 Stopped 
 Container guias-ej-n5-11-sistema-1 Removing 
 Container guias-ej-n5-11-navegador-1 Removed 
 Container guias-ej-n5-11-sistema-1 Removed 
 Container guias-ej-n5-11-base-1 Stopping 
 Container guias-ej-n5-11-base-1 Stopped 
 Container guias-ej-n5-11-base-1 Removing 
 Container guias-ej-n5-11-base-1 Removed 
 Network guias-ej-n5-11_default Removing 
 Network guias-ej-n5-11_default Removed 
[rc=0]
2026-12-09T18:01:47Z
```

### 7. El cliente de Playwright que resuelve la restauración

Aparte, sin base, sistema ni navegador: el contenedor `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura en `/repo`, y una copia en `/tmp/w` de `global.json`, `Directory.Packages.props` y esta carpeta (sin `bin/` ni `obj/`):

```text
2026-12-09T20:31:53-03:00
$ dotnet --version
10.0.403
$ dotnet restore tests/EJ-N5.11.Tramos.E2E
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/EJ-N5.11.Tramos.E2E.csproj (in 1.12 min).
[rc=0]
$ dotnet list tests/EJ-N5.11.Tramos.E2E package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N5.11.Tramos.E2E' has the following package references
   [net10.0]: 
   Top-level Package                 Requested   Resolved
   > Microsoft.NET.Test.Sdk          17.14.0     17.14.0 
   > Microsoft.Playwright.NUnit      1.62.0      1.62.0  
   > NUnit                           4.3.2       4.3.2   
   > NUnit3TestAdapter               5.0.0       5.0.0   

   Transitive Package                                         Resolved
   > Microsoft.ApplicationInsights                            2.22.0  
   > Microsoft.Bcl.AsyncInterfaces                            6.0.0   
   > Microsoft.CodeCoverage                                   17.14.0 
   > Microsoft.Playwright                                     1.62.0  
   > Microsoft.Playwright.TestAdapter                         1.62.0  
   > Microsoft.Testing.Extensions.Telemetry                   1.5.3   
   > Microsoft.Testing.Extensions.TrxReport.Abstractions      1.5.3   
   > Microsoft.Testing.Extensions.VSTestBridge                1.5.3   
   > Microsoft.Testing.Platform                               1.5.3   
   > Microsoft.Testing.Platform.MSBuild                       1.5.3   
   > Microsoft.TestPlatform.ObjectModel                       17.14.0 
   > Microsoft.TestPlatform.TestHost                          17.14.0 
   > Newtonsoft.Json                                          13.0.3  
   > System.ComponentModel.Annotations                        5.0.0   

[rc=0]
[rc=0]
2026-12-09T20:40:12-03:00
```
