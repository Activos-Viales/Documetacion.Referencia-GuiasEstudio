# EJ-N6.12 · Respaldo y restauración sobre el servicio y el volumen de Compose — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. La falla provocada: restaurar encima de la base nueva
4. Lo que sirve a la escritura
5. Salida completa
6. Cómo se reproduce

## 1. Qué se corrió

- **Fecha:** 2026-12-09. Dos corridas de `restaurar.sh`, como paso 6 de las corridas de EJ-N6.11. La §5 es la segunda, con el guion tal como quedó; entre las dos sólo se sumó la espera de la API (§4).
- **Sistema:** el de ID-1 (`Integracion/ID-1-Compromiso-Desde-Cero/`), levantado con `up -d --wait` y con el tramo `RN99990040` dado de alta por `pruebas/probar.sh`. Imágenes, motor y archivo de variables: los de `SALIDA.md` de ID-1 (`postgis/postgis:18-3.7`, PostgreSQL 18.7; Docker Engine 29.10.1 y Compose v5.8.1).
- **Órdenes:** el guion las muestra con `docker compose --env-file "$ENVF"`, donde `$ENVF` es el archivo de variables, y `$RESP` es la carpeta del respaldo, fuera del repositorio. `pg_dump`, `pg_restore`, `createdb` y `dropdb` son los de la imagen de la base: corren dentro del servicio con `exec -T`, y el archivo entra y sale por la entrada y la salida estándar.
- **Datos:** ILUSTRATIVOS (README).

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | antes | la ruta `RN9999` trae `RN99990040` |
| 1 | `pg_dump -Fc` desde el servicio, y los dueños y permisos (`\dt`, `\dp`) | volcado de 12.065 bytes; 40 líneas de dueños y permisos. La API tiene `arw` (leer, dar de alta, modificar) sobre `Tramos` y `r` sobre las demás tablas |
| 2 | restaurar en `tramos_prueba`, en el mismo servicio | rc 0; el tramo está. La base de prueba se borra |
| 3 | `down -v` | contenedores, red y volumen borrados; 0 volúmenes `guias-id1*` |
| 4 | `up -d --wait` | base nueva, con cuentas, esquema, zonas y rutas; la ruta `RN9999` da `[]` |
| 5 | falla provocada: `pg_restore` sobre esa base | rc 1: `schema "topology" already exists`. Ver §3 |
| 6 | `stop api`, `dropdb`, `createdb -O tramos_duenio`, `pg_restore`, `start api` | todo rc 0 |
| 7 | dueños y permisos | `diff` sin diferencias con los del paso 1: «dueños y permisos: iguales». Las cuentas `tramos_app` y `tramos_duenio` existen |
| 8 | la API sobre la base restaurada | `RN99990040` está; el alta de `RN99990050` da 201; la ruta trae los dos |

## 3. La falla provocada: restaurar encima de la base nueva

Después de `down -v` y `up`, la base no está vacía: la imagen y los guiones de inicio ya crearon las extensiones de PostGIS, las tablas y las zonas y rutas. El volcado trae todo eso otra vez, y `pg_restore --exit-on-error` se detiene en el primer objeto que ya existe:

```text
pg_restore: error: could not execute query: ERROR:  schema "topology" already exists
Command was: CREATE SCHEMA topology;
[rc=1]
```

El esquema `topology` ya estaba en la base nueva: la lista de tablas de ID-1 (su `SALIDA.md`, paso 4) muestra `topology.layer` y `topology.topology`, de `postgres`. No lo crean los guiones de `db/`, así que viene de la imagen, cuyo `10_postgis.sh` corre primero. La restauración que sirve recrea la base vacía (`dropdb` y `createdb` con la dueña) y restaura en ella. La API se detiene antes para que nadie use la base mientras se recrea; lo que pasa con `dropdb` y la API encendida no se probó.

## 4. Lo que sirve a la escritura

- **Lo que suma Compose a EJ-N2.12:** las cuentas no vienen en el volcado, y acá no hubo que crearlas a mano antes de restaurar: las creó `20-cuentas.sh` al iniciar el servicio con el volumen vacío. Por eso los dueños y los permisos quedaron iguales (paso 7). La falla de restaurar sin las cuentas, y su arreglo, son de EJ-N2.12.
- **Probar el respaldo antes de necesitarlo:** el paso 2 restaura en una base de prueba del mismo servicio y busca el tramo. Si el volcado no sirviera, se sabría antes del `down -v`.
- **`down -v` borra los datos:** la salida lo dice (`Volume guias-id1_datos Removed`). `down` sin `-v` los deja.
- **La API después de `up --wait`:** en la primera corrida, la consulta del paso 4, hecha apenas terminó `up --wait`, falló con `curl: (56) Recv failure: Conexión reinicializada por la máquina remota` y `HTTP 000`: la API corría pero todavía no atendía. Desde la segunda, el guion espera a que `/capas` conteste (`esperar_api`), y la consulta dio `[]`.
- **Tamaño:** el volcado personalizado de esta base, con un tramo, pesa 12 KB.
- **Lo que no muestra:** el respaldo programado y su retención; la copia fuera del equipo; restaurar en otra computadora.

## 5. Salida completa

Las líneas de Compose que repiten «Creating», «Created», «Stopping», «Removing» y «Stopped» por contenedor se omiten; quedan «Started», «Healthy» y «Removed».

```text

### 0. Antes: el tramo dado de alta por la API está en la base
$ curl -s "http://127.0.0.1:18180/api/tramos?ruta=RN9999"
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200

### 1. El respaldo: pg_dump dentro del servicio db, el archivo afuera, en la carpeta del respaldo
$ docker compose --env-file "$ENVF" exec -T db pg_dump -U postgres -Fc tramos > "$RESP/tramos.dump"; ls -l "$RESP/tramos.dump" | awk "{print \$5, \"bytes\"}"
12065 bytes
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-antes.txt"; wc -l < "$RESP/permisos-antes.txt"
40
[rc=0]
-- el archivo $RESP/permisos-antes.txt de esta corrida (10:37:02), tal como quedó; el guion lo escribe y no lo muestra:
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

                                                 Access privileges
  Schema  |         Name          |   Type   |          Access privileges           | Column privileges | Policies 
----------+-----------------------+----------+--------------------------------------+-------------------+----------
 public   | Bacheos               | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=r/tramos_duenio           |                   | 
 public   | Rutas                 | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=r/tramos_duenio           |                   | 
 public   | Tramos                | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=arw/tramos_duenio         |                   | 
 public   | Zonas                 | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=r/tramos_duenio           |                   | 
 public   | __EFMigrationsHistory | table    | tramos_duenio=arwdDxtm/tramos_duenio+|                   | 
          |                       |          | tramos_app=r/tramos_duenio           |                   | 
 public   | geography_columns     | view     | postgres=arwdDxtm/postgres          +|                   | 
          |                       |          | =r/postgres                          |                   | 
 public   | geometry_columns      | view     | postgres=arwdDxtm/postgres          +|                   | 
          |                       |          | =r/postgres                          |                   | 
 public   | spatial_ref_sys       | table    | postgres=arwdDxtm/postgres          +|                   | 
          |                       |          | =r/postgres                          |                   | 
 topology | layer                 | table    | postgres=arwdDxtm/postgres          +|                   | 
          |                       |          | =r/postgres                          |                   | 
 topology | topology              | table    | postgres=arwdDxtm/postgres          +|                   | 
          |                       |          | =r/postgres                          |                   | 
 topology | topology_id_seq       | sequence | postgres=rwU/postgres               +|                   | 
          |                       |          | =r/postgres                          |                   | 
(11 rows)


### 2. ¿Sirve? Se prueba antes de necesitarlo: se restaura en una base de prueba del mismo servicio
$ docker compose --env-file "$ENVF" exec -T db createdb -U postgres -O tramos_duenio tramos_prueba
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos_prueba < "$RESP/tramos.dump"
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos_prueba -c "SELECT \"Codigo\", \"RutaCodigo\" FROM \"Tramos\" ORDER BY \"Codigo\""
   Codigo   | RutaCodigo 
------------+------------
 RN99990040 | RN9999
(1 row)

[rc=0]
$ docker compose --env-file "$ENVF" exec -T db dropdb -U postgres tramos_prueba
[rc=0]

### 3. Se pierde el volumen: down -v borra los contenedores, la red y el volumen del proyecto
$ docker compose --env-file "$ENVF" down -v
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
[rc=0]
$ docker volume ls --filter name=guias-id1 --format "{{.Name}}"; echo "volúmenes guias-id1*: $(docker volume ls -q --filter name=guias-id1 | wc -l)"
volúmenes guias-id1*: 0
[rc=0]

### 4. El sistema otra vez desde cero: base nueva, con cuentas, esquema, zonas y rutas; sin el tramo de ayer
$ docker compose --env-file "$ENVF" up -d --wait
 Volume guias-id1_datos Created 
 Network guias-id1_default Created 
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Started 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-db-1 Healthy 
[rc=0]
$ curl -s "http://127.0.0.1:18180/api/tramos?ruta=RN9999"
[]
HTTP 200

### 5. Falla provocada: restaurar encima de la base que crearon los guiones de inicio
$ docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump" 2>&1 | head -n 3; exit ${PIPESTATUS[0]}
pg_restore: error: could not execute query: ERROR:  schema "topology" already exists
Command was: CREATE SCHEMA topology;

[rc=1]

### 6. La restauración: la API se detiene, la base se recrea vacía con su dueña y se restaura el volcado
$ docker compose --env-file "$ENVF" stop api
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db dropdb -U postgres tramos
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db createdb -U postgres -O tramos_duenio tramos
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db pg_restore -U postgres --exit-on-error -d tramos < "$RESP/tramos.dump"
[rc=0]
$ docker compose --env-file "$ENVF" start api
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Started 
[rc=0]

### 7. Dueños y permisos: los de antes. Las cuentas no vienen en el volcado; las creó el servicio al iniciar
$ docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\dt" -c "\dp" > "$RESP/permisos-despues.txt"; diff "$RESP/permisos-antes.txt" "$RESP/permisos-despues.txt" && echo "dueños y permisos: iguales"
dueños y permisos: iguales
[rc=0]
$ docker compose --env-file "$ENVF" exec -T db psql -X -U postgres -d tramos -c "\du tramos_*"
       List of roles
   Role name   | Attributes 
---------------+------------
 tramos_app    | 
 tramos_duenio | 

[rc=0]

### 8. La API, con su cuenta, sobre la base restaurada: el tramo de ayer está, y el alta sigue permitida
$ curl -s "http://127.0.0.1:18180/api/tramos?ruta=RN9999"
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200
$ curl -s -X POST http://127.0.0.1:18180/api/tramos (RN99990050)
HTTP 201
$ curl -s "http://127.0.0.1:18180/api/tramos?ruta=RN9999"
[{"id":"e761c764-7d60-4634-9aac-5f9cc82d574a","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500},{"id":"34fe3330-949a-4997-babc-0308dc2196dc","codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":31.500,"progresivaDestinoKm":40.000}]
HTTP 200
```

## 6. Cómo se reproduce

Con el sistema de ID-1 levantado y el tramo dado de alta (`bash pruebas/probar.sh 8080 8081` desde la carpeta de ID-1), desde la raíz del repositorio:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.12/restaurar.sh ../viales.env ../respaldo
cd Integracion/ID-1-Compromiso-Desde-Cero
docker compose --env-file ../../../viales.env down -v     # al terminar la prueba
```
