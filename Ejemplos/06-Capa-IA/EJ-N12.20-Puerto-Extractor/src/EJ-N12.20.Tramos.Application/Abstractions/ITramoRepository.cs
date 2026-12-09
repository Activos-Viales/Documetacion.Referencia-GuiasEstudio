using Tramos.Domain;

namespace Tramos.Application.Abstractions;

public interface ITramoRepository
{
    Task<Tramo?> BuscarPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
}
