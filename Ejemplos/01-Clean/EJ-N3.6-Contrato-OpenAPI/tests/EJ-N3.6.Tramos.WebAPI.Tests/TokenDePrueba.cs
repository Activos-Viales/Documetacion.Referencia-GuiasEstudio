using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Tramos.WebAPI.Tests;

/// <summary>
/// Un token Bearer firmado por la prueba, con una clave de prueba. En el sistema, el token lo emite la identidad
/// (otro tema); aquí la prueba hace de emisor para poder llamar a la API. La clave, el emisor y la audiencia son
/// inventados (ILUSTRATIVOS) y sólo viven en las pruebas: la API los recibe por configuración, como recibiría los reales.
/// </summary>
public static class TokenDePrueba
{
    public const string Emisor = "https://identidad.ejemplo.invalid";
    public const string Audiencia = "tramos-api";
    public const string Clave = "clave-de-prueba-de-32-caracteres-o-mas-solo-para-las-pruebas";

    /// <summary>La configuración de la API para que acepte los tokens de esta clase.</summary>
    public static void Configurar(IWebHostBuilder web)
    {
        web.UseSetting("Autenticacion:Emisor", Emisor);
        web.UseSetting("Autenticacion:Audiencia", Audiencia);
        web.UseSetting("Autenticacion:ClaveDeFirma", Clave);
    }

    /// <summary>Un token para la cuenta «carga.ejemplo», válido por 5 minutos, o vencido, o firmado con otra clave.</summary>
    public static string Crear(bool vencido = false, string clave = Clave)
    {
        var ahora = DateTime.UtcNow;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = Emisor,
            Audience = Audiencia,
            Subject = new ClaimsIdentity([new Claim("sub", "carga.ejemplo")]),
            NotBefore = vencido ? ahora.AddMinutes(-10) : ahora.AddSeconds(-5),
            IssuedAt = vencido ? ahora.AddMinutes(-10) : ahora.AddSeconds(-5),
            Expires = vencido ? ahora.AddMinutes(-5) : ahora.AddMinutes(5),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
