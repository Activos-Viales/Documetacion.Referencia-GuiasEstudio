using System.Net;
using System.Text;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>
/// El alta desde el panel, con una API falsa que responde lo que la prueba le dice. Se mira qué le manda el panel a la
/// API (la cookie de la persona y lo que escribió) y qué dibuja con cada respuesta. Con la API de verdad, en SALIDA.md.
/// </summary>
public class AltaDesdeElPanelTests
{
    private ApiFalsa api = null!;
    private WebApplicationFactory<Program> fabrica = null!;
    private HttpClient cliente = null!;

    [SetUp]
    public void Levantar()
    {
        api = new ApiFalsa();
        fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("Api:Direccion", SesionDePrueba.ApiAusente);
            web.ConfigureTestServices(servicios => servicios.AddHttpClient(ApiDeTramos.Nombre)
                .ConfigurePrimaryHttpMessageHandler(() => api));
        });
        // Las cookies van a mano: la de sesión y la antifalsificación que pone el formulario.
        cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
    }

    [TearDown]
    public void Bajar()
    {
        cliente.Dispose();
        fabrica.Dispose();
    }

    /// <summary>Abre el formulario como «carga», lo llena y lo envía, como el navegador.</summary>
    private async Task<IDocument> EnviarAlta(string codigo)
    {
        var sesion = SesionDePrueba.Cookie(fabrica.Services, "carga", Niveles.Carga);

        using var pedirFormulario = new HttpRequestMessage(HttpMethod.Get, "/tramos/nuevo");
        pedirFormulario.Headers.Add("Cookie", sesion);
        var formulario = await cliente.SendAsync(pedirFormulario);
        var doc = new HtmlParser().ParseDocument(await formulario.Content.ReadAsStringAsync());
        var antifalsificacion = formulario.Headers.GetValues("Set-Cookie").First().Split(';')[0];

        // Sólo los campos del alta: la barra trae otro formulario (la salida), con su propio token.
        var alta = doc.QuerySelector("input[name=_handler]")!.Closest("form")!;
        var campos = alta.QuerySelectorAll("input[name], select[name]")
            .ToDictionary(c => c.GetAttribute("name")!, c => c.GetAttribute("value") ?? "");
        campos[doc.QuerySelector("#codigo")!.GetAttribute("name")!] = codigo;
        campos[doc.QuerySelector("#superficie")!.GetAttribute("name")!] = "Pavimentada";
        campos[doc.QuerySelector("#origen")!.GetAttribute("name")!] = "20";
        campos[doc.QuerySelector("#destino")!.GetAttribute("name")!] = "31.5";

        using var enviar = new HttpRequestMessage(HttpMethod.Post, "/tramos/nuevo") { Content = new FormUrlEncodedContent(campos) };
        enviar.Headers.Add("Cookie", $"{sesion}; {antifalsificacion}");
        var respuesta = await cliente.SendAsync(enviar);
        Assert.That((int)respuesta.StatusCode, Is.EqualTo(200), "el panel dibuja la respuesta en la misma página");
        return new HtmlParser().ParseDocument(await respuesta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task El_panel_le_pasa_a_la_API_la_cookie_y_lo_escrito()
    {
        api.Responder(HttpStatusCode.Created, "");

        await EnviarAlta("RN99990040");

        TestContext.Out.WriteLine($"a la API: {api.Pedido!.Method} {api.Pedido.RequestUri!.AbsolutePath} {api.Cuerpo}");
        Assert.That(api.Pedido.Method, Is.EqualTo(HttpMethod.Post));
        Assert.That(api.Pedido.RequestUri!.AbsolutePath, Is.EqualTo("/api/tramos"));
        Assert.That(api.Pedido.Headers.GetValues("Cookie").Single(), Does.StartWith($"{Sesion.Cookie}="), "sólo la cookie de sesión");
        Assert.That(api.Cuerpo, Is.EqualTo("""{"codigo":"RN99990040","superficie":"Pavimentada","progresivaOrigenKm":20,"progresivaDestinoKm":31.5}"""));
    }

    [Test]
    public async Task Con_201_el_acuse_dice_el_tramo()
    {
        api.Responder(HttpStatusCode.Created, "");

        var doc = await EnviarAlta("RN99990040");

        TestContext.Out.WriteLine($"API 201 -> {doc.QuerySelector("#acuse")?.TextContent}");
        Assert.That(doc.QuerySelector("#acuse")!.TextContent, Is.EqualTo("Tramo RN99990040 guardado."));
        Assert.That(doc.QuerySelector("#sin-permiso"), Is.Null);
    }

    [Test]
    public async Task Con_403_el_panel_muestra_sin_permiso_aunque_haya_dibujado_el_formulario()
    {
        // La cuenta entró al formulario (el panel la vio de nivel 2), pero quien decide es la API. Si responde 403,
        // el panel no dice «guardado» ni muestra un error técnico: muestra el estado «sin permiso».
        api.Responder(HttpStatusCode.Forbidden,
            """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.4","title":"Forbidden","status":403}""");

        var doc = await EnviarAlta("RN99990040");

        TestContext.Out.WriteLine($"API 403 -> #sin-permiso: {(doc.QuerySelector("#sin-permiso") is null ? "no" : "sí")}; formulario: {(doc.QuerySelector("form input[name=_handler]") is null ? "no" : "sí")}; acuse: {(doc.QuerySelector("#acuse") is null ? "no" : "sí")}");
        Assert.That(doc.QuerySelector("#sin-permiso"), Is.Not.Null);
        Assert.That(doc.QuerySelector("form input[name=_handler]"), Is.Null, "el formulario no vuelve: no hay nada que corregir");
        Assert.That(doc.QuerySelector("#acuse"), Is.Null);
    }

    [Test]
    public async Task Con_422_el_rechazo_dice_el_motivo_y_lo_escrito_queda()
    {
        api.Responder((HttpStatusCode)422,
            """{"title":"El tramo no cumple una regla del alta.","status":422,"detail":"Ya existe un tramo con el código RN99990040."}""");

        var doc = await EnviarAlta("RN99990040");

        TestContext.Out.WriteLine($"API 422 -> {doc.QuerySelector("#rechazo")?.TextContent}; código: {doc.QuerySelector("#codigo")?.GetAttribute("value")}");
        Assert.That(doc.QuerySelector("#rechazo")!.TextContent, Is.EqualTo("Ya existe un tramo con el código RN99990040."));
        Assert.That(doc.QuerySelector("#codigo")!.GetAttribute("value"), Is.EqualTo("RN99990040"));
        Assert.That(doc.QuerySelector("#sin-permiso"), Is.Null, "una regla del alta no es falta de permiso");
    }

    /// <summary>Una API que responde lo que se le dice y guarda el último pedido.</summary>
    private sealed class ApiFalsa : HttpMessageHandler
    {
        private HttpStatusCode estado;
        private string cuerpo = "";

        public HttpRequestMessage? Pedido { get; private set; }
        public string? Cuerpo { get; private set; }

        public void Responder(HttpStatusCode estado, string cuerpo) => (this.estado, this.cuerpo) = (estado, cuerpo);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Pedido = request;
            Cuerpo = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(estado)
            {
                Content = new StringContent(cuerpo, Encoding.UTF8, "application/problem+json")
            };
        }
    }
}
