<a id="anexo-mapeos"></a>
## Anexo · Mapeos de EF Core: tabla de consulta rápida

Marca PPS: la del tema dueño de cada fila · Escenarios: los del tema dueño · Ejemplos: EJ-N2.15 (AC: construido y corrido el 2026-12-09, con `SALIDA.md`)

**Qué es.** Una tabla para buscar, cuando ya se aprendió, cómo se escribe en EF Core un caso de mapeo y qué deja en PostgreSQL. No enseña: cada fila enlaza el tema que la explica, su dueño, y ahí están el porqué, el paso del caso y las preguntas. Cierra la parte 2 de la guía, «Persistencia con EF Core».

**Para quién.** Para quien ya leyó los temas de la parte 2 y, al configurar una entidad del caso (un tramo, un bacheo, un valor de catálogo), quiere la forma corta sin volver a leer el tema. También para quien revisa la configuración de otro y quiere saber qué tiene que aparecer en la base.

**Cómo se lee.** Se busca la fila por el caso, o por el ejemplo del caso vial que se parece al propio. Si se busca por lo que se necesita: que la base rechace un repetido, filas 2, 8 y 9; que rechace una referencia a algo que no existe, filas 5 y 6 (y la 7, donde no puede); guardar un tipo de C# con otra forma en la base, filas 4, 10 y 11; ocultar filas sin borrarlas, fila 12; leer lo que calcula la base, con una función, filas 14 y 15.
- «Configuración» muestra la configuración esencial de cada fila: la línea que se escribe al configurar el modelo. El código completo, que compila y migra, está en EJ-N2.15 (`Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/`).
- «Qué queda en la base» es lo que se leyó en el catálogo de PostgreSQL después de aplicar la migración de esa fila. Entre paréntesis va la línea de `SALIDA.md` de EJ-N2.15 que lo muestra.
- Las palabras técnicas (clave foránea, índice único, discriminador, migración, SRID) las define el tema dueño, y aquí no se repiten.
- Los nombres de clases, tablas y datos son ILUSTRATIVOS: cada fila es un modelo mínimo que muestra un solo mapeo. Las reglas del dominio del caso están en sus temas, no aquí.
- Algunas filas se apartan del caso de estudio a propósito, para mostrar el mapeo: la fila 4 llama «inicio» y «fin» a las progresivas que el diccionario llama de origen y de destino ([cde-tramo](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-tramo)), y la fila 10 guarda el estado como texto, mientras que el caso guarda su código ([cde-cat-estado](../../01-Marco-De-Referencia/Caso-De-Estudio.md#cde-cat-estado)). Lo que vale para el caso es lo del caso.

Dos números aparecen en la tabla. Son los códigos con que PostgreSQL rechazó una escritura en la corrida: **23505**, un valor repetido donde una restricción pide uno solo (la base lo dice así: «duplicate key value violates unique constraint», `SALIDA.md:L320`); y **23503**, una fila que apunta, por su clave foránea, a otra que no existe (`SALIDA.md:L505`).

**Qué hay que saber antes.** Los temas dueños de la parte 2: [U-N2.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-1), [U-N2.7](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-7), [U-N2.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-2), [U-N2.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-4) y [U-N2.5](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#u-n2-5). La fila 13 remite a [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5), de la parte 3; se consulta cuando se llega ahí.

### La tabla

| # | Caso | En el caso vial | Configuración | Qué queda en la base | Dueño |
| --- | --- | --- | --- | --- | --- |
| 1 | Uno a muchos | Tramo y sus bacheos | `HasMany(t => t.Bacheos).WithOne(b => b.Tramo).HasForeignKey(b => b.TramoId)` | Columna `TramoId` en `Bacheos`, con la clave foránea `FK_Bacheos_Tramos_TramoId … ON DELETE CASCADE` (L242) y el índice `IX_Bacheos_TramoId` (L247) | [T-N2.7.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-3) |
| 2 | Uno a uno | Tramo y su ficha de superficie | `HasOne(t => t.Ficha).WithOne(f => f.Tramo).HasForeignKey<FichaDeTramo>(f => f.TramoId)` | Clave foránea en `Fichas` y **índice único** `IX_Fichas_TramoId`: una segunda ficha para el mismo tramo la rechaza la base, 23505 (L297-L320) | [T-N2.7.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-3) |
| 3 | Muchos a muchos | Tramos y campañas | `HasMany(t => t.Campanias).WithMany(c => c.Tramos)` | Tabla de unión `CampaniaTramo`, con `CampaniasId` y `TramosId` y la clave primaria de las dos (L360-L367). En el código no hay clase para ella: EF la arma sola (L385) | [T-N2.7.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-3) |
| 4 | Objeto de valor | Progresiva de inicio y fin | `ComplexProperty(t => t.Progresiva)` | Columnas `Progresiva_InicioKm` y `Progresiva_FinKm`, `numeric(9,3)`, en la tabla del dueño, `Tramos` (L415-L416) | [T-N2.1.1](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-1) |
| 5 | Herencia TPH | Elementos en una tabla | Por omisión; `HasDiscriminator<string>("Tipo")` con un valor por tipo | Una sola tabla, `Elementos`, con el discriminador `Tipo` (L471). La progresiva puede ir como objeto de valor (L473). La inspección de un elemento que no existe la rechaza la base: 23503 (L505) | [T-N2.7.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-4) |
| 6 | Herencia TPT | Una tabla por tipo | `UseTptMappingStrategy()`. Con EF Core 10, la progresiva va en columnas propias, no con `ComplexProperty` (nota 2) | `Elementos` y una tabla por tipo; cada una con clave foránea de su `Id` a `Elementos` (L566, L574). La inspección de un elemento que no existe: 23503 (L629) | [T-N2.7.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-4) |
| 7 | Herencia TPC | Una tabla por tipo concreto | `UseTpcMappingStrategy()`. Con EF Core 10, ídem fila 6 (nota 2) | No hay tabla `Elementos`: cada tipo tiene todas sus columnas, y leer la jerarquía es un `UNION ALL` (L734-L742). No hay clave foránea posible hacia la jerarquía: la inspección de un elemento que no existe, que en las filas 5 y 6 la base rechaza, en cambio **se guarda** (L747-L748) | [T-N2.7.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-4) |
| 8 | Clave compuesta | Valor de catálogo por catálogo y código | `HasKey(v => new { v.Catalogo, v.Codigo })` | Clave primaria `PK_Valores` de dos columnas (L780): el mismo código en dos catálogos se guarda; repetido en el mismo, 23505 (L783-L785) | [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4) |
| 9 | Índice único | Código del tramo | `HasIndex(t => t.Codigo).IsUnique()` | Índice único `IX_Tramos_Codigo` (L818): el código repetido, 23505 (L822) | [T-N2.1.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-1-4) |
| 10 | Conversión | Estado del bacheo como texto | `Property(b => b.Estado).HasConversion<string>().HasMaxLength(20)` | Columna `Estado` de texto, `character varying(20)` (L851); la base guarda `Reparado`, y la consulta filtra por ese texto (L858-L862). Alternativa: el caso guarda el código del catálogo, no el texto (ver el dueño) | [T-N2.4.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-4-2) |
| 11 | Geometría | Línea del tramo | `UseNpgsql(…, o => o.UseNetTopologySuite())` al configurar el proveedor (pide el paquete `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite` 10.0.3, `Directory.Packages.props:L22`), y `HasColumnType("geometry(LineString, 4326)")`; SRID ILUSTRATIVO (nota 4) | La migración crea la extensión `postgis` (L890). `Linea` es `geometry(LineString,4326)`; una propiedad sin tipo declarado queda `geometry` y acepta otro tipo, un polígono (L894-L906) | [T-N2.2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3) |
| 12 | Filtro global | Baja lógica | `HasQueryFilter(b => !b.DadoDeBaja)` | Sólo la columna `DadoDeBaja`: el filtro no está en la base, sino en el SQL de cada consulta de EF (L944). Con el filtro, 1 bacheo; sin él, 2; quien lee la tabla directo, como QGIS, ve 2 (L948-L949) | [T-N2.5.2](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-5-2) |
| 13 | Proyección a DTO | Tramo que devuelve la API | `Select(t => new TramoResponse(…))` | Nada: no es un mapeo de EF. Leer la entidad entera trae también `CostoInternoPorKm` (L991); la proyección pide sólo `Codigo` y calcula la longitud en la base, como resta de las dos progresivas (L994), y no queda ninguna entidad seguida (L997). Lo que el DTO evita publicar es ese costo interno | [T-N3.1.5](Arquitectura-NET-Clean-3-API.md#t-n3-1-5) |
| 14 | Entidad sin clave | Bacheos de un tramo que devuelve una función de la base | `HasNoKey().ToTable("BacheosDeTramo", t => t.ExcludeFromMigrations())`, y la lectura con `FromSql($"SELECT * FROM bacheos_de_tramo({tramoId})")` | Ninguna tabla `BacheosDeTramo` (L2000); la función `bacheos_de_tramo`, que crea la migración con `migrationBuilder.Sql` (L2001). El `Where` de LINQ va alrededor de la función, con el `Guid` como parámetro (L2002-L2008), y no queda ninguna entidad seguida (L2011). Con sólo `HasNoKey()`, la migración crea la tabla `BacheosDeTramo` (paso 24, L2094-L2095) | [T-N2.7.6](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6) |
| 15 | Función mapeada | Área bacheada de un tramo, calculada en la base | `HasDbFunction(…).HasName("area_bacheada_m2")` sobre un método estático, que fuera de una consulta lanza `NotSupportedException` | La función `area_bacheada_m2`, que crea la migración con `migrationBuilder.Sql` (L2071). El `Select` la llama dentro del SQL: `area_bacheada_m2(t."Id")` (L2073); un tramo sin bacheos da 0 (L2077). Fuera de LINQ, `NotSupportedException` (L2078) | [T-N2.7.6](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6) |

### Notas

**1. Dos datos que conviene mirar en la propia migración.** Si el uno a uno lleva índice único y cómo se llaman las columnas del objeto de valor. Con esta configuración, EF crea el índice único `IX_Fichas_TramoId` y la base rechaza la segunda ficha (fila 2). Las columnas de la progresiva se llamaron `Progresiva_InicioKm` y `Progresiva_FinKm` (fila 4). Es lo que salió en esta fila, no una regla general de nombres.

**2. TPT y TPC con un objeto de valor, en EF Core 10.** La corrida provocó la falla a propósito: la jerarquía de la fila 5, con la progresiva como `ComplexProperty`, pero en TPT y en TPC (`SALIDA.md`, paso 5). Al configurar no salta ninguna excepción: en los dos casos el modelo se arma y el esquema se crea (paso 5), y `dotnet ef migrations add` genera la migración sin error, con TPT (paso 6, L1188-L1190) y con TPC (paso 10, en una migración que no nombra la progresiva). Con el registro de EF Core encendido (`LogTo`), tampoco hay ninguna advertencia, ni en `Warning` ni en `Debug` (pasos 11 y 12). Lo que falla viene después:
- **TPT:** las columnas de la progresiva quedan en `Elementos` y el alta guarda las 6 filas (L1099), pero la consulta no se traduce: `InvalidOperationException: Sequence contains more than one element` (L1102).
- **TPC:** ninguna tabla tiene las columnas de la progresiva. El alta guarda 3 filas y **pierde la progresiva sin avisar** (L1180); la consulta falla con `NullReferenceException` (L1183).

Por eso las filas 6 y 7 llevan la progresiva en columnas propias. Microsoft lo dice al presentar EF Core 11: «until now these features could not be used on entities with TPT (table-per-type) or TPC (table-per-concrete-type) inheritance» (*What's New in EF Core 11*). Ojo: EF Core 11 está en desarrollo y pide .NET 11, así que hoy no es una salida para esta guía. Cuándo conviene cada estrategia lo decide [T-N2.7.4](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-4).

**3. Vale con las dos combinaciones de versiones.** La guía fija EF Core 10.0.12 con Npgsql 10.0.3 (`Directory.Packages.props:L19-L22, L30`). La corrida repitió todo con la combinación vigente en nuget.org al 2026-12-09, EF Core 10.0.16 (publicada el 2026-12-08) con Npgsql 10.0.4 (publicada el 2026-11-20, pide EF Core 10.0.15 o más), y después repuso las versiones (paso 7). Las 13 filas migran, guardan y consultan igual, y la falla de la nota 2 es la misma. Lo único distinto son las 13 líneas del historial de migraciones, donde queda la versión: `'10.0.12'` pasa a `'10.0.16'` (paso 8, L1437-L1489). Las migraciones generadas con la 10.0.12 se aplican sin cambios con la 10.0.16.

**4. Lo que la tabla no prueba.** La fila 1 muestra que la clave foránea declara el borrado en cascada, pero no borra un tramo para verlo. La fila 11 guarda una línea sin SRID (0) en la columna declarada con 4326 (L903-L904), y en la base queda con 4326: la base le pone el de la columna (`ST_SRID`, paso 18 de `SALIDA.md`). Así, quien se olvida del SRID no ve ningún error. La fila no prueba otro tipo de geometría en la columna tipada. El sistema de referencia de coordenadas (SRC) del caso: se guarda en EPSG:4326 y se mide en metros en EPSG:5348, los dos ILUSTRATIVOS hasta que el organismo dé el suyo; lo enseña [T-N2.2.3](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-2-3), con EJ-N2.10.

**5. Dos filas que no son un mapeo.** El filtro global (fila 12) y la proyección (fila 13) no dejan nada propio en la base: cambian el SQL que EF arma. Están aquí porque se escriben junto al mapeo y se confunden con él.

### El ejemplo que la respalda

**EJ-N2.15 (AC: construido y corrido el 2026-12-09).** Demuestra que cada fila compila, migra y corre: un contexto de EF Core por fila, con su migración `…_Inicial` generada con `dotnet ef migrations add`, aplicada a una base PostgreSQL con PostGIS, y una comprobación por fila (datos de prueba, el SQL de una consulta o un rechazo de la base). Precondiciones: el SDK de `global.json`; los paquetes de `Directory.Packages.props`; para el programa, PostgreSQL con PostGIS en `localhost:5432`; las pruebas no piden base. Resultado esperado: 13 pruebas en verde y las 13 filas migradas (`SALIDA.md`, pasos 3 y 4); con las filas 14 y 15, sumadas el 2026-12-16, 17 pruebas en verde, las 15 filas y 2 de la función (`SALIDA.md`, pasos 22 y 29). Dónde: `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/`, con `README.md` y `SALIDA.md`, revisión `af1043c`.

Entorno de la corrida: SDK 10.0.403 (`mcr.microsoft.com/dotnet/sdk:10.0.403`); base `postgis/postgis:18-3.7` (PostgreSQL 18 con PostGIS 3.7.0, digest `sha256:d15ce49573815bae77db4299ef43571efe5cb334eb9002a761492b6ce3f21269`); `dotnet-ef` 10.0.12, del manifiesto de la raíz del repositorio. Los dos contenedores se abren desde la raíz del repositorio (`SALIDA.md`, «Qué se corrió»):

```bash
# la base: sin puertos publicados y con los datos en memoria (se borran al pararla)
docker run -d --rm --name ej-n2-15-pg -e POSTGRES_PASSWORD=guias \
  --tmpfs /var/lib/postgresql postgis/postgis:18-3.7

# el SDK, en la red de la base: la ve en localhost:5432, la conexión que el programa usa si no hay ANEXO_PG
docker run --rm -it --network container:ej-n2-15-pg -v "$PWD":/repo \
  -w /repo/Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos \
  --user "$(id -u):$(id -g)" -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 \
  mcr.microsoft.com/dotnet/sdk:10.0.403 bash

# al terminar
docker stop ej-n2-15-pg
```

Desde la carpeta del ejemplo, dentro del contenedor del SDK:

```bash
dotnet tool restore                                          # dotnet-ef 10.0.12, del manifiesto de la raíz
dotnet build EJ-N2.15-Anexo-Mapeos.slnx
dotnet test EJ-N2.15-Anexo-Mapeos.slnx --no-build            # sin base: cada fila con su migración
dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- filas      # las 15 filas contra la base («filas 14 15» para algunas)
dotnet run --project src/EJ-N2.15.Anexo.Mapeos --no-build -- falla-tpt  # la falla de la nota 2
```

**Para sumar una fila.** Una fila sin compilar no se publica. Cada fila nueva lleva:
- [ ] su contexto en `Filas/` de EJ-N2.15, con su migración generada, no escrita a mano;
- [ ] su prueba, que comprueba que el modelo no cambió desde la migración;
- [ ] su comprobación en el programa y su salida en `SALIDA.md`;
- [ ] su dueño: un tema que la enseña, enlazado por su id.

**Lámina complementaria, LG-01E.**

![LG-01E](LG-01E-pantalla.png)

Es el póster «Mapeos de EF Core», esta tabla dibujada para buscar: un pórtico con cuatro paneles, uno por lo que se necesita, un carril por panel y un poste por fila, con su línea de configuración, lo que queda en la base y su dueño; las filas 1 y 3 cuelgan del panel «por el caso», la 13 va aparte, y la 14 y la 15 entran en el tramo en obra, con su caso y su dueño. Acompaña a la LG-01, la pizarra de la guía, y cambia cuando cambia esta tabla.

Archivos: [LG-01E-pantalla.png](LG-01E-pantalla.png) (pantalla), [LG-01E.png](LG-01E.png) (impresión), [LG-01E.svg](LG-01E.svg) y su definición, [LG-01E.def.json](LG-01E.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

**Hoja compañera, HC-01E.**

![HC-01E](HC-01E-pantalla.png)

Es la hoja «Lo que se mapea fuera de las tablas»: las filas 14 y 15, que el póster deja en el tramo en obra, con sus postes completos. Para cada una muestra la configuración, lo que queda en la base, la consulta que la usa y el SQL que sale, todo de EJ-N2.15; su tema dueño es [T-N2.7.6](Arquitectura-NET-Clean-2-Persistencia-EF-Core.md#t-n2-7-6). En la LG-01E, las celdas y las cabezas 14 y 15 remiten a ella con «→ HC-01E».

Archivos: [HC-01E-pantalla.png](HC-01E-pantalla.png) (pantalla), [HC-01E.png](HC-01E.png) (impresión), [HC-01E.svg](HC-01E.svg) y su definición, [HC-01E.def.json](HC-01E.def.json). Toda corrección va en la definición; el generador está en [`tools/laminas/`](../../tools/laminas/).

**Fuentes.**
- EJ-N2.15: `Ejemplos/01-Clean/EJ-N2.15-Anexo-Mapeos/`, revisión `af1043c`, corrida el 2026-12-09.
- Documentación de EF Core, consultada el 2026-12-08: relaciones, https://learn.microsoft.com/en-us/ef/core/modeling/relationships; tipos complejos, https://learn.microsoft.com/en-us/ef/core/modeling/complex-types; herencia, https://learn.microsoft.com/en-us/ef/core/modeling/inheritance; claves, https://learn.microsoft.com/en-us/ef/core/modeling/keys; índices, https://learn.microsoft.com/en-us/ef/core/modeling/indexes; conversiones, https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions; filtros globales, https://learn.microsoft.com/en-us/ef/core/querying/filters.
- *What's New in EF Core 11*, https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/whatsnew, abierta el 2026-12-09.
- nuget.org, consultada el 2026-12-09: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.16 y https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.4 (historial de versiones y dependencias).
- Npgsql, geometría con NetTopologySuite: https://www.npgsql.org/efcore/mapping/nts.html, consultada el 2026-12-08.
- Proyección a DTO: `Guides/Arquitectura/Organizacion-Estilo-Rest-API/80-Implementacion-en-NET/Serializacion-y-Modelos.md:L200`, del repositorio público Lab-Documentos, revisión `82b2fe1`.
