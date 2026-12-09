using Tramos.Application;

namespace Tramos.Infrastructure.Persistence;

/// <summary>
/// El adaptador del puerto IUnidadDeTrabajo: confirma, en una sola llamada a SaveChangesAsync, todo lo que
/// los repositorios dejaron preparado en el mismo contexto. Quién lo llama, y cuándo, lo decide el caso de uso.
/// </summary>
public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly TramosDbContext _context;

    public UnidadDeTrabajo(TramosDbContext context) => _context = context;

    public Task<int> ConfirmarAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
