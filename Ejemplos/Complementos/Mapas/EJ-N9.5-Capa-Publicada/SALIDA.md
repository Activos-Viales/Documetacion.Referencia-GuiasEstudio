# EJ-N9.5 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 13:03:40 a 13:03:58, hora de Argentina (la base muestra la hora en UTC: 16:03).
- **Imágenes:** `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; PostgreSQL 18.7, PostGIS 3.7.0) y `qgis/qgis:3.44.16-noble` (digest `sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c`; QGIS 3.44.16). Docker Engine 29.10.1.
- **La orden:** `bash correr.sh`, desde esta carpeta, sin `CLAVES`: las claves se inventaron para la corrida y no aparecen en la salida. En la computadora donde corrió, cada contenedor se lanzó con otro lanzador (`LANZAR`), que agrega límites de CPU y memoria; sus líneas no se muestran.
- **Red y volúmenes:** como EJ-N9.4: la base sin red y con los datos en memoria; QGIS sólo ve el `127.0.0.1` de la base; ninguna tesela.
- **La función de la regla:** `ST_CoveredBy`. La referencia oficial de PostGIS, abierta el 2026-12-09 (https://postgis.net/docs/ST_CoveredBy.html), dice que devuelve verdadero «if every point in Geometry/Geography A lies inside» B, o sea, que «no point of A lies outside (in the exterior of) B», y recomienda usarla en lugar de `ST_Within`, que tiene la particularidad de que «boundaries are not within their geometry». Las citas salen de una extracción de la página; la versión del manual no se leyó: SIN VERIFICAR.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | La base de EJ-N9.4 desde cero, más `capa-y-reglas.sql` (paso 70) | lista |
| 2 | Los datos, cada uno con la cuenta de su vía | el técnico dibuja tres líneas y da de alta un tramo sin código ni ruta; la aplicación da de alta `RN99980010` y lo da de baja. Todo 00000 |
| 3 | La regla de la provincia | la línea que sale del límite: técnico (modificación y alta) y aplicación (alta), **23514** «el tramo … queda fuera de la provincia»; la cuenta de administración también. **Falla provocada:** con la regla apagada dentro de una transacción, la línea entra (`dentro_de_la_provincia = f`); el `ROLLBACK` la deja como estaba |
| 3b | Las dos reglas del código (`tests/reglas-del-codigo.sql`, corrida aparte, con `ROLLBACK`) | los dos `CHECK` entran sobre los datos del paso 2; el ejemplo del caso (`RN99990050` con la ruta `RH0001`) y el código de siete dígitos, **23514**; el tramo sin código ni ruta y el alta de la aplicación, 00000; después del `ROLLBACK`, 0 reglas en la tabla |
| 3c | El técnico cambia de rol dentro de la sesión (`tests/cambio-de-rol.sql`, corrida aparte, con `ROLLBACK`) | con `SET ROLE tramos_qgis`, `current_user` pasa a `tramos_qgis` y `session_user` sigue en `tramos_tecnico`; corrige la línea de `RN99980010` (00000) y el autor de la modificación pasa de `beto.carga` a `tramos_tecnico`, no al rol. `SET ROLE tramos_aplicacion`, **42501**: no es miembro |
| 3d | Las cuentas de las vías intentan apagar la regla (`tests/sin-estructura.sql`, con cada cuenta) | `tramos_app`, `tramos_tecnico` y `tramos_consulta`: `ALTER TABLE … DISABLE TRIGGER`, **42501** «must be owner of table Tramos»; la regla sigue habilitada (`O`) |
| 4 | La cuenta de consulta | la capa publicada trae 3 tramos, con ruta, zona, superficie legible, incompleto y largo en metros; **falla provocada:** la tabla trae 4, con la baja. Consulta no puede deshacer la baja (42501) ni escribir en la capa (55000: la vista no se actualiza) |
| 5 | QGIS como consulta | la capa publicada, 3 elementos; la tabla, 4; sin edición; la captura del mapa de la capa publicada. rc 0 |
| 6 | QGIS como técnico | **falla:** el guardado de la línea afuera lo rechaza la base, y QGIS muestra el mensaje de la regla; **edición simultánea:** A y B guardan sin error y queda la línea de B, la última. rc 0 |
| 7 | Las comprobaciones | la capa sin bajas y con todos los vigentes, ninguna línea fuera de la provincia, el tramo sin código marcado incompleto: en verde |
| 8 | El proyecto `.qgs` | 0 datos de conexión con `password=` o `user=` |
| 9 | Cierre | 0 contenedores; ningún volumen |

## Lo que sirve a quien escribe

- **La capa publicada es una vista,** no una copia: la baja de la aplicación desaparece de la capa en el mismo instante, y el mapa y QGIS leen lo mismo. Quien abre la tabla ve también la baja, marcada (paso 4: 3 frente a 4).
- **La vista no se puede editar** (55000): para QGIS es una capa de sólo lectura, aunque la cuenta tuviera permisos. Se edita la tabla; se publica la vista.
- **La regla vive en la base y no mira quién escribe:** rechaza al técnico, a la aplicación y a la cuenta de administración, con el mismo código (23514) y el mismo mensaje. QGIS no valida nada: el mensaje que muestra al guardar es el de la base. Sólo apagando el disparador la línea entra, y eso lo puede hacer únicamente la dueña de la tabla o la administración.
- **Edición simultánea:** QGIS no avisa nada; las dos ediciones se guardan y queda la última. Es el riesgo que el organismo aceptó («prevalece el último que guarda»).
- **El tramo sin código ni ruta** lo da de alta el técnico (alta de tramos) y la capa lo marca incompleto; su autor de alta es `tramos_tecnico`.
- **Los datos de la regla son ILUSTRATIVOS:** el límite es un rectángulo de -58,6 a -58,2 y de -34,8 a -34,4, no el de la provincia; la línea «de afuera» termina en -58,65.
- **Lo que no hace:** la prueba automatizada de consulta y de provincia (EJ-N5.13, guía 2, que lee `src/capa-y-reglas.sql` por su ruta), el cruce con una capa externa (prueba 9 del Anexo B, segunda parte) y el mapa del panel (U-N9.4).

## Salida completa

Lo que imprimió `correr.sh`, tal cual. Los `###` separan los pasos; `--- cuenta: orden` muestra cada orden SQL con la cuenta que la manda, y `SQLSTATE` su código (00000: sin error); `########` marca cada orden dentro del contenedor de QGIS y `rc:` su código de salida.

```text
2026-12-09T13:03:40-03:00
$ bash correr.sh
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · la base de EJ-N9.4 desde cero, más la capa publicada y la regla (70-capa-y-reglas.sh)
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/40-cuentas-qgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/60-tramos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/70-capa-y-reglas.sh

### 2 · los datos, cada uno con la cuenta de su vía (lo que haría QGIS, por SQL)
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.4 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
SQLSTATE: 00000
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.32 -34.635, -58.3 -34.65)', 4326) WHERE "Codigo" = 'RN99990030'
SQLSTATE: 00000
--- tramos_app: INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion") VALUES ('3f1c2a10-0000-4000-8000-000000000040', 'RN99980010', 1, 0, 8, 'RN9998', 'ana.carga', 'ana.carga')
SQLSTATE: 00000
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.45 -34.5, -58.42 -34.55)', 4326) WHERE "Codigo" = 'RN99980010'
SQLSTATE: 00000
--- tramos_app: UPDATE "Tramos" SET "DadoDeBaja" = true, "AutorDeLaModificacion" = 'beto.carga' WHERE "Codigo" = 'RN99980010'
SQLSTATE: 00000
--- tramos_tecnico: INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000050', 2, 20, 23, ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.27 -34.67)', 4326))
SQLSTATE: 00000

### 3 · la regla de la provincia: una línea que sale del límite no entra, venga de donde venga
--- tramos_tecnico: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030'
ERROR:  el tramo RN99990030 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- tramos_tecnico: INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000060', 2, 0, 3, ST_GeomFromText('LINESTRING(-59.0 -34.6, -58.9 -34.6)', 4326))
ERROR:  el tramo (sin código) queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- tramos_app: INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES ('3f1c2a10-0000-4000-8000-000000000070', 'RH00010010', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326))
ERROR:  el tramo RH00010010 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
SQLSTATE: 23514
--- la cuenta de administración tampoco la saltea, salvo que apague la regla (falla provocada, con ROLLBACK):
ERROR:  el tramo RN99990030 queda fuera de la provincia
HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
Null display is "(sin dato)".
BEGIN
ALTER TABLE
UPDATE 1
   Codigo   |                      geometria                       | dentro_de_la_provincia 
------------+------------------------------------------------------+------------------------
 RN99990030 | LINESTRING(-58.35 -34.62,-58.5 -34.64,-58.65 -34.66) | f
(1 row)

ROLLBACK
   Codigo   |            geometria_despues_del_rollback             
------------+-------------------------------------------------------
 RN99990030 | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65)
(1 row)


### 4 · la cuenta de consulta: la capa publicada y la tabla
Null display is "(sin dato)".
== la capa publicada (capa_tramos): lo que muestra el mapa
   Codigo   | RutaCodigo |      Ruta       |    Zona    | km_origen | km_destino |   Superficie   | Incompleto | largo_dibujo_m 
------------+------------+-----------------+------------+-----------+------------+----------------+------------+----------------
 RN99990020 | RN9999     | Ruta de ejemplo | Zona Norte |     0.000 |     12.500 | pavimentada    | f          |         5094.5
 RN99990030 | RN9999     | Ruta de ejemplo | Zona Norte |    12.500 |     20.000 | no pavimentada | f          |         5691.2
 (sin dato) | (sin dato) | (sin dato)      | (sin dato) |    20.000 |     23.000 | no pavimentada | t          |         3533.4
(3 rows)

== falla provocada: la tabla "Tramos", que trae también las bajas
   Codigo   | DadoDeBaja | modificado_por 
------------+------------+----------------
 RN99980010 | t          | beto.carga
 RN99990020 | f          | tramos_tecnico
 RN99990030 | f          | tramos_tecnico
 (sin dato) | f          | tramos_tecnico
(4 rows)

== cuántos hay en cada una
 en_la_capa | en_la_tabla | bajas 
------------+-------------+-------
          3 |           4 |     1
(1 row)

--- tramos_consulta: UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980010'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_consulta: UPDATE capa_tramos SET "Codigo" = 'RN99990099' WHERE "Codigo" = 'RN99990030'
ERROR:  cannot update view "capa_tramos"
DETAIL:  Views that do not select from a single table or view are not automatically updatable.
HINT:  To enable updating the view, provide an INSTEAD OF UPDATE trigger or an unconditional ON UPDATE DO INSTEAD rule.
SQLSTATE: 55000

### 5 · QGIS con la cuenta de consulta: arma el proyecto, compara la capa con la tabla y exporta el mapa

######## python3 armar-proyecto.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos
Capa publicada · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 3 elementos
proyecto guardado: True /ej/src/capa-publicada.qgs
rc: 0

######## python3 ver-como-consulta.py /ej/capturas/capa-publicada.png
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_consulta
proyecto abierto: True
Capa publicada · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 3 elementos
  lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos
  lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
capa publicada:
  NULL · ruta NULL (NULL, NULL) · km 20.0 a 23.0 · no pavimentada · incompleto True · 3533.4 m de dibujo
  RN99990020 · ruta RN9999 (Ruta de ejemplo, Zona Norte) · km 0.0 a 12.5 · pavimentada · incompleto False · 5094.5 m de dibujo
  RN99990030 · ruta RN9999 (Ruta de ejemplo, Zona Norte) · km 12.5 a 20.0 · no pavimentada · incompleto False · 5691.2 m de dibujo
tabla (falla provocada: abrir la tabla en lugar de la capa):
  NULL · dado de baja False
  RN99980010 · dado de baja True
  RN99990020 · dado de baja False
  RN99990030 · dado de baja False
captura: /ej/capturas/capa-publicada.png · guardada True · 900×600 · colores distintos (un píxel de cada 2×2): 43
resultado de consulta: como se esperaba
rc: 0
rc del contenedor de QGIS: 0

### 6 · QGIS con la cuenta del técnico: la regla frena el guardado; dos ediciones a la vez

######## python3 editar-como-tecnico.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
proyecto abierto: True
Tramos (tabla, con bajas) · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 4 elementos

1 · falla provocada: llevar la línea de RN99990030 fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990030 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    

2 · edición simultánea de RN99990020: A y B abren la capa, cambian la línea y guardan, primero A y después B
   A cambia: True · B cambia: True
   A guarda: True 
   B guarda: True 
   la línea que quedó: LineString (-58.4 -34.6, -58.38 -34.62, -58.35 -34.62) · es la de B: True

después:
  NULL · LineString (-58.3 -34.65, -58.27 -34.67) · alta tramos_tecnico · modificación tramos_tecnico 2026-12-09 16:03:45 UTC
  RN99980010 · LineString (-58.45 -34.5, -58.42 -34.55) · alta ana.carga · modificación beto.carga 2026-12-09 16:03:45 UTC
  RN99990020 · LineString (-58.4 -34.6, -58.38 -34.62, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:54 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:45 UTC
resultado del técnico: como se esperaba
rc: 0
rc del contenedor de QGIS: 0

### 7 · las comprobaciones
Null display is "(sin dato)".
    codigo    | baja |    alta_por    | modificado_por |      modificado_el      |                       geometria                       | dentro 
--------------+------+----------------+----------------+-------------------------+-------------------------------------------------------+--------
 RN99980010   | t    | ana.carga      | beto.carga     | 2026-12-09 16:03:45 UTC | LINESTRING(-58.45 -34.5,-58.42 -34.55)                | t
 RN99990020   | f    | ana.carga      | tramos_tecnico | 2026-12-09 16:03:54 UTC | LINESTRING(-58.4 -34.6,-58.38 -34.62,-58.35 -34.62)   | t
 RN99990030   | f    | beto.carga     | tramos_tecnico | 2026-12-09 16:03:45 UTC | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65) | t
 (sin código) | f    | tramos_tecnico | tramos_tecnico | 2026-12-09 16:03:45 UTC | LINESTRING(-58.3 -34.65,-58.27 -34.67)                | t
(4 rows)

psql:/ej95/tests/comprobar.sql:22: NOTICE:  comprobaciones de EJ-N9.5: todas en verde
DO

### 8 · el proyecto no guarda credenciales
datasource>
datasource>
datasource>dbname='tramos' host=127.0.0.1 port=5432 key='Id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."capa_tramos" (Geometria)
datasource>
datasource>dbname='tramos' host=127.0.0.1 port=5432 key='Id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."Tramos" (Geometria)
datasource>
datos de conexión con password= o user=: 0

### 9 · cierre: se para la base y no queda nada
contenedores guias-ej-n9-5 que quedan: 0
["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
rc final: 0
[rc=0]
2026-12-09T13:03:58-03:00
```

## Paso 3b · las dos reglas del código (corrida aparte)

Corrió el 2026-12-10, de 01:04:43 a 01:06:51, hora de Argentina: los pasos 0 a 2 de `correr.sh`, tal cual, y después, con la cuenta de administración, `tests/reglas-del-codigo.sql`, que hace todo dentro de una transacción y la deshace. Mismas imágenes y mismo lanzador que arriba; las claves, inventadas para la corrida. Los pasos 0 a 2 dieron lo mismo que arriba (todo 00000) y no se repiten. La orden, desde esta carpeta y con la base del paso 1 encendida:

```bash
docker exec guias-ej-n9-5-pg psql -U postgres -d tramos -f /ej95/tests/reglas-del-codigo.sql
```

```text
### 3b · las dos reglas del código (tests/reglas-del-codigo.sql, con ROLLBACK)
Null display is "(sin dato)".
BEGIN
--- administración: los dos CHECK sobre la tabla con los datos del paso 2 (si una fila no cumple, no entran)
ALTER TABLE
ALTER TABLE
SQLSTATE: 00000
SET
--- tramos_tecnico: el ejemplo del caso, código RN99990050 con la ruta RH0001
psql:/ej95/tests/reglas-del-codigo.sql:19: ERROR:  new row for relation "Tramos" violates check constraint "CK_Tramos_RutaDelCodigo"
SQLSTATE: 23514
--- tramos_tecnico: un código con otro formato (RN9999005, siete dígitos)
psql:/ej95/tests/reglas-del-codigo.sql:22: ERROR:  new row for relation "Tramos" violates check constraint "CK_Tramos_CodigoFormato"
SQLSTATE: 23514
--- tramos_tecnico: un tramo sin código ni ruta (queda incompleto)
INSERT 0 1
SQLSTATE: 00000
RESET
SET
--- tramos_app: el alta de la aplicación, con código y ruta que cumplen
INSERT 0 1
SQLSTATE: 00000
RESET
--- lo que quedó en la tabla, dentro de la transacción
   Codigo   | RutaCodigo | incompleto |  AutorDelAlta  
------------+------------+------------+----------------
 RN99980010 | RN9998     | f          | ana.carga
 RN99980020 | RN9998     | f          | ana.carga
 RN99990020 | RN9999     | f          | ana.carga
 RN99990030 | RN9999     | f          | beto.carga
 (sin dato) | (sin dato) | t          | tramos_tecnico
 (sin dato) | (sin dato) | t          | tramos_tecnico
(6 rows)

ROLLBACK
 reglas_del_codigo_despues_del_rollback 
----------------------------------------
                                      0
(1 row)

### cierre
contenedores guias-ej-n9-5 que quedan: 0
```

## Pasos 3c y 3d · el cambio de rol y las órdenes de estructura (corrida aparte)

Corrió el 2026-12-10, de 06:22:22 a 06:23:38, hora de Argentina: los pasos 0 a 2 de `correr.sh`, tal cual, y después, con la cuenta de cada vía, por TCP y con su clave, `tests/cambio-de-rol.sql` (sólo el técnico) y `tests/sin-estructura.sql` (las tres). Mismas imágenes y el mismo tipo de lanzador que arriba; las claves, inventadas para la corrida. Los pasos 0 a 2 dieron lo mismo que arriba (todo 00000) y no se repiten. Las órdenes, desde esta carpeta, con la base del paso 1 encendida y la clave de cada cuenta en `PGPASSWORD`:

```bash
docker exec -i -e PGPASSWORD guias-ej-n9-5-pg psql -h 127.0.0.1 -U tramos_tecnico -d tramos -f /ej95/tests/cambio-de-rol.sql
for c in tramos_app tramos_tecnico tramos_consulta; do   # con la clave de cada una en PGPASSWORD
  docker exec -i -e PGPASSWORD guias-ej-n9-5-pg psql -h 127.0.0.1 -U $c -d tramos -f /ej95/tests/sin-estructura.sql
done
```

```text
### 3c · el técnico cambia de rol dentro de la sesión (tests/cambio-de-rol.sql, con ROLLBACK)
Null display is "(sin dato)".
--- antes: RN99980010 lo modificó por última vez la aplicación
   Codigo   | AutorDeLaModificacion 
------------+-----------------------
 RN99980010 | beto.carga
(1 row)

BEGIN
  session_user  |  current_user  
----------------+----------------
 tramos_tecnico | tramos_tecnico
(1 row)

--- tramos_tecnico toma el rol tramos_qgis y corrige la línea de RN99980010
SET
  session_user  | current_user 
----------------+--------------
 tramos_tecnico | tramos_qgis
(1 row)

UPDATE 1
SQLSTATE: 00000
   Codigo   | AutorDeLaModificacion 
------------+-----------------------
 RN99980010 | tramos_tecnico
(1 row)

ROLLBACK
--- un rol del que no es miembro no se puede tomar: el técnico no pasa a ser la aplicación
psql:/ej95/tests/cambio-de-rol.sql:18: ERROR:  permission denied to set role "tramos_aplicacion"
SQLSTATE: 42501
  session_user  |  current_user  
----------------+----------------
 tramos_tecnico | tramos_tecnico
(1 row)


### 3d · las cuentas de las vías no pueden apagar la regla (tests/sin-estructura.sql)
--- tramos_app
 session_user 
--------------
 tramos_app
(1 row)

psql:/ej95/tests/sin-estructura.sql:5: ERROR:  must be owner of table Tramos
SQLSTATE: 42501
       tgname        | tgenabled 
---------------------+-----------
 TR_Tramos_Provincia | O
(1 row)

--- tramos_tecnico
  session_user  
----------------
 tramos_tecnico
(1 row)

SQLSTATE: 42501
psql:/ej95/tests/sin-estructura.sql:5: ERROR:  must be owner of table Tramos
       tgname        | tgenabled 
---------------------+-----------
 TR_Tramos_Provincia | O
(1 row)

--- tramos_consulta
  session_user   
-----------------
 tramos_consulta
(1 row)

psql:/ej95/tests/sin-estructura.sql:5: ERROR:  must be owner of table Tramos
SQLSTATE: 42501
       tgname        | tgenabled 
---------------------+-----------
 TR_Tramos_Provincia | O
(1 row)


### cierre
contenedores guias-ej-n9-5 que quedan: 0
```

Se lee así. **3c:** el autor sale de `session_user`, la cuenta con la que se abrió la conexión; `SET ROLE` cambia `current_user` y no la firma. Un rol del que la cuenta no es miembro no se puede tomar. **3d:** apagar un disparador es una orden de estructura, y la base se la niega a las tres cuentas de las vías con el mismo código; en la falla provocada del paso 3 la dio la cuenta de administración. En el segundo bloque de 3d, `SQLSTATE: 42501` sale antes que la línea `ERROR`: psql escribe el error por otra salida, y el orden en que se juntan no es el de las órdenes.
