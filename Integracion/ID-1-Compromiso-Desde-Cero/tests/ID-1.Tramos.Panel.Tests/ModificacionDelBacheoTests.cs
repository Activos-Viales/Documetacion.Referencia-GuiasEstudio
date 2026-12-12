using System.Net;
using AngleSharp.Html.Parser;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;
using Tramos.Panel.Components.Formularios;
using TestContext = NUnit.Framework.TestContext;

namespace Tramos.Panel.Tests;

/// <summary>
/// La modificación del bacheo en el panel (HC-6), con una API de mentira que guarda el bacheo en memoria y aplica la
/// regla del estado como la aplica el dominio. Lo que se mira: que el panel muestre lo que la API publica, que el acuse
/// salga del bacheo releído, y que cada rechazo quede donde corresponde (el área en su campo; el estado, arriba).
/// </summary>
public class ModificacionDelBacheoTests
{
    private const string Id = "0b1c2d3e-0000-4000-8000-000000000325";

    // El bacheo de la API falsa. NUnit usa una sola instancia por clase: cada prueba lo vuelve al del caso (Preparar).
    private decimal area;
    private string estado = "";

    /// <summary>La API falsa del bacheo del caso: GET lo devuelve; PUT …/area y POST …/reparacion lo cambian.</summary>
    private ApiFalsa Api(HttpResponseMessage? rechazoDelArea = null) => ApiFalsa.Responde((pedido, cuerpo) =>
    {
        var ruta = pedido.RequestUri!.AbsolutePath;
        if (pedido.Method == HttpMethod.Get && ruta == $"/api/bacheos/{Id}")
            return ApiFalsa.Json(HttpStatusCode.OK,
                $$"""{"id":"{{Id}}","tramo":"RN99990020","progresivaKm":3.25,"areaM2":{{area.ToString(System.Globalization.CultureInfo.InvariantCulture)}},"estado":"{{estado}}"}""");
        if (pedido.Method == HttpMethod.Put && ruta == $"/api/bacheos/{Id}/area")
        {
            if (rechazoDelArea is not null) return rechazoDelArea;
            area = System.Text.Json.JsonDocument.Parse(cuerpo!).RootElement.GetProperty("areaM2").GetDecimal();
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
        if (pedido.Method == HttpMethod.Post && ruta == $"/api/bacheos/{Id}/reparacion")
        {
            if (estado == "Reparado")
                return ApiFalsa.Json(HttpStatusCode.UnprocessableEntity,
                    """{"title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El bacheo ya está reparado.","dato":"estado"}""",
                    "application/problem+json");
            estado = "Reparado";
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
        return new HttpResponseMessage(HttpStatusCode.NotFound);
    });

    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar()
    {
        ctx = new BunitContext();
        area = 1.80m;
        estado = "Detectado";
    }

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<ModificacionDelBacheo> Dibujar(ApiFalsa api)
    {
        ctx.Services.AddSingleton(new ModificacionDeBacheos(api.Cliente()));
        var cut = ctx.Render<ModificacionDelBacheo>(p => p.Add(c => c.Id, Guid.Parse(Id)));
        cut.WaitForElement("[data-estado]");
        return cut;
    }

    private static void Mostrar(IRenderedComponent<ModificacionDelBacheo> cut, ApiFalsa api)
    {
        foreach (var p in api.Pedidos) TestContext.Out.WriteLine($"  el panel pidió: {p}");
        TestContext.Out.WriteLine($"  área {cut.Find("[data-area]").TextContent}; estado {cut.Find("[data-estado]").TextContent}");
    }

    [Test]
    public async Task El_detalle_pedido_por_HTTP_muestra_el_bacheo_como_lo_publica_la_API()
    {
        var api = Api();
        using var fabrica = PanelConApiFalsa.Crear(api);
        using var cliente = fabrica.CreateClient();

        var respuesta = await cliente.GetAsync($"/bacheos/{Id}");
        var doc = new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
        TestContext.Out.WriteLine($"GET /bacheos/{Id}: {(int)respuesta.StatusCode}");
        foreach (var p in api.Pedidos) TestContext.Out.WriteLine($"  el panel pidió: {p}");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
        Assert.That(doc.QuerySelector("[data-area]")!.TextContent, Is.EqualTo("1,80 m²"));
        Assert.That(doc.QuerySelector("[data-estado]")!.TextContent, Is.EqualTo("Detectado"));
    }

    [Test]
    public void Corregir_el_area_da_el_acuse_con_el_area_que_devolvio_la_API()
    {
        var api = Api();
        var cut = Dibujar(api);

        cut.Find("#area").Change("2.10");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.That(cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1)));
        Mostrar(cut, api);
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Área corregida: 2,10 m²."));
        Assert.That(cut.Find("[data-area]").TextContent, Is.EqualTo("2,10 m²"));
        Assert.That(api.Pedidos, Does.Contain($"PUT /api/bacheos/{Id}/area {{\"areaM2\":2.10}}"));
    }

    [Test]
    public void El_area_que_rechaza_la_API_queda_al_lado_del_campo_y_no_hay_acuse()
    {
        var api = Api(ApiFalsa.Json(HttpStatusCode.UnprocessableEntity,
            """{"title":"El bacheo no cumple una regla de la modificación.","status":422,"detail":"El área del bacheo tiene que ser mayor que cero.","dato":"areaM2"}""",
            "application/problem+json"));
        var cut = Dibujar(api);

        cut.Find("#area").Change("0");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.That(cut.FindAll(".validation-message"), Has.Count.EqualTo(1)));
        Mostrar(cut, api);
        Assert.That(cut.Find(".validation-message").TextContent.Trim(), Is.EqualTo("El área del bacheo tiene que ser mayor que cero."));
        Assert.That(cut.FindAll("[data-acuse]"), Is.Empty);
        Assert.That(cut.Find("[data-area]").TextContent, Is.EqualTo("1,80 m²"));
    }

    [Test]
    public void Marcar_reparado_pasa_a_reparado_y_la_segunda_vez_muestra_el_rechazo_del_servidor()
    {
        var api = Api();
        var cut = Dibujar(api);

        cut.Find("[data-accion=reparado]").Click();
        cut.WaitForAssertion(() => Assert.That(cut.FindAll("[data-acuse]"), Has.Count.EqualTo(1)));
        Assert.That(cut.Find("[data-acuse]").TextContent, Is.EqualTo("Bacheo marcado reparado."));
        Assert.That(cut.Find("[data-estado]").TextContent, Is.EqualTo("Reparado"));

        cut.Find("[data-accion=reparado]").Click();
        cut.WaitForAssertion(() => Assert.That(cut.FindAll("[data-aviso]"), Has.Count.EqualTo(1)));
        Mostrar(cut, api);
        Assert.That(cut.Find("[data-aviso]").TextContent, Is.EqualTo("El bacheo ya está reparado."));
        Assert.That(cut.FindAll("[data-acuse]"), Is.Empty);
    }
}
