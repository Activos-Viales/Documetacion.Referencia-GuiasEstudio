// contraste.cs — la relación de contraste entre pares de tokens de color de una hoja CSS.
//
// Uso (.NET 10, programa de un solo archivo):
//   dotnet run contraste.cs -- <hoja.css> <selector> <texto>:<fondo> [<texto>:<fondo> ...]
//
// Lee los tokens con color hexadecimal de seis cifras del bloque :root y, si el selector es otro
// (por ejemplo html[data-theme="dark"]), los de ese bloque encima. Para cada par imprime la relación
// de contraste de WCAG 2.2 (luminancia relativa de sRGB) y si llega a 4,5:1, el piso del texto normal.
// Sale con 1 si algún par queda por debajo de 4,5:1; con 0 si todos pasan; con 2 si falta un token.

using System.Globalization;
using System.Text.RegularExpressions;

if (args.Length < 3)
{
    Console.Error.WriteLine("uso: dotnet run contraste.cs -- <hoja.css> <selector> <texto>:<fondo> ...");
    return 2;
}

var css = File.ReadAllText(args[0]);
var selector = args[1];
var tokens = Leer(css, ":root");
if (selector != ":root")
    foreach (var (nombre, valor) in Leer(css, selector))
        tokens[nombre] = valor;

var rc = 0;
Console.WriteLine($"{Path.GetFileName(args[0])}, {selector}");
foreach (var par in args.Skip(2))
{
    var separador = par.IndexOf(":--", StringComparison.Ordinal);
    var (texto, fondo) = (par[..separador], par[(separador + 1)..]);
    if (!tokens.TryGetValue(texto, out var colorTexto) || !tokens.TryGetValue(fondo, out var colorFondo))
    {
        Console.WriteLine($"  {par}: falta un token con color hexadecimal");
        return 2;
    }

    var relacion = Relacion(colorTexto, colorFondo);
    var veredicto = relacion >= 4.5 ? "pasa 4,5:1"
        : relacion >= 3 ? "NO pasa 4,5:1 (sólo texto grande, 3:1)"
        : "NO pasa 4,5:1 (no apto para texto)";
    if (relacion < 4.5) rc = 1;
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
        $"  {texto} {colorTexto} sobre {fondo} {colorFondo}: {relacion:0.00}:1, {veredicto}"));
}
return rc;

static Dictionary<string, string> Leer(string css, string selector)
{
    var inicio = css.IndexOf(selector + " {", StringComparison.Ordinal);
    if (inicio < 0) throw new ArgumentException($"no hay un bloque «{selector} {{»");
    var fin = css.IndexOf('}', inicio);
    var bloque = css[inicio..fin];
    return Regex.Matches(bloque, @"(--[\w-]+)\s*:\s*(#[0-9A-Fa-f]{6})\b")
        .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value.ToUpperInvariant());
}

static double Luminancia(string hex)
{
    double Canal(int i)
    {
        var c = int.Parse(hex.AsSpan(1 + 2 * i, 2), NumberStyles.HexNumber) / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }
    return 0.2126 * Canal(0) + 0.7152 * Canal(1) + 0.0722 * Canal(2);
}

static double Relacion(string a, string b)
{
    var (la, lb) = (Luminancia(a), Luminancia(b));
    return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
}
