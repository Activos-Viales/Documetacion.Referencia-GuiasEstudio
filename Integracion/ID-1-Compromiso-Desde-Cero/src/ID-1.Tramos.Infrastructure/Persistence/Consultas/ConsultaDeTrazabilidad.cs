using Microsoft.EntityFrameworkCore;
using Tramos.Application.Lectura;
using Tramos.Infrastructure.Persistence.Trazabilidad;

namespace Tramos.Infrastructure.Persistence.Consultas;

/// <summary>
/// Propio de ID-1 (I4, HC-8): lee la trazabilidad del tramo y del bacheo con EF.Property, porque las columnas están en
/// la sombra. Sin seguimiento: es una lectura.
/// </summary>
public class ConsultaDeTrazabilidad : IConsultaDeTrazabilidad
{
    private readonly TramosDbContext _db;

    public ConsultaDeTrazabilidad(TramosDbContext db) => _db = db;

    public async Task<TrazabilidadDto?> DelTramoAsync(Guid id, CancellationToken ct = default) =>
        await _db.Tramos.AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TrazabilidadDto(
                EF.Property<DateTimeOffset>(t, ColumnasDeTrazabilidad.FechaDeAlta),
                EF.Property<string>(t, ColumnasDeTrazabilidad.AutorDelAlta),
                EF.Property<DateTimeOffset>(t, ColumnasDeTrazabilidad.FechaDeModificacion),
                EF.Property<string>(t, ColumnasDeTrazabilidad.AutorDeLaModificacion)))
            .SingleOrDefaultAsync(ct);

    public async Task<TrazabilidadDto?> DelBacheoAsync(Guid id, CancellationToken ct = default) =>
        await _db.Bacheos.AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new TrazabilidadDto(
                EF.Property<DateTimeOffset>(b, ColumnasDeTrazabilidad.FechaDeAlta),
                EF.Property<string>(b, ColumnasDeTrazabilidad.AutorDelAlta),
                EF.Property<DateTimeOffset>(b, ColumnasDeTrazabilidad.FechaDeModificacion),
                EF.Property<string>(b, ColumnasDeTrazabilidad.AutorDeLaModificacion)))
            .SingleOrDefaultAsync(ct);
}
