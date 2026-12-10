# PdC-2 · El panel pasa por la API

**Qué valida.** Que el panel no tiene un atajo a las reglas: no referencia Application, Infrastructure ni Domain, lee y escribe sólo llamando a la API por HTTP en el mismo equipo (loopback), y el «sin permiso» que muestra es la respuesta de la API. Si la API no está, el panel no lee ni escribe.

**Qué la pasaría sin validar.** Un panel que muestra «sin permiso» pero llama a Application en su mismo proceso. Ese panel también esconde el botón y también manda a `/sin-permiso`: mirar la pantalla no alcanza. Por eso la prueba no mira sólo lo que dibuja el panel, sino qué pedidos llegan a la API y qué pasa cuando cambia o se detiene **sólo** la API:

| Lo que se mira | Un panel que pasa por la API | Un panel que llama a Application en su proceso |
| --- | --- | --- |
| Qué ensamblados lleva el panel | Contracts y lo suyo | también Application (y, para guardar, Infrastructure) |
| El panel sin su propia regla, la API con la suya | «sin permiso», con un 403 en el registro de la API | guarda, o decide solo sin ningún pedido a la API |
| El mismo panel, la API sin su regla | «guardado», con un 201 en el registro de la API | no cambia: la API no participa |
| La API detenida | no lee, no escribe y no deja ingresar | sigue leyendo y escribiendo |

**De qué se compone.** No construye código: toma tres ejemplos de la guía 1 por su ruta.

| Parte | Ejemplo | Temas |
| --- | --- | --- |
| 1. El esqueleto: qué referencia el panel | EJ-N1.11 (`Ejemplos/01-Clean/EJ-N1.11-Esqueleto/`) | T-N1.2.1 |
| 2. La lectura por la API, y sin la API | EJ-N4.20 (`Ejemplos/01-Clean/EJ-N4.20-ABM-Tramos/`) | T-N4.3.1 a T-N4.3.5 |
| 3. La misma operación por el panel y por la API, con una cuenta de nivel 1 | EJ-N4.12 (`Ejemplos/01-Clean/EJ-N4.12-Consulta-Sin-Permiso/`), cuya API es la de EJ-N3.11 (`Ejemplos/01-Clean/EJ-N3.11-Politicas-Por-Nivel/`) | T-N4.5.2; T-N3.4.1 a T-N3.4.3 |

La teoría está en esos temas; aquí sólo se comprueba.

La composición prevista para esta prueba nombraba también EJ-N1.14 y EJ-N3.9. EJ-N3.9, el ingreso con la cookie, llega dentro de EJ-N4.12: EJ-N4.12 es una copia de EJ-N3.11, y EJ-N3.11 lo es de EJ-N3.9 (sus `README.md`). EJ-N1.14, los ciclos de vida del contenedor de dependencias, no cambia por dónde pasa la llamada del panel, y por eso no se compone aquí.

**En ID-1.** El esqueleto es el código del primer incremento: su panel no llama a la API, así que ahí no hay nada que pase por loopback (parte 1). La lectura por la API se prueba sobre EJ-N4.20, el ABM con que sigue el compromiso (parte 2). La comprobación de las referencias del panel con una prueba que se ve fallar es de PdC-4.

**Qué hay en esta carpeta.**
- `compose.yaml`: la base (`postgis/postgis:18-3.7`) y el SDK (`mcr.microsoft.com/dotnet/sdk:10.0.403`) en la misma red, sin puertos publicados.
- `pruebas/probar.sh`: copia los ejemplos a `/tmp` del contenedor, compila, migra, siembra, levanta la API y el panel, y hace de navegador con `curl`. Las fallas provocadas cambian esa copia, nunca el repositorio. Cada resultado se compara con lo esperado (`COMPRUEBA`); sale con 1 si alguno no coincide.
- `pruebas/Sembrar/`: un programa corto que corre el `sembrar.sql` de cada ejemplo, porque el contenedor del SDK no trae `psql`.
- `SALIDA.md`: la corrida, completa.

**Cómo se corre** (desde esta carpeta). Las claves van en un archivo **fuera del repositorio**, con `POSTGRES_PASSWORD=<una clave>` y `UID_GID=<uid>:<gid>` (lo que da `echo "$(id -u):$(id -g)"`). Las de las cuentas de ejemplo las inventa `probar.sh` en cada corrida.

```bash
docker compose --env-file ../../../../pdc2.env up -d --wait db
docker compose --env-file ../../../../pdc2.env run --rm pruebas
docker compose --env-file ../../../../pdc2.env down -v
```

**Resultado esperado.** 24 comprobaciones bien y ninguna mal. Con la API detenida, el ingreso por el panel responde 500, y eso está dentro de lo esperado: no deja ingresar, que es lo que se comprueba. El 500 sale porque el punto de ingreso del panel no atrapa el error de conexión con la API, y en el registro del panel aparece la `HttpRequestException` (paso 3.8 y sección 3 de `SALIDA.md`). Lo que corresponde es un aviso, como el que muestra el alta en el mismo paso. Desde el 2026-12-10, EJ-N4.12 atrapa ese error y vuelve a la página de ingreso con un aviso (su `SALIDA.md`, pasos 16 y 17); esta prueba de concepto no se volvió a correr después del cambio, y lo que dice del 500 es de su corrida. El paso a paso y lo que la corrida no prueba (el modo interactivo del panel, por ejemplo) están en `SALIDA.md`.

**Datos.** Los del conjunto de ejemplo del caso de estudio, del `sembrar.sql` de cada ejemplo. ILUSTRATIVOS.
