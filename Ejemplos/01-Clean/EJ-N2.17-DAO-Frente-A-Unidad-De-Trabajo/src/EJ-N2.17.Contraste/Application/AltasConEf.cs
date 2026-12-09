using Contraste.Domain;
using Contraste.Infrastructure.Ef;

namespace Contraste.Application;

/// <summary>
/// La misma alta con EF Core. El contexto sigue los cambios (el bacheo agregado, el tramo modificado) y los escribe
/// cuando se le pide. En la cadena, la confirmación pasa por IUnidadDeTrabajo; aquí se llama al contexto directo,
/// para que se vea qué hace SaveChangesAsync.
/// </summary>
public class AltasConEf(string cadena)
{
    /// <summary>C · Un solo SaveChangesAsync: EF abre la transacción, escribe las dos tablas y confirma.</summary>
    public async Task UnaVezAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");
        contexto.Bacheos.Add(Bacheo.Crear(tramo, progresivaKm, areaM2));
        tramo.Completar(codigo);

        Bitacora.Servicio("SaveChangesAsync, una vez");
        await contexto.SaveChangesAsync();
    }

    /// <summary>
    /// C-1 · Dos SaveChangesAsync, uno por escritura: cada uno es su propia transacción, como el DAO sin
    /// transacción. La unidad de trabajo es confirmar una vez, no usar EF.
    /// </summary>
    public async Task DosVecesAsync(Guid tramoId, decimal progresivaKm, decimal areaM2, string codigo)
    {
        await using var contexto = new ContrasteDbContext(cadena);
        var tramo = await contexto.Tramos.FindAsync(tramoId) ?? throw new DomainException("El tramo no existe.");

        contexto.Bacheos.Add(Bacheo.Crear(tramo, progresivaKm, areaM2));
        Bitacora.Servicio("SaveChangesAsync 1, el bacheo");
        await contexto.SaveChangesAsync();

        tramo.Completar(codigo);
        Bitacora.Servicio("SaveChangesAsync 2, el tramo");
        await contexto.SaveChangesAsync();
    }
}
