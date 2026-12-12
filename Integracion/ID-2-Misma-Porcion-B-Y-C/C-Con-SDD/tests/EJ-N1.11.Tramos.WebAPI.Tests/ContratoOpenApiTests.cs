using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// El documento OpenAPI que genera la API (en Development) coincide con specs/001-alta-tramo/contracts/openapi.yaml y
/// specs/002-alta-bacheo/contracts/openapi.yaml en rutas, respuestas, esquema de seguridad y catálogos de superficie y
/// de estado del bacheo (constitución IV). No usa la base.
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
    [TestCase("/bacheos", "post", "DarDeAltaBacheo", new[] { "201", "400", "401", "403", "422" })]
    [TestCase("/bacheos/{id}", "get", "ConsultarBacheo", new[] { "200", "401", "404" })]
    [TestCase("/tramos/codigo/{codigo}/bacheos", "get", "ConsultarBacheosDeTramo", new[] { "200", "401", "404" })]
    [TestCase("/bacheos/{id}/area", "put", "CorregirAreaDeBacheo", new[] { "200", "400", "401", "403", "404", "422" })]
    [TestCase("/bacheos/{id}/reparacion", "post", "MarcarBacheoReparado", new[] { "200", "401", "403", "404", "422" })]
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

    [TestCase("/bacheos", "post", new[] { "400", "422" })]
    [TestCase("/bacheos/{id}/area", "put", new[] { "400", "404", "422" })]
    [TestCase("/bacheos/{id}/reparacion", "post", new[] { "404", "422" })]
    [TestCase("/bacheos/{id}", "get", new[] { "404" })]
    [TestCase("/tramos/codigo/{codigo}/bacheos", "get", new[] { "404" })]
    public void Las_respuestas_de_error_del_bacheo_son_problem_json(string ruta, string metodo, string[] codigos)
    {
        var respuestas = _documento.GetProperty("paths").GetProperty(ruta).GetProperty(metodo).GetProperty("responses");

        foreach (var codigo in codigos)
            Assert.That(respuestas.GetProperty(codigo).GetProperty("content").TryGetProperty("application/problem+json", out _),
                Is.True, codigo);
    }

    [TestCase("/bacheos", "post", "201")]
    [TestCase("/bacheos/{id}", "get", "200")]
    [TestCase("/bacheos/{id}/area", "put", "200")]
    [TestCase("/bacheos/{id}/reparacion", "post", "200")]
    public void Los_puntos_del_bacheo_responden_BacheoRespuesta(string ruta, string metodo, string codigo)
    {
        var esquema = _documento.GetProperty("paths").GetProperty(ruta).GetProperty(metodo).GetProperty("responses")
            .GetProperty(codigo).GetProperty("content").GetProperty("application/json").GetProperty("schema");

        Assert.That(esquema.GetProperty("$ref").GetString(), Is.EqualTo("#/components/schemas/BacheoRespuesta"));
    }

    [Test]
    public void El_inventario_responde_un_arreglo_de_BacheoRespuesta()
    {
        var esquema = _documento.GetProperty("paths").GetProperty("/tramos/codigo/{codigo}/bacheos").GetProperty("get")
            .GetProperty("responses").GetProperty("200").GetProperty("content").GetProperty("application/json")
            .GetProperty("schema");

        Assert.That(esquema.GetProperty("type").GetString(), Is.EqualTo("array"));
        Assert.That(esquema.GetProperty("items").GetProperty("$ref").GetString(), Is.EqualTo("#/components/schemas/BacheoRespuesta"));
    }

    [Test]
    public void Marcar_reparado_no_tiene_cuerpo() =>
        Assert.That(_documento.GetProperty("paths").GetProperty("/bacheos/{id}/reparacion").GetProperty("post")
            .TryGetProperty("requestBody", out _), Is.False);

    [Test]
    public void BacheoRespuesta_tiene_solo_los_nueve_datos()
    {
        var propiedades = _documento.GetProperty("components").GetProperty("schemas").GetProperty("BacheoRespuesta")
            .GetProperty("properties").EnumerateObject().Select(p => p.Name);

        Assert.That(propiedades, Is.EquivalentTo(new[]
        {
            "id", "codigoTramo", "progresiva", "area", "estado", "fechaAlta", "autorAlta", "fechaModificacion", "autorModificacion",
        }));
    }

    [Test]
    public void El_estado_del_bacheo_declara_el_enum_del_Domain()
    {
        var estado = _documento.GetProperty("components").GetProperty("schemas").GetProperty("BacheoRespuesta")
            .GetProperty("properties").GetProperty("estado");

        Assert.That(estado.GetProperty("enum").EnumerateArray().Select(v => v.GetString()),
            Is.EqualTo(new[] { "Detectado", "Reparado" }));
    }

    [TestCase("AltaDeBacheoPedido", new[] { "codigoTramo", "progresiva", "area" })]
    [TestCase("CorreccionDeAreaPedido", new[] { "area" })]
    public void Los_pedidos_del_bacheo_no_tienen_estado_fecha_autor_ni_id(string esquema, string[] esperadas)
    {
        var propiedades = _documento.GetProperty("components").GetProperty("schemas").GetProperty(esquema)
            .GetProperty("properties").EnumerateObject().Select(p => p.Name);

        Assert.That(propiedades, Is.EquivalentTo(esperadas));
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
