using System.Drawing;
using System.Text.RegularExpressions;

namespace Tramos.Panel.Tests;

/// <summary>
/// «Una pantalla nueva no escribe CSS», medido sobre los archivos del panel. Son cuatro pruebas porque
/// cada una sola deja pasar algo: sin etiqueta style puede haber un atributo style con un color;
/// sin color literal puede haber una clase inventada que no está en la hoja; y con todo eso en orden,
/// una regla puede borrar el contorno del foco.
/// </summary>
public partial class HojaTests
{
    [GeneratedRegex(@"<style|\sstyle=", RegexOptions.IgnoreCase)]
    private static partial Regex Estilo();

    [GeneratedRegex(@"#[0-9a-fA-F]{3,8}\b|\b(?:rgba?|hsla?)\(")]
    private static partial Regex ColorLiteral();

    // El valor de una declaración de CSS («propiedad: valor»), donde puede haber un color con nombre.
    [GeneratedRegex(@"(?<![\w-])[a-z-]+\s*:\s*([^;{}]+)")]
    private static partial Regex Declaracion();

    // En un componente, un color con nombre va en un atributo de SVG: fill, stroke o color.
    [GeneratedRegex(@"\b(?:fill|stroke|color)=""([a-zA-Z]+)""")]
    private static partial Regex AtributoDeColor();

    [GeneratedRegex(@"/\*.*?\*/")]
    private static partial Regex Comentario();

    [GeneratedRegex(@"[a-zA-Z]+")]
    private static partial Regex Palabra();

    [GeneratedRegex(@"\boutline(?:-style|-width)?\s*:\s*(?:none|0)\b")]
    private static partial Regex ContornoAnulado();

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

    // Las hojas que no son de la pantalla: los dos archivos de tokens, donde viven los colores, y la hoja
    // aislada del modal de reconexión, que viene así de la plantilla de .NET y no se toca.
    private static readonly string[] HojasConColores = ["tokens.css", "marca.css", "ReconnectModal.razor.css"];

    private static IEnumerable<(string Ruta, string[] Lineas)> HojasDelPanel() =>
        Fuentes.Archivos("*.css").Where(a => !HojasConColores.Contains(Path.GetFileName(a.Ruta)));

    // Un color con nombre de CSS (white, red, teal…): los mismos nombres que conoce System.Drawing.Color.
    // Quedan afuera transparent y los colores del sistema operativo (Window, Menu…).
    private static bool EsColorConNombre(string palabra)
    {
        var color = Color.FromName(palabra);
        return color.IsKnownColor && !color.IsSystemColor && color != Color.Transparent;
    }

    private static IEnumerable<string> ColoresConNombre(string ruta, string[] lineas, Regex donde) =>
        lineas.SelectMany((linea, i) => donde.Matches(Comentario().Replace(linea, ""))
            .SelectMany(m => Palabra().Matches(m.Groups[1].Value).Select(p => p.Value))
            .Where(EsColorConNombre)
            .Select(color => $"{ruta}:{i + 1}: {color}"));

    [Test]
    public void Ningun_color_literal_fuera_de_los_tokens()
    {
        // Los colores sólo están en css/tokens.css y css/marca.css. Las demás hojas (panel.css y las aisladas
        // *.razor.css) y los componentes usan var(--…): ni hexadecimal, ni rgb/hsl, ni un color con nombre.
        var hojas = HojasDelPanel().ToArray();
        var componentes = Fuentes.Archivos("*.razor").ToArray();
        TestContext.Out.WriteLine($"hojas revisadas: {string.Join(", ", hojas.Select(h => h.Ruta))}");

        var hallazgos = Hallazgos(hojas.Concat(componentes), ColorLiteral())
            .Concat(hojas.SelectMany(h => ColoresConNombre(h.Ruta, h.Lineas, Declaracion())))
            .Concat(componentes.SelectMany(c => ColoresConNombre(c.Ruta, c.Lineas, AtributoDeColor())))
            .ToArray();
        foreach (var h in hallazgos) TestContext.Out.WriteLine(h);

        Assert.That(hallazgos, Is.Empty, "un color literal no cambia con el tema");
    }

    [Test]
    public void El_foco_visible_esta_en_la_hoja_y_nadie_lo_anula()
    {
        // panel.css dibuja el contorno del foco en enlaces y botones; ninguna hoja del panel lo borra.
        var hojas = HojasDelPanel().ToArray();
        var reglasDelFoco = hojas.SelectMany(h => h.Lineas).Where(l => l.Contains(":focus-visible")).ToArray();
        var anulados = Hallazgos(hojas, ContornoAnulado()).ToArray();
        foreach (var r in reglasDelFoco) TestContext.Out.WriteLine($"foco: {r.Trim()}");
        foreach (var a in anulados) TestContext.Out.WriteLine($"anulado: {a}");

        Assert.Multiple(() =>
        {
            Assert.That(reglasDelFoco, Has.Some.Contains("a:focus-visible"), "los enlaces muestran el foco");
            Assert.That(reglasDelFoco, Has.Some.Contains("button:focus-visible"), "los botones muestran el foco");
            Assert.That(anulados, Is.Empty, "outline: none o 0 deja a quien usa el teclado sin saber dónde está");
        });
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
