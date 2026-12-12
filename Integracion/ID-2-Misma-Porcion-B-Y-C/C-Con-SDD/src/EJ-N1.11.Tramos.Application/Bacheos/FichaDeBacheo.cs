using Tramos.Domain;

namespace Tramos.Application;

/// <summary>
/// Modelo de lectura de un bacheo: la entidad y la fecha y el autor de su alta y de su última modificación (R-08).
/// Los valores de registro los arma el repositorio desde la base; Application no los asigna nunca. La modificación es
/// nula mientras el bacheo no se haya modificado.
/// </summary>
public sealed record FichaDeBacheo(
    Bacheo Bacheo,
    DateTimeOffset FechaAlta,
    string AutorAlta,
    DateTimeOffset? FechaModificacion,
    string? AutorModificacion);
