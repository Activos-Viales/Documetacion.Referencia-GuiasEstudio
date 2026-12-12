using Tramos.Application.Bacheos;

namespace Tramos.Application.Abstractions;

/// <summary>
/// Puerto propio de Application: «de este texto, ¿qué bacheo se quiere anotar?».
/// El modelo, el prompt y el proveedor son detalle de quien lo implementa (Infrastructure/AI).
/// Devuelve null cuando no hay interpretación posible.
/// </summary>
public interface IExtractorDeBacheo
{
    Task<PropuestaDeBacheo?> ExtraerAsync(string texto, CancellationToken cancellationToken = default);
}
