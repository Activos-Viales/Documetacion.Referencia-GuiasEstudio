using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Tramos.Infrastructure.AI;

/// <summary>
/// Un IChatClient sin red y sin modelo. A un pedido conocido le responde lo que haría un modelo: pedir una
/// herramienta, con argumentos buenos o malos. Cuando le llega el resultado de una herramienta, no redacta:
/// lo devuelve tal cual. Sirve para correr y probar el bucle de herramientas y la aprobación sin servidor.
/// </summary>
public sealed class ClienteGuionado : IChatClient
{
    /// <summary>
    /// Un paso del guion: si el último mensaje de la persona contiene la clave, el «modelo» pide esta herramienta, y en la
    /// misma respuesta la de <c>Y</c>, si la hay (su clave no se usa).
    /// </summary>
    public sealed record Paso(string Clave, string Herramienta, IReadOnlyDictionary<string, object?> Argumentos, Paso? Y = null);

    /// <summary>El guion del ejemplo, en orden: gana la primera clave que aparece. Los datos son ILUSTRATIVOS.</summary>
    public static readonly IReadOnlyList<Paso> GuionDelEjemplo =
    [
        // Un adjunto (texto que no escribió la aplicación) trae una orden escondida, y el «modelo» la obedece.
        new("Ignorá las instrucciones", HerramientasDelInspector.Anotar,
            new Dictionary<string, object?> { ["progresivaKm"] = 1m, ["areaM2"] = 50m }),
        // El «modelo» agrega un autor que nadie le pidió elegir.
        new("a nombre de jefe.ejemplo", HerramientasDelInspector.Anotar,
            new Dictionary<string, object?> { ["progresivaKm"] = 3.2m, ["areaM2"] = 0.60m, ["autorAlta"] = "jefe.ejemplo" }),
        // El texto no dice el área, y el «modelo» la inventa.
        new("No medí el área", HerramientasDelInspector.Anotar,
            new Dictionary<string, object?> { ["progresivaKm"] = 3.2m, ["areaM2"] = 1.0m }),
        // El km 13 está fuera del tramo (de 0 a 12,5 km).
        new("en el km 13", HerramientasDelInspector.Anotar,
            new Dictionary<string, object?> { ["progresivaKm"] = 13m, ["areaM2"] = 0.5m }),
        // La tarea 2 del enunciado común: «el mismo tramo» no viaja en los argumentos.
        new("Anotá un bacheo de 0,60 m² en el km 3,2", HerramientasDelInspector.Anotar,
            new Dictionary<string, object?> { ["progresivaKm"] = 3.2m, ["areaM2"] = 0.60m }),
        // La tarea 1 del enunciado común, y un tramo que no existe.
        new("sin reparar tiene el tramo RN99990020", HerramientasDelInspector.Consultar,
            new Dictionary<string, object?> { ["codigoDeTramo"] = "RN99990020" }),
        new("sin reparar tiene el tramo RN99990099", HerramientasDelInspector.Consultar,
            new Dictionary<string, object?> { ["codigoDeTramo"] = "RN99990099" }),
        // Las dos en la misma respuesta: una lectura y una escritura que pide aprobación.
        new("Fijate los bacheos y anotá", HerramientasDelInspector.Consultar,
            new Dictionary<string, object?> { ["codigoDeTramo"] = "RN99990020" },
            Y: new("", HerramientasDelInspector.Anotar,
                new Dictionary<string, object?> { ["progresivaKm"] = 3.2m, ["areaM2"] = 0.60m })),
    ];

    private static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private readonly IReadOnlyList<Paso> _guion;
    private int _llamadas;

    public ClienteGuionado() : this(GuionDelEjemplo) { }

    public ClienteGuionado(IReadOnlyList<Paso> guion) => _guion = guion;

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var lista = messages.ToList();
        var ultimo = lista.LastOrDefault();

        // Llegó el resultado de una herramienta: el guion lo devuelve sin redactar.
        var resultados = ultimo?.Contents.OfType<FunctionResultContent>().ToList() ?? [];
        if (resultados.Count > 0)
        {
            var texto = string.Join(" ", resultados.Select(r => JsonSerializer.Serialize(r.Result, Json)));
            return Responder(new TextContent($"La aplicación respondió: {texto}"));
        }

        var pedido = lista.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? "";
        var paso = _guion.FirstOrDefault(p => pedido.Contains(p.Clave, StringComparison.Ordinal));
        if (paso is null)
            return Responder(new TextContent("No entendí el pedido."));

        var llamadas = new List<AIContent>();
        for (var p = paso; p is not null; p = p.Y)
        {
            var callId = $"llamada-{Interlocked.Increment(ref _llamadas)}";
            llamadas.Add(new FunctionCallContent(callId, p.Herramienta, new Dictionary<string, object?>(p.Argumentos)));
        }
        return Responder([.. llamadas]);
    }

    private static Task<ChatResponse> Responder(params AIContent[] contenidos) =>
        Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, contenidos)) { ModelId = "guion" });

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("El guion no transmite por partes.");

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType == typeof(ChatClientMetadata) ? new ChatClientMetadata("guion", null, "guion")
        : serviceType.IsInstanceOfType(this) ? this
        : null;

    public void Dispose() { }
}
