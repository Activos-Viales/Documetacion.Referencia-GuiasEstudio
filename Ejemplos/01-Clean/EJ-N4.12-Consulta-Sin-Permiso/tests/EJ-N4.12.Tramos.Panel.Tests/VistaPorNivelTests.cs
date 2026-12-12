using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>
/// Qué dibuja el panel a cada nivel y qué páginas le abre, sin la API. Cada pedido lleva la cookie de una cuenta con
/// su rol. Lo que se mira es la respuesta del servidor: el estado y el HTML que recibe el navegador.
/// </summary>
public class VistaPorNivelTests
{
    private WebApplicationFactory<Program> fabrica = null!;
    private HttpClient cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("Api:Direccion", SesionDePrueba.ApiAusente));
        cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [OneTimeTearDown]
    public void Bajar()
    {
        cliente.Dispose();
        fabrica.Dispose();
    }

    private async Task<HttpResponseMessage> Pedir(string ruta, string? usuario, params string[] roles)
    {
        using var pedido = new HttpRequestMessage(HttpMethod.Get, ruta);
        if (usuario is not null)
            pedido.Headers.Add("Cookie", SesionDePrueba.Cookie(fabrica.Services, usuario, roles));
        return await cliente.SendAsync(pedido);
    }

    private static async Task<IDocument> Html(HttpResponseMessage respuesta) =>
        new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());

    [TestCase("consulta", Niveles.Consulta, false)]
    [TestCase("carga", Niveles.Carga, true)]
    [TestCase("admin", Niveles.Administrador, true)]
    public async Task La_lista_muestra_el_alta_solo_a_quien_puede_hacerla(string usuario, string rol, bool loVe)
    {
        var respuesta = await Pedir("/tramos", usuario, rol);
        var doc = await Html(respuesta);
        var boton = doc.QuerySelector("a[href='tramos/nuevo']");
        var soloConsulta = doc.QuerySelector("#solo-consulta");

        TestContext.Out.WriteLine($"GET /tramos · {rol} -> {(int)respuesta.StatusCode}; " +
            $"«Nuevo tramo»: {(boton is null ? "no" : "sí")}; «sólo consulta»: {(soloConsulta is null ? "no" : "sí")}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
        Assert.That(boton is not null, Is.EqualTo(loVe));
        Assert.That(soloConsulta is not null, Is.EqualTo(!loVe));
    }

    [Test]
    public async Task El_nivel_1_que_escribe_la_direccion_del_alta_va_a_sin_permiso()
    {
        // Ocultar el botón no basta: la dirección se puede escribir. La página del alta pide su política, y el
        // servidor responde antes de dibujarla: la manda a AccessDeniedPath.
        var respuesta = await Pedir("/tramos/nuevo", "consulta", Niveles.Consulta);

        TestContext.Out.WriteLine($"GET /tramos/nuevo · Consulta -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.PathAndQuery, Is.EqualTo("/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo"));
        Assert.That(await respuesta.Content.ReadAsStringAsync(), Is.Empty, "el enrutador no llegó a dibujar nada");
    }

    [Test]
    public async Task Sin_sesion_la_direccion_del_alta_manda_a_ingresar()
    {
        var respuesta = await Pedir("/tramos/nuevo", null);

        TestContext.Out.WriteLine($"GET /tramos/nuevo · sin sesión -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.PathAndQuery, Is.EqualTo("/ingreso?ReturnUrl=%2Ftramos%2Fnuevo"));
    }

    [TestCase("carga", Niveles.Carga)]
    [TestCase("admin", Niveles.Administrador)]
    public async Task Al_nivel_2_y_al_4_la_pagina_del_alta_les_dibuja_el_formulario(string usuario, string rol)
    {
        var respuesta = await Pedir("/tramos/nuevo", usuario, rol);
        var doc = await Html(respuesta);

        TestContext.Out.WriteLine($"GET /tramos/nuevo · {rol} -> {(int)respuesta.StatusCode}; formulario: " +
            $"{doc.QuerySelector("form input[name=_handler]")?.GetAttribute("value")}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
        Assert.That(doc.QuerySelector("form input[name=_handler]")!.GetAttribute("value"), Is.EqualTo("alta-de-tramo"));
    }

    [Test]
    public async Task La_pagina_sin_permiso_dice_el_nivel_y_que_hacer()
    {
        var respuesta = await Pedir("/sin-permiso?ReturnUrl=%2Ftramos%2Fnuevo", "consulta", Niveles.Consulta);
        var doc = await Html(respuesta);
        var mensaje = doc.QuerySelector("#sin-permiso")!.TextContent;

        TestContext.Out.WriteLine($"GET /sin-permiso · Consulta -> {(int)respuesta.StatusCode}: {string.Join(' ', mensaje.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
        Assert.That(doc.QuerySelector("h1")!.TextContent, Is.EqualTo("Sin permiso"));
        Assert.That(mensaje, Does.Contain("nivel 1 · Consulta"));
        Assert.That(doc.QuerySelector("#sin-permiso")!.GetAttribute("role"), Is.EqualTo("alert"));
    }

    [Test]
    public async Task Una_cuenta_sin_rol_lee_pero_no_ve_el_alta()
    {
        // La política de respaldo del panel sólo pide sesión; el alta pide el rol.
        var lista = await Pedir("/tramos", "sin-rol");
        var alta = await Pedir("/tramos/nuevo", "sin-rol");

        TestContext.Out.WriteLine($"sin rol: GET /tramos -> {(int)lista.StatusCode}; GET /tramos/nuevo -> {(int)alta.StatusCode} {alta.Headers.Location?.AbsolutePath}");
        Assert.That((int)lista.StatusCode, Is.EqualTo(200));
        Assert.That((int)alta.StatusCode, Is.EqualTo(302));
        Assert.That(alta.Headers.Location!.AbsolutePath, Is.EqualTo("/sin-permiso"));
    }
}
