namespace Tramos.Application;

/// <summary>
/// El pedido de alta tal como llega, sin validar: cualquier dato puede faltar (R-03). La forma la decide
/// <see cref="ValidadorDeFormaDelAlta"/>.
/// </summary>
public sealed record PedidoDeAlta(string? Codigo, string? Superficie, decimal? ProgresivaInicial, decimal? ProgresivaFinal);
