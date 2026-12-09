using System.Text.RegularExpressions;

namespace Tramos.Panel.Tests;

/// <summary>
/// «Una pantalla nueva no escribe CSS», medido sobre los archivos del panel. Son tres pruebas porque
/// cada una sola deja pasar algo: sin etiqueta style puede haber un atributo style con un color;
/// sin color literal puede haber una clase inventada que no está en la hoja.
/// </summary>
public partial class HojaTests
{
    [GeneratedRegex(@"<style|\sstyle=", RegexOptions.IgnoreCase)]
    private static partial Regex Estilo();

    [GeneratedRegex(@"#[0-9a-fA-F]{3,8}\b|\b(?:rgba?|hsla?)\(")]
    private static partial Regex ColorLiteral();

    [GeneratedRegex(@"\b(?:class|ActiveClass)=""([^""@]*)""")]
    private static partial Regex ClaseFija();

    [GeneratedRegex(@"\bclass=""@\((.*?)\)""")]
    private static partial Regex ClaseCalculada();

    [GeneratedRegex(@"""([a-z][a-z0-9_ -]*)""")]
    private static partial Regex Literal();

    [GeneratedRegex(@"\.(-?[_a-zA-Z][\w-]*)")]
    private static partial Regex ClaseDefinida();

    private static IEnumerable<string> Hallazgos(IEnumerable<(string Ruta, string[] Lineas)> archivos, Regex regla) =>
        archivos.SelectMany(a => a.Lineas
            .Select((linea, i) => (linea, i))
            .Where(x => regla.IsMatch(x.linea))
            .Select(x => $"{a.Ruta}:{x.i + 1}: {x.linea.Trim()}"));

    [Test]
    public void Ningun_componente_escribe_estilos()
    {
        var hallazgos = Hallazgos(Fuentes.Archivos("*.razor"), Estilo()).ToArray();
        foreach (var h in hallazgos) TestContext.Out.WriteLine(h);

        Assert.That(hallazgos, Is.Empty, "ni <style> ni style= en un componente");
    }

    [Test]
    public void Ningun_color_literal_fuera_de_los_tokens()
    {
        // Los colores sólo están en css/tokens.css y css/marca.css. La hoja de bloques y los componentes usan var(--…).
        var archivos = Fuentes.Archivos("*.razor").Concat(Fuentes.Archivos("panel.css"));
        var hallazgos = Hallazgos(archivos, ColorLiteral()).ToArray();
        foreach (var h in hallazgos) TestContext.Out.WriteLine(h);

        Assert.That(hallazgos, Is.Empty, "un color literal no cambia con el tema");
    }

    [Test]
    public void Cada_clase_de_un_componente_esta_en_la_hoja()
    {
        var definidas = Fuentes.Archivos("*.css")
            .SelectMany(a => a.Lineas)
            .SelectMany(l => ClaseDefinida().Matches(l).Select(m => m.Groups[1].Value))
            .ToHashSet();

        var usadas = Fuentes.Archivos("*.razor")
            .SelectMany(a => a.Lineas.SelectMany(l =>
                ClaseFija().Matches(l).Select(m => m.Groups[1].Value)
                    .Concat(ClaseCalculada().Matches(l).SelectMany(m =>
                        Literal().Matches(m.Groups[1].Value).Select(x => x.Groups[1].Value)))
                    .SelectMany(v => v.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    .Select(clase => (a.Ruta, clase))))
            .ToArray();

        var faltan = usadas.Where(u => !definidas.Contains(u.clase))
            .Select(u => $"{u.Ruta}: .{u.clase}")
            .Distinct()
            .ToArray();
        TestContext.Out.WriteLine($"{usadas.Select(u => u.clase).Distinct().Count()} clases usadas; {definidas.Count} definidas en las hojas");
        foreach (var f in faltan) TestContext.Out.WriteLine($"falta: {f}");

        Assert.That(faltan, Is.Empty, "una clase que no está en la hoja es CSS que alguien va a escribir");
    }
}
