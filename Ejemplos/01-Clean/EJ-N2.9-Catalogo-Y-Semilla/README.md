# EJ-N2.9 · Catálogo y semilla repetible

**Qué demuestra.** Una base nueva arranca siempre igual: el catálogo v1 del caso (superficie, estado del bacheo y tipos de activo) y una red mínima sintética (dos zonas, tres rutas y dos tramos) entran al modelo con `HasData`, y `dotnet ef` los escribe como operaciones de datos (`InsertData`) dentro de la migración `CatalogoYSemilla`. Viajan con cualquier vía de aplicación: `dotnet ef database update`, `MigrateAsync` o el script SQL. Aplicar dos veces no duplica nada, porque la migración ya aplicada no se vuelve a correr. Un valor fuera del catálogo lo rechaza la base, también si llega por fuera de la aplicación.

**Temas.** T-N2.4.1 (semilla dentro de la migración), T-N2.4.2 (catálogo cerrado con código estable) y T-N2.4.3 (datos iniciales de la red), del capítulo de U-N2.4.

**Es EJ-N2.7, completo, más el bacheo y el catálogo.** No es un paso de la cadena de código: es una copia de EJ-N2.7 (las dos partes) a la que se suma:

| Se suma | Dónde |
| --- | --- |
| `Bacheo` y `EstadoDeBacheo`, con sus pruebas, iguales a los de EJ-N2.14 | `src/EJ-N2.9.Tramos.Domain/`, `tests/EJ-N2.9.Tramos.Domain.Tests/BacheoTests.cs` |
| `BacheoConfiguration`, la de EJ-N2.14, más la clave foránea al catálogo de estado | `…/Persistence/Configurations/BacheoConfiguration.cs` |
| las tres tablas del catálogo y sus filas (`HasData`) | `…/Persistence/Catalogos/` |
| la red de ejemplo (`HasData`), llamada desde `OnModelCreating` | `…/Persistence/Semilla/RedDeEjemplo.cs`, `…/Persistence/TramosDbContext.cs` |
| la clave foránea de la superficie del tramo a su catálogo | `…/Persistence/Configurations/TramoConfiguration.cs` |
| las migraciones `Bacheos` y `CatalogoYSemilla`, generadas con `dotnet ef` y sin editar | `…/Persistence/Migrations/` |
| las pruebas de la semilla, sin base y con base | `tests/EJ-N2.9.Tramos.Infrastructure.Tests/Migracion/` y `ConBase/CatalogoYSemillaTests.cs` |

La migración `Inicial` es la de EJ-N2.7, sin tocar. Las pruebas que vienen de EJ-N2.7 cambian en lo que la semilla obliga: ya no cargan zonas ni rutas (chocarían con las sembradas), el alta usa `RN99980010` y cuentan tres migraciones.

**El catálogo y quién impide los demás valores.**
- El dominio sigue usando sus `enum` (`Superficie`, `EstadoDeBacheo`). Las tablas `Superficies` y `EstadosDeBacheo` salen de esos `enum`: el código es la clave y no cambia; el nombre y la descripción pueden cambiar.
- El estado del bacheo es la clave de una fila de `EstadosDeBacheo` (clave foránea): con 9, la base responde 23503.
- La superficie ya tenía la restricción `CK_Tramos_Superficie` desde `Inicial`, y queda; la clave foránea nueva le suma la tabla con los nombres. Con 9 responde la restricción (23514).
- `TiposDeActivo` tiene los seis tipos del caso; ninguna tabla lo referencia todavía.

**Datos.** Los del conjunto de ejemplo del caso de estudio, ILUSTRATIVOS y sintéticos: zonas 1 «Zona Norte» y 2 «Zona Sur»; rutas `RN9999`, `RN9998` y `RH0001`; tramos `RN99990020` (pavimentada, de 0 a 12,5 km) y `RN99990030` (no pavimentada, de 12,5 a 20 km). Los `Guid` de los tramos se fijan a mano. Los valores de los catálogos también son ILUSTRATIVOS: el organismo todavía no dio los suyos.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`; PostgreSQL con PostGIS (`postgis/postgis:18-3.7`) para lo que pide base; red para el primer restore. Paquetes: los de `Directory.Packages.props`, en la raíz del repo; la herramienta `dotnet-ef` 10.0.12, del manifiesto `.config/dotnet-tools.json` de la raíz. Las cadenas de conexión van en variables de entorno: `ConnectionStrings__Tramos` (la aplicación y `dotnet ef`) y `ConnectionStrings__TramosPruebas` (las pruebas, que borran esa base).

**Cómo se corre** (desde esta carpeta; los contenedores, en `SALIDA.md`):

```bash
# lo que no pide base
dotnet test EJ-N2.9-Catalogo-Y-Semilla.slnx --filter "Category!=Base"

# leer la migración de la semilla, aplicarla dos veces y correr todo
dotnet tool restore
dotnet ef migrations script Bacheos CatalogoYSemilla --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI
dotnet ef database update --project src/EJ-N2.9.Tramos.Infrastructure --startup-project src/EJ-N2.9.Tramos.WebAPI
dotnet test EJ-N2.9-Catalogo-Y-Semilla.slnx
```

**Resultado esperado.** Sin base, 70 pruebas en verde: 45 en `Domain`, 8 en `Application`, 15 en `Infrastructure` y 2 en `WebAPI`. Con base, 81: las 11 de la categoría `Base` se suman a `Infrastructure`. La segunda actualización responde «No migrations were applied. The database is already up to date.» Las órdenes, el SQL, las fallas provocadas (estado 9, cambio del código de un valor en uso) y el script aplicado dos veces con `psql`, en `SALIDA.md`.

**Límites.**
- `HasData` exige fijar la clave aunque la base pudiera generarla, y sirve para datos que sólo cambian con una migración.
- Cambiar el código de un valor borra su fila e inserta otra: las filas que lo usaban no cambian, y la clave foránea frena la migración (`SALIDA.md`, paso 10).
- La semilla no reemplaza los datos de prueba: las pruebas cargan los suyos y no pueden volver a insertar los sembrados.
- La primera red real sale de la exportación del organismo, cuyo formato no se conoce todavía (SIN VERIFICAR); aquí, sintética.
- No usa `UseSeeding` ni `UseAsyncSeeding`: según la documentación de EF Core, el script SQL no los corre (no se midió aquí).
