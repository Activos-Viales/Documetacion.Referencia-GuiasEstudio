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
// Uso: dotnet run -- [letras de las variantes]    (sin letras, corren todas, en este orden)

var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Contraste")
             ?? throw new InvalidOperationException("Falta la variable ConnectionStrings__Contraste.");

await using var fuente = NpgsqlDataSource.Create(cadena);
var dao = new AltasConDao(fuente, new TramoDao(fuente), new BacheoDao(fuente));
var ef = new AltasConEf(cadena);

var variantes = new (string Letra, string Titulo, Func<Guid, decimal, decimal, string, Task> Alta)[]
{
    ("A",   "DAO sin transacción",                                  dao.SinTransaccionAsync),
    ("B",   "DAO con la transacción propagada",                     dao.ConTransaccionPropagadaAsync),
    ("C",   "EF Core con un SaveChangesAsync",                      ef.UnaVezAsync),
    ("B-1", "DAO: el servicio abre la transacción y no la pasa",    dao.OlvidaLaTransaccionAsync),
    ("B-2", "DAO: el servicio abre la transacción y un DAO abre su conexión", dao.OlvidaLaConexionAsync),
    ("C-1", "EF Core con dos SaveChangesAsync",                     ef.DosVecesAsync),
    ("D",   "El acto en la base: un procedimiento",                 dao.EnLaBaseAsync),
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
    }
}
