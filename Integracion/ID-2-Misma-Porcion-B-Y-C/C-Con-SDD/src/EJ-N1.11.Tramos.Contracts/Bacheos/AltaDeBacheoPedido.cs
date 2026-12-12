namespace Tramos.Contracts;

/// <summary>
/// Pedido de alta de un bacheo. Todo puede faltar: la forma la decide el centro (400) y las reglas también (422).
/// No tiene estado, fecha, autor ni identificador: si el pedido los trae, se ignoran (R-16).
/// </summary>
/// <param name="CodigoTramo">Código de un tramo existente. Se recorta y se pasa a mayúsculas.</param>
/// <param name="Progresiva">Kilómetros, hasta 3 decimales, entre las progresivas inicial y final del tramo.</param>
/// <param name="Area">Metros cuadrados, hasta 2 decimales, mayor que 0 y como máximo 9999999.99.</param>
public sealed record AltaDeBacheoPedido(string? CodigoTramo, decimal? Progresiva, decimal? Area);
