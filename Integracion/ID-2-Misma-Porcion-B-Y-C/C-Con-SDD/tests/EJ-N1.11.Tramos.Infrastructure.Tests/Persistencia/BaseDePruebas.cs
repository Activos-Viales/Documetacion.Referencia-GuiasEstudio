using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.Infrastructure.Tests.Persistencia;

/// <summary>
/// Base PostGIS real para las pruebas de integración de este espacio de nombres (R-01, R-02). La cadena sale de
/// <c>TRAMOS_PRUEBAS_DB</c>; este proyecto usa su propia base, <c>&lt;db&gt;_infrastructure</c>, que se borra, se crea
/// y se migra al empezar. Vive en un espacio de nombres hijo para no alcanzar a las pruebas que no usan la base.
/// </summary>
[SetUpFixture]
public class BaseDePruebas
{
    public const string Variable = "TRAMOS_PRUEBAS_DB";

    private static string? _cadena;

    public static string Cadena => _cadena ?? throw new InvalidOperationException("La base de pruebas no se preparó.");

    [OneTimeSetUp]
    public async Task PrepararAsync()
    {
        var original = Environment.GetEnvironmentVariable(Variable);
        if (string.IsNullOrWhiteSpace(original))
            Assert.Fail($"Falta la variable de entorno {Variable} con la cadena de conexión a la base PostGIS de pruebas.");

        _cadena = await RecrearBaseAsync(original!, "_infrastructure");

        await using var contexto = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(Cadena).Options);
        await contexto.Database.MigrateAsync();
    }

    /// <summary>Borra y crea la base del proyecto, conectándose a la base de mantenimiento del servidor.</summary>
    internal static async Task<string> RecrearBaseAsync(string original, string sufijo)
    {
        var propia = new NpgsqlConnectionStringBuilder(original);
        propia.Database = (string.IsNullOrWhiteSpace(propia.Database) ? "tramos_pruebas" : propia.Database) + sufijo;

        // DROP/CREATE DATABASE fuerzan un checkpoint: en un servidor cargado superan los 30 s por omisión de Npgsql.
        var mantenimiento = new NpgsqlConnectionStringBuilder(original) { Database = "postgres", Pooling = false, CommandTimeout = 300 };
        await using var conexion = new NpgsqlConnection(mantenimiento.ConnectionString);
        await conexion.OpenAsync();
        await using (var borrar = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{propia.Database}\" WITH (FORCE)", conexion))
            await borrar.ExecuteNonQueryAsync();
        await using (var crear = new NpgsqlCommand($"CREATE DATABASE \"{propia.Database}\"", conexion))
            await crear.ExecuteNonQueryAsync();

        return propia.ConnectionString;
    }

    /// <summary>Un contexto como el de producción: con el registro de escritura, el autor y el reloj indicados.</summary>
    public static TramosDbContext CrearContexto(string autor = "prueba.autor", TimeProvider? reloj = null) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(Cadena)
            .AddInterceptors(new RegistroDeEscrituraInterceptor(reloj ?? TimeProvider.System, new UsuarioDePrueba(autor)))
            .Options);

    // bacheos referencia a tramos: PostgreSQL no trunca tramos sin truncarla también (002 R-01).
    public static Task VaciarAsync() => EjecutarAsync("TRUNCATE bacheos, tramos, rutas");

    public static async Task AgregarRutasAsync(params string[] codigos)
    {
        foreach (var codigo in codigos)
            await EjecutarAsync("INSERT INTO rutas (codigo) VALUES (@codigo)", new NpgsqlParameter("codigo", codigo));
    }

    public static async Task<long> ContarTramosAsync()
    {
        await using var conexion = new NpgsqlConnection(Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT count(*) FROM tramos", conexion);
        return (long)(await comando.ExecuteScalarAsync())!;
    }

    public static async Task<long> ContarBacheosAsync()
    {
        await using var conexion = new NpgsqlConnection(Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand("SELECT count(*) FROM bacheos", conexion);
        return (long)(await comando.ExecuteScalarAsync())!;
    }

    public static async Task EjecutarAsync(string sql, params NpgsqlParameter[] parametros)
    {
        await using var conexion = new NpgsqlConnection(Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        await comando.ExecuteNonQueryAsync();
    }
}
