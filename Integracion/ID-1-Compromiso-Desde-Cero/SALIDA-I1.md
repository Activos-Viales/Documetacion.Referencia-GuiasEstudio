# ID-1 · I1, el esqueleto de punta a punta — salida

## Índice

1. [Qué se corrió](#1-qué-se-corrió)
2. [Resultado, paso por paso](#2-resultado-paso-por-paso)
3. [Lo que esta corrida no prueba](#3-lo-que-esta-corrida-no-prueba)
4. [Salida completa](#4-salida-completa)
5. [Cómo se reproduce](#5-cómo-se-reproduce)

## 1. Qué se corrió

- **Fecha:** 2026-12-09, de 15:33 a 15:37 (hora de Argentina), en un equipo Linux con Docker Engine 29.10.1 y Docker Compose v5.8.1.
- **Código:** el esqueleto de la guía 1 (EJ-N1.11, `Ejemplos/01-Clean/EJ-N1.11-Esqueleto/`), tomado por su ruta, sin copiarlo, con la solución `ID-1-Compromiso-Desde-Cero.slnx` de esta carpeta.
- **Compilar y probar:** `pruebas/compilar.sh`, dentro de `mcr.microsoft.com/dotnet/sdk:10.0.403`, con el repositorio de sólo lectura y el usuario del equipo (`--user`), no `root`.
- **El sistema:** `compose.yaml` tal cual, con las imágenes construidas por los Dockerfile de EJ-N6.10 con `EJ` y `PREFIJO` del esqueleto, y etiquetadas `i1` (`ETIQUETA_ID1=i1`). Las claves se generaron al azar para esta corrida, en un archivo fuera del clon, y no aparecen en esta salida. La API y el panel se publicaron en los puertos 18480 y 18481, por variable.
- **Lo único que se sumó a Compose:** un segundo archivo `-f`, fuera del repositorio, con límites de CPU y memoria para el equipo donde corrió. No cambia ningún servicio.
- **Desde cero:** antes de empezar no había contenedores ni volumen `guias-id1*`; las imágenes se construyeron con `--no-cache`; al terminar, `down -v` dejó todo como al principio.

## 2. Resultado, paso por paso

| Paso | Qué se mira | Resultado |
| --- | --- | --- |
| 1 | La solución compila: 6 proyectos y 4 de pruebas | `Build succeeded`, 0 avisos, 0 errores |
| 1 | Las pruebas de la regla de dependencia y la superficie | 5 pruebas en verde (Domain 1, Application 1, Infrastructure 1, WebAPI 2) |
| 1 | El panel sólo referencia Contracts | `dotnet list … reference`: una sola, `EJ-N1.11.Tramos.Contracts` |
| 2 | Antes: nada de `guias-id1` | 0 contenedores, 0 volúmenes |
| 3 | Las imágenes se construyen con el código del esqueleto | `restore` y `publish` sobre `EJ-N1.11.Tramos.WebAPI` y `EJ-N1.11.Tramos.Panel`; `tramos-api:i1` y `tramos-panel:i1` |
| 4 | `up -d --wait` desde cero | crea red y volumen, los tres servicios arriba; la base `healthy` |
| 5 | La API responde | `GET /capas` → 200, `["Domain","Application","Infrastructure","Contracts"]` |
| 5 | El panel es otra aplicación | `GET /` en el puerto del panel → 200, `<title>Home</title>` |
| 5 | La base: PostGIS y la cuenta de la aplicación | `tramos_app` entra con su clave; `postgis_lib_version()` = 3.7.0 |
| 5 | Las dos cuentas | la base es de `tramos_duenio`; `tramos_app` no puede crear tablas: `permission denied for schema public` (falla esperada) |
| 6 | La base nació con las cuentas | el registro muestra `10_postgis.sh` y `20-cuentas.sh`, una sola vez, con el volumen vacío |
| 7 | Las claves no están en las imágenes | `Config.Env` de las dos imágenes y del contenedor de la API sin claves; cada clave aparece 0 veces en el historial de las imágenes |
| 9 | Al terminar | `down -v`: 0 contenedores y 0 volúmenes `guias-id1` |

## 3. Lo que esta corrida no prueba

Son las diferencias del esqueleto con lo que llega en los incrementos siguientes; no se probaron porque no están:

- no hay entidad de ejemplo ni tablas: la base sólo tiene sus cuentas y PostGIS;
- la API no usa la base: no recibe cadena de conexión y no espera a la base (`depends_on`);
- no hay ingreso: el panel y la API no piden cuenta;
- el panel no llama a la API: no tiene `HttpClient`, y su página es la de la plantilla de Blazor.

La respuesta `Healthy` que Compose da para la API y el panel en el paso 4 no viene de una prueba: esos servicios no tienen `healthcheck`. Por eso `probar.sh` espera a que `/capas` conteste.

## 4. Salida completa

### 1. compilar y probar la solución · 15:33

```text
$ docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
    bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

```text
$ dotnet --version
10.0.403
$ dotnet sln ID-1-Compromiso-Desde-Cero.slnx list
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
Project(s)
----------
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/EJ-N1.11.Tramos.Application.Tests.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/EJ-N1.11.Tramos.Domain.Tests.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/EJ-N1.11.Tramos.Infrastructure.Tests.csproj
../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/EJ-N1.11.Tramos.WebAPI.Tests.csproj
$ dotnet build ID-1-Compromiso-Desde-Cero.slnx

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:21.97
$ dotnet test ID-1-Compromiso-Desde-Cero.slnx --no-build
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Application.Tests/bin/Debug/net10.0/Tramos.Application.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Domain.Tests/bin/Debug/net10.0/Tramos.Domain.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 4 ms - Tramos.Domain.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 61 ms - Tramos.Application.Tests.dll (net10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.Infrastructure.Tests/bin/Debug/net10.0/Tramos.Infrastructure.Tests.dll (.NETCoreApp,Version=v10.0)
Test run for /tmp/repo/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/tests/EJ-N1.11.Tramos.WebAPI.Tests/bin/Debug/net10.0/Tramos.WebAPI.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 3 ms - Tramos.Infrastructure.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2, Duration: 440 ms - Tramos.WebAPI.Tests.dll (net10.0)
$ dotnet list ../../Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel reference
Project reference(s)
--------------------
../EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj
```

### el motor (compose) · 15:34:45

```text
Docker Engine 29.10.1
Docker Compose version v5.8.1
```

### 2. antes: ni contenedores ni volumen de guias-id1 · 15:34:45

```text
$ docker ps -a --filter name=guias-id1 -q | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0
```

### 3. las imágenes de la API y del panel, del esqueleto · 15:34:45

El registro de BuildKit (`--progress plain`), entero; las dos imágenes se construyen a la vez y sus pasos se intercalan.

<details><summary>El registro del build</summary>

```text
$ docker compose build --no-cache
--progress is a global compose flag, better use `docker compose --progress xx build ...
 Image tramos-panel:i1 Building 
 Image tramos-api:i1 Building 
#1 [internal] load local bake definitions
#1 reading from stdin 1.63kB done
#1 DONE 0.0s

#2 [api internal] load build definition from Dockerfile
#2 transferring dockerfile: 3.08kB done
#2 DONE 0.1s

#3 [panel internal] load build definition from Dockerfile
#3 transferring dockerfile: 2.10kB 0.0s done
#3 DONE 0.1s

#4 [panel internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#4 DONE 0.7s

#5 [panel internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#5 DONE 1.0s

#6 [panel internal] load build context
#6 DONE 0.0s

#7 [api internal] load build context
#7 DONE 0.0s

#8 [panel stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#8 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#8 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 2.5s done
#8 DONE 3.1s

#9 [panel build 1/9] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#9 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 2.8s done
#9 DONE 3.1s

#10 [api build 2/9] WORKDIR /src
#10 CACHED

#11 [api stage-1 2/3] WORKDIR /app
#11 CACHED

#6 [panel internal] load build context
#6 transferring context: 19.10kB done
#6 DONE 0.1s

#7 [api internal] load build context
#7 transferring context: 24.86kB 0.1s done
#7 DONE 0.2s

#12 [api build 3/9] COPY global.json Directory.Packages.props ./
#12 DONE 11.0s

#13 [api build  3/11] COPY global.json Directory.Packages.props ./
#13 CACHED

#14 [api build  4/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/
#14 ...

#15 [panel build 4/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/
#15 DONE 4.9s

#14 [api build  4/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/
#14 DONE 4.9s

#16 [api build  5/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/
#16 ...

#17 [panel build 5/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj         Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/
#17 DONE 1.6s

#16 [api build  5/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/
#16 DONE 3.6s

#18 [panel build 6/9] RUN dotnet restore Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
#18 ...

#19 [api build  6/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/
#19 ...

#18 [panel build 6/9] RUN dotnet restore Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
#18 11.77   Determining projects to restore...
#18 12.52   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj (in 84 ms).
#18 12.52   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj (in 95 ms).
#18 ...

#19 [api build  6/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/
#19 DONE 20.7s

#18 [panel build 6/9] RUN dotnet restore Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj
#18 DONE 23.2s

#20 [panel build 7/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/
#20 ...

#21 [api build  7/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/
#21 DONE 9.7s

#20 [panel build 7/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/
#20 ...

#22 [api build  8/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/
#22 ...

#20 [panel build 7/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/
#20 DONE 11.2s

#22 [api build  8/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/
#22 ...

#23 [panel build 8/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/     Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/
#23 ...

#22 [api build  8/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/
#22 DONE 8.7s

#23 [panel build 8/9] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/     Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/
#23 DONE 7.2s

#24 [panel build 9/9] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj -c Release -o /app --no-restore
#24 ...

#25 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
#25 1.057   Determining projects to restore...
#25 2.218   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/EJ-N1.11.Tramos.Infrastructure.csproj (in 89 ms).
#25 2.218   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj (in 89 ms).
#25 2.218   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/EJ-N1.11.Tramos.Domain.csproj (in 79 ms).
#25 2.218   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/EJ-N1.11.Tramos.Contracts.csproj (in 79 ms).
#25 2.261   Restored /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/EJ-N1.11.Tramos.Application.csproj (in 89 ms).
#25 ...

#24 [panel build 9/9] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj -c Release -o /app --no-restore
#24 6.439   EJ-N1.11.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#24 12.79   EJ-N1.11.Tramos.Panel -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#24 14.89   EJ-N1.11.Tramos.Panel -> /app/
#24 ...

#25 [api build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj
#25 DONE 20.1s

#24 [panel build 9/9] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Panel/EJ-N1.11.Tramos.Panel.csproj -c Release -o /app --no-restore
#24 DONE 20.7s

#26 [api build 10/11] COPY Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/ Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/
#26 DONE 5.5s

#27 [panel stage-1 3/3] COPY --from=build /app .
#27 ...

#28 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#28 ...

#27 [panel stage-1 3/3] COPY --from=build /app .
#27 DONE 9.4s

#28 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#28 ...

#29 [panel] exporting to image
#29 exporting layers 0.1s done
#29 exporting manifest sha256:fb8a116d8deec72c6e723bde2bdd1b2a1d5b11c3e54f0e1a176f74d9dfc459e0 0.1s done
#29 exporting config sha256:423f4cec2b8ddde83c892c4f0afcab2975f5c37981ff065668e15ebccb49165a 0.0s done
#29 exporting attestation manifest sha256:14ce95e201cd8fb14d19eee45f16fcef2c0d65f48f980409d85387acac7da574 0.0s done
#29 exporting manifest list sha256:c699ebe2db0950da1a296b060bad4b79e2938a507be499034be12d1a90feb01b 0.0s done
#29 naming to docker.io/library/tramos-panel:i1 done
#29 unpacking to docker.io/library/tramos-panel:i1 0.1s done
#29 DONE 0.4s

#28 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#28 ...

#30 [panel] resolving provenance for metadata file
#30 DONE 0.1s

#28 [api build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/EJ-N1.11.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#28 7.576   EJ-N1.11.Tramos.Domain -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#28 7.578   EJ-N1.11.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#28 7.882   EJ-N1.11.Tramos.Application -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#28 8.148   EJ-N1.11.Tramos.Infrastructure -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#28 8.983   EJ-N1.11.Tramos.WebAPI -> /src/Ejemplos/01-Clean/EJ-N1.11-Esqueleto/src/EJ-N1.11.Tramos.WebAPI/bin/Release/net10.0/Tramos.WebAPI.dll
#28 9.046   EJ-N1.11.Tramos.WebAPI -> /app/
#28 DONE 16.7s

#31 [api stage-1 3/3] COPY --from=build /app .
#31 DONE 3.5s

#32 [api] exporting to image
#32 exporting layers
#32 exporting layers 2.4s done
#32 exporting manifest sha256:4544c6675885613e0242158829177ef56a84f590554fa3370053a85189834e41 0.0s done
#32 exporting config sha256:aa70f57cefb8f462e52b19271702800550ff373de255adabcb7f529f5011e5af 0.0s done
#32 exporting attestation manifest sha256:2ff590d89d36734c515a45c1f65131adfa1a5c84907ddb6226c9cc32d18c7117 0.0s done
#32 exporting manifest list sha256:16455bc2fb42e427070d39c43ca87c6e4e7e1428e1a5d140b7f1c7b63b2c7d3c 0.0s done
#32 naming to docker.io/library/tramos-api:i1 done
#32 unpacking to docker.io/library/tramos-api:i1
#32 unpacking to docker.io/library/tramos-api:i1 0.0s done
#32 DONE 2.5s

#33 [api] resolving provenance for metadata file
#33 DONE 0.0s
 Image tramos-api:i1 Built 
 Image tramos-panel:i1 Built 
```

</details>

### 4. el sistema desde cero · 15:36:40

```text
$ docker compose up -d --wait
 Network guias-id1_default Creating 
 Volume guias-id1_datos Creating 
 Volume guias-id1_datos Created 
 Network guias-id1_default Created 
 Container guias-id1-panel-1 Creating 
 Container guias-id1-db-1 Creating 
 Container guias-id1-api-1 Creating 
 Container guias-id1-panel-1 Created 
 Container guias-id1-api-1 Created 
 Container guias-id1-db-1 Created 
 Container guias-id1-panel-1 Starting 
 Container guias-id1-api-1 Starting 
 Container guias-id1-db-1 Starting 
 Container guias-id1-panel-1 Started 
 Container guias-id1-api-1 Started 
 Container guias-id1-db-1 Started 
 Container guias-id1-panel-1 Waiting 
 Container guias-id1-db-1 Waiting 
 Container guias-id1-api-1 Waiting 
 Container guias-id1-panel-1 Healthy 
 Container guias-id1-api-1 Healthy 
 Container guias-id1-db-1 Healthy 
up salió con 0
$ docker compose ps
SERVICE   IMAGE                    STATUS                   PORTS
api       tramos-api:i1            Up 8 seconds             127.0.0.1:18480->8080/tcp
db        postgis/postgis:18-3.7   Up 7 seconds (healthy)   5432/tcp
panel     tramos-panel:i1          Up 9 seconds             127.0.0.1:18481->8080/tcp
```

### 5. las pruebas · 15:37:15

```text
$ bash pruebas/probar.sh 18480 18481 <archivo de variables>
$ curl http://127.0.0.1:18480/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

$ curl http://127.0.0.1:18480/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200

$ curl -s http://127.0.0.1:18481/ | grep -o '<title>[^<]*</title>'
HTTP 200
<title>Home</title>

$ psql -U tramos_app -d tramos -c 'select current_user, postgis_lib_version()'
 current_user | postgis_lib_version 
--------------+---------------------
 tramos_app   | 3.7.0
(1 row)


$ psql -U tramos_app -d tramos -c 'select datname, pg_get_userbyid(datdba) ...'
 datname |    duenio     
---------+---------------
 tramos  | tramos_duenio
(1 row)


$ psql -U tramos_app -d tramos -c 'create table prueba (id int)'   (se espera que falle)
ERROR:  permission denied for schema public
LINE 1: create table prueba (id int)
                     ^
psql salió con 1
```

### 6. la base nació con las cuentas: registro de la inicialización · 15:37:16

```text
$ docker compose logs db | grep -E "initdb.d|ready to accept"
db-1  | 2026-12-09 18:37:10.890 UTC [65] LOG:  database system is ready to accept connections
db-1  | /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
db-1  | /usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
db-1  | 2026-12-09 18:37:14.753 UTC [1] LOG:  database system is ready to accept connections
```

### 7. las claves no están en las imágenes ni en la API · 15:37:16

```text
$ docker image inspect tramos-api:i1 --format '{{json .Config.Env}}'
["PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin","APP_UID=1654","ASPNETCORE_HTTP_PORTS=8080","DOTNET_RUNNING_IN_CONTAINER=true","DOTNET_VERSION=10.0.14","ASPNET_VERSION=10.0.14"]
$ docker image inspect tramos-panel:i1 --format '{{json .Config.Env}}'
["PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin","APP_UID=1654","ASPNETCORE_HTTP_PORTS=8080","DOTNET_RUNNING_IN_CONTAINER=true","DOTNET_VERSION=10.0.14","ASPNET_VERSION=10.0.14"]
$ docker inspect guias-id1-api-1 --format '{{json .Config.Env}}'
["PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin","APP_UID=1654","ASPNETCORE_HTTP_PORTS=8080","DOTNET_RUNNING_IN_CONTAINER=true","DOTNET_VERSION=10.0.14","ASPNET_VERSION=10.0.14"]
$ docker history --no-trunc tramos-api:i1 tramos-panel:i1 | grep -c <cada clave>
POSTGRES_PASSWORD: 0
TRAMOS_DUENIO_CLAVE: 0
TRAMOS_APP_CLAVE: 0
```

### 8. las imágenes usadas · 15:37:16

```text
postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269
mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
tramos-api:i1 sha256:16455bc2fb42e427070d39c43ca87c6e4e7e1428e1a5d140b7f1c7b63b2c7d3c 2026-12-09T15:36:37.101246933-03:00
tramos-panel:i1 sha256:c699ebe2db0950da1a296b060bad4b79e2938a507be499034be12d1a90feb01b 2026-12-09T15:36:20.088339909-03:00
```

### 9. al terminar · 15:37:16

```text
$ docker compose down -v
 Container guias-id1-db-1 Stopping 
 Container guias-id1-panel-1 Stopping 
 Container guias-id1-api-1 Stopping 
 Container guias-id1-api-1 Stopped 
 Container guias-id1-api-1 Removing 
 Container guias-id1-panel-1 Stopped 
 Container guias-id1-panel-1 Removing 
 Container guias-id1-db-1 Stopped 
 Container guias-id1-db-1 Removing 
 Container guias-id1-panel-1 Removed 
 Container guias-id1-api-1 Removed 
 Container guias-id1-db-1 Removed 
 Volume guias-id1_datos Removing 
 Network guias-id1_default Removing 
 Volume guias-id1_datos Removed 
 Network guias-id1_default Removed 
$ docker ps --filter name=guias-id1 --format "{{.Names}}" | wc -l
0
$ docker volume ls --filter name=guias-id1 -q | wc -l
0
```

## 5. Cómo se reproduce

Desde la raíz del clon, compilar y probar:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro mcr.microsoft.com/dotnet/sdk:10.0.403 \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/compilar.sh
```

Desde `Integracion/ID-1-Compromiso-Desde-Cero`, el sistema (con las claves en `../../../viales.env`, copia de `.env.example`):

```bash
docker compose --env-file ../../../viales.env build --no-cache
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
docker compose --env-file ../../../viales.env down -v     # -v borra también el volumen: la próxima vez, desde cero
```
