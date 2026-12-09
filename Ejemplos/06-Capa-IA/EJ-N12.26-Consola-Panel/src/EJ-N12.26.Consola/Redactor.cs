using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Consola;

/// <summary>
/// La redacción con IA: reescribe una respuesta fija ya calculada, por partes, y después la valida. El modelo no
/// decide nada: los datos, los destinos y el permiso ya los decidió el código. Habla con cualquier IChatClient:
/// sin modelo, el cliente guionado (ChatGuionado); con modelo, el adaptador del proveedor (EJ-N12.25).
/// </summary>
public sealed partial class Redactor(IChatClient chat)
{
    private const string Instruccion =
        "Reescribí la respuesta en una o dos oraciones claras para un inspector vial. " +
        "No agregues datos, números, códigos ni enlaces que no estén en la respuesta. Respondé sólo el texto.";

    /// <summary>Los fragmentos tal como llegan. Son provisionales: nada de esto se muestra como respuesta.</summary>
    public async IAsyncEnumerable<string> RedactarAsync(string pregunta, string respuestaFija,
        [EnumeratorCancellation] CancellationToken ct)
    {
        List<ChatMessage> mensajes =
        [
            new(ChatRole.System, Instruccion),
            new(ChatRole.User, $"Pregunta: {pregunta}\nRespuesta: {respuestaFija}"),
        ];
        var opciones = new ChatOptions { Temperature = 0.2f, MaxOutputTokens = 120 };
        await foreach (var parte in chat.GetStreamingResponseAsync(mensajes, opciones, ct))
            if (!string.IsNullOrEmpty(parte.Text))
                yield return parte.Text;
    }

    /// <summary>
    /// La redacción vale sólo si no inventa: cada número y cada código que trae tiene que estar en la respuesta fija,
    /// y no puede traer marcas ni direcciones. Si no pasa, se muestra la respuesta fija.
    /// </summary>
    public static bool EsValida(string redaccion, string respuestaFija)
    {
        if (string.IsNullOrWhiteSpace(redaccion) || redaccion.Contains('<') || redaccion.Contains("://"))
            return false;
        var permitidos = Fichas().Matches(respuestaFija).Select(m => Normalizar(m.Value)).ToHashSet();
        return Fichas().Matches(redaccion).All(m => permitidos.Contains(Normalizar(m.Value)));
    }

    private static string Normalizar(string ficha) => ficha.Replace('.', ',').ToUpperInvariant();

    /// <summary>Un número (con coma o punto) o un código como RN9999 o RN99990020.</summary>
    [GeneratedRegex(@"[A-Za-z]{2}\d{4,8}|\d+(?:[.,]\d+)?")]
    private static partial Regex Fichas();
}
