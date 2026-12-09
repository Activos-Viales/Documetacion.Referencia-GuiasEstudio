using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Consola;

/// <summary>
/// Un IChatClient sin red ni modelo: devuelve fragmentos escritos de antemano, uno cada Pausa. Sirve para ver la
/// redacción por partes (el estado «Redactando») sin modelo, en las pruebas y en las capturas. No es IA: es un guion.
/// Si el pedido contiene una clave del guion, devuelve sus fragmentos; si no, la respuesta fija palabra por palabra.
/// </summary>
public sealed class ChatGuionado(IReadOnlyDictionary<string, string[]> guion, TimeSpan pausa) : IChatClient
{
    /// <summary>El guion de la demostración: una redacción fiel y una que inventa un número a mitad de camino.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> GuionDeDemostracion = new Dictionary<string, string[]>
    {
        ["progresiva"] = ["Una progresiva ", "es el kilómetro de la ruta ", "donde empieza o termina un tramo, ",
            "o donde está un bacheo."],
        ["bacheo"] = ["Un bacheo ", "es un daño del pavimento ", "registrado sobre un tramo; ", "en la provincia hay 340 ",
            "sin reparar."],
    };

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var texto = new System.Text.StringBuilder();
        await foreach (var parte in GetStreamingResponseAsync(messages, options, cancellationToken))
            texto.Append(parte.Text);
        return new ChatResponse(new ChatMessage(ChatRole.Assistant, texto.ToString()));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var pedido = messages.Last(m => m.Role == ChatRole.User).Text;
        var fragmentos = Fragmentos(pedido);
        foreach (var fragmento in fragmentos)
        {
            await Task.Delay(pausa, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, fragmento);
        }
    }

    private string[] Fragmentos(string pedido)
    {
        // El pedido trae la pregunta y la respuesta fija; la clave se busca en la pregunta.
        var pregunta = pedido.Split('\n')[0].ToLowerInvariant();
        foreach (var (clave, fragmentos) in guion)
            if (pregunta.Contains(clave))
                return fragmentos;
        var fija = pedido[(pedido.IndexOf("Respuesta: ", StringComparison.Ordinal) + "Respuesta: ".Length)..];
        return fija.Split(' ').Select(p => p + " ").ToArray();
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
