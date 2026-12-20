# EJ-N13.12 · Un toque crea el hallazgo, y la alerta — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Las órdenes](#3-las-órdenes)
4. [Diferencias entre la corrida y las órdenes del lector](#4-diferencias-entre-la-corrida-y-las-órdenes-del-lector)
5. [La comprobación del sobre](#5-la-comprobación-del-sobre)
6. [Salida completa](#6-salida-completa)

## 1. Qué se corrió

- **UICascaron:** etiqueta `v0.5.3` (commit `48fd43b`), puente 2.3.0. Plantilla `UICascaron.Templates@0.5.3`, sin token, desde un feed local armado con `Demo/scripts/paquetes.sh salida/feed` (rc 0). GitHub Packages: SIN VERIFICAR.
- **Imágenes:** `fc-demo-build:f327f6144f9b` (SDK 10.0.400) para la plantilla y las dos piezas; `mcr.microsoft.com/playwright:v1.62.1-noble` con `playwright-core` 1.62.1 para el recorrido; `mcr.microsoft.com/dotnet/sdk:10.0.403` para el receptor (EJ-N13.14).
- **App:** `GuiaMovil`, `--prefijo com.ejemplo`, generada de cero (EJ-N13.11), con los dos archivos de `src/`.
- **Recursos de cada contenedor:** 2 CPU y 4 GB. **Fecha:** 2026-12-20: la plantilla, la app y el recorrido, de 13:36 a 13:37 UTC; el contenedor nativo, de 13:11 a 13:13 UTC, en la corrida anterior del mismo día (§4).

## 2. Resultado, paso por paso

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| La plantilla | `dotnet new install UICascaron.Templates@0.5.3` | «instaló correctamente» `uicascaron-app` | 0 |
| La app | `dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo` | «se creó correctamente»; no trae `Testing/puente-simulado.js` | 0 |
| `correr.sh`: publicar | `dotnet publish src/GuiaMovil.Content -c Release` | `GuiaMovil.Content -> /work/salida-navegador/publicado/` | 0 |
| `correr.sh`: recorrido | `node recorrido.mjs` | **10 comprobaciones, 0 fallas**: sin señal, la fila espera la ventana de deshacer y queda en el outbox; deshecho no llega; el sobre llega sin `ubicacion` (§5); con señal el outbox queda en 0 | 0 |
| `correr.sh`: el receptor | `POST /acciones/hallazgos.alta` dos veces con `cuerpo.json`; `GET /envios` | `201 Created` «nuevo»; `200 OK` «repetido», misma `recibidoEl`; un registro, autor `agente.norte` | 0 |
| El contenedor nativo | `dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64` | con `hallazgos.alta` declarada: 0 advertencias, 0 errores; `com.ejemplo.guiamovil-Signed.apk` (49.490.670 B) en 82 s | 0 |

Las capturas de `capturas/` (412 × 915): `01-sin-senal-guardado.png` (sin conexión, «Sin subir: 1», la fila con «avisa a planeamiento · guardado en el teléfono»), `02-deshecho.png` (el segundo toque, deshecho: la lista sigue con uno) y `03-con-senal-subido.png` (con señal, «Sin subir: 0»).

## 3. Las órdenes

Las del lector están en `README.md`. Las de la corrida, desde la raíz del repositorio, con el clon y la app en una carpeta de trabajo (`<tmp>`):

```bash
cd <tmp>/UICascaron/Demo && scripts/paquetes.sh salida/feed
cd <tmp>/lector
FC_DOCKER="<recursos> -v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new install UICascaron.Templates@0.5.3 --add-source /work/salida/feed
FC_DOCKER="<recursos> -v $PWD:/app -w /app" ../UICascaron/Demo/scripts/contenedor.sh dotnet new uicascaron-app -n GuiaMovil --prefijo com.ejemplo
cp -r <tmp>/UICascaron/Demo/salida/feed GuiaMovil/feed-local      # y nuget.config con el feed «local» (§4)
FC_DOCKER="<recursos>" Ejemplos/07-Movil/EJ-N13.12-Un-Toque/tests/correr.sh <tmp>/UICascaron <tmp>/lector/GuiaMovil <tmp>/repo
cd <tmp>/lector/GuiaMovil && scripts/contenedor.sh dotnet build src/GuiaMovil.Shell -c Debug -p:RuntimeIdentifier=android-x64
```

## 4. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** del feed local, sin token (`--add-source /work/salida/feed`), y el `nuget.config` de la app con `<clear />`, `nuget.org` y el feed `local` (`feed-local`), sin la fuente de GitHub Packages ni sus credenciales.
- **Los nombres y recursos:** `<recursos>` son `--cpus 2 --memory 4g` y etiquetas; los volúmenes (`FC_NUGET`, `FC_HOME`, `FC_NPM`) y los contenedores (`FC_PREFIJO`) llevan otros nombres.
- **El repositorio** que recibe `correr.sh` (tercer argumento) es una copia con su misma estructura (`<tmp>/repo`): el receptor de EJ-N13.14 compila dentro de su carpeta y deja `bin/` y `obj/`.
- **Las capturas** de `capturas/` son del recorrido de la corrida anterior del mismo día (muestran «13:10:21»), con la misma interfaz; esta corrida no las reemplazó.
- **La compilación del contenedor nativo** no es parte de `correr.sh`: se corrió en una corrida anterior del mismo día, con los mismos `src/AccionesDeLaApp.cs` y `src/Hallazgo.razor`, para ver que la declaración compila. Esta corrida no la repitió. En esa corrida anterior, la comprobación del sobre esperaba `ubicacion` nula y dio 9 de 10 (§5).

## 5. La comprobación del sobre

`el sobre: hallazgos.alta, alertaPlaneamiento true, sin ubicacion`. El contenido manda `ubicacion = (object?)null`, porque la ubicación es A CONSTRUIR: la `v0.5.3` no trae una capacidad de ubicación. El sobre llega sin la propiedad, porque el contrato del puente omite las nulas (`Demo/src/UICascaron.Core/Contracts/JsonDelContrato.cs`, L20, `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull`). Por eso la comprobación espera que `ubicacion` **no** esté en `datos`. `cuerpo.json` lo muestra: `datos` trae `clasificacion`, `creadoEl` y `alertaPlaneamiento`. Para el receptor, una ubicación que falta y una nula se leen igual: «sin dato».

Una corrida anterior esperaba `ubicacion` nula y dio «10 comprobaciones, 1 fallas», con esa sola falla: la del sobre. La falla era de la comprobación, no de la app.

## 6. Salida completa

Fechas en UTC.

```text
##### 1. dotnet new install · 2026-12-20T13:36:32Z
Se instalarán los siguientes paquetes de plantillas:
   UICascaron.Templates@0.5.3
UICascaron.Templates@0.5.3 instaló correctamente las siguientes plantillas:
Nombre de la plantilla                                                      Nombre corto    Idioma  Etiquetas                             
--------------------------------------------------------------------------  --------------  ------  --------------------------------------
App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)  uicascaron-app  [C#]    Mobile/MAUI/Blazor/WebAssembly/Offline
rc=0
##### 2. dotnet new uicascaron-app · 2026-12-20T13:36:34Z
La plantilla "App de UICascaron (contenedor MAUI + contenido Blazor WebAssembly por OTA)" se creó correctamente.
Procesando acciones posteriores a la creación...

rc=0
--- correr.sh, con el receptor de EJ-N13.14 en el paso 4
##### correr.sh · 2026-12-20T13:36:41Z
== 1. La pantalla y la acción, en la app
== 2. Publicar el contenido
  GuiaMovil.Content -> /work/src/GuiaMovil.Content/bin/Release/net10.0/GuiaMovil.Content.dll
  GuiaMovil.Content (Blazor output) -> /work/src/GuiaMovil.Content/bin/Release/net10.0/wwwroot
  GuiaMovil.Content -> /work/salida-navegador/publicado/
== 3. El recorrido en Chromium, con el puente simulado
OK    el toque ofrece «Deshacer»
OK    durante la ventana de deshacer, el outbox está vacío
OK    pasada la ventana, una fila en el outbox (sin señal)
OK    pendientes: «Sin subir: 1»
OK    lista del día: «<hora> · Bache · avisa a planeamiento · guardado en el teléfono»
OK    deshecho: el outbox sigue con una fila
OK    deshecho: la lista del día tiene un hallazgo
OK    el sobre: hallazgos.alta, alertaPlaneamiento true, sin ubicacion
OK    con señal, el outbox queda vacío
OK    pendientes: «Sin subir: 0»
10 comprobaciones, 0 fallas
== 4. El cuerpo contra el receptor de EJ-N13.14
{
  "accion": "hallazgos.alta",
  "coleccion": "hallazgos",
  "idDelDocumento": "h-08d6cb76f2b5",
  "claveIdempotencia": "b1887bc6-48b4-4d8c-9b91-41b334b579b5",
  "versionContenido": "1.0.0",
  "versionesDeReferencia": {},
  "datos": {
    "clasificacion": "bache",
    "creadoEl": "2026-12-20T13:36:58.212+00:00",
    "alertaPlaneamiento": true
  }
}
-- POST /acciones/hallazgos.alta (primera)
HTTP/1.1 201 Created
{"clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:37:14.0539048+00:00","estado":"nuevo"}
-- POST /acciones/hallazgos.alta (segunda)
HTTP/1.1 200 OK
{"clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:37:14.0539048+00:00","estado":"repetido"}
-- GET /envios
[{"clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:37:14.0539048+00:00","estado":"guardado"}]
rc=0
##### fin · 2026-12-20T13:37:15Z
--- el contenedor nativo (corrida anterior del mismo día)
##### build Shell · 2026-12-20T13:11:19Z
  GuiaMovil.Shell -> /work/src/GuiaMovil.Shell/bin/Debug/net10.0-android/android-x64/GuiaMovil.Shell.dll
    0 Advertencia(s)
    0 Errores
Tiempo transcurrido 00:01:22.68
rc=0
##### fin · 2026-12-20T13:12:44Z
```
