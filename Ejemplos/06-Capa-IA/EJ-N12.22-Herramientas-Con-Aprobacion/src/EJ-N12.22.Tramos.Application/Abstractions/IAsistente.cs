using Tramos.Application.Asistente;

namespace Tramos.Application.Abstractions;

/// <summary>
/// Puerto del asistente. El endpoint conoce esto, no el modelo ni las herramientas.
/// Un pedido de escritura termina en un <see cref="PedidoDeAprobacion"/>; la decisión llega en otra petición.
/// </summary>
public interface IAsistente
{
    /// <summary>Un mensaje de la persona. <paramref name="adjunto"/> es un texto que no escribió la aplicación (un correo, un informe).</summary>
    Task<RespuestaDelAsistente> ConversarAsync(string texto, string? adjunto, CancellationToken cancellationToken = default);

    /// <summary>La decisión sobre un pedido pendiente de este usuario. Null si no hay ninguno con ese id.</summary>
    Task<RespuestaDelAsistente?> DecidirAsync(string idDelPedido, bool aprobar, CancellationToken cancellationToken = default);
}
