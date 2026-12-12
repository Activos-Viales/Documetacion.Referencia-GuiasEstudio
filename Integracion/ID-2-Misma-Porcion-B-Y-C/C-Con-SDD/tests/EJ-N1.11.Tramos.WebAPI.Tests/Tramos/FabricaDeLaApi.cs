using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Infrastructure.Persistencia;

namespace Tramos.WebAPI.Tests.Integracion;

/// <summary>
/// Prepara la base PostGIS real de este proyecto, <c>&lt;db&gt;_webapi</c>, a partir de <c>TRAMOS_PRUEBAS_DB</c>: la borra,
/// la crea y la migra (R-01, R-02). Vive en un espacio de nombres hijo para no alcanzar a las pruebas que no usan
/// la base (<c>SuperficieTests</c>, <c>CatalogoDeSuperficiesTests</c>).
/// </summary>
[SetUpFixture]
public class BaseDeLaApi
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

        var propia = new NpgsqlConnectionStringBuilder(original);
        propia.Database = (string.IsNullOrWhiteSpace(propia.Database) ? "tramos_pruebas" : propia.Database) + "_webapi";

        // DROP/CREATE DATABASE fuerzan un checkpoint: en un servidor cargado superan los 30 s por omisión de Npgsql.
        var mantenimiento = new NpgsqlConnectionStringBuilder(original) { Database = "postgres", Pooling = false, CommandTimeout = 300 };
        await using (var conexion = new NpgsqlConnection(mantenimiento.ConnectionString))
        {
            await conexion.OpenAsync();
            await using (var borrar = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{propia.Database}\" WITH (FORCE)", conexion))
                await borrar.ExecuteNonQueryAsync();
            await using (var crear = new NpgsqlCommand($"CREATE DATABASE \"{propia.Database}\"", conexion))
                await crear.ExecuteNonQueryAsync();
        }

        _cadena = propia.ConnectionString;
        await using var contexto = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>().UseNpgsql(Cadena).Options);
        await contexto.Database.MigrateAsync();
    }
}

/// <summary>La API en proceso, sin puerto, contra la base de <see cref="BaseDeLaApi"/> y con la clave de prueba.</summary>
public sealed class FabricaDeLaApi : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Tramos", BaseDeLaApi.Cadena);
        builder.UseSetting("Autenticacion:ClaveDeFirma", Tokens.ClaveDePrueba);
    }

    public HttpClient CrearCliente(string? token = null)
    {
        var cliente = CreateClient();
        if (token is not null)
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }

    // bacheos referencia a tramos: PostgreSQL no trunca tramos sin truncarla también (002 R-01).
    public static Task VaciarAsync() => EjecutarAsync("TRUNCATE bacheos, tramos, rutas");

    /// <summary>Cambia el estado directo en la base, para preparar datos sin depender del marcado reparado.</summary>
    public static Task CambiarEstadoDeBacheoAsync(Guid id, string estado) =>
        EjecutarAsync("UPDATE bacheos SET estado = @estado WHERE id = @id",
            new NpgsqlParameter("estado", estado), new NpgsqlParameter("id", id));

    /// <summary>Todas las columnas de <c>bacheos</c>, leídas directo de la base (no por la API).</summary>
    public static async Task<IReadOnlyList<FilaDeBacheo>> LeerBacheosAsync()
    {
        await using var conexion = new NpgsqlConnection(BaseDeLaApi.Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT id, tramo_codigo, progresiva, area, estado, fecha_alta, autor_alta, fecha_modificacion, autor_modificacion " +
            "FROM bacheos ORDER BY progresiva, fecha_alta", conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        var filas = new List<FilaDeBacheo>();
        while (await lector.ReadAsync())
            filas.Add(new FilaDeBacheo(
                lector.GetGuid(0), lector.GetString(1), lector.GetDecimal(2), lector.GetDecimal(3), lector.GetString(4),
                lector.GetFieldValue<DateTimeOffset>(5), lector.GetString(6),
                lector.IsDBNull(7) ? null : lector.GetFieldValue<DateTimeOffset>(7),
                lector.IsDBNull(8) ? null : lector.GetString(8)));
        return filas;
    }

    public static async Task AgregarRutasAsync(params string[] codigos)
    {
        foreach (var codigo in codigos)
            await EjecutarAsync("INSERT INTO rutas (codigo) VALUES (@codigo)", new NpgsqlParameter("codigo", codigo));
    }

    /// <summary>Todas las columnas de <c>tramos</c>, leídas directo de la base (no por la API).</summary>
    public static async Task<IReadOnlyList<FilaDeTramo>> LeerTramosAsync()
    {
        await using var conexion = new NpgsqlConnection(BaseDeLaApi.Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(
            "SELECT id, codigo, ruta_codigo, superficie, progresiva_inicial, progresiva_final, fecha_alta, autor_alta " +
            "FROM tramos ORDER BY codigo", conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        var filas = new List<FilaDeTramo>();
        while (await lector.ReadAsync())
            filas.Add(new FilaDeTramo(
                lector.GetGuid(0), lector.GetString(1), lector.GetString(2), lector.GetString(3),
                lector.GetDecimal(4), lector.GetDecimal(5), lector.GetFieldValue<DateTimeOffset>(6), lector.GetString(7)));
        return filas;
    }

    private static async Task EjecutarAsync(string sql, params NpgsqlParameter[] parametros)
    {
        await using var conexion = new NpgsqlConnection(BaseDeLaApi.Cadena);
        await conexion.OpenAsync();
        await using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        await comando.ExecuteNonQueryAsync();
    }
}

public sealed record FilaDeTramo(
    Guid Id, string Codigo, string RutaCodigo, string Superficie,
    decimal ProgresivaInicial, decimal ProgresivaFinal, DateTimeOffset FechaAlta, string AutorAlta);

public sealed record FilaDeBacheo(
    Guid Id, string TramoCodigo, decimal Progresiva, decimal Area, string Estado,
    DateTimeOffset FechaAlta, string AutorAlta, DateTimeOffset? FechaModificacion, string? AutorModificacion);
