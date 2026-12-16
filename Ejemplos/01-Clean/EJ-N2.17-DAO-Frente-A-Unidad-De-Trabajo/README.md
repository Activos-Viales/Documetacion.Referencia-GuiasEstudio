# EJ-N2.17 · Un DAO que propaga la transacción, frente a la unidad de trabajo de EF Core

**Qué demuestra.** La misma alta de dos tablas, escrita de varias formas, con un fallo provocado en la segunda escritura, y lo que queda en la base después de cada una. El alta registra un bacheo en un tramo **incompleto** (sin código, como los que llegan desde QGIS) y, en el mismo acto, completa el tramo: le pone su código y, con él, su ruta. Son dos escrituras: el `INSERT` del bacheo y el `UPDATE` del tramo. El fallo lo provoca la base: el código que se le pone al tramo ya lo tiene otro tramo, y el índice único `IX_Tramos_Codigo` rechaza el `UPDATE` (23505).

**Temas.** T-N2.9.1 (el DAO tradicional), T-N2.9.2 (la transacción propagada) y T-N2.9.3 (tres lugares para la atomicidad), del capítulo de U-N2.9. Y T-N2.7.6 (SQL propio desde EF Core: consultas, funciones y procedimientos), de U-N2.7: las variantes D-EF a P-OUT.

**Las variantes.** Cada una corre dos casos sobre los mismos datos de partida: con un código libre (`RN99990030`) y con uno repetido (`RN99990020`).

| Letra | Qué hace | Dónde |
| --- | --- | --- |
| A | DAO sin transacción: cada método abre su conexión, y la base confirma cada orden apenas termina | `Application/AltasConDao.cs`, `SinTransaccionAsync` |
| B | DAO con la transacción propagada: el servicio abre la conexión y la transacción, se las pasa a cada DAO y confirma una vez | `ConTransaccionPropagadaAsync` |
| C | EF Core: el contexto sigue los dos cambios y los escribe con un solo `SaveChangesAsync` | `Application/AltasConEf.cs`, `UnaVezAsync` |
| B-1 | El servicio abre la transacción, pero a los DAO les pasa la conexión sin la transacción (`null`) | `OlvidaLaTransaccionAsync` |
| B-2 | El servicio abre la transacción, pero el DAO del bacheo se llama con la firma sin transacción, que abre su propia conexión | `OlvidaLaConexionAsync` |
| C-1 | EF Core con dos `SaveChangesAsync`, uno por escritura | `DosVecesAsync` |
| D | El acto en la base: un procedimiento de PostgreSQL que valida, bloquea la fila del tramo, escribe las dos tablas y asienta, llamado con un solo `CALL` | `Base/esquema.sql`, `EnLaBaseAsync` |

**SQL propio desde EF Core (T-N2.7.6).** D-EF y D-EF-1 son altas, con los dos casos de arriba; las otras cinco son lecturas, con un caso: el tramo incompleto con dos bacheos (km 13, 0,90 m², y km 15, 1,80 m²). Todas en `Application/SqlPropioConEf.cs`, y cada una termina en una o más comprobaciones («Comprobación: bien» o «EN ROJO»; con una en rojo, el programa sale con 1).

| Letra | Qué hace | Método |
| --- | --- | --- |
| D-EF | `BeginTransactionAsync`; un bacheo en el km 13 con `Add` y `SaveChangesAsync`; el `CALL` de D con `ExecuteSqlAsync` y texto interpolado; `CommitAsync` | `CallEnUnaTransaccionAsync` |
| D-EF-1 | El control: lo mismo sin la transacción | `CallSinTransaccionAsync` |
| INY | El código `x' OR '1'='1` por `FromSql` interpolado y por `FromSqlRaw` con el texto armado con `+` (la falla provocada) | `InyeccionAsync` |
| Q | `SqlQuery<decimal>` sobre la función escalar `area_bacheada_m2`, con la columna `Value` | `EscalarConSqlQueryAsync` |
| F-1 | `FromSql` sobre la función tabular `bacheos_de_tramo`, con la entidad sin clave `BacheoDeTramo` y un `Where` que EF compone encima | `TabularConFromSqlAsync` |
| F-2 | `area_bacheada_m2` mapeada con `HasDbFunction`, dentro de un `Select` | `EscalarConHasDbFunctionAsync` |
| P-OUT | El procedimiento `contar_bacheos_de_tramo` con un parámetro `INOUT`, en orden fijo: (1) la fila que devuelve el `CALL`, con `SqlQuery`; (2) si no corre, un `NpgsqlParameter` `InputOutput` en `ExecuteSqlRaw` | `ParametroInOutAsync` |

A, B y C son las tres del temario. B-1, B-2 y C-1 responden las preguntas guía del capítulo («¿quién confirma si el servicio olvida pasar la transacción?»). D es la tercera fila de T-N2.9.3, en una forma de PostgreSQL ILUSTRATIVA: no es una recomendación, porque la guía enseña EF Core.

**Las piezas.** Un solo proyecto de consola, con una carpeta por capa:
- `Domain/`: el tramo y el bacheo, reducidos a lo que el contraste necesita. El tramo suma `Completar`, que es el cambio de estado (de incompleto a completo), y `DesdeLaBase`, que usa el DAO para materializar una fila.
- `Infrastructure/Dao/`: un DAO por tabla, con el SQL escrito a mano sobre Npgsql. Cada operación tiene dos firmas: sin transacción, y con la conexión y la transacción de quien llama.
- `Infrastructure/Ef/`: el contexto de EF Core sobre las mismas tablas. Registra en la consola cada orden SQL y cada transacción que abre, confirma o deshace. Suma la entidad sin clave `BacheoDeTramo` (las filas de la función tabular, sin tabla) y la función escalar mapeada con `HasDbFunction`.
- `Application/`: los servicios del alta, uno por variante.
- `Base/`: el esquema (las cuatro tablas del caso como las deja la cadena, escritas a mano, el procedimiento de D, y para T-N2.7.6 dos funciones y un procedimiento chico con `INOUT`, ILUSTRATIVOS), la siembra de cada caso y la captura de la base.

**Datos.** Los del conjunto de ejemplo del caso de estudio (zona 1, ruta `RN9999`, tramo `RN99990020` de 0 a 12,5 km) más un tramo sin código de 12,5 a 20 km. El bacheo va en el km 15, con 1,80 m². ILUSTRATIVOS. Antes de cada caso se vacían las tablas y se vuelven a sembrar.

**Precondiciones.** El SDK de `global.json` (10.0.403), o Docker con la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403`, y red para el primer restore. Paquetes: los de la raíz del repo (EF Core, EF Core relacional y el proveedor de PostgreSQL; Npgsql llega con el proveedor). Un PostgreSQL con una base vacía: la corrida registrada usó `postgis/postgis:18-3.7`. La conexión se lee de `ConnectionStrings__Contraste`.

**Cómo se corre** (desde esta carpeta):

```bash
export ConnectionStrings__Contraste="Host=localhost;Port=5432;Database=contraste;Username=postgres;Password=guias"
dotnet run --project src/EJ-N2.17.Contraste            # todas las variantes
dotnet run --project src/EJ-N2.17.Contraste -- A B C   # sólo las que se nombran
dotnet run --project src/EJ-N2.17.Contraste -- D-EF D-EF-1 INY Q F-1 F-2 P-OUT   # SQL propio desde EF
```

El programa borra y vuelve a crear sus cuatro tablas: no lo corras contra una base que tenga datos. Cómo levantar la base y el SDK en contenedores está en `SALIDA.md`.

**Resultado (medido en `SALIDA.md`).** Con el código libre, las siete variantes escriben las dos tablas. Con el código repetido:
- **quedan a medias** A, B-2 y C-1: el bacheo está en la base y el tramo sigue incompleto;
- **no queda nada** en B, C, B-1 y D.

En C, EF manda las dos escrituras en un solo lote, dentro de una transacción que abre él mismo. En B-1, con Npgsql, las órdenes que van por la conexión del servicio corren dentro de su transacción aunque no se la pasen: el olvido que deja el alta a medias es el de B-2, una conexión distinta.

**SQL propio desde EF (medido en `SALIDA.md`).** D-EF no deja nada con el código repetido: la transacción abierta antes alcanza al `CALL`. Pero el contexto sigue dando por guardado el bacheo del km 13 que la base deshizo, hasta `ChangeTracker.Clear`; y el tramo que sigue no ve el código que le puso el `CALL` hasta `ReloadAsync`. D-EF-1 deja ese bacheo a medias. En INY, el texto interpolado viaja como parámetro (`@p0`, 0 filas) y el armado con `+` devuelve todos los tramos. En P-OUT corrió la forma (1); la (2) queda SIN VERIFICAR.

**Decisiones de este ejemplo.**
1. **El cambio de estado del tramo es completarlo.** El diccionario de datos v1 no le da al tramo un campo de estado; el único estado que nombra es «incompleto» (sin código, llegado desde QGIS). Completarlo es la segunda escritura, y su fallo lo da una regla del diccionario: el código no se repite y la base lo hace cumplir con su índice único.
2. **El alta no pregunta si el código está repetido,** a propósito, para que el fallo llegue a la base. En la cadena, esa pregunta la hace el caso de uso antes de escribir.
3. **Un solo proyecto, con una carpeta por capa, y clases propias reducidas.** El ejemplo no copia la cadena: le alcanza con el tramo y el bacheo, y con las cuatro tablas que la cadena crea con sus migraciones (`Inicial` y `Bacheos`), escritas a mano en `Base/esquema.sql`.
4. **El servicio usa el contexto de EF directo,** sin `IUnidadDeTrabajo`, para que se vea qué hace `SaveChangesAsync`.
5. **La variante D es ILUSTRATIVA:** muestra que en PostgreSQL un procedimiento llamado con un solo `CALL` se deshace entero. No es una recomendación.
6. **El SQL propio va siempre parametrizado:** texto interpolado en `FromSql`, `SqlQuery` y `ExecuteSql`, o `$1` con Npgsql. La única excepción es INY, que arma el texto con `+` a propósito para mostrar la falla. Las funciones y el procedimiento nuevos están en `Base/esquema.sql`, porque este ejemplo no tiene migraciones; con migraciones se crean con `migrationBuilder.Sql` (EJ-N2.15, filas 14 y 15).
