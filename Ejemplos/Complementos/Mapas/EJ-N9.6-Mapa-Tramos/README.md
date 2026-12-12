# EJ-N9.6 · El mapa de los tramos: capa GeoJSON, control de tipos, fondo y atribución

**Qué demuestra.** Qué capa cruza hacia el mapa y qué hace Leaflet con ella. La API entrega la capa publicada como GeoJSON; el mapa la dibuja con dos tipos de elemento (tramos y bacheos), deja ocultar uno sin volver a pedir los datos, pinta cada elemento con un estilo y, si se le da un fondo de calles, muestra su atribución. Cómo cruza (la capa de interop, el acuse, el callback y la cadena de construcción) es de la costura, EJ-N4.21, y no se rehace: este ejemplo se monta sobre ella.

**Temas.** T-N9.4.1 (Leaflet y fondo OSM), T-N9.4.6 (condiciones de uso del fondo), T-N9.4.7 (de la capa en C# a la librería) y T-N9.4.2 (capa GeoJSON y control de tipos), del capítulo de U-N9.4. El estilo por superficie sirve también a T-N9.4.4.

**Sobre la costura, sin copiarla.** Lo que se usa de `../../../01-Clean/EJ-N4.21-Costura-Mapa/`:

| De la costura | Cómo | Para qué |
| --- | --- | --- |
| `mapa-tramo/src/contrato.ts` | `import` por ruta relativa desde `mapa-capa/src/capa.ts` y `mapa.ts` | El acuse (`tramo-activado`, con la versión de su contrato) y las opciones de montaje |
| `mapa-tramo/dist/main.js` | El anfitrión HTML lo sirve tal cual, como `/js/main.js` | La capa de interop: importa `./mapa.js`, que acá es el bundle de este ejemplo, y llama a .NET con el acuse |

Por eso `dist/mapa.js` de este ejemplo exporta las mismas cuatro operaciones que el de la costura (`montar`, `render`, `activar`, `destruir`). Lo que cambia es la vista: en lugar de una lista de tramos con puntos, trae la capa GeoJSON y el fondo. **La costura tiene que estar construida antes** (`npm ci && npm run build` en su `mapa-tramo/`): este ejemplo consume su `dist/main.js` y no lo genera.

| Pieza | Dónde | Qué hace |
| --- | --- | --- |
| La capa, lado .NET | `src/EJ-N9.6.Capa/CapaGeoJson.cs` | Escribe la capa como GeoJSON: posiciones en `[longitud, latitud]`, el tipo en las propiedades, sin SRC; rechaza una geometría que no esté en 4326 |
| Los datos | `src/EJ-N9.6.Capa/CapaDeEjemplo.cs` | Los tres tramos de la capa publicada de EJ-N9.5, con sus líneas, y dos bacheos ILUSTRATIVOS |
| Las pruebas .NET | `tests/EJ-N9.6.Capa.Tests/` | El orden de las posiciones, el tipo, el tramo sin código, el SRID y el fixture al día |
| El fixture | `mapa-capa/fixture/capa.geojson` | Lo escribe `dotnet run`; lo leen la batería y el anfitrión HTML |
| La capa, lado TypeScript | `mapa-capa/src/capa.ts` | Los tipos de la capa y del fondo, la vista, el filtro por tipo, el estilo y el acuse |
| El mapa | `mapa-capa/src/mapa.ts` → `dist/mapa.js` | Leaflet 1.9.4: una capa GeoJSON por tipo sobre los mismos datos, el control de capas, el fondo sólo si la vista lo trae |
| La batería | `mapa-capa/src/pruebas/` | `npm test`, sin navegador: filtro, posiciones dentro de la provincia, estilo, vistas rechazadas, acuse y la compuerta en el texto del bundle |
| El anfitrión HTML | `mapa-capa/anfitrion/` | El mapa sin .NET: `npm run anfitrion` y `http://localhost:8080/` (con fondo: `?fondo=osm`) |
| La corrida en el navegador | `navegador/captura.cjs` y `capturas/` | Chromium con Playwright: cuenta los pedidos, oculta y muestra un tipo, toca dos tramos |

**La vista.** Lo que el anfitrión (en el panel, el componente) le pasa a `render`:

```json
{ "version": 1, "capa": { "type": "FeatureCollection", "features": [ … ] }, "fondo": null }
```

Con fondo: `"fondo": { "url": "https://tile.openstreetmap.org/{z}/{x}/{y}.png", "atribucion": "&copy; <a href=\"https://www.openstreetmap.org/copyright\">OpenStreetMap</a> contributors" }`. La URL y la atribución vienen de afuera: el bundle no trae ninguna. Un fondo sin atribución no se dibuja.

**Precondiciones.** Node 22 (`engines` de `mapa-capa/package.json`, comparada por `.npmrc`), el SDK de .NET 10.0.403 con el `global.json` y el `Directory.Packages.props` de la raíz del repo, y la costura construida. Para la corrida en el navegador, el paquete `playwright-core` en la versión de los navegadores instalados.

**Cómo se corre.** Desde esta carpeta, en este orden (el fixture lo escribe .NET):

```bash
dotnet run --project src/EJ-N9.6.Capa -- mapa-capa/fixture/capa.geojson
dotnet test EJ-N9.6-Mapa-Tramos.slnx
cd mapa-capa && npm ci && npm run build && npm test && cd ..
cd mapa-capa && npm run anfitrion          # http://localhost:8080/ y http://localhost:8080/?fondo=osm
NODE_PATH=/tmp/pw/node_modules node navegador/captura.cjs   # con el anfitrión levantado
```

Con contenedores, y el navegador sin red, los pasos están en `SALIDA.md`.

**Resultado esperado.** En `SALIDA.md`: 5 de 5 pruebas .NET, 7 de 7 en la batería y, en el navegador, 3 tramos y 2 bacheos dibujados; sin fondo, ningún pedido fuera del anfitrión; con el fondo de OpenStreetMap, sus pedidos de teselas cortados antes de salir y la atribución a la vista; ocultar «Bacheos» deja 0 bacheos sin pedir nada al anfitrión; y el acuse de cada tramo tocado, también el del tramo sin código.

**Fallas provocadas** (`SALIDA.md`): F1, el lado .NET escribe X e Y al revés: fallan dos pruebas .NET, y la batería, con esa capa, dice «longitud fuera de la provincia»; F2, el fondo de OpenStreetMap sin red: el mapa muestra la capa y la atribución sobre un fondo gris.

**Decisiones de este ejemplo.**
1. **Una capa GeoJSON por tipo, sobre los mismos datos,** con la opción `filter`, y las dos en el control de capas de Leaflet: ocultar un tipo es sacar su capa del mapa, sin otro pedido.
2. **El fondo viaja en la vista, no en `montar`.** La capa de interop de la costura sólo pasa el callback al montar, y no se cambia. La intención de la compuerta se conserva: sin fondo en la vista, el mapa no pide nada a otro servidor, y el bundle no trae ninguna URL de teselas.
3. **La compuerta se mide de dos formas.** En el texto del bundle (`npm test`), que no alcanza sola: Leaflet nombra «OpenStreetMap» en sus comentarios, y una URL armada por partes pasaría. Y en el navegador, que cuenta cada pedido que sale de la página. La captura corre sin red: ningún pedido llega a `tile.openstreetmap.org`.
4. **Los bacheos son puntos ILUSTRATIVOS.** En la base del caso el bacheo todavía no tiene geometría; se dibujan con `circleMarker` (un trazo, sin imagen de marcador).
5. **El acuse es el de la costura,** con la versión de su contrato. La vista con capa lleva su propia versión, porque cambió de forma.

**Qué no es.** No es el panel: el componente Blazor y su prueba con el circuito son de la costura (EJ-N4.21), y el mapa integrado con la base y la API es EJ-N9.I. No es el componente aislado: eso es EJ-N9.7. No usa teselas de verdad: en ninguna corrida llegó un pedido al servidor de OpenStreetMap.
