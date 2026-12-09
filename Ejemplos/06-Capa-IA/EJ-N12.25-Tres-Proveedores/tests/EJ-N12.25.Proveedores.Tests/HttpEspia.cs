using System.Net;
using System.Text;

namespace Tramos.Proveedores.Tests;

/// <summary>
/// Se pone debajo del adaptador en lugar de la red: guarda el pedido que el adaptador armó y devuelve una
/// respuesta fija, escrita para la prueba con la forma de cada proveedor. Lo que se mira es el pedido.
/// </summary>
public sealed class HttpEspia(string respuestaFija) : HttpMessageHandler
{
    public string? Metodo { get; private set; }
    public Uri? Direccion { get; private set; }
    public string? Cuerpo { get; private set; }
    public IReadOnlyList<string> Cabeceras { get; private set; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken cancellationToken)
    {
        Metodo = pedido.Method.Method;
        Direccion = pedido.RequestUri;
        Cuerpo = pedido.Content is null ? null : await pedido.Content.ReadAsStringAsync(cancellationToken);
        // Sólo los nombres: el valor de una cabecera de clave no se imprime nunca.
        Cabeceras = pedido.Headers.Select(h => h.Key.ToLowerInvariant()).Order().ToList();
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(respuestaFija, Encoding.UTF8, "application/json"),
        };
    }
}
