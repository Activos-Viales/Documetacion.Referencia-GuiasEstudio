namespace Tramos.Application.Bacheos;

/// <summary>
/// Lo que el extractor entiende del texto. Todo puede faltar: un dato que el texto no dice va en null.
/// </summary>
public sealed record PropuestaDeBacheo(string? CodigoDeTramo, decimal? ProgresivaKm, decimal? AreaM2);
