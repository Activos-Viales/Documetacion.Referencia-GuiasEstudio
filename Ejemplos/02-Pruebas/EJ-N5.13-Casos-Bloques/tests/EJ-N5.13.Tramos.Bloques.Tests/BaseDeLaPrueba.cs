using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tramos.Application;
using Tramos.Application.AltaDeTramo;
using Tramos.Infrastructure.Persistence;
using Tramos.Infrastructure.Persistence.Consultas;
using Tramos.Infrastructure.Persistence.Repositories;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Bloques.Tests;

/// <summary>
/// La base de las pruebas de los Bloques y una conexión por cuenta: la de la aplicación, la del técnico que edita desde
/// QGIS y la de consulta. Cada una sale de su propia variable, nunca de la de la API. Sin la variable, las pruebas que
/// la usan quedan ignoradas, no fallan.
/// </summary>
public static class BaseDeLaPrueba
{
    public const string App = "ConnectionStrings__TramosPruebas";               // tramos_app, la misma de EJ-N5.8
    public const string Tecnico = "ConnectionStrings__TramosPruebasTecnico";    // tramos_tecnico, la vía de QGIS
    public const string Consulta = "ConnectionStrings__TramosPruebasConsulta";  // tramos_consulta, sólo lee

    // Líneas en EPSG:4326, ILUSTRATIVAS, como las de EJ-N9.5. El límite de la provincia de ejemplo es el rectángulo
    // de -58.6 a -58.2 de longitud y de -34.8 a -34.4 de latitud (src/capa-y-reglas.sql de EJ-N9.5).
    public const string LineaAdentro = "ST_GeomFromText('LINESTRING(-58.45 -34.5, -58.42 -34.55)', 4326)";
    public const string OtraLineaAdentro = "ST_GeomFromText('LINESTRING(-58.44 -34.5, -58.41 -34.56)', 4326)";
    public const string LineaQueSale = "ST_GeomFromText('LINESTRING(-58.35 -34.62, -58.5 -34.64, -58.65 -34.66)', 4326)";

    public static string Conexion(string variable)
    {
        var conexion = Environment.GetEnvironmentVariable(variable) ?? "";
        if (conexion == "")
            Assert.Ignore($"Sin base: falta la variable {variable}.");
        return conexion;
    }

    public static async Task<NpgsqlConnection> AbrirAsync(string conexion)
    {
        var c = new NpgsqlConnection(conexion);
        await c.OpenAsync();
        return c;
    }

    /// <summary>Una orden que tiene que quedar hecha: se confirma y devuelve las filas que tocó.</summary>
    public static async Task<int> EjecutarAsync(string conexion, string orden)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand(orden, c);
        var filas = await cmd.ExecuteNonQueryAsync();
        Linea($"{orden.Trim()} → {filas} filas");
        return filas;
    }

    /// <summary>Un solo valor, leído con la cuenta de la conexión.</summary>
    public static async Task<T> LeerAsync<T>(string conexion, string consulta)
    {
        await using var c = await AbrirAsync(conexion);
        await using var cmd = new NpgsqlCommand(consulta, c);
        await using var fila = await cmd.ExecuteReaderAsync();
        if (!await fila.ReadAsync())
            throw new InvalidOperationException($"La consulta no devolvió filas: {consulta}");
        var valor = fila.GetFieldValue<T>(0);
        Linea($"{consulta.Trim()} → {valor}");
        return valor;
    }

    /// <summary>
    /// Un intento que la base tiene que rechazar. Va en una transacción que se deshace siempre: si la base lo acepta, la
    /// prueba falla y la base no queda cambiada. Devuelve el error de la base, o null si lo aceptó.
    /// </summary>
    public static async Task<PostgresException?> IntentarAsync(string conexion, string orden)
    {
        await using var c = await AbrirAsync(conexion);
        await using var transaccion = await c.BeginTransactionAsync();
        await using var cmd = new NpgsqlCommand(orden, c, transaccion);
        try
        {
            var filas = await cmd.ExecuteNonQueryAsync();
            Linea($"{orden.Trim()} → la base lo aceptó: {filas} filas (se deshace)");
            return null;
        }
        catch (PostgresException error)
        {
            Linea($"{orden.Trim()} → SqlState {error.SqlState}: {error.MessageText}");
            return error;
        }
        finally
        {
            await transaccion.RollbackAsync();
        }
    }

    /// <summary>El alta de un tramo por el caso de uso de la aplicación, con los adaptadores reales, como la hace la API.</summary>
    public static async Task<Guid> DarDeAltaAsync(string conexion, string autor, string codigo,
        decimal origenKm, decimal destinoKm)
    {
        await using var db = new TramosDbContext(new DbContextOptionsBuilder<TramosDbContext>()
            .UseNpgsql(conexion)
            .AddInterceptors(new AutorInterceptor(new AutorFijo(autor)))
            .Options);
        var alta = new AltaDeTramoHandler(new TramoRepository(db), new ConsultaDeRutas(db), new UnidadDeTrabajo(db));
        var id = await alta.Handle(new AltaDeTramoCommand(codigo, Tramos.Domain.Superficie.Pavimentada, origenKm, destinoKm));
        Linea($"alta de {codigo} por la aplicación, a nombre de {autor} → {id}");
        return id;
    }

    public static void Linea(string texto) => TestContext.Out.WriteLine(texto);
}

/// <summary>
/// El autor que manda la aplicación: en la API lo da la persona de la sesión (EJ-N3.15); aquí lo dice la prueba.
/// Nombres ILUSTRATIVOS.
/// </summary>
public class AutorFijo(string nombreDeCuenta) : IAutorActual
{
    public string NombreDeCuenta { get; } = nombreDeCuenta;
}
