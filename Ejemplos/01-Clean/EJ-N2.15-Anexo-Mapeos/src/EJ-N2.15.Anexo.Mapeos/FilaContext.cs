using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Anexo.Mapeos;

/// <summary>
/// La base de los contextos del anexo: cada fila es un contexto con su propia base de datos
/// (anexo_filaNN) y su propia migración. Tiene constructor sin parámetros para que «dotnet ef»
/// lo encuentre sin un host.
/// </summary>
public abstract class FilaContext : DbContext
{
    /// <summary>El caso de la fila, como lo nombra el anexo.</summary>
    public abstract string Caso { get; }

    public string BaseDeDatos => "anexo_" + GetType().Name.Replace("Context", "").ToLowerInvariant() + Conexion.Sufijo;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql(Conexion.Para(BaseDeDatos), ConfigurarNpgsql);

    /// <summary>Lo que una fila suma al proveedor (la de geometría suma NetTopologySuite).</summary>
    protected virtual void ConfigurarNpgsql(NpgsqlDbContextOptionsBuilder npgsql) { }

    /// <summary>Lo que la fila muestra además de su esquema: datos de prueba, el SQL de una consulta o una falla.</summary>
    public virtual Task DemostrarAsync() => Task.CompletedTask;
}

/// <summary>La conexión al PostgreSQL del ejemplo. ANEXO_PG la cambia; ANEXO_SUFIJO separa las bases de cada corrida.</summary>
public static class Conexion
{
    public static string Servidor =>
        Environment.GetEnvironmentVariable("ANEXO_PG") ?? "Host=localhost;Port=5432;Username=postgres;Password=guias";

    public static string Sufijo => Environment.GetEnvironmentVariable("ANEXO_SUFIJO") ?? "";

    public static string Para(string baseDeDatos) => $"{Servidor};Database={baseDeDatos}";
}
