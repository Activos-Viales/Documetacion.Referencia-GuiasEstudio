using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Tramos.Contracts;

namespace Tramos.WebAPI.Autenticacion;

/// <summary>
/// Emisión de tokens de prueba, sólo en Development (R-11). Un sistema de identidad del organismo está fuera de
/// alcance; este punto existe para la demostración del quickstart y no lo usan las pruebas.
/// </summary>
public static class TokensDeDesarrolloEndpoints
{
    private const int LargoMaximoDelUsuario = 200; // el largo de tramos.autor_alta

    public static IEndpointRouteBuilder MapTokensDeDesarrollo(this IEndpointRouteBuilder app)
    {
        app.MapPost("/desarrollo/tokens", Emitir)
            .WithName("EmitirTokenDeDesarrollo")
            .WithSummary("Emite un token de prueba. SÓLO existe en el entorno Development.")
            .AllowAnonymous()
            .ProducesValidationProblem();
        return app;
    }

    private static Results<Ok<TokenDeDesarrolloRespuesta>, ValidationProblem> Emitir(
        TokenDeDesarrolloPedido pedido, IConfiguration configuracion, TimeProvider reloj)
    {
        var errores = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(pedido.Usuario) || pedido.Usuario.Length > LargoMaximoDelUsuario)
            errores["usuario"] = [$"El usuario es obligatorio y tiene como máximo {LargoMaximoDelUsuario} caracteres."];
        if (pedido.Rol is not (AutenticacionDeTramos.RolCarga or AutenticacionDeTramos.RolConsulta))
            errores["rol"] = [$"El rol debe ser {AutenticacionDeTramos.RolCarga} o {AutenticacionDeTramos.RolConsulta}."];
        if (errores.Count > 0)
            return TypedResults.ValidationProblem(errores, title: "El pedido está mal formado.");

        var parametros = AutenticacionDeTramos.ParametrosDeValidacion(configuracion);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = parametros.ValidIssuer,
            Audience = parametros.ValidAudience,
            Subject = new ClaimsIdentity(
            [
                new Claim(AutenticacionDeTramos.ClaimUsuario, pedido.Usuario!),
                new Claim(AutenticacionDeTramos.ClaimRol, pedido.Rol!),
            ]),
            IssuedAt = reloj.GetUtcNow().UtcDateTime,
            NotBefore = reloj.GetUtcNow().UtcDateTime,
            Expires = reloj.GetUtcNow().AddHours(8).UtcDateTime,
            SigningCredentials = new SigningCredentials(parametros.IssuerSigningKey, SecurityAlgorithms.HmacSha256),
        };
        return TypedResults.Ok(new TokenDeDesarrolloRespuesta(new JsonWebTokenHandler().CreateToken(descriptor)));
    }
}
