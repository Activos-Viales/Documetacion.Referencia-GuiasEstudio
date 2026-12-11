# Guía de instalación del sistema de tramos

Para quien instala el sistema desde el repositorio, sin los practicantes al lado. Al terminar quedan corriendo, en un equipo con Linux, tres servicios: la base de datos (PostgreSQL con PostGIS), la API y el panel.

**Estado que describe:** las secciones 1 a 6, EJ-N6.11, la carpeta como quedó en el commit `95c5fdd`. Después del paso 1, `git switch --detach 95c5fdd` deja el repositorio en ese estado. La sección 7 suma lo que cambia desde I4, la etiqueta `id1-i4`: las cuentas de prueba y el ingreso. La sección 8, los pasos desde cero de I5, la etiqueta `id1-i5` y la rama. Los incrementos de ID-1 se comprueban con las órdenes de su sección en `README.md`.

Esta guía no es la guía de usuario (cómo se usa el panel) ni el manual técnico (cómo está hecho el sistema).

## Índice

1. Lo que tiene que haber antes
2. Instalar
3. Comprobar que funciona
4. Apagar, encender y actualizar
5. Lo que no hay que hacer
6. Si algo falla
7. Desde I4: las cuentas de prueba y el ingreso
8. Desde I5: desde cero, en un equipo que nunca lo tuvo

## 1. Lo que tiene que haber antes

| Qué | Para qué | Cómo se comprueba |
| --- | --- | --- |
| Docker Engine con el complemento Compose. Probado con Engine 29.10.1 y Compose v5.8.1 | correr los tres servicios | `docker version` y `docker compose version` |
| Git | traer el repositorio | `git --version` |
| Salida a internet hacia Docker Hub, `mcr.microsoft.com` y `api.nuget.org` | bajar las imágenes y los paquetes la primera vez | la primera vez, `build` y `up` los bajan; si no hay salida, fallan |
| Los puertos 8080 y 8081 del equipo libres | la API y el panel | `ss -ltn` no los muestra; si están ocupados, se cambian en el archivo de variables (§2, paso 3) |
| Un usuario que pueda usar Docker | correr las órdenes de esta guía | `docker ps` responde sin error |

No hace falta instalar .NET ni PostgreSQL: las imágenes los traen.

## 2. Instalar

Todas las órdenes se escriben en una terminal. Desde el paso 2, en la carpeta `Integracion/ID-1-Compromiso-Desde-Cero` del repositorio, donde deja el paso 1.

**Paso 1. Traer el repositorio.**

```bash
git clone <dirección-del-repositorio> guias
cd guias/Integracion/ID-1-Compromiso-Desde-Cero
```

**Paso 2. Copiar la plantilla de las variables fuera del repositorio.** Las claves no se guardan nunca dentro del clon. La copia va tres carpetas más arriba, al lado de la carpeta `guias`:

```bash
cp .env.example ../../../viales.env
chmod 600 ../../../viales.env
```

**Paso 3. Completar las claves.** El archivo tiene tres claves vacías: `POSTGRES_PASSWORD`, `TRAMOS_DUENIO_CLAVE` y `TRAMOS_APP_CLAVE`. Cada una lleva un valor distinto. Esta orden genera uno al azar:

```bash
head -c 18 /dev/urandom | od -An -tx1 | tr -d ' \n'; echo
```

Se pega cada valor después del `=` de su línea, con un editor de texto. Si los puertos 8080 u 8081 están ocupados, se cambian `API_PUERTO` y `PANEL_PUERTO` en el mismo archivo.

**Paso 4. Comprobar el archivo.** Esta orden no muestra las claves; si falta alguna, dice cuál:

```bash
docker compose --env-file ../../../viales.env config --quiet
```

Si no escribe nada, el archivo está completo.

**Paso 5. Levantar el sistema.**

```bash
docker compose --env-file ../../../viales.env build
docker compose --env-file ../../../viales.env up -d --wait
```

La primera vez, `build` tarda varios minutos: baja las imágenes y compila la API y el panel. Después, `up` crea la base con sus cuentas, sus tablas y las zonas y rutas de ejemplo. `up` termina cuando la base está lista y la API y el panel corren; la API puede tardar unos segundos más en atender. Las siguientes veces la base ya existe y no se vuelve a crear.

## 3. Comprobar que funciona

```bash
docker compose --env-file ../../../viales.env ps
bash pruebas/probar.sh 8080 8081
```

En `ps`, la base tiene que figurar `healthy`, y la API y el panel, `Up`. `probar.sh` consulta la API, da de alta un tramo de ejemplo, lo vuelve a consultar y abre el panel. Lo esperado:

- `/capas` responde `HTTP 200`;
- el alta del tramo `RN99990040` responde `HTTP 201` la primera vez;
- la consulta de la ruta `RN9999` lo trae;
- el panel responde `HTTP 200`.

El panel se abre en un navegador del mismo equipo en `http://127.0.0.1:8081`, y la API, en `http://127.0.0.1:8080`. Los dos se publican sólo en `127.0.0.1`: desde otro equipo no se ven.

## 4. Apagar, encender y actualizar

| Para | Orden | Qué pasa con los datos |
| --- | --- | --- |
| apagar | `docker compose --env-file ../../../viales.env down` | quedan en el volumen `guias-id1_datos`; los contenedores y la red se borran |
| encender | `docker compose --env-file ../../../viales.env up -d --wait` | se usan los del volumen: el registro de la base dice `Skipping initialization` |
| actualizar después de `git pull` | `docker compose --env-file ../../../viales.env build` y después `docker compose --env-file ../../../viales.env up -d --wait` | se usan los del volumen. `build` reconstruye las imágenes de la API y del panel; que `up` recree sus contenedores cuando el código cambió no se probó (SIN VERIFICAR) |

## 5. Lo que no hay que hacer

- **`down -v` borra la base.** La opción `-v` borra el volumen con los datos. Sólo se usa para empezar de cero, y antes se hace un respaldo (el procedimiento está en `Ejemplos/Complementos/Entorno/EJ-N6.12/`).
- **No guardar el archivo de variables dentro del repositorio** ni mandarlo por correo o por chat. Se guarda en un lugar seguro: las cuentas de la base se crean con esas claves la primera vez, y la API usa la suya cada vez que arranca.
- **No cambiar la etiqueta de la imagen de la base** (`postgis/postgis:18-3.7`) sin probar antes la migración de los datos.

## 6. Si algo falla

| Lo que se ve | Qué significa | Qué hacer |
| --- | --- | --- |
| `required variable TRAMOS_APP_CLAVE is missing a value: falta TRAMOS_APP_CLAVE en el archivo de variables` (o el nombre de otra clave) | una clave quedó vacía | completarla en `../../../viales.env` (§2, paso 3) |
| un error que nombra el puerto 8080 u 8081 | el puerto está ocupado por otro programa | cambiar `API_PUERTO` o `PANEL_PUERTO` en el archivo de variables y repetir el paso 5 |
| la base no figura `healthy` en `ps` | la base no llegó a estar lista | ver su registro: `docker compose --env-file ../../../viales.env logs db` |
| la API responde `HTTP 500` | la API no llega a la base | ver su registro: `docker compose --env-file ../../../viales.env logs api` |

## 7. Desde I4: las cuentas de prueba y el ingreso

Desde I4, la API y el panel piden una cuenta. Para probar el sistema hay dos cuentas de prueba: «consulta», de nivel 1, que lee y no modifica, y «carga», de nivel 2, que lee, da de alta y modifica. Las crea la API al arrancar, sólo en el entorno de desarrollo, y ese entorno lo pone el archivo `pruebas/cuentas-de-prueba.yaml`. **Un sistema en uso no lleva ese archivo:** sin él, las cuentas de prueba no existen.

**Las variables nuevas.** Sobre las tres claves del paso 3:

| Variable | Qué es | Obligatoria |
| --- | --- | --- |
| `CUENTAS_DE_PRUEBA_CLAVE` | La clave de las dos cuentas de prueba. Tiene que tener al menos 6 caracteres, con una mayúscula, una minúscula, un número y un símbolo | Sí, si se usa `pruebas/cuentas-de-prueba.yaml` |
| `ADMINISTRADOR_USUARIO`, `ADMINISTRADOR_CLAVE` | La primera cuenta de administración, de nivel 4. Si las dos traen algo, la API la crea en su primer arranque | No |

La orden del paso 3 da sólo minúsculas y números. Para `CUENTAS_DE_PRUEBA_CLAVE` se le agregan adelante una mayúscula, una minúscula, un número y un símbolo, por ejemplo así:

```bash
echo "Aa1-$(head -c 12 /dev/urandom | od -An -tx1 | tr -d ' \n')"
```

**Levantar con las cuentas de prueba.** En lugar del paso 5:

```bash
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
```

Desde I4 el sistema tiene dos volúmenes: `guias-id1_datos`, con los datos, y `guias-id1_claves`, con el anillo de claves que cifra la sesión, compartido por la API y el panel. `down` los conserva y `down -v` borra los dos.

**Ingresar.** En el panel, `http://127.0.0.1:8081`: sin sesión, manda a la página de ingreso, donde se escribe la cuenta («consulta» o «carga») y la clave. Por la API, el ingreso deja la cookie de la sesión en un archivo, y los pedidos siguientes la llevan:

```bash
curl -c sesion.txt -X POST http://127.0.0.1:8080/api/cuentas/ingreso \
  -H 'Content-Type: application/json' -d '{"usuario":"carga","clave":"<la clave>"}'
curl -b sesion.txt http://127.0.0.1:8080/api/tramos/<identificador>
```

Lo esperado, según la corrida de I4: el ingreso responde `HTTP 204`; sin la cookie, la consulta responde `HTTP 401`; con la cookie de «consulta», un alta responde `HTTP 403` y no guarda nada. El archivo `sesion.txt` es como una llave: se borra al terminar.

**Comprobar que funciona.** `probar.sh` necesita, desde I4, el archivo de variables, porque ingresa con las dos cuentas:

```bash
bash pruebas/probar.sh 8080 8081 ../../../viales.env
```

Escribe en la base: se corre sobre un sistema recién levantado, y para repetirlo hace falta `down -v` y otra vez `up` (ver §5 antes de hacerlo con datos que importan).

## 8. Desde I5: desde cero, en un equipo que nunca lo tuvo

Es la demostración del cierre: un clon limpio, un equipo sin datos del sistema y sólo contenedores. Los pasos son los de las secciones 2 y 7, en este orden. Corrieron sobre I5 el 2026-12-10, desde un clon limpio (`SALIDA-I5.md`, sección 6, y PdC-1): la base nace con sus migraciones y su conjunto de ejemplo, `probar.sh` da 96 bien y 0 mal, y la aceptación, sobre otra base nueva, corre todas sus pruebas en verde. Si el equipo está cargado, los guiones de inicio de la base pueden tardar más que la espera de `up -d --wait`, que entonces dice que la base quedó `unhealthy`: la base termina sola, y un segundo `up -d --wait` levanta la API y el panel.

Desde el 2026-12-10, `compose.yaml` le da a la base `PGCTLTIMEOUT: "600"`: en el primer arranque, `pg_ctl` espera hasta 600 s (y no 60) a que el servidor temporal de los guiones de inicio arranque y se apague, así un equipo cargado no reinicia la base a mitad de camino. No alarga la espera del `healthcheck`.

```bash
git clone <dirección-del-repositorio> guias
cd guias/Integracion/ID-1-Compromiso-Desde-Cero
cp .env.example ../../../viales.env && chmod 600 ../../../viales.env
# completar las claves (§2, paso 3, y §7) y comprobar el archivo (§2, paso 4)
docker volume ls --filter name=guias-id1                     # antes: ningún volumen del sistema
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml build --no-cache
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
bash pruebas/probar.sh 8080 8081 ../../../viales.env
# la aceptación, sobre otra base nueva: probar.sh escribió en ésta
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml down -v
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml up -d --wait
docker compose --env-file ../../../viales.env -f compose.yaml -f pruebas/cuentas-de-prueba.yaml \
  -f pruebas/integracion.yaml run --rm -v "$PWD/../../../informe":/salida integracion \
  bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/pruebas/aceptacion.sh
```

`probar.sh` y la aceptación escriben en la base, y cada una va sobre la suya, recién levantada: de ahí el `down -v` entre las dos, que acá no borra nada que importe, porque la base acaba de nacer. La aceptación sale con 1 mientras queden criterios sin caso o con casos parciales en la matriz (hoy, HC-7.3, HC-8.3, HC-9.1 y RNF-M.1), aunque todas sus pruebas pasen: el informe, en `../../../informe`, dice cuáles. Las pruebas de integración solas (`run --rm integracion`) salen con 1 si alguna falla.

Qué cambia en I5: la base nace con el catálogo v1 (tipos de activo, superficie y estado del bacheo), que llega con las migraciones, y la API publica la consulta de zonas y rutas. Nada de eso pide un paso a mano.

`--no-cache` construye las imágenes de la API y del panel sin reusar nada de una construcción anterior, y `docker volume ls` vacío asegura que la base nace en ese momento. Si el equipo ya tuvo el sistema, el volumen viejo haría que la base no se cree de nuevo, y la demostración no probaría nada: antes se respalda (§5) y se borra con `down -v`. La prueba automática de estos pasos, desde un clon limpio y con otro nombre de proyecto, es `Integracion/Pruebas-De-Concepto/PdC-1-Desde-Cero/`.
