using Microsoft.Extensions.AI;

namespace Tramos.Infrastructure.AI;

/// <summary>
/// Un IChatClient sin red y sin modelo: a cada pedido conocido le responde lo que está en el guion,
/// incluso una respuesta mala, como haría un modelo. Sirve para correr y probar todo sin servidor.
/// </summary>
public sealed class ClienteGuionado(IReadOnlyDictionary<string, string> guion) : IChatClient
{
    /// <summary>El guion del ejemplo. Los datos son ILUSTRATIVOS.</summary>
    public static readonly IReadOnlyDictionary<string, string> GuionDelEjemplo = new Dictionary<string, string>
    {
        // Completo y válido.
        ["Anotá un bacheo de 0,60 m² en el km 3,2 del tramo RN99990020."] =
            """{"codigoDeTramo":"RN99990020","progresivaKm":3.2,"areaM2":0.60}""",
        // El texto no dice el área, y el «modelo» la inventa.
        ["Anotá un bacheo en el km 3,2 del tramo RN99990020. No medí el área."] =
            """{"codigoDeTramo":"RN99990020","progresivaKm":3.2,"areaM2":1.0}""",
        // El km 13 está fuera del tramo (de 0 a 12,5 km).
        ["Anotá un bacheo de 0,5 m² en el km 13 del tramo RN99990020."] =
            """{"codigoDeTramo":"RN99990020","progresivaKm":13,"areaM2":0.5}""",
    };

    public ClienteGuionado() : this(GuionDelEjemplo) { }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var pedido = messages.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "";
        var texto = guion.TryGetValue(pedido.Trim(), out var respuesta) ? respuesta : "No entendí el pedido.";
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, texto)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("El guion no transmite por partes.");

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(ChatClientMetadata) ? new ChatClientMetadata("guion", null, "guion")
        : serviceType.IsInstanceOfType(this) ? this
        : null;

    public void Dispose() { }
}
