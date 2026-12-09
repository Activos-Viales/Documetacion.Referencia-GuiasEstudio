using Tramos.Domain;

namespace Tramos.Application.BajaDeTramo;

/// <summary>Lo que la persona de carga quiere hacer: dar de baja un tramo.</summary>
public record DarDeBajaTramoCommand(Guid Id);

/// <summary>
/// El caso de uso de la baja. Regla del diccionario: un tramo con bacheos no se da de baja (la base lo rechaza
/// también, como segunda defensa). Devuelve false si el tramo no existe.
/// La baja de este ejemplo borra la fila. La baja lógica (el tramo queda en la base, fuera de las consultas) es
/// otra decisión del caso, que llega con la fecha y el autor.
/// </summary>
public class DarDeBajaTramoHandler
{
    private readonly ITramoRepository _repository;
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;

    public DarDeBajaTramoHandler(ITramoRepository repository, IUnidadDeTrabajo unidadDeTrabajo)
    {
        _repository = repository;
        _unidadDeTrabajo = unidadDeTrabajo;
    }

    public async Task<bool> Handle(DarDeBajaTramoCommand command, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(command.Id, ct);
        if (tramo is null)
            return false;

        if (await _repository.TieneBacheosAsync(tramo.Id, ct))
            throw new DomainException($"El tramo {tramo.Codigo} tiene bacheos: no se puede dar de baja.");

        _repository.Remove(tramo);
        await _unidadDeTrabajo.ConfirmarAsync(ct);
        return true;
    }
}
