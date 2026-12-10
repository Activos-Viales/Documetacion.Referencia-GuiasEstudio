using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Propio de ID-1 (I5, HC-1): implementa IConsultaDeZonas sobre las tablas «Zonas» y «Rutas» de las migraciones.
/// Se lee sin seguimiento, como la consulta de rutas de EJ-N4.20: lo que devuelve es para mostrar.
/// </summary>
public class ConsultaDeZonas : IConsultaDeZonas
{
    private readonly TramosDbContext _context;

    public ConsultaDeZonas(TramosDbContext context) => _context = context;

    public async Task<IReadOnlyList<ZonaDto>> ZonasAsync(CancellationToken ct = default) =>
        await _context.Zonas.AsNoTracking().OrderBy(z => z.Id)
            .Select(z => new ZonaDto(z.Id, z.Nombre)).ToListAsync(ct);

    public Task<ZonaDto?> ZonaAsync(int numero, CancellationToken ct = default) =>
        _context.Zonas.AsNoTracking().Where(z => z.Id == numero)
            .Select(z => new ZonaDto(z.Id, z.Nombre)).SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<RutaDto>?> RutasDeLaZonaAsync(int numero, CancellationToken ct = default)
    {
        if (!await _context.Zonas.AnyAsync(z => z.Id == numero, ct))
            return null;
        return await _context.Rutas.AsNoTracking().Where(r => r.ZonaId == numero).OrderBy(r => r.Codigo)
            .Select(r => new RutaDto(r.Codigo, r.Nombre, r.ZonaId)).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<RutaDto>> RutasAsync(CancellationToken ct = default) =>
        await _context.Rutas.AsNoTracking().OrderBy(r => r.Codigo)
            .Select(r => new RutaDto(r.Codigo, r.Nombre, r.ZonaId)).ToListAsync(ct);

    public Task<RutaDto?> RutaAsync(string codigo, CancellationToken ct = default)
    {
        var limpio = codigo.Trim().ToUpperInvariant();
        return _context.Rutas.AsNoTracking().Where(r => r.Codigo == limpio)
            .Select(r => new RutaDto(r.Codigo, r.Nombre, r.ZonaId)).SingleOrDefaultAsync(ct);
    }
}
