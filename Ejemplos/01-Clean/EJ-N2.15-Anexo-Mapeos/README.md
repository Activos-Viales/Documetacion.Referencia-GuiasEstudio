# EJ-N2.15 · El anexo de mapeos, compilado

**Qué demuestra.** Cada una de las 13 filas de `Anexo-Mapeos-EF-Core.md` es un contexto de EF Core con su migración. Para cada fila, el programa imprime el script de la migración, lo que queda en PostgreSQL después de aplicarla (tablas, columnas con su tipo, restricciones e índices, leídos del catálogo de la base) y una comprobación: datos de prueba, el SQL de una consulta o un rechazo de la base. «Una fila sin compilar no se publica»: las 13 compilan, migran y corren, y las pruebas comprueban que la migración de cada fila sigue diciendo lo mismo que su modelo (ver `SALIDA.md`).

**Temas.** Las filas remiten a su dueño: T-N2.7.3 (filas 1 a 3), T-N2.1.1 (4), T-N2.7.4 (5 a 7, y la comparación de las tres estrategias), T-N2.1.4 (8 y 9), T-N2.4.2 (10), T-N2.2.3 (11), T-N2.5.2 (12) y T-N3.1.5 (13). La falla provocada de T-N2.7.4 está en `Fallas/`: la jerarquía de la fila 5, con la progresiva como objeto de valor, en TPT y en TPC. Con EF Core 10 se configura y se guarda sin error, pero la consulta falla, y en TPC la progresiva se pierde (`SALIDA.md`).

**Lo que hay.**
- `src/EJ-N2.15.Anexo.Mapeos/Filas/FilaNN….cs`: una fila por archivo, cada una en su espacio de nombres (`Anexo.Mapeos.FilaNN`), con sus clases y su contexto `FilaNNContext`.
- `src/EJ-N2.15.Anexo.Mapeos/Migraciones/FilaNN/`: la migración `Inicial` de cada fila, generada con `dotnet ef migrations add` (no se escribió a mano).
- `FilaContext.cs` (la base común: una base de datos por fila, `anexo_filaNN`), `Inspeccion.cs` (el catálogo de PostgreSQL), `Ayuda.cs` y `Program.cs`.
- `tests/EJ-N2.15.Anexo.Mapeos.Tests/`: una prueba por fila, sin base: la fila tiene su migración, y su modelo no cambió desde que se generó.
- La herramienta `dotnet-ef` 10.0.12 no está en esta carpeta: es la del manifiesto de la raíz del repo, `.config/dotnet-tools.json`, y `dotnet tool restore` la encuentra desde aquí.

**No es parte de la cadena del tramo.** No copia el paso anterior: es un catálogo de filas compiladas. Las clases son mínimas, con propiedades públicas, y los nombres son ILUSTRATIVOS: cada fila muestra un mapeo y nada más. Las reglas del dominio están en EJ-N1.12 y EJ-N2.14. El SRID 4326 de la fila 11 es ILUSTRATIVO: el sistema de referencia del caso todavía no está decidido.

**Precondiciones.** El SDK de `global.json` (10.0.403); red para el primer restore; paquetes de `Directory.Packages.props`, en la raíz del repo. Para el programa, un PostgreSQL con PostGIS en `localhost:5432` (usuario `postgres`, clave `guias`), o la conexión en `ANEXO_PG`; la corrida registrada usó `postgis/postgis:18-3.7`. El programa **borra y vuelve a crear** las bases `anexo_filaNN` (más el sufijo de `ANEXO_SUFIJO`, si está). Las pruebas no piden base.

**Cómo se corre** (desde esta carpeta):

```bash
dotnet tool restore                                          # dotnet-ef 10.0.12, del manifiesto de la raíz
dotnet test EJ-N2.15-Anexo-Mapeos.slnx                       # sin base: cada fila con su migración
dotnet run --project src/EJ-N2.15.Anexo.Mapeos -- filas      # las 13 filas («filas 5 6 7» para algunas)
dotnet run --project src/EJ-N2.15.Anexo.Mapeos -- falla-tpt  # la falla de T-N2.7.4 (TPT y TPC)
```

Para agregar una migración a una fila: `dotnet ef migrations add <Nombre> --context Fila05Context --output-dir Migraciones/Fila05 --project src/EJ-N2.15.Anexo.Mapeos`. Cómo levantar la base y el SDK en contenedores está en `SALIDA.md`.

**Resultado esperado.** 13 pruebas en verde. En `SALIDA.md`: la salida completa con la combinación de referencia (EF Core 10.0.12 con Npgsql 10.0.3) y la comparación con la vigente (EF Core 10.0.16 con Npgsql 10.0.4).
