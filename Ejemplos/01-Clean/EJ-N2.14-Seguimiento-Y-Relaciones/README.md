# EJ-N2.14 · Seguimiento de cambios y relaciones: un bacheo sobre un tramo

**Qué demuestra.** Alta, edición y baja de un bacheo sobre un tramo, contra PostgreSQL. Antes y después de cada `SaveChangesAsync` imprime el estado de cada entidad que el contexto sigue (Detached, Added, Unchanged, Modified, Deleted) y el SQL que EF Core manda a la base. Muestra también la relación tramo–bacheos (clave foránea en el bacheo, navegación al tramo), una consulta con `Include` y otra proyectada a un resumen, y cuatro fallas provocadas.

**Temas.** T-N2.7.1 y T-N2.7.2 (capítulo de la apertura de U-N2.7: los estados); T-N2.7.3 y T-N2.7.5 (capítulo del cierre de U-N2.7: la relación y la consulta). La herencia (T-N2.7.4) y el anexo de mapeos están en EJ-N2.15.

**Lo que hay.**
- `src/EJ-N2.14.Tramos.Domain.Bacheos/`: `Bacheo` y `EstadoDeBacheo`. Espacio de nombres `Tramos.Domain`; proyecto propio, porque la cadena no copia el `Domain` de EJ-N1.12 (como `Domain.Red` en EJ-N2.7). Sin paquetes.
- `src/EJ-N2.14.Tramos.Infrastructure.Seguimiento/Persistence/`: `SeguimientoDbContext`, que **hereda** el `TramosDbContext` de EJ-N2.7 y suma los bacheos, y `Configurations/BacheoConfiguration.cs`. Sólo `Microsoft.EntityFrameworkCore`.
- `src/EJ-N2.14.Seguimiento.Demo/Program.cs`: el recorrido. Es el único proyecto con el proveedor (`Npgsql.EntityFrameworkCore.PostgreSQL`).

**Parte de EJ-N1.12 y EJ-N2.7** (referencias de proyecto, sin copia): `Tramo` y `CodigoDeTramo` son los de `../EJ-N1.12-Entidad-Tramo/`; `Zona`, `Ruta`, `TramosDbContext` y sus configuraciones, los de `../EJ-N2.7-Esquema-Desde-Diccionario/`. `Tramo` no tiene lista de bacheos y la cadena no la agrega: la relación se mapea desde el bacheo (`HasOne(b => b.Tramo).WithMany()`). La forma con la lista en los dos lados (`HasMany(t => t.Bacheos).WithOne(b => b.Tramo)`) es la fila 1 de EJ-N2.15.

**Diccionario del ejemplo (ILUSTRATIVO, hasta el diccionario v1 del caso).** Bacheo: `Id` (Guid); `TramoId` (obligatorio, el tramo no se borra si tiene bacheos: `Restrict`); `ProgresivaKm` (9,3), dentro del tramo; `AreaM2` (7,2), mayor que cero; `Estado` (Detectado o Reparado).

**Datos.** Una zona, una ruta y un tramo (`RN99990020`, km 0 a 12,5), sembrados por el programa; la base se borra y se vuelve a crear en cada corrida con `EnsureCreated` (las migraciones son de U-N2.3).

**Precondiciones.** El SDK de `global.json` (10.0.403); las carpetas de EJ-N1.12 y EJ-N2.7 al lado; red para el primer restore; un PostgreSQL en `localhost:5432` (usuario `postgres`, clave `guias`), o la cadena de conexión en la variable `EJ_PG`. La corrida registrada usó `postgis/postgis:18-3.7`.

**Cómo se corre** (desde esta carpeta, con la base levantada):

```bash
dotnet run --project src/EJ-N2.14.Seguimiento.Demo
```

**Resultado esperado.** La salida completa, con los estados, el SQL y las cuatro fallas, está en `SALIDA.md`.
