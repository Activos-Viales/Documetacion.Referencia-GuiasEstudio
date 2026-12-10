# EJ-N9.8 · El mapa del tramo sin conexión

Ejemplo puntual del complemento de Mapas y GIS, capítulo U-N9.5 (T-N9.5.1 y T-N9.5.2). Opcional. Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- **Por qué el mapa de la oficina no anda sin señal** (T-N9.5.1): con el fondo de un servidor de teselas y sin red, no carga ninguna tesela y el mapa queda gris (falla F1).
- **Leaflet en el contenido, con teselas propias** (T-N9.5.2): el mismo Leaflet 1.9.4 del panel, con un fondo generado para el ejemplo que viaja con la página y se pide por ruta relativa. Sin red, el mapa se arma entero.
- **Lo empaquetado tiene bordes:** más cerca que el último nivel, las teselas se estiran; fuera del área, con límites, no se pide nada; sin límites, cada tesela que falta es un 404 (falla F2).
- **El orden de las filas importa:** las mismas teselas cortadas en orden TMS, sin `--xyz`, y leídas por el mapa en orden XYZ, no cargan: cada pedido es un 404 y el fondo queda gris (falla F3, `orden-tms.sh`).

El fondo, el tramo y el área son ILUSTRATIVOS (ver `SALIDA.md` §1). Si en la app las teselas llegan por el canal OTA o por el servidor del producto sigue abierto: el ejemplo no elige.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Lo del anfitrión: tres contenedores (teselas, bundle y navegador sin red), la compuerta en los archivos y los digests |
| `src/teselas/generar.py` | El ráster ILUSTRATIVO del fondo, con GDAL; `gdal2tiles.py` lo corta en teselas en `dist/teselas/` |
| `src/contenido/mapa.js` | El mapa: Leaflet, el fondo propio con sus límites y la capa del tramo |
| `src/contenido/index.html` | La página que hace de contenido; con `?fondo=oficina`, el fondo de OpenStreetMap para la falla F1 |
| `src/contenido/tramo.geojson` | El tramo sintético `RN99990020` |
| `src/anfitrion/servir.mjs` | Un anfitrión mínimo, sólo con Node: sirve la página, el bundle, el tramo y las teselas, y anota cada pedido |
| `tests/captura.cjs` | Chromium con Playwright, sin red: cinco escenas, sus comprobaciones y las capturas |
| `orden-tms.sh` y `tests/orden-tms.cjs` | La falla F3: las teselas en orden TMS, en `dist/teselas-tms/`, servidas donde el mapa busca las suyas; Chromium sin red, sus comprobaciones y la captura 5 |
| `capturas/` | Las cinco capturas: cuatro de `correr.sh` y una de `orden-tms.sh` |
| `package.json`, `package-lock.json`, `.npmrc` | `leaflet` 1.9.4 y `esbuild` 0.28.2, con versión exacta; Node 22 obligatorio |
| `SALIDA.md` | La salida capturada, con las imágenes, sus digests y la fecha |

`dist/` y `node_modules/` no se guardan: los genera `correr.sh`.

## Precondiciones

- Docker Engine y las imágenes `qgis/qgis:3.44.16-noble`, `node:22-alpine` por el digest de `correr.sh` y `mcr.microsoft.com/playwright:v1.62.1-noble` (etiquetas fijas, nunca `latest`).
- Red sólo para `npm ci`. No hace falta .NET.

## Cómo se corre

Desde la raíz del repo de guías:

```bash
bash Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/correr.sh
bash Ejemplos/Complementos/Mapas/EJ-N9.8-Mapa-Sin-Conexion/orden-tms.sh   # la falla F3; después de correr.sh
```

## Resultado

Ver `SALIDA.md`: sin red, 12 de 12 teselas propias cargadas y 0 pedidos afuera; con el fondo de OpenStreetMap, 0 cargadas y 12 pedidos cortados, ninguno llegó a salir.
