namespace Tramos.Application.Lectura;

/// <summary>La fecha y el autor de una escritura, como los guardó la base (propio de ID-1, I4, HC-8).</summary>
public sealed record TrazabilidadDto(
    DateTimeOffset FechaDeAlta,
    string AutorDelAlta,
    DateTimeOffset FechaDeModificacion,
    string AutorDeLaModificacion);

/// <summary>
/// La lectura de la trazabilidad del tramo y del bacheo. Las columnas viven en la sombra (Tramo y Bacheo no las
/// tienen): por eso es una consulta aparte, y no una propiedad del dominio. Null si no existe.
/// </summary>
public interface IConsultaDeTrazabilidad
{
    Task<TrazabilidadDto?> DelTramoAsync(Guid id, CancellationToken ct = default);
    Task<TrazabilidadDto?> DelBacheoAsync(Guid id, CancellationToken ct = default);
}
