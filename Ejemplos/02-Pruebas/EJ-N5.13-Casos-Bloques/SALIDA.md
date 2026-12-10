# EJ-N5.13 · Salida

Los casos de los Bloques 1 y 2 contra PostGIS real, con la cuenta de cada vía: primero en rojo, sobre una base sin las reglas (`pruebas/sin-las-reglas.sql`), y después en verde, sobre la base como la deja EJ-N9.5. Cada corrida, sobre una base nueva.

## Qué se corrió

- **Fecha:** 2026-12-09, hora de Argentina (los registros de la base van en UTC, tres horas más). La corrida en rojo, de 15:06:05 a 15:06:34; la corrida en verde, de 15:06:34 a 15:07:09.
- **Imágenes:** `postgis/postgis:18-3.7` (digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`; la base dice PostgreSQL 18.7, PostGIS 3.7.0) y `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`). Docker 29.10.1, Compose v5.8.1.
- **Paquetes:** los del `Directory.Packages.props` de la raíz (NUnit 4.3.2, NUnit3TestAdapter 5.0.0, Microsoft.NET.Test.Sdk 17.14.0; Npgsql llega con el proveedor de EF Core de EJ-N3.15). Ninguno nuevo.
- **La base** es la de EJ-N9.5, armada con los archivos de EJ-N5.8, EJ-N9.4, EJ-N2.12 y EJ-N9.5 por su ruta: el registro muestra los pasos 20 a 70.
- **Las órdenes** se escriben como las corre el lector, desde esta carpeta, con las claves en `../../../../pruebas-bloques.env`. En la computadora donde corrió, cada orden de Compose llevó además `-p guias-g2b-bloques` (por eso los contenedores, la red y el volumen se llaman `guias-g2b-bloques-…`) y un segundo archivo, fuera del repositorio, con límites de CPU y memoria, una caché de NuGet y más margen para el arranque de la base (`PGCTLTIMEOUT=600` y `start_period` de 600 s). Con la computadora cargada, dos arranques anteriores no llegaron a `Healthy`: en uno, el apagado del servidor temporal del inicio pasó de 60 s (`pg_ctl: server does not shut down`); en el otro, la base no terminó en la ventana de 230 s del healthcheck. En las dos corridas de esta salida llegó en 11 y 12 s. Dos órdenes no van así. El registro de la base del paso 1 se leyó con `docker logs guias-g2b-bloques-db-1`, el nombre del contenedor en esa computadora; el lector lo lee con `docker compose --env-file ../../../../pruebas-bloques.env logs db 2>&1 | grep -E '…'`, y Compose antepone `db-1  | ` a cada línea (así sale en la salida de EJ-N5.8, paso 7b). Y la consulta del paso 7 quedó registrada recortada en esta corrida; la orden entera, la del paso 7 de abajo, se corrió el 2026-12-10 de 01:11 a 01:17, con los pasos 5 a 8 sobre una base nueva: 19 de 19 en verde y la misma tabla, fila por fila.
- **El 2026-12-10** se cambió el código de la baja de `LaCuentaDeConsultaTests` (de `RN99980110` a `RN99980510`) y se repitió la corrida en verde: 19 de 19. Está al final, en su propia sección.
- **Las claves:** inventadas para la corrida, en un archivo fuera del repositorio; no aparecen en la salida.
- **Las líneas `$`** muestran cada orden; `[rc=…]` es su código de salida; las líneas con fecha y hora marcan cuándo terminó cada paso.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | la base desde cero (`up -d --wait db`) | 0 | `Healthy`; pasos 20 a 70 |
| 2 | **la falla:** `sin-las-reglas.sql`, con la cuenta de administración | 0 | permisos para todos, el técnico en el rol de la dueña y en el de la aplicación, la regla de la provincia apagada, sin el índice del código, la capa como la tabla |
| 3 | **las pruebas, sin las reglas** | **1** | **19 de 19 en rojo**, cada una por lo que mira: la base acepta lo que tenía que rechazar (16), la capa muestra la baja y no marca el incompleto, y la corrección del técnico queda a nombre de `ana.carga` |
| 4 | abajo, con el volumen | 0 | contenedor, volumen y red borrados |
| 5 | la base desde cero, otra vez | 0 | `Healthy`; PostgreSQL 18.7, PostGIS 3.7.0 |
| 6 | **las pruebas, con las reglas** | 0 | **19 de 19 en verde**: 42501 (11), 23514 (3), 23505 (2), la capa sin la baja y con el incompleto marcado, la corrección firmada `tramos_tecnico` |
| 7 | lo que quedó en la base | 0 | seis tramos: dos con línea, la que guardó el técnico; la baja, con la fila en la tabla; el tramo sin código, firmado `tramos_tecnico` |
| 8 | abajo, con el volumen | 0 | nada encendido |

## Lo que sirve a quien escribe

- **Cada prueba se vio en rojo, y por su motivo.** Sin las reglas, ninguna prueba falla por un error de la base: todas fallan porque la base acepta (`la base lo aceptó: 1 filas (se deshace)`) o porque la capa muestra lo que no debe (`→ 1` donde va `→ 0`; `→ False` donde va `→ True`).
- **Un rojo por el motivo equivocado no cuenta.** En una primera corrida en rojo (15:02, que no está en esta salida), tres pruebas fallaron por otra cosa: dos altas del técnico, por `23502` (el autor quedó vacío, porque el técnico estaba en el rol de la aplicación y no mandaba autor), y la de apagar la regla, por `42704` (la falla había borrado el disparador). Se corrigió la prueba (el alta del técnico manda el autor que pondría el formulario de QGIS; la base lo reemplaza) y la falla (apaga el disparador, no lo borra), y se volvió a correr desde cero.
- **La cuenta del técnico no borra ni da de baja** (`42501: permission denied for table Tramos`), **ni apaga la regla** (`42501: must be owner of table Tramos`): para eso habría que ser la dueña de las tablas, y la falla provocada lo muestra (con el técnico en el rol de la dueña, la base acepta el `DISABLE TRIGGER`).
- **QGIS y la aplicación conviven.** La línea que corrige el técnico queda firmada `tramos_tecnico`, aunque el alta siga siendo de `ana.carga`. La aplicación no la puede pisar: su cuenta no tiene permiso sobre la columna `Geometria` (`42501`), y la línea sigue siendo la del técnico.
- **La regla de la provincia no mira quién escribe.** La línea que sale del límite se rechaza igual desde QGIS y desde la aplicación: `23514: el tramo RN99990030 queda fuera de la provincia`, o `el tramo (sin código) …` cuando QGIS dibuja un tramo sin código.
- **El código repetido.** Desde la aplicación lo frena el caso de uso del alta, antes de la base. QGIS no pasa por la aplicación: lo frena el índice único (`23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"`).
- **La consulta.** La cuenta de consulta lee la tabla entera, con la baja (`→ 1`), y la capa publicada no la muestra (`→ 0`). Lo que no aparece en el mapa no se borró: sigue en la tabla.
- **Las pruebas no limpian.** Ni la aplicación ni el técnico borran: cada corrida usa una base nueva, y `down -v` la tira.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió.

### Corrida en rojo: la base sin las reglas (pasos 1 a 4)

```text
2026-12-09T15:06:05-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
 Volume guias-g2b-bloques_datos Creating 
 Network guias-g2b-bloques_default Creating 
 Volume guias-g2b-bloques_datos Created 
 Network guias-g2b-bloques_default Created 
 Container guias-g2b-bloques-db-1 Creating 
 Container guias-g2b-bloques-db-1 Created 
 Container guias-g2b-bloques-db-1 Starting 
 Container guias-g2b-bloques-db-1 Started 
 Container guias-g2b-bloques-db-1 Waiting 
 Container guias-g2b-bloques-db-1 Healthy 
[rc=0]
2026-12-09T15:06:16-03:00
$ docker logs guias-g2b-bloques-db-1 2>&1 | grep -E 'initdb.d|ERROR|FATAL|ready to accept|shut down'
2026-12-09 18:06:10.977 UTC [65] LOG:  database system was shut down at 2026-12-09 18:06:09 UTC
2026-12-09 18:06:10.980 UTC [59] LOG:  database system is ready to accept connections
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/40-cuentas-qgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/60-tramos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/70-capa-y-reglas.sh
waiting for server to shut down....2026-12-09 18:06:14.011 UTC [59] LOG:  received fast shutdown request
2026-12-09 18:06:16.009 UTC [59] LOG:  database system is shut down
2026-12-09 18:06:16.041 UTC [135] LOG:  database system was shut down at 2026-12-09 18:06:15 UTC
2026-12-09 18:06:16.045 UTC [1] LOG:  database system is ready to accept connections
$ docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -f /pruebas/sin-las-reglas.sql
BEGIN
GRANT
GRANT ROLE
GRANT ROLE
ALTER TABLE
DROP INDEX
CREATE VIEW
COMMIT
la base quedó sin las reglas: las pruebas tienen que dar rojo
[rc=0]
2026-12-09T15:06:16-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas
 Container guias-g2b-bloques-db-1 Running 
 Container guias-g2b-bloques-db-1 Waiting 
 Container guias-g2b-bloques-db-1 Healthy 
 Container guias-g2b-bloques-pruebas-run-e82809cfa6db Creating 
 Container guias-g2b-bloques-pruebas-run-e82809cfa6db Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.13.Tramos.Bloques.Tests -> /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → la base lo aceptó: 1 filas (se deshace)

UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → la base lo aceptó: 1 filas (se deshace)

SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → False

SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980110' → 1
SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980110' → 1

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → la base lo aceptó: 1 filas (se deshace)

UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980110' → la base lo aceptó: 1 filas (se deshace)

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → la base lo aceptó: 1 filas (se deshace)

UPDATE "Bacheos" SET "Estado" = 1 → la base lo aceptó: 0 filas (se deshace)

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)

  Failed QGIS_no_da_de_alta_un_codigo_que_ya_existe [145 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.UniqueViolation))
  Expected: "23505"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.ElCodigoRepetidoTests.La_base_rechaza_con_23505(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/ElCodigoRepetidoTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.ElCodigoRepetidoTests.La_base_rechaza_con_23505(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/ElCodigoRepetidoTests.cs:line 21


  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → la base lo aceptó: 1 filas (se deshace)


  Failed QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro [7 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.UniqueViolation))
  Expected: "23505"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.ElCodigoRepetidoTests.La_base_rechaza_con_23505(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/ElCodigoRepetidoTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.ElCodigoRepetidoTests.La_base_rechaza_con_23505(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/ElCodigoRepetidoTests.cs:line 21


  Standard Output Messages:
 UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → la base lo aceptó: 1 filas (se deshace)


  Failed La_capa_marca_el_tramo_al_que_le_falta_un_dato [17 ms]
  Error Message:
     el tramo sin código ni ruta no sale como incompleto
Assert.That(incompleto, Is.True)
  Expected: True
  But was:  False

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.La_capa_marca_el_tramo_al_que_le_falta_un_dato() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 64
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.La_capa_marca_el_tramo_al_que_le_falta_un_dato() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 64


  Standard Output Messages:
 SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → False


  Failed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [6 ms]
  Error Message:
     la capa publicada muestra un tramo dado de baja
Assert.That(enLaCapa, Is.EqualTo(0))
  Expected: 0
  But was:  1

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.La_capa_publicada_no_muestra_la_baja_y_la_tabla_si() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 53
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.<>c__DisplayClass5_0.<La_capa_publicada_no_muestra_la_baja_y_la_tabla_si>b__0() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 55
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.La_capa_publicada_no_muestra_la_baja_y_la_tabla_si() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 53


  Standard Output Messages:
 SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980110' → 1
 SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980110' → 1


  Failed No_da_de_alta_un_tramo [2 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44


  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → la base lo aceptó: 1 filas (se deshace)


  Failed No_deshace_una_baja [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44


  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980110' → la base lo aceptó: 1 filas (se deshace)


  Failed No_borra_un_tramo [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44


  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → la base lo aceptó: 1 filas (se deshace)


  Failed No_cambia_un_bacheo [< 1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeConsultaTests.No_escribe_la_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeConsultaTests.cs:line 44


  Standard Output Messages:
 UPDATE "Bacheos" SET "Estado" = 1 → la base lo aceptó: 0 filas (se deshace)


  Failed No_borra_un_tramo [2 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)


UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)

UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)

UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)

INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → la base lo aceptó: -1 filas (se deshace)

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → la base lo aceptó: 1 filas (se deshace)

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → la base lo aceptó: 1 filas (se deshace)

INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → la base lo aceptó: 1 filas (se deshace)

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → la base lo aceptó: 1 filas (se deshace)
SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)

  Failed No_da_de_baja [2 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)


  Failed No_cambia_la_superficie [2 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)


  Failed No_firma_por_otro [3 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)


  Failed No_carga_bacheos [2 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → la base lo aceptó: 1 filas (se deshace)


  Failed No_apaga_la_regla_de_la_provincia [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaCuentaDeTecnicoTests.La_base_rechaza_con_42501(String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaCuentaDeTecnicoTests.cs:line 33


  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → la base lo aceptó: -1 filas (se deshace)


  Failed QGIS_no_mueve_una_linea_afuera [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.CheckViolation))
  Expected: "23514"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21


  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → la base lo aceptó: 1 filas (se deshace)


  Failed QGIS_no_dibuja_un_tramo_afuera [1 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.CheckViolation))
  Expected: "23514"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21


  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → la base lo aceptó: 1 filas (se deshace)


  Failed La_aplicacion_no_da_de_alta_un_tramo_afuera [11 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.CheckViolation))
  Expected: "23514"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.LaReglaDeLaProvinciaTests.La_base_rechaza_con_23514(String cuenta, String orden) in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/LaReglaDeLaProvinciaTests.cs:line 21


  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → la base lo aceptó: 1 filas (se deshace)


  Failed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [4 ms]
  Error Message:
     Assert.That(error?.SqlState, Is.EqualTo(PostgresErrorCodes.InsufficientPrivilege))
  Expected: "42501"
  But was:  null

  Stack Trace:
     at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 47
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.<>c__DisplayClass5_0.<La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS>b__0() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 49
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 47


  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → la base lo aceptó: 1 filas (se deshace)
 SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)


SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga

NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [4 ms]
  Error Message:
     la base no firma la corrección con la cuenta del técnico
Assert.That(modificacion, Is.EqualTo("tramos_tecnico"))
  Expected string length 14 but was 9. Strings differ at index 0.
  Expected: "tramos_tecnico"
  But was:  "ana.carga"
  -----------^

  Stack Trace:
     at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 34
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.<>c__DisplayClass4_0.<La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico>b__0() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 37
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.Bloques.Tests.QgisYLaAplicacionConvivenTests.La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico() in /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/QgisYLaAplicacionConvivenTests.cs:line 34


  Standard Output Messages:
 SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
 SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga



Test Run Failed.
Total tests: 19
     Failed: 19
 Total time: 1.8249 Seconds
[rc=1]
2026-12-09T15:06:30-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env down -v
 Container guias-g2b-bloques-db-1 Stopping 
 Container guias-g2b-bloques-db-1 Stopped 
 Container guias-g2b-bloques-db-1 Removing 
 Container guias-g2b-bloques-db-1 Removed 
 Volume guias-g2b-bloques_datos Removing 
 Network guias-g2b-bloques_default Removing 
 Volume guias-g2b-bloques_datos Removed 
 Network guias-g2b-bloques_default Removed 
[rc=0]
2026-12-09T15:06:34-03:00
```

### Corrida en verde: la base de EJ-N9.5 (pasos 5 a 8)

```text
2026-12-09T15:06:34-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
 Volume guias-g2b-bloques_datos Creating 
 Network guias-g2b-bloques_default Creating 
 Volume guias-g2b-bloques_datos Created 
 Network guias-g2b-bloques_default Created 
 Container guias-g2b-bloques-db-1 Creating 
 Container guias-g2b-bloques-db-1 Created 
 Container guias-g2b-bloques-db-1 Starting 
 Container guias-g2b-bloques-db-1 Started 
 Container guias-g2b-bloques-db-1 Waiting 
 Container guias-g2b-bloques-db-1 Healthy 
[rc=0]
2026-12-09T15:06:46-03:00
$ docker logs guias-g2b-bloques-db-1 2>&1 | grep -E 'initdb.d|ERROR|FATAL|ready to accept|shut down'
2026-12-09 18:06:42.734 UTC [76] LOG:  database system was shut down at 2026-12-09 18:06:39 UTC
2026-12-09 18:06:42.737 UTC [64] LOG:  database system is ready to accept connections
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/40-cuentas-qgis.sh
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/60-tramos.sql
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/70-capa-y-reglas.sh
waiting for server to shut down....2026-12-09 18:06:44.251 UTC [64] LOG:  received fast shutdown request
2026-12-09 18:06:45.896 UTC [64] LOG:  database system is shut down
2026-12-09 18:06:46.008 UTC [134] LOG:  database system was shut down at 2026-12-09 18:06:45 UTC
2026-12-09 18:06:46.011 UTC [1] LOG:  database system is ready to accept connections
$ docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -Atc "select current_setting('server_version'), postgis_lib_version()"
18.7 (Debian 18.7-1.pgdg13+5)|3.7.0
[rc=0]
2026-12-09T15:06:46-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas
 Container guias-g2b-bloques-db-1 Running 
 Container guias-g2b-bloques-db-1 Waiting 
 Container guias-g2b-bloques-db-1 Healthy 
 Container guias-g2b-bloques-pruebas-run-6563236a7d62 Creating 
 Container guias-g2b-bloques-pruebas-run-6563236a7d62 Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.13.Tramos.Bloques.Tests -> /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"

UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"

  Passed QGIS_no_da_de_alta_un_codigo_que_ya_existe [193 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"


  Passed QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro [3 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"


SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → True

SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980110' → 0
SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980110' → 1

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980110' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → SqlState 42501: permission denied for table Tramos

UPDATE "Bacheos" SET "Estado" = 1 → SqlState 42501: permission denied for table Bacheos

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

  Passed La_capa_marca_el_tramo_al_que_le_falta_un_dato [12 ms]
  Standard Output Messages:
 SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → True


  Passed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [6 ms]
  Standard Output Messages:
 SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980110' → 0
 SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980110' → 1


  Passed No_da_de_alta_un_tramo [1 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → SqlState 42501: permission denied for table Tramos


  Passed No_deshace_una_baja [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980110' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_un_tramo [< 1 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → SqlState 42501: permission denied for table Tramos


  Passed No_cambia_un_bacheo [< 1 ms]
  Standard Output Messages:
 UPDATE "Bacheos" SET "Estado" = 1 → SqlState 42501: permission denied for table Bacheos


  Passed No_borra_un_tramo [2 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_da_de_baja [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_cambia_la_superficie [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia

INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)

SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico

NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_firma_por_otro [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_carga_bacheos [< 1 ms]
  Standard Output Messages:
 INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_la_regla_de_la_provincia [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos


  Passed QGIS_no_mueve_una_linea_afuera [1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia


  Passed QGIS_no_dibuja_un_tramo_afuera [< 1 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia


  Passed La_aplicacion_no_da_de_alta_un_tramo_afuera [12 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia


  Passed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [6 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
 SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)


  Passed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [1 ms]
  Standard Output Messages:
 SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
 SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico



Test Run Successful.
Total tests: 19
     Passed: 19
 Total time: 2.1234 Seconds
[rc=0]
2026-12-09T15:07:03-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -c "SELECT coalesce(\"Codigo\", '(sin código)') AS codigo, \"DadoDeBaja\" AS baja, \"AutorDelAlta\" AS alta_por, \"AutorDeLaModificacion\" AS modificado_por, ST_AsText(\"Geometria\") AS linea FROM \"Tramos\" ORDER BY \"Codigo\" NULLS LAST;"
    codigo    | baja |    alta_por    | modificado_por |                 linea                  
--------------+------+----------------+----------------+----------------------------------------
 RN99980110   | t    | ana.carga      | beto.carga     | 
 RN99990020   | f    | ana.carga      | ana.carga      | 
 RN99990030   | f    | beto.carga     | beto.carga     | 
 RN99990210   | f    | ana.carga      | ana.carga      | 
 RN99990310   | f    | ana.carga      | tramos_tecnico | LINESTRING(-58.45 -34.5,-58.42 -34.55)
 (sin código) | f    | tramos_tecnico | tramos_tecnico | LINESTRING(-58.45 -34.5,-58.42 -34.55)
(6 rows)

[rc=0]
$ docker compose --env-file ../../../../pruebas-bloques.env down -v
 Container guias-g2b-bloques-db-1 Stopping 
 Container guias-g2b-bloques-db-1 Stopped 
 Container guias-g2b-bloques-db-1 Removing 
 Container guias-g2b-bloques-db-1 Removed 
 Volume guias-g2b-bloques_datos Removing 
 Network guias-g2b-bloques_default Removing 
 Volume guias-g2b-bloques_datos Removed 
 Network guias-g2b-bloques_default Removed 
[rc=0]
2026-12-09T15:07:09-03:00
```

### Corrida en verde del 2026-12-10: la baja con el código `RN99980510` (pasos 5 a 8)

La prueba de la cuenta de consulta daba de alta la baja con `RN99980110`, y ese código está en el conjunto de ejemplo con que ID-1 siembra el sistema (el de EJ-N4.20 siembra de `RN99980010` a `RN99980210`). Contra esa base, la preparación de `LaCuentaDeConsultaTests` fallaba con «Ya existe un tramo con el código RN99980110» y sus seis pruebas no corrían. Ahora usa `RN99980510`, que no está en ningún conjunto de ejemplo del repositorio. Las dos corridas de arriba son con el código anterior. Ésta repite los pasos 5 a 8 sobre una base nueva, el 2026-12-10 de 04:56 a 05:00 (hora de Argentina), con las mismas imágenes, el nombre de proyecto `guias-g2-bloques` y sin el segundo archivo de límites. La base tardó en llegar a `Healthy` (3 min 19 s) porque la computadora estaba compilando otra cosa. Resultado: **19 de 19 en verde**, `rc=0`, y la misma tabla del paso 7 con `RN99980510` en lugar de `RN99980110`.

```text
2026-12-10T04:56:12-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env up -d --wait db
 Network guias-g2-bloques_default Creating 
 Volume guias-g2-bloques_datos Creating 
 Volume guias-g2-bloques_datos Created 
 Network guias-g2-bloques_default Created 
 Container guias-g2-bloques-db-1 Creating 
 Container guias-g2-bloques-db-1 Created 
 Container guias-g2-bloques-db-1 Starting 
 Container guias-g2-bloques-db-1 Started 
 Container guias-g2-bloques-db-1 Waiting 
 Container guias-g2-bloques-db-1 Healthy 
[rc=0]
2026-12-10T04:59:31-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env logs db 2>&1 | grep -E 'initdb.d|ERROR|FATAL|ready to accept|shut down'
db-1  | 2026-12-10 07:58:19.947 UTC [473] LOG:  database system was shut down at 2026-12-10 07:57:06 UTC
db-1  | 2026-12-10 07:58:19.965 UTC [467] LOG:  database system is ready to accept connections
db-1  | /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/20-cuentas.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/30-esquema.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/40-cuentas-qgis.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/60-tramos.sql
db-1  | /usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/70-capa-y-reglas.sh
db-1  | waiting for server to shut down....2026-12-10 07:58:31.647 UTC [467] LOG:  received fast shutdown request
db-1  | 2026-12-10 07:59:30.431 UTC [467] LOG:  database system is shut down
db-1  | 2026-12-10 07:59:30.587 UTC [910] LOG:  database system was shut down at 2026-12-10 07:59:30 UTC
db-1  | 2026-12-10 07:59:30.592 UTC [1] LOG:  database system is ready to accept connections
$ docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -Atc "select current_setting('server_version'), postgis_lib_version()"
18.7 (Debian 18.7-1.pgdg13+5)|3.7.0
[rc=0]
2026-12-10T04:59:31-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env run --rm pruebas
 Container guias-g2-bloques-db-1 Running 
 Container guias-g2-bloques-db-1 Waiting 
 Container guias-g2-bloques-db-1 Healthy 
 Container guias-g2-bloques-pruebas-run-1acdeadf5492 Creating 
 Container guias-g2-bloques-pruebas-run-1acdeadf5492 Created 
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 53 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 57 ms).
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 6.93 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj (in 7.15 sec).
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.13.Tramos.Bloques.Tests -> /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"

UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"

  Passed QGIS_no_da_de_alta_un_codigo_que_ya_existe [128 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"


  Passed QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro [2 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"


SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → True

SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980510' → 0
SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980510' → 1

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980510' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → SqlState 42501: permission denied for table Tramos

UPDATE "Bacheos" SET "Estado" = 1 → SqlState 42501: permission denied for table Bacheos

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

  Passed La_capa_marca_el_tramo_al_que_le_falta_un_dato [20 ms]
  Standard Output Messages:
 SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → True


  Passed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [6 ms]
  Standard Output Messages:
 SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980510' → 0
 SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980510' → 1


  Passed No_da_de_alta_un_tramo [1 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → SqlState 42501: permission denied for table Tramos


  Passed No_deshace_una_baja [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980510' → SqlState 42501: permission denied for table Tramos


  Passed No_borra_un_tramo [< 1 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → SqlState 42501: permission denied for table Tramos


  Passed No_cambia_un_bacheo [< 1 ms]
  Standard Output Messages:
 UPDATE "Bacheos" SET "Estado" = 1 → SqlState 42501: permission denied for table Bacheos


  Passed No_borra_un_tramo [1 ms]
  Standard Output Messages:
 DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_da_de_baja [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_cambia_la_superficie [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos

INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia

INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia

INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia

UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)

SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico

NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_firma_por_otro [< 1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos


  Passed No_carga_bacheos [< 1 ms]
  Standard Output Messages:
 INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos


  Passed No_apaga_la_regla_de_la_provincia [< 1 ms]
  Standard Output Messages:
 ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos


  Passed QGIS_no_mueve_una_linea_afuera [1 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia


  Passed QGIS_no_dibuja_un_tramo_afuera [< 1 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia


  Passed La_aplicacion_no_da_de_alta_un_tramo_afuera [10 ms]
  Standard Output Messages:
 INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia


  Passed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [4 ms]
  Standard Output Messages:
 UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
 SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)


  Passed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [1 ms]
  Standard Output Messages:
 SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
 SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico



Test Run Successful.
Total tests: 19
     Passed: 19
 Total time: 3.8291 Seconds
[rc=0]
2026-12-10T05:00:22-03:00
$ docker compose --env-file ../../../../pruebas-bloques.env exec -T db psql -U postgres -d tramos -c "SELECT coalesce(\"Codigo\", '(sin código)') AS codigo, \"DadoDeBaja\" AS baja, \"AutorDelAlta\" AS alta_por, \"AutorDeLaModificacion\" AS modificado_por, ST_AsText(\"Geometria\") AS linea FROM \"Tramos\" ORDER BY \"Codigo\" NULLS LAST;"
    codigo    | baja |    alta_por    | modificado_por |                 linea                  
--------------+------+----------------+----------------+----------------------------------------
 RN99980510   | t    | ana.carga      | beto.carga     | 
 RN99990020   | f    | ana.carga      | ana.carga      | 
 RN99990030   | f    | beto.carga     | beto.carga     | 
 RN99990210   | f    | ana.carga      | ana.carga      | 
 RN99990310   | f    | ana.carga      | tramos_tecnico | LINESTRING(-58.45 -34.5,-58.42 -34.55)
 (sin código) | f    | tramos_tecnico | tramos_tecnico | LINESTRING(-58.45 -34.5,-58.42 -34.55)
(6 rows)

[rc=0]
$ docker compose --env-file ../../../../pruebas-bloques.env down -v
 Container guias-g2-bloques-db-1 Stopping 
 Container guias-g2-bloques-db-1 Stopped 
 Container guias-g2-bloques-db-1 Removing 
 Container guias-g2-bloques-db-1 Removed 
 Volume guias-g2-bloques_datos Removing 
 Network guias-g2-bloques_default Removing 
 Volume guias-g2-bloques_datos Removed 
 Network guias-g2-bloques_default Removed 
[rc=0]
2026-12-10T05:00:30-03:00
```
