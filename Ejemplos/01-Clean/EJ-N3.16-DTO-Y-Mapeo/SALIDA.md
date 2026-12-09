# EJ-N3.16 · Salida

La API del tramo con su contrato de salida, sobre la carpeta completa: EJ-N3.3 más el modelo de lectura (`TramoDto`) y la consulta por Id en Application, la consulta proyectada de los tramos de una ruta en Infrastructure, `TramoResponse` en Contracts y el controlador que traduce a mano en los dos bordes. La compuerta es una prueba que compara el nombre y el tipo JSON de cada campo publicado.

## Qué se corrió

- **Fecha:** 2026-12-09, de 03:29:53 a 03:30:57 (hora de Argentina; 06:29:53 a 06:30:57 UTC, como la muestra el contenedor).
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
| 2 | `dotnet test --filter "Category!=Base"` | 0 | 74 en verde, sin base: 45 en Domain, 10 en Application, 17 en Infrastructure y 2 en WebAPI |
| 3 | `dotnet ef migrations has-pending-model-changes` | 0 | ningún cambio sin migrar |
| 4 | la compuerta del contrato, con base | 0 | 4 de 4. Por Id, **200** con 5 campos: `id`, `codigo` y `superficie` como texto (`"Pavimentada"`), y las dos progresivas como número. `?ruta=RN9999`: `RN99990020` y `RN99990030`, en orden de progresiva. `?ruta=RH0001`: `[]`. Sin `ruta`: **400**, `errors.ruta` |
| 5 | las dos lecturas, con su SQL | 0 | por Id: las **6** columnas de la tabla, `RutaCodigo` incluida, y el contexto sigue 1 entidad. La lista: **5** columnas, sin `RutaCodigo` en el `SELECT`, y el contexto no sigue ninguna |
| 6 | **Falla provocada:** por Id se devuelve el modelo de lectura sin traducirlo | **1** | 1 de 4 en rojo: `Missing (1): < "superficie: String" >`, `Extra (1): < "superficie: Number" >`. Los nombres son los mismos |
| 7 | **Falla provocada:** por Id se devuelve la entidad, como en EJ-N3.3 | **1** | 1 de 4 en rojo: `Missing (2): < "codigo: String", "superficie: String" >`, `Extra (4): < "codigo: Object", "estaIncompleto: False", "longitudKm: Number", "superficie: Number" >` |
| 8 | **Falla provocada:** además, un campo nuevo en `Tramo` (`CostoInternoPorKm`) | **1** | en rojo, y el campo nuevo aparece: `Extra (5): < "codigo: Object", "costoInternoPorKm: Number", … >` |
| 9 | el mismo campo nuevo, con el controlador del contrato otra vez | 0 | en verde: la respuesta tiene los mismos 5 campos y el campo nuevo no llega |
| 10 | el alta y la consulta con los datos del diccionario, con base | 0 | 6 de 6: **422** por `1000000` («no puede pasar de 999999.999 km»), por `12.3456` («hasta tres decimales») y por el código vacío o ausente («El código de tramo es obligatorio.»); `?ruta=rn9999` y `?ruta=%20RN9999%20`, **200** con `RN99990020` y `RN99990030` |
| 11 | Estado final, `dotnet test` | 0 | 112 en verde: 45, 10, 34 y 23 |
| 12 | **Falla provocada:** la consulta por ruta sin pasarla a mayúsculas ni quitarle los espacios | **1** | los 2 casos de `La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios` en rojo: `?ruta=rn9999` y `?ruta=%20RN9999%20` dan **200** con `[]`, aunque la base tiene `RN99990020` y `RN99990030`. Repuesta la línea, 2 de 2 en verde |

## Lo que sirve a quien escribe

- **Dónde vive cada modelo, medido:** `AltaDeTramoRequest` (Contracts) → `AltaDeTramoCommand` (Application) → `Tramo` (Domain) → `TramoDto` (Application) → `TramoResponse` (Contracts). El controlador hace las dos traducciones de los bordes (`ACommand` y `AResponse`), y Application la del medio (`TramoDto.From`). Cada campo de `TramoResponse` es uno de los que pide la historia HC-3 del caso: «su identificador, su código, su superficie como palabra del catálogo y sus dos progresivas, y nada más».
- **Las dos formas recomendadas, en el mismo ejemplo:** a mano (`TramoDto.From` y `AResponse`) y proyectando (`ConsultaDeTramos`). La proyección no carga la entidad: su SQL no pide `RutaCodigo` (sólo la usa en el `WHERE`) y el contexto queda vacío (paso 5).
- **El código en la proyección:** `t.Codigo.Valor` es una propiedad de un objeto de valor con conversión. El SQL pide sólo la columna `Codigo`, y el resultado trae el texto, sin error. Que `.Valor` se arme en memoria se deduce de ese SQL, que no lo nombra (SIN VERIFICAR en la documentación). Medido con EF Core 10.0.12 y Npgsql 10.0.3.
- **La compuerta compara el nombre y el tipo JSON de cada campo.** El paso 6 es la falla que sólo ve el tipo: el modelo de lectura tiene los mismos nombres que el contrato, pero su superficie es el enum, que sale como número. Una prueba que comparara sólo los nombres la dejaría pasar.
- **El paso 7 es EJ-N3.3:** con la entidad, la prueba marca los dos campos que sobran (`longitudKm` y `estaIncompleto`) y los dos que cambian de forma (`codigo` pasa a objeto, `superficie` a número). `estaIncompleto: False` es el tipo JSON de un booleano en `false`.
- **«¿Qué llega al cliente si agrego una columna a la tabla?»** (guía de T-N3.1.5): con la entidad, llega (paso 8); con el contrato, no (paso 9). El campo nuevo de la falla es una propiedad calculada, sin columna: EF Core no la mapea y no hace falta otra migración.
- **La ruta de la consulta se normaliza como la guarda el alta** (paso 10): sin espacios y en mayúsculas, como dice el diccionario de datos para los códigos. Antes, `?ruta=rn9999` daba `[]` aunque el tramo existiera (lo midió una sonda sobre esta carpeta). La línea está en `ConsultaDeTramos`, el adaptador de la consulta.
- **Lo que la compuerta no ve:** un campo con el mismo nombre y el mismo tipo JSON y otro significado (por ejemplo, metros donde decía kilómetros), o un cambio de valores dentro de un texto. Para eso hace falta el contrato publicado (U-N3.2, EJ-N3.6) o un ejemplo de respuesta completo.
- **El generador (variante opcional) no se construyó.** `Riok.Mapperly` 4.3.1 está en el `Directory.Packages.props` de la raíz y queda sin usar.
- Las pruebas de la API levantan el programa dentro del proceso con `WebApplicationFactory` (`Microsoft.AspNetCore.Mvc.Testing` 10.0.11): es la herramienta de U-N5.3 (guía 2).
- Ruido que no es del ejemplo: a veces, `An issue was encountered verifying workloads` (el SDK de la imagen; en esta corrida no apareció). La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores (Guid) y los `traceId` cambian en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base; la última, la hora de fin.

```text
2026-12-09T06:29:53+00:00
base lista a los 0 s

### 1. La solución, con el modelo de lectura, la consulta proyectada y el contrato de salida: compila
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.16-DTO-Y-Mapeo.slnx
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/EJ-N3.16.Tramos.Infrastructure.Tests.csproj (in 241 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj (in 241 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/EJ-N3.16.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/EJ-N3.16.Tramos.Domain.Tests.csproj (in 3 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 0.9 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj (in 37 ms).
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
  EJ-N3.16.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.15
[rc=0]

### 2. Las pruebas que no piden base
$ dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx --no-build --filter "Category!=Base"
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 33 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 54 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 590 ms - Tramos.WebAPI.Tests.dll (net10.0)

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
< Location: http://localhost/api/tramos/59b307d7-8d02-4669-b44d-c76033591357

> GET /api/tramos/59b307d7-8d02-4669-b44d-c76033591357
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"59b307d7-8d02-4669-b44d-c76033591357","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"1ba19d16-875e-4002-9445-2df06564e07b","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"eacbc758-661c-499c-8851-870eecf24193","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


> GET /api/tramos
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-45e118817a9f571f1b16693a5664c0fa-4e235fd823cee630-00"}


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
 < Location: http://localhost/api/tramos/59b307d7-8d02-4669-b44d-c76033591357
 
 > GET /api/tramos/59b307d7-8d02-4669-b44d-c76033591357
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"59b307d7-8d02-4669-b44d-c76033591357","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 


  Passed Los_tramos_de_una_ruta_publican_solo_los_campos_decididos_con_su_tipo [163 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"1ba19d16-875e-4002-9445-2df06564e07b","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"eacbc758-661c-499c-8851-870eecf24193","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 


  Passed Sin_la_ruta_400 [169 ms]
  Standard Output Messages:
 > GET /api/tramos
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ruta":["The ruta field is required."]},"traceId":"00-45e118817a9f571f1b16693a5664c0fa-4e235fd823cee630-00"}
 


  Passed Una_ruta_sin_tramos_da_una_lista_vacia [150 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RH0001
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < []
 



Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 3.1225 Seconds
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
     WHERE t."RutaCodigo" = @codigo
     ORDER BY t."ProgresivaOrigenKm"
     @codigo = 'RN9999'
  TramoDto { Id = 7ac42efa-b5bc-485c-aba7-75f47867dded, Codigo = RN99990020, Superficie = Pavimentada, ProgresivaOrigenKm = 0.000, ProgresivaDestinoKm = 12.500 }
  TramoDto { Id = fb58a42d-87e3-4e0f-9ebe-714dba581f8f, Codigo = RN99990030, Superficie = NoPavimentada, ProgresivaOrigenKm = 12.500, ProgresivaDestinoKm = 20.000 }
Entidades que sigue el contexto: 0

  Passed La_lista_de_una_ruta_proyecta_solo_las_columnas_del_modelo_de_lectura_y_no_sigue_nada [3 s]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."Superficie", t."ProgresivaOrigenKm", t."ProgresivaDestinoKm"
      FROM "Tramos" AS t
      WHERE t."RutaCodigo" = @codigo
      ORDER BY t."ProgresivaOrigenKm"
      @codigo = 'RN9999'
   TramoDto { Id = 7ac42efa-b5bc-485c-aba7-75f47867dded, Codigo = RN99990020, Superficie = Pavimentada, ProgresivaOrigenKm = 0.000, ProgresivaDestinoKm = 12.500 }
   TramoDto { Id = fb58a42d-87e3-4e0f-9ebe-714dba581f8f, Codigo = RN99990030, Superficie = NoPavimentada, ProgresivaOrigenKm = 12.500, ProgresivaDestinoKm = 20.000 }
 Entidades que sigue el contexto: 0


SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
     FROM "Tramos" AS t
     WHERE t."Id" = @id
     LIMIT 1
     @id = 0f1c4580-d843-4194-8aa0-e897482addf5
Entidades que sigue el contexto: 1

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Por_id_se_carga_la_entidad_con_todas_sus_columnas_y_el_contexto_la_sigue [248 ms]
  Standard Output Messages:
 SQL> SELECT t."Id", t."Codigo", t."ProgresivaDestinoKm", t."ProgresivaOrigenKm", t."RutaCodigo", t."Superficie"
      FROM "Tramos" AS t
      WHERE t."Id" = @id
      LIMIT 1
      @id = 0f1c4580-d843-4194-8aa0-e897482addf5
 Entidades que sigue el contexto: 1



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 4.8570 Seconds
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
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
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
 < Location: http://localhost/api/tramos/f6c1a3d0-546a-4273-97d1-124f1a2e18e7
 
 > GET /api/tramos/f6c1a3d0-546a-4273-97d1-124f1a2e18e7
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"f6c1a3d0-546a-4273-97d1-124f1a2e18e7","codigo":"RN99990040","superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 



Failed!  - Failed:     1, Passed:     3, Skipped:     0, Total:     4, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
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
 < Location: http://localhost/api/tramos/573f34ff-c35b-4111-b125-c6c2baeae645
 
 > GET /api/tramos/573f34ff-c35b-4111-b125-c6c2baeae645
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"573f34ff-c35b-4111-b125-c6c2baeae645","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"estaIncompleto":false}
 



Failed!  - Failed:     1, Passed:     3, Skipped:     0, Total:     4, Duration: 2 s - Tramos.WebAPI.Tests.dll (net10.0)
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
 < Location: http://localhost/api/tramos/433176dd-31f5-441a-a988-cc6b97a24826
 
 > GET /api/tramos/433176dd-31f5-441a-a988-cc6b97a24826
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"433176dd-31f5-441a-a988-cc6b97a24826","codigo":{"valor":"RN99990040","ruta":"RN9999"},"superficie":1,"progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500,"longitudKm":11.500,"costoInternoPorKm":1250000,"estaIncompleto":false}
 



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
< Location: http://localhost/api/tramos/1ac582d4-964b-4402-909d-9706934b5485

> GET /api/tramos/1ac582d4-964b-4402-909d-9706934b5485
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"1ac582d4-964b-4402-909d-9706934b5485","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_consulta_por_id_publica_solo_los_campos_decididos_con_su_tipo [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/1ac582d4-964b-4402-909d-9706934b5485
 
 > GET /api/tramos/1ac582d4-964b-4402-909d-9706934b5485
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"1ac582d4-964b-4402-909d-9706934b5485","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 2.1303 Seconds
[rc=0]

$ cp /tmp/Tramo.cs src/EJ-N3.16.Tramos.Domain/Tramo.cs
[rc=0]

### 10. El alta y la consulta con los datos del diccionario: 422 por la progresiva fuera de rango, los decimales de más y el código que falta; la ruta en minúsculas o con espacios da los mismos tramos
$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~fuera_de_rango|FullyQualifiedName~decimales|FullyQualifiedName~Sin_codigo|FullyQualifiedName~La_ruta_de_la_consulta" --logger "console;verbosity=detailed"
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
/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 6 of 6 NUnit test cases using Current Discovery mode, Non-Explicit run
> GET /api/tramos?ruta=rn9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"7bfa2312-63a0-4e14-a112-c83c07c6045a","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"e99a276b-76ee-4306-befe-ce581cd1d46e","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


> GET /api/tramos?ruta=%20RN9999%20
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"061e908f-52d2-4ebc-8cae-348ff8c4285c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"dba3ad23-529f-4d50-b3c4-169ad3b7b1f5","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","traceId":"00-efc704d9c1ae9a0ff6804f680bc9c598-4dcaf18e39154942-00"}


> POST /api/tramos
> {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-d5c33ac092887b6d4bdf0820a71d91a9-50463a2dd3c5dfc4-00"}


> POST /api/tramos
> {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-0937bd5134aff9477c8dd6d04831fa78-d37e9d01688ecf4b-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino no puede pasar de 999999.999 km.","traceId":"00-33677fb1a3a50db2a2d3c8c66ae47ade-fdcc36c5e10a391a-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [1 s]
  Standard Output Messages:
 > GET /api/tramos?ruta=rn9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"7bfa2312-63a0-4e14-a112-c83c07c6045a","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"e99a276b-76ee-4306-befe-ce581cd1d46e","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 


  Passed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [307 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=%20RN9999%20
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"061e908f-52d2-4ebc-8cae-348ff8c4285c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"dba3ad23-529f-4d50-b3c4-169ad3b7b1f5","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 


  Passed Mas_de_tres_decimales_422_lo_rechaza_el_dominio_sin_escribir [205 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":12.3456}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino admite hasta tres decimales: un metro.","traceId":"00-efc704d9c1ae9a0ff6804f680bc9c598-4dcaf18e39154942-00"}
 


  Passed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"codigo\":\"\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [127 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-d5c33ac092887b6d4bdf0820a71d91a9-50463a2dd3c5dfc4-00"}
 


  Passed Sin_codigo_422_lo_rechaza_el_caso_de_uso("{\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [135 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo es obligatorio.","traceId":"00-0937bd5134aff9477c8dd6d04831fa78-d37e9d01688ecf4b-00"}
 


  Passed Una_progresiva_fuera_de_rango_422_lo_rechaza_el_dominio_sin_escribir [158 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1000000}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino no puede pasar de 999999.999 km.","traceId":"00-33677fb1a3a50db2a2d3c8c66ae47ade-fdcc36c5e10a391a-00"}
 



Test Run Successful.
Total tests: 6
     Passed: 6
 Total time: 2.9609 Seconds
[rc=0]

### 11. Estado final: todas las pruebas, con base
$ dotnet test EJ-N3.16-DTO-Y-Mapeo.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.16.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.16.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 34 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N3.16.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.16.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.16.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.16.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.16.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.16.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 6 s - Tramos.WebAPI.Tests.dll (net10.0)
  EJ-N3.16.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 22 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 5 s - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]

2026-12-09T06:30:57+00:00
```

## Corridas que se sumaron después (2026-12-09, de 11:15:37 a 11:15:56, hora de Argentina)

Sobre la misma carpeta, con las mismas imágenes y los contenedores de «Qué se corrió» (en esta corrida la base se llamó `tramos-pg`). La salida de `dotnet test` va sin los `Stack Trace` ni la copia de cada salida en `Standard Output Messages`, y sin las líneas de compilación.

### 12. Falla provocada: la consulta busca la ruta tal como llega. `rn9999` y ` RN9999 ` dan una lista vacía

```text
$ dotnet --version
10.0.403
[rc=0]

$ dotnet build EJ-N3.16-DTO-Y-Mapeo.slnx 2>&1 | tail -n 4
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.52
[rc=0]

$ cp src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs /tmp/ConsultaDeTramos.cs
[rc=0]

$ sed -i 's/var codigo = ruta.Trim().ToUpperInvariant();/var codigo = ruta;/' src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
[rc=0]

$ diff /tmp/ConsultaDeTramos.cs src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
21c21
<         var codigo = ruta.Trim().ToUpperInvariant();
---
>         var codigo = ruta;
[rc=1]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~La_ruta_de_la_consulta" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.16.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/tests/EJ-N3.16.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
> GET /api/tramos?ruta=rn9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< []

  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("rn9999") [2 s]
  Error Message:
     Assert.That(codigos, Is.EqualTo(new[] { "RN99990020", "RN99990030" }))
  Expected is <System.String[2]>, actual is <System.Linq.Enumerable+IEnumerableSelectIterator`2[System.Text.Json.JsonElement,System.String]>
  Values differ at index [0]
  Missing:  < "RN99990020", ... >
NUnit Adapter 5.0.0.0: Test execution complete
  Failed La_ruta_de_la_consulta_se_busca_en_mayusculas_y_sin_espacios("%20RN9999%20") [130 ms]
  Error Message:
     Assert.That(codigos, Is.EqualTo(new[] { "RN99990020", "RN99990030" }))
  Expected is <System.String[2]>, actual is <System.Linq.Enumerable+IEnumerableSelectIterator`2[System.Text.Json.JsonElement,System.String]>
  Values differ at index [0]
  Missing:  < "RN99990020", ... >
Test Run Failed.
Total tests: 2
     Failed: 2
 Total time: 4.5528 Seconds
[rc=1]

$ cp /tmp/ConsultaDeTramos.cs src/EJ-N3.16.Tramos.Infrastructure/Persistence/Consultas/ConsultaDeTramos.cs
[rc=0]

$ dotnet test tests/EJ-N3.16.Tramos.WebAPI.Tests/EJ-N3.16.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~La_ruta_de_la_consulta" 2>&1 | tail -n 2

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
```

La base compara el texto tal cual: el alta guardó `RN9999`, y la consulta sin la línea busca `rn9999` o ` RN9999 `. No hay error ni aviso: la respuesta es un 200 con una lista vacía.
