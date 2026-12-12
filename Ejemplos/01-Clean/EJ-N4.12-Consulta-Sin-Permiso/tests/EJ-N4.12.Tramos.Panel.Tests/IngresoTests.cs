using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>
/// El ingreso visto desde el panel, sin la API: qué pasa sin sesión, qué trae la página de ingreso y qué pasa con una
/// cookie que el panel no puede descifrar. El ingreso de punta a punta, con la API, está en la SALIDA.md del ejemplo.
/// </summary>
public class IngresoTests
{
    private WebApplicationFactory<Program> fabrica = null!;
    private HttpClient cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("Api:Direccion", SesionDePrueba.ApiAusente));
        // Sin seguir redirecciones: se mira el 302 y a dónde manda.
        cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [OneTimeTearDown]
    public void Bajar()
    {
        cliente.Dispose();
        fabrica.Dispose();
    }

    [TestCase("/")]
    [TestCase("/tramos")]
    [TestCase("/bacheos")]
    public async Task Sin_sesion_cada_pagina_manda_a_ingresar(string ruta)
    {
        var respuesta = await cliente.GetAsync(ruta);

        TestContext.Out.WriteLine($"GET {ruta} -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.PathAndQuery,
            Is.EqualTo($"/ingreso?ReturnUrl={Uri.EscapeDataString(ruta)}"));
    }

    [Test]
    public async Task La_pagina_de_ingreso_es_publica_y_trae_el_formulario()
    {
        var respuesta = await cliente.GetAsync("/ingreso?ReturnUrl=%2Ftramos");
        var doc = new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
        var formulario = doc.QuerySelector("form.form-ingreso")!;

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
        Assert.That(formulario.GetAttribute("method"), Is.EqualTo("post"));
        Assert.That(formulario.GetAttribute("action"), Is.EqualTo("cuenta/ingreso"));
        Assert.That(formulario.QuerySelector("input[name=__RequestVerificationToken]"), Is.Not.Null, "token antifalsificación");
        Assert.That(formulario.QuerySelector("input[name=usuario]")!.GetAttribute("autocomplete"), Is.EqualTo("username"));
        Assert.That(formulario.QuerySelector("input[name=clave]")!.GetAttribute("type"), Is.EqualTo("password"));
        Assert.That(formulario.QuerySelector("input[name=returnUrl]")!.GetAttribute("value"), Is.EqualTo("/tramos"));
        Assert.That(doc.QuerySelector("header.topbar"), Is.Null, "sin barra: todavía no hay a dónde ir");
    }

    [Test]
    public async Task Las_hojas_de_estilo_son_publicas()
    {
        var respuesta = await cliente.GetAsync("/css/panel.css");

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task Con_la_cookie_la_pagina_responde_200()
    {
        using var pedido = new HttpRequestMessage(HttpMethod.Get, "/");
        pedido.Headers.Add("Cookie", SesionDePrueba.Cookie(fabrica.Services, "operador"));

        var respuesta = await cliente.SendAsync(pedido);

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200));
    }

    [Test]
    public async Task Una_cookie_cifrada_con_otras_claves_no_abre_sesion()
    {
        // La misma cookie, pero cifrada con un anillo de claves que no es el del panel: es lo que pasa si la API y el
        // panel no comparten el directorio de claves.
        var otrasClaves = new EphemeralDataProtectionProvider().CreateProtector(
            "Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationMiddleware",
            IdentityConstants.ApplicationScheme, "v2");
        var valor = new TicketDataFormat(otrasClaves).Protect(SesionDePrueba.Ticket("operador"));

        using var pedido = new HttpRequestMessage(HttpMethod.Get, "/");
        pedido.Headers.Add("Cookie", $"{Sesion.Cookie}={valor}");
        var respuesta = await cliente.SendAsync(pedido);

        TestContext.Out.WriteLine($"GET / con otra clave -> {(int)respuesta.StatusCode} {respuesta.Headers.Location}");
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(302));
        Assert.That(respuesta.Headers.Location!.AbsolutePath, Is.EqualTo("/ingreso"));
    }

    [TestCase("/tramos", "/tramos")]
    [TestCase("https://otro.sitio/", "/")]
    [TestCase("//otro.sitio/", "/")]
    [TestCase(null, "/")]
    public void Despues_de_ingresar_solo_se_vuelve_a_una_pagina_del_panel(string? pedido, string esperado)
    {
        Assert.That(Tramos.Panel.Cuentas.EndpointsDeSesion.DestinoLocal(pedido), Is.EqualTo(esperado));
    }
}
