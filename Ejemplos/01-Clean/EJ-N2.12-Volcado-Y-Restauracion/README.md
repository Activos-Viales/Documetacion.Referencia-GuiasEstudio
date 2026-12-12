# EJ-N2.12 · Volcado y restauración: la base de ayer, con sus permisos, en un contenedor limpio

**Qué demuestra.** La base del caso (zonas, rutas y tramos, con el esquema de las migraciones de EJ-N2.7) se vuelca con `pg_dump` y se restaura en un contenedor nuevo, que no tiene nada. El volcado trae las tablas, los datos, el historial de migraciones, los dueños y los permisos de cada cuenta; no trae las cuentas. Si las cuentas no existen antes en el contenedor limpio, la restauración deja los datos, pero los dueños y los permisos se pierden (falla provocada). Con las cuentas creadas antes, los dueños y los permisos quedan iguales a los de la base de ayer, y cada cuenta puede y no puede lo mismo que antes.

**Temas.** T-N2.6.1 (volcado lógico) y T-N2.6.2 (restauración), del capítulo de U-N2.6.

**Parte de la cadena, sin copiarla.** El esquema sale de las migraciones de `../EJ-N2.7-Esquema-Desde-Diccionario/` (la carpeta completa, con `Inicial`), como un script idempotente de `dotnet ef migrations script`. Esta carpeta no copia la solución ni la cambia.

| Archivo | Qué hace |
| --- | --- |
| `sql/cuentas.sql` | las cuatro cuentas: la dueña de las tablas (`tramos_duenio`), la aplicación, el técnico QGIS y consulta. Claves ILUSTRATIVAS |
| `sql/permisos.sql` | qué puede cada cuenta: consulta sólo lee; la aplicación lee, da de alta y modifica tramos, y no borra ni cambia la estructura; el técnico da de alta tramos y corrige sólo su código y su ruta (permiso por columna) |
| `sql/datos.sql`, `sql/tramos.sql` | el conjunto de datos de ejemplo del caso de estudio; los tramos los da de alta la aplicación |
| `1-origen.sh` | la base de ayer: cuentas, esquema, permisos y datos; lo que cada cuenta puede; el volcado en dos formatos |
| `2-restaurar-sin-cuentas.sh` | **falla provocada:** el volcado en un contenedor limpio sin las cuentas |
| `3-restaurar-con-cuentas.sh` | el contenedor limpio con las cuentas creadas antes: el volcado de texto con `psql` y el personalizado con `pg_restore` |
| `probar-permisos.sh`, `comun.sh` | las pruebas de cada cuenta (las mismas en la base de ayer y en la restaurada) y lo común a los guiones |

**Cómo se corre** (desde la raíz del repo). Primero el esquema, con el SDK; después cada guion en su propio contenedor de PostGIS. La base de ayer guarda sus datos en un volumen; el respaldo, en otro; los contenedores de la restauración no guardan nada.

```bash
# 0. el esquema: el script de las migraciones de EJ-N2.7 (la cadena de conexión tiene que estar puesta; nadie la abre)
docker run --rm -v "$PWD":/repo -w /repo/Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash -c 'dotnet tool restore \
    && dotnet build ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI \
    && dotnet ef migrations script --idempotent \
    --project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.Infrastructure \
    --startup-project ../EJ-N2.7-Esquema-Desde-Diccionario/src/EJ-N2.7.Tramos.WebAPI --no-build -o generado/esquema.sql'

# 1. la base de ayer y su volcado
cd Ejemplos/01-Clean/EJ-N2.12-Volcado-Y-Restauracion
docker run --rm --network none -e POSTGRES_PASSWORD=guias \
  -v guias-ej-n2-12-origen:/var/lib/postgresql -v guias-ej-n2-12-respaldo:/respaldo \
  -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 1-origen.sh

# la base se rompe: se borra su volumen; el respaldo queda en el otro
docker volume rm guias-ej-n2-12-origen

# 2. falla provocada y 3. restauración, cada una en un contenedor limpio
docker run --rm --network none -e POSTGRES_PASSWORD=guias --tmpfs /var/lib/postgresql \
  -v guias-ej-n2-12-respaldo:/respaldo:ro -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 2-restaurar-sin-cuentas.sh
docker run --rm --network none -e POSTGRES_PASSWORD=guias --tmpfs /var/lib/postgresql \
  -v guias-ej-n2-12-respaldo:/respaldo:ro -v "$PWD":/ej:ro -w /ej postgis/postgis:18-3.7 bash 3-restaurar-con-cuentas.sh

# al terminar
docker volume rm guias-ej-n2-12-respaldo
```

Los contenedores de PostGIS corren con el usuario de la imagen, no con `--user`: el servidor tiene que ser dueño de su carpeta de datos, y el volumen nuevo es de root. `generado/` (el script del esquema) no se versiona.

**Datos.** Los del conjunto de ejemplo del caso de estudio: zonas 1 y 2; rutas `RN9999`, `RN9998` y `RH0001`; tramos `RN99990020` y `RN99990030`. ILUSTRATIVOS, como las cuentas y sus claves.

**Lo que este ejemplo no muestra.** La geometría (EJ-N2.10): el esquema de EJ-N2.7 no tiene columnas de PostGIS. El respaldo programado, su retención y su copia fuera del servidor. La restauración «desde cero en otra computadora», con migrar y sembrar, es de EJ-N2.I (`../EJ-N2.I-Migrar-Sembrar-Levantar/`).

La salida de cada paso está en `SALIDA.md`.
