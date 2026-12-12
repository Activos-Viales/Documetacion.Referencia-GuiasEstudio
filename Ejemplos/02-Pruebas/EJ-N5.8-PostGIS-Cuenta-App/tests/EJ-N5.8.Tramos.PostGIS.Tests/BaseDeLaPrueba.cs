using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application.AltaDeTramo;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.PostGIS.Tests;

/// <summary>
/// La base de las pruebas y las piezas de la aplicación con que se escribe en ella.
///
/// La conexión sale de la variable propia de las pruebas con base, ConnectionStrings__TramosPruebas, nunca de la de la
/// API. En compose.yaml apunta a la cuenta de la aplicación, tramos_app: la prueba escribe con la misma cuenta y los
/// mismos permisos que la API. Sin la variable, las pruebas quedan ignoradas, no fallan.
/// </summary>
public static class BaseDeLaPrueba
{
    public const string Variable = "ConnectionStrings__TramosPruebas";

    public static string Conexion()
    {
        var conexion = Environment.GetEnvironmentVariable(Variable) ?? "";
        if (conexion == "")
            Assert.Ignore($"Sin base: falta la variable {Variable}.");
        return conexion;
    }

    /// <summary>El contexto de la aplicación, con el interceptor que anota el autor: el que registra AddInfrastructure.</summary>
    public static TramosDbContext Contexto(string conexion, string autor) =>
        new(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(conexion)
            .AddInterceptors(new AutorInterceptor(new AutorFijo(autor)))
            .Options);

    /// <summary>El alta de un tramo por el caso de uso, con los adaptadores reales, como la hace la API.</summary>
    public static async Task<Guid> DarDeAltaAsync(string conexion, string autor, string codigo,
        decimal origenKm, decimal destinoKm, Superficie superficie = Superficie.Pavimentada)
    {
        await using var db = Contexto(conexion, autor);
        var alta = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        return await alta.Handle(new AltaDeTramoCommand(codigo, superficie, origenKm, destinoKm));
    }

    public static async Task<NpgsqlConnection> AbrirAsync(string conexion)
    {
        var c = new NpgsqlConnection(conexion);
        await c.OpenAsync();
        return c;
    }

    /// <summary>La hora del servidor de la base, en el instante en que se pregunta (clock_timestamp, no now()).</summary>
    public static async Task<DateTimeOffset> RelojDeLaBaseAsync(string conexion)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand("SELECT clock_timestamp()", c);
        await using var fila = await cmd.ExecuteReaderAsync();
        await fila.ReadAsync();
        // Npgsql entrega timestamptz como DateTime en UTC; se lee como DateTimeOffset para compararla con las columnas.
        return fila.GetFieldValue<DateTimeOffset>(0);
    }

    /// <summary>Las cuatro columnas de la trazabilidad del tramo, leídas con SQL: la API no las publica.</summary>
    public static async Task<Trazabilidad> TrazabilidadAsync(string conexion, string codigo)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand("""
            SELECT "AutorDelAlta", "FechaDeAlta", "AutorDeLaModificacion", "FechaDeModificacion"
            FROM "Tramos" WHERE "Codigo" = @codigo
            """, c);
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var fila = await cmd.ExecuteReaderAsync();
        if (!await fila.ReadAsync())
            throw new InvalidOperationException($"No hay ningún tramo {codigo} en la base.");
        return new Trazabilidad(fila.GetString(0), fila.GetFieldValue<DateTimeOffset>(1),
            fila.GetString(2), fila.GetFieldValue<DateTimeOffset>(3));
    }

    public static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}

public record Trazabilidad(string AutorDelAlta, DateTimeOffset FechaDeAlta,
    string AutorDeLaModificacion, DateTimeOffset FechaDeModificacion)
{
    public override string ToString() =>
        $"AutorDelAlta = {AutorDelAlta}, FechaDeAlta = {FechaDeAlta:O}, " +
        $"AutorDeLaModificacion = {AutorDeLaModificacion}, FechaDeModificacion = {FechaDeModificacion:O}";
}
