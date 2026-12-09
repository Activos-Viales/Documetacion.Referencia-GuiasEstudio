# EJ-N1.17 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:53:24 a 06:56:43 (hora de Argentina; 09:53:24 a 09:56:43 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`; `dotnet --version` da 10.0.403, el que fija `global.json`. La base, `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` (PostgreSQL 18 con PostGIS 3.7; el ejemplo no usa PostGIS, sólo PostgreSQL).
- **Paquetes,** de `Directory.Packages.props`, en la raíz del repo. En el único proyecto: `Microsoft.EntityFrameworkCore` 10.0.12, `Microsoft.EntityFrameworkCore.Relational` 10.0.12 y `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3. En las pruebas, además: NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0, `NUnit3TestAdapter` 5.0.0 y `Microsoft.AspNetCore.Mvc.Testing` 10.0.11.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de abajo se escriben adentro del segundo):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n1-17-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432
docker run --rm -it --network container:ej-n1-17-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n1-17-pg
```

- **Red:** los dos contenedores comparten la red, y el SDK sale a internet sólo para el restore de NuGet. En la corrida registrada la red la abrió el contenedor del SDK y la base se sumó a ella con `--network container:…`: para las pruebas es lo mismo, porque las dos ven `localhost`. Por eso la salida empieza a compilar antes de que la base esté lista, y la espera (150 s) aparece después del paso 2. **Volúmenes:** ninguno.
- **Las bases de las pruebas** son `tramos_pruebas_reglas` y `tramos_pruebas_pantalla`: el nombre de la variable `ConnectionStrings__TramosPruebas` más un sufijo por clase de pruebas. Cada prueba borra su base y la vuelve a crear.
- **Las fallas provocadas:** la del paso 5 apunta la conexión a un puerto donde no escucha nadie, sin tocar ningún archivo. La del paso 7 suma una propiedad a `Models/Tramo.cs`; el `tail` muestra el archivo tal como quedó, y después se repone.
- **En las líneas `$`** las comillas no se ven: las de `--filter`, `--logger` y la variable de la conexión van como en la tabla de abajo.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N1.17-Alta-Esquema-Clasico.slnx` | 0 | 0 avisos, 0 errores |
| 2 | `dotnet list … package` | 0 | el único proyecto tiene EF Core, Relational y el proveedor de PostgreSQL: la pantalla, el servicio y los datos los comparten |
| 3 | `dotnet test --filter "FullyQualifiedName~ReglasDelAltaConBaseTests" --logger "console;verbosity=detailed"` | 0 | las siete reglas en verde, contra PostgreSQL; cada una dice qué pasó |
| 4 | `dotnet test --filter "FullyQualifiedName~PantallaConBaseTests" --logger "console;verbosity=detailed"` | 0 | el JSON del listado trae todas las columnas de la tabla, `cargadoPor` y `fechaDeCarga` incluidas |
| 5 | **Falla provocada:** las mismas siete, con `ConnectionStrings__TramosPruebas` en el puerto 5433, donde no hay base | **1** | las siete en rojo: `Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433`, `SocketException : Connection refused` |
| 6 | Para comparar: las siete del alta de EJ-N1.13, con la misma conexión apagada | 0 | las siete en verde, en 87 ms: no usan la base |
| 7 | **Falla provocada:** se suma `public string? NotaInterna { get; set; }` a `Models/Tramo.cs`, y nada más | 0 | el JSON del listado trae `"notaInterna":null` sin que se haya tocado la página ni el servicio |
| 8 | `dotnet test`, sin la variable de la conexión | 0 | las 8 pruebas quedan ignoradas (`Skipped`), no fallan |
| 9 | Estado final, `dotnet test` | 0 | las 8 en verde |

## Lo que sirve a quien escribe

- **Comprobar una regla pide la base** (P2). Las siete pruebas del alta crean un `TramosContext`, porque `TramoService` lo recibe en su constructor: sin base no hay dónde poner un doble. Con la base apagada (paso 5) caen las siete, también la de las progresivas, aunque esa regla no le pregunta nada a la base: la prueba no llega a llamar al servicio, porque antes tiene que preparar la base (`BaseDePrueba.Preparar`, `EnsureDeletedAsync`). Las mismas siete reglas de EJ-N1.13, con la misma conexión apagada, pasan en 87 ms (paso 6).
- **Las líneas que obligan a levantar la base** son las de `TramoService.Guardar` que usan el contexto: `db.Rutas.AnyAsync(...)`, `db.Tramos.AnyAsync(...)` y `db.SaveChangesAsync()`.
- **La regla repartida** (P4), medida:
  - el destino antes del origen, la ruta que no existe y el código repetido los rechaza el servicio, con `InvalidOperationException` y su mensaje;
  - el código vacío lo rechazaría la página (`[Required]` en `Models/Tramo.cs`), pero por el servicio no se ve: `Guardar` falla al cortar el código, con `ArgumentOutOfRangeException: Index and length must refer to a location within the string. (Parameter 'length')`;
  - la progresiva `1000000` la rechazaría la página (`[Range]`), pero por el servicio llega a la base, y la rechaza la columna: `DbUpdateException` con una `PostgresException` adentro, `22003: numeric field overflow`;
  - la progresiva `12.3456` no la revisa nadie: la base la guarda redondeada, `12.346`, sin avisar.
- **La tabla llega a la pantalla** (P3). El listado en JSON (`GET /Tramos?handler=Lista`) devuelve `Models.Tramo` tal cual: `id`, `codigo`, `rutaCodigo`, `superficie`, las dos progresivas, `fechaDeCarga` y `cargadoPor`, el nombre de la cuenta que cargó el tramo. Una columna nueva en la clase de la tabla (paso 7) aparece en el JSON sin que nadie lo haya decidido.
- **Las progresivas vuelven con tres decimales:** el alta de 20 a 31,5 se lee `20.000` y `31.500`, y en el JSON, `0.000` y `12.500`. La columna tiene precisión 9,3.
- **Lo que no muestra:** la página del alta con un navegador (el formulario, sus mensajes y la validación de `ModelState` no se corrieron), las migraciones (la base se crea con `EnsureCreated`) ni la autenticación (la página guarda `anonimo` si no hay sesión; las pruebas pasan `carga.norte` directo al servicio).

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la hora de fin. La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid), las fechas de carga y la clave de protección de datos cambian en cada corrida. El aviso «An issue was encountered verifying workloads» es del SDK de la imagen y no cambia nada.

```text
2026-12-09T09:53:24+00:00

### 1. Compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N1.17-Alta-Esquema-Clasico.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/EJ-N1.17.AltaDeTramo.csproj (in 3.47 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/EJ-N1.17.AltaDeTramo.Tests.csproj (in 5.45 sec).
  EJ-N1.17.AltaDeTramo -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/bin/Debug/net10.0/AltaDeTramo.dll
  EJ-N1.17.AltaDeTramo.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.19
[rc=0]

### 2. Los paquetes del único proyecto
$ dotnet list src/EJ-N1.17.AltaDeTramo/EJ-N1.17.AltaDeTramo.csproj package
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N1.17.AltaDeTramo' has the following package references
   [net10.0]: 
   Top-level Package                               Requested   Resolved
   > Microsoft.EntityFrameworkCore                 10.0.12     10.0.12 
   > Microsoft.EntityFrameworkCore.Relational      10.0.12     10.0.12 
   > Npgsql.EntityFrameworkCore.PostgreSQL         10.0.3      10.0.3  

[rc=0]

### Espera de la base
base lista a los 150 s
### 3. Las siete reglas del alta, contra PostgreSQL
$ dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter FullyQualifiedName~ReglasDelAltaConBaseTests --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
   NUnit3TestExecutor discovered 7 of 7 NUnit test cases using Current Discovery mode, Non-Explicit run
InvalidOperationException: La progresiva de destino tiene que ser mayor que la de origen.

  Passed El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [1 s]
  Standard Output Messages:
 InvalidOperationException: La progresiva de destino tiene que ser mayor que la de origen.


InvalidOperationException: Ya existe un tramo con el código RN99990020.

InvalidOperationException: La ruta RN1234 no existe.

ArgumentOutOfRangeException: Index and length must refer to a location within the string. (Parameter 'length')

Guardado: RN99990040, ruta RN9999, km 20.000 a 31.500, por carga.norte.

Se pidió 12.3456 y la base guardó 12.346.

DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details. | adentro: PostgresException: 22003: numeric field overflow

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
SqlState: 22003

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [150 ms]
  Standard Output Messages:
 InvalidOperationException: Ya existe un tramo con el código RN99990020.


  Passed El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada [48 ms]
  Standard Output Messages:
 InvalidOperationException: La ruta RN1234 no existe.


  Passed El_alta_sin_codigo_falla_en_el_servicio_porque_la_regla_esta_en_la_pagina [36 ms]
  Standard Output Messages:
 ArgumentOutOfRangeException: Index and length must refer to a location within the string. (Parameter 'length')


  Passed El_alta_valida_guarda_el_tramo [88 ms]
  Standard Output Messages:
 Guardado: RN99990040, ruta RN9999, km 20.000 a 31.500, por carga.norte.


  Passed La_progresiva_con_mas_de_tres_decimales_se_guarda_redondeada_sin_aviso [41 ms]
  Standard Output Messages:
 Se pidió 12.3456 y la base guardó 12.346.


  Passed La_progresiva_fuera_de_rango_la_rechaza_la_base_no_el_servicio [55 ms]
  Standard Output Messages:
 DbUpdateException: An error occurred while saving the entity changes. See the inner exception for details. | adentro: PostgresException: 22003: numeric field overflow
 
 DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
 SqlState: 22003



Test Run Successful.
Total tests: 7
     Passed: 7
 Total time: 2.1424 Seconds
[rc=0]

### 4. Lo que llega a la pantalla: el listado en JSON
$ dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter FullyQualifiedName~PantallaConBaseTests --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {3da265e8-6c12-437e-9a13-85c015345249} may be persisted to storage in unencrypted form.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo
[{"id":"e93917f4-5790-4015-b373-873a675575bb","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:15.00657Z","cargadoPor":"carga.norte"}]
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_listado_devuelve_todas_las_columnas_de_la_tabla [1 s]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
       No XML encryptor configured. Key {3da265e8-6c12-437e-9a13-85c015345249} may be persisted to storage in unencrypted form.
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo
 [{"id":"e93917f4-5790-4015-b373-873a675575bb","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:15.00657Z","cargadoPor":"carga.norte"}]
 info: Microsoft.Hosting.Lifetime[0]
       Application is shutting down...



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.8112 Seconds
[rc=0]

### 5. Falla provocada: las mismas siete reglas, con la base apagada (nadie escucha en el puerto 5433)
$ ConnectionStrings__TramosPruebas=Host=localhost;Port=5433;Database=tramos_pruebas;Username=postgres;Password=guias dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --no-build --filter FullyQualifiedName~ReglasDelAltaConBaseTests
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [377 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [11 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada [55 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed El_alta_sin_codigo_falla_en_el_servicio_porque_la_regla_esta_en_la_pagina [1 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed El_alta_valida_guarda_el_tramo [1 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed La_progresiva_con_mas_de_tres_decimales_se_guarda_redondeada_sin_aviso [1 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)

  Failed La_progresiva_fuera_de_rango_la_rechaza_la_base_no_el_servicio [1 ms]
  Error Message:
   System.InvalidOperationException : An exception has been raised that is likely due to a transient failure.
  ----> Npgsql.NpgsqlException : Failed to connect to 127.0.0.1:5433
  ----> System.Net.Sockets.SocketException : Connection refused
  Stack Trace:
     at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalDatabaseCreator.EnsureDeletedAsync(CancellationToken cancellationToken)
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 39
   at AltaDeTramo.Tests.BaseDePrueba.Preparar(String conexion) in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/BaseDePrueba.cs:line 57
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUpOrTearDownMethod(TestExecutionContext context, IMethodInfo method)
   at NUnit.Framework.Internal.Commands.SetUpTearDownItem.RunSetUp(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)
--NpgsqlException
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.RawOpen(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.<Open>g__OpenCore|209_0(NpgsqlConnector conn, String username, SslMode sslMode, GssEncryptionMode gssEncMode, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.Internal.NpgsqlConnector.Open(NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.OpenNewConnector(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.PoolingDataSource.<Get>g__RentAsync|33_0(NpgsqlConnection conn, NpgsqlTimeout timeout, Boolean async, CancellationToken cancellationToken)
   at Npgsql.NpgsqlConnection.<Open>g__OpenAsync|42_0(Boolean async, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenInternalAsync(Boolean errorsExpected, CancellationToken cancellationToken)
   at Microsoft.EntityFrameworkCore.Storage.RelationalConnection.OpenAsync(CancellationToken cancellationToken, Boolean errorsExpected)
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlDatabaseCreator.<>c__DisplayClass18_0.<<ExistsAsync>b__0>d.MoveNext()
--- End of stack trace from previous location ---
   at Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.NpgsqlExecutionStrategy.ExecuteAsync[TState,TResult](TState state, Func`4 operation, Func`4 verifySucceeded, CancellationToken cancellationToken)
--SocketException
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.ThrowException(SocketError error, CancellationToken cancellationToken)
   at System.Net.Sockets.Socket.AwaitableSocketAsyncEventArgs.System.Threading.Tasks.Sources.IValueTaskSource.GetResult(Int16 token)
   at Npgsql.Internal.NpgsqlConnector.ConnectAsync(NpgsqlTimeout timeout, CancellationToken cancellationToken)


Failed!  - Failed:     7, Passed:     0, Skipped:     0, Total:     7, Duration: 450 ms - AltaDeTramo.Tests.dll (net10.0)
[rc=1]

### 6. Para comparar: las siete reglas de EJ-N1.13, con la misma conexión apagada
$ ConnectionStrings__TramosPruebas=Host=localhost;Port=5433;Database=tramos_pruebas;Username=postgres;Password=guias dotnet test ../EJ-N1.13-Alta-De-Tramo/EJ-N1.13-Alta-De-Tramo.slnx --filter FullyQualifiedName~AltaDeTramoHandlerTests
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/EJ-N1.13.Tramos.WebAPI.Tests.csproj (in 286 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/EJ-N1.13.Tramos.Infrastructure.Tests.csproj (in 286 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/EJ-N1.13.Tramos.Domain.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/EJ-N1.13.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.WebAPI/EJ-N1.13.Tramos.WebAPI.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Infrastructure/EJ-N1.13.Tramos.Infrastructure.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/EJ-N1.13.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Contracts/EJ-N1.13.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/EJ-N1.13.Tramos.Application.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Panel/EJ-N1.13.Tramos.Panel.csproj (in 672 ms).
  EJ-N1.13.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N1.13.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `FullyQualifiedName~AltaDeTramoHandlerTests` in /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll

  EJ-N1.13.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N1.13.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N1.13.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N1.13.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `FullyQualifiedName~AltaDeTramoHandlerTests` in /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

  EJ-N1.13.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 87 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N1.13.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/src/EJ-N1.13.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N1.13.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `FullyQualifiedName~AltaDeTramoHandlerTests` in /repo/Ejemplos/01-Clean/EJ-N1.13-Alta-De-Tramo/tests/EJ-N1.13.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

[rc=0]

### 7. Falla provocada: una columna nueva en la tabla, y nada más
$ tail -n 6 src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs

    /// <summary>La cuenta que cargó el tramo. La pone el servicio al guardar.</summary>
    public string? CargadoPor { get; set; }

    public string? NotaInterna { get; set; }
}
[rc=0]

$ dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx --filter FullyQualifiedName~PantallaConBaseTests --logger console;verbosity=detailed
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.17.AltaDeTramo -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/bin/Debug/net10.0/AltaDeTramo.dll
  EJ-N1.17.AltaDeTramo.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo
[{"id":"b34c0955-204f-4ef2-ba5d-1411491adb7e","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:33.086115Z","cargadoPor":"carga.norte","notaInterna":null}]

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_listado_devuelve_todas_las_columnas_de_la_tabla [2 s]
  Standard Output Messages:
 warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
       Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo
 [{"id":"b34c0955-204f-4ef2-ba5d-1411491adb7e","codigo":"RN99990020","rutaCodigo":"RN9999","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500,"fechaDeCarga":"2026-12-09T09:56:33.086115Z","cargadoPor":"carga.norte","notaInterna":null}]



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 3.3936 Seconds
[rc=0]

$ tail -n 4 src/EJ-N1.17.AltaDeTramo/Models/Tramo.cs

    /// <summary>La cuenta que cargó el tramo. La pone el servicio al guardar.</summary>
    public string? CargadoPor { get; set; }
}
[rc=0]

### 8. Sin la variable de la conexión
$ ConnectionStrings__TramosPruebas= dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.17.AltaDeTramo -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/bin/Debug/net10.0/AltaDeTramo.dll
  EJ-N1.17.AltaDeTramo.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Skipped El_listado_devuelve_todas_las_columnas_de_la_tabla [17 ms]
  Skipped El_alta_con_el_destino_antes_del_origen_se_rechaza_y_no_guarda_nada [< 1 ms]
  Skipped El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada [< 1 ms]
  Skipped El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada [< 1 ms]
  Skipped El_alta_sin_codigo_falla_en_el_servicio_porque_la_regla_esta_en_la_pagina [< 1 ms]
  Skipped El_alta_valida_guarda_el_tramo [< 1 ms]
  Skipped La_progresiva_con_mas_de_tres_decimales_se_guarda_redondeada_sin_aviso [< 1 ms]
  Skipped La_progresiva_fuera_de_rango_la_rechaza_la_base_no_el_servicio [< 1 ms]

Skipped! - Failed:     0, Passed:     0, Skipped:     8, Total:     8, Duration: 21 ms - AltaDeTramo.Tests.dll (net10.0)
[rc=0]

### 9. Estado final
$ dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N1.17.AltaDeTramo -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/bin/Debug/net10.0/AltaDeTramo.dll
  EJ-N1.17.AltaDeTramo.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 2 s - AltaDeTramo.Tests.dll (net10.0)
[rc=0]

2026-12-09T09:56:43+00:00
```

## La secuencia de la guía, con la espera de `pg_isready`

Una segunda corrida, el mismo día, de 10:21:52 a 10:29:34 (hora de Argentina; 13:21:52 a 13:29:34 UTC), con las órdenes en el orden que da la guía (U-N1.9) y el `README.md`: primero la base, después la espera, después el SDK con `dotnet test`. Dos diferencias, que no tocan lo que se comprueba: la base corrió en primer plano, en otra terminal, en lugar de `-d`; y el SDK, sin `-it`, porque no había terminal. Las imágenes y sus digest, los de arriba.

| Orden | rc | Resultado |
| --- | --- | --- |
| `docker run … --name ej-n1-17-pg … postgis/postgis:18-3.7` | — | la base arrancó a las 13:21:52 UTC; su registro dice «listening on IPv4 address "0.0.0.0", port 5432» a las 13:21:53.813 |
| `until docker exec ej-n1-17-pg pg_isready -h localhost -U postgres -q; do sleep 2; done` | 0 | la primera respuesta ya fue «lista», a los 2 s: esta vez la base no tardó. La de 150 s es la corrida de arriba |
| `docker run … --network container:ej-n1-17-pg … dotnet test EJ-N1.17-Alta-Esquema-Clasico.slnx` | 0 | restore, build y las 8 pruebas en verde contra la base |
| `docker stop ej-n1-17-pg` | 0 | la base se apaga y, con `--rm`, se borra |

La salida de `dotnet test`, sin cortes:

```text
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/EJ-N1.17.AltaDeTramo.csproj (in 7.22 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/EJ-N1.17.AltaDeTramo.Tests.csproj (in 12.3 sec).
  EJ-N1.17.AltaDeTramo -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/src/EJ-N1.17.AltaDeTramo/bin/Debug/net10.0/AltaDeTramo.dll
  EJ-N1.17.AltaDeTramo.Tests -> /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N1.17-Alta-Esquema-Clasico/tests/EJ-N1.17.AltaDeTramo.Tests/bin/Debug/net10.0/AltaDeTramo.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 2 s - AltaDeTramo.Tests.dll (net10.0)
```
