using Tramos.Domain;

namespace Tramos.Application.Tests;

/// <summary>
/// Doble de prueba del puerto del tramo: guarda los tramos en una lista, en memoria. Es el de EJ-N4.20 (con la baja)
/// más GetByCodigoAsync, el de EJ-N4.11: implementa el puerto de ID-1, que junta las dos porciones.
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

    /// <summary>Los Id de los tramos que tienen bacheos, para probar la regla de la baja.</summary>
    public HashSet<Guid> ConBacheos { get; } = new();

    public Task<bool> TieneBacheosAsync(Guid id, CancellationToken ct = default) => Task.FromResult(ConBacheos.Contains(id));

    public void Remove(Tramo tramo) => Guardados.Remove(tramo);
}
