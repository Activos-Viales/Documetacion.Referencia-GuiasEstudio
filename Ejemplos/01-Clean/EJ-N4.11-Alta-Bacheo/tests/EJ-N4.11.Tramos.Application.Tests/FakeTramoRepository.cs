using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>
/// Doble de prueba del puerto: guarda los tramos en una lista, en memoria.
/// Vive en el proyecto de pruebas, no en Infrastructure: no hay base que levantar.
/// </summary>
public class FakeTramoRepository : ITramoRepository
{
    public List<Tramo> Guardados { get; } = new();

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Guardados.FirstOrDefault(t => t.Id == id));

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        Task.FromResult(Guardados.Any(t => t.Codigo == codigo));

    public Task<Tramo?> GetByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        Task.FromResult(Guardados.FirstOrDefault(t => t.Codigo == codigo));

    public Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        Guardados.Add(tramo);
        return Task.CompletedTask;
    }
}
