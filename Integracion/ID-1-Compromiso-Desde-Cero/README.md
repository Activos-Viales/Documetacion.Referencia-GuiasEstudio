# ID-1 · El compromiso desde cero: la base, la API y el panel con un solo comando

**Estado:** primera parte construida y corrida el 2026-12-09 (EJ-N6.11: `compose.yaml`, arranque ordenado y guía de instalación). A CONSTRUIR: la identidad (I4) y «desde cero en otra máquina» (I5), que suman a esta carpeta sin reescribirla.

**Temas.** T-N6.5.1 (`compose.yaml`), T-N6.5.2 (arranque ordenado) y T-N6.5.4 (guía de instalación), del capítulo U-N6.5 del complemento de Entorno. T-N6.5.3 (respaldo y restauración) usa este sistema en EJ-N6.12 (`Ejemplos/Complementos/Entorno/EJ-N6.12/`).

## Qué demuestra

- Que con el repositorio y un archivo de claves, `docker compose up` levanta tres servicios: `db` (PostGIS), `api` y `panel`.
- Que la base nace con sus cuentas, su esquema y las zonas y rutas de ejemplo, porque la imagen corre los guiones de `db/` la primera vez, cuando el volumen está vacío.
- Que la API no arranca hasta que la base está **lista**, no sólo **corriendo**: `depends_on` con `condition: service_healthy` y un `healthcheck` con `pg_isready` por TCP.
- **Falla provocada:** con `pruebas/sin-espera.yaml`, la API espera sólo a que el contenedor de la base esté corriendo, y sus primeras respuestas son errores.
- Que las claves no están en el repositorio ni en las imágenes: llegan de un archivo fuera del clon, con `--env-file`.

## Qué hay en la carpeta

| Ruta | Qué es |
| --- | --- |
| `compose.yaml` | Los tres servicios, el volumen nombrado `datos` y el arranque ordenado |
| `.env.example` | La plantilla de las variables, sin claves. Su copia con claves va fuera del repositorio |
| `.gitignore` | Por si alguien deja la copia con claves en esta carpeta: no entra |
| `db/20-cuentas.sh` | Las cuentas `tramos_duenio` y `tramos_app`, con las claves del entorno del servicio |
| `db/30-esquema.sh` | El esquema, aplicado como la dueña, y los permisos de la API |
| `db/esquema.sql` | El script idempotente de las migraciones de EJ-N3.16, generado con `dotnet ef` y sin editar |
| `db/generar-esquema.sh` | Lo que vuelve a generar `db/esquema.sql`, dentro del contenedor del SDK |
| `pruebas/probar.sh` | Las pruebas del sistema levantado: la API contra la base, y el panel |
| `pruebas/sin-espera.yaml` | La falla provocada de T-N6.5.2 |
| `INSTALACION.md` | La guía de instalación: lo que lee quien instala sin los practicantes al lado |
| `THIRD-PARTY-NOTICES.md` | Los avisos de terceros de lo que este sistema usa y entrega |
| `SALIDA.md` | La salida de la corrida |

**Lo que se toma de otros ejemplos, por su ruta y sin copiarlo:**
- las imágenes de la API y del panel se construyen con los Dockerfile de EJ-N6.10, desde la raíz del repositorio, sobre el código de EJ-N3.16;
- las zonas y las rutas son el `sql/datos.sql` de EJ-N2.12, montado tal cual.

## Cómo se corre

Los pasos completos, con lo que hay que tener antes, están en `INSTALACION.md`. En corto, desde esta carpeta:

```bash
cp .env.example ../../../viales.env      # fuera del clon; completar las tres claves
docker compose --env-file ../../../viales.env build
docker compose --env-file ../../../viales.env up -d --wait
bash pruebas/probar.sh 8080 8081
docker compose --env-file ../../../viales.env down          # apaga; el volumen y los datos quedan
```

## El esquema

`db/esquema.sql` sale de las migraciones de EJ-N3.16 (`Inicial` y `Bacheos`). Se vuelve a generar, desde la raíz del repositorio, con el SDK del `global.json` y la herramienta `dotnet-ef` del manifiesto:

```bash
docker run --rm -v "$PWD":/repo:ro -v "$PWD/Integracion/ID-1-Compromiso-Desde-Cero/db":/salida \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Database=tramos;Username=tramos_duenio" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Integracion/ID-1-Compromiso-Desde-Cero/db/generar-esquema.sh
```

`dotnet ef` escribe el script sin conectarse a la base. La cadena de conexión va igual, sin clave, porque `AddInfrastructure` la exige al armar el contexto (`DependencyInjection.cs` de EJ-N3.16). El script es idempotente: cada migración se aplica sólo si no figura en `__EFMigrationsHistory`.

## Datos

Las zonas 1 y 2 y las rutas `RN9999`, `RN9998` y `RH0001` del conjunto de ejemplo del caso de estudio, y los tramos `RN99990040` y `RN99990050`, que dan de alta las pruebas. Todos ILUSTRATIVOS, como las cuentas.

## Lo que esta parte no muestra

- La identidad: la API y el panel de EJ-N3.16 no piden ingreso.
- Que el panel lea de la API: en este paso de la cadena todavía no la llama, y por eso no depende de ella.
- La «otra computadora»: la corrida es en el mismo equipo donde se construyeron las imágenes.
- La geometría de los tramos (EJ-N2.10) y las cuentas de técnico y de consulta (EJ-N2.12).
