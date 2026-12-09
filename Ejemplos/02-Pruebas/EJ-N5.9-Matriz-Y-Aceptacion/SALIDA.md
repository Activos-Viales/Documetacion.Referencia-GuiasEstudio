# EJ-N5.9 · Salida

La matriz criterio → caso de HC-2 y HC-5, la corrida de aceptación con su informe, y tres fallas provocadas. Sobre EJ-N4.11 (`../../01-Clean/EJ-N4.11-Alta-Bacheo/`, sin cambios) y lo que suma este ejemplo (ver `README.md`).

## Qué se corrió

- **Fecha:** 2026-12-09, de 11:27:12 a 11:29:18 (hora de Argentina; 14:27:12 a 14:29:18 UTC, como la muestra el contenedor).
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403; `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `postgis/postgis:18-3.7` (`postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Docker 29.10.1, Docker Compose 5.8.1.
- **Cómo se abren los contenedores:** con `compose.yaml` de esta carpeta, desde ella, y un `.env` con la clave de la base:

```bash
docker compose up -d db
docker compose run --rm pruebas
docker compose down -v
```

- **Dónde:** sobre una copia, como en EJ-N4.11. Para esta corrida, el contenedor `pruebas` montó el repo en sólo lectura en `/src` y copió a `/tmp/w` lo que usa (`global.json`, `Directory.Packages.props`, EJ-N4.11 y esta carpeta, sin `bin/` ni `obj/`). Los resultados quedaron en `/trabajo/out/`, fuera del repo. Las órdenes de cada paso son las que se escriben desde la carpeta del ejemplo. `Matriz-Criterio-Caso.md` e `Informe-De-Aceptacion.md` de esta carpeta son los del paso 2.
- **La base:** cada prueba con base parte de `tramos_pruebas_api`, que `ApiConBase` de EJ-N4.11 borra, migra y siembra con el conjunto de ejemplo antes de cada prueba.

## Resultado, paso por paso

| Paso | Qué | rc | Resultado |
| --- | --- | --- | --- |
| 1 | `dotnet build EJ-N5.9-Matriz-Y-Aceptacion.slnx` | 0 | la herramienta del informe, el proyecto de aceptación y las capas de EJ-N4.11 que referencia; 0 avisos, 0 errores |
| 2 | `bash correr-aceptacion.sh` | 0 | N4.11-Domain 52 en verde, N4.11-Application 17, N4.11-WebAPI (`Category=Base`) 28, N5.9-Aceptacion 4; el informe lee 101 resultados: **HC-2 aceptada (6 de 6), HC-5 aceptada (4 de 4)** |
| 3 | **Falla provocada A:** el informe con la matriz sin las filas de N5.9-Aceptacion (27 filas → 23), sobre los mismos `.trx` | **1** | todo lo que corrió pasó, y **ninguna historia queda aceptada**: HC-2.3, HC-2.5 y HC-5.2, «parcial» |
| 4 | **Falla provocada B:** el informe con la matriz sin las filas de HC-5.4 | **1** | HC-2 aceptada; **HC-5 no aceptada: HC-5.4 sin caso**; en la matriz, «sin cobertura» |
| 5 | **Falla provocada C:** `Bacheo.Crear` sin la regla del rango (`if (false)`), y `bash correr-aceptacion.sh` | **1** | fallan 3 de Domain, 1 de Application, 1 de WebAPI y TC-502: con el km 13 la API responde **201**; **HC-5 no aceptada: HC-5.2 falla**; HC-2 sigue aceptada |
| 6 | Estado final | 0 | la copia de EJ-N4.11, igual al original (`diff -rq`, sin `bin/` ni `obj/`); en esta carpeta, sólo `Definicion-De-Terminado.md` de más en el original, escrito durante la corrida |

Las órdenes de las fallas, desde esta carpeta y con los `.trx` del paso 2 en `resultados/`:

```bash
# A
grep -v '| N5.9-Aceptacion |' matriz.psv > /tmp/matriz-cadena.psv
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
# B
grep -v '^HC-5.4 ' matriz.psv > /tmp/matriz-sin-hc54.psv
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-sin-hc54.psv --resultados resultados --salida /tmp/B
# C, en una copia de EJ-N4.11 (no en el repo)
sed -i 's/if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)/if (false)/' \
  ../../01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs
bash correr-aceptacion.sh
```

El resultado por historia de cada informe (la sección 2):

| Informe | HC-2 | HC-5 |
| --- | --- | --- |
| Paso 2 | aceptada, 6 de 6 | aceptada, 4 de 4 |
| A, sin los casos nuevos | **no aceptada**, 4 de 6: HC-2.3 parcial; HC-2.5 parcial | **no aceptada**, 3 de 4: HC-5.2 parcial |
| B, sin los casos de HC-5.4 | aceptada, 6 de 6 | **no aceptada**, 3 de 4: HC-5.4 sin caso |
| C, sin la regla del rango | aceptada, 6 de 6 | **no aceptada**, 3 de 4: HC-5.2 falla |

En C, el detalle de HC-5.2 en el informe:

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-502 | integración: API y PostGIS | parte: no mira entre qué progresivas | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("13") | 1 falló |
| TC-502 | unitaria: Domain | parte: no mira el mensaje | `N4.11-Domain` · `Un_bacheo_fuera_del_tramo_se_rechaza` (13) | 1 falló |
| TC-502 | unitaria: Application | parte: no mira el mensaje | `N4.11-Application` · `Una_regla_del_bacheo_rota_no_guarda_ni_confirma` ("ProgresivaKm") | 1 falló |
| TC-502 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas` | 1 falló |

## Lo que sirve a quien escribe

- **Verde no es aceptado** (A): con sólo las pruebas de la cadena en la matriz, sus 97 resultados están en verde y ninguna historia queda aceptada. Tres criterios tenían pruebas que miraban el código de respuesta y no el resto del «entonces»: que el rechazo diga el formato esperado (HC-2.3), que no se guarde nada (HC-2.5) y que diga entre qué progresivas (HC-5.2).
- **El caso que faltaba es corto** (paso 2): TC-203 mira el `detail` del 422, «El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).»; TC-502, «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.» (los tres decimales salen de la base); TC-206 y TC-207 cuentan los tramos `RN99990040` después del 400: cero.
- **Un criterio sin caso no falla, falta** (B): el informe lo dice «sin caso», y la matriz, «sin cobertura». Sin la lista de criterios aparte (`criterios.psv`), la fila borrada no se notaría.
- **¿Qué caso falla si el criterio no se cumple?** (C): sin la regla, la API acepta el bacheo en el km 13 (201) y fallan los cuatro casos de TC-502, en tres niveles. Además fallan dos pruebas de Domain que la matriz no nombra (`Un_bacheo_fuera_del_tramo_se_rechaza(-0.001d)` y `Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(13.0d, …)`): la matriz va del criterio al caso, no cubre todas las pruebas.
- **El enlace en el código:** las pruebas nuevas llevan `[Property("Historia", …)]`, `[Property("Criterio", …)]` y `[Property("Caso", …)]`. En esta corrida el informe las encontró por la matriz, no por las propiedades; el filtro `--filter "Historia=HC-2"` no se corrió (SIN VERIFICAR).
- **El nombre de un `TestCase` en el `.trx`** lleva sus argumentos: `Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d)`; las cadenas van entre comillas. La columna «argumento» de la matriz elige uno con un trozo de ese texto.

## Salida completa

Las líneas del paso 1 son las 8 últimas de su salida (`| tail -n 8`); lo demás, completo. El guion de la corrida imprime un rótulo con la hora UTC antes de cada paso. La suite N5.9-Aceptacion corre con `--logger "console;verbosity=detailed"`, que imprime la salida de cada prueba dos veces: mientras corre y bajo su resultado.

```text
 Container guias-g2a-n59-db-1 Running 
 Container guias-g2a-n59-db-1 Waiting 
 Container guias-g2a-n59-db-1 Healthy 
 Container guias-g2a-n59-pruebas-run-417c3aaf9862 Creating 
 Container guias-g2a-n59-pruebas-run-417c3aaf9862 Created 

################ 0. Entorno  [2026-12-09T14:27:12Z]
dotnet --version: 10.0.403
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)

################ 1. dotnet build EJ-N5.9-Matriz-Y-Aceptacion.slnx  [2026-12-09T14:27:12Z]
  EJ-N4.11.Tramos.WebAPI -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N5.9.Aceptacion.Tests -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:24.44
rc=0

################ 2. bash correr-aceptacion.sh (la corrida de aceptación)  [2026-12-09T14:27:37Z]
== N4.11-Domain
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/EJ-N4.11.Tramos.Domain.Tests.csproj (in 346 ms).
  1 of 2 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Domain.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /trabajo/out/1/resultados/N4.11-Domain.trx

Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 110 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Domain: rc=0
== N4.11-Application
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/EJ-N4.11.Tramos.Application.Tests.csproj (in 324 ms).
  2 of 3 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /trabajo/out/1/resultados/N4.11-Application.trx

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 110 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-Application: rc=0
== N4.11-WebAPI
  Determining projects to restore...
  Restored /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj (in 538 ms).
  5 of 6 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Contracts -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.WebAPI -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /trabajo/out/1/resultados/N4.11-WebAPI.trx

Passed!  - Failed:     0, Passed:    28, Skipped:     0, Total:    28, Duration: 16 s - Tramos.WebAPI.Tests.dll (net10.0)
== N4.11-WebAPI: rc=0
== N5.9-Aceptacion
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Contracts -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.WebAPI -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N5.9.Aceptacion.Tests -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/bacheos
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-23885e499f38a1265cb66d8c56d1b701-97e4d46d7fb642eb-00","dato":"progresivaKm"}


  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [4 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-23885e499f38a1265cb66d8c56d1b701-97e4d46d7fb642eb-00","dato":"progresivaKm"}
 


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-8459ea06219bc651f68964baf1059c9e-a444d826dd93e20a-00"}


  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-8459ea06219bc651f68964baf1059c9e-a444d826dd93e20a-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-aea16f507950eab824f1d244a90cf8f1-2e8b70b22a44251c-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-80712cee1b7bd5545228d736c239c866-d0e336056185e8e5-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [595 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-aea16f507950eab824f1d244a90cf8f1-2e8b70b22a44251c-00"}
 


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [259 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-80712cee1b7bd5545228d736c239c866-d0e336056185e8e5-00"}
 


Results File: /trabajo/out/1/resultados/N5.9-Aceptacion.trx

Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 7.4409 Seconds
== N5.9-Aceptacion: rc=0
== informe
Matriz: /trabajo/out/1/Matriz-Criterio-Caso.md
Informe: /trabajo/out/1/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: aceptada (4 de 4 criterios)
rc=0

################ 3. Falla provocada A: la matriz sólo con las pruebas que ya tenía la cadena (sin las de EJ-N5.9)  [2026-12-09T14:28:31Z]
filas: 27 → 23
Matriz: /trabajo/out/A/Matriz-Criterio-Caso.md
Informe: /trabajo/out/A/Informe-De-Aceptacion.md
HC-2: NO aceptada: HC-2.3 parcial; HC-2.5 parcial
HC-5: NO aceptada: HC-5.2 parcial
rc=1

################ 4. Falla provocada B: un criterio sin caso (la matriz sin las filas de HC-5.4)  [2026-12-09T14:28:32Z]
Matriz: /trabajo/out/B/Matriz-Criterio-Caso.md
Informe: /trabajo/out/B/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.4 sin caso
rc=1

################ 5. Falla provocada C: el dominio sin la regla «el bacheo tiene que estar dentro del tramo»  [2026-12-09T14:28:33Z]
--- /src/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs	2026-12-09 10:37:06.786687489 +0000
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs	2026-12-09 14:28:33.252804340 +0000
@@ -49,7 +49,7 @@
         if (decimal.Round(progresivaKm, Tramo.DecimalesDeLaProgresiva) != progresivaKm)
             throw new DomainException("La progresiva del bacheo admite hasta tres decimales: un metro.", nameof(ProgresivaKm));
 
-        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
+        if (false)
             throw new DomainException(
                 $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.",
                 nameof(ProgresivaKm));
== N4.11-Domain
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Domain.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(13.0d,"El bacheo está fuera del tramo") [22 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Domain.Tests.BacheoPrecisionTests.Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(Decimal progresivaKm, String caso) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoPrecisionTests.cs:line 35
   at InvokeStub_BacheoPrecisionTests.Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(Object, Span`1)

1)    at Tramos.Domain.Tests.BacheoPrecisionTests.Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(Decimal progresivaKm, String caso) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoPrecisionTests.cs:line 35
   at InvokeStub_BacheoPrecisionTests.Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(Object, Span`1)


  Failed Un_bacheo_fuera_del_tramo_se_rechaza(13.0d) [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Domain.Tests.BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Decimal progresivaKm) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoTests.cs:line 36

1)    at Tramos.Domain.Tests.BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Decimal progresivaKm) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoTests.cs:line 36


  Failed Un_bacheo_fuera_del_tramo_se_rechaza(-0.001d) [< 1 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Domain.Tests.BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Decimal progresivaKm) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoTests.cs:line 36
   at InvokeStub_BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Object, Span`1)

1)    at Tramos.Domain.Tests.BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Decimal progresivaKm) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/BacheoTests.cs:line 36
   at InvokeStub_BacheoTests.Un_bacheo_fuera_del_tramo_se_rechaza(Object, Span`1)


Results File: /trabajo/out/C/resultados/N4.11-Domain.trx

Failed!  - Failed:     3, Passed:    49, Skipped:     0, Total:    52, Duration: 100 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Domain: rc=1
== N4.11-Application
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Una_regla_del_bacheo_rota_no_guarda_ni_confirma(13.0d,1.8d,"ProgresivaKm") [60 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

  Stack Trace:
     at Tramos.Application.Tests.AltaDeBacheoHandlerTests.Una_regla_del_bacheo_rota_no_guarda_ni_confirma(Decimal progresivaKm, Decimal areaM2, String dato) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/AltaDeBacheoHandlerTests.cs:line 65

1)    at Tramos.Application.Tests.AltaDeBacheoHandlerTests.Una_regla_del_bacheo_rota_no_guarda_ni_confirma(Decimal progresivaKm, Decimal areaM2, String dato) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/AltaDeBacheoHandlerTests.cs:line 65


Results File: /trabajo/out/C/resultados/N4.11-Application.trx

Failed!  - Failed:     1, Passed:    16, Skipped:     0, Total:    17, Duration: 111 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-Application: rc=1
== N4.11-WebAPI
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Contracts -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.WebAPI -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [153 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  Created

  Stack Trace:
     at Tramos.WebAPI.Tests.Api.AltaDeBacheoTests.Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir(String tramo, String progresivaKm, String areaM2, String dato, String mensaje) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/Api/AltaDeBacheoTests.cs:line 44
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Tramos.WebAPI.Tests.Api.AltaDeBacheoTests.Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir(String tramo, String progresivaKm, String areaM2, String dato, String mensaje) in /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/Api/AltaDeBacheoTests.cs:line 44


  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 201 Created
 < Location: http://localhost/api/bacheos/e719f18b-9fd0-4d2b-b94e-049f5e56b2cf
 


Results File: /trabajo/out/C/resultados/N4.11-WebAPI.trx

Failed!  - Failed:     1, Passed:    27, Skipped:     0, Total:    28, Duration: 19 s - Tramos.WebAPI.Tests.dll (net10.0)
== N4.11-WebAPI: rc=1
== N5.9-Aceptacion
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Contracts -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.WebAPI -> /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N5.9.Aceptacion.Tests -> /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
Test run for /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/bacheos
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 201 Created
< Location: http://localhost/api/bacheos/c96d68bf-3dbd-42b1-815d-23819119a371


  Failed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [4 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.UnprocessableEntity))
  Expected: UnprocessableEntity
  But was:  Created

  Stack Trace:
     at Aceptacion.Tests.AltaDeBacheoCriteriosTests.TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/AltaDeBacheoCriteriosTests.cs:line 25
   at NUnit.Framework.Internal.TaskAwaitAdapter.GenericAdapter`1.BlockUntilCompleted()
   at NUnit.Framework.Internal.MessagePumpStrategy.NoMessagePumpStrategy.WaitForCompletion(AwaitAdapter awaiter)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await[TResult](TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.AsyncToSyncAdapter.Await(TestExecutionContext context, Func`1 invoke)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.RunTestMethod(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.TestMethodCommand.Execute(TestExecutionContext context)
   at NUnit.Framework.Internal.Commands.BeforeAndAfterTestCommand.<>c__DisplayClass1_0.<Execute>b__0()
   at NUnit.Framework.Internal.Commands.DelegatingTestCommand.RunTestMethodInThreadAbortSafeZone(TestExecutionContext context, Action action)

1)    at Aceptacion.Tests.AltaDeBacheoCriteriosTests.TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas() in /tmp/w/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/AltaDeBacheoCriteriosTests.cs:line 25


  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 201 Created
 < Location: http://localhost/api/bacheos/c96d68bf-3dbd-42b1-815d-23819119a371
 


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-003af83ff7ed259bfd55e1590034d5ca-25ff4902768e8b9f-00"}


  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-003af83ff7ed259bfd55e1590034d5ca-25ff4902768e8b9f-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-46463fab67e97495db10324ec477bc93-903e10a010830b42-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-6b61fb414cf485b62d4bf69e76e63d56-10b2b1a52a4775db-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [730 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-46463fab67e97495db10324ec477bc93-903e10a010830b42-00"}
 


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [274 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-6b61fb414cf485b62d4bf69e76e63d56-10b2b1a52a4775db-00"}
 


Results File: /trabajo/out/C/resultados/N5.9-Aceptacion.trx

Total tests: 4
     Passed: 3
     Failed: 1
Test Run Failed.
 Total time: 8.3161 Seconds
== N5.9-Aceptacion: rc=1
== informe
Matriz: /trabajo/out/C/Matriz-Criterio-Caso.md
Informe: /trabajo/out/C/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.2 falla
rc=1

################ 6. Estado final: la copia, igual al original  [2026-12-09T14:29:18Z]
Only in /src/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion: Definicion-De-Terminado.md

################ fin  [2026-12-09T14:29:18Z]
rc=0
```
