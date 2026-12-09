# EJ-N2.14 · Seguimiento de cambios y relaciones: un bacheo sobre un tramo

**Qué demuestra.** Alta, edición y baja de un bacheo sobre un tramo, contra PostgreSQL. Antes y después de cada `SaveChangesAsync`, las pruebas imprimen el estado de cada entidad que el contexto sigue (Detached, Added, Unchanged, Modified, Deleted) y el SQL que EF Core manda a la base, y lo comprueban. Muestran también la relación tramo–bacheos (la clave foránea en el bacheo y la navegación al tramo), una consulta con `Include`, otra proyectada a un resumen y cuatro fallas provocadas.

**Temas.** T-N2.7.1 y T-N2.7.2 (el capítulo de la apertura de U-N2.7: la vida del contexto y los estados); T-N2.7.3 y T-N2.7.5 (el capítulo del cierre de U-N2.7: la relación y la consulta). La herencia (T-N2.7.4) y el anexo de mapeos están en EJ-N2.15.

**Es EJ-N2.7, primera parte, más la relación.** Esta carpeta es la solución completa en este paso: una copia de EJ-N2.7 (el modelo de zona, ruta y tramo, sin proveedor) a la que se suma:

| Se suma | Dónde |
| --- | --- |
| `Bacheo` y `EstadoDeBacheo`, con sus reglas en `Crear`, `CorregirArea` y `MarcarReparado` | `src/EJ-N2.14.Tramos.Domain/` |
| la configuración del bacheo, con la relación al tramo (`BacheoConfiguration`) | `src/EJ-N2.14.Tramos.Infrastructure/Persistence/Configurations/` |
| `Bacheos` en el contexto (`TramosDbContext`) | `src/EJ-N2.14.Tramos.Infrastructure/Persistence/` |
| las pruebas del bacheo | `tests/EJ-N2.14.Tramos.Domain.Tests/BacheoTests.cs` |
| la relación en el modelo sin base | `tests/EJ-N2.14.Tramos.Infrastructure.Tests/ModeloSinBaseTests.cs` |
| las pruebas con base (estados, SQL y fallas) y las de la vida del contexto | `tests/EJ-N2.14.Tramos.Infrastructure.Tests/Seguimiento/` |
| el proveedor de PostgreSQL, sólo en las pruebas de Infrastructure | `tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj` |

Lo demás no cambia: zona, ruta, tramo, el alta y la WebAPI son los de EJ-N2.7. Infrastructure sigue sin proveedor: lo elige quien arma las opciones del contexto, y en este paso son las pruebas.

**La relación.** El bacheo guarda `TramoId` y navega a su `Tramo`. El tramo no tiene lista de bacheos, y este paso no se la agrega: la relación se mapea desde el bacheo (`HasOne(b => b.Tramo).WithMany()`). Un tramo con bacheos no se borra (`Restrict`). La forma con la lista en los dos lados (`HasMany(t => t.Bacheos).WithOne(b => b.Tramo)`) es la fila 1 de EJ-N2.15.

**Lo que dice el diccionario y dónde queda.** Bacheo (diccionario de datos v1 del caso): identificador que genera el sistema; tramo obligatorio, que tiene que existir; progresiva en km, con precisión 9,3, entre el origen y el destino del tramo, ambos incluidos; área en m², con precisión 7,2, mayor que cero al crear y al corregir; estado del catálogo (`Detectado` o `Reparado`, valores ILUSTRATIVOS), que nace detectado, y uno reparado no se marca reparado otra vez. La base no restringe los valores del estado.

**Datos.** Los del conjunto de ejemplo del caso de estudio: la zona 1 «Zona Norte», la ruta `RN9999` y el tramo `RN99990020`, de 0 a 12,5 km; el bacheo, en el km 3,25, de 1,80 m². ILUSTRATIVOS. Cada prueba con base borra la base y la vuelve a crear con `EnsureCreated`: las migraciones llegan después.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo. Para las pruebas con base, un PostgreSQL (la corrida registrada usó `postgis/postgis:18-3.7`) y su conexión en la variable `ConnectionStrings__TramosPruebas`, que es sólo de las pruebas. **Esas pruebas borran la base que nombra la variable.** Sin la variable, quedan ignoradas.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet test EJ-N2.14-Seguimiento-Y-Relaciones.slnx --filter "Category!=Base"   # sin base

export ConnectionStrings__TramosPruebas="Host=localhost;Port=5432;Database=tramos_pruebas;Username=postgres;Password=guias"
dotnet test tests/EJ-N2.14.Tramos.Infrastructure.Tests/EJ-N2.14.Tramos.Infrastructure.Tests.csproj \
  --filter "Category=Base" --logger "console;verbosity=detailed"            # con base, con la salida de cada prueba
```

Cómo levantar la base y el SDK en contenedores está en `SALIDA.md`.

**Resultado esperado.** Sin base, 55 pruebas en verde: 33 en `Domain`, 6 en `Application`, 14 en `Infrastructure` y 2 en `WebAPI`. Con base, 63: las 8 de `Seguimiento/SeguimientoConBaseTests.cs` se suman a las de `Infrastructure`. Los estados, el SQL y las fallas están en `SALIDA.md`.
