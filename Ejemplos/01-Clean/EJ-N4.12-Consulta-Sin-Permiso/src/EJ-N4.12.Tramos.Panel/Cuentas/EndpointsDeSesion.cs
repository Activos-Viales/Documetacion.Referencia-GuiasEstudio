using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Cuentas;

/// <summary>
/// El ingreso y la salida del panel. Son endpoints y no código de un componente porque la cookie se escribe en la
/// respuesta HTTP: con el circuito ya abierto, esa respuesta ya se mandó.
/// </summary>
public static class EndpointsDeSesion
{
    public static void MapearSesion(this IEndpointRouteBuilder app)
    {
        // El ingreso: el panel no verifica la clave ni arma la cookie. Le pasa el usuario y la clave a la API, y si la
        // API acepta, le pasa al navegador la cookie que emitió la API, tal cual.
        app.MapPost("/cuenta/ingreso", async (HttpContext http, [FromForm] string? usuario, [FromForm] string? clave,
            [FromForm] string? returnUrl, IHttpClientFactory clientes) =>
        {
            var api = clientes.CreateClient(ApiDeTramos.Nombre);
            try
            {
                using var respuesta = await api.PostAsJsonAsync("api/cuentas/ingreso",
                    new IngresoRequest(usuario ?? "", clave ?? ""));

                if (respuesta.StatusCode != HttpStatusCode.NoContent
                    || !respuesta.Headers.TryGetValues("Set-Cookie", out var cookies))
                    return Results.Redirect($"/ingreso?estado=rechazado&ReturnUrl={Uri.EscapeDataString(DestinoLocal(returnUrl))}");

                // La API la arma en un pedido HTTP (loopback), y por eso sin Secure. Si el navegador llegó por HTTPS,
                // el panel se lo pone: así la cookie no viaja nunca por HTTP.
                foreach (var cookie in cookies)
                    http.Response.Headers.Append("Set-Cookie",
                        http.Request.IsHttps && !cookie.Contains("; secure", StringComparison.OrdinalIgnoreCase)
                            ? cookie + "; secure"
                            : cookie);
                return Results.Redirect(DestinoLocal(returnUrl));
            }
            catch (HttpRequestException)
            {
                // Sin la API, nadie puede verificar la clave: la persona vuelve a la página de ingreso con un aviso,
                // y no a una página de error (sin este catch, el panel respondía 500).
                return Results.Redirect($"/ingreso?estado=sin-api&ReturnUrl={Uri.EscapeDataString(DestinoLocal(returnUrl))}");
            }
        }).AllowAnonymous();

        // La salida: el navegador borra la cookie. Es un POST con su token antifalsificación (IFormCollection lo pide),
        // no un enlace: un enlace lo puede disparar otra página.
        app.MapPost("/cuenta/salida", async (HttpContext http, IFormCollection formulario) =>
        {
            await http.SignOutAsync(IdentityConstants.ApplicationScheme);
            return Results.Redirect("/ingreso?estado=salida");
        });
    }

    /// <summary>
    /// Sólo se vuelve a una dirección del panel: con una dirección de afuera, el ingreso serviría para mandar a la
    /// persona a otro sitio (una redirección abierta).
    /// </summary>
    public static string DestinoLocal(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith('/')
        && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\")
            ? returnUrl
            : "/";
}
