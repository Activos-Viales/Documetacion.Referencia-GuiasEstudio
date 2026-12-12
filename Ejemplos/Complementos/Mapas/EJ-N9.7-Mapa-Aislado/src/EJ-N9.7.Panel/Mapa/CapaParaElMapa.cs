namespace Tramos.Panel.Mapa;

/// <summary>Un punto del dibujo. Va en latitud y longitud, con nombre: no hay orden que confundir.</summary>
public sealed record PuntoDelMapa(double Latitud, double Longitud);

/// <summary>Un tramo, como lo necesita cualquier mapa: no sabe qué librería lo dibuja.</summary>
public sealed record TramoDelMapa(Guid Id, string? Codigo, IReadOnlyList<PuntoDelMapa> Puntos);

/// <summary>Lo que la página le da al mapa: la capa publicada, ya traída de la API.</summary>
public sealed record CapaParaElMapa(IReadOnlyList<TramoDelMapa> Tramos);
