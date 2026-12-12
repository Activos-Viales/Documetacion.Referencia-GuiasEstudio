# EJ-N9.8 · El mapa del tramo sin conexión — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las fallas provocadas
4. Lo que sirve a quien escribe
5. Salida completa
6. Cómo se reproduce
7. La falla F3: las teselas en orden TMS (corrida aparte, 2026-12-10)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 14:01:08 a 14:01:25, hora de Argentina (los contenedores muestran la hora en UTC). Una sola corrida de `correr.sh`, sobre la carpeta como está.
- **Tres imágenes, una por parte** (digests al final de la salida, apartado 5):
  - `qgis/qgis:3.44.16-noble` (`sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c`): sólo por GDAL 3.8.4 con Python y `gdal2tiles.py`, para generar las teselas. QGIS no se abre.
  - `node:22-alpine` fijada por digest, `node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` (Node v22.23.5, npm 10.9.9), la de la costura de EJ-N4.21. Paquetes npm con versión exacta en `package.json` y todo fijado en `package-lock.json`: `leaflet` 1.9.4 y `esbuild` 0.28.2.
  - `mcr.microsoft.com/playwright:v1.62.1-noble` (`sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`; Chromium 151.0.7922.34), con `playwright-core` 1.62.1 instalado fuera del repo.
- **Docker Engine** 29.10.1. Cada contenedor con `--rm`, 2 CPU y 4 GB, y `--user` con el usuario de quien corre y `HOME=/tmp`.
- **Red:** sólo el contenedor de npm (apartado 2) tiene red, para bajar los paquetes. Las teselas (1) y el navegador (3) corren con `--network none`: ningún pedido podía salir de la computadora. Además, la captura corta en el navegador todo pedido que no vaya al anfitrión, y lo cuenta.
- **Volúmenes:** ninguno. **Base:** ninguna.
- **Antes de esta corrida** hubo una, a las 14:00:19, que creó `package-lock.json` con `npm install` (desde ahí, sólo `npm ci`) y en la que `gdal2tiles` dejó un `.png.aux.xml` junto a cada tesela del nivel 15. Se corrigió con `GDAL_PAM_ENABLED=NO` en el contenedor de las teselas; los resultados del navegador fueron los mismos.
- **Datos ILUSTRATIVOS.** El fondo no es un mapa: es un ráster dibujado por `src/teselas/generar.py` (una cuadrícula cada 0,01 grados, una laguna y dos caminos). La línea roja es el tramo sintético `RN99990020`, con la línea de EJ-N6.6, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`: no es una ruta real. EJ-N6.6 guarda ahora esa línea con el código `RN99990040`; este ejemplo no se volvió a correr y conserva `RN99990020`.
- **Sin .NET:** en la app, `mapa.js` lo carga el contenido Blazor WebAssembly por la costura de U-N4.10 (EJ-N4.21); acá lo carga una página HTML mínima (`src/contenido/index.html`), para mirar sólo el mapa. `global.json` y `Directory.Packages.props` no aplican.
- **El canal de las teselas:** acá viajan con el contenido y se piden por ruta relativa. Si en la app llegan por el canal OTA o por el servidor del producto sigue abierto: el ejemplo no elige.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | El ráster del fondo | 1350×900 px, EPSG:4326, de (-58.42, -34.58) a (-58.33, -34.64) |
| 1 | `gdal2tiles.py --xyz -z 12-15 -w none` | 96 teselas (4, 9, 20 y 63 por nivel, del 12 al 15), 150.666 bytes; ningún otro archivo |
| 2 | `npm ci` y `npm run build` | `leaflet` 1.9.4 y `esbuild` 0.28.2; `dist/mapa.js` de 389.788 bytes (Leaflet adentro) |
| 3.1 | Sin señal, teselas propias, acercamiento 14 | 12 teselas pedidas al anfitrión, 12 con 200, 0 errores; 0 pedidos a otro servidor; atribución «Leaflet \| Fondo de ejemplo propio (ILUSTRATIVO)» visible. Captura `capturas/1-teselas-propias.png` |
| 3.2 | **F1:** el fondo de OpenStreetMap, sin señal | Ver §3 |
| 3.3 | Acercamiento 17, más que lo empaquetado | 1 tesela pedida, del nivel 15, con 200: Leaflet la estira (`maxNativeZoom: 15`) y se ve pixelada. Captura `capturas/3-mas-cerca-que-lo-empaquetado.png` |
| 3.4 | Fuera del área empaquetada, con `bounds` | 0 teselas pedidas, 0 errores: el fondo queda vacío y no se rompe nada |
| 3.5 | **F2:** fuera del área, sin `bounds` | Ver §3 |
| 4 | ¿Quién nombra `tile.openstreetmap.org`? | Sólo `src/contenido/index.html` (lo usa la falla F1). El bundle `dist/mapa.js` no lo nombra |
| — | Comprobaciones de `tests/captura.cjs` | 9 de 9 en verde |

**Compuerta del fondo:** pedidos a `tile.openstreetmap.org` que salieron del navegador: **0**. Los 12 que intentó la falla F1 se cortaron en el navegador, y el contenedor no tenía red.

## 3. Las fallas provocadas

| Falla | Qué cambia | Resultado |
| --- | --- | --- |
| F1 · «el mapa de la oficina» | `?fondo=oficina`: el mismo mapa con el servidor de teselas de OpenStreetMap, sin señal | 12 pedidos a `tile.openstreetmap.org`, cortados; 0 teselas cargadas y 12 con error. El fondo queda gris y el tramo se ve igual, porque viene en el GeoJSON. La atribución de OpenStreetMap sigue a la vista. Captura `capturas/2-sin-senal-fondo-de-la-oficina.png` |
| F2 · fuera de lo empaquetado, sin límites | `?lugar=fuera&limites=no`: el mapa centrado lejos del área generada y la capa sin `bounds` | 12 pedidos al anfitrión propio, los 12 con **404**: el contenido pide teselas que no empaquetó. El fondo queda gris. Captura `capturas/4-fuera-sin-limites.png` |

## 4. Lo que sirve a quien escribe

- **Por qué el mapa de la oficina no anda sin señal (T-N9.5.1):** el fondo no viene con la página, se pide tesela por tesela a un servidor. Sin red, esos pedidos fallan (F1) y queda la capa propia sobre gris. Lo que viene con la página sí se ve: el tramo llega en el GeoJSON y no depende de las teselas.
- **Teselas propias:** se generan una vez desde un ráster (`gdal2tiles.py`, de GDAL) y viajan con el contenido. El mapa las pide por una ruta relativa, `teselas/{z}/{x}/{y}.png`, al mismo anfitrión que sirve la página, y no sale a la red (paso 3.1).
- **Lo empaquetado tiene bordes:** el área y los niveles de acercamiento. Más cerca que el último nivel, `maxNativeZoom` estira las teselas en vez de pedir otras (paso 3.3). Fuera del área, con `bounds`, no se pide nada (paso 3.4); sin `bounds`, cada tesela que falta es un 404 (F2).
- **Cuánto pesa:** 96 teselas y 151 kB para unos 8 × 7 km, del nivel 12 al 15, con un fondo casi liso. Un fondo real pesa más por tesela, y cada nivel más multiplica por cuatro las teselas del área. Con estos números el ejemplo no estima el tamaño de un fondo real.
- **`-w none` importa:** sin esa opción, `gdal2tiles` también escribe páginas de visor HTML junto a las teselas. Lo que esas páginas traen no se miró en esta corrida, porque se generó sin ellas.
- **XYZ y no TMS:** las teselas se cortaron con `--xyz`, el orden que usa Leaflet por defecto. La captura 1 muestra el camino del fondo debajo de la línea roja del tramo, en el mismo lugar. Qué pasa si se cortan en el orden TMS lo dice §7 (falla F3), de una corrida aparte.
- **Leaflet en el contenido (T-N9.5.2):** el mapa es el mismo Leaflet 1.9.4 del panel, empaquetado con esbuild; lo único que cambia es el fondo que se le pasa (`FONDO_PROPIO` frente al de la oficina).

## 5. Salida completa

La salida de `correr.sh`, sin las líneas del lanzador del entorno de la corrida.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · las teselas propias: un ráster ILUSTRATIVO y gdal2tiles (imagen de QGIS, sin red)
$ gdalinfo --version
GDAL 3.8.4, released 2024/02/08
$ python3 src/teselas/generar.py /tmp/fondo.tif
ráster: /tmp/fondo.tif · 1350×900 px · GTiff · EPSG:4326
esquinas: [-58.42, -34.58] a [-58.33, -34.64]
$ gdal2tiles.py --xyz -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas
Generating Base Tiles:
0...10...20...30...40...50...60...70...80...90...Generating Overview Tiles:
100 - done.
0...10...20...30...40...50...60...70...80...90...100 - done.

teselas por nivel de acercamiento:
  12: 4
  13: 9
  14: 20
  15: 63
total: 96 teselas, 150666 bytes
otros archivos que dejó gdal2tiles: 
rc: 0

### 2 · el bundle: npm con versiones exactas y esbuild (Node 22, con red sólo para npm)
$ node --version
v22.23.5
$ npm ci

added 3 packages in 1s
npm notice
npm notice New major version of npm available! 10.9.9 -> 12.2.3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ npm ls --depth=0
tramo-mapa-sin-conexion@0.1.0 /ej
+-- esbuild@0.28.2
`-- leaflet@1.9.4

$ npm run build

> tramo-mapa-sin-conexion@0.1.0 build
> esbuild src/contenido/mapa.js --bundle --format=esm --outfile=dist/mapa.js && cp node_modules/leaflet/dist/leaflet.css dist/leaflet.css


  dist/mapa.js  380.7kb

⚡ Done in 16ms
-rw-r--r--    1 node     node         14806 Dec  9 17:01 dist/leaflet.css
-rw-r--r--    1 node     node        389788 Dec  9 17:01 dist/mapa.js
$ npm install --prefix /pw --no-save playwright-core@1.62.1   (fuera del repo, sólo para la captura)

up to date in 820ms
rc: 0

### 3 · el navegador, SIN RED: el anfitrión y Chromium en el mismo contenedor
$ node tests/captura.cjs
Chromium 151.0.7922.34

== 1 · sin señal, con las teselas propias (acercamiento 14, sobre el tramo)
  teselas cargadas: 12; con error: 0; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 12 {"200":12}; niveles de acercamiento pedidos: ["14"]
  la primera: /teselas/14/5534/9872.png → 200
  otros pedidos al anfitrión: / 200, /leaflet.css 200, /mapa.js 200, /tramo.geojson 200
  pedidos a otro servidor, cortados antes de salir: 0 {}
  atribución: «Leaflet | Fondo de ejemplo propio (ILUSTRATIVO)», visible: true
  ok   el fondo se arma entero con teselas propias
  ok   ningún pedido a otro servidor
  ok   la atribución del fondo propio está a la vista

== 2 · falla provocada: el fondo «de la oficina» (OpenStreetMap), sin señal
  teselas cargadas: 0; con error: 12; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 0 {}; niveles de acercamiento pedidos: []
  otros pedidos al anfitrión: / 200, /leaflet.css 200, /mapa.js 200, /tramo.geojson 200
  pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}
  el primero: https://tile.openstreetmap.org/14/5534/9872.png
  atribución: «Leaflet | © OpenStreetMap contributors», visible: true
  ok   no carga ninguna tesela: el fondo queda gris y el tramo se ve igual
  ok   lo único que intentó salir fueron teselas de OpenStreetMap

== 3 · más cerca que lo empaquetado (acercamiento 17): Leaflet estira las teselas del 15
  teselas cargadas: 1; con error: 0; <img> en el mapa: 1
  pedidos de teselas al anfitrión: 1 {"200":1}; niveles de acercamiento pedidos: ["15"]
  la primera: /teselas/15/11070/19745.png → 200
  otros pedidos al anfitrión: / 200, /leaflet.css 200, /mapa.js 200, /tramo.geojson 200
  pedidos a otro servidor, cortados antes de salir: 0 {}
  atribución: «Leaflet | Fondo de ejemplo propio (ILUSTRATIVO)», visible: true
  ok   el fondo se ve
  ok   sólo se pidieron teselas del nivel 15

== 4 · fuera del área empaquetada, con los límites puestos
  teselas cargadas: 0; con error: 0; <img> en el mapa: 0
  pedidos de teselas al anfitrión: 0 {}; niveles de acercamiento pedidos: []
  otros pedidos al anfitrión: / 200, /leaflet.css 200, /mapa.js 200, /tramo.geojson 200
  pedidos a otro servidor, cortados antes de salir: 0 {}
  atribución: «Leaflet | Fondo de ejemplo propio (ILUSTRATIVO)», visible: true
  ok   no se pide ninguna tesela: el fondo queda vacío, sin errores

== 5 · falla provocada: fuera del área empaquetada, SIN los límites
  teselas cargadas: 0; con error: 12; <img> en el mapa: 12
  pedidos de teselas al anfitrión: 12 {"404":12}; niveles de acercamiento pedidos: ["14"]
  la primera: /teselas/14/5488/9817.png → 404
  otros pedidos al anfitrión: / 200, /leaflet.css 200, /mapa.js 200, /tramo.geojson 200
  pedidos a otro servidor, cortados antes de salir: 0 {}
  atribución: «Leaflet | Fondo de ejemplo propio (ILUSTRATIVO)», visible: true
  ok   el contenido pide teselas que no empaquetó y recibe 404

== compuerta del fondo: pedidos a tile.openstreetmap.org que salieron del navegador: 0 (intentados y cortados: 12, todos en la falla 2)
== todas las comprobaciones en verde

== lo que registró el anfitrión, contado por ruta y estado
      5 GET / → 200
      5 GET /leaflet.css → 200
      5 GET /mapa.js → 200
     12 GET /teselas/14/x/y.png → 200
     12 GET /teselas/14/x/y.png → 404
      1 GET /teselas/15/x/y.png → 200
      5 GET /tramo.geojson → 200
      1 anfitrión en http://localhost:8080/
rc: 0

### 4 · la compuerta del fondo, en los archivos: ¿quién nombra el servidor de teselas de OpenStreetMap?
src/contenido/index.html
(se espera sólo src/contenido/index.html, que lo usa para la falla provocada)

### 5 · las imágenes usadas
qgis/qgis:3.44.16-noble → ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a → ["node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a"]
mcr.microsoft.com/playwright:v1.62.1-noble → ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
contenedores guias-ej-n9-8 que quedan: 0
```

## 6. Cómo se reproduce

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/correr.sh
```

Necesita Docker Engine y las tres imágenes de §1. `playwright-core` se instala en `/tmp/pw-ej-n9-8`, fuera del repo; otra carpeta, con `PW=…`. Para mirar el mapa en un navegador propio, después de la corrida: `npm run anfitrion` (con Node 22) y `http://localhost:8080/`, `…/?fondo=oficina`, `…/?zoom=17`, `…/?lugar=fuera` y `…/?lugar=fuera&limites=no`.

## 7. La falla F3: las teselas en orden TMS (corrida aparte, 2026-12-10)

**Qué cambia.** Sólo las teselas. `orden-tms.sh` corta el mismo ráster con `gdal2tiles.py` sin `--xyz`, que numera las filas en orden TMS, en `dist/teselas-tms/`, y monta esa carpeta, sólo para lectura, donde el anfitrión busca las teselas. El mapa no cambia: `mapa.js` no le pasa la opción `tms` a Leaflet, que pide las filas en orden XYZ. `tests/orden-tms.cjs` abre la página en Chromium, igual que la escena 1, y guarda `capturas/5-orden-tms.png`.

**Cómo se corrió.** Después de la corrida de §5, con `dist/mapa.js` y `playwright-core` 1.62.1 ya en su lugar: `bash orden-tms.sh`. Dos contenedores, los dos con `--network none`, `--rm`, 2 CPU y 4 GB, y el usuario de quien corre: `qgis/qgis:3.44.16-noble` para las teselas y `mcr.microsoft.com/playwright:v1.62.1-noble` para el navegador (Chromium 151.0.7922.34), con las imágenes de §1. Salida del guion: 0.

```text
### 1 · las mismas teselas, en orden TMS: gdal2tiles sin --xyz, en dist/teselas-tms (sin red)
$ gdal2tiles.py -z 12-15 -w none -r bilinear --processes=2 /tmp/fondo.tif dist/teselas-tms
total: 96 teselas
filas del nivel 14 en dist/teselas (XYZ):     9871 9872 9873 9874 
filas del nivel 14 en dist/teselas-tms (TMS): 6509 6510 6511 6512 
2^14 - 1 - fila XYZ:                          6512 6511 6510 6509 
rc: 0

### 2 · el navegador, SIN RED, con las teselas TMS en la carpeta de las teselas
$ node tests/orden-tms.cjs
Chromium 151.0.7922.34

== 6 · falla provocada: teselas en orden TMS, leídas como XYZ (acercamiento 14, sobre el tramo)
  teselas cargadas: 0; con error: 12
  pedidos de teselas al anfitrión: 12 {"404":12}
  pedidos a otro servidor, cortados antes de salir: 0
  la primera: /teselas/14/5534/9872.png → 404; en la carpeta está 14/5534/6511.png: true
  pedidas cuya fila invertida está en la carpeta: 12 de 12
  ok   no carga ninguna tesela: cada pedido recibe 404 y el fondo queda gris, con el tramo encima
  ok   las teselas están, en la fila del orden TMS
  ok   ningún pedido a otro servidor
== todas las comprobaciones en verde

== lo que registró el anfitrión, contado por ruta y estado
      1 GET / → 200
      1 GET /leaflet.css → 200
      1 GET /mapa.js → 200
     12 GET /teselas/14/x/y.png → 404
      1 GET /tramo.geojson → 200
      1 anfitrión en http://localhost:8080/
rc: 0
```

**Lo que se ve** (captura 5): el fondo gris, sin una sola tesela, y la línea roja del tramo encima, en su lugar, porque viene en el GeoJSON. La atribución del fondo propio sigue a la vista. No se ve un fondo corrido ni dado vuelta: las teselas no cargan.

**Por qué.** Las teselas están, pero en otra fila. En el nivel 14, el área ocupa las filas 9871 a 9874 en orden XYZ y las 6509 a 6512 en orden TMS: cada fila TMS es 2^14 − 1 menos la fila XYZ. El mapa pide la fila XYZ, el anfitrión no la tiene y responde 404, como en F2. Las 12 teselas pedidas están en la carpeta, en la fila invertida.

**Lo que no dice:** qué pasa con un área en la que las dos numeraciones nombran filas que existen en las dos (cerca del ecuador, o en los niveles más bajos); ni el arreglo del lado del mapa, la opción `tms: true` de Leaflet, que no se corrió.
