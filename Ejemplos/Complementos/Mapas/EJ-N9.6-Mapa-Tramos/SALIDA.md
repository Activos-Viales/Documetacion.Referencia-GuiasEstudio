# EJ-N9.6 · Salida

## Qué se corrió

- **Fecha:** 2026-12-09, de 13:33:12 a 13:34:20, hora de Argentina (los contenedores muestran la hora en UTC: 16:33 a 16:34).
- **Tres imágenes, una por parte:**
  - `mcr.microsoft.com/dotnet/sdk:10.0.403` (digest `sha256:212fe4cb74627d5adf9817a4088906ae3edff1bd853bb27565d4b46731efe61e`): el lado .NET. Paquetes de `Directory.Packages.props`: `NetTopologySuite` 2.6.0; en las pruebas, NUnit 4.3.2, `Microsoft.NET.Test.Sdk` 17.14.0 y `NUnit3TestAdapter` 5.0.0.
  - `node:22-alpine`, la de la costura, fijada por digest: `node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a` (Node v22.23.5, npm 10.9.9). Paquetes npm, versión exacta en `package.json` y todo fijado en `package-lock.json`: `leaflet` 1.9.4, `@types/leaflet` 1.9.23, `@types/node` 22.20.7, `esbuild` 0.28.2 y `typescript` 7.0.2, las mismas de EJ-N4.21.
  - `mcr.microsoft.com/playwright:v1.62.1-noble` (digest `sha256:dcc5531e97840b9b5e794f2814476b21571c5124a3fca2267d73041f56e7580e`; Chromium 151.0.7922.34, Node v24.18.1), con `playwright-core` 1.62.1 instalado fuera del repo.
- **Docker Engine** 29.10.1.
- **Cómo se abren los contenedores** (desde la raíz del repo; las órdenes de cada apartado se escriben adentro):

```bash
# 1. .NET: el fixture, las pruebas y la falla F1
docker run --rm -it -v "$PWD":/repo -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# 2. Node: el bundle, la batería, la falla F1 del lado del navegador y playwright-core en /tmp/pw
docker run --rm -it -v "$PWD":/repo -v /tmp/pw:/pw -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a sh
#    adentro, además de lo del apartado 2: npm install --prefix /pw --no-save playwright-core@1.62.1

# 3. El navegador, SIN RED: el anfitrión HTML y Chromium en el mismo contenedor
docker run --rm -it --network none -v "$PWD":/repo -v /tmp/pw:/pw:ro -w /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp mcr.microsoft.com/playwright:v1.62.1-noble bash
#    adentro: node mapa-capa/anfitrion/servir.mjs &  y  NODE_PATH=/pw/node_modules node navegador/captura.cjs
```

- **Red:** sólo para el restore de NuGet y `npm install`/`npm ci`. El navegador corrió con `--network none`: ningún pedido podía salir de la computadora. **Volúmenes:** ninguno. **Base:** ninguna.
- **Las fallas provocadas** cambian un archivo; el `diff` muestra el cambio, y se deshizo copiando el original de vuelta (`diff` y `cmp` sin diferencias al final). F1 pasa de un contenedor al otro la capa con X e Y al revés. La batería lee siempre `fixture/capa.geojson`: en los apartados 1 y 2, la capa que escribió `dotnet run` con el cambio se puso en lugar de `fixture/capa.geojson` (el `head` del apartado 2 la muestra) y después se restituyó el original (el `cmp` final); esas copias no quedaron registradas. El apartado 4 registra el lado .NET con las órdenes de la guía: `dotnet run` escribe la capa invertida aparte, en `mapa-capa/fixture/.capa-invertida.geojson`; el apartado 5, el lado Node: las copias, `npm test` y la vuelta atrás.
- El archivo de bloqueo lo generó una vez `npm install`, antes de todo; desde ahí, sólo `npm ci`.
- **La costura** no se volvió a construir: su `dist/` es la de su propia corrida (`ls -l` y `sha256sum` al comienzo del apartado 2).

## Resultado

| Qué | Resultado |
| --- | --- |
| El fixture desde C# | `application/geo+json: 3 tramos y 2 bacheos` |
| Las pruebas .NET | 5 de 5: `[longitud, latitud]`, el tipo y la geometría de cada elemento, el tramo sin código con `null` e incompleto, sin `crs` y con el SRID 5348 rechazado, el fixture igual a lo que sale de C# |
| **F1, lado .NET:** X e Y al revés | 2 de 5 fallan: «Expected: -58.4 But was: -34.6», y el fixture «quedó viejo» |
| El bundle | `dist/mapa.js`, 382,9 kB, con Leaflet adentro |
| La batería | 7 de 7 |
| **F1, lado del navegador:** la capa que escribió .NET con X e Y al revés | 6 de 7: «longitud fuera de la provincia: [-34.6, -58.4]» |
| Navegador, sin fondo | 3 tramos y 2 bacheos; 5 pedidos, todos al anfitrión (`/capa.geojson` una vez); **0 pedidos a otro servidor**; la atribución dice «Leaflet» (`capturas/1-sin-fondo.png`) |
| Navegador, con el fondo de OpenStreetMap (**F2**: sin red) | 12 pedidos a `tile.openstreetmap.org`, **cortados antes de salir, 0 llegaron**; el mapa muestra la capa sobre gris y la atribución «Leaflet \| © OpenStreetMap contributors», visible abajo a la derecha (`capturas/2-fondo-cortado.png`) |
| El control de capas | sin «Bacheos»: 3 tramos y 0 bacheos (`capturas/3-sin-bacheos.png`); de nuevo: 3 y 2; **0 pedidos** al anfitrión durante el cambio |
| Tocar dos tramos | dos `TramoActivado` por la capa de interop de la costura: `"codigo":"RN99990020"` y, el incompleto, `"codigo":null` |
| Cierre | ningún contenedor ni volumen del ejemplo |

## Lo que sirve a quien escribe

- **El orden de las posiciones** es la falla que no hace ruido: con X e Y al revés el GeoJSON es válido, el mapa no da error y el tramo cae en otro lugar. Lo atrapan dos cosas que miran el dato: la prueba del orden en C# y el límite de la provincia en la batería. RFC 7946 §3.1.1: «The first two elements are longitude and latitude, or easting and northing, precisely in that order»; §4: «The coordinate reference system for all GeoJSON coordinates is a geographic coordinate reference system», y lo que se quitó fue declarar otro: «the use of alternative coordinate reference systems was specified in [GJ2008], but it has been removed from this version of the specification»; Apéndice B.1: «the "crs" member of [GJ2008] is no longer used»; §12: «The media type for GeoJSON text is "application/geo+json"» (https://www.rfc-editor.org/rfc/rfc7946, abierta el 2026-12-09).
- **Se mide en un SRC, se entrega en otro:** la capa sale en 4326; una línea en 5348 (el SRC de medición heredado de EJ-N2.10, ILUSTRATIVO) no se entrega.
- **El fondo no carga y el mapa sigue sirviendo:** sin teselas, la capa se ve igual y la atribución queda. Leaflet pidió 12 teselas para esa vista (zoom 12).
- **La compuerta, medida dos veces.** En el texto, la primera versión de la prueba buscaba la palabra «openstreetmap» y falló con 2: son comentarios de Leaflet que la dan como ejemplo de atribución. Se busca el servidor (`tile.openstreetmap.org`) y la plantilla (`{z}`). Lo que la cierra es el navegador: cuenta cada pedido que sale de la página.
- **Ocultar un tipo no pide nada:** las dos capas están armadas sobre los mismos datos, y la casilla del control saca una del mapa.

## Salida completa

Lo que imprimió cada contenedor, tal cual, salvo las líneas del lanzador de la computadora donde corrió. `$` marca cada orden y `rc:` su código de salida; `########` separa los pasos.

### 1 · .NET

```text
2026-12-09T16:33:12+00:00

$ dotnet --version
10.0.403
rc: 0

######## EJ-N9.6 · lado .NET

$ dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
application/geo+json: 3 tramos y 2 bacheos en mapa-capa/fixture/capa.geojson
rc: 0

$ head -c 900 mapa-capa/fixture/capa.geojson
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.4,
            -34.6
          ],
          [
            -58.35,
            -34.62
          ]
        ]
      },
      "properties": {
        "tipo": "tramo",
        "id": "3f1c2a10-0000-4000-8000-000000000020",
        "codigo": "RN99990020",
        "superficie": "pavimentada",
        "incompleto": false,
        "largoDelDibujoM": 5094.5
      }
    },
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -58.35,
            -34.62
          ],
          [
            -58.32,
            -34.635
          ],
          [
            -58.3,
            -34.65
          ]
        ]
      },
      "properties": {
        "tipo":
rc: 0

$ dotnet test EJ-N9.6-Mapa-Tramos.slnx --logger console;verbosity=detailed
  Determining projects to restore...
  Restored /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/EJ-N9.6.Capa.Tests.csproj (in 2.62 sec).
  1 of 2 projects are up-to-date for restore.
  EJ-N9.6.Capa -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/src/EJ-N9.6.Capa/bin/Debug/net10.0/Tramos.Capa.dll
  EJ-N9.6.Capa.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
/repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll
   NUnit3TestExecutor discovered 5 of 5 NUnit test cases using Current Discovery mode, Non-Explicit run
tramo:LineString, tramo:LineString, tramo:LineString, bacheo:Point, bacheo:Point

La geometría de RN99990020 viene con SRID 5348; la capa del mapa va en 4326. Se mide en otro SRC, se entrega en 4326.

NUnit Adapter 5.0.0.0: Test execution complete
  Passed Cada_elemento_lleva_su_tipo_y_su_geometria [21 ms]
  Standard Output Messages:
 tramo:LineString, tramo:LineString, tramo:LineString, bacheo:Point, bacheo:Point


  Passed Cada_posicion_va_como_longitud_y_latitud [2 ms]
  Passed El_fixture_del_navegador_es_lo_que_sale_de_CSharp [< 1 ms]
  Passed El_tramo_sin_codigo_viaja_con_codigo_null_y_marcado_incompleto [< 1 ms]
  Passed La_capa_no_declara_SRC_y_una_linea_en_otro_SRID_no_se_entrega [3 ms]
  Standard Output Messages:
 La geometría de RN99990020 viene con SRID 5348; la capa del mapa va en 4326. Se mide en otro SRC, se entrega en 4326.



Test Run Successful.
Total tests: 5
     Passed: 5
 Total time: 0.7705 Seconds
rc: 0

######## EJ-N9.6 · falla provocada: X e Y cambiados al escribir la posición
82d81
<         w.WriteNumberValue(c.X);
83a83
>         w.WriteNumberValue(c.X);

$ dotnet test EJ-N9.6-Mapa-Tramos.slnx
  Determining projects to restore...
  All projects are up-to-date for restore.
  EJ-N9.6.Capa -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/src/EJ-N9.6.Capa/bin/Debug/net10.0/Tramos.Capa.dll
  EJ-N9.6.Capa.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.
  Failed Cada_posicion_va_como_longitud_y_latitud [22 ms]
  Error Message:
     Assert.That(primera.Select(n => n!.GetValue<double>()), Is.EqualTo(new[] { -58.4, -34.6 }))
  Expected is <System.Double[2]>, actual is <System.Linq.Enumerable+IListSelectIterator`2[System.Text.Json.Nodes.JsonNode,System.Double]>
  Values differ at index [0]
  Expected: -58.399999999999999d
  But was:  -34.600000000000001d

  Stack Trace:
     at Tramos.Capa.Tests.CapaGeoJsonTests.Cada_posicion_va_como_longitud_y_latitud() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/CapaGeoJsonTests.cs:line 17

1)    at Tramos.Capa.Tests.CapaGeoJsonTests.Cada_posicion_va_como_longitud_y_latitud() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/CapaGeoJsonTests.cs:line 17


  Failed El_fixture_del_navegador_es_lo_que_sale_de_CSharp [1 ms]
  Error Message:
     el fixture quedó viejo: dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
Assert.That(fixture, Is.EqualTo(CapaGeoJson.Serializar(CapaDeEjemplo.Tramos, CapaDeEjemplo.Bacheos)))
  String lengths are both 2218. Strings differ at index 180.
  Expected: "...: [\n          [\n            -34.6,\n            -58.4\n     ..."
  But was:  "...: [\n          [\n            -58.4,\n            -34.6\n     ..."
  ---------------------------------------------^

  Stack Trace:
     at Tramos.Capa.Tests.CapaGeoJsonTests.El_fixture_del_navegador_es_lo_que_sale_de_CSharp() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/CapaGeoJsonTests.cs:line 53

1)    at Tramos.Capa.Tests.CapaGeoJsonTests.El_fixture_del_navegador_es_lo_que_sale_de_CSharp() in /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/CapaGeoJsonTests.cs:line 53



Failed!  - Failed:     2, Passed:     3, Skipped:     0, Total:     5, Duration: 46 ms - Tramos.Capa.Tests.dll (net10.0)
rc: 1
(la capa con X e Y cambiados queda en /tmp/capa-invertida.geojson para la batería)

$ diff /tmp/CapaGeoJson.cs.orig src/EJ-N9.6.Capa/CapaGeoJson.cs
rc: 0
```

### 2 · Node

```text
2026-12-09T16:33:57+00:00

$ node --version
v22.23.5
rc: 0

$ npm --version
10.9.9
rc: 0

######## la salida de la costura (EJ-N4.21), que el anfitrión sirve sin regenerarla

$ ls -l /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist
total 404
-rw-r--r--    1 node     node         13002 Dec  9 13:22 leaflet.css
-rw-r--r--    1 node     node           408 Dec  9 13:22 main.js
-rw-r--r--    1 node     node        391302 Dec  9 13:22 mapa.js
rc: 0

$ sha256sum /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/main.js
56d4b75904081aa749a5c844997fbffe675035c32369027d761efd0a354129fc  /repo/Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo/dist/main.js
rc: 0

$ npm ci --no-audit --no-fund

added 9 packages in 1s
npm notice
npm notice New major version of npm available! 10.9.9 -> 12.2.3
npm notice Changelog: https://github.com/npm/cli/releases/tag/v12.2.3
npm notice To update run: npm install -g npm@12.2.3
npm notice
rc: 0

$ npm ls --depth=0
tramos-mapa-capa@0.1.0 /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa
+-- @types/leaflet@1.9.23
+-- @types/node@22.20.7
+-- esbuild@0.28.2
+-- leaflet@1.9.4
`-- typescript@7.0.2

rc: 0

$ npm run build

> tramos-mapa-capa@0.1.0 build
> tsc --noEmit && esbuild src/mapa.ts --bundle --format=esm --outfile=dist/mapa.js && esbuild node_modules/leaflet/dist/leaflet.css --outfile=dist/leaflet.css


  dist/mapa.js  382.9kb

⚡ Done in 14ms

  dist/leaflet.css  12.7kb

⚡ Done in 2ms
rc: 0

$ ls -l dist
total 400
-rw-r--r--    1 node     node         13002 Dec  9 16:33 leaflet.css
-rw-r--r--    1 node     node        392131 Dec  9 16:33 mapa.js
rc: 0

$ npm test

> tramos-mapa-capa@0.1.0 test
> tsc --noEmit -p tsconfig.pruebas.json && esbuild src/pruebas/*.test.ts --bundle --platform=node --format=esm --outdir=build/pruebas && node --test build/pruebas/*.test.js


  build/pruebas/capa.test.js       3.4kb
  build/pruebas/compuerta.test.js  800b 

⚡ Done in 4ms
TAP version 13
# [
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000020",
#   "color": "\#37474f",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000030",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000050",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "dashArray": "6 6",
#   "className": "capa-tramo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000001",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000002",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  }
# ]
# Subtest: el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
ok 1 - el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
  ---
  duration_ms: 1.346126
  type: 'test'
  ...
# Subtest: cada posición viene como [longitud, latitud] y cae dentro de la provincia
ok 2 - cada posición viene como [longitud, latitud] y cae dentro de la provincia
  ---
  duration_ms: 0.487161
  type: 'test'
  ...
# Subtest: el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
ok 3 - el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
  ---
  duration_ms: 1.242325
  type: 'test'
  ...
# Subtest: la vista con otra versión, o con un fondo sin atribución, no se dibuja
ok 4 - la vista con otra versión, o con un fondo sin atribución, no se dibuja
  ---
  duration_ms: 1.662911
  type: 'test'
  ...
# Subtest: el acuse es el de la costura: tramo-activado, con la versión de su contrato
ok 5 - el acuse es el de la costura: tramo-activado, con la versión de su contrato
  ---
  duration_ms: 0.507308
  type: 'test'
  ...
# Subtest: el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
ok 6 - el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
  ---
  duration_ms: 2.098512
  type: 'test'
  ...
# Subtest: el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
ok 7 - el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
  ---
  duration_ms: 0.823849
  type: 'test'
  ...
1..7
# tests 7
# suites 0
# pass 7
# fail 0
# cancelled 0
# skipped 0
# todo 0
# duration_ms 127.709019
rc: 0

######## falla provocada: la capa con longitud y latitud cambiadas (la que escribió el lado .NET con X e Y al revés)

$ head -c 300 fixture/capa.geojson
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -34.6,
            -58.4
          ],
          [
            -34.62,
            -58.35
          ]
        ]
      },
 rc: 0

$ npm test

> tramos-mapa-capa@0.1.0 test
> tsc --noEmit -p tsconfig.pruebas.json && esbuild src/pruebas/*.test.ts --bundle --platform=node --format=esm --outdir=build/pruebas && node --test build/pruebas/*.test.js


  build/pruebas/capa.test.js       3.4kb
  build/pruebas/compuerta.test.js  800b 

⚡ Done in 3ms
TAP version 13
# [
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000020",
#   "color": "\#37474f",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000030",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000050",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "dashArray": "6 6",
#   "className": "capa-tramo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000001",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000002",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  }
# ]
# Subtest: el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
ok 1 - el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
  ---
  duration_ms: 0.718675
  type: 'test'
  ...
# Subtest: cada posición viene como [longitud, latitud] y cae dentro de la provincia
not ok 2 - cada posición viene como [longitud, latitud] y cae dentro de la provincia
  ---
  duration_ms: 0.523965
  type: 'test'
  location: '/repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/build/pruebas/capa.test.js:45:1'
  failureType: 'testCodeFailure'
  error: 'longitud fuera de la provincia: [-34.6, -58.4]'
  code: 'ERR_ASSERTION'
  name: 'AssertionError'
  expected: true
  actual: false
  operator: '=='
  stack: |-
    TestContext.<anonymous> (file:///repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/build/pruebas/capa.test.js:47:12)
    Test.runInAsyncScope (node:async_hooks:214:14)
    Test.run (node:internal/test_runner/test:1047:25)
    Test.processPendingSubtests (node:internal/test_runner/test:744:18)
    Test.postRun (node:internal/test_runner/test:1173:19)
    Test.run (node:internal/test_runner/test:1101:12)
    async startSubtestAfterBootstrap (node:internal/test_runner/harness:296:3)
  ...
# Subtest: el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
ok 3 - el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
  ---
  duration_ms: 0.65615
  type: 'test'
  ...
# Subtest: la vista con otra versión, o con un fondo sin atribución, no se dibuja
ok 4 - la vista con otra versión, o con un fondo sin atribución, no se dibuja
  ---
  duration_ms: 0.997321
  type: 'test'
  ...
# Subtest: el acuse es el de la costura: tramo-activado, con la versión de su contrato
ok 5 - el acuse es el de la costura: tramo-activado, con la versión de su contrato
  ---
  duration_ms: 0.2664
  type: 'test'
  ...
# Subtest: el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
ok 6 - el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
  ---
  duration_ms: 1.631106
  type: 'test'
  ...
# Subtest: el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
ok 7 - el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
  ---
  duration_ms: 0.759603
  type: 'test'
  ...
1..7
# tests 7
# suites 0
# pass 6
# fail 1
# cancelled 0
# skipped 0
# todo 0
# duration_ms 143.101857
rc: 1

$ cmp /tmp/capa.geojson.orig fixture/capa.geojson
rc: 0

######## playwright-core para la captura, fuera del repo

$ npm install --prefix /pw --no-save --no-audit --no-fund playwright-core@1.62.1

up to date in 742ms
rc: 0
2026-12-09T16:34:02+00:00
```

### 3 · El navegador, sin red

```text
2026-12-09T16:34:09+00:00

$ node --version
v24.18.1
rc: 0


$ env NODE_PATH=/pw/node_modules node navegador/captura.cjs
Chromium 151.0.7922.34

== 1 · sin fondo: la capa sola
  tramos dibujados: 3; bacheos: 2
  atribución: {"texto":"Leaflet","visible":true,"donde":"x=676, y=528, 61×17"}
  pedidos al anfitrión: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /capa.geojson)
  pedidos a otro servidor, cortados antes de salir: 0 {}
  pedidos de /capa.geojson: 1

== 2 · con el fondo de OpenStreetMap: las teselas se cortan, la atribución queda
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  consola (error): Failed to load resource: net::ERR_FAILED
  tramos dibujados: 3; bacheos: 2
  teselas que el mapa armó (img.leaflet-tile): 12
  atribución: {"texto":"Leaflet | © OpenStreetMap contributors","visible":true,"donde":"x=503, y=528, 234×17"}
  pedidos al anfitrión: 5 (/, /css/leaflet.css, /js/main.js, /js/mapa.js, /capa.geojson)
  pedidos a otro servidor, cortados antes de salir: 12 {"tile.openstreetmap.org":12}
  pedidos de /capa.geojson: 1
  el primero: https://tile.openstreetmap.org/12/1383/2468.png

== 3 · el control de capas: se oculta «Bacheos» y se vuelve a mostrar
  sin bacheos → tramos: 3; bacheos: 0
  de nuevo   → tramos: 3; bacheos: 2
  pedidos al anfitrión durante el cambio: 0

== 4 · tocar un tramo: el acuse sale por la capa de interop de la costura
  TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000020","codigo":"RN99990020","momento":"2026-12-09T16:34:20.446Z"}]
  TramoActivado [{"tipo":"tramo-activado","version":1,"id":"3f1c2a10-0000-4000-8000-000000000050","codigo":null,"momento":"2026-12-09T16:34:20.464Z"}]
rc: 0

######## lo que registró el anfitrión
anfitrión en http://localhost:8080/
GET / → 200
GET /css/leaflet.css → 200
GET /js/main.js → 200
GET /js/mapa.js → 200
GET /capa.geojson → 200
GET / → 200
GET /css/leaflet.css → 200
GET /js/main.js → 200
GET /js/mapa.js → 200
GET /capa.geojson → 200

$ ls -l capturas
total 92
-rw-r--r-- 1 ubuntu ubuntu 25078 Dec  9 16:34 1-sin-fondo.png
-rw-r--r-- 1 ubuntu ubuntu 31316 Dec  9 16:34 2-fondo-cortado.png
-rw-r--r-- 1 ubuntu ubuntu 30447 Dec  9 16:34 3-sin-bacheos.png
rc: 0
2026-12-09T16:34:20+00:00
```

### 4 · F1 de punta a punta con las órdenes de la guía, lado .NET

Se volvió a correr el 2026-12-09, de 20:47:52 a 20:48:11, hora de Argentina, en `mcr.microsoft.com/dotnet/sdk:10.0.403` (el mismo digest), desde la carpeta del ejemplo, con el contenedor del apartado 1 y red sólo para el restore. El cambio del paso 2 se hizo con `sed` (el mismo `diff` del apartado 1). Al final, el código vuelve al original y las cinco pruebas pasan. El lado Node de estas órdenes está en el apartado 5. Para correrlo, este apartado se repitió el 2026-12-10 a las 01:07, hora de Argentina, con el mismo resultado (el `diff`, la capa con la latitud primero y 5 de 5 al volver atrás), y la capa invertida quedó para el lado Node, que la borra al final.

```text
2026-12-09T23:47:52+00:00

$ dotnet --version
10.0.403
rc: 0

######## F1 de punta a punta, lado .NET: la capa invertida, aparte

$ cp src/EJ-N9.6.Capa/CapaGeoJson.cs /tmp/CapaGeoJson.cs.orig
rc: 0

$ sed -i '82{h;d};83G' src/EJ-N9.6.Capa/CapaGeoJson.cs
rc: 0

$ diff /tmp/CapaGeoJson.cs.orig src/EJ-N9.6.Capa/CapaGeoJson.cs
82d81
<         w.WriteNumberValue(c.X);
83a83
>         w.WriteNumberValue(c.X);
rc: 1

$ dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/.capa-invertida.geojson
An issue was encountered verifying workloads. For more information, run "dotnet workload update".
application/geo+json: 3 tramos y 2 bacheos en mapa-capa/fixture/.capa-invertida.geojson
rc: 0

$ head -c 300 mapa-capa/fixture/.capa-invertida.geojson
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -34.6,
            -58.4
          ],
          [
            -34.62,
            -58.35
          ]
        ]
      },
 
rc: 0

######## se vuelve atrás el cambio del paso 2

$ cp /tmp/CapaGeoJson.cs.orig src/EJ-N9.6.Capa/CapaGeoJson.cs
rc: 0

$ diff /tmp/CapaGeoJson.cs.orig src/EJ-N9.6.Capa/CapaGeoJson.cs
rc: 0

$ dotnet test EJ-N9.6-Mapa-Tramos.slnx | tail -n 5
  EJ-N9.6.Capa.Tests -> /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll
Test run for /repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/tests/EJ-N9.6.Capa.Tests/bin/Debug/net10.0/Tramos.Capa.Tests.dll (.NETCoreApp,Version=v10.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5, Duration: 113 ms - Tramos.Capa.Tests.dll (net10.0)
rc: 0
2026-12-09T23:48:11+00:00
```

### 5 · F1 de punta a punta con las órdenes de la guía, lado Node

Corrió el 2026-12-10, de 01:09:41 a 01:09:58, hora de Argentina, en `node@sha256:1314fb30ec37592d5845e5a160d522c0e680972aa534549940b8d73bde88481a`, desde `mapa-capa/`, con `--network none` (ningún pedido podía salir: `npm test` usa lo que ya está en `node_modules`), después del apartado 4, con su capa invertida en `fixture/.capa-invertida.geojson`. Las órdenes son las de la guía. La batería atrapa la capa invertida con el límite de la provincia (6 de 7, rc 1), y al final el fixture vuelve a ser el original (`cmp`, rc 0) y la capa invertida se borra.

```text
2026-12-10T04:09:41+00:00

$ node --version
v22.23.5
rc: 0

######## F1 de punta a punta, lado Node: la capa invertida en lugar del fixture

$ cp fixture/capa.geojson /tmp/capa.geojson.orig
rc: 0

$ cp fixture/.capa-invertida.geojson fixture/capa.geojson
rc: 0

$ head -c 300 fixture/capa.geojson
{
  "type": "FeatureCollection",
  "features": [
    {
      "type": "Feature",
      "geometry": {
        "type": "LineString",
        "coordinates": [
          [
            -34.6,
            -58.4
          ],
          [
            -34.62,
            -58.35
          ]
        ]
      },
 
rc: 0

$ npm test

> tramos-mapa-capa@0.1.0 test
> tsc --noEmit -p tsconfig.pruebas.json && esbuild src/pruebas/*.test.ts --bundle --platform=node --format=esm --outdir=build/pruebas && node --test build/pruebas/*.test.js


  build/pruebas/capa.test.js       3.4kb
  build/pruebas/compuerta.test.js  800b 

⚡ Done in 12ms
TAP version 13
# [
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000020",
#   "color": "\#37474f",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000030",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "className": "capa-tramo"
#  },
#  {
#   "id": "3f1c2a10-0000-4000-8000-000000000050",
#   "color": "\#8d6e63",
#   "weight": 5,
#   "dashArray": "6 6",
#   "className": "capa-tramo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000001",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  },
#  {
#   "id": "b0000000-0000-4000-8000-000000000002",
#   "color": "\#c62828",
#   "weight": 2,
#   "className": "capa-bacheo"
#  }
# ]
# Subtest: el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
ok 1 - el filtro por tipo separa los 3 tramos de los 2 bacheos, sobre los mismos datos
  ---
  duration_ms: 0.655451
  type: 'test'
  ...
# Subtest: cada posición viene como [longitud, latitud] y cae dentro de la provincia
not ok 2 - cada posición viene como [longitud, latitud] y cae dentro de la provincia
  ---
  duration_ms: 0.497405
  type: 'test'
  location: '/repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/build/pruebas/capa.test.js:45:1'
  failureType: 'testCodeFailure'
  error: 'longitud fuera de la provincia: [-34.6, -58.4]'
  code: 'ERR_ASSERTION'
  name: 'AssertionError'
  expected: true
  actual: false
  operator: '=='
  stack: |-
    TestContext.<anonymous> (file:///repo/Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa/build/pruebas/capa.test.js:47:12)
    Test.runInAsyncScope (node:async_hooks:214:14)
    Test.run (node:internal/test_runner/test:1047:25)
    Test.processPendingSubtests (node:internal/test_runner/test:744:18)
    Test.postRun (node:internal/test_runner/test:1173:19)
    Test.run (node:internal/test_runner/test:1101:12)
    async startSubtestAfterBootstrap (node:internal/test_runner/harness:296:3)
  ...
# Subtest: el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
ok 3 - el estilo pinta por superficie, puntea el incompleto y distingue el bacheo
  ---
  duration_ms: 0.644895
  type: 'test'
  ...
# Subtest: la vista con otra versión, o con un fondo sin atribución, no se dibuja
ok 4 - la vista con otra versión, o con un fondo sin atribución, no se dibuja
  ---
  duration_ms: 1.051133
  type: 'test'
  ...
# Subtest: el acuse es el de la costura: tramo-activado, con la versión de su contrato
ok 5 - el acuse es el de la costura: tramo-activado, con la versión de su contrato
  ---
  duration_ms: 0.246319
  type: 'test'
  ...
# Subtest: el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
ok 6 - el bundle no nombra el servidor de teselas de OpenStreetMap ni trae una plantilla de teselas
  ---
  duration_ms: 1.79089
  type: 'test'
  ...
# Subtest: el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
ok 7 - el bundle exporta las cuatro operaciones que usa la capa de interop de la costura
  ---
  duration_ms: 1.019145
  type: 'test'
  ...
1..7
# tests 7
# suites 0
# pass 6
# fail 1
# cancelled 0
# skipped 0
# todo 0
# duration_ms 445.647891
rc: 1

######## se vuelve atrás

$ cp /tmp/capa.geojson.orig fixture/capa.geojson && rm fixture/.capa-invertida.geojson
rc: 0

$ cmp /tmp/capa.geojson.orig fixture/capa.geojson
rc: 0
2026-12-10T04:09:58+00:00
```
