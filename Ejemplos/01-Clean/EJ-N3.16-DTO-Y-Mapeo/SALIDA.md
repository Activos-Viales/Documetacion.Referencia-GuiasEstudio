# EJ-N3.16 · Salida

La API del tramo con su contrato de salida, sobre la carpeta completa: EJ-N3.3 más el modelo de lectura (`TramoDto`) y la consulta por Id en Application, la consulta proyectada de los tramos de una ruta en Infrastructure, `TramoResponse` en Contracts y el controlador que traduce a mano en los dos bordes. La compuerta es una prueba que compara el nombre y el tipo JSON de cada campo publicado.

## Qué se corrió

- **Fecha:** 2026-12-09, de 02:59:29 a 03:00:16 (hora de Argentina; 05:59:29 a 06:00:16 UTC, como la muestra el contenedor).
- **Imágenes, paquetes, herramienta y contenedores:** los mismos de EJ-N3.3 (ver su `SALIDA.md`): `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`. El SDK se abre en esta carpeta:

```bash
docker run --rm -it --network container:ej-n3-3-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

- **Las bases:** las pruebas leen sólo `ConnectionStrings__TramosPruebas`: las de Infrastructure usan `tramos_pruebas`, y las de la API, `tramos_pruebas_api`. Cada prueba borra su base, le aplica las dos migraciones y siembra el conjunto de ejemplo del caso (zonas 1 y 2; rutas `RN9999`, `RN9998` y `RH0001`; tramos `RN99990020` y `RN99990030`). Las migraciones son las de EJ-N3.3: la lectura no cambia el esquema (paso 3).
- **Las fallas provocadas** cambian un archivo: el `diff` muestra el cambio, y una orden `cp` lo deshace.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` de la solución | 0 | 0 avisos, 0 errores |
| 2 | `dotnet test --filter "Category!=Base"` | 0 | 63 en verde, sin base: 36 en Domain, 8 en Application, 17 en Infrastructure y 2 en WebAPI |
| 3 | `dotnet ef migrations has-pending-model-changes` | 0 | ningún cambio sin migrar |
| 4 | la compuerta del contrato, con base | 0 | 4 de 4. Por Id, **200** con 5 campos: `id`, `codigo` y `superficie` como texto (`"Pavimentada"`), y las dos progresivas como número. `?ruta=RN9999`: `RN99990020` y `RN99990030`, en orden de progresiva. `?ruta=RH0001`: `[]`. Sin `ruta`: **400**, `errors.ruta` |
| 5 | las dos lecturas, con su SQL | 0 | por Id: las **6** columnas de la tabla, `RutaCodigo` incluida, y el contexto sigue 1 entidad. La lista: **5** columnas, sin `RutaCodigo` en el `SELECT`, y el contexto no sigue ninguna |
| 6 | **Falla provocada:** por Id se devuelve el modelo de lectura sin traducirlo | **1** | 1 de 4 en rojo: `Missing (1): < "superficie: String" >`, `Extra (1): < "superficie: Number" >`. Los nombres son los mismos |
| 7 | **Falla provocada:** por Id se devuelve la entidad, como en EJ-N3.3 | **1** | 1 de 4 en rojo: `Missing (2): < "codigo: String", "superficie: String" >`, `Extra (4): < "codigo: Object", "estaIncompleto: False", "longitudKm: Number", "superficie: Number" >` |
| 8 | **Falla provocada:** además, un campo nuevo en `Tramo` (`CostoInternoPorKm`) | **1** | en rojo, y el campo nuevo aparece: `Extra (5): < "codigo: Object", "costoInternoPorKm: Number", … >` |
| 9 | el mismo campo nuevo, con el controlador del contrato otra vez | 0 | en verde: la respuesta tiene los mismos 5 campos y el campo nuevo no llega |
| 10 | Estado final, `dotnet test` | 0 | 95 en verde: 36, 8, 34 y 17 |

## Lo que sirve a quien escribe

- **Dónde vive cada modelo, medido:** `AltaDeTramoRequest` (Contracts) → `AltaDeTramoCommand` (Application) → `Tramo` (Domain) → `TramoDto` (Application) → `TramoResponse` (Contracts). El controlador hace las dos traducciones de los bordes (`ACommand` y `AResponse`), y Application la del medio (`TramoDto.From`). Cada campo de `TramoResponse` es uno de los que pide la historia HC-3 del caso: «su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más».
- **Las dos formas recomendadas, en el mismo ejemplo:** a mano (`TramoDto.From` y `AResponse`) y proyectando (`ConsultaDeTramos`). La proyección no carga la entidad: su SQL no pide `RutaCodigo` (sólo la usa en el `WHERE`) y el contexto queda vacío (paso 5).
- **El código en la proyección:** `t.Codigo.Valor` es una propiedad de un objeto de valor con conversión. El SQL pide sólo la columna `Codigo`, y el resultado trae el texto, sin error. Que `.Valor` se arme en memoria se deduce de ese SQL, que no lo nombra (SIN VERIFICAR en la documentación). Medido con EF Core 10.0.12 y Npgsql 10.0.3.
- **La compuerta compara el nombre y el tipo JSON de cada campo.** El paso 6 es la falla que sólo ve el tipo: el modelo de lectura tiene los mismos nombres que el contrato, pero su superficie es el enum, que sale como número. Una prueba que comparara sólo los nombres la dejaría pasar.
- **El paso 7 es EJ-N3.3:** con la entidad, la prueba marca los dos campos que sobran (`longitudKm` y `estaIncompleto`) y los dos que cambian de forma (`codigo` pasa a objeto, `superficie` a número). `estaIncompleto: False` es el tipo JSON de un booleano en `false`.
- **«¿Qué llega al cliente si agrego una columna a la tabla?»** (guía de T-N3.1.5): con la entidad, llega (paso 8); con el contrato, no (paso 9). El campo nuevo de la falla es una propiedad calculada, sin columna: EF Core no la mapea y no hace falta otra migración.
- **Lo que la compuerta no ve:** un campo con el mismo nombre y el mismo tipo JSON y otro significado (por ejemplo, metros donde decía kilómetros), o un cambio de valores dentro de un texto. Para eso hace falta el contrato publicado (U-N3.2, EJ-N3.6) o un ejemplo de respuesta completo.
- **El generador (variante opcional) no se construyó.** `Riok.Mapperly` 4.3.1 está en el `Directory.Packages.props` de la raíz y queda sin usar.
- Las pruebas de la API levantan el programa dentro del proceso con `WebApplicationFactory` (`Microsoft.AspNetCore.Mvc.Testing` 10.0.11): es la herramienta de U-N5.3 (guía 2).
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen). La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) y los `traceId` cambian en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base.

```text
2026-12-09T05:59:29+00:00
base lista a los 0 s

### 1. La solución, con el modelo de lectura, la consulta proyectada y el contrato de salida: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.16-DTO-Y-Mapeo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/EJ-N3.16.Tramos.Infrastructure.Tests.csproj (in 225 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/EJ-N3.16.Tramos.Domain.Tests.csproj (in 225 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/EJ-N3.16.Tramos.Application.Tests.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj (in 59 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj (in 0.5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj (in 74 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj (in 0.7 ms).
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.91
[rc=0]

### 2. Las pruebas que no piden base
$ dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 78 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

A total of 1 test files matched the specified pattern.
Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 97 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 508 ms - Tramos.WebAPI.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

### 3. Ningún cambio del modelo quedó sin migrar (la lectura no cambia el esquema)
$ dotnet ef migrations has-pending-model-changes --project src/EJ-N3.16.Tramos.Infrastructure --startup-project src/EJ-N3.16.Tramos.WebAPI --no-build
No changes have been made to the model since the last migration.
[rc=0]

### 4. La compuerta del contrato, con base: nombre y tipo JSON de cada campo (con la salida de cada prueba)
$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --no-build --filter "FullyQualifiedName~ContratoDelTramo" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/f190f9f4-aa99-449f-8660-db96ea4043bd

> GET /api/tramos/f190f9f4-aa99-449f-8660-db96ea4043bd
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"f190f9f4-aa99-449f-8660-db96ea4043bd","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"1a421c78-93e2-4f5f-83a1-1c08467b8019","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"d3f0a135-64bd-4ccd-aff4-bc91cad29a7d","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


> GET /api/tramos
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-5f8ce6e931666ccaf9c17c4492f41128-85ac5a667f4b63f0-00"}


> GET /api/tramos?ruta=RH0001
< 200 OK
< Content-Type: application/json; charset=utf-8
< []


NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/f190f9f4-aa99-449f-8660-db96ea4043bd
 
 > GET /api/tramos/f190f9f4-aa99-449f-8660-db96ea4043bd
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"f190f9f4-aa99-449f-8660-db96ea4043bd","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 


  Passed Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo [114 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"1a421c78-93e2-4f5f-83a1-1c08467b8019","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"d3f0a135-64bd-4ccd-aff4-bc91cad29a7d","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 


  Passed Sin_la_ruta_400 [77 ms]
  Standard Output Messages:
 > GET /api/tramos
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-5f8ce6e931666ccaf9c17c4492f41128-85ac5a667f4b63f0-00"}
 


  Passed Una_ruta_sin_tramos_da_una_lista_vacia [53 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RH0001
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
 



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 2.1596 Seconds
[rc=0]

### 5. Las dos lecturas y su SQL: por Id carga la entidad; la lista de la ruta proyecta
$ dotnet test tests/EJ-N3.16.Tramos.Infrastructure.Tests/EJ-N3.16.Tramos.Infrastructure.Tests.csproj --no-build --filter "FullyQualifiedName~ConsultaDeTramos" --logger "console;verbosity=detailed"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
     FROM "Tramos" AS t
     WHERE t."RutaCodigo" = @ruta
     ORDER BY t."ProgresivaOrigenKm"
     @ruta = 'RN9999'
  TramoDto { Id = 2ac197e2-e07c-4bd9-913e-4a25467b64f3, Codigo = RN99990020, Superficie = Pavimentada, ProgresivaOrigenKm = 0.000, ProgresivaDestinoKm = 12.500 }
  TramoDto { Id = 44df51b2-98c7-4f74-96f9-bff78899920e, Codigo = RN99990030, Superficie = NoPavimentada, ProgresivaOrigenKm = 12.500, ProgresivaDestinoKm = 20.000 }
Entidades que sigue el contexto: 0

  Passed La_lista_de_una_ruta_proyecta_solo_las_columnas_del_modelo_de_lectura_y_no_sigue_nada [1 s]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      WHERE t."RutaCodigo" = @ruta
      ORDER BY t."ProgresivaOrigenKm"
      @ruta = 'RN9999'
   TramoDto { Id = 2ac197e2-e07c-4bd9-913e-4a25467b64f3, Codigo = RN99990020, Superficie = Pavimentada, ProgresivaOrigenKm = 0.000, ProgresivaDestinoKm = 12.500 }
   TramoDto { Id = 44df51b2-98c7-4f74-96f9-bff78899920e, Codigo = RN99990030, Superficie = NoPavimentada, ProgresivaOrigenKm = 12.500, ProgresivaDestinoKm = 20.000 }
 Entidades que sigue el contexto: 0


SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @id
     LIMIT 1
     @id = d9ddbf56-669c-4506-b7e1-6ce4ec0713c9
Entidades que sigue el contexto: 1

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Por_id_se_carga_la_entidad_con_todas_sus_columnas_y_el_contexto_la_sigue [141 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
      @id = d9ddbf56-669c-4506-b7e1-6ce4ec0713c9
 Entidades que sigue el contexto: 1



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.9054 Seconds
[rc=0]

### 6. Falla provocada: la consulta por Id devuelve el modelo de lectura sin traducirlo al contrato. Los nombres son los mismos; el tipo de la superficie, no
$ sed -i 's/Ok(AResponse(tramo))/Ok(tramo)/' src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

$ diff /tmp/TramosController.cs src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
53c53
<         return tramo is null ? NotFound() : Ok(AResponse(tramo));
---
>         return tramo is null ? NotFound() : Ok(tramo);
[rc=1]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~ContratoDelTramo"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Error Message:
     Assert.That(Forma(documento.RootElement), Is.EquivalentTo(CamposDecididos))
  Expected: equivalent to < "id: String", "codigo: String", "superficie: String", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number" >
  But was:  < "id: String", "codigo: String", "superficie: Number", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number" >
  Missing (1): < "superficie: String" >
  Extra (1): < "superficie: Number" >

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/a558de89-a789-4592-b35d-b64cf862ebd8
 
 > GET /api/tramos/a558de89-a789-4592-b35d-b64cf862ebd8
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"a558de89-a789-4592-b35d-b64cf862ebd8","codigo":"RN99990040","superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 



Failed!  - Failed:     1, Passed:     3, Skipped:     0, Total:     4, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

$ cp /tmp/TramosController.cs src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

### 7. Falla provocada: la consulta por Id devuelve la entidad, como en EJ-N3.3
$ sed -i -e 's/var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);/var tramo = await HttpContext.RequestServices.GetRequiredService<ITramoRepository>().GetByIdAsync(id, ct);/' -e 's/Ok(AResponse(tramo))/Ok(tramo)/' src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

$ diff /tmp/TramosController.cs src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
52,53c52,53
<         var tramo = await _obtener.Handle(new ObtenerTramoPorIdQuery(id), ct);
<         return tramo is null ? NotFound() : Ok(AResponse(tramo));
---
>         var tramo = await HttpContext.RequestServices.GetRequiredService<ITramoRepository>().GetByIdAsync(id, ct);
>         return tramo is null ? NotFound() : Ok(tramo);
[rc=1]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~ContratoDelTramo"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Error Message:
     Assert.That(Forma(documento.RootElement), Is.EquivalentTo(CamposDecididos))
  Expected: equivalent to < "id: String", "codigo: String", "superficie: String", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number" >
  But was:  < "id: String", "codigo: Object", "superficie: Number", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number", "longitudKm: Number", "estaIncompleto: False" >
  Missing (2): < "codigo: String", "superficie: String" >
  Extra (4): < "codigo: Object", "estaIncompleto: False", "longitudKm: Number", "superficie: Number" >

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/beae08ab-592d-4764-89cc-380363694890
 
 > GET /api/tramos/beae08ab-592d-4764-89cc-380363694890
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"beae08ab-592d-4764-89cc-380363694890","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
 



Failed!  - Failed:     1, Passed:     3, Skipped:     0, Total:     4, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

### 8. Falla provocada: además, un campo nuevo en la entidad (un costo interno), con la consulta que devuelve la entidad
$ sed -i '/public decimal LongitudKm/a\    public decimal CostoInternoPorKm => 1250000m;' src/EJ-N3.16.Tramos.Domain/Tramo.cs
[rc=0]

$ diff /tmp/Tramo.cs src/EJ-N3.16.Tramos.Domain/Tramo.cs
26a27
>     public decimal CostoInternoPorKm => 1250000m;
[rc=1]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~La_consulta_por_id"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Error Message:
     Assert.That(Forma(documento.RootElement), Is.EquivalentTo(CamposDecididos))
  Expected: equivalent to < "id: String", "codigo: String", "superficie: String", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number" >
  But was:  < "id: String", "codigo: Object", "superficie: Number", "progresivaOrigenKm: Number", "progresivaDestinoKm: Number", "longitudKm: Number", "costoInternoPorKm: Number", "estaIncompleto: False" >
  Missing (2): < "codigo: String", "superficie: String" >
  Extra (5): < "codigo: Object", "costoInternoPorKm: Number", "estaIncompleto: False", "longitudKm: Number", "superficie: Number" >

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.ContratoDelTramoTests.La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo() in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/Api/ContratoDelTramoTests.cs:line 36


  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/723b4cbc-3357-4125-911b-77ee574930b1
 
 > GET /api/tramos/723b4cbc-3357-4125-911b-77ee574930b1
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"723b4cbc-3357-4125-911b-77ee574930b1","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"costoInternoPorKm":1250000,"estaIncompleto":false}
 



Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]

### 9. El mismo campo nuevo, con el controlador del contrato otra vez: no llega a la respuesta
$ cp /tmp/TramosController.cs src/EJ-N3.16.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~La_consulta_por_id" --logger "console;verbosity=detailed"
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/9c0fc038-452c-40a4-9243-4d477bdfbbed

> GET /api/tramos/9c0fc038-452c-40a4-9243-4d477bdfbbed
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"9c0fc038-452c-40a4-9243-4d477bdfbbed","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/9c0fc038-452c-40a4-9243-4d477bdfbbed
 
 > GET /api/tramos/9c0fc038-452c-40a4-9243-4d477bdfbbed
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"9c0fc038-452c-40a4-9243-4d477bdfbbed","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.7857 Seconds
[rc=0]

$ cp /tmp/Tramo.cs src/EJ-N3.16.Tramos.Domain/Tramo.cs
[rc=0]

### 10. Estado final: todas las pruebas, con base
$ dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 34 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N3.16.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    36, Skipped:     0, Total:    36, Duration: 91 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:00:16+00:00
```
