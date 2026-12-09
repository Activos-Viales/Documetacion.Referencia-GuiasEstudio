using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Tramos.Application.Abstractions;

namespace Tramos.WebAPI.Identidad;

/// <summary>
/// SÓLO PARA EL EJEMPLO. Reemplaza el inicio de sesión de la guía 1 (la cookie de EJ-N3.9) para poder probar con curl:
/// la cabecera X-Usuario-Ejemplo nombra a uno de los dos usuarios de la tabla, y el nivel sale de la tabla, no de la
/// cabecera. Quien conoce el nombre entra: no sirve para una aplicación de verdad.
/// </summary>
public sealed class EsquemaDeEjemplo(IOptionsMonitor<AuthenticationSchemeOptions> opciones, ILoggerFactory registro, UrlEncoder codificador)
    : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, registro, codificador)
{
    public const string Nombre = "Ejemplo";
    public const string Cabecera = "X-Usuario-Ejemplo";
    public const string ClaimDeNivel = "nivel";

    /// <summary>Los usuarios del ejemplo (ILUSTRATIVOS): uno de consulta (nivel 1) y uno de carga (nivel 2).</summary>
    public static readonly IReadOnlyDictionary<string, NivelDeAcceso> Usuarios = new Dictionary<string, NivelDeAcceso>
    {
        ["consulta.ejemplo"] = NivelDeAcceso.Consulta,
        ["carga.ejemplo"] = NivelDeAcceso.Carga,
    };

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(Cabecera, out var valor))
            return Task.FromResult(AuthenticateResult.NoResult());
        var usuario = valor.ToString();
        if (!Usuarios.TryGetValue(usuario, out var nivel))
            return Task.FromResult(AuthenticateResult.Fail("Usuario desconocido."));

        var identidad = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, usuario), new Claim(ClaimDeNivel, ((int)nivel).ToString())], Nombre);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identidad), Nombre)));
    }
}
