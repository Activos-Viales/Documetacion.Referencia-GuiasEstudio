# EJ-N3.2 · Salida

La API de localidades del repositorio público `hdcm-dev/Lab-E2E.WebBlazor` (`src/MovilidadUrbana.ApiWeb/`), compilada y corrida tal como está, con controladores y sin autenticación. Se le hacen los pedidos del ABM con `curl`, con tres fallas provocadas, y se registra cada respuesta.

## Qué se corrió

- **Fecha:** 2026-12-09, de 05:44:28 a 05:44:46 (UTC−3).
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (SDK `10.0.403`, medido en el paso 0), con 2 CPU y 4 GB.
- **Código:** revisión `59399ba6678c56c3219988a5f9666fc4e0047160` del repositorio. La carpeta `src/MovilidadUrbana.ApiWeb/` no cambia entre esa revisión y `1f02f402054f8b256489e875e10879852dcfc16d`, la punta de `main` al 2026-12-09 (`git diff --quiet 59399ba 1f02f40 -- src/MovilidadUrbana.ApiWeb` devuelve 0).
- **Paquetes:** los del `.csproj` del proyecto, sin cambios: `Microsoft.EntityFrameworkCore.Sqlite` 10.0.11, `Microsoft.AspNetCore.OpenApi` 10.0.11 y `Scalar.AspNetCore` 2.17.3. No se usó el `Directory.Packages.props` de este repositorio: el ejemplo es el existente.
- **Base:** SQLite, en un archivo dentro de la copia de trabajo del contenedor (`datos/movilidad-api.db`, de `appsettings.json`). Se borra con el contenedor.

La orden, desde un clon del repositorio de origen (`corrida.sh` es el de esta carpeta):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout 59399ba6678c56c3219988a5f9666fc4e0047160

docker run --rm --cpus 2 --memory 4g \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v "$PWD/src/MovilidadUrbana.ApiWeb:/src:ro" \
  -v "/ruta/a/EJ-N3.2-Localidades-Sin-Identidad/corrida.sh:/corrida.sh:ro" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /corrida.sh
```

`corrida.sh` copia el proyecto a `/tmp/w` (el código entra en sólo lectura), compila, levanta la API en `http://localhost:5250` con `ASPNETCORE_ENVIRONMENT=Development`, espera a que responda y hace los pedidos en orden. Cada orden va precedida de `$` y seguida de su código de salida (`[rc n]`). Los títulos de los pasos son los del guion, escritos antes de correr; lo que pasó es lo de la tabla siguiente y la salida completa.

## Resultado, paso por paso

| Paso | Pedido | Respuesta medida |
| --- | --- | --- |
| 1 | `dotnet build` | `Build succeeded.`, 0 advertencias, 0 errores |
| 3 | `GET /api/v1/localidades`, sin credencial y sin `X-Sesion-Id` | 200; la respuesta trae `X-Sesion-Id` nuevo y dos localidades (ids 3 y 4) |
| 4 | `POST`, datos válidos | 201 Created, `Location: http://localhost:5250/api/v1/localidades/5` y el DTO |
| 5 | `POST`, nombre de una letra, provincia `Atlántida`, código postal de 2 dígitos, 0 habitantes (falla provocada) | 400 con `errors` en `nombre`, `codigoPostal` y `habitantes`; **la provincia no figura** |
| 6 | `POST`, la misma localidad otra vez (falla provocada) | 400, `nombre`: «Ya existe una localidad con ese nombre en la provincia.» |
| 7 | `POST`, cuerpo que no es JSON (falla provocada) | 400 con otra forma: `type` (RFC 9110), título en inglés, `errors` en `$` y `request`, y `traceId` |
| 8 | `GET /api/v1/localidades/9999` | 404 con ProblemDetails (`type`, `title`, `status`, `traceId`) |
| 9 | `GET`, la lista de la sesión | 200, ids 3, 4 y 5 |
| 9 bis | `GET /5` con otro `X-Sesion-Id` | 404 |
| 10 | `PUT /5`, 1350 habitantes | 200 con el DTO modificado |
| 11 | `DELETE /5`, dos veces | 204 sin cuerpo; la segunda, 404 |
| 12 | `grep` de `Authentication`, `Authorization` y `Authorize` en `Program.cs` y en los controladores | ninguna coincidencia |

## Lo que sirve a quien escribe

- **El controlador traduce y llama; no decide** (T-N3.1.2). `LocalidadesController` recibe `LocalidadRequest`, lo pasa a `LocalidadModel`, llama a `LocalidadService` y responde con `LocalidadDto`. Las reglas están en `LocalidadService.Validate` y en `Domain/Rules/LocalidadRules.cs`. Un detalle que no es del tramo: el controlador usa también el repositorio (`ILocalidadRepository`) para leer por id y para encontrar la localidad recién creada.
- **Dos 400 con dos formas** (T-N3.1.3). El que arma la aplicación (pasos 5 y 6) trae `title` en castellano, `status` y `errors` por campo, sin `type` ni `traceId`. El del cuerpo que no es JSON (paso 7) no llega al servicio: el registro no muestra ninguna consulta a la base para ese pedido, y la respuesta no tiene la forma de `ValidationProblems.De`, sino `type` de RFC 9110, título en inglés y `traceId`. Que la responda el filtro automático de `[ApiController]` es lo que dice la documentación de ASP.NET Core; esta corrida no lo aísla (SIN VERIFICAR aquí). Los 404 de `NotFound()` salen como ProblemDetails por `AddProblemDetails()`.
- **La provincia fuera del catálogo pasa** (paso 5). La regla (`LocalidadRules.ProvinciaValida`) sólo pide que no esté vacía, aunque el requisito que muestra `LocalidadPolicy` dice «Una de las provincias del catálogo». Es una diferencia del ejemplo de origen, no de esta corrida.
- **Sin identidad** (paso 12 y 9 bis). Nada en `Program.cs` ni en los controladores pide credencial. `X-Sesion-Id` separa los datos de cada cliente, pero cualquiera lo manda o lo inventa: no es autenticación. Es el contraste de la API del tramo protegida.
- **Los ids 1 y 2** los tomó el primer `GET` del guion, el que espera a que la API responda: ese pedido no manda sesión, recibe una propia y la siembra con dos localidades. Por eso la sesión del paso 3 empieza en 3.
- Ruido que no es del ejemplo: `Overriding HTTP_PORTS '8080'` (la variable de la imagen; `ASPNETCORE_URLS` manda). Los `X-Sesion-Id`, los `traceId` y las fechas cambian en cada corrida. El registro trae el SQL de EF Core porque el ambiente es `Development`.

## Salida completa

```text

## 0. El SDK
$ dotnet --version
10.0.403
[rc 0]

## 1. Copia de trabajo (el código se monta en sólo lectura) y compilación
$ cp -r /src /tmp/w && cd /tmp/w && ls
Application
Contracts
Controllers
Domain
Infrastructure
MovilidadUrbana.ApiWeb.csproj
Program.cs
Properties
Sessions
appsettings.Development.json
appsettings.json
[rc 0]
$ dotnet build --nologo 2>&1 | tail -n 6

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.64
[rc 0]

## 2. La API arriba, en Development, en el puerto 5250
$ ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=http://localhost:5250 dotnet run --no-build --no-launch-profile > /tmp/api.log 2>&1 &
(la API respondió tras ~3 s)

## 3. Un GET sin ninguna credencial y sin sesión: 200, y la API asigna una sesión en X-Sesion-Id
$ curl -s -i http://localhost:5250/api/v1/localidades | tee /tmp/r1.txt
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:41 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

[{"id":3,"nombre":"Corrientes","provincia":"Corrientes","codigoPostal":"3400","habitantes":346334},{"id":4,"nombre":"Resistencia","provincia":"Chaco","codigoPostal":"3500","habitantes":291720}][rc 0]
(sesión asignada: 7cca1430a8d242778b2944d29bd28a2a)

## 4. Alta válida: 201 Created, con Location y el DTO
$ curl -s -i -X POST http://localhost:5250/api/v1/localidades -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a' -H 'Content-Type: application/json' -d '{"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1200}'
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:41 GMT
Server: Kestrel
Location: http://localhost:5250/api/v1/localidades/5
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"id":5,"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1200}[rc 0]

## 5. Falla provocada: alta con datos inválidos. 400 con ValidationProblemDetails, un error por campo
$ curl -s -i -X POST http://localhost:5250/api/v1/localidades -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a' -H 'Content-Type: application/json' -d '{"nombre":"V","provincia":"Atlántida","codigoPostal":"50","habitantes":0}'
HTTP/1.1 400 Bad Request
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:41 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"title":"La solicitud tiene datos inválidos.","status":400,"errors":{"nombre":["El nombre debe tener al menos 3 caracteres."],"codigoPostal":["El código postal debe tener 4 dígitos."],"habitantes":["Ingrese una cantidad de habitantes mayor a cero."]}}[rc 0]

## 6. Falla provocada: la misma localidad otra vez (única por provincia). 400
$ curl -s -i -X POST http://localhost:5250/api/v1/localidades -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a' -H 'Content-Type: application/json' -d '{"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1200}'
HTTP/1.1 400 Bad Request
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:41 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"title":"La solicitud tiene datos inválidos.","status":400,"errors":{"nombre":["Ya existe una localidad con ese nombre en la provincia."]}}[rc 0]

## 7. Falla provocada: cuerpo que no es JSON. 400 del enlace de modelo, antes del controlador
$ curl -s -i -X POST http://localhost:5250/api/v1/localidades -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a' -H 'Content-Type: application/json' -d 'esto no es json'
HTTP/1.1 400 Bad Request
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"$":["'e' is an invalid start of a value. Path: $ | LineNumber: 0 | BytePositionInLine: 0."],"request":["The request field is required."]},"traceId":"00-82e1edcfa10d375d4c461673f96b2911-ce2122beed01c153-00"}[rc 0]

## 8. Un id que no existe: 404 con ProblemDetails
$ curl -s -i http://localhost:5250/api/v1/localidades/9999 -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a'
HTTP/1.1 404 Not Found
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-9859e1f049b4529669ff19ec1cc0ed21-baf024fd77a8e411-00"}[rc 0]

## 9. La lista de la sesión, con la nueva al final
$ curl -s http://localhost:5250/api/v1/localidades -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a'
[{"id":3,"nombre":"Corrientes","provincia":"Corrientes","codigoPostal":"3400","habitantes":346334},{"id":4,"nombre":"Resistencia","provincia":"Chaco","codigoPostal":"3500","habitantes":291720},{"id":5,"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1200}][rc 0]

(id de Villa Ejemplo: 5)

## 9 bis. Otra sesión pide el mismo id: 404 (la sesión separa datos, pero no es identidad: cualquiera la manda)
$ curl -s -i http://localhost:5250/api/v1/localidades/5 -H 'X-Sesion-Id: otra-sesion-de-prueba'
HTTP/1.1 404 Not Found
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: otra-sesion-de-prueba

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-949486d49c2d593150324d2be1dc648d-8f1777b168bfb311-00"}[rc 0]

## 10. Modificación: 200 con el DTO nuevo
$ curl -s -i -X PUT http://localhost:5250/api/v1/localidades/5 -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a' -H 'Content-Type: application/json' -d '{"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1350}'
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"id":5,"nombre":"Villa Ejemplo","provincia":"Córdoba","codigoPostal":"5000","habitantes":1350}[rc 0]

## 11. Baja: 204, y la segunda vez 404
$ curl -s -i -X DELETE http://localhost:5250/api/v1/localidades/5 -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a'
HTTP/1.1 204 No Content
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

[rc 0]
$ curl -s -i -X DELETE http://localhost:5250/api/v1/localidades/5 -H 'X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a'
HTTP/1.1 404 Not Found
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 08:44:42 GMT
Server: Kestrel
Transfer-Encoding: chunked
X-Sesion-Id: 7cca1430a8d242778b2944d29bd28a2a

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-d8df841a4cdf5544e90ef4d5c42927a5-a34e8619731b6bea-00"}[rc 0]

## 12. Lo que no está: autenticación ni autorización en Program.cs
$ grep -n -i 'Authentication\|Authorization\|Authorize' Program.cs Controllers/*.cs || echo '(ninguna coincidencia)'
(ninguna coincidencia)
[rc 0]

## 13. El registro de la API
$ cat /tmp/api.log
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (13ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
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
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5250'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5250
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/w
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetAll", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[System.Collections.Generic.IReadOnlyList`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]]] GetAll(System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 10), @p3='?' (Size = 10), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 11), @p3='?' (Size = 5), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 32), @p1='?' (DbType = DateTimeOffset)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Sessions" ("Id", "CreatedAt")
      VALUES (@p0, @p1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type 'System.Collections.Generic.List`1[[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto, MovilidadUrbana.ApiWeb, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb) in 403.3664ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades - 200 - application/json;+charset=utf-8 450.7110ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetAll", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[System.Collections.Generic.IReadOnlyList`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]]] GetAll(System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 10), @p3='?' (Size = 10), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 11), @p3='?' (Size = 5), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 32), @p1='?' (DbType = DateTimeOffset)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Sessions" ("Id", "CreatedAt")
      VALUES (@p0, @p1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type 'System.Collections.Generic.List`1[[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto, MovilidadUrbana.ApiWeb, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb) in 153.6497ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades - 200 - application/json;+charset=utf-8 155.6025ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 POST http://localhost:5250/api/v1/localidades - application/json 89
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Create", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] Create(MovilidadUrbana.ApiWeb.Contracts.LocalidadRequest, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 13), @p3='?' (Size = 7), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing CreatedAtActionResult, writing value of type 'MovilidadUrbana.ApiWeb.Contracts.LocalidadDto'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb) in 40.0072ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 POST http://localhost:5250/api/v1/localidades - 201 - application/json;+charset=utf-8 46.8407ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 POST http://localhost:5250/api/v1/localidades - application/json 74
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Create", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] Create(MovilidadUrbana.ApiWeb.Contracts.LocalidadRequest, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing BadRequestObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ValidationProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb) in 12.1023ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 POST http://localhost:5250/api/v1/localidades - 400 - application/json;+charset=utf-8 12.5924ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 POST http://localhost:5250/api/v1/localidades - application/json 89
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Create", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] Create(MovilidadUrbana.ApiWeb.Contracts.LocalidadRequest, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing BadRequestObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ValidationProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb) in 2.0075ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 POST http://localhost:5250/api/v1/localidades - 400 - application/json;+charset=utf-8 2.2924ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 POST http://localhost:5250/api/v1/localidades - application/json 15
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Create", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] Create(MovilidadUrbana.ApiWeb.Contracts.LocalidadRequest, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing BadRequestObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ValidationProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb) in 5.6826ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Create (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 POST http://localhost:5250/api/v1/localidades - 400 - application/json;+charset=utf-8 6.0103ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades/9999 - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetById", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] GetById(Int32, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing ObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb) in 19.7514ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades/9999 - 404 - application/json;+charset=utf-8 23.9626ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetAll", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[System.Collections.Generic.IReadOnlyList`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]]] GetAll(System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type 'System.Collections.Generic.List`1[[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto, MovilidadUrbana.ApiWeb, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb) in 1.8046ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades - 200 - application/json;+charset=utf-8 2.0381ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetAll", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[System.Collections.Generic.IReadOnlyList`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]]] GetAll(System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type 'System.Collections.Generic.List`1[[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto, MovilidadUrbana.ApiWeb, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null]]'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb) in 1.4469ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetAll (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades - 200 - application/json;+charset=utf-8 1.6611ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5250/api/v1/localidades/5 - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "GetById", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] GetById(Int32, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 21)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 10), @p3='?' (Size = 10), @p4='?' (Size = 21)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 11), @p3='?' (Size = 5), @p4='?' (Size = 21)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Localidades" ("CodigoPostal", "Habitantes", "Nombre", "Provincia", "SessionId")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p0='?' (Size = 21), @p1='?' (DbType = DateTimeOffset)], CommandType='Text', CommandTimeout='30']
      INSERT INTO "Sessions" ("Id", "CreatedAt")
      VALUES (@p0, @p1);
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 21)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing ObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb) in 4.2613ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.GetById (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 GET http://localhost:5250/api/v1/localidades/5 - 404 - application/json;+charset=utf-8 4.5287ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 PUT http://localhost:5250/api/v1/localidades/5 - application/json 89
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Update (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Update", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.ActionResult`1[MovilidadUrbana.ApiWeb.Contracts.LocalidadDto]] Update(Int32, MovilidadUrbana.ApiWeb.Contracts.LocalidadRequest, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."SessionId" = @session_Id
      ORDER BY "l"."Id"
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@p5='?' (DbType = Int32), @p0='?' (Size = 4), @p1='?' (DbType = Int32), @p2='?' (Size = 13), @p3='?' (Size = 7), @p4='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      UPDATE "Localidades" SET "CodigoPostal" = @p0, "Habitantes" = @p1, "Nombre" = @p2, "Provincia" = @p3, "SessionId" = @p4
      WHERE "Id" = @p5
      RETURNING 1;
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing OkObjectResult, writing value of type 'MovilidadUrbana.ApiWeb.Contracts.LocalidadDto'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Update (MovilidadUrbana.ApiWeb) in 9.0068ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Update (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 PUT http://localhost:5250/api/v1/localidades/5 - 200 - application/json;+charset=utf-8 13.5022ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 DELETE http://localhost:5250/api/v1/localidades/5 - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Delete", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.IActionResult] Delete(Int32, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (2ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      DELETE FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
info: Microsoft.AspNetCore.Mvc.StatusCodeResult[1]
      Executing StatusCodeResult, setting HTTP status code 204
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb) in 15.7547ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 DELETE http://localhost:5250/api/v1/localidades/5 - 204 - - 19.7685ms
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 DELETE http://localhost:5250/api/v1/localidades/5 - - -
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[102]
      Route matched with {action = "Delete", controller = "Localidades"}. Executing controller action with signature System.Threading.Tasks.Task`1[Microsoft.AspNetCore.Mvc.IActionResult] Delete(Int32, System.Threading.CancellationToken) on controller MovilidadUrbana.ApiWeb.Controllers.LocalidadesController (MovilidadUrbana.ApiWeb).
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT EXISTS (
          SELECT 1
          FROM "Sessions" AS "s"
          WHERE "s"."Id" = @session_Id)
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (0ms) [Parameters=[@id='?' (DbType = Int32), @session_Id='?' (Size = 32)], CommandType='Text', CommandTimeout='30']
      SELECT "l"."Id", "l"."CodigoPostal", "l"."Habitantes", "l"."Nombre", "l"."Provincia", "l"."SessionId"
      FROM "Localidades" AS "l"
      WHERE "l"."Id" = @id AND "l"."SessionId" = @session_Id
      LIMIT 1
info: Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor[1]
      Executing ObjectResult, writing value of type 'Microsoft.AspNetCore.Mvc.ProblemDetails'.
info: Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker[105]
      Executed action MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb) in 2.1678ms
info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'MovilidadUrbana.ApiWeb.Controllers.LocalidadesController.Delete (MovilidadUrbana.ApiWeb)'
info: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/1.1 DELETE http://localhost:5250/api/v1/localidades/5 - 404 - application/json;+charset=utf-8 2.4495ms
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[rc 0]
```
