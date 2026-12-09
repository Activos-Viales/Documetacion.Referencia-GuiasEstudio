using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Caso de uso: consultar tramos por identificador, por código y por ruta (FR-011, FR-021, FR-012).</summary>
public sealed class ConsultarTramos(IRepositorioDeTramos tramos)
{
    /// <summary>El tramo, o nulo si no existe (404).</summary>
    public Task<Tramo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default) =>
        tramos.ObtenerAsync(id, cancelacion);

    /// <summary>
    /// El tramo con ese código, normalizado como el del alta. Si el código no tiene el formato de un código de tramo no
    /// puede haber tramo: devuelve nulo sin consultar el repositorio (CA-3.8, R-24).
    /// </summary>
    public async Task<Tramo?> ObtenerPorCodigoAsync(string? codigo, CancellationToken cancelacion = default) =>
        CodigoDeTramo.TryCrear(codigo, out var tramo, out _)
            ? await tramos.ObtenerPorCodigoAsync(tramo, cancelacion)
            : null;

    /// <summary>
    /// Los tramos de la ruta por progresiva de origen. El código se normaliza como el del alta; si no es un código de
    /// ruta, o la ruta no existe, la lista queda vacía (R-16).
    /// </summary>
    public async Task<IReadOnlyList<Tramo>> ListarDeRutaAsync(string? codigoRuta, CancellationToken cancelacion = default) =>
        CodigoDeRuta.TryCrear(codigoRuta, out var ruta)
            ? await tramos.ListarDeRutaAsync(ruta, cancelacion)
            : [];
}
