using Microsoft.EntityFrameworkCore;
using Tramos.Contracts;
using Tramos.Servidor.Datos;

namespace Tramos.Servidor;

/// <summary>
/// La versión del servidor (Interactive Server, o Auto antes de pasar al navegador, y la propia API): EF Core
/// directo. Recibe la fábrica, no el contexto: cada operación crea un contexto corto y lo descarta. Un contexto
/// «scoped» viviría lo que vive el circuito del usuario y lo compartirían todos sus componentes; DbContext no
/// admite dos operaciones a la vez.
/// </summary>
public sealed class ConsultaDeTramosEnServidor(IDbContextFactory<TramosContext> fabrica) : IConsultaDeTramos
{
    public async Task<IReadOnlyList<TramoResumen>> ListarPorRutaAsync(string ruta, CancellationToken ct = default)
    {
        await using var db = await fabrica.CreateDbContextAsync(ct);
        return await db.Tramos
            .AsNoTracking()
            .Where(t => t.Ruta == ruta)
            .OrderBy(t => t.Codigo)
            .Select(t => new TramoResumen(t.Codigo, t.Ruta, t.KmInicio, t.KmFin))
            .ToListAsync(ct);
    }
}
