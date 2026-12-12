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

    Task AddAsync(Tramo tramo, CancellationToken ct = default);

    /// <summary>¿Tiene bacheos el tramo? Un tramo con bacheos no se da de baja (diccionario de datos v1).</summary>
    Task<bool> TieneBacheosAsync(Guid id, CancellationToken ct = default);

    /// <summary>Prepara la baja del tramo. No confirma: confirma el caso de uso.</summary>
    void Remove(Tramo tramo);
}
