# EJ-N6.6 · PostGIS en un contenedor con volumen nombrado — salida

**Los archivos, como están, corrieron en §8,** con el tramo `RN99990040` y la superficie `Pavimentada`. Las §1 a §7 son de las corridas anteriores, con un tramo de prueba que ya no está en `crear.sql`.

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. La falla provocada: sin volumen nombrado, el tramo no está
4. Lo que sirve a la escritura
5. Salida completa
6. Cómo se reproduce
7. Corridas adicionales: la plantilla del anexo de U-N6.2 y el montaje en `/var/lib/postgresql/data`
8. La corrida con los datos del caso: el tramo `RN99990040` (2026-12-10)

## 1. Qué se corrió

- **Archivos:** `correr.sh` (las órdenes del anfitrión), `paso.sh` (lo que corre dentro de cada contenedor), `crear.sql` y `leer.sql`. Todo en esta carpeta.
- **Imagen:** `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (`RepoDigests` de `docker image inspect` y la línea `Digest:` del `docker run` que la bajó). Creada el 2026-12-07T16:54:38Z. Trae PostgreSQL 18.7 (`PG_VERSION=18.7-1.pgdg13+5`) y PostGIS 3.7.0 (`POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1`).
- **Motor:** Docker Engine 29.10.1 y Docker Compose v5.8.1 (`docker version`, `docker compose version`). Compose no se usa en este ejemplo.
- **Volumen nombrado:** `guias-ej-n6-6`, creado con `docker volume create` y borrado al final con `docker volume rm`.
- **Contenedores:** cuatro, A a D, cada uno con `docker run --rm` (Docker lo borra al terminar), `--network none`, 2 CPU y 4 GB, y esta carpeta montada en `/ej` sólo para lectura. Los cuatro terminaron con salida 0. Duración total: 83 s, con la bajada de la imagen.
- **`--user` no se usó:** la imagen arranca como root y su arranque baja a `postgres` (uid 999) por su cuenta, como muestra la línea «usuario del proceso postgres» de cada paso. Correrla con otro usuario no se probó.
- **Contraseña:** `correr.sh` la genera al azar en cada corrida y `docker run` la toma del entorno con `-e POSTGRES_PASSWORD`, sin valor: no queda en ningún archivo ni en la línea de órdenes.
- **Datos:** un tramo sintético, `RN-0001-A`, asfalto, una línea de dos puntos en EPSG:4326. ILUSTRATIVO: no es una ruta real. La tabla `tramo` es la mínima para el ejemplo, no el esquema del caso (ése lo arma la guía 1, U-N2.2 a U-N2.4).
- **`global.json` y `Directory.Packages.props` de la raíz:** no aplican; el ejemplo no tiene código .NET.
- **Repo:** commit `79d501f`, con esta carpeta sin commitear.

## 2. Resultado, paso por paso

| Etapa | Contenedor | Volumen | Resultado |
| --- | --- | --- | --- |
| 0 | — | — | Docker Engine 29.10.1; Compose v5.8.1 |
| 1 | — | `guias-ej-n6-6` | creado |
| 2 | A | `guias-ej-n6-6` | PGDATA vacía: la imagen crea la base `viales` con PostGIS ya instalado («extension "postgis" already exists, skipping»). Se crea `tramo` y se guarda `RN-0001-A`, 5094 m. rc 0 |
| 3 | — | — | 0 contenedores `guias-ej-n6-6-*` (A ya fue borrado); el volumen sigue en `docker volume ls` |
| 4 | B, nuevo | `guias-ej-n6-6` | «datos previos en PGDATA: sí». Sin contraseña ni nombre de base: no hacen falta, la base ya existe. `RN-0001-A` sigue, igual. rc 0 |
| 5 | C | ninguno nombrado | como A: crea la base y guarda el tramo. rc 0 |
| 6 | D, nuevo | ninguno nombrado | PGDATA vacía otra vez: `ERROR: relation "tramo" does not exist`, rc de psql 3. Ver §3 |
| 7 | — | — | digest, versiones y volumen que declara la imagen: `/var/lib/postgresql` |
| 8 | — | `guias-ej-n6-6` | borrado |

## 3. La falla provocada: sin volumen nombrado, el tramo no está

Las etapas 5 y 6 repiten 2 y 4 sin `-v guias-ej-n6-6:/var/lib/postgresql`. El contenedor C guarda el tramo y termina; el D arranca con la carpeta de datos vacía, la imagen crea una base nueva y la consulta falla:

```text
psql:/ej/leer.sql:6: ERROR:  relation "tramo" does not exist
LINE 3: FROM tramo;
             ^
rc de psql: 3
```

`paso.sh` informa el código de psql y apaga la base; por eso el contenedor D sale con 0. La falla está en la consulta, no en el contenedor.

## 4. Lo que sirve a la escritura

- **Dónde se monta el volumen con PostgreSQL 18:** la imagen declara el volumen en `/var/lib/postgresql` y guarda los datos en `PGDATA=/var/lib/postgresql/18/docker` (etapa 7 y la línea `PGDATA=` de cada paso). Este ejemplo monta en `/var/lib/postgresql`. Montar en `/var/lib/postgresql/data`, como se hacía con versiones anteriores, se probó en el cierre (§7.2): la imagen no arranca.
- **Sin `-v`, los datos no van a la capa escribible del contenedor:** como la imagen declara un volumen, Docker crea uno anónimo para cada contenedor, y `--rm` lo borra con él. Lo medido es que el tramo no pasa de C a D (§3). Qué pasa con ese volumen anónimo cuando se corre sin `--rm` no se midió.
- **La imagen ya trae PostGIS:** en una base nueva, `CREATE EXTENSION IF NOT EXISTS postgis` responde «already exists» (etapas 2 y 5).
- **Recrear no pide la contraseña:** el contenedor B arrancó sin `POSTGRES_PASSWORD` ni `POSTGRES_DB` porque la base ya estaba en el volumen (etapa 4).
- **Etiqueta y digest:** la etiqueta `18-3.7` apuntó, el 2026-12-09, al digest de §1. Sirve de prueba viva para T-N6.3.4.
- **Lo que no muestra:** las órdenes `docker run -d`, `docker exec` y `docker rm -f` que se usan a mano con una base que queda corriendo. Acá cada contenedor hace su parte y termina, y «borrar» es el `--rm`. `docker exec` y `docker rm -f` se corrieron en el cierre (§7.1); `-d` sigue sin verificar.

## 5. Salida completa

La salida de `correr.sh`, sin cortes. Las líneas de la bajada de la imagen salen sólo en la primera corrida de un equipo que no la tiene. El orden entre un `NOTICE` y la línea `CREATE EXTENSION` cambia entre corridas porque salen por canales distintos.

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)
Docker Compose version v5.8.1

### 1 · crear el volumen nombrado
guias-ej-n6-6

### 2 · contenedor A: crea la base en el volumen y guarda un tramo
Unable to find image 'postgis/postgis:18-3.7' locally
18-3.7: Pulling from postgis/postgis
40748add9f4f: Pulling fs layer
d692ebc38f10: Pulling fs layer
1c59edd7eb40: Pulling fs layer
62c9ee98cb38: Pulling fs layer
4e65af9f5276: Pulling fs layer
61061a425fb0: Pulling fs layer
7cb67b3b537a: Pulling fs layer
edf2405c6afe: Pulling fs layer
8e4857f35fce: Pulling fs layer
c1436cf65049: Pulling fs layer
a1361b767ece: Pulling fs layer
84a852dae169: Pulling fs layer
7fe3468bf416: Pulling fs layer
0afa8bd0fe3a: Pulling fs layer
4f4fb700ef54: Pulling fs layer
0f12a37b90bb: Pulling fs layer
4f4fb700ef54: Already exists
40748add9f4f: Already exists
d692ebc38f10: Download complete
1c59edd7eb40: Download complete
7cb67b3b537a: Download complete
4e65af9f5276: Download complete
61061a425fb0: Download complete
8e4857f35fce: Download complete
c1436cf65049: Download complete
7fe3468bf416: Download complete
a1361b767ece: Download complete
84a852dae169: Download complete
0f12a37b90bb: Download complete
0afa8bd0fe3a: Download complete
8e4857f35fce: Pull complete
44136fa355b3: Already exists
62c9ee98cb38: Download complete
c1436cf65049: Pull complete
0f12a37b90bb: Pull complete
040386310a3e: Download complete
a1361b767ece: Pull complete
84a852dae169: Pull complete
7fe3468bf416: Pull complete
0afa8bd0fe3a: Pull complete
edf2405c6afe: Download complete
edf2405c6afe: Pull complete
1c59edd7eb40: Pull complete
61061a425fb0: Pull complete
7cb67b3b537a: Pull complete
62c9ee98cb38: Pull complete
4f4fb700ef54: Pull complete
d692ebc38f10: Pull complete
4e65af9f5276: Pull complete
Digest: sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
Status: Downloaded newer image for postgis/postgis:18-3.7
== paso crear · contenedor b8b74c4ae7b2 · 2026-12-09T03:09:09Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
-- versiones
                                                      version                                                       
--------------------------------------------------------------------------------------------------------------------
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
(1 row)

CREATE EXTENSION
psql:/ej/crear.sql:5: NOTICE:  extension "postgis" already exists, skipping
 postgis 
---------
 3.7.0
(1 row)

-- la tabla y el tramo sintético
CREATE TABLE
INSERT 0 1
 id |  codigo   | superficie |                 geom                  | metros 
----+-----------+------------+---------------------------------------+--------
  1 | RN-0001-A | asfalto    | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso crear (postgres apagado)
rc del contenedor: 0

### 3 · el contenedor A ya no existe; el volumen sí
contenedores guias-ej-n6-6-*: 0
DRIVER    VOLUME NAME
local     guias-ej-n6-6

### 4 · contenedor B, nuevo, con el mismo volumen (sin contraseña ni base: ya existen)
== paso leer · contenedor f9d4d18c26e1 · 2026-12-09T03:09:20Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: sí (PG_VERSION 18)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
 extname | extversion 
---------+------------
 postgis | 3.7.0
(1 row)

 id |  codigo   | superficie |                 geom                  | metros 
----+-----------+------------+---------------------------------------+--------
  1 | RN-0001-A | asfalto    | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso leer (postgres apagado)
rc del contenedor: 0

### 5 · contraste: contenedor C, sin volumen nombrado, guarda el mismo tramo
== paso crear · contenedor 4b2b198f6bbd · 2026-12-09T03:09:24Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
-- versiones
                                                      version                                                       
--------------------------------------------------------------------------------------------------------------------
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
(1 row)

psql:/ej/crear.sql:5: NOTICE:  extension "postgis" already exists, skipping
CREATE EXTENSION
 postgis 
---------
 3.7.0
(1 row)

-- la tabla y el tramo sintético
CREATE TABLE
INSERT 0 1
 id |  codigo   | superficie |                 geom                  | metros 
----+-----------+------------+---------------------------------------+--------
  1 | RN-0001-A | asfalto    | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso crear (postgres apagado)
rc del contenedor: 0

### 6 · contraste: contenedor D, sin volumen nombrado, busca el tramo (falla provocada)
== paso leer · contenedor c2d9edb1075d · 2026-12-09T03:09:49Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
 extname | extversion 
---------+------------
 postgis | 3.7.0
(1 row)

psql:/ej/leer.sql:6: ERROR:  relation "tramo" does not exist
LINE 3: FROM tramo;
             ^
rc de psql: 3
-- últimas líneas del registro de postgres:
2026-12-09 03:09:53.761 UTC [9] LOG:  database system is ready to accept connections
2026-12-09 03:09:54.688 UTC [108] ERROR:  relation "tramo" does not exist at character 113
2026-12-09 03:09:54.688 UTC [108] STATEMENT:  SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
	       round(ST_Length(geom::geography)) AS metros
	FROM tramo;
== fin del paso leer (postgres apagado)
rc del contenedor: 0

### 7 · la imagen usada
RepoDigests: ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
Id: sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
Creada: 2026-12-07T16:54:38.97088657Z
Volúmenes que declara: {"/var/lib/postgresql":{}}
PG_MAJOR=18
PG_VERSION=18.7-1.pgdg13+5
PGDATA=/var/lib/postgresql/18/docker
POSTGIS_MAJOR=3
POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1

### 8 · limpieza: borrar el volumen
guias-ej-n6-6
```

## 6. Cómo se reproduce

Con Docker Engine y acceso a Docker Hub, desde cualquier carpeta:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh
```

El guion crea el volumen `guias-ej-n6-6`, corre los cuatro contenedores y borra el volumen al final. Si se corta antes, el volumen queda: se borra con `docker volume rm guias-ej-n6-6`.

## 7. Corridas adicionales: la plantilla del anexo de U-N6.2 y el montaje en `/var/lib/postgresql/data`

Se corrieron el 2026-12-09 entre las 00:37 y las 00:56 (-03:00), con la misma imagen y el mismo motor de §1. Cada contenedor, con 2 CPU y 4 GB, salvo el del contraste de §7.1 (1 CPU y 1 GB). Los volúmenes, con prefijo `guias-`, se borraron al terminar. No se agregaron archivos a esta carpeta: las órdenes son las que se muestran.

### 7.1 La plantilla del anexo: `--env-file .env` y `-p 127.0.0.1:5432:5432`

El `.env` es la copia de `.env.example` de EJ-N6.3 (`POSTGRES_USER=viales`, `POSTGRES_DB=viales`) con una clave generada al azar para la corrida; la clave no aparece en ninguna salida. Diferencias con la plantilla, y por qué:
- **Sin `-d`:** el contenedor corre en primer plano, con `--rm`, `--cpus` y `--memory` sumados; con `-d`, la orden termina enseguida y el contenedor queda corriendo. Las demás opciones son las de la plantilla.
- **Nombres con prefijo:** `guias-viales-base` y `guias-viales-datos`, en vez de `viales-base` y `viales-datos`.
- **El cliente:** se conectó desde dentro del contenedor (`docker exec`) por su dirección de red, no por el socket local: así entra por la regla `host all all all scram-sha-256` y pide la clave. Desde el anfitrión se comprobó que el puerto publicado abre (`/dev/tcp/127.0.0.1/5432`); un `psql` del anfitrión por ese puerto no se corrió.

Resultado: la base arranca con la clave del `.env`, publica 5432 sólo en `127.0.0.1`, acepta la clave del `.env` y rechaza otra; `docker rm -f` borra el contenedor (que sale con 137) y el volumen queda.

La base:

```text
$ docker volume create guias-viales-datos
guias-viales-datos
[rc=0]
$ docker run --name guias-viales-base -p 127.0.0.1:5432:5432 --env-file .env -v guias-viales-datos:/var/lib/postgresql postgis/postgis:18-3.7   # sin -d: corre en primer plano
The files belonging to this database system will be owned by user "postgres".
This user must also own the server process.

The database cluster will be initialized with locale "en_US.utf8".
The default database encoding has accordingly been set to "UTF8".
The default text search configuration will be set to "english".

Data page checksums are enabled.

fixing permissions on existing directory /var/lib/postgresql/18/docker ... ok
creating subdirectories ... ok
selecting dynamic shared memory implementation ... posix
selecting default "max_connections" ... 100
selecting default "shared_buffers" ... 128MB
selecting default time zone ... Etc/UTC
creating configuration files ... ok
running bootstrap script ... ok
performing post-bootstrap initialization ... ok
syncing data to disk ... ok


Success. You can now start the database server using:

    pg_ctl -D /var/lib/postgresql/18/docker -l logfile start

initdb: warning: enabling "trust" authentication for local connections
initdb: hint: You can change this by editing pg_hba.conf or using the option -A, or --auth-local and --auth-host, the next time you run initdb.
waiting for server to start....2026-12-09 03:38:31.572 UTC [54] LOG:  starting PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
2026-12-09 03:38:31.573 UTC [54] LOG:  listening on Unix socket "/var/run/postgresql/.s.PGSQL.5432"
2026-12-09 03:38:31.578 UTC [60] LOG:  database system was shut down at 2026-12-09 03:38:30 UTC
2026-12-09 03:38:31.580 UTC [54] LOG:  database system is ready to accept connections
 done
server started
CREATE DATABASE


/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
CREATE DATABASE
Loading PostGIS extensions into template_postgis
CREATE EXTENSION
CREATE EXTENSION
You are now connected to database "template_postgis" as user "viales".
DO
Loading PostGIS extensions into viales
CREATE EXTENSION
CREATE EXTENSION
You are now connected to database "viales" as user "viales".
DO

waiting for server to shut down...2026-12-09 03:38:33.234 UTC [54] LOG:  received fast shutdown request
.2026-12-09 03:38:33.235 UTC [54] LOG:  aborting any active transactions
2026-12-09 03:38:33.237 UTC [54] LOG:  background worker "logical replication launcher" (PID 63) exited with exit code 1
2026-12-09 03:38:33.242 UTC [58] LOG:  shutting down
2026-12-09 03:38:33.243 UTC [58] LOG:  checkpoint starting: shutdown immediate
.2026-12-09 03:38:34.705 UTC [58] LOG:  checkpoint complete: wrote 3958 buffers (24.2%), wrote 3 SLRU buffers; 0 WAL file(s) added, 0 removed, 2 recycled; write=1.239 s, sync=0.220 s, total=1.463 s; sync files=635, longest=0.154 s, average=0.001 s; distance=28353 kB, estimate=28353 kB; lsn=0/3324310, redo lsn=0/3324310
2026-12-09 03:38:34.722 UTC [54] LOG:  database system is shut down
 done
server stopped

PostgreSQL init process complete; ready for start up.

2026-12-09 03:38:34.758 UTC [1] LOG:  starting PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
2026-12-09 03:38:34.758 UTC [1] LOG:  listening on IPv4 address "0.0.0.0", port 5432
2026-12-09 03:38:34.758 UTC [1] LOG:  listening on IPv6 address "::", port 5432
2026-12-09 03:38:34.760 UTC [1] LOG:  listening on Unix socket "/var/run/postgresql/.s.PGSQL.5432"
2026-12-09 03:38:34.768 UTC [84] LOG:  database system was shut down at 2026-12-09 03:38:34 UTC
2026-12-09 03:38:34.771 UTC [1] LOG:  database system is ready to accept connections
2026-12-09 03:43:34.864 UTC [82] LOG:  checkpoint starting: time
2026-12-09 03:44:11.313 UTC [82] LOG:  checkpoint complete: wrote 363 buffers (2.2%), wrote 3 SLRU buffers; 0 WAL file(s) added, 0 removed, 1 recycled; write=36.340 s, sync=0.013 s, total=36.449 s; sync files=57, longest=0.009 s, average=0.001 s; distance=16720 kB, estimate=16720 kB; lsn=0/4378600, redo lsn=0/4378570
2026-12-09 03:48:56.435 UTC [136] FATAL:  role "root" does not exist
2026-12-09 03:48:56.673 UTC [153] FATAL:  password authentication failed for user "viales"
2026-12-09 03:48:56.673 UTC [153] DETAIL:  Connection matched file "/var/lib/postgresql/18/docker/pg_hba.conf" line 128: "host all all all scram-sha-256"
[rc=137]
```

Lo que se corrió contra ella, desde otra terminal, mientras corría, y la limpieza:

```text
### H2-3 · la base corre con la clave del .env y publica 5432 sólo en 127.0.0.1
$ docker port guias-viales-base
5432/tcp -> 127.0.0.1:5432
[rc=0]
$ bash -c "</dev/tcp/127.0.0.1/5432"   # desde el anfitrión: ¿abre el puerto publicado?
[rc=0]
$ docker exec guias-viales-base pg_isready -h 127.0.0.1 -p 5432
127.0.0.1:5432 - accepting connections
[rc=0]
$ docker exec guias-viales-base bash -c 'PGPASSWORD=$POSTGRES_PASSWORD psql -h $(hostname -i) -U $POSTGRES_USER -d $POSTGRES_DB -c "SELECT current_user, current_database(), postgis_lib_version() AS postgis;"'   # por la red, con la clave del .env
 current_user | current_database | postgis 
--------------+------------------+---------
 viales       | viales           | 3.7.0
(1 row)

[rc=0]
$ docker exec guias-viales-base bash -c 'PGPASSWORD=otra-clave psql -h $(hostname -i) -U $POSTGRES_USER -d $POSTGRES_DB -c "SELECT 1;"'   # por la red, con otra clave
psql: error: connection to server at "172.17.0.20", port 5432 failed: FATAL:  password authentication failed for user "viales"
[rc=2]

### H2-4 · borrar el contenedor; el volumen queda
$ docker rm -f guias-viales-base
guias-viales-base
[rc=0]
contenedores guias-viales-base: 0
$ docker volume ls --filter name=guias-viales-datos
DRIVER    VOLUME NAME
local     guias-viales-datos
[rc=0]
$ docker volume rm guias-viales-datos
guias-viales-datos
```

Contraste: `-e POSTGRES_PASSWORD` sin la variable en la terminal (`env -u POSTGRES_PASSWORD`, y el contenedor con `--network none -e POSTGRES_PASSWORD postgis/postgis:18-3.7`). La imagen no arranca:

```text
Error: Database is uninitialized and superuser password is not specified.
       You must specify POSTGRES_PASSWORD to a non-empty value for the
       superuser. For example, "-e POSTGRES_PASSWORD=password" on "docker run".

       You may also use "POSTGRES_HOST_AUTH_METHOD=trust" to allow all
       connections without a password. This is *not* recommended.

       See PostgreSQL documentation about "trust":
       https://www.postgresql.org/docs/current/auth-trust.html
[rc=1]
```

### 7.2 El volumen montado en `/var/lib/postgresql/data` con la 18

Resultado: la imagen no arranca. Su arranque encuentra un montaje en `/var/lib/postgresql/data`, aunque esté vacío, y sale con 1; el mensaje completo es el de la corrida G. En E y F, `paso.sh` lo muestra desde adentro: `psql` no encuentra el servidor (rc 2) y el registro termina con ese mensaje (`paso.sh` muestra sus 5 últimas líneas). Ninguna base se creó, así que F no tiene nada que leer.

Contenedores E y F con `paso.sh`, como A y B pero con `-v guias-ej-n6-6-data:/var/lib/postgresql/data`. Se omitió la sección que mostraba la ruta del volumen en el anfitrión:

```text
### H3-1 · crear el volumen nombrado
guias-ej-n6-6-data

### H3-2 · contenedor E: el volumen montado en /var/lib/postgresql/data (la carpeta de la 17 y anteriores)
== paso crear · contenedor 2831f79d2fd7 · 2026-12-09T03:51:17Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - no response
stat: cannot statx '/proc/9': No such file or directory
usuario del proceso postgres: 
psql: error: connection to server on socket "/var/run/postgresql/.s.PGSQL.5432" failed: No such file or directory
	Is the server running locally and accepting connections on that socket?
rc de psql: 2
-- últimas líneas del registro de postgres:
       subdirectory, allowing usage of "pg_upgrade --link" without mount point
       boundary issues.

       See https://github.com/docker-library/postgres/issues/37 for a (long)
       discussion around this process, and suggestions for how to do so.
/ej/paso.sh: line 31: kill: (9) - No such process
== fin del paso crear (postgres apagado)
rc del contenedor: 0

### H3-3 · contenedor F, nuevo, con el mismo volumen en /var/lib/postgresql/data
== paso leer · contenedor 9154fb208d7d · 2026-12-09T03:53:54Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - no response
stat: cannot statx '/proc/9': No such file or directory
usuario del proceso postgres: 
psql: error: connection to server on socket "/var/run/postgresql/.s.PGSQL.5432" failed: No such file or directory
	Is the server running locally and accepting connections on that socket?
rc de psql: 2
-- últimas líneas del registro de postgres:
       subdirectory, allowing usage of "pg_upgrade --link" without mount point
       boundary issues.

       See https://github.com/docker-library/postgres/issues/37 for a (long)
       discussion around this process, and suggestions for how to do so.
/ej/paso.sh: line 31: kill: (9) - No such process
== fin del paso leer (postgres apagado)
rc del contenedor: 0

### H3-5 · limpieza
guias-ej-n6-6-data
```

Contenedor G: el arranque de la imagen, sin `paso.sh`:

```text
$ docker volume create guias-ej-n6-6-data
guias-ej-n6-6-data
$ docker run --rm --network none -v guias-ej-n6-6-data:/var/lib/postgresql/data -e POSTGRES_PASSWORD -e POSTGRES_DB=viales postgis/postgis:18-3.7
Error: in 18+, these Docker images are configured to store database data in a
       format which is compatible with "pg_ctlcluster" (specifically, using
       major-version-specific directory names).  This better reflects how
       PostgreSQL itself works, and how upgrades are to be performed.

       See also https://github.com/docker-library/postgres/pull/1259

       Counter to that, there appears to be PostgreSQL data in:
         /var/lib/postgresql/data (unused mount/volume)

       This is usually the result of upgrading the Docker image without
       upgrading the underlying database using "pg_upgrade" (which requires both
       versions).

       The suggested container configuration for 18+ is to place a single mount
       at /var/lib/postgresql which will then place PostgreSQL data in a
       subdirectory, allowing usage of "pg_upgrade --link" without mount point
       boundary issues.

       See https://github.com/docker-library/postgres/issues/37 for a (long)
       discussion around this process, and suggestions for how to do so.
[rc=1]
$ docker volume rm guias-ej-n6-6-data
guias-ej-n6-6-data
```

## 8. La corrida con los datos del caso: el tramo `RN99990040` (2026-12-10)

**Qué cambió.** `crear.sql` guarda ahora el tramo con el código y la superficie del caso, `RN99990040` y `Pavimentada`, en lugar del tramo de prueba de §1. La línea y la tabla son las mismas. `paso.sh` espera hasta 10 minutos a que la base acepte conexiones, en lugar de 90 segundos.

**Por qué el cambio de `paso.sh`.** Un primer intento, el mismo día y con el equipo muy cargado, no llegó: en el contenedor A, `pg_isready` dio «no response» a los 90 segundos, mientras la imagen todavía apagaba el servidor de la primera inicialización, y psql salió con 2; en el contenedor D, la inicialización seguía en «syncing data to disk» a los 15 minutos, y se lo paró. El contenido de la base no tuvo que ver: lo que tardó fue escribir en el disco. Con la espera más larga, la corrida de abajo salió entera.

**Imagen, motor y contenedores:** los de §1 (la misma imagen, por su digest), cuatro contenedores con `docker run --rm`, `--network none`, 2 CPU y 4 GB. Los cuatro terminaron con salida 0, y el guion también. Duración: unos 7 minutos, con el equipo cargado.

| Etapa | Contenedor | Resultado |
| --- | --- | --- |
| 2 | A | crea la base y guarda `RN99990040`, `Pavimentada`, 5094 m. rc de psql 0 |
| 4 | B, nuevo, con el mismo volumen | «datos previos en PGDATA: sí»; el tramo sigue, igual. rc de psql 0 |
| 5 | C, sin volumen nombrado | como A. rc de psql 0 |
| 6 | D, nuevo, sin volumen nombrado | `ERROR: relation "tramo" does not exist`, rc de psql 3: la falla provocada de §3, igual |
| 8 | — | el volumen `guias-ej-n6-6`, borrado |

**La salida completa,** por la salida estándar:

```text
### 0 · el motor
Docker Engine 29.10.1 (cliente 29.10.1)
Docker Compose version v5.8.1

### 1 · crear el volumen nombrado
guias-ej-n6-6

### 2 · contenedor A: crea la base en el volumen y guarda un tramo
== paso crear · contenedor faaab380fdac · 2026-12-10T09:22:10Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
-- versiones
                                                      version                                                       
--------------------------------------------------------------------------------------------------------------------
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
(1 row)

CREATE EXTENSION
 postgis 
---------
 3.7.0
(1 row)

-- la tabla y el tramo sintético
CREATE TABLE
INSERT 0 1
 id |   codigo   | superficie  |                 geom                  | metros 
----+------------+-------------+---------------------------------------+--------
  1 | RN99990040 | Pavimentada | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso crear (postgres apagado)
rc del contenedor: 0

### 3 · el contenedor A ya no existe; el volumen sí
contenedores guias-ej-n6-6-*: 0
DRIVER    VOLUME NAME
local     guias-ej-n6-6

### 4 · contenedor B, nuevo, con el mismo volumen (sin contraseña ni base: ya existen)
== paso leer · contenedor 0abc6572dde9 · 2026-12-10T09:24:25Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: sí (PG_VERSION 18)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
 extname | extversion 
---------+------------
 postgis | 3.7.0
(1 row)

 id |   codigo   | superficie  |                 geom                  | metros 
----+------------+-------------+---------------------------------------+--------
  1 | RN99990040 | Pavimentada | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso leer (postgres apagado)
rc del contenedor: 0

### 5 · contraste: contenedor C, sin volumen nombrado, guarda el mismo tramo
== paso crear · contenedor 4931a3922583 · 2026-12-10T09:25:56Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
-- versiones
                                                      version                                                       
--------------------------------------------------------------------------------------------------------------------
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
(1 row)

CREATE EXTENSION
 postgis 
---------
 3.7.0
(1 row)

-- la tabla y el tramo sintético
CREATE TABLE
INSERT 0 1
 id |   codigo   | superficie  |                 geom                  | metros 
----+------------+-------------+---------------------------------------+--------
  1 | RN99990040 | Pavimentada | LINESTRING(-58.4 -34.6,-58.35 -34.62) |   5094
(1 row)

rc de psql: 0
== fin del paso crear (postgres apagado)
rc del contenedor: 0

### 6 · contraste: contenedor D, sin volumen nombrado, busca el tramo (falla provocada)
== paso leer · contenedor 36969f161065 · 2026-12-10T09:27:46Z
PGDATA=/var/lib/postgresql/18/docker
datos previos en PGDATA: no (carpeta vacía: la imagen va a crear la base)
127.0.0.1:5432 - accepting connections
usuario del proceso postgres: postgres (uid 999)
 extname | extversion 
---------+------------
 postgis | 3.7.0
(1 row)

rc de psql: 3
-- últimas líneas del registro de postgres:
2026-12-10 09:28:31.766 UTC [9] LOG:  database system is ready to accept connections
2026-12-10 09:28:32.415 UTC [187] ERROR:  relation "tramo" does not exist at character 113
2026-12-10 09:28:32.415 UTC [187] STATEMENT:  SELECT id, codigo, superficie, ST_AsText(geom) AS geom,
	       round(ST_Length(geom::geography)) AS metros
	FROM tramo;
== fin del paso leer (postgres apagado)
rc del contenedor: 0

### 7 · la imagen usada
RepoDigests: ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
Id: sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
Creada: 2026-12-07T16:54:38.97088657Z
Volúmenes que declara: {"/var/lib/postgresql":{}}
PG_MAJOR=18
PG_VERSION=18.7-1.pgdg13+5
PGDATA=/var/lib/postgresql/18/docker
POSTGIS_MAJOR=3
POSTGIS_VERSION=3.7.0+dfsg-2.pgdg13+1

### 8 · limpieza: borrar el volumen
guias-ej-n6-6
```

**Lo que salió por la salida de errores** (psql escribe ahí sus avisos y sus errores; van aparte porque se capturaron en otro archivo, y su lugar en la secuencia es el de las etapas 2, 5 y 6):

```text
psql:/ej/crear.sql:5: NOTICE:  extension "postgis" already exists, skipping
psql:/ej/crear.sql:5: NOTICE:  extension "postgis" already exists, skipping
psql:/ej/leer.sql:6: ERROR:  relation "tramo" does not exist
LINE 3: FROM tramo;
             ^
```
