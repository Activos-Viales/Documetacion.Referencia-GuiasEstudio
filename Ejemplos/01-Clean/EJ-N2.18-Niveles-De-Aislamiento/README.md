# EJ-N2.18 · Niveles de aislamiento: qué ve una transacción de lo que escribe otra

**Qué demuestra.** Dos sesiones, A y B, contra el mismo PostgreSQL. Cada sesión es un `DbContext` con su propia conexión, y cada transacción se abre con `BeginTransactionAsync(IsolationLevel)`, la forma en que EF Core pide un nivel. El programa alterna los pasos de A y B en un orden fijo, escrito en el código, sin hilos ni esperas, así que cada corrida da lo mismo. Además, dentro de cada transacción le pregunta a la base con qué nivel quedó (`current_setting('transaction_isolation')`).

**Tema.** T-N2.9.4 (niveles de aislamiento), del capítulo de U-N2.9.

**Los casos.**

| Caso | Qué hace | Qué se ve |
| --- | --- | --- |
| `lectura-rc` | A abre una transacción `ReadCommitted` y lee el estado del tramo. B lo cambia y confirma. A vuelve a leer | **lectura no repetible:** la segunda lectura de A ve el cambio de B |
| `lectura-rr` | Lo mismo, con `RepeatableRead` | A lee lo mismo las dos veces |
| `cupo-rc` | A y B leen cuánto bacheo tiene el tramo (4 m²), ven que sus 4 m² entran en el cupo de 10 m², y cada una registra los suyos y confirma | las dos confirman: quedan 12 m², más que el cupo |
| `cupo-rr` | Lo mismo, con `RepeatableRead` | lo mismo: 12 m² |
| `cupo-ser` | Lo mismo, con `Serializable` | la base rechaza la confirmación de B con **SQLSTATE 40001**. B vuelve a empezar, lee 8 m² y no registra: quedan 8 m² |

En los casos de cupo, ninguna sesión escribe la fila que lee la otra, así que no hay un bloqueo de fila que las ordene. Sólo `Serializable` detecta que el resultado no coincide con ningún orden en que las dos hubieran corrido una después de la otra. El cupo de 10 m² por jornada es una regla ILUSTRATIVA, propia del ejemplo.

**Las piezas.** Un solo proyecto de consola, `src/EJ-N2.18.Aislamiento/`:
- `Modelo.cs`: el tramo (código y estado), el bacheo (tramo y área) y el contexto. El contexto lleva el nombre de la sesión y muestra en la consola los eventos de transacción de EF («Began transaction with isolation level …») y las órdenes que fallan.
- `Casos.cs`: la siembra, los dos casos de lectura y los de cupo, y el reintento de B ante el 40001.
- `Program.cs`: la versión de la base, su nivel por defecto y la lista de casos.

**Una trampa de EF Core.** Las lecturas de A van con `AsNoTracking()`, pero aquí no cambia nada: son proyecciones a `string` (`.Select(t => t.Estado)`), y una proyección sin entidades no se sigue. La trampa está en leer el `Tramo` entero con seguimiento: la segunda consulta le devolvería el mismo objeto que el contexto ya sigue, con los valores de la primera lectura, y no mostraría lo que hace la base. Ni la lectura sin `AsNoTracking()` ni la del `Tramo` entero se corrieron: SIN VERIFICAR.

**Datos.** Un tramo `RN99990020` en estado «Regular», con un bacheo de 4 m². Son ILUSTRATIVOS. Antes de cada caso se vacían las dos tablas y se vuelven a sembrar.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Los paquetes son los de la raíz del repo: EF Core, EF Core relacional y el proveedor de PostgreSQL. Hace falta un PostgreSQL con una base vacía; la corrida registrada usó `postgis/postgis:18-3.7`. La conexión se lee de `ConnectionStrings__Aislamiento`.

**Cómo se corre** (desde esta carpeta):

```bash
export ConnectionStrings__Aislamiento="Host=localhost;Port=5432;Database=aislamiento;Username=postgres;Password=guias"
dotnet run --project src/EJ-N2.18.Aislamiento              # todos los casos
dotnet run --project src/EJ-N2.18.Aislamiento -- cupo-ser  # sólo los que se nombran
```

El programa crea sus dos tablas si no existen, y en cada caso borra sus filas. No lo corras contra una base que tenga datos. Cómo levantar la base y el SDK en contenedores está en `SALIDA.md`.

**Fuentes.**
- PostgreSQL 18, [*13.2. Transaction Isolation*](https://www.postgresql.org/docs/18/transaction-iso.html): los niveles, la tabla 13.1 y el fallo de serialización (SQLSTATE 40001).
- EF Core, [*Transactions*](https://learn.microsoft.com/en-us/ef/core/saving/transactions) y [`RelationalDatabaseFacadeExtensions.BeginTransactionAsync`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.begintransactionasync?view=efcore-10.0), la sobrecarga que recibe un `IsolationLevel`.
