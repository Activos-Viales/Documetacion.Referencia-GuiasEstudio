using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Repositories;

/// <summary>
/// El adaptador del puerto IBacheoRepository sobre EF Core. Como TramoRepository, prepara y no confirma:
/// confirma el caso de uso, con IUnidadDeTrabajo.
/// </summary>
public class BacheoRepository : IBacheoRepository
{
    private readonly TramosDbContext _context;

    public BacheoRepository(TramosDbContext context) => _context = context;

    public async Task AddAsync(Bacheo bacheo, CancellationToken ct = default) =>
        await _context.Bacheos.AddAsync(bacheo, ct);
}
