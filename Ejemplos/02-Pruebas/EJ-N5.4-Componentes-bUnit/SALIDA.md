# EJ-N5.4 · Salida

Las pruebas de componentes del laboratorio público, tal como están en `1f02f40`, y una falla provocada en una copia descartable.

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:17:43 a 11:18:26 (hora de Argentina). El contenedor marca la falla provocada a las 14:18:08 UTC.
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), `main` en `1f02f402054f8b256489e875e10879852dcfc16d` (2026-11-22). La copia salió con `git archive 1f02f40`; el clon no se tocó. El último cambio de `tests/MovilidadUrbana.UnitTests/Componentes/` es `690a2b9` (2026-11-11).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` (`dotnet --version`: `10.0.403`). El laboratorio no trae `global.json`.
- **Paquetes** (del `.csproj` de las pruebas): bunit 2.15.2 (publicado en nuget.org el 2026-11-10), NUnit 4.3.2, NUnit3TestAdapter 5.0.0, NUnit.Analyzers 4.7.0 y Microsoft.NET.Test.Sdk 17.14.0.
- **Contenedor:** el SDK con la copia montada, sin base, sin navegador y sin modelo.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
mkdir lab && git -C Lab-E2E.WebBlazor archive 1f02f40 | tar -x -C lab
cd lab
docker run --rm -it -v "$PWD":/w/lab -w /w/lab --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Dentro del contenedor, los tres pasos:

```bash
# 1. las pruebas de componentes
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj \
  --filter "FullyQualifiedName~MovilidadUrbana.UnitTests.Componentes" --logger "console;verbosity=normal"

# 2. la falla provocada: la negrita pinta lo que trae como marcado, sin escapar
F=src/MovilidadUrbana.Web/Components/Shared/Asistente/TextoMarcado.razor
cp $F /tmp/TextoMarcado.razor.orig
sed -i 's|<strong>@segmento.Texto</strong>|<strong>@((MarkupString)segmento.Texto)</strong>|' $F
diff -u /tmp/TextoMarcado.razor.orig $F
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter "FullyQualifiedName~TextoMarcadoTests"

# 3. la vuelta al original
cp /tmp/TextoMarcado.razor.orig $F
dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter "FullyQualifiedName~TextoMarcadoTests"
```

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | las pruebas de componentes (`…UnitTests.Componentes`) | 0 | 22 de 22 en verde, 3,3 s: 5 de localidades, 6 del panel, 4 de resultados, 4 de `TextoConMarcasTests` y 3 de `TextoMarcadoTests` |
| 2 | la negrita sin escapar (`MarkupString`) | 1 | 3 de 3 de `TextoMarcadoTests` en rojo, cada una con sus cuatro afirmaciones fallidas: el `<script>`, el `<b>` y el `<img>` quedan como elementos dentro de `<strong>` |
| 3 | el original de vuelta | 0 | 3 de 3 en verde |

## Lo que sirve a quien escribe

- **Sin navegador:** el paso 1 corre en la imagen del SDK, que no trae navegador; bUnit pinta los componentes en memoria y la prueba lee el marcado con AngleSharp (los tipos `AngleSharp.Html.Dom.…` del paso 2).
- **Los elementos se buscan por `data-testid`** (`[data-testid=asistente-pregunta]`, `[data-testid=respuesta-texto]`…), y la interacción es `Input(…)` y `Submit()` sobre el elemento encontrado; lo asíncrono se espera con `WaitForAssertion` (`PanelTests.cs`).
- **La falla provocada** muestra qué atrapa una prueba de componente: el mensaje dice lo esperado y lo obtenido (`Expected: "<script>alert(1)</script>" But was: "alert(1)"`; `But was: "Tocá <strong><script>alert(1)</script></strong> ahora."`).
- **`TextoConMarcasTests` no pinta nada:** prueba una función estática; es una unitaria que vive en la carpeta de componentes. Las que usan bUnit heredan de `BunitContext` (directo o por `ContextoDeComponentes`).
- Ruido que no es del ejemplo: «An issue was encountered verifying workloads», que imprime el SDK de la imagen.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Los `###` separan los pasos; cada orden empieza con `$` y termina con su código de salida (`rc=…`).

```text
### dotnet --version
10.0.403
### paso 1: pruebas de componentes
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter "FullyQualifiedName~MovilidadUrbana.UnitTests.Componentes" --logger "console;verbosity=normal"
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /w/lab/src/MovilidadUrbana.Web/MovilidadUrbana.Web.csproj (in 8.47 sec).
  Restored /w/lab/tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj (in 8.5 sec).
  MovilidadUrbana.Web -> /w/lab/src/MovilidadUrbana.Web/bin/Debug/net10.0/MovilidadUrbana.Web.dll
  MovilidadUrbana.UnitTests -> /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
   NUnit3TestExecutor discovered 22 of 22 NUnit test cases using Current Discovery mode, Non-Explicit run
  Passed AltaPorQuery_PrellenaYMarcaLoQueFalta [1 s]
  Passed AltaPorQuery_UnaSolaVez [37 ms]
  Passed BajaPorQuery_IdDeOtraSesion_NoEncontrado [22 ms]
  Passed BajaPorQuery_IdPropio_AbreElDialogo [177 ms]
  Passed FiltroPorProvincia_PorQuery [11 ms]
  Passed Aclaracion_ElegirSigue [124 ms]
  Passed Apagado_ComportamientoPrevio [20 ms]
  Passed Ayuda_SinMarcasCrudas [24 ms]
  Passed Encendido_LaBarraAbreElPanel [7 ms]
  Passed SinModelo_AvisoYCifraConChip [16 ms]
  Passed Voto_DesdeElPanel [116 ms]
  Passed NChico_Advertencia [89 ms]
  Passed SinEncuestas_EstadoVacioConChip [12 ms]
  Passed VistaDesconocida_SeIgnora [36 ms]
  Passed VistaMedios_MuestraLasBarras [22 ms]
  Passed ParCerrado_EsNegrita [3 ms]
  Passed SinAsteriscosDobles("Tocá **Guardar [1].","Tocá Guardar [1].") [< 1 ms]
  Passed SinAsteriscosDobles("Sin marcas.","Sin marcas.") [< 1 ms]
NUnit Adapter 5.0.0.0: Test execution complete
  Passed SinAsteriscosDobles("<b>x</b> **y**","<b>x</b> y") [< 1 ms]
  Passed DentroDeLaNegrita_SeEscapa("Tocá **<script>alert(1)</script>** ahora.","<script>alert(1)</script>") [5 ms]
  Passed DentroDeLaNegrita_SeEscapa("Tocá **<b>Guardar</b>** [1].","<b>Guardar</b>") [1 ms]
  Passed DentroDeLaNegrita_SeEscapa("**<img src=x onerror=alert(1)>**","<img src=x onerror=alert(1)>") [< 1 ms]

Test Run Successful.
Total tests: 22
     Passed: 22
 Total time: 3.3407 Seconds
rc=0
### paso 2: falla provocada (la negrita deja de escapar)
--- /tmp/TextoMarcado.razor.orig	2026-12-09 14:18:08.944312190 +0000
+++ src/MovilidadUrbana.Web/Components/Shared/Asistente/TextoMarcado.razor	2026-12-09 14:18:08.948312348 +0000
@@ -4,7 +4,7 @@
 {
     if (segmento.Negrita)
     {
-        <strong>@segmento.Texto</strong>
+        <strong>@((MarkupString)segmento.Texto)</strong>
     }
     else
     {
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter "FullyQualifiedName~TextoMarcadoTests"
  Determining projects to restore...
  All projects are up-to-date for restore.
  MovilidadUrbana.Web -> /w/lab/src/MovilidadUrbana.Web/bin/Debug/net10.0/MovilidadUrbana.Web.dll
  MovilidadUrbana.UnitTests -> /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed DentroDeLaNegrita_SeEscapa("Tocá **<script>alert(1)</script>** ahora.","<script>alert(1)</script>") [638 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   el contenido llega como texto
Assert.That(strong.TextContent, Is.EqualTo(crudo))
  Expected string length 25 but was 8. Strings differ at index 0.
  Expected: "<script>alert(1)</script>"
  But was:  "alert(1)"
  -----------^

  2)   ningún elemento dentro de la negrita
Assert.That(strong.Children, Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlScriptElement> >

  3)   Assert.That(c.FindAll("script, b, img"), Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlScriptElement> >

  4)   Assert.That(c.Markup, Does.Contain("&lt;"))
  Expected: String containing "&lt;"
  But was:  "Tocá <strong><script>alert(1)</script></strong> ahora."


  Stack Trace:
     at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38

1)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 40
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38

2)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 41
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38

3)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 42
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38

4)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 43
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38


  Failed DentroDeLaNegrita_SeEscapa("Tocá **<b>Guardar</b>** [1].","<b>Guardar</b>") [4 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   el contenido llega como texto
Assert.That(strong.TextContent, Is.EqualTo(crudo))
  Expected string length 14 but was 7. Strings differ at index 0.
  Expected: "<b>Guardar</b>"
  But was:  "Guardar"
  -----------^

  2)   ningún elemento dentro de la negrita
Assert.That(strong.Children, Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlBoldElement> >

  3)   Assert.That(c.FindAll("script, b, img"), Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlBoldElement> >

  4)   Assert.That(c.Markup, Does.Contain("&lt;"))
  Expected: String containing "&lt;"
  But was:  "Tocá <strong><b>Guardar</b></strong> [1]."


  Stack Trace:
     at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

1)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 40
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

2)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 41
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

3)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 42
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

4)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 43
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)


  Failed DentroDeLaNegrita_SeEscapa("**<img src=x onerror=alert(1)>**","<img src=x onerror=alert(1)>") [11 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   el contenido llega como texto
Assert.That(strong.TextContent, Is.EqualTo(crudo))
  Expected string length 28 but was 0. Strings differ at index 0.
  Expected: "<img src=x onerror=alert(1)>"
  But was:  <string.Empty>
  -----------^

  2)   ningún elemento dentro de la negrita
Assert.That(strong.Children, Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlImageElement> >

  3)   Assert.That(c.FindAll("script, b, img"), Is.Empty)
  Expected: <empty>
  But was:  < <AngleSharp.Html.Dom.HtmlImageElement> >

  4)   Assert.That(c.Markup, Does.Contain("&lt;"))
  Expected: String containing "&lt;"
  But was:  "<strong><img src=x onerror=alert(1)></strong>"


  Stack Trace:
     at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

1)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 40
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

2)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 41
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

3)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 42
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)

4)    at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.<>c__DisplayClass0_0.<DentroDeLaNegrita_SeEscapa>b__1() in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 43
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at MovilidadUrbana.UnitTests.Componentes.TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(String texto, String crudo) in /w/lab/tests/MovilidadUrbana.UnitTests/Componentes/TextoConMarcasTests.cs:line 38
   at InvokeStub_TextoMarcadoTests.DentroDeLaNegrita_SeEscapa(Object, Span`1)



Failed!  - Failed:     3, Passed:     0, Skipped:     0, Total:     3, Duration: 654 ms - MovilidadUrbana.UnitTests.dll (net10.0)
rc=1
### paso 3: vuelta al original
$ dotnet test tests/MovilidadUrbana.UnitTests/MovilidadUrbana.UnitTests.csproj --filter "FullyQualifiedName~TextoMarcadoTests"
  Determining projects to restore...
  All projects are up-to-date for restore.
  MovilidadUrbana.Web -> /w/lab/src/MovilidadUrbana.Web/bin/Debug/net10.0/MovilidadUrbana.Web.dll
  MovilidadUrbana.UnitTests -> /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll
Test run for /w/lab/tests/MovilidadUrbana.UnitTests/bin/Debug/net10.0/MovilidadUrbana.UnitTests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3, Duration: 500 ms - MovilidadUrbana.UnitTests.dll (net10.0)
rc=0
```
