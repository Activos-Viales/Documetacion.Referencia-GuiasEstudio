// Un eslabón del cliente de chat que no cambia nada: escribe, por cada llamada al modelo, qué
// contexto se le mandó y qué devolvió. Así la corrida se puede leer sin mirar el código (T-N11.1.1):
// en cada llamada viaja la conversación entera, otra vez.
using Microsoft.Extensions.AI;

namespace Inspeccion.Asistente;

public sealed class RegistroDeLlamadas(IChatClient interno) : DelegatingChatClient(interno)
{
    private int _numero;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var lista = messages.ToList();
        _numero++;
        Console.WriteLine($"   [llamada {_numero} al modelo] van {lista.Count} mensajes: {Resumir(lista)}");
        // MAF no manda las instrucciones como un mensaje más: van aparte, en las opciones de la llamada.
        if (!string.IsNullOrWhiteSpace(options?.Instructions))
            Console.WriteLine($"      instrucciones, aparte de los mensajes: «{options.Instructions.Trim()}»");
        var herramientas = options?.Tools?.Select(t => t.Name).ToList() ?? [];
        Console.WriteLine($"      herramientas ofrecidas: {(herramientas.Count == 0 ? "ninguna" : string.Join(", ", herramientas))}");
        var inicio = DateTimeOffset.UtcNow;
        var respuesta = await base.GetResponseAsync(lista, options, cancellationToken);
        var segundos = (DateTimeOffset.UtcNow - inicio).TotalSeconds;
        foreach (var contenido in respuesta.Messages.SelectMany(m => m.Contents))
        {
            switch (contenido)
            {
                case FunctionCallContent llamada:
                    var argumentos = string.Join(", ", (llamada.Arguments ?? new Dictionary<string, object?>()).Select(a => $"{a.Key}: {a.Value}"));
                    Console.WriteLine($"      vuelve: pide {llamada.Name}({argumentos})");
                    break;
                case TextContent texto when !string.IsNullOrWhiteSpace(texto.Text):
                    Console.WriteLine($"      vuelve: «{texto.Text.Trim()}»");
                    break;
            }
        }
        var uso = respuesta.Usage;
        Console.WriteLine($"      ({segundos:0.0} s · tokens: {uso?.InputTokenCount} de entrada, {uso?.OutputTokenCount} de salida)");
        return respuesta;
    }

    /// <summary>Cuántos mensajes de cada clase van en el contexto, en orden.</summary>
    private static string Resumir(IEnumerable<ChatMessage> mensajes)
    {
        static string Clase(ChatMessage m) => m.Role.Value switch
        {
            "system" => "instrucciones",
            "user" => "persona",
            "tool" => "resultado de herramienta",
            "assistant" when m.Contents.Any(c => c is FunctionCallContent) => "pedido de herramienta",
            "assistant" => "respuesta del modelo",
            var otro => otro,
        };
        var grupos = new List<(string Clase, int Cuantos)>();
        foreach (var clase in mensajes.Select(Clase))
        {
            if (grupos.Count > 0 && grupos[^1].Clase == clase) grupos[^1] = (clase, grupos[^1].Cuantos + 1);
            else grupos.Add((clase, 1));
        }
        var partes = grupos.Select(g => g.Cuantos == 1 ? g.Clase : $"{g.Cuantos}×{g.Clase}");
        return string.Join(" → ", partes);
    }
}
