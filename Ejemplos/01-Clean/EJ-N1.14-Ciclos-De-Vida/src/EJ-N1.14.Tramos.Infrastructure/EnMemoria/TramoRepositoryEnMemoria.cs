using Tramos.Domain;

namespace Tramos.Infrastructure.EnMemoria;

/// <summary>
/// El adaptador del puerto ITramoRepository (declarado en Domain). Prepara el alta en la unidad de trabajo del
/// pedido y no confirma: confirma el caso de uso.
/// </summary>
public sealed class TramoRepositoryEnMemoria : ITramoRepository
{
    private readonly AlmacenDeTramos _almacen;
    private readonly UnidadDeTrabajoEnMemoria _unidadDeTrabajo;

    public TramoRepositoryEnMemoria(AlmacenDeTramos almacen, UnidadDeTrabajoEnMemoria unidadDeTrabajo)
    {
        _almacen = almacen;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_almacen.Buscar(id));

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        Task.FromResult(_almacen.ExisteTramo(codigo) || _unidadDeTrabajo.EstaPreparado(codigo));

    public Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        _unidadDeTrabajo.Preparar(tramo);
        return Task.CompletedTask;
    }
}
