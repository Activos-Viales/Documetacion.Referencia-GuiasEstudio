# EJ-N9.9 · Agrupar observaciones por radio — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las fallas provocadas
4. Lo que sirve a quien escribe
5. Salida completa
6. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 13:57:44 a 13:58:03, hora de Argentina (el contenedor muestra 16:57 UTC). Una sola corrida, sobre la carpeta como está.
- **Imagen:** `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`. Trae PostgreSQL 18.7 y PostGIS 3.7.0 (primera línea de la salida).
- **Motor:** Docker Engine 29.10.1.
- **Contenedor:** uno, `guias-ej-n9-9`, con `docker run --rm`, `--network none` (sin red), 2 CPU y 4 GB, y esta carpeta montada en `/ej` sólo para lectura. Terminó con salida 0.
- **`--user` no se usó:** la imagen arranca como root y baja a `postgres` por su cuenta (como en EJ-N9.2).
- **Datos ILUSTRATIVOS.** El tramo es `RN99990020`, con la línea del tramo sintético de EJ-N6.6, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`; EJ-N6.6 guarda ahora esa línea con el código `RN99990040`. Las once observaciones, la zona de interés y las cuatro posiciones del agente son inventadas, y cada una se ubica a una distancia elegida en metros desde un punto del tramo (función `sobre_el_tramo`), para que cada grupo se pueda comprobar a mano. Las observaciones de recorrida no están en el diccionario v1 del caso: `observacion` y `clasificacion` son nombres de este ejemplo.
- **Los sistemas de referencia son ILUSTRATIVOS:** se guarda en EPSG:4326 (grados) y se mide en EPSG:5348 (POSGAR 2007 / Argentina faja 6, metros), como en EJ-N9.2.
- **Sin .NET:** el ejemplo es SQL; `global.json` y `Directory.Packages.props` no aplican.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| capas | `tramo` (LineString), `observacion`, `zona_interes` y `posicion_agente` (Point), todas en 4326 | `geometry_columns` las muestra con su tipo y su SRID |
| 1 | Las distancias del armado | 1–2: 30 m; 1–3: 10 m (bache y fisura); 4–5 y 5–6: 40 m; 4–6: 80 m; 6–7: 1.564 m. Con `geography`, a lo sumo 0,3 m menos (6–7) |
| 2 | `grupos(50)` | Con GPS: `{1,2}`, `{3}`, `{4,5,6}`, `{7}`. Por mojón: `{8,9}` (RN9999, km 3,250, bache), `{10}` (fisura), `{11}` (km 3,300) |
| 3 | `grupos(20)` | Con GPS, cada observación sola. Por mojón, lo mismo que con 50: el radio no lo toca |
| 4 | `grupos(100)` | Igual que con 50: con estos datos no hay otra observación entre 50 y 100 m |
| 5 | El aviso a 300 m | A 450 y a 301 m, no avisa; a 299 y a 150 m, avisa (`ST_DWithin` en 5348) |
| 6 | Cuánto anticipa | 300 m a 60 km/h son 18 s |
| pruebas | `tests/comprobar.sql` | «todas en verde»; incluye que `ST_ClusterDBSCAN` con `minpoints => 1` da los mismos grupos que `ST_ClusterWithinWin` sobre estos datos |

## 3. Las fallas provocadas

Cada una cambia una sola cosa de la consulta de `src/agrupar.sql`.

| Falla | Qué cambia | Resultado |
| --- | --- | --- |
| F1 | El radio, 50, sobre la geometría guardada en 4326 | Un solo grupo de baches, `{1,2,4,5,6,7}`: 50 grados abarcan todo. La 7, a 1,5 km, queda con las demás |
| F2 | Sin `PARTITION BY clasificacion` | `{1,2,3}`: la fisura 3, a 10 m, cae en el grupo de los baches 1 y 2 |
| F3 | Las once observaciones en la misma ventana, sin la rama por mojón | Las 8 a 11, sin geometría, quedan con grupo nulo: sin la regla de ruta, progresiva y clasificación, no se agrupan |

## 4. Lo que sirve a quien escribe

- **«El mismo bache» son dos condiciones:** cerca *y* de la misma clasificación (F2 muestra qué pasa si falta la segunda).
- **Cerca, en metros:** el radio se aplica en un sistema métrico (5348); en 4326 «50» son grados (F1), el mismo error que en EJ-N9.2 con el largo.
- **El radio es un supuesto:** se cambia en la llamada, `grupos(20)`, sin tocar la consulta, y cambia los grupos (paso 3). Que con 100 m dé lo mismo que con 50 depende de estos datos, no es una regla.
- **Encadenado:** `ST_ClusterWithinWin` junta dos observaciones si están a menos del radio directamente o a través de otras. La 4 y la 6 están a 80 m y quedan en el mismo grupo con 50 m, por la 5. Si la regla del caso pidiera «todas a menos de 50 m entre sí», esta función no la cumple; el ejemplo no decide cuál es la regla.
- **Sin GPS no hay radio:** las ubicadas por mojón se agrupan por igualdad de ruta, progresiva y clasificación, en una rama aparte (F3). Si la progresiva de dos observaciones difiere en 50 m (km 3,250 y 3,300), no se juntan.
- **El aviso es la misma pregunta con otro número:** ¿está a menos de `aviso_m`? (`ST_DWithin`). El valor vive en la zona de interés, con 300 por defecto.
- **Lo que no muestra:** el índice espacial, el rendimiento con muchas observaciones y la pantalla de revisión.

## 5. Salida completa

La salida de `correr.sh`, sin las líneas del lanzador del entorno de la corrida.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · un contenedor: crea las capas, agrupa, avisa, provoca las fallas y comprueba
== contenedor cdca27dbc2a2 · 2026-12-09T16:57:50Z
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0

######## src/capas.sql
== capas.sql: la extensión, el tramo, las observaciones y una zona de interés
psql:/ej/src/capas.sql:5: NOTICE:  extension "postgis" already exists, skipping
CREATE EXTENSION
CREATE TABLE
INSERT 0 1
CREATE FUNCTION
CREATE TABLE
INSERT 0 7
INSERT 0 4
CREATE TABLE
INSERT 0 1
CREATE TABLE
INSERT 0 4
      capa       |    tipo    | srid 
-----------------+------------+------
 observacion     | POINT      | 4326
 posicion_agente | POINT      | 4326
 tramo           | LINESTRING | 4326
 zona_interes    | POINT      | 4326
(4 rows)

rc de psql (src/capas.sql): 0

######## src/agrupar.sql
== agrupar.sql
CREATE FUNCTION

-- 1 · las distancias que importan, en metros (5348 y elipsoide)
 de | a | clasificaciones | m_5348  | m_geography 
----+---+-----------------+---------+-------------
  1 | 2 | bache / bache   |   30.00 |       29.99
  1 | 3 | bache / fisura  |   10.00 |       10.00
  4 | 5 | bache / bache   |   40.00 |       39.99
  4 | 6 | bache / bache   |   80.00 |       79.98
  5 | 6 | bache / bache   |   40.00 |       39.99
  6 | 7 | bache / bache   | 1564.17 |     1563.87


-- 2 · radio 50 m, el valor por defecto (un supuesto a calibrar)
            grupo             | clasificacion |   ids   |                  como                  
------------------------------+---------------+---------+----------------------------------------
 gps bache 1                  | bache         | {1,2}   | radio 50 m
 gps fisura 0                 | fisura        | {3}     | radio 50 m
 gps bache 0                  | bache         | {4,5,6} | radio 50 m
 gps bache 2                  | bache         | {7}     | radio 50 m
 mojón RN9999 km 3.250 bache  | bache         | {8,9}   | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.250 fisura | fisura        | {10}    | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.300 bache  | bache         | {11}    | misma ruta, progresiva y clasificación


-- 3 · el mismo pedido con radio 20 m: se cambia el número, no la consulta
            grupo             | clasificacion |  ids  |                  como                  
------------------------------+---------------+-------+----------------------------------------
 gps bache 3                  | bache         | {1}   | radio 20 m
 gps bache 1                  | bache         | {2}   | radio 20 m
 gps fisura 0                 | fisura        | {3}   | radio 20 m
 gps bache 0                  | bache         | {4}   | radio 20 m
 gps bache 4                  | bache         | {5}   | radio 20 m
 gps bache 5                  | bache         | {6}   | radio 20 m
 gps bache 2                  | bache         | {7}   | radio 20 m
 mojón RN9999 km 3.250 bache  | bache         | {8,9} | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.250 fisura | fisura        | {10}  | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.300 bache  | bache         | {11}  | misma ruta, progresiva y clasificación


-- 4 · radio 100 m
            grupo             | clasificacion |   ids   |                  como                  
------------------------------+---------------+---------+----------------------------------------
 gps bache 1                  | bache         | {1,2}   | radio 100 m
 gps fisura 0                 | fisura        | {3}     | radio 100 m
 gps bache 0                  | bache         | {4,5,6} | radio 100 m
 gps bache 2                  | bache         | {7}     | radio 100 m
 mojón RN9999 km 3.250 bache  | bache         | {8,9}   | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.250 fisura | fisura        | {10}    | misma ruta, progresiva y clasificación
 mojón RN9999 km 3.300 bache  | bache         | {11}    | misma ruta, progresiva y clasificación


-- 5 · el aviso por cercanía: ¿el agente está a menos de la distancia de aviso de la zona?
 posicion | aviso_m | m_5348 | avisa 
----------+---------+--------+-------
        1 |     300 | 450.00 | f
        2 |     300 | 301.00 | f
        3 |     300 | 299.00 | t
        4 |     300 | 150.00 | t


-- 6 · cuánto anticipa el aviso: 300 m a 60 km/h, en segundos
  segundos_a_60_kmh  
---------------------
 18.0000000000000000

rc de psql (src/agrupar.sql): 0

######## src/fallas.sql
== fallas.sql

-- F1 · el radio en el sistema guardado (4326): «50» son 50 grados, no 50 metros
 clasificacion | grupo |      ids      
---------------+-------+---------------
 bache         |     0 | {1,2,4,5,6,7}
 fisura        |     0 | {3}


-- F2 · sin separar por clasificación: la fisura 3 cae en el grupo de los baches 1 y 2
 grupo |   ids   | clasificaciones 
-------+---------+-----------------
     0 | {1,2,3} | {bache,fisura}
     1 | {4,5,6} | {bache}
     2 | {7}     | {bache}


-- F3 · todas las observaciones a la misma ventana: las ubicadas por mojón no tienen geometría y quedan sin grupo
 id | clasificacion |  ruta  | progresiva | grupo 
----+---------------+--------+------------+-------
  1 | bache         |        |            |     1
  2 | bache         |        |            |     1
  3 | fisura        |        |            |     0
  4 | bache         |        |            |     3
  5 | bache         |        |            |     3
  6 | bache         |        |            |     3
  7 | bache         |        |            |     4
  8 | bache         | RN9999 |      3.250 |      
  9 | bache         | RN9999 |      3.250 |      
 10 | fisura        | RN9999 |      3.250 |      
 11 | bache         | RN9999 |      3.300 |      

rc de psql (src/fallas.sql): 0

######## tests/comprobar.sql
== comprobar.sql
CREATE FUNCTION
psql:/ej/tests/comprobar.sql:52: NOTICE:  comprobar.sql: todas en verde
DO
rc de psql (tests/comprobar.sql): 0
== fin (postgres apagado) · rc 0
rc del contenedor: 0

### 2 · la imagen usada
RepoDigests: ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
contenedores guias-ej-n9-9 que quedan: 0
```

## 6. Cómo se reproduce

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.9-Agrupar-Por-Radio/correr.sh
```

Para probar otro radio, se cambia el número en una llamada: `SELECT * FROM grupos(35);`.
