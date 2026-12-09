using Contraste.Domain;
using Contraste.Infrastructure.Dao;
using Npgsql;

namespace Contraste.Application;

/// <summary>
/// El alta de un bacheo que, en el mismo acto, completa su tramo (le pone el código): dos escrituras en dos
/// tablas, primero el INSERT del bacheo y después el UPDATE del tramo. Cuatro formas de hacerla con el DAO.
///
/// La tensión de la transacción propagada se ve en las directivas using de este archivo: el servicio, que es de la capa de
/// aplicación, abre la transacción, y para abrirla necesita una NpgsqlConnection, que es de Infrastructure.
/// </summary>
public class AltasConDao(NpgsqlDataSource fuente, TramoDao tramos, BacheoDao bacheos)
{
    /// <summary>A · Sin transacción: cada DAO abre su conexión y la base confirma cada orden apenas termina.</summary>
    public async Task SinTransaccionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        var tramo = await tramos.ObtenerAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
        var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
        tramo.Completar(codigo);

        await bacheos.InsertarAsync(bacheo);   // primera escritura: queda confirmada
        await tramos.CompletarAsync(tramo);    // segunda escritura: si falla, la primera ya no se deshace
    }

    /// <summary>
    /// B · Con la transacción propagada: el servicio abre la conexión y la transacción, se las pasa a cada DAO,
    /// y confirma una vez al final. Si algo falla antes del Commit, la deshace entera.
    /// </summary>
    public async Task ConTransaccionPropagadaAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        Bitacora.Servicio("BEGIN: abre la conexión y la transacción");
        try
        {
            var tramo = await tramos.ObtenerAsync(tramoId, conexion, transaccion)
                        ?? throw new DomainException("El tramo no existe.");
            var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
            tramo.Completar(codigo);

            await bacheos.InsertarAsync(bacheo, conexion, transaccion);
            await tramos.CompletarAsync(tramo, conexion, transaccion);

            await transaccion.CommitAsync();
            Bitacora.Servicio("COMMIT");
        }
        catch
        {
            await transaccion.RollbackAsync();
            Bitacora.Servicio("ROLLBACK");
            throw;
        }
    }

    /// <summary>
    /// B-1 · El servicio abre la transacción, pero a los DAO les pasa la conexión y no la transacción (null).
    /// ¿Quién confirma? Es lo que mide esta variante.
    /// </summary>
    public async Task OlvidaLaTransaccionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        Bitacora.Servicio("BEGIN: abre la conexión y la transacción");
        try
        {
            var tramo = await tramos.ObtenerAsync(tramoId, conexion, null)
                        ?? throw new DomainException("El tramo no existe.");
            var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
            tramo.Completar(codigo);

            await bacheos.InsertarAsync(bacheo, conexion, null);   // olvido: no le pasa la transacción
            await tramos.CompletarAsync(tramo, conexion, null);    // olvido: tampoco aquí

            await transaccion.CommitAsync();
            Bitacora.Servicio("COMMIT");
        }
        catch
        {
            await transaccion.RollbackAsync();
            Bitacora.Servicio("ROLLBACK");
            throw;
        }
    }

    /// <summary>
    /// B-2 · El servicio abre la transacción, pero llama a la firma sin transacción del DAO del bacheo, que abre
    /// su propia conexión. El tramo sí va con la transacción.
    /// </summary>
    public async Task OlvidaLaConexionAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        await using var transaccion = await conexion.BeginTransactionAsync();
        Bitacora.Servicio("BEGIN: abre la conexión y la transacción");
        try
        {
            var tramo = await tramos.ObtenerAsync(tramoId, conexion, transaccion)
                        ?? throw new DomainException("El tramo no existe.");
            var bacheo = Bacheo.Crear(tramo, progresivaKm, areaM2);
            tramo.Completar(codigo);

            await bacheos.InsertarAsync(bacheo);                       // olvido: otra conexión, otra transacción
            await tramos.CompletarAsync(tramo, conexion, transaccion);

            await transaccion.CommitAsync();
            Bitacora.Servicio("COMMIT");
        }
        catch
        {
            await transaccion.RollbackAsync();
            Bitacora.Servicio("ROLLBACK");
            throw;
        }
    }

    /// <summary>
    /// D · El acto en la base: una sola orden, CALL al procedimiento, que valida, bloquea, escribe las dos tablas
    /// y asienta. El programa no abre ninguna transacción.
    /// </summary>
    public async Task EnLaBaseAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var conexion = await fuente.OpenConnectionAsync();
        await using var orden = new NpgsqlCommand(
            "CALL registrar_bacheo_y_completar_tramo($1, $2, $3, $4, $5)", conexion);
        orden.Parameters.AddWithValue(Guid.NewGuid());
        orden.Parameters.AddWithValue(tramoId);
        orden.Parameters.AddWithValue(progresivaKm);
        orden.Parameters.AddWithValue(areaM2);
        orden.Parameters.AddWithValue(codigo);
        Bitacora.Dao("CALL registrar_bacheo_y_completar_tramo(…)   (conexión propia, sin transacción del programa)");
        await orden.ExecuteNonQueryAsync();
    }
}
