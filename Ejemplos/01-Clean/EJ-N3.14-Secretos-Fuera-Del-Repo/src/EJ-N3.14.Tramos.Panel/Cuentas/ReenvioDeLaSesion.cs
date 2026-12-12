using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// Cada pedido que el panel le hace a la API lleva la cookie de sesión de la persona que está usando el panel. La
/// cookie la trajo el navegador en su pedido al panel; este manejador la copia en el pedido a la API. Sólo copia esa
/// cookie: las demás del navegador no son asunto de la API.
/// Es el patrón de Microsoft para llamar a una API desde un Blazor Web App (un DelegatingHandler que lee el
/// HttpContext del servidor), con la cookie en lugar de un token. Vale en lo que se dibuja en el servidor dentro del
/// pedido del navegador (páginas sin @rendermode y endpoints), que es donde el panel llama a la API. Desde el evento
/// de un componente interactivo no sirve: sin WebSocket no hay HttpContext y la API responde 401; con WebSocket viaja
/// la cookie que el navegador mandó al abrir el circuito, aunque después la haya borrado.
/// </summary>
public sealed class ReenvioDeLaSesion(IHttpContextAccessor contexto) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken cancelacion)
    {
        var valor = contexto.HttpContext?.Request.Cookies[Sesion.Cookie];
        if (!string.IsNullOrEmpty(valor))
            pedido.Headers.Add("Cookie", $"{Sesion.Cookie}={valor}");

        return base.SendAsync(pedido, cancelacion);
    }
}
