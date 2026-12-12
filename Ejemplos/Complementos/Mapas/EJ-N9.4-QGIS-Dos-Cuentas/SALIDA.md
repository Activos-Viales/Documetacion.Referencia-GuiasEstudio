# EJ-N9.4 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 13:03:19 a 13:03:40, hora de Argentina (la base muestra la hora en UTC: 16:03). Una corrida anterior, el mismo día a las 12:58, dio el mismo resultado en la base; el guion del técnico la marcó «distinto de lo esperado» por un error del guion, que contaba «borrar» como aceptado (QGIS no lo ofrecía y no había nada que guardar). Se corrigió `src/comun.py` y se volvió a correr; esta es la salida de la segunda.
- **Imágenes:** `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; PostgreSQL 18.7, PostGIS 3.7.0) y `qgis/qgis:3.44.16-noble` (digest `sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c`; QGIS 3.44.16). Docker Engine 29.10.1.
- **La orden:** `bash correr.sh`, desde esta carpeta, sin `CLAVES`: las claves se inventaron para la corrida y no aparecen en la salida. En la computadora donde corrió, cada contenedor se lanzó con otro lanzador (`LANZAR`), que agrega límites de CPU y memoria; sus líneas no se muestran.
- **Red:** ninguna. La base corre con `--network none` y QGIS en la red de la base (`--network container:`), donde sólo ve su `127.0.0.1`. Ninguna tesela: el mapa se exporta sin fondo de calles.
- **Volúmenes:** ninguno. La base guarda sus datos en memoria (`--tmpfs`) y se borra al pararla.

## Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | La base desde cero, con los pasos 20 a 60 | lista; las cuentas, el esquema del caso con su disparador, la geometría y los permisos por columna, y dos tramos sin línea dados de alta por la aplicación (`ana.carga`, `beto.carga`) |
| 2 | Qué puede cada cuenta, según la base | aplicación: lee, da de alta, modifica todo menos la línea, no borra; técnico (rol `tramos_qgis`): lee, da de alta, modifica la línea, el código y la ruta, no borra; consulta: sólo lee |
| 3 | QGIS como técnico | completa la línea de los dos tramos (`SUCCESS: 2 geometries were changed`). **Fallas:** borrar no se ofrece (QGIS no habilita «Delete Features»); la progresiva y la firma a nombre de `ana.carga` salen al guardar con `permission denied for table Tramos`. rc 0 |
| 4 | QGIS como consulta | ve las dos líneas con su autor; QGIS no ofrece editar (`layer not editable`) ni mover ni borrar. rc 0 |
| 5 | Capa, autor y fecha | alta de `ana.carga` y `beto.carga` a las 16:03:24 UTC; modificación de `tramos_tecnico` a las 16:03:30 UTC; las comprobaciones, en verde |
| 6 | Las mismas fallas por SQL | la aplicación mueve la línea: 42501; el técnico borra: 42501; el técnico firma como `ana.carga`: 42501; consulta cambia un código: 42501. La aplicación sí modifica sus columnas y firma con su autor: 00000 |
| 7 | El proyecto `.qgs` | la conexión sin usuario ni clave: 0 datos de conexión con `password=` o `user=` |
| 8 | Cierre | 0 contenedores; ningún volumen |

## Lo que sirve a quien escribe

- **QGIS le pregunta a la base qué puede hacer la cuenta.** Con el técnico ofrece agregar, cambiar atributos y cambiar geometrías, y no ofrece borrar; con la cuenta de consulta no ofrece ninguna edición. Lo que QGIS sí ofrece (cambiar atributos) lo frena la base columna por columna al guardar.
- **El autor y la fecha los pone la base,** con el disparador del caso (el mecanismo «la base los pone» del ADR abierto de la guía 1, ILUSTRATIVO aquí): el técnico sólo cambió la línea y quedó `tramos_tecnico` como autor de la modificación, con la hora del servidor. El autor del alta no cambió.
- **«Sin suplantación» tiene dos capas:** la cuenta del técnico no puede escribir la columna del autor (42501), y aunque pudiera, el disparador la pisa con el nombre de la cuenta. La aplicación sí escribe el autor: la base le cree porque su cuenta está en el rol `tramos_aplicacion` (paso 6: queda `ana.carga`).
- **La aplicación no toca la línea de un tramo existente** (42501), pero el alta sigue con permiso sobre la tabla entera, porque EF Core nombra todas las columnas en el `INSERT`: podría dar de alta un tramo con línea. Es el límite que ya mostró la guía 1 (EJ-N2.10).
- **Ningún archivo del ejemplo guarda credenciales:** QGIS toma usuario y clave del entorno (`PGUSER`, `PGPASSWORD`) y el mismo `tramos.qgs` sirvió para las dos cuentas.
- **Lo que no muestra:** la corrección de la geometría de un elemento (el bacheo de esta base no tiene geometría todavía), la capa publicada y la regla de la provincia (EJ-N9.5), y QGIS de escritorio con su ventana: aquí corre sin pantalla, con PyQGIS.

## Salida completa

Lo que imprimió `correr.sh`, tal cual. Los `###` separan los pasos; `########` marca cada orden dentro del contenedor de QGIS y `rc:` su código de salida.

```text
2026-12-09T13:03:19-03:00
$ bash correr.sh
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)

### 1 · la base desde cero, sin red y sin puertos, en segundo plano
127.0.0.1:5432 - accepting connections
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) · PostGIS 3.7.0
CREATE DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
CREATE DATABASE
CREATE EXTENSION
CREATE EXTENSION
CREATE EXTENSION
CREATE EXTENSION
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
CREATE ROLE
CREATE ROLE
CREATE ROLE
CREATE ROLE
GRANT ROLE
ALTER DATABASE
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
CREATE TABLE
CREATE TABLE
CREATE TABLE
CREATE TABLE
CREATE INDEX
CREATE INDEX
CREATE INDEX
CREATE INDEX
INSERT 0 1
CREATE TABLE
CREATE INDEX
INSERT 0 1
ALTER TABLE
ALTER TABLE
ALTER TABLE
ALTER TABLE
ALTER TABLE
GRANT
GRANT
GRANT
CREATE FUNCTION
CREATE TRIGGER
INSERT 0 1
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/40-cuentas-qgis.sh
CREATE ROLE
CREATE ROLE
GRANT ROLE
ALTER TABLE
REVOKE
GRANT
REVOKE
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
INSERT 0 2
INSERT 0 3
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/60-tramos.sql
INSERT 0 2

### 2 · qué puede cada cuenta, según la base
Null display is "(sin dato)".
     cuenta      | superusuario |   en_los_roles    
-----------------+--------------+-------------------
 tramos_app      | f            | tramos_aplicacion
 tramos_consulta | f            | 
 tramos_tecnico  | f            | tramos_qgis
(3 rows)

 permiso | tramos_app | tramos_tecnico | tramos_consulta |         sobre         
---------+------------+----------------+-----------------+-----------------------
 SELECT  | t          | t              | t               | (la tabla)
 INSERT  | t          | t              | f               | (la tabla)
 UPDATE  | f          | t              | f               | Geometria
 UPDATE  | t          | t              | f               | Codigo
 UPDATE  | t          | t              | f               | RutaCodigo
 UPDATE  | t          | f              | f               | ProgresivaOrigenKm
 UPDATE  | t          | f              | f               | AutorDeLaModificacion
 DELETE  | f          | f              | f               | (la tabla)
(8 rows)


### 3 · QGIS con la cuenta del técnico: arma el proyecto, completa las líneas y prueba tres cambios ajenos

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

######## python3 armar-proyecto.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
proyecto guardado: True /ej/src/tramos.qgs
rc: 0

######## python3 editar-como-tecnico.py /ej/capturas/tramos-en-qgis.png
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
proyecto abierto: True /ej/src/tramos.qgs
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990020 · (sin dibujo) · alta ana.carga · modificación ana.carga 2026-12-09 16:03:24 UTC
  RN99990030 · (sin dibujo) · alta beto.carga · modificación beto.carga 2026-12-09 16:03:24 UTC

1 · completar la línea de los dos tramos
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 2 geometries were changed.
2 · falla provocada: borrar RN99990030
    QGIS acepta el cambio en la capa: False · commitChanges: True
3 · falla provocada: cambiar la progresiva de origen de RN99990030 (de 12,5 a 13)
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 attribute value change(s) not applied.
     
  Provider errors:
         PostGIS error while changing attributes: ERROR:  permission denied for table Tramos
    
4 · falla provocada: firmar la modificación de RN99990020 como ana.carga
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 attribute value change(s) not applied.
     
  Provider errors:
         PostGIS error while changing attributes: ERROR:  permission denied for table Tramos
    

después:
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
captura: /ej/capturas/tramos-en-qgis.png · guardada True · 900×600 · colores distintos (un píxel de cada 2×2): 30
resultado del técnico: como se esperaba
rc: 0
rc del contenedor de QGIS: 0

### 4 · QGIS con la cuenta de consulta: el mismo proyecto

######## python3 intentar-como-consulta.py
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_consulta
proyecto abierto: True /ej/src/tramos.qgs
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 2 elementos
lo que QGIS ofrece con esta cuenta: Fast Access to Features at ID, Presimplify Geometries, Presimplify Geometries with Validity Check, Transactions, Curved Geometries
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC

5 · falla provocada: mover la línea de RN99990020
    QGIS acepta el cambio en la capa: False · commitChanges: False
     ERROR: layer not editable
6 · falla provocada: borrar RN99990020
    QGIS acepta el cambio en la capa: False · commitChanges: False
     ERROR: layer not editable
después:
  RN99990020 · LineString (-58.4 -34.6, -58.35 -34.62) · alta ana.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
  RN99990030 · LineString (-58.35 -34.62, -58.32 -34.635, -58.3 -34.65) · alta beto.carga · modificación tramos_tecnico 2026-12-09 16:03:30 UTC
resultado de consulta: como se esperaba
rc: 0
rc del contenedor de QGIS: 0

### 5 · la consulta: capa, autor y fecha
Null display is "(sin dato)".
  capa  |   codigo   |  alta_por  |         alta_el         | modificado_por |      modificado_el      |                       geometria                       | prog_origen_km 
--------+------------+------------+-------------------------+----------------+-------------------------+-------------------------------------------------------+----------------
 Tramos | RN99990020 | ana.carga  | 2026-12-09 16:03:24 UTC | tramos_tecnico | 2026-12-09 16:03:30 UTC | LINESTRING(-58.4 -34.6,-58.35 -34.62)                 |          0.000
 Tramos | RN99990030 | beto.carga | 2026-12-09 16:03:24 UTC | tramos_tecnico | 2026-12-09 16:03:30 UTC | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65) |         12.500
(2 rows)

psql:/ej/tests/comprobar.sql:31: NOTICE:  comprobaciones de EJ-N9.4: todas en verde
DO

### 6 · las mismas fallas por SQL, con cada cuenta (sin QGIS de por medio)
--- tramos_app: UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.41 -34.6, -58.35 -34.62)', 4326) WHERE "Codigo" = 'RN99990020'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_app: UPDATE "Tramos" SET "ProgresivaDestinoKm" = 12.5, "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990020'
SQLSTATE: 00000
--- tramos_tecnico: DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990030'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_tecnico: UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990020'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tramos_consulta: UPDATE "Tramos" SET "Codigo" = 'RN99990099' WHERE "Codigo" = 'RN99990030'
ERROR:  permission denied for table Tramos
SQLSTATE: 42501
--- tras la modificación de la aplicación (sin la línea): quién firmó cada tramo
   Codigo   | AutorDelAlta | AutorDeLaModificacion |                       geometria                       
------------+--------------+-----------------------+-------------------------------------------------------
 RN99990020 | ana.carga    | ana.carga             | LINESTRING(-58.4 -34.6,-58.35 -34.62)
 RN99990030 | beto.carga   | tramos_tecnico        | LINESTRING(-58.35 -34.62,-58.32 -34.635,-58.3 -34.65)
(2 rows)


### 7 · el proyecto no guarda credenciales
datasource>
datasource>
datasource>dbname='tramos' host=127.0.0.1 port=5432 key='Id' srid=4326 type=LineString checkPrimaryKeyUnicity='1' table="public"."Tramos" (Geometria)
datasource>
datos de conexión con password= o user=: 0

### 8 · cierre: se para la base y no queda nada
contenedores guias-ej-n9-4 que quedan: 0
["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
rc final: 0
[rc=0]
2026-12-09T13:03:40-03:00
```
