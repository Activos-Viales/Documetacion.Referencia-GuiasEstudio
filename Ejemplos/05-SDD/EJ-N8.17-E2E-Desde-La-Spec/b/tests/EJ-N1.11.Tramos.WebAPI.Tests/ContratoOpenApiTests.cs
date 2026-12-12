using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// El documento OpenAPI que genera la API (en Development) coincide con specs/001-alta-tramo/contracts/openapi.yaml en
/// rutas, respuestas, esquema de seguridad y catálogo de superficies (constitución IV). No usa la base.
/// </summary>
[Category("Unitaria")]
public class ContratoOpenApiTests
{
    private static JsonElement _documento;

    [OneTimeSetUp]
    public static async Task LeerDocumentoAsync()
    {
        await using var fabrica = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Development"));
        using var cliente = fabrica.CreateClient();
        using var json = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json"));
        _documento = json.RootElement.Clone();
    }

    [TestCase("/tramos", "post", "DarDeAltaTramo", new[] { "201", "400", "401", "403", "422" })]
    [TestCase("/tramos/{id}", "get", "ConsultarTramo", new[] { "200", "401", "404" })]
    [TestCase("/tramos/codigo/{codigo}", "get", "ConsultarTramoPorCodigo", new[] { "200", "401", "404" })]
    [TestCase("/rutas/{codigoRuta}/tramos","get", "ConsultarTramosDeRuta", new[] { "200", "401" })]
    [TestCase("/desarrollo/tokens", "post", "EmitirTokenDeDesarrollo", new[] { "200", "400" })]
    public void Cada_punto_del_contrato_esta_con_sus_respuestas(string ruta, string metodo, string operacion, string[] respuestas)
    {
        var punto = _documento.GetProperty("paths").GetProperty(ruta).GetProperty(metodo);

        Assert.That(punto.GetProperty("operationId").GetString(), Is.EqualTo(operacion));
        Assert.That(punto.GetProperty("responses").EnumerateObject().Select(r => r.Name), Is.EquivalentTo(respuestas));
    }

    [Test]
    public void Las_respuestas_de_error_del_alta_son_problem_json()
    {
        var respuestas = _documento.GetProperty("paths").GetProperty("/tramos").GetProperty("post").GetProperty("responses");

        foreach (var codigo in new[] { "400", "422" })
            Assert.That(respuestas.GetProperty(codigo).GetProperty("content").TryGetProperty("application/problem+json", out _),
                Is.True, codigo);
    }

    [Test]
    public void El_documento_declara_el_esquema_Bearer()
    {
        var bearer = _documento.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");

        Assert.That(bearer.GetProperty("type").GetString(), Is.EqualTo("http"));
        Assert.That(bearer.GetProperty("scheme").GetString(), Is.EqualTo("bearer"));
        Assert.That(bearer.GetProperty("bearerFormat").GetString(), Is.EqualTo("JWT"));
        Assert.That(_documento.GetProperty("security").EnumerateArray()
            .Any(r => r.TryGetProperty("Bearer", out _)), Is.True);
    }

    [TestCase("AltaDeTramoPedido")]
    [TestCase("TramoRespuesta")]
    public void La_superficie_declara_el_enum_del_catalogo(string esquema)
    {
        var superficie = _documento.GetProperty("components").GetProperty("schemas").GetProperty(esquema)
            .GetProperty("properties").GetProperty("superficie");

        Assert.That(superficie.GetProperty("enum").EnumerateArray().Select(v => v.GetString()),
            Is.EqualTo(new[] { "Pavimentada", "NoPavimentada" }));
    }

    [Test]
    public void TramoRespuesta_tiene_solo_los_cinco_datos_publicos()
    {
        var propiedades = _documento.GetProperty("components").GetProperty("schemas").GetProperty("TramoRespuesta")
            .GetProperty("properties").EnumerateObject().Select(p => p.Name);

        Assert.That(propiedades, Is.EquivalentTo(new[] { "id", "codigo", "superficie", "progresivaInicial", "progresivaFinal" }));
    }
}
