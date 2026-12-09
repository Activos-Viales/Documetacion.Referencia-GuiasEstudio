using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Repositories;

/// <summary>
/// El adaptador del puerto IBacheoRepository sobre EF Core: el de EJ-N4.11 más GetByIdAsync, para la modificación
/// (HC-6). Como TramoRepository, prepara y no confirma: confirma el caso de uso, con IUnidadDeTrabajo.
/// </summary>
public class BacheoRepository : IBacheoRepository
{
    private readonly TramosDbContext _context;

    public BacheoRepository(TramosDbContext context) => _context = context;

    public async Task AddAsync(Bacheo bacheo, CancellationToken ct = default) =>
        await _context.Bacheos.AddAsync(bacheo, ct);

    // Con seguimiento (sin AsNoTracking): el contexto ve el cambio que haga el dominio y lo guarda al confirmar.
    // El tramo no se trae: corregir el área o el estado no lo necesita.
    public Task<Bacheo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Bacheos.FirstOrDefaultAsync(b => b.Id == id, ct);
}
