# EJ-N6.6 · PostGIS en un contenedor con un volumen nombrado

Ejemplo puntual del complemento de Entorno, capítulo U-N6.2 (T-N6.2.2 y T-N6.2.3). Estado: A CONSTRUIR, construido y corrido el 2026-12-09.

## Qué demuestra

- Que la base de datos vive en el volumen nombrado y no en el contenedor: el contenedor A crea la base y guarda un tramo, termina y Docker lo borra; el contenedor B, nuevo, con el mismo volumen, encuentra el tramo.
- Falla provocada: sin el volumen nombrado, el contenedor C guarda el tramo y el D, nuevo, no lo encuentra (`relation "tramo" does not exist`).
- Dónde monta el volumen la imagen de PostgreSQL 18: en `/var/lib/postgresql`, que es la carpeta que declara la imagen.
- Que la imagen `postgis/postgis:18-3.7` ya trae PostGIS, y cuál es su digest el día de la corrida.

El tramo `RN99990040`, con superficie `Pavimentada`, es ILUSTRATIVO: usa el código y la superficie del caso, pero no es una ruta real.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `correr.sh` | Las órdenes del anfitrión: crea el volumen, lanza los contenedores A a D, muestra la imagen y borra el volumen |
| `paso.sh` | Lo que corre dentro de cada contenedor: arranca PostgreSQL con el arranque de la imagen, corre el SQL del paso y lo apaga |
| `crear.sql` | El paso «crear»: la extensión, la tabla `tramo` y un tramo |
| `leer.sql` | El paso «leer»: busca el tramo |
| `SALIDA.md` | La salida capturada, con la imagen, su digest y la fecha |

## Precondiciones

- Docker Engine y acceso a Docker Hub para bajar `postgis/postgis:18-3.7` (etiqueta fija, nunca `latest`).
- No hace falta .NET: el ejemplo no tiene código .NET.

## Cómo se corre

Desde la raíz del repo de guías, con bash:

```bash
bash Ejemplos/Complementos/Entorno/EJ-N6.6/correr.sh
```

El guion crea el volumen `guias-ej-n6-6` y lo borra al final. Si se corta antes, el volumen queda: se borra con `docker volume rm guias-ej-n6-6`. La contraseña de la base se genera al azar en cada corrida y no queda escrita en ningún archivo.

## Resultado

En `SALIDA.md`, en esta misma carpeta: §8 para la corrida con los archivos como están (el tramo `RN99990040`); §2, §3 y §5, para la primera corrida, con un tramo de prueba anterior. La §7 suma dos corridas más: la plantilla del anexo de U-N6.2 (una base que queda corriendo, con `--env-file .env` y `-p 127.0.0.1:5432:5432`) y el volumen montado en `/var/lib/postgresql/data`, donde la imagen 18 no arranca.
