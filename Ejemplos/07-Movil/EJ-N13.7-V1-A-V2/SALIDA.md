# EJ-N13.7 · V1 a V2: el contenido nuevo llega por el canal — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. Diferencias entre la corrida y las órdenes del lector
5. Hallazgos (para UICascaron)
6. Salida (con extractos en 6.1 y 6.3)
7. Corrida con la plantilla 0.1.3: de v1 a v2 y la vuelta atrás
8. Corrida con la plantilla 0.1.5: sin el rodeo
9. Corrida en un teléfono con UICascaron 0.5.3

## 1. Qué se corrió

La app que crea la plantilla de UICascaron, con su contenido v1 dentro del APK (la semilla), recibe por el canal una versión 2 del contenido, firmada, y pasa de v1 a v2 sin reinstalar nada. Es el ejercicio 9 de la guía del framework (`Developer-Guide.md`, «El recorrido v1 → v2 en un dispositivo»), adaptado a la app de la plantilla: la plantilla no trae la variante v2 de la PoC, así que la versión 2 es un cambio a mano en `Inicio.razor`.

- **UICascaron:** etiqueta `v0.1.2` (commit `fc9615f`) del repo público `UICascaron-Framework/UICascaron`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.2, armados con `Demo/scripts/paquetes.sh` en un feed local (ver «Diferencias»).
- **SDK y compilación:** la imagen de compilación del framework, `fc-demo-build:f327f6144f9b` (receta `Demo/contenedor/Dockerfile` de `v0.1.2`: `mcr.microsoft.com/dotnet/sdk:10.0.400-noble`, workload set 10.0.400.1 con maui-android 10.0.20, JDK 17, plataformas Android 35 y 36). `global.json` de la app: SDK 10.0.400 con `latestPatch`. El `global.json` y el `Directory.Packages.props` de la raíz de este repositorio no aplican: la app la genera la plantilla fuera de él.
- **Emulador:** imagen de contenedor `android-emu:local`; Android 13, API 33, x86_64 (`google/sdk_gphone64_x86_64/emu64x:13/TE1A.240213.009`), 4 GB, pantalla 540×1200, WebView `com.google.android.webview` 109.0.5414.123 (la app pide 94 o más).
- **App:** `GuiaMovil`, paquete `com.ejemplo.guiamovil`, cascarón 1.0.0 (build 1), puente 1.4.0. APK de Debug, `android-x64`, 53.166.976 bytes.
- **Fecha:** 2026-12-09.

## 2. Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Primer arranque | Se activa la semilla: «activada la semilla 1.0.0+local», «ContenidoListo 1.0.0+local», «red: EnLinea» y «puente Listo(1.0.0+local)». La pantalla dice «Contenido 1.0.0+local» y «En línea» | `capturas/1-v1.png` |
| 2. Se publica v2 | Se agrega a `Inicio.razor` la línea de la novedad y se corre `publicar v2`, `firmar` y `verificar`: el índice ofrece `[1.0.0+local, 1.1.0+local]` y la verificación da OK | (salida del paso 2) |
| 3. Segundo arranque: llega v2 | Sigue mostrando 1.0.0. La app consulta el canal, baja `contenido-1.1.0.zip` y anota «contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío». Bajar no es aplicar | `capturas/2-llega-v2-sigue-v1.png` |
| 3b. Diagnóstico | La pantalla «Diagnóstico» del cascarón, en «Actualizador»: «current / previous: 1.0.0+local / —» y «En staging: 1.1.0+local» | `capturas/3-v2-en-staging.png` |
| 4. Tercer arranque | «actualizador: activada 1.1.0+local (desde staging)», «puente Listo(1.1.0+local)» y «consulta (ArranqueEnFrio): AlDia». La pantalla dice «Contenido 1.1.0+local» y muestra la novedad | `capturas/4-v2.png` |

Después del paso 4, la versión anterior queda guardada para volver atrás, según el diseño del actualizador. En esta corrida, la de la `v0.1.2`, «current / previous» después del cambio no se capturó; la corrida con la `v0.1.3` lo muestra: «current / previous: 1.1.0+local / 1.0.0+local» (§7, `capturas/0.1.3-2-v2-current-previous.png`).

## 3. Las órdenes

### Las órdenes, como las corre el lector

Hace falta Docker, `adb` y un emulador Android (API 33, x86_64) que llegue a tu máquina por un nombre. `<HOST>` es ese nombre; en Android va el nombre completo, porque Android no aplica dominios de búsqueda.

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La app, con la plantilla 0.1.2. El nombre, sin guion (ver «Hallazgos»)
dotnet new install UICascaron.Templates::0.1.2
dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil

# 3. Claves, contenido v1, índice firmado, semilla y verificación
scripts/guion.sh claves
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh semilla
scripts/guion.sh verificar

# 4. Certificado de demostración y APK para el emulador
HOST=<HOST>
FC_TLS_DNS=$HOST scripts/guion.sh tls --forzar
FC_RID=android-x64 FC_URL_CANAL=https://$HOST:8099 scripts/guion.sh apk

# 5. El receptor didáctico: está en el repositorio del framework, no en la app
git clone --branch v0.1.2 https://github.com/UICascaron-Framework/UICascaron.git ../UICascaron
( cd ../UICascaron/Demo && scripts/contenedor.sh dotnet build tools/UICascaron.Receptor -c Release )
docker run -d --rm --name receptor-guiamovil -u "$(id -u):$(id -g)" -e HOME=/tmp/home \
  -e ASPNETCORE_Kestrel__Certificates__Default__Path=/app/claves/tls/receptor.crt \
  -e ASPNETCORE_Kestrel__Certificates__Default__KeyPath=/app/claves/tls/receptor.key \
  -v "$PWD/../UICascaron/Demo":/work:ro -v "$PWD":/app -w /app -p 8099:8099 \
  "$(../UICascaron/Demo/scripts/imagen.sh)" \
  dotnet /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll \
  --urls https://0.0.0.0:8099 --canal salida/canal --datos salida/receptor --referencias referencias

# 6. Instalar y abrir
adb install -r src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"
```

Si el emulador no resuelve nombres (`adb shell getprop net.dns1` vacío), prendé y apagá el modo avión: `adb shell cmd connectivity airplane-mode enable` y después `disable`.

**El cambio de la versión 2.** En `src/GuiaMovil.Content/Pages/Inicio.razor`, antes de `<section class="fc-tarjeta">`, se agrega:

```razor
<p class="fc-novedad" data-testid="novedad-v2"><strong>Novedad de la versión 2:</strong> esta línea llegó por el canal, firmada, sin pasar por la tienda.</p>
```

y se publica, con el receptor encendido:

```bash
scripts/guion.sh publicar v2     # la versión 2 es «el menor siguiente» de versionado/contenido.json: 1.1.0
scripts/guion.sh firmar
scripts/guion.sh verificar
```

Cada arranque, en frío:

```bash
adb shell am force-stop com.ejemplo.guiamovil
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"
sleep 45
adb exec-out screencap -p > captura.png
adb logcat -d -v time | grep -E 'I/FC|FC-MARCA|AndroidRuntime'
```

## 4. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** la corrida no usó GitHub Packages ni token. Armó un feed local con `scripts/paquetes.sh` desde `v0.1.2` y en el `nuget.config` de la app habilitó las dos líneas comentadas del feed `local` y quitó la fuente `uicascaron` y sus credenciales (lo que el propio archivo indica para probar sin publicar). Los pasos 1 y 2 tal como los escribe el lector, con token, quedan **SIN VERIFICAR** en esta corrida.
- **Dónde corre .NET:** todo `dotnet` corrió dentro de `fc-demo-build`, con la app montada; `scripts/guion.sh` se llamó con `C=env` porque ya estaba dentro del contenedor. Para el lector, `dotnet new` necesita .NET 10 en su máquina, o correrlo con `../UICascaron/Demo/scripts/contenedor.sh`.
- **El APK:** la corrida llamó a `dotnet build` con las mismas propiedades que arma `guion.sh apk` (`-p:RuntimeIdentifier=android-x64 -p:AndroidPackageFormat=apk -p:FcCanal=dev -p:FcCanalUrl=https://<HOST>:<puerto>`).
- **El puerto:** la corrida usó otro puerto en lugar del 8099; da lo mismo mientras el APK, el certificado y el receptor usen el mismo.
- **adb:** la corrida usó el `adb` del contenedor del emulador (`docker exec <emulador> adb …`); el lector usa el suyo.
- **Lo tapado:** en las salidas, el nombre del servidor va como `<HOST>`. Las líneas `source: https://<ip>/…` del registro son el origen local del WebView dentro del teléfono.

## 5. Hallazgos (para UICascaron)

- **H1. Con guion en el nombre, el guion de la app no encuentra sus proyectos.** `dotnet new uicascaron-app -n guia-movil --prefijo com.ejemplo` crea `src/guia-movil.Content` y `src/guia-movil.Shell` (y el paquete `com.ejemplo.guiamovil`, bien saneado), pero `scripts/guion.sh` queda con `CONTENIDO="${FC_CONTENIDO:-src/guia_movil.Content}"` y `CASCARON="${FC_CASCARON:-src/guia_movil.Shell}"`. `scripts/guion.sh publicar v1` falla:
  ```
  == publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  MSBUILD : error MSB1009: El archivo de proyecto no existe.
  Modificador: src/guia_movil.Content
  ```
  Por eso la app se llama `GuiaMovil`. Otra salida, sin probar: definir `FC_CONTENIDO` y `FC_CASCARON`.
- **H2. La barra del cascarón dice «UICascaron»**, no el nombre de la app (texto de la barra: «UICascaron · contenido 1.1.0+local»; en pantalla, «UICasc…»).
- **H3. `guion.sh servir` no anda en la app de plantilla:** compila `tools/UICascaron.Receptor`, que la app no trae (lectura del guion, no se corrió). Por eso el paso 5 usa el receptor del repositorio del framework.
- **H4. Con la plantilla 0.1.3, `publicar sin-listo` avisa «Listo» igual.** Ver §7.5: falla conocida de la 0.1.3, que se corrige en la 0.1.4; mientras tanto, el rodeo de §7.3.
- **La 0.1.2 pasó por el emulador:** la app de la plantilla 0.1.2 arrancó, llegó a «Listo» y a «En línea». La receta de UICascaron decía que hasta ahora sólo la 0.1.1 había pasado por él.

## 6. Salida (con extractos en 6.1 y 6.3)

### 6.1 Build: paquetes, app, canal v1 y APK

> **Extracto, no salida completa.** Cada paso de esta sección pasó por `tail`, `head` o `grep` al correr, y la compilación del receptor no se muestra. Los registros completos no se guardaron. Lo que sigue es lo que se vio de cada paso.

```text
UICascaron.Content.Kit.0.1.2.nupkg UICascaron.Core.0.1.2.nupkg UICascaron.Templates.0.1.2.nupkg UICascaron.Tools.0.1.2.nupkg 
##### PAQUETES: feed local armado desde v0.1.2

##### RECEPTOR: compilado
   /work/salida/feed/UICascaron.Templates.0.1.2.nupkg
UICascaron.Templates@0.1.2 instaló correctamente las siguientes plantillas:
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.


.
./claves
./claves/.gitkeep
./.config
./.config/dotnet-tools.json
./contenedor
./contenedor/Dockerfile
./contenedor/Dockerfile/uicascaron-app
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
./src/GuiaMovil.Content
./src/GuiaMovil.Shell
./versionado
./versionado/contenido.json
./versionado/puente.json
./versionado/version-cascaron.props

##### NUEVA: app GuiaMovil creada con dotnet new uicascaron-app --prefijo com.ejemplo
    <ApplicationId>com.ejemplo.guiamovil</ApplicationId>
--- nuget.config (feed local, sin GitHub Packages)
<?xml version="1.0" encoding="utf-8"?>
<!--
  De dónde salen los paquetes de UICascaron. Mientras el framework esté en 0.x se publican en GitHub Packages, que
  pide un token con «read:packages» también para paquetes públicos: guardalo en la variable GITHUB_PACKAGES_TOKEN y tu
  usuario de GitHub en GITHUB_PACKAGES_USUARIO (nunca en este archivo). scripts/contenedor.sh las pasa al contenedor.
  Para probar un cambio del framework sin publicarlo, agregá el feed local que arma scripts/paquetes.sh del framework.
-->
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
$ scripts/guion.sh claves
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEBfulbzE99//53nmum07MdSRr3n4qKBnnb35vZKQxgvejqSlyOg+yKHWg/Rqii+Ih41rBIIresos1jJpowM/x6w==
  huella sha256 del SPKI:   ac4a601b08450a9bf78af3b2e296d62b432aba2d6debd736fe422dc443d5e0a7
$ scripts/guion.sh publicar v1
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3804811 B
  sha256: de5eb28bdc0f9fdc693dc39c3bef4b9338c55419a36b13ee466dbbc21c024358
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-09 05:19Z · expires 2027-01-08 05:19Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh semilla

== semilla: salida/canal/dev/puente-1 → semilla/
semilla/.gitkeep
semilla/indice.json
semilla/indice.json.sig
semilla/paquetes/contenido-1.0.0.zip
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### CANAL: v1 publicada, índice firmado, semilla y verificación
$ FC_TLS_DNS=... scripts/guion.sh tls --forzar
subject=CN = receptor-didactico
X509v3 Subject Alternative Name: 
    DNS:localhost, IP Address:127.0.0.1, DNS:<host-corto>, DNS:<HOST>
notAfter=Jan  8 05:19:23 2027 GMT
  Recompilá el APK («apk») para que lleve esta CA.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:05.69
-rw-r--r-- 1 ubuntu ubuntu 53166976 dic  9 05:20 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk

##### APK: compilado
salida 0
```

### 6.2 Primer arranque (v1)

```text
12-09 05:21:02.564 I/FC      ( 6652): t=2010ms arranque: pantalla visible
12-09 05:21:02.925 I/FC      ( 6652): t=2376ms db: creada /data/user/0/com.ejemplo.guiamovil/files/cascaron.db con esquema 1
12-09 05:21:02.959 I/FC      ( 6652): t=2410ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:21:03.238 I/FC      ( 6652): t=2689ms claves: demo-2026 cargada
12-09 05:21:03.427 I/FC      ( 6652): t=2878ms semilla: contenido 1.0.0+local, 0 definición(es)
12-09 05:21:04.425 I/FC      ( 6652): t=3876ms red: salud ok (HTTP 200)
12-09 05:21:04.441 I/FC      ( 6652): t=3891ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:21:04.441 I/FC      ( 6652): t=3892ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:21:15.635 I/FC      ( 6652): t=15085ms actualizador: activada la semilla 1.0.0+local
12-09 05:21:15.648 I/FC      ( 6652): t=15098ms arranque: ContenidoListo 1.0.0+local
12-09 05:21:23.940 I/FC      ( 6652): t=23391ms contenido: hybridwebview agregado (1.0.0+local)
12-09 05:21:37.723 I/FC      ( 6652): t=37174ms servidor: req#1 GET /index.html
12-09 05:21:37.855 I/FC      ( 6652): t=37306ms contenido: el WebView no pidió el contenido a los 10 s (¿la app no llegó al frente? pantalla apagada o bloqueada)
12-09 05:21:37.856 I/FC      ( 6652): t=37307ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 05:21:37.911 I/FC      ( 6652): t=37362ms canal: GET dev/puente-1/indice.json
12-09 05:21:37.973 I/FC      ( 6652): t=37424ms canal: GET dev/puente-1/indice.json.sig
12-09 05:21:38.074 I/FC      ( 6652): t=37525ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.0.0+local)
12-09 05:21:38.101 I/FC      ( 6652): t=37552ms servidor: req#3 GET /css/app.css
12-09 05:21:38.117 I/FC      ( 6652): t=37568ms servidor: req#4 GET /_content/UICascaron.Content.Kit/js/puente.js
12-09 05:21:38.124 I/FC      ( 6652): t=37575ms servidor: req#5 GET /_framework/blazor.webassembly.js
12-09 05:21:38.156 I/FC      ( 6652): t=37607ms servidor: req#6 GET /_framework/dotnet.js
12-09 05:21:38.161 I/FC      ( 6652): t=37611ms contenido: carga iniciada (1.0.0+local)
12-09 05:21:38.176 I/FC      ( 6652): t=37627ms servidor: req#7 GET /favicon.ico → sin manejar
12-09 05:21:38.185 I/FC      ( 6652): t=37636ms servidor: req#9 GET /_framework/dotnet.native.js
12-09 05:21:38.187 I/FC      ( 6652): t=37638ms servidor: req#10 GET /_framework/dotnet.native.wasm
12-09 05:21:38.188 I/FC      ( 6652): t=37638ms servidor: req#8 GET /_framework/dotnet.runtime.js
12-09 05:21:38.229 I/FC      ( 6652): t=37680ms servidor: req#11 GET /_framework/System.Runtime.InteropServices.JavaScript.wasm
12-09 05:21:38.231 I/FC      ( 6652): t=37682ms servidor: req#12 GET /_framework/System.Private.CoreLib.wasm
12-09 05:21:38.243 I/FC      ( 6652): t=37685ms servidor: req#13 GET /_framework/Microsoft.AspNetCore.Components.wasm
12-09 05:21:38.245 I/FC      ( 6652): t=37696ms servidor: req#16 GET /_framework/Microsoft.Extensions.Configuration.wasm
12-09 05:21:38.259 I/FC      ( 6652): t=37710ms servidor: req#17 GET /_framework/Microsoft.Extensions.Configuration.Abstractions.wasm
12-09 05:21:38.259 I/FC      ( 6652): t=37688ms servidor: req#15 GET /_framework/Microsoft.AspNetCore.Components.WebAssembly.wasm
12-09 05:21:38.261 I/FC      ( 6652): t=37712ms servidor: req#18 GET /_framework/Microsoft.Extensions.DependencyInjection.wasm
12-09 05:21:38.280 I/FC      ( 6652): t=37730ms servidor: req#14 GET /_framework/Microsoft.AspNetCore.Components.Web.wasm
12-09 05:21:38.282 I/FC      ( 6652): t=37733ms servidor: req#22 GET /_framework/Microsoft.Extensions.Options.wasm
12-09 05:21:38.284 I/FC      ( 6652): t=37735ms servidor: req#19 GET /_framework/Microsoft.Extensions.Configuration.Json.wasm
12-09 05:21:38.306 I/FC      ( 6652): t=37757ms servidor: req#24 GET /_framework/Microsoft.JSInterop.wasm
12-09 05:21:38.313 I/FC      ( 6652): t=37759ms servidor: req#21 GET /_framework/Microsoft.Extensions.Logging.Abstractions.wasm
12-09 05:21:38.315 I/FC      ( 6652): t=37766ms servidor: req#25 GET /_framework/Microsoft.JSInterop.WebAssembly.wasm
12-09 05:21:38.321 I/FC      ( 6652): t=37737ms servidor: req#23 GET /_framework/Microsoft.Extensions.Logging.wasm
12-09 05:21:38.321 I/FC      ( 6652): t=37720ms servidor: req#20 GET /_framework/Microsoft.Extensions.DependencyInjection.Abstractions.wasm
12-09 05:21:38.328 I/FC      ( 6652): t=37779ms servidor: req#27 GET /_framework/UICascaron.Core.wasm
12-09 05:21:38.328 I/FC      ( 6652): t=37769ms servidor: req#26 GET /_framework/UICascaron.Content.Kit.wasm
12-09 05:21:38.336 I/FC      ( 6652): t=37787ms servidor: req#33 GET /_framework/System.Console.wasm
12-09 05:21:38.342 I/FC      ( 6652): t=37792ms servidor: req#30 GET /_framework/System.Collections.wasm
12-09 05:21:38.344 I/FC      ( 6652): t=37795ms servidor: req#29 GET /_framework/System.Collections.Immutable.wasm
12-09 05:21:38.349 I/FC      ( 6652): t=37796ms servidor: req#28 GET /_framework/Microsoft.Extensions.Primitives.wasm
12-09 05:21:38.350 I/FC      ( 6652): t=37798ms servidor: req#31 GET /_framework/System.Collections.Concurrent.wasm
12-09 05:21:38.353 I/FC      ( 6652): t=37804ms servidor: req#32 GET /_framework/System.ComponentModel.wasm
12-09 05:21:38.362 I/FC      ( 6652): t=37813ms servidor: req#38 GET /_framework/System.Linq.wasm
12-09 05:21:38.369 I/FC      ( 6652): t=37807ms servidor: req#35 GET /_framework/System.IO.Compression.wasm
12-09 05:21:38.369 I/FC      ( 6652): t=37816ms servidor: req#37 GET /_framework/System.IO.Compression.ZipFile.wasm
12-09 05:21:38.369 I/FC      ( 6652): t=37805ms servidor: req#34 GET /_framework/System.Diagnostics.DiagnosticSource.wasm
12-09 05:21:38.371 I/FC      ( 6652): t=37822ms servidor: req#40 GET /_framework/System.Private.Uri.wasm
12-09 05:21:38.383 I/FC      ( 6652): t=37834ms servidor: req#42 GET /_framework/System.Runtime.wasm
12-09 05:21:38.391 I/FC      ( 6652): t=37823ms servidor: req#41 GET /_framework/System.Runtime.InteropServices.wasm
12-09 05:21:38.392 I/FC      ( 6652): t=37817ms servidor: req#36 GET /_framework/System.IO.Pipelines.wasm
12-09 05:21:38.393 I/FC      ( 6652): t=37819ms servidor: req#39 GET /_framework/System.Memory.wasm
12-09 05:21:38.441 I/FC      ( 6652): t=37892ms servidor: req#43 GET /_framework/System.Security.Cryptography.wasm
12-09 05:21:38.442 I/FC      ( 6652): t=37893ms servidor: req#44 GET /_framework/icudt_EFIGS.dat
12-09 05:21:38.468 I/FC      ( 6652): t=37919ms servidor: req#45 GET /_framework/System.Text.RegularExpressions.wasm
12-09 05:21:38.473 I/FC      ( 6652): t=37923ms servidor: req#47 GET /_framework/GuiaMovil.Content.wasm
12-09 05:21:38.501 I/FC      ( 6652): t=37924ms servidor: req#46 GET /_framework/System.Threading.wasm
12-09 05:21:38.508 I/FC      ( 6652): t=37958ms servidor: req#48 GET /_framework/System.Text.Json.wasm
12-09 05:21:38.543 I/FC      ( 6652): t=37994ms servidor: req#49 GET /_framework/System.Text.Encodings.Web.wasm
12-09 05:21:40.636 I/chromium( 6652): [INFO:CONSOLE(84)] "FC-MARCA primer-render contenido=1.0.0+local perf.now=5217ms", source: https://<ip>/_content/UICascaron.Content.Kit/js/puente.js (84)
12-09 05:21:40.670 I/FC      ( 6652): t=40121ms puente Listo(1.0.0+local)
12-09 05:21:40.708 I/FC      ( 6652): t=40158ms FC-MARCA primer-render contenido=1.0.0+local tpr=40087ms (leída por el cascarón)
```

### 6.3 Publicar v2

> **Extracto, no salida completa.** Cada paso de esta sección pasó por `tail`, `head` o `grep` al correr, y la compilación del receptor no se muestra. Los registros completos no se guardaron. Lo que sigue es lo que se vio de cada paso.

```text
--- el cambio en src/GuiaMovil.Content/Pages/Inicio.razor
17:<p class="fc-novedad" data-testid="novedad-v2"><strong>Novedad de la versión 2:</strong> esta línea llegó por el canal, firmada, sin pasar por la tienda.</p>
$ scripts/guion.sh publicar v2
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.1.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.1.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.1.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3804928 B
  sha256: e6bbfc32177c1a5099351ba30d67f56de174dbc315ebad5bf8defcd09520e18f
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (758 B) firmado con demo-2026
  emitido 2026-12-09 05:22Z · expires 2027-01-08 05:22Z
  contenido: [1.0.0+local, 1.1.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 2 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### V2: publicada y firmada
salida 0
```

### 6.4 Segundo arranque (llega v2)

```text
12-09 05:22:22.032 I/FC      ( 6865): t=1117ms arranque: pantalla visible
12-09 05:22:22.377 I/FC      ( 6865): t=1466ms db: esquema 1 comprobado
12-09 05:22:22.424 I/FC      ( 6865): t=1513ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:22:23.654 I/FC      ( 6865): t=2743ms claves: demo-2026 cargada
12-09 05:22:24.631 I/FC      ( 6865): t=3719ms red: salud ok (HTTP 200)
12-09 05:22:24.631 I/FC      ( 6865): t=3720ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:22:24.631 I/FC      ( 6865): t=3720ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:22:30.522 I/FC      ( 6865): t=9610ms red: sistema sin internet, perfiles []
12-09 05:22:30.522 I/FC      ( 6865): t=9611ms red: SinRed (señal SistemaSinRed; sistema sin internet)
12-09 05:22:32.228 I/FC      ( 6865): t=11317ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 05:22:32.233 I/FC      ( 6865): t=11321ms arranque: ContenidoListo 1.0.0+local
12-09 05:22:42.513 I/FC      ( 6865): t=21602ms contenido: hybridwebview agregado (1.0.0+local)
12-09 05:22:51.549 I/FC      ( 6865): t=30638ms servidor: req#1 GET /index.html
12-09 05:22:53.081 I/FC      ( 6865): t=32170ms red: sistema con internet, perfiles [WiFi]
12-09 05:22:53.081 I/FC      ( 6865): t=32170ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:22:53.086 I/FC      ( 6865): t=32175ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no
12-09 05:22:53.153 I/FC      ( 6865): t=32242ms servidor: req#3 GET /css/app.css
12-09 05:22:53.190 I/FC      ( 6865): t=32278ms contenido: el WebView no pidió el contenido a los 10 s (¿la app no llegó al frente? pantalla apagada o bloqueada)
12-09 05:22:53.190 I/FC      ( 6865): t=32279ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 05:22:53.201 I/FC      ( 6865): t=32290ms canal: GET dev/puente-1/indice.json
12-09 05:22:53.215 I/FC      ( 6865): t=32304ms servidor: req#4 GET /_content/UICascaron.Content.Kit/js/puente.js
12-09 05:22:53.230 I/FC      ( 6865): t=32319ms red: salud ok (HTTP 200)
12-09 05:22:53.230 I/FC      ( 6865): t=32319ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:22:53.230 I/FC      ( 6865): t=32319ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:22:53.230 I/FC      ( 6865): t=32319ms acciones: documentos.guardar=sí, formulario.enviar=sí, outbox.enviarAhora=sí, sesion.ingresar=no, referencias.actualizar=sí
12-09 05:22:53.244 I/FC      ( 6865): t=32333ms servidor: req#5 GET /_framework/blazor.webassembly.js
12-09 05:22:53.362 I/FC      ( 6865): t=32450ms canal: GET dev/puente-1/indice.json.sig
12-09 05:22:53.502 I/FC      ( 6865): t=32591ms servidor: req#6 GET /_framework/dotnet.js
12-09 05:22:53.514 I/FC      ( 6865): t=32603ms contenido: carga iniciada (1.0.0+local)
12-09 05:22:53.527 I/FC      ( 6865): t=32616ms canal: GET dev/puente-1/paquetes/contenido-1.1.0.zip
12-09 05:22:53.541 I/FC      ( 6865): t=32630ms servidor: req#7 GET /_framework/dotnet.runtime.js
12-09 05:22:53.546 I/FC      ( 6865): t=32635ms servidor: req#8 GET /_framework/dotnet.native.js
12-09 05:22:53.553 I/FC      ( 6865): t=32642ms servidor: req#9 GET /_framework/dotnet.native.wasm
12-09 05:22:53.859 I/FC      ( 6865): t=32948ms servidor: req#10 GET /_framework/System.Runtime.InteropServices.JavaScript.wasm
12-09 05:22:54.016 I/FC      ( 6865): t=33105ms servidor: req#11 GET /_framework/System.Private.CoreLib.wasm
12-09 05:22:54.302 I/FC      ( 6865): t=33391ms servidor: req#13 GET /_framework/Microsoft.AspNetCore.Components.Web.wasm
12-09 05:22:54.309 I/FC      ( 6865): t=33398ms servidor: req#14 GET /_framework/Microsoft.AspNetCore.Components.WebAssembly.wasm
12-09 05:22:54.318 I/FC      ( 6865): t=33407ms servidor: req#15 GET /_framework/Microsoft.Extensions.Configuration.wasm
12-09 05:22:54.320 I/FC      ( 6865): t=33409ms servidor: req#17 GET /_framework/Microsoft.Extensions.Configuration.Json.wasm
12-09 05:22:54.321 I/FC      ( 6865): t=33410ms servidor: req#16 GET /_framework/Microsoft.Extensions.Configuration.Abstractions.wasm
12-09 05:22:54.334 I/FC      ( 6865): t=33416ms servidor: req#20 GET /_framework/Microsoft.Extensions.Logging.wasm
12-09 05:22:54.338 I/FC      ( 6865): t=33427ms servidor: req#21 GET /_framework/Microsoft.Extensions.Logging.Abstractions.wasm
12-09 05:22:54.339 I/FC      ( 6865): t=33410ms servidor: req#18 GET /_framework/Microsoft.Extensions.DependencyInjection.wasm
12-09 05:22:54.346 I/FC      ( 6865): t=33435ms servidor: req#19 GET /_framework/Microsoft.Extensions.DependencyInjection.Abstractions.wasm
12-09 05:22:54.354 I/FC      ( 6865): t=33443ms servidor: req#23 GET /_framework/Microsoft.Extensions.Primitives.wasm
12-09 05:22:54.361 I/FC      ( 6865): t=33442ms servidor: req#22 GET /_framework/Microsoft.Extensions.Options.wasm
12-09 05:22:54.419 I/FC      ( 6865): t=33507ms servidor: req#24 GET /_framework/Microsoft.JSInterop.wasm
12-09 05:22:54.421 I/FC      ( 6865): t=33510ms servidor: req#25 GET /_framework/UICascaron.Core.wasm
12-09 05:22:54.457 I/FC      ( 6865): t=33546ms servidor: req#26 GET /_framework/System.Collections.Concurrent.wasm
12-09 05:22:54.473 I/FC      ( 6865): t=33562ms servidor: req#27 GET /_framework/System.Collections.Immutable.wasm
12-09 05:22:54.476 I/FC      ( 6865): t=33565ms servidor: req#28 GET /_framework/System.ComponentModel.wasm
12-09 05:22:54.510 I/FC      ( 6865): t=33599ms servidor: req#29 GET /_framework/System.Collections.wasm
12-09 05:22:54.511 I/FC      ( 6865): t=33600ms servidor: req#30 GET /_framework/Microsoft.JSInterop.WebAssembly.wasm
12-09 05:22:54.518 I/FC      ( 6865): t=33607ms servidor: req#31 GET /_framework/UICascaron.Content.Kit.wasm
12-09 05:22:54.524 I/FC      ( 6865): t=33607ms servidor: req#12 GET /_framework/Microsoft.AspNetCore.Components.wasm
12-09 05:22:54.527 I/FC      ( 6865): t=33616ms servidor: req#32 GET /_framework/System.Console.wasm
12-09 05:22:54.596 I/FC      ( 6865): t=33685ms servidor: req#34 GET /_framework/System.IO.Pipelines.wasm
12-09 05:22:54.598 I/FC      ( 6865): t=33686ms servidor: req#33 GET /_framework/System.Diagnostics.DiagnosticSource.wasm
12-09 05:22:54.602 I/FC      ( 6865): t=33691ms servidor: req#40 GET /_framework/System.Private.Uri.wasm
12-09 05:22:54.603 I/FC      ( 6865): t=33692ms servidor: req#39 GET /_framework/System.Runtime.InteropServices.wasm
12-09 05:22:54.606 I/FC      ( 6865): t=33695ms servidor: req#38 GET /_framework/System.Memory.wasm
12-09 05:22:54.609 I/FC      ( 6865): t=33698ms servidor: req#36 GET /_framework/System.Linq.wasm
12-09 05:22:54.610 I/FC      ( 6865): t=33699ms servidor: req#41 GET /_framework/System.Runtime.wasm
12-09 05:22:54.612 I/FC      ( 6865): t=33700ms servidor: req#35 GET /_framework/System.IO.Compression.wasm
12-09 05:22:54.616 I/FC      ( 6865): t=33701ms servidor: req#42 GET /_framework/System.Security.Cryptography.wasm
12-09 05:22:54.625 I/FC      ( 6865): t=33702ms servidor: req#44 GET /_framework/System.Text.RegularExpressions.wasm
12-09 05:22:54.628 I/FC      ( 6865): t=33716ms servidor: req#47 GET /_framework/icudt_EFIGS.dat
12-09 05:22:54.629 I/FC      ( 6865): t=33699ms servidor: req#37 GET /_framework/System.IO.Compression.ZipFile.wasm
12-09 05:22:54.639 I/FC      ( 6865): t=33727ms servidor: req#48 GET /favicon.ico → sin manejar
12-09 05:22:54.651 I/FC      ( 6865): t=33740ms servidor: req#46 GET /_framework/System.Text.Json.wasm
12-09 05:22:54.661 I/FC      ( 6865): t=33749ms servidor: req#45 GET /_framework/System.Threading.wasm
12-09 05:22:54.666 I/FC      ( 6865): t=33752ms servidor: req#43 GET /_framework/System.Text.Encodings.Web.wasm
12-09 05:22:54.728 I/FC      ( 6865): t=33817ms servidor: req#49 GET /_framework/GuiaMovil.Content.wasm
12-09 05:22:55.056 I/FC      ( 6865): t=34145ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
12-09 05:22:56.370 I/chromium( 6865): [INFO:CONSOLE(84)] "FC-MARCA primer-render contenido=1.0.0+local perf.now=6649ms", source: https://<ip>/_content/UICascaron.Content.Kit/js/puente.js (84)
12-09 05:22:56.471 I/FC      ( 6865): t=35560ms puente Listo(1.0.0+local)
12-09 05:22:56.495 I/FC      ( 6865): t=35584ms FC-MARCA primer-render contenido=1.0.0+local tpr=35459ms (leída por el cascarón)
```

### 6.5 Tercer arranque (v2)

```text
12-09 05:23:39.766 I/FC      ( 7107): t=2723ms arranque: pantalla visible
12-09 05:23:40.103 I/FC      ( 7107): t=3064ms db: esquema 1 comprobado
12-09 05:23:40.139 I/FC      ( 7107): t=3100ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:23:40.437 I/FC      ( 7107): t=3398ms claves: demo-2026 cargada
12-09 05:23:41.321 I/FC      ( 7107): t=4282ms red: salud ok (HTTP 200)
12-09 05:23:41.322 I/FC      ( 7107): t=4283ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:23:41.323 I/FC      ( 7107): t=4284ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:23:41.533 I/FC      ( 7107): t=4494ms actualizador: activada 1.1.0+local (desde staging)
12-09 05:23:41.545 I/FC      ( 7107): t=4505ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 05:23:41.630 I/FC      ( 7107): t=4591ms arranque: ContenidoListo 1.1.0+local
12-09 05:23:49.749 I/FC      ( 7107): t=12709ms contenido: hybridwebview agregado (1.1.0+local)
12-09 05:23:50.435 I/FC      ( 7107): t=13396ms red: sistema sin internet, perfiles []
12-09 05:23:50.436 I/FC      ( 7107): t=13397ms red: SinRed (señal SistemaSinRed; sistema sin internet)
12-09 05:23:50.442 I/FC      ( 7107): t=13403ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no
12-09 05:23:58.321 I/FC      ( 7107): t=21282ms servidor: req#1 GET /index.html
12-09 05:23:58.625 I/FC      ( 7107): t=21586ms servidor: req#2 GET /css/app.css
12-09 05:23:58.652 I/FC      ( 7107): t=21613ms servidor: req#4 GET /_content/UICascaron.Content.Kit/js/puente.js
12-09 05:23:58.721 I/FC      ( 7107): t=21682ms servidor: req#5 GET /_framework/blazor.webassembly.js
12-09 05:23:58.744 I/FC      ( 7107): t=21705ms servidor: req#6 GET /_framework/dotnet.js
12-09 05:23:58.749 I/FC      ( 7107): t=21710ms contenido: carga iniciada (1.1.0+local)
12-09 05:23:58.765 I/FC      ( 7107): t=21725ms servidor: req#8 GET /_framework/dotnet.native.js
12-09 05:23:58.769 I/FC      ( 7107): t=21730ms servidor: req#7 GET /_framework/dotnet.runtime.js
12-09 05:23:58.772 I/FC      ( 7107): t=21733ms servidor: req#9 GET /_framework/dotnet.native.wasm
12-09 05:23:58.867 I/FC      ( 7107): t=21828ms servidor: req#10 GET /_framework/System.Runtime.InteropServices.JavaScript.wasm
12-09 05:23:58.869 I/FC      ( 7107): t=21829ms servidor: req#11 GET /_framework/System.Private.CoreLib.wasm
12-09 05:23:58.890 I/FC      ( 7107): t=21850ms servidor: req#13 GET /_framework/Microsoft.AspNetCore.Components.Web.wasm
12-09 05:23:58.897 I/FC      ( 7107): t=21858ms servidor: req#14 GET /_framework/Microsoft.AspNetCore.Components.WebAssembly.wasm
12-09 05:23:58.899 I/FC      ( 7107): t=21860ms servidor: req#16 GET /_framework/Microsoft.Extensions.Configuration.Abstractions.wasm
12-09 05:23:58.903 I/FC      ( 7107): t=21858ms servidor: req#15 GET /_framework/Microsoft.Extensions.Configuration.wasm
12-09 05:23:58.904 I/FC      ( 7107): t=21865ms servidor: req#12 GET /_framework/Microsoft.AspNetCore.Components.wasm
12-09 05:23:58.907 I/FC      ( 7107): t=21868ms servidor: req#17 GET /_framework/Microsoft.Extensions.Configuration.Json.wasm
12-09 05:23:58.911 I/FC      ( 7107): t=21872ms servidor: req#19 GET /_framework/Microsoft.Extensions.DependencyInjection.Abstractions.wasm
12-09 05:23:58.916 I/FC      ( 7107): t=21872ms servidor: req#20 GET /_framework/Microsoft.Extensions.Logging.wasm
12-09 05:23:58.916 I/FC      ( 7107): t=21871ms servidor: req#18 GET /_framework/Microsoft.Extensions.DependencyInjection.wasm
12-09 05:23:58.924 I/FC      ( 7107): t=21884ms servidor: req#21 GET /_framework/Microsoft.Extensions.Logging.Abstractions.wasm
12-09 05:23:58.927 I/FC      ( 7107): t=21888ms servidor: req#22 GET /_framework/Microsoft.Extensions.Primitives.wasm
12-09 05:23:58.929 I/FC      ( 7107): t=21890ms servidor: req#23 GET /_framework/Microsoft.Extensions.Options.wasm
12-09 05:23:58.936 I/FC      ( 7107): t=21893ms servidor: req#24 GET /_framework/Microsoft.JSInterop.wasm
12-09 05:23:58.936 I/FC      ( 7107): t=21896ms servidor: req#25 GET /_framework/Microsoft.JSInterop.WebAssembly.wasm
12-09 05:23:58.941 I/FC      ( 7107): t=21901ms servidor: req#27 GET /_framework/UICascaron.Core.wasm
12-09 05:23:58.943 I/FC      ( 7107): t=21904ms servidor: req#29 GET /_framework/System.Collections.Concurrent.wasm
12-09 05:23:58.944 I/FC      ( 7107): t=21904ms servidor: req#26 GET /_framework/UICascaron.Content.Kit.wasm
12-09 05:23:58.948 I/FC      ( 7107): t=21909ms servidor: req#28 GET /_framework/System.Collections.Immutable.wasm
12-09 05:23:58.956 I/FC      ( 7107): t=21916ms servidor: req#30 GET /_framework/System.Collections.wasm
12-09 05:23:58.960 I/FC      ( 7107): t=21919ms servidor: req#31 GET /_framework/System.ComponentModel.wasm
12-09 05:23:58.960 I/FC      ( 7107): t=21920ms servidor: req#32 GET /_framework/System.Console.wasm
12-09 05:23:58.968 I/FC      ( 7107): t=21928ms servidor: req#33 GET /_framework/System.Diagnostics.DiagnosticSource.wasm
12-09 05:23:58.969 I/FC      ( 7107): t=21930ms servidor: req#34 GET /_framework/System.IO.Compression.ZipFile.wasm
12-09 05:23:58.976 I/FC      ( 7107): t=21934ms servidor: req#35 GET /_framework/System.IO.Compression.wasm
12-09 05:23:58.977 I/FC      ( 7107): t=21938ms servidor: req#37 GET /_framework/System.Linq.wasm
12-09 05:23:58.978 I/FC      ( 7107): t=21936ms servidor: req#36 GET /_framework/System.IO.Pipelines.wasm
12-09 05:23:58.980 I/FC      ( 7107): t=21940ms servidor: req#38 GET /_framework/System.Memory.wasm
12-09 05:23:58.993 I/FC      ( 7107): t=21953ms servidor: req#39 GET /_framework/System.Private.Uri.wasm
12-09 05:23:59.002 I/FC      ( 7107): t=21963ms servidor: req#41 GET /_framework/System.Runtime.wasm
12-09 05:23:59.002 I/FC      ( 7107): t=21957ms servidor: req#40 GET /_framework/System.Runtime.InteropServices.wasm
12-09 05:23:59.005 I/FC      ( 7107): t=21966ms servidor: req#42 GET /_framework/System.Security.Cryptography.wasm
12-09 05:23:59.032 I/FC      ( 7107): t=21993ms servidor: req#43 GET /_framework/System.Text.Encodings.Web.wasm
12-09 05:23:59.049 I/FC      ( 7107): t=22009ms servidor: req#44 GET /_framework/System.Text.Json.wasm
12-09 05:23:59.062 I/FC      ( 7107): t=22022ms servidor: req#46 GET /_framework/GuiaMovil.Content.wasm
12-09 05:23:59.072 I/FC      ( 7107): t=22032ms servidor: req#48 GET /_framework/System.Threading.wasm
12-09 05:23:59.074 I/FC      ( 7107): t=22027ms servidor: req#47 GET /_framework/icudt_EFIGS.dat
12-09 05:23:59.101 I/FC      ( 7107): t=22031ms servidor: req#45 GET /_framework/System.Text.RegularExpressions.wasm
12-09 05:23:59.161 I/FC      ( 7107): t=22122ms servidor: req#49 GET /favicon.ico → sin manejar
12-09 05:23:59.804 I/FC      ( 7107): t=22765ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 05:23:59.810 I/FC      ( 7107): t=22771ms canal: GET dev/puente-1/indice.json
12-09 05:24:00.079 I/FC      ( 7107): t=23040ms red: sistema con internet, perfiles [WiFi]
12-09 05:24:00.079 I/FC      ( 7107): t=23040ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:24:00.080 I/FC      ( 7107): t=23041ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no
12-09 05:24:00.105 I/FC      ( 7107): t=23065ms red: salud ok (HTTP 200)
12-09 05:24:00.105 I/FC      ( 7107): t=23066ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:24:00.105 I/FC      ( 7107): t=23066ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:24:00.113 I/FC      ( 7107): t=23074ms acciones: documentos.guardar=sí, formulario.enviar=sí, outbox.enviarAhora=sí, sesion.ingresar=no, referencias.actualizar=sí
12-09 05:24:00.116 I/FC      ( 7107): t=23076ms canal: GET dev/puente-1/indice.json.sig
12-09 05:24:00.163 I/FC      ( 7107): t=23124ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.1.0+local)
12-09 05:24:00.755 I/chromium( 7107): [INFO:CONSOLE(84)] "FC-MARCA primer-render contenido=1.1.0+local perf.now=6436ms", source: https://<ip>/_content/UICascaron.Content.Kit/js/puente.js (84)
12-09 05:24:00.839 I/FC      ( 7107): t=23799ms puente Listo(1.1.0+local)
12-09 05:24:00.889 I/FC      ( 7107): t=23850ms FC-MARCA primer-render contenido=1.1.0+local tpr=23716ms (leída por el cascarón)
```

## 7. Corrida con la plantilla 0.1.3: de v1 a v2 y la vuelta atrás

La misma app, hecha con la plantilla `v0.1.3`, hace otra vez el recorrido de v1 a v2 y sigue con la vuelta atrás: una versión 1.2.0 que se dibuja y no avisa «Listo» queda como fallida, y el teléfono vuelve a la anterior. Esta sección se armó con los registros de esa corrida (los guiones y sus salidas, el registro del teléfono de cada arranque, los volcados de la pantalla «Diagnóstico» y las capturas); no se volvió a correr. El nombre del servidor va como `<HOST>`.

### 7.1 Qué se corrió

- **UICascaron:** etiqueta `v0.1.3` (commit `c7b7ff4`) del repo público `UICascaron-Framework/UICascaron`, con `Demo/` exportada con `git archive`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.3, armados con `Demo/scripts/paquetes.sh` en un feed local. La caché NuGet de la corrida no tenía ninguna versión 0.1.3 de UICascaron antes de empezar.
- **SDK y compilación:** la misma imagen que en §1, `fc-demo-build:f327f6144f9b`: la receta `Demo/contenedor/Dockerfile` de `v0.1.3` da la misma huella (`sha256sum`, primeros 12 caracteres).
- **Emulador:** Android 13, API 33, x86_64 (`google/sdk_gphone64_x86_64/emu64x:13/TE1A.240213.009`), WebView `com.google.android.webview` 109.0.5414.123.
- **App:** `GuiaMovil`, paquete `com.ejemplo.guiamovil`, cascarón 1.0.0 (build 1), puente 1.4.0. APK de Debug, `android-x64`, 53.166.976 bytes.
- **Receptor:** el del framework en `v0.1.3`, compilado en el mismo paso que la app, con el certificado de demostración de la app.
- **Fecha:** 2026-12-09, de 17:32 a 18:12 UTC (el reloj del registro del teléfono también va en UTC).

### 7.2 Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Primer arranque | «actualizador: activada la semilla 1.0.0+local», «puente Listo(1.0.0+local)». La barra dice «GuiaM…»: el nombre de la app (§5, H2, resuelto en la 0.1.3) | `capturas/0.1.3-1-v1.png` |
| 2. Se publica v2 | `publicar v2`, `firmar` y `verificar`: el índice ofrece `[1.0.0+local, 1.1.0+local]`; verificación OK | — |
| 3. Segundo arranque | «consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío» | — |
| 4. Tercer arranque y Diagnóstico | «actualizador: activada 1.1.0+local (desde staging)». En «Diagnóstico», «Actualizador»: «current / previous: 1.1.0+local / 1.0.0+local» | `capturas/0.1.3-2-v2-current-previous.png` |
| 5. `publicar sin-listo`, sin el rodeo | Se publica 1.2.0, se baja y se activa, y avisa «Listo» igual: «puente Listo(1.2.0+local)», sin vuelta atrás (§7.5, H4) | — |
| 6. Volver a empezar | Se aparta el paquete 1.2.0, se vuelve a firmar el índice con 1.0.0 y 1.1.0, se reinstala la app y dos arranques la llevan otra vez a 1.1.0 | — |
| 7. El rodeo y `publicar sin-listo` | Con el `#if` en `MainLayout.razor`, se publica la 1.2.0 que no avisa «Listo»: el índice ofrece `[1.0.0+local, 1.1.0+local, 1.2.0+local]`; verificación OK | — |
| 8. Arranque 1 | Se muestra 1.1.0; «1.2.0+local preparada» | — |
| 9. Arranque 2 | «activada 1.2.0+local (desde staging)», «retención: borrada 1.0.0+local», «consulta del arranque en frío (sin Listo a los 10 s)»: se dibuja, y no avisa | `capturas/0.1.3-3-sin-listo-activa.png` |
| 10. Arranque 3 | «1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta» | — |
| 11. Arranque 4 | «rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida», «vuelve a previous 1.1.0+local», «puente Listo(1.1.0+local)», «Rechazado FallidaLocal» | `capturas/0.1.3-4-vuelve-a-1.1.0.png` |
| 12. Diagnóstico | «current / previous: 1.1.0+local / —» y «Fallidas en este teléfono: 1.2.0+local» | `capturas/0.1.3-5-fallida-current-previous.png` |

### 7.3 Las órdenes, como las corre el lector

Lo mismo que en §3, con la plantilla `v0.1.3`, el `chmod` que esa plantilla pide y el receptor de la `v0.1.3`. Después, la versión 2 de §3 y la vuelta atrás.

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La app, con la plantilla 0.1.3. El nombre, sin guion (§5, H1)
dotnet new install UICascaron.Templates::0.1.3
dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil
chmod +x scripts/guion.sh scripts/contenedor.sh scripts/imagen.sh   # la plantilla 0.1.3 los deja sin permiso de ejecución

# 3. Claves, contenido v1, índice firmado, semilla y verificación
scripts/guion.sh claves
scripts/guion.sh publicar v1
scripts/guion.sh firmar
scripts/guion.sh semilla
scripts/guion.sh verificar

# 4. Certificado de demostración y APK para el emulador
HOST=<HOST>
FC_TLS_DNS=$HOST scripts/guion.sh tls --forzar
FC_RID=android-x64 FC_URL_CANAL=https://$HOST:8099 scripts/guion.sh apk

# 5. El receptor didáctico, del repositorio del framework en v0.1.3
git clone --branch v0.1.3 https://github.com/UICascaron-Framework/UICascaron.git ../UICascaron
( cd ../UICascaron/Demo && scripts/contenedor.sh dotnet build tools/UICascaron.Receptor -c Release )
docker run -d --rm --name receptor-guiamovil -u "$(id -u):$(id -g)" -e HOME=/tmp/home \
  -e ASPNETCORE_Kestrel__Certificates__Default__Path=/app/claves/tls/receptor.crt \
  -e ASPNETCORE_Kestrel__Certificates__Default__KeyPath=/app/claves/tls/receptor.key \
  -v "$PWD/../UICascaron/Demo":/work:ro -v "$PWD":/app -w /app -p 8099:8099 \
  "$(../UICascaron/Demo/scripts/imagen.sh)" \
  dotnet /work/tools/UICascaron.Receptor/bin/Release/net10.0/UICascaron.Receptor.dll \
  --urls https://0.0.0.0:8099 --canal salida/canal --datos salida/receptor --referencias referencias

# 6. Instalar y abrir
adb install -r src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"

# 7. La versión 2: la línea de §3 en src/GuiaMovil.Content/Pages/Inicio.razor, y con el receptor encendido
scripts/guion.sh publicar v2
scripts/guion.sh firmar
scripts/guion.sh verificar
# dos arranques en frío (abajo): en el segundo se activa 1.1.0; después, «Diagnóstico»

# 8. El rodeo, ANTES de publicar la variante: el cambio de abajo en src/GuiaMovil.Content/Layout/MainLayout.razor
#    (falla conocida de la 0.1.3, que se corrige en la 0.1.4; este rodeo se quita al subir a la 0.1.4)

# 9. La variante defectuosa a propósito: 1.2.0, que se dibuja y no avisa «Listo»
scripts/guion.sh publicar sin-listo
scripts/guion.sh firmar
scripts/guion.sh verificar
# cuatro arranques en frío (abajo); después, «Diagnóstico»
```

Cada arranque, en frío, con las órdenes de §3:

```bash
adb shell am force-stop com.ejemplo.guiamovil
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"
sleep 45
adb exec-out screencap -p > captura.png
adb logcat -d -v time | grep -E 'I/FC|FC-MARCA|AndroidRuntime'
```

«Diagnóstico» es el botón de la barra superior; la sección «Actualizador» está más abajo, deslizando la pantalla.

**El rodeo** (falla conocida de la 0.1.3, que se corrige en la 0.1.4; este rodeo se quita al subir a la 0.1.4). En `src/GuiaMovil.Content/Layout/MainLayout.razor`, que viene de la plantilla, el aviso de «Listo» queda dentro de la misma condición que usa el paquete:

```diff
     protected override async Task OnAfterRenderAsync(bool firstRender)
     {
         // P2 — «Listo(version)» va después del PRIMER render con contenido real, no al cargar el script:
         // lo que se quiere saber es que el contenido llegó a dibujarse. Sólo se avisa una vez.
+#if !CONTENIDO_SIN_LISTO
         if (Sesion.Estado != EstadoDelPuente.Conectando) await Sesion.AvisarListoAsync();
+#endif
     }
```

Las versiones v1 y v2 no definen `CONTENIDO_SIN_LISTO` y no cambian; sólo `publicar sin-listo` la define.

### 7.4 Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** como en §4, un feed local armado desde `v0.1.3` y el `nuget.config` de la app con el feed `local` y sin la fuente `uicascaron` ni sus credenciales. Los pasos 1 y 2 con token quedan **SIN VERIFICAR**.
- **Dónde corre .NET:** todo `dotnet` corrió dentro de `fc-demo-build`, y el guion de la app con `FC_CONTENEDOR=env` y como `bash scripts/guion.sh …`: por eso la corrida no necesitó el `chmod` (que la plantilla 0.1.3 deja los guiones sin permiso está registrado en `EJ-N13.6-Firmar-Y-Romper/SALIDA.md` §5, H1).
- **El receptor:** el de `v0.1.3`, compilado junto con la app, en el puerto 8131 de la máquina en lugar del 8099; el certificado lleva el nombre corto y el completo del servidor (`FC_TLS_DNS` con los dos).
- **La versión 2 y el rodeo** se escribieron con un guion de Python que inserta las mismas líneas de §3 y de §7.3.
- **La espera** de cada arranque fue de 50 segundos, no de 45, y `adb` fue el del contenedor del emulador.
- **El primer `publicar sin-listo`, sin el rodeo** (paso 5 de §7.2), y la vuelta a empezar (paso 6) no son órdenes del lector: muestran H4. Para volver a empezar se apartó el paquete 1.2.0 de `salida/canal/dev/puente-1/paquetes/`, se volvió a firmar el índice, que quedó con 1.0.0 y 1.1.0, y se reinstaló la app, porque el teléfono ya había visto esa 1.2.0. Reutilizar la versión 1.2.0 sólo vale así, con el teléfono reinstalado: en un canal real, la versión siguiente es otra.
- **«Diagnóstico»** se leyó con `uiautomator dump`, además de la captura.

### 7.5 Hallazgo H4 (para UICascaron): `publicar sin-listo` avisa «Listo» igual

`scripts/guion.sh publicar sin-listo` compila el contenido con `-p:ContenidoSinListo=true`, y el proyecto de contenido de la app define con eso la constante `CONTENIDO_SIN_LISTO`. Pero el `#if !CONTENIDO_SIN_LISTO` que corta el aviso está en `BridgeSession.cs`, dentro del paquete `UICascaron.Content.Kit` (`Demo/src/UICascaron.Content.Kit/Bridge/BridgeSession.cs` en `v0.1.3`, L122-L125), que llega compilado: la constante de la app no le llega. En la corrida sin el rodeo, la 1.2.0 se activó y avisó: «puente Listo(1.2.0+local)» y «consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)». Es una falla conocida de la 0.1.3, que se corrige en la 0.1.4. Mientras tanto, el rodeo de §7.3 pone el mismo corte en el código de la app; se quita al subir a la 0.1.4.

### 7.6 Salida

> **Extracto.** Los guiones de la corrida guardaron su salida (7.6.1 a 7.6.3). Del registro del teléfono va, de cada arranque, sólo lo que cuenta el recorrido: las líneas `I/FC` con `actualizador`, `consulta (`, `Listo(`, `semilla: contenido`, `ContenidoListo`, `carga iniciada` y `sin Listo a los 10 s`. No van las líneas que la herramienta de la corrida agregó al principio y al final de cada guion.

#### 7.6.1 Paquetes, app, canal v1 y APK

```text
UICascaron.Content.Kit.0.1.3.nupkg UICascaron.Core.0.1.3.nupkg UICascaron.Templates.0.1.3.nupkg UICascaron.Tools.0.1.3.nupkg 
##### PAQUETES: feed local armado desde v0.1.3

##### RECEPTOR: compilado
   /work/salida/feed/UICascaron.Templates.0.1.3.nupkg
UICascaron.Templates@0.1.3 instaló correctamente las siguientes plantillas:
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.



##### NUEVA: app GuiaMovil creada con dotnet new uicascaron-app --prefijo com.ejemplo (plantilla 0.1.3)
    <ApplicationTitle>GuiaMovil</ApplicationTitle>
    <ApplicationId>com.ejemplo.guiamovil</ApplicationId>
--- nuget.config (feed local, sin GitHub Packages)
<?xml version="1.0" encoding="utf-8"?>
<!--
  De dónde salen los paquetes de UICascaron. Mientras el framework esté en 0.x se publican en GitHub Packages, que
  pide un token con «read:packages» también para paquetes públicos: guardalo en la variable GITHUB_PACKAGES_TOKEN y tu
  usuario de GitHub en GITHUB_PACKAGES_USUARIO (nunca en este archivo). scripts/contenedor.sh las pasa al contenedor.
  Para probar un cambio del framework sin publicarlo, agregá el feed local que arma scripts/paquetes.sh del framework.
-->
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
guion.sh de la app admite FC_CONTENEDOR=env
$ FC_CONTENEDOR=env scripts/guion.sh claves
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEzbghnxQI5EmlgkfA6OsPwcI7A2VrEh00pcPE6UBgtMmel9hvN9tSECiwRgXljPL1jVrTkkRYdJFhs/0p+CoP0w==
  huella sha256 del SPKI:   05b374e01379b6442efeb327d71325bc470240a37c9665522c0fc10fdc8a3b14
$ FC_CONTENEDOR=env scripts/guion.sh publicar v1
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.0.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.0.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.0.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3804910 B
  sha256: ea8b84fdab2b0f3ae97b78088d6eece57c6070136494060b3460cad6d18d9491
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ FC_CONTENEDOR=env scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-09 17:32Z · expires 2027-01-08 17:32Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ FC_CONTENEDOR=env scripts/guion.sh semilla

== semilla: salida/canal/dev/puente-1 → semilla/
semilla/.gitkeep
semilla/indice.json
semilla/indice.json.sig
semilla/paquetes/contenido-1.0.0.zip
$ FC_CONTENEDOR=env scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### CANAL: v1 publicada, índice firmado, semilla y verificación
$ FC_TLS_DNS=<HOST> scripts/guion.sh tls --forzar
subject=CN = receptor-didactico
X509v3 Subject Alternative Name: 
    DNS:localhost, IP Address:127.0.0.1, DNS:<host-corto>, DNS:<HOST>
notAfter=Jan  8 17:33:05 2027 GMT
  Recompilá el APK («apk») para que lleve esta CA.
$ FC_RID=android-x64 FC_URL_CANAL=https://<HOST>:<puerto> scripts/guion.sh apk
Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:05:17.77
-rw-r--r-- 1 ubuntu ubuntu 53166976 dic  9 17:38 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
-rw-r--r-- 1 ubuntu ubuntu 53166976 dic  9 17:38 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk

##### APK: compilado
```

#### 7.6.2 La versión 2, el primer `sin-listo`, volver a firmar y el `sin-listo` con el rodeo

```text
--- el cambio en src/GuiaMovil.Content/Pages/Inicio.razor
17:<p class="fc-novedad" data-testid="novedad-v2"><strong>Novedad de la versión 2:</strong> esta línea llegó por el canal, firmada, sin pasar por la tienda.</p>
$ scripts/guion.sh publicar v2
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.1.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.1.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.1.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3805019 B
  sha256: b1442210808c2c3d68687d32aeda1887d659d2278870ab2c1ab2e466647b6542
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (758 B) firmado con demo-2026
  emitido 2026-12-09 17:53Z · expires 2027-01-08 17:53Z
  contenido: [1.0.0+local, 1.1.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 2 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### V2: publicada y firmada
```

El primer `publicar sin-listo`, sin el rodeo:

```text
$ scripts/guion.sh publicar sin-listo
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.2.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.2.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.2.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3805025 B
  sha256: 131596e4351dc0ab447691bbe9ca78f53d3b5b6a57330df6a6830af64349ba92
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (995 B) firmado con demo-2026
  emitido 2026-12-09 18:01Z · expires 2027-01-08 18:01Z
  contenido: [1.0.0+local, 1.1.0+local, 1.2.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 3 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### SINLISTO: publicada y firmada
```

Volver a firmar, con el paquete 1.2.0 apartado:

```text
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (758 B) firmado con demo-2026
  emitido 2026-12-09 18:05Z · expires 2027-01-08 18:05Z
  contenido: [1.0.0+local, 1.1.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 2 contenido(s) y 0 definición(es) con size y sha256 correctos.
```

`publicar sin-listo`, con el rodeo:

```text
$ scripts/guion.sh publicar sin-listo
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /app/GuiaMovil/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /app/GuiaMovil/salida/publicacion/contenido-1.2.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.2.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.2.0.zip
  archivos: 49 (9844798 B sin comprimir), zip: 3804962 B
  sha256: f99cdac18b2c76fb6f616f53e87dd810f6a26774eb5e3a054218d68dcd54d367
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (995 B) firmado con demo-2026
  emitido 2026-12-09 18:08Z · expires 2027-01-08 18:08Z
  contenido: [1.0.0+local, 1.1.0+local, 1.2.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-08, 3 contenido(s) y 0 definición(es) con size y sha256 correctos.

##### SINLISTO: publicada y firmada
```

#### 7.6.3 El teléfono, arranque por arranque

Primer arranque (v1), segundo (llega v2) y tercero (v2):

```text
12-09 17:43:03.137 I/FC      ( 6964): t=10436ms semilla: contenido 1.0.0+local, 0 definición(es)
12-09 17:43:09.255 I/FC      ( 6964): t=16554ms actualizador: activada la semilla 1.0.0+local
12-09 17:43:09.257 I/FC      ( 6964): t=16556ms arranque: ContenidoListo 1.0.0+local
12-09 17:43:21.841 I/FC      ( 6964): t=29140ms contenido: carga iniciada (1.0.0+local)
12-09 17:43:22.217 I/FC      ( 6964): t=29517ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 17:43:22.356 I/FC      ( 6964): t=29656ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.0.0+local)
12-09 17:43:24.688 I/FC      ( 6964): t=31987ms puente Listo(1.0.0+local)
---
12-09 17:54:16.446 I/FC      ( 7511): t=3823ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 17:54:16.447 I/FC      ( 7511): t=3824ms arranque: ContenidoListo 1.0.0+local
12-09 17:54:21.122 I/FC      ( 7511): t=8500ms contenido: carga iniciada (1.0.0+local)
12-09 17:54:23.359 I/FC      ( 7511): t=10736ms puente Listo(1.0.0+local)
12-09 17:54:24.361 I/FC      ( 7511): t=11739ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
---
12-09 17:55:27.910 I/FC      ( 7664): t=5073ms actualizador: activada 1.1.0+local (desde staging)
12-09 17:55:27.925 I/FC      ( 7664): t=5088ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 17:55:27.930 I/FC      ( 7664): t=5092ms arranque: ContenidoListo 1.1.0+local
12-09 17:55:35.648 I/FC      ( 7664): t=12810ms contenido: carga iniciada (1.1.0+local)
12-09 17:55:38.101 I/FC      ( 7664): t=15264ms puente Listo(1.1.0+local)
12-09 17:55:38.249 I/FC      ( 7664): t=15412ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.1.0+local)
```

«Diagnóstico» después del tercero (`capturas/0.1.3-2-v2-current-previous.png`):

```text
Diagnóstico
Huella del contrato: a7d26a0e44950ba5f6bb9be626a1a6de7334225d06ad4bbd2aa8c9b31761143d
Actualizador
current / previous: 1.1.0+local / 1.0.0+local
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: ninguna
Última consulta exitosa: 2026-12-09 17:55:38
Última consulta: 17:55:38 AlDia Ninguno — contenido: al día (1.1.0+local)
Semilla del APK: revisada para 1.0.0+1@1796837993758; no se cargó en este arranque
```

El 1.2.0 sin el rodeo: arranque que lo activa (avisa «Listo»):

```text
12-09 18:03:32.616 I/FC      ( 8131): t=6509ms actualizador: activada 1.2.0+local (desde staging)
12-09 18:03:32.616 I/FC      ( 8131): t=6510ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:03:32.616 I/FC      ( 8131): t=6510ms actualizador: retención: borrada 1.0.0+local
12-09 18:03:32.619 I/FC      ( 8131): t=6512ms arranque: ContenidoListo 1.2.0+local
12-09 18:03:44.406 I/FC      ( 8131): t=18300ms contenido: carga iniciada (1.2.0+local)
12-09 18:03:46.343 I/FC      ( 8131): t=20236ms puente Listo(1.2.0+local)
12-09 18:03:46.487 I/FC      ( 8131): t=20380ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
```

Después de reinstalar: dos arranques hasta 1.1.0:

```text
12-09 18:06:46.950 I/FC      ( 8669): t=7737ms semilla: contenido 1.0.0+local, 0 definición(es)
12-09 18:06:50.338 I/FC      ( 8669): t=11126ms actualizador: activada la semilla 1.0.0+local
12-09 18:06:50.339 I/FC      ( 8669): t=11127ms arranque: ContenidoListo 1.0.0+local
12-09 18:06:56.503 I/FC      ( 8669): t=17290ms contenido: carga iniciada (1.0.0+local)
12-09 18:06:58.884 I/FC      ( 8669): t=19672ms puente Listo(1.0.0+local)
12-09 18:07:00.225 I/FC      ( 8669): t=21013ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
---
12-09 18:07:43.410 I/FC      ( 9417): t=5578ms actualizador: activada 1.1.0+local (desde staging)
12-09 18:07:43.414 I/FC      ( 9417): t=5582ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:07:43.417 I/FC      ( 9417): t=5585ms arranque: ContenidoListo 1.1.0+local
12-09 18:07:55.555 I/FC      ( 9417): t=17723ms contenido: carga iniciada (1.1.0+local)
12-09 18:07:57.564 I/FC      ( 9417): t=19731ms puente Listo(1.1.0+local)
12-09 18:07:57.712 I/FC      ( 9417): t=19880ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.1.0+local)
```

Con el rodeo, los arranques 1 a 4:

```text
12-09 18:09:16.814 I/FC      ( 9599): t=3981ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:09:16.815 I/FC      ( 9599): t=3982ms arranque: ContenidoListo 1.1.0+local
12-09 18:09:26.697 I/FC      ( 9599): t=13864ms contenido: carga iniciada (1.1.0+local)
12-09 18:09:28.992 I/FC      ( 9599): t=16159ms puente Listo(1.1.0+local)
12-09 18:09:30.133 I/FC      ( 9599): t=17300ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.2.0+local preparada; se activa en el próximo arranque en frío
---
12-09 18:10:14.383 I/FC      ( 9753): t=3790ms actualizador: activada 1.2.0+local (desde staging)
12-09 18:10:14.383 I/FC      ( 9753): t=3791ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:10:14.383 I/FC      ( 9753): t=3791ms actualizador: retención: borrada 1.0.0+local
12-09 18:10:14.384 I/FC      ( 9753): t=3792ms arranque: ContenidoListo 1.2.0+local
12-09 18:10:26.472 I/FC      ( 9753): t=15879ms contenido: carga iniciada (1.2.0+local)
12-09 18:10:29.811 I/FC      ( 9753): t=19218ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 18:10:29.914 I/FC      ( 9753): t=19322ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
---
12-09 18:11:13.400 I/FC      ( 9902): t=5403ms actualizador: 1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta
12-09 18:11:13.406 I/FC      ( 9902): t=5409ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:11:13.409 I/FC      ( 9902): t=5413ms arranque: ContenidoListo 1.2.0+local
12-09 18:11:27.551 I/FC      ( 9902): t=19555ms contenido: carga iniciada (1.2.0+local)
12-09 18:11:30.722 I/FC      ( 9902): t=22726ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-09 18:11:30.810 I/FC      ( 9902): t=22813ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
---
12-09 18:12:08.575 I/FC      (10046): t=3947ms actualizador: rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida
12-09 18:12:08.576 I/FC      (10046): t=3948ms actualizador: vuelve a previous 1.1.0+local
12-09 18:12:08.576 I/FC      (10046): t=3948ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-09 18:12:08.576 I/FC      (10046): t=3948ms actualizador: retención: borrada 1.2.0+local
12-09 18:12:08.577 I/FC      (10046): t=3949ms arranque: ContenidoListo 1.1.0+local
12-09 18:12:14.094 I/FC      (10046): t=9466ms contenido: carga iniciada (1.1.0+local)
12-09 18:12:16.174 I/FC      (10046): t=11546ms puente Listo(1.1.0+local)
12-09 18:12:16.343 I/FC      (10046): t=11715ms consulta (ArranqueEnFrio): Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```

«Diagnóstico» después de la vuelta atrás (`capturas/0.1.3-5-fallida-current-previous.png`):

```text
Diagnóstico
Huella del contrato: a7d26a0e44950ba5f6bb9be626a1a6de7334225d06ad4bbd2aa8c9b31761143d
Actualizador
current / previous: 1.1.0+local / —
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: 1.2.0+local
Última consulta exitosa: 2026-12-09 18:12:16
Última consulta: 18:12:16 Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```

## 8. Corrida con la plantilla 0.1.5: sin el rodeo

La misma app, hecha con la plantilla `v0.1.5`, repite el recorrido de §7: de v1 a v2 y la vuelta atrás. Esta vez la app queda como la trae la plantilla: sin el rodeo de §7.3 en `MainLayout.razor`. El corte del aviso «Listo» viene en el paquete. El receptor didáctico es el de la app (`bash scripts/guion.sh servir`), no el del repositorio del framework. Esta sección se escribió con los registros de la corrida. Marcadores: `receptor.example.net` es el nombre completo con que el emulador llega a la máquina del receptor, `<ip>` es la IP de esa máquina, `<usuario>` es el dueño de un archivo, `<volumen>` es el nombre de un volumen de Docker de la corrida y `<contenedor>`, el de su contenedor.

### 8.1 Qué se corrió

- **UICascaron:** etiqueta `v0.1.5` (commit `492255b`), con `Demo/` exportada con `git archive`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools`, `UICascaron.Receptor` y `UICascaron.Templates` 0.1.5, armados con `Demo/scripts/paquetes.sh` en un feed local. La caché NuGet de la corrida era nueva.
- **SDK y compilación:** la imagen de §1, `fc-demo-build:f327f6144f9b` (SDK 10.0.400, workload set 10.0.400.1). La receta `Demo/contenedor/Dockerfile` de `v0.1.5` da la misma huella (`sha256sum`, primeros 12 caracteres: `f327f6144f9b`).
- **Emulador:** Android 13, API 33, x86_64 (`google/sdk_gphone64_x86_64/emu64x:13/TE1A.240213.009`), WebView `com.google.android.webview` 109.0.5414.123.
- **App:** `GuiaMovil`, paquete `com.ejemplo.guiamovil`, `VersionUICascaron` 0.1.5 y `VersionAspNetCore` 10.0.16 (`Directory.Build.props` de la plantilla), cascarón 1.0.0 (build 1), puente 1.4.0. APK de Debug, `android-x64`, 53.179.264 bytes.
- **Receptor:** la herramienta local `uicascaron-receptor` 0.1.5 de la app (`.config/dotnet-tools.json`), levantada con `bash scripts/guion.sh servir`, con el certificado de demostración de la app.
- **Fecha:** 2026-12-11, de 02:00 a 02:20 UTC (el reloj del registro del teléfono también va en UTC).

### 8.2 Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Primer arranque | «actualizador: activada la semilla 1.0.0+local», «puente Listo(1.0.0+local)». La barra tiene el color de los tokens de estilo de la 0.1.5 (`tokens.css`) | `capturas/0.1.5-1-v1.png` |
| 2. Se publica v2 | `publicar v2`, `firmar` y `verificar`: el índice ofrece `[1.0.0+local, 1.1.0+local]`; verificación OK | — |
| 3. Segundo arranque | «consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío» (en el tercer intento: §8.4) | — |
| 4. Tercer arranque y Diagnóstico | «actualizador: activada 1.1.0+local (desde staging)». En «Diagnóstico», «Actualizador»: «current / previous: 1.1.0+local / 1.0.0+local» | `capturas/0.1.5-2-v2-current-previous.png` |
| 5. `publicar sin-listo`, con la app como la trae la plantilla | `MainLayout.razor` es el de la plantilla y `CONTENIDO_SIN_LISTO` no aparece en el código de la app. Se publica 1.2.0: el índice ofrece `[1.0.0+local, 1.1.0+local, 1.2.0+local]`; verificación OK. Sólo el ensamblado de la 1.2.0 lleva la marca `ContenidoSinListo` | — |
| 6. Arranque 1 | Se muestra 1.1.0; «1.2.0+local preparada» | — |
| 7. Arranque 2 | «activada 1.2.0+local (desde staging)», «retención: borrada 1.0.0+local», «consulta del arranque en frío (sin Listo a los 10 s)»: se dibuja, y no hay «puente Listo(1.2.0+local)» | `capturas/0.1.5-3-sin-listo-activa.png` |
| 8. Arranque 3 | «1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta» | — |
| 9. Arranque 4 | «rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida», «vuelve a previous 1.1.0+local», «puente Listo(1.1.0+local)», «Rechazado FallidaLocal» | `capturas/0.1.5-4-vuelve-a-1.1.0.png` |
| 10. Diagnóstico | «current / previous: 1.1.0+local / —» y «Fallidas en este teléfono: 1.2.0+local» | `capturas/0.1.5-5-fallida-current-previous.png` |

Las capturas de «Diagnóstico» empiezan en «Actualizador»: más arriba, la fila «Canal» muestra la URL del receptor.

### 8.3 Las órdenes, como las corre el lector

Las de §7.3 con la plantilla `v0.1.5`, sin el `chmod`, sin el receptor del framework y sin el rodeo.

```bash
# 1. Acceso a los paquetes de UICascaron: GitHub Packages pide un token con read:packages aunque sean públicos
export GITHUB_PACKAGES_USUARIO=<tu-usuario-de-github>
export GITHUB_PACKAGES_TOKEN=<tu-token-con-read:packages>

# 2. La app, con la plantilla 0.1.5, en el contenedor de compilación: instalar y crear en dos llamadas.
#    En la carpeta donde va a quedar la app: scripts/contenedor.sh, scripts/imagen.sh y contenedor/Dockerfile de Demo/ en v0.1.5
bash scripts/contenedor.sh dotnet new install UICascaron.Templates::0.1.5
bash scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil

# 3. Claves, contenido v1, índice firmado, semilla y verificación
bash scripts/guion.sh claves
bash scripts/guion.sh publicar v1
bash scripts/guion.sh firmar
bash scripts/guion.sh semilla
bash scripts/guion.sh verificar

# 4. Certificado de demostración, receptor didáctico de la app y APK para el emulador
HOST=receptor.example.net        # el nombre completo con que el emulador llega a tu máquina
FC_TLS_DNS=$HOST bash scripts/guion.sh tls
bash scripts/guion.sh servir     # el receptor, en el puerto 8099
FC_RID=android-x64 FC_URL_CANAL=https://$HOST:8099 bash scripts/guion.sh apk

# 5. Instalar y abrir
adb install -r src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
adb shell am start -W -n "$(adb shell cmd package resolve-activity --brief com.ejemplo.guiamovil | tail -1 | tr -d '\r')"

# 6. La versión 2: la línea de §3 en src/GuiaMovil.Content/Pages/Inicio.razor, y con el receptor encendido
bash scripts/guion.sh publicar v2
bash scripts/guion.sh firmar
bash scripts/guion.sh verificar
# dos arranques en frío (los de §7.3): en el segundo se activa 1.1.0; después, «Diagnóstico»

# 7. La variante defectuosa a propósito: 1.2.0, que se dibuja y no avisa «Listo». La app no se toca
bash scripts/guion.sh publicar sin-listo
bash scripts/guion.sh firmar
bash scripts/guion.sh verificar
# cuatro arranques en frío; después, «Diagnóstico»

# 8. Al terminar, bajar el receptor
bash scripts/guion.sh parar
```

Cada arranque en frío y «Diagnóstico» se hacen como en §7.3.

### 8.4 Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** como en §7.4, el feed local armado desde `v0.1.5` y, en el `nuget.config` de la app, el feed `local`, sin la fuente `uicascaron` y sin sus credenciales (el `diff` está en §8.6.1). Para eso, el feed se copió en `GuiaMovil/feed-local/`. Los pasos 1 y 2 con token quedan **SIN VERIFICAR**: `dotnet new install` se corrió con la ruta del `.nupkg` del feed (`feed/UICascaron.Templates.0.1.5.nupkg`), no con `UICascaron.Templates::0.1.5`.
- **El contenedor de compilación:** `scripts/contenedor.sh` corrió con volúmenes propios para la caché NuGet y el HOME (`FC_NUGET` y `FC_HOME`: `<volumen>`), con su propio nombre de contenedor (`FC_NOMBRE`: `<contenedor>`) y con los recursos y las etiquetas en `FC_DOCKER`. Los volúmenes se borraron al terminar, junto con `fc-demo-keystore`, que crea `apk`.
- **El receptor:** se levantó en el puerto 18750 en lugar del 8099 (`FC_PUERTO=18750`), publicado sólo en la IP de la máquina a la que llega el emulador (`FC_PUBLICAR_EN=<ip>`). Por eso el APK se compiló con `FC_URL_CANAL=https://receptor.example.net:18750`. `FC_TLS_DNS` llevó sólo el nombre completo.
- **Bajar el receptor:** con `docker stop fc-demo-receptor` (el contenedor tiene `--rm`), no con `bash scripts/guion.sh parar`. El paso 8 queda **SIN VERIFICAR**.
- **La versión 2** se escribió con un guion de Python que inserta la línea de §3.
- **La espera** de cada arranque fue de 50 segundos, no de 45, y `adb` fue el del contenedor del emulador. Antes del primer arranque, el emulador no tenía DNS y se usó el modo avión de §3.
- **La red del emulador se cortó dos veces.** El segundo arranque no llegó al receptor («Unable to resolve host»), y el siguiente tampoco («SinRed … Connection failure»). Se repitió el arranque hasta la consulta con «Preparado», y el arranque siguiente activó 1.1.0. Los dos intentos fallidos están en §8.6.3. En dos arranques el sistema mostró «System UI isn't responding»: se cerró el aviso antes de la captura (es del emulador, no de la app).
- **«Diagnóstico»** se leyó con `uiautomator dump`, además de la captura.

### 8.5 Hallazgos

- **H4 de §7.5 queda cerrado en la 0.1.5.** La 1.2.0 de `publicar sin-listo` se dibujó y no avisó «Listo», y a la segunda carga el teléfono volvió a 1.1.0, con la app tal como la trae la plantilla. El corte está en el paquete `UICascaron.Content.Kit` de `v0.1.5`:
  - `Demo/src/UICascaron.Content.Kit/Bridge/BridgeSession.cs` L125: `if (Estado == EstadoDelPuente.Listo && !ContentInfo.SinListo) await puente.ReadyAsync(ContentInfo.Version);`. El comentario de L122 a L124 explica el cambio: «Es un dato del ensamblado de la app, leído en tiempo de ejecución: un #if acá se evaluaba al compilar esta librería, donde la constante nunca estaba definida».
  - `Demo/src/UICascaron.Content.Kit/build/UICascaron.Content.Kit.targets` L16 a L21: con `-p:ContenidoSinListo=true`, el ensamblado de la app lleva el `AssemblyMetadata` «ContenidoSinListo». En la corrida, sólo el `GuiaMovil.Content.wasm` de la 1.2.0 lo lleva (§8.6.1).
- **R-0020:** `dotnet new` deja `scripts/*.sh` sin el permiso de ejecución. `bash scripts/guion.sh` funciona igual y, al correr, le da el permiso a `contenedor.sh` y a `imagen.sh`; `guion.sh` sigue sin él. Por eso las órdenes de la plantilla 0.1.5 empiezan con `bash`.
- **Los tokens de estilo** de la 0.1.5 cambian el color de la barra en las capturas, y el paquete de contenido tiene 50 archivos en lugar de 49.

### 8.6 Salida

> **Extracto.** Del registro del teléfono va lo mismo que en §7.6: las líneas `I/FC` con `actualizador`, `consulta (`, `Listo(`, `semilla: contenido`, `ContenidoListo`, `carga iniciada` y `sin Listo a los 10 s`. Además, en los dos intentos fallidos, la línea `ERROR consulta`.

#### 8.6.1 Paquetes, app, canal v1, APK y receptor

```text
$ bash scripts/paquetes.sh            # en Demo/ de v0.1.5
Se encontró un problema al comprobar las cargas de trabajo. Para obtener más información, ejecute "dotnet workload update".
salida/feed/UICascaron.Templates.0.1.5.nupkg
salida/feed/UICascaron.Content.Kit.0.1.5.nupkg
salida/feed/UICascaron.Core.0.1.5.nupkg
salida/feed/UICascaron.Receptor.0.1.5.nupkg
salida/feed/UICascaron.Templates.0.1.5.nupkg
salida/feed/UICascaron.Tools.0.1.5.nupkg
$ bash scripts/contenedor.sh dotnet new install feed/UICascaron.Templates.0.1.5.nupkg
Se instalarán los siguientes paquetes de plantillas:
   /work/feed/UICascaron.Templates.0.1.5.nupkg

UICascaron.Templates@0.1.5 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline
$ bash scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.
$ ls -l scripts            # en GuiaMovil, recién creada (extracto: permisos y nombre)
-rw-r--r-- contenedor.sh
-rw-r--r-- guion.sh
-rw-r--r-- imagen.sh
$ diff nuget.config.de-la-plantilla nuget.config
11,12c11
<     <add key="uicascaron" value="https://nuget.pkg.github.com/UICascaron-Framework/index.json" />
<     <!-- <add key="local" value="feed-local" /> -->
---
>     <add key="local" value="feed-local" />
16,17c15
<     <packageSource key="uicascaron"><package pattern="UICascaron.*" /></packageSource>
<     <!-- <packageSource key="local"><package pattern="UICascaron.*" /></packageSource> -->
---
>     <packageSource key="local"><package pattern="UICascaron.*" /></packageSource>
19,24d16
<   <packageSourceCredentials>
<     <uicascaron>
<       <add key="Username" value="%GITHUB_PACKAGES_USUARIO%" />
<       <add key="ClearTextPassword" value="%GITHUB_PACKAGES_TOKEN%" />
<     </uicascaron>
<   </packageSourceCredentials>
$ grep -n AvisarListoAsync src/GuiaMovil.Content/Layout/MainLayout.razor
81:        if (Sesion.Estado != EstadoDelPuente.Conectando) await Sesion.AvisarListoAsync();
$ grep -rn CONTENIDO_SIN_LISTO --exclude-dir=bin --exclude-dir=obj --exclude-dir=salida . ; echo rc=$?
rc=1
$ grep -rlas ContenidoSinListo salida/publicacion/contenido-1.1.0/ salida/publicacion/contenido-1.2.0/
salida/publicacion/contenido-1.2.0/wwwroot/_framework/GuiaMovil.Content.wasm
$ bash scripts/guion.sh claves
claves: par ECDSA P-256 de demostración generado.
  privada (NO se versiona): claves/privada-demo.pem
  pública (se versiona):    claves/publica-demo.pem
  keyId:                    demo-2026
  SPKI en base64:           MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEY318J8wuFppvASdofI/fWBZ+dCegI6ZF5j4lltTx8DIfnnGPdgo0HSrnQ4Br0Whi8e165/DEg3H8bA29JFzX3Q==
  huella sha256 del SPKI:   4a511a0aa6b4de3904491f247118926922b6efa8cb4fcfe5cbc555e8ce072567
$ bash scripts/guion.sh publicar v1

== publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Content/GuiaMovil.Content.csproj (en 5,69 s).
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
$ bash scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (521 B) firmado con demo-2026
  emitido 2026-12-11 02:01Z · expires 2027-01-10 02:01Z
  contenido: [1.0.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ bash scripts/guion.sh semilla

== semilla: salida/canal/dev/puente-1 → semilla/
semilla/.gitkeep
semilla/indice.json
semilla/indice.json.sig
semilla/paquetes/contenido-1.0.0.zip
$ bash scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-10, 1 contenido(s) y 0 definición(es) con size y sha256 correctos.
$ FC_TLS_DNS=receptor.example.net bash scripts/guion.sh tls

== tls: CA de demostración y certificado del receptor (DNS:localhost,IP:127.0.0.1,DNS:receptor.example.net)
subject=CN = receptor-didactico
X509v3 Subject Alternative Name: 
    DNS:localhost, IP Address:127.0.0.1, DNS:receptor.example.net
notAfter=Jan 10 02:01:44 2027 GMT
  Recompilá el APK («apk») para que lleve esta CA.
$ FC_RID=android-x64 FC_URL_CANAL=https://receptor.example.net:18750 bash scripts/guion.sh apk

== apk: cascarón android-x64 con el canal en https://receptor.example.net:18750
  Determinando los proyectos que se van a restaurar...
  Se ha restaurado /work/src/GuiaMovil.Shell/GuiaMovil.Shell.csproj (en 18,78 s).
  XAML source generation is enabled (MauiXamlInflator=SourceGen). This generates C# code from XAML at compile time for better performance. To disable, remove the MauiXamlInflator line from your .csproj file (reverts to configuration-based defaults: Runtime in Debug, XamlC in Release).
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll

Compilación correcta.
    0 Advertencia(s)
    0 Errores

Tiempo transcurrido 00:01:26.06
-rw-r--r-- 1 <usuario> <usuario> 53179264 dic 10 23:03 src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/com.ejemplo.guiamovil-Signed.apk
$ FC_PUERTO=18750 FC_PUBLICAR_EN=<ip> bash scripts/guion.sh servir

== servir: receptor didáctico en https://<ip>:18750 (canal en salida/canal, respuestas en salida/receptor)
{"estado":"ok","canal":"/work/salida/canal","ahora":"2026-12-11T02:04:12.0457054+00:00"}
$ ls -l scripts            # después de las órdenes de arriba (extracto: permisos y nombre)
-rwxr-xr-x contenedor.sh
-rw-r--r-- guion.sh
-rwxr-xr-x imagen.sh
```

El `diff` del `nuget.config` y los tres `grep` se corrieron al final de la corrida: el último, después de `publicar sin-listo` (§8.6.2).

#### 8.6.2 La versión 2 y `publicar sin-listo`

```text
--- el cambio en src/GuiaMovil.Content/Pages/Inicio.razor
17:<p class="fc-novedad" data-testid="novedad-v2"><strong>Novedad de la versión 2:</strong> esta línea llegó por el canal, firmada, sin pasar por la tienda.</p>
$ bash scripts/guion.sh publicar v2

== publicar v2: contenido 1.1.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.1.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.1.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.1.0.zip
  archivos: 50 (9846839 B sin comprimir), zip: 3806211 B
  sha256: ae20796d7602d4fd09c864e04ae0e608fb3ceee4ca4c00fc630adcab9ba615b5
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ bash scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (758 B) firmado con demo-2026
  emitido 2026-12-11 02:09Z · expires 2027-01-10 02:09Z
  contenido: [1.0.0+local, 1.1.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ bash scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-10, 2 contenido(s) y 0 definición(es) con size y sha256 correctos.
```

```text
$ grep -rn CONTENIDO_SIN_LISTO .  (rc 1: no está en el código de la app)
rc=1
$ bash scripts/guion.sh publicar sin-listo

== publicar sin-listo: contenido 1.2.0+local, sin AOT (P1), archivos planos (C-4)
  Determinando los proyectos que se van a restaurar...
  Todos los proyectos están actualizados para la restauración.
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  Al optimizar el tamaño de los ensamblados, es posible que cambie el comportamiento de la aplicación. Asegúrese de probarla después de su publicación. Visite https://aka.ms/dotnet-illink
  Optimización del tamaño de los ensamblados. Este proceso puede tardar un momento.
  Publishing without optimizations. Although it's optional for Blazor, we strongly recommend using `wasm-tools` workload! You can install it by running `dotnet workload install wasm-tools` from the command line.
  GuiaMovil.Content -> /work/salida/publicacion/contenido-1.2.0/
  aviso P12: optional «camera.capture» no está en el catálogo de este cascarón: el contenido oculta esa función.
empaquetar: contenido 1.2.0+local → salida/canal/dev/puente-1/paquetes/contenido-1.2.0.zip
  archivos: 50 (9846839 B sin comprimir), zip: 3806229 B
  sha256: 5f654f3b187d7c4a50bf506f62b1371535fee1d4152feb86f4cd36945fbf18b1
  compatibleConPuente: >=1.4.0 <2.0.0 (compatible en teoría con: ningún ensayo lo revalidó, P3)
  requires: []  optional: [device.info >=1.0.0 <2.0.0, network.status >=1.1.0 <2.0.0, auth.session >=1.0.0 <2.0.0, camera.capture >=1.0.0 <2.0.0]
  Sigue: «firmar» para que el índice del canal lo ofrezca.
$ bash scripts/guion.sh firmar

== firmar: índice de dev/puente-1 (expires = ahora + 30 días)
firmar: salida/canal/dev/puente-1/indice.json (995 B) firmado con demo-2026
  emitido 2026-12-11 02:15Z · expires 2027-01-10 02:15Z
  contenido: [1.0.0+local, 1.1.0+local, 1.2.0+local]
  definiciones: []
  retiradas: [] · definiciones retiradas: []
$ bash scripts/guion.sh verificar
verificar: OK — dev/puente-1, firmado por demo-2026, vence el 2027-01-10, 3 contenido(s) y 0 definición(es) con size y sha256 correctos.
```

#### 8.6.3 El teléfono, arranque por arranque

Primer arranque (v1). Después, los dos intentos sin red, el arranque en que baja v2 y el que la activa:

```text
12-11 02:07:02.415 I/FC      ( 5199): t=14567ms semilla: contenido 1.0.0+local, 0 definición(es)
12-11 02:07:15.747 I/FC      ( 5199): t=27899ms actualizador: activada la semilla 1.0.0+local
12-11 02:07:15.798 I/FC      ( 5199): t=27950ms arranque: ContenidoListo 1.0.0+local
12-11 02:07:25.959 I/FC      ( 5199): t=38111ms contenido: carga iniciada (1.0.0+local)
12-11 02:07:29.122 I/FC      ( 5199): t=41274ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:07:29.584 I/FC      ( 5199): t=41736ms puente Listo(1.0.0+local)
12-11 02:07:29.757 I/FC      ( 5199): t=41909ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.0.0+local)
---
12-11 02:09:30.863 I/FC      ( 7366): t=2134ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:09:30.863 I/FC      ( 7366): t=2135ms arranque: ContenidoListo 1.0.0+local
12-11 02:09:48.272 I/FC      ( 7366): t=19543ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:09:48.425 I/FC      ( 7366): t=19696ms ERROR consulta (ArranqueEnFrio): WebException: Unable to resolve host "receptor.example.net": No address associated with hostname
12-11 02:09:49.214 I/FC      ( 7366): t=20485ms contenido: carga iniciada (1.0.0+local)
12-11 02:09:51.839 I/FC      ( 7366): t=23110ms puente Listo(1.0.0+local)
---
12-11 02:10:26.675 I/FC      ( 7573): t=2046ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:10:26.676 I/FC      ( 7573): t=2047ms arranque: ContenidoListo 1.0.0+local
12-11 02:10:45.404 I/FC      ( 7573): t=20775ms contenido: carga iniciada (1.0.0+local)
12-11 02:10:45.848 I/FC      ( 7573): t=21219ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:10:45.941 I/FC      ( 7573): t=21312ms consulta (ArranqueEnFrio): SinRed Ninguno — dev/puente-1/indice.json: Connection failure
12-11 02:10:47.482 I/FC      ( 7573): t=22854ms puente Listo(1.0.0+local)
---
12-11 02:11:33.204 I/FC      ( 7753): t=1659ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:11:33.205 I/FC      ( 7753): t=1660ms arranque: ContenidoListo 1.0.0+local
12-11 02:11:38.553 I/FC      ( 7753): t=7008ms contenido: carga iniciada (1.0.0+local)
12-11 02:11:40.701 I/FC      ( 7753): t=9157ms puente Listo(1.0.0+local)
12-11 02:11:41.866 I/FC      ( 7753): t=10321ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
---
12-11 02:12:36.930 I/FC      ( 7910): t=5104ms actualizador: activada 1.1.0+local (desde staging)
12-11 02:12:36.930 I/FC      ( 7910): t=5104ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:12:36.935 I/FC      ( 7910): t=5109ms arranque: ContenidoListo 1.1.0+local
12-11 02:12:51.714 I/FC      ( 7910): t=19888ms contenido: carga iniciada (1.1.0+local)
12-11 02:12:54.010 I/FC      ( 7910): t=22184ms puente Listo(1.1.0+local)
12-11 02:12:54.169 I/FC      ( 7910): t=22343ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.1.0+local)
```

«Diagnóstico» después de activar v2 (`capturas/0.1.5-2-v2-current-previous.png`), desde «Huella del contrato»:

```text
Diagnóstico
Actualizar
Huella del contrato: a7d26a0e44950ba5f6bb9be626a1a6de7334225d06ad4bbd2aa8c9b31761143d
Actualizador
current / previous: 1.1.0+local / 1.0.0+local
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: ninguna
Última consulta exitosa: 2026-12-11 02:13:56
Última consulta: 02:13:56 AlDia Ninguno — contenido: al día (1.1.0+local)
Semilla del APK: revisada para 1.0.0+1@1796954802219; no se cargó en este arranque
```

`publicar sin-listo`: los arranques 1 a 4.

```text
12-11 02:15:16.804 I/FC      ( 8497): t=5199ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:15:16.830 I/FC      ( 8497): t=5324ms arranque: ContenidoListo 1.1.0+local
12-11 02:15:35.026 I/FC      ( 8497): t=23521ms contenido: carga iniciada (1.1.0+local)
12-11 02:15:35.920 I/FC      ( 8497): t=24414ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:15:37.300 I/FC      ( 8497): t=25794ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.2.0+local preparada; se activa en el próximo arranque en frío
12-11 02:15:37.861 I/FC      ( 8497): t=26356ms puente Listo(1.1.0+local)
---
12-11 02:16:13.909 I/FC      ( 8677): t=3584ms actualizador: activada 1.2.0+local (desde staging)
12-11 02:16:13.909 I/FC      ( 8677): t=3585ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:16:13.910 I/FC      ( 8677): t=3585ms actualizador: retención: borrada 1.0.0+local
12-11 02:16:13.952 I/FC      ( 8677): t=3626ms arranque: ContenidoListo 1.2.0+local
12-11 02:16:30.197 I/FC      ( 8677): t=19873ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:16:30.518 I/FC      ( 8677): t=20193ms contenido: carga iniciada (1.2.0+local)
12-11 02:16:31.008 I/FC      ( 8677): t=20684ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
---
12-11 02:17:19.851 I/FC      ( 8846): t=3353ms actualizador: 1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta
12-11 02:17:19.851 I/FC      ( 8846): t=3353ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:17:19.852 I/FC      ( 8846): t=3354ms arranque: ContenidoListo 1.2.0+local
12-11 02:17:33.096 I/FC      ( 8846): t=16598ms contenido: carga iniciada (1.2.0+local)
12-11 02:17:34.900 I/FC      ( 8846): t=18402ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
12-11 02:17:35.491 I/FC      ( 8846): t=18993ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
---
12-11 02:18:17.391 I/FC      ( 9059): t=3189ms actualizador: rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida
12-11 02:18:17.391 I/FC      ( 9059): t=3190ms actualizador: vuelve a previous 1.1.0+local
12-11 02:18:17.392 I/FC      ( 9059): t=3190ms actualizador: semilla: ya revisada para esta instalación del cascarón; no se carga
12-11 02:18:17.392 I/FC      ( 9059): t=3190ms actualizador: retención: borrada 1.2.0+local
12-11 02:18:17.392 I/FC      ( 9059): t=3190ms arranque: ContenidoListo 1.1.0+local
12-11 02:18:21.516 I/FC      ( 9059): t=7314ms contenido: carga iniciada (1.1.0+local)
12-11 02:18:23.662 I/FC      ( 9059): t=9460ms puente Listo(1.1.0+local)
12-11 02:18:23.801 I/FC      ( 9059): t=9599ms consulta (ArranqueEnFrio): Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```

«Diagnóstico» después de la vuelta atrás (`capturas/0.1.5-5-fallida-current-previous.png`), desde «Huella del contrato»:

```text
Diagnóstico
Actualizar
Huella del contrato: a7d26a0e44950ba5f6bb9be626a1a6de7334225d06ad4bbd2aa8c9b31761143d
Actualizador
current / previous: 1.1.0+local / —
Marca «pendiente»: no (el contenido avisó Listo)
En staging: nada (se activa en el próximo arranque en frío)
Fallidas en este teléfono: 1.2.0+local
Última consulta exitosa: 2026-12-11 02:18:23
Última consulta: 02:18:23 Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```

## 9. Corrida en un teléfono con UICascaron 0.5.3

La app de la plantilla `v0.5.3` repite en un teléfono real lo de §8: la app recién generada, de v1 a v2 por el canal y la vuelta atrás con `publicar sin-listo`. Las capturas anteriores son del emulador; éstas, del teléfono. Marcadores: `<pid>` es el proceso de la app en el registro.

### 9.1 Qué se corrió

- **UICascaron:** etiqueta `v0.5.3` (commit `48fd43b`). Paquetes y plantilla 0.5.3 armados con `Demo/scripts/paquetes.sh` en un feed local, sin token. Cascarón 2.4.0 (build 6), puente 2.3.0, pantallas propias, splash e ícono del estilo. La 0.5.3 corrige un defecto de la 0.5.2: por debajo de 600 px, `.fc-cabecera{overflow:hidden}` recortaba el menú ⋮ y «Diagnóstico» no se podía tocar (`git diff v0.5.2 v0.5.3`: `app.css`, la barra con `overflow` visible, y `MainLayout.razor`, la cifra del estado).
- **Teléfono:** Motorola moto g42, Android 13, arm64-v8a, WebView 159.0.8154.107, pantalla 1080×2400. Por USB.
- **App:** `GuiaMovil`, `com.ejemplo.guiamovil`, APK de Debug `android-arm64` con `FC_DESBLOQUEO=Ninguno`, 53.285.280 bytes. Receptor didáctico de la app (`guion.sh servir`) con el certificado de demostración (SAN `localhost` y `127.0.0.1`).
- **Fecha:** 2026-12-19, de 17:18 a 17:30 (hora del teléfono).

### 9.2 Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Primer arranque | Splash con el emblema del estilo sobre el color de marca | `capturas/0.5.3-telefono-1-splash.png` |
| 2. Inicio | «red: salud ok (HTTP 200)», «activada la semilla 1.0.0+local», «puente Listo(1.0.0+local)». Una sola barra arriba, la del contenido: sin barra nativa | `capturas/0.5.3-telefono-2-inicio.png` |
| 3. Menú ⋮ | Se abre entero por debajo de la barra: «Diagnóstico» primero, después «Versiones». Se toca | `capturas/0.5.3-telefono-3-menu-diagnostico.png` |
| 4. Diagnóstico | Pantalla nativa con su barra: cascarón 2.4.0 (build 6), puente 2.3.0, canal `https://localhost:18750/` | `capturas/0.5.3-telefono-4-diagnostico.png` |
| 5. `publicar v2` y dos arranques | En el primero, «1.1.0+local preparada»; en el segundo, «activada 1.1.0+local (desde staging)» y la línea de la versión 2 | `capturas/0.5.3-telefono-5-v2.png` |
| 6. Diagnóstico | «current / previous: 1.1.0+local / 1.0.0+local» | `capturas/0.5.3-telefono-6-v2-current-previous.png` |
| 7. `publicar sin-listo`, arranques 1 y 2 | «1.2.0+local preparada»; después «activada 1.2.0+local», «sin Listo a los 10 s»: se dibuja | `capturas/0.5.3-telefono-7-sin-listo-activa.png` |
| 8. Diagnóstico sin Listo | El menú ⋮ sigue llevando a «Diagnóstico»: «Marca «pendiente»: 1.2.0+local» | `capturas/0.5.3-telefono-8-sin-listo-diagnostico.png` |
| 9. Arranques 3 y 4 | «sigue pendiente de Listo (1 de 2)»; después «rollback… queda como fallida», «vuelve a previous 1.1.0+local», «Rechazado FallidaLocal» | `capturas/0.5.3-telefono-9-vuelve-a-1.1.0.png` |
| 10. Diagnóstico | «current / previous: 1.1.0+local / —», «Fallidas en este teléfono: 1.2.0+local» | `capturas/0.5.3-telefono-10-fallida-current-previous.png` |

La barra de estado de las capturas está en el modo demo del sistema (reloj fijo en 12:00, sin notificaciones). Las capturas 5 y 9 son el mismo archivo byte a byte (igual SHA-256): las dos muestran el contenido 1.1.0+local, la pantalla no cambió entre esos dos pasos y el reloj está fijo.

### 9.3 Las órdenes, como las corre el lector

Con el teléfono por USB en la misma máquina que el receptor: `adb reverse` hace que `localhost:18750` del teléfono sea el puerto 18750 de esa máquina, sin DNS ni túnel.

```bash
# 1 a 3. La app con la plantilla 0.5.3, claves, contenido v1, semilla y verificación (como en §8.3, con 0.5.3)
bash scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3
bash scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cd GuiaMovil
for p in claves "publicar v1" firmar semilla verificar tls; do bash scripts/guion.sh $p; done   # tls: SAN localhost y 127.0.0.1

# 4. Receptor, reenvío del teléfono y APK
FC_PUERTO=18750 bash scripts/guion.sh servir
adb reverse tcp:18750 tcp:18750
FC_DESBLOQUEO=Ninguno FC_RID=android-arm64 FC_URL_CANAL=https://localhost:18750 bash scripts/guion.sh apk
bash scripts/guion.sh instalar

# 5 a 8. v2 y sin-listo como en §8.3; cada arranque en frío y «Diagnóstico» (menú ⋮) como en §3
# 9. Al terminar
adb reverse --remove tcp:18750
bash scripts/guion.sh parar
```

### 9.4 Diferencias entre la corrida y las órdenes del lector

- **El adb y el receptor estaban en máquinas distintas.** El teléfono estaba por USB en una máquina y el receptor en otra. `adb reverse` lleva el puerto a la máquina del servidor adb, así que un túnel ssh (`ssh -R 127.0.0.1:18750:127.0.0.1:18750`) unió el 18750 de esa máquina con el del receptor. Para la app da lo mismo: ve `https://localhost:18750`.
- **Instalar:** con `adb install -r` y `am start`, no con `guion.sh instalar` (que llama a `adb` directo). Esa orden queda **SIN VERIFICAR**.
- **Paquetes:** feed local y `nuget.config` con la fuente `local`, como en §8.4; `dotnet new install` con la ruta del `.nupkg`. Con token: **SIN VERIFICAR**.
- **El receptor** corrió con `FC_INGRESO=Api`, para EJ-N13.9 §9; el canal no pide cuenta y esta app es la de `FC_INGRESO=Ninguno`. Los nombres de Docker llevaron un prefijo propio (`FC_PREFIJO`).
- **La espera** de cada arranque fue de 40 s. «Diagnóstico» se abrió con dos toques (⋮ y la opción) y se leyó también con `uiautomator dump`.

### 9.5 Hallazgos

- **El menú ⋮ de la 0.5.3 se toca en el teléfono** (1080 px de ancho con la densidad del teléfono, por debajo de 600 px CSS): el panel sale entero y «Diagnóstico» abre la pantalla. El defecto de la 0.5.2 no aparece.
- **C-1 cumple:** cada pantalla muestra una sola barra arriba (Inicio, la del contenido; Diagnóstico, la nativa).
- **C-31, en parte:** sin barra nativa en ninguna fase, y con el contenido sin Listo el menú del contenido sigue llevando a «Diagnóstico» (paso 8). Un contenido que no se dibuja no tiene ese camino: no se probó.
- **El título de Diagnóstico se corta** («Diagnóst…») con «Actualizar» a la derecha.
- **adb reverse anda en el teléfono:** la primera consulta ya fue «salud ok (HTTP 200)».

### 9.6 Salida

> **Extracto.** Líneas `I/FC` de `actualizador`, `consulta (`, `Listo(` y `sin Listo` de los arranques 2 a 7 (pasos 5, 7 y 9).

```text
I/FC      (<pid>): t=7891ms puente Listo(1.0.0+local)
I/FC      (<pid>): t=11671ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.1.0+local preparada; se activa en el próximo arranque en frío
I/FC      (<pid>): t=3628ms actualizador: activada 1.1.0+local (desde staging)
I/FC      (<pid>): t=7619ms puente Listo(1.1.0+local)
I/FC      (<pid>): t=8076ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.1.0+local)
I/FC      (<pid>): t=7945ms puente Listo(1.1.0+local)
I/FC      (<pid>): t=11986ms consulta (ArranqueEnFrio): Preparado Ninguno — contenido: 1.2.0+local preparada; se activa en el próximo arranque en frío
I/FC      (<pid>): t=3660ms actualizador: activada 1.2.0+local (desde staging)
I/FC      (<pid>): t=3660ms actualizador: retención: borrada 1.0.0+local
I/FC      (<pid>): t=14009ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
I/FC      (<pid>): t=14494ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
I/FC      (<pid>): t=3465ms actualizador: 1.2.0+local sigue pendiente de Listo (1 de 2 cargas sin Listo); se reintenta
I/FC      (<pid>): t=13816ms contenido: consulta del arranque en frío (sin Listo a los 10 s)
I/FC      (<pid>): t=14298ms consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.2.0+local)
I/FC      (<pid>): t=3693ms actualizador: rollback: 1.2.0+local empezó a cargar 2 veces sin confirmar Listo; queda como fallida
I/FC      (<pid>): t=3693ms actualizador: vuelve a previous 1.1.0+local
I/FC      (<pid>): t=3693ms actualizador: retención: borrada 1.2.0+local
I/FC      (<pid>): t=7842ms puente Listo(1.1.0+local)
I/FC      (<pid>): t=8378ms consulta (ArranqueEnFrio): Rechazado FallidaLocal — contenido: 1.2.0+local ya falló en este teléfono; no se reinstala
```
