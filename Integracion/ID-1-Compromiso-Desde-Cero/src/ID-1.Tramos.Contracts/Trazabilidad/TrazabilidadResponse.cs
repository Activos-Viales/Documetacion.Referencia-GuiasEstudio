namespace Tramos.Contracts;

/// <summary>
/// Propio de ID-1 (I4, HC-8): la fecha y el autor del alta y de la última modificación de un tramo o de un bacheo.
/// El autor es un dato personal: la API lo da sólo a quien tiene sesión, en su propia dirección
/// (…/trazabilidad), y no en TramoResponse ni en BacheoResponse, que no cambian. No hay valores anteriores: es la
/// última modificación, no un historial (diccionario del caso, §4.5).
/// </summary>
public sealed record TrazabilidadResponse(
    DateTimeOffset FechaDeAlta,
    string AutorDelAlta,
    DateTimeOffset FechaDeModificacion,
    string AutorDeLaModificacion);
