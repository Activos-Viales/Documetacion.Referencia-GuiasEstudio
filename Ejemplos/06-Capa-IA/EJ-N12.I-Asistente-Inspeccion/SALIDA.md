# EJ-N12.I · Salida

La consola de EJ-N12.26 dentro del sistema de ID-1 (revisión `95c5fdd`), con la API del ABM (EJ-N4.20), la base PostGIS y el panel, levantados con el compose de ID-1 más `compose.ia.yaml`. Sin modelo: la consola contesta con respuestas fijas y la redacción con IA está apagada. Datos ILUSTRATIVOS.

## Qué se corrió

- **Fecha:** 2026-12-09, de 22:20 a 22:36 UTC (hora de los contenedores; en Argentina, tres horas menos).
- **Base:** ID-1 extraída con `bash preparar-base.sh 95c5fdd`. Las imágenes se construyen con el código del repositorio: EJ-N4.20 está en la revisión `aa7a889`, y EJ-N12.20, EJ-N12.25 y EJ-N12.26 en la copia de trabajo de la misma fecha.
- **Imágenes** (digest de la que se usó):
  - `mcr.microsoft.com/dotnet/sdk:10.0.403`: `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`
  - `mcr.microsoft.com/dotnet/aspnet:10.0.14`: `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c`
  - `postgis/postgis:18-3.7`: `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`
  - `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34): `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`
  - Docker 29.10.1 y Docker Compose v5.8.1.
- **Puertos:** el archivo de claves, fuera del clon, tenía `API_PUERTO=8180` y `PANEL_PUERTO=8181`. Las claves no aparecen en esta salida.
- **Las órdenes,** desde esta carpeta (en `README.md`, «Cómo se corre»):

```bash
bash preparar-base.sh 95c5fdd
(cd ../../.. && docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/api/Dockerfile -t guias-g6-api:local .)
(cd ../../.. && docker build -f Ejemplos/06-Capa-IA/EJ-N12.I-Asistente-Inspeccion/imagenes/panel/Dockerfile -t guias-g6-panel:local .)
docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml --env-file ../../../../viales.env up -d --wait
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp --network host -v "$PWD":/trabajo \
  mcr.microsoft.com/playwright:v1.62.1-noble bash /trabajo/pruebas/navegador.sh 8180 8181
bash pruebas/integracion.sh ../../../../viales.env 8180 8181
(cd base/Integracion/ID-1-Compromiso-Desde-Cero && bash pruebas/probar.sh 8180 8181)
docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml --env-file ../../../../viales.env down
```

## Resultado, paso por paso

| Paso | Resultado |
| --- | --- |
| 1. `preparar-base.sh` | ID-1 en `95c5fdd`, 14 archivos en `base/` (salida en F). |
| 2. Imagen de la API | Construida. Todas las capas salieron de la caché de una construcción anterior con el mismo Dockerfile (salida en B). |
| 3. Imagen del panel, primera vez | Construida sin errores ni advertencias, con `publish --no-restore`. |
| 4. `up --wait` | Los tres servicios arriba en 49 s. La base corrió `20-cuentas.sh`, `30-esquema.sh`, `31-permiso-de-baja.sh` (el de esta carpeta) y `50-datos.sql`. |
| 5. Navegador, primera vez | **Falla encontrada, no buscada:** `[data-interactiva=si]` no apareció en 30 s, y la salida fue 1. `_framework/blazor.web.js` respondía 404. El `restore` de la imagen no había sumado el paquete que trae ese guion (G). |
| 6. Imagen del panel, segunda vez | `publish` sin `--no-restore`: «Restored … EJ-N12.26.Tramos.Panel.csproj», y ahora `blazor.web.js` responde 200. |
| 7. Navegador, corrida final | 12 OK, 0 fallas, salida 0, y 9 capturas (C). |
| 8. `integracion.sh` | La API del ABM contra la base. La falla provocada: sin `DELETE`, la baja da 500 y el registro de la API dice `permission denied for table Tramos`. Con el permiso, 204 y después 404 (D). |
| 9. `probar.sh` de ID-1 | Las mismas consultas que en ID-1, y cuatro respuestas distintas, cada una con su motivo: la ruta `RN9999` ya trae `RN99990040`, que dio de alta la consola; su alta da 422 y no 201; la consulta siguiente muestra el tramo de la consola (`NoPavimentada`, km 20 a 32) y no el de `probar.sh`; y el título del panel es «Inicio · Panel vial» y no «Home». `/capas`, la ruta `RN9998` vacía y el panel en 200 dan lo mismo. `probar.sh` imprime y no juzga: el veredicto sale de leer E al lado de la `SALIDA.md` de ID-1 en `95c5fdd`, §5. |
| 10. `down` | Contenedores y red borrados. El volumen `guias-g6-id1_datos` queda, porque `down` va sin `-v`. |
| 11. Sin archivo de claves | Aparte, con el sistema abajo: `up` se detiene antes de crear nada, con código 1. Con `--env-file` y sin el archivo, nombra el archivo que no encuentra; sin `--env-file`, las tres claves que faltan (I). |

## Lo que sirve a quien escribe

- **La consola arma y la persona confirma.** Con el alta armada por la consola, RN99990040 no está en la base. Tampoco está con el formulario completo. Está recién después de «Dar de alta», con el acuse «Tramo RN99990040 guardado.», que viene del servidor.
- **La regla sigue en el servidor.** El mismo alta otra vez, a 390 px, la rechaza la API: «Ya existe un tramo con el código RN99990040.». El rechazo queda en el formulario, sin acuse, y en la base hay un solo RN99990040.
- **La respuesta fija frente a la base: DESACUERDO.** La consola dice «La ruta RN9999 tiene 2 tramos: RN99990020 […] y RN99990030 […]», y en la base sólo está `RN99990040`. Su enlace, «Ver los tramos de RN9999», lleva a `/tramos?q=RN9999`, y esa lista sí sale de la base: `["RN99990040"]`. Dentro de la aplicación, un texto fijo con datos del caso se desactualiza.
- **La baja sin permiso** sale como 500 genérico («An error occurred while processing your request.»), y el motivo queda sólo en el registro de la API.
- **El permiso de baja no es de la IA:** lo pide el ABM. En la tabla de delta va como «por otro motivo».
- **Capturas:** `n12.i-01` a `05` a 1280 px (lista, «Revisar y registrar», alta con los campos, antes de confirmar y acuse), `06` y `07` a 768 px (respuesta fija y destino a la lista), y `08` y `09` a 390 px (otra vez «Revisar y registrar», y el rechazo del servidor). Las horas de las tarjetas de la consola son UTC.

## Salida completa

### A. `docker compose … up -d --wait`

```text
 Volume guias-g6-id1_datos Creating 
 Network guias-g6-id1_default Creating 
 Volume guias-g6-id1_datos Created 
 Network guias-g6-id1_default Created 
 Container guias-g6-id1-db-1 Creating 
 Container guias-g6-id1-db-1 Created 
 Container guias-g6-id1-api-1 Creating 
 Container guias-g6-id1-api-1 Created 
 Container guias-g6-id1-panel-1 Creating 
 Container guias-g6-id1-panel-1 Created 
 Container guias-g6-id1-db-1 Starting 
 Container guias-g6-id1-db-1 Started 
 Container guias-g6-id1-db-1 Waiting 
 Container guias-g6-id1-db-1 Healthy 
 Container guias-g6-id1-api-1 Starting 
 Container guias-g6-id1-api-1 Started 
 Container guias-g6-id1-panel-1 Starting 
 Container guias-g6-id1-panel-1 Started 
 Container guias-g6-id1-panel-1 Waiting 
 Container guias-g6-id1-db-1 Waiting 
 Container guias-g6-id1-api-1 Waiting 
 Container guias-g6-id1-db-1 Healthy 
 Container guias-g6-id1-panel-1 Healthy 
 Container guias-g6-id1-api-1 Healthy 

real	0m48,953s
user	0m0,138s
sys	0m0,066s
rc=0
NAME                   IMAGE                    STATUS                    PORTS
guias-g6-id1-api-1     guias-g6-api:local       Up 1 second               127.0.0.1:8180->8080/tcp
guias-g6-id1-db-1      postgis/postgis:18-3.7   Up 40 seconds (healthy)   5432/tcp
guias-g6-id1-panel-1   guias-g6-panel:local     Up Less than a second     127.0.0.1:8181->8080/tcp
```

Lo que corrió la base al iniciarse (`docker logs guias-g6-id1-db-1`, sólo los guiones de inicio y los `GRANT`):

```text
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/10_postgis.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/20-cuentas.sh
/usr/local/bin/docker-entrypoint.sh: sourcing /docker-entrypoint-initdb.d/30-esquema.sh
GRANT
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/31-permiso-de-baja.sh
GRANT
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/50-datos.sql
```

`docker compose … ps`, antes de bajar:

```text
NAME                   IMAGE                    STATUS                    PORTS
guias-g6-id1-api-1     guias-g6-api:local       Up 9 minutes              127.0.0.1:8180->8080/tcp
guias-g6-id1-db-1      postgis/postgis:18-3.7   Up 10 minutes (healthy)   5432/tcp
guias-g6-id1-panel-1   guias-g6-panel:local     Up About a minute         127.0.0.1:8181->8080/tcp
```

### B. Las imágenes: los pasos de `dotnet`

La API, todo desde la caché:

```text
#7 [build 11/11] RUN dotnet publish Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj -c Release -o /app --no-restore
#7 CACHED
#8 [build  9/11] RUN dotnet restore Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.WebAPI/EJ-N4.20.Tramos.WebAPI.csproj
#8 CACHED
```

El panel, primera vez (`publish --no-restore`): compila y publica sin errores ni advertencias.

```text
#17 [build 12/18] RUN dotnet restore Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj
#17 13.16   Determining projects to restore...
#17 16.11   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/EJ-N4.20.Tramos.Contracts.csproj (in 97 ms).
#17 16.11   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/EJ-N12.20.Tramos.Domain.csproj (in 97 ms).
#17 16.34   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/EJ-N12.20.Tramos.Application.csproj (in 107 ms).
#17 16.34   Restored /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/EJ-N4.20.Componentes.csproj (in 97 ms).
#17 22.90   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/EJ-N12.20.Tramos.Infrastructure.csproj (in 7.14 sec).
#17 22.90   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/EJ-N12.26.Consola.csproj (in 7.14 sec).
#17 25.13   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/EJ-N12.25.Proveedores.csproj (in 9.04 sec).
#17 25.13   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj (in 9.04 sec).
#17 DONE 36.4s
#23 [build 18/18] RUN dotnet publish Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj -c Release -o /app --no-restore
#23 10.20   EJ-N4.20.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#23 10.21   EJ-N12.20.Tramos.Domain -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#23 12.11   EJ-N12.20.Tramos.Application -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#23 13.17   EJ-N12.20.Tramos.Infrastructure -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#23 13.18   EJ-N4.20.Componentes -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Release/net10.0/Componentes.dll
#23 13.19   EJ-N12.26.Consola -> /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/bin/Release/net10.0/Consola.dll
#23 13.72   EJ-N12.25.Proveedores -> /src/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Release/net10.0/Tramos.Proveedores.dll
#23 15.25   EJ-N12.26.Tramos.Panel -> /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#23 16.01   EJ-N12.26.Tramos.Panel -> /app/
#23 DONE 22.8s
```

El panel, segunda vez (`publish` restaura otra vez):

```text
#12 [build 12/18] RUN dotnet restore Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj
#12 CACHED
#23 [build 18/18] RUN dotnet publish Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj -c Release -o /app
#23 1.776   Determining projects to restore...
#23 6.505   Restored /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/EJ-N12.26.Tramos.Panel.csproj (in 2.28 sec).
#23 6.507   7 of 8 projects are up-to-date for restore.
#23 10.24   EJ-N4.20.Tramos.Contracts -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Tramos.Contracts/bin/Release/net10.0/Tramos.Contracts.dll
#23 10.27   EJ-N12.20.Tramos.Domain -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Domain/bin/Release/net10.0/Tramos.Domain.dll
#23 11.15   EJ-N12.20.Tramos.Application -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Application/bin/Release/net10.0/Tramos.Application.dll
#23 11.37   EJ-N4.20.Componentes -> /src/Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/src/EJ-N4.20.Componentes/bin/Release/net10.0/Componentes.dll
#23 12.40   EJ-N12.26.Consola -> /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Consola/bin/Release/net10.0/Consola.dll
#23 12.62   EJ-N12.20.Tramos.Infrastructure -> /src/Ejemplos/06-Capa-IA/EJ-N12.20-Puerto-Extractor/src/EJ-N12.20.Tramos.Infrastructure/bin/Release/net10.0/Tramos.Infrastructure.dll
#23 14.48   EJ-N12.25.Proveedores -> /src/Ejemplos/06-Capa-IA/EJ-N12.25-Tres-Proveedores/src/EJ-N12.25.Proveedores/bin/Release/net10.0/Tramos.Proveedores.dll
#23 19.67   EJ-N12.26.Tramos.Panel -> /src/Ejemplos/06-Capa-IA/EJ-N12.26-Consola-Panel/src/EJ-N12.26.Tramos.Panel/bin/Release/net10.0/Tramos.Panel.dll
#23 23.61   EJ-N12.26.Tramos.Panel -> /app/
#23 DONE 29.4s
```

### C. El navegador: `pruebas/navegador.sh` (corrida final; `capturas/navegador.txt`)

```text
inicio: 2026-12-09T22:34:42Z
$ node --version
v24.18.1
$ ls /ms-playwright
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
$ npm install --no-audit --no-fund playwright-core@1.62.1
$ node navegador.mjs
[   0.2 s] Chromium 151.0.7922.34
[   0.2 s] en la base antes: []
[   3.7 s] OK    1280 la lista viene de la API: la base todavía no tiene tramos 
[   4.0 s] captura capturas/n12.i-01-lista-desde-la-api-1280.png
[   4.3 s] OK    1280 la cabecera dice que la redacción con IA está apagada Redacción con IA apagada: no hay un modelo configurado. Las respuestas son fijas.
[   4.7 s] captura capturas/n12.i-02-revisar-y-registrar-1280.png
[   4.7 s] OK    1280 con el destino armado, la base sigue sin RN99990040 
[   5.3 s] 1280 dirección: /tramos?alta=1&codigo=RN99990040&superficie=NoPavimentada&desde=20&hasta=32
[   5.3 s] OK    1280 el alta se abrió con el código puesto 
[   5.3 s] OK    1280 y con la superficie 
[   5.6 s] captura capturas/n12.i-03-alta-con-los-campos-1280.png
[   6.0 s] captura capturas/n12.i-04-antes-de-confirmar-1280.png
[   6.0 s] OK    1280 antes de «Dar de alta», la base sigue sin RN99990040 
[   6.8 s] OK    1280 el acuse sale del servidor Tramo RN99990040 guardado.
[   7.3 s] captura capturas/n12.i-05-acuse-1280.png
[   7.3 s] OK    1280 después de confirmar, RN99990040 está en la base ["RN99990040"]
[   7.9 s] 768 respuesta de la consola: La ruta RN9999 tiene 2 tramos: RN99990020, pavimentado, del km 0 al 12,5; y RN99990030, no pavimentado, del km 12,5 al 20.
[   7.9 s] 768 tramos de RN9999 en la base: ["RN99990040"]
[   7.9 s] DESACUERDO 768 tramos que nombra la respuesta fija y no están en la base: ["RN99990020","RN99990030"]
[   7.9 s] captura capturas/n12.i-06-respuesta-fija-768.png
[   8.4 s] 768 dirección: /tramos?q=RN9999
[   8.4 s] 768 la lista del destino D-02 (de la API): ["RN99990040"]
[   8.4 s] OK    768 el destino lleva a la lista de la base 
[   8.4 s] captura capturas/n12.i-07-destino-a-la-lista-768.png
[   8.9 s] captura capturas/n12.i-08-revisar-y-registrar-390.png
[  10.0 s] 390 rechazo en el formulario: ["Ya existe un tramo con el código RN99990040."]
[  10.0 s] OK    390 el servidor rechaza el mismo alta y el rechazo queda en el formulario 
[  10.0 s] OK    390 sin acuse 
[  10.1 s] captura capturas/n12.i-09-rechazo-del-servidor-390.png
[  10.1 s] OK    390 RN99990040 sigue una sola vez en la base ["RN99990040"]
[  10.2 s] fallas: 0
[código de salida: 0]
fin: 2026-12-09T22:34:55Z
```

(Se omitieron las tres líneas `npm notice` que avisan de una versión nueva de npm.)

### D. `pruebas/integracion.sh`

```text
$ curl http://127.0.0.1:8180/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

$ curl http://127.0.0.1:8180/api/tramos/pagina?page=1&size=10
{"tramos":[{"id":"a9385877-4a79-493d-ae82-89d8a1fb0e4a","codigo":"RN99990040","superficie":"NoPavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":32.000}],"total":1,"pagina":1,"tamano":10}
HTTP 200

$ curl -s http://127.0.0.1:8181/tramos | grep -o 'RN9999[0-9]*' | sort -u
RN99990040

$ curl -X POST http://127.0.0.1:8180/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":32,"progresivaDestinoKm":40}

HTTP 201
id de RN99990050: d8ee6b0b-a0af-4061-a740-a9b13de78e45

$ curl -X PUT http://127.0.0.1:8180/api/tramos/d8ee6b0b-a0af-4061-a740-a9b13de78e45 -H Content-Type: application/json -d {"superficie":"NoPavimentada","progresivaOrigenKm":32,"progresivaDestinoKm":41}

HTTP 204

$ curl http://127.0.0.1:8180/api/tramos/d8ee6b0b-a0af-4061-a740-a9b13de78e45
{"id":"d8ee6b0b-a0af-4061-a740-a9b13de78e45","codigo":"RN99990050","superficie":"NoPavimentada","progresivaOrigenKm":32.000,"progresivaDestinoKm":41.000}
HTTP 200

$ docker compose … exec -T db psql -U postgres -d tramos -c 'REVOKE DELETE ON "Tramos" FROM tramos_app'
REVOKE

$ curl -X DELETE http://127.0.0.1:8180/api/tramos/d8ee6b0b-a0af-4061-a740-a9b13de78e45
{"type":"https://tools.ietf.org/html/rfc9110#section-15.6.1","title":"An error occurred while processing your request.","status":500,"traceId":"00-2627ec5a292c3dd56b02b0a610d8fe5d-34c846f035623c64-00"}
HTTP 500

$ docker compose … logs api | grep -m1 -o "permission denied[^\"]*"
permission denied for table Tramos

$ docker compose … exec -T db psql -U postgres -d tramos -c 'GRANT DELETE ON "Tramos" TO tramos_app'
GRANT

$ curl -X DELETE http://127.0.0.1:8180/api/tramos/d8ee6b0b-a0af-4061-a740-a9b13de78e45

HTTP 204

$ curl http://127.0.0.1:8180/api/tramos/d8ee6b0b-a0af-4061-a740-a9b13de78e45
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-a26a673f08433df8fb05f206f678049b-96ffdad16f307f19-00"}
HTTP 404

$ docker compose … exec -T db psql -U postgres -d tramos -c 'SELECT "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo" FROM "Tramos" ORDER BY "Codigo"'
   Codigo   | Superficie | ProgresivaOrigenKm | ProgresivaDestinoKm | RutaCodigo 
------------+------------+--------------------+---------------------+------------
 RN99990040 |          2 |             20.000 |              32.000 | RN9999
(1 row)


$ docker compose … exec -T db psql -U postgres -d tramos -c 'SELECT grantee, string_agg(privilege_type, ', ' ORDER BY privilege_type) FROM information_schema.role_table_grants WHERE table_name = 'Tramos' AND grantee = 'tramos_app' GROUP BY grantee'
  grantee   |           string_agg           
------------+--------------------------------
 tramos_app | DELETE, INSERT, SELECT, UPDATE
(1 row)

```

### E. `probar.sh` de ID-1, con el delta puesto

```text
$ curl http://127.0.0.1:8180/capas   (hasta que conteste, como máximo 30 s)
la API contestó al intento 1

$ curl http://127.0.0.1:8180/capas
["Domain","Application","Infrastructure","Contracts"]
HTTP 200

$ curl http://127.0.0.1:8180/api/tramos?ruta=RN9999
[{"id":"a9385877-4a79-493d-ae82-89d8a1fb0e4a","codigo":"RN99990040","superficie":"NoPavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":32.000}]
HTTP 200

$ curl -i -X POST http://127.0.0.1:8180/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json; charset=utf-8
Date: Wed, 09 Dec 2026 22:35:05 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040.","traceId":"00-acd6a947b98b9e310f03141de02abb3d-c627b32cd4428480-00","dato":"codigo"}
HTTP 422

$ curl http://127.0.0.1:8180/api/tramos?ruta=RN9999
[{"id":"a9385877-4a79-493d-ae82-89d8a1fb0e4a","codigo":"RN99990040","superficie":"NoPavimentada","progresivaOrigenKm":20.000,"progresivaDestinoKm":32.000}]
HTTP 200

$ curl http://127.0.0.1:8180/api/tramos?ruta=RN9998
[]
HTTP 200

$ curl -s http://127.0.0.1:8181/ | grep -o '<title>[^<]*</title>'
HTTP 200
<title>Inicio · Panel vial</title>
```

### F. `preparar-base.sh 95c5fdd`

```text
ID-1 en 95c5fdd, extraída en base/:
./Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql
./Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml
./Integracion/ID-1-Compromiso-Desde-Cero/db/20-cuentas.sh
./Integracion/ID-1-Compromiso-Desde-Cero/db/30-esquema.sh
./Integracion/ID-1-Compromiso-Desde-Cero/db/esquema.sql
./Integracion/ID-1-Compromiso-Desde-Cero/db/generar-esquema.sh
./Integracion/ID-1-Compromiso-Desde-Cero/.env.example
./Integracion/ID-1-Compromiso-Desde-Cero/.gitignore
./Integracion/ID-1-Compromiso-Desde-Cero/INSTALACION.md
./Integracion/ID-1-Compromiso-Desde-Cero/pruebas/probar.sh
./Integracion/ID-1-Compromiso-Desde-Cero/pruebas/sin-espera.yaml
./Integracion/ID-1-Compromiso-Desde-Cero/README.md
./Integracion/ID-1-Compromiso-Desde-Cero/SALIDA.md
./Integracion/ID-1-Compromiso-Desde-Cero/THIRD-PARTY-NOTICES.md
```

### G. La primera corrida en el navegador (`capturas/navegador-primera-corrida-sin-blazor.txt`)

```text
inicio: 2026-12-09T22:26:20Z
$ node --version
v24.18.1
$ ls /ms-playwright
chromium-1234
chromium_headless_shell-1234
ffmpeg-1011
firefox-1538
webkit-2336
$ npm install --no-audit --no-fund playwright-core@1.62.1
$ node navegador.mjs
[   8.8 s] Chromium 151.0.7922.34
[   8.9 s] en la base antes: []
node:internal/modules/run_main:107
    triggerUncaughtException(
    ^

page.waitForSelector: Timeout 30000ms exceeded.
Call log:
  - waiting for locator('[data-interactiva=si]')

    at abrir (/tmp/pw/navegador.mjs:29:14)
    at async file:///tmp/pw/navegador.mjs:57:16 {
  log: [ "  - waiting for locator('[data-interactiva=si]')" ],
  name: 'TimeoutError'
}

Node.js v24.18.1
[código de salida: 1]
fin: 2026-12-09T22:27:13Z
```

Lo que se miró después, con el sistema arriba:

```text
$ curl -s http://127.0.0.1:8181/tramos | grep -o '<script[^>]*>'
<script src="js/tema.xqcioy7d4c.js">
<script type="importmap">
<script type="module" src="Components/Layout/ReconnectModal.cyz5k529gx.razor.js" b-brnzc4zbn0>
<script src="_framework/blazor.web.js">
$ curl -s -o /dev/null -w '%{http_code}\n' http://127.0.0.1:8181/_framework/blazor.web.js
404
```

En la imagen, `Tramos.Panel.staticwebassets.endpoints.json` no tenía ninguna ruta `_framework/…`. Dentro de la etapa de construcción, `obj/project.assets.json` del panel no nombraba `Microsoft.AspNetCore.App.Internal.Assets` (`grep -c` dio 0). Con el `publish` que restaura de nuevo (B, segunda vez):

```text
$ curl -s -o /dev/null -w '%{http_code}\n' http://127.0.0.1:8181/_framework/blazor.web.js
200
```

### H. `docker compose … down`

```text
 Container guias-g6-id1-panel-1 Stopping 
 Container guias-g6-id1-panel-1 Stopped 
 Container guias-g6-id1-panel-1 Removing 
 Container guias-g6-id1-panel-1 Removed 
 Container guias-g6-id1-api-1 Stopping 
 Container guias-g6-id1-api-1 Stopped 
 Container guias-g6-id1-api-1 Removing 
 Container guias-g6-id1-api-1 Removed 
 Container guias-g6-id1-db-1 Stopping 
 Container guias-g6-id1-db-1 Stopped 
 Container guias-g6-id1-db-1 Removing 
 Container guias-g6-id1-db-1 Removed 
 Network guias-g6-id1_default Removing 
 Network guias-g6-id1_default Removed 
```

### I. Sin archivo de claves

2026-12-09, 20:35 (hora de Argentina), con el sistema abajo y sin ningún archivo de claves. Las dos órdenes, desde esta carpeta, con el entorno vacío (`env -i`) para que ninguna variable del equipo complete las claves. La ruta absoluta del archivo se recorta con «…».

```text
$ docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml --env-file ../../../../viales.env up -d --wait
couldn't find env file: …/viales.env
(código de salida: 1)
$ docker compose -f base/Integracion/ID-1-Compromiso-Desde-Cero/compose.yaml -f compose.ia.yaml up -d --wait
error while interpolating services.api.environment.ConnectionStrings__Tramos: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.POSTGRES_PASSWORD: required variable POSTGRES_PASSWORD is missing a value: falta POSTGRES_PASSWORD en el archivo de variables
error while interpolating services.db.environment.TRAMOS_APP_CLAVE: required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables
error while interpolating services.db.environment.TRAMOS_DUENIO_CLAVE: required variable TRAMOS_DUENIO_CLAVE is missing a value: falta TRAMOS_DUENIO_CLAVE en el archivo de variables
(código de salida: 1)
```

En los dos casos no quedó ningún contenedor, red ni volumen del proyecto `guias-g6-id1`. La primera es la orden de `README.md`: si el archivo no está, Compose se detiene en el archivo y no dice qué clave falta. La segunda va sin `--env-file`, y en la carpeta del `compose.yaml` de ID-1 no hay ningún `.env` (sólo `.env.example`): las claves que nombra son las de los `${…:?…}` de ese `compose.yaml`.
