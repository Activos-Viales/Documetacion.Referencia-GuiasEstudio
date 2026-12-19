using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Inspeccion.Busqueda.Application;

/// <summary>
/// La lista por términos: ordena los fragmentos por las palabras que comparten con la pregunta. Ordena; no filtra
/// ni cuenta (un dato exacto, como cuántos bacheos tiene un tramo, va por el caso de uso).
/// Es la línea base léxica de T-N12.4.3, ahora parte de la búsqueda. No es BM25.
///
/// Criterio de la guía, sin fuente externa:
/// - Normalización: minúsculas, sin tildes, sin palabras vacías y con un plural simple quitado. Un código como
///   «FL-3» queda entero («fl-3»): es lo que el parecido de significado no distingue.
/// - Puntaje: cada término distinto que comparte con la pregunta suma 1 + ln(N / df), donde N es la cantidad de
///   fragmentos que quien pregunta puede leer y df, en cuántos de ellos aparece el término. Un término raro (un
///   código) pesa más que uno que está en todas las fichas («metros»).
/// </summary>
public sealed partial class ListaPorTerminos(IReadOnlyList<Fragmento> fragmentos)
{
    private readonly IReadOnlyList<(Fragmento Fragmento, HashSet<string> Terminos)> _indice =
        fragmentos.Select(f => (f, Terminos(f.Indexable).ToHashSet(StringComparer.Ordinal))).ToList();

    /// <summary>
    /// Los fragmentos de nivel ≤ <paramref name="nivel"/> que comparten al menos un término con la pregunta, de mayor
    /// a menor puntaje (un empate, por id). El permiso va antes de puntuar: lo que no se puede leer no entra ni en el
    /// conteo de N y df.
    /// </summary>
    public IReadOnlyList<Puntuado> Ordenar(string pregunta, int nivel)
    {
        var permitidos = _indice.Where(e => e.Fragmento.Nivel <= nivel).ToList();
        var deLaPregunta = Terminos(pregunta).Distinct(StringComparer.Ordinal).ToList();
        if (permitidos.Count == 0 || deLaPregunta.Count == 0) return [];

        var peso = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var t in deLaPregunta)
        {
            var df = permitidos.Count(e => e.Terminos.Contains(t));
            peso[t] = df == 0 ? 0 : 1 + Math.Log((double)permitidos.Count / df);
        }

        return permitidos
            .Select(e => new Puntuado(e.Fragmento.Id, deLaPregunta.Where(e.Terminos.Contains).Sum(t => peso[t])))
            .Where(p => p.Puntaje > 0)
            .OrderByDescending(p => p.Puntaje)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>Los términos de un texto, ya normalizados, en orden y con repeticiones.</summary>
    public static IEnumerable<string> Terminos(string texto)
    {
        foreach (Match m in Palabra().Matches(SinTildes(texto.ToLowerInvariant())))
        {
            var palabra = m.Value;
            if (PalabrasVacias.Contains(palabra)) continue;
            yield return Singular(palabra);
        }
    }

    private static string SinTildes(string texto)
    {
        var sb = new StringBuilder(texto.Length);
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Un plural simple: «fisuras» → «fisura», «transversales» → «transversal». Los códigos no se tocan.</summary>
    private static string Singular(string palabra)
    {
        if (palabra.Length <= 3 || palabra.Any(char.IsDigit)) return palabra;
        foreach (var fin in FinalesDePlural)
        {
            if (palabra.EndsWith(fin, StringComparison.Ordinal)) return palabra[..^2];
        }
        return palabra.EndsWith('s') ? palabra[..^1] : palabra;
    }

    private static readonly string[] FinalesDePlural = ["ones", "ales", "eles", "ares", "ores"];

    // Una palabra o un código con guiones: «fl-3», «rn99990020», «fisura».
    [GeneratedRegex(@"[a-z0-9]+(?:-[a-z0-9]+)*")]
    private static partial Regex Palabra();

    private static readonly HashSet<string> PalabrasVacias = new(StringComparer.Ordinal)
    {
        "a", "al", "ante", "antes", "como", "con", "cual", "cuando", "cuanto", "cuantos", "cuantas", "de", "del",
        "desde", "donde", "dice", "e", "el", "en", "entre", "es", "esta", "este", "esto", "hay", "la", "las", "le",
        "lo", "los", "mas", "muy", "no", "o", "para", "pero", "por", "que", "se", "si", "sin", "sobre", "son", "su",
        "sus", "u", "un", "una", "unas", "uno", "unos", "y", "ya",
        // Toda pregunta nombra «el manual»: no distingue ningún fragmento.
        "manual",
    };
}
