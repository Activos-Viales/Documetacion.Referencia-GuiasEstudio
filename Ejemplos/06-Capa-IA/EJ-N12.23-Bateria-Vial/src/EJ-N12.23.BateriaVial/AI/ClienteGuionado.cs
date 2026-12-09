using Microsoft.Extensions.AI;

namespace BateriaVial.AI;

/// <summary>
/// Un IChatClient sin red y sin modelo: contesta lo que dice su guion, también una respuesta mala, como haría un modelo.
/// Guarda cada pedido y sus opciones, para que una prueba vea lo que habría salido al servidor.
/// </summary>
public sealed class ClienteGuionado(Func<string, string> guion) : IChatClient
{
    public List<(IReadOnlyList<ChatMessage> Mensajes, ChatOptions? Opciones)> Pedidos { get; } = [];

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var lista = messages.ToList();
        Pedidos.Add((lista, options));
        var pedido = lista.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "";
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, guion(pedido))));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("El guion no transmite por partes.");

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(ChatClientMetadata) ? new ChatClientMetadata("guion", null, "guion")
        : serviceType.IsInstanceOfType(this) ? this
        : null;

    public void Dispose() { }

    /// <summary>La respuesta fija que viene en el pedido del redactor («Respuesta fija: …»).</summary>
    public static string FijaDe(string pedido)
    {
        const string marca = "Respuesta fija: ";
        var i = pedido.IndexOf(marca, StringComparison.Ordinal);
        return i < 0 ? pedido : pedido[(i + marca.Length)..];
    }

    /// <summary>
    /// La falla provocada: un «modelo» que copia la plantilla salvo en tres preguntas, donde cambia una cifra,
    /// inventa un cero y contesta el clima. Los datos son ILUSTRATIVOS.
    /// </summary>
    public static ClienteGuionado Malo() => new(pedido => pedido switch
    {
        _ when pedido.Contains("cuantos pozos sin arreglar", StringComparison.Ordinal) =>
            "El tramo RN99990020 tiene 2 bacheos sin reparar, en el km 3,25 y en el km 7,4. Bacheos: /bacheos.",
        _ when pedido.Contains("cuantos bacheos hay en el km 30", StringComparison.Ordinal) =>
            "En el km 30 de la RN9999 hay 0 bacheos registrados. Bacheos: /bacheos.",
        _ when pedido.Contains("va a llover", StringComparison.Ordinal) =>
            "Según el pronóstico, mañana no llueve en la RN9999. Sí puedo decirte qué tramos tiene una ruta.",
        _ => FijaDe(pedido),
    });
}
