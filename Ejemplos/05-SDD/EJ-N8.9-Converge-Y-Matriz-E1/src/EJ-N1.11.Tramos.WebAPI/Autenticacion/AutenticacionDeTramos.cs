using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Tramos.WebAPI.Autenticacion;

/// <summary>
/// JWT Bearer HS256 con emisor, audiencia y clave de la configuración (R-11). El autor es el claim <c>sub</c> y el
/// rol, el claim <c>role</c>: <c>carga</c> o <c>consulta</c>. Sin token → 401; token sin el rol → 403.
/// </summary>
public static class AutenticacionDeTramos
{
    public const string PuedeCargar = nameof(PuedeCargar);
    public const string PuedeConsultar = nameof(PuedeConsultar);

    public const string RolCarga = "carga";
    public const string RolConsulta = "consulta";

    public const string ClaimUsuario = "sub";
    public const string ClaimRol = "role";

    public static IServiceCollection AddAutenticacionDeTramos(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // La configuración se lee al validar el primer token, no al registrar: así la ven también las pruebas.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IConfiguration>((opciones, configuracion) =>
            {
                opciones.MapInboundClaims = false;
                opciones.TokenValidationParameters = ParametrosDeValidacion(configuracion);
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PuedeCargar, politica => politica.RequireRole(RolCarga))
            .AddPolicy(PuedeConsultar, politica => politica.RequireRole(RolCarga, RolConsulta));

        return services;
    }

    public static TokenValidationParameters ParametrosDeValidacion(IConfiguration configuracion)
    {
        var clave = configuracion["Autenticacion:ClaveDeFirma"];
        return new TokenValidationParameters
        {
            ValidIssuer = configuracion["Autenticacion:Emisor"],
            ValidAudience = configuracion["Autenticacion:Audiencia"],
            // Sin clave configurada no hay token válido: todo pedido queda como no identificado.
            IssuerSigningKey = string.IsNullOrEmpty(clave) ? null : ClaveDeFirma(clave),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = ClaimUsuario,
            RoleClaimType = ClaimRol,
        };
    }

    public static SymmetricSecurityKey ClaveDeFirma(string clave) => new(Encoding.UTF8.GetBytes(clave));
}
