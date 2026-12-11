# EJ-N5.8 · Salida de la variante con Testcontainers (T-N5.4.3)

La variante opcional para aislar la base, `tests/…/ConTestcontainers/BaseDeUnSoloUsoTests.cs`: la prueba levanta su propia base con `Testcontainers.PostgreSql`, con la imagen de PostGIS del proyecto y los mismos guiones de inicio de `db/`, y la tira al terminar. La salida de la base del Compose está en `SALIDA.md`.

## Qué se corrió

- **Fecha:** 2026-12-09, de 15:03:43 a 15:05:19, hora de Argentina.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) para las pruebas; `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`) para la base que levanta la prueba; y `testcontainers/ryuk:0.14.0` (digest `sha256:7c1a8a9a47c780ed0f983770a662f80deb115d95cce3e2daa3d12115b8cd28f0`), el contenedor auxiliar de Testcontainers, la versión que pide `Testcontainers` 4.17.0.
- **Paquetes:** los del `Directory.Packages.props` de la raíz; `Testcontainers.PostgreSql` 4.17.0.
- **Cómo:** las pruebas corrieron en el contenedor del SDK con el socket de Docker del equipo montado (`/var/run/docker.sock`), el grupo `docker` y el repositorio en sólo lectura; desde ahí, Testcontainers le pide a Docker la base y Ryuk. El contenedor sale con `--rm`, y el socket se desmonta con él. Desde la raíz del repositorio, la orden es:

```bash
docker run --rm --user "$(id -u):$(id -g)" --group-add "$(getent group docker | cut -d: -f3)" -e HOME=/tmp \
  -v /var/run/docker.sock:/var/run/docker.sock -v "$PWD":/repo:ro \
  -w /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --artifacts-path /tmp/artefactos \
  --filter "Category=Testcontainers" --logger "console;verbosity=detailed"
```

  En la computadora donde corrió, la orden llevó además un nombre de contenedor, límites de CPU y memoria y una caché de NuGet fuera del repositorio. Con Docker en el mismo equipo, sin contenedor, alcanza con `dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers"` desde esta carpeta.
- **`[fin]`** cierra cada lista de contenedores: si no hay líneas antes, no había ninguno.
- **Las claves** de la base las inventa la prueba en cada corrida (`Guid.NewGuid()`); no aparecen en la salida.

## Resultado

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | contenedores de Testcontainers antes de empezar | 0 | ninguno |
| 2 | la variante, con `--filter "Category=Testcontainers"` | 0 | **1 de 1 en verde**, en 50 s: el filtro elige la prueba aunque lleve `[Explicit]` («Explicit run»); la base de PostGIS levantada desde la prueba corre los guiones de `db/`, y `tramos_app` entra y está en `tramos_aplicacion` |
| 3 | contenedores de Testcontainers al terminar | 0 | sólo Ryuk (`testcontainers-ryuk-…`, «Up About a minute»); la base ya no estaba |
| 4 | diez segundos después | 0 | ninguno: Ryuk se fue solo |

## Lo que sirve a quien escribe

- **Testcontainers.PostgreSql funciona con la imagen de PostGIS** del proyecto, `postgis/postgis:18-3.7`, y con los guiones de inicio copiados al contenedor (`WithResourceMapping`). Lo que en la sección estaba SIN VERIFICAR queda corrido.
- **Lo que pide:** que la prueba pueda manejar Docker. Aquí, el socket montado en el contenedor de las pruebas, sólo para esta corrida; en el equipo de quien estudia, Docker instalado y su usuario en el grupo `docker`. Y una imagen más que la del proyecto: Ryuk.
- **Lo que deja:** nada. La prueba tira su base al terminar la clase (`DisposeAsync`); Ryuk quedó unos segundos más y se fue solo. La mirada final con `docker ps -a --filter label=org.testcontainers` da vacía.

## Salida completa

```text
2026-12-09T15:03:43-03:00
$ docker ps -a --filter label=org.testcontainers (antes)
[fin]
$ dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers" (en el contenedor del SDK, con el socket de Docker)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 1.13 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 4.77 sec).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Explicit run
Cuenta: tramos_app; en tramos_aplicacion: True

  Passed La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [165 ms]
  Standard Output Messages:
 Cuenta: tramos_app; en tramos_aplicacion: True


NUnit Adapter 5.0.0.0: Test execution complete

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 50.1655 Seconds
[rc=0]
2026-12-09T15:05:09-03:00
$ docker ps -a --filter label=org.testcontainers (al terminar)
testcontainers-ryuk-dcf801b8-7c64-4524-929c-9c0f1414dce5 testcontainers/ryuk:0.14.0 Up About a minute
[fin]
2026-12-09T15:05:19-03:00
$ docker ps -a --filter label=org.testcontainers (segunda mirada)
[fin]
```

## Falla provocada: la misma orden, sin acceso a Docker (2026-12-10)

La misma orden de arriba, con el mismo filtro y el motivo nuevo de `[Explicit]` en el código, pero **sin el socket de Docker** ni el grupo `docker`: el contenedor de las pruebas no puede hablar con Docker, como el servicio `pruebas` del Compose. Corrió el 2026-12-10, de 05:59:47 a 06:02:57, hora de Argentina, con la misma imagen del SDK; la caché de NuGet, fuera del repositorio (`NUGET_PACKAGES`). Desde la raíz del repositorio:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro \
  -w /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App mcr.microsoft.com/dotnet/sdk:10.0.403 \
  dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --artifacts-path /tmp/artefactos \
  --filter "Category=Testcontainers" --logger "console;verbosity=detailed"
```

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | contenedores de Testcontainers antes | 0 | ninguno |
| 2 | la variante, sin acceso a Docker | **1** | **1 de 1 en rojo**, en 1,1 s: el filtro la elige («Explicit run») y su `OneTimeSetUp` falla con `DockerUnavailableException`; ninguna consulta llega a una base |
| 3 | contenedores de Testcontainers al terminar y diez segundos después | 0 | ninguno: no se levantó nada |

El tramo de la salida (las trazas de pila, recortadas con `[…]`):

```text
2026-12-10T05:59:47-03:00
$ docker ps -a --filter label=org.testcontainers (antes)
[fin]
$ dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers" (en el contenedor del SDK, sin el socket de Docker)
[…]
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Explicit run
[…]
TearDown : System.NullReferenceException : Object reference not set to an instance of an object.
[…]
  Failed La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [131 ms]
  Error Message:
   OneTimeSetUp: DotNet.Testcontainers.Builders.DockerUnavailableException : Docker is either not running or misconfigured. Please ensure that Docker is running and that the endpoint is properly configured.
You can customize your configuration using either the environment variables or the ~/.testcontainers.properties file.
For more information, visit: https://dotnet.testcontainers.org/custom_configuration/.
  Details: 
    Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
    Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> System.AggregateException : One or more errors occurred. (Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.) (Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.)
  ----> DotNet.Testcontainers.Builders.DockerUnavailableException : Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> DotNet.Testcontainers.Builders.DockerUnavailableException : Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> System.Net.Http.HttpRequestException : Connection failed.
  ----> System.Net.Sockets.SocketException : Cannot assign requested address
[…]
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 1.1011 Seconds
[rc=1]
$ docker ps -a --filter label=org.testcontainers (al terminar)
[fin]
$ docker ps -a --filter label=org.testcontainers (diez segundos después)
[fin]
```

Se lee así. Sin acceso a Docker, la variante no se saltea: falla en rojo, con un mensaje que dice qué falta («Docker is either not running or misconfigured») y dónde lo buscó (`unix:///var/run/docker.sock`). Por eso no va en el paso de pruebas de la CI, que la deja afuera con `Category!=Testcontainers` (EJ-N5.12). La línea `TearDown : System.NullReferenceException` es del `OneTimeTearDown`, que llama a `DisposeAsync` sobre una base que nunca se creó; el rojo lo pone el `OneTimeSetUp`.

**Nota:** esa `NullReferenceException` ya no sale. El `OneTimeTearDown` ahora tira la base sólo si llegó a crearse (`if (_base is not null)`), y con ese código la misma orden, sin acceso a Docker, deja sólo el rojo del `OneTimeSetUp`; la corrida está en la sección siguiente.

## La variante otra vez, con el código de hoy (2026-12-10)

El `OneTimeTearDown` ahora tira la base sólo si llegó a crearse:

```csharp
[OneTimeTearDown]
public async Task TirarLaBase()
{
    // Sin acceso a Docker, el armado falla antes de crear la base: no hay nada que tirar.
    if (_base is not null)
    {
        await _base.DisposeAsync();
    }
}
```

Con ese código se corrieron las dos órdenes de arriba, sin cambiar nada más: la misma imagen del SDK, la caché de NuGet fuera del repositorio (`NUGET_PACKAGES`) y, en la computadora donde corrió, un nombre de contenedor y límites de CPU y memoria. Fue el 2026-12-10, hora de Argentina: sin acceso a Docker, de 22:23:08 a 22:23:37; con el socket de Docker, de 22:25:55 a 22:26:38. Las imágenes de la base y de Ryuk son las de «Qué se corrió», `postgis/postgis:18-3.7` y `testcontainers/ryuk:0.14.0`, con los mismos digest.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | sin acceso a Docker (la orden de «Falla provocada») | **1** | **1 de 1 en rojo**, en 1,5 s: `OneTimeSetUp` con `DockerUnavailableException`, que sale del armado (`AbstractBuilder.Validate()`, al llamar a `Build()`), antes de que la base exista. **Ninguna línea de `TearDown`**: la `NullReferenceException` ya no sale |
| 2 | contenedores de Testcontainers antes, al terminar y diez segundos después | 0 | ninguno: no se levantó nada |
| 3 | con el socket de Docker (la orden de «Qué se corrió») | 0 | **1 de 1 en verde**, en 17,7 s: «Explicit run»; `tramos_app` entra y está en `tramos_aplicacion` |
| 4 | contenedores de Testcontainers al terminar | 0 | sólo Ryuk («Up 14 seconds»); la base ya no estaba |
| 5 | diez segundos después | 0 | Ryuk todavía («Up 24 seconds») |
| 6 | cuatro segundos más tarde | 0 | ninguno: Ryuk se fue solo |

La restauración muestra ahora avisos `NU1902` por dos paquetes de Identity 10.0.12 que trae EJ-N3.15: son avisos y no frenan la compilación ni las pruebas.

Sin acceso a Docker (las trazas de pila, recortadas con `[…]`):

```text
2026-12-10T22:23:08-03:00
$ docker ps -a --filter label=org.testcontainers (antes)
[fin]
$ dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers" (en el contenedor del SDK, sin el socket de Docker)
[…]
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Explicit run
Setup failed for test fixture Tramos.PostGIS.Tests.ConTestcontainers.BaseDeUnSoloUsoTests
DotNet.Testcontainers.Builders.DockerUnavailableException : Docker is either not running or misconfigured. Please ensure that Docker is running and that the endpoint is properly configured.
[…]
   at DotNet.Testcontainers.Builders.AbstractBuilder`4.Validate() in /_/src/Testcontainers/Builders/AbstractBuilder`4.cs:line 153
[…]
  Failed La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [196 ms]
  Error Message:
   OneTimeSetUp: DotNet.Testcontainers.Builders.DockerUnavailableException : Docker is either not running or misconfigured. Please ensure that Docker is running and that the endpoint is properly configured.
You can customize your configuration using either the environment variables or the ~/.testcontainers.properties file.
For more information, visit: https://dotnet.testcontainers.org/custom_configuration/.
  Details: 
    Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
    Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> System.AggregateException : One or more errors occurred. (Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.) (Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.)
  ----> DotNet.Testcontainers.Builders.DockerUnavailableException : Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> DotNet.Testcontainers.Builders.DockerUnavailableException : Failed to connect to Docker endpoint at 'unix:///var/run/docker.sock'.
  ----> System.Net.Http.HttpRequestException : Connection failed.
  ----> System.Net.Sockets.SocketException : Cannot assign requested address
[…]
Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 1.5128 Seconds
[rc=1]
2026-12-10T22:23:27-03:00
$ docker ps -a --filter label=org.testcontainers (al terminar)
[fin]
2026-12-10T22:23:37-03:00
$ docker ps -a --filter label=org.testcontainers (diez segundos después)
[fin]
```

Con el socket de Docker, la salida completa:

```text
2026-12-10T22:25:55-03:00
$ docker ps -a --filter label=org.testcontainers (antes)
[fin]
$ dotnet test EJ-N5.8-PostGIS-Cuenta-App.slnx --filter "Category=Testcontainers" (en el contenedor del SDK, con el socket de Docker)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.54 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 1.52 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 27 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 27 ms).
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Explicit run
Cuenta: tramos_app; en tramos_aplicacion: True

  Passed La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [147 ms]
  Standard Output Messages:
 Cuenta: tramos_app; en tramos_aplicacion: True


NUnit Adapter 5.0.0.0: Test execution complete

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 17.6985 Seconds
[rc=0]
2026-12-10T22:26:24-03:00
$ docker ps -a --filter label=org.testcontainers (al terminar)
testcontainers-ryuk-c6382790-f8e1-425c-9552-910cbd1b2185 testcontainers/ryuk:0.14.0 Up 14 seconds
[fin]
2026-12-10T22:26:34-03:00
$ docker ps -a --filter label=org.testcontainers (diez segundos después)
testcontainers-ryuk-c6382790-f8e1-425c-9552-910cbd1b2185 testcontainers/ryuk:0.14.0 Up 24 seconds
[fin]
2026-12-10T22:26:38-03:00
$ docker ps -a --filter label=org.testcontainers (tercera mirada)
[fin]
```

Se lee así. Sin Docker, el rojo es uno solo y dice qué falta; el `OneTimeTearDown` ya no agrega un error propio. Con Docker, la variante pasa como el 2026-12-09, y al terminar no queda nada: la base la tira la prueba, y Ryuk se va solo unos segundos después; esta vez tardó más de diez.
