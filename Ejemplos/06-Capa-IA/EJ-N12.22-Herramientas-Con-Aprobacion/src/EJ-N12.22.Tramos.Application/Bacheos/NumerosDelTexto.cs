using System.Globalization;
using System.Text.RegularExpressions;

namespace Tramos.Application.Bacheos;

/// <summary>
/// La regla de EJ-N12.20: un número que el texto de la persona no dice se trata como ausente, aunque el modelo lo haya dado.
/// </summary>
public static partial class NumerosDelTexto
{
    /// <summary>Los números del texto, con coma o con punto decimal («3,2» y «3.2» son 3.2).</summary>
    public static IReadOnlyList<decimal> De(string texto) =>
        Numero().Matches(texto)
            .Select(m => decimal.Parse(m.Value.Replace(',', '.'), CultureInfo.InvariantCulture))
            .ToList();

    public static bool Dice(string texto, decimal valor) => De(texto).Any(n => n == valor);

    [GeneratedRegex(@"[0-9]+(?:[.,][0-9]+)?")]
    private static partial Regex Numero();
}
