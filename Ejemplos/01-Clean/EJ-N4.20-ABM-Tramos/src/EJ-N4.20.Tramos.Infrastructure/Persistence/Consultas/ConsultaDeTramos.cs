using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;
using Tramos.Domain;
using Tramos.Infrastructure.Persistence.Configurations;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Los tramos de una ruta, proyectados: el Select arma el modelo de lectura en la consulta, así que la base
/// devuelve sólo esas columnas y ninguna entidad llega a existir (no hay nada que seguir ni que devolver por error).
/// </summary>
public class ConsultaDeTramos : IConsultaDeTramos
{
    private readonly TramosDbContext _context;

    public ConsultaDeTramos(TramosDbContext context) => _context = context;

    public async Task<IReadOnlyList<TramoDto>> DeLaRutaAsync(string ruta, CancellationToken ct = default)
    {
        // El diccionario de datos: los códigos se guardan sin espacios y en mayúsculas, así que se buscan igual.
        // Sin esta línea, «rn9999» da una lista vacía aunque el alta lo haya aceptado y guardado como RN9999.
        var codigo = ruta.Trim().ToUpperInvariant();

        return await _context.Tramos
            .Where(t => EF.Property<string?>(t, TramoConfiguration.RutaCodigo) == codigo)
            .OrderBy(t => t.ProgresivaOrigenKm)
            .Select(t => new TramoDto(
                t.Id,
                t.Codigo == null ? null : t.Codigo.Valor,
                t.Superficie,
                t.ProgresivaOrigenKm,
                t.ProgresivaDestinoKm))
            .ToListAsync(ct);
    }

    public async Task<PaginaDeTramos> PaginaAsync(ConsultaDeLaLista consulta, CancellationToken ct = default)
    {
        IQueryable<Tramo> tramos = _context.Tramos;

        // El filtro: el texto dentro del código, sin espacios y en mayúsculas, como se guardan los códigos.
        // El código es un objeto de valor con conversión (se guarda su texto), y EF Core no traduce a SQL una búsqueda
        // dentro de él (t.Codigo.Valor.Contains): esa única condición va escrita en SQL, con el texto como parámetro.
        if (!string.IsNullOrWhiteSpace(consulta.Texto))
        {
            var patron = "%" + Escapar(consulta.Texto.Trim().ToUpperInvariant()) + "%";
            tramos = _context.Tramos.FromSql($"""SELECT * FROM "Tramos" WHERE "Codigo" LIKE {patron}""");
        }

        var total = await tramos.CountAsync(ct);

        // El orden, con el Id al final para que dos tramos iguales en la columna elegida no cambien de página.
        var ordenados = consulta.Orden switch
        {
            OrdenDeTramos.CodigoDescendente => tramos.OrderByDescending(t => t.Codigo),
            OrdenDeTramos.OrigenAscendente => tramos.OrderBy(t => t.ProgresivaOrigenKm),
            OrdenDeTramos.OrigenDescendente => tramos.OrderByDescending(t => t.ProgresivaOrigenKm),
            _ => tramos.OrderBy(t => t.Codigo),
        };

        var pagina = await ordenados
            .ThenBy(t => t.Id)
            .Skip((consulta.Pagina - 1) * consulta.Tamano)
            .Take(consulta.Tamano)
            .Select(t => new TramoDto(
                t.Id,
                t.Codigo == null ? null : t.Codigo.Valor,
                t.Superficie,
                t.ProgresivaOrigenKm,
                t.ProgresivaDestinoKm))
            .ToListAsync(ct);

        return new PaginaDeTramos(pagina, total);
    }

    /// <summary>En LIKE, «%» y «_» son comodines y «\» los escapa: el texto de la persona se busca tal cual.</summary>
    private static string Escapar(string texto) =>
        texto.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
