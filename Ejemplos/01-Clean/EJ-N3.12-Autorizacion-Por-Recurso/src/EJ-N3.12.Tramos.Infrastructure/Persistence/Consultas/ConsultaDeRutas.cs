using Microsoft.EntityFrameworkCore;
using Tramos.Application;
using Tramos.Domain;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Consultas de sólo lectura sobre las rutas. Implementa el puerto IConsultaDeRutas que pide el alta
/// (¿existe la ruta?) y da las rutas de una zona. Lo que devuelve es para mostrar, no para cambiar:
/// por eso se lee sin seguimiento.
/// </summary>
public class ConsultaDeRutas : IConsultaDeRutas
{
    private readonly TramosDbContext _context;

    public ConsultaDeRutas(TramosDbContext context) => _context = context;

    /// <summary>¿Existe la ruta con este código? Lo pregunta el alta antes de crear el tramo.</summary>
    public Task<bool> ExisteAsync(string codigoDeRuta, CancellationToken ct = default) =>
        _context.Rutas.AnyAsync(r => r.Codigo == codigoDeRuta, ct);

    /// <summary>La zona de una ruta, o null si no existe. La pide la autorización por recurso del alta.</summary>
    public Task<int?> ZonaDeAsync(string codigoDeRuta, CancellationToken ct = default) =>
        _context.Rutas.Where(r => r.Codigo == codigoDeRuta).Select(r => (int?)r.ZonaId).SingleOrDefaultAsync(ct);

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
