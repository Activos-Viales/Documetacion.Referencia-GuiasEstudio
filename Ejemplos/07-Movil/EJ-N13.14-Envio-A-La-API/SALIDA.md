# EJ-N13.14 · Salida

El receptor de la app en ASP.NET Core: las tres rutas que llama la app de UICascaron, con una clave de idempotencia por envío y el autor tomado del token.

## Índice

1. [Qué se corrió](#qué-se-corrió)
2. [Resultado, paso por paso](#resultado-paso-por-paso)
3. [La salida completa](#la-salida-completa)
4. [Segunda corrida: el docker run del README, un token vencido y un token sin sub](#segunda-corrida)
5. [Tercera corrida: las versiones de la guía 7 alineadas con UICascaron 0.1.5](#tercera-corrida-las-versiones-de-la-guía-7-alineadas-con-uicascaron-015)
6. [Cuarta corrida: contra UICascaron 0.2.0](#cuarta-corrida-contra-uicascaron-020)
7. [Corrida con UICascaron 0.5.0](#corrida-con-uicascaron-050)
8. [Corrida con UICascaron 0.5.3](#corrida-con-uicascaron-053)
9. [La ruta de fotos](#la-ruta-de-fotos)

## Qué se corrió

- **Fecha:** 2026-12-09, de 18:06:54 a 18:07:43 UTC (15:06 a 15:07, hora de Argentina). Es la segunda corrida completa del mismo día. La primera, de 18:04:28 a 18:05:45 UTC, dio los mismos resultados, y su restauración bajó los paquetes de nuget.org en 9,85 s. Esta usó la caché que había dejado aquella.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, con digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`, leído de la imagen local con `docker image inspect` el mismo día. `dotnet --version` da `10.0.403`, y `curl`, `8.5.0`.
- **Paquetes:** `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Microsoft.EntityFrameworkCore.Sqlite` 10.0.11, más los de prueba de la raíz (`Microsoft.AspNetCore.Mvc.Testing` 10.0.11, NUnit 4.3.2, `NUnit3TestAdapter` 5.0.0 y `Microsoft.NET.Test.Sdk` 17.14.0). Las versiones resueltas están en el paso 1.
- **El `Directory.Packages.props` de la guía 7** (`Ejemplos/07-Movil/`) importa el de la raíz y fija con `Update` las dos versiones de la guía: WebAssembly y Sqlite, las dos 10.0.11.
  - Lo que prueba esta corrida: el archivo se importa, porque si no, JwtBearer no tendría versión y la restauración fallaría; y la restauración no da ningún aviso NU16xx, NU1605 incluido.
  - Lo que no prueba: que `Update` gane sobre la raíz, porque hoy las dos dicen 10.0.11 para estos paquetes.
- **Contenedor:** uno solo, con el SDK, sin red publicada (el receptor escucha en `localhost:5080` dentro del contenedor, y los `curl` corren en el mismo contenedor). El repositorio se montó en sólo lectura y se copió a una carpeta de trabajo, `/tmp/w`, con la misma estructura: `global.json`, el `Directory.Packages.props` de la raíz, el de `Ejemplos/07-Movil/` y esta carpeta. Las rutas `/tmp/w/…` de la salida son esa copia.

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/rg:ro \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash   # y adentro, la copia a /tmp/w y las órdenes de abajo
```

- **El receptor en marcha** (paso 4): `dotnet run -c Release --no-build --launch-profile http`. El perfil `http` (`Properties/launchSettings.json`) pone el entorno `Development` y la dirección `http://localhost:5080`. En `Development` se leen los secretos de usuario, donde `dotnet user-jwts` dejó la clave que firma los tokens.
- **Lo tapado:** cada token aparece como `$TOKEN`, también el de `agente.sur`. Eran tokens de desarrollo firmados con una clave que se creó en el contenedor y se borró con él. La parte del medio del de `agente.norte` está decodificada en el paso 4, sin la firma.
- **Las fallas provocadas** (pasos 5 y 6) cambian una línea con `sed` en la copia de trabajo, y el `diff` muestra cada cambio. El paso 7 los deshace con `cp`, y `cmp` contra el repositorio da rc 0 en los dos archivos.
- **`dotnet user-jwts create`** reescribió `appsettings.Development.json` con el mismo contenido que trae el repositorio: el `diff` del paso 4 muestra sólo el salto de línea del final.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet restore` de la solución | 0 | 0 avisos NU16xx; Sqlite 10.0.11 con EF Core y Relational 10.0.11; JwtBearer 10.0.16 |
| 2 | `dotnet build -c Release` | 0 | 0 avisos, 0 errores |
| 3 | `dotnet test` | 0 | 10 de 10 en verde |
| 4a | el mismo `POST /acciones/hallazgos.alta` dos veces | 0 y 0 | 201 «nuevo» y 200 «repetido», con la misma `recibidoEl` |
| 4b | `GET /envios` | 0 | un registro |
| 4c | sin token | 0 | 401, con `WWW-Authenticate: Bearer` |
| 4d | la misma clave con el token de `agente.sur` | 0 | 403 «la clave pertenece a otra identidad» |
| 4e | la misma clave con otro cuerpo (`banquina`) | 0 | 409 «la clave ya se usó con otro envío» |
| 4f | `POST /respuestas` dos veces | 0 y 0 | 201 y 200 |
| 4g | `GET /referencias/plan` y `/referencias/zonas` | 0 y 0 | 200 con `"version": 3`, y 404 |
| 4h | `GET /envios` al final | 0 | dos registros: la acción y la respuesta |
| 5 | falla A: sin la búsqueda previa | 0 | 10 de 10 en verde; el índice único frena cada `INSERT` repetido (`SQLite Error 19`) y el receptor lo trata como reenvío |
| 6 | falla B: sin la búsqueda y sin el índice único | 1 | 5 de 10 fallan; con `curl`, el mismo envío dos veces da 201 y 201, y `GET /envios` lista dos registros con la misma clave |
| 7 | se deshacen las fallas | 0 | `cmp` rc 0 en los dos archivos; 10 de 10 en verde |

**Segunda corrida** (ver «Segunda corrida» al final):

| Caso | Qué | Resultado |
| --- | --- | --- |
| README | la orden `docker run` del README, con el repositorio montado con escritura, y las órdenes del lector | 10 de 10; 201 «nuevo» y 200 «repetido»; un registro. En la carpeta del proyecto quedan `bin/`, `obj/` y `envios.db` (con el receptor en marcha, también `envios.db-shm` y `envios.db-wal`) |
| token vencido | un token firmado con la misma clave, con `exp` una hora antes | 401, `WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at …"` |
| token sin `sub` | un token válido, firmado con la misma clave, sin `sub` | 500: `InvalidOperationException: El token no trae «sub»: sin autor no se escribe.` El mismo token con `sub` da 200 |

**La falla A, por dentro.** El registro de EF Core de esa corrida muestra, por cada `INSERT` repetido:

```text
      INSERT INTO "Envios" ("Autor", "Clave", "Cuerpo", "RecibidoEl", "Ruta")
      VALUES (@p0, @p1, @p2, @p3, @p4)
      RETURNING "Id";
---> Microsoft.Data.Sqlite.SqliteException (0x80004005): SQLite Error 19: 'UNIQUE constraint failed: Envios.Clave'.
```

El receptor captura esa excepción (`DbUpdateException`), lee lo que guardó el otro pedido y responde como a un reenvío. Por eso las pruebas siguen en verde: lo que garantiza que no haya duplicados es el índice, no la búsqueda.

## La salida completa

Las líneas `$` muestran cada orden. Las que imprime la función del guion pierden las comillas: los encabezados de `curl` van entre comillas, como en el README. `[rc n]` es el código de salida. Las salidas de `dotnet test` van filtradas a las líneas de cada prueba y al total. En el paso 5, las líneas `Failed executing DbCommand` son del registro de EF Core, no de las pruebas. Las líneas `$` que terminan en «(del guion; no imprime)» son órdenes que el guion corrió sin mostrarlas: en el paso 4, la espera y el `kill`; en el paso 6, la base nueva, la espera y el `kill`. Se suman para que la salida tenga todas sus órdenes; no producen salida.

```text

=================== PASO 0 · entorno (18:06:54 UTC)
$ dotnet --version
10.0.403
[rc 0]
$ curl --version
curl 8.5.0 (x86_64-pc-linux-gnu) libcurl/8.5.0 OpenSSL/3.0.13 zlib/1.3 brotli/1.1.0 zstd/1.5.5 libidn2/2.3.7 libpsl/0.21.2 (+libidn2/2.3.7) libssh/0.10.6/openssl/zlib nghttp2/1.59.0 librtmp/2.3 OpenLDAP/2.6.10
Wed Dec  9 18:06:54 UTC 2026

=================== PASO 1 · restore: la sonda del props anidado (NU1605) (18:06:54 UTC)
$ dotnet restore EJ-N13.14-Envio-A-La-API.slnx
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 1.06 sec).
  Restored /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 1.06 sec).
[rc 0]
-- avisos NU16xx en la restauración:
0
$ dotnet list tests/EJ-N13.14.Hallazgos.Receptor.Tests package --include-transitive
   Top-level Package                       Requested   Resolved
   > Microsoft.AspNetCore.Mvc.Testing      10.0.11     10.0.11 
   > Microsoft.NET.Test.Sdk                17.14.0     17.14.0 
   > NUnit                                 4.3.2       4.3.2   
   > NUnit3TestAdapter                     5.0.0       5.0.0   
   Transitive Package                                             Resolved
   > Microsoft.AspNetCore.Authentication.JwtBearer                10.0.16 
   > Microsoft.Data.Sqlite.Core                                   10.0.11 
   > Microsoft.EntityFrameworkCore                                10.0.11 
   > Microsoft.EntityFrameworkCore.Abstractions                   10.0.11 
   > Microsoft.EntityFrameworkCore.Analyzers                      10.0.11 
   > Microsoft.EntityFrameworkCore.Relational                     10.0.11 
   > Microsoft.EntityFrameworkCore.Sqlite                         10.0.11 
   > Microsoft.EntityFrameworkCore.Sqlite.Core                    10.0.11 
$ dotnet list src/EJ-N13.14.Hallazgos.Receptor package --include-transitive
   Top-level Package                                    Requested   Resolved
   > Microsoft.AspNetCore.Authentication.JwtBearer      10.0.16     10.0.16 
   > Microsoft.EntityFrameworkCore.Sqlite               10.0.11     10.0.11 
   Transitive Package                                     Resolved
   > Microsoft.Data.Sqlite.Core                           10.0.11 
   > Microsoft.EntityFrameworkCore                        10.0.11 
   > Microsoft.EntityFrameworkCore.Relational             10.0.11 
   > Microsoft.EntityFrameworkCore.Sqlite.Core            10.0.11 

=================== PASO 2 · build (18:07:00 UTC)
$ dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.11

=================== PASO 3 · pruebas (18:07:10 UTC)
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build --logger "console;verbosity=normal"
[rc 0]
  Passed Dos_claves_distintas_son_dos_registros [1 s]
  Passed Dos_envios_a_la_vez_con_la_misma_clave_dejan_un_registro [71 ms]
  Passed El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro [79 ms]
  Passed El_encabezado_y_el_cuerpo_tienen_que_decir_la_misma_clave [60 ms]
  Passed El_mismo_envio_dos_veces_deja_un_registro [413 ms]
  Passed La_clave_de_otra_identidad_es_403 [50 ms]
  Passed La_misma_clave_con_otro_cuerpo_es_409 [89 ms]
  Passed Las_referencias_vienen_con_su_version [43 ms]
  Passed Sin_token_es_401_y_no_escribe [44 ms]
  Passed Una_respuesta_enviada_dos_veces_deja_un_registro [80 ms]
Test Run Successful.
Total tests: 10
     Passed: 10

=================== PASO 4 · el receptor en marcha y los curl (18:07:14 UTC)
$ TOKEN=$(dotnet user-jwts create --name agente.norte --output token)
[rc 0] (token de 313 caracteres)
$ TOKEN_SUR=$(dotnet user-jwts create --name agente.sur --output token)
[rc 0]
-- lo que user-jwts cambió en appsettings.Development.json:
12c12
< }
---
> }
\ No newline at end of file
-- los claims del token (la parte del medio, decodificada):
{"unique_name":"agente.norte","sub":"agente.norte","jti":"9b95f5f4","aud":"http://localhost:5080","nbf":1796839635,"exp":1804615635,"iat":1796839635,"iss":"dotnet-user-jwts"}
$ dotnet run -c Release --no-build --launch-profile http &
$ PID=$!   # (del guion; no imprime)
$ for i in $(seq 1 60); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done   # (del guion; no imprime)
$ curl -s http://localhost:5080/salud
{"estado":"ok"}[rc 0]


-- 4a. el mismo envío dos veces
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -H Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01 -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"nuevo"}[rc 0]

$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -H Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01 -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"repetido"}[rc 0]


-- 4b. lo que quedó guardado
$ curl -s http://localhost:5080/envios -H Authorization: Bearer $TOKEN
[{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"guardado"}][rc 0]


-- 4c. sin token
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
HTTP/1.1 401 Unauthorized
Content-Length: 0
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel
WWW-Authenticate: Bearer

[rc 0]


-- 4d. la misma clave desde otra identidad
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"detail":"la clave pertenece a otra identidad"}[rc 0]


-- 4e. la misma clave con otro cuerpo
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo-otro-cuerpo.json
HTTP/1.1 409 Conflict
Content-Type: application/problem+json
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.10","title":"Conflict","status":409,"detail":"la clave ya se usó con otro envío"}[rc 0]


-- 4f. una respuesta de formulario, dos veces
$ curl -s -o /dev/null -w %{http_code}\n -X POST http://localhost:5080/respuestas -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/respuesta.json
201
[rc 0]
$ curl -s -o /dev/null -w %{http_code}\n -X POST http://localhost:5080/respuestas -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/respuesta.json
200
[rc 0]

-- 4g. datos de referencia
$ curl -s -i http://localhost:5080/referencias/plan -H Authorization: Bearer $TOKEN
HTTP/1.1 200 OK
Content-Length: 109
Content-Type: application/json
Date: Wed, 09 Dec 2026 18:07:19 GMT
Server: Kestrel

{
  "version": 3,
  "datos": {
    "fecha": "2026-12-09",
    "tramos": [ "RN99990020", "RN99990030" ]
  }
}
[rc 0]

$ curl -s -o /dev/null -w %{http_code}\n http://localhost:5080/referencias/zonas -H Authorization: Bearer $TOKEN
404
[rc 0]

-- 4h. al final, lo de agente.norte
$ curl -s http://localhost:5080/envios -H Authorization: Bearer $TOKEN
[{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.200941+00:00","estado":"guardado"},{"clave":"8a1d4e7b-2c3f-4a5b-8c9d-0e1f2a3b4c5d","ruta":"respuestas","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:19.4652675+00:00","estado":"guardado"}][rc 0]

$ kill $PID; wait $PID 2>/dev/null   # (del guion; no imprime)
-- registro del receptor:
Using launch settings from /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/Properties/launchSettings.json...
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.Hosting.Diagnostics[15]
      Overriding HTTP_PORTS '8080' and HTTPS_PORTS ''. Binding to values defined by URLS instead 'http://localhost:5080'.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

=================== PASO 5 · falla A: sin la búsqueda previa (queda el índice único) (18:07:19 UTC)
$ sed -i "s|var existente = await db.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.Clave == clave, ct);|EnvioRecibido? existente = null;|" src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs
$ diff /tmp/Registro.orig src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs
18c18
<         var existente = await db.Envios.AsNoTracking().SingleOrDefaultAsync(e => e.Clave == clave, ct);
---
>         EnvioRecibido? existente = null;
[rc 1]
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --logger "console;verbosity=normal"
[rc 0]
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 240), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 240), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 240), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 240), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 10), @p1='?' (Size = 3), @p2='?' (Size = 240), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
  Passed Dos_claves_distintas_son_dos_registros [1 s]
  Passed Dos_envios_a_la_vez_con_la_misma_clave_dejan_un_registro [116 ms]
  Passed El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro [59 ms]
  Passed El_encabezado_y_el_cuerpo_tienen_que_decir_la_misma_clave [269 ms]
  Passed El_mismo_envio_dos_veces_deja_un_registro [35 ms]
  Passed La_clave_de_otra_identidad_es_403 [41 ms]
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 243), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 23)], CommandType='Text', CommandTimeout='30']
  Passed La_misma_clave_con_otro_cuerpo_es_409 [1 s]
      Failed executing DbCommand (0ms) [Parameters=[@p0='?' (Size = 12), @p1='?' (Size = 3), @p2='?' (Size = 184), @p3='?' (DbType = DateTimeOffset), @p4='?' (Size = 10)], CommandType='Text', CommandTimeout='30']
  Passed Las_referencias_vienen_con_su_version [761 ms]
  Passed Sin_token_es_401_y_no_escribe [1 s]
  Passed Una_respuesta_enviada_dos_veces_deja_un_registro [67 ms]
Test Run Successful.
Total tests: 10
     Passed: 10

=================== PASO 6 · falla B: sin la búsqueda y sin el índice único (18:07:28 UTC)
$ sed -i "s|envio.HasIndex(e => e.Clave).IsUnique();|envio.HasIndex(e => e.Clave);|" src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs
$ diff /tmp/Contexto.orig src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs
29c29
<         envio.HasIndex(e => e.Clave).IsUnique();
---
>         envio.HasIndex(e => e.Clave);
[rc 1]
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --logger "console;verbosity=normal"
[rc 1]
  Passed Dos_claves_distintas_son_dos_registros [1 s]
  Failed Dos_envios_a_la_vez_con_la_misma_clave_dejan_un_registro [242 ms]
  Expected: 1
  But was:  4
  Passed El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro [80 ms]
  Passed El_encabezado_y_el_cuerpo_tienen_que_decir_la_misma_clave [84 ms]
  Failed El_mismo_envio_dos_veces_deja_un_registro [39 ms]
  Expected: OK
  But was:  Created
  Failed La_clave_de_otra_identidad_es_403 [34 ms]
  Expected: Forbidden
  But was:  Created
  Failed La_misma_clave_con_otro_cuerpo_es_409 [55 ms]
  Expected: Conflict
  But was:  Created
  Passed Las_referencias_vienen_con_su_version [32 ms]
  Passed Sin_token_es_401_y_no_escribe [40 ms]
  Failed Una_respuesta_enviada_dos_veces_deja_un_registro [45 ms]
  Expected: OK
  But was:  Created
Test Run Failed.
Total tests: 10
     Passed: 5
     Failed: 5
-- y con curl, sobre una base nueva:
$ cd src/EJ-N13.14.Hallazgos.Receptor   # (del guion; no imprime)
$ ConnectionStrings__Envios="Data Source=/tmp/falla.db" dotnet run -c Release --no-build --launch-profile http &   # (del guion; no imprime)
$ PID=$!   # (del guion; no imprime)
$ for i in $(seq 1 60); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done   # (del guion; no imprime)
$ curl -s -o /dev/null -w %{http_code}\n -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
201
[rc 0]
$ curl -s -o /dev/null -w %{http_code}\n -X POST http://localhost:5080/acciones/hallazgos.alta -H Authorization: Bearer $TOKEN -H Content-Type: application/json -d @/tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/pedidos/hallazgo.json
201
[rc 0]
$ curl -s http://localhost:5080/envios -H Authorization: Bearer $TOKEN
[{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:36.5372509+00:00","estado":"guardado"},{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T18:07:36.8258462+00:00","estado":"guardado"}][rc 0]
$ kill $PID; wait $PID 2>/dev/null   # (del guion; no imprime)


=================== PASO 7 · se deshacen las fallas (18:07:37 UTC)
$ cmp /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs /rg/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/Envios/RegistroDeEnvios.cs
[rc 0]
$ cmp /tmp/w/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs /rg/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/Envios/EnviosDbContext.cs
[rc 0]
A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 3 s - Hallazgos.Receptor.Tests.dll (net10.0)
Wed Dec  9 18:07:43 UTC 2026
FIN
```

<a id="segunda-corrida"></a>
## Segunda corrida: el `docker run` del README, un token vencido y un token sin `sub`

- **Fecha:** 2026-12-09, de 23:40:13 a 23:41:19 UTC (el README, el token sin `sub` y el primer intento del vencido) y de 23:50:59 a 23:51:39 UTC (el vencido).
- **La orden del README, tal cual, salvo tres cosas.** Se corrió `docker run --rm -v "$PWD":/repo -w /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/dotnet/sdk:10.0.403`, con el montaje con escritura. Las diferencias: sin `-it` (las órdenes las corre un guion, montado aparte en sólo lectura junto con el programa de firma); `$PWD` es una copia del repositorio con su misma estructura (`global.json`, los dos `Directory.Packages.props` y esta carpeta), para no escribir en el clon de trabajo; y un nombre de contenedor. Adentro, las órdenes son las del lector (U-N13.6, «Cómo se corre»), con las salidas filtradas a lo que importa.
- **El token vencido.** `dotnet user-jwts create --not-before … --expires-on …` con fechas en formato `2026-12-09T21:51:03Z` responde «The date provided for '--not-before' could not be parsed» y no emite nada: en la primera corrida, la variable quedó vacía y el `curl` mandó un encabezado roto (400, sin cuerpo; no cuenta). Por eso el vencido se firmó aparte, con la clave que `dotnet user-jwts` dejó en los secretos de usuario de esa máquina de prueba (no se muestra), igual que el token sin `sub`: un programa de C# de diez líneas, `dotnet run firmar.cs`, que arma un JWT HS256 con el mismo emisor y la misma audiencia. Los controles: el token vigente de `user-jwts` da 200, y el firmado aparte con `sub` da 200. La firma aparte vale; lo único que cambia es lo que se prueba.
- **Lo tapado:** los tokens no se imprimen; de los firmados aparte va la parte del medio, decodificada, sin la firma.

```text
pwd: /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API · usuario 1000:1000 · HOME=/tmp · 2026-12-09T23:40:13Z
$ dotnet --version
10.0.403
[rc 0]
$ dotnet restore EJ-N13.14-Envio-A-La-API.slnx 2>&1 | tail -3
  Determining projects to restore...
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 18 sec).
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 17.99 sec).
[rc 0]
$ dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore 2>&1 | tail -5
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.05
[rc 0]
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 8 s - Hallazgos.Receptor.Tests.dll (net10.0)
[rc 0]
$ cd src/EJ-N13.14.Hallazgos.Receptor
[rc 0]
$ TOKEN=$(dotnet user-jwts create --name agente.norte --output token)
[rc 0] (token de 313 caracteres)
$ dotnet run -c Release --no-build --launch-profile http &
$ PID=$!
$ for i in $(seq 1 60); do curl -sf http://localhost:5080/salud >/dev/null && break; sleep 1; done
[a la vuelta 2, /salud contestó]
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -H "Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01" -d @../../pedidos/hallazgo.json | grep -E "^HTTP|resultado|recibidoEl" ; echo
HTTP/1.1 201 Created
{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T23:40:51.7480979+00:00","estado":"nuevo"}

[rc 0]
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" -H "Idempotency-Key: 3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01" -d @../../pedidos/hallazgo.json | grep -E "^HTTP|resultado|recibidoEl" ; echo
HTTP/1.1 200 OK
{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T23:40:51.7480979+00:00","estado":"repetido"}

[rc 0]
$ curl -s http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"; echo
[{"clave":"3f6c2a9e-0b1d-4c7a-9e2f-5d8b1a4c7e01","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-09T23:40:51.7480979+00:00","estado":"guardado"}]
[rc 0]

== H7: un token vencido (emitido por user-jwts con vigencia en el pasado)
$ VENCIDO=$(dotnet user-jwts create --name agente.norte --not-before 2026-12-09T21:40:51Z --expires-on 2026-12-09T22:40:51Z --output token)
[rc 0] (251 caracteres)
-- su vigencia (la parte del medio, decodificada, sólo nbf y exp):
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $VENCIDO" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json | grep -E "^HTTP|^WWW-Authenticate|^Content-Length"
HTTP/1.1 400 Bad Request
Content-Length: 0
[rc 0]

== H8: un token válido sin «sub», firmado con la misma clave de user-jwts (y su control, con «sub»)
(clave de firma leída de la máquina de prueba: 44 caracteres; no se muestra)
[firmar con-sub rc 0]
[firmar sin-sub rc 0]
-- la parte del medio de cada uno, decodificada:
{"unique_name":"agente.norte","sub":"agente.norte","aud":"http://localhost:5080","iss":"dotnet-user-jwts","nbf":1796859618,"iat":1796859618,"exp":1796860278}
{"unique_name":"agente.norte","aud":"http://localhost:5080","iss":"dotnet-user-jwts","nbf":1796859619,"iat":1796859619,"exp":1796860279}
-- control, con «sub»:
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $CON" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json | grep -E "^HTTP|resultado"
HTTP/1.1 200 OK
[rc 0]
-- sin «sub»:
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $SIN" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json | head -3
HTTP/1.1 500 Internal Server Error
Content-Type: text/plain; charset=utf-8
Date: Wed, 09 Dec 2026 23:41:18 GMT
[rc 0]
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5080/envios -H "Authorization: Bearer $SIN"
500
[rc 0]
-- lo que anotó el receptor:
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      System.InvalidOperationException: El token no trae «sub»: sin autor no se escribe.
fail: Microsoft.AspNetCore.Diagnostics.DeveloperExceptionPageMiddleware[1]
      System.InvalidOperationException: El token no trae «sub»: sin autor no se escribe.

== H3: lo que quedó en la carpeta del proyecto, con el receptor en marcha y después de pararlo
$ ls -la | grep -E "envios|bin|obj"
drwxr-xr-x 3 ubuntu ubuntu  4096 Dec  9 23:40 bin
-rw-r--r-- 1 ubuntu ubuntu  4096 Dec  9 23:40 envios.db
-rw-r--r-- 1 ubuntu ubuntu 32768 Dec  9 23:40 envios.db-shm
-rw-r--r-- 1 ubuntu ubuntu 28872 Dec  9 23:40 envios.db-wal
drwxr-xr-x 3 ubuntu ubuntu  4096 Dec  9 23:40 obj
[rc 0]
$ kill $PID; wait $PID 2>/dev/null; true
[rc 0]
$ ls -la | grep -E "envios"
-rw-r--r-- 1 ubuntu ubuntu 16384 Dec  9 23:41 envios.db
[rc 0]
$ git --version 2>/dev/null || echo "sin git en la imagen"
git version 2.43.0
[rc 0]
FIN 2026-12-09T23:41:19Z
```

```text
pwd: /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API · 2026-12-09T23:50:59Z
$ cd src/EJ-N13.14.Hallazgos.Receptor
[rc 0]
(token vigente: 313 caracteres, 2 puntos)
$ VENCIDO=$(dotnet user-jwts create --name agente.norte --not-before 2026-12-09T21:51:03Z --expires-on 2026-12-09T22:51:03Z --output token)
[rc 0] stdout: 1 línea(s), 0 caracteres, 0 puntos; stderr: 252 bytes
-- no tiene forma de JWT; lo que dijo:

The date provided for '--not-before' could not be parsed. Dates must consist of a date and can include an optional timestamp.
The date provided for '--expires-on' could not be parsed. Dates must consist of a date and can include an optional timestamp.
[firmar vencido rc 0]
-- la parte del medio del vencido firmado aparte, decodificada:
{"unique_name":"agente.norte","sub":"agente.norte","aud":"http://localhost:5080","iss":"dotnet-user-jwts","nbf":1796853097,"iat":1796853097,"exp":1796856697}
[/salud contestó a la vuelta 2]
-- control: el token vigente
$ curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5080/envios -H "Authorization: Bearer $TOKEN"
200
[rc 0]
-- el vencido firmado aparte (exp hace una hora, con «sub»)
$ curl -s -i -X POST http://localhost:5080/acciones/hallazgos.alta -H "Authorization: Bearer $FIRMADO" -H "Content-Type: application/json" -d @../../pedidos/hallazgo.json | grep -E "^HTTP|^WWW-Authenticate"
HTTP/1.1 401 Unauthorized
WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 22:51:37'"
[rc 0]
FIN 2026-12-09T23:51:39Z
```

## Tercera corrida: las versiones de la guía 7 alineadas con UICascaron 0.1.5

- **Qué cambió.** `Ejemplos/07-Movil/Directory.Packages.props` toma las versiones de `Demo/Directory.Build.props` de UICascaron `v0.1.5` (`492255b`), la versión que instala el lector: `Microsoft.AspNetCore.Components.WebAssembly` pasa de 10.0.11 a 10.0.16 (`VersionAspNetCore`), y `Microsoft.EntityFrameworkCore.Sqlite` sigue en 10.0.11 (`VersionEfCore`). Su comentario declara la versión de UICascaron y la diferencia con el `Directory.Packages.props` de la raíz, que no cambia.
- **El aviso de la primera restauración.** Con ese cambio solo, la restauración da `NU1903`: «Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability», en los dos proyectos. El paquete no lo nombra ningún proyecto: llega con JwtBearer, por `Microsoft.IdentityModel.Tokens` 8.19.2, que pide 10.0.2 (`obj/project.assets.json` del receptor). Un `PackageVersion` no fija un paquete transitivo, porque la raíz no activa el fijado transitivo.
- **El arreglo**, el mismo que UICascaron `v0.1.5` en `Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj`: un `PackageReference` directo a `Microsoft.Bcl.Cryptography` en el proyecto del receptor, con un comentario que dice por qué, y la versión 10.0.16 declarada con `Include` en `Ejemplos/07-Movil/Directory.Packages.props` (la raíz no lo declara). El proyecto de pruebas lo recibe por la referencia al receptor.
- **Lo que no prueba esta corrida:** ninguno de los dos proyectos usa `Microsoft.AspNetCore.Components.WebAssembly` (`grep -rln WebAssembly` en los `.csproj`, `.props` y `.cs` de esta carpeta: nada). La versión 10.0.16 de ese paquete no se restaura ni se compila acá.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb7462…`, la de las corridas anteriores. Recursos: 2 CPU y 4 GB de memoria.
- **Dónde:** como en la primera corrida, una copia del repositorio con su misma estructura (`global.json`, los dos `Directory.Packages.props` y esta carpeta), montada en `/repo` con escritura; caché NuGet vacía en cada contenedor.
- **Fecha:** 2026-12-11, 02:08:42 a 02:09:09 UTC (sin el arreglo) y 02:09:38 a 02:09:57 UTC (con el arreglo).

| Corrida | Restauración | Build | Pruebas |
| --- | --- | --- | --- |
| Sin el arreglo | rc 0, 2 avisos `NU1903` (`Microsoft.Bcl.Cryptography` 10.0.2); sin NU1605 | rc 0, 2 avisos, 0 errores | rc 0, 10 de 10 |
| Con el arreglo | rc 0, sin avisos: ni NU1605 ni NU1903 | rc 0, 0 avisos, 0 errores | rc 0, 10 de 10 |

Con el arreglo, el receptor resuelve JwtBearer 10.0.16, `Microsoft.Bcl.Cryptography` 10.0.16, Sqlite 10.0.11 y EF Core 10.0.11.

### Las órdenes, como las corre el lector

```bash
dotnet restore EJ-N13.14-Envio-A-La-API.slnx    # sin NU1605 ni NU1903
dotnet test EJ-N13.14-Envio-A-La-API.slnx       # 10 pruebas
```

### Diferencias entre la corrida y las órdenes del lector

- Las órdenes corrieron con un guion, en un contenedor sin `-it`, con `--user` y `HOME=/tmp`, sobre la copia del repositorio. El guion separa `restore`, `build` y `test` y suma `dotnet list package --include-transitive`; `dotnet test` del lector hace los tres pasos en uno.
- La cadena de dependencias de `Microsoft.Bcl.Cryptography` se leyó de `obj/project.assets.json` después de la corrida, fuera del contenedor.

```bash
#!/usr/bin/env bash
set -u
cd /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API
echo "pwd: $(pwd) · $(id -u):$(id -g) · $(date -u +%FT%TZ)"
echo '$ dotnet --version'; dotnet --version
echo '$ dotnet restore EJ-N13.14-Envio-A-La-API.slnx'; dotnet restore EJ-N13.14-Envio-A-La-API.slnx; echo "[rc $?]"
echo '$ dotnet list src/EJ-N13.14.Hallazgos.Receptor package --include-transitive | grep -E "JwtBearer|Sqlite|Bcl.Cryptography|EntityFrameworkCore |WebAssembly"'
dotnet list src/EJ-N13.14.Hallazgos.Receptor package --include-transitive | grep -E "JwtBearer|Sqlite|Bcl.Cryptography|EntityFrameworkCore |WebAssembly"
echo '$ dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore 2>&1 | tail -5'; dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore 2>&1 | tail -5; echo "[rc ${PIPESTATUS[0]}]"
echo '$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build 2>&1 | tail -3'; dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build 2>&1 | tail -3; echo "[rc ${PIPESTATUS[0]}]"
echo "FIN $(date -u +%FT%TZ)"
```

### Salida completa

#### Sin el arreglo

```text
pwd: /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API · 1000:1000 · 2026-12-11T02:08:42Z
$ dotnet --version
10.0.403
$ dotnet restore EJ-N13.14-Envio-A-La-API.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj : warning NU1903: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/EJ-N13.14-Envio-A-La-API.slnx]
/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj : warning NU1903: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg [/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/EJ-N13.14-Envio-A-La-API.slnx]
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 9.56 sec).
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 9.54 sec).
[rc 0]
$ dotnet list src/EJ-N13.14.Hallazgos.Receptor package --include-transitive | grep -E "JwtBearer|Sqlite|Bcl.Cryptography|EntityFrameworkCore |WebAssembly"
/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj : warning NU1903: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg
   > Microsoft.AspNetCore.Authentication.JwtBearer      10.0.16     10.0.16 
   > Microsoft.EntityFrameworkCore.Sqlite               10.0.11     10.0.11 
   > Microsoft.Bcl.Cryptography                           10.0.2  
   > Microsoft.Data.Sqlite.Core                           10.0.11 
   > Microsoft.EntityFrameworkCore                        10.0.11 
   > Microsoft.EntityFrameworkCore.Sqlite.Core            10.0.11 
$ dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore 2>&1 | tail -5
/repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj : warning NU1903: Package 'Microsoft.Bcl.Cryptography' 10.0.2 has a known high severity vulnerability, https://github.com/advisories/GHSA-jhxf-6qff-p2jg
    2 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.36
[rc 0]
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 3 s - Hallazgos.Receptor.Tests.dll (net10.0)
[rc 0]
FIN 2026-12-11T02:09:09Z
```

#### Con el arreglo

```text
pwd: /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API · 1000:1000 · 2026-12-11T02:09:38Z
$ dotnet --version
10.0.403
$ dotnet restore EJ-N13.14-Envio-A-La-API.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 7.18 sec).
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 7.19 sec).
[rc 0]
$ dotnet list src/EJ-N13.14.Hallazgos.Receptor package --include-transitive | grep -E "JwtBearer|Sqlite|Bcl.Cryptography|EntityFrameworkCore |WebAssembly"
   > Microsoft.AspNetCore.Authentication.JwtBearer      10.0.16     10.0.16 
   > Microsoft.Bcl.Cryptography                         10.0.16     10.0.16 
   > Microsoft.EntityFrameworkCore.Sqlite               10.0.11     10.0.11 
   > Microsoft.Data.Sqlite.Core                           10.0.11 
   > Microsoft.EntityFrameworkCore                        10.0.11 
   > Microsoft.EntityFrameworkCore.Sqlite.Core            10.0.11 
$ dotnet build EJ-N13.14-Envio-A-La-API.slnx -c Release --no-restore 2>&1 | tail -5
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.96
[rc 0]
$ dotnet test EJ-N13.14-Envio-A-La-API.slnx -c Release --no-build 2>&1 | tail -3
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 1 s - Hallazgos.Receptor.Tests.dll (net10.0)
[rc 0]
FIN 2026-12-11T02:09:57Z
```

## Cuarta corrida: contra UICascaron 0.2.0

- **Qué se comparó.** Las versiones que este ejemplo toma de UICascaron no cambian de la 0.1.5 a la 0.2.0: `git diff --stat v0.1.5 v0.2.0 -- Demo/Directory.Build.props Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj Demo/global.json` no lista ningún archivo. `Microsoft.AspNetCore.Components.WebAssembly` 10.0.16, Sqlite 10.0.11 y `Microsoft.Bcl.Cryptography` 10.0.16 siguen siendo las de la versión que instala el lector. Lo único que queda viejo en `Ejemplos/07-Movil/Directory.Packages.props` (L5, L17, L24 y L26) y en `src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj` (L20) es el texto «UICascaron v0.1.5» de los comentarios y las etiquetas: esta corrida no los cambió.
- **El contrato.** `POST /respuestas` no cambia de forma en la 0.2.0. El ingreso `Api` de la 0.2.0 emite tokens opacos con dueño `api:{id}`; este ejemplo valida un JWT con `sub`, que corresponde al ingreso `Oidc`. Que un receptor propio acepte los tokens del ingreso `Api` queda SIN VERIFICAR.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, id `212fe4cb7462`, la de las corridas anteriores. Recursos: 2 CPU y 4 GB. Caché NuGet vacía.
- **Dónde:** una copia del repositorio con su misma estructura (`global.json`, los dos `Directory.Packages.props` y esta carpeta, sin `bin/` ni `obj/`), montada en `/repo`, con `--user` y `HOME=/tmp`, sin `-it`.
- **Fecha:** 2026-12-18, de 16:06:43 a 16:07:02 UTC.

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| Restaurar | `dotnet restore EJ-N13.14-Envio-A-La-API.slnx` | Los dos proyectos, sin `NU1605` ni `NU1903` | 0 |
| Probar | `dotnet test EJ-N13.14-Envio-A-La-API.slnx --no-restore` | 10 de 10; ninguna línea con `warn` ni `error` | 0 |

Las órdenes del lector son las de la tercera corrida, sin cambios. **Diferencias:** las órdenes corrieron con un guion que filtra la salida de `dotnet test` con `grep -E 'Advertencia|Errores|Correctas|Con error|Total|warn|error'`. «An issue was encountered verifying workloads» es un aviso de la imagen del SDK, como en EJ-N13.1, §5.

```text
##### 2026-12-18T16:06:43Z dotnet --version
10.0.403
##### dotnet restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 6.93 sec).
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 6.93 sec).
rc=0
##### dotnet test
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 1 s - Hallazgos.Receptor.Tests.dll (net10.0)
rc=0
##### fin 2026-12-18T16:07:02Z
```

## Corrida con UICascaron 0.5.0

- **Qué se comparó.** Las versiones que este ejemplo toma de UICascaron no cambian de la 0.2.0 a la 0.5.0: `git diff --stat v0.2.0 v0.5.0 -- Demo/Directory.Build.props Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj Demo/global.json` no lista ningún archivo (rc 0). En `Ejemplos/07-Movil/Directory.Packages.props` y en el comentario del `.csproj` del receptor (L20) cambia sólo el texto «v0.2.0» por «v0.5.0».
- **El contrato.** La 0.4.0 suma las fotos: el envío trae `Fotos` opcional y las fotos van aparte, por `PUT /respuestas/{clave}/fotos/{id}` (`RecepcionDeFotos.cs`). En `RecepcionDeRespuestas.cs`, el `POST /respuestas` del receptor de UICascaron cambia dos líneas, para conservar las fotos ya recibidas al repetir un envío. Este ejemplo no recibe fotos: un envío sin `Fotos` es el de antes. Que un receptor propio reciba fotos queda SIN VERIFICAR.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, id `212fe4cb7462`, la de las corridas anteriores. Recursos: 2 CPU y 4 GB. Caché NuGet vacía.
- **Dónde:** una copia del repositorio con su misma estructura (`global.json`, los dos `Directory.Packages.props`, ya con «v0.5.0», y esta carpeta, sin `bin/` ni `obj/`), montada en `/repo`, con `--user` y `HOME=/tmp`, sin `-it`.
- **Fecha:** 2026-12-19, de 12:24:13 a 12:24:29 UTC.

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| Restaurar | `dotnet restore EJ-N13.14-Envio-A-La-API.slnx` | Los dos proyectos, sin `NU1605` ni `NU1903` | 0 |
| Probar | `dotnet test EJ-N13.14-Envio-A-La-API.slnx --no-restore` | 10 de 10; ninguna línea con `warn` ni `error` | 0 |

El resultado es el de la cuarta corrida. Las órdenes del lector son las de la tercera corrida, sin cambios. **Diferencias entre la corrida y las órdenes del lector:** las de la cuarta corrida (el guion filtra la salida de `dotnet test` con `grep -E`), y el contenedor corrió con un nombre propio de la corrida.

```text
##### 2026-12-19T12:24:13Z dotnet --version
10.0.403
##### dotnet restore
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/src/EJ-N13.14.Hallazgos.Receptor/EJ-N13.14.Hallazgos.Receptor.csproj (in 8.02 sec).
  Restored /repo/Ejemplos/07-Movil/EJ-N13.14-Envio-A-La-API/tests/EJ-N13.14.Hallazgos.Receptor.Tests/EJ-N13.14.Hallazgos.Receptor.Tests.csproj (in 8.02 sec).
rc=0
##### dotnet test
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 1 s - Hallazgos.Receptor.Tests.dll (net10.0)
rc=0
##### fin 2026-12-19T12:24:29Z
```

## Corrida con UICascaron 0.5.3

- **Qué se comparó.** `git diff --stat v0.5.0 v0.5.3 -- Demo/Directory.Build.props Demo/tools/UICascaron.Receptor/UICascaron.Receptor.csproj Demo/global.json` no lista ningún archivo (rc 0), y tampoco `Demo/tools/UICascaron.Receptor/` ni `Demo/src/UICascaron.Shell/Sync/ClienteDelReceptor.cs`: las versiones y el contrato del envío son los de la 0.5.0.
- **Qué se sumó.** El cuerpo que no se escribió a mano: el que armó el contenido de EJ-N13.12 (`../EJ-N13.12-Un-Toque/`) al tocar «Bache» sin señal, tomado del puente simulado de la `v0.5.3` (`cuerpo.json`, en la salida de EJ-N13.12). Se mandó dos veces con su clave de idempotencia y el token de `agente.norte`.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, id `212fe4cb7462`. Recursos: 2 CPU y 4 GB. Caché NuGet vacía.
- **Dónde:** una copia del repositorio con su misma estructura (`global.json`, los dos `Directory.Packages.props` y esta carpeta, sin `bin/` ni `obj/`), montada en `/repo`, con `--user` y `HOME=/tmp`, sin `-it`.
- **Fecha:** 2026-12-20, de 13:10:56 a 13:11:13 UTC.

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| Probar | `dotnet test EJ-N13.14-Envio-A-La-API.slnx` | 10 de 10 | 0 |
| El cuerpo de EJ-N13.12 | `POST /acciones/hallazgos.alta`, `Idempotency-Key` = la clave del outbox | `201 Created`, «nuevo», autor `agente.norte` | 0 |
| Otra vez | la misma orden | `200 OK`, «repetido», con la misma `recibidoEl` | 0 |
| Lo que quedó | `GET /envios` | un solo registro, «guardado» | 0 |

Los `datos` del cuerpo no traen `ubicacion`: el contrato del puente omite las propiedades nulas (ver EJ-N13.12, §5). El receptor guarda `datos` como llegan.

**Diferencias entre la corrida y las órdenes del lector.** Las órdenes son las del README (`dotnet test`, `dotnet user-jwts create`, `dotnet run --launch-profile http` y `curl`), en un solo contenedor y sin `-it`. El guion: filtra la salida de `dotnet test` con `grep -E`; espera `GET /salud` antes del primer `curl`; manda `-d @/salida/cuerpo.json` en lugar de `pedidos/hallazgo.json`, con la clave de ese cuerpo; e imprime de cada respuesta la línea de estado y el cuerpo (`sed -n '1p;$p'`). El contenedor corrió con un nombre propio de la corrida.

```text
##### 2026-12-20T13:10:56Z dotnet --version
10.0.403
##### dotnet test
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 2 s - Hallazgos.Receptor.Tests.dll (net10.0)
rc=0
##### POST /acciones/hallazgos.alta (primera), cuerpo de EJ-N13.12
HTTP/1.1 201 Created
{"clave":"555aed3f-477c-484b-be57-ba006dc5299d","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:11:13.3429982+00:00","estado":"nuevo"}
##### POST /acciones/hallazgos.alta (segunda), cuerpo de EJ-N13.12
HTTP/1.1 200 OK
{"clave":"555aed3f-477c-484b-be57-ba006dc5299d","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:11:13.3429982+00:00","estado":"repetido"}
##### GET /envios
[{"clave":"555aed3f-477c-484b-be57-ba006dc5299d","ruta":"acciones/hallazgos.alta","autor":"agente.norte","recibidoEl":"2026-12-20T13:11:13.3429982+00:00","estado":"guardado"}]
##### fin 2026-12-20T13:11:13Z
```

## La ruta de fotos

- **Qué se sumó.** La ruta `PUT /respuestas/{clave}/fotos/{id}` (`src/EJ-N13.14.Hallazgos.Receptor/Fotos/RecepcionDeFotos.cs`), con el contrato del receptor de UICascaron `v0.5.3` (`Demo/tools/UICascaron.Receptor/RecepcionDeFotos.cs` y `FotosRecibidas.cs`, L24 a L37), en su mismo orden: 413 si la foto pasa de 10 MB (`10 * 1024 * 1024` bytes, por `Content-Length` y también leyendo), 415 si no va como `image/jpeg` y 422 si el cuerpo no es un JPEG entero; 201 «recibida», 200 «repetida» (los mismos bytes) y 409 (otra foto con la misma clave e id). Pide token, como las otras rutas, y guarda la huella por autor, clave e id, en memoria. Cuatro pruebas nuevas (`tests/EJ-N13.14.Hallazgos.Receptor.Tests/RutaDeFotosTests.cs`): la foto una vez y repetida, y los tres rechazos.
- **Imagen:** `mcr.microsoft.com/dotnet/sdk:10.0.403`, id `212fe4cb7462`. Recursos: 2 CPU y 4 GB. **Fecha:** 2026-12-20, de 13:35:29 a 13:37:33 UTC.

| Paso | Orden | Qué pasa | Salida |
| --- | --- | --- | --- |
| Probar | `dotnet test EJ-N13.14-Envio-A-La-API.slnx` | 14 de 14: las 10 del envío y las 4 de la ruta de fotos | 0 |
| Una foto | `PUT …/fotos/f-1`, `image/jpeg`, un JPEG mínimo | `201 Created`, «recibida» | 0 |
| Otra vez | la misma orden | `200 OK`, «repetida» | 0 |
| Otro tipo | `Content-Type: image/png` | `415 Unsupported Media Type` | 0 |
| Grande | 11 MB como `image/jpeg` | `413 Payload Too Large`, «la foto pasa de 10 MB» | 0 |
| No es un JPEG | un texto como `image/jpeg` | `422 Unprocessable Entity`, «el cuerpo no es un JPEG entero» | 0 |

### Las órdenes, como las corre el lector

Las del README, «Cómo se corre»: `dotnet test`, `dotnet user-jwts create`, `dotnet run --launch-profile http` y el `curl -X PUT` de la foto, con la clave del cuerpo de EJ-N13.12.

### Diferencias entre la corrida y las órdenes del lector

- Dos contenedores, uno para `dotnet test` y otro para el receptor y los `curl`, sin `-it`, sobre una copia del repositorio con su misma estructura, y con un nombre propio de la corrida.
- La salida de `dotnet test` va filtrada a las líneas de cada prueba y al total (`grep -E`). De cada `curl`, la línea de estado y el cuerpo (`sed -n '1p;$p'`); la URL se abrevia como `…/fotos/f-1`.
- Los cuerpos los arma el guion: el JPEG mínimo con `printf` (FF D8 FF E0 … FF D9, 13 bytes), el grande con `head -c 11534336 /dev/zero` y el texto con `printf`. El JPEG mínimo no es una foto: alcanza para el contrato.
- Lo que este receptor no revisa, y el de UICascaron sí: que la respuesta haya llegado antes y nombre la foto (404 y 422) y que la foto venga sin ubicación en sus metadatos (422). El envío de la foto desde la app sigue SIN VERIFICAR.

### Salida completa

```text
##### 2026-12-20T13:35:29Z dotnet --version
10.0.403
##### dotnet test
Passed Dos_claves_distintas_son_dos_registros [1 s]
Passed Dos_envios_a_la_vez_con_la_misma_clave_dejan_un_registro [60 ms]
Passed El_autor_sale_del_token_aunque_el_cuerpo_traiga_otro [43 ms]
Passed El_encabezado_y_el_cuerpo_tienen_que_decir_la_misma_clave [28 ms]
Passed El_mismo_envio_dos_veces_deja_un_registro [26 ms]
Passed La_clave_de_otra_identidad_es_403 [25 ms]
Passed La_misma_clave_con_otro_cuerpo_es_409 [24 ms]
Passed Las_referencias_vienen_con_su_version [21 ms]
Passed Sin_token_es_401_y_no_escribe [21 ms]
Passed Una_respuesta_enviada_dos_veces_deja_un_registro [32 ms]
Passed La_foto_se_recibe_una_vez_y_la_repetida_da_200 [35 ms]
Passed Un_cuerpo_que_no_es_un_JPEG_da_422 [21 ms]
Passed Una_foto_de_mas_de_10_MB_da_413 [33 ms]
Passed Una_foto_que_no_va_como_image_jpeg_da_415 [276 ms]
Total tests: 14
Total time: 2.3963 Seconds
rc=0
##### fin 2026-12-20T13:35:44Z
##### 2026-12-20T13:37:25Z dotnet --version
10.0.403
$ curl -i -X PUT …/fotos/f-1 -H "Content-Type: image/jpeg" --data-binary @/tmp/foto.jpg   (primera vez)
HTTP/1.1 201 Created
{"status":201,"detalle":"recibida","clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","id":"f-1"}
$ curl -i -X PUT …/fotos/f-1 -H "Content-Type: image/jpeg" --data-binary @/tmp/foto.jpg   (otra vez)
HTTP/1.1 200 OK
{"status":200,"detalle":"repetida","clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","id":"f-1"}
$ curl -i -X PUT …/fotos/f-1 -H "Content-Type: image/png" --data-binary @/tmp/foto.jpg   (otro tipo)
HTTP/1.1 415 Unsupported Media Type
{"status":415,"detalle":"la foto va como image/jpeg","clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","id":"f-1"}
$ curl -i -X PUT …/fotos/f-1 -H "Content-Type: image/jpeg" --data-binary @/tmp/grande.jpg   (11 MB)
HTTP/1.1 413 Payload Too Large
{"status":413,"detalle":"la foto pasa de 10 MB","clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","id":"f-1"}
$ curl -i -X PUT …/fotos/f-1 -H "Content-Type: image/jpeg" --data-binary @/tmp/texto.jpg   (no es un JPEG)
HTTP/1.1 422 Unprocessable Entity
{"status":422,"detalle":"el cuerpo no es un JPEG entero","clave":"b1887bc6-48b4-4d8c-9b91-41b334b579b5","id":"f-1"}
##### fin 2026-12-20T13:37:33Z
```
