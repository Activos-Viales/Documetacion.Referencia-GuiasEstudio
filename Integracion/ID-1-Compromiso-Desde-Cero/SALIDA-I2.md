# ID-1 · I2, la porción A: el tramo con su superficie — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

La salida de I1, el esqueleto, es `SALIDA-I1.md` en esta carpeta, y `SALIDA.md` en la etiqueta `id1-i1`.

## 1. Qué se corrió

- **Fecha:** 2026-12-09 (hora de Argentina). Compilar y probar, de 16:03 a 16:05; el sistema, de 16:16 a 16:22. En un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Código:** el ABM de tramos de la guía 1 (EJ-N4.20, `Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`), tomado por su ruta, sin copiarlo, con la solución `ID-1-Compromiso-Desde-Cero.slnx` de esta carpeta: las cinco capas, la biblioteca de componentes, el panel y cinco proyectos de pruebas.
- **Compilar y probar:** `pruebas/compilar.sh`, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura y el usuario del equipo (`--user`), no `root`.
- **El sistema:** `compose.yaml` tal cual, con las imágenes construidas por los Dockerfile de `imagenes/` y etiquetadas `i2` (`ETIQUETA_ID1=i2`). La base nació con las cuentas (`db/20-cuentas.sh`), el esquema de las migraciones (`db/30-esquema.sh` y `db/esquema.sql`) y el conjunto de datos de ejemplo, que es el `sembrar.sql` de EJ-N4.20: 2 zonas, 3 rutas, los 2 tramos del caso, 21 tramos de RN9998 para que la lista tenga tres páginas, y un bacheo. Todo ILUSTRATIVO.
- **Las claves** se generaron al azar para esta corrida, en un archivo fuera del clon, y no aparecen en esta salida: en las órdenes, el archivo se nombra como en `.env.example` (`../../../viales.env`). La API y el panel se publicaron en los puertos 18482 y 18483, por variable.
- **Lo único que se sumó a Compose:** un archivo `-f` más, fuera del repositorio, con límites de CPU y memoria y etiquetas del equipo donde corrió. No cambia ningún servicio.
- **Desde cero:** antes de empezar no había contenedores ni volumen `guias-id1*`; las imágenes se construyeron con `--no-cache`; al terminar, `down -v` dejó todo como al principio.
- **El orden:** primero la API (secciones 1 a 5 de `probar.sh`) y después la pantalla (6 y 7).
- **Una corrida anterior.** La primera vez, `probar.sh` dio 32 comprobaciones bien y 2 mal, y las dos eran errores de `probar.sh`, no del sistema: buscaba «ya existe» en minúscula (la API dice «Ya existe un tramo con el código RN99990040.») y buscaba `RN99990040` en la página 1 de la lista, que está ordenada por código y lo muestra en la 3. Se corrigió `probar.sh` y se volvió a correr todo desde cero: esta es esa segunda corrida.

## 2. Resultado, paso por paso

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | La solución compila | `Build succeeded`, 0 avisos, 0 errores |
| 1 | Las pruebas que no piden base ni API | 138 en verde: Domain 50, Application 15, Infrastructure 17, Panel 54, WebAPI 2 |
| 1 | El panel referencia sólo Contracts y la biblioteca de componentes | `dotnet list … reference`: `EJ-N4.20.Tramos.Contracts` y `EJ-N4.20.Componentes` |
| 3 | Antes: nada de `guias-id1` | 0 contenedores, 0 volúmenes |
| 4 | Las imágenes se construyen con el código de EJ-N4.20 | `restore` y `publish` de `EJ-N4.20.Tramos.WebAPI` y `EJ-N4.20.Tramos.Panel`; `tramos-api:i2` y `tramos-panel:i2` |
| 5 | `up -d --wait` desde cero | crea red y volumen; la API arranca cuando la base está `healthy` |
| 6 | La base nació una sola vez, con el volumen vacío | `10_postgis.sh`, `20-cuentas.sh` (2 roles), `30-esquema.sh` (tablas y 2 `GRANT`) y `50-datos.sql` (2 zonas, 3 rutas, 2 + 21 tramos, 1 bacheo) |
| 7 · HC-1 | Las rutas de la zona 1 | en la base, `RN9998` y `RN9999`, sin `RH0001`. La API no publica zonas ni rutas: `GET /api/rutas` y `POST /api/zonas` → 404; siguen 2 zonas |
| 7 · HC-2 | El alta de `RN99990040`, pavimentado, de 20 a 31,5 km | 201 con `Location`; la consulta lo trae |
| 7 · HC-2 | Los rechazos del alta | código repetido → 422 «Ya existe un tramo con el código RN99990040.»; `RX12` → 422 con el formato esperado; destino igual al origen → 422; sin superficie → 400; superficie `Ripio` → 400; ruta `RN1234` → 422 «La ruta RN1234 no existe.» |
| 7 · HC-2 | Los rechazos no guardan nada | 23 tramos antes, 24 después: sólo el alta buena |
| 7 · HC-3 | `RN99990020` por su Id | 200: id, código, superficie como palabra y las dos progresivas, nada más |
| 7 · HC-3 | Un Id que no existe | 404 |
| 7 · HC-3 | Los tramos de `RN9999` | `RN99990020`, `RN99990030` y el nuevo `RN99990040`; ninguno de `RN9998` |
| 7 · HC-4 | `RN99990030` a pavimentada | 204; la consulta muestra `Pavimentada` |
| 7 · HC-4 | Un destino menor que el origen | 422; el tramo queda como estaba (pavimentado, de 12,5 a 20 km) |
| 7 | La cuenta de la API | `tramos_app` puede `INSERT` y `UPDATE` en `Tramos`, y no `DELETE` |
| 7 | La pantalla lee de la API | `/tramos`: «24 tramos · página 1 de 3»; en la página 3, `RN99990040`; el detalle de `RN99990030` dice «Pavimentada», el cambio hecho por la API |
| 7 | Zonas en el panel | «2 zonas · datos de ejemplo»: el panel las trae escritas, no las lee de la API |
| 7 | Sin la API, el panel no lee | con la API detenida, «No se pudo leer el tramo: el servidor no respondió.» y «No se pudo leer la lista de tramos…»; con la API de vuelta, lee otra vez |
| 7 | La cuenta | 34 comprobaciones bien, 0 mal |
| 8 | Las pruebas de integración contra PostgreSQL con PostGIS | 53 en verde: Infrastructure 22, WebAPI 31 (cada una en su propia base de pruebas, en el mismo servidor) |
| 9 | Fallas en la API | 0 líneas con `fail` o `exception` en el registro de la API |
| 10 | Las claves no están en las imágenes | cada clave aparece 0 veces en la configuración y el historial de `tramos-api:i2` y `tramos-panel:i2` |
| 12 | Al terminar | `down -v`: 0 contenedores y 0 volúmenes `guias-id1` |

## 3. Lo que esta corrida no prueba

- **HC-1 por la API.** La API de este incremento no publica la consulta de zonas y rutas. Lo que se comprueba es que los datos están en la base y que la API no publica su alta ni su cambio (404). El panel muestra zonas y rutas como «datos de ejemplo» propios.
- **El ingreso.** La API y el panel no piden cuenta: no hay niveles ni 401 ni 403.
- **Fecha y autor** de cada escritura: todavía no se guardan.
- **Las escrituras desde la pantalla.** `curl` ve el HTML que manda el panel, pero no maneja sus formularios interactivos. El alta y la modificación desde el panel están probadas en las 54 pruebas del panel, contra una API falsa (paso 1). Contra la API de verdad, en la salida de EJ-N4.20, no en esta.
- **La baja.** EJ-N4.20 trae la baja (`DELETE /api/tramos/{id}`) y su botón en el panel, pero en este sistema la cuenta `tramos_app` no puede borrar (paso 7). Qué responde la API a esa baja no se corrió: SIN VERIFICAR.
- **Otra computadora:** la corrida es en un solo equipo.
- **El navegador:** no se abrió ninguno. Lo que se mira del panel es el HTML que manda.

La respuesta `Healthy` que Compose da para la API y el panel en el paso 5 no viene de una prueba: esos servicios no tienen `healthcheck`. Por eso `probar.sh` espera a que `/capas` conteste.

## 4. Salida completa

### 1. compilar y correr las pruebas que no piden base ni API · 16:03

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
$ dotnet --version
10.0.403
$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Project(s)
----------
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/EJ-N4.20.Tramos.Application.Tests.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/EJ-N4.20.Tramos.Domain.Tests.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj
../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/EJ-N4.20.Tramos.WebAPI.Tests.csproj
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:22.92
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build --filter "Category!=Base&Category!=Api"
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    50, Skipped:     0, Total:    50, Duration: 81 ms - Tramos.Domain.Tests.dll (net10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)

Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 92 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17, Duration: 1 s - Tramos.Infrastructure.Tests.dll (net10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    54, Skipped:     0, Total:    54, Duration: 3 s - Tramos.Panel.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 650 ms - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet list ../../Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj
../EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj
```

### 2. el motor · 16:16:10

```text
Docker Engine 29.10.1
Docker Compose version v5.8.1
```

### 3. antes: contenedores y volumen de guias-id1 · 16:16:10

```text
$ docker ps -a --filter name=guias-id1 --format "{{.Names}}" | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0
```

### 4. las imágenes de la API y del panel · 16:16:10

```text
$ docker compose build --no-cache
 Image tramos-api:i2 Building 
 Image tramos-panel:i2 Building 
#1 [internal] load local bake definitions
#1 reading from stdin 1.42kB done
#1 DONE 0.0s

#2 [panel internal] load build definition from Dockerfile
#2 ...

#3 [api internal] load build definition from Dockerfile
#3 transferring dockerfile: 3.04kB done
#3 DONE 0.2s

#2 [panel internal] load build definition from Dockerfile
#2 transferring dockerfile: 2.34kB done
#2 DONE 0.1s

#4 [api internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#4 DONE 0.1s

#5 [api internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#5 DONE 0.1s

#6 [panel internal] load build context
#6 DONE 0.0s

#7 [api internal] load build context
#7 DONE 0.0s

#8 [panel stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#8 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 0.0s done
#8 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 0.0s done
#8 DONE 0.1s

#9 [api stage-1 2/3] WORKDIR /app
#9 CACHED

#10 [api build  1/11] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#10 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 0.0s done
#10 DONE 0.1s

#11 [panel build  2/11] WORKDIR /src
#11 CACHED

#6 [panel internal] load build context
#6 transferring context: 6.97kB done
#6 DONE 0.0s

#7 [api internal] load build context
#7 transferring context: 7.95kB done
#7 DONE 0.0s

#12 [api build  3/11] COPY global.json Directory.Packages.props ./
#12 DONE 10.3s

#13 [api build  3/11] COPY global.json Directory.Packages.props ./
#13 CACHED

#14 [api build  4/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/
#14 ...

#15 [panel build  4/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#15 DONE 1.9s

#14 [api build  4/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/
#14 DONE 3.2s

#16 [panel build  5/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj           Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/
#16 ...

#17 [api build  5/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/
#17 DONE 5.0s

#16 [panel build  5/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj           Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/
#16 DONE 6.1s

#18 [panel build  6/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj         Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/
#18 ...

#19 [api build  6/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/
#19 DONE 6.1s

#18 [panel build  6/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj         Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/
#18 ...

#20 [api build  7/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#20 ...

#18 [panel build  6/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj         Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/
#18 DONE 6.7s

#21 [panel build  7/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj
#21 5.404   Determining projects to restore...
#21 10.10   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 75 ms).
#21 10.10   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 72 ms).
#21 10.10   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj (in 84 ms).
#21 ...

#20 [api build  7/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#20 DONE 14.8s

#21 [panel build  7/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj
#21 ...

#22 [api build  8/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/
#22 ...

#21 [panel build  7/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj
#21 DONE 15.1s

#23 [panel build  8/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#23 ...

#22 [api build  8/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/
#22 DONE 4.4s

#23 [panel build  8/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#23 ...

#24 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#24 ...

#23 [panel build  8/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/
#23 DONE 10.3s

#25 [panel build  9/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/      Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/
#25 DONE 3.7s

#24 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#24 7.944   Determining projects to restore...
#24 9.034   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj (in 74 ms).
#24 9.034   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 69 ms).
#24 9.034   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj (in 69 ms).
#24 ...

#26 [panel build 10/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/     Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/
#26 DONE 4.1s

#24 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#24 ...

#27 [panel build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj -c Release -o /app --no-restore
#27 ...

#24 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#24 15.34   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj (in 6.43 sec).
#24 18.74   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj (in 9.81 sec).
#24 ...

#27 [panel build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj -c Release -o /app --no-restore
#27 11.27   EJ-N4.20.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#27 ...

#24 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#24 DONE 27.8s

#28 [api build 10/11] COPY Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/ Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/
#28 DONE 2.6s

#27 [panel build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj -c Release -o /app --no-restore
#27 14.99   EJ-N4.20.Componentes -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Release/net10.0/Componentes.dll
#27 18.06   EJ-N4.20.Tramos.Panel -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#27 18.38   EJ-N4.20.Tramos.Panel -> /app/
#27 DONE 19.8s

#29 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#29 4.911   EJ-N4.20.Tramos.Domain -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#29 ...

#30 [panel stage-1 3/3] COPY --from=build /app .
#30 DONE 1.3s

#29 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#29 4.911   EJ-N4.20.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#29 ...

#31 [panel] exporting to image
#31 exporting layers
#31 exporting layers 1.9s done
#31 exporting manifest sha256:1fdacedc04d439fa70f1c3e46c9ae2278b9bd1d3376edb70acd3b8c35d9bb5b9 0.0s done
#31 exporting config sha256:e1db25b310da9fd0bb9abd95fdd027a76fc01ec96346376f6460f730a1d55e7a 0.0s done
#31 exporting attestation manifest sha256:d0837548c052d9551a0cf14e5bcb2cab3f6a01d20275f282745f7c2f289fb4f8 0.0s done
#31 exporting manifest list sha256:e5c427b5b345f531dcbfc23081d8ad35e402adc4918cd97513949d2fc2c229f4
#31 exporting manifest list sha256:e5c427b5b345f531dcbfc23081d8ad35e402adc4918cd97513949d2fc2c229f4 0.5s done
#31 naming to docker.io/library/tramos-panel:i2
#31 naming to docker.io/library/tramos-panel:i2 done
#31 unpacking to docker.io/library/tramos-panel:i2 0.1s done
#31 DONE 2.6s

#29 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#29 5.537   EJ-N4.20.Tramos.Application -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#29 6.941   EJ-N4.20.Tramos.Infrastructure -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#29 12.64   EJ-N4.20.Tramos.WebAPI -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/bin/Release/net10.0/Tramos.WebAPI.dll
#29 13.96   EJ-N4.20.Tramos.WebAPI -> /app/
#29 ...

#32 [panel] resolving provenance for metadata file
#32 DONE 0.0s

#29 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#29 DONE 29.8s

#33 [api stage-1 3/3] COPY --from=build /app .
#33 DONE 6.9s

#34 [api] exporting to image
#34 exporting layers
#34 exporting layers 2.3s done
#34 exporting manifest sha256:662eadc077da3bdece9c9aef2dd8e265ffccb729dcfb868cb15d10d0dff6cee3
#34 exporting manifest sha256:662eadc077da3bdece9c9aef2dd8e265ffccb729dcfb868cb15d10d0dff6cee3 0.6s done
#34 exporting config sha256:f93bcba541e37aca4b056e85a2c971822a41e37ce5debafa0846a287ed7b455d
#34 exporting config sha256:f93bcba541e37aca4b056e85a2c971822a41e37ce5debafa0846a287ed7b455d 0.0s done
#34 exporting attestation manifest sha256:c8595b4748626b85964791e3c17e9c1f5fc9dd863305cd136cb574a20729fcec 0.0s done
#34 exporting manifest list sha256:cbe7568a2e8b95e88a214885ff0e7f10d7cb8f45c131535c16093b3a50e64ea3 0.0s done
#34 naming to docker.io/library/tramos-api:i2 0.0s done
#34 unpacking to docker.io/library/tramos-api:i2
#34 unpacking to docker.io/library/tramos-api:i2 0.1s done
#34 DONE 3.1s

#35 [api] resolving provenance for metadata file
#35 DONE 0.0s
 Image tramos-api:i2 Built 
 Image tramos-panel:i2 Built 
rc=0
```

### 5. el sistema desde cero · 16:18:07

```text
$ docker compose up -d --wait
 Network guias-id1_default Creating 
 Volume guias-id1_datos Creating 
 Volume guias-id1_datos Created 
 Network guias-id1_default Created 
 Container guias-id1-db-1 Creating 
 Container guias-id1-db-1 Created 
 Container guias-id1-api-1 Creating 
 Container guias-id1-api-1 Created 
 Container guias-id1-panel-1 Creating 
 Container guias-id1-panel-1 Created 
 Container guias-id1-db-1 Starting 
 Container guias-id1-db-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Starting 
 Container guias-id1-api-1 Started 
 Container guias-id1-panel-1 Starting 
 Container guias-id1-panel-1 Started 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-api-1 Waiting 
 Container guias-id1-panel-1 Waiting 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-db-1 Healthy 
rc=0
$ docker compose ps
SERVICE   IMAGE                    STATUS
api       tramos-api:i2            Up 5 seconds
db        postgis/postgis:18-3.7   Up 43 seconds (healthy)
panel     tramos-panel:i2          Up 1 second
```

### 6. la base nació con las cuentas, el esquema y los datos · 16:19:10

```text
$ docker compose logs db  (los guiones de inicio y lo que respondieron)
CREATE DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
CREATE DATABASE
CREATE EXTENSION
CREATE EXTENSION
DO
CREATE EXTENSION
CREATE EXTENSION
DO
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
CREATE ROLE
CREATE ROLE
ALTER DATABASE
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
SET
CREATE TABLE
DO
DO
DO
DO
DO
DO
DO
DO
COMMIT
DO
DO
DO
COMMIT
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
BEGIN
INSERT 0 2
INSERT 0 3
INSERT 0 2
INSERT 0 1
INSERT 0 21
COMMIT
```

### 7. las pruebas del sistema · 16:19:10

```text
$ bash pruebas/probar.sh 18482 18483 ../../../viales.env
$ curl http://127.0.0.1:18482/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

=== 1. HC-1 · zonas y rutas

$ psql -U tramos_app -d tramos -A -t -c 'select "Codigo" from "Rutas" where "ZonaId" = 1 order by 1'
RN9998
RN9999
  bien: las rutas de la zona 1 son RN9998 y RN9999, sin RH0001 (en la base)

$ curl http://127.0.0.1:18482/api/rutas
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-bd617eff450ff1c25d60af11b5398fb1-dbeb30887c6ed4bc-00"}
HTTP 404
  bien: la API no publica la consulta de rutas en este incremento (404)

$ curl -X POST http://127.0.0.1:18482/api/zonas -H Content-Type: application/json -d {"id":3,"nombre":"Zona Oeste"}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-1e2301f2b7ec40b2fb5579417130729b-7646bde71d6ed3a0-00"}
HTTP 404
  bien: la API no publica el alta de una zona (404)

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Zonas"'
2
  bien: siguen siendo 2 zonas

=== 2. HC-2 · el alta de un tramo con su superficie

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
23

$ curl -i -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Wed, 09 Dec 2026 19:19:18 GMT
Server: Kestrel
Location: http://127.0.0.1:18482/api/tramos/5562c1b6-e6d2-4c2f-a0a6-1237e788f06b


HTTP 201
  bien: el alta de RN99990040 responde 201
  bien: y trae la ubicación del tramo nuevo

$ curl http://127.0.0.1:18482/api/tramos/5562c1b6-e6d2-4c2f-a0a6-1237e788f06b
{"id":"5562c1b6-e6d2-4c2f-a0a6-1237e788f06b","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}
HTTP 200
  bien: el tramo nuevo se puede consultar

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-3cc35457da9defc1ddceb522ce64378e-b7cea7d99dbfe799-00","dato":"codigo"}
HTTP 422
  bien: el mismo código otra vez: 422
  bien: y dice que el código ya existe

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RX12","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"El código de tramo «RX12» no tiene el formato esperado: RN, RH o RI, cuatro dígitos de ruta y cuatro de orden (por ejemplo, RN99990020).","traceId":"00-46bf8c19a4cb36d7a12c26ad10d995f0-cf4e2e3fa9f874be-00","dato":"codigo"}
HTTP 422
  bien: un código fuera de formato: 422
  bien: y dice cuál es el formato esperado

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":31.5,"progresivaDestinoKm":31.5}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-fbfbbb2bd557e4f430e7070c55a9e813-001ac92ed7b6377e-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: destino igual al origen: 422

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field is required.","The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-06da1cb8a01025d7918327cd6b4c86bb-9a1af1634e45a11f-00"}
HTTP 400
  bien: sin superficie: 400

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Ripio","progresivaOrigenKm":31.5,"progresivaDestinoKm":40}
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Superficie":["The Superficie field does not equal any of the values specified in AllowedValuesAttribute."]},"traceId":"00-338a893283ff75f166f212fe4e577e26-ceda1ba9e48c62da-00"}
HTTP 400
  bien: una superficie que no está en el catálogo: 400

$ curl -X POST http://127.0.0.1:18482/api/tramos -H Content-Type: application/json -d {"codigo":"RN12340010","superficie":"Pavimentada","progresivaOrigenKm":0,"progresivaDestinoKm":1}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"La ruta RN1234 no existe.","traceId":"00-09bd5679cd36bf3feb604a199f27d567-f5276244ed3f215f-00","dato":"codigo"}
HTTP 422
  bien: una ruta que no existe: 422, como el código repetido

$ psql -U tramos_app -d tramos -A -t -c 'select count(*) from "Tramos"'
24
  bien: los rechazos no guardaron nada: un tramo más que al principio (23 + 1)

=== 3. HC-3 · un tramo y los tramos de una ruta

$ curl http://127.0.0.1:18482/api/tramos/8f1c2a3e-0000-4000-8000-000000000020
{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500}
HTTP 200
  bien: RN99990020: 200
  bien: con id, código, superficie como palabra y sus dos progresivas, y nada más

$ curl http://127.0.0.1:18482/api/tramos/00000000-0000-4000-8000-000000000001
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-9157b1cba3b9df01b2a535e6aefb6708-e29258c19c470020-00"}
HTTP 404
  bien: un Id que no existe: 404

$ curl http://127.0.0.1:18482/api/tramos?ruta=RN9999
[{"id":"8f1c2a3e-0000-4000-8000-000000000020","codigo":"RN99990020","superficie":"Pavimentada","progresivaOrigenKm":0.000,"progresivaDestinoKm":12.500},{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"NoPavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000},{"id":"5562c1b6-e6d2-4c2f-a0a6-1237e788f06b","codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":31.500}]
HTTP 200
  bien: los tramos de RN9999 traen RN99990020
  bien: y RN99990030
  bien: y ninguno de RN9998

=== 4. HC-4 · modificar un tramo

$ curl -X PUT http://127.0.0.1:18482/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":20}

HTTP 204
  bien: RN99990030 a pavimentada: 204

$ curl http://127.0.0.1:18482/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: la consulta muestra la superficie nueva

$ curl -X PUT http://127.0.0.1:18482/api/tramos/8f1c2a3e-0000-4000-8000-000000000030 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":12.5,"progresivaDestinoKm":10}
{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla de la modificación.","status":422,"detail":"La progresiva de destino tiene que ser mayor que la de origen.","traceId":"00-7ec4f0102b578b2a76afb20cebb687b0-558547978fe9a768-00","dato":"progresivaDestinoKm"}
HTTP 422
  bien: un destino menor que el origen: 422

$ curl http://127.0.0.1:18482/api/tramos/8f1c2a3e-0000-4000-8000-000000000030
{"id":"8f1c2a3e-0000-4000-8000-000000000030","codigo":"RN99990030","superficie":"Pavimentada","progresivaOrigenKm":12.500,"progresivaDestinoKm":20.000}
HTTP 200
  bien: y el tramo quedó como estaba

=== 5. La cuenta de la API en la base

$ psql -U tramos_app -d tramos -A -t -c 'select has_table_privilege('tramos_app', '"Tramos"', 'INSERT'), has_table_privilege('tramos_app', '"Tramos"', 'UPDATE'), has_table_privilege('tramos_app', '"Tramos"', 'DELETE')'
t|t|f
  bien: tramos_app da de alta y modifica tramos, y no borra

=== 6. La pantalla, que lee de la API

$ curl -s http://127.0.0.1:18483/tramos
HTTP 200
24 tramos · página 1 de 3
  bien: la lista del panel cuenta el tramo nuevo: 24 tramos, en 3 páginas

$ curl -s 'http://127.0.0.1:18483/tramos?page=3&size=10&orden=codigo'
HTTP 200
24 tramos · página 3 de 3
RN99990020
RN99990030
RN99990040
  bien: la página 3 muestra RN99990040

$ curl -s http://127.0.0.1:18483/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: el detalle de RN99990030 muestra la superficie que se cambió por la API

$ curl -s http://127.0.0.1:18483/zonas
HTTP 200
2 zonas · <span class="badge">datos de ejemplo
  bien: las zonas del panel son datos de ejemplo del propio panel, no de la API

=== 7. Sin la API, el panel no lee

$ docker compose stop api
 Container guias-id1-api-1 Stopping 
 Container guias-id1-api-1 Stopped 

$ curl -s http://127.0.0.1:18483/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
No se pudo leer el tramo: el servidor no respondió.
  bien: con la API detenida, el detalle dice que no pudo leer el tramo

$ curl -s http://127.0.0.1:18483/tramos
HTTP 200
No se pudo leer la lista de tramos: el servidor no respondió. 
  bien: y la lista, tampoco

$ docker compose start api
 Container guias-id1-db-1 Waiting 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-api-1 Starting 
 Container guias-id1-api-1 Started 
la API volvió a contestar al intento 2

$ curl -s http://127.0.0.1:18483/tramos/8f1c2a3e-0000-4000-8000-000000000030
HTTP 200
Superficie</div><div class="field__value">Pavimentada
  bien: con la API de vuelta, el panel lee otra vez

comprobaciones: 34 bien, 0 mal
rc=0
```

### 8. las pruebas de integración contra PostGIS · 16:20:25

```text
$ docker compose -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
 Container guias-id1-db-1 Running 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-db-1 Healthy 
 Container guias-id1-integracion-run-a57baaa522b4 Creating 
 Container guias-id1-integracion-run-a57baaa522b4 Created 
$ dotnet test EJ-N4.20-ABM-Tramos.slnx --filter Category=Base
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/EJ-N4.20.Tramos.WebAPI.Tests.csproj (in 12.92 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/EJ-N4.20.Tramos.Panel.Tests.csproj (in 13.16 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/EJ-N4.20.Tramos.Infrastructure.Tests.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/EJ-N4.20.Tramos.Domain.Tests.csproj (in 3 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/EJ-N4.20.Tramos.Application.Tests.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj (in 12.18 sec).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/EJ-N4.20.Tramos.Panel.csproj (in 266 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/EJ-N4.20.Tramos.Infrastructure.csproj (in 4 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/EJ-N4.20.Tramos.Domain.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 1 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/EJ-N4.20.Tramos.Application.csproj (in 2 ms).
  Restored /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 2 ms).
  EJ-N4.20.Tramos.Domain -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Domain/bin/Debug/net10.0/Tramos.Domain.dll
  EJ-N4.20.Tramos.Application -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Application/bin/Debug/net10.0/Tramos.Application.dll
  EJ-N4.20.Tramos.Application.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll

  EJ-N4.20.Tramos.Domain.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll

  EJ-N4.20.Tramos.Infrastructure -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Infrastructure/bin/Debug/net10.0/Tramos.Infrastructure.dll
  EJ-N4.20.Tramos.Infrastructure.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 23 s - Tramos.Infrastructure.Tests.dll (net10.0)
  EJ-N4.20.Tramos.Contracts -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Debug/net10.0/Tramos.Contracts.dll
  EJ-N4.20.Componentes -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Debug/net10.0/Componentes.dll
  EJ-N4.20.Tramos.Panel -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Panel/bin/Debug/net10.0/Tramos.Panel.dll
  EJ-N4.20.Tramos.Panel.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
No test matches the given testcase filter `Category=Base` in /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.Panel.Tests/bin/Debug/net10.0/Tramos.Panel.Tests.dll

  EJ-N4.20.Tramos.WebAPI -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/bin/Debug/net10.0/Tramos.WebAPI.dll
  EJ-N4.20.Tramos.WebAPI.Tests -> /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/tests/EJ-N4.20.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    31, Skipped:     0, Total:    31, Duration: 22 s - Tramos.WebAPI.Tests.dll (net10.0)
rc=0
```

### 9. los pedidos de la API: errores · 16:22:30

```text
$ docker compose logs api | grep -ci -E "fail|exception"
0
```

### 10. las claves no están en las imágenes · 16:22:30

```text
POSTGRES_PASSWORD en tramos-api:i2: 0 veces
POSTGRES_PASSWORD en tramos-panel:i2: 0 veces
TRAMOS_DUENIO_CLAVE en tramos-api:i2: 0 veces
TRAMOS_DUENIO_CLAVE en tramos-panel:i2: 0 veces
TRAMOS_APP_CLAVE en tramos-api:i2: 0 veces
TRAMOS_APP_CLAVE en tramos-panel:i2: 0 veces
```

### 11. las imágenes usadas · 16:22:30

```text
tramos-api:i2 sha256:cbe7568a2e8b95e88a214885ff0e7f10d7cb8f45c131535c16093b3a50e64ea3 cbe7568a2e8b
tramos-panel:i2 sha256:e5c427b5b345f531dcbfc23081d8ad35e402adc4918cd97513949d2fc2c229f4 e5c427b5b345
postgis/postgis:18-3.7 sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269 d15ce4957381
mcr.microsoft.com/dotnet/sdk:10.0.403 sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 212fe4cb7462
mcr.microsoft.com/dotnet/aspnet:10.0.14 sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 1a48394b6f29
```

### 12. al terminar · 16:22:30

```text
$ docker compose down -v
 Container guias-id1-panel-1 Stopping 
 Container guias-id1-panel-1 Stopped 
 Container guias-id1-panel-1 Removing 
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Stopping 
 Container guias-id1-api-1 Stopped 
 Container guias-id1-api-1 Removing 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Stopping 
 Container guias-id1-db-1 Stopped 
 Container guias-id1-db-1 Removing 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removing 
 Network guias-id1_default Removing 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
$ docker ps -a --filter name=guias-id1 --format "{{.Names}}" | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0
```

## 5. Cómo se reproduce

Desde la raíz del clon, compilar y correr las pruebas que no piden base ni API:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Desde `Integracion/ID-1-Compromiso-Desde-Cero`, el sistema (con las claves en `../../../viales.env`, copia de `.env.example`, y `UID_GID` con el valor de `$(id -u):$(id -g)` si no es `1000:1000`):

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/integracion.yaml run --rm integracion
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
```

`probar.sh` escribe en la base (da de alta `RN99990040` y cambia `RN99990030`): para repetirlo, `down -v` y otra vez `up`.
