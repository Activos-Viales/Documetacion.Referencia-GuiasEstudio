# EJ-N13.9 · Red y cuenta: sin red, con red y sin servidor — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las órdenes
4. La cuenta: lo que se capturó y lo que no
5. Diferencias entre la corrida y las órdenes del lector
6. Hallazgos (para UICascaron)
7. Salida completa
8. El ingreso con cuenta, sin Keycloak (UICascaron 0.2.0)
9. Corrida en un teléfono con UICascaron 0.5.3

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

## 8. El ingreso con cuenta, sin Keycloak (UICascaron 0.2.0)

Desde la 0.2.0, el ingreso con cuenta no necesita un emisor OIDC: con `FC_INGRESO=Api`, el receptor didáctico hace también de API del producto. Guarda las cuentas en `salida/cuentas.json` (sólo los hashes) y emite su propio token, opaco (ADR-0002, pieza B). Esta sección lo corre fuera del teléfono, con `curl`: el ingreso que funciona y dos rojos que muestran que corta. El ingreso en el teléfono (formulario, sesión iniciada y desbloqueo) no está acá. Keycloak y `FC_INGRESO=Oidc` quedan como teoría: compilan, pero no se verificaron.

- **UICascaron:** etiqueta `v0.2.0` (commit `252f9ca`). Paquetes `UICascaron.Core`, `.Content.Kit`, `.Tools`, `.Receptor` y `.Templates` 0.2.0, armados con `Demo/scripts/paquetes.sh` en un feed local. Puente 2.0.0.
- **SDK:** `fc-demo-build:f327f6144f9b` (receta `Demo/contenedor/Dockerfile` de `v0.2.0`, la misma huella que en §1: `mcr.microsoft.com/dotnet/sdk:10.0.400-noble`). `global.json` de la app: SDK 10.0.400 con `latestPatch`.
- **App:** `dotnet new uicascaron-app -n GuiaMovil`, recién generada con la plantilla 0.2.0. Para esto no hace falta la app de EJ-N13.7 ni el APK.
- **Fecha:** 2026-12-18.

### 8.1 Las órdenes

Desde la raíz de la app:

```bash
bash scripts/guion.sh cuenta-nueva encuestador "Encuestador"   # anotá la clave: se muestra una sola vez
FC_INGRESO=Api bash scripts/guion.sh servir                     # receptor con --ingreso-api salida/cuentas.json
U=http://localhost:8099                                         # con «guion.sh tls»: https://… y --cacert claves/tls/ca_demo_tls.crt
curl -i -X POST -H 'Content-Type: application/json' \
     -d '{"usuario":"encuestador","clave":"<clave>"}' $U/sesion/ingreso             # 200 y el token
curl -i -X POST -H 'Content-Type: application/json' \
     -d '{"usuario":"encuestador","clave":"no-es-la-clave"}' $U/sesion/ingreso      # 401: corta
curl -i $U/respuestas                                                               # 401: sin sesión
curl -i -H "Authorization: Bearer <accessToken>" $U/respuestas                      # 200
```

| Paso | Qué tiene que pasar |
|---|---|
| `cuenta-nueva` | `cuenta «encuestador» (id u-…) guardada en …/salida/cuentas.json` y la clave, una sola vez |
| Ingreso con la clave | `HTTP/1.1 200 OK`, `Cache-Control: no-store`, `accessToken` (300 s), `renovacion` (8 h) y el usuario |
| Clave equivocada | `HTTP/1.1 401 Unauthorized`, `{"error":"credenciales"}` (el mismo 401 si lo que está mal es el usuario) |
| Sin sesión | `HTTP/1.1 401 Unauthorized` en `GET /respuestas`; con `curl -f`, rc 22 |
| Con el token | `HTTP/1.1 200 OK` y lo recibido de ese dueño (vacío) |

### 8.2 Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** igual que en §5: feed local y `nuget.config` con la fuente `local` (`feed-local`), sin la fuente `uicascaron` y sin sus credenciales. Con token, desde GitHub Packages: **SIN VERIFICAR**.
- **`servir`:** la corrida no llamó a `guion.sh servir`, porque usa un nombre de contenedor fijo (`fc-demo-receptor`) y lo borra antes de levantarlo. Corrió lo mismo que arma `servir` con `FC_INGRESO=Api`, por `scripts/contenedor.sh` y con otro nombre: `dotnet tool run uicascaron-receptor --urls http://0.0.0.0:8099 --canal salida/canal --datos salida/receptor --ingreso-api salida/cuentas.json`, con `-d`.
- **El puerto y el esquema:** se publicó otro puerto en vez del 8099, sólo en loopback, y sin `guion.sh tls`, así que fue HTTP. Para `curl` da lo mismo. El teléfono pide HTTPS.
- **Lo tapado:** en la salida, los dos tokens van como `<token>` y la clave como `<CLAVE>`. Faltan los encabezados `Date` y `Server`. El `rc=0` de los pasos 1 a 4 es el de `curl` sin `-f`, que no falla por un 401: el corte se ve en la línea `HTTP/1.1`. El paso 5 repite los dos rojos con `-f`.

### 8.3 Salida

```text
== cuenta-nueva: «encuestador» en salida/cuentas.json (anotá la clave: se muestra una sola vez)
cuenta «encuestador» (id u-bf6e7157e2c7c43c) guardada en /work/salida/cuentas.json
clave (se muestra una sola vez; si se pierde, se vuelve a correr este comando): <CLAVE>
```

```text
### 1 ingreso bien
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Cache-Control: no-store
{"accessToken":"<token>","expiraEn":300,"renovacion":"<token>","renovacionExpiraEn":28800,"usuario":{"id":"u-bf6e7157e2c7c43c","nombre":"Encuestador"}}
rc=0
### 2 clave equivocada
HTTP/1.1 401 Unauthorized
Content-Type: application/json; charset=utf-8
Cache-Control: no-store
{"error":"credenciales"}
rc=0
### 3 GET /respuestas sin sesion
HTTP/1.1 401 Unauthorized
Content-Length: 0
rc=0
### 4 GET /respuestas con el token
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
{
  "aceptadas": [],
  "cartaMuerta": [],
  "reenviosQueNoSeDuplicaron": 0
}
rc=0
### 5 los dos rojos con curl -f (clave equivocada; GET /respuestas sin sesión)
curl: (22) The requested URL returned error: 401
rc=22
curl: (22) The requested URL returned error: 401
rc=22

# registro del receptor
Now listening on: http://0.0.0.0:8099
ingreso api: entró u-bf6e7157e2c7c43c
ingreso api: credenciales rechazadas
ingreso api: credenciales rechazadas
```

## 9. Corrida en un teléfono con UICascaron 0.5.3

La app de EJ-N13.7 §9 (plantilla `v0.5.3`, mismo teléfono y mismo receptor, ya en el contenido 1.1.0) sin servidor y de vuelta en línea; el ingreso con cuenta (`FC_INGRESO=Api`); la cámara con el contenido v1 de EJ-N13.3, y el desbloqueo del sistema sin PIN (con el PIN se verificó después, en §9.7). Marcadores: `<pid>` es el proceso de la app.

### 9.1 Qué se corrió

- **UICascaron, teléfono y receptor:** los de EJ-N13.7 §9.1 (`v0.5.3`, `48fd43b`; moto g42, Android 13, arm64-v8a, WebView 159.0.8154.107). El receptor, con `FC_INGRESO=Api` y una cuenta descartable de `guion.sh cuenta-nueva`.
- **Tres APK con la misma llave:** `FC_INGRESO=Ninguno FC_DESBLOQUEO=Ninguno` (53.285.280 B), `FC_INGRESO=Api` (52.950.534 B) y `FC_DESBLOQUEO=Sistema` (53.285.357 B), instalados uno encima del otro.
- **El contenido de la cámara:** el contenido v1 de EJ-N13.3 (`Demo/src/UICascaron.Content` de `v0.5.3`, con Formulario y Actas) publicado por el canal de la app como 1.3.0, con su definición `poc-formulario` v1.
- **Fecha:** 2026-12-19, de 17:30 a 17:49 (hora del teléfono).

### 9.2 Resultado, paso por paso

| Paso | Qué pasa | Captura |
| --- | --- | --- |
| 1. Sin servidor | `guion.sh parar`: «salud falla», «red: RedSinServidor». Banda «Sin acceso al servidor. Hay red pero el servidor no responde. Reintentando…»; la nota se guarda igual («Notas guardadas: 1») | `capturas/0.5.3-telefono-1-sin-servidor-nota-guardada.png` |
| 2. Vuelve el receptor | `guion.sh servir`: a los 14 s, «salud ok (HTTP 200)», «red: EnLinea», sin tocar la app | `capturas/0.5.3-telefono-2-vuelve-en-linea.png` |
| 3. Ingreso (APK `Api`) | «Ingresá con tu cuenta», usuario y clave | `capturas/0.5.3-telefono-3-ingreso.png` |
| 4. Sesión | `POST /sesion/ingreso` → 200; «sesión: Encuestador» y «Cerrar sesión» en Inicio | `capturas/0.5.3-telefono-4-sesion.png` |
| 5. Diagnóstico, «Red» | «Acción sesion.ingresar: SoloEnLinea: bloqueada — Ya ingresaste» y las llamadas a la API | `capturas/0.5.3-telefono-5-diagnostico-red.png` |
| 6. Contenido de EJ-N13.3 | Dos arranques: «activada 1.3.0+local», «definición poc-formulario v1: al día». Navegación abajo con Inicio, Formulario y Actas | `capturas/0.5.3-telefono-6-contenido-ej-n13.3.png` |
| 7. «Agregar foto», primera vez | El diálogo del sistema para la cámara | `capturas/0.5.3-telefono-7-camara-permiso-del-sistema.png` |
| 8. «No permitir» | «cámara: permiso Camera → Negado»; banda «Sin permiso para la cámara» | `capturas/0.5.3-telefono-8-camara-negada.png` |
| 9. Segunda vez | El cascarón explica antes («Permiso para la cámara», «Ahora no» y «Continuar»). «Ahora no» deja la misma banda del paso 8 | `capturas/0.5.3-telefono-9-camara-ahora-no-o-continuar.png` |
| 10. Permitir y cancelar | «Continuar», «Solo esta vez»: «Concedido»; se abre la cámara y se vuelve sin sacar foto: «cámara: la persona canceló», sin foto ni banda | `capturas/0.5.3-telefono-10-camara-cancelada.png` |
| 11. Desbloqueo `Sistema`, sin PIN | Abre el pedido del sistema «Usar la seguridad del teléfono». Las capturas de la app salen vacías (0 bytes, FLAG_SECURE) | — |

### 9.3 Las órdenes, como las corre el lector

Las de EJ-N13.7 §9.3 dejan la app instalada y en línea, con el teléfono por USB en la máquina del receptor (`adb reverse tcp:18750 tcp:18750`, `FC_URL_CANAL=https://localhost:18750`). Después:

```bash
bash scripts/guion.sh parar                       # paso 1: sin servidor; tocar «Guardar una nota»
FC_PUERTO=18750 bash scripts/guion.sh servir      # paso 2: vuelve solo a «En línea»
# pasos 3 a 5: la cuenta
bash scripts/guion.sh cuenta-nueva encuestador "Encuestador"   # anotá la clave: se muestra una sola vez
bash scripts/guion.sh parar
FC_INGRESO=Api FC_PUERTO=18750 bash scripts/guion.sh servir
FC_INGRESO=Api FC_RID=android-arm64 FC_URL_CANAL=https://localhost:18750 bash scripts/guion.sh apk
bash scripts/guion.sh instalar
# paso 11: el desbloqueo del sistema (el teléfono necesita bloqueo de pantalla)
FC_DESBLOQUEO=Sistema FC_RID=android-arm64 FC_URL_CANAL=https://localhost:18750 bash scripts/guion.sh apk
bash scripts/guion.sh instalar
adb logcat -d -v time | grep 'I/FC'
```

### 9.4 Diferencias entre la corrida y las órdenes del lector

- **El adb y el receptor en máquinas distintas,** unidas por un túnel ssh, como en EJ-N13.7 §9.4. Instalar fue con `adb install -r`: `guion.sh instalar` queda **SIN VERIFICAR**.
- **El receptor** corrió con `FC_INGRESO=Api` desde el principio, y la cuenta se creó antes. Al terminar se borraron la cuenta (`salida/cuentas.json`) y la clave.
- **Sin red (modo avión) no se corrió:** el teléfono no era de pruebas y no se tocó su red. Sólo «sin servidor».
- **El contenido de EJ-N13.3** se copió en la app como un segundo proyecto de contenido (`FC_CONTENIDO=src/Poc.Content`), con los `ProjectReference` cambiados por el paquete `UICascaron.Content.Kit`, y se publicó como 1.3.0 (`versionado/contenido.json` en 1.3.0 durante `publicar v1`) con `FC_DEFINICION=poc-formulario guion.sh definicion v1`. El lector no tiene este paso: la plantilla no trae el Formulario. Por eso las capturas 6 a 10 muestran la cabecera oscura y la tarjeta «Novedades»: el `.csproj` de ese contenido enciende la variante con novedades desde la versión 1.1.0 (`UICascaron.Content.csproj` en `v0.5.3`, L44-L45; `VarianteDeLaPoc.cs`, L4).
- **La foto no se sacó:** no hubo autorización. El envío con foto y el `PUT` de fotos quedan **SIN VERIFICAR** en el teléfono.
- **El desbloqueo correcto** queda **SIN VERIFICAR** en esta corrida: no se ingresó ninguna credencial del teléfono (se verificó después, en §9.7). Las capturas de la app con `Sistema` salen vacías por FLAG_SECURE; el paso 11 se documenta con el registro.

### 9.5 Hallazgos

- **adb reverse anda en el teléfono** también con la cuenta: el ingreso, la salud y el canal pasaron por `localhost:18750`.
- **C-16 cumple:** con el teclado abierto, el campo con foco quedó entero sobre el teclado (Edad, Nombre y Medida del Formulario; la clave del ingreso): el campo baja a 1.446 px como máximo y el teclado empieza en 1.522 px (1.409 px en el ingreso).
- **El botón «Ingresar» queda debajo del pie fijo** («En línea», «Por enviar», versión) en la pantalla del teléfono: hay que desplazar para tocarlo.
- **La sesión no sobrevive a un arranque en frío:** después de reiniciar la app, vuelve «Ingresá con tu cuenta».
- **«-32003» no se ve:** la banda dice el motivo a la persona; el código (`PermisoDenegado`) queda en el puente y no sale en el registro `FC`.
- **Con la cámara abierta, el sistema mató la app** la primera vez (`lowmemorykiller`, `oom_score_adj` 700, 283.720 kB). Al volver arrancó en frío; el formulario siguió en el paso 2. El reintento llegó a «la persona canceló».
- **El autocompletado del teclado del teléfono** ofreció un usuario guardado en el campo «Usuario». Hubo un ingreso con 401 antes del correcto (paso 5, «401 … 31 B»). En un teléfono de campo compartido, conviene `autocomplete="off"` o la marca de Android para no autocompletar.

### 9.6 Salida

```text
I/FC (<pid>): red: salud falla (WebException: connection closed)
I/FC (<pid>): red: RedSinServidor (señal SaludFalla; sistema con internet)
I/FC (<pid>): red: salud ok (HTTP 200)
I/FC (<pid>): red: EnLinea (señal SaludOk; sistema con internet)
receptor: ingreso api: entró u-…; POST /sesion/ingreso - 200
I/FC (<pid>): actualizador: activada 1.3.0+local (desde staging)
I/FC (<pid>): consulta (ArranqueEnFrio): AlDia Ninguno — contenido: al día (1.3.0+local); definición poc-formulario v1: al día
I/FC (<pid>): cámara: permiso Camera → Negado
I/FC (<pid>): cámara: permiso Camera → Concedido
I/FC (<pid>): cámara: la persona canceló
# FC_DESBLOQUEO=Sistema, sin PIN
I/FC (<pid>): sesión: al arrancar Bloqueada
I/FC (<pid>): sesión: pantalla propia DesbloqueoPage
I/FC (<pid>): contenido: carga iniciada con la app bloqueada (1.3.0+local); cuenta al desbloquear si no llegó Listo
```

### 9.7 El desbloqueo con Sistema

La misma app, ahora con el teléfono protegido por un PIN (bloqueo de pantalla), sin receptor. El APK de `Sistema` se instaló encima del de `Ninguno`, con la misma llave, sin desinstalar; al final se volvió a instalar encima el de `Ninguno`.

```bash
# el teléfono tiene bloqueo de pantalla (PIN)
FC_DESBLOQUEO=Sistema FC_RID=android-arm64 FC_URL_CANAL=https://localhost:18750 bash scripts/guion.sh apk
bash scripts/guion.sh instalar                    # encima de la app ya instalada
adb logcat -c; adb shell am start -n com.ejemplo.guiamovil/crc6482ae131911b528f2.MainActivity
# en el diálogo del sistema, el PIN del teléfono y Enter
adb logcat -d -v time | grep 'I/FC' | grep 'sesión'
adb shell am force-stop com.ejemplo.guiamovil     # y abrir de nuevo
FC_DESBLOQUEO=Ninguno FC_RID=android-arm64 FC_URL_CANAL=https://localhost:18750 bash scripts/guion.sh apk
bash scripts/guion.sh instalar
```

| Paso | Qué pasa |
| --- | --- |
| 1. Abrir | Al frente, la ventana `BiometricPrompt` del sistema: «Usar la seguridad del teléfono», «Confirmá para proteger la app con la seguridad de este teléfono.» y el campo del PIN, con el foco. La app queda detrás («al arrancar Bloqueada», `DesbloqueoPage`) |
| 2. Cancelar | En Android 13, con PIN, el diálogo ocupa la pantalla entera y no tiene botón «Cancelar» ni zona libre fuera del panel; tocar fuera del campo no lo cierra. Cancelar con Atrás no se probó: **SIN VERIFICAR** |
| 3. El PIN del teléfono | «cofre configurado», «puerta abierta con la seguridad del teléfono», `Bloqueada --DesbloqueoExitoso--> Activa`. Inicio se lee entero (`uiautomator dump`): «Inicio», «Novedades de esta versión», contenido 1.3.0+local y la banda «Sin acceso al servidor», porque no hay receptor. Inicio no necesita el receptor. La captura de pantalla sale vacía (0 bytes): FLAG_SECURE |
| 4. Cerrar y abrir | `am force-stop` y abrir: «al arrancar Bloqueada» y otra vez el diálogo, ahora «Desbloquear» y «Usá la seguridad del teléfono para entrar.». Sin el PIN, `am force-stop` cierra la app y el diálogo se va con ella |
| 5. `Ninguno` encima | Se instala sin desinstalar y queda cerrada |

```text
# 1. primer arranque
I/FC (<pid>): sesión: al arrancar Bloqueada
I/FC (<pid>): sesión: pantalla propia DesbloqueoPage
# 3. el PIN del teléfono
I/FC (<pid>): sesión: cofre configurado (clave de datos nueva, sellada por la clave del sistema)
I/FC (<pid>): sesión: puerta abierta con la seguridad del teléfono
I/FC (<pid>): sesión: Bloqueada --DesbloqueoExitoso--> Activa
# 4. después de am force-stop
I/FC (<pid>): sesión: al arrancar Bloqueada
I/FC (<pid>): sesión: pantalla propia DesbloqueoPage
```
