using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tramos.WebAPI.OpenApi;

/// <summary>
/// Transformer de documento: declara en el documento el esquema de seguridad «Bearer» (HTTP, con un token JWT). El
/// generador describe rutas y modelos, pero no sabe cómo se identifica quien llama: eso lo agrega este transformer.
/// Con el esquema en el documento, Scalar muestra el campo donde se pega el token.
/// Tipos de Microsoft.OpenApi 2.x, los de .NET 10.
/// </summary>
internal sealed class EsquemaBearer : IOpenApiDocumentTransformer
{
    public const string Nombre = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Nombre] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "El token de acceso, sin la palabra «Bearer» delante.",
        };
        return Task.CompletedTask;
    }
}
