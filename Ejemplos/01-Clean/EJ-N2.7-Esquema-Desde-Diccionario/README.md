# EJ-N2.7 · Zona, ruta y tramo desde el diccionario, hasta PostgreSQL

El ejemplo tiene dos partes, en la misma carpeta. La **primera** declara el modelo y su configuración, sin base. La **segunda** suma el proveedor de PostgreSQL, genera la primera migración con su instantánea, la aplica con la actualización local sobre una base vacía en PostGIS y lee sin seguimiento las rutas de una zona.

**Qué demuestra.**
- **Primera parte.** Cómo las tres entidades del diccionario (zona, ruta y tramo) pasan a un modelo de EF Core con sus claves, sus relaciones (ruta → zona, tramo → ruta) y sus restricciones (obligatorio, largo, único), **declaradas afuera de la entidad**, en Infrastructure, con una clase `IEntityTypeConfiguration<T>` por entidad. El adaptador `TramoRepository` implementa el puerto `ITramoRepository` de EJ-N1.12 sobre EF Core. `Tramos.Domain.dll` es el mismo archivo, byte por byte, antes y después de sumar EF Core (huella SHA-256).
- **Segunda parte.** Para que el mismo modelo se guarde en PostgreSQL cambia un paquete y una línea: `Npgsql.EntityFrameworkCore.PostgreSQL` en Infrastructure y `UseNpgsql` en `DependencyInjection.cs`. Domain y Application no tienen paquetes y no cambian. La base se entera del modelo por una migración, que se lee antes de aplicarla (`dotnet ef migrations script`) y se aplica con `dotnet ef database update`; el programa no migra al arrancar. Contra la base vacía sin migrar, el programa falla. Después: el alta de un tramo con el caso de uso de EJ-N1.13, sin cambios; la lectura sin seguimiento, con un cambio que no se guarda, y la restricción de catálogo, que la base hace cumplir también para una fila que no pasa por `Tramo.Crear`.

**Temas.** Primera parte: T-N2.1.4, T-N2.1.1 y T-N2.1.2 (capítulo de U-N2.1). Segunda parte: T-N2.2.1 (el proveedor, capítulo de U-N2.2); T-N2.1.5 (la lectura sin seguimiento: el código, en el capítulo de la continuación de U-N2.1; su salida, en el de U-N2.3); T-N2.3.1 (migración, instantánea y actualización local, capítulo de U-N2.3). La compuerta de cambios pendientes de T-N2.3.3 aparece una vez, sin desarrollar (es complementaria; su ejemplo es EJ-N2.13).

**Lo que hay.**
- `src/EJ-N2.7.Tramos.Domain.Red/`: `Zona` y `Ruta` (con `CambiarNombre`, de la segunda parte). Espacio de nombres `Tramos.Domain`, el mismo del tramo; va en un proyecto propio porque la cadena no copia el `Domain` de EJ-N1.12. No referencia ningún paquete.
- `src/EJ-N2.7.Tramos.Infrastructure/`:
  - `Persistence/TramosDbContext.cs`, `Configurations/` (Zona, Ruta, Tramo; el tramo, con la restricción de catálogo `CK_Tramos_Superficie`) y `Repositories/TramoRepository.cs`;
  - `Persistence/Consultas/ConsultaDeRutas.cs`: las rutas de una zona, con `AsNoTracking` (T-N2.1.5);
  - `DependencyInjection.cs`: `AddInfrastructure`, con `UseNpgsql`, el repositorio y la consulta;
  - `Persistence/Migrations/`: la migración `20261209040558_Inicial` (`.cs` y `.Designer.cs`) y la instantánea `TramosDbContextModelSnapshot.cs`, generadas por `dotnet ef` y sin editar.
  - Paquetes: `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL` y `Microsoft.EntityFrameworkCore.Relational` (esta última sólo para fijar su versión: ver el comentario del `.csproj`).
- `src/EJ-N2.7.Tramos.Demo/`: el programa que arranca todo como lo hará la API (`Host.CreateApplicationBuilder`, `AddInfrastructure` y el caso de uso de EJ-N1.13) y el **proyecto de inicio** de `dotnet ef`. Tres modos: `crear-base-vacia`, `esquema` y `recorrido`. `SqlEnConsola.cs` imprime el SQL que manda EF Core. Paquete: `Microsoft.EntityFrameworkCore.Design` (lo pide `dotnet ef`).
- `tests/EJ-N2.7.Tramos.Infrastructure.Tests/`: las nueve pruebas NUnit de la primera parte, que arman el modelo en memoria y lo leen.
- `.config/dotnet-tools.json`: la herramienta `dotnet-ef` 10.0.12, local.
- `Directory.Packages.props`: importa el de la raíz y suma sólo `Microsoft.EntityFrameworkCore.Relational` 10.0.12, que la raíz no fija.

**Parte de EJ-N1.12 y EJ-N1.13.** `Tramo`, `CodigoDeTramo`, `Superficie` e `ITramoRepository` son los de `../EJ-N1.12-Entidad-Tramo/`; `AltaDeTramoHandler`, el de `../EJ-N1.13-Alta-De-Tramo/` (referencias de proyecto, sin copia). `TramoRepository` ocupa el lugar del `FakeTramoRepository` de las pruebas de EJ-N1.13.

**Diccionario del ejemplo (ILUSTRATIVO, hasta el diccionario v1 del caso).**

| Entidad | Clave | Campos y restricciones | Relación |
| --- | --- | --- | --- |
| Zona | `Id` (entero, lo da el organismo) | `Nombre`: obligatorio, hasta 60, único | — |
| Ruta | `Codigo` (6: RN, RH o RI y cuatro dígitos) | `Nombre`: obligatorio, hasta 100 | pertenece a una zona (`ZonaId`, obligatoria) |
| Tramo | `Id` (Guid) | `Codigo`: 10, único, puede faltar (tramo incompleto); `Superficie` obligatoria, del catálogo (1 Pavimentada, 2 No pavimentada); progresivas en km (9,3) | pertenece a una ruta (`RutaCodigo`, en la sombra; puede faltar) |

**Datos.** Primera parte: ninguno. Segunda parte: el programa siembra dos zonas y tres rutas (ILUSTRATIVO; la semilla dentro de la migración es de U-N2.4) y da de alta el tramo `RN99990020` (km 0 a 12,5).

**Precondiciones.** El SDK de `global.json` (10.0.403); las carpetas de EJ-N1.12 y EJ-N1.13 al lado; red para el primer restore y para `dotnet tool restore`. Para la segunda parte, un PostgreSQL (la corrida usó `postgis/postgis:18-3.7`) y la cadena de conexión en la variable `ConnectionStrings__Tramos`: el repositorio no guarda ninguna.

**Cómo se corre** (desde esta carpeta):

```bash
# Primera parte: el modelo, sin base
dotnet test EJ-N2.7-Esquema-Desde-Diccionario.slnx --logger "console;verbosity=detailed"

# Segunda parte: con la base levantada
export ConnectionStrings__Tramos="Host=localhost;Port=5432;Database=ej_n2_7;Username=<usuario>;Password=<clave>"
dotnet tool restore
EF="dotnet ef --project src/EJ-N2.7.Tramos.Infrastructure --startup-project src/EJ-N2.7.Tramos.Demo"
$EF migrations script                                   # leer antes de aplicar
dotnet run --project src/EJ-N2.7.Tramos.Demo -- crear-base-vacia
$EF database update                                     # la actualización local
dotnet run --project src/EJ-N2.7.Tramos.Demo -- esquema
dotnet run --project src/EJ-N2.7.Tramos.Demo -- recorrido
```

La migración ya está generada. Se generó con `$EF migrations add Inicial --output-dir Persistence/Migrations`.

**Resultado esperado.** Primera parte: 9 pruebas en verde y la descripción del modelo (`ToDebugString`). Segunda parte: el esquema de la migración en la base, el alta, la lectura sin seguimiento y las dos fallas. Todo, con la salida completa y la huella, en `SALIDA.md`.
