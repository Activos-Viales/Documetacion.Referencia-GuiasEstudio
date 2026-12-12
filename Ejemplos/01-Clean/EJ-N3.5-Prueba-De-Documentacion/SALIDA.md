# EJ-N3.5 · Salida

La prueba de documentación del laboratorio público, tal como está en su repositorio, y la falla de no publicar el documento.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:58:19 a 06:58:31 (hora de Argentina; 09:58:19 a 09:58:31 UTC, como la muestra el contenedor).
- **Origen:** [hdcm-dev/Lab-E2E.WebBlazor](https://github.com/hdcm-dev/Lab-E2E.WebBlazor), clonado limpio en `main`, `1f02f402054f8b256489e875e10879852dcfc16d`. El último cambio de la prueba es `946d0232b69766109ea5ab3b5888d243a64377c3` (2026-09-18).
- **SDK:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: `10.0.403`). El laboratorio no trae `global.json`.
- **Paquetes:** los del laboratorio (`Microsoft.AspNetCore.OpenApi` 10.0.11, `Scalar.AspNetCore` 2.17.3, `Microsoft.AspNetCore.Mvc.Testing` 10.0.11), no los de este repositorio.
- **Contenedor:** el SDK con el clon montado; no pide base, porque la fábrica de la prueba usa SQLite en un archivo temporal.

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git && cd Lab-E2E.WebBlazor
git checkout 1f02f402054f8b256489e875e10879852dcfc16d
docker run --rm -it -v "$PWD":/le -w /le --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **La falla provocada** comenta una línea de `Program.cs` en el clon. El `diff` la muestra, y una orden `cp` la deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | las dos pruebas de documentación | 0 | 2 de 2 en verde: `/openapi/v1.json` responde 200 con las rutas buscadas, y `/scalar/v1`, 200 en HTML con el título y la dirección del documento |
| 2 | **Falla provocada:** sin `app.MapOpenApi();` | **1** | 1 de 2 en rojo: `ElContratoOpenApiDeclaraLasRutas`, con **404** en `/openapi/v1.json`. `ScalarSeSirveYApuntaAlContrato` sigue en verde: la página se sirve aunque el documento no exista |

## Lo que sirve a quien escribe

- **La respuesta a «¿qué prueba falla si deja de publicarse?»** (T-N3.2.1), medida: la que pide el documento. La de Scalar no la detecta, porque sólo mira la página.
- **Sin política por omisión, la dirección que falta da 404** (este laboratorio). En EJ-N3.6, con la política, la misma falla da 401 (su `SALIDA.md`, paso 7).
- La prueba busca cuatro de las rutas como texto dentro del JSON. No compara el documento con un contrato: eso lo hace EJ-N3.6.
- Ruido que no es del ejemplo: los registros `info:` de la API, que la prueba deja salir con `verbosity=normal`.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la última, la de fin.

```text
2026-12-09T09:58:19+00:00
$ git log -1 --format=%H %ci -- tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs
946d0232b69766109ea5ab3b5888d243a64377c3 2026-09-18 09:22:22 -0300
[rc=0]
$ dotnet --version
10.0.403
[rc=0]

### 1. Las dos pruebas de documentación, en verde
$ dotnet test tests/MovilidadUrbana.ApiWeb.Tests/MovilidadUrbana.ApiWeb.Tests.csproj --filter FullyQualifiedName~DocumentationTests --logger console;verbosity=normal
  Determining projects to restore...
  Restored /le/src/MovilidadUrbana.ApiWeb/MovilidadUrbana.ApiWeb.csproj (in 3.98 sec).
  Restored /le/tests/MovilidadUrbana.ApiWeb.Tests/MovilidadUrbana.ApiWeb.Tests.csproj (in 4.01 sec).
  MovilidadUrbana.ApiWeb -> /le/src/MovilidadUrbana.ApiWeb/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.dll
  MovilidadUrbana.ApiWeb.Tests -> /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll
Test run for /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (11ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode = 'wal';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Encuestas" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Encuestas" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Edad" INTEGER NOT NULL,
          "Localidad" TEXT NOT NULL,
          "Medios" TEXT NOT NULL,
          "Frecuencia" TEXT NOT NULL,
          "Distancia" REAL NOT NULL,
          "Minutos" INTEGER NOT NULL,
          "Motivo" TEXT NOT NULL,
          "RegistradaEn" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Localidades" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Localidades" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Provincia" TEXT NOT NULL,
          "CodigoPostal" TEXT NOT NULL,
          "Habitantes" INTEGER NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Sessions" (
          "Id" TEXT NOT NULL CONSTRAINT "PK_Sessions" PRIMARY KEY,
          "CreatedAt" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Encuestas_SessionId" ON "Encuestas" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Localidades_SessionId" ON "Localidades" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode=WAL;
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /le/src/MovilidadUrbana.ApiWeb
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost/openapi/v1.json - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'HTTP: GET /openapi/{documentName}.json'
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'HTTP: GET /openapi/{documentName}.json'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost/openapi/v1.json - 200 - application/json;charset=utf-8 130.4446ms

NUnit Adapter 5.0.0.0: Test execution complete
  Passed ElContratoOpenApiDeclaraLasRutas [984 ms]
  Passed ScalarSeSirveYApuntaAlContrato [60 ms]

Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.8084 Seconds
[rc=0]

### 2. Falla provocada: la API deja de publicar el documento (sin MapOpenApi)
$ diff /tmp/Program.cs.orig src/MovilidadUrbana.ApiWeb/Program.cs
38c38
<     app.MapOpenApi();
---
>     // app.MapOpenApi();
[rc=1]
$ dotnet test tests/MovilidadUrbana.ApiWeb.Tests/MovilidadUrbana.ApiWeb.Tests.csproj --filter FullyQualifiedName~DocumentationTests --logger console;verbosity=normal
  Determining projects to restore...
  All projects are up-to-date for restore.
  MovilidadUrbana.ApiWeb -> /le/src/MovilidadUrbana.ApiWeb/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.dll
  MovilidadUrbana.ApiWeb.Tests -> /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll
Test run for /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /le/tests/MovilidadUrbana.ApiWeb.Tests/bin/Debug/net10.0/MovilidadUrbana.ApiWeb.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (153ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode = 'wal';
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Encuestas" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Encuestas" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Edad" INTEGER NOT NULL,
          "Localidad" TEXT NOT NULL,
          "Medios" TEXT NOT NULL,
          "Frecuencia" TEXT NOT NULL,
          "Distancia" REAL NOT NULL,
          "Minutos" INTEGER NOT NULL,
          "Motivo" TEXT NOT NULL,
          "RegistradaEn" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Localidades" (
          "Id" INTEGER NOT NULL CONSTRAINT "PK_Localidades" PRIMARY KEY AUTOINCREMENT,
          "SessionId" TEXT NOT NULL,
          "Nombre" TEXT NOT NULL,
          "Provincia" TEXT NOT NULL,
          "CodigoPostal" TEXT NOT NULL,
          "Habitantes" INTEGER NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE TABLE "Sessions" (
          "Id" TEXT NOT NULL CONSTRAINT "PK_Sessions" PRIMARY KEY,
          "CreatedAt" TEXT NOT NULL
      );
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Encuestas_SessionId" ON "Encuestas" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      CREATE INDEX "IX_Localidades_SessionId" ON "Localidades" ("SessionId");
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      PRAGMA journal_mode=WAL;
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /le/src/MovilidadUrbana.ApiWeb
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost/openapi/v1.json - - -
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost/openapi/v1.json - 404 - application/problem+json 35.3913ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[16]
      Request reached the end of the middleware pipeline without being handled by application code. Request path: GET http://localhost/openapi/v1.json, Response status code: 404

NUnit Adapter 5.0.0.0: Test execution complete
  Failed ElContratoOpenApiDeclaraLasRutas [1 s]
  Error Message:
   System.Net.Http.HttpRequestException : Response status code does not indicate success: 404 (Not Found).
  Stack Trace:
     at System.Net.Http.HttpResponseMessage.EnsureSuccessStatusCode()
   at System.Net.Http.HttpClient.GetStringAsyncCore(HttpRequestMessage request, CancellationToken cancellationToken)
   at MovilidadUrbana.ApiWeb.Tests.DocumentationTests.ElContratoOpenApiDeclaraLasRutas() in /le/tests/MovilidadUrbana.ApiWeb.Tests/DocumentationTests.cs:line 17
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

  Standard Output Messages:
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (153ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       PRAGMA journal_mode = 'wal';
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       CREATE TABLE "Encuestas" (
           "Id" INTEGER NOT NULL CONSTRAINT "PK_Encuestas" PRIMARY KEY AUTOINCREMENT,
           "SessionId" TEXT NOT NULL,
           "Nombre" TEXT NOT NULL,
           "Edad" INTEGER NOT NULL,
           "Localidad" TEXT NOT NULL,
           "Medios" TEXT NOT NULL,
           "Frecuencia" TEXT NOT NULL,
           "Distancia" REAL NOT NULL,
           "Minutos" INTEGER NOT NULL,
           "Motivo" TEXT NOT NULL,
           "RegistradaEn" TEXT NOT NULL
       );
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       CREATE TABLE "Localidades" (
           "Id" INTEGER NOT NULL CONSTRAINT "PK_Localidades" PRIMARY KEY AUTOINCREMENT,
           "SessionId" TEXT NOT NULL,
           "Nombre" TEXT NOT NULL,
           "Provincia" TEXT NOT NULL,
           "CodigoPostal" TEXT NOT NULL,
           "Habitantes" INTEGER NOT NULL
       );
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       CREATE TABLE "Sessions" (
           "Id" TEXT NOT NULL CONSTRAINT "PK_Sessions" PRIMARY KEY,
           "CreatedAt" TEXT NOT NULL
       );
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       CREATE INDEX "IX_Encuestas_SessionId" ON "Encuestas" ("SessionId");
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       CREATE INDEX "IX_Localidades_SessionId" ON "Localidades" ("SessionId");
 info: Microsoft.EntityFrameworkCore.Database.Command[20101]
       Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
       PRAGMA journal_mode=WAL;
 info: Microsoft.Hosting.Lifetime[14]
       Now listening on: http://*:8080
 info: Microsoft.Hosting.Lifetime[0]
       Application started. Press Ctrl+C to shut down.
 info: Microsoft.Hosting.Lifetime[0]
       Hosting environment: Development
 info: Microsoft.Hosting.Lifetime[0]
       Content root path: /le/src/MovilidadUrbana.ApiWeb
 info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
       Request starting HTTP/1.1 GET http://localhost/openapi/v1.json - - -
 info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
       Request finished HTTP/1.1 GET http://localhost/openapi/v1.json - 404 - application/problem+json 35.3913ms
 info: Microsoft.AspNetCore.Hosting.Diagnostics[16]
       Request reached the end of the middleware pipeline without being handled by application code. Request path: GET http://localhost/openapi/v1.json, Response status code: 404


  Passed ScalarSeSirveYApuntaAlContrato [89 ms]

Test Run Failed.
Total tests: 2
     Passed: 1
     Failed: 1
 Total time: 1.9487 Seconds
[rc=1]
$ cp /tmp/Program.cs.orig src/MovilidadUrbana.ApiWeb/Program.cs
[rc=0]
2026-12-09T09:58:31+00:00
```
