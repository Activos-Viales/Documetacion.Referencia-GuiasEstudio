# EJ-N4.13 · Salida

La biblioteca de clases Razor con `Dialog` y `Wizard`, usada por dos aplicaciones: el panel de tramos y la captura de bacheos. Se compila la solución, se corren las pruebas de la biblioteca, se levantan las dos aplicaciones y se lee el HTML que devuelven; después, cuatro fallas provocadas.

## Qué se corrió

- **Fecha:** 2026-12-09, de 07:01:35 a 07:02:14 (hora de Argentina; 10:01:35 a 10:02:14 UTC, como la muestra el contenedor).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, SDK 10.0.403 (paso 0). Paquetes del `Directory.Packages.props` de la raíz: bunit 2.15.2, NUnit 4.3.2, NUnit3TestAdapter 5.0.0 y Microsoft.NET.Test.Sdk 17.14.0, sólo en el proyecto de pruebas. La biblioteca y las aplicaciones no usan paquetes: sólo el marco de ASP.NET Core 10.
- **Cómo se corrió** (desde la raíz del repo de guías):

```bash
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N4.13-Biblioteca-Razor \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Las aplicaciones** corren desde su carpeta, compiladas, en Development (así sirven los archivos estáticos de la biblioteca sin publicar): `cd src/EJ-N4.13.Tramos.Panel && ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/Tramos.Panel.dll --urls http://127.0.0.1:5081`, y la captura igual, en el puerto 5082. Es lo mismo que hace `dotnet run` con el perfil `http` de `launchSettings.json`.
- **Las fallas provocadas** cambian un archivo: el `diff` muestra el cambio, y una orden `cp` lo deshace. El código de salida (`[rc=…]`) de una orden con tubería es el del primer eslabón que falla (`pipefail`): en un `dotnet build … | grep`, el de `dotnet build`.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | las referencias | 0 | `Componentes` y `Contracts`: ninguna. Panel: `Contracts` y `Componentes`. Captura: sólo `Componentes` |
| 3 | `dotnet test` | 0 | 9 en verde: 4 del diálogo, 3 del asistente y 2 del criterio de admisión |
| 4 | las dos aplicaciones arrancan | — | responden a los 2 s y a 1 s |
| 5 | el asistente en las dos | 0 | panel `/tramos/nuevo` y captura `/`: **200**, el mismo marcado (`section.wizard`, el paso 1 `is-active` con `aria-current="step"`, «Paso 1 de 3», «Anterior» `disabled`) con el mismo atributo de estilo aislado, `b-67zqie3w61`. La captura sale con `data-theme="dark"` |
| 6 | el diálogo en `/tramos` | 0 | **200**: los dos tramos y **0** diálogos abiertos |
| 7 | la hoja y el estilo aislado | 0 | `_content/Componentes/componentes.css`, **200** `text/css` en las dos. La hoja de estilos de cada aplicación importa el mismo `Componentes.…bundle.scp.css`, que trae `.modal-overlay[b-fho31t0ati]` y `.wizard[b-67zqie3w61]` |
| 8 | las páginas de la biblioteca | 0 | `/componentes`: **200** en el panel (suma el ensamblado), **404** en la captura (no lo suma) |
| 9 | colores literales y contraste | 0 | **0** colores literales en los `.razor`, `.razor.css` y `.cs` de la biblioteca. Contraste: los 7 pares pasan 4,5:1 en los dos temas (el menor, 6,61:1) |
| 10 | **Falla 1:** la captura sin `@using Componentes` | **1** | 5 × **RZ10012** («Found markup element with unexpected name 'Wizard'…») como error, por `WarningsAsErrors`, y **CS0246** por `Dialog` en el `@code`. Sin `WarningsAsErrors`: las 5 RZ10012 bajan a aviso y queda sólo CS0246 (rc 1) |
| 11 | **Falla 2:** la captura sin la referencia | **1** | las mismas, más **CS0246** en `_Imports.razor` («'Componentes' could not be found») |
| 12 | **Falla 3:** la biblioteca referencia `Contracts` | build **0**, test **1** | compila sin avisos; `La_biblioteca_no_referencia_ningun_proyecto` en rojo: `But was: < "..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj" >`; 8 en verde |
| 13 | **Falla 4:** el panel sin `AddAdditionalAssemblies` | build 0 | compila; `/componentes` da **404** aunque `Routes.razor` conserva `AdditionalAssemblies` |
| 14 | Estado final | 0 | compila; 9 en verde |
| 15 | `--primario` como marca no textual (corrida aparte) | 1 | tema oscuro: **2,49:1** sobre `--bg` y **2,23:1** sobre `--surface`, debajo de 3:1; tema claro: 6,54:1 y 7,33:1 |
| 16 | el área en un navegador (corrida aparte) | 0 | con `step="0.1"`, `1.85` queda inválido (`stepMismatch`), pero la página lo acepta y lo guarda: «… 1.85 m²» |
| 17 | el paso 3 del asistente con el catálogo del caso: `Pavimentada` y `NoPavimentada` | 0 | compila sin avisos; 9 en verde; el paso 5 da lo mismo que antes en las dos aplicaciones (**200**, «Paso 1 de 3»). Las opciones del paso 3 no están en ese HTML: el asistente arranca en el paso 1 y sólo dibuja el paso activo |

## Lo que sirve a quien escribe

- **Lo que suma una aplicación para usar la biblioteca** (pasos 2, 5, 7, 10 y 11): la referencia al proyecto, `@using Componentes` y el enlace a `_content/Componentes/componentes.css`. El estilo aislado de los componentes llega solo: la hoja `<Aplicación>.styles.css` importa el del proyecto referenciado (paso 7).
- **Sin el `@using`, la etiqueta no es un error** (paso 10): para el compilador de Razor, `<Wizard>` es un elemento HTML desconocido y avisa con RZ10012. Este ejemplo lo vuelve error en cada aplicación (`<WarningsAsErrors>$(WarningsAsErrors);RZ10012</WarningsAsErrors>`). Lo que sí es error siempre es usar el tipo en C# (`Dialog _dialogo` en el `@code`: CS0246). Qué dibuja una página que sólo tiene etiquetas sin resolver no se midió.
- **Las páginas de la biblioteca piden dos líneas en el host, y las dos hacen falta** (pasos 8 y 13): `AdditionalAssemblies` en el `Router` y `AddAdditionalAssemblies` en `MapRazorComponents`. Sin la segunda, la ruta da 404 aunque el `Router` la conozca. Los componentes (no las páginas) no necesitan ninguna de las dos: la captura usa `Dialog` y `Wizard` sin ellas (paso 5).
- **El criterio de admisión lo ve una prueba, no el compilador** (paso 12): la biblioteca con una referencia a `Contracts` compila igual. La prueba mira el `.csproj`, no lo compilado: el compilador sólo nombra en el ensamblado lo que el código usa, y una referencia sin uso pasaría una prueba sobre `GetReferencedAssemblies`. La otra prueba barre el vocabulario del dominio (tramo, bacheo, ruta, zona, progresiva) en las fuentes de la biblioteca.
- **`ConfirmAsync` sin JavaScript:** el diálogo es estado del componente; la página lo monta con `@ref` y espera la decisión (`Task<bool>`). Las pruebas con bUnit corren sin navegador (paso 3). El foco dentro del modal y la tecla Escape no se implementaron ni se midieron.
- **El botón en curso:** deshabilitado, con `aria-busy="true"`, el rótulo del acto («Confirmando…») y sin spinner; «Anterior» también deshabilitado (prueba `En_curso_el_boton_queda_deshabilitado_sin_spinner`).
- **Tokens y tema:** `componentes.css` define los tokens en `:root` y el tema oscuro en `html[data-theme="dark"]`, que redefine texto, superficie y tinte. Los valores son neutros de ejemplo (ILUSTRATIVOS). La escala de capas va como tokens (`--capa-barra` 50, `--capa-consola` 100, `--capa-menu` 200, `--capa-modal` 900; el 100 es ILUSTRATIVO); el modal la usa, y ningún otro componente de este ejemplo se superpone, así que el orden de capas no se vio en pantalla.
- **El contraste** se mide con `contraste.cs` de EJ-N4.7 (paso 9): 7 pares por tema, todos sobre 4,5:1.
- **Lo que no se ve en el HTML del servidor:** los clics (siguiente, anterior, confirmar, cancelar) corren en el circuito de Blazor; los prueba bUnit (paso 3), no `curl`. En las aplicaciones no se recorrieron.
- Ruido que no es del ejemplo: el resumen de MSBuild de la falla 2 dice «14 Error(s)» y las líneas distintas son 7 (la cuenta doble no se investigó). Los sufijos de huella de los archivos (`componentes.ejz6uf1ce3.css`) y los atributos `b-…` dependen del contenido y cambian si cambia el archivo. `<html lang="en">` del panel viene de la plantilla de la cadena.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T10:01:35+00:00

### 0. El SDK
$ dotnet --version
10.0.403
[rc=0]

### 1. La solución compila
$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.42
[rc=0]

### 2. Las referencias de cada proyecto
$ dotnet list src/EJ-N4.13.Componentes reference
There are no Project to Project references in project src/EJ-N4.13.Componentes.
[rc=0]
$ dotnet list src/EJ-N4.13.Tramos.Contracts reference
There are no Project to Project references in project src/EJ-N4.13.Tramos.Contracts.
[rc=0]
$ dotnet list src/EJ-N4.13.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.13.Tramos.Contracts/EJ-N4.13.Tramos.Contracts.csproj
../EJ-N4.13.Componentes/EJ-N4.13.Componentes.csproj
[rc=0]
$ dotnet list src/EJ-N4.13.Tramos.Captura reference
Project reference(s)
--------------------
../EJ-N4.13.Componentes/EJ-N4.13.Componentes.csproj
[rc=0]

### 3. Las pruebas de la biblioteca
$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build --logger 'console;verbosity=normal' 2>&1 | grep -E 'Passed|Failed|Total|Superado|Con error|Correctas|Total de pruebas|passed|failed' 
  Passed La_biblioteca_no_nombra_el_dominio [16 ms]
  Passed La_biblioteca_no_referencia_ningun_proyecto [1 ms]
  Passed Cancelar_devuelve_false_y_cierra [340 ms]
  Passed Confirmar_devuelve_true_y_cierra [7 ms]
  Passed No_dibuja_nada_hasta_que_la_pagina_pide_la_confirmacion [< 1 ms]
  Passed Un_segundo_pedido_con_el_dialogo_abierto_se_rechaza [3 ms]
  Passed En_curso_el_boton_queda_deshabilitado_sin_spinner [15 ms]
  Passed En_el_primer_paso_Anterior_esta_deshabilitado [13 ms]
  Passed Lo_cargado_se_conserva_al_volver_un_paso [7 ms]
Total tests: 9
     Passed: 9
 Total time: 1.0561 Seconds
[rc=0]

### 4. Las dos aplicaciones corren
listo a los 2 s
listo a los 1 s

### 5. El mismo asistente en las dos: el panel (/tramos/nuevo) y la captura (/)
$ curl -s -o /tmp/p.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/tramos/nuevo
HTTP 200
[rc=0]
$ grep -oE '<html[^>]*>|<link rel="stylesheet" href="[^"]*"|<section class="wizard"[^>]*>|<li class="wizard__paso[^>]*>|Paso [0-9] de [0-9]|<button[^>]*data-accion="[a-z]+"[^>]*>' /tmp/p.html
<html lang="en">
<link rel="stylesheet" href="_content/Componentes/componentes.ejz6uf1ce3.css"
<link rel="stylesheet" href="app.z4z4fil66m.css"
<link rel="stylesheet" href="Tramos.Panel.8edhk0g38b.styles.css"
<section class="wizard" aria-labelledby="asistente-titulo" b-67zqie3w61>
<li class="wizard__paso is-active" aria-current="step" b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
Paso 1 de 3
<button type="button" class="btn btn--secundario" data-accion="anterior" disabled b-67zqie3w61>
<button type="button" class="btn btn--primario" data-accion="siguiente" b-67zqie3w61>
[rc=0]
$ curl -s -o /tmp/c.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5082/
HTTP 200
[rc=0]
$ grep -oE '<html[^>]*>|<link rel="stylesheet" href="[^"]*"|<section class="wizard"[^>]*>|<li class="wizard__paso[^>]*>|Paso [0-9] de [0-9]|<button[^>]*data-accion="[a-z]+"[^>]*>' /tmp/c.html
<html lang="es" data-theme="dark">
<link rel="stylesheet" href="_content/Componentes/componentes.ejz6uf1ce3.css"
<link rel="stylesheet" href="app.z4z4fil66m.css"
<link rel="stylesheet" href="Tramos.Captura.erfxj629ks.styles.css"
<section class="wizard" aria-labelledby="asistente-titulo" b-67zqie3w61>
<li class="wizard__paso is-active" aria-current="step" b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
Paso 1 de 3
<button type="button" class="btn btn--secundario" data-accion="anterior" disabled b-67zqie3w61>
<button type="button" class="btn btn--primario" data-accion="siguiente" b-67zqie3w61>
[rc=0]

### 6. El diálogo: cerrado hasta que la página lo pide (/tramos del panel)
$ curl -s -o /tmp/t.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/tramos
HTTP 200
[rc=0]
$ grep -oE '<li>[^<]*RN[0-9]+|role="dialog"' /tmp/t.html; echo "diálogos abiertos: $(grep -c 'role="dialog"' /tmp/t.html)"
<li>RN99990020
<li>RN99990030
diálogos abiertos: 0
[rc=0]

### 7. La hoja y el estilo aislado de la biblioteca, servidos por cada aplicación
$ curl -s -o /dev/null -w 'panel HTTP %{http_code} %{content_type}\n' http://127.0.0.1:5081/_content/Componentes/componentes.css; curl -s -o /dev/null -w 'captura HTTP %{http_code} %{content_type}\n' http://127.0.0.1:5082/_content/Componentes/componentes.css
panel HTTP 200 text/css
captura HTTP 200 text/css
[rc=0]
$ curl -s http://127.0.0.1:5081/Tramos.Panel.styles.css | grep -E '^@import'; curl -s http://127.0.0.1:5082/Tramos.Captura.styles.css | grep -E '^@import'
@import '_content/Componentes/Componentes.l8t08j8wj6.bundle.scp.css';
@import '_content/Componentes/Componentes.l8t08j8wj6.bundle.scp.css';
[rc=0]
$ curl -s http://127.0.0.1:5081/_content/Componentes/Componentes.bundle.scp.css | grep -E '^\.(modal-overlay|wizard)\[' | head -n 4
.modal-overlay[b-fho31t0ati] {
.wizard[b-67zqie3w61] {
[rc=0]

### 8. Las páginas de la biblioteca: el panel suma su ensamblado; la captura, no
$ curl -s -o /tmp/k.html -w 'panel /componentes HTTP %{http_code}\n' http://127.0.0.1:5081/componentes; grep -oE '<h1[^>]*>[^<]*</h1>' /tmp/k.html
panel /componentes HTTP 200
<h1>Componentes compartidos</h1>
[rc=0]
$ curl -s -o /dev/null -w 'captura /componentes HTTP %{http_code}\n' http://127.0.0.1:5082/componentes
captura /componentes HTTP 404
[rc=0]

### 9. Ningún color literal en los componentes; el contraste de los tokens
$ grep -rnE '#[0-9A-Fa-f]{3,6}\b|rgba?\(' --include=*.razor --include=*.razor.css --include=*.cs src/EJ-N4.13.Componentes | grep -v '/bin/\|/obj/' ; echo "colores literales fuera de componentes.css: $(grep -rlE '#[0-9A-Fa-f]{3,6}\b|rgba?\(' --include=*.razor --include=*.razor.css --include=*.cs src/EJ-N4.13.Componentes | grep -vc '/bin/\|/obj/')"
colores literales fuera de componentes.css: 0
[rc=0]
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css :root --ink:--surface --ink-soft:--surface --ink:--bg --ink-soft:--bg --ink-soft:--primario-tint --sobre-primario:--primario --sobre-danger:--danger
componentes.css, :root
  --ink #0D2622 sobre --surface #FFFFFF: 15.94:1, pasa 4,5:1
  --ink-soft #3B524E sobre --surface #FFFFFF: 8.39:1, pasa 4,5:1
  --ink #0D2622 sobre --bg #EEF3F1: 14.21:1, pasa 4,5:1
  --ink-soft #3B524E sobre --bg #EEF3F1: 7.48:1, pasa 4,5:1
  --ink-soft #3B524E sobre --primario-tint #DCEBF2: 6.88:1, pasa 4,5:1
  --sobre-primario #FFFFFF sobre --primario #1D5C7A: 7.33:1, pasa 4,5:1
  --sobre-danger #FFFFFF sobre --danger #A3262F: 7.30:1, pasa 4,5:1
[rc=0]
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css 'html[data-theme="dark"]' --ink:--surface --ink-soft:--surface --ink:--bg --ink-soft:--bg --ink-soft:--primario-tint --sobre-primario:--primario --sobre-danger:--danger
componentes.css, html[data-theme="dark"]
  --ink #E6EFEC sobre --surface #16221F: 13.97:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --surface #16221F: 9.05:1, pasa 4,5:1
  --ink #E6EFEC sobre --bg #0D1715: 15.58:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --bg #0D1715: 10.09:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --primario-tint #1F3A48: 6.61:1, pasa 4,5:1
  --sobre-primario #FFFFFF sobre --primario #1D5C7A: 7.33:1, pasa 4,5:1
  --sobre-danger #FFFFFF sobre --danger #A3262F: 7.30:1, pasa 4,5:1
[rc=0]

### 10. Falla provocada 1: la captura sin el @using de la biblioteca
$ sed -i '/^@using Componentes$/d' src/EJ-N4.13.Tramos.Captura/Components/_Imports.razor; diff /tmp/orig/_Imports.razor src/EJ-N4.13.Tramos.Captura/Components/_Imports.razor
12d11
< @using Componentes
[rc=1]
$ dotnet build src/EJ-N4.13.Tramos.Captura 2>&1 | grep -E ' error | warning |Warning\(s\)|Error\(s\)' | sed 's|/repo/[^ ]*/EJ-N4.13-Biblioteca-Razor/||g; s| \[[^]]*\]$||' | sort -u
    0 Warning(s)
    6 Error(s)
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(12,5): error RZ10012: Found markup element with unexpected name 'Wizard'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(14,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(18,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(22,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(35,1): error RZ10012: Found markup element with unexpected name 'Dialog'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(43,13): error CS0246: The type or namespace name 'Dialog' could not be found (are you missing a using directive or an assembly reference?)
[rc=1]
Lo mismo sin la línea WarningsAsErrors del proyecto (se anula desde la orden):
$ dotnet build src/EJ-N4.13.Tramos.Captura -p:WarningsAsErrors= 2>&1 | grep -E ' error | warning |Warning\(s\)|Error\(s\)' | sed 's|/repo/[^ ]*/EJ-N4.13-Biblioteca-Razor/||g; s| \[[^]]*\]$||' | sort -u
    1 Error(s)
    5 Warning(s)
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(12,5): warning RZ10012: Found markup element with unexpected name 'Wizard'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(14,9): warning RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(18,9): warning RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(22,9): warning RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(35,1): warning RZ10012: Found markup element with unexpected name 'Dialog'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(43,13): error CS0246: The type or namespace name 'Dialog' could not be found (are you missing a using directive or an assembly reference?)
[rc=1]
$ cp /tmp/orig/_Imports.razor src/EJ-N4.13.Tramos.Captura/Components/_Imports.razor
[rc=0]

### 11. Falla provocada 2: la captura sin la referencia a la biblioteca
$ sed -i '/EJ-N4.13.Componentes.csproj/d' src/EJ-N4.13.Tramos.Captura/EJ-N4.13.Tramos.Captura.csproj; diff /tmp/orig/EJ-N4.13.Tramos.Captura.csproj src/EJ-N4.13.Tramos.Captura/EJ-N4.13.Tramos.Captura.csproj
6d5
<     <ProjectReference Include="..\EJ-N4.13.Componentes\EJ-N4.13.Componentes.csproj" />
[rc=1]
$ dotnet build src/EJ-N4.13.Tramos.Captura 2>&1 | grep -E ' error |Error\(s\)' | sed 's|/repo/[^ ]*/EJ-N4.13-Biblioteca-Razor/||g; s| \[[^]]*\]$||' | sort -u
    14 Error(s)
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(12,5): error RZ10012: Found markup element with unexpected name 'Wizard'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(14,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(18,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(22,9): error RZ10012: Found markup element with unexpected name 'WizardStep'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(35,1): error RZ10012: Found markup element with unexpected name 'Dialog'. If this is intended to be a component, add a @using directive for its namespace.
src/EJ-N4.13.Tramos.Captura/Components/Pages/Home.razor(43,13): error CS0246: The type or namespace name 'Dialog' could not be found (are you missing a using directive or an assembly reference?)
src/EJ-N4.13.Tramos.Captura/Components/_Imports.razor(12,8): error CS0246: The type or namespace name 'Componentes' could not be found (are you missing a using directive or an assembly reference?)
[rc=1]
$ cp /tmp/orig/EJ-N4.13.Tramos.Captura.csproj src/EJ-N4.13.Tramos.Captura/
[rc=0]

### 12. Falla provocada 3: la biblioteca referencia Contracts
$ dotnet add src/EJ-N4.13.Componentes reference src/EJ-N4.13.Tramos.Contracts
Reference `..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj` added to the project.
[rc=0]
$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:03.11
[rc=0]
$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build 2>&1 | grep -vE '^\s*$|^Test run for|^VSTest|^A total|^Starting|^Iniciando' | sed 's|/repo/[^ ]*/EJ-N4.13-Biblioteca-Razor/||' | head -n 20
  Failed La_biblioteca_no_referencia_ningun_proyecto [16 ms]
  Error Message:
     Assert.That(referencias, Is.Empty)
  Expected: <empty>
  But was:  < "..\EJ-N4.13.Tramos.Contracts\EJ-N4.13.Tramos.Contracts.csproj" >
  Stack Trace:
     at Componentes.Tests.AdmisionTests.La_biblioteca_no_referencia_ningun_proyecto() in tests/EJ-N4.13.Componentes.Tests/AdmisionTests.cs:line 33
1)    at Componentes.Tests.AdmisionTests.La_biblioteca_no_referencia_ningun_proyecto() in tests/EJ-N4.13.Componentes.Tests/AdmisionTests.cs:line 33
Failed!  - Failed:     1, Passed:     8, Skipped:     0, Total:     9, Duration: 740 ms - Componentes.Tests.dll (net10.0)
[rc=1]
$ cp /tmp/orig/EJ-N4.13.Componentes.csproj src/EJ-N4.13.Componentes/
[rc=0]

### 13. Falla provocada 4: el panel sin AddAdditionalAssemblies (el Router la conserva)
$ sed -i '/AddAdditionalAssemblies/d; s/    .AddInteractiveServerRenderMode()$/    .AddInteractiveServerRenderMode();/' src/EJ-N4.13.Tramos.Panel/Program.cs; diff /tmp/orig/Program.cs src/EJ-N4.13.Tramos.Panel/Program.cs
25c25
<     .AddInteractiveServerRenderMode()
---
>     .AddInteractiveServerRenderMode();
27d26
<     .AddAdditionalAssemblies(typeof(Componentes.Dialog).Assembly);
[rc=1]
$ dotnet build src/EJ-N4.13.Tramos.Panel 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:02.49
[rc=0]
listo a los 2 s
$ curl -s -o /tmp/k2.html -w 'panel /componentes HTTP %{http_code}\n' http://127.0.0.1:5081/componentes; grep -oE '<h1[^>]*>[^<]*</h1>' /tmp/k2.html
panel /componentes HTTP 404
[rc=1]
$ cp /tmp/orig/Program.cs src/EJ-N4.13.Tramos.Panel/
[rc=0]

### 14. Estado final
$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 3
    0 Error(s)

Time Elapsed 00:00:02.77
[rc=0]
$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build 2>&1 | tail -n 3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 514 ms - Componentes.Tests.dll (net10.0)
[rc=0]
2026-12-09T10:02:14+00:00
```

## Corridas que se sumaron después (2026-12-09, de 10:04 a 10:25, hora de Argentina)

Sobre la misma carpeta, sin cambios en el código, con la misma imagen del SDK (`dotnet --version` da 10.0.403).

### 15. El contraste de `--primario` contra el fondo y la superficie, en los dos temas

`--primario` no es un color de texto: es el contorno de foco (`.btn:focus-visible`) y la marca del paso activo del asistente. Para lo que no es texto, WCAG 2.2 (criterio 1.4.11) pide 3:1 contra el color vecino. `contraste.cs` compara siempre con 4,5:1 y sale con 1 si un par no llega; la relación que imprime es la que se compara con 3:1.

```text
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css 'html[data-theme="dark"]' --primario:--bg --primario:--surface
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
componentes.css, html[data-theme="dark"]
  --primario #1D5C7A sobre --bg #0D1715: 2.49:1, NO pasa 4,5:1 (no apto para texto)
  --primario #1D5C7A sobre --surface #16221F: 2.23:1, NO pasa 4,5:1 (no apto para texto)
[rc=1]
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css :root --primario:--bg --primario:--surface
componentes.css, :root
  --primario #1D5C7A sobre --bg #EEF3F1: 6.54:1, pasa 4,5:1
  --primario #1D5C7A sobre --surface #FFFFFF: 7.33:1, pasa 4,5:1
[rc=0]
```

En el tema oscuro, los dos pares quedan debajo de 3:1: el contorno de foco y la marca del paso activo no llegan al piso de lo no textual.

### 16. El campo del área en un navegador

La captura (`src/EJ-N4.13.Tramos.Captura`) levantada como en el paso 4, en el puerto 5082, y abierta en Chromium 151.0.7922.34, el de la imagen `mcr.microsoft.com/playwright:v1.62.1-noble`, manejado con Playwright 1.62.1. El recorrido: en `/`, tramo `RN99990020`, «Siguiente», progresiva `3.25`, «Siguiente»; en el paso 3, el área. Para cada valor se leyó `validity` del `<input id="area" type="number" step="0.1">`, lo mismo que da `$0.validity` en la consola de las herramientas del navegador (F12) con el campo elegido. Después, con `1.85`, «Guardar el bacheo».

```text
step="0.1" con 1.85: {"step":"0.1","value":"1.85","stepMismatch":true,"valid":false,"mensaje":"Please enter a valid value. The two nearest valid values are 1.8 and 1.9."}
step="0.1" con 1.8:  {"step":"0.1","value":"1.8","stepMismatch":false,"valid":true,"mensaje":""}
step="0.01" con 1.85 (un input suelto, fuera de la página): {"step":"0.01","value":"1.85","stepMismatch":false,"valid":true}
Tras «Guardar el bacheo» con 1.85: «Bacheo listo para enviar: RN99990020, km 3.25, 1.85 m². Este ejemplo no llama a la API.»
```

El navegador marca `1.85` como inválido con `step="0.1"` y lo acepta con `step="0.01"`. Pero el campo no está dentro de un `<form>` que valide: la marca no frena nada, y la página guarda `1.85`.

## La superficie con el catálogo del caso (2026-12-09, de 11:16:42 a 11:16:52, hora de Argentina)

El paso 3 del asistente del panel (`AltaDeTramo.razor`) ofrecía «Ripio» y «Tierra», que no están en el catálogo de superficie del caso (`Pavimentada` y `NoPavimentada`, el catálogo v1). Ahora ofrece los dos valores del catálogo, como las otras páginas del alta de la cadena (EJ-N4.10, EJ-N4.12 y EJ-N4.14):

```diff
-                <option value="Ripio">Ripio</option>
-                <option value="Tierra">Tierra</option>
+                <option value="NoPavimentada">No pavimentada</option>
```

Con la misma imagen y las mismas órdenes de «Qué se corrió», se compiló, se corrieron las pruebas y se repitió el paso 5. La expresión de `grep` del paso 5 suma `<option…>` para mostrar que esas opciones no aparecen en la página recién abierta:

### 17. Compila, las pruebas siguen en verde y el paso 5 da lo mismo

```text
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:06.20
[rc=0]

$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build 2>&1 | tail -n 1
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 378 ms - Componentes.Tests.dll (net10.0)
[rc=0]

$ grep -n '<option' src/EJ-N4.13.Tramos.Panel/Components/Pages/AltaDeTramo.razor
29:                <option value="Pavimentada">Pavimentada</option>
30:                <option value="NoPavimentada">No pavimentada</option>
[rc=0]

(responde a los 1 s)

(responde a los 0 s)

### 5.
$ curl -s -o /tmp/p.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5081/tramos/nuevo
HTTP 200
[rc=0]

$ grep -oE '<html[^>]*>|<link rel="stylesheet" href="[^"]*"|<section class="wizard"[^>]*>|<li class="wizard__paso[^>]*>|Paso [0-9] de [0-9]|<button[^>]*data-accion="[a-z]+"[^>]*>|<option[^>]*>[^<]*' /tmp/p.html
<html lang="en">
<link rel="stylesheet" href="_content/Componentes/componentes.ejz6uf1ce3.css"
<link rel="stylesheet" href="app.z4z4fil66m.css"
<link rel="stylesheet" href="Tramos.Panel.8edhk0g38b.styles.css"
<section class="wizard" aria-labelledby="asistente-titulo" b-67zqie3w61>
<li class="wizard__paso is-active" aria-current="step" b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
Paso 1 de 3
<button type="button" class="btn btn--secundario" data-accion="anterior" disabled b-67zqie3w61>
<button type="button" class="btn btn--primario" data-accion="siguiente" b-67zqie3w61>
[rc=0]

$ curl -s -o /tmp/c.html -w 'HTTP %{http_code}\n' http://127.0.0.1:5082/
HTTP 200
[rc=0]

$ grep -oE '<html[^>]*>|<link rel="stylesheet" href="[^"]*"|<section class="wizard"[^>]*>|<li class="wizard__paso[^>]*>|Paso [0-9] de [0-9]|<button[^>]*data-accion="[a-z]+"[^>]*>|<option[^>]*>[^<]*' /tmp/c.html
<html lang="es" data-theme="dark">
<link rel="stylesheet" href="_content/Componentes/componentes.ejz6uf1ce3.css"
<link rel="stylesheet" href="app.z4z4fil66m.css"
<link rel="stylesheet" href="Tramos.Captura.erfxj629ks.styles.css"
<section class="wizard" aria-labelledby="asistente-titulo" b-67zqie3w61>
<li class="wizard__paso is-active" aria-current="step" b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
<li class="wizard__paso " b-67zqie3w61>
Paso 1 de 3
<button type="button" class="btn btn--secundario" data-accion="anterior" disabled b-67zqie3w61>
<button type="button" class="btn btn--primario" data-accion="siguiente" b-67zqie3w61>
[rc=0]
```

## Las progresivas con los nombres del caso y el contraste, otra vez (2026-12-10, de 06:06:15 a 06:14:04, hora de Argentina)

El paso 2 del asistente del panel decía «Progresiva de inicio» y «Progresiva de fin», con `ProgresivaInicio` y `ProgresivaFin` en el modelo de la página. El diccionario del caso las llama «Progresiva de origen» y «Progresiva de destino», y las otras páginas del alta de la cadena usan `ProgresivaOrigenKm` y `ProgresivaDestinoKm` (EJ-N4.10). Ahora el paso 2 usa los mismos rótulos, los mismos `id` (`origen` y `destino`) y los mismos nombres:

```diff
--- src/EJ-N4.13.Tramos.Panel/Components/Pages/AltaDeTramo.razor
+++ src/EJ-N4.13.Tramos.Panel/Components/Pages/AltaDeTramo.razor
@@ -18,10 +18,10 @@
             }
         </WizardStep>
         <WizardStep Number="2">
-            <label for="inicio">Progresiva de inicio (km)</label>
-            <input id="inicio" type="number" step="0.001" @bind="_alta.ProgresivaInicio" />
-            <label for="fin">Progresiva de fin (km)</label>
-            <input id="fin" type="number" step="0.001" @bind="_alta.ProgresivaFin" />
+            <label for="origen">Progresiva de origen (km)</label>
+            <input id="origen" type="number" step="0.001" @bind="_alta.ProgresivaOrigenKm" />
+            <label for="destino">Progresiva de destino (km)</label>
+            <input id="destino" type="number" step="0.001" @bind="_alta.ProgresivaDestinoKm" />
         </WizardStep>
         <WizardStep Number="3">
             <label for="superficie">Superficie</label>
@@ -63,14 +63,14 @@ else
         _enCurso = true;
         await Task.Delay(500); // ILUSTRATIVO: aquí iría la llamada a la API.
         _enCurso = false;
-        _resumen = $"Datos listos para enviar: {_alta.Codigo}, km {_alta.ProgresivaInicio} a {_alta.ProgresivaFin}, {_alta.Superficie}. Este ejemplo no llama a la API.";
+        _resumen = $"Datos listos para enviar: {_alta.Codigo}, km {_alta.ProgresivaOrigenKm} a {_alta.ProgresivaDestinoKm}, {_alta.Superficie}. Este ejemplo no llama a la API.";
     }
 
     private sealed class AltaEnPasos
     {
         public string Codigo { get; set; } = string.Empty;
-        public decimal ProgresivaInicio { get; set; }
-        public decimal ProgresivaFin { get; set; }
+        public decimal ProgresivaOrigenKm { get; set; }
+        public decimal ProgresivaDestinoKm { get; set; }
         public string Superficie { get; set; } = "Pavimentada";
     }
 }
```

- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (10.0.403) y, para el navegador, `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34) con `playwright-core` 1.62.1 de `npm`, instalado fuera del repositorio.
- **Cómo:** sobre una copia de la carpeta, con `global.json`, `Directory.Packages.props` y `.config` de la raíz; el panel, compilado y desde su carpeta, como en «Qué se corrió», en el puerto 5091. El navegador entra a `/tramos/nuevo`, escribe el código, pasa al paso 2 y lee los rótulos.
- **Ruido que no es del ejemplo:** la compilación da 2 avisos `NU1903` de la restauración (una vulnerabilidad conocida de `Microsoft.Extensions.Validation` 10.0.13, que llega al proyecto de pruebas por bUnit; leído en `obj/project.assets.json`). En las corridas anteriores, 0 avisos.

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 18 | los nombres nuevos, y ningún `ProgresivaInicio` ni `ProgresivaFin` en `src` ni en `tests` | 0 y 1 | los cuatro renglones del paso 2 y el modelo con `ProgresivaOrigenKm` y `ProgresivaDestinoKm`; el `grep` de los nombres viejos no encuentra nada (rc 1) |
| 19 | compila y pruebas | 0 | 0 errores (2 avisos `NU1903`); 9 en verde |
| 20 | el contraste de los 7 pares, en los dos temas (la misma orden del paso 9) | 0 | lo mismo que en el paso 9: el menor es `--ink-soft` sobre `--primario-tint` en el tema oscuro, **6.61:1** |
| 21 | el paso 2 en un navegador | 0 | los rótulos son «Progresiva de origen (km)» (`for="origen"`) y «Progresiva de destino (km)» (`for="destino"`) |

### 18 y 19. Los nombres, la compilación y las pruebas

```text
2026-12-10T09:06:15+00:00
$ grep -n "Progresiva\|for=\"origen\"\|for=\"destino\"" src/EJ-N4.13.Tramos.Panel/Components/Pages/AltaDeTramo.razor
21:            <label for="origen">Progresiva de origen (km)</label>
22:            <input id="origen" type="number" step="0.001" @bind="_alta.ProgresivaOrigenKm" />
23:            <label for="destino">Progresiva de destino (km)</label>
24:            <input id="destino" type="number" step="0.001" @bind="_alta.ProgresivaDestinoKm" />
41:    private static readonly string[] Pasos = ["Código", "Progresivas", "Superficie"];
66:        _resumen = $"Datos listos para enviar: {_alta.Codigo}, km {_alta.ProgresivaOrigenKm} a {_alta.ProgresivaDestinoKm}, {_alta.Superficie}. Este ejemplo no llama a la API.";
72:        public decimal ProgresivaOrigenKm { get; set; }
73:        public decimal ProgresivaDestinoKm { get; set; }
[rc=0]

$ grep -rnw "ProgresivaInicio\|ProgresivaFin" --include=*.razor --include=*.cs src tests
[rc=1]

$ dotnet build EJ-N4.13-Biblioteca-Razor.slnx 2>&1 | tail -n 4
    2 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.77
[rc=0]

$ timeout 300 dotnet test EJ-N4.13-Biblioteca-Razor.slnx --no-build 2>&1 | tail -n 1
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 395 ms - Componentes.Tests.dll (net10.0)
[rc=0]
```

### 20. El contraste de los tokens, en los dos temas

```text
$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css :root --ink:--surface --ink-soft:--surface --ink:--bg --ink-soft:--bg --ink-soft:--primario-tint --sobre-primario:--primario --sobre-danger:--danger
componentes.css, :root
  --ink #0D2622 sobre --surface #FFFFFF: 15.94:1, pasa 4,5:1
  --ink-soft #3B524E sobre --surface #FFFFFF: 8.39:1, pasa 4,5:1
  --ink #0D2622 sobre --bg #EEF3F1: 14.21:1, pasa 4,5:1
  --ink-soft #3B524E sobre --bg #EEF3F1: 7.48:1, pasa 4,5:1
  --ink-soft #3B524E sobre --primario-tint #DCEBF2: 6.88:1, pasa 4,5:1
  --sobre-primario #FFFFFF sobre --primario #1D5C7A: 7.33:1, pasa 4,5:1
  --sobre-danger #FFFFFF sobre --danger #A3262F: 7.30:1, pasa 4,5:1
[rc=0]

$ dotnet run ../EJ-N4.7-Tokens-CSS/contraste.cs -- src/EJ-N4.13.Componentes/wwwroot/componentes.css 'html[data-theme="dark"]' --ink:--surface --ink-soft:--surface --ink:--bg --ink-soft:--bg --ink-soft:--primario-tint --sobre-primario:--primario --sobre-danger:--danger
componentes.css, html[data-theme="dark"]
  --ink #E6EFEC sobre --surface #16221F: 13.97:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --surface #16221F: 9.05:1, pasa 4,5:1
  --ink #E6EFEC sobre --bg #0D1715: 15.58:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --bg #0D1715: 10.09:1, pasa 4,5:1
  --ink-soft #B5C4BF sobre --primario-tint #1F3A48: 6.61:1, pasa 4,5:1
  --sobre-primario #FFFFFF sobre --primario #1D5C7A: 7.33:1, pasa 4,5:1
  --sobre-danger #FFFFFF sobre --danger #A3262F: 7.30:1, pasa 4,5:1
[rc=0]
```

### 21. El paso 2 del asistente en un navegador

```text
$ NODE_PATH=/pw/node_modules node /guiones/navegador.cjs
navegador: Chromium 151.0.7922.34
2. EJ-N4.13, /tramos/nuevo del panel: el paso 2 del asistente
  rótulos del paso 2: origen: Progresiva de origen (km) | destino: Progresiva de destino (km)
  al confirmar: Paso 3 de 3
[rc=0]
```

La última línea no es el resumen: el guion leyó el primer `role="status"` de la página, que es el «Paso 3 de 3» del asistente. El resumen con las progresivas (`km … a …`) no se capturó.

