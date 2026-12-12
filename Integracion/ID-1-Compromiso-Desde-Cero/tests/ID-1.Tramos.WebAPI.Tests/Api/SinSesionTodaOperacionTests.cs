using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Tramos.WebAPI.Tests.Api;

/// <summary>
/// Propio de ID-1 (I5): HC-7, cuarto criterio, «dado alguien que no se identificó, cuando intenta cualquier operación,
/// entonces el sistema le pide que se identifique». En vez de una lista escrita a mano, la prueba le pide a la API
/// todas las operaciones que publica (sus endpoints, con su verbo) y las intenta todas sin sesión: cada una tiene que
/// responder 401. Quedan fuera sólo las que se declaran abiertas ([AllowAnonymous], el ingreso). Si mañana alguien
/// suma un endpoint sin política, la política de respaldo lo cubre, y esta prueba lo comprueba sin que nadie la toque.
/// </summary>
[Category("Base")]
public partial class SinSesionTodaOperacionTests : ApiConBase
{
    [GeneratedRegex(@"\{(?<nombre>[^}:]+)(?<restriccion>:[^}]+)?\}")]
    private static partial Regex Parametro();

    private static string Valor(Match m) =>
        m.Groups["restriccion"].Value.Contains("guid") ? Guid.NewGuid().ToString()
        : m.Groups["restriccion"].Value.Contains("int") ? "1"
        : "RN9999";

    [Test]
    public async Task HC7_sin_sesion_toda_operacion_que_publica_la_API_responde_401()
    {
        var operaciones = Servicios.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .SelectMany(e => (e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["GET"])
                .Select(metodo => (Metodo: metodo, Ruta: "/" + Parametro().Replace(e.RoutePattern.RawText!.TrimStart('/'), Valor))))
            .Distinct()
            .OrderBy(o => o.Ruta).ThenBy(o => o.Metodo)
            .ToList();
        var abiertas = Servicios.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(e => e.RoutePattern.RawText).ToList();
        TestContext.Out.WriteLine($"Operaciones publicadas: {operaciones.Count}; abiertas a propósito: {string.Join(", ", abiertas)}");

        using var anonimo = ClienteSinSesion();
        var otras = new List<string>();
        foreach (var (metodo, ruta) in operaciones)
        {
            using var pedido = new HttpRequestMessage(new HttpMethod(metodo), ruta);
            if (metodo is "POST" or "PUT" or "PATCH")
                pedido.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            using var respuesta = await anonimo.SendAsync(pedido);
            TestContext.Out.WriteLine($"{metodo,-6} {ruta} → {(int)respuesta.StatusCode}");
            if (respuesta.StatusCode != HttpStatusCode.Unauthorized)
                otras.Add($"{metodo} {ruta} → {(int)respuesta.StatusCode}");
        }

        Assert.That(operaciones, Is.Not.Empty);
        Assert.That(otras, Is.Empty, "operaciones que no piden identificarse");
    }
}
