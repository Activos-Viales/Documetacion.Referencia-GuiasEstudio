using Contraste.Domain;
using Npgsql;

namespace Contraste.Infrastructure.Dao;

/// <summary>
/// El DAO del bacheo. Las mismas dos firmas que el del tramo: sin transacción, o con la de quien llama.
/// </summary>
public class BacheoDao(NpgsqlDataSource fuente)
{
    private const string Insertar =
        """INSERT INTO "Bacheos" ("Id", "TramoId", "ProgresivaKm", "AreaM2", "Estado") VALUES ($1, $2, $3, $4, $5)""";

    // ---- Sin transacción: abre su conexión, y la base confirma el INSERT apenas termina.
    public async Task InsertarAsync(Bacheo bacheo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        Bitacora.Dao("INSERT INTO \"Bacheos\" …   (conexión propia, sin transacción)");
        await EjecutarAsync(bacheo, conexion, null);
    }

    // ---- Con la transacción propagada: la firma cambia, y cada llamada lleva la conexión y la transacción.
    public async Task InsertarAsync(Bacheo bacheo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        Bitacora.Dao("INSERT INTO \"Bacheos\" …   (conexión del servicio, "
                     + (transaccion is null ? "sin pasarle la transacción)" : "con su transacción)"));
        await EjecutarAsync(bacheo, conexion, transaccion);
    }

    private static async Task EjecutarAsync(Bacheo bacheo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Insertar, conexion, transaccion);
        orden.Parameters.AddWithValue(bacheo.Id);
        orden.Parameters.AddWithValue(bacheo.TramoId);
        orden.Parameters.AddWithValue(bacheo.ProgresivaKm);
        orden.Parameters.AddWithValue(bacheo.AreaM2);
        orden.Parameters.AddWithValue((int)bacheo.Estado);
        await orden.ExecuteNonQueryAsync();
    }
}
