using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>Doble de prueba del puerto del bacheo: guarda los bacheos en una lista, en memoria.</summary>
public class FakeBacheoRepository : IBacheoRepository
{
    public List<Bacheo> Guardados { get; } = new();

    public Task AddAsync(Bacheo bacheo, CancellationToken ct = default)
    {
        Guardados.Add(bacheo);
        return Task.CompletedTask;
    }
}
