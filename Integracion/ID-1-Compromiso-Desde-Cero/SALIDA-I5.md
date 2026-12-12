# ID-1 · I5, el cierre desde cero — salida

**Estado (2026-12-10, 05:28): corregida la prueba del recorrido, I5 corrió otra vez desde cero, cada cosa sobre su base (sección 6).** `probar.sh` da 96 de 96, y en la aceptación las 309 pruebas quedan en verde: HC-1 a HC-6 aceptadas, y HC-9.2 y HC-1.1 cumplen. El informe sale con 1 por cuatro criterios que la matriz no cubre entera, sin ninguna prueba en rojo: HC-7.3 no tiene caso, y HC-8.3, HC-9.1 y RNF-M.1 son parciales. `integracion.sh` y `compilar.sh` ya salen con 1 cuando falla una prueba. Las secciones 1, 2, 4 y 5 son las corridas anteriores, como pasaron.

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado](#2-resultado)
3. [Lo que falta](#3-lo-que-falta)
4. [Salida del 2026-12-09 (la construcción)](#4-salida-del-2026-12-09-la-construcción)
5. [Salida del 2026-12-10 (desde cero)](#5-salida-del-2026-12-10-desde-cero)
6. [La corrida del 2026-12-10, 04:54 (la prueba corregida)](#6-la-corrida-del-2026-12-10-0454-la-prueba-corregida)

## 1. Qué se corrió

- **2026-12-09, de 20:29 a 20:56** (hora de Argentina), Docker Engine 29.10.1: la construcción. Con `mcr.microsoft.com/dotnet/sdk:10.0.403` y la herramienta `dotnet-ef` 10.0.12 del manifiesto de la raíz: (1) generar la migración `CatalogoV1` y volver a generar `db/esquema.sql` y `db/cuentas.sql`; (2) compilar la solución y correr las pruebas que no piden base; (3) en el contenedor de pruebas del compose, la compilación de `pruebas/aceptacion.sh` y sus tres primeras suites. Esa corrida se cortó en la suite de la API, porque el motor de contenedores dejó de crear contenedores.
- **2026-12-10, de 01:01 a 01:27, la corrida A, desde cero**, en el árbol del repositorio con el código de `id1-i5` (la carpeta difiere de la etiqueta sólo en `README.md`, `INSTALACION.md` y las salidas): `build --no-cache`, `up -d --wait` sobre volúmenes nuevos, `probar.sh` y, sobre la misma base, `aceptacion.sh`, como dice el README. Proyecto `guias-id1-i5`, la API en el puerto 8280 y el panel en el 8281.
- **2026-12-10, de 01:27 a 01:46, la corrida B, la medida del orden:** volúmenes nuevos otra vez, las imágenes de la corrida A (de 01:05, sin caché), y la aceptación **antes** de `probar.sh`. Proyecto `guias-id1-i5b`.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb7462…`), `mcr.microsoft.com/dotnet/aspnet:10.0.14` (`sha256:1a48394b6f29…`), `postgis/postgis:18-3.7` (`sha256:d15ce4957381…`), y las construidas: `tramos-api:i5` (`sha256:987bcb16a262…`) y `tramos-panel:i5` (`sha256:c5b9dcfd0182…`), creadas el 2026-12-10 a las 01:05. Docker Engine 29.10.1, Docker Compose v5.8.1.
- **Límites del equipo:** un archivo de Compose más, fuera del repositorio, con CPU, memoria y las etiquetas del equipo para cada servicio. No cambia ningún servicio.

## 2. Resultado

| Paso | Qué | Resultado |
| --- | --- | --- |
| 2026-12-09 · 1 | `dotnet ef migrations add CatalogoV1` | La migración y su instantánea; `esquema.sql` pasa de 250 a 363 líneas, todas agregadas (las tres tablas del catálogo, sus filas y las dos claves foráneas). `cuentas.sql`, igual |
| 2026-12-09 · 2 | Las pruebas sin base, primera vuelta | Domain 57, Application 31, Panel 69 y WebAPI 11 verdes; Infrastructure, 18 verdes y 3 rojas (abajo) |
| 2026-12-09 · 3 | `dotnet build` y las suites sin base, en el contenedor de pruebas | 0 advertencias, 0 errores; Domain 57, Application 31 e Infrastructure 13, verdes |
| A · 1 | `build --no-cache` | rc 0, de 01:01:54 a 01:06:41: `tramos-api:i5` y `tramos-panel:i5` |
| A · 2 | `up -d --wait`, volúmenes nuevos (creados 01:06:41) | **rc 1 la primera vez:** la base quedó `unhealthy`, porque los guiones de inicio tardaron cuatro minutos (de 01:06:41 a 01:10:49) y la espera del `healthcheck` es de unos 110 s. La base terminó sola (`init process complete`), y el segundo `up -d --wait` dio rc 0, con la API y el panel sanos. En la corrida B pasó lo mismo |
| A · 3 | `probar.sh` | rc 0: **96 bien, 0 mal**, con la sección 1 nueva (HC-1 por la API) |
| A · 4 | `aceptacion.sh`, sobre la base que ya usó `probar.sh` | rc 1. Domain 57, Application 31, Infrastructure 13, WebAPI 121, Panel 69 (y 5 ignoradas) en verde; PostGIS, 11 verdes y **2 rojas**: `HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano` y `HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan` |
| B · 1 | `aceptacion.sh` primero, sobre una base nueva | rc 1. Las mismas suites en verde; PostGIS, 12 verdes y **1 roja**: la del recorrido. El conjunto de ejemplo pasa |
| B · 2 | `probar.sh` después, sobre la base que usó la aceptación | rc 1: **94 bien, 2 mal**: «la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas» y «la lista del panel trae los dos bacheos, el del caso y el nuevo» |

**El informe de aceptación** (corrida B): HC-2, HC-3, HC-4, HC-5 y HC-6, aceptadas; HC-1, no aceptada (HC-1.1 falla: su caso de sistema es la prueba del recorrido; el de la API, `HC1_las_rutas_de_la_zona_1_son_RN9998_y_RN9999_y_no_RH0001`, pasa); HC-7, HC-7.3 sin caso; HC-8, HC-8.3 parcial; HC-9, HC-9.1 parcial y HC-9.2 falla; RNF-M.1 parcial. En la corrida A, además, HC-9.1 falla.

**Por qué falla la prueba del recorrido.** El registro de la prueba muestra el ingreso (204), las rutas de la zona 1 (200, RN9998 y RN9999) y el alta de `RN99989000`: `< 201`, sin cuerpo. La prueba lee el id con `JsonDocument.Parse(alta)` (`SistemaDesdeCeroTests.cs`, línea 152) y falla con `System.Text.Json.JsonReaderException : The input does not contain any JSON tokens`. La API responde el alta con `CreatedAtAction(nameof(ObtenerPorId), new { id }, null)` (`TramosController.cs` de EJ-N4.20, línea 59): el id viaja en la cabecera `Location`, no en el cuerpo. El defecto es de la prueba, no del sistema: el alta funcionó. Sigue en rojo hasta que la prueba tome el id de `Location`.

**Por qué no pueden ir sobre la misma base.** `probar.sh` cambia la superficie de RN99990030 y corrige el área del bacheo del km 3,25, y `HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano` compara esos valores con los sembrados (corrida A). La aceptación, a su vez, escribe en la base del sistema (la prueba del recorrido dio de alta RN99989000 antes de fallar), y `probar.sh` cuenta los tramos y los bacheos de la lista del panel (corrida B). Cada una pide su base nueva: entre una y otra, `down -v` y `up -d --wait`.

**Las tres rojas del 2026-12-09** son de `ModeloSinBaseTests` de EJ-N4.20: describen su modelo, de cuatro entidades y una clave foránea por entidad. Con el catálogo, el modelo de ID-1 tiene siete tablas, y el tramo y el bacheo tienen, cada uno, una clave más. Desde I5 esa clase no se compila en ID-1; la reemplaza `ModeloDeI5Tests`. Las 13 de Infrastructure son las 11 que quedan de EJ-N4.20 y de I4, más las 3 de `ModeloDeI5Tests`, menos las de `ModeloSinBaseTests`: `MigracionesDeI5Tests` está entre ellas.

## 3. Lo que falta

- **Hecho el 2026-12-10: la prueba del recorrido toma el id de `Location`,** y la aceptación sobre una base nueva da HC-9.2 y HC-1.1 en verde (sección 6).
- **Los cuatro criterios que la matriz no cubre entera:** HC-7.3 (el panel con el nivel 1) no tiene caso, y HC-8.3, HC-9.1 y RNF-M.1 son parciales. Por ellos el informe sale con 1 aunque todas las pruebas pasen. HC-7.3 sigue SIN VERIFICAR en el navegador; HC-9.1 lo completa PdC-1, el clon limpio.
- **La espera de la base en `compose.yaml`:** con el equipo cargado (otras corridas a la vez), los guiones de inicio tardaron más que la espera del `healthcheck` (`start_period: 60s` y 5 reintentos de 10 s), y el primer `up -d --wait` falló aunque la base terminó bien; un segundo `up -d --wait` levantó el resto. En PdC-1, media hora después y con el equipo más libre, la base estuvo sana en menos de 20 s. (En la corrida de la sección 6, la espera de 600 s iba en el archivo de límites, fuera del repositorio.) **Hecho el 2026-12-10: `compose.yaml` le da a la base `PGCTLTIMEOUT: "600"`.** Es la espera de `pg_ctl` en el primer arranque, cuando la imagen levanta y apaga un servidor temporal para los guiones de inicio: en una corrida de PdC-1 con el equipo cargado, ese apagado pasó de los 60 s por omisión (`pg_ctl: server does not shut down`) y la base se reinició. La espera del `healthcheck` no cambió: con el equipo muy cargado, el primer `up -d --wait` todavía puede decir `unhealthy` mientras la base termina, y un segundo `up -d --wait` levanta el resto (`INSTALACION.md`, sección 8).
- **PdC-1** (el clon limpio, otro nombre de proyecto) tiene su propia salida.
- **Hecho el 2026-12-10: los guiones de pruebas se detienen cuando falla una.** `integracion.sh` y `compilar.sh` guardan el código de cada `dotnet test` antes del `grep` y salen con 1 si alguna falló (sección 6, la falla provocada).
- **Hecho el 2026-12-10: `probar.sh` escribe sus archivos de trabajo en una carpeta temporal propia** (`mktemp -d`, que se borra al salir): las respuestas, las cookies de las sesiones y la página de ingreso. Hasta entonces escribía en nombres fijos de `/tmp` del equipo, y dos `probar.sh` a la vez, contra dos sistemas, se pisaban la respuesta (sección 6, la primera vuelta). Ahora no comparten archivos; contra el mismo sistema siguen sin poder ir juntos, porque los dos escriben en la base.

## 4. Salida del 2026-12-09 (la construcción)

### 1. la migración y el esquema · 20:29

```text
$ dotnet --version
10.0.403
$ dotnet tool restore
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef
Restore was successful.
$ dotnet build src/ID-1.Tramos.WebAPI
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ dotnet ef migrations add CatalogoV1 --context TramosDbContext --project src/ID-1.Tramos.Infrastructure --startup-project src/ID-1.Tramos.WebAPI --output-dir Persistence/Migrations
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
archivos nuevos o cambiados:
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/20261209233015_CatalogoV1.cs
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/20261209233015_CatalogoV1.Designer.cs
src/ID-1.Tramos.Infrastructure/Persistence/Migrations/TramosDbContextModelSnapshot.cs
$ dotnet ef migrations script --idempotent --context TramosDbContext ... -o /salida/esquema.sql
$ dotnet ef migrations script --idempotent --context CuentasDbContext ... -o /salida/cuentas.sql
  363 /salida/esquema.sql
  187 /salida/cuentas.sql
  550 total
```

### 2. compilar y las pruebas sin base, primera vuelta · 20:31

```text
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ dotnet test (sin base)
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 55 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 67 ms - Tramos.Domain.Tests.dll (net10.0)
  Failed El_bacheo_pertenece_a_un_tramo_por_su_clave_foranea_y_navega_hasta_el [5 ms]
  Failed El_tramo_pertenece_a_una_ruta_por_una_propiedad_que_la_clase_no_tiene [< 1 ms]
  Failed Salen_cuatro_entidades_del_diccionario [68 ms]
Failed!  - Failed:     3, Passed:    18, Skipped:     0, Total:    21, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    69, Skipped:     0, Total:    69, Duration: 4 s - Tramos.Panel.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 853 ms - Tramos.WebAPI.Tests.dll (net10.0)
```

### 3. la aceptación, en el contenedor de pruebas, hasta donde llegó · 20:53

```text
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
Time Elapsed 00:02:10.40
$ dotnet test tests/ID-1.Tramos.Domain.Tests --no-build --logger "trx;LogFileName=ID1-Domain.trx"
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 56 ms - Tramos.Domain.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Application.Tests --no-build --logger "trx;LogFileName=ID1-Application.trx"
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 88 ms - Tramos.Application.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Infrastructure.Tests --no-build --logger "trx;LogFileName=ID1-Infrastructure.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --logger "trx;LogFileName=ID1-WebAPI.trx"
(la corrida se cortó aquí)
```

## 5. Salida del 2026-12-10 (desde cero)

Recortada: las órdenes, sus códigos de salida y las líneas que dicen el resultado. Las claves no aparecen. Las órdenes se muestran con `../../../viales.env`; en la corrida, el archivo de variables y el de límites estaban fuera del repositorio.

### A · 1 y 2. build --no-cache y up -d --wait · 01:01:54

```text
$ docker volume ls --filter name=guias-id1-i5 -q | wc -l
0
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
rc=0
#23 naming to docker.io/library/tramos-api:i5 0.9s done
#22 naming to docker.io/library/tramos-panel:i5 0.0s done
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait   (01:06:41)
 Container guias-id1-i5-db-1 Error dependency db failed to start
 Container guias-id1-i5-api-1 not started: condition "service_healthy" of service "db" not met
dependency failed to start: container guias-id1-i5-db-1 is unhealthy
rc=1
$ docker compose ... logs db | grep -E 'docker-entrypoint-initdb.d/|ready to accept|init process complete'
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/50-datos.sh
PostgreSQL init process complete; ready for start up.
2026-12-10 04:10:49.602 UTC [1] LOG:  database system is ready to accept connections
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait   (01:10:38, la base ya sana)
 Container guias-id1-i5-db-1 Healthy
 Container guias-id1-i5-api-1 Healthy
 Container guias-id1-i5-panel-1 Healthy
rc=0
guias-id1-i5_claves 2026-12-10T01:06:41-03:00
guias-id1-i5_datos 2026-12-10T01:06:41-03:00
```

### A · 3. probar.sh · 01:11:00

Las secciones, la 1 entera (la nueva de I5) y la cuenta:

```text
$ bash pruebas/probar.sh 8280 8281 ../../../viales.env
=== 0. I4 · el ingreso con las cuentas de prueba (nivel 1, consulta; nivel 2, carga)
=== 1. HC-1 · zonas y rutas
  bien: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)
  bien: por la API, con la sesión de consulta, las rutas de la zona 1 son RN9998 y RN9999 (200)
  bien: y RH0001 no está
  bien: las zonas, con su número y su nombre (200)
  bien: sin sesión, la consulta de zonas pide identificarse (401)
  bien: el alta de una zona no existe: 405, también para la cuenta de carga
  bien: la baja de una ruta no existe: 405
  bien: siguen siendo 2 zonas
=== 2. HC-2 · el alta de un tramo con su superficie
=== 3. HC-3 · un tramo y los tramos de una ruta
=== 4. HC-4 · modificar un tramo
=== 5. HC-5 · el alta de un bacheo sobre un tramo
=== 6. HC-6 · modificar un bacheo
=== 7. La cuenta de la API en la base
=== 8. La pantalla, que lee de la API
=== 9. Sin la API, el panel no lee
=== 10. I4 · la porción C: los niveles en el servidor y el autor de la sesión (HC-7 y HC-8)
comprobaciones: 96 bien, 0 mal
rc=0
```

### A · 4. la aceptación, sobre la misma base · 01:12:37

```text
$ docker compose ... -f pruebas/integracion.yaml run --rm -v "$PWD/../../../informe":/salida integracion bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
$ dotnet test tests/ID-1.Tramos.Domain.Tests --no-build --logger "trx;LogFileName=ID1-Domain.trx"
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 80 ms - Tramos.Domain.Tests.dll (net10.0)
== ID1-Domain: rc=0
$ dotnet test tests/ID-1.Tramos.Application.Tests --no-build --logger "trx;LogFileName=ID1-Application.trx"
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 42 ms - Tramos.Application.Tests.dll (net10.0)
== ID1-Application: rc=0
$ dotnet test tests/ID-1.Tramos.Infrastructure.Tests --no-build --logger "trx;LogFileName=ID1-Infrastructure.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
== ID1-Infrastructure: rc=0
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --logger "trx;LogFileName=ID1-WebAPI.trx"
Passed!  - Failed:     0, Passed:   121, Skipped:     0, Total:   121, Duration: 9 m 27 s - Tramos.WebAPI.Tests.dll (net10.0)
== ID1-WebAPI: rc=0
$ dotnet test tests/ID-1.Tramos.Panel.Tests --no-build --logger "trx;LogFileName=ID1-Panel.trx"
Passed!  - Failed:     0, Passed:    69, Skipped:     5, Total:    74, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
== ID1-Panel: rc=0
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --logger "trx;LogFileName=ID1-PostGIS.trx"
  Failed HC9_el_conjunto_de_ejemplo_esta_en_la_base_sin_pasos_a_mano [250 ms]
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [318 ms]
Failed!  - Failed:     2, Passed:    11, Skipped:     0, Total:    13, Duration: 2 s - Tramos.PostGIS.Tests.dll (net10.0)
== ID1-PostGIS: rc=1
$ dotnet run --project Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/src/EJ-N5.9.Informe -- --criterios aceptacion/criterios.psv --matriz aceptacion/matriz.psv --resultados /tmp/resultados --salida /salida …
HC-1: NO aceptada: HC-1.1 falla
HC-2: aceptada (6 de 6 criterios)
HC-3: aceptada (3 de 3 criterios)
HC-4: aceptada (2 de 2 criterios)
HC-5: aceptada (4 de 4 criterios)
HC-6: aceptada (3 de 3 criterios)
HC-7: NO aceptada: HC-7.3 sin caso
HC-8: NO aceptada: HC-8.3 parcial
HC-9: NO aceptada: HC-9.1 falla; HC-9.2 falla
RNF-M: NO aceptada: RNF-M.1 parcial
== informe: rc=1
rc=1
```

### B. la aceptación primero, sobre una base nueva, y probar.sh después · 01:27:47

```text
$ docker volume ls --filter name=guias-id1-i5b -q | wc -l
0
$ docker compose ... up -d --wait
dependency failed to start: container guias-id1-i5b-db-1 is unhealthy
rc=1
(la base, sana a las 01:34:01; up otra vez)
 Container guias-id1-i5b-api-1 Healthy
 Container guias-id1-i5b-db-1 Healthy
 Container guias-id1-i5b-panel-1 Healthy
rc=0
guias-id1-i5b_claves 2026-12-10T01:27:47-03:00
guias-id1-i5b_datos 2026-12-10T01:27:47-03:00
$ docker compose ... -f pruebas/integracion.yaml run --rm ... integracion bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh   (01:34:18)
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx
$ dotnet test tests/ID-1.Tramos.Domain.Tests --no-build --logger "trx;LogFileName=ID1-Domain.trx"
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 27 ms - Tramos.Domain.Tests.dll (net10.0)
== ID1-Domain: rc=0
$ dotnet test tests/ID-1.Tramos.Application.Tests --no-build --logger "trx;LogFileName=ID1-Application.trx"
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 43 ms - Tramos.Application.Tests.dll (net10.0)
== ID1-Application: rc=0
$ dotnet test tests/ID-1.Tramos.Infrastructure.Tests --no-build --logger "trx;LogFileName=ID1-Infrastructure.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 891 ms - Tramos.Infrastructure.Tests.dll (net10.0)
== ID1-Infrastructure: rc=0
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --logger "trx;LogFileName=ID1-WebAPI.trx"
Passed!  - Failed:     0, Passed:   121, Skipped:     0, Total:   121, Duration: 8 m 36 s - Tramos.WebAPI.Tests.dll (net10.0)
== ID1-WebAPI: rc=0
$ dotnet test tests/ID-1.Tramos.Panel.Tests --no-build --logger "trx;LogFileName=ID1-Panel.trx"
Passed!  - Failed:     0, Passed:    69, Skipped:     5, Total:    74, Duration: 3 s - Tramos.Panel.Tests.dll (net10.0)
== ID1-Panel: rc=0
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --logger "trx;LogFileName=ID1-PostGIS.trx"
  Failed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
Failed!  - Failed:     1, Passed:    12, Skipped:     0, Total:    13, Duration: 5 s - Tramos.PostGIS.Tests.dll (net10.0)
== ID1-PostGIS: rc=1
$ dotnet run --project Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/src/EJ-N5.9.Informe -- --criterios aceptacion/criterios.psv --matriz aceptacion/matriz.psv --resultados /tmp/resultados --salida /salida …
HC-1: NO aceptada: HC-1.1 falla
HC-2: aceptada (6 de 6 criterios)
HC-3: aceptada (3 de 3 criterios)
HC-4: aceptada (2 de 2 criterios)
HC-5: aceptada (4 de 4 criterios)
HC-6: aceptada (3 de 3 criterios)
HC-7: NO aceptada: HC-7.3 sin caso
HC-8: NO aceptada: HC-8.3 parcial
HC-9: NO aceptada: HC-9.1 parcial; HC-9.2 falla
RNF-M: NO aceptada: RNF-M.1 parcial
== informe: rc=1
rc=1
$ bash pruebas/probar.sh 8280 8281 ../../../viales.env   (01:45:34)
  MAL: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas
  MAL: la lista del panel trae los dos bacheos, el del caso y el nuevo
comprobaciones: 94 bien, 2 mal
rc=1
```

El registro de la prueba del recorrido, del `.trx` de la corrida B (la clave de la cuenta de prueba, tapada):

```text
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201
System.Text.Json.JsonReaderException : The input does not contain any JSON tokens. Expected the input to start with a valid JSON token, when isFinalBlock is true. LineNumber: 0 | BytePositionInLine: 0.
   at Tramos.PostGIS.Tests.RecorridoDelSistemaTests.HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan() in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/SistemaDesdeCeroTests.cs:line 152
```

Al terminar cada corrida, `down -v`: 0 contenedores y 0 volúmenes de los dos proyectos. Las imágenes `tramos-api:i5` y `tramos-panel:i5` quedan, como las de I1 a I4.

## 6. La corrida del 2026-12-10, 04:54 (la prueba corregida)

**Qué cambió antes de correr.** Tres cosas, sólo en las pruebas y en los guiones; el código del sistema no cambia:
- `SistemaDesdeCeroTests.cs`: la prueba del recorrido toma el id del tramo nuevo de la cabecera `Location` del 201, como `AutorDelCompromisoTests`, y muestra esa cabecera en su registro. Ninguna otra prueba de ID-1 lee el id del cuerpo de un 201 (se buscó con `grep` en `tests/` y en los ejemplos que ID-1 compila: `TC201_…` de EJ-N5.9 ya usa `Location`, y `AbmDelTramoTests` de EJ-N4.20 toma el id de la lista).
- `pruebas/integracion.sh` y `pruebas/compilar.sh`: cada `dotnet test` que se filtra con `grep` deja su código en `fallas` (con `pipefail`, la tubería devuelve el código de `dotnet test`, y un `grep` sin coincidencias no cuenta), y el guion termina con `exit "$fallas"`. Lo que muestran no cambia.

**Qué se corrió.** En el árbol del repositorio (`ec0b2e6` más esos tres archivos), con un límite de 2 CPU y 4 GB para el compose, proyecto `guias-id1-i5`, la API en el 8280 y el panel en el 8281, y las imágenes con una etiqueta propia de la corrida, que acá se escribe `i5-<corrida>`, para no pisar las `tramos-*:i5` que ya estaban. El archivo de límites, fuera del repositorio, sumó a la base `healthcheck: {start_period: 600s}`; esta vez la base estuvo sana en menos de 40 s. Cada cosa, sobre su base: `down -v` y `up -d --wait` entre una y otra.

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `build --no-cache` (04:54:57) | rc 0: `tramos-api:i5-<corrida>` y `tramos-panel:i5-<corrida>`, creadas a las 04:58 |
| 2 | base 1 (volúmenes de 04:59:50): `up -d --wait` y `probar.sh` | `up` rc 0. `probar.sh`: rc 1, 95 bien y 1 mal («sin sesión, consultar un tramo pide identificarse (401)», con la API respondiendo `HTTP 401`). Corrió a la vez que el paso 5 de PdC-1, y los dos `probar.sh` escriben la respuesta en el mismo `/tmp/respuesta.txt` del equipo: el código leído era el del otro guion. **No es del sistema**, y se repitió sola (paso 2b) |
| 2b | el reintento (05:26:59, sin otra corrida a la vez): `build --no-cache`, `up -d --wait` sobre volúmenes nuevos (05:28:14) y `probar.sh` | rc 0: **96 bien, 0 mal** |
| 3 | base 2 (volúmenes de 05:01:28): la aceptación | Las seis suites con rc 0: Domain 57, Application 31, Infrastructure 13, WebAPI 121, Panel 69 (y 5 ignoradas) y **PostGIS 13, todas en verde**. El informe: **HC-1 a HC-6 aceptadas**; HC-9.2 y HC-9.3 cumplen; HC-7.3 sin caso, y HC-8.3, HC-9.1 y RNF-M.1 parciales. `informe: rc=1` por esos cuatro, sin ninguna prueba en rojo |
| 4 | base 3 (05:15:27): `run --rm integracion` | rc 0. `Base` 110 en verde, las de la cuenta de la aplicación 8 y `DesdeCero` **5 de 5** |
| 5 | base 4 (05:21:57): la falla provocada de `integracion.sh` | rc 1, lo esperado (abajo) |
| 6 | al terminar | `down -v` y las dos imágenes `i5-<corrida>` borradas: 0 contenedores y 0 volúmenes del proyecto |

**La falla provocada de los guiones,** en una copia fuera del repositorio con una prueba de más que pasa la primera vez que corre en el contenedor (deja una marca en `/tmp`) y falla la segunda; así la falla aparece sólo en un `dotnet test` filtrado con `grep`. La copia no queda en el árbol.
- `integracion.sh` (base 4): `Category=Base`, 111 en verde (la de más pasa); en el paso de AltaDeBacheo, `Failed Falla_en_la_segunda_corrida`; las de la cuenta de la aplicación 8 y `DesdeCero` 5, en verde; **rc 1**.
- `compilar.sh`, en el contenedor del SDK: el de `ec0b2e6` muestra la misma roja y sale con **rc 0** (el defecto); el corregido, **rc 1**. Sobre el árbol del repositorio, sin la falla, el corregido sale con rc 0.

Las órdenes se muestran con `../../../viales.env`; en la corrida, el archivo de variables y el de límites estaban fuera del repositorio. La clave de la cuenta de prueba va tapada con `…`.

```text
$ docker compose ... -f pruebas/integracion.yaml run --rm -v "$PWD/../../../informe":/salida integracion bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh
$ dotnet test tests/ID-1.Tramos.Domain.Tests --no-build --logger "trx;LogFileName=ID1-Domain.trx"
Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 39 ms - Tramos.Domain.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Application.Tests --no-build --logger "trx;LogFileName=ID1-Application.trx"
Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 42 ms - Tramos.Application.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Infrastructure.Tests --no-build --logger "trx;LogFileName=ID1-Infrastructure.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 656 ms - Tramos.Infrastructure.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --logger "trx;LogFileName=ID1-WebAPI.trx"
Passed!  - Failed:     0, Passed:   121, Skipped:     0, Total:   121, Duration: 10 m 3 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.Panel.Tests --no-build --logger "trx;LogFileName=ID1-Panel.trx"
Passed!  - Failed:     0, Passed:    69, Skipped:     5, Total:    74, Duration: 2 s - Tramos.Panel.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --logger "trx;LogFileName=ID1-PostGIS.trx"
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 9 s - Tramos.PostGIS.Tests.dll (net10.0)
== informe: rc=1
| HC-1 | 2 | 2 | aceptada | — |
| HC-2 | 6 | 6 | aceptada | — |
| HC-3 | 3 | 3 | aceptada | — |
| HC-4 | 2 | 2 | aceptada | — |
| HC-5 | 4 | 4 | aceptada | — |
| HC-6 | 3 | 3 | aceptada | — |
| HC-7 | 4 | 3 | **no aceptada** | HC-7.3: sin caso |
| HC-8 | 4 | 3 | **no aceptada** | HC-8.3: parcial |
| HC-9 | 3 | 2 | **no aceptada** | HC-9.1: parcial |
| RNF-M | 1 | 0 | **no aceptada** | RNF-M.1: parcial |
```

El recorrido de HC-9, del registro de `DesdeCero` en la base 3:

```text
> POST api/cuentas/ingreso {"usuario":"carga","clave":"…"}
< 204
> GET api/zonas/1/rutas
< 200 [{"codigo":"RN9998","nombre":"Ruta del puerto","zona":1},{"codigo":"RN9999","nombre":"Ruta de ejemplo","zona":1}]
> POST api/tramos {"codigo":"RN99989000","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5.5}
< 201 Location: http://api:8080/api/tramos/fa73767b-b24c-40de-b27f-4f742f667142
> PUT api/tramos/fa73767b-b24c-40de-b27f-4f742f667142 {"superficie":"NoPavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":6}
< 204
> GET api/tramos/fa73767b-b24c-40de-b27f-4f742f667142
< 200 {"id":"fa73767b-b24c-40de-b27f-4f742f667142","codigo":"RN99989000","superficie":"NoPavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":6.000}
  Passed HC9_las_rutas_de_la_zona_1_el_alta_la_modificacion_y_la_consulta_de_un_tramo_funcionan [1 s]
```

```text
$ bash pruebas/probar.sh 8280 8281 ../../../viales.env      (2b, 05:28:34)
comprobaciones: 96 bien, 0 mal
rc=0
$ docker compose ... -f pruebas/integracion.yaml run --rm integracion      (base 3)
Passed!  - Failed:     0, Passed:   110, Skipped:     0, Total:   110, Duration: 2 m 48 s - Tramos.WebAPI.Tests.dll (net10.0)
     Passed: 8
     Passed: 5
rc=0
$ docker compose ... -f pruebas/integracion.yaml -f <copia con la falla> run --rm integracion      (base 4)
Passed!  - Failed:     0, Passed:   111, Skipped:     0, Total:   111, Duration: 1 m 26 s - Tramos.WebAPI.Tests.dll (net10.0)
  Failed Falla_en_la_segunda_corrida [16 ms]
     Passed: 8
     Passed: 5
rc=1
$ bash compilar.sh de ec0b2e6, sobre la copia con la falla
  Failed Falla_en_la_segunda_corrida [22 ms]
[rc: 0]
$ bash pruebas/compilar.sh, sobre la copia con la falla
  Failed Falla_en_la_segunda_corrida [142 ms]
[rc: 1]
$ bash pruebas/compilar.sh, sobre el árbol del repositorio
[rc: 0]
```

**Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb7462…`), `mcr.microsoft.com/dotnet/aspnet:10.0.14` (`sha256:1a48394b6f29…`), `postgis/postgis:18-3.7` (`sha256:d15ce4957381…`); las construidas, `tramos-api:i5-<corrida>` (`sha256:2fb959951c6b…`) y `tramos-panel:i5-<corrida>` (`sha256:14e4710a8168…`), borradas al terminar. Docker Engine 29.10.1, Docker Compose v5.8.1.
