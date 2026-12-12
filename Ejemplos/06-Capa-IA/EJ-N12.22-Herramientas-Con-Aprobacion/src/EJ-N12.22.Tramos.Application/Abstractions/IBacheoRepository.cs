using Tramos.Domain;

namespace Tramos.Application.Abstractions;

/// <summary>El repositorio no valida: las reglas están en el dominio y en los casos de uso. Por eso no es una herramienta.</summary>
public interface IBacheoRepository
{
    Task<IReadOnlyList<Bacheo>> ListarPorTramoAsync(string codigoDeTramo, CancellationToken cancellationToken = default);
    Task AgregarAsync(Bacheo bacheo, CancellationToken cancellationToken = default);
}
