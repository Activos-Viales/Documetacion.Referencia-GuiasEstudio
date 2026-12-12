# EJ-N4.16 · Salida

Una lectura, no una corrida de la app: el repositorio público en la revisión citada, y las líneas que cita la parte 4 de T-N4.8.2, con su número.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:23 (hora de Argentina).
- **Código:** https://github.com/hdcm-dev/Lab-Documentos, revisión `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`, carpeta `Concepts/Framework-Concept/Demo/`.
- **Herramientas:** sólo `git` 2.47.3 y las de la consola (`ls`, `cat -n`, `sed`, `grep`). Sin contenedores: no se compila nada.

## Resultado

| Qué | Dónde | Lo que dice |
| --- | --- | --- |
| El último cambio de la carpeta | `git log` | `820541c`, 2026-11-02 |
| El contenedor nativo | `src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj`, L30 | `<UseMaui>true</UseMaui>` |
| La única pantalla del contenido | `src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml`, L2 y L3 | un comentario: «un solo HybridWebView (P3), que se crea en el código» |
| Dónde se crea | `src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml.cs`, L41 | `new HybridWebView { HybridRoot = "hwv", DefaultFile = "index.html" }` |
| El contenido | `src/FrameworkConcept.Content/FrameworkConcept.Content.csproj`, L1 | `Sdk="Microsoft.NET.Sdk.BlazorWebAssembly"` |
| El estado de la pantalla | `src/FrameworkConcept.Content/Pages/Localidades.razor`, L108 | `@code {`: el marcado arriba y el estado abajo, en el mismo archivo |
| MVVM | `git grep` en toda la carpeta | ninguna línea nombra `ObservableObject` ni `BindingContext` (`git grep` sale con 1: no encontró nada) |
| Lo que pide para correrlo | `README.md`, «Qué hace falta» | Docker, la imagen de compilación con el workload de Android que arma el ejemplo, y un dispositivo Android con WebView 94 o mayor |

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio, y la última, la de fin. La cita de «Qué hace falta» se corta en la línea 10, antes de los datos de red del autor.

````text
2026-12-09T10:23:33-03:00
$ git clone -q https://github.com/hdcm-dev/Lab-Documentos.git
[rc=0]

$ git checkout -q 19fa5b9 && git rev-parse HEAD
19fa5b9b4edd788e3c94485f5fa160e2df16af5d
[rc=0]

$ git log -1 --format="%h %ad %s" --date=short -- .
820541c 2026-11-02 FC: semilla regenerada con el contenido del botón visible (1.0.0+dc96101)
[rc=0]

$ ls src
FrameworkConcept.Content
FrameworkConcept.Core
FrameworkConcept.Shell
[rc=0]

$ grep -n 'UseMaui' src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj
30:    <UseMaui>true</UseMaui>
[rc=0]

$ cat -n src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml | sed -n '2,3p'
     2	<!-- La única pantalla que muestra el contenido: un solo HybridWebView (P3), que se crea en el código con la versión
     3	     que decidió el arranque. Arriba, un aviso si hay respuestas en carta muerta (P5). -->
[rc=0]

$ grep -n 'new HybridWebView' src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml.cs
41:        var vista = new HybridWebView { HybridRoot = "hwv", DefaultFile = "index.html" };
[rc=0]

$ sed -n '1p' src/FrameworkConcept.Content/FrameworkConcept.Content.csproj
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
[rc=0]

$ grep -n '@code' src/FrameworkConcept.Content/Pages/Localidades.razor
108:@code {
[rc=0]

$ git grep -n -E 'ObservableObject|BindingContext' -- .
[rc=1]

$ sed -n '/^## Qué hace falta/,/^## /p' README.md | head -n 10
## Qué hace falta

- Docker y conexión a internet la primera vez. No hace falta tener .NET instalado: la imagen de compilación sale de
  la receta versionada `contenedor/Dockerfile` (SDK .NET 10.0.400, workload set 10.0.400.1 con `maui-android`
  10.0.20, JDK 17, SDK de Android, python3 y openssl). `scripts/contenedor.sh` la construye sola si no existe
  (`scripts/imagen.sh`, unos minutos la primera vez) y la etiqueta `fc-demo-build:<huella de la receta>`; si la
  receta cambia, se construye otra.
- Para ver el contenido Blazor: un dispositivo Android con Android System WebView 94 o mayor (P1, condición C-3 del
  ensayo E01). Un emulador con WebView 83 sólo llega a la pantalla «WebView viejo» del contenedor nativo. La integración se
  corrió en un emulador Android 13 x86_64 con WebView 155 (ver «Recorrido en el dispositivo»).
[rc=0]

2026-12-09T10:23:36-03:00
````
