# PdC-4 · La dirección de dependencias — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que muestra](#3-lo-que-muestra)
4. [Lo que esta corrida no prueba](#4-lo-que-esta-corrida-no-prueba)
5. [Salida completa](#5-salida-completa)
6. [Cómo se reproduce](#6-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 15:46 a 15:47 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1.
- **Código:** el esqueleto de la guía 1 (EJ-N1.11, `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/`), que es el estado del caso en el incremento I1, tomado por su ruta, sin copiarlo, con la solución `PdC-4-Direccion-De-Dependencias.slnx` de esta carpeta. Lo único nuevo es la prueba del panel, `tests/PdC-4.Tramos.Panel.Tests/`.
- **Dónde:** `pruebas/probar.sh`, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura y el usuario del equipo (`--user`), no `root`. El guion copia a `/tmp` del contenedor lo que usa, sin `bin/` ni `obj/`, y las referencias prohibidas se agregan en esa copia: el repositorio no se toca, y al salir el contenedor se borra con su copia.
- **Cómo se lee:** cada orden va precedida de `$` y seguida de su código de salida y de si era el esperado (`[rc 1, el esperado]`). El guion sale con 0 sólo si todos los pasos dieron lo esperado, también los rojos.
- **Sin base, sin red propia y sin puertos:** la prueba mira lo compilado, no el sistema corriendo.

## 2. Resultado, paso por paso

| Paso | Qué se hace | Build | Pruebas | Lo que dice la salida |
| --- | --- | --- | --- | --- |
| 1 | El esqueleto tal cual | **0** | **0** (7 de 7) | Domain 1, Application 1, Infrastructure 1, WebAPI 2 y panel 2 en verde; `dotnet list … reference` del panel: sólo Contracts |
| 2 | El panel referencia Application **y la usa** (`Atajo.cs`, con `typeof`) | **0** | **1** | las dos pruebas del panel en rojo: lo compilado nombra `"Tramos.Application"`; el grafo alcanza `"Tramos.Application", "Tramos.Contracts", "Tramos.Domain"` |
| 3 | La misma referencia, **sin usarla** (se borra `Atajo.cs`) | **0** | **1** | `dotnet list` muestra Contracts y Application; la prueba de lo compilado **pasa** (no la ve), la del grafo queda en rojo |
| 4 | El panel no referencia Application, pero **Contracts sí** | **0** | **1** | `dotnet list` del panel muestra sólo Contracts; la prueba de lo compilado del panel y la de Contracts de EJ-N1.11 **pasan**; la del grafo queda en rojo |
| 5 | De vuelta al original | **0** | **0** (7 de 7) | todo en verde otra vez |

El aviso `An issue was encountered verifying workloads` del primer build lo da el SDK en la imagen; no cambia el resultado.

## 3. Lo que muestra

- **El compilador no frena ninguna de las tres referencias prohibidas:** en los pasos 2 a 4 el build sale con 0 avisos y 0 errores. Ninguna forma un ciclo: el panel no es referenciado por nadie, y Application no conoce a Contracts.
- **Dos maneras de mirar, y cada una ve algo distinto.** La prueba de lo compilado (`GetReferencedAssemblies`) lee los ensamblados que el panel nombra en su metadato, y el compilador sólo nombra los que el código usa: ve el paso 2 y no ve el 3 ni el 4. La prueba del grafo lee el archivo `.deps.json` que el SDK escribe al compilar, donde está cada referencia entre proyectos, se use o no, y las que llegan por otro proyecto: ve los tres.
- **El paso 3 es el que importa:** una referencia agregada «por si acaso» compila, pasa la prueba de lo compilado y deja la puerta abierta para que el próximo cambio llame a Application desde el panel.
- **El paso 4 alcanza también a una prueba que ya estaba:** la de Contracts de EJ-N1.11 (`Contracts_no_depende_de_ninguna_capa`) mira lo compilado y pasa con Contracts → Application sin usar, igual que la del dominio en la sonda del paso 9 de su `SALIDA.md`.

## 4. Lo que esta corrida no prueba

- **Que el panel use la API.** Esta prueba dice qué capas **no** conoce el panel. Que lea por HTTP, y que falle cuando la API está detenida, es otra prueba de concepto (el panel pasa por la API).
- **Atajos sin referencia.** Un panel que cargue una `.dll` de otra capa por su ruta, o que copie código de Application en su propio proyecto, no deja rastro en el grafo ni en el metadato. Eso lo frena la revisión, no esta prueba.
- **Paquetes.** La prueba mira sólo los proyectos `Tramos.*`. Un panel que sume, por ejemplo, el paquete de EF Core para ir directo a la base no queda en rojo.
- **El panel de los incrementos siguientes.** Esta corrida es sobre el panel del esqueleto. Cuando el panel cambia de proyecto, la referencia de `PdC-4.Tramos.Panel.Tests.csproj` tiene que apuntar al nuevo y la prueba se vuelve a correr.

## 5. Salida completa

```text

=== 0. El SDK ===

$ dotnet --version
10.0.403
[rc 0, el esperado]

=== 1. Verde: las pruebas de cada capa y la del panel ===

$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q
An issue was encountered verifying workloads. For more information, run "dotnet workload update".

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:13.40
[rc 0, el esperado]

$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --logger console;verbosity=normal
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
NUnit Adapter 5.0.0.0: Test execution complete
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Application_solo_depende_de_Domain [6 ms]

NUnit Adapter 5.0.0.0: Test execution complete
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.1683 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [4 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.2088 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution complete
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Infrastructure_solo_depende_de_Application_y_Domain [4 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.7763 Seconds
Test run for /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
A total of 1 test files matched the specified pattern.
  Passed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [514 ms]
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 2.2798 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_panel_alcanza_solo_Contracts_entre_las_capas [13 ms]
  Passed El_panel_compilado_solo_nombra_Contracts [< 1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.0915 Seconds
[rc 0, el esperado]

$ dotnet list ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc 0, el esperado]

=== 2. Rojo: el panel referencia Application y la usa ===

$ dotnet add ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
Reference `..\EJ-N1.11.Tramos.Application\EJ-N1.11.Tramos.Application.csproj` added to the project.
[rc 0, el esperado]

$ cat ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/Atajo.cs
namespace Tramos.Panel;

// Falla provocada: el panel llama a Application en su propio proceso, salteando la API.
public static class Atajo
{
    public static Type Capa => typeof(Tramos.Application.Capa);
}
[rc 0, el esperado]

$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.04
[rc 0, el esperado]

$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --logger console;verbosity=normal
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution started
NUnit Adapter 5.0.0.0: Test execution complete
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Application_solo_depende_de_Domain [3 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.0212 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [2 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.0085 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Infrastructure_solo_depende_de_Application_y_Domain [80 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 2.0309 Seconds
Test run for /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
A total of 1 test files matched the specified pattern.
  Passed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [523 ms]
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 2.5359 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_panel_alcanza_solo_Contracts_entre_las_capas [27 ms]
  Error Message:
     Assert.That(alcanzadas, Is.SubsetOf(new[] { "Tramos.Contracts" }))
  Expected: subset of < "Tramos.Contracts" >
  But was:  < "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Extra items: < "Tramos.Application", "Tramos.Domain" >

  Stack Trace:
     at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38

1)    at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38


  Failed El_panel_compilado_solo_nombra_Contracts [< 1 ms]
  Error Message:
     Assert.That(capas, Is.SubsetOf(new[] { "Tramos.Contracts" }))
  Expected: subset of < "Tramos.Contracts" >
  But was:  < "Tramos.Application" >
  Extra items: < "Tramos.Application" >

  Stack Trace:
     at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_compilado_solo_nombra_Contracts() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 22

1)    at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_compilado_solo_nombra_Contracts() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 22



Test Run Failed.
Total tests: 2
     Failed: 2
 Total time: 0.9242 Seconds
[rc 1, el esperado]

=== 3. Rojo: la misma referencia, sin usarla todavía ===

$ rm ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/Atajo.cs
[rc 0, el esperado]

$ dotnet list ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
[rc 0, el esperado]

$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.90
[rc 0, el esperado]

$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --logger console;verbosity=normal
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Application_solo_depende_de_Domain [48 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.7830 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
A total of 1 test files matched the specified pattern.
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [4 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.9329 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
  Passed Infrastructure_solo_depende_de_Application_y_Domain [73 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.4086 Seconds
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
Test run for /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [567 ms]
  Passed Contracts_no_depende_de_ninguna_capa [1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.8786 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_panel_alcanza_solo_Contracts_entre_las_capas [34 ms]
  Error Message:
     Assert.That(alcanzadas, Is.SubsetOf(new[] { "Tramos.Contracts" }))
  Expected: subset of < "Tramos.Contracts" >
  But was:  < "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Extra items: < "Tramos.Application", "Tramos.Domain" >

  Stack Trace:
     at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38

1)    at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38


  Passed El_panel_compilado_solo_nombra_Contracts [1 ms]

Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 1.1393 Seconds
[rc 1, el esperado]

=== 4. Rojo: el panel no referencia Application, pero Contracts sí ===

$ dotnet remove ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
Project reference `../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj` removed.
[rc 0, el esperado]

$ dotnet add ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts reference ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
Reference `..\EJ-N1.11.Tramos.Application\EJ-N1.11.Tramos.Application.csproj` added to the project.
[rc 0, el esperado]

$ dotnet list ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
[rc 0, el esperado]

$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.54
[rc 0, el esperado]

$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --logger console;verbosity=normal
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Application_solo_depende_de_Domain [10 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.6785 Seconds
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [3 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.6741 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed Infrastructure_solo_depende_de_Application_y_Domain [3 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.9272 Seconds
Test run for /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
A total of 1 test files matched the specified pattern.
  Passed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [387 ms]
  Passed Contracts_no_depende_de_ninguna_capa [2 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.3904 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_panel_alcanza_solo_Contracts_entre_las_capas [32 ms]
  Error Message:
     Assert.That(alcanzadas, Is.SubsetOf(new[] { "Tramos.Contracts" }))
  Expected: subset of < "Tramos.Contracts" >
  But was:  < "Tramos.Application", "Tramos.Contracts", "Tramos.Domain" >
  Extra items: < "Tramos.Application", "Tramos.Domain" >

  Stack Trace:
     at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38

1)    at Tramos.Panel.Tests.ReferenciasDelPanelTests.El_panel_alcanza_solo_Contracts_entre_las_capas() in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/ReferenciasDelPanelTests.cs:line 38


  Passed El_panel_compilado_solo_nombra_Contracts [< 1 ms]

Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 0.6584 Seconds
[rc 1, el esperado]

=== 5. De vuelta al original: verde ===

$ dotnet remove ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts reference ../../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
Project reference `../EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj` removed.
[rc 0, el esperado]

$ dotnet build PdC-4-Direccion-De-Dependencias.slnx -nologo -v q

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.23
[rc 0, el esperado]

$ dotnet test PdC-4-Direccion-De-Dependencias.slnx --no-build -nologo --logger console;verbosity=normal
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution started
NUnit Adapter 5.0.0.0: Test execution complete
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Application_solo_depende_de_Domain [3 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.6831 Seconds
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_dominio_solo_usa_la_biblioteca_base_de_NET [4 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.8091 Seconds
A total of 1 test files matched the specified pattern.
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed Infrastructure_solo_depende_de_Application_y_Domain [5 ms]

Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.1239 Seconds
Test run for /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
A total of 1 test files matched the specified pattern.
  Passed Capas_responde_las_cuatro_capas_que_alcanza_la_WebAPI [400 ms]
  Passed Contracts_no_depende_de_ninguna_capa [2 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.4886 Seconds
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/tests/PdC-4.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_panel_alcanza_solo_Contracts_entre_las_capas [11 ms]
  Passed El_panel_compilado_solo_nombra_Contracts [1 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 0.6761 Seconds
[rc 0, el esperado]

Todos los pasos dieron lo esperado.
```

## 6. Cómo se reproduce

Desde la raíz del clon, con Docker:

```bash
docker run --rm -v "$PWD":/repo:ro --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/Pruebas-De-Concepto/PdC-4-Direccion-De-Dependencias/pruebas/probar.sh
echo $?   # 0: todos los pasos dieron lo esperado, también los rojos
```

Sólo el verde, sin las fallas provocadas, con el SDK de .NET 10 instalado y desde esta carpeta:

```bash
dotnet test PdC-4-Direccion-De-Dependencias.slnx
```
