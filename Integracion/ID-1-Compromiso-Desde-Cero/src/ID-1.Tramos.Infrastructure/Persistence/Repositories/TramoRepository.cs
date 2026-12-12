using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Repositories;

/// <summary>
/// El adaptador del puerto ITramoRepository sobre EF Core. Es el de EJ-N4.20 (con la baja) más GetByCodigoAsync, el
/// que suma EJ-N4.11 para el alta del bacheo: ID-1 implementa el puerto que junta las dos porciones.
/// No decide reglas: sólo traduce entre el tramo y lo que se guarda.
/// </summary>
public class TramoRepository : ITramoRepository
{
    private readonly TramosDbContext _context;

    public TramoRepository(TramosDbContext context) => _context = context;

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Tramos.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        _context.Tramos.AnyAsync(t => t.Codigo == codigo, ct);

    // De EJ-N4.11: el alta del bacheo busca su tramo por el código que escribió la persona.
    public Task<Tramo?> GetByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        _context.Tramos.FirstOrDefaultAsync(t => t.Codigo == codigo, ct);

    public async Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        await _context.Tramos.AddAsync(tramo, ct);

        // La ruta del tramo sale de su código (RN99990020 → RN9999). La entidad no conoce la
        // columna de la clave foránea: la completa el adaptador.
        _context.Entry(tramo).Property(TramoConfiguration.RutaCodigo).CurrentValue = tramo.Codigo?.Ruta;

        // El repositorio prepara y no confirma: confirma el caso de uso, con IUnidadDeTrabajo.
    }

    // De EJ-N4.20: la baja del tramo.
    public Task<bool> TieneBacheosAsync(Guid id, CancellationToken ct = default) =>
        _context.Bacheos.AnyAsync(b => b.TramoId == id, ct);

    public void Remove(Tramo tramo) => _context.Tramos.Remove(tramo);
}
