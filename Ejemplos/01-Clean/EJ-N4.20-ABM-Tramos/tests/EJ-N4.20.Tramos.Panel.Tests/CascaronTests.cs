using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.Panel.Tests;

/// <summary>
/// El panel corre dentro de la prueba y se le piden páginas por HTTP. Lo que se mira es el HTML que manda
/// el servidor: el mismo que recibe el navegador antes de conectar el circuito.
/// </summary>
public class CascaronTests
{
    private WebApplicationFactory<Program> fabrica = null!;
    private HttpClient cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        // La lista y el detalle de los tramos leen la API: aquí, una de mentira con los dos tramos del conjunto de ejemplo.
        fabrica = PanelConApiFalsa.Crear(new ApiDeTramosFalsa().Handler);
        cliente = fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Bajar()
    {
        cliente.Dispose();
        fabrica.Dispose();
    }

    private async Task<IDocument> Pedir(string ruta)
    {
        var respuesta = await cliente.GetAsync(ruta);
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200), $"GET {ruta}");
        return new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
    }

    [TestCase("/")]
    [TestCase("/zonas")]
    [TestCase("/rutas")]
    [TestCase("/tramos")]
    [TestCase("/tramos/8f1c2a3e-0000-4000-8000-000000000020")]
    [TestCase("/bacheos")]
    public async Task Cada_seccion_trae_la_barra_el_menu_y_la_pagina(string ruta)
    {
        var doc = await Pedir(ruta);

        Assert.That(doc.QuerySelector("header.topbar"), Is.Not.Null, "barra superior");
        Assert.That(doc.QuerySelector("aside#menu-lateral"), Is.Not.Null, "menú lateral");
        Assert.That(doc.QuerySelector("main.wrap"), Is.Not.Null, "la página");
    }

    [TestCase("/", "Inicio")]
    [TestCase("/zonas", "Zonas")]
    [TestCase("/rutas", "Rutas")]
    [TestCase("/tramos", "Tramos")]
    [TestCase("/tramos/8f1c2a3e-0000-4000-8000-000000000020", "Tramos")]
    [TestCase("/tramos/00000000-0000-0000-0000-000000000012", "Tramos")]
    [TestCase("/bacheos", "Bacheos")]
    public async Task El_item_activo_sale_de_la_ruta(string ruta, string esperado)
    {
        var doc = await Pedir(ruta);

        var activos = doc.QuerySelectorAll("#menu-lateral a.is-active")
            .Select(a => $"{a.TextContent.Trim()} (aria-current={a.GetAttribute("aria-current") ?? "no"})")
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> {string.Join(", ", activos)}");

        Assert.That(activos, Is.EqualTo(new[] { $"{esperado} (aria-current=page)" }));
    }

    [TestCase("/tramos/00000000-0000-0000-0000-000000000012", "red-vial")]
    [TestCase("/bacheos", "activos")]
    public async Task El_grupo_del_item_activo_llega_abierto(string ruta, string grupo)
    {
        var doc = await Pedir(ruta);

        var abiertos = doc.QuerySelectorAll("#menu-lateral .sidebar__submenu")
            .Where(s => !s.HasAttribute("hidden"))
            .Select(s => s.Id)
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> abiertos: {string.Join(", ", abiertos)}");

        Assert.That(abiertos, Is.EqualTo(new[] { $"grupo-{grupo}" }));
    }

    [TestCase("/")]
    [TestCase("/zonas")]
    [TestCase("/rutas")]
    [TestCase("/tramos")]
    [TestCase("/tramos/8f1c2a3e-0000-4000-8000-000000000020")]
    [TestCase("/tramos/00000000-0000-0000-0000-000000000012")]
    [TestCase("/bacheos")]
    public async Task La_pagina_tiene_cuatro_zonas_en_orden(string ruta)
    {
        var doc = await Pedir(ruta);

        var zonas = doc.QuerySelector("main.wrap")!.Children
            .Select(e => $"{e.LocalName}.{e.ClassList.FirstOrDefault()}")
            .ToArray();
        TestContext.Out.WriteLine($"{ruta} -> {string.Join(" | ", zonas)}");

        Assert.That(zonas, Has.Length.EqualTo(4));
        Assert.That(zonas.Take(3), Is.EqualTo(new[] { "nav.crumb", "div.head", "div.section-label" }));
        Assert.That(doc.QuerySelector("main.wrap .head h1"), Is.Not.Null, "la cabecera lleva el título");
    }

    [Test]
    public async Task El_tema_se_aplica_antes_que_las_hojas_y_nada_viene_de_otro_sitio()
    {
        var doc = await Pedir("/");

        var cabecera = doc.Head!.Children.ToList();
        var tema = cabecera.FindIndex(e => e.LocalName == "script" && (e.GetAttribute("src") ?? "").Contains("js/tema"));
        var hojas = cabecera
            .Where(e => e.LocalName == "link" && e.GetAttribute("rel") == "stylesheet")
            .Select(e => (Indice: cabecera.IndexOf(e), Href: e.GetAttribute("href")!))
            .ToList();
        foreach (var (indice, href) in hojas) TestContext.Out.WriteLine($"{indice}: {href}");
        TestContext.Out.WriteLine($"tema.js en la posición {tema}");

        Assert.That(tema, Is.GreaterThanOrEqualTo(0), "tema.js en el <head>");
        Assert.That(hojas.All(h => h.Indice > tema), "tema.js antes de toda hoja");
        Assert.That(hojas, Has.Count.GreaterThanOrEqualTo(4));
        Assert.That(hojas[0].Href, Does.Contain("_content/Componentes/componentes"), "primero la biblioteca: el panel pisa sus tokens");
        Assert.That(hojas[1].Href, Does.Contain("css/tokens"), "después los tokens del panel");
        Assert.That(hojas[2].Href, Does.Contain("css/marca"), "después la marca, que pisa los de la marca");
        Assert.That(hojas[3].Href, Does.Contain("css/panel"), "al final los bloques, que sólo usan tokens");

        var externos = doc.QuerySelectorAll("[src], link[href]")
            .Select(e => e.GetAttribute("src") ?? e.GetAttribute("href")!)
            .Where(u => u.StartsWith("http:") || u.StartsWith("https:") || u.StartsWith("//"))
            .ToArray();
        Assert.That(externos, Is.Empty, "sin CDN: todo sale del panel");

        Assert.That(doc.DocumentElement.HasAttribute("data-theme"), Is.False, "el servidor manda el claro");
    }
}
