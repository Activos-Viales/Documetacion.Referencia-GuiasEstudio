using Tramos.Domain;

namespace Tramos.Application.ModificacionDeBacheo;

/// <summary>Lo que la persona de carga quiere hacer: corregir el área de un bacheo (HC-6).</summary>
public record CorregirAreaDeBacheoCommand(Guid Id, decimal AreaM2);

/// <summary>Lo que la persona de carga quiere hacer: marcar reparado un bacheo (HC-6). No lleva datos: es un paso del estado.</summary>
public record MarcarBacheoReparadoCommand(Guid Id);

/// <summary>
/// Los dos casos de uso de la modificación del bacheo (historia HC-6, escenario E2). Siguen la forma de la modificación
/// del tramo (EJ-N4.20, ModificarTramoHandler): traen la entidad por el puerto, le piden el cambio y confirman.
/// Las reglas no están aquí: están en el bacheo desde EJ-N2.14 (CorregirArea: mayor que cero y precisión 7,2;
/// MarcarReparado: uno reparado no se marca otra vez). Si una falla, el dominio lanza DomainException, no se confirma
/// nada y el bacheo queda como estaba. Devuelven false si el bacheo no existe.
/// Son dos operaciones y no una, porque el diccionario las separa: el área se corrige siempre; el estado sólo avanza.
/// </summary>
public class ModificarBacheoHandler
{
    private readonly IBacheoRepository _bacheos;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ModificarBacheoHandler(IBacheoRepository bacheos, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _bacheos = bacheos;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public Task<bool> Handle(CorregirAreaDeBacheoCommand command, CancellationToken ct = default) =>
        CambiarAsync(command.Id, bacheo => bacheo.CorregirArea(command.AreaM2), ct);

    public Task<bool> Handle(MarcarBacheoReparadoCommand command, CancellationToken ct = default) =>
        CambiarAsync(command.Id, bacheo => bacheo.MarcarReparado(), ct);

    private async Task<bool> CambiarAsync(Guid id, Action<Bacheo> cambio, CancellationToken ct)
    {
        var bacheo = await _bacheos.GetByIdAsync(id, ct);
        if (bacheo is null)
            return false;

        cambio(bacheo);                          // si rompe una regla, lanza aquí y no se confirma nada
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return true;
    }
}
