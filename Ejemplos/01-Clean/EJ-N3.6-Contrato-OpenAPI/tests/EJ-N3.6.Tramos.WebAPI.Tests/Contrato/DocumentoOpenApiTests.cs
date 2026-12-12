using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests.Contrato;

/// <summary>
/// El contrato de la API, sin base: el documento generado se publica, coincide con el contrato escrito primero
/// (contrato/tramos-v1.openapi.json) salvo lo que todavía no tiene código, y lo que declara de la seguridad es lo que
/// la API exige.
/// </summary>
public class DocumentoOpenApiTests
{
    /// <summary>
    /// Lo que el contrato escrito primero dice y el código todavía no tiene: el bacheo (HC-5) y el 403 de los niveles.
    /// Si el código lo suma, la línea sale de esta lista; si el código cambia otra cosa, la prueba lo marca.
    /// </summary>
    private static readonly string[] PendienteDeCodigo =
    [
        "GET /api/bacheos/{id}",
        "GET /api/bacheos/{id} · 200: BacheoResponse",
        "GET /api/bacheos/{id} · 401: sin cuerpo",
        "GET /api/bacheos/{id} · 404: ProblemDetails",
        "GET /api/bacheos/{id} · parámetro id en path: string",
        "GET /api/bacheos/{id} · seguridad Bearer",
        "POST /api/tramos/{tramoId}/bacheos",
        "POST /api/tramos/{tramoId}/bacheos · 201: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 400: ValidationProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · 401: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 403: sin cuerpo",
        "POST /api/tramos/{tramoId}/bacheos · 404: ProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · 422: ProblemDetails",
        "POST /api/tramos/{tramoId}/bacheos · parámetro tramoId en path: string",
        "POST /api/tramos/{tramoId}/bacheos · pedido: AltaDeBacheoRequest",
        "POST /api/tramos/{tramoId}/bacheos · seguridad Bearer",
        "POST /api/tramos · 403: sin cuerpo",
        "AltaDeBacheoRequest.areaM2: number",
        "AltaDeBacheoRequest.progresivaKm: number",
        "BacheoResponse.areaM2: number",
        "BacheoResponse.estado: string",
        "BacheoResponse.id: string",
        "BacheoResponse.progresivaKm: number",
        "BacheoResponse.tramoId: string",
    ];

    /// <summary>
    /// Lo que el documento generado dice distinto, sabido: los tres datos obligatorios del alta. El contrato dice
    /// «string» y «number»; el generado, «null|string» y «null|number», porque el pedido usa tipos que admiten null para
    /// que [Required] responda 400 cuando falta el dato. Un null también da 400: el generado describe el tipo de C#,
    /// no lo que la API acepta. Es un caso en que el documento generado no alcanza como contrato.
    /// </summary>
    private static readonly (string Contrato, string Generado)[] DiferenciasSabidas =
    [
        ("AltaDeTramoRequest.superficie: string", "AltaDeTramoRequest.superficie: null|string"),
        ("AltaDeTramoRequest.progresivaOrigenKm: number", "AltaDeTramoRequest.progresivaOrigenKm: null|number"),
        ("AltaDeTramoRequest.progresivaDestinoKm: number", "AltaDeTramoRequest.progresivaDestinoKm: null|number"),
    ];

    private WebApplicationFactory<Program> _fabrica = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public void Levantar()
    {
        _fabrica = ApiSinBase.Crear();
        _cliente = _fabrica.CreateClient();
    }

    [OneTimeTearDown]
    public void Apagar()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    [Test]
    public async Task El_documento_se_publica_sin_credencial_y_lista_cada_operacion_con_sus_codigos()
    {
        var respuesta = await _cliente.GetAsync("/openapi/v1.json");
        var json = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"> GET /openapi/v1.json (sin token)");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; {respuesta.Content.Headers.ContentType}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var documento = JsonDocument.Parse(json);
        TestContext.Out.WriteLine($"openapi: {documento.RootElement.GetProperty("openapi").GetString()}");
        foreach (var ruta in documento.RootElement.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
            TestContext.Out.WriteLine($"{verbo.Name.ToUpperInvariant(),-5} {ruta.Name,-20} " +
                $"[{string.Join(", ", verbo.Value.GetProperty("responses").EnumerateObject().Select(r => r.Name))}]");

        TestContext.Out.WriteLine("");
        TestContext.Out.WriteLine("El documento generado, completo:");
        TestContext.Out.WriteLine(JsonSerializer.Serialize(documento.RootElement, new JsonSerializerOptions { WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    }

    [Test]
    public async Task El_documento_generado_coincide_con_el_contrato_escrito_primero_salvo_lo_que_no_tiene_codigo()
    {
        using var generado = JsonDocument.Parse(await _cliente.GetStringAsync("/openapi/v1.json"));
        using var escrito = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "contrato", "tramos-v1.openapi.json")));

        var delCodigo = Firma.De(generado.RootElement);
        var delContrato = Firma.De(escrito.RootElement);
        var soloEnElContrato = delContrato.Except(delCodigo).ToList();
        var soloEnElCodigo = delCodigo.Except(delContrato).ToList();

        TestContext.Out.WriteLine($"Firma del contrato escrito: {delContrato.Count} líneas; del documento generado: {delCodigo.Count}; en las dos: {delContrato.Intersect(delCodigo).Count()}.");
        TestContext.Out.WriteLine("");
        TestContext.Out.WriteLine("En las dos:");
        foreach (var l in delContrato.Intersect(delCodigo)) TestContext.Out.WriteLine($"  = {l}");
        TestContext.Out.WriteLine($"Sólo en el contrato escrito ({soloEnElContrato.Count}):");
        foreach (var l in soloEnElContrato) TestContext.Out.WriteLine($"  - {l}");
        TestContext.Out.WriteLine($"Sólo en el documento generado ({soloEnElCodigo.Count}):");
        foreach (var l in soloEnElCodigo) TestContext.Out.WriteLine($"  + {l}");

        Assert.Multiple(() =>
        {
            Assert.That(soloEnElCodigo, Is.EquivalentTo(DiferenciasSabidas.Select(d => d.Generado)),
                "El código publica algo que el contrato no dice.");
            Assert.That(soloEnElContrato, Is.EquivalentTo(PendienteDeCodigo.Concat(DiferenciasSabidas.Select(d => d.Contrato))),
                "El contrato dice algo que el código no cumple.");
        });
    }

    [Test]
    public async Task Cada_operacion_que_declara_seguridad_responde_401_sin_token()
    {
        using var generado = JsonDocument.Parse(await _cliente.GetStringAsync("/openapi/v1.json"));
        var probadas = 0;

        foreach (var ruta in generado.RootElement.GetProperty("paths").EnumerateObject())
        foreach (var verbo in ruta.Value.EnumerateObject())
        {
            var declara = verbo.Value.TryGetProperty("security", out var s) && s.GetArrayLength() > 0;
            var direccion = ruta.Name.Replace("{id}", Guid.NewGuid().ToString()) + (ruta.Name == "/api/tramos" ? "?ruta=RN9999" : "");
            using var pedido = new HttpRequestMessage(new HttpMethod(verbo.Name.ToUpperInvariant()), direccion);
            if (verbo.Name == "post")
                pedido.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            var respuesta = await _cliente.SendAsync(pedido);
            TestContext.Out.WriteLine($"> {pedido.Method} {direccion} (sin token; declara seguridad: {(declara ? "sí" : "no")})");
            TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; WWW-Authenticate: {respuesta.Headers.WwwAuthenticate}");

            Assert.That(declara, Is.True, $"{pedido.Method} {ruta.Name} no declara seguridad.");
            Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(respuesta.Headers.WwwAuthenticate.ToString(), Does.StartWith("Bearer"));
            probadas++;
        }
        Assert.That(probadas, Is.EqualTo(3));
    }

    [Test]
    public async Task Un_token_vencido_o_firmado_con_otra_clave_tambien_401()
    {
        foreach (var (que, token) in new[]
                 {
                     ("vencido", TokenDePrueba.Crear(vencido: true)),
                     ("de otra clave", TokenDePrueba.Crear(clave: "otra-clave-de-32-caracteres-o-mas-que-la-api-no-conoce")),
                 })
        {
            using var pedido = new HttpRequestMessage(HttpMethod.Get, "/api/tramos?ruta=RN9999");
            pedido.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var respuesta = await _cliente.SendAsync(pedido);
            TestContext.Out.WriteLine($"> GET /api/tramos?ruta=RN9999 (token {que})");
            TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; WWW-Authenticate: {respuesta.Headers.WwwAuthenticate}");
            Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }

    [Test]
    public async Task Scalar_se_sirve_sin_credencial_apunta_al_documento_y_ofrece_el_esquema_Bearer()
    {
        var respuesta = await _cliente.GetAsync("/scalar/v1");
        var html = await respuesta.Content.ReadAsStringAsync();
        TestContext.Out.WriteLine($"> GET /scalar/v1 (sin token)");
        TestContext.Out.WriteLine($"< {(int)respuesta.StatusCode} {respuesta.ReasonPhrase}; {respuesta.Content.Headers.ContentType}");
        foreach (var linea in html.Split('\n').Where(l => l.Contains("openapi/v1.json") || l.Contains("Bearer") || l.Contains("<title>")))
            TestContext.Out.WriteLine($"< {linea.Trim()}");

        Assert.That(respuesta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(respuesta.Content.Headers.ContentType!.MediaType, Is.EqualTo("text/html"));
        Assert.That(html, Does.Contain("openapi/v1.json").And.Contain("Bearer"));
    }
}
