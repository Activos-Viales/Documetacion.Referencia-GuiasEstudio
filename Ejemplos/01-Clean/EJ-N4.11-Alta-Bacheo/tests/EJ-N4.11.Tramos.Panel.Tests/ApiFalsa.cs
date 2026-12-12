using System.Net;
using System.Text;

namespace Tramos.Panel.Tests;

/// <summary>
/// Una API de mentira para las pruebas del panel sin servidor: responde lo que la prueba le dice y anota cada
/// pedido. Con «Caida» no responde (como una API apagada). Las pruebas con la API de verdad están en PanelConApiTests.
/// </summary>
public sealed class ApiFalsa : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, string?, Task<HttpResponseMessage>> _responder;

    public ApiFalsa(Func<HttpRequestMessage, string?, Task<HttpResponseMessage>> responder) => _responder = responder;

    /// <summary>Una API que responde enseguida, con lo que devuelve la función.</summary>
    public static ApiFalsa Responde(Func<HttpRequestMessage, string?, HttpResponseMessage> responder) =>
        new((pedido, cuerpo) => Task.FromResult(responder(pedido, cuerpo)));

    /// <summary>Cada pedido recibido: método, ruta y cuerpo.</summary>
    public List<string> Pedidos { get; } = new();

    public static ApiFalsa Caida() =>
        new((_, _) => throw new HttpRequestException("Conexión rechazada (API de prueba apagada)."));

    public static HttpResponseMessage Json(HttpStatusCode estado, string json, string tipo = "application/json") =>
        new(estado) { Content = new StringContent(json, Encoding.UTF8, tipo) };

    public static HttpResponseMessage Creado(string ubicacion) =>
        new(HttpStatusCode.Created) { Headers = { Location = new Uri(ubicacion, UriKind.Absolute) } };

    public HttpClient Cliente() => new(this) { BaseAddress = new Uri("http://api.prueba/") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var cuerpo = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Pedidos.Add($"{request.Method} {request.RequestUri!.PathAndQuery}{(cuerpo is null ? "" : " " + cuerpo)}");
        return await _responder(request, cuerpo);
    }
}
