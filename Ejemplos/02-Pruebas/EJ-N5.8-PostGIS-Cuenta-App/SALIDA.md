# EJ-N5.8 · Salida

Las pruebas de escritura contra PostGIS real con la cuenta de la aplicación, `tramos_app`: la base del Compose, levantada desde cero con las cuentas, el esquema de EJ-N3.15 y el conjunto de datos de ejemplo; las pruebas, en el contenedor del SDK, en la misma red.

## Qué se corrió

- **Fecha:** 2026-12-09, hora de Argentina (la de las pruebas, en UTC, tres horas más). El esquema, a las 11:25; la base, las pruebas y la falla provocada 2, de 11:29:56 a 11:38:38; la falla provocada 1, de 11:40:19 a 11:47:02.
- **Imágenes:** `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; la base dice «PostgreSQL 18.7», PostGIS 3.7.0) y `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`). Docker 29.10.1, Compose v5.8.1.
- **Paquetes:** los del `Directory.Packages.props` de la raíz; ninguno nuevo. `Testcontainers.PostgreSql` 4.17.0 ya estaba fijado allí y sólo lo usa la variante opcional.
- **El esquema** se generó con `db/generar-esquema.sh` (paso 1): el script de las tres migraciones del contexto del caso de EJ-N3.15, sin `--idempotent`, porque la imagen lo aplica una sola vez, sobre una base vacía. El archivo está en `db/esquema.sql`, tal como salió; su parte de la trazabilidad es la del paso 3 de la salida de EJ-N3.15.
- **Las órdenes** se escriben como las corre el lector, desde esta carpeta, con las claves en `../../../../pruebas.env`. En la computadora donde corrió, cada orden de Compose llevó además `-p guias-g2a-n58` (el nombre del proyecto en esa computadora: por eso los contenedores, la red y el volumen se llaman `guias-g2a-n58-…`) y un segundo archivo con límites de CPU y memoria que no está en el repositorio. Ese archivo le dio a la base media CPU en los pasos 3 a 8, salvo en 7c, donde le dio una (ver el paso 7).
- **Las claves:** inventadas para la corrida, en un archivo fuera del repositorio; no aparecen en la salida. La orden de la falla 1 muestra `$POSTGRES_PASSWORD` como se escribe, sin su valor.
- **Las fallas provocadas** no tocan ningún archivo del repositorio. Falla 1: la variable de las pruebas apunta a la cuenta de administración, `postgres`, en lugar de `tramos_app` (`run --rm -e …`). Falla 2: antes de las pruebas, `pruebas/sin-el-rol.sql` saca a `tramos_app` del rol `tramos_aplicacion` y le da los permisos sueltos que le da hoy la base del sistema (ID-1, `db/30-esquema.sh`). Cada una corre sobre una base nueva, y `down -v` la tira.
- **Los pasos 1 a 9** son de la primera corrida, con `LoQueLaCuentaDeLaAppNoPuedeTests` sin el `try`/`finally`: el intento se deshacía con `RollbackAsync` sólo cuando la base lo rechazaba, y si lo aceptaba, al cerrar la transacción sin confirmarla. **El paso 10** es la segunda corrida, el mismo día de 20:33:09 a 20:43:04, con el `RollbackAsync` en el `finally`: el verde, la falla 1 y lo que quedó en la base después de los intentos. Corrió con el proyecto `-p guias-g2b-n58`, otro archivo de límites (una CPU para la base y una para las pruebas) y las claves en otro archivo fuera del repositorio. **El paso 11** repite la falla 1 de 10b, el 2026-12-10 de 01:17:30 a 01:25:17, con el mismo código y el mismo archivo de límites (proyecto `-p guias-rm-n58`), en una corrida limpia: la base llegó a `Healthy` en el `up`.
- **La variante con Testcontainers** se compiló con el resto y no se corrió aquí: lleva `[Explicit]`, y la salida la muestra como `Skipped`. Se corrió aparte, el mismo día, con su filtro: `SALIDA-Testcontainers.md`.
- **Las líneas `$`** muestran cada orden; `[rc=…]` es su código de salida.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | el esquema, desde una copia de EJ-N3.15 | 0 | compila; `esquema.sql`, 116 líneas |
| 2 | Docker, Compose y las imágenes | 0 | versiones y digests |
| 3 | la base desde cero (`up -d --wait db`) | 0 | `Healthy` |
| 4 | las cuentas (`pruebas/cuentas-y-permisos.sql`) | 0 | `tramos_app` entra, no es superusuario y está en `tramos_aplicacion`; puede `SELECT`, `INSERT` y `UPDATE` sobre `Tramos` y `Bacheos`, y no `DELETE`; el disparador `TR_Tramos_Trazabilidad` es de una tabla de `tramos_duenio` |
| 5 | las pruebas, con `tramos_app` | 0 | **10 de 10 en verde**, y la variante opcional `Skipped` |
| 6 | abajo, con el volumen | 0 | contenedor, volumen y red borrados |
| 7a, 7b | dos intentos de la falla 1 | 1 | la base no llegó a `Healthy` en la ventana del healthcheck: el registro termina en `performing post-bootstrap initialization ... ok`, y `pg_isready` responde `no response` cinco veces. Las pruebas no corrieron |
| 7c | **falla 1:** las pruebas con `postgres` | **1** | **5 de 10 en rojo:** la cuenta es superusuario, y la base acepta el `DELETE` de un tramo y de los bacheos, apagar el disparador y `SET ROLE tramos_duenio`. La prueba no confirma ninguno de los intentos; que la base quede como estaba se ve en el paso 10c. Las otras 5 (fecha, autor, modificación, bacheo, límite) **pasan igual**: con la cuenta de administración, nada avisa |
| 8 | **falla 2:** `tramos_app` sin el rol, con los permisos sueltos | **1** | **5 de 10 en rojo:** el autor de cada alta queda `tramos_app` en lugar de la persona (`ana.carga`, `beto.carga`, `otra.persona`), porque el disparador firma con la cuenta a quien no está en el rol de la aplicación; el bacheo no se puede dar de alta (42501 sobre `Bacheos`). La fecha y las cuatro negativas siguen en verde |
| 9 | lo que quedó encendido | 0 | nada: ni contenedores ni volúmenes con el nombre del proyecto |
| 10a | segunda corrida, con el `try`/`finally`: las pruebas con `tramos_app` | 0 | **10 de 10 en verde**, las mismas líneas que el paso 5 |
| 10b | falla 1 otra vez: las pruebas con `postgres` | **1** | el `up` salió con 1 (`container … exited (1)`: la base se cortó al iniciar, como en 7a y 7b); el `run` la volvió a arrancar sobre el mismo volumen y llegó a `Healthy`. **5 de 10 en rojo**, las mismas que en 7c |
| 10c | lo que quedó en la base después de los intentos aceptados | 0 | el tramo `RN99990070` sigue (1), el bacheo sigue (1) y el disparador `TR_Tramos_Trazabilidad` está habilitado (`O`): los tres intentos que dejarían rastro en los datos se deshicieron |
| 10d | lo que quedó encendido | 0 | nada |
| 11 | **falla 1, corrida limpia** (2026-12-10): `up`, las pruebas con `postgres`, lo que quedó en la base y lo encendido | **1** | el `up` llegó a `Healthy` (rc 0), sin el corte del inicio de 10b; **5 de 10 en rojo**, las mismas que en 7c y 10b; en la base, tramo 1, bacheo 1 y disparador `O`; nada encendido |
| 12a | **falta una clave** (2026-12-10): el archivo de variables sin `TRAMOS_APP_CLAVE`, con `up` y con `run` | **1** | Compose se detiene antes de crear nada y dice cuál falta: `required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables`, una vez por cada lugar donde se usa; 0 contenedores y 0 volúmenes |
| 12b | las pruebas con las tres claves, con el motivo nuevo de `[Explicit]` | 0 | `Healthy`; **10 de 10 en verde**; la variante opcional `Skipped` con «Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.»; abajo con el volumen, nada encendido |

## Lo que sirve a quien escribe

- **La regla vive en la base, y sólo la base la prueba.** La fecha del alta y de la modificación las pone el disparador con el reloj de la base: un `INSERT` que trae `2000-01-01` guarda la hora del servidor (paso 5), y un `UPDATE` que intenta firmar el alta con otro nombre y cambiar su fecha deja el autor y la fecha del alta como estaban, y sólo cambia el autor y la fecha de la modificación. Ninguna prueba sin base lo puede ver.
- **La cuenta importa (falla 1).** Con la cuenta de administración, las cinco pruebas de fecha y autor pasan igual, y las cinco que miran lo que la cuenta no puede hacer quedan en rojo: con `postgres` se puede borrar, apagar el disparador y actuar como la dueña. Una suite que se conecta como administrador no ve los permisos; por eso la variable de las pruebas apunta a `tramos_app`.
- **El rol también importa (falla 2).** Con los mismos permisos de tabla, pero sin el rol `tramos_aplicacion`, la base deja de creerle el autor a la aplicación y firma con el nombre de la cuenta: cada tramo queda a nombre de `tramos_app`. Compila, escribe y no da ningún error; sólo las pruebas de autor lo detectan. Es lo que pasaría si la base del sistema sumara las columnas de fecha y autor sin meter a `tramos_app` en el rol.
- **El límite.** Con la cuenta de la aplicación, la base guarda el autor que le mandan (`otra.persona`): no sabe quién está frente a la pantalla. Que ese autor sea la persona de la sesión lo prueba EJ-N3.15, en proceso, con la API entera.
- **El bacheo.** Se da de alta con la cuenta de la aplicación, queda «detectado» y colgado de su tramo. En este paso de la cadena la tabla `Bacheos` no tiene fecha ni autor (`Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado`): el cuarto criterio de HC-8 no se puede probar todavía.
- **La base tarda en estar lista.** Con media CPU y la computadora cargada, la inicialización de la base no terminó dentro de la ventana del healthcheck dos veces (paso 7); con una CPU llegó a `Healthy` en 107 s (de 11:44:04 a 11:45:51). Las pruebas dependen de `service_healthy` y no corren sobre una base a medio crear.
- **El intento aceptado no deja rastro (paso 10c).** Con la cuenta de administración la base acepta borrar el tramo, borrar el bacheo y apagar el disparador; después de la corrida, el tramo y el bacheo siguen y el disparador sigue habilitado. El `RollbackAsync` del `finally` corre también cuando la aserción falla.
- **Las pruebas no limpian.** `tramos_app` no borra: cada corrida usa una base nueva, y `down -v` la tira al terminar.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Las líneas de los rastros de pila van completas.


### 1. El esquema: las migraciones de EJ-N3.15, sobre una copia

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro -v "$PWD/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db":/salida mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/generar-esquema.sh   # desde la raíz del repositorio
$ dotnet --version
10.0.403
$ dotnet tool restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Tool 'dotnet-ef' (version '10.0.12') was restored. Available commands: dotnet-ef

A newer version of tool 'dotnet-ef' is available (version '11.0.1'). Consider updating your manifest file.

Restore was successful.
$ dotnet build src/EJ-N3.15.Tramos.WebAPI

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:16.91
$ dotnet ef migrations script --context TramosDbContext ...
116 /salida/esquema.sql
[rc=0]
```

### 2. Docker, Compose y las imágenes

```text
2026-12-09T11:29:56-03:00
$ docker version --format '{{.Server.Version}}'
29.10.1
[rc=0]
$ docker compose version
Docker Compose version v5.8.1
[rc=0]
$ docker image inspect --format '{{index .RepoDigests 0}}' postgis/postgis:18-3.7 mcr.microsoft.com/dotnet/sdk:10.0.403
postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[rc=0]
```

### 3. La base desde cero: cuentas, esquema y datos

```text
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g2a-n58_datos Creating 
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
[rc=0]
```

### 4. Lo que la base dice de sus cuentas

```text
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos < pruebas/cuentas-y-permisos.sql
      cuenta       | entra | superusuario |   en_los_roles    
-------------------+-------+--------------+-------------------
 tramos_aplicacion | f     | f            | 
 tramos_app        | t     | f            | tramos_aplicacion
 tramos_duenio     | t     | f            | 
 tramos_qgis       | f     | f            | 
(4 rows)

  tabla  | permiso | tramos_app 
---------+---------+------------
 Bacheos | DELETE  | f
 Bacheos | INSERT  | t
 Bacheos | SELECT  | t
 Bacheos | UPDATE  | t
 Tramos  | DELETE  | f
 Tramos  | INSERT  | t
 Tramos  | SELECT  | t
 Tramos  | UPDATE  | t
(8 rows)

       disparador       |  tabla   | duenia_de_la_tabla 
------------------------+----------+--------------------
 layer_integrity_checks | layer    | postgres
 TR_Tramos_Trazabilidad | "Tramos" | tramos_duenio
(2 rows)

[rc=0]
```

### 5. Las pruebas, con la cuenta de la aplicación

```text
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
 Container guias-g2a-n58-pruebas-run-14261e91cd59 Creating 
 Container guias-g2a-n58-pruebas-run-14261e91cd59 Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5.78 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 7.93 sec).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [3 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


Reloj de la base antes del alta:   2026-12-09T14:30:31.6672480+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6797440+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6797440+00:00
Reloj de la base después del alta: 2026-12-09T14:30:31.6812590+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6928290+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6928290+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T14:30:31.7094620+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T14:30:31.7094620+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.7164890+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T14:30:31.7192970+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [24 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T14:30:31.6672480+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6797440+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6797440+00:00
 Reloj de la base después del alta: 2026-12-09T14:30:31.6812590+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [6 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.6928290+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.6928290+00:00


  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [12 ms]
  Standard Output Messages:
 Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [2 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T14:30:31.7094620+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T14:30:31.7094620+00:00


  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [10 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:30:31.7164890+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:30:31.7164890+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T14:30:31.7192970+00:00


  Passed No_borra_un_tramo [12 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_bacheos [1 ms]
  Standard Output Messages:
 DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos


  Passed No_actua_como_la_duenia_de_las_tablas [2 ms]
  Standard Output Messages:
 SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"



Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 4.9910 Seconds
[rc=0]
```

### 6. Abajo, con el volumen

```text
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2a-n58-db-1 Stopping 
 Container guias-g2a-n58-db-1 Stopped 
 Container guias-g2a-n58-db-1 Removing 
 Container guias-g2a-n58-db-1 Removed 
 Volume guias-g2a-n58_datos Removing 
 Network guias-g2a-n58_default Removing 
 Volume guias-g2a-n58_datos Removed 
 Network guias-g2a-n58_default Removed 
[rc=0]
```

### 7. Falla provocada 1: las mismas pruebas con la cuenta de administración

Dos intentos no llegaron a la prueba: la base no estuvo lista dentro de la ventana del healthcheck. El primero, en la misma corrida que los pasos 3 a 6; el segundo, con los registros de la base y su estado de salud.

#### 7a. Primer intento

```text
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
container guias-g2a-n58-db-1 is unhealthy
[rc=1]
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Error dependency db failed to start
dependency failed to start: container guias-g2a-n58-db-1 is unhealthy
[rc=1]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2a-n58-db-1 Stopping 
 Container guias-g2a-n58-db-1 Stopped 
 Container guias-g2a-n58-db-1 Removing 
 Container guias-g2a-n58-db-1 Removed 
 Network guias-g2a-n58_default Removing 
 Volume guias-g2a-n58_datos Removing 
 Volume guias-g2a-n58_datos Removed 
 Network guias-g2a-n58_default Removed 
[rc=0]
```

#### 7b. Segundo intento

```text
2026-12-09T11:40:19-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g2a-n58_datos Creating 
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
container guias-g2a-n58-db-1 is unhealthy
[rc=1]
2026-12-09T11:42:40-03:00
$ docker compose --env-file ../../../../pruebas.env logs db
db-1  | The files belonging to this database system will be owned by user "postgres".
db-1  | This user must also own the server process.
db-1  | 
db-1  | The database cluster will be initialized with locale "en_US.utf8".
db-1  | The default database encoding has accordingly been set to "UTF8".
db-1  | The default text search configuration will be set to "english".
db-1  | 
db-1  | Data page checksums are enabled.
db-1  | 
db-1  | fixing permissions on existing directory /var/lib/postgresql/18/docker ... ok
db-1  | creating subdirectories ... ok
db-1  | selecting dynamic shared memory implementation ... posix
db-1  | selecting default "max_connections" ... 100
db-1  | selecting default "shared_buffers" ... 128MB
db-1  | selecting default time zone ... Etc/UTC
db-1  | creating configuration files ... ok
db-1  | running bootstrap script ... ok
db-1  | performing post-bootstrap initialization ... ok
[rc=0]
$ docker inspect --format '{{json .State.Health}}' (contenedor de la base)
{"Status":"unhealthy","FailingStreak":5,"Log":[{"Start":"2026-12-09T11:41:59.827160926-03:00","End":"2026-12-09T11:41:59.945545291-03:00","ExitCode":2,"Output":"127.0.0.1:5432 - no response\n"},{"Start":"2026-12-09T11:42:09.946792427-03:00","End":"2026-12-09T11:42:10.004793945-03:00","ExitCode":2,"Output":"127.0.0.1:5432 - no response\n"},{"Start":"2026-12-09T11:42:20.006114434-03:00","End":"2026-12-09T11:42:20.085528096-03:00","ExitCode":2,"Output":"127.0.0.1:5432 - no response\n"},{"Start":"2026-12-09T11:42:30.087002408-03:00","End":"2026-12-09T11:42:30.148406657-03:00","ExitCode":2,"Output":"127.0.0.1:5432 - no response\n"},{"Start":"2026-12-09T11:42:40.14951994-03:00","End":"2026-12-09T11:42:40.204771837-03:00","ExitCode":2,"Output":"127.0.0.1:5432 - no response\n"}]}
[rc=0]
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Error dependency db failed to start
dependency failed to start: container guias-g2a-n58-db-1 is unhealthy
[rc=1]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2a-n58-db-1 Stopping 
 Container guias-g2a-n58-db-1 Stopped 
 Container guias-g2a-n58-db-1 Removing 
 Container guias-g2a-n58-db-1 Removed 
 Volume guias-g2a-n58_datos Removing 
 Network guias-g2a-n58_default Removing 
 Volume guias-g2a-n58_datos Removed 
 Network guias-g2a-n58_default Removed 
[rc=0]
```

#### 7c. La corrida, con una CPU para la base

```text
2026-12-09T11:44:04-03:00
$ docker version --format '{{.Server.Version}}'
29.10.1
[rc=0]
$ docker compose version
Docker Compose version v5.8.1
[rc=0]
2026-12-09T11:44:04-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
[rc=0]
2026-12-09T11:45:51-03:00
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
 Container guias-g2a-n58-pruebas-run-c31c4d99fd4a Creating 
 Container guias-g2a-n58-pruebas-run-c31c4d99fd4a Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 16.43 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 9 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [5 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-09T14:46:40.1131990+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.1351110+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.1351110+00:00
Reloj de la base después del alta: 2026-12-09T14:46:40.1617810+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.1728120+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.1728120+00:00

Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T14:46:40.2532390+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T14:46:40.2532390+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.2623750+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.2623750+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.2623750+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T14:46:40.2659190+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)

DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [2 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [59 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T14:46:40.1131990+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.1351110+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.1351110+00:00
 Reloj de la base después del alta: 2026-12-09T14:46:40.1617810+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [5 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.1728120+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.1728120+00:00


  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [75 ms]
  Error Message:
     la prueba se conecta con una cuenta de administración
Assert.That(superusuario, Is.False)
  Expected: False
  But was:  True

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42


  Standard Output Messages:
 Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [5 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T14:46:40.2532390+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T14:46:40.2532390+00:00


  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [12 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.2623750+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T14:46:40.2623750+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T14:46:40.2623750+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T14:46:40.2659190+00:00


  Failed No_borra_un_tramo [17 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)


  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)


  Failed No_borra_bacheos [1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)


  Failed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)


SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)

NUnit Adapter 5.0.0.0: Test execution complete
  Failed No_actua_como_la_duenia_de_las_tablas [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 40
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 34
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)



Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 3.5448 Seconds
[rc=1]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2a-n58-db-1 Stopping 
 Container guias-g2a-n58-db-1 Stopped 
 Container guias-g2a-n58-db-1 Removing 
 Container guias-g2a-n58-db-1 Removed 
 Network guias-g2a-n58_default Removing 
 Volume guias-g2a-n58_datos Removing 
 Volume guias-g2a-n58_datos Removed 
 Network guias-g2a-n58_default Removed 
[rc=0]
```

### 8. Falla provocada 2: la cuenta de la aplicación sin el rol, con los permisos sueltos

```text
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g2a-n58_datos Creating 
 Network guias-g2a-n58_default Creating 
 Volume guias-g2a-n58_datos Created 
 Network guias-g2a-n58_default Created 
 Container guias-g2a-n58-db-1 Creating 
 Container guias-g2a-n58-db-1 Created 
 Container guias-g2a-n58-db-1 Starting 
 Container guias-g2a-n58-db-1 Started 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
[rc=0]
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -v ON_ERROR_STOP=1 < pruebas/sin-el-rol.sql
REVOKE ROLE
GRANT
GRANT
   cuenta   | en_el_rol_de_la_aplicacion | inserta_tramos | inserta_bacheos 
------------+----------------------------+----------------+-----------------
 tramos_app | f                          | t              | f
(1 row)

[rc=0]
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
 Container guias-g2a-n58-db-1 Running 
 Container guias-g2a-n58-db-1 Waiting 
 Container guias-g2a-n58-db-1 Healthy 
 Container guias-g2a-n58-pruebas-run-717363e2b5bb Creating 
 Container guias-g2a-n58-pruebas-run-717363e2b5bb Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 82 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 82 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5.78 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 7.76 sec).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [74 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

  Failed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [3 s]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 42501: permission denied for table Bacheos
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 42501
  MessageText: permission denied for table Bacheos
  File: aclchk.c
  Line: 2793
  Routine: aclcheck_error
  Stack Trace:
     at Microsoft.EntityFrameworkCore.Update.ReaderModificationCommandBatch.ExecuteAsync(IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabase.SaveChangesAsync(IList`1 entries, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.ChangeTracking.Internal.StateManager.SaveChangesAsync(IList`1 entriesToSave, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.ChangeTracking.Internal.StateManager.SaveChangesAsync(StateManager stateManager, Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.DbContext.SaveChangesAsync(Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.DbContext.SaveChangesAsync(Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 128
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 130
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)
   at System.Threading.ExecutionContext.RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state)
--- End of stack trace from previous location ---
   at System.Threading.ExecutionContext.RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state)
   at NUnit.Framework.Internal.ContextUtils.DoIsolated(ContextCallback callback, Object state)
   at NUnit.Framework.Internal.ContextUtils.DoIsolated[T](Func`1 func)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.PerformWork()
--PostgresException
   at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalCommand.ExecuteReaderAsync(RelationalCommandParameterObject parameterObject, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalCommand.ExecuteReaderAsync(RelationalCommandParameterObject parameterObject, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.ReaderModificationCommandBatch.ExecuteAsync(IRelationalConnection connection, CancellationToken cancellationToken)

Reloj de la base antes del alta:   2026-12-09T14:38:30.6541650+00:00
RN99990030 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7020560+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7020560+00:00
Reloj de la base después del alta: 2026-12-09T14:38:30.7036960+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7441300+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7441300+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: False; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7656380+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7656380+00:00

Después del alta:         AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7752920+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7766550+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [91 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"))
  Expected string length 9 but was 10. Strings differ at index 0.
  Expected: "ana.carga"
  But was:  "tramos_app"
  -----------^

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 59
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 59


  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T14:38:30.6541650+00:00
 RN99990030 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7020560+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7020560+00:00
 Reloj de la base después del alta: 2026-12-09T14:38:30.7036960+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [5 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7441300+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7441300+00:00


  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [15 ms]
  Error Message:
     la cuenta no está en el rol de la aplicación
Assert.That(enElRolDeLaAplicacion, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 43
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 43


  Standard Output Messages:
 Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: False; en tramos_duenio: False
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Failed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [7 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("otra.persona"))
  Expected string length 12 but was 10. Strings differ at index 0.
  Expected: "otra.persona"
  But was:  "tramos_app"
  -----------^

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 173
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 173


  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7656380+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7656380+00:00


  Failed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [8 ms]
  Error Message:
     Assert.That(t.AutorDelAlta, Is.EqualTo("ana.carga"))
  Expected string length 9 but was 10. Strings differ at index 0.
  Expected: "ana.carga"
  But was:  "tramos_app"
  -----------^

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 111
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 111


  Standard Output Messages:
 Después del alta:         AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7752920+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = tramos_app, FechaDeAlta = 2026-12-09T14:38:30.7752920+00:00, AutorDeLaModificacion = tramos_app, FechaDeModificacion = 2026-12-09T14:38:30.7766550+00:00


  Passed No_borra_un_tramo [21 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_bacheos [27 ms]
  Standard Output Messages:
 DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [2 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos


  Passed No_actua_como_la_duenia_de_las_tablas [1 ms]
  Standard Output Messages:
 SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"



Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 5.5117 Seconds
[rc=1]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2a-n58-db-1 Stopping 
 Container guias-g2a-n58-db-1 Stopped 
 Container guias-g2a-n58-db-1 Removing 
 Container guias-g2a-n58-db-1 Removed 
 Volume guias-g2a-n58_datos Removing 
 Network guias-g2a-n58_default Removing 
 Volume guias-g2a-n58_datos Removed 
 Network guias-g2a-n58_default Removed 
[rc=0]
```

### 9. Lo que quedó encendido

```text
$ docker ps -a --filter name=guias-g2a-n58 --format '{{.Names}}'
[rc=0]
$ docker volume ls --filter name=guias-g2a-n58 --format '{{.Name}}'
[rc=0]
2026-12-09T11:38:38-03:00
$ docker ps -a --filter name=guias-g2a-n58 --format '{{.Names}}'
[rc=0]
$ docker volume ls --filter name=guias-g2a-n58 --format '{{.Name}}'
[rc=0]
2026-12-09T11:47:02-03:00
```

### 10. Segunda corrida, con el `try`/`finally`

#### 10a. Las pruebas, con la cuenta de la aplicación

```text
2026-12-09T20:33:09-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Network guias-g2b-n58_default Creating 
 Volume guias-g2b-n58_datos Creating 
 Volume guias-g2b-n58_datos Created 
 Network guias-g2b-n58_default Created 
 Container guias-g2b-n58-db-1 Creating 
 Container guias-g2b-n58-db-1 Created 
 Container guias-g2b-n58-db-1 Starting 
 Container guias-g2b-n58-db-1 Started 
 Container guias-g2b-n58-db-1 Waiting 
 Container guias-g2b-n58-db-1 Healthy 
[rc=0]
2026-12-09T20:34:49-03:00
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
 Container guias-g2b-n58-db-1 Running 
 Container guias-g2b-n58-db-1 Waiting 
 Container guias-g2b-n58-db-1 Healthy 
 Container guias-g2b-n58-pruebas-run-738e3ff00b83 Creating 
 Container guias-g2b-n58-pruebas-run-738e3ff00b83 Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 22.53 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 0.8 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [5 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-09T23:35:28.4247500+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:28.4362610+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:28.4362610+00:00
Reloj de la base después del alta: 2026-12-09T23:35:28.6477910+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:28.6524260+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:28.6524260+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T23:35:28.8432560+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T23:35:28.8432560+00:00

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [2 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [228 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T23:35:28.4247500+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:28.4362610+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:28.4362610+00:00
 Reloj de la base después del alta: 2026-12-09T23:35:28.6477910+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [171 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:28.6524260+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:28.6524260+00:00


  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [19 ms]
  Standard Output Messages:
 Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [200 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T23:35:28.8432560+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T23:35:28.8432560+00:00


Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:29.0472100+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:29.0472100+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:29.0472100+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T23:35:29.1617870+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [253 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:29.0472100+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:35:29.0472100+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:35:29.0472100+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T23:35:29.1617870+00:00


  Passed No_borra_un_tramo [20 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_bacheos [1 ms]
  Standard Output Messages:
 DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos


  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]
  Standard Output Messages:
 SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"



Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 3.8843 Seconds
[rc=0]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2b-n58-db-1 Stopping 
 Container guias-g2b-n58-db-1 Stopped 
 Container guias-g2b-n58-db-1 Removing 
 Container guias-g2b-n58-db-1 Removed 
 Volume guias-g2b-n58_datos Removing 
 Network guias-g2b-n58_default Removing 
 Volume guias-g2b-n58_datos Removed 
 Network guias-g2b-n58_default Removed 
[rc=0]
```

#### 10b. Falla provocada 1, otra vez: con la cuenta de administración

```text
2026-12-09T20:36:32-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g2b-n58_datos Creating 
 Network guias-g2b-n58_default Creating 
 Volume guias-g2b-n58_datos Created 
 Network guias-g2b-n58_default Created 
 Container guias-g2b-n58-db-1 Creating 
 Container guias-g2b-n58-db-1 Created 
 Container guias-g2b-n58-db-1 Starting 
 Container guias-g2b-n58-db-1 Started 
 Container guias-g2b-n58-db-1 Waiting 
container guias-g2b-n58-db-1 exited (1)
[rc=1]
2026-12-09T20:42:05-03:00
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-g2b-n58-db-1 Starting 
 Container guias-g2b-n58-db-1 Started 
 Container guias-g2b-n58-db-1 Waiting 
 Container guias-g2b-n58-db-1 Healthy 
 Container guias-g2b-n58-pruebas-run-5c7dc79bd7fe Creating 
 Container guias-g2b-n58-pruebas-run-5c7dc79bd7fe Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 16.84 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-09T23:42:42.2714080+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.2858630+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.2858630+00:00
Reloj de la base después del alta: 2026-12-09T23:42:42.2870740+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.2925930+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.2925930+00:00

Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T23:42:42.3790410+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T23:42:42.3790410+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.3869980+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.3869980+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.3869980+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T23:42:42.3903780+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)

DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [2 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [22 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-09T23:42:42.2714080+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.2858630+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.2858630+00:00
 Reloj de la base después del alta: 2026-12-09T23:42:42.2870740+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [4 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.2925930+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.2925930+00:00


  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [83 ms]
  Error Message:
     la prueba se conecta con una cuenta de administración
Assert.That(superusuario, Is.False)
  Expected: False
  But was:  True

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42


  Standard Output Messages:
 Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [2 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T23:42:42.3790410+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T23:42:42.3790410+00:00


  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [11 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.3869980+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T23:42:42.3869980+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T23:42:42.3869980+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T23:42:42.3903780+00:00


  Failed No_borra_un_tramo [7 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)


  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)


  Failed No_borra_bacheos [1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)


  Failed No_apaga_el_disparador_de_la_fecha_y_del_autor [1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)


SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)

NUnit Adapter 5.0.0.0: Test execution complete
  Failed No_actua_como_la_duenia_de_las_tablas [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)



Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 2.8753 Seconds
[rc=1]
```

#### 10c. Lo que quedó en la base después de los intentos

```text
2026-12-09T20:42:53-03:00
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -c "SELECT (SELECT count(*) FROM \"Tramos\" WHERE \"Codigo\" = 'RN99990070') AS tramo_rn99990070, (SELECT count(*) FROM \"Bacheos\") AS bacheos, (SELECT tgenabled FROM pg_trigger WHERE tgname = 'TR_Tramos_Trazabilidad') AS disparador;"
 tramo_rn99990070 | bacheos | disparador 
------------------+---------+------------
                1 |       1 | O
(1 row)

[rc=0]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g2b-n58-db-1 Stopping 
 Container guias-g2b-n58-db-1 Stopped 
 Container guias-g2b-n58-db-1 Removing 
 Container guias-g2b-n58-db-1 Removed 
 Volume guias-g2b-n58_datos Removing 
 Network guias-g2b-n58_default Removing 
 Volume guias-g2b-n58_datos Removed 
 Network guias-g2b-n58_default Removed 
[rc=0]
```

#### 10d. Lo que quedó encendido

```text
2026-12-09T20:43:04-03:00
$ docker ps -a --filter name=guias-g2b-n58 --format '{{.Names}}'
[rc=0]
$ docker volume ls --filter name=guias-g2b-n58 --format '{{.Name}}'
[rc=0]
2026-12-09T20:43:04-03:00
```

### 11. Falla provocada 1, corrida limpia

La falla 1 de 10b otra vez, sobre una base nueva y con las mismas órdenes, porque en 10b el `up` salió con 1. Esta vez el `up` terminó en `Healthy` y el `run` encontró la base corriendo. Las cinco en rojo son las de 7c y 10b, y la base queda como estaba (10c).

```text
2026-12-10T01:17:30-03:00
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Network guias-rm-n58_default Creating 
 Volume guias-rm-n58_datos Creating 
 Volume guias-rm-n58_datos Created 
 Network guias-rm-n58_default Created 
 Container guias-rm-n58-db-1 Creating 
 Container guias-rm-n58-db-1 Created 
 Container guias-rm-n58-db-1 Starting 
 Container guias-rm-n58-db-1 Started 
 Container guias-rm-n58-db-1 Waiting 
 Container guias-rm-n58-db-1 Healthy 
[rc=0]
$ docker compose --env-file ../../../../pruebas.env logs db 2>&1 | grep -E 'initdb.d|ERROR|FATAL|ready to accept|shut down'
db-1  | 2026-12-10 04:19:24.565 UTC [400] LOG:  database system was shut down at 2026-12-10 04:18:23 UTC
db-1  | 2026-12-10 04:19:24.588 UTC [394] LOG:  database system is ready to accept connections
db-1  | /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
db-1  | waiting for server to shut down....2026-12-10 04:19:44.691 UTC [394] LOG:  received fast shutdown request
db-1  | 2026-12-10 04:20:27.968 UTC [394] LOG:  database system is shut down
db-1  | 2026-12-10 04:20:28.996 UTC [798] LOG:  database system was shut down at 2026-12-10 04:20:27 UTC
db-1  | 2026-12-10 04:20:29.000 UTC [1] LOG:  database system is ready to accept connections
2026-12-10T01:20:29-03:00
$ docker compose --env-file ../../../../pruebas.env run --rm -e "ConnectionStrings__TramosPruebas=Host=db;Port=5432;Database=tramos;Username=postgres;Password=$POSTGRES_PASSWORD" pruebas
 Container guias-rm-n58-db-1 Running 
 Container guias-rm-n58-db-1 Waiting 
 Container guias-rm-n58-db-1 Healthy 
 Container guias-rm-n58-pruebas-run-28efc325dd0c Creating 
 Container guias-rm-n58-pruebas-run-28efc325dd0c Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.9 min).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 4 ms).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [4 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [4 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


Reloj de la base antes del alta:   2026-12-10T04:23:39.9029810+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:39.9162680+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:39.9162680+00:00
Reloj de la base después del alta: 2026-12-10T04:23:40.5900440+00:00

  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [692 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-10T04:23:39.9029810+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:39.9162680+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:39.9162680+00:00
 Reloj de la base después del alta: 2026-12-10T04:23:40.5900440+00:00


INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:40.5962700+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:40.5962700+00:00

Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T04:23:42.0723940+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T04:23:42.0723940+00:00

  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [1 s]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:40.5962700+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:40.5962700+00:00


  Failed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [88 ms]
  Error Message:
     la prueba se conecta con una cuenta de administración
Assert.That(superusuario, Is.False)
  Expected: False
  But was:  True

  Stack Trace:
     at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 42


  Standard Output Messages:
 Cuenta: postgres; superusuario: True; en tramos_aplicacion: True; en tramos_duenio: True
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [260 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T04:23:42.0723940+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T04:23:42.0723940+00:00


Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:42.3341660+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:42.3341660+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:42.3341660+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T04:23:43.5490100+00:00

  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [1 s]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:42.3341660+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T04:23:42.3341660+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T04:23:42.3341660+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T04:23:43.5490100+00:00


DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)

DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)

SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)

NUnit Adapter 5.0.0.0: Test execution complete
  Failed No_borra_un_tramo [24 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)


  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → la base lo aceptó: 1 filas (se deshace)


  Failed No_borra_bacheos [1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 DELETE FROM "Bacheos" → la base lo aceptó: 1 filas (se deshace)


  Failed No_apaga_el_disparador_de_la_fecha_y_del_autor [339 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → la base lo aceptó: -1 filas (se deshace)


  Failed No_actua_como_la_duenia_de_las_tablas [1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Npgsql.PostgresException>
  But was:  null

  Stack Trace:
     at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 36
   at System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[TStateMachine](TStateMachine& stateMachine)
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(String orden)
   at InvokeStub_LoQueLaCuentaDeLaAppNoPuedeTests.La_base_rechaza_con_42501(Object, Span`1)


  Standard Output Messages:
 SET ROLE tramos_duenio → la base lo aceptó: -1 filas (se deshace)



Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
 Total time: 9.8903 Seconds
[rc=1]
2026-12-10T01:24:33-03:00
$ docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos -c "SELECT (SELECT count(*) FROM \"Tramos\" WHERE \"Codigo\" = 'RN99990070') AS tramo_rn99990070, (SELECT count(*) FROM \"Bacheos\") AS bacheos, (SELECT tgenabled FROM pg_trigger WHERE tgname = 'TR_Tramos_Trazabilidad') AS disparador;"
 tramo_rn99990070 | bacheos | disparador 
------------------+---------+------------
                1 |       1 | O
(1 row)

[rc=0]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-rm-n58-db-1 Stopping 
 Container guias-rm-n58-db-1 Stopped 
 Container guias-rm-n58-db-1 Removing 
 Container guias-rm-n58-db-1 Removed 
 Volume guias-rm-n58_datos Removing 
 Network guias-rm-n58_default Removing 
 Volume guias-rm-n58_datos Removed 
 Network guias-rm-n58_default Removed 
[rc=0]
2026-12-10T01:25:17-03:00
$ docker ps -a --filter name=guias-rm-n58 --format '{{.Names}}'
[rc=0]
$ docker volume ls --filter name=guias-rm-n58 --format '{{.Name}}'
[rc=0]
2026-12-10T01:25:17-03:00
```

### 12. Falta una clave, y las pruebas con el motivo nuevo de `[Explicit]`

El 2026-12-10, de 06:17:54 a 06:21:23, con las mismas imágenes, desde esta carpeta. En la computadora donde corrió, cada orden de Compose llevó además un nombre de proyecto propio (por eso los nombres empiezan con `guias-g58-n58`; el nombre real llevaba además el número de la corrida, que aquí se quita) y un segundo archivo con límites de CPU y memoria, más paciencia para el arranque de la base y una caché de NuGet fuera del repositorio; sus líneas no se muestran. Las claves, inventadas para la corrida, en archivos fuera del repositorio.

**12a. Falta una clave.** El archivo de variables tiene `POSTGRES_PASSWORD` y `TRAMOS_DUENIO_CLAVE`, y no `TRAMOS_APP_CLAVE`. Compose sale con 1 antes de crear la red, el volumen o un contenedor, y el mensaje es el que escribe `compose.yaml` después de `:?`. `TRAMOS_APP_CLAVE` aparece dos veces en `compose.yaml` (la base y la cadena de conexión de las pruebas), y Compose avisa por las dos.

```text
2026-12-10T06:17:54-03:00
### A. Falta una clave: el archivo de variables sin TRAMOS_APP_CLAVE
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
error while interpolating services.db.environment.TRAMOS_APP_CLAVE: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.pruebas.environment.ConnectionStrings__TramosPruebas: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
[rc=1]
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
error while interpolating services.db.environment.TRAMOS_APP_CLAVE: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.pruebas.environment.ConnectionStrings__TramosPruebas: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
[rc=1]
contenedores y volúmenes del proyecto: 0 y 0
2026-12-10T06:17:54-03:00
```

**12b. Con las tres claves.** La corrida del paso 5, con el código de hoy: el motivo de `[Explicit]` cambió, y la variante opcional se saltea con el texto nuevo. Las cuatro líneas `warning NU1902` de la restauración son nuevas: avisan de una vulnerabilidad moderada conocida en dos paquetes de Identity 10.0.12 que trae EJ-N3.15; no cambian el resultado.

```text
### B. Con las tres claves: la base, las pruebas y abajo
$ docker compose --env-file ../../../../pruebas.env up -d --wait db
 Volume guias-g58-n58_datos Creating 
 Network guias-g58-n58_default Creating 
 Volume guias-g58-n58_datos Created 
 Network guias-g58-n58_default Created 
 Container guias-g58-n58-db-1 Creating 
 Container guias-g58-n58-db-1 Created 
 Container guias-g58-n58-db-1 Starting 
 Container guias-g58-n58-db-1 Started 
 Container guias-g58-n58-db-1 Waiting 
 Container guias-g58-n58-db-1 Healthy 
[rc=0]
$ docker compose --env-file ../../../../pruebas.env run --rm pruebas
 Container guias-g58-n58-db-1 Running 
 Container guias-g58-n58-db-1 Waiting 
 Container guias-g58-n58-db-1 Healthy 
 Container guias-g58-n58-pruebas-run-7a1d545990d5 Creating 
 Container guias-g58-n58-pruebas-run-7a1d545990d5 Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 1.43 sec).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/EJ-N5.8-PostGIS-Cuenta-App.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 11 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 0.9 ms).
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
  Error Message:
   OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.
  Standard Output Messages:
 OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba y pide acceso a Docker.

SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-10T09:20:25.2475450+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.2625810+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.2625810+00:00
Reloj de la base después del alta: 2026-12-10T09:20:25.4129550+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.4248130+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.4248130+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T09:20:25.6952050+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T09:20:25.6952050+00:00

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Standard Output Messages:
 SaveChangesAsync del bacheo: 1 fila
 En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
 Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado


  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [176 ms]
  Standard Output Messages:
 Reloj de la base antes del alta:   2026-12-10T09:20:25.2475450+00:00
 RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.2625810+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.2625810+00:00
 Reloj de la base después del alta: 2026-12-10T09:20:25.4129550+00:00


  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [260 ms]
  Standard Output Messages:
 INSERT con FechaDeAlta = 2000-01-01: 1 fila
 RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.4248130+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.4248130+00:00


  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [10 ms]
  Standard Output Messages:
 Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
 PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0


  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [268 ms]
  Standard Output Messages:
 RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-10T09:20:25.6952050+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-10T09:20:25.6952050+00:00


Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.9651150+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.9651150+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.9651150+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T09:20:26.2265390+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [906 ms]
  Standard Output Messages:
 Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.9651150+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-10T09:20:25.9651150+00:00
 UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
 Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-10T09:20:25.9651150+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-10T09:20:26.2265390+00:00


  Passed No_borra_un_tramo [22 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_bacheos [1 ms]
  Standard Output Messages:
 DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos


  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]
  Standard Output Messages:
 SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"



Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 4.7751 Seconds
[rc=0]
$ docker compose --env-file ../../../../pruebas.env down -v
 Container guias-g58-n58-db-1 Stopping 
 Container guias-g58-n58-db-1 Stopped 
 Container guias-g58-n58-db-1 Removing 
 Container guias-g58-n58-db-1 Removed 
 Volume guias-g58-n58_datos Removing 
 Network guias-g58-n58_default Removing 
 Volume guias-g58-n58_datos Removed 
 Network guias-g58-n58_default Removed 
[rc=0]
contenedores y volúmenes del proyecto: 0 y 0
2026-12-10T06:21:23-03:00
```
