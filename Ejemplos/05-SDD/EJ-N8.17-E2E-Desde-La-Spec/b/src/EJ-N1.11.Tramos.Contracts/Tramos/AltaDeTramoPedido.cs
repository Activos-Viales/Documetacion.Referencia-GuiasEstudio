namespace Tramos.Contracts;

/// <summary>
/// Pedido de alta de un tramo. Todo puede faltar: la forma la decide el centro (400) y las reglas también (422).
/// No tiene fecha ni autor: los asigna el servidor, y si el pedido los trae se ignoran (FR-010).
/// </summary>
/// <param name="Codigo">10 caracteres, RN|RH|RI + 8 dígitos. Se recorta y se pasa a mayúsculas.</param>
/// <param name="Superficie">Palabra exacta del catálogo; no se normaliza.</param>
/// <param name="ProgresivaInicial">Kilómetros, hasta 3 decimales, &gt;= 0 y &lt;= 999999.999.</param>
/// <param name="ProgresivaFinal">Kilómetros, hasta 3 decimales, &lt;= 999999.999 y mayor que la inicial.</param>
public sealed record AltaDeTramoPedido(string? Codigo, string? Superficie, decimal? ProgresivaInicial, decimal? ProgresivaFinal);
