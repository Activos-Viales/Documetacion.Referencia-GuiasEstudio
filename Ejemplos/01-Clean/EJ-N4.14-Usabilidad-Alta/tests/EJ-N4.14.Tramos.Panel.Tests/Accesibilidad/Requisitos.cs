using AngleSharp.Dom;
using TestContext = NUnit.Framework.TestContext;

namespace Tramos.Panel.Tests.Accesibilidad;

/// <summary>
/// Los dos requisitos de accesibilidad del alta (ACCESIBILIDAD.md), escritos como comprobaciones sobre el HTML que
/// dibuja bUnit. Cada una devuelve la lista de lo que no cumple: vacía, el requisito pasa; con algo, la prueba falla
/// y dice qué elemento y por qué.
/// </summary>
internal static class Requisitos
{
    /// <summary>Los elementos que el teclado alcanza y usa sin ayuda de un script (WCAG 2.1.1, técnica H91).</summary>
    private static readonly string[] ControlesNativos = ["button", "input", "select", "textarea", "form"];

    /// <summary>
    /// Los eventos que sólo dispara un puntero (mouse, dedo). Un clic sobre un botón o un enlace también lo dispara el
    /// teclado (Enter o Espacio en un botón; Enter en un enlace); sobre un div, no. Un onkeydown en un contenedor no entra: es justamente lo que hace
    /// andar el teclado (Escape cierra el menú de la barra).
    /// </summary>
    private static bool DelPuntero(string evento) =>
        evento is "blazor:onclick" or "blazor:ondblclick" or "blazor:oncontextmenu"
        || evento.StartsWith("blazor:onmouse", StringComparison.Ordinal)
        || evento.StartsWith("blazor:onpointer", StringComparison.Ordinal)
        || evento.StartsWith("blazor:ontouch", StringComparison.Ordinal);

    /// <summary>
    /// A11Y-ALTA-1 (WCAG 2.1.1, nivel A). Todo elemento con un manejador de puntero de Blazor (bUnit los muestra como
    /// atributos «blazor:onclick» y parecidos) tiene que ser un control nativo o un enlace con href, y ningún control
    /// (nativo, enlace con href o elemento con manejador) lleva tabindex negativo: el destino de un foco programático,
    /// como un aviso al que se lleva el foco, puede llevarlo. Las excepciones van con su equivalente de teclado escrito,
    /// y una prueba aparte lo comprueba.
    /// </summary>
    public static List<string> SoloConTeclado(IEnumerable<IElement> elementos, IReadOnlyDictionary<string, string>? excepciones = null)
    {
        var faltas = new List<string>();
        foreach (var e in elementos)
        {
            var eventos = e.Attributes.Select(a => a.Name).Where(DelPuntero).ToArray();
            var tabindex = e.GetAttribute("tabindex");
            if (eventos.Length == 0 && tabindex is null) continue;

            var etiqueta = e.LocalName;
            var nativo = ControlesNativos.Contains(etiqueta) || (etiqueta == "a" && e.HasAttribute("href"));
            var clase = e.ClassList.FirstOrDefault() ?? "";
            var nombre = $"<{etiqueta}{(e.Id is { Length: > 0 } id ? "#" + id : "")}{(clase == "" ? "" : "." + clase)}>";

            if (eventos.Length > 0 && !nativo)
            {
                if (excepciones is not null && excepciones.TryGetValue("." + clase, out var equivalente))
                    TestContext.Out.WriteLine($"  excepción: {nombre} [{string.Join(", ", eventos)}]; con teclado: {equivalente}");
                else
                    faltas.Add($"{nombre} [{string.Join(", ", eventos)}]: no es un control nativo ni un enlace con href; el teclado no llega");
            }
            if ((nativo || eventos.Length > 0) && tabindex is not null && int.TryParse(tabindex, out var t) && t < 0)
                faltas.Add($"{nombre}: tabindex=\"{tabindex}\" lo saca del orden del teclado");
        }
        return faltas;
    }

    /// <summary>Cada campo del formulario tiene su etiqueta (label for=id): es lo que el lector de pantalla lee al llegar.</summary>
    public static List<string> CamposConEtiqueta(IElement raiz)
    {
        var faltas = new List<string>();
        foreach (var campo in raiz.QuerySelectorAll("input, select, textarea"))
        {
            if (campo.GetAttribute("type") is "hidden") continue;
            if (string.IsNullOrEmpty(campo.Id) || raiz.QuerySelector($"label[for='{campo.Id}']") is null)
                faltas.Add($"<{campo.LocalName}#{campo.Id}>: sin label for");
        }
        return faltas;
    }

    /// <summary>
    /// A11Y-ALTA-2 (WCAG 3.3.1, nivel A). El campo con error queda identificado (aria-invalid="true") y el error se
    /// describe en texto: alguno de los elementos que nombra su aria-describedby tiene el texto del mensaje. Devuelve
    /// lo que falta y, en <paramref name="leido"/>, lo que un lector de pantalla asocia al campo.
    /// </summary>
    public static List<string> ErrorIdentificadoYDescrito(IElement raiz, string id, string mensaje, out string leido)
    {
        var faltas = new List<string>();
        var campo = raiz.QuerySelector($"#{id}");
        leido = "";
        if (campo is null) return [$"#{id}: no está"];

        if (campo.GetAttribute("aria-invalid") != "true")
            faltas.Add($"#{id}: sin aria-invalid=\"true\" (el campo no queda identificado)");

        var referidos = (campo.GetAttribute("aria-describedby") ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => raiz.QuerySelector($"#{r}"))
            .Where(r => r is not null)
            .Select(r => r!.TextContent.Trim())
            .Where(t => t != "")
            .ToArray();
        leido = string.Join(" | ", referidos);
        if (!referidos.Any(t => t.Contains(mensaje, StringComparison.Ordinal)))
            faltas.Add($"#{id}: su aria-describedby no lleva al texto «{mensaje}» (lleva a: «{leido}»)");

        return faltas;
    }

    /// <summary>Ningún campo sin error queda marcado como inválido.</summary>
    public static List<string> SoloLosCamposConError(IElement raiz, params string[] conError) =>
        raiz.QuerySelectorAll("[aria-invalid=true]")
            .Where(c => !conError.Contains(c.Id))
            .Select(c => $"#{c.Id}: aria-invalid sin error")
            .ToList();
}
