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

## Corrida del 2026-12-10: el caso sin la espera del circuito, y un tramo que no llega a la base

Lo de arriba es la corrida del 2026-12-09 y queda como pasó. Ésta mira dos cosas que esa corrida no vio: qué pasa si el caso no espera el primer dibujo del circuito, y si la última verificación, la consulta a la API, se pone en rojo cuando el tramo no llegó a la base.

- **Fecha:** 2026-12-10, de 05:56:26 a 06:13:45, hora de Argentina (08:56:26 a 09:13:45 UTC). Entre el `up` y el paso 1 pasaron 15 min por una orden auxiliar que quedó colgada (leer la salida del proceso del contenedor `sistema`), no por el sistema; se la cortó y el resto siguió.
- **Imágenes y cómo:** las mismas tres imágenes y el mismo `compose.yaml`, desde esta carpeta, con un segundo archivo fuera del repositorio, como el 2026-12-09: límites de CPU y memoria y la base en memoria (`tmpfs`). La clave, en un archivo fuera del repositorio.
- **Los cambios, sólo en la copia:** `sistema.sh` compila sobre `/tmp/w`, una copia dentro del contenedor; el repositorio está montado en sólo lectura. Los dos cambios de abajo se hicieron con `sed` en esa copia, y el `diff` de cada uno compara con el original de `/repo`.
- **Entre corrida y corrida** se borró el tramo `RN99990040` de la base (`delete from "Tramos" where "Codigo" = 'RN99990040'`, con `psql` en el contenedor `base`), para que el código repetido no tape lo que se mira.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 0 | `up -d --wait` | 0 | la base, el sistema y el navegador, sanos |
| 1 | El caso tal cual, con la espera (control) | 0 | Passed, 13 s; la consulta devuelve `RN99990040` |
| 2 | **Sin la espera:** `E2EBase.cs` sin la línea `await dibujado.Task.WaitAsync(…)`; cinco corridas | 1, 1, 1, 1, 0 | **4 de 5 en rojo**, en `data-estado`: `ErrorDeEntrada`, porque se perdió un dato que el caso había escrito: el código («El código de tramo es obligatorio.», corridas 1, 3 y 4) o la superficie («Elegí la superficie: pavimentada o no pavimentada.», corrida 2). La 5.ª pasó |
| 3 | **El tramo que no llega a la base:** `AltaDeTramoHandler.cs` de EJ-N4.10 sin `await _unidadDeTrabajo.ConfirmarAsync(ct);`; la API, recompilada y levantada otra vez (`la API responde: 200`) | 1 | la pantalla queda en `Exito` con «Tramo RN99990040 guardado.», y el caso **falla en la consulta a la API** (`AltaDelTramoTests.cs`, línea 45): «Expected: exactly one item equal to …RN99990040… But was: 0 matching items». En la base, 0 filas con ese código |
| 4 | `down -v` | 0 | todo abajo |

**Lo que muestran.** Sin la espera, lo escrito antes del primer dibujo del circuito se pierde, y el caso falla casi siempre, pero no siempre: una corrida en verde no prueba que la espera sobre. Con el caso de uso sin confirmar, todo lo que ve la persona dice que se guardó; sólo la consulta lo desmiente. El aviso y el testigo no alcanzan para la promesa «queda registrado».

La salida completa, sin las pilas de llamadas (`Stack Trace`) de NUnit:

```text
################ 0. docker compose up -d --wait  [2026-12-10T08:56:26Z]
 Container guias-ej-n5-11-sistema-1 Waiting 
 Container guias-ej-n5-11-navegador-1 Healthy 
 Container guias-ej-n5-11-base-1 Healthy 
 Container guias-ej-n5-11-sistema-1 Healthy 
[rc=0]

################ 1. El caso, con la espera del circuito (control)  [2026-12-10T09:12:09Z]
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000, RN99990040 Pavimentada 20.000-31.500
NUnit Adapter 5.0.0.0: Test execution complete
  Passed ElTramoGuardadoSigueEnLaConsulta [13 s]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 14.3160 Seconds
[rc=0]

################ 2. El caso sin la espera del circuito: la copia de E2EBase.cs sin la línea de WaitAsync  [2026-12-10T09:12:24Z]
--- /repo/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/E2EBase.cs
+++ tests/EJ-N5.11.Tramos.E2E/E2EBase.cs
@@ -63,7 +63,6 @@
         try
         {
             await Page.GotoAsync(ruta);
-            await dibujado.Task.WaitAsync(TimeSpan.FromSeconds(15));
         }
         finally
         {
    0 Error(s)

Time Elapsed 00:00:03.81

################ 2.1 sin la espera, corrida 1 de 5  [2026-12-10T09:12:29Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 1
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «El código de tramo es obligatorio.»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [6 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    - locator resolved to <div class="alta" data-estado="Enviando">…</div>
    - unexpected value "Enviando"
    13 × locator resolved to <div class="alta" data-estado="ErrorDeEntrada">…</div>
       - unexpected value "ErrorDeEntrada"
Aria snapshot:
- alert:
  - paragraph: "No se guardó el tramo: revisá los datos marcados y volvé a guardar."
- text: Código
- textbox "Código" [invalid]
- paragraph: Por ejemplo, RN99990040.
- text: El código de tramo es obligatorio. Superficie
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
  Standard Output Messages:
 Lo que veía la persona: estado «ErrorDeEntrada».
   aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
   aviso: «El código de tramo es obligatorio.»
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 7.4472 Seconds
[rc=1]

################ 2.2 sin la espera, corrida 2 de 5  [2026-12-10T09:12:37Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 0
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «Elegí la superficie: pavimentada o no pavimentada.»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [6 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    - locator resolved to <div class="alta" data-estado="Vacio">…</div>
    - unexpected value "Vacio"
    13 × locator resolved to <div class="alta" data-estado="ErrorDeEntrada">…</div>
       - unexpected value "ErrorDeEntrada"
Aria snapshot:
- alert:
  - paragraph: "No se guardó el tramo: revisá los datos marcados y volvé a guardar."
- text: Código
- textbox "Código"
- paragraph: Por ejemplo, RN99990040.
- text: Superficie
- combobox "Superficie" [invalid]:
  - option "Elegí una" [selected]
  - option "Pavimentada"
  - option "No pavimentada"
- text: "Elegí la superficie: pavimentada o no pavimentada. Progresiva de origen (km)"
- spinbutton "Progresiva de origen (km)": "20"
- text: Progresiva de destino (km)
- spinbutton "Progresiva de destino (km)": "31.5"
- button "Guardar"
- link "Cancelar":
  - /url: tramos
  Standard Output Messages:
 Lo que veía la persona: estado «ErrorDeEntrada».
   aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
   aviso: «Elegí la superficie: pavimentada o no pavimentada.»
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 7.2202 Seconds
[rc=1]

################ 2.3 sin la espera, corrida 3 de 5  [2026-12-10T09:12:45Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 0
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «El código de tramo es obligatorio.»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [6 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    14 × locator resolved to <div class="alta" data-estado="ErrorDeEntrada">…</div>
       - unexpected value "ErrorDeEntrada"
Aria snapshot:
- alert:
  - paragraph: "No se guardó el tramo: revisá los datos marcados y volvé a guardar."
- text: Código
- textbox "Código" [invalid]
- paragraph: Por ejemplo, RN99990040.
- text: El código de tramo es obligatorio. Superficie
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
  Standard Output Messages:
 Lo que veía la persona: estado «ErrorDeEntrada».
   aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
   aviso: «El código de tramo es obligatorio.»
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 7.0721 Seconds
[rc=1]

################ 2.4 sin la espera, corrida 4 de 5  [2026-12-10T09:12:54Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 0
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Lo que veía la persona: estado «ErrorDeEntrada».
  aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
  aviso: «El código de tramo es obligatorio.»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [6 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have attribute 'data-estado' 'Exito'
But was: 'ErrorDeEntrada' 
Call log:
  - Expect "ToHaveAttributeAsync" with timeout 5000ms
  - waiting for Locator(".alta")
    - locator resolved to <div class="alta" data-estado="Vacio">…</div>
    - unexpected value "Vacio"
    13 × locator resolved to <div class="alta" data-estado="ErrorDeEntrada">…</div>
       - unexpected value "ErrorDeEntrada"
Aria snapshot:
- alert:
  - paragraph: "No se guardó el tramo: revisá los datos marcados y volvé a guardar."
- text: Código
- textbox "Código" [invalid]
- paragraph: Por ejemplo, RN99990040.
- text: El código de tramo es obligatorio. Superficie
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
  Standard Output Messages:
 Lo que veía la persona: estado «ErrorDeEntrada».
   aviso: «No se guardó el tramo: revisá los datos marcados y volvé a guardar.»
   aviso: «El código de tramo es obligatorio.»
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 7.5424 Seconds
[rc=1]

################ 2.5 sin la espera, corrida 5 de 5  [2026-12-10T09:13:02Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 0
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000, RN99990040 Pavimentada 20.000-31.500
NUnit Adapter 5.0.0.0: Test execution complete
  Passed ElTramoGuardadoSigueEnLaConsulta [1 s]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 2.2619 Seconds
[rc=0]

################ 2.6 de vuelta: E2EBase.cs original  [2026-12-10T09:13:06Z]
    0 Error(s)

Time Elapsed 00:00:01.83

################ 3. El tramo que no llega a la base: el caso de uso sin ConfirmarAsync, en la copia de EJ-N4.10  [2026-12-10T09:13:09Z]
$ (base) delete from "Tramos" where "Codigo" = 'RN99990040'
DELETE 1
la API responde: 000
--- /repo/Ejemplos/01-Clean/EJ-N4.10-Flujo-Alta-Tramo/src/EJ-N4.10.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
+++ src/EJ-N4.10.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs
@@ -36,7 +36,6 @@
         await _repository.AddAsync(tramo, ct);
 
         // Todas las reglas pasaron: el caso de uso confirma el alta, una sola vez.
-        await _unidadDeTrabajo.ConfirmarAsync(ct);
         return tramo.Id;
     }
 }
    0 Error(s)

Time Elapsed 00:00:03.69
la API responde: 200
$ docker compose exec sistema bash sistema.sh probar
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.11-E2E-Alta-Tramo/tests/EJ-N5.11.Tramos.E2E/bin/Debug/net10.0/Tramos.E2E.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000
Lo que veía la persona: estado «Exito».
  aviso: «Tramo RN99990040 guardado.»
NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElTramoGuardadoSigueEnLaConsulta [5 s]
  Error Message:
     Assert.That(tramos, Has.One.EqualTo(new TramoPublicado("RN99990040", "Pavimentada", 20m, 31.5m)))
  Expected: exactly one item equal to <TramoPublicado { Codigo = RN99990040, Superficie = Pavimentada, ProgresivaOrigenKm = 20, ProgresivaDestinoKm = 31.5 }>
  But was:  0 matching items < <TramoPublicado { Codigo = RN99990020, Superficie = Pavimentada, ProgresivaOrigenKm = 0.000, ProgresivaDestinoKm = 12.500 }>, <TramoPublicado { Codigo = RN99990030, Superficie = NoPavimentada, ProgresivaOrigenKm = 12.500, ProgresivaDestinoKm = 20.000 }> >
  Standard Output Messages:
 GET api/tramos?ruta=RN9999 -> RN99990020 Pavimentada 0.000-12.500, RN99990030 NoPavimentada 12.500-20.000
 Lo que veía la persona: estado «Exito».
   aviso: «Tramo RN99990040 guardado.»
Total tests: 1
     Failed: 1
Test Run Failed.
 Total time: 7.2100 Seconds
[rc=1]
$ (base) select count(*) from "Tramos" where "Codigo" = 'RN99990040'
0

################ 4. docker compose down -v  [2026-12-10T09:13:24Z]
 Container guias-ej-n5-11-base-1 Removed 
 Network guias-ej-n5-11_default Removing 
 Network guias-ej-n5-11_default Removed 
[rc=0]

################ fin  [2026-12-10T09:13:45Z]
```
