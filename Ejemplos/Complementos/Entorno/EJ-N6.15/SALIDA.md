# EJ-N6.15 · SALIDA

Corrida del 2026-12-09, en el equipo, con Docker Engine 29.10.1 y Docker Compose v5.8.1. Las dos corridas usan el mismo `ci.sh` y las mismas imágenes:

| Imagen | Etiqueta | Digest |
| --- | --- | --- |
| PostgreSQL con PostGIS | `postgis/postgis:18-3.7` | `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` |
| SDK de .NET | `mcr.microsoft.com/dotnet/sdk:10.0.403` | `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` |

La base dice de sí misma, en la salida de las pruebas: PostgreSQL 18.7 y PostGIS 3.7.0.

Lo que se prueba: las pruebas de EJ-N5.8 (guía 2, U-N5.4) sobre el código de EJ-N3.15, en la revisión `8c097dc` del repositorio.

La corrida en GitHub Actions (`ci.yml` en `.github/workflows/`, la pestaña Actions y el PR) se captura con la publicación del repositorio.

Repetición del 2026-12-09, 20:42 a 20:52, en un clon del repositorio (revisión `a9d26fc`, con el código de EJ-N5.8 y EJ-N3.15 igual al de `8c097dc`), con el `ci.sh` de hoy y las órdenes de git de §2: mismo resultado. Verde: 10 de 10, `CI: VERDE` y 0. Rojo: las mismas 7 de 10 en rojo, `CI: ROJO en el paso 4 (pruebas)` y 4. El `ci.sh` de hoy sólo cambia la línea que sale cuando falta la carpeta de las pruebas (ahora con 66), que en estas corridas no se ejecuta; las salidas de §1 y §2 son las de la primera corrida.

## 1. Verde: sin cambios

Desde la raíz del repositorio:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

Salida completa (el último renglón es el código de salida):

```text

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Volume guias-ci_datos Creating 
 Network guias-ci_default Creating 
 Volume guias-ci_datos Created 
 Network guias-ci_default Created 
 Container guias-ci-db-1 Creating 
 Container guias-ci-db-1 Created 
 Container guias-ci-db-1 Starting 
 Container guias-ci-db-1 Started 
 Container guias-ci-db-1 Waiting 
 Container guias-ci-db-1 Healthy 
 Container guias-ci-db-1 Running 
 Container guias-ci-db-1 Waiting 
 Container guias-ci-db-1 Healthy 
 Container guias-ci-pruebas-run-64cde3c6863c Creating 
 Container guias-ci-pruebas-run-64cde3c6863c Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 12.25 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 6 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).

==> 3. Compilar
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.60

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [9 ms]
SaveChangesAsync del bacheo: 1 fila
En la base: tramo RN99990020, km 3.250, 1.80 m², estado 1 (Detectado)
Columnas de Bacheos: Id, TramoId, ProgresivaKm, AreaM2, Estado

Reloj de la base antes del alta:   2026-12-09T15:24:01.7281580+00:00
RN99990030 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T15:24:01.7429180+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T15:24:01.7429180+00:00
Reloj de la base después del alta: 2026-12-09T15:24:01.7451550+00:00

INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T15:24:01.7551520+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T15:24:01.7551520+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T15:24:01.7696920+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T15:24:01.7696920+00:00

Después del alta:         AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T15:24:01.7765490+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T15:24:01.7765490+00:00
UPDATE que también trae AutorDelAlta y FechaDeAlta: 1 fila
Después de la modificación: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T15:24:01.7765490+00:00, AutorDeLaModificacion = beto.carga, FechaDeModificacion = 2026-12-09T15:24:01.7789550+00:00

DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990070' → SqlState 42501: permission denied for table Tramos

DELETE FROM "Bacheos" → SqlState 42501: permission denied for table Bacheos

ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Trazabilidad" → SqlState 42501: must be owner of table Tramos

  Passed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Passed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [26 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [3 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [11 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [3 ms]
  Passed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [11 ms]
  Passed No_borra_un_tramo [12 ms]
  Passed No_borra_bacheos [2 ms]
  Passed No_apaga_el_disparador_de_la_fecha_y_del_autor [1 ms]
SET ROLE tramos_duenio → SqlState 42501: permission denied to set role "tramos_duenio"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_actua_como_la_duenia_de_las_tablas [< 1 ms]

Test Run Successful.
Total tests: 10
     Passed: 10
 Total time: 2.4533 Seconds
CI: VERDE

==> 5. Bajar todo, también el volumen
 Container guias-ci-db-1 Stopping 
 Container guias-ci-db-1 Stopped 
 Container guias-ci-db-1 Removing 
 Container guias-ci-db-1 Removed 
 Volume guias-ci_datos Removing 
 Network guias-ci_default Removing 
 Volume guias-ci_datos Removed 
 Network guias-ci_default Removed 
0
```

Resultado: 10 pruebas en verde, la variante opcional con Testcontainers ignorada (`Skipped`, como en EJ-N5.8), `CI: VERDE` y código 0. Restaurar, compilar y probar tardaron menos de un minuto con la imagen del SDK ya bajada.

## 2. Rojo provocado: un cambio que «parece inocente» en el interceptor del autor

Desde la raíz del repositorio, en una rama de prueba:

```bash
git switch -c prueba/rojo
```

```text
Cambiado a nueva rama 'prueba/rojo'
```

En el editor, el cambio de alguien convencido de que el alta ya la firma la base:

```diff
--- Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs	2026-12-09 08:29:32.781825241 -0300
+++ Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs	2026-12-09 12:24:11.468061702 -0300
@@ -39,7 +39,8 @@
         {
             if (entrada.State == EntityState.Added)
             {
-                entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
+                // el alta ya la firma la base: no hace falta anotarla
+                // entrada.Property(ColumnasDeTrazabilidad.AutorDelAlta).CurrentValue = _autor.NombreDeCuenta;
                 entrada.Property(ColumnasDeTrazabilidad.AutorDeLaModificacion).CurrentValue = _autor.NombreDeCuenta;
             }
             else if (entrada.State == EntityState.Modified)
```

Las mismas órdenes, con el cambio aplicado:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.15/ci.sh
echo $?
```

Salida completa (el último renglón es el código de salida):

```text

==> 0. Versiones
Docker Engine 29.10.1
Docker Compose version v5.8.1

==> 1. Base nueva: PostgreSQL con PostGIS, cuentas, esquema y datos
 Network guias-ci_default Creating 
 Volume guias-ci_datos Creating 
 Volume guias-ci_datos Created 
 Network guias-ci_default Created 
 Container guias-ci-db-1 Creating 
 Container guias-ci-db-1 Created 
 Container guias-ci-db-1 Starting 
 Container guias-ci-db-1 Started 
 Container guias-ci-db-1 Waiting 
 Container guias-ci-db-1 Healthy 
 Container guias-ci-db-1 Running 
 Container guias-ci-db-1 Waiting 
 Container guias-ci-db-1 Healthy 
 Container guias-ci-pruebas-run-0ce93e7a5428 Creating 
 Container guias-ci-pruebas-run-0ce93e7a5428 Created 

==> 2. Restaurar los paquetes
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EJ-N5.8.Tramos.PostGIS.Tests.csproj (in 16.3 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 1 ms).

==> 3. Compilar
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.8.Tramos.PostGIS.Tests -> /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.61

==> 4. Correr las pruebas contra la base
Test run for /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/artefactos/bin/EJ-N5.8.Tramos.PostGIS.Tests/debug/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 10 of 11 NUnit test cases using Current Discovery mode, Non-Explicit run
La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol: OneTimeSetUp: Variante opcional: levanta su propio contenedor desde la prueba. Compilada, sin corrida.
  Skipped La_base_de_un_solo_uso_tiene_la_cuenta_de_la_aplicacion_en_su_rol [7 ms]
INSERT con FechaDeAlta = 2000-01-01: 1 fila
RN99990040 en la base: AutorDelAlta = ana.carga, FechaDeAlta = 2026-12-09T15:24:50.3919430+00:00, AutorDeLaModificacion = ana.carga, FechaDeModificacion = 2026-12-09T15:24:50.3919430+00:00

Cuenta: tramos_app; superusuario: False; en tramos_aplicacion: True; en tramos_duenio: False
PostgreSQL 18.7 (Debian 18.7-1.pgdg13+5), PostGIS 3.7.0

RN99990060, escrito por tramos_app con el autor «otra.persona»: AutorDelAlta = otra.persona, FechaDeAlta = 2026-12-09T15:24:50.4185570+00:00, AutorDeLaModificacion = otra.persona, FechaDeModificacion = 2026-12-09T15:24:50.4185570+00:00

  Failed El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo [1 s]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_de_un_bacheo_con_la_cuenta_de_la_aplicacion_queda_detectado_y_colgado_del_tramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 121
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

  Failed El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor [168 ms]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.El_alta_del_tramo_guarda_el_autor_de_la_identidad_y_la_fecha_del_servidor() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 51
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

  Passed La_fecha_que_manda_quien_escribe_no_cuenta_la_pone_la_base [8 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [18 ms]
  Passed Limite_con_la_cuenta_de_la_aplicacion_la_base_guarda_el_autor_que_le_mandan [3 ms]
  Failed Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta [65 ms]
  Error Message:
   Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.EscriturasConLaCuentaDeLaAppTests.Una_modificacion_no_reescribe_ni_el_autor_ni_la_fecha_del_alta() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs:line 94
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

  Failed No_borra_un_tramo [3 ms]
  Error Message:
   OneTimeSetUp: Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.LeerLaConexionYDarDeAltaUnTramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.OneTimeSetUpCommand.<>c__DisplayClass0_0.<.ctor>b__0(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.CompositeWorkItem.PerformOneTimeSetUp()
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

  Failed No_borra_bacheos [3 ms]
  Error Message:
   OneTimeSetUp: Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.LeerLaConexionYDarDeAltaUnTramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.OneTimeSetUpCommand.<>c__DisplayClass0_0.<.ctor>b__0(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.CompositeWorkItem.PerformOneTimeSetUp()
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

  Failed No_apaga_el_disparador_de_la_fecha_y_del_autor [3 ms]
  Error Message:
   OneTimeSetUp: Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.LeerLaConexionYDarDeAltaUnTramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.OneTimeSetUpCommand.<>c__DisplayClass0_0.<.ctor>b__0(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.CompositeWorkItem.PerformOneTimeSetUp()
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

  Failed No_actua_como_la_duenia_de_las_tablas [3 ms]
  Error Message:
   OneTimeSetUp: Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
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
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.LeerLaConexionYDarDeAltaUnTramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.OneTimeSetUpCommand.<>c__DisplayClass0_0.<.ctor>b__0(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.CompositeWorkItem.PerformOneTimeSetUp()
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

Setup failed for test fixture Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests
Microsoft.EntityFrameworkCore.DbUpdateException : An error occurred while saving the entity changes. See the inner exception for details.
  ----> Npgsql.PostgresException : 23502: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
Data:
  Severity: ERROR
  InvariantSeverity: ERROR
  SqlState: 23502
  MessageText: null value in column "AutorDelAlta" of relation "Tramos" violates not-null constraint
  Detail: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  SchemaName: public
  TableName: Tramos
  ColumnName: AutorDelAlta
  File: execMain.c
  Line: 2229
  Routine: ReportNotNullViolationError
StackTrace:    at Microsoft.EntityFrameworkCore.Update.ReaderModificationCommandBatch.ExecuteAsync(IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Update.Internal.BatchExecutor.ExecuteAsync(IEnumerable`1 commandBatches, IRelationalConnection connection, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabase.SaveChangesAsync(IList`1 entries, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.ChangeTracking.Internal.StateManager.SaveChangesAsync(IList`1 entriesToSave, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.ChangeTracking.Internal.StateManager.SaveChangesAsync(StateManager stateManager, Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.DbContext.SaveChangesAsync(Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.DbContext.SaveChangesAsync(Boolean acceptAllChangesOnSuccess, CancellationToken cancellationToken)
   at Tramos.Application.AltaDeTramo.AltaDeTramoHandler.Handle(AltaDeTramoCommand command, CancellationToken ct) in /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/AltaDeTramo/AltaDeTramoHandler.cs:line 39
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.BaseDeLaPrueba.DarDeAltaAsync(String conexion, String autor, String codigo, Decimal origenKm, Decimal destinoKm, Superficie superficie) in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/BaseDeLaPrueba.cs:line 44
   at Tramos.PostGIS.Tests.LoQueLaCuentaDeLaAppNoPuedeTests.LeerLaConexionYDarDeAltaUnTramo() in /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/tests/EJ-N5.8.Tramos.PostGIS.Tests/LoQueLaCuentaDeLaAppNoPuedeTests.cs:line 21
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.OneTimeSetUpCommand.<>c__DisplayClass0_0.<.ctor>b__0(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeTestCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.CompositeWorkItem.PerformOneTimeSetUp()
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
NUnit Adapter 5.0.0.0: Test execution complete

Total tests: 10
     Passed: 3
     Failed: 7
Test Run Failed.
 Total time: 2.7459 Seconds
CI: ROJO en el paso 4 (pruebas)

==> 5. Bajar todo, también el volumen
 Container guias-ci-db-1 Stopping 
 Container guias-ci-db-1 Stopped 
 Container guias-ci-db-1 Removing 
 Container guias-ci-db-1 Removed 
 Volume guias-ci_datos Removing 
 Network guias-ci_default Removing 
 Volume guias-ci_datos Removed 
 Network guias-ci_default Removed 
4
```

Resultado: compila sin errores ni avisos (el paso 3 queda en verde) y el paso 4 queda en rojo: 7 de 10 pruebas fallan, todas por la misma causa, la columna `AutorDelAlta` en nulo (`23502`, la base no la acepta). Fallan las tres que empiezan con un alta por el caso de uso (el tramo, la modificación y el bacheo) y las cuatro de lo que la cuenta de la aplicación no puede, en su preparación (`OneTimeSetUp`), que también da de alta un tramo por el caso de uso. Pasan la de la cuenta, que sólo lee, y las dos que escriben con SQL directo, sin pasar por el interceptor. `ci.sh` dice `CI: ROJO en el paso 4 (pruebas)` y sale con 4: en GitHub, ese código pone el PR en rojo.

Para volver al verde y dejar la rama de prueba:

```bash
git restore Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/Persistence/Trazabilidad/AutorInterceptor.cs
git switch main
git branch -d prueba/rojo
```

```text
Cambiado a rama 'main'
Eliminada la rama prueba/rojo (era a632426).
```

`git restore` no dice nada; `git branch -d` borra la rama porque no tiene commits propios (el número es el del commit de `main` en que se creó: en cada clon, el suyo). Estas órdenes de git y su salida son las de la repetición del 2026-12-09 (20:42 a 20:52).

## 3. Lo que queda encendido

En las dos corridas, el paso 5 (`down -v`) borró el contenedor de la base, el volumen `guias-ci_datos` y la red `guias-ci_default`; el contenedor de las pruebas se borra solo (`run --rm`). Después de las dos:

```bash
docker ps -a --filter name=guias-ci --format '{{.Names}}'
docker volume ls --filter name=guias-ci --format '{{.Name}}'
```

Las dos órdenes no devuelven nada.

## 4. El cambio de `ci.yml`: sin filtro de rutas en `pull_request` (2026-12-10)

`ci.yml` ya no lleva `paths` en `pull_request`: el workflow corre en todo PR, y el filtro queda sólo en `push` a `main`. El motivo, en la documentación de GitHub (*Workflow syntax for GitHub Actions*, abierta el 2026-12-10, https://docs.github.com/en/actions/writing-workflows/workflow-syntax-for-github-actions): si un workflow se saltea por el filtro de rutas, «checks associated with that workflow will remain in a "Pending" state», y «A pull request that requires those checks to be successful will be blocked from merging». El evento sin configuración lleva igual sus dos puntos: «You must append a colon (`:`) to all events, including events without configuration».

Lo único que se comprobó en el equipo es que el archivo se lee como YAML y que `on` queda como se quiso: `pull_request` sin configuración y `push` con `branches` y `paths`. Con Python y PyYAML, desde esta carpeta:

```bash
python3 -c "import yaml,json;d=yaml.safe_load(open('ci.yml'));print(json.dumps({k:(None if v is None else sorted(v)) for k,v in d[True].items()}))"
```

```text
{"pull_request": null, "push": ["branches", "paths"]}
rc=0
```

(PyYAML lee la clave `on` como el valor verdadero, `True`: por eso `d[True]`. GitHub la lee como el nombre `on`.)

`ci.sh` no lee `ci.yml`: correrlo en el equipo no prueba el filtro, y las corridas 1 y 2 de arriba valen igual para los pasos. Qué hace GitHub con este `ci.yml` (que un PR que sólo cambia una guía dé el check) queda **SIN VERIFICAR** hasta la publicación del repositorio.
