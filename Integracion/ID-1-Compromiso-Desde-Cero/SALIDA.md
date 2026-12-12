# EJ-N6.11 · ID-1, primera parte: la base, la API y el panel con Compose — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. La falla provocada: la API sin esperar a la base
4. Lo que sirve a la escritura
5. Salida completa
6. Cómo se reproduce
7. Corrida adicional: apagar, encender y actualizar, como en la guía de instalación

## 1. Qué se corrió

- **Fecha:** 2026-12-09. Tres corridas completas del mismo guion, una cuarta sólo del paso 3 una quinta sólo del arranque (`up --wait` y el registro de la API, tres veces) y una sexta con lo que la guía de instalación manda para apagar, encender y actualizar (§7). La §5 muestra la tercera (con los archivos tal como quedaron) y el paso 3 de la segunda y de la cuarta. Entre la segunda y la tercera sólo cambió la espera de la API en `pruebas/probar.sh` (ver §4).
- **Motor:** Docker Engine 29.10.1 y Docker Compose v5.8.1 (`docker version`, `docker compose version`).
- **Imágenes:**
  - `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`, creada el 2026-12-07; PostgreSQL 18.7 y PostGIS 3.7.0. Es la misma que midió EJ-N6.6: la etiqueta no cambió de contenido entre las dos corridas.
  - `tramos-api:0.1.0` y `tramos-panel:0.1.0`, construidas por `docker compose build` con los Dockerfile de EJ-N6.10: `mcr.microsoft.com/dotnet/sdk:10.0.403` para compilar y `mcr.microsoft.com/dotnet/aspnet:10.0.14` (digest `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c`) para correr. Dentro de la imagen de la API, `Microsoft.AspNetCore.App` y `Microsoft.NETCore.App` 10.0.14.
- **Esquema:** `db/esquema.sql`, generado con `db/generar-esquema.sh` en el contenedor del SDK 10.0.403 y `dotnet-ef` 10.0.12. Se generó dos veces, la segunda con la orden del README desde el repositorio: el archivo salió igual (`diff` sin diferencias), 119 líneas.
- **Archivo de variables:** una copia de `.env.example` fuera del repositorio, con tres claves generadas al azar para la corrida (no aparecen en ninguna salida) y `API_PUERTO=18180`, `PANEL_PUERTO=18181`. Por eso las pruebas usan esos puertos.
- **Órdenes:** se escriben como las correría el lector, desde la carpeta de ID-1, con el archivo de variables en `../../../viales.env`.
- **Datos:** zonas, rutas y tramos ILUSTRATIVOS (README, «Datos»).

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `config --quiet` con la plantilla sin completar, y con las claves | Sin claves, Compose se detiene y nombra las cuatro variables que faltan (rc 1). Con las claves, rc 0: tres servicios (`db`, `api`, `panel`) y un volumen (`datos`) |
| 2 | `build` | Las dos imágenes, 352 MB la de la API y 342 MB la del panel |
| 3 | falla provocada, con `pruebas/sin-espera.yaml` | La API arranca medio segundo después de la base y responde 500 hasta que la base acepta conexiones por TCP. Ver §3 |
| 4 | `up -d --wait` con `compose.yaml` tal cual | rc 0 en 18 s. La API arranca después de que la base queda `healthy`. La base nace con 10_postgis.sh de la imagen, las dos cuentas, el esquema como `tramos_duenio`, los dos permisos y las zonas y rutas (`INSERT 0 2`, `INSERT 0 3`). Historial: `Inicial` y `Bacheos`. En el registro de la API, una línea con «Exception» en la tercera corrida (§4) |
| 5 | `pruebas/probar.sh` | `/capas` 200; la ruta `RN9999` vacía; el alta de `RN99990040` 201; la ruta `RN9999` lo trae; `RN9998` vacía; el panel 200 (`<title>Home</title>`). La cuenta de la API no puede borrar: `permission denied for table Tramos` |
| 5b | licencias dentro de las imágenes | Para `THIRD-PARTY-NOTICES.md` |
| 6 | EJ-N6.12 | En `Ejemplos/Complementos/Entorno/EJ-N6.12/SALIDA.md` |
| 7 | las imágenes usadas | Ids y digest en §5 |
| 8 | `down -v` | Sin contenedores ni volúmenes `guias-id1*` |

## 3. La falla provocada: la API sin esperar a la base

`pruebas/sin-espera.yaml` cambia una sola cosa: la API depende de la base con `condition: service_started`, que es lo que hace `depends_on` sin condición. Compose arranca la API apenas el contenedor de la base está corriendo, mientras la imagen todavía crea la base.

Cuarta corrida, primera vuelta (horas en UTC en el registro de la base):

| Momento | Qué pasa |
| --- | --- |
| 13:39:38,33 | arranca el contenedor de la base |
| 13:39:38,87 | arranca la API, 0,5 s después |
| 13:39:42 | primera respuesta de la API: `HTTP 500` |
| 13:39:43,43 | el servidor temporal de la inicialización ya acepta conexiones, pero sólo por el socket (`listening on Unix socket`) |
| 13:39:43,65 a 13:39:44,86 | corren 10_postgis.sh, 20-cuentas.sh, 30-esquema.sh y 50-datos.sql |
| 13:39:46,40 | `PostgreSQL init process complete; ready for start up.` |
| 13:39:46,88 | el servidor definitivo escucha en el puerto 5432 (`listening on IPv4 address "0.0.0.0", port 5432`) |
| 13:39:47 | primera respuesta `HTTP 200` |

El registro de la API (segunda corrida) dice por qué falla: `Npgsql.NpgsqlException: Failed to connect to …:5432` y `SocketException (111): Connection refused`. En la segunda corrida la API respondió 500 durante 14 s; en la cuarta, 5 s y 3 s en las dos vueltas.

Con `compose.yaml` tal cual (paso 4), Compose muestra `db-1 Waiting` y `db-1 Healthy` antes de `api-1 Starting`, y la API arranca después del último chequeo fallido de la base.

**En la tercera corrida, el paso 3 no llegó a 200:** la API respondió 500 durante los dos minutos del bucle, y el chequeo de la base daba `no response` cada 10 s. El registro de la base no se guardó en esa corrida, así que la causa no se midió. Los contenedores tardaron un minuto en arrancar, con el equipo muy cargado. La cuarta corrida repitió el paso dos veces, con el registro, y las dos se comportaron como la segunda.

## 4. Lo que sirve a la escritura

- **«Lista» no es «corriendo»:** el chequeo usa `pg_isready -h 127.0.0.1`. Por TCP sólo contesta el servidor definitivo, porque el temporal de la inicialización escucha sólo por el socket (§3). Lo que pasaría con `pg_isready` sin `-h`, por el socket, no se probó.
- **`up --wait` no espera a que la API atienda:** espera a que la base esté sana y a que la API y el panel corran, porque no tienen healthcheck (Compose igual imprime `Healthy` para los dos). En la segunda corrida, un `curl` hecho apenas terminó `up --wait` falló con `curl: (56) Recv failure: Conexión reinicializada por la máquina remota` y `HTTP 000` (salida de la segunda corrida de EJ-N6.12, paso 4; el equipo tiene curl en castellano). Por eso `probar.sh` y `restaurar.sh` esperan a que `/capas` conteste; en la tercera corrida contestó al primer intento.
- **El registro de la API al arrancar:** en la segunda corrida, ninguna línea con «Exception» después de `up --wait`; en la tercera, una, y ese registro no se guardó: qué decía queda SIN VERIFICAR. Una quinta corrida repitió `up --wait` tres veces y guardó el registro: las tres veces, sólo las cuatro líneas de arranque de `Microsoft.Hosting.Lifetime` (`Now listening on: http://[::]:8080`, `Application started`, `Hosting environment: Production`, `Content root path: /app`), ninguna excepción, y `/capas` contestó al primer intento.
- **Los guiones de inicio se montan de a uno:** la imagen ya trae `10_postgis.sh` en `/docker-entrypoint-initdb.d/`, y el registro muestra que corre primero. Los `.sh` sin permiso de ejecución la imagen los carga con `sourcing`; el `.sql`, con `running`.
- **La marca BOM:** `dotnet ef` escribe `esquema.sql` con la marca BOM de UTF-8 al principio (`ef bb bf`). psql la aceptó: en la primera corrida, el archivo directo a psql dio `CREATE TABLE`, y desde la segunda el servicio lo aplica tal cual.
- **El volumen** va en `/var/lib/postgresql`, como en EJ-N6.6, y se llama `guias-id1_datos`: el nombre del proyecto (`name: guias-id1`) más el del volumen.
- **La base no se publica:** sólo la API y el panel tienen `ports`, y en `127.0.0.1`. La API llega a la base por el nombre del servicio, `db`.
- **Lo que no muestra:** la «otra computadora» (mismo equipo donde se construyeron las imágenes); la identidad; el panel leyendo de la API.

## 5. Salida completa

```text
### 0. el motor · 10:32:20
$ docker version --format ...
Docker Engine 29.10.1 (cliente 29.10.1)
$ docker compose version
Docker Compose version v5.8.1

### 1. la plantilla: con las claves vacías Compose se detiene · 10:32:21
$ cp .env.example ../../../viales.env   # sin completar las claves
$ docker compose --env-file ../../../viales.env config --quiet
error while interpolating services.api.environment.ConnectionStrings__Tramos: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.POSTGRES_PASSWORD: required variable POSTGRES_PASSWORD is missing a value: falta POSTGRES_PASSWORD en el archivo de variables
error while interpolating services.db.environment.TRAMOS_APP_CLAVE: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.TRAMOS_DUENIO_CLAVE: required variable TRAMOS_DUENIO_CLAVE is missing a value: falta TRAMOS_DUENIO_CLAVE en el archivo de variables
[rc=1]
$ docker compose --env-file ../../../viales.env config --quiet   # con las claves completas
[rc=0]
$ docker compose --env-file ../../../viales.env config --services
db
api
panel
$ docker compose --env-file ../../../viales.env config --volumes
datos
### 2. las imágenes de la API y del panel (EJ-N6.10) · 10:32:21
$ docker compose --env-file ../../../viales.env build
[rc=0]
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 
$ docker image ls tramos-*
tramos-panel:0.1.0  2b302ae3af68  342MB
tramos-api:0.1.0  c0eaff4b154a  352MB
```

**Paso 3, la falla provocada (segunda corrida, con los mismos `compose.yaml`, `db/` y `pruebas/sin-espera.yaml`):**

```text
### 3. falla provocada (T-N6.5.2): la API espera sólo a que la base esté corriendo · 10:24:30
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml up -d
 Volume guias-id1_datos Creating 
 Network guias-id1_default Creating 
 Volume guias-id1_datos Created 
 Network guias-id1_default Created 
 Container guias-id1-panel-1 Creating 
 Container guias-id1-db-1 Creating 
 Container guias-id1-panel-1 Created 
 Container guias-id1-db-1 Created 
 Container guias-id1-api-1 Creating 
 Container guias-id1-api-1 Created 
 Container guias-id1-panel-1 Starting 
 Container guias-id1-db-1 Starting 
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-api-1 Starting 
 Container guias-id1-api-1 Started 
[rc=0]
$ curl ... /api/tramos?ruta=RN9999   (cada medio segundo, hasta el primer 200; muestra cada cambio de código)
t=2.2s (10:24:50.604)  HTTP 500  {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-5751efc9fff20
t=16.6s (10:25:05.009)  HTTP 200  []
$ docker inspect ... (cuándo arrancó cada uno y cuándo la base quedó sana)
db  StartedAt: 2026-12-09T13:24:45.164037655Z
api StartedAt: 2026-12-09T13:24:45.720118837Z
2026-12-09 10:25:00.199022064 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:25:01.265953214 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:25:02.317517991 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:25:03.381276852 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:25:04.451393621 -0300 -03 rc=0 127.0.0.1:5432 - accepting connections
$ docker compose --env-file ../../../viales.env logs api | grep -m3 -E 'Exception|refused|starting up'
api-1  |       System.InvalidOperationException: An exception has been raised that is likely due to a transient failure.
api-1  |        ---> Npgsql.NpgsqlException (0x80004005): Failed to connect to 192.168.32.3:5432
api-1  |        ---> System.Net.Sockets.SocketException (111): Connection refused
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml down -v
 Container guias-id1-panel-1 Stopping 
 Container guias-id1-api-1 Stopping 
 Container guias-id1-api-1 Stopped 
 Container guias-id1-api-1 Removing 
 Container guias-id1-panel-1 Stopped 
 Container guias-id1-panel-1 Removing 
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Stopping 
 Container guias-id1-db-1 Stopped 
 Container guias-id1-db-1 Removing 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removing 
 Network guias-id1_default Removing 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
[rc=0]
```

**Paso 3, repetido con el registro de la base (cuarta corrida, primera vuelta):**

```text
### vuelta 1 · 10:39:12.070 · carga 17.18 20.59 19.90
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-api-1 Started 
[rc=0] 10:39:40.619
t=1.8s (10:39:42.446)  HTTP 500  {"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1"
t=6.8s (10:39:47.424)  HTTP 200  []
db  StartedAt: 2026-12-09T13:39:38.327799158Z restarts=0 status=running
api StartedAt: 2026-12-09T13:39:38.868290622Z
-- registro de db (sin las líneas de datos):
2026-12-09T13:39:43.416861841Z waiting for server to start....2026-12-09 13:39:43.416 UTC [77] LOG:  starting PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
2026-12-09T13:39:43.417878255Z 2026-12-09 13:39:43.417 UTC [77] LOG:  listening on Unix socket "/var/run/postgresql/.s.PGSQL.5432"
2026-12-09T13:39:43.422199006Z 2026-12-09 13:39:43.422 UTC [83] LOG:  database system was shut down at 2026-12-09 13:39:39 UTC
2026-12-09T13:39:43.429665010Z 2026-12-09 13:39:43.429 UTC [77] LOG:  database system is ready to accept connections
2026-12-09T13:39:43.651966381Z /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
2026-12-09T13:39:44.784019825Z /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
2026-12-09T13:39:44.814036420Z /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
2026-12-09T13:39:44.856657188Z /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
2026-12-09T13:39:44.891256976Z waiting for server to shut down...2026-12-09 13:39:44.891 UTC [77] LOG:  received fast shutdown request
2026-12-09T13:39:44.895266192Z 2026-12-09 13:39:44.895 UTC [77] LOG:  background worker "logical replication launcher" (PID 86) exited with exit code 1
2026-12-09T13:39:44.895501399Z 2026-12-09 13:39:44.895 UTC [81] LOG:  shutting down
2026-12-09T13:39:44.896373534Z 2026-12-09 13:39:44.896 UTC [81] LOG:  checkpoint starting: shutdown immediate
2026-12-09T13:39:46.338804616Z 2026-12-09 13:39:46.338 UTC [77] LOG:  database system is shut down
2026-12-09T13:39:46.395124806Z PostgreSQL init process complete; ready for start up.
2026-12-09T13:39:46.883759037Z 2026-12-09 13:39:46.883 UTC [1] LOG:  starting PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5) on x86_64-pc-linux-gnu, compiled by gcc (Debian 14.2.0-19) 14.2.0, 64-bit
2026-12-09T13:39:46.883963220Z 2026-12-09 13:39:46.883 UTC [1] LOG:  listening on IPv4 address "0.0.0.0", port 5432
2026-12-09T13:39:46.883973840Z 2026-12-09 13:39:46.883 UTC [1] LOG:  listening on IPv6 address "::", port 5432
2026-12-09T13:39:46.888338149Z 2026-12-09 13:39:46.888 UTC [1] LOG:  listening on Unix socket "/var/run/postgresql/.s.PGSQL.5432"
2026-12-09T13:39:46.892056405Z 2026-12-09 13:39:46.891 UTC [131] LOG:  database system was shut down at 2026-12-09 13:39:46 UTC
2026-12-09T13:39:46.895756407Z 2026-12-09 13:39:46.895 UTC [1] LOG:  database system is ready to accept connections
[down rc=0]
```

**Pasos 4 a 8 (tercera corrida):**

```text
### 4. el sistema desde cero, con el compose.yaml tal cual · 10:36:39
$ docker compose --env-file ../../../viales.env up -d --wait
 Network guias-id1_default Creating 
 Volume guias-id1_datos Creating 
 Volume guias-id1_datos Created 
 Network guias-id1_default Created 
 Container guias-id1-panel-1 Creating 
 Container guias-id1-db-1 Creating 
 Container guias-id1-panel-1 Created 
 Container guias-id1-db-1 Created 
 Container guias-id1-api-1 Creating 
 Container guias-id1-api-1 Created 
 Container guias-id1-panel-1 Starting 
 Container guias-id1-db-1 Starting 
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Starting 
 Container guias-id1-api-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-api-1 Waiting 
 Container guias-id1-panel-1 Waiting 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-db-1 Healthy 
[rc=0] (18 s)
$ docker compose --env-file ../../../viales.env ps
SERVICE   IMAGE                    STATUS                   PORTS
api       tramos-api:0.1.0         Up Less than a second    127.0.0.1:18180->8080/tcp
db        postgis/postgis:18-3.7   Up 8 seconds (healthy)   5432/tcp
panel     tramos-panel:0.1.0       Up 8 seconds             127.0.0.1:18181->8080/tcp
db  StartedAt: 2026-12-09T13:36:49.639117714Z
2026-12-09 10:36:52.911307728 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:36:53.96420722 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:36:55.060519458 -0300 -03 rc=2 127.0.0.1:5432 - no response
2026-12-09 10:36:56.121093697 -0300 -03 rc=2 127.0.0.1:5432 - no response
api StartedAt: 2026-12-09T13:36:57.311113994Z
$ docker compose --env-file ../../../viales.env logs db | grep -E 'initdb.d|ready to accept|CREATE ROLE|ALTER DATABASE|GRANT|INSERT'
2026-12-09 13:36:52.616 UTC [65] LOG:  database system is ready to accept connections
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
CREATE ROLE
CREATE ROLE
ALTER DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
INSERT 0 2
INSERT 0 3
2026-12-09 13:36:56.306 UTC [1] LOG:  database system is ready to accept connections
$ docker volume ls --filter name=guias-id1
guias-id1_datos
$ docker compose --env-file ../../../viales.env exec db psql -U postgres -d tramos -c '\dt' -c '\du tramos_*'
                      List of tables
  Schema  |         Name          | Type  |     Owner     
----------+-----------------------+-------+---------------
 public   | Bacheos               | table | tramos_duenio
 public   | Rutas                 | table | tramos_duenio
 public   | Tramos                | table | tramos_duenio
 public   | Zonas                 | table | tramos_duenio
 public   | __EFMigrationsHistory | table | tramos_duenio
 public   | spatial_ref_sys       | table | postgres
 topology | layer                 | table | postgres
 topology | topology              | table | postgres
(8 rows)

       List of roles
   Role name   | Attributes 
---------------+------------
 tramos_app    | 
 tramos_duenio | 

$ docker compose --env-file ../../../viales.env exec db psql -U postgres -d tramos -c 'SELECT ... FROM "__EFMigrationsHistory"'
      MigrationId       | ProductVersion 
------------------------+----------------
 20261209052518_Inicial | 10.0.12
 20261209054648_Bacheos | 10.0.12
(2 rows)

$ docker compose --env-file ../../../viales.env logs api | grep -c Exception
0

### 5. las pruebas: la API contra la base y el panel · 10:36:58
$ bash pruebas/probar.sh 18180 18181
$ curl http://127.0.0.1:18180/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

$ curl http://127.0.0.1:18180/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9999
[]
HTTP 200

$ curl -i -X POST http://127.0.0.1:18180/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 13:37:00 GMT
Server: Kestrel
Location: http://127.0.0.1:18180/api/tramos/e761c764-7d60-4634-9aac-5f9cc82d574a


HTTP 201

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9999
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200

$ curl http://127.0.0.1:18180/api/tramos?ruta=RN9998
[]
HTTP 200

$ curl -s http://127.0.0.1:18181/ | grep -o '<title>[^<]*</title>'
HTTP 200
<title>Home</title>
$ docker compose --env-file ../../../viales.env exec db psql -U postgres -d tramos -c 'SELECT ... FROM "Tramos"'
   Codigo   | RutaCodigo | Superficie 
------------+------------+------------
 RN99990040 | RN9999     |          1
(1 row)

-- la cuenta de la API no borra:
ERROR:  permission denied for table Tramos
[rc=1]

### 5b. licencias, leídas dentro de las imágenes (para los avisos de terceros) · 10:37:01
$ docker compose --env-file ../../../viales.env exec db ls /usr/share/doc | grep -i -E 'postgis|^postgresql-18$'
postgresql-18
postgresql-18-postgis-3
postgresql-18-postgis-3-scripts
== /usr/share/doc/postgresql-18-postgis-3/copyright
Upstream-Name: PostGIS
Source: https://download.osgeo.org/postgis/source/
License: GPL-2+
License: Apache-2.0
License: Expat
License: Apache-2.0 or BSL-1.0
== /usr/share/doc/postgresql-18/copyright
Upstream-Name: PostgreSQL
Source: https://www.postgresql.org/ftp/source/
License: PostgreSQL
License: PostgreSQL and Custom-regex and Tcl
License: Custom-pg_dump
License: BSD-3-Clause
$ docker compose --env-file ../../../viales.env exec api head -n 3 /usr/share/dotnet/LICENSE.txt
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors
/usr/share/dotnet/shared/Microsoft.AspNetCore.App:
10.0.14

/usr/share/dotnet/shared/Microsoft.NETCore.App:
10.0.14

### 6. EJ-N6.12: ver su SALIDA.md

### 7. las imágenes usadas · 10:38:02
postgis/postgis:18-3.7  sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"] 2026-12-07T16:54:38.97088657Z
tramos-api:0.1.0  sha256:c0eaff4b154a65ebb811a9249fa658aa22fb1e31898138903ace1300da83c028 ["tramos-api@sha256:c0eaff4b154a65ebb811a9249fa658aa22fb1e31898138903ace1300da83c028"] 2026-12-09T10:00:57.628880838-03:00
tramos-panel:0.1.0  sha256:2b302ae3af68b9b7a5593ece2d3579701c6591a45393ecb0b4ce0945a1eefce0 ["tramos-panel@sha256:2b302ae3af68b9b7a5593ece2d3579701c6591a45393ecb0b4ce0945a1eefce0"] 2026-12-09T10:01:11.391032545-03:00

### 8. al terminar: down -v y nada encendido · 10:38:02
$ docker compose --env-file ../../../viales.env down -v
 Container guias-id1-api-1 Stopping 
 Container guias-id1-panel-1 Stopping 
 Container guias-id1-panel-1 Stopped 
 Container guias-id1-panel-1 Removing 
 Container guias-id1-api-1 Stopped 
 Container guias-id1-api-1 Removing 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Stopping 
 Container guias-id1-panel-1 Removed 
 Container guias-id1-db-1 Stopped 
 Container guias-id1-db-1 Removing 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removing 
 Network guias-id1_default Removing 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
[rc=0]
$ docker ps -aq --filter name=guias-id1 | wc -l; docker volume ls -q --filter name=guias-id1 | wc -l
0
0
```
## 6. Cómo se reproduce

Desde esta carpeta, con el archivo de variables completo en `../../../viales.env`:

```bash
docker compose --env-file ../../../viales.env config --quiet
docker compose --env-file ../../../viales.env build

# la falla provocada
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml up -d
curl -s -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:8080/api/tramos?ruta=RN9999'   # repetir: 500 hasta que la base está lista
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/sin-espera.yaml down -v

# el sistema
docker compose --env-file ../../../viales.env up -d --wait
docker compose --env-file ../../../viales.env ps
bash pruebas/probar.sh 8080 8081
docker compose --env-file ../../../viales.env down -v     # -v borra la base: sólo al terminar la prueba
```

## 7. Corrida adicional: apagar, encender y actualizar, como en la guía de instalación

Sexta corrida, con las órdenes de `INSTALACION.md` §2 a §4. Resultado:

- **Instalar:** `build` y `up -d --wait`, rc 0; en `ps`, la base `(healthy)` y la API y el panel `Up`; `probar.sh` con todos los códigos esperados (la API contestó al primer intento).
- **Apagar:** `down` sin `-v` borra los contenedores y la red, y el volumen `guias-id1_datos` queda.
- **Encender:** `up -d --wait` con ese volumen. La base no se inicializa otra vez (`PostgreSQL Database directory appears to contain a database; Skipping initialization`) y el tramo dado de alta antes de apagar sigue.
- **Actualizar:** `build` y `up -d --wait`. Sin cambios en el código, `up` dejó los tres contenedores corriendo (`Running`) y el tramo sigue. Que `up` recree la API y el panel cuando el código cambió no se probó.
- **Al terminar:** `down -v`; 0 contenedores y 0 volúmenes `guias-id1*`.

Las líneas de Compose que repiten «Creating», «Created», «Stopping», «Removing», «Stopped», «Starting» y «Waiting» se omiten, y de `probar.sh` quedan sólo los códigos.

```text
### A. instalar: build y up --wait; las pruebas

$ docker compose --env-file ../../../viales.env build
[rc=0]
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 

$ docker compose --env-file ../../../viales.env up -d --wait
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Started 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-db-1 Healthy 
[rc=0]

$ docker compose --env-file ../../../viales.env ps
SERVICE   STATUS
api       Up Less than a second
db        Up 5 seconds (healthy)
panel     Up 5 seconds

$ bash pruebas/probar.sh 18180 18181
la API contestó al intento 1
HTTP 200
HTTP 200
HTTP/1.1 201 Created
HTTP 201
HTTP 200
HTTP 200
HTTP 200

### B. apagar: down, sin -v

$ docker compose --env-file ../../../viales.env down
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Removed 
 Network guias-id1_default Removed 
[rc=0]

$ docker volume ls --filter name=guias-id1
guias-id1_datos

### C. encender: up --wait, con el volumen de antes

$ docker compose --env-file ../../../viales.env up -d --wait
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Started 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-panel-1 Healthy 
[rc=0]

$ docker compose --env-file ../../../viales.env logs db | grep -E 'initdb.d|Skipping initialization'
PostgreSQL Database directory appears to contain a database; Skipping initialization
2026-12-09 13:44:00.751 UTC [1] LOG:  database system is ready to accept connections

$ curl -s 'http://127.0.0.1:18180/api/tramos?ruta=RN9999'
[{"id":"2ffe002c-a902-47dc-b380-893dae1286f7","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200

### D. actualizar: build y up --wait otra vez

$ docker compose --env-file ../../../viales.env build
[rc=0]
 Image tramos-api:0.1.0 Built 
 Image tramos-panel:0.1.0 Built 

$ docker compose --env-file ../../../viales.env up -d --wait
 Container guias-id1-panel-1 Running 
 Container guias-id1-db-1 Running 
 Container guias-id1-api-1 Running 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-panel-1 Healthy 
[rc=0]

$ curl -s 'http://127.0.0.1:18180/api/tramos?ruta=RN9999'
[{"id":"2ffe002c-a902-47dc-b380-893dae1286f7","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200

### E. al terminar

$ docker compose --env-file ../../../viales.env down -v
 Container guias-id1-api-1 Removed 
 Container guias-id1-panel-1 Removed 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
[rc=0]
contenedores guias-id1*: 0; volúmenes guias-id1*: 0
```
