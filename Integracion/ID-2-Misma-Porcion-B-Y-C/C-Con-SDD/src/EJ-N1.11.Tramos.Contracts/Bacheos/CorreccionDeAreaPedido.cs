namespace Tramos.Contracts;

/// <summary>Pedido de corrección del área de un bacheo. Sin fecha ni autor de la modificación (R-16).</summary>
/// <param name="Area">Metros cuadrados, hasta 2 decimales, mayor que 0 y como máximo 9999999.99.</param>
public sealed record CorreccionDeAreaPedido(decimal? Area);
