# EJ-N6.10 · Las imágenes de la API y del panel — salida

## Índice

1. Qué se corrió
2. Resultado, paso por paso
3. Las fallas provocadas
4. Lo que sirve a la escritura
5. Salida completa
6. Cómo se reproduce
7. Corrida adicional: el caché de capas

## 1. Qué se corrió

- **Fecha:** 2026-12-09, entre las 10:00 y las 10:06 (UTC−3). Dos corridas de `correr.sh`, iguales salvo la espera al arranque: la primera probó los puertos antes de que la aplicación escuchara (`curl: (56) Recv failure`), y se agregó la espera a la línea «Now listening». De la primera se toman los pasos 0 a 2 (la construcción sin caché); de la segunda, los pasos 3 a 9. En la segunda, las dos construcciones salieron enteras del caché (todos los pasos `CACHED`).
- **Motor:** Docker Engine 29.10.1 y Docker Compose v5.8.1 (`docker version`, `docker compose version`). Compose no se usa en este ejemplo.
- **Imágenes base:**
  - `mcr.microsoft.com/dotnet/sdk:10.0.403`, digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` (creada el 2026-11-05), sólo en la etapa `build`. Es el SDK del `global.json` de la raíz.
  - `mcr.microsoft.com/dotnet/aspnet:10.0.14`, digest `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c` (creada el 2026-11-05): el runtime que trae ese SDK (Microsoft.AspNetCore.App 10.0.14).
- **Imágenes construidas:** `tramos-api:0.1.0` (Id `sha256:ac86503b5ef463a744a738dbacd7479d203f0aa846b38b33e6a48996fb319338`, 352 MB) y `tramos-panel:0.1.0` (Id `sha256:9a58443a854dabdd2b7be0af75427428b62075d6639a84c2324e87bab73e85ea`, 342 MB).
- **Código empaquetado:** el `src/` de EJ-N3.16, por ruta, sin copiarlo. Paquetes con las versiones de `Directory.Packages.props` (EF Core 10.0.12, Npgsql 10.0.3).
- **Contexto:** la raíz del repositorio. Con la lista de permitidos, la API transfirió 100,63 kB en la primera construcción. Los archivos que la lista deja entrar suman 78.670 bytes (`du -cb` sobre el `src/` sin `bin/` ni `obj/`), y la carpeta de trabajo del repositorio, sin `.git`, 299.820.436 bytes (`du -sb`): eso entraría sin la lista. BuildKit transfiere el contexto por diferencias, así que la cifra de una segunda construcción (71,01 kB en la API, 3,27 kB en el panel) no es el tamaño del contexto.
- **Contenedores:** `--rm` en las pruebas de un solo comando; `-d` con nombre `guias-ej-n6-10-api` y `guias-ej-n6-10-panel` en las de puerto, borrados con `docker rm -f` en la misma corrida. Puertos publicados sólo en `127.0.0.1` (18080 y 18081). Cada `docker run` llevó además `--cpus 2 --memory 4g` (`DOCKER_RUN_OPTS`), que no cambia el resultado y no figura en las órdenes de abajo.
- **Usuario:** el de la imagen, `app` (uid 1654), que fija `USER $APP_UID`; no se usó `--user`. No hay carpetas montadas.
- **La variable:** `--env-file "$ENV_FILE"`, con una copia de `.env.example` fuera del repositorio. La contraseña de la plantilla no es una clave real y no hay base: la prueba sólo muestra que la variable llega.
- **Repo:** commit `822ea31`, con esta carpeta sin commitear.

## 2. Resultado, paso por paso

| Paso | Qué | Resultado |
| --- | --- | --- |
| 0 | el motor | Engine 29.10.1; Compose v5.8.1 |
| 1 | `docker build` de la API | rc 0. 11 pasos en la etapa `build` y 3 en la final; `restore` 19,8 s, `publish` 11,4 s |
| 2 | `docker build` del panel | rc 0. `restore` de dos proyectos (Panel y Contracts) 1,7 s, `publish` 5,0 s |
| 3 | tamaños | API 352 MB, panel 342 MB, `aspnet:10.0.14` 342 MB, `sdk:10.0.403` 1,29 GB |
| 4 | la imagen por dentro | `User=1654`, puerto `8080/tcp`, `Entrypoint=["dotnet","Tramos.WebAPI.dll"]`; seis variables, ninguna `ConnectionStrings` (`grep -c` da 0). En `docker history`, lo publicado es una capa de 7,53 MB y no hay ninguna capa del SDK |
| 5 | sin SDK | `--list-sdks`: vacío; `--list-runtimes`: AspNetCore.App y NETCore.App 10.0.14; `dotnet build`: «No .NET SDKs were found», rc 155; `id`: `uid=1654(app)` |
| 6 | API sin la variable | arranca («Now listening on: http://[::]:8080»); `GET /capas` 200 con las cuatro capas; `GET /api/tramos?ruta=RN9999` 500 en ProblemDetails; el registro: `InvalidOperationException: Falta la cadena de conexión «Tramos» …` |
| 7 | API con `--env-file` | la misma imagen; `GET /api/tramos?ruta=RN9999` 500, ahora con `Npgsql.NpgsqlException: Name or service not known` (busca el servidor `db`, que aquí no existe); la variable está en el contenedor (1) y no en la imagen (0) |
| 8 | el panel | arranca; `GET /` 200, `<title>Home</title>` y `<h1>Hello, world!</h1>` |
| 9 | al final | ningún contenedor `guias-ej-n6-10-*` corriendo |

## 3. Las fallas provocadas

**T-N6.4.1 · En la imagen final no hay SDK.** La imagen que corre la API sólo puede correr lo publicado:

```text
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 build
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application 'build' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      No .NET SDKs were found.
[rc 155]
```

**T-N6.4.2 · Sin la variable, la API arranca y falla en el primer pedido a la base.** El arranque no lee la cadena: `AddInfrastructure` la pide la primera vez que alguien usa el contexto. `/capas` no usa la base y responde 200; la lista de tramos sí, y da 500:

```text
$ curl -sS -w '\nHTTP %{http_code}\n' 'http://127.0.0.1:18080/api/tramos?ruta=RN9999'
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-32eb3344ef7f86676cd7d9c97f4ab4bc-14716f8cad016bb6-00"}
HTTP 500
$ docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -A1 "InvalidOperationException"
      System.InvalidOperationException: Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).
```

Con la variable, el mensaje cambia a `Name or service not known`: la cadena llegó y la API buscó el servidor `db`. La base es de EJ-N6.11.

## 4. Lo que sirve a la escritura

1. **Lo que la imagen no tiene es medible:** sin SDK (paso 5), sin variable de conexión (paso 4, `grep -c` 0) y sin código fuente: la imagen final sólo recibe `COPY --from=build /app .`.
2. **La variable vive en el contenedor, no en la imagen** (paso 7): `docker container inspect` la muestra. Quien puede inspeccionar el contenedor la ve; por eso el archivo de variables queda fuera del repositorio y fuera de la imagen.
3. **El orden de las capas reusa el caché:** primero `global.json`, `Directory.Packages.props` y los `.csproj`, después `restore`, y recién después el código. En la segunda construcción, nada cambió y todo salió del caché.
4. **El panel avisa dos cosas en su registro** (paso 8): las claves de protección de datos quedan dentro del contenedor y se pierden al borrarlo, y `UseHttpsRedirection` no encuentra puerto HTTPS («Failed to determine the https port for redirect»). Las dos son advertencias y el panel responde 200; no se tratan en este ejemplo.
5. **La lista de permitidos** del `Dockerfile.dockerignore` se apoya en dos reglas de Docker: un archivo de exclusión con el nombre del Dockerfile, a su lado, le gana al `.dockerignore` de la raíz del contexto, y la última línea que coincide decide si un archivo entra o no (https://docs.docker.com/build/concepts/context/, consultada el 2026-12-09).

## 5. Salida completa

Pasos 0 a 2 de la primera corrida y 3 a 9 de la segunda, como los escribe `correr.sh`. `[rc n]` es el código de salida de la orden anterior.

```text
### 0. El motor
$ docker version --format Engine {{.Server.Version}}
Engine 29.10.1
[rc 0]
$ docker compose version
Docker Compose version v5.8.1
[rc 0]

### 1. La imagen de la API (contexto: la raíz del repositorio)
$ docker build --progress=plain -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t tramos-api:0.1.0 .
#0 building with "default" instance using docker driver

#1 [internal] load build definition from Dockerfile
#1 transferring dockerfile: 2.87kB done
#1 DONE 0.1s

#2 [internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#2 DONE 0.0s

#3 [internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#3 DONE 0.1s

#4 [build  1/11] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#4 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 0.1s done
#4 DONE 0.1s

#5 [build  2/11] WORKDIR /src
#5 CACHED

#6 [stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#6 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 0.0s done
#6 DONE 0.4s

#7 [internal] load build context
#7 transferring context: 100.63kB 0.1s done
#7 DONE 0.3s

#8 [stage-1 2/3] WORKDIR /app
#8 DONE 9.4s

#9 [build  3/11] COPY global.json Directory.Packages.props ./
#9 DONE 9.4s

#10 [build  4/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/
#10 DONE 0.2s

#11 [build  5/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/
#11 DONE 0.1s

#12 [build  6/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/
#12 DONE 0.2s

#13 [build  7/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
#13 DONE 0.2s

#14 [build  8/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/
#14 DONE 0.2s

#15 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj
#15 6.898   Determining projects to restore...
#15 9.126   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj (in 80 ms).
#15 9.126   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj (in 85 ms).
#15 9.126   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj (in 80 ms).
#15 13.32   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj (in 4.29 sec).
#15 14.12   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj (in 5.1 sec).
#15 DONE 19.8s

#16 [build 10/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/ Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/
#16 DONE 3.5s

#17 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#17 6.381   EJ-N3.16.Tramos.Domain -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#17 6.381   EJ-N3.16.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#17 6.672   EJ-N3.16.Tramos.Application -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#17 7.305   EJ-N3.16.Tramos.Infrastructure -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#17 9.629   EJ-N3.16.Tramos.WebAPI -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Release/net10.0/Tramos.WebAPI.dll
#17 9.716   EJ-N3.16.Tramos.WebAPI -> /app/
#17 DONE 11.4s

#18 [stage-1 3/3] COPY --from=build /app .
#18 DONE 2.6s

#19 exporting to image
#19 exporting layers
#19 exporting layers 0.7s done
#19 exporting manifest sha256:cc7534767bf102aa79fd9574748d05b032c8ef63378a7201e75838816a7b8d28 0.0s done
#19 exporting config sha256:cf6c04a8853458b1947ae2af6098213f05d12f2af627542ed615b981714789d1 0.0s done
#19 exporting attestation manifest sha256:458b24753ce60d057d6670b3905e1f9e6e1e1ad7aac0910b043024ac65f0b022 0.0s done
#19 exporting manifest list sha256:dca2798b76b5b120c0ef44a609dcb4aacd5fdb6bd51699ce0a77212c654bc7d2 0.0s done
#19 naming to docker.io/library/tramos-api:0.1.0 done
#19 unpacking to docker.io/library/tramos-api:0.1.0 0.1s done
#19 DONE 0.9s
[rc 0]

### 2. La imagen del panel
$ docker build --progress=plain -f Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile -t tramos-panel:0.1.0 .
#0 building with "default" instance using docker driver

#1 [internal] load build definition from Dockerfile
#1 transferring dockerfile: 1.81kB done
#1 DONE 0.0s

#2 [internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#2 DONE 0.1s

#3 [internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#3 DONE 0.1s

#4 [build 1/9] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#4 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 0.0s done
#4 DONE 0.0s

#5 [stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 0.0s done
#5 DONE 0.0s

#6 [internal] load build context
#6 transferring context: 3.27kB done
#6 DONE 0.0s

#7 [build 2/9] WORKDIR /src
#7 CACHED

#8 [build 3/9] COPY global.json Directory.Packages.props ./
#8 CACHED

#9 [build 4/9] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
#9 DONE 2.6s

#10 [build 5/9] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj         Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/
#10 DONE 0.3s

#11 [build 6/9] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj
#11 1.027   Determining projects to restore...
#11 1.446   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj (in 82 ms).
#11 1.446   Restored /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj (in 77 ms).
#11 DONE 1.7s

#12 [build 7/9] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/ Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
#12 DONE 0.2s

#13 [build 8/9] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/     Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/
#13 DONE 0.1s

#14 [build 9/9] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/EJ-N3.16.Tramos.Panel.csproj -c Release -o /app --no-restore
#14 3.111   EJ-N3.16.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#14 4.388   EJ-N3.16.Tramos.Panel -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#14 4.567   EJ-N3.16.Tramos.Panel -> /app/
#14 DONE 5.0s

#15 [stage-1 2/3] WORKDIR /app
#15 CACHED

#16 [stage-1 3/3] COPY --from=build /app .
#16 DONE 2.0s

#17 exporting to image
#17 exporting layers
#17 exporting layers 0.2s done
#17 exporting manifest sha256:54071e5b6748a39607a551b5650e39b16773ab92f23ab38d5aa09def43fcac21 0.0s done
#17 exporting config sha256:a04594e5f1975c38c756e1eb858bd6c7809331498a20f45089e66726e4e2fca9 0.0s done
#17 exporting attestation manifest sha256:0cc593402c9b3cecad26d8c731baf44f4fb885ae8b7bef252c864de7987b8a99 0.0s done
#17 exporting manifest list sha256:5d0b7c19f93e923aa100d5c07328911dbf2acf14836bbaf468de740b73f0c686 0.0s done
#17 naming to docker.io/library/tramos-panel:0.1.0 done
#17 unpacking to docker.io/library/tramos-panel:0.1.0 0.1s done
#17 DONE 0.4s
[rc 0]

### 3. Tamaños: las dos imágenes, la base de ejecución y el SDK que quedó afuera
$ docker image ls --format {{.Repository}}:{{.Tag}}  {{.Size}} tramos-api:0.1.0
tramos-api:0.1.0  352MB
[rc 0]
$ docker image ls --format {{.Repository}}:{{.Tag}}  {{.Size}} tramos-panel:0.1.0
tramos-panel:0.1.0  342MB
[rc 0]
$ docker image ls --format {{.Repository}}:{{.Tag}}  {{.Size}} mcr.microsoft.com/dotnet/aspnet:10.0.14
mcr.microsoft.com/dotnet/aspnet:10.0.14  342MB
[rc 0]
$ docker image ls --format {{.Repository}}:{{.Tag}}  {{.Size}} mcr.microsoft.com/dotnet/sdk:10.0.403
mcr.microsoft.com/dotnet/sdk:10.0.403  1.29GB
[rc 0]

### 4. Qué trae la imagen de la API: usuario, puerto, variables y capas
$ docker image inspect --format User={{.Config.User}} Puertos={{json .Config.ExposedPorts}} Entrypoint={{json .Config.Entrypoint}} tramos-api:0.1.0
User=1654 Puertos={"8080/tcp":{}} Entrypoint=["dotnet","Tramos.WebAPI.dll"]
[rc 0]
$ docker image inspect --format {{range .Config.Env}}{{println .}}{{end}} tramos-api:0.1.0
PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin
APP_UID=1654
ASPNETCORE_HTTP_PORTS=8080
DOTNET_RUNNING_IN_CONTAINER=true
DOTNET_VERSION=10.0.14
ASPNET_VERSION=10.0.14

[rc 0]
$ docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings
0
[rc 1]
$ docker history --format {{.Size}}\t{{.CreatedBy}} --no-trunc tramos-api:0.1.0
0B	ENTRYPOINT ["dotnet" "Tramos.WebAPI.dll"]
0B	EXPOSE 8080/tcp
0B	USER 1654
7.53MB	COPY /app . # buildkit
8.19kB	WORKDIR /app
27.4MB	COPY /dotnet /usr/share/dotnet # buildkit
0B	ENV ASPNET_VERSION=10.0.14
12.3kB	RUN /bin/sh -c ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet # buildkit
83.2MB	COPY /dotnet /usr/share/dotnet # buildkit
0B	ENV DOTNET_VERSION=10.0.14
77.8kB	RUN /bin/sh -c groupadd         --gid=$APP_UID         app     && useradd --no-log-init         --uid=$APP_UID         --gid=$APP_UID         --create-home         app # buildkit
45.8MB	RUN /bin/sh -c apt-get update     && apt-get install -y --no-install-recommends         ca-certificates                 libc6         libgcc-s1         libicu74         libssl3t64         libstdc++6         tzdata         tzdata-legacy     && rm -rf /var/lib/apt/lists/* # buildkit
0B	ENV APP_UID=1654 ASPNETCORE_HTTP_PORTS=8080 DOTNET_RUNNING_IN_CONTAINER=true
0B	/bin/sh -c #(nop)  CMD ["/bin/bash"]
87.6MB	/bin/sh -c #(nop) ADD file:eed88e94d6aa7c9da62836e137f889e03988c1a6b237b0cedb6ca666dfaa98ea in / 
0B	/bin/sh -c #(nop)  LABEL org.opencontainers.image.version=24.04
0B	/bin/sh -c #(nop)  ARG LAUNCHPAD_BUILD_ARCH
0B	/bin/sh -c #(nop)  ARG RELEASE
[rc 0]

### 5. Falla provocada (T-N6.4.1): en la imagen final no hay SDK
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-sdks
[rc 0]
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 --list-runtimes
Microsoft.AspNetCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.14 [/usr/share/dotnet/shared/Microsoft.NETCore.App]
[rc 0]
$ docker run --rm --entrypoint dotnet tramos-api:0.1.0 build
The command could not be loaded, possibly because:
  * You intended to execute a .NET application:
      The application 'build' does not exist or is not a managed .dll or .exe.
  * You intended to execute a .NET SDK command:
      No .NET SDKs were found.

Download a .NET SDK:
https://aka.ms/dotnet/download

Learn about SDK resolution:
https://aka.ms/dotnet/sdk-not-found
[rc 155]
$ docker run --rm --entrypoint id tramos-api:0.1.0
uid=1654(app) gid=1654(app) groups=1654(app)
[rc 0]

### 6. Falla provocada (T-N6.4.2): la API sin la variable de la cadena de conexión
$ docker run -d --name guias-ej-n6-10-api -p 127.0.0.1:18080:8080 tramos-api:0.1.0
ca8ee4f586ae5db514c631114f8e21c7db31a0c244e4691820c97e9ef46da034
[rc 0]
$ docker logs guias-ej-n6-10-api 2>&1 | grep -A1 'Now listening'
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
[rc 0]
$ curl -sS -w \nHTTP %{http_code}\n http://127.0.0.1:18080/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200
[rc 0]
$ curl -sS -w \nHTTP %{http_code}\n http://127.0.0.1:18080/api/tramos?ruta=RN9999
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-32eb3344ef7f86676cd7d9c97f4ab4bc-14716f8cad016bb6-00"}
HTTP 500
[rc 0]
$ docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -A1 "InvalidOperationException"
      System.InvalidOperationException: Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos).
         at Tramos.Infrastructure.DependencyInjection.<>c__DisplayClass0_0.<AddInfrastructure>b__0(DbContextOptionsBuilder opciones) in /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/DependencyInjection.cs:line 23
[rc 0]
$ docker rm -f guias-ej-n6-10-api
guias-ej-n6-10-api
[rc 0]

### 7. La misma imagen, con la variable desde el archivo (fuera del repositorio)
$ docker run -d --name guias-ej-n6-10-api --env-file "$ENV_FILE" -p 127.0.0.1:18080:8080 tramos-api:0.1.0
72ebf4cc2316da567435147e2007372d6f7e7717cdb9e26948214f786ab22d8c
[rc 0]
$ docker logs guias-ej-n6-10-api 2>&1 | grep -A1 'Now listening'
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
[rc 0]
$ curl -sS -w \nHTTP %{http_code}\n http://127.0.0.1:18080/api/tramos?ruta=RN9999
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-c650ea4b16a4caf19d22164247b1ab99-998fe0ec021a2ef5-00"}
HTTP 500
[rc 0]
$ docker logs guias-ej-n6-10-api 2>&1 | grep -m1 -E "SocketException|NpgsqlException|Name or service"
       ---> Npgsql.NpgsqlException (0x80004005): Name or service not known
[rc 0]
$ docker container inspect --format ... guias-ej-n6-10-api   (¿la variable está en el contenedor?)
1
[rc 0]
$ docker image inspect tramos-api:0.1.0 | grep -c ConnectionStrings   (¿y en la imagen?)
0
[rc 1]
$ docker rm -f guias-ej-n6-10-api
guias-ej-n6-10-api
[rc 0]

### 8. El panel, sin SDK
$ docker run -d --name guias-ej-n6-10-panel -p 127.0.0.1:18081:8080 tramos-panel:0.1.0
9b371a6e64aaf94a2aa9f2590e0d78ce76c13e6920e5b2f90b3d2c85189db662
[rc 0]
$ docker logs guias-ej-n6-10-panel 2>&1 | grep -A1 'Now listening'
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
[rc 0]
$ curl -sS -o /tmp/ej-n6-10-panel.html -w "HTTP %{http_code}\n" http://127.0.0.1:18081/
HTTP 200
[rc 0]
$ grep -o "<title>[^<]*</title>\|<h1>[^<]*</h1>" /tmp/ej-n6-10-panel.html
<title>Home</title>
<h1>Hello, world!</h1>
[rc 0]
$ docker logs guias-ej-n6-10-panel
warn: Microsoft.AspNetCore.DataProtection.Repositories.FileSystemXmlRepository[60]
      Storing keys in a directory '/home/app/.aspnet/DataProtection-Keys' that may not be persisted outside of the container. Protected data will be unavailable when container is destroyed. For more information go to https://aka.ms/aspnet/dataprotectionwarning
warn: Microsoft.AspNetCore.DataProtection.KeyManagement.XmlKeyManager[35]
      No XML encryptor configured. Key {c89d5582-2613-4ca2-9845-6c6059ca078d} may be persisted to storage in unencrypted form.
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /app
warn: Microsoft.AspNetCore.HttpsPolicy.HttpsRedirectionMiddleware[3]
      Failed to determine the https port for redirect.
[rc 0]
$ docker rm -f guias-ej-n6-10-panel
guias-ej-n6-10-panel
[rc 0]

### 9. Nada queda corriendo
$ docker ps --filter name=guias-ej-n6-10- --format {{.Names}}
[rc 0]
```

## 6. Cómo se reproduce

Desde la raíz del repositorio, con Docker Engine y las dos imágenes base:

```bash
cp Ejemplos/Complementos/Entorno/EJ-N6.10/.env.example ../tramos-api.env
bash Ejemplos/Complementos/Entorno/EJ-N6.10/correr.sh ../tramos-api.env
```

Los Ids de imagen no se compararon entre construcciones: lo que hay que comparar son los tamaños, los mensajes y los códigos de salida.

## 7. Corrida adicional: el caché de capas

- **Fecha:** 2026-12-09, de las 20:42 a las 20:47 (UTC−3), con 2 CPU y 4 GB. Docker Engine 29.10.1; las mismas imágenes base de la §1.
- **Qué se corrió:** tres construcciones seguidas de la imagen de la API con el `Dockerfile` de `api/`, sobre una copia del repositorio en la revisión `a9d26fc` (`git archive` de `global.json`, `Directory.Packages.props`, el `src/` de EJ-N3.16 y esta carpeta), fuera del clon: el cambio de prueba no toca el código de EJ-N3.16. Las imágenes llevan la etiqueta `guias-ent-a-cache:1` a `:3` para no pisar `tramos-api:0.1.0`, y se borraron al terminar.
  - **A**, con el caché que había: `restore` salió del caché; el `COPY` del código y el `publish` se rehicieron. No se muestra.
  - **B**, la misma construcción otra vez, sin cambios: todos los pasos dicen `CACHED`.
  - **C**, después de agregar una línea de comentario al final de `Program.cs` de la API: los pasos 2 a 9 (`WORKDIR`, los `COPY` de `global.json`, `Directory.Packages.props` y los `.csproj`, y el `restore`) dicen `CACHED`; el `COPY` del código (10/11), el `publish` (11/11) y el `COPY --from=build` de la etapa final se rehacen. Los paquetes no se vuelven a bajar.
- **Lo que no muestra:** el tiempo ahorrado: las tres corridas se hicieron con el equipo cargado, y los segundos no se comparan.

```text
### B. La misma construcción otra vez, sin cambios · 20:44:32
$ docker build --progress=plain -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t guias-ent-a-cache:2 .
#0 building with "default" instance using docker driver

#1 [internal] load build definition from Dockerfile
#1 transferring dockerfile: 3.08kB done
#1 DONE 0.2s

#2 [internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#2 DONE 0.1s

#3 [internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#3 DONE 0.1s

#4 [internal] load build context
#4 DONE 0.0s

#5 [stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 ...

#6 [build  1/11] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#6 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#6 ...

#5 [stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 10.3s done
#5 DONE 10.4s

#6 [build  1/11] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#6 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 15.6s done
#6 DONE 15.6s

#4 [internal] load build context
#4 transferring context:
#4 transferring context: 9.70kB 0.0s done
#4 DONE 4.6s

#7 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#7 CACHED

#8 [stage-1 2/3] WORKDIR /app
#8 CACHED

#9 [build  3/11] COPY global.json Directory.Packages.props ./
#9 CACHED

#10 [build  2/11] WORKDIR /src
#10 CACHED

#11 [build  4/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/
#11 CACHED

#12 [build  6/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/
#12 CACHED

#13 [build  8/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/
#13 CACHED

#14 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj
#14 CACHED

#15 [build 10/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/ Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/
#15 CACHED

#16 [build  5/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/
#16 CACHED

#17 [build  7/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
#17 CACHED

#18 [stage-1 3/3] COPY --from=build /app .
#18 CACHED

#19 exporting to image
#19 exporting layers 0.1s done
#19 exporting manifest sha256:9ecb699d62b389ceb327d82b394741f52dbe0bfdb217b1fb76684ec421ebad4f
#19 exporting manifest sha256:9ecb699d62b389ceb327d82b394741f52dbe0bfdb217b1fb76684ec421ebad4f 2.3s done
#19 exporting config sha256:60e727f83d3b358bb9307594b1935309614e6aa103ecc2df0eb4ffafe4846723
#19 exporting config sha256:60e727f83d3b358bb9307594b1935309614e6aa103ecc2df0eb4ffafe4846723 1.2s done
#19 exporting attestation manifest sha256:45910ff93928f52c98b336d632e1c298b611ba3332cb0aa4e075bb0c47214e71
#19 exporting attestation manifest sha256:45910ff93928f52c98b336d632e1c298b611ba3332cb0aa4e075bb0c47214e71 6.6s done
#19 exporting manifest list sha256:890040c39b80ec66387f62213aa40a51fa6118c1f6da1919e65a27508d1ce88a
#19 exporting manifest list sha256:890040c39b80ec66387f62213aa40a51fa6118c1f6da1919e65a27508d1ce88a 7.0s done
#19 naming to docker.io/library/guias-ent-a-cache:2
#19 naming to docker.io/library/guias-ent-a-cache:2 1.7s done
#19 unpacking to docker.io/library/guias-ent-a-cache:2
#19 unpacking to docker.io/library/guias-ent-a-cache:2 2.7s done
#19 DONE 30.3s
[rc 0]

### C. Se cambia sólo un .cs y se construye otra vez · 20:45:46
$ echo '// cambio de prueba: sólo el código' >> Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/Program.cs
$ docker build --progress=plain -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile -t guias-ent-a-cache:3 .
#0 building with "default" instance using docker driver

#1 [internal] load build definition from Dockerfile
#1 DONE 0.0s

#1 [internal] load build definition from Dockerfile
#1 transferring dockerfile:
#1 transferring dockerfile: 3.08kB done
#1 DONE 2.8s

#2 [internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#2 ...

#3 [internal] load metadata for mcr.microsoft.com/dotnet/sdk:10.0.403
#3 DONE 5.1s

#2 [internal] load metadata for mcr.microsoft.com/dotnet/aspnet:10.0.14
#2 DONE 5.3s

#4 [internal] load build context
#4 DONE 0.0s

#5 [stage-1 1/3] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
#5 resolve mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c 4.7s done
#5 DONE 5.3s

#6 [build  1/11] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#6 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
#6 resolve mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e 4.9s done
#6 DONE 5.4s

#4 [internal] load build context
#4 transferring context: 11.43kB done
#4 DONE 0.6s

#7 [build  3/11] COPY global.json Directory.Packages.props ./
#7 CACHED

#8 [build  4/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/EJ-N3.16.Tramos.Domain.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/
#8 CACHED

#9 [build  6/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/EJ-N3.16.Tramos.Infrastructure.csproj Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/
#9 CACHED

#10 [build  7/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/EJ-N3.16.Tramos.Contracts.csproj           Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/
#10 CACHED

#11 [build  8/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj                 Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/
#11 CACHED

#12 [build  2/11] WORKDIR /src
#12 CACHED

#13 [build  5/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/EJ-N3.16.Tramos.Application.csproj       Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/
#13 CACHED

#14 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj
#14 CACHED

#15 [build 10/11] COPY Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/ Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/
#15 DONE 18.0s

#16 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/EJ-N3.16.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#16 24.00   EJ-N3.16.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#16 24.00   EJ-N3.16.Tramos.Domain -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#16 27.15   EJ-N3.16.Tramos.Application -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#16 29.39   EJ-N3.16.Tramos.Infrastructure -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#16 39.36   EJ-N3.16.Tramos.WebAPI -> /src/Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/EJ-N3.16.Tramos.WebAPI/bin/Release/net10.0/Tramos.WebAPI.dll
#16 39.47   EJ-N3.16.Tramos.WebAPI -> /app/
#16 DONE 67.5s

#17 [stage-1 2/3] WORKDIR /app
#17 CACHED

#18 [stage-1 3/3] COPY --from=build /app .
#18 DONE 38.9s

#19 exporting to image
#19 exporting layers
#19 exporting layers 12.8s done
#19 exporting manifest sha256:9890aa01f8f64ed78c1a798dce23d459a0684e4433bd36c26ad23a306cd41f13
#19 exporting manifest sha256:9890aa01f8f64ed78c1a798dce23d459a0684e4433bd36c26ad23a306cd41f13 0.6s done
#19 exporting config sha256:13d1b22656f6a5784604933cdad450c63dff152e6f747400a885ebdc54c3ae9d
#19 exporting config sha256:13d1b22656f6a5784604933cdad450c63dff152e6f747400a885ebdc54c3ae9d 2.3s done
#19 exporting attestation manifest sha256:baf6ea0b2b32b8812217e246c739dc283d2b0dd16d773fa0ba3654d61232e1cf
#19 exporting attestation manifest sha256:baf6ea0b2b32b8812217e246c739dc283d2b0dd16d773fa0ba3654d61232e1cf 0.1s done
#19 exporting manifest list sha256:01426d381610be33e3d3a8ff98043df2543bae1da88589de265d63111f75d837
#19 exporting manifest list sha256:01426d381610be33e3d3a8ff98043df2543bae1da88589de265d63111f75d837 0.1s done
#19 naming to docker.io/library/guias-ent-a-cache:3 0.0s done
#19 unpacking to docker.io/library/guias-ent-a-cache:3
#19 unpacking to docker.io/library/guias-ent-a-cache:3 0.2s done
#19 DONE 18.6s
[rc 0]
```
