# EJ-N13.1 · Compilar sin instalar nada — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Observaciones
6. Salida completa

## 1. Qué se corrió

La app que crea la plantilla de UICascaron, recién generada y sin tocar, compilada dentro del contenedor de compilación del framework: primero el contenido (Blazor WebAssembly) y después el contenedor nativo (.NET MAUI para Android). Es el ejercicio 1 de la guía del framework (`Developer-Guide.md`, «Ejercicio 1 — Compilar sin instalar nada»: `scripts/contenedor.sh dotnet build UICascaron.Demo.SinMaui.slnf -c Release`, «Compilación correcta», 0 advertencias, 0 errores), adaptado: en lugar de la demo del repositorio se compila una app propia, y además del contenido se compila el contenedor nativo.

- **UICascaron:** etiqueta `v0.1.3` (commit `c7b7ff4`) del repo público `UICascaron-Framework/UICascaron`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.3, armados con `Demo/scripts/paquetes.sh` en un feed local (ver §4).
- **Imagen de compilación:** `fc-demo-build:f327f6144f9b`, id `sha256:46289915b34c4cc100063ad91b528d0d3bb1b073f49d1c7b382994e80506704d`. La etiqueta es la huella de la receta: los primeros 12 caracteres del `sha256sum` de `Demo/contenedor/Dockerfile` en `v0.1.3` dan `f327f6144f9b` (`Demo/scripts/imagen.sh`), así que `imagen.sh` no pide otra imagen.
- **Dentro de la imagen:** SDK 10.0.400; workload set 10.0.400.1 con `maui-android` 10.0.20/10.0.100; OpenJDK 17.0.21.1.
- **App:** `guia-movil`, paquete Android `com.uicascaron.guiamovil`, título `guia-movil`, `VersionUICascaron` 0.1.3. El `global.json` de la app pide el SDK 10.0.400 con `latestPatch`. El `global.json` y el `Directory.Packages.props` de la raíz de este repositorio no aplican: la app la genera la plantilla, fuera de él.
- **Recursos del contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-09.

## 2. Resultado, paso por paso

| Paso | Qué pasa |
| --- | --- |
| 1. La plantilla | `dotnet new install` instala «App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)», nombre corto `uicascaron-app` |
| 2. La app | `dotnet new uicascaron-app -n guia-movil` crea `src/guia-movil.Shell` (el contenedor nativo, `TargetFrameworks` = `$(FcDestinos)`, con el paquete `UICascaron.Core`) y `src/guia-movil.Content` (`Microsoft.NET.Sdk.BlazorWebAssembly`, `net10.0`, con el paquete `UICascaron.Content.Kit`), más `scripts/`, `contenedor/Dockerfile`, `versionado/`, `semilla/`, `claves/` y `definiciones/` |
| 3. El contenido | `dotnet build src/guia-movil.Content -c Release`: «Compilación correcta», 0 advertencias, 0 errores, en 25 s. Deja `guia-movil.Content.dll` y la salida de Blazor en `bin/Release/net10.0/wwwroot` |
| 4. El contenedor nativo | `dotnet build src/guia-movil.Shell -c Debug -p:RuntimeIdentifier=android-x64`: «Compilación correcta», 0 advertencias, 0 errores, en 4 min 22 s. Deja `com.uicascaron.guiamovil-Signed.apk` (49.439.236 bytes) en `bin/Debug/net10.0-android/android-x64/` |

En Linux, `FcDestinos` vale `net10.0-android` cuando no se lo da (`src/…Shell/…Shell.csproj`, L29 de la plantilla): por eso el paso 4 no necesita `-f`. El APK de este paso no lleva semilla, claves ni la dirección de un canal: sirve para ver que el contenedor nativo compila, no para instalarlo (eso es `scripts/guion.sh apk`, en EJ-N13.7).

## 3. Las órdenes

### Las órdenes, como las corre el lector

Hace falta .NET 10 en tu máquina (para `dotnet new`) y Docker (para compilar).

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>
dotnet nuget add source https://nuget.pkg.github.com/UICascaron-Framework/index.json \
  --name uicascaron --username "$GITHUB_PACKAGES_USUARIO" --password "$GITHUB_PACKAGES_TOKEN" --store-password-in-clear-text

# 2. La plantilla y la app
dotnet new install UICascaron.Templates::0.1.3
dotnet new uicascaron-app -n guia-movil
cd guia-movil

# 3. El contenido (Blazor WebAssembly), en el contenedor de compilación
scripts/contenedor.sh dotnet build src/guia-movil.Content -c Release

# 4. El contenedor nativo (.NET MAUI, Android x86_64), en el mismo contenedor
scripts/contenedor.sh dotnet build src/guia-movil.Shell -c Debug -p:RuntimeIdentifier=android-x64
```

Lo que tiene que pasar en los pasos 3 y 4: «Compilación correcta», 0 advertencias, 0 errores. La primera vez, `scripts/contenedor.sh` construye la imagen `fc-demo-build:<huella>` desde `contenedor/Dockerfile` (unos minutos) y crea el volumen `fc-nuget` para la caché de NuGet.

### Las órdenes de la corrida

Todo `dotnet` corrió dentro de `fc-demo-build:f327f6144f9b`, con los mismos argumentos que pone `scripts/contenedor.sh` (usuario de quien llama, `HOME=/tmp/home`, `DOTNET_CLI_HOME=/tmp/home`, `NUGET_PACKAGES=/nuget/packages`, sin telemetría), más `XDG_DATA_HOME` en una carpeta propia para la clave de depuración del APK, como hace `scripts/guion.sh apk`. Dentro del contenedor, `/work` es la carpeta `Demo/` del framework en `v0.1.3` y `/app` es una carpeta de trabajo:

```bash
cd /work && bash scripts/paquetes.sh salida/feed                  # feed local con los cuatro paquetes 0.1.3
dotnet new install salida/feed/UICascaron.Templates.0.1.3.nupkg
cd /app && dotnet new uicascaron-app -n guia-movil && cd guia-movil
mkdir -p feed-local && cp /work/salida/feed/*.nupkg feed-local/   # y el nuget.config, como en §4
dotnet build src/guia-movil.Content -c Release
dotnet build src/guia-movil.Shell -c Debug -p:RuntimeIdentifier=android-x64
```

## 4. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** la corrida no usó GitHub Packages ni token. Armó un feed local con `Demo/scripts/paquetes.sh` desde `v0.1.3`, instaló la plantilla desde ese `.nupkg` y, en el `nuget.config` de la app, habilitó las dos líneas comentadas del feed `local` y quitó la fuente `uicascaron` y sus credenciales, que es lo que el propio archivo indica para probar sin publicar (el archivo resultante está en §6). Antes de correr se borraron las carpetas `uicascaron.*/0.1.3` de la caché de NuGet usada, para que la restauración tomara los paquetes recién armados. El paso 1 y el `dotnet new install` del paso 2, tal como los escribe el lector, con token, quedan **SIN VERIFICAR** en esta corrida.
- **Dónde corre `dotnet new`:** en la corrida, dentro del contenedor; el lector lo corre con el .NET de su máquina, porque `scripts/contenedor.sh` llega con la app.
- **La carpeta montada:** `scripts/contenedor.sh` monta la app en `/work`; la corrida la montó en `/app`. Las rutas que muestran los mensajes de compilación cambian (`/app/guia-movil/…` en lugar de `/work/…`); lo demás, no.
- **La caché de NuGet:** la corrida usó una carpeta propia que ya tenía los paquetes de MAUI y de ASP.NET Core; por eso la restauración tardó menos de un segundo. En una máquina limpia, la primera restauración los baja de nuget.org y tarda más (no se midió).
- **La imagen:** ya estaba construida con la misma huella; la construcción de la imagen desde `contenedor/Dockerfile`, que hace `scripts/contenedor.sh` la primera vez, no se corrió: SIN VERIFICAR en esta corrida.

## 5. Observaciones

- **El nombre con guion anda en la 0.1.3.** `scripts/guion.sh` de la app apunta a `src/guia-movil.Content` y `src/guia-movil.Shell` (L91-L92), y el título de la app es `guia-movil`. Con la 0.1.2 el guion apuntaba a `src/guia_movil.*` y `publicar v1` fallaba (EJ-N13.7, `SALIDA.md` §5, H1). Este ejemplo sólo compila: `publicar v1` con este nombre no se corrió acá.
- **El paquete Android sale saneado del nombre:** `guia-movil` da `com.uicascaron.guiamovil` (sin `--prefijo`).
- **`dotnet workload list` avisa** «Se encontró un problema al comprobar las cargas de trabajo» y sugiere `dotnet workload update`, pero lista `maui-android` instalado, y las dos compilaciones terminaron sin advertencias. No se investigó la causa del aviso.

## 6. Salida completa

La salida del guion de la corrida, entera y sin recortes. Cada bloque cierra con una línea `#####` que marca el paso. El paso de los paquetes muestra las últimas líneas de su registro, que tiene cinco en total.

```text
$ dotnet --version
10.0.400
$ dotnet workload list
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
Versión de carga de trabajo: 10.0.400.1
Id. de carga de trabajo instalada      Versión del manifiesto      Origen de la instalación
-------------------------------------------------------------------------------------------
maui-android                           10.0.20/10.0.100            SDK 10.0.400            
Use "dotnet workload search" para buscar cargas de trabajo adicionales para instalar.
$ java -version
openjdk version "17.0.21.1" 2026-11-17

##### VERSIONES: leídas
$ scripts/paquetes.sh salida/feed
salida/feed/UICascaron.Templates.0.1.3.nupkg
salida/feed/UICascaron.Content.Kit.0.1.3.nupkg
salida/feed/UICascaron.Core.0.1.3.nupkg
salida/feed/UICascaron.Templates.0.1.3.nupkg
salida/feed/UICascaron.Tools.0.1.3.nupkg
UICascaron.Content.Kit.0.1.3.nupkg
UICascaron.Core.0.1.3.nupkg
UICascaron.Templates.0.1.3.nupkg
UICascaron.Tools.0.1.3.nupkg

##### PAQUETES: feed local armado desde v0.1.3
$ dotnet new install UICascaron.Templates.0.1.3.nupkg
Se instalarán los siguientes paquetes de plantillas:
   /work/salida/feed/UICascaron.Templates.0.1.3.nupkg

UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline


##### PLANTILLA: instalada
$ dotnet new uicascaron-app -n guia-movil
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.


$ find . -maxdepth 3 -not -path "./src/*/*" | sort
.
./claves
./claves/.gitkeep
./.config
./.config/dotnet-tools.json
./contenedor
./contenedor/Dockerfile
./definiciones
./definiciones/.gitkeep
./Directory.Build.props
./global.json
./nuget.config
./README.md
./scripts
./scripts/contenedor.sh
./scripts/guion.sh
./scripts/imagen.sh
./semilla
./semilla/.gitkeep
./src
./src/guia-movil.Content
./src/guia-movil.Shell
./versionado
./versionado/contenido.json
./versionado/puente.json
./versionado/version-cascaron.props
$ ls src/guia-movil.Shell src/guia-movil.Content
src/guia-movil.Content:
App.razor
declaracion-del-contenido.json
guia-movil.Content.csproj
_Imports.razor
Layout
Pages
Program.cs
wwwroot

src/guia-movil.Shell:
Actualizacion
App.cs
Auth
Bitacora.cs
Bridge
Catalogo
ConfiguracionDelCascaron.cs
Data
FabricaHttp.cs
guia-movil.Shell.csproj
Hosting
MauiProgram.cs
Pages
Platforms
Red
Resources
Sync
$ grep ApplicationTitle/ApplicationId/TargetFrameworks src/guia-movil.Shell/guia-movil.Shell.csproj
30:    <TargetFrameworks>$(FcDestinos)</TargetFrameworks>
37:    <ApplicationTitle>guia-movil</ApplicationTitle>
39:    <ApplicationId>com.uicascaron.guiamovil</ApplicationId>
197:    <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
199:    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="$(VersionEfCore)" />
203:    <PackageReference Include="UICascaron.Core" Version="$(VersionUICascaron)" />
$ grep Sdk/TargetFramework/PackageReference src/guia-movil.Content/guia-movil.Content.csproj
1:<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
14:    <TargetFramework>net10.0</TargetFramework>
82:    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="$(VersionAspNetCore)" />
88:    <PackageReference Include="UICascaron.Content.Kit" Version="$(VersionUICascaron)" />
$ grep VersionUICascaron/FcDestinos Directory.Build.props
42:    <VersionUICascaron>0.1.3</VersionUICascaron>
$ cat global.json
{
  "sdk": {
    "version": "10.0.400",
    "rollForward": "latestPatch"
  }
}
$ grep CONTENIDO/CASCARON scripts/guion.sh
91:CONTENIDO="${FC_CONTENIDO:-src/guia-movil.Content}"
92:CASCARON="${FC_CASCARON:-src/guia-movil.Shell}"

##### NUEVA: app guia-movil creada con dotnet new uicascaron-app (0.1.3)
--- nuget.config (feed local, sin GitHub Packages)
<configuration>
  <packageSources>
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="local" value="feed-local" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
    <packageSource key="local"><package pattern="UICascaron.*" /></packageSource>
  </packageSourceMapping>
</configuration>

##### FEED: nuget.config con el feed local
$ dotnet build src/guia-movil.Content -c Release
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /app/guia-movil/src/guia-movil.Content/guia-movil.Content.csproj (en 517 ms).
  guia-movil.Content -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/guia-movil.Content.dll
  guia-movil.Content (Blazor output) -> /app/guia-movil/src/guia-movil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:25.37

##### CONTENIDO: compilado
$ dotnet build src/guia-movil.Shell -c Debug -p:RuntimeIdentifier=android-x64
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /app/guia-movil/src/guia-movil.Shell/guia-movil.Shell.csproj (en 317 ms).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  guia-movil.Shell -> /app/guia-movil/src/guia-movil.Shell/bin/Debug/net10.0-android/android-x64/guia-movil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:04:21.85
$ ls -l src/guia-movil.Shell/bin/Debug/net10.0-android/android-x64/*.apk
-rw-r--r-- 1 ubuntu ubuntu 49296953 dic  9 17:38 src/guia-movil.Shell/bin/Debug/net10.0-android/android-x64/com.uicascaron.guiamovil.apk
-rw-r--r-- 1 ubuntu ubuntu 49439236 dic  9 17:38 src/guia-movil.Shell/bin/Debug/net10.0-android/android-x64/com.uicascaron.guiamovil-Signed.apk

##### CASCARON: compilado
$ ls ~/.nuget 2>/dev/null; ls /nuget/packages | grep -i uicascaron
/nuget/packages/uicascaron.content.kit/0.1.3
/nuget/packages/uicascaron.core/0.1.3

##### FIN: salida 0
```
