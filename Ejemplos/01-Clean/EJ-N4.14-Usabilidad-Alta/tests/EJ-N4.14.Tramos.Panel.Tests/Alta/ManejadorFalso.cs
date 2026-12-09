using System.Net;
using System.Text;
using System.Text.Json;
using Tramos.Contracts;

namespace Tramos.Panel.Tests.Alta;

/// <summary>
/// Hace de API sin API: recibe cada pedido del HttpClient del panel, lo anota y contesta lo que la prueba diga.
/// Sirve para provocar las respuestas que la API real no da todavía (403, 503, 500, la red caída).
/// </summary>
internal sealed class ManejadorFalso(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    public static readonly Uri Base = new("http://api.prueba/");

    public List<string> Pedidos { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken ct)
    {
        var cuerpo = pedido.Content is null ? "" : " " + await pedido.Content.ReadAsStringAsync(ct);
        Pedidos.Add($"{pedido.Method} {pedido.RequestUri!.PathAndQuery}{cuerpo}");
        return await responder(pedido);
    }

    /// <summary>201 con la ubicación, y el tramo en esa ubicación, como responde la API.</summary>
    public static Func<HttpRequestMessage, Task<HttpResponseMessage>> Creado(TramoResponse tramo) => pedido =>
    {
        if (pedido.Method == HttpMethod.Post)
        {
            var creado = new HttpResponseMessage(HttpStatusCode.Created);
            creado.Headers.Location = new Uri(Base, $"api/tramos/{tramo.Id}");
            return Task.FromResult(creado);
        }
        return Task.FromResult(Json(HttpStatusCode.OK, JsonSerializer.Serialize(tramo, JsonSerializerOptions.Web), "application/json"));
    };

    /// <summary>Un ProblemDetails con «errors» por campo, como el 400 del contrato o el 422 de una regla.</summary>
    public static Func<HttpRequestMessage, Task<HttpResponseMessage>> Problema(
        int estado, string? detalle, Dictionary<string, string[]>? errores) => _ =>
    {
        var cuerpo = JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["title"] = estado == 400 ? "One or more validation errors occurred." : "El tramo no cumple una regla del alta.",
            ["status"] = estado,
            ["detail"] = detalle,
            ["errors"] = errores,
        });
        return Task.FromResult(Json((HttpStatusCode)estado, cuerpo, "application/problem+json"));
    };

    public static Func<HttpRequestMessage, Task<HttpResponseMessage>> Estado(HttpStatusCode estado) =>
        _ => Task.FromResult(new HttpResponseMessage(estado));

    public static Func<HttpRequestMessage, Task<HttpResponseMessage>> SinRespuesta() =>
        _ => throw new HttpRequestException("Connection refused (api.prueba:80)");

    private static HttpResponseMessage Json(HttpStatusCode estado, string cuerpo, string tipo) =>
        new(estado) { Content = new StringContent(cuerpo, Encoding.UTF8, tipo) };
}
