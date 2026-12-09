using System.Net;
using Bunit;
using TestContext = NUnit.Framework.TestContext;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Panel.Api;
using Tramos.Panel.Components.Formularios;

namespace Tramos.Panel.Tests;

/// <summary>
/// El formulario del alta de un bacheo, sin navegador (bUnit) y con una API de mentira. Lo que se mira: que el
/// formulario sólo anticipe que no falte nada, que el rechazo del servidor quede al lado del campo que nombra, con
/// lo escrito intacto, y que la pantalla avance sólo cuando el servidor dijo que sí.
/// </summary>
public class FormularioDeBacheoTests
{
    private BunitContext ctx = null!;

    [SetUp]
    public void Preparar() => ctx = new BunitContext();

    [TearDown]
    public void Limpiar() => ctx.Dispose();

    private IRenderedComponent<FormularioDeBacheo> Dibujar(ApiFalsa api)
    {
        ctx.Services.AddSingleton(new ClienteDeBacheos(api.Cliente()));
        return ctx.Render<FormularioDeBacheo>();
    }

    private static void Cargar(IRenderedComponent<FormularioDeBacheo> cut, string tramo, string progresiva, string area)
    {
        cut.Find("#tramo").Change(tramo);
        cut.Find("#progresiva").Change(progresiva);
        cut.Find("#area").Change(area);
    }

    private string Direccion => ctx.Services.GetRequiredService<NavigationManager>().Uri;

    private static string[] Mensajes(IRenderedComponent<FormularioDeBacheo> cut) =>
        cut.FindAll(".validation-message").Select(m => m.TextContent.Trim()).ToArray();

    [Test]
    public void Sin_datos_no_se_llama_a_la_API_y_cada_campo_dice_que_falta()
    {
        var api = new ApiFalsa((_, _) => throw new AssertionException("no debía llamar a la API"));
        var cut = Dibujar(api);

        cut.Find("form").Submit();

        TestContext.Out.WriteLine(string.Join(" | ", Mensajes(cut)));
        Assert.That(api.Pedidos, Is.Empty);
        Assert.That(Mensajes(cut), Is.EqualTo(new[] { "Escriba el código del tramo.", "Escriba la progresiva, en km.", "Escriba el área, en m²." }));
    }

    [Test]
    public void Un_422_del_centro_va_al_campo_que_nombra_y_lo_escrito_queda()
    {
        const string rechazo = """
            {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","dato":"progresivaKm"}
            """;
        var api = ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.UnprocessableEntity, rechazo, "application/problem+json"));
        var cut = Dibujar(api);
        var antes = Direccion;

        Cargar(cut, "RN99990020", "13", "1.80");
        cut.Find("form").Submit();

        cut.Hasta(() => cut.FindAll(".validation-message"), Has.Count.EqualTo(1));
        foreach (var p in api.Pedidos) TestContext.Out.WriteLine(p);
        TestContext.Out.WriteLine(cut.Find("#progresiva").ParentElement!.OuterHtml);

        var fila = cut.Find("#progresiva").ParentElement!;
        Assert.That(fila.QuerySelector(".validation-message")!.TextContent.Trim(),
            Is.EqualTo("El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km."), "al lado de la progresiva");
        Assert.That(cut.Find("#progresiva").ClassList, Does.Contain("invalid"));
        Assert.That(cut.FindAll("[data-aviso]"), Is.Empty, "no es un error genérico");
        Assert.That(cut.Find("[role=alert]").TextContent.Trim(), Is.Empty, "la región viva está, vacía");
        Assert.That(cut.Find("#tramo").GetAttribute("value"), Is.EqualTo("RN99990020"), "lo escrito queda");
        Assert.That(cut.Find("#progresiva").GetAttribute("value"), Is.EqualTo("13"));
        Assert.That(cut.Find("#area").GetAttribute("value"), Is.EqualTo("1.80"));
        Assert.That(Direccion, Is.EqualTo(antes), "sin acuse: no se fue de la pantalla");
    }

    [Test]
    public void El_mensaje_del_servidor_se_borra_cuando_se_cambia_su_campo()
    {
        const string rechazo = """
            {"type":"https://tools.ietf.org/html/rfc4918#section-11.2","title":"El bacheo no cumple una regla del alta.","status":422,"detail":"El bacheo tiene que estar dentro del tramo: entre 0.000 y 12.500 km.","dato":"progresivaKm"}
            """;
        var api = ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.UnprocessableEntity, rechazo, "application/problem+json"));
        var cut = Dibujar(api);

        Cargar(cut, "RN99990020", "13", "1.80");
        cut.Find("form").Submit();
        cut.Hasta(() => cut.FindAll(".validation-message"), Has.Count.EqualTo(1));
        TestContext.Out.WriteLine($"después del 422: {string.Join(" | ", Mensajes(cut))}");

        cut.Find("#progresiva").Change("3.25");

        TestContext.Out.WriteLine($"después de cambiar la progresiva: [{string.Join(" | ", Mensajes(cut))}]");
        Assert.That(Mensajes(cut), Is.Empty, "el mensaje del servidor se fue con el cambio");
        Assert.That(cut.Find("#progresiva").ClassList, Does.Not.Contain("invalid"));
    }

    [Test]
    public void Un_400_del_contrato_tambien_va_a_su_campo()
    {
        const string rechazo = """
            {"title":"One or more validation errors occurred.","status":400,"errors":{"AreaM2":["The AreaM2 field is required."]}}
            """;
        var api = ApiFalsa.Responde((_, _) => ApiFalsa.Json(HttpStatusCode.BadRequest, rechazo, "application/problem+json"));
        var cut = Dibujar(api);

        Cargar(cut, "RN99990020", "3.25", "1.80");
        cut.Find("form").Submit();

        cut.Hasta(() => cut.FindAll(".validation-message"), Has.Count.EqualTo(1));
        Assert.That(cut.Find("#area").ParentElement!.QuerySelector(".validation-message"), Is.Not.Null);
    }

    [Test]
    public void Con_201_la_pantalla_va_a_la_lista_con_el_id_que_dio_el_servidor()
    {
        var id = Guid.Parse("0b1c2d3e-0000-4000-8000-000000000325");
        var api = ApiFalsa.Responde((_, _) => ApiFalsa.Creado($"http://api.prueba/api/bacheos/{id}"));
        var cut = Dibujar(api);

        Cargar(cut, "rn99990020", "3.25", "1.80");
        cut.Find("form").Submit();

        cut.Hasta(() => Direccion, Does.EndWith($"bacheos?nuevo={id}"));
        foreach (var p in api.Pedidos) TestContext.Out.WriteLine(p);
        Assert.That(api.Pedidos.Single(), Does.StartWith("POST /api/bacheos"));
        Assert.That(api.Pedidos.Single(), Does.Contain("\"tramo\":\"rn99990020\""), "el panel no corrige: manda lo escrito");
    }

    [Test]
    public void Si_la_API_no_responde_no_hay_acuse_y_lo_escrito_queda()
    {
        var cut = Dibujar(ApiFalsa.Caida());
        var antes = Direccion;

        Cargar(cut, "RN99990020", "3.25", "1.80");
        cut.Find("form").Submit();

        cut.Hasta(() => cut.FindAll("[data-aviso]"), Has.Count.EqualTo(1));
        TestContext.Out.WriteLine(cut.Find("[role=alert]").TextContent.Trim());
        Assert.That(Direccion, Is.EqualTo(antes));
        Assert.That(cut.Find("#area").GetAttribute("value"), Is.EqualTo("1.80"));
    }

    [Test]
    public void Mientras_espera_el_boton_queda_deshabilitado_con_su_rotulo()
    {
        var respuesta = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        var api = new ApiFalsa((_, _) => respuesta.Task);
        var cut = Dibujar(api);

        Cargar(cut, "RN99990020", "3.25", "1.80");
        cut.Find("form").Submit();

        var boton = cut.Find("button[type=submit]");
        TestContext.Out.WriteLine(boton.OuterHtml);
        Assert.That(boton.HasAttribute("disabled"));
        Assert.That(boton.GetAttribute("aria-busy"), Is.EqualTo("true"));
        Assert.That(boton.TextContent.Trim(), Is.EqualTo("Guardando…"));

        respuesta.SetResult(ApiFalsa.Creado($"http://api.prueba/api/bacheos/{Guid.NewGuid()}"));
        cut.Hasta(() => Direccion, Does.Contain("bacheos?nuevo="));
    }
}
