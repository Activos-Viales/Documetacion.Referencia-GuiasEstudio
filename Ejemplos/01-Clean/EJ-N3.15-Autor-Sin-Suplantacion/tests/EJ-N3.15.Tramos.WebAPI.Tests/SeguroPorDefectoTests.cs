using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Seguro por defecto: un endpoint que nadie marcó pide sesión igual, por la política de respaldo. No piden base: la
/// configuración y la lista de endpoints salen del código, y un pedido sin cookie no llega a la base.
/// </summary>
public class SeguroPorDefectoTests
{
    [Test]
    public async Task La_politica_de_respaldo_pide_usuario_identificado()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        var opciones = fabrica.Services.GetRequiredService<IOptions<AuthorizationOptions>>().Value;

        TestContext.Out.WriteLine($"FallbackPolicy: {Describir(opciones.FallbackPolicy)}");
        TestContext.Out.WriteLine($"DefaultPolicy:  {Describir(opciones.DefaultPolicy)}");

        Assert.That(opciones.FallbackPolicy, Is.Not.Null, "sin política de respaldo, lo que nadie marcó queda público");
        Assert.That(opciones.FallbackPolicy!.Requirements.OfType<DenyAnonymousAuthorizationRequirement>(), Is.Not.Empty);
    }

    [Test]
    public async Task Un_endpoint_que_nadie_marco_responde_401_sin_cookie()
    {
        // GET /api/cuentas/sesion no tiene [Authorize] ni [AllowAnonymous]: lo cubre sólo la política de respaldo.
        // Su controlador pide la base para construirse, aunque la acción no la usa: se le da una cadena que nunca se
        // abre. Así, si el pedido pasara la autorización, la respuesta sería la de la acción y no un 500 por la base.
        await using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
            web.UseSetting("ConnectionStrings:Tramos", "Host=localhost;Database=no_se_abre"));
        using var anonimo = fabrica.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, AllowAutoRedirect = false });

        var respuesta = await anonimo.GetAsync("/api/cuentas/sesion");
        TestContext.Out.WriteLine($"GET /api/cuentas/sesion, sin cookie -> {(int)respuesta.StatusCode}");
        TestContext.Out.WriteLine(await respuesta.Content.ReadAsStringAsync());

        Assert.That((int)respuesta.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task Cada_endpoint_publico_lo_es_a_proposito()
    {
        await using var fabrica = new WebApplicationFactory<Program>();
        var endpoints = fabrica.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Select(e => (
                Ruta: $"{string.Join(",", e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["*"])} /{e.RoutePattern.RawText!.TrimStart('/')}",
                Publico: e.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                Politicas: e.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy ?? "(por defecto)").ToList()))
            .OrderBy(e => e.Ruta, StringComparer.Ordinal)
            .ToList();

        foreach (var e in endpoints)
            TestContext.Out.WriteLine($"{e.Ruta,-32} {(e.Publico ? "público, a propósito" : e.Politicas.Count > 0 ? string.Join(" + ", e.Politicas) : "sin marcar: la política de respaldo")}");

        // Si mañana alguien marca otro endpoint como público, esta lista lo obliga a decirlo aquí.
        Assert.That(endpoints.Where(e => e.Publico).Select(e => e.Ruta), Is.EquivalentTo(new[]
        {
            "GET /capas",
            "GET /openapi/{documentName}.json",
            "POST /api/cuentas/ingreso",
        }));
    }

    private static string Describir(AuthorizationPolicy? politica) => politica is null
        ? "null"
        : string.Join(", ", politica.Requirements.Select(r => r.GetType().Name));
}
