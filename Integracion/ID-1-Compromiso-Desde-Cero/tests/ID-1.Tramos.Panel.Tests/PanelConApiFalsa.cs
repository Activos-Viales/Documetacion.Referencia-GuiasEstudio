using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tramos.Contracts.Cuentas;
using Tramos.Panel.Api;

namespace Tramos.Panel.Tests;

/// <summary>
/// El panel entero dentro de la prueba, con sus clientes de la API apuntando a una API de mentira. Es la de EJ-N4.20 y
/// EJ-N4.11 con los tres clientes de ID-1: los tres hablan con la misma API falsa, como en el sistema hablan con la
/// misma API. La dirección de la API se da aquí: el appsettings.json del panel se toma de EJ-N4.20 por su ruta y llega
/// a la salida de la compilación, no a la carpeta del proyecto, que es la raíz con la que la fábrica levanta el panel.
/// </summary>
public static class PanelConApiFalsa
{
    public static WebApplicationFactory<Program> Crear(ApiFalsa api) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseSetting("Api:BaseUrl", "http://api.prueba/");
            web.ConfigureTestServices(servicios =>
            {
                servicios.AddHttpClient<ClienteDeTramos>().ConfigurePrimaryHttpMessageHandler(() => api);
                servicios.AddHttpClient<ClienteDeBacheos>().ConfigurePrimaryHttpMessageHandler(() => api);
                servicios.AddHttpClient<ModificacionDeBacheos>().ConfigurePrimaryHttpMessageHandler(() => api);

                // Desde I4 el panel pide sesión: sin ella, toda página manda a /ingreso. Estas pruebas miden las
                // páginas de I2 e I3, no el ingreso (que es de EJ-N4.12), así que cada pedido llega con la sesión de
                // una persona de carga, sin cookie ni API. El ingreso con la cookie de verdad se prueba en probar.sh.
                servicios.AddAuthentication(SesionDeCarga.Esquema)
                    .AddScheme<AuthenticationSchemeOptions, SesionDeCarga>(SesionDeCarga.Esquema, _ => { });
                servicios.Configure<AuthenticationOptions>(o =>
                {
                    o.DefaultScheme = SesionDeCarga.Esquema;
                    o.DefaultAuthenticateScheme = SesionDeCarga.Esquema;
                    o.DefaultChallengeScheme = SesionDeCarga.Esquema;
                });
            });
        });
}

/// <summary>Propio de ID-1 (I4): una sesión fija de nivel 2 («carga.de.prueba», ILUSTRATIVO) para las pruebas del panel.</summary>
public sealed class SesionDeCarga(IOptionsMonitor<AuthenticationSchemeOptions> opciones, ILoggerFactory registro, UrlEncoder codificador)
    : AuthenticationHandler<AuthenticationSchemeOptions>(opciones, registro, codificador)
{
    public const string Esquema = "SesionDeCarga";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
        Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "carga.de.prueba"), new Claim(ClaimTypes.Role, Niveles.Carga)], Esquema)),
            Esquema)));
}
