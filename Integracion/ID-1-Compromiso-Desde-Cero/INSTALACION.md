# Guía de instalación del sistema de tramos

Para quien instala el sistema desde el repositorio, sin los practicantes al lado. Al terminar quedan corriendo, en un equipo con Linux, tres servicios: la base de datos (PostgreSQL con PostGIS), la API y el panel.

**Estado que describe:** EJ-N6.11, la carpeta como quedó en el commit `95c5fdd`. Después del paso 1, `git switch --detach 95c5fdd` deja el repositorio en ese estado. Los incrementos de ID-1 se levantan con las órdenes de su sección en `README.md`.

Esta guía no es la guía de usuario (cómo se usa el panel) ni el manual técnico (cómo está hecho el sistema).

## Índice

1. Lo que tiene que haber antes
2. Instalar
3. Comprobar que funciona
4. Apagar, encender y actualizar
5. Lo que no hay que hacer
6. Si algo falla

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
