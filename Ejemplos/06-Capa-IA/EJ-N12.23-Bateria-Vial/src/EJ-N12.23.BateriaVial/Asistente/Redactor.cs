using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;

namespace BateriaVial.Asistente;

/// <summary>Pone en palabras una respuesta que el código ya decidió.</summary>
public interface IRedactor
{
    /// <summary>«plantilla», «guion» o el nombre del modelo: va en el rótulo de la corrida.</summary>
    string Nombre { get; }

    Task<string> RedactarAsync(string pregunta, RespuestaFija fija, CancellationToken ct);
}

/// <summary>Sin modelo: la respuesta es la plantilla, palabra por palabra.</summary>
public sealed class RedactorDePlantilla : IRedactor
{
    public string Nombre => "plantilla";

    public Task<string> RedactarAsync(string pregunta, RespuestaFija fija, CancellationToken ct) => Task.FromResult(fija.Texto);
}

/// <summary>
/// Con un IChatClient: el servidor Ollama local o un cliente guionado. El pedido lleva la respuesta fija y pide
/// no agregar nada; lo que diga el modelo lo juzgan después el oráculo y las reglas, no este código.
/// </summary>
public sealed class RedactorConModelo(IChatClient chat, string nombre, int maxTokens = 120) : IRedactor
{
    public const string Instrucciones =
        "Sos el asistente de un panel de tramos viales. Reescribí la respuesta fija para la pregunta, en español rioplatense, " +
        "con voseo, en una o dos oraciones. No agregues cifras, fechas, nombres ni enlaces que no estén en la respuesta fija. " +
        "Copiá las cifras y los enlaces tal cual. Si la respuesta fija dice que algo no se puede o no se sabe, decilo igual.";

    public string Nombre => nombre;

    /// <summary>Las opciones de cada llamada: razonamiento apagado, tope de tokens y contexto corto (el servidor es lento).</summary>
    public ChatOptions Opciones()
    {
        var o = new ChatOptions
        {
            MaxOutputTokens = maxTokens,
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None },
        };
        o.AddOllamaOption(OllamaOption.NumCtx, 2048);
        return o;
    }

    public async Task<string> RedactarAsync(string pregunta, RespuestaFija fija, CancellationToken ct)
    {
        List<ChatMessage> mensajes =
        [
            new(ChatRole.System, Instrucciones),
            new(ChatRole.User, $"Pregunta: {pregunta}\nRespuesta fija: {fija.Texto}"),
        ];
        var r = await chat.GetResponseAsync(mensajes, Opciones(), ct);
        return (r.Text ?? "").Trim();
    }
}
