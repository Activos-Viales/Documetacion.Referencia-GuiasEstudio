# EJ-N9.I · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 13:45 a 13:47 (UTC−3). Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Imágenes,** todas con etiqueta fija y su digest:
  - `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`): la base;
  - `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`): compila la API y la corre (runtime 10.0.14, usuario `app`, uid 1654). Paquetes de `Directory.Packages.props`: `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 10.0.3 y `NetTopologySuite` 2.6.0. Restore y publish sin advertencias;
  - `node:22-alpine@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` (Node v22.23.5): el servidor del mapa y la descarga de `playwright-core` 1.62.1;
  - `qgis/qgis:3.44.16-noble` (`sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c`): el técnico;
  - `mcr.microsoft.com/playwright:v1.62.1-noble` (`sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`; Chromium 151.0.7922.34): el navegador.
- **Los bundles,** tal como los dejaron sus ejemplos (no se regeneraron):
  - `Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/main.js`: `sha256 56d4b75904081aa749a5c844997fbffe675035c32369027d761efd0a354129fc`;
  - `Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/mapa.js`: `sha256 ef1d679f686b15ac623e5894efaaf063c0b6d8cad1416ae862392c3a7ee51b4c`;
  - `…/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/leaflet.css`: `sha256 d0a736937811b61a1c8a8d23b3e28a3ee5b6789f1913e6b2d4d48de444c3c749`.
- **Las claves,** inventadas para la corrida, en un archivo fuera del repositorio. Los puertos se pasaron por variable: `ID3_PUERTO_API=18080` y `ID3_PUERTO_MAPA=18081` (sin variable, son 8090 y 8091).

## Las órdenes

Desde `Integracion/ID-3-Tramo-En-El-Mapa/`, con el archivo de variables en `../../../mapas.env`:

```bash
docker compose --env-file ../../../mapas.env up -d --build --wait
bash pruebas/probar.sh ../../../mapas.env
docker compose --env-file ../../../mapas.env down -v --rmi local
```

La imagen de la API se construyó una primera vez el mismo día con el mismo código (restore en 4,2 s, publish sin advertencias); en la corrida que sigue, `--build` la tomó del caché. La corrida empezó con el volumen vacío y la carpeta de `playwright-core` vacía.

## Resultado

| Paso | Lo que se ve | Esperado |
| --- | --- | --- |
| 2 · antes del técnico | La API: 200, `application/geo+json`, 0 tramos, `X-Tramos-Sin-Dibujo: RN99990020,RN99990030`. El mapa: 0 tramos, 0 pedidos a otro servidor | sí |
| 3 · QGIS como técnico | Dibuja las dos líneas (`commitChanges: True`). **Falla provocada:** la línea que sale de la provincia, QGIS la acepta en la capa y la base la rechaza al guardar: «el tramo RN99990030 queda fuera de la provincia» (`commitChanges: False`) | sí |
| 4 · la base | Los dos tramos con su línea; `AutorDeLaModificacion` = `tramos_tecnico` (la base firma con la cuenta); RN99990030 conserva la línea buena. La API: 2 tramos, `[longitud, latitud]` | sí |
| 4 · el largo | RN99990020: 5.094,5 m con geography y 5.095,5 m en 5348; las progresivas dicen 12,5 km (el SRC de medición es ILUSTRATIVO) | — |
| 5 · el mapa | 2 tramos dibujados, 0 pedidos afuera; con `?fondo=osm`, 12 pedidos a `tile.openstreetmap.org` cortados, **0 llegaron** (el navegador no tiene salida), y la atribución «Leaflet \| © OpenStreetMap contributors» visible. Tocar un tramo da el acuse de la costura | sí |
| 6 · la baja | La aplicación da de baja RN99990030: la API trae 1 tramo y el mapa dibuja 1 | sí |

`rc final: 0`. Las capturas están en `capturas/`: `1-antes-del-tecnico.png`, `2-despues-del-tecnico.png`, `3-fondo-cortado.png` y `4-con-una-baja.png`.

## Salida completa

### `docker compose … up -d --build --wait` (sin las líneas de progreso)

```text
 Image guias-id3-api:0.1.0 Building 
 Image guias-id3-api:0.1.0 Built 
 Volume guias-id3_datos Creating 
 Network guias-id3_salida Creating 
 Network guias-id3_interna Creating 
 Volume guias-id3_datos Created 
 Network guias-id3_salida Created 
 Network guias-id3_interna Created 
 Container guias-id3-base-1 Created 
 Container guias-id3-api-1 Created 
 Container guias-id3-mapa-1 Created 
 Container guias-id3-base-1 Started 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-api-1 Started 
 Container guias-id3-mapa-1 Started 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-api-1 Healthy 
 Container guias-id3-mapa-1 Healthy 
```

### `bash pruebas/probar.sh ../../../mapas.env`

```text
### 1 · la API y el mapa contestan (hasta 60 s)
contestaron al intento 1
api running 127.0.0.1:18080->8080/tcp
base running 5432/tcp
mapa running 127.0.0.1:18081->8080/tcp

### 2 · antes del técnico: dos tramos dados de alta por la aplicación, sin dibujo
$ (consulta) quién firmó cada tramo
   Codigo   | AutorDelAlta | AutorDeLaModificacion | DadoDeBaja | Geometria 
------------+--------------+-----------------------+------------+-----------
 RN99990020 | ana.carga    | ana.carga             | f          | 
 RN99990030 | beto.carga   | beto.carga            | f          | 
(2 rows)

$ curl -i http://127.0.0.1:18080/api/capa
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": []
}
tramos en la capa: 0 (se esperaban 0)
$ docker compose run --rm navegador-modulos
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ docker compose run --rm navegador 1-antes-del-tecnico 
 Container guias-id3-mapa-1 Running 
 Container guias-id3-base-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-base-1 Waiting 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-navegador-run-b91a0337af2b Creating 
 Container guias-id3-navegador-run-b91a0337af2b Created 
Chromium 151.0.7922.34 · http://mapa:8080/
  tramos dibujados: 0 · punteados (incompletos): 0
  tramos sin dibujo, según la API: RN99990020,RN99990030
  atribución: «Leaflet» · visible: true
  pedidos al servidor del mapa: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /api/capa)
  pedidos a otro servidor, cortados antes de salir: 0 {}
  captura: capturas/1-antes-del-tecnico.png

### 3 · el técnico, desde QGIS y con su cuenta: dibuja las dos líneas y prueba una que sale de la provincia
$ docker compose run --rm qgis
 Container guias-id3-base-1 Running 
 Container guias-id3-base-1 Waiting 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-qgis-run-37c8a68b4043 Creating 
 Container guias-id3-qgis-run-37c8a68b4043 Created 
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990020 · (sin dibujo) · alta ana.carga · modificación ana.carga 2026-12-09 16:46:00 UTC
  RN99990030 · (sin dibujo) · alta beto.carga · modificación beto.carga 2026-12-09 16:46:00 UTC
1 · dibujar la línea de RN99990020 y de RN99990030
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 2 geometries were changed.
2 · falla provocada: llevar RN99990030 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990030 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    
después:
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:46:22 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:46:22 UTC
resultado del técnico: como se esperaba
rc del contenedor de QGIS: 0

### 4 · después del técnico: la base firmó el cambio, y la línea de afuera no entró
$ (consulta) quién firmó cada tramo
   Codigo   | AutorDelAlta | AutorDeLaModificacion | DadoDeBaja |                       Geometria                       
------------+--------------+-----------------------+------------+-------------------------------------------------------
 RN99990020 | ana.carga    | tramos_tecnico        | f          | LINESTRING(-58.4 -34.6,-58.35 -34.62)
 RN99990030 | beto.carga   | tramos_tecnico        | f          | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65)
(2 rows)

$ curl -i http://127.0.0.1:18080/api/capa
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: ninguno
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.4,
            -34.6
          ],
          [
            -58.35,
            -34.62
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "3f1c2a10-0000-4000-8000-000000000020",
        "codigo": "RN99990020",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 5094.5
      }
    },
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.35,
            -34.62
          ],
          [
            -58.32,
            -34.635
          ],
          [
            -58.3,
            -34.65
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "3f1c2a10-0000-4000-8000-000000000030",
        "codigo": "RN99990030",
        "superficie": "no pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 5691.2
      }
    }
  ]
}
tramos en la capa: 2 (se esperaban 2)
$ (consulta) el largo de cada tramo publicado, de dos formas
   Codigo   | Largo con geography (m) | Largo en 5348 (m) | Por progresivas (km) 
------------+-------------------------+-------------------+----------------------
 RN99990020 |                  5094.5 |            5095.5 |               12.500
 RN99990030 |                  5691.2 |            5692.3 |                7.500
(2 rows)


### 5 · el mapa, sin fondo y con el fondo de OpenStreetMap cortado
$ docker compose run --rm navegador 2-despues-del-tecnico 
 Container guias-id3-mapa-1 Running 
 Container guias-id3-base-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-base-1 Waiting 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-navegador-run-ea546044c963 Creating 
 Container guias-id3-navegador-run-ea546044c963 Created 
Chromium 151.0.7922.34 · http://mapa:8080/
  tramos dibujados: 2 · punteados (incompletos): 0
  tramos sin dibujo, según la API: ninguno
  atribución: «Leaflet» · visible: true
  pedidos al servidor del mapa: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /api/capa)
  pedidos a otro servidor, cortados antes de salir: 0 {}
  al tocar el primer tramo: TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000020","codigo":"RN99990020","momento":"2026-12-09T16:46:27.461Z"}]
  captura: capturas/2-despues-del-tecnico.png
$ docker compose run --rm navegador 3-fondo-cortado osm
 Container guias-id3-mapa-1 Running 
 Container guias-id3-base-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-base-1 Waiting 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-navegador-run-3c87cba0dfa1 Creating 
 Container guias-id3-navegador-run-3c87cba0dfa1 Created 
Chromium 151.0.7922.34 · http://mapa:8080/?fondo=osm
  tramos dibujados: 2 · punteados (incompletos): 0
  tramos sin dibujo, según la API: ninguno
  atribución: «Leaflet | © OpenStreetMap contributors» · visible: true
  pedidos al servidor del mapa: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /api/capa)
  pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}
  al tocar el primer tramo: TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000020","codigo":"RN99990020","momento":"2026-12-09T16:46:34.265Z"}]
  captura: capturas/3-fondo-cortado.png

### 6 · la aplicación da de baja RN99990030: la capa publicada no muestra bajas
UPDATE 1
$ curl -i http://127.0.0.1:18080/api/capa
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: ninguno
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.4,
            -34.6
          ],
          [
            -58.35,
            -34.62
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "3f1c2a10-0000-4000-8000-000000000020",
        "codigo": "RN99990020",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 5094.5
      }
    }
  ]
}
tramos en la capa: 1 (se esperaban 1)
$ docker compose run --rm navegador 4-con-una-baja 
 Container guias-id3-base-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-mapa-1 Running 
 Container guias-id3-base-1 Waiting 
 Container guias-id3-base-1 Healthy 
 Container guias-id3-navegador-run-a7094d92a4af Creating 
 Container guias-id3-navegador-run-a7094d92a4af Created 
Chromium 151.0.7922.34 · http://mapa:8080/
  tramos dibujados: 1 · punteados (incompletos): 0
  tramos sin dibujo, según la API: ninguno
  atribución: «Leaflet» · visible: true
  pedidos al servidor del mapa: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /api/capa)
  pedidos a otro servidor, cortados antes de salir: 0 {}
  al tocar el primer tramo: TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000020","codigo":"RN99990020","momento":"2026-12-09T16:46:37.521Z"}]
  captura: capturas/4-con-una-baja.png

### 7 · las imágenes
postgis/postgis:18-3.7 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
qgis/qgis:3.44.16-noble ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
mcr.microsoft.com/dotnet/sdk:10.0.403 ["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
mcr.microsoft.com/playwright:v1.62.1-noble ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
rc final: 0
```

### `docker compose … down -v --rmi local`

```text
 Container guias-id3-mapa-1 Stopping 
 Container guias-id3-mapa-1 Stopped 
 Container guias-id3-mapa-1 Removing 
 Container guias-id3-mapa-1 Removed 
 Container guias-id3-api-1 Stopping 
 Container guias-id3-api-1 Stopped 
 Container guias-id3-api-1 Removing 
 Container guias-id3-api-1 Removed 
 Container guias-id3-base-1 Stopping 
 Container guias-id3-base-1 Stopped 
 Container guias-id3-base-1 Removing 
 Container guias-id3-base-1 Removed 
 Volume guias-id3_datos Removing 
 Network guias-id3_interna Removing 
 Network guias-id3_salida Removing 
 Volume guias-id3_datos Removed 
 Image guias-id3-api:0.1.0 Removing 
 Network guias-id3_interna Removed 
 Image guias-id3-api:0.1.0 Removed 
 Network guias-id3_salida Removed 
```

Después: `docker ps --filter name=guias-` no muestra ningún contenedor; no queda el volumen `guias-id3_datos`, ni las redes, ni la imagen `guias-id3-api:0.1.0`.
