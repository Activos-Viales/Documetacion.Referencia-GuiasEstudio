using System.Net;
using AngleSharp.Html.Parser;

namespace Tramos.Panel.Tests;

/// <summary>
/// La lista de bacheos con el acuse, pedida al panel por HTTP como la pide el navegador, con una API de mentira.
/// El acuse sale de la lista que devolvió el servidor: si el bacheo recién guardado no está en ella, no hay acuse.
/// </summary>
public class ListaDeBacheosTests
{
    private const string Id = "0b1c2d3e-0000-4000-8000-000000000325";

    private const string UnBacheo =
        $$"""[{"id":"{{Id}}","tramo":"RN99990020","progresivaKm":3.25,"areaM2":1.80,"estado":"Detectado"}]""";

    private static async Task<AngleSharp.Html.Dom.IHtmlDocument> Pedir(ApiFalsa api, string ruta)
    {
        using var fabrica = PanelConApiFalsa.Crear(api);
        using var cliente = fabrica.CreateClient();
        var respuesta = await cliente.GetAsync(ruta);
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200), $"GET {ruta}");
        var doc = new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
        TestContext.Out.WriteLine($"GET {ruta}");
        foreach (var p in api.Pedidos) TestContext.Out.WriteLine($"  el panel pidió: {p}");
        TestContext.Out.WriteLine("  " + doc.QuerySelector("main.wrap .contenido")!.TextContent.Trim().ReplaceLineEndings(" "));
        return doc;
    }

    [Test]
    public async Task Con_el_id_que_esta_en_la_lista_hay_acuse()
    {
        var doc = await Pedir(ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.OK, UnBacheo)), $"/bacheos?nuevo={Id}");

        Assert.That(doc.QuerySelector("[data-acuse]")!.TextContent.Trim(),
            Is.EqualTo("Bacheo guardado en el tramo RN99990020, progresiva 3,25 km."));
        Assert.That(doc.QuerySelectorAll("table.dtable tbody tr"), Has.Length.EqualTo(1));
    }

    [Test]
    public async Task Con_un_id_que_no_esta_no_hay_acuse()
    {
        var doc = await Pedir(ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.OK, UnBacheo)),
            $"/bacheos?nuevo={Guid.Empty}");

        Assert.That(doc.QuerySelector("[data-acuse]"), Is.Null);
        Assert.That(doc.QuerySelector(".contenido > [role=status]")!.TextContent.Trim(), Is.Empty, "la región viva está, vacía");
    }

    [Test]
    public async Task Sin_bacheos_el_vacio_dice_que_todavia_no_hay()
    {
        var doc = await Pedir(ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.OK, "[]")), "/bacheos");

        Assert.That(doc.QuerySelector(".contenido .msg-state")!.TextContent, Does.Contain("Todavía no hay bacheos"));
    }

    [Test]
    public async Task Si_la_API_no_responde_lo_dice_y_no_muestra_una_lista_vacia()
    {
        var doc = await Pedir(ApiFalsa.Caida(), $"/bacheos?nuevo={Id}");

        Assert.That(doc.QuerySelector("[role=alert]")!.TextContent, Does.Contain("el servidor no respondió"));
        Assert.That(doc.QuerySelector("[data-acuse]"), Is.Null, "sin lista, sin acuse");
    }
}
