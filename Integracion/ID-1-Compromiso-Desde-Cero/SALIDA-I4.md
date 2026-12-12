# ID-1 · I4, la porción C: los niveles en el servidor y el autor sin suplantación — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina). Las imágenes, sin caché, a las 19:57; el sistema desde cero, de 20:02 a 20:09; compilar y probar sin base, a las 20:10. En un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`), `mcr.microsoft.com/dotnet/aspnet:10.0.14` (`sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c`) y `postgis/postgis:18-3.7` (`sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Las del sistema: `tramos-api:i4` y `tramos-panel:i4` (`ETIQUETA_ID1=i4`), construidas aquí.
- **Código:** la solución de I3 más la porción C, compilada por su ruta y sin copiarla: el ingreso con la cookie, los niveles como políticas y el autor de la sesión de EJ-N3.15 (el último paso de la cadena EJ-N3.9 → EJ-N3.11 → EJ-N3.15), y el panel con sesión de EJ-N4.12. Lo propio de I4: la matriz nivel × operación como convención (`src/ID-1.Tramos.WebAPI/Cuentas/PoliticasDeLaMatriz.cs`), el interceptor del autor extendido al bacheo, las columnas y la migración `TrazabilidadDelBacheo`, la lectura de la trazabilidad (`GET /api/tramos/{id}/trazabilidad` y `GET /api/bacheos/{id}/trazabilidad`), los `Program.cs` y las pruebas de la porción C.
- **La base:** nace con sus cuentas y los dos roles de la trazabilidad (`db/20-cuentas.sh`), el esquema de las cuatro migraciones del caso y el de las cuentas (`db/30-esquema.sh`, con `db/esquema.sql` y `db/cuentas.sql`, generados con `db/generar-esquema.sh`) y el conjunto de datos de ejemplo, cargado como la dueña de las tablas (`db/50-datos.sh`).
- **Las cuentas de prueba** («consulta», nivel 1, y «carga», nivel 2) las crea la API al arrancar con `pruebas/cuentas-de-prueba.yaml`. **Las claves** se generaron al azar para esta corrida, en un archivo fuera del clon, y no aparecen en esta salida: en las órdenes, el archivo se nombra como en `.env.example` (`../../../viales.env`). La API y el panel se publicaron en los puertos 8280 y 8281 (`API_PUERTO`, `PANEL_PUERTO`).
- **Lo único que se sumó a Compose:** un archivo `-f` más, fuera del repositorio, con límites de CPU y memoria y etiquetas del equipo donde corrió, y el nombre del proyecto por variable (`COMPOSE_PROJECT_NAME=guias-id1-4b`).
- **Desde cero:** antes de levantar no había volumen `guias-id1*`; las imágenes se construyeron con `--no-cache`; al terminar, `down -v` borró los contenedores y los dos volúmenes (`datos` y `claves`). Una corrida anterior encontró dos errores de las pruebas (una comprobación de `probar.sh` y la siembra de las pruebas de la API, que no completaba la ruta del tramo); se corrigieron, y ésta es la corrida que siguió, otra vez desde cero.
- **PdC-3** corrió en el mismo sistema; su salida está en `Integracion/Pruebas-De-Concepto/PdC-3-Autor-Sin-Suplantacion/SALIDA.md`.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 1 | `pruebas/compilar.sh`: compilar y las pruebas sin base | 0 advertencias, 0 errores; 186 verdes (Domain 57, Application 31, Infrastructure 18, Panel 69, WebAPI 11) |
| 2 | Las imágenes, `build --no-cache` | `tramos-api:i4` y `tramos-panel:i4` |
| 3 | El sistema desde cero, `up -d --wait` | base, API y panel sanos |
| 4 | `pruebas/probar.sh` | 92 comprobaciones, 92 bien (las de I3, ahora con sesión, más las de la porción C) |
| 5 | `run --rm integracion`, categoría `Base` | 90 verdes, entre ellas la matriz (11 filas × 3 celdas y la baja), el autor en las cuatro escrituras, el ingreso y el primer administrador |
| 6 | `run --rm integracion`, categoría `CuentaDeLaApp` | 8 verdes, con `tramos_app` contra la base del sistema |
| 7 | `down -v` | 0 contenedores y 0 volúmenes `guias-id1` |

**El terminado de I4** (la definición de terminado del Plan, Anexo B: el punto 5, y dos cláusulas del cierre del compromiso):
- **Fecha y autor (punto 5; HC-8).** En el tramo y en el bacheo, el alta y la modificación guardan el nombre de la cuenta de la sesión y la fecha de la base; un autor en el cuerpo no cuenta; la modificación no reescribe el alta (paso 4, sección 10; paso 5, `AutorDelCompromisoTests`; paso 6). La trazabilidad se lee con sesión y no sin ella (401).
- **«Usuario de consulta ve todo y no modifica, ni por panel ni por API» (HC-7).** Por la API, cada celda de la matriz (paso 5, `MatrizDelCompromisoTests`, y paso 4, sección 10): el nivel 1 lee (200) y no escribe (403), y los 403 no dejan filas. Por el panel: sin sesión manda a ingresar; el ingreso del nivel 1 pasa por la API y su cookie vale en los dos; el panel no tiene otra vía a los datos que la API con esa cookie (PdC-2). Lo que no se probó del panel está en §3.
- **«Prueba de que nadie registra desde la app a nombre de otro».** `AutorDelCompromisoTests` (paso 5) y PdC-3, que corre esas mismas pruebas contra una API que toma el autor del cuerpo y las ve fallar.
- **La sesión compartida (U-N6.4 → U-N6.5).** La API y el panel salen de la solución de ID-1 y comparten el anillo de claves en el volumen `claves`: la cookie que emite la API, pedida a través del panel, vale en la API; la API reiniciada acepta la cookie de antes (paso 4, secciones 9 y 10).
- **La suite con la cuenta de la app (U-N5.4, EJ-N5.8).** `tests/ID-1.Tramos.PostGIS.Tests` escribe como `tramos_app` (no superusuario, dentro de `tramos_aplicacion`): la fecha la pone la base, sin autor no se escribe un bacheo (23502), y la cuenta no borra ni apaga el disparador (42501).

## 3. Lo que esta corrida no prueba

- **El panel interactivo con el nivel 1.** El alta y la modificación desde el panel son componentes interactivos (Blazor en el servidor), y esta corrida no maneja un navegador: se probaron con una API falsa (paso 1) y, en el sistema, sólo por HTTP. Que el nivel 1 «recibe la misma negativa en el panel» se apoya en que el panel escribe sólo por la API con la cookie de quien pide (`ReenvioDeLaSesion`), y la API responde 403. SIN VERIFICAR en un navegador. El panel tampoco esconde los botones de alta al nivel 1: las páginas son las de EJ-N4.20.
- **Las filas de zonas y rutas de la matriz:** la API no publica todavía su consulta (HC-1, A CONSTRUIR).
- **La trazabilidad en el panel:** se lee por la API; ninguna página la muestra.
- **Las pruebas con base de Infrastructure de EJ-N4.20** quedan fuera desde I4: escriben sin autor, y la base ya no lo deja. Las escrituras contra la base las cubren los pasos 5 y 6.
- **«Otra computadora»** es de I5, y **la pata de QGIS** de PdC-3 (EJ-N9.4), de I6.
- **La salida de las imágenes** está abreviada: se guardaron las últimas 40 líneas de BuildKit.

## 4. Salida completa

### 1. compilar y correr las pruebas que no piden base ni API · 20:10

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

```text
$ dotnet --version
10.0.403
$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Project(s)
----------
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
src/ID-1.Tramos.Application/ID-1.Tramos.Application.csproj
src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj
src/ID-1.Tramos.Domain/ID-1.Tramos.Domain.csproj
src/ID-1.Tramos.Infrastructure/ID-1.Tramos.Infrastructure.csproj
src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj
src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj
tests/ID-1.Tramos.Application.Tests/ID-1.Tramos.Application.Tests.csproj
tests/ID-1.Tramos.Domain.Tests/ID-1.Tramos.Domain.Tests.csproj
tests/ID-1.Tramos.Infrastructure.Tests/ID-1.Tramos.Infrastructure.Tests.csproj
tests/ID-1.Tramos.Panel.Tests/ID-1.Tramos.Panel.Tests.csproj
tests/ID-1.Tramos.PostGIS.Tests/ID-1.Tramos.PostGIS.Tests.csproj
tests/ID-1.Tramos.WebAPI.Tests/ID-1.Tramos.WebAPI.Tests.csproj
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:30.70
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter "Category!=Base&Category!=Api&Category!=CuentaDeLaApp"
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 180 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    57, Skipped:     0, Total:    57, Duration: 101 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18, Duration: 2 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category!=Base&Category!=Api&Category!=CuentaDeLaApp` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll

Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    69, Skipped:     0, Total:    69, Duration: 5 s - Tramos.Panel.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11, Duration: 1 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter "(FullyQualifiedName~MigracionesDeI4|FullyQualifiedName~AutorDeLaSesion|FullyQualifiedName~SeguroPorDefecto|FullyQualifiedName~DocumentoDeLaSesion)&Category!=Base" --logger "console;verbosity=normal"
  Passed El_modelo_no_tiene_cambios_sin_migracion [1 s]
  Passed El_modelo_tiene_las_cuatro_columnas_de_la_trazabilidad_en_la_sombra(Tramos.Domain.Tramo) [104 ms]
  Passed El_modelo_tiene_las_cuatro_columnas_de_la_trazabilidad_en_la_sombra(Tramos.Domain.Bacheo) [124 ms]
  Passed Las_migraciones_son_Inicial_Bacheos_Trazabilidad_y_TrazabilidadDelBacheo_en_ese_orden [5 ms]
Total tests: 4
 Total time: 3.7821 Seconds
  Passed El_autor_es_el_nombre_de_la_persona_autenticada [70 ms]
  Passed Ni_el_pedido_de_alta_ni_el_Command_tienen_un_campo_de_autor [3 ms]
  Passed Sin_pedido_no_hay_autor [3 ms]
  Passed Un_nombre_sin_autenticacion_no_es_autor [< 1 ms]
  Passed El_documento_declara_el_403_en_las_operaciones_con_politica_de_nivel [705 ms]
  Passed El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso [115 ms]
  Passed Cada_endpoint_publico_lo_es_a_proposito [71 ms]
  Passed La_politica_de_respaldo_pide_usuario_identificado [20 ms]
  Passed Un_endpoint_que_nadie_marco_responde_401_sin_cookie [89 ms]
Total tests: 9
 Total time: 2.3429 Seconds
$ dotnet list src/ID-1.Tramos.Panel reference
Project reference(s)
--------------------
../ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj
/tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
```

### 2. antes, y las imágenes de la API y del panel · 19:57 (últimas 40 líneas)

```text
$ docker volume ls --filter name=guias-id1-
DRIVER    VOLUME NAME
mié 09 dic 2026 19:57:29 -03
$ docker compose -p guias-id1-4b build --no-cache
#20 [panel stage-1 4/4] RUN mkdir /claves && chown 1654 /claves
#20 DONE 2.6s

#21 [api stage-1 4/4] RUN mkdir /claves && chown 1654 /claves
#21 DONE 2.7s

#22 [api] exporting to image
#22 exporting layers
#22 exporting layers 1.6s done
#22 exporting manifest sha256:8a9adb2fea1d0707870d81909841eee4a8f6fd3b4a1055ec8ce94d6c922f98f2 0.0s done
#22 exporting config sha256:a17837c6358b0b934477c8c3cfea177251ba38cdac02f1f3c09f9a4989aff1b8
#22 exporting config sha256:a17837c6358b0b934477c8c3cfea177251ba38cdac02f1f3c09f9a4989aff1b8 0.0s done
#22 exporting attestation manifest sha256:8e063ad10819946e97c7b35caeb77a249194d2c194ba25bf523bcac6fc198e26
#22 exporting attestation manifest sha256:8e063ad10819946e97c7b35caeb77a249194d2c194ba25bf523bcac6fc198e26 0.0s done
#22 exporting manifest list sha256:f1a71cd2de76c527936ec88ea5de32aa6f8bf01c1239b863ee1a6894d4f9ef38 0.0s done
#22 naming to docker.io/library/tramos-api:i4 done
#22 unpacking to docker.io/library/tramos-api:i4
#22 ...

#23 [panel] exporting to image
#23 exporting layers 1.5s done
#23 exporting manifest sha256:101c26be7fd00e03c9edd7e7adba5508b79972602532a99edeee1f4fcf543c34 0.1s done
#23 exporting config sha256:6dd139ad628c8ba4d07cd6ceb689461fecaf85732f1c388eac5f64b3e525dd8f 0.0s done
#23 exporting attestation manifest sha256:205c38a49e81f963456b3507f100ea8d12f5e9c60ef8a040944152f92e8a73bc 0.0s done
#23 exporting manifest list sha256:f35c6c6bb488b9e7cd4c5e21c856a9bfb8b04d496be38a173b55bb6ff6e2a65e 0.0s done
#23 naming to docker.io/library/tramos-panel:i4 done
#23 unpacking to docker.io/library/tramos-panel:i4 0.1s done
#23 DONE 1.9s

#22 [api] exporting to image
#22 unpacking to docker.io/library/tramos-api:i4 0.5s done
#22 DONE 2.3s

#24 [panel] resolving provenance for metadata file
#24 DONE 0.0s

#25 [api] resolving provenance for metadata file
#25 DONE 0.0s
 Image tramos-api:i4 Built 
 Image tramos-panel:i4 Built 
rc build=0
```

### 3. el sistema desde cero y las pruebas del sistema · 20:02

```text
2026-12-09 20:02:58 -0300
$ docker volume ls --filter name=guias-id1-
DRIVER    VOLUME NAME
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
 Volume guias-id1-4b_claves Created 
 Volume guias-id1-4b_datos Created 
 Network guias-id1-4b_default Created 
 Container guias-id1-4b-db-1 Created 
 Container guias-id1-4b-api-1 Created 
 Container guias-id1-4b-panel-1 Created 
 Container guias-id1-4b-db-1 Started 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-api-1 Started 
 Container guias-id1-4b-panel-1 Started 
 Container guias-id1-4b-api-1 Healthy 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-panel-1 Healthy 
rc up=0
$ bash pruebas/probar.sh 8280 8281 ../../../viales.env
$ curl http://127.0.0.1:8280/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 2

=== 0. I4 · el ingreso con las cuentas de prueba (nivel 1, consulta; nivel 2, carga)

$ curl -c /tmp/sesion-carga.txt -X POST http://127.0.0.1:8280/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
HTTP 204
  bien: la cuenta carga ingresa (204) y recibe la cookie de la sesión

$ curl -c /tmp/sesion-consulta.txt -X POST http://127.0.0.1:8280/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
HTTP 204
  bien: la cuenta consulta ingresa (204) y recibe la cookie de la sesión

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
RN9998
RN9999
  bien: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:8280/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-fa4679fb4e1dcccb5d3c9d279f183c01-66146c22d5cd2e2f-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:8280/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-441f3b3fefc55b67e7f71fadeebcd927-179a65d2270640f1-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
2
  bien: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
23

$ curl -i -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 23:03:24 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/tramos/908f26e1-d28a-4f0a-95c2-03ad3c37dfbe


HTTP 201
  bien: el alta de RN99990040 responde 201
  bien: y trae la ubicación del tramo nuevo

$ curl http://127.0.0.1:8280/api/tramos/908f26e1-d28a-4f0a-95c2-03ad3c37dfbe
{"id":"908f26e1-d28a-4f0a-95c2-03ad3c37dfbe","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
HTTP 200
  bien: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-4586203813bb3da93ff2c267d8232cf1-db34f5c313bf85af-00","dato":"codigo"}
HTTP 422
  bien: el mismo código otra vez: 422
  bien: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-6e2c2ca67a44f369589f1ad5e15eeeb8-2158481cba91c124-00","dato":"codigo"}
HTTP 422
  bien: un código fuera de formato: 422
  bien: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-50ebdcd17e69b20113d0e9cae00a835e-fcedcce24ef1aeab-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-f71f6b566cfceaa608c58f8045912308-eda21d073e2f650d-00"}
HTTP 400
  bien: sin superficie: 400

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-c766bbf3dfa0a5cfe33707b7de65194b-54061bf77d50088d-00"}
HTTP 400
  bien: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-77e5bd9bf6e3ceae71cf081245a6314e-a982440fe993ee63-00","dato":"codigo"}
HTTP 422
  bien: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24
  bien: los rechazos no guardaron nada: un tramo más que al principio (23 + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
HTTP 200
  bien: RN99990020: 200
  bien: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:8280/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-51fe718823b8fffb4a7ad798c6e4b72d-4447ee9bf5ee26ae-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:8280/api/tramos?ruta=RN9999
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"908f26e1-d28a-4f0a-95c2-03ad3c37dfbe","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200
  bien: los tramos de RN9999 traen RN99990020
  bien: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}

HTTP 204
  bien: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-ccc69bc64ec39430b9e40788a28cb00a-73c2f92ecda59487-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: un destino menor que el origen: 422

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: y el tramo quedó como estaba

=== 5. HC-5 · el alta de un bacheo sobre un tramo

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
1

$ curl -i -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.75,"areaM2":2.40}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 23:03:25 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/bacheos/5f9b849d-9135-4bab-9286-1698d1c3b5ef


HTTP 201
  bien: el alta de un bacheo en el km 3,75 de RN99990020 responde 201
  bien: y trae la ubicación del bacheo nuevo

$ curl http://127.0.0.1:8280/api/bacheos/5f9b849d-9135-4bab-9286-1698d1c3b5ef
{"id":"5f9b849d-9135-4bab-9286-1698d1c3b5ef","tramo":"RN99990020","progresivaKm":3.750,"areaM2":2.40,"estado":"Detectado"}
HTTP 200
  bien: el bacheo nuevo queda colgado de RN99990020
  bien: y registrado como detectado

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-5ef01be8d3d2214424cf25f9b92b5e54-8a78690350e6768e-00","dato":"progresivaKm"}
HTTP 422
  bien: una progresiva fuera del tramo (km 13): 422
  bien: y dice entre qué progresivas tiene que estar
  bien: y nombra el dato: progresivaKm

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":0}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-456c3046e1fe177c06c19a02ea884906-e96c8074465c9bb2-00","dato":"areaM2"}
HTTP 422
  bien: un área de cero: 422, con el dato areaM2

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":-1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-56de443bc7dfeea50fbe2ec48eddc7a7-5d092760d1e5a4b9-00","dato":"areaM2"}
HTTP 422
  bien: un área negativa: 422

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.234}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El área del bacheo admite hasta dos decimales.","traceId":"00-f2f21b0146cf05870029836ab36bb25f-d1a5f12f093f6583-00","dato":"areaM2"}
HTTP 422
  bien: un área con tres decimales (el diccionario dice 7,2): 422

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990099","progresivaKm":3.25,"areaM2":1.80}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"No existe el tramo RN99990099.","traceId":"00-5caa975274fc03bed6d6f837b7eb2f6f-bfcbaff042a1d556-00","dato":"tramo"}
HTTP 422
  bien: un tramo que no existe: 422
  bien: y dice cuál

$ curl -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":3.25}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"AreaM2":["The AreaM2 field is required."]},"traceId":"00-2dfc231fe73438c8fdc4c4a130e9a765-c23b2359a6ffeff1-00"}
HTTP 400
  bien: sin área: 400, lo rechaza el contrato

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
2
  bien: los rechazos no guardaron nada: un bacheo más que al principio (1 + 1)

=== 6. HC-6 · modificar un bacheo

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":1.80,"estado":"Detectado"}
HTTP 200
  bien: el bacheo del conjunto de ejemplo: 1,80 m², detectado

$ curl -X PUT http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/area -H Content-Type: application/json -d {"areaM2":2.10}

HTTP 204
  bien: corregir su área a 2,10 m²: 204

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":2.10,"estado":"Detectado"}
HTTP 200
  bien: la consulta muestra el área nueva

$ curl -X POST http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/reparacion

HTTP 204
  bien: marcarlo reparado: 204

$ curl http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":2.10,"estado":"Reparado"}
HTTP 200
  bien: su estado pasa a reparado

$ curl -X POST http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/reparacion
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El bacheo ya está reparado.","traceId":"00-02b60d9a4c7abb27cd74ecb246976d35-115e8ceb4ba39d10-00","dato":"estado"}
HTTP 422
  bien: marcarlo reparado otra vez: 422
  bien: y dice que ya está reparado
  bien: y nombra el dato: estado

$ curl -X PUT http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/area -H Content-Type: application/json -d {"areaM2":0}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","traceId":"00-6e90665bb0f6ebe52c965d68ed4ad3cb-9ec3b1a3d23a8a74-00","dato":"areaM2"}
HTTP 422
  bien: corregir el área a cero: 422

$ psql -U tramos_app -d tramos -A -t -c 'select "AreaM2", "Estado" from "Bacheos" where "Id" = '0b1c2d3e-0000-4000-8000-000000000325''
2.10|2
  bien: en la base quedó 2,10 m² y el estado 2 (reparado, catálogo de estado)

$ curl -X POST http://127.0.0.1:8280/api/bacheos/00000000-0000-4000-8000-000000000001/reparacion
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-b3cccf58ac452a1e97357ad0fe710a61-4166824a436f5816-00"}
HTTP 404
  bien: un bacheo que no existe: 404

=== 7. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
t|t|f
  bien: tramos_app da de alta y modifica tramos, y no borra

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Bacheos"', 'INSERT'), has_table_privilege('tramos_app', '"Bacheos"', 'UPDATE'), has_table_privilege('tramos_app', '"Bacheos"', 'DELETE')'
t|t|f
  bien: y también bacheos: alta y modificación, sin borrar

=== 8. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:8281/tramos
HTTP 200
24 tramos · página 1 de 3
  bien: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:8281/tramos?page=3&size=10&orden=codigo'
HTTP 200
24 tramos · página 3 de 3
RN99990020
RN99990030
RN99990040
  bien: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:8281/zonas
HTTP 200
2 zonas · <span class="badge">datos de ejemplo
  bien: las zonas del panel son datos de ejemplo del propio panel, no de la API

$ curl -s http://127.0.0.1:8281/bacheos
HTTP 200
2 bacheos
  bien: la lista del panel trae los dos bacheos, el del caso y el nuevo
  bien: y cada fila lleva al detalle del bacheo

$ curl -s http://127.0.0.1:8281/bacheos/0b1c2d3e-0000-4000-8000-000000000325
HTTP 200
data-area>2,10 m&#xB2;
data-estado>Reparado
  bien: el detalle muestra el área que se corrigió por la API
  bien: y el estado reparado

$ curl -s http://127.0.0.1:8281/bacheos/nuevo
HTTP 200
  bien: el alta del bacheo tiene su formulario: tramo, progresiva y área

=== 9. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id1-4b-api-1 Stopping 
 Container guias-id1-4b-api-1 Stopped 

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
No se pudo leer el tramo: el servidor no respondió.
  bien: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:8281/tramos
HTTP 200
No se pudo leer la lista de tramos: el servidor no respondió. 
  bien: y la lista, tampoco

$ docker compose start api
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-api-1 Starting 
 Container guias-id1-4b-api-1 Started 
la API volvió a contestar al intento 4

$ curl -s http://127.0.0.1:8281/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: con la API de vuelta, el panel lee otra vez

$ curl http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: la API reiniciada acepta la cookie de antes: las claves quedaron en el volumen

=== 10. I4 · la porción C: los niveles en el servidor y el autor de la sesión (HC-7 y HC-8)

$ curl -b <null> http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-4cd23f7a3da93420ea094350eeaeede5-3c2dbc259e6627cc-00"}
HTTP 401
  bien: sin sesión, consultar un tramo pide identificarse (401)

$ curl -b <null> -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-1570ab17a92c3b47c77e968a4844f2e2-a58ab419f5318a4e-00"}
HTTP 401
  bien: sin sesión, dar de alta un tramo pide identificarse (401)

$ curl -b <sesion-consulta.txt> http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
HTTP 200
  bien: el nivel 1 consulta un tramo (200)

$ curl -b <sesion-consulta.txt> http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325
{"id":"0b1c2d3e-0000-4000-8000-000000000325","tramo":"RN99990020","progresivaKm":3.250,"areaM2":2.10,"estado":"Reparado"}
HTTP 200
  bien: y un bacheo (200)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
2

$ curl -b <sesion-consulta.txt> -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40,"autor":"carga"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-57742db61120f5fd67fc177db1a19077-afa9c3dcde500975-00"}
HTTP 403
  bien: el nivel 1 no da de alta un tramo, aunque el cuerpo diga que el autor es otro (403)

$ curl -b <sesion-consulta.txt> -X PUT http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-519175dda252f8938927782c174f1161-8e6f3314111702c7-00"}
HTTP 403
  bien: el nivel 1 no modifica un tramo (403)

$ curl -b <sesion-consulta.txt> -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":5.5,"areaM2":0.75}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-4f3d1ace7f0d991f6202370878a7fc06-67d8c4ab6e15f7ce-00"}
HTTP 403
  bien: el nivel 1 no da de alta un bacheo (403)

$ curl -b <sesion-consulta.txt> -X PUT http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/area -H Content-Type: application/json -d {"areaM2":9}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-f31d8ea8a25ffcb98f20812df09f99d3-0100fe876bc5a2c0-00"}
HTTP 403
  bien: el nivel 1 no modifica un bacheo (403)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24
  bien: los 403 no escribieron tramos

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Bacheos"'
2
  bien: ni bacheos

$ curl -i -X POST http://127.0.0.1:8280/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":40,"autor":"otra.persona","autorDelAlta":"otra.persona"}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 23:03:36 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/tramos/3f2224a2-4ff7-4d39-a6d2-78a92a017bd7


HTTP 201
  bien: el nivel 2 da de alta RN99990050 con un autor falso en el cuerpo (201)

$ curl http://127.0.0.1:8280/api/tramos/3f2224a2-4ff7-4d39-a6d2-78a92a017bd7/trazabilidad
{"fechaDeAlta":"2026-12-09T23:03:36.983437+00:00","autorDelAlta":"carga","fechaDeModificacion":"2026-12-09T23:03:36.983437+00:00","autorDeLaModificacion":"carga"}
HTTP 200
  bien: con sesión, la trazabilidad del tramo dice que lo dio de alta «carga», no «otra.persona»

$ psql -U tramos_app -d tramos -A -t -c 'select "AutorDelAlta" || '|' || "AutorDeLaModificacion" from "Tramos" where "Codigo" = 'RN99990050''
carga|carga
  bien: y en la base, el autor del alta y de la modificación es carga

$ curl -i -X POST http://127.0.0.1:8280/api/bacheos -H Content-Type: application/json -d {"tramo":"RN99990020","progresivaKm":5.5,"areaM2":0.75,"autor":"otra.persona"}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 23:03:36 GMT
Server: Kestrel
Location: http://127.0.0.1:8280/api/bacheos/5667e0d8-a33f-44c4-8888-a35f32f2ceae


HTTP 201
  bien: el nivel 2 da de alta un bacheo con un autor falso en el cuerpo (201)

$ curl http://127.0.0.1:8280/api/bacheos/5667e0d8-a33f-44c4-8888-a35f32f2ceae/trazabilidad
{"fechaDeAlta":"2026-12-09T23:03:37.25743+00:00","autorDelAlta":"carga","fechaDeModificacion":"2026-12-09T23:03:37.25743+00:00","autorDeLaModificacion":"carga"}
HTTP 200
  bien: la trazabilidad del bacheo nuevo dice «carga»

$ psql -U tramos_app -d tramos -A -t -c 'select "AutorDelAlta" || '|' || "AutorDeLaModificacion" from "Bacheos" where "Id" = '0b1c2d3e-0000-4000-8000-000000000325''
tramos_duenio|carga
  bien: el bacheo del km 3,25, sembrado por la dueña y modificado en la sección 6 por carga, guarda los dos

$ curl -b <null> http://127.0.0.1:8280/api/bacheos/0b1c2d3e-0000-4000-8000-000000000325/trazabilidad
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.2","title":"Unauthorized","status":401,"traceId":"00-a41d56951443c6da4e75a7e7aa136e8f-0355415a1f0e72fd-00"}
HTTP 401
  bien: sin sesión, la trazabilidad no se lee (401): el autor es un dato personal

$ psql -U tramos_app -d tramos -A -t -c 'select pg_has_role('tramos_app', 'tramos_aplicacion', 'MEMBER'), (select count(*) from pg_trigger where tgname in ('TR_Tramos_Trazabilidad', 'TR_Bacheos_Trazabilidad'))'
t|2
  bien: tramos_app está en el rol de la aplicación, y el tramo y el bacheo tienen su disparador

--- el panel: el ingreso y la cookie compartida

$ curl -s -o /dev/null -w '%{http_code} %{redirect_url}' http://127.0.0.1:8281/tramos   (sin cookie)
HTTP 302 http://127.0.0.1:8281/ingreso?ReturnUrl=%2Ftramos
  bien: sin sesión, el panel manda a ingresar (302 a /ingreso)

$ curl -c <sesion-panel> http://127.0.0.1:8281/ingreso
HTTP 200
  bien: la página de ingreso es pública (200)

$ curl -b <sesion-panel> -c <sesion-panel> -X POST http://127.0.0.1:8281/cuenta/ingreso -d usuario=consulta -d clave=… -d returnUrl=/tramos
HTTP 302 http://127.0.0.1:8281/tramos
  bien: el panel pasa el ingreso a la API y vuelve a /tramos con la cookie (302)

$ curl -b <sesion-panel.txt> http://127.0.0.1:8281/tramos
<!DOCTYPE html>
<html lang="es"><head><meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <base href="/">
    <script src="js/tema.xqcioy7d4c.js"></script>
    
    <link rel="stylesheet" href="_content/Componentes/componentes.ejz6uf1ce3.css" />
    <link rel="stylesheet" href="css/tokens.clf0n12ese.css" />
    <link rel="stylesheet" href="css/marca.cj2jnv2vzc.css" />
    <link rel="stylesheet" href="css/panel.dqdwe1i1mx.css" />
    <link rel="stylesheet" href="css/bacheo.fyqnglqkog.css" />
    <link rel="stylesheet" href="Tramos.Panel.mh1q1wd383.styles.css" />
    <script type="importmap">{
  "imports": {
    "./Components/Layout/ReconnectModal.razor.js": "./Components/Layout/ReconnectModal.cyz5k529gx.razor.js",
    "./_framework/blazor.server.js": "./_framework/blazor.server.7d17r9czpp.js",
    "./_framework/blazor.web.js": "./_framework/blazor.web.xmryko9e6j.js",
    "./js/tema.js": "./js/tema.xqcioy7d4c.js"
  },
  "integrity": {
    "./Components/Layout/ReconnectModal.cyz5k529gx.razor.js": "sha256-vJJDE6ytYYayLlMxpS/hik4xhqUIIYXkDy6JYgkygU4=",
    "./Components/Layout/ReconnectModal.razor.js": "sha256-vJJDE6ytYYayLlMxpS/hik4xhqUIIYXkDy6JYgkygU4=",
    "./_framework/blazor.server.7d17r9czpp.js": "sha256-Vb4iIk2vqqfrDwg6Hlx9xP81SundHQhc7BOhqiIEWcE=",
    "./_framework/blazor.server.js": "sha256-Vb4iIk2vqqfrDwg6Hlx9xP81SundHQhc7BOhqiIEWcE=",
    "./_framework/blazor.web.js": "sha256-lzvG5lB44syquBYZAhwQpL2QQJFwWCVT94Ir+jZx2P8=",
    "./_framework/blazor.web.xmryko9e6j.js": "sha256-lzvG5lB44syquBYZAhwQpL2QQJFwWCVT94Ir+jZx2P8=",
    "./js/tema.js": "sha256-914beLb3F8aTmz06tTWMTW7ZbczE7WtwGgTgEJSafmk=",
    "./js/tema.xqcioy7d4c.js": "sha256-914beLb3F8aTmz06tTWMTW7ZbczE7WtwGgTgEJSafmk="
  }
}</script>
    <title>Tramos · Panel vial</title></head>

<body><div class="shell"><!--Blazor:{"type":"server","prerenderId":"93f33ad6653a42c188c4183c4f1f1d8d","key":{"locationHash":"8C27A53B500B54A7DB20D5E82C032FAFC0092F10EF2CED792808D5A98271836F:2","formattedComponentKey":""},"sequence":0,"descriptor":"CfDJ8GkjJ9D65VlOrsOUgTFlCOoHmd/E0aIgIaGVF8ZX7LyiXcoNgNGAaXCpC9rK4oFy9cEZZ4CPCY6FKI/KgQeIMGWNozLMV6OQegGwfKZrQ3A/PkBHV05vjXALlhqyvZkTdg1wzNXuKSvpxEF48H4QcU62/0KwkSmlcYIsZwdBDe8azNOQdG5ok26rbdm3Fcn/727V8nZdtEouxxjQc8Ib2TGsxiYBaqObabO/EUQdJBmqBstsje7DdUiLZzN0JkyzTwuMbuOXhNryct5FFrfzwPg8waB5vjCpf4MHjW0PngCZ97Wlk66v\u002BsCzN3sjsdfUlaeSfCIwbTCXHWweak9RNb1Ovl/1RTV8ejoc13sPErjRTG4\u002B8icVaqpzjeVszP51pE6sGortpBNEaQg2\u002Bza7X3\u002ByC5UjE2lawFCisIzS9hheVZzkw0uiDG/5FmstJy2fSIuhacUq1wm9RwPM4d10KNz\u002BoZEctYJsZQUc/61jBJHPdsCe6ruH/WbdUk3OsLD4TKgNy6Ga1TKDiCDbU5PafXt8uKKwTaQFz\u002BZg8mu\u002BL2o5"}--><header class="topbar"><div class="topbar__inner"><button type="button" class="icon-btn topbar__menu" aria-controls="menu-lateral" aria-expanded="false" aria-label="Abrir men&#xFA;"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><line x1="3" y1="6" x2="21" y2="6"></line><line x1="3" y1="12" x2="21" y2="12"></line><line x1="3" y1="18" x2="21" y2="18"></line></svg></button>

        <a class="brand" href><span class="brand__crest" aria-hidden="true">PV</span>
            <span><span class="brand__name">Panel vial</span>
                <span class="brand__sub">Tramos y bacheos</span></span></a>

        <nav class="horizontal-nav" aria-label="Principal"><div class="horizontal-nav__item"><button type="button" class="horizontal-nav__trigger" aria-expanded="false" aria-controls="menu-secciones">
                    Secciones
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="6 9 12 15 18 9"></polyline></svg></button>
                <div class="horizontal-nav__dropdown" id="menu-secciones" hidden><a class="horizontal-nav__link" href="zonas">Zonas</a><a class="horizontal-nav__link" href="rutas">Rutas</a><a class="horizontal-nav__link" href="tramos">Tramos</a><a class="horizontal-nav__link" href="bacheos">Bacheos</a></div></div></nav>

        <div class="topbar__spacer"></div>

        <div class="user-menu"><button type="button" class="user" aria-expanded="false" aria-controls="menu-usuario"><span class="avatar" aria-hidden="true">UE</span>
                <span>Usuario de ejemplo</span></button>
            <div class="user-menu__panel" id="menu-usuario" hidden><div class="user-menu__header"><span class="avatar" aria-hidden="true">UE</span>
                    <div><div class="user-menu__name">Usuario de ejemplo</div>
                        <div class="user-menu__email">usuario@ejemplo.test</div></div></div>
                <div class="user-menu__divider"></div>
                <button type="button" id="tema" class="user-menu__item">Modo oscuro</button>
                <div class="user-menu__divider"></div>
                <button type="button" class="user-menu__item user-menu__item--danger" disabled>Cerrar sesión</button></div></div></div></header>

<aside class="sidebar" id="menu-lateral"><nav class="sidebar__body" aria-label="Secciones"><a href="" class="sidebar__link">Inicio</a><div class="sidebar__group"><button type="button" class="sidebar__toggle" aria-expanded="true" aria-controls="grupo-red-vial"><span>Red vial</span>
                    <svg class="sidebar__caret" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="9 18 15 12 9 6"></polyline></svg></button>
                <div class="sidebar__submenu" id="grupo-red-vial"><a href="zonas" class="sidebar__link">Zonas</a><a href="rutas" class="sidebar__link">Rutas</a><a href="tramos" class="sidebar__link is-active" aria-current="page">Tramos</a></div></div><div class="sidebar__group"><button type="button" class="sidebar__toggle" aria-expanded="false" aria-controls="grupo-activos"><span>Activos</span>
                    <svg class="sidebar__caret" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="9 18 15 12 9 6"></polyline></svg></button>
                <div class="sidebar__submenu" id="grupo-activos" hidden><a href="bacheos" class="sidebar__link">Bacheos</a></div></div></nav></aside><!--Blazor:{"prerenderId":"93f33ad6653a42c188c4183c4f1f1d8d"}-->

    <main class="wrap">

<nav class="crumb" aria-label="Miga de pan"><a href>Inicio</a><span class="crumb__sep" aria-hidden="true">/</span>
    <span class="crumb__here" aria-current="page">Tramos</span></nav>

<!--Blazor:{"type":"server","prerenderId":"74a60e5a784844bfb7bc03f5d947cbbd","key":{"locationHash":"177FD05B371419BB45570E713F81B53FCB7530298DCC5E319FE3A8D8EBC7148B:5","formattedComponentKey":""},"sequence":1,"descriptor":"CfDJ8GkjJ9D65VlOrsOUgTFlCOqKpzDb5hCNgGLW/MSnQgz2\u002B3laGnp\u002Bu2LKYkwGq7feSdsHGHJ2YAHCS7\u002BDx5tsKSWpAlJE7v91tjyOllQjdDUqTcRsE8vSFZ7twtGPCFCsJXdf9Ru55kryjt\u002Bz3M2q5uPMBFwZ4/pJah5j3/aEYgGjMN/TzylpPpIa9sYpDleqa4PooXiv4UrOciBXaOXK7hUhZPeSbYADh3mBgpaWvHgVQi8tnIdtO6hwWwFXqw9hvRfCKtfDdq8owyWcna9r4UQZfodSRWkQ7rbUlKnWHjBgsKAeS/GsbWWqh6kfrwQomlGO7/MzkHJcgoT/MRKge5JCRX97eE4xO1fvi8KkehlFuzkvZfpt9VPzc4RrQOZ0j0rxNOna9dL6iVnv5PMTiOqtyjSyUSb8lKIuvG48aX4xadR3n0U/7W3PRSD6UOxBAIMuYsJbqRpA17R2PmqidX22NxF3F8ytYhYZGsZdyPG07N04sOaHOHT7jGDkXSsQNFQWNbKnJQEsltJF9WoKQ6GlPxXmKrvPSTMG\u002BrSttrqat7FTifehXC0V36Alm0DeQ5aKmHysUo9gqQFIjuxI6/hVb0bCEK/keKstmY3pho1sg7DPQ3wJij626VMgkqwSKHlyXBBfPHx58YaukmF6m6I="}--><div class="head"><div><h1>Tramos <em>de la red</em></h1>
        <p>Cada tramo es una parte de una ruta, entre dos progresivas.</p></div>
    <div class="head__actions"><button type="button" class="btn btn--primario" data-accion="nuevo">Nuevo tramo</button></div></div>

<div class="section-label"><h2>Todos los tramos</h2>
    <span class="section-label__rule" aria-hidden="true"></span><span class="section-label__count">25 tramos · página 1 de 3</span></div>

<div class="contenido"><div role="status"></div><div class="toolbar"><form class="toolbar__buscar" method="get" action="tramos" role="search"><label class="sr-only" for="buscar">Buscar en el código</label>
            <input class="form__input" id="buscar" name="q" placeholder="Buscar en el c&#xF3;digo (RN9998, 0050&#x2026;)" />
            <input type="hidden" name="size" value="10" />
            <input type="hidden" name="orden" value="codigo" />
            <button type="submit" class="btn btn--secundario">Buscar</button></form>
        <nav class="toolbar__tamanos" aria-label="Tramos por p&#xE1;gina"><span>Por página:</span><a class="pager__link is-active" href="tramos?page=1&amp;size=10&amp;orden=codigo" aria-current="true">10</a><a class="pager__link " href="tramos?page=1&amp;size=25&amp;orden=codigo">25</a><a class="pager__link " href="tramos?page=1&amp;size=50&amp;orden=codigo">50</a></nav></div><div class="table-wrap"><table class="dtable"><thead><tr><th scope="col" aria-sort="ascending"><a href="tramos?page=1&amp;size=10&amp;orden=-codigo">Código</a></th>
                        <th scope="col">Superficie</th>
                        <th scope="col"><a href="tramos?page=1&amp;size=10&amp;orden=origen">Desde</a></th>
                        <th scope="col">Hasta</th>
                        <th scope="col"><span class="sr-only">Acciones</span></th></tr></thead>
                <tbody><tr><td>RN99980010</td>
                            <td>No pavimentada</td>
                            <td>0 km</td>
                            <td>5 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000010" aria-label="Ver el tramo RN99980010" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980010" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980010" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980020</td>
                            <td>Pavimentada</td>
                            <td>5 km</td>
                            <td>10 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000020" aria-label="Ver el tramo RN99980020" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980020" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980020" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980030</td>
                            <td>No pavimentada</td>
                            <td>10 km</td>
                            <td>15 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000030" aria-label="Ver el tramo RN99980030" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980030" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980030" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980040</td>
                            <td>Pavimentada</td>
                            <td>15 km</td>
                            <td>20 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000040" aria-label="Ver el tramo RN99980040" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980040" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980040" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980050</td>
                            <td>No pavimentada</td>
                            <td>20 km</td>
                            <td>25 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000050" aria-label="Ver el tramo RN99980050" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980050" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980050" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980060</td>
                            <td>Pavimentada</td>
                            <td>25 km</td>
                            <td>30 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000060" aria-label="Ver el tramo RN99980060" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980060" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980060" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980070</td>
                            <td>No pavimentada</td>
                            <td>30 km</td>
                            <td>35 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000070" aria-label="Ver el tramo RN99980070" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980070" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980070" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980080</td>
                            <td>Pavimentada</td>
                            <td>35 km</td>
                            <td>40 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000080" aria-label="Ver el tramo RN99980080" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980080" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980080" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980090</td>
                            <td>No pavimentada</td>
                            <td>40 km</td>
                            <td>45 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000090" aria-label="Ver el tramo RN99980090" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980090" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980090" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr><tr><td>RN99980100</td>
                            <td>Pavimentada</td>
                            <td>45 km</td>
                            <td>50 km</td>
                            <td class="dtable__acciones"><a class="icon-btn" href="tramos/8f1c2a3e-0000-4000-8000-999800000100" aria-label="Ver el tramo RN99980100" data-accion="ver"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a>
                                <button type="button" class="icon-btn" aria-label="Editar el tramo RN99980100" data-accion="editar"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4z"></path></svg></button>
                                <div class="row-menu "><button type="button" class="icon-btn" aria-haspopup="menu" aria-expanded="false" aria-label="M&#xE1;s acciones del tramo RN99980100" data-accion="mas"><svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><circle cx="12" cy="5" r="2"></circle><circle cx="12" cy="12" r="2"></circle><circle cx="12" cy="19" r="2"></circle></svg></button>
                                    <div class="row-menu__panel" role="menu" hidden><button type="button" role="menuitem" class="row-menu__item row-menu__item--danger" data-accion="baja">Dar de baja</button></div></div></td></tr></tbody></table></div><nav class="pager" aria-label="P&#xE1;ginas"><span class="pager__link is-disabled" aria-disabled="true">Anterior</span><span class="pager__link is-active" aria-current="page">1</span><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=codigo">2</a><a class="pager__link" href="tramos?page=3&amp;size=10&amp;orden=codigo">3</a><a class="pager__link" href="tramos?page=2&amp;size=10&amp;orden=codigo" rel="next">Siguiente</a></nav></div><!--Blazor:{"prerenderId":"74a60e5a784844bfb7bc03f5d947cbbd"}--></main></div>

<div id="blazor-error-ui" data-nosnippet>
    Ocurrió un error que la aplicación no manejó.
    <a href="." class="reload">Recargar</a>
    <span class="dismiss">🗙</span></div>
        <blazor-focus-on-navigate selector="h1"></blazor-focus-on-navigate>
    <script type="module" src="Components/Layout/ReconnectModal.cyz5k529gx.razor.js" b-vz1o5mme2p></script>

<dialog id="components-reconnect-modal" data-nosnippet b-vz1o5mme2p><div class="components-reconnect-container" b-vz1o5mme2p><div class="components-rejoining-animation" aria-hidden="true" b-vz1o5mme2p><div b-vz1o5mme2p></div>
            <div b-vz1o5mme2p></div></div>
        <p class="components-reconnect-first-attempt-visible" b-vz1o5mme2p>
            Rejoining the server...
        </p>
        <p class="components-reconnect-repeated-attempt-visible" b-vz1o5mme2p>
            Rejoin failed... trying again in <span id="components-seconds-to-next-attempt" b-vz1o5mme2p></span> seconds.
        </p>
        <p class="components-reconnect-failed-visible" b-vz1o5mme2p>
            Failed to rejoin.<br b-vz1o5mme2p>Please retry or reload the page.
        </p>
        <button id="components-reconnect-button" class="components-reconnect-failed-visible" b-vz1o5mme2p>
            Retry
        </button>
        <p class="components-pause-visible" b-vz1o5mme2p>
            The session has been paused by the server.
        </p>
        <p class="components-resume-failed-visible" b-vz1o5mme2p>
            Failed to resume the session.<br b-vz1o5mme2p>Please retry or reload the page.
        </p>
        <button id="components-resume-button" class="components-pause-visible components-resume-failed-visible" b-vz1o5mme2p>
            Resume
        </button></div></dialog>
    <script src="_framework/blazor.web.xmryko9e6j.js"></script></body></html><!--Blazor-Server-Component-State:CfDJ8GkjJ9D65VlOrsOUgTFlCOrCIvNBYjvx7ak+sQCzm2Y248CPHO+OTX2gJLk3UoZBmOb/IQBPPNwGAEuVslBsK7lLkPi7VkiZORkLXacocm/QEV+b5JgnpTficpUaTyGWPCQgkpkAxr5hM0SdgQLSySa9FgLp0rH0f6uYmv3Z16Gw/IQBgEUq4/Qd3xUAWMQcFfQuJw8H9KimqMiay/gUvJ9gWtbCcDjQn8G/4Bz2t6jXmHaFpxMTfEGFrixYDJGF6xhtrB1Jxj4qpxnTzXFO0GHVL1t89NfR1m4raFdtj2RDv9UwAcLjm+w5P/g/EFE84oUrJPq/cStXIk4l0j1Vi65tFwSQFc/RECCOnKMSTnZ/yUdxI+mYt35YyxOBNldGbZ6uJoS5NHm1TouwGQgdIhQczDZDM47XHHx8s+zzMakdUsft5Y/YGhMzmkaD3WQ7nAxjNXtHTmYhY7+32htAjx8z3VMEKZLqe0PPlVBkxkfHnNtFT6Fz1xNKrIHyNHk9LasAXlTRtTgMRbBR0FexxtMsKpuE6555zBzOaeKz7uOi+xB36E5QMvJ/y6R8kDExFE0KjzHiLOmYc1XcW8kjSS4Vm7IHEEyNV0xcWNVFiH++8zi9eGPZx3xbfrCSzdxsF9pL1bj9luq7VN5lqg8d/njtcI1+OnBsL88crt0ug1a2a14uHyt7kbqfAercCv3bNkeZImWEBVpuUbipvOpOiZ4GpXp7BWSsQUFngcLp6YzFuEygjoJgqUjnqaC4nlqWUmYUPvyMogTbnaeTScYWrmC2vjkZ/k53ctvM5/y9cERG0Y0RDt6yRBuqPa+RDmi6QOgIHu/XBCrfyNLZgV6HfEEROoyr+6RAmbLDNQlH4iIhr9AAdMr3hBGZVYkGZiVb6iG5P1yykcu5A/x/WlIeLDALhnOgPimFsD6hNR0zy4v578mYcp2OePlkmyHxM4Z/xsN8DKP1NcXmpCABxBNlf5B9iPz43vDEckvIN+PBs0CxyI3aska6ZuafllcVaLVHfUZtEl3L8XiU1CUVr/nyQtGqygaT83yJuOz9PrML7nVa59H2dhbeuvk8tHiV/plEFsW+Fs9FdZZJwQ/ILwnYgr+esNu7s2npRsN7A0Rm+xVtXtWvDx5ZnNJWszSN1uXGf8/iUt7QNkPGu+ax8ZcJYJbOIRV91qT5IDTys95aoDOG3g+yE/BiU3nhr07a5yEoQA==-->
HTTP 200
  bien: con esa cookie, el panel abre la lista de tramos, que leyó de la API

$ curl -b <sesion-panel.txt> http://127.0.0.1:8280/api/tramos/8f1c2a3e-0000-4000-8000-000000000020/trazabilidad
{"fechaDeAlta":"2026-12-09T23:03:16.024114+00:00","autorDelAlta":"tramos_duenio","fechaDeModificacion":"2026-12-09T23:03:16.024114+00:00","autorDeLaModificacion":"tramos_duenio"}
HTTP 200
  bien: la misma cookie, emitida a través del panel, vale en la API (un solo anillo de claves)

$ docker compose exec api ls /claves; docker compose exec panel ls /claves
key-d0272369-e5fa-4e59-aec3-9481316508ea.xml
key-d0272369-e5fa-4e59-aec3-9481316508ea.xml
  bien: la API y el panel ven el mismo anillo de claves, en el volumen compartido

comprobaciones: 92 bien, 0 mal
rc probar=0
20:03:38
```

### 4. las pruebas de integración: la API con base y la cuenta de la aplicación · 20:03

```text
20:03:42
$ docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
 Container guias-id1-4b-db-1 Running 
 Container guias-id1-4b-db-1 Waiting 
 Container guias-id1-4b-db-1 Healthy 
 Container guias-id1-4b-integracion-run-a31eaea78048 Creating 
 Container guias-id1-4b-integracion-run-a31eaea78048 Created 
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --filter Category=Base
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/ID-1.Tramos.WebAPI.csproj (in 11.8 sec).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/ID-1.Tramos.PostGIS.Tests.csproj (in 34 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/ID-1.Tramos.WebAPI.Tests.csproj (in 12.16 sec).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/ID-1.Tramos.Infrastructure.Tests.csproj (in 5 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/ID-1.Tramos.Domain.Tests.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/ID-1.Tramos.Application.Tests.csproj (in 3 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/ID-1.Tramos.Panel.csproj (in 314 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/ID-1.Tramos.Infrastructure.csproj (in 6 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/ID-1.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/ID-1.Tramos.Contracts.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/ID-1.Tramos.Application.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 2 ms).
  Restored /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/ID-1.Tramos.Panel.Tests.csproj (in 5.04 sec).
  ID-1.Tramos.Domain -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  ID-1.Tramos.Contracts -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  ID-1.Tramos.Application -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.20.Componentes -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  ID-1.Tramos.Domain.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll

  ID-1.Tramos.Application.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll

  ID-1.Tramos.Infrastructure -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  ID-1.Tramos.WebAPI -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  ID-1.Tramos.Panel -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/src/ID-1.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  ID-1.Tramos.Panel.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

  ID-1.Tramos.PostGIS.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll

  ID-1.Tramos.Infrastructure.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll

  ID-1.Tramos.WebAPI.Tests -> /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    90, Skipped:     0, Total:    90, Duration: 1 m 28 s - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~AltaDeBacheo|FullyQualifiedName~ModificacionDelBacheo)" --logger "console;verbosity=normal"
  Passed Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo [3 s]
  Passed Sin_area_400_lo_rechaza_el_contrato_antes_del_caso_de_uso [540 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [446 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","0","areaM2","El área del bacheo tiene que ser mayor que cero.") [410 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","1.234","areaM2","El área del bacheo admite hasta dos decimales.") [410 ms]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","3.25","100000","areaM2","El área del bacheo no puede pasar de 99999.99 m².") [1 s]
  Passed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990099","3.25","1.80","tramo","No existe el tramo RN99990099.") [517 ms]
  Passed Corregir_el_area_a_2_10_204_y_la_consulta_muestra_el_area_nueva [1 s]
  Passed Marcar_reparado_204_y_otra_vez_422_con_el_dato_estado [811 ms]
  Passed Sin_area_400_lo_rechaza_el_contrato [459 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("0","El área del bacheo tiene que ser mayor que cero.") [525 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("1.234","El área del bacheo admite hasta dos decimales.") [395 ms]
  Passed Un_area_que_rompe_el_diccionario_422_con_el_dato_y_sin_guardar("100000","El área del bacheo no puede pasar de 99999.99 m².") [1 s]
  Passed Un_bacheo_que_no_existe_404_en_las_dos_operaciones [361 ms]
$ dotnet test tests/ID-1.Tramos.WebAPI.Tests --no-build --filter "Category=Base&(FullyQualifiedName~Ingreso|FullyQualifiedName~Matriz|FullyQualifiedName~Autor|FullyQualifiedName~PrimerAdministrador)" --logger "console;verbosity=normal"
  Passed El_alta_del_bacheo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [2 s]
  Passed El_alta_del_tramo_queda_a_nombre_de_la_sesion_y_no_del_cuerpo [933 ms]
  Passed La_modificacion_del_bacheo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [724 ms]
  Passed La_modificacion_del_tramo_queda_a_nombre_de_la_sesion_y_no_reescribe_el_alta [846 ms]
  Passed Cada_cuenta_de_carga_firma_con_su_nombre [673 ms]
  Passed El_alta_guarda_el_autor_de_la_sesion_y_no_el_del_cuerpo [488 ms]
  Passed Con_la_cookie_del_ingreso_la_misma_consulta_responde_200 [513 ms]
  Passed La_salida_le_pide_al_navegador_que_borre_la_cookie [1 s]
  Passed La_sesion_dice_a_quien_reconoce_la_API [508 ms]
  Passed Sin_cookie_la_consulta_responde_401_y_no_redirige [1 s]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("operador","Clave-equivocada-1") [638 ms]
  Passed Un_ingreso_rechazado_da_401_sin_cookie_y_sin_decir_que_fallo("nadie","Clave-equivocada-1") [484 ms]
  Passed Una_cookie_alterada_da_401 [569 ms]
  Passed Consultar un tramo [705 ms]
  Passed Consultar los tramos de una ruta [5 s]
  Passed Dar de alta un tramo [3 s]
  Passed Modificar un tramo [531 ms]
  Passed Consultar un bacheo [440 ms]
  Passed Consultar los bacheos [767 ms]
  Passed Dar de alta un bacheo [417 ms]
  Passed Modificar un bacheo: el área [662 ms]
  Passed Modificar un bacheo: reparado [654 ms]
  Passed Consultar la trazabilidad de un tramo [1 s]
  Passed Consultar la trazabilidad de un bacheo [598 ms]
  Passed La_baja_del_tramo_no_la_fija_la_matriz_y_va_con_la_carga [505 ms]
  Passed Consultar_los_tramos_de_una_ruta(Nivel1,200) [1 s]
  Passed Consultar_los_tramos_de_una_ruta(Nivel2,200) [472 ms]
  Passed Consultar_los_tramos_de_una_ruta(SinIdentificar,401) [573 ms]
  Passed Consultar_un_tramo(Nivel1,200) [478 ms]
  Passed Consultar_un_tramo(Nivel2,200) [1 s]
  Passed Consultar_un_tramo(SinIdentificar,401) [355 ms]
  Passed Dar_de_alta_un_tramo(Nivel1,403) [447 ms]
  Passed Dar_de_alta_un_tramo(Nivel2,201) [416 ms]
  Passed Dar_de_alta_un_tramo(SinIdentificar,401) [881 ms]
  Passed El_403_es_un_ProblemDetails_sin_redireccion [400 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(ruta que no existe) [464 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(código fuera del diccionario) [849 ms]
  Passed La_autorizacion_va_antes_que_la_validacion(falta un dato) [1 s]
  Passed La_sesion_no_pide_nivel_la_cubre_la_politica_de_respaldo [562 ms]
  Passed Con_cuentas_no_crea_otra [430 ms]
  Passed La_primera_cuenta_tiene_el_nivel_4_y_como_es_acumulativo_da_de_alta [1 s]
  Passed Las_cuentas_de_ejemplo_se_crean_con_su_nivel_y_una_sola_vez [479 ms]
  Passed Sin_configuracion_no_hace_nada [509 ms]
  Passed Sin_cuentas_crea_la_primera_y_despues_ya_no [689 ms]
  Passed Una_clave_que_no_cumple_la_politica_no_crea_la_cuenta [512 ms]
$ dotnet test tests/ID-1.Tramos.PostGIS.Tests --no-build --filter Category=CuentaDeLaApp --logger "console;verbosity=normal"
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/repo/Integracion/ID-1-Compromiso-Desde-Cero/tests/ID-1.Tramos.PostGIS.Tests/bin/Debug/net10.0/Tramos.PostGIS.Tests.dll
   NUnit3TestExecutor discovered 8 of 8 NUnit test cases using Current Discovery mode, Non-Explicit run
Bacheos 5170a459-2a3b-41e3-8a30-44cbde386b4d: alta ana.carga 2026-12-09T23:07:20.2791870+00:00; modificación ana.carga 2026-12-09T23:07:20.2791870+00:00
Bacheos 5170a459-2a3b-41e3-8a30-44cbde386b4d: alta ana.carga 2026-12-09T23:07:20.2791870+00:00; modificación beto.carga 2026-12-09T23:07:20.3035580+00:00
Tramos 88936d5c-9d85-46d2-831d-b96e6959c1a9: alta ana.carga 2026-12-09T23:07:20.3160280+00:00; modificación ana.carga 2026-12-09T23:07:20.3160280+00:00
Tramos 88936d5c-9d85-46d2-831d-b96e6959c1a9: alta ana.carga 2026-12-09T23:07:20.3160280+00:00; modificación beto.carga 2026-12-09T23:07:20.3259260+00:00
DELETE FROM "Bacheos" → 42501 permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RH00010010' → 42501 permission denied for table Tramos
ALTER TABLE "Bacheos" DISABLE TRIGGER "TR_Bacheos_Trazabilidad" → 42501 must be owner of table Bacheos
Bacheos 3172f0ad-6fd6-4647-b6fd-6a7432f2f045: alta ana.carga 2026-12-09T23:07:20.3864280+00:00; modificación ana.carga 2026-12-09T23:07:20.3864280+00:00
cuenta tramos_app; superusuario False; en tramos_aplicacion True
23502: null value in column "AutorDeLaModificacion" of relation "Bacheos" violates not-null constraint
DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
NUnit Adapter 5.0.0.0: Test execution complete
  Passed El_alta_y_la_modificacion_del_bacheo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [1 s]
  Passed El_alta_y_la_modificacion_del_tramo_guardan_el_autor_de_cada_una_y_la_fecha_de_la_base [15 ms]
  Passed No_borra_bacheos [23 ms]
  Passed No_borra_tramos [1 ms]
  Passed No_apaga_el_disparador_del_bacheo [27 ms]
  Passed La_fecha_que_manda_quien_escribe_no_cuenta_en_el_bacheo_la_pone_la_base [5 ms]
  Passed La_prueba_escribe_con_la_cuenta_de_la_aplicacion_no_con_la_de_administracion [67 ms]
  Passed Sin_autor_no_se_escribe_un_bacheo [13 ms]
Test Run Successful.
Total tests: 8
     Passed: 8
 Total time: 2.1716 Seconds
rc integracion=0
20:07:23
```

### 5. las imágenes usadas y al terminar · 20:08

```text
$ docker image inspect (digests)
mcr.microsoft.com/dotnet/sdk:10.0.403 sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
mcr.microsoft.com/dotnet/aspnet:10.0.14 sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
postgis/postgis:18-3.7 sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269 postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
tramos-api:i4 sha256:f1a71cd2de76c527936ec88ea5de32aa6f8bf01c1239b863ee1a6894d4f9ef38 tramos-api@sha256:f1a71cd2de76c527936ec88ea5de32aa6f8bf01c1239b863ee1a6894d4f9ef38
tramos-panel:i4 sha256:f35c6c6bb488b9e7cd4c5e21c856a9bfb8b04d496be38a173b55bb6ff6e2a65e tramos-panel@sha256:f35c6c6bb488b9e7cd4c5e21c856a9bfb8b04d496be38a173b55bb6ff6e2a65e
Docker Engine 29.10.1
Docker Compose version v5.8.1
$ docker compose down -v
 Container guias-id1-4b-panel-1 Removed 
 Container guias-id1-4b-api-1 Removed 
 Container guias-id1-4b-db-1 Removed 
 Volume guias-id1-4b_claves Removing 
 Volume guias-id1-4b_datos Removing 
 Volume guias-id1-4b_claves Removed 
 Volume guias-id1-4b_datos Removed 
 Network guias-id1-4b_default Removed 
$ docker ps -a --filter name=guias-
$ docker volume ls --filter name=guias-id1-
20:08:57
```

## 5. Cómo se reproduce

Desde esta carpeta, con una copia de `.env.example` fuera del clon (`../../../viales.env`) con las claves completas, `CUENTAS_DE_PRUEBA_CLAVE` incluida:

```bash
docker volume ls --filter name=guias-id1-                                  # antes: nada
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env                         # o los puertos de API_PUERTO y PANEL_PUERTO
UID_GID=$(id -u):$(id -g) docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down -v
```

`probar.sh` y la suite con la cuenta de la aplicación escriben en la base y no se pueden repetir sobre ella: para correrlos otra vez, `down -v` y `up` de nuevo. Para compilar sin base, la orden del paso 1, desde la raíz del clon. Para volver a generar el esquema, `db/generar-esquema.sh` (la orden está en su cabecera).
