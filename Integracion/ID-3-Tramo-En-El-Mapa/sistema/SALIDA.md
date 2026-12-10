# ID-3 · SALIDA · el tramo en el mapa, sobre el sistema del caso

**Qué se corrió.** El sistema de ID-3 desde cero en sus volúmenes (vacíos), con las imágenes de la API y del panel
tomadas de la caché de una construcción anterior (sección 1), `pruebas/probar.sh` entero y la baja con
`down -v --rmi local`. Fecha: 2026-12-10, de 01:44 a 01:47 (UTC−3). Resultado: **`rc final: 0`**.

**La corrida más reciente,** sobre la punta de la rama y con las imágenes construidas sin caché, está en la
sección 5. Lo que sigue, hasta la sección 4, es la corrida de las 01:44.

**El árbol que corrió.** El repositorio entero en la etiqueta `id1-i5` (I5, el cierre desde cero), con esta carpeta,
`sistema/`, encima: el código de ID-1 y el de los ejemplos que la base, la API y el panel usan por su ruta son los de
esa etiqueta, no los de la punta de la rama.

**Entorno.**

| Pieza | Versión | Digest |
| --- | --- | --- |
| Base | `postgis/postgis:18-3.7` | `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` |
| SDK (compila la API y el panel) | `mcr.microsoft.com/dotnet/sdk:10.0.403` (el de `global.json`) | `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` |
| Imagen final de la API y del panel | `mcr.microsoft.com/dotnet/aspnet:10.0.14` | `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c` |
| Bundles del mapa (`npm ci`, `npm run build`) | `node:22-alpine` (Node 22.23.5), Leaflet 1.9.4 | `sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` |
| El técnico | `qgis/qgis:3.44.16-noble`, sin pantalla | `sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c` |
| Navegador | `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34), `playwright-core` 1.62.1 | `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e` |

Los paquetes NuGet son los de `Directory.Packages.props` (EF Core 10.0.12, Npgsql 10.0.3 con NetTopologySuite).

## Las órdenes

Desde `Integracion/ID-3-Tramo-En-El-Mapa/sistema/`, con el archivo de variables fuera del repositorio (copia de
`.env.example`, con las claves completas):

```bash
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --build --wait
bash pruebas/probar.sh ../../../../id3.env
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml --profile qgis --profile captura down -v --rmi local
```

## 1 · `up -d --build --wait`

Las imágenes de la API y del panel se habían construido antes con la misma orden (rc 0); en esta corrida Compose las
toma de la caché y lo nuevo es la base: volúmenes vacíos, los guiones de inicio de 20 a 80 y las cuentas de prueba.
Los pasos de las dos imágenes (de la salida de la construcción):

```text
[api build 1/5] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[api build 2/5] WORKDIR /src
[api build 3/5] COPY . .
[api build 4/5] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj
[api build 5/5] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj -c Release -o /app --no-restore
[panel build 1/5] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[panel build 2/5] WORKDIR /src
[panel build 3/7] COPY . .
[panel build 4/7] COPY --from=bundles /src/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/
[panel build 5/7] COPY --from=bundles /src/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/
[panel build 6/7] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj
[panel build 7/7] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj -c Release -o /app --no-restore
[panel bundles 1/6] FROM docker.io/library/node:22-alpine@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a
[panel bundles 2/6] WORKDIR /src
[panel bundles 3/6] COPY Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/
[panel bundles 4/6] COPY Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/
[panel bundles 5/6] RUN cd Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci --no-audit --no-fund && npm run build
[panel bundles 6/6] RUN cd Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci --no-audit --no-fund && npm run build
[panel stage-2 3/4] COPY --from=build /app .
[panel stage-2 4/4] RUN mkdir /claves && chown 1654 /claves
```

La salida de Compose (sin las líneas de la caché de la construcción):

```text
2026-12-10 01:44:23 -0300
 Image guias-id3-api Building 
 Image guias-id3-panel Building 
 Image guias-id3-api Built 
 Image guias-id3-panel Built 
 Volume guias-id3_datos Creating 
 Network guias-id3_default Creating 
 Volume guias-id3_claves Creating 
 Volume guias-id3_datos Created 
 Volume guias-id3_claves Created 
 Network guias-id3_default Created 
 Container guias-id3-db-1 Creating 
 Container guias-id3-db-1 Created 
 Container guias-id3-api-1 Creating 
 Container guias-id3-api-1 Created 
 Container guias-id3-panel-1 Creating 
 Container guias-id3-panel-1 Created 
 Container guias-id3-db-1 Starting 
 Container guias-id3-db-1 Started 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-api-1 Starting 
 Container guias-id3-api-1 Started 
 Container guias-id3-panel-1 Starting 
 Container guias-id3-panel-1 Started 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-api-1 Waiting 
 Container guias-id3-panel-1 Waiting 
 Container guias-id3-panel-1 Healthy 
 Container guias-id3-api-1 Healthy 
 Container guias-id3-db-1 Healthy 
rc=0
01:45:13
```

## 2 · `bash pruebas/probar.sh`

La salida completa. Lo que muestra:

- **E1:** la persona de carga (nivel 2) da de alta `RN99990040` por la API (201) y lo modifica (204); el tramo nace sin
  dibujo y la capa no lo trae.
- **Falla provocada 1:** la cuenta de la aplicación intenta dibujar la línea por SQL y la base la rechaza
  (`permission denied`): la línea es del técnico.
- **E3:** el técnico, desde QGIS y con su cuenta, dibuja la línea; la base firma el cambio con `tramos_tecnico`.
  **Falla provocada 2:** lleva la línea fuera de la provincia; QGIS acepta el cambio en la capa y la base lo rechaza al
  guardar. La consulta por la API (`/trazabilidad`) y por SQL muestran el autor y la fecha.
- **La capa y el mapa:** la capa publicada trae 1 tramo (`application/geo+json`); el panel, con la cuenta de consulta,
  lo dibuja en `/mapa`, sin pedir nada a otro servidor, y al tocarlo el acuse vuelve a .NET.
- **La baja lógica:** la cuenta de consulta no puede (403); la de carga sí (204). El tramo sale de las consultas (404),
  de la capa y del mapa (0), y sigue en la base con `DadoDeBaja = t`, el autor de la baja y su fecha.
- **Respaldo y restauración** (como `EJ-N6.12`): `pg_dump`, `down -v` (se pierde el volumen), el sistema otra vez desde
  cero, la base recreada y restaurada: el tramo vuelve, dado de baja y con su dibujo, y la capa sigue sin él.

```text
### 1 · el sistema arriba: la base, la API y el panel
la API y el panel contestaron al intento 1
api running 127.0.0.1:8090->8080/tcp
db running 5432/tcp
panel running 127.0.0.1:8091->8080/tcp
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
HTTP 204
ok: la cuenta carga ingresa (204)
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
HTTP 204
ok: la cuenta consulta ingresa (204)

### 2 · E1 · la persona de carga da de alta RN99990040 por la API: sin dibujo

$ curl -b <sesión de carga> -i -X POST http://127.0.0.1:8090/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Thu, 10 Dec 2026 04:45:18 GMT
Server: Kestrel
Location: http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a


HTTP 201
ok: el alta responde 201
id del tramo: a1fd415c-a820-45aa-becd-439d975f989a

$ curl -b <sesión de carga> -X PUT http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":32}

HTTP 204
ok: la aplicación todavía modifica los datos del tramo (204)
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |     FechaDeModificacion      | Geometria 
------------+------------+--------------+-----------------------+------------------------------+-----------
 RN99990040 | f          | carga        | carga                 | 2026-12-10 04:45:19.04823+00 | 
(1 row)

HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030,RN99990040
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

La aplicación no mueve la línea: su cuenta no tiene ese permiso (falla provocada)
$ (tramos_app) psql -c UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.25 -34.7)', 4326) WHERE "Codigo" = 'RN99990040'
ERROR:  permission denied for table Tramos
ok: la base rechaza que la aplicación dibuje

### 3 · E3 · el técnico, desde QGIS y con su cuenta: dibuja la línea y prueba una que sale de la provincia
$ docker compose run --rm qgis
 Container guias-id3-db-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-qgis-run-574bcd92c1d6 Creating 
 Container guias-id3-qgis-run-574bcd92c1d6 Created 
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 24 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990040 · (sin dibujo) · alta carga · modificación carga 2026-12-10 04:45:19 UTC
1 · dibujar la línea de RN99990040
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 1 geometries were changed.
2 · falla provocada: llevar RN99990040 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990040 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    
después:
  RN99990040 · LineString (-58.3 -34.65, -58.27 -34.67, -58.25 -34.7) · alta carga · modificación tramos_tecnico 2026-12-10 04:46:04 UTC
resultado del técnico: como se esperaba
rc del contenedor de QGIS: 0

### 4 · la consulta: el dibujo con su autor y su fecha
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | f          | carga        | tramos_tecnico        | 2026-12-10 04:46:04.196024+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)


$ curl -b <sesión de consulta> http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a/trazabilidad
{"fechaDeAlta":"2026-12-10T04:45:18.577316+00:00","autorDelAlta":"carga","fechaDeModificacion":"2026-12-10T04:46:04.196024+00:00","autorDeLaModificacion":"tramos_tecnico"}
HTTP 200
ok: la API muestra al técnico como autor de la modificación

### 5 · la capa publicada y el mapa del panel
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.3,
            -34.65
          ],
          [
            -58.27,
            -34.67
          ],
          [
            -58.25,
            -34.7
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "a1fd415c-a820-45aa-becd-439d975f989a",
        "codigo": "RN99990040",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200

tramos en la capa: 1 (se esperaban 1)

$ docker compose run --rm navegador 1-con-el-dibujo
 Container guias-id3-db-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-panel-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-navegador-run-8c12f11c3a24 Creating 
 Container guias-id3-navegador-run-8c12f11c3a24 Created 
Chromium 151.0.7922.34 · http://panel:8080/ · cuenta consulta
  después de ingresar: /
  Tramos enviados al mapa: 1
  tramos dibujados: 1 · sin dibujo, según la API: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
  atribución: «Leaflet» · visible: true
  pedidos a otro servidor, cortados antes de salir: 0 {}
  al tocar el primer tramo: · tocado: RN99990040
  captura: capturas/1-con-el-dibujo.png

### 6 · la baja lógica: la consulta no puede; la persona de carga sí

$ curl -b <sesión de consulta> -X DELETE http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-d4db9a8fad0b48dcea6fd494ce254406-0950b54ae48dc953-00"}
HTTP 403
ok: la cuenta de consulta no da de baja (403)

$ curl -b <sesión de carga> -X DELETE http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a

HTTP 204
ok: la persona de carga da de baja (204)

$ curl -b <sesión de consulta> http://127.0.0.1:8090/api/tramos/a1fd415c-a820-45aa-becd-439d975f989a
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4ef7d7cddc0ccef161b11d975d24ee4b-a0e4545ef479413c-00"}
HTTP 404
ok: el tramo dado de baja sale de las consultas (404)
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

$ docker compose run --rm navegador 2-con-la-baja
 Container guias-id3-db-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-panel-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-navegador-run-a9e8b055c29e Creating 
 Container guias-id3-navegador-run-a9e8b055c29e Created 
Chromium 151.0.7922.34 · http://panel:8080/ · cuenta consulta
  después de ingresar: /
  Tramos enviados al mapa: 0
  tramos dibujados: 0 · sin dibujo, según la API: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
  atribución: «Leaflet» · visible: true
  pedidos a otro servidor, cortados antes de salir: 0 {}
  captura: capturas/2-con-la-baja.png

…y sigue en la base, con quién lo dio de baja y cuándo:
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | t          | carga        | carga                 | 2026-12-10 04:46:35.306429+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)

ok: la fila sigue, con la baja firmada por la persona de carga

### 7 · respaldo y restauración (U-N6.5, como EJ-N6.12): se pierde el volumen y se recupera el tramo
$ docker compose exec -T db pg_dump -U postgres -Fc tramos > <respaldo>/tramos.dump
rc=0 · 46736 bytes
$ docker compose down -v
 Network guias-id3_default Removing 
 Volume guias-id3_datos Removed 
 Volume guias-id3_claves Removed 
 Network guias-id3_default Removed 
$ docker compose up -d --wait
 Container guias-id3-api-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-api-1 Healthy 
 Container guias-id3-panel-1 Healthy 
la API y el panel contestaron al intento 2
$ docker compose stop api
 Container guias-id3-api-1 Stopped 
$ docker compose exec -T db dropdb -U postgres tramos
rc=0
$ docker compose exec -T db createdb -U postgres -O tramos_duenio tramos
rc=0
$ docker compose exec -T db pg_restore -U postgres --exit-on-error -d tramos < <respaldo>/tramos.dump
rc=0
$ docker compose start api
 Container guias-id3-api-1 Started 
la API y el panel contestaron al intento 3
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | t          | carga        | carga                 | 2026-12-10 04:46:35.306429+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)

ok: tras restaurar, el tramo dado de baja sigue en la base, con su dibujo
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
HTTP 204
ok: la cuenta carga ingresa (204)
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
HTTP 204
ok: la cuenta consulta ingresa (204)
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

### 8 · las imágenes
postgis/postgis:18-3.7 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
qgis/qgis:3.44.16-noble ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
mcr.microsoft.com/dotnet/sdk:10.0.403 ["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
mcr.microsoft.com/dotnet/aspnet:10.0.14 ["mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c"]
mcr.microsoft.com/playwright:v1.62.1-noble ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
rc final: 0
```

## 3 · Las capturas

- `capturas/1-con-el-dibujo.png`: el panel, con la cuenta de consulta, en `/mapa`: el tramo dibujado por el técnico,
  el control de tipos y el acuse del toque («tocado: RN99990040»). Sin fondo: la atribución es sólo la de Leaflet.
- `capturas/2-con-la-baja.png`: el mismo mapa después de la baja: ningún tramo.

## 4 · La baja

```text
 Container guias-id3-panel-1 Stopping 
 Container guias-id3-panel-1 Stopped 
 Container guias-id3-panel-1 Removing 
 Container guias-id3-panel-1 Removed 
 Container guias-id3-api-1 Stopping 
 Container guias-id3-api-1 Stopped 
 Container guias-id3-api-1 Removing 
 Container guias-id3-api-1 Removed 
 Container guias-id3-db-1 Stopping 
 Container guias-id3-db-1 Stopped 
 Container guias-id3-db-1 Removing 
 Container guias-id3-db-1 Removed 
 Volume guias-id3_claves Removing 
 Volume guias-id3_datos Removing 
 Network guias-id3_default Removing 
 Volume guias-id3_claves Removed 
 Volume guias-id3_datos Removed 
 Image guias-id3-api:latest Removing 
 Image guias-id3-panel:latest Removing 
 Network guias-id3_default Removed 
 Image guias-id3-panel:latest Removed 
 Image guias-id3-api:latest Removed 
```

Después: ningún contenedor, volumen, red ni imagen `guias-id3*`.

## 5 · La corrida del 2026-12-10 sobre la punta de la rama

Las secciones 1 a 4 son la corrida de las 01:44, sobre la etiqueta `id1-i5`, y quedan como pasaron. Ésta es otra corrida
completa, desde cero, del mismo día de 04:55 a 05:06 (UTC−3). Resultado: **`rc final: 0`**.

**El árbol que corrió.** El árbol de trabajo de la punta de la rama, `HEAD` = `ec0b2e6`, que ya trae el EJ-N4.12 que
compila el panel (`Ingreso.razor` y `EndpointsDeSesion.cs`). Lo que cambió respecto de `HEAD` antes de correr:
- en esta carpeta, `compose.yaml`, `imagenes/api/Dockerfile` e `imagenes/panel/Dockerfile`: la base, el SDK, ASP.NET y
  Playwright van ahora por etiqueta y digest, como QGIS y Node (los digest de la tabla «Entorno»); y este `README.md`;
- fuera de esta carpeta, pruebas y guiones de ID-1 y de otros ejemplos. Ninguno entra en lo que levanta ID-3: el
  contexto de las dos imágenes admite sólo los `src/` (los `Dockerfile.dockerignore`), y la base monta los guiones de
  `db/` de ID-1, que no cambiaron.

**Desde cero, también las imágenes.** Antes de empezar, del proyecto `guias-id3` había 0 contenedores, 0 volúmenes, 0 imágenes. La API y el panel se
construyeron con `build --no-cache`: los bundles con `npm ci` y los dos proyectos con `dotnet restore` y `publish`. Después,
`up -d --build --wait` las tomó de esa construcción.

```bash
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --build --wait
bash pruebas/probar.sh ../../../../id3.env
docker compose --env-file ../../../../id3.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml --profile qgis --profile captura down -v --rmi local
```

Los pasos de las dos imágenes, de la salida de `build --no-cache` (rc 0), y lo que subió `up` (rc 0):

```text
[api build 3/5] COPY . .
[api build 4/5] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj
[api build 5/5] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj -c Release -o /app --no-restore
[api stage-1 3/4] COPY --from=build /app .
[api stage-1 4/4] RUN mkdir /claves && chown 1654 /claves
[panel build 1/5] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[panel build 2/5] WORKDIR /src
[panel build 3/7] COPY . .
[panel build 4/7] COPY --from=bundles /src/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/
[panel build 5/7] COPY --from=bundles /src/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/
[panel build 6/7] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj
[panel build 7/7] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj -c Release -o /app --no-restore
[panel bundles 1/6] FROM docker.io/library/node:22-alpine@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a
[panel bundles 2/6] WORKDIR /src
[panel bundles 3/6] COPY Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/
[panel bundles 4/6] COPY Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/
[panel bundles 5/6] RUN cd Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci --no-audit --no-fund && npm run build
[panel bundles 6/6] RUN cd Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci --no-audit --no-fund && npm run build
[panel stage-1 1/4] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
[panel stage-1 2/4] WORKDIR /app
[panel stage-2 3/4] COPY --from=build /app .
[panel stage-2 4/4] RUN mkdir /claves && chown 1654 /claves
Volume guias-id3_datos Created
Volume guias-id3_claves Created
Network guias-id3_default Created
Container guias-id3-db-1 Created
Container guias-id3-api-1 Created
Container guias-id3-panel-1 Created
Container guias-id3-db-1 Healthy
Container guias-id3-panel-1 Healthy
Container guias-id3-api-1 Healthy
Container guias-id3-db-1 Healthy
```

La salida completa de `probar.sh` (rc 0). Las capturas de `capturas/` son las de esta corrida.

```text
### 1 · el sistema arriba: la base, la API y el panel
la API y el panel contestaron al intento 2
api running 127.0.0.1:8090->8080/tcp
db running 5432/tcp
panel running 127.0.0.1:8091->8080/tcp
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
HTTP 204
ok: la cuenta carga ingresa (204)
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
HTTP 204
ok: la cuenta consulta ingresa (204)

### 2 · E1 · la persona de carga da de alta RN99990040 por la API: sin dibujo

$ curl -b <sesión de carga> -i -X POST http://127.0.0.1:8090/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Thu, 10 Dec 2026 08:01:25 GMT
Server: Kestrel
Location: http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21


HTTP 201
ok: el alta responde 201
id del tramo: 5378a38a-c646-47c3-ae36-00526213bf21

$ curl -b <sesión de carga> -X PUT http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21 -H Content-Type: application/json -d {"superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":32}

HTTP 204
ok: la aplicación todavía modifica los datos del tramo (204)
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      | Geometria 
------------+------------+--------------+-----------------------+-------------------------------+-----------
 RN99990040 | f          | carga        | carga                 | 2026-12-10 08:01:25.695713+00 | 
(1 row)

HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030,RN99990040
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

La aplicación no mueve la línea: su cuenta no tiene ese permiso (falla provocada)
$ (tramos_app) psql -c UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.3 -34.65, -58.25 -34.7)', 4326) WHERE "Codigo" = 'RN99990040'
ERROR:  permission denied for table Tramos
ok: la base rechaza que la aplicación dibuje

### 3 · E3 · el técnico, desde QGIS y con su cuenta: dibuja la línea y prueba una que sale de la provincia
$ docker compose run --rm qgis
 Container guias-id3-db-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-qgis-run-f106cd761309 Creating 
 Container guias-id3-qgis-run-f106cd761309 Created 
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 24 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990040 · (sin dibujo) · alta carga · modificación carga 2026-12-10 08:01:25 UTC
1 · dibujar la línea de RN99990040
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 1 geometries were changed.
2 · falla provocada: llevar RN99990040 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990040 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    
después:
  RN99990040 · LineString (-58.3 -34.65, -58.27 -34.67, -58.25 -34.7) · alta carga · modificación tramos_tecnico 2026-12-10 08:02:04 UTC
resultado del técnico: como se esperaba
rc del contenedor de QGIS: 0

### 4 · la consulta: el dibujo con su autor y su fecha
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | f          | carga        | tramos_tecnico        | 2026-12-10 08:02:04.509089+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)


$ curl -b <sesión de consulta> http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21/trazabilidad
{"fechaDeAlta":"2026-12-10T08:01:25.450021+00:00","autorDelAlta":"carga","fechaDeModificacion":"2026-12-10T08:02:04.509089+00:00","autorDeLaModificacion":"tramos_tecnico"}
HTTP 200
ok: la API muestra al técnico como autor de la modificación

### 5 · la capa publicada y el mapa del panel
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.3,
            -34.65
          ],
          [
            -58.27,
            -34.67
          ],
          [
            -58.25,
            -34.7
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "5378a38a-c646-47c3-ae36-00526213bf21",
        "codigo": "RN99990040",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200

tramos en la capa: 1 (se esperaban 1)
$ docker compose run --rm navegador-modulos
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice

$ docker compose run --rm navegador 1-con-el-dibujo
 Container guias-id3-api-1 Running 
 Container guias-id3-panel-1 Running 
 Container guias-id3-db-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-navegador-run-f3d3b92949e0 Creating 
 Container guias-id3-navegador-run-f3d3b92949e0 Created 
Chromium 151.0.7922.34 · http://panel:8080/ · cuenta consulta
  después de ingresar: /
  Tramos enviados al mapa: 1
  tramos dibujados: 1 · sin dibujo, según la API: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
  atribución: «Leaflet» · visible: true
  pedidos a otro servidor, cortados antes de salir: 0 {}
  al tocar el primer tramo: · tocado: RN99990040
  captura: capturas/1-con-el-dibujo.png

### 6 · la baja lógica: la consulta no puede; la persona de carga sí

$ curl -b <sesión de consulta> -X DELETE http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-0e922f6e7416c03fb421f67ba4d8bb67-c6f4bc7f565d47e0-00"}
HTTP 403
ok: la cuenta de consulta no da de baja (403)

$ curl -b <sesión de carga> -X DELETE http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21

HTTP 204
ok: la persona de carga da de baja (204)

$ curl -b <sesión de consulta> http://127.0.0.1:8090/api/tramos/5378a38a-c646-47c3-ae36-00526213bf21
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-4298564cacc9804130bd8335499343d0-4e05d60b54240a24-00"}
HTTP 404
ok: el tramo dado de baja sale de las consultas (404)
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

$ docker compose run --rm navegador 2-con-la-baja
 Container guias-id3-db-1 Running 
 Container guias-id3-api-1 Running 
 Container guias-id3-panel-1 Running 
 Container guias-id3-db-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-navegador-run-ef8cf45eb79c Creating 
 Container guias-id3-navegador-run-ef8cf45eb79c Created 
Chromium 151.0.7922.34 · http://panel:8080/ · cuenta consulta
  después de ingresar: /
  Tramos enviados al mapa: 0
  tramos dibujados: 0 · sin dibujo, según la API: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
  atribución: «Leaflet» · visible: true
  pedidos a otro servidor, cortados antes de salir: 0 {}
  captura: capturas/2-con-la-baja.png

…y sigue en la base, con quién lo dio de baja y cuándo:
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | t          | carga        | carga                 | 2026-12-10 08:03:38.143791+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)

ok: la fila sigue, con la baja firmada por la persona de carga

### 7 · respaldo y restauración (U-N6.5, como EJ-N6.12): se pierde el volumen y se recupera el tramo
$ docker compose exec -T db pg_dump -U postgres -Fc tramos > <respaldo>/tramos.dump
rc=0 · 46733 bytes
$ docker compose down -v
 Network guias-id3_default Removing 
 Volume guias-id3_datos Removed 
 Volume guias-id3_claves Removed 
 Network guias-id3_default Removed 
$ docker compose up -d --wait
 Container guias-id3-panel-1 Waiting 
 Container guias-id3-db-1 Healthy 
 Container guias-id3-panel-1 Healthy 
 Container guias-id3-api-1 Healthy 
la API y el panel contestaron al intento 3
$ docker compose stop api
 Container guias-id3-api-1 Stopped 
$ docker compose exec -T db dropdb -U postgres tramos
rc=0
$ docker compose exec -T db createdb -U postgres -O tramos_duenio tramos
rc=0
$ docker compose exec -T db pg_restore -U postgres --exit-on-error -d tramos < <respaldo>/tramos.dump
rc=0
$ docker compose start api
 Container guias-id3-api-1 Started 
la API y el panel contestaron al intento 3
$ (tramos_consulta) psql -c SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990040'
   Codigo   | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion |      FechaDeModificacion      |                      Geometria                      
------------+------------+--------------+-----------------------+-------------------------------+-----------------------------------------------------
 RN99990040 | t          | carga        | carga                 | 2026-12-10 08:03:38.143791+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)

ok: tras restaurar, el tramo dado de baja sigue en la base, con su dibujo
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
HTTP 204
ok: la cuenta carga ingresa (204)
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8090/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
HTTP 204
ok: la cuenta consulta ingresa (204)
HTTP/1.1 200 OK
Content-Type: application/geo+json
X-Tramos-Sin-Dibujo: RN99980010,RN99980020,RN99980030,RN99980040,RN99980050,RN99980060,RN99980070,RN99980080,RN99980090,RN99980100,RN99980110,RN99980120,RN99980130,RN99980140,RN99980150,RN99980160,RN99980170,RN99980180,RN99980190,RN99980200,RN99980210,RN99990020,RN99990030
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200

tramos en la capa: 0 (se esperaban 0)

### 8 · las imágenes
postgis/postgis:18-3.7 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
qgis/qgis:3.44.16-noble ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
mcr.microsoft.com/dotnet/sdk:10.0.403 ["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
mcr.microsoft.com/dotnet/aspnet:10.0.14 ["mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c"]
mcr.microsoft.com/playwright:v1.62.1-noble ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
rc final: 0
```

La baja (rc 0). Después, del proyecto `guias-id3` quedan 0 contenedores, 0 volúmenes, 0 imágenes.

```text
 Container guias-id3-panel-1 Stopping 
 Container guias-id3-panel-1 Stopped 
 Container guias-id3-panel-1 Removing 
 Container guias-id3-panel-1 Removed 
 Container guias-id3-api-1 Stopping 
 Container guias-id3-api-1 Stopped 
 Container guias-id3-api-1 Removing 
 Container guias-id3-api-1 Removed 
 Container guias-id3-db-1 Stopping 
 Container guias-id3-db-1 Stopped 
 Container guias-id3-db-1 Removing 
 Container guias-id3-db-1 Removed 
 Volume guias-id3_datos Removing 
 Volume guias-id3_claves Removing 
 Network guias-id3_default Removing 
 Image guias-id3-panel:latest Removing 
 Image guias-id3-api:latest Removing 
 Volume guias-id3_datos Removed 
 Volume guias-id3_claves Removed 
 Network guias-id3_default Removed 
 Image guias-id3-panel:latest Removed 
 Image guias-id3-api:latest Removed 
```

