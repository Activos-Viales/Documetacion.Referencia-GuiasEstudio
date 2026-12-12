using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// El documento OpenAPI dice cómo se identifica quien llama: la cookie de sesión, como clave de API en una cookie.
/// No pide base: el documento sale del código.
/// </summary>
public class DocumentoDeLaSesionTests
{
    [Test]
    public async Task El_documento_declara_la_cookie_y_la_pide_en_cada_operacion_salvo_el_ingreso()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        using var doc = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json"));
        var raiz = doc.RootElement;
        var esquema = raiz.GetProperty("components").GetProperty("securitySchemes").GetProperty("Sesion");
        TestContext.Out.WriteLine($"securitySchemes.Sesion: {esquema}");

        Assert.That(esquema.GetProperty("type").GetString(), Is.EqualTo("apiKey"));
        Assert.That(esquema.GetProperty("in").GetString(), Is.EqualTo("cookie"));
        Assert.That(esquema.GetProperty("name").GetString(), Is.EqualTo(Sesion.Cookie));

        var paths = raiz.GetProperty("paths");
        var consulta = paths.GetProperty("/api/tramos/{id}").GetProperty("get");
        var ingreso = paths.GetProperty("/api/cuentas/ingreso").GetProperty("post");

        Assert.That(consulta.GetProperty("security")[0].TryGetProperty("Sesion", out _), Is.True);
        Assert.That(consulta.GetProperty("responses").TryGetProperty("401", out _), Is.True);
        Assert.That(ingreso.TryGetProperty("security", out _), Is.False, "el ingreso es público");
    }

    [Test]
    public async Task El_documento_declara_el_403_en_las_operaciones_con_politica_de_nivel()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        using var cliente = fabrica.CreateClient();

        using var doc = JsonDocument.Parse(await cliente.GetStringAsync("/openapi/v1.json"));
        var paths = doc.RootElement.GetProperty("paths");
        var alta = paths.GetProperty("/api/tramos").GetProperty("post").GetProperty("responses");
        var sesion = paths.GetProperty("/api/cuentas/sesion").GetProperty("get").GetProperty("responses");
        TestContext.Out.WriteLine($"POST /api/tramos, 403: {alta.GetProperty("403")}");

        Assert.That(alta.TryGetProperty("403", out _), Is.True);
        Assert.That(sesion.TryGetProperty("403", out _), Is.False, "la sesión no pide nivel: no tiene 403");
    }
}
