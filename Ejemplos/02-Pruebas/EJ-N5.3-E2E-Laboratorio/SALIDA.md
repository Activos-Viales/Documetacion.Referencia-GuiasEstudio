# EJ-N5.3 · Salida

La suite E2E del laboratorio público, tal como está en `59399ba`, con su propio script, y una falla provocada en una copia descartable.

## Qué se corrió

- **Fecha:** 2026-12-09, hora de Argentina. El verde, de 20:28:18 a 20:31:24; la falla provocada, de 20:31:32 a 20:39:55 (el contenedor esperó su lugar en la computadora hasta las 20:35).
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), `59399ba6678c56c3219988a5f9666fc4e0047160` (2026-10-27). La copia salió con `git archive 59399ba`; el clon no se tocó. El último cambio de `tests/MovilidadUrbana.E2ETests/` es `946d023` (2026-09-18): esta corrida es de la revisión exacta, y las salidas que el laboratorio registró en `evidencia/` (2026-09-12, «Passed: 22») son anteriores a ese cambio.
- **Imagen:** `mcr.microsoft.com/playwright:v1.62.1-noble`, digest `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`, la que fija el script (`VERSION_PLAYWRIGHT=1.62.1`).
- **SDK:** lo baja el script la primera vez, del canal 10.0 (`dotnet-install.sh --channel 10.0`): en esta corrida, **10.0.405** (lo dice la salida). No es una versión fija: otro día, el mismo script puede bajar otra.
- **Navegador:** Chromium de la revisión 1234, en `.navegadores/chromium-1234` de la copia, el que pide `Microsoft.Playwright` 1.62.0.
- **Paquetes** (del `.csproj` de las pruebas): Microsoft.Playwright.NUnit 1.62.0, NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0, Microsoft.NET.Test.Sdk 17.14.0 y coverlet.collector 6.0.4.
- **El script** lanza un `docker run` con la copia montada en `/trabajo`. En la computadora donde corrió, ese `docker run` llevó además `--cpus 2` y `--memory 4g`, que suma el control de recursos de esa computadora; el script no se tocó.
- **Las líneas `$`** muestran cada orden; `[rc=…]` es su código de salida; las líneas con fecha y hora marcan el principio y el fin de cada paso.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 59399ba | tar -x -C lab
cd lab

# 1. la suite, en verde
scripts/pruebas.sh chromium

# 2. la falla provocada: el alta de la localidad no se guarda, y el aviso dice lo mismo
F=src/MovilidadUrbana.Web/Infrastructure/Persistence/LocalidadRepository.cs
cp $F /tmp/LocalidadRepository.cs.orig
sed -i '46{/await context.SaveChangesAsync(cancellationToken);/d}' $F
diff -u /tmp/LocalidadRepository.cs.orig $F
scripts/pruebas.sh chromium

# 3. la vuelta al original
cp /tmp/LocalidadRepository.cs.orig $F
```

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | la suite, en la copia de `59399ba` | 0 | el script baja el SDK 10.0.405; compila con 0 avisos y 0 errores; **22 de 22 en verde**, en 20 s |
| 2 | la falla provocada: sin el `SaveChangesAsync` del alta | **1** | **2 de 22 en rojo**: `DaDeAltaUnaLocalidadYLaPersisteTrasRecargar` (línea 59) y `CadaPruebaTrabajaSobreSuPropioConjuntoDeDatos` (línea 166), las dos en `ToHaveCountAsync(3)`: «Locator expected to have count '3' But was: '2'». Las otras 20, en verde |

El paso 3 deja la copia como estaba; no se volvió a correr: el verde del paso 1 es el del código original.

## Lo que sirve a quien escribe

- **El caso se vio fallar cuando la promesa no se cumplió.** Sin el guardado, el servicio igual devuelve «Se agregó la localidad Goya.», y esa aserción (línea 58) pasa: el aviso no prueba que el dato exista. Lo que pone el caso en rojo es la línea siguiente, la cuenta de filas, que espera tres y encuentra dos.
- **La línea que cae no es la recarga.** Las dos pruebas fallan antes de `ReloadAsync`, porque la página vuelve a leer la lista de la base después del alta (`LoadAsync`, en `src/MovilidadUrbana.Web/Components/Pages/Localidades.razor.cs`, línea 135): la recarga del caso queda para un dato que la pantalla mostrara sin haberlo guardado, y esta falla no la alcanza.
- **La falla se aplica a la aplicación, no a la prueba.** `TestAppServer` vuelve a publicar la aplicación antes de la primera prueba (`dotnet publish` es incremental), así que el cambio en `src/` llega a la corrida sin otra orden.
- **El SDK lo elige el script.** Sin `global.json`, la versión depende del día: aquí, 10.0.405, más nueva que la 10.0.403 que fijan las guías.

## Salida completa

### 1. La suite, en verde

```text
2026-12-09T20:28:18-03:00
$ scripts/pruebas.sh chromium
== Instalando el SDK de .NET en .dotnet/ (solo la primera vez) ==
dotnet-install: Attempting to download using aka.ms link https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.405/dotnet-sdk-10.0.405-linux-x64.tar.gz
dotnet-install: Remote file https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.405/dotnet-sdk-10.0.405-linux-x64.tar.gz size is 243163691 bytes.
dotnet-install: Extracting archive from https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.405/dotnet-sdk-10.0.405-linux-x64.tar.gz
dotnet-install: Downloaded file size is 243163691 bytes.
dotnet-install: The remote and local file sizes are equal.
dotnet-install: Installed version is 10.0.405
dotnet-install: Binaries of dotnet can be found in /trabajo/.dotnet
dotnet-install: Note that the script does not resolve dependencies during installation.
dotnet-install: To check the list of dependencies, go to https://learn.microsoft.com/dotnet/core/install, select your operating system and check the "Dependencies" section.
dotnet-install: Installation finished successfully.
  Determining projects to restore...
  Restored /trabajo/tests/MovilidadUrbana.E2ETests/MovilidadUrbana.E2ETests.csproj (in 31.38 sec).
  MovilidadUrbana.E2ETests -> /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:34.69
Test run for /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 20 s - MovilidadUrbana.E2ETests.dll (net10.0)
VSTEST_ARTIFACTS_DIRECTORY environment variable was not found, falling back to a user-private temporary directory. This is most likely caused by an outdated Microsoft.NET.Test.Sdk package reference in the test project.
[rc=0]
2026-12-09T20:31:24-03:00
```

### 2. La falla provocada: el alta de la localidad no se guarda

```text
$ diff -u /tmp/LocalidadRepository.cs.orig src/MovilidadUrbana.Web/Infrastructure/Persistence/LocalidadRepository.cs
--- /tmp/LocalidadRepository.cs.orig
+++ src/MovilidadUrbana.Web/Infrastructure/Persistence/LocalidadRepository.cs
@@ -43,7 +43,6 @@
         await using var context = await factory.CreateDbContextAsync(cancellationToken);
         localidad.SessionId = session.Id;
         context.Localidades.Add(localidad);
-        await context.SaveChangesAsync(cancellationToken);
         return localidad.Id;
     }
 
2026-12-09T20:31:32-03:00
$ scripts/pruebas.sh chromium
  Determining projects to restore...
  All projects are up-to-date for restore.
  MovilidadUrbana.E2ETests -> /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.14
Test run for /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed CadaPruebaTrabajaSobreSuPropioConjuntoDeDatos [7 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have count '3'
But was: '2' 
Call log:
  - Expect "ToHaveCountAsync" with timeout 5000ms
  - waiting for GetByTestId("fila")
    14 × locator resolved to 2 elements
       - unexpected value "2"
  Stack Trace:
     at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, FrameExpectOptions expectOptions, Object expected, String message, String title) in /_/src/Playwright/Core/AssertionsBase.cs:line 97
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue[] expectedText, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 69
   at MovilidadUrbana.E2ETests.LocalidadesTests.CadaPruebaTrabajaSobreSuPropioConjuntoDeDatos() in /trabajo/tests/MovilidadUrbana.E2ETests/LocalidadesTests.cs:line 166
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

  Failed DaDeAltaUnaLocalidadYLaPersisteTrasRecargar [5 s]
  Error Message:
   Microsoft.Playwright.PlaywrightException : Locator expected to have count '3'
But was: '2' 
Call log:
  - Expect "ToHaveCountAsync" with timeout 5000ms
  - waiting for GetByTestId("fila")
    13 × locator resolved to 2 elements
       - unexpected value "2"
  Stack Trace:
     at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, FrameExpectOptions expectOptions, Object expected, String message, String title) in /_/src/Playwright/Core/AssertionsBase.cs:line 97
   at Microsoft.Playwright.Core.AssertionsBase.ExpectImplAsync(String expression, ExpectedTextValue[] expectedText, Object expected, String message, String title, FrameExpectOptions options) in /_/src/Playwright/Core/AssertionsBase.cs:line 69
   at MovilidadUrbana.E2ETests.LocalidadesTests.DaDeAltaUnaLocalidadYLaPersisteTrasRecargar() in /trabajo/tests/MovilidadUrbana.E2ETests/LocalidadesTests.cs:line 59
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)


Failed!  - Failed:     2, Passed:    20, Skipped:     0, Total:    22, Duration: 27 s - MovilidadUrbana.E2ETests.dll (net10.0)
VSTEST_ARTIFACTS_DIRECTORY environment variable was not found, falling back to a user-private temporary directory. This is most likely caused by an outdated Microsoft.NET.Test.Sdk package reference in the test project.
[rc=1]
2026-12-09T20:39:55-03:00
```

## Corrida del 2026-12-10: un caso solo, con la orden de `E2G` §7.10

Lo de arriba es la corrida del 2026-12-09 y queda como pasó. Ésta prueba el paso 2 del diagnóstico de `E2G` §7.10, «Correr solo ese caso», con su orden tal cual: `dotnet test --filter "FullyQualifiedName~RechazaElAltaConCamposInvalidos"`. En `59399ba` hay dos métodos con ese nombre: `tests/MovilidadUrbana.E2ETests/LocalidadesTests.cs`, línea 34, y `tests/MovilidadUrbana.ApiWeb.Tests/LocalidadesTests.cs`, línea 61 (`git grep -n RechazaElAltaConCamposInvalidos 59399ba`). Por eso la orden se corre desde la carpeta del proyecto E2E: así el filtro sólo ve ese proyecto.

- **Fecha:** 2026-12-10, de 05:52:43 a 05:54:46, hora de Argentina (08:52:43 a 08:54:46 UTC).
- **Origen:** la misma copia de `59399ba` (`git archive`), descartada al terminar.
- **Imagen:** `mcr.microsoft.com/playwright:v1.62.1-noble`, con el Chromium de la imagen (`/ms-playwright/chromium-1234`). **SDK:** 10.0.403, instalado en la copia con `dotnet-install.sh --version 10.0.403`, la versión que fijan las guías (el script del laboratorio baja la última del canal 10.0).
- **Sin el script ni `pruebas.runsettings`:** la orden de `E2G` no los nombra. El navegador queda en Chromium, el valor por defecto.

```bash
cd tests/MovilidadUrbana.E2ETests
dotnet test --filter "FullyQualifiedName~RechazaElAltaConCamposInvalidos"
```

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | la orden de `E2G` §7.10, desde la carpeta del proyecto E2E | 0 | el filtro elige 1 caso («discovered 1 of 1»): **1 de 1 en verde**, en 11 s; la corrida entera, 29,6 s, con la publicación de la aplicación que hace `TestAppServer` |

```text
################ 0. Entorno  [2026-12-10T08:52:43Z]
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)
PLAYWRIGHT_BROWSERS_PATH=/ms-playwright
chromium-1234
chromium_headless_shell-1234
dotnet-install rc=0
$ dotnet --version
10.0.403

################ 1. Correr sólo ese caso, desde la carpeta del proyecto E2E  [2026-12-10T08:53:40Z]
$ pwd
<copia de 59399ba>/tests/MovilidadUrbana.E2ETests
$ dotnet test --filter "FullyQualifiedName~RechazaElAltaConCamposInvalidos" --logger "console;verbosity=normal"
  MovilidadUrbana.E2ETests -> /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll
Test run for /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /trabajo/tests/MovilidadUrbana.E2ETests/bin/Debug/net10.0/MovilidadUrbana.E2ETests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Asegurando el navegador «chromium»…
Publicando la aplicación bajo prueba en «/trabajo/publicacion»…
      No XML encryptor configured. Key {b39156ae-b565-4fd8-b19e-ccb7447bfaa4} may be persisted to storage in unencrypted form.
NUnit Adapter 5.0.0.0: Test execution complete
  Passed RechazaElAltaConCamposInvalidos [11 s]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 29.5936 Seconds
rc=0

################ fin  [2026-12-10T08:54:46Z]
```
