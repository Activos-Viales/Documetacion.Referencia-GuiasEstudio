using Contraste.Domain;
using Npgsql;

namespace Contraste.Infrastructure.Dao;

/// <summary>
/// El DAO del tramo: una clase por tabla, con el SQL escrito a mano sobre Npgsql. No arma la consulta,
/// no sigue los cambios y no confirma nada: ejecuta lo que se le pide y materializa lo que lee.
/// Cada operación tiene dos firmas: sin transacción (abre su propia conexión y la base confirma sola cada orden)
/// y con la conexión y la transacción de quien la llama (la transacción propagada).
/// </summary>
public class TramoDao(NpgsqlDataSource fuente)
{
    private const string Leer =
        """SELECT "Id", "Codigo", "RutaCodigo", "Superficie", "ProgresivaOrigenKm", "ProgresivaDestinoKm" FROM "Tramos" WHERE "Id" = $1""";

    private const string Completar =
        """UPDATE "Tramos" SET "Codigo" = $1, "RutaCodigo" = $2 WHERE "Id" = $3""";

    // ---- Sin transacción: cada método abre y cierra su conexión.

    public async Task<Tramo?> ObtenerAsync(Guid id)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        return await ObtenerAsync(id, conexion, null);
    }

    public async Task CompletarAsync(Tramo tramo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        Bitacora.Dao("UPDATE \"Tramos\" SET \"Codigo\" …   (conexión propia, sin transacción)");
        await EjecutarCompletarAsync(tramo, conexion, null);
    }

    // ---- Con la transacción propagada: la conexión y la transacción son de quien llama.

    public async Task<Tramo?> ObtenerAsync(Guid id, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Leer, conexion, transaccion);
        orden.Parameters.AddWithValue(id);
        await using var fila = await orden.ExecuteReaderAsync();
        if (!await fila.ReadAsync())
            return null;
        return Tramo.DesdeLaBase(
            fila.GetGuid(0),
            fila.IsDBNull(1) ? null : fila.GetString(1),
            fila.IsDBNull(2) ? null : fila.GetString(2),
            (Superficie)fila.GetInt32(3),
            fila.GetDecimal(4),
            fila.GetDecimal(5));
    }

    public async Task CompletarAsync(Tramo tramo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        Bitacora.Dao("UPDATE \"Tramos\" SET \"Codigo\" …   (conexión del servicio, "
                     + (transaccion is null ? "sin pasarle la transacción)" : "con su transacción)"));
        await EjecutarCompletarAsync(tramo, conexion, transaccion);
    }

    private static async Task EjecutarCompletarAsync(Tramo tramo, NpgsqlConnection conexion, NpgsqlTransaction? transaccion)
    {
        await using var orden = new NpgsqlCommand(Completar, conexion, transaccion);
        orden.Parameters.AddWithValue(tramo.Codigo!);
        orden.Parameters.AddWithValue(tramo.RutaCodigo!);
        orden.Parameters.AddWithValue(tramo.Id);
        await orden.ExecuteNonQueryAsync();
    }
}
