# EJ-N13.1 · Compilar sin instalar nada — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Observaciones
6. Salida completa
7. La app frente al framework: `diff`, `sha1sum` y `RunAOTCompilation`
8. Volver de segundo plano, en un emulador
9. Desde la máquina: la imagen, `dotnet new` con `contenedor.sh` y los guiones de la app (2026-12-10)
10. Con la 0.1.5: el camino del lector sin los rodeos de §9 (2026-12-11)
11. Con la 0.2.0: el camino del lector sin `bash` en la primera llamada, y los dos cortes de la migración (2026-12-18)
12. Corrida con UICascaron 0.5.0: el camino del lector con `@0.5.0` (2026-12-19)
13. Corrida con UICascaron 0.5.1: el camino del lector con `@0.5.1` (2026-12-19)
14. Corrida con UICascaron 0.5.2: el camino del lector con `@0.5.2` (2026-12-19)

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

En Linux, `FcDestinos` vale `net10.0-android` cuando no se lo da (`src/…Shell/…Shell.csproj`, L29 de la plantilla): por eso el paso 4 no necesita `-f`. El APK de este paso no lleva semilla, claves ni la dirección de un canal: sirve para ver que el contenedor nativo compila y, instalado, abre sin contenido (§8); el APK con semilla y claves es el de `scripts/guion.sh apk`, en EJ-N13.7.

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

La salida del guion de la corrida, entera y sin recortes. Cada bloque cierra con una línea `#####` que marca el paso. El paso de los paquetes muestra las últimas líneas de su registro, que tiene cinco en total. Cada línea que empieza con `$` es la orden que corrió el guion, sin los filtros que recortan su salida (`| head`, `| tee` al registro) ni el manejo de errores: en la salida original el guion imprimía un rótulo abreviado en su lugar (por ejemplo, `grep VersionUICascaron/FcDestinos Directory.Build.props`), y los rótulos se reemplazaron por las órdenes el 2026-12-09, sin tocar ninguna línea de salida. El `nuget.config` de la app se editó antes de mostrarlo, como dice §4.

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
$ rm -rf salida/feed && bash scripts/paquetes.sh salida/feed > /app/logs/paquetes.log 2>&1; tail -6 /app/logs/paquetes.log; ls salida/feed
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
$ dotnet new install salida/feed/UICascaron.Templates.0.1.3.nupkg
Se instalarán los siguientes paquetes de plantillas:
   /work/salida/feed/UICascaron.Templates.0.1.3.nupkg

UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline


##### PLANTILLA: instalada
$ dotnet new uicascaron-app -n guia-movil
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.


$ find . -maxdepth 3 -not -path './src/*/*' | sort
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
$ grep -nE 'ApplicationTitle|ApplicationId>|TargetFrameworks|PackageReference' src/guia-movil.Shell/guia-movil.Shell.csproj
30:    <TargetFrameworks>$(FcDestinos)</TargetFrameworks>
37:    <ApplicationTitle>guia-movil</ApplicationTitle>
39:    <ApplicationId>com.uicascaron.guiamovil</ApplicationId>
197:    <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
199:    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="$(VersionEfCore)" />
203:    <PackageReference Include="UICascaron.Core" Version="$(VersionUICascaron)" />
$ grep -nE 'Project Sdk|TargetFramework|PackageReference' src/guia-movil.Content/guia-movil.Content.csproj
1:<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
14:    <TargetFramework>net10.0</TargetFramework>
82:    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="$(VersionAspNetCore)" />
88:    <PackageReference Include="UICascaron.Content.Kit" Version="$(VersionUICascaron)" />
$ grep -nE 'VersionUICascaron|FcDestinos' Directory.Build.props
42:    <VersionUICascaron>0.1.3</VersionUICascaron>
$ cat global.json
{
  "sdk": {
    "version": "10.0.400",
    "rollForward": "latestPatch"
  }
}
$ grep -nE '^(CONTENIDO|CASCARON)=' scripts/guion.sh
91:CONTENIDO="${FC_CONTENIDO:-src/guia-movil.Content}"
92:CASCARON="${FC_CASCARON:-src/guia-movil.Shell}"

##### NUEVA: app guia-movil creada con dotnet new uicascaron-app (0.1.3)
$ sed -n '/<configuration>/,$p' nuget.config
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
$ ls -d /nuget/packages/uicascaron.*/0.1.3
/nuget/packages/uicascaron.content.kit/0.1.3
/nuget/packages/uicascaron.core/0.1.3

##### FIN: salida 0
```

## 7. La app frente al framework: `diff`, `sha1sum` y `RunAOTCompilation`

Tres comprobaciones sobre la app `guia-movil` que dejó la corrida de §6, sin compilar nada: si `MauiProgram.cs` y el manifiesto de Android que genera la plantilla son los mismos archivos que los del framework en `v0.1.3`, y si el proyecto del contenido trae la compilación anticipada (AOT) apagada. Sólo usan `git`, `diff`, `sha1sum` y `grep`; corrieron fuera del contenedor, con git 2.47.3, el 2026-12-09. Los dos archivos de la app no se tocaron después de `dotnet new` (su fecha de modificación es la de la creación de la app).

Las órdenes, como las corre el lector: las dos primeras desde la carpeta del repositorio del framework clonado, y las demás desde la carpeta de la app.

```bash
git show v0.1.3:Demo/src/UICascaron.Shell/MauiProgram.cs > /tmp/framework-MauiProgram.cs
git show v0.1.3:Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml > /tmp/framework-AndroidManifest.xml
diff src/guia-movil.Shell/MauiProgram.cs /tmp/framework-MauiProgram.cs && echo iguales
diff src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml /tmp/framework-AndroidManifest.xml && echo iguales
sha1sum src/guia-movil.Shell/MauiProgram.cs src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml /tmp/framework-MauiProgram.cs /tmp/framework-AndroidManifest.xml
grep -n RunAOTCompilation src/guia-movil.Content/guia-movil.Content.csproj
```

La salida, entera (la línea `rc` es el código de salida de cada orden):

```text
$ git show v0.1.3:Demo/src/UICascaron.Shell/MauiProgram.cs > /tmp/framework-MauiProgram.cs
rc 0
$ git show v0.1.3:Demo/src/UICascaron.Shell/Platforms/Android/AndroidManifest.xml > /tmp/framework-AndroidManifest.xml
rc 0
$ diff src/guia-movil.Shell/MauiProgram.cs /tmp/framework-MauiProgram.cs && echo iguales
iguales
rc 0
$ diff src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml /tmp/framework-AndroidManifest.xml && echo iguales
iguales
rc 0
$ sha1sum src/guia-movil.Shell/MauiProgram.cs src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml /tmp/framework-MauiProgram.cs /tmp/framework-AndroidManifest.xml
79dd1399a2dcba7f2599a2fc51dee0f05bd3aa18  src/guia-movil.Shell/MauiProgram.cs
63884359afe5691198568116d4e44f19615249ad  src/guia-movil.Shell/Platforms/Android/AndroidManifest.xml
79dd1399a2dcba7f2599a2fc51dee0f05bd3aa18  /tmp/framework-MauiProgram.cs
63884359afe5691198568116d4e44f19615249ad  /tmp/framework-AndroidManifest.xml
$ grep -n RunAOTCompilation src/guia-movil.Content/guia-movil.Content.csproj
20:    <RunAOTCompilation>false</RunAOTCompilation>
rc 0
```

- **`MauiProgram.cs` y `AndroidManifest.xml`:** los de la app son los del framework en `v0.1.3`, byte por byte (`diff` sin diferencias y el mismo `sha1sum`). En el repositorio del framework, el manifiesto es el mismo archivo en `e63fe48` y en `v0.1.3` (blob `0fa7936`); `MauiProgram.cs` cambia entre las dos revisiones (blob `61d4822` en `e63fe48`, `03cbf20` en `v0.1.3`).
- **`RunAOTCompilation`:** el proyecto del contenido de la app lo trae en `false`, en la L20, la misma línea que el contenido de la demo del framework en `v0.1.3` (`Demo/src/UICascaron.Content/UICascaron.Content.csproj`, L20).

## 8. Volver de segundo plano, en un emulador

El APK de §2, paso 4, instalado en un emulador de Android: la app se abre, pasa a segundo plano con la tecla de inicio y vuelve. Lo que se busca es la línea `app: reanudada`, que el contenedor nativo escribe en el registro cuando la ventana vuelve a primer plano (`App.cs` de la app, en el evento `Resumed` de la ventana).

- **APK:** `com.uicascaron.guiamovil-Signed.apk` de §2 (49.439.236 bytes, `sha1sum` `764d789d75c92f2eca6bdfe9400380519539366d`), compilado en Debug para `android-x64`. No lleva semilla, claves ni la dirección de un canal (§2): la app abre en la pantalla «No hay contenido para mostrar», y eso basta para ver la vuelta.
- **Emulador:** Android 13 (API 33), `x86_64`, WebView 109.0.5414.123, en un contenedor Docker con aceleración KVM, 3 CPU y 7 GB de memoria; 2026-12-09. `adb` habla con ese emulador.

Las órdenes, como las corre el lector con el APK ya instalado (`adb install -r com.uicascaron.guiamovil-Signed.apk`):

```bash
adb shell am force-stop com.uicascaron.guiamovil
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.uicascaron.guiamovil | tail -1 | tr -d '\r')"
adb shell pidof com.uicascaron.guiamovil
adb shell input keyevent KEYCODE_HOME
adb shell dumpsys activity activities | grep -E 'mResumedActivity|topResumedActivity'
adb shell am start -n "$(adb shell cmd package resolve-activity --brief com.uicascaron.guiamovil | tail -1 | tr -d '\r')"
adb shell pidof com.uicascaron.guiamovil
adb logcat -d -v time -s FC:I
```

En la corrida hubo esperas entre las órdenes: 25 s después de abrir la app, 15 s en segundo plano y 10 s después de volver. El `logcat` se cortó desde la hora del arranque con `-T`, para no mezclar registros anteriores. Las horas del registro son las del emulador, en UTC. La salida completa, sin recortes:

```text
$ adb shell am force-stop com.uicascaron.guiamovil
$ adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.uicascaron.guiamovil | tail -1 | tr -d '\r')"
Starting: Intent { cmp=com.uicascaron.guiamovil/crc64e0ba110cb841d8f3.MainActivity }
Status: ok
Activity: com.uicascaron.guiamovil/crc64e0ba110cb841d8f3.MainActivity
TotalTime: 6455
$ adb shell pidof com.uicascaron.guiamovil
3713
$ adb shell input keyevent KEYCODE_HOME
$ adb shell dumpsys activity activities | grep -E 'mResumedActivity|topResumedActivity'
      topResumedActivity=ActivityRecord{fed41d8 u0 com.google.android.apps.nexuslauncher/.NexusLauncherActivity} t8}
$ adb shell am start -n "$(adb shell cmd package resolve-activity --brief com.uicascaron.guiamovil | tail -1 | tr -d '\r')"
Warning: Activity not started, its current task has been brought to the front
Starting: Intent { cmp=com.uicascaron.guiamovil/crc64e0ba110cb841d8f3.MainActivity }
$ adb shell pidof com.uicascaron.guiamovil
3713
$ adb logcat -d -v time -T '<hora del arranque>' -s FC:I
--------- beginning of main
12-09 23:33:59.298 I/FC      ( 3713): t=3358ms arranque: pantalla visible
12-09 23:34:00.366 I/FC      ( 3713): t=4432ms db: creada /data/user/0/com.uicascaron.guiamovil/files/cascaron.db con esquema 1
12-09 23:34:00.470 I/FC      ( 3713): t=4535ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 23:34:00.757 I/FC      ( 3713): t=4822ms ERROR claves: sin clave pública embebida: FileNotFoundException: claves/publica-demo.pem
12-09 23:34:00.775 I/FC      ( 3713): t=4841ms red: salud falla (HttpRequestException: Connection failure)
12-09 23:34:00.898 I/FC      ( 3713): t=4964ms semilla: el APK no trae semilla (Demo/semilla/ estaba vacía al compilar)
12-09 23:34:00.902 I/FC      ( 3713): t=4967ms arranque: SinContenidoSano 
12-09 23:34:00.955 I/FC      ( 3713): t=5020ms pantalla EstadoTerminal: SinContenidoSano
12-09 23:34:01.059 I/FC      ( 3713): t=5120ms canal: GET dev/puente-1/indice.json
12-09 23:34:02.021 I/FC      ( 3713): t=6087ms red: llamada fallida (canal HttpRequestException)
12-09 23:34:02.024 I/FC      ( 3713): t=6090ms consulta (ArranqueEnFrio): SinRed Ninguno — dev/puente-1/indice.json: Connection failure
12-09 23:34:02.049 I/FC      ( 3713): t=6114ms red: salud falla (HttpRequestException: Connection failure)
12-09 23:34:12.074 I/FC      ( 3713): t=16139ms red: salud falla (HttpRequestException: Connection failure)
12-09 23:34:32.117 I/FC      ( 3713): t=36182ms red: salud falla (HttpRequestException: Connection failure)
12-09 23:34:44.047 I/FC      ( 3713): t=48112ms app: reanudada
12-09 23:34:44.921 I/FC      ( 3713): t=48986ms red: salud falla (HttpRequestException: Connection failure)
```

- **La vuelta:** `app: reanudada` aparece a los 48 s del inicio del proceso, después de la pausa en segundo plano, y el proceso es el mismo antes y después (`pidof` da 3713 las dos veces). No es un arranque en frío: `am start` avisa que la tarea «has been brought to the front». La línea siguiente, `red: salud falla`, llega 0,9 s después, fuera del ritmo de los chequeos anteriores (a los 6, 16 y 36 s): coincide con el chequeo de red que `App.cs` pide al volver (`IMonitorDeRed.Reevaluar()`).
- **Sin consulta al canal al volver:** el registro no muestra una consulta después de `app: reanudada`. Es lo que pide el código de `App.cs`: la consulta en segundo plano corre sólo si hay una versión de contenido activa, y esta app no tiene ninguna.
- **El bloqueo después de 5 minutos no se comprueba acá.** En `SesionDelUsuario.cs` de la app, `AlVolverAlFrente` sale sin hacer nada cuando la app no usa cuenta, y la de este ejemplo no la usa: el bloqueo al volver necesita una sesión con cuenta y el desbloqueo activado.

## 9. Desde la máquina: la imagen, `dotnet new` con `contenedor.sh` y los guiones de la app

### 9.1 Qué se corrió

Lo que §4 deja SIN VERIFICAR, en una máquina sin `dotnet`: la imagen construida desde la receta la primera vez, `dotnet new` corrido con `contenedor.sh` del framework y la app compilada con sus propios guiones. El framework es la carpeta `Demo/` de `v0.1.3` (`c7b7ff4`), exportada en `UICascaron/Demo`; la app se crea en una carpeta vecina, como en las órdenes del lector (`../UICascaron/Demo/scripts/contenedor.sh`).

- **Imagen:** construida desde `contenedor/Dockerfile` sin caché, en 20 min 40 s, 8.754.314.414 B, huella `f327f6144f9b`, la misma de §1 (`SALIDA.md` de EJ-N13.10, §8, tiene la salida de la construcción). Dentro, SDK 10.0.400.
- **Paquetes:** como en §4, sin token: los cuatro paquetes 0.1.3 en un feed local, armados con `scripts/paquetes.sh` desde la máquina.
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`.
- **Recursos de cada contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-10, de 09:13 a 09:26 UTC.

### 9.2 Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| 1. Paquetes, volumen nuevo | `scripts/paquetes.sh salida/feed` | «Access to the path '/nuget/packages' is denied.»: el volumen `fc-nuget` que crea `contenedor.sh` es de `root` (`SALIDA.md` de EJ-N13.10, §8.2) | **1** |
| 2. Paquetes, volumen con el dueño de quien llama | la misma | `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.3 en `salida/feed`, en 24,7 s | 0 |
| 3. `dotnet new install` | `../UICascaron/Demo/scripts/contenedor.sh dotnet new install salida/feed/UICascaron.Templates.0.1.3.nupkg` | «UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas», `uicascaron-app` | 0 |
| 4. `dotnet new uicascaron-app` | `../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «No se encontraron plantillas ni subcomandos que coincidan: "uicascaron-app".» No se creó nada, ni en la carpeta del lector ni en `Demo/` | **103** |
| 5. Los dos en un contenedor | `FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh bash -c '…install… && dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo'` | «La plantilla "App de UICascaron (…)" se creó correctamente.» La app queda en `GuiaMovil/`, en la carpeta del lector | 0 |
| 6. Los guiones de la app | `ls -l scripts/` | `contenedor.sh`, `guion.sh` e `imagen.sh` con `-rw-r--r--`: sin permiso de ejecución, como registra EJ-N13.6 (H1). Se les dio con `chmod +x` | — |
| 7. El contenido | `scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release` | «Compilación correcta», 2 avisos (NU1903, `Microsoft.Extensions.Validation` 10.0.11), 0 errores, en 17 s | 0 |
| 8. `guion.sh` | `claves`, `publicar v1`, `firmar`, `verificar` | Clave `demo-2026`; contenido 1.0.0+local, 49 archivos, zip de 3.804.910 B; índice firmado; «verificar: OK — dev/puente-1, firmado por demo-2026» | 0 |

Lo que muestra la corrida:

1. **`dotnet new install` no sobrevive al contenedor.** `contenedor.sh` corre cada orden en un contenedor que se borra al terminar (`--rm`), con `HOME=/tmp/home` dentro de él. La plantilla queda instalada en ese `HOME` y se pierde con el contenedor: la orden siguiente no la encuentra (paso 4). Instalar y crear tienen que ir en el mismo contenedor.
2. **`contenedor.sh` del framework monta su propia carpeta.** Monta `Demo/` en `/work` y trabaja ahí (`-v "$DEMO":/work -w /work`), sin mirar la carpeta desde donde se lo llama: por eso `salida/feed/…` se lee de `Demo/`, y una app creada sin más iría a parar a `Demo/`. En el paso 5, `FC_DOCKER` monta la carpeta del lector en `/app` y la vuelve la carpeta de trabajo; `-w /app` va después de `-w /work` en la orden de `docker run`, y vale el último.
3. **Con la app creada, los guiones de la app andan desde la máquina:** su `contenedor.sh` monta la app en `/work` (los mensajes nombran `/work/src/GuiaMovil.Content/…`), y `guion.sh` corre `claves`, `publicar`, `firmar` y `verificar` con él.

### 9.3 Las órdenes, como las corre el lector

```bash
# En la carpeta donde está el clon UICascaron (con la etiqueta v0.1.3), sin dotnet en la máquina
mkdir -p lector && cd lector

# 1. La plantilla y la app, en un solo contenedor (la instalación no sobrevive al contenedor)
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh bash -c \
  'dotnet new install UICascaron.Templates::0.1.3 && dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo'
cd GuiaMovil
chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh

# 2. El contenido y el canal, con los guiones de la app
scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
scripts/guion.sh claves
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh verificar
```

Si la primera orden dice «Access to the path '/nuget/packages' is denied», el volumen `fc-nuget` es de `root`: la orden para cambiarle el dueño está en `SALIDA.md` de EJ-N13.10, §8.3. Con el token de GitHub Packages, `dotnet new install UICascaron.Templates::0.1.3` dentro del contenedor necesita además las dos variables del paso 1 de §3, que `contenedor.sh` pasa por nombre: ese camino queda SIN VERIFICAR.

### 9.4 Diferencias entre la corrida y las órdenes del lector

- **La plantilla** se instaló desde el feed local (`/work/salida/feed/UICascaron.Templates.0.1.3.nupkg`), no desde GitHub Packages, y el `nuget.config` de la app se cambió como en §4: el feed `local` habilitado, con los cuatro paquetes copiados en `feed-local/`, y sin la fuente `uicascaron` ni sus credenciales.
- **La imagen, el volumen y los contenedores** se llamaron de otra manera (`FC_IMAGEN`, `FC_NUGET`, `FC_NOMBRE`), y las opciones de recursos y etiquetas fueron por `FC_DOCKER` (en el paso 5, junto con `-v` y `-w`). El volumen nuevo se pasó al usuario de quien llama con la orden de EJ-N13.10, §8.3.
- **Sin el contenedor nativo:** no se compiló el APK.

### 9.5 Salida completa

#### Paso 1: `scripts/paquetes.sh salida/feed`, volumen nuevo

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error : Access to the path '/nuget/packages' is denied. [/work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj]
/usr/share/dotnet/sdk/10.0.400/NuGet.targets(198,5): error :   Permission denied [/work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj]

real	0m17,135s
user	0m0,064s
sys	0m0,022s
rc=1
```

#### Paso 2: `scripts/paquetes.sh salida/feed`

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
/work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
/work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
/work/src/UICascaron.Content.Kit/UICascaron.Content.Kit.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
salida/feed/UICascaron.Templates.0.1.3.nupkg
salida/feed/UICascaron.Content.Kit.0.1.3.nupkg
salida/feed/UICascaron.Core.0.1.3.nupkg
salida/feed/UICascaron.Templates.0.1.3.nupkg
salida/feed/UICascaron.Tools.0.1.3.nupkg

real	0m24,687s
user	0m0,041s
sys	0m0,056s
rc=0
```

#### Paso 3: `dotnet new install`

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
Se instalarán los siguientes paquetes de plantillas:
   /work/salida/feed/UICascaron.Templates.0.1.3.nupkg

UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline


real	0m22,248s
user	0m0,050s
sys	0m0,039s
rc=0
```

#### Paso 4: `dotnet new uicascaron-app`, en otro contenedor

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
No se encontraron plantillas ni subcomandos que coincidan: "uicascaron-app".

Para enumerar las plantillas instaladas similares a “uicascaron-app”, ejecute:
   dotnet new list uicascaron-app
Para buscar las plantillas en NuGet.org, ejecute:
   dotnet new search uicascaron-app


Para obtener más información sobre el código de salida, consulte https://aka.ms/templating-exit-codes#103

real	1m13,225s
user	0m0,044s
sys	0m0,042s
rc=103
```

#### Paso 5: los dos en un contenedor

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
Se instalarán los siguientes paquetes de plantillas:
   /work/salida/feed/UICascaron.Templates.0.1.3.nupkg

UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.



real	0m34,842s
user	0m0,048s
sys	0m0,029s
rc=0
```

#### Paso 6: `ls -l scripts/`

```text
total 52
-rw-r--r-- 1 <usuario> <usuario>  2509 dic 10 06:23 contenedor.sh
-rw-r--r-- 1 <usuario> <usuario> 41802 dic 10 06:23 guion.sh
-rw-r--r-- 1 <usuario> <usuario>   853 dic 10 06:23 imagen.sh
```

#### Paso 7: el contenido

```text
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
  Determinando los proyectos que se van a restaurar...
/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 5,05 s).
/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.

/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
    2 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:16.90

real	0m26,970s
user	0m0,044s
sys	0m0,035s
rc=0
```

#### Paso 8: `scripts/guion.sh claves`

```text
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE8q4L5NWjhrP8PJTM2jxlp5V4zOtyUQj4fJhpdrnsNeUWx0WPvJX8RV1OwaTNH3vTO9gPeOau5d+8RKOCA29rNA==
  huella sha256 del SPKI:   3f99781e9657867186c586fa04f4edbd221ebcc14bf612f8ab2ae8282e75275a

real	0m8,461s
user	0m0,054s
sys	0m0,039s
rc=0
```

#### Paso 8: `scripts/guion.sh publicar v1`

```text

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
  Determinando los proyectos que se van a restaurar...
/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
  Todos los proyectos están actualizados para la restauración.
/work/src/GuiaMovil.Content/GuiaMovil.Content.csproj : warning NU1903: El paquete "Microsoft.Extensions.Validation" 10.0.11 tiene una vulnerabilidad de gravedad alta conocida, https://github.com/advisories/GHSA-rqwp-67g9-2w53
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3804910 B
  sha256: e35a6c2259fc422a91462796f194a801343d65abe094df45b42e8c9b9692cebd
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.

real	0m28,658s
user	0m0,127s
sys	0m0,069s
rc=0
```

#### Paso 8: `scripts/guion.sh firmar`

```text

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-10 09:25Z · expires 2027-01-09 09:25Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []

real	0m12,556s
user	0m0,056s
sys	0m0,028s
rc=0
```

#### Paso 8: `scripts/guion.sh verificar`

```text
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-09, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.

real	0m40,272s
user	0m0,055s
sys	0m0,036s
rc=0
```

## 10. Con la 0.1.5: el camino del lector sin los rodeos de §9

### 10.1 Qué se corrió

Las órdenes de §9.3, con la versión 0.1.5 de UICascaron y sin los rodeos que esa versión quita, en una máquina sin `dotnet`. El framework es la carpeta `Demo/` de la etiqueta `v0.1.5` (`492255b`), exportada en `UICascaron/Demo`; la app se crea en una carpeta vecina, `lector/`.

- **Lo que cambia la 0.1.5 en este camino:** `contenedor.sh` crea sus volúmenes (`fc-nuget` y el nuevo `fc-home`, el `HOME` del contenedor) con el dueño de quien llama y la etiqueta `uicascaron.dueno`; lo que instala `dotnet new install` queda en `fc-home`, así que instalar y crear van en dos llamadas; `guion.sh` da el permiso de ejecución a `contenedor.sh` y a `imagen.sh`; la app trae `.config/dotnet-tools.json` con las herramientas `uicascaron` y `uicascaron-receptor`, y su `index.html` enlaza los tokens de estilo antes de `app.css`.
- **Imagen:** `fc-demo-build:f327f6144f9b`, id `sha256:46289915b34c…`, la de §1. La receta `Demo/contenedor/Dockerfile` de `v0.1.5` da la misma huella (`sha256sum` → `f327f6144f9b`), así que `imagen.sh` no construye nada: la primera construcción está en §9. Dentro, SDK 10.0.400.
- **Paquetes:** como en §4, sin token: `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools`, `UICascaron.Receptor` y `UICascaron.Templates` 0.1.5 en un feed local, armado con `scripts/paquetes.sh salida/feed` desde la máquina (rc 0, 58,6 s, sin avisos).
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`, `VersionUICascaron` 0.1.5, `VersionAspNetCore` 10.0.16.
- **Recursos de cada contenedor:** 2 CPU y 4 GB de memoria.
- **Fecha:** 2026-12-11, de 01:59 a 02:05 UTC.

### 10.2 Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| 1. Los volúmenes | `docker volume inspect` de los dos volúmenes, después de la primera llamada a `contenedor.sh` | Los dos nacen con la etiqueta `uicascaron.dueno` = `1000:1000`, el usuario de quien llama. La primera restauración ya no da «Access to the path '/nuget/packages' is denied» (§9.2, paso 1), sin cambiar el dueño a mano | 0 |
| 2. `dotnet new install` | `contenedor.sh dotnet new install UICascaron.Templates::0.1.5` | «UICascaron.Templates@0.1.5 instaló correctamente las siguientes plantillas», `uicascaron-app` | 0 |
| 3. `dotnet new uicascaron-app`, en otra llamada | `contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «La plantilla "App de UICascaron (…)" se creó correctamente.» La plantilla sigue instalada en la llamada siguiente (con la 0.1.3, rc 103: §9.2, paso 4) | 0 |
| 4. Los guiones, antes de `guion.sh` | `ls -l scripts/`; `scripts/contenedor.sh dotnet --version`; `bash scripts/contenedor.sh dotnet --version` | Los tres con `-rw-r--r--`. La llamada directa: «Permiso denegado». Con `bash`, `contenedor.sh` no puede ejecutar `imagen.sh`: «…/scripts/imagen.sh: Permiso denegado» | **126** y **126** |
| 5. La primera llamada a `guion.sh` | `bash scripts/guion.sh claves` | Clave `demo-2026`. Después, `contenedor.sh` e `imagen.sh` tienen `-rwxr-xr-x`; `guion.sh` sigue con `-rw-r--r--` | 0 |
| 6. Los guiones, después | `scripts/contenedor.sh dotnet --version` | `10.0.400`: ejecuta `imagen.sh`, que encuentra la imagen y no construye nada | 0 |
| 7. Las herramientas | `scripts/contenedor.sh dotnet tool restore` y `dotnet tool list` | `uicascaron.tools` 0.1.5 (comando `uicascaron`) y `uicascaron.receptor` 0.1.5 (comando `uicascaron-receptor`), del manifiesto `/work/.config/dotnet-tools.json` | 0 |
| 8. Los tokens de estilo | `grep -n` en `src/GuiaMovil.Content/wwwroot/index.html` | L17 enlaza `_content/UICascaron.Content.Kit/css/tokens.css`; L18, `css/app.css` | 0 |
| 9. `guion.sh` | `publicar v1`, `firmar`, `verificar` | Contenido 1.0.0+local, 50 archivos, zip de 3.806.097 B; índice firmado; «verificar: OK — dev/puente-1, firmado por demo-2026» | 0 |
| 10. El contenido (`net10.0`) | `scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release` | «Compilación correcta», 0 advertencias, 0 errores | 0 |
| 11. El contenedor nativo (`net10.0-android`) | `scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64` | «Compilación correcta», 0 advertencias, 0 errores, en 1 min 54 s; deja `com.ejemplo.guiamovil-Signed.apk` (49.369.678 B) | 0 |

Lo que muestra la corrida:

1. **Sin los rodeos de §9.** El volumen ya no se cambia de dueño a mano, y la plantilla se instala y se usa en dos llamadas.
2. **Sin `NU1903`.** Con la 0.1.3, el contenido daba dos avisos `NU1903` por `Microsoft.Extensions.Validation` 10.0.11 (§9.5, paso 7). Con la 0.1.5 (ASP.NET Core 10.0.16), el contenido y el contenedor nativo compilan con 0 advertencias, y `publicar v1` no muestra el aviso.
3. **El permiso de los guiones lo da `guion.sh`, no `dotnet new`.** La app recién creada tiene los tres guiones sin permiso de ejecución. Hasta la primera llamada a `bash scripts/guion.sh`, `scripts/contenedor.sh` no corre, ni directo ni con `bash` (rc 126). Por eso las órdenes del lector empiezan por `bash scripts/guion.sh claves`, como el `README.md` de la app.
4. **`ci-local.sh` desde la máquina** con la 0.1.5, sin `NuGetAudit=false`, está en `SALIDA.md` de EJ-N13.10, §9.
5. **El aviso «Se encontró un problema al comprobar las cargas de trabajo»** de §5 salió sólo en la primera llamada, la que creó el volumen del `HOME`. No se investigó la causa.

### 10.3 Las órdenes, como las corre el lector

```bash
# En la carpeta donde está el clon UICascaron (con la etiqueta v0.1.5), sin dotnet en la máquina
mkdir -p lector && cd lector

# 1. La plantilla y la app, en dos llamadas (la instalación queda en el volumen fc-home)
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates::0.1.5
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil

# 2. La primera llamada a guion.sh, con bash: da el permiso a scripts/contenedor.sh y scripts/imagen.sh
bash scripts/guion.sh claves

# 3. Las herramientas locales y los tokens de estilo
scripts/contenedor.sh dotnet tool restore
grep -n 'tokens.css\|app.css' src/GuiaMovil.Content/wwwroot/index.html

# 4. El canal
bash scripts/guion.sh publicar v1
bash scripts/guion.sh firmar
bash scripts/guion.sh verificar

# 5. Las dos piezas
scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64
```

`FC_DOCKER` sigue haciendo falta en las dos primeras órdenes: el `contenedor.sh` del framework monta `Demo/` en `/work` y trabaja ahí si no se le dice otra cosa (§9.2). Con el token de GitHub Packages, `dotnet new install` necesita las dos variables del paso 1 de §3: ese camino sigue SIN VERIFICAR.

### 10.4 Diferencias entre la corrida y las órdenes del lector

- **La plantilla** se instaló desde el feed local: `dotnet new install UICascaron.Templates::0.1.5 --add-source /work/salida/feed`. El `nuget.config` de la app se cambió como en §4 (el feed `local` habilitado, con los cinco paquetes 0.1.5 copiados en `feed-local/`, y sin la fuente `uicascaron` ni sus credenciales) antes de `dotnet tool restore`.
- **Los volúmenes y los contenedores** se llamaron de otra manera (`FC_NUGET`, `FC_HOME`, `FC_NOMBRE`), y las opciones de recursos y etiquetas fueron por `FC_DOCKER`, junto con `-v` y `-w` en las dos primeras órdenes. Los volúmenes los creó la llamada de `scripts/paquetes.sh`, la primera a `contenedor.sh`. `FC_IMAGEN` no se usó en ninguna orden del lector: `imagen.sh` dio la imagen existente.
- **Las llamadas del paso 4 y del paso 6 de §10.2** no son del lector: muestran el permiso antes y después de `guion.sh`. Cada orden corrió dentro de `time`, que suma las líneas `real`, `user` y `sys`.
- **`dotnet new install`** avisa que `::` está en desuso y propone `UICascaron.Templates@0.1.5`. La orden con `::` anda.
- **Sin APK de `guion.sh apk` ni `servir`:** el APK del paso 11 es el del contenedor nativo, sin semilla, como en §2.

### 10.5 Salida completa

`<tmp>` es la carpeta de trabajo de la corrida, `<usuario>` el dueño de los archivos y `<volumen>` cada volumen de la corrida.

#### Los volúmenes: `docker volume inspect -f '{{.Name}} {{json .Labels}}'`

```text
<volumen> {"uicascaron.dueno":"1000:1000"}
<volumen> {"uicascaron.dueno":"1000:1000"}
```

#### `dotnet new install`

```text
2026-12-11T02:00:33Z
El separador de dos puntos "::" está en desuso en favor del símbolo de "@" para separar el paquete de la versión en la nueva instalación de dotnet. En su caso, esto significa UICascaron.Templates@0.1.5 en lugar de UICascaron.Templates::0.1.5.
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.1.5

UICascaron.Templates@0.1.5 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline


real	0m3,894s
user	0m0,105s
sys	0m0,114s
rc=0
```

#### `dotnet new uicascaron-app`, en otra llamada

```text
2026-12-11T02:00:43Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.


real	0m3,826s
user	0m0,120s
sys	0m0,085s
rc=0
```

#### Los guiones antes de `guion.sh`

```text
2026-12-11T02:00:55Z
$ ls -l scripts/
total 56
-rw-r--r-- 1 <usuario> <usuario>  4753 dic 10 23:00 contenedor.sh
-rw-r--r-- 1 <usuario> <usuario> 42437 dic 10 23:00 guion.sh
-rw-r--r-- 1 <usuario> <usuario>   853 dic 10 23:00 imagen.sh
$ scripts/contenedor.sh dotnet --version
/bin/bash: línea 1: scripts/contenedor.sh: Permiso denegado
rc=126
$ bash scripts/contenedor.sh dotnet --version
scripts/contenedor.sh: línea 36: <tmp>/lector/GuiaMovil/scripts/imagen.sh: Permiso denegado
rc=126
```

#### La primera llamada a `guion.sh` y los guiones después

```text
2026-12-11T02:01:11Z
$ bash scripts/guion.sh claves
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEial6jh+tBVU+WZxEishDlbqTApix1ItBACpPgjRU+3H8xCd1KyGsGPP5immV6bVc5K+iCuLxqlqvujZnhaityQ==
  huella sha256 del SPKI:   a9fe8e48fcbdcdac42dffd4da0699d0f7d52ee3f0a6a12c5f6ebc0e48a1dbb20
rc=0
$ ls -l scripts/
total 56
-rwxr-xr-x 1 <usuario> <usuario>  4753 dic 10 23:00 contenedor.sh
-rw-r--r-- 1 <usuario> <usuario> 42437 dic 10 23:00 guion.sh
-rwxr-xr-x 1 <usuario> <usuario>   853 dic 10 23:00 imagen.sh
$ scripts/contenedor.sh dotnet --version
10.0.400
rc=0
```

#### Las herramientas y los tokens de estilo

```text
2026-12-11T02:01:27Z
$ scripts/contenedor.sh dotnet tool restore
Se restauró la herramienta "uicascaron.tools" (versión "0.1.5"). Comandos disponibles: uicascaron
Se restauró la herramienta "uicascaron.receptor" (versión "0.1.5"). Comandos disponibles: uicascaron-receptor

Restauración realizada correctamente.
rc=0
$ scripts/contenedor.sh dotnet tool list
Id. del paquete          Versión      Comandos                 Manifiesto                     
----------------------------------------------------------------------------------------------
uicascaron.tools         0.1.5        uicascaron               /work/.config/dotnet-tools.json
uicascaron.receptor      0.1.5        uicascaron-receptor      /work/.config/dotnet-tools.json
rc=0
$ grep -n "tokens.css\|app.css" src/GuiaMovil.Content/wwwroot/index.html
17:    <link rel="stylesheet" href="_content/UICascaron.Content.Kit/css/tokens.css" />
18:    <link rel="stylesheet" href="css/app.css" />
rc=0
```

#### `guion.sh publicar v1`, `firmar` y `verificar`

```text
2026-12-11T02:01:38Z
$ bash scripts/guion.sh publicar v1

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 5,66 s).
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 50 (9846839 B sin comprimir), zip: 3806097 B
  sha256: 6e6fb75e6b99bacec81f1add302f8bfd71c0cb9521670d76664f0f0b5539d35b
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.

real	0m28,296s
user	0m0,236s
sys	0m0,194s
rc=0
2026-12-11T02:02:07Z
$ bash scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-11 02:02Z · expires 2027-01-10 02:02Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []

real	0m4,611s
user	0m0,111s
sys	0m0,086s
rc=0
2026-12-11T02:02:11Z
$ bash scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-10, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.

real	0m10,064s
user	0m0,088s
sys	0m0,104s
rc=0
```

#### El contenido

```text
2026-12-11T02:02:27Z
$ scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:04.16

real	0m15,507s
user	0m0,097s
sys	0m0,096s
rc=0
```

#### El contenedor nativo

```text
2026-12-11T02:02:47Z
$ scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 15,03 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:54.35

real	2m14,358s
user	0m0,102s
sys	0m0,112s
rc=0
$ ls -l src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/*.apk
-rw-r--r-- 1 <usuario> <usuario> 49226637 dic 10 23:04 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil.apk
-rw-r--r-- 1 <usuario> <usuario> 49369678 dic 10 23:04 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
```

## 11. Con la 0.2.0: el camino del lector sin `bash` en la primera llamada, y los dos cortes de la migración

### 11.1 Qué se corrió

Las órdenes de §10.3 con la versión 0.2.0 de UICascaron, sin el rodeo que esa versión quita, en una máquina sin `dotnet`; y, en la misma app, las dos órdenes que la 0.2.0 corta a quien viene de la 0.1.5 con el ingreso de ensayo. El framework es `Demo/` de la etiqueta `v0.2.0` (`252f9ca`), exportada en `UICascaron/Demo`; la app, en `lector/`.

- **Lo que cambia la 0.2.0 en este camino:** la plantilla trae una acción posterior que da el permiso de ejecución a `scripts/*.sh` al crear la app (R-0020, `template.json`, `postActions`; no corre en Windows); el canal va a la carpeta `puente-2` (puente 2.0.0) y el contenido declara `compatibleConPuente` `>=2.0.0 <3.0.0` y `auth.session` como `requires`; `FC_OIDC_EMISOR` y `-p:FcModoDeIngreso` ya no existen (ADR-0002).
- **Imagen:** `fc-demo-build:f327f6144f9b` (id `sha256:46289915b34c…`). La receta de `v0.2.0` da la misma huella: `imagen.sh` no construye nada. Dentro, SDK 10.0.400.
- **Paquetes:** sin token, `UICascaron.Core`, `.Content.Kit`, `.Tools`, `.Receptor` y `.Templates` 0.2.0 en un feed local armado con `scripts/paquetes.sh salida/feed` desde la máquina (rc 0, 21 s). GitHub Packages: SIN VERIFICAR.
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`, `VersionUICascaron` 0.2.0, `VersionAspNetCore` 10.0.16.
- **Recursos de cada contenedor:** 2 CPU y 4 GB. **Fecha:** 2026-12-18, de 16:02 a 16:06 UTC.

### 11.2 Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| 1. `dotnet new install` | `contenedor.sh dotnet new install UICascaron.Templates::0.2.0` | «UICascaron.Templates@0.2.0 instaló correctamente…» | 0 |
| 2. `dotnet new uicascaron-app` | `contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «…se creó correctamente.» y «Procesando acciones posteriores a la creación...» | 0 |
| 3. Los guiones | `ls -l scripts/` | Los tres con `-rwxr-xr-x` recién creada la app (con la 0.1.5, `-rw-r--r--`: §10.2, paso 4) | 0 |
| 4. Las claves, directo | `scripts/guion.sh claves` | Clave `demo-2026`, sin `bash` delante | 0 |
| 5. Herramientas y tokens | `dotnet tool restore`; `grep` | `uicascaron.tools` y `uicascaron.receptor` 0.2.0; `tokens.css` en L17, `app.css` en L18 | 0 |
| 6. El canal | `publicar v1`, `firmar`, `verificar` | 53 archivos, zip de 3.863.919 B; «verificar: OK — dev/puente-2, firmado por demo-2026» | 0 |
| 7. Las dos piezas | `dotnet build` del contenido y del contenedor nativo | 0 advertencias y 0 errores en las dos; `com.ejemplo.guiamovil-Signed.apk` (49.377.870 B) en 1 min 14 s | 0 |
| 8. Corte 1 | `FC_OIDC_EMISOR=… scripts/guion.sh verificar` | «guion: FC_OIDC_EMISOR ya no existe (ADR-0002)…» | **2** |
| 9. Corte 2 | `dotnet build` del contenedor nativo con `-p:FcModoDeIngreso=Oidc` | `IngresoDelCascaron.targets(26,5): error : FcModoDeIngreso ya no existe (ADR-0002)…` | **1** |

Lo que muestra la corrida:

1. **El permiso lo da `dotnet new`.** La primera llamada ya no necesita `bash`: `scripts/guion.sh claves` corre directo.
2. **El canal es el del puente 2.** La carpeta es `dev/puente-2` y `publicar` imprime el rango nuevo y `auth.session` como requerido. Aparece el aviso «aviso P12: optional «camera.capture» no está en el catálogo de este cascarón», el mismo que con la 0.1.5 (§10) y la 0.1.3 (§9).
3. **Los dos cortes dicen qué usar:** `FC_INGRESO=Api` o `FC_INGRESO=Oidc` con `FC_OIDC_AUTORIDAD`, y `-p:FcIngreso=Api` u `Oidc`. El ingreso con `Api`, corrido, está en EJ-N13.9.

### 11.3 Las órdenes, como las corre el lector

```bash
# En la carpeta donde está el clon UICascaron (con la etiqueta v0.2.0), sin dotnet en la máquina
mkdir -p lector && cd lector

# 1. La plantilla y la app, en dos llamadas (la instalación queda en el volumen fc-home)
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates::0.2.0
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil
ls -l scripts/                     # los tres con x: dotnet new ya dio el permiso

# 2. Las claves, las herramientas locales y los tokens de estilo
scripts/guion.sh claves
scripts/contenedor.sh dotnet tool restore
grep -n 'tokens.css\|app.css' src/GuiaMovil.Content/wwwroot/index.html

# 3. El canal (carpeta dev/puente-2)
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh verificar

# 4. Las dos piezas
scripts/contenedor.sh dotnet build src/GuiaMovil.Content -c Release
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64

# 5. Si venís de la 0.1.5 con el ingreso de ensayo: las dos formas viejas cortan
FC_OIDC_EMISOR=https://receptor.example.net/realms/demo scripts/guion.sh verificar     # sale con 2
scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64 -p:FcModoDeIngreso=Oidc   # sale con 1
```

### 11.4 El rodeo que la 0.2.0 quita

| Rodeo de §10.3 | Evidencia con la 0.2.0 |
| --- | --- |
| `bash scripts/guion.sh claves` como primera llamada, para dar el permiso a `contenedor.sh` e `imagen.sh` (§10.2, pasos 4 y 5) | `ls -l scripts/` recién creada la app da `-rwxr-xr-x` en los tres, y `scripts/guion.sh claves` sale con 0 (§11.6) |

Siguen: `FC_DOCKER` con `-v` y `-w` en las dos primeras órdenes, y `dotnet new install` y `dotnet new` en dos llamadas.

### 11.5 Diferencias entre la corrida y las órdenes del lector

- **La plantilla** se instaló desde el feed local (`--add-source /work/salida/feed`), y el `nuget.config` de la app se cambió como en §10.4 (feed `local` con los cinco paquetes 0.2.0 en `feed-local/`, sin la fuente `uicascaron` ni sus credenciales) después de `ls -l` y antes de `guion.sh claves`.
- **Volúmenes, contenedores y recursos** con otros nombres (`FC_NUGET`, `FC_HOME`, `FC_NOMBRE`) y las opciones de recursos y etiquetas por `FC_DOCKER`.
- **El emisor del corte 1** es `receptor.example.net`, un nombre que no resuelve: el guion corta antes de usarlo.

### 11.6 Salida completa

`<usuario>` es el dueño de los archivos y del grupo. Del corte 2 van sólo las líneas de error y el cierre (el mensaje sale dos veces y la ruta del proyecto se corta en el original).

```text
##### 1. dotnet new install · 2026-12-18T16:02:30Z
El separador de dos puntos "::" está en desuso en favor del símbolo de "@" para separar el paquete de la versión en la nueva instalación de dotnet. En su caso, esto significa UICascaron.Templates@0.2.0 en lugar de UICascaron.Templates::0.2.0.
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.2.0

UICascaron.Templates@0.2.0 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

rc=0
##### 2. dotnet new uicascaron-app · 2026-12-18T16:02:31Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### 3. ls -l scripts/ · 2026-12-18T16:02:33Z
total 60
-rwxr-xr-x 1 <usuario> <usuario>  4850 dic 18 13:02 contenedor.sh
-rwxr-xr-x 1 <usuario> <usuario> 45120 dic 18 13:02 guion.sh
-rwxr-xr-x 1 <usuario> <usuario>   853 dic 18 13:02 imagen.sh
rc=0
##### feed: nuget.config y feed-local · 2026-12-18T16:02:33Z
rc=0
##### 4. scripts/guion.sh claves · 2026-12-18T16:02:33Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEkb0nPzcDHRRX33Q7Gc08I8fDQrQ+2eLgVdlj5o4mu4PAIRCoaJwRkLm6VnZaFyEjwPMMrnMCzrbqetmaFM0Oow==
  huella sha256 del SPKI:   dff3470409064800b4b972825368bc9d2a6c18a5e787ee6f9c267e21106a6624
rc=0
##### 5. scripts/contenedor.sh dotnet tool restore · 2026-12-18T16:02:34Z
Se restauró la herramienta "uicascaron.tools" (versión "0.2.0"). Comandos disponibles: uicascaron
Se restauró la herramienta "uicascaron.receptor" (versión "0.2.0"). Comandos disponibles: uicascaron-receptor

Restauración realizada correctamente.
rc=0
##### grep tokens · 2026-12-18T16:02:35Z
17:    <link rel="stylesheet" href="_content/UICascaron.Content.Kit/css/tokens.css" />
18:    <link rel="stylesheet" href="css/app.css" />
rc=0
##### 6. publicar v1 · 2026-12-18T16:02:35Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 4,22 s).
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 53 (9979081 B sin comprimir), zip: 3863919 B
  sha256: c7a33e09b0262c0bd340e7eb15001963fa7161a9a66d2763baa81b4db1b85631
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
rc=0
##### 7. firmar · 2026-12-18T16:02:48Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-18 16:02Z · expires 2027-01-17 16:02Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 8. verificar · 2026-12-18T16:02:50Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-17, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 9. build Content · 2026-12-18T16:02:51Z
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:02.39
rc=0
##### 10. build Shell · 2026-12-18T16:02:54Z
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 12,63 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:14.02
rc=0 (75 s)
##### apk · 2026-12-18T16:04:09Z
com.ejemplo.guiamovil-Signed.apk 49377870
##### fin · 2026-12-18T16:04:09Z
##### FC_OIDC_EMISOR · 2026-12-18T16:06:12Z
guion: FC_OIDC_EMISOR ya no existe (ADR-0002): usá FC_INGRESO=Api (receptor con cuentas) o FC_INGRESO=Oidc con FC_OIDC_AUTORIDAD
rc=2
##### -p:FcModoDeIngreso · 2026-12-18T16:06:12Z
/work/src/GuiaMovil.Shell/IngresoDelCascaron.targets(26,5): error : FcModoDeIngreso ya no existe (ADR-0002). El modo sale de FcIngreso: Formulario → -p:FcIngreso=Api (con -p:FcApiUrl, por defecto FcReceptorUrl); Navegador → -p:FcIngreso=Oidc con -p:FcOidcAutoridad. [/work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj::TargetFramework=net10.0-android]
ERROR al compilar.
    0 Advertencia(s)
    1 Errores
rc=1
```

## 12. Corrida con UICascaron 0.5.0: el camino del lector con `@0.5.0` (2026-12-19)

### 12.1 Qué se corrió

Las órdenes de §11.3 con la etiqueta `v0.5.0` (`e91bd96`), en una máquina sin `dotnet`, con la plantilla instalada como `UICascaron.Templates@0.5.0`.

- **Imagen:** `fc-demo-build:f327f6144f9b` (id `sha256:46289915b34c…`): la receta `Demo/contenedor/Dockerfile` de `v0.5.0` da la misma huella. Dentro, SDK 10.0.400.
- **Paquetes:** sin token, `UICascaron.Core`, `.Content.Kit`, `.Tools`, `.Receptor` y `.Templates` 0.5.0 en un feed local armado con `scripts/paquetes.sh salida/feed` desde la máquina (rc 0, 22 s). GitHub Packages: SIN VERIFICAR.
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`. **Recursos de cada contenedor:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 12:18 a 12:21 UTC.

### 12.2 Resultado, paso por paso

| Paso | Orden | Qué pasa con la 0.5.0 | Salida |
| --- | --- | --- | --- |
| 1. `dotnet new install` | `contenedor.sh dotnet new install UICascaron.Templates@0.5.0` | «UICascaron.Templates@0.5.0 instaló correctamente…», sin el aviso del separador `::` | 0 |
| 2. La app | `contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «…se creó correctamente.» | 0 |
| 3. Los guiones | `ls -l scripts/` | Los tres con `-rwxr-xr-x`; `guion.sh` pasa de 45.120 B a 51.037 B | 0 |
| 4 y 5. Claves y herramientas | `guion.sh claves`; `dotnet tool restore` | `uicascaron.tools` y `uicascaron.receptor` 0.5.0 | 0 |
| Los tokens | `grep` en `index.html` | `tokens.css` en L21 y `app.css` en L22 (con la 0.2.0, L17 y L18) | 0 |
| 6. El canal | `publicar v1`, `firmar`, `verificar` | 54 archivos (53 con la 0.2.0), zip de 3.891.517 B; **sin el aviso P12 de `camera.capture`**; «verificar: OK — dev/puente-2…» | 0 |
| 7. Las dos piezas | `dotnet build` del contenido y del contenedor nativo | 0 advertencias y 0 errores; `com.ejemplo.guiamovil-Signed.apk` (49.410.638 B) en 86 s | 0 |
| 8. Corte 1 | `FC_OIDC_EMISOR=… scripts/guion.sh verificar` | El mismo mensaje que con la 0.2.0 | **2** |
| 9. Corte 2 | `-p:FcModoDeIngreso=Oidc` | El mismo error, ahora en `IngresoDelCascaron.targets(42,5)` (antes `(26,5)`) | **1** |
| El desbloqueo | `grep FcDesbloqueo` en `IngresoDelCascaron.targets` | L29: `Ninguno` por defecto («no se ofrece y auth.enableUnlock contesta -32002») | 0 |

Lo que cambia frente a §11:

1. **El aviso P12 ya no sale.** Con la 0.2.0, `publicar v1` imprimía «aviso P12: optional «camera.capture» no está en el catálogo de este cascarón»; con la 0.5.0 el catálogo del cascarón trae `camera.capture` y `publicar` sólo lista la capacidad entre las `optional`.
2. **La plantilla se instala con `@`.** `UICascaron.Templates@0.5.0` evita el aviso de desuso de `::`.
3. **El desbloqueo no se ofrece por defecto** (`FcDesbloqueo=Ninguno`); `-p:FcDesbloqueo=Sistema` lo hace obligatorio.

### 12.3 Las órdenes, como las corre el lector

Las de §11.3 con dos cambios: el clon en la etiqueta `v0.5.0` y la versión de la plantilla con `@`:

```bash
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.0
```

El resto, sin cambios.

### 12.4 Diferencias entre la corrida y las órdenes del lector

Las de §11.5: la plantilla desde el feed local (`--add-source /work/salida/feed`), el `nuget.config` de la app con el feed `local` y sin la fuente `uicascaron` ni sus credenciales, y volúmenes, contenedores y recursos con otros nombres por `FC_NUGET`, `FC_HOME`, `FC_NOMBRE` y `FC_DOCKER`. De `publicar v1` se quitaron las líneas de `dotnet publish` sobre el recorte y `wasm-tools`, iguales a §11.6. Del corte 2 van las líneas de error y el cierre.

### 12.5 Salida completa

`<usuario>` es el dueño de los archivos y del grupo.

```text
##### 1. dotnet new install · 2026-12-19T12:18:44Z
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.5.0

UICascaron.Templates@0.5.0 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

rc=0
##### 2. dotnet new uicascaron-app · 2026-12-19T12:18:45Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### 3. ls -l scripts/ · 2026-12-19T12:18:47Z
total 64
-rwxr-xr-x 1 <usuario> <usuario>  4880 dic 19 09:18 contenedor.sh
-rwxr-xr-x 1 <usuario> <usuario> 51037 dic 19 09:18 guion.sh
-rwxr-xr-x 1 <usuario> <usuario>   853 dic 19 09:18 imagen.sh
rc=0
##### feed: nuget.config y feed-local · 2026-12-19T12:19:02Z
rc=0
##### 4. scripts/guion.sh claves · 2026-12-19T12:19:02Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEQm53TamN53HnkdF57R5SK5aQOPXOiqbOKVKqyJmqkpjpWoNB1fRwNO6HF/+MF7gs0RkrZ+eLo51qUtT3CqXa0g==
  huella sha256 del SPKI:   6177d800527cb8219695b73c54bda11605e2531c765ccff997f57316b5f422eb
rc=0
##### 5. scripts/contenedor.sh dotnet tool restore · 2026-12-19T12:19:03Z
Se restauró la herramienta "uicascaron.tools" (versión "0.5.0"). Comandos disponibles: uicascaron
Se restauró la herramienta "uicascaron.receptor" (versión "0.5.0"). Comandos disponibles: uicascaron-receptor

Restauración realizada correctamente.
rc=0
##### grep tokens · 2026-12-19T12:19:04Z
6:    <!-- viewport-fit=cover: la vista llena la pantalla del teléfono; los rellenos con env(safe-area-inset-*) de app.css
21:    <link rel="stylesheet" href="_content/UICascaron.Content.Kit/css/tokens.css" />
22:    <link rel="stylesheet" href="css/app.css" />
rc=0
##### 6. publicar v1 · 2026-12-19T12:19:04Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 3,25 s).
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 54 (10053887 B sin comprimir), zip: 3891517 B
  sha256: 9b3b3991c76c4853548dd865dad48fa5248bc4116fadf458f8c7fd1146f47522
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
rc=0
##### 7. firmar · 2026-12-19T12:19:17Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-19 12:19Z · expires 2027-01-18 12:19Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 8. verificar · 2026-12-19T12:19:18Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 9. build Content · 2026-12-19T12:19:19Z
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:02.67
rc=0
##### 10. build Shell · 2026-12-19T12:19:23Z
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 14,67 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:25.11
rc=0 (86 s)
##### apk · 2026-12-19T12:20:49Z
com.ejemplo.guiamovil-Signed.apk 49410638
##### fin · 2026-12-19T12:20:49Z
##### FC_OIDC_EMISOR · 2026-12-19T12:21:00Z
guion: FC_OIDC_EMISOR ya no existe (ADR-0002): usá FC_INGRESO=Api (receptor con cuentas) o FC_INGRESO=Oidc con FC_OIDC_AUTORIDAD
rc=2
##### -p:FcModoDeIngreso · 2026-12-19T12:21:00Z
    0 Advertencia(s)
    1 Errores
ERROR al compilar.
/work/src/GuiaMovil.Shell/IngresoDelCascaron.targets(42,5): error : FcModoDeIngreso ya no existe (ADR-0002). El modo sale de FcIngreso: Formulario → -p:FcIngreso=Api (con -p:FcApiUrl, por defecto FcReceptorUrl); Navegador → -p:FcIngreso=Oidc con -p:FcOidcAutoridad. [/work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj::TargetFramework=net10.0-android]
rc=1
##### grep FcDesbloqueo · 2026-12-19T12:21:02Z
14:    -p:FcDesbloqueo=Ninguno  sin desbloqueo (por defecto): no se ofrece y auth.enableUnlock contesta -32002
15:    -p:FcDesbloqueo=Sistema  desbloqueo obligatorio con la seguridad del teléfono, con cuenta o sin ella. Si el
29:    <FcDesbloqueo Condition="'$(FcDesbloqueo)' == ''">Ninguno</FcDesbloqueo>
36:    <_FcPermiteCopia Condition="'$(FcDesbloqueo)' == 'Sistema'">false</_FcPermiteCopia>
```

## 13. Corrida con UICascaron 0.5.1: el camino del lector con `@0.5.1` (2026-12-19)

### 13.1 Qué se corrió

Las órdenes de §11.3 con la etiqueta `v0.5.1` (`60bacf4`), en una máquina sin `dotnet`, con la plantilla instalada como `UICascaron.Templates@0.5.1`.

- **Imagen:** `fc-demo-build:f327f6144f9b`, la misma de §12: `Demo/contenedor/Dockerfile` no cambia entre `v0.5.0` y `v0.5.1`. Dentro, SDK 10.0.400.
- **Paquetes:** sin token, `UICascaron.Core`, `.Content.Kit`, `.Tools`, `.Receptor` y `.Templates` 0.5.1 en un feed local armado con `scripts/paquetes.sh salida/feed` (rc 0, 19 s). GitHub Packages: SIN VERIFICAR.
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`, generada de cero. **Recursos de cada contenedor:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 12:41 a 12:43 UTC.

### 13.2 Resultado, paso por paso

| Paso | Orden | Qué pasa con la 0.5.1 | Salida |
| --- | --- | --- | --- |
| 1. `dotnet new install` | `contenedor.sh dotnet new install UICascaron.Templates@0.5.1` | «UICascaron.Templates@0.5.1 instaló correctamente…» | 0 |
| 2. La app | `contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «…se creó correctamente.» | 0 |
| 3. Los guiones | `ls -l scripts/` | Los tres de §12 con `-rwxr-xr-x` y, nuevo, `tokens.py` (14.063 B, `-rw-r--r--`) | 0 |
| 4 y 5. Claves y herramientas | `guion.sh claves`; `dotnet tool restore` | `uicascaron.tools` y `uicascaron.receptor` 0.5.1 | 0 |
| Los tokens | `grep` en `index.html` | `tokens.css` en L21 y `app.css` en L22, como en §12 | 0 |
| 6. El canal | `publicar v1`, `firmar`, `verificar` | 54 archivos, zip de 3.892.458 B; «verificar: OK — dev/puente-2…» | 0 |
| 7. Las dos piezas | `dotnet build` del contenido y del contenedor nativo | 0 advertencias y 0 errores; `com.ejemplo.guiamovil-Signed.apk` (49.410.638 B) en 74 s | 0 |
| La barra nativa | `grep HasNavigationBar\|ToolbarItem` en `ContenidoPage.xaml` | L10: `NavigationPage.HasNavigationBar="False"`; ningún `ToolbarItem` | 0 |
| Las versiones | `versionado/version-cascaron.props` y `versionado/puente.json` | `ApplicationDisplayVersion` 2.3.0, `ApplicationVersion` 5; puente `"version": "2.3.0"` | 0 |

Los dos cortes de la migración (pasos 8 y 9 de §12) no se repitieron: entre `v0.5.0` y `v0.5.1` no cambian `guion.sh` ni `IngresoDelCascaron.targets`.

### 13.3 Las órdenes, como las corre el lector

Las de §12.3, con el clon en la etiqueta `v0.5.1` y la plantilla en la misma versión:

```bash
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.1
```

El resto, sin cambios. Para ver lo nuevo:

```bash
grep -n 'HasNavigationBar\|ToolbarItem' src/GuiaMovil.Shell/Pages/ContenidoPage.xaml
grep -n 'ApplicationVersion' versionado/version-cascaron.props
grep '"version"' versionado/puente.json
```

### 13.4 Diferencias con la corrida de la 0.5.0

1. **La página del contenido no tiene barra nativa:** `ContenidoPage.xaml` declara `NavigationPage.HasNavigationBar="False"` y ya no tiene el `ToolbarItem` «Diagnóstico». Diagnóstico se abre desde la primera opción del menú ⋮ del contenido (`data-testid="menu-diagnostico"` en `Layout/MainLayout.razor`), que llama a `diagnostics.open`.
2. **El cascarón pasa a 2.3.0** (`ApplicationVersion` 5, antes 4) y **el puente a 2.3.0** (antes 2.2.0).
3. **La plantilla copia `scripts/tokens.py`**, que usa `<UICascaronEstilo>`.
4. **Sin cambio:** el APK pesa lo mismo que en §12 (49.410.638 B), y el canal publica 54 archivos (el zip pasa de 3.891.517 B a 3.892.458 B).

Una app generada con la 0.5.0 no toma esto sola: lo cambia a mano según la sección «0.5.1» de `wiki/Instalar-los-paquetes.md`. Este ejemplo genera la app de cero, así que lo toma solo.

### 13.5 Diferencias entre la corrida y las órdenes del lector

Las de §12.4. Al final se agregaron los tres `grep` de §13.3 y `ls -l scripts/tokens.py`.

### 13.6 Salida completa

`<usuario>` es el dueño de los archivos y del grupo.

```text
##### 1. dotnet new install · 2026-12-19T12:41:31Z
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.5.1

UICascaron.Templates@0.5.1 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

rc=0
##### 2. dotnet new uicascaron-app · 2026-12-19T12:41:33Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### 3. ls -l scripts/ · 2026-12-19T12:41:34Z
total 80
-rwxr-xr-x 1 <usuario> <usuario>  4880 dic 19 09:41 contenedor.sh
-rwxr-xr-x 1 <usuario> <usuario> 51037 dic 19 09:41 guion.sh
-rwxr-xr-x 1 <usuario> <usuario>   853 dic 19 09:41 imagen.sh
-rw-r--r-- 1 <usuario> <usuario> 14063 dic 19 09:41 tokens.py
rc=0
##### feed: nuget.config y feed-local · 2026-12-19T12:41:34Z
rc=0
##### 4. scripts/guion.sh claves · 2026-12-19T12:41:34Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEF8w4lydGeRp2i7vRHNjpESYWmUK31AW2sozP/8edcyONKBXSPNJuYzENaK4uzGGYW/bK1sfI6hnKOGBwqnZwoQ==
  huella sha256 del SPKI:   7195683622b126d5aedbe540c55ce42f7addf772f5c709cf7e86fb1b15a9d06f
rc=0
##### 5. scripts/contenedor.sh dotnet tool restore · 2026-12-19T12:41:35Z
Se restauró la herramienta "uicascaron.tools" (versión "0.5.1"). Comandos disponibles: uicascaron
Se restauró la herramienta "uicascaron.receptor" (versión "0.5.1"). Comandos disponibles: uicascaron-receptor

Restauración realizada correctamente.
rc=0
##### grep tokens · 2026-12-19T12:41:36Z
6:    <!-- viewport-fit=cover: la vista llena la pantalla del teléfono; los rellenos con env(safe-area-inset-*) de app.css
21:    <link rel="stylesheet" href="_content/UICascaron.Content.Kit/css/tokens.css" />
22:    <link rel="stylesheet" href="css/app.css" />
rc=0
##### 6. publicar v1 · 2026-12-19T12:41:36Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 2,64 s).
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 54 (10055935 B sin comprimir), zip: 3892458 B
  sha256: f3baf006cc16d190b70f50b672a1f2358a53409040a556979538a7a783504830
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
rc=0
##### 7. firmar · 2026-12-19T12:41:49Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-19 12:41Z · expires 2027-01-18 12:41Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 8. verificar · 2026-12-19T12:41:50Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 9. build Content · 2026-12-19T12:41:51Z
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:02.63
rc=0
##### 10. build Shell · 2026-12-19T12:41:54Z
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 12,44 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:12.90
rc=0 (74 s)
##### apk · 2026-12-19T12:43:08Z
com.ejemplo.guiamovil-Signed.apk 49410638
##### comprobaciones 0.5.1 · 2026-12-19T12:43:08Z
10:             NavigationPage.HasNavigationBar="False">
rc grep barra=0
0
./versionado/version-cascaron.props:2:     ApplicationDisplayVersion: MAYOR.MENOR.PARCHE sin sufijo. ApplicationVersion: entero monótono
./versionado/version-cascaron.props:6:    <ApplicationDisplayVersion>2.3.0</ApplicationDisplayVersion>
./versionado/version-cascaron.props:7:    <ApplicationVersion>5</ApplicationVersion>
./versionado/puente.json:  "version": "2.3.0",
-rw-r--r-- 1 <usuario> <usuario> 14063 dic 19 09:41 scripts/tokens.py
##### fin · 2026-12-19T12:43:08Z
```

## 14. Corrida con UICascaron 0.5.2: el camino del lector con `@0.5.2` (2026-12-19)

### 14.1 Qué se corrió

Las órdenes de §11.3 con la etiqueta `v0.5.2` (`0d3c710`; la etiqueta es anotada, `d81a017…`), en una máquina sin `dotnet`, con la plantilla instalada como `UICascaron.Templates@0.5.2`.

- **Imagen:** `fc-demo-build:f327f6144f9b`, la misma de §12 y §13: `Demo/contenedor/Dockerfile` no cambia entre `v0.5.1` y `v0.5.2`. Dentro, SDK 10.0.400.
- **Paquetes:** sin token, `UICascaron.Core`, `.Content.Kit`, `.Tools`, `.Receptor` y `.Templates` 0.5.2 en un feed local armado con `scripts/paquetes.sh salida/feed` (rc 0, 27 s). GitHub Packages: SIN VERIFICAR.
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`, generada de cero. **Recursos de cada contenedor:** 2 CPU y 4 GB. **Fecha:** 2026-12-19, de 13:14 a 13:17 UTC.

### 14.2 Resultado, paso por paso

| Paso | Orden | Qué pasa con la 0.5.2 | Salida |
| --- | --- | --- | --- |
| 1. `dotnet new install` | `contenedor.sh dotnet new install UICascaron.Templates@0.5.2` | «UICascaron.Templates@0.5.2 instaló correctamente…» | 0 |
| 2. La app | `contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «…se creó correctamente.» | 0 |
| 3. Los guiones | `ls -l scripts/` | Los cuatro de §13, con los mismos tamaños | 0 |
| 4 y 5. Claves y herramientas | `guion.sh claves`; `dotnet tool restore` | `uicascaron.tools` y `uicascaron.receptor` 0.5.2 | 0 |
| 6. El canal | `publicar v1`, `firmar`, `verificar` | 54 archivos, zip de 3.893.759 B; «verificar: OK — dev/puente-2…» | 0 |
| 7. Las dos piezas | `dotnet build` del contenido y del contenedor nativo | 0 advertencias y 0 errores; `com.ejemplo.guiamovil-Signed.apk` (49.490.746 B) en 96 s | 0 |
| Las versiones | `version-cascaron.props` y `puente.json` | `ApplicationDisplayVersion` 2.4.0, `ApplicationVersion` 6; puente `"version": "2.3.0"` | 0 |
| Las pantallas propias | `grep StaticResource Cascaron` | Estado terminal 8 usos, WebView viejo 12, Desbloqueo 8, Diagnóstico 1; `HasNavigationBar="False"` en Arranque, Estado terminal, WebView viejo y Desbloqueo | 0 |
| Splash e ícono | csproj, `MainActivity.cs`, `AndroidManifest.xml` | `MauiSplashScreen` y `MauiImage` con `emblema.svg`, `MauiIcon` con `icono.svg`; tema `Maui.SplashTheme`; `icon` y `roundIcon` `@mipmap/icono` | 0 |
| La navegación | `grep` en `MainLayout.razor` y `app.css` | `app.css` L234: `#app .fc-nav:not(:has(> :nth-child(2))) { display: none; }`; comentario en `MainLayout.razor` L124 | 0 |

Las pantallas, `Estilo/Componentes.xaml` y `app.css` de la app son las de `Demo/` de la etiqueta, cambiando `GuiaMovil` por `UICascaron` (`diff` sin diferencias).

### 14.3 Las órdenes, como las corre el lector

Las de §12.3, con el clon en la etiqueta `v0.5.2` y la plantilla en la misma versión:

```bash
FC_DOCKER="-v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.2
```

El resto, sin cambios. Para ver lo nuevo:

```bash
grep -n 'ApplicationVersion' versionado/version-cascaron.props
grep '"version"' versionado/puente.json
grep -c 'StaticResource Cascaron' src/GuiaMovil.Shell/Pages/*.xaml src/GuiaMovil.Shell/Auth/DesbloqueoPage.xaml
grep -n 'MauiSplashScreen\|MauiIcon\|MauiImage' src/GuiaMovil.Shell/GuiaMovil.Shell.csproj
grep -n 'nth-child(2)' src/GuiaMovil.Content/wwwroot/css/app.css
```

### 14.4 Diferencias con la corrida de la 0.5.1

1. **El cascarón pasa a 2.4.0** (`ApplicationVersion` 6, antes 5). **El puente sigue en 2.3.0.**
2. **Pantallas propias con los estilos `Cascaron*`** de `Estilo/Componentes.xaml`, nuevo, que `App.cs` suma después de los tokens. Estado terminal, WebView viejo y Desbloqueo no tienen barra nativa.
3. **Splash e ícono:** `Resources/Splash/emblema.svg` y `Resources/AppIcon/icono.svg`; `EstiloDelCascaron.targets` les pone el `Primario` de los tokens (target `UICascaronColorDeMarca`).
4. **La navegación con menos de dos destinos no se dibuja:** la app recién generada trae sólo Inicio, así que no hay barra inferior.
5. **El APK pesa 80.108 B más** (49.490.746 B, antes 49.410.638 B) y la compilación del contenedor nativo tarda 96 s (antes 74 s). El canal sigue en 54 archivos (zip de 3.892.458 B a 3.893.759 B).

Una app generada con la 0.5.1 no toma esto sola: lo copia según la sección «0.5.2» de `wiki/Instalar-los-paquetes.md`. Este ejemplo genera la app de cero, así que lo toma solo.

### 14.5 Diferencias entre la corrida y las órdenes del lector

Las de §12.4. Las comprobaciones de §14.3 se corrieron como un bucle que imprime, por pantalla, cuántos estilos `Cascaron*` distintos nombra, cuántas veces usa `StaticResource Cascaron` y su `HasNavigationBar`, y se sumaron `ls` de `Estilo/` y `Resources/` y los `grep` de `App.cs`, `MainActivity.cs`, `AndroidManifest.xml` y `EstiloDelCascaron.targets`.

### 14.6 Salida completa

`<usuario>` es el dueño de los archivos y del grupo.

```text
##### 1. dotnet new install · 2026-12-19T13:14:30Z
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.5.2

UICascaron.Templates@0.5.2 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline

rc=0
##### 2. dotnet new uicascaron-app · 2026-12-19T13:14:40Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.

Procesando acciones posteriores a la creación...


rc=0
##### 3. ls -l scripts/ · 2026-12-19T13:14:42Z
total 80
-rwxr-xr-x 1 <usuario> <usuario>  4880 dic 19 10:14 contenedor.sh
-rwxr-xr-x 1 <usuario> <usuario> 51037 dic 19 10:14 guion.sh
-rwxr-xr-x 1 <usuario> <usuario>   853 dic 19 10:14 imagen.sh
-rw-r--r-- 1 <usuario> <usuario> 14063 dic 19 10:14 tokens.py
rc=0
##### feed: nuget.config y feed-local · 2026-12-19T13:14:53Z
rc=0
##### 4. scripts/guion.sh claves · 2026-12-19T13:14:53Z
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE0y4C3QccGpyUX03pSWrDkOcYzoUH+b7owMl/yd3Xo33cqNWkwlnL2kJ01VPnky87/5aA7lBq3+E71k6K/ZbrMg==
  huella sha256 del SPKI:   6b64fab31727c7b1c82ce3a49c0293fc5b8cef7bc360903cddd198aabc849c6f
rc=0
##### 5. scripts/contenedor.sh dotnet tool restore · 2026-12-19T13:14:57Z
Se restauró la herramienta "uicascaron.tools" (versión "0.5.2"). Comandos disponibles: uicascaron
Se restauró la herramienta "uicascaron.receptor" (versión "0.5.2"). Comandos disponibles: uicascaron-receptor

Restauración realizada correctamente.
rc=0
##### grep tokens · 2026-12-19T13:14:58Z
6:    <!-- viewport-fit=cover: la vista llena la pantalla del teléfono; los rellenos con env(safe-area-inset-*) de app.css
21:    <link rel="stylesheet" href="_content/UICascaron.Content.Kit/css/tokens.css" />
22:    <link rel="stylesheet" href="css/app.css" />
rc=0
##### 6. publicar v1 · 2026-12-19T13:14:58Z

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 5 s).
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.0.0/
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-2/paquetes/contenido-1.0.0.zip
  archivos: 54 (10061076 B sin comprimir), zip: 3893759 B
  sha256: f1191e5638b0b1c40234751f6b6d9982ec50192b642315dcf0b27bc61f7698a6
  compatibleConPuente: >=2.0.0 <3.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: [auth.session >=2.0.0 <3.0.0]  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
rc=0
##### 7. firmar · 2026-12-19T13:15:25Z

== firmar: índice de dev/puente-2 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-2/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-19 13:15Z · expires 2027-01-18 13:15Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
rc=0
##### 8. verificar · 2026-12-19T13:15:28Z
verificar: OK — dev/puente-2, firmado por demo-2026, vence el 2027-01-18, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
rc=0
##### 9. build Content · 2026-12-19T13:15:31Z
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:00:02.82
rc=0
##### 10. build Shell · 2026-12-19T13:15:35Z
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 17,32 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:32.58
rc=0 (96 s)
##### apk · 2026-12-19T13:17:11Z
com.ejemplo.guiamovil-Signed.apk 49490746
##### comprobaciones 0.5.2 · 2026-12-19T13:17:22Z
6:    <ApplicationDisplayVersion>2.4.0</ApplicationDisplayVersion>
7:    <ApplicationVersion>6</ApplicationVersion>
  "version": "2.3.0",
src/GuiaMovil.Shell/Estilo/:
Componentes.xaml
Componentes.xaml.cs
EstiloDelCascaron.targets
Tokens.xaml
Tokens.xaml.cs

src/GuiaMovil.Shell/Resources/AppIcon:
icono.svg

src/GuiaMovil.Shell/Resources/Splash:
emblema.svg
25:        if (!Resources.MergedDictionaries.OfType<Estilo.Componentes>().Any()) Resources.MergedDictionaries.Add(new Estilo.Componentes());
ArranquePage.xaml: Cascaron* 1 estilos, 0 usos, barra=HasNavigationBar="False"
EstadoTerminalPage.xaml: Cascaron* 8 estilos, 8 usos, barra=HasNavigationBar="False"
WebViewViejoPage.xaml: Cascaron* 7 estilos, 12 usos, barra=HasNavigationBar="False"
DiagnosticoPage.xaml: Cascaron* 4 estilos, 1 usos, barra=
DesbloqueoPage.xaml: Cascaron* 9 estilos, 8 usos, barra=HasNavigationBar="False"
182:       tokens y se lo pone a los dos). El arranque (splash) lo arma MAUI desde MauiSplashScreen; en Android 12 o posterior
186:    <MauiSplashScreen Include="Resources/Splash/emblema.svg" BaseSize="128,128" />
187:    <MauiIcon Include="Resources/AppIcon/icono.svg" ForegroundFile="Resources/Splash/emblema.svg" ForegroundScale="0.65" />
188:    <MauiImage Include="Resources/Splash/emblema.svg" BaseSize="128,128" />
8:// Maui.SplashTheme muestra el arranque de MauiSplashScreen (en Android 12 o posterior, la SplashScreen del sistema) y
10:[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
android:icon="@mipmap/icono"
android:roundIcon="@mipmap/icono_round"
32:  <Target Name="UICascaronColorDeMarca" BeforeTargets="ResizetizeCollectItems" DependsOnTargets="UICascaronEstiloDelCascaron">
36:      <_UICascaronColorDeMarca>$([System.Text.RegularExpressions.Regex]::Match($([System.IO.File]::ReadAllText('$(_UICascaronTokensVigentes)')), 'x:Key="Primario"&gt;(#[0-9A-Fa-f]{6})&lt;').Groups[1].Value)</_UICascaronColorDeMarca>
124:@* Con menos de dos NavLink la barra no se dibuja ni reserva lugar (app.css): una app recién generada trae sólo Inicio. *@
161:/* Navegación inferior: de tres a cinco destinos con ícono y texto (con menos de dos no se dibuja: ver más abajo). La
189:#app:has(.fc-puerta__tarjeta) {
194:#app:has(.fc-puerta__tarjeta) .fc-nav,
195:#app:has(.fc-puerta__tarjeta) .fc-menu,
196:#app:has(.fc-puerta__tarjeta) .fc-cabecera__emblema,
```
