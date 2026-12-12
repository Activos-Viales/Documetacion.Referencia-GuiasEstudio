namespace Tramos.Contracts;

/// <summary>
/// Un tramo tal como lo ve quien consulta: sólo estos cinco datos. Ni fecha ni autor del alta, ni longitud (FR-019).
/// </summary>
public sealed record TramoRespuesta(Guid Id, string Codigo, string Superficie, decimal ProgresivaInicial, decimal ProgresivaFinal);
