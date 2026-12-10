namespace Tramos.Contracts;

/// <summary>
/// Un bacheo tal como lo ve quien consulta: exactamente estos nueve datos (FR-017, R-11). La fecha y el autor de la
/// modificación son nulos mientras el bacheo no se haya modificado, y se envían como <c>null</c>, no se omiten.
/// </summary>
/// <param name="Estado">Detectado o Reparado.</param>
public sealed record BacheoRespuesta(
    Guid Id,
    string CodigoTramo,
    decimal Progresiva,
    decimal Area,
    string Estado,
    DateTimeOffset FechaAlta,
    string AutorAlta,
    DateTimeOffset? FechaModificacion,
    string? AutorModificacion);
