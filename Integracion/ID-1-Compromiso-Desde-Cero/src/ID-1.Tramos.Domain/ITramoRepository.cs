namespace Tramos.Domain;

/// <summary>
/// Lo que el dominio necesita para guardar y buscar tramos, dicho sin nombrar la base: es un puerto.
/// En ID-1 junta las dos porciones: la baja del ABM del tramo (EJ-N4.20) y la búsqueda por código que usa el alta
/// del bacheo (EJ-N4.11). Cada ejemplo tiene el suyo con la mitad; aquí van las dos mitades juntas.
/// </summary>
public interface ITramoRepository
{
    Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);

    /// <summary>El tramo con ese código, o null si no hay ninguno. Lo usa el alta del bacheo (EJ-N4.11).</summary>
    Task<Tramo?> GetByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default);

    Task AddAsync(Tramo tramo, CancellationToken ct = default);

    /// <summary>¿Tiene bacheos el tramo? Un tramo con bacheos no se da de baja (EJ-N4.20; diccionario de datos v1).</summary>
    Task<bool> TieneBacheosAsync(Guid id, CancellationToken ct = default);

    /// <summary>Prepara la baja del tramo. No confirma: confirma el caso de uso (EJ-N4.20).</summary>
    void Remove(Tramo tramo);
}
