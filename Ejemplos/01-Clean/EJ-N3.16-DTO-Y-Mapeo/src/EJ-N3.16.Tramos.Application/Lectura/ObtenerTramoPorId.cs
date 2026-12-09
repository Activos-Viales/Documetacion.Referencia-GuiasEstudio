using Tramos.Domain;

namespace Tramos.Application.Lectura;

/// <summary>La Query: pide un tramo por su Id, sin cambiar nada.</summary>
public record ObtenerTramoPorIdQuery(Guid Id);

/// <summary>
/// La consulta por Id. Lee la entidad con el repositorio de siempre y la convierte, a mano, en el modelo de
/// lectura: la entidad no sale de Application.
/// </summary>
public class ObtenerTramoPorIdHandler
{
    private readonly ITramoRepository _repository;

    public ObtenerTramoPorIdHandler(ITramoRepository repository) => _repository = repository;

    public async Task<TramoDto?> Handle(ObtenerTramoPorIdQuery query, CancellationToken ct = default)
    {
        var tramo = await _repository.GetByIdAsync(query.Id, ct);
        return tramo is null ? null : TramoDto.From(tramo);
    }
}
