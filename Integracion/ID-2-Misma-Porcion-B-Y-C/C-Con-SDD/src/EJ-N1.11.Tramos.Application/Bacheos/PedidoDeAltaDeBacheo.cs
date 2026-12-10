namespace Tramos.Application;

/// <summary>
/// El pedido de alta de un bacheo tal como llega, sin validar: cualquier dato puede faltar. No tiene estado, fecha ni
/// autor (R-16). La forma la decide <see cref="ValidadorDeFormaDeBacheo"/>.
/// </summary>
public sealed record PedidoDeAltaDeBacheo(string? CodigoTramo, decimal? Progresiva, decimal? Area);

/// <summary>El pedido de corrección del área tal como llega, sin validar (R-16).</summary>
public sealed record PedidoDeCorreccionDeArea(decimal? Area);
