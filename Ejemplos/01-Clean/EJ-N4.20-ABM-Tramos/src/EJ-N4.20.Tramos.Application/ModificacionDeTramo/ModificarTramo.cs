using Tramos.Domain;

namespace Tramos.Application.ModificacionDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: corregir la superficie o las progresivas de un tramo (HC-4).</summary>
public record ModificarTramoCommand(
    Guid Id,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm);

/// <summary>
/// El caso de uso de la modificación. Las reglas son las del tramo (Tramo.Modificar): si una falla, no se
/// confirma nada y el tramo queda como estaba. Devuelve false si el tramo no existe.
/// </summary>
public class ModificarTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public ModificarTramoHandler(ITramoRepository repository, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<bool> Handle(ModificarTramoCommand command, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(command.Id, ct);
        if (tramo is null)
            return false;

        tramo.Modificar(command.Superficie, command.ProgresivaOrigenKm, command.ProgresivaDestinoKm);
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return true;
    }
}
