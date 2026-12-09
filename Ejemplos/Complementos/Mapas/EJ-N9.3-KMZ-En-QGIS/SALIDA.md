# EJ-N9.3 · El KMZ en QGIS — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. La falla provocada: la altura no entra en la capa
4. La consulta: capa, autor y fecha
5. Lo que sirve a quien escribe
6. Salida completa
7. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 12:30:44 a 12:31:16 (hora de Argentina; QGIS registra 15:31 UTC). Una sola corrida, sobre la carpeta como está.
- **Imágenes:**
  - `qgis/qgis:3.44.16-noble`, digest `sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c`, creada el 2026-12-04. `qgis_process --version` da QGIS 3.44.16-Solothurn (revisión `5a646c3dd81`), Qt 5.15.13, Python 3.12.3, GDAL/OGR 3.8.4, PROJ 9.4.0 y GEOS 3.12.1, sobre Ubuntu 24.04.5 LTS.
  - `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`: PostgreSQL 18.7 y PostGIS 3.7.0.
- **Motor:** Docker Engine 29.10.1.
- **Contenedores:** dos, con `--rm`, 2 CPU y 4 GB cada uno.
  - `guias-ej-n9-3-pg`, la base, **sin red** (`--network none`) y con esta carpeta en `/ej` sólo para lectura. Corre en segundo plano y se para al final con `docker stop`.
  - `guias-ej-n9-3-qgis`, QGIS **sin pantalla** (`QT_QPA_PLATFORM=offscreen`), en la red de la base (`--network container:guias-ej-n9-3-pg`): ve sólo el `127.0.0.1` de la base y no sale a internet. Corre con `--user` del anfitrión y `HOME=/tmp`, y con esta carpeta en `/ej` para escribir el proyecto y la captura.
- **Cuentas:** `tecnico` puede leer la capa y cambiar sólo la geometría (`GRANT UPDATE (geometria)`). Las contraseñas se generan al azar en cada corrida y llegan por el entorno; QGIS se conecta con `PGUSER` y `PGPASSWORD`, y el proyecto no guarda ninguna (paso 4 de la salida).
- **Autor y fecha:** un disparador de la base los toma de la cuenta que escribe y del reloj del servidor. El mecanismo es ILUSTRATIVO: en el caso lo decide el registro de decisión de la guía 1.
- **Datos ILUSTRATIVOS.** El KMZ es sintético: lo arma `src/armar-kmz.py` desde `src/doc.kml`, con la fecha de la entrada fija, así que sale igual en cada corrida (618 bytes, SHA-256 `31bc910c…a3a6`). Trae una línea, `RN99990030`, con altura en cada vértice, y un punto. Los tramos son los del caso; las líneas, inventadas.
- **Sin teselas:** la captura no tiene fondo de calles y el contenedor de QGIS no tiene salida a internet.

## 2. Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| base | `src/base.sql` | 0 | Tabla `tramo` con `RN99990020` (con dibujo) y `RN99990030` (sin dibujo); cuenta `tecnico` |
| 1 | `qgis_process --version` | 0 | QGIS 3.44.16 sin pantalla |
| 2 | `armar-kmz.py` | 0 | `red-sintetica.kmz` con `doc.kml` adentro (1.007 bytes; 506 comprimido) |
| 3 | `abrir-kmz.py`: QGIS abre el KMZ **sin convertirlo** | 0 | Lo abre el controlador **LIBKML** de GDAL. El archivo es **una** capa, «Red sintética (ILUSTRATIVA)», de tipo «Unknown (any)», con 2 elementos y SRC **WGS 84 (EPSG:4326)**. QGIS la separa en dos subcapas por tipo: `PointZ` y `LineStringZ`. La línea trae altura en cada vértice: 12, 14 y 15. Campos del KML: `Name`, `description`, `altitudeMode` (`clampToGround`), `tessellate` y otros |
| 4 | `armar-proyecto.py` | 0 | `src/red.qgs` con tres capas válidas: las dos del KMZ (con el estilo que trae el archivo, `QgsEmbeddedSymbolRenderer`) y `tramo`, de PostGIS, `LineString` en EPSG:4326 |
| 5 | `pegar-linea.py`: abre `red.qgs`, pega la línea del KMZ en `RN99990030` con la cuenta `tecnico` y exporta el mapa | 0 | Intento 1, con altura: rechazado (§3). Intento 2, sin altura: «SUCCESS: 1 geometries were changed». Captura `capturas/red-en-qgis.png`, 900×600, 71 colores distintos (no es de un solo color) |
| 6 | `tests/comprobar.sql` | 0 | La consulta de §4 y «comprobaciones de EJ-N9.3: todas en verde» |
| 7 | El proyecto y las credenciales | — | La fuente de la capa en `red.qgs` es `dbname='viales' host=127.0.0.1 port=5432 key='id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."tramo" (geometria)`: sin usuario ni contraseña. La única línea que coincide con la búsqueda es el `saveUser` del encabezado, el usuario del contenedor |
| 8 | Cierre | — | 0 contenedores `guias-ej-n9-3*` |

La captura muestra los dos tramos de la base en azul y, encima, la línea del KMZ en rojo con el punto, sin fondo:

![Los tramos de PostGIS y la línea del KMZ en QGIS](capturas/red-en-qgis.png)

## 3. La falla provocada: la altura no entra en la capa

La línea del KMZ es `LineStringZ`; la columna del tramo, `geometry(LineString, 4326)`, sin altura. Pegada tal como viene:

```text
intento 1 · changeGeometry con altura: True
intento 1 · commitChanges: False
    ERROR: 1 geometries not changed.

  Provider errors:
        PostGIS error while changing geometry values: ERROR:  Geometry has Z dimension but column does not
```

QGIS acepta el cambio en la edición y la base lo rechaza al guardar. El guion descarta la altura (`dropZValue`) y vuelve a guardar. Lo que hace el botón «Pegar» del escritorio con la altura no se probó: queda SIN VERIFICAR. Con un archivo real del organismo, tampoco.

## 4. La consulta: capa, autor y fecha

```text
 capa  |   codigo   |  autor   |          fecha          |                       geometria                        | dimensiones | srid | largo_m
-------+------------+----------+-------------------------+--------------------------------------------------------+-------------+------+---------
 tramo | RN99990020 | postgres | 2026-12-09 15:30:54 UTC | LINESTRING(-58.4 -34.6,-58.35 -34.62)                  |           2 | 4326 |  5094.5
 tramo | RN99990030 | tecnico  | 2026-12-09 15:31:11 UTC | LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) |           2 | 4326 |  4952.5
```

`RN99990030` tiene ahora la línea del KMZ, en dos dimensiones, con autor `tecnico` y la fecha del servidor. `RN99990020` no cambió.

## 5. Lo que sirve a quien escribe

- **¿En qué archivo llega la red?** En un KMZ, que es un ZIP con un `doc.kml` adentro. El KML está en WGS 84 (EPSG:4326) y sus coordenadas van «longitud,latitud,altura».
- **¿Cuándo no hace falta convertirlo?** Para verlo y usarlo en QGIS: lo abre directo (paso 3).
- **¿Qué trae el KMZ que la base no guarda?** La altura de cada vértice, el estilo (color y ancho), el nombre y la descripción del elemento, y elementos de otros tipos en el mismo archivo (aquí, un punto). La capa de la base guarda un solo tipo, sin altura (EJ-N9.2).
- **El SRC del KMZ y el de la base coinciden aquí (4326),** así que al pegar no hubo reproyección. Con un SRC del proyecto distinto, no se probó.
- **QGIS corre sin pantalla en un contenedor** con la imagen `qgis/qgis:3.44.16-noble`: abre el proyecto, edita contra PostGIS con la cuenta del técnico y exporta el mapa a PNG. Eso responde el SIN VERIFICAR del trazado (§9, punto 6) para esta imagen.
- **Lo que no muestra:** la importación desde código (EJ-N9.10), la cuenta de consulta, la capa publicada y las reglas de la base (U-N9.3).

## 6. Salida completa

La salida de `correr.sh`, sin las líneas del lanzador del entorno de la corrida. Las líneas `QStandardPaths: XDG_RUNTIME_DIR not set` son avisos de Qt sin pantalla.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · la base, sin red, en segundo plano
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0
psql:/ej/src/base.sql:5: NOTICE:  extension "postgis" already exists, skipping
CREATE EXTENSION
CREATE TABLE
CREATE FUNCTION
CREATE TRIGGER
INSERT 0 2
CREATE ROLE
GRANT
GRANT
   codigo   | sin_geometria | modificado_por 
------------+---------------+----------------
 RN99990020 | f             | postgres
 RN99990030 | t             | postgres
(2 rows)

### 2 · QGIS, en la red de la base (sólo ve su 127.0.0.1), con la cuenta del técnico

######## qgis_process --version
QGIS 3.44.16-Solothurn 'Solothurn' (5a646c3dd81)
QGIS code revision 5a646c3dd81
Qt version 5.15.13
Python version 3.12.3
GDAL/OGR version 3.8.4
PROJ version 9.4.0
EPSG Registry database version v11.004 (2024-02-24)
GEOS version 3.12.1-CAPI-1.18.1
SQLite version 3.45.1
OS Ubuntu 24.04.5 LTS
rc: 0

######## python3 armar-kmz.py doc.kml red-sintetica.kmz
red-sintetica.kmz: contiene doc.kml (1007 bytes; comprimido, 506)
rc: 0

######## python3 abrir-kmz.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
QGIS 3.44.16-Solothurn
GDAL 3.8.4
controlador de GDAL que abre el KMZ: LIBKML
capa del archivo: «Red sintética (ILUSTRATIVA)» · tipo declarado Unknown (any) · 2 elementos · SRC WGS 84 (EPSG:4326)
  campos: ['Name', 'description', 'timestamp', 'begin', 'end', 'altitudeMode', 'tessellate', 'extrude', 'visibility', 'drawOrder', 'icon']

subcapas que ve QGIS, una por tipo de geometría:
  - «Red sintética (ILUSTRATIVA)» · PointZ · 1 elementos · uri /ej/src/red-sintetica.kmz|layername=Red sintética (ILUSTRATIVA)|geometrytype=Point25D
  - «Red sintética (ILUSTRATIVA)» · LineStringZ · 1 elementos · uri /ej/src/red-sintetica.kmz|layername=Red sintética (ILUSTRATIVA)|geometrytype=LineString25D

KMZ: línea · proveedor ogr · válida True · SRC EPSG:4326 · tipo LineStringZ · 1 elementos
  «RN99990030» · LineStringZ · LineString Z (-58.35 -34.62 12, -58.33 -34.635 14, -58.31 -34.65 15)
    altura de cada vértice: [12.0, 14.0, 15.0]
    atributos: {'Name': 'RN99990030', 'description': 'Tramo de 12,5 a 20 km, dibujado en Google Earth', 'altitudeMode': 'clampToGround', 'tessellate': 1, 'extrude': 0, 'visibility': -1}

KMZ: punto · proveedor ogr · válida True · SRC EPSG:4326 · tipo PointZ · 1 elementos
  «Puente (sintético)» · PointZ · Point Z (-58.33 -34.635 14)
    altura de cada vértice: [14.0]
    atributos: {'Name': 'Puente (sintético)', 'description': 'Un punto en el mismo archivo que la línea', 'tessellate': -1, 'extrude': 0, 'visibility': -1}
rc: 0

######## python3 armar-proyecto.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
estilo de la línea del KMZ: QgsEmbeddedSymbolRenderer
KMZ: punto · proveedor ogr · válida True · SRC EPSG:4326 · tipo PointZ · 1 elementos
KMZ: línea · proveedor ogr · válida True · SRC EPSG:4326 · tipo LineStringZ · 1 elementos
tramo · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
proyecto guardado: True /ej/src/red.qgs
rc: 0

######## python3 pegar-linea.py /ej/capturas/red-en-qgis.png
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
proyecto abierto: True /ej/src/red.qgs
   KMZ: línea · proveedor ogr · válida True · SRC EPSG:4326 · tipo LineStringZ · 1 elementos
   KMZ: punto · proveedor ogr · válida True · SRC EPSG:4326 · tipo PointZ · 1 elementos
   tramo · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
línea del KMZ: LineStringZ LineString Z (-58.35 -34.62 12, -58.33 -34.635 14, -58.31 -34.65 15)
tramo de destino: RN99990030 · tiene dibujo: False
intento 1 · changeGeometry con altura: True
intento 1 · commitChanges: False
    ERROR: 1 geometries not changed.
    
  Provider errors:
        PostGIS error while changing geometry values: ERROR:  Geometry has Z dimension but column does not
    
intento 2 · la línea sin altura: LineString LineString (-58.35 -34.62, -58.33 -34.635, -58.31 -34.65)
intento 2 · changeGeometry: True
intento 2 · commitChanges: True
    SUCCESS: 1 geometries were changed.
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · autor postgres · 2026-12-09 15:30:54 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.33 -34.635, -58.31 -34.65) · autor tecnico · 2026-12-09 15:31:11 UTC
captura: /ej/capturas/red-en-qgis.png · guardada True · 900×600 · colores distintos (un píxel de cada 2×2): 71
rc: 0
rc del contenedor de QGIS: 0

### 3 · la consulta: capa, autor y fecha
Null display is "(sin dato)".
 capa  |   codigo   |  autor   |          fecha          |                       geometria                        | dimensiones | srid | largo_m 
-------+------------+----------+-------------------------+--------------------------------------------------------+-------------+------+---------
 tramo | RN99990020 | postgres | 2026-12-09 15:30:54 UTC | LINESTRING(-58.4 -34.6,-58.35 -34.62)                  |           2 | 4326 |  5094.5
 tramo | RN99990030 | tecnico  | 2026-12-09 15:31:11 UTC | LINESTRING(-58.35 -34.62,-58.33 -34.635,-58.31 -34.65) |           2 | 4326 |  4952.5
(2 rows)

psql:/ej/tests/comprobar.sql:25: NOTICE:  comprobaciones de EJ-N9.3: todas en verde
DO

### 4 · el proyecto no guarda credenciales
datasource>dbname='viales' host=127.0.0.1 port=5432 key='id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."tramo" (geometria)<
1

### 5 · cierre: se para la base y no queda nada
contenedores guias-ej-n9-3 que quedan: 0
["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
```

## 7. Cómo se reproduce

Desde la raíz del repo de guías, con bash y Docker Engine:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.3-KMZ-En-QGIS/correr.sh
```

El guion vuelve a escribir `src/red-sintetica.kmz` (igual, byte a byte), `src/red.qgs`, `src/red_attachments.zip` (lo agrega QGIS al guardar el proyecto) y `capturas/red-en-qgis.png`. No crea volúmenes ni publica puertos. Si se corta antes del final, la base queda corriendo: se para con `docker stop guias-ej-n9-3-pg`.

Para abrir `src/red.qgs` en un QGIS de escritorio hace falta la base corriendo y accesible, y las variables `PGUSER` y `PGPASSWORD` de la cuenta `tecnico` en el entorno de QGIS.
