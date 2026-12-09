namespace Tramos.Application.Asistente;

/// <summary>
/// Lo que ve la persona antes de que se guarde. Lo arma el código con los datos que resolvió él
/// (el tramo, el autor), no con la prosa del modelo.
/// </summary>
public sealed record PedidoDeAprobacion(string Id, string Accion, IReadOnlyList<string> Detalle);

/// <summary>El texto del asistente y, si el modelo pidió escribir, el pedido que espera la decisión.</summary>
public sealed record RespuestaDelAsistente(string Texto, PedidoDeAprobacion? Pendiente);
