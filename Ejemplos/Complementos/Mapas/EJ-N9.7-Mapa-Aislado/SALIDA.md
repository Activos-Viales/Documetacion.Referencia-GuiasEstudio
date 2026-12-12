# EJ-N9.7 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 13:33:12 a 13:33:44, hora de Argentina (el contenedor muestra la hora en UTC). Corrió en el mismo contenedor que la parte .NET de EJ-N9.6, después de ella.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403). Docker Engine 29.10.1.
- **Paquetes,** de `Directory.Packages.props`, sólo en las pruebas: `bunit` 2.15.2, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0. El panel usa sólo el framework de ASP.NET Core.
- **Cómo se abre el contenedor** (desde la raíz del repo; las órdenes se escriben adentro):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Red:** sólo para el restore de NuGet. **Volúmenes y base:** ninguno.
- **La falla provocada** copia una página a `Paginas/` y la borra al terminar (`ls` al final: queda sólo `PaginaDeTramos.razor`).

## Resultado

| Qué | Resultado |
| --- | --- |
| Las pruebas | 3 de 3 |
| Con `MapaLeaflet` | la página llama a `import`, `montar` y `render` del módulo `./_content/Tramos.Mapa/js/main.js`; la vista va con la versión 1 y los tres tramos (`RN99990020`, `RN99990030` y `null`) |
| Con `MapaEnTabla` | la misma página da tres filas («RN99990020», «RN99990030», «(sin código)») y **ninguna** llamada a JavaScript, en modo estricto |
| La prueba de arquitectura | revisó `PaginaDeTramos.razor`: ninguna línea nombra `IJSRuntime`, Leaflet, MapLibre, `_content/` ni los adaptadores |
| **Falla provocada:** una página que llama a Leaflet directo | la prueba de arquitectura falla y nombra las dos líneas: `TramosConLeafletDirecto.razor:3: @inject IJSRuntime JS` y `:12: await JS.InvokeVoidAsync("L.map", …)` |

## Lo que sirve a quien escribe

- **Qué se toca para cambiar de librería:** un adaptador nuevo y una línea de registro. La página no cambió entre las dos primeras pruebas: es el mismo tipo, `PaginaDeTramos`.
- **Qué se toca si no hay aislamiento:** cada página que llame a la librería. La falla lo muestra con una sola página: la prueba la encuentra por su texto.
- **El límite de la prueba de arquitectura:** mira el texto de las páginas. Una página que use JavaScript por otro servicio, con otro nombre, la pasaría; por eso la regla se enseña con la revisión de código, y la prueba es un aviso, no una garantía.
- **El modo estricto de bUnit** hace fallar cualquier llamada a JavaScript que no se preparó: «ninguna llamada» es una medida, no una suposición.

## Salida completa

Lo que imprimió el contenedor, tal cual, salvo las líneas del lanzador de la computadora donde corrió. `$` marca cada orden y `rc:` su código de salida.

```text
######## EJ-N9.7

$ dotnet test EJ-N9.7-Mapa-Aislado.slnx --logger console;verbosity=detailed
  Determining projects to restore...
  Restored /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/EJ-N9.7.Panel.Tests.csproj (in 4.97 sec).
  1 of 2 projects are up-to-date for restore.
  EJ-N9.7.Panel -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/src/EJ-N9.7.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N9.7.Panel.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
   NUnit3TestExecutor discovered 3 of 3 NUnit test cases using Current Discovery mode, Non-Explicit run
  fila: RN99990020 |                 2 |                 -34.6, -58.4
  fila: RN99990030 |                 3 |                 -34.62, -58.35
  fila: (sin código) |                 2 |                 -34.65, -58.3

  JS ← import
  JS ← montar
  JS ← render
  módulo ← montar
  módulo ← render

  páginas revisadas: PaginaDeTramos.razor

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Con_la_tabla_la_misma_pagina_no_llama_a_JavaScript [681 ms]
  Standard Output Messages:
   fila: RN99990020 |                 2 |                 -34.6, -58.4
   fila: RN99990030 |                 3 |                 -34.62, -58.35
   fila: (sin código) |                 2 |                 -34.65, -58.3


  Passed Con_Leaflet_la_pagina_importa_la_costura_y_le_manda_la_capa [77 ms]
  Standard Output Messages:
   JS ← import
   JS ← montar
   JS ← render
   módulo ← montar
   módulo ← render


  Passed Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript [9 ms]
  Standard Output Messages:
   páginas revisadas: PaginaDeTramos.razor



Test Run Successful.
Total tests: 3
     Passed: 3
 Total time: 1.6434 Seconds
rc: 0

######## EJ-N9.7 · falla provocada: una página que llama a Leaflet sin pasar por MapaDeTramos

$ dotnet test EJ-N9.7-Mapa-Aislado.slnx --filter Ninguna_pagina
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N9.7.Panel -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/src/EJ-N9.7.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N9.7.Panel.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript [27 ms]
  Error Message:
     una página usa la librería sin pasar por MapaDeTramos
Assert.That(faltas, Is.Empty)
  Expected: <empty>
  But was:  < "TramosConLeafletDirecto.razor:3: @inject IJSRuntime JS", "TramosConLeafletDirecto.razor:12: await JS.InvokeVoidAsync("L.map", "mapa-directo"); // Leaflet, desde la página" >

  Stack Trace:
     at Tramos.Panel.Tests.MapaAisladoTests.Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/MapaAisladoTests.cs:line 66

1)    at Tramos.Panel.Tests.MapaAisladoTests.Ninguna_pagina_nombra_la_libreria_ni_llama_a_JavaScript() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/tests/EJ-N9.7.Panel.Tests/MapaAisladoTests.cs:line 66


  Standard Output Messages:
   páginas revisadas: TramosConLeafletDirecto.razor, PaginaDeTramos.razor



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 27 ms - Tramos.Panel.Tests.dll (net10.0)
rc: 1

$ ls src/EJ-N9.7.Panel/Paginas
PaginaDeTramos.razor
rc: 0
2026-12-09T16:33:44+00:00```
