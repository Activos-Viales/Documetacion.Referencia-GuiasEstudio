# EJ-N2.10 · La línea del tramo en PostgreSQL con PostGIS

Ejemplo de T-N2.2.3, «Geometría persistida» (guía 1, U-N2.2). Pregunta: **¿qué hace falta para que la base guarde y mida la línea del tramo?**

## De dónde parte

Es una copia de EJ-N2.7 completo (las dos partes: el modelo, el proveedor de PostgreSQL y la migración `Inicial`), con los proyectos renombrados de `EJ-N2.7.` a `EJ-N2.10.`. La migración `Inicial` no se tocó. Lo que suma este ejemplo:

| Dónde | Qué |
| --- | --- |
| `Directory.Packages.props` (raíz del repo) | `NetTopologySuite` 2.6.0 |
| `src/…Domain/` | el paquete `NetTopologySuite` y `Tramo.Geometria`, una `LineString?` que la aplicación lee y no escribe |
| `tests/…Domain.Tests/ReferenciasDelDominioTests.cs` | la excepción declarada: el Domain usa `System.*` y `NetTopologySuite` |
| `src/…Infrastructure/` | el paquete `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite`; `UseNpgsql(…, npgsql => npgsql.UseNetTopologySuite())` en `AddInfrastructure`; `HasColumnType("geometry(LineString, 4326)")` en `TramoConfiguration` |
| `src/…Infrastructure/Persistence/Migrations/` | la migración `Geometria`, generada con `dotnet ef migrations add Geometria` |
| `tests/…Infrastructure.Tests/Migracion/GeometriaSinBaseTests.cs` | la columna y la extensión en el modelo, sin base; la falla sin `UseNetTopologySuite` |
| `tests/…Infrastructure.Tests/ConBase/GeometriaTests.cs` | contra PostGIS: el sistema de referencia en la imagen, la columna, la línea que carga QGIS, el largo en grados y en metros, lo que la columna rechaza y una sonda de permisos de la cuenta de la aplicación |

Las pruebas que vienen de EJ-N2.7 cambian sólo donde contaban una migración: ahora son dos, `Inicial` y `Geometria`.

## Los sistemas de referencia son ILUSTRATIVOS

La línea se guarda en **EPSG:4326** (longitud y latitud, en grados) y se mide en metros en **EPSG:5348** (POSGAR 2007 / Argentina faja 6). Los dos son ILUSTRATIVOS hasta que el organismo complete el dato. La línea, `LINESTRING(-58.4 -34.6, -58.35 -34.62)`, es la del tramo sintético del complemento de Entorno (EJ-N6.6): no es de ninguna ruta real. El nombre de la columna, `Geometria`, también es ILUSTRATIVO: el diccionario de datos v1 no trae la geometría.

## Cómo se corre

Desde la raíz del repo. Una base PostGIS sin puertos publicados, y el SDK en su red:

```bash
docker run -d --rm --name ej-n2-10-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

docker run --rm -it --network container:ej-n2-10-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.10-Geometria-Tramo \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  -e "ConnectionStrings__Tramos=Host=localhost;Port=5432;Database=tramos;Username=postgres;Password=guias" \
  -e "ConnectionStrings__TramosPruebas=Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias" \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash
```

Adentro:

```bash
dotnet build EJ-N2.10-Geometria-Tramo.slnx
dotnet test EJ-N2.10-Geometria-Tramo.slnx --filter "Category!=Base"   # sin base
dotnet tool restore
dotnet ef database update --project src/EJ-N2.10.Tramos.Infrastructure --startup-project src/EJ-N2.10.Tramos.WebAPI
dotnet test tests/EJ-N2.10.Tramos.Infrastructure.Tests --filter "Category=Base&FullyQualifiedName~GeometriaTests" \
  --logger "console;verbosity=detailed"
```

Al terminar: `docker stop ej-n2-10-pg`. El usuario y las claves son los de una base de prueba, ILUSTRATIVOS.

La salida de cada paso, con las fallas provocadas, está en `SALIDA.md`.
