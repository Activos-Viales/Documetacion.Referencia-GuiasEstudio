using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Los tramos guardados de la red. Lo implementa Infrastructure.</summary>
public interface IRepositorioDeTramos
{
    Task<bool> ExisteCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default);

    /// <summary>
    /// Guarda el tramo. Si otra alta guardó el mismo código antes (altas simultáneas), devuelve
    /// <see cref="ResultadoDeGuardado.CodigoDuplicado"/> en vez de lanzar (FR-009, R-07).
    /// </summary>
    Task<ResultadoDeGuardado> AgregarAsync(Tramo tramo, CancellationToken cancelacion = default);

    Task<Tramo?> ObtenerAsync(Guid id, CancellationToken cancelacion = default);

    /// <summary>El tramo con ese código ya normalizado, o nulo (FR-021).</summary>
    Task<Tramo?> ObtenerPorCodigoAsync(CodigoDeTramo codigo, CancellationToken cancelacion = default);

    /// <summary>Los tramos de la ruta por progresiva de origen ascendente y, en empate, por código (R-16).</summary>
    Task<IReadOnlyList<Tramo>> ListarDeRutaAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default);
}

public enum ResultadoDeGuardado
{
    Guardado,
    CodigoDuplicado,
}
