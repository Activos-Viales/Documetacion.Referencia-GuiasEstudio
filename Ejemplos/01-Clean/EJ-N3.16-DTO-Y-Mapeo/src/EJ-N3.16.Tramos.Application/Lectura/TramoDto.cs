using Tramos.Domain;

namespace Tramos.Application.Lectura;

/// <summary>
/// El modelo de lectura del tramo: lo que devuelven las consultas de Application, para que el controlador no
/// reciba la entidad. Se llama «Dto» en el sentido amplio; el contrato público es TramoResponse.
/// </summary>
public record TramoDto(
    Guid Id,
    string? Codigo,
    Superficie Superficie,
    decimal ProgresivaOrigenKm,
    decimal ProgresivaDestinoKm)
{
    /// <summary>El mapeo a mano: una copia campo a campo, que se lee entera y que alguien escribió.</summary>
    public static TramoDto From(Tramo tramo) =>
        new(tramo.Id, tramo.Codigo?.Valor, tramo.Superficie, tramo.ProgresivaOrigenKm, tramo.ProgresivaDestinoKm);
}
