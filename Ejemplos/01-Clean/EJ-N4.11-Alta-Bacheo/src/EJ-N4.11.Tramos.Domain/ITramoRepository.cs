namespace Tramos.Domain;

/// <summary>
/// Lo que el dominio necesita para guardar y buscar tramos, dicho sin nombrar la base: es un
/// puerto. La implementación vive en Infrastructure; en las pruebas, un repositorio falso.
/// Lo usa el caso de uso del alta (EJ-N1.13).
/// </summary>
public interface ITramoRepository
{
    Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);

    /// <summary>El tramo con ese código, o null si no hay ninguno. Lo usa el alta del bacheo (EJ-N4.11).</summary>
    Task<Tramo?> GetByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);

    Task AddAsync(Tramo tramo, CancellationToken ct = default);
}
