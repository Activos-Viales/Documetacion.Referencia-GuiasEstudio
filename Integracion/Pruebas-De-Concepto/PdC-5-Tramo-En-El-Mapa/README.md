# PdC-5 · El tramo en el mapa

**Estado:** construida y corrida desde cero el 2026-12-10, sobre el sistema de ID-3 (incremento I6), dos veces: la última, sobre la punta de la rama y con todo en verde. Las dos salidas están en `SALIDA.md`, la última primero.

**Qué valida.** EJ-N9.I, el tramo en el mapa sobre el sistema del caso: el mapa del panel muestra lo que hay en la base, pedido a la API en el momento, y nada más. Se sigue un solo tramo, que nace dentro de la prueba:
1. la persona de carga lo da de alta por la API, sin dibujo;
2. el técnico lo dibuja desde QGIS, con su propia cuenta;
3. la persona de carga lo da de baja.

En cada paso se mira la capa que publica la API (GeoJSON) y lo que Leaflet dibuja en el navegador. Después de la baja, el tramo no está en la capa ni en el mapa, y sigue en la base: con la baja marcada, quién la hizo y cuándo, y con su dibujo.

**Qué la pasaría sin validar.** Una capa cargada a mano. Un panel que lee un GeoJSON fijo, escrito una vez, dibuja el tramo igual que el sistema si se lo mira en un solo momento. Por eso esta prueba lo mira en tres momentos, y además levanta ese panel malo al lado del bueno y lo ve fallar:

| Momento | La capa de la API y el mapa del sistema | El mismo panel, con la capa a mano |
| --- | --- | --- |
| M1 · tras el alta, sin dibujo | ningún tramo | dibuja `RN99990050`: **rojo** |
| M2 · tras el dibujo del técnico | `RN99990050` | dibuja `RN99990050`: coincide, y en este momento solo no se distingue |
| M3 · tras la baja | ningún tramo | dibuja `RN99990050`: **rojo** |

El panel malo es el mismo panel de ID-3, la misma imagen y el mismo código. Lo único que cambia es a quién le pide los datos: a un intermediario (`pruebas/capa-a-mano.cjs`) que deja pasar todo hacia la API (el ingreso, la sesión, los tramos), salvo la capa. A `GET /api/capa` contesta siempre con `pruebas/capa-a-mano.geojson`. Ese archivo es el tramo con su línea, escrito a mano.

Tres cosas más que una capa a mano no puede imitar:
- la capa de la API trae el tramo con el id que la base le dio en el alta;
- la línea que publica la capa es la de la base: en M2, las coordenadas del GeoJSON se comparan con `ST_AsGeoJSON("Geometria")`;
- el navegador no dice cuántas líneas hay, sino cuáles: toca cada línea, y el acuse que vuelve por la costura (de `main.js` a .NET) dice el código del tramo.

**De qué se compone.** No copia código: levanta el sistema de ID-3 con sus dos archivos de Compose, por su ruta, y les suma un tercero, `compose.pdc5.yaml`.

| Lo que entra | De dónde | Dónde se enseña |
| --- | --- | --- |
| El sistema entero: la base, la API, el panel y el mapa | ID-3 (`../../ID-3-Tramo-En-El-Mapa/sistema/`), sobre ID-1 en I5 | I6 |
| La línea del tramo en PostGIS | EJ-N2.10 (`Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo/`), en la base de ID-1 | T-N2.2.3 |
| La baja lógica, con autor y fecha | EJ-N2.11 (`Ejemplos/01-Clean/EJ-N2.11-Fecha-Autor-Baja/`); en ID-3, la API la hace con la cuenta de la sesión | T-N2.5.1, T-N2.5.2 |
| El técnico con su cuenta, y la de consulta | EJ-N9.4 (`Ejemplos/Complementos/Mapas/EJ-N9.4-QGIS-Dos-Cuentas/`): base y guion de QGIS | T-N9.3.1, T-N9.3.2 |
| La capa publicada, sin bajas, y la regla de la provincia | EJ-N9.5 (`Ejemplos/Complementos/Mapas/EJ-N9.5-Capa-Publicada/`) | T-N9.3.3, T-N9.3.4 |
| El mapa con Leaflet, sobre la costura | EJ-N9.6 (`Ejemplos/Complementos/Mapas/EJ-N9.6-Mapa-Tramos/`) y EJ-N4.21 (`Ejemplos/01-Clean/EJ-N4.21-Costura-Mapa/`) | U-N9.4; U-N4.10 |
| El mapa detrás de un puerto | EJ-N9.7 (`Ejemplos/Complementos/Mapas/EJ-N9.7-Mapa-Aislado/`) | T-N9.4.3 |
| Las pruebas de base de los Bloques, con la cuenta de cada vía | EJ-N5.13 (`Ejemplos/02-Pruebas/EJ-N5.13-Casos-Bloques/`), corridas contra la base de esta prueba | T-N5.4.2 |

La teoría está en esos temas; aquí sólo se comprueba.

**Qué hay en esta carpeta.**

| Archivo | Qué hace |
| --- | --- |
| `compose.pdc5.yaml` | Lo que se suma a ID-3, todo con perfil. `capa-a-mano` y `panel-a-mano` son la falla provocada. `navegador-pdc5` es el navegador de la prueba. `pruebas-bloques` corre las pruebas de EJ-N5.13 contra la base del proyecto. |
| `pruebas/probar.sh` | La prueba entera, de punta a punta: levanta, recorre, compara y baja todo al salir. Las comparaciones dicen «COMPRUEBA ✓» o «COMPRUEBA ✗», y la falla provocada, «FALLA PROVOCADA». |
| `pruebas/navegador.cjs` | Playwright con Chromium. En cada panel ingresa con la cuenta de consulta, abre `/mapa` y toca cada línea. Corta todo pedido a otro servidor y lo cuenta. |
| `pruebas/capa-a-mano.cjs` y `pruebas/capa-a-mano.geojson` | El intermediario y la capa fija de la falla provocada. |
| `capturas/` | El mapa en M2 y en M3, en los dos paneles. |
| `SALIDA.md` | La corrida, completa. |

**Precondiciones.** Docker con Compose, `curl` y `jq` en la computadora que corre la prueba, y las imágenes de ID-3, por etiqueta y digest (la tabla «Entorno» de su `SALIDA.md`):
- `postgis/postgis:18-3.7`;
- `mcr.microsoft.com/dotnet/sdk:10.0.403` y `mcr.microsoft.com/dotnet/aspnet:10.0.14`;
- `node:22-alpine` y `mcr.microsoft.com/playwright:v1.62.1-noble`;
- `qgis/qgis:3.44.16-noble`.

Los puertos 8092 y 8093 de `127.0.0.1`, libres: son los de esta prueba, para que no choque con ID-3, que usa 8090 y 8091. Se cambian con `PDC5_PUERTO_API` y `PDC5_PUERTO_PANEL`.

**Cómo se corre.** Con el archivo de variables de ID-3: una copia de su `.env.example`, con las claves completas, fuera del repositorio. Desde esta carpeta:

```bash
bash pruebas/probar.sh ../../../../id3.env
```

La prueba se niega a empezar si ya existe algo del proyecto `guias-pdc5`: tiene que ser desde cero. Al salir, aunque falle, baja todo: contenedores, red, volúmenes y las imágenes que construyó.

**Resultado.** El de la última corrida, del 2026-12-10 (`SALIDA.md`): `rc final: 0`, con todo en verde. En detalle:
- el sistema pasa sus 26 comparaciones;
- en los tres momentos, la capa de la API y el mapa coinciden con la base, y en M2 también la línea;
- el mapa no pidió nada a otro servidor;
- tras la baja, el tramo sigue en la base, firmado por la persona de carga y con una fecha posterior a la del dibujo;
- la cuenta de consulta no puede deshacer la baja por SQL: `permission denied for table Tramos`;
- las pruebas de EJ-N5.13 contra esta base pasan 19 de 19. Una sola en rojo deja el `rc final` en 1;
- la capa a mano da rojo en M1 y en M3, y pasa en M2.

En la corrida anterior, EJ-N5.13 pasaba 13 de 19: su prueba de la cuenta de consulta daba de alta un código que ya estaba en el conjunto de ejemplo con que ID-1 siembra el sistema. Se cambió el código en EJ-N5.13.

**Lo que no prueba.**
- Que la línea que dibuja el mapa sea la de la base. La línea de la capa de la API se compara con la de la base en M2; del mapa se comparan los códigos de las líneas que dibuja, no sus coordenadas.
- El rojo de las comprobaciones nuevas: no se provocó ni un permiso de escritura de más para la cuenta de consulta ni una capa de la API con otra línea. Se vieron en verde.
- El fondo de calles: el mapa corre sin teselas, y con el fondo activado cambia lo que se pide afuera.
- La edición simultánea de dos técnicos.
- El tramo incompleto y el KMZ (I7).
- El respaldo y la restauración: los prueba ID-3 en su propia corrida.

**Datos.** El tramo `RN99990050`, su línea, el límite de la provincia, las cuentas (`carga`, `consulta`) y el conjunto de ejemplo del caso de estudio son ILUSTRATIVOS. Las claves se generan para cada corrida, fuera del clon, y no aparecen en la salida.
