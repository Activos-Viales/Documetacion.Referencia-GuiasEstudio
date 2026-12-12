# EJ-N13.9 · Red y cuenta: sin red, con red y sin servidor — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. La cuenta: lo que se capturó y lo que no
5. Diferencias entre la corrida y las órdenes del lector
6. Hallazgos (para UICascaron)
7. Salida completa

## 1. Qué se corrió

La misma app de EJ-N13.7 (`GuiaMovil`, ya en el contenido 1.1.0), sin red, con red y sin servidor, y de nuevo con servidor; y lo que el cascarón dice de la cuenta. Es la parte de red del ejercicio 10 de la guía del framework (`Developer-Guide.md`, «Red y cuenta»), adaptada a la app de la plantilla, que guarda notas en la base del teléfono.

- **UICascaron:** etiqueta `v0.1.2` (commit `fc9615f`) del repo público `UICascaron-Framework/UICascaron`. Paquetes `UICascaron.Core`, `UICascaron.Content.Kit`, `UICascaron.Tools` y `UICascaron.Templates` 0.1.2, armados con `Demo/scripts/paquetes.sh` en un feed local (ver «Diferencias»).
- **SDK y compilación:** la imagen de compilación del framework, `fc-demo-build:f327f6144f9b` (receta `Demo/contenedor/Dockerfile` de `v0.1.2`: `mcr.microsoft.com/dotnet/sdk:10.0.400-noble`, workload set 10.0.400.1 con maui-android 10.0.20, JDK 17, plataformas Android 35 y 36). `global.json` de la app: SDK 10.0.400 con `latestPatch`. El `global.json` y el `Directory.Packages.props` de la raíz de este repositorio no aplican: la app la genera la plantilla fuera de él.
- **Emulador:** imagen de contenedor `android-emu:local`; Android 13, API 33, x86_64 (`google/sdk_gphone64_x86_64/emu64x:13/TE1A.240213.009`), 4 GB, pantalla 540×1200, WebView `com.google.android.webview` 109.0.5414.123 (la app pide 94 o más).
- **App:** `GuiaMovil`, paquete `com.ejemplo.guiamovil`, cascarón 1.0.0 (build 1), puente 1.4.0. APK de Debug, `android-x64`, 53.166.976 bytes.
- **Fecha:** 2026-12-09.

## 2. Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Modo avión | «red: SinRed (señal SistemaSinRed; sistema sin internet)». Banda «Sin conexión. Lo que hagas se guarda y se envía cuando vuelva.» y, abajo, «Sin red: se guarda y se envía después» | `capturas/1-sin-red.png` |
| 2. Guardar una nota sin red | «Notas guardadas: 1»: `documentos.guardar` es «SoloLocal» y sigue permitida sin red | `capturas/2-sin-red-nota-guardada.png` |
| 3. Vuelve la red, sin receptor | «red: RedSinServidor» y «salud falla (HttpRequestException: Connection failure)». Banda «Sin acceso al servidor. Hay red pero el servidor no responde. Reintentando…» | `capturas/3-red-sin-servidor.png` |
| 4. Vuelve el receptor | Sin tocar la app: «red: salud ok (HTTP 200)» y «red: EnLinea». La nota sigue ahí | `capturas/4-vuelve-en-linea.png` |
| 5. La cuenta | En «Diagnóstico», sección «Red»: «Acción sesion.ingresar: SoloEnLinea: bloqueada — Esta app no usa cuenta». Outbox: «Pendientes de envío: 0», «En carta muerta: 0» | `capturas/5-cuenta.png` |

Las capturas 2 a 5 se tomaron con `adb shell wm density 200` para que entre la pantalla entera del contenido; al final, `wm density reset`. En la captura 5 se tapó la dirección del receptor, en la línea «Chequeo de salud».

## 3. Las órdenes

Los pasos 1 a 6 de EJ-N13.7 (`../EJ-N13.7-V1-A-V2/SALIDA.md` §3) dejan la app instalada y en línea. Después:

```bash
adb shell cmd connectivity airplane-mode enable      # paso 1: sin red
# paso 2: tocar «Guardar una nota»
docker stop receptor-guiamovil                       # paso 3: sin servidor…
adb shell cmd connectivity airplane-mode disable     # …pero con red
# paso 4: volver a levantar el receptor (el docker run del paso 5 de EJ-N13.7); la app vuelve sola a «En línea»
# paso 5: tocar «Diagnóstico» y bajar hasta «Red»
adb exec-out screencap -p > captura.png              # en cada paso
```

## 4. La cuenta: lo que se capturó y lo que no

- **Capturado:** sin un emisor OIDC al compilar, la app de la plantilla no usa cuenta. El cascarón lo dice en «Diagnóstico» («Esta app no usa cuenta») y lo registra en cada cambio de red: `acciones: … sesion.ingresar=no`.
- **No capturado:** el ingreso con cuenta del ejercicio 10 (emisor Keycloak de ensayo, `encuestador`, `FC_OIDC_EMISOR` al servir y al compilar, bloqueo y desbloqueo con la seguridad del teléfono) necesita el contenedor de Keycloak del framework (`infra/keycloak/keycloak.sh`), que esta corrida no tenía autorizado. Queda **SIN CAPTURA**.
- **Sin outbox:** la app de la plantilla no trae un formulario que encole envíos: «Por enviar» queda en 0 en todos los pasos, y lo que se guarda sin red es una nota local, no un envío pendiente.

## 5. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** la corrida no usó GitHub Packages ni token. Armó un feed local con `scripts/paquetes.sh` desde `v0.1.2` y en el `nuget.config` de la app habilitó las dos líneas comentadas del feed `local` y quitó la fuente `uicascaron` y sus credenciales (lo que el propio archivo indica para probar sin publicar). Los pasos 1 y 2 tal como los escribe el lector, con token, quedan **SIN VERIFICAR** en esta corrida.
- **Dónde corre .NET:** todo `dotnet` corrió dentro de `fc-demo-build`, con la app montada; `scripts/guion.sh` se llamó con `C=env` porque ya estaba dentro del contenedor. Para el lector, `dotnet new` necesita .NET 10 en su máquina, o correrlo con `../UICascaron/Demo/scripts/contenedor.sh`.
- **El APK:** la corrida llamó a `dotnet build` con las mismas propiedades que arma `guion.sh apk` (`-p:RuntimeIdentifier=android-x64 -p:AndroidPackageFormat=apk -p:FcCanal=dev -p:FcCanalUrl=https://<HOST>:<puerto>`).
- **El puerto:** la corrida usó otro puerto en lugar del 8099; da lo mismo mientras el APK, el certificado y el receptor usen el mismo.
- **adb:** la corrida usó el `adb` del contenedor del emulador (`docker exec <emulador> adb …`); el lector usa el suyo.
- **Lo tapado:** en las salidas, el nombre del servidor va como `<HOST>`. Las líneas `source: https://<ip>/…` del registro son el origen local del WebView dentro del teléfono.

## 6. Hallazgos (para UICascaron)

- **H1. Con guion en el nombre, el guion de la app no encuentra sus proyectos.** `dotnet new uicascaron-app -n guia-movil --prefijo com.ejemplo` crea `src/guia-movil.Content` y `src/guia-movil.Shell` (y el paquete `com.ejemplo.guiamovil`, bien saneado), pero `scripts/guion.sh` queda con `CONTENIDO="${FC_CONTENIDO:-src/guia_movil.Content}"` y `CASCARON="${FC_CASCARON:-src/guia_movil.Shell}"`. `scripts/guion.sh publicar v1` falla:
  ```
  == publicar v1: contenido 1.0.0+local, sin AOT (P1), archivos planos (C-4)
  MSBUILD : error MSB1009: El archivo de proyecto no existe.
  Modificador: src/guia_movil.Content
  ```
  Por eso la app se llama `GuiaMovil`. Otra salida, sin probar: definir `FC_CONTENIDO` y `FC_CASCARON`.
- **H2. La barra del cascarón dice «UICascaron»**, no el nombre de la app (texto de la barra: «UICascaron · contenido 1.1.0+local»; en pantalla, «UICasc…»).
- **H3. `guion.sh servir` no anda en la app de plantilla:** compila `tools/UICascaron.Receptor`, que la app no trae (lectura del guion, no se corrió). Por eso el paso 5 usa el receptor del repositorio del framework.
- **La 0.1.2 pasó por el emulador:** la app de la plantilla 0.1.2 arrancó, llegó a «Listo» y a «En línea». La receta de UICascaron decía que hasta ahora sólo la 0.1.1 había pasado por él.

## 7. Salida completa

El build y la instalación son los de EJ-N13.7 (`../EJ-N13.7-V1-A-V2/SALIDA.md` §6.1). El registro de la app, filtrado como en EJ-N13.7 (`I/FC|FC-MARCA|AndroidRuntime`), desde cada paso:

### 7.1 Paso 1: modo avión

```text
12-09 05:24:37.424 I/AndroidRuntime( 3648): VM exiting with result code 0, cleanup skipped.
12-09 05:24:38.330 I/FC      ( 7107): t=61291ms red: sistema sin internet, perfiles []
12-09 05:24:38.330 I/FC      ( 7107): t=61291ms red: SinRed (señal SistemaSinRed; sistema sin internet)
12-09 05:24:38.330 I/FC      ( 7107): t=61291ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no
12-09 05:24:38.466 I/AndroidRuntime( 7309): VM exiting with result code 0, cleanup skipped.
```

### 7.2 Paso 3: red sin servidor

```text
12-09 05:25:53.113 I/FC      ( 7107): t=136074ms red: sistema con internet, perfiles [WiFi]
12-09 05:25:53.113 I/FC      ( 7107): t=136074ms red: RedSinServidor (señal SistemaConRed; sistema con internet)
12-09 05:25:53.114 I/FC      ( 7107): t=136075ms acciones: documentos.guardar=sí, formulario.enviar=pendiente, outbox.enviarAhora=no, sesion.ingresar=no, referencias.actualizar=no
12-09 05:25:53.154 I/FC      ( 7107): t=136115ms red: salud falla (HttpRequestException: Connection failure)
12-09 05:26:08.189 I/FC      ( 7107): t=151150ms red: salud falla (HttpRequestException: Connection failure)
```

### 7.3 Paso 4: vuelve el receptor

```text
12-09 05:26:28.824 I/FC      ( 7107): t=171785ms red: salud ok (HTTP 200)
12-09 05:26:28.824 I/FC      ( 7107): t=171785ms red: EnLinea (señal SaludOk; sistema con internet)
12-09 05:26:28.824 I/FC      ( 7107): t=171785ms outbox: volvió el servidor; se envía lo pendiente
12-09 05:26:28.825 I/FC      ( 7107): t=171786ms acciones: documentos.guardar=sí, formulario.enviar=sí, outbox.enviarAhora=sí, sesion.ingresar=no, referencias.actualizar=sí
```
