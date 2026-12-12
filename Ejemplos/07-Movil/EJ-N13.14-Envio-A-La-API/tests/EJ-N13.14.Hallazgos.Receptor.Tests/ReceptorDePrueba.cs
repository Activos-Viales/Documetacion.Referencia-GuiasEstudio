using System.Net.Http.Headers;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Hallazgos.Receptor.Tests;

/// <summary>
/// El receptor entero, dentro del proceso de la prueba, con una base SQLite propia y un emisor de tokens de prueba:
/// una clave inventada en cada corrida firma los tokens, y el receptor los valida con ella.
/// </summary>
public sealed class ReceptorDePrueba : WebApplicationFactory<Program>
{
    private const string Emisor = "emisor-de-prueba";
    private const string Audiencia = "receptor-de-prueba";
    private static readonly SymmetricSecurityKey Clave = new(RandomNumberGenerator.GetBytes(32));

    private readonly string _base = Path.Combine(Path.GetTempPath(), $"envios-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Envios", $"Data Source={_base}");
        builder.ConfigureTestServices(servicios =>
            servicios.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, opciones =>
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = Emisor,
                    ValidAudience = Audiencia,
                    IssuerSigningKey = Clave
                }));
    }

    /// <summary>Un cliente que manda el token de <paramref name="sub"/>; sin <paramref name="sub"/>, sin token.</summary>
    public HttpClient ClienteDe(string? sub)
    {
        var cliente = CreateClient();
        if (sub is not null)
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenDe(sub));
        return cliente;
    }

    private static string TokenDe(string sub) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = Emisor,
        Audience = Audiencia,
        Expires = DateTime.UtcNow.AddMinutes(5),
        Claims = new Dictionary<string, object> { ["sub"] = sub },
        SigningCredentials = new SigningCredentials(Clave, SecurityAlgorithms.HmacSha256)
    });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_base);
    }
}
