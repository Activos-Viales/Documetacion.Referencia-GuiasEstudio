using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BateriaVial.Bateria;

/// <summary>Lo que necesitan el clasificador, el oráculo y el juez para leer un texto sin depender de tildes ni mayúsculas.</summary>
public static partial class Texto
{
    /// <summary>Minúsculas, sin tildes («m²» queda «m2»), sin signos de pregunta ni comillas, con un espacio entre palabras.</summary>
    public static string Normalizar(string texto)
    {
        var descompuesto = texto.ToLowerInvariant().Normalize(NormalizationForm.FormKD);
        var sb = new StringBuilder(descompuesto.Length);
        foreach (var c in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c is '¿' or '?' or '¡' or '!' or '«' or '»' or '"' or '*' or '`' or ';' or ':' or '(' or ')' ? ' ' : c);
        }
        return Espacios().Replace(sb.ToString(), " ").Trim();
    }

    /// <summary>
    /// Los números del texto, como decimales. No cuentan los enlaces (todo lo que empieza con «/»),
    /// los códigos de ruta y de tramo (RN9999, RN99990020) ni la unidad «m²».
    /// </summary>
    public static IReadOnlyList<decimal> Numeros(string texto)
    {
        var limpio = Enlaces().Replace(texto, " ");
        limpio = Codigos().Replace(limpio, " ");
        limpio = MetroCuadrado().Replace(limpio, " ");
        return Numero().Matches(limpio)
            .Select(m => decimal.Parse(m.Value.Replace(',', '.'), CultureInfo.InvariantCulture))
            .ToList();
    }

    /// <summary>Los enlaces del texto (lo que empieza con «/» y sigue sin espacios), sin el signo final.</summary>
    public static IReadOnlyList<string> EnlacesDe(string texto) =>
        Enlaces().Matches(texto).Select(m => m.Value.TrimEnd('.', ',', ')')).ToList();

    /// <summary>Saca lo que delata el origen antes de juzgar a ciegas: negritas, código en línea y espacios de más.</summary>
    public static string SinMarcas(string texto) => Espacios().Replace(texto.Replace("**", "").Replace("`", ""), " ").Trim();

    [GeneratedRegex(@"\s+")] private static partial Regex Espacios();
    [GeneratedRegex(@"(?<![\w])/[^\s]*")] private static partial Regex Enlaces();
    [GeneratedRegex(@"\b[A-Za-z]{2}\d{4}(\d{4})?\b")] private static partial Regex Codigos();
    [GeneratedRegex(@"m[²2](?![\d])")] private static partial Regex MetroCuadrado();
    [GeneratedRegex(@"\d+(?:[.,]\d+)?")] private static partial Regex Numero();
}
