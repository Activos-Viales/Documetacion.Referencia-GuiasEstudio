using Tramos.Application;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// Confirmar es guardar lo que el contexto viene siguiendo: una sola llamada a SaveChangesAsync, que manda
/// todos los INSERT y UPDATE pendientes en una transacción. Es el mismo contexto (Scoped, uno por pedido) que
/// usó el repositorio, porque el contenedor da la misma instancia dentro de un pedido.
/// </summary>
public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly TramosDbContext _context;

    public UnidadDeTrabajo(TramosDbContext context) => _context = context;

    public Task<int> ConfirmarAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
