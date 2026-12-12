using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>Doble de prueba del puerto del bacheo: el de EJ-N4.11 más GetByIdAsync, para la modificación (HC-6).</summary>
public class FakeBacheoRepository : IBacheoRepository
{
    public List<Bacheo> Guardados { get; } = new();

    public Task AddAsync(Bacheo bacheo, CancellationToken ct = default)
    {
        Guardados.Add(bacheo);
        return Task.CompletedTask;
    }

    public Task<Bacheo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Guardados.FirstOrDefault(b => b.Id == id));
}
