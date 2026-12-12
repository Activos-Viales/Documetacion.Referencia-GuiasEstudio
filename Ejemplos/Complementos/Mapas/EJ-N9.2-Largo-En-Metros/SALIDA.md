# EJ-N9.2 · El largo del tramo en metros — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las fallas provocadas
4. Lo que sirve a quien escribe
5. Salida completa
6. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09, a las 20:47 (hora de Argentina; el contenedor muestra 23:47 UTC). Una sola corrida, sobre la carpeta como está. Reemplaza a la de las 12:25, que no tenía la falla F5 ni la distancia del paso 5 sobre `geometry`; lo demás dio lo mismo.
- **Imagen:** `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`. Trae PostgreSQL 18.7, PostGIS 3.7.0 y PROJ 9.9.0 (primera línea de la salida).
- **Motor:** Docker Engine 29.10.1.
- **Contenedor:** uno, `guias-ej-n9-2`, con `docker run --rm`, `--network none` (sin red), 2 CPU y 4 GB, y esta carpeta montada en `/ej` sólo para lectura. Terminó con salida 0.
- **`--user` no se usó:** la imagen arranca como root y baja a `postgres` por su cuenta (como en EJ-N6.6).
- **Archivos:** `correr.sh` (lo del anfitrión), `paso.sh` (lo que corre adentro), `src/capas.sql`, `src/medir.sql`, `src/fallas.sql` y `tests/comprobar.sql`.
- **Datos ILUSTRATIVOS.** Los tramos `RN99990020` (0 a 12,5 km) y `RN99990030` (12,5 a 20 km) y el bacheo del km 3,25 son los del conjunto de ejemplo del caso. La línea de `RN99990020`, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`, es la del tramo sintético de EJ-N6.6 y EJ-N2.10: no es una ruta real.
- **Los sistemas de referencia son ILUSTRATIVOS** hasta que el organismo complete el dato: se guarda en EPSG:4326 (WGS 84, grados) y se mide en EPSG:5348 (POSGAR 2007 / Argentina faja 6, metros), los mismos de EJ-N2.10.
- **Sin .NET:** el ejemplo es SQL; `global.json` y `Directory.Packages.props` no aplican.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| capas | Dos capas, cada una con un tipo: `tramo` (LineString, 4326) y `bacheo` (Point, 4326) | `geometry_columns` las muestra con su tipo y su SRID |
| 1 | Los dos sistemas, de `spatial_ref_sys` | 4326 «WGS 84», `+proj=longlat`; 5348 «POSGAR 2007 / Argentina 6», `+proj=tmerc … +lon_0=-57 … +units=m` |
| 2 | El largo de `RN99990020` | 0,05385164807134093 en 4326 (grados); 5.095,457 m en 5348; 5.094,459 m con `geography`; diferencia 0,998 m |
| 3 | Progresivas frente a dibujo | `RN99990020`: 12.500 m por progresivas y 5.094,5 m de dibujo, 7.405,5 m de diferencia. `RN99990030`: 7.500 m y sin dibujo |
| 4 | El tramo sin dibujo | `RN99990030` sigue en la red, con sus progresivas; su largo medido es nulo |
| 5 | El km 3,25 sobre el dibujo | Como fracción de las progresivas cae en 0,26 de la línea; como 3.250 m medidos, en 0,6379. Los dos puntos quedan a 1.925,5 m. El punto dibujado del bacheo está a 0,3 m de la línea medido con `geography`, y a 3,3·10⁻¹⁵ grados sobre `geometry`: cero, salvo el redondeo de la máquina |
| 6 | «A menos de 20» | Un punto a 799,2 m del tramo: `ST_DWithin(…, 20)` en 4326 da verdadero (20 grados); con `geography`, falso (20 m) |
| 7 | Si dos líneas se cruzan | Verdadero en 4326 y en 5348: la relación no depende de la unidad |
| 8 | Sumar un tipo de elemento | `CREATE TABLE alcantarilla` (Point, 4326): tres capas en `geometry_columns`; `\d tramo` no cambió |
| fallas | Ver §3 | F1 a F3 rechazadas con 22023; F4 y F5 entran |
| pruebas | `tests/comprobar.sql` | «todas en verde» |

## 3. Las fallas provocadas

| Falla | Orden | Resultado |
| --- | --- | --- |
| F1 | Un punto en la capa de tramos | `ERROR: Geometry type (Point) does not match column type (LineString)`, SQLSTATE 22023 |
| F2 | Una línea en la capa de bacheos | `ERROR: Geometry type (LineString) does not match column type (Point)`, 22023 |
| F3 | La línea en 5348 en la columna de 4326 | `ERROR: Geometry SRID (5348) does not match column SRID (4326)`, 22023 |
| F4 | La línea sin sistema (SRID 0) | **Entra** (SQLSTATE 00000) y queda guardada con SRID 4326: la columna le pone el suyo. Se borra enseguida |
| F5 | Una línea en metros (`6460000 6170000`, como de 5348) sin sistema (SRID 0) | **Entra** (00000) y queda con SRID 4326 y los mismos números: metros guardados como si fueran grados. La columna compara el SRID, no los valores. Se borra enseguida |

## 4. Lo que sirve a quien escribe

- **«¿Por qué el largo de mi tramo dio 0,05?»** En 4326 `ST_Length` devuelve grados: 0,0539 para una línea de unos 5 km. En metros hay que pasar a un sistema métrico (`ST_Transform(…, 5348)`) o medir sobre el elipsoide (`::geography`). Las dos medidas difieren en menos de 1 m sobre 5 km (0,0196 %).
- **La unidad de la columna engaña también en las distancias:** con 4326, «a menos de 20» es a menos de 20 grados, y un punto a 800 m pasa (paso 6).
- **Cuándo no hace falta reproyectar:** para saber si dos geometrías se cruzan (paso 7). Lo que pide metros es medir: largos, distancias y radios.
- **Progresiva y dibujo son datos distintos y pueden no coincidir:** el tramo del caso mide 12,5 km por progresivas y su dibujo, 5,1 km (los datos son inventados). El ejemplo no elige cuál manda: muestra la diferencia, y que ubicar un km sobre el dibujo da dos puntos distintos según la regla (1,9 km entre uno y otro). Esa regla es la que se escribe en el diccionario.
- **Un tramo sin dibujo sigue existiendo:** se ubica por progresivas y no tiene largo medido.
- **Un tipo por capa:** la columna rechaza el tipo equivocado y el sistema equivocado (F1 a F3); sumar un tipo de elemento es crear una capa nueva, sin tocar las otras (paso 8).
- **Lo que no muestra:** el índice espacial, QGIS y la importación de KMZ (EJ-N9.3 y EJ-N9.10).

## 5. Salida completa

La salida de `correr.sh`, sin las líneas del lanzador del entorno de la corrida.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · un contenedor: crea las capas, mide, provoca las fallas y comprueba
== contenedor 96cda6840f53 · 2026-12-09T23:47:58Z
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0 · PROJ 9.9.0 NETWORK_ENABLED=OFF URL_ENDPOINT=https://cdn.proj.org USER_WRITABLE_DIRECTORY=/var/lib/postgresql/.local/share/proj DATABASE_PATH=/usr/share/proj/proj.db

######## src/capas.sql
== capas.sql: la extensión y dos capas
psql:/ej/src/capas.sql:8: NOTICE:  extension "postgis" already exists, skipping
CREATE EXTENSION
CREATE TABLE
CREATE TABLE
== los datos del ejemplo
INSERT 0 1
INSERT 0 1
INSERT 0 1
== qué capas quedaron declaradas (geometry_columns)
  capa  |  columna  |    tipo    | srid 
--------+-----------+------------+------
 bacheo | geometria | POINT      | 4326
 tramo  | geometria | LINESTRING | 4326
(2 rows)

rc de psql (src/capas.sql): 0

######## src/medir.sql
Null display is "(sin dato)".
== 1 · los dos sistemas de referencia, como los trae la base (spatial_ref_sys)
    src    |          nombre           |                                                     proj4text                                                     
-----------+---------------------------+-------------------------------------------------------------------------------------------------------------------
 EPSG:4326 | WGS 84                    | +proj=longlat +datum=WGS84 +no_defs 
 EPSG:5348 | POSGAR 2007 / Argentina 6 | +proj=tmerc +lat_0=-90 +lon_0=-57 +k=1 +x_0=6500000 +y_0=0 +ellps=GRS80 +towgs84=0,0,0,0,0,0,0 +units=m +no_defs 
(2 rows)

== 2 · el largo del tramo dibujado, de tres maneras
   codigo   | largo_en_4326_grados |  largo_en_5348_m  | largo_geography_m |    diferencia_m    
------------+----------------------+-------------------+-------------------+--------------------
 RN99990020 |  0.05385164807134093 | 5095.457234365804 | 5094.458996192575 | 0.9982381732288559
(1 row)

== 3 · progresiva frente a geometría: el largo de negocio y el largo del dibujo
   codigo   | largo_por_progresivas_m | largo_del_dibujo_m | diferencia_m 
------------+-------------------------+--------------------+--------------
 RN99990020 |               12500.000 |             5094.5 |       7405.5
 RN99990030 |                7500.000 |         (sin dato) |   (sin dato)
(2 rows)

== 4 · el tramo sin dibujo sigue en la red: se ubica por progresivas y no tiene largo medido
   codigo   | prog_inicio_km | prog_fin_km | sin_geometria | largo_del_dibujo_m 
------------+----------------+-------------+---------------+--------------------
 RN99990030 |         12.500 |      20.000 | t             |         (sin dato)
(1 row)

== 5 · el km 3,25 del bacheo, ubicado sobre el dibujo de dos maneras
 fraccion_por_progresivas | fraccion_por_metros |         punto_a         |          punto_b          | distancia_a_b_m | punto_dibujado_a_la_linea_m | punto_dibujado_a_la_linea_en_geometry 
--------------------------+---------------------+-------------------------+---------------------------+-----------------+-----------------------------+---------------------------------------
                   0.2600 |              0.6379 | POINT(-58.387 -34.6052) | POINT(-58.3681 -34.61276) |          1925.5 |                         0.3 |                3.3249862390241703e-15
(1 row)

== 6 · «a menos de 20»: en 4326 el 20 son grados; con geography, metros
 distancia_m | a_menos_de_20_en_4326 | a_menos_de_20_m 
-------------+-----------------------+-----------------
       799.2 | t                     | f
(1 row)

== 7 · lo que no pide reproyectar: si dos geometrías se cruzan da lo mismo en 4326 y en 5348
 se_cruzan_en_4326 | se_cruzan_en_5348 
-------------------+-------------------
 t                 | t
(1 row)

== 8 · sumar un tipo de elemento es sumar una capa: la alcantarilla, como punto
CREATE TABLE
     capa     |  columna  |    tipo    | srid 
--------------+-----------+------------+------
 alcantarilla | geometria | POINT      | 4326
 bacheo       | geometria | POINT      | 4326
 tramo        | geometria | LINESTRING | 4326
(3 rows)

                                         Table "public.tramo"
     Column     |           Type            | Collation | Nullable |              Default              
----------------+---------------------------+-----------+----------+-----------------------------------
 id             | integer                   |           | not null | nextval('tramo_id_seq'::regclass)
 codigo         | text                      |           | not null | 
 prog_inicio_km | numeric(8,3)              |           | not null | 
 prog_fin_km    | numeric(8,3)              |           | not null | 
 geometria      | geometry(LineString,4326) |           |          | 
Indexes:
    "tramo_pkey" PRIMARY KEY, btree (id)
    "tramo_codigo_key" UNIQUE CONSTRAINT, btree (codigo)
Referenced by:
    TABLE "alcantarilla" CONSTRAINT "alcantarilla_tramo_id_fkey" FOREIGN KEY (tramo_id) REFERENCES tramo(id)
    TABLE "bacheo" CONSTRAINT "bacheo_tramo_id_fkey" FOREIGN KEY (tramo_id) REFERENCES tramo(id)

rc de psql (src/medir.sql): 0

######## src/fallas.sql
== F1 · un punto en la capa de tramos (que es de líneas)
psql:/ej/src/fallas.sql:6: ERROR:  Geometry type (Point) does not match column type (LineString)
SQLSTATE: 22023
== F2 · una línea en la capa de bacheos (que es de puntos)
psql:/ej/src/fallas.sql:12: ERROR:  Geometry type (LineString) does not match column type (Point)
SQLSTATE: 22023
== F3 · una línea en otro sistema (5348, en metros) en la columna de 4326
SQLSTATE: 22023
== F4 · la misma línea sin sistema declarado (SRID 0)
psql:/ej/src/fallas.sql:17: ERROR:  Geometry SRID (5348) does not match column SRID (4326)
INSERT 0 1
SQLSTATE: 00000
   codigo   | srid_guardado 
------------+---------------
 RN99990040 |          4326
(1 row)

DELETE 1
== F5 · una línea en metros (como de 5348) sin sistema declarado (SRID 0)
INSERT 0 1
SQLSTATE: 00000
   codigo   | srid_guardado |                 como_quedo                  
------------+---------------+---------------------------------------------
 RN99990040 |          4326 | LINESTRING(6460000 6170000,6464500 6166700)
(1 row)

DELETE 1
rc de psql (src/fallas.sql): 0

######## tests/comprobar.sql
psql:/ej/tests/comprobar.sql:33: NOTICE:  comprobaciones de EJ-N9.2: todas en verde (4326 = 0.053852 grados; 5348 = 5095.457 m; geography = 5094.459 m)
DO
rc de psql (tests/comprobar.sql): 0
== fin (postgres apagado) · rc 0
rc del contenedor: 0

### 2 · la imagen usada
RepoDigests: ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
contenedores guias-ej-n9-2 que quedan: 0
```

## 6. Cómo se reproduce

Desde la raíz del repo de guías, con bash y Docker Engine:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.2-Largo-En-Metros/correr.sh
```

No crea volúmenes ni publica puertos. La contraseña de la base se genera al azar en cada corrida y no queda escrita.
