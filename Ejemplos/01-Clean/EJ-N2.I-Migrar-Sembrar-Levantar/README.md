# EJ-N2.I · Migrar, sembrar y levantar desde cero en otra computadora

**Qué demuestra.** Con sólo el repositorio, una computadora nueva levanta la aplicación entera: la base vacía recibe el esquema por las migraciones y el catálogo y la red de ejemplo por la semilla, y la API responde con esos datos. Lo que se cargó trabajando en otra computadora no viaja con el repositorio: llega sólo con un volcado, y al restaurarlo trae también su historial de migraciones, así que `dotnet ef database update` no tiene nada que aplicar.

Es la integración parcial de T-N2.2.1, U-N2.3, U-N2.4 y U-N2.6 de la guía 1:

| Unidad | Lo que se ve aquí |
| --- | --- |
| U-N2.2 (T-N2.2.1) | el proveedor de PostgreSQL, sobre la imagen `postgis/postgis:18-3.7` |
| U-N2.3 (T-N2.3.1, T-N2.3.2) | las tres migraciones, pendientes en la base vacía, aplicadas con `dotnet ef database update`; la segunda vez no aplica nada |
| U-N2.4 (T-N2.4.1 a T-N2.4.3) | la semilla dentro de la migración `CatalogoYSemilla`: catálogo v1 y red de ejemplo |
| U-N2.6 (T-N2.6.1, T-N2.6.2) | el volcado de la base de ayer, restaurado en la computadora nueva, con su historial |

**Lo que no integra.** U-N2.5 (fecha, autor y baja lógica, EJ-N2.11), la geometría (T-N2.2.3, EJ-N2.10) y las cuentas por vía (T-N2.2.2): cada uno vive en su ejemplo, con su propia migración, y no entran en esta copia.

**De dónde sale el código.** Es una copia de EJ-N3.16 (el último paso de la cadena de código: dominio, aplicación, infraestructura, la API con controladores y DTO, y el panel), sin sus pruebas, a la que se suma lo de EJ-N2.9:

| Se suma | Dónde |
| --- | --- |
| las tres tablas del catálogo y sus filas (`HasData`) | `src/EJ-N2.I.Tramos.Infrastructure/Persistence/Catalogos/` |
| la red de ejemplo (`HasData`), llamada desde `OnModelCreating` | `…/Persistence/Semilla/RedDeEjemplo.cs`, `…/Persistence/TramosDbContext.cs` |
| las claves foráneas de la superficie y del estado del bacheo a su catálogo | `…/Configurations/TramoConfiguration.cs`, `…/Configurations/BacheoConfiguration.cs` |
| la migración `CatalogoYSemilla`, generada con `dotnet ef` y sin editar | `…/Persistence/Migrations/` |

`Inicial` y `Bacheos` son las de EJ-N3.16, sin tocar. La migración `CatalogoYSemilla` generada aquí es igual, línea por línea, a la de EJ-N2.9 (`diff` sin diferencias). Las pruebas de cada parte están en EJ-N3.16 y en EJ-N2.9; las de la semilla chocarían con las de la API de EJ-N3.16, que cargan sus propias zonas y rutas.

**Los guiones** (corren dentro del contenedor del SDK, con el repositorio montado en `/repo` en sólo lectura):
- `1-la-de-ayer.sh`: la computadora donde ya se trabajó. Migra, siembra y da de alta el tramo `RN99990040` por la API.
- `2-maquina-nueva.sh`: la otra computadora, con una base vacía en un volumen nuevo. Primero, la falla provocada: la API levantada sin migrar. Después, migrar, sembrar y levantar.
- `3-datos-de-ayer.sh`: en la computadora nueva, la API sobre la base restaurada del volcado de la de ayer.
- `comun.sh`: lo que usan los tres. Copia el repositorio a `/tmp/maquina` sin `bin/` ni `obj/`, como llegaría con un clon, y trabaja ahí.

**Precondiciones.** Docker. Las imágenes `mcr.microsoft.com/dotnet/sdk:10.0.403` (el SDK de `global.json`) y `postgis/postgis:18-3.7`. Red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo. La herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz. La cadena de conexión va en la variable de entorno `ConnectionStrings__Tramos`.

**Cómo se corre** (desde la raíz del repo; la salida de cada orden, en `SALIDA.md`):

```bash
# la computadora de ayer: su base, en un volumen propio
docker volume create guias-ej-n2-i-ayer
docker run -d --rm --name guias-ej-n2-i-ayer -e POSTGRES_PASSWORD=guias \
  -v guias-ej-n2-i-ayer:/var/lib/postgresql postgis/postgis:18-3.7
until docker exec guias-ej-n2-i-ayer pg_isready -h 127.0.0.1 -q; do sleep 1; done
docker run --rm --network container:guias-ej-n2-i-ayer -v "$PWD":/repo:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/1-la-de-ayer.sh

# su volcado, fuera del repositorio
mkdir -p ../respaldo
docker exec guias-ej-n2-i-ayer pg_dump -U postgres -Fc tramos > ../respaldo/tramos.dump
docker stop guias-ej-n2-i-ayer

# la computadora nueva: otra base, en un volumen nuevo
docker volume create guias-ej-n2-i-nueva
docker run -d --rm --name guias-ej-n2-i-nueva -e POSTGRES_PASSWORD=guias \
  -v guias-ej-n2-i-nueva:/var/lib/postgresql postgis/postgis:18-3.7
until docker exec guias-ej-n2-i-nueva pg_isready -h 127.0.0.1 -q; do sleep 1; done
docker run --rm --network container:guias-ej-n2-i-nueva -v "$PWD":/repo:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/2-maquina-nueva.sh

# los datos de ayer, en otra base de la computadora nueva
docker exec guias-ej-n2-i-nueva createdb -U postgres tramos_de_ayer
docker exec -i guias-ej-n2-i-nueva pg_restore -U postgres --exit-on-error -d tramos_de_ayer < ../respaldo/tramos.dump
docker run --rm --network container:guias-ej-n2-i-nueva -v "$PWD":/repo:ro \
  --user "$(id -u):$(id -g)" -e HOME=/tmp \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos_de_ayer;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash /repo/Ejemplos/01-Clean/EJ-N2.I-Migrar-Sembrar-Levantar/3-datos-de-ayer.sh

# al terminar
docker stop guias-ej-n2-i-nueva
docker volume rm guias-ej-n2-i-ayer guias-ej-n2-i-nueva
```

**Resultado esperado.** En la computadora nueva: sin migrar, la API arranca y `/capas` da 200, pero la consulta de tramos da 500 (`3D000: database "tramos" does not exist`). Después de `dotnet ef database update`, la consulta de la ruta `RN9999` da los dos tramos de la semilla, y no el `RN99990040` de ayer. Sobre la base restaurada, los tres, y `dotnet ef database update` responde «No migrations were applied. The database is already up to date.»

**Límites.**
- La «otra computadora» es otro contenedor con otro volumen en el mismo equipo, y el repositorio llega montado y copiado, no clonado de un remoto. Lo que tiene de nueva: base vacía, sin paquetes ni herramienta descargados, sin `bin/` ni `obj/`.
- Las claves y la cuenta `postgres` son las del contenedor de prueba, ILUSTRATIVAS. Las cuentas por vía (T-N2.2.2) no están.
- La base nueva se migra con `dotnet ef`, que pide el SDK. Las otras vías (el script idempotente, el *bundle*) no se corrieron aquí.
- El volcado se restaura en una base aparte (`tramos_de_ayer`). Restaurarlo sobre la base ya migrada y sembrada no se probó (SIN VERIFICAR).
