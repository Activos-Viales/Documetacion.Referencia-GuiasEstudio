using Microsoft.EntityFrameworkCore;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Consultas de sólo lectura sobre las rutas (T-N2.1.5). Lo que devuelve es para mostrar, no para cambiar:
/// por eso se lee sin seguimiento.
/// </summary>
public class ConsultaDeRutas
{
    private readonly TramosDbContext _context;

    public ConsultaDeRutas(TramosDbContext context) => _context = context;

    /// <summary>Las rutas de una zona, ordenadas por código.</summary>
    public async Task<IReadOnlyList<Ruta>> DeLaZonaAsync(int zonaId, CancellationToken ct = default) =>
        await _context.Rutas
            // AsNoTracking: el contexto entrega las rutas y no se las anota. No guarda una copia de los
            // valores originales ni las deja preparadas para un UPDATE: si después alguien cambia una de
            // estas rutas y llama a SaveChangesAsync, no se escribe nada.
            .AsNoTracking()
            .Where(r => r.ZonaId == zonaId)
            .OrderBy(r => r.Codigo)
            .ToListAsync(ct);
}
