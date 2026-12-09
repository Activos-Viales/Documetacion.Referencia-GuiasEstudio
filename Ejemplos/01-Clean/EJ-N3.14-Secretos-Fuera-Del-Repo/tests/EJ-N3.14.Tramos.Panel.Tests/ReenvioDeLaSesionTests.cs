using Microsoft.AspNetCore.Http;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>El manejador que le pasa a la API la cookie de sesión del pedido del navegador, y sólo ésa.</summary>
public class ReenvioDeLaSesionTests
{
    private static async Task<HttpRequestMessage> Reenviar(string? cookiesDelNavegador)
    {
        var contexto = new DefaultHttpContext();
        if (cookiesDelNavegador is not null)
            contexto.Request.Headers.Cookie = cookiesDelNavegador;

        var destino = new Captura();
        var manejador = new ReenvioDeLaSesion(new HttpContextAccessor { HttpContext = contexto }) { InnerHandler = destino };
        using var cliente = new HttpClient(manejador);
        await cliente.GetAsync("http://api.prueba/api/cuentas/sesion");
        return destino.Pedido!;
    }

    [Test]
    public async Task Pasa_la_cookie_de_sesion_y_ninguna_otra()
    {
        var pedido = await Reenviar($"tema=oscuro; {Sesion.Cookie}=valor-cifrado; otra=1");

        Assert.That(pedido.Headers.GetValues("Cookie"), Is.EqualTo(new[] { $"{Sesion.Cookie}=valor-cifrado" }));
    }

    [Test]
    public async Task Sin_cookie_de_sesion_no_agrega_nada()
    {
        var pedido = await Reenviar("tema=oscuro");

        Assert.That(pedido.Headers.Contains("Cookie"), Is.False);
    }

    private sealed class Captura : HttpMessageHandler
    {
        public HttpRequestMessage? Pedido { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Pedido = request;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK));
        }
    }
}
