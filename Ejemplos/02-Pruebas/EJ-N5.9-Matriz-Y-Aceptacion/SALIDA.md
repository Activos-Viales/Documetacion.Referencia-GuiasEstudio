# EJ-N5.9 · Salida

La matriz criterio → caso de HC-2 y HC-5, la corrida de aceptación con su informe, y tres fallas provocadas. Sobre EJ-N4.11 (`../../01-Clean/EJ-N4.11-Alta-Bacheo/`, sin cambios) y lo que suma este ejemplo (ver `README.md`). Hay dos corridas del mismo día: la vigente, con el `compose.yaml` publicado y el caso nuevo de TC-201 (pasos 1 y 2), y una anterior, la de las fallas, que dejó las tres fallas provocadas sobre la matriz anterior (pasos 3 a 6).

## Qué se corrió

- **Corrida vigente:** 2026-12-09, de 20:32:56 a 20:36:18 (hora de Argentina; 23:32:56 a 23:36:18 UTC, como la muestra el contenedor).
- **Corrida del 2026-12-10:** de 01:06:23 a 01:24:34, hora de Argentina (04:06:23 a 04:24:34 UTC), con el mismo `compose.yaml` y la matriz de hoy (28 filas): el paso 1 otra vez, con `VERSION_DEL_CODIGO` igual a `git rev-parse --short HEAD` (`d8f1763`), y en la terminal las fallas A, B y C y el filtro por historia. `Informe-De-Aceptacion.md` y `Matriz-Criterio-Caso.md` de esta carpeta son los de esta corrida. Su salida completa va al final.
- **Corrida de las fallas:** 2026-12-09, de 11:27:12 a 11:29:18 (14:27:12 a 14:29:18 UTC). Su matriz tenía 27 filas: la fila de TC-201 en la API decía «todo» y no estaba el caso nuevo de TC-201.
- **Imágenes:** `mcr.microsoft.com/dotnet/sdk:10.0.403` (`dotnet --version`: 10.0.403; `mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`) y `postgis/postgis:18-3.7` (`postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`). Docker 29.10.1, Docker Compose 5.8.1.
- **Cómo se abren los contenedores (corrida vigente):** con `compose.yaml` de esta carpeta, tal cual, desde ella, y un `.env` copiado de `.env.example`, con una clave propia y `VERSION_DEL_CODIGO`:

```bash
cp .env.example .env          # clave propia; UID_GID con `id -u`:`id -g`; VERSION_DEL_CODIGO con `git rev-parse --short HEAD`
docker compose up -d db
docker compose run --rm pruebas
docker compose run --rm pruebas bash     # la terminal de las fallas A y B, antes del down
docker compose down -v
```

- **Dónde (corrida vigente):** el contenedor `pruebas` montó el repo entero en `/repo`, como dice el `compose.yaml`, y la corrida escribió en esta carpeta `resultados/`, `Matriz-Criterio-Caso.md` e `Informe-De-Aceptacion.md`; la corrida del 2026-12-10 los reescribió del mismo modo. El nombre de proyecto (`-p guias-g2c-n59`) y un segundo archivo de compose, fuera del repo, que sólo suma etiquetas y límites de CPU y memoria a los dos servicios, son del entorno de la corrida y no cambian lo que hace el ejemplo. La terminal se abrió con `-T` y las órdenes por la entrada estándar.
- **Dónde (corrida de las fallas):** sobre una copia. El contenedor `pruebas` montó el repo en sólo lectura en `/src` y copió a `/tmp/w` lo que usa; los resultados quedaron en `/trabajo/out/`, fuera del repo.
- **La base:** cada prueba con base parte de `tramos_pruebas_api`, que `ApiConBase` de EJ-N4.11 borra, migra y siembra con el conjunto de ejemplo antes de cada prueba.

## Resultado, paso por paso

| Paso | Corrida | Qué | rc | Resultado |
| --- | --- | --- | --- | --- |
| 1 | vigente | `docker compose run --rm pruebas` (corre `correr-aceptacion.sh`) | 0 | N4.11-Domain 52 en verde, N4.11-Application 17, N4.11-WebAPI (`Category=Base`) 28, N5.9-Aceptacion 5; el informe lee 102 resultados: **HC-2 aceptada (6 de 6), HC-5 aceptada (4 de 4)**; «Versión del código» sale del `.env`, no «sin dato» |
| 2 | vigente | la terminal (`docker compose run --rm pruebas bash`) y las órdenes de A y B tal como estaban escritas | **134** | la terminal abre en esta carpeta, con los cuatro `.trx` en `resultados/`; el informe **no crea la carpeta de `--salida`**: con `/tmp/A` y `/tmp/B` sin crear, termina con `DirectoryNotFoundException`. Las órdenes de abajo llevan ahora `mkdir -p` |
| 3 | fallas | **Falla provocada A:** el informe con la matriz sin las filas de N5.9-Aceptacion (27 filas → 23), sobre los mismos `.trx` | **1** | todo lo que corrió pasó, y **ninguna historia queda aceptada**: HC-2.3, HC-2.5 y HC-5.2, «parcial» |
| 4 | fallas | **Falla provocada B:** el informe con la matriz sin las filas de HC-5.4 | **1** | HC-2 aceptada; **HC-5 no aceptada: HC-5.4 sin caso**; en la matriz, «sin cobertura» |
| 5 | fallas | **Falla provocada C:** `Bacheo.Crear` sin la regla del rango (`if (false)`), y `bash correr-aceptacion.sh` | **1** | fallan 3 de Domain, 1 de Application, 1 de WebAPI y TC-502: con el km 13 la API responde **201**; **HC-5 no aceptada: HC-5.2 falla**; HC-2 sigue aceptada |
| 6 | fallas | Estado final | 0 | la copia de EJ-N4.11, igual al original (`diff -rq`, sin `bin/` ni `obj/`) |

**Con la matriz de hoy** (corrida del 2026-12-10): el paso 1 da lo mismo (52, 17, 28 y 5 en verde; HC-2 y HC-5 aceptadas), con «Versión del código: d8f1763». **A:** 28 filas → 23, rc 1, y HC-2 queda en 3 de 6, porque se suma **HC-2.1 parcial** a HC-2.3 y HC-2.5 (sin la suite de aceptación, HC-2.1 sólo tiene filas «parte»); HC-5, 3 de 4, HC-5.2 parcial. **B:** igual que en la corrida de las fallas. **C:** igual: fallan 3 de Domain, 1 de Application, 1 de WebAPI y TC-502; HC-5.2 falla, HC-2 aceptada. **El filtro** `dotnet test tests/EJ-N5.9.Aceptacion.Tests --no-build --filter "Historia=HC-2"` elige 4 de las 5 pruebas de la suite (TC-201, TC-203, TC-206 y TC-207, no TC-502), y las 4 pasan.

Las órdenes de las fallas, desde esta carpeta y con los `.trx` del paso 1 en `resultados/` (en la terminal del SDK):

```bash
# A
grep -v '| N5.9-Aceptacion |' matriz.psv > /tmp/matriz-cadena.psv
mkdir -p /tmp/A
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
# B
grep -v '^HC-5.4 ' matriz.psv > /tmp/matriz-sin-hc54.psv
mkdir -p /tmp/B
dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-sin-hc54.psv --resultados resultados --salida /tmp/B
# C, en una copia de EJ-N4.11 (no en el repo)
sed -i 's/if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)/if (false)/' \
  ../../01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs
bash correr-aceptacion.sh
```

El resultado por historia de cada informe (la sección 2), en la corrida de las fallas:

| Informe | HC-2 | HC-5 |
| --- | --- | --- |
| Corrida de las fallas, sin fallas provocadas (paso 1 de la vigente: igual) | aceptada, 6 de 6 | aceptada, 4 de 4 |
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

- **Lo consultado, no sólo el 200** (paso 1): TC-201 da de alta `RN99990040` y compara la consulta con el pedido. La API devuelve las progresivas con tres decimales (`"progresivaOrigenKm":20.000`, `"progresivaDestinoKm":31.500`): el caso las compara como números, no como texto.
- **Verde no es aceptado** (A, corrida de las fallas): con sólo las pruebas de la cadena en la matriz, sus 97 resultados están en verde y ninguna historia queda aceptada. Tres criterios tenían pruebas que miraban el código de respuesta y no el resto del «entonces»: que el rechazo diga el formato esperado (HC-2.3), que no se guarde nada (HC-2.5) y que diga entre qué progresivas (HC-5.2). Con la matriz de hoy se suma HC-2.1 (corrida del 2026-12-10).
- **El caso que faltaba es corto** (paso 1): TC-203 mira el `detail` del 422, «El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).»; TC-502, «El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.» (los tres decimales salen de la base); TC-206 y TC-207 cuentan los tramos `RN99990040` después del 400: cero.
- **Un criterio sin caso no falla, falta** (B): el informe lo dice «sin caso», y la matriz, «sin cobertura». Sin la lista de criterios aparte (`criterios.psv`), la fila borrada no se notaría.
- **¿Qué caso falla si el criterio no se cumple?** (C): sin la regla, la API acepta el bacheo en el km 13 (201) y fallan los cuatro casos de TC-502, en tres niveles. Además fallan dos pruebas de Domain que la matriz no nombra (`Un_bacheo_fuera_del_tramo_se_rechaza(-0.001d)` y `Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(13.0d, …)`): la matriz va del criterio al caso, no cubre todas las pruebas.
- **La carpeta de salida** (paso 2): la herramienta del informe escribe en la carpeta de `--salida` y no la crea.
- **El enlace en el código:** las pruebas nuevas llevan `[Property("Historia", …)]`, `[Property("Criterio", …)]` y `[Property("Caso", …)]`. El informe las encontró por la matriz, no por las propiedades; las propiedades sirven para filtrar: `--filter "Historia=HC-2"` corre las 4 de HC-2 y deja afuera TC-502 (corrida del 2026-12-10).
- **El nombre de un `TestCase` en el `.trx`** lleva sus argumentos: `Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d)`; las cadenas van entre comillas. La columna «argumento» de la matriz elige uno con un trozo de ese texto.

## Salida completa

**Corrida vigente, pasos 1 y 2.** Completa. El guion imprime un rótulo con la hora UTC antes de cada paso. La suite N5.9-Aceptacion corre con `--logger "console;verbosity=detailed"`, que imprime la salida de cada prueba dos veces: mientras corre y bajo su resultado. Dentro de la terminal (paso 2), los rótulos 3 y 4 son las órdenes de A y B tal como estaban escritas, sin `mkdir`: no son las fallas de la tabla, que salen de la corrida de las fallas, más abajo.

```text
################ docker compose up -d db  [2026-12-09T23:32:56Z]
 Volume guias-g2c-n59_base Creating 
 Network guias-g2c-n59_default Creating 
 Volume guias-g2c-n59_base Created 
 Network guias-g2c-n59_default Created 
 Container guias-g2c-n59-db-1 Creating 
 Container guias-g2c-n59-db-1 Created 
 Container guias-g2c-n59-db-1 Starting 
 Container guias-g2c-n59-db-1 Started 
rc=0

################ 1. docker compose run --rm pruebas (correr-aceptacion.sh, el compose publicado)  [2026-12-09T23:33:04Z]
 Container guias-g2c-n59-db-1 Running 
 Container guias-g2c-n59-db-1 Waiting 
 Container guias-g2c-n59-db-1 Healthy 
 Container guias-g2c-n59-pruebas-run-2f26f8cd2a7d Creating 
 Container guias-g2c-n59-pruebas-run-2f26f8cd2a7d Created 
== N4.11-Domain
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/EJ-N4.11.Tramos.Domain.csproj (in 80 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/EJ-N4.11.Tramos.Domain.Tests.csproj (in 10.58 sec).
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-Domain.trx

Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 76 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Domain: rc=0
== N4.11-Application
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/EJ-N4.11.Tramos.Application.csproj (in 67 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/EJ-N4.11.Tramos.Application.Tests.csproj (in 231 ms).
  1 of 3 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-Application.trx

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 96 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-Application: rc=0
== N4.11-WebAPI
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/EJ-N4.11.Tramos.WebAPI.csproj (in 11.41 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/EJ-N4.11.Tramos.Infrastructure.csproj (in 599 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/EJ-N4.11.Tramos.Contracts.csproj (in 2 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj (in 12.39 sec).
  2 of 6 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-WebAPI.trx

Passed!  - Failed:     0, Passed:    28, Skipped:     0, Total:    28, Duration: 1 m 10 s - Tramos.WebAPI.Tests.dll (net10.0)
== N4.11-WebAPI: rc=0
== N5.9-Aceptacion
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/EJ-N5.9.Aceptacion.Tests.csproj (in 285 ms).
  5 of 6 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N5.9.Aceptacion.Tests -> /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/bacheos
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-4fe7e3991119bd70aae08d864dd5c88a-e37991df0b05c2f8-00","dato":"progresivaKm"}


  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [2 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-4fe7e3991119bd70aae08d864dd5c88a-e37991df0b05c2f8-00","dato":"progresivaKm"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da

> GET /api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"8724c926-8e6b-411c-b1ea-27492d01f0da","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-7a73c0f64e9a66940587a89072159f3d-119fa0c9787b0cda-00"}


  Passed TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta [332 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da
 
 > GET /api/tramos/8724c926-8e6b-411c-b1ea-27492d01f0da
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"8724c926-8e6b-411c-b1ea-27492d01f0da","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 


  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [973 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-7a73c0f64e9a66940587a89072159f3d-119fa0c9787b0cda-00"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-408138bb2a64877437da5028c32ed41c-911fb1d160e369a5-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-a0de073f203704612b001c9d7b0b4985-49057b8420038448-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [216 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-408138bb2a64877437da5028c32ed41c-911fb1d160e369a5-00"}
 


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [123 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-a0de073f203704612b001c9d7b0b4985-49057b8420038448-00"}
 


Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N5.9-Aceptacion.trx

Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 6.2836 Seconds
== N5.9-Aceptacion: rc=0
== informe
Matriz: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Matriz-Criterio-Caso.md
Informe: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: aceptada (4 de 4 criterios)
rc=0
 Container guias-g2c-n59-db-1 Running 
 Container guias-g2c-n59-db-1 Waiting 
 Container guias-g2c-n59-db-1 Healthy 
 Container guias-g2c-n59-pruebas-run-802973a5a557 Creating 
 Container guias-g2c-n59-pruebas-run-802973a5a557 Created 

################ 2. La terminal: docker compose run --rm pruebas bash  [2026-12-09T23:36:14Z]
pwd: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion
dotnet --version: 10.0.403
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)
N4.11-Application.trx
N4.11-Domain.trx
N4.11-WebAPI.trx
N5.9-Aceptacion.trx

################ 3. Falla provocada A: la matriz sólo con las pruebas que ya tenía la cadena (sin las de EJ-N5.9)  [2026-12-09T23:36:15Z]
filas: 28 → 23
$ dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Unhandled exception. System.IO.DirectoryNotFoundException: Could not find a part of the path '/tmp/A/Matriz-Criterio-Caso.md'.
   at Interop.ThrowExceptionForIoErrno(ErrorInfo errorInfo, String path, Boolean isDirError)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String path, OpenFlags flags, Int32 mode, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String fullPath, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize, UnixFileMode openPermissions, Int64& fileLength, UnixFileMode& filePermissions, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at System.IO.File.OpenHandle(String path, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize)
   at System.IO.File.WriteToFile(String path, FileMode mode, ReadOnlySpan`1 contents, Encoding encoding)
   at Program.<Main>$(String[] args) in /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/src/EJ-N5.9.Informe/Program.cs:line 28
rc=134
sed: can't read /tmp/A/Informe-De-Aceptacion.md: No such file or directory

################ 4. Falla provocada B: un criterio sin caso (la matriz sin las filas de HC-5.4)  [2026-12-09T23:36:18Z]
$ dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-sin-hc54.psv --resultados resultados --salida /tmp/B
Unhandled exception. System.IO.DirectoryNotFoundException: Could not find a part of the path '/tmp/B/Matriz-Criterio-Caso.md'.
   at Interop.ThrowExceptionForIoErrno(ErrorInfo errorInfo, String path, Boolean isDirError)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String path, OpenFlags flags, Int32 mode, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at Microsoft.Win32.SafeHandles.SafeFileHandle.Open(String fullPath, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize, UnixFileMode openPermissions, Int64& fileLength, UnixFileMode& filePermissions, Boolean failForSymlink, Boolean& wasSymlink, Func`4 createOpenException)
   at System.IO.File.OpenHandle(String path, FileMode mode, FileAccess access, FileShare share, FileOptions options, Int64 preallocationSize)
   at System.IO.File.WriteToFile(String path, FileMode mode, ReadOnlySpan`1 contents, Encoding encoding)
   at Program.<Main>$(String[] args) in /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/src/EJ-N5.9.Informe/Program.cs:line 28
rc=134
```

**Corrida de las fallas, pasos 3 a 6.** Completa. Las rutas `/trabajo/out/…` y `/src/…` son las de esa corrida, que trabajó sobre una copia.

```text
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

## Salida completa, corrida del 2026-12-10

Con el proyecto `-p guias-rm-n59` y el archivo de límites, como en la corrida vigente. La primera línea es la revisión que se puso en `VERSION_DEL_CODIGO`; el `1` que sigue cuenta esa línea en el `.env`.

```text
git rev-parse --short HEAD: d8f1763
1
################ docker compose up -d db  [2026-12-10T04:06:23Z]
 Network guias-rm-n59_default Creating 
 Volume guias-rm-n59_base Creating 
 Volume guias-rm-n59_base Created 
 Network guias-rm-n59_default Created 
 Container guias-rm-n59-db-1 Creating 
 Container guias-rm-n59-db-1 Created 
 Container guias-rm-n59-db-1 Starting 
 Container guias-rm-n59-db-1 Started 
rc=0
db: healthy tras 95 s

################ 1. docker compose run --rm pruebas (correr-aceptacion.sh, el compose publicado)  [2026-12-10T04:08:34Z]
 Container guias-rm-n59-db-1 Running 
 Container guias-rm-n59-db-1 Waiting 
 Container guias-rm-n59-db-1 Healthy 
 Container guias-rm-n59-pruebas-run-555257bcc35e Creating 
 Container guias-rm-n59-pruebas-run-555257bcc35e Created 
== N4.11-Domain
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/EJ-N4.11.Tramos.Domain.Tests.csproj (in 29.9 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/EJ-N4.11.Tramos.Domain.csproj (in 2 ms).
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Domain.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-Domain.trx

Passed!  - Failed:     0, Passed:    52, Skipped:     0, Total:    52, Duration: 36 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Domain: rc=0
== N4.11-Application
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/EJ-N4.11.Tramos.Application.Tests.csproj (in 206 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/EJ-N4.11.Tramos.Application.csproj (in 2 ms).
  1 of 3 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Application.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-Application.trx

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 76 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-Application: rc=0
== N4.11-WebAPI
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/EJ-N4.11.Tramos.WebAPI.Tests.csproj (in 19.81 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/EJ-N4.11.Tramos.WebAPI.csproj (in 5.65 sec).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/EJ-N4.11.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/EJ-N4.11.Tramos.Contracts.csproj (in 1 ms).
  2 of 6 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.11.Tramos.WebAPI.Tests -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/tests/EJ-N4.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N4.11-WebAPI.trx

Passed!  - Failed:     0, Passed:    28, Skipped:     0, Total:    28, Duration: 5 m 21 s - Tramos.WebAPI.Tests.dll (net10.0)
== N4.11-WebAPI: rc=0
== N5.9-Aceptacion
  Determining projects to restore...
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/EJ-N5.9.Aceptacion.Tests.csproj (in 372 ms).
  5 of 6 projects are up-to-date for restore.
  EJ-N4.11.Tramos.Domain -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.11.Tramos.Application -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.11.Tramos.Infrastructure -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.11.Tramos.Contracts -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.11.Tramos.WebAPI -> /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N5.9.Aceptacion.Tests -> /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/bacheos
> {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-f4dae5b1b8e46d133f067877481d4fb4-04701396f8e18154-00","dato":"progresivaKm"}


  Passed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [12 s]
  Standard Output Messages:
 > POST /api/bacheos
 > {"tramo":"RN99990020","progresivaKm":13,"areaM2":1.80}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","traceId":"00-f4dae5b1b8e46d133f067877481d4fb4-04701396f8e18154-00","dato":"progresivaKm"}
 


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/a3dc3509-44eb-4dca-8ecf-56a902ed735f

> GET /api/tramos/a3dc3509-44eb-4dca-8ecf-56a902ed735f
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"a3dc3509-44eb-4dca-8ecf-56a902ed735f","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


  Passed TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta [6 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 201 Created
 < Location: http://localhost/api/tramos/a3dc3509-44eb-4dca-8ecf-56a902ed735f
 
 > GET /api/tramos/a3dc3509-44eb-4dca-8ecf-56a902ed735f
 < 200 OK
 < Content-Type: application/json; charset=utf-8
 < {"id":"a3dc3509-44eb-4dca-8ecf-56a902ed735f","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
 


> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-c30930218f0de05f274464851cc3b94f-f55b2352467d6efc-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-459f18f9aa83be4ce661ae85f70ae618-1aea40e8b6bfa8ec-00"}


> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-25b3e7bf171a88259e5949d8ee1220ec-4c3a71d718ce4258-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [208 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
 < 422 Unprocessable Entity
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-c30930218f0de05f274464851cc3b94f-f55b2352467d6efc-00"}
 


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [1 s]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-459f18f9aa83be4ce661ae85f70ae618-1aea40e8b6bfa8ec-00"}
 


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [199 ms]
  Standard Output Messages:
 > POST /api/tramos
 > {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
 < 400 Bad Request
 < Content-Type: application/problem+json; charset=utf-8
 < {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-25b3e7bf171a88259e5949d8ee1220ec-4c3a71d718ce4258-00"}
 


Results File: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/resultados/N5.9-Aceptacion.trx

Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 21.8920 Seconds
== N5.9-Aceptacion: rc=0
== informe
Matriz: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Matriz-Criterio-Caso.md
Informe: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: aceptada (4 de 4 criterios)
rc=0
 Container guias-rm-n59-db-1 Running 
 Container guias-rm-n59-db-1 Waiting 
 Container guias-rm-n59-db-1 Healthy 
 Container guias-rm-n59-pruebas-run-e10c36978c2f Creating 
 Container guias-rm-n59-pruebas-run-e10c36978c2f Created 

################ 2. La terminal: docker compose run --rm pruebas bash (con los .trx del paso 1 en resultados/)  [2026-12-10T04:17:19Z]
pwd: /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion
dotnet --version: 10.0.403
uid=1000(ubuntu) gid=1000(ubuntu) groups=1000(ubuntu)
N4.11-Application.trx
N4.11-Domain.trx
N4.11-WebAPI.trx
N5.9-Aceptacion.trx

################ 3. Falla provocada A: la matriz sólo con las pruebas que ya tenía la cadena (sin las de EJ-N5.9)  [2026-12-10T04:17:19Z]
filas: 28 → 23
$ dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-cadena.psv --resultados resultados --salida /tmp/A
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Matriz: /tmp/A/Matriz-Criterio-Caso.md
Informe: /tmp/A/Informe-De-Aceptacion.md
HC-2: NO aceptada: HC-2.1 parcial; HC-2.3 parcial; HC-2.5 parcial
HC-5: NO aceptada: HC-5.2 parcial
rc=1
## 2. Resultado por historia

| Historia | Criterios | Cumplen | Veredicto | Lo que falta |
| --- | --- | --- | --- | --- |
| HC-2 | 6 | 3 | **no aceptada** | HC-2.1: parcial; HC-2.3: parcial; HC-2.5: parcial |
| HC-5 | 4 | 3 | **no aceptada** | HC-5.2: parcial |

## 3. Criterio por criterio

################ 4. Falla provocada B: un criterio sin caso (la matriz sin las filas de HC-5.4)  [2026-12-10T04:17:21Z]
$ dotnet run --project src/EJ-N5.9.Informe -- --criterios criterios.psv --matriz /tmp/matriz-sin-hc54.psv --resultados resultados --salida /tmp/B
Matriz: /tmp/B/Matriz-Criterio-Caso.md
Informe: /tmp/B/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.4 sin caso
rc=1

################ 5. Falla provocada C: el dominio sin la regla «el bacheo tiene que estar dentro del tramo», en una copia  [2026-12-10T04:17:22Z]
--- /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs	2026-12-09 10:37:06.786687489 +0000
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs	2026-12-10 04:17:22.802739710 +0000
@@ -49,7 +49,7 @@
         if (decimal.Round(progresivaKm, Tramo.DecimalesDeLaProgresiva) != progresivaKm)
             throw new DomainException("La progresiva del bacheo admite hasta tres decimales: un metro.", nameof(ProgresivaKm));
 
-        if (progresivaKm < tramo.ProgresivaOrigenKm || progresivaKm > tramo.ProgresivaDestinoKm)
+        if (false)
             throw new DomainException(
                 $"El bacheo tiene que estar dentro del tramo: entre {tramo.ProgresivaOrigenKm} y {tramo.ProgresivaDestinoKm} km.",
                 nameof(ProgresivaKm));
== N4.11-Domain
  Failed Una_progresiva_que_no_cumple_se_rechaza_y_nombra_la_progresiva(13.0d,"El bacheo está fuera del tramo") [14 ms]
  Failed Un_bacheo_fuera_del_tramo_se_rechaza(13.0d) [< 1 ms]
  Failed Un_bacheo_fuera_del_tramo_se_rechaza(-0.001d) [< 1 ms]
Failed!  - Failed:     3, Passed:    49, Skipped:     0, Total:    52, Duration: 77 ms - Tramos.Domain.Tests.dll (net10.0)
== N4.11-Domain: rc=1
== N4.11-Application
  Failed Una_regla_del_bacheo_rota_no_guarda_ni_confirma(13.0d,1.8d,"ProgresivaKm") [28 ms]
Failed!  - Failed:     1, Passed:    16, Skipped:     0, Total:    17, Duration: 81 ms - Tramos.Application.Tests.dll (net10.0)
== N4.11-Application: rc=1
== N4.11-WebAPI
  Failed Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir("RN99990020","13","1.80","progresivaKm","El bacheo tiene que estar dentro del tramo: entre ") [5 s]
Failed!  - Failed:     1, Passed:    27, Skipped:     0, Total:    28, Duration: 1 m 33 s - Tramos.WebAPI.Tests.dll (net10.0)
== N4.11-WebAPI: rc=1
== N5.9-Aceptacion
  Failed TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas [19 s]
== N5.9-Aceptacion: rc=1
== informe
Matriz: /tmp/C/Matriz-Criterio-Caso.md
Informe: /tmp/C/Informe-De-Aceptacion.md
HC-2: aceptada (6 de 6 criterios)
HC-5: NO aceptada: HC-5.2 falla
rc=1
## 2. Resultado por historia

| Historia | Criterios | Cumplen | Veredicto | Lo que falta |
| --- | --- | --- | --- | --- |
| HC-2 | 6 | 6 | aceptada | — |
| HC-5 | 4 | 3 | **no aceptada** | HC-5.2: falla |

## 3. Criterio por criterio
18:| HC-5 | 4 | 3 | **no aceptada** | HC-5.2: falla |
77:**HC-5.2 · falla.** Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.

################ 6. Estado final: el repo, sin la mutación  [2026-12-10T04:23:39Z]
$ grep -c if (progresivaKm < tramo.ProgresivaOrigenKm /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Bacheo.cs
1
rc=0

################ 7. El filtro por historia: sólo los casos con Historia=HC-2  [2026-12-10T04:23:39Z]
$ dotnet test tests/EJ-N5.9.Aceptacion.Tests --no-build --filter Historia=HC-2 --logger console;verbosity=normal
Test run for /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /repo/Ejemplos/02-Pruebas/EJ-N5.9-Matriz-Y-Aceptacion/tests/EJ-N5.9.Aceptacion.Tests/bin/Debug/net10.0/EJ-N5.9.Aceptacion.Tests.dll
   NUnit3TestExecutor discovered 4 of 4 NUnit test cases using Current Discovery mode, Non-Explicit run
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 201 Created
< Location: http://localhost/api/tramos/184c30d0-7a05-414e-835c-eadd97d702f3

> GET /api/tramos/184c30d0-7a05-414e-835c-eadd97d702f3
< 200 OK
< Content-Type: application/json; charset=utf-8
< {"id":"184c30d0-7a05-414e-835c-eadd97d702f3","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}


  Passed TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta [12 s]
> POST /api/tramos
> {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":5}
< 422 Unprocessable Entity
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-62b4beed3bc698f35acc46ab0005c60b-efbc5686c9a735fb-00"}


  Passed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [3 s]
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"ProgresivaDestinoKm":["The ProgresivaDestinoKm field is required."]},"traceId":"00-879eb69fc11e76052d47186118c1a37e-c3b4c3229913cd86-00"}


  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [5 s]
> POST /api/tramos
> {"codigo":"RN99990040","superficie":"Ripio","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
< 400 Bad Request
< Content-Type: application/problem+json; charset=utf-8
< {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-93032b3b124a26c8cb81ed05389344cf-054d6e6e3c03042c-00"}


NUnit Adapter 5.0.0.0: Test execution complete
  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [5 s]

Test Run Successful.
Total tests: 4
     Passed: 4
 Total time: 28.1628 Seconds
rc=0

################ fin  [2026-12-10T04:24:08Z]
rc=0

################ docker compose down -v  [2026-12-10T04:24:34Z]
 Container guias-rm-n59-db-1 Stopping 
 Container guias-rm-n59-db-1 Stopped 
 Container guias-rm-n59-db-1 Removing 
 Container guias-rm-n59-db-1 Removed 
 Volume guias-rm-n59_base Removing 
 Network guias-rm-n59_default Removing 
 Volume guias-rm-n59_base Removed 
 Network guias-rm-n59_default Removed 
rc=0
```

## Corrida del 2026-12-10: falla provocada D, ver fallar TC-203, TC-205, TC-206 y TC-207

Lo de arriba queda como pasó. Las pruebas que cubren todo HC-2.3, HC-2.4 y HC-2.5 sólo se habían visto en verde. Aquí se rompe a propósito, con un cambio de una línea, lo que cada una verifica, y se corre esa prueba con las de su criterio que cubren una parte. Cada cambio se deshace antes del siguiente.

- **Fecha:** 2026-12-10, de 06:15:24 a 06:18:56, hora de Argentina (09:15:24 a 09:18:56 UTC).
- **Imágenes:** las de arriba, `mcr.microsoft.com/dotnet/sdk:10.0.403` y `postgis/postgis:18-3.7`.
- **Cómo:** con `compose.yaml` de esta carpeta, `docker compose up -d db` y `docker compose run --rm -T pruebas bash -s`, con las órdenes por la entrada estándar. Un segundo archivo de compose, fuera del repo, suma etiquetas y límites de CPU y memoria, y monta el repo en sólo lectura. En la salida, el nombre del proyecto de compose se escribe `<proyecto>`.
- **Sobre una copia:** el contenedor copió a `/tmp/w` la raíz (`global.json`, `Directory.Packages.props`), EJ-N4.11 y esta carpeta, sin `bin/` ni `obj/`. Los cambios se hicieron con `sed` en la copia, y cada `diff` compara con el original de `/repo`.
- **Un intento anterior**, de 05:56 a 06:01: las pruebas con base fallaron todas antes de llegar a lo que miran, con «Npgsql.NpgsqlException : Name or service not known» (el nombre `db` no se resolvió en ese contenedor). No vale como rojo. En este intento `getent hosts db` resolvió desde el principio.

| Falla | Cambio (en la copia) | Prueba que cubre todo | Resultado |
| --- | --- | --- | --- |
| D1 | `CodigoDeTramo.cs`: el mensaje del rechazo sin «RN, RH o RI, » | TC-203, `N5.9-Aceptacion` | **falla**: «Expected: String containing "RN, RH o RI"», con el mensaje nuevo. Las dos que cubren una parte (Domain, 7 casos; WebAPI, el 422) **siguen en verde**: no miran el mensaje |
| D2 | `Tramo.cs`: `<=` pasa a `<` en la regla del destino | TC-205, `N4.11-Domain`, el caso `(10.0d,10.0d)` | **falla**: «Expected: <Tramos.Domain.DomainException> But was: null». El caso `(20.0d,12.5d)`, de TC-204, sigue en verde |
| D3 | `AltaDeTramoRequest.cs`: `ProgresivaDestinoKm` sin `[Required]` | TC-206, `N5.9-Aceptacion` | **falla**: «Expected: BadRequest But was: InternalServerError». También la de WebAPI que cubre una parte. TC-207 sigue en verde |
| D4 | `AltaDeTramoRequest.cs`: `Superficie` sin `AllowedValues` | TC-207, `N5.9-Aceptacion` | **falla**: «Expected: BadRequest But was: InternalServerError». También las dos de WebAPI («Ripio» y «pavimentada»). TC-206 sigue en verde |

Al final, la copia de EJ-N4.11 es igual al repo (`diff -rq`, sin `bin/` ni `obj/`).

**Lo que muestran.** Las cuatro pruebas que cubren todo se vieron fallar cuando su criterio dejó de cumplirse. En D1, las pruebas de la cadena siguen en verde con el mensaje roto: sólo TC-203 lo detecta, y por eso la matriz las marca «parte». En D3 y D4 el rojo llega con el 500, antes de que el caso cuente los tramos: la parte «sin guardar nada» no se vio fallar sola.

```text
################ docker compose up -d db  [2026-12-10T09:15:24Z]
 Volume <proyecto>_base Creating 
 Network <proyecto>_default Creating 
 Volume <proyecto>_base Created 
 Network <proyecto>_default Created 
 Container <proyecto>-db-1 Creating 
 Container <proyecto>-db-1 Created 
 Container <proyecto>-db-1 Starting 
 Container <proyecto>-db-1 Started 
 Container <proyecto>-db-1 Waiting 
 Container <proyecto>-db-1 Healthy 
rc=0
 Container <proyecto>-db-1 Running 
 Container <proyecto>-db-1 Waiting 
 Container <proyecto>-db-1 Healthy 
 Container <proyecto>-pruebas-run-0b64ee5f4e07 Creating 
 Container <proyecto>-pruebas-run-0b64ee5f4e07 Created 

################ 0. Entorno y compilación de la copia  [2026-12-10T09:15:56Z]
dotnet --version: 10.0.403
$ getent hosts db
192.168.16.2    db
    0 Warning(s)
    0 Error(s)
build EJ-N4.11.Tramos.Domain.Tests: rc=0
    0 Warning(s)
    0 Error(s)
build EJ-N4.11.Tramos.WebAPI.Tests: rc=0
    0 Warning(s)
    0 Error(s)
build EJ-N5.9.Aceptacion.Tests: rc=0

################ D1. TC-203: el rechazo del código sin el formato esperado en el mensaje  [2026-12-10T09:16:46Z]
--- /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/CodigoDeTramo.cs
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/CodigoDeTramo.cs
@@ -33,7 +33,7 @@
 
         if (!formatoValido)
             throw new DomainException(
-                $"El código de tramo «{valor}» no tiene el formato esperado: RN, RH o RI, "
+                $"El código de tramo «{valor}» no tiene el formato esperado: "
                 + "cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).", Dato);
 
         return new CodigoDeTramo(limpio);
$ dotnet test EJ-N4.11.Tramos.Domain.Tests --filter "Name~Un_codigo_con_otro_formato"
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002") [5 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN9999002A") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RX12") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RP99990020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("RN999A0020") [< 1 ms]
  Passed Un_codigo_con_otro_formato_se_rechaza("") [< 1 ms]
rc=0
$ dotnet test EJ-N4.11.Tramos.WebAPI.Tests --filter "Name~Un_codigo_con_otro_formato_422"
  Passed Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio [6 s]
rc=0
$ dotnet test EJ-N5.9.Aceptacion.Tests --filter "Caso=TC-203"
  Failed TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado [2 s]
  Error Message:
     Assert.That(detalle, Does.Contain("RN, RH o RI"))
  Expected: String containing "RN, RH o RI"
  But was:  "El código de tramo «RX12» no tiene el formato esperado: cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020)."

rc=1
(vuelta al original: Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/CodigoDeTramo.cs)

################ D2. TC-205: el destino igual al origen deja de rechazarse  [2026-12-10T09:17:07Z]
--- /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Tramo.cs
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Tramo.cs
@@ -77,7 +77,7 @@
         RevisarPrecision(progresivaOrigenKm, "de origen", nameof(ProgresivaOrigenKm));
         RevisarPrecision(progresivaDestinoKm, "de destino", nameof(ProgresivaDestinoKm));
 
-        if (progresivaDestinoKm <= progresivaOrigenKm)
+        if (progresivaDestinoKm < progresivaOrigenKm)
             throw new DomainException(
                 "La progresiva de destino tiene que ser mayor que la de origen.", nameof(ProgresivaDestinoKm));
     }
$ dotnet test EJ-N4.11.Tramos.Domain.Tests --filter "Name~Crear_con_el_destino_antes_del_origen_se_rechaza"
  Passed Crear_con_el_destino_antes_del_origen_se_rechaza(20.0d,12.5d) [35 ms]
  Failed Crear_con_el_destino_antes_del_origen_se_rechaza(10.0d,10.0d) [17 ms]
  Error Message:
     Assert.That(caughtException, expression)
  Expected: <Tramos.Domain.DomainException>
  But was:  null

rc=1
(vuelta al original: Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Domain/Tramo.cs)

################ D3. TC-206: la progresiva de destino deja de ser obligatoria en el pedido  [2026-12-10T09:17:11Z]
--- /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs
@@ -15,4 +15,4 @@
     string? Codigo,
     [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
     [Required] decimal? ProgresivaOrigenKm,
-    [Required] decimal? ProgresivaDestinoKm);
+    decimal? ProgresivaDestinoKm);
$ dotnet test EJ-N4.11.Tramos.WebAPI.Tests --filter "Name~Falta_un_dato_400"
  Failed Falta_un_dato_400_sin_llegar_a_la_accion [4 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

rc=1
$ dotnet test EJ-N5.9.Aceptacion.Tests --filter "Criterio=HC-2.5"
  Failed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [4 s]
  Error Message:
     TC-206
Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [2 s]
rc=1
(vuelta al original: Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs)

################ D4. TC-207: la superficie deja de estar limitada al catálogo en el pedido  [2026-12-10T09:17:34Z]
--- /repo/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs
+++ /tmp/w/Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs
@@ -13,6 +13,6 @@
 /// </summary>
 public record AltaDeTramoRequest(
     string? Codigo,
-    [Required, AllowedValues("Pavimentada", "NoPavimentada")] string? Superficie,
+    [Required] string? Superficie,
     [Required] decimal? ProgresivaOrigenKm,
     [Required] decimal? ProgresivaDestinoKm);
$ dotnet test EJ-N4.11.Tramos.WebAPI.Tests --filter "Name~Una_superficie_fuera_del_catalogo_400"
  Failed Una_superficie_fuera_del_catalogo_400("Ripio") [4 s]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

  Failed Una_superficie_fuera_del_catalogo_400("pavimentada") [231 ms]
  Error Message:
     Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

rc=1
$ dotnet test EJ-N5.9.Aceptacion.Tests --filter "Criterio=HC-2.5"
  Passed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-206","{\"codigo\":\"RN99990040\",\"superficie\":\"Pavimentada\",\"progresivaOrigenKm\":20}") [6 s]
  Failed Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada("TC-207","{\"codigo\":\"RN99990040\",\"superficie\":\"Ripio\",\"progresivaOrigenKm\":20,\"progresivaDestinoKm\":31.5}") [15 s]
  Error Message:
     TC-207
Assert.That(estado, Is.EqualTo(HttpStatusCode.BadRequest))
  Expected: BadRequest
  But was:  InternalServerError

rc=1
(vuelta al original: Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo/src/EJ-N4.11.Tramos.Contracts/AltaDeTramoRequest.cs)

################ 5. Estado final: la copia, igual al repo  [2026-12-10T09:18:13Z]
sin diferencias en Ejemplos/01-Clean/EJ-N4.11-Alta-Bacheo

################ fin  [2026-12-10T09:18:13Z]
################ docker compose down -v  [2026-12-10T09:18:56Z]
 Container <proyecto>-db-1 Stopping 
 Container <proyecto>-db-1 Stopped 
 Container <proyecto>-db-1 Removing 
 Container <proyecto>-db-1 Removed 
 Volume <proyecto>_base Removing 
 Network <proyecto>_default Removing 
 Volume <proyecto>_base Removed 
 Network <proyecto>_default Removed 
rc=0
```
