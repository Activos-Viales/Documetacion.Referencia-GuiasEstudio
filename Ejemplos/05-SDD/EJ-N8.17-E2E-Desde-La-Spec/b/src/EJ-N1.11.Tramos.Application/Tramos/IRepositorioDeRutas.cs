using Tramos.Domain;

namespace Tramos.Application;

/// <summary>Las rutas de la red. Lo implementa Infrastructure.</summary>
public interface IRepositorioDeRutas
{
    Task<bool> ExisteAsync(CodigoDeRuta ruta, CancellationToken cancelacion = default);
}
