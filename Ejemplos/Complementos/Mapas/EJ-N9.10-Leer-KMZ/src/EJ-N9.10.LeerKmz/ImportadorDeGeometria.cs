using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using Npgsql;

namespace LeerKmz;

public enum ResultadoDeImportacion { Cargada, YaTeniaGeometria, TramoInexistente }

/// <summary>
/// Completa la geometría de un tramo que no la tiene, sin reemplazar nunca una existente.
/// El autor y la fecha no los pone el código: la base los toma de la cuenta que escribe.
/// </summary>
public sealed class ImportadorDeGeometria(NpgsqlDataSource datos)
{
    public async Task<ResultadoDeImportacion> ImportarAsync(string codigo, LineString linea, CancellationToken ct = default)
    {
        var wkt = new WKTWriter(2).Write(linea);   // dos dimensiones: sin altura

        // «AND geometria IS NULL»: la regla «nunca reemplazar» la cumple la misma orden, no una lectura previa.
        await using (var cambiar = datos.CreateCommand(
            "UPDATE tramo SET geometria = ST_GeomFromText(@wkt, 4326) WHERE codigo = @codigo AND geometria IS NULL"))
        {
            cambiar.Parameters.AddWithValue("wkt", wkt);
            cambiar.Parameters.AddWithValue("codigo", codigo);
            if (await cambiar.ExecuteNonQueryAsync(ct) == 1)
                return ResultadoDeImportacion.Cargada;
        }

        await using var buscar = datos.CreateCommand("SELECT 1 FROM tramo WHERE codigo = @codigo");
        buscar.Parameters.AddWithValue("codigo", codigo);
        return await buscar.ExecuteScalarAsync(ct) is null
            ? ResultadoDeImportacion.TramoInexistente
            : ResultadoDeImportacion.YaTeniaGeometria;
    }
}
