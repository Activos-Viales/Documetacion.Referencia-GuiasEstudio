using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tramos.Contracts.Cuentas;

namespace Tramos.Panel.Tests;

/// <summary>
/// Una cookie de sesión para las pruebas del panel, cifrada con las claves del panel que corre en la prueba: es la
/// misma que emitiría la API si compartiera esas claves. Así las pruebas de las páginas no necesitan la API.
/// </summary>
internal static class SesionDePrueba
{
    /// <summary>Una dirección donde nadie escucha: el panel de la prueba no tiene API.</summary>
    public const string ApiAusente = "http://127.0.0.1:9/";

    /// <summary>La cookie de una cuenta con sus roles: el nivel viaja en la cookie como rol, igual que la emite la API.</summary>
    public static string Cookie(IServiceProvider servicios, string usuario, params string[] roles)
    {
        var opciones = servicios.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>()
            .Get(IdentityConstants.ApplicationScheme);
        return $"{Sesion.Cookie}={opciones.TicketDataFormat.Protect(Ticket(usuario, roles))}";
    }

    public static AuthenticationTicket Ticket(string usuario, params string[] roles) => new(
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, usuario), .. roles.Select(rol => new Claim(ClaimTypes.Role, rol))],
            IdentityConstants.ApplicationScheme)),
        IdentityConstants.ApplicationScheme);
}
