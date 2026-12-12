# EJ-N6.10 · Las imágenes de la API y del panel

Ejemplo puntual del complemento de Entorno, capítulo U-N6.4 (T-N6.4.1 y T-N6.4.2). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- **Dockerfile en dos etapas (T-N6.4.1).** La etapa `build` tiene el SDK, restaura y publica; la imagen final sólo tiene el runtime de ASP.NET Core y lo publicado. La API y el panel corren donde no hay SDK.
- **Falla provocada (T-N6.4.1):** dentro de la imagen final, `dotnet --list-sdks` no lista nada y `dotnet build` responde «No .NET SDKs were found».
- **Configuración por variables (T-N6.4.2).** La cadena de conexión de la API, `ConnectionStrings__Tramos`, no está en la imagen: llega al correr, con `--env-file` desde un archivo fuera del repositorio. La imagen es la misma con o sin la variable.
- **Falla provocada (T-N6.4.2):** sin la variable, la API arranca y responde `/capas`, pero el primer pedido que necesita la base da 500, y el registro dice «Falta la cadena de conexión «Tramos» (variable de entorno ConnectionStrings__Tramos)».
- **El contexto de la construcción**, acotado con una lista de permitidos (`Dockerfile.dockerignore`): entran unos 100 kB del repositorio, no todo el repositorio.

## No copia código

Empaqueta la API y el panel del último paso de la cadena de la guía 1, **EJ-N3.16** (`Ejemplos/01-Clean/EJ-N3.16-DTO-Y-Mapeo/src/`), por su ruta. Por eso el contexto de `docker build` es la **raíz del repositorio**: la compilación necesita también `global.json` (el SDK 10.0.403) y `Directory.Packages.props` (las versiones de los paquetes), que están ahí.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `api/Dockerfile` | La imagen de la API: `sdk:10.0.403` para compilar, `aspnet:10.0.14` para correr, usuario `app` (uid 1654), puerto 8080 |
| `api/Dockerfile.dockerignore` | Lo que entra al contexto para la API: `global.json`, `Directory.Packages.props` y el `src/` de EJ-N3.16, sin `bin/` ni `obj/` |
| `panel/Dockerfile` | La imagen del panel (Blazor). El panel sólo referencia Contracts |
| `panel/Dockerfile.dockerignore` | Lo mismo, para el panel: sólo Contracts y Panel |
| `.env.example` | La plantilla de la variable de la API, sin clave real |
| `correr.sh` | Las órdenes de la corrida, en orden |
| `SALIDA.md` | La salida capturada, con las imágenes, sus digests y la fecha |

**Por qué `Dockerfile.dockerignore` y no `.dockerignore`.** Docker lee el `.dockerignore` de la raíz del contexto, y aquí el contexto es la raíz del repositorio. Un archivo que se llama como el Dockerfile más `.dockerignore`, al lado del Dockerfile, vale sólo para ese Dockerfile y le gana al de la raíz. Así cada imagen declara lo suyo sin tocar la raíz.

## Precondiciones

- Docker Engine con BuildKit (el constructor por defecto). Corrido con Docker Engine 29.10.1.
- Las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/dotnet/aspnet:10.0.14` (etiquetas fijas, nunca `latest`), y acceso a nuget.org para el `restore`.
- `curl`, para probar los puertos.
- Una copia de `.env.example` **fuera del repositorio**, con tu contraseña.

## Cómo se corre

Desde la raíz del repositorio:

```bash
cp Ejemplos/Complementos/Entorno/EJ-N6.10/.env.example ../tramos-api.env   # fuera del repo; cambiá la contraseña
docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/api/Dockerfile   -t tramos-api:0.1.0   .
docker build -f Ejemplos/Complementos/Entorno/EJ-N6.10/panel/Dockerfile -t tramos-panel:0.1.0 .

docker run -d --name guias-ej-n6-10-api --env-file ../tramos-api.env -p 127.0.0.1:18080:8080 tramos-api:0.1.0
curl http://127.0.0.1:18080/capas
docker rm -f guias-ej-n6-10-api

docker run -d --name guias-ej-n6-10-panel -p 127.0.0.1:18081:8080 tramos-panel:0.1.0
curl -s http://127.0.0.1:18081/ | grep -o '<h1>[^<]*</h1>'
docker rm -f guias-ej-n6-10-panel
```

La corrida completa, con las dos fallas provocadas: `bash Ejemplos/Complementos/Entorno/EJ-N6.10/correr.sh ../tramos-api.env`.

**Lo que este ejemplo no hace.** No levanta la base: con la variable puesta, la API busca el servidor `db` y no lo encuentra. La base, la API y el panel juntos, con `compose.yaml`, son de U-N6.5 (EJ-N6.11), que usa estas dos imágenes. La identidad tampoco entra aquí.

## Resultado esperado

Las dos imágenes, de unos 350 MB cada una, contra 1,29 GB del SDK; `/capas` responde 200; el panel responde 200 con «Hello, world!»; sin la variable, 500 y el mensaje de la cadena que falta; la variable aparece en el contenedor y no en la imagen. Todo, con la salida, en `SALIDA.md`.
