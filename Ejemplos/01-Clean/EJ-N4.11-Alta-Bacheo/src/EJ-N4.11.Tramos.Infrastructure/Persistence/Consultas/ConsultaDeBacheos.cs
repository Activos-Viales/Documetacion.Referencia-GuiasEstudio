using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Las consultas del bacheo, proyectadas como las del tramo: la base devuelve sólo las columnas del modelo de
/// lectura, con el código del tramo tomado por la navegación (un JOIN).
/// </summary>
public class ConsultaDeBacheos : IConsultaDeBacheos
{
    private readonly TramosDbContext _context;

    public ConsultaDeBacheos(TramosDbContext context) => _context = context;

    public async Task<IReadOnlyList<BacheoDto>> TodosAsync(CancellationToken ct = default) =>
        await _context.Bacheos
            .OrderBy(b => b.Tramo!.Codigo)
            .ThenBy(b => b.ProgresivaKm)
            .Select(b => new BacheoDto(
                b.Id,
                b.Tramo!.Codigo == null ? null : b.Tramo.Codigo.Valor,
                b.ProgresivaKm,
                b.AreaM2,
                b.Estado))
            .ToListAsync(ct);

    public Task<BacheoDto?> PorIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Bacheos
            .Where(b => b.Id == id)
            .Select(b => new BacheoDto(
                b.Id,
                b.Tramo!.Codigo == null ? null : b.Tramo.Codigo.Valor,
                b.ProgresivaKm,
                b.AreaM2,
                b.Estado))
            .FirstOrDefaultAsync(ct);
}
