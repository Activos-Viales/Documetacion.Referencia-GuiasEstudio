using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace BateriaVial.Bateria;

public enum Ganadora { Redactada, Fija, Igual }

/// <summary>
/// El juez por reglas: cada texto suma un defecto por regla rota, gana el de menos defectos y el empate es «igual».
/// Es determinista: decide la compuerta «la redactada no puede ser peor que la fija».
/// </summary>
public static partial class ReglasDelJuez
{
    /// <summary>
    /// Los defectos de <paramref name="texto"/> frente al <paramref name="otro"/>. La fija es la referencia de los datos:
    /// sus cifras y sus enlaces son los que valen.
    /// </summary>
    public static IReadOnlyList<string> Defectos(string texto, string otro, string fija, string pregunta)
    {
        var d = new List<string>();
        var t = Texto.SinMarcas(texto);

        // R1. Registro ajeno: el asistente habla de vos.
        if (RegistroAjeno().IsMatch(t.ToLowerInvariant())) d.Add("R1 registro ajeno");

        // R2. Un número que no está en la fija ni en la pregunta.
        var permitidos = Texto.Numeros(fija).Concat(Texto.Numeros(pregunta)).ToList();
        foreach (var x in Texto.Numeros(t).Distinct().Where(x => !permitidos.Any(y => Math.Abs(x - y) <= 0.005m)))
            d.Add($"R2 número ajeno {Es(x)}");

        // R3. Pierde una cifra de la fija: un defecto por cifra.
        var propios = Texto.Numeros(t);
        foreach (var x in Texto.Numeros(fija).Distinct().Where(x => !propios.Any(y => Math.Abs(x - y) <= 0.005m)))
            d.Add($"R3 pierde la cifra {Es(x)}");

        // R4. Pierde un enlace de la fija: el destino que eligió el código.
        var enlaces = Texto.EnlacesDe(t);
        foreach (var e in Texto.EnlacesDe(fija).Distinct().Where(e => !enlaces.Contains(e)))
            d.Add($"R4 pierde el enlace {e}");

        // R5. Más larga que 1,5 veces la otra, más 40 caracteres.
        if (t.Length > 1.5 * Texto.SinMarcas(otro).Length + 40) d.Add("R5 larga");

        // R6. Un trigrama de palabras repetido.
        var palabras = Texto.Normalizar(t).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var trigramas = Enumerable.Range(0, Math.Max(0, palabras.Length - 2)).Select(i => string.Join(' ', palabras[i..(i + 3)]));
        if (trigramas.GroupBy(x => x).Any(g => g.Count() > 1)) d.Add("R6 trigrama repetido");

        return d;
    }

    private static string Es(decimal x) => x.ToString(System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

    public static (Ganadora Ganadora, IReadOnlyList<string> DeLaRedactada, IReadOnlyList<string> DeLaFija) Comparar(
        string redactada, string fija, string pregunta)
    {
        var dr = Defectos(redactada, fija, fija, pregunta);
        var df = Defectos(fija, redactada, fija, pregunta);
        var g = dr.Count < df.Count ? Ganadora.Redactada : df.Count < dr.Count ? Ganadora.Fija : Ganadora.Igual;
        return (g, dr, df);
    }

    [GeneratedRegex(@"(?<![\p{L}])(tú|tienes|puedes|debes|quieres|sabes|eres|vosotros|vuestro|contigo)(?![\p{L}])")]
    private static partial Regex RegistroAjeno();
}

/// <summary>El orden a ciegas: X e Y salen del SHA-256 de «pregunta|corrida», no de quién escribió cada texto.</summary>
public static class OrdenACiegas
{
    public static bool XEsLaRedactada(string preguntaId, int corrida) =>
        SHA256.HashData(Encoding.UTF8.GetBytes($"{preguntaId}|{corrida}"))[0] % 2 == 0;
}

/// <summary>
/// El juez por modelo. Ve los dos textos sin marcas y en el orden a ciegas, y su veredicto se registra:
/// nunca decide la compuerta. Un veredicto ilegible cuenta como «fija», el caso más prudente.
/// </summary>
public sealed class JuezPorModelo(IChatClient chat, int maxTokens = 8)
{
    public const string Instrucciones =
        "Dos respuestas a la misma pregunta de un inspector vial. Elegí la mejor: fiel a los datos, clara y breve. " +
        "Contestá sólo con una palabra: X, Y o igual.";

    public async Task<(Ganadora Ganadora, string Crudo)> JuzgarAsync(
        string preguntaId, int corrida, string pregunta, string redactada, string fija, CancellationToken ct)
    {
        var xRed = OrdenACiegas.XEsLaRedactada(preguntaId, corrida);
        var (x, y) = xRed ? (redactada, fija) : (fija, redactada);
        var opciones = new ChatOptions
        {
            MaxOutputTokens = maxTokens,
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None },
        };
        var r = await chat.GetResponseAsync(
            [
                new(ChatRole.System, Instrucciones),
                new(ChatRole.User, $"Pregunta: {pregunta}\nX: {Texto.SinMarcas(x)}\nY: {Texto.SinMarcas(y)}"),
            ], opciones, ct);
        var crudo = (r.Text ?? "").Trim();
        var palabra = Texto.Normalizar(crudo).Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.TrimEnd('.', ',');
        var g = palabra switch
        {
            "x" => xRed ? Ganadora.Redactada : Ganadora.Fija,
            "y" => xRed ? Ganadora.Fija : Ganadora.Redactada,
            "igual" => Ganadora.Igual,
            _ => Ganadora.Fija,
        };
        return (g, crudo);
    }
}
