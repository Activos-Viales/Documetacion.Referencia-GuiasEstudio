# EJ-N5.11 · La E2E del alta de un tramo, en un navegador

**Qué demuestra.** La promesa del alta del tramo (historia HC-2 del caso), probada como la vive la persona: en el panel de EJ-N4.10, carga un tramo pavimentado, `RN99990040`, de 20 a 31,5 km; aprieta «Guardar»; lee «Tramo RN99990040 guardado.»; y, al volver a consultar, el tramo sigue ahí. El mismo caso se ve en rojo cuando la promesa no se cumple.

**Temas.** T-N5.5.1 (qué prueba un caso E2E) y T-N5.5.4 (el caso que no falla al azar), en el capítulo de U-N5.5.

**De dónde sale.** El sistema es el de EJ-N4.10, sin cambios: la base, la API y el panel se compilan desde su carpeta, por su ruta en el repositorio (`EJ-N5.11-E2E-Alta-Tramo.slnx`). Aquí sólo hay:
- `tests/EJ-N5.11.Tramos.E2E/E2EBase.cs`: la base de los casos. Se conecta al navegador de otro contenedor, pone la dirección del panel y la cultura argentina, y espera a que el circuito de Blazor haya dibujado la página antes de tocar nada.
- `tests/EJ-N5.11.Tramos.E2E/AltaDelTramoTests.cs`: el caso, en sus tres partes: llegar, actuar y verificar. Cada control se busca por su etiqueta, y el botón por su rol y su nombre (`GetByRole(AriaRole.Button, … "Guardar")`).
- `compose.yaml` y `sistema.sh`: la base, el sistema (la API y el panel) y el navegador, juntos y sin puertos publicados en el equipo.

**Las piezas**

| Servicio | Imagen | Qué hace |
| --- | --- | --- |
| `base` | `postgis/postgis:18-3.7` | PostgreSQL con PostGIS, vacía en cada `up` |
| `sistema` | `mcr.microsoft.com/dotnet/sdk:10.0.403` | Compila, siembra la base (la semilla de EJ-N4.10), levanta la API en `127.0.0.1:5071` y el panel en el puerto 5081; corre la prueba |
| `navegador` | `mcr.microsoft.com/playwright:v1.62.1-noble` | Chromium con el servidor de Playwright en el puerto 3000, en la versión del cliente (1.62.0) |

La prueba le habla al navegador por `E2E__Navegador` (`ws://navegador:3000/`), y el navegador al panel por `E2E__Panel` (`http://sistema:5081/`). La consulta final va a la API, `E2E__Api`: la lista de tramos del panel todavía muestra datos de ejemplo. Sin esas variables, el caso queda ignorado, no falla. Su categoría es `E2E`: un paso que filtra `Category!=E2E` no lo corre.

**Precondiciones.** Docker con Compose, y red en cada `up`, porque ningún contenedor guarda su caché en un volumen: el restore de NuGet vuelve a bajar los paquetes, y `npx` vuelve a bajar el servidor de Playwright 1.62.0. La clave de la base va en un archivo fuera del repositorio, copia de `.env.example`.

**Cómo se corre** (desde esta carpeta):

```bash
cp .env.example ../../../../e2e.env        # y completá POSTGRES_PASSWORD y E2E_USUARIO: los números que dan id -u e id -g, por ejemplo 1000:1000
docker compose --env-file ../../../../e2e.env up -d --wait
docker compose --env-file ../../../../e2e.env exec sistema bash sistema.sh probar
docker compose --env-file ../../../../e2e.env down -v
```

El primer `up` tarda: compila el sistema dentro del contenedor. La base es nueva en cada `up`, y el caso usa siempre el mismo código: correr `probar` dos veces sin bajar y volver a subir da el rojo del código repetido (ver `SALIDA.md`).

**La falla provocada.** Con el sistema arriba, `docker compose … exec sistema bash sistema.sh apagar-api` para la API y deja el panel solo; `probar` da el caso en rojo, y la salida dice lo que veía la persona.

**Resultado esperado.** El caso en verde con la base recién sembrada; en rojo con el código ya usado y con la API apagada. Todo en `SALIDA.md`.

**Lo que no se comprobó** (SIN VERIFICAR): el foco y el anuncio del aviso por un lector de pantalla (el caso mira el estado, el texto y el rol, no lo que se oye); y que el caso falle sin la espera del circuito de `AbrirAsync`: no se corrió sin ella.
