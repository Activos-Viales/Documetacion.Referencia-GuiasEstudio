# EJ-N5.8 · Pruebas contra PostGIS real con la cuenta de la aplicación: fecha, autor y suplantación

**Qué demuestra.** Lo que sólo la base sabe de la fecha y del autor (historias HC-5 y HC-8 del caso de estudio), probado contra PostgreSQL con PostGIS de verdad y con la cuenta con que escribe la aplicación, `tramos_app`: no con la de administración. Las pruebas escriben un tramo y un bacheo como los escribe la API (el caso de uso, el interceptor del autor y el contexto de EF Core de EJ-N3.15) y leen después la fila con SQL. Verifican que la fecha la pone el reloj de la base aunque quien escribe mande otra, que una modificación no reescribe el autor ni la fecha del alta, y que la cuenta de la aplicación no puede borrar, ni apagar el disparador de la fecha y del autor, ni actuar como la dueña de las tablas. Una prueba muestra el límite: con la cuenta de la aplicación, la base guarda el autor que le mandan; que ese autor sea el de la sesión lo cuida la API (EJ-N3.15).

**Temas.** T-N5.4.1 (por qué base real: las reglas que viven en la base), T-N5.4.2 (los casos esenciales: las escrituras del tramo y del bacheo con la cuenta de la aplicación, con fecha, autor y rechazo de la suplantación) y T-N5.4.3 (aislar la base: la base del Compose, esencial; Testcontainers, opcional, en `ConTestcontainers/`).

**De dónde sale.** No es una copia de la cadena:

| Pieza | De dónde |
| --- | --- |
| el código que escribe: dominio, caso de uso del alta, contexto, interceptor del autor | EJ-N3.15, por ruta relativa desde el proyecto de pruebas (no se copia) |
| el esquema de la base: tablas, permisos del rol `tramos_aplicacion` sin `DELETE`, disparador `TR_Tramos_Trazabilidad` | `db/esquema.sql`, el script de las tres migraciones del caso de EJ-N3.15 (Inicial, Bacheos y Trazabilidad), generado con `dotnet ef` por `db/generar-esquema.sh` sobre una copia en `/tmp` |
| las cuentas: `tramos_duenio` (dueña de las tablas) y `tramos_app` (la aplicación) | `db/20-cuentas.sh`, como la base del sistema (ID-1), más los dos roles de la trazabilidad y `tramos_app` dentro de `tramos_aplicacion` |
| las zonas y las rutas | el conjunto de datos de ejemplo, `01-Clean/EJ-N2.12-Volcado-Y-Restauracion/sql/datos.sql`, montado por su ruta |
| la imagen de la base | `postgis/postgis:18-3.7`, la de la base del sistema |

La base del sistema (ID-1) parte de EJ-N3.16, que todavía no tiene las columnas de fecha y autor; las suma en su incremento de identidad.

**Los archivos.**

| Archivo | Qué hace |
| --- | --- |
| `compose.yaml` | la base (`db`) y el contenedor de las pruebas (`pruebas`, con el SDK) en la misma red; la base no se publica en el equipo |
| `.env.example` | las variables: las tres claves y el usuario del contenedor de las pruebas. La copia con las claves va fuera del repositorio |
| `db/20-cuentas.sh`, `db/30-esquema.sh` | lo que corre la imagen una sola vez, con el volumen vacío: las cuentas y el esquema, aplicado como la dueña |
| `db/esquema.sql`, `db/generar-esquema.sh` | el esquema de EJ-N3.15 y cómo se vuelve a generar |
| `tests/EJ-N5.8.Tramos.PostGIS.Tests/EscriturasConLaCuentaDeLaAppTests.cs` | la cuenta, el alta del tramo, la fecha, la modificación, el bacheo y el límite del autor |
| `tests/…/LoQueLaCuentaDeLaAppNoPuedeTests.cs` | lo que la base le niega a la cuenta de la aplicación (42501), cada intento en una transacción que se deshace |
| `tests/…/ConTestcontainers/BaseDeUnSoloUsoTests.cs` | la variante opcional: un contenedor por corrida, levantado desde la prueba. Corrida aparte: `SALIDA-Testcontainers.md` |
| `pruebas/cuentas-y-permisos.sql` | lo que la base dice de sus cuentas y permisos |
| `pruebas/sin-el-rol.sql` | la falla provocada 2: la cuenta de la aplicación con permisos sueltos, sin el rol |

**Las pruebas con base** llevan la categoría `Base` y leen su propia variable, `ConnectionStrings__TramosPruebas`, nunca la de la API. `compose.yaml` la arma con la cuenta `tramos_app`. Sin la variable, quedan ignoradas.

**Las claves no están en el repositorio.** Van en una copia de `.env.example` fuera de la carpeta del clon; `.gitignore` deja afuera cualquier `.env`.

**Datos.** Los del conjunto de ejemplo del caso de estudio. Los tramos `RN99990020` a `RN99990070`, el bacheo del km 3,25 con 1,80 m² y los nombres de cuenta de las personas (`ana.carga`, `beto.carga`, `otra.persona`) son ILUSTRATIVOS.

**Precondiciones.** Docker con Compose; las imágenes `postgis/postgis:18-3.7` y `mcr.microsoft.com/dotnet/sdk:10.0.403`. Para la variante opcional, además, que la prueba pueda hablar con Docker.

**Cómo se corre** (desde esta carpeta, con las claves en `../../../../pruebas.env`):

```bash
docker compose --env-file ../../../../pruebas.env up -d --wait db     # la base: vacía, con cuentas, esquema y datos
docker compose --env-file ../../../../pruebas.env exec -T db psql -U postgres -d tramos < pruebas/cuentas-y-permisos.sql
docker compose --env-file ../../../../pruebas.env run --rm pruebas    # las pruebas, con la cuenta tramos_app
docker compose --env-file ../../../../pruebas.env down -v             # todo abajo, también el volumen
```

La cuenta de la aplicación no borra, así que las pruebas no pueden limpiar lo que escriben: cada corrida empieza con una base nueva (`down -v` al terminar). Si se corren dos veces sobre la misma base, el alta responde que el código ya existe.

Para volver a generar el esquema, desde la raíz del repositorio:

```bash
docker run --rm --user "$(id -u):$(id -g)" -e HOME=/tmp -v "$PWD":/repo:ro \
  -v "$PWD/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db":/salida \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/02-Pruebas/EJ-N5.8-PostGIS-Cuenta-App/db/generar-esquema.sh
```

La variante opcional, con Docker al alcance de la prueba: `dotnet test --filter "Category=Testcontainers"`.

**Resultado esperado.** Con `tramos_app`, 10 pruebas en verde, y la variante opcional ignorada (`Skipped`). Dos fallas provocadas, sin tocar ningún archivo del repositorio:
- con la cuenta de administración (`postgres`) en la variable de las pruebas, 5 en rojo: la base deja borrar, apagar el disparador y actuar como la dueña, y las pruebas de fecha y autor pasan igual;
- con `tramos_app` fuera del rol `tramos_aplicacion` y con permisos sueltos (`pruebas/sin-el-rol.sql`), 5 en rojo: cada alta queda firmada por `tramos_app` en lugar de la persona, y el bacheo no se puede dar de alta.

Todo, con la salida, en `SALIDA.md`.

**Lo que queda para después.** La fecha y el autor del bacheo (la tabla `Bacheos` todavía no los tiene) y la modificación con sesión piden pasos de la cadena que no existen. Las demás cuentas (la de técnico, la de QGIS, la de consulta) y los casos de los Bloques son de EJ-N5.13. La variante con Testcontainers corrió aparte, con la imagen de PostGIS y Ryuk, en verde (`SALIDA-Testcontainers.md`).
