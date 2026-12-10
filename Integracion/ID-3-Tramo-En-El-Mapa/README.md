# EJ-N9.I · El tramo en el mapa, de punta a punta

**Qué demuestra.** El recorrido entero de un tramo, desde que se dibuja hasta que aparece en el mapa, con las piezas de los capítulos U-N9.2 a U-N9.4 juntas y levantadas con un solo `docker compose`:

1. la aplicación dio de alta dos tramos **sin dibujo**: la API los deja fuera de la capa y lo avisa;
2. el técnico abre la tabla desde **QGIS**, con su propia cuenta, y dibuja las dos líneas; la base firma el cambio con su cuenta y **frena la línea que sale de la provincia**, venga de donde venga;
3. la **capa publicada** (una vista, sin bajas) es lo único que lee la API, con la cuenta de consulta;
4. la **API** la entrega como GeoJSON, con las posiciones en `[longitud, latitud]`;
5. el **mapa** (Leaflet 1.9.4, por la costura de la guía 1) la dibuja en un navegador sin salida a internet: sin fondo no pide nada a otro servidor, y con el fondo de OpenStreetMap sus teselas no llegan, pero la atribución queda a la vista;
6. la aplicación da de baja un tramo y el mapa deja de mostrarlo.

**Estado.** EJ-N9.I está construido y corrido: su salida está en `SALIDA.md`. ID-3, la integración de este ejemplo con el sistema del caso (`../ID-1-Compromiso-Desde-Cero/`), está en [`sistema/`](sistema/), construida y corrida desde cero el 2026-12-10: su README y su `SALIDA.md` están ahí. Esta carpeta no se reescribió.

## Las piezas

Nada de lo que viene de otro ejemplo se copió: se usa por su ruta en el repositorio.

| Servicio | Qué hace | De dónde sale | Capítulo |
| --- | --- | --- | --- |
| `base` | PostGIS con el esquema del caso, las cuentas (aplicación, técnico y consulta), la geometría con permisos por columna, la regla de la provincia y la vista `capa_tramos` | `EJ-N5.8` (cuentas y esquema, con fecha y autor), `EJ-N2.12` (zonas y rutas), `EJ-N9.4` (`db/`), `EJ-N9.5` (`src/capa-y-reglas.sql`) | U-N9.3 (T-N9.3.1 a T-N9.3.4) |
| `qgis` | El técnico, sin pantalla: `qgis/dibujar-tramos.py` | `comun.py` de `EJ-N9.4` | U-N9.3 (T-N9.3.1 y T-N9.3.2) |
| `api` | `GET /api/capa`: lee la vista y escribe el GeoJSON (`application/geo+json`) | `api/Program.cs`, con `CapaGeoJson.cs` de `EJ-N9.6` compilado por su ruta | U-N9.4 (T-N9.4.7); U-N9.2 (el largo, T-N9.2.1 a T-N9.2.3) |
| `mapa` | Sirve la página, la capa de interop y el bundle del mapa, y le pasa a la API el pedido de la capa | `mapa/`; `dist/main.js` de `EJ-N4.21`; `dist/mapa.js` y `dist/leaflet.css` de `EJ-N9.6` | U-N9.4 (T-N9.4.1, T-N9.4.2 y T-N9.4.6); U-N4.10 (la costura) |
| `navegador` | Chromium con Playwright: cuenta los tramos y los pedidos, toca un tramo y guarda una captura | `pruebas/captura.cjs` | U-N9.4 |
| `navegador-modulos` | Baja `playwright-core` 1.62.1 a una carpeta fuera del repositorio | — | — |

`qgis`, `navegador` y `navegador-modulos` están en perfiles: no arrancan con `up`, los corre `pruebas/probar.sh` con `docker compose run --rm`.

**Las redes.** `interna` no tiene salida a internet; ahí están la base, QGIS y el navegador. La API y el mapa están también en `salida`, sólo para publicar su puerto en el equipo (en `127.0.0.1`). La base no se publica.

## Antes de levantarlo

- **Docker con Compose.** Todo lo demás corre en contenedores.
- **Las claves,** en un archivo FUERA del repositorio: copiá `.env.example` (por ejemplo, a `../../../mapas.env`) y completá las cinco. Ahí van también los puertos (`ID3_PUERTO_API` y `ID3_PUERTO_MAPA`, 8090 y 8091 si no los cambiás), tu usuario (`ID3_USUARIO`, en Linux `$(id -u):$(id -g)`) y la carpeta de `playwright-core` (`ID3_MODULOS_NAVEGADOR`).
- **Los dos bundles construidos.** El repositorio no guarda los `dist/`: construí primero la costura y después el mapa con capa, con Node 22 (en el equipo o en `node:22-alpine`, como muestran sus `SALIDA.md`):

```bash
cd ../../Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/mapa-tramo && npm ci && npm run build
cd ../../../Complementos/Mapas/EJ-N9.6-Mapa-Tramos/mapa-capa && npm ci && npm run build
```

## Cómo se corre

Desde esta carpeta:

```bash
docker compose --env-file ../../../mapas.env up -d --build --wait
bash pruebas/probar.sh ../../../mapas.env
docker compose --env-file ../../../mapas.env down -v --rmi local
```

Con el sistema arriba, el mapa está en `http://localhost:8091/` (con el fondo de OpenStreetMap: `http://localhost:8091/?fondo=osm`) y la capa en `http://localhost:8090/api/capa`. `down -v --rmi local` borra los contenedores, las redes, el volumen de la base y la imagen de la API: la próxima vez, la base arranca desde cero.

**Resultado esperado** (`SALIDA.md`): antes del técnico, 0 tramos en la capa y en el mapa, y los dos códigos en `X-Tramos-Sin-Dibujo`; después, 2 tramos firmados por `tramos_tecnico`, y 2 en el mapa sin ningún pedido afuera; con el fondo, sus teselas cortadas, ninguna llegada, y la atribución visible; tras la baja, 1. `probar.sh` termina con `rc final: 0`.

**La falla provocada.** El técnico lleva la línea de RN99990030 hasta fuera de la provincia. QGIS acepta el cambio en la capa, porque no conoce la regla; la base lo rechaza al guardar, y el tramo conserva su línea. Lo que no pasa la base no llega a la API ni al mapa.

## Decisiones de este ejemplo

1. **La API lee con la cuenta de consulta.** No puede cambiar nada, y lo que publica lo decide la base (la vista sin bajas y la regla), no el código de la API.
2. **Un tramo sin dibujo no entra en la capa.** GeoJSON no tiene una línea vacía que el mapa sepa dibujar; la API lo avisa en `X-Tramos-Sin-Dibujo` y la página lo muestra arriba del mapa.
3. **Sin bacheos.** En la base del caso el bacheo todavía no tiene geometría: la capa sale sólo con tramos. Los puntos de bacheo de `EJ-N9.6` son ILUSTRATIVOS y no se suman aquí.
4. **La página y la capa salen del mismo origen.** El servidor del mapa le pasa `/api/capa` a la API: el navegador no habla con otro servidor, y la compuerta del fondo se cuenta sin excepciones.
5. **La imagen final de la API es la del SDK,** para no sumar otra imagen al ejemplo. En la guía de entorno la imagen final es `aspnet` (`EJ-N6.10`).
6. **El largo se mide de dos formas** (`pruebas/medir.sql`): con geography, como lo da la capa publicada, y en la faja 6 (EPSG:5348). El dato se guarda en 4326; el SRC de medición es ILUSTRATIVO.

## Qué no es

No es el sistema del caso con su panel: el panel Blazor y la API del caso son de `ID-1`, y juntarlos con este ejemplo es ID-3, en [`sistema/`](sistema/). No es el mapa aislado (`EJ-N9.7`) ni el mapa sin conexión de la aplicación móvil (`EJ-N9.8`). No trae el tramo incompleto ni el KMZ (`EJ-N9.3` y `EJ-N9.10`). No usa teselas de verdad: en ninguna corrida llegó un pedido al servidor de OpenStreetMap.
