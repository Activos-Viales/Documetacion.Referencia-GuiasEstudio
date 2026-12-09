# EJ-N2.7 · Zona, ruta y tramo desde el diccionario: el modelo, y después la base

Esta carpeta es la solución completa en el paso de U-N2.3: las dos partes juntas. La primera parte se lee como el paso de U-N2.1; la segunda dice qué se le sumó.

## Primera parte: el modelo, sin base

**Qué demuestra.** Las tres entidades del diccionario de datos del caso (zona, ruta y tramo) modeladas en `Domain` y configuradas con EF Core en `Infrastructure`, sin que `Domain` se entere: no referencia EF Core y no se vuelve a compilar. El modelo se lee y se prueba sin base. Si el mapeo se escribe dentro de la entidad, con un atributo de EF Core, `Domain` no compila.

**Temas.** T-N2.1.4, T-N2.1.1 y T-N2.1.2 (capítulo de U-N2.1); T-N2.1.3 y T-N2.1.5, el código de la confirmación y de la lectura sin seguimiento. La segunda parte (el proveedor de PostgreSQL, la primera migración y la base) es de U-N2.3.

**Es EJ-N1.13 más el modelo.** Esta carpeta es la solución completa en este paso: una copia de EJ-N1.13 a la que se suma:

| Se suma | Dónde |
| --- | --- |
| `Zona` y `Ruta`, con sus reglas en `Crear` | `src/EJ-N2.7.Tramos.Domain/` |
| el paquete `Microsoft.EntityFrameworkCore`, sin proveedor | `src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj` |
| `TramosDbContext` y una configuración por entidad (`ZonaConfiguration`, `RutaConfiguration`, `TramoConfiguration`) | `src/EJ-N2.7.Tramos.Infrastructure/Persistence/` |
| los adaptadores de los puertos: `TramoRepository`, `ConsultaDeRutas` y `UnidadDeTrabajo` | `src/EJ-N2.7.Tramos.Infrastructure/Persistence/` |
| las pruebas de la zona y de la ruta | `tests/EJ-N2.7.Tramos.Domain.Tests/ZonaYRutaTests.cs` |
| las pruebas del modelo sin base | `tests/EJ-N2.7.Tramos.Infrastructure.Tests/ModeloSinBaseTests.cs` |

En la primera parte, lo demás no cambia: el tramo, el alta y la WebAPI son los de EJ-N1.13.

**Lo que dice el diccionario y dónde queda.** Zona: número dado por el organismo (la base no lo genera) y nombre obligatorio, de hasta 60 caracteres y único. Ruta: código de 6 caracteres como clave, nombre de hasta 100 y la zona a la que pertenece; una zona con rutas no se borra. Tramo: código de 10 caracteres, único y que puede faltar (tramo incompleto); progresivas con precisión 9,3; la ruta del tramo es una clave foránea que la clase no tiene (una propiedad en la sombra) y que completa el adaptador.

**Quién confirma.** `TramoRepository` prepara y no confirma; `UnidadDeTrabajo` confirma con `SaveChangesAsync`, y la llama el caso de uso del alta, una sola vez.

**Datos.** Los del conjunto de ejemplo del caso de estudio: zonas 1 «Zona Norte» y 2 «Zona Sur»; rutas `RN9999`, `RN9998` y `RH0001`. ILUSTRATIVOS.

## Segunda parte: el proveedor de PostgreSQL y la primera migración

**Qué demuestra.** El mismo modelo, guardado en PostgreSQL. Cambian un paquete y una línea: el proveedor `Npgsql.EntityFrameworkCore.PostgreSQL` en Infrastructure y `UseNpgsql` en `AddInfrastructure`; Domain y Application no cambian. La primera migración y su instantánea se generan con la herramienta local `dotnet ef`, se leen como SQL antes de aplicarlas y se aplican con `dotnet ef database update` sobre una base vacía. Las pruebas con base muestran la lectura sin seguimiento de las rutas de una zona, el alta con los adaptadores reales y tres fallas: sin migrar, la base responde 42P01; un cambio sobre una ruta leída sin seguimiento no se guarda (0 filas); una superficie fuera del catálogo, escrita por SQL, la rechaza la base con 23514.

**Temas.** T-N2.2.1 (el proveedor, capítulo de U-N2.2) y T-N2.3.1 (migración, instantánea y actualización local, capítulo de U-N2.3); la salida de la lectura sin seguimiento de T-N2.1.5.

**Se suma a la primera parte:**

| Se suma | Dónde |
| --- | --- |
| `Npgsql.EntityFrameworkCore.PostgreSQL` y `Microsoft.EntityFrameworkCore.Relational`, directo | `src/EJ-N2.7.Tramos.Infrastructure/EJ-N2.7.Tramos.Infrastructure.csproj` |
| `AddInfrastructure`: el contexto con `UseNpgsql` y los tres adaptadores | `src/EJ-N2.7.Tramos.Infrastructure/DependencyInjection.cs` |
| la restricción de catálogo de la superficie (`CK_Tramos_Superficie`) | `…/Persistence/Configurations/TramoConfiguration.cs` |
| la migración `Inicial` y la instantánea, generadas con `dotnet ef` y sin editar | `…/Persistence/Migrations/` |
| la WebAPI como proyecto de inicio: llama a `AddInfrastructure` con la cadena `Tramos`, y lleva `Microsoft.EntityFrameworkCore.Design` | `src/EJ-N2.7.Tramos.WebAPI/` |
| `Ruta.CambiarNombre`, para mostrar qué pasa con un cambio sobre lo leído sin seguimiento | `src/EJ-N2.7.Tramos.Domain/Ruta.cs` y `ZonaYRutaTests.cs` |
| las pruebas de la migración sin base y las pruebas con base (categoría `Base`) | `tests/EJ-N2.7.Tramos.Infrastructure.Tests/Migracion/` y `ConBase/` |

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo; la herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz (`dotnet tool restore`). Para la segunda parte, una base PostgreSQL: `postgis/postgis:18-3.7`. Dos variables de entorno, nunca en el repositorio: `ConnectionStrings__Tramos`, la de la aplicación y de `dotnet ef`, y `ConnectionStrings__TramosPruebas`, la de las pruebas, que borran y vuelven a crear su base.

**Cómo se corre** (desde esta carpeta):

```bash
# primera parte y todo lo que no pide base
dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --filter "Category!=Base"

# segunda parte: leer la migración, aplicarla y correr las pruebas con base
dotnet tool restore
dotnet ef migrations script --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.WebAPI
dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx
```

**Resultado esperado.** Sin base, 60 pruebas en verde: 36 en `Domain`, 8 en `Application`, 14 en `Infrastructure` y 2 en `WebAPI`. Con base, 67: las 7 de la categoría `Base` se suman a `Infrastructure`. Sin la variable de las pruebas, esas 7 quedan ignoradas, no fallan. Las órdenes, el SQL de la migración y la salida de cada prueba están en `SALIDA.md`.
