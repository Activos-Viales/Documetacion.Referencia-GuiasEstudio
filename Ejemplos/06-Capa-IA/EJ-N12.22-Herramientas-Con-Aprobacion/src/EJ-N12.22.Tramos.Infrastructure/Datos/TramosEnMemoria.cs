using Tramos.Application.Abstractions;
using Tramos.Domain;

namespace Tramos.Infrastructure.Datos;

/// <summary>Los dos tramos del conjunto de ejemplo de las guías (ILUSTRATIVO), en memoria.</summary>
public sealed class TramosEnMemoria : ITramoRepository
{
    private static readonly Tramo[] Tramos =
    [
        new("RN99990020", 0m, 12.5m),
        new("RN99990030", 12.5m, 20m),
    ];

    public Task<Tramo?> BuscarPorCodigoAsync(string codigo, CancellationToken cancellationToken = default) =>
        Task.FromResult(Tramos.FirstOrDefault(t => t.Codigo == codigo));
}
