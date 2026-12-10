using Microsoft.Extensions.DependencyInjection;
using NetTopologySuite.Geometries;
using Npgsql;
using Tramos.Capa;

namespace Tramos.Infrastructure.Id3;

/// <summary>Lo que la API entrega al mapa: el GeoJSON de la capa y los tramos que no tienen dibujo (no entran).</summary>
public sealed record CapaLeida(string GeoJson, IReadOnlyList<string> SinDibujo);

/// <summary>
/// La capa publicada (la vista capa_tramos de EJ-N9.5), leída con la cuenta de consulta: con ella la API no puede
/// cambiar nada, y lo que se publica lo decide la base (sin bajas, con la regla de la provincia). Es la lectura de la
/// API de EJ-N9.I, puesta detrás de la sesión del sistema.
/// </summary>
public sealed class CapaPublicada(NpgsqlDataSource fuente)
{
    public async Task<CapaLeida> LeerAsync(CancellationToken cancelacion = default)
    {
        var tramos = new List<TramoPublicado>();
        var sinDibujo = new List<string>();
        await using var orden = fuente.CreateCommand("""
            SELECT "Id", "Codigo", "Superficie", "Incompleto", "LargoDelDibujoM", "Geometria"
            FROM capa_tramos
            ORDER BY "Codigo" NULLS LAST, "Id"
            """);
        await using var fila = await orden.ExecuteReaderAsync(cancelacion);
        while (await fila.ReadAsync(cancelacion))
        {
            var id = fila.GetGuid(0);
            var codigo = fila.IsDBNull(1) ? null : fila.GetString(1);
            if (fila.IsDBNull(5))
            {
                sinDibujo.Add(codigo ?? id.ToString());   // GeoJSON no tiene una línea vacía que el mapa sepa dibujar
                continue;
            }
            tramos.Add(new TramoPublicado(
                id, codigo,
                fila.IsDBNull(2) ? null : fila.GetString(2),
                fila.GetBoolean(3),
                (double)fila.GetDecimal(4),
                fila.GetFieldValue<LineString>(5)));
        }
        // En la base del caso el bacheo todavía no tiene geometría: la capa sale sólo con tramos.
        return new CapaLeida(CapaGeoJson.Serializar(tramos, []), sinDibujo);
    }
}

public static class RegistroDeLaCapa
{
    /// <summary>En Program.cs: la cadena «Capa» es la de la cuenta de consulta, otra que la de la aplicación.</summary>
    public static IServiceCollection AddCapaPublicada(this IServiceCollection servicios, string? cadenaDeConexion)
    {
        var fuente = new NpgsqlDataSourceBuilder(cadenaDeConexion ?? throw new InvalidOperationException(
            "Falta la cadena de conexión «Capa» (variable de entorno ConnectionStrings__Capa)."));
        fuente.UseNetTopologySuite();   // "Geometria" llega como LineString de NetTopologySuite, con SRID 4326
        return servicios.AddSingleton(new CapaPublicada(fuente.Build()));
    }
}
