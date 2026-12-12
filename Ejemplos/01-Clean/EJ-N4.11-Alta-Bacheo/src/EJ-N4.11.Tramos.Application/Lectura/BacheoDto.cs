using Tramos.Domain;

namespace Tramos.Application.Lectura;

/// <summary>
/// El modelo de lectura del bacheo: lo que devuelven las consultas de Application. El tramo va por su código,
/// que es lo que la persona lee; el estado, como valor del catálogo.
/// </summary>
public record BacheoDto(
    Guid Id,
    string? Tramo,
    decimal ProgresivaKm,
    decimal AreaM2,
    EstadoDeBacheo Estado);
