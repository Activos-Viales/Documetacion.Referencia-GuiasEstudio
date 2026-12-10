# PdC-5 · SALIDA · el tramo en el mapa

**Qué se corrió.** `pruebas/probar.sh` entero, con el sistema de ID-3 desde cero en el proyecto `guias-pdc5` (volúmenes vacíos), y la falla provocada de la capa a mano. El guion termina con la baja de todo: `down -v --rmi local`. Fecha: 2026-12-10, de 05:06 a 05:15 (UTC−3). Resultado: **`rc final: 0`**, con todo en verde.

**El recuento:**
- el sistema: 26 comparaciones, 26 ✓ y 0 ✗;
- la falla provocada (el panel con la capa a mano): rojo en M1 y en M3, y coincide en M2;
- EJ-N5.13: 19 de 19 en verde, y el `rc` de `dotnet test`, 0.

**Lo nuevo respecto de la corrida anterior** (más abajo, en su propia sección). Son 26 comparaciones y no 23: salen las dos que contaban EJ-N5.13 («13» y «6 6») y entran cinco (una en M2, dos en la sección 5 y dos en la 6).
- **M2, la línea.** Las coordenadas del GeoJSON que publica la API se comparan con `ST_AsGeoJSON("Geometria")` de la base: `[[-58.3,-34.65],[-58.27,-34.67],[-58.25,-34.7]]` en las dos.
- **Sección 5, la cuenta de consulta no escribe.** Con `tramos_consulta`, un `UPDATE "Tramos" SET "DadoDeBaja" = false` sobre el tramo dado de baja: `ERROR:  permission denied for table Tramos`, y la fila sigue con `DadoDeBaja = t`.
- **Sección 6, EJ-N5.13.** Se espera 19 en verde y 0 en rojo, y el `rc` de `dotnet test` en 0. Una sola roja deja un ✗ en el recuento y el `rc final` en 1. La prueba de la cuenta de consulta de EJ-N5.13 ya no choca con el conjunto de ejemplo: su baja usa `RN99980510`.

Estas comprobaciones se vieron en verde. En esta corrida no se provocó su rojo: ni un permiso de escritura de más para la cuenta de consulta, ni una capa de la API con otra línea. El rojo de EJ-N5.13 sí se vio, en la corrida anterior: 13 de 19.

**El árbol que corrió.** El árbol de trabajo de la punta de la rama, `HEAD` = `ec0b2e6`, con estos cambios encima:
- `pruebas/probar.sh` de esta carpeta, con las tres comprobaciones de arriba;
- en ID-3 (`sistema/`), `compose.yaml` y los dos `Dockerfile`, con las imágenes por etiqueta y digest, y su `README.md`;
- en EJ-N5.13, el código de la baja de `LaCuentaDeConsultaTests` y su `README.md`.

Fuera de eso cambiaron pruebas y guiones de ID-1 y de otros ejemplos que esta prueba no monta ni compila. Las imágenes de la API y de los paneles pueden haber tomado pasos de la caché de una construcción sin caché de ID-3 de minutos antes. Las claves se generaron para la corrida, fuera del clon, y no aparecen abajo: el guion escribe «…» en su lugar.

**Entorno.** Las mismas imágenes y los mismos digest de la tabla de la corrida anterior. La sección 7 de la salida los lista.

**La orden**, desde esta carpeta y con el archivo de variables de ID-3 fuera del repositorio. Sus puertos, 8090 y 8091, los reemplaza la prueba por 8092 y 8093:

```bash
bash pruebas/probar.sh ../../../../id3.env
```

```text
### 0 · antes de empezar: el proyecto guias-pdc5 no existe
$ docker compose version
Docker Compose version v5.8.1
contenedores y volúmenes de guias-pdc5: 0
2026-12-10T08:06:53Z

### 1 · el sistema de ID-3 desde cero, más el panel con la capa a mano
$ docker compose -p guias-pdc5 --env-file <archivo> -f ../../ID-3-Tramo-En-El-Mapa/sistema/compose.yaml -f ../../ID-3-Tramo-En-El-Mapa/sistema/pruebas/cuentas-de-prueba.yaml -f compose.pdc5.yaml --profile falla up -d --build --wait
(los pasos de las imágenes, de la salida de la construcción; los repetidos de panel-a-mano, que es la misma imagen, se omiten)
[api build 1/5] FROM mcr.microsoft.com/dotnet/sdk:10.0.403@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e
[api build 2/5] WORKDIR /src
[api build 3/5] COPY . .
[api build 4/5] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj
[api build 5/5] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj -c Release -o /app --no-restore
[api stage-1 1/4] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
[api stage-1 2/4] WORKDIR /app
[api stage-1 3/4] COPY --from=build /app .
[api stage-1 4/4] RUN mkdir /claves && chown 1654 /claves
[panel build 2/5] WORKDIR /src
[panel build 3/7] COPY . .
[panel build 4/7] COPY --from=bundles /src/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/
[panel build 5/7] COPY --from=bundles /src/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/
[panel build 6/7] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj
[panel build 7/7] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj -c Release -o /app --no-restore
[panel bundles 2/6] WORKDIR /src
[panel bundles 3/6] COPY Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/
[panel bundles 4/6] COPY Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/
[panel bundles 5/6] RUN cd Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci --no-audit --no-fund && npm run build
[panel bundles 6/6] RUN cd Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci --no-audit --no-fund && npm run build
[panel stage-1 1/4] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
[panel stage-1 2/4] WORKDIR /app
[panel stage-2 3/4] COPY --from=build /app .
[panel stage-2 4/4] RUN mkdir /claves && chown 1654 /claves
Volume guias-pdc5_datos Created
Volume guias-pdc5_claves Created
Network guias-pdc5_default Created
Container guias-pdc5-db-1 Created
Container guias-pdc5-api-1 Created
Container guias-pdc5-capa-a-mano-1 Created
Container guias-pdc5-panel-1 Created
Container guias-pdc5-panel-a-mano-1 Created
Container guias-pdc5-db-1 Healthy
Container guias-pdc5-capa-a-mano-1 Healthy
Container guias-pdc5-db-1 Healthy
Container guias-pdc5-panel-a-mano-1 Healthy
Container guias-pdc5-panel-1 Healthy
Container guias-pdc5-api-1 Healthy
rc=0
la API y el panel contestaron al intento 1
api running 127.0.0.1:8092->8080/tcp
capa-a-mano running 
db running 5432/tcp
panel running 127.0.0.1:8093->8080/tcp
panel-a-mano running 8080/tcp
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8092/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
COMPRUEBA ✓ la cuenta carga ingresa: «204»
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8092/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
COMPRUEBA ✓ la cuenta consulta ingresa: «204»

### 2 · E1 · la persona de carga da de alta RN99990050 por la API: nace sin dibujo
$ curl -b <sesión de carga> -i -X POST http://127.0.0.1:8092/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":80,"progresivaDestinoKm":91.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Thu, 10 Dec 2026 08:08:31 GMT
Server: Kestrel
Location: http://127.0.0.1:8092/api/tramos/a03bcec5-19c4-482c-8a85-5415e1c0e24c


HTTP 201
COMPRUEBA ✓ el alta por la API: «201»
id del tramo, el que dio la base: a03bcec5-19c4-482c-8a85-5415e1c0e24c
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | f | carga | carga | 2026-12-10 08:08:32.307826+00 | 
(1 row)
COMPRUEBA ✓ en la base, sin dibujo y a nombre de la persona de carga: «carga »

#### M1-alta · la capa de la API y lo que dibuja Leaflet (se espera: -)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200
COMPRUEBA ✓ M1-alta · los tramos de la capa publicada (GET /api/capa): «-»
$ docker compose run --rm navegador-pdc5 M1-alta 
Chromium 151.0.7922.34 · momento M1-alta
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 0
  [sistema] líneas de Leaflet: 0 · tocadas, dicen: (ninguna)
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
RESULTADO sistema 0 - 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M1-alta · el mapa del sistema dibuja: «-»
COMPRUEBA ✓ M1-alta · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M1-alta · el mapa con la capa a mano dibuja «RN99990050», y se esperaba «-»: ROJO

### 3 · E3 · el técnico lo dibuja desde QGIS, con su cuenta
$ docker compose run --rm -e TRAMO=RN99990050 qgis
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 24 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990050 · (sin dibujo) · alta carga · modificación carga 2026-12-10 08:08:32 UTC
1 · dibujar la línea de RN99990050
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 1 geometries were changed.
2 · falla provocada: llevar RN99990050 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990050 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    
después:
  RN99990050 · LineString (-58.3 -34.65, -58.27 -34.67, -58.25 -34.7) · alta carga · modificación tramos_tecnico 2026-12-10 08:10:06 UTC
resultado del técnico: como se esperaba
COMPRUEBA ✓ QGIS hizo lo esperado (rc del contenedor): «0»
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | f | carga | tramos_tecnico | 2026-12-10 08:10:06.964513+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)
COMPRUEBA ✓ en la base, el dibujo firmado por el técnico: «tramos_tecnico LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)»
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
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
        "id": "a03bcec5-19c4-482c-8a85-5415e1c0e24c",
        "codigo": "RN99990050",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200
COMPRUEBA ✓ la capa trae el tramo con el id que dio la base en el alta: «1»

#### M2-dibujo · la capa de la API y lo que dibuja Leaflet (se espera: RN99990050)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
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
        "id": "a03bcec5-19c4-482c-8a85-5415e1c0e24c",
        "codigo": "RN99990050",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200
COMPRUEBA ✓ M2-dibujo · los tramos de la capa publicada (GET /api/capa): «RN99990050»
$ docker compose run --rm navegador-pdc5 M2-dibujo captura
Chromium 151.0.7922.34 · momento M2-dibujo
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [sistema] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
  [sistema] captura: capturas/M2-dibujo-sistema.png
RESULTADO sistema 1 RN99990050 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
  [capa-a-mano] captura: capturas/M2-dibujo-capa-a-mano.png
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M2-dibujo · el mapa del sistema dibuja: «RN99990050»
COMPRUEBA ✓ M2-dibujo · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M2-dibujo · el mapa con la capa a mano dibuja «RN99990050»: coincide con lo esperado; en este momento, solo, no se distingue

#### M2-dibujo · la línea de la capa publicada, contra la de la base
$ (tramos_consulta) psql -c 'SELECT ST_AsGeoJSON("Geometria") AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Geometria
{"type":"LineString","coordinates":[[-58.3,-34.65],[-58.27,-34.67],[-58.25,-34.7]]}
(1 row)
las coordenadas, en la capa: [[-58.3,-34.65],[-58.27,-34.67],[-58.25,-34.7]]
las coordenadas, en la base: [[-58.3,-34.65],[-58.27,-34.67],[-58.25,-34.7]]
COMPRUEBA ✓ M2-dibujo · la línea de la capa publicada es la de la base (ST_AsGeoJSON): «[[-58.3,-34.65],[-58.27,-34.67],[-58.25,-34.7]]»

### 4 · la baja lógica: la cuenta de consulta no puede; la persona de carga sí
$ curl -b <sesión de consulta> -X DELETE http://127.0.0.1:8092/api/tramos/a03bcec5-19c4-482c-8a85-5415e1c0e24c
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-6c9b11a2baeadad190f07b51e776b10a-c063d3f36a701017-00"}
HTTP 403
COMPRUEBA ✓ la cuenta de consulta da de baja: «403»
$ curl -b <sesión de carga> -X DELETE http://127.0.0.1:8092/api/tramos/a03bcec5-19c4-482c-8a85-5415e1c0e24c

HTTP 204
COMPRUEBA ✓ la persona de carga da de baja: «204»
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/tramos/a03bcec5-19c4-482c-8a85-5415e1c0e24c
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-c58b57e1dfb4d07041ded667450cf592-404620e23e4bcfdc-00"}
HTTP 404
COMPRUEBA ✓ el tramo dado de baja, en las consultas: «404»

#### M3-baja · la capa de la API y lo que dibuja Leaflet (se espera: -)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200
COMPRUEBA ✓ M3-baja · los tramos de la capa publicada (GET /api/capa): «-»
$ docker compose run --rm navegador-pdc5 M3-baja captura
Chromium 151.0.7922.34 · momento M3-baja
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 0
  [sistema] líneas de Leaflet: 0 · tocadas, dicen: (ninguna)
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
  [sistema] captura: capturas/M3-baja-sistema.png
RESULTADO sistema 0 - 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
  [capa-a-mano] captura: capturas/M3-baja-capa-a-mano.png
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M3-baja · el mapa del sistema dibuja: «-»
COMPRUEBA ✓ M3-baja · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M3-baja · el mapa con la capa a mano dibuja «RN99990050», y se esperaba «-»: ROJO

### 5 · …y sigue en la base, con quién lo dio de baja y cuándo
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | t | carga | carga | 2026-12-10 08:10:44.758439+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)
COMPRUEBA ✓ la fila sigue: baja, autor de la baja y el dibujo: «t carga LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)»
fecha de la modificación: tras el dibujo 2026-12-10 08:10:06.964513+00 · tras la baja 2026-12-10 08:10:44.758439+00
$ (tramos_consulta) psql -c 'SELECT '2026-12-10 08:10:44.758439+00'::timestamptz > '2026-12-10 08:10:06.964513+00'::timestamptz AS "la baja es posterior al dibujo"'
la baja es posterior al dibujo
t
(1 row)
COMPRUEBA ✓ la fecha de la baja es posterior a la del dibujo: «t»
la cuenta de consulta lee la tabla entera, pero no escribe: intenta deshacer la baja
$ (tramos_consulta) psql -c 'UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99990050''
ERROR:  permission denied for table Tramos
COMPRUEBA ✓ la cuenta de consulta no deshace la baja en la base (UPDATE): «permission denied for table Tramos»
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | t | carga | carga | 2026-12-10 08:10:44.758439+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)
COMPRUEBA ✓ después del intento, la fila sigue dada de baja: «t»

### 6 · las pruebas de base de EJ-N5.13, contra la base de guias-pdc5
$ docker compose run --rm pruebas-bloques    # dotnet test EJ-N5.13-Casos-Bloques.slnx --filter TestCategory=Base
(sin los renglones de la pila de llamadas: «at …»)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 56 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 56 ms).
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc [/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/EJ-N5.13-Casos-Bloques.slnx]
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 16.57 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj (in 16.57 sec).
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.AspNetCore.Identity.EntityFrameworkCore' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
/repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj : warning NU1902: Package 'Microsoft.Extensions.Identity.Core' 10.0.12 has a known moderate severity vulnerability, https://github.com/advisories/GHSA-47j5-f64q-w7xc
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.13.Tramos.Bloques.Tests -> /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"
UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"
  Passed QGIS_no_da_de_alta_un_codigo_que_ya_existe [278 ms]
  Passed QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro [1 ms]
SELECT "Incompleto" FROM capa_tramos WHERE "Id" = '3f1c2a10-0000-4000-8000-000000000120' → True
SELECT count(*) FROM capa_tramos WHERE "Codigo" = 'RN99980510' → 0
SELECT count(*) FROM "Tramos" WHERE "Codigo" = 'RN99980510' → 1
INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm") VALUES (gen_random_uuid(), 1, 0, 1) → SqlState 42501: permission denied for table Tramos
UPDATE "Tramos" SET "DadoDeBaja" = false WHERE "Codigo" = 'RN99980510' → SqlState 42501: permission denied for table Tramos
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990020' → SqlState 42501: permission denied for table Tramos
UPDATE "Bacheos" SET "Estado" = 1 → SqlState 42501: permission denied for table Bacheos
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
  Passed La_capa_marca_el_tramo_al_que_le_falta_un_dato [12 ms]
  Passed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [5 ms]
  Passed No_da_de_alta_un_tramo [1 ms]
  Passed No_deshace_una_baja [< 1 ms]
  Passed No_borra_un_tramo [< 1 ms]
  Passed No_cambia_un_bacheo [1 ms]
  Passed No_borra_un_tramo [2 ms]
  Passed No_da_de_baja [1 ms]
  Passed No_cambia_la_superficie [< 1 ms]
UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia
INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)
SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico
NUnit Adapter 5.0.0.0: Test execution complete
  Passed No_firma_por_otro [< 1 ms]
  Passed No_carga_bacheos [< 1 ms]
  Passed No_apaga_la_regla_de_la_provincia [416 ms]
  Passed QGIS_no_mueve_una_linea_afuera [1 ms]
  Passed QGIS_no_dibuja_un_tramo_afuera [1 ms]
  Passed La_aplicacion_no_da_de_alta_un_tramo_afuera [12 ms]
  Passed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [7 ms]
  Passed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [1 ms]
Test Run Successful.
Total tests: 19
     Passed: 19
 Total time: 3.2626 Seconds
rc de dotnet test: 0
COMPRUEBA ✓ EJ-N5.13: rc de dotnet test: «0»
COMPRUEBA ✓ EJ-N5.13: las que pasan y las que fallan: «19 0»

### 7 · el recuento
el sistema: 26 ✓ y 0 ✗
la falla provocada (el panel con la capa a mano): ROJO en 2 de 3 momentos (se espera en 2: M1-alta y M3-baja)
$ docker image inspect … (las imágenes que usó la prueba)
postgis/postgis:18-3.7 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
qgis/qgis:3.44.16-noble ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
mcr.microsoft.com/dotnet/sdk:10.0.403 ["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
mcr.microsoft.com/dotnet/aspnet:10.0.14 ["mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c"]
mcr.microsoft.com/playwright:v1.62.1-noble ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
node:22-alpine ["node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a"]
rc final: 0

### 8 · todo abajo: contenedores, red, volúmenes e imágenes del proyecto
$ docker compose -p guias-pdc5 … down -v --rmi local
Container guias-pdc5-panel-1 Removed 
Container guias-pdc5-panel-a-mano-1 Removed 
Container guias-pdc5-capa-a-mano-1 Removed 
Container guias-pdc5-api-1 Removed 
Container guias-pdc5-db-1 Removed 
Volume guias-pdc5_datos Removed 
Volume guias-pdc5_claves Removed 
Network guias-pdc5_default Removed 
Image guias-pdc5-panel-a-mano:latest Removed 
Image guias-pdc5-panel:latest Removed 
Image guias-pdc5-api:latest Removed 
quedan: 0 contenedores, 0 volúmenes, 0 imágenes
```

## Las capturas (de esta corrida)

- `capturas/M2-dibujo-sistema.png` y `capturas/M2-dibujo-capa-a-mano.png`: los dos mapas tras el dibujo. Muestran la misma línea, y al tocarla el acuse dice «tocado: RN99990050».
- `capturas/M3-baja-sistema.png`: el mapa del sistema tras la baja, sin ningún tramo. Arriba está la lista de tramos sin dibujo del conjunto de ejemplo; en el ancho de la página no entra, y la captura se ensancha.
- `capturas/M3-baja-capa-a-mano.png`: el panel con la capa a mano tras la baja. Sigue dibujando el tramo: es la falla provocada.

## La corrida anterior: 2026-12-10, de 01:58 a 02:00, sobre la etiqueta `id1-i5`

Queda como pasó. EJ-N5.13 pasaba 13 de 19, y el `rc final: 0` de entonces daba por buenas las seis rojas.

**Qué se corrió.** `pruebas/probar.sh` entero, con el sistema de ID-3 desde cero en el proyecto `guias-pdc5` (volúmenes vacíos). El guion termina con la baja de todo: `down -v --rmi local`. Fecha: 2026-12-10, de 01:58 a 02:00 (UTC−3). Resultado: **`rc final: 0`**.

**El recuento:**
- el sistema: 23 comparaciones, 23 ✓ y 0 ✗;
- la falla provocada (el panel con la capa a mano): rojo en M1 y en M3, y coincide en M2;
- EJ-N5.13: 13 de 19 en verde, y las 6 de `LaCuentaDeConsultaTests` en rojo en su preparación. La causa está en la sección 6.

**La base del sistema.** Es la de ID-3 (`../../ID-3-Tramo-En-El-Mapa/sistema/`). El árbol que corrió es el repositorio entero en la etiqueta `id1-i5`, con `sistema/` de ID-3 y esta carpeta encima: el código de ID-1 y el de los ejemplos que se usan por su ruta son los de esa etiqueta, no los de la punta de la rama. Las claves se generaron para la corrida, fuera del clon, y no aparecen abajo: el guion escribe «…» en su lugar.

**Entorno.**

| Pieza | Versión | Digest |
| --- | --- | --- |
| Base | `postgis/postgis:18-3.7` | `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269` |
| SDK (compila la API y el panel; corre EJ-N5.13) | `mcr.microsoft.com/dotnet/sdk:10.0.403` | `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e` |
| Imagen final de la API y de los dos paneles | `mcr.microsoft.com/dotnet/aspnet:10.0.14` | `sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c` |
| Bundles del mapa y la capa a mano | `node:22-alpine` (Node 22.23.5), Leaflet 1.9.4 | `sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` |
| El técnico | `qgis/qgis:3.44.16-noble`, sin pantalla | `sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c` |
| Navegador | `mcr.microsoft.com/playwright:v1.62.1-noble` (Chromium 151.0.7922.34), `playwright-core` 1.62.1 | `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e` |
| Compose | Docker Compose v5.8.1 | — |

### La orden

Desde esta carpeta, con el archivo de variables de ID-3 fuera del repositorio:

```bash
bash pruebas/probar.sh ../../../../id3.env
```

El archivo de la corrida traía los puertos de ID-3 (8090 y 8091). La prueba los reemplaza por 8092 y 8093, como se ve en la sección 1.

### Lo que muestra

- **Sección 1.** El sistema sube desde cero y el panel con la capa a mano sube al lado. La construcción tomó de la caché del constructor los pasos que ya estaban hechos, así que la lista de pasos que se ve es parcial. Lo que se construyó y lo que subió está completo.
- **M1 · tras el alta.** El tramo nace por la API, sin dibujo. La capa y el mapa del sistema no lo traen. El panel con la capa a mano lo dibuja: **ROJO**.
- **Sección 3.** El técnico lo dibuja desde QGIS y la base firma el cambio con `tramos_tecnico`. La línea que sale de la provincia la rechaza la base al guardar.
- **M2 · tras el dibujo.** La capa de la API trae el tramo con el id que dio la base en el alta. Los dos mapas dibujan `RN99990050`: en este momento, la capa a mano no se distingue.
- **M3 · tras la baja.** La cuenta de consulta no puede dar de baja (403) y la de carga sí (204). El tramo sale de las consultas (404), de la capa y del mapa del sistema. El panel con la capa a mano lo sigue dibujando: **ROJO**.
- **Sección 5.** La fila sigue en la base, con `DadoDeBaja = t`, la baja firmada por `carga`, el dibujo intacto y una fecha posterior a la del dibujo.
- **Sección 6.** Las pruebas de EJ-N5.13, contra esta misma base. Las 13 que no dependen del conjunto de datos pasan. Las 6 de `LaCuentaDeConsultaTests` fallan antes de mirar la base. Su preparación da de alta `RN99980110`, y ese código ya está en el conjunto de ejemplo con que ID-1 siembra el sistema (el de EJ-N4.20). La aplicación responde «Ya existe un tramo con el código RN99980110». La prueba las cuenta aparte y comprueba que las seis fallan por eso y no por otra cosa.

```text
### 0 · antes de empezar: el proyecto guias-pdc5 no existe
$ docker compose version
Docker Compose version v5.8.1
contenedores y volúmenes de guias-pdc5: 0
2026-12-10T04:58:36Z

### 1 · el sistema de ID-3 desde cero, más el panel con la capa a mano
$ docker compose -p guias-pdc5 --env-file <archivo> -f ../../ID-3-Tramo-En-El-Mapa/sistema/compose.yaml -f ../../ID-3-Tramo-En-El-Mapa/sistema/pruebas/cuentas-de-prueba.yaml -f compose.pdc5.yaml --profile falla up -d --build --wait
(los pasos de las imágenes, de la salida de la construcción; los repetidos de panel-a-mano, que es la misma imagen, se omiten)
[api build 3/5] COPY . .
[api build 4/5] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj
[api build 5/5] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.WebAPI/ID-3.Tramos.WebAPI.csproj -c Release -o /app --no-restore
[api stage-1 3/4] COPY --from=build /app .
[api stage-1 4/4] RUN mkdir /claves && chown 1654 /claves
[panel build 2/5] WORKDIR /src
[panel build 3/7] COPY . .
[panel build 4/7] COPY --from=bundles /src/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/
[panel build 5/7] COPY --from=bundles /src/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/dist/
[panel build 6/7] RUN dotnet restore Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj
[panel build 7/7] RUN dotnet publish Integracion/ID-3-Tramo-En-El-Mapa/sistema/src/ID-3.Tramos.Panel/ID-3.Tramos.Panel.csproj -c Release -o /app --no-restore
[panel bundles 2/6] WORKDIR /src
[panel bundles 3/6] COPY Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/ Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/
[panel bundles 4/6] COPY Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/ Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/
[panel bundles 5/6] RUN cd Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci --no-audit --no-fund && npm run build
[panel bundles 6/6] RUN cd Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci --no-audit --no-fund && npm run build
[panel stage-1 1/4] FROM mcr.microsoft.com/dotnet/aspnet:10.0.14@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c
[panel stage-1 2/4] WORKDIR /app
[panel stage-2 3/4] COPY --from=build /app .
Volume guias-pdc5_claves Created
Volume guias-pdc5_datos Created
Network guias-pdc5_default Created
Container guias-pdc5-db-1 Created
Container guias-pdc5-api-1 Created
Container guias-pdc5-panel-1 Created
Container guias-pdc5-capa-a-mano-1 Created
Container guias-pdc5-panel-a-mano-1 Created
Container guias-pdc5-db-1 Healthy
Container guias-pdc5-capa-a-mano-1 Healthy
Container guias-pdc5-panel-a-mano-1 Healthy
Container guias-pdc5-panel-1 Healthy
Container guias-pdc5-api-1 Healthy
Container guias-pdc5-db-1 Healthy
rc=0
la API y el panel contestaron al intento 1
api running 127.0.0.1:8092->8080/tcp
capa-a-mano running 
db running 5432/tcp
panel running 127.0.0.1:8093->8080/tcp
panel-a-mano running 8080/tcp
$ curl -c <sesión de carga> -X POST http://127.0.0.1:8092/api/cuentas/ingreso -d '{"usuario":"carga","clave":"…"}'
COMPRUEBA ✓ la cuenta carga ingresa: «204»
$ curl -c <sesión de consulta> -X POST http://127.0.0.1:8092/api/cuentas/ingreso -d '{"usuario":"consulta","clave":"…"}'
COMPRUEBA ✓ la cuenta consulta ingresa: «204»
$ docker compose run --rm navegador-modulos
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice

### 2 · E1 · la persona de carga da de alta RN99990050 por la API: nace sin dibujo
$ curl -b <sesión de carga> -i -X POST http://127.0.0.1:8092/api/tramos -H Content-Type: application/json -d {"codigo":"RN99990050","superficie":"Pavimentada","progresivaOrigenKm":80,"progresivaDestinoKm":91.5}
HTTP/1.1 201 Created
Content-Length: 0
Date: Thu, 10 Dec 2026 04:59:04 GMT
Server: Kestrel
Location: http://127.0.0.1:8092/api/tramos/01b6ae24-9f2d-4c61-9d1e-093a0467642a


HTTP 201
COMPRUEBA ✓ el alta por la API: «201»
id del tramo, el que dio la base: 01b6ae24-9f2d-4c61-9d1e-093a0467642a
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | f | carga | carga | 2026-12-10 04:59:04.782064+00 | 
(1 row)
COMPRUEBA ✓ en la base, sin dibujo y a nombre de la persona de carga: «carga »

#### M1-alta · la capa de la API y lo que dibuja Leaflet (se espera: -)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200
COMPRUEBA ✓ M1-alta · los tramos de la capa publicada (GET /api/capa): «-»
$ docker compose run --rm navegador-pdc5 M1-alta 
Chromium 151.0.7922.34 · momento M1-alta
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 0
  [sistema] líneas de Leaflet: 0 · tocadas, dicen: (ninguna)
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
RESULTADO sistema 0 - 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M1-alta · el mapa del sistema dibuja: «-»
COMPRUEBA ✓ M1-alta · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M1-alta · el mapa con la capa a mano dibuja «RN99990050», y se esperaba «-»: ROJO

### 3 · E3 · el técnico lo dibuja desde QGIS, con su cuenta
$ docker compose run --rm -e TRAMO=RN99990050 qgis
QStandardPaths: XDG_RUNTIME_DIR not set, defaulting to '/tmp/runtime-ubuntu'
cuenta de la conexión (PGUSER): tramos_tecnico
Tramos · proveedor postgres · válida True · SRC EPSG:4326 · tipo LineString · 24 elementos
lo que QGIS ofrece con esta cuenta: Add Features, Change Attribute Values, Fast Access to Features at ID, Change Geometries, Presimplify Geometries, Presimplify Geometries with Validity Check, Simultaneous Geometry and Attribute Updates, Transactions, Curved Geometries
antes:
  RN99990050 · (sin dibujo) · alta carga · modificación carga 2026-12-10 04:59:04 UTC
1 · dibujar la línea de RN99990050
    QGIS acepta el cambio en la capa: True · commitChanges: True
     SUCCESS: 1 geometries were changed.
2 · falla provocada: llevar RN99990050 hasta fuera de la provincia
    QGIS acepta el cambio en la capa: True · commitChanges: False
     ERROR: 1 geometries not changed.
     
  Provider errors:
         PostGIS error while changing geometry values: ERROR:  el tramo RN99990050 queda fuera de la provincia
    HINT:  La línea tiene que quedar entera dentro del límite de la provincia.
    CONTEXT:  PL/pgSQL function tramos_dentro_de_la_provincia() line 5 at RAISE
    
después:
  RN99990050 · LineString (-58.3 -34.65, -58.27 -34.67, -58.25 -34.7) · alta carga · modificación tramos_tecnico 2026-12-10 04:59:18 UTC
resultado del técnico: como se esperaba
COMPRUEBA ✓ QGIS hizo lo esperado (rc del contenedor): «0»
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | f | carga | tramos_tecnico | 2026-12-10 04:59:18.149191+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)
COMPRUEBA ✓ en la base, el dibujo firmado por el técnico: «tramos_tecnico LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)»
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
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
        "id": "01b6ae24-9f2d-4c61-9d1e-093a0467642a",
        "codigo": "RN99990050",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200
COMPRUEBA ✓ la capa trae el tramo con el id que dio la base en el alta: «1»

#### M2-dibujo · la capa de la API y lo que dibuja Leaflet (se espera: RN99990050)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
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
        "id": "01b6ae24-9f2d-4c61-9d1e-093a0467642a",
        "codigo": "RN99990050",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 7332.7
      }
    }
  ]
}

HTTP 200
COMPRUEBA ✓ M2-dibujo · los tramos de la capa publicada (GET /api/capa): «RN99990050»
$ docker compose run --rm navegador-pdc5 M2-dibujo captura
Chromium 151.0.7922.34 · momento M2-dibujo
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [sistema] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
  [sistema] captura: capturas/M2-dibujo-sistema.png
RESULTADO sistema 1 RN99990050 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
  [capa-a-mano] captura: capturas/M2-dibujo-capa-a-mano.png
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M2-dibujo · el mapa del sistema dibuja: «RN99990050»
COMPRUEBA ✓ M2-dibujo · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M2-dibujo · el mapa con la capa a mano dibuja «RN99990050»: coincide con lo esperado; en este momento, solo, no se distingue

### 4 · la baja lógica: la cuenta de consulta no puede; la persona de carga sí
$ curl -b <sesión de consulta> -X DELETE http://127.0.0.1:8092/api/tramos/01b6ae24-9f2d-4c61-9d1e-093a0467642a
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403,"traceId":"00-ef47b0de1a88c3a18c55e9e3000fc3a0-b5e36c9db7a35bb5-00"}
HTTP 403
COMPRUEBA ✓ la cuenta de consulta da de baja: «403»
$ curl -b <sesión de carga> -X DELETE http://127.0.0.1:8092/api/tramos/01b6ae24-9f2d-4c61-9d1e-093a0467642a

HTTP 204
COMPRUEBA ✓ la persona de carga da de baja: «204»
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/tramos/01b6ae24-9f2d-4c61-9d1e-093a0467642a
{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"Not Found","status":404,"traceId":"00-6a3e5a4e9634b3da0daa045825355b0c-d440d072832f276d-00"}
HTTP 404
COMPRUEBA ✓ el tramo dado de baja, en las consultas: «404»

#### M3-baja · la capa de la API y lo que dibuja Leaflet (se espera: -)
$ curl -b <sesión de consulta> http://127.0.0.1:8092/api/capa
{
  "type": "FeatureCollection",
  "features": []
}

HTTP 200
COMPRUEBA ✓ M3-baja · los tramos de la capa publicada (GET /api/capa): «-»
$ docker compose run --rm navegador-pdc5 M3-baja captura
Chromium 151.0.7922.34 · momento M3-baja
  [sistema] http://panel:8080/mapa · cuenta consulta · Tramos enviados al mapa: 0
  [sistema] líneas de Leaflet: 0 · tocadas, dicen: (ninguna)
  [sistema] pedidos a otro servidor, cortados antes de salir: 0 {}
  [sistema] captura: capturas/M3-baja-sistema.png
RESULTADO sistema 0 - 0
  [capa-a-mano] http://panel-a-mano:8080/mapa · cuenta consulta · Tramos enviados al mapa: 1
  [capa-a-mano] líneas de Leaflet: 1 · tocadas, dicen: RN99990050
  [capa-a-mano] pedidos a otro servidor, cortados antes de salir: 0 {}
  [capa-a-mano] captura: capturas/M3-baja-capa-a-mano.png
RESULTADO capa-a-mano 1 RN99990050 0
COMPRUEBA ✓ M3-baja · el mapa del sistema dibuja: «-»
COMPRUEBA ✓ M3-baja · el mapa del sistema no pidió nada a otro servidor: «0»
FALLA PROVOCADA · M3-baja · el mapa con la capa a mano dibuja «RN99990050», y se esperaba «-»: ROJO

### 5 · …y sigue en la base, con quién lo dio de baja y cuándo
$ (tramos_consulta) psql -c 'SELECT "Codigo", "DadoDeBaja", "AutorDelAlta", "AutorDeLaModificacion", "FechaDeModificacion", ST_AsText("Geometria", 5) AS "Geometria" FROM "Tramos" WHERE "Codigo" = 'RN99990050''
Codigo | DadoDeBaja | AutorDelAlta | AutorDeLaModificacion | FechaDeModificacion | Geometria
RN99990050 | t | carga | carga | 2026-12-10 04:59:28.54368+00 | LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)
(1 row)
COMPRUEBA ✓ la fila sigue: baja, autor de la baja y el dibujo: «t carga LINESTRING(-58.3 -34.65,-58.27 -34.67,-58.25 -34.7)»
fecha de la modificación: tras el dibujo 2026-12-10 04:59:18.149191+00 · tras la baja 2026-12-10 04:59:28.54368+00
$ (tramos_consulta) psql -c 'SELECT '2026-12-10 04:59:28.54368+00'::timestamptz > '2026-12-10 04:59:18.149191+00'::timestamptz AS "la baja es posterior al dibujo"'
la baja es posterior al dibujo
t
(1 row)
COMPRUEBA ✓ la fecha de la baja es posterior a la del dibujo: «t»

### 6 · las pruebas de base de EJ-N5.13, contra la base de guias-pdc5
$ docker compose run --rm pruebas-bloques    # dotnet test EJ-N5.13-Casos-Bloques.slnx --filter TestCategory=Base
(sin los renglones de la pila de llamadas: «at …»)
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
  Determining projects to restore...
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Domain/EJ-N3.15.Tramos.Domain.csproj (in 59 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Application/EJ-N3.15.Tramos.Application.csproj (in 60 ms).
  Restored /repo/Ejemplos/01-Clean/EJ-N3.15-Autor-Sin-Suplantacion/src/EJ-N3.15.Tramos.Infrastructure/EJ-N3.15.Tramos.Infrastructure.csproj (in 5.34 sec).
  Restored /repo/Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/tests/EJ-N5.13.Tramos.Bloques.Tests/EJ-N5.13.Tramos.Bloques.Tests.csproj (in 5.36 sec).
  EJ-N3.15.Tramos.Domain -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Domain/debug/Tramos.Domain.dll
  EJ-N3.15.Tramos.Application -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Application/debug/Tramos.Application.dll
  EJ-N3.15.Tramos.Infrastructure -> /tmp/artefactos/bin/EJ-N3.15.Tramos.Infrastructure/debug/Tramos.Infrastructure.dll
  EJ-N5.13.Tramos.Bloques.Tests -> /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
Test run for /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
NUnit Adapter 5.0.0.0: Test execution started
Running selected tests in /tmp/artefactos/bin/EJ-N5.13.Tramos.Bloques.Tests/debug/Tramos.Bloques.Tests.dll
   NUnit3TestExecutor discovered 19 of 19 NUnit test cases using Current Discovery mode, Non-Explicit run
INSERT INTO "Tramos" ("Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 'RN99990020', 'RN9999', 1, 60, 61, 'qgis', 'qgis') → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"
UPDATE "Tramos" SET "Codigo" = 'RN99990020' WHERE "Codigo" = 'RN99990030' → SqlState 23505: duplicate key value violates unique constraint "IX_Tramos_Codigo"
Setup failed for test fixture Tramos.Bloques.Tests.LaCuentaDeConsultaTests
Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
DELETE FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
  Passed QGIS_no_da_de_alta_un_codigo_que_ya_existe [116 ms]
  Passed QGIS_no_le_pone_a_un_tramo_el_codigo_de_otro [6 ms]
  Failed La_capa_marca_el_tramo_al_que_le_falta_un_dato [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Failed La_capa_publicada_no_muestra_la_baja_y_la_tabla_si [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Failed No_da_de_alta_un_tramo [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Failed No_deshace_una_baja [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Failed No_borra_un_tramo [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Failed No_cambia_un_bacheo [625 ms]
  Error Message:
   OneTimeSetUp: Tramos.Domain.DomainException : Ya existe un tramo con el código RN99980110.
  Passed No_borra_un_tramo [2 ms]
UPDATE "Tramos" SET "DadoDeBaja" = true WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
UPDATE "Tramos" SET "Superficie" = 2 WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
UPDATE "Tramos" SET "AutorDeLaModificacion" = 'ana.carga' WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Tramos
INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") SELECT gen_random_uuid(), "Id", 41, 2, 1 FROM "Tramos" WHERE "Codigo" = 'RN99990210' → SqlState 42501: permission denied for table Bacheos
ALTER TABLE "Tramos" DISABLE TRIGGER "TR_Tramos_Provincia" → SqlState 42501: must be owner of table Tramos
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326) WHERE "Codigo" = 'RN99990030' → SqlState 23514: el tramo RN99990030 queda fuera de la provincia
INSERT INTO "Tramos" ("Id", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "Geometria", "AutorDelAlta", "AutorDeLaModificacion") VALUES (gen_random_uuid(), 2, 0, 3, ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326), 'qgis', 'qgis') → SqlState 23514: el tramo (sin código) queda fuera de la provincia
INSERT INTO "Tramos" ("Id", "Codigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm", "RutaCodigo", "AutorDelAlta", "AutorDeLaModificacion", "Geometria") VALUES (gen_random_uuid(), 'RH00010410', 1, 0, 5, 'RH0001', 'ana.carga', 'ana.carga', ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)) → SqlState 23514: el tramo RH00010410 queda fuera de la provincia
UPDATE "Tramos" SET "Geometria" = ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326) WHERE "Codigo" = 'RN99990310' → SqlState 42501: permission denied for table Tramos
SELECT ST_AsText("Geometria") FROM "Tramos" WHERE "Codigo" = 'RN99990310' → LINESTRING(-58.45 -34.5,-58.42 -34.55)
  Passed No_da_de_baja [1 ms]
  Passed No_cambia_la_superficie [< 1 ms]
  Passed No_firma_por_otro [1 ms]
  Passed No_carga_bacheos [2 ms]
  Passed No_apaga_la_regla_de_la_provincia [< 1 ms]
  Passed QGIS_no_mueve_una_linea_afuera [16 ms]
  Passed QGIS_no_dibuja_un_tramo_afuera [< 1 ms]
  Passed La_aplicacion_no_da_de_alta_un_tramo_afuera [8 ms]
  Passed La_aplicacion_no_pisa_la_linea_que_corrigio_QGIS [4 ms]
SELECT "AutorDelAlta" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → ana.carga
SELECT "AutorDeLaModificacion" FROM "Tramos" WHERE "Codigo" = 'RN99990310' → tramos_tecnico
NUnit Adapter 5.0.0.0: Test execution complete
  Passed La_correccion_de_QGIS_queda_firmada_con_la_cuenta_del_tecnico [1 ms]
Test Run Failed.
Total tests: 19
     Passed: 13
     Failed: 6
 Total time: 1.4998 Seconds
rc de dotnet test: 1
COMPRUEBA ✓ EJ-N5.13: las pruebas que pasan: «13»
COMPRUEBA ✓ EJ-N5.13: las que fallan, todas en la preparación por RN99980110 (LaCuentaDeConsultaTests): «6 6»

### 7 · el recuento
el sistema: 23 ✓ y 0 ✗
la falla provocada (el panel con la capa a mano): ROJO en 2 de 3 momentos (se espera en 2: M1-alta y M3-baja)
$ docker image inspect … (las imágenes que usó la prueba)
postgis/postgis:18-3.7 ["postgis/postgis@sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269"]
qgis/qgis:3.44.16-noble ["qgis/qgis@sha256:6d433106ecc274c1adf1269529377036b11e66b58083972f030e3f362edb284c"]
mcr.microsoft.com/dotnet/sdk:10.0.403 ["mcr.microsoft.com/dotnet/sdk@sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e"]
mcr.microsoft.com/dotnet/aspnet:10.0.14 ["mcr.microsoft.com/dotnet/aspnet@sha256:1a48394b6f29d3a32c79d9edecd4abda0ecbe8776d567dbfc4590ed6979c740c"]
mcr.microsoft.com/playwright:v1.62.1-noble ["mcr.microsoft.com/playwright@sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e"]
node:22-alpine ["node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a"]
rc final: 0

### 8 · todo abajo: contenedores, red, volúmenes e imágenes del proyecto
$ docker compose -p guias-pdc5 … down -v --rmi local
Container guias-pdc5-panel-a-mano-1 Removed 
Container guias-pdc5-panel-1 Removed 
Container guias-pdc5-capa-a-mano-1 Removed 
Container guias-pdc5-api-1 Removed 
Container guias-pdc5-db-1 Removed 
Volume guias-pdc5_datos Removed 
Volume guias-pdc5_claves Removed 
Image guias-pdc5-panel:latest Removed 
Image guias-pdc5-api:latest Removed 
Image guias-pdc5-panel-a-mano:latest Removed 
Network guias-pdc5_default Removed 
quedan: 0 contenedores, 0 volúmenes, 0 imágenes
```
