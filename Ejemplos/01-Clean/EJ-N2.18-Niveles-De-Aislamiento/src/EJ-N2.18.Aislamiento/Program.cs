using System.Data;
using Aislamiento;
using Microsoft.EntityFrameworkCore;
using Npgsql;

// EJ-N2.18 · Niveles de aislamiento: qué ve una transacción de lo que escribe otra.
// Dos sesiones, A y B (dos DbContext, cada uno con su conexión), contra el mismo PostgreSQL. Cada transacción se abre
// con BeginTransactionAsync(IsolationLevel), y la base dice con qué nivel quedó.
//   - lectura-rc, lectura-rr: A lee el estado de un tramo, B lo cambia y confirma, A vuelve a leer.
//   - cupo-rc, cupo-rr, cupo-ser: A y B leen cuánto bacheo hay, ven que entra el suyo y cada una lo registra.
// Uso: dotnet run -- [casos]    (sin casos, corren todos, en este orden)

var cadena = Environment.GetEnvironmentVariable("ConnectionStrings__Aislamiento")
             ?? throw new InvalidOperationException("Falta la variable ConnectionStrings__Aislamiento.");
// El detalle de los errores de la base (el «Detail» de PostgreSQL): Npgsql lo oculta si no se lo pide.
cadena = new NpgsqlConnectionStringBuilder(cadena) { IncludeErrorDetail = true }.ConnectionString;

var casos = new Casos(cadena);
var lista = new (string Nombre, string Titulo, Func<Task> Correr)[]
{
    ("lectura-rc", "Lectura con READ COMMITTED",  () => casos.LecturaAsync(IsolationLevel.ReadCommitted)),
    ("lectura-rr", "Lectura con REPEATABLE READ", () => casos.LecturaAsync(IsolationLevel.RepeatableRead)),
    ("cupo-rc",    "Cupo con READ COMMITTED",     () => casos.CupoAsync(IsolationLevel.ReadCommitted)),
    ("cupo-rr",    "Cupo con REPEATABLE READ",    () => casos.CupoAsync(IsolationLevel.RepeatableRead)),
    ("cupo-ser",   "Cupo con SERIALIZABLE",       () => casos.CupoAsync(IsolationLevel.Serializable)),
};
var pedidos = args.Select(a => a.ToLowerInvariant()).ToHashSet();

Console.WriteLine($"Npgsql {typeof(NpgsqlConnection).Assembly.GetName().Version}, " +
                  $"EF Core {typeof(DbContext).Assembly.GetName().Version}");
await using (var fuente = NpgsqlDataSource.Create(cadena))
{
    await using var version = fuente.CreateCommand("SELECT version()");
    Console.WriteLine($"Base: {await version.ExecuteScalarAsync()}");
    await using var porDefecto = fuente.CreateCommand("SHOW default_transaction_isolation");
    Console.WriteLine($"Nivel por defecto de la base: {await porDefecto.ExecuteScalarAsync()}");
}
await casos.CrearEsquemaAsync();
Console.WriteLine("Esquema creado: Tramos y Bacheos.");

foreach (var (nombre, titulo, correr) in lista)
{
    if (pedidos.Count > 0 && !pedidos.Contains(nombre)) continue;
    Console.WriteLine();
    Console.WriteLine($"== {nombre} · {titulo} ==");
    await correr();
}
