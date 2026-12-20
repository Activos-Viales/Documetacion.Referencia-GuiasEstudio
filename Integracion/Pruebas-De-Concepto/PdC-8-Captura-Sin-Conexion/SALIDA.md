# PdC-8 · Captura sin conexión — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, contra el criterio](#2-resultado-contra-el-criterio)
3. [Diferencias entre la corrida y las órdenes del lector](#3-diferencias-entre-la-corrida-y-las-órdenes-del-lector)
4. [Salida completa](#4-salida-completa)

## 1. Qué se corrió

- **UICascaron:** etiqueta `v0.5.3` (commit `48fd43b`), puente simulado 2.3.0. Plantilla `UICascaron.Templates@0.5.3`, app `GuiaMovil` generada de cero.
- **Los dos ejemplos:** `Ejemplos/07-Movil/EJ-N13.12-Un-Toque/tests/correr.sh`, que en su paso 4 levanta el receptor de `Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/` (con la ruta de fotos ya sumada).
- **Imágenes:** `fc-demo-build:f327f6144f9b` (SDK 10.0.400) para publicar el contenido; `mcr.microsoft.com/playwright:v1.62.1-noble` con `playwright-core` 1.62.1 para el recorrido; `mcr.microsoft.com/dotnet/sdk:10.0.403` para el receptor. 2 CPU y 4 GB cada contenedor.
- **Fecha:** 2026-12-20, de 13:36:41 a 13:37:15 UTC. **rc 0.**

## 2. Resultado, contra el criterio

| Criterio | Qué dio | ¿Pasa? |
| --- | --- | --- |
| 1. Sin señal, una fila en el outbox y «guardado en el teléfono» | «pasada la ventana, una fila en el outbox (sin señal)»; «Sin subir: 1»; «Bache · avisa a planeamiento · guardado en el teléfono». Durante la ventana de deshacer, 0 filas; deshecho, sigue en 1 | sí |
| 2. Con señal, el outbox en 0 | «con señal, el outbox queda vacío»; «Sin subir: 0» | sí |
| 3. El envío y el repetido | `HTTP/1.1 201 Created` «nuevo», y `HTTP/1.1 200 OK` «repetido», las dos con `recibidoEl` `2026-12-20T13:37:14.0539048+00:00` | sí |
| 4. Un solo registro, autor del token | `GET /envios`: un registro, `"autor":"agente.norte"`, «guardado»; `cuerpo.json` no trae autor | sí |

El recorrido: «10 comprobaciones, 0 fallas». El sobre llega sin `ubicacion`, que es A CONSTRUIR (EJ-N13.12, `SALIDA.md`, §5).

## 3. Diferencias entre la corrida y las órdenes del lector

- **Los paquetes:** de un feed local armado con `Demo/scripts/paquetes.sh salida/feed` de la `v0.5.3` (rc 0), sin token: `dotnet new install … --add-source /work/salida/feed`, y el `nuget.config` de la app con `<clear />`, `nuget.org` y ese feed copiado a `feed-local`. GitHub Packages: SIN VERIFICAR.
- **El repositorio** que recibe `correr.sh` (tercer argumento) es una copia con su misma estructura, porque el receptor compila dentro de su carpeta.
- **Nombres y recursos:** `FC_DOCKER` con `--cpus 2 --memory 4g` y etiquetas; los volúmenes (`FC_NUGET`, `FC_HOME`, `FC_NPM`) y los contenedores (`FC_PREFIJO`) llevan otros nombres.

## 4. Salida completa

Fechas en UTC.

```text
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
```
