using Tramos.Application.Abstractions;
using Tramos.Domain;

namespace Tramos.Infrastructure.Datos;

/// <summary>
/// Los cuatro bacheos del enunciado común de la guía 4 (ILUSTRATIVOS), en memoria. Se pierden al reiniciar.
/// </summary>
public sealed class BacheosEnMemoria : IBacheoRepository
{
    private readonly Lock _candado = new();
    private readonly List<Bacheo> _bacheos =
    [
        Bacheo.Existente(Guid.Parse("3f2a7c10-0000-4000-8000-000000000001"), "RN99990020", 3.25m, 1.80m,
            EstadoDeBacheo.Detectado, DateTimeOffset.Parse("2026-11-02T09:15:00-03:00"), "carga.ejemplo"),
        Bacheo.Existente(Guid.Parse("3f2a7c10-0000-4000-8000-000000000002"), "RN99990020", 7.40m, 0.95m,
            EstadoDeBacheo.Detectado, DateTimeOffset.Parse("2026-11-05T11:40:00-03:00"), "carga.ejemplo"),
        Bacheo.Existente(Guid.Parse("3f2a7c10-0000-4000-8000-000000000003"), "RN99990020", 9.10m, 2.30m,
            EstadoDeBacheo.Reparado, DateTimeOffset.Parse("2026-10-20T08:05:00-03:00"), "carga.ejemplo"),
        Bacheo.Existente(Guid.Parse("3f2a7c10-0000-4000-8000-000000000004"), "RN99990030", 15.00m, 1.10m,
            EstadoDeBacheo.Detectado, DateTimeOffset.Parse("2026-11-07T16:30:00-03:00"), "carga.ejemplo"),
    ];

    public Task<IReadOnlyList<Bacheo>> ListarPorTramoAsync(string codigoDeTramo, CancellationToken cancellationToken = default)
    {
        lock (_candado)
            return Task.FromResult<IReadOnlyList<Bacheo>>(_bacheos.Where(b => b.CodigoDeTramo == codigoDeTramo).ToList());
    }

    public Task AgregarAsync(Bacheo bacheo, CancellationToken cancellationToken = default)
    {
        lock (_candado)
            _bacheos.Add(bacheo);
        return Task.CompletedTask;
    }
}
