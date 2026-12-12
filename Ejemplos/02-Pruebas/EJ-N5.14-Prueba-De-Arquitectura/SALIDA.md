# EJ-N5.14 · Salida

Las pruebas de arquitectura del laboratorio público, tal como están en `1f02f40`, y tres fallas provocadas en una copia descartable.

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:47:02 a 11:47:50 (hora de Argentina; 14:47:02 a 14:47:50 UTC, como la muestra el contenedor). El paso 5 corrió aparte el mismo día, de 20:33:59 a 20:34:32 (23:33:59 a 23:34:32 UTC), en otro contenedor del mismo SDK y sobre otra copia sacada con el mismo `git archive 1f02f40`.
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), `main` en `1f02f402054f8b256489e875e10879852dcfc16d` (2026-11-22). La copia salió con `git archive 1f02f40`; el clon no se tocó. El último cambio de `tests/MovilidadUrbana.UnitTests/Arquitectura/` es `83f4bf1` (2026-11-11).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` (`dotnet --version`: `10.0.403`). El laboratorio no trae `global.json`.
- **Paquetes** (del `.csproj` de las pruebas): NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0, Microsoft.NET.Test.Sdk 17.14.0 y bunit 2.15.2.
- **Contenedor:** el SDK con la copia montada, sin base, sin navegador y sin modelo.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 1f02f40 | tar -x -C lab
cd lab
docker run --rm -it -v "$PWD":/w/lab -w /w/lab --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Dentro del contenedor, los cinco pasos:

```bash
P=tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj
F="FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura"

# 1. las pruebas de arquitectura
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"

# 2. falla provocada 1: un archivo de Application nombra Infrastructure
A=src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
cp $A /tmp/LocalidadService.cs.orig
sed -i '1i using MovilidadUrbana.Web.Infrastructure.Persistence;' $A
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/LocalidadService.cs.orig $A

# 3. falla provocada 2: el dominio nombra el SDK de IA (la mutación que la prueba registra en su comentario)
D=src/MovilidadUrbana.Web/Domain/Catalogos.cs
cp $D /tmp/Catalogos.cs.orig
sed -i '1i using Microsoft.Extensions.AI;' $D
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/Catalogos.cs.orig $D

# 4. la vuelta al original
dotnet build $P
dotnet test $P --no-build --filter "$F"

# 5. falla provocada 3: una cadena de texto de Application nombra Infrastructure (sin using y sin usar ningún tipo)
A=src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
cp $A /tmp/LocalidadService.cs.orig
sed -i '/^public sealed class LocalidadService/{n;a\    private const string Aviso = "MovilidadUrbana.Web.Infrastructure";
}' $A
dotnet build $P
dotnet test $P --no-build --filter "$F" --logger "console;verbosity=normal"
cp /tmp/LocalidadService.cs.orig $A
```

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | las pruebas de arquitectura (`…UnitTests.Arquitectura`) | 0 | compila con 0 avisos y 0 errores; 7 de 7 en verde |
| 2 | `using MovilidadUrbana.Web.Infrastructure.Persistence;` en `Application/Localidades/LocalidadService.cs` | build 0, test **1** | **compila con 0 avisos**; `Application_SinInfrastructure` en rojo: `But was: < "Application/Localidades/LocalidadService.cs" >`; las otras 6, en verde |
| 3 | `using Microsoft.Extensions.AI;` en `Domain/Catalogos.cs` | build 0, test **1** | **compila con 0 avisos**; `Domain_SinDependenciasDeIa` y `SdkDeIa_SoloEnInfrastructureAIyRaiz` en rojo, las dos con `But was: < "Domain/Catalogos.cs" >`; las otras 5, en verde |
| 4 | el original de vuelta | 0 | 7 de 7 en verde; los dos archivos, iguales al original (`diff`, rc=0) |
| 5 | `private const string Aviso = "MovilidadUrbana.Web.Infrastructure";` en `Application/Localidades/LocalidadService.cs` | build 0, test **1** | **compila con 0 avisos**; `Application_SinInfrastructure` en rojo: `But was: < "Application/Localidades/LocalidadService.cs" >`, aunque la línea no es un `using` ni usa ningún tipo; las otras 6, en verde; el archivo, igual al original al terminar (`diff`, rc=0) |

## Lo que sirve a quien escribe

- **El compilador no lo ve** (pasos 2 y 3): con las capas como carpetas de un solo proyecto, un `using` de otra capa compila sin avisos. Sólo la prueba lo frena, y dice el archivo.
- **La prueba lee texto:** en los pasos 2 y 3 el `using` no usa ningún tipo, y aun así la prueba lo encuentra, porque busca el nombre del espacio en las líneas del código fuente que no son comentarios. Por la misma razón, un nombre prohibido escrito en una cadena de texto también la pone en rojo (paso 5): es un falso positivo, porque nada de Application usa Infrastructure.
- **Una falla, dos pruebas** (paso 3): el SDK de IA en el dominio rompe la regla del dominio y la regla de dónde puede aparecer el SDK; las dos lo dicen.
- **La regla como forma verificable:** «dirección de dependencias entre capas» se vuelve una prueba con un resultado sí o no, que corre con las demás en cada integración. Sin valor que fijar: pasa o no pasa.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Los `###` separan los pasos y llevan la hora UTC; cada orden empieza con `$` y termina con su código de salida (`rc=…`). De cada `dotnet build` se muestran las 4 últimas líneas (`| tail -n 4`).

```text
### dotnet --version  [2026-12-09T14:47:02Z]
$ dotnet --version
10.0.403
rc=0

### paso 1: las pruebas de arquitectura  [2026-12-09T14:47:02Z]
$ dotnet build tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:23.92
rc=0
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --no-build --filter FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura --logger console;verbosity=normal
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Application_SinInfrastructure [6 ms]
  Passed Domain_SinDependenciasDeIa [5 ms]
  Passed Funciones_SinRepositorios [< 1 ms]
  Passed Funciones_SoloLectura [2 ms]
  Passed Pipeline_NoLeeVotos [46 ms]
  Passed Repo_SinModeloNiEndpoint [34 ms]
  Passed SdkDeIa_SoloEnInfrastructureAIyRaiz [12 ms]

Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 0.9132 Seconds
rc=0

### paso 2: falla provocada 1, Application nombra Infrastructure  [2026-12-09T14:47:28Z]
--- /tmp/LocalidadService.cs.orig	2026-12-09 14:47:28.233330582 +0000
+++ src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs	2026-12-09 14:47:28.233330582 +0000
@@ -1,3 +1,4 @@
+using MovilidadUrbana.Web.Infrastructure.Persistence;
 using MovilidadUrbana.Web.Application.Abstractions;
 using MovilidadUrbana.Web.Domain.Entities;
 using MovilidadUrbana.Web.Domain.Rules;
$ dotnet build tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.36
rc=0
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --no-build --filter FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura --logger console;verbosity=normal
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Application_SinInfrastructure [24 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Application"), "MovilidadUrbana.Web.Infrastructure", "Microsoft.EntityFrameworkCore"), Is.Empty)
  Expected: <empty>
  But was:  < "Application/Localidades/LocalidadService.cs" >

  Stack Trace:
     at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Application_SinInfrastructure() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 44

1)    at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Application_SinInfrastructure() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 44


  Passed Domain_SinDependenciasDeIa [7 ms]
  Passed Funciones_SinRepositorios [< 1 ms]
  Passed Funciones_SoloLectura [2 ms]
  Passed Pipeline_NoLeeVotos [9 ms]
  Passed Repo_SinModeloNiEndpoint [20 ms]
  Passed SdkDeIa_SoloEnInfrastructureAIyRaiz [10 ms]

Test Run Failed.
Total tests: 7
     Passed: 6
     Failed: 1
 Total time: 0.6876 Seconds
rc=1

### paso 3: falla provocada 2, el dominio nombra el SDK de IA (la mutación que registra la prueba)  [2026-12-09T14:47:36Z]
--- /tmp/Catalogos.cs.orig	2026-12-09 14:47:36.305647266 +0000
+++ src/MovilidadUrbana.Web/Domain/Catalogos.cs	2026-12-09 14:47:36.309647423 +0000
@@ -1,3 +1,4 @@
+using Microsoft.Extensions.AI;
 namespace MovilidadUrbana.Web.Domain;
 
 /// <summary>Valores fijos que comparten las pantallas y las reglas.</summary>
$ dotnet build tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.95
rc=0
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --no-build --filter FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura --logger console;verbosity=normal
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Application_SinInfrastructure [8 ms]
  Failed Domain_SinDependenciasDeIa [18 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Domain"), Sdk), Is.Empty)
  Expected: <empty>
  But was:  < "Domain/Catalogos.cs" >

  Stack Trace:
     at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Domain_SinDependenciasDeIa() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 29

1)    at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Domain_SinDependenciasDeIa() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 29


  Passed Funciones_SinRepositorios [1 ms]
  Passed Funciones_SoloLectura [2 ms]
  Passed Pipeline_NoLeeVotos [9 ms]
  Passed Repo_SinModeloNiEndpoint [14 ms]
  Failed SdkDeIa_SoloEnInfrastructureAIyRaiz [12 ms]
  Error Message:
     Assert.That(QueNombran(todos.Except(permitidos), Sdk), Is.Empty)
  Expected: <empty>
  But was:  < "Domain/Catalogos.cs" >

  Stack Trace:
     at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.SdkDeIa_SoloEnInfrastructureAIyRaiz() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 39

1)    at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.SdkDeIa_SoloEnInfrastructureAIyRaiz() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 39



Test Run Failed.
Total tests: 7
     Passed: 5
     Failed: 2
 Total time: 0.7888 Seconds
rc=1

### paso 4: la vuelta al original  [2026-12-09T14:47:43Z]
$ dotnet build tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.14
rc=0
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --no-build --filter FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 47 ms - MovilidadUrbana.UnitTests.dll (net10.0)
rc=0
$ diff /tmp/LocalidadService.cs.orig src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
rc=0
$ diff /tmp/Catalogos.cs.orig src/MovilidadUrbana.Web/Domain/Catalogos.cs
rc=0

### paso 5: falla provocada 3, una cadena de texto de Application nombra Infrastructure  [2026-12-09T23:33:59Z]
--- /tmp/LocalidadService.cs.orig	2026-12-09 23:33:59.249188933 +0000
+++ src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs	2026-12-09 23:33:59.249188933 +0000
@@ -7,6 +7,7 @@
 /// <summary>Casos de uso del ABM: listar, dar de alta, modificar y dar de baja localidades.</summary>
 public sealed class LocalidadService(ILocalidadRepository repository)
 {
+    private const string Aviso = "MovilidadUrbana.Web.Infrastructure";
     public Task<IReadOnlyList<Localidad>> GetAllAsync(CancellationToken cancellationToken = default) =>
         repository.GetAllAsync(cancellationToken);
 
$ dotnet build tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:30.39
rc=0
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --no-build --filter FullyQualifiedName~MovilidadUrbana.UnitTests.Arquitectura --logger console;verbosity=normal
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed Application_SinInfrastructure [37 ms]
  Error Message:
     Assert.That(QueNombran(Repositorio.Fuentes("Application"), "MovilidadUrbana.Web.Infrastructure", "Microsoft.EntityFrameworkCore"), Is.Empty)
  Expected: <empty>
  But was:  < "Application/Localidades/LocalidadService.cs" >

  Stack Trace:
     at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Application_SinInfrastructure() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 44

1)    at MovilidadUrbana.UnitTests.Arquitectura.ArquitecturaTests.Application_SinInfrastructure() in /w/lab/tests/MovilidadUrbana.UnitTests/Arquitectura/ArquitecturaTests.cs:line 44


  Passed Domain_SinDependenciasDeIa [11 ms]
  Passed Funciones_SinRepositorios [1 ms]
  Passed Funciones_SoloLectura [4 ms]
  Passed Pipeline_NoLeeVotos [13 ms]
  Passed Repo_SinModeloNiEndpoint [26 ms]
  Passed SdkDeIa_SoloEnInfrastructureAIyRaiz [17 ms]

Total tests: 7
     Passed: 6
     Failed: 1
 Total time: 1.4802 Seconds
rc=1
$ diff /tmp/LocalidadService.cs.orig src/MovilidadUrbana.Web/Application/Localidades/LocalidadService.cs
rc=0
### fin  [2026-12-09T23:34:32Z]
```
