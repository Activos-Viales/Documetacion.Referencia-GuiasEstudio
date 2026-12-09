using Microsoft.EntityFrameworkCore;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Repositories;

/// <summary>
/// El adaptador del puerto ITramoRepository (Domain) sobre EF Core. Reemplaza al repositorio
/// falso de las pruebas del alta sin que Domain ni Application cambien. No decide reglas:
/// sólo traduce entre el tramo y lo que se guarda.
/// </summary>
public class TramoRepository : ITramoRepository
{
    private readonly TramosDbContext _context;

    public TramoRepository(TramosDbContext context) => _context = context;

    public Task<Tramo?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Tramos.FirstOrDefaultAsync(t => t.Id == id, ct);

    // Un tramo dado de baja sigue ocupando su código: el índice único de la base lo cuenta. Por eso esta pregunta
    // apaga el filtro de la baja lógica; sin IgnoreQueryFilters, el alta no lo vería y la base respondería 23505.
    public Task<bool> ExistsByCodigoAsync(CodigoDeTramo codigo, CancellationToken ct = default) =>
        _context.Tramos.IgnoreQueryFilters().AnyAsync(t => t.Codigo == codigo, ct);

    public async Task AddAsync(Tramo tramo, CancellationToken ct = default)
    {
        await _context.Tramos.AddAsync(tramo, ct);

        // La ruta del tramo sale de su código (RN99990020 → RN9999). La entidad no conoce la
        // columna de la clave foránea: la completa el adaptador.
        _context.Entry(tramo).Property(TramoConfiguration.RutaCodigo).CurrentValue = tramo.Codigo?.Ruta;

        // El repositorio prepara y no confirma: confirma el caso de uso, con IUnidadDeTrabajo.
    }
}
