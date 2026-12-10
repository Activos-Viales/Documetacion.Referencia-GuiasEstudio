# EJ-N3.6 · Salida

El contrato de la API del tramo, sobre la carpeta completa: EJ-N3.16 más el documento OpenAPI generado (`AddOpenApi`, `MapOpenApi`), Scalar, el esquema Bearer declarado por dos transformers, la autenticación con token y la política por omisión, y el contrato escrito primero (`contrato/tramos-v1.openapi.json`), que una prueba compara con el documento generado.

## Qué se corrió

- **Fecha:** 2026-12-09, de 06:57:11 a 06:58:19 (hora de Argentina; 09:57:11 a 09:58:19 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (la salida de `dotnet --version` dice `10.0.403`) y `postgis/postgis:18-3.7`, la misma de EJ-N3.3. Su digest no se volvió a medir en esta corrida: SIN VERIFICAR.
- **Paquetes nuevos** (paso 1): `Microsoft.AspNetCore.OpenApi` 10.0.16, `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16 y `Scalar.AspNetCore` 3.4.4. NuGet resolvió `Microsoft.OpenApi` 2.13.0 y `Microsoft.IdentityModel.*` 8.19.2. Lo demás, como en EJ-N3.16.
- **Contenedores**, como en EJ-N3.3: la base y el SDK en la misma red, el SDK abierto en esta carpeta:

```bash
docker run -d --rm --name ej-n3-6-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n3-6-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

docker stop ej-n3-6-pg   # al terminar
```

- **El token:** las pruebas lo firman con una clave de prueba (`TokenDePrueba`, ILUSTRATIVA) y se la pasan a la API por configuración. Ninguna variable de entorno lleva la clave.
- **Las bases:** las de EJ-N3.16. Las pruebas del contrato, de los 401 y de Scalar no abren ninguna base (pasos 3 a 5): la autorización corta el pedido antes del controlador.
- **Las fallas provocadas** cambian un archivo. El `diff` muestra el cambio, y una orden `cp` lo deshace.
- **Las líneas `$`** muestran cada orden sin las comillas: el filtro `FullyQualifiedName~401|FullyQualifiedName~Scalar_se_sirve` va entre comillas al escribirlo.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build` y los paquetes de la WebAPI | 0 | 0 avisos y 0 errores: ningún NU1605 ni NU1608. OpenApi y JwtBearer 10.0.16 y Scalar 3.4.4, como se pidieron |
| 2 | `dotnet test --filter "Category!=Base"` | 0 | 79 en verde, sin base: 10 en Application, 45 en Domain, 17 en Infrastructure y 7 en WebAPI |
| 3 | el documento generado, sin token | 0 | **200**, `application/json`, OpenAPI **3.1.1**. Tres operaciones: `POST /api/tramos` [201, 400, 422, 401], `GET /api/tramos` [200, 400, 401] y `GET /api/tramos/{id}` [200, 404, 401]. El documento completo está en la salida |
| 4 | el contrato escrito primero contra el generado | 0 | 53 líneas en el contrato y 29 en el generado; **26 en los dos**. Sólo en el contrato, 27: el bacheo (23, sin código todavía), el 403 del alta y los 3 datos obligatorios del alta. Sólo en el generado, 3: esos mismos datos como `null\|string` y `null\|number` |
| 5 | lo declarado y lo exigido; Scalar | 0 | las 3 operaciones declaran `Bearer` y responden **401** sin token, con `WWW-Authenticate: Bearer`. Un token vencido y uno firmado con otra clave, **401** con `error="invalid_token"` y el motivo. `/scalar/v1`, **200** `text/html` sin token, con `"preferredSecurityScheme":["Bearer"]` y la dirección `openapi/v1.json` (el filtro tomó también las dos pruebas del paso 6) |
| 6 | sin token y con token, con base | 0 | la misma consulta: **401** sin token, **200** con token y los tramos `RN99990020` y `RN99990030`. El alta sin token: **401**, y el tramo no se guarda |
| 7 | **Falla provocada:** sin `MapOpenApi` | **1** | 3 de 5 en rojo. `/openapi/v1.json` responde **401**, no 404: la dirección no existe y la política por omisión la trata como cualquier otra. Scalar sigue en verde: la página se sirve aunque el documento no esté |
| 8 | **Falla provocada:** `TramoResponse.ProgresivaOrigenKm` pasa a llamarse `OrigenKm`, y el contrato no cambia | **1** | la comparación en rojo, con el campo nombrado: sólo en el generado, `TramoResponse.origenKm: number`; sólo en el contrato, `TramoResponse.progresivaOrigenKm: number` |
| 9 | **Falla provocada:** sin la política por omisión | **1** | el documento sigue declarando `Bearer` y el 401, pero `POST /api/tramos` sin token responde **400**: el pedido llegó a la validación del controlador |
| 10 | Estado final, `dotnet test`, con base | 0 | 119 en verde: 10, 45, 34 y 30 |
| 11 | **Falla provocada:** el controlador sin ningún `ProducesResponseType` | 0 | el documento lista **[200, 401]** en las tres operaciones: el alta pierde el 201, el 400 y el 422 y gana un 200 sin cuerpo; las consultas, el 400 y el 404. Se van los esquemas `ProblemDetails` y `ValidationProblemDetails`. La prueba del paso 3 sigue en verde: no compara los códigos |
| 12 | un `null` en un dato obligatorio del alta, con token y sin base (prueba de comprobación, no queda) | 0 | `"superficie": null` y `"progresivaOrigenKm": null`: **400** `application/problem+json`. La superficie trae dos errores, `"The Superficie field is required."` y `"…does not equal any of the values specified in AllowedValuesAttribute."`; la progresiva, `"The ProgresivaOrigenKm field is required."` |
| 13 | la firma con el `required` de cada modelo (variante de `Firma.cs`, no queda) | **1** | 3 líneas nuevas en los dos (`superficie`, `progresivaOrigenKm` y `progresivaDestinoKm` del alta); sólo en el generado, 6: `AltaDeTramoRequest.codigo` y los cinco campos de `TramoResponse`; sólo en el contrato, 2, del bacheo. La comparación queda en rojo |
| 14 | `AddJwtBearer` sin `ClockSkew = TimeSpan.Zero` (tolerancia por omisión) | 0 | el token vencido hace 5 minutos sigue en **401** `invalid_token` («The token expired at …»), con la tolerancia por omisión |

## Lo que sirve a quien escribe

- **Qué agrega cada pieza, medido.** `AddOpenApi` y `MapOpenApi` dan el documento con las rutas, los parámetros y los modelos. El 201, el 400, el 404 y el 422 salen de los `ProducesResponseType`: sin ellos (paso 11), el generador pone en cada operación un 200 y el 401 del transformer, y nada más. En las dos consultas, ese 200 trae el tipo que devuelve la acción (`ActionResult<…>`); en el alta, que devuelve `IActionResult`, es un 200 sin cuerpo, aunque la acción responde 201. Sin los atributos tampoco aparecen los esquemas `ProblemDetails` y `ValidationProblemDetails`. El esquema `Bearer` y, en cada operación, el requisito y el 401, salen de los transformers.
- **El documento es 3.1.1** y se publica en `/openapi/v1.json`. Scalar está en `/scalar/v1`. Los dos, sólo en desarrollo y sin token (`AllowAnonymous`).
- **La comparación marca dos clases de diferencia** (paso 4):
  - Lo que el contrato pide y el código todavía no tiene: el bacheo de HC-5 y el 403 de los niveles. Es el desarrollo con SDD: el contrato va delante.
  - Lo que el generado describe distinto: el pedido usa `string?` y `decimal?` para que `[Required]` responda 400 si falta el dato, y el generado los declara «admite null». Un null igual da 400 (paso 12: `"superficie": null` y `"progresivaOrigenKm": null`). Es un caso en que el documento generado no alcanza como contrato.
- **Los números: el contrato mandó y cambió el código.** Por omisión, ASP.NET Core acepta `"12.5"` (texto) donde va un número, y el generado lo declaraba: `"type": ["number", "string"]`, con un `pattern`. Lo midió una corrida de prueba de esta misma carpeta, antes de fijar `JsonNumberHandling.Strict`. Con `Strict` (paso 3), el generado dice `number`, como el contrato. Que la API ahora rechace un número escrito como texto no se probó con un pedido: SIN VERIFICAR.
- **Lo que la comparación no ve:**
  - El cuerpo del 401. El documento lo declara sin cuerpo y la API manda un `ProblemDetails` (paso 5: `application/problem+json`, `"status":401`).
  - Los textos de las descripciones, los `enum` y el `required`. La firma compara nombres y tipos JSON (paso 4). El generado no trae `enum` para `superficie` aunque el pedido tenga `AllowedValues`: se ve en el documento completo.
- **La seguridad declarada sale de la misma regla que la exigida, pero son dos piezas** (paso 9). Si se quita la política, el documento sigue diciendo 401 y la API no lo exige. Por eso la prueba llama a cada operación sin token.
- **Sin `MapOpenApi` la dirección responde 401** (paso 7), no 404: con la política por omisión, una dirección que no existe también pide token.
- **El token de prueba no es la identidad del sistema.** La prueba firma el token con una clave inventada; la API lo valida con la misma clave, recibida por configuración. Quién lo emite en el sistema es U-N3.3.
- **Scalar en un navegador no se abrió.** Se midió la página (200, HTML, el esquema preferido y la dirección del documento). Que el campo del token aparezca en la página y que Scalar mande `Authorization: Bearer …`: SIN VERIFICAR en esta corrida; lo mide la del 2026-12-10, al final («Corrida del 2026-12-10: Scalar en un navegador»).
- Ruido que no es del ejemplo: `An issue was encountered verifying workloads` (el SDK de la imagen); los `FATAL: database "…" does not exist` de la base, cuando las pruebas la borran y la vuelven a crear (sólo en el registro de la base, no aquí). La salida de cada prueba aparece dos veces: mientras corre y en `Standard Output Messages`. Los identificadores, los `traceId` y las horas de vencimiento cambian en cada corrida.

## Salida completa

Lo que imprimió cada orden, tal cual, en el orden en que corrió. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`); los `###` separan los pasos. La primera línea es la hora de inicio, y la segunda, la espera de la base; la última, la hora de fin.

```text
2026-12-09T09:57:11+00:00
base lista a los 0 s

### 1. La solución con OpenAPI, Scalar y JwtBearer: restaura y compila, sin NU1605 ni NU1608
$ dotnet build EJ-N3.6-Contrato-OpenAPI.slnx
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj (in 1.19 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Infrastructure.Tests/EJ-N3.6.Tramos.Infrastructure.Tests.csproj (in 1.2 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Domain.Tests/EJ-N3.6.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Application.Tests/EJ-N3.6.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Panel/EJ-N3.6.Tramos.Panel.csproj (in 5 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/EJ-N3.6.Tramos.Infrastructure.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/EJ-N3.6.Tramos.Domain.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/EJ-N3.6.Tramos.Contracts.csproj (in 0.7 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/EJ-N3.6.Tramos.Application.csproj (in 1 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/EJ-N3.6.Tramos.WebAPI.csproj (in 51 ms).
  EJ-N3.6.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.6.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.6.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.6.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
  EJ-N3.6.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
  EJ-N3.6.Tramos.Panel -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N3.6.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.6.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
  EJ-N3.6.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.6.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:10.44
[rc=0]
$ dotnet list src/EJ-N3.6.Tramos.WebAPI/EJ-N3.6.Tramos.WebAPI.csproj package --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.
Project 'EJ-N3.6.Tramos.WebAPI' has the following package references
   [net10.0]: 
   Top-level Package                                    Requested   Resolved
   > Microsoft.AspNetCore.Authentication.JwtBearer      10.0.16     10.0.16 
   > Microsoft.AspNetCore.OpenApi                       10.0.16     10.0.16 
   > Microsoft.EntityFrameworkCore.Design               10.0.12     10.0.12 
   > Scalar.AspNetCore                                  3.4.4       3.4.4   

   Transitive Package                                     Resolved
   > Humanizer.Core                                       2.14.1  
   > Microsoft.Bcl.Cryptography                           10.0.2  
   > Microsoft.Build.Framework                            18.0.2  
   > Microsoft.CodeAnalysis.Analyzers                     3.11.0  
   > Microsoft.CodeAnalysis.Common                        5.0.0   
   > Microsoft.CodeAnalysis.CSharp                        5.0.0   
   > Microsoft.CodeAnalysis.CSharp.Workspaces             5.0.0   
   > Microsoft.CodeAnalysis.Workspaces.Common             5.0.0   
   > Microsoft.CodeAnalysis.Workspaces.MSBuild            5.0.0   
   > Microsoft.EntityFrameworkCore                        10.0.12 
   > Microsoft.EntityFrameworkCore.Abstractions           10.0.12 
   > Microsoft.EntityFrameworkCore.Analyzers              10.0.12 
   > Microsoft.EntityFrameworkCore.Relational             10.0.12 
   > Microsoft.Extensions.DependencyModel                 10.0.12 
   > Microsoft.IdentityModel.Abstractions                 8.19.2  
   > Microsoft.IdentityModel.JsonWebTokens                8.19.2  
   > Microsoft.IdentityModel.Logging                      8.19.2  
   > Microsoft.IdentityModel.Protocols                    8.19.2  
   > Microsoft.IdentityModel.Protocols.OpenIdConnect      8.19.2  
   > Microsoft.IdentityModel.Tokens                       8.19.2  
   > Microsoft.OpenApi                                    2.13.0  
   > Microsoft.VisualStudio.SolutionPersistence           1.0.52  
   > Mono.TextTemplating                                  3.0.0   
   > Newtonsoft.Json                                      13.0.4  
   > Npgsql                                               10.0.3  
   > Npgsql.EntityFrameworkCore.PostgreSQL                10.0.3  
   > System.CodeDom                                       6.0.0   
   > System.Composition                                   9.0.0   
   > System.Composition.AttributedModel                   9.0.0   
   > System.Composition.Convention                        9.0.0   
   > System.Composition.Hosting                           9.0.0   
   > System.Composition.Runtime                           9.0.0   
   > System.Composition.TypedParts                        9.0.0   
   > System.IdentityModel.Tokens.Jwt                      8.19.2  

[rc=0]

### 2. Las pruebas que no piden base
$ dotnet test EJ-N3.6-Contrato-OpenAPI.slnx --no-build --filter Category!=Base
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 93 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 94 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]

### 3. El documento generado: se publica sin token y lista cada operación con sus códigos
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~El_documento_se_publica --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> GET /openapi/v1.json (sin token)
< 200 OK; application/json; charset=utf-8
openapi: 3.1.1
POST  /api/tramos          [201, 400, 422, 401]
GET   /api/tramos          [200, 400, 401]
GET   /api/tramos/{id}     [200, 404, 401]

El documento generado, completo:
{
  "openapi": "3.1.1",
  "info": {
    "title": "Tramos.WebAPI | v1",
    "version": "1.0.0"
  },
  "servers": [
    {
      "url": "http://localhost/"
    }
  ],
  "paths": {
    "/api/tramos": {
      "post": {
        "tags": [
          "Tramos"
        ],
        "requestBody": {
          "content": {
            "application/json": {
              "schema": {
                "$ref": "#/components/schemas/AltaDeTramoRequest"
              }
            },
            "text/json": {
              "schema": {
                "$ref": "#/components/schemas/AltaDeTramoRequest"
              }
            },
            "application/*+json": {
              "schema": {
                "$ref": "#/components/schemas/AltaDeTramoRequest"
              }
            }
          },
          "required": true
        },
        "responses": {
          "201": {
            "description": "Created"
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ValidationProblemDetails"
                }
              }
            }
          },
          "422": {
            "description": "Unprocessable Entity",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Sin identificar: falta el token o no es válido."
          }
        },
        "security": [
          {
            "Bearer": []
          }
        ]
      },
      "get": {
        "tags": [
          "Tramos"
        ],
        "parameters": [
          {
            "name": "ruta",
            "in": "query",
            "schema": {
              "type": "string"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "text/plain": {
                "schema": {
                  "type": "array",
                  "items": {
                    "$ref": "#/components/schemas/TramoResponse"
                  }
                }
              },
              "application/json": {
                "schema": {
                  "type": "array",
                  "items": {
                    "$ref": "#/components/schemas/TramoResponse"
                  }
                }
              },
              "text/json": {
                "schema": {
                  "type": "array",
                  "items": {
                    "$ref": "#/components/schemas/TramoResponse"
                  }
                }
              }
            }
          },
          "400": {
            "description": "Bad Request",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ValidationProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Sin identificar: falta el token o no es válido."
          }
        },
        "security": [
          {
            "Bearer": []
          }
        ]
      }
    },
    "/api/tramos/{id}": {
      "get": {
        "tags": [
          "Tramos"
        ],
        "parameters": [
          {
            "name": "id",
            "in": "path",
            "required": true,
            "schema": {
              "type": "string",
              "format": "uuid"
            }
          }
        ],
        "responses": {
          "200": {
            "description": "OK",
            "content": {
              "text/plain": {
                "schema": {
                  "$ref": "#/components/schemas/TramoResponse"
                }
              },
              "application/json": {
                "schema": {
                  "$ref": "#/components/schemas/TramoResponse"
                }
              },
              "text/json": {
                "schema": {
                  "$ref": "#/components/schemas/TramoResponse"
                }
              }
            }
          },
          "404": {
            "description": "Not Found",
            "content": {
              "application/problem+json": {
                "schema": {
                  "$ref": "#/components/schemas/ProblemDetails"
                }
              }
            }
          },
          "401": {
            "description": "Sin identificar: falta el token o no es válido."
          }
        },
        "security": [
          {
            "Bearer": []
          }
        ]
      }
    }
  },
  "components": {
    "schemas": {
      "AltaDeTramoRequest": {
        "required": [
          "codigo",
          "superficie",
          "progresivaOrigenKm",
          "progresivaDestinoKm"
        ],
        "type": "object",
        "properties": {
          "codigo": {
            "type": [
              "null",
              "string"
            ]
          },
          "superficie": {
            "type": [
              "null",
              "string"
            ]
          },
          "progresivaOrigenKm": {
            "type": [
              "null",
              "number"
            ],
            "format": "double"
          },
          "progresivaDestinoKm": {
            "type": [
              "null",
              "number"
            ],
            "format": "double"
          }
        }
      },
      "ProblemDetails": {
        "type": "object",
        "properties": {
          "type": {
            "type": [
              "null",
              "string"
            ]
          },
          "title": {
            "type": [
              "null",
              "string"
            ]
          },
          "status": {
            "type": [
              "null",
              "integer"
            ],
            "format": "int32"
          },
          "detail": {
            "type": [
              "null",
              "string"
            ]
          },
          "instance": {
            "type": [
              "null",
              "string"
            ]
          }
        }
      },
      "TramoResponse": {
        "required": [
          "id",
          "codigo",
          "superficie",
          "progresivaOrigenKm",
          "progresivaDestinoKm"
        ],
        "type": "object",
        "properties": {
          "id": {
            "type": "string",
            "format": "uuid"
          },
          "codigo": {
            "type": [
              "null",
              "string"
            ]
          },
          "superficie": {
            "type": "string"
          },
          "progresivaOrigenKm": {
            "type": "number",
            "format": "double"
          },
          "progresivaDestinoKm": {
            "type": "number",
            "format": "double"
          }
        }
      },
      "ValidationProblemDetails": {
        "type": "object",
        "properties": {
          "type": {
            "type": [
              "null",
              "string"
            ]
          },
          "title": {
            "type": [
              "null",
              "string"
            ]
          },
          "status": {
            "type": [
              "null",
              "integer"
            ],
            "format": "int32"
          },
          "detail": {
            "type": [
              "null",
              "string"
            ]
          },
          "instance": {
            "type": [
              "null",
              "string"
            ]
          },
          "errors": {
            "type": "object",
            "additionalProperties": {
              "type": "array",
              "items": {
                "type": "string"
              }
            }
          }
        }
      }
    },
    "securitySchemes": {
      "Bearer": {
        "type": "http",
        "description": "El token de acceso, sin la palabra «Bearer» delante.",
        "scheme": "bearer",
        "bearerFormat": "JWT"
      }
    }
  },
  "tags": [
    {
      "name": "Tramos"
    }
  ]
}

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos [174 ms]
  Standard Output Messages:
 > GET /openapi/v1.json (sin token)
 < 200 OK; application/json; charset=utf-8
 openapi: 3.1.1
 POST  /api/tramos          [201, 400, 422, 401]
 GET   /api/tramos          [200, 400, 401]
 GET   /api/tramos/{id}     [200, 404, 401]
 
 El documento generado, completo:
 {
   "openapi": "3.1.1",
   "info": {
     "title": "Tramos.WebAPI | v1",
     "version": "1.0.0"
   },
   "servers": [
     {
       "url": "http://localhost/"
     }
   ],
   "paths": {
     "/api/tramos": {
       "post": {
         "tags": [
           "Tramos"
         ],
         "requestBody": {
           "content": {
             "application/json": {
               "schema": {
                 "$ref": "#/components/schemas/AltaDeTramoRequest"
               }
             },
             "text/json": {
               "schema": {
                 "$ref": "#/components/schemas/AltaDeTramoRequest"
               }
             },
             "application/*+json": {
               "schema": {
                 "$ref": "#/components/schemas/AltaDeTramoRequest"
               }
             }
           },
           "required": true
         },
         "responses": {
           "201": {
             "description": "Created"
           },
           "400": {
             "description": "Bad Request",
             "content": {
               "application/problem+json": {
                 "schema": {
                   "$ref": "#/components/schemas/ValidationProblemDetails"
                 }
               }
             }
           },
           "422": {
             "description": "Unprocessable Entity",
             "content": {
               "application/problem+json": {
                 "schema": {
                   "$ref": "#/components/schemas/ProblemDetails"
                 }
               }
             }
           },
           "401": {
             "description": "Sin identificar: falta el token o no es válido."
           }
         },
         "security": [
           {
             "Bearer": []
           }
         ]
       },
       "get": {
         "tags": [
           "Tramos"
         ],
         "parameters": [
           {
             "name": "ruta",
             "in": "query",
             "schema": {
               "type": "string"
             }
           }
         ],
         "responses": {
           "200": {
             "description": "OK",
             "content": {
               "text/plain": {
                 "schema": {
                   "type": "array",
                   "items": {
                     "$ref": "#/components/schemas/TramoResponse"
                   }
                 }
               },
               "application/json": {
                 "schema": {
                   "type": "array",
                   "items": {
                     "$ref": "#/components/schemas/TramoResponse"
                   }
                 }
               },
               "text/json": {
                 "schema": {
                   "type": "array",
                   "items": {
                     "$ref": "#/components/schemas/TramoResponse"
                   }
                 }
               }
             }
           },
           "400": {
             "description": "Bad Request",
             "content": {
               "application/problem+json": {
                 "schema": {
                   "$ref": "#/components/schemas/ValidationProblemDetails"
                 }
               }
             }
           },
           "401": {
             "description": "Sin identificar: falta el token o no es válido."
           }
         },
         "security": [
           {
             "Bearer": []
           }
         ]
       }
     },
     "/api/tramos/{id}": {
       "get": {
         "tags": [
           "Tramos"
         ],
         "parameters": [
           {
             "name": "id",
             "in": "path",
             "required": true,
             "schema": {
               "type": "string",
               "format": "uuid"
             }
           }
         ],
         "responses": {
           "200": {
             "description": "OK",
             "content": {
               "text/plain": {
                 "schema": {
                   "$ref": "#/components/schemas/TramoResponse"
                 }
               },
               "application/json": {
                 "schema": {
                   "$ref": "#/components/schemas/TramoResponse"
                 }
               },
               "text/json": {
                 "schema": {
                   "$ref": "#/components/schemas/TramoResponse"
                 }
               }
             }
           },
           "404": {
             "description": "Not Found",
             "content": {
               "application/problem+json": {
                 "schema": {
                   "$ref": "#/components/schemas/ProblemDetails"
                 }
               }
             }
           },
           "401": {
             "description": "Sin identificar: falta el token o no es válido."
           }
         },
         "security": [
           {
             "Bearer": []
           }
         ]
       }
     }
   },
   "components": {
     "schemas": {
       "AltaDeTramoRequest": {
         "required": [
           "codigo",
           "superficie",
           "progresivaOrigenKm",
           "progresivaDestinoKm"
         ],
         "type": "object",
         "properties": {
           "codigo": {
             "type": [
               "null",
               "string"
             ]
           },
           "superficie": {
             "type": [
               "null",
               "string"
             ]
           },
           "progresivaOrigenKm": {
             "type": [
               "null",
               "number"
             ],
             "format": "double"
           },
           "progresivaDestinoKm": {
             "type": [
               "null",
               "number"
             ],
             "format": "double"
           }
         }
       },
       "ProblemDetails": {
         "type": "object",
         "properties": {
           "type": {
             "type": [
               "null",
               "string"
             ]
           },
           "title": {
             "type": [
               "null",
               "string"
             ]
           },
           "status": {
             "type": [
               "null",
               "integer"
             ],
             "format": "int32"
           },
           "detail": {
             "type": [
               "null",
               "string"
             ]
           },
           "instance": {
             "type": [
               "null",
               "string"
             ]
           }
         }
       },
       "TramoResponse": {
         "required": [
           "id",
           "codigo",
           "superficie",
           "progresivaOrigenKm",
           "progresivaDestinoKm"
         ],
         "type": "object",
         "properties": {
           "id": {
             "type": "string",
             "format": "uuid"
           },
           "codigo": {
             "type": [
               "null",
               "string"
             ]
           },
           "superficie": {
             "type": "string"
           },
           "progresivaOrigenKm": {
             "type": "number",
             "format": "double"
           },
           "progresivaDestinoKm": {
             "type": "number",
             "format": "double"
           }
         }
       },
       "ValidationProblemDetails": {
         "type": "object",
         "properties": {
           "type": {
             "type": [
               "null",
               "string"
             ]
           },
           "title": {
             "type": [
               "null",
               "string"
             ]
           },
           "status": {
             "type": [
               "null",
               "integer"
             ],
             "format": "int32"
           },
           "detail": {
             "type": [
               "null",
               "string"
             ]
           },
           "instance": {
             "type": [
               "null",
               "string"
             ]
           },
           "errors": {
             "type": "object",
             "additionalProperties": {
               "type": "array",
               "items": {
                 "type": "string"
               }
             }
           }
         }
       }
     },
     "securitySchemes": {
       "Bearer": {
         "type": "http",
         "description": "El token de acceso, sin la palabra «Bearer» delante.",
         "scheme": "bearer",
         "bearerFormat": "JWT"
       }
     }
   },
   "tags": [
     {
       "name": "Tramos"
     }
   ]
 }



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.0206 Seconds
[rc=0]

### 4. El contrato escrito primero contra el documento generado
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~coincide_con_el_contrato --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Firma del contrato escrito: 53 líneas; del documento generado: 29; en las dos: 26.

En las dos:
  = AltaDeTramoRequest.codigo: null|string
  = GET /api/tramos
  = GET /api/tramos · 200: array<TramoResponse>
  = GET /api/tramos · 400: ValidationProblemDetails
  = GET /api/tramos · 401: sin cuerpo
  = GET /api/tramos · parámetro ruta en query: string
  = GET /api/tramos · seguridad Bearer
  = GET /api/tramos/{id}
  = GET /api/tramos/{id} · 200: TramoResponse
  = GET /api/tramos/{id} · 401: sin cuerpo
  = GET /api/tramos/{id} · 404: ProblemDetails
  = GET /api/tramos/{id} · parámetro id en path: string
  = GET /api/tramos/{id} · seguridad Bearer
  = POST /api/tramos
  = POST /api/tramos · 201: sin cuerpo
  = POST /api/tramos · 400: ValidationProblemDetails
  = POST /api/tramos · 401: sin cuerpo
  = POST /api/tramos · 422: ProblemDetails
  = POST /api/tramos · pedido: AltaDeTramoRequest
  = POST /api/tramos · seguridad Bearer
  = TramoResponse.codigo: null|string
  = TramoResponse.id: string
  = TramoResponse.progresivaDestinoKm: number
  = TramoResponse.progresivaOrigenKm: number
  = TramoResponse.superficie: string
  = esquema de seguridad Bearer: http bearer
Sólo en el contrato escrito (27):
  - AltaDeBacheoRequest.areaM2: number
  - AltaDeBacheoRequest.progresivaKm: number
  - AltaDeTramoRequest.progresivaDestinoKm: number
  - AltaDeTramoRequest.progresivaOrigenKm: number
  - AltaDeTramoRequest.superficie: string
  - BacheoResponse.areaM2: number
  - BacheoResponse.estado: string
  - BacheoResponse.id: string
  - BacheoResponse.progresivaKm: number
  - BacheoResponse.tramoId: string
  - GET /api/bacheos/{id}
  - GET /api/bacheos/{id} · 200: BacheoResponse
  - GET /api/bacheos/{id} · 401: sin cuerpo
  - GET /api/bacheos/{id} · 404: ProblemDetails
  - GET /api/bacheos/{id} · parámetro id en path: string
  - GET /api/bacheos/{id} · seguridad Bearer
  - POST /api/tramos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos
  - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
  - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
  - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
Sólo en el documento generado (3):
  + AltaDeTramoRequest.progresivaDestinoKm: null|number
  + AltaDeTramoRequest.progresivaOrigenKm: null|number
  + AltaDeTramoRequest.superficie: null|string

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo [168 ms]
  Standard Output Messages:
 Firma del contrato escrito: 53 líneas; del documento generado: 29; en las dos: 26.
 
 En las dos:
   = AltaDeTramoRequest.codigo: null|string
   = GET /api/tramos
   = GET /api/tramos · 200: array<TramoResponse>
   = GET /api/tramos · 400: ValidationProblemDetails
   = GET /api/tramos · 401: sin cuerpo
   = GET /api/tramos · parámetro ruta en query: string
   = GET /api/tramos · seguridad Bearer
   = GET /api/tramos/{id}
   = GET /api/tramos/{id} · 200: TramoResponse
   = GET /api/tramos/{id} · 401: sin cuerpo
   = GET /api/tramos/{id} · 404: ProblemDetails
   = GET /api/tramos/{id} · parámetro id en path: string
   = GET /api/tramos/{id} · seguridad Bearer
   = POST /api/tramos
   = POST /api/tramos · 201: sin cuerpo
   = POST /api/tramos · 400: ValidationProblemDetails
   = POST /api/tramos · 401: sin cuerpo
   = POST /api/tramos · 422: ProblemDetails
   = POST /api/tramos · pedido: AltaDeTramoRequest
   = POST /api/tramos · seguridad Bearer
   = TramoResponse.codigo: null|string
   = TramoResponse.id: string
   = TramoResponse.progresivaDestinoKm: number
   = TramoResponse.progresivaOrigenKm: number
   = TramoResponse.superficie: string
   = esquema de seguridad Bearer: http bearer
 Sólo en el contrato escrito (27):
   - AltaDeBacheoRequest.areaM2: number
   - AltaDeBacheoRequest.progresivaKm: number
   - AltaDeTramoRequest.progresivaDestinoKm: number
   - AltaDeTramoRequest.progresivaOrigenKm: number
   - AltaDeTramoRequest.superficie: string
   - BacheoResponse.areaM2: number
   - BacheoResponse.estado: string
   - BacheoResponse.id: string
   - BacheoResponse.progresivaKm: number
   - BacheoResponse.tramoId: string
   - GET /api/bacheos/{id}
   - GET /api/bacheos/{id} · 200: BacheoResponse
   - GET /api/bacheos/{id} · 401: sin cuerpo
   - GET /api/bacheos/{id} · 404: ProblemDetails
   - GET /api/bacheos/{id} · parámetro id en path: string
   - GET /api/bacheos/{id} · seguridad Bearer
   - POST /api/tramos · 403: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos
   - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
   - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
   - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
 Sólo en el documento generado (3):
   + AltaDeTramoRequest.progresivaDestinoKm: null|number
   + AltaDeTramoRequest.progresivaOrigenKm: null|number
   + AltaDeTramoRequest.superficie: null|string



Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 0.8305 Seconds
[rc=0]

### 5. Lo declarado y lo exigido: 401 sin token en cada operación que declara seguridad, y con un token vencido o de otra clave; Scalar, público
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~401|FullyQualifiedName~Scalar_se_sirve --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-003348b1d68ddbdab9226cb19bf00cbb-21c538e80974647c-00"}


> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-feda36e13ebe696f87f87a9b653d26c9-da8c597e70e4034b-00"}

(con Authorization: Bearer <token>)
> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"29421bd9-f333-4c8f-9db0-c2996f05bd9c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"b3589a15-51bc-44fe-9aae-be89b7d3ee40","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


> POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer
> GET /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer
> GET /api/tramos/46d11540-4fba-4eda-ac5d-e7bacb2982d4 (sin token; declara seguridad: sí)
< 401 Unauthorized; WWW-Authenticate: Bearer

> GET /scalar/v1 (sin token)
< 200 OK; text/html
< <title>Tramos — API</title>
< {"authentication":{"preferredSecurityScheme":["Bearer"]},"favicon":"favicon.svg","_integration":"dotnet","sources":[{"title":"v1","url":"openapi/v1.json"}]},

> GET /api/tramos?ruta=RN9999 (token vencido)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 09:52:36'"
> GET /api/tramos?ruta=RN9999 (token de otra clave)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_sin_token_401_no_guarda_nada [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 401 Unauthorized
 < WWW-Authenticate: Bearer
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-003348b1d68ddbdab9226cb19bf00cbb-21c538e80974647c-00"}
 


  Passed Sin_token_401_y_con_token_200_con_los_tramos_de_la_ruta [313 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 401 Unauthorized
 < WWW-Authenticate: Bearer
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-feda36e13ebe696f87f87a9b653d26c9-da8c597e70e4034b-00"}
 
 (con Authorization: Bearer <token>)
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"29421bd9-f333-4c8f-9db0-c2996f05bd9c","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"b3589a15-51bc-44fe-9aae-be89b7d3ee40","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 


  Passed Cada_operacion_que_declara_seguridad_responde_401_sin_token [111 ms]
  Standard Output Messages:
 > POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
 < 401 Unauthorized; WWW-Authenticate: Bearer
 > GET /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
 < 401 Unauthorized; WWW-Authenticate: Bearer
 > GET /api/tramos/46d11540-4fba-4eda-ac5d-e7bacb2982d4 (sin token; declara seguridad: sí)
 < 401 Unauthorized; WWW-Authenticate: Bearer


  Passed Scalar_se_sirve_sin_credencial_apunta_al_documento_y_ofrece_el_esquema_Bearer [82 ms]
  Standard Output Messages:
 > GET /scalar/v1 (sin token)
 < 200 OK; text/html
 < <title>Tramos — API</title>
 < {"authentication":{"preferredSecurityScheme":["Bearer"]},"favicon":"favicon.svg","_integration":"dotnet","sources":[{"title":"v1","url":"openapi/v1.json"}]},


  Passed Un_token_vencido_o_firmado_con_otra_clave_tambien_401 [4 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999 (token vencido)
 < 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 09:52:36'"
 > GET /api/tramos?ruta=RN9999 (token de otra clave)
 < 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"



Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 2.5629 Seconds
[rc=0]

### 6. Sin token y con token, con base: la misma consulta y el alta
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~ConYSinToken --logger console;verbosity=detailed
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ae9e9cf6cfdf2bcf6e5b546d19201f95-88089f27a66fff34-00"}


> GET /api/tramos?ruta=RN9999
< 401 Unauthorized
< WWW-Authenticate: Bearer
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-c876696f85473ebfe498618b587cbb46-6aee2240fc21c065-00"}

(con Authorization: Bearer <token>)
> GET /api/tramos?ruta=RN9999
< 200 OK
< Content-Type: application/json; charset=utf-8
< [{"id":"41465f6f-acd3-4e8b-9176-23526589fbcc","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"c717936e-c459-4a60-a7f1-d309c746ecef","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]


NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_sin_token_401_no_guarda_nada [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 401 Unauthorized
 < WWW-Authenticate: Bearer
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-ae9e9cf6cfdf2bcf6e5b546d19201f95-88089f27a66fff34-00"}
 


  Passed Sin_token_401_y_con_token_200_con_los_tramos_de_la_ruta [296 ms]
  Standard Output Messages:
 > GET /api/tramos?ruta=RN9999
 < 401 Unauthorized
 < WWW-Authenticate: Bearer
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-c876696f85473ebfe498618b587cbb46-6aee2240fc21c065-00"}
 
 (con Authorization: Bearer <token>)
 > GET /api/tramos?ruta=RN9999
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < [{"id":"41465f6f-acd3-4e8b-9176-23526589fbcc","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"c717936e-c459-4a60-a7f1-d309c746ecef","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}]
 



Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 2.2807 Seconds
[rc=0]

### 7. Falla provocada: la API deja de publicar el documento (sin MapOpenApi)
$ diff /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
74c74
<     app.MapOpenApi().AllowAnonymous();
---
>     // app.MapOpenApi().AllowAnonymous();
[rc=1]
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter FullyQualifiedName~Contrato.
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.6.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.6.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.6.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.6.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.6.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.6.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Cada_operacion_que_declara_seguridad_responde_401_sin_token [220 ms]
  Error Message:
   System.Net.Http.HttpRequestException : Response status code does not indicate success: 401 (Unauthorized).
  Stack Trace:
     at System.Net.Http.HttpResponseMessage.EnsureSuccessStatusCode()
   at System.Net.Http.HttpClient.GetStringAsyncCore(HttpRequestMessage request, CancellationToken cancellationToken)
   at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.Cada_operacion_que_declara_seguridad_responde_401_sin_token() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 133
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

  Failed El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo [6 ms]
  Error Message:
   System.Net.Http.HttpRequestException : Response status code does not indicate success: 401 (Unauthorized).
  Stack Trace:
     at System.Net.Http.HttpResponseMessage.EnsureSuccessStatusCode()
   at System.Net.Http.HttpClient.GetStringAsyncCore(HttpRequestMessage request, CancellationToken cancellationToken)
   at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 103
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

  Failed El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos [72 ms]
  Error Message:
     Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK))
  Expected: OK
  But was:  Unauthorized

  Stack Trace:
     at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 86
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 86


  Standard Output Messages:
 > GET /openapi/v1.json (sin token)
 < 401 Unauthorized; application/problem+json



Failed!  - Failed:     3, Passed:     2, Skipped:     0, Total:     5, Duration: 715 ms - Tramos.WebAPI.Tests.dll (net10.0)
[rc=1]
$ cp /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
[rc=0]

### 8. Falla provocada: el código cambia y el contrato no (un campo de TramoResponse cambia de nombre)
$ diff /tmp/TramoResponse.cs.orig src/EJ-N3.6.Tramos.Contracts/TramoResponse.cs
16c16
<     decimal ProgresivaOrigenKm,
---
>     decimal OrigenKm,
[rc=1]
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter FullyQualifiedName~coincide_con_el_contrato --logger console;verbosity=detailed
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.6.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.6.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.6.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.6.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.6.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.6.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Firma del contrato escrito: 53 líneas; del documento generado: 29; en las dos: 25.

En las dos:
  = AltaDeTramoRequest.codigo: null|string
  = GET /api/tramos
  = GET /api/tramos · 200: array<TramoResponse>
  = GET /api/tramos · 400: ValidationProblemDetails
  = GET /api/tramos · 401: sin cuerpo
  = GET /api/tramos · parámetro ruta en query: string
  = GET /api/tramos · seguridad Bearer
  = GET /api/tramos/{id}
  = GET /api/tramos/{id} · 200: TramoResponse
  = GET /api/tramos/{id} · 401: sin cuerpo
  = GET /api/tramos/{id} · 404: ProblemDetails
  = GET /api/tramos/{id} · parámetro id en path: string
  = GET /api/tramos/{id} · seguridad Bearer
  = POST /api/tramos
  = POST /api/tramos · 201: sin cuerpo
  = POST /api/tramos · 400: ValidationProblemDetails
  = POST /api/tramos · 401: sin cuerpo
  = POST /api/tramos · 422: ProblemDetails
  = POST /api/tramos · pedido: AltaDeTramoRequest
  = POST /api/tramos · seguridad Bearer
  = TramoResponse.codigo: null|string
  = TramoResponse.id: string
  = TramoResponse.progresivaDestinoKm: number
  = TramoResponse.superficie: string
  = esquema de seguridad Bearer: http bearer
Sólo en el contrato escrito (28):
  - AltaDeBacheoRequest.areaM2: number
  - AltaDeBacheoRequest.progresivaKm: number
  - AltaDeTramoRequest.progresivaDestinoKm: number
  - AltaDeTramoRequest.progresivaOrigenKm: number
  - AltaDeTramoRequest.superficie: string
  - BacheoResponse.areaM2: number
  - BacheoResponse.estado: string
  - BacheoResponse.id: string
  - BacheoResponse.progresivaKm: number
  - BacheoResponse.tramoId: string
  - GET /api/bacheos/{id}
  - GET /api/bacheos/{id} · 200: BacheoResponse
  - GET /api/bacheos/{id} · 401: sin cuerpo
  - GET /api/bacheos/{id} · 404: ProblemDetails
  - GET /api/bacheos/{id} · parámetro id en path: string
  - GET /api/bacheos/{id} · seguridad Bearer
  - POST /api/tramos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos
  - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
  - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
  - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
  - TramoResponse.progresivaOrigenKm: number
Sólo en el documento generado (4):
  + AltaDeTramoRequest.progresivaDestinoKm: null|number
  + AltaDeTramoRequest.progresivaOrigenKm: null|number
  + AltaDeTramoRequest.superficie: null|string
  + TramoResponse.origenKm: number

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo [514 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   El código publica algo que el contrato no dice.
Assert.That(soloEnElCodigo, Is.EquivalentTo(DiferenciasSabidas.Select(d => d.Generado)))
  Expected: equivalent to < "AltaDeTramoRequest.superficie: null|string", "AltaDeTramoRequest.progresivaOrigenKm: null|number", "AltaDeTramoRequest.progresivaDestinoKm: null|number" >
  But was:  < "AltaDeTramoRequest.progresivaDestinoKm: null|number", "AltaDeTramoRequest.progresivaOrigenKm: null|number", "AltaDeTramoRequest.superficie: null|string", "TramoResponse.origenKm: number" >
  Extra (1): < "TramoResponse.origenKm: number" >

  2)   El contrato dice algo que el código no cumple.
Assert.That(soloEnElContrato, Is.EquivalentTo(PendienteDeCodigo.Concat(DiferenciasSabidas.Select(d => d.Contrato))))
  Expected: equivalent to < "GET /api/bacheos/{id}", "GET /api/bacheos/{id} · 200: BacheoResponse", "GET /api/bacheos/{id} · 401: sin cuerpo", "GET /api/bacheos/{id} · 404: ProblemDetails", "GET /api/bacheos/{id} · parámetro id en path: string", "GET /api/bacheos/{id} · seguridad Bearer", "POST /api/tramos/{tramoId}/bacheos", "POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo", "POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails", "POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo"... >
  But was:  < "AltaDeBacheoRequest.areaM2: number", "AltaDeBacheoRequest.progresivaKm: number", "AltaDeTramoRequest.progresivaDestinoKm: number", "AltaDeTramoRequest.progresivaOrigenKm: number", "AltaDeTramoRequest.superficie: string", "BacheoResponse.areaM2: number", "BacheoResponse.estado: string", "BacheoResponse.id: string", "BacheoResponse.progresivaKm: number", "BacheoResponse.tramoId: string"... >
  Extra (1): < "TramoResponse.progresivaOrigenKm: number" >


  Stack Trace:
     at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 121
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.<>c__DisplayClass7_0.<El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo>b__0() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 123
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 121

2)    at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.<>c__DisplayClass7_0.<El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo>b__0() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 125
   at NUnit.Framework.Assert.Multiple(TestDelegate testDelegate)
   at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 121


  Standard Output Messages:
 Firma del contrato escrito: 53 líneas; del documento generado: 29; en las dos: 25.
 
 En las dos:
   = AltaDeTramoRequest.codigo: null|string
   = GET /api/tramos
   = GET /api/tramos · 200: array<TramoResponse>
   = GET /api/tramos · 400: ValidationProblemDetails
   = GET /api/tramos · 401: sin cuerpo
   = GET /api/tramos · parámetro ruta en query: string
   = GET /api/tramos · seguridad Bearer
   = GET /api/tramos/{id}
   = GET /api/tramos/{id} · 200: TramoResponse
   = GET /api/tramos/{id} · 401: sin cuerpo
   = GET /api/tramos/{id} · 404: ProblemDetails
   = GET /api/tramos/{id} · parámetro id en path: string
   = GET /api/tramos/{id} · seguridad Bearer
   = POST /api/tramos
   = POST /api/tramos · 201: sin cuerpo
   = POST /api/tramos · 400: ValidationProblemDetails
   = POST /api/tramos · 401: sin cuerpo
   = POST /api/tramos · 422: ProblemDetails
   = POST /api/tramos · pedido: AltaDeTramoRequest
   = POST /api/tramos · seguridad Bearer
   = TramoResponse.codigo: null|string
   = TramoResponse.id: string
   = TramoResponse.progresivaDestinoKm: number
   = TramoResponse.superficie: string
   = esquema de seguridad Bearer: http bearer
 Sólo en el contrato escrito (28):
   - AltaDeBacheoRequest.areaM2: number
   - AltaDeBacheoRequest.progresivaKm: number
   - AltaDeTramoRequest.progresivaDestinoKm: number
   - AltaDeTramoRequest.progresivaOrigenKm: number
   - AltaDeTramoRequest.superficie: string
   - BacheoResponse.areaM2: number
   - BacheoResponse.estado: string
   - BacheoResponse.id: string
   - BacheoResponse.progresivaKm: number
   - BacheoResponse.tramoId: string
   - GET /api/bacheos/{id}
   - GET /api/bacheos/{id} · 200: BacheoResponse
   - GET /api/bacheos/{id} · 401: sin cuerpo
   - GET /api/bacheos/{id} · 404: ProblemDetails
   - GET /api/bacheos/{id} · parámetro id en path: string
   - GET /api/bacheos/{id} · seguridad Bearer
   - POST /api/tramos · 403: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos
   - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
   - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
   - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
   - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
   - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
   - TramoResponse.progresivaOrigenKm: number
 Sólo en el documento generado (4):
   + AltaDeTramoRequest.progresivaDestinoKm: null|number
   + AltaDeTramoRequest.progresivaOrigenKm: null|number
   + AltaDeTramoRequest.superficie: null|string
   + TramoResponse.origenKm: number



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 2.2815 Seconds
[rc=1]
$ cp /tmp/TramoResponse.cs.orig src/EJ-N3.6.Tramos.Contracts/TramoResponse.cs
[rc=0]

### 9. Falla provocada: el documento declara seguridad y la API no la exige (sin la política por omisión)
$ diff /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
59c59
<     opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
---
>     { });
[rc=1]
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter FullyQualifiedName~responde_401_sin_token --logger console;verbosity=detailed
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.6.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.6.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.6.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.6.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N3.6.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.6.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
< 400 Bad Request; WWW-Authenticate: 

NUnit Adapter 5.0.0.0: Test execution complete
  Failed Cada_operacion_que_declara_seguridad_responde_401_sin_token [608 ms]
  Error Message:
     Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized))
  Expected: Unauthorized
  But was:  BadRequest

  Stack Trace:
     at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.Cada_operacion_que_declara_seguridad_responde_401_sin_token() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 150
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Execution.SimpleWorkItem.<>c__DisplayClass3_0.<PerformWork>b__0()
   at NUnit.Framework.Internal.ContextUtils.<>c__DisplayClass1_0`1.<DoIsolated>b__0(Object _)

1)    at Tramos.WebAPI.Tests.Contrato.DocumentoOpenApiTests.Cada_operacion_que_declara_seguridad_responde_401_sin_token() in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/DocumentoOpenApiTests.cs:line 150


  Standard Output Messages:
 > POST /api/tramos?ruta=RN9999 (sin token; declara seguridad: sí)
 < 400 Bad Request; WWW-Authenticate: 



Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 2.4950 Seconds
[rc=1]
$ cp /tmp/Program.cs.orig src/EJ-N3.6.Tramos.WebAPI/Program.cs
[rc=0]

### 10. Estado final: todas las pruebas, con base
$ dotnet test EJ-N3.6-Contrato-OpenAPI.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N3.6.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N3.6.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N3.6.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 35 ms - Tramos.Application.Tests.dll (net10.0)
  EJ-N3.6.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
  EJ-N3.6.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 81 ms - Tramos.Domain.Tests.dll (net10.0)
  EJ-N3.6.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N3.6.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N3.6.Tramos.Infrastructure.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    34, Skipped:     0, Total:    34, Duration: 5 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N3.6.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    30, Skipped:     0, Total:    30, Duration: 5 s - Tramos.WebAPI.Tests.dll (net10.0)
[rc=0]
2026-12-09T09:58:19+00:00
```

## Corridas que se sumaron después (2026-12-09, de 11:15:56 a 11:16:35, hora de Argentina)

Sobre la misma carpeta, sin base (ninguna de estas pruebas la abre), con la misma imagen del SDK (`dotnet --version` da 10.0.403; `dotnet build`, 0 avisos y 0 errores). Cada cambio se deshace con `cp` o `rm` al terminar su paso. Las salidas de `dotnet test` van sin los `Stack Trace` ni la copia de cada salida en `Standard Output Messages`, y sin las líneas de compilación.

### 11. Falla provocada: el controlador sin `ProducesResponseType`. Cada operación queda con un 200 y el 401

```text
$ cp src/EJ-N3.6.Tramos.WebAPI/Controllers/TramosController.cs /tmp/TramosController.cs
[rc=0]

$ sed -i '/\[ProducesResponseType/d' src/EJ-N3.6.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]

$ diff /tmp/TramosController.cs src/EJ-N3.6.Tramos.WebAPI/Controllers/TramosController.cs
33,35d32
<     [ProducesResponseType(StatusCodes.Status201Created)]
<     [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
<     [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
56,57d52
<     [ProducesResponseType<TramoResponse>(StatusCodes.Status200OK)]
<     [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
66,67d60
<     [ProducesResponseType<IReadOnlyList<TramoResponse>>(StatusCodes.Status200OK)]
<     [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
[rc=1]

$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~El_documento_se_publica" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.6.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> GET /openapi/v1.json (sin token)
< 200 OK; application/json; charset=utf-8
openapi: 3.1.1
POST  /api/tramos          [200, 401]
GET   /api/tramos          [200, 401]
GET   /api/tramos/{id}     [200, 401]

(el documento completo, resumido debajo)

NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos [579 ms]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 2.4489 Seconds
[rc=0]

$ cp /tmp/TramosController.cs src/EJ-N3.6.Tramos.WebAPI/Controllers/TramosController.cs
[rc=0]
```

Las respuestas de cada operación, tomadas del documento completo de esta corrida (el resto del documento es igual al del paso 3, salvo que faltan los esquemas `ProblemDetails` y `ValidationProblemDetails`; comparado con un script):

```json
{
  "POST /api/tramos": {
    "200": {
      "description": "OK"
    },
    "401": {
      "description": "Sin identificar: falta el token o no es válido."
    }
  },
  "GET /api/tramos": {
    "200": {
      "description": "OK",
      "content": {
        "text/plain": {
          "schema": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/TramoResponse"
            }
          }
        },
        "application/json": {
          "schema": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/TramoResponse"
            }
          }
        },
        "text/json": {
          "schema": {
            "type": "array",
            "items": {
              "$ref": "#/components/schemas/TramoResponse"
            }
          }
        }
      }
    },
    "401": {
      "description": "Sin identificar: falta el token o no es válido."
    }
  },
  "GET /api/tramos/{id}": {
    "200": {
      "description": "OK",
      "content": {
        "text/plain": {
          "schema": {
            "$ref": "#/components/schemas/TramoResponse"
          }
        },
        "application/json": {
          "schema": {
            "$ref": "#/components/schemas/TramoResponse"
          }
        },
        "text/json": {
          "schema": {
            "$ref": "#/components/schemas/TramoResponse"
          }
        }
      }
    },
    "401": {
      "description": "Sin identificar: falta el token o no es válido."
    }
  }
}
```

El alta devuelve `IActionResult`, así que el generador no sabe qué responde y pone un 200 sin cuerpo; las consultas devuelven `ActionResult<…>`, y su 200 trae el tipo. La prueba del paso 3 queda en verde porque imprime los códigos y no los compara; la que los compara es la del paso 4, con la firma, y en esta corrida no se corrió sin los atributos.

### 12. Un null en un dato obligatorio del alta: 400 (prueba de comprobación)

La prueba se escribió para esta corrida (en `/s/`, la carpeta de la corrida, fuera del repo) y se borró al terminar; no queda en el ejemplo:

```csharp
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>Corrida de comprobación (no queda en el ejemplo): un null en un dato obligatorio del alta.</summary>
public class PedidoConNullTests
{
    [TestCase("""{"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}""")]
    [TestCase("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":null,"progresivaDestinoKm":31.5}""")]
    public async Task Un_null_en_un_dato_obligatorio_da_400(string json)
    {
        using var fabrica = ApiSinBase.Crear();
        using var cliente = fabrica.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenDePrueba.Crear());
        var respuesta = await cliente.PostAsync("/api/tramos", new StringContent(json, Encoding.UTF8, "application/json"));
        TestContext.Out.WriteLine("> POST /api/tramos (con token)");
        TestContext.Out.WriteLine($"> {json}");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; {respuesta.Content.Headers.ContentType}");
        TestContext.Out.WriteLine($"< {await respuesta.Content.ReadAsStringAsync()}");
        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
```

```text
$ cp /s/PedidoConNullTests.cs tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/PedidoConNullTests.cs
[rc=0]

$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~PedidoConNull" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.6.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI
> POST /api/tramos (con token)
> {"codigo":"RN99990040","superficie":null,"progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request; application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-e9e0a8281b5c6e8068ac5d2020ee3848-d8a9a255290f3be2-00"}
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/tmp/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://*:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/src/EJ-N3.6.Tramos.WebAPI
> POST /api/tramos (con token)
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":null,"progresivaDestinoKm":31.5}
< 400 Bad Request; application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaOrigenKm":["The ProgresivaOrigenKm field is required."]},"traceId":"00-1c4b2e406a1648a1b5fca90b73afd637-08bd1bf18e304965-00"}
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_null_en_un_dato_obligatorio_da_400("{\"codigo\":\"RN99990040\",\"superficie\":null,\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [689 ms]
  Passed Un_null_en_un_dato_obligatorio_da_400("{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":null,\"progresivaDestinoKm\":31.5}") [114 ms]
Test Run Successful.
Total tests: 2
     Passed: 2
 Total time: 1.8604 Seconds
[rc=0]

$ rm tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/PedidoConNullTests.cs
[rc=0]
```

### 13. La firma con el `required`: la comparación queda en rojo y nombra las diferencias

Una variante de `Firma.cs` (en `/s/`, fuera del repo; el `diff` muestra las líneas que suma) que suma una línea por cada campo obligatorio de los modelos del caso. Se repuso al terminar:

```text
$ cp tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/Firma.cs /tmp/Firma.cs
[rc=0]

$ cp /s/Firma.required.cs tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/Firma.cs
[rc=0]

$ diff /tmp/Firma.cs tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/Firma.cs
49a50,54
>         foreach (var nombre in delCaso)
>             if (esquemas.GetProperty(nombre).TryGetProperty("required", out var obligatorios))
>                 foreach (var campo in obligatorios.EnumerateArray())
>                     lineas.Add($"{nombre}.{campo.GetString()}: obligatorio");
>
[rc=1]

$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~coincide_con_el_contrato" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.6.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
Firma del contrato escrito: 58 líneas; del documento generado: 38; en las dos: 29.

En las dos:
  = AltaDeTramoRequest.codigo: null|string
  = AltaDeTramoRequest.progresivaDestinoKm: obligatorio
  = AltaDeTramoRequest.progresivaOrigenKm: obligatorio
  = AltaDeTramoRequest.superficie: obligatorio
  = GET /api/tramos
  = GET /api/tramos · 200: array<TramoResponse>
  = GET /api/tramos · 400: ValidationProblemDetails
  = GET /api/tramos · 401: sin cuerpo
  = GET /api/tramos · parámetro ruta en query: string
  = GET /api/tramos · seguridad Bearer
  = GET /api/tramos/{id}
  = GET /api/tramos/{id} · 200: TramoResponse
  = GET /api/tramos/{id} · 401: sin cuerpo
  = GET /api/tramos/{id} · 404: ProblemDetails
  = GET /api/tramos/{id} · parámetro id en path: string
  = GET /api/tramos/{id} · seguridad Bearer
  = POST /api/tramos
  = POST /api/tramos · 201: sin cuerpo
  = POST /api/tramos · 400: ValidationProblemDetails
  = POST /api/tramos · 401: sin cuerpo
  = POST /api/tramos · 422: ProblemDetails
  = POST /api/tramos · pedido: AltaDeTramoRequest
  = POST /api/tramos · seguridad Bearer
  = TramoResponse.codigo: null|string
  = TramoResponse.id: string
  = TramoResponse.progresivaDestinoKm: number
  = TramoResponse.progresivaOrigenKm: number
  = TramoResponse.superficie: string
  = esquema de seguridad Bearer: http bearer
Sólo en el contrato escrito (29):
  - AltaDeBacheoRequest.areaM2: number
  - AltaDeBacheoRequest.areaM2: obligatorio
  - AltaDeBacheoRequest.progresivaKm: number
  - AltaDeBacheoRequest.progresivaKm: obligatorio
  - AltaDeTramoRequest.progresivaDestinoKm: number
  - AltaDeTramoRequest.progresivaOrigenKm: number
  - AltaDeTramoRequest.superficie: string
  - BacheoResponse.areaM2: number
  - BacheoResponse.estado: string
  - BacheoResponse.id: string
  - BacheoResponse.progresivaKm: number
  - BacheoResponse.tramoId: string
  - GET /api/bacheos/{id}
  - GET /api/bacheos/{id} · 200: BacheoResponse
  - GET /api/bacheos/{id} · 401: sin cuerpo
  - GET /api/bacheos/{id} · 404: ProblemDetails
  - GET /api/bacheos/{id} · parámetro id en path: string
  - GET /api/bacheos/{id} · seguridad Bearer
  - POST /api/tramos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos
  - POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo
  - POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails
  - POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string
  - POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest
  - POST /api/tramos/{tramoId}/bacheos · seguridad Bearer
Sólo en el documento generado (9):
  + AltaDeTramoRequest.codigo: obligatorio
  + AltaDeTramoRequest.progresivaDestinoKm: null|number
  + AltaDeTramoRequest.progresivaOrigenKm: null|number
  + AltaDeTramoRequest.superficie: null|string
  + TramoResponse.codigo: obligatorio
  + TramoResponse.id: obligatorio
  + TramoResponse.progresivaDestinoKm: obligatorio
  + TramoResponse.progresivaOrigenKm: obligatorio
  + TramoResponse.superficie: obligatorio

NUnit Adapter 5.0.0.0: Test execution complete
  Failed El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo [407 ms]
  Error Message:
   Multiple failures or warnings in test:
  1)   El código publica algo que el contrato no dice.
Assert.That(soloEnElCodigo, Is.EquivalentTo(DiferenciasSabidas.Select(d => d.Generado)))
  Expected: equivalent to < "AltaDeTramoRequest.superficie: null|string", "AltaDeTramoRequest.progresivaOrigenKm: null|number", "AltaDeTramoRequest.progresivaDestinoKm: null|number" >
  But was:  < "AltaDeTramoRequest.codigo: obligatorio", "AltaDeTramoRequest.progresivaDestinoKm: null|number", "AltaDeTramoRequest.progresivaOrigenKm: null|number", "AltaDeTramoRequest.superficie: null|string", "TramoResponse.codigo: obligatorio", "TramoResponse.id: obligatorio", "TramoResponse.progresivaDestinoKm: obligatorio", "TramoResponse.progresivaOrigenKm: obligatorio", "TramoResponse.superficie: obligatorio" >
  Extra (6): < "AltaDeTramoRequest.codigo: obligatorio", "TramoResponse.codigo: obligatorio", "TramoResponse.id: obligatorio", "TramoResponse.progresivaDestinoKm: obligatorio", "TramoResponse.progresivaOrigenKm: obligatorio", "TramoResponse.superficie: obligatorio" >

  2)   El contrato dice algo que el código no cumple.
Assert.That(soloEnElContrato, Is.EquivalentTo(PendienteDeCodigo.Concat(DiferenciasSabidas.Select(d => d.Contrato))))
  Expected: equivalent to < "GET /api/bacheos/{id}", "GET /api/bacheos/{id} · 200: BacheoResponse", "GET /api/bacheos/{id} · 401: sin cuerpo", "GET /api/bacheos/{id} · 404: ProblemDetails", "GET /api/bacheos/{id} · parámetro id en path: string", "GET /api/bacheos/{id} · seguridad Bearer", "POST /api/tramos/{tramoId}/bacheos", "POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo", "POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails", "POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo"... >
  But was:  < "AltaDeBacheoRequest.areaM2: number", "AltaDeBacheoRequest.areaM2: obligatorio", "AltaDeBacheoRequest.progresivaKm: number", "AltaDeBacheoRequest.progresivaKm: obligatorio", "AltaDeTramoRequest.progresivaDestinoKm: number", "AltaDeTramoRequest.progresivaOrigenKm: number", "AltaDeTramoRequest.superficie: string", "BacheoResponse.areaM2: number", "BacheoResponse.estado: string", "BacheoResponse.id: string"... >
  Extra (2): < "AltaDeBacheoRequest.areaM2: obligatorio", "AltaDeBacheoRequest.progresivaKm: obligatorio" >

Test Run Failed.
Total tests: 1
     Failed: 1
 Total time: 2.0507 Seconds
[rc=1]

$ cp /tmp/Firma.cs tests/EJ-N3.6.Tramos.WebAPI.Tests/Contrato/Firma.cs
[rc=0]
```

### 14. Sin `ClockSkew = TimeSpan.Zero`: el token vencido hace 5 minutos sigue en 401

```text
$ cp src/EJ-N3.6.Tramos.WebAPI/Program.cs /tmp/Program.cs
[rc=0]

$ sed -i '/ClockSkew = TimeSpan.Zero,/d' src/EJ-N3.6.Tramos.WebAPI/Program.cs
[rc=0]

$ diff /tmp/Program.cs src/EJ-N3.6.Tramos.WebAPI/Program.cs
52d51
<             ClockSkew = TimeSpan.Zero,
[rc=1]

$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --filter "FullyQualifiedName~Un_token_vencido" --logger "console;verbosity=detailed" 2>&1 | grep -v -E '^  (Determining|All projects|EJ-N3.6.Tramos)'
Test run for /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/01-Clean/EJ-N3.6-Contrato-OpenAPI/tests/EJ-N3.6.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
   NUnit3TestExecutor discovered 1 of 1 NUnit test cases using Current Discovery mode, Non-Explicit run
> GET /api/tramos?ruta=RN9999 (token vencido)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '12/09/2026 14:11:25'"
> GET /api/tramos?ruta=RN9999 (token de otra clave)
< 401 Unauthorized; WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_token_vencido_o_firmado_con_otra_clave_tambien_401 [156 ms]
Test Run Successful.
Total tests: 1
     Passed: 1
 Total time: 1.1761 Seconds
[rc=0]

$ cp /tmp/Program.cs src/EJ-N3.6.Tramos.WebAPI/Program.cs
[rc=0]
```

El token de prueba vence 5 minutos antes de crearse, y la tolerancia por omisión es de 5 minutos: el pedido llega apenas después de ese borde y el token ya no vale. Un token vencido hace menos de 5 minutos no se probó.

### 15. Estado final: todo repuesto, las pruebas sin base

```text
$ dotnet test EJ-N3.6-Contrato-OpenAPI.slnx --filter "Category!=Base" 2>&1 | grep -E '^(Passed|Failed)!'
Passed!  - Failed:     0, Passed:    45, Skipped:     0, Total:    45, Duration: 45 ms - Tramos.Domain.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10, Duration: 50 ms - Tramos.Application.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 737 ms - Tramos.Infrastructure.Tests.dll (net10.0)
[rc=0]
```

## Corrida del 2026-12-10: Scalar en un navegador

Hasta acá, las corridas del 2026-12-09. Ésta abre `/scalar/v1` en Chromium y manda una operación desde la página, sin token y con token. El código del ejemplo no cambió.

- **Fecha:** 2026-12-10, de 06:26:05 a 06:28:00 (hora de Argentina; 09:26:05 a 09:28:00 UTC).
- **Imágenes:** `postgis/postgis:18-3.7`, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34, sin interfaz).
- **Cómo se corrió.** Tres contenedores en la red de la base. El del SDK compila, deja la base `tramos_api` migrada y con el conjunto de ejemplo (la prueba con base `ConYSinTokenTests` hace eso al empezar: rutas `RN9999`, `RN9998` y `RH0001`, tramos `RN99990020` y `RN99990030`) y publica la API. El del navegador levanta la API publicada en desarrollo, con la clave, el emisor y la audiencia de `TokenDePrueba` (ILUSTRATIVOS), y la recorre. Los guiones están en `capturas/`: `preparar.sh` (el SDK), `scalar.sh` y `scalar.mjs` (el navegador); la salida del navegador, entera, en `capturas/scalar.txt`.

```bash
docker run -d --rm --name ej-n3-6-pg -e POSTGRES_PASSWORD=guias --tmpfs /var/lib/postgresql postgis/postgis:18-3.7
docker run --rm --network container:ej-n3-6-pg --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -v "$PWD":/rg:ro -v <carpeta de trabajo>:/g7 mcr.microsoft.com/dotnet/sdk:10.0.403 bash /g7/preparar.sh
docker run --rm --cpus 2 --shm-size=1g --network container:ej-n3-6-pg --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -v <carpeta de trabajo>:/g7 mcr.microsoft.com/playwright:v1.62.1-noble bash /g7/scalar.sh
docker stop ej-n3-6-pg
```

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 a 4 | SDK: compila, siembra `tramos_api` y publica | 0 | 2 de 2 en `ConYSinTokenTests`; la API publicada |
| N1 | `/scalar/v1` en Chromium | 0 | 200; título «Tramos — API»; la página muestra las operaciones `/api/tramos` y `/api/tramos/{id}`, «Selected Auth Type: Bearer», la descripción del esquema («El token de acceso, sin la palabra «Bearer» delante.») y un campo «Bearer Token» |
| N2 | «Test Request» de `GET /api/tramos`, `ruta` = `RN9999`, sin token | 0 | la página manda `GET /api/tramos?ruta=RN9999` con `Authorization: Bearer` (la palabra sola, sin token) y la API responde **401** |
| N3 | El mismo pedido con un token pegado en «Bearer Token» | 0 | la página manda `Authorization: Bearer <el token pegado>` y la API responde **200**, con `RN99990020` y `RN99990030` |

**Lo que sirve a quien escribe.**
- **Lo que quedaba SIN VERIFICAR en la corrida del 2026-12-09** (Scalar en un navegador, el campo del token y el encabezado que manda) **está medido:** el campo aparece, en la página y en su cliente, y Scalar manda `Authorization: Bearer <token>`. Sin token, manda el encabezado con la palabra `Bearer` sola, y la API lo trata como sin credencial: 401.
- **La página no pidió nada a otro sitio** durante el recorrido: todos los pedidos fueron a `http://127.0.0.1:5071`.
- Capturas: `capturas/n3.6-1-scalar.png` (la referencia, con el bloque de autenticación), `n3.6-2-cliente.png` (el cliente abierto en `GET /api/tramos`), `n3.6-3-sin-token.png` (401) y `n3.6-4-con-token.png` (200, con los dos tramos).
- **No se midió:** el alta (`POST`) desde la página ni un token vencido desde la página; los dos 401 de esos casos están medidos sin navegador (paso 5).

### Salida completa, con el SDK

```text
inicio: 2026-12-10T09:26:05Z

### 1. El SDK y la base
$ dotnet --version
10.0.403
[código de salida: 0]


### 2. Compila
$ dotnet build EJ-N3.6-Contrato-OpenAPI.slnx 2>&1 | tail -3
    0 Error(s)

Time Elapsed 00:01:06.24
[código de salida: 0]


### 3. La base «tramos» con el conjunto de ejemplo: la prueba con base de la consulta la migra y la carga (ConnectionStrings__TramosPruebas apunta a «tramos»; la prueba le suma «_api»: la base queda en «tramos_api»)
$ dotnet test tests/EJ-N3.6.Tramos.WebAPI.Tests/EJ-N3.6.Tramos.WebAPI.Tests.csproj --no-build --filter FullyQualifiedName~ConYSinToken 2>&1 | tail -1
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
[código de salida: 0]


### 4. Se publica la API para la corrida en navegador
$ dotnet publish src/EJ-N3.6.Tramos.WebAPI -o /g7/out/pub/ej-n3.6 2>&1 | tail -1
  EJ-N3.6.Tramos.WebAPI -> /g7/out/pub/ej-n3.6/
[código de salida: 0]

fin: 2026-12-10T09:27:26Z
```

### Salida completa, en un navegador

```text
inicio: 2026-12-10T09:27:46Z
$ /g7/out/pub/dotnet/dotnet --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/g7/out/pub/dotnet/shared/Microsoft.NETCore.App]
$ npm install --no-audit --no-fund playwright-core@1.62.1
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
$ node scalar.mjs
[   0.8 s] Chromium 151.0.7922.34
[   0.8 s] --- 1. /scalar/v1: la página lee el documento y lista las operaciones
[   2.6 s] GET /scalar/v1: 200
[   4.3 s] título: Tramos — API | operaciones en la página: /api/tramos: true, /api/tramos/{id}: true
[   4.3 s] OK    la página se sirve sin token y muestra las operaciones del documento
[   4.3 s] OK    la página muestra el esquema Bearer
[   4.3 s] campos visibles en la referencia: [{"tag":"input","type":"text","placeholder":"Token","aria":"","id":"scalar-refs-0-30"},{"tag":"input","type":"text","placeholder":"Ask AI Agent","aria":"","id":""},{"tag":"input","type":"text","placeholder":"Ask AI Agent","aria":"","id":""},{"tag":"input","type":"checkbox","placeholder":"","aria":"","id":""}]
[   4.3 s] --- 2. La operación GET /api/tramos?ruta= desde el cliente de la página: sin token
[   4.3 s] secciones de operaciones en la página: ["v1/tag/tramos/POST/api/tramos","v1/tag/tramos/POST/api/tramos.body.codigo","v1/tag/tramos/POST/api/tramos.body.progresivaDestinoKm","v1/tag/tramos/POST/api/tramos.body.progresivaOrigenKm","v1/tag/tramos/POST/api/tramos.body.superficie","v1/tag/tramos/POST/api/tramos.responses.201","v1/tag/tramos/POST/api/tramos.responses.400","v1/tag/tramos/POST/api/tramos.responses.401","v1/tag/tramos/POST/api/tramos.responses.422","v1/tag/tramos/GET/api/tramos","v1/tag/tramos/GET/api/tramos.query.ruta","v1/tag/tramos/GET/api/tramos.responses.200","v1/tag/tramos/GET/api/tramos.responses.400","v1/tag/tramos/GET/api/tramos.responses.401","v1/tag/tramos/GET/api/tramos/{id}"]
[   6.3 s] cliente abierto en GET /api/tramos: true | dirección: ?
[   6.3 s] método en la barra del cliente: GET
[   6.3 s] fila «ruta» en los parámetros: 2
[   6.7 s] ruta=RN9999: true
[   6.7 s] campo del token en el cliente: 1 | valor: ""
[   6.8 s] respuesta a GET /api/tramos?ruta=RN9999: 401
[   9.2 s] envío sin token: true
[   9.2 s] pedido mandado por la página: {"metodo":"GET","url":"/api/tramos?ruta=RN9999","authorization":"Bearer"} | respuesta: 401
[   9.2 s] OK    sin token, GET /api/tramos?ruta=RN9999 desde la página: 401
[   9.5 s] --- 3. Con token: se pega en el campo «Bearer Token» del cliente
[  10.9 s] respuesta a GET /api/tramos?ruta=RN9999: 200
[  12.5 s] envío con token: true
[  12.5 s] pedido mandado por la página: {"metodo":"GET","url":"/api/tramos?ruta=RN9999","authorization":"Bearer eyJhbGciOiJI…"} | respuesta: 200
[  12.5 s] OK    con token, la página manda Authorization: Bearer <el token pegado> y la API responde 200
[  12.5 s] códigos de tramo que muestra la respuesta en la página: ["RN99990020","RN99990030"]
[  12.5 s] orígenes externos que pidió la página: []
[  12.7 s] fallas: 0
[código de salida: 0]
fin: 2026-12-10T09:28:00Z
```
