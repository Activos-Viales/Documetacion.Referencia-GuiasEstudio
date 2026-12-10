using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Caso de uso: consultar un bacheo por identificador y el inventario de bacheos de un tramo (FR-016, FR-017).</summary>
public sealed class ConsultarBacheos(IRepositorioDeTramos tramos, IRepositorioDeBacheos bacheos)
{
    /// <summary>La ficha del bacheo, o nula si no existe (404).</summary>
    public Task<FichaDeBacheo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        bacheos.ObtenerAsync(id, cancelacion);

    /// <summary>
    /// Los bacheos del tramo, con el código normalizado como en el alta. Nulo si el código no tiene formato válido (sin
    /// consultar) o si el tramo no existe (404); lista vacía si el tramo existe y no tiene bacheos (R-13).
    /// </summary>
    public async Task<IReadOnlyList<FichaDeBacheo>?> ListarDeTramoAsync(string? codigo, CancellationToken cancelacion = default)
    {
        if (!CodigoDeTramo.TryCrear(codigo, out var tramo, out _))
            return null;
        if (!await tramos.ExisteCodigoAsync(tramo, cancelacion))
            return null;
        return await bacheos.ListarDeTramoAsync(tramo, cancelacion);
    }
}
