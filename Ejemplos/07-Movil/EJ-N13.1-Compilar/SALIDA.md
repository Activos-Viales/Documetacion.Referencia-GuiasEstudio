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
