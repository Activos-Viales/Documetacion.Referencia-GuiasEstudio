using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Tokens firmados por las pruebas con la clave de prueba que usa <c>FabricaDeLaApi</c>; las pruebas no pasan por
/// <c>/desarrollo/tokens</c> (R-11). Emisor y audiencia son los de <c>appsettings.json</c>.
/// </summary>
public static class Tokens
{
    public const string Emisor = "tramos-webapi";
    public const string Audiencia = "tramos";
    public const string ClaveDePrueba = "clave-de-firma-de-las-pruebas-de-tramos-0123456789";

    public static string Carga(string sub) => Firmar(sub, "carga");

    public static string Consulta(string sub) => Firmar(sub, "consulta");

    public static string Firmar(string sub, string rol, string clave = ClaveDePrueba)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Emisor,
            Audience = Audiencia,
            Subject = new ClaimsIdentity([new Claim("sub", sub), new Claim("role", rol)]),
            Expires = DateTime.UtcNow.AddMinutes(30),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
