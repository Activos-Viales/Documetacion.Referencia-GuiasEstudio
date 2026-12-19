using Contraste.Application;
using Contraste.Base;
using Contraste.Infrastructure.Dao;
using Microsoft.EntityFrameworkCore;
using Npgsql;

// EJ-N2.17 · El alta de un bacheo que completa su tramo, con un fallo provocado en la segunda escritura.
// Cada variante corre dos casos sobre los mismos datos de partida:
//   - código libre (RN99990030): las dos escrituras pasan;
//   - código repetido (RN99990020, el de otro tramo): la base rechaza el UPDATE del tramo por el índice único.
// Después de cada caso, la captura de la base dice qué quedó.
// SQL propio desde EF Core: D-EF y D-EF-1 son altas, como las de arriba; INY, Q, F-1, F-2 y P-OUT son lecturas,
// con un caso cada una. Las variantes nuevas terminan en comprobaciones; si una queda en rojo, el programa sale con 1.
// Uso: dotnet run -- [letras de las variantes]    (sin letras, corren todas, en este orden)

var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Contraste")
             ?? throw new InvalidOperationException("Falta la variable ConnectionStrings__Contraste.");

await using var fuente = NpgsqlDataSource.Create(cadena);
var dao = new AltasConDao(fuente, new TramoDao(fuente), new BacheoDao(fuente));
var ef = new AltasConEf(cadena);
var sql = new SqlPropioConEf(cadena, fuente);

var variantes = new (string Letra, string Titulo, Func<Guid, decimal, decimal, string, Task> Alta)[]
{
    ("A",   "DAO sin transacción",                                  dao.SinTransaccionAsync),
    ("B",   "DAO con la transacción propagada",                     dao.ConTransaccionPropagadaAsync),
    ("C",   "EF Core con un SaveChangesAsync",                      ef.UnaVezAsync),
    ("B-1", "DAO: el servicio abre la transacción y no la pasa",    dao.OlvidaLaTransaccionAsync),
    ("B-2", "DAO: el servicio abre la transacción y un DAO abre su conexión", dao.OlvidaLaConexionAsync),
    ("C-1", "EF Core con dos SaveChangesAsync",                     ef.DosVecesAsync),
    ("D",   "El acto en la base: un procedimiento",                 dao.EnLaBaseAsync),
    ("D-EF",   "EF Core: SaveChangesAsync y el CALL en una transacción del contexto", sql.CallEnUnaTransaccionAsync),
    ("D-EF-1", "EF Core: SaveChangesAsync y el CALL sin transacción común (el control)", sql.CallSinTransaccionAsync),
};
var comprobaciones = new Dictionary<string, Func<bool, Task>>
{
    ["D-EF"]   = libre => sql.ComprobarCallAsync(conTransaccion: true, libre),
    ["D-EF-1"] = libre => sql.ComprobarCallAsync(conTransaccion: false, libre),
};
var lecturas = new (string Letra, string Titulo, Func<Guid, Task> Leer)[]
{
    ("INY",   "Un valor de afuera: FromSql interpolado y FromSqlRaw armado",  sql.InyeccionAsync),
    ("Q",     "SqlQuery<decimal> sobre la función escalar",                   sql.EscalarConSqlQueryAsync),
    ("F-1",   "FromSql sobre la función tabular, con un Where encima",        sql.TabularConFromSqlAsync),
    ("F-2",   "La función escalar mapeada con HasDbFunction, en un Select",   sql.EscalarConHasDbFunctionAsync),
    ("P-OUT", "El procedimiento con un parámetro INOUT",                      sql.ParametroInOutAsync),
};
var pedidas = args.Select(a => a.ToUpperInvariant()).ToHashSet();

Console.WriteLine($"Npgsql {typeof(NpgsqlConnection).Assembly.GetName().Version}, " +
                  $"EF Core {typeof(DbContext).Assembly.GetName().Version}");
await using (var version = fuente.CreateCommand("SELECT version()"))
    Console.WriteLine($"Base: {await version.ExecuteScalarAsync()}");

await Datos.CrearEsquemaAsync(fuente);
Console.WriteLine("Esquema creado: Zonas, Rutas, Tramos, Bacheos y el procedimiento registrar_bacheo_y_completar_tramo.");

foreach (var (letra, titulo, alta) in variantes.Where(v => pedidas.Count == 0 || pedidas.Contains(v.Letra)))
{
    Console.WriteLine();
    Console.WriteLine($"=== {letra} · {titulo}");
    foreach (var (caso, codigo) in new[] { ("código libre", "RN99990030"), ("código repetido", "RN99990020") })
    {
        await Datos.SembrarAsync(fuente);
        Console.WriteLine($"--- {letra}, {caso}: bacheo en 15 km, 1.80 m², y el tramo pasa a {codigo}");
        try
        {
            await alta(Datos.TramoIncompleto, 15.0m, 1.80m, codigo);
            Console.WriteLine("    Resultado: sin error");
        }
        catch (Exception e)
        {
            var pg = e as PostgresException ?? e.InnerException as PostgresException;
            Console.WriteLine($"    Resultado: {e.GetType().Name}" +
                              (pg is null ? $": {e.Message}" : $", {pg.SqlState} {pg.MessageText}"));
        }
        await Datos.CapturarAsync(fuente);
        if (comprobaciones.TryGetValue(letra, out var comprobar))
            await comprobar(codigo == "RN99990030");
    }
}

foreach (var (letra, titulo, leer) in lecturas.Where(v => pedidas.Count == 0 || pedidas.Contains(v.Letra)))
{
    Console.WriteLine();
    Console.WriteLine($"=== {letra} · {titulo}");
    await Datos.SembrarAsync(fuente);
    await sql.SembrarBacheosAsync();
    Console.WriteLine($"--- {letra}: el tramo de 12,5 a 20 km con dos bacheos, km 13 (0.90 m²) y km 15 (1.80 m²)");
    try
    {
        await leer(Datos.TramoIncompleto);
    }
    catch (Exception e)
    {
        var pg = e as PostgresException ?? e.InnerException as PostgresException;
        Console.WriteLine($"    Resultado: {e.GetType().Name}" +
                          (pg is null ? $": {e.Message}" : $", {pg.SqlState} {pg.MessageText}"));
        Console.WriteLine("    Comprobación: EN ROJO · la variante no terminó");
        Environment.ExitCode = 1;
    }
}

if (SqlPropioConEf.EnRojo > 0)
{
    Console.WriteLine();
    Console.WriteLine($"Comprobaciones en rojo: {SqlPropioConEf.EnRojo}");
    Environment.ExitCode = 1;
}
