using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Tramos.Contracts.Cuentas;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de documento: declara el esquema de seguridad de la API, la cookie de sesión. En OpenAPI, una cookie
/// se describe como una clave de API que viaja en una cookie (type: apiKey, in: cookie, name: el nombre de la cookie).
/// El generador describe rutas y modelos, pero no sabe cómo se identifica quien llama: eso lo agrega este transformer.
/// Tipos de Microsoft.OpenApi 2.x, los de .NET 10.
/// </summary>
internal sealed class EsquemaDeCookie : IOpenApiDocumentTransformer
{
    public const string Nombre = "Sesion";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Nombre] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Cookie,
            Name = Sesion.Cookie,
            Description = "La cookie de sesión que emite POST /api/cuentas/ingreso. El panel la reenvía en cada pedido.",
        };
        return Task.CompletedTask;
    }
}
