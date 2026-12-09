using System.Text;
using Microsoft.Playwright;

namespace Tramos.E2E.Panel;

/// <summary>
/// El primer dibujo del circuito de Blazor (E-07): el panel se prerenderiza y lo que se escribe antes de que el
/// circuito dibuje se pierde. La señal es el primer marco del WebSocket <c>/_blazor</c> con <c>JS.RenderBatch</c>; el
/// protocolo es MessagePack y el nombre del método viaja como texto UTF-8 dentro del marco binario.
/// </summary>
public static class PrimerDibujo
{
    private const string Circuito = "/_blazor";
    private const string Mensaje = "JS.RenderBatch";

    /// <summary>Se llama <b>antes</b> de <c>GotoAsync</c>; la tarea se completa con el primer lote de dibujo.</summary>
    public static Task RegistrarAsync(IPage pagina)
    {
        var dibujo = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        pagina.WebSocket += (_, socket) =>
        {
            if (!socket.Url.Contains(Circuito, StringComparison.Ordinal))
                return;

            socket.FrameReceived += (_, marco) =>
            {
                var contenido = marco.Text ?? (marco.Binary is { } bytes ? Encoding.UTF8.GetString(bytes) : "");
                if (contenido.Contains(Mensaje, StringComparison.Ordinal))
                    dibujo.TrySetResult();
            };
        };
        return dibujo.Task;
    }
}
